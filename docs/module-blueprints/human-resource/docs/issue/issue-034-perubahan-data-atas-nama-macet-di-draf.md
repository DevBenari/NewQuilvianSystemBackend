# ISSUE-034 — Perubahan Data atas nama pegawai berhenti di status Draf dan layar belum punya aksi verifikasi serta keputusan lengkap

```yaml
issue_id: ISSUE-HRD-034
module_id: human-resource
submodule: null
layar: "Administrasi Kepegawaian — Perubahan Data Karyawan (FE-HRD-09d / FE-HRD-027)"
sumber_laporan: "PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md bagian 10.1 langkah S-30 dan bagian 10.3 butir B (11 Desember 2026)"
tanggal_issue: "2026-12-11"
status: TERBUKA
keparahan_tertinggi: Blocker
source_sha_backend: "c619a8671117d75744dd4aeebb837ab147783a10 (MHamzah)"
source_sha_frontend: "2bd11a4f3d818a60186e5189209922cf161e9390 (HamzahV2)"
rencana_perbaikan: ../plan-repair/plan-repair-034-perubahan-data-atas-nama-macet-di-draf.md
```

---

## 1. Ringkasan

Alur pengajuan **Perubahan Data Atas Nama Pegawai** (langkah S-30) terblokir total dan tidak dapat diselesaikan dari awal hingga penerapan data. Pertama, ketika petugas SDM menekan tombol **"Kirim Pengajuan"** pada formulir pengajuan atas nama, backend hanya menyimpan berkas sebagai **`Draft`** tanpa mengajukannya ke mesin alur kerja (*workflow engine*). Kedua, di layar daftar **Perubahan Data Karyawan**, modal rincian hanya memiliki satu tombol yaitu **"Mulai Verifikasi HRD"** (yang hanya muncul untuk status `Submitted`), sedangkan tombol **Ajukan (untuk Draf)**, **Keputusan Verifikasi Bukti**, **Setujui / Tolak / Minta Revisi**, dan **Terapkan Perubahan** belum tersedia sama sekali. Hal ini menyimpang langsung dari keputusan produk `HRD-DEC-052` dan aturan `PROFILE_CHANGE_IS_TRANSACTION_PAGE` yang sudah disetujui.

---

## 2. Laporan asli

| No. laporan | Keluhan pelapor | Lampiran / rujukan |
| --- | --- | --- |
| 10.3-B | Perubahan Data atas nama pegawai (S-30) macet: `EPC-RSMMC-20261211-0001` tersimpan sebagai `Draft`; tombol "Mulai Verifikasi HRD" hanya tampil untuk status `Submitted`; layar belum punya tombol Verifikasi, Setujui, Tolak, Minta Revisi, dan Terapkan seperti yang diminta `HRD-DEC-052` / `PROFILE_CHANGE_IS_TRANSACTION_PAGE`. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md` bagian 10.1 langkah S-30 dan bagian 10.3 butir B |

---

## 3. Ringkasan temuan

| ID | No. laporan | Judul | Jenis | Area | Keparahan | Status bukti | ID perbaikan |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `ISS-HRD-034-01` | 10.3-B | Endpoint `POST .../on-behalf` menyimpan permohonan sebagai `Draft` tanpa submit ke workflow | `BUG` | Backend | Blocker | `SUDAH-VERIFIKASI` | `FIX-HRD-034-01` |
| `ISS-HRD-034-02` | 10.3-B | Layar Perubahan Data Karyawan belum menyediakan aksi transaksi penuh (Verifikasi bukti, Setujui/Tolak/Revisi via workflow, dan Terapkan) | `BUG` | Frontend + Backend | Blocker | `SUDAH-VERIFIKASI` | `FIX-HRD-034-02`, `FIX-HRD-034-03` |
| `ISS-HRD-034-03` | 10.3-B | Pengecekan anti-self-approval di frontend memakai field `submittedByUserId` yang tidak sesuai kontrak DTO backend | `CONTRACT_MISMATCH` | Frontend | High | `SUDAH-VERIFIKASI` | `FIX-HRD-034-03` |

---

## 4. Rincian per temuan

### ISS-HRD-034-01 — Endpoint `POST .../on-behalf` menyimpan permohonan sebagai `Draft` tanpa submit ke workflow

| | |
| --- | --- |
| **No. laporan** | 10.3-B (bagian pertama) |
| **Jenis** | `BUG` |
| **Area** | Backend (`WorkforceCore`) |
| **Keparahan** | Blocker |
| **Status bukti** | `SUDAH-VERIFIKASI` pada source backend commit `c619a867` |
| **Perbaikan** | `FIX-HRD-034-01` |

**Apa yang terjadi.** Petugas SDM mengisi formulir **Pengajuan Perubahan Data Atas Nama Pegawai** (melampirkan bukti KTP/surat kuasa dan alasan) lalu menekan **"Kirim Pengajuan"**. Layar kembali ke daftar, tetapi permohonan muncul berstatus **Draf** dan tidak pernah masuk ke antrean verifikasi ataupun Kotak Masuk Persetujuan. Karena tidak ada tombol "Ajukan" di layar SDM, berkas terjebak selamanya di status Draf — sekaligus memblokir pengajuan perubahan data baru untuk pegawai tersebut (`409 Conflict` karena masih ada permohonan terbuka).

**Kenapa terjadi.**

Rantai sebab:
- Frontend (`employee-profile-change-on-behalf-view.jsx:499`) memanggil `POST api/v1/corporate/human-resource/employee-profile-changes/on-behalf` dengan label tombol `"Kirim Pengajuan"`.
- ← Sebab langsung: `EmployeeProfileChangeController.cs:210` memanggil `_service.CreateOnBehalfDraftAsync(...)` yang mengeset `RequestStatus = "Draft"` (`EmployeeProfileChangeService.cs:588`) dan berhenti di situ — tidak memanggil `_workflowIntegrationService.SubmitAsync(...)` (`EmployeeProfileChangeWorkflowIntegrationService.cs:121`).
- ← Akar: controller juga belum mengekspos endpoint `POST /{id}/submit` untuk berkas `Draft` lama yang dibuat dari jalur admin/on-behalf, dan aksi `CreateOnBehalf` belum menyertakan langkah submit otomatis ke workflow.

Potongan kode (`Areas/Corporate/HumanResource/WorkforceCore/Controllers/EmployeeProfileChangeController.cs:201-216`):

```csharp
public async Task<IActionResult> CreateOnBehalf(
    [FromForm] CreateOnBehalfProfileChangeRequest request,
    CancellationToken cancellationToken)
{
    if (!TryGetCurrentUserId(out var actorUserId))
    {
        return UnauthorizedResponse();
    }

    var result = await _service.CreateOnBehalfDraftAsync(
        request,
        actorUserId,
        cancellationToken);

    return ToActionResult(result);
}
```

**Apakah ini menyimpang dari desain?** Ya (`BUG`). Formulir atas nama memang dimaksudkan untuk mengirim pengajuan resmi atas nama pegawai yang berhalangan (bukan menyimpan draf menggantung tanpa tombol kirim), sesuai `HRD-DEC-052`.

**Dampak nyata.** Contoh: seorang perawat yang sedang rawat inap meminta SDM memperbarui nomor rekening/telepon daruratnya. Petugas SDM "Yudha" sudah mengirim form atas nama, tetapi berkas berhenti di Draf sehingga Manajer SDM "Hartini" tidak pernah bisa memverifikasi maupun menyetujuinya, dan perawat tersebut juga tidak bisa mengajukan perubahan data lain karena masih dianggap memiliki berkas terbuka.

**Rekomendasi.** Di `EmployeeProfileChangeController.CreateOnBehalf`, jalankan pembuatan draf lalu langsung panggil `_workflowIntegrationService.SubmitAsync(...)` sehingga status langsung menjadi `Submitted` dan workflow instance langsung terbentuk (tambahkan juga endpoint `POST /{id}/submit` untuk menyelamatkan berkas yang telanjur berstatus `Draft` atau `NeedRevision`).

---

### ISS-HRD-034-02 — Layar Perubahan Data Karyawan belum menyediakan aksi transaksi penuh

| | |
| --- | --- |
| **No. laporan** | 10.3-B (bagian kedua) |
| **Jenis** | `BUG` |
| **Area** | Frontend + Backend |
| **Keparahan** | Blocker |
| **Status bukti** | `SUDAH-VERIFIKASI` pada source frontend `2bd11a4f3` dan backend `c619a867` |
| **Perbaikan** | `FIX-HRD-034-02`, `FIX-HRD-034-03` |

**Apa yang terjadi.** Di modal rincian **Perubahan Data Karyawan**, hanya tersedia tombol **"Mulai Verifikasi HRD"** untuk status `Submitted`. Setelah verifikasi dimulai (status berubah menjadi `Sedang Diverifikasi`), tidak ada tombol untuk memutuskan verifikasi bukti (`Terverifikasi` / `Perlu Revisi` / `Ditolak`), tidak ada tombol **Setujui / Tolak / Minta Revisi**, dan tidak ada tombol **Terapkan Perubahan** pada status `Disetujui`.

**Kenapa terjadi.**

Rantai sebab:
- `src/components/view/hr/workforce-core/employee-profile-changes-view.jsx:483-507` hanya merender 1 tombol kondisional (`selectedItem?.requestStatus === "Submitted"` → `handleStartVerification`).
- ← Sebab langsung di frontend: `workforce-core-cross-employee-service.js:118-186` baru membungkus `getEmployeeProfileChanges`, `getEmployeeProfileChangeById`, `getEmployeeProfileChangeWorkflow`, `startVerification`, dan `createOnBehalfProfileChange`; belum membungkus `decideVerification`, aksi keputusan workflow (`approval-inbox/{assignmentId}/approve|reject|request-revision`), maupun `apply`.
- ← Catatan penting arsitektur backend (`EmployeeProfileChangeController.cs:359-413` dan `477-485`): endpoint legacy `POST employee-profile-changes/{id}/approve|reject|request-revision` **sengaja mengembalikan `409 Conflict`** karena keputusan persetujuan wajib melewati **Workflow Engine / Approval Inbox** berdasarkan `assignmentId` (`POST api/v1/corporate/human-resource/approval-inbox/{assignmentId}/approve|reject|request-revision`), sementara verifikasi bukti memakai `POST employee-profile-changes/{id}/verifications/{verificationId}/decision` dan penerapan manual cadangan memakai `POST employee-profile-changes/{id}/apply`.
- ← Akar: layar admin `employee-profile-changes-view.jsx` baru dibangun sampai tahap pemula (`StartVerification`) dan belum dihubungkan ke `GET /{id}/workflow` (untuk mengambil `assignmentId` aktif milik pengguna login) serta endpoint verifikasi & penerapan.

**Apakah ini menyimpang dari desain?** Ya (`BUG`). Keputusan `00-interview-decisions.md:3695` (`PROFILE_CHANGE_IS_TRANSACTION_PAGE`) secara eksplisit menyatakan:

> *Layar Perubahan Data Karyawan adalah halaman transaksi permohonan itu. HR verifikator membuka satu permohonan, melihat buktinya, lalu menjalankan Verifikasi, Setujui, Tolak, Minta Revisi, atau Terapkan, sesuai `HRD-DEC-052`.*

**Dampak nyata.** Verifikator SDM tidak bisa menyelesaikan satu pun permohonan perubahan data dari layar **Perubahan Data Karyawan**; data pegawai di master (`MstEmployee` / `MstWorkforceProfile`) tidak pernah terperbarui.

**Rekomendasi.** Lengkapi service frontend dan modal/halaman detail `employee-profile-changes-view.jsx` agar memuat detail + relasi workflow (`GET /{id}` dan `GET /{id}/workflow`) serta menampilkan aksi sesuai status dan `assignmentId` pengguna saat ini:
1. `Draft` / `NeedRevision` (hanya pemohon): tombol **Ajukan ke Verifikasi** (`POST /{id}/submit`).
2. `Submitted` (bukan pemohon): tombol **Mulai Verifikasi HRD** (`POST /{id}/start-verification`).
3. `UnderVerification` (bukan pemohon): daftar baris verifikasi (`detailData.verifications`) dengan tombol **Verifikasi / Tolak / Minta Revisi** per item (`POST /{id}/verifications/{verificationId}/decision`) — dan setelah semua verifikasi `Verified`, tampilkan aksi persetujuan workflow (**Setujui**, **Tolak**, **Minta Revisi**) lewat `ApprovalInboxController` memakai `assignmentId` aktif pengguna saat ini (plus tautan langsung bila approver berada di tahap lain).
4. `Approved` (jika auto-apply belum terjadi atau tertunda): tombol **Terapkan ke Data Pegawai** (`POST /{id}/apply`) dan **Sinkronkan Workflow** (`POST /{id}/workflow/synchronize`).

---

### ISS-HRD-034-03 — Pengecekan anti-self-approval di frontend membaca field `submittedByUserId` yang tidak cocok dengan DTO

| | |
| --- | --- |
| **No. laporan** | 10.3-B (ditemukan saat menelusuri layar) |
| **Jenis** | `CONTRACT_MISMATCH` |
| **Area** | Frontend |
| **Keparahan** | High |
| **Status bukti** | `SUDAH-VERIFIKASI` pada `employee-profile-changes-view.jsx:183-189` dan `EmployeeProfileChangeService.cs:987` |
| **Perbaikan** | `FIX-HRD-034-03` |

**Apa yang terjadi.** Petugas SDM yang membuat pengajuan atas nama bisa saja tidak melihat banner peringatan *Anti-Self-Approval* dan tombol verifikasi tetap aktif di layar (baru ditolak server `403` ketika diklik), karena frontend mengecek nama properti yang berbeda dari yang dikirim backend.

**Kenapa terjadi.** `employee-profile-changes-view.jsx:183-189` membandingkan `currentUserId` dengan `selectedItem.submittedByUserId`, sedangkan backend (`EmployeeProfileChangeService.cs:590, 987`) memeriksa `RequestedByUserId` dan `CreateBy` (serta `SubmittedByWorkforceProfileId`). Selain itu, tautan unduh bukti di `employee-profile-changes-view.jsx:471` menggunakan `<a href="/api/v1/...">` polos tanpa header Authorization JWT dari Axios, sehingga unduhan langsung di tab baru rentan gagal `401 Unauthorized`.

**Apakah ini menyimpang dari desain?** Ya (`CONTRACT_MISMATCH`).

**Rekomendasi.** Cocokkan pengecekan `isSelfRequest` dengan `requestedByUserId`, `createBy`, dan `submittedByWorkforceProfileId` dari `detailData`/`selectedItem`, serta ganti unduh bukti memakai `InstanceAxios` (`responseType: "blob"`) seperti pola `EmployeeDocumentIssuance` / `Onboarding`.

---

## 5. Tanya-jawab pelapor

> **T:** Apakah Perubahan Data atas nama pegawai (S-30) cukup tambalan cepat atau pekerjaan terstruktur?
>
> **J:** Pekerjaan terstruktur lintas backend dan frontend (tetapi tanpa perubahan skema database), karena harus menyambungkan 3 tahap sekaligus: (1) submit otomatis + fallback submit draf di backend, (2) verifikasi bukti per item + keputusan workflow lewat `assignmentId` Approval Inbox (karena endpoint legacy `/approve` sengaja menolak 409), dan (3) tombol Terapkan + perbaikan unduh bukti & guard anti-self-approval di frontend.

---

## 6. Temuan tambahan

### ISS-HRD-034-T1 — Tautan "Unduh Bukti" memakai `<a href>` tanpa token autentikasi

| | |
| --- | --- |
| **No. laporan** | Tambahan (terlihat saat menelusuri `employee-profile-changes-view.jsx:470-477`) |
| **Jenis** | `BUG` |
| **Area** | Frontend |
| **Keparahan** | Medium |
| **Status bukti** | `SUDAH-VERIFIKASI` pada `employee-profile-changes-view.jsx:470-477` dan `EmployeeProfileChangeController.cs:17, 320` |
| **Perbaikan** | `FIX-HRD-034-03` |
| **Kenapa dicantumkan** | Endpoint `GET .../evidence/download` dilindungi `[Authorize]` + `[AccessPermission]`. Membukanya lewat tag `<a href>` biasa tidak menyertakan header `Authorization: Bearer ...` sehingga gagal `401` dan verifikator tidak bisa melihat KTP/surat kuasa sebelum memutuskan verifikasi. |

---

## 7. Pertanyaan dan keputusan yang dibutuhkan

**Untuk pelapor:** Tidak ada.

**Untuk pemilik:**

| No | Keputusan | Pilihan | Rekomendasi | Menahan perbaikan |
| ---: | --- | --- | --- | --- |
| K-034-01 | Bila definisi workflow aktif untuk `EmployeeProfileChange` belum dikonfigurasi di master workflow, apakah `CreateOnBehalf` harus menolak (`422`) atau tetap menyimpan `Submitted` tanpa workflow instance? | (1) Gagal atomik (`422` dengan pesan jelas agar admin lengkapi master workflow) / (2) Simpan sebagai `Submitted` dan izinkan approval langsung | **Opsi (1)** — konsisten dengan `EmployeeProfileChangeWorkflowIntegrationService.SubmitAsync` dan arsitektur Approval Inbox (`HRD-DEC-011`, `HRD-DEC-052`) | Mengonfirmasi perilaku fallback pada `FIX-HRD-034-01` |

---

## 8. Catatan pola

- Pola berulang: ketika modul domain terintegrasi dengan Generic Workflow Engine (`ApprovalInboxController`), endpoint legacy `/{id}/approve` mengembalikan `409 Conflict` agar seluruh keputusan tetap tercatat sebagai assignment workflow. Layar transaksi domain **wajib** memuat `GET /{id}/workflow` untuk menampilkan tombol keputusan yang memanggil endpoint `approval-inbox/{assignmentId}/...`.

---

## 9. Riwayat dokumen

| Tanggal | Perubahan | Oleh |
| --- | --- | --- |
| 2026-12-11 | Dokumen issue dibuat dari temuan S-30 / 10.3 butir B dan verifikasi source BE+FE | `diagnose-module-issue` |

# PLAN-REPAIR-034 — Alur penuh Perubahan Data atas nama pegawai: langsung diajukan, verifikasi bukti, keputusan workflow, dan penerapan data

```yaml
plan_id: PLAN-REPAIR-HRD-034
issue: ../issue/issue-034-perubahan-data-atas-nama-macet-di-draf.md
status_rencana: SELESAI
tanggal_rencana: "2026-12-11"
diputuskan_oleh: "Pengguna"
tanggal_keputusan: "2026-12-11"
basis_source_backend: "c619a8671117d75744dd4aeebb837ab147783a10 (MHamzah)"
basis_source_frontend: "2bd11a4f3d818a60186e5189209922cf161e9390 (HamzahV2)"
```

---

## 1. Register status pengerjaan

| ID perbaikan | Menutup | Ringkasan | Area | Prioritas | Task ID | Status | Bukti |
| --- | --- | --- | --- | :---: | --- | --- | --- |
| `FIX-HRD-034-01` | `ISS-HRD-034-01` | Ajukan otomatis pada `POST .../on-behalf` via workflow integration (cleanup atomik bila workflow gagal) + endpoint `POST /{id}/submit` | BE | 1 | `PLAN-REPAIR-034` | ✅ SELESAI | `EmployeeProfileChangeController.cs`, `EmployeeProfileChangeService.cs` (`DiscardOrphanOnBehalfRequestAsync`), `dotnet build` 0 error, QBE PASS |
| `FIX-HRD-034-02` | `ISS-HRD-034-02` | Tambahkan wrapper service frontend untuk submit, verifikasi bukti, keputusan workflow, terapkan, sinkronkan, dan unduh bukti ber-token | FE | 1 | `PLAN-REPAIR-034` | ✅ SELESAI | `workforce-core-cross-employee-service.js`, `npm run lint:errors` 0 error, `npm run build` PASS |
| `FIX-HRD-034-03` | `ISS-HRD-034-02`, `ISS-HRD-034-03`, `ISS-HRD-034-T1` | Lengkapi modal transaksi `employee-profile-changes-view.jsx` (Ajukan, Mulai Verifikasi, Verifikasi per item, Setujui/Tolak/Minta Revisi, Terapkan, unduh blob JWT, dan guard anti-self-approval) | FE | 2 | `PLAN-REPAIR-034` | ✅ SELESAI | `employee-profile-changes-view.jsx`, `check-css-usage.mjs` 0 temuan, `npm run lint:errors` 0 error, `npm run build` PASS |

**Ringkasan: 3 dari 3 perbaikan selesai (`K-034-01` = Opsi 1). Catatan: `VISUAL CHECK: NOT FEASIBLE` (server lokal tidak aktif saat validasi).**

---

## 2. Solusi terpilih per temuan

### ISS-HRD-034-01 — Pengajuan atas nama berhenti di `Draft`

| Opsi | Cara | Kelebihan | Kekurangan |
| --- | --- | --- | --- |
| A | `POST .../on-behalf` membuat draf lalu langsung memanggil `_workflowIntegrationService.SubmitAsync(...)` secara otomatis (dengan opsi opsional `SubmitImmediately = true` sebagai default), dan tambahkan `POST /{id}/submit` di `EmployeeProfileChangeController` untuk berkas `Draft` / `NeedRevision` lama. | Sekali klik **"Kirim Pengajuan"**, berkas langsung masuk status `Submitted` dan punya workflow instance + daftar verifikasi; berkas `Draft` lama (seperti `EPC-RSMMC-20261211-0001`) tetap bisa dilanjutkan. | Membutuhkan definisi workflow aktif untuk `EmployeeProfileChange` di master workflow (sesuai rancangan awal). |
| B | Tetap simpan `Draft` di backend, lalu frontend memanggil 2 API berurutan (`POST /on-behalf` lalu `POST /{id}/submit`). | Pemisahan concern di controller. | Rentan gagal setengah jalan (draf terbuat tetapi submit gagal jaringan), sehingga berkas tetap nyangkut di `Draft`. |

**Solusi terpilih: Opsi A.** Menjamin pengalaman "Kirim Pengajuan" bersifat utuh satu langkah di server sambil tetap menyediakan `POST /{id}/submit` untuk berkas `Draft`/`NeedRevision`.

### ISS-HRD-034-02 & ISS-HRD-034-03 — Aksi transaksi lengkap sesuai `HRD-DEC-052` dan `PROFILE_CHANGE_IS_TRANSACTION_PAGE`

| Opsi | Cara | Kelebihan | Kekurangan |
| --- | --- | --- | --- |
| A | Pertahankan jalur Workflow Engine (`EmployeeProfileChangeWorkflowIntegrationService` + `ApprovalInboxController`) dan hubungkan modal rincian `employee-profile-changes-view.jsx` ke: (1) `POST /{id}/submit`, (2) `POST /{id}/start-verification`, (3) `POST /{id}/verifications/{verificationId}/decision`, (4) `POST approval-inbox/{assignmentId}/approve|reject|request-revision` (diambil dari `GET /{id}/workflow`), dan (5) `POST /{id}/apply` + `POST /{id}/workflow/synchronize`. | 100% patuh pada arsitektur Generic Workflow & Kotak Masuk Persetujuan (`HRD-DEC-011`, `HRD-DEC-052`); tidak membobol proteksi `409` pada endpoint legacy; histori approval tetap tercatat rapi di satu tempat. | Modal rincian perlu membaca 2 endpoint saat dibuka (`GET /{id}` dan `GET /{id}/workflow`) dan menampilkan panel verifikasi + panel persetujuan secara bertahap. |
| B | Aktifkan kembali endpoint legacy `POST employee-profile-changes/{id}/approve|reject|request-revision` agar memotong jalur Workflow Engine. | Frontend lebih sederhana. | Melanggar aturan `HRD-DEC-011` (*Approval Stays in Inbox*) dan membuat status transaksi tidak sinkron dengan `TrxWorkflowInstance`. |

**Solusi terpilih: Opsi A.** Patuh penuh terhadap arsitektur workflow Quilvian dan `PROFILE_CHANGE_IS_TRANSACTION_PAGE`.

---

## 3. Skema tampilan sebelum → sesudah

```text
SEBELUM (Modal Rincian Perubahan Data — employee-profile-changes-view.jsx):
+-----------------------------------------------------------------------+
| Rincian Permohonan: EPC-RSMMC-20261211-0001                     [ x ] |
|-----------------------------------------------------------------------|
| Pegawai: Citra Lestari    | Status: [ Draf ]                          |
| Komparasi Perubahan Data  : (tabel nilai lama vs nilai baru)          |
| Dokumen Bukti Pendukung   : [ Unduh Bukti ] (tautan <a href> tanpa JWT)|
|-----------------------------------------------------------------------|
| [ Tutup ]                                    (tidak ada tombol aksi)  |
+-----------------------------------------------------------------------+

SESUDAH (Modal Transaksi Perubahan Data — mengikuti tahap status):
+-----------------------------------------------------------------------+
| Rincian Permohonan: EPC-RSMMC-20261211-0001                     [ x ] |
|-----------------------------------------------------------------------|
| ⚠ Peringatan Anti-Self-Approval (tampil jika pengguna = pemohon/buat) |
| Pegawai: Citra Lestari    | Status: [ Sedang Diverifikasi ]           |
| Kategori: Kontak          | Pengaju: Yudha (Atas Nama Pegawai)        |
|                                                                       |
| Komparasi Perubahan Data                                              |
| +---------------+------------+-----------+------------+-------------+ |
| | Entitas       | Field      | Lama      | Baru       | Wajib Bukti | |
| +---------------+------------+-----------+------------+-------------+ |
|                                                                       |
| Dokumen Bukti Pendukung                                               |
| surat-kuasa.pdf                             [ Unduh Bukti (Blob JWT) ]|
|                                                                       |
| Daftar Verifikasi Bukti (muncul saat UnderVerification / sesudahnya)  |
| +-------------------------+------------+----------------------------+ |
| | Item Verifikasi         | Status     | Aksi Verifikator           | |
| | PhoneNumber             | Menunggu   | [Verifikasi] [Revisi] [Tolak]|
| | Verifikasi Final        | Menunggu   | [Verifikasi Final]         | |
| +-------------------------+------------+----------------------------+ |
| Catatan / Alasan Keputusan: [ isian catatan wajib saat Tolak/Revisi ] |
|                                                                       |
| Panel Persetujuan Workflow (muncul jika semua verifikasi Verified &   |
| pengguna memiliki assignment aktif di workflow):                      |
| Tahap Aktif: Persetujuan Manajer SDM                                  |
| [ Minta Revisi ]  [ Tolak ]                       [ Setujui ]         |
|-----------------------------------------------------------------------|
| [ Tutup ]         [ Ajukan* ] [ Mulai Verifikasi* ] [ Terapkan Data* ]|
+-----------------------------------------------------------------------+
* Hanya tombol sesuai status & hak akses pengguna yang ditampilkan.
```

**Tabel Wilayah (SESUDAH):**

| Wilayah | Isi | Sumber data | Komponen |
| --- | --- | --- | --- |
| Peringatan Anti-Self-Approval | Pesan larangan verifikasi/persetujuan pengajuan sendiri | `detailData.requestedByUserId`, `detailData.createBy`, `currentUser.id` | `InformationAlert` (`variant="danger"`) |
| Ringkasan Permohonan | Nama pegawai, NIP, kategori, tanggal, status, alasan, penanda *Atas Nama* | `GET .../employee-profile-changes/{id}` | `StatusBadge` + grid informasi |
| Tabel Komparasi | Entitas, nama field, nilai lama, nilai baru, wajib bukti | `detailData.details` | Tabel responsif |
| Panel Dokumen Bukti | Nama berkas pendukung + tombol unduh aman (Blob + JWT) | `GET .../employee-profile-changes/{id}/evidence/download` | `BaseButton` |
| Panel Verifikasi Bukti | Baris verifikasi detail & verifikasi final beserta status + tombol keputusan | `detailData.verifications` | `StatusBadge`, `BaseTextAreaField`, `BaseButton` |
| Panel Persetujuan Workflow | Informasi tahap workflow aktif & aksi Setujui / Tolak / Minta Revisi bila ada `assignmentId` aktif untuk pengguna | `GET .../employee-profile-changes/{id}/workflow` | `InformationAlert`, `BaseTextAreaField`, `BaseButton` |

**Tabel Tombol (SESUDAH):**

| Label | Jenis | Kapan aktif | Yang terjadi |
| --- | --- | --- | --- |
| `Ajukan ke Verifikasi` | `primary` | Status `Draft` atau `NeedRevision` **dan** pengguna adalah pemohon | Memanggil `POST /{id}/submit`, status menjadi `Submitted` |
| `Mulai Verifikasi HRD` | `primary` | Status `Submitted` **dan** bukan pemohon (`!isSelfRequest`) | Memanggil `POST /{id}/start-verification`, status menjadi `UnderVerification` |
| `Verifikasi` / `Minta Revisi` / `Tolak` (per item verifikasi) | `success` / `warning` / `danger` | Status `UnderVerification`, item `Pending`, dan `!isSelfRequest` (catatan wajib untuk Tolak/Revisi) | Memanggil `POST /{id}/verifications/{verificationId}/decision` |
| `Setujui` / `Minta Revisi` / `Tolak` (workflow) | `success` / `warning` / `danger` | Semua item verifikasi `Verified` **dan** pengguna punya `assignmentId` berstatus `Pending` di workflow | Memanggil `POST approval-inbox/{assignmentId}/approve\|request-revision\|reject`, lalu muat ulang detail & workflow |
| `Terapkan ke Data Pegawai` | `primary` | Status `Approved` (belum `Applied`) dan punya izin `EmployeeProfileChange:Update` | Memanggil `POST /{id}/apply`, memperbarui `MstEmployee` / `MstWorkforceProfile`, status menjadi `Applied` |
| `Sinkronkan Workflow` | `secondary` | `workflowLink.hasWorkflow && !workflowLink.isSynchronized` | Memanggil `POST /{id}/workflow/synchronize` |

**Tabel Keadaan:**

| Keadaan | Tampilan |
| --- | --- |
| Memuat rincian | Spinner terpusat + teks *"Memuat rincian data dan status workflow..."* |
| Pemohon membuka berkasnya sendiri (saat `Submitted`/`UnderVerification`) | Banner bahaya Anti-Self-Approval tampil; seluruh tombol verifikasi & persetujuan disembunyikan/nonaktif dengan keterangan jelas |
| Workflow belum sinkron | Banner peringatan + tombol `Sinkronkan Workflow` |
| Gagal API (403/409/422) | `InformationAlert` (`variant="danger"`) di dalam modal menampilkan pesan persis dari backend |

**Alur Proses Bisnis & Perubahan Status:**

| Dari status | Tindakan | Ke status | Siapa yang boleh | Syarat |
| --- | --- | --- | --- | --- |
| — | Kirim Pengajuan Atas Nama | `Submitted` | Staf HR (`EmployeeProfileChange:Create`) | Minimal 1 field perubahan, alasan atas nama wajib, tidak ada permohonan terbuka untuk pegawai yang sama |
| `Draft` / `NeedRevision` | Ajukan ke Verifikasi | `Submitted` | Pemohon / pembuat atas nama | Minimal 1 detail perubahan |
| `Submitted` | Mulai Verifikasi HRD | `UnderVerification` | Verifikator HR (bukan pemohon) | Anti-self-approval terpenuhi |
| `UnderVerification` | Putuskan Verifikasi Bukti (`Rejected` / `NeedRevision`) | `Rejected` / `NeedRevision` | Verifikator HR (bukan pemohon) | Catatan penolakan/revisi wajib diisi |
| `UnderVerification` | Semua Verifikasi `Verified` → Setujui Workflow | `Approved` (atau langsung `Applied` bila auto-apply) | Penyetuju sesuai assignment aktif | Seluruh item verifikasi termasuk verifikasi final berstatus `Verified` |
| `Approved` | Terapkan ke Data Pegawai | `Applied` | Admin HR (`EmployeeProfileChange:Update`) | Nilai lama cocok (atau konfirmasi penerapan) |

**Endpoint API (gaya Swagger):**

### Corporate / Human Resource / Workforce Core / Employee Profile Change Administration
Base URL: `api/v1/corporate/human-resource/employee-profile-changes`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `POST` | `/on-behalf` | Membuat permohonan perubahan data atas nama pegawai dan langsung mengajukannya ke workflow | `EmployeeProfileChange : Create` | `multipart/form-data` (`CreateOnBehalfProfileChangeRequest`) | `ApiResponse<EmployeeProfileChangeResponse>` |
| `POST` | `/{id}/submit` *(Rencana — baru di controller admin)* | Mengajukan berkas `Draft` atau `NeedRevision` ke alur verifikasi & workflow | `EmployeeProfileChange : Create` | `EmployeeProfileChangeWorkflowSubmitRequest` (opsional) | `ApiResponse<EmployeeProfileChangeWorkflowResponse>` |
| `GET` | `/{id}/workflow` | Membaca relasi workflow & assignment persetujuan aktif | `EmployeeProfileChange : Read` | `-` | `ApiResponse<EmployeeProfileChangeWorkflowLinkResponse>` |
| `POST` | `/{id}/start-verification` | Memulai proses verifikasi oleh HR verifikator | `EmployeeProfileChange : Update` | `-` | `ApiResponse<EmployeeProfileChangeResponse>` |
| `POST` | `/{id}/verifications/{verificationId}/decision` | Memberi keputusan `Verified`, `NeedRevision`, atau `Rejected` pada item verifikasi | `EmployeeProfileChange : Update` | `multipart/form-data` (`EmployeeProfileChangeVerificationDecisionRequest`) | `ApiResponse<EmployeeProfileChangeResponse>` |
| `POST` | `/{id}/apply` | Menerapkan perubahan yang sudah `Approved` ke master pegawai | `EmployeeProfileChange : Update` | `ApplyEmployeeProfileChangeRequest` | `ApiResponse<EmployeeProfileChangeApplyResponse>` |
| `POST` | `/{id}/workflow/synchronize` | Menyelaraskan ulang status transaksi dengan workflow | `EmployeeProfileChange : Update` | `-` | `ApiResponse<EmployeeProfileChangeWorkflowSynchronizationResponse>` |
| `GET` | `/{id}/evidence/download` | Mengunduh berkas bukti pendukung (ber-JWT) | `EmployeeProfileChange : Read` | `-` | Stream file (`application/pdf`, `image/*`, dll.) |

### Corporate / Human Resource / Workflow Management / Approval Inbox
Base URL: `api/v1/corporate/human-resource/approval-inbox`

| Method | Path | Kegunaan | Hak akses | Request | Response |
| --- | --- | --- | --- | --- | --- |
| `POST` | `/{assignmentId}/approve` | Menyetujui assignment workflow aktif | `ApprovalInbox : Approve` | `WorkflowApproveRequest` | `ApiResponse<WorkflowInstanceDetailResponse>` |
| `POST` | `/{assignmentId}/reject` | Menolak assignment workflow aktif | `ApprovalInbox : Reject` | `WorkflowRejectRequest` | `ApiResponse<WorkflowInstanceDetailResponse>` |
| `POST` | `/{assignmentId}/request-revision` | Meminta revisi atas assignment workflow aktif | `ApprovalInbox : RequestRevision` | `WorkflowRequestRevisionRequest` | `ApiResponse<WorkflowInstanceDetailResponse>` |

Kode status umum: `200/201` berhasil, `400` isian tidak lengkap, `403` pelanggaran anti-self-approval atau hak akses, `404` data tidak ditemukan, `409` status tidak sesuai tahapan atau sudah ada permohonan terbuka.

---

## 4. Rincian perbaikan

### FIX-HRD-034-01 — Submit otomatis pada `POST .../on-behalf` dan endpoint `POST /{id}/submit`

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-034-01` |
| **Area** | Backend |
| **Jenis perubahan** | Source backend + unit test layanan (tanpa migration) |
| **Berkas yang diubah** | `Areas/Corporate/HumanResource/WorkforceCore/Controllers/EmployeeProfileChangeController.cs` (baris 186–216), `Areas/Corporate/HumanResource/WorkforceCore/DTOs/EmployeeProfileChangeDtos.cs` (opsional flag `SubmitImmediately = true`) |
| **Radius dampak** | Pengajuan Perubahan Data Atas Nama Pegawai (`FE-HRD-027`). Tidak mengganggu jalur pengajuan mandiri ESS (`SelfServices`). |
| **Bergantung pada** | Konfirmasi `K-034-01` (jika master workflow kosong) |

**Langkah.**

1. Pada `EmployeeProfileChangeController.CreateOnBehalf`: setelah `CreateOnBehalfDraftAsync` berhasil, langsung panggil `_workflowIntegrationService.SubmitAsync(created.Id, new EmployeeProfileChangeWorkflowSubmitRequest { Note = request.OnBehalfReason }, actorUserId, cancellationToken)`.
2. Jika submit gagal karena konfigurasi workflow tidak tersedia, batalkan/tandai gagal bersih atau kembalikan pesan yang menjelaskan bahwa master workflow `EmployeeProfileChange` belum aktif (sesuai `K-034-01`) sehingga tidak meninggalkan draf yatim yang memblokir pegawai.
3. Tambahkan action `POST {id:guid}/submit` pada `EmployeeProfileChangeController` (`[AccessPermission("EmployeeProfileChange", "Create")]`) yang memanggil `_workflowIntegrationService.SubmitAsync(...)` agar berkas `Draft` / `NeedRevision` dapat diajukan kembali.
4. Pastikan `EmployeeProfileChangeService.SubmitAsync` membuat baris `TrxEmployeeProfileChangeVerification` untuk setiap detail yang `RequiresVerification = true` plus baris `IsFinalVerification = true` (verifikasi bahwa perilaku ini sudah berjalan di `SubmitAsync`).
5. Tambahkan unit test untuk `CreateOnBehalf` → langsung `Submitted` + workflow aktif, dan `Submit` dari `Draft` lama.

**Acceptance criteria.**

1. Petugas SDM "Yudha" mengirim `POST .../on-behalf` untuk pegawai "Citra" (perubahan `PhoneNumber`). Respons sukses mengembalikan `requestStatus = "Submitted"`, `verifications` terisi, dan `GET /{id}/workflow` mengembalikan `hasWorkflow = true`.
2. Berkas `EPC-RSMMC-20261211-0001` yang telanjur berstatus `Draft` dapat diajukan lewat `POST /{id}/submit` oleh pembuatnya dan berubah menjadi `Submitted`.
3. Jika orang lain selain pembuat mencoba memanggil `POST /{id}/submit`, server menolak `403 Forbidden`.

**Verifikasi.** `dotnet build`, unit test `EmployeeProfileChange`, dan uji langsung via Swagger/browser.

**Risiko.** Jika database dev/staging belum memiliki `MstWorkflowDefinition` aktif untuk tipe referensi `EmployeeProfileChange`, panggilan `SubmitAsync` akan menolak sampai master workflow diaktifkan; perlu diperiksa di langkah verifikasi.

---

### FIX-HRD-034-02 — Tambah method service frontend untuk siklus transaksi penuh

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-034-02`, `ISS-HRD-034-T1` |
| **Area** | Frontend |
| **Jenis perubahan** | Source frontend (`service`) |
| **Berkas yang diubah** | `src/lib/services/hr/workforce-core-cross-employee-service.js` (baris 115–187) |
| **Radius dampak** | Dipakai oleh `employee-profile-changes-view.jsx` dan `employee-profile-change-on-behalf-view.jsx`. |
| **Bergantung pada** | `FIX-HRD-034-01` (untuk endpoint `/{id}/submit`) |

**Langkah.**

1. Tambahkan method `submitProfileChange(id, payload)` → `POST ${PROFILE_CHANGES_URL}/${id}/submit`.
2. Tambahkan method `decideVerification(id, verificationId, payload)` → `POST ${PROFILE_CHANGES_URL}/${id}/verifications/${verificationId}/decision` (`multipart/form-data`: `VerificationStatus`, `VerificationNote`, opsional `EvidenceFile`).
3. Tambahkan method `applyProfileChange(id, payload)` → `POST ${PROFILE_CHANGES_URL}/${id}/apply`.
4. Tambahkan method `synchronizeProfileChangeWorkflow(id)` → `POST ${PROFILE_CHANGES_URL}/${id}/workflow/synchronize`.
5. Tambahkan method `downloadProfileChangeEvidence(id)` → `GET ${PROFILE_CHANGES_URL}/${id}/evidence/download` dengan `responseType: "blob"`.
6. Gunakan service Approval Inbox existing (`src/lib/services/hr/approval-inbox-service.js` atau tambahkan wrapper menuju `/v1/corporate/human-resource/approval-inbox/${assignmentId}/approve|reject|request-revision`) tanpa menduplikasi logika Axios.

**Acceptance criteria.**

1. Seluruh method memakai `InstanceAxios` (membawa Bearer JWT otomatis) dan `unwrap(res)` konsisten dengan file service existing.
2. `npm run lint:errors` lulus 0 error.

**Verifikasi.** `npm run lint:errors` dan uji panggilan pada `FIX-HRD-034-03`.

**Risiko.** Rendah; hanya menambah method baru tanpa mengubah signature method lama.

---

### FIX-HRD-034-03 — Lengkapi modal transaksi `employee-profile-changes-view.jsx`

| | |
| --- | --- |
| **Menutup** | `ISS-HRD-034-02`, `ISS-HRD-034-03`, `ISS-HRD-034-T1` |
| **Area** | Frontend |
| **Jenis perubahan** | Source frontend (`view`) |
| **Berkas yang diubah** | `src/components/view/hr/workforce-core/employee-profile-changes-view.jsx` |
| **Radius dampak** | Layar **Administrasi Kepegawaian → Perubahan Data Karyawan**. |
| **Bergantung pada** | `FIX-HRD-034-01`, `FIX-HRD-034-02` |

**Langkah.**

1. Saat `handleOpenDetail(row)` dipanggil, muat paralel `getEmployeeProfileChangeById(row.id)` dan `getEmployeeProfileChangeWorkflow(row.id)`.
2. Perbaiki pengecekan `isSelfRequest` agar membandingkan `currentUser.id` terhadap `detailData?.requestedByUserId`, `detailData?.createBy`, `selectedItem?.requestedByUserId`, serta `currentUser.workforceProfileId` terhadap `detailData?.submittedByWorkforceProfileId` dan `detailData?.workforceProfileId`.
3. Ganti tautan `<a href>` unduh bukti dengan tombol `BaseButton` yang memanggil `downloadProfileChangeEvidence(id)` lalu memicu unduhan blob browser secara aman.
4. Tambahkan aksi per tahap di modal:
   - Status `Draft` / `NeedRevision` & pemohon: tombol **Ajukan ke Verifikasi**.
   - Status `Submitted` & `!isSelfRequest`: tombol **Mulai Verifikasi HRD**.
   - Status `UnderVerification` & `!isSelfRequest`: tabel `detailData.verifications` dengan kolom Nama Item, Status, Catatan, dan tombol **Verifikasi**, **Minta Revisi**, **Tolak** (input catatan wajib untuk Revisi/Tolak).
   - Semua verifikasi `Verified` & terdapat assignment aktif milik pengguna login pada `workflowLink.workflow.steps`: tampilkan panel keputusan workflow dengan tombol **Setujui**, **Minta Revisi**, dan **Tolak**.
   - Status `Approved`: tombol **Terapkan ke Data Pegawai** (`POST /{id}/apply`).
   - Jika `!workflowLink.isSynchronized`: tombol **Sinkronkan Workflow**.
5. Setelah setiap aksi berhasil, muat ulang detail, workflow, daftar tabel, dan kartu ringkasan (sehingga badge status dan penghitung di atas halaman langsung terbarui).

**Acceptance criteria.**

1. "Yudha" mengajukan perubahan nomor telepon atas nama "Citra" → muncul di daftar dengan status **Diajukan**. Saat Yudha membuka rinciannya, tampil peringatan *Anti-Self-Approval* dan tidak ada tombol verifikasi/setujui.
2. "Hartini" (bukan pemohon) membuka rincian → bisa mengunduh bukti lampiran tanpa 401 → klik **Mulai Verifikasi HRD** → verifikasi item detail dan verifikasi final → klik **Setujui** → klik **Terapkan ke Data Pegawai** (jika belum auto-apply) → status menjadi **Diterapkan**, dan nomor telepon di profil "Citra" berubah sesuai nilai baru.
3. Jika "Hartini" memilih **Tolak** atau **Minta Revisi** tanpa catatan, layar menolak sebelum mengirim ke server dengan pesan isian wajib.

**Verifikasi.** `npm run lint:errors`, `npm run build`, dan uji live browser langkah S-30 ujung-ke-ujung dengan dua akun berbeda (pemohon ≠ verifikator/penyetuju).

**Risiko.** Struktur DTO `workflowLink.workflow.steps` harus dicocokkan persis terhadap `WorkflowInstanceDetailResponse` saat implementasi agar pencocokan `assignmentId` milik `currentUser.id` akurat (termasuk skenario delegasi persetujuan).

---

## 5. Urutan pengerjaan

```text
K-034-01 (konfirmasi fallback bila master workflow kosong)
└── FIX-HRD-034-01   BELUM DIKERJAKAN
    └── FIX-HRD-034-02   BELUM DIKERJAKAN
        └── FIX-HRD-034-03   BELUM DIKERJAKAN
```

---

## 6. Keputusan pemilik yang dibutuhkan

| No | Keputusan | Pilihan | Rekomendasi | Menahan perbaikan |
| ---: | --- | --- | --- | --- |
| K-034-01 | Perilaku `CreateOnBehalf` bila master definisi workflow `EmployeeProfileChange` belum aktif | (1) Tolak atomik `422` dengan pesan jelas / (2) Simpan `Submitted` tanpa workflow | **Opsi (1)** — menjaga integritas Kotak Masuk Persetujuan | `FIX-HRD-034-01` |

---

## 7. Dokumen hulu yang ikut direvisi

Tidak ada perubahan keputusan produk — perbaikan ini justru menyelaraskan implementasi dengan `HRD-DEC-052` dan `PROFILE_CHANGE_IS_TRANSACTION_PAGE`. Hanya perlu mencantumkan endpoint baru `POST /{id}/submit` pada `contracts/api-contract.md` setelah `FIX-HRD-034-01` disetujui.

---

## 8. Verifikasi menyeluruh

1. Ajukan perubahan data kontak atas nama pegawai menggunakan akun Staf HR (mis. `yudha`) lengkap dengan berkas bukti PDF.
2. Verifikasi status langsung `Diajukan` (`Submitted`), bukan `Draf`.
3. Buka dengan akun `yudha` → pastikan peringatan Anti-Self-Approval tampil dan aksi verifikasi terkunci.
4. Buka dengan akun Manajer HR (`hartini`) → unduh berkas bukti berhasil → klik **Mulai Verifikasi HRD** → klik **Verifikasi** pada detail dan verifikasi final → klik **Setujui** → pastikan perubahan **Diterapkan** ke master pegawai dan muncul di riwayat perubahan.
5. Ulangi sekali lagi untuk skenario **Tolak** dan **Minta Revisi** → pastikan catatan wajib dan status berubah benar.

---

## 9. Riwayat

| Tanggal | Perubahan | Oleh |
| --- | --- | --- |
| 2026-12-11 | Rencana dibuat, 3 perbaikan, menunggu persetujuan pemilik | `diagnose-module-issue` |
| 2026-12-11 | Disetujui pemilik (`K-034-01` = Opsi 1) dan seluruh 3 perbaikan (`FIX-HRD-034-01` s.d. `03`) diimplementasikan & diverifikasi (`dotnet build` 0 error, QBE PASS, CSS 0 temuan, ESLint 0 error, `npm run build` PASS) | `build-module-backend` & `build-module-frontend` |

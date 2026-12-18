# ISSUE-036 — Langkah Nyatakan Mandiri (S-12) terblokir karena jabatan Kepala Ruangan belum memiliki izin `WorkforcePreceptorship`

```yaml
issue_id: ISSUE-HRD-036
module_id: human-resource
submodule: null
layar: "Penerimaan & Onboarding — Pendampingan Klinis (Clinical Preceptorship)"
sumber_laporan: "PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md bagian 10.1 langkah S-12, bagian 10.3 butir D, dan bagian 10.4 butir 6 (11 Desember 2026)"
tanggal_issue: "2026-12-11"
status: DALAM_PERBAIKAN
keparahan_tertinggi: Blocker
source_sha_backend: "c619a8671117d75744dd4aeebb837ab147783a10 (MHamzah)"
source_sha_frontend: "2bd11a4f3d818a60186e5189209922cf161e9390 (HamzahV2)"
rencana_perbaikan: ../plan-repair/plan-repair-036-izin-preceptorship-kepala-ruangan-nyatakan-mandiri.md
```

---

## 1. Ringkasan

Langkah uji **S-12 (Nyatakan Mandiri)** terblokir karena jabatan **Kepala Ruangan** (dan kepala unit klinis lainnya seperti **Kepala Instalasi Farmasi**) belum diberi izin `WorkforcePreceptorship` (`Read`, `Manage`) pada kebijakan akses role (`SysAccessPolicy`). Padahal, sesuai keputusan produk `HRD-DEC-087`, **hanya Kepala Unit terkait** — tanpa bypass oleh staf SDM — yang berwenang menyatakan tenaga kesehatan baru siap praktik mandiri. Di sisi lain, pada layar rincian Pendampingan Klinis di frontend, tombol **"Nyatakan Mandiri"** tetap tampil untuk staf SDM yang memiliki `WorkforcePreceptorship:Manage` lalu gagal `403 Forbidden` saat dikirim, karena layar hanya memeriksa izin global tanpa memeriksa apakah pengguna adalah Kepala Unit dari tenaga kesehatan tersebut.

---

## 2. Laporan asli

| No. laporan | Keluhan pelapor | Lampiran / rujukan |
| --- | --- | --- |
| 10.3-D | Nyatakan Mandiri (S-12) terblokir: hanya Kepala Unit yang boleh menyatakan mandiri (`HRD-DEC-087`), tetapi jabatan Kepala Ruangan belum memiliki izin `WorkforcePreceptorship` — menunggu persetujuan penambahan izin lewat Akses Role. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md` bagian 10.1 langkah S-12 dan bagian 10.3 butir D |
| 10.4-6 (terkait) | Tombol "Nyatakan Mandiri" tampil untuk akun SDM padahal ditolak server `403 Forbidden`. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md` bagian 10.4 butir 6 |

---

## 3. Ringkasan temuan

| ID | No. laporan | Judul | Jenis | Area | Keparahan | Status bukti | ID perbaikan |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `ISS-HRD-036-01` | 10.3-D | Role Kepala Ruangan / Kepala Unit klinis belum memiliki izin `WorkforcePreceptorship: Read, Manage` | `CONFIGURATION_GAP` | Konfigurasi Akses Role | Blocker | `SUDAH-VERIFIKASI` | `FIX-HRD-036-01` |
| `ISS-HRD-036-02` | 10.4-6 | Layar Pendampingan Klinis menampilkan tombol "Nyatakan Mandiri" & "Ganti Preceptor" ke staf SDM non-kepala-unit padahal server pasti menolak `403` | `BUG` | Backend + Frontend | Medium | `SUDAH-VERIFIKASI` | `FIX-HRD-036-02` |

---

## 4. Rincian per temuan

### ISS-HRD-036-01 — Role Kepala Ruangan / Kepala Unit klinis belum memiliki izin `WorkforcePreceptorship`

| | |
| --- | --- |
| **No. laporan** | 10.3-D |
| **Jenis** | `CONFIGURATION_GAP` |
| **Area** | Konfigurasi Akses Role (`SysAccessPolicy`) |
| **Keparahan** | Blocker |
| **Status bukti** | `SUDAH-VERIFIKASI` pada `HrdClinicalPreceptorshipController.cs:36-87` dan `HrdClinicalPreceptorshipService.cs:442-447`; data kebijakan role dari laporan uji 11 Des (`PLAN-REPAIR-031` M3) |
| **Perbaikan** | `FIX-HRD-036-01` |

**Apa yang terjadi.** Tenaga kesehatan baru yang sudah memasuki fase *Didampingi* (`Accompanied`) tidak pernah bisa dinyatakan **Siap Mandiri** oleh Kepala Ruangan maupun Kepala Instalasi Farmasi: akun kepala unit tidak bisa membuka halaman Pendampingan Klinis maupun menekan **Nyatakan Mandiri** karena tertahan izin `WorkforcePreceptorship`. Sementara akun SDM juga ditolak server karena aturan keselamatan klinis `HRD-DEC-087` melarang bypass oleh HRD. Hasilnya adalah kebuntuan (*deadlock* akses): tidak ada satu pun akun operasional (selain Super Admin) yang dapat menyelesaikan S-12.

**Kenapa terjadi.**

Rantai sebab:
- `Areas/Corporate/HumanResource/LifecycleManagement/Controllers/HrdClinicalPreceptorshipController.cs:38, 47, 56, 73` mewajibkan `[AccessPermission("WorkforcePreceptorship", "Read")]` untuk melihat dan `[AccessPermission("WorkforcePreceptorship", "Manage")]` untuk mengganti preceptor (`PUT /{id}/preceptor`) dan menyatakan mandiri (`POST /{id}/declare-independent`).
- Di dalam `Areas/Corporate/HumanResource/LifecycleManagement/Services/HrdClinicalPreceptorshipService.cs:442-447`, server juga memverifikasi kepemilikan unit secara ketat:

```csharp
var managedUnits = await GetManagedUnitIdsAsync(user, cancellationToken);
if (!managedUnits.Contains(p.OrganizationUnitId))
{
    return RecruitmentResult<ClinicalPreceptorshipResponse>.Forbidden(
        "Pernyataan Siap Mandiri hanya dapat dilakukan oleh Kepala Unit terkait tanpa persetujuan HRD (HRD-DEC-087).");
}
```

- ← Sebab langsung: pada pengaturan Akses Role saat ini (`SysAccessPolicy`), penambahan izin pada `PLAN-REPAIR-031` M3 baru mencakup `WorkforceOnboardingCase` dan `Employee:Read` untuk Kepala Ruangan & Kepala Instalasi Farmasi, belum mencakup `WorkforcePreceptorship`.
- ← Akar: kebijakan izin role untuk kepala unit klinis belum mencakup seluruh resource operasional yang kewenangannya memang berada di kepala unit menurut `HRD-DEC-087`.

**Apakah ini menyimpang dari desain?** Bukan cacat aturan backend — justru aturan `HRD-DEC-087` di backend sudah benar. Yang kurang adalah konfigurasi hak akses (`CONFIGURATION_GAP`) pada role kepala unit klinis.

**Dampak nyata.** Contoh: Ns. Citra Lestari sudah melewati masa pendampingan klinis di IGD dan dinyatakan kompeten oleh preceptor serta Kepala Ruangan IGD. Namun Kepala Ruangan IGD tidak dapat mengesahkan status **Mandiri** di sistem, sehingga Citra selamanya dianggap berstatus **Didampingi** pada penjadwalan dinas (`HRD-DEC-087` / `ACCOMPANIED_STAFF_RULE`).

**Rekomendasi.** Atas persetujuan pemilik (`K-036-01`), tambahkan izin `WorkforcePreceptorship: Read, Manage` untuk jabatan **Kepala Ruangan** dan **Kepala Instalasi Farmasi** (serta kepala unit klinis lain yang membawahi tenaga kesehatan seperti Kepala Keperawatan/Kepala Instalasi bila relevan) melalui mekanisme resmi Akses Role (`POST administrator/setting/role-access/policies`) tanpa mengubah aturan keselamatan `HRD-DEC-087` di backend.

---

### ISS-HRD-036-02 — Tombol "Nyatakan Mandiri" tetap tampil untuk staf SDM padahal ditolak server `403`

| | |
| --- | --- |
| **No. laporan** | 10.4-6 (bagian akhir) |
| **Jenis** | `BUG` |
| **Area** | Backend + Frontend |
| **Keparahan** | Medium |
| **Status bukti** | `SUDAH-VERIFIKASI` pada `clinical-preceptorship-detail-view.jsx:12` dan `HrdClinicalPreceptorshipService.cs:442-447` |
| **Perbaikan** | `FIX-HRD-036-02` |

**Apa yang terjadi.** Ketika petugas SDM (mis. `yudha` atau `hartini`) membuka rincian Pendampingan Klinis, tombol **"Nyatakan Mandiri"** tetap tampil dan dapat diklik; petugas mengisi tanggal, catatan evaluasi, dan mengunggah PDF bukti, tetapi begitu menekan **"Tetapkan Mandiri"**, server menolak `403 Forbidden` (*"Pernyataan Siap Mandiri hanya dapat dilakukan oleh Kepala Unit terkait tanpa persetujuan HRD (HRD-DEC-087)"*).

**Kenapa terjadi.**

- `src/components/view/hr/lifecycle/clinical-preceptorship-detail-view.jsx:12`:
  `const canDeclareIndependent = canManage && info?.preceptorshipStatus === 2;`
- Layar hanya memeriksa izin role `WorkforcePreceptorship:Manage`, tidak mengetahui apakah pengguna yang login adalah Kepala Unit dari `info.organizationUnitId`.
- Backend (`ClinicalPreceptorshipResponse`) belum mengembalikan flag kapabilitas aksi kontekstual (seperti `CanDeclareIndependent` dan `CanChangePreceptor`) yang dihitung langsung dari `GetManagedUnitIdsAsync(user).Contains(p.OrganizationUnitId)`.

**Apakah ini menyimpang dari desain?** Ya (`BUG` UX / prinsip ke-4 validasi layar mencerminkan aturan server).

**Dampak nyata.** Staf SDM membuang waktu mengisi formulir dan mengunggah berkas untuk tindakan yang sejak awal bukan kewenangannya.

**Rekomendasi.** Tambahkan properti boolean `CanChangePreceptor` dan `CanDeclareIndependent` pada DTO respons detail Pendampingan Klinis (dihitung di backend berdasarkan `managedUnits.Contains(p.OrganizationUnitId)` dan status preceptorship), lalu `clinical-preceptorship-detail-view.jsx` menyembunyikan tombol (dan menampilkan catatan informatif *"Hanya Kepala Unit terkait yang dapat menetapkan status Mandiri"*) jika flag bernilai `false`.

---

## 5. Tanya-jawab pelapor

> **T:** Apa yang perlu dilakukan untuk membuka blokir S-12 Nyatakan Mandiri?
>
> **J:** Dua langkah: (1) setelah Anda menyetujui `K-036-01`, tambahkan izin `WorkforcePreceptorship: Read, Manage` pada role Kepala Ruangan dan kepala unit klinis terkait lewat Akses Role; (2) perbaiki tampilan tombol di layar Pendampingan Klinis agar hanya muncul bagi Kepala Unit yang berwenang sehingga staf SDM tidak lagi terjebak galat 403.

---

## 6. Temuan tambahan

Tidak ada temuan tambahan di luar `ISS-HRD-036-01` dan `ISS-HRD-036-02` (catatan terkait label preceptor di dialog onboarding dan hapus template onboarding dicatat terpisah pada `ISSUE-HRD-037`).

---

## 7. Pertanyaan dan keputusan yang dibutuhkan

**Untuk pelapor:** Tidak ada.

**Untuk pemilik:**

| No | Keputusan | Pilihan | Rekomendasi | Menahan perbaikan |
| ---: | --- | --- | --- | --- |
| K-036-01 | Jabatan kepala unit mana saja yang disetujui menerima izin `WorkforcePreceptorship: Read, Manage`? | (1) Kepala Ruangan + Kepala Instalasi Farmasi / (2) Seluruh jabatan Kepala Unit/Instalasi klinis yang terdaftar di `SysAccessPolicy` / (3) Hanya Kepala Ruangan | **Opsi (1)** untuk membuka S-12 segera (konsisten dengan `PLAN-REPAIR-031` M3), atau **Opsi (2)** bila sekalian merapikan seluruh kepala unit klinis sebelum go-live | `FIX-HRD-036-01` |

---

## 8. Catatan pola

- Pola berulang: ketika sebuah fitur menerapkan *dua lapis otorisasi* (izin role `[AccessPermission]` + cakupan unit manajerial `GetManagedUnitIdsAsync`), frontend tidak cukup memeriksa `can(permission)` saja. Pola terbaik (yang sudah dipakai di `OnboardingCaseDetailResponse` via `ActorCapabilities`) adalah backend selalu mengembalikan boolean kapabilitas aksi kontekstual (`CanDeclareIndependent`) agar UI 100% sinkron dengan aturan server.

---

## 9. Riwayat dokumen

| Tanggal | Perubahan | Oleh |
| --- | --- | --- |
| 2026-12-11 | Dokumen issue dibuat dari temuan S-12 / 10.3 butir D & 10.4 butir 6 | `diagnose-module-issue` |

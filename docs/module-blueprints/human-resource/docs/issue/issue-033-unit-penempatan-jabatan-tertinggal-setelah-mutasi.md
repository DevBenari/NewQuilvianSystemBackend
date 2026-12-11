# ISSUE-033 — Unit penempatan jabatan tertinggal di unit lama setelah SK Mutasi diterapkan

```yaml
issue_id: ISSUE-HRD-033
module_id: human-resource
submodule: null
layar: "Penempatan, Mutasi & Promosi — Surat Keputusan Kepegawaian (SK), Penempatan Jabatan, dan Uraian Tugas Pegawai"
sumber_laporan: "PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md bagian 10.3 butir A (11 Desember 2026)"
tanggal_issue: "2026-12-11"
status: TERBUKA
keparahan_tertinggi: High
source_sha_backend: "c619a8671117d75744dd4aeebb837ab147783a10 (MHamzah)"
source_sha_frontend: "2bd11a4f3d818a60186e5189209922cf161e9390 (HamzahV2)"
rencana_perbaikan: ../plan-repair/plan-repair-033-unit-penempatan-jabatan-tertinggal-setelah-mutasi.md
```

---

## 1. Ringkasan

Saat Surat Keputusan (SK) Mutasi unit kerja diterapkan, sistem hanya memperbarui catatan penempatan organisasi pegawai, tetapi membiarkan catatan penempatan jabatan tetap menunjuk ke unit lama. Lebih lanjut, ketika pegawai tersebut kemudian menerima SK Rotasi atau Promosi tanpa mengisi ulang unit tujuan, sistem menyalin unit lama dari catatan jabatan sebelumnya alih-alih mengikuti unit organisasi aktif terbaru. Dampaknya, data penempatan organisasi dan penempatan jabatan menjadi saling bertentangan, dan layar **Uraian Tugas Pegawai** menampilkan unit lama yang sudah tidak sesuai dengan penempatan kerja pegawai saat ini. Ini adalah **cacat kode (`BUG`)** pada layanan penerapan SK di backend yang menyimpang dari prinsip satu sumber kebenaran penempatan (`HRD-DEC-047`).

---

## 2. Laporan asli

| No. laporan | Keluhan pelapor | Lampiran / rujukan |
| --- | --- | --- |
| 10.3-A | Sesudah SK Mutasi diterapkan, penempatan jabatan pegawai uji tetap ber-unit IGD sehingga layar Uraian Tugas menampilkan IGD (bukan Instalasi Rawat Inap); SK Rotasi dan Promosi berikutnya ikut menyalin unit lama tersebut. | `PLANNING_UJI_CREATE_SIKLUS_KEPEGAWAIAN.md` bagian 10.1 langkah S-22, S-23, S-25 dan bagian 10.3 butir A |

---

## 3. Ringkasan temuan

| ID | No. laporan | Judul | Jenis | Area | Keparahan | Status bukti | ID perbaikan |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `ISS-HRD-033-01` | 10.3-A | SK Mutasi unit tanpa ganti jabatan tidak memperbarui `WfpPositionAssignment` | `BUG` | Backend | High | `SUDAH-VERIFIKASI` | `FIX-HRD-033-01` |
| `ISS-HRD-033-02` | 10.3-A | SK Rotasi/Promosi menyalin unit/departemen usang dari `activePos` alih-alih penempatan organisasi aktif | `BUG` | Backend | High | `SUDAH-VERIFIKASI` | `FIX-HRD-033-01` |

---

## 4. Rincian per temuan

### ISS-HRD-033-01 — SK Mutasi unit tanpa ganti jabatan tidak memperbarui `WfpPositionAssignment`

| | |
| --- | --- |
| **No. laporan** | 10.3-A (bagian pertama) |
| **Jenis** | `BUG` |
| **Area** | Backend (`WorkforceCore`) |
| **Keparahan** | High |
| **Status bukti** | `SUDAH-VERIFIKASI` pada source backend commit `c619a867` |
| **Perbaikan** | `FIX-HRD-033-01` |

**Apa yang terjadi.** Ketika seorang perawat dimutasi dari unit IGD ke Instalasi Rawat Inap dengan jabatan yang tetap sama, SK Mutasi memang berhasil diterapkan dan memindahkan catatan penempatan organisasi ke Instalasi Rawat Inap. Namun, catatan penempatan jabatan pegawai tersebut tetap tercatat di IGD. Akibatnya, saat petugas SDM atau kepala unit membuka layar **Uraian Tugas Pegawai**, sistem tetap menampilkan unit kerja pegawai di IGD.

**Kenapa terjadi.**

Rantai sebab:
- Layar **Uraian Tugas Pegawai** memanggil `GET api/v1/corporate/human-resource/workforce-core/employees/{workforceProfileId}/effective-job-description` yang membaca `OrganizationUnitName` dan `DepartmentName` dari tabel `WfpPositionAssignment` (`WorkforceCoreCrossEmployeeQueryService.cs:758-775`).
- ← Sebab langsung: saat SK diterapkan di `Areas/Corporate/HumanResource/WorkforceCore/Services/HrdPersonnelActionOrderService.cs:677-734`, blok pembaruan penempatan organisasi berjalan bila `TargetOrganizationUnitId` atau `TargetDepartmentId` terisi, tetapi blok pembaruan penempatan jabatan (`line 707`) hanya dijalankan bila `order.TargetPositionId.HasValue`. Pada SK Mutasi unit saja, `TargetPositionId` bernilai `null`, sehingga `WfpPositionAssignment` sama sekali tidak disentuh.
- ← Akar: metode `ApplyOrderAssignmentsAsync` memperlakukan penempatan organisasi dan penempatan jabatan sebagai dua blok `if` terpisah tanpa menyinkronkan perubahan unit/departemen ke baris penempatan jabatan utama yang masih aktif.

Potongan kode (`Areas/Corporate/HumanResource/WorkforceCore/Services/HrdPersonnelActionOrderService.cs:676-709`):

```csharp
// 1. Organization Assignment
if (order.TargetOrganizationUnitId.HasValue || order.TargetDepartmentId.HasValue)
{
    ...
    _dbContext.WfpOrganizationAssignments.Add(newOrg);
}

// 2. Position Assignment
if (order.TargetPositionId.HasValue)
{
```

**Apakah ini menyimpang dari desain?** Ya (`BUG`). Keputusan `HRD-DEC-047` dan catatan `AUD-HRD07-09` pada `WorkforceCoreCrossEmployeeQueryService.cs:756` menetapkan `WfpPositionAssignment` sebagai sumber kebenaran (*source of truth*) untuk posisi dan unit kerja efektif per tanggal acuan. Membiarkan `WfpPositionAssignment` tertinggal di unit lama melanggar konsistensi data penempatan efektif.

**Dampak nyata.** Contoh: Ns. Citra Lestari (Perawat Pelaksana) dimutasi dari IGD ke Instalasi Rawat Inap per 1 Januari 2027 lewat SK Mutasi. Saat auditor akreditasi RS mengecek Uraian Tugas per 5 Januari 2027, sistem masih menulis unit kerja Citra di IGD, sehingga data SDM tidak sinkron dengan jadwal dinas dan struktur ruangan.

**Rekomendasi.** Saat SK mengubah unit atau departemen (`TargetOrganizationUnitId` atau `TargetDepartmentId` terisi) meskipun jabatan tidak berubah (`TargetPositionId == null`) dan pegawai sudah memiliki penempatan jabatan utama aktif (`activePos != null`), tutup `activePos` lama dan buka baris `WfpPositionAssignment` baru dengan `PositionId` yang sama tetapi `OrganizationUnitId` dan `DepartmentId` mengikuti penempatan organisasi baru. Rincian lengkap pada `PLAN-REPAIR-HRD-033`.

---

### ISS-HRD-033-02 — SK Rotasi/Promosi menyalin unit/departemen usang dari `activePos` alih-alih penempatan organisasi aktif

| | |
| --- | --- |
| **No. laporan** | 10.3-A (bagian kedua) |
| **Jenis** | `BUG` |
| **Area** | Backend (`WorkforceCore`) |
| **Keparahan** | High |
| **Status bukti** | `SUDAH-VERIFIKASI` pada source backend commit `c619a867` |
| **Perbaikan** | `FIX-HRD-033-01` |

**Apa yang terjadi.** Jika setelah SK Mutasi (atau perubahan penempatan organisasi apa pun), pegawai mendapat SK Rotasi atau SK Promosi yang hanya mengisi jabatan tujuan tanpa mengisi ulang unit/departemen tujuan, penempatan jabatan baru yang terbentuk tetap mewarisi unit lama yang keliru.

**Kenapa terjadi.**

Rantai sebab:
- Baris `WfpPositionAssignment` baru hasil SK Rotasi/Promosi tetap ber-unit IGD padahal `WfpOrganizationAssignment` aktif sudah berada di Instalasi Rawat Inap.
- ← Sebab langsung: `Areas/Corporate/HumanResource/WorkforceCore/Services/HrdPersonnelActionOrderService.cs:717-723` memakai `activePos?.OrganizationUnitId` dan `activePos?.DepartmentId` sebagai nilai cadangan (*fallback*), bukan nilai dari `newOrg` (jika baru dibuat pada SK yang sama) atau `activeOrg` (penempatan organisasi utama yang aktif).
- ← Akar: penulis blok `Position Assignment` hanya merujuk variabel `activePos` dan tidak membaca hasil resolusi penempatan organisasi (`newOrg` / `activeOrg`).

Potongan kode (`Areas/Corporate/HumanResource/WorkforceCore/Services/HrdPersonnelActionOrderService.cs:717-725`):

```csharp
var newPos = new WfpPositionAssignment
{
    WorkforceProfileId = profileId,
    PositionId = order.TargetPositionId.Value,
    OrganizationUnitId = order.TargetOrganizationUnitId ?? activePos?.OrganizationUnitId,
    DepartmentId = order.TargetDepartmentId ?? activePos?.DepartmentId,
    AssignmentType = "Substantive",
    IsPrimary = true,
    EffectiveStartDate = effectiveDate,
```

**Apakah ini menyimpang dari desain?** Ya (`BUG`). Penempatan organisasi utama adalah acuan resmi unit/departemen pegawai; penempatan jabatan baru tidak boleh menimpa atau mempertahankan unit yang sudah berakhir masa berlakunya.

**Dampak nyata.** Contoh: setelah Ns. Citra Lestari pindah ke Instalasi Rawat Inap, ia dipromosikan menjadi Kepala Ruangan. Karena form SK Promosi hanya mengubah jabatan menjadi Kepala Ruangan, sistem menulis "Kepala Ruangan — IGD" pada riwayat jabatan dan Uraian Tugas, padahal ia memimpin Instalasi Rawat Inap.

**Rekomendasi.** Hitung `resolvedOrgUnitId` dan `resolvedDepartmentId` satu kali di awal `ApplyOrderAssignmentsAsync` dengan urutan prioritas: target SK → `newOrg` / `activeOrg` (plus turunan `DepartmentId` dari `MstOrganizationUnit` bila `TargetOrganizationUnitId` diisi tanpa `TargetDepartmentId`) → `activePos` hanya bila `activeOrg` tidak ada.

---

## 5. Tanya-jawab pelapor

> **T:** Apakah perlu dibuat Plan & Repair agar unit penempatan jabatan ikut penempatan organisasi saat SK diterapkan?
>
> **J:** Ya, perbaikan ini berjenis `BUG` dengan keparahan `High` karena menyebabkan ketidaksinkronan data penempatan yang langsung tampil salah di Uraian Tugas dan riwayat jabatan. Perbaikannya terisolasi di backend (`HrdPersonnelActionOrderService.cs`) tanpa memerlukan perubahan skema database (tanpa migration).

---

## 6. Temuan tambahan

### ISS-HRD-033-T1 — Penutupan `EffectiveEndDate = effectiveDate.AddDays(-1)` saat dua SK diterapkan pada tanggal efektif yang sama

| | |
| --- | --- |
| **No. laporan** | Tambahan (juga tercatat di temuan minor 10.4 #10) |
| **Jenis** | `BUG` |
| **Area** | Backend (`WorkforceCore`) |
| **Keparahan** | Medium |
| **Status bukti** | `SUDAH-VERIFIKASI` pada `HrdPersonnelActionOrderService.cs:681, 711, 745` |
| **Perbaikan** | `FIX-HRD-033-02` |
| **Kenapa dicantumkan** | Berada di metode yang sama (`ApplyOrderAssignmentsAsync`) yang sedang disentuh oleh `FIX-HRD-033-01`; ketika SK Mutasi dan SK Promosi diterapkan pada tanggal efektif yang sama (11 Des 2026), baris lama ditutup menjadi `EffectiveEndDate = 10 Des 2026` (lebih awal dari `EffectiveStartDate = 11 Des 2026`), sehingga rentang tanggal tampil terbalik (`11 Des 2026 – 10 Des 2026`) dan query berbasis rentang tanggal `EffectiveStartDate <= targetDate && EffectiveEndDate >= targetDate` menjadi rentan anomali. |

**Apa yang terjadi.** Jika pegawai mengalami dua SK pada hari yang sama (misalnya penempatan awal lalu mutasi di hari yang sama), catatan penempatan lama tercatat memiliki tanggal selesai satu hari *sebelum* tanggal mulainya sendiri.

**Kenapa terjadi.** `HrdPersonnelActionOrderService.cs:681`, `711`, dan `745` menulis `effectiveDate.AddDays(-1)` tanpa batas bawah `EffectiveStartDate` baris yang ditutup.

**Rekomendasi.** Gunakan batas bawah `var closedEndDate = effectiveDate > active.EffectiveStartDate ? effectiveDate.AddDays(-1) : active.EffectiveStartDate;` (dan saat query tanggal acuan pada `GetEmployeeEffectiveJobDescriptionAsync`, urutkan `.OrderByDescending(x => x.EffectiveStartDate).ThenByDescending(x => x.IsActive).ThenByDescending(x => x.CreateDateTime)` agar baris terbaru pada hari yang sama yang selalu menang).

---

## 7. Pertanyaan dan keputusan yang dibutuhkan

**Untuk pelapor:** Tidak ada — seluruh bukti sudah terverifikasi langsung pada source.

**Untuk pemilik:**

| No | Keputusan | Pilihan | Rekomendasi | Menahan perbaikan |
| ---: | --- | --- | --- | --- |
| K-033-01 | Apakah data penempatan jabatan yang telanjur tidak sinkron di DB dev (jika ada pegawai nyata selain data uji) perlu diperbaiki lewat skrip koreksi terpisah atau cukup berlaku maju untuk SK baru? | (1) Berlaku maju untuk SK baru saja / (2) Berlaku maju + jalankan audit koreksi data | **Opsi (1)** untuk implementasi kode sekarang; data uji "Uji Siklus" akan dibersihkan terpisah sebelum go-live | Tidak menahan `FIX-HRD-033-01` dan `FIX-HRD-033-02` |

---

## 8. Catatan pola

- Pola yang berulang di modul `WorkforceCore`: penempatan organisasi (`WfpOrganizationAssignment`), penempatan jabatan (`WfpPositionAssignment`), dan mirror profil (`MstWorkforceProfile`) disimpan pada tiga tabel berbeda. Setiap aksi yang memutasi salah satunya wajib lewat satu titik sinkronisasi terpusat di `HrdPersonnelActionOrderService.ApplyOrderAssignmentsAsync` (bukan memperbarui sebagian saja).
- Pencegahan: tambahkan unit test layanan untuk tiga skenario sekaligus: (1) SK Mutasi unit saja, (2) SK Mutasi diikuti SK Rotasi/Promosi tanpa isi ulang unit, dan (3) dua SK pada tanggal efektif yang sama.

---

## 9. Riwayat dokumen

| Tanggal | Perubahan | Oleh |
| --- | --- | --- |
| 2026-12-11 | Dokumen issue dibuat dari temuan 10.3 butir A dan verifikasi source backend | `diagnose-module-issue` |

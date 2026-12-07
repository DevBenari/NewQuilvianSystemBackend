# Laporan Perubahan Backend — `FIN-WFP-UAT-BE-001`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FIN-WFP-UAT-BE-001` |
| Judul | Audit & Penguatan Kontrak `StaffingStandard` + Kalkulasi Rekomendasi (`WFP-016`, `WFP-008`, `WFP-015`) |
| Slice | `S-D1` — Perencanaan Tenaga Kerja (*Perencanaan Strategis SDM*) |
| Roadmap | [`docs/module-blueprints/human-resource/roadmap/backend-roadmap.md`](../../roadmap/backend-roadmap.md) §38 (pelengkap [`BE-HRD-035`](BE-HRD-035.md)) |
| Trace | `HRD-DEC-058`, `HRD-DEC-060`, `WFP-008`, `WFP-015`, `WFP-016`, `FR-HRD-092..095`, `VR-WFP-01..07`, [`api-contract.md` §13 & §39](../../contracts/api-contract.md) |
| Contract version | `v7` (§13 `approved` 2026-11-03) + amandemen aditif `§39` (`NO MIGRATION`) |
| Dependency | `BE-HRD-029` ✅, `BE-HRD-030` ✅, `BE-HRD-034` ✅, `BE-HRD-035` ✅ |
| Klasifikasi | `MEDIUM` (mengubah 3 berkas DTO/service rekomendasi & standar tanpa migrasi database) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforcePlanning/{DTOs,Services}` & laporan `docs/module-blueprints/human-resource/` |
| Model | Claude Opus / Antigravity Agent |
| Commit backend saat dikerjakan | `dcff39fc996ee6158127152607e6036a3bd83308` (`MHamzah`, uncommitted working tree) |
| Tanggal | 30 November 2026 |
| Status | 🟡 **IMPLEMENTED (`dotnet build` 0 Error & `QBE Strict` 0 Violation; menunggu restart server `7184` & retest UAT)** |

---

## 1. Masalah yang diperbaiki

Pada hasil UAT dokumen [`STD-000001`](../../docs/instruksi/INSTRUKSI_AGENT_HRD_PERENCANAAN_STRATEGIS_SDM_UAT.md), pengguna mengalami gejala `WFP-016`: setelah menekan **Terapkan** dan **Hitung Rekomendasi**, hasil perhitungan menampilkan keadaan kosong *"Pilih periode lalu hitung rekomendasi."* seolah sistem gagal menghitung.

Penelusuran bukti log `Logs/quilvian-backend-20261130.json` untuk dokumen `STD-000001` (`id = a635273b-88e4-4cfa-854d-78d7349b9778`) membuktikan dua sisi masalah:

1. **Akar penyebab utama di frontend & integrasi**: Frontend mengirim `POST .../staffing-standards` (`201 Created`, `2026-11-30T04:28:15Z`), tetapi **tidak pernah mengirim `PUT .../staffing-standards/{id}`** ketika pengguna menekan **Terapkan** atau sebelum **Hitung Rekomendasi**. Akibatnya, `4x` panggilan `GET .../recommendation` (`04:47:28Z` dan `04:48:30Z–31Z`) selalu membaca standar yang masih memiliki `0` baris di database.
2. **Celah kontribusi di backend**:
   - `HrdStaffingStandardService.GetRecommendationAsync` tetap membalas `"Rekomendasi kebutuhan tenaga kerja berhasil dihitung."` dengan array `lines: []` kosong meski belum ada satu pun baris standar tersimpan, sehingga UI tidak menerima penanda eksplisit bahwa penyebab kekosongan adalah draf baris belum disimpan.
   - `HrdStaffingRecommendationService.CalculateRecommendationAsync` diam-diam mengisi nilai bawaan (`MinimumHeadcount ?? 0m`, `ratioWorkload = 1m`, `ratioStaff = 1m`, `shifts = 1`, `relief = 1m`, `StaffPerShift ?? 1m`) bila parameter baris kosong/tidak valid, alih-alih mengembalikan `RecommendedQuantity = null` dengan alasan `MissingInput` sesuai `HRD-DEC-060` (`Sistem tidak menetapkan nilai bawaan`).
   - Pada metode `WorkloadRatio`, respons rekomendasi belum mengekspos `WorkloadUnit`, periode beban yang terpakai, serta peringatan jujur bahwa satuan beban dari input (`HrdStaffingWorkloadInput`) belum terverifikasi secara terstruktur (`WFP-008`).

**Contoh konkret rumah sakit (RS MMC — Unit IGD):**
Kepala Unit IGD mengisi draf `STD-000001` untuk jabatan *Perawat IGD* dengan metode **Rasio Beban Kerja** (`1 : 10` per shift, `3` shift/hari, faktor cadangan `1,25`, satuan `Kunjungan pasien IGD per shift`), dan beban periode `2026-11-01..2026-11-30` adalah `1500`. Sebelum perbaikan, jika baris standar belum disimpan ke database (`PUT`), backend mengembalikan `lines: []` dengan pesan seolah berhasil. Jika suatu baris punya parameter rasio atau pembulatan yang belum lengkap, backend sebelumnya bisa memberi angka palsu (`0` atau menganggap `1`). Sesudah perbaikan, backend mengembalikan `hasSavedLines = false`, `savedLineCount = 0`, dan pesan eksplisit *"Belum ada baris standar tersimpan..."*, serta menampilkan perhitungan `1500 ÷ 10 × 1 = 150 per shift; 150 × 3 = 450; 450 × 1,25 = 562,5 -> 563` lengkap dengan peringatan `IsWorkloadUnitVerified = false` bila angka beban sudah terisi, atau `RecommendedQuantity = null` + `MissingInput` jika ada parameter wajib yang masih kosong.

---

## 2. Proses bisnis

1. **Pembuatan / Pembukaan Draf Standar**: Pengguna membuka atau membuat draf `StaffingStandard` untuk satu unit kerja dan tanggal berlaku mulai.
2. **Penyimpanan Draf Baris (`PUT /api/v1/.../staffing-standards/{id}`)**: Sistem memvalidasi dan menyimpan daftar baris jabatan serta aturan skill mix ke database, memperbarui `RowVersion`, lalu membersihkan `ChangeTracker` agar relasi master (`Position`, `Profession`, `Shift`, `Competency`) ikut dikembalikan utuh di respons.
3. **Permintaan Kalkulasi Rekomendasi (`GET /api/v1/.../staffing-standards/{id}/recommendation?periodStartDate=...`)**:
   - **Jalur normal (ada baris tersimpan dan lengkap)**: `HrdStaffingRecommendationService` membaca baris aktif standar, mengambil `HrdStaffingWorkloadInput` yang rentang tanggalnya mencakup `periodStartDate`, memeriksa kelengkapan parameter wajib per metode (`FixedMinimum`, `WorkloadRatio`, `ServiceCoverage`) serta `RoundingMethod`, menghitung kebutuhan tanpa nilai bawaan diam-diam, menyertakan rincian langkah perhitungan (`Breakdown`) dan penanda satuan input belum terverifikasi (`IsWorkloadUnitVerified = false`, `WorkloadUnitWarning`).
   - **Jalur tidak normal 1 (belum ada baris tersimpan)**: Respons mengembalikan `HasSavedLines = false`, `SavedLineCount = 0`, `StatusMessage = "Belum ada baris standar tersimpan. Tambahkan baris jabatan dan klik Simpan Draf terlebih dahulu."`, dan `Lines = []`.
   - **Jalur tidak normal 2 (parameter wajib atau angka beban periode belum lengkap)**: Baris tetap tampil dengan `RecommendedQuantity = null`, `Breakdown = null`, dan `MissingInput` menjelaskan tepat bagian yang kurang (`"angka beban belum diisi"`, `"faktor cadangan belum dipilih atau kurang dari 1,00"`, `"cara pembulatan belum dipilih"`, dsb.).
   - **Jalur tidak normal 3 (`WorkloadAnalysis`)**: Mengembalikan `RecommendedQuantity = null` dan `MissingInput = "Metode Analisis Beban Kerja belum didukung"`.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `Areas/Corporate/HumanResource/WorkforcePlanning/DTOs/StaffingStandardDtos.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdStaffingRecommendationService.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdStaffingStandardService.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Controllers/HrdStaffingStandardController.cs`
- `Logs/quilvian-backend-20261130.json`
- `docs/module-blueprints/human-resource/docs/instruksi/INSTRUKSI_AGENT_HRD_PERENCANAAN_STRATEGIS_SDM_UAT.md`

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/HumanResource/WorkforcePlanning/DTOs/StaffingStandardDtos.cs` | Menambahkan properti aditif `HasSavedLines`, `SavedLineCount`, dan `StatusMessage` pada `StaffingRecommendationResponse`, serta `WorkloadUnit`, `WorkloadInputId`, `WorkloadPeriodStartDate`, `WorkloadPeriodEndDate`, `WorkloadValueUsed`, `IsWorkloadUnitVerified`, dan `WorkloadUnitWarning` pada `StaffingLineRecommendationResponse`. |
| `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdStaffingRecommendationService.cs` | Mengisi `HasSavedLines`, `SavedLineCount`, dan `StatusMessage` jujur; menghapus seluruh nilai bawaan diam-diam (`?? 0m`, `1m`, `?? 1m`) untuk `FixedMinimum`, `WorkloadRatio`, `ServiceCoverage`, dan `RoundingMethod`; mengisi rincian & peringatan `IsWorkloadUnitVerified = false` pada `WorkloadRatio`. |
| `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdStaffingStandardService.cs` | Menambahkan `.AsSplitQuery()` pada query multi-collection (`GetPagedListAsync`, `GetByIdAsync`, `GetEffectiveAsync`), membersihkan `ChangeTracker` setelah simpan agar relasi lookup segar saat mapping ulang, dan meneruskan `recommendation.StatusMessage` pada `GetRecommendationAsync`. |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Penambahan field opsional yang kompatibel ke belakang pada `StaffingRecommendationResponse` dan `StaffingLineRecommendationResponse`; tidak ada perubahan path atau penghapusan field lama. |
| Database | `NO MIGRATION` — tidak ada perubahan tabel, kolom, indeks, maupun data existing di database. |
| Keamanan/Auth | Tetap memakai `[Authorize]`, `[AccessPermission("WorkforceStaffingStandard", "Read")]`, dan cakupan unit Kepala Unit (`VR-WFP-38`) yang mengembalikan `404` untuk unit di luar cakupan. |

---

## 4. Dokumentasi endpoint

#### Corporate / Human Resource / Workforce Planning / Staffing Standard

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/staffing-standards` | Daftar standar per unit, versi, dan status (kini memakai `.AsSplitQuery()`) | `WorkforceStaffingStandard : Read` |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/staffing-standards/{id}` | Detail versi standar beserta baris jabatan & skill mix segar | `WorkforceStaffingStandard : Read` |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/staffing-standards/{id}/recommendation` | Menghitung rekomendasi per baris secara jujur (`HasSavedLines`, `StatusMessage`, `MissingInput`, `IsWorkloadUnitVerified`) | `WorkforceStaffingStandard : Read` |

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build NewQuilvianSystemBackend\QuilvianSystemBackend.csproj --no-restore -o "...\scratch\be-build-check"` | Berhasil (`Exit 0`, `0 Error(s)`, `0` warning di `WorkforcePlanning`, `610` warning pre-existing di area lain) | `PASS` | Output compiler setelah edit terakhir |
| `powershell -ExecutionPolicy Bypass -File "tooling\qbe\Invoke-QbeConformanceCheck.ps1" -Mode Strict` | Berhasil (`Exit 0`, `Files evaluated: 14`, `VIOLATION: 0`, `REVIEW: 0`, `INFO: 0`, `Final result: PASS`) | `PASS` | `QBE Conformance Report` WorkingTree |
| Audit log `Logs/quilvian-backend-20261130.json` | Terbukti 0 request `PUT` untuk `STD-000001` (`a635273b-...`) dan 4 request `GET .../recommendation` | `PASS` | Timestamp `2026-11-30T04:28:15Z` & `04:47–04:48Z` |
| `AUTOMATED TEST` | Tidak dijalankan sesuai kebijakan repository backend | `NOT APPLICABLE` | `AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)` |

Uji manual: `NOT RUN` (host backend lokal pada port `7184` PID `19452` masih menjalankan biner lama sebelum kompilasi ini dan tidak di-restart tanpa persetujuan pengguna).

**Tidak dijalankan:** Pengujian HTTP langsung ke endpoint hasil edit di `localhost:7184` maupun pengujian UI Chromium, karena biner proses `QuilvianSystemBackend.exe` PID `19452` belum diperbolehkan dihentikan/dibangun ulang ke `bin/` dan cabang frontend masih perlu konfirmasi user.

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Akar masalah `WFP-016` terdokumentasi dengan bukti log dan kode sumber aktual | Terpenuhi | `Logs/quilvian-backend-20261130.json` (`0x PUT`, `4x GET /recommendation` pada `a635273b-...`) + `HrdStaffingRecommendationService.cs` |
| `PUT /staffing-standards/{id}` + `GET /{id}` + `GET /recommendation` konsisten mengembalikan data tersimpan dan `MissingInput` tanpa default diam-diam | Terpenuhi di source & build; menunggu retest live | `HrdStaffingStandardService.cs`, `HrdStaffingRecommendationService.cs`, `dotnet build 0 Error(s)` |
| Tidak ada duplikasi nilai default `0`/`1` pada `FixedMinimum`, `WorkloadRatio`, `ServiceCoverage` | Terpenuhi | Penghapusan fallback `?? 0m`, `: 1m`, `?? 1m` di `HrdStaffingRecommendationService.cs` |
| QBE Conformance `-Mode Strict` lulus | Terpenuhi | `14 files evaluated`, `VIOLATION: 0`, `Final result: PASS` |
| Retest UAT Chrome (`RT-WFP-010`, `RT-WFP-011`) | Belum dijalankan | Menunggu restart server backend `7184` & penyelesaian cabang frontend (`HamzahV2` vs `QuilvianDevV2`) |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | Output build ke folder `scratch\be-build-check` bersih di area `WorkforcePlanning`; `610` warning berada di area pre-existing lain. |
| Masalah yang diketahui | `STD-000001` di database dev saat ini belum memiliki baris jabatan tersimpan sampai pengguna menyimpan draf dari UI sesudah perbaikan FE & restart BE. |
| Risiko tersisa | Proses `QuilvianSystemBackend.exe` (PID `19452`, port `7184`) masih melayani biner lama sampai disetujui untuk rebuild/restart. |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | 14 berkas `Areas/Corporate/HumanResource/WorkforcePlanning/*` dimodifikasi + laporan & dokumen HR terkait; tanpa `git commit/push/merge`. |
| Langkah berikutnya | Lanjutkan ke penyelarasan cabang frontend & restart host `7184` setelah konfirmasi user, lalu eksekusi `RT-WFP-010` dan `RT-WFP-011`. |

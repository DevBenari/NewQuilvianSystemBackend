# Laporan Perubahan Backend — `FIN-WFP-UAT-BE-003`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `FIN-WFP-UAT-BE-003` |
| Judul | Peningkatan Template Excel Manusiawi & Endpoint `import-preview` Batch Formasi Awal (`WFP-002`, `WFP-004`, `WFP-014`) |
| Slice | `S-D1` — Perencanaan Tenaga Kerja (*Perencanaan Strategis SDM*) |
| Roadmap | [`docs/module-blueprints/human-resource/roadmap/backend-roadmap.md`](../../roadmap/backend-roadmap.md) §38 (pelengkap [`BE-HRD-033`](BE-HRD-033.md)) |
| Trace | `HRD-DEC-070`, `WFP-002`, `WFP-004`, `WFP-014`, `FR-HRD-101`, `VR-WFP-11`, `VR-WFP-38`, [`api-contract.md` §13 & §39](../../contracts/api-contract.md) |
| Contract version | `v7` (§13 `approved` 2026-11-03) + amandemen aditif `§39` (`NO MIGRATION`) |
| Dependency | `BE-HRD-030` ✅, `BE-HRD-032` ✅, `BE-HRD-033` ✅ |
| Klasifikasi | `MEDIUM` (penambahan sheet referensi, dropdown validation Excel, parser & pratinjau baca-saja `import-preview`, dan guard `HospitalSiteId`) |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend/Areas/Corporate/HumanResource/WorkforcePlanning/{Controllers,DTOs,Services}` & laporan `docs/module-blueprints/human-resource/` |
| Model | Claude Opus / Antigravity Agent |
| Commit backend saat dikerjakan | `dcff39fc996ee6158127152607e6036a3bd83308` (`MHamzah`, uncommitted working tree) |
| Tanggal | 30 November 2026 |
| Status | 🟡 **IMPLEMENTED (`dotnet build` 0 Error & `QBE Strict` 0 Violation; menunggu restart server `7184` & retest UAT)** |

---

## 1. Masalah yang diperbaiki

Pada kondisi sebelumnya (`WFP-002`, `WFP-004`, `WFP-014`), alur impor batch formasi awal masih menyulitkan pengguna HRD dan manajemen RS:

1. `GET /initial-formation-batches/template` hanya menghasilkan satu lembar `Template Formasi Awal` dengan header teknis `OrganizationUnitId`, `PositionId`, `FormationQuantity`, `EffectiveStartDate` dan contoh `00000000-0000-0000-0000-000000000000` — pengguna non-programmer dipaksa mencari lalu menyalin UUID dari database/API.
2. Tidak ada endpoint pratinjau impor Excel di backend (`POST /initial-formation-batches/import-preview`) yang mampu memetakan pilihan manusiawi (`Kode — Nama`), mendeteksi baris contoh agar tidak ikut terimpor, menolak makro/formula berbahaya, dan menguji aturan `VR-WFP-11` secara baca-saja sebelum disimpan ke draf.
3. `ValidateRowsAsync` pada pembuatan dan pembaruan draf batch belum memeriksa kecocokan `HospitalSiteId` antara unit organisasi baris dengan rumah sakit header batch serta belum menyaring status `IsActive` master unit dan jabatan.

**Contoh konkret rumah sakit (RS MMC):**
Staf HRD memilih *RS MMC* lalu menekan **Unduh Template**. Berkas `Template_Formasi_Awal.xlsx` kini berisi 4 lembar: `Formasi Awal` (memiliki dropdown otomatis di kolom Unit dan Jabatan serta baris 2 bertanda `[CONTOH - JANGAN DIIMPOR]`), `Referensi Unit` (khusus unit aktif *RS MMC* dalam cakupan pengguna), `Referensi Jabatan`, dan `Petunjuk`. Pengguna memilih `IGD — Instalasi Gawat Darurat` dan `PER-IGD — Perawat IGD`, mengisi `5` dan `2026-12-01`, lalu mengunggah berkas ke **Impor Excel**. Backend membaca berkas tanpa menulis database, melewati baris contoh, mengecek tidak ada formula berbahaya maupun bentrok `VR-WFP-11`, lalu mengembalikan pratinjau baris valid siap masuk tabel draf — atau daftar error spesifik per nomor baris Excel bila ada unit yang salah RS atau jabatan ambigu lintas departemen.

---

## 2. Proses bisnis

1. **Unduh Template Terstruktur (`GET /initial-formation-batches/template?hospitalSiteId=...`)**:
   - Sistem mengecek cakupan unit pengguna (`VR-WFP-38`) dan filter `hospitalSiteId` (bila dipilih).
   - Membentuk 4 worksheet ClosedXML: `Formasi Awal` (dengan Excel `DataValidation.List` dropdown ke `Referensi Unit` & `Referensi Jabatan` serta validasi angka `> 0`), `Referensi Unit`, `Referensi Jabatan` (otomatis memberi disambiguator nama departemen/RS jika kode+nama sama di lebih dari satu departemen), dan `Petunjuk` (terproteksi baca-saja).
   - Baris ke-2 diisi penanda `[CONTOH - JANGAN DIIMPOR]` dengan gaya visual redup agar pengguna melihat contoh isian yang aman.
2. **Pratinjau Impor Excel Read-Only (`POST /initial-formation-batches/import-preview`)**:
   - **Gerbang keamanan berkas**: memeriksa non-kosong, ekstensi wajib `.xlsx`, ukuran maksimal `10 MB`, *magic bytes* ZIP (`PK`), memindai arsip `ZipArchive` untuk menolak `vbaProject.bin` (makro VBA), `externalLinks/` (tautan eksternal), serta batas total hasil dekompresi `50 MB`.
   - **Validasi batch/site opsional**: bila `batchId` disertakan, memastikan batch ada (`404`), masih `Draft`/`Returned` (`400`), dan selaras dengan `hospitalSiteId`.
   - **Pemetaan ketat per baris (maksimal `1.000` baris data)**:
     - Baris kosong dan baris contoh (`[CONTOH...]` atau UUID nol) dilewati dan dihitung di `SkippedSampleRowCount`.
     - Sel dengan formula Excel (`HasFormula` atau awalan `=`, `+`, `@`, serta `-` pada kolom teks) langsung ditolak di laporan error baris tersebut.
     - Pencocokan `Unit` dan `Jabatan` dilakukan **ketat tanpa menebak**: ID GUID exact → label `Kode — Nama` exact → kode unik → nama unik. Jika cocok dengan `>1` master aktif (misalnya kode jabatan yang sama pada 2 departemen berbeda di `MstPosition`), backend menolaknya sebagai error eksplisit pada baris itu alih-alih memilih salah satu secara acak.
   - **Validasi aturan bisnis**: kandidat baris valid diteruskan ke `ValidateRowsInternalAsync` untuk mengecek `IsActive`, kesesuaian `HospitalSiteId`, cakupan unit (`VR-WFP-38`), duplikasi dalam file, duplikasi terhadap batch aktif lain, dan duplikasi terhadap `HrdPositionFormations` (`VR-WFP-11`). Tidak ada satu pun penulisan ke database dilakukan saat preview.
3. **Pembuatan & Pembaruan Draf (`POST /` & `PUT /{id}`)**: Memakai `ValidateRowsInternalAsync` dengan `HospitalSiteId` batch sehingga konsistensi rumah sakit tetap dijaga walau pengguna mengedit form manual tanpa Excel.

---

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

- `Areas/Corporate/HumanResource/WorkforcePlanning/Controllers/HrdInitialFormationBatchController.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/IHrdInitialFormationBatchService.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdInitialFormationBatchService.cs`
- `Areas/Corporate/HumanResource/WorkforcePlanning/DTOs/InitialFormationBatchDtos.cs`
- `Repositories/Configurations/Corporate/HumanResource/MasterData/Organization/MstPositionConfiguration.cs`
- `Areas/Corporate/AssetManagement/Register/Services/AssetImportWorkbook.cs` (referensi ClosedXML repo)

### 3.2 Berkas yang berubah

| Berkas | Perubahan |
| --- | --- |
| `Areas/Corporate/HumanResource/WorkforcePlanning/DTOs/InitialFormationBatchDtos.cs` | Menambahkan `InitialFormationBatchImportPreviewResponse`, `InitialFormationBatchImportRowPreviewResponse`, dan `InitialFormationBatchImportRowErrorResponse`. |
| `Areas/Corporate/HumanResource/WorkforcePlanning/Services/IHrdInitialFormationBatchService.cs` | Menambahkan `GenerateTemplateAsync(Guid? hospitalSiteId, Guid currentUserId, CancellationToken)` dan `PreviewImportAsync(...)` tanpa memutus method lama `GenerateTemplate()`. |
| `Areas/Corporate/HumanResource/WorkforcePlanning/Services/HrdInitialFormationBatchService.cs` | Mengimplementasikan pembuatan workbook template 4 sheet + dropdown validasi + disambiguasi label, parser aman ZIP/makro/formula `PreviewImportAsync`, pencocokan ketat tanpa tebakan, serta penguatan `ValidateRowsInternalAsync` untuk `IsActive` dan kecocokan `HospitalSiteId` di `CreateDraftAsync`/`UpdateDraftAsync`. |
| `Areas/Corporate/HumanResource/WorkforcePlanning/Controllers/HrdInitialFormationBatchController.cs` | Memperbarui `[HttpGet("template")]` untuk menerima `[FromQuery] Guid? hospitalSiteId` dan menambahkan `[HttpPost("import-preview")]` (`multipart/form-data`, izin `WorkforceInitialFormationBatch : Read`). |

### 3.3 Dampak kontrak API, database, dan keamanan

| Aspek | Dampak |
| --- | --- |
| Kontrak API | Penambahan parameter query opsional `?hospitalSiteId=` pada `GET .../template` dan penambahan endpoint baru `POST .../import-preview`. |
| Database | `NO MIGRATION` — pratinjau bersifat read-only (`0` writes); tabel draf dan baris tetap sama. |
| Keamanan/Auth | Menolak file selain `.xlsx`, `vbaProject.bin`, `externalLinks`, zip bomb (`>50 MB`), dan formula cell injection (`=`, `+`, `-`, `@`); menghormati `VR-WFP-38` unit scope serta `WorkforceInitialFormationBatch : Read`. |

---

## 4. Dokumentasi endpoint

#### Corporate / Human Resource / Workforce Planning / Initial Formation Batch

| Method | Path | Kegunaan | Hak akses |
| --- | --- | --- | --- |
| `GET` | `/api/v1/corporate/human-resource/workforce-planning/initial-formation-batches/template` | Mengunduh template `.xlsx` 4 sheet (`Formasi Awal`, `Referensi Unit`, `Referensi Jabatan`, `Petunjuk`) opsional tersaring `?hospitalSiteId=` | `WorkforceInitialFormationBatch : Read` |
| `POST` | `/api/v1/corporate/human-resource/workforce-planning/initial-formation-batches/import-preview` | Menerima berkas `.xlsx` (`multipart/form-data`), menolak makro/formula, memetakan Unit & Jabatan secara ketat, memvalidasi `VR-WFP-11` & cakupan RS/unit secara read-only | `WorkforceInitialFormationBatch : Read` |
| `POST` | `/api/v1/corporate/human-resource/workforce-planning/initial-formation-batches` | Membuat draf batch dengan validasi aktif & kesesuaian `HospitalSiteId` pada baris | `WorkforceInitialFormationBatch : Create` |
| `PUT` | `/api/v1/corporate/human-resource/workforce-planning/initial-formation-batches/{id}` | Memperbarui draf batch dengan validasi aktif & kesesuaian `HospitalSiteId` | `WorkforceInitialFormationBatch : Update` |

---

## 5. Verifikasi

| Skenario atau perintah | Hasil | Klasifikasi | Bukti |
| --- | --- | --- | --- |
| `dotnet build NewQuilvianSystemBackend\QuilvianSystemBackend.csproj --no-restore -o "...\scratch\be-build-check"` | Berhasil (`Exit 0`, `0 Error(s)`, `0` warning di `WorkforcePlanning`) | `PASS` | ClosedXML `0.105.1` terkompilasi bersih |
| `powershell -ExecutionPolicy Bypass -File "tooling\qbe\Invoke-QbeConformanceCheck.ps1" -Mode Strict` | Berhasil (`Exit 0`, `14 files evaluated`, `VIOLATION: 0`, `REVIEW: 0`, `Final result: PASS`) | `PASS` | `QBE Conformance Report` WorkingTree |
| `AUTOMATED TEST` | Tidak dijalankan sesuai kebijakan repository backend | `NOT APPLICABLE` | `AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)` |

Uji manual: `NOT RUN` (host backend `localhost:7184` PID `19452` belum diperbolehkan di-restart, dan uji unduh/unggah Excel live menunggu pembaruan FE & izin restart).

**Tidak dijalankan:** Uji unggah-unduh berkas `.xlsx` nyata terhadap endpoint HTTP live karena server port `7184` masih menjalankan biner sebelum perubahan ini.

---

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| Template `.xlsx` berisi sheet `Formasi Awal` + referensi `Unit`/`Jabatan` + `Petunjuk` + dropdown validasi & penanda baris contoh | Terpenuhi di source & build | `HrdInitialFormationBatchService.BuildTemplateWorkbook` |
| Endpoint `POST /initial-formation-batches/import-preview` ada, baca-saja (`0` DB writes), menolak non-`.xlsx`/makro/formula/ambiguitas, dan memeriksa `VR-WFP-11` | Terpenuhi di source & build; menunggu retest live | `HrdInitialFormationBatchController.ImportPreview`, `HrdInitialFormationBatchService.PreviewImportAsync` |
| `CreateDraftAsync` & `UpdateDraftAsync` menolak unit lintas `HospitalSiteId` dan master nonaktif | Terpenuhi di source & build | `ValidateRowsInternalAsync` dipanggil pada keduanya |
| `dotnet build` (`0 Error`) & `QBE Strict` (`0 VIOLATION`) | Terpenuhi | Hasil run pasca edit terakhir |
| Retest browser `RT-WFP-003..005` & `RT-WFP-018` | Belum dijalankan | Menunggu restart host `7184` & penyelesaian cabang frontend |

---

## 7. Catatan penutup

| Hal | Isi |
| --- | --- |
| Peringatan | `NONE` pada `WorkforcePlanning`. |
| Masalah yang diketahui | `NONE` |
| Risiko tersisa | Endpoint baru `/import-preview` dan template multi-sheet baru belum aktif di proses `localhost:7184` sampai server di-rebuild dan di-restart dengan izin user. |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Bagian dari 14 berkas `WorkforcePlanning` termodifikasi pada branch `MHamzah`; tanpa `git commit/push`. |
| Langkah berikutnya | Sinkronkan FE (`FE-001`) setelah cabang frontend dipastikan user, restart backend `7184`, lalu uji round-trip download template + edit + preview import. |

# Laporan Perubahan Backend — `BE-PBJ-KP-003`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-KP-003` |
| Judul | Skema Contract |
| Slice | `MVP-KP0` — skema 14 tabel transaksi `kontrak-pelaksanaan` |
| Roadmap | `kontrak-pelaksanaan/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-KP-003`, gelombang 2 |
| Trace | `PBJ-DEC-111`, `113`, `122`, `128`, `129`, `132`..`135`, `141` |
| Contract version | Kamus data `kontrak-pelaksanaan/data/data-dictionary.md` bagian 3, 4, 7; arsitektur bagian 3, 6, 7 urutan 2 (`PBJ-KP-*` 1.0 `approved`, `PBJ-DEC-140`) |
| Dependency | `BE-PBJ-KP-001` ✅ |
| Klasifikasi | `LARGE` — 28 berkas baru (14 model, 14 konfigurasi), 2 berkas migration, 3 berkas diubah; database/migration |
| Task mode | `CROSS-REPO (BE write)`; perintah pemilik "lanjutkan", 4 Desember 2026 |
| Wewenang database | Berkas migration disusun tangan (tanpa `dotnet ef`). Penerapan oleh pemilik 4 Desember 2026 ("Applying migration '20261204030000_AddProcurementContract'. Done."). Pemeriksaan skema `SELECT` saja; uji batasan di dalam satu transaksi yang selalu di-rollback (sesuai kartu task "uji batasan (rollback)"), 0 baris tersisa |
| Target tulis | `Contract/Models/*.cs`, `Repositories/Configurations/Corporate/ProcurementManagement/Contract/*.cs`, `ProcurementStatuses.cs`, `ApplicationDbContext.cs`, migration `AddProcurementContract`, snapshot |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `4e2aef95` (belum di-commit) |
| Tanggal | 4 Desember 2026 (kode, migration, QBE, build dan `database update` pengguna, verifikasi) |
| Status | ✅ **SELESAI.** QBE Strict `PASS` 33 berkas; build pengguna `PASS`; migration diterapkan; `AT-KP-62` skema 14 tabel cocok spesifikasi (0 selisih); uji batasan rollback 4/4 kelompok `PASS`; backend start dengan model baru (seeder dan endpoint master 200) |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `Contract` |
| Registry | `ProcurementManagement / Contract · Prc · ACTIVE` (`PBJ-DEC-141`); 14 entity `Prc*` di folder `Contract`. `QBE-MOD-002` terpenuhi (checker `PASS`) |
| Keberlakuan | `NEW CODE` untuk model, konfigurasi, migration; `TOUCHED LEGACY` untuk `ApplicationDbContext.cs` dan `ProcurementStatuses.cs` |
| Arketipe endpoint | Tidak ada endpoint |
| Akses | Tidak ada |
| QBE yang berlaku | `QBE-MOD-001`, `QBE-MOD-002`, `QBE-ENT-001`, `QBE-CFG-001`, `QBE-NAM-004` |
| Hasil checker | QBE Strict `PASS` (33 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 4 Desember 2026 |

## 1. Masalah yang diselesaikan

Kontrak, termin, jadwal, addendum, pemeriksaan, BAST, dan NCR belum punya tempat di basis data. Task berikutnya
(`BE-PBJ-KP-004`..`011`) membutuhkan tabel ini dengan aturan keutuhan di tingkat basis data, supaya dua petugas yang bekerja
bersamaan tidak dapat, misalnya, mencatat dua kontrak hidup untuk satu paket atau memakai nomor GR yang sama dua kali.

## 2. Aturan yang dibangun di basis data

| Aturan | Wujud | Contoh |
| --- | --- | --- |
| Satu kontrak hidup per paket (`PBJ-DEC-122`) | `IX_PrcContract_LivePerPackage`: `PackageId` unik bila `Status <> 'REJECTED'` dan belum dihapus | Kontrak kedua untuk PKT-000012 ditolak; sesudah kontrak pertama ditolak, kontrak baru boleh |
| Satu addendum berjalan per kontrak (`PBJ-DEC-137`) | `IX_PrcContractAddendum_OpenPerContract`: `ContractId` unik bila `DRAFT`/`PENDING_APPROVAL`/`RETURNED` | Addendum kedua saat yang pertama masih menunggu → ditolak |
| Nomor GR unik per paket (`PBJ-DEC-113`) | `IX_PrcInspection_GoodsReceiptPerPackage`: (`PackageId`, `GoodsReceiptNumber`) unik bila `RECORDED` dan GR terisi | GR-2027-0877 dipakai dua kali di paket yang sama → ditolak; sesudah pemeriksaan pertama dibatalkan, boleh lagi |
| Urutan BAST per kontrak tidak dipakai ulang | `IX_PrcBast_ContractSequence`: (`ContractId`, `BastSequence`) unik termasuk BAST batal | BAST urutan 1 yang batal tetap memakai urutan 1 |
| Nomor dokumen unik | `ContractNumber`, `AddendumNumber` (bila terisi), `InspectionNumber`, `BastNumber`, `NcrNumber` unik | — |
| Anak unik per induk | (`ContractId`, `DepartmentId`), (`ContractId`, `PackageItemId`), (`ContractId`, `StageNo`), (`StageId`, `ContractItemId`), (`ContractId`, `TermNo`), (`AddendumId`, `ContractItemId`), (`InspectionId`, `ContractItemId`); satu BAST per pemeriksaan | — |
| Status dan nilai pilihan | CHECK `IN` untuk status kontrak (9), addendum (5), termin (3), kendala, pemeriksaan, BAST, NCR; jenis SPK/Kontrak; jenis pemeriksaan; hasil jasa; tingkat dan tindak lanjut NCR; sumber perubahan jadwal | Status `SELESAI` → ditolak basis data |
| Isian wajib bersyarat | Alasan pemutusan bila `TERMINATION_PENDING_APPROVAL`/`TERMINATED`; alasan batal pemeriksaan; catatan penutupan NCR; hasil jasa untuk pemeriksaan jasa; syarat termin `BAST_COUNT` ≥ 1; sekurang-kurangnya satu jenis perubahan addendum; alasan addendum dan perubahan jadwal | NCR `CLOSED` tanpa catatan → ditolak |
| Angka | Kuantitas awal > 0, kuantitas berjalan ≥ 0, harga > 0; tahap ≥ 1; progres 0–100; termin > 0; kuantitas baru addendum ≥ 0; dikirim = diterima + ditolak, semuanya ≥ 0; `StartDate ≤ EndDate` | Diterima 8 + ditolak 1 untuk kiriman 10 → ditolak |
| Relasi | Semua FK `RESTRICT`; `DepartmentId`/`ReceiverDepartmentId` tanpa FK fisik (pola cakupan unit Pengadaan); FK ke `PrcPackage`, `PrcPackageItem`, `PrcPackageAward`, `MstSupplier`, `MstProcurementItem`, `MstProcurementContractTypeRule` tanpa mengubah tabel induknya | — |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

Kamus data bagian 3, 4, 7; matriks status bagian 1–3; `PrcPackageAward`, `PrcPackageItem`, `PrcPackage` (model, konfigurasi, blok
snapshot: urutan properti, index, relasi, navigasi koleksi); `IdentityModel`; `ApplicationDbContext.cs`; preseden migration susun
tangan; pencarian nama `Contract` di kode Pengadaan (tidak ada bentrok dengan namespace baru).

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/ProcurementManagement/Contract/Models/` (14 berkas) | Baru | `PrcContract`, `PrcContractUnit`, `PrcContractItem`, `PrcContractStage`, `PrcContractStageItem`, `PrcContractScheduleChange`, `PrcContractTerm`, `PrcContractAddendum`, `PrcContractAddendumItem`, `PrcContractIssue`, `PrcInspection`, `PrcInspectionItem`, `PrcBast`, `PrcNonConformance`; semua mewarisi `IdentityModel`; navigasi koleksi `PrcContract.Units/Items/Stages/Terms`, `PrcContractStage.Items`, `PrcContractAddendum.Items`, `PrcInspection.Items` |
| `Repositories/Configurations/Corporate/ProcurementManagement/Contract/` (14 berkas) | Baru | Panjang kolom, tipe uang/kuantitas/persen, `jsonb`, `RowVersion` concurrency token, 27 index terkonfigurasi (ditambah index konvensi FK), 33 CHECK, 28 FK `Restrict` |
| `Common/Constants/ProcurementStatuses.cs` | Diubah | `Contract`, `ContractAddendum`, `ContractTerm`, `ContractIssue`, `ScheduleChangeSource`, `Inspection`, `NonConformance` |
| `Repositories/ApplicationDbContext.cs` | Diubah | 14 `DbSet` |
| `Migrations/20261204030000_AddProcurementContract.cs` | Baru | 14 `CreateTable` berurutan sesuai FK, PK, CHECK, FK; `CreateIndex` untuk index terkonfigurasi dan index FK; `Down` menghapus 14 tabel terbalik |
| `Migrations/20261204030000_AddProcurementContract.Designer.cs` | Baru | Atribut `[DbContext]` dan `[Migration]` saja |
| `Migrations/ApplicationDbContextModelSnapshot.cs` | Diperbarui | +1.558 baris: 14 blok entity, 14 blok relasi, 4 blok navigasi koleksi, masing-masing pada urutan alfabet; urutan ketiga bagian snapshot diperiksa tetap terurut |

Model, konfigurasi, migration, dan blok snapshot dibangkitkan dari **satu** spesifikasi (skrip scratchpad `gen_kp003.py`) mengikuti
bentuk keluaran EF pada blok `PrcPackageAward`/`PrcPackageItem`: properti kunci lalu alfabet; index menurut jumlah kolom lalu nama;
index FK tidak dibuat bila FK sudah menjadi awalan index lain; relasi menurut nama kolom FK; nama FK > 63 karakter dipotong dengan
`~` seperti EF.

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** tidak ada.
- **Database:** 14 tabel baru; tidak ada tabel lama yang berubah. Dapat diterapkan tanpa mematikan layanan. Mundur:
  `dotnet ef database update AddProcurementContractMasterData` (menjalankan `Down`), hanya sebelum ada data produksi.
- **Keamanan:** kolom uang ditandai SENSITIF di komentar model; penutupan nilai dikerjakan service (`BE-PBJ-KP-004`, `PBJ-DEC-131`).

## 4. Migration

| Butir | Nilai |
| --- | --- |
| Nama | `20261204030000_AddProcurementContract` (urutan 12 di `02-module-map.md` bagian 3.2; sesudah `AddProcurementContractMasterData`) |
| Nama objek terpanjang | `FK_PrcContract_MstProcurementContractTypeRule_ContractTypeRule~` (63, dipotong seperti EF); nama eksplisit index dan CHECK ≤ 63 |
| Status penerapan | **Diterapkan** ke `QuilvianNewDevSukma` oleh pemilik, 4 Desember 2026 |

## 5. Verifikasi

| Validasi | Hasil |
| --- | --- |
| QBE Strict (33 berkas) | `PASS`, 0 temuan |
| Diagnostik IDE | Tidak ada galat. Peringatan SonarQube baru: `ProcurementStatuses.ContractType.Contract` membayangi kelas `ProcurementStatuses.Contract` (S3218) — tidak mengubah arti karena selalu dipanggil berkualifikasi |
| Urutan snapshot | Bagian entity, relasi, dan navigasi tetap terurut |
| Build (`AT-KP-61`) | `PASS` — build pengguna 4 Desember 2026 ("Build succeeded", 626 warning bawaan repo) |
| `dotnet ef database update` | `PASS` — "Applying migration '20261204030000_AddProcurementContract'. Done." |
| Skema (`AT-KP-62`) | `PASS` — setiap kolom ke-14 tabel dibandingkan dengan spesifikasi generator (tipe, panjang, presisi/skala, nullable), setiap index (nama, unik, filter), setiap CHECK, jumlah FK dan `ON DELETE RESTRICT`: 0 selisih. Contoh: `PrcContract` 44 kolom, 9 index non-PK, 4 CHECK, 4 FK |
| Uji batasan (rollback) | `PASS` 4/4 kelompok — lihat 5.1 |
| Start aplikasi | `PASS` — `dotnet run --no-build`: seeder berjalan, `GET /master-data/procurement-contract-type-rules` 200 (model EF dengan 14 entity baru terbangun). Satu `ERR` di log dari penjadwal absensi HR, di luar modul ini |

### 5.1 Uji batasan (satu transaksi, savepoint per kasus, diakhiri ROLLBACK; 0 baris `PrcContract` tersisa)

| ID | Kasus | Hasil |
| --- | --- | --- |
| `AT-KP-62a` | Kontrak sah diterima; kontrak hidup kedua paket sama → 23505 `IX_PrcContract_LivePerPackage`; kontrak `REJECTED` paket sama diterima; `StartDate > EndDate` → 23514 `CK_PrcContract_Dates`; status `SELESAI` → 23514 `CK_PrcContract_Status`; `TERMINATED` tanpa alasan → 23514 `CK_PrcContract_TerminationReason` | `PASS` |
| `AT-KP-62b` | Barang dan tahap sah; progres 101 → 23514 `CK_PrcContractStage_ProgressPercent`; nomor tahap ganda → 23505; termin `BAST_COUNT` tanpa jumlah → 23514 `CK_PrcContractTerm_Condition` | `PASS` |
| `AT-KP-62c` | Addendum berjalan kedua → 23505 `IX_PrcContractAddendum_OpenPerContract`; addendum `REJECTED` diterima | `PASS` |
| `AT-KP-62d` | GR ganda paket sama → 23505 `IX_PrcInspection_GoodsReceiptPerPackage`; GR sama pada pemeriksaan batal diterima; batal tanpa alasan → 23514; 8 + 1 ≠ 10 → 23514 `CK_PrcInspectionItem_Quantities`, 8 + 2 = 10 diterima; NCR `CLOSED` tanpa catatan → 23514; BAST kedua untuk pemeriksaan sama → 23505 `IX_PrcBast_InspectionId` | `PASS` |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status |
| --- | --- |
| `AT-KP-62`: skema 14 tabel cocok kamus data (kolom, index, CHECK) | Terpenuhi (bagian 5) |
| Uji batasan: kontrak hidup ganda, GR ganda, `StartDate > EndDate`, `ProgressPercent` di luar 0–100 ditolak | Terpenuhi (5.1) |
| `AT-KP-61` build | Terpenuhi |
| DoD: laporan ini | Terpenuhi |

## 7. Delta terhadap kontrak

| ID | Delta | Alasan |
| --- | --- | --- |
| D-1 | CHECK dibuat hanya untuk aturan yang ditandai "(CHECK)" di kamus data dan nama di bagian 7; aturan "wajib saat diajukan", "kuantitas ≤ sisa", "Σ termin = nilai", "GR wajib untuk barang" dijaga service | Aturan itu bergantung status atau beberapa baris; menaruhnya di CHECK akan menolak draf yang sah |
| D-2 | `ProcurementTypeCode` kontrak disimpan sebagai teks salinan (bukan FK) | Kamus data menyebutnya salinan dari paket |
| D-3 | Navigasi koleksi hanya pada induk yang dibaca bersama anaknya (kontrak, tahap, addendum, pemeriksaan) | Mengurangi beban model; anak lain dibaca dengan kueri sendiri (pola Sourcing) |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko tersisa | Snapshot disusun tangan untuk 14 tabel; bukti langsung lewat perkakas EF masih terhalang drift `PhmStockOpname*` (laporan `BE-PBJ-KP-001` D-5). Bukti tidak langsung: skema hasil migration = spesifikasi yang sama yang membangkitkan snapshot, dan aplikasi start dengan model baru |
| Perubahan sampingan | `NONE` di source. Di DB uji: tidak ada data (uji batasan di-rollback) |
| Status Git | Tidak ada stage/commit/push |
| Task berikutnya | Sesudah task ini ✅: `BE-PBJ-KP-004` (kontrak draf; prasyarat `BE-PBJ-KP-002` ✅ dan `BE-PBJ-PS-017` ✅ sudah terpenuhi) |

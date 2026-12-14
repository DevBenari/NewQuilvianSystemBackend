# Laporan Perubahan Backend — `BE-PBJ-KP-001`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-PBJ-KP-001` |
| Judul | Fondasi submodule Contract |
| Slice | `MVP-KP0` — fondasi, master aturan SPK/Kontrak, definisi persetujuan |
| Roadmap | `kontrak-pelaksanaan/roadmap/backend-roadmap.md` revisi 1, kartu `BE-PBJ-KP-001`, gelombang 1 |
| Trace | `PBJ-DEC-112` (jenis dokumen dari aturan), `PBJ-DEC-123`, `141` (registry `Contract`), FR-KP-001 (model), FR-KP-002 (aturan contoh); nilai nyata `PBJ-OQ-042` |
| Contract version | `PBJ-KP-*` 1.0 (`approved`, `PBJ-DEC-140`): kamus data bagian 2 dan 7, arsitektur bagian 5, 7, 8, 9, 10, `PBJ-KP-PERM` bagian 1 |
| Dependency | — (registry `Contract` `ACTIVE`; migration urutan 10 `AddProcurementSourcing` sudah diterapkan) |
| Klasifikasi | `MEDIUM` — 3 berkas baru di aplikasi, 8 berkas diubah, 2 berkas migration baru, snapshot diperbarui; database/migration |
| Task mode | `CROSS-REPO (BE write)`; perintah pemilik "lanjutkan" sesudah `BE-PBJ-PS-017`, 4 Desember 2026 |
| Wewenang database | Berkas migration disusun tangan (tanpa `dotnet ef`, sesuai larangan sesi dan preferensi pemilik di `AGENTS.md` 2026-10-05). Penerapan ke basis data oleh pemilik 4 Desember 2026 (`dotnet ef database update`: "Applying migration '20261204020000_AddProcurementContractMasterData'. Done."). Pemeriksaan sesudahnya `SELECT` saja |
| Target tulis | Model, konfigurasi EF, `ApplicationDbContext.cs`, lima konstanta `Common/Constants`, dua seeder, `Program.cs`, migration `AddProcurementContractMasterData`, snapshot model |
| Model | Claude Opus 5.5 (`claude-opus-5-5`) |
| Branch / commit | Backend `sukmagp` @ `4e2aef95` (perubahan `BE-PBJ-PS-017` dan task ini belum di-commit) |
| Tanggal | 4 Desember 2026 (kode, migration, QBE, build dan `database update` pengguna, uji runtime) |
| Status | ✅ **SELESAI.** QBE Strict `PASS` 14 berkas; build pengguna `PASS` (DLL 4 Desember 2026 10.02); migration diterapkan; skema cocok kamus data (`AT-KP-62`); seeder dua kali tanpa duplikat (`AT-KP-64`); aksi Akses Role terdaftar. Catatan: `has-pending-model-changes` melaporkan perubahan karena drift modul lain (D-5), bukan dari tabel ini |

## Backend Governance Preflight

| Butir | Nilai |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `ProcurementManagement` / `MasterData` (model master) dan `Common` (konstanta, seeder definisi) untuk submodule baru `Contract` |
| Registry | `ProcurementManagement / Contract · Prc · ACTIVE` (`PBJ-DEC-141`, `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 61); master `MstProcurementContractTypeRule` di folder `MasterData` (baris `Mst`, pola master `pemilihan-penyedia`). `AT-KP-60`: baris registry ada sebelum model pertama |
| Keberlakuan | `NEW CODE` untuk model, konfigurasi, `ProcurementContractMasterSeeder`, migration; `TOUCHED LEGACY` untuk `ApplicationDbContext.cs`, `Program.cs`, lima konstanta, dan `ProcurementWorkflowDefinitionSeeder` |
| Arketipe endpoint | Tidak ada endpoint (sembilan endpoint master dibangun `BE-PBJ-KP-002`) |
| Akses | Tidak ada `[AccessAction]` baru. Konstanta kode modul `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT` dan lima nama resource disiapkan untuk task endpoint; tanpa nama peran di kode |
| QBE yang berlaku | `QBE-MOD-001`, `QBE-MOD-002`, `QBE-ENT-001`, `QBE-CFG-001`, `QBE-NAM-004` |
| Hasil checker | QBE Strict `PASS` (14 berkas, 0 `VIOLATION`, 0 `REVIEW`, 0 `INFO`), 4 Desember 2026 |

## 1. Masalah yang diselesaikan

Sub-modul `kontrak-pelaksanaan` belum punya tempat menyimpan aturan "paket bernilai sekian memakai SPK atau Kontrak". Tanpa
aturan itu, kontrak tidak dapat ditentukan jenisnya (`PBJ-VAL-163`). Persetujuan kontrak, addendum, pemutusan, dan pengecualian
penyelesaian juga belum punya definisi di mesin `Wfl`, sehingga pengajuan kelak tidak punya alur.

## 2. Aturan yang dibangun

| Aturan | Perilaku | Contoh |
| --- | --- | --- |
| Rentang nilai | `MinContractValue < nilai ≤ MaxContractValue`; batas kosong = tanpa batas | Nilai tepat Rp 50.000.000 → aturan SPK contoh |
| CHECK basis data | Jenis hanya `SPK`/`CONTRACT`; batas bawah ≥ 0; batas atas > 0; batas bawah < batas atas bila keduanya terisi | Simpan batas bawah 60 juta dan batas atas 50 juta → ditolak basis data |
| Kode unik | `RuleCode` unik di antara baris yang belum dihapus | — |
| Metode | `MethodId` kosong = semua metode; FK ke `MstProcurementMethod`, `RESTRICT` | Metode yang dipakai aturan tidak dapat dihapus fisik |
| Aturan contoh | `SPK_CONTOH` (≤ Rp 50.000.000 → SPK) dan `KONTRAK_CONTOH` (> Rp 50.000.000 → Kontrak), `IsSample = true`, semua metode | Nilai SOP menyusul (`PBJ-OQ-042`) |
| Definisi persetujuan | `PBJ-KTR` (1 langkah), `PBJ-KTR-ADD` (1 langkah + langkah bersyarat `PBJ_OVER_BUDGET`), `PBJ-KTR-PUTUS` (1), `PBJ-KTR-SELESAI` (1); semuanya `Draft` dan tidak aktif, sumber penyetuju jabatan, tanpa persetujuan sendiri | Pengajuan dijawab 409 `PBJ-VAL-091` sampai admin mengisi jabatan dari SOP (`PBJ-OQ-019`) |
| Idempoten | Aturan dicari menurut Id atau kode; definisi menurut kode dan versi 1, langkah menurut kode; termasuk yang sudah dihapus; tidak menimpa ubahan admin | Startup kedua tidak menambah baris |

## 3. Perubahan yang dikerjakan

### 3.1 Berkas yang diperiksa

`MstProcurementMethod.cs`, `MstProcurementMethodConfiguration.cs`, `MstProcurementPackageDocumentRequirementConfiguration.cs`,
`ProcurementSourcingMasterSeeder.cs`, `ProcurementWorkflowDefinitionSeeder.cs`, konstanta `Common/Constants/*`, `ApplicationDbContext.cs`
(DbSet, `ApplyConfigurationsFromAssembly`), `Program.cs` (`RunStartupSeederAsync`), migration `20261126043027_AddProcurementSourcingMasterData`,
`ApplicationDbContextModelSnapshot.cs`, Designer ringkas `20261102090000_AddRegAdmissionTicket` dan
`20261102140000_MakeQueueDisplayDeviceClusterOptional` (preseden migration susun tangan), `Migrations/MigrationMetadata.g.cs`,
`QuilvianSystemBackend.csproj` (catatan `SkipMigrationMetadata`), model `MstWorkflowDefinition`/`MstWorkflowStep` (panjang kolom),
kamus data dan arsitektur `kontrak-pelaksanaan`.

### 3.2 Berkas yang berubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/ProcurementManagement/MasterData/Models/MstProcurementContractTypeRule.cs` | Baru | Model master aturan SPK/Kontrak (`IdentityModel`) |
| `Repositories/Configurations/Corporate/ProcurementManagement/MasterData/MstProcurementContractTypeRuleConfiguration.cs` | Baru | 4 CHECK, index unik `RuleCode` (terfilter `IsDelete = false`), index `ContractType`, `MethodId`, FK `RESTRICT` |
| `Areas/Corporate/ProcurementManagement/MasterData/Seeders/ProcurementContractMasterSeeder.cs` | Baru | Dua aturan contoh, idempoten |
| `Areas/Corporate/ProcurementManagement/Common/Seeders/ProcurementWorkflowDefinitionSeeder.cs` | Diubah | Empat definisi `PBJ-KTR*` tidak aktif (total 13 definisi); komentar |
| `Common/Constants/ProcurementStatuses.cs` | Diubah | `ContractType` (`SPK`, `CONTRACT`) |
| `Common/Constants/ProcurementPermissions.cs` | Diubah | `ContractModuleCode`/`Name`; resource `ProcurementContract`, `ProcurementContractAddendum`, `ProcurementInspection`, `ProcurementNonConformance`, `ProcurementContractTypeRule` |
| `Common/Constants/ProcurementDocumentTypes.cs` | Diubah | Tujuh jenis dokumen `PBJ_CONTRACT`..`PBJ_NCR`; **belum** masuk himpunan `Known` (lihat D-1) |
| `Common/Constants/ProcurementWorkflowCodes.cs` | Diubah | Empat kode definisi; kondisi `PBJ_OVER_BUDGET` memakai konstanta yang sudah ada |
| `Common/Constants/ProcurementNumberSeries.cs` | Diubah | Enam kunci deret dan awalan: `KTR`, `SPK`, `ADD`, `PMR`, `BAST`, `NCR` |
| `Repositories/ApplicationDbContext.cs` | Diubah | `DbSet<MstProcurementContractTypeRule> MstProcurementContractTypeRules` |
| `Program.cs` | Diubah | `RunStartupSeederAsync("ProcurementContractMasterSeeder", …)` sesudah seeder master pemilihan; komentar seeder definisi |
| `Migrations/20261204020000_AddProcurementContractMasterData.cs` | Baru | `CreateTable` 20 kolom, PK, 4 CHECK, FK; 3 `CreateIndex`; `Down` = `DropTable` |
| `Migrations/20261204020000_AddProcurementContractMasterData.Designer.cs` | Baru | Atribut `[DbContext]` dan `[Migration]` saja (preseden migration susun tangan) |
| `Migrations/ApplicationDbContextModelSnapshot.cs` | Diperbarui | +102 baris: blok entity (urutan alfabet, sebelum `MstProcurementEvaluationCriterion`) dan blok relasi FK `Method`; tidak ada baris lain yang berubah |

### 3.3 Dampak kontrak API, database, dan keamanan

- **API:** tidak ada endpoint baru atau yang berubah.
- **Database:** satu tabel baru `public."MstProcurementContractTypeRule"`; tidak ada tabel lama yang berubah. Dapat diterapkan
  tanpa mematikan layanan. Langkah mundur: `Down` menghapus tabel (belum ada data transaksi yang merujuknya).
- **Startup:** `ProcurementContractMasterSeeder` membaca tabel baru. Sebelum `database update` dijalankan, seeder ini gagal dan
  dicatat sebagai seeder gagal oleh `RunStartupSeederAsync` (perilaku yang sudah ada untuk seeder lain). Jalankan `database update`
  sebelum menyalakan aplikasi.
- **Keamanan:** tidak ada izin baru yang ditegakkan; definisi persetujuan tidak aktif (fail-closed).

## 4. Migration

| Butir | Nilai |
| --- | --- |
| Nama | `20261204020000_AddProcurementContractMasterData` (urutan 11 di `02-module-map.md` bagian 3.2; sesudah `20261126091428_AddProcurementSourcing`) |
| Cara dibuat | Disusun tangan mengikuti bentuk keluaran EF pada `AddProcurementSourcingMasterData`; snapshot diperbarui pada perubahan yang sama |
| Nama objek | `PK_MstProcurementContractTypeRule`; `FK_MstProcurementContractTypeRule_MstProcurementMethod_MethodId` (63 karakter, tidak dipotong); `IX_MstProcurementContractTypeRule_ContractType`, `_MethodId`, `_RuleCode`; empat `CK_MstProcurementContractTypeRule_*` (≤ 50 karakter) |
| Tanpa henti layanan | Ya |
| Mundur | `dotnet ef database update AddProcurementSourcing` (menjalankan `Down`) |
| Status penerapan | **Diterapkan** ke `QuilvianNewDevSukma` oleh pemilik, 4 Desember 2026; baris `__EFMigrationsHistory` tercatat |

## 5. Verifikasi

| Validasi | Hasil |
| --- | --- |
| QBE Strict (14 berkas) | `PASS`, 0 temuan |
| Diagnostik IDE | Tidak ada galat |
| Snapshot | Diff hanya penambahan 102 baris pada dua blok entity yang sama |
| Build (`AT-KP-61`) | `PASS` — `dotnet build` oleh pengguna 4 Desember 2026 ("Build succeeded", 626 warning bawaan repo), DLL 10.02 |
| `dotnet ef migrations has-pending-model-changes` | "Changes have been made to the model since the last migration." — **tidak dapat dipakai menilai task ini**: model sudah memuat `PhmStockOpname` dan `PhmStockOpnameLine` (commit `3b9c6f84`, 26 November 2026, logistik) tanpa migration dan tanpa tabel di basis data, sedangkan snapshot tidak memuatnya. Lihat D-5 |
| `dotnet ef database update` | `PASS` — "Applying migration '20261204020000_AddProcurementContractMasterData'. Done." |
| Skema (`AT-KP-62` master) | `PASS` — 20 kolom (10 domain + 10 `IdentityModel`), tipe/panjang/nullable sesuai kamus data, uang `numeric(18,2)`, index unik `RuleCode` terfilter `"IsDelete" = false`, index `ContractType` dan `MethodId`, 4 CHECK, FK `ON DELETE RESTRICT`, PK (`SELECT` katalog) |
| Seeder dua kali (`AT-KP-64`) | `PASS` — startup 1: "2 aturan SPK/Kontrak contoh ditambahkan", "4 definisi, 5 langkah ditambahkan"; startup 2: "0 aturan", "0 definisi, 0 langkah"; satu baris per kode aturan; 4 definisi `PBJ-KTR*` `Draft`/tidak aktif, `PBJ-KTR-ADD` langkah 02 bersyarat `PBJ_OVER_BUDGET` |
| Aksi Akses Role | `PASS` — `ProcurementContractTypeRule : Read/Create/Update/Delete` terdaftar di modul `CORPORATE_PROCUREMENT_MANAGEMENT_CONTRACT` (bersama `BE-PBJ-KP-002`) |

## 6. Acceptance criteria dan Definition of Done

| Kriteria | Status | Bukti |
| --- | --- | --- |
| `AT-KP-60` registry `ACTIVE` sebelum model pertama; QBE Strict `PASS` | Terpenuhi | Registry baris 61 (`PBJ-DEC-141`, 3 Desember 2026); QBE bagian 5 |
| `AT-KP-61` build berhasil | Terpenuhi | Build pengguna 4 Desember 2026 |
| `AT-KP-62` (master) kolom, index, CHECK cocok kamus data | Terpenuhi | Bagian 5 |
| `AT-KP-64` seeder dua kali tanpa duplikat | Terpenuhi | Bagian 5 |
| DoD: laporan ini | Terpenuhi | Berkas ini |

## 7. Delta terhadap kontrak dan kartu task

| ID | Delta | Alasan |
| --- | --- | --- |
| D-1 | Tujuh jenis dokumen kontrak dibuat sebagai konstanta tetapi belum dimasukkan ke `ProcurementDocumentTypes.Known` | `Known` membuka lampiran dan riwayat untuk jenis itu; penyedia aksesnya baru ada di `BE-PBJ-KP-005`. Fail-closed sampai saat itu |
| D-2 | Kode `PBJ-VAL-160`..`179` tidak dibuat sebagai konstanta (kartu task menyebutnya) | Kode validasi Pengadaan ditulis sebagai literal di service pemiliknya (pola Sourcing, `BE-PBJ-PS-016`); konstanta tanpa pemakai menjadi kode mati |
| D-3 | Selain CHECK `ValueRange` (kamus data bagian 7), ditambah CHECK jenis dokumen dan batas bawah/atas | Kamus data bagian 2 menandai `ContractType` "(CHECK)" dan validasi ≥ 0 / > 0; pola sama dengan `MstProcurementMethod` |
| D-4 | Designer migration hanya berisi atribut, tanpa `BuildTargetModel` | Preseden migration susun tangan di repo ini; migration tanpa muatan data. Snapshot tetap memuat model lengkap |
| D-5 | Temuan di luar task: `PhmStockOpname`/`PhmStockOpnameLine` ada di `ApplicationDbContext` (DbSet) tetapi tidak di snapshot dan tidak punya migration; tabelnya belum ada di `QuilvianNewDevSukma` | Milik fitur Stock Opname logistik (commit `3b9c6f84`). Tidak diperbaiki di task ini. Akibatnya `has-pending-model-changes` selalu melaporkan perubahan sampai pemiliknya membuat migration, dan `migrations add` berikutnya akan ikut membawa kedua tabel itu (pola `ef-snapshot-drift-after-merge`) |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Risiko tersisa | Blok snapshot tabel ini disusun tangan; kesamaannya dengan model belum dapat dibuktikan perkakas EF karena drift D-5. Bukti tidak langsung: skema hasil migration cocok kamus data. Bila pemilik ingin bukti langsung: `dotnet ef migrations add ProbeDiff`, lihat `Up()` (yang diharapkan hanya `PhmStockOpname*`), lalu hapus dua berkas probe dan pulihkan snapshot dari cadangan |
| Perubahan sampingan | `NONE` di source. Di DB uji: dua aturan contoh dan empat definisi dari seeder (memang isi task); aturan contoh sempat dinonaktifkan oleh uji `BE-PBJ-KP-002` lalu diaktifkan kembali |
| Status Git | Tidak ada stage/commit/push |
| Task berikutnya | `BE-PBJ-KP-002` (endpoint master) dan `BE-PBJ-KP-003` (skema 14 tabel) sesudah task ini ✅ |

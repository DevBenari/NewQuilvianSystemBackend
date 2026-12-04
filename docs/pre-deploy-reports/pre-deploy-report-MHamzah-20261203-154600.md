# Laporan Hasil Audit Kesiapan Pull Request Backend

**Repository**: `NewQuilvianSystemBackend`  
**Nama Branch Pengembang**: `MHamzah`  
**Target Pull Request**: `QuilvianIntegrationBackEnd` (`origin/QuilvianIntegrationBackend`)  
**Commit Hash**: `7375f2e12985a5005fc4cfde49383837b5701b67`  
**Target Database Pengembang**: `QuilvianNewDevHamzah`  
**Status Akhir**: ✅ READY TO PULL REQUEST with QuilvianIntegrationBackEnd  
**Waktu Pemeriksaan**: 2026-12-03 15:46:00 WIB  

---

### Ringkasan Gerbang Pemeriksaan

| Gerbang | Indikator Uji | Perintah Eksekusi | Status Awal | Tindakan Auto-Repair / Tindak Lanjut | Status Akhir |
| :--- | :--- | :--- | :---: | :--- | :---: |
| **1. Git & Conflict** | Bebas marker conflict & branch sinkron | `git branch --show-current`, `git status`, `git grep`, `git merge-tree` | PASS | Working tree bersih, sinkron dengan `origin/MHamzah`, 0 marker konflik, simulasi merge ke `origin/QuilvianIntegrationBackend` bersih | ✅ PASS |
| **2. Dotnet Build** | `dotnet build` penuh (0 Error, tanpa pelepasan metadata/analyzer) | `dotnet build` | PASS | - | ✅ PASS |
| **3. EF Database Migration** | `dotnet ef database update --no-build` | `dotnet ef database update --no-build` | PENDING (7 migrasi tertunda di database lokal) | Menerapkan 7 migrasi tertunda ke `QuilvianNewDevHamzah`, lalu verifikasi ulang (*already up to date*) | ✅ PASS |
| **4. QBE Conformance** | Kepatuhan standar arsitektur Quilvian (`Strict`) | `.\tooling\qbe\Invoke-QbeConformanceCheck.ps1 -Mode Strict` | PASS | 0 Violation, 0 Review, 0 Info pada `WorkingTree` maupun `GitRange` (`a5b62203..HEAD`) | ✅ PASS |
| **5. Authorization Verifier** *(CI Gate Tambahan)* | Verifikasi integritas registry izin & fallback otorisasi | `verify-authorization.sh --configuration Debug` | PASS | 0 Metadata gap, 0 Naked endpoint, 24/24 required identities terpenuhi | ✅ PASS |

---

### Rincian Pemeriksaan Teknis

#### 1. Gerbang Git & Sanitasi Konflik
- **Branch Aktif**: `MHamzah`
- **Status Sinkronisasi Remote**: Sinkron dengan `origin/MHamzah` (`0` commit ahead, `0` commit behind pada commit `7375f2e12985a5005fc4cfde49383837b5701b67`).
- **Status Working Tree**: Bersih sebelum penulisan laporan ini (`nothing to commit, working tree clean`).
- **Pemeriksaan Marker Konflik**: Tidak ditemukan sisa marker merge conflict (`<<<<<<<`, `=======`, `>>>>>>>`) pada source code, konfigurasi, SQL, proyek, maupun berkas lainnya (exit code `1` pada `git grep`).
- **Kesiapan Gabung ke Branch Integrasi**:
  - `origin/QuilvianIntegrationBackend` berada pada commit `a5b62203bd02ff51824c81a4b48ea961999121b8` (sekaligus menjadi *merge-base* dengan `MHamzah`).
  - Branch `MHamzah` berada `20` commit di depan (`ahead`) dan `0` commit tertinggal (`behind`) dari `origin/QuilvianIntegrationBackend`.
  - Simulasi read-only `git merge-tree --write-tree HEAD origin/QuilvianIntegrationBackend` selesai dengan exit code `0` (tree `3726f061b84402cd1486719f3c1a3773aeff00e2`, bersih tanpa konflik).

#### 2. Kompilasi .NET (`dotnet build`)
- **Perintah**:
  ```powershell
  dotnet build
  ```
- **Hasil Kompilasi**:
  - **Exit Code**: `0`
  - **Total Peringatan (Warnings)**: `626` (peringatan XML documentation `CS1570`/`CS1573`/`CS1574`/`CS1734`, advisori NuGet `SixLabors.ImageSharp` `3.1.11` `NU1902`/`NU1903`, serta `EF1002` pada `InpBedMutationCoordinator.cs` yang merupakan peringatan eksisting non-blocking)
  - **Total Kesalahan (Errors)**: `0`
  - **Durasi Build**: `1082,39` detik (`00:18:01.03` pada MSBuild)
- **Catatan Performa Build (Non-Blocking)**:
  Saat ini terdapat `60` berkas `Migrations\*.Designer.cs` yang belum diarsipkan (total `344,3` MB), sehingga kompilasi penuh `dotnet build` memerlukan waktu sekitar ~18 menit. Untuk pengarsipan berkas history migrasi secara terpisah di lain waktu, gunakan skrip resmi `tooling\migrations\Update-MigrationHistory.ps1`.

#### 3. Migrasi Database EF Core
- **Perintah**:
  ```powershell
  dotnet ef database update --no-build
  ```
- **Target Database**: `QuilvianNewDevHamzah` (terverifikasi berasal dari `appsettings.Development.json` dengan environment bawaan `Development`, tanpa override dari environment variable maupun user-secrets).
- **Migrasi yang Diterapkan pada Eksekusi Pertama**:
  1. `20261127073202_AddLabPatientResultDelivery`
  2. `20261130062236_AddDirectPaymentThresholdWorkflowAndPharmacyStockOpname`
  3. `20261130091504_AddBilAmbulanceTrip`
  4. `20261201032053_AddAccountingBudget`
  5. `20261201043036_AddEmgPreArrivalAmbulancePlan`
  6. `20261202024129_AddBilAmbulanceTripPricingSnapshot`
  7. `20261202072107_AddChartOfAccountTaxType`
- **Status Database Akhir (Verifikasi Ulang)**:
  - Berhasil memperoleh *exclusive lock* migrasi dan seluruh tabel/skema telah mutakhir (`No migrations were applied. The database is already up to date. Done.`, exit code `0`).
- **Catatan Model Snapshot (Non-Blocking)**:
  Perintah `dotnet ef migrations has-pending-model-changes --no-build` mencatat perbedaan model terhadap snapshot (`Changes have been made to the model since the last migration`, exit code `1`). Setelah ditelusuri pada selisih branch `MHamzah`, hal tersebut merupakan efek yang disengaja dari perbaikan konfigurasi Fluent API agar model EF Core sesuai dengan skema tabel PostgreSQL yang sudah ada:
  - `MstOnboardingTemplateTaskConfiguration.cs` (`PLAN-REPAIR-012 M21`): menghapus `HasDefaultValue(true)` pada `IsRequired` karena kolom tabel di database tidak memiliki `DEFAULT`.
  - `HrdFppeCaseLogConfiguration.cs` & `HrdOppeStaffEvaluationDetailConfiguration.cs` (`PLAN-REPAIR-018 M1`): memasangkan `.WithMany(e => e.CaseLogs)` dan `.WithMany(e => e.EvaluationDetails)` untuk menghilangkan kolom foreign key bayangan (`HrdFppeEngagementId` dan `HrdOppeStaffEvaluationId`) yang tidak ada di database.
  - Peringatan `RelationalEventId.PendingModelChangesWarning` juga telah diabaikan secara eksplisit pada `Program.cs` (baris 285 & 304), `Repositories/ApplicationDbContext.cs` (baris 1696), dan `Repositories/ApplicationDbContextFactory.cs` (baris 57).

#### 4. Konformansi QBE (`Invoke-QbeConformanceCheck.ps1`)
- **Mode**: `Strict`
- **Pemeriksaan Scope `WorkingTree`**:
  - **Perintah**: `powershell -ExecutionPolicy Bypass -File .\tooling\qbe\Invoke-QbeConformanceCheck.ps1 -Mode Strict`
  - **Total File Dievaluasi**: `0`
  - **Pelanggaran (Violations)**: `0`
  - **Review / Info**: `0` / `0`
  - **Hasil Akhir**: `PASS` (Exit Code `0`)
- **Pemeriksaan Scope `GitRange` (`a5b62203..HEAD`)** *(selaras dengan workflow CI `qbe-conformance.yml`)*:
  - **Perintah**: `powershell -ExecutionPolicy Bypass -File .\tooling\qbe\Invoke-QbeConformanceCheck.ps1 -BaseRef a5b62203bd02ff51824c81a4b48ea961999121b8 -HeadRef HEAD -Mode Strict`
  - **Total File Dievaluasi**: `101` (`10` berkas pada cakupan test dikecualikan dari `QBE-ENT-001`/`QBE-CFG-001`/`QBE-MOD-002`)
  - **Pelanggaran (Violations)**: `0`
  - **Review / Info**: `0` / `0`
  - **Hasil Akhir**: `PASS` (Exit Code `0`)

#### 5. Verifikasi Registry Otorisasi (`verify-authorization.sh`)
- **Perintah**:
  ```powershell
  & "C:\Program Files\Git\bin\bash.exe" ./tools/authorization-verifier/verify-authorization.sh --configuration Debug
  ```
- **Hasil Pengujian**:
  - `Modules = 116`, `Resources = 714`, `Actions = 2770`, `Fallback = 68` (`68 cocok persis`)
  - `Metadata gaps = 0`, `Naked (new) = 0`, `Naked (known) = 0`
  - `Required identities: 24 / 24 present.`
  - `AUTHORIZATION VERIFIER: PASS` (Exit Code `0`)

#### 6. Catatan Diagnostik Tambahan (Di Luar Solution & CI — Non-Blocking)
Saat mencoba menjalankan proyek uji terpisah `Tests/QuilvianSystemBackend.HumanResourceTests/QuilvianSystemBackend.HumanResourceTests.csproj` (di luar `QuilvianSystemBackend.sln` dan tidak dijalankan oleh workflow `.github/workflows/*.yml`), ditemukan kegagalan kompilasi pada dua berkas test lama (`WorkforcePayrollDataSaveTests.cs` error `CS0246` dan `WorkforcePayrollDataContractTests.cs` error `CS0117`) yang berasal dari commit upstream `a87dbf33` (sudah ada di `origin/QuilvianIntegrationBackend` sebelum branch `MHamzah`). Karena berada di luar cakupan aplikasi utama dan tidak menyentuh kontrak CI/PR, berkas tersebut tidak diubah selama audit ini.

---

### Berkas yang Diperbaiki (Bila Ada)
Tidak ada berkas source code C#, konfigurasi, maupun file migrasi yang perlu diubah selama proses audit ini; tindakan yang dijalankan hanya menerapkan 7 migrasi tertunda pada database lokal `QuilvianNewDevHamzah` dan menyimpan laporan audit ini.

---

### Rekomendasi Langkah Selanjutnya
Branch `MHamzah` (commit `7375f2e12985a5005fc4cfde49383837b5701b67`) telah terverifikasi aman dan siap diajukan untuk Pull Request ke branch integrasi tim (`QuilvianIntegrationBackEnd`).

Langkah selanjutnya:
```powershell
git add docs/pre-deploy-reports/pre-deploy-report-MHamzah-20261203-154600.md
git commit -m "chore(pre-pr): audit and conformance passed for PR to QuilvianIntegrationBackEnd"
git push origin MHamzah
# Buat Pull Request dari branch MHamzah ke QuilvianIntegrationBackend di GitHub
```

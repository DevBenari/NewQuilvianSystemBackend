# Laporan Perubahan Backend — `BE-FIN-148`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-148` |
| Judul | Utang jasa medis punya buku mutasi; potongan pembayaran dapat menyimpan rincian pajak dan pembalik |
| Slice | `MVP-J3` — Jalur bayar jasa tenaga medis (`EPIC FIN-27`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-25" |
| Trace | `FR-FIN-288`, `FR-FIN-293`, `FR-FIN-294`; `FIN-DES-145`, `FIN-DES-148` (juga kolom untuk `FIN-DES-149`); `FIN-VAL-322`, `FIN-VAL-326`, `FIN-VAL-330` |
| Contract version | `data/data-dictionary.md` bagian X.1 dan X.2; `02-backend-architecture.md` bagian X (Blueprint Revisi 24, disetujui pemilik 3 Desember 2026 menurut manifest) |
| Dependency | Tidak ada |
| Klasifikasi | `LOW` — hanya model, konfigurasi EF, dan `DbSet`; tanpa endpoint, service, atau logika bisnis |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `f46982485` (working tree memuat dokumen Medical Fee `BE-MDF-018`/`019` yang belum di-commit; tidak disentuh) |
| Tanggal | 4 Desember 2026 |
| Status | 🟡 — source selesai dan kriteria 1–4 terpenuhi menurut review. `dotnet build` Release dilaporkan lulus oleh pemilik (7 Desember 2026, 0 error). Migration milik `BE-FIN-149` |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `Payable` |
| Pemilik dan prefix | `Fin`, "Corporate / Finance — FinanceManagement / Finance", `ACTIVE` (`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 14) |
| Keberlakuan | `NEW CODE` untuk `FinMedicalServicePayableMovement`; `TOUCHED LEGACY` untuk `FinPaymentDeduction` |
| QBE yang berlaku | `QBE-MOD-001`/`QBE-MOD-002` (entity baru berprefiks `Fin` di modul terdaftar), `QBE-NAM-001` (nama `CK_`/`IX_`/`FK_`), `QBE-DB-001` (skema hanya berubah lewat migration; migration diserahkan ke `BE-FIN-149`) |
| Hak akses | Tidak ada endpoint yang dibuat atau disentuh |
| Wewenang | Source: dipakai. Membuat migration: **tidak** (milik `BE-FIN-149`, perlu izin terpisah). Database dan deployment: **tidak** |
| Hasil | Tidak ada pelanggaran yang ditemukan; checker QBE resmi `NOT RUN` |

## 1. Proses bisnis

Utang jasa tenaga medis (`FinMedicalServicePayable`) sudah ada, tetapi tidak punya buku mutasi. Akibatnya
saldo "Utang Jasa Medis" per tanggal tidak dapat dihitung, dan potongan pembayaran tidak dapat menyimpan
cara pajaknya dihitung. Task ini menyiapkan **tempat penyimpanan** untuk dua hal itu. Belum ada yang
menulis ke sana; penulisnya adalah task berikutnya.

**Contoh (kamus data X.1).** Utang dr. Budi Rp 20.000.000 diakui → satu baris `PENGAKUAN` 20.000.000
(saldo 0 → 20.000.000). Dibayar Rp 12.000.000 → satu baris `PEMBAYARAN-DOKUMEN` 12.000.000
(saldo 20.000.000 → 8.000.000) yang menunjuk pembayaran dan alokasinya. PPh 21 atas pembayaran itu
disimpan sebagai potongan `PPH21` dengan bruto 12.000.000, DPP 6.000.000, tarif 5%, nilai 300.000.

## 2. Berkas yang diubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/FinanceManagement/Payable/Models/FinMedicalServicePayableMovement.cs` | Baru | Entity buku mutasi + konstanta `FinMedicalServicePayableMovementTypes` (`PENGAKUAN`, `PEMBAYARAN-DOKUMEN`, `PENYESUAIAN`) |
| `Repositories/Configurations/Corporate/FinanceManagement/Payable/FinMedicalServicePayableMovementConfiguration.cs` | Baru | Tipe kolom, 5 check, 3 FK `Restrict`, 5 index |
| `Areas/Corporate/FinanceManagement/Payable/Models/FinPaymentDeduction.cs` | Diperbarui | 11 properti baru; konstanta `Pph23 = "PPH23"`, `Pph4_2 = "PPH4_2"`; komentar invariant diperbarui |
| `Repositories/Configurations/Corporate/FinanceManagement/Payable/FinPaymentDeductionConfiguration.cs` | Diperbarui | Check jenis diperluas, 2 check baru, tipe kolom baru, FK diri sendiri `Restrict`, unique parsial |
| `Repositories/ApplicationDbContext.cs` | Diperbarui | `DbSet<FinMedicalServicePayableMovement> FinMedicalServicePayableMovements` (+3 baris) |

Konfigurasi ditemukan otomatis lewat `ApplyConfigurationsFromAssembly` (`ApplicationDbContext.cs` baris ±1707), jadi tidak ada pendaftaran tambahan.

## 3. Pencocokan dengan kamus data

### 3.1 `FinMedicalServicePayableMovement` (X.1)

| Kolom | Kontrak | Source | Cocok |
| --- | --- | --- | :---: |
| `Id` | `uuid`, PK | `Guid Id`, `HasKey` | ✅ |
| `MedicalServicePayableId` | `uuid` wajib, FK `Restrict`, index (`MedicalServicePayableId`, `OccurredAt`) | `Guid`, `FK_FinMedicalServicePayableMovement_FinMedicalServicePayable_MedicalServicePayableId` `Restrict`, `IX_..._MedicalServicePayableId_OccurredAt` | ✅ |
| `MovementType` | `varchar(30)`, check 3 nilai | `MaxLength(30)` wajib, `CK_FinMedicalServicePayableMovement_Type` | ✅ |
| `Amount` | `numeric(18,2)`, check `> 0` | `HasPrecision(18,2)`, `CK_..._Amount` | ✅ |
| `BalanceBefore`, `BalanceAfter` | `numeric(18,2)`, check `>= 0` | `HasPrecision(18,2)`, `CK_..._BalanceNonNegative` | ✅ |
| `BusinessDate` | `date`, index | `HasColumnType("date")`, `IX_..._BusinessDate` | ✅ |
| `OccurredAt` | `timestamptz` | `timestamp with time zone` | ✅ |
| `PaymentId` | `uuid` null, FK → `FinPayment` `Restrict` | `Guid?`, `FK_..._FinPayment_PaymentId` `Restrict` | ✅ |
| `PaymentAllocationId` | `uuid` null, FK → `FinPaymentAllocation` `Restrict` | `Guid?`, `FK_..._FinPaymentAllocation_PaymentAllocationId` `Restrict` | ✅ |
| `ReferenceNumber` | `varchar(100)` null | `MaxLength(100)` | ✅ |
| `Notes` | `varchar(500)` null | `MaxLength(500)` | ✅ |
| `CorrelationId`, `CausationId` | `uuid` wajib | `Guid` | ✅ |
| Kolom audit `IdentityModel` | Diwariskan | Diwariskan; tipe waktu dan bawaan sama dengan `FinSupplierPayableMovementConfiguration` | ✅ |

### 3.2 `FinPaymentDeduction` (X.2)

| Kolom / aturan | Kontrak | Source | Cocok |
| --- | --- | --- | :---: |
| Check jenis | ditambah `PPH23`, `PPH4_2` | `CK_FinPaymentDeduction_Type` memuat 9 nilai | ✅ |
| `TaxableGrossAmount`, `TaxBaseAmount` | `numeric(18,2)` null | `decimal?`, `HasPrecision(18,2)` | ✅ |
| `TaxRatePercent` | `numeric(9,4)` null | `decimal?`, `HasPrecision(9,4)` | ✅ |
| `TaxPolicyVersion` | `varchar(50)` null | `MaxLength(100)` — **dilebarkan 4 Desember 2026 oleh `BE-FIN-154`** karena `PrlTaxPolicy.PolicyVersion` (Payroll) sampai 100 karakter; versi kebijakan yang sah tidak boleh gagal tersimpan | Delta |
| `TaxCalculationJson` | `jsonb` null | `HasColumnType("jsonb")` (pola `PrlPayrollOvertimeInputConfiguration`) | ✅ |
| `IsSystemCalculated`, `IsReversal` | `boolean` wajib, bawaan `false` | `bool`, `IsRequired().HasDefaultValue(false)` | ✅ |
| `IsReversal` ⇒ `ReversalOfDeductionId` | Check (`FIN-VAL-326`) | `CK_FinPaymentDeduction_Reversal`: `"IsReversal" = false OR "ReversalOfDeductionId" IS NOT NULL` | ✅ |
| `ReversalOfDeductionId` | FK diri sendiri `Restrict`; unique parsial `WHERE ReversalOfDeductionId IS NOT NULL` | `FK_FinPaymentDeduction_FinPaymentDeduction_ReversalOfDeductionId`; `IX_FinPaymentDeduction_ReversalOfDeductionId` unik, filter persis kontrak | ✅ |
| `TaxPeriodYear` | `integer` null | `int?` | ✅ |
| `TaxPeriodMonth` | `smallint` null, check 1–12 | `short?`, `HasColumnType("smallint")`, `CK_FinPaymentDeduction_TaxPeriodMonth` | ✅ |
| `CorrectionReason` | `varchar(500)` null | `MaxLength(500)` | ✅ |

## 4. Delta terhadap kontrak (dicatat, bukan mengubah kontrak)

| Delta | Alasan |
| --- | --- |
| Dua check tambahan pada buku mutasi: `CK_..._Balance` (PENGAKUAN menambah, PEMBAYARAN-DOKUMEN mengurangi, PENYESUAIAN dua arah) dan `CK_..._PaymentReference` (PEMBAYARAN-DOKUMEN wajib `PaymentId` dan `PaymentAllocationId`) | Kamus data X.1 menulis kedua aturan itu di kolom "Aturan"; buku mutasi supplier juga menegakkan rumus saldo di database (`CK_FinSupplierPayableMovement_Balance`). Tabel masih kosong, jadi tidak ada baris lama yang tertolak. Bila pemilik ingin aturan ini hanya di service, cukup hapus dua baris sebelum `BE-FIN-149` dibuat |
| Index tambahan `PaymentId`, `PaymentAllocationId`, `CorrelationId` | Mengikuti pola `FinSupplierPayableMovement`; tidak mengubah perilaku |
| Tanpa navigasi koleksi `Movements` pada `FinMedicalServicePayable` | Berkas itu di luar cakupan task (`Sudah ada`, tanpa perubahan). FK tetap terbentuk lewat `WithMany()`; task berikutnya membaca lewat `DbSet` |
| Check pembalik satu arah (⇒), berbeda dengan `FinReceiptDeduction` yang dua arah (⇔) | Mengikuti bunyi kamus data X.2. Unique parsial tidak menyertakan `IsDelete = false`, juga persis kontrak |

## 5. Kriteria penerimaan

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Kolom, tipe, null, check sesuai kamus data | Terpenuhi menurut review | Bagian 3 |
| (2) FK `Restrict`; unique parsial `ReversalOfDeductionId` | Terpenuhi menurut review | 4 FK baru semuanya `DeleteBehavior.Restrict`; `IX_FinPaymentDeduction_ReversalOfDeductionId` |
| (3) Konstanta `PPH23`, `PPH4_2` | Terpenuhi | `FinPaymentDeductionTypes.Pph23`, `Pph4_2` |
| (4) Tanpa perubahan perilaku | Terpenuhi pada source | Tidak ada service, controller, atau DTO yang diubah. `FinancePaymentService.ValidateDeductionType` (baris 1049) masih menolak `PPH23`/`PPH4_2`; jenis baru baru diterima di `BE-FIN-153` |

## 6. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| QBE preflight | Lulus (bagian Preflight) |
| Review diff dan scope | 3 berkas diubah (+79/−2 baris), 2 berkas baru; semuanya di daftar cakupan kartu. Tidak ada perubahan pada service, controller, DTO, `Program.cs`, atau migration |
| Pemeriksaan nama | Tidak ada nama `CK_`/`IX_`/`FK_` yang sama dengan constraint yang sudah ada |
| `dotnet build` | **PASS** — dilaporkan pemilik 7 Desember 2026: `dotnet build` project aplikasi (`-c Release --no-restore`) berhasil, 0 error; total 6 warning, seluruhnya NU1902/NU1903 untuk paket `SixLabors.ImageSharp` 3.1.11 (kerentanan paket yang sudah ada, di luar task); tidak ada peringatan kompilasi |
| Migration | **NOT GENERATED** — milik `BE-FIN-149` (`AddFinMedicalServicePayableMovementAndTaxDeductionDetail`), perlu izin `{WEWENANG-MIGRATION}` |
| Database | Tidak disentuh |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Langkah pemilik untuk menaikkan ke ✅:** `dotnet build` sudah lulus (7 Desember 2026, 0 error, tanpa peringatan baru di folder `FinanceManagement`); sisanya penerapan migration `BE-FIN-149` dan uji data.

## 7. Risiko

| Risiko | Penjelasan | Tindakan |
| --- | --- | --- |
| **Layar pembayaran Finance galat bila build ini dijalankan ke database yang belum menerima `BE-FIN-149`** | Model `FinPaymentDeduction` kini memetakan 11 kolom yang belum ada di tabel. EF membaca semua kolom setiap kali potongan dimuat (`FinancePaymentService`, `FinancePaymentsController`), sehingga daftar/detail/simpan pembayaran yang memuat potongan akan gagal dengan "column does not exist". `PendingModelChangesWarning` diabaikan di `Program.cs`, jadi aplikasi tetap menyala tanpa peringatan | Jangan menjalankan build ini terhadap database bersama sebelum `BE-FIN-149` diterapkan; rilis keduanya bersama (sesuai aturan rilis `MVP-J3`) |
| Check saldo tambahan | Penulis berikutnya (`BE-FIN-150`, `154`) harus mengisi `BalanceBefore`/`BalanceAfter` persis | Sudah tertulis di komentar entity |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap REV-25: YAML status, grafik (garis diratakan ulang), tabel gelombang, tabel task, register status, traceability `FR-FIN-288`, `293`, `294` |
| Langkah berikutnya | Pemilik: build sudah lulus. Lalu `BE-FIN-149` (butuh izin migration), dan `BE-FIN-150`/`152`/`153` yang kini boleh mulai dari sisi source |

# Laporan Perubahan Backend — `BE-FIN-157`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-157` |
| Judul | Register setoran pajak punya model, konfigurasi, dan tempat di `ApplicationDbContext` sesuai kamus data yang disetujui |
| Slice | `MVP-20` — Register setoran pajak (`EPIC FIN-28`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-26" (gelombang 1) |
| Trace | `FR-FIN-295` (bagian model); `FIN-DES-151`, `152`, `153`, `154`; `FIN-DEC-295`, `306`; `A-FIN-PJK-08`; `FIN-VAL-331`, `332`, `336`, `344` (lapis DB) |
| Contract version | `data/data-dictionary.md` bagian Y.1; `02-backend-architecture.md` bagian Y.3–Y.6 (Blueprint Revisi 25, **approved** Yasmin 9 Desember 2026 menurut `blueprint-manifest.md`) |
| Dependency | Tidak ada (gerbang `{KONTRAK-REGISTER}` terbuka 9 Desember 2026) |
| Klasifikasi | `LOW` — model, konfigurasi EF, `DbSet`, dan satu baris registry; tanpa endpoint, service, atau logika bisnis |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Opus 5.5 |
| Commit backend saat dikerjakan | `0fd66f63` (working tree memuat dokumen blueprint/roadmap Revisi 25 dan REV-26 yang belum di-commit; tidak disentuh selain penandaan status) |
| Tanggal | 9 Desember 2026 |
| Status | ✅ — source selesai; kriteria 1–6 terpenuhi; checker QBE Strict **PASS**; `dotnet build` **PASS** dilaporkan pemilik 9 Desember 2026; migration `BE-FIN-158` diterapkan pemilik pada hari yang sama |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `Tax` (baru, `FIN-DES-151`) |
| Pemilik dan prefix | `Fin`, "Corporate / Finance — FinanceManagement / Tax / Pajak", `ACTIVE` — baris **baru** `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 23 + catatan perubahan 2026-12-09 (lihat di bawah) |
| Keberlakuan | `NEW CODE` (`FinTaxDeposit`, `FinTaxDepositConfiguration`); `TOUCHED LEGACY` hanya `ApplicationDbContext.cs` (+1 `using`, +1 `DbSet`) |
| QBE yang berlaku | `QBE-ENT-001` (mewarisi `IdentityModel`), `QBE-ENT-002`, `QBE-NAM-001`/`002`/`004` (prefix `Fin`, tanpa `Trx*`), `QBE-CFG-001` (`IEntityTypeConfiguration` lengkap), `QBE-MOD-001`/`002`/`003` (penempatan + registry sebelum model pertama), `QBE-CODE-004` (unique `DepositNumber`), `QBE-DEL-001` (batal lewat kolom `IdentityModel`, tanpa hapus) |
| Hak akses | Tidak ada endpoint yang dibuat atau disentuh |
| Wewenang | Source: dipakai. Registry: baris submodule ditambahkan atas dasar `FIN-DES-151` yang disetujui pemilik Finance (preseden 2026-09-21, 2026-09-26, 2026-10-22). Migration: **tidak** (milik `BE-FIN-158`, gerbang `{WEWENANG-MIGRATION}`). Database dan deployment: **tidak** |
| Hasil | Checker QBE Strict: `PASS`, 3 berkas dievaluasi, 0 temuan |

**Mengapa registry disentuh.** Semua baris `Fin` di registry backend memuat alias `FinanceManagement`. Folder submodule
baru `Tax` tanpa baris sendiri akan cocok dengan sembilan baris Finance pada kedalaman yang sama, sehingga
`Resolve-RegistryOwnership` menyatakan kepemilikan **ambigu** dan menolak `FinTaxDeposit` (`QBE-MOD-002`) — kejadian yang
sama dengan `PatientRefund` pada 22 Oktober 2026. `QBE-MOD-003` mewajibkan pendaftaran **sebelum** berkas model pertama.
Barisnya: `Corporate / Finance | FinanceManagement / Tax / Pajak | BUSINESS DOMAIN / MODULE | Fin | ACTIVE`. Alias baru
`tax` dan `pajak` diperiksa: tidak ada folder `Tax`/`Pajak` lain di bawah `Areas/Corporate/**` sebelum `Models` (613 berkas
model Corporate), jadi resolusi berkas lama tidak berubah. Salinan registry di suite skill belum memuat baris ini.

## 1. Proses bisnis

Petugas pajak Finance menyetor pajak ke bank lalu mendapat NTPN. Register setoran mencatat setoran itu supaya status
setor per jenis × masa dapat diturunkan dan Accounting dapat membacanya. Task ini hanya menyiapkan **tempat penyimpanan**;
belum ada yang menulis atau membaca. Pencatatan, pembatalan, dan antarmuka Accounting dibangun `BE-FIN-159`; ringkasan masa
`BE-FIN-160`.

**Contoh (kamus data Y.1).** Dodi mencatat PPh 21 masa Juli 2027 Rp 15.000.000, setor 10 Agustus 2027, NTPN
`0A1B2C3D4E5F6G7H`, dari rekening operasional → satu baris `SPJ…0001`, `DepositTaxType = PPH21`, `TaxPeriodYear = 2027`,
`TaxPeriodMonth = 7`, `IsCancel = false`. Bila keliru, setoran dibatalkan (`IsCancel = true`, `CancelReason` "nominal
salah ketik") lalu dicatat ulang; NTPN yang sama boleh dipakai lagi karena setoran lama sudah tidak aktif.

## 2. Berkas yang diubah

| Berkas | Status | Isi |
| --- | --- | --- |
| `Areas/Corporate/FinanceManagement/Tax/Models/FinTaxDeposit.cs` | Baru | Entity `FinTaxDeposit` (13 kolom kontrak + kolom `IdentityModel`, navigasi `LegalEntity` dan `SourceBankAccount`) + konstanta `FinTaxDepositTypes` (delapan kode, `Ordered`, `All`, `IsKnown`, `GetLabel`, `ToInterfaceTaxType`) |
| `Repositories/Configurations/Corporate/FinanceManagement/Tax/FinTaxDepositConfiguration.cs` | Baru | Tipe kolom, 5 check, 5 index (4 kontrak + 1 index FK), 2 FK `Restrict`, token konkurensi |
| `Repositories/ApplicationDbContext.cs` | Diperbarui | `using ...FinanceManagement.Tax.Models`; `DbSet<FinTaxDeposit> FinTaxDeposits` (+5 baris) |
| `docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` | Diperbarui | 1 baris pemilik + 1 baris catatan perubahan 2026-12-09 |

Konfigurasi ditemukan otomatis lewat `ApplyConfigurationsFromAssembly` (`ApplicationDbContext.cs` baris ±1719), jadi tidak
ada pendaftaran tambahan. `Program.cs` tidak disentuh.

## 3. Pencocokan dengan kamus data Y.1

| Kolom / aturan | Kontrak | Source | Cocok |
| --- | --- | --- | :---: |
| `Id` | `uuid`, PK | `Guid Id = Guid.NewGuid()`, `HasKey` | ✅ |
| `DepositNumber` | `varchar(30)` wajib, unique | `MaxLength(30)` wajib; `UX_FinTaxDeposit_Number` unik tanpa filter | ✅ |
| `LegalEntityId` | `uuid` wajib, FK → `MstLegalEntity` `Restrict` | `Guid`; `HasOne(LegalEntity).WithMany()` `Restrict` | ✅ |
| `DepositTaxType` | `varchar(10)`, check delapan kode | `MaxLength(10)` wajib; `CK_FinTaxDeposit_DepositTaxType` `IN ('PPH21','PPH23','PPH4_2','PPH26','PPH25','PPH29','PPN','OTHER')` | ✅ |
| `TaxPeriodYear` | `integer`, check 2000–2100 | `int`, `integer`; `CK_FinTaxDeposit_TaxPeriodYear` | ✅ |
| `TaxPeriodMonth` | `smallint`, check 1–12 | `short`, `smallint`; `CK_FinTaxDeposit_TaxPeriodMonth` | ✅ |
| `DepositDate` | `date`, index | `DateOnly`, `date`; `IX_FinTaxDeposit_DepositDate` | ✅ |
| `Ntpn` | `varchar(50)` wajib, bagian unique parsial | `MaxLength(50)` wajib | ✅ |
| `Amount` | `numeric(18,2)`, check `> 0` | `HasPrecision(18,2)`; `CK_FinTaxDeposit_Amount` | ✅ |
| `SourceBankAccountId` | `uuid` wajib, FK → `MstBankAccount` `Restrict` | `Guid`; `HasOne(SourceBankAccount).WithMany()` `Restrict` | ✅ |
| `Notes` | `varchar(500)` null | `MaxLength(500)` | ✅ |
| `CancelReason` | `varchar(500)` null; check `IsCancel = true ⇒ CancelReason IS NOT NULL` | `MaxLength(500)`; `CK_FinTaxDeposit_CancelReason`: `"IsCancel" = false OR "CancelReason" IS NOT NULL` | ✅ |
| `RowVersion` | `uuid` wajib, token konkurensi | `Guid = Guid.NewGuid()`, `IsConcurrencyToken().IsRequired()` | ✅ |
| `IX_FinTaxDeposit_Period` | (`LegalEntityId`, `TaxPeriodYear`, `TaxPeriodMonth`, `DepositTaxType`) | Persis | ✅ |
| `UX_FinTaxDeposit_ActiveNtpn` | (`LegalEntityId`, `DepositTaxType`, `TaxPeriodYear`, `TaxPeriodMonth`, `Ntpn`) unik, `WHERE "IsCancel" = false AND "IsDelete" = false` | Persis, filter sama huruf per huruf | ✅ |
| Kolom batal | `IsCancel`, `CancelDateTime`, `CancelBy` dari `IdentityModel`; tanpa kolom `Status` | Diwariskan; tidak ada properti `Status` | ✅ |
| Kolom audit `IdentityModel` | Diwariskan | Tipe waktu dan bawaan sama dengan `FinBankDepositConfiguration` | ✅ |

**Pemetaan jenis (`FIN-DES-152`) pada `FinTaxDepositTypes.ToInterfaceTaxType`:** `PPH21`→`Pph21` (1), `PPH23`→`Pph23` (3),
`PPH4_2`→`Pph4Ayat2` (4), `PPH26`→`Pph26` (5), `PPH25`/`PPH29`→`Pph25Dan29` (6), `PPN`→`PpnKeluaran` (8), `OTHER`→`Lainnya` (9).
Enum yang dipakai adalah `AccountTaxType` yang **sudah ada** di master Bagan Akun Accounting
(`Areas/Corporate/AccountingManagement/MasterData/ChartOfAccount/Enums/AccountTaxType.cs`), nilainya sama dengan Lampiran A;
tidak bergantung pada berkas interface Lampiran A yang masih tertahan `{ACC-LAMPIRAN-A}`. Kode tak dikenal melempar
`ArgumentOutOfRangeException` — service `BE-FIN-159` memvalidasi lebih dulu dengan `IsKnown` (400, `FIN-VAL-331`).

## 4. Delta terhadap kontrak (dicatat, bukan mengubah kontrak)

| Delta | Alasan |
| --- | --- |
| Index kelima `IX_FinTaxDeposit_SourceBankAccountId` | Konvensi EF membuat index untuk setiap FK yang tidak menjadi kolom depan index lain; dinamai eksplisit supaya terlihat saat migration ditinjau, sama dengan `IX_FinBankDeposit_BankAccountId`. `LegalEntityId` tidak mendapat index sendiri karena sudah kolom depan `IX_FinTaxDeposit_Period`. Tidak mengubah perilaku |
| Navigasi `LegalEntity` dan `SourceBankAccount` | Kontrak hanya menyebut FK; navigasi tanpa koleksi balik (`WithMany()`) mengikuti pola `FinBankDeposit` dan konfigurasi Accounting yang merujuk `MstLegalEntity` |
| `FinTaxDepositTypes` memuat label tampilan dan pemetaan antarmuka | Kontrak Y.4 menempatkan "konstanta delapan kode" di berkas entity; label ("PPh 4(2)", "Pajak Lainnya") dipakai DTO `depositTaxTypeLabel` (`BE-FIN-159`) dan ringkasan masa (`BE-FIN-160`) supaya satu sumber. Tidak dipersistensi (`QBE-ENT-003`) |
| Baris registry baru | Bukan delta kontrak blueprint; prasyarat governance (`QBE-MOD-003`) yang roadmap REV-26 serahkan ke builder |

## 5. Kriteria penerimaan

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Kolom, tipe, panjang, null, bawaan persis kamus data Y.1 | Terpenuhi menurut review | Bagian 3 |
| (2) Check `FIN-VAL-331`, `332`, `336`, `344` | Terpenuhi menurut review | 5 check constraint (bagian 3) |
| (3) Empat index kontrak termasuk unique parsial | Terpenuhi menurut review | `IX_..._Period`, `UX_..._ActiveNtpn`, `UX_..._Number`, `IX_..._DepositDate` (+1 index FK, bagian 4) |
| (4) FK `Restrict` ke `MstLegalEntity` dan `MstBankAccount` | Terpenuhi menurut review | Dua `OnDelete(DeleteBehavior.Restrict)` |
| (5) Pemetaan jenis `FIN-DES-152` | Terpenuhi pada source | `FinTaxDepositTypes.ToInterfaceTaxType` (bagian 3) |
| (6) Tanpa service, controller, atau perubahan perilaku runtime | Terpenuhi pada source | Tidak ada pemakai `FinTaxDeposits`; `PendingModelChangesWarning` diabaikan (`Program.cs` baris 285/304, `ApplicationDbContext.cs` ±1716) dan aplikasi tidak memanggil `Migrate()` saat start, jadi model tanpa migration tidak mengganggu startup |

## 6. Validasi

| Pemeriksaan | Hasil |
| --- | --- |
| QBE preflight | Lulus (bagian Preflight) |
| Checker QBE resmi | **PASS** — `tooling/qbe/Invoke-QbeConformanceCheck.ps1 -Mode Strict -Path <3 berkas source>` via `-Command`: "Files evaluated: 3", VIOLATION 0, REVIEW 0, INFO 0, "Final result: PASS" (9 Desember 2026) |
| Review diff dan scope | 2 berkas diubah (+7 baris: `ApplicationDbContext.cs` +5, registry +2), 2 berkas baru; semuanya dalam cakupan kartu atau prasyarat preflight. Tidak ada perubahan service, controller, DTO, `Program.cs`, atau migration |
| Bentrok nama | Nama sederhana `Tax` tidak dipakai sebagai tipe di namespace `FinanceManagement` maupun `Configurations.Corporate.FinanceManagement` (namespace baru `...Tax` aman); `MstBankAccount`, `MstLegalEntity`, `AccountTaxType` masing-masing hanya satu definisi |
| Pemeriksaan nama constraint | Nama `CK_FinTaxDeposit_*`, `IX_`/`UX_FinTaxDeposit_*` belum dipakai tabel lain |
| `dotnet restore` / `dotnet build` | **PASS** — dilaporkan pemilik 9 Desember 2026 ("build sudah lulus"); angka error/warning tidak disampaikan. Dijalankan pemilik, bukan agent |
| Migration | **NOT GENERATED** — `AddFinTaxDeposit` milik `BE-FIN-158`, gerbang `{WEWENANG-MIGRATION}` |
| Database | Tidak disentuh |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

**Pembaruan 9 Desember 2026:** build lulus dan migration diterapkan menurut pemilik; status naik ke ✅. Teks asli: jalankan `dotnet build` project aplikasi dan laporkan hasilnya (0 error
diharapkan). Migration dan uji data adalah DoD `BE-FIN-158`/`159`, bukan task ini.

## 7. Risiko

| Risiko | Penjelasan | Tindakan |
| --- | --- | --- |
| Kompilasi | Tertutup: build lulus menurut pemilik (9 Desember 2026) | — |
| Migration yang dibangkitkan berbeda dari kamus data | `dotnet ef migrations add` membaca konfigurasi ini; filter unique parsial dan check harus terbawa persis | Tinjau berkas `AddFinTaxDeposit` terhadap bagian 3 laporan ini (`BE-FIN-158` kriteria 1–2) |
| Registry dua salinan berselisih | Baris `Tax` hanya di salinan backend yang dibaca checker; salinan suite skill tertinggal (sudah terjadi pada baris Finance lain) | Penyelarasan milik pemegang registry |
| `FIN-OQ-157` | Bila jawabannya "satu NTPN hanya untuk satu kewajiban", unique parsial dipersempit | Revisi kecil sebelum `BE-FIN-158` dibuat bila jawabannya sudah ada |

## 8. Catatan penutup

| Hal | Isi |
| --- | --- |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap REV-26: grafik (garis diratakan ulang), tabel gelombang, tabel task, register status, traceability `FR-FIN-295` |
| Task berikutnya | `BE-FIN-158` (migration, menunggu izin pemilik); `BE-FIN-156` menunggu `{ACC-LAMPIRAN-A}` |

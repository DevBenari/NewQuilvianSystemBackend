# Laporan Perubahan Backend — `BE-FIN-149`

## Metadata

| Field | Nilai |
| --- | --- |
| Task ID | `BE-FIN-149` |
| Judul | Skema database cocok dengan model — migration `AddFinMedicalServicePayableMovementAndTaxDeductionDetail` |
| Slice | `MVP-J3` — Jalur bayar jasa tenaga medis (`EPIC FIN-27`) |
| Roadmap | `roadmap/01-backend-roadmap.md`, bagian "AMENDMENT ROADMAP REV-25" |
| Trace | `FIN-DES-145`, `FIN-DES-148`; `02-backend-architecture.md` X.5; kamus data X.1, X.2 |
| Contract version | Blueprint Revisi 24 (disetujui pemilik 3 Desember 2026 menurut manifest) |
| Dependency | `BE-FIN-148` 🟡 (model ada, belum di-build); `{WEWENANG-MIGRATION}` |
| Klasifikasi | `MEDIUM` — satu migration aditif (1 tabel baru, 11 kolom baru, 1 check diganti, 3 index daftar pada tabel yang sudah ada), snapshot ±7 MB, Designer ditulis manual |
| Task mode | `BACKEND` |
| Target tulis | `NewQuilvianSystemBackend`, branch `Yasmina` |
| Model | Claude Sonnet 5.5 |
| Commit backend saat dikerjakan | `f46982485` (working tree memuat `BE-FIN-148` dan dokumen `BE-MDF-018`/`019` yang belum di-commit; tidak disentuh) |
| Tanggal | 4 Desember 2026 |
| Status | 🟡 — berkas migration, Designer, dan snapshot selesai; kriteria 1–3 terpenuhi menurut review. `dotnet build` Release dilaporkan lulus oleh pemilik (7 Desember 2026, 0 error). Kriteria 4 terpenuhi: migration diterapkan ke database uji pemilik (7 Desember 2026). **Belum:** uji mundur `X.T16` dan pemeriksaan migration kosong (`Probe`), dikerjakan pemilik |

## Backend Governance Preflight

| Butir | Hasil |
| --- | --- |
| Area / Module / Submodule | `Corporate` / `FinanceManagement` / `Payable` |
| Pemilik dan prefix | `Fin`, `ACTIVE` (`docs/engineering/MODULE_OWNERSHIP_PREFIX_REGISTRY.md` baris 14) |
| Keberlakuan | `NEW CODE` (migration baru untuk tabel baru dan kolom baru) |
| QBE yang berlaku | `QBE-DB-001` (skema berubah lewat migration, bukan SQL langsung), `QBE-NAM-001` (nama `PK_`/`FK_`/`IX_`/`CK_`) |
| Wewenang membuat migration | **Dipakai.** Dasarnya: perintah pemilik "Kerjakan BE-FIN-149" (task ini memang hanya berisi pembuatan migration), ditambah preferensi pemilik 5 Oktober 2026 di `AGENTS.md` baris 167 (berkas migration, Designer, dan snapshot disertakan; pemilik menjalankan `dotnet ef database update` sendiri). Preseden: `BE-MDF-021`, `BE-FIN-144` |
| Wewenang menjalankan migration | **Tidak dipakai.** Tidak ada perintah ke database |
| Build | **Tidak dijalankan** (larangan pada task ini) |
| Hasil | Tidak ada pelanggaran yang ditemukan; checker QBE resmi `NOT RUN` |

## 1. Proses bisnis

`BE-FIN-148` sudah menambahkan buku mutasi utang jasa medis dan kolom rincian pajak ke model aplikasi.
Migration ini menyiapkan tabel dan kolom yang sama di database. Tanpa migration ini, build `BE-FIN-148`
yang dijalankan ke database akan membuat layar pembayaran Finance galat, karena kolom yang dibaca
belum ada.

## 2. Berkas

| Berkas | Status | Isi |
| --- | --- | --- |
| `Migrations/20261204090000_AddFinMedicalServicePayableMovementAndTaxDeductionDetail.cs` | Baru | `Up` dan `Down` |
| `Migrations/20261204090000_AddFinMedicalServicePayableMovementAndTaxDeductionDetail.Designer.cs` | Baru | `[Migration]` + `BuildTargetModel` = isi `BuildModel` snapshot baru (identik, diperiksa dengan perbandingan string penuh) |
| `Migrations/ApplicationDbContextModelSnapshot.cs` | Diperbarui | +213/−1 baris di lima tempat: entity baru, blok `FinPaymentDeduction`, blok `FinMedicalServicePayable` (3 index, amandemen bagian 9), dan dua blok relasi |

`Migrations/MigrationMetadata.g.cs` tidak diubah. Designer baru tetap berada di `Migrations/` (sama dengan
`20261203090000`), sehingga atribut `[Migration]`-nya ikut dikompilasi.

**Cara pembuatan.** Berkas ditulis manual, bukan oleh `dotnet ef migrations add`, karena build dilarang
pada task ini. Dasarnya adalah snapshot saat ini. Designer migration terakhir (`20261203090000`) terbukti
identik dengan snapshot sebelum perubahan, jadi tidak ada model dari branch lain yang tertinggal.

## 3. Isi migration

### 3.1 `Up`

| Urutan | Operasi | Keterangan |
| ---: | --- | --- |
| 1 | `DropCheckConstraint` `CK_FinPaymentDeduction_Type` | Dibuat ulang di langkah 6 dengan dua nilai baru |
| 2 | `AddColumn` ×11 pada `FinPaymentDeduction` | 9 nullable (`CorrectionReason` varchar(500), `ReversalOfDeductionId` uuid, `TaxBaseAmount`/`TaxableGrossAmount` numeric(18,2), `TaxRatePercent` numeric(9,4), `TaxPolicyVersion` varchar(50), `TaxCalculationJson` jsonb, `TaxPeriodYear` integer, `TaxPeriodMonth` smallint); 2 boolean wajib dengan bawaan `false` (`IsReversal`, `IsSystemCalculated`) |
| 3 | `CreateTable` `FinMedicalServicePayableMovement` | 14 kolom kontrak + 10 kolom audit; PK; 5 check; 3 FK `Restrict` (ke `FinMedicalServicePayable`, `FinPaymentAllocation`, `FinPayment`) |
| 4 | `CreateIndex` unik terfilter `IX_FinPaymentDeduction_ReversalOfDeductionId` | Filter `"ReversalOfDeductionId" IS NOT NULL` |
| 5 | `CreateIndex` ×5 pada tabel mutasi | `BusinessDate`, `CorrelationId`, `PaymentAllocationId`, `PaymentId`, (`MedicalServicePayableId`, `OccurredAt`) |
| 6 | `AddCheckConstraint` ×3 pada `FinPaymentDeduction` | `_Reversal`, `_TaxPeriodMonth`, `_Type` (9 nilai) |
| 7 | `AddForeignKey` `FK_FinPaymentDeduction_FinPaymentDeduction_ReversalOfDeductionId` | Ke diri sendiri, `Restrict` |

### 3.2 `Down`

Kebalikan persis dari `Up`: hapus FK pembalik, hapus tabel mutasi, hapus index, hapus tiga check, hapus 11
kolom, lalu pasang kembali check jenis tujuh nilai.

## 4. Kriteria penerimaan

| Kriteria | Status | Bukti |
| --- | --- | --- |
| (1) Satu migration | Terpenuhi | Satu pasang berkas `20261204090000_…` |
| (2) Check jenis potongan bertambah tanpa menolak baris lama | Terpenuhi menurut review | Check baru adalah superset dari yang lama (7 nilai lama + `PPH23`, `PPH4_2`). Check baru lainnya lolos untuk baris lama: `IsReversal` bawaan `false` → `_Reversal` lolos; `TaxPeriodMonth` null → `_TaxPeriodMonth` lolos; unique parsial tidak menyentuh baris dengan `ReversalOfDeductionId` null |
| (3) `Down` bersih | Terpenuhi pada source | Bagian 3.2. Catatan: `Down` **sengaja gagal** bila sudah ada potongan `PPH23`/`PPH4_2`, agar data pajak tidak hilang diam-diam |
| (4) Diterapkan ke database uji | **Belum** | Wewenang eksekusi database tidak diberikan; pemilik yang menjalankan |

## 5. Validasi

| Pemeriksaan | Hasil | Cara |
| --- | --- | --- |
| Isi `BuildTargetModel` Designer baru = isi `BuildModel` snapshot baru | `PASS` (identik; diperiksa ulang sesudah amandemen index) | Perbandingan string penuh (Python) |
| Designer `20261203090000` = snapshot sebelum perubahan (dasar yang dipakai tidak tertinggal) | `PASS` (identik) | Perbandingan string penuh |
| Diff snapshot hanya di blok Finance Payable | `PASS` — semua potongan di blok `FinMedicalServicePayableMovement`, `FinPaymentDeduction`, `FinMedicalServicePayable` (index), dan blok relasinya | `git diff -U1` |
| Snapshot = konfigurasi `BE-FIN-148` | `PASS` menurut review — tipe kolom, presisi, panjang, bawaan, teks check, FK, dan filter index sama persis | Review berdampingan |
| Urutan isi snapshot mengikuti cara EF | `PASS` menurut review — properti urut abjad ordinal (Id di depan), index urut jumlah kolom lalu nama (dibuktikan pada blok `MdfFinanceHandoff`), check urut nama, FK urut nama kolom | Pembandingan dengan blok yang dihasilkan EF |
| Urutan migration | `PASS` — `20261204090000` > `20261203090000` (terbaru) | Daftar `Migrations/` |
| Panjang nama | 4 nama melewati 63 karakter: dua FK tabel mutasi (84 dan 76), FK pembalik (64), dan index (`MedicalServicePayableId`, `OccurredAt`) (70). PostgreSQL memotongnya dengan `NOTICE`, dan setelah dipotong tidak ada yang bentrok dengan nama lain di snapshot. Preseden yang sudah diterapkan: `FK_FinSupplierPayableMovement_FinSupplierPayable_SupplierPayableId` (66) | Skrip pemeriksa |
| `dotnet build` | **PASS** — dilaporkan pemilik 7 Desember 2026: `dotnet build` project aplikasi (`-c Release --no-restore`) berhasil, 0 error; total 6 warning, seluruhnya NU1902/NU1903 untuk paket `SixLabors.ImageSharp` 3.1.11 (kerentanan paket yang sudah ada, di luar task); tidak ada peringatan kompilasi | Pernyataan pemilik |
| `dotnet ef database update` | **PASS** — dilaporkan pemilik 7 Desember 2026: `dotnet ef database update --no-build --configuration Release` → "Applying migration '20261204090000_AddFinMedicalServicePayableMovementAndTaxDeductionDetail'. Done." Pada eksekusi yang sama ikut diterapkan migration berikutnya `20261204234216_AddMstUnitCostComponentAndPharmacyMasterData` (bukan bagian task ini) | Pernyataan pemilik |
| `X.T16` (mundur di database uji) | **NOT RUN** | — |

`AUTOMATED TEST: NOT APPLICABLE — backend tidak memelihara project test otomatis (rules/backend/TEST_POLICY.md)`

## 6. Langkah pemilik

1. `dotnet build` (sekaligus memvalidasi `BE-FIN-148`). Hasil yang diharapkan: `0 Error(s)`.
2. `dotnet ef migrations list`: `20261204090000_AddFinMedicalServicePayableMovementAndTaxDeductionDetail` muncul sebagai *Pending*.
3. `dotnet ef database update` pada database uji. Hasil yang diharapkan: `Applying migration '20261204090000_AddFinMedicalServicePayableMovementAndTaxDeductionDetail'. Done.`
4. Pemeriksaan baca-saja (pilihan):

```sql
SELECT conname FROM pg_constraint
WHERE conrelid = 'public."FinPaymentDeduction"'::regclass AND contype = 'c' ORDER BY conname;
-- harapan: CK_..._Amount, _Direction, _OtherReason, _Reversal, _TaxPeriodMonth, _Type

SELECT count(*) FROM public."FinMedicalServicePayableMovement";  -- harapan 0
```

5. (Pilihan, `X.T16`) Mundur ke `20261203090000_AddMdfServiceFeePaymentRoute`, pastikan skema kembali dan baris potongan lama utuh, lalu maju lagi.
6. Pastikan `dotnet ef migrations add Probe` (lalu dibuang) menghasilkan migration **kosong**. Ini bukti bahwa snapshot tulisan manual cocok dengan model.

## 7. Risiko

| Risiko | Penjelasan | Tindakan |
| --- | --- | --- |
| Snapshot ditulis manual | Bila ada selisih kecil dengan yang akan dihasilkan EF, migration berikutnya membawa operasi tambahan yang tidak diharapkan | Langkah pemilik 6 |
| Beban kompilasi | Designer baru ±168 ribu baris ikut dikompilasi (latar `OutOfMemoryException`, `MigrationMetadata.g.cs`) | Bila build berat, pemilik dapat menjalankan `tooling\migrations\Update-MigrationHistory.ps1` untuk mengarsipkan Designer lama |
| Urutan rilis | Build `BE-FIN-148` tanpa migration ini membuat layar pembayaran galat | Rilis dan terapkan bersamaan (aturan rilis `MVP-J3`) |
| `Down` gagal bila ada `PPH23`/`PPH4_2` | Disengaja | Tangani baris itu bersama pemilik Finance sebelum mundur |

## 8. Amandemen 4 Desember 2026 — index daftar utang jasa medis

Atas permintaan pemilik ("query GET dibuat ringan dan efektif untuk data yang banyak", saat `BE-FIN-150` dikerjakan),
migration ini — yang **belum diterapkan** ke database mana pun — ditambah tiga index partial pada `FinMedicalServicePayable`.
Karena belum diterapkan, menambahkannya ke migration ini tidak menimbulkan migration baru maupun riwayat ganda.

| Index | Kolom | Filter | Melayani |
| --- | --- | --- | --- |
| `IX_FinMedicalServicePayable_RecognizedAt_Id` | `RecognizedAt`, `Id` | `"IsDelete" = false` | Urutan bawaan daftar (terbaru dulu) dan `MAX(RecognizedAt)` pada status intake |
| `IX_FinMedicalServicePayable_PeriodCode_RecognizedAt` | `PeriodCode`, `RecognizedAt` | idem | Filter periode + urutan |
| `IX_FinMedicalServicePayable_PayeeReferenceId_RecognizedAt` | `PayeeReferenceId`, `RecognizedAt` | idem | Filter penerima + urutan |

Perubahan: `FinMedicalServicePayableConfiguration.cs` (+14), `Up` (3 `CreateIndex`), `Down` (3 `DropIndex`), snapshot (+12),
Designer disusun ulang dari snapshot dan diperiksa identik. Semua nama ≤ 57 karakter. Tabel `FinMedicalServicePayable`
saat ini kosong atau kecil, jadi pembuatan index tidak menahan tabel lama. Index ini menambah sedikit biaya tulis pada
intake, yang volumenya rendah.

**Amandemen kedua (4 Desember 2026, `BE-FIN-154`):** kolom `FinPaymentDeduction.TaxPolicyVersion` dilebarkan dari
`varchar(50)` ke `varchar(100)` di model, konfigurasi, `Up`, dan snapshot. Alasannya, versi Kebijakan PPh di Payroll
(`PrlTaxPolicy.PolicyVersion`) boleh sampai 100 karakter; dengan 50, penyimpanan baris PPh 21 sistem akan gagal untuk
versi yang sah. Designer disusun ulang dari snapshot dan diperiksa identik. Kamus data X.2 masih menulis 50, perlu
diperbarui lewat blueprint.

## 9. Catatan penutup

| Hal | Isi |
| --- | --- |
| Perubahan sampingan | `NONE` |
| Interupsi | `NONE` |
| Status Git | Tidak ada yang di-stage atau di-commit |
| Penandaan | Roadmap REV-25: YAML status, grafik, tabel gelombang, tabel task, register status, traceability `FR-FIN-288` |
| Langkah berikutnya | Pemilik: langkah 1–3 di atas, lalu task ini bisa dinaikkan ke ✅. Dari sisi source, `BE-FIN-150`/`152`/`153` sudah boleh mulai |

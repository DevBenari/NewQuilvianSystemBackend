# Fase 9 — FIN-02 Laporan "Periode dan Perhitungan Jasa" (18 Des 2026)

Sumber: master plan §4.8 (F02-BE-01..08, F02-FE-01..09). Status: **di source, belum dibuild, belum dijalankan, belum dilihat di browser.**

## 1. Keputusan pemilik (18 Des 2026)

| Keputusan | Pilihan |
|---|---|
| Basis tanggal bawaan | `INVOICE` = tanggal bisnis finalisasi (WIB, DEC-09/10). Basis lain dapat dipilih: `SERVICE`, `MEDICAL_FEE`, `PAYMENT`. |
| "Unit pelayanan" | Unit kunjungan (`RegPatientEncounter.ServiceUnitId` lewat `BilInvoice.EncounterId`), digabung saat baca. Tanpa kolom baru, tanpa DDL. |
| Cakupan | 4 endpoint BE + 3 tab FE. Ekspor dan API-15 (rekonsiliasi ekspor) **tidak** dikerjakan. |
| Kategori alokasi | Tetap DEC-08: lima kategori ditunda. Layar hanya menampilkan Pendapatan, Jasa Dokter, dan Belum Dialokasikan (= Pendapatan − hak jasa; **bukan** kategori RS). |

## 2. Yang dibangun

### Backend (`Areas/Corporate/FinanceManagement/ServiceFeeReports/`)
- `GET api/v1/corporate/finance-management/service-fee-reports/unit-summary` — izin `FinanceServiceFeeReport:Read`.
- `GET .../transactions` — `Read`; nilai jasa per baris hanya bila `ReadFees` (selain itu `null`); identitas pasien utuh hanya bila `ReadPatientIdentity`.
- `GET .../medical-fees` — `ReadFees`; nama penerima utuh hanya bila `ReadPayeeIdentity`.
- `GET .../exceptions` — `Read`; tanpa identitas; pindai dibatasi 5000 baris, keluaran 1–500.
- Filter bersama: `periodBasis`, `startDate`, `endDate` (maks 366 hari), `serviceUnitId`, `payerKind`, `payeeReferenceId`, `status`, `paymentRoute`, `search` (nomor invoice), `invoiceId` (penelusuran), paginasi server (maks 100/halaman).
- Penanda izin eksplisit `ReadPatientIdentity`, `ReadPayeeIdentity` (`ServiceFeeReportExplicitPermissions.cs`).
- Jejak akses: tab, pengguna, apakah identitas dibuka, jumlah baris — tanpa nama, nominal, atau filter penerima.
- Perubahan pada berkas lama: `MedicalFeePaymentTraceReader.DeriveStatus` dibuat `public static` (agar status pembayaran dari sumber sama persis dengan jejak Medical Fee); registrasi DI di `BillingManagementServiceCollectionExtensions.cs`.

### Frontend
- Route `/finance/service-fee-periods` (route `/finance/monitoring` tidak diubah); menu "Periode dan Perhitungan Jasa" di grup Cash Monitoring (tambahan satu butir pada `menu-items.jsx`, izin `FinanceServiceFeeReport:Read`).
- Tiga tab memakai tab bawaan `DataFilter`; filter bersama; penelusuran Rekap → (unit) → Detail Transaksi → (invoice) → Jasa Dokter dengan breadcrumb yang dapat diklik dan membawa rentang/basis/unit.
- Header cakupan selalu menyebut basis, rentang yang benar-benar dipakai server, dan catatan cakupan; tanggal yang diisi server ditandai.
- Tiga dimensi status terpisah: persetujuan hasil jasa (`Calculated/Verified/Approved/HandedOff`), jalur bayar (`FINANCE_AP/PAYROLL/HELD`), posisi pembayaran dari sumber (`MdfPaymentTraceStatuses`); pelunasan pasien tersendiri.
- Kewajiban (hak jasa) dan realisasi (diterima dari pasien) dipisah; kolom tingkat invoice diberi label dan catatan "jangan dijumlahkan".
- Keadaan: memuat, kosong, galat + Coba Lagi, akses ditolak (gate), validasi tanggal, sebagian (PARTIAL), pengecualian, nilai disembunyikan (tanpa `ReadFees`), identitas disamarkan.
- Pengecualian dibuka lewat tombol di Hero (bukan tab keempat).

## 3. Aturan grain (gerbang "total cocok per sumber, tanpa inflasi kartesian")

| Angka | Grain | Cara menghindari penggandaan |
|---|---|---|
| Tagihan kotor, diskon baris, net | baris invoice aktif | agregat sendiri per tabel sumber, digabung lewat id |
| Jasa Dokter per unit | rincian jasa (`MdfServiceFeeDetail`) per baris invoice | dijumlah per `InvoiceItemId` lalu per unit; baris dengan dua penerima tidak menggandakan pendapatan |
| Jumlah invoice | invoice distinct | dihitung terpisah per unit dan untuk total; jumlah antar-unit boleh ≠ total |
| Diskon tingkat invoice | invoice | dilaporkan terpisah, tidak dibagi ke unit |
| Diterima dari pasien | alokasi per invoice (pembalikan = −jumlah) | tingkat invoice, tidak dipecah ke unit |
| Ringkasan Jasa Dokter | `DetailTotalAmount` per rincian; `FeeFinalTotalAmount` per hasil jasa **distinct** | dua angka sengaja terpisah (koreksi dapat membedakan) |

Data tidak lengkap tampil sebagai status (`PARTIAL`/`EXCEPTION`/`FEE_NOT_CALCULATED`), **bukan** nol.

## 4. Batas yang diketahui (tidak disembunyikan)

1. Hanya invoice final (`FINAL/CLOSED/SETTLED_BY_WRITE_OFF`); invoice terbuka tidak masuk.
2. Refund pasien dan penghapusan piutang belum mengurangi penerimaan selain pembalikan alokasi (E-18 belum diverifikasi).
3. Basis `PAYMENT`: nilai invoice penuh, penerimaan hanya yang jatuh pada rentang.
4. Invoice lama tanpa `InvoiceBusinessDate`: dibaca dari `InvoiceDate` dengan batas hari WIB (tidak di-backfill).
5. Agregat jasa pada Rekap Unit terlihat dengan `Read` (hanya agregat). Rincian per penerima butuh `ReadFees`. **Perlu keputusan pemilik** bila agregat jasa harus ikut `ReadFees`.
6. `PAYROLL_CLAIM_MISMATCH` (klaim vs nilai akhir termasuk koreksi) tidak dimasukkan ke pengecualian laporan; tersedia pada jejak per hasil jasa.
7. Filter jenis penjamin (`payerKind`) ada di BE, **tidak** ditampilkan di FE karena daftar nilainya belum ada sebagai konstanta.
8. Tanpa ekspor dan tanpa API-15.
9. Rekap Unit dipaginasi di memori (jumlah unit kecil); Detail Transaksi dan Jasa Dokter dipaginasi di database.
10. Pencarian nomor invoice memakai `ILIKE` (PostgreSQL); tidak terbukti di SQLite.

## 5. DDL — hanya usulan, tidak dijalankan (tanpa migration)

Periksa dulu apakah indeks serupa sudah ada. Bila belum dan ada keluhan performa pada data besar, jalankan sendiri (aman diulang):

```sql
CREATE INDEX IF NOT EXISTS "IX_BilInvoice_InvoiceBusinessDate_Final"
  ON public."BilInvoice" ("InvoiceBusinessDate")
  WHERE "IsDelete" = false AND "Status" IN ('FINAL','CLOSED','SETTLED_BY_WRITE_OFF');
CREATE INDEX IF NOT EXISTS "IX_BilInvoiceItem_InvoiceId_Active"
  ON public."BilInvoiceItem" ("InvoiceId") WHERE "IsDelete" = false AND "Status" = 'ACTIVE';
CREATE INDEX IF NOT EXISTS "IX_MdfServiceFeeDetail_InvoiceItemId"
  ON public."MdfServiceFeeDetail" ("InvoiceItemId") WHERE "IsDelete" = false;
CREATE INDEX IF NOT EXISTS "IX_BilPaymentAllocation_Target_AllocatedAt"
  ON public."BilPaymentAllocation" ("TargetType", "TargetId", "AllocatedAt") WHERE "IsDelete" = false;
```

Baca-saja untuk mencocokkan angka dengan layar (sebelum/sesudah UAT), satu bulan:

```sql
-- Total hak jasa per rincian vs nilai akhir distinct per hasil jasa (kedua angka tampil terpisah di layar)
SELECT SUM(d."CalculatedAmount") AS detail_total,
       (SELECT SUM(f."FinalAmount") FROM public."MdfServiceFee" f
         JOIN public."MdfFeePeriod" p ON p."Id" = f."PeriodId"
        WHERE f."IsDelete" = false AND p."PeriodEnd" BETWEEN DATE '2027-01-01' AND DATE '2027-01-31') AS fee_final_total
FROM public."MdfServiceFeeDetail" d
JOIN public."MdfServiceFee" f ON f."Id" = d."ServiceFeeId" AND f."IsDelete" = false
JOIN public."MdfFeePeriod" p ON p."Id" = f."PeriodId"
WHERE d."IsDelete" = false AND p."PeriodEnd" BETWEEN DATE '2027-01-01' AND DATE '2027-01-31';
```

## 6. Pengujian

- **Backend** — `ServiceFeeReportPhase9Tests.cs` (≈27 kasus: tiga kategori per unit, invoice distinct tanpa penggandaan, dua penerima satu baris, diskon baris vs invoice, penerimaan bersih dengan pembalikan, unit tidak diketahui/jasa melebihi pendapatan, status sebagian, empat basis tanggal, validasi 400, masking dan `FeeAmount` null, status pelunasan, paginasi, ringkasan jasa distinct, status pembayaran dari sumber, bentrok jalur, filter penerima/jalur/status, penelusuran invoice, pengecualian tanpa mengubah data) + satu penegasan matriks izin `ServiceFeeReportsController` di `MedicalFeeDownstreamPermissionTests.cs`.
- **Frontend** — `tests/unit/finance-service-fee-report-phase9.test.mjs` (16 kasus; termasuk pagar kontrak terhadap source BE).

## 7. Laporan hasil pemeriksaan

- UI GATE: REUSE (Hero, DataFilter+tab bawaan, FilterSelect, FilterDatePicker, ResourceFilterSelect, SummaryGrid, DataTable, Pagination, InformationAlert, BaseButton, StatusBadge, RowActionMenu, BaseDetailSection, FinanceBreadcrumb). Tanpa CSS baru, tanpa elemen mentah/warna literal. `check-css-usage`: 0 temuan pada 2 berkas.
- AUTOMATED TEST: FE `finance-service-fee-report-phase9.test.mjs` 16/16 lulus; bersama `finance-medical-service-payable-phase8.test.mjs` 26/26 lulus. ESLint: exit 0, 2 peringatan `react-hooks/set-state-in-effect` pada hook baru (pola yang sama muncul pada `use-medical-service-payable-list.jsx`). **BE: build NOT RUN, tes NOT RUN.**
- MANUAL TEST: NOT RUN.
- VISUAL CHECK: NOT RUN — status maksimal 🟡.
- Catatan: beberapa tes Billing lama di proyek tes yang sama memakai `BilInvoice.PatientId` dan `BilInvoiceItem.Amount` yang tidak ada pada model saat ini; bila proyek tes gagal dikompilasi, periksa itu lebih dulu (bukan berkas Fase 9).

## 8. Matriks status

| Task | Status |
|---|---|
| F02-BE-01..04, 06, 08 | 🟡 di source; tes ditulis, belum dijalankan |
| F02-BE-05 | 🟡 (nilai jasa dibaca dari rincian/hasil jasa/jejak; tanpa hitung ulang) |
| F02-BE-07 | 🟡 paginasi, izin, masking, jejak akses ada; indeks = usulan; ekspor tidak dikerjakan |
| F02-FE-01..09 | 🟡 di source; belum dilihat di browser |
| API-15 / ekspor | belum dikerjakan (di luar cakupan keputusan) |

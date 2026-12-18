# Fase 5 — Medical Fee: rekonsiliasi dan handoff (MDF-BE-01..12, MDF-FE-01..07)

Tanggal: 18 Des 2026. Permintaan pemilik: "Lanjutkan ke Fase 5". Semua perubahan **di source saja**: BE **NOT BUILT**, tes BE (SQLite dan PostgreSQL) **NOT RUN**, tanpa migration, tanpa eksekusi SQL oleh saya. Layar **belum dilihat di peramban**.

Keputusan yang sudah ada dipakai tanpa ditanyakan ulang: DEC-07 (basis = bruto baris tagihan × persentase aturan), DEC-09 (fee berbasis tagihan final), DEC-10 (periode = hari WIB), DEC-13 (carry-forward), DEC-14/15 (koreksi pasca-handoff = penyesuaian hilir), DEC-16 (Radiologi tidak dihitung).

## 1. Status per task

| Task | Status | Isi |
|---|---|---|
| MDF-BE-01 basis bagi hasil eksplisit | 🟡 source | `MdfSharingBaseTypes` (BILLING_GROSS / COMPONENT_VALUE / CONTRACT_BASIS). Kolom `SharingBaseType` di `MdfSharingRule` (aturan) dan `MdfServiceFeeDetail` (salinan saat dihitung). Hanya BILLING_GROSS yang dihitung mesin; aturan berbasis lain **tertahan** sebagai "belum terhitung" (RULE_MISSING, pesan `SHARING_BASE_UNSUPPORTED`), tidak dihitung diam-diam dengan bruto. API master aturan **tidak** mengekspos kolom ini: nilai selain bawaan hanya bisa lewat SQL. |
| MDF-BE-02 sumber Billing valid, versi aturan, tanggal layanan | 🟡 source | Rincian sudah menyimpan `SharingRuleId`, persentase, `ServiceDate`, `InvoiceItemId`. Ditambah: rincian membaca **versi aturan** (masa berlaku aturan) dan dasar harga dari baris tagihan saat ditampilkan. Pelaksana dan peran tetap berdasar ID (tidak berubah). |
| MDF-BE-03 audit InvoiceDate / WIB | ✅ audit, kode tidak diubah | Lihat §3.1. |
| MDF-BE-04 sharing per penjamin | ✅ audit + tes | Sudah ada sejak sebelum Fase 5 (matcher). Penjamin tak diketahui hanya cocok dengan aturan "Semua Penjamin", tidak jatuh ke Tunai — dikunci 2 tes baru. |
| MDF-BE-05 audit domain sumber | ✅ audit | Lihat §3.2. |
| MDF-BE-06 rincian diperkaya | 🟡 source | `GET service-fees/{id}/details` kini memuat `sharingBaseType`, `ruleEffectiveStart/End`, dan `basis` (nomor invoice, tanggal bisnis invoice WIB, dasar harga Fase 4, mode, kode tarif, versi snapshot). Jejak penjamin, diskon, bruto Billing sudah ada sebelumnya (`insurance`). Tanpa nominal Unit Cost/komponen. Tagihan sebelum Fase 4 ditandai `hasPricingSnapshot=false`, **bukan** dianggap Harga Normal tarif. |
| MDF-BE-07 belum ditagih/tertahan, tutup periode | ✅ audit | `MedicalFeeUnbilledServiceReader` dan penolakan tutup periode bila ada unresolved Open (`MDF_PERIOD_HAS_UNRESOLVED`) sudah ada; tidak diubah. |
| MDF-BE-08 maker-checker & review dokter | ✅ audit | Sudah ada; tidak ada persetujuan baru di Finance. |
| MDF-BE-09 koreksi pasca-approval/handoff | ✅ sudah ada (P0/H1–H3) | Gerbang 409, `FinPayableAdjustment` (AP), delta Payroll per koreksi (`PayrollMedicalFeeCorrectionService`), `OVERPAYMENT_REVIEW`. Bukan pekerjaan baru Fase 5; lihat laporan H1/H2/H3. |
| MDF-BE-10 idempotency persisten | ✅ sudah ada (Fase 1) | `ConcurrentDictionary` sudah tidak ada di `Areas/HealthServices/MedicalFeeManagement` (dicari). Penyimpanan: kolom `IdempotencyKey`/`IdempotencyRequestHash` di `MdfServiceFeeAdjustment`, unik per pengaju; key sama + muatan beda = 409. **Selisih terhadap rencana:** cakupan = pengaju + key (operasi tunggal "ajukan koreksi"), tanpa tabel store terpisah, tanpa TTL/respons tersimpan; hasil diambil dari baris koreksi itu sendiri. Memperluas ke operasi lain (verifikasi, setujui) belum dikerjakan: operasi itu sudah dijaga status + RowVersion. |
| MDF-BE-11 duplikat sumber | 🟡 source | Guard di kalkulasi: kunci `InvoiceItemId + penerima + peran` yang sama tidak dihitung dua kali dalam satu kalkulasi (Kamar Operasi dikecualikan: satu baris dibagi banyak anggota tim). Dilewati dicatat WARNING + jumlahnya di log akhir. Lintas periode sudah ditangani `RemoveServicesCountedElsewhereAsync`. Audit data: §4 (SQL baca-saja). Indeks unik DB **tidak** dipasang (lihat §3.3). |
| MDF-BE-12 jejak baca-saja | 🟡 source | Per `ServiceFeeId` sudah ada (`payment-trace`, Fase 1/P0). Baru: **`GET service-fees/source-trace?invoiceId=&invoiceItemId=`** — dari baris/invoice Billing ke hak jasa (satu baris per `MdfServiceFeeDetail.Id`) + layanan tertahan. Izin `MedicalFeeServiceFees:View`; penerima jasa yang dibatasi hanya melihat haknya (tanpa nama, tanpa daftar tertahan). Membuka BIL-FE-03. |
| MDF-FE-01 workspace | ✅ dipakai ulang | Rute `/health-services/medical-fee/periods/[id]` tidak diganti; tidak ada daftar fee paralel. |
| MDF-FE-02 review dokter | 🟡 | Kolom Dasar Harga & Aturan di breakdown dokter (My Fees). Halaman review dokter tidak diubah. |
| MDF-FE-03 rincian | 🟡 source | Kolom "Dasar Harga & Aturan" (workspace) dan "Dasar Perhitungan" (My Fees). |
| MDF-FE-04 unresolved | ✅ dipakai ulang | Pesan basis tak didukung tampil lewat alasan RULE_MISSING yang sudah ada. |
| MDF-FE-05 dampak koreksi | 🟡 source | Modal "Jejak Pembayaran" dari baris hasil jasa: nilai awal/koreksi/akhir, posisi Finance/Payroll, hitungan koreksi AP/Payroll, catatan "koreksi tidak mengubah nilai asal" bila hilir terkunci. **Form pengajuan koreksi sendiri tidak diubah** (file milik pekerjaan pemilik di working tree). |
| MDF-FE-06 HELD & pengecualian | 🟡 source | Pengecualian rekonsiliasi per kode dengan pemilik tindakan + petunjuk; HELD menampilkan pemilik (HR/Payroll) + langkah perbaikan. |
| MDF-FE-07 rute | ✅ tidak ada rute baru | |
| BIL-FE-03 (dibawa dari Fase 4) | 🟡 source | Bagian "Jasa Medis Terkait" di tab Dasar Harga detail invoice Billing (butuh izin `MedicalFeeServiceFees:View`). |

## 2. Perubahan source

BE (`NewQuilvianSystemBackend`): `MdfSharingRule.cs`, `MdfServiceFeeDetail.cs`, kedua `*Configuration.cs`, `MedicalFeeSharingRuleMatcher.cs`, `MedicalFeeCalculationService.cs`, `MedicalFeePeriodService.cs`, `MedicalFeeServiceFeeDtos.cs`, baru `MedicalFeeDetailBasisReader.cs`, `MedicalFeeSourceTraceReader.cs`, `MedicalFeeSourceTraceDtos.cs`, endpoint di `MedicalFeeServiceFeesController.cs`, DI di `Program.cs`. Tes: `Tests/QuilvianSystemBackend.PharmacyTests/MedicalFeePhase5Tests.cs` (14 tes), `MedicalFeePermissionMatrixTests` (84 → 85 endpoint).

FE (`QuilvianSystemFrontendDev`, cabang `yasmina`): baru `medical-fee-trace-constants.js`, `medical-fee-trace-utils.js`, `medical-fee-trace-service.js`, `use-medical-fee-trace.js`, `medical-fee-basis-cell.jsx`, `medical-fee-payment-trace-modal.jsx`, `billing-medical-fee-section.jsx`, `medical-fee-trace.module.css`, `tests/unit/medical-fee-trace.test.mjs`. Diubah (hanya penambahan): `fee-period-constants.jsx` (1 kolom), `medical-fee-period-service-fee-columns.jsx`, `medical-fee-period-workspace-view.jsx` (aksi baris + modal), `medical-fee-my-fees-constants.js`, `use-medical-fee-my-fees.jsx`, `billing-price-basis-panel.jsx`. **Tidak menyentuh** `use-medical-fee-period-workspace.jsx` dan `fee-period-utils.jsx` (ada perubahan pemilik yang belum dikomit).

## 3. Audit

### 3.1 MDF-BE-03 — tanggal invoice
- Filter periode: `InvoiceDate` (instan UTC finalisasi **pertama**, `??=`) pada rentang hari WIB eksklusif (`MedicalFeePeriodWindow`, P0). `BilInvoice.InvoiceBusinessDate` (Fase 4) = hari WIB dari instan yang sama, jadi **hasilnya identik**; adapter tidak dialihkan karena invoice lama bernilai null (tanpa backfill) dan tidak ada manfaat hasil.
- Status yang dihitung: invoice `Final`/`Closed`, baris `Active`.
- **Risiko terbuka (bukan perubahan Fase 5):** invoice dibuka lagi lalu difinalkan ulang tetap berada di periode finalisasi pertamanya, dan baris yang sudah dihitung di periode lama tidak dihitung ulang di periode baru. Perubahan nilai tagihan sesudah jasa dihitung hanya terlihat sebagai tanda "Periksa koreksi" (jejak penjamin), tidak mengubah jasa otomatis. Ini BIL-BE-04 (kait koreksi per-baris), masih audit.

### 3.2 MDF-BE-05 — domain sumber
OPERATING_ROOM (per anggota tim `case/member`), PROCEDURE (tindakan non-bedah), LABORATORY, OPTICAL, ADHOC/ADHOC_CATALOG, CONSULTATION, PHYSICIAN_VISIT. Radiologi tidak ditarik (DEC-16). Temuan: untuk satu kasus operasi dengan beberapa prosedur tertagih, adapter memakai **baris tagihan prosedur pertama yang ditemukan** sebagai nilai dasar; prosedur lain pada kasus yang sama tidak menambah dasar. Belum diputuskan/diperbaiki — perlu keputusan pemilik bila kasus seperti itu ada.

### 3.3 MDF-BE-11 — indeks unik tidak dipasang
Indeks unik `(SourceDomain, SourceDetailId, RoleId)` aktif **tidak** ditambahkan: kalkulasi ulang menandai rincian lama `IsDelete` dan menyisipkan baru dalam satu `SaveChanges`; urutan perintah EF tidak dijamin menjalankan pembaruan sebelum sisip, sehingga indeks dapat menolak kalkulasi ulang yang sah. Keunikan dijaga di kode (guard + `RemoveServicesCountedElsewhere`) dan diaudit lewat SQL §4. Bila pemilik ingin indeks, perlu uji PostgreSQL kalkulasi ulang lebih dulu.

## 4. DDL (pemilik menerapkan SEBELUM BE jalan; aman diulang)

```sql
ALTER TABLE public."MdfSharingRule"
  ADD COLUMN IF NOT EXISTS "SharingBaseType" varchar(30) NOT NULL DEFAULT 'BILLING_GROSS';
ALTER TABLE public."MdfServiceFeeDetail"
  ADD COLUMN IF NOT EXISTS "SharingBaseType" varchar(30) NOT NULL DEFAULT 'BILLING_GROSS';

ALTER TABLE public."MdfSharingRule" DROP CONSTRAINT IF EXISTS "CK_MdfSharingRule_SharingBase";
ALTER TABLE public."MdfSharingRule" ADD CONSTRAINT "CK_MdfSharingRule_SharingBase"
  CHECK ("SharingBaseType" IN ('BILLING_GROSS','COMPONENT_VALUE','CONTRACT_BASIS'));
ALTER TABLE public."MdfServiceFeeDetail" DROP CONSTRAINT IF EXISTS "CK_MdfServiceFeeDetail_SharingBase";
ALTER TABLE public."MdfServiceFeeDetail" ADD CONSTRAINT "CK_MdfServiceFeeDetail_SharingBase"
  CHECK ("SharingBaseType" IN ('BILLING_GROSS','COMPONENT_VALUE','CONTRACT_BASIS'));
```
Alternatif lewat migration: EF akan menghasilkan kolom yang sama; migration dibuat pemilik (aturan repo: saya tidak membuat/menjalankan migration).

### Audit data baca-saja (SELECT saja)

```sql
-- A. Hak ganda dalam satu baris tagihan: penerima + peran sama (selain Kamar Operasi)
SELECT d."InvoiceItemId", f."PayeeType", f."PayeeReferenceId", d."RoleId",
       count(*) AS jumlah, array_agg(d."Id") AS detail_ids
FROM public."MdfServiceFeeDetail" d
JOIN public."MdfServiceFee" f ON f."Id" = d."ServiceFeeId" AND NOT f."IsDelete"
WHERE NOT d."IsDelete" AND d."InvoiceItemId" IS NOT NULL AND d."SourceDomain" <> 'OPERATING_ROOM'
GROUP BY 1,2,3,4 HAVING count(*) > 1;

-- B. Sumber yang sama terhitung pada lebih dari satu periode untuk peran yang sama
SELECT d."SourceDomain", d."SourceDetailId", d."RoleId",
       count(DISTINCT f."PeriodId") AS periode, array_agg(DISTINCT f."PeriodId") AS period_ids
FROM public."MdfServiceFeeDetail" d
JOIN public."MdfServiceFee" f ON f."Id" = d."ServiceFeeId" AND NOT f."IsDelete"
WHERE NOT d."IsDelete" AND (d."InvoiceItemId" IS NOT NULL OR d."CalculatedAmount" > 0)
GROUP BY 1,2,3 HAVING count(DISTINCT f."PeriodId") > 1;

-- C. Total hasil jasa vs jumlah rincian (grain: satu baris per MdfServiceFee.Id; jangan menjumlahkan FinalAmount setelah join)
SELECT f."Id", f."FeeNumber", f."GrossAmount", s.total_rincian, f."GrossAmount" - s.total_rincian AS selisih
FROM public."MdfServiceFee" f
JOIN (SELECT "ServiceFeeId", sum("CalculatedAmount") AS total_rincian
      FROM public."MdfServiceFeeDetail" WHERE NOT "IsDelete" GROUP BY 1) s ON s."ServiceFeeId" = f."Id"
WHERE NOT f."IsDelete" AND f."GrossAmount" <> s.total_rincian;

-- D. Rincian tanpa baris tagihan bernilai > 0 (basis tidak dapat ditelusuri)
SELECT d."Id", d."SourceDomain", d."SourceDetailId", d."CalculatedAmount"
FROM public."MdfServiceFeeDetail" d
WHERE NOT d."IsDelete" AND d."InvoiceItemId" IS NULL AND d."CalculatedAmount" > 0;
```
Catatan: per hasil SQL 18 Des, tidak ada `MdfServiceFee` aktif sama sekali, jadi "0 baris" bukan bukti benar sampai ada data.

## 5. Pemeriksaan

| | Hasil |
|---|---|
| BE build | **NOT BUILT** |
| BE tes (`MedicalFeePhase5Tests`, `MedicalFeePermissionMatrixTests`) | **NOT RUN** |
| Tes PostgreSQL | **NOT RUN** (tidak ada tes khusus Fase 5) |
| FE `medical-fee-trace.test.mjs` | 15 lulus / 0 gagal |
| FE tes Medical Fee lain (10 berkas), `billing-price-basis`, `billing-detail-invoice-tabs` | seluruhnya lulus (0 gagal) |
| ESLint 11 berkas FE yang disentuh | 0 temuan |
| css-check 3 komponen baru | 0 temuan |
| Peramban / visual | **belum dilihat** |

UI GATE: REUSE `DataTable`, `StatusBadge`, `InformationAlert`, `BaseButton`, `Modal` (pola workspace), `usePermission`; EXTEND kolom/aksi yang ada; NEW hanya `MedicalFeeBasisCell`, `MedicalFeePaymentTraceModal`, `BillingMedicalFeeSection` (tidak ada padanan; keputusan NEW tetap menunggu persetujuan pemilik karena visual belum dilihat).

## 6. Terbuka / bukan bagian Fase 5
- Terapkan DDL §4 sebelum BE jalan; build; tes.
- Form pengajuan koreksi (FE-05 bagian form) belum diubah; modal jejak berdiri sendiri.
- `Overlap` aturan sharing masih melempar `InvalidOperationException` yang menggagalkan seluruh kalkulasi periode (perilaku lama), bukan menahan satu layanan. Perlu keputusan bila ingin menahan per layanan.
- Aturan berbasis komponen/kontrak belum punya jalur UI di master aturan.
- Temuan §3.2 (beberapa prosedur per kasus operasi) dan risiko §3.1 menunggu keputusan pemilik.
- Fase 6+ (HR, Payroll, AP, FIN-02, akuntansi, rilis) belum dimulai.

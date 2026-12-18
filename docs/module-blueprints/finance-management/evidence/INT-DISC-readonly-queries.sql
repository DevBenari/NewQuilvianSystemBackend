-- INT-DISC-001/002 — kueri BACA-SAJA (PostgreSQL). Dijalankan oleh pemilik; saya tidak menjalankan apa pun di database.
-- Seluruhnya dibungkus transaksi READ ONLY: INSERT/UPDATE/DELETE/DDL akan ditolak server. Hasilnya cukup ditempel kembali ke percakapan
-- (tanpa nama pasien/dokter; ID dan angka saja). Jalankan blok satu per satu; tiap blok berdiri sendiri.
-- Nama tabel/kolom diambil dari source Yasmina @ 7e80b527 (+ perubahan IdempotencyKey yang BELUM dimigrasi).

-- =====================================================================================================
-- A. MIGRATION YANG SUDAH TERAPAN (INT-DISC-001)
-- =====================================================================================================
BEGIN READ ONLY;
-- A1. 12 migration terakhir yang tercatat di database.
SELECT "MigrationId" FROM public."__EFMigrationsHistory" ORDER BY "MigrationId" DESC LIMIT 12;

-- A2. Migration yang saya butuhkan ada atau tidak (kolom Applied: true/false).
SELECT m.id AS "MigrationId", EXISTS (SELECT 1 FROM public."__EFMigrationsHistory" h WHERE h."MigrationId" = m.id) AS "Applied"
FROM (VALUES
  ('20261211070417_AddPayrollBpjsAndDoctorServiceTaxGross'),
  ('20261214072350_AddMdfDoctorReviewAndDispute'),
  ('20261216031855_AddCrmFoundationComplaintSurvey'),
  ('20261216040727_AddPayrollFundingAllowanceRateAndMdfSharingPayer')
) AS m(id) ORDER BY m.id;
ROLLBACK;

-- =====================================================================================================
-- B. INDEKS & KOLOM AKTUAL (INT-DISC-001)
-- =====================================================================================================
BEGIN READ ONLY;
-- B1. Indeks unik yang diasumsikan rencana. Harapan: 1 baris tiap nama; periksa kolom indexdef memuat filter parsial.
SELECT tablename, indexname, indexdef
FROM pg_indexes
WHERE schemaname = 'public'
  AND (indexname IN ('UX_PrlPayrollVariableInput_MedicalFeeClaim')
       OR (tablename = 'MdfFinanceHandoff')
       OR (tablename = 'FinMedicalServicePayable')
       OR (tablename = 'MdfServiceFeeAdjustment')
       OR (tablename = 'MdfServiceFee'))
ORDER BY tablename, indexname;

-- B2. Kolom IdempotencyKey/IdempotencyRequestHash. Harapan SEKARANG: 0 baris (migration belum diterapkan).
SELECT column_name, data_type, character_maximum_length
FROM information_schema.columns
WHERE table_schema = 'public' AND table_name = 'MdfServiceFeeAdjustment'
  AND column_name IN ('IdempotencyKey', 'IdempotencyRequestHash');
ROLLBACK;

-- =====================================================================================================
-- C. PROFIL DATA & KONFLIK JALUR (INT-DISC-001) — semua harapannya 0 baris pada B/C2..C5
-- =====================================================================================================
BEGIN READ ONLY;
-- C1. Sebaran hasil jasa: status x jalur bayar.
SELECT "Status", "PaymentRoute", COUNT(*) AS jumlah, SUM("FinalAmount") AS total_final
FROM public."MdfServiceFee" WHERE NOT "IsDelete" GROUP BY 1, 2 ORDER BY 1, 2;

-- C2. Klaim Payroll ganda untuk satu fee (harapan 0 baris).
SELECT "SourceId", COUNT(*) AS klaim_aktif
FROM public."PrlPayrollVariableInput"
WHERE NOT "IsDelete" AND "SourceType" = 'MdfServiceFee' AND "InputStatus" NOT IN ('Cancelled', 'Rejected')
GROUP BY "SourceId" HAVING COUNT(*) > 1;

-- C3. Satu fee berada di dua jalur sekaligus: klaim Payroll aktif DAN utang AP aktif (harapan 0 baris).
SELECT f."Id" AS "ServiceFeeId", f."FeeNumber", f."PaymentRoute", f."Status"
FROM public."MdfServiceFee" f
WHERE NOT f."IsDelete"
  AND EXISTS (SELECT 1 FROM public."PrlPayrollVariableInput" i
              WHERE i."SourceId" = f."Id" AND i."SourceType" = 'MdfServiceFee' AND NOT i."IsDelete"
                AND i."InputStatus" NOT IN ('Cancelled', 'Rejected'))
  AND EXISTS (SELECT 1 FROM public."FinMedicalServicePayable" p
              WHERE p."SourceMedicalServiceFeeId" = f."Id" AND NOT p."IsDelete" AND p."Status" <> 'CANCELLED');

-- C4. Rute tidak konsisten: klaim Payroll pada fee berjalur FINANCE_AP, atau utang AP pada fee berjalur PAYROLL (harapan 0 baris).
SELECT f."Id" AS "ServiceFeeId", f."FeeNumber", f."PaymentRoute",
       (SELECT COUNT(*) FROM public."PrlPayrollVariableInput" i WHERE i."SourceId" = f."Id" AND i."SourceType" = 'MdfServiceFee'
          AND NOT i."IsDelete" AND i."InputStatus" NOT IN ('Cancelled','Rejected')) AS klaim_payroll,
       (SELECT COUNT(*) FROM public."FinMedicalServicePayable" p WHERE p."SourceMedicalServiceFeeId" = f."Id"
          AND NOT p."IsDelete" AND p."Status" <> 'CANCELLED') AS utang_ap
FROM public."MdfServiceFee" f
WHERE NOT f."IsDelete"
  AND ((f."PaymentRoute" = 'FINANCE_AP' AND EXISTS (SELECT 1 FROM public."PrlPayrollVariableInput" i WHERE i."SourceId" = f."Id"
          AND i."SourceType" = 'MdfServiceFee' AND NOT i."IsDelete" AND i."InputStatus" NOT IN ('Cancelled','Rejected')))
    OR (f."PaymentRoute" = 'PAYROLL' AND EXISTS (SELECT 1 FROM public."FinMedicalServicePayable" p
          WHERE p."SourceMedicalServiceFeeId" = f."Id" AND NOT p."IsDelete" AND p."Status" <> 'CANCELLED')));

-- C5. Total fee tidak sama dengan rincian + koreksi disetujui (REC-05; harapan 0 baris).
SELECT f."Id" AS "ServiceFeeId", f."FeeNumber", f."GrossAmount", f."AdjustmentAmount", f."FinalAmount",
       COALESCE(d.sum_detail, 0) AS jumlah_rincian,
       COALESCE(a.sum_adj, 0)    AS jumlah_koreksi_disetujui
FROM public."MdfServiceFee" f
LEFT JOIN (SELECT "ServiceFeeId", SUM("CalculatedAmount") AS sum_detail FROM public."MdfServiceFeeDetail" WHERE NOT "IsDelete" GROUP BY 1) d ON d."ServiceFeeId" = f."Id"
LEFT JOIN (SELECT "ServiceFeeId", SUM(CASE WHEN "Direction" = 'Addition' THEN "Amount" ELSE -"Amount" END) AS sum_adj
           FROM public."MdfServiceFeeAdjustment" WHERE NOT "IsDelete" AND "Status" = 'Approved' GROUP BY 1) a ON a."ServiceFeeId" = f."Id"
WHERE NOT f."IsDelete"
  AND (f."GrossAmount" <> COALESCE(d.sum_detail, 0)
    OR f."AdjustmentAmount" <> COALESCE(a.sum_adj, 0)
    OR f."FinalAmount" <> f."GrossAmount" + f."AdjustmentAmount");

-- C6. Utang AP vs nilai fee (REC-09/REC-10; harapan 0 baris).
SELECT p."PayableNumber", f."FeeNumber", f."FinalAmount" AS fee_final, p."OriginalAmount", p."AdjustedAmount",
       p."PaidAmount", p."OutstandingAmount"
FROM public."FinMedicalServicePayable" p
JOIN public."MdfServiceFee" f ON f."Id" = p."SourceMedicalServiceFeeId"
WHERE NOT p."IsDelete"
  AND (p."OriginalAmount" <> f."FinalAmount"
       OR p."OriginalAmount" <> p."OutstandingAmount" + p."PaidAmount" + p."AdjustedAmount");
-- CATATAN KOREKSI 18 Des: versi pertama blok C6 memakai Original + Adjusted = Outstanding + Paid (salah). Rumus yang benar sesuai
-- CK_FinMedicalServicePayable_Balance adalah Original = Outstanding + Paid + Adjusted. Bila C6 sudah dijalankan dengan versi lama,
-- jalankan ulang; baris yang muncul hanya karena AdjustedAmount <> 0 adalah positif palsu.

-- C7. Koreksi disetujui SETELAH fee diserahkan/diklaim (dampak E-14 yang sudah terjadi; informasi, bukan harapan 0).
SELECT a."AdjustmentNumber", a."Direction", a."Amount", a."ApprovedAt", f."FeeNumber", f."Status", f."PaymentRoute"
FROM public."MdfServiceFeeAdjustment" a
JOIN public."MdfServiceFee" f ON f."Id" = a."ServiceFeeId"
WHERE NOT a."IsDelete" AND a."Status" = 'Approved'
  AND (f."Status" = 'HandedOff'
       OR EXISTS (SELECT 1 FROM public."FinMedicalServicePayable" p WHERE p."SourceMedicalServiceFeeId" = f."Id" AND NOT p."IsDelete")
       OR EXISTS (SELECT 1 FROM public."PrlPayrollVariableInput" i WHERE i."SourceId" = f."Id" AND i."SourceType" = 'MdfServiceFee' AND NOT i."IsDelete"))
ORDER BY a."ApprovedAt" DESC LIMIT 50;
ROLLBACK;

-- =====================================================================================================
-- D. TRACE INVOICE (INT-DISC-002) — pilih sampel dulu (D1..D4), lalu telusuri satu per satu (D5).
-- =====================================================================================================
BEGIN READ ONLY;
-- D1. Invoice FINAL/CLOSED yang batas bulannya BERBEDA antara UTC (dipakai adapter sekarang) dan WIB (usulan DEC-10).
--     Ini sampel untuk uji tanggal 31 Jan / 1 Feb. Ambil sampai 3.
SELECT i."Id" AS "InvoiceId", i."InvoiceNumber", i."Status", i."InvoiceDate",
       to_char(i."InvoiceDate" AT TIME ZONE 'UTC', 'YYYY-MM-DD HH24:MI')           AS tanggal_utc,
       to_char(i."InvoiceDate" AT TIME ZONE 'Asia/Jakarta', 'YYYY-MM-DD HH24:MI')  AS tanggal_wib
FROM public."BilInvoice" i
WHERE NOT i."IsDelete" AND i."Status" IN ('FINAL', 'CLOSED') AND i."InvoiceDate" IS NOT NULL
  AND to_char(i."InvoiceDate" AT TIME ZONE 'UTC', 'YYYY-MM') <> to_char(i."InvoiceDate" AT TIME ZONE 'Asia/Jakarta', 'YYYY-MM')
ORDER BY i."InvoiceDate" DESC LIMIT 10;

-- D2. Invoice dengan lebih dari satu penerima jasa pada satu baris tagihan (multi-performer). Ambil sampai 3.
SELECT d."InvoiceItemId", ii."InvoiceId", COUNT(*) AS jumlah_penerima, SUM(d."CalculatedAmount") AS total_jasa, ii."UnitPrice" * ii."Quantity" AS nilai_baris
FROM public."MdfServiceFeeDetail" d
JOIN public."BilInvoiceItem" ii ON ii."Id" = d."InvoiceItemId"
WHERE NOT d."IsDelete" AND d."InvoiceItemId" IS NOT NULL
GROUP BY d."InvoiceItemId", ii."InvoiceId", ii."UnitPrice", ii."Quantity"
HAVING COUNT(*) > 1 ORDER BY jumlah_penerima DESC LIMIT 10;

-- D3. Invoice multi-unit/kategori (lebih dari satu CategoryId pada satu invoice). Ambil sampai 3.
SELECT ii."InvoiceId", COUNT(DISTINCT ii."CategoryId") AS jumlah_kategori, COUNT(*) AS jumlah_baris
FROM public."BilInvoiceItem" ii
JOIN public."BilInvoice" i ON i."Id" = ii."InvoiceId"
WHERE NOT ii."IsDelete" AND ii."Status" = 'ACTIVE' AND i."Status" IN ('FINAL', 'CLOSED')
GROUP BY ii."InvoiceId" HAVING COUNT(DISTINCT ii."CategoryId") > 1
ORDER BY jumlah_kategori DESC LIMIT 10;

-- D4. Invoice yang jasanya sudah di tiap jalur: PAYROLL berklaim, FINANCE_AP berutang, HELD. Ambil 1-2 per jalur.
SELECT f."PaymentRoute", f."Status", f."Id" AS "ServiceFeeId", f."FeeNumber", d."InvoiceItemId", ii."InvoiceId"
FROM public."MdfServiceFee" f
JOIN public."MdfServiceFeeDetail" d ON d."ServiceFeeId" = f."Id" AND NOT d."IsDelete"
LEFT JOIN public."BilInvoiceItem" ii ON ii."Id" = d."InvoiceItemId"
WHERE NOT f."IsDelete" AND f."Status" IN ('Approved', 'HandedOff')
ORDER BY f."PaymentRoute", f."CalculatedAt" DESC LIMIT 20;

-- D5. TRACE satu invoice: ganti nilai pada baris 'SET' lalu jalankan. Satu baris per rincian jasa.
--     Grain: rincian jasa (MdfServiceFeeDetail) — jangan menjumlahkan nilai_baris lintas baris hasil ini.
-- \set inv 'GANTI-DENGAN-UUID-INVOICE'   -- psql; di klien lain ganti literal pada kondisi WHERE di bawah.
SELECT i."InvoiceNumber", i."Status" AS status_invoice,
       to_char(i."InvoiceDate" AT TIME ZONE 'Asia/Jakarta', 'YYYY-MM-DD HH24:MI') AS final_wib,
       ii."Id" AS "InvoiceItemId", ii."SourceDomain", ii."Quantity", ii."UnitPrice", ii."Quantity" * ii."UnitPrice" AS nilai_baris,
       ii."DoctorShare", ii."DoctorServiceAmount", ii."IsFeeBearing", ii."PerformerType", ii."PerformerRoleCode", ii."DoctorShareResolution",
       d."Id" AS "DetailId", d."BaseAmount", d."SharingPercentage", d."CalculatedAmount", d."DoctorDiscountAmount", d."ServiceDate",
       f."FeeNumber", f."Status" AS status_fee, f."PaymentRoute", f."FinalAmount",
       p."PeriodCode" AS periode_fee, p."Status" AS status_periode,
       (SELECT string_agg(DISTINCT x."InputStatus", ',') FROM public."PrlPayrollVariableInput" x
         WHERE x."SourceId" = f."Id" AND x."SourceType" = 'MdfServiceFee' AND NOT x."IsDelete") AS status_klaim_payroll,
       (SELECT string_agg(y."PayableNumber" || ':' || y."Status" || ':' || y."PaidAmount"::text, ',') FROM public."FinMedicalServicePayable" y
         WHERE y."SourceMedicalServiceFeeId" = f."Id" AND NOT y."IsDelete") AS utang_ap
FROM public."BilInvoice" i
JOIN public."BilInvoiceItem" ii ON ii."InvoiceId" = i."Id" AND NOT ii."IsDelete"
LEFT JOIN public."MdfServiceFeeDetail" d ON d."InvoiceItemId" = ii."Id" AND NOT d."IsDelete"
LEFT JOIN public."MdfServiceFee" f ON f."Id" = d."ServiceFeeId"
LEFT JOIN public."MdfFeePeriod" p ON p."Id" = f."PeriodId"
WHERE i."Id" = '00000000-0000-0000-0000-000000000000'   -- <-- GANTI dengan UUID invoice sampel
ORDER BY ii."SourceDomain", ii."Id", f."FeeNumber";
ROLLBACK;

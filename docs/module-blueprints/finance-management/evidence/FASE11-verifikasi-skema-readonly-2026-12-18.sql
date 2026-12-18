-- Fase 11 (INT-DOC) — verifikasi skema BACA-SAJA untuk master plan Finance / Unit Cost / Medical Fee / Payroll.
-- 18 Des 2026. Hanya SELECT; aman diulang; tidak mengubah data atau skema. Saya TIDAK menjalankan skrip ini.
-- Cara pakai: jalankan SEBELUM menjalankan BE hasil build baru dan SESUDAH menerapkan DDL. Semua baris harus status = 'OK'.
-- Baris 'MISSING' = DDL belum diterapkan: BE akan gagal pada kueri tabel terkait. Rujukan DDL ada di kolom `sumber_ddl`.
-- Nama objek diambil dari model C# dan dokumen fase; bila migration EF Anda menamai berbeda, sesuaikan nama (bukan hasilnya).

-- 1) Kolom wajib ------------------------------------------------------------------------------------------------
WITH expected(tbl, col, sumber_ddl) AS (VALUES
  ('MdfServiceFeeAdjustment', 'IdempotencyKey',               'INT-DISC-001-baseline (P0)'),
  ('MdfServiceFeeAdjustment', 'IdempotencyRequestHash',       'INT-DISC-001-baseline (P0)'),
  ('FinPayableAdjustment',    'MdfServiceFeeAdjustmentId',    'koreksi-hilir H1/H2 §3'),
  ('MstTariff',               'PricingMode',                  'fase2-TAR-BE §5'),
  ('MstTariff',               'UnitCostSnapshotAmount',       'fase2-TAR-BE §5'),
  ('MstTariff',               'PricingCalculatedAt',          'fase2-TAR-BE §5'),
  ('BilInvoice',              'InvoiceBusinessDate',          'fase4-BIL §4'),
  ('BilInvoiceItem',          'PricingBasis',                 'fase4-BIL §4'),
  ('BilInvoiceItem',          'PricingMode',                  'fase4-BIL §4'),
  ('BilInvoiceItem',          'PricingTariffCode',            'fase4-BIL §4'),
  ('BilInvoiceItem',          'PricingTariffEffectiveStart',  'fase4-BIL §4'),
  ('BilInvoiceItem',          'PricingTariffEffectiveEnd',    'fase4-BIL §4'),
  ('BilInvoiceItem',          'PricingUnitCostAmount',        'fase4-BIL §4'),
  ('BilInvoiceItem',          'PricingSnapshotVersion',       'fase4-BIL §4'),
  ('BilInvoiceItem',          'PricingSnapshot',              'fase4-BIL §4'),
  ('BilInvoiceItem',          'PricingSnapshotAt',            'fase4-BIL §4'),
  ('MdfSharingRule',          'SharingBaseType',              'fase5-MDF §4'),
  ('MdfServiceFeeDetail',     'SharingBaseType',              'fase5-MDF §4'),
  ('MdfServiceFee',           'PaymentRouteCause',            'fase6-HR §3'),
  ('MdfServiceFee',           'AdministrativeDoctorCategory', 'fase6-HR §3'),
  ('MdfServiceFee',           'PaymentRouteDecidedBy',        'fase6-HR §3')
)
SELECT 'KOLOM' AS jenis, e.tbl || '.' || e.col AS objek,
       CASE WHEN c.column_name IS NULL THEN 'MISSING' ELSE 'OK' END AS status, e.sumber_ddl
  FROM expected e
  LEFT JOIN information_schema.columns c
    ON c.table_schema = 'public' AND c.table_name = e.tbl AND c.column_name = e.col
 ORDER BY 3 DESC, 2;

-- 2) Tabel wajib ------------------------------------------------------------------------------------------------
SELECT 'TABEL' AS jenis, 'MstTariffComponent' AS objek,
       CASE WHEN to_regclass('public."MstTariffComponent"') IS NULL THEN 'MISSING' ELSE 'OK' END AS status,
       'fase2-TAR-BE §5' AS sumber_ddl;

-- 3) Indeks unik / pendukung ---------------------------------------------------------------------------------------
WITH expected(idx, sumber_ddl) AS (VALUES
  ('UX_MdfServiceFeeAdjustment_RequestedBy_IdempotencyKey', 'INT-DISC-001-baseline (P0)'),
  ('UX_FinPayableAdjustment_MdfServiceFeeAdjustmentId',     'koreksi-hilir H1/H2 §3'),
  ('UX_PrlPayrollVariableInput_MedicalFeeCorrection',       'koreksi-hilir H3 §3'),
  ('UX_MstTariffComponent_Tariff_Code',                     'fase2-TAR-BE §5'),
  ('IX_MstTariffComponent_TariffId_SortOrder',              'fase2-TAR-BE §5')
)
SELECT 'INDEKS' AS jenis, e.idx AS objek,
       CASE WHEN i.indexname IS NULL THEN 'MISSING' ELSE 'OK' END AS status, e.sumber_ddl
  FROM expected e
  LEFT JOIN pg_indexes i ON i.schemaname = 'public' AND i.indexname = e.idx
 ORDER BY 3 DESC, 2;

-- 4) CHECK constraint ------------------------------------------------------------------------------------------------
WITH expected(con, sumber_ddl) AS (VALUES
  ('CK_MstTariff_PricingMode',                         'fase2-TAR-BE §5'),
  ('CK_MstTariff_ComponentBased_NoProfitPercentage',   'fase2-TAR-BE §5'),
  ('CK_MstTariffComponent_ValueType',                  'fase2-TAR-BE §5'),
  ('CK_MstTariffComponent_Basis',                      'fase2-TAR-BE §5'),
  ('CK_MstTariffComponent_InputValue',                 'fase2-TAR-BE §5'),
  ('CK_MstTariffComponent_CalculatedAmount',           'fase2-TAR-BE §5'),
  ('CK_BilInvoiceItem_PricingBasis',                   'fase4-BIL §4'),
  ('CK_BilInvoiceItem_PricingMode',                    'fase4-BIL §4'),
  ('CK_MdfSharingRule_SharingBase',                    'fase5-MDF §4'),
  ('CK_MdfServiceFeeDetail_SharingBase',               'fase5-MDF §4'),
  ('CK_MdfServiceFee_DoctorCategory',                  'fase6-HR §3'),
  ('CK_FinPayableAdjustment_MdfAdjustmentOnlyMedical', 'koreksi-hilir H1/H2 §3')
)
SELECT 'CHECK' AS jenis, e.con AS objek,
       CASE WHEN c.conname IS NULL THEN 'MISSING' ELSE 'OK' END AS status, e.sumber_ddl
  FROM expected e
  LEFT JOIN pg_constraint c ON c.conname = e.con
 ORDER BY 3 DESC, 2;

-- 5) Data prasyarat Payroll (harus ada sebelum saklar jalur Payroll dinyalakan) ----------------------------------------
-- Komponen jasa medis: aktif, Earning, kena pajak. Komponen koreksi (pengurang) untuk koreksi pasca-klaim.
-- Kolom komponen dapat berbeda penamaan; bila galat kolom, sesuaikan nama kolom pada SELECT ini (bukan hasilnya).
SELECT 'KOMPONEN' AS jenis, k.kode AS objek,
       CASE WHEN c."Id" IS NULL THEN 'MISSING' ELSE 'ADA (periksa aktif/Earning/IsTaxable di layar Komponen Penggajian)' END AS status
  FROM (VALUES ('MEDICAL_SERVICE_FEE'), ('MEDICAL_SERVICE_FEE_CORRECTION')) AS k(kode)
  LEFT JOIN public."MstPayrollComponent" c ON c."ComponentCode" = k.kode AND c."IsDelete" = false;

-- 6) Migration terapan terakhir (informasi) ------------------------------------------------------------------------------
SELECT "MigrationId" AS migration_terakhir
  FROM public."__EFMigrationsHistory"
 ORDER BY "MigrationId" DESC
 LIMIT 5;

-- 7) Keadaan data historis yang tidak boleh ikut berubah (angka pembanding sebelum/sesudah rilis; catat hasilnya) ---------
SELECT 'HASIL JASA' AS objek, COUNT(*) AS jumlah, COALESCE(SUM("FinalAmount"), 0) AS total_nilai_akhir
  FROM public."MdfServiceFee" WHERE "IsDelete" = false;
SELECT 'INVOICE FINAL' AS objek, COUNT(*) AS jumlah
  FROM public."BilInvoice" WHERE "IsDelete" = false AND "Status" IN ('FINAL', 'CLOSED', 'SETTLED_BY_WRITE_OFF');
SELECT 'TARIF MODE' AS objek, "PricingMode", COUNT(*) AS jumlah
  FROM public."MstTariff" WHERE "IsDelete" = false GROUP BY "PricingMode";

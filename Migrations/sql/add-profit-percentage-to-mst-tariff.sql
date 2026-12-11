-- =====================================================================================================================
-- Master Data Tarif x Master Unit Cost: tarif tindakan mendapat kolom "Persentase Keuntungan".
--   "ProfitPercentage" numeric(7,2) NULL : markup di atas Unit Cost (bukan margin), mis. 25.00 = 25%.
--                                          NULL = tarif lama yang belum pernah diberi persentase (TIDAK diisi otomatis,
--                                          harga lama tidak berubah).
--   CK_MstTariff_ProfitPercentage_NonNegative : persentase tidak boleh negatif.
--
-- STATUS (8 Des 2026): DDL PEMBANDING. Belum dijalankan siapa pun. Migration EF-nya dibuat oleh pemilik:
--   Migrations/20261208082920_AddProfitPercentageToMstTariff.cs (+ .Designer.cs; sebelumnya bernama ProbeCheck2).
--   Berkas ini hanya pembanding / jalur darurat; jalur utamanya adalah migration itu.
--
-- URUTAN DEPLOY (WAJIB): DDL/migration LEBIH DULU, baru backend baru. Model MstTariff kini memiliki properti ProfitPercentage;
-- setiap kueri MstTariff (daftar, detail, options, Billing, Radiologi, Farmasi, dst.) menyebut kolom itu, sehingga backend
-- baru TANPA kolom ini gagal dengan PostgreSQL 42703 (di Master Data tampil sebagai 503 BLOCKED_SCHEMA).
--
-- JALUR YANG DISARANKAN: terapkan migration EF AddProfitPercentageToMstTariff (dotnet ef database update); Up() hanya menambah
-- kolom + CHECK di bawah (sudah diperiksa). Bila berkas ini dijalankan manual lebih dulu, migration EF itu akan bentrok
-- ("already exists") kecuali ID-nya ditandai sudah diterapkan di "__EFMigrationsHistory".
--
-- Kompatibilitas: kolom NULL tanpa nilai bawaan, jadi seluruh baris lama tetap sah; tidak ada UPDATE data; tidak ada tabel lain
-- yang berubah; tidak ada perubahan pada NormalPrice atau transaksi/invoice historis. Tidak ada index baru: pencarian mapping
-- memakai index unik Tarif UC per tindakan yang sudah ada.
--
-- Aman-ulang (idempotent).
-- =====================================================================================================================

BEGIN;

-- 1. Kolom Persentase Keuntungan (opsional).
ALTER TABLE "public"."MstTariff" ADD COLUMN IF NOT EXISTS "ProfitPercentage" numeric(7,2) NULL;

-- 2. Persentase tidak boleh negatif (NULL tetap sah).
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint
        WHERE conname = 'CK_MstTariff_ProfitPercentage_NonNegative'
          AND conrelid = 'public."MstTariff"'::regclass
    ) THEN
        ALTER TABLE "public"."MstTariff"
            ADD CONSTRAINT "CK_MstTariff_ProfitPercentage_NonNegative"
            CHECK ("ProfitPercentage" IS NULL OR "ProfitPercentage" >= 0);
    END IF;
END $$;

COMMIT;

-- ---------------------------------------------------------------------------------------------------------------------
-- Pemeriksaan baca-saja sesudahnya (pilihan):
--
--   -- a) Kolom dan batasan ada:
--   SELECT column_name, data_type, numeric_precision, numeric_scale, is_nullable
--   FROM information_schema.columns
--   WHERE table_schema = 'public' AND table_name = 'MstTariff' AND column_name = 'ProfitPercentage';
--   -- harapan: numeric, 7, 2, YES
--
--   SELECT conname FROM pg_constraint WHERE conrelid = 'public."MstTariff"'::regclass AND conname = 'CK_MstTariff_ProfitPercentage_NonNegative';
--
--   -- b) Semua tarif lama masih tanpa persentase (tidak ada yang diisi otomatis):
--   SELECT COUNT(*) AS total, COUNT("ProfitPercentage") AS berisi_persentase FROM "public"."MstTariff";
--
--   -- c) DAFTAR "PERLU EVALUASI" (baca-saja): tarif tindakan aktif yang tindakannya sudah punya Tarif UC aktif tetapi persentase
--   --    belum diisi, atau harga normalnya di bawah Unit Cost + keuntungan (dibulatkan ke atas ke rupiah penuh).
--   --    Query ini TIDAK mengubah apa pun; keputusan menaikkan harga ada pada pemilik tarif.
--   SELECT t."TariffCode", t."TariffName", p."ProcedureName",
--          uc."UnitCostTariffCode", uc."UnitCostAmount", t."ProfitPercentage", t."NormalPrice",
--          CASE WHEN t."ProfitPercentage" IS NULL THEN NULL
--               ELSE CEILING(uc."UnitCostAmount" + uc."UnitCostAmount" * t."ProfitPercentage" / 100) END AS "MinimumTariff"
--   FROM "public"."MstTariff" t
--   JOIN "public"."MstUnitCostTariff" uc
--        ON uc."ProcedureId" = t."ProcedureId"
--       AND uc."IsDelete" = false AND uc."IsCancel" = false AND uc."IsActive" = true AND uc."UnitCostAmount" > 0
--   LEFT JOIN "public"."MstProcedure" p ON p."Id" = t."ProcedureId"
--   WHERE t."IsDelete" = false AND t."IsActive" = true
--     AND (t."ProfitPercentage" IS NULL
--          OR t."NormalPrice" < CEILING(uc."UnitCostAmount" + uc."UnitCostAmount" * t."ProfitPercentage" / 100))
--   ORDER BY p."ProcedureName", t."TariffCode";
-- ---------------------------------------------------------------------------------------------------------------------

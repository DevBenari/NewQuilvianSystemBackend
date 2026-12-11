-- =====================================================================================================================
-- Master Unit Cost: MstUnitCostComponent menjadi tabel CHILD, MstUnitCostTariff menjadi tabel PARENT (Tarif UC).
--
-- STATUS: DDL PEMBANDING. Belum dijalankan siapa pun dan BELUM ada file migration EF-nya (pembuatan migration butuh
-- izin eksplisit pemilik). Jalur yang disarankan: minta pembuatan migration lewat `dotnet ef migrations add ...`, lalu
-- terapkan dengan `dotnet ef database update`. Skrip ini hanya bahan tinjauan/uji lokal; BILA dijalankan manual, migration
-- EF yang dibuat sesudahnya akan bentrok ("already exists") kecuali ditandai sudah diterapkan.
--
-- Bentuk akhir (sesuai model EF: MstUnitCostTariff, MstUnitCostComponent):
--   Parent MstUnitCostTariff  : Id, UnitCostTariffCode (unik), ProcedureId (FK MstProcedure, unik di baris belum dihapus),
--                               UnitCostAmount (hasil kalkulasi backend), IsActive, kolom audit IdentityModel.
--   Child  MstUnitCostComponent: Id, UnitCostTariffId (FK parent), UnitCostComponentName (unik per Tarif UC),
--                               UnitCostComponentRate, IsActive, kolom audit IdentityModel.
--   Kolom lama child yang dibuang: UnitCostComponentCode, Description.
--
-- Aman-ulang (idempotent). Berhenti dengan galat bila tabel child masih berisi baris dari versi lama, karena baris itu
-- tidak punya Tarif UC dan tidak dapat dipetakan otomatis; kosongkan/pindahkan datanya lebih dulu secara sadar.
-- =====================================================================================================================

BEGIN;

-- 1. Pengaman: baris lama (tanpa Tarif UC) tidak boleh ada saat bentuk lama masih terpasang.
DO $$
BEGIN
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'public' AND table_name = 'MstUnitCostComponent' AND column_name = 'UnitCostComponentCode'
    ) AND EXISTS (SELECT 1 FROM "public"."MstUnitCostComponent") THEN
        RAISE EXCEPTION 'MstUnitCostComponent masih berisi baris versi lama (tanpa Tarif UC). Kosongkan atau petakan datanya dulu, lalu jalankan ulang skrip ini.';
    END IF;
END $$;

-- 2. Parent: MstUnitCostTariff.
CREATE TABLE IF NOT EXISTS "public"."MstUnitCostTariff" (
    "Id"                 uuid                     NOT NULL,
    "UnitCostTariffCode" character varying(50)    NOT NULL,
    "ProcedureId"        uuid                     NOT NULL,
    "UnitCostAmount"     numeric(18,2)            NOT NULL,
    "IsActive"           boolean                  NOT NULL,
    "CreateDateTime"     timestamp with time zone NOT NULL,
    "CreateBy"           uuid                     NOT NULL,
    "UpdateDateTime"     timestamp with time zone NULL,
    "UpdateBy"           uuid                     NOT NULL,
    "DeleteDateTime"     timestamp with time zone NULL,
    "DeleteBy"           uuid                     NOT NULL,
    "CancelDateTime"     timestamp with time zone NULL,
    "CancelBy"           uuid                     NOT NULL,
    "IsCancel"           boolean                  NOT NULL,
    "IsDelete"           boolean                  NOT NULL,
    CONSTRAINT "PK_MstUnitCostTariff" PRIMARY KEY ("Id"),
    CONSTRAINT "CK_MstUnitCostTariff_UnitCostAmount_NonNegative" CHECK ("UnitCostAmount" >= 0),
    CONSTRAINT "FK_MstUnitCostTariff_MstProcedure_ProcedureId"
        FOREIGN KEY ("ProcedureId") REFERENCES "public"."MstProcedure" ("Id") ON DELETE RESTRICT
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_MstUnitCostTariff_UnitCostTariffCode"
    ON "public"."MstUnitCostTariff" ("UnitCostTariffCode");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_MstUnitCostTariff_ProcedureId"
    ON "public"."MstUnitCostTariff" ("ProcedureId") WHERE "IsDelete" = false;
CREATE INDEX IF NOT EXISTS "IX_MstUnitCostTariff_IsActive"
    ON "public"."MstUnitCostTariff" ("IsActive");
CREATE INDEX IF NOT EXISTS "IX_MstUnitCostTariff_CreateDateTime"
    ON "public"."MstUnitCostTariff" ("CreateDateTime");

-- 3. Child: bentuk lama dilepas (index unik kode dan nama global, index status+nama, kolom Code dan Description).
DROP INDEX IF EXISTS "public"."IX_MstUnitCostComponent_UnitCostComponentCode";
DROP INDEX IF EXISTS "public"."IX_MstUnitCostComponent_UnitCostComponentName";
DROP INDEX IF EXISTS "public"."IX_MstUnitCostComponent_IsActive_UnitCostComponentName";

ALTER TABLE "public"."MstUnitCostComponent" DROP COLUMN IF EXISTS "UnitCostComponentCode";
ALTER TABLE "public"."MstUnitCostComponent" DROP COLUMN IF EXISTS "Description";

-- 4. Child: kolom baru (tabel kosong sesuai pengaman di atas, sehingga NOT NULL tanpa default aman).
ALTER TABLE "public"."MstUnitCostComponent" ADD COLUMN IF NOT EXISTS "UnitCostTariffId"       uuid          NOT NULL;
ALTER TABLE "public"."MstUnitCostComponent" ADD COLUMN IF NOT EXISTS "UnitCostComponentRate"  numeric(18,2) NOT NULL;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint
        WHERE conname = 'FK_MstUnitCostComponent_MstUnitCostTariff_UnitCostTariffId'
          AND conrelid = '"public"."MstUnitCostComponent"'::regclass
    ) THEN
        ALTER TABLE "public"."MstUnitCostComponent"
            ADD CONSTRAINT "FK_MstUnitCostComponent_MstUnitCostTariff_UnitCostTariffId"
            FOREIGN KEY ("UnitCostTariffId") REFERENCES "public"."MstUnitCostTariff" ("Id") ON DELETE RESTRICT;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint
        WHERE conname = 'CK_MstUnitCostComponent_UnitCostComponentRate_NonNegative'
          AND conrelid = '"public"."MstUnitCostComponent"'::regclass
    ) THEN
        ALTER TABLE "public"."MstUnitCostComponent"
            ADD CONSTRAINT "CK_MstUnitCostComponent_UnitCostComponentRate_NonNegative"
            CHECK ("UnitCostComponentRate" >= 0);
    END IF;
END $$;

-- 5. Child: index baru. Nama komponen unik di dalam SATU Tarif UC (baris belum dihapus).
CREATE UNIQUE INDEX IF NOT EXISTS "IX_MstUnitCostComponent_UnitCostTariffId_UnitCostComponentName"
    ON "public"."MstUnitCostComponent" ("UnitCostTariffId", "UnitCostComponentName") WHERE "IsDelete" = false;
CREATE INDEX IF NOT EXISTS "IX_MstUnitCostComponent_UnitCostTariffId_IsActive"
    ON "public"."MstUnitCostComponent" ("UnitCostTariffId", "IsActive");
-- IX_MstUnitCostComponent_CreateDateTime sudah ada dari versi lama dan tetap dipakai.

COMMIT;

-- Pemeriksaan baca-saja sesudahnya (pilihan):
--   SELECT column_name, data_type FROM information_schema.columns
--   WHERE table_schema = 'public' AND table_name = 'MstUnitCostComponent' ORDER BY ordinal_position;
--   -- harapan: Id, UnitCostComponentName, IsActive, ...audit..., UnitCostTariffId, UnitCostComponentRate (tanpa Code/Description)
--   SELECT count(*) FROM "public"."MstUnitCostTariff";   -- harapan 0

-- =====================================================================================================================
-- Master Unit Cost: child MstUnitCostComponent mendapat dua kolom baru.
--   "UnitCostComponentCode" : Kode Komponen UC, otomatis (format UCC-RSMMC-00001), unik, tidak pernah dipakai ulang.
--   "Description"           : Deskripsi komponen, opsional, paling banyak 500 karakter.
--
-- STATUS (8 Des 2026): sudah DIGANTIKAN oleh migration EF 20261208063549_AddGeneralMedicalItemMastersAndUnitCostComponentCode,
-- yang Up()-nya disunting (kolom kode NULL -> isi baris lama -> NOT NULL -> index unik) setelah `database update` pertama gagal
-- 23505 pada index unik. Berkas ini hanya pembanding; jangan dijalankan bersama migration itu (bentrok "already exists").
-- Catatan lama: DDL PEMBANDING. Belum dijalankan siapa pun. Jalur yang disarankan semula: `dotnet ef migrations add AddCodeAndDescriptionToUnitCostComponent`,
-- lalu SEBELUM `dotnet ef database update` sunting migration itu supaya baris yang sudah ada diberi kode (lihat langkah 3-4
-- di bawah): kolom kode baru bertipe NOT NULL dan index uniknya akan gagal bila beberapa baris lama sama-sama kosong.
-- BILA skrip ini dijalankan manual, migration EF yang dibuat sesudahnya akan bentrok ("already exists") kecuali ditandai
-- sudah diterapkan.
--
-- Deret nomor: kunci "MST_UNIT_COST_COMPONENT_ITEM" (prefix UCC-RSMMC, 5 digit, GLOBAL/NEVER), terpisah dari deret Kode
-- Tarif UC ("MST_UNIT_COST_COMPONENT", prefix UC-RSMMC). Bila ada baris lama yang diberi kode di sini, pencacah deret
-- ikut dinaikkan ke nomor terakhir yang dipakai supaya nomor berikutnya dari aplikasi tidak bentrok.
--
-- Aman-ulang (idempotent).
-- =====================================================================================================================

BEGIN;

-- 1. Kolom Deskripsi (opsional).
ALTER TABLE "public"."MstUnitCostComponent" ADD COLUMN IF NOT EXISTS "Description" character varying(500) NULL;

-- 2. Kolom Kode Komponen UC: dibuat NULL dulu supaya baris yang sudah ada dapat diisi sebelum dikunci NOT NULL.
ALTER TABLE "public"."MstUnitCostComponent" ADD COLUMN IF NOT EXISTS "UnitCostComponentCode" character varying(50) NULL;

-- 3-4. Isi kode untuk baris yang belum punya (urut tanggal pembuatan), lalu naikkan pencacah deret nomor.
DO $$
DECLARE
    v_start bigint;
    v_last  bigint;
BEGIN
    IF NOT EXISTS (SELECT 1 FROM "public"."MstUnitCostComponent" WHERE "UnitCostComponentCode" IS NULL) THEN
        RETURN;
    END IF;

    SELECT COALESCE(MAX("CurrentValue"), 0) INTO v_start
    FROM "public"."NumNumberSeries"
    WHERE "SequenceKey" = 'MST_UNIT_COST_COMPONENT_ITEM' AND "ScopeKey" = 'GLOBAL';

    WITH numbered AS (
        SELECT "Id", v_start + ROW_NUMBER() OVER (ORDER BY "CreateDateTime", "Id") AS n
        FROM "public"."MstUnitCostComponent"
        WHERE "UnitCostComponentCode" IS NULL
    )
    UPDATE "public"."MstUnitCostComponent" AS c
    SET "UnitCostComponentCode" = 'UCC-RSMMC-' || LPAD(numbered.n::text, 5, '0')
    FROM numbered
    WHERE c."Id" = numbered."Id";

    SELECT MAX(SUBSTRING("UnitCostComponentCode" FROM '[0-9]+$')::bigint) INTO v_last
    FROM "public"."MstUnitCostComponent"
    WHERE "UnitCostComponentCode" ~ '^UCC-RSMMC-[0-9]+$';

    IF EXISTS (
        SELECT 1 FROM "public"."NumNumberSeries"
        WHERE "SequenceKey" = 'MST_UNIT_COST_COMPONENT_ITEM' AND "ScopeKey" = 'GLOBAL'
    ) THEN
        UPDATE "public"."NumNumberSeries"
        SET "CurrentValue" = GREATEST("CurrentValue", v_last),
            "LastAllocatedAt" = now()
        WHERE "SequenceKey" = 'MST_UNIT_COST_COMPONENT_ITEM' AND "ScopeKey" = 'GLOBAL';
    ELSE
        INSERT INTO "public"."NumNumberSeries"
            ("Id", "SequenceKey", "ScopeKey", "ResetPolicy", "CurrentValue", "LastAllocatedAt",
             "CreateDateTime", "CreateBy", "UpdateDateTime", "UpdateBy", "DeleteDateTime", "DeleteBy",
             "CancelDateTime", "CancelBy", "IsCancel", "IsDelete")
        VALUES
            (gen_random_uuid(), 'MST_UNIT_COST_COMPONENT_ITEM', 'GLOBAL', 'NEVER', v_last, now(),
             now(), '00000000-0000-0000-0000-000000000000', NULL, '00000000-0000-0000-0000-000000000000', NULL, '00000000-0000-0000-0000-000000000000',
             NULL, '00000000-0000-0000-0000-000000000000', false, false);
    END IF;
END $$;

-- 5. Kunci kolom kode (NOT NULL) dan index uniknya (tanpa filter IsDelete: nomor tidak pernah dipakai ulang).
ALTER TABLE "public"."MstUnitCostComponent" ALTER COLUMN "UnitCostComponentCode" SET NOT NULL;

CREATE UNIQUE INDEX IF NOT EXISTS "IX_MstUnitCostComponent_UnitCostComponentCode"
    ON "public"."MstUnitCostComponent" ("UnitCostComponentCode");

COMMIT;

-- Pemeriksaan baca-saja sesudahnya (pilihan):
--   SELECT "UnitCostComponentCode", "UnitCostComponentName", "Description" FROM "public"."MstUnitCostComponent" ORDER BY 1;
--   SELECT "SequenceKey", "CurrentValue" FROM "public"."NumNumberSeries" WHERE "SequenceKey" = 'MST_UNIT_COST_COMPONENT_ITEM';
--   -- harapan: CurrentValue = nomor kode terbesar yang dipakai (nomor berikutnya dari aplikasi = CurrentValue + 1).

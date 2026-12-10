-- =====================================================================================================================
-- Backfill Kode Komponen UC untuk baris MstUnitCostComponent yang SUDAH ADA, tanpa menyunting migration EF
-- 20261208063549_AddGeneralMedicalItemMastersAndUnitCostComponentCode.
--
-- MASALAH: migration itu menambah kolom "UnitCostComponentCode" (NOT NULL, nilai awal '') lalu langsung membuat index unik.
-- Bila tabel sudah berisi 2 baris atau lebih, semuanya berkode '' sehingga index unik gagal dan migration berhenti
-- (transaksi migration dibatalkan, jadi kolom baru dan empat tabel master item juga tidak terbentuk).
--
-- CARA KERJA (dua bagian, dijalankan BERURUTAN dan terpisah oleh `dotnet ef database update`):
--   BAGIAN A (SEBELUM migration): menyalin seluruh baris MstUnitCostComponent ke tabel cadangan, lalu mengosongkan tabel itu
--                                 supaya migration lolos (tabel kosong tidak bentrok pada index unik).
--   `dotnet ef database update`   : menerapkan migration seperti biasa.
--   BAGIAN B (SESUDAH migration)  : mengembalikan baris dari cadangan dengan Kode Komponen UC berurutan (UCC-RSMMC-00001, ...),
--                                 menaikkan pencacah deret nomor, lalu Anda memeriksa hasilnya.
--
-- PERHATIAN:
--   * Jalankan saat aplikasi tidak dipakai (di antara A dan B, Tarif UC tampil tanpa komponen).
--   * Tabel cadangan "MstUnitCostComponent_BackupBeforeCode" TIDAK dihapus otomatis. Hapus sendiri sesudah hasil diperiksa.
--   * Tarif Unit Cost di MstUnitCostTariff tidak disentuh (tidak dihitung ulang); nilainya tetap yang tersimpan.
--   * Tidak ada tabel lain yang merujuk MstUnitCostComponent, jadi mengosongkannya sementara tidak melanggar FK.
--   * Bila TIDAK ADA baris di MstUnitCostComponent, kedua bagian hanya menampilkan NOTICE dan tidak mengubah apa pun;
--     migration dapat diterapkan langsung.
--   * Bila migration sempat diterapkan dengan nama lama (ProbeCheck2), selaraskan dulu __EFMigrationsHistory.
-- =====================================================================================================================


-- #####################################################################################################################
-- BAGIAN A - jalankan SEBELUM `dotnet ef database update`
-- #####################################################################################################################
BEGIN;

DO $$
DECLARE
    v_rows bigint;
BEGIN
    -- Migration sudah diterapkan: kolom kode sudah ada. Bagian A tidak boleh dijalankan lagi.
    IF EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'public' AND table_name = 'MstUnitCostComponent' AND column_name = 'UnitCostComponentCode'
    ) THEN
        RAISE EXCEPTION 'Kolom UnitCostComponentCode sudah ada (migration sudah diterapkan). Lewati BAGIAN A; pakai BAGIAN B bila perlu.';
    END IF;

    -- Cadangan dari percobaan sebelumnya masih ada: jangan menimpa.
    IF to_regclass('public."MstUnitCostComponent_BackupBeforeCode"') IS NOT NULL THEN
        RAISE EXCEPTION 'Tabel cadangan MstUnitCostComponent_BackupBeforeCode sudah ada. Periksa isinya; hapus atau ganti namanya dulu bila memang usang.';
    END IF;

    SELECT COUNT(*) INTO v_rows FROM "public"."MstUnitCostComponent";

    IF v_rows = 0 THEN
        RAISE NOTICE 'MstUnitCostComponent kosong: tidak ada yang perlu dicadangkan. Migration dapat diterapkan langsung.';
        RETURN;
    END IF;

    CREATE TABLE "public"."MstUnitCostComponent_BackupBeforeCode" AS
        SELECT * FROM "public"."MstUnitCostComponent";

    DELETE FROM "public"."MstUnitCostComponent";

    RAISE NOTICE 'BAGIAN A selesai: % baris dicadangkan ke MstUnitCostComponent_BackupBeforeCode dan tabel dikosongkan. Lanjut: dotnet ef database update, lalu BAGIAN B.', v_rows;
END $$;

COMMIT;


-- #####################################################################################################################
-- BAGIAN B - jalankan SESUDAH `dotnet ef database update` berhasil
-- #####################################################################################################################
BEGIN;

DO $$
DECLARE
    v_start bigint;
    v_count bigint;
    v_last  bigint;
BEGIN
    IF to_regclass('public."MstUnitCostComponent_BackupBeforeCode"') IS NULL THEN
        RAISE NOTICE 'Tidak ada tabel cadangan: tidak ada yang perlu dipulihkan.';
        RETURN;
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns
        WHERE table_schema = 'public' AND table_name = 'MstUnitCostComponent' AND column_name = 'UnitCostComponentCode'
    ) THEN
        RAISE EXCEPTION 'Kolom UnitCostComponentCode belum ada: migration belum diterapkan. Terapkan migration dulu, baru jalankan BAGIAN B.';
    END IF;

    -- Pengaman terhadap pemulihan ganda dan menimpa data baru.
    IF EXISTS (SELECT 1 FROM "public"."MstUnitCostComponent") THEN
        RAISE EXCEPTION 'MstUnitCostComponent sudah berisi baris. BAGIAN B hanya untuk tabel kosong; periksa tabel cadangan dan pulihkan manual.';
    END IF;

    SELECT COALESCE(MAX("CurrentValue"), 0) INTO v_start
    FROM "public"."NumNumberSeries"
    WHERE "SequenceKey" = 'MST_UNIT_COST_COMPONENT_ITEM' AND "ScopeKey" = 'GLOBAL';

    -- Kode berurutan menurut tanggal pembuatan; baris yang sudah dihapus-lunak ikut diberi kode (kode tidak pernah dipakai ulang).
    INSERT INTO "public"."MstUnitCostComponent"
        ("Id", "UnitCostComponentCode", "UnitCostTariffId", "UnitCostComponentName", "Description", "UnitCostComponentRate", "IsActive",
         "CreateDateTime", "CreateBy", "UpdateDateTime", "UpdateBy", "DeleteDateTime", "DeleteBy",
         "CancelDateTime", "CancelBy", "IsCancel", "IsDelete")
    SELECT
         b."Id",
         'UCC-RSMMC-' || LPAD((v_start + ROW_NUMBER() OVER (ORDER BY b."CreateDateTime", b."Id"))::text, 5, '0'),
         b."UnitCostTariffId", b."UnitCostComponentName", NULL, b."UnitCostComponentRate", b."IsActive",
         b."CreateDateTime", b."CreateBy", b."UpdateDateTime", b."UpdateBy", b."DeleteDateTime", b."DeleteBy",
         b."CancelDateTime", b."CancelBy", b."IsCancel", b."IsDelete"
    FROM "public"."MstUnitCostComponent_BackupBeforeCode" AS b;

    GET DIAGNOSTICS v_count = ROW_COUNT;
    v_last := v_start + v_count;

    -- Pencacah deret nomor: nomor berikutnya dari aplikasi = v_last + 1 (tidak bentrok dengan kode yang baru diberikan).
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

    RAISE NOTICE 'BAGIAN B selesai: % baris dipulihkan dengan kode UCC-RSMMC-%..%. Periksa hasilnya, lalu hapus tabel cadangan.',
        v_count, LPAD((v_start + 1)::text, 5, '0'), LPAD(v_last::text, 5, '0');
END $$;

COMMIT;


-- Pemeriksaan baca-saja sesudah BAGIAN B (pilihan):
--   SELECT COUNT(*) AS di_tabel   FROM "public"."MstUnitCostComponent";
--   SELECT COUNT(*) AS di_cadangan FROM "public"."MstUnitCostComponent_BackupBeforeCode";   -- harapan: sama dengan di_tabel
--   SELECT "UnitCostComponentCode", "UnitCostComponentName", "UnitCostComponentRate", "IsActive", "IsDelete"
--   FROM "public"."MstUnitCostComponent" ORDER BY "UnitCostComponentCode";
--   SELECT "CurrentValue" FROM "public"."NumNumberSeries" WHERE "SequenceKey" = 'MST_UNIT_COST_COMPONENT_ITEM';
--
-- Sesudah semua cocok, hapus cadangan (manual, sengaja tidak otomatis):
--   DROP TABLE "public"."MstUnitCostComponent_BackupBeforeCode";

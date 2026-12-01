-- =====================================================================================================================
-- Biaya Ambulans (Menu Pembayaran Billing) - DDL tabel perjalanan + seed Master Tarif.
-- STATUS: BELUM DIJALANKAN. Skrip ini disiapkan untuk operator yang berwenang; tidak dijalankan oleh agent.
-- Tanpa migration EF: tabel dibuat lewat DDL ini (pola yang sama dengan DDL pemilik pada modul lain). Seluruh pernyataan
-- aman dijalankan ulang (IF NOT EXISTS / ON CONFLICT DO NOTHING / WHERE NOT EXISTS).
-- URUTAN DEPLOY: bagian 1 (DDL) WAJIB diterapkan SEBELUM backend baru berjalan; tanpa tabel, POST/GET ambulance-charges
-- gagal (charge tidak tersimpan setengah-setengah: transaksi di-rollback), endpoint lain tidak terpengaruh.
-- Verifikasi nama kolom/tipe terhadap database target sebelum menjalankan (skrip ditulis dari model EF, bukan dari skema live).
-- =====================================================================================================================

-- ---------------------------------------------------------------------------------------------------------------------
-- BAGIAN 1 - DDL BilAmbulanceTrip (satu baris per perjalanan ambulans; 1:1 dengan BilInvoiceItem)
-- ---------------------------------------------------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS public."BilAmbulanceTrip" (
    "Id"                        uuid                     NOT NULL,
    "EncounterId"               uuid                     NOT NULL,
    "InvoiceId"                 uuid                     NOT NULL,
    "InvoiceItemId"             uuid                     NOT NULL,
    "TariffId"                  uuid                     NOT NULL,
    "TariffCodeSnapshot"        character varying(50)    NOT NULL,
    "TariffNameSnapshot"        character varying(250)   NOT NULL,
    "UnitPriceSnapshot"         numeric(18,2)            NOT NULL,
    "ServiceDirection"          character varying(10)    NOT NULL,
    "DistanceCategory"          character varying(30)    NOT NULL,
    "OriginLocation"            character varying(250)   NOT NULL,
    "DestinationLocation"       character varying(250)   NOT NULL,
    "DistanceKm"                numeric(9,2)             NOT NULL,
    "Notes"                     character varying(500)   NULL,
    "RegionVerificationStatus"  character varying(30)    NOT NULL,
    "IdempotencyKey"            uuid                     NOT NULL,
    "PayloadHash"               character varying(64)    NOT NULL,
    "CorrelationId"             uuid                     NOT NULL,
    "CreateDateTime"            timestamp with time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreateBy"                  uuid                     NOT NULL,
    "UpdateDateTime"            timestamp with time zone NULL,
    "UpdateBy"                  uuid                     NOT NULL,
    "DeleteDateTime"            timestamp with time zone NULL,
    "DeleteBy"                  uuid                     NOT NULL,
    "CancelDateTime"            timestamp with time zone NULL,
    "CancelBy"                  uuid                     NOT NULL,
    "IsCancel"                  boolean                  NOT NULL DEFAULT false,
    "IsDelete"                  boolean                  NOT NULL DEFAULT false,
    CONSTRAINT "PK_BilAmbulanceTrip" PRIMARY KEY ("Id")
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_BilAmbulanceTrip_IdempotencyKey" ON public."BilAmbulanceTrip" ("IdempotencyKey");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_BilAmbulanceTrip_InvoiceItemId"  ON public."BilAmbulanceTrip" ("InvoiceItemId");
CREATE INDEX        IF NOT EXISTS "IX_BilAmbulanceTrip_EncounterId_CreateDateTime" ON public."BilAmbulanceTrip" ("EncounterId", "CreateDateTime");
CREATE INDEX        IF NOT EXISTS "IX_BilAmbulanceTrip_InvoiceId" ON public."BilAmbulanceTrip" ("InvoiceId");

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_BilAmbulanceTrip_BilInvoice_InvoiceId') THEN
        ALTER TABLE public."BilAmbulanceTrip"
            ADD CONSTRAINT "FK_BilAmbulanceTrip_BilInvoice_InvoiceId"
            FOREIGN KEY ("InvoiceId") REFERENCES public."BilInvoice" ("Id") ON DELETE RESTRICT;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_BilAmbulanceTrip_BilInvoiceItem_InvoiceItemId') THEN
        ALTER TABLE public."BilAmbulanceTrip"
            ADD CONSTRAINT "FK_BilAmbulanceTrip_BilInvoiceItem_InvoiceItemId"
            FOREIGN KEY ("InvoiceItemId") REFERENCES public."BilInvoiceItem" ("Id") ON DELETE RESTRICT;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_BilAmbulanceTrip_MstTariff_TariffId') THEN
        ALTER TABLE public."BilAmbulanceTrip"
            ADD CONSTRAINT "FK_BilAmbulanceTrip_MstTariff_TariffId"
            FOREIGN KEY ("TariffId") REFERENCES public."MstTariff" ("Id") ON DELETE RESTRICT;
    END IF;
END $$;

-- ---------------------------------------------------------------------------------------------------------------------
-- BAGIAN 2 - SEED MASTER TARIF (kategori AMBULANCE + 6 kode tarif). OPSIONAL: jalur UI setara = halaman
-- Master Data > Tarif, Alat & Satuan > "Tarif Ambulans" (/health-services/master-data/ambulance-tariff): tombol "Buat Tarif"
-- pada tiap baris membuat kategori AMBULANCE (bila belum ada) dan tarif dengan kode AMB-* yang tepat. Layar Master Tarif
-- umum TIDAK dapat dipakai untuk ini karena kode tarifnya dibuat otomatis (TF-RSMMC-*), bukan AMB-*.
--
-- Sengaja AMAN: keenam tarif dibuat NONAKTIF dengan harga 0. Nominal belum diputuskan pemilik proses; petugas Master Tarif
-- mengisi NormalPrice lalu mengaktifkannya lewat layar Master Tarif. Tarif nonaktif/harga 0 tidak muncul di layar kasir dan
-- ditolak backend. IsCoveredByInsuranceDefault = false: biaya ambulans TIDAK diasumsikan ditanggung penjamin (keputusan
-- cakupan asuransi masih terbuka). IsTaxable = false: perlakuan pajak mengikuti keputusan pemilik, ubah di Master Tarif.
-- "CreateBy" memakai uuid nol (seed sistem).
-- ---------------------------------------------------------------------------------------------------------------------
INSERT INTO public."MstTariffCategory" (
    "Id", "TariffCategoryCode", "TariffCategoryName", "TariffGroupName",
    "IsRegistrationFee", "IsAdministrationFee", "IsConsultationFee", "IsRoomCharge", "IsProcedure",
    "IsLaboratory", "IsRadiology", "IsPharmacy", "IsSurgery", "IsPackage",
    "IsCoveredByInsuranceDefault", "SortOrder", "Description", "IsActive",
    "CreateBy", "UpdateBy", "DeleteBy", "CancelBy")
VALUES (
    gen_random_uuid(), 'AMBULANCE', 'Layanan Ambulans', NULL,
    false, false, false, false, false,
    false, false, false, false, false,
    false, 0, 'Tarif perjalanan ambulans (antar/jemput) per kategori jarak dan wilayah.', true,
    '00000000-0000-0000-0000-000000000000', '00000000-0000-0000-0000-000000000000',
    '00000000-0000-0000-0000-000000000000', '00000000-0000-0000-0000-000000000000')
ON CONFLICT ("TariffCategoryCode") DO NOTHING;

INSERT INTO public."MstTariff" (
    "Id", "TariffCode", "TariffName", "TariffCategoryId",
    "SurgeryComponentType", "ChargeBasis", "ChargeRounding",
    "IsSurgeryRelated", "IsRoomCharge", "IsAdministrationFee", "IsRegistrationFee", "IsConsultationFee",
    "IsPackageTariff", "IsNeedDoctor", "IsNeedApproval",
    "NormalPrice", "IsTaxable", "SortOrder", "Description", "IsActive",
    "CreateBy", "UpdateBy", "DeleteBy", "CancelBy")
SELECT
    gen_random_uuid(), t.code, t.name, c."Id",
    0, 0, 1,
    false, false, false, false, false,
    false, false, false,
    0, false, t.sort_order, 'Seed awal: harga belum ditetapkan dan tarif nonaktif. Isi harga lalu aktifkan di Master Tarif.', false,
    '00000000-0000-0000-0000-000000000000', '00000000-0000-0000-0000-000000000000',
    '00000000-0000-0000-0000-000000000000', '00000000-0000-0000-0000-000000000000'
FROM (VALUES
    ('AMB-ANT-01', 'Ambulans Antar - Dekat (0-20 km)',          1),
    ('AMB-JMP-01', 'Ambulans Jemput - Dekat (0-20 km)',         2),
    ('AMB-ANT-02', 'Ambulans Antar - Jauh (>20-30 km)',         3),
    ('AMB-JMP-02', 'Ambulans Jemput - Jauh (>20-30 km)',        4),
    ('AMB-ANT-03', 'Ambulans Antar - Luar Jabodetabek',         5),
    ('AMB-JMP-03', 'Ambulans Jemput - Luar Jabodetabek',        6)
) AS t(code, name, sort_order)
JOIN public."MstTariffCategory" c ON c."TariffCategoryCode" = 'AMBULANCE' AND c."IsDelete" = false
ON CONFLICT ("TariffCode") DO NOTHING;

-- ---------------------------------------------------------------------------------------------------------------------
-- BAGIAN 3 - VERIFIKASI (baca-saja)
-- ---------------------------------------------------------------------------------------------------------------------
SELECT c."TariffCategoryCode", c."TariffCategoryName", c."IsActive", c."IsCoveredByInsuranceDefault"
FROM public."MstTariffCategory" c WHERE c."TariffCategoryCode" = 'AMBULANCE';

SELECT t."TariffCode", t."TariffName", t."NormalPrice", t."IsActive", t."IsTaxable"
FROM public."MstTariff" t
JOIN public."MstTariffCategory" c ON c."Id" = t."TariffCategoryId" AND c."TariffCategoryCode" = 'AMBULANCE'
ORDER BY t."SortOrder", t."TariffCode";

SELECT to_regclass('public."BilAmbulanceTrip"') AS tabel_perjalanan_ada;

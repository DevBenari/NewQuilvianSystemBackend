-- =====================================================================================================================
-- Reservasi Pra-Kedatangan IGD -> Biaya Ambulans (Billing) - DDL tabel rencana biaya ambulans.
-- STATUS: BELUM DIJALANKAN. Skrip ini disiapkan untuk operator yang berwenang; tidak dijalankan oleh agent.
-- Tanpa migration EF: tabel dibuat lewat DDL ini (pola yang sama dengan DDL pemilik pada modul lain). Seluruh pernyataan
-- aman dijalankan ulang (IF NOT EXISTS / blok DO yang memeriksa pg_constraint).
--
-- URUTAN DEPLOY (WAJIB):
--   1. Terapkan DDL "BilAmbulanceTrip" dari
--      docs/module-blueprints/billing-kasir/task/report/backend/sql/BKC-AMBULANCE-ddl-dan-seed-master-tarif.sql (bagian 1)
--      bila belum diterapkan - tabel ini dibaca bersama oleh daftar perjalanan Billing dan layar Pra-Kedatangan.
--   2. Terapkan skrip INI.
--   3. Baru jalankan backend yang baru.
-- Tanpa tabel ini, daftar/detail reservasi pra-kedatangan, buat/ubah/batal/check-in reservasi, dan daftar perjalanan
-- ambulans di Billing akan gagal karena kueri membaca "EmgPreArrivalAmbulancePlan".
--
-- Verifikasi nama kolom/tipe terhadap database target sebelum menjalankan (skrip ditulis dari model EF
-- EmgPreArrivalAmbulancePlan + EmgPreArrivalAmbulancePlanConfiguration, bukan dari skema live).
--
-- Tabel ini BUKAN transaksi keuangan: tidak ada kolom harga/kuantitas/total. Harga selalu diambil server dari Master Tarif
-- saat charge Billing dibuat; tagihan sebenarnya hanya BilAmbulanceTrip + BilInvoiceItem.
-- Kolom "Notes" dan lokasi berisi isian petugas; alamat penjemputan pasien tidak disalin ke tabel audit/log.
-- =====================================================================================================================

CREATE TABLE IF NOT EXISTS public."EmgPreArrivalAmbulancePlan" (
    "Id"                    uuid                     NOT NULL,
    "ReservationId"         uuid                     NOT NULL,
    "TariffId"              uuid                     NOT NULL,
    "ServiceDirection"      character varying(10)    NOT NULL,   -- ANTAR | JEMPUT
    "DistanceCategory"      character varying(30)    NOT NULL,   -- NEAR | FAR | OUTSIDE_JABODETABEK
    "OriginLocation"        character varying(250)   NOT NULL,
    "DestinationLocation"   character varying(250)   NOT NULL,
    "DistanceKm"            numeric(9,2)             NOT NULL,
    "Notes"                 character varying(500)   NULL,
    "BillingMethod"         character varying(30)    NOT NULL,   -- MERGED_WITH_IGD | SEPARATE_BILLING
    "IntegrationStatus"     character varying(40)    NOT NULL,   -- PENDING_REGISTRATION | POSTED | FAILED | CANCELLED | SEPARATE_BILLING_MANUAL
    "IntegrationMessage"    character varying(500)   NULL,
    "IdempotencyKey"        uuid                     NOT NULL,   -- dibuat sekali, dipakai ulang di setiap percobaan kirim ke Billing
    "EncounterId"           uuid                     NULL,       -- terisi saat check-in (encounter yang sah), bukan sebelumnya
    "BillingInvoiceId"      uuid                     NULL,
    "BillingInvoiceItemId"  uuid                     NULL,
    "AmbulanceTripId"       uuid                     NULL,
    "LastAttemptAt"         timestamp with time zone NULL,
    "PostedAt"              timestamp with time zone NULL,
    "CreateDateTime"        timestamp with time zone NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "CreateBy"              uuid                     NOT NULL,
    "UpdateDateTime"        timestamp with time zone NULL,
    "UpdateBy"              uuid                     NOT NULL,
    "DeleteDateTime"        timestamp with time zone NULL,
    "DeleteBy"              uuid                     NOT NULL,
    "CancelDateTime"        timestamp with time zone NULL,
    "CancelBy"              uuid                     NOT NULL,
    "IsCancel"              boolean                  NOT NULL DEFAULT false,
    "IsDelete"              boolean                  NOT NULL DEFAULT false,
    CONSTRAINT "PK_EmgPreArrivalAmbulancePlan" PRIMARY KEY ("Id")
);

-- Satu rencana per reservasi; satu kunci idempotensi per rencana; satu perjalanan Billing ditunjuk paling banyak satu rencana.
CREATE UNIQUE INDEX IF NOT EXISTS "IX_EmgPreArrivalAmbulancePlan_ReservationId"
    ON public."EmgPreArrivalAmbulancePlan" ("ReservationId");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_EmgPreArrivalAmbulancePlan_IdempotencyKey"
    ON public."EmgPreArrivalAmbulancePlan" ("IdempotencyKey");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_EmgPreArrivalAmbulancePlan_AmbulanceTripId"
    ON public."EmgPreArrivalAmbulancePlan" ("AmbulanceTripId")
    WHERE "AmbulanceTripId" IS NOT NULL;
CREATE INDEX IF NOT EXISTS "IX_EmgPreArrivalAmbulancePlan_IntegrationStatus_EncounterId"
    ON public."EmgPreArrivalAmbulancePlan" ("IntegrationStatus", "EncounterId");

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_EmgPreArrivalAmbulancePlan_EmgPreArrivalReservation_ReservationId') THEN
        ALTER TABLE public."EmgPreArrivalAmbulancePlan"
            ADD CONSTRAINT "FK_EmgPreArrivalAmbulancePlan_EmgPreArrivalReservation_ReservationId"
            FOREIGN KEY ("ReservationId") REFERENCES public."EmgPreArrivalReservation" ("Id") ON DELETE RESTRICT;
    END IF;
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_EmgPreArrivalAmbulancePlan_MstTariff_TariffId') THEN
        ALTER TABLE public."EmgPreArrivalAmbulancePlan"
            ADD CONSTRAINT "FK_EmgPreArrivalAmbulancePlan_MstTariff_TariffId"
            FOREIGN KEY ("TariffId") REFERENCES public."MstTariff" ("Id") ON DELETE RESTRICT;
    END IF;
END $$;

-- Sengaja TIDAK ada FK ke BilInvoice / BilInvoiceItem / BilAmbulanceTrip / encounter: referensi tersebut hanyalah jejak
-- (diisi setelah Billing berhasil) dan tidak boleh menghalangi koreksi atau void resmi di Billing. Integritas dijaga oleh
-- indeks unik AmbulanceTripId di atas dan oleh kunci idempotensi Billing (BilAmbulanceTrip.IdempotencyKey).

-- ---------------------------------------------------------------------------------------------------------------------
-- VERIFIKASI BACA-SAJA (opsional, setelah DDL diterapkan)
-- ---------------------------------------------------------------------------------------------------------------------
-- SELECT column_name, data_type, character_maximum_length, is_nullable
--   FROM information_schema.columns
--  WHERE table_schema = 'public' AND table_name = 'EmgPreArrivalAmbulancePlan'
--  ORDER BY ordinal_position;
--
-- Reservasi lama TIDAK perlu diisi ulang: tanpa baris rencana, reservasi tetap tampil seperti sebelumnya (ambulancePlan = null).

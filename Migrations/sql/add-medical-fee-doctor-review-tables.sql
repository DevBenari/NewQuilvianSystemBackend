-- =====================================================================================================================
-- Jasa Medis: ACC dokter + sanggahan (4 tabel baru).
--   MdfDoctorReviewSetting     : pengaturan "ACC dokter wajib" per periode (tanpa baris = tidak wajib).
--   MdfServiceFeeReview        : review dokter per versi draf hasil jasa (kunci Periode + Penerima + VersionNo).
--   MdfServiceFeeReviewEvent   : riwayat keputusan (append-only).
--   MdfServiceFeeDispute       : sanggahan dokter; sanggahan "Open" menahan verifikasi dan pengesahan periode.
--
-- STATUS (14 Des 2026): DDL PEMBANDING. Belum dijalankan siapa pun. Migration EF-nya dibuat oleh pemilik
--   (dotnet ef migrations add ...); berkas ini hanya pembanding / jalur darurat. Bila berkas ini dijalankan manual lebih
--   dulu, migration EF yang sama akan bentrok ("already exists") kecuali ID-nya ditandai sudah diterapkan di
--   "__EFMigrationsHistory".
--
-- URUTAN DEPLOY (WAJIB): DDL/migration LEBIH DULU, baru backend baru. VerifyPeriod/ApprovePeriod/VerifyServiceFee kini
-- membaca tabel-tabel ini (gerbang ACC); backend baru TANPA tabel ini gagal dengan PostgreSQL 42P01.
--
-- Kompatibilitas: hanya CREATE tabel/index baru; tidak ada perubahan pada tabel lama, tidak ada UPDATE/DELETE data.
-- Bawaan: tanpa baris MdfDoctorReviewSetting, ACC tidak wajib, sehingga periode lama tidak terpengaruh.
-- Kolom audit mengikuti IdentityModel (CreateDateTime ... IsDelete).
--
-- Aman-ulang (idempotent).
-- =====================================================================================================================

BEGIN;

-- 1. Pengaturan per periode ---------------------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "public"."MdfDoctorReviewSetting" (
    "Id"             uuid                        NOT NULL,
    "PeriodId"       uuid                        NOT NULL,
    "IsRequired"     boolean                     NOT NULL DEFAULT false,
    "DueAt"          timestamp with time zone    NULL,
    "Note"           character varying(500)      NULL,
    "RowVersion"     uuid                        NOT NULL,
    "CreateDateTime" timestamp with time zone    NOT NULL,
    "CreateBy"       uuid                        NOT NULL,
    "UpdateDateTime" timestamp with time zone    NULL,
    "UpdateBy"       uuid                        NOT NULL,
    "DeleteDateTime" timestamp with time zone    NULL,
    "DeleteBy"       uuid                        NOT NULL,
    "CancelDateTime" timestamp with time zone    NULL,
    "CancelBy"       uuid                        NOT NULL,
    "IsCancel"       boolean                     NOT NULL,
    "IsDelete"       boolean                     NOT NULL,
    CONSTRAINT "PK_MdfDoctorReviewSetting" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_MdfDoctorReviewSetting_MdfFeePeriod_PeriodId"
        FOREIGN KEY ("PeriodId") REFERENCES "public"."MdfFeePeriod" ("Id") ON DELETE RESTRICT
);

CREATE UNIQUE INDEX IF NOT EXISTS "UX_MdfDoctorReviewSetting_PeriodId"
    ON "public"."MdfDoctorReviewSetting" ("PeriodId")
    WHERE "IsDelete" = false;

-- 2. Review per versi draf ----------------------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "public"."MdfServiceFeeReview" (
    "Id"               uuid                        NOT NULL,
    "PeriodId"         uuid                        NOT NULL,
    "PayeeType"        character varying(30)       NOT NULL,
    "PayeeReferenceId" uuid                        NOT NULL,
    "VersionNo"        integer                     NOT NULL DEFAULT 1,
    "ContentHash"      character varying(64)       NOT NULL,
    "GrossAmount"      numeric(18,2)               NOT NULL,
    "AdjustmentAmount" numeric(18,2)               NOT NULL,
    "FinalAmount"      numeric(18,2)               NOT NULL,
    "Status"           character varying(30)       NOT NULL DEFAULT 'PendingReview',
    "IsCurrent"        boolean                     NOT NULL DEFAULT true,
    "RequestedAt"      timestamp with time zone    NOT NULL,
    "DueAt"            timestamp with time zone    NULL,
    "DecidedAt"        timestamp with time zone    NULL,
    "DecidedBy"        uuid                        NULL,
    "DecisionReason"   character varying(1000)     NULL,
    "RowVersion"       uuid                        NOT NULL,
    "CreateDateTime"   timestamp with time zone    NOT NULL,
    "CreateBy"         uuid                        NOT NULL,
    "UpdateDateTime"   timestamp with time zone    NULL,
    "UpdateBy"         uuid                        NOT NULL,
    "DeleteDateTime"   timestamp with time zone    NULL,
    "DeleteBy"         uuid                        NOT NULL,
    "CancelDateTime"   timestamp with time zone    NULL,
    "CancelBy"         uuid                        NOT NULL,
    "IsCancel"         boolean                     NOT NULL,
    "IsDelete"         boolean                     NOT NULL,
    CONSTRAINT "PK_MdfServiceFeeReview" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_MdfServiceFeeReview_MdfFeePeriod_PeriodId"
        FOREIGN KEY ("PeriodId") REFERENCES "public"."MdfFeePeriod" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "CK_MdfServiceFeeReview_Status"
        CHECK ("Status" IN ('PendingReview','Approved','Disputed','Exempted','Superseded')),
    CONSTRAINT "CK_MdfServiceFeeReview_PayeeType"
        CHECK ("PayeeType" IN ('Doctor','Workforce')),
    CONSTRAINT "CK_MdfServiceFeeReview_VersionNo"
        CHECK ("VersionNo" >= 1),
    CONSTRAINT "CK_MdfServiceFeeReview_FinalAmount"
        CHECK ("FinalAmount" = "GrossAmount" + "AdjustmentAmount"),
    CONSTRAINT "CK_MdfServiceFeeReview_Current"
        CHECK (NOT ("IsCurrent" AND "Status" = 'Superseded'))
);

CREATE UNIQUE INDEX IF NOT EXISTS "UX_MdfServiceFeeReview_Payee_Version"
    ON "public"."MdfServiceFeeReview" ("PeriodId", "PayeeType", "PayeeReferenceId", "VersionNo")
    WHERE "IsDelete" = false;

CREATE UNIQUE INDEX IF NOT EXISTS "UX_MdfServiceFeeReview_Payee_Current"
    ON "public"."MdfServiceFeeReview" ("PeriodId", "PayeeType", "PayeeReferenceId")
    WHERE "IsCurrent" = true AND "IsDelete" = false;

CREATE INDEX IF NOT EXISTS "IX_MdfServiceFeeReview_Period_Status"
    ON "public"."MdfServiceFeeReview" ("PeriodId", "Status", "IsCurrent");

CREATE INDEX IF NOT EXISTS "IX_MdfServiceFeeReview_Payee"
    ON "public"."MdfServiceFeeReview" ("PayeeType", "PayeeReferenceId", "IsCurrent");

-- 3. Riwayat keputusan (append-only) ------------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "public"."MdfServiceFeeReviewEvent" (
    "Id"               uuid                        NOT NULL,
    "ReviewId"         uuid                        NOT NULL,
    "PeriodId"         uuid                        NOT NULL,
    "PayeeType"        character varying(30)       NOT NULL,
    "PayeeReferenceId" uuid                        NOT NULL,
    "VersionNo"        integer                     NOT NULL,
    "EventType"        character varying(30)       NOT NULL,
    "ActorUserId"      uuid                        NOT NULL,
    "OccurredAt"       timestamp with time zone    NOT NULL,
    "Reason"           character varying(1000)     NULL,
    "CreateDateTime"   timestamp with time zone    NOT NULL,
    "CreateBy"         uuid                        NOT NULL,
    "UpdateDateTime"   timestamp with time zone    NULL,
    "UpdateBy"         uuid                        NOT NULL,
    "DeleteDateTime"   timestamp with time zone    NULL,
    "DeleteBy"         uuid                        NOT NULL,
    "CancelDateTime"   timestamp with time zone    NULL,
    "CancelBy"         uuid                        NOT NULL,
    "IsCancel"         boolean                     NOT NULL,
    "IsDelete"         boolean                     NOT NULL,
    CONSTRAINT "PK_MdfServiceFeeReviewEvent" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_MdfServiceFeeReviewEvent_MdfServiceFeeReview_ReviewId"
        FOREIGN KEY ("ReviewId") REFERENCES "public"."MdfServiceFeeReview" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "CK_MdfServiceFeeReviewEvent_EventType"
        CHECK ("EventType" IN ('Requested','VersionCreated','Superseded','Approved','Disputed','DisputeRejected','DisputeCorrected','Exempted')),
    CONSTRAINT "CK_MdfServiceFeeReviewEvent_PayeeType"
        CHECK ("PayeeType" IN ('Doctor','Workforce'))
);

CREATE INDEX IF NOT EXISTS "IX_MdfServiceFeeReviewEvent_Review"
    ON "public"."MdfServiceFeeReviewEvent" ("ReviewId", "OccurredAt");

CREATE INDEX IF NOT EXISTS "IX_MdfServiceFeeReviewEvent_Payee"
    ON "public"."MdfServiceFeeReviewEvent" ("PeriodId", "PayeeType", "PayeeReferenceId", "OccurredAt");

-- 4. Sanggahan -----------------------------------------------------------------------------------------------------
CREATE TABLE IF NOT EXISTS "public"."MdfServiceFeeDispute" (
    "Id"               uuid                        NOT NULL,
    "ReviewId"         uuid                        NOT NULL,
    "PeriodId"         uuid                        NOT NULL,
    "PayeeType"        character varying(30)       NOT NULL,
    "PayeeReferenceId" uuid                        NOT NULL,
    "VersionNo"        integer                     NOT NULL,
    "Reason"           character varying(1000)     NOT NULL,
    "Status"           character varying(30)       NOT NULL DEFAULT 'Open',
    "RaisedBy"         uuid                        NOT NULL,
    "RaisedAt"         timestamp with time zone    NOT NULL,
    "ResolvedBy"       uuid                        NULL,
    "ResolvedAt"       timestamp with time zone    NULL,
    "ResolutionNote"   character varying(1000)     NULL,
    "RowVersion"       uuid                        NOT NULL,
    "CreateDateTime"   timestamp with time zone    NOT NULL,
    "CreateBy"         uuid                        NOT NULL,
    "UpdateDateTime"   timestamp with time zone    NULL,
    "UpdateBy"         uuid                        NOT NULL,
    "DeleteDateTime"   timestamp with time zone    NULL,
    "DeleteBy"         uuid                        NOT NULL,
    "CancelDateTime"   timestamp with time zone    NULL,
    "CancelBy"         uuid                        NOT NULL,
    "IsCancel"         boolean                     NOT NULL,
    "IsDelete"         boolean                     NOT NULL,
    CONSTRAINT "PK_MdfServiceFeeDispute" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_MdfServiceFeeDispute_MdfServiceFeeReview_ReviewId"
        FOREIGN KEY ("ReviewId") REFERENCES "public"."MdfServiceFeeReview" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "CK_MdfServiceFeeDispute_Status"
        CHECK ("Status" IN ('Open','Rejected','Corrected')),
    CONSTRAINT "CK_MdfServiceFeeDispute_PayeeType"
        CHECK ("PayeeType" IN ('Doctor','Workforce')),
    CONSTRAINT "CK_MdfServiceFeeDispute_Resolved"
        CHECK (
            ("Status" = 'Open' AND "ResolvedBy" IS NULL AND "ResolvedAt" IS NULL)
            OR ("Status" <> 'Open' AND "ResolvedBy" IS NOT NULL AND "ResolvedAt" IS NOT NULL AND "ResolutionNote" IS NOT NULL)
        )
);

CREATE INDEX IF NOT EXISTS "IX_MdfServiceFeeDispute_Period_Status"
    ON "public"."MdfServiceFeeDispute" ("PeriodId", "Status");

CREATE UNIQUE INDEX IF NOT EXISTS "UX_MdfServiceFeeDispute_Review_Open"
    ON "public"."MdfServiceFeeDispute" ("ReviewId")
    WHERE "Status" = 'Open' AND "IsDelete" = false;

COMMIT;

-- Pembatalan (hanya bila belum ada data dan backend lama dipakai kembali):
--   DROP TABLE IF EXISTS "public"."MdfServiceFeeDispute", "public"."MdfServiceFeeReviewEvent",
--                        "public"."MdfServiceFeeReview", "public"."MdfDoctorReviewSetting";

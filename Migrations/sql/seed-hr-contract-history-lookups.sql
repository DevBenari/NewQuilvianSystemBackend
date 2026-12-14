-- =====================================================================================================================
-- HR Riwayat Kontrak (detail Dokter / Pegawai / Pengguna Eksternal): isi master untuk dropdown formulir
-- "Tambah Riwayat Kontrak". Dropdown membaca  GET .../workforce-profiles/{id}/contract-histories/filters/metadata ,
-- yang mengambil baris AKTIF (IsActive = true, IsDelete = false) dari empat master:
--
--   Jenis kontrak       -> MstContractType        (halaman: HR > Master Data > Jenis Kontrak; JUGA diisi OnboardingRuntimeDevSeeder)
--   Jenis kepegawaian   -> MstEmploymentType      (halaman: HR > Master Data > Jenis Kepegawaian; JUGA diisi OnboardingRuntimeDevSeeder)
--   Sumber tenaga kerja -> MstWorkerSource        (TIDAK punya halaman master dan TIDAK ada seeder  -> kosong)
--   Alasan pengakhiran  -> MstTerminationReason   (TIDAK punya halaman master dan TIDAK ada seeder  -> kosong)
--
-- Berkas ini hanya mengisi dua master terakhir. Dua master pertama diisi lewat halaman masternya, atau sudah terisi oleh
-- seeder pengembangan saat backend start (PKWT/PKWTT dan TETAP/KONTRAK/MITRA).
--
-- STATUS (14 Des 2026): BELUM dijalankan siapa pun. Hanya INSERT baris baru; tidak mengubah/menghapus baris yang ada.
-- Aman-ulang (idempotent): baris dengan kode yang sama (IsDelete = false) dilewati. Nilai di bawah adalah USULAN umum
-- rumah sakit; sesuaikan sebelum dijalankan bila kebijakan HRD berbeda.
-- =====================================================================================================================

-- 0. Periksa isi saat ini (baca-saja) --------------------------------------------------------------------------------
-- SELECT 'MstContractType' AS tabel, count(*) FROM "public"."MstContractType"   WHERE "IsActive" AND NOT "IsDelete"
-- UNION ALL SELECT 'MstEmploymentType',   count(*) FROM "public"."MstEmploymentType"   WHERE "IsActive" AND NOT "IsDelete"
-- UNION ALL SELECT 'MstWorkerSource',     count(*) FROM "public"."MstWorkerSource"     WHERE "IsActive" AND NOT "IsDelete"
-- UNION ALL SELECT 'MstTerminationReason',count(*) FROM "public"."MstTerminationReason" WHERE "IsActive" AND NOT "IsDelete";

BEGIN;

-- 1. Sumber tenaga kerja -----------------------------------------------------------------------------------------------
INSERT INTO "public"."MstWorkerSource"
    ("Id", "WorkerSourceCode", "WorkerSourceName", "SourceType", "Description", "IsExternal", "RequiresVendorInformation",
     "SortOrder", "IsActive", "CreateDateTime", "CreateBy", "UpdateBy", "DeleteBy", "CancelBy", "IsCancel", "IsDelete")
SELECT gen_random_uuid(), v.code, v.name, v.source_type, v.description, v.is_external, v.requires_vendor,
       v.sort_order, true, CURRENT_TIMESTAMP,
       '00000000-0000-0000-0000-000000000000'::uuid, '00000000-0000-0000-0000-000000000000'::uuid,
       '00000000-0000-0000-0000-000000000000'::uuid, '00000000-0000-0000-0000-000000000000'::uuid, false, false
FROM (VALUES
    ('INTERNAL',    'Rekrutmen Internal',          'InternalRecruitment', 'Direkrut langsung oleh rumah sakit.',                         false, false, 10),
    ('REFERRAL',    'Referensi / Rujukan',         'Referral',            'Direkomendasikan oleh pegawai atau dokter yang sudah ada.',   false, false, 20),
    ('PARTNERSHIP', 'Kemitraan / Mitra Dokter',    'Partnership',         'Dokter atau tenaga mitra dengan perjanjian kerja sama.',      true,  false, 30),
    ('VENDOR',      'Vendor / Outsourcing',        'Vendor',              'Tenaga yang disediakan pihak ketiga.',                        true,  true,  40),
    ('OTHER',       'Lainnya',                     'Other',               'Sumber lain di luar daftar.',                                 false, false, 99)
) AS v(code, name, source_type, description, is_external, requires_vendor, sort_order)
WHERE NOT EXISTS (
    SELECT 1 FROM "public"."MstWorkerSource" w
    WHERE w."WorkerSourceCode" = v.code AND w."IsDelete" = false
);

-- 2. Alasan pengakhiran ------------------------------------------------------------------------------------------------
INSERT INTO "public"."MstTerminationReason"
    ("Id", "TerminationReasonCode", "TerminationReasonName", "TerminationType", "Description", "IsVoluntary",
     "RequiresExitClearance", "DefaultRehireEligible", "SortOrder", "IsActive", "CreateDateTime",
     "CreateBy", "UpdateBy", "DeleteBy", "CancelBy", "IsCancel", "IsDelete")
SELECT gen_random_uuid(), v.code, v.name, v.termination_type, v.description, v.is_voluntary,
       v.requires_exit_clearance, v.rehire_eligible, v.sort_order, true, CURRENT_TIMESTAMP,
       '00000000-0000-0000-0000-000000000000'::uuid, '00000000-0000-0000-0000-000000000000'::uuid,
       '00000000-0000-0000-0000-000000000000'::uuid, '00000000-0000-0000-0000-000000000000'::uuid, false, false
FROM (VALUES
    ('CONTRACT_END', 'Kontrak Berakhir',               'ContractEnd',  'Masa kontrak selesai dan tidak diperpanjang.',          false, true,  true,  10),
    ('RESIGN',       'Mengundurkan Diri',              'Voluntary',    'Pegawai atau dokter mengajukan pengunduran diri.',      true,  true,  true,  20),
    ('RETIREMENT',   'Pensiun',                        'Retirement',   'Mencapai usia pensiun.',                                 false, true,  false, 30),
    ('TERMINATION',  'Pemutusan Hubungan Kerja',       'Involuntary',  'Diakhiri oleh rumah sakit.',                             false, true,  false, 40),
    ('DECEASED',     'Meninggal Dunia',                'Deceased',     'Hubungan kerja berakhir karena meninggal dunia.',        false, false, false, 50),
    ('OTHER',        'Lainnya',                        'Other',        'Alasan lain di luar daftar.',                            false, true,  true,  99)
) AS v(code, name, termination_type, description, is_voluntary, requires_exit_clearance, rehire_eligible, sort_order)
WHERE NOT EXISTS (
    SELECT 1 FROM "public"."MstTerminationReason" t
    WHERE t."TerminationReasonCode" = v.code AND t."IsDelete" = false
);

COMMIT;

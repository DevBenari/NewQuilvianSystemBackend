-- =====================================================================================================================
-- IGD - isi master Jenis Tindak Lanjut (public."EmgDispositionType") yang kosong.
-- Gejala: dropdown "Jenis Tindak Lanjut" pada layar dokter IGD menampilkan "Master jenis tindak lanjut belum terisi."
-- STATUS: BELUM DIJALANKAN. Disiapkan untuk operator yang berwenang; tidak dijalankan oleh agent.
--
-- Isi sama dengan EmergencyMasterDataSeeder.SeedDispositionTypesAsync (7 jenis). Aman dijalankan ulang:
--  - hanya MENAMBAH kode yang belum ada (ON CONFLICT ("Code") DO NOTHING), tidak pernah menimpa;
--  - BERHENTI (tidak menambah apa pun) bila di tabel sudah ada kode yang TIDAK dikenal daftar ini, mengikuti aturan
--    seeder: isi dari sumber lain tidak digabung, supaya tidak ada dua baris yang artinya sama dengan kode berbeda.
-- Kolom audit memakai uuid nol (seed). Tabel ini TIDAK punya nilai bawaan database untuk "CreateDateTime", "IsCancel", dan
-- "IsDelete" (EF mengisinya dari aplikasi), jadi ketiganya diisi eksplisit di bawah (galat 23502 bila dihilangkan).
-- Verifikasi nama kolom terhadap database target sebelum menjalankan.
-- =====================================================================================================================

-- LANGKAH 1 (baca saja): keadaan tabel sekarang. Perhatikan "IsDelete" dan "IsActive": dropdown hanya memuat
-- baris yang tidak dihapus DAN aktif. Baris IsActive = false atau IsDelete = true tidak tampil.
SELECT "Id", "Code", "Name", "Sequence", "IsActive", "IsDelete"
FROM public."EmgDispositionType"
ORDER BY "Sequence", "Code";

-- LANGKAH 2: tambah jenis yang belum ada. Tidak menambah apa pun bila ada kode asing (lihat catatan di atas).
INSERT INTO public."EmgDispositionType" (
    "Id", "Code", "Name",
    "RequiresDestinationServiceUnit", "RequiresReferralFacility", "ClosesEmergencyVisit", "RequiresAdmissionRequest",
    "Sequence", "Description", "IsActive",
    "CreateDateTime", "IsCancel", "IsDelete",
    "CreateBy", "UpdateBy", "DeleteBy", "CancelBy")
SELECT
    gen_random_uuid(), d.code, d.name,
    d.requires_destination, d.requires_referral, true, d.requires_admission,
    d.sequence_no, NULL, true,
    now(), false, false,
    '00000000-0000-0000-0000-000000000000', '00000000-0000-0000-0000-000000000000',
    '00000000-0000-0000-0000-000000000000', '00000000-0000-0000-0000-000000000000'
FROM (VALUES
    ('PULANG',    'Pulang',                              false, false, false, 10),
    ('RANAP',     'Rawat inap',                          true,  false, true,  20),
    ('INTENSIF',  'Pindah ICU atau kamar operasi',       true,  false, false, 30),
    ('RUJUK',     'Rujuk ke fasilitas kesehatan lain',   false, true,  false, 40),
    ('MENINGGAL', 'Meninggal',                           false, false, false, 50),
    ('TOLAK',     'Menolak perawatan',                   false, false, false, 60),
    ('APS',       'Pulang atas permintaan sendiri',      false, false, false, 70)
) AS d(code, name, requires_destination, requires_referral, requires_admission, sequence_no)
WHERE NOT EXISTS (
    SELECT 1
    FROM public."EmgDispositionType" e
    WHERE e."IsDelete" = false
      AND upper(e."Code") NOT IN ('PULANG', 'RANAP', 'INTENSIF', 'RUJUK', 'MENINGGAL', 'TOLAK', 'APS'))
ON CONFLICT ("Code") DO NOTHING;

-- LANGKAH 3 (baca saja): verifikasi. Yang dibaca dropdown: IsDelete = false AND IsActive = true, urut "Sequence".
SELECT "Code", "Name", "Sequence", "IsActive", "IsDelete",
       "RequiresDestinationServiceUnit", "RequiresReferralFacility", "RequiresAdmissionRequest"
FROM public."EmgDispositionType"
WHERE "IsDelete" = false AND "IsActive" = true
ORDER BY "Sequence";

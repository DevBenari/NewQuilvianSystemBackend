-- =====================================================================================================================
-- IGD - batalkan catatan kepergian (Transfer) yang menahan penutupan kunjungan.
-- Gejala: kunjungan berstatus "Tindak lanjut ditetapkan" dengan pesan "Menunggu penutupan - Masih ada proses kepergian
-- pasien yang belum selesai", sementara layar tidak menyediakan tombol Batalkan Transfer (aksi "cancel" ada di backend,
-- tetapi belum dipasang di layar).
-- STATUS: BELUM DIJALANKAN. Disiapkan untuk operator yang berwenang; tidak dijalankan oleh agent.
--
-- Meniru EmergencyDepartureService.CancelAsync -> UbahFisikAsync: PhysicalStatus 9 (Dibatalkan), HandoverStatus 9
-- (Dibatalkan), CancellationReason terisi, dan satu baris kejadian Cancelled (EventType 9) pada EmgDepartureEvent.
-- Aman dijalankan ulang: hanya kepergian berstatus Disiapkan (1) atau Sudah berangkat (2) yang diubah.
--
-- PENTING: SQL TIDAK menutup kunjungan. Penutupan otomatis hanya berjalan saat aksi dilakukan lewat API. Setelah SQL ini,
-- kunjungan tetap "Tindak lanjut ditetapkan" sampai diselesaikan lewat
--   PATCH /api/v1/health-services/emergency-installation-management/emergency-visits/{visit_id}/complete   (body: {})
-- Cara yang lebih sederhana tanpa SQL: panggil langsung
--   PATCH /api/v1/health-services/emergency-installation-management/emergency-departures/{departure_id}/cancel
--   body: { "cancellationReason": "..." }
-- yang menulis kejadian yang sama DAN mencoba menutup kunjungan dalam satu langkah.
--
-- Ganti nomor kunjungan di BAGIAN "params" pada LANGKAH 1 dan 2 bila bukan kunjungan ini.
-- =====================================================================================================================

-- LANGKAH 1 (baca saja): temukan kunjungan dan kepergiannya. Yang menahan = PhysicalStatus 1 atau 2.
-- PhysicalStatus: 1 Disiapkan, 2 Sudah berangkat, 3 Sudah tiba, 9 Dibatalkan.
-- HandoverStatus: 1 Diajukan, 2 Menunggu unit tujuan, 3 Diterima, 4 Perlu diperbaiki, 9 Dibatalkan.
-- VisitStatus: 7 Tindak lanjut ditetapkan (Disposed), 9 Selesai (Completed).
SELECT v."Id" AS visit_id, v."EmergencyVisitNumber", v."VisitStatus",
       d."Id" AS departure_id, d."DepartureNumber", d."PhysicalStatus", d."HandoverStatus", d."CancellationReason"
FROM public."EmgVisit" v
LEFT JOIN public."EmgDeparture" d ON d."EmergencyVisitId" = v."Id" AND d."IsDelete" = false
WHERE v."EmergencyVisitNumber" = 'IGD-261019045443-522BB9';

-- LANGKAH 2: batalkan kepergian yang masih menahan (satu pernyataan, atomik). Baris kejadian hanya ditulis untuk
-- kepergian yang benar-benar diubah, sehingga menjalankan ulang tidak menggandakan kejadian.
-- Kolom audit "CreateDateTime", "IsCancel", "IsDelete" diisi eksplisit (tidak ada nilai bawaan database pada tabel IGD).
-- Pelaku kejadian = pemohon kepergian itu sendiri (user yang sah untuk kunci asing); alasan menyatakan koreksi oleh operator.
WITH params AS (
    SELECT 'IGD-261019045443-522BB9'::text AS visit_no,
           'Kepergian dibatalkan: pasien pulang atas izin DPJP, catatan transfer tidak diperlukan. Dikoreksi oleh operator melalui SQL.'::text AS reason
),
dibatalkan AS (
    UPDATE public."EmgDeparture" d
    SET "PhysicalStatus" = 9,
        "HandoverStatus" = 9,
        "CancellationReason" = p.reason,
        "UpdateDateTime" = now(),
        "UpdateBy" = d."RequestedByUserId"
    FROM public."EmgVisit" v, params p
    WHERE d."EmergencyVisitId" = v."Id"
      AND v."EmergencyVisitNumber" = p.visit_no
      AND d."IsDelete" = false
      AND d."PhysicalStatus" IN (1, 2)
    RETURNING d."Id" AS departure_id, d."RequestedByUserId" AS actor_id, p.reason AS reason
)
INSERT INTO public."EmgDepartureEvent" (
    "Id", "EmergencyDepartureId", "EventType", "OccurredAt", "RecordedAt", "RecordedByUserId",
    "Reason", "DowntimeReference", "IsEffective", "SupersedesEventId", "ApprovedByUserId", "IsActive",
    "CreateDateTime", "IsCancel", "IsDelete",
    "CreateBy", "UpdateBy", "DeleteBy", "CancelBy")
SELECT gen_random_uuid(), b.departure_id, 9, now(), now(), b.actor_id,
       b.reason, NULL, true, NULL, NULL, true,
       now(), false, false,
       b.actor_id, '00000000-0000-0000-0000-000000000000',
       '00000000-0000-0000-0000-000000000000', '00000000-0000-0000-0000-000000000000'
FROM dibatalkan b;

-- LANGKAH 3 (baca saja): verifikasi. Harapan: PhysicalStatus = 9, HandoverStatus = 9, ada satu kejadian EventType 9.
SELECT d."DepartureNumber", d."PhysicalStatus", d."HandoverStatus", d."CancellationReason",
       (SELECT count(*) FROM public."EmgDepartureEvent" e
         WHERE e."EmergencyDepartureId" = d."Id" AND e."EventType" = 9 AND e."IsDelete" = false) AS kejadian_batal
FROM public."EmgDeparture" d
JOIN public."EmgVisit" v ON v."Id" = d."EmergencyVisitId"
WHERE v."EmergencyVisitNumber" = 'IGD-261019045443-522BB9' AND d."IsDelete" = false;

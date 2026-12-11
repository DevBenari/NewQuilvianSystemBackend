using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// <b>Satu rumus gerbang</b> penyerahan hasil kepada pasien (<c>INV-73</c>;
    /// <c>02-backend-architecture.md</c> 34.4; <c>BE-LAB-106</c>). Statis, tanpa basis data, tanpa
    /// melihat izin — potret disusun <see cref="LabPatientDeliverySnapshotReader"/>.
    ///
    /// <para>
    /// Urutan penilaian juga urutan penjaga setiap tindakan penyerahan (cetak, unduh, kirim), supaya
    /// ringkasan, daftar pantau, dan penolakan <c>409</c> selalu memberi alasan yang sama
    /// (<c>VAL-167</c>):
    /// </para>
    /// <list type="number">
    /// <item><c>DisciplineNotSupported</c> — disiplin kosong atau tidak dikenal (fail-closed). Patologi
    /// Anatomi dilayani sejak S4e (<c>LAB-DEC-323</c>, <c>VAL-180</c> <c>r24</c>).</item>
    /// <item><c>OrderNotCompleted</c> — order bukan <c>Completed</c>.</item>
    /// <item><c>DocumentNotReady</c> — order Selesai tetapi versi berlaku belum terbit.</item>
    /// <item><c>DeliveryNotActivated</c> — disiplin belum diaktifkan Kepala Instalasi.</item>
    /// <item><c>SensitiveApprovalPending</c>/<c>SensitiveApprovalRejected</c> — order memuat pemeriksaan
    /// sensitif tak-batal dan keputusan terbaru versi berlaku bukan <i>Disetujui</i>.</item>
    /// </list>
    /// </summary>
    public static class LabPatientDeliveryGate
    {
        public const string DisciplineNotSupported = "DisciplineNotSupported";
        public const string OrderNotCompleted = "OrderNotCompleted";
        public const string DocumentNotReady = "DocumentNotReady";
        public const string DeliveryNotActivated = "DeliveryNotActivated";
        public const string SensitiveApprovalPending = "SensitiveApprovalPending";
        public const string SensitiveApprovalRejected = "SensitiveApprovalRejected";

        public static LabPatientDeliveryVerdict Evaluate(LabPatientDeliverySnapshot snapshot)
        {
            ArgumentNullException.ThrowIfNull(snapshot);

            if (snapshot.Discipline is null)
            {
                return LabPatientDeliveryVerdict.Blocked(
                    DisciplineNotSupported, "Disiplin order ini belum ditetapkan; hasil tidak dapat diserahkan.");
            }

            if (snapshot.Discipline is not (LabDiscipline.ClinicalPathology
                or LabDiscipline.Microbiology
                or LabDiscipline.AnatomicalPathology))
            {
                return LabPatientDeliveryVerdict.Blocked(
                    DisciplineNotSupported, "Disiplin order ini tidak dikenal; hasil tidak dapat diserahkan.");
            }

            if (snapshot.OrderStatus != LabOrderStatus.Completed)
            {
                return LabPatientDeliveryVerdict.Blocked(
                    OrderNotCompleted,
                    "Hasil baru dapat diserahkan sesudah seluruh pemeriksaan dirilis dan order berstatus Selesai.");
            }

            if (snapshot.CurrentVersionId is null)
            {
                return LabPatientDeliveryVerdict.Blocked(
                    DocumentNotReady, "Dokumen hasil sedang disiapkan. Coba lagi beberapa saat.");
            }

            if (!snapshot.DisciplineActivated)
            {
                return LabPatientDeliveryVerdict.Blocked(
                    DeliveryNotActivated,
                    $"Penyerahan hasil ke pasien belum diaktifkan untuk {LabFilterMetadataFactory.LabelDisiplin(snapshot.Discipline.Value)}.");
            }

            // Daftar sensitif dibaca saat dinilai, tidak dibekukan pada versi (34.4) — fail-closed.
            if (snapshot.HasSensitiveProcedure && snapshot.LatestApprovalDecision != LabPatientResultApprovalDecision.Approved)
            {
                return snapshot.LatestApprovalDecision == LabPatientResultApprovalDecision.Rejected
                    ? LabPatientDeliveryVerdict.Blocked(
                        SensitiveApprovalRejected,
                        $"Penyerahan hasil sensitif ditolak: {snapshot.LatestApprovalReason}.")
                    : LabPatientDeliveryVerdict.Blocked(
                        SensitiveApprovalPending, "Menunggu persetujuan penyerahan hasil sensitif.");
            }

            return LabPatientDeliveryVerdict.Open;
        }
    }

    /// <summary>Putusan gerbang. <see cref="BlockReasonCode"/> dan <see cref="BlockReason"/> kosong bila terbuka.</summary>
    public sealed record LabPatientDeliveryVerdict(bool CanDeliver, string? BlockReasonCode, string? BlockReason)
    {
        public static LabPatientDeliveryVerdict Open { get; } = new(true, null, null);

        public static LabPatientDeliveryVerdict Blocked(string code, string reason) => new(false, code, reason);
    }

    /// <summary>
    /// Potret satu order bagi <see cref="LabPatientDeliveryGate"/>. Bukan kontrak API.
    /// <see cref="SentCount"/> dan <see cref="NeedsResend"/> bukan syarat gerbang — penanda turunan
    /// <c>LAB-STATE-v1</c> <c>r13</c> 15.3 yang dibaca pada kueri yang sama (<c>BE-LAB-41</c>).
    /// </summary>
    public sealed record LabPatientDeliverySnapshot(
        Guid LabOrderId,
        LabDiscipline? Discipline,
        LabOrderStatus OrderStatus,
        Guid? CurrentVersionId,
        int? CurrentVersionNumber,
        bool DisciplineActivated,
        bool HasSensitiveProcedure,
        LabPatientResultApprovalDecision? LatestApprovalDecision,
        string? LatestApprovalReason,
        int SentCount = 0,
        bool NeedsResend = false);

    /// <summary>
    /// Penyusun <see cref="LabPatientDeliverySnapshot"/> — <b>satu-satunya</b> tempat potret gerbang
    /// dibaca dari basis data (pola <see cref="LabRescheduleSnapshotReader"/>). Dipakai ringkasan dan
    /// setiap tindakan penyerahan; daftar pantau (<c>BE-LAB-41</c>) memakai pembaca yang sama untuk satu
    /// halaman sekaligus.
    /// </summary>
    /// <remarks>
    /// <b>Satu kueri</b> untuk sekumpulan order: aktivasi terbaru per disiplin, versi berlaku,
    /// keberadaan pemeriksaan sensitif tak-batal, dan keputusan persetujuan terbaru versi berlaku
    /// semuanya sub-kueri di dalam proyeksi yang sama.
    /// </remarks>
    public static class LabPatientDeliverySnapshotReader
    {
        public static async Task<Dictionary<Guid, LabPatientDeliverySnapshot>> ReadAsync(
            ApplicationDbContext dbContext,
            IReadOnlyCollection<Guid> orderIds,
            CancellationToken cancellationToken)
        {
            if (orderIds.Count == 0)
                return new Dictionary<Guid, LabPatientDeliverySnapshot>();

            var ids = orderIds.Distinct().ToList();

            var rows = await dbContext.LabOrders
                .AsNoTracking()
                .Where(x => ids.Contains(x.Id) && !x.IsDelete)
                .Select(x => new
                {
                    x.Id,
                    x.Discipline,
                    x.OrderStatus,
                    // Satu dokumen per order, satu versi Current per dokumen (INV-70, INV-72).
                    CurrentVersionId = dbContext.LabPatientResultVersions
                        .Where(v => !v.IsDelete &&
                                    v.Status == LabPatientResultVersionStatus.Current &&
                                    !v.Document!.IsDelete &&
                                    v.Document.LabOrderId == x.Id)
                        .OrderByDescending(v => v.VersionNumber)
                        .Select(v => (Guid?)v.Id)
                        .FirstOrDefault(),
                    CurrentVersionNumber = dbContext.LabPatientResultVersions
                        .Where(v => !v.IsDelete &&
                                    v.Status == LabPatientResultVersionStatus.Current &&
                                    !v.Document!.IsDelete &&
                                    v.Document.LabOrderId == x.Id)
                        .OrderByDescending(v => v.VersionNumber)
                        .Select(v => (int?)v.VersionNumber)
                        .FirstOrDefault(),
                    // INV-74: keputusan TERBARU atas versi berlaku.
                    LatestDecision = dbContext.LabPatientResultApprovals
                        .Where(a => !a.IsDelete &&
                                    a.ResultVersion!.Status == LabPatientResultVersionStatus.Current &&
                                    !a.ResultVersion.IsDelete &&
                                    a.ResultVersion.Document!.LabOrderId == x.Id &&
                                    !a.ResultVersion.Document.IsDelete)
                        .OrderByDescending(a => a.DecidedAt)
                        .Select(a => (LabPatientResultApprovalDecision?)a.Decision)
                        .FirstOrDefault(),
                    LatestReason = dbContext.LabPatientResultApprovals
                        .Where(a => !a.IsDelete &&
                                    a.ResultVersion!.Status == LabPatientResultVersionStatus.Current &&
                                    !a.ResultVersion.IsDelete &&
                                    a.ResultVersion.Document!.LabOrderId == x.Id &&
                                    !a.ResultVersion.Document.IsDelete)
                        .OrderByDescending(a => a.DecidedAt)
                        .Select(a => a.Reason)
                        .FirstOrDefault(),
                    // INV-80: keadaan kini = baris aktivasi terbaru; tanpa baris = nonaktif.
                    Activated = dbContext.LabPatientDeliveryActivations
                        .Where(a => !a.IsDelete && a.Discipline == x.Discipline)
                        .OrderByDescending(a => a.ChangedAt)
                        .Select(a => (bool?)a.Enabled)
                        .FirstOrDefault() ?? false,
                    HasSensitive = dbContext.LabExaminations.Any(e =>
                        e.LabOrderId == x.Id &&
                        !e.IsDelete &&
                        e.ExaminationStatus != LabExaminationStatus.Cancelled &&
                        e.ExaminationStatus != LabExaminationStatus.Voided &&
                        dbContext.LabSensitiveProcedures.Any(s => !s.IsDelete && s.ProcedureId == e.ProcedureId)),
                    // r13 15.3 (BE-LAB-41) — angka Terkirim = jumlah Sent seluruh versi (INV-76);
                    // Perlu kirim ulang = ada Sent atas versi Superseded DAN nol Sent atas versi Current.
                    SentCount = dbContext.LabPatientResultDeliveries.Count(d =>
                        !d.IsDelete &&
                        d.Outcome == LabPatientResultDeliveryOutcome.Sent &&
                        !d.Document!.IsDelete &&
                        d.Document.LabOrderId == x.Id),
                    SentOnSuperseded = dbContext.LabPatientResultDeliveries.Any(d =>
                        !d.IsDelete &&
                        d.Outcome == LabPatientResultDeliveryOutcome.Sent &&
                        d.ResultVersion!.Status == LabPatientResultVersionStatus.Superseded &&
                        !d.Document!.IsDelete &&
                        d.Document.LabOrderId == x.Id),
                    SentOnCurrent = dbContext.LabPatientResultDeliveries.Any(d =>
                        !d.IsDelete &&
                        d.Outcome == LabPatientResultDeliveryOutcome.Sent &&
                        d.ResultVersion!.Status == LabPatientResultVersionStatus.Current &&
                        !d.Document!.IsDelete &&
                        d.Document.LabOrderId == x.Id)
                })
                .ToListAsync(cancellationToken);

            return rows.ToDictionary(
                x => x.Id,
                x => new LabPatientDeliverySnapshot(
                    x.Id,
                    x.Discipline,
                    x.OrderStatus,
                    x.CurrentVersionId,
                    x.CurrentVersionNumber,
                    x.Activated,
                    x.HasSensitive,
                    x.LatestDecision,
                    x.LatestReason,
                    x.SentCount,
                    x.SentOnSuperseded && !x.SentOnCurrent));
        }
    }
}

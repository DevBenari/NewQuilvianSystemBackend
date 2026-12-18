using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;

/// <summary>Hasil satu putaran pemberitahuan pengaduan; angka saja, tanpa data pelapor.</summary>
public sealed record CrmComplaintAlertRunResult(
    int IncidentSent,
    int IncidentRecipientMissing,
    int EscalationSent,
    int OverdueSent,
    int Failed,
    int Skipped)
{
    public string ToSummary() =>
        $"IKP {IncidentSent}, tanpa penerima IKP {IncidentRecipientMissing}, eskalasi {EscalationSent}, " +
        $"terlambat {OverdueSent}, gagal {Failed}, dilewati {Skipped}";
}

/// <summary>
/// Pemberitahuan staf atas pengaduan (<c>02-backend-architecture.md</c> 25.2, <c>INT-14</c>, <c>BE-CRM-113</c>):
/// Diduga IKP ke pemegang <c>ReceiveSuspectedIncident</c> (<c>CRM-DEC-061</c>, <c>074</c>), pengaduan Merah ke
/// pemegang <c>ReceiveEscalation</c> (<c>G-03</c>), dan Terlambat ke pemegang <c>Supervise</c>. Tingkat yang dieskalasi
/// dibaca dari master <c>MstCrmComplaintLevelTarget.EscalateToManagement</c> (bawaan: hanya Merah).
///
/// <para>
/// <b>Sesudah commit.</b> Perintah petugas memanggil <see cref="NotifyAfterCommitAsync"/> sesudah perubahannya
/// tersimpan; kegagalan di sini tidak membatalkan perintah. Langkah scheduler
/// (<see cref="RunPendingAsync"/>) mengulang yang belum terkirim dan mengirim pemberitahuan Terlambat.
/// </para>
///
/// <para>
/// <b>Sekali per kejadian.</b> Kunci <c>crm-complaint:{id}:{jenis}</c> disimpan pusat pemberitahuan per penerima
/// (index unik), sehingga pasang-lepas-pasang IKP atau scheduler yang berjalan ulang tidak menggandakan
/// pemberitahuan. Setiap percobaan tercatat sebagai <see cref="CrmServiceComplaintEvent"/> dengan
/// <c>RecipientCount</c>; nol berarti belum terkirim dan dicoba lagi putaran berikutnya.
/// </para>
///
/// <para>
/// <b>Isi tanpa identitas pelapor</b> (nama pasien, nama/kontak pelapor, tautan media sosial). Isi IKP memuat
/// uraian pelapor dipotong 300 karakter sesuai <c>CRM-DEC-061</c>.
/// </para>
/// </summary>
public sealed class CrmServiceComplaintAlertService
{
    public const string PermissionResource = "CrmServiceComplaint";
    public const string SuperviseAction = "Supervise";
    public const string ReceiveEscalationAction = "ReceiveEscalation";
    public const string ReceiveSuspectedIncidentAction = "ReceiveSuspectedIncident";

    public const string ReferenceType = "CrmServiceComplaint";
    public const string DedupKind = "complaint";
    public const string IncidentVariant = "incident";
    public const string IncidentRecipientMissingVariant = "incident-recipient-missing";
    public const string EscalationVariant = "escalation";
    public const string InitialResponseOverdueVariant = "overdue-initial-response";
    public const string ResolutionOverdueVariant = "overdue-resolution";

    /// <summary>Nilai <c>ToValue</c> kejadian <c>OverdueNotified</c>: target yang dilanggar.</summary>
    public const string InitialResponseTargetLabel = "Tanggapan awal";
    public const string ResolutionTargetLabel = "Penyelesaian";

    public const int IncidentDescriptionMaxLength = 300;
    public const string IncidentRecipientMissingTitle = "Belum ada penerima IKP";

    /// <summary>Rute layar frontend pengaduan (<c>DEV_DISCRETION</c> FE; dikonfirmasi task FE).</summary>
    public const string ScreenPath = "/corporate/customer-relationship-management/service-complaints";

    /// <summary>Batas pengaduan per jenis per putaran scheduler.</summary>
    public const int BatchSize = 200;

    private const string Unforwarded = "belum diteruskan";
    private static readonly CultureInfo Indonesian = CultureInfo.GetCultureInfo("id-ID");

    private static readonly CrmComplaintEventType[] AlertEventTypes =
    [
        CrmComplaintEventType.LevelChanged,
        CrmComplaintEventType.IncidentFlagged,
        CrmComplaintEventType.OverdueNotified,
        CrmComplaintEventType.EscalationNotified,
        CrmComplaintEventType.IncidentNotified,
        CrmComplaintEventType.IncidentRecipientMissingWarning
    ];

    private readonly ApplicationDbContext _context;
    private readonly CrmStaffNotifier _notifier;
    private readonly ILogger<CrmServiceComplaintAlertService> _logger;

    public CrmServiceComplaintAlertService(
        ApplicationDbContext context,
        CrmStaffNotifier notifier,
        ILogger<CrmServiceComplaintAlertService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Kirim pemberitahuan IKP dan eskalasi Merah yang belum terkirim untuk satu pengaduan, sesudah perintah
    /// petugas tersimpan. Tidak pernah melempar kecuali dibatalkan: yang gagal diulang scheduler.
    /// </summary>
    public async Task NotifyAfterCommitAsync(Guid complaintId, DateTime nowUtc, CancellationToken cancellationToken = default)
    {
        try
        {
            await ProcessComplaintAsync(complaintId, CrmTime.ToUtc(nowUtc), activatedAtUtc: null, includeOverdue: false, cancellationToken);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _context.ChangeTracker.Clear();
            _logger.LogError(ex, "Pemberitahuan pengaduan {ComplaintId} gagal; diulang putaran scheduler berikutnya.", complaintId);
        }
    }

    /// <summary>
    /// Satu putaran scheduler: IKP dan eskalasi yang belum terkirim, serta Terlambat (tanggapan awal dan
    /// penyelesaian) yang belum diberitahukan. Hanya pelanggaran/kejadian sejak <paramref name="activatedAtUtc"/>.
    /// </summary>
    public async Task<CrmComplaintAlertRunResult> RunPendingAsync(
        DateTime nowUtc,
        DateTime activatedAtUtc,
        CancellationToken cancellationToken = default)
    {
        nowUtc = CrmTime.ToUtc(nowUtc);
        activatedAtUtc = CrmTime.ToUtc(activatedAtUtc);
        var events = _context.CrmServiceComplaintEvents.Where(e => !e.IsDelete);
        var escalationLevels = await LoadEscalationLevelsAsync(cancellationToken);

        // Sudah terkirim = ada percobaan yang sampai ke seseorang tanpa pemasangan IKP sesudahnya.
        var incidentIds = await _context.CrmServiceComplaints
            .AsNoTracking()
            .Where(c => !c.IsDelete && c.IsSuspectedIncident &&
                        events.Any(e => e.ComplaintId == c.Id &&
                                        e.EventType == CrmComplaintEventType.IncidentFlagged &&
                                        e.OccurredAt >= activatedAtUtc) &&
                        !events.Any(n => n.ComplaintId == c.Id &&
                                         (n.EventType == CrmComplaintEventType.IncidentNotified ||
                                          n.EventType == CrmComplaintEventType.IncidentRecipientMissingWarning) &&
                                         n.RecipientCount > 0 &&
                                         !events.Any(f => f.ComplaintId == c.Id &&
                                                          f.EventType == CrmComplaintEventType.IncidentFlagged &&
                                                          f.OccurredAt > n.OccurredAt)))
            .OrderBy(c => c.ReceivedAt)
            .Select(c => c.Id)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        var escalationIds = await _context.CrmServiceComplaints
            .AsNoTracking()
            .Where(c => !c.IsDelete && escalationLevels.Contains(c.Level) && c.Status != CrmComplaintStatus.Closed &&
                        !events.Any(e => e.ComplaintId == c.Id &&
                                         e.EventType == CrmComplaintEventType.EscalationNotified &&
                                         e.RecipientCount > 0))
            .OrderBy(c => c.ReceivedAt)
            .Select(c => c.Id)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        var overdueIds = await _context.CrmServiceComplaints
            .AsNoTracking()
            .Where(c => !c.IsDelete && c.Status != CrmComplaintStatus.Closed &&
                        ((c.InitialResponseDueAt != null && c.InitialResponseAt == null &&
                          c.InitialResponseDueAt < nowUtc && c.InitialResponseDueAt >= activatedAtUtc &&
                          !events.Any(e => e.ComplaintId == c.Id &&
                                           e.EventType == CrmComplaintEventType.OverdueNotified &&
                                           e.ToValue == InitialResponseTargetLabel &&
                                           e.RecipientCount > 0)) ||
                         (c.ResolutionDueAt < nowUtc && c.ResolutionDueAt >= activatedAtUtc &&
                          !events.Any(e => e.ComplaintId == c.Id &&
                                           e.EventType == CrmComplaintEventType.OverdueNotified &&
                                           e.ToValue == ResolutionTargetLabel &&
                                           e.RecipientCount > 0))))
            .OrderBy(c => c.ResolutionDueAt)
            .Select(c => c.Id)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        var total = new Counter();
        foreach (var id in incidentIds.Concat(escalationIds).Concat(overdueIds).Distinct())
        {
            _context.ChangeTracker.Clear();
            try
            {
                var counter = await ProcessComplaintAsync(id, nowUtc, activatedAtUtc, includeOverdue: true, cancellationToken);
                total.Add(counter);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _context.ChangeTracker.Clear();
                total.Failed++;
                _logger.LogError(ex, "Pemberitahuan pengaduan {ComplaintId} gagal pada putaran scheduler.", id);
            }
        }

        _context.ChangeTracker.Clear();
        return total.ToResult();
    }

    // =================================================================
    // Per pengaduan
    // =================================================================

    private async Task<Counter> ProcessComplaintAsync(
        Guid complaintId,
        DateTime nowUtc,
        DateTime? activatedAtUtc,
        bool includeOverdue,
        CancellationToken cancellationToken)
    {
        var counter = new Counter();
        var complaint = await _context.CrmServiceComplaints
            .FirstOrDefaultAsync(x => x.Id == complaintId && !x.IsDelete, cancellationToken);
        if (complaint is null)
        {
            return counter;
        }

        var events = await LoadAlertEventsAsync(complaintId, cancellationToken);
        var escalationLevels = await LoadEscalationLevelsAsync(cancellationToken);
        ComplaintInfo? loadedInfo = null;
        async Task<ComplaintInfo> Info() => loadedInfo ??= await LoadInfoAsync(complaint, cancellationToken);

        // Keselamatan dulu: IKP sebelum eskalasi dan Terlambat.
        if (IsIncidentPending(complaint, events, activatedAtUtc, out var incidentAttempted))
        {
            await NotifyIncidentAsync(complaint, await Info(), incidentAttempted, nowUtc, counter, cancellationToken);
            events = await LoadAlertEventsAsync(complaintId, cancellationToken);
        }

        if (IsEscalationPending(complaint, events, escalationLevels, activatedAtUtc, out var escalationAttempted))
        {
            var info = await Info();
            var notification = new CrmStaffNotification(
                Title: $"Pengaduan {CrmServiceComplaintLabels.Level(complaint.Level)}: {complaint.ComplaintNumber}",
                Body: $"Kategori {info.CategoryName}. Unit {info.DepartmentName}. Target selesai {FormatWib(complaint.ResolutionDueAt)} WIB.",
                ReferenceType: ReferenceType,
                ReferenceId: complaint.Id,
                DedupKey: CrmStaffNotifier.BuildDedupKey(DedupKind, complaint.Id, EscalationVariant),
                DeepLinkUrl: $"{ScreenPath}/escalations",
                Priority: HrdNotificationPriorities.High);
            var result = await _notifier.NotifyPermissionHoldersAsync(
                PermissionResource, ReceiveEscalationAction, notification, nowUtc, cancellationToken: cancellationToken);
            await RecordAttemptAsync(complaint, CrmComplaintEventType.EscalationNotified, null, result, escalationAttempted, nowUtc, counter, cancellationToken);
            if (result.RecipientCount > 0 && !result.Failed)
            {
                counter.EscalationSent++;
            }
        }

        if (includeOverdue && complaint.Status != CrmComplaintStatus.Closed)
        {
            if (complaint.InitialResponseDueAt is DateTime initialDue && complaint.InitialResponseAt is null)
            {
                await NotifyOverdueAsync(complaint, Info, events, InitialResponseTargetLabel, InitialResponseOverdueVariant,
                    initialDue, nowUtc, activatedAtUtc, counter, cancellationToken);
            }

            await NotifyOverdueAsync(complaint, Info, events, ResolutionTargetLabel, ResolutionOverdueVariant,
                complaint.ResolutionDueAt, nowUtc, activatedAtUtc, counter, cancellationToken);
        }

        return counter;
    }

    /// <summary>
    /// IKP: ada pemegang <c>ReceiveSuspectedIncident</c> → kirim ke mereka dan lepas tanda tanpa penerima.
    /// Tidak ada → pasang <c>IncidentRecipientMissing</c> lalu beri tahu <c>Supervise</c> (<c>CRM-DEC-074</c>).
    /// </summary>
    private async Task NotifyIncidentAsync(
        CrmServiceComplaint complaint,
        ComplaintInfo info,
        bool alreadyAttempted,
        DateTime nowUtc,
        Counter counter,
        CancellationToken cancellationToken)
    {
        var notification = new CrmStaffNotification(
            Title: $"Pengaduan Diduga IKP: {complaint.ComplaintNumber}",
            Body: $"Unit {info.DepartmentName}. Waktu kejadian menurut pelapor: " +
                  (complaint.IncidentAt is DateTime at ? $"{FormatWib(at)} WIB" : "tidak disebut") +
                  $". Uraian pelapor: {TruncateDescription(complaint.Description)}",
            ReferenceType: ReferenceType,
            ReferenceId: complaint.Id,
            DedupKey: CrmStaffNotifier.BuildDedupKey(DedupKind, complaint.Id, IncidentVariant),
            DeepLinkUrl: $"{ScreenPath}/suspected-incidents",
            Priority: HrdNotificationPriorities.Critical);

        var result = await _notifier.NotifyPermissionHoldersAsync(
            PermissionResource, ReceiveSuspectedIncidentAction, notification, nowUtc, cancellationToken: cancellationToken);

        if (result.RecipientCount > 0)
        {
            var delivered = !result.Failed;
            if (delivered && complaint.IncidentRecipientMissing)
            {
                complaint.IncidentRecipientMissing = false;
                Touch(complaint, nowUtc);
            }

            await RecordAttemptAsync(complaint, CrmComplaintEventType.IncidentNotified, null, result, alreadyAttempted, nowUtc, counter, cancellationToken);
            if (delivered)
            {
                counter.IncidentSent++;
            }

            return;
        }

        // Nol penerima: tanda disimpan lebih dulu agar terlihat di daftar pengawasan walau peringatan gagal.
        if (!complaint.IncidentRecipientMissing)
        {
            complaint.IncidentRecipientMissing = true;
            Touch(complaint, nowUtc);
            await _context.SaveChangesAsync(cancellationToken);
        }

        counter.IncidentRecipientMissing++;
        var warning = new CrmStaffNotification(
            Title: IncidentRecipientMissingTitle,
            Body: $"Pengaduan {complaint.ComplaintNumber} ditandai Diduga IKP, tetapi tidak ada pemegang izin penerima. Pasang izin di Role Access.",
            ReferenceType: ReferenceType,
            ReferenceId: complaint.Id,
            DedupKey: CrmStaffNotifier.BuildDedupKey(DedupKind, complaint.Id, IncidentRecipientMissingVariant),
            DeepLinkUrl: $"{ScreenPath}/{complaint.Id:D}",
            Priority: HrdNotificationPriorities.Critical);
        var warned = await _notifier.NotifyPermissionHoldersAsync(
            PermissionResource, SuperviseAction, warning, nowUtc, cancellationToken: cancellationToken);
        await RecordAttemptAsync(complaint, CrmComplaintEventType.IncidentRecipientMissingWarning, null, warned, alreadyAttempted, nowUtc, counter, cancellationToken);
    }

    private async Task NotifyOverdueAsync(
        CrmServiceComplaint complaint,
        Func<Task<ComplaintInfo>> loadInfo,
        IReadOnlyList<CrmServiceComplaintEvent> events,
        string targetLabel,
        string variant,
        DateTime dueAt,
        DateTime nowUtc,
        DateTime? activatedAtUtc,
        Counter counter,
        CancellationToken cancellationToken)
    {
        dueAt = CrmTime.ToUtc(dueAt);
        if (nowUtc <= dueAt || (activatedAtUtc is DateTime activated && dueAt < activated))
        {
            return;
        }

        var attempts = events
            .Where(e => e.EventType == CrmComplaintEventType.OverdueNotified && e.ToValue == targetLabel)
            .ToList();
        if (attempts.Any(e => e.RecipientCount > 0))
        {
            return;
        }

        var info = await loadInfo();
        var notification = new CrmStaffNotification(
            Title: $"Pengaduan terlambat: {complaint.ComplaintNumber}",
            Body: $"Tingkat {info.LevelName}. Unit {info.DepartmentName}. Target {targetLabel.ToLowerInvariant()} " +
                  $"{FormatWib(dueAt)} WIB terlewati.",
            ReferenceType: ReferenceType,
            ReferenceId: complaint.Id,
            DedupKey: CrmStaffNotifier.BuildDedupKey(DedupKind, complaint.Id, variant),
            DeepLinkUrl: $"{ScreenPath}/supervision",
            Priority: HrdNotificationPriorities.High);
        var result = await _notifier.NotifyPermissionHoldersAsync(
            PermissionResource, SuperviseAction, notification, nowUtc, cancellationToken: cancellationToken);
        await RecordAttemptAsync(complaint, CrmComplaintEventType.OverdueNotified, targetLabel, result, attempts.Count > 0, nowUtc, counter, cancellationToken);
        if (result.RecipientCount > 0 && !result.Failed)
        {
            counter.OverdueSent++;
        }
    }

    /// <summary>
    /// Catat percobaan sebagai kejadian. <c>RecipientCount</c> = jumlah penerima yang dituju, nol bila gagal atau
    /// tanpa penerima (dicoba lagi). Percobaan nol tanpa kegagalan yang sudah pernah tercatat tidak dicatat ulang,
    /// agar putaran scheduler tidak menumpuk baris yang sama selama izin belum dipasang.
    /// </summary>
    private async Task RecordAttemptAsync(
        CrmServiceComplaint complaint,
        CrmComplaintEventType type,
        string? toValue,
        CrmStaffNotificationResult result,
        bool alreadyAttempted,
        DateTime nowUtc,
        Counter counter,
        CancellationToken cancellationToken)
    {
        var recipientCount = result.Failed ? 0 : result.RecipientCount;
        if (result.Failed)
        {
            counter.Failed++;
        }

        if (recipientCount == 0 && !result.Failed && alreadyAttempted)
        {
            counter.Skipped++;
            if (_context.ChangeTracker.HasChanges())
            {
                await SaveAsync(cancellationToken);
            }

            return;
        }

        _context.CrmServiceComplaintEvents.Add(new CrmServiceComplaintEvent
        {
            ComplaintId = complaint.Id,
            EventType = type,
            ToValue = toValue,
            RecipientCount = recipientCount,
            ActorUserId = null,
            OccurredAt = nowUtc,
            CreateDateTime = nowUtc
        });
        await SaveAsync(cancellationToken);
    }

    /// <summary>Tabrakan versi dengan perintah petugas: lepaskan; pemberitahuan sudah terkirim, kejadian dicatat ulang putaran berikutnya.</summary>
    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _context.ChangeTracker.Clear();
            _logger.LogWarning(ex, "Catatan pemberitahuan pengaduan bertabrakan dengan perubahan petugas; diulang putaran berikutnya.");
            throw;
        }
    }

    // =================================================================
    // Penentu "belum terkirim"
    // =================================================================

    /// <summary>
    /// IKP terpasang dan sejak pemasangan terakhir belum ada pemberitahuan IKP atau peringatan tanpa penerima
    /// yang sampai ke seseorang.
    /// </summary>
    private static bool IsIncidentPending(
        CrmServiceComplaint complaint,
        IReadOnlyList<CrmServiceComplaintEvent> events,
        DateTime? activatedAtUtc,
        out bool alreadyAttempted)
    {
        alreadyAttempted = false;
        if (!complaint.IsSuspectedIncident)
        {
            return false;
        }

        var flaggedAt = events
            .Where(e => e.EventType == CrmComplaintEventType.IncidentFlagged)
            .Select(e => (DateTime?)CrmTime.ToUtc(e.OccurredAt))
            .Max() ?? CrmTime.ToUtc(complaint.CreateDateTime);
        if (activatedAtUtc is DateTime activated && flaggedAt < activated)
        {
            return false;
        }

        var attempts = events
            .Where(e => e.EventType is CrmComplaintEventType.IncidentNotified or CrmComplaintEventType.IncidentRecipientMissingWarning &&
                        CrmTime.ToUtc(e.OccurredAt) >= flaggedAt)
            .ToList();
        alreadyAttempted = attempts.Count > 0;
        return !attempts.Any(e => e.RecipientCount > 0);
    }

    /// <summary>Tingkat dieskalasi (bawaan Merah), belum Selesai, dan belum pernah sampai ke pemegang <c>ReceiveEscalation</c>.</summary>
    private static bool IsEscalationPending(
        CrmServiceComplaint complaint,
        IReadOnlyList<CrmServiceComplaintEvent> events,
        IReadOnlyCollection<CrmComplaintLevel> escalationLevels,
        DateTime? activatedAtUtc,
        out bool alreadyAttempted)
    {
        alreadyAttempted = false;
        if (!escalationLevels.Contains(complaint.Level) || complaint.Status == CrmComplaintStatus.Closed)
        {
            return false;
        }

        if (activatedAtUtc is DateTime activated &&
            CrmTime.ToUtc(complaint.CreateDateTime) < activated &&
            !events.Any(e => e.EventType is CrmComplaintEventType.LevelChanged or CrmComplaintEventType.IncidentFlagged &&
                             CrmTime.ToUtc(e.OccurredAt) >= activated))
        {
            return false;
        }

        var attempts = events.Where(e => e.EventType == CrmComplaintEventType.EscalationNotified).ToList();
        alreadyAttempted = attempts.Count > 0;
        return !attempts.Any(e => e.RecipientCount > 0);
    }

    // =================================================================
    // Bantuan
    // =================================================================

    private Task<List<CrmServiceComplaintEvent>> LoadAlertEventsAsync(Guid complaintId, CancellationToken cancellationToken) =>
        _context.CrmServiceComplaintEvents
            .AsNoTracking()
            .Where(e => e.ComplaintId == complaintId && !e.IsDelete && AlertEventTypes.Contains(e.EventType))
            .ToListAsync(cancellationToken);

    /// <summary>Tingkat yang memberi tahu manajemen menurut master (<c>EscalateToManagement</c>).</summary>
    private Task<List<CrmComplaintLevel>> LoadEscalationLevelsAsync(CancellationToken cancellationToken) =>
        _context.MstCrmComplaintLevelTargets
            .AsNoTracking()
            .Where(x => x.EscalateToManagement && !x.IsDelete)
            .Select(x => x.Level)
            .ToListAsync(cancellationToken);

    private async Task<ComplaintInfo> LoadInfoAsync(CrmServiceComplaint complaint, CancellationToken cancellationToken)
    {
        var category = await _context.MstCrmComplaintCategories
            .AsNoTracking()
            .Where(x => x.Id == complaint.CategoryId)
            .Select(x => x.CategoryName)
            .FirstOrDefaultAsync(cancellationToken);
        var level = await _context.MstCrmComplaintLevelTargets
            .AsNoTracking()
            .Where(x => x.Level == complaint.Level && !x.IsDelete)
            .Select(x => x.DisplayName)
            .FirstOrDefaultAsync(cancellationToken);
        var department = complaint.ResponsibleDepartmentId is Guid departmentId
            ? await _context.MstDepartments
                .AsNoTracking()
                .Where(x => x.Id == departmentId)
                .Select(x => x.DepartmentName)
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        return new ComplaintInfo(
            category ?? "-",
            level ?? CrmServiceComplaintLabels.Level(complaint.Level),
            department ?? Unforwarded);
    }

    private static void Touch(CrmServiceComplaint complaint, DateTime nowUtc)
    {
        complaint.RowVersion = Guid.NewGuid();
        complaint.UpdateDateTime = nowUtc;
    }

    private static string TruncateDescription(string description)
    {
        var text = description.Trim();
        return text.Length <= IncidentDescriptionMaxLength
            ? text
            : string.Concat(text.AsSpan(0, IncidentDescriptionMaxLength), "…");
    }

    private static string FormatWib(DateTime utc) =>
        CrmTime.ToUtc(utc).Add(CrmTime.WibOffset).ToString("d MMM yyyy HH.mm", Indonesian);

    private sealed record ComplaintInfo(string CategoryName, string LevelName, string DepartmentName);

    private sealed class Counter
    {
        public int IncidentSent { get; set; }
        public int IncidentRecipientMissing { get; set; }
        public int EscalationSent { get; set; }
        public int OverdueSent { get; set; }
        public int Failed { get; set; }
        public int Skipped { get; set; }

        public void Add(Counter other)
        {
            IncidentSent += other.IncidentSent;
            IncidentRecipientMissing += other.IncidentRecipientMissing;
            EscalationSent += other.EscalationSent;
            OverdueSent += other.OverdueSent;
            Failed += other.Failed;
            Skipped += other.Skipped;
        }

        public CrmComplaintAlertRunResult ToResult() =>
            new(IncidentSent, IncidentRecipientMissing, EscalationSent, OverdueSent, Failed, Skipped);
    }
}

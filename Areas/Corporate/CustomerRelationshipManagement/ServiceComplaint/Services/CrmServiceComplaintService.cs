using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;

/// <summary>Target tanggapan awal dan selesai satu pengaduan (<c>02-backend-architecture.md</c> 25.1).</summary>
public sealed record CrmComplaintTargets(DateTime? InitialResponseDueAt, DateTime ResolutionDueAt);

/// <summary>
/// Perintah petugas CRM atas pengaduan (<c>02-backend-architecture.md</c> 24.6, bagian 25).
/// Berkas ini: catat pengaduan (<c>BE-CRM-110</c>). Alur koordinasi ada di
/// <c>CrmServiceComplaintService.Coordination.cs</c> (<c>BE-CRM-111</c>); Diduga IKP dan nomor laporan IKP di
/// <c>CrmServiceComplaintService.Incident.cs</c> (<c>BE-CRM-113</c>).
/// </summary>
public sealed partial class CrmServiceComplaintService
{
    private const string LogCategory = "Corporate.CustomerRelationshipManagement.ServiceComplaint";

    public const int MaxReceivedDaysBack = 7;
    public const int DescriptionMinLength = 10;
    public const int DescriptionMaxLength = 4000;
    public const int ReporterNameMaxLength = 200;
    public const int ReporterRelationshipMaxLength = 100;
    public const int ReporterContactMaxLength = 100;
    public const int IncidentLocationMaxLength = 200;
    public const int SocialMediaUrlMaxLength = 500;
    public const int ReasonMinLength = 10;
    public const int ReasonMaxLength = 1000;

    /// <summary>Toleransi jam perangkat petugas yang sedikit lebih cepat dari server.</summary>
    private static readonly TimeSpan FutureTolerance = TimeSpan.FromMinutes(2);

    private static readonly CultureInfo Indonesian = CultureInfo.GetCultureInfo("id-ID");

    private readonly ApplicationDbContext _context;
    private readonly CrmServiceComplaintQueryService _queryService;
    private readonly CrmWorkingDayCalculator _workingDayCalculator;
    private readonly CrmNumberingService _numberingService;
    private readonly CrmPatientReadService _patientReadService;
    private readonly CrmServiceComplaintAlertService _alertService;
    private readonly LoggerService _loggerService;
    private readonly TimeProvider _timeProvider;

    public CrmServiceComplaintService(
        ApplicationDbContext context,
        CrmServiceComplaintQueryService queryService,
        CrmWorkingDayCalculator workingDayCalculator,
        CrmNumberingService numberingService,
        CrmPatientReadService patientReadService,
        CrmServiceComplaintAlertService alertService,
        LoggerService loggerService,
        TimeProvider? timeProvider = null)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _queryService = queryService ?? throw new ArgumentNullException(nameof(queryService));
        _workingDayCalculator = workingDayCalculator ?? throw new ArgumentNullException(nameof(workingDayCalculator));
        _numberingService = numberingService ?? throw new ArgumentNullException(nameof(numberingService));
        _patientReadService = patientReadService ?? throw new ArgumentNullException(nameof(patientReadService));
        _alertService = alertService ?? throw new ArgumentNullException(nameof(alertService));
        _loggerService = loggerService ?? throw new ArgumentNullException(nameof(loggerService));
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    /// <summary>Catat pengaduan baru berstatus Diterima, termasuk pengaduan lanjutan.</summary>
    public async Task<CrmComplaintDetailResponse> CreateAsync(
        CreateCrmComplaintRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;
        var errors = new ErrorList();

        if (!Enum.IsDefined(request.IntakeChannel))
        {
            errors.Add("VAL-ENUM", nameof(request.IntakeChannel), "Pilih saluran masuk pengaduan.");
        }

        if (!Enum.IsDefined(request.Level))
        {
            errors.Add("VAL-ENUM", nameof(request.Level), "Pilih tingkat pengaduan.");
        }

        var receivedAt = ValidateReceivedAt(request.ReceivedAt, nowUtc, errors);
        var reporter = await ValidateReporterAsync(request, errors, cancellationToken);

        DateTime? incidentAt = request.IncidentAt is DateTime incident ? CrmTime.ToUtc(incident) : null;
        if (incidentAt > nowUtc + FutureTolerance)
        {
            errors.Add("VAL-37", nameof(request.IncidentAt), "Waktu kejadian tidak boleh di masa depan.");
        }

        var incidentLocation = Clean(request.IncidentLocation);
        if (incidentLocation is { Length: > IncidentLocationMaxLength })
        {
            errors.Add("VAL-35", nameof(request.IncidentLocation), $"Lokasi kejadian paling panjang {IncidentLocationMaxLength} karakter.");
        }

        var description = Clean(request.Description);
        if (description is null || description.Length < DescriptionMinLength)
        {
            errors.Add("VAL-35", nameof(request.Description), "Tulis uraian pengaduan minimal 10 karakter.");
        }
        else if (description.Length > DescriptionMaxLength)
        {
            errors.Add("VAL-35", nameof(request.Description), $"Uraian pengaduan paling panjang {DescriptionMaxLength} karakter.");
        }

        var socialMediaUrl = Clean(request.SocialMediaUrl);
        if (request.IntakeChannel == CrmComplaintIntakeChannel.SocialMedia &&
            (socialMediaUrl is null || !IsWebUrl(socialMediaUrl)))
        {
            errors.Add("VAL-36", nameof(request.SocialMediaUrl), "Cantumkan tautan unggahan media sosial.");
        }
        else if (socialMediaUrl is { Length: > SocialMediaUrlMaxLength })
        {
            errors.Add("VAL-36", nameof(request.SocialMediaUrl), $"Tautan paling panjang {SocialMediaUrlMaxLength} karakter.");
        }

        if (!await _context.MstCrmComplaintCategories.AnyAsync(
                x => x.Id == request.CategoryId && x.IsActive && !x.IsDelete, cancellationToken))
        {
            errors.Add("VAL-38", nameof(request.CategoryId), "Kategori ini sudah tidak dipakai. Pilih kategori lain.");
        }

        var incidentReason = Clean(request.SuspectedIncidentReason);
        if (request.IsSuspectedIncident &&
            (incidentReason is null || incidentReason.Length < ReasonMinLength || incidentReason.Length > ReasonMaxLength))
        {
            errors.Add("VAL-44", nameof(request.SuspectedIncidentReason), "Tulis alasan minimal 10 karakter.");
        }

        errors.ThrowIfAny();

        if (request.ParentComplaintId is Guid parentId)
        {
            var parent = await _context.CrmServiceComplaints
                .AsNoTracking()
                .Where(x => x.Id == parentId && !x.IsDelete)
                .Select(x => new { x.ComplaintNumber, x.Status })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new CrmValidationException(
                    "VAL-39",
                    "Pengaduan induk tidak ditemukan.",
                    [new CrmFieldError(nameof(request.ParentComplaintId), "Pengaduan induk tidak ditemukan.")]);

            if (parent.Status != CrmComplaintStatus.Closed)
            {
                throw new CrmConflictException(
                    $"Pengaduan {parent.ComplaintNumber} belum selesai. Lanjutkan penanganannya, jangan buat pengaduan lanjutan.");
            }
        }

        // INV-CRM-08: Diduga IKP selalu Merah.
        var level = request.IsSuspectedIncident ? CrmComplaintLevel.Red : request.Level;
        var targets = await CalculateTargetsAsync(receivedAt, level, request.ReporterType, cancellationToken);

        var number = await _numberingService.AllocateAsync(CrmNumberSeries.ServiceComplaint, actorUserId, cancellationToken);

        var complaint = new CrmServiceComplaint
        {
            ComplaintNumber = number,
            ReceivedAt = receivedAt,
            IntakeChannel = request.IntakeChannel,
            ReporterType = request.ReporterType,
            PatientId = reporter.PatientId,
            ReporterName = reporter.Name,
            ReporterRelationship = reporter.Relationship,
            ReporterContact = reporter.Contact,
            IncidentAt = incidentAt,
            IncidentLocation = incidentLocation,
            Description = description!,
            SocialMediaUrl = socialMediaUrl,
            CategoryId = request.CategoryId,
            Level = level,
            Status = CrmComplaintStatus.Received,
            InitialResponseDueAt = targets.InitialResponseDueAt,
            ResolutionDueAt = targets.ResolutionDueAt,
            IsSuspectedIncident = request.IsSuspectedIncident,
            ParentComplaintId = request.ParentComplaintId,
            CreateDateTime = nowUtc,
            CreateBy = actorUserId
        };
        _context.CrmServiceComplaints.Add(complaint);

        _context.CrmServiceComplaintEvents.Add(new CrmServiceComplaintEvent
        {
            ComplaintId = complaint.Id,
            EventType = CrmComplaintEventType.Received,
            ToValue = $"{CrmServiceComplaintLabels.Status(CrmComplaintStatus.Received)}, {CrmServiceComplaintLabels.Level(level)}",
            ActorUserId = actorUserId,
            OccurredAt = nowUtc,
            CreateDateTime = nowUtc,
            CreateBy = actorUserId
        });

        if (request.IsSuspectedIncident)
        {
            _context.CrmServiceComplaintEvents.Add(new CrmServiceComplaintEvent
            {
                ComplaintId = complaint.Id,
                EventType = CrmComplaintEventType.IncidentFlagged,
                ToValue = CrmServiceComplaintLabels.Level(CrmComplaintLevel.Red),
                Reason = incidentReason,
                ActorUserId = actorUserId,
                OccurredAt = nowUtc,
                CreateDateTime = nowUtc,
                CreateBy = actorUserId
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        // NFR-017 dan matriks audit: tanpa uraian, nama, maupun kontak pelapor.
        await _loggerService.AuditAsync(
            LogCategory,
            "ServiceComplaint.Create",
            $"Pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) dicatat: status Diterima, tingkat {CrmServiceComplaintLabels.Level(level)}, " +
            $"saluran {CrmServiceComplaintLabels.IntakeChannel(complaint.IntakeChannel)}, pelapor {CrmServiceComplaintLabels.ReporterType(complaint.ReporterType)}" +
            (complaint.IsSuspectedIncident ? ", Diduga IKP" : string.Empty) +
            (complaint.ParentComplaintId is Guid p ? $", lanjutan dari {p:D}" : string.Empty) + ".");

        // BE-CRM-113: pemberitahuan IKP dan eskalasi sesudah commit (hanya bila perlu); kegagalan diulang scheduler.
        await _alertService.NotifyAfterCommitAsync(complaint.Id, _timeProvider.GetUtcNow().UtcDateTime, cancellationToken);

        return await _queryService.GetDetailAsync(complaint.Id, cancellationToken);
    }

    /// <summary>
    /// Target pengaduan dari <paramref name="receivedAt"/> (25.1): tanggapan awal = diterima + <c>InitialResponseHours</c>
    /// (kosong untuk anonim, <c>DSN-CRM-09</c>); selesai = target tingkat dalam jam, atau akhir hari kerja ke-N WIB.
    /// Dipakai juga saat tingkat diubah (<c>BE-CRM-111</c>), selalu dari <c>ReceivedAt</c> (<c>INV-CRM-07</c>).
    /// </summary>
    public async Task<CrmComplaintTargets> CalculateTargetsAsync(
        DateTime receivedAt,
        CrmComplaintLevel level,
        CrmComplaintReporterType reporterType,
        CancellationToken cancellationToken = default)
    {
        receivedAt = CrmTime.ToUtc(receivedAt);

        var target = await _context.MstCrmComplaintLevelTargets
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Level == level && !x.IsDelete, cancellationToken)
            ?? throw new CrmConflictException("Target tingkat pengaduan belum tersedia. Hubungi pengelola master data CRM.");

        DateTime resolutionDueAt;
        if (target.ResolutionTargetUnit == CrmTargetUnit.Hours)
        {
            resolutionDueAt = receivedAt.AddHours(target.ResolutionTargetValue);
        }
        else
        {
            var result = await _workingDayCalculator.AddWorkingDaysAsync(receivedAt, target.ResolutionTargetValue, cancellationToken);
            resolutionDueAt = result.DueAtUtc;
        }

        DateTime? initialResponseDueAt = null;
        if (reporterType != CrmComplaintReporterType.Anonymous)
        {
            var hours = await _context.MstCrmSettings
                .AsNoTracking()
                .Where(x => x.SettingCode == MstCrmSetting.DefaultSettingCode && !x.IsDelete)
                .Select(x => (int?)x.InitialResponseHours)
                .FirstOrDefaultAsync(cancellationToken) ?? new MstCrmSetting().InitialResponseHours;
            initialResponseDueAt = receivedAt.AddHours(hours);
        }

        return new CrmComplaintTargets(initialResponseDueAt, resolutionDueAt);
    }

    /// <summary>Waktu diterima paling awal yang sah: pukul 00.00 WIB tujuh hari kalender sebelum hari ini (<c>VAL-37</c>).</summary>
    public static DateTime EarliestReceivedAt(DateTime nowUtc) =>
        CrmTime.WibToUtc(CrmTime.WibDate(nowUtc).AddDays(-MaxReceivedDaysBack), TimeOnly.MinValue);

    private static DateTime ValidateReceivedAt(DateTime? value, DateTime nowUtc, ErrorList errors)
    {
        if (value is null)
        {
            return nowUtc;
        }

        var receivedAt = CrmTime.ToUtc(value.Value);
        var earliest = EarliestReceivedAt(nowUtc);
        if (receivedAt < earliest || receivedAt > nowUtc + FutureTolerance)
        {
            var earliestText = CrmTime.WibDate(nowUtc).AddDays(-MaxReceivedDaysBack).ToString("d MMM yyyy", Indonesian);
            errors.Add("VAL-37", nameof(CreateCrmComplaintRequest.ReceivedAt), $"Waktu diterima harus antara {earliestText} dan sekarang.");
        }

        return receivedAt > nowUtc ? nowUtc : receivedAt;
    }

    private async Task<ReporterData> ValidateReporterAsync(
        CreateCrmComplaintRequest request,
        ErrorList errors,
        CancellationToken cancellationToken)
    {
        var name = Clean(request.ReporterName);
        var relationship = Clean(request.ReporterRelationship);
        var contact = Clean(request.ReporterContact);

        switch (request.ReporterType)
        {
            case CrmComplaintReporterType.Patient:
                if (request.PatientId is not Guid patientId || !await PatientExistsAsync(patientId, cancellationToken))
                {
                    errors.Add("VAL-33", nameof(request.PatientId), "Pilih pasien pelapor dari pencarian No. RM, NIK, atau telepon.");
                }

                // Pelapor pasien memakai kontak master pasien (CRM-DEC-065); isian pelapor tidak disimpan.
                return new ReporterData(request.PatientId, null, null, null);

            case CrmComplaintReporterType.FamilyOrVisitor:
                if (name is null || relationship is null || contact is null)
                {
                    errors.Add("VAL-34", nameof(request.ReporterName), "Isi nama, hubungan dengan pasien, dan kontak pelapor.");
                }
                else if (name.Length > ReporterNameMaxLength || relationship.Length > ReporterRelationshipMaxLength ||
                         contact.Length > ReporterContactMaxLength)
                {
                    errors.Add(
                        "VAL-34",
                        nameof(request.ReporterName),
                        $"Nama pelapor paling panjang {ReporterNameMaxLength} karakter, hubungan dan kontak masing-masing {ReporterContactMaxLength} karakter.");
                }

                if (request.PatientId is Guid relatedPatientId && !await PatientExistsAsync(relatedPatientId, cancellationToken))
                {
                    errors.Add("VAL-33", nameof(request.PatientId), "Pasien yang dimaksud tidak ditemukan. Pilih dari pencarian No. RM, NIK, atau telepon.");
                }

                return new ReporterData(request.PatientId, name, relationship, contact);

            case CrmComplaintReporterType.Anonymous:
                if (name is not null || relationship is not null || contact is not null || request.PatientId is not null)
                {
                    errors.Add("VAL-34", nameof(request.ReporterName), "Pengaduan anonim tidak boleh berisi nama atau kontak pelapor.");
                }

                return new ReporterData(null, null, null, null);

            default:
                errors.Add("VAL-ENUM", nameof(request.ReporterType), "Pilih jenis pelapor.");
                return new ReporterData(null, null, null, null);
        }
    }

    /// <summary>Pasien ada: aktif, tidak dihapus, dan tidak digabung ke rekam medis lain.</summary>
    private async Task<bool> PatientExistsAsync(Guid patientId, CancellationToken cancellationToken)
    {
        var contacts = await _patientReadService.GetContactsAsync([patientId], cancellationToken);
        return contacts.ContainsKey(patientId);
    }

    private static bool IsWebUrl(string value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private sealed record ReporterData(Guid? PatientId, string? Name, string? Relationship, string? Contact);

    /// <summary>Galat isian beserta kode <c>VAL</c>; kode respons = kode galat pertama.</summary>
    private sealed class ErrorList
    {
        private readonly List<(string Code, CrmFieldError Error)> _items = [];

        public void Add(string code, string field, string message) => _items.Add((code, new CrmFieldError(field, message)));

        public void ThrowIfAny()
        {
            if (_items.Count > 0)
            {
                throw new CrmValidationException(_items[0].Code, _items[0].Error.Message, _items.Select(x => x.Error).ToList());
            }
        }
    }
}

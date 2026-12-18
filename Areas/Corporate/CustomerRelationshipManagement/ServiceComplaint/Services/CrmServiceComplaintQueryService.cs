using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;

/// <summary>
/// Bacaan pengaduan untuk petugas CRM (<c>02-backend-architecture.md</c> 24.6): pilihan filter dan formulir,
/// daftar, ringkasan, detail, dan cari pasien pelapor.
///
/// <para>
/// <b>Tanda Terlambat dihitung saat diminta, tidak disimpan</b> (25.2), dengan aturan yang sama di filter
/// basis data (<see cref="InitialResponseLate"/>, <see cref="ResolutionLate"/>) dan di tampilan
/// (<see cref="IsInitialResponseLate"/>, <see cref="IsResolutionLate"/>).
/// </para>
/// </summary>
public sealed class CrmServiceComplaintQueryService
{
    public const int DefaultPageSize = 25;
    public const int MaxPageSize = 100;
    public const int SearchNameMinLength = 3;
    public const int SearchMaxLength = 100;

    private readonly ApplicationDbContext _context;
    private readonly CrmPatientReadService _patientReadService;
    private readonly TimeProvider _timeProvider;

    public CrmServiceComplaintQueryService(
        ApplicationDbContext context,
        CrmPatientReadService patientReadService,
        TimeProvider? timeProvider = null)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _patientReadService = patientReadService ?? throw new ArgumentNullException(nameof(patientReadService));
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    // =================================================================
    // Aturan Terlambat (25.2)
    // =================================================================

    /// <summary>Tenggat tanggapan awal ada, dan tanggapan awal belum tercatat sebelum tenggat.</summary>
    public static bool IsInitialResponseLate(DateTime? dueAt, DateTime? respondedAt, DateTime nowUtc) =>
        dueAt is DateTime due && (respondedAt is DateTime at ? at > due : nowUtc > due);

    /// <summary>Belum Selesai dan sekarang lewat target, atau Selesai sesudah target.</summary>
    public static bool IsResolutionLate(CrmComplaintStatus status, DateTime dueAt, DateTime? closedAt, DateTime nowUtc) =>
        status == CrmComplaintStatus.Closed ? closedAt > dueAt : nowUtc > dueAt;

    public static Expression<Func<CrmServiceComplaint, bool>> InitialResponseLate(DateTime nowUtc) =>
        x => x.InitialResponseDueAt != null &&
             ((x.InitialResponseAt == null && nowUtc > x.InitialResponseDueAt) ||
              (x.InitialResponseAt != null && x.InitialResponseAt > x.InitialResponseDueAt));

    public static Expression<Func<CrmServiceComplaint, bool>> ResolutionLate(DateTime nowUtc) =>
        x => (x.Status != CrmComplaintStatus.Closed && nowUtc > x.ResolutionDueAt) ||
             (x.Status == CrmComplaintStatus.Closed && x.ClosedAt > x.ResolutionDueAt);

    public static Expression<Func<CrmServiceComplaint, bool>> AnyLate(DateTime nowUtc) =>
        x => (x.InitialResponseDueAt != null &&
              ((x.InitialResponseAt == null && nowUtc > x.InitialResponseDueAt) ||
               (x.InitialResponseAt != null && x.InitialResponseAt > x.InitialResponseDueAt))) ||
             (x.Status != CrmComplaintStatus.Closed && nowUtc > x.ResolutionDueAt) ||
             (x.Status == CrmComplaintStatus.Closed && x.ClosedAt > x.ResolutionDueAt);

    // =================================================================
    // Pilihan
    // =================================================================

    public async Task<CrmComplaintFilterMetadataResponse> GetFilterMetadataAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _context.MstCrmComplaintCategories
            .AsNoTracking()
            .Where(x => !x.IsDelete)
            .OrderBy(x => x.CategoryName)
            .Select(x => new CrmComplaintCategoryOptionResponse
            {
                Id = x.Id,
                CategoryCode = x.CategoryCode,
                CategoryName = x.CategoryName,
                IsActive = x.IsActive
            })
            .ToListAsync(cancellationToken);

        return new CrmComplaintFilterMetadataResponse
        {
            Statuses = CrmServiceComplaintLabels.Options<CrmComplaintStatus>(CrmServiceComplaintLabels.Status),
            Levels = await GetLevelOptionsAsync(cancellationToken),
            Categories = categories,
            Departments = await GetActiveDepartmentsAsync(cancellationToken),
            ReporterTypes = CrmServiceComplaintLabels.Options<CrmComplaintReporterType>(CrmServiceComplaintLabels.ReporterType),
            IntakeChannels = CrmServiceComplaintLabels.Options<CrmComplaintIntakeChannel>(CrmServiceComplaintLabels.IntakeChannel),
            LateFilters = CrmServiceComplaintLabels.Options<CrmComplaintLateFilter>(CrmServiceComplaintLabels.LateFilter)
        };
    }

    public async Task<CrmComplaintFormOptionsResponse> GetFormOptionsAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _context.MstCrmComplaintCategories
            .AsNoTracking()
            .Where(x => x.IsActive && !x.IsDelete)
            .OrderBy(x => x.CategoryName)
            .Select(x => new CrmComplaintCategoryOptionResponse
            {
                Id = x.Id,
                CategoryCode = x.CategoryCode,
                CategoryName = x.CategoryName,
                IsActive = true
            })
            .ToListAsync(cancellationToken);

        var initialResponseHours = await _context.MstCrmSettings
            .AsNoTracking()
            .Where(x => x.SettingCode == MstCrmSetting.DefaultSettingCode && !x.IsDelete)
            .Select(x => (int?)x.InitialResponseHours)
            .FirstOrDefaultAsync(cancellationToken) ?? new MstCrmSetting().InitialResponseHours;

        return new CrmComplaintFormOptionsResponse
        {
            Categories = categories,
            Levels = await GetLevelOptionsAsync(cancellationToken),
            Departments = await GetActiveDepartmentsAsync(cancellationToken),
            ReporterTypes = CrmServiceComplaintLabels.Options<CrmComplaintReporterType>(CrmServiceComplaintLabels.ReporterType),
            IntakeChannels = CrmServiceComplaintLabels.Options<CrmComplaintIntakeChannel>(CrmServiceComplaintLabels.IntakeChannel),
            ResultConveyMethods = CrmServiceComplaintLabels.Options<CrmResultConveyMethod>(CrmServiceComplaintLabels.ResultConveyMethod),
            InitialResponseHours = initialResponseHours,
            EarliestReceivedAt = CrmServiceComplaintService.EarliestReceivedAt(NowUtc())
        };
    }

    /// <summary>Cari pasien pelapor (<c>CRM-DEC-068</c>): No. RM, NIK, nama, telepon, atau nomor WA; kata kunci ≥ 3 karakter.</summary>
    public async Task<PagedResult<CrmPatientSummaryResponse>> LookupPatientsAsync(
        CrmPatientSearchQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        return await _patientReadService.SearchAsync(query, cancellationToken)
            ?? throw new CrmValidationException(
                "VAL-33",
                "Ketik minimal 3 karakter No. RM, NIK, nama, atau nomor telepon.",
                [new CrmFieldError(nameof(query.Keyword), "Ketik minimal 3 karakter No. RM, NIK, nama, atau nomor telepon.")]);
    }

    // =================================================================
    // Daftar dan ringkasan
    // =================================================================

    public async Task<PagedResult<CrmComplaintListItemResponse>> ListAsync(
        CrmComplaintListQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var nowUtc = NowUtc();
        var filtered = ApplyFilters(query, nowUtc);

        return await PageListAsync(
            filtered,
            q => q.OrderByDescending(x => x.ReceivedAt).ThenByDescending(x => x.ComplaintNumber),
            query,
            nowUtc,
            cancellationToken);
    }

    /// <summary>
    /// Daftar Diduga IKP untuk pemegang <c>ReceiveSuspectedIncident</c> (<c>CRM-DEC-061</c>, <c>074</c>): tanpa identitas
    /// pelapor; pencarian hanya nomor pengaduan.
    /// </summary>
    public Task<PagedResult<CrmIncidentListItemResponse>> ListSuspectedIncidentsAsync(
        CrmComplaintListQuery query,
        CancellationToken cancellationToken = default) =>
        ListIncidentsAsync(query, x => x.IsSuspectedIncident, cancellationToken);

    /// <summary>
    /// Daftar pengaduan Merah untuk pemegang <c>ReceiveEscalation</c> (<c>G-03</c>), tanpa identitas pelapor. Tingkat
    /// yang dieskalasi dibaca dari master <c>EscalateToManagement</c> (bawaan: hanya Merah), sama dengan pemberitahuannya.
    /// </summary>
    public async Task<PagedResult<CrmIncidentListItemResponse>> ListEscalationsAsync(
        CrmComplaintListQuery query,
        CancellationToken cancellationToken = default)
    {
        var levels = await _context.MstCrmComplaintLevelTargets
            .AsNoTracking()
            .Where(x => x.EscalateToManagement && !x.IsDelete)
            .Select(x => x.Level)
            .ToListAsync(cancellationToken);
        return await ListIncidentsAsync(query, x => levels.Contains(x.Level), cancellationToken);
    }

    /// <summary>
    /// Daftar pengawasan untuk pemegang <c>Supervise</c> (<c>G-03</c>, <c>CRM-DEC-074</c>): pengaduan Terlambat (jenis apa
    /// pun) dan Diduga IKP tanpa penerima. Tanpa penerima lebih dulu, lalu target selesai paling awal.
    /// </summary>
    public async Task<PagedResult<CrmComplaintListItemResponse>> ListSupervisionAsync(
        CrmComplaintListQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var nowUtc = NowUtc();
        var filtered = ApplyFilters(query, nowUtc).Where(SupervisionMatch(nowUtc));

        return await PageListAsync(
            filtered,
            q => q.OrderByDescending(x => x.IsSuspectedIncident && x.IncidentRecipientMissing)
                .ThenBy(x => x.ResolutionDueAt)
                .ThenBy(x => x.ComplaintNumber),
            query,
            nowUtc,
            cancellationToken);
    }

    /// <summary>Terlambat menurut 25.2, atau Diduga IKP yang belum punya penerima.</summary>
    public static Expression<Func<CrmServiceComplaint, bool>> SupervisionMatch(DateTime nowUtc) =>
        x => (x.IsSuspectedIncident && x.IncidentRecipientMissing) ||
             (x.InitialResponseDueAt != null &&
              ((x.InitialResponseAt == null && nowUtc > x.InitialResponseDueAt) ||
               (x.InitialResponseAt != null && x.InitialResponseAt > x.InitialResponseDueAt))) ||
             (x.Status != CrmComplaintStatus.Closed && nowUtc > x.ResolutionDueAt) ||
             (x.Status == CrmComplaintStatus.Closed && x.ClosedAt > x.ResolutionDueAt);

    private async Task<PagedResult<CrmComplaintListItemResponse>> PageListAsync(
        IQueryable<CrmServiceComplaint> filtered,
        Func<IQueryable<CrmServiceComplaint>, IOrderedQueryable<CrmServiceComplaint>> order,
        CrmComplaintListQuery query,
        DateTime nowUtc,
        CancellationToken cancellationToken)
    {
        var (pageNumber, pageSize) = Paging(query);
        var totalData = await filtered.CountAsync(cancellationToken);

        var rows = await order(filtered)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new ListRow(
                x.Id,
                x.ComplaintNumber,
                x.ReceivedAt,
                x.ReporterType,
                x.PatientId,
                x.ReporterName,
                x.CategoryId,
                x.Level,
                x.Status,
                x.ResponsibleDepartmentId,
                x.InitialResponseDueAt,
                x.InitialResponseAt,
                x.ResolutionDueAt,
                x.ClosedAt,
                x.IsSuspectedIncident,
                x.IncidentRecipientMissing,
                _context.CrmServiceComplaints.Any(c => c.ParentComplaintId == x.Id && !c.IsDelete),
                x.RowVersion))
            .ToListAsync(cancellationToken);

        var lookups = await LoadLookupsAsync(rows, cancellationToken);
        return Page(rows.Select(x => MapListItem(x, lookups, nowUtc)).ToList(), pageNumber, pageSize, totalData);
    }

    /// <summary>
    /// Daftar tanpa identitas pelapor: nama pelapor dan pasien tidak dibaca sama sekali, dan pencarian nama
    /// dimatikan agar identitas tidak dapat ditebak lewat hasil cari.
    /// </summary>
    private async Task<PagedResult<CrmIncidentListItemResponse>> ListIncidentsAsync(
        CrmComplaintListQuery query,
        Expression<Func<CrmServiceComplaint, bool>> scope,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        var nowUtc = NowUtc();
        var filtered = ApplyFilters(query, nowUtc, searchReporter: false).Where(scope);
        var (pageNumber, pageSize) = Paging(query);
        var totalData = await filtered.CountAsync(cancellationToken);

        var rows = await filtered
            .OrderByDescending(x => x.ReceivedAt)
            .ThenByDescending(x => x.ComplaintNumber)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new
            {
                x.Id,
                x.ComplaintNumber,
                x.ReceivedAt,
                x.ReporterType,
                x.CategoryId,
                x.Level,
                x.Status,
                x.ResponsibleDepartmentId,
                x.InitialResponseDueAt,
                x.InitialResponseAt,
                x.ResolutionDueAt,
                x.ClosedAt,
                x.IsSuspectedIncident,
                x.IncidentRecipientMissing,
                HasFollowUpComplaint = _context.CrmServiceComplaints.Any(c => c.ParentComplaintId == x.Id && !c.IsDelete),
                x.RowVersion,
                x.Description,
                x.IncidentAt,
                x.IncidentReportReference
            })
            .ToListAsync(cancellationToken);

        var listRows = rows
            .Select(x => new ListRow(
                x.Id, x.ComplaintNumber, x.ReceivedAt, x.ReporterType, null, null, x.CategoryId, x.Level, x.Status,
                x.ResponsibleDepartmentId, x.InitialResponseDueAt, x.InitialResponseAt, x.ResolutionDueAt, x.ClosedAt,
                x.IsSuspectedIncident, x.IncidentRecipientMissing, x.HasFollowUpComplaint, x.RowVersion))
            .ToList();
        var lookups = await LoadLookupsAsync(listRows, cancellationToken);

        var items = rows.Zip(listRows, (raw, row) =>
        {
            var item = MapListItem(row, lookups, nowUtc);
            return new CrmIncidentListItemResponse
            {
                Id = item.Id,
                ComplaintNumber = item.ComplaintNumber,
                ReceivedAt = item.ReceivedAt,
                ReporterType = item.ReporterType,
                CategoryId = item.CategoryId,
                CategoryName = item.CategoryName,
                Level = item.Level,
                LevelName = item.LevelName,
                LevelColorHex = item.LevelColorHex,
                Status = item.Status,
                DepartmentId = item.DepartmentId,
                DepartmentName = item.DepartmentName,
                InitialResponseDueAt = item.InitialResponseDueAt,
                ResolutionDueAt = item.ResolutionDueAt,
                IsInitialResponseLate = item.IsInitialResponseLate,
                IsResolutionLate = item.IsResolutionLate,
                IsSuspectedIncident = item.IsSuspectedIncident,
                IncidentRecipientMissing = item.IncidentRecipientMissing,
                HasFollowUpComplaint = item.HasFollowUpComplaint,
                Description = raw.Description,
                IncidentAt = raw.IncidentAt,
                IncidentReportReference = raw.IncidentReportReference,
                RowVersion = item.RowVersion
            };
        }).ToList();

        return Page(items, pageNumber, pageSize, totalData);
    }

    private static (int PageNumber, int PageSize) Paging(CrmComplaintListQuery query) =>
        (Math.Max(query.PageNumber, 1), Math.Clamp(query.PageSize <= 0 ? DefaultPageSize : query.PageSize, 1, MaxPageSize));

    private static PagedResult<TItem> Page<TItem>(List<TItem> items, int pageNumber, int pageSize, int totalData) =>
        new()
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = totalData,
            TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
            Items = items
        };

    public async Task<CrmComplaintSummaryResponse> GetSummaryAsync(
        CrmComplaintListQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        var nowUtc = NowUtc();
        var filtered = ApplyFilters(query, nowUtc);

        var byStatus = await filtered
            .GroupBy(x => x.Status)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var byLevel = await filtered
            .GroupBy(x => x.Level)
            .Select(g => new { g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);
        var levelNames = await LoadLevelTargetsAsync(cancellationToken);

        return new CrmComplaintSummaryResponse
        {
            Total = byStatus.Sum(x => x.Count),
            ByStatus = Enum.GetValues<CrmComplaintStatus>()
                .Select(s => new CrmComplaintCountResponse<CrmComplaintStatus>
                {
                    Key = s,
                    Label = CrmServiceComplaintLabels.Status(s),
                    Count = byStatus.FirstOrDefault(x => x.Key == s)?.Count ?? 0
                })
                .ToList(),
            ByLevel = Enum.GetValues<CrmComplaintLevel>()
                .Select(l => new CrmComplaintCountResponse<CrmComplaintLevel>
                {
                    Key = l,
                    Label = levelNames.TryGetValue(l, out var t) ? t.DisplayName : CrmServiceComplaintLabels.Level(l),
                    Count = byLevel.FirstOrDefault(x => x.Key == l)?.Count ?? 0
                })
                .ToList(),
            InitialResponseLateCount = await filtered.CountAsync(InitialResponseLate(nowUtc), cancellationToken),
            ResolutionLateCount = await filtered.CountAsync(ResolutionLate(nowUtc), cancellationToken),
            AnyLateCount = await filtered.CountAsync(AnyLate(nowUtc), cancellationToken),
            SuspectedIncidentCount = await filtered.CountAsync(x => x.IsSuspectedIncident, cancellationToken)
        };
    }

    private IQueryable<CrmServiceComplaint> ApplyFilters(CrmComplaintListQuery query, DateTime nowUtc, bool searchReporter = true)
    {
        if (query.ReceivedFrom is DateOnly from && query.ReceivedTo is DateOnly to && from > to)
        {
            throw new CrmValidationException(
                "VAL-63",
                "Tanggal awal harus sebelum atau sama dengan tanggal akhir.",
                [new CrmFieldError(nameof(query.ReceivedFrom), "Tanggal awal harus sebelum atau sama dengan tanggal akhir.")]);
        }

        var search = query.Search?.Trim();
        if (search is { Length: > SearchMaxLength })
        {
            throw new CrmValidationException(
                "VAL-35",
                $"Kata pencarian paling panjang {SearchMaxLength} karakter.",
                [new CrmFieldError(nameof(query.Search), $"Kata pencarian paling panjang {SearchMaxLength} karakter.")]);
        }

        var complaints = _context.CrmServiceComplaints.AsNoTracking().Where(x => !x.IsDelete);

        if (query.Status is { Count: > 0 } statuses)
        {
            complaints = complaints.Where(x => statuses.Contains(x.Status));
        }

        if (query.Level is { Count: > 0 } levels)
        {
            complaints = complaints.Where(x => levels.Contains(x.Level));
        }

        if (query.CategoryId is Guid categoryId)
        {
            complaints = complaints.Where(x => x.CategoryId == categoryId);
        }

        if (query.DepartmentId is Guid departmentId)
        {
            complaints = complaints.Where(x => x.ResponsibleDepartmentId == departmentId);
        }

        if (query.ReporterType is CrmComplaintReporterType reporterType)
        {
            complaints = complaints.Where(x => x.ReporterType == reporterType);
        }

        if (query.IsSuspectedIncident is bool suspected)
        {
            complaints = complaints.Where(x => x.IsSuspectedIncident == suspected);
        }

        complaints = query.IsLate switch
        {
            CrmComplaintLateFilter.InitialResponse => complaints.Where(InitialResponseLate(nowUtc)),
            CrmComplaintLateFilter.Resolution => complaints.Where(ResolutionLate(nowUtc)),
            CrmComplaintLateFilter.Any => complaints.Where(AnyLate(nowUtc)),
            _ => complaints
        };

        if (query.ReceivedFrom is DateOnly fromDate)
        {
            var fromUtc = CrmTime.WibToUtc(fromDate, TimeOnly.MinValue);
            complaints = complaints.Where(x => x.ReceivedAt >= fromUtc);
        }

        if (query.ReceivedTo is DateOnly toDate)
        {
            var toExclusiveUtc = CrmTime.WibToUtc(toDate.AddDays(1), TimeOnly.MinValue);
            complaints = complaints.Where(x => x.ReceivedAt < toExclusiveUtc);
        }

        if (query.HasFollowUpComplaint is bool hasFollowUp)
        {
            complaints = complaints.Where(x =>
                _context.CrmServiceComplaints.Any(c => c.ParentComplaintId == x.Id && !c.IsDelete) == hasFollowUp);
        }

        if (!string.IsNullOrEmpty(search))
        {
            var lowered = search.ToLower();
            if (searchReporter && search.Length >= SearchNameMinLength)
            {
                complaints = complaints.Where(x =>
                    x.ComplaintNumber.ToLower().Contains(lowered) ||
                    (x.ReporterName != null && x.ReporterName.ToLower().Contains(lowered)) ||
                    (x.PatientId != null && _context.MstPatients.Any(p => p.Id == x.PatientId && p.FullName.ToLower().Contains(lowered))));
            }
            else
            {
                complaints = complaints.Where(x => x.ComplaintNumber.ToLower().Contains(lowered));
            }
        }

        return complaints;
    }

    // =================================================================
    // Detail
    // =================================================================

    public async Task<CrmComplaintDetailResponse> GetDetailAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var nowUtc = NowUtc();
        var complaint = await _context.CrmServiceComplaints
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
            ?? throw new CrmNotFoundException("Pengaduan tidak ditemukan.");

        var linkedIds = new[] { complaint.ParentComplaintId, complaint.DuplicateOfComplaintId }
            .Where(x => x is not null)
            .Select(x => x!.Value)
            .ToList();
        var links = await _context.CrmServiceComplaints
            .AsNoTracking()
            .Where(x => !x.IsDelete && (linkedIds.Contains(x.Id) || x.ParentComplaintId == complaint.Id))
            .Select(x => new { x.Id, x.ParentComplaintId, Link = new CrmComplaintLinkResponse
            {
                Id = x.Id,
                ComplaintNumber = x.ComplaintNumber,
                Status = x.Status,
                ReceivedAt = x.ReceivedAt
            } })
            .ToListAsync(cancellationToken);

        var answers = await _context.CrmServiceComplaintResponses
            .AsNoTracking()
            .Where(x => x.ComplaintId == complaint.Id && !x.IsDelete)
            .OrderBy(x => x.RespondedAt)
            .ToListAsync(cancellationToken);

        var events = await _context.CrmServiceComplaintEvents
            .AsNoTracking()
            .Where(x => x.ComplaintId == complaint.Id && !x.IsDelete)
            .OrderBy(x => x.OccurredAt)
            .ThenBy(x => x.EventType)
            .ToListAsync(cancellationToken);

        var userIds = events.Where(x => x.ActorUserId is not null).Select(x => x.ActorUserId!.Value)
            .Concat(answers.Select(x => x.RespondedByUserId))
            .Concat(complaint.ClosedByUserId is Guid closedBy ? new[] { closedBy } : Array.Empty<Guid>())
            .Distinct()
            .ToList();
        var userNames = await _context.Users
            .AsNoTracking()
            .Where(x => userIds.Contains(x.Id))
            .Select(x => new { x.Id, x.DisplayName })
            .ToDictionaryAsync(x => x.Id, x => x.DisplayName, cancellationToken);

        var row = new ListRow(
            complaint.Id, complaint.ComplaintNumber, complaint.ReceivedAt, complaint.ReporterType, complaint.PatientId,
            complaint.ReporterName, complaint.CategoryId, complaint.Level, complaint.Status, complaint.ResponsibleDepartmentId,
            complaint.InitialResponseDueAt, complaint.InitialResponseAt, complaint.ResolutionDueAt, complaint.ClosedAt,
            complaint.IsSuspectedIncident, complaint.IncidentRecipientMissing, false, complaint.RowVersion);
        var lookups = await LoadLookupsAsync([row], cancellationToken, answers.Select(x => x.DepartmentId));
        var followUps = links.Where(x => x.ParentComplaintId == complaint.Id).Select(x => x.Link).OrderBy(x => x.ReceivedAt).ToList();
        var item = MapListItem(row with { HasFollowUpComplaint = followUps.Count > 0 }, lookups, nowUtc);

        return new CrmComplaintDetailResponse
        {
            Id = complaint.Id,
            ComplaintNumber = complaint.ComplaintNumber,
            ReceivedAt = complaint.ReceivedAt,
            IntakeChannel = complaint.IntakeChannel,
            ReporterType = complaint.ReporterType,
            ReporterDisplay = item.ReporterDisplay,
            PatientSummary = complaint.PatientId is Guid patientId
                ? await _patientReadService.GetSummaryAsync(patientId, cancellationToken)
                : null,
            ReporterName = complaint.ReporterName,
            ReporterRelationship = complaint.ReporterRelationship,
            ReporterContact = complaint.ReporterContact,
            IncidentAt = complaint.IncidentAt,
            IncidentLocation = complaint.IncidentLocation,
            Description = complaint.Description,
            SocialMediaUrl = complaint.SocialMediaUrl,
            CategoryId = complaint.CategoryId,
            CategoryName = item.CategoryName,
            Level = complaint.Level,
            LevelName = item.LevelName,
            LevelColorHex = item.LevelColorHex,
            Status = complaint.Status,
            ClosureType = complaint.ClosureType,
            DepartmentId = complaint.ResponsibleDepartmentId,
            DepartmentName = item.DepartmentName,
            InitialResponseDueAt = complaint.InitialResponseDueAt,
            InitialResponseAt = complaint.InitialResponseAt,
            InitialResponseNote = complaint.InitialResponseNote,
            ResolutionDueAt = complaint.ResolutionDueAt,
            IsInitialResponseLate = item.IsInitialResponseLate,
            IsResolutionLate = item.IsResolutionLate,
            IsSuspectedIncident = complaint.IsSuspectedIncident,
            IncidentRecipientMissing = complaint.IncidentRecipientMissing,
            IncidentReportReference = complaint.IncidentReportReference,
            ResultConveyedAt = complaint.ResultConveyedAt,
            ResultConveyedMethod = complaint.ResultConveyedMethod,
            ResultConveyedNote = complaint.ResultConveyedNote,
            AnonymousClosureNote = complaint.AnonymousClosureNote,
            ClosedAt = complaint.ClosedAt,
            ClosedByName = complaint.ClosedByUserId is Guid closer ? userNames.GetValueOrDefault(closer) : null,
            ParentComplaint = links.FirstOrDefault(x => x.Id == complaint.ParentComplaintId)?.Link,
            DuplicateOfComplaint = links.FirstOrDefault(x => x.Id == complaint.DuplicateOfComplaintId)?.Link,
            FollowUpComplaints = followUps,
            HasFollowUpComplaint = followUps.Count > 0,
            UnitAnswers = answers.Select(x => new CrmComplaintUnitAnswerResponse
            {
                Id = x.Id,
                DepartmentId = x.DepartmentId,
                DepartmentName = lookups.Departments.GetValueOrDefault(x.DepartmentId),
                Cause = x.Cause,
                ActionTaken = x.ActionTaken,
                Resolution = x.Resolution,
                RespondedByName = userNames.GetValueOrDefault(x.RespondedByUserId),
                RespondedAt = x.RespondedAt,
                ReviewOutcome = x.ReviewOutcome,
                ReturnReason = x.ReturnReason,
                ReviewedAt = x.ReviewedAt
            }).ToList(),
            Events = events.Select(x => new CrmComplaintEventItemResponse
            {
                Id = x.Id,
                EventType = x.EventType,
                EventLabel = CrmServiceComplaintLabels.Event(x.EventType),
                FromValue = x.FromValue,
                ToValue = x.ToValue,
                Reason = x.Reason,
                PreviousContent = x.PreviousContent,
                RecipientCount = x.RecipientCount,
                ActorName = x.ActorUserId is Guid actor ? userNames.GetValueOrDefault(actor) : null,
                OccurredAt = x.OccurredAt
            }).ToList(),
            RowVersion = complaint.RowVersion
        };
    }

    // =================================================================
    // Bantuan
    // =================================================================

    private DateTime NowUtc() => _timeProvider.GetUtcNow().UtcDateTime;

    private async Task<Dictionary<CrmComplaintLevel, MstCrmComplaintLevelTarget>> LoadLevelTargetsAsync(CancellationToken cancellationToken) =>
        await _context.MstCrmComplaintLevelTargets
            .AsNoTracking()
            .Where(x => !x.IsDelete)
            .ToDictionaryAsync(x => x.Level, cancellationToken);

    private async Task<List<CrmComplaintLevelOptionResponse>> GetLevelOptionsAsync(CancellationToken cancellationToken)
    {
        var targets = await LoadLevelTargetsAsync(cancellationToken);
        return targets.Values
            .OrderBy(x => x.Level)
            .Select(x => new CrmComplaintLevelOptionResponse
            {
                Value = x.Level,
                Label = x.DisplayName,
                ColorHex = x.ColorHex,
                ResolutionTargetValue = x.ResolutionTargetValue,
                ResolutionTargetUnit = x.ResolutionTargetUnit,
                ResolutionTargetLabel = CrmServiceComplaintLabels.Target(x.ResolutionTargetValue, x.ResolutionTargetUnit)
            })
            .ToList();
    }

    private Task<List<CrmDepartmentOptionResponse>> GetActiveDepartmentsAsync(CancellationToken cancellationToken) =>
        _context.MstDepartments
            .AsNoTracking()
            .Where(x => x.IsActive && !x.IsDelete)
            .OrderBy(x => x.DepartmentName)
            .Select(x => new CrmDepartmentOptionResponse
            {
                Id = x.Id,
                DepartmentCode = x.DepartmentCode,
                DepartmentName = x.DepartmentName
            })
            .ToListAsync(cancellationToken);

    private async Task<Lookups> LoadLookupsAsync(
        IReadOnlyCollection<ListRow> rows,
        CancellationToken cancellationToken,
        IEnumerable<Guid>? extraDepartmentIds = null)
    {
        var categoryIds = rows.Select(x => x.CategoryId).Distinct().ToList();
        var departmentIds = rows.Where(x => x.DepartmentId is not null).Select(x => x.DepartmentId!.Value)
            .Concat(extraDepartmentIds ?? [])
            .Distinct()
            .ToList();
        var patientIds = rows.Where(x => x.ReporterType == CrmComplaintReporterType.Patient && x.PatientId is not null)
            .Select(x => x.PatientId!.Value)
            .Distinct()
            .ToList();

        var categories = await _context.MstCrmComplaintCategories
            .AsNoTracking()
            .Where(x => categoryIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.CategoryName, cancellationToken);
        var departments = await _context.MstDepartments
            .AsNoTracking()
            .Where(x => departmentIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.DepartmentName, cancellationToken);
        var patients = await _context.MstPatients
            .AsNoTracking()
            .Where(x => patientIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.FullName, cancellationToken);

        return new Lookups(categories, departments, patients, await LoadLevelTargetsAsync(cancellationToken));
    }

    private static CrmComplaintListItemResponse MapListItem(ListRow x, Lookups lookups, DateTime nowUtc)
    {
        lookups.Levels.TryGetValue(x.Level, out var level);
        return new CrmComplaintListItemResponse
        {
            Id = x.Id,
            ComplaintNumber = x.ComplaintNumber,
            ReceivedAt = x.ReceivedAt,
            ReporterType = x.ReporterType,
            ReporterDisplay = x.ReporterType switch
            {
                CrmComplaintReporterType.Patient when x.PatientId is Guid p => lookups.Patients.GetValueOrDefault(p) ?? "Pasien",
                CrmComplaintReporterType.FamilyOrVisitor => x.ReporterName ?? string.Empty,
                _ => CrmServiceComplaintLabels.AnonymousReporter
            },
            CategoryId = x.CategoryId,
            CategoryName = lookups.Categories.GetValueOrDefault(x.CategoryId) ?? string.Empty,
            Level = x.Level,
            LevelName = level?.DisplayName ?? CrmServiceComplaintLabels.Level(x.Level),
            LevelColorHex = level?.ColorHex ?? string.Empty,
            Status = x.Status,
            DepartmentId = x.DepartmentId,
            DepartmentName = x.DepartmentId is Guid d ? lookups.Departments.GetValueOrDefault(d) : null,
            InitialResponseDueAt = x.InitialResponseDueAt,
            ResolutionDueAt = x.ResolutionDueAt,
            IsInitialResponseLate = IsInitialResponseLate(x.InitialResponseDueAt, x.InitialResponseAt, nowUtc),
            IsResolutionLate = IsResolutionLate(x.Status, x.ResolutionDueAt, x.ClosedAt, nowUtc),
            IsSuspectedIncident = x.IsSuspectedIncident,
            IncidentRecipientMissing = x.IncidentRecipientMissing,
            HasFollowUpComplaint = x.HasFollowUpComplaint,
            RowVersion = x.RowVersion
        };
    }

    private sealed record ListRow(
        Guid Id,
        string ComplaintNumber,
        DateTime ReceivedAt,
        CrmComplaintReporterType ReporterType,
        Guid? PatientId,
        string? ReporterName,
        Guid CategoryId,
        CrmComplaintLevel Level,
        CrmComplaintStatus Status,
        Guid? DepartmentId,
        DateTime? InitialResponseDueAt,
        DateTime? InitialResponseAt,
        DateTime ResolutionDueAt,
        DateTime? ClosedAt,
        bool IsSuspectedIncident,
        bool IncidentRecipientMissing,
        bool HasFollowUpComplaint,
        Guid RowVersion);

    private sealed record Lookups(
        Dictionary<Guid, string> Categories,
        Dictionary<Guid, string> Departments,
        Dictionary<Guid, string> Patients,
        Dictionary<CrmComplaintLevel, MstCrmComplaintLevelTarget> Levels);
}

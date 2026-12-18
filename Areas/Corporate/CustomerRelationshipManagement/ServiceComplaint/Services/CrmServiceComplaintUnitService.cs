using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;

/// <summary>
/// Kotak masuk dan jawaban unit (<c>BE-CRM-112</c>, <c>CRM-DEC-060</c>, <c>02-backend-architecture.md</c> 25.3).
///
/// <para>
/// <b>Unit = departemen</b> (<c>DSN-CRM-07</c>). Pengguna hanya melihat pengaduan berstatus Diteruskan, Dijawab, atau
/// Selesai yang <c>ResponsibleDepartmentId</c>-nya termasuk departemen tempat ia memegang
/// <c>CrmServiceComplaintUnit : Read</c>, dan hanya menjawab di departemen tempat ia memegang <c>Respond</c>.
/// Pengaduan di luar cakupan dijawab <b>404</b>, bukan 403, agar keberadaannya tidak terbuka (<c>AC-P6-07</c>).
/// Superadmin melihat semuanya. Pengguna dengan beberapa penempatan melihat gabungan departemennya.
/// </para>
/// <para>
/// Unit tidak menerima identitas maupun kontak pelapor, linimasa koordinasi CRM, atau jawaban departemen lain
/// sebelum pengaduan dialihkan.
/// </para>
/// </summary>
public sealed class CrmServiceComplaintUnitService
{
    public const string PermissionResource = "CrmServiceComplaintUnit";
    public const string ReadAction = "Read";
    public const string RespondAction = "Respond";

    public const int AnswerMinLength = 10;
    public const int AnswerMaxLength = 2000;

    public const string NotFoundMessage = "Pengaduan tidak ditemukan.";
    public const string NotAwaitingAnswerMessage = "Pengaduan ini sedang ditinjau CRM dan belum dapat dijawab ulang.";

    private const string LogCategory = "Corporate.CustomerRelationshipManagement.ServiceComplaint";

    /// <summary>Status yang pernah melewati unit (25.3). Diterima belum punya unit.</summary>
    private static readonly CrmComplaintStatus[] VisibleStatuses =
    [
        CrmComplaintStatus.Forwarded,
        CrmComplaintStatus.Answered,
        CrmComplaintStatus.Closed
    ];

    private readonly ApplicationDbContext _context;
    private readonly CrmDepartmentScopeService _departmentScopeService;
    private readonly LoggerService _loggerService;
    private readonly TimeProvider _timeProvider;

    public CrmServiceComplaintUnitService(
        ApplicationDbContext context,
        CrmDepartmentScopeService departmentScopeService,
        LoggerService loggerService,
        TimeProvider? timeProvider = null)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _departmentScopeService = departmentScopeService ?? throw new ArgumentNullException(nameof(departmentScopeService));
        _loggerService = loggerService ?? throw new ArgumentNullException(nameof(loggerService));
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    // =================================================================
    // Daftar
    // =================================================================

    /// <summary>Kotak masuk: yang menunggu jawaban lebih dulu, lalu target selesai terdekat.</summary>
    public async Task<PagedResult<CrmUnitComplaintListItemResponse>> ListAsync(
        CrmUnitComplaintListQuery query,
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(user);

        var nowUtc = NowUtc();
        var pageSize = Math.Clamp(query.PageSize <= 0 ? CrmServiceComplaintQueryService.DefaultPageSize : query.PageSize, 1,
            CrmServiceComplaintQueryService.MaxPageSize);
        var pageNumber = Math.Max(query.PageNumber, 1);

        var scope = await ScopeAsync(user, ReadAction, nowUtc, cancellationToken);
        if (scope.IsEmpty)
        {
            return new PagedResult<CrmUnitComplaintListItemResponse> { PageNumber = pageNumber, PageSize = pageSize };
        }

        var complaints = Scoped(_context.CrmServiceComplaints.AsNoTracking(), scope);

        if (query.Status is { Count: > 0 } statuses)
        {
            complaints = complaints.Where(x => statuses.Contains(x.Status));
        }

        if (query.Level is { Count: > 0 } levels)
        {
            complaints = complaints.Where(x => levels.Contains(x.Level));
        }

        var totalData = await complaints.CountAsync(cancellationToken);

        var rows = await complaints
            .OrderBy(x => x.Status == CrmComplaintStatus.Forwarded ? 0 : 1)
            .ThenBy(x => x.ResolutionDueAt)
            .ThenBy(x => x.ComplaintNumber)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new
            {
                x.Id,
                x.ComplaintNumber,
                x.ReceivedAt,
                x.CategoryId,
                x.Level,
                x.Status,
                DepartmentId = x.ResponsibleDepartmentId!.Value,
                x.ResolutionDueAt,
                x.ClosedAt,
                LatestAnswerReview = _context.CrmServiceComplaintResponses
                    .Where(r => r.ComplaintId == x.Id && !r.IsDelete && r.DepartmentId == x.ResponsibleDepartmentId)
                    .OrderByDescending(r => r.RespondedAt)
                    .ThenByDescending(r => r.CreateDateTime)
                    .Select(r => (CrmComplaintResponseReview?)r.ReviewOutcome)
                    .FirstOrDefault(),
                x.RowVersion
            })
            .ToListAsync(cancellationToken);

        var lookups = await LoadLookupsAsync(
            rows.Select(x => x.CategoryId), rows.Select(x => x.DepartmentId), cancellationToken);

        return new PagedResult<CrmUnitComplaintListItemResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = totalData,
            TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
            Items = rows.Select(x =>
            {
                lookups.Levels.TryGetValue(x.Level, out var level);
                return new CrmUnitComplaintListItemResponse
                {
                    Id = x.Id,
                    ComplaintNumber = x.ComplaintNumber,
                    ReceivedAt = x.ReceivedAt,
                    CategoryId = x.CategoryId,
                    CategoryName = lookups.Categories.GetValueOrDefault(x.CategoryId) ?? string.Empty,
                    Level = x.Level,
                    LevelName = level.Name ?? CrmServiceComplaintLabels.Level(x.Level),
                    LevelColorHex = level.ColorHex ?? string.Empty,
                    Status = x.Status,
                    DepartmentId = x.DepartmentId,
                    DepartmentName = lookups.Departments.GetValueOrDefault(x.DepartmentId),
                    ResolutionDueAt = x.ResolutionDueAt,
                    IsResolutionLate = CrmServiceComplaintQueryService.IsResolutionLate(x.Status, x.ResolutionDueAt, x.ClosedAt, nowUtc),
                    LatestAnswerReview = x.LatestAnswerReview,
                    IsAwaitingAnswer = x.Status == CrmComplaintStatus.Forwarded,
                    RowVersion = x.RowVersion
                };
            }).ToList()
        };
    }

    // =================================================================
    // Detail
    // =================================================================

    /// <summary>Detail untuk unit; 404 bila pengaduan tidak ada atau di luar departemen pengguna.</summary>
    public async Task<CrmUnitComplaintDetailResponse> GetDetailAsync(
        Guid id,
        ClaimsPrincipal user,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        var nowUtc = NowUtc();
        var scope = await ScopeAsync(user, ReadAction, nowUtc, cancellationToken);
        var complaint = scope.IsEmpty
            ? null
            : await Scoped(_context.CrmServiceComplaints.AsNoTracking(), scope)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (complaint is null)
        {
            throw new CrmNotFoundException(NotFoundMessage);
        }

        var departmentId = complaint.ResponsibleDepartmentId!.Value;
        var canRespond = complaint.Status == CrmComplaintStatus.Forwarded &&
                         (await ScopeAsync(user, RespondAction, nowUtc, cancellationToken)).Includes(departmentId);

        // Hanya jawaban departemen penanggung jawab saat ini: jawaban unit lain sebelum dialihkan tidak dibuka.
        var answers = await _context.CrmServiceComplaintResponses
            .AsNoTracking()
            .Where(x => x.ComplaintId == complaint.Id && !x.IsDelete && x.DepartmentId == departmentId)
            .OrderBy(x => x.RespondedAt)
            .ThenBy(x => x.CreateDateTime)
            .ToListAsync(cancellationToken);

        var userIds = answers.Select(x => x.RespondedByUserId).Distinct().ToList();
        var userNames = await _context.Users
            .AsNoTracking()
            .Where(x => userIds.Contains(x.Id))
            .Select(x => new { x.Id, x.DisplayName })
            .ToDictionaryAsync(x => x.Id, x => x.DisplayName, cancellationToken);

        var lookups = await LoadLookupsAsync([complaint.CategoryId], [departmentId], cancellationToken);
        lookups.Levels.TryGetValue(complaint.Level, out var level);

        return new CrmUnitComplaintDetailResponse
        {
            Id = complaint.Id,
            ComplaintNumber = complaint.ComplaintNumber,
            ReceivedAt = complaint.ReceivedAt,
            ReporterType = complaint.ReporterType,
            IncidentAt = complaint.IncidentAt,
            IncidentLocation = complaint.IncidentLocation,
            Description = complaint.Description,
            CategoryId = complaint.CategoryId,
            CategoryName = lookups.Categories.GetValueOrDefault(complaint.CategoryId) ?? string.Empty,
            Level = complaint.Level,
            LevelName = level.Name ?? CrmServiceComplaintLabels.Level(complaint.Level),
            LevelColorHex = level.ColorHex ?? string.Empty,
            Status = complaint.Status,
            DepartmentId = departmentId,
            DepartmentName = lookups.Departments.GetValueOrDefault(departmentId),
            ResolutionDueAt = complaint.ResolutionDueAt,
            IsResolutionLate = CrmServiceComplaintQueryService.IsResolutionLate(
                complaint.Status, complaint.ResolutionDueAt, complaint.ClosedAt, nowUtc),
            ClosedAt = complaint.ClosedAt,
            CanRespond = canRespond,
            Answers = answers.Select(x => new CrmUnitComplaintAnswerResponse
            {
                Id = x.Id,
                Cause = x.Cause,
                ActionTaken = x.ActionTaken,
                Resolution = x.Resolution,
                RespondedByName = userNames.GetValueOrDefault(x.RespondedByUserId),
                RespondedAt = x.RespondedAt,
                ReviewOutcome = x.ReviewOutcome,
                ReturnReason = x.ReturnReason,
                ReviewedAt = x.ReviewedAt
            }).ToList(),
            RowVersion = complaint.RowVersion
        };
    }

    // =================================================================
    // Jawab
    // =================================================================

    /// <summary>
    /// Kirim jawaban unit (<c>VAL-65</c>, state <c>v3</c>: Diteruskan → Dijawab). Urutan penjaga: 404 di luar
    /// departemen pengguna (<c>Respond</c>), 409 Selesai (<c>VAL-42</c>), 409 versi berbeda (<c>VAL-17</c>),
    /// 409 bukan Diteruskan (<c>VAL-65</c>), lalu 400 isian. Jawaban baru berstatus Menunggu tinjauan CRM;
    /// jawaban yang dikembalikan tetap tersimpan.
    /// </summary>
    public async Task<CrmUnitComplaintDetailResponse> SubmitResponseAsync(
        Guid id,
        SubmitCrmUnitResponseRequest request,
        ClaimsPrincipal user,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(user);

        var nowUtc = NowUtc();
        var scope = await ScopeAsync(user, RespondAction, nowUtc, cancellationToken);
        var complaint = scope.IsEmpty
            ? null
            : await Scoped(_context.CrmServiceComplaints, scope).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (complaint is null)
        {
            throw new CrmNotFoundException(NotFoundMessage);
        }

        if (complaint.Status == CrmComplaintStatus.Closed)
        {
            throw new CrmConflictException(CrmServiceComplaintService.ClosedComplaintMessage);
        }

        if (complaint.RowVersion != request.ExpectedRowVersion)
        {
            throw new CrmConflictException(CrmServiceComplaintService.StaleRowVersionMessage);
        }

        if (complaint.Status != CrmComplaintStatus.Forwarded)
        {
            throw new CrmConflictException(NotAwaitingAnswerMessage);
        }

        var errors = new List<CrmFieldError>();
        var cause = ValidateAnswerPart(request.Cause, nameof(request.Cause), "Penyebab", errors);
        var actionTaken = ValidateAnswerPart(request.ActionTaken, nameof(request.ActionTaken), "Tindakan", errors);
        var resolution = ValidateAnswerPart(request.Resolution, nameof(request.Resolution), "Penyelesaian", errors);
        if (errors.Count > 0)
        {
            throw new CrmValidationException("VAL-65", errors[0].Message, errors);
        }

        var departmentId = complaint.ResponsibleDepartmentId!.Value;
        var previousAnswers = await _context.CrmServiceComplaintResponses
            .CountAsync(x => x.ComplaintId == complaint.Id && !x.IsDelete && x.DepartmentId == departmentId, cancellationToken);

        _context.CrmServiceComplaintResponses.Add(new CrmServiceComplaintResponse
        {
            ComplaintId = complaint.Id,
            DepartmentId = departmentId,
            Cause = cause!,
            ActionTaken = actionTaken!,
            Resolution = resolution!,
            RespondedByUserId = actorUserId,
            RespondedAt = nowUtc,
            ReviewOutcome = CrmComplaintResponseReview.Pending,
            CreateDateTime = nowUtc,
            CreateBy = actorUserId
        });

        complaint.Status = CrmComplaintStatus.Answered;
        complaint.RowVersion = Guid.NewGuid();
        complaint.UpdateDateTime = nowUtc;
        complaint.UpdateBy = actorUserId;

        _context.CrmServiceComplaintEvents.Add(new CrmServiceComplaintEvent
        {
            ComplaintId = complaint.Id,
            EventType = CrmComplaintEventType.Answered,
            FromValue = CrmServiceComplaintLabels.Status(CrmComplaintStatus.Forwarded),
            ToValue = CrmServiceComplaintLabels.Status(CrmComplaintStatus.Answered),
            ActorUserId = actorUserId,
            OccurredAt = nowUtc,
            CreateDateTime = nowUtc,
            CreateBy = actorUserId
        });

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            // Dua pengguna unit menjawab dari versi yang sama, atau CRM mengubah pengaduan di antaranya (VAL-17).
            throw new CrmConflictException(CrmServiceComplaintService.StaleRowVersionMessage, exception);
        }

        var departmentName = await _context.MstDepartments
            .AsNoTracking()
            .Where(x => x.Id == departmentId)
            .Select(x => x.DepartmentName)
            .FirstOrDefaultAsync(cancellationToken);

        // Audit tanpa isi jawaban maupun identitas pelapor.
        await _loggerService.AuditAsync(
            LogCategory,
            "ServiceComplaint.UnitRespond",
            $"Jawaban unit departemen {departmentName ?? "-"} ({departmentId:D}) atas pengaduan {complaint.ComplaintNumber} ({complaint.Id:D}) " +
            $"dikirim{(previousAnswers > 0 ? $" ulang (jawaban ke-{previousAnswers + 1})" : string.Empty)}: status Diteruskan → Dijawab.");

        return await GetDetailAsync(complaint.Id, user, cancellationToken);
    }

    // =================================================================
    // Bantuan
    // =================================================================

    private DateTime NowUtc() => _timeProvider.GetUtcNow().UtcDateTime;

    private Task<CrmDepartmentScope> ScopeAsync(ClaimsPrincipal user, string action, DateTime nowUtc, CancellationToken cancellationToken) =>
        _departmentScopeService.GetCurrentUserScopeAsync(user, PermissionResource, action, nowUtc, cancellationToken);

    /// <summary>Pengaduan yang sudah punya unit, berstatus yang tampil di kotak masuk, dan termasuk departemen cakupan.</summary>
    private static IQueryable<CrmServiceComplaint> Scoped(IQueryable<CrmServiceComplaint> complaints, CrmDepartmentScope scope)
    {
        complaints = complaints.Where(x =>
            !x.IsDelete &&
            x.ResponsibleDepartmentId != null &&
            VisibleStatuses.Contains(x.Status));

        if (scope.IsUnrestricted)
        {
            return complaints;
        }

        var departmentIds = scope.DepartmentIds.ToList();
        return complaints.Where(x => departmentIds.Contains(x.ResponsibleDepartmentId!.Value));
    }

    private static string? ValidateAnswerPart(string? value, string field, string label, List<CrmFieldError> errors)
    {
        var text = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (text is null || text.Length < AnswerMinLength)
        {
            errors.Add(new CrmFieldError(field, $"Tulis {label.ToLowerInvariant()} minimal {AnswerMinLength} karakter."));
        }
        else if (text.Length > AnswerMaxLength)
        {
            errors.Add(new CrmFieldError(field, $"{label} paling panjang {AnswerMaxLength} karakter."));
        }

        return text;
    }

    private async Task<Lookups> LoadLookupsAsync(
        IEnumerable<Guid> categoryIds,
        IEnumerable<Guid> departmentIds,
        CancellationToken cancellationToken)
    {
        var categoryList = categoryIds.Distinct().ToList();
        var departmentList = departmentIds.Distinct().ToList();

        var categories = await _context.MstCrmComplaintCategories
            .AsNoTracking()
            .Where(x => categoryList.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.CategoryName, cancellationToken);
        var departments = await _context.MstDepartments
            .AsNoTracking()
            .Where(x => departmentList.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.DepartmentName, cancellationToken);
        var levels = await _context.MstCrmComplaintLevelTargets
            .AsNoTracking()
            .Where(x => !x.IsDelete)
            .ToDictionaryAsync(x => x.Level, x => (Name: (string?)x.DisplayName, ColorHex: (string?)x.ColorHex), cancellationToken);

        return new Lookups(categories, departments, levels);
    }

    private sealed record Lookups(
        Dictionary<Guid, string> Categories,
        Dictionary<Guid, string> Departments,
        Dictionary<CrmComplaintLevel, (string? Name, string? ColorHex)> Levels);
}

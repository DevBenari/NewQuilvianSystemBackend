using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Planning.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Planning.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;
using QuilvianSystemBackend.Shared.HumanResource.Services;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Planning.Services;

/// <summary>
/// Rencana kebutuhan tahunan berversi — draf, ajukan, batal, revisi, banding versi, dan penerapan
/// hasil approval (BE-PBJ-009; <c>state-transition-matrix.md</c> bagian 2, <c>validation-matrix.md</c>
/// bagian 2).
/// </summary>
/// <remarks>
/// <para><b>Cakupan unit (PBJ-DEC-020/036).</b> Query disaring <see cref="ProcurementDataScopeService"/>
/// dengan resource <c>ProcurementNeedPlan</c>; rencana unit lain dijawab 404. Membuat rencana hanya
/// untuk unit penempatan penyusun sendiri.</para>
/// <para><b>Versi.</b> Versi yang disetujui tidak diubah; revisi menyalin baris beserta <c>LineKey</c>
/// sehingga PR yang menunjuk baris rencana tetap tertaut. Saat revisi disetujui, versi lama menjadi
/// <c>SUPERSEDED</c> dan penanda versi berlaku berpindah dalam satu transaksi.</para>
/// <para><b>Approval.</b> Lewat <see cref="ProcurementApprovalGateway"/> dengan definisi
/// <c>PBJ-RKB</c>, atas nama penyusun yang mengajukan; Wfl dulu, status rencana sesudahnya. Tiga langkah
/// (Kepala Departemen → Review Keuangan → pihak terkait) dibaca dari kode langkah (PBJ-DEC-098, BE-PBJ-013).</para>
/// <para><b>Visibilitas bertahap (PBJ-DEC-101).</b> Pembaca lintas unit hanya melihat rencana yang sudah lewat
/// Kepala Departemen, kecuali pemegang <c>Update</c> (draf/dikembalikan/dibatalkan) dan pembuat dokumen. Angka
/// rencana unit lain yang belum final dikosongkan tanpa penanda <c>ReadAmount</c>.</para>
/// </remarks>
public sealed class ProcurementNeedPlanService
{
    private const string Resource = ProcurementPermissions.NeedPlanResource;
    private const string LogCategory = "Corporate.ProcurementManagement.Planning";
    private const string NotFoundMessage = "Rencana tidak ditemukan atau bukan milik unit Anda.";
    private const string InvalidTransitionMessage = "Status rencana tidak memungkinkan tindakan ini.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";
    private const string AttachmentPendingApprovalMessage =
        "Rencana kebutuhan sedang menunggu persetujuan; lampiran hanya dapat diubah saat rencana Draf atau Dikembalikan.";

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementDataScopeService _scopeService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly ProcurementPlanQuotaService _quotaService;
    private readonly ProcurementApprovalGateway _approvalGateway;
    private readonly NumberSeriesAllocator _numberAllocator;
    private readonly LoggerService _loggerService;
    private readonly AccessPermissionService _accessPermissionService;
    private readonly HumanResourceContextService _humanResourceContextService;

    public ProcurementNeedPlanService(
        ApplicationDbContext dbContext,
        ProcurementDataScopeService scopeService,
        ProcurementDocumentHistoryWriter historyWriter,
        ProcurementPlanQuotaService quotaService,
        ProcurementApprovalGateway approvalGateway,
        NumberSeriesAllocator numberAllocator,
        LoggerService loggerService,
        AccessPermissionService accessPermissionService,
        HumanResourceContextService humanResourceContextService)
    {
        _dbContext = dbContext;
        _scopeService = scopeService;
        _historyWriter = historyWriter;
        _quotaService = quotaService;
        _approvalGateway = approvalGateway;
        _numberAllocator = numberAllocator;
        _loggerService = loggerService;
        _accessPermissionService = accessPermissionService;
        _humanResourceContextService = humanResourceContextService;
    }

    // ------------------------------------------------------------------ baca

    public NeedPlanFilterMetadataResponse GetFilterMetadata()
    {
        var year = DateTime.UtcNow.Year;
        return new NeedPlanFilterMetadataResponse
        {
            DefaultFilter = new NeedPlanQuery(),
            StatusOptions = ProcurementStatuses.Plan.Labels
                .Select(x => new NeedPlanOptionValue { Value = x.Key, Label = x.Value }).ToList(),
            SortOptions =
            [
                new() { Value = "createdAt", Label = "Tanggal dibuat" },
                new() { Value = "planNumber", Label = "Nomor rencana" },
                new() { Value = "fiscalYear", Label = "Tahun anggaran" },
                new() { Value = "estimatedTotal", Label = "Total estimasi" }
            ],
            FiscalYearOptions = Enumerable.Range(year - 1, 4).ToList()
        };
    }

    /// <summary>Ringkasan status; <paramref name="view"/> sama dengan daftar sehingga angka kartu sesuai tab (PBJ-DEC-102).</summary>
    public async Task<NeedPlanSummaryResponse> GetSummaryAsync(ClaimsPrincipal user, string? view, CancellationToken cancellationToken)
    {
        var reader = await ResolveReaderAsync(user, cancellationToken);
        var query = ApplyView(Visible(reader), reader, NormalizeView(view));
        var byStatus = await query
            .GroupBy(x => x.Status)
            .Select(g => new NeedPlanStatusCount { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return new NeedPlanSummaryResponse
        {
            Total = byStatus.Sum(x => x.Count),
            CurrentVersions = await query.CountAsync(x => x.IsCurrentVersion, cancellationToken),
            PendingApproval = byStatus.Where(x => x.Status == ProcurementStatuses.Plan.PendingApproval).Sum(x => x.Count),
            ByStatus = byStatus.OrderBy(x => x.Status).ToList()
        };
    }

    public async Task<PagedResult<NeedPlanResponse>> GetPagedAsync(ClaimsPrincipal user, NeedPlanQuery request, CancellationToken cancellationToken)
    {
        var reader = await ResolveReaderAsync(user, cancellationToken);
        var view = NormalizeView(request.View);
        var query = ApplyView(Visible(reader), reader, view);
        query = query.WhereCreatedWithin(ProcurementPeriodFilter.Resolve(request.StartDate, request.EndDate, request.CustomPeriod));
        if (!request.IncludeHistory && view != NeedPlanListViews.History)
            query = query.Where(x => x.Status != ProcurementStatuses.Plan.Superseded);
        if (!string.IsNullOrWhiteSpace(request.Status)) query = query.Where(x => x.Status == request.Status.Trim());
        if (request.DepartmentId.HasValue) query = query.Where(x => x.DepartmentId == request.DepartmentId.Value);
        if (request.FiscalYear.HasValue) query = query.Where(x => x.FiscalYear == request.FiscalYear.Value);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x =>
                (x.PlanNumber != null && x.PlanNumber.ToUpper().Contains(search)) ||
                x.Department!.DepartmentName.ToUpper().Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await Project(Sort(query, request, reader).Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize))
            .ToListAsync(cancellationToken);
        await DecorateAsync(items, reader, cancellationToken);

        return new PagedResult<NeedPlanResponse>
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalData = total,
            TotalPage = request.PageSize <= 0 ? 0 : (int)Math.Ceiling(total / (double)request.PageSize),
            Items = items
        };
    }

    public async Task<NeedPlanResponse> GetByIdAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var reader = await ResolveReaderAsync(user, cancellationToken);
        var response = await Project(Visible(reader).Where(x => x.Id == id)).FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException(NotFoundMessage);

        response.Lines = await ProjectLines(id).ToListAsync(cancellationToken);
        var usage = await _quotaService.GetUsageAsync(response.Lines.Select(x => x.LineKey).ToList(), null, cancellationToken);
        foreach (var line in response.Lines)
        {
            var used = usage.GetValueOrDefault(line.LineKey) ?? PlanLineUsage.None;
            line.UsedByPurchaseRequest = used.UsedByPurchaseRequest;
            line.AllocatedToPackage = used.AllocatedToPackage;
            line.RemainingForPurchaseRequest = Math.Max(0, (line.Quantity ?? 0) - used.UsedByPurchaseRequest);
        }

        ApplyOriginalValues(response.Lines, await ReadCorrectionRowsAsync(id, cancellationToken));

        var hasUnfinishedRevision = response.IsCurrentVersion &&
            await HasUnfinishedVersionAsync(response.DepartmentId, response.FiscalYear, response.Id, cancellationToken);
        await DecorateAsync([response], reader, cancellationToken, hasUnfinishedRevision);
        response.CanFinanceCorrect = response.Status == ProcurementStatuses.Plan.PendingApproval &&
            await CheckFinanceCorrectorAsync(response.WorkflowInstanceId, reader.UserId, cancellationToken) == FinanceCorrectorCheck.Allowed;
        return response;
    }

    /// <summary>Seluruh versi rencana unit-tahun yang sama (bernomor sama), urut versi.</summary>
    public async Task<List<NeedPlanResponse>> GetVersionsAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var reader = await ResolveReaderAsync(user, cancellationToken);
        var query = Visible(reader);
        var plan = await query.Where(x => x.Id == id)
            .Select(x => new { x.Id, x.PlanNumber })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException(NotFoundMessage);

        var versions = plan.PlanNumber == null
            ? query.Where(x => x.Id == plan.Id)
            : query.Where(x => x.PlanNumber == plan.PlanNumber);
        var items = await Project(versions.OrderBy(x => x.VersionNo)).ToListAsync(cancellationToken);
        await DecorateAsync(items, reader, cancellationToken);
        return items;
    }

    public async Task<NeedPlanVersionCompareResponse> CompareAsync(ClaimsPrincipal user, Guid id, Guid otherId, CancellationToken cancellationToken)
    {
        var reader = await ResolveReaderAsync(user, cancellationToken);
        var plans = await Visible(reader).Where(x => x.Id == id || x.Id == otherId)
            .Select(x => new { x.Id, x.PlanNumber, x.VersionNo, x.EstimatedTotal, x.RevisionReason, x.DepartmentId, x.Status, x.CreateBy })
            .ToListAsync(cancellationToken);
        var first = plans.FirstOrDefault(x => x.Id == id) ?? throw new KeyNotFoundException(NotFoundMessage);
        var second = plans.FirstOrDefault(x => x.Id == otherId) ?? throw new KeyNotFoundException(NotFoundMessage);
        if (first.Id == second.Id || first.PlanNumber == null || first.PlanNumber != second.PlanNumber)
            throw new ProcurementPlanningValidationException(
                "PBJ-VAL-041", "Hanya versi dari rencana yang sama yang dapat dibandingkan.");

        var before = first.VersionNo <= second.VersionNo ? first : second;
        var after = before == first ? second : first;
        var beforeVisible = reader.CanSeeValues(before.DepartmentId, before.Status, before.CreateBy);
        var afterVisible = reader.CanSeeValues(after.DepartmentId, after.Status, after.CreateBy);
        var beforeLines = await ProjectLines(before.Id).ToListAsync(cancellationToken);
        var afterLines = await ProjectLines(after.Id).ToListAsync(cancellationToken);

        var lines = beforeLines.Select(x => x.LineKey).Union(afterLines.Select(x => x.LineKey))
            .Select(key => CompareLine(
                beforeLines.FirstOrDefault(x => x.LineKey == key),
                afterLines.FirstOrDefault(x => x.LineKey == key),
                beforeVisible,
                afterVisible))
            .ToList();

        return new NeedPlanVersionCompareResponse
        {
            BeforeId = before.Id,
            BeforeVersionNo = before.VersionNo,
            BeforeTotal = beforeVisible ? before.EstimatedTotal : null,
            AfterId = after.Id,
            AfterVersionNo = after.VersionNo,
            AfterTotal = afterVisible ? after.EstimatedTotal : null,
            RevisionReason = after.RevisionReason,
            Lines = lines.OrderBy(x => x.ItemCode).ToList()
        };
    }

    /// <summary>
    /// Satu baris banding versi. Angka sisi yang tertutup bagi pembaca dikosongkan; bila baris ada di kedua versi dan
    /// salah satunya tertutup, jenis perubahan menjadi <c>HIDDEN</c> agar perubahan angka tidak tersirat (PBJ-DEC-101).
    /// </summary>
    private static NeedPlanVersionCompareLine CompareLine(
        NeedPlanLineResponse? before, NeedPlanLineResponse? after, bool beforeVisible, bool afterVisible)
    {
        var any = after ?? before!;
        var hidden = before != null && after != null && !(beforeVisible && afterVisible);
        var shownBefore = beforeVisible ? before : null;
        var shownAfter = afterVisible ? after : null;
        return new NeedPlanVersionCompareLine
        {
            LineKey = any.LineKey,
            ItemId = any.ItemId,
            ItemCode = any.ItemCode,
            ItemName = any.ItemName,
            MeasurementName = any.MeasurementName,
            ChangeType = hidden ? "HIDDEN" : ChangeTypeOf(before, after),
            BeforeQuantity = shownBefore?.Quantity,
            AfterQuantity = shownAfter?.Quantity,
            BeforeUnitPrice = shownBefore?.EstimatedUnitPrice,
            AfterUnitPrice = shownAfter?.EstimatedUnitPrice,
            BeforeTotal = shownBefore?.EstimatedTotal,
            AfterTotal = shownAfter?.EstimatedTotal
        };
    }

    private static string ChangeTypeOf(NeedPlanLineResponse? before, NeedPlanLineResponse? after)
    {
        if (before == null) return "ADDED";
        if (after == null) return "REMOVED";
        return before.Quantity != after.Quantity || before.EstimatedUnitPrice != after.EstimatedUnitPrice ? "CHANGED" : "UNCHANGED";
    }

    public async Task<List<DocumentHistoryResponse>> GetStatusHistoryAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureVisibleAsync(user, id, cancellationToken);
        return await _historyWriter.ReadAsync(ProcurementDocumentTypes.NeedPlan, id, cancellationToken);
    }

    /// <summary>
    /// Angka (dan isi lampiran, PBJ-DEC-104) rencana ini terbuka bagi pengguna? Rencana yang tidak terlihat → false.
    /// Contoh: petugas Pengadaan tanpa <c>ReadAmount</c> pada RKB unit lain di tahap Keuangan → false; setelah APPROVED → true.
    /// </summary>
    public async Task<bool> CanReadValuesAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var reader = await ResolveReaderAsync(user, cancellationToken);
        var plan = await Visible(reader).Where(x => x.Id == id)
            .Select(x => new { x.DepartmentId, x.Status, x.CreateBy })
            .FirstOrDefaultAsync(cancellationToken);
        return plan != null && reader.CanSeeValues(plan.DepartmentId, plan.Status, plan.CreateBy);
    }

    /// <summary>Hak atas rencana untuk lampiran: tidak terlihat → None; DRAFT/RETURNED → Edit; selain itu → Read.</summary>
    public async Task<ProcurementDocumentAccessLevel> GetAccessLevelAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var reader = await ResolveReaderAsync(user, cancellationToken);
        var status = await Visible(reader).Where(x => x.Id == id).Select(x => x.Status).FirstOrDefaultAsync(cancellationToken);
        if (status == null) return ProcurementDocumentAccessLevel.None;
        return ProcurementStatuses.Plan.IsEditable(status) ? ProcurementDocumentAccessLevel.Edit : ProcurementDocumentAccessLevel.Read;
    }

    /// <summary>
    /// Sebab penolakan ubah lampiran rencana kebutuhan (BE-PBJ-018; PBJ-DEC-152, PBJ-PP-VAL 1.4 bagian 3.1): menunggu persetujuan →
    /// sedang diproses; selain itu → sudah final. Tidak pernah "tidak berhak": hak ubah lampiran rencana kebutuhan tidak bergantung
    /// pada pengguna (02-backend amandemen 14 Desember, catatan 1).
    /// </summary>
    public async Task<ProcurementAttachmentEditDenial> GetAttachmentEditDenialAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var reader = await ResolveReaderAsync(user, cancellationToken);
        var status = await Visible(reader).Where(x => x.Id == id).Select(x => x.Status).FirstOrDefaultAsync(cancellationToken);
        return status == ProcurementStatuses.Plan.PendingApproval
            ? ProcurementAttachmentEditDenial.OutsideWindow(AttachmentPendingApprovalMessage)
            : ProcurementAttachmentEditDenial.Final;
    }

    // ------------------------------------------------------------------ tulis

    public async Task<NeedPlanResponse> CreateAsync(ClaimsPrincipal user, CreateNeedPlanRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = RequireUser(user);
        await RequirePlacementAsync(actorUserId, request.DepartmentId, cancellationToken);

        var year = DateTime.UtcNow.Year;
        if (request.FiscalYear < year - 1 || request.FiscalYear > year + 2)
            throw new ProcurementPlanningValidationException(
                "PBJ-VAL-043", $"Tahun rencana harus antara {year - 1} dan {year + 2}.");

        var existing = await _dbContext.PrcNeedPlans.AsNoTracking()
            .Where(x => x.DepartmentId == request.DepartmentId && x.FiscalYear == request.FiscalYear && !x.IsDelete &&
                        x.Status != ProcurementStatuses.Plan.Cancelled &&
                        x.Status != ProcurementStatuses.Plan.Rejected &&
                        x.Status != ProcurementStatuses.Plan.Superseded)
            .OrderByDescending(x => x.IsCurrentVersion).ThenByDescending(x => x.VersionNo)
            .Select(x => new { x.Id, DepartmentName = x.Department!.DepartmentName })
            .FirstOrDefaultAsync(cancellationToken);
        if (existing != null)
            throw new ProcurementPlanningConflictException(
                "PBJ-VAL-040",
                $"Unit {existing.DepartmentName} sudah memiliki rencana {request.FiscalYear}. Buka rencana itu atau buat revisi.",
                existing.Id);

        var lines = await ValidateLinesAsync(request.Lines, existingKeys: null, cancellationToken);

        var now = DateTime.UtcNow;
        var entity = new PrcNeedPlan
        {
            DepartmentId = request.DepartmentId,
            FiscalYear = request.FiscalYear,
            VersionNo = 1,
            Status = ProcurementStatuses.Plan.Draft,
            CreateDateTime = now,
            CreateBy = actorUserId
        };
        _dbContext.PrcNeedPlans.Add(entity);
        foreach (var line in lines) AddLine(entity, line, line.LineKey ?? Guid.NewGuid(), actorUserId, now);
        entity.EstimatedTotal = lines.Sum(x => x.Total);

        _historyWriter.Record(
            ProcurementDocumentTypes.NeedPlan, entity.Id, null, ProcurementDocumentHistoryActions.Create,
            null, entity.Status, null, new { entity.EstimatedTotal, LineCount = lines.Count, entity.VersionNo },
            actorUserId, DateTimeOffset.UtcNow);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ProcurementPlanningConflictException(
                "PBJ-VAL-040", $"Unit ini sudah memiliki rencana {request.FiscalYear}. Buka rencana itu atau buat revisi.");
        }

        await AuditAsync("NeedPlan.Create", entity, actorUserId);
        return await GetByIdAsync(user, entity.Id, cancellationToken);
    }

    public async Task<NeedPlanResponse> UpdateAsync(ClaimsPrincipal user, Guid id, UpdateNeedPlanRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = RequireUser(user);
        await EnsureVisibleAsync(user, id, cancellationToken);

        var entity = await _dbContext.PrcNeedPlans
            .Include(x => x.Lines.Where(l => !l.IsDelete))
            .FirstAsync(x => x.Id == id, cancellationToken);
        if (!ProcurementStatuses.Plan.IsEditable(entity.Status))
            throw new ProcurementPlanningConflictException("PBJ-VAL-093", InvalidTransitionMessage);
        if (entity.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementPlanningConflictException("PBJ-VAL-090", StaleMessage);

        var existingByKey = entity.Lines.ToDictionary(x => x.LineKey);
        var lines = await ValidateLinesAsync(request.Lines, existingByKey, cancellationToken);
        var keptKeys = lines.Where(x => x.LineKey.HasValue).Select(x => x.LineKey!.Value).ToHashSet();
        var now = DateTime.UtcNow;

        // Dua tahap dalam satu transaksi: baris yang dihapus ditandai terhapus dan baris lama diperbarui
        // lebih dulu, baru baris baru ditulis. Urutan ini menjaga index unik (rencana, barang) dan
        // (rencana, LineKey) yang hanya berlaku untuk baris hidup.
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (var old in entity.Lines.Where(x => !keptKeys.Contains(x.LineKey)).ToList())
            {
                old.IsDelete = true;
                old.DeleteDateTime = now;
                old.DeleteBy = actorUserId;
            }

            foreach (var line in lines.Where(x => x.LineKey.HasValue))
            {
                var row = existingByKey[line.LineKey!.Value];
                row.Quantity = line.Quantity;
                row.EstimatedUnitPrice = line.UnitPrice;
                row.EstimatedTotal = line.Total;
                row.NeededMonth = line.NeededMonth;
                row.FundSourceId = line.FundSourceId;
                row.Justification = line.Justification;
                row.Specification = line.Specification;
                row.UpdateDateTime = now;
                row.UpdateBy = actorUserId;
            }

            entity.EstimatedTotal = lines.Sum(x => x.Total);
            entity.RowVersion = Guid.NewGuid();
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);

            foreach (var line in lines.Where(x => !x.LineKey.HasValue))
                AddLine(entity, line, Guid.NewGuid(), actorUserId, now);
            _historyWriter.Record(
                ProcurementDocumentTypes.NeedPlan, entity.Id, entity.PlanNumber, ProcurementDocumentHistoryActions.Update,
                entity.Status, entity.Status, null, new { entity.EstimatedTotal, LineCount = lines.Count, entity.VersionNo },
                actorUserId, DateTimeOffset.UtcNow);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProcurementPlanningConflictException("PBJ-VAL-090", StaleMessage);
        }

        await AuditAsync("NeedPlan.Update", entity, actorUserId);
        return await GetByIdAsync(user, entity.Id, cancellationToken);
    }

    /// <summary>
    /// Ajukan ke approval <c>PBJ-RKB</c>. Nomor <c>RKB-…</c> dialokasikan saat versi 1 pertama kali
    /// diajukan. Revisi diperiksa terhadap pemakaian baris oleh PR dan rencana paket (PBJ-VAL-042).
    /// </summary>
    public async Task<NeedPlanResponse> SubmitAsync(ClaimsPrincipal user, Guid id, string? idempotencyKey, CancellationToken cancellationToken)
    {
        var actorUserId = RequireUser(user);
        await EnsureVisibleAsync(user, id, cancellationToken);

        if (await _historyWriter.HasIdempotencyKeyAsync(
                ProcurementDocumentTypes.NeedPlan, id, ProcurementDocumentHistoryActions.Submit, idempotencyKey, cancellationToken))
            return await GetByIdAsync(user, id, cancellationToken);

        var plan = await _dbContext.PrcNeedPlans.AsNoTracking()
            .FirstAsync(x => x.Id == id, cancellationToken);
        if (!ProcurementStatuses.Plan.IsEditable(plan.Status))
            throw new ProcurementPlanningConflictException("PBJ-VAL-093", InvalidTransitionMessage);

        var lines = await ProjectLines(id).ToListAsync(cancellationToken);
        if (lines.Count == 0)
            throw new ProcurementPlanningValidationException("PBJ-VAL-001", "Rencana harus berisi minimal satu barang atau jasa.");
        RecheckSavedLines(lines);
        if (plan.PreviousVersionId.HasValue)
            await EnsureNotBelowUsageAsync(plan.PreviousVersionId.Value, lines, cancellationToken);
        await EnsureRequesterDepartmentAsync(actorUserId, plan.DepartmentId, cancellationToken);

        // Wfl dulu (PBJ-DEC-038). Instance lama yang dikembalikan penyetuju ditutup lebih dulu.
        var closed = await _approvalGateway.CloseReturnedAsync(plan.WorkflowInstanceId, "Rencana diajukan ulang setelah diperbaiki.", cancellationToken);
        if (!closed.Success)
            throw new ProcurementPlanningConflictException("PBJ-VAL-093", closed.Message);

        var planNumber = plan.PlanNumber ?? await AllocateNumberAsync(actorUserId, cancellationToken);
        var submissionCount = plan.SubmissionCount + 1;
        var approval = await _approvalGateway.SubmitAsync(
            new ProcurementApprovalRequest(
                ProcurementDocumentTypes.NeedPlan, plan.Id, planNumber, ProcurementWorkflowCodes.NeedPlanDefinition,
                actorUserId, plan.EstimatedTotal, Array.Empty<string>(), submissionCount),
            cancellationToken);
        ThrowIfApprovalFailed(approval);

        var entity = await _dbContext.PrcNeedPlans.FirstAsync(x => x.Id == id, cancellationToken);
        if (entity.RowVersion != plan.RowVersion || !ProcurementStatuses.Plan.IsEditable(entity.Status))
            throw new ProcurementPlanningConflictException("PBJ-VAL-090", StaleMessage);

        var fromStatus = entity.Status;
        var now = DateTimeOffset.UtcNow;
        entity.PlanNumber = planNumber;
        entity.Status = ProcurementStatuses.Plan.PendingApproval;
        entity.SubmissionCount = submissionCount;
        entity.WorkflowInstanceId = approval.WorkflowInstanceId;
        entity.SubmittedAt = now;
        entity.RowVersion = Guid.NewGuid();
        entity.UpdateDateTime = now.UtcDateTime;
        entity.UpdateBy = actorUserId;
        _historyWriter.Record(
            ProcurementDocumentTypes.NeedPlan, entity.Id, planNumber, ProcurementDocumentHistoryActions.Submit,
            fromStatus, entity.Status, null,
            new { idempotencyKey = idempotencyKey?.Trim(), entity.EstimatedTotal, LineCount = lines.Count, entity.VersionNo, submissionCount },
            actorUserId, now, approval.WorkflowInstanceId);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProcurementPlanningConflictException("PBJ-VAL-090", StaleMessage);
        }

        await AuditAsync("NeedPlan.Submit", entity, actorUserId);
        return await GetByIdAsync(user, id, cancellationToken);
    }

    /// <summary>
    /// Batalkan (soft) rencana <c>DRAFT</c> atau <c>RETURNED</c> — makna "Hapus" pada PBJ-DEC-100. Tidak ada hapus
    /// fisik; riwayat tetap. Untuk <c>RETURNED</c>, instance Wfl yang dikembalikan ditutup lebih dulu (Wfl dulu,
    /// status rencana sesudahnya), sehingga tidak tertinggal tugas terbuka.
    /// </summary>
    public async Task<NeedPlanResponse> CancelAsync(ClaimsPrincipal user, Guid id, NeedPlanReasonRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = RequireUser(user);
        await EnsureVisibleAsync(user, id, cancellationToken);
        var reason = Clean(request.Reason, 1000, "Alasan pembatalan");

        var plan = await _dbContext.PrcNeedPlans.AsNoTracking().FirstAsync(x => x.Id == id, cancellationToken);
        if (!ProcurementStatuses.Plan.IsEditable(plan.Status))
            throw new ProcurementPlanningConflictException("PBJ-VAL-093", InvalidTransitionMessage);

        if (plan.Status == ProcurementStatuses.Plan.Returned)
        {
            var closed = await _approvalGateway.CloseReturnedAsync(plan.WorkflowInstanceId, reason ?? "Rencana dibatalkan.", cancellationToken);
            if (!closed.Success)
                throw new ProcurementPlanningConflictException("PBJ-VAL-093", closed.Message);
        }

        var entity = await _dbContext.PrcNeedPlans.FirstAsync(x => x.Id == id, cancellationToken);
        if (entity.RowVersion != plan.RowVersion || entity.Status != plan.Status)
            throw new ProcurementPlanningConflictException("PBJ-VAL-090", StaleMessage);

        var now = DateTimeOffset.UtcNow;
        var fromStatus = entity.Status;
        entity.Status = ProcurementStatuses.Plan.Cancelled;
        entity.IsCurrentVersion = false;
        entity.RowVersion = Guid.NewGuid();
        entity.UpdateDateTime = now.UtcDateTime;
        entity.UpdateBy = actorUserId;
        _historyWriter.Record(
            ProcurementDocumentTypes.NeedPlan, entity.Id, entity.PlanNumber, ProcurementDocumentHistoryActions.Cancel,
            fromStatus, entity.Status, reason, null, actorUserId, now, entity.WorkflowInstanceId);
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProcurementPlanningConflictException("PBJ-VAL-090", StaleMessage);
        }

        await AuditAsync("NeedPlan.Cancel", entity, actorUserId);
        return await GetByIdAsync(user, id, cancellationToken);
    }

    /// <summary>
    /// Membuat versi baru <c>DRAFT</c> dari versi <c>APPROVED</c> yang berlaku (2.5). Baris disalin
    /// lengkap dengan <c>LineKey</c>-nya.
    /// </summary>
    public async Task<NeedPlanResponse> CreateRevisionAsync(ClaimsPrincipal user, Guid id, NeedPlanReasonRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = RequireUser(user);
        await EnsureVisibleAsync(user, id, cancellationToken);

        var reason = Clean(request.Reason, 1000, "Alasan revisi")
            ?? throw new ProcurementPlanningValidationException("PBJ-VAL-030", "Alasan revisi wajib diisi.");

        var source = await _dbContext.PrcNeedPlans.AsNoTracking()
            .Include(x => x.Lines.Where(l => !l.IsDelete))
            .FirstAsync(x => x.Id == id, cancellationToken);
        if (source.Status != ProcurementStatuses.Plan.Approved || !source.IsCurrentVersion)
            throw new ProcurementPlanningConflictException("PBJ-VAL-093", "Revisi hanya dapat dibuat dari versi yang disetujui dan berlaku.");
        if (await HasUnfinishedVersionAsync(source.DepartmentId, source.FiscalYear, source.Id, cancellationToken))
            throw new ProcurementPlanningConflictException("PBJ-VAL-041", "Masih ada revisi yang belum selesai.");

        var maxVersion = await _dbContext.PrcNeedPlans.AsNoTracking()
            .Where(x => x.PlanNumber == source.PlanNumber && !x.IsDelete)
            .MaxAsync(x => x.VersionNo, cancellationToken);

        var now = DateTime.UtcNow;
        var revision = new PrcNeedPlan
        {
            PlanNumber = source.PlanNumber,
            DepartmentId = source.DepartmentId,
            FiscalYear = source.FiscalYear,
            VersionNo = maxVersion + 1,
            PreviousVersionId = source.Id,
            IsCurrentVersion = false,
            Status = ProcurementStatuses.Plan.Draft,
            RevisionReason = reason,
            EstimatedTotal = source.EstimatedTotal,
            CreateDateTime = now,
            CreateBy = actorUserId
        };
        _dbContext.PrcNeedPlans.Add(revision);
        foreach (var line in source.Lines)
        {
            _dbContext.PrcNeedPlanLines.Add(new PrcNeedPlanLine
            {
                NeedPlanId = revision.Id,
                LineKey = line.LineKey,
                ItemId = line.ItemId,
                Quantity = line.Quantity,
                EstimatedUnitPrice = line.EstimatedUnitPrice,
                EstimatedTotal = line.EstimatedTotal,
                NeededMonth = line.NeededMonth,
                FundSourceId = line.FundSourceId,
                Justification = line.Justification,
                Specification = line.Specification,
                CreateDateTime = now,
                CreateBy = actorUserId
            });
        }

        _historyWriter.Record(
            ProcurementDocumentTypes.NeedPlan, revision.Id, revision.PlanNumber, ProcurementDocumentHistoryActions.Revise,
            null, revision.Status, reason, new { FromVersionId = source.Id, FromVersionNo = source.VersionNo, revision.VersionNo },
            actorUserId, DateTimeOffset.UtcNow);
        _historyWriter.Record(
            ProcurementDocumentTypes.NeedPlan, source.Id, source.PlanNumber, ProcurementDocumentHistoryActions.Revise,
            source.Status, source.Status, reason, new { RevisionId = revision.Id, revision.VersionNo },
            actorUserId, DateTimeOffset.UtcNow);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            throw new ProcurementPlanningConflictException("PBJ-VAL-041", "Masih ada revisi yang belum selesai.");
        }

        await AuditAsync("NeedPlan.Revise", revision, actorUserId);
        return await GetByIdAsync(user, revision.Id, cancellationToken);
    }

    // ------------------------------------------------------------------ koreksi Keuangan

    private const string FinanceStageCode = "PBJ-VAL-046";
    private const string FinanceStageMessage = "Koreksi Keuangan hanya dapat dilakukan saat rencana berada di tahap Review Keuangan.";
    private static readonly JsonSerializerOptions SnapshotJsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Koreksi Keuangan (BE-PBJ-014; PBJ-DEC-099): penyetuju langkah <c>PBJ-RKB-02</c> yang sedang ditugaskan mengubah
    /// jumlah dan/atau harga satuan per baris dengan alasan. Total dihitung server; versi dan nomor tetap. Nilai
    /// sebelum–sesudah, alasan, pelaku, dan waktu dicatat sebagai riwayat <c>FINANCE_CORRECT</c> dalam satu transaksi.
    /// </summary>
    /// <remarks>
    /// Contoh: baris Kursi Roda 10 @Rp 3.000.000 dikoreksi menjadi 8 @Rp 2.900.000 ("harga kontrak 2026") → total
    /// baris Rp 23.200.000, total rencana dihitung ulang, riwayat menyimpan Rp 30.000.000 sebagai nilai awal.
    /// </remarks>
    public async Task<NeedPlanResponse> FinanceCorrectAsync(
        ClaimsPrincipal user, Guid id, NeedPlanFinanceCorrectionRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = RequireUser(user);
        await EnsureVisibleAsync(user, id, cancellationToken);

        var plan = await _dbContext.PrcNeedPlans.AsNoTracking().FirstAsync(x => x.Id == id, cancellationToken);
        if (plan.Status != ProcurementStatuses.Plan.PendingApproval)
            throw new ProcurementPlanningConflictException(FinanceStageCode, FinanceStageMessage);
        switch (await CheckFinanceCorrectorAsync(plan.WorkflowInstanceId, actorUserId, cancellationToken))
        {
            case FinanceCorrectorCheck.NotFinanceStage:
                throw new ProcurementPlanningConflictException(FinanceStageCode, FinanceStageMessage);
            case FinanceCorrectorCheck.IsRequester:
                throw new ProcurementPlanningForbiddenException("Anda tidak dapat mengoreksi rencana yang Anda ajukan sendiri.", "PBJ-VAL-049");
            case FinanceCorrectorCheck.NotAssigned:
                throw new ProcurementPlanningForbiddenException("Anda bukan penyetuju Keuangan yang ditugaskan pada rencana ini.", FinanceStageCode);
        }
        if (plan.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementPlanningConflictException("PBJ-VAL-090", StaleMessage);

        var current = await ProjectLines(id).ToListAsync(cancellationToken);
        var corrections = ValidateCorrections(request.Lines, current);
        var snapshotLines = current
            .Where(x => corrections.ContainsKey(x.LineKey))
            .Select(x =>
            {
                var after = corrections[x.LineKey];
                return new FinanceCorrectionSnapshotLine(
                    x.LineKey, x.ItemCode, x.ItemName, x.MeasurementName,
                    x.Quantity ?? 0, x.EstimatedUnitPrice ?? 0, x.EstimatedTotal ?? 0,
                    after.Quantity, after.UnitPrice, after.Total, after.Reason);
            })
            .ToList();

        // Revisi: jumlah hasil koreksi tetap tidak boleh di bawah pemakaian PR/rencana paket (PBJ-VAL-042).
        if (plan.PreviousVersionId.HasValue)
        {
            foreach (var line in current.Where(x => corrections.ContainsKey(x.LineKey)))
                line.Quantity = corrections[line.LineKey].Quantity;
            await EnsureNotBelowUsageAsync(plan.PreviousVersionId.Value, current, cancellationToken);
        }

        PrcNeedPlan entity;
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            entity = await _dbContext.PrcNeedPlans
                .Include(x => x.Lines.Where(l => !l.IsDelete))
                .FirstAsync(x => x.Id == id, cancellationToken);
            if (entity.RowVersion != request.ExpectedRowVersion || entity.Status != ProcurementStatuses.Plan.PendingApproval)
                throw new ProcurementPlanningConflictException("PBJ-VAL-090", StaleMessage);

            var now = DateTimeOffset.UtcNow;
            foreach (var row in entity.Lines)
            {
                if (!corrections.TryGetValue(row.LineKey, out var correction)) continue;
                row.Quantity = correction.Quantity;
                row.EstimatedUnitPrice = correction.UnitPrice;
                row.EstimatedTotal = correction.Total;
                row.UpdateDateTime = now.UtcDateTime;
                row.UpdateBy = actorUserId;
            }

            var beforeTotal = entity.EstimatedTotal;
            entity.EstimatedTotal = entity.Lines.Sum(x => x.EstimatedTotal);
            entity.RowVersion = Guid.NewGuid();
            entity.UpdateDateTime = now.UtcDateTime;
            entity.UpdateBy = actorUserId;
            _historyWriter.Record(
                ProcurementDocumentTypes.NeedPlan, entity.Id, entity.PlanNumber, ProcurementDocumentHistoryActions.FinanceCorrect,
                entity.Status, entity.Status, $"Koreksi Keuangan {snapshotLines.Count} baris.",
                new FinanceCorrectionSnapshot(ProcurementWorkflowCodes.NeedPlanFinanceStep, entity.VersionNo, beforeTotal, entity.EstimatedTotal, snapshotLines),
                actorUserId, now, entity.WorkflowInstanceId);

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProcurementPlanningConflictException("PBJ-VAL-090", StaleMessage);
        }

        await AuditAsync("NeedPlan.FinanceCorrect", entity, actorUserId);
        return await GetByIdAsync(user, id, cancellationToken);
    }

    /// <summary>Riwayat koreksi Keuangan satu versi rencana; angka null bila tertutup bagi pembaca (PBJ-DEC-101).</summary>
    public async Task<List<NeedPlanFinanceCorrectionResponse>> GetFinanceCorrectionsAsync(
        ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var reader = await ResolveReaderAsync(user, cancellationToken);
        var plan = await Visible(reader).Where(x => x.Id == id)
            .Select(x => new { x.DepartmentId, x.Status, x.CreateBy })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException(NotFoundMessage);
        var visible = reader.CanSeeValues(plan.DepartmentId, plan.Status, plan.CreateBy);

        var rows = await ReadCorrectionRowsAsync(id, cancellationToken);
        return rows.Select(row => new NeedPlanFinanceCorrectionResponse
        {
            Id = row.Id,
            OccurredAt = row.OccurredAt,
            ActorUserId = row.ActorUserId,
            ActorName = row.ActorName,
            BeforeTotal = visible ? row.Snapshot.BeforeTotal : null,
            AfterTotal = visible ? row.Snapshot.AfterTotal : null,
            Lines = row.Snapshot.Lines.Select(line => new NeedPlanFinanceCorrectionLineResponse
            {
                LineKey = line.LineKey,
                ItemCode = line.ItemCode,
                ItemName = line.ItemName,
                MeasurementName = line.MeasurementName,
                BeforeQuantity = visible ? line.BeforeQuantity : null,
                AfterQuantity = visible ? line.AfterQuantity : null,
                BeforeUnitPrice = visible ? line.BeforeUnitPrice : null,
                AfterUnitPrice = visible ? line.AfterUnitPrice : null,
                BeforeTotal = visible ? line.BeforeTotal : null,
                AfterTotal = visible ? line.AfterTotal : null,
                Reason = line.Reason
            }).ToList()
        }).ToList();
    }

    private enum FinanceCorrectorCheck { Allowed, NotFinanceStage, IsRequester, NotAssigned }

    /// <summary>
    /// Pengguna boleh mengoreksi bila instance Wfl berjalan pada langkah <c>PBJ-RKB-02</c>, ia bukan pemohon, dan ia
    /// memegang tugas terbuka pada langkah itu (termasuk sebagai penerima delegasi). Bukan pemeriksaan role.
    /// </summary>
    private async Task<FinanceCorrectorCheck> CheckFinanceCorrectorAsync(Guid? workflowInstanceId, Guid userId, CancellationToken cancellationToken)
    {
        if (!workflowInstanceId.HasValue) return FinanceCorrectorCheck.NotFinanceStage;
        var workflow = await _dbContext.TrxWorkflowInstances.AsNoTracking()
            .Where(x => x.Id == workflowInstanceId.Value && !x.IsDelete)
            .Select(x => new { x.WorkflowStatus, x.RequestedByUserId })
            .FirstOrDefaultAsync(cancellationToken);
        var step = await _dbContext.TrxWorkflowStepInstances.AsNoTracking()
            .Where(s => s.WorkflowInstanceId == workflowInstanceId.Value && !s.IsDelete && s.IsCurrentStep)
            .Select(s => new { s.Id, s.StepCodeSnapshot })
            .FirstOrDefaultAsync(cancellationToken);
        if (workflow == null || step == null ||
            !string.Equals(workflow.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.InProgress, StringComparison.OrdinalIgnoreCase) ||
            !ProcurementWorkflowCodes.IsSameStep(step.StepCodeSnapshot, ProcurementWorkflowCodes.NeedPlanFinanceStep))
            return FinanceCorrectorCheck.NotFinanceStage;
        if (workflow.RequestedByUserId == userId) return FinanceCorrectorCheck.IsRequester;

        var assigned = await _dbContext.TrxWorkflowApproverAssignments.AsNoTracking().AnyAsync(a =>
            a.WorkflowStepInstanceId == step.Id && !a.IsDelete && a.IsCurrentAssignment && a.AssignedApproverUserId == userId &&
            (a.AssignmentStatus == WorkflowValueConstants.AssignmentStatus.Pending ||
             a.AssignmentStatus == WorkflowValueConstants.AssignmentStatus.Available ||
             a.AssignmentStatus == WorkflowValueConstants.AssignmentStatus.InProgress),
            cancellationToken);
        return assigned ? FinanceCorrectorCheck.Allowed : FinanceCorrectorCheck.NotAssigned;
    }

    private sealed record CorrectionValues(decimal Quantity, decimal UnitPrice, decimal Total, string Reason);

    /// <summary>
    /// Validasi isian koreksi. Nomor baris pada galat = urutan baris rencana (sama dengan tabel layar), sehingga
    /// klien dapat menempelkan pesan ke barisnya. Contoh: Qty 0 pada baris ke-3 → 422 PBJ-VAL-002, <c>lineNo = 3</c>.
    /// </summary>
    private static Dictionary<Guid, CorrectionValues> ValidateCorrections(
        List<NeedPlanFinanceCorrectionLineRequest>? lines, List<NeedPlanLineResponse> current)
    {
        lines ??= new List<NeedPlanFinanceCorrectionLineRequest>();
        if (lines.Count == 0)
            throw new ProcurementPlanningValidationException("PBJ-VAL-048", "Pilih minimal satu baris yang dikoreksi.");

        var result = new Dictionary<Guid, CorrectionValues>();
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var position = current.FindIndex(x => x.LineKey == line.LineKey);
            var no = position >= 0 ? position + 1 : index + 1;
            if (position < 0 || result.ContainsKey(line.LineKey))
                throw new ProcurementPlanningValidationException("PBJ-VAL-044", $"Baris {no} tidak dikenal pada rencana ini. Muat ulang rencana.", no);
            var existing = current[position];
            if (line.Quantity <= 0)
                throw new ProcurementPlanningValidationException("PBJ-VAL-002", $"Jumlah pada baris {no} harus lebih dari 0.", no);
            ThrowIfViolated(ProcurementLineValueRules.CheckQuantity(no, line.Quantity, existing.IsDecimalAllowed, existing.MeasurementName));
            if (line.EstimatedUnitPrice < 0)
                throw new ProcurementPlanningValidationException("PBJ-VAL-004", "Perkiraan harga tidak boleh negatif.", no);
            ThrowIfViolated(ProcurementLineValueRules.CheckUnitPrice(no, line.EstimatedUnitPrice));
            ThrowIfViolated(ProcurementLineValueRules.CheckLineAmount(no, line.Quantity, line.EstimatedUnitPrice, out var total));
            var reason = Clean(line.Reason, 1000, $"Alasan koreksi baris {no}")
                ?? throw new ProcurementPlanningValidationException("PBJ-VAL-047", $"Alasan koreksi baris {no} wajib diisi.", no);
            if (line.Quantity == existing.Quantity && line.EstimatedUnitPrice == existing.EstimatedUnitPrice)
                throw new ProcurementPlanningValidationException("PBJ-VAL-048", $"Baris {no} tidak berubah. Hapus baris itu dari koreksi.", no);

            result[line.LineKey] = new CorrectionValues(line.Quantity, line.EstimatedUnitPrice, total, reason);
        }

        // Total rencana sesudah koreksi: baris yang dikoreksi memakai nilai baru, baris lain apa adanya (PBJ-VAL-015).
        ThrowIfViolated(ProcurementLineValueRules.CheckDocumentTotal(
            current.Sum(x => result.TryGetValue(x.LineKey, out var after) ? after.Total : x.EstimatedTotal ?? 0)));
        return result;
    }

    /// <summary>
    /// Pemeriksaan ulang baris tersimpan saat Ajukan (<c>PBJ-PP-VAL</c> 1.5 bagian 1.1): <c>PBJ-VAL-002</c>,
    /// <c>003</c>, <c>004</c>, <c>013</c>, <c>014</c>, <c>015</c>, lalu total rencana. Nomor baris = urutan baris
    /// tersimpan (urutan tampil). Contoh: versi revisi yang masih memuat 1,5 unit dari data lama → 422
    /// <c>PBJ-VAL-003</c> sebelum masuk persetujuan.
    /// </summary>
    private static void RecheckSavedLines(List<NeedPlanLineResponse> lines)
    {
        decimal total = 0;
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var no = index + 1;
            var quantity = line.Quantity ?? 0;
            var unitPrice = line.EstimatedUnitPrice ?? 0;
            if (quantity <= 0)
                throw new ProcurementPlanningValidationException("PBJ-VAL-002", $"Jumlah pada baris {no} harus lebih dari 0.", no);
            ThrowIfViolated(ProcurementLineValueRules.CheckQuantity(no, quantity, line.IsDecimalAllowed, line.MeasurementName));
            if (unitPrice < 0)
                throw new ProcurementPlanningValidationException("PBJ-VAL-004", "Perkiraan harga tidak boleh negatif.", no);
            ThrowIfViolated(ProcurementLineValueRules.CheckUnitPrice(no, unitPrice));
            ThrowIfViolated(ProcurementLineValueRules.CheckLineAmount(no, quantity, unitPrice, out var amount));
            total += amount;
        }

        ThrowIfViolated(ProcurementLineValueRules.CheckDocumentTotal(total));
    }

    private static void ThrowIfViolated(LineValueViolation? violation)
    {
        if (violation != null)
            throw new ProcurementPlanningValidationException(violation.Code, violation.Message, violation.LineNo);
    }

    /// <summary>Cuplikan riwayat <c>FINANCE_CORRECT</c> (JSON camelCase di <c>PrcDocumentHistory.SnapshotJson</c>).</summary>
    private sealed record FinanceCorrectionSnapshot(
        string StepCode, int VersionNo, decimal BeforeTotal, decimal AfterTotal, List<FinanceCorrectionSnapshotLine> Lines);

    private sealed record FinanceCorrectionSnapshotLine(
        Guid LineKey, string ItemCode, string ItemName, string MeasurementName,
        decimal BeforeQuantity, decimal BeforeUnitPrice, decimal BeforeTotal,
        decimal AfterQuantity, decimal AfterUnitPrice, decimal AfterTotal, string Reason);

    private sealed record CorrectionRow(Guid Id, DateTimeOffset OccurredAt, Guid ActorUserId, string? ActorName, FinanceCorrectionSnapshot Snapshot);

    private async Task<List<CorrectionRow>> ReadCorrectionRowsAsync(Guid planId, CancellationToken cancellationToken)
    {
        var rows = await _dbContext.PrcDocumentHistories.AsNoTracking()
            .Where(x => x.DocumentType == ProcurementDocumentTypes.NeedPlan && x.DocumentId == planId && !x.IsDelete &&
                        x.ActionCode == ProcurementDocumentHistoryActions.FinanceCorrect && x.SnapshotJson != null)
            .OrderBy(x => x.OccurredAt).ThenBy(x => x.CreateDateTime)
            .Select(x => new
            {
                x.Id,
                x.OccurredAt,
                x.ActorUserId,
                ActorName = _dbContext.Users.Where(u => u.Id == x.ActorUserId).Select(u => u.DisplayName).FirstOrDefault(),
                x.SnapshotJson
            })
            .ToListAsync(cancellationToken);

        var result = new List<CorrectionRow>();
        foreach (var row in rows)
        {
            var snapshot = JsonSerializer.Deserialize<FinanceCorrectionSnapshot>(row.SnapshotJson!, SnapshotJsonOptions);
            if (snapshot?.Lines != null)
                result.Add(new CorrectionRow(row.Id, row.OccurredAt, row.ActorUserId, row.ActorName, snapshot));
        }
        return result;
    }

    /// <summary>Nilai awal per baris = nilai "sebelum" pada koreksi pertama yang menyentuh baris itu.</summary>
    private static void ApplyOriginalValues(List<NeedPlanLineResponse> lines, List<CorrectionRow> corrections)
    {
        if (corrections.Count == 0) return;
        var first = new Dictionary<Guid, FinanceCorrectionSnapshotLine>();
        foreach (var line in corrections.SelectMany(x => x.Snapshot.Lines))
            first.TryAdd(line.LineKey, line);

        foreach (var line in lines)
        {
            if (!first.TryGetValue(line.LineKey, out var original)) continue;
            line.IsFinanceCorrected = true;
            line.OriginalQuantity = original.BeforeQuantity;
            line.OriginalUnitPrice = original.BeforeUnitPrice;
            line.OriginalTotal = original.BeforeTotal;
        }
    }

    // ------------------------------------------------------------------ rincian per bagian (BE-PBJ-016)

    /// <summary>
    /// Rencana halaman utama (<c>view=plan</c>) beserta aturan angka pembaca, untuk
    /// <see cref="ProcurementNeedPlanBreakdownService"/> (PBJ-DEC-147). Cakupan unit dan visibilitas bertahap
    /// (PBJ-DEC-101/102) memakai predikat yang sama dengan <c>GET /need-plans?view=plan</c>, tanpa diubah.
    /// </summary>
    internal async Task<NeedPlanPlanView> ResolvePlanViewAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var reader = await ResolveReaderAsync(user, cancellationToken);
        return new NeedPlanPlanView(ApplyView(Visible(reader), reader, NeedPlanListViews.Plan), reader.CanSeeValues);
    }

    /// <summary>
    /// Alasan koreksi Keuangan terakhir per <c>LineKey</c> untuk setiap rencana ("catatan pembahasan", PBJ-DEC-147).
    /// Baris yang punya entri berarti dikoreksi Keuangan pada versi itu ("Disetujui dengan penyesuaian", PBJ-DEC-146).
    /// </summary>
    /// <remarks>Contoh: dua koreksi pada baris Printer ("Harga e-katalog", lalu "Jumlah disesuaikan stok") → catatan "Jumlah disesuaikan stok".</remarks>
    internal async Task<IReadOnlyDictionary<Guid, Dictionary<Guid, string>>> ReadCorrectionNotesAsync(
        IReadOnlyCollection<Guid> planIds, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, Dictionary<Guid, string>>();
        if (planIds.Count == 0) return result;

        var ids = planIds.Distinct().ToList();
        var rows = await _dbContext.PrcDocumentHistories.AsNoTracking()
            .Where(x => x.DocumentType == ProcurementDocumentTypes.NeedPlan && ids.Contains(x.DocumentId) && !x.IsDelete &&
                        x.ActionCode == ProcurementDocumentHistoryActions.FinanceCorrect && x.SnapshotJson != null)
            .OrderBy(x => x.OccurredAt).ThenBy(x => x.CreateDateTime)
            .Select(x => new { x.DocumentId, x.SnapshotJson })
            .ToListAsync(cancellationToken);

        foreach (var row in rows)
        {
            var snapshot = JsonSerializer.Deserialize<FinanceCorrectionSnapshot>(row.SnapshotJson!, SnapshotJsonOptions);
            if (snapshot?.Lines == null) continue;
            if (!result.TryGetValue(row.DocumentId, out var notes))
                result[row.DocumentId] = notes = new Dictionary<Guid, string>();
            // Urut waktu naik, sehingga koreksi terakhir menimpa yang lebih awal.
            foreach (var line in snapshot.Lines) notes[line.LineKey] = line.Reason;
        }
        return result;
    }

    // ------------------------------------------------------------------ hasil approval

    /// <summary>
    /// Menerapkan status Wfl ke rencana (matriks status bagian 5). Hanya rencana
    /// <c>PENDING_APPROVAL</c> yang tertaut ke instance ini yang dipindahkan; pemanggilan ulang tidak
    /// mengubah apa pun. Saat disetujui, versi berlaku sebelumnya menjadi <c>SUPERSEDED</c> dan
    /// penanda versi berlaku berpindah dalam satu transaksi.
    /// </summary>
    public async Task<WorkflowReferenceLifecycleSynchronizationResult> ApplyWorkflowStatusAsync(
        TrxWorkflowInstance workflow, Guid actorUserId, CancellationToken cancellationToken)
    {
        var result = new WorkflowReferenceLifecycleSynchronizationResult
        {
            IsHandled = true,
            WorkflowInstanceId = workflow.Id,
            ReferenceId = workflow.ReferenceId,
            WorkflowStatus = workflow.WorkflowStatus
        };

        var plan = await _dbContext.PrcNeedPlans.FirstOrDefaultAsync(x => x.Id == workflow.ReferenceId && !x.IsDelete, cancellationToken);
        if (plan == null) return result;
        result.PreviousReferenceStatus = plan.Status;
        result.CurrentReferenceStatus = plan.Status;

        var target = ProcurementWorkflowStatusMap.ToDocumentStatus(workflow.WorkflowStatus, isPurchaseRequest: false);
        if (plan.WorkflowInstanceId != workflow.Id ||
            plan.Status != ProcurementStatuses.Plan.PendingApproval ||
            target == null || target == plan.Status)
            return result;

        var actor = actorUserId == Guid.Empty ? workflow.RequestedByUserId : actorUserId;
        var now = DateTimeOffset.UtcNow;
        var ownTransaction = _dbContext.Database.CurrentTransaction == null
            ? await _dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;
        try
        {
            if (target == ProcurementStatuses.Plan.Approved)
            {
                // Lepaskan versi berlaku lama lebih dulu agar index unik versi berlaku tidak bentrok.
                var current = await _dbContext.PrcNeedPlans
                    .Where(x => x.DepartmentId == plan.DepartmentId && x.FiscalYear == plan.FiscalYear &&
                                x.IsCurrentVersion && x.Id != plan.Id && !x.IsDelete)
                    .ToListAsync(cancellationToken);
                foreach (var old in current)
                {
                    var oldStatus = old.Status;
                    old.IsCurrentVersion = false;
                    old.Status = ProcurementStatuses.Plan.Superseded;
                    old.RowVersion = Guid.NewGuid();
                    old.UpdateDateTime = now.UtcDateTime;
                    old.UpdateBy = actor;
                    _historyWriter.Record(
                        ProcurementDocumentTypes.NeedPlan, old.Id, old.PlanNumber, ProcurementDocumentHistoryActions.Supersede,
                        oldStatus, old.Status, null, new { SupersededById = plan.Id, plan.VersionNo }, actor, now, workflow.Id);
                }
                await _dbContext.SaveChangesAsync(cancellationToken);

                plan.IsCurrentVersion = true;
                plan.ApprovedAt = now;
            }

            var from = plan.Status;
            plan.Status = target;
            plan.RowVersion = Guid.NewGuid();
            plan.UpdateDateTime = now.UtcDateTime;
            plan.UpdateBy = actor;
            _historyWriter.Record(
                ProcurementDocumentTypes.NeedPlan, plan.Id, plan.PlanNumber, WorkflowActionOf(target), from, target,
                workflow.CancellationReason, new { workflow.WorkflowStatus, plan.VersionNo, plan.EstimatedTotal }, actor, now, workflow.Id);
            await _dbContext.SaveChangesAsync(cancellationToken);
            if (ownTransaction != null) await ownTransaction.CommitAsync(cancellationToken);
        }
        finally
        {
            if (ownTransaction != null) await ownTransaction.DisposeAsync();
        }

        result.CurrentReferenceStatus = plan.Status;
        result.StatusChanged = true;
        await AuditAsync("NeedPlan.WorkflowSync", plan, actor);
        return result;
    }

    // ------------------------------------------------------------------ bantuan

    /// <summary>
    /// Konteks baca satu pengguna (PBJ-DEC-101). <paramref name="OwnDepartments"/> = unit penempatan;
    /// <paramref name="CanEditOtherUnits"/> = <c>Update</c> + <c>ReadAllUnits</c> (petugas Pengadaan berizin Edit/Hapus);
    /// <paramref name="CanReadAmount"/> = penanda <c>ReadAmount</c> + <c>ReadAllUnits</c> (Keuangan, pihak terkait).
    /// </summary>
    private sealed record NeedPlanReader(
        Guid UserId, bool IsAllUnits, IReadOnlySet<Guid> OwnDepartments, bool CanEditOtherUnits, bool CanReadAmount)
    {
        /// <summary>
        /// Angka terbuka bagi pembaca ini? Unit sendiri dan pembuat dokumen selalu; lintas unit: setelah final, atau
        /// draf/dikembalikan/dibatalkan bagi pemegang <c>Update</c>, atau kapan pun bagi pemegang <c>ReadAmount</c>.
        /// </summary>
        public bool CanSeeValues(Guid departmentId, string status, Guid? createBy)
        {
            if (!IsAllUnits || OwnDepartments.Contains(departmentId) || createBy == UserId) return true;
            if (status is ProcurementStatuses.Plan.Approved or ProcurementStatuses.Plan.Superseded) return true;
            if (CanReadAmount) return true;
            return CanEditOtherUnits &&
                   status is ProcurementStatuses.Plan.Draft or ProcurementStatuses.Plan.Returned or ProcurementStatuses.Plan.Cancelled;
        }
    }

    private async Task<NeedPlanReader> ResolveReaderAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var scope = await _scopeService.ResolveAsync(user, Resource, cancellationToken);
        if (!scope.IsAllUnits)
            return new NeedPlanReader(scope.UserId, false, scope.DepartmentIds, false, false);

        var placements = await _scopeService.GetPlacementDepartmentIdsAsync(scope.UserId, cancellationToken);
        var canEdit = await _accessPermissionService.HasAccessAsync(user, Resource, ProcurementPermissions.UpdateAction);
        var canReadAmount = await _accessPermissionService.HasAccessAsync(user, Resource, ProcurementPermissions.ReadAmountAction);
        return new NeedPlanReader(scope.UserId, true, placements.ToHashSet(), canEdit, canReadAmount);
    }

    /// <summary>
    /// Rencana yang boleh dilihat pembaca (PBJ-DEC-101; <c>permission-audit-matrix.md</c> 1.4). Tanpa
    /// <c>ReadAllUnits</c> hanya unit penempatan. Dengan <c>ReadAllUnits</c>: unit sendiri; dokumen buatannya;
    /// rencana yang sudah lewat Kepala Departemen; serta draf/dikembalikan/dibatalkan bagi pemegang <c>Update</c>.
    /// Contoh: Keuangan tidak melihat draf RKB IGD, tetapi melihatnya begitu Kepala Departemen IGD menyetujui.
    /// </summary>
    private IQueryable<PrcNeedPlan> Visible(NeedPlanReader reader)
    {
        var query = _dbContext.PrcNeedPlans.AsNoTracking().Where(x => !x.IsDelete);
        var own = reader.OwnDepartments.ToList();
        if (!reader.IsAllUnits) return query.Where(x => own.Contains(x.DepartmentId));

        var userId = reader.UserId;
        var canEdit = reader.CanEditOtherUnits;
        return query.Where(x =>
            own.Contains(x.DepartmentId) ||
            x.CreateBy == userId ||
            x.Status == ProcurementStatuses.Plan.Approved ||
            x.Status == ProcurementStatuses.Plan.Superseded ||
            ((x.Status == ProcurementStatuses.Plan.PendingApproval || x.Status == ProcurementStatuses.Plan.Rejected) &&
             _dbContext.TrxWorkflowStepInstances.Any(s =>
                 s.WorkflowInstanceId == x.WorkflowInstanceId && !s.IsDelete &&
                 (s.StepCodeSnapshot == ProcurementWorkflowCodes.NeedPlanHeadStep ||
                  s.StepCodeSnapshot == ProcurementWorkflowCodes.NeedPlanHeadStepEdited) &&
                 (s.StepStatus == WorkflowValueConstants.StepStatus.Approved ||
                  s.StepStatus == WorkflowValueConstants.StepStatus.Completed))) ||
            (canEdit &&
             (x.Status == ProcurementStatuses.Plan.Draft ||
              x.Status == ProcurementStatuses.Plan.Returned ||
              x.Status == ProcurementStatuses.Plan.Cancelled)));
    }

    private static string? NormalizeView(string? view)
    {
        if (string.IsNullOrWhiteSpace(view)) return null;
        var value = view.Trim().ToLowerInvariant();
        return value is NeedPlanListViews.Submission or NeedPlanListViews.History or NeedPlanListViews.Plan
            ? value
            : throw new ProcurementPlanningValidationException("PBJ-VAL-094", "Tampilan daftar rencana tidak dikenal.");
    }

    /// <summary>
    /// Saringan tampilan daftar (PBJ-DEC-102). <c>submission</c>/<c>history</c> = unit penempatan sendiri saja,
    /// termasuk bagi pemegang <c>ReadAllUnits</c>. <c>plan</c> = sudah lewat Kepala Departemen, ditambah draf dan
    /// dikembalikan bagi pemegang <c>Update</c> lintas unit (aksi Edit/Hapus halaman utama).
    /// </summary>
    private IQueryable<PrcNeedPlan> ApplyView(IQueryable<PrcNeedPlan> query, NeedPlanReader reader, string? view)
    {
        if (view == null) return query;
        var own = reader.OwnDepartments.ToList();
        var steps = _dbContext.TrxWorkflowStepInstances;
        // Kedua bentuk kode langkah 01 (asli dan sesudah disunting admin Wfl, BE-PBJ-015).
        const string headStep = ProcurementWorkflowCodes.NeedPlanHeadStep;
        const string headStepEdited = ProcurementWorkflowCodes.NeedPlanHeadStepEdited;
        const string stepApproved = WorkflowValueConstants.StepStatus.Approved;
        const string stepCompleted = WorkflowValueConstants.StepStatus.Completed;

        if (view == NeedPlanListViews.History) return query.Where(x => own.Contains(x.DepartmentId));
        if (view == NeedPlanListViews.Submission)
            return query.Where(x => own.Contains(x.DepartmentId) &&
                (x.Status == ProcurementStatuses.Plan.Draft ||
                 x.Status == ProcurementStatuses.Plan.Returned ||
                 (x.Status == ProcurementStatuses.Plan.PendingApproval &&
                  !steps.Any(s => s.WorkflowInstanceId == x.WorkflowInstanceId && !s.IsDelete &&
                                  (s.StepCodeSnapshot == headStep || s.StepCodeSnapshot == headStepEdited) &&
                                  (s.StepStatus == stepApproved || s.StepStatus == stepCompleted)))));

        var canEdit = reader.CanEditOtherUnits;
        return query.Where(x =>
            x.Status == ProcurementStatuses.Plan.Approved ||
            x.Status == ProcurementStatuses.Plan.Superseded ||
            ((x.Status == ProcurementStatuses.Plan.PendingApproval || x.Status == ProcurementStatuses.Plan.Rejected) &&
             steps.Any(s => s.WorkflowInstanceId == x.WorkflowInstanceId && !s.IsDelete &&
                            (s.StepCodeSnapshot == headStep || s.StepCodeSnapshot == headStepEdited) &&
                            (s.StepStatus == stepApproved || s.StepStatus == stepCompleted))) ||
            (canEdit && (x.Status == ProcurementStatuses.Plan.Draft || x.Status == ProcurementStatuses.Plan.Returned)));
    }

    /// <summary>Urutan nominal hanya bagi pembaca yang melihat semua angka; selain itu kembali ke tanggal dibuat.</summary>
    private static IQueryable<PrcNeedPlan> Sort(IQueryable<PrcNeedPlan> query, NeedPlanQuery request, NeedPlanReader reader)
    {
        var descending = !string.Equals(request.SortDirection, "asc", StringComparison.OrdinalIgnoreCase);
        var sortBy = (request.SortBy ?? string.Empty).Trim().ToLowerInvariant();
        if (sortBy == "estimatedtotal" && reader.IsAllUnits && !reader.CanReadAmount) sortBy = "createdat";
        return sortBy switch
        {
            "plannumber" => descending ? query.OrderByDescending(x => x.PlanNumber).ThenByDescending(x => x.VersionNo) : query.OrderBy(x => x.PlanNumber).ThenBy(x => x.VersionNo),
            "fiscalyear" => descending ? query.OrderByDescending(x => x.FiscalYear) : query.OrderBy(x => x.FiscalYear),
            "estimatedtotal" => descending ? query.OrderByDescending(x => x.EstimatedTotal) : query.OrderBy(x => x.EstimatedTotal),
            _ => descending ? query.OrderByDescending(x => x.CreateDateTime) : query.OrderBy(x => x.CreateDateTime)
        };
    }

    /// <summary>
    /// Melengkapi respons: label dan kelayakan aksi, status tiga tahap dari langkah Wfl, lalu mengosongkan angka
    /// yang tertutup bagi pembaca (PBJ-DEC-098, PBJ-DEC-101).
    /// </summary>
    private async Task DecorateAsync(
        IReadOnlyCollection<NeedPlanResponse> items, NeedPlanReader reader, CancellationToken cancellationToken, bool hasUnfinishedRevision = false)
    {
        var instanceIds = items.Where(x => x.WorkflowInstanceId.HasValue).Select(x => x.WorkflowInstanceId!.Value).Distinct().ToList();
        var steps = instanceIds.Count == 0
            ? new List<WorkflowStepState>()
            : await _dbContext.TrxWorkflowStepInstances.AsNoTracking()
                .Where(s => instanceIds.Contains(s.WorkflowInstanceId) && !s.IsDelete)
                .Select(s => new WorkflowStepState(s.WorkflowInstanceId, s.StepCodeSnapshot, s.StepStatus, s.IsCurrentStep))
                .ToListAsync(cancellationToken);
        var byInstance = steps.GroupBy(x => x.WorkflowInstanceId).ToDictionary(g => g.Key, g => g.ToList());

        foreach (var item in items)
        {
            ApplyFlags(item, hasUnfinishedRevision);
            var states = item.WorkflowInstanceId.HasValue && byInstance.TryGetValue(item.WorkflowInstanceId.Value, out var found)
                ? found
                : new List<WorkflowStepState>();
            ApplyStages(item, states);
            item.ValuesVisible = reader.CanSeeValues(item.DepartmentId, item.Status, item.CreateBy);
            if (!item.ValuesVisible) MaskValues(item);
        }
    }

    private sealed record WorkflowStepState(Guid WorkflowInstanceId, string StepCode, string StepStatus, bool IsCurrentStep);

    private static void ApplyStages(NeedPlanResponse item, List<WorkflowStepState> states)
    {
        string Stage(string stepCode) => StageOf(states.FirstOrDefault(x => ProcurementWorkflowCodes.IsSameStep(x.StepCode, stepCode))?.StepStatus);
        var isFinal = item.Status is ProcurementStatuses.Plan.Approved or ProcurementStatuses.Plan.Superseded;

        item.HeadApprovalStatus = Stage(ProcurementWorkflowCodes.NeedPlanHeadStep);
        item.FinanceReviewStatus = Stage(ProcurementWorkflowCodes.NeedPlanFinanceStep);
        item.FinalApprovalStatus = isFinal ? NeedPlanStageStatuses.Approved : Stage(ProcurementWorkflowCodes.NeedPlanFinalStep);
        // Kode dikembalikan dalam bentuk kontrak (PBJ-RKB-0n) walau langkah sudah disunting admin (PBJ_RKB_0n).
        item.CurrentStepCode = item.Status == ProcurementStatuses.Plan.PendingApproval
            ? CanonicalStepCode(states.FirstOrDefault(x => x.IsCurrentStep)?.StepCode)
            : null;
        item.IsHeadApproved = isFinal ||
            (item.Status is ProcurementStatuses.Plan.PendingApproval or ProcurementStatuses.Plan.Rejected &&
             item.HeadApprovalStatus == NeedPlanStageStatuses.Approved);
    }

    private static string? CanonicalStepCode(string? code)
    {
        if (code == null) return null;
        foreach (var known in new[] { ProcurementWorkflowCodes.NeedPlanHeadStep, ProcurementWorkflowCodes.NeedPlanFinanceStep, ProcurementWorkflowCodes.NeedPlanFinalStep })
            if (ProcurementWorkflowCodes.IsSameStep(code, known)) return known;
        return code;
    }

    /// <summary>Status langkah Wfl → status tahap respons. Contoh: <c>InProgress</c> → <c>IN_PROGRESS</c>.</summary>
    private static string StageOf(string? stepStatus) => stepStatus switch
    {
        WorkflowValueConstants.StepStatus.Available or WorkflowValueConstants.StepStatus.InProgress => NeedPlanStageStatuses.InProgress,
        WorkflowValueConstants.StepStatus.Approved or WorkflowValueConstants.StepStatus.Completed => NeedPlanStageStatuses.Approved,
        WorkflowValueConstants.StepStatus.Returned or WorkflowValueConstants.StepStatus.RevisionRequested => NeedPlanStageStatuses.Returned,
        WorkflowValueConstants.StepStatus.Rejected => NeedPlanStageStatuses.Rejected,
        WorkflowValueConstants.StepStatus.Cancelled => NeedPlanStageStatuses.Cancelled,
        WorkflowValueConstants.StepStatus.Skipped => NeedPlanStageStatuses.Skipped,
        _ => NeedPlanStageStatuses.NotStarted
    };

    private static void MaskValues(NeedPlanResponse item)
    {
        item.EstimatedTotal = null;
        foreach (var line in item.Lines)
        {
            line.Quantity = null;
            line.EstimatedUnitPrice = null;
            line.EstimatedTotal = null;
            line.UsedByPurchaseRequest = null;
            line.AllocatedToPackage = null;
            line.RemainingForPurchaseRequest = null;
            line.OriginalQuantity = null;
            line.OriginalUnitPrice = null;
            line.OriginalTotal = null;
        }
    }

    private async Task EnsureVisibleAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var reader = await ResolveReaderAsync(user, cancellationToken);
        if (!await Visible(reader).AnyAsync(x => x.Id == id, cancellationToken))
            throw new KeyNotFoundException(NotFoundMessage);
    }

    /// <summary>
    /// PBJ-VAL-045 (PBJ-DEC-098): sumber penyetuju <c>DepartmentHead</c> membaca departemen utama pemohon pada data
    /// kepegawaian, bukan departemen rencana. Pengajuan ditolak bila keduanya berbeda agar tugas tidak jatuh ke
    /// Kepala Departemen unit lain. Contoh: Rina berunit utama IGD mengajukan rencana Rawat Inap → 422.
    /// </summary>
    private async Task EnsureRequesterDepartmentAsync(Guid userId, Guid departmentId, CancellationToken cancellationToken)
    {
        Guid? primaryDepartmentId;
        try
        {
            primaryDepartmentId = (await _humanResourceContextService.GetByUserIdAsync(userId, cancellationToken)).DepartmentId;
        }
        catch (UnauthorizedAccessException exception)
        {
            throw new ProcurementPlanningForbiddenException(exception.Message);
        }

        if (primaryDepartmentId == departmentId) return;
        var name = await _dbContext.MstDepartments.AsNoTracking()
            .Where(x => x.Id == departmentId).Select(x => x.DepartmentName).FirstOrDefaultAsync(cancellationToken) ?? "ini";
        throw new ProcurementPlanningValidationException(
            "PBJ-VAL-045",
            $"Unit rencana ({name}) berbeda dengan unit utama Anda di data kepegawaian. Ajukan dari akun yang unit utamanya {name} agar persetujuan masuk ke Kepala Departemen yang benar.");
    }

    private Task<bool> HasUnfinishedVersionAsync(Guid departmentId, int fiscalYear, Guid exceptId, CancellationToken cancellationToken)
    {
        var unfinished = ProcurementStatuses.Plan.Unfinished.ToList();
        return _dbContext.PrcNeedPlans.AsNoTracking().AnyAsync(x =>
            x.DepartmentId == departmentId && x.FiscalYear == fiscalYear && x.Id != exceptId &&
            !x.IsDelete && unfinished.Contains(x.Status), cancellationToken);
    }

    /// <summary>
    /// PBJ-VAL-042: kuantitas revisi tidak boleh di bawah yang sudah dipakai PR aktif atau dialokasikan
    /// ke rencana paket aktif. Baris yang dihapus dari revisi diperlakukan sebagai kuantitas 0.
    /// </summary>
    private async Task EnsureNotBelowUsageAsync(Guid previousVersionId, List<NeedPlanLineResponse> lines, CancellationToken cancellationToken)
    {
        var previousLines = await ProjectLines(previousVersionId).ToListAsync(cancellationToken);
        var keys = lines.Select(x => x.LineKey).Union(previousLines.Select(x => x.LineKey)).ToList();
        var usage = await _quotaService.GetUsageAsync(keys, null, cancellationToken);

        var lineNo = 0;
        foreach (var line in lines)
        {
            lineNo++;
            Check(line.LineKey, line.ItemName, line.MeasurementName, line.Quantity ?? 0, lineNo);
        }
        foreach (var removed in previousLines.Where(p => lines.All(l => l.LineKey != p.LineKey)))
            Check(removed.LineKey, removed.ItemName, removed.MeasurementName, 0, null);

        void Check(Guid key, string itemName, string unit, decimal newQuantity, int? no)
        {
            var used = usage.GetValueOrDefault(key) ?? PlanLineUsage.None;
            var floor = Math.Max(used.UsedByPurchaseRequest, used.AllocatedToPackage);
            if (newQuantity < floor)
                throw new ProcurementPlanningValidationException(
                    "PBJ-VAL-042",
                    $"Baris {itemName}: sudah dipakai {Format(floor)} {unit}, tidak bisa diturunkan ke {Format(newQuantity)}.",
                    no);
        }
    }

    private static string Format(decimal value) => value.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture);

    private async Task<string> AllocateNumberAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        try
        {
            return await _numberAllocator.AllocateAsync(
                new NumberAllocationRequest(
                    SequenceKey: ProcurementNumberSeries.NeedPlanSequenceKey,
                    Prefix: ProcurementNumberSeries.NeedPlanPrefix,
                    ResetPolicy: ProcurementNumberSeries.ResetPolicy,
                    SequenceDigits: ProcurementNumberSeries.SequenceDigits,
                    ActorUserId: actorUserId,
                    Instant: DateTimeOffset.UtcNow),
                cancellationToken);
        }
        catch (NumberSeriesAllocationException)
        {
            throw new ProcurementPlanningConflictException("PBJ-VAL-093", "Nomor rencana gagal dibuat. Silakan coba lagi.");
        }
    }

    /// <summary>Galat Wfl → PBJ-VAL-091 bila konfigurasi approval belum siap, selain itu 409 dengan pesan Wfl.</summary>
    internal static void ThrowIfApprovalFailed(ProcurementApprovalResult approval)
    {
        if (approval.Success) return;
        if (approval.ConfigurationMissing)
            throw new ProcurementPlanningConflictException(
                "PBJ-VAL-091", "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator.");
        throw new ProcurementPlanningConflictException("PBJ-VAL-091", approval.Message);
    }

    internal static string WorkflowActionOf(string documentStatus) => documentStatus switch
    {
        ProcurementStatuses.Plan.Approved => ProcurementDocumentHistoryActions.WorkflowApproved,
        ProcurementStatuses.Plan.Rejected => ProcurementDocumentHistoryActions.WorkflowRejected,
        _ => ProcurementDocumentHistoryActions.WorkflowReturned
    };

    private static Guid RequireUser(ClaimsPrincipal user)
    {
        var userId = ProcurementDataScopeService.GetUserId(user);
        if (userId == Guid.Empty)
            throw new ProcurementPlanningForbiddenException("Identitas pengguna tidak dikenali.");
        return userId;
    }

    private async Task RequirePlacementAsync(Guid userId, Guid departmentId, CancellationToken cancellationToken)
    {
        var placements = await _scopeService.GetPlacementDepartmentIdsAsync(userId, cancellationToken);
        if (!placements.Contains(departmentId))
        {
            var name = await _dbContext.MstDepartments.AsNoTracking()
                .Where(x => x.Id == departmentId).Select(x => x.DepartmentName).FirstOrDefaultAsync(cancellationToken);
            throw new ProcurementPlanningValidationException("PBJ-VAL-010", $"Anda tidak terdaftar di unit {name ?? "yang dipilih"}.");
        }
    }

    private sealed record LineValues(
        Guid? LineKey, Guid ItemId, decimal Quantity, decimal UnitPrice, decimal Total, int? NeededMonth,
        Guid? FundSourceId, string? Justification, string? Specification);

    private async Task<List<LineValues>> ValidateLinesAsync(
        List<NeedPlanLineRequest>? lines,
        IReadOnlyDictionary<Guid, PrcNeedPlanLine>? existingKeys,
        CancellationToken cancellationToken)
    {
        lines ??= new List<NeedPlanLineRequest>();
        var itemIds = lines.Select(x => x.ItemId).Distinct().ToList();
        var items = await _dbContext.MstProcurementItems.AsNoTracking()
            .Where(x => itemIds.Contains(x.Id) && !x.IsDelete)
            .Select(x => new { x.Id, x.ItemCode, x.IsActive, x.Measurement!.MeasurementName, x.Measurement.IsDecimalAllowed })
            .ToDictionaryAsync(x => x.Id, cancellationToken);
        var fundIds = lines.Where(x => x.FundSourceId.HasValue).Select(x => x.FundSourceId!.Value).Distinct().ToList();
        var activeFunds = await _dbContext.MstProcurementFundSources.AsNoTracking()
            .Where(x => fundIds.Contains(x.Id) && !x.IsDelete && x.IsActive)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var result = new List<LineValues>();
        var seenItems = new HashSet<Guid>();
        var seenKeys = new HashSet<Guid>();
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var no = index + 1;
            PrcNeedPlanLine? existing = null;
            if (line.LineKey.HasValue)
            {
                if (existingKeys == null || !existingKeys.TryGetValue(line.LineKey.Value, out existing) || !seenKeys.Add(line.LineKey.Value))
                    throw new ProcurementPlanningValidationException("PBJ-VAL-044", $"Baris {no} tidak dikenal pada rencana ini. Muat ulang rencana.", no);
                if (existing.ItemId != line.ItemId)
                    throw new ProcurementPlanningValidationException(
                        "PBJ-VAL-044", $"Barang pada baris {no} tidak dapat diganti. Hapus baris itu lalu tambah baris baru.", no);
            }

            if (!items.TryGetValue(line.ItemId, out var item) || (existing == null && !item.IsActive))
                throw new ProcurementPlanningValidationException(
                    "PBJ-VAL-005", $"Barang pada baris {no} tidak aktif di katalog. Pilih barang lain atau minta Tim Pengadaan mengaktifkannya.", no);
            if (!seenItems.Add(line.ItemId))
                throw new ProcurementPlanningValidationException("PBJ-VAL-044", $"Barang {item.ItemCode} sudah ada di rencana ini. Gabungkan jumlahnya.", no);
            if (line.Quantity <= 0)
                throw new ProcurementPlanningValidationException("PBJ-VAL-002", $"Jumlah pada baris {no} harus lebih dari 0.", no);
            ThrowIfViolated(ProcurementLineValueRules.CheckQuantity(no, line.Quantity, item.IsDecimalAllowed, item.MeasurementName));
            if (line.EstimatedUnitPrice < 0)
                throw new ProcurementPlanningValidationException("PBJ-VAL-004", "Perkiraan harga tidak boleh negatif.", no);
            ThrowIfViolated(ProcurementLineValueRules.CheckUnitPrice(no, line.EstimatedUnitPrice));
            ThrowIfViolated(ProcurementLineValueRules.CheckLineAmount(no, line.Quantity, line.EstimatedUnitPrice, out var lineTotal));
            if (line.NeededMonth is < 1 or > 12)
                throw new ProcurementPlanningValidationException("PBJ-VAL-044", $"Bulan kebutuhan baris {no} harus 1–12.", no);
            if (line.FundSourceId.HasValue && !activeFunds.Contains(line.FundSourceId.Value))
                throw new ProcurementPlanningValidationException("PBJ-VAL-011", "Pilih sumber dana yang masih aktif.", no);

            result.Add(new LineValues(
                line.LineKey,
                line.ItemId,
                line.Quantity,
                line.EstimatedUnitPrice,
                lineTotal,
                line.NeededMonth,
                line.FundSourceId,
                Clean(line.Justification, 1000, $"Alasan baris {no}"),
                Clean(line.Specification, 1000, $"Spesifikasi baris {no}")));
        }

        ThrowIfViolated(ProcurementLineValueRules.CheckDocumentTotal(result.Sum(x => x.Total)));
        return result;
    }

    private void AddLine(PrcNeedPlan plan, LineValues line, Guid lineKey, Guid actorUserId, DateTime now) =>
        _dbContext.PrcNeedPlanLines.Add(new PrcNeedPlanLine
        {
            NeedPlanId = plan.Id,
            LineKey = lineKey,
            ItemId = line.ItemId,
            Quantity = line.Quantity,
            EstimatedUnitPrice = line.UnitPrice,
            EstimatedTotal = line.Total,
            NeededMonth = line.NeededMonth,
            FundSourceId = line.FundSourceId,
            Justification = line.Justification,
            Specification = line.Specification,
            CreateDateTime = now,
            CreateBy = actorUserId
        });

    private static string? Clean(string? value, int maxLength, string label)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
            throw new ProcurementPlanningValidationException("PBJ-VAL-044", $"{label} maksimal {maxLength} karakter.");
        return trimmed;
    }

    private static void ApplyFlags(NeedPlanResponse response, bool hasUnfinishedRevision)
    {
        response.StatusLabel = ProcurementStatuses.Plan.LabelOf(response.Status);
        response.CanEdit = ProcurementStatuses.Plan.IsEditable(response.Status);
        response.CanSubmit = response.CanEdit;
        // Batal (soft) sah pada DRAFT dan RETURNED (PBJ-DEC-100).
        response.CanCancel = ProcurementStatuses.Plan.IsEditable(response.Status);
        response.CanRevise = response.Status == ProcurementStatuses.Plan.Approved && response.IsCurrentVersion && !hasUnfinishedRevision;
    }

    private IQueryable<NeedPlanLineResponse> ProjectLines(Guid planId) =>
        _dbContext.PrcNeedPlanLines.AsNoTracking()
            .Where(x => x.NeedPlanId == planId && !x.IsDelete)
            .OrderBy(x => x.Item!.ItemCode)
            .Select(x => new NeedPlanLineResponse
            {
                Id = x.Id,
                LineKey = x.LineKey,
                ItemId = x.ItemId,
                ItemCode = x.Item!.ItemCode,
                ItemName = x.Item.ItemName,
                ProcurementTypeCode = x.Item.ProcurementType!.TypeCode,
                ItemCategoryId = x.Item.ItemCategoryId,
                ItemCategoryName = x.Item.ItemCategory!.CategoryName,
                MeasurementName = x.Item.Measurement!.MeasurementName,
                IsDecimalAllowed = x.Item.Measurement.IsDecimalAllowed,
                Quantity = x.Quantity,
                EstimatedUnitPrice = x.EstimatedUnitPrice,
                EstimatedTotal = x.EstimatedTotal,
                NeededMonth = x.NeededMonth,
                FundSourceId = x.FundSourceId,
                FundSourceName = x.FundSource != null ? x.FundSource.FundSourceName : null,
                Justification = x.Justification,
                Specification = x.Specification
            });

    private IQueryable<NeedPlanResponse> Project(IQueryable<PrcNeedPlan> query) =>
        query.Select(x => new NeedPlanResponse
        {
            Id = x.Id,
            PlanNumber = x.PlanNumber,
            FiscalYear = x.FiscalYear,
            DepartmentId = x.DepartmentId,
            DepartmentName = x.Department!.DepartmentName,
            VersionNo = x.VersionNo,
            PreviousVersionId = x.PreviousVersionId,
            IsCurrentVersion = x.IsCurrentVersion,
            Status = x.Status,
            RevisionReason = x.RevisionReason,
            EstimatedTotal = x.EstimatedTotal,
            LineCount = x.Lines.Count(l => !l.IsDelete),
            SubmissionCount = x.SubmissionCount,
            WorkflowInstanceId = x.WorkflowInstanceId,
            SubmittedAt = x.SubmittedAt,
            ApprovedAt = x.ApprovedAt,
            RowVersion = x.RowVersion,
            CreateBy = x.CreateBy,
            CreatedByName = _dbContext.Users.Where(u => u.Id == x.CreateBy).Select(u => u.DisplayName).FirstOrDefault(),
            CreateDateTime = x.CreateDateTime,
            UpdateDateTime = x.UpdateDateTime
        });

    private Task AuditAsync(string action, PrcNeedPlan entity, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, "Perubahan rencana kebutuhan pengadaan.", new
        {
            EntityId = entity.Id,
            entity.Status,
            entity.VersionNo,
            ActorUserId = actorUserId
        });
}

/// <summary>Penyedia akses lampiran untuk rencana kebutuhan (BE-PBJ-009).</summary>
public sealed class NeedPlanAttachmentAccessProvider : IProcurementDocumentAccessProvider
{
    private readonly ProcurementNeedPlanService _service;

    public NeedPlanAttachmentAccessProvider(ProcurementNeedPlanService service) => _service = service;

    public string DocumentType => ProcurementDocumentTypes.NeedPlan;

    public Task<ProcurementDocumentAccessLevel> GetAccessAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _service.GetAccessLevelAsync(user, documentId, cancellationToken);

    /// <summary>Lampiran mengikuti aturan angka rencana (PBJ-DEC-104, BE-PBJ-015).</summary>
    public Task<bool> CanReadAttachmentsAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _service.CanReadValuesAsync(user, documentId, cancellationToken);

    /// <summary>Sebab penolakan ubah lampiran rencana kebutuhan (BE-PBJ-018, PBJ-DEC-152).</summary>
    public Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _service.GetAttachmentEditDenialAsync(user, documentId, cancellationToken);
}

/// <summary>Penerap status Wfl untuk rencana kebutuhan (<c>PBJ_NEED_PLAN</c>, BE-PBJ-009).</summary>
/// <remarks>
/// Service diambil saat dipanggil, bukan lewat konstruktor: service rencana memakai gerbang approval
/// → <c>WorkflowService</c> → penangan lifecycle → penerap ini, sehingga injeksi langsung membentuk
/// lingkaran dependensi.
/// </remarks>
public sealed class NeedPlanWorkflowStatusApplier : IProcurementWorkflowStatusApplier
{
    private readonly IServiceProvider _serviceProvider;

    public NeedPlanWorkflowStatusApplier(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public string DocumentType => ProcurementDocumentTypes.NeedPlan;

    public Task<WorkflowReferenceLifecycleSynchronizationResult> ApplyAsync(
        TrxWorkflowInstance workflow, Guid actorUserId, CancellationToken cancellationToken) =>
        _serviceProvider.GetRequiredService<ProcurementNeedPlanService>()
            .ApplyWorkflowStatusAsync(workflow, actorUserId, cancellationToken);
}

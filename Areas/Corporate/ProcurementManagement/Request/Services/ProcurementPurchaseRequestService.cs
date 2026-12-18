using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Planning.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Request.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Request.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Request.Services;

/// <summary>
/// Permintaan pengadaan (PR) — draf, daftar, ringkasan, detail, riwayat (BE-PBJ-006;
/// <c>state-transition-matrix.md</c> bagian 1, <c>validation-matrix.md</c> bagian 1).
/// </summary>
/// <remarks>
/// <para><b>Cakupan unit (PBJ-DEC-020/036).</b> Setiap query disaring
/// <see cref="ProcurementDataScopeService"/> dengan resource <c>ProcurementRequest</c>. PR di luar
/// cakupan dijawab 404, bukan 403, agar keberadaannya tidak bocor. Contoh: pengguna IGD membuka
/// tautan PR Radiologi → "Pengajuan tidak ditemukan atau bukan milik unit Anda."</para>
/// <para><b>Membuat PR</b> hanya untuk unit penempatan pengusul sendiri (PBJ-VAL-010), walaupun
/// pengguna boleh melihat semua unit.</para>
/// <para><b>Mengubah draf</b> hanya oleh pembuatnya, saat <c>DRAFT</c>/<c>RETURNED</c>, dengan
/// <c>ExpectedRowVersion</c> yang cocok. Baris lama ditandai terhapus (tidak dihapus fisik) dan
/// baris baru ditulis, sehingga riwayat isi tetap dapat ditelusuri.</para>
/// <para><b>Ajukan (BE-PBJ-007).</b> Nomor <c>PR-…</c> dialokasikan saat pertama diajukan. Kuantitas tiap
/// baris dibagi dalam/luar rencana terhadap sisa baris rencana berlaku, di bawah kunci per
/// <c>LineKey</c> (PBJ-DEC-029). Contoh: sisa rencana 4, diminta 6 → dalam rencana 4, luar rencana 2,
/// dan baris itu wajib beralasan (PBJ-VAL-009).</para>
/// <para><b>Batal dan tarik (BE-PBJ-007).</b> PR <c>DRAFT</c>/<c>SUBMITTED</c>/<c>RETURNED</c> dibatalkan
/// langsung; PR <c>PENDING_APPROVAL</c> ditarik lewat Wfl lebih dulu. Verifikasi ada di
/// <c>ProcurementPurchaseRequestVerificationService</c> (BE-PBJ-008).</para>
/// </remarks>
public sealed class ProcurementPurchaseRequestService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Request";
    private const string NotFoundMessage = "Pengajuan tidak ditemukan atau bukan milik unit Anda.";

    private static readonly IReadOnlyDictionary<string, string> StatusLabels = new Dictionary<string, string>
    {
        [ProcurementStatuses.PurchaseRequest.Draft] = "Draf",
        [ProcurementStatuses.PurchaseRequest.Submitted] = "Menunggu Verifikasi",
        [ProcurementStatuses.PurchaseRequest.Returned] = "Dikembalikan",
        [ProcurementStatuses.PurchaseRequest.PendingApproval] = "Menunggu Persetujuan",
        [ProcurementStatuses.PurchaseRequest.Approved] = "Disetujui",
        [ProcurementStatuses.PurchaseRequest.FulfilledFromStock] = "Dipenuhi dari Stok",
        [ProcurementStatuses.PurchaseRequest.Rejected] = "Ditolak",
        [ProcurementStatuses.PurchaseRequest.Cancelled] = "Dibatalkan",
        [ProcurementStatuses.PurchaseRequest.ConvertedToPackage] = "Masuk Paket"
    };

    private const string InvalidTransitionMessage = "Status pengajuan tidak memungkinkan tindakan ini.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";
    private const string AttachmentInProcessMessage =
        "Pengajuan sedang diproses; lampiran hanya dapat diubah saat pengajuan Draf atau Dikembalikan.";

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementDataScopeService _scopeService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly ProcurementPlanQuotaService _quotaService;
    private readonly ProcurementApprovalGateway _approvalGateway;
    private readonly NumberSeriesAllocator _numberAllocator;
    private readonly LoggerService _loggerService;

    public ProcurementPurchaseRequestService(
        ApplicationDbContext dbContext,
        ProcurementDataScopeService scopeService,
        ProcurementDocumentHistoryWriter historyWriter,
        ProcurementPlanQuotaService quotaService,
        ProcurementApprovalGateway approvalGateway,
        NumberSeriesAllocator numberAllocator,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _scopeService = scopeService;
        _historyWriter = historyWriter;
        _quotaService = quotaService;
        _approvalGateway = approvalGateway;
        _numberAllocator = numberAllocator;
        _loggerService = loggerService;
    }

    public static bool IsEditableStatus(string status) =>
        status == ProcurementStatuses.PurchaseRequest.Draft ||
        status == ProcurementStatuses.PurchaseRequest.Returned;

    // ------------------------------------------------------------------ baca

    public PurchaseRequestFilterMetadataResponse GetFilterMetadata() => new()
    {
        DefaultFilter = new PurchaseRequestQuery(),
        StatusOptions = StatusLabels.Select(x => new PurchaseRequestOptionValue { Value = x.Key, Label = x.Value }).ToList(),
        UrgencyOptions =
        [
            new() { Value = ProcurementUrgencyLevels.Normal, Label = "Biasa" },
            new() { Value = ProcurementUrgencyLevels.Urgent, Label = "Mendesak" }
        ],
        SortOptions =
        [
            new() { Value = "createdAt", Label = "Tanggal dibuat" },
            new() { Value = "requestNumber", Label = "Nomor PR" },
            new() { Value = "neededByDate", Label = "Tanggal dibutuhkan" },
            new() { Value = "purchaseTotal", Label = "Nilai beli" },
            new() { Value = "urgency", Label = "Mendesak lebih dulu" }
        ]
    };

    public async Task<PurchaseRequestSummaryResponse> GetSummaryAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var query = await ScopedAsync(user, cancellationToken);
        var byStatus = await query
            .GroupBy(x => x.Status)
            .Select(g => new PurchaseRequestStatusCount { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return new PurchaseRequestSummaryResponse
        {
            Total = byStatus.Sum(x => x.Count),
            Urgent = await query.CountAsync(x => x.UrgencyLevel == ProcurementUrgencyLevels.Urgent, cancellationToken),
            OutOfPlan = await query.CountAsync(x => x.IsOutOfPlan, cancellationToken),
            OverBudget = await query.CountAsync(x => x.IsOverBudget, cancellationToken),
            ByStatus = byStatus.OrderBy(x => x.Status).ToList()
        };
    }

    public async Task<PagedResult<PurchaseRequestListItem>> GetPagedAsync(
        ClaimsPrincipal user, PurchaseRequestQuery request, CancellationToken cancellationToken)
    {
        // Rentang tanggal dan Periode (PBJ-DEC-055); galat rentang kini PBJ-VAL-094, bukan PBJ-VAL-007.
        var period = ProcurementPeriodFilter.Resolve(request.StartDate, request.EndDate, request.CustomPeriod);
        var query = (await ScopedAsync(user, cancellationToken)).WhereCreatedWithin(period);
        if (!string.IsNullOrWhiteSpace(request.Status)) query = query.Where(x => x.Status == request.Status.Trim());
        if (request.DepartmentId.HasValue) query = query.Where(x => x.DepartmentId == request.DepartmentId.Value);
        if (request.FiscalYear.HasValue) query = query.Where(x => x.FiscalYear == request.FiscalYear.Value);
        if (!string.IsNullOrWhiteSpace(request.UrgencyLevel)) query = query.Where(x => x.UrgencyLevel == request.UrgencyLevel.Trim());
        if (request.IsOutOfPlan.HasValue) query = query.Where(x => x.IsOutOfPlan == request.IsOutOfPlan.Value);
        if (request.IsOverBudget.HasValue) query = query.Where(x => x.IsOverBudget == request.IsOverBudget.Value);
        if (request.MineOnly == true)
        {
            var userId = ProcurementDataScopeService.GetUserId(user);
            query = query.Where(x => x.RequesterUserId == userId);
        }
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x => x.RequestNumber != null && x.RequestNumber.ToUpper().Contains(search));
        }

        var descending = !string.Equals(request.SortDirection, "asc", StringComparison.OrdinalIgnoreCase);
        query = (request.SortBy ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "requestnumber" => descending ? query.OrderByDescending(x => x.RequestNumber) : query.OrderBy(x => x.RequestNumber),
            "neededbydate" => descending ? query.OrderByDescending(x => x.NeededByDate) : query.OrderBy(x => x.NeededByDate),
            "purchasetotal" => descending ? query.OrderByDescending(x => x.PurchaseTotal) : query.OrderBy(x => x.PurchaseTotal),
            // Mendesak lebih dulu, lalu yang paling lama menunggu (antrean verifikasi).
            "urgency" => query.OrderBy(x => x.UrgencyLevel == ProcurementUrgencyLevels.Urgent ? 0 : 1)
                .ThenBy(x => x.SubmittedAt ?? x.CreateDateTime),
            _ => descending ? query.OrderByDescending(x => x.CreateDateTime) : query.OrderBy(x => x.CreateDateTime)
        };

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(x => new PurchaseRequestListItem
            {
                Id = x.Id,
                RequestNumber = x.RequestNumber,
                DepartmentId = x.DepartmentId,
                DepartmentName = x.Department!.DepartmentName,
                RequesterUserId = x.RequesterUserId,
                RequesterName = _dbContext.Users.Where(u => u.Id == x.RequesterUserId).Select(u => u.DisplayName).FirstOrDefault(),
                FiscalYear = x.FiscalYear,
                NeededByDate = x.NeededByDate,
                UrgencyLevel = x.UrgencyLevel,
                UrgencyDeadline = x.UrgencyDeadline,
                Status = x.Status,
                IsOutOfPlan = x.IsOutOfPlan,
                IsOverBudget = x.IsOverBudget,
                RequestedTotal = x.RequestedTotal,
                PurchaseTotal = x.PurchaseTotal,
                LineCount = x.Lines.Count(l => !l.IsDelete),
                SubmittedAt = x.SubmittedAt,
                CreateDateTime = x.CreateDateTime,
                LastActionCode = _dbContext.PrcDocumentHistories
                    .Where(h => h.DocumentType == ProcurementDocumentTypes.PurchaseRequest && h.DocumentId == x.Id)
                    .OrderByDescending(h => h.OccurredAt).Select(h => h.ActionCode).FirstOrDefault(),
                LastActionAt = _dbContext.PrcDocumentHistories
                    .Where(h => h.DocumentType == ProcurementDocumentTypes.PurchaseRequest && h.DocumentId == x.Id)
                    .OrderByDescending(h => h.OccurredAt).Select(h => (DateTimeOffset?)h.OccurredAt).FirstOrDefault(),
                LastActorName = _dbContext.PrcDocumentHistories
                    .Where(h => h.DocumentType == ProcurementDocumentTypes.PurchaseRequest && h.DocumentId == x.Id)
                    .OrderByDescending(h => h.OccurredAt)
                    .Select(h => _dbContext.Users.Where(u => u.Id == h.ActorUserId).Select(u => u.DisplayName).FirstOrDefault())
                    .FirstOrDefault()
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<PurchaseRequestListItem>
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalData = total,
            TotalPage = request.PageSize <= 0 ? 0 : (int)Math.Ceiling(total / (double)request.PageSize),
            Items = items
        };
    }

    public async Task<PurchaseRequestResponse> GetByIdAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var query = await ScopedAsync(user, cancellationToken);
        var response = await Project(query.Where(x => x.Id == id)).FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException(NotFoundMessage);

        response.Lines = await _dbContext.PrcPurchaseRequestLines.AsNoTracking()
            .Where(x => x.PurchaseRequestId == id && !x.IsDelete)
            .OrderBy(x => x.LineNo)
            .Select(x => new PurchaseRequestLineResponse
            {
                Id = x.Id,
                LineNo = x.LineNo,
                ItemId = x.ItemId,
                ItemCode = x.Item!.ItemCode,
                ItemName = x.Item.ItemName,
                ProcurementTypeCode = x.Item.ProcurementType!.TypeCode,
                ItemCategoryId = x.Item.ItemCategoryId,
                ItemCategoryName = x.Item.ItemCategory!.CategoryName,
                MeasurementName = x.Item.Measurement!.MeasurementName,
                IsDecimalAllowed = x.Item.Measurement.IsDecimalAllowed,
                Specification = x.Specification,
                RequestedQuantity = x.RequestedQuantity,
                EstimatedUnitPrice = x.EstimatedUnitPrice,
                RequestedAmount = Math.Round(x.RequestedQuantity * x.EstimatedUnitPrice, 2),
                NeedPlanLineKey = x.NeedPlanLineKey,
                InPlanQuantity = x.InPlanQuantity,
                OutOfPlanQuantity = x.OutOfPlanQuantity,
                OutOfPlanReason = x.OutOfPlanReason,
                StockAvailableQuantity = x.StockAvailableQuantity,
                StockFulfilledQuantity = x.StockFulfilledQuantity,
                StockSourceNote = x.StockSourceNote,
                StockCheckedAt = x.StockCheckedAt,
                PurchaseQuantity = x.PurchaseQuantity,
                PurchaseAmount = x.PurchaseAmount,
                PackageId = x.PackageId
            })
            .ToListAsync(cancellationToken);

        ApplyFlags(response, ProcurementDataScopeService.GetUserId(user));
        return response;
    }

    /// <summary>Kelayakan aksi untuk menyembunyikan tombol; izin dan kelayakan tetap diperiksa ulang tiap endpoint.</summary>
    internal static void ApplyFlags(PurchaseRequestResponse response, Guid userId)
    {
        var isRequester = response.RequesterUserId == userId;
        var status = response.Status;
        response.CanEdit = IsEditableStatus(status) && isRequester;
        response.CanSubmit = response.CanEdit;
        response.CanCancel = isRequester &&
            (status == ProcurementStatuses.PurchaseRequest.Draft ||
             status == ProcurementStatuses.PurchaseRequest.Submitted ||
             status == ProcurementStatuses.PurchaseRequest.Returned);
        response.CanWithdraw = isRequester && status == ProcurementStatuses.PurchaseRequest.PendingApproval;
        response.CanVerify = !isRequester && status == ProcurementStatuses.PurchaseRequest.Submitted;
        response.CanCancelApproved = status == ProcurementStatuses.PurchaseRequest.Approved;
    }

    /// <summary>
    /// Baris rencana berlaku untuk unit × tahun (opsional satu barang) beserta sisanya, untuk dipilih
    /// pada baris PR. Unit di luar cakupan pengguna dijawab 404.
    /// </summary>
    public async Task<List<PlanLineQuotaResponse>> GetPlanLineOptionsAsync(
        ClaimsPrincipal user, PlanLineOptionsQuery request, CancellationToken cancellationToken)
    {
        var scope = await _scopeService.ResolveAsync(user, ProcurementPermissions.PurchaseRequestResource, cancellationToken);
        if (!scope.CanSee(request.DepartmentId))
            throw new KeyNotFoundException("Unit tidak ditemukan atau di luar cakupan Anda.");

        var options = await _quotaService.GetOptionsAsync(request.DepartmentId, request.FiscalYear, request.ItemId, cancellationToken);
        return options.Select(x => new PlanLineQuotaResponse
        {
            LineKey = x.Line.LineKey,
            NeedPlanId = x.Line.NeedPlanId,
            PlanNumber = x.Line.PlanNumber,
            VersionNo = x.Line.VersionNo,
            DepartmentId = x.Line.DepartmentId,
            DepartmentName = x.Line.DepartmentName,
            FiscalYear = x.Line.FiscalYear,
            ItemId = x.Line.ItemId,
            ItemCode = x.Line.ItemCode,
            ItemName = x.Line.ItemName,
            MeasurementName = x.Line.MeasurementName,
            PlannedQuantity = x.Line.Quantity,
            UsedQuantity = x.Usage.UsedByPurchaseRequest,
            RemainingQuantity = Math.Max(0, x.Line.Quantity - x.Usage.UsedByPurchaseRequest),
            EstimatedUnitPrice = x.Line.EstimatedUnitPrice
        }).ToList();
    }

    public async Task<List<DocumentHistoryResponse>> GetStatusHistoryAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var query = await ScopedAsync(user, cancellationToken);
        if (!await query.AnyAsync(x => x.Id == id, cancellationToken))
            throw new KeyNotFoundException(NotFoundMessage);
        return await _historyWriter.ReadAsync(ProcurementDocumentTypes.PurchaseRequest, id, cancellationToken);
    }

    /// <summary>
    /// Hak atas PR untuk lampiran: tidak terlihat → None; pembuat saat DRAFT/RETURNED → Edit;
    /// selain itu → Read.
    /// </summary>
    public async Task<ProcurementDocumentAccessLevel> GetAccessLevelAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var query = await ScopedAsync(user, cancellationToken);
        var row = await query.Where(x => x.Id == id)
            .Select(x => new { x.Status, x.RequesterUserId })
            .FirstOrDefaultAsync(cancellationToken);
        if (row == null) return ProcurementDocumentAccessLevel.None;
        return IsEditableStatus(row.Status) && row.RequesterUserId == ProcurementDataScopeService.GetUserId(user)
            ? ProcurementDocumentAccessLevel.Edit
            : ProcurementDocumentAccessLevel.Read;
    }

    /// <summary>
    /// Sebab penolakan ubah lampiran PR (BE-PBJ-018; PBJ-DEC-152, PBJ-PP-VAL 1.4 bagian 3.1). Keadaan diperiksa lebih
    /// dulu (PBJ-ASM-010): diajukan atau menunggu persetujuan → sedang diproses; DRAFT/RETURNED → bukan pengusul;
    /// selain itu → sudah final. "Final" di sini sengaja lebih luas dari <c>ProcurementStatuses.PurchaseRequest.Final</c>
    /// siklus hidup: PR APPROVED atau CONVERTED_TO_PACKAGE sudah terkunci isinya (02-backend amandemen 14 Desember, catatan 2).
    /// </summary>
    public async Task<ProcurementAttachmentEditDenial> GetAttachmentEditDenialAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var query = await ScopedAsync(user, cancellationToken);
        var status = await query.Where(x => x.Id == id).Select(x => x.Status).FirstOrDefaultAsync(cancellationToken);
        if (status == ProcurementStatuses.PurchaseRequest.Submitted || status == ProcurementStatuses.PurchaseRequest.PendingApproval)
            return ProcurementAttachmentEditDenial.OutsideWindow(AttachmentInProcessMessage);
        if (status != null && IsEditableStatus(status))
            return ProcurementAttachmentEditDenial.NotPermitted;
        return ProcurementAttachmentEditDenial.Final;
    }

    // ------------------------------------------------------------------ tulis

    public async Task<PurchaseRequestResponse> CreateAsync(ClaimsPrincipal user, CreatePurchaseRequestRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = RequireUser(user);
        await RequirePlacementAsync(actorUserId, request.DepartmentId, cancellationToken);
        var header = await ValidateHeaderAsync(request, cancellationToken);
        var lines = await ValidateLinesAsync(request.Lines, cancellationToken);

        var now = DateTime.UtcNow;
        var entity = new PrcPurchaseRequest
        {
            DepartmentId = request.DepartmentId,
            RequesterUserId = actorUserId,
            Status = ProcurementStatuses.PurchaseRequest.Draft,
            CreateDateTime = now,
            CreateBy = actorUserId
        };
        ApplyHeader(entity, request, header);
        AddLines(entity, lines, actorUserId, now);

        _dbContext.PrcPurchaseRequests.Add(entity);
        _historyWriter.Record(
            ProcurementDocumentTypes.PurchaseRequest, entity.Id, null, ProcurementDocumentHistoryActions.Create,
            null, entity.Status, null, new { entity.RequestedTotal, LineCount = lines.Count },
            actorUserId, DateTimeOffset.UtcNow);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await AuditAsync("PurchaseRequest.Create", entity, actorUserId);
        return await GetByIdAsync(user, entity.Id, cancellationToken);
    }

    public async Task<PurchaseRequestResponse> UpdateAsync(ClaimsPrincipal user, Guid id, UpdatePurchaseRequestRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = RequireUser(user);
        var query = await ScopedAsync(user, cancellationToken);
        if (!await query.AnyAsync(x => x.Id == id, cancellationToken))
            throw new KeyNotFoundException(NotFoundMessage);

        var entity = await _dbContext.PrcPurchaseRequests
            .Include(x => x.Lines.Where(l => !l.IsDelete))
            .FirstAsync(x => x.Id == id, cancellationToken);

        if (!IsEditableStatus(entity.Status))
            throw new ProcurementRequestConflictException("PBJ-VAL-093", "Status pengajuan tidak memungkinkan tindakan ini.");
        if (entity.RequesterUserId != actorUserId)
            throw new ProcurementRequestForbiddenException("Hanya pembuat pengajuan yang dapat mengubahnya.");
        if (entity.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementRequestConflictException("PBJ-VAL-090", "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.");
        if (request.DepartmentId != entity.DepartmentId)
            await RequirePlacementAsync(actorUserId, request.DepartmentId, cancellationToken);

        var header = await ValidateHeaderAsync(request, cancellationToken);
        var lines = await ValidateLinesAsync(request.Lines, cancellationToken);

        var now = DateTime.UtcNow;

        // Dua tahap dalam satu transaksi: baris lama ditandai terhapus dan versi kepala diganti lebih
        // dulu, baru baris pengganti ditulis. Urutan ini menjaga indeks unik (PR, nomor baris) yang
        // hanya berlaku untuk baris hidup, dan RowVersion pada tahap pertama menolak simpanan basi.
        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (var old in entity.Lines.ToList())
            {
                old.IsDelete = true;
                old.DeleteDateTime = now;
                old.DeleteBy = actorUserId;
            }

            entity.DepartmentId = request.DepartmentId;
            ApplyHeader(entity, request, header);
            entity.RowVersion = Guid.NewGuid();
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);

            AddLines(entity, lines, actorUserId, now);
            _historyWriter.Record(
                ProcurementDocumentTypes.PurchaseRequest, entity.Id, entity.RequestNumber, ProcurementDocumentHistoryActions.Update,
                entity.Status, entity.Status, null, new { entity.RequestedTotal, LineCount = lines.Count },
                actorUserId, DateTimeOffset.UtcNow);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProcurementRequestConflictException("PBJ-VAL-090", "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.");
        }

        await AuditAsync("PurchaseRequest.Update", entity, actorUserId);
        return await GetByIdAsync(user, entity.Id, cancellationToken);
    }

    /// <summary>
    /// Ajukan PR (<c>DRAFT</c>/<c>RETURNED</c> → <c>SUBMITTED</c>): validasi PBJ-VAL-001..012, alokasi nomor
    /// saat pertama, dan pembagian dalam/luar rencana di bawah kunci per baris rencana (BE-PBJ-007).
    /// Pemanggilan ulang dengan <c>Idempotency-Key</c> yang sama mengembalikan hasil pertama.
    /// </summary>
    public async Task<PurchaseRequestResponse> SubmitAsync(
        ClaimsPrincipal user, Guid id, string? idempotencyKey, CancellationToken cancellationToken)
    {
        var actorUserId = RequireUser(user);
        await EnsureVisibleAsync(user, id, cancellationToken);
        if (await _historyWriter.HasIdempotencyKeyAsync(
                ProcurementDocumentTypes.PurchaseRequest, id, ProcurementDocumentHistoryActions.Submit, idempotencyKey, cancellationToken))
            return await GetByIdAsync(user, id, cancellationToken);

        var pr = await _dbContext.PrcPurchaseRequests.AsNoTracking()
            .Include(x => x.Lines.Where(l => !l.IsDelete))
            .FirstAsync(x => x.Id == id, cancellationToken);
        if (pr.RequesterUserId != actorUserId)
            throw new ProcurementRequestForbiddenException("Hanya pembuat pengajuan yang dapat mengajukannya.");
        if (!IsEditableStatus(pr.Status))
            throw new ProcurementRequestConflictException("PBJ-VAL-093", InvalidTransitionMessage);

        var lines = pr.Lines.OrderBy(x => x.LineNo).ToList();
        await ValidateSubmissionAsync(pr, lines, actorUserId, cancellationToken);
        // Pemeriksaan awal tanpa kunci agar galat PBJ-VAL-009 tidak menghanguskan nomor; diulang di bawah kunci.
        await SplitAgainstPlanAsync(pr, lines, apply: false, cancellationToken);

        // Wfl dulu: instance lama yang dikembalikan penyetuju ditutup sebelum PR diajukan ulang.
        var closed = await _approvalGateway.CloseReturnedAsync(pr.WorkflowInstanceId, "PR diajukan ulang setelah diperbaiki.", cancellationToken);
        if (!closed.Success)
            throw new ProcurementRequestConflictException("PBJ-VAL-093", closed.Message);

        var requestNumber = pr.RequestNumber ?? await AllocateNumberAsync(actorUserId, cancellationToken);
        var keys = lines.Where(x => x.NeedPlanLineKey.HasValue).Select(x => x.NeedPlanLineKey!.Value).ToList();

        await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await _quotaService.LockAsync(keys, cancellationToken);
            var entity = await _dbContext.PrcPurchaseRequests
                .Include(x => x.Lines.Where(l => !l.IsDelete))
                .FirstAsync(x => x.Id == id, cancellationToken);
            if (entity.RowVersion != pr.RowVersion || !IsEditableStatus(entity.Status))
                throw new ProcurementRequestConflictException("PBJ-VAL-090", StaleMessage);

            var trackedLines = entity.Lines.OrderBy(x => x.LineNo).ToList();
            var outOfPlan = await SplitAgainstPlanAsync(entity, trackedLines, apply: true, cancellationToken);

            var fromStatus = entity.Status;
            var now = DateTimeOffset.UtcNow;
            entity.RequestNumber = requestNumber;
            entity.Status = ProcurementStatuses.PurchaseRequest.Submitted;
            entity.SubmissionCount += 1;
            entity.SubmittedAt = now;
            entity.IsOutOfPlan = outOfPlan;
            // Pengajuan ulang menuntut verifikasi ulang: hasil cek stok dan nilai beli lama dikosongkan.
            entity.PurchaseTotal = 0;
            entity.IsOverBudget = false;
            entity.OverBudgetAmount = 0;
            entity.VerifiedAt = null;
            entity.VerifiedByUserId = null;
            foreach (var line in trackedLines)
            {
                line.StockAvailableQuantity = null;
                line.StockFulfilledQuantity = null;
                line.StockSourceNote = null;
                line.StockCheckedAt = null;
                line.StockCheckedByUserId = null;
                line.PurchaseQuantity = 0;
                line.PurchaseAmount = 0;
            }
            entity.RowVersion = Guid.NewGuid();
            entity.UpdateDateTime = now.UtcDateTime;
            entity.UpdateBy = actorUserId;
            _historyWriter.Record(
                ProcurementDocumentTypes.PurchaseRequest, entity.Id, requestNumber, ProcurementDocumentHistoryActions.Submit,
                fromStatus, entity.Status, null,
                new
                {
                    idempotencyKey = idempotencyKey?.Trim(),
                    entity.RequestedTotal,
                    entity.SubmissionCount,
                    InPlanQuantity = trackedLines.Sum(x => x.InPlanQuantity),
                    OutOfPlanQuantity = trackedLines.Sum(x => x.OutOfPlanQuantity)
                },
                actorUserId, now);
            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            await AuditAsync("PurchaseRequest.Submit", entity, actorUserId);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProcurementRequestConflictException("PBJ-VAL-090", StaleMessage);
        }

        return await GetByIdAsync(user, id, cancellationToken);
    }

    /// <summary>
    /// Batal oleh pengusul (<c>DRAFT</c>/<c>SUBMITTED</c>/<c>RETURNED</c> → <c>CANCELLED</c>) atau tarik
    /// dari persetujuan (<c>PENDING_APPROVAL</c> → instance Wfl <c>Withdrawn</c> → <c>CANCELLED</c>).
    /// </summary>
    public async Task<PurchaseRequestResponse> CancelAsync(
        ClaimsPrincipal user, Guid id, CancelPurchaseRequestRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = RequireUser(user);
        await EnsureVisibleAsync(user, id, cancellationToken);

        var pr = await _dbContext.PrcPurchaseRequests.AsNoTracking().FirstAsync(x => x.Id == id, cancellationToken);
        if (pr.RequesterUserId != actorUserId)
            throw new ProcurementRequestForbiddenException("Hanya pembuat pengajuan yang dapat membatalkannya.");

        var reason = Trim(request.Reason, 1000, "Alasan pembatalan");
        var isWithdraw = pr.Status == ProcurementStatuses.PurchaseRequest.PendingApproval;
        var cancellable = pr.Status == ProcurementStatuses.PurchaseRequest.Draft ||
                          pr.Status == ProcurementStatuses.PurchaseRequest.Submitted ||
                          pr.Status == ProcurementStatuses.PurchaseRequest.Returned;
        if (!isWithdraw && !cancellable)
            throw new ProcurementRequestConflictException("PBJ-VAL-093", InvalidTransitionMessage);
        if (reason == null && (pr.RequestNumber != null || isWithdraw))
            throw new ProcurementRequestValidationException("PBJ-VAL-030", "Alasan wajib diisi.");

        // Wfl dulu: tarik instance yang sedang berjalan, atau tutup instance yang dikembalikan penyetuju.
        if (isWithdraw)
        {
            if (!pr.WorkflowInstanceId.HasValue)
                throw new ProcurementRequestConflictException("PBJ-VAL-093", InvalidTransitionMessage);
            var withdrawn = await _approvalGateway.WithdrawAsync(pr.WorkflowInstanceId.Value, reason!, cancellationToken);
            if (!withdrawn.Success)
                throw new ProcurementRequestConflictException("PBJ-VAL-093", withdrawn.Message);
        }
        else
        {
            var closed = await _approvalGateway.CloseReturnedAsync(pr.WorkflowInstanceId, reason ?? "PR dibatalkan pengusul.", cancellationToken);
            if (!closed.Success)
                throw new ProcurementRequestConflictException("PBJ-VAL-093", closed.Message);
        }

        // Penerap status Wfl mungkin sudah membatalkan PR saat penarikan disinkronkan; bila belum, dibatalkan di sini.
        var entity = await _dbContext.PrcPurchaseRequests.FirstAsync(x => x.Id == id, cancellationToken);
        await _dbContext.Entry(entity).ReloadAsync(cancellationToken);
        if (entity.Status != ProcurementStatuses.PurchaseRequest.Cancelled)
        {
            if (entity.Status != pr.Status)
                throw new ProcurementRequestConflictException("PBJ-VAL-090", StaleMessage);
            var now = DateTimeOffset.UtcNow;
            entity.Status = ProcurementStatuses.PurchaseRequest.Cancelled;
            entity.CancelReason = reason;
            entity.ClosedAt = now;
            entity.RowVersion = Guid.NewGuid();
            entity.UpdateDateTime = now.UtcDateTime;
            entity.UpdateBy = actorUserId;
            _historyWriter.Record(
                ProcurementDocumentTypes.PurchaseRequest, entity.Id, entity.RequestNumber,
                isWithdraw ? ProcurementDocumentHistoryActions.Withdraw : ProcurementDocumentHistoryActions.Cancel,
                pr.Status, entity.Status, reason, null, actorUserId, now, isWithdraw ? pr.WorkflowInstanceId : null);
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new ProcurementRequestConflictException("PBJ-VAL-090", StaleMessage);
            }
        }

        await AuditAsync(isWithdraw ? "PurchaseRequest.Withdraw" : "PurchaseRequest.Cancel", entity, actorUserId);
        return await GetByIdAsync(user, id, cancellationToken);
    }

    // ------------------------------------------------------------------ bantuan

    private async Task EnsureVisibleAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var query = await ScopedAsync(user, cancellationToken);
        if (!await query.AnyAsync(x => x.Id == id, cancellationToken))
            throw new KeyNotFoundException(NotFoundMessage);
    }

    /// <summary>PBJ-VAL-001..008, 010..012 saat diajukan. PBJ-VAL-009 diperiksa bersama pembagian rencana.</summary>
    private async Task ValidateSubmissionAsync(
        PrcPurchaseRequest pr, List<PrcPurchaseRequestLine> lines, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (lines.Count == 0)
            throw new ProcurementRequestValidationException("PBJ-VAL-001", "Pengajuan harus berisi minimal satu barang atau jasa.");

        var itemIds = lines.Select(x => x.ItemId).Distinct().ToList();
        var items = await _dbContext.MstProcurementItems.AsNoTracking()
            .Where(x => itemIds.Contains(x.Id) && !x.IsDelete)
            .Select(x => new { x.Id, x.ItemCode, x.IsActive, x.Measurement!.MeasurementName, x.Measurement.IsDecimalAllowed })
            .ToDictionaryAsync(x => x.Id, cancellationToken);
        // Baris tersimpan diperiksa ulang dengan aturan isian (PBJ-VAL-003/013/014/015), sehingga draf lama yang
        // melanggar tertahan sebelum masuk verifikasi. Nomor baris = LineNo.
        decimal total = 0;
        foreach (var line in lines)
        {
            if (line.RequestedQuantity <= 0)
                throw new ProcurementRequestValidationException("PBJ-VAL-002", $"Jumlah pada baris {line.LineNo} harus lebih dari 0.", line.LineNo);
            if (!items.TryGetValue(line.ItemId, out var item) || !item.IsActive)
                throw new ProcurementRequestValidationException(
                    "PBJ-VAL-005",
                    $"Barang {item?.ItemCode ?? $"pada baris {line.LineNo}"} tidak aktif di katalog. Pilih barang lain atau minta Tim Pengadaan mengaktifkannya.",
                    line.LineNo);
            ThrowIfViolated(ProcurementLineValueRules.CheckQuantity(line.LineNo, line.RequestedQuantity, item.IsDecimalAllowed, item.MeasurementName));
            ThrowIfViolated(ProcurementLineValueRules.CheckUnitPrice(line.LineNo, line.EstimatedUnitPrice));
            ThrowIfViolated(ProcurementLineValueRules.CheckLineAmount(line.LineNo, line.RequestedQuantity, line.EstimatedUnitPrice, out var amount));
            total += amount;
        }

        ThrowIfViolated(ProcurementLineValueRules.CheckDocumentTotal(total));

        if (string.IsNullOrWhiteSpace(pr.Justification) || pr.Justification.Trim().Length < 10)
            throw new ProcurementRequestValidationException("PBJ-VAL-006", "Alasan kebutuhan wajib diisi (minimal 10 karakter).");
        if (pr.NeededByDate < DateOnly.FromDateTime(DateTime.Now))
            throw new ProcurementRequestValidationException("PBJ-VAL-007", "Tanggal dibutuhkan tidak boleh sebelum hari ini.");
        if (pr.UrgencyLevel == ProcurementUrgencyLevels.Urgent &&
            (string.IsNullOrWhiteSpace(pr.UrgencyReason) || !pr.UrgencyDeadline.HasValue))
            throw new ProcurementRequestValidationException("PBJ-VAL-008", "Permintaan mendesak wajib berisi alasan dan batas waktu.");

        await RequirePlacementAsync(actorUserId, pr.DepartmentId, cancellationToken);

        if (!await _dbContext.MstProcurementFundSources.AnyAsync(x => x.Id == pr.FundSourceId && !x.IsDelete && x.IsActive, cancellationToken))
            throw new ProcurementRequestValidationException("PBJ-VAL-011", "Pilih sumber dana yang masih aktif.");

        var keys = lines.Where(x => x.NeedPlanLineKey.HasValue).Select(x => x.NeedPlanLineKey!.Value).ToList();
        var planLines = await _quotaService.GetCurrentLinesAsync(keys, cancellationToken);
        foreach (var line in lines.Where(x => x.NeedPlanLineKey.HasValue))
        {
            if (!planLines.TryGetValue(line.NeedPlanLineKey!.Value, out var planLine) ||
                planLine.ItemId != line.ItemId ||
                planLine.DepartmentId != pr.DepartmentId ||
                planLine.FiscalYear != pr.FiscalYear)
                throw new ProcurementRequestValidationException(
                    "PBJ-VAL-012", $"Baris {line.LineNo} tidak sesuai dengan rencana yang dipilih.", line.LineNo);
        }
    }

    /// <summary>
    /// Membagi kuantitas tiap baris menjadi dalam/luar rencana (PBJ-DEC-029) dan menegakkan PBJ-VAL-009.
    /// Sisa = kuantitas baris rencana − pemakaian PR lain berstatus pemakan − pemakaian baris sebelumnya
    /// pada PR ini yang menunjuk baris rencana yang sama. Baris tanpa baris rencana seluruhnya di luar
    /// rencana. Mengembalikan true bila ada kuantitas di luar rencana.
    /// </summary>
    private async Task<bool> SplitAgainstPlanAsync(
        PrcPurchaseRequest pr, List<PrcPurchaseRequestLine> lines, bool apply, CancellationToken cancellationToken)
    {
        var keys = lines.Where(x => x.NeedPlanLineKey.HasValue).Select(x => x.NeedPlanLineKey!.Value).ToList();
        var planLines = await _quotaService.GetCurrentLinesAsync(keys, cancellationToken);
        var usage = await _quotaService.GetUsageAsync(keys, pr.Id, cancellationToken);
        var itemIds = lines.Select(l => l.ItemId).Distinct().ToList();
        var measurement = await _dbContext.MstProcurementItems.AsNoTracking()
            .Where(x => itemIds.Contains(x.Id))
            .Select(x => new { x.Id, x.Measurement!.MeasurementName })
            .ToDictionaryAsync(x => x.Id, x => x.MeasurementName, cancellationToken);

        var consumedHere = new Dictionary<Guid, decimal>();
        var anyOutOfPlan = false;
        foreach (var line in lines)
        {
            decimal inPlan = 0;
            if (line.NeedPlanLineKey.HasValue && planLines.TryGetValue(line.NeedPlanLineKey.Value, out var planLine))
            {
                var key = line.NeedPlanLineKey.Value;
                var used = (usage.GetValueOrDefault(key) ?? PlanLineUsage.None).UsedByPurchaseRequest + consumedHere.GetValueOrDefault(key);
                var remaining = Math.Max(0, planLine.Quantity - used);
                inPlan = Math.Min(line.RequestedQuantity, remaining);
                consumedHere[key] = consumedHere.GetValueOrDefault(key) + inPlan;
            }

            var outOfPlan = line.RequestedQuantity - inPlan;
            if (outOfPlan > 0)
            {
                anyOutOfPlan = true;
                if (string.IsNullOrWhiteSpace(line.OutOfPlanReason))
                    throw new ProcurementRequestValidationException(
                        "PBJ-VAL-009",
                        $"Baris {line.LineNo}: {outOfPlan.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture)} {measurement.GetValueOrDefault(line.ItemId, string.Empty)} di luar rencana. Isi alasannya.",
                        line.LineNo);
            }

            if (apply)
            {
                line.InPlanQuantity = inPlan;
                line.OutOfPlanQuantity = outOfPlan;
            }
        }

        return anyOutOfPlan;
    }

    private async Task<string> AllocateNumberAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        try
        {
            return await _numberAllocator.AllocateAsync(
                new NumberAllocationRequest(
                    SequenceKey: ProcurementNumberSeries.PurchaseRequestSequenceKey,
                    Prefix: ProcurementNumberSeries.PurchaseRequestPrefix,
                    ResetPolicy: ProcurementNumberSeries.ResetPolicy,
                    SequenceDigits: ProcurementNumberSeries.SequenceDigits,
                    ActorUserId: actorUserId,
                    Instant: DateTimeOffset.UtcNow),
                cancellationToken);
        }
        catch (NumberSeriesAllocationException)
        {
            throw new ProcurementRequestConflictException("PBJ-VAL-093", "Nomor pengajuan gagal dibuat. Silakan coba lagi.");
        }
    }


    private async Task<IQueryable<PrcPurchaseRequest>> ScopedAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var scope = await _scopeService.ResolveAsync(user, ProcurementPermissions.PurchaseRequestResource, cancellationToken);
        var query = _dbContext.PrcPurchaseRequests.AsNoTracking().Where(x => !x.IsDelete);
        if (scope.IsAllUnits) return query;
        var departments = scope.DepartmentIds.ToList();
        return query.Where(x => departments.Contains(x.DepartmentId));
    }

    private static Guid RequireUser(ClaimsPrincipal user)
    {
        var userId = ProcurementDataScopeService.GetUserId(user);
        if (userId == Guid.Empty)
            throw new ProcurementRequestForbiddenException("Identitas pengguna tidak dikenali.");
        return userId;
    }

    private async Task RequirePlacementAsync(Guid userId, Guid departmentId, CancellationToken cancellationToken)
    {
        var placements = await _scopeService.GetPlacementDepartmentIdsAsync(userId, cancellationToken);
        if (!placements.Contains(departmentId))
        {
            var name = await _dbContext.MstDepartments.AsNoTracking()
                .Where(x => x.Id == departmentId).Select(x => x.DepartmentName).FirstOrDefaultAsync(cancellationToken);
            throw new ProcurementRequestValidationException(
                "PBJ-VAL-010", $"Anda tidak terdaftar di unit {name ?? "yang dipilih"}.");
        }
    }

    private sealed record HeaderValues(string? UrgencyReason, string Justification);

    private async Task<HeaderValues> ValidateHeaderAsync(CreatePurchaseRequestRequest request, CancellationToken cancellationToken)
    {
        if (!ProcurementUrgencyLevels.IsKnown(request.UrgencyLevel))
            throw new ProcurementRequestValidationException("PBJ-VAL-008", "Tingkat urgensi tidak dikenal.");
        if (request.FiscalYear is < 2000 or > 2100)
            throw new ProcurementRequestValidationException("PBJ-VAL-007", "Tahun anggaran tidak valid.");
        if (!await _dbContext.MstDepartments.AnyAsync(x => x.Id == request.DepartmentId && !x.IsDelete, cancellationToken))
            throw new ProcurementRequestValidationException("PBJ-VAL-010", "Unit tidak ditemukan.");
        if (!await _dbContext.MstProcurementFundSources.AnyAsync(x => x.Id == request.FundSourceId && !x.IsDelete, cancellationToken))
            throw new ProcurementRequestValidationException("PBJ-VAL-011", "Sumber dana tidak ditemukan.");

        // Alasan dan justifikasi boleh kosong selama draf; diwajibkan saat diajukan (PBJ-VAL-006/008, BE-PBJ-007).
        var urgencyReason = Trim(request.UrgencyReason, 1000, "Alasan mendesak");
        var justification = Trim(request.Justification, 2000, "Alasan kebutuhan") ?? string.Empty;
        return new HeaderValues(urgencyReason, justification);
    }

    private sealed record LineValues(
        Guid ItemId, string? Specification, decimal Quantity, decimal UnitPrice, Guid? NeedPlanLineKey, string? OutOfPlanReason);

    private async Task<List<LineValues>> ValidateLinesAsync(List<PurchaseRequestLineRequest>? lines, CancellationToken cancellationToken)
    {
        lines ??= new List<PurchaseRequestLineRequest>();
        var itemIds = lines.Select(x => x.ItemId).Distinct().ToList();
        var items = await _dbContext.MstProcurementItems.AsNoTracking()
            .Where(x => itemIds.Contains(x.Id) && !x.IsDelete)
            .Select(x => new { x.Id, x.ItemCode, x.IsActive, x.Measurement!.MeasurementName, x.Measurement.IsDecimalAllowed })
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var result = new List<LineValues>();
        decimal total = 0;
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var no = index + 1;
            if (!items.TryGetValue(line.ItemId, out var item) || !item.IsActive)
                throw new ProcurementRequestValidationException(
                    "PBJ-VAL-005",
                    $"Barang pada baris {no} tidak aktif di katalog. Pilih barang lain atau minta Tim Pengadaan mengaktifkannya.");
            if (line.RequestedQuantity <= 0)
                throw new ProcurementRequestValidationException("PBJ-VAL-002", $"Jumlah pada baris {no} harus lebih dari 0.", no);
            ThrowIfViolated(ProcurementLineValueRules.CheckQuantity(no, line.RequestedQuantity, item.IsDecimalAllowed, item.MeasurementName));
            if (line.EstimatedUnitPrice < 0)
                throw new ProcurementRequestValidationException("PBJ-VAL-004", "Perkiraan harga tidak boleh negatif.");
            ThrowIfViolated(ProcurementLineValueRules.CheckUnitPrice(no, line.EstimatedUnitPrice));
            ThrowIfViolated(ProcurementLineValueRules.CheckLineAmount(no, line.RequestedQuantity, line.EstimatedUnitPrice, out var amount));
            total += amount;

            result.Add(new LineValues(
                line.ItemId,
                Trim(line.Specification, 1000, $"Spesifikasi baris {no}"),
                line.RequestedQuantity,
                line.EstimatedUnitPrice,
                line.NeedPlanLineKey,
                Trim(line.OutOfPlanReason, 1000, $"Alasan di luar rencana baris {no}")));
        }

        ThrowIfViolated(ProcurementLineValueRules.CheckDocumentTotal(total));
        return result;
    }

    private static void ThrowIfViolated(LineValueViolation? violation)
    {
        if (violation != null)
            throw new ProcurementRequestValidationException(violation.Code, violation.Message, violation.LineNo);
    }

    private static void ApplyHeader(PrcPurchaseRequest entity, CreatePurchaseRequestRequest request, HeaderValues header)
    {
        entity.FiscalYear = request.FiscalYear;
        entity.FundSourceId = request.FundSourceId;
        entity.NeededByDate = request.NeededByDate;
        entity.UrgencyLevel = request.UrgencyLevel;
        entity.UrgencyReason = request.UrgencyLevel == ProcurementUrgencyLevels.Urgent ? header.UrgencyReason : null;
        entity.UrgencyDeadline = request.UrgencyLevel == ProcurementUrgencyLevels.Urgent ? request.UrgencyDeadline : null;
        entity.Justification = header.Justification;
    }

    private void AddLines(PrcPurchaseRequest entity, List<LineValues> lines, Guid actorUserId, DateTime now)
    {
        decimal total = 0;
        var lineNo = 0;
        foreach (var line in lines)
        {
            lineNo++;
            var amount = Math.Round(line.Quantity * line.UnitPrice, 2, MidpointRounding.AwayFromZero);
            total += amount;
            var row = new PrcPurchaseRequestLine
            {
                PurchaseRequestId = entity.Id,
                LineNo = lineNo,
                ItemId = line.ItemId,
                Specification = line.Specification,
                RequestedQuantity = line.Quantity,
                EstimatedUnitPrice = line.UnitPrice,
                NeedPlanLineKey = line.NeedPlanLineKey,
                OutOfPlanReason = line.OutOfPlanReason,
                CreateDateTime = now,
                CreateBy = actorUserId
            };
            _dbContext.PrcPurchaseRequestLines.Add(row);
        }

        entity.RequestedTotal = total;
    }

    private static string? Trim(string? value, int maxLength, string label)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
            throw new ProcurementRequestValidationException("PBJ-VAL-006", $"{label} maksimal {maxLength} karakter.");
        return trimmed;
    }

    private IQueryable<PurchaseRequestResponse> Project(IQueryable<PrcPurchaseRequest> query) =>
        query.Select(x => new PurchaseRequestResponse
        {
            Id = x.Id,
            RequestNumber = x.RequestNumber,
            DepartmentId = x.DepartmentId,
            DepartmentName = x.Department!.DepartmentName,
            RequesterUserId = x.RequesterUserId,
            RequesterName = _dbContext.Users.Where(u => u.Id == x.RequesterUserId).Select(u => u.DisplayName).FirstOrDefault(),
            FiscalYear = x.FiscalYear,
            FundSourceId = x.FundSourceId,
            FundSourceName = x.FundSource!.FundSourceName,
            NeededByDate = x.NeededByDate,
            UrgencyLevel = x.UrgencyLevel,
            UrgencyReason = x.UrgencyReason,
            UrgencyDeadline = x.UrgencyDeadline,
            Justification = x.Justification,
            Status = x.Status,
            IsOutOfPlan = x.IsOutOfPlan,
            RequestedTotal = x.RequestedTotal,
            PurchaseTotal = x.PurchaseTotal,
            IsOverBudget = x.IsOverBudget,
            OverBudgetAmount = x.OverBudgetAmount,
            SubmissionCount = x.SubmissionCount,
            SubmittedAt = x.SubmittedAt,
            VerifiedAt = x.VerifiedAt,
            ApprovedAt = x.ApprovedAt,
            ClosedAt = x.ClosedAt,
            VerifiedByUserId = x.VerifiedByUserId,
            VerifiedByName = _dbContext.Users.Where(u => u.Id == x.VerifiedByUserId).Select(u => u.DisplayName).FirstOrDefault(),
            WorkflowInstanceId = x.WorkflowInstanceId,
            CancelReason = x.CancelReason,
            RowVersion = x.RowVersion,
            CreateDateTime = x.CreateDateTime,
            UpdateDateTime = x.UpdateDateTime
        });

    // ------------------------------------------------------------------ baris per paket (PBJ-PP-INT 1.2 §2)

    /// <summary>
    /// Baris PR yang siap dipaketkan (BE-PBJ-PS-005; PBJ-DEC-071): PR <c>APPROVED</c>, jumlah beli &gt; 0, belum punya
    /// paket, dalam <paramref name="scope"/> pemanggil. PR yang sebagian barisnya sudah dipaketkan tetap <c>APPROVED</c>,
    /// sehingga sisa barisnya tetap muncul di sini. Harga perkiraan dikosongkan bila <paramref name="canViewPrice"/> false.
    /// </summary>
    public async Task<PagedResult<PackageableRequestLineResponse>> GetPackageableLinesAsync(
        ProcurementDataScope scope, PackageableRequestLineQuery request, bool canViewPrice, CancellationToken cancellationToken)
    {
        var query = _dbContext.PrcPurchaseRequestLines.AsNoTracking()
            .Where(x => !x.IsDelete && x.PackageId == null && x.PurchaseQuantity > 0
                && !x.PurchaseRequest!.IsDelete && x.PurchaseRequest.Status == ProcurementStatuses.PurchaseRequest.Approved);
        if (!scope.IsAllUnits)
        {
            var departments = scope.DepartmentIds.ToList();
            query = query.Where(x => departments.Contains(x.PurchaseRequest!.DepartmentId));
        }
        if (request.FiscalYear.HasValue) query = query.Where(x => x.PurchaseRequest!.FiscalYear == request.FiscalYear.Value);
        if (request.ProcurementTypeId.HasValue) query = query.Where(x => x.Item!.ProcurementTypeId == request.ProcurementTypeId.Value);
        if (request.ItemCategoryId.HasValue) query = query.Where(x => x.Item!.ItemCategoryId == request.ItemCategoryId.Value);
        if (request.DepartmentId.HasValue) query = query.Where(x => x.PurchaseRequest!.DepartmentId == request.DepartmentId.Value);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x => (x.PurchaseRequest!.RequestNumber ?? string.Empty).ToUpper().Contains(search)
                || x.Item!.ItemCode.ToUpper().Contains(search) || x.Item.ItemName.ToUpper().Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(x => x.PurchaseRequest!.ApprovedAt).ThenBy(x => x.PurchaseRequest!.RequestNumber).ThenBy(x => x.LineNo)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(x => new PackageableRequestLineResponse
            {
                PurchaseRequestLineId = x.Id,
                LineNo = x.LineNo,
                PurchaseRequestId = x.PurchaseRequestId,
                RequestNumber = x.PurchaseRequest!.RequestNumber,
                DepartmentId = x.PurchaseRequest.DepartmentId,
                DepartmentName = x.PurchaseRequest.Department!.DepartmentName,
                FiscalYear = x.PurchaseRequest.FiscalYear,
                FundSourceId = x.PurchaseRequest.FundSourceId,
                FundSourceName = x.PurchaseRequest.FundSource!.FundSourceName,
                ItemId = x.ItemId,
                ItemCode = x.Item!.ItemCode,
                ItemName = x.Item.ItemName,
                ProcurementTypeId = x.Item.ProcurementTypeId,
                ProcurementTypeCode = x.Item.ProcurementType!.TypeCode,
                ProcurementTypeName = x.Item.ProcurementType.TypeName,
                ItemCategoryId = x.Item.ItemCategoryId,
                ItemCategoryName = x.Item.ItemCategory!.CategoryName,
                MeasurementName = x.Item.Measurement!.MeasurementName,
                Specification = x.Specification,
                PurchaseQuantity = x.PurchaseQuantity,
                EstimatedUnitPrice = canViewPrice ? x.EstimatedUnitPrice : null,
                NeedPlanLineKey = x.NeedPlanLineKey,
                ApprovedAt = x.PurchaseRequest.ApprovedAt
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<PackageableRequestLineResponse>
        {
            PageNumber = request.PageNumber, PageSize = request.PageSize, TotalData = total,
            TotalPage = request.PageSize <= 0 ? 0 : (int)Math.Ceiling(total / (double)request.PageSize), Items = items
        };
    }

    /// <summary>
    /// Menandai baris PR masuk paket (BE-PBJ-PS-005; PBJ-PP-INT 1.2 §2, PBJ-DEC-071). <b>Ikut transaksi pemanggil</b>:
    /// metode ini hanya mengubah entity yang dilacak dan tidak memanggil <c>SaveChanges</c>.
    /// </summary>
    /// <remarks>
    /// Idempoten untuk <paramref name="packageId"/> yang sama. Baris yang sudah punya paket lain → 409 <c>PBJ-VAL-121</c>;
    /// baris yang tidak ada, PR-nya belum <c>APPROVED</c>, atau jumlah belinya 0 → 409 <c>PBJ-VAL-120</c>. PR menjadi
    /// <c>CONVERTED_TO_PACKAGE</c> bila semua baris belinya sudah berpaket. Contoh: PR-000031 berisi kursi roda dan tongkat;
    /// kursi roda dipaketkan → PR tetap <c>APPROVED</c>; tongkat ikut dipaketkan → <c>CONVERTED_TO_PACKAGE</c>.
    /// </remarks>
    public async Task MarkLinesPackagedAsync(
        IReadOnlyCollection<Guid> lineIds, Guid packageId, Guid actorUserId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var ids = lineIds.Distinct().ToList();
        var prIds = await _dbContext.PrcPurchaseRequestLines.AsNoTracking()
            .Where(x => ids.Contains(x.Id) && !x.IsDelete)
            .Select(x => x.PurchaseRequestId).Distinct().ToListAsync(cancellationToken);
        var requests = await _dbContext.PrcPurchaseRequests
            .Where(x => prIds.Contains(x.Id) && !x.IsDelete)
            .ToListAsync(cancellationToken);
        var lines = await _dbContext.PrcPurchaseRequestLines
            .Where(x => prIds.Contains(x.PurchaseRequestId) && !x.IsDelete)
            .ToListAsync(cancellationToken);

        var touchedRequestIds = new HashSet<Guid>();
        foreach (var lineId in ids)
        {
            var line = lines.FirstOrDefault(x => x.Id == lineId);
            var owner = line == null ? null : requests.FirstOrDefault(x => x.Id == line.PurchaseRequestId);
            if (line?.PackageId == packageId) continue;
            if (line == null || owner == null || owner.Status != ProcurementStatuses.PurchaseRequest.Approved || line.PurchaseQuantity <= 0)
                throw new ProcurementRequestConflictException("PBJ-VAL-120",
                    "Baris permintaan ini belum disetujui atau tidak perlu dibeli.");
            if (line.PackageId.HasValue)
                throw new ProcurementRequestConflictException("PBJ-VAL-121",
                    $"Baris {line.LineNo} permintaan {owner.RequestNumber} sudah masuk paket lain. Muat ulang daftar baris.");
            line.PackageId = packageId;
            line.PackagedAt = now;
            line.UpdateDateTime = now.UtcDateTime;
            line.UpdateBy = actorUserId;
            touchedRequestIds.Add(owner.Id);
        }

        // RowVersion PR ikut diganti agar pembatalan PR yang berjalan bersamaan tertahan kunci optimistis (409 PBJ-VAL-090),
        // bukan lolos dengan baris yang sudah berpaket.
        foreach (var owner in requests.Where(x => touchedRequestIds.Contains(x.Id)))
        {
            owner.RowVersion = Guid.NewGuid();
            owner.UpdateDateTime = now.UtcDateTime;
            owner.UpdateBy = actorUserId;
        }

        foreach (var owner in requests.Where(x => x.Status == ProcurementStatuses.PurchaseRequest.Approved && touchedRequestIds.Contains(x.Id)))
        {
            var buyLines = lines.Where(x => x.PurchaseRequestId == owner.Id && x.PurchaseQuantity > 0).ToList();
            if (buyLines.Count == 0 || buyLines.Any(x => !x.PackageId.HasValue)) continue;
            owner.Status = ProcurementStatuses.PurchaseRequest.ConvertedToPackage;
            _historyWriter.Record(
                ProcurementDocumentTypes.PurchaseRequest, owner.Id, owner.RequestNumber, ProcurementDocumentHistoryActions.ConvertToPackage,
                ProcurementStatuses.PurchaseRequest.Approved, owner.Status, null,
                new { PackageIds = buyLines.Select(x => x.PackageId).Distinct().ToList() }, actorUserId, now);
        }
    }

    /// <summary>
    /// Melepas baris PR dari paket (BE-PBJ-PS-005; PBJ-PP-INT 1.2 §2, PBJ-DEC-077). <b>Ikut transaksi pemanggil</b>.
    /// Hanya baris yang <c>PackageId</c>-nya sama dengan <paramref name="packageId"/> yang dilepas; PR
    /// <c>CONVERTED_TO_PACKAGE</c> kembali <c>APPROVED</c> sehingga barisnya dapat dipaketkan lagi.
    /// </summary>
    public async Task ReleaseLinesAsync(
        IReadOnlyCollection<Guid> lineIds, Guid packageId, Guid actorUserId, DateTimeOffset now, string? reason, CancellationToken cancellationToken)
    {
        var ids = lineIds.Distinct().ToList();
        var lines = await _dbContext.PrcPurchaseRequestLines
            .Where(x => ids.Contains(x.Id) && !x.IsDelete && x.PackageId == packageId)
            .ToListAsync(cancellationToken);
        if (lines.Count == 0) return;

        foreach (var line in lines)
        {
            line.PackageId = null;
            line.PackagedAt = null;
            line.UpdateDateTime = now.UtcDateTime;
            line.UpdateBy = actorUserId;
        }

        var prIds = lines.Select(x => x.PurchaseRequestId).Distinct().ToList();
        var requests = await _dbContext.PrcPurchaseRequests
            .Where(x => prIds.Contains(x.Id) && !x.IsDelete)
            .ToListAsync(cancellationToken);
        foreach (var owner in requests)
        {
            owner.RowVersion = Guid.NewGuid();
            owner.UpdateDateTime = now.UtcDateTime;
            owner.UpdateBy = actorUserId;
            if (owner.Status != ProcurementStatuses.PurchaseRequest.ConvertedToPackage) continue;
            owner.Status = ProcurementStatuses.PurchaseRequest.Approved;
            _historyWriter.Record(
                ProcurementDocumentTypes.PurchaseRequest, owner.Id, owner.RequestNumber, ProcurementDocumentHistoryActions.ReleaseFromPackage,
                ProcurementStatuses.PurchaseRequest.ConvertedToPackage, owner.Status, reason, new { PackageId = packageId }, actorUserId, now);
        }
    }

    private Task AuditAsync(string action, PrcPurchaseRequest entity, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, "Perubahan permintaan pengadaan.", new
        {
            EntityId = entity.Id,
            entity.Status,
            ActorUserId = actorUserId
        });
}

/// <summary>
/// Penyedia akses lampiran untuk PR (BE-PBJ-006; <see cref="IProcurementDocumentAccessProvider"/>).
/// </summary>
public sealed class PurchaseRequestAttachmentAccessProvider : IProcurementDocumentAccessProvider
{
    private readonly ProcurementPurchaseRequestService _service;

    public PurchaseRequestAttachmentAccessProvider(ProcurementPurchaseRequestService service) => _service = service;

    public string DocumentType => ProcurementDocumentTypes.PurchaseRequest;

    public Task<ProcurementDocumentAccessLevel> GetAccessAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _service.GetAccessLevelAsync(user, documentId, cancellationToken);

    /// <summary>Sebab penolakan ubah lampiran PR (BE-PBJ-018, PBJ-DEC-152).</summary>
    public Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(ClaimsPrincipal user, Guid documentId, CancellationToken cancellationToken) =>
        _service.GetAttachmentEditDenialAsync(user, documentId, cancellationToken);
}

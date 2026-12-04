using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Planning.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;

/// <summary>
/// Penetapan penyedia lewat <c>Wfl</c> dan komitmen pagu per unit (BE-PBJ-PS-013; PBJ-PS-API 1.0 §Package Award; PBJ-PS-STATE 1.1
/// bagian 1 dan 4; PBJ-PS-VAL <c>PBJ-VAL-090</c>, <c>091</c>, <c>128</c>, <c>131</c>, <c>139</c>..<c>143</c>, <c>146</c>, <c>148</c>;
/// PBJ-DEC-070, 073, 076, 078, 085, 092..094, 097).
/// </summary>
/// <remarks>
/// <para><b>Ajukan</b> (paket <c>EVALUATION</c>, satu penetapan hidup per paket): penawaran sah dan <i>Lulus</i> (422
/// <c>PBJ-VAL-139</c>); penawaran sah ≥ minimum metode (<c>140</c>); vendor layak saat diajukan (<c>143</c>; Dibatasi butuh
/// alasan, <c>131</c>); melebihi HPS butuh alasan (<c>141</c>) dan mengaktifkan kondisi <c>PBJ_OVER_HPS</c>; bukan terendah butuh
/// alasan (<c>142</c>). Peringkat seluruh penawaran dibekukan di <c>RankingSnapshotJson</c>. <c>Wfl</c> lebih dulu, baru status;
/// definisi <c>PBJ-PKT-PENETAPAN</c> tidak aktif → 409 <c>PBJ-VAL-091</c> (PBJ-DEC-097).</para>
/// <para><b>Hasil <c>Wfl</c></b>: disetujui → kelayakan vendor diperiksa ulang (tidak layak → <c>NOT_APPLIED</c>, PBJ-DEC-092);
/// nilai penetapan dibagi ke sumber baris PR per barang menurut kuantitas, selisih pembulatan ke sumber terakhir, lalu dijumlah
/// per garis pagu (tahun, unit, kategori, sumber dana) dan dicatat lewat <see cref="ProcurementBudgetCommitmentService"/>. Garis
/// pagu yang belum ada → penetapan belum diterapkan dan galatnya dicatat di riwayat (<c>APPLY_FAILED</c>) untuk sinkron ulang
/// (PBJ-DEC-094). Contoh <c>AT-PS-44</c>: Rp 41.250.000 untuk IGD 10 + Rawat Inap 5 → Rp 27.500.000 dan Rp 13.750.000.
/// Dikembalikan → <c>RETURNED</c>; ditolak → <c>REJECTED</c>; ditarik → <c>WITHDRAWN</c>; paket kembali <c>EVALUATION</c>.</para>
/// <para><b>Cabut</b> penetapan disetujui sebelum nomor PO (PBJ-DEC-093): komitmen dilepas, paket kembali <c>EVALUATION</c>.</para>
/// <para><b>Untuk <c>kontrak-pelaksanaan</c></b> (BE-PBJ-PS-017; PBJ-PS-INT 1.2): pratinjau dan realokasi komitmen sesudah
/// addendum atau pemutusan memakai aturan pembagian yang sama (<c>AllocateAmountsAsync</c>), tanpa mengubah status penetapan.</para>
/// </remarks>
public sealed class ProcurementAwardService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Sourcing";
    private const string NotFoundMessage = "Penetapan tidak ditemukan atau di luar cakupan Anda.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";
    private const string ConfigurationMissingMessage = "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator.";
    private const string StatusCode = "PBJ-VAL-128";
    private const int ReasonMaxLength = 500;

    private static readonly IReadOnlyDictionary<string, string> StatusLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.Award.PendingApproval] = "Menunggu Persetujuan",
        [ProcurementStatuses.Award.Returned] = "Dikembalikan",
        [ProcurementStatuses.Award.Approved] = "Disetujui",
        [ProcurementStatuses.Award.Rejected] = "Ditolak",
        [ProcurementStatuses.Award.Withdrawn] = "Ditarik",
        [ProcurementStatuses.Award.Revoked] = "Dicabut",
        [ProcurementStatuses.Award.NotApplied] = "Tidak Dapat Diterapkan"
    };

    /// <summary>Penetapan hidup: satu per paket (index unik <c>IX_PrcPackageAward</c> parsial).</summary>
    private static readonly string[] LiveStatuses =
    [
        ProcurementStatuses.Award.PendingApproval,
        ProcurementStatuses.Award.Returned,
        ProcurementStatuses.Award.Approved
    ];

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementPackageService _packageService;
    private readonly ProcurementQuotationService _quotationService;
    private readonly ProcurementApprovalGateway _approvalGateway;
    private readonly WorkflowReferenceLifecycleService _lifecycleService;
    private readonly ProcurementBudgetCommitmentService _commitmentService;
    private readonly ProcurementBudgetService _budgetService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly AccessPermissionService _accessPermissionService;
    private readonly LoggerService _loggerService;

    public ProcurementAwardService(
        ApplicationDbContext dbContext,
        ProcurementPackageService packageService,
        ProcurementQuotationService quotationService,
        ProcurementApprovalGateway approvalGateway,
        WorkflowReferenceLifecycleService lifecycleService,
        ProcurementBudgetCommitmentService commitmentService,
        ProcurementBudgetService budgetService,
        ProcurementDocumentHistoryWriter historyWriter,
        AccessPermissionService accessPermissionService,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _packageService = packageService;
        _quotationService = quotationService;
        _approvalGateway = approvalGateway;
        _lifecycleService = lifecycleService;
        _commitmentService = commitmentService;
        _budgetService = budgetService;
        _historyWriter = historyWriter;
        _accessPermissionService = accessPermissionService;
        _loggerService = loggerService;
    }

    public static string LabelOf(string? status) =>
        status != null && StatusLabels.TryGetValue(status, out var label) ? label : status ?? string.Empty;

    // ------------------------------------------------------------------ baca

    public async Task<AwardFilterMetadataResponse> GetFilterMetadataAsync(CancellationToken cancellationToken)
    {
        var years = await _dbContext.PrcPackageAwards.AsNoTracking().Where(x => !x.IsDelete)
            .Select(x => x.Package!.FiscalYear).Distinct().ToListAsync(cancellationToken);
        return new AwardFilterMetadataResponse
        {
            StatusOptions = StatusLabels.Select(x => new PackageOptionValue { Value = x.Key, Label = x.Value }).ToList(),
            FiscalYearOptions = years.OrderByDescending(x => x).ToList()
        };
    }

    public async Task<PagedResult<AwardListItem>> GetPagedAsync(ClaimsPrincipal user, AwardQuery request, CancellationToken cancellationToken)
    {
        var period = ProcurementPeriodFilter.Resolve(request.StartDate, request.EndDate, request.CustomPeriod);
        var query = (await ScopedAsync(user, cancellationToken)).WhereCreatedWithin(period);
        if (!string.IsNullOrWhiteSpace(request.Status)) query = query.Where(x => x.Status == request.Status.Trim());
        if (request.FiscalYear.HasValue) query = query.Where(x => x.Package!.FiscalYear == request.FiscalYear.Value);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x => x.Package!.Title.ToUpper().Contains(search)
                || (x.Package.PackageNumber != null && x.Package.PackageNumber.ToUpper().Contains(search))
                || x.Supplier!.SupplierName.ToUpper().Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(x => x.CreateDateTime)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(x => new AwardListItem
            {
                Id = x.Id,
                PackageId = x.PackageId,
                PackageNumber = x.Package!.PackageNumber,
                PackageTitle = x.Package.Title,
                FiscalYear = x.Package.FiscalYear,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier!.SupplierName,
                Status = x.Status,
                AwardTotal = x.AwardTotal,
                IsOverHps = x.IsOverHps,
                IsLowest = x.IsLowest,
                IsRestrictedVendor = x.IsRestrictedVendor,
                SubmissionCount = x.SubmissionCount,
                SubmittedAt = x.SubmittedAt,
                ApprovedAt = x.ApprovedAt,
                CreateDateTime = x.CreateDateTime
            })
            .ToListAsync(cancellationToken);
        foreach (var item in items) item.StatusLabel = LabelOf(item.Status);

        return new PagedResult<AwardListItem>
        {
            PageNumber = request.PageNumber, PageSize = request.PageSize, TotalData = total,
            TotalPage = request.PageSize <= 0 ? 0 : (int)Math.Ceiling(total / (double)request.PageSize), Items = items
        };
    }

    public async Task<AwardResponse> GetByIdAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        return await BuildResponseAsync(id, await CanViewPriceAsync(user), cancellationToken);
    }

    public async Task<List<DocumentHistoryResponse>> GetHistoryAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        return await _historyWriter.ReadAsync(ProcurementDocumentTypes.PackageAward, id, cancellationToken);
    }

    // ------------------------------------------------------------------ ajukan, ajukan ulang, tarik, cabut, sinkron

    public async Task<AwardResponse> SubmitAsync(ClaimsPrincipal user, SubmitAwardRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        if (request.PackageId == Guid.Empty || request.QuotationId == Guid.Empty)
            throw new ProcurementSourcingBadRequestException("Pilih paket dan penawaran yang ditetapkan.");
        if (!await _packageService.IsInScopeAsync(user, request.PackageId, cancellationToken))
            throw new KeyNotFoundException("Paket tidak ditemukan atau di luar cakupan Anda.");

        var package = await _dbContext.PrcPackages.AsNoTracking().FirstAsync(x => x.Id == request.PackageId, cancellationToken);
        if (package.Status != ProcurementStatuses.Package.Evaluation) throw PackageStatusConflict(package.Status);
        var live = await LiveAwardStatusAsync(package.Id, cancellationToken);
        if (live != null)
            throw new ProcurementSourcingConflictException(StatusCode,
                $"Paket ini sudah memiliki penetapan berstatus {LabelOf(live)}. Selesaikan penetapan itu lebih dulu.");

        var selection = await SelectAsync(package.Id, request.QuotationId, request.NonLowestReason, request.OverHpsReason,
            request.RestrictedReason, cancellationToken);

        // Wfl lebih dulu, sebelum entity apa pun dilacak (Wfl menyimpan context yang sama).
        var awardId = Guid.NewGuid();
        var approval = await SubmitToWorkflowAsync(awardId, package.PackageNumber, actorUserId, selection, 1, cancellationToken);

        var entity = await _dbContext.PrcPackages.FirstAsync(x => x.Id == package.Id, cancellationToken);
        await _dbContext.Entry(entity).ReloadAsync(cancellationToken);
        if (entity.Status != ProcurementStatuses.Package.Evaluation)
            throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);

        var now = DateTimeOffset.UtcNow;
        var award = new PrcPackageAward
        {
            Id = awardId,
            PackageId = package.Id,
            Status = ProcurementStatuses.Award.PendingApproval,
            SubmissionCount = 1,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        };
        Apply(award, selection, approval.WorkflowInstanceId, now);
        _dbContext.PrcPackageAwards.Add(award);
        entity.Status = ProcurementStatuses.Package.AwardPendingApproval;
        TouchPackage(entity, actorUserId, now);
        RecordSubmit(award, entity, actorUserId, now, ProcurementStatuses.Package.Evaluation, null);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementPackageAward.Submit", award, actorUserId);
        return await BuildResponseAsync(awardId, await CanViewPriceAsync(user), cancellationToken);
    }

    /// <summary>Ajukan ulang penetapan <c>RETURNED</c>; pilihan penawaran dan alasan boleh diubah, aturan diperiksa ulang.</summary>
    public async Task<AwardResponse> ResubmitAsync(
        ClaimsPrincipal user, Guid id, ResubmitAwardRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var award = await _dbContext.PrcPackageAwards.AsNoTracking().FirstAsync(x => x.Id == id, cancellationToken);
        if (award.Status != ProcurementStatuses.Award.Returned) throw AwardStatusConflict(award.Status);
        if (award.RowVersion != request.ExpectedRowVersion) throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);
        var package = await _dbContext.PrcPackages.AsNoTracking().FirstAsync(x => x.Id == award.PackageId, cancellationToken);
        if (package.Status != ProcurementStatuses.Package.Evaluation) throw PackageStatusConflict(package.Status);
        if (request.QuotationId == Guid.Empty) throw new ProcurementSourcingBadRequestException("Pilih penawaran yang ditetapkan.");

        var selection = await SelectAsync(package.Id, request.QuotationId, request.NonLowestReason, request.OverHpsReason,
            request.RestrictedReason, cancellationToken);
        var closed = await _approvalGateway.CloseReturnedAsync(award.WorkflowInstanceId, "Penetapan diajukan ulang setelah diperbaiki.", cancellationToken);
        if (!closed.Success) throw new ProcurementSourcingConflictException(StatusCode, closed.Message);
        var submissionCount = award.SubmissionCount + 1;
        var approval = await SubmitToWorkflowAsync(id, package.PackageNumber, actorUserId, selection, submissionCount, cancellationToken);

        var entity = await _dbContext.PrcPackageAwards.FirstAsync(x => x.Id == id, cancellationToken);
        await _dbContext.Entry(entity).ReloadAsync(cancellationToken);
        var packageEntity = await _dbContext.PrcPackages.FirstAsync(x => x.Id == package.Id, cancellationToken);
        await _dbContext.Entry(packageEntity).ReloadAsync(cancellationToken);
        if (entity.RowVersion != award.RowVersion || entity.Status != ProcurementStatuses.Award.Returned
            || packageEntity.Status != ProcurementStatuses.Package.Evaluation)
            throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);

        var now = DateTimeOffset.UtcNow;
        entity.Status = ProcurementStatuses.Award.PendingApproval;
        entity.SubmissionCount = submissionCount;
        Apply(entity, selection, approval.WorkflowInstanceId, now);
        TouchAward(entity, actorUserId, now);
        packageEntity.Status = ProcurementStatuses.Package.AwardPendingApproval;
        TouchPackage(packageEntity, actorUserId, now);
        RecordSubmit(entity, packageEntity, actorUserId, now, ProcurementStatuses.Package.Evaluation, ProcurementStatuses.Award.Returned);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementPackageAward.Resubmit", entity, actorUserId);
        return await BuildResponseAsync(id, await CanViewPriceAsync(user), cancellationToken);
    }

    /// <summary>Tarik pengajuan yang belum diputus; hanya pengaju (pemohon instance <c>Wfl</c>).</summary>
    public async Task<AwardResponse> WithdrawAsync(ClaimsPrincipal user, Guid id, WithdrawAwardRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var award = await _dbContext.PrcPackageAwards.AsNoTracking().FirstAsync(x => x.Id == id, cancellationToken);
        if (award.Status != ProcurementStatuses.Award.PendingApproval || !award.WorkflowInstanceId.HasValue)
            throw AwardStatusConflict(award.Status);
        if (award.RowVersion != request.ExpectedRowVersion) throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);
        var requester = await _dbContext.Set<TrxWorkflowInstance>().AsNoTracking()
            .Where(x => x.Id == award.WorkflowInstanceId.Value).Select(x => x.RequestedByUserId).FirstOrDefaultAsync(cancellationToken);
        if (requester != actorUserId)
            throw new ProcurementSourcingForbiddenException("Hanya pengaju yang dapat menarik pengajuan penetapan ini.");

        var reason = string.IsNullOrWhiteSpace(request.Reason) ? "Pengajuan penetapan ditarik pengaju." : request.Reason.Trim();
        var withdrawn = await _approvalGateway.WithdrawAsync(award.WorkflowInstanceId.Value, reason, cancellationToken);
        if (!withdrawn.Success) throw new ProcurementSourcingConflictException(StatusCode, withdrawn.Message);

        // Penerap status mungkin sudah memindahkan penetapan saat penarikan disinkronkan; bila belum, dipindahkan di sini.
        var entity = await _dbContext.PrcPackageAwards.FirstAsync(x => x.Id == id, cancellationToken);
        await _dbContext.Entry(entity).ReloadAsync(cancellationToken);
        if (entity.Status == ProcurementStatuses.Award.PendingApproval)
        {
            var now = DateTimeOffset.UtcNow;
            await CloseAsync(entity, ProcurementStatuses.Award.Withdrawn, ProcurementDocumentHistoryActions.Withdraw, reason, actorUserId, now,
                entity.WorkflowInstanceId, cancellationToken);
            await SaveAsync(cancellationToken);
        }
        else if (entity.Status != ProcurementStatuses.Award.Withdrawn)
        {
            throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);
        }

        await AuditAsync("ProcurementPackageAward.Withdraw", entity, actorUserId);
        return await BuildResponseAsync(id, await CanViewPriceAsync(user), cancellationToken);
    }

    /// <summary>
    /// Cabut penetapan disetujui sebelum nomor PO (PBJ-DEC-093): alasan wajib (422 <c>PBJ-VAL-148</c>); PO sudah dicatat → 409
    /// <c>PBJ-VAL-146</c>. Komitmen pagu penetapan dilepas dan paket kembali <c>EVALUATION</c>.
    /// </summary>
    public async Task<AwardResponse> RevokeAsync(ClaimsPrincipal user, Guid id, RevokeAwardRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var award = await _dbContext.PrcPackageAwards.FirstAsync(x => x.Id == id, cancellationToken);
        if (award.Status != ProcurementStatuses.Award.Approved) throw AwardStatusConflict(award.Status);
        var package = await _dbContext.PrcPackages.FirstAsync(x => x.Id == award.PackageId, cancellationToken);
        if (!string.IsNullOrWhiteSpace(package.PurchaseOrderNumber) || package.Status == ProcurementStatuses.Package.Ordered)
            throw new ProcurementSourcingConflictException("PBJ-VAL-146",
                "Nomor PO hanya dicatat setelah penetapan disetujui, dan penetapan tidak dapat dicabut setelah PO dicatat.");
        if (award.RowVersion != request.ExpectedRowVersion) throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);
        var reason = RequireReason(request.Reason);
        if (package.Status != ProcurementStatuses.Package.Awarded) throw PackageStatusConflict(package.Status);

        var now = DateTimeOffset.UtcNow;
        var released = await _commitmentService.ReleaseAsync(ProcurementDocumentTypes.PackageAward, award.Id, actorUserId, cancellationToken);
        award.Status = ProcurementStatuses.Award.Revoked;
        award.RevokedAt = now;
        award.RevokeReason = reason;
        TouchAward(award, actorUserId, now);
        package.Status = ProcurementStatuses.Package.Evaluation;
        TouchPackage(package, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.PackageAward, award.Id, package.PackageNumber, ProcurementDocumentHistoryActions.Revoke,
            ProcurementStatuses.Award.Approved, award.Status, reason, new { ReleasedCommitments = released }, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Package, package.Id, package.PackageNumber, ProcurementDocumentHistoryActions.Revoke,
            ProcurementStatuses.Package.Awarded, package.Status, reason, new { AwardId = award.Id }, actorUserId, now);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementPackageAward.Revoke", award, actorUserId);
        return await BuildResponseAsync(id, await CanViewPriceAsync(user), cancellationToken);
    }

    /// <summary>Sinkron ulang hasil <c>Wfl</c>, mis. setelah garis pagu yang kurang dibuat (PBJ-DEC-094).</summary>
    public async Task<AwardResponse> SynchronizeWorkflowAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var workflowInstanceId = await _dbContext.PrcPackageAwards.AsNoTracking()
            .Where(x => x.Id == id).Select(x => x.WorkflowInstanceId).FirstAsync(cancellationToken);
        if (!workflowInstanceId.HasValue)
            throw new ProcurementSourcingConflictException(StatusCode, "Penetapan belum memiliki alur persetujuan.");

        await _lifecycleService.SynchronizeAsync(workflowInstanceId.Value, actorUserId, allowAutoApply: true, cancellationToken);
        return await BuildResponseAsync(id, await CanViewPriceAsync(user), cancellationToken);
    }

    // ------------------------------------------------------------------ hasil approval

    /// <summary>
    /// Menerapkan status <c>Wfl</c> ke penetapan (PBJ-PS-STATE bagian 4). Hanya penetapan <c>PENDING_APPROVAL</c> yang tertaut
    /// ke instance ini yang dipindahkan; pemanggilan ulang tidak mengubah apa pun. Persetujuan yang belum dapat diterapkan karena
    /// garis pagu belum ada meninggalkan penetapan tetap menunggu, dengan galat di riwayat dan <c>WarningMessage</c>.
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

        var award = await _dbContext.PrcPackageAwards.FirstOrDefaultAsync(x => x.Id == workflow.ReferenceId && !x.IsDelete, cancellationToken);
        if (award == null) return result;
        result.PreviousReferenceStatus = award.Status;
        result.CurrentReferenceStatus = award.Status;
        var target = ToAwardStatus(workflow.WorkflowStatus);
        if (award.WorkflowInstanceId != workflow.Id || award.Status != ProcurementStatuses.Award.PendingApproval || target == null)
            return result;

        var actor = actorUserId == Guid.Empty ? workflow.RequestedByUserId : actorUserId;
        var now = DateTimeOffset.UtcNow;
        var ownTransaction = _dbContext.Database.CurrentTransaction == null
            ? await _dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;
        try
        {
            if (target == ProcurementStatuses.Award.Approved)
            {
                var outcome = await ApplyApprovalAsync(award, actor, now, workflow.Id, cancellationToken);
                if (outcome != null)
                {
                    result.WarningMessage = outcome;
                    await _dbContext.SaveChangesAsync(cancellationToken);
                    if (ownTransaction != null) await ownTransaction.CommitAsync(cancellationToken);
                    return result;
                }
            }
            else
            {
                var action = target switch
                {
                    ProcurementStatuses.Award.Rejected => ProcurementDocumentHistoryActions.WorkflowRejected,
                    ProcurementStatuses.Award.Returned => ProcurementDocumentHistoryActions.WorkflowReturned,
                    _ => ProcurementDocumentHistoryActions.Withdraw
                };
                await CloseAsync(award, target, action, workflow.CancellationReason, actor, now, workflow.Id, cancellationToken);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            if (ownTransaction != null) await ownTransaction.CommitAsync(cancellationToken);
        }
        finally
        {
            if (ownTransaction != null) await ownTransaction.DisposeAsync();
        }

        result.CurrentReferenceStatus = award.Status;
        result.StatusChanged = true;
        await AuditAsync("ProcurementPackageAward.WorkflowSync", award, actor);
        return result;
    }

    /// <summary>
    /// Pemetaan status <c>Wfl</c> → status penetapan. <c>Approved</c> → <c>APPROVED</c> (bisa berakhir <c>NOT_APPLIED</c>);
    /// <c>RevisionRequested</c> → <c>RETURNED</c>; <c>Withdrawn</c> → <c>WITHDRAWN</c>. <c>null</c> = tidak memindahkan.
    /// </summary>
    public static string? ToAwardStatus(string? workflowStatus)
    {
        var status = workflowStatus?.Trim() ?? string.Empty;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Approved) || Eq(status, WorkflowValueConstants.WorkflowStatus.Completed))
            return ProcurementStatuses.Award.Approved;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Rejected))
            return ProcurementStatuses.Award.Rejected;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Returned) || Eq(status, WorkflowValueConstants.WorkflowStatus.RevisionRequested))
            return ProcurementStatuses.Award.Returned;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Withdrawn) || Eq(status, WorkflowValueConstants.WorkflowStatus.Cancelled))
            return ProcurementStatuses.Award.Withdrawn;
        return null;
    }

    // ------------------------------------------------------------------ untuk kontrak-pelaksanaan (PBJ-PS-INT 1.2)

    /// <summary>
    /// Pratinjau komitmen penetapan bila nilai per barang paket berubah, tanpa menulis apa pun (BE-PBJ-PS-017; PBJ-PS-INT 1.2;
    /// PBJ-DEC-116, 137). Pembagian sama persis dengan penerap penetapan. Satu garis melewati pagu bila kenaikannya
    /// (<c>baru − sekarang</c>) lebih besar dari sisa pagu garis itu sesudah seluruh komitmen aktif; setara dengan "komitmen baru
    /// > pagu berlaku − komitmen aktif lain". Contoh: IGD Rp 27.500.000 → Rp 30.250.000 dengan sisa Rp 1.000.000 → melewati.
    /// </summary>
    /// <param name="amountByPackageItemId">Nilai baru (termasuk PPN) untuk setiap barang paket; 0 bila barang tidak ada lagi.</param>
    public async Task<CommitmentReallocationPreview> PreviewCommitmentReallocationAsync(
        Guid awardId, IReadOnlyDictionary<Guid, decimal> amountByPackageItemId, CancellationToken cancellationToken)
    {
        var (award, package) = await LoadOrderedAwardAsync(awardId, cancellationToken);
        var amounts = await NormalizeAmountsAsync(package.Id, amountByPackageItemId, cancellationToken);
        var allocations = await AllocateAmountsAsync(package.Id, package.FiscalYear, amounts, amounts.Sum(x => x.Amount), cancellationToken);
        var current = await ActiveCommitmentsAsync(award.Id, cancellationToken);

        var departmentIds = allocations.Keys.Select(k => k.DepartmentId).Distinct().ToList();
        var categoryIds = allocations.Keys.Select(k => k.ItemCategoryId).Distinct().ToList();
        var fundIds = allocations.Keys.Select(k => k.FundSourceId).Distinct().ToList();
        var departments = await _dbContext.MstDepartments.AsNoTracking().Where(x => departmentIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.DepartmentName, cancellationToken);
        var categories = await _dbContext.MstProcurementItemCategories.AsNoTracking().Where(x => categoryIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.CategoryName, cancellationToken);
        var funds = await _dbContext.MstProcurementFundSources.AsNoTracking().Where(x => fundIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.FundSourceName, cancellationToken);

        var preview = new CommitmentReallocationPreview { AwardId = award.Id, CurrentTotal = current.Values.Sum() };
        foreach (var (key, newAmount) in allocations.OrderBy(x => departments.GetValueOrDefault(x.Key.DepartmentId), StringComparer.CurrentCulture))
        {
            var lineage = await _commitmentService.FindCurrentLineageAsync(
                key.FiscalYear, key.DepartmentId, key.ItemCategoryId, key.FundSourceId, cancellationToken);
            var currentAmount = lineage.HasValue ? current.GetValueOrDefault(lineage.Value) : 0m;
            var remaining = lineage.HasValue
                ? (await _budgetService.GetRemainingByCategoryAsync(
                    key.FiscalYear, key.DepartmentId, key.FundSourceId, [key.ItemCategoryId], cancellationToken))[key.ItemCategoryId]
                : 0m;
            var increase = newAmount - currentAmount;
            preview.Lines.Add(new CommitmentReallocationLine
            {
                FiscalYear = key.FiscalYear,
                DepartmentId = key.DepartmentId,
                DepartmentName = departments.GetValueOrDefault(key.DepartmentId) ?? string.Empty,
                ItemCategoryId = key.ItemCategoryId,
                ItemCategoryName = categories.GetValueOrDefault(key.ItemCategoryId) ?? string.Empty,
                FundSourceId = key.FundSourceId,
                FundSourceName = funds.GetValueOrDefault(key.FundSourceId) ?? string.Empty,
                HasBudgetLine = lineage.HasValue,
                CurrentAmount = currentAmount,
                NewAmount = newAmount,
                RemainingBudget = remaining,
                Exceeds = increase > 0 && increase > remaining
            });
        }

        preview.NewTotal = preview.Lines.Sum(x => x.NewAmount);
        preview.ExceedsAny = preview.Lines.Exists(x => x.Exceeds);
        return preview;
    }

    /// <summary>
    /// Menulis komitmen <c>PBJ_PACKAGE_AWARD</c> baru sesudah addendum disetujui atau kontrak diputus (BE-PBJ-PS-017;
    /// PBJ-PS-INT 1.2; PBJ-DEC-117, 126). Pembagian sama dengan penerap penetapan; komitmen per garis diperbarui lewat
    /// <see cref="ProcurementBudgetCommitmentService.CommitAsync"/>, dan garis lama yang tidak lagi menerima bagian dijadikan 0.
    /// <b>Ikut transaksi pemanggil</b>: tidak memanggil <c>SaveChanges</c>. Mengembalikan <c>null</c> bila berhasil, atau pesan
    /// galat tanpa perubahan apa pun bila garis pagu salah satu sumber belum ada (pola PBJ-DEC-094). Contoh pemutusan: 5 dari 15
    /// kursi roda diterima, nilai baru Rp 13.750.000 → IGD Rp 9.166.666,67 dan Rawat Inap Rp 4.583.333,33.
    /// </summary>
    /// <param name="amountByPackageItemId">Nilai baru (termasuk PPN) untuk setiap barang paket; 0 bila barang tidak ada lagi.</param>
    public async Task<string?> ReallocateCommitmentAsync(
        Guid awardId, IReadOnlyDictionary<Guid, decimal> amountByPackageItemId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var (award, package) = await LoadOrderedAwardAsync(awardId, cancellationToken);
        var amounts = await NormalizeAmountsAsync(package.Id, amountByPackageItemId, cancellationToken);
        var allocations = await AllocateAmountsAsync(package.Id, package.FiscalYear, amounts, amounts.Sum(x => x.Amount), cancellationToken);

        var missing = new List<string>();
        var lineages = new Dictionary<AllocationKey, Guid>();
        foreach (var key in allocations.Keys)
        {
            var lineage = await _commitmentService.FindCurrentLineageAsync(key.FiscalYear, key.DepartmentId, key.ItemCategoryId, key.FundSourceId, cancellationToken);
            if (lineage.HasValue) lineages[key] = lineage.Value;
            else missing.Add(await DescribeAsync(key, cancellationToken));
        }
        if (missing.Count > 0)
            return Truncate($"Komitmen pagu penetapan belum dapat diperbarui: {string.Join("; ", missing)}. Susun pagunya lalu sinkron ulang.");

        foreach (var (key, amount) in allocations)
            await _commitmentService.CommitAsync(lineages[key], ProcurementDocumentTypes.PackageAward, award.Id, amount, actorUserId, cancellationToken);

        // Garis yang dulu menerima komitmen penetapan ini tetapi tidak lagi masuk pembagian (mis. garis keturunan pagu berganti)
        // dijadikan 0 supaya jumlah komitmen aktif paket tetap sama dengan nilai baru.
        var touched = lineages.Values.ToHashSet();
        foreach (var stale in (await ActiveCommitmentsAsync(award.Id, cancellationToken)).Keys.Where(k => !touched.Contains(k)))
            await _commitmentService.CommitAsync(stale, ProcurementDocumentTypes.PackageAward, award.Id, 0m, actorUserId, cancellationToken);
        return null;
    }

    /// <summary>
    /// Menerapkan persetujuan. Mengembalikan pesan galat bila belum dapat diterapkan (garis pagu belum ada), atau <c>null</c> bila
    /// penetapan berpindah ke <c>APPROVED</c>/<c>NOT_APPLIED</c>.
    /// </summary>
    private async Task<string?> ApplyApprovalAsync(
        PrcPackageAward award, Guid actor, DateTimeOffset now, Guid workflowInstanceId, CancellationToken cancellationToken)
    {
        var package = await _dbContext.PrcPackages.FirstAsync(x => x.Id == award.PackageId, cancellationToken);
        var eligibility = (await _quotationService.GetVendorEligibilityAsync(package.Id, [award.SupplierId], cancellationToken))[award.SupplierId];
        if (!eligibility.IsEligible)
        {
            award.NotAppliedReason = Truncate($"Persetujuan tidak dapat diterapkan: vendor tidak layak — {string.Join(" ", eligibility.Reasons)}");
            await CloseAsync(award, ProcurementStatuses.Award.NotApplied, ProcurementDocumentHistoryActions.NotApplied, award.NotAppliedReason,
                actor, now, workflowInstanceId, cancellationToken);
            return null;
        }

        var allocations = await AllocateAsync(award, package, cancellationToken);
        var missing = new List<string>();
        var lineages = new Dictionary<AllocationKey, Guid>();
        foreach (var key in allocations.Keys)
        {
            var lineage = await _commitmentService.FindCurrentLineageAsync(key.FiscalYear, key.DepartmentId, key.ItemCategoryId, key.FundSourceId, cancellationToken);
            if (lineage.HasValue) lineages[key] = lineage.Value;
            else missing.Add(await DescribeAsync(key, cancellationToken));
        }

        if (missing.Count > 0)
        {
            var message = Truncate($"Penetapan disetujui tetapi belum dapat diterapkan: {string.Join("; ", missing)}. Susun pagunya lalu sinkron ulang.");
            var last = await _dbContext.PrcDocumentHistories.AsNoTracking()
                .Where(h => h.DocumentType == ProcurementDocumentTypes.PackageAward && h.DocumentId == award.Id && !h.IsDelete)
                .OrderByDescending(h => h.OccurredAt).ThenByDescending(h => h.CreateDateTime)
                .Select(h => new { h.ActionCode, h.Reason })
                .FirstOrDefaultAsync(cancellationToken);
            if (last == null || last.ActionCode != ProcurementDocumentHistoryActions.ApplyFailed || last.Reason != message)
                _historyWriter.Record(
                    ProcurementDocumentTypes.PackageAward, award.Id, package.PackageNumber, ProcurementDocumentHistoryActions.ApplyFailed,
                    award.Status, award.Status, message, new { MissingBudgetLines = missing.Count }, actor, now, workflowInstanceId);
            return message;
        }

        foreach (var (key, amount) in allocations)
            await _commitmentService.CommitAsync(lineages[key], ProcurementDocumentTypes.PackageAward, award.Id, amount, actor, cancellationToken);
        award.Status = ProcurementStatuses.Award.Approved;
        award.ApprovedAt = now;
        TouchAward(award, actor, now);
        var packageFrom = package.Status;
        if (package.Status == ProcurementStatuses.Package.AwardPendingApproval)
        {
            package.Status = ProcurementStatuses.Package.Awarded;
            TouchPackage(package, actor, now);
        }
        _historyWriter.Record(
            ProcurementDocumentTypes.PackageAward, award.Id, package.PackageNumber, ProcurementDocumentHistoryActions.WorkflowApproved,
            ProcurementStatuses.Award.PendingApproval, award.Status, null, new { CommitmentCount = allocations.Count }, actor, now, workflowInstanceId);
        _historyWriter.Record(
            ProcurementDocumentTypes.Package, package.Id, package.PackageNumber, ProcurementDocumentHistoryActions.WorkflowApproved,
            packageFrom, package.Status, null, new { AwardId = award.Id, award.SupplierId }, actor, now, workflowInstanceId);
        return null;
    }

    // ------------------------------------------------------------------ bantuan

    private sealed record Selection(
        QuotationComparisonRow Row, QuotationComparisonResponse Comparison, decimal HpsTotal, bool IsOverHps, string? OverHpsReason,
        bool IsLowest, string? NonLowestReason, bool IsRestricted, string? RestrictedReason);

    private readonly record struct AllocationKey(int FiscalYear, Guid DepartmentId, Guid ItemCategoryId, Guid FundSourceId);

    /// <summary>
    /// Aturan pengajuan penetapan. Urutan: penawaran sah dan <i>Lulus</i> (139), minimum penawaran sah (140), vendor layak (143),
    /// Dibatasi beralasan (131), melebihi HPS beralasan (141), terendah atau beralasan (142).
    /// </summary>
    private async Task<Selection> SelectAsync(
        Guid packageId, Guid quotationId, string? nonLowestReason, string? overHpsReason, string? restrictedReason, CancellationToken cancellationToken)
    {
        var comparison = await _quotationService.BuildComparisonAsync(packageId, cancellationToken);
        var row = comparison.Rows.FirstOrDefault(r => r.QuotationId == quotationId);
        if (row == null)
        {
            var exists = await _dbContext.PrcQuotations.AsNoTracking()
                .AnyAsync(q => q.Id == quotationId && q.PackageId == packageId && !q.IsDelete, cancellationToken);
            if (!exists) throw new KeyNotFoundException("Penawaran tidak ditemukan pada paket ini.");
            throw NotQualified("penawaran sudah dibatalkan atau RFQ-nya tidak berlaku lagi");
        }

        if (row.IsLate) throw NotQualified("penawaran diterima setelah batas waktu");
        if (!row.IsComplete) throw NotQualified("penawaran tidak menawar semua barang paket");
        if (!row.IsPassed)
            throw NotQualified(row.EvaluationStatus == ProcurementQuotationService.EvaluationFail
                ? "penawaran tidak lulus evaluasi teknis"
                : "evaluasi teknis belum lengkap dari semua evaluator");
        var minimum = comparison.MethodMinimumQuotationCount ?? 0;
        if (comparison.ValidCount < minimum)
            throw new ProcurementSourcingValidationException("PBJ-VAL-140",
                $"Penawaran sah baru {comparison.ValidCount} dari minimum {minimum}. Kirim RFQ ulang atau ganti metode.");
        if (!row.Eligibility.IsEligible)
            throw new ProcurementSourcingValidationException("PBJ-VAL-143",
                $"{row.SupplierName} tidak dapat ditetapkan: {string.Join(" ", row.Eligibility.Reasons)}");

        var restricted = Optional(restrictedReason);
        if (row.Eligibility.IsRestricted && restricted == null)
            throw new ProcurementSourcingValidationException("PBJ-VAL-131", $"{row.SupplierName} sedang dibatasi. Tuliskan alasan memilihnya.");
        var hps = comparison.ApprovedHpsTotal ?? 0m;
        var total = row.TotalAmount ?? 0m;
        var isOver = total > hps;
        var over = Optional(overHpsReason);
        if (isOver && over == null)
            throw new ProcurementSourcingValidationException("PBJ-VAL-141", "Harga akhir melebihi HPS. Negosiasikan atau tuliskan alasannya.");
        var isLowest = row.Rank == 1;
        var nonLowest = Optional(nonLowestReason);
        if (!isLowest && nonLowest == null)
            throw new ProcurementSourcingValidationException("PBJ-VAL-142", "Vendor ini bukan penawar terendah. Tuliskan alasan memilihnya.");

        return new Selection(row, comparison, hps, isOver, isOver ? over : null, isLowest, isLowest ? null : nonLowest,
            row.Eligibility.IsRestricted, row.Eligibility.IsRestricted ? restricted : null);
    }

    private async Task<ProcurementApprovalResult> SubmitToWorkflowAsync(
        Guid awardId, string? packageNumber, Guid actorUserId, Selection selection, int submissionCount, CancellationToken cancellationToken)
    {
        var approval = await _approvalGateway.SubmitAsync(
            new ProcurementApprovalRequest(
                ProcurementDocumentTypes.PackageAward, awardId, packageNumber, ProcurementWorkflowCodes.PackageAwardDefinition, actorUserId,
                selection.Row.TotalAmount, selection.IsOverHps ? [ProcurementWorkflowCodes.OverHpsCondition] : [], submissionCount),
            cancellationToken);
        if (!approval.Success)
            throw new ProcurementSourcingConflictException("PBJ-VAL-091", approval.ConfigurationMissing ? ConfigurationMissingMessage : approval.Message);
        return approval;
    }

    private static void Apply(PrcPackageAward award, Selection selection, Guid? workflowInstanceId, DateTimeOffset now)
    {
        award.QuotationId = selection.Row.QuotationId;
        award.SupplierId = selection.Row.SupplierId;
        award.AwardTotal = selection.Row.TotalAmount ?? 0m;
        award.HpsTotalSnapshot = selection.HpsTotal;
        award.IsOverHps = selection.IsOverHps;
        award.OverHpsReason = selection.OverHpsReason;
        award.IsLowest = selection.IsLowest;
        award.NonLowestReason = selection.NonLowestReason;
        award.IsRestrictedVendor = selection.IsRestricted;
        award.RestrictedReason = selection.RestrictedReason;
        award.RankingSnapshotJson = JsonSerializer.Serialize(selection.Comparison.Rows.Select(r => new AwardRankingEntry
        {
            QuotationId = r.QuotationId,
            SupplierId = r.SupplierId,
            SupplierName = r.SupplierName,
            IsValid = r.IsValid,
            EvaluationStatus = r.EvaluationStatus,
            IsEligible = r.Eligibility.IsEligible,
            IsRankable = r.IsRankable,
            TotalAmount = r.TotalAmount,
            Rank = r.Rank,
            IsSelected = r.QuotationId == selection.Row.QuotationId
        }).ToList(), JsonOptions);
        award.WorkflowInstanceId = workflowInstanceId;
        award.SubmittedAt = now;
        award.NotAppliedReason = null;
    }

    private void RecordSubmit(PrcPackageAward award, PrcPackage package, Guid actorUserId, DateTimeOffset now, string packageFrom, string? awardFrom)
    {
        _historyWriter.Record(
            ProcurementDocumentTypes.PackageAward, award.Id, package.PackageNumber, ProcurementDocumentHistoryActions.Submit,
            awardFrom, award.Status, null,
            new { award.QuotationId, award.SupplierId, award.IsLowest, award.IsOverHps, award.IsRestrictedVendor, award.SubmissionCount },
            actorUserId, now, award.WorkflowInstanceId);
        _historyWriter.Record(
            ProcurementDocumentTypes.Package, package.Id, package.PackageNumber, ProcurementDocumentHistoryActions.Submit,
            packageFrom, package.Status, null, new { AwardId = award.Id, award.SupplierId }, actorUserId, now, award.WorkflowInstanceId);
    }

    /// <summary>Penetapan berakhir tanpa komitmen (ditarik, ditolak, dikembalikan, tidak dapat diterapkan); paket kembali Evaluasi.</summary>
    private async Task CloseAsync(
        PrcPackageAward award, string target, string action, string? reason, Guid actor, DateTimeOffset now, Guid? workflowInstanceId,
        CancellationToken cancellationToken)
    {
        var package = await _dbContext.PrcPackages.FirstAsync(x => x.Id == award.PackageId, cancellationToken);
        var from = award.Status;
        award.Status = target;
        TouchAward(award, actor, now);
        var packageFrom = package.Status;
        if (package.Status == ProcurementStatuses.Package.AwardPendingApproval)
        {
            package.Status = ProcurementStatuses.Package.Evaluation;
            TouchPackage(package, actor, now);
        }
        _historyWriter.Record(
            ProcurementDocumentTypes.PackageAward, award.Id, package.PackageNumber, action, from, award.Status, reason, null, actor, now, workflowInstanceId);
        _historyWriter.Record(
            ProcurementDocumentTypes.Package, package.Id, package.PackageNumber, action, packageFrom, package.Status, reason,
            new { AwardId = award.Id, AwardStatus = award.Status }, actor, now, workflowInstanceId);
    }

    /// <summary>
    /// Nilai penetapan per garis pagu (PBJ-DEC-078). Per barang: jumlah baris penawaran dibagi ke sumber baris PR menurut
    /// kuantitas, selisih pembulatan ke sumber terakhir; lalu dijumlah per (tahun, unit, kategori, sumber dana). Total pembagian
    /// selalu sama dengan nilai penetapan.
    /// </summary>
    private async Task<Dictionary<AllocationKey, decimal>> AllocateAsync(PrcPackageAward award, PrcPackage package, CancellationToken cancellationToken)
    {
        var lines = await _dbContext.PrcQuotationLines.AsNoTracking()
            .Where(l => l.QuotationId == award.QuotationId && !l.IsDelete)
            .Select(l => new { l.PackageItemId, l.LineAmount })
            .ToListAsync(cancellationToken);
        return await AllocateAmountsAsync(
            package.Id, package.FiscalYear, lines.Select(l => (PackageItemId: l.PackageItemId, Amount: l.LineAmount)).ToList(), award.AwardTotal,
            cancellationToken);
    }

    /// <summary>
    /// Satu-satunya aturan pembagian nilai ke garis pagu, dipakai penerap penetapan dan realokasi (BE-PBJ-PS-017; PBJ-PS-INT 1.2):
    /// nilai tiap barang dibagi ke sumbernya menurut kuantitas (2 desimal), sisa pembulatan ke sumber terakhir, lalu dijumlah per
    /// garis pagu. Selisih terhadap <paramref name="total"/> ditempel ke garis terakhir. Barang bernilai 0 tetap menghasilkan garis
    /// bernilai 0, sehingga komitmen lama garis itu ikut diperbarui.
    /// </summary>
    private async Task<Dictionary<AllocationKey, decimal>> AllocateAmountsAsync(
        Guid packageId, int fiscalYear, IReadOnlyList<(Guid PackageItemId, decimal Amount)> amounts, decimal total,
        CancellationToken cancellationToken)
    {
        var items = await _dbContext.PrcPackageItems.AsNoTracking()
            .Where(i => i.PackageId == packageId && !i.IsDelete)
            .Select(i => new { i.Id, i.ItemCategoryId })
            .ToDictionaryAsync(i => i.Id, i => i.ItemCategoryId, cancellationToken);
        var sources = await _dbContext.PrcPackageItemSources.AsNoTracking()
            .Where(s => !s.IsDelete && !s.IsReleased && s.PackageItem!.PackageId == packageId && !s.PackageItem.IsDelete)
            .OrderBy(s => s.CreateDateTime).ThenBy(s => s.Id)
            .Select(s => new { s.PackageItemId, s.DepartmentId, s.FundSourceId, s.Quantity })
            .ToListAsync(cancellationToken);

        var result = new Dictionary<AllocationKey, decimal>();
        AllocationKey? lastKey = null;
        foreach (var (packageItemId, amount) in amounts)
        {
            var itemSources = sources.Where(s => s.PackageItemId == packageItemId).ToList();
            var totalQuantity = itemSources.Sum(s => s.Quantity);
            if (itemSources.Count == 0 || totalQuantity <= 0 || !items.TryGetValue(packageItemId, out var categoryId)) continue;
            var allocated = 0m;
            for (var i = 0; i < itemSources.Count; i++)
            {
                var source = itemSources[i];
                var share = i == itemSources.Count - 1
                    ? amount - allocated
                    : Math.Round(amount * source.Quantity / totalQuantity, 2, MidpointRounding.AwayFromZero);
                allocated += share;
                var key = new AllocationKey(fiscalYear, source.DepartmentId, categoryId, source.FundSourceId);
                result[key] = result.GetValueOrDefault(key) + share;
                lastKey = key;
            }
        }

        // Penjaga: jumlah pembagian = total (pembulatan ke sumber terakhir).
        var difference = total - result.Values.Sum();
        if (difference != 0 && lastKey.HasValue) result[lastKey.Value] += difference;
        return result;
    }

    /// <summary>
    /// Penetapan disetujui pada paket <c>ORDERED</c> beserta paketnya; dasar pratinjau dan realokasi. Penetapan atau paket dalam
    /// status lain adalah kesalahan pemanggil, bukan aturan bisnis yang dijawab ke pengguna.
    /// </summary>
    private async Task<(PrcPackageAward Award, PrcPackage Package)> LoadOrderedAwardAsync(Guid awardId, CancellationToken cancellationToken)
    {
        var award = await _dbContext.PrcPackageAwards.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == awardId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Penetapan tidak ditemukan.");
        var package = await _dbContext.PrcPackages.AsNoTracking()
            .FirstAsync(x => x.Id == award.PackageId, cancellationToken);
        if (award.Status != ProcurementStatuses.Award.Approved || package.Status != ProcurementStatuses.Package.Ordered)
            throw new InvalidOperationException(
                $"Komitmen hanya dapat dihitung ulang untuk penetapan Disetujui pada paket Sudah Dipesan (penetapan {LabelOf(award.Status)}, paket {ProcurementPackageService.LabelOf(package.Status)}).");
        return (award, package);
    }

    /// <summary>
    /// Nilai baru per barang wajib lengkap untuk setiap barang paket (0 bila barang tidak lagi diterima), tanpa barang asing dan
    /// tanpa nilai negatif; dibulatkan 2 desimal dan diurutkan menurut nomor baris supaya pembagian deterministik.
    /// </summary>
    private async Task<List<(Guid PackageItemId, decimal Amount)>> NormalizeAmountsAsync(
        Guid packageId, IReadOnlyDictionary<Guid, decimal> amountByPackageItemId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(amountByPackageItemId);
        var itemIds = await _dbContext.PrcPackageItems.AsNoTracking()
            .Where(i => i.PackageId == packageId && !i.IsDelete)
            .OrderBy(i => i.LineNo)
            .Select(i => i.Id)
            .ToListAsync(cancellationToken);
        if (amountByPackageItemId.Keys.Any(id => !itemIds.Contains(id)))
            throw new ArgumentException("Nilai baru memuat barang yang bukan milik paket penetapan ini.", nameof(amountByPackageItemId));
        if (itemIds.Any(id => !amountByPackageItemId.ContainsKey(id)))
            throw new ArgumentException("Nilai baru wajib diisi untuk setiap barang paket (0 bila tidak ada lagi).", nameof(amountByPackageItemId));
        if (amountByPackageItemId.Values.Any(v => v < 0))
            throw new ArgumentOutOfRangeException(nameof(amountByPackageItemId), "Nilai baru per barang tidak boleh negatif.");
        return itemIds
            .Select(id => (PackageItemId: id, Amount: Math.Round(amountByPackageItemId[id], 2, MidpointRounding.AwayFromZero)))
            .ToList();
    }

    /// <summary>Komitmen aktif penetapan per garis keturunan pagu.</summary>
    private async Task<Dictionary<Guid, decimal>> ActiveCommitmentsAsync(Guid awardId, CancellationToken cancellationToken) =>
        (await _dbContext.PrcBudgetCommitments.AsNoTracking()
            .Where(c => c.SourceDocumentType == ProcurementDocumentTypes.PackageAward && c.SourceDocumentId == awardId && c.IsActive && !c.IsDelete)
            .Select(c => new { c.BudgetLineageKey, c.Amount })
            .ToListAsync(cancellationToken))
        .GroupBy(c => c.BudgetLineageKey)
        .ToDictionary(g => g.Key, g => g.Sum(c => c.Amount));

    private async Task<string> DescribeAsync(AllocationKey key, CancellationToken cancellationToken)
    {
        var department = await _dbContext.MstDepartments.AsNoTracking().Where(x => x.Id == key.DepartmentId).Select(x => x.DepartmentName).FirstOrDefaultAsync(cancellationToken);
        var fund = await _dbContext.MstProcurementFundSources.AsNoTracking().Where(x => x.Id == key.FundSourceId).Select(x => x.FundSourceName).FirstOrDefaultAsync(cancellationToken);
        var category = await _dbContext.MstProcurementItemCategories.AsNoTracking().Where(x => x.Id == key.ItemCategoryId).Select(x => x.CategoryName).FirstOrDefaultAsync(cancellationToken);
        return $"Pagu {department} {key.FiscalYear} · {fund} · {category} belum ada";
    }

    private async Task<string?> LiveAwardStatusAsync(Guid packageId, CancellationToken cancellationToken) =>
        await _dbContext.PrcPackageAwards.AsNoTracking()
            .Where(x => x.PackageId == packageId && !x.IsDelete && LiveStatuses.Contains(x.Status))
            .Select(x => x.Status)
            .FirstOrDefaultAsync(cancellationToken);

    private static ProcurementSourcingValidationException NotQualified(string cause) =>
        new("PBJ-VAL-139", $"Penawaran ini belum memenuhi syarat untuk ditetapkan: {cause}.");

    private static ProcurementSourcingConflictException PackageStatusConflict(string status) =>
        new(StatusCode, $"Tindakan ini tidak dapat dilakukan pada paket berstatus {ProcurementPackageService.LabelOf(status)}.");

    private static ProcurementSourcingConflictException AwardStatusConflict(string status) =>
        new(StatusCode, $"Tindakan ini tidak dapat dilakukan pada penetapan berstatus {LabelOf(status)}.");

    private static string? Optional(string? value)
    {
        var text = string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        if (text is { Length: > ReasonMaxLength })
            throw new ProcurementSourcingBadRequestException($"Alasan paling banyak {ReasonMaxLength} karakter.");
        return text;
    }

    private static string RequireReason(string? value) =>
        Optional(value) ?? throw new ProcurementSourcingValidationException("PBJ-VAL-148", "Tuliskan alasannya.");

    private static string Truncate(string value) => value.Length <= ReasonMaxLength ? value : value[..(ReasonMaxLength - 1)] + "…";

    private async Task<IQueryable<PrcPackageAward>> ScopedAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var packageIds = (await _packageService.GetScopedQueryAsync(user, cancellationToken)).Select(p => p.Id);
        return _dbContext.PrcPackageAwards.AsNoTracking().Where(x => !x.IsDelete && packageIds.Contains(x.PackageId));
    }

    private async Task EnsureInScopeAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        if (!await (await ScopedAsync(user, cancellationToken)).AnyAsync(x => x.Id == id, cancellationToken))
            throw new KeyNotFoundException(NotFoundMessage);
    }

    private Task<bool> CanViewPriceAsync(ClaimsPrincipal user) =>
        _accessPermissionService.HasAccessAsync(user, ProcurementPermissions.PackageResource, ProcurementPermissions.ReadPriceAction);

    private static void TouchAward(PrcPackageAward award, Guid actorUserId, DateTimeOffset now)
    {
        award.RowVersion = Guid.NewGuid();
        award.UpdateBy = actorUserId;
        award.UpdateDateTime = now.UtcDateTime;
    }

    private static void TouchPackage(PrcPackage package, Guid actorUserId, DateTimeOffset now)
    {
        package.RowVersion = Guid.NewGuid();
        package.UpdateBy = actorUserId;
        package.UpdateDateTime = now.UtcDateTime;
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);
        }
        catch (DbUpdateException exception) when ((exception.InnerException as PostgresException)?.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            // Dua pengajuan bersamaan untuk paket yang sama; index unik penetapan hidup menahan yang kedua (AT-PS-45).
            throw new ProcurementSourcingConflictException(StatusCode, "Paket ini baru saja mendapat penetapan lain. Muat ulang paket.");
        }
    }

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private async Task<AwardResponse> BuildResponseAsync(Guid id, bool canViewPrice, CancellationToken cancellationToken)
    {
        var data = await _dbContext.PrcPackageAwards.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new
            {
                Response = new AwardResponse
                {
                    Id = x.Id,
                    PackageId = x.PackageId,
                    PackageNumber = x.Package!.PackageNumber,
                    PackageTitle = x.Package.Title,
                    PackageStatus = x.Package.Status,
                    FiscalYear = x.Package.FiscalYear,
                    PurchaseOrderNumber = x.Package.PurchaseOrderNumber,
                    QuotationId = x.QuotationId,
                    RfqNumber = x.Quotation!.Rfq!.RfqNumber,
                    SupplierId = x.SupplierId,
                    SupplierCode = x.Supplier!.SupplierCode,
                    SupplierName = x.Supplier.SupplierName,
                    Status = x.Status,
                    AwardTotal = x.AwardTotal,
                    HpsTotalSnapshot = x.HpsTotalSnapshot,
                    IsOverHps = x.IsOverHps,
                    OverHpsReason = x.OverHpsReason,
                    IsLowest = x.IsLowest,
                    NonLowestReason = x.NonLowestReason,
                    IsRestrictedVendor = x.IsRestrictedVendor,
                    RestrictedReason = x.RestrictedReason,
                    WorkflowInstanceId = x.WorkflowInstanceId,
                    SubmissionCount = x.SubmissionCount,
                    SubmittedAt = x.SubmittedAt,
                    ApprovedAt = x.ApprovedAt,
                    RevokedAt = x.RevokedAt,
                    RevokeReason = x.RevokeReason,
                    NotAppliedReason = x.NotAppliedReason,
                    SubmittedByUserId = x.CreateBy,
                    SubmittedByName = _dbContext.Users.Where(u => u.Id == x.CreateBy).Select(u => u.DisplayName).FirstOrDefault(),
                    RowVersion = x.RowVersion,
                    CreateDateTime = x.CreateDateTime,
                    UpdateDateTime = x.UpdateDateTime
                },
                x.RankingSnapshotJson
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException(NotFoundMessage);
        var response = data.Response;
        response.StatusLabel = LabelOf(response.Status);
        response.PackageStatusLabel = ProcurementPackageService.LabelOf(response.PackageStatus);
        response.Ranking = JsonSerializer.Deserialize<List<AwardRankingEntry>>(data.RankingSnapshotJson, JsonOptions) ?? [];
        if (response.WorkflowInstanceId.HasValue)
            response.WorkflowStatus = await _dbContext.Set<TrxWorkflowInstance>().AsNoTracking()
                .Where(w => w.Id == response.WorkflowInstanceId.Value).Select(w => w.WorkflowStatus).FirstOrDefaultAsync(cancellationToken);
        if (response.Status == ProcurementStatuses.Award.PendingApproval && response.SubmittedAt.HasValue)
        {
            var submittedAt = response.SubmittedAt.Value;
            response.ApplyError = await _dbContext.PrcDocumentHistories.AsNoTracking()
                .Where(h => h.DocumentType == ProcurementDocumentTypes.PackageAward && h.DocumentId == id && !h.IsDelete
                    && h.ActionCode == ProcurementDocumentHistoryActions.ApplyFailed && h.OccurredAt >= submittedAt)
                .OrderByDescending(h => h.OccurredAt)
                .Select(h => h.Reason)
                .FirstOrDefaultAsync(cancellationToken);
        }

        response.Commitments = await _dbContext.PrcBudgetCommitments.AsNoTracking()
            .Where(c => c.SourceDocumentType == ProcurementDocumentTypes.PackageAward && c.SourceDocumentId == id && !c.IsDelete)
            .OrderBy(c => c.CreateDateTime)
            .Select(c => new AwardCommitmentResponse
            {
                Id = c.Id,
                BudgetLineageKey = c.BudgetLineageKey,
                DepartmentName = _dbContext.PrcBudgets.Where(b => b.LineageKey == c.BudgetLineageKey && b.IsCurrentVersion && !b.IsDelete)
                    .Select(b => b.Department!.DepartmentName).FirstOrDefault(),
                FundSourceName = _dbContext.PrcBudgets.Where(b => b.LineageKey == c.BudgetLineageKey && b.IsCurrentVersion && !b.IsDelete)
                    .Select(b => b.FundSource!.FundSourceName).FirstOrDefault(),
                ItemCategoryName = _dbContext.PrcBudgets.Where(b => b.LineageKey == c.BudgetLineageKey && b.IsCurrentVersion && !b.IsDelete)
                    .Select(b => b.ItemCategory!.CategoryName).FirstOrDefault(),
                FiscalYear = _dbContext.PrcBudgets.Where(b => b.LineageKey == c.BudgetLineageKey && b.IsCurrentVersion && !b.IsDelete)
                    .Select(b => (int?)b.FiscalYear).FirstOrDefault(),
                Amount = c.Amount,
                IsActive = c.IsActive,
                ReleasedAt = c.ReleasedAt
            })
            .ToListAsync(cancellationToken);

        response.CanViewPrice = canViewPrice;
        if (!canViewPrice)
        {
            // Nilai penetapan dan komitmen tetap tampil (PBJ-PS-PERM bagian 3, catatan Keuangan); HPS dan harga per vendor ditutup.
            response.HpsTotalSnapshot = null;
            foreach (var entry in response.Ranking) entry.TotalAmount = null;
        }

        return response;
    }

    private static bool Eq(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    /// <summary>Jejak audit tanpa harga (NFR-006).</summary>
    private Task AuditAsync(string action, PrcPackageAward award, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, "Penetapan penyedia pengadaan.", new
        {
            EntityId = award.Id,
            award.PackageId,
            award.SupplierId,
            award.Status,
            award.SubmissionCount,
            ActorUserId = actorUserId
        });
}

/// <summary>
/// Penerap status <c>Wfl</c> untuk penetapan <c>PBJ_PACKAGE_AWARD</c> (BE-PBJ-PS-013). Service diambil saat dipanggil agar tidak
/// membentuk lingkaran dependensi dengan <c>WorkflowService</c> (pola <see cref="ProcurementSourcingStatusApplier"/>).
/// </summary>
public sealed class ProcurementAwardStatusApplier : IProcurementWorkflowStatusApplier
{
    private readonly IServiceProvider _serviceProvider;

    public ProcurementAwardStatusApplier(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public string DocumentType => ProcurementDocumentTypes.PackageAward;

    public Task<WorkflowReferenceLifecycleSynchronizationResult> ApplyAsync(
        TrxWorkflowInstance workflow, Guid actorUserId, CancellationToken cancellationToken) =>
        _serviceProvider.GetRequiredService<ProcurementAwardService>()
            .ApplyWorkflowStatusAsync(workflow, actorUserId, cancellationToken);
}

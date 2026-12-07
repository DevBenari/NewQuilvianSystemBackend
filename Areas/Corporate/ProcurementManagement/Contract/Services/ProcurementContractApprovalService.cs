using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;

/// <summary>
/// Persetujuan SPK/kontrak lewat <c>Wfl</c> <c>PBJ-KTR</c> (BE-PBJ-KP-006; PBJ-KP-API 1.0 <c>submit</c>, <c>withdraw</c>,
/// <c>workflow/synchronize</c>; PBJ-KP-STATE 1.0 bagian 1; PBJ-KP-VAL 1.0 <c>PBJ-VAL-090</c>, <c>091</c>, <c>160</c>,
/// <c>164</c>..<c>166</c>; arsitektur bagian 8–9; PBJ-DEC-007, 038, 097, 130).
/// </summary>
/// <remarks>
/// <para><b>Ajukan</b> kontrak <c>DRAFT</c>/<c>RETURNED</c>: cakupan (404) → status (409 <c>PBJ-VAL-160</c>) → versi data (409
/// <c>PBJ-VAL-090</c>) → data minimum, jadwal, dan termin (<see cref="ProcurementContractService.ValidateForSubmissionAsync"/>).
/// Nomor <c>KTR-…</c> (kontrak) atau <c>SPK-…</c> (SPK) dialokasikan pada pengajuan pertama, sebelum <c>Wfl</c>, karena nomor itu
/// menjadi nomor rujukan di kotak masuk (pola <c>BE-PBJ-PS-008</c> D-4). <c>Wfl</c> lebih dulu, baru status kontrak; definisi
/// <c>PBJ-KTR</c> tidak aktif → 409 <c>PBJ-VAL-091</c> dan kontrak tetap <c>DRAFT</c>. Nominal penentu jenjang = nilai kontrak saat
/// ini. Header <c>Idempotency-Key</c> yang sama mengembalikan kontrak apa adanya tanpa instance kedua. Contoh: SPK draf PKT-000014
/// Rp 41.250.000 diajukan pertama kali → SPK-000004, <c>PENDING_APPROVAL</c>.</para>
/// <para><b>Hasil <c>Wfl</c></b> (<see cref="ApplyWorkflowStatusAsync"/>): disetujui → <c>ACTIVE</c>, komitmen pagu tidak berubah
/// (sama dengan penetapan, PBJ-DEC-115); dikembalikan → <c>RETURNED</c>; ditolak → <c>REJECTED</c> final, paket tetap
/// <c>ORDERED</c> tanpa kontrak hidup sehingga kontrak baru boleh dibuat (PBJ-DEC-130); ditarik → <c>DRAFT</c>. Pengaju tidak
/// dapat menyetujui kontraknya sendiri (<c>Wfl</c> <c>AllowSelfApproval = false</c> + pemeriksaan ulang
/// <see cref="ProcurementWorkflowLifecycleHandler"/>, PBJ-DEC-007).</para>
/// <para>Persetujuan penyelesaian dan pemutusan (<c>PBJ-KTR-SELESAI</c>, <c>PBJ-KTR-PUTUS</c>) ditambahkan <c>BE-PBJ-KP-011</c>.</para>
/// </remarks>
public sealed class ProcurementContractApprovalService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Contract";
    private const string NotFoundMessage = "Kontrak tidak ditemukan atau di luar cakupan Anda.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";
    private const string ConfigurationMissingMessage = "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator.";

    private static readonly IReadOnlySet<string> SubmittableStatuses = new HashSet<string>(StringComparer.Ordinal)
    {
        ProcurementStatuses.Contract.Draft,
        ProcurementStatuses.Contract.Returned
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementContractService _contractService;
    private readonly ProcurementApprovalGateway _approvalGateway;
    private readonly WorkflowReferenceLifecycleService _lifecycleService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly NumberSeriesAllocator _numberAllocator;
    private readonly LoggerService _loggerService;

    public ProcurementContractApprovalService(
        ApplicationDbContext dbContext,
        ProcurementContractService contractService,
        ProcurementApprovalGateway approvalGateway,
        WorkflowReferenceLifecycleService lifecycleService,
        ProcurementDocumentHistoryWriter historyWriter,
        NumberSeriesAllocator numberAllocator,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _contractService = contractService;
        _approvalGateway = approvalGateway;
        _lifecycleService = lifecycleService;
        _historyWriter = historyWriter;
        _numberAllocator = numberAllocator;
        _loggerService = loggerService;
    }

    // ------------------------------------------------------------------ ajukan, tarik, sinkron ulang

    public async Task<ContractResponse> SubmitAsync(
        ClaimsPrincipal user, Guid id, SubmitContractRequest request, string? idempotencyKey, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        if (await _historyWriter.HasIdempotencyKeyAsync(
                ProcurementDocumentTypes.Contract, id, ProcurementDocumentHistoryActions.Submit, idempotencyKey, cancellationToken))
            return await _contractService.GetByIdAsync(user, id, cancellationToken);

        var contract = await _dbContext.PrcContracts.AsNoTracking().FirstAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
        if (!SubmittableStatuses.Contains(contract.Status))
            throw StatusConflict(contract.Status);
        if (contract.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);

        await _contractService.ValidateForSubmissionAsync(
            contract, await _contractService.CanViewPriceAsync(user), cancellationToken);

        // Wfl lebih dulu, sebelum entity apa pun dilacak (Wfl menyimpan context yang sama).
        var closed = await _approvalGateway.CloseReturnedAsync(
            contract.WorkflowInstanceId, "Kontrak diajukan ulang setelah diperbaiki.", cancellationToken);
        if (!closed.Success)
            throw new ProcurementContractConflictException("PBJ-VAL-160", closed.Message);

        var number = contract.ContractNumber ?? await AllocateNumberAsync(contract.ContractType, actorUserId, cancellationToken);
        var submissionCount = contract.SubmissionCount + 1;
        var approval = await _approvalGateway.SubmitAsync(
            new ProcurementApprovalRequest(
                ProcurementDocumentTypes.Contract, contract.Id, number, ProcurementWorkflowCodes.ContractDefinition,
                actorUserId, contract.CurrentValue, Array.Empty<string>(), submissionCount),
            cancellationToken);
        if (!approval.Success)
            throw new ProcurementContractConflictException(
                "PBJ-VAL-091", approval.ConfigurationMissing ? ConfigurationMissingMessage : approval.Message);

        var entity = await _dbContext.PrcContracts.FirstAsync(x => x.Id == id, cancellationToken);
        await _dbContext.Entry(entity).ReloadAsync(cancellationToken);
        if (entity.RowVersion != contract.RowVersion || !SubmittableStatuses.Contains(entity.Status))
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);

        var now = DateTimeOffset.UtcNow;
        var fromStatus = entity.Status;
        entity.ContractNumber = number;
        entity.Status = ProcurementStatuses.Contract.PendingApproval;
        entity.SubmissionCount = submissionCount;
        entity.WorkflowInstanceId = approval.WorkflowInstanceId;
        entity.SubmittedAt = now;
        Touch(entity, actorUserId, now);
        // Tanpa nilai uang di cuplikan riwayat (PBJ-KP-PERM bagian 6).
        _historyWriter.Record(
            ProcurementDocumentTypes.Contract, entity.Id, number, ProcurementDocumentHistoryActions.Submit,
            fromStatus, entity.Status, null,
            new { idempotencyKey = idempotencyKey?.Trim(), submissionCount, entity.ContractType },
            actorUserId, now, approval.WorkflowInstanceId);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementContract.Submit", entity, actorUserId);
        return await _contractService.GetByIdAsync(user, id, cancellationToken);
    }

    /// <summary>Tarik pengajuan yang belum diputus; hanya pengaju (pemohon instance <c>Wfl</c>). Kontrak kembali <c>DRAFT</c>.</summary>
    public async Task<ContractResponse> WithdrawAsync(
        ClaimsPrincipal user, Guid id, WithdrawContractRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var contract = await _dbContext.PrcContracts.AsNoTracking().FirstAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
        if (contract.Status != ProcurementStatuses.Contract.PendingApproval || !contract.WorkflowInstanceId.HasValue)
            throw StatusConflict(contract.Status);
        if (contract.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        var requester = await _dbContext.Set<TrxWorkflowInstance>().AsNoTracking()
            .Where(x => x.Id == contract.WorkflowInstanceId.Value)
            .Select(x => x.RequestedByUserId)
            .FirstOrDefaultAsync(cancellationToken);
        if (requester != actorUserId)
            throw new ProcurementContractForbiddenException("Hanya pengaju yang dapat menarik pengajuan kontrak ini.");

        var reason = string.IsNullOrWhiteSpace(request.Reason) ? "Pengajuan kontrak ditarik pengaju." : request.Reason.Trim();
        var withdrawn = await _approvalGateway.WithdrawAsync(contract.WorkflowInstanceId.Value, reason, cancellationToken);
        if (!withdrawn.Success)
            throw new ProcurementContractConflictException("PBJ-VAL-160", withdrawn.Message);

        // Penerap status mungkin sudah memindahkan kontrak saat penarikan disinkronkan; bila belum, dipindahkan di sini.
        var entity = await _dbContext.PrcContracts.FirstAsync(x => x.Id == id, cancellationToken);
        await _dbContext.Entry(entity).ReloadAsync(cancellationToken);
        if (entity.Status != ProcurementStatuses.Contract.Draft)
        {
            if (entity.Status != ProcurementStatuses.Contract.PendingApproval)
                throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
            var now = DateTimeOffset.UtcNow;
            entity.Status = ProcurementStatuses.Contract.Draft;
            Touch(entity, actorUserId, now);
            _historyWriter.Record(
                ProcurementDocumentTypes.Contract, entity.Id, entity.ContractNumber, ProcurementDocumentHistoryActions.Withdraw,
                ProcurementStatuses.Contract.PendingApproval, entity.Status, reason, null, actorUserId, now, entity.WorkflowInstanceId);
            await SaveAsync(cancellationToken);
        }

        await AuditAsync("ProcurementContract.Withdraw", entity, actorUserId);
        return await _contractService.GetByIdAsync(user, id, cancellationToken);
    }

    /// <summary>Sinkron ulang hasil <c>Wfl</c> persetujuan kontrak yang gagal diterapkan (pola <c>BE-PBJ-008</c>).</summary>
    public async Task<ContractResponse> SynchronizeWorkflowAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var workflowInstanceId = await _dbContext.PrcContracts.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => x.WorkflowInstanceId)
            .FirstAsync(cancellationToken);
        if (!workflowInstanceId.HasValue)
            throw new ProcurementContractConflictException("PBJ-VAL-160", "Kontrak belum pernah diajukan ke persetujuan.");

        await _lifecycleService.SynchronizeAsync(workflowInstanceId.Value, actorUserId, allowAutoApply: true, cancellationToken);
        return await _contractService.GetByIdAsync(user, id, cancellationToken);
    }

    // ------------------------------------------------------------------ hasil approval

    /// <summary>
    /// Menerapkan status <c>Wfl</c> <c>PBJ-KTR</c> ke kontrak (PBJ-KP-STATE 1.0 bagian 1). Hanya kontrak
    /// <c>PENDING_APPROVAL</c> yang tertaut ke instance ini yang dipindahkan; pemanggilan ulang tidak mengubah apa pun dan tidak
    /// menambah riwayat.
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

        var contract = await _dbContext.PrcContracts.FirstOrDefaultAsync(x => x.Id == workflow.ReferenceId && !x.IsDelete, cancellationToken);
        if (contract == null) return result;
        result.PreviousReferenceStatus = contract.Status;
        result.CurrentReferenceStatus = contract.Status;

        var target = ToContractStatus(workflow.WorkflowStatus);
        if (contract.WorkflowInstanceId != workflow.Id ||
            contract.Status != ProcurementStatuses.Contract.PendingApproval ||
            target == null || target == contract.Status)
            return result;

        var actor = actorUserId == Guid.Empty ? workflow.RequestedByUserId : actorUserId;
        var now = DateTimeOffset.UtcNow;
        var ownTransaction = _dbContext.Database.CurrentTransaction == null
            ? await _dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;
        try
        {
            string action;
            switch (target)
            {
                case ProcurementStatuses.Contract.Active:
                    contract.ApprovedAt = now;
                    action = ProcurementDocumentHistoryActions.WorkflowApproved;
                    break;
                case ProcurementStatuses.Contract.Rejected:
                    // Final; paket tidak disentuh dan tetap ORDERED. Index unik parsial kontrak hidup tidak menghitung REJECTED.
                    action = ProcurementDocumentHistoryActions.WorkflowRejected;
                    break;
                case ProcurementStatuses.Contract.Draft:
                    action = ProcurementDocumentHistoryActions.Withdraw;
                    break;
                default:
                    action = ProcurementDocumentHistoryActions.WorkflowReturned;
                    break;
            }

            var from = contract.Status;
            contract.Status = target;
            Touch(contract, actor, now);
            _historyWriter.Record(
                ProcurementDocumentTypes.Contract, contract.Id, contract.ContractNumber, action, from, target,
                workflow.CancellationReason, new { workflow.WorkflowStatus }, actor, now, workflow.Id);
            await _dbContext.SaveChangesAsync(cancellationToken);
            if (ownTransaction != null) await ownTransaction.CommitAsync(cancellationToken);
        }
        finally
        {
            if (ownTransaction != null) await ownTransaction.DisposeAsync();
        }

        result.CurrentReferenceStatus = contract.Status;
        result.StatusChanged = true;
        await AuditAsync("ProcurementContract.WorkflowSync", contract, actor);
        return result;
    }

    /// <summary>
    /// Pemetaan status <c>Wfl</c> → status kontrak. Contoh: <c>Approved</c> → <c>ACTIVE</c>; <c>RevisionRequested</c> →
    /// <c>RETURNED</c>; <c>Rejected</c> → <c>REJECTED</c>; <c>Withdrawn</c> → <c>DRAFT</c>. <c>null</c> = tidak memindahkan kontrak.
    /// </summary>
    public static string? ToContractStatus(string? workflowStatus)
    {
        var status = workflowStatus?.Trim() ?? string.Empty;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Approved) || Eq(status, WorkflowValueConstants.WorkflowStatus.Completed))
            return ProcurementStatuses.Contract.Active;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Rejected))
            return ProcurementStatuses.Contract.Rejected;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Returned) || Eq(status, WorkflowValueConstants.WorkflowStatus.RevisionRequested))
            return ProcurementStatuses.Contract.Returned;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Withdrawn) || Eq(status, WorkflowValueConstants.WorkflowStatus.Cancelled))
            return ProcurementStatuses.Contract.Draft;
        return null;
    }

    // ------------------------------------------------------------------ bantuan

    private async Task EnsureInScopeAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        if (!await _contractService.IsInScopeAsync(user, id, cancellationToken))
            throw new KeyNotFoundException(NotFoundMessage);
    }

    private static ProcurementContractConflictException StatusConflict(string status) =>
        new("PBJ-VAL-160", $"Tindakan ini tidak dapat dilakukan pada status {ProcurementContractService.LabelOf(status)}.");

    /// <summary>Deret <c>PBJ_SPK</c>/<c>SPK</c> untuk SPK, <c>PBJ_CONTRACT</c>/<c>KTR</c> untuk kontrak (arsitektur bagian 9).</summary>
    private async Task<string> AllocateNumberAsync(string contractType, Guid actorUserId, CancellationToken cancellationToken)
    {
        var isSpk = contractType == ProcurementStatuses.ContractType.Spk;
        try
        {
            return await _numberAllocator.AllocateAsync(
                new NumberAllocationRequest(
                    SequenceKey: isSpk ? ProcurementNumberSeries.SpkSequenceKey : ProcurementNumberSeries.ContractSequenceKey,
                    Prefix: isSpk ? ProcurementNumberSeries.SpkPrefix : ProcurementNumberSeries.ContractPrefix,
                    ResetPolicy: ProcurementNumberSeries.ResetPolicy,
                    SequenceDigits: ProcurementNumberSeries.SequenceDigits,
                    ActorUserId: actorUserId,
                    Instant: DateTimeOffset.UtcNow),
                cancellationToken);
        }
        catch (NumberSeriesAllocationException)
        {
            throw new ProcurementContractConflictException("PBJ-VAL-160", "Nomor kontrak gagal dibuat. Silakan coba lagi.");
        }
    }

    private static void Touch(PrcContract contract, Guid actorUserId, DateTimeOffset now)
    {
        contract.RowVersion = Guid.NewGuid();
        contract.UpdateBy = actorUserId;
        contract.UpdateDateTime = now.UtcDateTime;
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        }
    }

    private static bool Eq(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    /// <summary>Jejak audit tanpa nilai kontrak (PBJ-KP-PERM bagian 6).</summary>
    private Task AuditAsync(string action, PrcContract contract, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, "Persetujuan kontrak pengadaan.", new
        {
            EntityId = contract.Id,
            contract.ContractNumber,
            contract.Status,
            ActorUserId = actorUserId
        });
}

/// <summary>
/// Penerap status <c>Wfl</c> untuk kontrak <c>PBJ_CONTRACT</c> (BE-PBJ-KP-006). Service diambil saat dipanggil agar tidak
/// membentuk lingkaran dependensi dengan <c>WorkflowService</c>.
/// </summary>
public sealed class ContractWorkflowStatusApplier : IProcurementWorkflowStatusApplier
{
    private readonly IServiceProvider _serviceProvider;

    public ContractWorkflowStatusApplier(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public string DocumentType => ProcurementDocumentTypes.Contract;

    public Task<WorkflowReferenceLifecycleSynchronizationResult> ApplyAsync(
        TrxWorkflowInstance workflow, Guid actorUserId, CancellationToken cancellationToken) =>
        _serviceProvider.GetRequiredService<ProcurementContractApprovalService>()
            .ApplyWorkflowStatusAsync(workflow, actorUserId, cancellationToken);
}

using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;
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
/// <para><b>Selesaikan</b> (BE-PBJ-KP-011; PBJ-DEC-120, 121): kontrak <c>ACTIVE</c>, alasan wajib (422 <c>PBJ-VAL-177</c>), tanpa
/// addendum berjalan (409 <c>PBJ-VAL-168</c>), seluruh kuantitas barang/tahap jasa ber-BAST (422 <c>PBJ-VAL-176</c>). Tanpa NCR
/// kritis terbuka → langsung <c>COMPLETED</c> tanpa <c>Wfl</c>; dengan NCR kritis terbuka → pengecualian <c>PBJ-KTR-SELESAI</c>
/// (<c>COMPLETION_PENDING_APPROVAL</c>). Contoh: KTR-000003, 15/15 kursi roda ber-BAST, NCR-000003 kritis masih terbuka →
/// menunggu persetujuan pengecualian; bila NCR itu ditutup lebih dulu → langsung Selesai.</para>
/// <para><b>Putuskan</b> (PBJ-DEC-126, 127): kontrak <c>ACTIVE</c>, alasan wajib, tanpa addendum berjalan → <c>PBJ-KTR-PUTUS</c>
/// (<c>TERMINATION_PENDING_APPROVAL</c>). Disetujui → <c>TERMINATED</c>; komitmen penetapan per unit = nilai ber-BAST dalam
/// transaksi yang sama (<see cref="ProcurementAwardService.ReallocateCommitmentAsync"/>); termin <c>PLANNED</c> yang belum
/// terpenuhi → <c>NOT_APPLICABLE</c> (syarat tanggal yang sudah lewat → <c>CONDITION_MET</c>); baris PR tidak dikembalikan. Garis pagu tidak ada → riwayat <c>APPLY_FAILED</c>, status tetap
/// menunggu, sinkron ulang mencoba lagi (pola PBJ-DEC-094).</para>
/// <para>Penyelesaian dengan pengecualian atau pemutusan yang ditolak, dikembalikan, atau ditarik → kontrak kembali
/// <c>ACTIVE</c>; komitmen tidak berubah. <c>COMPLETED</c>, <c>TERMINATED</c>, dan <c>REJECTED</c> final: setiap aksi dijawab 409
/// <c>PBJ-VAL-160</c>.</para>
/// </remarks>
public sealed class ProcurementContractApprovalService
{
    /// <summary>Proses persetujuan kontrak untuk linimasa (<c>GET /{id}/approval?process=</c>): persetujuan kontrak (bawaan).</summary>
    public const string ProcessContract = "CONTRACT";

    /// <summary>Persetujuan pengecualian penyelesaian <c>PBJ-KTR-SELESAI</c>.</summary>
    public const string ProcessCompletion = "COMPLETION";

    /// <summary>Persetujuan pemutusan <c>PBJ-KTR-PUTUS</c>.</summary>
    public const string ProcessTermination = "TERMINATION";

    private const string LogCategory = "Corporate.ProcurementManagement.Contract";
    private const string NotFoundMessage = "Kontrak tidak ditemukan atau di luar cakupan Anda.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";
    private const string ConfigurationMissingMessage = "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator.";
    private const int HistoryReasonMaxLength = 1000;

    private static readonly IReadOnlySet<string> SubmittableStatuses = new HashSet<string>(StringComparer.Ordinal)
    {
        ProcurementStatuses.Contract.Draft,
        ProcurementStatuses.Contract.Returned
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementContractService _contractService;
    private readonly ProcurementContractStageTracker _stageTracker;
    private readonly ProcurementAwardService _awardService;
    private readonly ProcurementApprovalGateway _approvalGateway;
    private readonly WorkflowReferenceLifecycleService _lifecycleService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly NumberSeriesAllocator _numberAllocator;
    private readonly LoggerService _loggerService;

    public ProcurementContractApprovalService(
        ApplicationDbContext dbContext,
        ProcurementContractService contractService,
        ProcurementContractStageTracker stageTracker,
        ProcurementAwardService awardService,
        ProcurementApprovalGateway approvalGateway,
        WorkflowReferenceLifecycleService lifecycleService,
        ProcurementDocumentHistoryWriter historyWriter,
        NumberSeriesAllocator numberAllocator,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _contractService = contractService;
        _stageTracker = stageTracker;
        _awardService = awardService;
        _approvalGateway = approvalGateway;
        _lifecycleService = lifecycleService;
        _historyWriter = historyWriter;
        _numberAllocator = numberAllocator;
        _loggerService = loggerService;
    }

    /// <summary>
    /// Jenis dokumen <c>Wfl</c> untuk proses linimasa. Contoh: <c>null</c>/<c>CONTRACT</c> → <c>PBJ_CONTRACT</c>;
    /// <c>termination</c> → <c>PBJ_CONTRACT_TERMINATION</c>. Nilai lain → 400.
    /// </summary>
    public static string ApprovalDocumentTypeOf(string? process) =>
        (process?.Trim().ToUpperInvariant() ?? ProcessContract) switch
        {
            "" or ProcessContract => ProcurementDocumentTypes.Contract,
            ProcessCompletion => ProcurementDocumentTypes.ContractCompletion,
            ProcessTermination => ProcurementDocumentTypes.ContractTermination,
            _ => throw new ProcurementContractBadRequestException(
                $"Proses persetujuan '{process}' tidak dikenal. Pilih {ProcessContract}, {ProcessCompletion}, atau {ProcessTermination}.")
        };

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

    /// <summary>
    /// Tarik pengajuan yang belum diputus; hanya pengaju (pemohon instance <c>Wfl</c>). Pengajuan kontrak → kembali <c>DRAFT</c>;
    /// penyelesaian dengan pengecualian atau pemutusan (BE-PBJ-KP-011) → kembali <c>ACTIVE</c>.
    /// </summary>
    public async Task<ContractResponse> WithdrawAsync(
        ClaimsPrincipal user, Guid id, WithdrawContractRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var contract = await _dbContext.PrcContracts.AsNoTracking().FirstAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
        var open = OpenApprovalOf(contract) ?? throw StatusConflict(contract.Status);
        if (contract.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        var requester = await _dbContext.Set<TrxWorkflowInstance>().AsNoTracking()
            .Where(x => x.Id == open.WorkflowInstanceId)
            .Select(x => x.RequestedByUserId)
            .FirstOrDefaultAsync(cancellationToken);
        if (requester != actorUserId)
            throw new ProcurementContractForbiddenException($"Hanya pengaju yang dapat menarik pengajuan {open.Label} ini.");

        var reason = string.IsNullOrWhiteSpace(request.Reason) ? $"Pengajuan {open.Label} ditarik pengaju." : request.Reason.Trim();
        var withdrawn = await _approvalGateway.WithdrawAsync(open.WorkflowInstanceId, reason, cancellationToken);
        if (!withdrawn.Success)
            throw new ProcurementContractConflictException("PBJ-VAL-160", withdrawn.Message);

        // Penerap status mungkin sudah memindahkan kontrak saat penarikan disinkronkan; bila belum, dipindahkan di sini.
        var entity = await _dbContext.PrcContracts.FirstAsync(x => x.Id == id, cancellationToken);
        await _dbContext.Entry(entity).ReloadAsync(cancellationToken);
        if (entity.Status != open.ResetStatus)
        {
            if (entity.Status != contract.Status)
                throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
            var now = DateTimeOffset.UtcNow;
            var from = entity.Status;
            ClearPendingReason(entity);
            entity.Status = open.ResetStatus;
            Touch(entity, actorUserId, now);
            _historyWriter.Record(
                ProcurementDocumentTypes.Contract, entity.Id, entity.ContractNumber, ProcurementDocumentHistoryActions.Withdraw,
                from, entity.Status, reason, open.Process == ProcessContract ? null : new { open.Process },
                actorUserId, now, open.WorkflowInstanceId);
            await SaveAsync(cancellationToken);
        }

        await AuditAsync("ProcurementContract.Withdraw", entity, actorUserId);
        return await _contractService.GetByIdAsync(user, id, cancellationToken);
    }

    /// <summary>
    /// Sinkron ulang hasil <c>Wfl</c> yang belum diterapkan (pola <c>BE-PBJ-008</c>): instance pemutusan bila kontrak menunggu
    /// persetujuan pemutusan (mis. garis pagu yang hilang sudah disusun), instance pengecualian penyelesaian bila menunggu
    /// persetujuan penyelesaian, selain itu instance persetujuan kontrak.
    /// </summary>
    public async Task<ContractResponse> SynchronizeWorkflowAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var contract = await _dbContext.PrcContracts.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new { x.Status, x.WorkflowInstanceId, x.CompletionWorkflowInstanceId, x.TerminationWorkflowInstanceId })
            .FirstAsync(cancellationToken);
        var workflowInstanceId = contract.Status switch
        {
            ProcurementStatuses.Contract.CompletionPendingApproval => contract.CompletionWorkflowInstanceId,
            ProcurementStatuses.Contract.TerminationPendingApproval => contract.TerminationWorkflowInstanceId,
            _ => contract.WorkflowInstanceId
        };
        if (!workflowInstanceId.HasValue)
            throw new ProcurementContractConflictException("PBJ-VAL-160", "Kontrak belum pernah diajukan ke persetujuan.");

        await _lifecycleService.SynchronizeAsync(workflowInstanceId.Value, actorUserId, allowAutoApply: true, cancellationToken);
        return await _contractService.GetByIdAsync(user, id, cancellationToken);
    }

    // ------------------------------------------------------------------ selesaikan dan putuskan (BE-PBJ-KP-011)

    /// <summary>
    /// Selesaikan kontrak: cakupan (404) → status <c>ACTIVE</c> (409 <c>PBJ-VAL-160</c>) → versi data (409 <c>PBJ-VAL-090</c>) →
    /// alasan (422 <c>PBJ-VAL-177</c>) → addendum berjalan (409 <c>PBJ-VAL-168</c>) → semua ber-BAST (422 <c>PBJ-VAL-176</c>) → NCR
    /// kritis terbuka? <c>PBJ-KTR-SELESAI</c> (409 <c>PBJ-VAL-091</c> bila definisi belum aktif) : langsung <c>COMPLETED</c>.
    /// </summary>
    public async Task<ContractResponse> CompleteAsync(
        ClaimsPrincipal user, Guid id, CompleteContractRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var contract = await _dbContext.PrcContracts.AsNoTracking().FirstAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
        if (contract.Status != ProcurementStatuses.Contract.Active)
            throw StatusConflict(contract.Status);
        if (contract.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        var reason = RequireReason(request.Reason);
        await EnsureNoRunningAddendumAsync(id, cancellationToken);
        await EnsureFullyDeliveredAsync(contract, cancellationToken);

        var openCritical = await _dbContext.PrcNonConformances.AsNoTracking()
            .Where(x => x.ContractId == id && !x.IsDelete
                        && x.Severity == ProcurementStatuses.NonConformance.SeverityCritical
                        && x.Status == ProcurementStatuses.NonConformance.Open)
            .OrderBy(x => x.NcrNumber)
            .Select(x => x.NcrNumber)
            .ToListAsync(cancellationToken);

        if (openCritical.Count == 0)
        {
            // Tanpa NCR kritis terbuka: langsung selesai, tanpa Wfl (PBJ-DEC-121).
            var completed = await _dbContext.PrcContracts.FirstAsync(x => x.Id == id, cancellationToken);
            await _dbContext.Entry(completed).ReloadAsync(cancellationToken);
            if (completed.RowVersion != contract.RowVersion || completed.Status != ProcurementStatuses.Contract.Active)
                throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);

            var completedAt = DateTimeOffset.UtcNow;
            completed.Status = ProcurementStatuses.Contract.Completed;
            completed.CompletionReason = reason;
            completed.CompletedAt = completedAt;
            Touch(completed, actorUserId, completedAt);
            _historyWriter.Record(
                ProcurementDocumentTypes.Contract, completed.Id, completed.ContractNumber, ProcurementDocumentHistoryActions.Complete,
                ProcurementStatuses.Contract.Active, completed.Status, reason, new { Process = ProcessCompletion, WithException = false },
                actorUserId, completedAt, null);
            await SaveAsync(cancellationToken);

            await AuditAsync("ProcurementContract.Complete", completed, actorUserId);
            return await _contractService.GetByIdAsync(user, id, cancellationToken);
        }

        // NCR kritis masih terbuka: pengecualian lewat PBJ-KTR-SELESAI (PBJ-DEC-120). Wfl lebih dulu, sebelum entity dilacak.
        await CloseReturnedClosingApprovalsAsync(contract, cancellationToken);
        var submissionCount = await CountClosingSubmissionsAsync(
            id, ProcurementDocumentHistoryActions.Complete, ProcurementStatuses.Contract.CompletionPendingApproval, cancellationToken) + 1;
        var approval = await _approvalGateway.SubmitAsync(
            new ProcurementApprovalRequest(
                ProcurementDocumentTypes.ContractCompletion, contract.Id, contract.ContractNumber,
                ProcurementWorkflowCodes.ContractCompletionDefinition, actorUserId, contract.CurrentValue, Array.Empty<string>(),
                submissionCount),
            cancellationToken);
        if (!approval.Success)
            throw new ProcurementContractConflictException(
                "PBJ-VAL-091", approval.ConfigurationMissing ? ConfigurationMissingMessage : approval.Message);

        var entity = await _dbContext.PrcContracts.FirstAsync(x => x.Id == id, cancellationToken);
        await _dbContext.Entry(entity).ReloadAsync(cancellationToken);
        if (entity.RowVersion != contract.RowVersion || entity.Status != ProcurementStatuses.Contract.Active)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);

        var now = DateTimeOffset.UtcNow;
        entity.Status = ProcurementStatuses.Contract.CompletionPendingApproval;
        entity.CompletionWorkflowInstanceId = approval.WorkflowInstanceId;
        entity.CompletionReason = reason;
        Touch(entity, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Contract, entity.Id, entity.ContractNumber, ProcurementDocumentHistoryActions.Complete,
            ProcurementStatuses.Contract.Active, entity.Status, reason,
            new { Process = ProcessCompletion, WithException = true, OpenCriticalNonConformances = openCritical, submissionCount },
            actorUserId, now, approval.WorkflowInstanceId);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementContract.CompleteWithException", entity, actorUserId);
        return await _contractService.GetByIdAsync(user, id, cancellationToken);
    }

    /// <summary>
    /// Ajukan pemutusan: cakupan (404) → status <c>ACTIVE</c> (409 <c>PBJ-VAL-160</c>) → versi data (409 <c>PBJ-VAL-090</c>) →
    /// alasan (422 <c>PBJ-VAL-177</c>) → addendum berjalan (409 <c>PBJ-VAL-168</c>) → <c>PBJ-KTR-PUTUS</c> (409 <c>PBJ-VAL-091</c>
    /// bila definisi belum aktif; kontrak tetap <c>ACTIVE</c>).
    /// </summary>
    public async Task<ContractResponse> TerminateAsync(
        ClaimsPrincipal user, Guid id, TerminateContractRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var contract = await _dbContext.PrcContracts.AsNoTracking().FirstAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
        if (contract.Status != ProcurementStatuses.Contract.Active)
            throw StatusConflict(contract.Status);
        if (contract.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        var reason = RequireReason(request.Reason);
        await EnsureNoRunningAddendumAsync(id, cancellationToken);

        // Wfl lebih dulu, sebelum entity apa pun dilacak (Wfl menyimpan context yang sama).
        await CloseReturnedClosingApprovalsAsync(contract, cancellationToken);
        var submissionCount = await CountClosingSubmissionsAsync(
            id, ProcurementDocumentHistoryActions.Terminate, ProcurementStatuses.Contract.TerminationPendingApproval, cancellationToken) + 1;
        var approval = await _approvalGateway.SubmitAsync(
            new ProcurementApprovalRequest(
                ProcurementDocumentTypes.ContractTermination, contract.Id, contract.ContractNumber,
                ProcurementWorkflowCodes.ContractTerminationDefinition, actorUserId, contract.CurrentValue, Array.Empty<string>(),
                submissionCount),
            cancellationToken);
        if (!approval.Success)
            throw new ProcurementContractConflictException(
                "PBJ-VAL-091", approval.ConfigurationMissing ? ConfigurationMissingMessage : approval.Message);

        var entity = await _dbContext.PrcContracts.FirstAsync(x => x.Id == id, cancellationToken);
        await _dbContext.Entry(entity).ReloadAsync(cancellationToken);
        if (entity.RowVersion != contract.RowVersion || entity.Status != ProcurementStatuses.Contract.Active)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);

        var now = DateTimeOffset.UtcNow;
        entity.Status = ProcurementStatuses.Contract.TerminationPendingApproval;
        entity.TerminationWorkflowInstanceId = approval.WorkflowInstanceId;
        entity.TerminationReason = reason;
        Touch(entity, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Contract, entity.Id, entity.ContractNumber, ProcurementDocumentHistoryActions.Terminate,
            ProcurementStatuses.Contract.Active, entity.Status, reason, new { Process = ProcessTermination, submissionCount },
            actorUserId, now, approval.WorkflowInstanceId);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementContract.Terminate", entity, actorUserId);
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

    /// <summary>
    /// Menerapkan status <c>Wfl</c> <c>PBJ-KTR-SELESAI</c> (<paramref name="isTermination"/> = <c>false</c>) atau <c>PBJ-KTR-PUTUS</c>
    /// ke kontrak (PBJ-KP-STATE 1.0 bagian 1; BE-PBJ-KP-011). Hanya kontrak yang menunggu persetujuan proses itu dan tertaut ke
    /// instance ini yang dipindahkan; pemanggilan ulang sesudah final tidak mengubah apa pun. Pemutusan yang belum dapat
    /// diterapkan mengembalikan <see cref="WorkflowReferenceLifecycleSynchronizationResult.WarningMessage"/> tanpa memindahkan status.
    /// </summary>
    public async Task<WorkflowReferenceLifecycleSynchronizationResult> ApplyClosingWorkflowStatusAsync(
        TrxWorkflowInstance workflow, Guid actorUserId, bool isTermination, CancellationToken cancellationToken)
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

        var pendingStatus = isTermination
            ? ProcurementStatuses.Contract.TerminationPendingApproval
            : ProcurementStatuses.Contract.CompletionPendingApproval;
        var linkedInstanceId = isTermination ? contract.TerminationWorkflowInstanceId : contract.CompletionWorkflowInstanceId;
        var historyAction = ToClosingHistoryAction(workflow.WorkflowStatus);
        if (linkedInstanceId != workflow.Id || contract.Status != pendingStatus || historyAction == null)
            return result;

        var process = isTermination ? ProcessTermination : ProcessCompletion;
        var actor = actorUserId == Guid.Empty ? workflow.RequestedByUserId : actorUserId;
        var now = DateTimeOffset.UtcNow;
        var ownTransaction = _dbContext.Database.CurrentTransaction == null
            ? await _dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;
        try
        {
            if (historyAction == ProcurementDocumentHistoryActions.WorkflowApproved)
            {
                if (isTermination)
                {
                    var failure = await ApplyTerminationAsync(contract, actor, now, workflow.Id, cancellationToken);
                    if (failure != null)
                    {
                        result.WarningMessage = failure;
                        await _dbContext.SaveChangesAsync(cancellationToken);
                        if (ownTransaction != null) await ownTransaction.CommitAsync(cancellationToken);
                        return result;
                    }
                }
                else
                {
                    contract.Status = ProcurementStatuses.Contract.Completed;
                    contract.CompletedAt = now;
                    Touch(contract, actor, now);
                    _historyWriter.Record(
                        ProcurementDocumentTypes.Contract, contract.Id, contract.ContractNumber, historyAction,
                        pendingStatus, contract.Status, null, new { Process = process, workflow.WorkflowStatus }, actor, now, workflow.Id);
                }
            }
            else
            {
                // Ditolak, dikembalikan, atau ditarik: kontrak kembali berjalan; komitmen dan termin tidak disentuh.
                ClearPendingReason(contract);
                contract.Status = ProcurementStatuses.Contract.Active;
                Touch(contract, actor, now);
                _historyWriter.Record(
                    ProcurementDocumentTypes.Contract, contract.Id, contract.ContractNumber, historyAction,
                    pendingStatus, contract.Status, workflow.CancellationReason, new { Process = process, workflow.WorkflowStatus },
                    actor, now, workflow.Id);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            if (ownTransaction != null) await ownTransaction.CommitAsync(cancellationToken);
        }
        finally
        {
            if (ownTransaction != null) await ownTransaction.DisposeAsync();
        }

        result.CurrentReferenceStatus = contract.Status;
        result.StatusChanged = true;
        await AuditAsync(isTermination ? "ProcurementContract.TerminationWorkflowSync" : "ProcurementContract.CompletionWorkflowSync",
            contract, actor);
        return result;
    }

    /// <summary>
    /// Kode riwayat untuk hasil <c>Wfl</c> penyelesaian/pemutusan. <c>Approved</c> → <c>WF_APPROVED</c> (final); <c>Rejected</c> →
    /// <c>WF_REJECTED</c>, <c>RevisionRequested</c> → <c>WF_RETURNED</c>, <c>Withdrawn</c> → <c>WITHDRAW</c> (ketiganya kembali
    /// <c>ACTIVE</c>). <c>null</c> = tidak memindahkan kontrak.
    /// </summary>
    public static string? ToClosingHistoryAction(string? workflowStatus)
    {
        var status = workflowStatus?.Trim() ?? string.Empty;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Approved) || Eq(status, WorkflowValueConstants.WorkflowStatus.Completed))
            return ProcurementDocumentHistoryActions.WorkflowApproved;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Rejected))
            return ProcurementDocumentHistoryActions.WorkflowRejected;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Returned) || Eq(status, WorkflowValueConstants.WorkflowStatus.RevisionRequested))
            return ProcurementDocumentHistoryActions.WorkflowReturned;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Withdrawn) || Eq(status, WorkflowValueConstants.WorkflowStatus.Cancelled))
            return ProcurementDocumentHistoryActions.Withdraw;
        return null;
    }

    /// <summary>
    /// Terapkan pemutusan yang disetujui dalam transaksi pemanggil (PBJ-DEC-126, 127): komitmen penetapan per unit = nilai ber-BAST,
    /// termin <c>PLANNED</c> yang belum terpenuhi → <c>NOT_APPLICABLE</c>, kontrak <c>TERMINATED</c>. Realokasi dijalankan sebelum data kontrak diubah;
    /// bila gagal, hanya riwayat <c>APPLY_FAILED</c> yang ditambahkan (sekali per galat yang sama) dan pesannya dikembalikan.
    /// </summary>
    private async Task<string?> ApplyTerminationAsync(
        PrcContract contract, Guid actor, DateTimeOffset now, Guid workflowInstanceId, CancellationToken cancellationToken)
    {
        string? failure = null;
        try
        {
            var amounts = await DeliveredAmountsByPackageItemAsync(contract, cancellationToken);
            var error = await _awardService.ReallocateCommitmentAsync(contract.AwardId, amounts, actor, cancellationToken);
            if (error != null) failure = $"Pemutusan disetujui tetapi belum dapat diterapkan. {error}";
        }
        catch (Exception exception) when (exception is InvalidOperationException or ArgumentException or KeyNotFoundException)
        {
            failure = $"Pemutusan disetujui tetapi belum dapat diterapkan: {exception.Message}";
        }

        if (failure != null)
        {
            failure = Truncate(failure, HistoryReasonMaxLength);
            var last = await _dbContext.PrcDocumentHistories.AsNoTracking()
                .Where(h => h.DocumentType == ProcurementDocumentTypes.Contract && h.DocumentId == contract.Id && !h.IsDelete)
                .OrderByDescending(h => h.OccurredAt).ThenByDescending(h => h.CreateDateTime)
                .Select(h => new { h.ActionCode, h.Reason })
                .FirstOrDefaultAsync(cancellationToken);
            if (last == null || last.ActionCode != ProcurementDocumentHistoryActions.ApplyFailed || last.Reason != failure)
                _historyWriter.Record(
                    ProcurementDocumentTypes.Contract, contract.Id, contract.ContractNumber, ProcurementDocumentHistoryActions.ApplyFailed,
                    contract.Status, contract.Status, failure, new { Process = ProcessTermination }, actor, now, workflowInstanceId);
            return failure;
        }

        // Termin dinilai dengan status efektif (BE-PBJ-KP-008 D-10): syarat DATE yang tanggalnya sudah lewat sudah terpenuhi walau
        // belum disimpan, sehingga disimpan CONDITION_MET. Hanya termin yang memang belum terpenuhi menjadi NOT_APPLICABLE.
        // Contoh: termin 2 "Tanggal 1 Desember 2026" diputus 9 Desember → Syarat terpenuhi; termin 3 "BAST ke-2" → Tidak berlaku.
        var today = ProcurementContractStageTracker.Today();
        var plannedTerms = await _dbContext.PrcContractTerms
            .Where(x => x.ContractId == contract.Id && !x.IsDelete && x.Status == ProcurementStatuses.ContractTerm.Planned)
            .ToListAsync(cancellationToken);
        var notApplicableCount = 0;
        var conditionMetCount = 0;
        foreach (var term in plannedTerms)
        {
            var effective = ContractMonitoringLabels.EffectiveTermStatus(
                term.Status, term.ConditionType, term.PlannedDate, contract.Status, today);
            if (effective == ProcurementStatuses.ContractTerm.ConditionMet)
            {
                term.Status = ProcurementStatuses.ContractTerm.ConditionMet;
                term.ConditionMetAt = now;
                conditionMetCount++;
            }
            else
            {
                term.Status = ProcurementStatuses.ContractTerm.NotApplicable;
                notApplicableCount++;
            }

            term.UpdateBy = actor;
            term.UpdateDateTime = now.UtcDateTime;
        }

        var from = contract.Status;
        contract.Status = ProcurementStatuses.Contract.Terminated;
        contract.TerminatedAt = now;
        Touch(contract, actor, now);
        // Cuplikan tanpa nilai uang; nilai ber-BAST hanya tersimpan sebagai komitmen (PBJ-KP-PERM bagian 5–6).
        _historyWriter.Record(
            ProcurementDocumentTypes.Contract, contract.Id, contract.ContractNumber, ProcurementDocumentHistoryActions.WorkflowApproved,
            from, contract.Status, null,
            new
            {
                Process = ProcessTermination, CommitmentReallocated = true, NotApplicableTermCount = notApplicableCount,
                ConditionMetTermCount = conditionMetCount
            },
            actor, now, workflowInstanceId);
        return null;
    }

    /// <summary>
    /// Nilai ber-BAST per barang paket (PBJ-DEC-126). Barang: kuantitas diterima dari BAST berlaku × harga satuan (2 desimal);
    /// barang yang sudah diterima penuh memakai nilai barangnya agar tidak bergeser karena pembulatan. Jasa: Σ nilai tahap yang
    /// sudah diserahterimakan, dibagi ke barang menurut nilai barang, sisa pembulatan ke barang terakhir. Contoh: 5 dari 15 kursi
    /// roda × Rp 2.750.000 → Rp 13.750.000.
    /// </summary>
    private async Task<Dictionary<Guid, decimal>> DeliveredAmountsByPackageItemAsync(PrcContract contract, CancellationToken cancellationToken)
    {
        var tracking = await _stageTracker.TrackAsync([contract.Id], cancellationToken);
        var items = await _dbContext.PrcContractItems.AsNoTracking()
            .Where(x => x.ContractId == contract.Id && !x.IsDelete)
            .OrderBy(x => x.PackageItem!.LineNo)
            .Select(x => new { x.Id, x.PackageItemId, x.CurrentQuantity, x.UnitPrice, x.CurrentAmount })
            .ToListAsync(cancellationToken);
        var result = new Dictionary<Guid, decimal>();

        if (await _contractService.IsGoodsAsync(contract.ProcurementTypeCode, cancellationToken))
        {
            foreach (var item in items)
            {
                var accepted = tracking.AcceptedByContractItem.GetValueOrDefault(item.Id);
                result[item.PackageItemId] = accepted >= item.CurrentQuantity
                    ? item.CurrentAmount
                    : Math.Round(accepted * item.UnitPrice, 2, MidpointRounding.AwayFromZero);
            }
            return result;
        }

        var stages = await _dbContext.PrcContractStages.AsNoTracking()
            .Where(x => x.ContractId == contract.Id && !x.IsDelete)
            .Select(x => new { x.Id, x.StageValue })
            .ToListAsync(cancellationToken);
        var delivered = stages
            .Where(s => tracking.Stages.TryGetValue(s.Id, out var stage) && stage.DeliveryStatus == ProcurementContractStageTracker.Delivered)
            .Sum(s => s.StageValue ?? 0m);
        var itemTotal = items.Sum(x => x.CurrentAmount);
        var allocated = 0m;
        for (var i = 0; i < items.Count; i++)
        {
            var share = i == items.Count - 1
                ? delivered - allocated
                : itemTotal <= 0 ? 0m : Math.Round(delivered * items[i].CurrentAmount / itemTotal, 2, MidpointRounding.AwayFromZero);
            allocated += share;
            result[items[i].PackageItemId] = share;
        }
        return result;
    }

    // ------------------------------------------------------------------ bantuan

    /// <summary>Pengajuan yang sedang menunggu keputusan <c>Wfl</c> beserta status tujuan bila ditarik.</summary>
    private sealed record OpenApproval(Guid WorkflowInstanceId, string ResetStatus, string Process, string Label);

    private static OpenApproval? OpenApprovalOf(PrcContract contract) => contract.Status switch
    {
        ProcurementStatuses.Contract.PendingApproval when contract.WorkflowInstanceId.HasValue =>
            new(contract.WorkflowInstanceId.Value, ProcurementStatuses.Contract.Draft, ProcessContract, "kontrak"),
        ProcurementStatuses.Contract.CompletionPendingApproval when contract.CompletionWorkflowInstanceId.HasValue =>
            new(contract.CompletionWorkflowInstanceId.Value, ProcurementStatuses.Contract.Active, ProcessCompletion, "penyelesaian kontrak"),
        ProcurementStatuses.Contract.TerminationPendingApproval when contract.TerminationWorkflowInstanceId.HasValue =>
            new(contract.TerminationWorkflowInstanceId.Value, ProcurementStatuses.Contract.Active, ProcessTermination, "pemutusan kontrak"),
        _ => null
    };

    /// <summary>
    /// Alasan pengajuan penyelesaian/pemutusan yang batal tidak dibiarkan menempel pada kontrak yang kembali berjalan; alasannya
    /// tetap terbaca di riwayat <c>COMPLETE</c>/<c>TERMINATE</c>.
    /// </summary>
    private static void ClearPendingReason(PrcContract contract)
    {
        if (contract.Status == ProcurementStatuses.Contract.CompletionPendingApproval) contract.CompletionReason = null;
        if (contract.Status == ProcurementStatuses.Contract.TerminationPendingApproval) contract.TerminationReason = null;
    }

    private static string RequireReason(string? reason) =>
        string.IsNullOrWhiteSpace(reason)
            ? throw new ProcurementContractValidationException("PBJ-VAL-177", "Tuliskan alasannya.")
            : reason.Trim();

    /// <summary>409 <c>PBJ-VAL-168</c> bila masih ada addendum draf, menunggu persetujuan, atau dikembalikan.</summary>
    private async Task EnsureNoRunningAddendumAsync(Guid contractId, CancellationToken cancellationToken)
    {
        var running = await _dbContext.PrcContractAddenda.AsNoTracking()
            .Where(x => x.ContractId == contractId && !x.IsDelete && ProcurementAddendumReadModel.RunningStatuses.Contains(x.Status))
            .OrderBy(x => x.CreateDateTime)
            .Select(x => new { x.AddendumNumber })
            .FirstOrDefaultAsync(cancellationToken);
        if (running != null)
            throw ProcurementContractAddendumService.RunningConflict(running.AddendumNumber);
    }

    /// <summary>
    /// 422 <c>PBJ-VAL-176</c> bila ada kuantitas barang atau tahap jasa yang belum ber-BAST (PBJ-DEC-121). Contoh: "Belum dapat
    /// diselesaikan: Kursi Roda sisa 5 belum diserahterimakan."
    /// </summary>
    private async Task EnsureFullyDeliveredAsync(PrcContract contract, CancellationToken cancellationToken)
    {
        var tracking = await _stageTracker.TrackAsync([contract.Id], cancellationToken);
        var missing = new List<string>();
        if (await _contractService.IsGoodsAsync(contract.ProcurementTypeCode, cancellationToken))
        {
            var items = await _dbContext.PrcContractItems.AsNoTracking()
                .Where(x => x.ContractId == contract.Id && !x.IsDelete)
                .OrderBy(x => x.PackageItem!.LineNo)
                .Select(x => new { x.Id, x.CurrentQuantity, x.Item!.ItemName })
                .ToListAsync(cancellationToken);
            foreach (var item in items)
            {
                var remaining = item.CurrentQuantity - tracking.AcceptedByContractItem.GetValueOrDefault(item.Id);
                if (remaining > 0) missing.Add($"{item.ItemName} sisa {ProcurementContractService.FormatQuantity(remaining)}");
            }
        }
        else
        {
            var stages = await _dbContext.PrcContractStages.AsNoTracking()
                .Where(x => x.ContractId == contract.Id && !x.IsDelete)
                .OrderBy(x => x.StageNo)
                .Select(x => new { x.Id, x.StageNo })
                .ToListAsync(cancellationToken);
            foreach (var stage in stages)
            {
                if (!tracking.Stages.TryGetValue(stage.Id, out var stageTracking) ||
                    stageTracking.DeliveryStatus != ProcurementContractStageTracker.Delivered)
                    missing.Add($"tahap {stage.StageNo}");
            }
        }

        if (missing.Count > 0)
            throw new ProcurementContractValidationException(
                "PBJ-VAL-176", $"Belum dapat diselesaikan: {string.Join("; ", missing)} belum diserahterimakan.");
    }

    /// <summary>
    /// Menutup instance penyelesaian/pemutusan sebelumnya yang dikembalikan penyetuju sebelum pengajuan baru, supaya <c>Wfl</c>
    /// tidak menolak karena masih ada alur aktif untuk kontrak ini.
    /// </summary>
    private async Task CloseReturnedClosingApprovalsAsync(PrcContract contract, CancellationToken cancellationToken)
    {
        foreach (var instanceId in new[] { contract.CompletionWorkflowInstanceId, contract.TerminationWorkflowInstanceId })
        {
            var closed = await _approvalGateway.CloseReturnedAsync(
                instanceId, "Pengajuan lama ditutup karena kontrak diajukan untuk diselesaikan atau diputus.", cancellationToken);
            if (!closed.Success)
                throw new ProcurementContractConflictException("PBJ-VAL-160", closed.Message);
        }
    }

    /// <summary>
    /// Urutan pengajuan penyelesaian/pemutusan = jumlah pengajuan tersimpan sebelumnya; bagian kunci idempoten <c>Wfl</c>, sehingga
    /// pengulangan sesudah penyimpanan kontrak gagal mengembalikan instance yang sama.
    /// </summary>
    private Task<int> CountClosingSubmissionsAsync(Guid contractId, string actionCode, string toStatus, CancellationToken cancellationToken) =>
        _dbContext.PrcDocumentHistories.AsNoTracking()
            .CountAsync(h => h.DocumentType == ProcurementDocumentTypes.Contract && h.DocumentId == contractId && !h.IsDelete
                             && h.ActionCode == actionCode && h.ToStatus == toStatus, cancellationToken);

    private static string Truncate(string value, int maxLength) => value.Length <= maxLength ? value : value[..maxLength];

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

/// <summary>
/// Penerap status <c>Wfl</c> untuk pengecualian penyelesaian <c>PBJ_CONTRACT_COMPLETION</c> (BE-PBJ-KP-011): disetujui →
/// <c>COMPLETED</c>; ditolak, dikembalikan, atau ditarik → <c>ACTIVE</c>.
/// </summary>
public sealed class ContractCompletionWorkflowStatusApplier : IProcurementWorkflowStatusApplier
{
    private readonly IServiceProvider _serviceProvider;

    public ContractCompletionWorkflowStatusApplier(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public string DocumentType => ProcurementDocumentTypes.ContractCompletion;

    public Task<WorkflowReferenceLifecycleSynchronizationResult> ApplyAsync(
        TrxWorkflowInstance workflow, Guid actorUserId, CancellationToken cancellationToken) =>
        _serviceProvider.GetRequiredService<ProcurementContractApprovalService>()
            .ApplyClosingWorkflowStatusAsync(workflow, actorUserId, isTermination: false, cancellationToken);
}

/// <summary>
/// Penerap status <c>Wfl</c> untuk pemutusan <c>PBJ_CONTRACT_TERMINATION</c> (BE-PBJ-KP-011): disetujui → <c>TERMINATED</c> dan
/// komitmen = nilai ber-BAST; ditolak, dikembalikan, atau ditarik → <c>ACTIVE</c>.
/// </summary>
public sealed class ContractTerminationWorkflowStatusApplier : IProcurementWorkflowStatusApplier
{
    private readonly IServiceProvider _serviceProvider;

    public ContractTerminationWorkflowStatusApplier(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public string DocumentType => ProcurementDocumentTypes.ContractTermination;

    public Task<WorkflowReferenceLifecycleSynchronizationResult> ApplyAsync(
        TrxWorkflowInstance workflow, Guid actorUserId, CancellationToken cancellationToken) =>
        _serviceProvider.GetRequiredService<ProcurementContractApprovalService>()
            .ApplyClosingWorkflowStatusAsync(workflow, actorUserId, isTermination: true, cancellationToken);
}

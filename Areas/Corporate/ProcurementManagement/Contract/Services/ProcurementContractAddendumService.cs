using System.Linq.Expressions;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;

/// <summary>
/// Addendum kontrak: draf, ajukan, tarik, sinkron ulang, dan penerap <c>Wfl</c> <c>PBJ-KTR-ADD</c> (BE-PBJ-KP-010; PBJ-KP-API 1.0
/// §Procurement Contract Addendum; PBJ-KP-STATE 1.0 bagian 2–3; PBJ-KP-VAL 1.0 <c>PBJ-VAL-090</c>, <c>091</c>, <c>160</c>,
/// <c>164</c>..<c>166</c>, <c>168</c>..<c>170</c>; PBJ-KP-INT 1.0 bagian 2; PBJ-DEC-116, 117, 131, 133, 137).
/// </summary>
/// <remarks>
/// <para><b>Usulan lengkap</b>: setiap addendum menyimpan kuantitas dan harga baru untuk <i>semua</i> barang kontrak, tahap usulan,
/// dan termin usulan. Yang tidak disebut saat dibuat disalin dari kontrak, sehingga addendum waktu cukup mengisi tanggal akhir baru
/// dan tahap yang digeser. Nilai barang yang tidak berubah tetap memakai nilai tersimpan; yang berubah = round(kuantitas × harga, 2);
/// nilai usulan = Σ nilai barang. Barang baru tidak dapat ditambahkan (PBJ-DEC-133, <c>D-KP-02</c>).</para>
/// <para><b>Aturan</b> (dibuat, diubah, diajukan, dan diperiksa ulang saat diterapkan): sekurang-kurangnya satu jenis perubahan
/// (<c>169</c>); kuantitas baru ≥ kuantitas ber-BAST (<c>170</c>); tahap wajib ada dan cocok dengan kuantitas baru, jasa Σ nilai
/// tahap = nilai usulan (<c>165</c>); tanggal janji di dalam masa kontrak baru (<c>164</c>); Σ termin usulan = nilai usulan dan
/// syarat "BAST ke-n" ≤ jumlah tahap (<c>166</c>) — aturan yang sama dengan form kontrak
/// (<see cref="ProcurementContractService.ValidateDraft"/>). Saat diajukan, isi yang sama persis dengan kontrak ditolak
/// <c>169</c>.</para>
/// <para><b>Satu addendum berjalan per kontrak</b> (PBJ-DEC-137): addendum <c>DRAFT</c>/<c>PENDING_APPROVAL</c>/<c>RETURNED</c>
/// menahan kontraknya (409 <c>PBJ-VAL-168</c>); index unik parsial <c>IX_PrcContractAddendum_OpenPerContract</c> menahan dua
/// pembuatan bersamaan. Kontrak tetap <c>ACTIVE</c> selama addendum berjalan.</para>
/// <para><b>Ajukan</b>: pratinjau komitmen penetapan (<see cref="ProcurementAwardService.PreviewCommitmentReallocationAsync"/>)
/// menentukan <c>IsOverBudget</c>; bila satu garis pagu saja terlewati, kondisi <c>PBJ_OVER_BUDGET</c> ikut dikirim sehingga langkah
/// bersyarat aktif (PBJ-DEC-116, 137) — tidak ditolak. Nomor <c>ADD-…</c> dialokasikan pada pengajuan pertama sebelum <c>Wfl</c>;
/// nominal penentu jenjang = nilai usulan. Contoh API: kontrak pemeliharaan AC Rp 120 juta, kunjungan 12 → 13, termin Σ Rp 130
/// juta, sisa pagu unit Rp 5 juta → <c>isOverBudget: true</c>.</para>
/// <para><b>Disetujui</b> (<see cref="ApplyWorkflowStatusAsync"/>), satu transaksi: realokasi komitmen penetapan per unit
/// (<see cref="ProcurementAwardService.ReallocateCommitmentAsync"/>, PBJ-DEC-117) lalu barang, tahap (perubahan tanggal janji
/// tercatat sumber <c>ADDENDUM</c>), termin (diganti himpunan usulan, syarat dihitung ulang), nilai, dan tanggal akhir kontrak.
/// Garis pagu belum ada, atau usulan tidak lagi sah (mis. BAST baru membuat kuantitas ber-BAST melebihi kuantitas baru) → tidak
/// ada yang diubah, addendum tetap <c>PENDING_APPROVAL</c>, galat dicatat di riwayat (<c>APPLY_FAILED</c>) untuk sinkron ulang
/// (pola PBJ-DEC-094). Dikembalikan → <c>RETURNED</c>; ditolak → <c>REJECTED</c> final, kontrak tidak berubah; ditarik →
/// <c>DRAFT</c>.</para>
/// <para><b>Harga tertutup</b> (PBJ-DEC-131): tanpa <c>ProcurementContract : ReadPrice</c> semua nilai uang dan pratinjau komitmen
/// bernilai <c>null</c>; mengisi harga satuan, termin, atau nilai tahap → 403. Nilai uang tidak masuk logger maupun cuplikan
/// riwayat.</para>
/// </remarks>
public sealed class ProcurementContractAddendumService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Contract";
    private const string NotFoundMessage = "Addendum tidak ditemukan atau di luar cakupan Anda.";
    private const string ContractNotFoundMessage = "Kontrak tidak ditemukan atau di luar cakupan Anda.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";
    private const string ConfigurationMissingMessage = "Alur persetujuan pengadaan belum dikonfigurasi. Hubungi administrator.";
    private const string NoChangeMessage = "Addendum tidak mengubah apa pun.";
    private const string PriceForbiddenMessage =
        "Anda tidak berwenang mengisi harga satuan, nilai termin, atau nilai tahap addendum. Minta pengguna yang berwenang melihat harga untuk mengisinya.";
    private const string OpenPerContractIndex = "IX_PrcContractAddendum_OpenPerContract";
    private const int ScheduleReasonMaxLength = 500;
    private const int HistoryReasonMaxLength = 1000;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static readonly IReadOnlySet<string> EditableStatuses = new HashSet<string>(StringComparer.Ordinal)
    {
        ProcurementStatuses.ContractAddendum.Draft,
        ProcurementStatuses.ContractAddendum.Returned
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementContractService _contractService;
    private readonly ProcurementAwardService _awardService;
    private readonly ProcurementContractStageTracker _stageTracker;
    private readonly ProcurementApprovalGateway _approvalGateway;
    private readonly WorkflowReferenceLifecycleService _lifecycleService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly NumberSeriesAllocator _numberAllocator;
    private readonly LoggerService _loggerService;

    public ProcurementContractAddendumService(
        ApplicationDbContext dbContext,
        ProcurementContractService contractService,
        ProcurementAwardService awardService,
        ProcurementContractStageTracker stageTracker,
        ProcurementApprovalGateway approvalGateway,
        WorkflowReferenceLifecycleService lifecycleService,
        ProcurementDocumentHistoryWriter historyWriter,
        NumberSeriesAllocator numberAllocator,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _contractService = contractService;
        _awardService = awardService;
        _stageTracker = stageTracker;
        _approvalGateway = approvalGateway;
        _lifecycleService = lifecycleService;
        _historyWriter = historyWriter;
        _numberAllocator = numberAllocator;
        _loggerService = loggerService;
    }

    // ------------------------------------------------------------------ baca

    public Task<AddendumFilterMetadataResponse> GetFilterMetadataAsync() =>
        Task.FromResult(new AddendumFilterMetadataResponse
        {
            StatusOptions = ProcurementAddendumReadModel.StatusOptions(),
            ChangeTypeOptions = ProcurementAddendumReadModel.ChangeTypeOptions()
        });

    /// <summary>Perubahan Kontrak (menu 7) dalam cakupan unit kontrak pengguna. Periode = tanggal addendum dibuat.</summary>
    public async Task<PagedResult<AddendumListItem>> GetPagedAsync(
        ClaimsPrincipal user, AddendumQuery request, CancellationToken cancellationToken)
    {
        var period = ProcurementPeriodFilter.Resolve(request.StartDate, request.EndDate, request.CustomPeriod);
        var canViewPrice = await _contractService.CanViewPriceAsync(user);
        var query = (await ScopedAsync(user, cancellationToken)).WhereCreatedWithin(period);
        if (Upper(request.Status) is { } status) query = query.Where(x => x.Status == status);
        if (Upper(request.ChangeType) is { } changeType)
        {
            query = changeType switch
            {
                ProcurementAddendumReadModel.ChangeValue => query.Where(x => x.ChangesValue),
                ProcurementAddendumReadModel.ChangeTime => query.Where(x => x.ChangesTime),
                ProcurementAddendumReadModel.ChangeScope => query.Where(x => x.ChangesScope),
                _ => query.Where(x => false)
            };
        }
        if (request.ContractId.HasValue) query = query.Where(x => x.ContractId == request.ContractId.Value);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x =>
                (x.AddendumNumber != null && x.AddendumNumber.ToUpper().Contains(search))
                || x.Reason.ToUpper().Contains(search)
                || (x.Contract!.ContractNumber != null && x.Contract.ContractNumber.ToUpper().Contains(search))
                || x.Contract.PurchaseOrderNumber.ToUpper().Contains(search)
                || x.Contract.Package!.Title.ToUpper().Contains(search)
                || (x.Contract.Package.PackageNumber != null && x.Contract.Package.PackageNumber.ToUpper().Contains(search))
                || x.Contract.Supplier!.SupplierName.ToUpper().Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(x => x.CreateDateTime).ThenByDescending(x => x.AddendumNumber)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(ProcurementAddendumReadModel.ListProjection(_dbContext))
            .ToListAsync(cancellationToken);
        foreach (var item in items) ProcurementAddendumReadModel.Finish(item, canViewPrice);
        return new PagedResult<AddendumListItem>
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalData = total,
            TotalPage = request.PageSize <= 0 ? 0 : (int)Math.Ceiling(total / (double)request.PageSize),
            Items = items
        };
    }

    public async Task<AddendumResponse> GetByIdAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        return await BuildResponseAsync(id, await _contractService.CanViewPriceAsync(user), cancellationToken);
    }

    public async Task<List<DocumentHistoryResponse>> GetHistoryAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        return await _historyWriter.ReadAsync(ProcurementDocumentTypes.ContractAddendum, id, cancellationToken);
    }

    // ------------------------------------------------------------------ buat dan ubah draf

    /// <summary>
    /// Buat addendum draf. Urutan: kontrak wajib dipilih (400) → cakupan kontrak (404) → kontrak <c>ACTIVE</c> (409
    /// <c>PBJ-VAL-160</c>) → tidak ada addendum berjalan (409 <c>PBJ-VAL-168</c>) → isian (400) → izin harga (403) → aturan usulan
    /// (422 <c>169</c>, <c>170</c>, <c>164</c>..<c>166</c>).
    /// </summary>
    public async Task<AddendumResponse> CreateAsync(ClaimsPrincipal user, CreateAddendumRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        if (!request.ContractId.HasValue || request.ContractId.Value == Guid.Empty)
            throw new ProcurementContractBadRequestException("Kontrak wajib dipilih.");
        var contractId = request.ContractId.Value;
        if (!await _contractService.IsInScopeAsync(user, contractId, cancellationToken))
            throw new KeyNotFoundException(ContractNotFoundMessage);

        var snapshot = await LoadContractAsync(contractId, cancellationToken);
        EnsureContractActive(snapshot.Contract);
        await EnsureNoRunningAddendumAsync(contractId, null, cancellationToken);

        var header = NormalizeHeader(request.ChangesValue, request.ChangesTime, request.ChangesScope, request.Reason, request.NewEndDate);
        var itemOverrides = NormalizeItems(snapshot, request.Items);
        var requestedStages = request.Stages == null ? null : ProcurementContractService.NormalizeStages(request.Stages);
        var requestedTerms = request.Terms == null ? null : ProcurementContractService.NormalizeTerms(request.Terms);
        var canViewPrice = await _contractService.CanViewPriceAsync(user);
        EnsurePriceInputAllowed(canViewPrice, request.Items, request.Stages, request.Terms != null);

        var baseItems = snapshot.Items.ToDictionary(x => x.Id, x => new ProposedItem(x.CurrentQuantity, x.UnitPrice));
        var proposal = BuildProposal(
            snapshot, header, baseItems, itemOverrides,
            requestedStages ?? ProcurementContractService.FromEntities(snapshot.StageRows, snapshot.StageItemRows, snapshot.Items),
            requestedTerms ?? ProcurementContractService.FromEntities(snapshot.TermRows));
        ValidateProposal(snapshot, proposal, canViewPrice, requireChange: false);

        var now = DateTimeOffset.UtcNow;
        var addendum = new PrcContractAddendum
        {
            ContractId = contractId,
            Status = ProcurementStatuses.ContractAddendum.Draft,
            RowVersion = Guid.NewGuid(),
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        };
        WriteProposal(addendum, proposal);
        _dbContext.PrcContractAddenda.Add(addendum);
        _dbContext.PrcContractAddendumItems.AddRange(snapshot.Items.Select(x => new PrcContractAddendumItem
        {
            AddendumId = addendum.Id,
            ContractItemId = x.Id,
            NewQuantity = proposal.Items[x.Id].Quantity,
            NewUnitPrice = proposal.Items[x.Id].UnitPrice,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        }));
        _historyWriter.Record(
            ProcurementDocumentTypes.ContractAddendum, addendum.Id, null, ProcurementDocumentHistoryActions.Create,
            null, addendum.Status, null, ProposalSnapshot(snapshot, proposal, contractId), actorUserId, now);
        await SaveAsync(contractId, cancellationToken);

        await AuditAsync("ProcurementContractAddendum.Create", addendum, actorUserId);
        return await BuildResponseAsync(addendum.Id, canViewPrice, cancellationToken);
    }

    /// <summary>
    /// Ubah addendum <c>DRAFT</c>/<c>RETURNED</c>: cakupan (404) → status (409 <c>PBJ-VAL-160</c>) → versi data (409
    /// <c>PBJ-VAL-090</c>) → kontrak masih <c>ACTIVE</c> (409 <c>160</c>) → isian (400) → izin harga (403) → aturan usulan (422).
    /// </summary>
    public async Task<AddendumResponse> UpdateAsync(
        ClaimsPrincipal user, Guid id, UpdateAddendumRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        // Dimuat lewat query sendiri (ter-track): subquery cakupan memakai AsNoTracking yang berlaku ke seluruh query.
        var addendum = await _dbContext.PrcContractAddenda.FirstAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
        if (!EditableStatuses.Contains(addendum.Status))
            throw StatusConflict(addendum.Status);
        if (addendum.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);

        var snapshot = await LoadContractAsync(addendum.ContractId, cancellationToken);
        EnsureContractActive(snapshot.Contract);
        var header = NormalizeHeader(request.ChangesValue, request.ChangesTime, request.ChangesScope, request.Reason, request.NewEndDate);
        var itemOverrides = NormalizeItems(snapshot, request.Items);
        var requestedStages = request.Stages == null ? null : ProcurementContractService.NormalizeStages(request.Stages);
        var requestedTerms = request.Terms == null ? null : ProcurementContractService.NormalizeTerms(request.Terms);
        var canViewPrice = await _contractService.CanViewPriceAsync(user);
        EnsurePriceInputAllowed(canViewPrice, request.Items, request.Stages, request.Terms != null);

        var itemRows = await _dbContext.PrcContractAddendumItems
            .Where(x => x.AddendumId == id && !x.IsDelete).ToListAsync(cancellationToken);
        var stored = ReadProposal(addendum, itemRows, snapshot);
        var proposal = BuildProposal(
            snapshot, header, stored.Items, itemOverrides, requestedStages ?? stored.Stages, requestedTerms ?? stored.Terms);
        ValidateProposal(snapshot, proposal, canViewPrice, requireChange: false);

        var now = DateTimeOffset.UtcNow;
        WriteProposal(addendum, proposal);
        SyncItemRows(addendum.Id, itemRows, snapshot, proposal, actorUserId, now);
        Touch(addendum, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.ContractAddendum, addendum.Id, addendum.AddendumNumber, ProcurementDocumentHistoryActions.Update,
            addendum.Status, addendum.Status, null, ProposalSnapshot(snapshot, proposal, addendum.ContractId), actorUserId, now);
        await SaveAsync(null, cancellationToken);

        await AuditAsync("ProcurementContractAddendum.Update", addendum, actorUserId);
        return await BuildResponseAsync(addendum.Id, canViewPrice, cancellationToken);
    }

    // ------------------------------------------------------------------ ajukan, tarik, sinkron ulang

    /// <summary>
    /// Ajukan ke <c>PBJ-KTR-ADD</c>: cakupan (404) → status (409 <c>PBJ-VAL-160</c>) → versi data (409 <c>PBJ-VAL-090</c>) → kontrak
    /// <c>ACTIVE</c> (409 <c>160</c>) → aturan usulan termasuk "tidak mengubah apa pun" (422) → pratinjau komitmen (<c>IsOverBudget</c>)
    /// → <c>Wfl</c> (409 <c>PBJ-VAL-091</c> bila definisi belum aktif; addendum tetap <c>DRAFT</c>).
    /// </summary>
    public async Task<AddendumResponse> SubmitAsync(
        ClaimsPrincipal user, Guid id, SubmitAddendumRequest request, string? idempotencyKey, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var canViewPrice = await _contractService.CanViewPriceAsync(user);
        if (await _historyWriter.HasIdempotencyKeyAsync(
                ProcurementDocumentTypes.ContractAddendum, id, ProcurementDocumentHistoryActions.Submit, idempotencyKey, cancellationToken))
            return await BuildResponseAsync(id, canViewPrice, cancellationToken);

        var addendum = await _dbContext.PrcContractAddenda.AsNoTracking().FirstAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
        if (!EditableStatuses.Contains(addendum.Status))
            throw StatusConflict(addendum.Status);
        if (addendum.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);

        var snapshot = await LoadContractAsync(addendum.ContractId, cancellationToken);
        EnsureContractActive(snapshot.Contract);
        var itemRows = await _dbContext.PrcContractAddendumItems.AsNoTracking()
            .Where(x => x.AddendumId == id && !x.IsDelete).ToListAsync(cancellationToken);
        var proposal = ReadProposal(addendum, itemRows, snapshot);
        ValidateProposal(snapshot, proposal, canViewPrice, requireChange: true);

        var isOverBudget = false;
        if (HasAmountChange(snapshot, proposal))
        {
            try
            {
                var preview = await _awardService.PreviewCommitmentReallocationAsync(
                    snapshot.Contract.AwardId, AmountsByPackageItem(snapshot, proposal), cancellationToken);
                isOverBudget = preview.ExceedsAny;
            }
            catch (Exception exception) when (exception is InvalidOperationException or ArgumentException)
            {
                throw new ProcurementContractConflictException("PBJ-VAL-160",
                    $"Komitmen pagu penetapan kontrak ini tidak dapat dihitung ulang: {exception.Message}");
            }
        }

        // Wfl lebih dulu, sebelum entity apa pun dilacak (Wfl menyimpan context yang sama).
        var closed = await _approvalGateway.CloseReturnedAsync(
            addendum.WorkflowInstanceId, "Addendum diajukan ulang setelah diperbaiki.", cancellationToken);
        if (!closed.Success)
            throw new ProcurementContractConflictException("PBJ-VAL-160", closed.Message);

        var number = addendum.AddendumNumber ?? await AllocateNumberAsync(actorUserId, cancellationToken);
        var submissionCount = addendum.SubmissionCount + 1;
        var approval = await _approvalGateway.SubmitAsync(
            new ProcurementApprovalRequest(
                ProcurementDocumentTypes.ContractAddendum, addendum.Id, number, ProcurementWorkflowCodes.ContractAddendumDefinition,
                actorUserId, proposal.ProposedValue,
                isOverBudget ? new[] { ProcurementWorkflowCodes.OverBudgetCondition } : Array.Empty<string>(),
                submissionCount),
            cancellationToken);
        if (!approval.Success)
            throw new ProcurementContractConflictException(
                "PBJ-VAL-091", approval.ConfigurationMissing ? ConfigurationMissingMessage : approval.Message);

        var entity = await _dbContext.PrcContractAddenda.FirstAsync(x => x.Id == id, cancellationToken);
        await _dbContext.Entry(entity).ReloadAsync(cancellationToken);
        if (entity.RowVersion != addendum.RowVersion || !EditableStatuses.Contains(entity.Status))
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);

        var now = DateTimeOffset.UtcNow;
        var fromStatus = entity.Status;
        entity.AddendumNumber = number;
        entity.Status = ProcurementStatuses.ContractAddendum.PendingApproval;
        entity.SubmissionCount = submissionCount;
        entity.WorkflowInstanceId = approval.WorkflowInstanceId;
        entity.SubmittedAt = now;
        entity.IsOverBudget = isOverBudget;
        entity.ProposedValue = proposal.ProposedValue;
        Touch(entity, actorUserId, now);
        // Tanpa nilai uang di cuplikan riwayat (PBJ-KP-PERM bagian 6).
        _historyWriter.Record(
            ProcurementDocumentTypes.ContractAddendum, entity.Id, number, ProcurementDocumentHistoryActions.Submit,
            fromStatus, entity.Status, null,
            new { idempotencyKey = idempotencyKey?.Trim(), submissionCount, entity.IsOverBudget, entity.ContractId },
            actorUserId, now, approval.WorkflowInstanceId);
        await SaveAsync(null, cancellationToken);

        await AuditAsync("ProcurementContractAddendum.Submit", entity, actorUserId);
        return await BuildResponseAsync(id, canViewPrice, cancellationToken);
    }

    /// <summary>Tarik pengajuan yang belum diputus; hanya pengaju (pemohon instance <c>Wfl</c>). Addendum kembali <c>DRAFT</c>.</summary>
    public async Task<AddendumResponse> WithdrawAsync(
        ClaimsPrincipal user, Guid id, WithdrawAddendumRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var addendum = await _dbContext.PrcContractAddenda.AsNoTracking().FirstAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
        if (addendum.Status != ProcurementStatuses.ContractAddendum.PendingApproval || !addendum.WorkflowInstanceId.HasValue)
            throw StatusConflict(addendum.Status);
        if (addendum.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        var requester = await _dbContext.Set<TrxWorkflowInstance>().AsNoTracking()
            .Where(x => x.Id == addendum.WorkflowInstanceId.Value)
            .Select(x => x.RequestedByUserId)
            .FirstOrDefaultAsync(cancellationToken);
        if (requester != actorUserId)
            throw new ProcurementContractForbiddenException("Hanya pengaju yang dapat menarik pengajuan addendum ini.");

        var reason = string.IsNullOrWhiteSpace(request.Reason) ? "Pengajuan addendum ditarik pengaju." : request.Reason.Trim();
        var withdrawn = await _approvalGateway.WithdrawAsync(addendum.WorkflowInstanceId.Value, reason, cancellationToken);
        if (!withdrawn.Success)
            throw new ProcurementContractConflictException("PBJ-VAL-160", withdrawn.Message);

        // Penerap status mungkin sudah memindahkan addendum saat penarikan disinkronkan; bila belum, dipindahkan di sini.
        var entity = await _dbContext.PrcContractAddenda.FirstAsync(x => x.Id == id, cancellationToken);
        await _dbContext.Entry(entity).ReloadAsync(cancellationToken);
        if (entity.Status != ProcurementStatuses.ContractAddendum.Draft)
        {
            if (entity.Status != ProcurementStatuses.ContractAddendum.PendingApproval)
                throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
            var now = DateTimeOffset.UtcNow;
            entity.Status = ProcurementStatuses.ContractAddendum.Draft;
            Touch(entity, actorUserId, now);
            _historyWriter.Record(
                ProcurementDocumentTypes.ContractAddendum, entity.Id, entity.AddendumNumber, ProcurementDocumentHistoryActions.Withdraw,
                ProcurementStatuses.ContractAddendum.PendingApproval, entity.Status, reason, null, actorUserId, now, entity.WorkflowInstanceId);
            await SaveAsync(null, cancellationToken);
        }

        await AuditAsync("ProcurementContractAddendum.Withdraw", entity, actorUserId);
        return await BuildResponseAsync(id, await _contractService.CanViewPriceAsync(user), cancellationToken);
    }

    /// <summary>
    /// Sinkron ulang hasil <c>Wfl</c> yang belum diterapkan, mis. sesudah garis pagu yang hilang disusun (<c>AT-KP-35</c>; pola
    /// <c>BE-PBJ-008</c>).
    /// </summary>
    public async Task<AddendumResponse> SynchronizeWorkflowAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var workflowInstanceId = await _dbContext.PrcContractAddenda.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => x.WorkflowInstanceId)
            .FirstAsync(cancellationToken);
        if (!workflowInstanceId.HasValue)
            throw new ProcurementContractConflictException("PBJ-VAL-160", "Addendum belum pernah diajukan ke persetujuan.");

        await _lifecycleService.SynchronizeAsync(workflowInstanceId.Value, actorUserId, allowAutoApply: true, cancellationToken);
        return await BuildResponseAsync(id, await _contractService.CanViewPriceAsync(user), cancellationToken);
    }

    // ------------------------------------------------------------------ hasil approval

    /// <summary>
    /// Menerapkan status <c>Wfl</c> <c>PBJ-KTR-ADD</c> ke addendum (PBJ-KP-STATE 1.0 bagian 2). Hanya addendum
    /// <c>PENDING_APPROVAL</c> yang tertaut ke instance ini yang diproses; pemanggilan ulang sesudah final tidak mengubah apa pun.
    /// Persetujuan yang belum dapat diterapkan mengembalikan <see cref="WorkflowReferenceLifecycleSynchronizationResult.WarningMessage"/>
    /// tanpa memindahkan status.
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

        var addendum = await _dbContext.PrcContractAddenda.FirstOrDefaultAsync(x => x.Id == workflow.ReferenceId && !x.IsDelete, cancellationToken);
        if (addendum == null) return result;
        result.PreviousReferenceStatus = addendum.Status;
        result.CurrentReferenceStatus = addendum.Status;

        var target = ToAddendumStatus(workflow.WorkflowStatus);
        if (addendum.WorkflowInstanceId != workflow.Id ||
            addendum.Status != ProcurementStatuses.ContractAddendum.PendingApproval ||
            target == null || target == addendum.Status)
            return result;

        var actor = actorUserId == Guid.Empty ? workflow.RequestedByUserId : actorUserId;
        var now = DateTimeOffset.UtcNow;
        var ownTransaction = _dbContext.Database.CurrentTransaction == null
            ? await _dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;
        try
        {
            if (target == ProcurementStatuses.ContractAddendum.Approved)
            {
                var failure = await ApplyApprovalAsync(addendum, actor, now, workflow.Id, cancellationToken);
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
                var action = target switch
                {
                    ProcurementStatuses.ContractAddendum.Rejected => ProcurementDocumentHistoryActions.WorkflowRejected,
                    ProcurementStatuses.ContractAddendum.Draft => ProcurementDocumentHistoryActions.Withdraw,
                    _ => ProcurementDocumentHistoryActions.WorkflowReturned
                };
                var from = addendum.Status;
                addendum.Status = target;
                Touch(addendum, actor, now);
                _historyWriter.Record(
                    ProcurementDocumentTypes.ContractAddendum, addendum.Id, addendum.AddendumNumber, action, from, target,
                    workflow.CancellationReason, new { workflow.WorkflowStatus }, actor, now, workflow.Id);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            if (ownTransaction != null) await ownTransaction.CommitAsync(cancellationToken);
        }
        finally
        {
            if (ownTransaction != null) await ownTransaction.DisposeAsync();
        }

        result.CurrentReferenceStatus = addendum.Status;
        result.StatusChanged = true;
        await AuditAsync("ProcurementContractAddendum.WorkflowSync", addendum, actor);
        return result;
    }

    /// <summary>
    /// Pemetaan status <c>Wfl</c> → status addendum. <c>Approved</c> → <c>APPROVED</c>; <c>RevisionRequested</c> → <c>RETURNED</c>;
    /// <c>Rejected</c> → <c>REJECTED</c>; <c>Withdrawn</c> → <c>DRAFT</c>. <c>null</c> = tidak memindahkan addendum.
    /// </summary>
    public static string? ToAddendumStatus(string? workflowStatus)
    {
        var status = workflowStatus?.Trim() ?? string.Empty;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Approved) || Eq(status, WorkflowValueConstants.WorkflowStatus.Completed))
            return ProcurementStatuses.ContractAddendum.Approved;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Rejected))
            return ProcurementStatuses.ContractAddendum.Rejected;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Returned) || Eq(status, WorkflowValueConstants.WorkflowStatus.RevisionRequested))
            return ProcurementStatuses.ContractAddendum.Returned;
        if (Eq(status, WorkflowValueConstants.WorkflowStatus.Withdrawn) || Eq(status, WorkflowValueConstants.WorkflowStatus.Cancelled))
            return ProcurementStatuses.ContractAddendum.Draft;
        return null;
    }

    /// <summary>
    /// Terapkan addendum yang disetujui ke kontrak dan komitmen dalam transaksi pemanggil. Semua pemeriksaan dan realokasi yang dapat
    /// gagal dijalankan sebelum data kontrak diubah; bila gagal, hanya riwayat <c>APPLY_FAILED</c> yang ditambahkan (sekali per galat
    /// yang sama) dan pesannya dikembalikan.
    /// </summary>
    private async Task<string?> ApplyApprovalAsync(
        PrcContractAddendum addendum, Guid actor, DateTimeOffset now, Guid workflowInstanceId, CancellationToken cancellationToken)
    {
        var snapshot = await LoadContractAsync(addendum.ContractId, cancellationToken, tracked: true);
        var itemRows = await _dbContext.PrcContractAddendumItems.AsNoTracking()
            .Where(x => x.AddendumId == addendum.Id && !x.IsDelete).ToListAsync(cancellationToken);
        var proposal = ReadProposal(addendum, itemRows, snapshot);

        string? failure = null;
        if (snapshot.Contract.Status != ProcurementStatuses.Contract.Active)
        {
            failure = $"Addendum disetujui tetapi belum dapat diterapkan: kontrak berstatus {ProcurementContractService.LabelOf(snapshot.Contract.Status)}.";
        }
        else
        {
            try
            {
                // Rincian tanpa nilai uang karena pesan ini tersimpan di riwayat yang dibaca pengguna tanpa izin harga.
                ValidateProposal(snapshot, proposal, canViewPrice: false, requireChange: false);
            }
            catch (Exception exception) when (exception is ProcurementContractValidationException or ProcurementContractBadRequestException)
            {
                failure = $"Addendum disetujui tetapi belum dapat diterapkan: {exception.Message}";
            }
        }

        var amountChanged = failure == null && HasAmountChange(snapshot, proposal);
        if (amountChanged)
        {
            try
            {
                var error = await _awardService.ReallocateCommitmentAsync(
                    snapshot.Contract.AwardId, AmountsByPackageItem(snapshot, proposal), actor, cancellationToken);
                if (error != null) failure = $"Addendum disetujui tetapi belum dapat diterapkan. {error}";
            }
            catch (Exception exception) when (exception is InvalidOperationException or ArgumentException)
            {
                failure = $"Addendum disetujui tetapi belum dapat diterapkan: {exception.Message}";
            }
        }

        if (failure != null)
        {
            failure = Truncate(failure, HistoryReasonMaxLength);
            var last = await _dbContext.PrcDocumentHistories.AsNoTracking()
                .Where(h => h.DocumentType == ProcurementDocumentTypes.ContractAddendum && h.DocumentId == addendum.Id && !h.IsDelete)
                .OrderByDescending(h => h.OccurredAt).ThenByDescending(h => h.CreateDateTime)
                .Select(h => new { h.ActionCode, h.Reason })
                .FirstOrDefaultAsync(cancellationToken);
            if (last == null || last.ActionCode != ProcurementDocumentHistoryActions.ApplyFailed || last.Reason != failure)
                _historyWriter.Record(
                    ProcurementDocumentTypes.ContractAddendum, addendum.Id, addendum.AddendumNumber, ProcurementDocumentHistoryActions.ApplyFailed,
                    addendum.Status, addendum.Status, failure, new { addendum.ContractId }, actor, now, workflowInstanceId);
            return failure;
        }

        var contract = snapshot.Contract;
        var changedItems = 0;
        foreach (var item in snapshot.Items)
        {
            var proposed = proposal.Items[item.Id];
            if (proposed.Quantity == item.CurrentQuantity && proposed.UnitPrice == item.UnitPrice) continue;
            item.CurrentAmount = AmountOf(item, proposed);
            item.CurrentQuantity = proposed.Quantity;
            item.UnitPrice = proposed.UnitPrice;
            item.UpdateBy = actor;
            item.UpdateDateTime = now.UtcDateTime;
            changedItems++;
        }

        // Perubahan tanggal janji tahap yang sudah ada tercatat bersumber ADDENDUM (PBJ-DEC-119); tahap tetap memakai baris yang
        // sama menurut nomor tahap sehingga pemeriksaan jasa yang menunjuk tahap itu tidak terlepas.
        var scheduleReason = Truncate($"Addendum {addendum.AddendumNumber}: {addendum.Reason}", ScheduleReasonMaxLength);
        var scheduleChanges = 0;
        foreach (var stage in snapshot.StageRows)
        {
            var draft = proposal.Stages.FirstOrDefault(x => x.StageNo == stage.StageNo);
            if (draft == null || draft.PromisedDate == stage.PromisedDate) continue;
            _dbContext.PrcContractScheduleChanges.Add(new PrcContractScheduleChange
            {
                StageId = stage.Id,
                OldPromisedDate = stage.PromisedDate,
                NewPromisedDate = draft.PromisedDate,
                Source = ProcurementStatuses.ScheduleChangeSource.Addendum,
                AddendumId = addendum.Id,
                Reason = scheduleReason,
                ChangedByUserId = actor,
                CreateBy = actor,
                CreateDateTime = now.UtcDateTime
            });
            scheduleChanges++;
        }

        _contractService.ApplyStages(
            contract.Id, snapshot.StageRows, snapshot.StageItemRows, proposal.Stages, snapshot.IsGoods, Lines(snapshot, proposal), actor, now);
        _contractService.ApplyTerms(contract.Id, snapshot.TermRows, proposal.Terms, actor, now);
        await RecalculateTermsAsync(contract.Id, actor, now, cancellationToken);

        var oldEndDate = contract.EndDate;
        contract.CurrentValue = proposal.ProposedValue;
        if (addendum.ChangesTime && addendum.NewEndDate.HasValue) contract.EndDate = addendum.NewEndDate.Value;
        contract.RowVersion = Guid.NewGuid();
        contract.UpdateBy = actor;
        contract.UpdateDateTime = now.UtcDateTime;

        addendum.Status = ProcurementStatuses.ContractAddendum.Approved;
        addendum.ApprovedAt = now;
        Touch(addendum, actor, now);

        // Cuplikan tanpa nilai uang (PBJ-KP-PERM bagian 6).
        _historyWriter.Record(
            ProcurementDocumentTypes.ContractAddendum, addendum.Id, addendum.AddendumNumber, ProcurementDocumentHistoryActions.WorkflowApproved,
            ProcurementStatuses.ContractAddendum.PendingApproval, addendum.Status, null,
            new { CommitmentReallocated = amountChanged, ChangedItemCount = changedItems, ScheduleChangeCount = scheduleChanges },
            actor, now, workflowInstanceId);
        _historyWriter.Record(
            ProcurementDocumentTypes.Contract, contract.Id, contract.ContractNumber, ProcurementDocumentHistoryActions.Update,
            contract.Status, contract.Status, $"Addendum {addendum.AddendumNumber} disetujui dan diterapkan.",
            new
            {
                AddendumId = addendum.Id,
                addendum.AddendumNumber,
                ChangedItemCount = changedItems,
                StageCount = proposal.Stages.Count,
                TermCount = proposal.Terms.Count,
                ScheduleChangeCount = scheduleChanges,
                OldEndDate = oldEndDate,
                NewEndDate = contract.EndDate,
                CommitmentReallocated = amountChanged
            },
            actor, now, workflowInstanceId);
        return null;
    }

    /// <summary>
    /// Syarat termin sesudah termin diganti (PBJ-DEC-135, sama dengan pemeriksaan <c>BE-PBJ-KP-008</c>): <c>BAST_COUNT</c> n terpenuhi
    /// bila BAST berlaku ≥ n; <c>DATE</c> terpenuhi bila tanggal rencana ≤ hari ini (WIB).
    /// </summary>
    private async Task RecalculateTermsAsync(Guid contractId, Guid actor, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var validBastCount = await _dbContext.PrcBasts.AsNoTracking()
            .Where(x => x.ContractId == contractId && !x.IsDelete
                        && x.Status == ProcurementStatuses.Inspection.Recorded
                        && x.Inspection!.Status == ProcurementStatuses.Inspection.Recorded
                        && !x.Inspection.IsDelete)
            .CountAsync(cancellationToken);
        var today = ProcurementContractStageTracker.Today();
        foreach (var term in _dbContext.PrcContractTerms.Local
                     .Where(x => x.ContractId == contractId && !x.IsDelete && x.Status != ProcurementStatuses.ContractTerm.NotApplicable))
        {
            var met = term.ConditionType == ProcurementStatuses.ContractTerm.ConditionBastCount
                ? term.ConditionBastCount.HasValue && validBastCount >= term.ConditionBastCount.Value
                : term.PlannedDate <= today;
            var target = met ? ProcurementStatuses.ContractTerm.ConditionMet : ProcurementStatuses.ContractTerm.Planned;
            if (term.Status == target) continue;
            term.Status = target;
            term.ConditionMetAt = met ? now : null;
            term.UpdateBy = actor;
            term.UpdateDateTime = now.UtcDateTime;
        }
    }

    // ------------------------------------------------------------------ usulan

    /// <summary>Kuantitas dan harga satuan usulan satu barang kontrak.</summary>
    private readonly record struct ProposedItem(decimal Quantity, decimal UnitPrice);

    private sealed record Header(bool ChangesValue, bool ChangesTime, bool ChangesScope, string Reason, DateOnly? NewEndDate);

    private sealed record ItemOverride(decimal? Quantity, decimal? UnitPrice);

    private sealed class Proposal
    {
        public bool ChangesValue { get; init; }
        public bool ChangesTime { get; init; }
        public bool ChangesScope { get; init; }
        public string Reason { get; init; } = string.Empty;
        public DateOnly? NewEndDate { get; init; }
        public Dictionary<Guid, ProposedItem> Items { get; init; } = new();
        public List<ProcurementContractService.DraftStage> Stages { get; init; } = new();
        public List<ProcurementContractService.DraftTerm> Terms { get; init; } = new();
        public decimal ProposedValue { get; init; }
    }

    /// <summary>Kontrak beserta barang, tahap, termin, dan penerimaan saat ini.</summary>
    private sealed class ContractSnapshot
    {
        public PrcContract Contract { get; init; } = null!;
        public List<PrcContractItem> Items { get; init; } = new();
        public Dictionary<Guid, string> ItemNames { get; init; } = new();
        public List<PrcContractStage> StageRows { get; init; } = new();
        public List<PrcContractStageItem> StageItemRows { get; init; } = new();
        public List<PrcContractTerm> TermRows { get; init; } = new();
        public bool IsGoods { get; init; }
        public ContractTrackingResult Tracking { get; init; } = new();
    }

    private async Task<ContractSnapshot> LoadContractAsync(Guid contractId, CancellationToken cancellationToken, bool tracked = false)
    {
        var contracts = tracked ? _dbContext.PrcContracts : _dbContext.PrcContracts.AsNoTracking();
        var items = tracked ? _dbContext.PrcContractItems : _dbContext.PrcContractItems.AsNoTracking();
        var stages = tracked ? _dbContext.PrcContractStages : _dbContext.PrcContractStages.AsNoTracking();
        var stageItems = tracked ? _dbContext.PrcContractStageItems : _dbContext.PrcContractStageItems.AsNoTracking();
        var terms = tracked ? _dbContext.PrcContractTerms : _dbContext.PrcContractTerms.AsNoTracking();

        var contract = await contracts.FirstOrDefaultAsync(x => x.Id == contractId && !x.IsDelete, cancellationToken)
                       ?? throw new KeyNotFoundException(ContractNotFoundMessage);
        var itemRows = await items.Where(x => x.ContractId == contractId && !x.IsDelete)
            .OrderBy(x => x.PackageItem!.LineNo).ToListAsync(cancellationToken);
        var itemIds = itemRows.Select(x => x.ItemId).Distinct().ToList();
        var itemNames = await _dbContext.MstProcurementItems.AsNoTracking()
            .Where(x => itemIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.ItemName, cancellationToken);
        var stageRows = await stages.Where(x => x.ContractId == contractId && !x.IsDelete).ToListAsync(cancellationToken);
        var stageIds = stageRows.Select(x => x.Id).ToList();
        var stageItemRows = await stageItems.Where(x => stageIds.Contains(x.StageId) && !x.IsDelete).ToListAsync(cancellationToken);
        var termRows = await terms.Where(x => x.ContractId == contractId && !x.IsDelete).ToListAsync(cancellationToken);

        return new ContractSnapshot
        {
            Contract = contract,
            Items = itemRows,
            ItemNames = itemRows.ToDictionary(x => x.Id, x => itemNames.TryGetValue(x.ItemId, out var name) ? name : string.Empty),
            StageRows = stageRows,
            StageItemRows = stageItemRows,
            TermRows = termRows,
            IsGoods = await _contractService.IsGoodsAsync(contract.ProcurementTypeCode, cancellationToken),
            Tracking = await _stageTracker.TrackAsync([contractId], cancellationToken)
        };
    }

    private static Header NormalizeHeader(bool changesValue, bool changesTime, bool changesScope, string? reason, DateOnly? newEndDate)
    {
        var cleanReason = reason?.Trim();
        if (string.IsNullOrEmpty(cleanReason))
            throw new ProcurementContractBadRequestException("Alasan addendum wajib diisi.");
        if (changesTime && !newEndDate.HasValue)
            throw new ProcurementContractBadRequestException("Tanggal akhir baru wajib diisi untuk addendum waktu.");
        if (!changesTime && newEndDate.HasValue)
            throw new ProcurementContractBadRequestException("Tanggal akhir baru hanya diisi bila addendum mengubah waktu.");
        return new Header(changesValue, changesTime, changesScope, cleanReason, changesTime ? newEndDate : null);
    }

    /// <summary>Isian barang: hanya barang kontrak ini (PBJ-DEC-133), tidak ganda, kuantitas ≥ 0, harga &gt; 0.</summary>
    private static Dictionary<Guid, ItemOverride> NormalizeItems(ContractSnapshot snapshot, IReadOnlyCollection<AddendumItemRequest>? items)
    {
        var result = new Dictionary<Guid, ItemOverride>();
        var known = snapshot.Items.Select(x => x.Id).ToHashSet();
        foreach (var item in items ?? Array.Empty<AddendumItemRequest>())
        {
            if (item == null || item.ContractItemId == Guid.Empty)
                throw new ProcurementContractBadRequestException("Barang addendum wajib dipilih.");
            if (!known.Contains(item.ContractItemId))
                throw new ProcurementContractBadRequestException(
                    "Addendum hanya dapat mengubah barang yang sudah ada di kontrak ini. Barang baru diadakan lewat PR baru.");
            if (result.ContainsKey(item.ContractItemId))
                throw new ProcurementContractBadRequestException(
                    $"Barang {snapshot.ItemNames.GetValueOrDefault(item.ContractItemId)} tercatat dua kali pada addendum.");
            if (item.NewQuantity is < 0m)
                throw new ProcurementContractBadRequestException(
                    $"Kuantitas baru {snapshot.ItemNames.GetValueOrDefault(item.ContractItemId)} tidak boleh negatif.");
            if (item.NewUnitPrice is <= 0m)
                throw new ProcurementContractBadRequestException(
                    $"Harga satuan baru {snapshot.ItemNames.GetValueOrDefault(item.ContractItemId)} harus lebih dari 0.");
            result[item.ContractItemId] = new ItemOverride(
                item.NewQuantity.HasValue ? Math.Round(item.NewQuantity.Value, 3, MidpointRounding.AwayFromZero) : null,
                item.NewUnitPrice.HasValue ? Math.Round(item.NewUnitPrice.Value, 2, MidpointRounding.AwayFromZero) : null);
        }

        return result;
    }

    /// <summary>Harga satuan, termin, dan nilai tahap adalah nilai uang: tanpa <c>ReadPrice</c> tidak boleh diisi (403, PBJ-DEC-131).</summary>
    private static void EnsurePriceInputAllowed(
        bool canViewPrice, IReadOnlyCollection<AddendumItemRequest>? items, IReadOnlyCollection<ContractStageRequest>? stages, bool writesTerms)
    {
        if (canViewPrice) return;
        if (writesTerms
            || (items?.Any(x => x?.NewUnitPrice != null) ?? false)
            || (stages?.Any(x => x?.StageValue != null) ?? false))
            throw new ProcurementContractForbiddenException(PriceForbiddenMessage);
    }

    private static Proposal BuildProposal(
        ContractSnapshot snapshot,
        Header header,
        IReadOnlyDictionary<Guid, ProposedItem> baseItems,
        IReadOnlyDictionary<Guid, ItemOverride> overrides,
        List<ProcurementContractService.DraftStage> stages,
        List<ProcurementContractService.DraftTerm> terms)
    {
        var items = new Dictionary<Guid, ProposedItem>();
        foreach (var item in snapshot.Items)
        {
            var current = baseItems.TryGetValue(item.Id, out var stored) ? stored : new ProposedItem(item.CurrentQuantity, item.UnitPrice);
            if (overrides.TryGetValue(item.Id, out var change))
                current = new ProposedItem(change.Quantity ?? current.Quantity, change.UnitPrice ?? current.UnitPrice);
            items[item.Id] = current;
        }

        return new Proposal
        {
            ChangesValue = header.ChangesValue,
            ChangesTime = header.ChangesTime,
            ChangesScope = header.ChangesScope,
            Reason = header.Reason,
            NewEndDate = header.NewEndDate,
            Items = items,
            Stages = stages,
            Terms = terms,
            ProposedValue = snapshot.Items.Sum(x => AmountOf(x, items[x.Id]))
        };
    }

    /// <summary>Usulan tersimpan; barang kontrak yang belum punya baris addendum memakai nilai kontrak sekarang.</summary>
    private static Proposal ReadProposal(PrcContractAddendum addendum, IEnumerable<PrcContractAddendumItem> itemRows, ContractSnapshot snapshot)
    {
        var stored = itemRows.ToDictionary(x => x.ContractItemId, x => new ProposedItem(x.NewQuantity, x.NewUnitPrice));
        var stages = ProcurementContractService.NormalizeStages(
            JsonSerializer.Deserialize<List<ContractStageRequest>>(addendum.ProposedStagesJson, JsonOptions) ?? new());
        var terms = ProcurementContractService.NormalizeTerms(
            JsonSerializer.Deserialize<List<ContractTermRequest>>(addendum.ProposedTermsJson, JsonOptions) ?? new());
        return BuildProposal(
            snapshot,
            new Header(addendum.ChangesValue, addendum.ChangesTime, addendum.ChangesScope, addendum.Reason, addendum.NewEndDate),
            stored, new Dictionary<Guid, ItemOverride>(), stages, terms);
    }

    private static void WriteProposal(PrcContractAddendum addendum, Proposal proposal)
    {
        addendum.ChangesValue = proposal.ChangesValue;
        addendum.ChangesTime = proposal.ChangesTime;
        addendum.ChangesScope = proposal.ChangesScope;
        addendum.Reason = proposal.Reason;
        addendum.NewEndDate = proposal.NewEndDate;
        addendum.ProposedValue = proposal.ProposedValue;
        addendum.ProposedStagesJson = JsonSerializer.Serialize(proposal.Stages.Select(x => new ContractStageRequest
        {
            StageNo = x.StageNo,
            PromisedDate = x.PromisedDate,
            Description = x.Description,
            StageValue = x.StageValue,
            Items = x.Items.Select(i => new ContractStageItemRequest { PackageItemId = i.PackageItemId, Quantity = i.Quantity }).ToList()
        }).ToList(), JsonOptions);
        addendum.ProposedTermsJson = JsonSerializer.Serialize(proposal.Terms.Select(x => new ContractTermRequest
        {
            TermNo = x.TermNo,
            PlannedDate = x.PlannedDate,
            Amount = x.Amount,
            ConditionType = x.ConditionType,
            ConditionBastCount = x.ConditionBastCount
        }).ToList(), JsonOptions);
    }

    /// <summary>Baris barang addendum disamakan dengan usulan: satu baris per barang kontrak, diubah di tempat.</summary>
    private void SyncItemRows(
        Guid addendumId, List<PrcContractAddendumItem> itemRows, ContractSnapshot snapshot, Proposal proposal, Guid actorUserId, DateTimeOffset now)
    {
        foreach (var item in snapshot.Items)
        {
            var proposed = proposal.Items[item.Id];
            var row = itemRows.FirstOrDefault(x => x.ContractItemId == item.Id);
            if (row == null)
            {
                _dbContext.PrcContractAddendumItems.Add(new PrcContractAddendumItem
                {
                    AddendumId = addendumId,
                    ContractItemId = item.Id,
                    NewQuantity = proposed.Quantity,
                    NewUnitPrice = proposed.UnitPrice,
                    CreateBy = actorUserId,
                    CreateDateTime = now.UtcDateTime
                });
                continue;
            }

            if (row.NewQuantity == proposed.Quantity && row.NewUnitPrice == proposed.UnitPrice) continue;
            row.NewQuantity = proposed.Quantity;
            row.NewUnitPrice = proposed.UnitPrice;
            row.UpdateBy = actorUserId;
            row.UpdateDateTime = now.UtcDateTime;
        }
    }

    /// <summary>
    /// Aturan usulan. Urutan: jenis perubahan (<c>169</c>) → kuantitas ≥ ber-BAST (<c>170</c>) → tahap ada (<c>165</c>) → tanggal,
    /// jadwal, termin (<see cref="ProcurementContractService.ValidateDraft"/>: <c>164</c>, <c>165</c>, <c>166</c>) → tahap jasa yang
    /// sudah ber-BAST tidak dihapus (<c>165</c>) → bila <paramref name="requireChange"/>, isi tidak sama dengan kontrak (<c>169</c>).
    /// Contoh <c>AT-KP-33</c>: 10 kursi roda sudah diterima, kuantitas baru 8 → "Kursi Roda: sudah diterima 10; kuantitas baru tidak
    /// boleh lebih kecil.".
    /// </summary>
    private static void ValidateProposal(ContractSnapshot snapshot, Proposal proposal, bool canViewPrice, bool requireChange)
    {
        if (!proposal.ChangesValue && !proposal.ChangesTime && !proposal.ChangesScope)
            throw new ProcurementContractValidationException("PBJ-VAL-169", NoChangeMessage);

        foreach (var item in snapshot.Items)
        {
            var accepted = snapshot.Tracking.AcceptedByContractItem.GetValueOrDefault(item.Id);
            if (proposal.Items[item.Id].Quantity < accepted)
                throw new ProcurementContractValidationException("PBJ-VAL-170",
                    $"{snapshot.ItemNames.GetValueOrDefault(item.Id)}: sudah diterima {ProcurementContractService.FormatQuantity(accepted)}; kuantitas baru tidak boleh lebih kecil.");
        }

        if (proposal.Stages.Count == 0)
            throw ProcurementContractService.ScheduleMismatch(snapshot.IsGoods ? "belum ada tahap pengiriman" : "belum ada tahap pekerjaan");
        var endDate = proposal.NewEndDate ?? snapshot.Contract.EndDate;
        ProcurementContractService.ValidateDraft(
            snapshot.IsGoods, proposal.ProposedValue, snapshot.Contract.StartDate, endDate, Lines(snapshot, proposal),
            proposal.Stages, proposal.Terms, canViewPrice, requireTerms: true);

        if (!snapshot.IsGoods)
        {
            // BAST jasa menunjuk tahapnya; tahap yang sudah diserahterimakan tidak boleh hilang dari jadwal usulan.
            foreach (var stage in snapshot.StageRows)
            {
                var delivered = snapshot.Tracking.Stages.TryGetValue(stage.Id, out var tracking)
                                && tracking.DeliveryStatus == ProcurementContractStageTracker.Delivered;
                if (delivered && proposal.Stages.All(x => x.StageNo != stage.StageNo))
                    throw ProcurementContractService.ScheduleMismatch($"tahap {stage.StageNo} sudah ber-BAST sehingga tidak dapat dihapus");
            }
        }

        if (requireChange && IsSameAsContract(snapshot, proposal))
            throw new ProcurementContractValidationException("PBJ-VAL-169", NoChangeMessage);
    }

    private static bool IsSameAsContract(ContractSnapshot snapshot, Proposal proposal)
    {
        if (snapshot.Items.Any(x => proposal.Items[x.Id].Quantity != x.CurrentQuantity || proposal.Items[x.Id].UnitPrice != x.UnitPrice))
            return false;
        if (proposal.NewEndDate.HasValue && proposal.NewEndDate.Value != snapshot.Contract.EndDate)
            return false;
        var currentStages = ProcurementContractService.FromEntities(snapshot.StageRows, snapshot.StageItemRows, snapshot.Items);
        var currentTerms = ProcurementContractService.FromEntities(snapshot.TermRows);
        return Canonical(currentStages) == Canonical(proposal.Stages) && Canonical(currentTerms) == Canonical(proposal.Terms);
    }

    private static string Canonical(IEnumerable<ProcurementContractService.DraftStage> stages) =>
        string.Join("|", stages.OrderBy(x => x.StageNo).Select(x =>
            $"{x.StageNo};{x.PromisedDate:yyyy-MM-dd};{x.Description};{x.StageValue};" +
            string.Join(",", x.Items.OrderBy(i => i.PackageItemId).Select(i => $"{i.PackageItemId}:{i.Quantity}"))));

    private static string Canonical(IEnumerable<ProcurementContractService.DraftTerm> terms) =>
        string.Join("|", terms.OrderBy(x => x.TermNo).Select(x =>
            $"{x.TermNo};{x.PlannedDate:yyyy-MM-dd};{x.Amount};{x.ConditionType};{x.ConditionBastCount}"));

    /// <summary>Baris jadwal menurut barang paket dengan kuantitas usulan (bentuk yang dipakai validasi dan penerapan tahap).</summary>
    private static Dictionary<Guid, ProcurementContractService.ContractLine> Lines(ContractSnapshot snapshot, Proposal proposal) =>
        snapshot.Items.ToDictionary(
            x => x.PackageItemId,
            x => new ProcurementContractService.ContractLine(x.Id, snapshot.ItemNames.GetValueOrDefault(x.Id) ?? string.Empty,
                proposal.Items[x.Id].Quantity));

    /// <summary>Nilai barang usulan: tetap nilai tersimpan bila kuantitas dan harga tidak berubah, selain itu round(kuantitas × harga, 2).</summary>
    private static decimal AmountOf(PrcContractItem item, ProposedItem proposed) =>
        proposed.Quantity == item.CurrentQuantity && proposed.UnitPrice == item.UnitPrice
            ? item.CurrentAmount
            : Math.Round(proposed.Quantity * proposed.UnitPrice, 2, MidpointRounding.AwayFromZero);

    private static bool HasAmountChange(ContractSnapshot snapshot, Proposal proposal) =>
        snapshot.Items.Any(x => AmountOf(x, proposal.Items[x.Id]) != x.CurrentAmount);

    /// <summary>Nilai baru per barang paket untuk pratinjau/realokasi komitmen penetapan (PBJ-KP-INT 1.0 bagian 2).</summary>
    private static Dictionary<Guid, decimal> AmountsByPackageItem(ContractSnapshot snapshot, Proposal proposal) =>
        snapshot.Items.ToDictionary(x => x.PackageItemId, x => AmountOf(x, proposal.Items[x.Id]));

    /// <summary>Cuplikan riwayat tanpa nilai uang (PBJ-KP-PERM bagian 6).</summary>
    private static object ProposalSnapshot(ContractSnapshot snapshot, Proposal proposal, Guid contractId) => new
    {
        ContractId = contractId,
        proposal.ChangesValue,
        proposal.ChangesTime,
        proposal.ChangesScope,
        proposal.NewEndDate,
        ChangedItemCount = snapshot.Items.Count(x =>
            proposal.Items[x.Id].Quantity != x.CurrentQuantity || proposal.Items[x.Id].UnitPrice != x.UnitPrice),
        StageCount = proposal.Stages.Count,
        TermCount = proposal.Terms.Count
    };

    // ------------------------------------------------------------------ detail

    private async Task<AddendumResponse> BuildResponseAsync(Guid id, bool canViewPrice, CancellationToken cancellationToken)
    {
        var addendum = await _dbContext.PrcContractAddenda.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                       ?? throw new KeyNotFoundException(NotFoundMessage);
        var header = await _dbContext.PrcContracts.AsNoTracking()
            .Where(x => x.Id == addendum.ContractId)
            .Select(x => new
            {
                x.PackageId,
                PackageNumber = x.Package!.PackageNumber,
                PackageTitle = x.Package.Title,
                SupplierName = x.Supplier!.SupplierName
            })
            .FirstAsync(cancellationToken);
        var snapshot = await LoadContractAsync(addendum.ContractId, cancellationToken);
        var itemRows = await _dbContext.PrcContractAddendumItems.AsNoTracking()
            .Where(x => x.AddendumId == id && !x.IsDelete).ToListAsync(cancellationToken);
        var proposal = ReadProposal(addendum, itemRows, snapshot);
        var contract = snapshot.Contract;
        var measurementByItem = await _dbContext.PrcContractItems.AsNoTracking()
            .Where(x => x.ContractId == contract.Id && !x.IsDelete)
            .Select(x => new { x.Id, MeasurementName = x.Item!.Measurement != null ? x.Item.Measurement.MeasurementName : null })
            .ToDictionaryAsync(x => x.Id, x => x.MeasurementName, cancellationToken);

        var response = new AddendumResponse
        {
            Id = addendum.Id,
            AddendumNumber = addendum.AddendumNumber,
            ContractId = contract.Id,
            ContractNumber = contract.ContractNumber,
            ContractType = contract.ContractType,
            ContractTypeLabel = ProcurementContractService.ContractTypeLabelOf(contract.ContractType),
            ContractStatus = contract.Status,
            ContractStatusLabel = ProcurementContractService.LabelOf(contract.Status),
            PackageId = header.PackageId,
            PackageNumber = header.PackageNumber,
            PackageTitle = header.PackageTitle,
            SupplierName = header.SupplierName,
            PurchaseOrderNumber = contract.PurchaseOrderNumber,
            IsGoods = snapshot.IsGoods,
            ChangesValue = addendum.ChangesValue,
            ChangesTime = addendum.ChangesTime,
            ChangesScope = addendum.ChangesScope,
            ChangeTypeLabel = ProcurementAddendumReadModel.ChangeTypeLabelOf(addendum.ChangesValue, addendum.ChangesTime, addendum.ChangesScope),
            Reason = addendum.Reason,
            ContractStartDate = contract.StartDate,
            CurrentEndDate = contract.EndDate,
            NewEndDate = addendum.NewEndDate,
            CurrentValue = contract.CurrentValue,
            // Nilai tersimpan: sama dengan hitungan usulan selama addendum terbuka (barang kontrak hanya berubah lewat addendum yang
            // disetujui), dan tetap nilai saat diputus untuk addendum final.
            ProposedValue = addendum.ProposedValue,
            ValueDifference = addendum.ProposedValue - contract.CurrentValue,
            CurrentTermTotal = snapshot.TermRows.Sum(x => x.Amount),
            ProposedTermTotal = proposal.Terms.Sum(x => x.Amount),
            IsOverBudget = addendum.IsOverBudget,
            Status = addendum.Status,
            StatusLabel = ProcurementAddendumReadModel.StatusLabelOf(addendum.Status),
            WorkflowInstanceId = addendum.WorkflowInstanceId,
            SubmissionCount = addendum.SubmissionCount,
            SubmittedAt = addendum.SubmittedAt,
            ApprovedAt = addendum.ApprovedAt,
            CanViewPrice = canViewPrice,
            CreatedByUserId = addendum.CreateBy,
            CreatedByName = await _dbContext.Users.AsNoTracking()
                .Where(u => u.Id == addendum.CreateBy).Select(u => u.DisplayName).FirstOrDefaultAsync(cancellationToken),
            RowVersion = addendum.RowVersion,
            CreateDateTime = addendum.CreateDateTime,
            UpdateDateTime = addendum.UpdateDateTime
        };

        foreach (var item in snapshot.Items)
        {
            var proposed = proposal.Items[item.Id];
            response.Items.Add(new AddendumItemResponse
            {
                ContractItemId = item.Id,
                PackageItemId = item.PackageItemId,
                ItemName = snapshot.ItemNames.GetValueOrDefault(item.Id) ?? string.Empty,
                MeasurementName = measurementByItem.GetValueOrDefault(item.Id),
                CurrentQuantity = item.CurrentQuantity,
                AcceptedQuantity = snapshot.Tracking.AcceptedByContractItem.GetValueOrDefault(item.Id),
                NewQuantity = proposed.Quantity,
                CurrentUnitPrice = item.UnitPrice,
                NewUnitPrice = proposed.UnitPrice,
                CurrentAmount = item.CurrentAmount,
                NewAmount = AmountOf(item, proposed),
                IsChanged = proposed.Quantity != item.CurrentQuantity || proposed.UnitPrice != item.UnitPrice
            });
        }

        var itemByPackageItem = snapshot.Items.ToDictionary(x => x.PackageItemId);
        response.CurrentStages = ToStageResponses(
            ProcurementContractService.FromEntities(snapshot.StageRows, snapshot.StageItemRows, snapshot.Items), itemByPackageItem, snapshot);
        response.ProposedStages = ToStageResponses(proposal.Stages, itemByPackageItem, snapshot);
        response.CurrentTerms = ToTermResponses(ProcurementContractService.FromEntities(snapshot.TermRows));
        response.ProposedTerms = ToTermResponses(proposal.Terms);

        if (addendum.Status == ProcurementStatuses.ContractAddendum.PendingApproval && addendum.SubmittedAt.HasValue)
        {
            var submittedAt = addendum.SubmittedAt.Value;
            response.ApplyError = await _dbContext.PrcDocumentHistories.AsNoTracking()
                .Where(h => h.DocumentType == ProcurementDocumentTypes.ContractAddendum && h.DocumentId == id && !h.IsDelete
                            && h.ActionCode == ProcurementDocumentHistoryActions.ApplyFailed && h.OccurredAt >= submittedAt)
                .OrderByDescending(h => h.OccurredAt)
                .Select(h => h.Reason)
                .FirstOrDefaultAsync(cancellationToken);
        }

        // Pratinjau hanya selama addendum belum final dan kontrak berjalan; nilai uang → hanya pemegang ReadPrice.
        var isOpen = EditableStatuses.Contains(addendum.Status) || addendum.Status == ProcurementStatuses.ContractAddendum.PendingApproval;
        if (canViewPrice && isOpen && contract.Status == ProcurementStatuses.Contract.Active)
        {
            try
            {
                var preview = await _awardService.PreviewCommitmentReallocationAsync(
                    contract.AwardId, AmountsByPackageItem(snapshot, proposal), cancellationToken);
                response.CommitmentPreview = new AddendumCommitmentPreviewResponse
                {
                    CurrentTotal = preview.CurrentTotal,
                    NewTotal = preview.NewTotal,
                    ExceedsAny = preview.ExceedsAny,
                    Lines = preview.Lines.Select(x => new AddendumCommitmentLineResponse
                    {
                        FiscalYear = x.FiscalYear,
                        DepartmentId = x.DepartmentId,
                        DepartmentName = x.DepartmentName,
                        ItemCategoryId = x.ItemCategoryId,
                        ItemCategoryName = x.ItemCategoryName,
                        FundSourceId = x.FundSourceId,
                        FundSourceName = x.FundSourceName,
                        HasBudgetLine = x.HasBudgetLine,
                        CurrentAmount = x.CurrentAmount,
                        NewAmount = x.NewAmount,
                        RemainingBudget = x.RemainingBudget,
                        Exceeds = x.Exceeds
                    }).ToList()
                };
            }
            catch (Exception exception) when (exception is InvalidOperationException or ArgumentException)
            {
                // Penetapan/paket tidak lagi dapat dihitung ulang; pratinjau tidak ditampilkan, pengajuan akan menjawab 409.
                response.CommitmentPreview = null;
            }
        }

        if (!canViewPrice)
        {
            response.CurrentValue = null;
            response.ProposedValue = null;
            response.ValueDifference = null;
            response.CurrentTermTotal = null;
            response.ProposedTermTotal = null;
            foreach (var item in response.Items)
            {
                item.CurrentUnitPrice = null;
                item.NewUnitPrice = null;
                item.CurrentAmount = null;
                item.NewAmount = null;
            }
            foreach (var stage in response.CurrentStages.Concat(response.ProposedStages)) stage.StageValue = null;
            foreach (var term in response.CurrentTerms.Concat(response.ProposedTerms)) term.Amount = null;
        }

        return response;
    }

    private static List<AddendumStageResponse> ToStageResponses(
        IEnumerable<ProcurementContractService.DraftStage> stages, IReadOnlyDictionary<Guid, PrcContractItem> itemByPackageItem,
        ContractSnapshot snapshot) =>
        stages.OrderBy(x => x.StageNo).Select(x => new AddendumStageResponse
        {
            StageNo = x.StageNo,
            PromisedDate = x.PromisedDate,
            Description = x.Description,
            StageValue = x.StageValue,
            Items = x.Items.Select(i =>
            {
                var contractItem = itemByPackageItem.GetValueOrDefault(i.PackageItemId);
                return new AddendumStageItemResponse
                {
                    PackageItemId = i.PackageItemId,
                    ContractItemId = contractItem?.Id,
                    ItemName = contractItem == null ? string.Empty : snapshot.ItemNames.GetValueOrDefault(contractItem.Id) ?? string.Empty,
                    Quantity = i.Quantity
                };
            }).OrderBy(i => i.ItemName, StringComparer.CurrentCulture).ToList()
        }).ToList();

    private static List<AddendumTermResponse> ToTermResponses(IEnumerable<ProcurementContractService.DraftTerm> terms) =>
        terms.OrderBy(x => x.TermNo).Select(x => new AddendumTermResponse
        {
            TermNo = x.TermNo,
            PlannedDate = x.PlannedDate,
            Amount = x.Amount,
            ConditionType = x.ConditionType,
            ConditionBastCount = x.ConditionBastCount,
            ConditionLabel = ContractMonitoringLabels.ConditionLabelOf(x.ConditionType, x.ConditionBastCount, x.PlannedDate)
        }).ToList();

    // ------------------------------------------------------------------ bantuan

    /// <summary>Addendum yang tidak dihapus dengan kontrak dalam cakupan unit pengguna.</summary>
    private async Task<IQueryable<PrcContractAddendum>> ScopedAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var contractIds = (await _contractService.ScopedAsync(user, cancellationToken)).Select(x => x.Id);
        return _dbContext.PrcContractAddenda.AsNoTracking().Where(x => !x.IsDelete && contractIds.Contains(x.ContractId));
    }

    private async Task EnsureInScopeAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        if (!await (await ScopedAsync(user, cancellationToken)).AnyAsync(x => x.Id == id, cancellationToken))
            throw new KeyNotFoundException(NotFoundMessage);
    }

    /// <summary>Addendum hanya untuk kontrak berjalan (PBJ-DEC-137).</summary>
    private static void EnsureContractActive(PrcContract contract)
    {
        if (contract.Status != ProcurementStatuses.Contract.Active)
            throw new ProcurementContractConflictException("PBJ-VAL-160",
                $"Addendum hanya dapat dibuat untuk kontrak berjalan; kontrak ini berstatus {ProcurementContractService.LabelOf(contract.Status)}.");
    }

    /// <summary>Satu addendum berjalan per kontrak (PBJ-DEC-137): <c>DRAFT</c>/<c>PENDING_APPROVAL</c>/<c>RETURNED</c>.</summary>
    private async Task EnsureNoRunningAddendumAsync(Guid contractId, Guid? exceptId, CancellationToken cancellationToken)
    {
        var running = await RunningAddendumAsync(contractId, cancellationToken);
        if (running != null && running.Id != exceptId) throw RunningConflict(running.AddendumNumber);
    }

    private async Task<PrcContractAddendum?> RunningAddendumAsync(Guid contractId, CancellationToken cancellationToken) =>
        await _dbContext.PrcContractAddenda.AsNoTracking()
            .Where(x => x.ContractId == contractId && !x.IsDelete && ProcurementAddendumReadModel.RunningStatuses.Contains(x.Status))
            .OrderBy(x => x.CreateDateTime)
            .FirstOrDefaultAsync(cancellationToken);

    /// <summary>409 <c>PBJ-VAL-168</c>; dipakai juga penyelesaian dan pemutusan kontrak (<c>BE-PBJ-KP-011</c>).</summary>
    internal static ProcurementContractConflictException RunningConflict(string? addendumNumber) =>
        new("PBJ-VAL-168", $"Masih ada addendum {addendumNumber ?? "draf (belum bernomor)"} yang berjalan.");

    private static ProcurementContractConflictException StatusConflict(string status) =>
        new("PBJ-VAL-160", $"Tindakan ini tidak dapat dilakukan pada addendum berstatus {ProcurementAddendumReadModel.StatusLabelOf(status)}.");

    /// <summary>Deret <c>PBJ_CONTRACT_ADDENDUM</c>/<c>ADD</c> (arsitektur bagian 9).</summary>
    private async Task<string> AllocateNumberAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        try
        {
            return await _numberAllocator.AllocateAsync(
                new NumberAllocationRequest(
                    SequenceKey: ProcurementNumberSeries.ContractAddendumSequenceKey,
                    Prefix: ProcurementNumberSeries.ContractAddendumPrefix,
                    ResetPolicy: ProcurementNumberSeries.ResetPolicy,
                    SequenceDigits: ProcurementNumberSeries.SequenceDigits,
                    ActorUserId: actorUserId,
                    Instant: DateTimeOffset.UtcNow),
                cancellationToken);
        }
        catch (NumberSeriesAllocationException)
        {
            throw new ProcurementContractConflictException("PBJ-VAL-160", "Nomor addendum gagal dibuat. Silakan coba lagi.");
        }
    }

    private static void Touch(PrcContractAddendum addendum, Guid actorUserId, DateTimeOffset now)
    {
        addendum.RowVersion = Guid.NewGuid();
        addendum.UpdateBy = actorUserId;
        addendum.UpdateDateTime = now.UtcDateTime;
    }

    private async Task SaveAsync(Guid? createdForContractId, CancellationToken cancellationToken)
    {
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
                                                   {
                                                       SqlState: PostgresErrorCodes.UniqueViolation
                                                   } postgres)
        {
            // Dua orang membuat addendum untuk kontrak yang sama bersamaan; index unik parsial menahan yang kedua.
            if (createdForContractId.HasValue && postgres.ConstraintName == OpenPerContractIndex)
            {
                var running = await RunningAddendumAsync(createdForContractId.Value, cancellationToken);
                throw RunningConflict(running?.AddendumNumber);
            }

            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        }
    }

    private static string? Upper(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();

    private static string Truncate(string value, int maxLength) => value.Length <= maxLength ? value : value[..maxLength];

    private static bool Eq(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    /// <summary>Jejak audit tanpa nilai uang (PBJ-KP-PERM bagian 6).</summary>
    private Task AuditAsync(string action, PrcContractAddendum addendum, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, "Addendum kontrak pengadaan.", new
        {
            EntityId = addendum.Id,
            addendum.ContractId,
            addendum.AddendumNumber,
            addendum.Status,
            addendum.IsOverBudget,
            ActorUserId = actorUserId
        });
}

/// <summary>
/// Label, opsi, dan proyeksi baca addendum yang dipakai bersama daftar addendum dan detail kontrak (BE-PBJ-KP-010).
/// </summary>
public static class ProcurementAddendumReadModel
{
    public const string ChangeValue = "VALUE";
    public const string ChangeTime = "TIME";
    public const string ChangeScope = "SCOPE";

    /// <summary>Addendum berjalan: menahan kontraknya dari addendum kedua, penyelesaian, dan pemutusan (PBJ-VAL-168).</summary>
    public static readonly IReadOnlyList<string> RunningStatuses = new[]
    {
        ProcurementStatuses.ContractAddendum.Draft,
        ProcurementStatuses.ContractAddendum.PendingApproval,
        ProcurementStatuses.ContractAddendum.Returned
    };

    private static readonly IReadOnlyDictionary<string, string> StatusLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.ContractAddendum.Draft] = "Draf",
        [ProcurementStatuses.ContractAddendum.PendingApproval] = "Menunggu Persetujuan",
        [ProcurementStatuses.ContractAddendum.Returned] = "Dikembalikan",
        [ProcurementStatuses.ContractAddendum.Approved] = "Disetujui",
        [ProcurementStatuses.ContractAddendum.Rejected] = "Ditolak"
    };

    private static readonly IReadOnlyDictionary<string, string> ChangeTypeLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ChangeValue] = "Nilai",
        [ChangeTime] = "Waktu",
        [ChangeScope] = "Lingkup"
    };

    public static string StatusLabelOf(string? status) =>
        status != null && StatusLabels.TryGetValue(status, out var label) ? label : status ?? string.Empty;

    /// <summary>Contoh: nilai + waktu → "Nilai, Waktu".</summary>
    public static string ChangeTypeLabelOf(bool changesValue, bool changesTime, bool changesScope)
    {
        var labels = new List<string>();
        if (changesValue) labels.Add(ChangeTypeLabels[ChangeValue]);
        if (changesTime) labels.Add(ChangeTypeLabels[ChangeTime]);
        if (changesScope) labels.Add(ChangeTypeLabels[ChangeScope]);
        return string.Join(", ", labels);
    }

    public static List<ContractOptionValue> StatusOptions() =>
        StatusLabels.Select(x => new ContractOptionValue { Value = x.Key, Label = x.Value }).ToList();

    public static List<ContractOptionValue> ChangeTypeOptions() =>
        ChangeTypeLabels.Select(x => new ContractOptionValue { Value = x.Key, Label = x.Value }).ToList();

    public static Expression<Func<PrcContractAddendum, AddendumListItem>> ListProjection(ApplicationDbContext dbContext) =>
        x => new AddendumListItem
        {
            Id = x.Id,
            AddendumNumber = x.AddendumNumber,
            ContractId = x.ContractId,
            ContractNumber = x.Contract!.ContractNumber,
            ContractType = x.Contract.ContractType,
            PackageNumber = x.Contract.Package!.PackageNumber,
            PackageTitle = x.Contract.Package.Title,
            SupplierName = x.Contract.Supplier!.SupplierName,
            ChangesValue = x.ChangesValue,
            ChangesTime = x.ChangesTime,
            ChangesScope = x.ChangesScope,
            Reason = x.Reason,
            CurrentValue = x.Contract.CurrentValue,
            ProposedValue = x.ProposedValue,
            CurrentEndDate = x.Contract.EndDate,
            NewEndDate = x.NewEndDate,
            IsOverBudget = x.IsOverBudget,
            Status = x.Status,
            SubmittedAt = x.SubmittedAt,
            ApprovedAt = x.ApprovedAt,
            CreatedByUserId = x.CreateBy,
            CreatedByName = dbContext.Users.Where(u => u.Id == x.CreateBy).Select(u => u.DisplayName).FirstOrDefault(),
            CreateDateTime = x.CreateDateTime
        };

    /// <summary>Label dan penutupan nilai uang tanpa <c>ProcurementContract : ReadPrice</c> (PBJ-DEC-131).</summary>
    public static void Finish(AddendumListItem item, bool canViewPrice)
    {
        item.StatusLabel = StatusLabelOf(item.Status);
        item.ContractTypeLabel = ProcurementContractService.ContractTypeLabelOf(item.ContractType);
        item.ChangeTypeLabel = ChangeTypeLabelOf(item.ChangesValue, item.ChangesTime, item.ChangesScope);
        if (canViewPrice) return;
        item.CurrentValue = null;
        item.ProposedValue = null;
    }

    /// <summary>Addendum satu kontrak, terbaru dahulu (tab Addendum detail kontrak).</summary>
    public static async Task<List<AddendumListItem>> ListForContractAsync(
        ApplicationDbContext dbContext, Guid contractId, bool canViewPrice, CancellationToken cancellationToken)
    {
        var items = await dbContext.PrcContractAddenda.AsNoTracking()
            .Where(x => x.ContractId == contractId && !x.IsDelete)
            .OrderByDescending(x => x.CreateDateTime)
            .Select(ListProjection(dbContext))
            .ToListAsync(cancellationToken);
        foreach (var item in items) Finish(item, canViewPrice);
        return items;
    }
}

/// <summary>
/// Penerap status <c>Wfl</c> untuk addendum <c>PBJ_CONTRACT_ADDENDUM</c> (BE-PBJ-KP-010). Service diambil saat dipanggil agar tidak
/// membentuk lingkaran dependensi dengan <c>WorkflowService</c>.
/// </summary>
public sealed class ContractAddendumWorkflowStatusApplier : IProcurementWorkflowStatusApplier
{
    private readonly IServiceProvider _serviceProvider;

    public ContractAddendumWorkflowStatusApplier(IServiceProvider serviceProvider) => _serviceProvider = serviceProvider;

    public string DocumentType => ProcurementDocumentTypes.ContractAddendum;

    public Task<WorkflowReferenceLifecycleSynchronizationResult> ApplyAsync(
        TrxWorkflowInstance workflow, Guid actorUserId, CancellationToken cancellationToken) =>
        _serviceProvider.GetRequiredService<ProcurementContractAddendumService>()
            .ApplyWorkflowStatusAsync(workflow, actorUserId, cancellationToken);
}

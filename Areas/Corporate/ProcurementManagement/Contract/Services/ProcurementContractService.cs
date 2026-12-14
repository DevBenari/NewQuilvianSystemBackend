using System.Globalization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;

/// <summary>
/// SPK/Kontrak bagian baca dan draf (BE-PBJ-KP-004; PBJ-KP-API 1.0 §Procurement Contract, PBJ-KP-STATE 1.0 bagian 1,
/// PBJ-KP-VAL 1.0 <c>PBJ-VAL-160</c>..<c>166</c>, <c>090</c>).
/// </summary>
/// <remarks>
/// <para><b>Sumber data</b> (PBJ-DEC-111, 115; PBJ-KP-INT 1.0 bagian 2): kontrak dibuat dari salinan paket <c>ORDERED</c>
/// <see cref="ProcurementPackageService.GetOrderedAsync"/>. Barang, harga akhir, vendor, nomor PO, dan unit sumber disalin; nilai
/// awal = nilai penetapan. Service ini tidak menulis tabel <c>PrcPackage*</c>. Contoh: PKT-000014, penetapan Rp 41.250.000
/// (15 kursi roda, IGD + Rawat Inap) → SPK draf Rp 41.250.000 dengan dua unit kontrak.</para>
/// <para><b>Jenis dokumen</b> (PBJ-DEC-112): dari <see cref="ProcurementContractTypeRuleService.ResolveAsync"/> memakai metode dan
/// nilai penetapan; tanpa aturan yang cocok → 422 <c>PBJ-VAL-163</c>.</para>
/// <para><b>Satu kontrak hidup per paket</b> (PBJ-DEC-122, 130): kontrak yang tidak <c>REJECTED</c> menahan paketnya (409
/// <c>PBJ-VAL-162</c>); index unik parsial <c>IX_PrcContract_LivePerPackage</c> menahan dua pembuatan bersamaan.</para>
/// <para><b>Jadwal dan termin</b> (PBJ-DEC-129, 012, 135): barang — Σ kuantitas tahap per barang = kuantitas barang; jasa — setiap
/// tahap punya uraian dan nilai, Σ nilai tahap = nilai kontrak (<c>165</c>); Σ termin = nilai kontrak dan syarat "BAST ke-n" ≤
/// jumlah tahap (<c>166</c>); tanggal janji di dalam masa kontrak (<c>164</c>). Selama draf, tahap dan termin boleh belum diisi;
/// kelengkapannya diperiksa saat diajukan (<c>BE-PBJ-KP-006</c>).</para>
/// <para><b>Cakupan unit</b>: kontrak terlihat bila salah satu <see cref="PrcContractUnit"/> ada di unit penempatan pengguna, atau
/// pengguna memegang <c>ProcurementContract : ReadAllUnits</c>; di luar cakupan → 404.</para>
/// <para><b>Harga tertutup</b> (PBJ-DEC-131): tanpa <c>ProcurementContract : ReadPrice</c> nilai kontrak, harga satuan, nilai
/// barang, nilai tahap, dan nilai termin bernilai <c>null</c>; mengisi termin atau nilai tahap → 403. Nilai uang tidak masuk
/// payload logger maupun cuplikan riwayat.</para>
/// </remarks>
public sealed class ProcurementContractService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Contract";
    private const string Resource = ProcurementPermissions.ContractResource;
    private const string NotFoundMessage = "Kontrak tidak ditemukan atau di luar cakupan Anda.";
    private const string PackageNotFoundMessage = "Paket tidak ditemukan atau di luar cakupan Anda.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";
    private const string NotOrderedMessage = "Kontrak hanya dapat dibuat untuk paket yang sudah dipesan (nomor PO tercatat).";
    private const string NoRuleMessage = "Belum ada aturan SPK/Kontrak untuk metode dan nilai paket ini. Hubungi administrator.";
    private const string PriceForbiddenMessage =
        "Anda tidak berwenang mengisi nilai termin atau nilai tahap kontrak. Minta pengguna yang berwenang melihat harga untuk mengisinya.";
    private const string LivePerPackageIndex = "IX_PrcContract_LivePerPackage";

    private static readonly CultureInfo IndonesianCulture = CultureInfo.GetCultureInfo("id-ID");

    private static readonly IReadOnlyDictionary<string, string> StatusLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.Contract.Draft] = "Draf",
        [ProcurementStatuses.Contract.PendingApproval] = "Menunggu Persetujuan",
        [ProcurementStatuses.Contract.Returned] = "Dikembalikan",
        [ProcurementStatuses.Contract.Active] = "Aktif",
        [ProcurementStatuses.Contract.CompletionPendingApproval] = "Menunggu Persetujuan Penyelesaian",
        [ProcurementStatuses.Contract.TerminationPendingApproval] = "Menunggu Persetujuan Pemutusan",
        [ProcurementStatuses.Contract.Completed] = "Selesai",
        [ProcurementStatuses.Contract.Terminated] = "Diputus",
        [ProcurementStatuses.Contract.Rejected] = "Ditolak"
    };

    private static readonly IReadOnlyDictionary<string, string> ContractTypeLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.ContractType.Spk] = "SPK",
        [ProcurementStatuses.ContractType.Contract] = "Kontrak"
    };

    /// <summary>Status yang boleh diubah datanya (PBJ-KP-STATE 1.0 bagian 1).</summary>
    private static readonly IReadOnlySet<string> EditableStatuses = new HashSet<string>(StringComparer.Ordinal)
    {
        ProcurementStatuses.Contract.Draft,
        ProcurementStatuses.Contract.Returned
    };

    private static readonly IReadOnlySet<string> TermConditionTypes = new HashSet<string>(StringComparer.Ordinal)
    {
        ProcurementStatuses.ContractTerm.ConditionBastCount,
        ProcurementStatuses.ContractTerm.ConditionDate
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementDataScopeService _scopeService;
    private readonly AccessPermissionService _accessPermissionService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly ProcurementPackageService _packageService;
    private readonly ProcurementContractTypeRuleService _ruleService;
    private readonly ProcurementContractStageTracker _stageTracker;
    private readonly LoggerService _loggerService;

    public ProcurementContractService(
        ApplicationDbContext dbContext,
        ProcurementDataScopeService scopeService,
        AccessPermissionService accessPermissionService,
        ProcurementDocumentHistoryWriter historyWriter,
        ProcurementPackageService packageService,
        ProcurementContractTypeRuleService ruleService,
        ProcurementContractStageTracker stageTracker,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _scopeService = scopeService;
        _accessPermissionService = accessPermissionService;
        _historyWriter = historyWriter;
        _packageService = packageService;
        _ruleService = ruleService;
        _stageTracker = stageTracker;
        _loggerService = loggerService;
    }

    public static string LabelOf(string? status) =>
        status != null && StatusLabels.TryGetValue(status, out var label) ? label : status ?? string.Empty;

    public static string ContractTypeLabelOf(string? contractType) =>
        contractType != null && ContractTypeLabels.TryGetValue(contractType, out var label) ? label : contractType ?? string.Empty;

    // ------------------------------------------------------------------ baca

    public async Task<ContractFilterMetadataResponse> GetFilterMetadataAsync(CancellationToken cancellationToken)
    {
        var years = await _dbContext.PrcContracts.AsNoTracking()
            .Where(x => !x.IsDelete).Select(x => x.FiscalYear).Distinct().ToListAsync(cancellationToken);
        years.Add(AppDateTimeHelper.OperationalDate().Year);

        return new ContractFilterMetadataResponse
        {
            StatusOptions = StatusLabels.Select(x => new ContractOptionValue { Value = x.Key, Label = x.Value }).ToList(),
            ContractTypeOptions = ContractTypeLabels.Select(x => new ContractOptionValue { Value = x.Key, Label = x.Value }).ToList(),
            FiscalYearOptions = years.Distinct().OrderByDescending(x => x).ToList(),
            SortOptions =
            [
                new() { Value = "createdAt", Label = "Tanggal dibuat" },
                new() { Value = "contractNumber", Label = "Nomor kontrak" },
                new() { Value = "startDate", Label = "Tanggal mulai" },
                new() { Value = "endDate", Label = "Tanggal akhir" },
                new() { Value = "currentValue", Label = "Nilai kontrak" }
            ],
            DeliveryStatusOptions = ProcurementContractStageTracker.DeliveryStatusLabels
                .Select(x => new ContractOptionValue { Value = x.Key, Label = x.Value }).ToList(),
            InspectionTypeOptions = ContractMonitoringLabels.InspectionTypeOptions(),
            TermStatusOptions = ContractMonitoringLabels.TermStatusOptions(),
            IssueStatusOptions = ContractMonitoringLabels.IssueStatusOptions(),
            ScheduleChangeSourceOptions = ContractMonitoringLabels.ScheduleChangeSourceOptions()
        };
    }

    public async Task<ContractSummaryResponse> GetSummaryAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var query = await ScopedAsync(user, cancellationToken);
        var byStatus = await query.GroupBy(x => x.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return new ContractSummaryResponse
        {
            Total = byStatus.Sum(x => x.Count),
            ByStatus = byStatus
                .Select(x => new ContractStatusCount { Status = x.Status, StatusLabel = LabelOf(x.Status), Count = x.Count })
                .OrderBy(x => x.Status, StringComparer.Ordinal)
                .ToList()
        };
    }

    public async Task<PagedResult<ContractListItem>> GetPagedAsync(
        ClaimsPrincipal user, ContractQuery request, CancellationToken cancellationToken)
    {
        var period = ProcurementPeriodFilter.Resolve(request.StartDate, request.EndDate, request.CustomPeriod);
        var canViewPrice = await CanViewPriceAsync(user);
        var query = (await ScopedAsync(user, cancellationToken)).WhereCreatedWithin(period);
        if (!string.IsNullOrWhiteSpace(request.Status)) query = query.Where(x => x.Status == request.Status.Trim());
        if (!string.IsNullOrWhiteSpace(request.ContractType))
        {
            var contractType = request.ContractType.Trim().ToUpperInvariant();
            query = query.Where(x => x.ContractType == contractType);
        }
        if (request.PackageId.HasValue) query = query.Where(x => x.PackageId == request.PackageId.Value);
        if (request.FiscalYear.HasValue) query = query.Where(x => x.FiscalYear == request.FiscalYear.Value);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x =>
                (x.ContractNumber != null && x.ContractNumber.ToUpper().Contains(search))
                || (x.DocumentNumber != null && x.DocumentNumber.ToUpper().Contains(search))
                || x.PurchaseOrderNumber.ToUpper().Contains(search)
                || x.Package!.Title.ToUpper().Contains(search)
                || (x.Package.PackageNumber != null && x.Package.PackageNumber.ToUpper().Contains(search))
                || x.Supplier!.SupplierName.ToUpper().Contains(search));
        }

        var descending = !string.Equals(request.SortDirection, "asc", StringComparison.OrdinalIgnoreCase);
        query = (request.SortBy ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "contractnumber" => descending ? query.OrderByDescending(x => x.ContractNumber) : query.OrderBy(x => x.ContractNumber),
            "startdate" => descending ? query.OrderByDescending(x => x.StartDate) : query.OrderBy(x => x.StartDate),
            "enddate" => descending ? query.OrderByDescending(x => x.EndDate) : query.OrderBy(x => x.EndDate),
            // Urut nilai membocorkan peringkat harga, sehingga hanya berlaku bagi pemegang ReadPrice.
            "currentvalue" when canViewPrice => descending ? query.OrderByDescending(x => x.CurrentValue) : query.OrderBy(x => x.CurrentValue),
            _ => descending ? query.OrderByDescending(x => x.CreateDateTime) : query.OrderBy(x => x.CreateDateTime)
        };

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(x => new ContractListItem
            {
                Id = x.Id,
                ContractNumber = x.ContractNumber,
                ContractType = x.ContractType,
                PackageId = x.PackageId,
                PackageNumber = x.Package!.PackageNumber,
                PackageTitle = x.Package.Title,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier!.SupplierName,
                PurchaseOrderNumber = x.PurchaseOrderNumber,
                FiscalYear = x.FiscalYear,
                DocumentNumber = x.DocumentNumber,
                SignedDate = x.SignedDate,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                Status = x.Status,
                CurrentValue = x.CurrentValue,
                CreateDateTime = x.CreateDateTime,
                UpdateDateTime = x.UpdateDateTime
            })
            .ToListAsync(cancellationToken);

        var departments = await LoadDepartmentNamesAsync(items.Select(x => x.Id).ToList(), cancellationToken);
        foreach (var item in items)
        {
            item.StatusLabel = LabelOf(item.Status);
            item.ContractTypeLabel = ContractTypeLabelOf(item.ContractType);
            item.DepartmentNames = departments.TryGetValue(item.Id, out var names) ? names : new List<string>();
            if (!canViewPrice) item.CurrentValue = null;
        }

        return new PagedResult<ContractListItem>
        {
            PageNumber = request.PageNumber, PageSize = request.PageSize, TotalData = total,
            TotalPage = request.PageSize <= 0 ? 0 : (int)Math.Ceiling(total / (double)request.PageSize), Items = items
        };
    }

    /// <summary>
    /// Paket <c>ORDERED</c> tanpa kontrak hidup dalam cakupan unit pengguna pada resource <c>ProcurementContract</c>, beserta jenis
    /// dokumen hasil aturan (PBJ-DEC-111, 112, 122). Contoh: Tim Pengadaan (<c>ReadAllUnits</c>) melihat PKT-000014 berjenis SPK;
    /// paket yang sudah punya SPK draf tidak muncul. Tanpa harga.
    /// </summary>
    /// <remarks>
    /// Jenis dokumen membutuhkan metode dan nilai penetapan, yang hanya ada di salinan <see cref="ProcurementPackageService.GetOrderedAsync"/>;
    /// salinan itu dibaca per paket di halaman (paling banyak 100), dan nilainya tidak ikut ke respons.
    /// </remarks>
    public async Task<PagedResult<OrderablePackageItem>> GetOrderablePackagesAsync(
        ClaimsPrincipal user, OrderablePackageQuery request, CancellationToken cancellationToken)
    {
        var scope = await _scopeService.ResolveAsync(user, Resource, cancellationToken);
        if (scope.IsEmpty)
        {
            return new PagedResult<OrderablePackageItem>
            {
                PageNumber = request.PageNumber, PageSize = request.PageSize, TotalData = 0, TotalPage = 0, Items = new()
            };
        }

        var liveContractPackageIds = await LiveContracts()
            .Select(x => x.PackageId).Distinct().ToListAsync(cancellationToken);
        var page = await _packageService.ListOrderedAsync(
            scope.IsAllUnits ? null : scope.DepartmentIds.ToList(),
            request.Search,
            request.PageNumber,
            request.PageSize,
            liveContractPackageIds,
            cancellationToken);

        var items = new List<OrderablePackageItem>(page.Items.Count);
        foreach (var package in page.Items)
        {
            var item = new OrderablePackageItem
            {
                PackageId = package.PackageId,
                PackageNumber = package.PackageNumber,
                Title = package.Title,
                FiscalYear = package.FiscalYear,
                ProcurementTypeCode = package.ProcurementTypeCode,
                ProcurementTypeName = package.ProcurementTypeName,
                MethodName = package.MethodName,
                PurchaseOrderNumber = package.PurchaseOrderNumber,
                PurchaseOrderRecordedAt = package.PurchaseOrderRecordedAt,
                SupplierId = package.SupplierId,
                SupplierName = package.SupplierName,
                DepartmentNames = package.DepartmentNames
            };

            var snapshot = await _packageService.GetOrderedAsync(package.PackageId, cancellationToken);
            var rule = snapshot == null ? null : await _ruleService.ResolveAsync(snapshot.MethodId, snapshot.AwardTotal, cancellationToken);
            if (rule != null)
            {
                item.ContractType = rule.ContractType;
                item.ContractTypeLabel = ContractTypeLabelOf(rule.ContractType);
                item.ContractTypeRuleCode = rule.RuleCode;
                item.ContractTypeRuleName = rule.RuleName;
            }
            items.Add(item);
        }

        return new PagedResult<OrderablePackageItem>
        {
            PageNumber = page.PageNumber, PageSize = page.PageSize, TotalData = page.TotalData, TotalPage = page.TotalPage,
            Items = items
        };
    }

    public async Task<ContractResponse> GetByIdAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        var response = await BuildResponseAsync(id, await CanViewPriceAsync(user), cancellationToken);
        // Tab Addendum (BE-PBJ-KP-010): hanya bagi pemegang ProcurementContractAddendum : Read, sama dengan menu Perubahan Kontrak.
        if (await _accessPermissionService.HasAccessAsync(
                user, ProcurementPermissions.ContractAddendumResource, ProcurementPermissions.ReadAction))
            response.Addenda = await ProcurementAddendumReadModel.ListForContractAsync(
                _dbContext, id, response.CanViewPrice, cancellationToken);
        return response;
    }

    public async Task<List<DocumentHistoryResponse>> GetHistoryAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        return await _historyWriter.ReadAsync(ProcurementDocumentTypes.Contract, id, cancellationToken);
    }

    // ------------------------------------------------------------------ tulis

    /// <summary>
    /// Buat kontrak <c>DRAFT</c> dari paket <c>ORDERED</c> (PBJ-DEC-111, 112, 115, 122, 128). Nomor <c>KTR</c>/<c>SPK</c> belum
    /// dialokasikan; nomor diberikan saat pengajuan pertama (<c>BE-PBJ-KP-006</c>).
    /// </summary>
    public async Task<ContractResponse> CreateAsync(ClaimsPrincipal user, CreateContractRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        if (request.PackageId == Guid.Empty) throw new ProcurementContractBadRequestException("Paket wajib dipilih.");
        var canViewPrice = await CanViewPriceAsync(user);
        EnsurePriceInputAllowed(canViewPrice, request.Stages, request.Terms is { Count: > 0 });
        var (startDate, endDate) = RequireContractPeriod(request.StartDate, request.EndDate);
        var stages = NormalizeStages(request.Stages);
        var terms = NormalizeTerms(request.Terms);

        var snapshot = await _packageService.GetOrderedAsync(request.PackageId, cancellationToken);
        if (snapshot == null)
        {
            // Salinan null = paket tidak ada atau belum ORDERED; status dibaca hanya untuk membedakan 404 dari 409.
            var packageExists = await _dbContext.PrcPackages.AsNoTracking()
                .AnyAsync(x => x.Id == request.PackageId && !x.IsDelete, cancellationToken);
            if (!packageExists) throw new KeyNotFoundException(PackageNotFoundMessage);
            throw new ProcurementContractConflictException("PBJ-VAL-161", NotOrderedMessage);
        }

        var scope = await _scopeService.ResolveAsync(user, Resource, cancellationToken);
        if (!scope.IsAllUnits && !snapshot.DepartmentIds.Any(scope.CanSee))
            throw new KeyNotFoundException(PackageNotFoundMessage);

        if (string.IsNullOrWhiteSpace(snapshot.PurchaseOrderNumber) || snapshot.Items.Count == 0
            || snapshot.Items.Any(x => x.Quantity <= 0 || x.FinalUnitPrice <= 0))
            throw new ProcurementContractConflictException("PBJ-VAL-161", NotOrderedMessage);

        await EnsureNoLiveContractAsync(request.PackageId, cancellationToken);

        var rule = await _ruleService.ResolveAsync(snapshot.MethodId, snapshot.AwardTotal, cancellationToken)
                   ?? throw new ProcurementContractValidationException("PBJ-VAL-163", NoRuleMessage);
        var isGoods = await IsGoodsAsync(snapshot.ProcurementTypeCode, cancellationToken);

        var now = DateTimeOffset.UtcNow;
        var contract = new PrcContract
        {
            ContractType = rule.ContractType,
            ContractTypeRuleId = rule.RuleId,
            PackageId = snapshot.PackageId,
            AwardId = snapshot.AwardId,
            SupplierId = snapshot.SupplierId,
            PurchaseOrderNumber = snapshot.PurchaseOrderNumber!.Trim(),
            ProcurementTypeCode = snapshot.ProcurementTypeCode,
            FiscalYear = snapshot.FiscalYear,
            StartDate = startDate,
            EndDate = endDate,
            OriginalValue = snapshot.AwardTotal,
            CurrentValue = snapshot.AwardTotal,
            Status = ProcurementStatuses.Contract.Draft,
            RecordedByUserId = actorUserId,
            RowVersion = Guid.NewGuid(),
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        };
        ApplyHeader(contract, request.DocumentNumber, request.SignedDate, request.HospitalSignatoryName,
            request.HospitalSignatoryPosition, request.VendorSignatoryName, request.VendorSignatoryPosition, request.TermsSummary);

        var units = snapshot.DepartmentIds.Distinct().Select(departmentId => new PrcContractUnit
        {
            ContractId = contract.Id, DepartmentId = departmentId, CreateBy = actorUserId, CreateDateTime = now.UtcDateTime
        }).ToList();
        var items = snapshot.Items.Select(x => new PrcContractItem
        {
            ContractId = contract.Id,
            PackageItemId = x.PackageItemId,
            ItemId = x.ItemId,
            Specification = x.Specification,
            OriginalQuantity = x.Quantity,
            CurrentQuantity = x.Quantity,
            UnitPrice = x.FinalUnitPrice,
            CurrentAmount = x.LineAmount,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        }).ToList();
        var lines = items.ToDictionary(
            x => x.PackageItemId,
            x => new ContractLine(x.Id, snapshot.Items.First(i => i.PackageItemId == x.PackageItemId).ItemName, x.CurrentQuantity));

        ValidateDraft(isGoods, contract.CurrentValue, startDate, endDate, lines, stages, terms, canViewPrice);

        _dbContext.PrcContracts.Add(contract);
        _dbContext.PrcContractUnits.AddRange(units);
        _dbContext.PrcContractItems.AddRange(items);
        ApplyStages(contract.Id, new List<PrcContractStage>(), new List<PrcContractStageItem>(), stages, isGoods, lines, actorUserId, now);
        ApplyTerms(contract.Id, new List<PrcContractTerm>(), terms, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Contract, contract.Id, contract.ContractNumber, ProcurementDocumentHistoryActions.Create,
            null, contract.Status, null,
            new
            {
                contract.PackageId,
                contract.ContractType,
                RuleCode = rule.RuleCode,
                ItemCount = items.Count,
                UnitCount = units.Count,
                StageCount = stages.Count,
                TermCount = terms.Count
            },
            actorUserId, now);
        await SaveAsync(contract.PackageId, cancellationToken);

        await AuditAsync("ProcurementContract.Create", contract, actorUserId);
        return await BuildResponseAsync(contract.Id, canViewPrice, cancellationToken);
    }

    /// <summary>
    /// Ubah draf <c>DRAFT</c>/<c>RETURNED</c>: data minimum (PBJ-DEC-128), tahap, termin. Barang, nilai, vendor, dan unit tetap
    /// salinan paket. Tahap/termin <c>null</c> = tidak diubah; tetap diperiksa ulang terhadap masa kontrak yang baru.
    /// </summary>
    public async Task<ContractResponse> UpdateAsync(
        ClaimsPrincipal user, Guid id, UpdateContractRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        var canViewPrice = await CanViewPriceAsync(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        // Pada ubah, termin yang diisi (termasuk daftar kosong) menggantikan termin tersimpan, jadi dihitung mengubah nilai.
        EnsurePriceInputAllowed(canViewPrice, request.Stages, request.Terms != null);
        var (startDate, endDate) = RequireContractPeriod(request.StartDate, request.EndDate);
        var requestedStages = request.Stages == null ? null : NormalizeStages(request.Stages);
        var requestedTerms = request.Terms == null ? null : NormalizeTerms(request.Terms);

        var contract = await _dbContext.PrcContracts.FirstAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
        if (!EditableStatuses.Contains(contract.Status))
            throw new ProcurementContractConflictException("PBJ-VAL-160",
                $"Tindakan ini tidak dapat dilakukan pada status {LabelOf(contract.Status)}.");
        if (contract.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);

        var items = await _dbContext.PrcContractItems
            .Where(x => x.ContractId == id && !x.IsDelete).ToListAsync(cancellationToken);
        var itemIds = items.Select(x => x.ItemId).Distinct().ToList();
        var itemNames = await _dbContext.MstProcurementItems.AsNoTracking()
            .Where(x => itemIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.ItemName, cancellationToken);
        var lines = items.ToDictionary(
            x => x.PackageItemId,
            x => new ContractLine(x.Id, itemNames.TryGetValue(x.ItemId, out var name) ? name : string.Empty, x.CurrentQuantity));
        var stageRows = await _dbContext.PrcContractStages
            .Where(x => x.ContractId == id && !x.IsDelete).ToListAsync(cancellationToken);
        var stageIds = stageRows.Select(x => x.Id).ToList();
        var stageItemRows = await _dbContext.PrcContractStageItems
            .Where(x => stageIds.Contains(x.StageId) && !x.IsDelete).ToListAsync(cancellationToken);
        var termRows = await _dbContext.PrcContractTerms
            .Where(x => x.ContractId == id && !x.IsDelete).ToListAsync(cancellationToken);

        var stages = requestedStages ?? FromEntities(stageRows, stageItemRows, items);
        var terms = requestedTerms ?? FromEntities(termRows);
        var isGoods = await IsGoodsAsync(contract.ProcurementTypeCode, cancellationToken);
        ValidateDraft(isGoods, contract.CurrentValue, startDate, endDate, lines, stages, terms, canViewPrice);

        var now = DateTimeOffset.UtcNow;
        contract.StartDate = startDate;
        contract.EndDate = endDate;
        ApplyHeader(contract, request.DocumentNumber, request.SignedDate, request.HospitalSignatoryName,
            request.HospitalSignatoryPosition, request.VendorSignatoryName, request.VendorSignatoryPosition, request.TermsSummary);
        if (requestedStages != null)
            ApplyStages(contract.Id, stageRows, stageItemRows, requestedStages, isGoods, lines, actorUserId, now);
        if (requestedTerms != null)
            ApplyTerms(contract.Id, termRows, requestedTerms, actorUserId, now);
        contract.RowVersion = Guid.NewGuid();
        contract.UpdateBy = actorUserId;
        contract.UpdateDateTime = now.UtcDateTime;

        _historyWriter.Record(
            ProcurementDocumentTypes.Contract, contract.Id, contract.ContractNumber, ProcurementDocumentHistoryActions.Update,
            contract.Status, contract.Status, null,
            new
            {
                StagesReplaced = requestedStages != null,
                TermsReplaced = requestedTerms != null,
                StageCount = stages.Count,
                TermCount = terms.Count
            },
            actorUserId, now);
        await SaveAsync(null, cancellationToken);

        await AuditAsync("ProcurementContract.Update", contract, actorUserId);
        return await BuildResponseAsync(contract.Id, canViewPrice, cancellationToken);
    }

    /// <summary>
    /// Validasi ulang draf saat diajukan (BE-PBJ-KP-006; PBJ-KP-STATE 1.0 bagian 1; PBJ-DEC-012, 128, 129). Dipanggil
    /// <see cref="ProcurementContractApprovalService"/> sesudah status dan versi data diperiksa, sebelum <c>Wfl</c>.
    /// </summary>
    /// <remarks>
    /// Urutan: data minimum yang kosong (400, sekaligus disebut semua) → tanggal tanda tangan kosong (422 <c>PBJ-VAL-164</c>) →
    /// jadwal belum ada (422 <c>PBJ-VAL-165</c>) → aturan yang sama dengan buat/ubah, ditambah termin wajib ada (422
    /// <c>PBJ-VAL-166</c>). Contoh: SPK draf 15 kursi roda Rp 41.250.000 tanpa termin → "Jumlah termin Rp 0 harus sama dengan
    /// nilai Rp 41.250.000.".
    /// </remarks>
    public async Task ValidateForSubmissionAsync(PrcContract contract, bool canViewPrice, CancellationToken cancellationToken)
    {
        var missing = new List<string>();
        if (contract.DocumentNumber == null) missing.Add("nomor dokumen fisik");
        if (contract.HospitalSignatoryName == null) missing.Add("nama penanda tangan rumah sakit");
        if (contract.HospitalSignatoryPosition == null) missing.Add("jabatan penanda tangan rumah sakit");
        if (contract.VendorSignatoryName == null) missing.Add("nama penanda tangan penyedia");
        if (contract.VendorSignatoryPosition == null) missing.Add("jabatan penanda tangan penyedia");
        if (contract.TermsSummary == null) missing.Add("ringkasan ketentuan");
        if (missing.Count > 0)
            throw new ProcurementContractBadRequestException($"Lengkapi data kontrak sebelum mengajukan: {string.Join(", ", missing)}.");
        if (!contract.SignedDate.HasValue)
            throw InvalidDates("tanggal tanda tangan belum diisi");

        var items = await _dbContext.PrcContractItems.AsNoTracking()
            .Where(x => x.ContractId == contract.Id && !x.IsDelete).ToListAsync(cancellationToken);
        var itemIds = items.Select(x => x.ItemId).Distinct().ToList();
        var itemNames = await _dbContext.MstProcurementItems.AsNoTracking()
            .Where(x => itemIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.ItemName, cancellationToken);
        var lines = items.ToDictionary(
            x => x.PackageItemId,
            x => new ContractLine(x.Id, itemNames.TryGetValue(x.ItemId, out var name) ? name : string.Empty, x.CurrentQuantity));
        var stageRows = await _dbContext.PrcContractStages.AsNoTracking()
            .Where(x => x.ContractId == contract.Id && !x.IsDelete).ToListAsync(cancellationToken);
        var stageIds = stageRows.Select(x => x.Id).ToList();
        var stageItemRows = await _dbContext.PrcContractStageItems.AsNoTracking()
            .Where(x => stageIds.Contains(x.StageId) && !x.IsDelete).ToListAsync(cancellationToken);
        var termRows = await _dbContext.PrcContractTerms.AsNoTracking()
            .Where(x => x.ContractId == contract.Id && !x.IsDelete).ToListAsync(cancellationToken);

        var stages = FromEntities(stageRows, stageItemRows, items);
        var isGoods = await IsGoodsAsync(contract.ProcurementTypeCode, cancellationToken);
        if (stages.Count == 0)
            throw ScheduleMismatch(isGoods ? "belum ada tahap pengiriman" : "belum ada tahap pekerjaan");

        ValidateDraft(isGoods, contract.CurrentValue, contract.StartDate, contract.EndDate, lines, stages, FromEntities(termRows),
            canViewPrice, requireTerms: true);
    }

    // ------------------------------------------------------------------ validasi

    /// <summary>Termin dan nilai tahap adalah nilai uang: tanpa <c>ReadPrice</c> tidak boleh diisi (403, PBJ-DEC-131).</summary>
    private static void EnsurePriceInputAllowed(
        bool canViewPrice, IReadOnlyCollection<ContractStageRequest>? stages, bool writesTerms)
    {
        if (canViewPrice) return;
        if (writesTerms || (stages?.Any(x => x?.StageValue != null) ?? false))
            throw new ProcurementContractForbiddenException(PriceForbiddenMessage);
    }

    private static (DateOnly StartDate, DateOnly EndDate) RequireContractPeriod(DateOnly? startDate, DateOnly? endDate)
    {
        if (!startDate.HasValue || !endDate.HasValue)
            throw new ProcurementContractBadRequestException("Tanggal mulai dan tanggal akhir kontrak wajib diisi.");
        return (startDate.Value, endDate.Value);
    }

    internal static List<DraftStage> NormalizeStages(IReadOnlyCollection<ContractStageRequest>? stages)
    {
        var result = new List<DraftStage>();
        foreach (var stage in stages ?? Array.Empty<ContractStageRequest>())
        {
            if (stage == null) throw new ProcurementContractBadRequestException("Isian tahap tidak boleh kosong.");
            if (stage.StageNo < 1) throw new ProcurementContractBadRequestException("Nomor tahap dimulai dari 1.");
            if (!stage.PromisedDate.HasValue)
                throw new ProcurementContractBadRequestException($"Tanggal janji tahap {stage.StageNo} wajib diisi.");

            var stageItems = new List<DraftStageItem>();
            foreach (var item in stage.Items ?? new List<ContractStageItemRequest>())
            {
                if (item == null || item.PackageItemId == Guid.Empty)
                    throw new ProcurementContractBadRequestException($"Barang pada tahap {stage.StageNo} wajib dipilih.");
                if (item.Quantity <= 0)
                    throw new ProcurementContractBadRequestException($"Kuantitas barang pada tahap {stage.StageNo} harus lebih dari 0.");
                if (stageItems.Any(x => x.PackageItemId == item.PackageItemId))
                    throw new ProcurementContractBadRequestException($"Barang yang sama tercatat dua kali pada tahap {stage.StageNo}.");
                stageItems.Add(new DraftStageItem(item.PackageItemId, Math.Round(item.Quantity, 3, MidpointRounding.AwayFromZero)));
            }

            var description = stage.Description?.Trim();
            result.Add(new DraftStage(
                stage.StageNo,
                stage.PromisedDate.Value,
                string.IsNullOrEmpty(description) ? null : description,
                stage.StageValue.HasValue ? Math.Round(stage.StageValue.Value, 2, MidpointRounding.AwayFromZero) : null,
                stageItems));
        }

        var duplicate = result.GroupBy(x => x.StageNo).FirstOrDefault(g => g.Count() > 1);
        if (duplicate != null) throw new ProcurementContractBadRequestException($"Nomor tahap {duplicate.Key} tercatat dua kali.");
        return result.OrderBy(x => x.StageNo).ToList();
    }

    internal static List<DraftTerm> NormalizeTerms(IReadOnlyCollection<ContractTermRequest>? terms)
    {
        var result = new List<DraftTerm>();
        foreach (var term in terms ?? Array.Empty<ContractTermRequest>())
        {
            if (term == null) throw new ProcurementContractBadRequestException("Isian termin tidak boleh kosong.");
            if (term.TermNo < 1) throw new ProcurementContractBadRequestException("Nomor termin dimulai dari 1.");
            if (!term.PlannedDate.HasValue)
                throw new ProcurementContractBadRequestException($"Tanggal rencana termin {term.TermNo} wajib diisi.");
            if (term.Amount <= 0)
                throw new ProcurementContractBadRequestException($"Nilai termin {term.TermNo} harus lebih dari 0.");
            var conditionType = term.ConditionType?.Trim().ToUpperInvariant() ?? string.Empty;
            if (!TermConditionTypes.Contains(conditionType))
                throw new ProcurementContractBadRequestException($"Syarat termin {term.TermNo} harus BAST_COUNT atau DATE.");
            int? bastCount = null;
            if (conditionType == ProcurementStatuses.ContractTerm.ConditionBastCount)
            {
                if (!term.ConditionBastCount.HasValue || term.ConditionBastCount.Value < 1)
                    throw new ProcurementContractBadRequestException($"Termin {term.TermNo} bersyarat BAST wajib menyebut BAST ke berapa (mulai 1).");
                bastCount = term.ConditionBastCount.Value;
            }

            result.Add(new DraftTerm(
                term.TermNo, term.PlannedDate.Value, Math.Round(term.Amount, 2, MidpointRounding.AwayFromZero), conditionType, bastCount));
        }

        var duplicate = result.GroupBy(x => x.TermNo).FirstOrDefault(g => g.Count() > 1);
        if (duplicate != null) throw new ProcurementContractBadRequestException($"Nomor termin {duplicate.Key} tercatat dua kali.");
        return result.OrderBy(x => x.TermNo).ToList();
    }

    /// <summary>
    /// <c>164</c> tanggal, <c>165</c> jadwal, <c>166</c> termin. Rincian nilai uang hanya disebut bagi pemegang <c>ReadPrice</c>.
    /// Contoh: kursi roda 15 unit dijadwalkan 10 + 2 → 422 <c>PBJ-VAL-165</c> "Jadwal tidak cocok dengan barang kontrak: Kursi Roda
    /// dijadwalkan 12 dari 15.".
    /// </summary>
    internal static void ValidateDraft(
        bool isGoods,
        decimal contractValue,
        DateOnly startDate,
        DateOnly endDate,
        IReadOnlyDictionary<Guid, ContractLine> lines,
        IReadOnlyList<DraftStage> stages,
        IReadOnlyList<DraftTerm> terms,
        bool canViewPrice,
        bool requireTerms = false)
    {
        if (startDate > endDate)
            throw InvalidDates($"tanggal mulai {FormatDate(startDate)} sesudah tanggal akhir {FormatDate(endDate)}");
        var outside = stages.FirstOrDefault(x => x.PromisedDate < startDate || x.PromisedDate > endDate);
        if (outside != null)
            throw InvalidDates($"tanggal janji tahap {outside.StageNo} ({FormatDate(outside.PromisedDate)}) di luar masa kontrak " +
                               $"{FormatDate(startDate)} s.d. {FormatDate(endDate)}");

        if (stages.Count > 0)
        {
            if (isGoods) ValidateGoodsSchedule(lines, stages);
            else ValidateServiceSchedule(contractValue, stages, canViewPrice);
        }

        // Saat diajukan termin wajib ada: Σ termin = nilai kontrak (PBJ-DEC-012), sehingga tanpa termin jumlahnya Rp 0.
        if (terms.Count > 0 || requireTerms)
        {
            var termTotal = terms.Sum(x => x.Amount);
            if (termTotal != contractValue)
            {
                throw new ProcurementContractValidationException("PBJ-VAL-166", canViewPrice
                    ? $"Jumlah termin {FormatRupiah(termTotal)} harus sama dengan nilai {FormatRupiah(contractValue)}."
                    : "Jumlah termin harus sama dengan nilai kontrak.");
            }

            var beyond = terms.FirstOrDefault(x => x.ConditionBastCount.HasValue && x.ConditionBastCount.Value > stages.Count);
            if (beyond != null)
            {
                throw new ProcurementContractValidationException("PBJ-VAL-166",
                    $"Syarat termin {beyond.TermNo} (BAST ke-{beyond.ConditionBastCount}) melebihi jumlah tahap ({stages.Count}).");
            }
        }
    }

    private static void ValidateGoodsSchedule(IReadOnlyDictionary<Guid, ContractLine> lines, IReadOnlyList<DraftStage> stages)
    {
        foreach (var stage in stages)
        {
            if (stage.Items.Count == 0) throw ScheduleMismatch($"tahap {stage.StageNo} belum memuat barang");
            if (stage.Items.Any(x => !lines.ContainsKey(x.PackageItemId)))
                throw ScheduleMismatch($"tahap {stage.StageNo} memuat barang yang bukan barang kontrak ini");
        }

        foreach (var (packageItemId, line) in lines)
        {
            var scheduled = stages.SelectMany(x => x.Items).Where(x => x.PackageItemId == packageItemId).Sum(x => x.Quantity);
            if (scheduled != line.Quantity)
                throw ScheduleMismatch($"{line.ItemName} dijadwalkan {FormatQuantity(scheduled)} dari {FormatQuantity(line.Quantity)}");
        }
    }

    private static void ValidateServiceSchedule(decimal contractValue, IReadOnlyList<DraftStage> stages, bool canViewPrice)
    {
        foreach (var stage in stages)
        {
            if (stage.Items.Count > 0)
                throw ScheduleMismatch($"tahap {stage.StageNo} kontrak jasa dijadwalkan dengan uraian dan nilai tahap, bukan kuantitas barang");
            if (stage.Description == null) throw ScheduleMismatch($"tahap {stage.StageNo} belum punya uraian pekerjaan");
            if (!stage.StageValue.HasValue || stage.StageValue.Value <= 0)
                throw ScheduleMismatch($"nilai tahap {stage.StageNo} harus lebih dari 0");
        }

        var stageTotal = stages.Sum(x => x.StageValue!.Value);
        if (stageTotal != contractValue)
        {
            throw ScheduleMismatch(canViewPrice
                ? $"jumlah nilai tahap {FormatRupiah(stageTotal)} tidak sama dengan nilai kontrak {FormatRupiah(contractValue)}"
                : "jumlah nilai tahap tidak sama dengan nilai kontrak");
        }
    }

    internal static ProcurementContractValidationException InvalidDates(string detail) =>
        new("PBJ-VAL-164", $"Tanggal kontrak tidak sah: {detail}.");

    internal static ProcurementContractValidationException ScheduleMismatch(string detail) =>
        new("PBJ-VAL-165", $"Jadwal tidak cocok dengan barang kontrak: {detail}.");

    private async Task EnsureNoLiveContractAsync(Guid packageId, CancellationToken cancellationToken)
    {
        var live = await LiveContracts()
            .Where(x => x.PackageId == packageId)
            .Select(x => new { x.ContractNumber })
            .FirstOrDefaultAsync(cancellationToken);
        if (live != null) throw LiveContractConflict(live.ContractNumber);
    }

    private static ProcurementContractConflictException LiveContractConflict(string? contractNumber) =>
        new("PBJ-VAL-162", $"Paket ini sudah punya kontrak {contractNumber ?? "draf (belum bernomor)"}.");

    // ------------------------------------------------------------------ penerapan

    private static void ApplyHeader(
        PrcContract contract,
        string? documentNumber,
        DateOnly? signedDate,
        string? hospitalSignatoryName,
        string? hospitalSignatoryPosition,
        string? vendorSignatoryName,
        string? vendorSignatoryPosition,
        string? termsSummary)
    {
        contract.DocumentNumber = Clean(documentNumber);
        contract.SignedDate = signedDate;
        contract.HospitalSignatoryName = Clean(hospitalSignatoryName);
        contract.HospitalSignatoryPosition = Clean(hospitalSignatoryPosition);
        contract.VendorSignatoryName = Clean(vendorSignatoryName);
        contract.VendorSignatoryPosition = Clean(vendorSignatoryPosition);
        contract.TermsSummary = Clean(termsSummary);
    }

    /// <summary>
    /// Menyamakan tahap tersimpan dengan isian. Tahap bernomor sama diubah di tempat, tahap yang hilang dihapus lunak, tahap baru
    /// ditambah; barang tahap disamakan dengan cara yang sama. Baris tidak pernah dihapus lalu dibuat ulang dengan nomor yang
    /// sama, sehingga index unik parsial nomor tahap dan barang tahap tidak bentrok dalam satu simpan.
    /// </summary>
    internal void ApplyStages(
        Guid contractId,
        List<PrcContractStage> stageRows,
        List<PrcContractStageItem> stageItemRows,
        IReadOnlyList<DraftStage> stages,
        bool isGoods,
        IReadOnlyDictionary<Guid, ContractLine> lines,
        Guid actorUserId,
        DateTimeOffset now)
    {
        var existing = stageRows.Where(x => !x.IsDelete).ToDictionary(x => x.StageNo);
        foreach (var removed in existing.Values.Where(x => stages.All(s => s.StageNo != x.StageNo)))
        {
            SoftDelete(removed, actorUserId, now);
            foreach (var removedItem in stageItemRows.Where(x => x.StageId == removed.Id && !x.IsDelete))
                SoftDelete(removedItem, actorUserId, now);
        }

        foreach (var draft in stages)
        {
            if (!existing.TryGetValue(draft.StageNo, out var stage))
            {
                stage = new PrcContractStage
                {
                    ContractId = contractId, StageNo = draft.StageNo, CreateBy = actorUserId, CreateDateTime = now.UtcDateTime
                };
                _dbContext.PrcContractStages.Add(stage);
            }
            else
            {
                stage.UpdateBy = actorUserId;
                stage.UpdateDateTime = now.UtcDateTime;
            }

            stage.PromisedDate = draft.PromisedDate;
            stage.Description = draft.Description;
            stage.StageValue = isGoods ? null : draft.StageValue;

            var wanted = isGoods
                ? draft.Items.ToDictionary(x => lines[x.PackageItemId].ContractItemId, x => x.Quantity)
                : new Dictionary<Guid, decimal>();
            var current = stageItemRows.Where(x => x.StageId == stage.Id && !x.IsDelete).ToList();
            foreach (var row in current)
            {
                if (wanted.TryGetValue(row.ContractItemId, out var quantity))
                {
                    if (row.Quantity != quantity)
                    {
                        row.Quantity = quantity;
                        row.UpdateBy = actorUserId;
                        row.UpdateDateTime = now.UtcDateTime;
                    }
                }
                else
                {
                    SoftDelete(row, actorUserId, now);
                }
            }

            foreach (var (contractItemId, quantity) in wanted.Where(x => current.All(c => c.ContractItemId != x.Key)))
            {
                _dbContext.PrcContractStageItems.Add(new PrcContractStageItem
                {
                    StageId = stage.Id,
                    ContractItemId = contractItemId,
                    Quantity = quantity,
                    CreateBy = actorUserId,
                    CreateDateTime = now.UtcDateTime
                });
            }
        }
    }

    /// <summary>Menyamakan termin tersimpan dengan isian, memakai nomor termin seperti <see cref="ApplyStages"/>.</summary>
    internal void ApplyTerms(
        Guid contractId, List<PrcContractTerm> termRows, IReadOnlyList<DraftTerm> terms, Guid actorUserId, DateTimeOffset now)
    {
        var existing = termRows.Where(x => !x.IsDelete).ToDictionary(x => x.TermNo);
        foreach (var removed in existing.Values.Where(x => terms.All(t => t.TermNo != x.TermNo)))
            SoftDelete(removed, actorUserId, now);

        foreach (var draft in terms)
        {
            if (!existing.TryGetValue(draft.TermNo, out var term))
            {
                term = new PrcContractTerm
                {
                    ContractId = contractId,
                    TermNo = draft.TermNo,
                    Status = ProcurementStatuses.ContractTerm.Planned,
                    CreateBy = actorUserId,
                    CreateDateTime = now.UtcDateTime
                };
                _dbContext.PrcContractTerms.Add(term);
            }
            else
            {
                term.UpdateBy = actorUserId;
                term.UpdateDateTime = now.UtcDateTime;
            }

            term.PlannedDate = draft.PlannedDate;
            term.Amount = draft.Amount;
            term.ConditionType = draft.ConditionType;
            term.ConditionBastCount = draft.ConditionBastCount;
        }
    }

    internal static List<DraftStage> FromEntities(
        IEnumerable<PrcContractStage> stageRows, IEnumerable<PrcContractStageItem> stageItemRows, IEnumerable<PrcContractItem> items)
    {
        var packageItemByContractItem = items.ToDictionary(x => x.Id, x => x.PackageItemId);
        var stageItems = stageItemRows.Where(x => !x.IsDelete).ToList();
        return stageRows
            .Where(x => !x.IsDelete)
            .OrderBy(x => x.StageNo)
            .Select(x => new DraftStage(
                x.StageNo,
                x.PromisedDate,
                x.Description,
                x.StageValue,
                stageItems
                    .Where(i => i.StageId == x.Id && packageItemByContractItem.ContainsKey(i.ContractItemId))
                    .Select(i => new DraftStageItem(packageItemByContractItem[i.ContractItemId], i.Quantity))
                    .ToList()))
            .ToList();
    }

    internal static List<DraftTerm> FromEntities(IEnumerable<PrcContractTerm> termRows) =>
        termRows
            .Where(x => !x.IsDelete)
            .OrderBy(x => x.TermNo)
            .Select(x => new DraftTerm(x.TermNo, x.PlannedDate, x.Amount, x.ConditionType, x.ConditionBastCount))
            .ToList();

    private static void SoftDelete(QuilvianSystemBackend.Models.IdentityModel row, Guid actorUserId, DateTimeOffset now)
    {
        row.IsDelete = true;
        row.DeleteBy = actorUserId;
        row.DeleteDateTime = now.UtcDateTime;
    }

    // ------------------------------------------------------------------ bantu

    private IQueryable<PrcContract> LiveContracts() =>
        _dbContext.PrcContracts.AsNoTracking()
            .Where(x => !x.IsDelete && x.Status != ProcurementStatuses.Contract.Rejected);

    /// <summary>
    /// Kontrak yang tidak dihapus dalam cakupan unit pengguna (dipakai juga <see cref="ProcurementContractMonitoringService"/> untuk
    /// daftar lintas kontrak).
    /// </summary>
    public async Task<IQueryable<PrcContract>> ScopedAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var scope = await _scopeService.ResolveAsync(user, Resource, cancellationToken);
        var query = _dbContext.PrcContracts.AsNoTracking().Where(x => !x.IsDelete);
        if (scope.IsAllUnits) return query;
        if (scope.IsEmpty) return query.Where(x => false);

        var departmentIds = scope.DepartmentIds.ToList();
        return query.Where(x => _dbContext.PrcContractUnits
            .Any(u => u.ContractId == x.Id && !u.IsDelete && departmentIds.Contains(u.DepartmentId)));
    }

    /// <summary>Kontrak ada, tidak dihapus, dan dalam cakupan unit pengguna (dipakai juga <see cref="ProcurementContractApprovalService"/>).</summary>
    public async Task<bool> IsInScopeAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken) =>
        await (await ScopedAsync(user, cancellationToken)).AnyAsync(x => x.Id == id, cancellationToken);

    private async Task EnsureInScopeAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        if (!await IsInScopeAsync(user, id, cancellationToken))
            throw new KeyNotFoundException(NotFoundMessage);
    }

    /// <summary>Pemegang <c>ProcurementContract : ReadPrice</c> (PBJ-DEC-131); rincian nilai uang pada pesan hanya untuk mereka.</summary>
    public Task<bool> CanViewPriceAsync(ClaimsPrincipal user) =>
        _accessPermissionService.HasAccessAsync(user, Resource, ProcurementPermissions.ReadPriceAction);

    /// <summary>Jenis pengadaan barang atau jasa (<c>MstProcurementType.IsGoods</c>); jenis yang tidak dikenal dianggap barang.</summary>
    internal async Task<bool> IsGoodsAsync(string procurementTypeCode, CancellationToken cancellationToken) =>
        await _dbContext.MstProcurementTypes.AsNoTracking()
            .Where(x => x.TypeCode == procurementTypeCode && !x.IsDelete)
            .Select(x => (bool?)x.IsGoods)
            .FirstOrDefaultAsync(cancellationToken) ?? true;

    private async Task<Dictionary<Guid, List<string>>> LoadDepartmentNamesAsync(
        List<Guid> contractIds, CancellationToken cancellationToken)
    {
        var rows = await _dbContext.PrcContractUnits.AsNoTracking()
            .Where(x => contractIds.Contains(x.ContractId) && !x.IsDelete)
            .Join(_dbContext.MstDepartments.AsNoTracking(), u => u.DepartmentId, d => d.Id,
                (u, d) => new { u.ContractId, d.DepartmentName })
            .ToListAsync(cancellationToken);
        return rows.GroupBy(x => x.ContractId)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => x.DepartmentName).Distinct().OrderBy(x => x, StringComparer.CurrentCulture).ToList());
    }

    private async Task SaveAsync(Guid? createdForPackageId, CancellationToken cancellationToken)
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
            // Dua orang membuat kontrak untuk paket yang sama bersamaan; index unik parsial menahan yang kedua.
            if (createdForPackageId.HasValue && postgres.ConstraintName == LivePerPackageIndex)
            {
                var number = await LiveContracts()
                    .Where(x => x.PackageId == createdForPackageId.Value)
                    .Select(x => x.ContractNumber)
                    .FirstOrDefaultAsync(cancellationToken);
                throw LiveContractConflict(number);
            }

            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        }
    }

    private async Task<ContractResponse> BuildResponseAsync(Guid id, bool canViewPrice, CancellationToken cancellationToken)
    {
        var response = await _dbContext.PrcContracts.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new ContractResponse
            {
                Id = x.Id,
                ContractNumber = x.ContractNumber,
                ContractType = x.ContractType,
                ContractTypeRuleId = x.ContractTypeRuleId,
                ContractTypeRuleCode = x.ContractTypeRule != null ? x.ContractTypeRule.RuleCode : null,
                ContractTypeRuleName = x.ContractTypeRule != null ? x.ContractTypeRule.RuleName : null,
                PackageId = x.PackageId,
                PackageNumber = x.Package!.PackageNumber,
                PackageTitle = x.Package.Title,
                AwardId = x.AwardId,
                SupplierId = x.SupplierId,
                SupplierName = x.Supplier!.SupplierName,
                PurchaseOrderNumber = x.PurchaseOrderNumber,
                ProcurementTypeCode = x.ProcurementTypeCode,
                FiscalYear = x.FiscalYear,
                DocumentNumber = x.DocumentNumber,
                SignedDate = x.SignedDate,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                OriginalValue = x.OriginalValue,
                CurrentValue = x.CurrentValue,
                HospitalSignatoryName = x.HospitalSignatoryName,
                HospitalSignatoryPosition = x.HospitalSignatoryPosition,
                VendorSignatoryName = x.VendorSignatoryName,
                VendorSignatoryPosition = x.VendorSignatoryPosition,
                TermsSummary = x.TermsSummary,
                Status = x.Status,
                WorkflowInstanceId = x.WorkflowInstanceId,
                SubmissionCount = x.SubmissionCount,
                SubmittedAt = x.SubmittedAt,
                ApprovedAt = x.ApprovedAt,
                CompletionWorkflowInstanceId = x.CompletionWorkflowInstanceId,
                CompletionReason = x.CompletionReason,
                CompletedAt = x.CompletedAt,
                TerminationWorkflowInstanceId = x.TerminationWorkflowInstanceId,
                TerminationReason = x.TerminationReason,
                TerminatedAt = x.TerminatedAt,
                RecordedByUserId = x.RecordedByUserId,
                RecordedByName = _dbContext.Users.Where(u => u.Id == x.RecordedByUserId).Select(u => u.DisplayName).FirstOrDefault(),
                RowVersion = x.RowVersion,
                CreateDateTime = x.CreateDateTime,
                UpdateDateTime = x.UpdateDateTime
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException(NotFoundMessage);

        var procurementType = await _dbContext.MstProcurementTypes.AsNoTracking()
            .Where(x => x.TypeCode == response.ProcurementTypeCode && !x.IsDelete)
            .Select(x => new { x.TypeName, x.IsGoods })
            .FirstOrDefaultAsync(cancellationToken);
        response.ProcurementTypeName = procurementType?.TypeName ?? response.ProcurementTypeCode;
        response.IsGoods = procurementType?.IsGoods ?? true;
        response.StatusLabel = LabelOf(response.Status);
        response.ContractTypeLabel = ContractTypeLabelOf(response.ContractType);

        response.Units = await _dbContext.PrcContractUnits.AsNoTracking()
            .Where(x => x.ContractId == id && !x.IsDelete)
            .Join(_dbContext.MstDepartments.AsNoTracking(), u => u.DepartmentId, d => d.Id,
                (u, d) => new { u.DepartmentId, d.DepartmentName })
            .OrderBy(x => x.DepartmentName)
            .Select(x => new ContractUnitResponse { DepartmentId = x.DepartmentId, DepartmentName = x.DepartmentName })
            .ToListAsync(cancellationToken);

        response.Items = await _dbContext.PrcContractItems.AsNoTracking()
            .Where(x => x.ContractId == id && !x.IsDelete)
            .OrderBy(x => x.PackageItem!.LineNo)
            .Select(x => new ContractItemResponse
            {
                Id = x.Id,
                PackageItemId = x.PackageItemId,
                ItemId = x.ItemId,
                ItemName = x.Item!.ItemName,
                MeasurementName = x.Item.Measurement != null ? x.Item.Measurement.MeasurementName : null,
                Specification = x.Specification,
                OriginalQuantity = x.OriginalQuantity,
                CurrentQuantity = x.CurrentQuantity,
                UnitPrice = x.UnitPrice,
                CurrentAmount = x.CurrentAmount
            })
            .ToListAsync(cancellationToken);

        var stages = await _dbContext.PrcContractStages.AsNoTracking()
            .Where(x => x.ContractId == id && !x.IsDelete)
            .OrderBy(x => x.StageNo)
            .Select(x => new ContractStageResponse
            {
                Id = x.Id,
                StageNo = x.StageNo,
                PromisedDate = x.PromisedDate,
                Description = x.Description,
                StageValue = x.StageValue,
                ProgressPercent = x.ProgressPercent,
                ProgressUpdatedAt = x.ProgressUpdatedAt
            })
            .ToListAsync(cancellationToken);
        var stageIds = stages.Select(x => x.Id).ToList();
        var stageItems = await _dbContext.PrcContractStageItems.AsNoTracking()
            .Where(x => stageIds.Contains(x.StageId) && !x.IsDelete)
            .Select(x => new
            {
                x.StageId,
                Item = new ContractStageItemResponse
                {
                    Id = x.Id,
                    ContractItemId = x.ContractItemId,
                    PackageItemId = x.ContractItem!.PackageItemId,
                    ItemName = x.ContractItem.Item!.ItemName,
                    Quantity = x.Quantity
                }
            })
            .ToListAsync(cancellationToken);
        foreach (var stage in stages)
            stage.Items = stageItems.Where(x => x.StageId == stage.Id).Select(x => x.Item).OrderBy(x => x.ItemName).ToList();
        response.Stages = stages;

        // Status serah terima dan keterlambatan dihitung, tidak disimpan (BE-PBJ-KP-007; PBJ-DEC-119).
        var tracking = await _stageTracker.TrackAsync([id], cancellationToken);
        foreach (var item in response.Items)
            item.AcceptedQuantity = tracking.AcceptedByContractItem.GetValueOrDefault(item.Id);
        foreach (var stage in response.Stages)
            ContractMonitoringLabels.ApplyTracking(stage, tracking.Stages.GetValueOrDefault(stage.Id));

        response.Terms = await _dbContext.PrcContractTerms.AsNoTracking()
            .Where(x => x.ContractId == id && !x.IsDelete)
            .OrderBy(x => x.TermNo)
            .Select(x => new ContractTermResponse
            {
                Id = x.Id,
                TermNo = x.TermNo,
                PlannedDate = x.PlannedDate,
                Amount = x.Amount,
                ConditionType = x.ConditionType,
                ConditionBastCount = x.ConditionBastCount,
                Status = x.Status,
                ConditionMetAt = x.ConditionMetAt
            })
            .ToListAsync(cancellationToken);
        var today = ProcurementContractStageTracker.Today();
        foreach (var term in response.Terms)
        {
            // Syarat tanggal yang sudah lewat dibaca Syarat terpenuhi walau belum disimpan (BE-PBJ-KP-008; PBJ-DEC-135).
            term.Status = ContractMonitoringLabels.EffectiveTermStatus(term.Status, term.ConditionType, term.PlannedDate, response.Status, today);
            ContractMonitoringLabels.ApplyTermLabels(term);
        }

        response.Issues = await _dbContext.PrcContractIssues.AsNoTracking()
            .Where(x => x.ContractId == id && !x.IsDelete)
            .OrderByDescending(x => x.IssueDate).ThenByDescending(x => x.CreateDateTime)
            .Select(ContractMonitoringLabels.IssueProjection(_dbContext))
            .ToListAsync(cancellationToken);
        foreach (var issue in response.Issues) issue.StatusLabel = ContractMonitoringLabels.IssueStatusLabelOf(issue.Status);

        // Pemeriksaan, BAST, dan NCR kontrak ini (BE-PBJ-KP-008); tidak memuat nilai uang.
        response.Inspections = await _dbContext.PrcInspections.AsNoTracking()
            .Where(x => x.ContractId == id && !x.IsDelete)
            .OrderByDescending(x => x.InspectedAt).ThenByDescending(x => x.InspectionNumber)
            .Select(ProcurementInspectionReadModel.ListProjection(_dbContext))
            .ToListAsync(cancellationToken);
        foreach (var inspection in response.Inspections) ProcurementInspectionReadModel.ApplyLabels(inspection);
        response.Basts = await _dbContext.PrcBasts.AsNoTracking()
            .Where(x => x.ContractId == id && !x.IsDelete)
            .OrderBy(x => x.BastSequence)
            .Select(ProcurementInspectionReadModel.BastSummaryProjection(_dbContext))
            .ToListAsync(cancellationToken);
        foreach (var bast in response.Basts) bast.StatusLabel = ProcurementInspectionReadModel.StatusLabelOf(bast.Status);
        response.NonConformances = await _dbContext.PrcNonConformances.AsNoTracking()
            .Where(x => x.ContractId == id && !x.IsDelete)
            .OrderBy(x => x.NcrNumber)
            .Select(ProcurementInspectionReadModel.NonConformanceProjection())
            .ToListAsync(cancellationToken);
        foreach (var ncr in response.NonConformances) ProcurementInspectionReadModel.ApplyLabels(ncr);

        response.CanViewPrice = canViewPrice;
        if (!canViewPrice)
        {
            response.OriginalValue = null;
            response.CurrentValue = null;
            foreach (var item in response.Items)
            {
                item.UnitPrice = null;
                item.CurrentAmount = null;
            }
            foreach (var stage in response.Stages) stage.StageValue = null;
            foreach (var term in response.Terms) term.Amount = null;
        }

        return response;
    }

    private Task AuditAsync(string action, PrcContract contract, Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, action, "Perubahan kontrak pengadaan.", new
        {
            EntityId = contract.Id,
            contract.Status,
            contract.ContractType,
            ActorUserId = actorUserId
        });

    private static string? Clean(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }

    internal static string FormatRupiah(decimal value) => "Rp " + value.ToString("#,##0.##", IndonesianCulture);

    internal static string FormatQuantity(decimal value) => value.ToString("#,##0.###", IndonesianCulture);

    internal static string FormatDate(DateOnly value) => value.ToString("d MMMM yyyy", IndonesianCulture);

    /// <summary>Barang kontrak untuk validasi jadwal, dikunci menurut barang paket.</summary>
    internal sealed record ContractLine(Guid ContractItemId, string ItemName, decimal Quantity);

    internal sealed record DraftStageItem(Guid PackageItemId, decimal Quantity);

    internal sealed record DraftStage(int StageNo, DateOnly PromisedDate, string? Description, decimal? StageValue, List<DraftStageItem> Items);

    internal sealed record DraftTerm(int TermNo, DateOnly PlannedDate, decimal Amount, string ConditionType, int? ConditionBastCount);
}

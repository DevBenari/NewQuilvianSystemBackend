using System.Globalization;
using System.Linq.Expressions;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;

/// <summary>
/// Pemeriksaan barang/jasa, BAST, NCR awal, dan tampilan baca PO/GR (BE-PBJ-KP-008; PBJ-KP-API 1.0 §Procurement Inspection,
/// §Procurement BAST, <c>purchasing-references</c>; PBJ-KP-VAL 1.0 <c>PBJ-VAL-090</c>, <c>160</c>, <c>171</c>–<c>175</c>,
/// <c>177</c>, <c>178</c>; PBJ-DEC-113, 120, 122, 125, 129, 134, 135).
/// </summary>
/// <remarks>
/// <para><b>Satu simpan</b> (PBJ-DEC-134): pemeriksaan + BAST (bila ada barang/pekerjaan yang diterima) + NCR awal + hitung ulang
/// syarat termin + versi data kontrak, dalam satu <c>SaveChanges</c>. Jenis pemeriksaan mengikuti kontrak
/// (<c>MstProcurementType.IsGoods</c>). Contoh: GR-2027-0877, kursi roda dikirim 10, diterima 8, ditolak 2 + NCR kritis →
/// <c>PMR-000007</c>, <c>BAST-000004</c> (urutan 1), <c>NCR-000003</c>; termin "BAST ke-1" menjadi Syarat terpenuhi.</para>
/// <para><b>Urutan pemeriksaan</b>: cakupan kontrak/tahap (404) → kontrak <c>ACTIVE</c> (409 <c>PBJ-VAL-160</c>) → isian (400) →
/// pemeriksa ≠ pencatat kontrak (403 <c>PBJ-VAL-171</c>) → tahap jasa belum diserahterimakan (422 <c>PBJ-VAL-174</c>) → nomor
/// GR wajib (422 <c>172</c>) dan unik per paket (409 <c>173</c>) → kuantitas ≤ sisa (422 <c>174</c>) → seluruhnya ditolak wajib
/// NCR kritis (422 <c>175</c>). Nomor dokumen dialokasikan sesudah semua pemeriksaan lolos.</para>
/// <para><b>Bentrok bersamaan</b>: dua pemeriksaan pada kontrak yang sama sama-sama menyentuh versi data kontrak, sehingga yang
/// kedua ditolak 409 <c>PBJ-VAL-090</c>; nomor GR ganda yang lolos bersamaan ditahan index unik parsial
/// <c>IX_PrcInspection_GoodsReceiptPerPackage</c> (409 <c>173</c>), urutan BAST ditahan <c>IX_PrcBast_ContractSequence</c>.</para>
/// <para><b>Batal</b> (PBJ-DEC-134): pemeriksaan <c>RECORDED</c> pada kontrak <c>ACTIVE</c>, versi data pemeriksaan cocok, alasan
/// wajib (422 <c>177</c>), seluruh NCR pemeriksaan itu sudah ditutup (409 <c>178</c>). BAST ikut batal dan syarat termin
/// dihitung ulang; data tidak dihapus.</para>
/// <para><b>Syarat termin</b> (PBJ-DEC-135): <c>BAST_COUNT</c> n terpenuhi bila jumlah BAST berlaku ≥ n; <c>DATE</c> terpenuhi
/// bila tanggal rencana ≤ hari ini (WIB). Status <c>NOT_APPLICABLE</c> tidak disentuh. Di luar kejadian pemeriksaan, syarat
/// tanggal dibaca efektif lewat <see cref="ContractMonitoringLabels.EffectiveTermStatus"/>.</para>
/// </remarks>
public sealed class ProcurementInspectionService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Contract";
    private const string ContractNotFoundMessage = "Kontrak tidak ditemukan atau di luar cakupan Anda.";
    private const string InspectionNotFoundMessage = "Pemeriksaan tidak ditemukan atau di luar cakupan Anda.";
    private const string BastNotFoundMessage = "BAST tidak ditemukan atau di luar cakupan Anda.";
    private const string StageNotFoundMessage = "Tahap kontrak tidak ditemukan.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";
    private const string GoodsReceiptPerPackageIndex = "IX_PrcInspection_GoodsReceiptPerPackage";
    private const string KindPurchaseOrder = "PO";
    private const string KindGoodsReceipt = "GR";

    private static readonly CultureInfo IndonesianCulture = CultureInfo.GetCultureInfo("id-ID");

    private static readonly IReadOnlySet<string> ServiceResults = new HashSet<string>(StringComparer.Ordinal)
    {
        ProcurementStatuses.Inspection.ServiceAccepted,
        ProcurementStatuses.Inspection.ServiceAcceptedWithNotes,
        ProcurementStatuses.Inspection.ServiceRejected
    };

    private static readonly IReadOnlySet<string> Severities = new HashSet<string>(StringComparer.Ordinal)
    {
        ProcurementStatuses.NonConformance.SeverityCritical,
        ProcurementStatuses.NonConformance.SeverityMinor
    };

    private static readonly IReadOnlySet<string> FollowUpTypes = new HashSet<string>(StringComparer.Ordinal)
    {
        ProcurementStatuses.NonConformance.FollowUpReturnReplace,
        ProcurementStatuses.NonConformance.FollowUpRepair,
        ProcurementStatuses.NonConformance.FollowUpAcceptWithNote
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementContractService _contractService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly NumberSeriesAllocator _numberAllocator;
    private readonly ProcurementBastDocumentService _documentService;
    private readonly LoggerService _loggerService;

    public ProcurementInspectionService(
        ApplicationDbContext dbContext,
        ProcurementContractService contractService,
        ProcurementDocumentHistoryWriter historyWriter,
        NumberSeriesAllocator numberAllocator,
        ProcurementBastDocumentService documentService,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _contractService = contractService;
        _historyWriter = historyWriter;
        _numberAllocator = numberAllocator;
        _documentService = documentService;
        _loggerService = loggerService;
    }

    // ------------------------------------------------------------------ baca pemeriksaan

    public Task<InspectionFilterMetadataResponse> GetFilterMetadataAsync() =>
        Task.FromResult(new InspectionFilterMetadataResponse
        {
            InspectionTypeOptions = ContractMonitoringLabels.InspectionTypeOptions(),
            StatusOptions = ProcurementInspectionReadModel.StatusOptions(),
            ServiceResultOptions = ProcurementInspectionReadModel.ServiceResultOptions(),
            SeverityOptions = ProcurementInspectionReadModel.SeverityOptions(),
            FollowUpTypeOptions = ProcurementInspectionReadModel.FollowUpTypeOptions()
        });

    /// <summary>
    /// Pemeriksaan Barang/Jasa (menu 9) dan Serah Terima Pengerjaan (menu 8, <c>inspectionType=SERVICE</c>) dalam cakupan unit
    /// pengguna. Periode = tanggal pemeriksaan.
    /// </summary>
    public async Task<PagedResult<InspectionListItem>> GetPagedAsync(
        ClaimsPrincipal user, InspectionQuery request, CancellationToken cancellationToken)
    {
        var (fromDate, toDateExclusive) = ResolveDateRange(request.StartDate, request.EndDate, request.CustomPeriod);
        var query = await ScopedInspectionsAsync(user, cancellationToken);
        if (Upper(request.InspectionType) is { } inspectionType) query = query.Where(x => x.InspectionType == inspectionType);
        if (Upper(request.Status) is { } status) query = query.Where(x => x.Status == status);
        if (request.ContractId.HasValue) query = query.Where(x => x.ContractId == request.ContractId.Value);
        if (fromDate.HasValue) query = query.Where(x => x.InspectedAt >= fromDate.Value);
        if (toDateExclusive.HasValue) query = query.Where(x => x.InspectedAt < toDateExclusive.Value);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x =>
                x.InspectionNumber.ToUpper().Contains(search)
                || (x.GoodsReceiptNumber != null && x.GoodsReceiptNumber.ToUpper().Contains(search))
                || (x.Contract!.ContractNumber != null && x.Contract.ContractNumber.ToUpper().Contains(search))
                || x.Contract.PurchaseOrderNumber.ToUpper().Contains(search)
                || x.Package!.Title.ToUpper().Contains(search)
                || (x.Package.PackageNumber != null && x.Package.PackageNumber.ToUpper().Contains(search))
                || x.Contract.Supplier!.SupplierName.ToUpper().Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(x => x.InspectedAt).ThenByDescending(x => x.InspectionNumber)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(ProcurementInspectionReadModel.ListProjection(_dbContext))
            .ToListAsync(cancellationToken);
        foreach (var item in items) ProcurementInspectionReadModel.ApplyLabels(item);
        return Paged(items, total, request.PageNumber, request.PageSize);
    }

    public async Task<InspectionResponse> GetByIdAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInspectionInScopeAsync(user, id, cancellationToken);
        return await BuildInspectionResponseAsync(id, cancellationToken);
    }

    public async Task<List<DocumentHistoryResponse>> GetHistoryAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInspectionInScopeAsync(user, id, cancellationToken);
        return await _historyWriter.ReadAsync(ProcurementDocumentTypes.Inspection, id, cancellationToken);
    }

    // ------------------------------------------------------------------ baca BAST

    /// <summary>Daftar BAST (menu 9) dalam cakupan unit pengguna. Periode = tanggal BAST.</summary>
    public async Task<PagedResult<BastListItem>> GetBastPagedAsync(
        ClaimsPrincipal user, BastQuery request, CancellationToken cancellationToken)
    {
        var (fromDate, toDateExclusive) = ResolveDateRange(request.StartDate, request.EndDate, request.CustomPeriod);
        var query = await ScopedBastsAsync(user, cancellationToken);
        if (Upper(request.Status) is { } status) query = query.Where(x => x.Status == status);
        if (request.ContractId.HasValue) query = query.Where(x => x.ContractId == request.ContractId.Value);
        if (fromDate.HasValue) query = query.Where(x => x.BastDate >= fromDate.Value);
        if (toDateExclusive.HasValue) query = query.Where(x => x.BastDate < toDateExclusive.Value);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x =>
                x.BastNumber.ToUpper().Contains(search)
                || x.Inspection!.InspectionNumber.ToUpper().Contains(search)
                || (x.Inspection.GoodsReceiptNumber != null && x.Inspection.GoodsReceiptNumber.ToUpper().Contains(search))
                || (x.Contract!.ContractNumber != null && x.Contract.ContractNumber.ToUpper().Contains(search))
                || x.Contract.Package!.Title.ToUpper().Contains(search)
                || (x.Contract.Package.PackageNumber != null && x.Contract.Package.PackageNumber.ToUpper().Contains(search))
                || x.Contract.Supplier!.SupplierName.ToUpper().Contains(search)
                || x.ReceiverName.ToUpper().Contains(search));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(x => x.BastDate).ThenByDescending(x => x.BastNumber)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(x => new BastListItem
            {
                Id = x.Id,
                BastNumber = x.BastNumber,
                BastSequence = x.BastSequence,
                BastDate = x.BastDate,
                ContractId = x.ContractId,
                ContractNumber = x.Contract!.ContractNumber,
                PackageNumber = x.Contract.Package!.PackageNumber,
                PackageTitle = x.Contract.Package.Title,
                SupplierName = x.Contract.Supplier!.SupplierName,
                InspectionId = x.InspectionId,
                InspectionNumber = x.Inspection!.InspectionNumber,
                InspectionType = x.Inspection.InspectionType,
                GoodsReceiptNumber = x.Inspection.GoodsReceiptNumber,
                StageNo = x.Inspection.Stage != null ? (int?)x.Inspection.Stage.StageNo : null,
                AcceptedQuantity = _dbContext.PrcInspectionItems
                    .Where(i => i.InspectionId == x.InspectionId && !i.IsDelete)
                    .Sum(i => i.AcceptedQuantity),
                ReceiverName = x.ReceiverName,
                ReceiverDepartmentName = _dbContext.MstDepartments
                    .Where(d => d.Id == x.ReceiverDepartmentId)
                    .Select(d => d.DepartmentName)
                    .FirstOrDefault(),
                ProcurementOfficerName = x.ProcurementOfficerName,
                Status = x.Status
            })
            .ToListAsync(cancellationToken);
        foreach (var item in items)
        {
            item.InspectionTypeLabel = ContractMonitoringLabels.InspectionTypeLabelOf(item.InspectionType);
            item.StatusLabel = ProcurementInspectionReadModel.StatusLabelOf(item.Status);
        }

        return Paged(items, total, request.PageNumber, request.PageSize);
    }

    public async Task<BastResponse> GetBastByIdAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureBastInScopeAsync(user, id, cancellationToken);
        return await BuildBastResponseAsync(id, cancellationToken);
    }

    /// <summary>
    /// Dokumen BAST PDF untuk ditandatangani penerima, petugas Pengadaan, dan vendor (pola dokumen RFQ <c>BE-PBJ-PS-009</c>).
    /// BAST yang sudah batal tetap dapat diunduh dengan tanda "DIBATALKAN".
    /// </summary>
    public async Task<ProcurementBastDocument> GetBastDocumentAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureBastInScopeAsync(user, id, cancellationToken);
        var bast = await BuildBastResponseAsync(id, cancellationToken);
        return new ProcurementBastDocument(_documentService.Render(bast), $"bast-{bast.BastNumber}.pdf");
    }

    // ------------------------------------------------------------------ tampilan baca PO/GR

    /// <summary>
    /// Tampilan baca PO (menu 7) dan Serah Terima Barang (menu 9) — PBJ-DEC-125. <c>PO</c>: satu baris per kontrak hidup (bukan
    /// <c>REJECTED</c>) beserta nomor PO paketnya, periode = tanggal kontrak dibuat. <c>GR</c>: satu baris per pemeriksaan barang
    /// <c>RECORDED</c> bernomor GR, periode = tanggal pemeriksaan. Pencarian PO/GR di Finance belum tersedia
    /// (<c>PBJ-CAP-014</c>/<c>015</c>), sehingga tautan ke Finance diputuskan frontend.
    /// </summary>
    public async Task<PagedResult<PurchasingReferenceItem>> GetPurchasingReferencesAsync(
        ClaimsPrincipal user, PurchasingReferenceQuery request, CancellationToken cancellationToken)
    {
        var kind = Upper(request.Kind) ?? KindPurchaseOrder;
        if (kind != KindPurchaseOrder && kind != KindGoodsReceipt)
            throw new ProcurementContractBadRequestException("Jenis tampilan harus PO atau GR.");
        var range = ProcurementPeriodFilter.Resolve(request.StartDate, request.EndDate, request.CustomPeriod);
        var contracts = (await _contractService.ScopedAsync(user, cancellationToken))
            .Where(x => x.Status != ProcurementStatuses.Contract.Rejected);
        var search = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim().ToUpper();

        List<PurchasingReferenceItem> items;
        int total;
        if (kind == KindPurchaseOrder)
        {
            var query = contracts.WhereCreatedWithin(range);
            if (search != null)
            {
                query = query.Where(x =>
                    x.PurchaseOrderNumber.ToUpper().Contains(search)
                    || (x.ContractNumber != null && x.ContractNumber.ToUpper().Contains(search))
                    || x.Package!.Title.ToUpper().Contains(search)
                    || (x.Package.PackageNumber != null && x.Package.PackageNumber.ToUpper().Contains(search))
                    || x.Supplier!.SupplierName.ToUpper().Contains(search));
            }

            total = await query.CountAsync(cancellationToken);
            var rows = await query.OrderByDescending(x => x.CreateDateTime).ThenByDescending(x => x.PurchaseOrderNumber)
                .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
                .Select(x => new
                {
                    x.CreateDateTime,
                    Item = new PurchasingReferenceItem
                    {
                        Kind = KindPurchaseOrder,
                        ReferenceNumber = x.PurchaseOrderNumber,
                        ContractId = x.Id,
                        ContractNumber = x.ContractNumber,
                        ContractType = x.ContractType,
                        ContractStatus = x.Status,
                        PackageId = x.PackageId,
                        PackageNumber = x.Package!.PackageNumber,
                        PackageTitle = x.Package.Title,
                        SupplierName = x.Supplier!.SupplierName,
                        PurchaseOrderNumber = x.PurchaseOrderNumber
                    }
                })
                .ToListAsync(cancellationToken);
            foreach (var row in rows) row.Item.ReferenceDate = DateOnly.FromDateTime(AppDateTimeHelper.UtcToLocal(row.CreateDateTime));
            items = rows.Select(x => x.Item).ToList();
        }
        else
        {
            var (fromDate, toDateExclusive) = ResolveDateRange(request.StartDate, request.EndDate, request.CustomPeriod);
            var contractIds = contracts.Select(c => c.Id);
            var query = _dbContext.PrcInspections.AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.Status == ProcurementStatuses.Inspection.Recorded
                            && x.InspectionType == ProcurementStatuses.Inspection.TypeGoods
                            && x.GoodsReceiptNumber != null
                            && contractIds.Contains(x.ContractId));
            if (fromDate.HasValue) query = query.Where(x => x.InspectedAt >= fromDate.Value);
            if (toDateExclusive.HasValue) query = query.Where(x => x.InspectedAt < toDateExclusive.Value);
            if (search != null)
            {
                query = query.Where(x =>
                    x.GoodsReceiptNumber!.ToUpper().Contains(search)
                    || x.InspectionNumber.ToUpper().Contains(search)
                    || x.Contract!.PurchaseOrderNumber.ToUpper().Contains(search)
                    || (x.Contract.ContractNumber != null && x.Contract.ContractNumber.ToUpper().Contains(search))
                    || x.Package!.Title.ToUpper().Contains(search)
                    || (x.Package.PackageNumber != null && x.Package.PackageNumber.ToUpper().Contains(search))
                    || x.Contract.Supplier!.SupplierName.ToUpper().Contains(search));
            }

            total = await query.CountAsync(cancellationToken);
            items = await query.OrderByDescending(x => x.InspectedAt).ThenByDescending(x => x.InspectionNumber)
                .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
                .Select(x => new PurchasingReferenceItem
                {
                    Kind = KindGoodsReceipt,
                    ReferenceNumber = x.GoodsReceiptNumber!,
                    ReferenceDate = x.InspectedAt,
                    ContractId = x.ContractId,
                    ContractNumber = x.Contract!.ContractNumber,
                    ContractType = x.Contract.ContractType,
                    ContractStatus = x.Contract.Status,
                    PackageId = x.PackageId,
                    PackageNumber = x.Package!.PackageNumber,
                    PackageTitle = x.Package.Title,
                    SupplierName = x.Contract.Supplier!.SupplierName,
                    PurchaseOrderNumber = x.Contract.PurchaseOrderNumber,
                    InspectionId = x.Id,
                    InspectionNumber = x.InspectionNumber,
                    BastNumber = _dbContext.PrcBasts
                        .Where(b => b.InspectionId == x.Id && !b.IsDelete)
                        .Select(b => b.BastNumber)
                        .FirstOrDefault(),
                    AcceptedQuantity = _dbContext.PrcInspectionItems
                        .Where(i => i.InspectionId == x.Id && !i.IsDelete)
                        .Sum(i => i.AcceptedQuantity)
                })
                .ToListAsync(cancellationToken);
        }

        foreach (var item in items)
        {
            item.ContractTypeLabel = ProcurementContractService.ContractTypeLabelOf(item.ContractType);
            item.ContractStatusLabel = ProcurementContractService.LabelOf(item.ContractStatus);
        }

        return Paged(items, total, request.PageNumber, request.PageSize);
    }

    // ------------------------------------------------------------------ tulis

    /// <summary>Catat pemeriksaan + BAST (bila ada yang diterima) + NCR awal dalam satu simpan (PBJ-DEC-134).</summary>
    public async Task<InspectionResponse> RecordAsync(
        ClaimsPrincipal user, RecordInspectionRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        var contractId = request.ContractId!.Value;

        // Cakupan (404) → tahap (404) → status kontrak (409).
        if (!await _contractService.IsInScopeAsync(user, contractId, cancellationToken))
            throw new KeyNotFoundException(ContractNotFoundMessage);
        var contract = await _dbContext.PrcContracts.FirstAsync(x => x.Id == contractId && !x.IsDelete, cancellationToken);
        PrcContractStage? stage = null;
        if (request.StageId.HasValue)
        {
            stage = await _dbContext.PrcContractStages.AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == request.StageId.Value && x.ContractId == contractId && !x.IsDelete, cancellationToken)
                    ?? throw new KeyNotFoundException(StageNotFoundMessage);
        }
        if (contract.Status != ProcurementStatuses.Contract.Active)
            throw StatusConflict(contract.Status);

        // Isian (400).
        var isGoods = await IsGoodsAsync(contract.ProcurementTypeCode, cancellationToken);
        var inspectionType = isGoods ? ProcurementStatuses.Inspection.TypeGoods : ProcurementStatuses.Inspection.TypeService;
        if (Upper(request.InspectionType) is { } requestedType && requestedType != inspectionType)
            throw new ProcurementContractBadRequestException(
                $"Kontrak ini pengadaan {(isGoods ? "barang" : "jasa")}; jenis pemeriksaan harus {inspectionType}.");
        var today = ProcurementContractStageTracker.Today();
        var inspectedAt = request.InspectedAt!.Value;
        if (inspectedAt > today)
            throw new ProcurementContractBadRequestException("Tanggal pemeriksaan tidak boleh melewati hari ini.");

        var goodsReceiptNumber = Clean(request.GoodsReceiptNumber);
        var serviceResult = Upper(request.ServiceResult);
        var contractItems = await _dbContext.PrcContractItems.AsNoTracking()
            .Where(x => x.ContractId == contractId && !x.IsDelete)
            .Select(x => new ContractLine(x.Id, x.Item!.ItemName, x.CurrentQuantity))
            .ToDictionaryAsync(x => x.ContractItemId, cancellationToken);
        var lines = isGoods
            ? NormalizeGoodsLines(request, serviceResult, contractItems)
            : NormalizeServiceInput(request, stage, goodsReceiptNumber, serviceResult);
        var hasAccepted = isGoods ? lines.Sum(x => x.Accepted) > 0 : serviceResult != ProcurementStatuses.Inspection.ServiceRejected;
        var bastDraft = hasAccepted ? await NormalizeBastAsync(contractId, request.Bast, inspectedAt, today, cancellationToken) : null;
        var ncrDrafts = NormalizeNonConformances(request.NonConformances, isGoods, lines, contractItems);

        // Aturan bisnis (403/409/422).
        if (contract.RecordedByUserId == actorUserId)
            throw new ProcurementContractForbiddenException("Anda mencatat kontrak ini, sehingga tidak dapat memeriksanya.", "PBJ-VAL-171");
        if (isGoods)
            await EnsureGoodsRulesAsync(contract.PackageId, goodsReceiptNumber, lines, cancellationToken);
        else
            await EnsureStageNotDeliveredAsync(contractId, stage!, cancellationToken);
        if (!hasAccepted && !ncrDrafts.Any(x => x.Severity == ProcurementStatuses.NonConformance.SeverityCritical))
            throw new ProcurementContractValidationException("PBJ-VAL-175", "Pemeriksaan yang seluruhnya ditolak wajib disertai NCR kritis.");

        // Nomor dokumen sesudah semua pemeriksaan lolos.
        var inspectionNumber = await AllocateNumberAsync(
            ProcurementNumberSeries.InspectionSequenceKey, ProcurementNumberSeries.InspectionPrefix, actorUserId, cancellationToken);
        var bastNumber = bastDraft == null
            ? null
            : await AllocateNumberAsync(ProcurementNumberSeries.BastSequenceKey, ProcurementNumberSeries.BastPrefix, actorUserId, cancellationToken);
        var ncrNumbers = new List<string>();
        foreach (var _ in ncrDrafts)
        {
            ncrNumbers.Add(await AllocateNumberAsync(
                ProcurementNumberSeries.NonConformanceSequenceKey, ProcurementNumberSeries.NonConformancePrefix, actorUserId, cancellationToken));
        }

        var now = DateTimeOffset.UtcNow;
        var inspection = new PrcInspection
        {
            InspectionNumber = inspectionNumber,
            ContractId = contractId,
            PackageId = contract.PackageId,
            StageId = stage?.Id,
            InspectionType = inspectionType,
            GoodsReceiptNumber = isGoods ? goodsReceiptNumber : null,
            ServiceResult = isGoods ? null : serviceResult,
            InspectedAt = inspectedAt,
            InspectorUserId = actorUserId,
            Notes = Clean(request.Notes),
            Status = ProcurementStatuses.Inspection.Recorded,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        };
        inspection.Items = lines.Select(line => new PrcInspectionItem
        {
            InspectionId = inspection.Id,
            ContractItemId = line.ContractItemId,
            ReceivedQuantity = line.Received,
            AcceptedQuantity = line.Accepted,
            RejectedQuantity = line.Rejected,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        }).ToList();
        _dbContext.PrcInspections.Add(inspection);

        if (bastDraft != null)
        {
            // Urutan BAST per kontrak termasuk BAST batal, agar urutan lama tidak dipakai ulang; dijaga IX_PrcBast_ContractSequence.
            var lastSequence = await _dbContext.PrcBasts.AsNoTracking()
                .Where(x => x.ContractId == contractId && !x.IsDelete)
                .MaxAsync(x => (int?)x.BastSequence, cancellationToken) ?? 0;
            _dbContext.PrcBasts.Add(new PrcBast
            {
                InspectionId = inspection.Id,
                ContractId = contractId,
                BastNumber = bastNumber!,
                BastSequence = lastSequence + 1,
                BastDate = bastDraft.BastDate,
                ReceiverName = bastDraft.ReceiverName,
                ReceiverDepartmentId = bastDraft.ReceiverDepartmentId,
                ProcurementOfficerName = bastDraft.ProcurementOfficerName,
                Status = ProcurementStatuses.Inspection.Recorded,
                CreateBy = actorUserId,
                CreateDateTime = now.UtcDateTime
            });
        }

        var nonConformances = ncrDrafts.Select((draft, index) => new PrcNonConformance
        {
            NcrNumber = ncrNumbers[index],
            ContractId = contractId,
            InspectionId = inspection.Id,
            ContractItemId = draft.ContractItemId,
            Severity = draft.Severity,
            Description = draft.Description,
            Quantity = draft.Quantity,
            FollowUpType = draft.FollowUpType,
            Status = ProcurementStatuses.NonConformance.Open,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        }).ToList();
        _dbContext.PrcNonConformances.AddRange(nonConformances);

        var validBastCount = await ValidBasts(contractId).CountAsync(cancellationToken) + (bastDraft != null ? 1 : 0);
        var termChanges = await RecalculateTermsAsync(contractId, validBastCount, actorUserId, now, cancellationToken);
        Touch(contract, actorUserId, now);

        _historyWriter.Record(
            ProcurementDocumentTypes.Inspection, inspection.Id, inspectionNumber, ProcurementDocumentHistoryActions.Inspect,
            null, ProcurementStatuses.Inspection.Recorded, inspection.Notes,
            new
            {
                contract.ContractNumber,
                inspectionType,
                goodsReceiptNumber = inspection.GoodsReceiptNumber,
                serviceResult = inspection.ServiceResult,
                stageNo = stage?.StageNo,
                items = lines.Select(x => new { x.ContractItemId, x.Received, x.Accepted, x.Rejected }),
                bastNumber,
                nonConformanceNumbers = ncrNumbers,
                termChanges
            },
            actorUserId, now);
        foreach (var ncr in nonConformances)
        {
            _historyWriter.Record(
                ProcurementDocumentTypes.NonConformance, ncr.Id, ncr.NcrNumber, ProcurementDocumentHistoryActions.NonConformanceOpen,
                null, ProcurementStatuses.NonConformance.Open, null,
                new { inspectionNumber, ncr.ContractItemId, ncr.Severity, ncr.Quantity, ncr.FollowUpType },
                actorUserId, now);
        }

        await SaveAsync(contract.PackageId, goodsReceiptNumber, cancellationToken);

        await AuditAsync("ProcurementInspection.Record", inspection, actorUserId, new
        {
            inspection.InspectionNumber,
            BastNumber = bastNumber,
            NonConformanceCount = nonConformances.Count,
            TermChangeCount = termChanges.Count
        });
        return await BuildInspectionResponseAsync(inspection.Id, cancellationToken);
    }

    /// <summary>
    /// Batalkan pemeriksaan beserta BAST-nya (PBJ-DEC-134). Urutan: cakupan (404) → pemeriksaan <c>RECORDED</c> dan kontrak
    /// <c>ACTIVE</c> (409 <c>PBJ-VAL-160</c>) → versi data (409 <c>090</c>) → alasan (422 <c>177</c>) → NCR terbuka (409 <c>178</c>).
    /// </summary>
    public async Task<InspectionResponse> CancelAsync(
        ClaimsPrincipal user, Guid id, CancelInspectionRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInspectionInScopeAsync(user, id, cancellationToken);
        var inspection = await _dbContext.PrcInspections.FirstAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
        if (inspection.Status != ProcurementStatuses.Inspection.Recorded)
            throw new ProcurementContractConflictException(
                "PBJ-VAL-160",
                $"Tindakan ini tidak dapat dilakukan pada pemeriksaan berstatus {ProcurementInspectionReadModel.StatusLabelOf(inspection.Status)}.");
        var contract = await _dbContext.PrcContracts.FirstAsync(x => x.Id == inspection.ContractId && !x.IsDelete, cancellationToken);
        if (contract.Status != ProcurementStatuses.Contract.Active)
            throw StatusConflict(contract.Status);
        if (inspection.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        var reason = Clean(request.Reason)
                     ?? throw new ProcurementContractValidationException("PBJ-VAL-177", "Tuliskan alasannya.");
        var openNcrNumber = await _dbContext.PrcNonConformances.AsNoTracking()
            .Where(x => x.InspectionId == id && !x.IsDelete && x.Status == ProcurementStatuses.NonConformance.Open)
            .OrderBy(x => x.NcrNumber)
            .Select(x => x.NcrNumber)
            .FirstOrDefaultAsync(cancellationToken);
        if (openNcrNumber != null)
            throw new ProcurementContractConflictException("PBJ-VAL-178", $"Tutup NCR {openNcrNumber} lebih dulu.");

        var now = DateTimeOffset.UtcNow;
        inspection.Status = ProcurementStatuses.Inspection.Cancelled;
        inspection.CancelReason = reason;
        inspection.IsCancel = true;
        inspection.CancelDateTime = now.UtcDateTime;
        inspection.CancelBy = actorUserId;
        inspection.RowVersion = Guid.NewGuid();
        inspection.UpdateBy = actorUserId;
        inspection.UpdateDateTime = now.UtcDateTime;

        var bast = await _dbContext.PrcBasts.FirstOrDefaultAsync(
            x => x.InspectionId == id && !x.IsDelete && x.Status == ProcurementStatuses.Inspection.Recorded, cancellationToken);
        if (bast != null)
        {
            bast.Status = ProcurementStatuses.Inspection.Cancelled;
            bast.IsCancel = true;
            bast.CancelDateTime = now.UtcDateTime;
            bast.CancelBy = actorUserId;
            bast.UpdateBy = actorUserId;
            bast.UpdateDateTime = now.UtcDateTime;
        }

        var validBastCount = await ValidBasts(contract.Id).Where(x => x.InspectionId != id).CountAsync(cancellationToken);
        var termChanges = await RecalculateTermsAsync(contract.Id, validBastCount, actorUserId, now, cancellationToken);
        Touch(contract, actorUserId, now);
        _historyWriter.Record(
            ProcurementDocumentTypes.Inspection, inspection.Id, inspection.InspectionNumber, ProcurementDocumentHistoryActions.Cancel,
            ProcurementStatuses.Inspection.Recorded, ProcurementStatuses.Inspection.Cancelled, reason,
            new { contract.ContractNumber, bastNumber = bast?.BastNumber, termChanges },
            actorUserId, now);
        await SaveAsync(null, null, cancellationToken);

        await AuditAsync("ProcurementInspection.Cancel", inspection, actorUserId, new
        {
            inspection.InspectionNumber,
            BastNumber = bast?.BastNumber,
            TermChangeCount = termChanges.Count
        });
        return await BuildInspectionResponseAsync(id, cancellationToken);
    }

    // ------------------------------------------------------------------ isian

    /// <summary>Barang: minimal satu barang kontrak, tidak ganda, dikirim = diterima + ditolak; tanpa hasil jasa.</summary>
    private static List<InspectionLine> NormalizeGoodsLines(
        RecordInspectionRequest request, string? serviceResult, IReadOnlyDictionary<Guid, ContractLine> contractItems)
    {
        if (serviceResult != null)
            throw new ProcurementContractBadRequestException("Hasil pekerjaan hanya diisi untuk pemeriksaan jasa.");
        if (request.Items.Count == 0)
            throw new ProcurementContractBadRequestException("Isi minimal satu barang yang diperiksa.");

        var lines = new List<InspectionLine>();
        foreach (var item in request.Items)
        {
            if (!contractItems.TryGetValue(item.ContractItemId!.Value, out var contractItem))
                throw new ProcurementContractBadRequestException("Barang yang diperiksa tidak termasuk kontrak ini.");
            if (lines.Any(x => x.ContractItemId == contractItem.ContractItemId))
                throw new ProcurementContractBadRequestException($"{contractItem.ItemName} tercantum lebih dari sekali.");
            var received = item.ReceivedQuantity!.Value;
            var accepted = item.AcceptedQuantity!.Value;
            var rejected = item.RejectedQuantity!.Value;
            if (accepted + rejected != received)
                throw new ProcurementContractBadRequestException(
                    $"{contractItem.ItemName}: diterima {FormatQuantity(accepted)} + ditolak {FormatQuantity(rejected)} harus sama dengan dikirim {FormatQuantity(received)}.");
            lines.Add(new InspectionLine(contractItem.ContractItemId, contractItem.ItemName, contractItem.Quantity, received, accepted, rejected));
        }

        return lines;
    }

    /// <summary>Jasa: tahap dan hasil wajib, tanpa nomor GR dan tanpa daftar barang.</summary>
    private static List<InspectionLine> NormalizeServiceInput(
        RecordInspectionRequest request, PrcContractStage? stage, string? goodsReceiptNumber, string? serviceResult)
    {
        if (stage == null)
            throw new ProcurementContractBadRequestException("Pilih tahap pekerjaan yang diperiksa.");
        if (goodsReceiptNumber != null)
            throw new ProcurementContractBadRequestException("Nomor GR hanya diisi untuk pemeriksaan barang.");
        if (request.Items.Count > 0)
            throw new ProcurementContractBadRequestException("Pemeriksaan jasa tidak memuat daftar barang.");
        if (serviceResult == null || !ServiceResults.Contains(serviceResult))
            throw new ProcurementContractBadRequestException(
                "Pilih hasil pekerjaan: ACCEPTED, ACCEPTED_WITH_NOTES, atau REJECTED.");
        return new List<InspectionLine>();
    }

    /// <summary>BAST: tanggal di antara tanggal pemeriksaan dan hari ini; penerima dari salah satu unit kontrak (PBJ-DEC-122).</summary>
    private async Task<BastDraft> NormalizeBastAsync(
        Guid contractId, InspectionBastRequest? request, DateOnly inspectedAt, DateOnly today, CancellationToken cancellationToken)
    {
        if (request == null)
            throw new ProcurementContractBadRequestException("Isi data BAST untuk barang atau pekerjaan yang diterima.");
        var bastDate = request.BastDate!.Value;
        if (bastDate < inspectedAt)
            throw new ProcurementContractBadRequestException("Tanggal BAST tidak boleh sebelum tanggal pemeriksaan.");
        if (bastDate > today)
            throw new ProcurementContractBadRequestException("Tanggal BAST tidak boleh melewati hari ini.");
        var receiverName = Clean(request.ReceiverName)
                           ?? throw new ProcurementContractBadRequestException("Isi nama penerima.");
        var officerName = Clean(request.ProcurementOfficerName)
                          ?? throw new ProcurementContractBadRequestException("Isi nama petugas Pengadaan.");
        var departmentId = request.ReceiverDepartmentId!.Value;
        var isContractUnit = await _dbContext.PrcContractUnits.AsNoTracking()
            .AnyAsync(x => x.ContractId == contractId && !x.IsDelete && x.DepartmentId == departmentId, cancellationToken);
        if (!isContractUnit)
            throw new ProcurementContractBadRequestException("Unit penerima harus salah satu unit kontrak.");
        return new BastDraft(bastDate, receiverName, departmentId, officerName);
    }

    /// <summary>NCR awal: tingkat, tindak lanjut, dan uraian wajib; barang (bila diisi) harus barang yang diperiksa.</summary>
    private static List<NonConformanceDraft> NormalizeNonConformances(
        IReadOnlyCollection<InspectionNonConformanceRequest> requests, bool isGoods,
        IReadOnlyCollection<InspectionLine> lines, IReadOnlyDictionary<Guid, ContractLine> contractItems)
    {
        var drafts = new List<NonConformanceDraft>();
        foreach (var request in requests)
        {
            var severity = Upper(request.Severity);
            if (severity == null || !Severities.Contains(severity))
                throw new ProcurementContractBadRequestException("Tingkat NCR harus CRITICAL atau MINOR.");
            var followUpType = Upper(request.FollowUpType);
            if (followUpType == null || !FollowUpTypes.Contains(followUpType))
                throw new ProcurementContractBadRequestException("Tindak lanjut NCR harus RETURN_REPLACE, REPAIR, atau ACCEPT_WITH_NOTE.");
            var description = Clean(request.Description)
                              ?? throw new ProcurementContractBadRequestException("Isi uraian ketidaksesuaian.");
            if (request.ContractItemId is { } contractItemId)
            {
                var known = isGoods ? lines.Any(x => x.ContractItemId == contractItemId) : contractItems.ContainsKey(contractItemId);
                if (!known)
                    throw new ProcurementContractBadRequestException(
                        isGoods ? "Barang pada NCR harus salah satu barang yang diperiksa." : "Barang pada NCR tidak termasuk kontrak ini.");
            }

            drafts.Add(new NonConformanceDraft(request.ContractItemId, severity, description, request.Quantity, followUpType));
        }

        return drafts;
    }

    // ------------------------------------------------------------------ aturan bisnis

    /// <summary>Nomor GR wajib (422 <c>PBJ-VAL-172</c>) dan unik per paket (409 <c>173</c>); kuantitas ≤ sisa (422 <c>174</c>).</summary>
    private async Task EnsureGoodsRulesAsync(
        Guid packageId, string? goodsReceiptNumber, IReadOnlyCollection<InspectionLine> lines, CancellationToken cancellationToken)
    {
        if (goodsReceiptNumber == null)
            throw new ProcurementContractValidationException("PBJ-VAL-172", "Isi nomor GR BLM untuk pemeriksaan barang.");
        var usedBy = await FindGoodsReceiptOwnerAsync(packageId, goodsReceiptNumber, cancellationToken);
        if (usedBy != null) throw GoodsReceiptConflict(goodsReceiptNumber, usedBy);

        var itemIds = lines.Select(x => x.ContractItemId).ToList();
        var acceptedSoFar = await _dbContext.PrcInspectionItems.AsNoTracking()
            .Where(x => itemIds.Contains(x.ContractItemId) && !x.IsDelete
                        && x.Inspection!.Status == ProcurementStatuses.Inspection.Recorded && !x.Inspection.IsDelete)
            .GroupBy(x => x.ContractItemId)
            .Select(g => new { ContractItemId = g.Key, Accepted = g.Sum(x => x.AcceptedQuantity) })
            .ToDictionaryAsync(x => x.ContractItemId, x => x.Accepted, cancellationToken);
        foreach (var line in lines)
        {
            var already = acceptedSoFar.GetValueOrDefault(line.ContractItemId);
            if (already + line.Accepted > line.ContractQuantity)
                throw new ProcurementContractValidationException(
                    "PBJ-VAL-174", $"{line.ItemName}: sisa yang belum diterima {FormatQuantity(Math.Max(0m, line.ContractQuantity - already))}.");
        }
    }

    /// <summary>Tahap jasa yang sudah punya BAST berlaku tidak diperiksa lagi (422 <c>PBJ-VAL-174</c>, padanan "sisa" untuk jasa).</summary>
    private async Task EnsureStageNotDeliveredAsync(Guid contractId, PrcContractStage stage, CancellationToken cancellationToken)
    {
        var deliveredBy = await ValidBasts(contractId)
            .Where(x => x.Inspection!.StageId == stage.Id)
            .OrderBy(x => x.BastSequence)
            .Select(x => x.BastNumber)
            .FirstOrDefaultAsync(cancellationToken);
        if (deliveredBy != null)
            throw new ProcurementContractValidationException(
                "PBJ-VAL-174", $"Tahap {stage.StageNo} sudah diserahterimakan lewat {deliveredBy}.");
    }

    private Task<string?> FindGoodsReceiptOwnerAsync(Guid packageId, string goodsReceiptNumber, CancellationToken cancellationToken) =>
        _dbContext.PrcInspections.AsNoTracking()
            .Where(x => x.PackageId == packageId && !x.IsDelete
                        && x.Status == ProcurementStatuses.Inspection.Recorded
                        && x.GoodsReceiptNumber == goodsReceiptNumber)
            .Select(x => (string?)x.InspectionNumber)
            .FirstOrDefaultAsync(cancellationToken);

    private static ProcurementContractConflictException GoodsReceiptConflict(string goodsReceiptNumber, string inspectionNumber) =>
        new("PBJ-VAL-173", $"Nomor GR {goodsReceiptNumber} sudah dipakai pemeriksaan {inspectionNumber}.");

    // ------------------------------------------------------------------ syarat termin

    /// <summary>
    /// Hitung ulang syarat termin kontrak (PBJ-DEC-135): <c>BAST_COUNT</c> n terpenuhi bila BAST berlaku ≥ n; <c>DATE</c> terpenuhi
    /// bila tanggal rencana ≤ hari ini (WIB). Termin yang berubah dilacak dan dikembalikan untuk cuplikan riwayat.
    /// </summary>
    private async Task<List<TermChange>> RecalculateTermsAsync(
        Guid contractId, int validBastCount, Guid actorUserId, DateTimeOffset now, CancellationToken cancellationToken)
    {
        var today = ProcurementContractStageTracker.Today();
        var terms = await _dbContext.PrcContractTerms
            .Where(x => x.ContractId == contractId && !x.IsDelete && x.Status != ProcurementStatuses.ContractTerm.NotApplicable)
            .ToListAsync(cancellationToken);
        var changes = new List<TermChange>();
        foreach (var term in terms.OrderBy(x => x.TermNo))
        {
            var met = term.ConditionType == ProcurementStatuses.ContractTerm.ConditionBastCount
                ? term.ConditionBastCount.HasValue && validBastCount >= term.ConditionBastCount.Value
                : term.PlannedDate <= today;
            var target = met ? ProcurementStatuses.ContractTerm.ConditionMet : ProcurementStatuses.ContractTerm.Planned;
            if (term.Status == target) continue;

            changes.Add(new TermChange(term.TermNo, term.Status, target));
            term.Status = target;
            term.ConditionMetAt = met ? now : null;
            term.UpdateBy = actorUserId;
            term.UpdateDateTime = now.UtcDateTime;
        }

        return changes;
    }

    /// <summary>BAST berlaku = BAST dan pemeriksaannya sama-sama <c>RECORDED</c> (sama dengan <see cref="ProcurementContractStageTracker"/>).</summary>
    private IQueryable<PrcBast> ValidBasts(Guid contractId) =>
        _dbContext.PrcBasts.AsNoTracking()
            .Where(x => x.ContractId == contractId && !x.IsDelete
                        && x.Status == ProcurementStatuses.Inspection.Recorded
                        && x.Inspection!.Status == ProcurementStatuses.Inspection.Recorded
                        && !x.Inspection.IsDelete);

    // ------------------------------------------------------------------ susun respons

    private async Task<InspectionResponse> BuildInspectionResponseAsync(Guid id, CancellationToken cancellationToken)
    {
        var response = await _dbContext.PrcInspections.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new InspectionResponse
            {
                Id = x.Id,
                InspectionNumber = x.InspectionNumber,
                ContractId = x.ContractId,
                ContractNumber = x.Contract!.ContractNumber,
                ContractType = x.Contract.ContractType,
                ContractStatus = x.Contract.Status,
                PackageId = x.PackageId,
                PackageNumber = x.Package!.PackageNumber,
                PackageTitle = x.Package.Title,
                SupplierName = x.Contract.Supplier!.SupplierName,
                PurchaseOrderNumber = x.Contract.PurchaseOrderNumber,
                StageId = x.StageId,
                StageNo = x.Stage != null ? (int?)x.Stage.StageNo : null,
                StageDescription = x.Stage != null ? x.Stage.Description : null,
                StagePromisedDate = x.Stage != null ? (DateOnly?)x.Stage.PromisedDate : null,
                InspectionType = x.InspectionType,
                GoodsReceiptNumber = x.GoodsReceiptNumber,
                ServiceResult = x.ServiceResult,
                InspectedAt = x.InspectedAt,
                InspectorUserId = x.InspectorUserId,
                InspectorName = _dbContext.Users.Where(u => u.Id == x.InspectorUserId).Select(u => u.DisplayName).FirstOrDefault(),
                Notes = x.Notes,
                Status = x.Status,
                CancelReason = x.CancelReason,
                RowVersion = x.RowVersion,
                CreateDateTime = x.CreateDateTime,
                UpdateDateTime = x.UpdateDateTime
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException(InspectionNotFoundMessage);
        response.ContractTypeLabel = ProcurementContractService.ContractTypeLabelOf(response.ContractType);
        response.ContractStatusLabel = ProcurementContractService.LabelOf(response.ContractStatus);
        response.InspectionTypeLabel = ContractMonitoringLabels.InspectionTypeLabelOf(response.InspectionType);
        response.ServiceResultLabel = ProcurementInspectionReadModel.ServiceResultLabelOf(response.ServiceResult);
        response.StatusLabel = ProcurementInspectionReadModel.StatusLabelOf(response.Status);

        response.Items = await _dbContext.PrcInspectionItems.AsNoTracking()
            .Where(x => x.InspectionId == id && !x.IsDelete)
            .OrderBy(x => x.ContractItem!.PackageItem!.LineNo)
            .Select(x => new InspectionItemResponse
            {
                Id = x.Id,
                ContractItemId = x.ContractItemId,
                ItemName = x.ContractItem!.Item!.ItemName,
                MeasurementName = x.ContractItem.Item.Measurement != null ? x.ContractItem.Item.Measurement.MeasurementName : null,
                ContractQuantity = x.ContractItem.CurrentQuantity,
                ReceivedQuantity = x.ReceivedQuantity,
                AcceptedQuantity = x.AcceptedQuantity,
                RejectedQuantity = x.RejectedQuantity
            })
            .ToListAsync(cancellationToken);

        response.Bast = await _dbContext.PrcBasts.AsNoTracking()
            .Where(x => x.InspectionId == id && !x.IsDelete)
            .Select(ProcurementInspectionReadModel.BastSummaryProjection(_dbContext))
            .FirstOrDefaultAsync(cancellationToken);
        if (response.Bast != null) response.Bast.StatusLabel = ProcurementInspectionReadModel.StatusLabelOf(response.Bast.Status);

        response.NonConformances = await _dbContext.PrcNonConformances.AsNoTracking()
            .Where(x => x.InspectionId == id && !x.IsDelete)
            .OrderBy(x => x.NcrNumber)
            .Select(ProcurementInspectionReadModel.NonConformanceProjection())
            .ToListAsync(cancellationToken);
        foreach (var ncr in response.NonConformances) ProcurementInspectionReadModel.ApplyLabels(ncr);
        return response;
    }

    private async Task<BastResponse> BuildBastResponseAsync(Guid id, CancellationToken cancellationToken)
    {
        var response = await _dbContext.PrcBasts.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new BastResponse
            {
                Id = x.Id,
                BastNumber = x.BastNumber,
                BastSequence = x.BastSequence,
                BastDate = x.BastDate,
                Status = x.Status,
                ContractId = x.ContractId,
                ContractNumber = x.Contract!.ContractNumber,
                ContractType = x.Contract.ContractType,
                DocumentNumber = x.Contract.DocumentNumber,
                PackageNumber = x.Contract.Package!.PackageNumber,
                PackageTitle = x.Contract.Package.Title,
                SupplierName = x.Contract.Supplier!.SupplierName,
                PurchaseOrderNumber = x.Contract.PurchaseOrderNumber,
                VendorSignatoryName = x.Contract.VendorSignatoryName,
                VendorSignatoryPosition = x.Contract.VendorSignatoryPosition,
                InspectionId = x.InspectionId,
                InspectionNumber = x.Inspection!.InspectionNumber,
                InspectionType = x.Inspection.InspectionType,
                GoodsReceiptNumber = x.Inspection.GoodsReceiptNumber,
                ServiceResult = x.Inspection.ServiceResult,
                InspectedAt = x.Inspection.InspectedAt,
                InspectorName = _dbContext.Users
                    .Where(u => u.Id == x.Inspection.InspectorUserId)
                    .Select(u => u.DisplayName)
                    .FirstOrDefault(),
                StageNo = x.Inspection.Stage != null ? (int?)x.Inspection.Stage.StageNo : null,
                StageDescription = x.Inspection.Stage != null ? x.Inspection.Stage.Description : null,
                ReceiverName = x.ReceiverName,
                ReceiverDepartmentId = x.ReceiverDepartmentId,
                ReceiverDepartmentName = _dbContext.MstDepartments
                    .Where(d => d.Id == x.ReceiverDepartmentId)
                    .Select(d => d.DepartmentName)
                    .FirstOrDefault(),
                ProcurementOfficerName = x.ProcurementOfficerName
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException(BastNotFoundMessage);
        response.StatusLabel = ProcurementInspectionReadModel.StatusLabelOf(response.Status);
        response.ContractTypeLabel = ProcurementContractService.ContractTypeLabelOf(response.ContractType);
        response.InspectionTypeLabel = ContractMonitoringLabels.InspectionTypeLabelOf(response.InspectionType);
        response.ServiceResultLabel = ProcurementInspectionReadModel.ServiceResultLabelOf(response.ServiceResult);

        response.Items = await _dbContext.PrcInspectionItems.AsNoTracking()
            .Where(x => x.InspectionId == response.InspectionId && !x.IsDelete && x.AcceptedQuantity > 0)
            .OrderBy(x => x.ContractItem!.PackageItem!.LineNo)
            .Select(x => new BastItemResponse
            {
                ContractItemId = x.ContractItemId,
                ItemName = x.ContractItem!.Item!.ItemName,
                MeasurementName = x.ContractItem.Item.Measurement != null ? x.ContractItem.Item.Measurement.MeasurementName : null,
                AcceptedQuantity = x.AcceptedQuantity
            })
            .ToListAsync(cancellationToken);
        return response;
    }

    // ------------------------------------------------------------------ bantu

    /// <summary>Pemeriksaan yang tidak dihapus pada kontrak dalam cakupan unit pengguna (cakupan pemeriksaan = cakupan kontrak).</summary>
    private async Task<IQueryable<PrcInspection>> ScopedInspectionsAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var contractIds = (await _contractService.ScopedAsync(user, cancellationToken)).Select(c => c.Id);
        return _dbContext.PrcInspections.AsNoTracking().Where(x => !x.IsDelete && contractIds.Contains(x.ContractId));
    }

    private async Task<IQueryable<PrcBast>> ScopedBastsAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var contractIds = (await _contractService.ScopedAsync(user, cancellationToken)).Select(c => c.Id);
        return _dbContext.PrcBasts.AsNoTracking().Where(x => !x.IsDelete && contractIds.Contains(x.ContractId));
    }

    private async Task EnsureInspectionInScopeAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        if (!await (await ScopedInspectionsAsync(user, cancellationToken)).AnyAsync(x => x.Id == id, cancellationToken))
            throw new KeyNotFoundException(InspectionNotFoundMessage);
    }

    private async Task EnsureBastInScopeAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        if (!await (await ScopedBastsAsync(user, cancellationToken)).AnyAsync(x => x.Id == id, cancellationToken))
            throw new KeyNotFoundException(BastNotFoundMessage);
    }

    /// <summary>Jenis pengadaan barang atau jasa (<c>MstProcurementType.IsGoods</c>); jenis yang tidak dikenal dianggap barang.</summary>
    private async Task<bool> IsGoodsAsync(string procurementTypeCode, CancellationToken cancellationToken) =>
        await _dbContext.MstProcurementTypes.AsNoTracking()
            .Where(x => x.TypeCode == procurementTypeCode && !x.IsDelete)
            .Select(x => (bool?)x.IsGoods)
            .FirstOrDefaultAsync(cancellationToken) ?? true;

    /// <summary>Deret <c>PBJ_INSPECTION</c>/<c>PMR</c>, <c>PBJ_BAST</c>/<c>BAST</c>, <c>PBJ_NCR</c>/<c>NCR</c> (arsitektur bagian 9).</summary>
    private async Task<string> AllocateNumberAsync(string sequenceKey, string prefix, Guid actorUserId, CancellationToken cancellationToken)
    {
        try
        {
            return await _numberAllocator.AllocateAsync(
                new NumberAllocationRequest(
                    SequenceKey: sequenceKey,
                    Prefix: prefix,
                    ResetPolicy: ProcurementNumberSeries.ResetPolicy,
                    SequenceDigits: ProcurementNumberSeries.SequenceDigits,
                    ActorUserId: actorUserId,
                    Instant: DateTimeOffset.UtcNow),
                cancellationToken);
        }
        catch (NumberSeriesAllocationException)
        {
            throw new ProcurementContractConflictException("PBJ-VAL-160", "Nomor dokumen pemeriksaan gagal dibuat. Silakan coba lagi.");
        }
    }

    /// <summary>
    /// Simpan dengan pemetaan bentrok: versi data kontrak berubah → 409 <c>PBJ-VAL-090</c>; nomor GR ganda yang lolos bersamaan →
    /// 409 <c>PBJ-VAL-173</c>; index unik lain (urutan BAST) → 409 <c>PBJ-VAL-090</c>.
    /// </summary>
    private async Task SaveAsync(Guid? packageId, string? goodsReceiptNumber, CancellationToken cancellationToken)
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
            if (packageId.HasValue && goodsReceiptNumber != null && postgres.ConstraintName == GoodsReceiptPerPackageIndex)
            {
                var usedBy = await FindGoodsReceiptOwnerAsync(packageId.Value, goodsReceiptNumber, cancellationToken);
                if (usedBy != null) throw GoodsReceiptConflict(goodsReceiptNumber, usedBy);
            }

            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        }
    }

    private static ProcurementContractConflictException StatusConflict(string status) =>
        new("PBJ-VAL-160", $"Tindakan ini tidak dapat dilakukan pada status {ProcurementContractService.LabelOf(status)}.");

    private static void Touch(PrcContract contract, Guid actorUserId, DateTimeOffset now)
    {
        contract.RowVersion = Guid.NewGuid();
        contract.UpdateBy = actorUserId;
        contract.UpdateDateTime = now.UtcDateTime;
    }

    /// <summary>Jejak audit tanpa nilai uang (pemeriksaan memang tidak memuat nilai).</summary>
    private Task AuditAsync(string action, PrcInspection inspection, Guid actorUserId, object detail) =>
        _loggerService.AuditAsync(LogCategory, action, "Pemeriksaan pengadaan.", new
        {
            EntityId = inspection.Id,
            inspection.ContractId,
            inspection.InspectionType,
            inspection.Status,
            Detail = detail,
            ActorUserId = actorUserId
        });

    /// <summary>Rentang tanggal (WIB) dari saringan periode; batas akhir eksklusif.</summary>
    private static (DateOnly? From, DateOnly? ToExclusive) ResolveDateRange(DateOnly? startDate, DateOnly? endDate, string? customPeriod)
    {
        var range = ProcurementPeriodFilter.Resolve(startDate, endDate, customPeriod);
        DateOnly? from = range.FromUtc.HasValue ? DateOnly.FromDateTime(AppDateTimeHelper.UtcToLocal(range.FromUtc.Value)) : null;
        DateOnly? to = range.ToExclusiveUtc.HasValue ? DateOnly.FromDateTime(AppDateTimeHelper.UtcToLocal(range.ToExclusiveUtc.Value)) : null;
        return (from, to);
    }

    private static PagedResult<T> Paged<T>(List<T> items, int total, int pageNumber, int pageSize) => new()
    {
        PageNumber = pageNumber,
        PageSize = pageSize,
        TotalData = total,
        TotalPage = pageSize <= 0 ? 0 : (int)Math.Ceiling(total / (double)pageSize),
        Items = items
    };

    private static string? Clean(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }

    private static string? Upper(string? value) => Clean(value)?.ToUpperInvariant();

    private static string FormatQuantity(decimal value) => value.ToString("#,##0.###", IndonesianCulture);

    private sealed record ContractLine(Guid ContractItemId, string ItemName, decimal Quantity);

    private sealed record InspectionLine(
        Guid ContractItemId, string ItemName, decimal ContractQuantity, decimal Received, decimal Accepted, decimal Rejected);

    private sealed record BastDraft(DateOnly BastDate, string ReceiverName, Guid ReceiverDepartmentId, string ProcurementOfficerName);

    private sealed record NonConformanceDraft(
        Guid? ContractItemId, string Severity, string Description, decimal? Quantity, string FollowUpType);

    private sealed record TermChange(int TermNo, string FromStatus, string ToStatus);
}

/// <summary>Berkas PDF BAST beserta nama unduhannya.</summary>
public sealed record ProcurementBastDocument(byte[] Content, string FileName);

/// <summary>
/// Label dan proyeksi pemeriksaan, BAST, dan NCR yang dipakai bersama detail pemeriksaan dan detail kontrak (BE-PBJ-KP-008).
/// </summary>
public static class ProcurementInspectionReadModel
{
    private static readonly IReadOnlyDictionary<string, string> StatusLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.Inspection.Recorded] = "Tercatat",
        [ProcurementStatuses.Inspection.Cancelled] = "Dibatalkan"
    };

    private static readonly IReadOnlyDictionary<string, string> ServiceResultLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.Inspection.ServiceAccepted] = "Diterima",
        [ProcurementStatuses.Inspection.ServiceAcceptedWithNotes] = "Diterima dengan catatan",
        [ProcurementStatuses.Inspection.ServiceRejected] = "Ditolak"
    };

    private static readonly IReadOnlyDictionary<string, string> SeverityLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.NonConformance.SeverityCritical] = "Kritis",
        [ProcurementStatuses.NonConformance.SeverityMinor] = "Minor"
    };

    private static readonly IReadOnlyDictionary<string, string> FollowUpTypeLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.NonConformance.FollowUpReturnReplace] = "Retur dan ganti",
        [ProcurementStatuses.NonConformance.FollowUpRepair] = "Perbaikan",
        [ProcurementStatuses.NonConformance.FollowUpAcceptWithNote] = "Diterima dengan catatan"
    };

    private static readonly IReadOnlyDictionary<string, string> NonConformanceStatusLabels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ProcurementStatuses.NonConformance.Open] = "Terbuka",
        [ProcurementStatuses.NonConformance.Closed] = "Ditutup"
    };

    public static string StatusLabelOf(string? status) => LabelOf(StatusLabels, status);

    public static string? ServiceResultLabelOf(string? result) => result == null ? null : LabelOf(ServiceResultLabels, result);

    public static List<ContractOptionValue> StatusOptions() => Options(StatusLabels);

    public static List<ContractOptionValue> ServiceResultOptions() => Options(ServiceResultLabels);

    public static List<ContractOptionValue> SeverityOptions() => Options(SeverityLabels);

    public static List<ContractOptionValue> FollowUpTypeOptions() => Options(FollowUpTypeLabels);

    /// <summary>Opsi status NCR <c>OPEN</c> "Terbuka" / <c>CLOSED</c> "Ditutup" (menu Ketidaksesuaian, BE-PBJ-KP-009).</summary>
    public static List<ContractOptionValue> NonConformanceStatusOptions() => Options(NonConformanceStatusLabels);

    public static bool IsSeverity(string? value) => value != null && SeverityLabels.ContainsKey(value);

    public static bool IsFollowUpType(string? value) => value != null && FollowUpTypeLabels.ContainsKey(value);

    public static string SeverityLabelOf(string? severity) => LabelOf(SeverityLabels, severity);

    public static string FollowUpTypeLabelOf(string? followUpType) => LabelOf(FollowUpTypeLabels, followUpType);

    public static string NonConformanceStatusLabelOf(string? status) => LabelOf(NonConformanceStatusLabels, status);

    /// <summary>Proyeksi baris daftar pemeriksaan (tanpa label; label diisi <see cref="ApplyLabels(InspectionListItem)"/>).</summary>
    public static Expression<Func<PrcInspection, InspectionListItem>> ListProjection(ApplicationDbContext dbContext) =>
        x => new InspectionListItem
        {
            Id = x.Id,
            InspectionNumber = x.InspectionNumber,
            ContractId = x.ContractId,
            ContractNumber = x.Contract!.ContractNumber,
            ContractType = x.Contract.ContractType,
            PackageNumber = x.Package!.PackageNumber,
            PackageTitle = x.Package.Title,
            SupplierName = x.Contract.Supplier!.SupplierName,
            PurchaseOrderNumber = x.Contract.PurchaseOrderNumber,
            StageId = x.StageId,
            StageNo = x.Stage != null ? (int?)x.Stage.StageNo : null,
            InspectionType = x.InspectionType,
            GoodsReceiptNumber = x.GoodsReceiptNumber,
            ServiceResult = x.ServiceResult,
            InspectedAt = x.InspectedAt,
            InspectorUserId = x.InspectorUserId,
            InspectorName = dbContext.Users.Where(u => u.Id == x.InspectorUserId).Select(u => u.DisplayName).FirstOrDefault(),
            ReceivedQuantity = x.Items.Where(i => !i.IsDelete).Sum(i => i.ReceivedQuantity),
            AcceptedQuantity = x.Items.Where(i => !i.IsDelete).Sum(i => i.AcceptedQuantity),
            RejectedQuantity = x.Items.Where(i => !i.IsDelete).Sum(i => i.RejectedQuantity),
            BastNumber = dbContext.PrcBasts
                .Where(b => b.InspectionId == x.Id && !b.IsDelete)
                .Select(b => b.BastNumber)
                .FirstOrDefault(),
            NonConformanceCount = dbContext.PrcNonConformances.Count(n => n.InspectionId == x.Id && !n.IsDelete),
            OpenNonConformanceCount = dbContext.PrcNonConformances.Count(
                n => n.InspectionId == x.Id && !n.IsDelete && n.Status == ProcurementStatuses.NonConformance.Open),
            Status = x.Status,
            CreateDateTime = x.CreateDateTime
        };

    public static Expression<Func<PrcBast, BastSummaryResponse>> BastSummaryProjection(ApplicationDbContext dbContext) =>
        x => new BastSummaryResponse
        {
            Id = x.Id,
            InspectionId = x.InspectionId,
            BastNumber = x.BastNumber,
            BastSequence = x.BastSequence,
            BastDate = x.BastDate,
            ReceiverName = x.ReceiverName,
            ReceiverDepartmentId = x.ReceiverDepartmentId,
            ReceiverDepartmentName = dbContext.MstDepartments
                .Where(d => d.Id == x.ReceiverDepartmentId)
                .Select(d => d.DepartmentName)
                .FirstOrDefault(),
            ProcurementOfficerName = x.ProcurementOfficerName,
            Status = x.Status
        };

    public static Expression<Func<PrcNonConformance, NonConformanceSummaryResponse>> NonConformanceProjection() =>
        x => new NonConformanceSummaryResponse
        {
            Id = x.Id,
            NcrNumber = x.NcrNumber,
            InspectionId = x.InspectionId,
            InspectionNumber = x.Inspection!.InspectionNumber,
            ContractItemId = x.ContractItemId,
            ItemName = x.ContractItem != null ? x.ContractItem.Item!.ItemName : null,
            Severity = x.Severity,
            Description = x.Description,
            Quantity = x.Quantity,
            FollowUpType = x.FollowUpType,
            Status = x.Status,
            ClosedAt = x.ClosedAt,
            CreateDateTime = x.CreateDateTime
        };

    public static void ApplyLabels(InspectionListItem item)
    {
        item.ContractTypeLabel = ProcurementContractService.ContractTypeLabelOf(item.ContractType);
        item.InspectionTypeLabel = ContractMonitoringLabels.InspectionTypeLabelOf(item.InspectionType);
        item.ServiceResultLabel = ServiceResultLabelOf(item.ServiceResult);
        item.StatusLabel = StatusLabelOf(item.Status);
    }

    public static void ApplyLabels(NonConformanceSummaryResponse item)
    {
        item.SeverityLabel = LabelOf(SeverityLabels, item.Severity);
        item.FollowUpTypeLabel = LabelOf(FollowUpTypeLabels, item.FollowUpType);
        item.StatusLabel = LabelOf(NonConformanceStatusLabels, item.Status);
    }

    private static string LabelOf(IReadOnlyDictionary<string, string> labels, string? value) =>
        value != null && labels.TryGetValue(value, out var label) ? label : value ?? string.Empty;

    private static List<ContractOptionValue> Options(IReadOnlyDictionary<string, string> labels) =>
        labels.Select(x => new ContractOptionValue { Value = x.Key, Label = x.Value }).ToList();
}

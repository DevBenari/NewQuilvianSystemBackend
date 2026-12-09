using System.Linq.Expressions;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;

/// <summary>
/// Ketidaksesuaian (NCR): daftar menu 9, detail, riwayat, NCR susulan, dan penutupan (BE-PBJ-KP-009; PBJ-KP-API 1.0
/// §Procurement Non Conformance; PBJ-KP-STATE 1.0 bagian 4; PBJ-KP-VAL 1.0 <c>PBJ-VAL-090</c>, <c>160</c>, <c>179</c>;
/// PBJ-DEC-044, 120, 134, 138). NCR awal tetap dicatat bersama pemeriksaannya di <see cref="ProcurementInspectionService"/>.
/// </summary>
/// <remarks>
/// <para><b>Cakupan</b> NCR = cakupan unit kontraknya (sama dengan pemeriksaan); di luar cakupan dijawab 404.</para>
/// <para><b>NCR susulan</b> (state "— Catat → <c>OPEN</c>, pemeriksaan <c>RECORDED</c>"): cakupan pemeriksaan (404) → pemeriksaan
/// <c>RECORDED</c> (409 <c>PBJ-VAL-160</c>) → kontrak belum final (409 <c>160</c>) → isian (400). Nomor <c>NCR-…</c> dialokasikan
/// sesudah semua pemeriksaan lolos. Simpan menyentuh versi data pemeriksaan dan kontrak, sehingga pembatalan pemeriksaan
/// (<c>PBJ-VAL-178</c>) atau penyelesaian kontrak yang berjalan bersamaan ditolak 409 <c>PBJ-VAL-090</c> dan tidak lolos dengan
/// NCR terbuka yang belum terlihat. Contoh: seminggu sesudah PMR-000007, satu kursi roda remnya blong → NCR-000004 Kritis
/// "Perbaikan".</para>
/// <para><b>Tutup</b> (state "<c>OPEN</c> Tutup → <c>CLOSED</c> final"): cakupan (404) → NCR <c>OPEN</c> (409 <c>160</c>) →
/// kontrak belum final (409 <c>160</c>) → versi data NCR (409 <c>090</c>) → catatan tindak lanjut wajib (422 <c>PBJ-VAL-179</c>).
/// Penutupan dilakukan pemegang <c>ProcurementNonConformance : Close</c> (pemeriksa, PBJ-DEC-120), bukan nama peran.</para>
/// <para><b>Kontrak final</b> (<c>COMPLETED</c>, <c>TERMINATED</c>, <c>REJECTED</c>) tidak menerima NCR susulan maupun penutupan:
/// selaras dengan jendela lampiran NCR di <see cref="ProcurementContractAccessProvider"/> dan "tidak dapat dibuka ulang"
/// (<c>AT-KP-41</c>). NCR yang masih terbuka pada kontrak diputus tetap tercatat untuk evaluasi vendor (PBJ-DEC-044, 126).</para>
/// </remarks>
public sealed class ProcurementNonConformanceService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Contract";
    private const string NonConformanceNotFoundMessage = "NCR tidak ditemukan atau di luar cakupan Anda.";
    private const string InspectionNotFoundMessage = "Pemeriksaan tidak ditemukan atau di luar cakupan Anda.";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";

    private static readonly IReadOnlySet<string> FinalContractStatuses = new HashSet<string>(StringComparer.Ordinal)
    {
        ProcurementStatuses.Contract.Completed,
        ProcurementStatuses.Contract.Terminated,
        ProcurementStatuses.Contract.Rejected
    };

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementContractService _contractService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly NumberSeriesAllocator _numberAllocator;
    private readonly LoggerService _loggerService;

    public ProcurementNonConformanceService(
        ApplicationDbContext dbContext,
        ProcurementContractService contractService,
        ProcurementDocumentHistoryWriter historyWriter,
        NumberSeriesAllocator numberAllocator,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _contractService = contractService;
        _historyWriter = historyWriter;
        _numberAllocator = numberAllocator;
        _loggerService = loggerService;
    }

    // ------------------------------------------------------------------ baca

    public Task<NcrFilterMetadataResponse> GetFilterMetadataAsync() =>
        Task.FromResult(new NcrFilterMetadataResponse
        {
            SeverityOptions = ProcurementInspectionReadModel.SeverityOptions(),
            FollowUpTypeOptions = ProcurementInspectionReadModel.FollowUpTypeOptions(),
            StatusOptions = ProcurementInspectionReadModel.NonConformanceStatusOptions()
        });

    /// <summary>Ketidaksesuaian (menu 9) dalam cakupan unit pengguna. Periode = tanggal NCR dicatat.</summary>
    public async Task<PagedResult<NcrListItem>> GetPagedAsync(
        ClaimsPrincipal user, NonConformanceQuery request, CancellationToken cancellationToken)
    {
        var period = ProcurementPeriodFilter.Resolve(request.StartDate, request.EndDate, request.CustomPeriod);
        var query = (await ScopedAsync(user, cancellationToken)).WhereCreatedWithin(period);
        if (Upper(request.Severity) is { } severity) query = query.Where(x => x.Severity == severity);
        if (Upper(request.FollowUpType) is { } followUpType) query = query.Where(x => x.FollowUpType == followUpType);
        if (Upper(request.Status) is { } status) query = query.Where(x => x.Status == status);
        if (request.ContractId.HasValue) query = query.Where(x => x.ContractId == request.ContractId.Value);
        if (request.InspectionId.HasValue) query = query.Where(x => x.InspectionId == request.InspectionId.Value);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            query = query.Where(x =>
                x.NcrNumber.ToUpper().Contains(search)
                || x.Description.ToUpper().Contains(search)
                || x.Inspection!.InspectionNumber.ToUpper().Contains(search)
                || (x.Inspection.GoodsReceiptNumber != null && x.Inspection.GoodsReceiptNumber.ToUpper().Contains(search))
                || (x.Contract!.ContractNumber != null && x.Contract.ContractNumber.ToUpper().Contains(search))
                || x.Contract.PurchaseOrderNumber.ToUpper().Contains(search)
                || x.Contract.Package!.Title.ToUpper().Contains(search)
                || (x.Contract.Package.PackageNumber != null && x.Contract.Package.PackageNumber.ToUpper().Contains(search))
                || x.Contract.Supplier!.SupplierName.ToUpper().Contains(search)
                || (x.ContractItem != null && x.ContractItem.Item!.ItemName.ToUpper().Contains(search)));
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(x => x.CreateDateTime).ThenByDescending(x => x.NcrNumber)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(ListProjection())
            .ToListAsync(cancellationToken);
        foreach (var item in items) ApplyLabels(item);
        return new PagedResult<NcrListItem>
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalData = total,
            TotalPage = request.PageSize <= 0 ? 0 : (int)Math.Ceiling(total / (double)request.PageSize),
            Items = items
        };
    }

    public async Task<NcrResponse> GetByIdAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        return await BuildResponseAsync(id, cancellationToken);
    }

    public async Task<List<DocumentHistoryResponse>> GetHistoryAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        await EnsureInScopeAsync(user, id, cancellationToken);
        return await _historyWriter.ReadAsync(ProcurementDocumentTypes.NonConformance, id, cancellationToken);
    }

    // ------------------------------------------------------------------ NCR susulan

    /// <summary>
    /// Catat NCR susulan dari pemeriksaan berlaku. Urutan: cakupan pemeriksaan (404) → pemeriksaan <c>RECORDED</c> (409
    /// <c>PBJ-VAL-160</c>) → kontrak belum final (409 <c>160</c>) → isian (400).
    /// </summary>
    public async Task<NcrResponse> CreateAsync(
        ClaimsPrincipal user, CreateNonConformanceRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        var inspectionId = request.InspectionId!.Value;

        // Cakupan (404) → status (409). Pemeriksaan dimuat lewat query sendiri (ter-track): subquery cakupan kontrak memakai
        // AsNoTracking, dan EF Core menerapkannya ke seluruh query sehingga perubahan versi data pemeriksaan tidak tersimpan.
        var inspection = await _dbContext.PrcInspections.FirstOrDefaultAsync(x => x.Id == inspectionId && !x.IsDelete, cancellationToken);
        if (inspection == null || !await _contractService.IsInScopeAsync(user, inspection.ContractId, cancellationToken))
            throw new KeyNotFoundException(InspectionNotFoundMessage);
        if (inspection.Status != ProcurementStatuses.Inspection.Recorded)
            throw new ProcurementContractConflictException(
                "PBJ-VAL-160",
                $"Tindakan ini tidak dapat dilakukan pada pemeriksaan berstatus {ProcurementInspectionReadModel.StatusLabelOf(inspection.Status)}.");
        var contract = await _dbContext.PrcContracts.FirstAsync(x => x.Id == inspection.ContractId && !x.IsDelete, cancellationToken);
        EnsureContractNotFinal(contract.Status);

        // Isian (400).
        var severity = Upper(request.Severity);
        if (!ProcurementInspectionReadModel.IsSeverity(severity))
            throw new ProcurementContractBadRequestException("Tingkat NCR harus CRITICAL atau MINOR.");
        var followUpType = Upper(request.FollowUpType);
        if (!ProcurementInspectionReadModel.IsFollowUpType(followUpType))
            throw new ProcurementContractBadRequestException("Tindak lanjut NCR harus RETURN_REPLACE, REPAIR, atau ACCEPT_WITH_NOTE.");
        var description = Clean(request.Description)
                          ?? throw new ProcurementContractBadRequestException("Isi uraian ketidaksesuaian.");
        if (request.ContractItemId is { } contractItemId)
            await EnsureItemBelongsAsync(inspection, contractItemId, cancellationToken);

        // Nomor dokumen sesudah semua pemeriksaan lolos.
        var ncrNumber = await AllocateNumberAsync(actorUserId, cancellationToken);
        var now = DateTimeOffset.UtcNow;
        var ncr = new PrcNonConformance
        {
            NcrNumber = ncrNumber,
            ContractId = contract.Id,
            InspectionId = inspection.Id,
            ContractItemId = request.ContractItemId,
            Severity = severity!,
            Description = description,
            Quantity = request.Quantity,
            FollowUpType = followUpType!,
            Status = ProcurementStatuses.NonConformance.Open,
            CreateBy = actorUserId,
            CreateDateTime = now.UtcDateTime
        };
        _dbContext.PrcNonConformances.Add(ncr);

        // Versi data pemeriksaan dan kontrak ikut berubah: batal pemeriksaan / selesaikan kontrak yang bersamaan ditolak 090.
        inspection.RowVersion = Guid.NewGuid();
        inspection.UpdateBy = actorUserId;
        inspection.UpdateDateTime = now.UtcDateTime;
        contract.RowVersion = Guid.NewGuid();
        contract.UpdateBy = actorUserId;
        contract.UpdateDateTime = now.UtcDateTime;

        _historyWriter.Record(
            ProcurementDocumentTypes.NonConformance, ncr.Id, ncrNumber, ProcurementDocumentHistoryActions.NonConformanceOpen,
            null, ProcurementStatuses.NonConformance.Open, null,
            new { inspection.InspectionNumber, ncr.ContractItemId, ncr.Severity, ncr.Quantity, ncr.FollowUpType, IsSupplementary = true },
            actorUserId, now);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementNonConformance.Create", ncr, actorUserId, new { ncr.NcrNumber, inspection.InspectionNumber, ncr.FollowUpType });
        return await BuildResponseAsync(ncr.Id, cancellationToken);
    }

    // ------------------------------------------------------------------ tutup

    /// <summary>
    /// Tutup NCR setelah tindak lanjut terverifikasi (PBJ-DEC-120). Urutan: cakupan (404) → NCR <c>OPEN</c> (409
    /// <c>PBJ-VAL-160</c>) → kontrak belum final (409 <c>160</c>) → versi data (409 <c>090</c>) → catatan (422 <c>179</c>).
    /// </summary>
    public async Task<NcrResponse> CloseAsync(
        ClaimsPrincipal user, Guid id, CloseNonConformanceRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        await EnsureInScopeAsync(user, id, cancellationToken);
        var ncr = await _dbContext.PrcNonConformances.FirstAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
        if (ncr.Status != ProcurementStatuses.NonConformance.Open)
            throw new ProcurementContractConflictException(
                "PBJ-VAL-160",
                $"Tindakan ini tidak dapat dilakukan pada NCR berstatus {ProcurementInspectionReadModel.NonConformanceStatusLabelOf(ncr.Status)}.");
        var contractStatus = await _dbContext.PrcContracts.AsNoTracking()
            .Where(x => x.Id == ncr.ContractId)
            .Select(x => x.Status)
            .FirstAsync(cancellationToken);
        EnsureContractNotFinal(contractStatus);
        if (ncr.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        var closingNote = Clean(request.ClosingNote)
                          ?? throw new ProcurementContractValidationException("PBJ-VAL-179", "Tuliskan tindak lanjut yang sudah dilakukan.");

        var now = DateTimeOffset.UtcNow;
        ncr.Status = ProcurementStatuses.NonConformance.Closed;
        ncr.ClosingNote = closingNote;
        ncr.ClosedAt = now;
        ncr.ClosedByUserId = actorUserId;
        ncr.RowVersion = Guid.NewGuid();
        ncr.UpdateBy = actorUserId;
        ncr.UpdateDateTime = now.UtcDateTime;

        var inspectionNumber = await _dbContext.PrcInspections.AsNoTracking()
            .Where(x => x.Id == ncr.InspectionId)
            .Select(x => x.InspectionNumber)
            .FirstAsync(cancellationToken);
        _historyWriter.Record(
            ProcurementDocumentTypes.NonConformance, ncr.Id, ncr.NcrNumber, ProcurementDocumentHistoryActions.NonConformanceClose,
            ProcurementStatuses.NonConformance.Open, ProcurementStatuses.NonConformance.Closed, closingNote,
            new { inspectionNumber, ncr.Severity, ncr.FollowUpType },
            actorUserId, now);
        await SaveAsync(cancellationToken);

        await AuditAsync("ProcurementNonConformance.Close", ncr, actorUserId, new { ncr.NcrNumber, inspectionNumber });
        return await BuildResponseAsync(id, cancellationToken);
    }

    // ------------------------------------------------------------------ bantu

    /// <summary>NCR yang tidak dihapus pada kontrak dalam cakupan unit pengguna (cakupan NCR = cakupan kontrak).</summary>
    private async Task<IQueryable<PrcNonConformance>> ScopedAsync(ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        var contractIds = (await _contractService.ScopedAsync(user, cancellationToken)).Select(c => c.Id);
        return _dbContext.PrcNonConformances.AsNoTracking().Where(x => !x.IsDelete && contractIds.Contains(x.ContractId));
    }

    private async Task EnsureInScopeAsync(ClaimsPrincipal user, Guid id, CancellationToken cancellationToken)
    {
        if (!await (await ScopedAsync(user, cancellationToken)).AnyAsync(x => x.Id == id, cancellationToken))
            throw new KeyNotFoundException(NonConformanceNotFoundMessage);
    }

    private static void EnsureContractNotFinal(string contractStatus)
    {
        if (FinalContractStatuses.Contains(contractStatus))
            throw new ProcurementContractConflictException(
                "PBJ-VAL-160", $"Tindakan ini tidak dapat dilakukan pada status {ProcurementContractService.LabelOf(contractStatus)}.");
    }

    /// <summary>
    /// Barang pada NCR: pemeriksaan barang → salah satu barang yang diperiksa; pemeriksaan jasa → barang kontrak itu
    /// (pola NCR awal <c>BE-PBJ-KP-008</c>).
    /// </summary>
    private async Task EnsureItemBelongsAsync(PrcInspection inspection, Guid contractItemId, CancellationToken cancellationToken)
    {
        var isGoods = inspection.InspectionType == ProcurementStatuses.Inspection.TypeGoods;
        var known = isGoods
            ? await _dbContext.PrcInspectionItems.AsNoTracking()
                .AnyAsync(x => x.InspectionId == inspection.Id && !x.IsDelete && x.ContractItemId == contractItemId, cancellationToken)
            : await _dbContext.PrcContractItems.AsNoTracking()
                .AnyAsync(x => x.Id == contractItemId && x.ContractId == inspection.ContractId && !x.IsDelete, cancellationToken);
        if (!known)
            throw new ProcurementContractBadRequestException(
                isGoods ? "Barang pada NCR harus salah satu barang yang diperiksa." : "Barang pada NCR tidak termasuk kontrak ini.");
    }

    /// <summary>Deret <c>PBJ_NCR</c>/<c>NCR</c> (arsitektur bagian 9), sama dengan NCR awal.</summary>
    private async Task<string> AllocateNumberAsync(Guid actorUserId, CancellationToken cancellationToken)
    {
        try
        {
            return await _numberAllocator.AllocateAsync(
                new NumberAllocationRequest(
                    SequenceKey: ProcurementNumberSeries.NonConformanceSequenceKey,
                    Prefix: ProcurementNumberSeries.NonConformancePrefix,
                    ResetPolicy: ProcurementNumberSeries.ResetPolicy,
                    SequenceDigits: ProcurementNumberSeries.SequenceDigits,
                    ActorUserId: actorUserId,
                    Instant: DateTimeOffset.UtcNow),
                cancellationToken);
        }
        catch (NumberSeriesAllocationException)
        {
            throw new ProcurementContractConflictException("PBJ-VAL-160", "Nomor NCR gagal dibuat. Silakan coba lagi.");
        }
    }

    /// <summary>Simpan dengan pemetaan bentrok: versi data berubah atau index unik terlanggar → 409 <c>PBJ-VAL-090</c>.</summary>
    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            // DbUpdateConcurrencyException turunan DbUpdateException; keduanya berarti data berubah di antara baca dan simpan.
            throw new ProcurementContractConflictException("PBJ-VAL-090", StaleMessage);
        }
    }

    private async Task<NcrResponse> BuildResponseAsync(Guid id, CancellationToken cancellationToken)
    {
        var response = await _dbContext.PrcNonConformances.AsNoTracking()
                           .Where(x => x.Id == id)
                           .Select(x => new NcrResponse
                           {
                               Id = x.Id,
                               NcrNumber = x.NcrNumber,
                               ContractId = x.ContractId,
                               ContractNumber = x.Contract!.ContractNumber,
                               ContractType = x.Contract.ContractType,
                               ContractStatus = x.Contract.Status,
                               PackageNumber = x.Contract.Package!.PackageNumber,
                               PackageTitle = x.Contract.Package.Title,
                               SupplierName = x.Contract.Supplier!.SupplierName,
                               PurchaseOrderNumber = x.Contract.PurchaseOrderNumber,
                               InspectionId = x.InspectionId,
                               InspectionNumber = x.Inspection!.InspectionNumber,
                               InspectionType = x.Inspection.InspectionType,
                               InspectionStatus = x.Inspection.Status,
                               GoodsReceiptNumber = x.Inspection.GoodsReceiptNumber,
                               InspectedAt = x.Inspection.InspectedAt,
                               StageNo = x.Inspection.Stage != null ? (int?)x.Inspection.Stage.StageNo : null,
                               ContractItemId = x.ContractItemId,
                               ItemName = x.ContractItem != null ? x.ContractItem.Item!.ItemName : null,
                               MeasurementName = x.ContractItem != null && x.ContractItem.Item!.Measurement != null
                                   ? x.ContractItem.Item.Measurement.MeasurementName
                                   : null,
                               Severity = x.Severity,
                               Description = x.Description,
                               Quantity = x.Quantity,
                               FollowUpType = x.FollowUpType,
                               Status = x.Status,
                               ClosingNote = x.ClosingNote,
                               ClosedAt = x.ClosedAt,
                               ClosedByUserId = x.ClosedByUserId,
                               ClosedByName = _dbContext.Users.Where(u => u.Id == x.ClosedByUserId).Select(u => u.DisplayName).FirstOrDefault(),
                               CreatedByUserId = x.CreateBy,
                               CreatedByName = _dbContext.Users.Where(u => u.Id == x.CreateBy).Select(u => u.DisplayName).FirstOrDefault(),
                               RowVersion = x.RowVersion,
                               CreateDateTime = x.CreateDateTime,
                               UpdateDateTime = x.UpdateDateTime
                           })
                           .FirstOrDefaultAsync(cancellationToken)
                       ?? throw new KeyNotFoundException(NonConformanceNotFoundMessage);
        response.ContractTypeLabel = ProcurementContractService.ContractTypeLabelOf(response.ContractType);
        response.ContractStatusLabel = ProcurementContractService.LabelOf(response.ContractStatus);
        response.InspectionTypeLabel = ContractMonitoringLabels.InspectionTypeLabelOf(response.InspectionType);
        response.InspectionStatusLabel = ProcurementInspectionReadModel.StatusLabelOf(response.InspectionStatus);
        response.SeverityLabel = ProcurementInspectionReadModel.SeverityLabelOf(response.Severity);
        response.FollowUpTypeLabel = ProcurementInspectionReadModel.FollowUpTypeLabelOf(response.FollowUpType);
        response.StatusLabel = ProcurementInspectionReadModel.NonConformanceStatusLabelOf(response.Status);
        return response;
    }

    private static Expression<Func<PrcNonConformance, NcrListItem>> ListProjection() =>
        x => new NcrListItem
        {
            Id = x.Id,
            NcrNumber = x.NcrNumber,
            ContractId = x.ContractId,
            ContractNumber = x.Contract!.ContractNumber,
            ContractType = x.Contract.ContractType,
            PackageNumber = x.Contract.Package!.PackageNumber,
            PackageTitle = x.Contract.Package.Title,
            SupplierName = x.Contract.Supplier!.SupplierName,
            PurchaseOrderNumber = x.Contract.PurchaseOrderNumber,
            InspectionId = x.InspectionId,
            InspectionNumber = x.Inspection!.InspectionNumber,
            InspectionType = x.Inspection.InspectionType,
            GoodsReceiptNumber = x.Inspection.GoodsReceiptNumber,
            InspectedAt = x.Inspection.InspectedAt,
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

    private static void ApplyLabels(NcrListItem item)
    {
        item.ContractTypeLabel = ProcurementContractService.ContractTypeLabelOf(item.ContractType);
        item.InspectionTypeLabel = ContractMonitoringLabels.InspectionTypeLabelOf(item.InspectionType);
        item.SeverityLabel = ProcurementInspectionReadModel.SeverityLabelOf(item.Severity);
        item.FollowUpTypeLabel = ProcurementInspectionReadModel.FollowUpTypeLabelOf(item.FollowUpType);
        item.StatusLabel = ProcurementInspectionReadModel.NonConformanceStatusLabelOf(item.Status);
    }

    /// <summary>Jejak audit tanpa nilai uang (NCR memang tidak memuat nilai).</summary>
    private Task AuditAsync(string action, PrcNonConformance ncr, Guid actorUserId, object detail) =>
        _loggerService.AuditAsync(LogCategory, action, "Ketidaksesuaian pengadaan.", new
        {
            EntityId = ncr.Id,
            ncr.ContractId,
            ncr.InspectionId,
            ncr.Severity,
            ncr.Status,
            Detail = detail,
            ActorUserId = actorUserId
        });

    private static string? Clean(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrEmpty(trimmed) ? null : trimmed;
    }

    private static string? Upper(string? value) => Clean(value)?.ToUpperInvariant();
}

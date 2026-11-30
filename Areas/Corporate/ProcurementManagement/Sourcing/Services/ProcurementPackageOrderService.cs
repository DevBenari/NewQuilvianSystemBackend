using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.DTOs;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;

/// <summary>
/// Nomor PO BLM dan ringkasan paket untuk layar PR (BE-PBJ-PS-014; PBJ-PS-API 1.0 <c>purchase-order</c>, <c>request-summary</c>;
/// PBJ-PS-STATE 1.1 bagian 1; PBJ-PS-VAL <c>PBJ-VAL-090</c>, <c>128</c>, <c>145</c>, <c>146</c>; PBJ-DEC-011, 079, 080;
/// PBJ-ASM-009).
/// </summary>
/// <remarks>
/// <para><b>Catat nomor PO.</b> PO dibuat di BLM di luar sistem; Tim Pengadaan mencatat nomornya pada paket <c>AWARDED</c>, lalu
/// paket menjadi <c>ORDERED</c> ("Sudah dipesan") dan menjadi titik serah ke <c>kontrak-pelaksanaan</c>. Sebelum penetapan
/// disetujui → 409 <c>PBJ-VAL-146</c>. Satu nomor PO hanya untuk satu paket (pembanding tidak peka huruf besar/kecil, ditambah index
/// unik <c>IX_PrcPackage_PurchaseOrderNumber</c>) → 409 <c>PBJ-VAL-145</c> yang menyebut paket pemakainya. Contoh: PO-2026-0412
/// dicatat di PKT-000012; mencatatnya lagi di PKT-000013 → "Nomor PO PO-2026-0412 sudah tercatat pada paket PKT-000012."
/// Setelah nomor PO tercatat, penetapan tidak dapat dicabut (<see cref="ProcurementAwardService.RevokeAsync"/>).</para>
/// <para><b>Ringkasan untuk PR</b> (<c>ProcurementPackage : ReadSummary</c>): per baris PR yang berpaket — nomor, judul, status
/// paket, vendor dari penetapan yang disetujui, dan nomor PO; tanpa harga. PR di luar cakupan unit pengguna → 404.</para>
/// </remarks>
public sealed class ProcurementPackageOrderService
{
    private const string LogCategory = "Corporate.ProcurementManagement.Sourcing";
    private const string StaleMessage = "Data sudah diubah orang lain. Muat ulang lalu ulangi perubahan Anda.";
    private const int PurchaseOrderMaxLength = 50;

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementPackageService _packageService;
    private readonly ProcurementDataScopeService _scopeService;
    private readonly ProcurementDocumentHistoryWriter _historyWriter;
    private readonly LoggerService _loggerService;

    public ProcurementPackageOrderService(
        ApplicationDbContext dbContext,
        ProcurementPackageService packageService,
        ProcurementDataScopeService scopeService,
        ProcurementDocumentHistoryWriter historyWriter,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _packageService = packageService;
        _scopeService = scopeService;
        _historyWriter = historyWriter;
        _loggerService = loggerService;
    }

    /// <summary>Catat nomor PO BLM; paket <c>AWARDED</c> → <c>ORDERED</c>.</summary>
    public async Task<PackageResponse> RecordPurchaseOrderAsync(
        ClaimsPrincipal user, Guid id, RecordPurchaseOrderRequest request, CancellationToken cancellationToken)
    {
        var actorUserId = ProcurementDataScopeService.GetUserId(user);
        if (!await _packageService.IsInScopeAsync(user, id, cancellationToken))
            throw new KeyNotFoundException("Paket tidak ditemukan atau di luar cakupan Anda.");

        var number = request.PurchaseOrderNumber?.Trim() ?? string.Empty;
        if (number.Length == 0) throw new ProcurementSourcingBadRequestException("Nomor PO wajib diisi.");
        if (number.Length > PurchaseOrderMaxLength)
            throw new ProcurementSourcingBadRequestException($"Nomor PO paling banyak {PurchaseOrderMaxLength} karakter.");

        var package = await _dbContext.PrcPackages.FirstAsync(x => x.Id == id, cancellationToken);
        if (package.Status == ProcurementStatuses.Package.Ordered)
            throw new ProcurementSourcingConflictException("PBJ-VAL-128",
                $"Nomor PO paket ini sudah tercatat ({package.PurchaseOrderNumber}).");
        if (package.Status != ProcurementStatuses.Package.Awarded)
            throw new ProcurementSourcingConflictException("PBJ-VAL-146",
                "Nomor PO hanya dicatat setelah penetapan disetujui, dan penetapan tidak dapat dicabut setelah PO dicatat.");
        if (package.RowVersion != request.ExpectedRowVersion)
            throw new ProcurementSourcingConflictException("PBJ-VAL-090", StaleMessage);

        var upper = number.ToUpperInvariant();
        var holder = await _dbContext.PrcPackages.AsNoTracking()
            .Where(x => x.Id != id && !x.IsDelete && x.PurchaseOrderNumber != null && x.PurchaseOrderNumber.ToUpper() == upper)
            .Select(x => x.PackageNumber)
            .FirstOrDefaultAsync(cancellationToken);
        if (holder != null) throw Duplicate(number, holder);

        var now = DateTimeOffset.UtcNow;
        package.PurchaseOrderNumber = number;
        package.PurchaseOrderRecordedAt = now;
        package.PurchaseOrderRecordedByUserId = actorUserId;
        package.Status = ProcurementStatuses.Package.Ordered;
        package.RowVersion = Guid.NewGuid();
        package.UpdateBy = actorUserId;
        package.UpdateDateTime = now.UtcDateTime;
        _historyWriter.Record(
            ProcurementDocumentTypes.Package, package.Id, package.PackageNumber, ProcurementDocumentHistoryActions.RecordOrder,
            ProcurementStatuses.Package.Awarded, package.Status, null, new { PurchaseOrderNumber = number }, actorUserId, now);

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
            // Dua paket mencatat nomor yang sama bersamaan; index unik menahan yang kedua.
            var other = await _dbContext.PrcPackages.AsNoTracking()
                .Where(x => x.Id != id && !x.IsDelete && x.PurchaseOrderNumber == number)
                .Select(x => x.PackageNumber).FirstOrDefaultAsync(cancellationToken);
            throw Duplicate(number, other ?? "lain");
        }

        await _loggerService.AuditAsync(LogCategory, "ProcurementPackage.RecordOrder", "Pencatatan nomor PO BLM paket pengadaan.", new
        {
            EntityId = package.Id,
            package.PackageNumber,
            package.Status,
            ActorUserId = actorUserId
        });
        return await _packageService.GetByIdAsync(user, id, cancellationToken);
    }

    /// <summary>
    /// Ringkasan paket per baris PR yang berpaket, untuk layar PR (PBJ-DEC-080). PR harus dalam cakupan unit pengguna pada resource
    /// paket (<c>ProcurementPackage : ReadAllUnits</c>, PBJ-DEC-020), atau dibuat oleh pengguna itu sendiri.
    /// </summary>
    public async Task<List<PackageRequestSummary>> GetRequestSummaryAsync(
        ClaimsPrincipal user, Guid purchaseRequestId, CancellationToken cancellationToken)
    {
        if (purchaseRequestId == Guid.Empty) throw new ProcurementSourcingBadRequestException("Pilih permintaan pembelian.");
        var scope = await _scopeService.ResolveAsync(user, ProcurementPermissions.PackageResource, cancellationToken);
        var request = await _dbContext.PrcPurchaseRequests.AsNoTracking()
            .Where(x => x.Id == purchaseRequestId && !x.IsDelete)
            .Select(x => new { x.DepartmentId, x.CreateBy })
            .FirstOrDefaultAsync(cancellationToken);
        if (request == null || !(scope.CanSee(request.DepartmentId) || (scope.UserId != Guid.Empty && request.CreateBy == scope.UserId)))
            throw new KeyNotFoundException("Permintaan pembelian tidak ditemukan atau di luar cakupan Anda.");

        var rows = await _dbContext.PrcPurchaseRequestLines.AsNoTracking()
            .Where(l => l.PurchaseRequestId == purchaseRequestId && !l.IsDelete && l.PackageId != null)
            .OrderBy(l => l.LineNo)
            .Select(l => new PackageRequestSummary
            {
                PurchaseRequestLineId = l.Id,
                PurchaseRequestLineNo = l.LineNo,
                ItemName = l.Item!.ItemName,
                PackageId = l.PackageId!.Value,
                PackageNumber = _dbContext.PrcPackages.Where(p => p.Id == l.PackageId).Select(p => p.PackageNumber).FirstOrDefault(),
                PackageTitle = _dbContext.PrcPackages.Where(p => p.Id == l.PackageId).Select(p => p.Title).FirstOrDefault() ?? string.Empty,
                Status = _dbContext.PrcPackages.Where(p => p.Id == l.PackageId).Select(p => p.Status).FirstOrDefault() ?? string.Empty,
                PurchaseOrderNumber = _dbContext.PrcPackages.Where(p => p.Id == l.PackageId).Select(p => p.PurchaseOrderNumber).FirstOrDefault(),
                PurchaseOrderRecordedAt = _dbContext.PrcPackages.Where(p => p.Id == l.PackageId).Select(p => p.PurchaseOrderRecordedAt).FirstOrDefault(),
                AwardedSupplierId = _dbContext.PrcPackageAwards
                    .Where(a => a.PackageId == l.PackageId && !a.IsDelete && a.Status == ProcurementStatuses.Award.Approved)
                    .Select(a => (Guid?)a.SupplierId).FirstOrDefault(),
                AwardedSupplierName = _dbContext.PrcPackageAwards
                    .Where(a => a.PackageId == l.PackageId && !a.IsDelete && a.Status == ProcurementStatuses.Award.Approved)
                    .Select(a => a.Supplier!.SupplierName).FirstOrDefault()
            })
            .ToListAsync(cancellationToken);
        foreach (var row in rows) row.StatusLabel = ProcurementPackageService.LabelOf(row.Status);
        return rows;
    }

    private static ProcurementSourcingConflictException Duplicate(string number, string packageNumber) =>
        new("PBJ-VAL-145", $"Nomor PO {number} sudah tercatat pada paket {packageNumber}.");
}

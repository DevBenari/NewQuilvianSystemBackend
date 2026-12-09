using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Purchasing.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Purchasing.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.Data;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Purchasing.Services;

/// <summary>
/// Layanan Purchase Order (BE-FIN-032, FIN-DES-037, FIN-DEC-050, 02-backend-architecture.md
/// §C.1). Lihat PurchasingExceptions.cs untuk alasan keluarga exception dipakai bersama
/// dengan FinanceGoodsReceiptService.
///
/// TANPA PERSETUJUAN (keputusan pemilik 3 Desember 2026): sumber PO adalah BLM dan persetujuannya terjadi di
/// BLM, sehingga Quilvian tidak lagi punya alur Ajukan/Setujui/Tolak. PO yang dibuat di Quilvian (jalur
/// transisi sampai pengolah kiriman BLM dibangun) langsung berstatus APPROVED dan siap menerima barang.
/// Status DRAFT, PENDING_APPROVAL, dan REJECTED hanya tersisa pada data lama.
/// </summary>
public sealed class FinancePurchaseOrderService
{
    private const string LogCategory = "Corporate.FinanceManagement.Purchasing";
    private readonly ApplicationDbContext _dbContext;
    private readonly LoggerService _loggerService;

    public FinancePurchaseOrderService(
        ApplicationDbContext dbContext,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _loggerService = loggerService;
    }

    // ------------------------------------------------------------------------------------
    // 1. Rincian
    // ------------------------------------------------------------------------------------

    public async Task<FinPurchaseOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        await _dbContext.FinPurchaseOrders
            .Include(x => x.Items)
            // Delta kontrak BE-FIN-032 (lihat laporan task): riwayat GR anak PO disertakan di
            // sini supaya GR yang sudah tercatat pada sesi sebelumnya dapat ditampilkan kembali.
            .Include(x => x.GoodsReceipts.Where(gr => !gr.IsDelete))
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken);

    /// <summary>
    /// Jumlah PO per status untuk monitoring Purchasing. Hanya membaca; PO yang dihapus tidak dihitung. Progres
    /// penerimaan per item TIDAK dihitung di sini: sudah disajikan oleh jejak dokumen
    /// (FinancePurchasingDocumentTrailService.ItemProgress), sehingga tidak ada sumber angka kedua.
    /// </summary>
    public async Task<PurchaseOrderSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var rows = await _dbContext.FinPurchaseOrders.AsNoTracking()
            .Where(x => !x.IsDelete)
            .GroupBy(x => x.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(cancellationToken);

        return new PurchaseOrderSummaryResponse
        {
            TotalPurchaseOrders = rows.Sum(x => x.Count),
            CountByStatus = rows.ToDictionary(x => x.Status, x => x.Count)
        };
    }

    // ------------------------------------------------------------------------------------
    // Daftar PO — GET /, disaring supplier/status/tanggal (api-contract.md §B.1)
    // ------------------------------------------------------------------------------------

    public async Task<PagedResult<FinPurchaseOrder>> GetPagedAsync(PurchaseOrderQuery query, CancellationToken cancellationToken)
    {
        var q = _dbContext.FinPurchaseOrders.AsNoTracking().Where(x => !x.IsDelete);

        if (query.SupplierId.HasValue && query.SupplierId.Value != Guid.Empty)
            q = q.Where(x => x.SupplierId == query.SupplierId.Value);

        if (!string.IsNullOrWhiteSpace(query.Status))
            q = q.Where(x => x.Status == query.Status.Trim().ToUpperInvariant());

        if (query.DateFrom.HasValue)
        {
            var from = new DateTimeOffset(query.DateFrom.Value.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
            q = q.Where(x => x.RequestedAt >= from);
        }

        if (query.DateTo.HasValue)
        {
            var to = new DateTimeOffset(query.DateTo.Value.ToDateTime(TimeOnly.MaxValue), TimeSpan.Zero);
            q = q.Where(x => x.RequestedAt <= to);
        }

        var totalCount = await q.CountAsync(cancellationToken);

        var items = await q.OrderByDescending(x => x.RequestedAt)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<FinPurchaseOrder>
        {
            Items = items,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalData = totalCount,
            TotalPage = (int)Math.Ceiling(totalCount / (double)query.PageSize)
        };
    }

    // ------------------------------------------------------------------------------------
    // 2. Pembuatan PO (FIN-VAL-100) — langsung APPROVED, tanpa alur persetujuan di Quilvian.
    //    ApprovalTier tetap diisi resolver hanya karena kolomnya wajib (NOT NULL + check
    //    constraint TIER_1/TIER_2/EXTERNAL); nilainya informatif dan tidak dipakai menyetujui apa pun.
    //    ApprovedAt/ApprovedByUserId sengaja kosong: tidak ada persetujuan yang terjadi di Quilvian.
    // ------------------------------------------------------------------------------------

    public async Task<FinPurchaseOrder> CreateAsync(
        Guid supplierId,
        IReadOnlyList<PurchaseOrderItemRequest> items,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        // FIN-VAL-100: PO wajib minimal satu baris item.
        if (items is not { Count: > 0 })
            throw new PurchasingBadRequestException("Purchase Order wajib memiliki minimal satu baris item.");

        var supplier = await _dbContext.MstSuppliers.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == supplierId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Supplier tidak ditemukan.");
        if (!supplier.IsActive)
            throw new PurchasingValidationException("Supplier sedang tidak aktif.");

        var (poItems, totalAmount) = BuildItems(items, actorUserId);

        var purchaseOrder = new FinPurchaseOrder
        {
            Id = Guid.NewGuid(),
            PONumber = GeneratePoNumber(),
            SupplierId = supplierId,
            Status = FinPurchaseOrderStatuses.Approved,
            TotalAmount = totalAmount,
            ApprovalTier = FinanceApprovalTierResolver.Resolve(totalAmount),
            RequestedByUserId = actorUserId,
            RequestedAt = DateTimeOffset.UtcNow,
            RowVersion = Guid.NewGuid(),
            CreateBy = actorUserId,
            UpdateBy = actorUserId,
            DeleteBy = actorUserId,
            CancelBy = actorUserId,
            Items = poItems
        };
        foreach (var item in poItems) item.PurchaseOrderId = purchaseOrder.Id;

        _dbContext.FinPurchaseOrders.Add(purchaseOrder);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await AuditAsync("Create", purchaseOrder.Id, actorUserId);
        return purchaseOrder;
    }

    // ------------------------------------------------------------------------------------
    // 3. Perubahan Rincian PO (DRAFT saja) — pola replace-wholesale FinancePaymentService.
    //    PO baru tidak pernah DRAFT lagi, jadi ini hanya berlaku untuk PO DRAFT dari data lama.
    // ------------------------------------------------------------------------------------

    public async Task<FinPurchaseOrder> UpdateAsync(
        Guid purchaseOrderId,
        Guid expectedRowVersion,
        IReadOnlyList<PurchaseOrderItemRequest> items,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        var purchaseOrder = await _dbContext.FinPurchaseOrders
            .Include(x => x.Items)
            .SingleOrDefaultAsync(x => x.Id == purchaseOrderId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Purchase Order tidak ditemukan.");

        EnsureCurrent(purchaseOrder.RowVersion, expectedRowVersion);

        if (purchaseOrder.Status != FinPurchaseOrderStatuses.Draft)
            throw new PurchasingValidationException($"Hanya PO berstatus DRAFT yang dapat diubah. Status saat ini: {purchaseOrder.Status}.");

        if (items is not { Count: > 0 })
            throw new PurchasingBadRequestException("Purchase Order wajib memiliki minimal satu baris item.");

        _dbContext.FinPurchaseOrderItems.RemoveRange(purchaseOrder.Items);

        var (poItems, totalAmount) = BuildItems(items, actorUserId);
        foreach (var item in poItems) item.PurchaseOrderId = purchaseOrder.Id;

        purchaseOrder.Items = poItems;
        purchaseOrder.TotalAmount = totalAmount;
        purchaseOrder.ApprovalTier = FinanceApprovalTierResolver.Resolve(totalAmount);
        purchaseOrder.UpdateDateTime = DateTime.UtcNow;
        purchaseOrder.UpdateBy = actorUserId;
        purchaseOrder.RowVersion = Guid.NewGuid();

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw Stale(ex);
        }

        await AuditAsync("Update", purchaseOrder.Id, actorUserId);
        return purchaseOrder;
    }

    // ------------------------------------------------------------------------------------
    // 4. Pembatalan (APPROVED tanpa penerimaan barang -> CANCELLED) — FIN-VAL-103
    //    Karena PO kini langsung APPROVED, pembatalan PO yang belum menerima barang adalah satu-
    //    satunya jalan mengoreksi PO yang salah. DRAFT/PENDING_APPROVAL tetap boleh dibatalkan
    //    supaya data lama dari alur persetujuan yang sudah dihapus tidak tertahan.
    //    Kunci PO yang sama dengan pencatatan GR dipakai: PO APPROVED dapat menerima barang, sehingga tanpa
    //    kunci, GR yang dicatat bersamaan dapat menyelinap di antara pemeriksaan "belum ada GR" dan pembatalan.
    // ------------------------------------------------------------------------------------

    public async Task<FinPurchaseOrder> CancelAsync(
        Guid purchaseOrderId,
        Guid expectedRowVersion,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await BeginTransactionAsync(cancellationToken);
            await AcquireLockAsync($"FIN_PURCHASE_ORDER_{purchaseOrderId}", cancellationToken);

            var purchaseOrder = await _dbContext.FinPurchaseOrders
                .SingleOrDefaultAsync(x => x.Id == purchaseOrderId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Purchase Order tidak ditemukan.");

            EnsureCurrent(purchaseOrder.RowVersion, expectedRowVersion);

            if (purchaseOrder.Status is not (FinPurchaseOrderStatuses.Approved
                or FinPurchaseOrderStatuses.Draft
                or FinPurchaseOrderStatuses.PendingApproval))
                throw new PurchasingValidationException($"PO berstatus {purchaseOrder.Status} tidak dapat dibatalkan.");

            // FIN-VAL-103: PO yang sudah ada penerimaan barang tidak boleh dibatalkan. Kini pengaman UTAMA:
            // PO APPROVED dapat menerima barang, jadi hanya PO yang belum punya penerimaan apa pun yang dibatalkan.
            var hasGoodsReceipt = await _dbContext.FinGoodsReceipts
                .AnyAsync(x => x.PurchaseOrderId == purchaseOrderId && !x.IsDelete, cancellationToken);
            if (hasGoodsReceipt)
                throw new PurchasingValidationException("Purchase Order ini sudah memiliki penerimaan barang dan tidak dapat dibatalkan.");

            purchaseOrder.Status = FinPurchaseOrderStatuses.Cancelled;
            purchaseOrder.UpdateDateTime = DateTime.UtcNow;
            purchaseOrder.UpdateBy = actorUserId;
            purchaseOrder.CancelDateTime = DateTime.UtcNow;
            purchaseOrder.CancelBy = actorUserId;
            purchaseOrder.IsCancel = true;
            purchaseOrder.RowVersion = Guid.NewGuid();

            await _dbContext.SaveChangesAsync(cancellationToken);
            await CommitAsync(transaction, cancellationToken);

            await AuditAsync("Cancel", purchaseOrder.Id, actorUserId);
            return purchaseOrder;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            await RollbackAsync(transaction);
            throw Stale(ex);
        }
        catch
        {
            await RollbackAsync(transaction);
            throw;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    // ------------------------------------------------------------------------------------
    // 5. Penutupan administratif (FULLY_RECEIVED -> CLOSED) — state-transition-matrix.md §B.1.
    //    Bukan pelunasan: tidak ada pembayaran, saldo utang, atau dokumen lain yang disentuh.
    //    Kunci PO yang sama dengan GR/Tukar Faktur dipakai supaya penerimaan atau Tukar Faktur
    //    baru tidak menyelinap di antara penilaian dan perubahan status.
    // ------------------------------------------------------------------------------------

    public async Task<FinPurchaseOrder> CloseAsync(
        Guid purchaseOrderId,
        Guid expectedRowVersion,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await BeginTransactionAsync(cancellationToken);
            await AcquireLockAsync($"FIN_PURCHASE_ORDER_{purchaseOrderId}", cancellationToken);

            var purchaseOrder = await _dbContext.FinPurchaseOrders
                .SingleOrDefaultAsync(x => x.Id == purchaseOrderId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Purchase Order tidak ditemukan.");

            EnsureCurrent(purchaseOrder.RowVersion, expectedRowVersion);

            var goodsReceipts = await _dbContext.FinGoodsReceipts.AsNoTracking()
                .Where(x => x.PurchaseOrderId == purchaseOrderId && !x.IsDelete)
                .Select(x => new ClosureGoodsReceipt(x.Id, x.GRNumber, x.Status))
                .ToListAsync(cancellationToken);
            var goodsReceiptIds = goodsReceipts.Select(x => x.Id).ToList();

            var exchanges = await _dbContext.FinInvoiceExchanges.AsNoTracking()
                .Where(x => !x.IsDelete
                    && (x.PurchaseOrderId == purchaseOrderId
                        || (x.GoodsReceiptId != null && goodsReceiptIds.Contains(x.GoodsReceiptId.Value))))
                .Select(x => new ClosureExchange(x.Id, x.ExchangeNumber, x.GoodsReceiptId, x.Status))
                .ToListAsync(cancellationToken);
            var exchangeIds = exchanges.Select(x => x.Id).ToList();

            var invoices = await _dbContext.FinPurchasingInvoices.AsNoTracking()
                .Where(x => !x.IsDelete && exchangeIds.Contains(x.InvoiceExchangeId))
                .Select(x => new ClosureInvoice(x.InvoiceExchangeId, x.InvoiceNumber, x.Status))
                .ToListAsync(cancellationToken);

            var assessment = PurchaseOrderClosurePolicy.Assess(purchaseOrder.Status, goodsReceipts, exchanges, invoices);
            if (!assessment.CanClose)
                throw new PurchasingValidationException(
                    $"Purchase Order belum dapat ditutup. {string.Join(" ", assessment.BlockingReasons)}");

            purchaseOrder.Status = FinPurchaseOrderStatuses.Closed;
            purchaseOrder.UpdateDateTime = DateTime.UtcNow;
            purchaseOrder.UpdateBy = actorUserId;
            purchaseOrder.RowVersion = Guid.NewGuid();

            await _dbContext.SaveChangesAsync(cancellationToken);
            await CommitAsync(transaction, cancellationToken);

            await AuditAsync("Close", purchaseOrder.Id, actorUserId);
            return purchaseOrder;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            await RollbackAsync(transaction);
            throw Stale(ex);
        }
        catch
        {
            await RollbackAsync(transaction);
            throw;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    // ------------------------------------------------------------------------------------
    // Helper
    // ------------------------------------------------------------------------------------

    private async Task<IDbContextTransaction?> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        if (!_dbContext.Database.IsRelational()) return null;
        return await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
    }

    private Task AcquireLockAsync(string key, CancellationToken cancellationToken) =>
        _dbContext.Database.IsRelational()
            ? _dbContext.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(hashtext({0}));", [key], cancellationToken)
            : Task.CompletedTask;

    private static Task CommitAsync(IDbContextTransaction? transaction, CancellationToken cancellationToken) =>
        transaction is null ? Task.CompletedTask : transaction.CommitAsync(cancellationToken);

    private static Task RollbackAsync(IDbContextTransaction? transaction) =>
        transaction is null ? Task.CompletedTask : transaction.RollbackAsync(CancellationToken.None);

    private static (List<FinPurchaseOrderItem> Items, decimal TotalAmount) BuildItems(
        IReadOnlyList<PurchaseOrderItemRequest> items,
        Guid actorUserId)
    {
        var poItems = new List<FinPurchaseOrderItem>();
        decimal totalAmount = 0m;

        foreach (var item in items)
        {
            var category = ValidateText(item.ProductCategory, "Kategori produk", 100);
            var name = ValidateText(item.ProductName, "Nama produk", 300);
            var unit = ValidateText(item.Unit, "Satuan", 30);
            if (item.Quantity <= 0)
                throw new PurchasingBadRequestException("Kuantitas baris PO harus lebih dari nol.");
            if (item.UnitPrice < 0)
                throw new PurchasingBadRequestException("Harga satuan baris PO tidak boleh negatif.");

            var lineTotal = item.Quantity * item.UnitPrice;
            totalAmount += lineTotal;

            poItems.Add(new FinPurchaseOrderItem
            {
                Id = Guid.NewGuid(),
                ProductCategory = category,
                ProductName = name,
                Unit = unit,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineTotal = lineTotal,
                CreateBy = actorUserId,
                UpdateBy = actorUserId,
                DeleteBy = actorUserId,
                CancelBy = actorUserId
            });
        }

        return (poItems, totalAmount);
    }

    private static string ValidateText(string? value, string label, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new PurchasingBadRequestException($"{label} wajib diisi.");
        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
            throw new PurchasingBadRequestException($"{label} maksimal {maxLength} karakter.");
        return trimmed;
    }

    private static string GeneratePoNumber()
    {
        // KNOWN ISSUE (bersama BE-FIN-029/030): belum memakai provider number-series atomik
        // (QBE-CODE-001..006). Pola GUID ini identik dengan GeneratePaymentNumber milik
        // FinancePaymentService — bukan Count/Max+1, jadi tidak melanggar QBE-CODE, tapi juga
        // bukan format nomor bisnis yang mudah dibaca manusia. Menyusul provider bersama.
        var candidate = $"PO-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}";
        return candidate.Length <= 50 ? candidate : candidate[..50];
    }

    private static void EnsureCurrent(Guid actualRowVersion, Guid expectedRowVersion)
    {
        if (expectedRowVersion == Guid.Empty || actualRowVersion != expectedRowVersion) throw Stale();
    }

    private static PurchasingConflictException Stale(Exception? inner = null) =>
        new("Data telah berubah. Muat ulang sebelum melanjutkan.", inner);

    private Task AuditAsync(string action, Guid purchaseOrderId, Guid actorUserId, object? extra = null) =>
        _loggerService.AuditAsync(LogCategory, $"FinancePurchaseOrder.{action}",
            $"Perubahan Purchase Order dicatat. PurchaseOrderId={purchaseOrderId}",
            extra ?? new { PurchaseOrderId = purchaseOrderId, ActorUserId = actorUserId });
}

public sealed record PurchaseOrderItemRequest(string ProductCategory, string ProductName, string Unit, decimal Quantity, decimal UnitPrice);

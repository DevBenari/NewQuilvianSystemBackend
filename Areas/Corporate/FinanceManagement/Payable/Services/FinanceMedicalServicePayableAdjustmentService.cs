using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.Data;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;

/// <summary>
/// Penyesuaian utang jasa tenaga medis (MEDICAL_SERVICE) — tindak lanjut hilir dari koreksi Medical Fee yang disetujui
/// setelah hasil jasa menjadi utang (keputusan pemilik 18 Desember 2026, K1–K4).
///
/// Pembagian kewenangan: persetujuan koreksi di Medical Fee hanya memberi DASAR untuk mengubah kewajiban; perubahan saldo
/// utang tetap kewenangan Finance dan diputuskan lewat maker-checker yang berdiri sendiri. Dua persetujuan tidak disatukan.
///
/// <list type="bullet">
/// <item>Permohonan dibuat otomatis berstatus REQUESTED oleh <c>MedicalFeeAdjustmentService.ApproveAdjustmentAsync</c> (lewat
/// <see cref="BuildFromMedicalFeeAdjustment"/>) di transaksi yang sama dengan persetujuan koreksi. Tidak ada endpoint
/// pembuatan manual; saldo utang TIDAK berubah sampai Finance menyetujui. Indeks unik
/// <c>UX_FinPayableAdjustment_MdfServiceFeeAdjustmentId</c> menjamin satu koreksi paling banyak satu penyesuaian.</item>
/// <item>Independensi (service dan database): penyetuju/penolak ≠ pengaju permohonan (CK_FinPayableAdjustment_MakerChecker),
/// ≠ pembuat koreksi Medical Fee, dan ≠ penyetuju koreksi Medical Fee. Perbandingan memakai Id pengguna, bukan nama peran.</item>
/// <item>Saat menyetujui, semuanya divalidasi ulang di dalam kunci utang (<c>FIN_PAYABLE_{id}</c>, kunci yang sama dengan
/// pembayaran): koreksi sumber masih Approved dan cocok (utang, arah, nominal), utang tidak CANCELLED, dan saldo cukup.</item>
/// <item>Pengecualian R-2 (<see cref="MedicalServicePayableAdjustmentClassifier"/>): PAYABLE_ALREADY_PAID, REDUCTION_EXCEEDS_OUTSTANDING,
/// FULL_CANCELLATION_REQUIRED. Tidak diposting sebagian, TIDAK membuat saldo negatif dan TIDAK membuat piutang otomatis.
/// Persetujuan ditolak 409 dengan kode spesifik dan permohonan tetap REQUESTED (hanya dapat ditolak dengan alasan).
/// Kode lama OVERPAYMENT_REVIEW tidak lagi dikeluarkan.</item>
/// <item>Persetujuan memperbarui OutstandingAmount/AdjustedAmount/Status utang dan menulis satu mutasi PENYESUAIAN di transaksi
/// yang sama. Invarian Original = Outstanding + Paid + Adjusted tetap terjaga; OriginalAmount tidak diubah.</item>
/// </list>
///
/// BELUM dilakukan (jangan diasumsikan): kejadian akuntansi PENYESUAIAN-HUTANG tidak dikeluarkan — payload kejadian tidak punya
/// ruas arah (DEBIT/CREDIT) dan jalur supplier juga belum mengeluarkannya; kontrak kejadian ini menunggu keputusan Accounting.
/// Pajak: bruto pajak koreksi ikut hanya setelah penyesuaian ini APPROVED (lihat MedicalFeeTaxGrossReader).
///
/// Privasi: nominal dan identitas penerima tidak ditulis ke audit; respons tidak memuat identitas penerima.
/// </summary>
public sealed class FinanceMedicalServicePayableAdjustmentService
{
    private const string LogCategory = "Corporate.FinanceManagement.Payable";
    private const int DefaultPageSize = 25;
    private const int MaxPageSize = 100;

    private readonly ApplicationDbContext _dbContext;
    private readonly FinanceSubledgerMovementService _subledgerMovementService;
    private readonly LoggerService _loggerService;

    public FinanceMedicalServicePayableAdjustmentService(
        ApplicationDbContext dbContext,
        FinanceSubledgerMovementService subledgerMovementService,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _subledgerMovementService = subledgerMovementService;
        _loggerService = loggerService;
    }

    // ------------------------------------------------------------------------------------
    // Pembuatan (dipanggil Medical Fee di transaksi yang sama; TIDAK menyimpan sendiri)
    // ------------------------------------------------------------------------------------

    /// <summary>
    /// Membangun permohonan penyesuaian REQUESTED dari koreksi Medical Fee yang baru disetujui. Pemanggil menambahkannya ke
    /// DbContext dan menyimpannya bersama persetujuan koreksi. <paramref name="requestedBy"/> = penyetuju koreksi Medical Fee
    /// (jejak asal); independensinya ditegakkan saat Finance memutuskan, bukan di sini.
    /// Addition (jasa naik) → CREDIT (utang naik); Deduction (jasa turun) → DEBIT (utang turun).
    /// </summary>
    public static FinPayableAdjustment BuildFromMedicalFeeAdjustment(
        MdfServiceFeeAdjustment source, Guid medicalServicePayableId, Guid requestedBy)
    {
        ArgumentNullException.ThrowIfNull(source);

        var reason = $"Koreksi jasa medis {source.AdjustmentNumber}: {source.Reason}";
        if (reason.Length > 500) reason = reason[..500];

        var numberCandidate = $"PADJ-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}";
        return new FinPayableAdjustment
        {
            AdjustmentNumber = numberCandidate.Length <= 50 ? numberCandidate : numberCandidate[..50],
            PayableType = FinPayableAdjustmentPayableTypes.MedicalService,
            MedicalServicePayableId = medicalServicePayableId,
            MdfServiceFeeAdjustmentId = source.Id,
            Direction = source.Direction == MdfAdjustmentDirections.Addition
                ? FinPayableAdjustmentDirections.Credit
                : FinPayableAdjustmentDirections.Debit,
            Amount = source.Amount,
            Reason = reason,
            Status = FinPayableAdjustmentStatuses.Requested,
            RequestedBy = requestedBy,
            RequestedAt = DateTimeOffset.UtcNow,
            CreateDateTime = DateTime.UtcNow,
            CreateBy = requestedBy
        };
    }

    // ------------------------------------------------------------------------------------
    // Pembacaan
    // ------------------------------------------------------------------------------------

    public async Task<PagedResult<MedicalServicePayableAdjustmentResponse>> GetPagedAsync(
        MedicalServicePayableAdjustmentQuery query, CancellationToken cancellationToken)
    {
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize < 1 ? DefaultPageSize : Math.Min(query.PageSize, MaxPageSize);

        var q = _dbContext.FinPayableAdjustments.AsNoTracking()
            .Where(a => !a.IsDelete
                && a.PayableType == FinPayableAdjustmentPayableTypes.MedicalService
                && a.MedicalServicePayableId != null);

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            var status = query.Status.Trim().ToUpperInvariant();
            q = q.Where(a => a.Status == status);
        }

        if (query.PayableId.HasValue && query.PayableId.Value != Guid.Empty)
        {
            var payableId = query.PayableId.Value;
            q = q.Where(a => a.MedicalServicePayableId == payableId);
        }

        if (query.ExceptionsOnly)
        {
            // Terjemahan SQL dari MedicalServicePayableAdjustmentClassifier.Classify (dijaga tes agar tidak menyimpang):
            // PAYABLE_ALREADY_PAID dan REDUCTION_EXCEEDS_OUTSTANDING = nilai > sisa; FULL_CANCELLATION_REQUIRED = nilai == sisa dan belum dibayar.
            q = q.Where(a => a.Status == FinPayableAdjustmentStatuses.Requested
                && a.Direction == FinPayableAdjustmentDirections.Debit
                && a.MedicalServicePayable!.Status != FinMedicalServicePayableStatuses.Cancelled
                && (a.Amount > a.MedicalServicePayable.OutstandingAmount
                    || (a.Amount == a.MedicalServicePayable.OutstandingAmount && a.MedicalServicePayable.PaidAmount == 0m)));
        }

        var total = await q.CountAsync(cancellationToken);
        var result = new PagedResult<MedicalServicePayableAdjustmentResponse>
        {
            Items = [],
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize)
        };
        if (total == 0 || (long)(pageNumber - 1) * pageSize >= total) return result;

        var items = await q
            .OrderByDescending(a => a.RequestedAt).ThenByDescending(a => a.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new MedicalServicePayableAdjustmentResponse
            {
                Id = a.Id,
                AdjustmentNumber = a.AdjustmentNumber,
                MedicalServicePayableId = a.MedicalServicePayableId!.Value,
                PayableNumber = a.MedicalServicePayable!.PayableNumber,
                PayableStatus = a.MedicalServicePayable.Status,
                PayableOutstandingAmount = a.MedicalServicePayable.OutstandingAmount,
                PayablePaidAmount = a.MedicalServicePayable.PaidAmount,
                Direction = a.Direction,
                Amount = a.Amount,
                Reason = a.Reason,
                Status = a.Status,
                MdfServiceFeeAdjustmentId = a.MdfServiceFeeAdjustmentId,
                MedicalFeeAdjustmentNumber = a.MdfServiceFeeAdjustment != null ? a.MdfServiceFeeAdjustment.AdjustmentNumber : null,
                ServiceFeeId = a.MdfServiceFeeAdjustment != null ? a.MdfServiceFeeAdjustment.ServiceFeeId : (Guid?)null,
                RequestedBy = a.RequestedBy,
                RequestedAt = a.RequestedAt,
                ApprovedBy = a.ApprovedBy,
                ApprovedAt = a.ApprovedAt,
                RejectionReason = a.RejectionReason,
                RowVersion = a.RowVersion
            })
            .ToListAsync(cancellationToken);

        foreach (var item in items) ApplyException(item);
        result.Items = items;
        return result;
    }

    private static void ApplyException(MedicalServicePayableAdjustmentResponse item)
    {
        // Hanya permohonan yang masih menunggu keputusan; yang sudah diputuskan tidak ditandai.
        if (item.Status != FinPayableAdjustmentStatuses.Requested) return;

        var code = MedicalServicePayableAdjustmentClassifier.Classify(
            item.Direction, item.Amount, item.PayableStatus, item.PayableOutstandingAmount, item.PayablePaidAmount);
        if (code is null) return;

        item.ExceptionCode = code;
        item.ExceptionMessage = MedicalServicePayableAdjustmentClassifier.BuildMessage(code, item.Amount, item.PayableOutstandingAmount);
    }

    // ------------------------------------------------------------------------------------
    // Keputusan Finance
    // ------------------------------------------------------------------------------------

    public Task<FinPayableAdjustment> ApproveAsync(
        Guid adjustmentId, Guid expectedRowVersion, Guid actorUserId, CancellationToken cancellationToken) =>
        DecideAsync(adjustmentId, expectedRowVersion, actorUserId, approve: true, rejectionReason: null, cancellationToken);

    public Task<FinPayableAdjustment> RejectAsync(
        Guid adjustmentId, Guid expectedRowVersion, string? rejectionReason, Guid actorUserId, CancellationToken cancellationToken)
    {
        var reason = (rejectionReason ?? string.Empty).Trim();
        if (reason.Length == 0) throw new PayableBadRequestException("Alasan penolakan wajib diisi.");
        if (reason.Length > 500) throw new PayableBadRequestException("Alasan penolakan maksimal 500 karakter.");
        return DecideAsync(adjustmentId, expectedRowVersion, actorUserId, approve: false, reason, cancellationToken);
    }

    private async Task<FinPayableAdjustment> DecideAsync(
        Guid adjustmentId, Guid expectedRowVersion, Guid actorUserId, bool approve, string? rejectionReason,
        CancellationToken cancellationToken)
    {
        if (actorUserId == Guid.Empty)
            throw new PayableValidationException("Identitas pengguna tidak dikenali; keputusan tidak dapat dicatat.");

        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await BeginTransactionAsync(cancellationToken);

            var adjustment = await _dbContext.FinPayableAdjustments
                .SingleOrDefaultAsync(x => x.Id == adjustmentId && !x.IsDelete
                    && x.PayableType == FinPayableAdjustmentPayableTypes.MedicalService, cancellationToken)
                ?? throw new KeyNotFoundException("Penyesuaian utang jasa medis tidak ditemukan.");
            EnsureCurrent(adjustment.RowVersion, expectedRowVersion);

            if (adjustment.Status != FinPayableAdjustmentStatuses.Requested)
                throw new PayableValidationException("Permohonan ini sudah diputuskan sebelumnya.");
            if (adjustment.MedicalServicePayableId is not Guid payableId)
                throw new PayableValidationException("Penyesuaian ini tidak menunjuk utang jasa medis.");

            // Independensi (service): lapis DB hanya menjaga ApprovedBy <> RequestedBy.
            if (actorUserId == adjustment.RequestedBy)
                throw new PayableValidationException(
                    "Pengaju tidak boleh memutuskan permohonannya sendiri. Mintalah pengguna Finance lain yang berwenang.");

            MdfServiceFeeAdjustment? source = null;
            if (adjustment.MdfServiceFeeAdjustmentId is Guid sourceId)
            {
                source = await _dbContext.MdfServiceFeeAdjustments.AsNoTracking()
                    .SingleOrDefaultAsync(s => s.Id == sourceId, cancellationToken);
                if (source is not null && (actorUserId == source.RequestedBy || actorUserId == source.ApprovedBy))
                    throw new PayableValidationException(
                        "Pembuat atau penyetuju koreksi di Medical Fee tidak boleh memutuskan penyesuaian utang dari koreksi yang sama. " +
                        "Mintalah pengguna Finance lain yang berwenang.");
            }

            // Kunci yang sama dengan pembayaran dan koreksi pajak: saldo tidak berubah di antara pemeriksaan dan penulisan.
            await AcquireLockAsync($"FIN_PAYABLE_{payableId:N}", cancellationToken);
            var payable = await _dbContext.FinMedicalServicePayables
                .SingleOrDefaultAsync(x => x.Id == payableId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Utang jasa medis tidak ditemukan.");

            var now = DateTimeOffset.UtcNow;
            if (approve)
            {
                if (payable.Status == FinMedicalServicePayableStatuses.Cancelled)
                    throw new PayableValidationException("Utang jasa medis yang sudah dibatalkan tidak dapat disesuaikan.");

                ValidateSource(adjustment, source, payable);
                ApplyToPayable(adjustment, payable, actorUserId, now, out var balanceBefore, out var increases);

                adjustment.Status = FinPayableAdjustmentStatuses.Approved;
                adjustment.ApprovedBy = actorUserId;
                adjustment.ApprovedAt = now;
                StampAdjustment(adjustment, actorUserId);

                // FIN-VAL-329: perubahan OutstandingAmount menulis satu mutasi PENYESUAIAN di transaksi yang sama.
                await _subledgerMovementService.RecordMedicalServicePayableMovementAsync(
                    payable: payable,
                    movementType: FinMedicalServicePayableMovementTypes.Penyesuaian,
                    amount: adjustment.Amount,
                    balanceBefore: balanceBefore,
                    occurredAt: now,
                    actorUserId: actorUserId,
                    correlationId: payable.Id,
                    causationId: adjustment.Id,
                    increasesBalance: increases,
                    referenceNumber: adjustment.AdjustmentNumber,
                    notes: adjustment.Reason.Length <= 500 ? adjustment.Reason : adjustment.Reason[..500],
                    cancellationToken: cancellationToken);
            }
            else
            {
                adjustment.Status = FinPayableAdjustmentStatuses.Rejected;
                adjustment.RejectionReason = rejectionReason;
                adjustment.ApprovedBy = actorUserId;
                adjustment.ApprovedAt = now;
                StampAdjustment(adjustment, actorUserId);
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            await CommitAsync(transaction, cancellationToken);

            // Tanpa nominal dan tanpa identitas penerima (permission-audit-matrix.md X).
            await _loggerService.AuditAsync(LogCategory,
                approve ? "FinanceMedicalServicePayable.Adjustment.Approve" : "FinanceMedicalServicePayable.Adjustment.Reject",
                $"Penyesuaian utang jasa medis diputuskan. EntityId={adjustment.Id} PayableId={payable.Id}",
                new
                {
                    EntityId = adjustment.Id,
                    PayableId = payable.Id,
                    MedicalFeeAdjustmentId = adjustment.MdfServiceFeeAdjustmentId,
                    ActorUserId = actorUserId
                });
            return adjustment;
        }
        catch (DbUpdateConcurrencyException exception)
        {
            await RollbackAsync(transaction);
            throw new PayableConflictException("Data telah berubah. Muat ulang sebelum melanjutkan.", exception);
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

    /// <summary>Koreksi sumber harus masih sah dan cocok dengan permohonan; tanpa sumber (baris tanpa tautan) tidak ada yang dicocokkan.</summary>
    private static void ValidateSource(FinPayableAdjustment adjustment, MdfServiceFeeAdjustment? source, FinMedicalServicePayable payable)
    {
        if (adjustment.MdfServiceFeeAdjustmentId is null) return;

        if (source is null || source.IsDelete || source.Status != MdfAdjustmentStatuses.Approved)
            throw new PayableConflictException(
                "Koreksi Medical Fee yang menjadi dasar penyesuaian ini sudah tidak berstatus Approved. Tolak permohonan ini dan periksa koreksinya.");

        var expectedDirection = source.Direction == MdfAdjustmentDirections.Addition
            ? FinPayableAdjustmentDirections.Credit
            : FinPayableAdjustmentDirections.Debit;
        if (source.ServiceFeeId != payable.SourceMedicalServiceFeeId
            || source.Amount != adjustment.Amount
            || expectedDirection != adjustment.Direction)
            throw new PayableConflictException(
                "Permohonan tidak lagi cocok dengan koreksi Medical Fee asalnya (hasil jasa, arah, atau nominal berbeda). Tolak permohonan ini dan periksa koreksinya.");
    }

    /// <summary>
    /// Mengubah saldo utang. DEBIT mengurangi sisa dan menambah AdjustedAmount; CREDIT menambah sisa dan mengurangi AdjustedAmount
    /// (Original = Outstanding + Paid + Adjusted tetap). Status mengikuti saldo: lunas bila sisa 0, sebagian bila sudah ada pembayaran.
    /// </summary>
    private static void ApplyToPayable(
        FinPayableAdjustment adjustment, FinMedicalServicePayable payable, Guid actorUserId, DateTimeOffset now,
        out decimal balanceBefore, out bool increases)
    {
        balanceBefore = payable.OutstandingAmount;
        increases = adjustment.Direction == FinPayableAdjustmentDirections.Credit;

        if (!increases)
        {
            // R-2 (BE-FIN-ADJ-002): klasifikasi yang sama dengan daftar. Pengecualian TIDAK diposting sebagian, TIDAK membuat saldo
            // negatif dan TIDAK membuat piutang otomatis; permohonan tetap REQUESTED dan hanya dapat ditolak. FULL_CANCELLATION_REQUIRED
            // menunggu jalur pembatalan penuh (kontrak pembalikan belum disahkan, lihat FinanceSupplierPayableService.PayableCancellationReversalRatified).
            var exceptionCode = MedicalServicePayableAdjustmentClassifier.Classify(
                adjustment.Direction, adjustment.Amount, payable.Status, payable.OutstandingAmount, payable.PaidAmount);
            if (exceptionCode is not null)
                throw new PayableAdjustmentExceptionException(
                    exceptionCode,
                    MedicalServicePayableAdjustmentClassifier.BuildMessage(exceptionCode, adjustment.Amount, payable.OutstandingAmount));

            payable.OutstandingAmount -= adjustment.Amount;
            payable.AdjustedAmount += adjustment.Amount;
        }
        else
        {
            payable.OutstandingAmount += adjustment.Amount;
            payable.AdjustedAmount -= adjustment.Amount;
        }

        payable.Status = payable.OutstandingAmount == 0m
            ? FinMedicalServicePayableStatuses.Paid
            : payable.PaidAmount > 0m
                ? FinMedicalServicePayableStatuses.Partial
                : FinMedicalServicePayableStatuses.Outstanding;
        payable.UpdateDateTime = now.UtcDateTime;
        payable.UpdateBy = actorUserId;
        payable.RowVersion = Guid.NewGuid();
    }

    private static void StampAdjustment(FinPayableAdjustment adjustment, Guid actorUserId)
    {
        adjustment.UpdateDateTime = DateTime.UtcNow;
        adjustment.UpdateBy = actorUserId;
        adjustment.RowVersion = Guid.NewGuid();
    }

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

    private static void EnsureCurrent(Guid actualRowVersion, Guid expectedRowVersion)
    {
        if (expectedRowVersion == Guid.Empty || actualRowVersion != expectedRowVersion)
            throw new PayableConflictException("Data telah berubah. Muat ulang sebelum melanjutkan.");
    }
}

/// <summary>
/// Penyesuaian utang berstatus pengecualian R-2 (lihat <see cref="MedicalServicePayableAdjustmentClassifier"/>). Dipetakan
/// controller ke 409 dengan <c>errors.code</c> = <see cref="Code"/>; permohonan tetap REQUESTED untuk Finance (hanya dapat ditolak).
/// </summary>
public sealed class PayableAdjustmentExceptionException(string code, string message) : Exception(message)
{
    /// <summary>Salah satu <see cref="MedicalServicePayableAdjustmentExceptionCodes"/>.</summary>
    public string Code { get; } = code;
}

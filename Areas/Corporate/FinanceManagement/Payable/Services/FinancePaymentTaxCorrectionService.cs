using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;

/// <summary>
/// Koreksi Potongan Pajak pada pembayaran yang sudah dibayar (BE-FIN-155, FIN-DES-149, FIN-DEC-297, FR-FIN-294).
///
/// Catatan lama TIDAK diubah. Koreksi menambah dua baris pada pembayaran yang sama:
/// <list type="number">
/// <item><b>Pembalik</b> — salinan baris asli (jenis, arah, nilai, rincian pajak) bertanda <c>IsReversal</c> dan menunjuk baris asli
/// lewat <c>ReversalOfDeductionId</c>. Satu baris hanya dapat dibalik sekali (FIN-VAL-324: service → 409, unique parsial di DB).</item>
/// <item><b>Pengganti</b> — <c>RECALCULATE</c> untuk baris PPh 21 sistem: dihitung ulang mesin pajak dari data terkini (misalnya
/// status NPWP yang sudah diperbaiki) untuk masa pajak asal; <c>MANUAL</c> untuk baris yang memang diketik: DPP × tarif
/// (FIN-VAL-322). Nilai nol → tanpa baris pengganti.</item>
/// </list>
/// Keduanya bermasa pajak transaksi asal dan beralasan (10–500 karakter, FIN-VAL-325). Transfer bersih, total potongan pembayaran,
/// dan sisa utang TIDAK berubah; selisih uang diselesaikan petugas lewat koreksi utang yang sudah ada. <c>DifferenceAmount</c> =
/// nilai asli − nilai pengganti (positif = kelebihan potong).
///
/// Kejadian akuntansi koreksi DITULIS ke outbox tetapi DITAHAN (status HELD) sampai Accounting memutuskan kodenya (FIN-OQ-151);
/// worker pengirim hanya mengirim baris PENDING.
/// </summary>
public sealed class FinancePaymentTaxCorrectionService
{
    /// <summary>Mode koreksi untuk baris PPh 21 yang dihitung sistem.</summary>
    public const string ModeRecalculate = "RECALCULATE";

    /// <summary>Mode koreksi untuk baris pajak yang diketik petugas.</summary>
    public const string ModeManual = "MANUAL";

    /// <summary>
    /// Kode kejadian SEMENTARA untuk koreksi potongan pajak. Bukan bagian katalog yang diratifikasi: FIN-OQ-151 menanyakan apakah
    /// koreksi butuh kode sendiri atau cukup kejadian penyesuaian yang ada. Baris dengan kode ini selalu ditulis berstatus HELD.
    /// </summary>
    public const string ProvisionalCorrectionEventTypeCode = "KOREKSI-POTONGAN-PAJAK";

    private const string HoldReason =
        "Ditahan menunggu FIN-OQ-151: kode kejadian akuntansi koreksi potongan pajak belum diputuskan Accounting.";

    private const int ReasonMinLength = 10;
    private const int ReasonMaxLength = 500;
    private const string LogCategory = "Corporate.FinanceManagement.Payable";

    private readonly ApplicationDbContext _dbContext;
    private readonly FinanceMedicalServiceTaxService _medicalServiceTaxService;
    private readonly FinanceAccountingOutboxService _accountingOutboxService;
    private readonly LoggerService _loggerService;

    public FinancePaymentTaxCorrectionService(
        ApplicationDbContext dbContext,
        FinanceMedicalServiceTaxService medicalServiceTaxService,
        FinanceAccountingOutboxService accountingOutboxService,
        LoggerService loggerService)
    {
        _dbContext = dbContext;
        _medicalServiceTaxService = medicalServiceTaxService;
        _accountingOutboxService = accountingOutboxService;
        _loggerService = loggerService;
    }

    public async Task<PaymentTaxCorrectionResult> CorrectAsync(
        Guid paymentId,
        Guid deductionId,
        PaymentTaxCorrectionRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        // Validasi isian lebih dulu (400) — tidak butuh database.
        var mode = (request.Mode ?? string.Empty).Trim().ToUpperInvariant();
        if (mode is not (ModeRecalculate or ModeManual))
            throw new PaymentBadRequestException("Mode koreksi harus RECALCULATE atau MANUAL.");

        // FIN-VAL-325
        var reason = (request.Reason ?? string.Empty).Trim();
        if (reason.Length < ReasonMinLength || reason.Length > ReasonMaxLength)
            throw new PaymentBadRequestException($"Alasan koreksi wajib diisi {ReasonMinLength}–{ReasonMaxLength} karakter.");

        if (request.ExpectedRowVersion == Guid.Empty)
            throw new PaymentBadRequestException("Versi data pembayaran (expectedRowVersion) wajib diisi.");

        IDbContextTransaction? transaction = null;
        try
        {
            transaction = await BeginTransactionAsync(cancellationToken);
            await AcquireLockAsync($"FIN_PAYMENT_{paymentId:N}", cancellationToken);

            var payment = await _dbContext.FinPayments
                .Include(x => x.Allocations)
                .Include(x => x.Deductions)
                .SingleOrDefaultAsync(x => x.Id == paymentId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Pembayaran tidak ditemukan.");

            if (payment.RowVersion != request.ExpectedRowVersion)
                throw new PaymentConflictException("Data pembayaran telah berubah. Muat ulang sebelum melanjutkan.");

            var original = payment.Deductions.SingleOrDefault(d => d.Id == deductionId && !d.IsDelete)
                ?? throw new KeyNotFoundException("Baris potongan tidak ditemukan pada pembayaran ini.");

            // FIN-VAL-323: hanya pembayaran PAID dan hanya baris jenis pajak.
            if (payment.Status != FinPaymentStatuses.Paid)
                throw new PaymentValidationException(
                    $"Koreksi potongan pajak hanya untuk pembayaran yang sudah dibayar. Status saat ini: {payment.Status}.");
            if (!FinancePaymentService.IsTaxDeductionType(original.DeductionType))
                throw new PaymentValidationException("Hanya baris potongan pajak (PPH21, PPH23, PPH4_2) yang dapat dikoreksi.");
            if (original.IsReversal)
                throw new PaymentValidationException("Baris pembalik tidak dapat dikoreksi.");

            // FIN-VAL-324 (lapis service): satu baris dikoreksi paling banyak sekali.
            var alreadyReversed = payment.Deductions.Any(d => !d.IsDelete && d.ReversalOfDeductionId == original.Id)
                || await _dbContext.FinPaymentDeductions.AsNoTracking()
                    .AnyAsync(d => d.ReversalOfDeductionId == original.Id, cancellationToken);
            if (alreadyReversed)
                throw new PaymentConflictException("Baris potongan pajak ini sudah pernah dikoreksi.");

            if (original.IsSystemCalculated && mode != ModeRecalculate)
                throw new PaymentBadRequestException("Baris PPh 21 yang dihitung sistem hanya dapat dikoreksi dengan mode RECALCULATE.");
            if (!original.IsSystemCalculated && mode != ModeManual)
                throw new PaymentBadRequestException("Baris pajak yang diketik petugas hanya dapat dikoreksi dengan mode MANUAL.");

            // Masa pajak asal. Baris lama yang belum bermasa memakai tanggal bayar (WIB), aturan yang sama dengan mark-paid.
            var originalPeriodDate = FinanceBusinessDate.ToDateOnly(payment.PaidAt ?? DateTimeOffset.UtcNow);
            var taxPeriodYear = original.TaxPeriodYear ?? originalPeriodDate.Year;
            var taxPeriodMonth = original.TaxPeriodMonth ?? (short)originalPeriodDate.Month;
            var now = DateTime.UtcNow;

            var reversal = new FinPaymentDeduction
            {
                PaymentId = payment.Id,
                DeductionType = original.DeductionType,
                Direction = original.Direction,
                Amount = original.Amount,
                Reason = original.Reason,
                ReferenceNumber = original.ReferenceNumber,
                TaxableGrossAmount = original.TaxableGrossAmount,
                TaxBaseAmount = original.TaxBaseAmount,
                TaxRatePercent = original.TaxRatePercent,
                TaxPolicyVersion = original.TaxPolicyVersion,
                TaxCalculationJson = original.TaxCalculationJson,
                // Pembalik baris sistem tetap bertanda sistem supaya data tahun berjalan (cara kumulatif) ikut berkurang.
                IsSystemCalculated = original.IsSystemCalculated,
                IsReversal = true,
                ReversalOfDeductionId = original.Id,
                TaxPeriodYear = taxPeriodYear,
                TaxPeriodMonth = taxPeriodMonth,
                CorrectionReason = reason,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            var replacement = mode == ModeRecalculate
                ? await BuildRecalculatedReplacementAsync(payment, original, originalPeriodDate, actorUserId, cancellationToken)
                : BuildManualReplacement(request, original, actorUserId);

            if (replacement is not null)
            {
                replacement.PaymentId = payment.Id;
                replacement.TaxPeriodYear = taxPeriodYear;
                replacement.TaxPeriodMonth = taxPeriodMonth;
                replacement.CorrectionReason = reason;
                replacement.CreateDateTime = now;
                replacement.CreateBy = actorUserId;
            }

            var replacementAmount = replacement?.Amount ?? 0m;
            var differenceAmount = original.Amount - replacementAmount;

            // Transfer bersih, total potongan, dan sisa utang sengaja TIDAK diubah (FIN-DES-149).
            payment.Deductions.Add(reversal);
            if (replacement is not null) payment.Deductions.Add(replacement);
            payment.UpdateDateTime = now;
            payment.UpdateBy = actorUserId;
            payment.RowVersion = Guid.NewGuid();

            // Kejadian koreksi ditulis lalu ditahan (FIN-OQ-151). Tanpa selisih tidak ada yang perlu dijurnal.
            if (differenceAmount != 0m)
            {
                var eventOccurredAt = DateTimeOffset.UtcNow;
                var staged = await _accountingOutboxService.StageEventAsync(new AccountingOutboxEventRequest
                {
                    EventTypeCode = ProvisionalCorrectionEventTypeCode,
                    SourceTransactionId = payment.PaymentNumber,
                    EventOccurredAt = eventOccurredAt,
                    AccountingDate = FinanceBusinessDate.ToDateOnly(eventOccurredAt),
                    Amount = Math.Abs(differenceAmount),
                    CorrelationId = payment.Id,
                    CausationId = reversal.Id,
                    ActorUserId = actorUserId,
                    Components =
                    [
                        new AccountingEventComponent($"PEMBALIK-{original.DeductionType}", original.Amount),
                        new AccountingEventComponent($"PENGGANTI-{original.DeductionType}", replacementAmount)
                    ]
                }, cancellationToken);
                staged.DeliveryStatus = FinAccountingEventDeliveryStatuses.Held;
                staged.HoldReason = HoldReason;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            if (transaction is not null) await transaction.CommitAsync(cancellationToken);

            // permission-audit-matrix.md X: id pembayaran, id baris asli, selisih, alasan, pelaku — tanpa nama penerima.
            await _loggerService.AuditAsync(LogCategory, "FinancePayment.TaxCorrected",
                $"Koreksi potongan pajak dicatat. PaymentId={payment.Id} DeductionId={original.Id}",
                new
                {
                    PaymentId = payment.Id,
                    OriginalDeductionId = original.Id,
                    ReversalDeductionId = reversal.Id,
                    ReplacementDeductionId = replacement?.Id,
                    DifferenceAmount = differenceAmount,
                    Reason = reason,
                    ActorUserId = actorUserId
                });

            return new PaymentTaxCorrectionResult(payment.Id, original.Id, reversal.Id, replacement?.Id, differenceAmount);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            await RollbackAsync(transaction);
            // FIN-VAL-324 (lapis database): koreksi bersamaan atas baris yang sama.
            throw new PaymentConflictException("Baris potongan pajak ini sudah pernah dikoreksi.", exception);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            await RollbackAsync(transaction);
            throw new PaymentConflictException("Data pembayaran telah berubah. Muat ulang sebelum melanjutkan.", exception);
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

    /// <summary>
    /// RECALCULATE: PPh 21 jasa medis dihitung ulang mesin pajak dari data terkini (status NPWP, kebijakan yang berlaku pada masa
    /// asal) atas bruto baris asli, dengan pembayaran ini dikecualikan dari data tahun berjalan supaya tidak terhitung dua kali.
    /// </summary>
    private async Task<FinPaymentDeduction?> BuildRecalculatedReplacementAsync(
        FinPayment payment, FinPaymentDeduction original, DateOnly originalPeriodDate, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (payment.PaymentType != FinPaymentTypes.MedicalService || original.DeductionType != FinPaymentDeductionTypes.Pph21)
            throw new PaymentValidationException("Mode RECALCULATE hanya untuk baris PPh 21 sistem pada pembayaran jasa medis.");

        var grossAmount = original.TaxableGrossAmount
            ?? throw new PaymentValidationException("Baris asli tidak menyimpan bruto dasar pajak sehingga tidak dapat dihitung ulang.");

        var payableIds = payment.Allocations
            .Where(a => !a.IsDelete && !a.IsReversal && a.MedicalServicePayableId.HasValue)
            .Select(a => a.MedicalServicePayableId!.Value)
            .ToList();
        var payeeTypes = await _dbContext.FinMedicalServicePayables.AsNoTracking()
            .Where(p => payableIds.Contains(p.Id))
            .Select(p => p.PayeeType)
            .Distinct()
            .ToListAsync(cancellationToken);
        if (payeeTypes.Count != 1)
            throw new PaymentValidationException("Jenis penerima utang jasa medis pada pembayaran ini tidak dapat ditentukan.");

        // Koreksi hanya melihat pembayaran yang sudah dibayar pada masa asal (gabungan sebulan, K-04).
        var tax = await _medicalServiceTaxService.CalculateAsync(
            payeeTypes[0], payment.PayeeReferenceId, grossAmount, originalPeriodDate, payment.Id,
            includeUnpaidApproved: false, cancellationToken);
        if (!tax.IsValid)
            throw new PaymentValidationException("PPh 21 jasa medis belum dapat dihitung ulang: " + string.Join(" ", tax.Issues));
        if (tax.TaxAmount!.Value <= 0m) return null;

        return new FinPaymentDeduction
        {
            DeductionType = FinPaymentDeductionTypes.Pph21,
            Direction = original.Direction,
            Amount = tax.TaxAmount.Value,
            Reason = original.Reason,
            TaxableGrossAmount = tax.GrossAmount,
            TaxBaseAmount = tax.TaxBaseAmount,
            TaxRatePercent = tax.EffectiveRatePercent,
            TaxPolicyVersion = tax.PolicyVersion,
            TaxCalculationJson = tax.CalculationJson,
            IsSystemCalculated = true,
            CreateBy = actorUserId
        };
    }

    /// <summary>MANUAL: aturan yang sama dengan baris ketik saat menyusun pembayaran (FIN-VAL-322) lewat BuildDeduction.</summary>
    private static FinPaymentDeduction BuildManualReplacement(
        PaymentTaxCorrectionRequest request, FinPaymentDeduction original, Guid actorUserId)
    {
        var replacement = FinancePaymentService.BuildDeduction(new PaymentDeductionRequest(
            DeductionType: original.DeductionType,
            Direction: original.Direction,
            Amount: request.Amount ?? 0m,
            Reason: original.Reason,
            ReferenceNumber: original.ReferenceNumber,
            TaxableGrossAmount: original.TaxableGrossAmount,
            TaxBaseAmount: request.TaxBaseAmount,
            TaxRatePercent: request.TaxRatePercent,
            IsSystemCalculated: false), actorUserId);
        return replacement;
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

    private static async Task RollbackAsync(IDbContextTransaction? transaction)
    {
        if (transaction is null) return;
        try
        {
            await transaction.RollbackAsync(CancellationToken.None);
        }
        catch (InvalidOperationException)
        {
            // Transaksi sudah selesai; kesalahan asli tetap yang dilaporkan.
        }
    }
}

/// <summary>Hasil koreksi: id baris asli, pembalik, pengganti (null bila nilai pengganti nol), dan selisih.</summary>
public sealed record PaymentTaxCorrectionResult(
    Guid PaymentId,
    Guid OriginalDeductionId,
    Guid ReversalDeductionId,
    Guid? ReplacementDeductionId,
    decimal DifferenceAmount);

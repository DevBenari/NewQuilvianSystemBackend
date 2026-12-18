using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;

/// <summary>
/// AP-BE-08 (Fase 8): rekonsiliasi baca-saja utang jasa medis. Membandingkan, per utang, nilai jasa Medical Fee, nilai awal +
/// penyesuaian, sisa, terbayar, mutasi buku, dan alokasi pembayaran; per pembayaran, total, alokasi, potongan, dan transfer
/// bersih; serta memastikan PPh 21 tidak dobel dan AP/Payroll tidak berjalan bersamaan untuk hasil jasa yang sama.
/// Tidak mengubah data dan tidak membuka transaksi. Nama penerima tidak dimuat.
///
/// Efisiensi: satu query utang (proyeksi kolom, batas pindai 5.000), lalu satu query per sumber pembanding (alokasi, mutasi,
/// hasil jasa, klaim Payroll, pembayaran, potongan) yang dibatasi himpunan Id utang tersebut. Penyelesaian di memori.
/// </summary>
public sealed class FinanceMedicalServicePayableReconciliationService
{
    private readonly ApplicationDbContext _dbContext;

    public FinanceMedicalServicePayableReconciliationService(ApplicationDbContext dbContext) => _dbContext = dbContext;

    private sealed record PayableRow(
        Guid Id, string PayableNumber, string Status, decimal Original, decimal Paid, decimal Adjusted, decimal Outstanding,
        Guid FeeId);

    public async Task<MedicalServicePayableReconciliationResponse> ReconcileAsync(
        MedicalServicePayableReconciliationQuery query, CancellationToken cancellationToken)
    {
        var maxExceptions = query.MaxExceptions ?? MedicalServicePayableReconciliationLimits.DefaultMaxExceptions;
        if (maxExceptions < 1 || maxExceptions > MedicalServicePayableReconciliationLimits.MaxAllowedExceptions)
            throw new PayableBadRequestException(
                $"Batas pengecualian harus 1 sampai {MedicalServicePayableReconciliationLimits.MaxAllowedExceptions}.");

        var periodCode = string.IsNullOrWhiteSpace(query.PeriodCode) ? null : query.PeriodCode.Trim();
        var q = _dbContext.FinMedicalServicePayables.AsNoTracking().Where(x => !x.IsDelete);
        if (periodCode is not null) q = q.Where(x => x.PeriodCode == periodCode);

        var scan = MedicalServicePayableReconciliationLimits.MaxScan;
        var rows = await q
            .OrderBy(x => x.RecognizedAt).ThenBy(x => x.Id)
            .Take(scan + 1)
            .Select(x => new PayableRow(
                x.Id, x.PayableNumber, x.Status, x.OriginalAmount, x.PaidAmount, x.AdjustedAmount, x.OutstandingAmount,
                x.SourceMedicalServiceFeeId))
            .ToListAsync(cancellationToken);

        var response = new MedicalServicePayableReconciliationResponse { PeriodCode = periodCode };
        if (rows.Count > scan)
        {
            response.Truncated = true;
            rows.RemoveAt(rows.Count - 1);
        }

        response.PayableCount = rows.Count;
        response.TotalOriginal = rows.Sum(r => r.Original);
        response.TotalAdjusted = rows.Sum(r => r.Adjusted);
        response.TotalPaid = rows.Sum(r => r.Paid);
        response.TotalOutstanding = rows.Sum(r => r.Outstanding);
        if (rows.Count == 0) return response;

        var all = new List<MedicalServicePayableReconciliationException>();
        var ids = rows.Select(r => r.Id).ToList();
        var feeIds = rows.Select(r => r.FeeId).Distinct().ToList();

        // ── Pembanding per utang ────────────────────────────────────────────────────────────────
        var allocations = await _dbContext.FinPaymentAllocations.AsNoTracking()
            .Where(a => !a.IsDelete && a.MedicalServicePayableId != null && ids.Contains(a.MedicalServicePayableId.Value)
                && !a.Payment!.IsDelete)
            .Select(a => new AllocationRow(
                a.MedicalServicePayableId!.Value, a.PaymentId, a.Amount, a.IsReversal, a.Payment!.Status))
            .ToListAsync(cancellationToken);
        var paidAllocatedByPayable = allocations
            .Where(a => a.PaymentStatus == FinPaymentStatuses.Paid)
            .GroupBy(a => a.PayableId)
            .ToDictionary(g => g.Key, g => g.Sum(a => a.IsReversal ? -a.Amount : a.Amount));
        response.TotalPaidAllocated = paidAllocatedByPayable.Values.Sum();

        var movements = await _dbContext.FinMedicalServicePayableMovements.AsNoTracking()
            .Where(m => !m.IsDelete && ids.Contains(m.MedicalServicePayableId))
            .Select(m => new MovementRow(
                m.MedicalServicePayableId, m.MovementType, m.Amount, m.BalanceAfter, m.OccurredAt, m.CreateDateTime))
            .ToListAsync(cancellationToken);
        var movementsByPayable = movements.GroupBy(m => m.PayableId).ToDictionary(g => g.Key, g => g.ToList());

        var fees = await _dbContext.MdfServiceFees.AsNoTracking()
            .Where(f => !f.IsDelete && feeIds.Contains(f.Id))
            .Select(f => new { f.Id, f.PaymentRoute, f.FinalAmount })
            .ToDictionaryAsync(f => f.Id, cancellationToken);
        response.TotalFeeFinal = rows.Where(r => fees.ContainsKey(r.FeeId)).Sum(r => fees[r.FeeId].FinalAmount);

        var claimedFeeIds = (await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
                .Where(c => !c.IsDelete
                    && c.SourceType == PayrollVariableInputSources.MedicalServiceFee
                    && c.SourceId != null && feeIds.Contains(c.SourceId.Value)
                    && c.InputStatus != "Cancelled" && c.InputStatus != "Rejected")
                .Select(c => c.SourceId!.Value)
                .ToListAsync(cancellationToken))
            .ToHashSet();

        var differences = await MedicalServicePayableDifferenceReader.ReadAsync(_dbContext, ids, cancellationToken);

        foreach (var r in rows)
        {
            if (r.Original != r.Outstanding + r.Paid + r.Adjusted)
                all.Add(ForPayable(r, MedicalServicePayableReconciliationExceptionCodes.BalanceInvariant,
                    "Nilai awal tidak sama dengan sisa + terbayar + penyesuaian.", r.Original, r.Outstanding + r.Paid + r.Adjusted));

            if (r.Outstanding < 0m)
                all.Add(ForPayable(r, MedicalServicePayableReconciliationExceptionCodes.NegativeOutstanding,
                    "Sisa utang bernilai negatif.", 0m, r.Outstanding));

            if (r.Status != FinMedicalServicePayableStatuses.Cancelled)
            {
                var expectedStatus = r.Outstanding == 0m
                    ? FinMedicalServicePayableStatuses.Paid
                    : r.Paid > 0m ? FinMedicalServicePayableStatuses.Partial : FinMedicalServicePayableStatuses.Outstanding;
                if (r.Status != expectedStatus)
                    all.Add(ForPayable(r, MedicalServicePayableReconciliationExceptionCodes.StatusBalanceMismatch,
                        $"Status {r.Status} tidak sesuai saldo; seharusnya {expectedStatus}.", null, null));
            }

            if (movementsByPayable.TryGetValue(r.Id, out var list))
            {
                var last = list.OrderBy(m => m.OccurredAt).ThenBy(m => m.CreateDateTime).Last();
                if (last.BalanceAfter != r.Outstanding)
                    all.Add(ForPayable(r, MedicalServicePayableReconciliationExceptionCodes.MovementBalanceMismatch,
                        "Saldo sesudah mutasi terakhir tidak sama dengan sisa utang.", r.Outstanding, last.BalanceAfter));

                var movementPaid = list.Where(m => m.MovementType == FinMedicalServicePayableMovementTypes.PembayaranDokumen).Sum(m => m.Amount);
                if (movementPaid != r.Paid)
                    all.Add(ForPayable(r, MedicalServicePayableReconciliationExceptionCodes.MovementPaidMismatch,
                        "Jumlah mutasi pembayaran tidak sama dengan nilai terbayar.", r.Paid, movementPaid));
            }
            else
            {
                all.Add(ForPayable(r, MedicalServicePayableReconciliationExceptionCodes.MovementBalanceMismatch,
                    "Utang tidak memiliki mutasi buku sama sekali.", r.Outstanding, null));
            }

            var allocatedPaid = paidAllocatedByPayable.GetValueOrDefault(r.Id);
            if (allocatedPaid != r.Paid)
                all.Add(ForPayable(r, MedicalServicePayableReconciliationExceptionCodes.PaidAllocationMismatch,
                    "Nilai terbayar tidak sama dengan jumlah alokasi pada pembayaran PAID.", r.Paid, allocatedPaid));

            if (differences.TryGetValue(r.Id, out var difference) && difference.HasUnresolvedDifference)
                all.Add(ForPayable(r, MedicalServicePayableReconciliationExceptionCodes.FeeAmountMismatch,
                    $"Nilai jasa Medical Fee berbeda dari nilai efektif utang atau ada penyesuaian menunggu ({difference.Reason}).",
                    difference.FeeFinalAmount, difference.EffectivePayableAmount));

            var routeConflict = fees.TryGetValue(r.FeeId, out var fee)
                && fee.PaymentRoute is not null && fee.PaymentRoute != MdfPaymentRoutes.FinanceAp;
            if (routeConflict || claimedFeeIds.Contains(r.FeeId))
                all.Add(ForPayable(r, MedicalServicePayableReconciliationExceptionCodes.PathConflict,
                    routeConflict
                        ? $"Jalur bayar hasil jasa adalah {fees[r.FeeId].PaymentRoute}, bukan FINANCE_AP."
                        : "Payroll memiliki klaim aktif atas hasil jasa yang sama dengan utang ini.",
                    null, null));
        }

        // ── Pembanding per pembayaran ───────────────────────────────────────────────────────────
        var paymentIds = allocations.Select(a => a.PaymentId).Distinct().ToList();
        if (paymentIds.Count > 0)
        {
            var countable = new[] { FinPaymentStatuses.Submitted, FinPaymentStatuses.Approved, FinPaymentStatuses.Paid };
            var payments = await _dbContext.FinPayments.AsNoTracking()
                .Where(p => !p.IsDelete && paymentIds.Contains(p.Id) && countable.Contains(p.Status))
                .Select(p => new PaymentRow(
                    p.Id, p.PaymentNumber, p.Status, p.TotalAmount, p.DeductionAmount, p.AdditionAmount,
                    p.DepositAppliedAmount, p.NetTransferAmount))
                .ToListAsync(cancellationToken);
            response.PaymentCount = payments.Count;
            var countableIds = payments.Select(p => p.Id).ToList();

            var deductions = await _dbContext.FinPaymentDeductions.AsNoTracking()
                .Where(d => !d.IsDelete && countableIds.Contains(d.PaymentId) && d.DeductionType == FinPaymentDeductionTypes.Pph21)
                .Select(d => new DeductionRow(d.PaymentId, d.Id, d.Amount, d.IsReversal, d.ReversalOfDeductionId))
                .ToListAsync(cancellationToken);
            var deductionsByPayment = deductions.GroupBy(d => d.PaymentId).ToDictionary(g => g.Key, g => g.ToList());
            var allocationsByPayment = allocations.GroupBy(a => a.PaymentId).ToDictionary(g => g.Key, g => g.ToList());

            foreach (var p in payments)
            {
                var expectedNet = p.Total - p.Deduction + p.Addition - p.Deposit;
                if (p.Net != expectedNet)
                    all.Add(ForPayment(p, MedicalServicePayableReconciliationExceptionCodes.PaymentNetMismatch,
                        "Transfer bersih tidak sama dengan total − potongan + tambahan − deposit.", expectedNet, p.Net));

                if (allocationsByPayment.TryGetValue(p.Id, out var allocs))
                {
                    var allocTotal = allocs.Where(a => !a.IsReversal).Sum(a => a.Amount);
                    if (allocTotal != p.Total)
                        all.Add(ForPayment(p, MedicalServicePayableReconciliationExceptionCodes.PaymentAllocationTotalMismatch,
                            "Total pembayaran tidak sama dengan jumlah alokasi pada utang yang diperiksa.", allocTotal, p.Total));
                }

                // Baris efektif = bukan pembalik dan belum dibalik. Satu pembayaran hanya boleh punya satu PPh 21 efektif.
                var effective = new List<DeductionRow>();
                if (deductionsByPayment.TryGetValue(p.Id, out var lines))
                {
                    var reversed = lines.Where(l => l.IsReversal && l.ReversalOfId != null).Select(l => l.ReversalOfId!.Value).ToHashSet();
                    effective = lines.Where(l => !l.IsReversal && !reversed.Contains(l.Id)).ToList();
                }

                if (effective.Count > 1)
                    all.Add(ForPayment(p, MedicalServicePayableReconciliationExceptionCodes.TaxDuplicated,
                        $"Terdapat {effective.Count} baris PPh 21 efektif pada satu pembayaran.", 1m, effective.Count));

                if (p.Status == FinPaymentStatuses.Paid)
                {
                    response.TotalNetTransfer += p.Net;
                    response.TotalPph21Withheld += effective.Sum(l => l.Amount);
                }
            }
        }

        response.ExceptionCount = all.Count;
        response.ExceptionsByCode = all.GroupBy(e => e.Code)
            .Select(g => new MedicalServicePayableReconciliationCodeCount { Code = g.Key, Count = g.Count() })
            .OrderBy(c => c.Code, StringComparer.Ordinal)
            .ToList();
        response.Exceptions = all
            .OrderBy(e => e.Code, StringComparer.Ordinal)
            .ThenBy(e => e.PayableNumber ?? e.PaymentNumber, StringComparer.Ordinal)
            .Take(maxExceptions)
            .ToList();
        return response;
    }

    private static MedicalServicePayableReconciliationException ForPayable(
        PayableRow r, string code, string message, decimal? expected, decimal? actual) => new()
    {
        Code = code,
        PayableId = r.Id,
        PayableNumber = r.PayableNumber,
        Message = message,
        Expected = expected,
        Actual = actual
    };

    private static MedicalServicePayableReconciliationException ForPayment(
        PaymentRow p, string code, string message, decimal? expected, decimal? actual) => new()
    {
        Code = code,
        PaymentId = p.Id,
        PaymentNumber = p.Number,
        Message = message,
        Expected = expected,
        Actual = actual
    };

    private sealed record AllocationRow(Guid PayableId, Guid PaymentId, decimal Amount, bool IsReversal, string PaymentStatus);

    private sealed record MovementRow(
        Guid PayableId, string MovementType, decimal Amount, decimal BalanceAfter, DateTimeOffset OccurredAt, DateTime CreateDateTime);

    private sealed record PaymentRow(
        Guid Id, string Number, string Status, decimal Total, decimal Deduction, decimal Addition, decimal Deposit, decimal Net);

    private sealed record DeductionRow(Guid PaymentId, Guid Id, decimal Amount, bool IsReversal, Guid? ReversalOfId);
}

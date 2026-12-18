using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>
    /// Jejak pembayaran lintas modul satu hasil jasa (MDF-BE-12 / API-06 master plan): nilai Medical Fee, penyerahan Finance,
    /// klaim Payroll, utang AP, dan koreksi, plus kode pengecualian rekonsiliasi. BACA-SAJA: semua kueri AsNoTracking, tidak
    /// menghitung ulang jasa, tidak menulis tabel mana pun, dan tidak memuat identitas penerima.
    /// Pembatasan data tenaga medis memakai kebijakan yang sama dengan detail hasil jasa (404 bila bukan miliknya).
    /// </summary>
    public sealed class MedicalFeePaymentTraceReader
    {
        // Sama dengan syarat klaim aktif PayrollMedicalFeeIntakeService dan indeks UX_PrlPayrollVariableInput_MedicalFeeClaim.
        private const string ClaimCancelledStatus = "Cancelled";
        private const string ClaimRejectedStatus = "Rejected";

        private readonly ApplicationDbContext _dbContext;

        public MedicalFeePaymentTraceReader(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<MedicalFeePaymentTraceResponse> ReadAsync(
            Guid serviceFeeId, MedicalFeeActorContext? actorContext, CancellationToken ct)
        {
            var fee = await _dbContext.MdfServiceFees.AsNoTracking()
                .Include(f => f.Period)
                .Include(f => f.FinanceHandoff)
                .FirstOrDefaultAsync(f => f.Id == serviceFeeId && !f.IsDelete, ct);
            if (fee == null)
            {
                throw new KeyNotFoundException($"Hasil jasa medis dengan ID '{serviceFeeId}' tidak ditemukan.");
            }

            MedicalFeeDataRestrictionPolicy.AssertCanAccessServiceFee(actorContext, fee.PayeeReferenceId, serviceFeeId);

            var detailTotal = await _dbContext.MdfServiceFeeDetails.AsNoTracking()
                .Where(d => d.ServiceFeeId == serviceFeeId && !d.IsDelete)
                .SumAsync(d => (decimal?)d.CalculatedAmount, ct) ?? 0m;

            var adjustments = await _dbContext.MdfServiceFeeAdjustments.AsNoTracking()
                .Where(a => a.ServiceFeeId == serviceFeeId && !a.IsDelete)
                .Select(a => new { a.Id, a.Status, a.Direction, a.Amount, a.ApprovedAt })
                .ToListAsync(ct);
            var adjustmentIds = adjustments.Select(a => a.Id).ToList();

            // H3: input koreksi Payroll (delta) atas koreksi fee ini. Delta di run yang dibatalkan tidak dihitung supaya hilangnya
            // input itu terlihat sebagai selisih. PayrollRunService.CancelAsync membatalkan delta berpasangan dan memindahkan delta
            // yatim ke run berikutnya, sehingga selisih di sini berarti jalur itu gagal atau data diubah di luar alur.
            var corrections = adjustmentIds.Count == 0
                ? new List<(Guid SourceId, string ComponentType, decimal Amount)>()
                : (await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
                    .Where(x => !x.IsDelete
                        && x.SourceType == PayrollVariableInputSources.MedicalFeeCorrection
                        && x.SourceId != null && adjustmentIds.Contains(x.SourceId.Value)
                        && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus
                        && (x.PayrollRunEmployee == null || x.PayrollRunEmployee.PayrollRun == null
                            || x.PayrollRunEmployee.PayrollRun.RunStatus != PayrollRunStatuses.Cancelled))
                    .Select(x => new
                    {
                        SourceId = x.SourceId!.Value,
                        ComponentType = x.PayrollComponent != null ? x.PayrollComponent.ComponentType : "Earning",
                        x.Amount
                    })
                    .ToListAsync(ct))
                    .Select(x => (x.SourceId, x.ComponentType, x.Amount))
                    .ToList();
            var correctionNet = corrections.Sum(c => c.ComponentType == "Deduction" ? -c.Amount : c.Amount);

            var followUps = await _dbContext.FinPayableAdjustments.AsNoTracking()
                .Where(f => !f.IsDelete && f.MdfServiceFeeAdjustment != null && f.MdfServiceFeeAdjustment.ServiceFeeId == serviceFeeId)
                .Select(f => new { f.Status, f.Direction, f.Amount })
                .ToListAsync(ct);

            var claim = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
                .Where(x => !x.IsDelete
                    && x.SourceType == PayrollVariableInputSources.MedicalServiceFee
                    && x.SourceId == serviceFeeId
                    && x.InputStatus != ClaimCancelledStatus
                    && x.InputStatus != ClaimRejectedStatus)
                .OrderByDescending(x => x.CreateDateTime)
                .Select(x => new MedicalFeeTracePayrollClaim
                {
                    InputNumber = x.InputNumber,
                    InputStatus = x.InputStatus,
                    Amount = x.Amount,
                    RunNumber = x.PayrollRunEmployee != null && x.PayrollRunEmployee.PayrollRun != null
                        ? x.PayrollRunEmployee.PayrollRun.RunNumber : null,
                    RunStatus = x.PayrollRunEmployee != null && x.PayrollRunEmployee.PayrollRun != null
                        ? x.PayrollRunEmployee.PayrollRun.RunStatus : null
                })
                .FirstOrDefaultAsync(ct);
            if (claim != null)
            {
                claim.CorrectionAmount = correctionNet;
                claim.CorrectionCount = corrections.Count;
            }

            var payable = await _dbContext.FinMedicalServicePayables.AsNoTracking()
                .Where(p => p.SourceMedicalServiceFeeId == serviceFeeId && !p.IsDelete
                    && p.Status != FinMedicalServicePayableStatuses.Cancelled)
                .Select(p => new MedicalFeeTracePayable
                {
                    PayableNumber = p.PayableNumber,
                    Status = p.Status,
                    OriginalAmount = p.OriginalAmount,
                    AdjustedAmount = p.AdjustedAmount,
                    PaidAmount = p.PaidAmount,
                    OutstandingAmount = p.OutstandingAmount,
                    RecognizedAt = p.RecognizedAt
                })
                .FirstOrDefaultAsync(ct);

            var handoffRow = fee.FinanceHandoff is { IsDelete: false } h ? h : null;
            var activeHandoff = handoffRow != null
                && !string.Equals(handoffRow.Status, MdfFinanceHandoffStatuses.Withdrawn, StringComparison.OrdinalIgnoreCase);

            var approved = adjustments.Where(a => a.Status == MdfAdjustmentStatuses.Approved).ToList();
            var response = new MedicalFeePaymentTraceResponse
            {
                ServiceFeeId = fee.Id,
                FeeNumber = fee.FeeNumber,
                PeriodCode = fee.Period?.PeriodCode ?? string.Empty,
                FeeStatus = fee.Status,
                PaymentRoute = fee.PaymentRoute,
                PaymentRouteReason = fee.PaymentRouteReason,
                PaymentRouteCause = fee.PaymentRouteCause,
                ApprovedAt = fee.ApprovedAt,
                GrossAmount = fee.GrossAmount,
                AdjustmentAmount = fee.AdjustmentAmount,
                FinalAmount = fee.FinalAmount,
                DetailTotalAmount = detailTotal,
                Handoff = handoffRow == null ? null : new MedicalFeeTraceHandoff
                {
                    Status = handoffRow.Status,
                    GrossAmountSnapshot = handoffRow.GrossAmount,
                    AcknowledgedAt = handoffRow.AcknowledgedAt,
                    FailureReason = handoffRow.FailureReason
                },
                PayrollClaim = claim,
                Payable = payable,
                Adjustments = new MedicalFeeTraceAdjustments
                {
                    PendingCount = adjustments.Count(a => a.Status == MdfAdjustmentStatuses.Pending),
                    ApprovedCount = approved.Count,
                    RejectedCount = adjustments.Count(a => a.Status == MdfAdjustmentStatuses.Rejected),
                    ApprovedNetAmount = approved.Sum(a => a.Direction == MdfAdjustmentDirections.Addition ? a.Amount : -a.Amount),
                    ApRequestedCount = followUps.Count(f => f.Status == FinPayableAdjustmentStatuses.Requested),
                    ApApprovedCount = followUps.Count(f => f.Status == FinPayableAdjustmentStatuses.Approved),
                    ApRejectedCount = followUps.Count(f => f.Status == FinPayableAdjustmentStatuses.Rejected),
                    PayrollAppliedCount = corrections.Select(c => c.SourceId).Distinct().Count()
                }
            };

            // Koreksi yang disetujui sesudah penyerahan tidak masuk snapshot penyerahan dan utang awal; ia mengalir lewat
            // penyesuaian utang. Pembanding snapshot dan utang efektif harus memperhitungkannya.
            var postHandoffNet = handoffRow == null
                ? 0m
                : approved.Where(a => a.ApprovedAt > handoffRow.CreateDateTime)
                    .Sum(a => a.Direction == MdfAdjustmentDirections.Addition ? a.Amount : -a.Amount);
            // R-2 (BE-FIN-ADJ-002): klasifikasi yang sama dengan daftar antrean Finance dan persetujuan.
            var followUpExceptionCodes = payable == null
                ? new List<string>()
                : followUps
                    .Where(f => f.Status == FinPayableAdjustmentStatuses.Requested)
                    .Select(f => MedicalServicePayableAdjustmentClassifier.Classify(
                        f.Direction, f.Amount, payable.Status, payable.OutstandingAmount, payable.PaidAmount))
                    .Where(code => code is not null)
                    .Select(code => code!)
                    .Distinct()
                    .ToList();

            var hasClaim = claim != null;
            var hasPayable = payable != null;

            response.IsDownstreamLocked = fee.Status == MdfServiceFeeStatuses.HandedOff || activeHandoff || hasPayable || hasClaim;
            response.PaymentStatus = DeriveStatus(hasClaim, claim?.RunStatus, hasPayable, payable?.Status, activeHandoff);
            response.ExceptionCodes = FindExceptions(response, fee.PaymentRoute, hasClaim, hasPayable, activeHandoff, postHandoffNet);
            foreach (var code in followUpExceptionCodes)
                response.ExceptionCodes.Add(code);
            return response;
        }

        /// <summary>Status pembayaran dari sumbernya; dipakai juga oleh laporan FIN-02 supaya satu definisi.</summary>
        public static string DeriveStatus(bool hasClaim, string? runStatus, bool hasPayable, string? payableStatus, bool activeHandoff)
        {
            if (hasClaim && (hasPayable || activeHandoff))
                return MdfPaymentTraceStatuses.Conflict;

            if (hasPayable)
            {
                return payableStatus switch
                {
                    FinMedicalServicePayableStatuses.Paid => MdfPaymentTraceStatuses.PayablePaid,
                    FinMedicalServicePayableStatuses.Partial => MdfPaymentTraceStatuses.PayablePartial,
                    _ => MdfPaymentTraceStatuses.PayableRecognized
                };
            }

            if (hasClaim)
            {
                return runStatus is PayrollRunStatuses.Paid or PayrollRunStatuses.Posted or PayrollRunStatuses.Closed
                    ? MdfPaymentTraceStatuses.PayrollPaid
                    : MdfPaymentTraceStatuses.PayrollClaimed;
            }

            return activeHandoff ? MdfPaymentTraceStatuses.HandoffCreated : MdfPaymentTraceStatuses.NotStarted;
        }

        private static List<string> FindExceptions(
            MedicalFeePaymentTraceResponse r, string? route, bool hasClaim, bool hasPayable, bool activeHandoff, decimal postHandoffNet)
        {
            var codes = new List<string>();

            if (r.GrossAmount != r.DetailTotalAmount
                || r.AdjustmentAmount != r.Adjustments.ApprovedNetAmount
                || r.FinalAmount != r.GrossAmount + r.AdjustmentAmount)
                codes.Add(MdfPaymentTraceExceptionCodes.MedicalFeeTotalMismatch);

            if (hasClaim && (hasPayable || activeHandoff))
                codes.Add(MdfPaymentTraceExceptionCodes.PaymentRouteConflict);

            var apRoute = string.Equals(route, MdfPaymentRoutes.FinanceAp, StringComparison.Ordinal);
            var payrollRoute = string.Equals(route, MdfPaymentRoutes.Payroll, StringComparison.Ordinal)
                || string.Equals(route, MdfPaymentRoutes.Held, StringComparison.Ordinal);
            if ((apRoute && hasClaim) || (payrollRoute && (hasPayable || activeHandoff)))
                codes.Add(MdfPaymentTraceExceptionCodes.PaymentRouteMismatch);

            // Snapshot penyerahan = nilai akhir sebelum koreksi pasca-penyerahan.
            if (activeHandoff && r.Handoff != null && r.Handoff.GrossAmountSnapshot != r.FinalAmount - postHandoffNet)
                codes.Add(MdfPaymentTraceExceptionCodes.HandoffAmountMismatch);

            // Nilai efektif di Payroll = klaim asal + input koreksi aktif (klaim asal tidak pernah diubah).
            if (r.PayrollClaim != null && r.PayrollClaim.Amount + r.PayrollClaim.CorrectionAmount != r.FinalAmount)
                codes.Add(MdfPaymentTraceExceptionCodes.PayrollClaimMismatch);

            if (r.Payable != null)
            {
                // Nilai utang efektif (Original − Adjusted) harus sama dengan nilai akhir fee. Berselisih = koreksi Medical Fee
                // belum (atau tidak jadi) mengalir ke utang, mis. penyesuaiannya masih REQUESTED atau ditolak.
                // Rumus tunggal bersama gerbang pembayaran Finance AP (BE-MDF-ADJ-001): satu definisi "selisih".
                if (MedicalServicePayableDifference.HasAmountMismatch(r.Payable.OriginalAmount, r.Payable.AdjustedAmount, r.FinalAmount))
                    codes.Add(MdfPaymentTraceExceptionCodes.ApPayableMismatch);

                // CK_FinMedicalServicePayable_Balance: Original = Outstanding + Paid + Adjusted.
                if (r.Payable.OriginalAmount != r.Payable.OutstandingAmount + r.Payable.PaidAmount + r.Payable.AdjustedAmount)
                    codes.Add(MdfPaymentTraceExceptionCodes.ApBalanceMismatch);
            }

            if ((r.IsDownstreamLocked && r.Adjustments.PendingCount > 0) || r.Adjustments.ApRequestedCount > 0)
                codes.Add(MdfPaymentTraceExceptionCodes.DownstreamCorrectionPending);

            return codes;
        }
    }
}

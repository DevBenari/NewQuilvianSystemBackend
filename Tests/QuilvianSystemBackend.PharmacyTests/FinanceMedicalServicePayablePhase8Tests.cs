using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;
using Xunit;
using Codes = QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos.MedicalServicePayableReconciliationExceptionCodes;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// Fase 8 master plan (18 Des 2026), Finance AP dan pembayaran (AP-BE-02/03/07/08): penjaga jalur pada intake (AP dan Payroll saling
/// meniadakan), jejak hasil jasa asal pada detail utang, pemantauan antrean penyerahan, dan rekonsiliasi baca-saja.
/// </summary>
/// <remarks>
/// Build dan tes NOT RUN saat ditulis; SQLite dalam memori (<see cref="TestDatabase"/>), FK mati. Yang TIDAK dibuktikan: jalur
/// diterima penuh intake (butuh outbox dan subledger sungguhan, ada di uji PostgreSQL), balapan tombol vs worker (kunci advisory).
/// </remarks>
public class FinanceMedicalServicePayablePhase8Tests : IDisposable
{
    private readonly TestDatabase _database;
    private readonly ApplicationDbContext _db;
    private readonly Guid _actor = Guid.NewGuid();
    private MstBankAccount? _bank;
    private static readonly DateOnly AkhirPeriode = new(2027, 1, 31);

    public FinanceMedicalServicePayablePhase8Tests()
    {
        _database = TestDatabase.Create();
        _db = _database.CreateContext();
    }

    public void Dispose()
    {
        _db.Dispose();
        _database.Dispose();
    }

    // ── Seed ──────────────────────────────────────────────────────────────────────────────

    private async Task<MdfFeePeriod> PeriodAsync()
    {
        var existing = await _db.MdfFeePeriods.FirstOrDefaultAsync(p => p.PeriodCode == "2027-01");
        if (existing is not null) return existing;
        var period = new MdfFeePeriod { PeriodCode = "2027-01", PeriodStart = new DateOnly(2027, 1, 1), PeriodEnd = AkhirPeriode };
        _db.MdfFeePeriods.Add(period);
        await _db.SaveChangesAsync();
        return period;
    }

    private async Task<MdfServiceFee> AddFeeAsync(string? route, decimal finalAmount = 1_000_000m)
    {
        var period = await PeriodAsync();
        var fee = new MdfServiceFee
        {
            FeeNumber = $"SF-{Guid.NewGuid():N}"[..20],
            PeriodId = period.Id,
            PayeeType = MdfPayeeTypes.Doctor,
            PayeeReferenceId = Guid.NewGuid(),
            GrossAmount = finalAmount,
            FinalAmount = finalAmount,
            Status = MdfServiceFeeStatuses.Approved,
            PaymentRoute = route,
            CalculatedAt = DateTime.UtcNow
        };
        _db.MdfServiceFees.Add(fee);
        await _db.SaveChangesAsync();
        return fee;
    }

    private async Task<MdfFinanceHandoff> AddHandoffAsync(MdfServiceFee fee, string status = MdfFinanceHandoffStatuses.Created)
    {
        var handoff = new MdfFinanceHandoff
        {
            ServiceFeeId = fee.Id,
            PayeeType = fee.PayeeType,
            PayeeReferenceId = fee.PayeeReferenceId,
            PeriodCode = "2027-01",
            GrossAmount = fee.FinalAmount,
            Status = status
        };
        _db.MdfFinanceHandoffs.Add(handoff);
        await _db.SaveChangesAsync();
        return handoff;
    }

    /// <summary>Utang sehat: Pengakuan (+ pembayaran bila paid &gt; 0) lengkap dengan mutasi, nilai jasa sama dengan nilai efektif.</summary>
    private async Task<(MdfServiceFee Fee, FinMedicalServicePayable Payable)> SeedPayableAsync(
        string? route = MdfPaymentRoutes.FinanceAp, decimal original = 1_000_000m, decimal paid = 0m, decimal adjusted = 0m,
        decimal? outstandingOverride = null, string? statusOverride = null, decimal? lastBalanceOverride = null, bool withMovements = true)
    {
        var fee = await AddFeeAsync(route, original - adjusted);
        var outstanding = outstandingOverride ?? original - paid - adjusted;
        var status = statusOverride ?? (outstanding == 0m
            ? FinMedicalServicePayableStatuses.Paid
            : paid > 0m ? FinMedicalServicePayableStatuses.Partial : FinMedicalServicePayableStatuses.Outstanding);
        var payable = new FinMedicalServicePayable
        {
            PayableNumber = $"UJM-{Guid.NewGuid():N}"[..20],
            PayeeType = FinMedicalServicePayeeTypes.Doctor,
            PayeeReferenceId = fee.PayeeReferenceId,
            SourceMedicalServiceFeeId = fee.Id,
            PeriodCode = "2027-01",
            OriginalAmount = original,
            PaidAmount = paid,
            AdjustedAmount = adjusted,
            OutstandingAmount = outstanding,
            Status = status,
            RecognizedAt = DateTimeOffset.UtcNow
        };
        _db.FinMedicalServicePayables.Add(payable);

        if (withMovements)
        {
            var t0 = DateTimeOffset.UtcNow.AddHours(-2);
            _db.FinMedicalServicePayableMovements.Add(Movement(payable, FinMedicalServicePayableMovementTypes.Pengakuan,
                original, 0m, original, t0));
            if (paid > 0m)
                _db.FinMedicalServicePayableMovements.Add(Movement(payable, FinMedicalServicePayableMovementTypes.PembayaranDokumen,
                    paid, original, lastBalanceOverride ?? original - paid, t0.AddHours(1)));
            else if (lastBalanceOverride.HasValue)
                _db.FinMedicalServicePayableMovements.Add(Movement(payable, FinMedicalServicePayableMovementTypes.Penyesuaian,
                    1m, original, lastBalanceOverride.Value, t0.AddHours(1)));
        }

        await _db.SaveChangesAsync();
        return (fee, payable);
    }

    private static FinMedicalServicePayableMovement Movement(
        FinMedicalServicePayable payable, string type, decimal amount, decimal before, decimal after, DateTimeOffset at) => new()
    {
        MedicalServicePayableId = payable.Id,
        MovementType = type,
        Amount = amount,
        BalanceBefore = before,
        BalanceAfter = after,
        BusinessDate = AkhirPeriode,
        OccurredAt = at,
        CorrelationId = payable.Id,
        CausationId = Guid.NewGuid()
    };

    private async Task<FinPayment> AddPaymentAsync(
        FinMedicalServicePayable payable, decimal amount, string status = FinPaymentStatuses.Paid,
        decimal deduction = 0m, decimal? netOverride = null, int taxLines = 0)
    {
        var bank = _bank ??= FinanceApSeed.AddBankAccount(_db);
        var payment = new FinPayment
        {
            PaymentNumber = $"PAY-{Guid.NewGuid():N}"[..20],
            PaymentType = FinPaymentTypes.MedicalService,
            PayeeReferenceId = payable.PayeeReferenceId,
            BankAccountId = bank.Id,
            PaymentMethod = FinPaymentMethods.Transfer,
            TotalAmount = amount,
            AllocatedAmount = amount,
            DeductionAmount = deduction,
            NetTransferAmount = netOverride ?? amount - deduction,
            Status = status,
            RequestedBy = _actor,
            RequestedAt = DateTimeOffset.UtcNow,
            PaidAt = status == FinPaymentStatuses.Paid ? DateTimeOffset.UtcNow : null
        };
        payment.Allocations.Add(new FinPaymentAllocation
        {
            PayableType = FinPaymentAllocationPayableTypes.MedicalService,
            MedicalServicePayableId = payable.Id,
            Amount = amount,
            IsReversal = false
        });
        for (var i = 0; i < taxLines; i++)
        {
            payment.Deductions.Add(new FinPaymentDeduction
            {
                DeductionType = FinPaymentDeductionTypes.Pph21,
                Direction = FinPaymentDeductionDirections.Deduction,
                Amount = deduction / Math.Max(taxLines, 1),
                IsSystemCalculated = true
            });
        }

        _db.FinPayments.Add(payment);
        await _db.SaveChangesAsync();
        return payment;
    }

    private FinanceMedicalServicePayableReconciliationService Reconciler() => new(_db);

    private FinanceMedicalServicePayableService PayableService(bool workerEnabled = false) =>
        new(_db, Options.Create(new FinanceMedicalServicePayableIntakeOptions { Enabled = workerEnabled }));

    // ── AP-BE-02: penjaga jalur pada intake ───────────────────────────────────────────────

    private FinanceMedicalServicePayableIntakeService IntakeWithoutLedger()
    {
        var logger = new LoggerService(NullLogger<LoggerService>.Instance, new HttpContextAccessor());
        var handoff = new MedicalFeeHandoffService(
            _db, NullLogger<MedicalFeeHandoffService>.Instance, new MedicalFeePaymentRouteResolver(_db));
        // Outbox dan subledger sengaja null: jalur tolak tidak memakainya. Jalur diterima dibuktikan di uji PostgreSQL.
        return new FinanceMedicalServicePayableIntakeService(
            _db, handoff, null!, null!, logger, NullLogger<FinanceMedicalServicePayableIntakeService>.Instance);
    }

    [Theory]
    [InlineData(MdfPaymentRoutes.Payroll)]
    [InlineData(MdfPaymentRoutes.Held)]
    public async Task Intake_menolak_penyerahan_bila_jalur_hasil_jasa_bukan_FINANCE_AP_dan_tidak_membuat_utang(string route)
    {
        var fee = await AddFeeAsync(route);
        var handoff = await AddHandoffAsync(fee);

        var result = await IntakeWithoutLedger().RunAsync(null, _actor, "MANUAL", CancellationToken.None);

        var item = Assert.Single(result.Items);
        Assert.Equal(MedicalServicePayableIntakeOutcomes.Failed, item.Outcome);
        Assert.Contains(route, item.Reason);
        Assert.Contains("FINANCE_AP", item.Reason);
        Assert.Empty(_db.FinMedicalServicePayables);
        await using var ctx = _database.CreateContext();
        var stored = await ctx.MdfFinanceHandoffs.AsNoTracking().SingleAsync(h => h.Id == handoff.Id);
        Assert.Equal(MdfFinanceHandoffStatuses.Failed, stored.Status);
        Assert.False(string.IsNullOrWhiteSpace(stored.FailureReason));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(MdfPaymentRoutes.FinanceAp)]
    public async Task Intake_tidak_menolak_karena_jalur_bila_jalur_kosong_data_lama_atau_FINANCE_AP(string? route)
    {
        var fee = await AddFeeAsync(route);
        await AddHandoffAsync(fee);

        var result = await IntakeWithoutLedger().RunAsync(null, _actor, "MANUAL", CancellationToken.None);

        var item = Assert.Single(result.Items);
        // Tanpa outbox/subledger sungguhan hasilnya Error teknis; yang dibuktikan hanya: BUKAN penolakan karena jalur.
        Assert.NotEqual(MedicalServicePayableIntakeOutcomes.Failed, item.Outcome);
    }

    // ── AP-BE-03: jejak hasil jasa asal ───────────────────────────────────────────────────

    [Fact]
    public async Task Detail_memuat_jejak_hasil_jasa_tanpa_identitas_penerima()
    {
        var (fee, payable) = await SeedPayableAsync();
        await AddHandoffAsync(fee, MdfFinanceHandoffStatuses.Acknowledged);

        var detail = await PayableService().GetByIdAsync(payable.Id, includePayeeIdentity: false, CancellationToken.None);

        Assert.NotNull(detail.SourceFee);
        Assert.Equal(fee.Id, detail.SourceFee!.Id);
        Assert.Equal(fee.FeeNumber, detail.SourceFee.FeeNumber);
        Assert.Equal(MdfPaymentRoutes.FinanceAp, detail.SourceFee.PaymentRoute);
        Assert.Equal(MdfPaymentRoutes.Labels[MdfPaymentRoutes.FinanceAp], detail.SourceFee.PaymentRouteLabel);
        Assert.Equal(MdfFinanceHandoffStatuses.Acknowledged, detail.SourceFee.HandoffStatus);
        Assert.False(detail.SourceFee.HasPathConflict);
    }

    [Fact]
    public async Task Detail_menandai_bentrok_jalur_bila_jalur_PAYROLL_atau_Payroll_mengklaim_hasil_jasa()
    {
        var (_, wrongRoute) = await SeedPayableAsync(route: MdfPaymentRoutes.Payroll);
        var (claimedFee, claimed) = await SeedPayableAsync();
        _db.PrlPayrollVariableInputs.Add(new PrlPayrollVariableInput
        {
            InputNumber = $"VI-{Guid.NewGuid():N}"[..20],
            InputType = "MedicalServiceFee",
            SourceType = PayrollVariableInputSources.MedicalServiceFee,
            SourceId = claimedFee.Id,
            InputStatus = "Approved"
        });
        await _db.SaveChangesAsync();

        var service = PayableService();
        var a = await service.GetByIdAsync(wrongRoute.Id, false, CancellationToken.None);
        var b = await service.GetByIdAsync(claimed.Id, false, CancellationToken.None);

        Assert.True(a.SourceFee!.HasPathConflict);
        Assert.False(a.SourceFee.HasActivePayrollClaim);
        Assert.True(b.SourceFee!.HasPathConflict);
        Assert.True(b.SourceFee.HasActivePayrollClaim);
    }

    // ── AP-BE-07: pemantauan antrean ──────────────────────────────────────────────────────

    [Fact]
    public async Task IntakeStatus_melaporkan_antrean_gagal_bentrok_jalur_selisih_dan_kesiapan_worker()
    {
        var clean = await AddFeeAsync(MdfPaymentRoutes.FinanceAp);
        var conflict = await AddFeeAsync(MdfPaymentRoutes.Payroll);
        var failedFee = await AddFeeAsync(MdfPaymentRoutes.FinanceAp);
        await AddHandoffAsync(clean);
        await AddHandoffAsync(conflict);
        await AddHandoffAsync(failedFee, MdfFinanceHandoffStatuses.Failed);
        var (_, mismatch) = await SeedPayableAsync();
        (await _db.MdfServiceFees.SingleAsync(f => f.Id == mismatch.SourceMedicalServiceFeeId)).FinalAmount = 800_000m;
        await _db.SaveChangesAsync();

        var status = await PayableService(workerEnabled: false).GetIntakeStatusAsync(CancellationToken.None);

        Assert.Equal(2, status.PendingCount);
        Assert.Equal(1, status.FailedCount);
        Assert.Equal(1, status.PendingRouteConflictCount);
        Assert.Equal(1, status.UnresolvedDifferenceCount);
        Assert.NotNull(status.OldestPendingAt);
        Assert.False(status.ReadyToEnableWorker);
        Assert.False(status.WorkerEnabled);
    }

    [Fact]
    public async Task IntakeStatus_siap_diaktifkan_bila_tidak_ada_bentrok_jalur()
    {
        await AddHandoffAsync(await AddFeeAsync(MdfPaymentRoutes.FinanceAp));

        var status = await PayableService().GetIntakeStatusAsync(CancellationToken.None);

        Assert.True(status.ReadyToEnableWorker);
        Assert.Equal(0, status.PendingRouteConflictCount);
    }

    // ── AP-BE-08: rekonsiliasi ────────────────────────────────────────────────────────────

    [Fact]
    public async Task Rekonsiliasi_utang_sehat_dengan_pembayaran_sebagian_sesuai_semua()
    {
        var (_, payable) = await SeedPayableAsync(paid: 400_000m);
        await AddPaymentAsync(payable, 400_000m, deduction: 20_000m, taxLines: 1);

        var result = await Reconciler().ReconcileAsync(new MedicalServicePayableReconciliationQuery(), CancellationToken.None);

        Assert.True(result.IsReconciled);
        Assert.Equal(0, result.ExceptionCount);
        Assert.Equal(1, result.PayableCount);
        Assert.Equal(1_000_000m, result.TotalOriginal);
        Assert.Equal(400_000m, result.TotalPaid);
        Assert.Equal(600_000m, result.TotalOutstanding);
        Assert.Equal(400_000m, result.TotalPaidAllocated);
        Assert.Equal(1_000_000m, result.TotalFeeFinal);
        Assert.Equal(1, result.PaymentCount);
        Assert.Equal(380_000m, result.TotalNetTransfer);
        Assert.Equal(20_000m, result.TotalPph21Withheld);
    }

    [Fact]
    public async Task Rekonsiliasi_mendeteksi_invarian_saldo_dan_sisa_negatif()
    {
        // Original 1.000.000 ≠ 600.000 + 0 + 0; sisa negatif juga melanggar invarian.
        var (_, broken) = await SeedPayableAsync(outstandingOverride: 600_000m, lastBalanceOverride: 600_000m);
        var (_, negative) = await SeedPayableAsync(original: 100_000m, paid: 0m, outstandingOverride: -50_000m, adjusted: 150_000m);

        var result = await Reconciler().ReconcileAsync(new MedicalServicePayableReconciliationQuery(), CancellationToken.None);

        Assert.Contains(result.Exceptions, e => e.Code == Codes.BalanceInvariant && e.PayableId == broken.Id);
        Assert.Contains(result.Exceptions, e => e.Code == Codes.NegativeOutstanding && e.PayableId == negative.Id);
        Assert.False(result.IsReconciled);
    }

    [Fact]
    public async Task Rekonsiliasi_mendeteksi_status_tidak_sesuai_saldo()
    {
        var (_, payable) = await SeedPayableAsync(statusOverride: FinMedicalServicePayableStatuses.Paid);

        var result = await Reconciler().ReconcileAsync(new MedicalServicePayableReconciliationQuery(), CancellationToken.None);

        var item = Assert.Single(result.Exceptions, e => e.Code == Codes.StatusBalanceMismatch);
        Assert.Equal(payable.Id, item.PayableId);
        Assert.Contains(FinMedicalServicePayableStatuses.Outstanding, item.Message);
    }

    [Fact]
    public async Task Rekonsiliasi_utang_CANCELLED_tidak_diperiksa_statusnya()
    {
        await SeedPayableAsync(original: 500_000m, adjusted: 500_000m, statusOverride: FinMedicalServicePayableStatuses.Cancelled);

        var result = await Reconciler().ReconcileAsync(new MedicalServicePayableReconciliationQuery(), CancellationToken.None);

        Assert.DoesNotContain(result.Exceptions, e => e.Code == Codes.StatusBalanceMismatch);
    }

    [Fact]
    public async Task Rekonsiliasi_mendeteksi_mutasi_tak_sesuai_dan_utang_tanpa_mutasi()
    {
        var (_, drift) = await SeedPayableAsync(lastBalanceOverride: 900_000m);
        var (_, none) = await SeedPayableAsync(withMovements: false);

        var result = await Reconciler().ReconcileAsync(new MedicalServicePayableReconciliationQuery(), CancellationToken.None);

        Assert.Contains(result.Exceptions, e => e.Code == Codes.MovementBalanceMismatch && e.PayableId == drift.Id);
        Assert.Contains(result.Exceptions, e => e.Code == Codes.MovementBalanceMismatch && e.PayableId == none.Id);
    }

    [Fact]
    public async Task Rekonsiliasi_mendeteksi_terbayar_tanpa_alokasi_PAID_dan_alokasi_pembayaran_yang_belum_PAID_tidak_dihitung()
    {
        var (_, payable) = await SeedPayableAsync(paid: 400_000m);
        await AddPaymentAsync(payable, 400_000m, status: FinPaymentStatuses.Approved); // belum PAID → bukan dasar PaidAmount

        var result = await Reconciler().ReconcileAsync(new MedicalServicePayableReconciliationQuery(), CancellationToken.None);

        var item = Assert.Single(result.Exceptions, e => e.Code == Codes.PaidAllocationMismatch);
        Assert.Equal(400_000m, item.Expected);
        Assert.Equal(0m, item.Actual);
        Assert.Equal(0m, result.TotalPaidAllocated);
    }

    [Fact]
    public async Task Rekonsiliasi_mendeteksi_selisih_nilai_jasa_dengan_nilai_efektif_utang()
    {
        var (fee, payable) = await SeedPayableAsync();
        fee = await _db.MdfServiceFees.SingleAsync(f => f.Id == fee.Id);
        fee.FinalAmount = 800_000m;
        await _db.SaveChangesAsync();

        var result = await Reconciler().ReconcileAsync(new MedicalServicePayableReconciliationQuery(), CancellationToken.None);

        var item = Assert.Single(result.Exceptions, e => e.Code == Codes.FeeAmountMismatch);
        Assert.Equal(payable.Id, item.PayableId);
        Assert.Equal(800_000m, item.Expected);
        Assert.Equal(1_000_000m, item.Actual);
    }

    [Fact]
    public async Task Rekonsiliasi_mendeteksi_AP_dan_Payroll_bersamaan()
    {
        var (_, wrongRoute) = await SeedPayableAsync(route: MdfPaymentRoutes.Held);
        var (claimedFee, claimed) = await SeedPayableAsync();
        _db.PrlPayrollVariableInputs.Add(new PrlPayrollVariableInput
        {
            InputNumber = $"VI-{Guid.NewGuid():N}"[..20],
            InputType = "MedicalServiceFee",
            SourceType = PayrollVariableInputSources.MedicalServiceFee,
            SourceId = claimedFee.Id,
            InputStatus = "Draft"
        });
        // Klaim dibatalkan tidak dihitung.
        var (cancelledFee, _) = await SeedPayableAsync();
        _db.PrlPayrollVariableInputs.Add(new PrlPayrollVariableInput
        {
            InputNumber = $"VI-{Guid.NewGuid():N}"[..20],
            InputType = "MedicalServiceFee",
            SourceType = PayrollVariableInputSources.MedicalServiceFee,
            SourceId = cancelledFee.Id,
            InputStatus = "Cancelled"
        });
        await _db.SaveChangesAsync();

        var result = await Reconciler().ReconcileAsync(new MedicalServicePayableReconciliationQuery(), CancellationToken.None);

        var ids = result.Exceptions.Where(e => e.Code == Codes.PathConflict).Select(e => e.PayableId).ToHashSet();
        Assert.Equal(2, ids.Count);
        Assert.Contains(wrongRoute.Id, ids);
        Assert.Contains(claimed.Id, ids);
    }

    [Fact]
    public async Task Rekonsiliasi_mendeteksi_transfer_bersih_total_alokasi_dan_pajak_dobel()
    {
        var (_, a) = await SeedPayableAsync(paid: 400_000m);
        await AddPaymentAsync(a, 400_000m, deduction: 20_000m, netOverride: 390_000m, taxLines: 1);

        var (_, b) = await SeedPayableAsync(paid: 300_000m);
        var dobel = await AddPaymentAsync(b, 300_000m, deduction: 30_000m, taxLines: 2);

        var (_, c) = await SeedPayableAsync(paid: 200_000m);
        var salahTotal = await AddPaymentAsync(c, 200_000m);
        (await _db.FinPayments.SingleAsync(p => p.Id == salahTotal.Id)).TotalAmount = 250_000m;
        await _db.SaveChangesAsync();

        var result = await Reconciler().ReconcileAsync(new MedicalServicePayableReconciliationQuery(), CancellationToken.None);

        Assert.Contains(result.Exceptions, e => e.Code == Codes.PaymentNetMismatch && e.Expected == 380_000m && e.Actual == 390_000m);
        Assert.Contains(result.Exceptions, e => e.Code == Codes.TaxDuplicated && e.PaymentId == dobel.Id);
        Assert.Contains(result.Exceptions, e => e.Code == Codes.PaymentAllocationTotalMismatch && e.PaymentId == salahTotal.Id);
    }

    [Fact]
    public async Task Rekonsiliasi_pajak_yang_sudah_dibalik_lalu_diganti_tidak_dianggap_dobel()
    {
        var (_, payable) = await SeedPayableAsync(paid: 400_000m);
        var payment = await AddPaymentAsync(payable, 400_000m, deduction: 20_000m, taxLines: 1);
        var original = _db.FinPaymentDeductions.Single(d => d.PaymentId == payment.Id);
        payment = await _db.FinPayments.Include(p => p.Deductions).SingleAsync(p => p.Id == payment.Id);
        payment.Deductions.Add(new FinPaymentDeduction
        {
            DeductionType = FinPaymentDeductionTypes.Pph21,
            Direction = FinPaymentDeductionDirections.Deduction,
            Amount = 20_000m,
            IsReversal = true,
            ReversalOfDeductionId = original.Id
        });
        payment.Deductions.Add(new FinPaymentDeduction
        {
            DeductionType = FinPaymentDeductionTypes.Pph21,
            Direction = FinPaymentDeductionDirections.Deduction,
            Amount = 20_000m
        });
        await _db.SaveChangesAsync();

        var result = await Reconciler().ReconcileAsync(new MedicalServicePayableReconciliationQuery(), CancellationToken.None);

        Assert.DoesNotContain(result.Exceptions, e => e.Code == Codes.TaxDuplicated);
        Assert.Equal(20_000m, result.TotalPph21Withheld);
    }

    [Fact]
    public async Task Rekonsiliasi_dapat_dipersempit_per_periode_dan_membatasi_baris_tanpa_mengubah_hitungan()
    {
        for (var i = 0; i < 3; i++) await SeedPayableAsync(statusOverride: FinMedicalServicePayableStatuses.Paid);
        var other = (await SeedPayableAsync()).Payable;
        other.PeriodCode = "2027-02";
        await _db.SaveChangesAsync();

        var all = await Reconciler().ReconcileAsync(
            new MedicalServicePayableReconciliationQuery { MaxExceptions = 2 }, CancellationToken.None);
        var one = await Reconciler().ReconcileAsync(
            new MedicalServicePayableReconciliationQuery { PeriodCode = "2027-02" }, CancellationToken.None);

        Assert.Equal(3, all.ExceptionCount);
        Assert.Equal(2, all.Exceptions.Count);
        Assert.Equal(3, all.ExceptionsByCode.Single(c => c.Code == Codes.StatusBalanceMismatch).Count);
        Assert.Equal(1, one.PayableCount);
        Assert.True(one.IsReconciled);
        Assert.Equal("2027-02", one.PeriodCode);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(501)]
    public async Task Rekonsiliasi_menolak_batas_pengecualian_di_luar_jangkauan(int max)
    {
        await Assert.ThrowsAsync<PayableBadRequestException>(() => Reconciler().ReconcileAsync(
            new MedicalServicePayableReconciliationQuery { MaxExceptions = max }, CancellationToken.None));
    }

    [Fact]
    public async Task Rekonsiliasi_tanpa_data_kembali_kosong_dan_sesuai()
    {
        var result = await Reconciler().ReconcileAsync(new MedicalServicePayableReconciliationQuery(), CancellationToken.None);

        Assert.Equal(0, result.PayableCount);
        Assert.True(result.IsReconciled);
    }

    [Fact]
    public async Task Rekonsiliasi_tidak_mengubah_data()
    {
        var (_, payable) = await SeedPayableAsync(statusOverride: FinMedicalServicePayableStatuses.Paid);
        var before = await _db.FinMedicalServicePayables.AsNoTracking().SingleAsync(p => p.Id == payable.Id);

        await Reconciler().ReconcileAsync(new MedicalServicePayableReconciliationQuery(), CancellationToken.None);

        await using var ctx = _database.CreateContext();
        var after = await ctx.FinMedicalServicePayables.AsNoTracking().SingleAsync(p => p.Id == payable.Id);
        Assert.Equal(before.Status, after.Status);
        Assert.Equal(before.RowVersion, after.RowVersion);
        Assert.Equal(before.OutstandingAmount, after.OutstandingAmount);
    }
}

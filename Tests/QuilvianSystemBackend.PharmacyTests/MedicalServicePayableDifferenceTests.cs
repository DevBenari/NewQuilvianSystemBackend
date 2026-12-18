using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Options;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;
using Xunit;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// BE-MDF-ADJ-001 dan BE-FIN-ADJ-003 (R-1, keputusan pemilik 18 Desember 2026): selisih nilai jasa Medical Fee dengan nilai
/// efektif utang AP adalah keadaan turunan; selisih belum selesai memunculkan indikator di daftar/detail utang dan MENAHAN
/// pembayaran (buat draf, ajukan, tandai lunas).
/// </summary>
/// <remarks>
/// Ditulis untuk dijalankan pihak berwenang — build dan tes NOT RUN saat ditulis. SQLite dalam memori (<see cref="TestDatabase"/>);
/// kunci advisory dan <c>hashtext</c> dilewati/di-stub oleh infrastruktur uji. Yang TIDAK dibuktikan di sini: balapan nyata antara
/// MarkPaid dan persetujuan koreksi Medical Fee (kunci <c>FIN_PAYABLE_{id}</c> dan isolasi Serializable) — butuh PostgreSQL.
/// </remarks>
public class MedicalServicePayableDifferenceTests : IDisposable
{
    private readonly TestDatabase _database;
    private readonly ApplicationDbContext _db;
    private readonly Guid _actor = Guid.NewGuid();

    public MedicalServicePayableDifferenceTests()
    {
        _database = TestDatabase.Create();
        _db = _database.CreateContext();
    }

    public void Dispose()
    {
        _db.Dispose();
        _database.Dispose();
    }

    // ── Penilai murni ─────────────────────────────────────────────────────────────────────

    [Fact]
    public void Evaluate_tanpa_selisih_dan_tanpa_penyesuaian_menunggu_tidak_berselisih()
    {
        var d = MedicalServicePayableDifference.Evaluate(
            Guid.NewGuid(), "UJM-1", FinMedicalServicePayableStatuses.Outstanding, 1_000_000m, 0m, 1_000_000m, 0, 0);

        Assert.False(d.HasUnresolvedDifference);
        Assert.Equal(0m, d.DifferenceAmount);
        Assert.Null(d.Reason);
    }

    [Fact]
    public void Evaluate_penyesuaian_REQUESTED_adalah_selisih_sementara_walau_nilai_belum_berbeda()
    {
        var d = MedicalServicePayableDifference.Evaluate(
            Guid.NewGuid(), "UJM-1", FinMedicalServicePayableStatuses.Outstanding, 1_000_000m, 0m, 800_000m, 1, 0);

        Assert.True(d.HasUnresolvedDifference);
        Assert.Equal(MedicalServicePayableDifferenceReasons.PendingFinanceDecision, d.Reason);
        Assert.Equal(-200_000m, d.DifferenceAmount);
        Assert.Equal(1, d.PendingAdjustmentCount);
    }

    [Fact]
    public void Evaluate_nilai_berbeda_dengan_penyesuaian_ditolak_adalah_FINANCE_REJECTED()
    {
        var d = MedicalServicePayableDifference.Evaluate(
            Guid.NewGuid(), "UJM-1", FinMedicalServicePayableStatuses.Outstanding, 1_000_000m, 0m, 800_000m, 0, 1);

        Assert.Equal(MedicalServicePayableDifferenceReasons.FinanceRejected, d.Reason);
        Assert.Equal(-200_000m, d.DifferenceAmount);
    }

    [Fact]
    public void Evaluate_nilai_berbeda_tanpa_jejak_penyesuaian_adalah_MISMATCH()
    {
        var d = MedicalServicePayableDifference.Evaluate(
            Guid.NewGuid(), "UJM-1", FinMedicalServicePayableStatuses.Outstanding, 1_000_000m, 0m, 1_200_000m, 0, 0);

        Assert.Equal(MedicalServicePayableDifferenceReasons.Mismatch, d.Reason);
        Assert.Equal(200_000m, d.DifferenceAmount);
    }

    [Fact]
    public void Evaluate_penyesuaian_disetujui_membuat_nilai_efektif_sama_dengan_fee()
    {
        // DEBIT 200.000 disetujui: Original 1.000.000, Adjusted +200.000 → efektif 800.000 = fee 800.000.
        var debit = MedicalServicePayableDifference.Evaluate(
            Guid.NewGuid(), "UJM-1", FinMedicalServicePayableStatuses.Outstanding, 1_000_000m, 200_000m, 800_000m, 0, 0);
        Assert.False(debit.HasUnresolvedDifference);

        // CREDIT 150.000 disetujui: Adjusted −150.000 → efektif 1.150.000.
        var credit = MedicalServicePayableDifference.Evaluate(
            Guid.NewGuid(), "UJM-2", FinMedicalServicePayableStatuses.Outstanding, 1_000_000m, -150_000m, 1_150_000m, 0, 0);
        Assert.False(credit.HasUnresolvedDifference);
    }

    [Fact]
    public void Evaluate_utang_CANCELLED_tidak_pernah_berselisih()
    {
        var d = MedicalServicePayableDifference.Evaluate(
            Guid.NewGuid(), "UJM-1", FinMedicalServicePayableStatuses.Cancelled, 1_000_000m, 0m, 500_000m, 2, 1);

        Assert.False(d.HasUnresolvedDifference);
    }

    [Fact]
    public void Evaluate_hasil_jasa_tidak_ditemukan_tidak_membuat_selisih_nilai_tetapi_penyesuaian_REQUESTED_tetap_dihitung()
    {
        var none = MedicalServicePayableDifference.Evaluate(
            Guid.NewGuid(), "UJM-1", FinMedicalServicePayableStatuses.Outstanding, 1_000_000m, 0m, null, 0, 0);
        Assert.False(none.HasUnresolvedDifference);

        var pending = MedicalServicePayableDifference.Evaluate(
            Guid.NewGuid(), "UJM-1", FinMedicalServicePayableStatuses.Outstanding, 1_000_000m, 0m, null, 1, 0);
        Assert.True(pending.HasUnresolvedDifference);
    }

    [Fact]
    public void HasAmountMismatch_adalah_rumus_yang_sama_dengan_jejak_pembayaran()
    {
        Assert.False(MedicalServicePayableDifference.HasAmountMismatch(1_000_000m, 200_000m, 800_000m));
        Assert.True(MedicalServicePayableDifference.HasAmountMismatch(1_000_000m, 0m, 800_000m));
    }

    // ── Pembaca dan filter (SQLite) ───────────────────────────────────────────────────────

    private async Task<(MdfServiceFee Fee, FinMedicalServicePayable Payable)> SeedAsync(
        decimal payableOriginal = 1_000_000m, decimal feeFinal = 1_000_000m, decimal adjusted = 0m,
        string payableStatus = FinMedicalServicePayableStatuses.Outstanding)
    {
        var fee = new MdfServiceFee
        {
            FeeNumber = $"FEE-{Guid.NewGuid():N}"[..20],
            PeriodId = Guid.NewGuid(),
            PayeeReferenceId = Guid.NewGuid(),
            GrossAmount = feeFinal,
            AdjustmentAmount = 0m,
            FinalAmount = feeFinal,
            Status = MdfServiceFeeStatuses.Approved,
            CalculatedAt = DateTime.UtcNow
        };
        _db.MdfServiceFees.Add(fee);

        var payable = new FinMedicalServicePayable
        {
            PayableNumber = $"UJM-{Guid.NewGuid():N}"[..20],
            PayeeType = FinMedicalServicePayeeTypes.Doctor,
            PayeeReferenceId = fee.PayeeReferenceId,
            SourceMedicalServiceFeeId = fee.Id,
            PeriodCode = "2027-01",
            OriginalAmount = payableOriginal,
            AdjustedAmount = adjusted,
            OutstandingAmount = payableOriginal - adjusted,
            Status = payableStatus
        };
        _db.FinMedicalServicePayables.Add(payable);
        await _db.SaveChangesAsync();
        return (fee, payable);
    }

    private async Task AddPayableAdjustmentAsync(FinMedicalServicePayable payable, string status, string direction = FinPayableAdjustmentDirections.Debit, decimal amount = 200_000m)
    {
        _db.FinPayableAdjustments.Add(new FinPayableAdjustment
        {
            AdjustmentNumber = $"PADJ-{Guid.NewGuid():N}"[..24],
            PayableType = FinPayableAdjustmentPayableTypes.MedicalService,
            MedicalServicePayableId = payable.Id,
            Direction = direction,
            Amount = amount,
            Reason = "Koreksi uji",
            Status = status,
            RequestedBy = Guid.NewGuid(),
            RequestedAt = DateTimeOffset.UtcNow
        });
        await _db.SaveChangesAsync();
    }

    [Fact]
    public async Task Reader_utang_sehat_tidak_berselisih()
    {
        var (_, payable) = await SeedAsync();

        var difference = await MedicalServicePayableDifferenceReader.ReadOneAsync(_db, payable.Id, CancellationToken.None);

        Assert.NotNull(difference);
        Assert.False(difference!.HasUnresolvedDifference);
    }

    [Fact]
    public async Task Reader_nilai_fee_turun_tanpa_penyesuaian_utang_disetujui_adalah_selisih()
    {
        var (_, payable) = await SeedAsync(payableOriginal: 1_000_000m, feeFinal: 800_000m);
        await AddPayableAdjustmentAsync(payable, FinPayableAdjustmentStatuses.Rejected);

        var difference = await MedicalServicePayableDifferenceReader.ReadOneAsync(_db, payable.Id, CancellationToken.None);

        Assert.True(difference!.HasUnresolvedDifference);
        Assert.Equal(MedicalServicePayableDifferenceReasons.FinanceRejected, difference.Reason);
        Assert.Equal(-200_000m, difference.DifferenceAmount);
    }

    [Fact]
    public async Task Reader_penyesuaian_REQUESTED_dihitung_dan_banyak_utang_dibaca_sekali()
    {
        var (_, pending) = await SeedAsync(feeFinal: 800_000m);
        await AddPayableAdjustmentAsync(pending, FinPayableAdjustmentStatuses.Requested);
        var (_, healthy) = await SeedAsync();

        var all = await MedicalServicePayableDifferenceReader.ReadAsync(_db, [pending.Id, healthy.Id], CancellationToken.None);

        Assert.Equal(2, all.Count);
        Assert.Equal(MedicalServicePayableDifferenceReasons.PendingFinanceDecision, all[pending.Id].Reason);
        Assert.False(all[healthy.Id].HasUnresolvedDifference);
    }

    [Fact]
    public async Task Reader_penyesuaian_yang_dihapus_logis_tidak_dihitung()
    {
        var (_, payable) = await SeedAsync();
        await AddPayableAdjustmentAsync(payable, FinPayableAdjustmentStatuses.Requested);
        var row = await _db.FinPayableAdjustments.SingleAsync();
        row.IsDelete = true;
        await _db.SaveChangesAsync();

        var difference = await MedicalServicePayableDifferenceReader.ReadOneAsync(_db, payable.Id, CancellationToken.None);

        Assert.False(difference!.HasUnresolvedDifference);
    }

    [Fact]
    public async Task EnsureNoUnresolvedDifference_melempar_422_berkode_dan_tidak_melempar_untuk_utang_sehat()
    {
        var (_, healthy) = await SeedAsync();
        var (_, blocked) = await SeedAsync(feeFinal: 800_000m);

        await MedicalServicePayableDifferenceReader.EnsureNoUnresolvedDifferenceAsync(_db, healthy.Id, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<PaymentUnresolvedDifferenceException>(
            () => MedicalServicePayableDifferenceReader.EnsureNoUnresolvedDifferenceAsync(_db, blocked.Id, CancellationToken.None));
        Assert.Equal(blocked.Id, exception.PayableId);
        Assert.Equal(MedicalServicePayableDifferenceReasons.Mismatch, exception.Reason);
        Assert.Equal("PAYABLE_DIFFERENCE_UNRESOLVED", PaymentUnresolvedDifferenceException.ErrorCode);
        Assert.Contains(blocked.PayableNumber, exception.Message);
    }

    [Fact]
    public async Task Filter_UnresolvedDifferenceOnly_hanya_mengembalikan_utang_berselisih_dan_menandai_barisnya()
    {
        var (_, healthy) = await SeedAsync();
        var (_, mismatch) = await SeedAsync(feeFinal: 800_000m);
        var (_, pending) = await SeedAsync();
        await AddPayableAdjustmentAsync(pending, FinPayableAdjustmentStatuses.Requested);
        var (_, cancelled) = await SeedAsync(feeFinal: 500_000m, payableStatus: FinMedicalServicePayableStatuses.Cancelled);

        var service = new FinanceMedicalServicePayableService(
            _db, Options.Create(new FinanceMedicalServicePayableIntakeOptions()));

        var filtered = await service.GetPagedAsync(
            new MedicalServicePayableQuery { UnresolvedDifferenceOnly = true, PageSize = 50 }, includePayeeIdentity: false, CancellationToken.None);
        var all = await service.GetPagedAsync(
            new MedicalServicePayableQuery { PageSize = 50 }, includePayeeIdentity: false, CancellationToken.None);

        var ids = filtered.Items.Select(i => i.Id).ToHashSet();
        Assert.Equal(2, filtered.TotalData);
        Assert.Contains(mismatch.Id, ids);
        Assert.Contains(pending.Id, ids);
        Assert.DoesNotContain(healthy.Id, ids);
        Assert.DoesNotContain(cancelled.Id, ids);

        Assert.Equal(4, all.TotalData);
        Assert.True(all.Items.Single(i => i.Id == mismatch.Id).HasUnresolvedDifference);
        Assert.Equal(-200_000m, all.Items.Single(i => i.Id == mismatch.Id).DifferenceAmount);
        Assert.Equal(1, all.Items.Single(i => i.Id == pending.Id).PendingAdjustmentCount);
        Assert.Equal(MedicalServicePayableDifferenceReasons.PendingFinanceDecision,
            all.Items.Single(i => i.Id == pending.Id).UnresolvedReason);
        Assert.False(all.Items.Single(i => i.Id == healthy.Id).HasUnresolvedDifference);
    }

    [Fact]
    public async Task Detail_utang_memuat_indikator_selisih()
    {
        var (_, payable) = await SeedAsync(feeFinal: 800_000m);
        var service = new FinanceMedicalServicePayableService(
            _db, Options.Create(new FinanceMedicalServicePayableIntakeOptions()));

        var detail = await service.GetByIdAsync(payable.Id, includePayeeIdentity: false, CancellationToken.None);

        Assert.True(detail.HasUnresolvedDifference);
        Assert.Equal(-200_000m, detail.DifferenceAmount);
    }

    // ── Gerbang pembayaran ────────────────────────────────────────────────────────────────

    private FinancePaymentService NewPaymentService() => new(
        _db,
        new LoggerService(NullLogger<LoggerService>.Instance, new HttpContextAccessor()),
        null!, null!, null!,
        FinanceApSeed.BuildApprovalAuthorization(_db));

    private async Task<FinPayment> SeedPaymentAsync(FinMedicalServicePayable payable, string status)
    {
        var bank = FinanceApSeed.AddBankAccount(_db);
        var payment = new FinPayment
        {
            PaymentNumber = $"PAY-{Guid.NewGuid():N}"[..20],
            PaymentType = FinPaymentTypes.MedicalService,
            PayeeReferenceId = payable.PayeeReferenceId,
            BankAccountId = bank.Id,
            PaymentMethod = FinPaymentMethods.Transfer,
            TotalAmount = 500_000m,
            AllocatedAmount = 500_000m,
            NetTransferAmount = 500_000m,
            Status = status,
            RequestedBy = _actor,
            RequestedAt = DateTimeOffset.UtcNow,
            ApprovedBy = status == FinPaymentStatuses.Approved ? Guid.NewGuid() : null,
            ApprovedAt = status == FinPaymentStatuses.Approved ? DateTimeOffset.UtcNow : null
        };
        payment.Allocations.Add(new FinPaymentAllocation
        {
            PayableType = FinPaymentAllocationPayableTypes.MedicalService,
            MedicalServicePayableId = payable.Id,
            Amount = 500_000m,
            IsReversal = false
        });
        _db.FinPayments.Add(payment);
        await _db.SaveChangesAsync();
        return payment;
    }

    [Fact]
    public async Task CreateDraft_utang_berselisih_ditahan_dan_tidak_ada_pembayaran_tersimpan()
    {
        var (_, payable) = await SeedAsync(feeFinal: 800_000m);
        var bank = FinanceApSeed.AddBankAccount(_db);

        var exception = await Assert.ThrowsAsync<PaymentUnresolvedDifferenceException>(() => NewPaymentService().CreateDraftAsync(
            FinPaymentTypes.MedicalService, payable.PayeeReferenceId, bank.Id, FinPaymentMethods.Transfer, null,
            [new PaymentAllocationRequest(FinPaymentAllocationPayableTypes.MedicalService, payable.Id, 500_000m)],
            null, _actor, CancellationToken.None));

        Assert.Equal(payable.Id, exception.PayableId);
        Assert.Empty(_db.FinPayments);
    }

    [Fact]
    public async Task Submit_ditahan_bila_selisih_muncul_setelah_draf_dibuat_dan_status_tidak_berubah()
    {
        var (_, payable) = await SeedAsync(feeFinal: 800_000m); // koreksi Medical Fee disetujui sesudah draf
        var payment = await SeedPaymentAsync(payable, FinPaymentStatuses.Draft);

        await Assert.ThrowsAsync<PaymentUnresolvedDifferenceException>(
            () => NewPaymentService().SubmitAsync(payment.Id, payment.RowVersion, _actor, CancellationToken.None));

        await using var ctx = _database.CreateContext();
        Assert.Equal(FinPaymentStatuses.Draft, (await ctx.FinPayments.AsNoTracking().SingleAsync()).Status);
    }

    [Fact]
    public async Task MarkPaid_gerbang_keras_pembayaran_APPROVED_tertahan_dan_saldo_utang_tidak_berubah()
    {
        var (_, payable) = await SeedAsync(feeFinal: 800_000m);
        var payment = await SeedPaymentAsync(payable, FinPaymentStatuses.Approved);

        await Assert.ThrowsAsync<PaymentUnresolvedDifferenceException>(() => NewPaymentService().MarkPaidAsync(
            payment.Id, payment.RowVersion, "TRX-1", _actor, CancellationToken.None));

        await using var ctx = _database.CreateContext();
        var reloaded = await ctx.FinMedicalServicePayables.AsNoTracking().SingleAsync(p => p.Id == payable.Id);
        Assert.Equal(1_000_000m, reloaded.OutstandingAmount);
        Assert.Equal(0m, reloaded.PaidAmount);
        Assert.Equal(FinPaymentStatuses.Approved, (await ctx.FinPayments.AsNoTracking().SingleAsync()).Status);
        Assert.Empty(ctx.FinMedicalServicePayableMovements);
    }

    // ── Persetujuan koreksi Medical Fee tetap berjalan dengan kunci utang ─────────────────

    [Fact]
    public async Task Persetujuan_koreksi_MDF_pada_hasil_jasa_berutang_tetap_membuat_penyesuaian_REQUESTED_dan_utang_langsung_berselisih()
    {
        var maker = Guid.NewGuid();
        var checker = Guid.NewGuid();
        var (fee, payable) = await SeedAsync();
        _db.MdfFinanceHandoffs.Add(new MdfFinanceHandoff
        {
            ServiceFeeId = fee.Id,
            PayeeType = fee.PayeeType,
            PayeeReferenceId = fee.PayeeReferenceId,
            PeriodCode = "2027-01",
            GrossAmount = fee.FinalAmount,
            Status = MdfFinanceHandoffStatuses.Acknowledged
        });
        await _db.SaveChangesAsync();

        var mdf = new MedicalFeeAdjustmentService(
            _db,
            NullLogger<MedicalFeeAdjustmentService>.Instance,
            new PayrollMedicalFeeCorrectionService(_db, null!, Options.Create(new PayrollPolicyOptions())));
        var requested = await mdf.RequestAdjustmentAsync(
            fee.Id,
            new CreateAdjustmentRequest { Amount = 200_000m, Direction = MdfAdjustmentDirections.Deduction, Reason = "Koreksi tindakan yang dibatalkan" },
            "key-diff-1", maker);

        await mdf.ApproveAdjustmentAsync(fee.Id, requested.Id, new ApproveAdjustmentRequest(), checker);

        var difference = await MedicalServicePayableDifferenceReader.ReadOneAsync(_db, payable.Id, CancellationToken.None);
        Assert.True(difference!.HasUnresolvedDifference);
        Assert.Equal(MedicalServicePayableDifferenceReasons.PendingFinanceDecision, difference.Reason);
        Assert.Equal(1, difference.PendingAdjustmentCount);
    }
}

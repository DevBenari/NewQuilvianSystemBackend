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
/// BE-FIN-ADJ-002 (R-2, keputusan pemilik 18 Desember 2026): penyesuaian utang jasa medis yang tidak boleh diputuskan secara normal
/// ditandai sebagai pengecualian dengan kode PAYABLE_ALREADY_PAID, REDUCTION_EXCEEDS_OUTSTANDING, atau FULL_CANCELLATION_REQUIRED.
/// Klasifikasi satu fungsi dipakai saat permohonan terbentuk, di daftar, di persetujuan, dan di jejak pembayaran.
/// </summary>
/// <remarks>
/// Ditulis untuk dijalankan pihak berwenang — build dan tes NOT RUN saat ditulis. SQLite dalam memori (<see cref="TestDatabase"/>).
/// Penanda "sejak permohonan terbentuk" hanya dikembalikan di respons persetujuan koreksi Medical Fee dan dicatat di log; belum
/// disimpan di baris permohonan karena butuh kolom baru (migration M2, belum dibuat).
/// </remarks>
public class MedicalServicePayableAdjustmentClassifierTests : IDisposable
{
    private readonly TestDatabase _database;
    private readonly ApplicationDbContext _db;

    public MedicalServicePayableAdjustmentClassifierTests()
    {
        _database = TestDatabase.Create();
        _db = _database.CreateContext();
    }

    public void Dispose()
    {
        _db.Dispose();
        _database.Dispose();
    }

    private const string Debit = FinPayableAdjustmentDirections.Debit;
    private const string Credit = FinPayableAdjustmentDirections.Credit;
    private const string Outstanding = FinMedicalServicePayableStatuses.Outstanding;

    // ── Klasifikator murni ────────────────────────────────────────────────────────────────

    [Fact]
    public void Classify_pengurangan_di_bawah_sisa_adalah_normal()
    {
        Assert.Null(MedicalServicePayableAdjustmentClassifier.Classify(Debit, 200_000m, Outstanding, 1_000_000m, 0m));
        Assert.Null(MedicalServicePayableAdjustmentClassifier.Classify(Debit, 200_000m, FinMedicalServicePayableStatuses.Partial, 500_000m, 500_000m));
    }

    [Fact]
    public void Classify_pengurangan_melebihi_sisa_adalah_REDUCTION_EXCEEDS_OUTSTANDING()
    {
        Assert.Equal(
            MedicalServicePayableAdjustmentExceptionCodes.ReductionExceedsOutstanding,
            MedicalServicePayableAdjustmentClassifier.Classify(Debit, 300_000m, FinMedicalServicePayableStatuses.Partial, 100_000m, 900_000m));
        // Belum pernah dibayar pun tetap melebihi sisa.
        Assert.Equal(
            MedicalServicePayableAdjustmentExceptionCodes.ReductionExceedsOutstanding,
            MedicalServicePayableAdjustmentClassifier.Classify(Debit, 1_000_001m, Outstanding, 1_000_000m, 0m));
    }

    [Fact]
    public void Classify_utang_lunas_dibayar_adalah_PAYABLE_ALREADY_PAID_dan_mengalahkan_kode_lain()
    {
        Assert.Equal(
            MedicalServicePayableAdjustmentExceptionCodes.PayableAlreadyPaid,
            MedicalServicePayableAdjustmentClassifier.Classify(Debit, 200_000m, FinMedicalServicePayableStatuses.Paid, 0m, 1_000_000m));
    }

    [Fact]
    public void Classify_pengurangan_sama_dengan_sisa_dan_belum_pernah_dibayar_adalah_FULL_CANCELLATION_REQUIRED()
    {
        Assert.Equal(
            MedicalServicePayableAdjustmentExceptionCodes.FullCancellationRequired,
            MedicalServicePayableAdjustmentClassifier.Classify(Debit, 1_000_000m, Outstanding, 1_000_000m, 0m));
    }

    [Fact]
    public void Classify_pengurangan_sama_dengan_sisa_pada_utang_yang_sudah_dibayar_sebagian_adalah_sah()
    {
        // Sisa 100.000, sudah dibayar 900.000: pengurangan 100.000 membuat utang lunas, bukan pembatalan penuh.
        Assert.Null(MedicalServicePayableAdjustmentClassifier.Classify(Debit, 100_000m, FinMedicalServicePayableStatuses.Partial, 100_000m, 900_000m));
    }

    [Fact]
    public void Classify_CREDIT_dan_utang_CANCELLED_tidak_pernah_pengecualian()
    {
        Assert.Null(MedicalServicePayableAdjustmentClassifier.Classify(Credit, 5_000_000m, Outstanding, 1_000_000m, 0m));
        Assert.Null(MedicalServicePayableAdjustmentClassifier.Classify(Credit, 200_000m, FinMedicalServicePayableStatuses.Paid, 0m, 1_000_000m));
        Assert.Null(MedicalServicePayableAdjustmentClassifier.Classify(
            Debit, 5_000_000m, FinMedicalServicePayableStatuses.Cancelled, 0m, 0m));
    }

    [Theory]
    [InlineData(MedicalServicePayableAdjustmentExceptionCodes.PayableAlreadyPaid)]
    [InlineData(MedicalServicePayableAdjustmentExceptionCodes.ReductionExceedsOutstanding)]
    [InlineData(MedicalServicePayableAdjustmentExceptionCodes.FullCancellationRequired)]
    public void BuildMessage_setiap_kode_punya_pesan_khusus_tanpa_menyebut_piutang_otomatis_dibuat(string code)
    {
        var message = MedicalServicePayableAdjustmentClassifier.BuildMessage(code, 300_000m, 100_000m);

        Assert.DoesNotContain("penanganan khusus Finance", message);
        Assert.Contains("Tolak", message);
    }

    [Fact]
    public void Kode_lama_OVERPAYMENT_REVIEW_tidak_dikeluarkan_klasifikator()
    {
        var codes = new[]
        {
            MedicalServicePayableAdjustmentClassifier.Classify(Debit, 300_000m, Outstanding, 100_000m, 0m),
            MedicalServicePayableAdjustmentClassifier.Classify(Debit, 100_000m, FinMedicalServicePayableStatuses.Paid, 0m, 100_000m),
            MedicalServicePayableAdjustmentClassifier.Classify(Debit, 100_000m, Outstanding, 100_000m, 0m)
        };

        Assert.All(codes, c => Assert.NotEqual(MedicalServicePayableAdjustmentExceptionCodes.OverpaymentReview, c));
    }

    // ── Seed ──────────────────────────────────────────────────────────────────────────────

    private async Task<(MdfServiceFee Fee, FinMedicalServicePayable Payable)> SeedAsync(
        decimal original = 1_000_000m, decimal paid = 0m)
    {
        var fee = new MdfServiceFee
        {
            FeeNumber = $"FEE-{Guid.NewGuid():N}"[..20],
            PeriodId = Guid.NewGuid(),
            PayeeReferenceId = Guid.NewGuid(),
            GrossAmount = original,
            AdjustmentAmount = 0m,
            FinalAmount = original,
            Status = MdfServiceFeeStatuses.Approved,
            CalculatedAt = DateTime.UtcNow
        };
        _db.MdfServiceFees.Add(fee);

        var outstanding = original - paid;
        var payable = new FinMedicalServicePayable
        {
            PayableNumber = $"UJM-{Guid.NewGuid():N}"[..20],
            PayeeType = FinMedicalServicePayeeTypes.Doctor,
            PayeeReferenceId = fee.PayeeReferenceId,
            SourceMedicalServiceFeeId = fee.Id,
            PeriodCode = "2027-01",
            OriginalAmount = original,
            PaidAmount = paid,
            AdjustedAmount = 0m,
            OutstandingAmount = outstanding,
            Status = outstanding == 0m
                ? FinMedicalServicePayableStatuses.Paid
                : paid > 0m ? FinMedicalServicePayableStatuses.Partial : FinMedicalServicePayableStatuses.Outstanding
        };
        _db.FinMedicalServicePayables.Add(payable);
        await _db.SaveChangesAsync();
        return (fee, payable);
    }

    private async Task<FinPayableAdjustment> AddAdjustmentAsync(
        FinMedicalServicePayable payable, string direction, decimal amount, string status = FinPayableAdjustmentStatuses.Requested)
    {
        var adjustment = new FinPayableAdjustment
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
        };
        _db.FinPayableAdjustments.Add(adjustment);
        await _db.SaveChangesAsync();
        return adjustment;
    }

    private FinanceMedicalServicePayableAdjustmentService NewAdjustmentService() => new(
        _db, null!, new LoggerService(NullLogger<LoggerService>.Instance, new HttpContextAccessor()));

    // ── Daftar: kode di respons dan konsistensi dengan filter SQL ─────────────────────────

    [Fact]
    public async Task Daftar_menampilkan_kode_pengecualian_hanya_untuk_permohonan_REQUESTED()
    {
        var (_, payable) = await SeedAsync(original: 1_000_000m, paid: 900_000m); // sisa 100.000
        var requested = await AddAdjustmentAsync(payable, Debit, 300_000m);
        var rejected = await AddAdjustmentAsync(payable, Debit, 300_000m, FinPayableAdjustmentStatuses.Rejected);

        var page = await NewAdjustmentService().GetPagedAsync(
            new MedicalServicePayableAdjustmentQuery { PageSize = 50 }, CancellationToken.None);

        var requestedItem = page.Items.Single(i => i.Id == requested.Id);
        var rejectedItem = page.Items.Single(i => i.Id == rejected.Id);
        Assert.Equal(MedicalServicePayableAdjustmentExceptionCodes.ReductionExceedsOutstanding, requestedItem.ExceptionCode);
        Assert.NotNull(requestedItem.ExceptionMessage);
        Assert.Null(rejectedItem.ExceptionCode);
        Assert.Equal(900_000m, requestedItem.PayablePaidAmount);
    }

    [Fact]
    public async Task Filter_ExceptionsOnly_di_SQL_sama_dengan_hasil_klasifikator_untuk_semua_kombinasi()
    {
        var expectedIds = new HashSet<Guid>();
        var allIds = new List<Guid>();

        // (nilai asli, sudah dibayar, arah, nilai penyesuaian)
        var matrix = new (decimal Original, decimal Paid, string Direction, decimal Amount)[]
        {
            (1_000_000m, 0m, Debit, 200_000m),            // normal
            (1_000_000m, 0m, Debit, 1_000_000m),          // FULL_CANCELLATION_REQUIRED
            (1_000_000m, 0m, Debit, 1_500_000m),          // REDUCTION_EXCEEDS_OUTSTANDING
            (1_000_000m, 900_000m, Debit, 100_000m),      // sah: tepat melunasi sisa
            (1_000_000m, 900_000m, Debit, 100_001m),      // REDUCTION_EXCEEDS_OUTSTANDING
            (1_000_000m, 1_000_000m, Debit, 50_000m),     // PAYABLE_ALREADY_PAID
            (1_000_000m, 1_000_000m, Credit, 50_000m),    // CREDIT tidak pernah pengecualian
            (1_000_000m, 0m, Credit, 9_000_000m)          // CREDIT besar tetap normal
        };

        foreach (var row in matrix)
        {
            var (_, payable) = await SeedAsync(row.Original, row.Paid);
            var adjustment = await AddAdjustmentAsync(payable, row.Direction, row.Amount);
            allIds.Add(adjustment.Id);
            if (MedicalServicePayableAdjustmentClassifier.Classify(
                    row.Direction, row.Amount, payable.Status, payable.OutstandingAmount, payable.PaidAmount) is not null)
                expectedIds.Add(adjustment.Id);
        }

        var filtered = await NewAdjustmentService().GetPagedAsync(
            new MedicalServicePayableAdjustmentQuery { ExceptionsOnly = true, PageSize = 100 }, CancellationToken.None);
        var all = await NewAdjustmentService().GetPagedAsync(
            new MedicalServicePayableAdjustmentQuery { PageSize = 100 }, CancellationToken.None);

        Assert.Equal(5, expectedIds.Count);
        Assert.Equal(expectedIds, filtered.Items.Select(i => i.Id).ToHashSet());
        Assert.All(filtered.Items, i => Assert.NotNull(i.ExceptionCode));
        // Daftar tak terfilter menandai persis himpunan yang sama.
        Assert.Equal(expectedIds, all.Items.Where(i => i.ExceptionCode != null).Select(i => i.Id).ToHashSet());
        Assert.Equal(allIds.Count, all.Items.Count);
    }

    // ── Persetujuan Finance ───────────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1_000_000, 900_000, 300_000, MedicalServicePayableAdjustmentExceptionCodes.ReductionExceedsOutstanding)]
    [InlineData(1_000_000, 1_000_000, 50_000, MedicalServicePayableAdjustmentExceptionCodes.PayableAlreadyPaid)]
    [InlineData(1_000_000, 0, 1_000_000, MedicalServicePayableAdjustmentExceptionCodes.FullCancellationRequired)]
    public async Task Approve_pengecualian_ditolak_dengan_kode_spesifik_dan_saldo_serta_status_tidak_berubah(
        int original, int paid, int amount, string expectedCode)
    {
        var (_, payable) = await SeedAsync(original, paid);
        var adjustment = await AddAdjustmentAsync(payable, Debit, amount);

        var exception = await Assert.ThrowsAsync<PayableAdjustmentExceptionException>(
            () => NewAdjustmentService().ApproveAsync(adjustment.Id, adjustment.RowVersion, Guid.NewGuid(), CancellationToken.None));

        Assert.Equal(expectedCode, exception.Code);

        await using var ctx = _database.CreateContext();
        var reloadedPayable = await ctx.FinMedicalServicePayables.AsNoTracking().SingleAsync(p => p.Id == payable.Id);
        var reloadedAdjustment = await ctx.FinPayableAdjustments.AsNoTracking().SingleAsync(a => a.Id == adjustment.Id);
        Assert.Equal(payable.OutstandingAmount, reloadedPayable.OutstandingAmount);
        Assert.Equal(0m, reloadedPayable.AdjustedAmount);
        Assert.True(reloadedPayable.OutstandingAmount >= 0m);
        Assert.Equal(FinPayableAdjustmentStatuses.Requested, reloadedAdjustment.Status);
        Assert.Empty(ctx.FinMedicalServicePayableMovements);
    }

    [Fact]
    public async Task Reject_pengecualian_tetap_dapat_ditolak_dengan_alasan()
    {
        var (_, payable) = await SeedAsync(original: 1_000_000m, paid: 0m);
        var adjustment = await AddAdjustmentAsync(payable, Debit, 1_000_000m);

        var result = await NewAdjustmentService().RejectAsync(
            adjustment.Id, adjustment.RowVersion, "Menunggu pembatalan utang terkendali", Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(FinPayableAdjustmentStatuses.Rejected, result.Status);
        await using var ctx = _database.CreateContext();
        Assert.Equal(1_000_000m, (await ctx.FinMedicalServicePayables.AsNoTracking().SingleAsync(p => p.Id == payable.Id)).OutstandingAmount);
    }

    // ── Persetujuan koreksi Medical Fee: penanda sejak permohonan terbentuk ───────────────

    private async Task AddHandoffAsync(MdfServiceFee fee)
    {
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
    }

    private MedicalFeeAdjustmentService NewMdfService() => new(
        _db,
        NullLogger<MedicalFeeAdjustmentService>.Instance,
        new PayrollMedicalFeeCorrectionService(_db, null!, Options.Create(new PayrollPolicyOptions())));

    private async Task<ServiceFeeAdjustmentResponse> ApproveDeductionAsync(MdfServiceFee fee, decimal amount, string key)
    {
        var maker = Guid.NewGuid();
        var checker = Guid.NewGuid();
        var mdf = NewMdfService();
        var requested = await mdf.RequestAdjustmentAsync(
            fee.Id,
            new CreateAdjustmentRequest { Amount = amount, Direction = MdfAdjustmentDirections.Deduction, Reason = "Koreksi tindakan yang dibatalkan" },
            key, maker);
        return await mdf.ApproveAdjustmentAsync(fee.Id, requested.Id, new ApproveAdjustmentRequest(), checker);
    }

    [Fact]
    public async Task Persetujuan_MDF_pengurangan_wajar_tidak_membawa_kode_pengecualian()
    {
        var (fee, _) = await SeedAsync();
        await AddHandoffAsync(fee);

        var response = await ApproveDeductionAsync(fee, 200_000m, "key-r2-normal");

        Assert.Null(response.ApFollowUpExceptionCode);
        Assert.Null(response.ApFollowUpExceptionMessage);
    }

    [Fact]
    public async Task Persetujuan_MDF_yang_menghabiskan_utang_belum_dibayar_dikembalikan_dengan_FULL_CANCELLATION_REQUIRED()
    {
        var (fee, payable) = await SeedAsync();
        await AddHandoffAsync(fee);

        var response = await ApproveDeductionAsync(fee, 1_000_000m, "key-r2-full");

        Assert.Equal(MedicalServicePayableAdjustmentExceptionCodes.FullCancellationRequired, response.ApFollowUpExceptionCode);
        Assert.False(string.IsNullOrWhiteSpace(response.ApFollowUpExceptionMessage));
        // Permohonan tetap lahir REQUESTED dan saldo utang tidak berubah.
        var followUp = await _db.FinPayableAdjustments.AsNoTracking().SingleAsync(a => a.MedicalServicePayableId == payable.Id);
        Assert.Equal(FinPayableAdjustmentStatuses.Requested, followUp.Status);
        Assert.Equal(1_000_000m, (await _db.FinMedicalServicePayables.AsNoTracking().SingleAsync(p => p.Id == payable.Id)).OutstandingAmount);
    }

    [Fact]
    public async Task Persetujuan_MDF_pada_utang_yang_sebagian_dibayar_dikembalikan_dengan_REDUCTION_EXCEEDS_OUTSTANDING()
    {
        var (fee, _) = await SeedAsync(original: 1_000_000m, paid: 900_000m); // sisa 100.000
        await AddHandoffAsync(fee);

        var response = await ApproveDeductionAsync(fee, 300_000m, "key-r2-exceed");

        Assert.Equal(MedicalServicePayableAdjustmentExceptionCodes.ReductionExceedsOutstanding, response.ApFollowUpExceptionCode);
    }

    // ── Jejak pembayaran Medical Fee ──────────────────────────────────────────────────────

    [Fact]
    public async Task Jejak_pembayaran_melaporkan_kode_spesifik_dan_bukan_OVERPAYMENT_REVIEW()
    {
        var (fee, _) = await SeedAsync(original: 1_000_000m, paid: 900_000m);
        await AddHandoffAsync(fee);
        await ApproveDeductionAsync(fee, 300_000m, "key-r2-trace");

        var trace = await new MedicalFeePaymentTraceReader(_db).ReadAsync(fee.Id, null, CancellationToken.None);

        Assert.Contains(MdfPaymentTraceExceptionCodes.ReductionExceedsOutstanding, trace.ExceptionCodes);
        Assert.DoesNotContain(MdfPaymentTraceExceptionCodes.OverpaymentReview, trace.ExceptionCodes);
    }
}

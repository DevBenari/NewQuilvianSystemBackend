using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLAN-REPAIR-017 (2 Des 2026): reset plafon per 1 Januari dihitung ulang dari buku besar tanpa baris mutasi buatan.
/// Skenario rumah sakit: perawat yang plafonnya habis di 2026, pemakaian pagi 1 Januari 2027, tanggungan, retur tagihan.
/// </summary>
public sealed class YearEndBenefitResetTests : IDisposable
{
    private static readonly TimeSpan Wib = TimeSpan.FromHours(7);
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _enrExhausted = Guid.NewGuid();   // Rina: plafon 15 jt habis di 2026
    private readonly Guid _enrJanUse = Guid.NewGuid();      // Budi: sisa 1 jt dari 2026, pakai 500 rb pada 1 Jan 2027 pagi
    private readonly Guid _enrReturned = Guid.NewGuid();    // Sari: pakai 300 rb 2 Jan lalu diretur 3 Jan; retur atas pemakaian Des tak dihitung
    private readonly Guid _enrCancelled = Guid.NewGuid();
    private readonly Guid _enrNoLimit = Guid.NewGuid();
    private readonly Guid _depChild = Guid.NewGuid();

    public YearEndBenefitResetTests()
    {
        using var ctx = _db.CreateContext();
        TrxEmployeeBenefitEnrollment Enr(Guid id, string status, decimal limit, decimal used, decimal remaining) => new()
        {
            Id = id, WorkforceProfileId = Guid.NewGuid(), BenefitPlanId = Guid.NewGuid(), EnrollmentNumber = "EBE-" + id.ToString("N")[..6],
            EnrollmentStatus = status, CoverageLevel = "Family", CurrencyCode = "IDR", CoverageLimitAmount = limit, UsedAmount = used, RemainingAmount = remaining,
        };
        ctx.TrxEmployeeBenefitEnrollments.AddRange(
            Enr(_enrExhausted, "Active", 15_000_000m, 15_000_000m, 0m),
            Enr(_enrJanUse, "Active", 15_000_000m, 14_500_000m, 500_000m),
            Enr(_enrReturned, "Active", 10_000_000m, 9_000_000m, 1_000_000m),
            Enr(_enrCancelled, "Cancelled", 15_000_000m, 15_000_000m, 0m),
            Enr(_enrNoLimit, "Active", 0m, 0m, 0m));
        ctx.TrxEmployeeBenefitDependents.Add(new TrxEmployeeBenefitDependent
        {
            Id = _depChild, EmployeeBenefitEnrollmentId = _enrExhausted, WorkforceProfileId = Guid.NewGuid(), DependentName = "Salsa", RelationshipType = "Child",
            DependentStatus = "Verified", VerificationStatus = "Verified", CoverageLimitAmount = 5_000_000m, UsedAmount = 5_000_000m, RemainingAmount = 0m, IsActive = true,
        });

        HrdBenefitBalanceMovement Move(Guid enrollmentId, string type, decimal amount, decimal before, DateTimeOffset at, Guid? reverses = null, Guid? id = null, Guid? dependentId = null) => new()
        {
            Id = id ?? Guid.NewGuid(), EmployeeBenefitEnrollmentId = enrollmentId, EmployeeBenefitDependentId = dependentId,
            BenefitPersonKind = dependentId.HasValue ? "DEPENDENT" : "ENROLLMENT", MovementType = type, SourceHandoffKey = Guid.NewGuid(), InvoiceId = Guid.NewGuid(),
            Amount = amount, BalanceBefore = before, BalanceAfter = type == "USE" ? before - amount : before + amount, OccurredAt = at, ReversesMovementId = reverses,
        };
        var dec2026 = new DateTimeOffset(2026, 12, 20, 9, 0, 0, Wib);
        var decUseSari = Guid.NewGuid();
        var janUseSari = Guid.NewGuid();
        ctx.HrdBenefitBalanceMovements.AddRange(
            Move(_enrExhausted, "USE", 15_000_000m, 15_000_000m, new DateTimeOffset(2026, 10, 5, 10, 0, 0, Wib)),
            Move(_enrExhausted, "USE", 5_000_000m, 5_000_000m, dec2026, dependentId: _depChild),
            Move(_enrJanUse, "USE", 14_000_000m, 15_000_000m, dec2026),
            Move(_enrJanUse, "USE", 500_000m, 1_000_000m, new DateTimeOffset(2027, 1, 1, 8, 0, 0, Wib)),
            Move(_enrReturned, "USE", 200_000m, 1_200_000m, dec2026, id: decUseSari),
            Move(_enrReturned, "USE", 300_000m, 1_000_000m, new DateTimeOffset(2027, 1, 2, 9, 0, 0, Wib), id: janUseSari),
            Move(_enrReturned, "RETURN", 300_000m, 700_000m, new DateTimeOffset(2027, 1, 3, 9, 0, 0, Wib), reverses: janUseSari),
            Move(_enrReturned, "RETURN", 200_000m, 1_000_000m, new DateTimeOffset(2027, 1, 2, 10, 0, 0, Wib), reverses: decUseSari));
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private async Task<int> Reset()
    {
        using var ctx = _db.CreateContext();
        return await YearEndBenefitExpiryWorker.ResetAnnualBalancesAsync(ctx, 2027, NullLogger.Instance, CancellationToken.None);
    }

    private async Task<(decimal Used, decimal Remaining)> Enrollment(Guid id)
    {
        using var ctx = _db.CreateContext();
        var e = await ctx.TrxEmployeeBenefitEnrollments.AsNoTracking().SingleAsync(x => x.Id == id);
        return (e.UsedAmount, e.RemainingAmount);
    }

    [Fact]
    public async Task Plafon_habis_tahun_lalu_dipulihkan_penuh()
    {
        await Reset();
        Assert.Equal((0m, 15_000_000m), await Enrollment(_enrExhausted));
    }

    [Fact]
    public async Task Pemakaian_pagi_1_Januari_sebelum_reset_tetap_terhitung()
    {
        await Reset();
        Assert.Equal((500_000m, 14_500_000m), await Enrollment(_enrJanUse));
    }

    [Fact]
    public async Task Retur_atas_pemakaian_tahun_berjalan_dihitung_retur_atas_pemakaian_tahun_lalu_tidak()
    {
        await Reset();
        Assert.Equal((0m, 10_000_000m), await Enrollment(_enrReturned));
    }

    [Fact]
    public async Task Plafon_tanggungan_ikut_direset()
    {
        await Reset();
        using var ctx = _db.CreateContext();
        var d = await ctx.TrxEmployeeBenefitDependents.AsNoTracking().SingleAsync(x => x.Id == _depChild);
        Assert.Equal(0m, d.UsedAmount);
        Assert.Equal(5_000_000m, d.RemainingAmount);
    }

    [Fact]
    public async Task Kepesertaan_dibatalkan_dan_tanpa_plafon_tidak_disentuh_tanpa_baris_mutasi_buatan()
    {
        await Reset();
        Assert.Equal((15_000_000m, 0m), await Enrollment(_enrCancelled));
        Assert.Equal((0m, 0m), await Enrollment(_enrNoLimit));
        using var ctx = _db.CreateContext();
        Assert.Equal(8, await ctx.HrdBenefitBalanceMovements.CountAsync());
    }

    [Fact]
    public async Task Dijalankan_dua_kali_hasilnya_sama()
    {
        var first = await Reset();
        var second = await Reset();
        Assert.Equal(4, first); // Rina, Budi, Sari, tanggungan Salsa
        Assert.Equal(0, second);
        Assert.Equal((500_000m, 14_500_000m), await Enrollment(_enrJanUse));
    }

    [Theory]
    [InlineData("2026-12-31T17:30:00+00:00", true)]   // 1 Jan 00.30 WIB
    [InlineData("2027-01-07T12:00:00+00:00", true)]   // 7 Jan 19.00 WIB
    [InlineData("2027-01-07T17:30:00+00:00", false)]  // 8 Jan 00.30 WIB
    [InlineData("2026-12-31T16:30:00+00:00", false)]  // 31 Des 23.30 WIB
    public void Jendela_reset_memakai_tanggal_WIB(string utc, bool expected)
    {
        Assert.Equal(expected, YearEndBenefitExpiryWorker.IsInResetWindow(DateTimeOffset.Parse(utc)));
    }
}

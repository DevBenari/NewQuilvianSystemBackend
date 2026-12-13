using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Enums;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Enums;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Tests.PatientManagement.Infrastructure;

namespace QuilvianSystemBackend.Tests.PatientManagement;

/// <summary>
/// crm-membership <c>BE-CRM-040</c> dengan DI seperti aplikasi: <see cref="BillingMembershipFeeService"/> menerima
/// <see cref="PatientMembershipFeeLinkService"/>, dan penerima kabar pembalikan mengambil port tagihan (Billing) saat
/// dipanggil. Membuktikan tidak ada dependensi melingkar dan pemeriksaan ulang <c>VAL-30</c> membaca tagihan Billing
/// sungguhan (SQLite memori). <c>BE-CRM-041</c>: pendaftaran turunan berdana dibatalkan lewat Billing sungguhan dan
/// tampil "Batal – Perlu Refund" di Rekap Iuran (<c>AT-70</c>).
/// </summary>
public sealed class MembershipFeeReversalBillingTests : IDisposable
{
    private static readonly Guid Aktor = Guid.Parse("77777777-7777-7777-7777-777777777777");
    private static readonly DateTimeOffset Sekarang = new(2026, 12, 4, 14, 5, 0, TimeSpan.FromHours(7));

    private readonly DbTagihanSqlite _db = new();
    private readonly ServiceProvider _layanan;
    private readonly Guid _tierGold;

    public MembershipFeeReversalBillingTests()
    {
        var config = new ConfigurationBuilder().Build();
        _layanan = new ServiceCollection()
            .AddScoped(_ => _db.Konteks())
            .AddSingleton<IConfiguration>(config)
            .AddSingleton<TimeProvider>(new JamTetap(Sekarang))
            .AddSingleton<ILogger<LoggerService>>(NullLogger<LoggerService>.Instance)
            .AddSingleton<IHttpContextAccessor, HttpContextAccessor>()
            .AddScoped<LoggerService>()
            .AddScoped<PatientMembershipStatusResolver>()
            .AddSingleton(Options.Create(new BillingInvoiceNumberOptions()))
            .AddScoped<BillingNumberSeriesService>()
            .AddScoped<PatientMembershipFeeLinkService>()
            .AddScoped<BillingMembershipFeeService>()
            .AddScoped<IMembershipFeeChargePort>(sp => sp.GetRequiredService<BillingMembershipFeeService>())
            .AddScoped<PatientMembershipFeeRecapService>()
            .BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        using var k = _db.Konteks();
        var tier = new MstMembershipTier
        {
            Id = Guid.NewGuid(), TierCode = "GOLD-UJI", TierName = "Gold", TierType = MembershipTierType.Gold,
            PriorityLevel = 2, AnnualFeeAmount = 2_400_000m, IsActive = true
        };
        k.Set<MstMembershipTier>().Add(tier);
        k.SaveChanges();
        _tierGold = tier.Id;
    }

    public void Dispose()
    {
        _layanan.Dispose();
        _db.Dispose();
    }

    [Fact]
    public void DI_aplikasi_tidak_melingkar_Billing_dan_penerima_kabar_dapat_dibuat()
    {
        using var scope = _layanan.CreateScope();

        Assert.IsType<BillingMembershipFeeService>(scope.ServiceProvider.GetRequiredService<IMembershipFeeChargePort>());
        Assert.NotNull(scope.ServiceProvider.GetRequiredService<PatientMembershipFeeLinkService>());
    }

    [Fact]
    public async Task Tagihan_Billing_Belum_Dibayar_sesudah_pembalikan_membership_kembali_menunggu()
    {
        var (membership, charge) = Aktif(BillingMembershipFeeChargeStatuses.Unpaid, 0m);

        using var scope = _layanan.CreateScope();
        var hasil = await scope.ServiceProvider.GetRequiredService<PatientMembershipFeeLinkService>()
            .ApplyFeePaymentReversedAsync(Kabar(membership, charge), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.Reverted, hasil.Outcome);
        Assert.Equal(new DateTimeOffset(2026, 12, 11, 14, 0, 0, TimeSpan.FromHours(7)), hasil.NewPaymentDueAt);
        await using var k = _db.Konteks();
        Assert.Equal(MembershipStatus.PendingPayment,
            (await k.Set<MstPatientMembership>().AsNoTracking().SingleAsync(x => x.Id == membership)).MembershipStatus);
    }

    [Fact]
    public async Task VAL30_tagihan_Billing_masih_Lunas_ChargeStillPaid_tanpa_perubahan()
    {
        var (membership, charge) = Aktif(BillingMembershipFeeChargeStatuses.Paid, 2_400_000m);

        using var scope = _layanan.CreateScope();
        var hasil = await scope.ServiceProvider.GetRequiredService<PatientMembershipFeeLinkService>()
            .ApplyFeePaymentReversedAsync(Kabar(membership, charge), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.ChargeStillPaid, hasil.Outcome);
        await using var k = _db.Konteks();
        Assert.Equal(MembershipStatus.Active,
            (await k.Set<MstPatientMembership>().AsNoTracking().SingleAsync(x => x.Id == membership)).MembershipStatus);
    }

    [Fact]
    public async Task AT70_perpanjangan_turunan_berdana_batal_tagihan_Billing_tetap_dan_Rekap_Perlu_Refund()
    {
        var (gold, charge) = Aktif(BillingMembershipFeeChargeStatuses.Unpaid, 0m);
        var (perpanjangan, chargePerpanjangan) = PerpanjanganMenunggu(gold, BillingMembershipFeeChargeStatuses.PartiallyPaid, 500_000m);

        using (var scope = _layanan.CreateScope())
        {
            var hasil = await scope.ServiceProvider.GetRequiredService<PatientMembershipFeeLinkService>()
                .ApplyFeePaymentReversedAsync(Kabar(gold, charge), Aktor);
            Assert.Equal(MembershipFeeReversalOutcome.Reverted, hasil.Outcome);
        }

        await using (var k = _db.Konteks())
        {
            var batal = await k.Set<MstPatientMembership>().AsNoTracking().SingleAsync(x => x.Id == perpanjangan);
            Assert.Equal(MembershipStatus.Cancelled, batal.MembershipStatus);
            Assert.Equal(MembershipCancellationCategory.SupersededByReversal, batal.CancellationCategory);
            var pasien = batal.PatientId;
            Assert.Equal(1, await k.Set<MstPatientMembership>()
                .CountAsync(x => x.PatientId == pasien && x.MembershipStatus == MembershipStatus.PendingPayment));

            // Dana tidak disentuh: tagihan turunan tetap Dibayar Sebagian, tidak dibatalkan.
            var tagihan = await k.BilMembershipFeeCharges.AsNoTracking().SingleAsync(x => x.Id == chargePerpanjangan);
            Assert.Equal(BillingMembershipFeeChargeStatuses.PartiallyPaid, tagihan.Status);
            Assert.Equal(500_000m, tagihan.PaidAmount);
            Assert.Null(tagihan.CancelledAt);
        }

        using (var scope = _layanan.CreateScope())
        {
            var rekap = await scope.ServiceProvider.GetRequiredService<PatientMembershipFeeRecapService>()
                .GetRecapAsync(new PatientMembershipFeeRecapQuery { RegistrationType = "Renewal", Flag = "RefundPending" });

            Assert.True(rekap.IsSuccess, rekap.Message);
            var baris = Assert.Single(rekap.Data!.Items);
            Assert.Equal(perpanjangan, baris.MembershipId);
            Assert.True(baris.IsRefundPending);
            Assert.Equal(500_000m, baris.RefundPendingAmount);
            Assert.Equal("Induk dibalik", baris.CancellationCategoryName);
            Assert.Equal(500_000m, rekap.Data.Totals.TotalRefundPendingAmount);
        }
    }

    private (Guid Membership, Guid Charge) PerpanjanganMenunggu(Guid induk, string statusTagihan, decimal dibayar)
    {
        using var k = _db.Konteks();
        var pasien = k.Set<MstPatientMembership>().AsNoTracking().Single(x => x.Id == induk).PatientId;
        var membershipId = Guid.NewGuid();
        var charge = new BilMembershipFeeCharge
        {
            Id = Guid.NewGuid(), ChargeNumber = "MFC-UJI-" + Guid.NewGuid().ToString("N")[..6], MembershipId = membershipId,
            PatientId = pasien, FeeAmount = 2_400_000m, PaidAmount = dibayar, Status = statusTagihan,
            PaymentDueAt = new DateTimeOffset(2026, 12, 8, 9, 0, 0, TimeSpan.FromHours(7))
        };
        k.Set<MstPatientMembership>().Add(new MstPatientMembership
        {
            Id = membershipId, PatientId = pasien, MembershipTierId = _tierGold,
            MemberNumber = "MBR-UJI-" + Guid.NewGuid().ToString("N")[..8], MembershipStatus = MembershipStatus.PendingPayment,
            RegistrationType = MembershipRegistrationType.Renewal, JoinDate = new DateTime(2026, 12, 3),
            FeeAmountSnapshot = 2_400_000m, FeeChargeReferenceId = charge.Id, PaymentDueAt = charge.PaymentDueAt,
            PreviousPatientMembershipId = induk, RowVersion = Guid.NewGuid()
        });
        k.BilMembershipFeeCharges.Add(charge);
        k.SaveChanges();
        return (membershipId, charge.Id);
    }

    private (Guid Membership, Guid Charge) Aktif(string statusTagihan, decimal dibayar)
    {
        using var k = _db.Konteks();
        var pasien = new MstPatient
        {
            Id = Guid.NewGuid(), PatientCode = "P-" + Guid.NewGuid().ToString("N")[..6],
            MedicalRecordNumber = "RM-" + Guid.NewGuid().ToString("N")[..6], FullName = "Pasien Uji", IsActive = true
        };
        var membershipId = Guid.NewGuid();
        var charge = new BilMembershipFeeCharge
        {
            Id = Guid.NewGuid(), ChargeNumber = "MFC-UJI-" + Guid.NewGuid().ToString("N")[..6], MembershipId = membershipId,
            PatientId = pasien.Id, FeeAmount = 2_400_000m, PaidAmount = dibayar, Status = statusTagihan,
            PaymentDueAt = new DateTimeOffset(2026, 12, 8, 9, 0, 0, TimeSpan.FromHours(7))
        };
        k.Set<MstPatient>().Add(pasien);
        k.Set<MstPatientMembership>().Add(new MstPatientMembership
        {
            Id = membershipId, PatientId = pasien.Id, MembershipTierId = _tierGold,
            MemberNumber = "MBR-UJI-" + Guid.NewGuid().ToString("N")[..8], MembershipStatus = MembershipStatus.Active,
            RegistrationType = MembershipRegistrationType.New, JoinDate = new DateTime(2026, 12, 1),
            PeriodStartDate = new DateTime(2026, 12, 2), ExpiredDate = new DateTime(2027, 12, 1), IsActive = true, IsPrimary = true,
            FeeAmountSnapshot = 2_400_000m, FeeChargeReferenceId = charge.Id, RowVersion = Guid.NewGuid()
        });
        k.BilMembershipFeeCharges.Add(charge);
        k.SaveChanges();
        return (membershipId, charge.Id);
    }

    private static MembershipFeeReversalNotice Kabar(Guid membership, Guid charge) =>
        new(membership, charge, Guid.NewGuid(), Guid.NewGuid(), "KW-2612-000311",
            new DateTimeOffset(2026, 12, 4, 14, 0, 0, TimeSpan.FromHours(7)));

    private sealed class JamTetap(DateTimeOffset sekarang) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => sekarang.ToUniversalTime();
    }
}

using System.Reflection;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Enums;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Enums;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Services;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Tests.PatientManagement.Infrastructure;

namespace QuilvianSystemBackend.Tests.PatientManagement;

/// <summary>
/// crm-membership <c>BE-CRM-033</c> terhadap implementasi Billing sungguhan (<see cref="BillingMembershipFeeService"/>)
/// di SQLite memori: batal berdana otomatis (<c>AT-47</c>) dan oleh petugas (<c>AT-49</c>) sampai Rekap Iuran
/// "Batal – Perlu Refund", tagihan Lunas (<c>AT-48</c>, <c>VAL-27</c>), dan penolakan bayar sesudah batal
/// (<c>AT-51</c>, <c>INV-12</c>) lewat pemeriksaan tagihan yang dipanggil Kasir sebelum settlement dibuat.
/// Bukan pengganti uji endpoint lokal dan alur Kasir sungguhan.
/// </summary>
public sealed class MembershipFundedCancelBillingTests : IDisposable
{
    private static readonly Guid Aktor = Guid.Parse("66666666-6666-6666-6666-666666666666");
    private static readonly DateTimeOffset SebelumBatas = Wib(4, 10);
    private static readonly DateTimeOffset LewatBatas = Wib(9, 0, 5);
    private static readonly DateTimeOffset BatasBayar = Wib(8, 9);

    private readonly DbTagihanSqlite _db = new();
    private readonly TestDatabase _dbNomor = TestDatabase.Create();
    private readonly Guid _tierGold;

    public MembershipFundedCancelBillingTests()
    {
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
        _db.Dispose();
        _dbNomor.Dispose();
    }

    [Fact]
    public async Task AT47_AT51_batal_otomatis_berdana_tagihan_tetap_dibayar_sebagian_rekap_perlu_refund_dan_bayar_ditolak()
    {
        var (membership, charge) = Menunggu(1_000_000m, BillingMembershipFeeChargeStatuses.PartiallyPaid);

        await using (var k = _db.Konteks())
        {
            var hasil = await Service(k, LewatBatas).RunDailyLifecycleAsync();
            Assert.Equal(1, hasil.UnpaidCancelled);
            Assert.Equal(0, hasil.Failures);
        }

        await using (var k = _db.Konteks())
        {
            var m = await k.Set<MstPatientMembership>().AsNoTracking().SingleAsync(x => x.Id == membership);
            Assert.Equal(MembershipStatus.Cancelled, m.MembershipStatus);
            Assert.Equal(MembershipCancellationCategory.Unpaid, m.CancellationCategory);
            var refund = await k.Set<PatMembershipStatusHistory>().AsNoTracking()
                .SingleAsync(x => x.PatientMembershipId == membership && x.ActionCode == "REFUND_REQUESTED");
            Assert.Equal(charge, refund.ReferenceId);
        }

        await AssertTagihanTetap(charge, 1_000_000m);
        await AssertRekapPerluRefund(membership, 1_000_000m, LewatBatas);

        // AT-51: Kasir memeriksa tagihan sebelum settlement baru. Sesudah batal otomatis batas bayar sudah lewat,
        // jadi pemeriksaan batas waktu yang lebih dulu menolak.
        var tolak = await BayarSisa(charge, 1_400_000m, LewatBatas);
        Assert.StartsWith("Batas pembayaran iuran sudah lewat", tolak.Message);
        await AssertTagihanTetap(charge, 1_000_000m);
    }

    [Fact]
    public async Task AT49_AT51_petugas_membatalkan_berdana_200_rekap_perlu_refund_dan_bayar_ditolak()
    {
        var (membership, charge) = Menunggu(500_000m, BillingMembershipFeeChargeStatuses.PartiallyPaid);

        await using (var k = _db.Konteks())
        {
            var rowVersion = (await k.Set<MstPatientMembership>().AsNoTracking().SingleAsync(x => x.Id == membership)).RowVersion;
            var hasil = await Service(k, SebelumBatas).CancelAsync(membership, new CancelPatientMembershipRequest
            {
                Category = MembershipCancellationCategory.PatientRequest,
                Reason = "Pasien membatalkan pendaftaran di loket",
                ExpectedRowVersion = rowVersion
            }, Aktor);

            Assert.Equal(StatusCodes.Status200OK, hasil.StatusCode);
            Assert.Equal("Membership dibatalkan. Dana Rp 500.000 yang sudah diterima tercatat Perlu Refund di Kasir.", hasil.Message);
        }

        await AssertTagihanTetap(charge, 500_000m);
        await AssertRekapPerluRefund(membership, 500_000m, SebelumBatas);

        var tolak = await BayarSisa(charge, 1_900_000m, SebelumBatas);
        Assert.Equal("Membership tidak lagi menunggu pembayaran; tagihan tidak dapat dibayar.", tolak.Message);
        await AssertTagihanTetap(charge, 500_000m);
    }

    [Fact]
    public async Task VAL27_petugas_membatalkan_tagihan_lunas_409_tidak_berubah()
    {
        var (membership, charge) = Menunggu(2_400_000m, BillingMembershipFeeChargeStatuses.Paid);

        await using (var k = _db.Konteks())
        {
            var rowVersion = (await k.Set<MstPatientMembership>().AsNoTracking().SingleAsync(x => x.Id == membership)).RowVersion;
            var hasil = await Service(k, LewatBatas).CancelAsync(membership, new CancelPatientMembershipRequest
            {
                Category = MembershipCancellationCategory.PatientRequest,
                Reason = "Pasien membatalkan pendaftaran di loket",
                ExpectedRowVersion = rowVersion
            }, Aktor);

            Assert.Equal(StatusCodes.Status409Conflict, hasil.StatusCode);
            Assert.Equal("Iuran sudah lunas dan aktivasi sedang disinkronkan. Pembatalan tidak dapat diteruskan.", hasil.Message);
        }

        await using (var k = _db.Konteks())
        {
            Assert.Equal(MembershipStatus.PendingPayment,
                (await k.Set<MstPatientMembership>().AsNoTracking().SingleAsync(x => x.Id == membership)).MembershipStatus);
            Assert.False(await k.Set<PatMembershipStatusHistory>().AnyAsync(x => x.PatientMembershipId == membership));
            Assert.Equal(BillingMembershipFeeChargeStatuses.Paid,
                (await k.BilMembershipFeeCharges.AsNoTracking().SingleAsync(x => x.Id == charge)).Status);
        }
    }

    /// <summary>
    /// <c>AT-48</c> dengan Billing sungguhan: proses harian lebih dulu mengulang konfirmasi pelunasan
    /// (<c>RetryUnconfirmedAsync</c>), jadi tagihan Lunas mengaktifkan membership dan tidak pernah dibatalkan.
    /// Cabang "dilewati" pada <c>CancelUnpaidAsync</c> sendiri diuji dengan port tiruan.
    /// </summary>
    [Fact]
    public async Task AT48_tagihan_lunas_lewat_batas_tidak_dibatalkan_proses_harian()
    {
        var (membership, charge) = Menunggu(2_400_000m, BillingMembershipFeeChargeStatuses.Paid);

        await using (var k = _db.Konteks())
        {
            var hasil = await Service(k, LewatBatas).RunDailyLifecycleAsync();
            Assert.Equal(0, hasil.UnpaidCancelled);
        }

        await using (var k = _db.Konteks())
        {
            Assert.NotEqual(MembershipStatus.Cancelled,
                (await k.Set<MstPatientMembership>().AsNoTracking().SingleAsync(x => x.Id == membership)).MembershipStatus);
            Assert.False(await k.Set<PatMembershipStatusHistory>().AnyAsync(x =>
                x.PatientMembershipId == membership && (x.ActionCode == "UNPAID_CANCELLED" || x.ActionCode == "REFUND_REQUESTED")));
            Assert.Equal(BillingMembershipFeeChargeStatuses.Paid,
                (await k.BilMembershipFeeCharges.AsNoTracking().SingleAsync(x => x.Id == charge)).Status);
        }
    }

    [Fact]
    public async Task Belum_dibayar_dengan_tender_berjalan_petugas_409()
    {
        var (membership, charge) = Menunggu(0m, BillingMembershipFeeChargeStatuses.Unpaid);
        TambahTenderBerjalan(charge);

        await using var k = _db.Konteks();
        var rowVersion = (await k.Set<MstPatientMembership>().AsNoTracking().SingleAsync(x => x.Id == membership)).RowVersion;
        var hasil = await Service(k, SebelumBatas).CancelAsync(membership, new CancelPatientMembershipRequest
        {
            Category = MembershipCancellationCategory.PatientRequest,
            Reason = "Pasien membatalkan pendaftaran di loket",
            ExpectedRowVersion = rowVersion
        }, Aktor);

        Assert.Equal(StatusCodes.Status409Conflict, hasil.StatusCode);
        Assert.Equal("Ada pembayaran iuran yang sedang diproses di Kasir. Tunggu hingga selesai sebelum membatalkan.", hasil.Message);
    }

    /// <summary>
    /// Risiko yang diterima (<c>RSK-CRM-01</c>, <c>DEC-CRM-006</c>): Billing memeriksa dana masuk sebelum tender berjalan,
    /// sehingga tagihan Dibayar Sebagian yang juga punya tender berjalan tetap dibatalkan. Uji ini mengunci perilaku itu
    /// agar perubahan urutan pemeriksaan di Billing terlihat.
    /// </summary>
    [Fact]
    public async Task RSK_CRM_01_dibayar_sebagian_dengan_tender_berjalan_tetap_dibatalkan()
    {
        var (membership, charge) = Menunggu(1_000_000m, BillingMembershipFeeChargeStatuses.PartiallyPaid);
        TambahTenderBerjalan(charge);

        await using var k = _db.Konteks();
        var hasil = await Service(k, LewatBatas).RunDailyLifecycleAsync();

        Assert.Equal(1, hasil.UnpaidCancelled);
        await AssertTagihanTetap(charge, 1_000_000m);
    }

    // ---------------------------------------------------------------- pembantu

    private (Guid Membership, Guid Charge) Menunggu(decimal dibayar, string statusTagihan)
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
            Id = Guid.NewGuid(),
            ChargeNumber = "MFC-UJI-" + Guid.NewGuid().ToString("N")[..6],
            MembershipId = membershipId,
            PatientId = pasien.Id,
            FeeAmount = 2_400_000m,
            PaidAmount = dibayar,
            Status = statusTagihan,
            PaymentDueAt = BatasBayar,
            SettledAt = statusTagihan == BillingMembershipFeeChargeStatuses.Paid ? Wib(4, 9) : null
        };
        var membership = new MstPatientMembership
        {
            Id = membershipId, PatientId = pasien.Id, MembershipTierId = _tierGold,
            MemberNumber = "MBR-UJI-" + Guid.NewGuid().ToString("N")[..8],
            MembershipStatus = MembershipStatus.PendingPayment, RegistrationType = MembershipRegistrationType.New,
            JoinDate = new DateTime(2026, 12, 1), FeeAmountSnapshot = 2_400_000m, PaymentDueAt = BatasBayar,
            FeeChargeReferenceId = charge.Id, RowVersion = Guid.NewGuid()
        };
        k.Set<MstPatient>().Add(pasien);
        k.Set<MstPatientMembership>().Add(membership);
        k.BilMembershipFeeCharges.Add(charge);
        k.SaveChanges();
        return (membershipId, charge.Id);
    }

    private void TambahTenderBerjalan(Guid chargeId)
    {
        using var k = _db.Konteks();
        var metode = new MstPaymentMethod { Id = Guid.NewGuid(), PaymentMethodCode = "QRIS-" + Guid.NewGuid().ToString("N")[..4], PaymentMethodName = "QRIS" };
        var settlement = new BilSettlement
        {
            Id = Guid.NewGuid(), MembershipFeeChargeId = chargeId, Purpose = BillingSettlementPurposes.MembershipFee,
            RequestedAmount = 1_400_000m, Status = BillingSettlementStatuses.Settled, IdempotencyKey = Guid.NewGuid(),
            PayloadHash = "uji", CorrelationId = Guid.NewGuid(), CausationId = Guid.NewGuid(), StartedAt = SebelumBatas
        };
        k.Set<MstPaymentMethod>().Add(metode);
        k.BilSettlements.Add(settlement);
        k.BilTenders.Add(new BilTender
        {
            Id = Guid.NewGuid(), SettlementId = settlement.Id, PaymentMethodId = metode.Id, Amount = 1_400_000m,
            Status = BillingTenderStatuses.Pending, IdempotencyKey = Guid.NewGuid(), PayloadHash = "uji",
            CorrelationId = Guid.NewGuid(), CausationId = Guid.NewGuid(), AttemptedAt = SebelumBatas, CreateBy = Aktor
        });
        k.SaveChanges();
    }

    private async Task AssertTagihanTetap(Guid chargeId, decimal dana)
    {
        await using var k = _db.Konteks();
        var tagihan = await k.BilMembershipFeeCharges.AsNoTracking().SingleAsync(x => x.Id == chargeId);
        Assert.Equal(BillingMembershipFeeChargeStatuses.PartiallyPaid, tagihan.Status);
        Assert.Equal(dana, tagihan.PaidAmount);
        Assert.Null(tagihan.CancelledAt);
    }

    private async Task AssertRekapPerluRefund(Guid membershipId, decimal dana, DateTimeOffset sekarang)
    {
        await using var k = _db.Konteks();
        var config = new ConfigurationBuilder().Build();
        var jam = new JamTetap(sekarang);
        var rekap = await new PatientMembershipFeeRecapService(
                k, Billing(k, sekarang), new PatientMembershipStatusResolver(k, config, jam), Logger(), config, jam)
            .GetRecapAsync(new PatientMembershipFeeRecapQuery { Flag = "RefundPending" });

        Assert.True(rekap.IsSuccess, rekap.Message);
        var baris = Assert.Single(rekap.Data!.Items);
        Assert.Equal(membershipId, baris.MembershipId);
        Assert.True(baris.IsRefundPending);
        Assert.Equal(dana, baris.RefundPendingAmount);
        Assert.Equal(MembershipStatus.Cancelled, baris.MembershipStatus);
        Assert.Equal(dana, rekap.Data.Totals.TotalRefundPendingAmount);
    }

    // ValidateSettlementTargetAsync bersifat internal: dipanggil Kasir sebelum settlement iuran dibuat.
    private async Task<Exception> BayarSisa(Guid chargeId, decimal nominal, DateTimeOffset sekarang)
    {
        await using var k = _db.Konteks();
        var metode = typeof(BillingMembershipFeeService).GetMethod(
            "ValidateSettlementTargetAsync", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var tugas = (Task)metode.Invoke(Billing(k, sekarang), [chargeId, nominal, CancellationToken.None])!;
        return await Assert.ThrowsAsync<BillingMembershipFeeValidationException>(() => tugas);
    }

    private PatientMembershipService Service(ApplicationDbContext k, DateTimeOffset sekarang)
    {
        var config = new ConfigurationBuilder().Build();
        var jam = new JamTetap(sekarang);
        return new PatientMembershipService(
            k,
            new NumberSeriesAllocator(new PabrikKonteks(_dbNomor)),
            new PatientMembershipStatusResolver(k, config, jam),
            Logger(),
            Billing(k, sekarang),
            config,
            jam);
    }

    private static BillingMembershipFeeService Billing(ApplicationDbContext k, DateTimeOffset sekarang)
    {
        var jam = new JamTetap(sekarang);
        var config = new ConfigurationBuilder().Build();
        return new BillingMembershipFeeService(
            k,
            new BillingNumberSeriesService(k, Options.Create(new BillingInvoiceNumberOptions())),
            new PatientMembershipFeeLinkService(k, new PatientMembershipStatusResolver(k, config, jam), Logger(), jam),
            Logger(),
            jam);
    }

    private static LoggerService Logger() => new(NullLogger<LoggerService>.Instance, new HttpContextAccessor());

    private static DateTimeOffset Wib(int hariDesember, int jam, int menit = 0) =>
        new(2026, 12, hariDesember, jam, menit, 0, TimeSpan.FromHours(7));

    private sealed class PabrikKonteks(TestDatabase db) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => db.CreateContext();
    }

    private sealed class JamTetap(DateTimeOffset sekarang) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => sekarang.ToUniversalTime();
    }
}

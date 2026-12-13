using System.Text.Json;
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
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Enums;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Tests.PatientManagement.Infrastructure;

namespace QuilvianSystemBackend.Tests.PatientManagement;

/// <summary>
/// crm-membership <c>BE-CRM-030</c>: port tagihan iuran menambah kueri rekap, rincian pembayaran, dan
/// <c>HasReversal</c>. Diuji terhadap implementasi Billing sungguhan (<see cref="BillingMembershipFeeService"/>),
/// bukan tiruan port, di basis data SQLite di memori. Data tagihan, settlement, tender, dan alokasi ditulis
/// langsung sebagai keadaan awal; uji tidak memanggil alur bayar Kasir.
/// </summary>
public sealed class MembershipFeeChargePortBillingTests : IDisposable
{
    private static readonly DateTimeOffset Sekarang = new(2026, 12, 4, 9, 0, 0, TimeSpan.FromHours(7));
    private static readonly Guid Aktor = Guid.Parse("44444444-4444-4444-4444-444444444444");

    private readonly DbTagihanSqlite _db = new();
    private readonly Guid _metodeTransfer;
    private readonly Guid _metodeTunai;

    public MembershipFeeChargePortBillingTests()
    {
        _metodeTransfer = TambahMetode("Transfer Mandiri");
        _metodeTunai = TambahMetode("Tunai");
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public void BE_CRM_030_konstanta_status_CRM_sama_dengan_Billing()
    {
        Assert.Equal(BillingMembershipFeeChargeStatuses.Unpaid, MembershipFeeChargeStatusCodes.Unpaid);
        Assert.Equal(BillingMembershipFeeChargeStatuses.PartiallyPaid, MembershipFeeChargeStatusCodes.PartiallyPaid);
        Assert.Equal(BillingMembershipFeeChargeStatuses.Paid, MembershipFeeChargeStatusCodes.Paid);
        Assert.Equal(BillingMembershipFeeChargeStatuses.Cancelled, MembershipFeeChargeStatusCodes.Cancelled);
    }

    [Fact]
    public async Task BE_CRM_030_AC1_dua_tender_satu_dibalik_menghasilkan_dua_baris_dengan_ReversedAt()
    {
        var (_, charge) = TambahMembershipDanTagihan(2_400_000m, 1_000_000m, BillingMembershipFeeChargeStatuses.PartiallyPaid);
        var berhasil = TambahSettlementDanTender(charge, _metodeTransfer, 1_000_000m, BillingTenderStatuses.Succeeded, Wib(1, 10), "KW-0001");
        var dibalik = TambahSettlementDanTender(charge, _metodeTunai, 400_000m, BillingTenderStatuses.Reversed, Wib(2, 11), "KW-0002");
        var alokasiAsal = TambahAlokasi(charge, dibalik.SettlementId, 400_000m, Wib(2, 11), null);
        TambahAlokasi(charge, dibalik.SettlementId, 400_000m, Wib(3, 8), alokasiAsal);
        TambahAlokasi(charge, berhasil.SettlementId, 1_000_000m, Wib(1, 10), null);

        await using var k = _db.Konteks();
        var baris = await Service(k).GetPaymentLinesAsync(charge, CancellationToken.None);

        Assert.Equal(2, baris.Count);
        var b1 = Assert.Single(baris, x => x.TenderId == berhasil.TenderId);
        Assert.Equal(BillingTenderStatuses.Succeeded, b1.Status);
        Assert.Equal(1_000_000m, b1.Amount);
        Assert.Equal("Transfer Mandiri", b1.PaymentMethodName);
        Assert.Equal("KW-0001", b1.KwitansiNumber);
        Assert.Equal(Wib(1, 10), b1.OccurredAt);
        Assert.Null(b1.ReversedAt);

        var b2 = Assert.Single(baris, x => x.TenderId == dibalik.TenderId);
        Assert.Equal(BillingTenderStatuses.Reversed, b2.Status);
        Assert.Equal(Wib(3, 8), b2.ReversedAt);
        // Terbaru lebih dulu, sama dengan GetPaymentsAsync.
        Assert.Equal(dibalik.TenderId, baris[0].TenderId);
    }

    [Fact]
    public async Task BE_CRM_030_AC2_tender_bukan_pembayaran_tidak_dikembalikan()
    {
        var (_, charge) = TambahMembershipDanTagihan(2_400_000m, 0m, BillingMembershipFeeChargeStatuses.Unpaid);
        var diproses = TambahSettlementDanTender(charge, _metodeTransfer, 2_400_000m, BillingTenderStatuses.Pending, Wib(1, 9), null, selesai: false);
        foreach (var status in new[]
        {
            BillingTenderStatuses.Created, BillingTenderStatuses.Failed,
            BillingTenderStatuses.Expired, BillingTenderStatuses.Cancelled
        })
        {
            TambahSettlementDanTender(charge, _metodeTunai, 2_400_000m, status, Wib(1, 8), null, selesai: false);
        }

        await using var k = _db.Konteks();
        var baris = await Service(k).GetPaymentLinesAsync(charge, CancellationToken.None);

        var satu = Assert.Single(baris);
        Assert.Equal(diproses.TenderId, satu.TenderId);
        Assert.Equal(BillingTenderStatuses.Pending, satu.Status);
        // Belum selesai: waktu kejadian = waktu dicoba.
        Assert.Equal(Wib(1, 9), satu.OccurredAt);

        // Kontrol: GetPaymentsAsync (layar Kasir) tetap mengembalikan kelima tender.
        Assert.Equal(5, (await Service(k).GetPaymentsAsync(charge, CancellationToken.None)).Count);
    }

    [Fact]
    public async Task BE_CRM_030_AC3_baris_rincian_tanpa_data_kasir_dan_referensi_penyedia()
    {
        var (_, charge) = TambahMembershipDanTagihan(2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid);
        TambahSettlementDanTender(
            charge, _metodeTransfer, 2_400_000m, BillingTenderStatuses.Succeeded, Wib(1, 10), "KW-0003",
            catatanKasir: "CATATAN-KASIR-RAHASIA", referensiPenyedia: "REF-PENYEDIA-9876543210");

        await using var k = _db.Konteks();
        var baris = Assert.Single(await Service(k).GetPaymentLinesAsync(charge, CancellationToken.None));

        var json = JsonSerializer.Serialize(baris);
        Assert.DoesNotContain("CATATAN-KASIR-RAHASIA", json);
        Assert.DoesNotContain("9876543210", json);
        Assert.DoesNotContain(Aktor.ToString(), json);

        var properti = typeof(MembershipFeePaymentLine).GetProperties().Select(x => x.Name).ToList();
        Assert.Equal(
            ["TenderId", "OccurredAt", "PaymentMethodName", "Amount", "KwitansiNumber", "Status", "ReversedAt"],
            properti);

        // Kontrol: data itu memang ada di tender (layar Kasir), jadi ketiadaannya bukan kebetulan.
        var kasir = Assert.Single(await Service(k).GetPaymentsAsync(charge, CancellationToken.None));
        Assert.Equal("CATATAN-KASIR-RAHASIA", kasir.CashierReferenceNote);
    }

    [Fact]
    public async Task BE_CRM_030_AC4_baris_rekap_sama_dengan_ringkasan_yang_dibaca_kasir()
    {
        var (_, sebagian) = TambahMembershipDanTagihan(2_400_000m, 1_000_000m, BillingMembershipFeeChargeStatuses.PartiallyPaid);
        var (_, lunas) = TambahMembershipDanTagihan(1_200_000m, 1_200_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(2, 14));
        var (_, batal) = TambahMembershipDanTagihan(2_400_000m, 500_000m, BillingMembershipFeeChargeStatuses.Cancelled, batalPada: Wib(3, 9));

        await using var k = _db.Konteks();
        var service = Service(k);
        var rekap = await service.QueryChargeRecapRows().ToListAsync();
        var ringkasan = await service.GetSummariesAsync([sebagian, lunas, batal], CancellationToken.None);

        Assert.Equal(3, rekap.Count);
        foreach (var baris in rekap)
        {
            var r = ringkasan[baris.ChargeId];
            Assert.Equal(r.PaidAmount, baris.PaidAmount);
            Assert.Equal(r.FeeAmount, baris.FeeAmount);
            Assert.Equal(r.Status, baris.Status);
            Assert.Equal(r.ChargeNumber, baris.ChargeNumber);
            Assert.Equal(r.SettledAt, baris.SettledAt);
            Assert.Equal(r.PaymentDueAt, baris.PaymentDueAt);
        }

        // Dana bersih tetap terisi walau tagihan Dibatalkan.
        Assert.Equal(500_000m, rekap.Single(x => x.ChargeId == batal).PaidAmount);
        Assert.Equal(Wib(3, 9), rekap.Single(x => x.ChargeId == batal).CancelledAt);
    }

    [Fact]
    public async Task BE_CRM_030_AC5_HasReversal_hanya_bila_ada_alokasi_pembalik()
    {
        var (_, dibalik) = TambahMembershipDanTagihan(2_400_000m, 0m, BillingMembershipFeeChargeStatuses.Unpaid);
        var s1 = TambahSettlementDanTender(dibalik, _metodeTransfer, 2_400_000m, BillingTenderStatuses.Reversed, Wib(1, 10), "KW-0004");
        var asal = TambahAlokasi(dibalik, s1.SettlementId, 2_400_000m, Wib(1, 10), null);
        TambahAlokasi(dibalik, s1.SettlementId, 2_400_000m, Wib(2, 10), asal);

        // Kontrol negatif: alokasi biasa saja, dan pembalik yang sudah dihapus.
        var (_, biasa) = TambahMembershipDanTagihan(2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(1, 10));
        var s2 = TambahSettlementDanTender(biasa, _metodeTransfer, 2_400_000m, BillingTenderStatuses.Succeeded, Wib(1, 10), "KW-0005");
        TambahAlokasi(biasa, s2.SettlementId, 2_400_000m, Wib(1, 10), null);

        var (_, pembalikDihapus) = TambahMembershipDanTagihan(2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(1, 10));
        var s3 = TambahSettlementDanTender(pembalikDihapus, _metodeTransfer, 2_400_000m, BillingTenderStatuses.Succeeded, Wib(1, 10), "KW-0006");
        var asal3 = TambahAlokasi(pembalikDihapus, s3.SettlementId, 2_400_000m, Wib(1, 10), null);
        TambahAlokasi(pembalikDihapus, s3.SettlementId, 2_400_000m, Wib(2, 10), asal3, dihapus: true);

        var (_, tanpaAlokasi) = TambahMembershipDanTagihan(2_400_000m, 0m, BillingMembershipFeeChargeStatuses.Unpaid);

        await using var k = _db.Konteks();
        var service = Service(k);
        var rekap = (await service.QueryChargeRecapRows().ToListAsync()).ToDictionary(x => x.ChargeId);
        var ringkasan = await service.GetSummariesAsync([dibalik, biasa, pembalikDihapus, tanpaAlokasi], CancellationToken.None);

        Assert.True(rekap[dibalik].HasReversal);
        Assert.True(ringkasan[dibalik].HasReversal);
        foreach (var id in new[] { biasa, pembalikDihapus, tanpaAlokasi })
        {
            Assert.False(rekap[id].HasReversal);
            Assert.False(ringkasan[id].HasReversal);
        }
    }

    [Fact]
    public async Task BE_CRM_030_kueri_rekap_tanpa_tagihan_terhapus_dan_dapat_digabung_dengan_membership()
    {
        var (membershipA, chargeA) = TambahMembershipDanTagihan(2_400_000m, 0m, BillingMembershipFeeChargeStatuses.Unpaid);
        var (_, chargeTerhapus) = TambahMembershipDanTagihan(2_400_000m, 0m, BillingMembershipFeeChargeStatuses.Unpaid, dihapus: true);
        var membershipTanpaTagihan = TambahMembership();

        await using var k = _db.Konteks();
        var port = (IMembershipFeeChargePort)Service(k);

        var semua = await port.QueryChargeRecapRows().Select(x => x.ChargeId).ToListAsync();
        Assert.Contains(chargeA, semua);
        Assert.DoesNotContain(chargeTerhapus, semua);

        // AG-05 kandidat 3: CRM menggabungkan (left join) kueri port dengan membership miliknya dalam satu SQL.
        var gabung = await (
            from m in k.Set<MstPatientMembership>().AsNoTracking()
            join c in port.QueryChargeRecapRows() on m.Id equals c.MembershipId into cs
            from c in cs.DefaultIfEmpty()
            where m.Id == membershipA || m.Id == membershipTanpaTagihan
            select new { m.Id, ChargeId = (Guid?)c.ChargeId, PaidAmount = (decimal?)c.PaidAmount })
            .ToListAsync();

        Assert.Equal(2, gabung.Count);
        Assert.Equal(chargeA, gabung.Single(x => x.Id == membershipA).ChargeId);
        Assert.Null(gabung.Single(x => x.Id == membershipTanpaTagihan).ChargeId);
    }

    [Fact]
    public async Task BE_CRM_030_rincian_tagihan_tidak_dikenal_melempar_KeyNotFound()
    {
        await using var k = _db.Konteks();
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Service(k).GetPaymentLinesAsync(Guid.NewGuid(), CancellationToken.None));
    }

    // --------------------------------------------------------------------------------------------

    private BillingMembershipFeeService Service(ApplicationDbContext k)
    {
        var jam = new JamTetap(Sekarang);
        var logger = new LoggerService(NullLogger<LoggerService>.Instance, new HttpContextAccessor());
        var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        return new BillingMembershipFeeService(
            k,
            new BillingNumberSeriesService(k, Options.Create(new BillingInvoiceNumberOptions())),
            new PatientMembershipFeeLinkService(k, new PatientMembershipStatusResolver(k, config, jam), logger, jam),
            logger,
            jam);
    }

    private static DateTimeOffset Wib(int hariDesember, int jam) => new(2026, 12, hariDesember, jam, 0, 0, TimeSpan.FromHours(7));

    private Guid TambahMetode(string nama)
    {
        var id = Guid.NewGuid();
        using var k = _db.Konteks();
        k.Set<MstPaymentMethod>().Add(new MstPaymentMethod { Id = id, PaymentMethodCode = nama.ToUpperInvariant(), PaymentMethodName = nama });
        k.SaveChanges();
        return id;
    }

    private Guid TambahMembership()
    {
        using var k = _db.Konteks();
        var tier = new MstMembershipTier
        {
            Id = Guid.NewGuid(), TierCode = "GOLD-" + Guid.NewGuid().ToString("N")[..4], TierName = "Gold",
            TierType = MembershipTierType.Gold, PriorityLevel = 2, AnnualFeeAmount = 2_400_000m, IsActive = true
        };
        var pasien = new MstPatient
        {
            Id = Guid.NewGuid(), PatientCode = "P-" + Guid.NewGuid().ToString("N")[..6],
            MedicalRecordNumber = "RM-" + Guid.NewGuid().ToString("N")[..6], FullName = "Pasien Uji", IsActive = true
        };
        var membership = new MstPatientMembership
        {
            Id = Guid.NewGuid(), PatientId = pasien.Id, MembershipTierId = tier.Id,
            MemberNumber = "MBR-UJI-" + Guid.NewGuid().ToString("N")[..8],
            MembershipStatus = MembershipStatus.PendingPayment, RegistrationType = MembershipRegistrationType.New,
            JoinDate = new DateTime(2026, 12, 1), RowVersion = Guid.NewGuid()
        };
        k.Set<MstMembershipTier>().Add(tier);
        k.Set<MstPatient>().Add(pasien);
        k.Set<MstPatientMembership>().Add(membership);
        k.SaveChanges();
        return membership.Id;
    }

    private (Guid MembershipId, Guid ChargeId) TambahMembershipDanTagihan(
        decimal iuran,
        decimal dibayar,
        string status,
        DateTimeOffset? lunasPada = null,
        DateTimeOffset? batalPada = null,
        bool dihapus = false)
    {
        var membershipId = TambahMembership();
        using var k = _db.Konteks();
        var charge = new BilMembershipFeeCharge
        {
            Id = Guid.NewGuid(),
            ChargeNumber = "MFC-UJI-" + Guid.NewGuid().ToString("N")[..6],
            MembershipId = membershipId,
            PatientId = Guid.NewGuid(),
            FeeAmount = iuran,
            PaidAmount = dibayar,
            Status = status,
            PaymentDueAt = Wib(8, 9),
            SettledAt = lunasPada,
            CancelledAt = batalPada,
            IsDelete = dihapus
        };
        k.BilMembershipFeeCharges.Add(charge);
        k.SaveChanges();
        return (membershipId, charge.Id);
    }

    private (Guid SettlementId, Guid TenderId) TambahSettlementDanTender(
        Guid chargeId,
        Guid metode,
        decimal nominal,
        string statusTender,
        DateTimeOffset waktu,
        string? kwitansi,
        bool selesai = true,
        string? catatanKasir = null,
        string? referensiPenyedia = null)
    {
        using var k = _db.Konteks();
        var settlement = new BilSettlement
        {
            Id = Guid.NewGuid(),
            MembershipFeeChargeId = chargeId,
            Purpose = BillingSettlementPurposes.MembershipFee,
            RequestedAmount = nominal,
            Status = BillingSettlementStatuses.Settled,
            IdempotencyKey = Guid.NewGuid(),
            PayloadHash = "uji",
            CorrelationId = Guid.NewGuid(),
            CausationId = Guid.NewGuid(),
            StartedAt = waktu
        };
        var tender = new BilTender
        {
            Id = Guid.NewGuid(),
            SettlementId = settlement.Id,
            PaymentMethodId = metode,
            Amount = nominal,
            Status = statusTender,
            KwitansiNumber = kwitansi,
            CashierReferenceNote = catatanKasir,
            ProviderReference = referensiPenyedia,
            IdempotencyKey = Guid.NewGuid(),
            PayloadHash = "uji",
            CorrelationId = Guid.NewGuid(),
            CausationId = Guid.NewGuid(),
            AttemptedAt = waktu,
            SettledAt = selesai ? waktu : null,
            CreateBy = Aktor
        };
        k.BilSettlements.Add(settlement);
        k.BilTenders.Add(tender);
        k.SaveChanges();
        return (settlement.Id, tender.Id);
    }

    private Guid TambahAlokasi(Guid chargeId, Guid settlementId, decimal nominal, DateTimeOffset waktu, Guid? membalik, bool dihapus = false)
    {
        using var k = _db.Konteks();
        var alokasi = new BilMembershipFeeAllocation
        {
            Id = Guid.NewGuid(),
            MembershipFeeChargeId = chargeId,
            SettlementId = settlementId,
            Amount = nominal,
            AllocatedAt = waktu,
            ReversesAllocationId = membalik,
            IsDelete = dihapus
        };
        k.BilMembershipFeeAllocations.Add(alokasi);
        k.SaveChanges();
        return alokasi.Id;
    }

    private sealed class JamTetap(DateTimeOffset sekarang) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => sekarang.ToUniversalTime();
    }
}

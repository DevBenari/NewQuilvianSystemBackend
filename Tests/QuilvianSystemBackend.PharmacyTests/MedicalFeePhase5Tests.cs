using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// Fase 5 master plan (18 Des 2026): basis bagi hasil eksplisit (MDF-BE-01), jejak dasar harga (MDF-BE-06), dan
/// penelusuran balik dari baris tagihan (MDF-BE-12). Build dan tes NOT RUN saat ditulis; SQLite dalam memori, FK mati.
/// </summary>
public class MedicalFeePhase5Tests : IDisposable
{
    private readonly TestDatabase _database;
    private readonly ApplicationDbContext _db;

    public MedicalFeePhase5Tests()
    {
        _database = TestDatabase.Create();
        _db = _database.CreateContext();
    }

    public void Dispose()
    {
        _db.Dispose();
        _database.Dispose();
    }

    private static readonly DateOnly Hari = new(2027, 1, 15);

    private static MdfSharingRule Aturan(Guid roleId, string? basis = null, string? payerKind = null) => new()
    {
        AgreementId = Guid.NewGuid(),
        RoleId = roleId,
        SharingPercentage = 40m,
        EffectiveStart = new DateOnly(2027, 1, 1),
        PayerKind = payerKind,
        SharingBaseType = basis ?? MdfSharingBaseTypes.BillingGross
    };

    // ── MDF-BE-01: basis eksplisit ─────────────────────────────────────────────────────────

    [Fact]
    public void Aturan_bruto_tagihan_dicocokkan_dan_membawa_basisnya()
    {
        var role = Guid.NewGuid();
        var hasil = new MedicalFeeSharingRuleMatcher().MatchRule(new[] { Aturan(role) }, role, Hari, null, null);

        Assert.Equal(MedicalFeeSharingRuleMatchStatus.Matched, hasil.Status);
        Assert.Equal(MdfSharingBaseTypes.BillingGross, hasil.Rule!.SharingBaseType);
    }

    [Theory]
    [InlineData(MdfSharingBaseTypes.ComponentValue)]
    [InlineData(MdfSharingBaseTypes.ContractBasis)]
    public void Aturan_dengan_basis_yang_belum_didukung_tertahan_bukan_dihitung_dengan_bruto(string basis)
    {
        var role = Guid.NewGuid();
        var hasil = new MedicalFeeSharingRuleMatcher().MatchRule(new[] { Aturan(role, basis) }, role, Hari, null, null);

        Assert.Equal(MedicalFeeSharingRuleMatchStatus.NoRule, hasil.Status);
        Assert.Equal("SHARING_BASE_UNSUPPORTED", hasil.ReasonCode);
    }

    [Fact]
    public void Basis_tidak_dikenal_tidak_dianggap_didukung()
    {
        Assert.True(MdfSharingBaseTypes.IsSupported(MdfSharingBaseTypes.BillingGross));
        Assert.False(MdfSharingBaseTypes.IsSupported(null));
        Assert.False(MdfSharingBaseTypes.IsSupported("billing_gross"));
        Assert.False(MdfSharingBaseTypes.IsSupported("LAINNYA"));
    }

    // ── MDF-BE-04: penjamin tidak diketahui tidak jatuh ke Tunai ───────────────────────────

    [Fact]
    public void Penjamin_tidak_diketahui_tidak_cocok_dengan_aturan_khusus_tunai()
    {
        var role = Guid.NewGuid();
        var hasil = new MedicalFeeSharingRuleMatcher().MatchRule(
            new[] { Aturan(role, payerKind: MdfSharingPayerKinds.Cash) }, role, Hari, null, null, payerKind: null);

        Assert.Equal(MedicalFeeSharingRuleMatchStatus.NoRule, hasil.Status);
    }

    [Fact]
    public void Penjamin_tidak_diketahui_memakai_aturan_semua_penjamin()
    {
        var role = Guid.NewGuid();
        var semua = Aturan(role);
        var tunai = Aturan(role, payerKind: MdfSharingPayerKinds.Cash);
        var hasil = new MedicalFeeSharingRuleMatcher().MatchRule(new[] { tunai, semua }, role, Hari, null, null, payerKind: null);

        Assert.Equal(MedicalFeeSharingRuleMatchStatus.Matched, hasil.Status);
        Assert.Same(semua, hasil.Rule);
    }

    // ── MDF-BE-06: dasar harga dan tanggal bisnis ──────────────────────────────────────────

    private async Task<BilInvoiceItem> SeedItemAsync(bool snapshot, DateTime? businessDate, DateTimeOffset? invoiceDate)
    {
        var invoice = new BilInvoice
        {
            EncounterId = Guid.NewGuid(),
            InvoiceNumber = $"INV-{Guid.NewGuid():N}"[..20],
            ServiceType = "RAWAT_JALAN",
            Status = BillingInvoiceStatuses.Final,
            CurrentCalculationVersion = 1,
            InvoiceDate = invoiceDate,
            InvoiceBusinessDate = businessDate,
            VisitDate = new DateTime(2027, 1, 15)
        };
        _db.Set<BilInvoice>().Add(invoice);
        var item = new BilInvoiceItem
        {
            InvoiceId = invoice.Id,
            SourceDomain = "PROCEDURE",
            SourceDetailId = Guid.NewGuid().ToString(),
            SourceContractVersion = "1.0",
            SourceStatus = "COMPLETED",
            DescriptionSnapshot = "Tindakan uji",
            Quantity = 1,
            UnitPrice = 500_000m
        };
        if (snapshot)
        {
            item.PricingBasis = BillingPricingBases.TariffNormalPrice;
            item.PricingMode = "COMPONENT_BASED";
            item.PricingTariffCode = "TRF-001";
            item.PricingSnapshotVersion = 1;
        }
        _db.Set<BilInvoiceItem>().Add(item);
        await _db.SaveChangesAsync();
        return item;
    }

    [Fact]
    public async Task Dasar_harga_dibaca_dari_snapshot_tanpa_nominal_biaya()
    {
        var item = await SeedItemAsync(true, new DateTime(2027, 1, 16), new DateTimeOffset(2027, 1, 15, 17, 30, 0, TimeSpan.Zero));

        var hasil = await MedicalFeeDetailBasisReader.ReadAsync(_db, new[] { item.Id }, CancellationToken.None);

        var basis = hasil[item.Id];
        Assert.True(basis.HasPricingSnapshot);
        Assert.Equal(BillingPricingBases.TariffNormalPrice, basis.PricingBasis);
        Assert.Equal("COMPONENT_BASED", basis.PricingMode);
        Assert.Equal("TRF-001", basis.PricingTariffCode);
        Assert.Equal(new DateOnly(2027, 1, 16), basis.InvoiceBusinessDate);
        Assert.False(basis.InvoiceBusinessDateIsDerived);
    }

    [Fact]
    public async Task Tagihan_lama_tanpa_snapshot_tidak_dianggap_harga_normal_tarif_dan_tanggal_diturunkan_WIB()
    {
        // 17:30 UTC tanggal 15 = 00:30 WIB tanggal 16.
        var item = await SeedItemAsync(false, null, new DateTimeOffset(2027, 1, 15, 17, 30, 0, TimeSpan.Zero));

        var basis = (await MedicalFeeDetailBasisReader.ReadAsync(_db, new[] { item.Id }, CancellationToken.None))[item.Id];

        Assert.False(basis.HasPricingSnapshot);
        Assert.Null(basis.PricingBasis);
        Assert.Equal(new DateOnly(2027, 1, 16), basis.InvoiceBusinessDate);
        Assert.True(basis.InvoiceBusinessDateIsDerived);
    }

    // ── MDF-BE-12: penelusuran balik ───────────────────────────────────────────────────────

    private async Task<(MdfServiceFee Fee, BilInvoiceItem Item)> SeedHakAsync(Guid payee)
    {
        var item = await SeedItemAsync(true, new DateTime(2027, 1, 15), new DateTimeOffset(2027, 1, 15, 3, 0, 0, TimeSpan.Zero));
        var period = new MdfFeePeriod { PeriodCode = "2027-01", PeriodStart = new DateOnly(2027, 1, 1), PeriodEnd = new DateOnly(2027, 1, 31) };
        _db.MdfFeePeriods.Add(period);
        var fee = new MdfServiceFee
        {
            FeeNumber = $"SF-{Guid.NewGuid():N}"[..20],
            PeriodId = period.Id,
            PayeeReferenceId = payee,
            GrossAmount = 200_000m,
            FinalAmount = 200_000m,
            Status = MdfServiceFeeStatuses.Calculated,
            CalculatedAt = DateTime.UtcNow
        };
        _db.MdfServiceFees.Add(fee);
        _db.MdfServiceFeeDetails.Add(new MdfServiceFeeDetail
        {
            ServiceFeeId = fee.Id,
            SourceDomain = MdfServiceSourceDomains.Procedure,
            SourceDetailId = item.SourceDetailId,
            InvoiceItemId = item.Id,
            RoleId = Guid.NewGuid(),
            BaseAmount = 500_000m,
            SharingPercentage = 40m,
            CalculatedAmount = 200_000m,
            SharingRuleId = Guid.NewGuid(),
            ServiceDate = Hari
        });
        await _db.SaveChangesAsync();
        return (fee, item);
    }

    [Fact]
    public async Task Petugas_melihat_hak_dari_baris_tagihan_dan_dari_invoice()
    {
        var (fee, item) = await SeedHakAsync(Guid.NewGuid());
        var reader = new MedicalFeeSourceTraceReader(_db);
        var petugas = MedicalFeeActorContext.CreateUnrestricted(Guid.NewGuid());

        var dariBaris = await reader.ReadAsync(null, item.Id, petugas, CancellationToken.None);
        var dariInvoice = await reader.ReadAsync(item.InvoiceId, null, petugas, CancellationToken.None);

        Assert.Single(dariBaris.Rights);
        Assert.Equal(fee.Id, dariBaris.Rights[0].ServiceFeeId);
        Assert.Equal(200_000m, dariBaris.Rights[0].CalculatedAmount);
        Assert.Equal(MdfSharingBaseTypes.BillingGross, dariBaris.Rights[0].SharingBaseType);
        Assert.Single(dariInvoice.Rights);
        Assert.False(dariBaris.IsRestrictedView);
    }

    [Fact]
    public async Task Penerima_jasa_hanya_melihat_haknya_sendiri()
    {
        var pemilik = Guid.NewGuid();
        var (_, item) = await SeedHakAsync(pemilik);
        var reader = new MedicalFeeSourceTraceReader(_db);

        var milikSendiri = await reader.ReadAsync(null, item.Id,
            MedicalFeeActorContext.CreateRestricted(Guid.NewGuid(), pemilik, MdfPayeeTypes.Doctor), CancellationToken.None);
        var milikOrang = await reader.ReadAsync(null, item.Id,
            MedicalFeeActorContext.CreateRestricted(Guid.NewGuid(), Guid.NewGuid(), MdfPayeeTypes.Doctor), CancellationToken.None);

        Assert.Single(milikSendiri.Rights);
        Assert.True(milikSendiri.IsRestrictedView);
        Assert.Empty(milikOrang.Rights);
        Assert.Empty(milikOrang.Unresolved);
    }

    [Fact]
    public async Task Hak_yang_sudah_dihapus_tidak_ikut_terlihat()
    {
        var (_, item) = await SeedHakAsync(Guid.NewGuid());
        foreach (var detail in _db.MdfServiceFeeDetails.Where(d => d.InvoiceItemId == item.Id))
        {
            detail.IsDelete = true;
        }
        await _db.SaveChangesAsync();

        var hasil = await new MedicalFeeSourceTraceReader(_db).ReadAsync(
            null, item.Id, MedicalFeeActorContext.CreateUnrestricted(Guid.NewGuid()), CancellationToken.None);

        Assert.Empty(hasil.Rights);
    }

    [Fact]
    public async Task Tanpa_invoice_dan_baris_ditolak()
    {
        await Assert.ThrowsAsync<ArgumentException>(() =>
            new MedicalFeeSourceTraceReader(_db).ReadAsync(null, null, null, CancellationToken.None));
    }
}

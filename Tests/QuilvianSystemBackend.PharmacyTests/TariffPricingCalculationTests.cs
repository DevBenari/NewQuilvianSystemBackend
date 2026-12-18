using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// TAR-BE-09 (Fase 2, 18 Des 2026), bagian yang berlaku untuk perilaku YANG SUDAH ADA: rumus murni <see cref="TariffPricingService"/>
/// (mode LEGACY_PRICE dan UNIT_COST_MARKUP) dikunci supaya perubahan Fase 2 berikutnya tidak diam-diam mengubah tarif lama
/// (gerbang Fase 2: "semua tarif lama tidak berubah"). Tanpa basis data. Build/tes NOT RUN saat ditulis.
/// </summary>
public class TariffPricingCalculationTests
{
    private static readonly Guid ProcedureId = Guid.NewGuid();

    private static UnitCostMappingSnapshot Mapped(decimal amount) =>
        new(TariffPricingMappingStatuses.MappedActive, "ok", "UC-RSMMC-00001", amount);

    // ── Pembulatan ───────────────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("100000", "25", "125000")]
    [InlineData("100000", "0", "100000")]
    [InlineData("100000.01", "0", "100001")]      // selalu ke atas, tidak pernah di bawah nilai matematisnya
    [InlineData("0.01", "0", "1")]
    [InlineData("333", "33.33", "444")]           // 333 + 110,9889 = 443,9889 → 444
    [InlineData("100000", "33.33", "133330")]     // tepat; tidak naik satu rupiah
    [InlineData("999999999999.99", "0", "1000000000000")]
    public void Tarif_minimum_dibulatkan_ke_atas_ke_rupiah_penuh(string unitCost, string percentage, string expected)
    {
        var hasil = TariffPricingService.CalculateMinimumTariff(Dec(unitCost), Dec(percentage));

        Assert.Equal(Dec(expected), hasil);
    }

    [Theory]
    [InlineData("100", "33.33", "33.33")]
    [InlineData("100.01", "33.33", "33.34")]      // 33,3333... → ke atas pada dua desimal
    [InlineData("0", "50", "0")]
    public void Nominal_keuntungan_dibulatkan_ke_atas_pada_dua_desimal(string unitCost, string percentage, string expected)
    {
        Assert.Equal(Dec(expected), TariffPricingService.CalculateProfitAmount(Dec(unitCost), Dec(percentage)));
    }

    [Theory]
    [InlineData("0", true)]
    [InlineData("25", true)]
    [InlineData("33.33", true)]
    [InlineData("99999.99", true)]
    [InlineData("-0.01", false)]
    [InlineData("33.333", false)]                 // lebih dari dua desimal
    [InlineData("100000", false)]                 // melebihi kapasitas kolom numeric(7,2)
    public void Persentase_sah_tidak_negatif_paling_banyak_dua_desimal_dan_muat_di_kolom(string percentage, bool valid)
    {
        Assert.Equal(valid, TariffPricingService.IsValidPercentage(Dec(percentage)));
    }

    // ── Mode LEGACY_PRICE: tarif lama tidak disentuh ─────────────────────────────────────

    [Theory]
    [InlineData(TariffPricingMappingStatuses.NotMapped)]
    [InlineData(TariffPricingMappingStatuses.MappedInactive)]
    [InlineData(TariffPricingMappingStatuses.MappingInvalid)]
    public void Mapping_yang_tidak_aktif_memakai_harga_lama_dan_Unit_Cost_tidak_pernah_ditampilkan_atau_diganti_nol(string status)
    {
        var mapping = new UnitCostMappingSnapshot(status, "pesan", "UC-RSMMC-00001", 100_000m);

        var hasil = TariffPricingService.BuildEvaluation(ProcedureId, mapping, profitPercentage: 25m, proposedPrice: 1m);

        Assert.Equal(TariffPricingSources.LegacyPrice, hasil.PricingSource);
        Assert.Equal(TariffPricingReviewStatuses.LegacyFallback, hasil.ReviewStatus);
        Assert.Null(hasil.UnitCostAmount);
        Assert.Null(hasil.MinimumTariff);
        Assert.False(hasil.IsBelowMinimum);   // harga 1 sah pada tarif lama: tidak ada penolakan
        Assert.False(hasil.IsUnitCostMapped);
    }

    // ── Mode UNIT_COST_MARKUP ────────────────────────────────────────────────────────────

    [Fact]
    public void Harga_tepat_sama_dengan_minimum_lolos()
    {
        var hasil = TariffPricingService.BuildEvaluation(ProcedureId, Mapped(100_000m), 25m, 125_000m);

        Assert.Equal(TariffPricingSources.UnitCostMarkup, hasil.PricingSource);
        Assert.Equal(125_000m, hasil.MinimumTariff);
        Assert.Equal(TariffPricingReviewStatuses.Compliant, hasil.ReviewStatus);
        Assert.False(hasil.IsBelowMinimum);
    }

    [Fact]
    public void Harga_satu_rupiah_di_bawah_minimum_ditandai_di_bawah_minimum()
    {
        var hasil = TariffPricingService.BuildEvaluation(ProcedureId, Mapped(100_000m), 25m, 124_999m);

        Assert.True(hasil.IsBelowMinimum);
        Assert.Equal(TariffPricingReviewStatuses.BelowMinimum, hasil.ReviewStatus);
    }

    [Fact]
    public void Harga_di_atas_minimum_lolos_dan_tidak_diubah_otomatis()
    {
        var hasil = TariffPricingService.BuildEvaluation(ProcedureId, Mapped(100_000m), 25m, 500_000m);

        Assert.Equal(TariffPricingReviewStatuses.Compliant, hasil.ReviewStatus);
        Assert.Equal(500_000m, hasil.ProposedPrice);   // NormalPrice boleh lebih tinggi dari minimum (E-01)
    }

    [Fact]
    public void Persentase_kosong_pada_mapping_aktif_perlu_dilengkapi_tanpa_menghitung_minimum()
    {
        var hasil = TariffPricingService.BuildEvaluation(ProcedureId, Mapped(100_000m), null, 125_000m);

        Assert.Equal(TariffPricingReviewStatuses.PercentageMissing, hasil.ReviewStatus);
        Assert.Null(hasil.MinimumTariff);
    }

    [Fact]
    public void Tanpa_harga_yang_dinilai_status_belum_dievaluasi_tetapi_minimum_tetap_dihitung()
    {
        var hasil = TariffPricingService.BuildEvaluation(ProcedureId, Mapped(100_000m), 25m, null);

        Assert.Equal(TariffPricingReviewStatuses.NotEvaluated, hasil.ReviewStatus);
        Assert.Equal(125_000m, hasil.MinimumTariff);
    }

    private static decimal Dec(string value) => decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
}

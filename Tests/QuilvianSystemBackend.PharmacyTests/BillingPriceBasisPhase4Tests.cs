using System.Text.Json;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// FIN Fase 4 (BIL-BE-01, 02, 03, 06): dasar harga tagihan. Yang diuji: pemilihan tarif tidak menebak bila tarif berbasis
/// komponen terlibat, snapshot harga/komponen dibekukan dan tidak berubah mengikuti master, tanggal bisnis finalisasi WIB, dan
/// pemeriksaan invarian baca-saja. Penulisan item lewat <c>BillingInvoiceService</c> (transaksi serializable PostgreSQL)
/// tidak dijalankan di sini. Build/tes NOT RUN saat ditulis.
/// </summary>
public class BillingPriceBasisPhase4Tests
{
    private static readonly DateTime Waktu = new(2026, 10, 12, 3, 0, 0, DateTimeKind.Utc);
    private static readonly DateTimeOffset At = new(2026, 10, 12, 3, 0, 0, TimeSpan.Zero);

    private static MstTariff Tarif(
        string kode, decimal harga, string mode = MstTariffPricingModes.LegacyPrice,
        Guid? clinicId = null, Guid? classId = null, Guid? procedureId = null, decimal? unitCost = null) => new()
    {
        Id = Guid.NewGuid(),
        TariffCode = kode,
        TariffName = $"Tarif {kode}",
        TariffCategoryId = Guid.NewGuid(),
        ProcedureId = procedureId ?? Guid.NewGuid(),
        ClinicId = clinicId,
        PatientClassId = classId,
        NormalPrice = harga,
        PricingMode = mode,
        UnitCostSnapshotAmount = unitCost,
        PricingCalculatedAt = mode == MstTariffPricingModes.ComponentBased ? Waktu : null,
        EffectiveStartDate = new DateTime(2026, 1, 1),
        EffectiveEndDate = new DateTime(2027, 1, 1),
        DoctorServiceAmount = 5_000m,
        IsActive = true,
        CreateDateTime = Waktu
    };

    private static MstTariffComponent Komponen(Guid tariffId, string kode, decimal nilai, string type = "NOMINAL", int urut = 1, bool aktif = true) => new()
    {
        TariffId = tariffId,
        ComponentCode = kode,
        ComponentName = $"Komponen {kode}",
        ValueType = type,
        InputValue = nilai,
        CalculatedAmount = nilai,
        SortOrder = urut,
        IsActive = aktif
    };

    // ============================================================ BIL-BE-01: pemilihan tarif

    [Fact]
    public void Seri_tarif_legacy_dengan_harga_beda_tetap_diputus_menurut_kode_perilaku_lama()
    {
        var a = Tarif("T-B", 100m);
        var b = Tarif("T-A", 200m);

        var pilihan = MstTariffSelector.SelectKeepingLegacyOrder(new[] { a, b });

        Assert.Equal(MstTariffSelectionStatus.Resolved, pilihan.Status);
        Assert.Equal("T-A", pilihan.Chosen!.TariffCode);
    }

    [Fact]
    public void Seri_yang_memuat_tarif_komponen_ditolak_walau_harganya_sama()
    {
        var legacy = Tarif("T-1", 100_000m);
        var komponen = Tarif("T-2", 100_000m, MstTariffPricingModes.ComponentBased, unitCost: 90_000m);

        var pilihan = MstTariffSelector.SelectKeepingLegacyOrder(new[] { legacy, komponen });
        var penuh = MstTariffSelector.Select(new[] { legacy, komponen }, null, null);

        Assert.Equal(MstTariffSelectionStatus.Ambiguous, pilihan.Status);
        Assert.Null(pilihan.Chosen);
        Assert.Equal(2, pilihan.Tied.Count);
        Assert.Equal(MstTariffSelectionStatus.Ambiguous, penuh.Status);
    }

    [Fact]
    public void Tarif_komponen_yang_lebih_spesifik_menang_dan_tarif_komponen_tunggal_terpilih()
    {
        var umum = Tarif("T-UMUM", 100_000m, MstTariffPricingModes.ComponentBased);
        var klinik = Tarif("T-KLINIK", 120_000m, MstTariffPricingModes.ComponentBased, clinicId: Guid.NewGuid());

        Assert.Equal("T-UMUM", MstTariffSelector.SelectKeepingLegacyOrder(new[] { umum }).Chosen!.TariffCode);
        Assert.Equal("T-KLINIK", MstTariffSelector.SelectKeepingLegacyOrder(new[] { umum, klinik }).Chosen!.TariffCode);
        Assert.Equal(MstTariffSelectionStatus.NotFound, MstTariffSelector.SelectKeepingLegacyOrder(Array.Empty<MstTariff>()).Status);
    }

    [Fact]
    public async Task Penagihan_tindakan_memakai_harga_normal_tarif_komponen_tanpa_menambah_komponen_lagi()
    {
        using var db = TestDatabase.Create();
        await using var k = db.CreateContext();
        var procedureId = Guid.NewGuid();
        var tarif = Tarif("T-KOMP", 111_000m, MstTariffPricingModes.ComponentBased, procedureId: procedureId, unitCost: 100_000m);
        k.Set<MstTariff>().Add(tarif);
        k.Set<MstTariffComponent>().Add(Komponen(tarif.Id, "KOMP-01", 1_000m));
        k.Set<MstTariffComponent>().Add(Komponen(tarif.Id, "KOMP-02", 10_000m, "PERCENTAGE", 2));
        var tindakan = SeedTindakan(k, procedureId, quantity: 2m);
        await k.SaveChangesAsync();

        var hasil = await new BillingSourceTariffResolver(k).ResolveAsync(Permintaan(tindakan), CancellationToken.None);

        Assert.Equal(BillingTariffResolutionKind.Resolved, hasil.Kind);
        Assert.Equal(tarif.Id, hasil.TariffId);
        Assert.Equal(111_000m, hasil.UnitPrice);   // Harga Normal apa adanya: komponen tidak ditambahkan lagi
        Assert.Equal(2m, hasil.Quantity);
    }

    [Fact]
    public async Task Dua_tarif_sama_spesifik_dengan_salah_satu_komponen_ditolak_sebagai_ambigu()
    {
        using var db = TestDatabase.Create();
        await using var k = db.CreateContext();
        var procedureId = Guid.NewGuid();
        k.Set<MstTariff>().Add(Tarif("T-LEGACY", 111_000m, procedureId: procedureId));
        k.Set<MstTariff>().Add(Tarif("T-KOMP", 111_000m, MstTariffPricingModes.ComponentBased, procedureId: procedureId));
        var tindakan = SeedTindakan(k, procedureId);
        await k.SaveChangesAsync();

        var hasil = await new BillingSourceTariffResolver(k).ResolveAsync(Permintaan(tindakan), CancellationToken.None);

        Assert.Equal(BillingTariffResolutionKind.Rejected, hasil.Kind);
        Assert.Equal(BillingBridgeCodes.TariffAmbiguous, hasil.Code);
        Assert.Contains("T-KOMP", hasil.Message);
    }

    [Fact]
    public async Task Dua_tarif_legacy_sama_spesifik_tetap_ditagih_menurut_urutan_kode_seperti_semula()
    {
        using var db = TestDatabase.Create();
        await using var k = db.CreateContext();
        var procedureId = Guid.NewGuid();
        k.Set<MstTariff>().Add(Tarif("T-B", 200_000m, procedureId: procedureId));
        k.Set<MstTariff>().Add(Tarif("T-A", 100_000m, procedureId: procedureId));
        var tindakan = SeedTindakan(k, procedureId);
        await k.SaveChangesAsync();

        var hasil = await new BillingSourceTariffResolver(k).ResolveAsync(Permintaan(tindakan), CancellationToken.None);

        Assert.Equal(BillingTariffResolutionKind.Resolved, hasil.Kind);
        Assert.Equal(100_000m, hasil.UnitPrice);
    }

    [Fact]
    public async Task Tarif_langsung_pada_tindakan_menang_tanpa_pemeriksaan_seri()
    {
        using var db = TestDatabase.Create();
        await using var k = db.CreateContext();
        var procedureId = Guid.NewGuid();
        var komponen = Tarif("T-KOMP", 111_000m, MstTariffPricingModes.ComponentBased, procedureId: procedureId);
        k.Set<MstTariff>().Add(komponen);
        k.Set<MstTariff>().Add(Tarif("T-LEGACY", 90_000m, procedureId: procedureId));
        var tindakan = SeedTindakan(k, procedureId, tariffId: komponen.Id);
        await k.SaveChangesAsync();

        var hasil = await new BillingSourceTariffResolver(k).ResolveAsync(Permintaan(tindakan), CancellationToken.None);

        Assert.Equal(komponen.Id, hasil.TariffId);
        Assert.Equal(111_000m, hasil.UnitPrice);
    }

    // ============================================================ BIL-BE-02: snapshot

    [Fact]
    public void Snapshot_tarif_komponen_membekukan_komponen_aktif_berurutan_dan_unit_cost_saat_dihitung()
    {
        var tarif = Tarif("T-KOMP", 111_000m, MstTariffPricingModes.ComponentBased, unitCost: 100_000m);
        var komponen = new[]
        {
            Komponen(tarif.Id, "KOMP-02", 10_000m, "PERCENTAGE", 2),
            Komponen(tarif.Id, "KOMP-01", 1_000m),
            Komponen(tarif.Id, "KOMP-03", 999m, urut: 3, aktif: false)
        };

        var data = BillingPriceSnapshot.Build(tarif, komponen, 111_000m, At)!;

        Assert.Equal(BillingPricingBases.TariffNormalPrice, data.Basis);
        Assert.Equal(MstTariffPricingModes.ComponentBased, data.Mode);
        Assert.Equal("T-KOMP", data.TariffCode);
        Assert.Equal(100_000m, data.UnitCostAmount);
        Assert.Equal(new DateTime(2026, 1, 1), data.EffectiveStart);

        var item = new BilInvoiceItem { UnitPrice = 111_000m };
        BillingPriceSnapshot.Apply(item, data);
        var respons = BillingPriceSnapshot.ToResponse(item)!;

        Assert.True(respons.IsReadable);
        Assert.Equal(new[] { "KOMP-01", "KOMP-02" }, respons.Components.Select(x => x.ComponentCode).ToArray());
        Assert.Equal(11_000m, respons.ComponentTotal);
        Assert.Equal(111_000m, respons.TariffNormalPrice);
        Assert.Equal(5_000m, respons.DoctorServiceAmount);
        Assert.Equal(1, respons.SnapshotVersion);
    }

    [Fact]
    public void Snapshot_tidak_berubah_walau_master_tarif_dan_komponen_berubah_sesudahnya()
    {
        var tarif = Tarif("T-KOMP", 111_000m, MstTariffPricingModes.ComponentBased, unitCost: 100_000m);
        var komponen = Komponen(tarif.Id, "KOMP-01", 1_000m);
        var item = new BilInvoiceItem { UnitPrice = 111_000m };
        BillingPriceSnapshot.Apply(item, BillingPriceSnapshot.Build(tarif, new[] { komponen }, 111_000m, At));
        var sebelum = item.PricingSnapshot;

        tarif.NormalPrice = 500_000m;
        tarif.UnitCostSnapshotAmount = 400_000m;
        komponen.CalculatedAmount = 77_000m;

        Assert.Equal(sebelum, item.PricingSnapshot);
        Assert.Equal(100_000m, item.PricingUnitCostAmount);
        Assert.Equal(111_000m, BillingPriceSnapshot.ToResponse(item)!.TariffNormalPrice);
    }

    [Fact]
    public void Harga_satuan_berbeda_dari_harga_normal_ditandai_bukan_harga_tarif_tanpa_rincian_komponen()
    {
        var tarif = Tarif("T-KOMP", 111_000m, MstTariffPricingModes.ComponentBased, unitCost: 100_000m);

        var data = BillingPriceSnapshot.Build(tarif, new[] { Komponen(tarif.Id, "KOMP-01", 1_000m) }, 95_000m, At)!;

        Assert.Equal(BillingPricingBases.NonTariffPrice, data.Basis);
        Assert.Null(data.UnitCostAmount);
        var item = new BilInvoiceItem { UnitPrice = 95_000m };
        BillingPriceSnapshot.Apply(item, data);
        var respons = BillingPriceSnapshot.ToResponse(item)!;
        Assert.Empty(respons.Components);
        Assert.Equal(111_000m, respons.TariffNormalPrice);   // pembanding, bukan harga yang ditagih
        Assert.Null(respons.ComponentTotal);
    }

    [Fact]
    public void Tarif_legacy_dibekukan_tanpa_komponen_dan_tanpa_tarif_mengosongkan_snapshot()
    {
        var legacy = Tarif("T-LEGACY", 50_000m);
        var item = new BilInvoiceItem { UnitPrice = 50_000m };

        BillingPriceSnapshot.Apply(item, BillingPriceSnapshot.Build(legacy, null, 50_000m, At));
        Assert.Equal(MstTariffPricingModes.LegacyPrice, item.PricingMode);
        Assert.Empty(BillingPriceSnapshot.ToResponse(item)!.Components);

        BillingPriceSnapshot.Apply(item, BillingPriceSnapshot.Build(null, null, 50_000m, At));
        Assert.Null(item.PricingBasis);
        Assert.Null(item.PricingSnapshot);
        Assert.Null(BillingPriceSnapshot.ToResponse(item));
    }

    [Theory]
    [InlineData(99, "{}")]
    [InlineData(1, "{rusak")]
    [InlineData(1, "")]
    public void Snapshot_berversi_asing_atau_rusak_dilaporkan_tidak_terbaca_bukan_ditebak(int versi, string json)
    {
        var item = new BilInvoiceItem
        {
            PricingBasis = BillingPricingBases.TariffNormalPrice,
            PricingMode = MstTariffPricingModes.ComponentBased,
            PricingTariffCode = "T-KOMP",
            PricingSnapshotVersion = versi,
            PricingSnapshot = json
        };

        var respons = BillingPriceSnapshot.ToResponse(item)!;

        Assert.False(respons.IsReadable);
        Assert.Empty(respons.Components);
        Assert.Equal("T-KOMP", respons.TariffCode);
    }

    [Fact]
    public void Salinan_baris_membawa_snapshot_apa_adanya()
    {
        var tarif = Tarif("T-KOMP", 111_000m, MstTariffPricingModes.ComponentBased, unitCost: 100_000m);
        var asal = new BilInvoiceItem { UnitPrice = 111_000m };
        BillingPriceSnapshot.Apply(asal, BillingPriceSnapshot.Build(tarif, new[] { Komponen(tarif.Id, "KOMP-01", 1_000m) }, 111_000m, At));
        var salinan = new BilInvoiceItem { UnitPrice = 111_000m };

        BillingPriceSnapshot.CopyFrom(salinan, asal);

        Assert.Equal(asal.PricingSnapshot, salinan.PricingSnapshot);
        Assert.Equal(asal.PricingSnapshotAt, salinan.PricingSnapshotAt);
        Assert.Equal(asal.PricingBasis, salinan.PricingBasis);
    }

    [Fact]
    public void Snapshot_hanya_menyimpan_JSON_bervalidasi_dengan_versi_dan_tanpa_data_pasien()
    {
        var tarif = Tarif("T-KOMP", 111_000m, MstTariffPricingModes.ComponentBased, unitCost: 100_000m);
        var data = BillingPriceSnapshot.Build(tarif, new[] { Komponen(tarif.Id, "KOMP-01", 1_000m) }, 111_000m, At)!;

        using var dokumen = JsonDocument.Parse(data.Json);
        var akar = dokumen.RootElement;

        Assert.Equal(1, akar.GetProperty("version").GetInt32());
        Assert.Equal("T-KOMP", akar.GetProperty("tariffCode").GetString());
        Assert.Equal(1, akar.GetProperty("components").GetArrayLength());
        Assert.False(akar.TryGetProperty("patientId", out _));
    }

    // ============================================================ BIL-BE-03: tanggal bisnis WIB

    [Theory]
    [InlineData("2026-12-31T16:59:59Z", "2026-12-31")]   // 23:59:59 WIB
    [InlineData("2026-12-31T17:00:00Z", "2027-01-01")]   // 00:00 WIB, akhir bulan/tahun
    [InlineData("2026-10-31T17:00:00Z", "2026-11-01")]
    [InlineData("2026-10-12T03:00:00Z", "2026-10-12")]
    public void Tanggal_bisnis_mengikuti_kalender_WIB_termasuk_batas_00_00_akhir_bulan(string instan, string diharapkan)
    {
        var hasil = BillingBusinessDate.FromInstant(DateTimeOffset.Parse(instan, null, System.Globalization.DateTimeStyles.AssumeUniversal));

        Assert.Equal(DateTime.Parse(diharapkan), hasil);
    }

    // ============================================================ BIL-BE-06: invarian

    private static BilInvoice Faktur(int versi = 1) => new() { Id = Guid.NewGuid(), Status = BillingInvoiceStatuses.Final, CurrentCalculationVersion = versi };

    private static BilCalculationVersion Versi(Guid invoiceId, int no = 1) => new()
    {
        InvoiceId = invoiceId,
        VersionNo = no,
        GrossAmount = 1_000_000m,
        AdministrationFeeAmount = 50_000m,
        RoomChargeAmount = 100_000m,
        ItemDiscount = 50_000m,
        TotalDiscount = 80_000m,           // promo total 30.000
        TaxAmount = 10_000m,
        ReferredOutpatientAdminCreditAmount = 20_000m,
        RoundingAmount = 500m,
        // tagihan = 1.000.000 + 50.000 + 100.000 - 50.000 + 10.000 = 1.110.000; - promo 30.000 - kredit 20.000 + pembulatan 500 = 1.060.500
        PrimaryAmount = 600_000m,
        ExcessAmount = 40_000m,
        UnresolvedCoverageAmount = 10_000m,
        NonBillableResidualAmount = 5_000m,
        PatientAmount = 405_500m
    };

    private static BilInvoiceItem Baris(decimal qty, decimal harga, Guid? tariffId = null) => new()
    {
        Quantity = qty, UnitPrice = harga, Status = BillingInvoiceItemStatuses.Active, TariffId = tariffId
    };

    [Fact]
    public void Versi_yang_menjumlah_dan_gross_cocok_dengan_baris_dilaporkan_konsisten_lengkap_dengan_basis()
    {
        var faktur = Faktur();
        var laporan = BillingInvoiceInvariants.Evaluate(faktur, Versi(faktur.Id), new[] { Baris(1, 1_000_000m, Guid.NewGuid()) });

        Assert.True(laporan.IsConsistent, string.Join("; ", laporan.Violations.Select(x => x.Message)));
        Assert.Equal(12, laporan.Amounts.Count);
        Assert.Equal("PATIENT_PAY", laporan.Amounts.Single(x => x.Field == "patientAmount").Layer);
        Assert.Equal("REVENUE_GROSS", laporan.Amounts.Single(x => x.Field == "grossAmount").Layer);
        Assert.Equal("UNRESOLVED", laporan.Amounts.Single(x => x.Field == "unresolvedCoverageAmount").Layer);
    }

    [Fact]
    public void Selisih_rekonsiliasi_dilaporkan_apa_adanya_tanpa_diperbaiki()
    {
        var faktur = Faktur();
        var versi = Versi(faktur.Id);
        versi.PatientAmount += 1_000m;

        var laporan = BillingInvoiceInvariants.Evaluate(faktur, versi, new[] { Baris(1, 1_000_000m) });

        Assert.False(laporan.IsConsistent);
        var pelanggaran = Assert.Single(laporan.Violations);
        Assert.Equal(BillingInvoiceInvariants.Reconciliation, pelanggaran.Code);
        Assert.Equal(1_000m, pelanggaran.Difference);
        Assert.Equal(406_500m, versi.PatientAmount);   // tidak diubah
    }

    [Fact]
    public void Jumlah_negatif_dan_diskon_total_lebih_kecil_dari_diskon_baris_dilaporkan()
    {
        var faktur = Faktur();
        var versi = Versi(faktur.Id);
        versi.TotalDiscount = 10_000m;
        versi.UnresolvedCoverageAmount = -1m;

        var kode = BillingInvoiceInvariants.Evaluate(faktur, versi, new[] { Baris(1, 1_000_000m) })
            .Violations.Select(x => x.Code).ToList();

        Assert.Contains(BillingInvoiceInvariants.NonNegative, kode);
        Assert.Contains(BillingInvoiceInvariants.DiscountOrder, kode);
    }

    [Fact]
    public void Gross_versi_berlaku_harus_sama_dengan_jumlah_baris_aktif_dan_baris_batal_tidak_dihitung()
    {
        var faktur = Faktur();
        var batal = Baris(1, 500_000m);
        batal.Status = BillingInvoiceItemStatuses.Voided;

        var cocok = BillingInvoiceInvariants.Evaluate(faktur, Versi(faktur.Id), new[] { Baris(2, 400_000m), Baris(1, 200_000m), batal });
        var beda = BillingInvoiceInvariants.Evaluate(faktur, Versi(faktur.Id), new[] { Baris(1, 900_000m) });

        Assert.True(cocok.IsConsistent);
        Assert.False(beda.IsConsistent);
        Assert.Equal(-100_000m, beda.Violations.Single().Difference);
    }

    [Fact]
    public void Tanpa_versi_kalkulasi_nilai_tidak_diketahui_bukan_dianggap_nol_atau_lolos()
    {
        var laporan = BillingInvoiceInvariants.Evaluate(Faktur(0), null, new[] { Baris(1, 10m) });

        Assert.False(laporan.HasCalculation);
        Assert.False(laporan.IsConsistent);
        Assert.Empty(laporan.Amounts);
    }

    [Fact]
    public void Laporan_menghitung_baris_menurut_jenis_dasar_harga()
    {
        var faktur = Faktur();
        var a = Baris(1, 1m, Guid.NewGuid()); a.PricingBasis = BillingPricingBases.TariffNormalPrice; a.PricingMode = MstTariffPricingModes.ComponentBased;
        var b = Baris(1, 1m, Guid.NewGuid()); b.PricingBasis = BillingPricingBases.NonTariffPrice; b.PricingMode = MstTariffPricingModes.LegacyPrice;
        var c = Baris(1, 1m);

        var laporan = BillingInvoiceInvariants.Evaluate(faktur, null, new[] { a, b, c });

        Assert.Equal(3, laporan.ItemCount);
        Assert.Equal(2, laporan.ItemsWithPricingSnapshot);
        Assert.Equal(1, laporan.ItemsWithoutTariff);
        Assert.Equal(1, laporan.ItemsWithNonTariffPrice);
        Assert.Equal(1, laporan.ItemsComponentBased);
    }

    // ============================================================ bantu

    private static TrxPatientProcedure SeedTindakan(
        QuilvianSystemBackend.Repositories.ApplicationDbContext k, Guid procedureId, decimal quantity = 1m, Guid? tariffId = null)
    {
        var tindakan = new TrxPatientProcedure
        {
            Id = Guid.NewGuid(),
            EncounterId = Guid.NewGuid(),
            PatientId = Guid.NewGuid(),
            DoctorId = Guid.NewGuid(),
            ProcedureId = procedureId,
            TariffId = tariffId,
            ProcedureCodeSnapshot = "P-UJI",
            ProcedureNameSnapshot = "Tindakan uji",
            Quantity = quantity,
            IsBillable = true,
            IsFreeOfCharge = false,
            CreateDateTime = Waktu
        };
        k.Set<TrxPatientProcedure>().Add(tindakan);
        return tindakan;
    }

    private static BillingTariffResolutionRequest Permintaan(TrxPatientProcedure tindakan) =>
        new(BillingBridgeSourceDomains.Procedure, tindakan.Id, null, null, null, null, Waktu);
}

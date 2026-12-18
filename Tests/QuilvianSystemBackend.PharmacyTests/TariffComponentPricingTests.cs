using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Enums;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// TAR-BE-09 (Fase 2, 18 Des 2026): harga tarif berbasis komponen. Bagian murni (pembulatan, validasi, interval) diuji tanpa
/// basis data; bagian layanan memakai SQLite dalam memori. Penguncian serentak (FOR UPDATE / advisory) hanya ada di PostgreSQL
/// dan TIDAK dibuktikan di sini. Build/tes NOT RUN saat ditulis.
/// </summary>
public class TariffComponentPricingTests : IDisposable
{
    private readonly TestDatabase _database = TestDatabase.Create();
    private readonly ApplicationDbContext _db;
    private readonly TariffComponentPricingService _service;
    private readonly Guid _actor = Guid.NewGuid();

    public TariffComponentPricingTests()
    {
        _db = _database.CreateContext();
        _service = CreateService(enabled: true);
    }

    private TariffComponentPricingService CreateService(bool? enabled)
    {
        var settings = enabled.HasValue
            ? new Dictionary<string, string?> { [TariffComponentPricingService.EnabledConfigKey] = enabled.Value ? "true" : "false" }
            : new Dictionary<string, string?>();
        var configuration = new Microsoft.Extensions.Configuration.ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        return new TariffComponentPricingService(_db, new TariffPricingService(_db), configuration);
    }

    public void Dispose()
    {
        _db.Dispose();
        _database.Dispose();
    }

    private static string Unique(int length) => Guid.NewGuid().ToString("N")[..length].ToUpperInvariant();

    private static TariffComponentInput Nominal(string code, decimal value, bool active = true) => new()
    {
        ComponentCode = code, ComponentName = $"Nama {code}", ValueType = "NOMINAL", InputValue = value, IsActive = active
    };

    private static TariffComponentInput Percent(string code, decimal value) => new()
    {
        ComponentCode = code, ComponentName = $"Nama {code}", ValueType = "PERCENTAGE", InputValue = value
    };

    private async Task<Guid> AddProcedureWithUnitCostAsync(decimal unitCost, bool active = true)
    {
        var procedure = new MstProcedure { ProcedureCode = $"P-{Unique(10)}", ProcedureName = $"Tindakan {Unique(6)}" };
        _db.Set<MstProcedure>().Add(procedure);
        _db.Set<MstUnitCostTariff>().Add(new MstUnitCostTariff
        {
            UnitCostTariffCode = $"UC-{Unique(12)}",
            ProcedureId = procedure.Id,
            UnitCostAmount = unitCost,
            IsActive = active
        });
        await _db.SaveChangesAsync();
        return procedure.Id;
    }

    private async Task<MstTariff> AddTariffAsync(
        Guid? procedureId, Guid? categoryId = null, DateTime? start = null, DateTime? end = null,
        bool isActive = true, decimal price = 1_000m, decimal? percentage = null, decimal? doctorService = null,
        bool isPackage = false)
    {
        var tariff = new MstTariff
        {
            TariffCode = $"T-{Unique(12)}",
            TariffName = $"Tarif {Unique(6)}",
            TariffCategoryId = categoryId ?? Guid.NewGuid(),
            ProcedureId = procedureId,
            NormalPrice = price,
            ProfitPercentage = percentage,
            DoctorServiceAmount = doctorService,
            EffectiveStartDate = start,
            EffectiveEndDate = end,
            IsActive = isActive,
            IsPackageTariff = isPackage
        };
        _db.Set<MstTariff>().Add(tariff);
        await _db.SaveChangesAsync();
        return tariff;
    }

    private SaveTariffComponentsRequest Save(params TariffComponentInput[] components)
        => new() { Components = components.ToList() };

    private async Task<TariffComponentException> AssertRejectedAsync(Func<Task> action, string code, int status)
    {
        var ex = await Assert.ThrowsAsync<TariffComponentException>(action);
        Assert.Equal(code, ex.Code);
        Assert.Equal(status, ex.StatusCode);
        return ex;
    }

    // ------------------------------------------------------------------ murni: rumus

    [Theory]
    [InlineData(100_000, 25, 25_000.00)]
    [InlineData(100_001, 10, 10_000.10)]
    [InlineData(333, 33.33, 110.99)]       // 333 x 33,33% = 110,9889 -> naik ke 110,99
    [InlineData(1, 0.01, 0.01)]            // 0,0001 -> naik ke 0,01
    [InlineData(100_000, 0, 0)]
    public void Komponen_persen_dibulatkan_ke_atas_pada_dua_desimal(double unitCost, double percent, double expected)
        => Assert.Equal((decimal)expected, TariffComponentCalculator.CalculateAmount(
            MstTariffComponentValueTypes.Percentage, (decimal)percent, (decimal)unitCost));

    [Fact]
    public void Komponen_nominal_tidak_bergantung_pada_unit_cost()
        => Assert.Equal(12_345.67m, TariffComponentCalculator.CalculateAmount(
            MstTariffComponentValueTypes.Nominal, 12_345.67m, 999_999m));

    [Theory]
    [InlineData(100_000, 25_000, 125_000)]
    [InlineData(100_000, 25_000.01, 125_001)]   // selalu ke atas
    [InlineData(100_000.4, 0, 100_001)]
    public void Harga_dibulatkan_ke_atas_ke_rupiah_penuh(double unitCost, double total, double expected)
        => Assert.Equal((decimal)expected, TariffComponentCalculator.CalculatePrice((decimal)unitCost, (decimal)total));

    // ------------------------------------------------------------------ murni: validasi masukan

    [Fact]
    public void Normalisasi_menjadikan_kode_huruf_besar_dan_urutan_permintaan_sebagai_SortOrder()
    {
        var result = TariffComponentCalculator.Normalize([Nominal(" jasa-a ", 1), Percent("bhp", 5)]);

        Assert.Null(result.Violation);
        Assert.Equal(new[] { "JASA-A", "BHP" }, result.Components.Select(x => x.Code));
        Assert.Equal(new[] { 1, 2 }, result.Components.Select(x => x.SortOrder));
        Assert.All(result.Components, x => Assert.Equal("UNIT_COST", x.CalculationBasis));
    }

    [Fact]
    public void Normalisasi_menolak_daftar_kosong_dan_tanpa_komponen_aktif()
    {
        Assert.NotNull(TariffComponentCalculator.Normalize([]).Violation);
        Assert.NotNull(TariffComponentCalculator.Normalize(null).Violation);
        Assert.NotNull(TariffComponentCalculator.Normalize([Nominal("A", 1, active: false)]).Violation);
    }

    [Fact]
    public void Normalisasi_menolak_lebih_dari_batas_komponen()
    {
        var many = Enumerable.Range(1, TariffComponentCalculator.MaxComponents + 1).Select(i => Nominal($"C{i}", 1)).ToList();
        Assert.NotNull(TariffComponentCalculator.Normalize(many).Violation);
    }

    [Theory]
    [InlineData("", "Nama", "NOMINAL", 1.0, "kode wajib")]
    [InlineData("A B", "Nama", "NOMINAL", 1.0, "kode berspasi")]
    [InlineData("A", "", "NOMINAL", 1.0, "nama wajib")]
    [InlineData("A", "Nama", "RUPIAH", 1.0, "jenis tak dikenal")]
    [InlineData("A", "Nama", "NOMINAL", -1.0, "negatif")]
    [InlineData("A", "Nama", "NOMINAL", 1.005, "tiga desimal")]
    [InlineData("A", "Nama", "PERCENTAGE", 100000.0, "persen melebihi kapasitas")]
    public void Normalisasi_menolak_masukan_tidak_sah(string code, string name, string type, double value, string _)
    {
        var input = new TariffComponentInput
        { ComponentCode = code, ComponentName = name, ValueType = type, InputValue = (decimal)value };

        Assert.NotNull(TariffComponentCalculator.Normalize([input]).Violation);
    }

    [Fact]
    public void Normalisasi_menolak_nilai_kosong_basis_asing_serta_kode_dan_nama_ganda()
    {
        Assert.NotNull(TariffComponentCalculator.Normalize([new TariffComponentInput
        { ComponentCode = "A", ComponentName = "N", ValueType = "NOMINAL", InputValue = null }]).Violation);

        Assert.NotNull(TariffComponentCalculator.Normalize([new TariffComponentInput
        { ComponentCode = "A", ComponentName = "N", ValueType = "PERCENTAGE", InputValue = 1, CalculationBasis = "NORMAL_PRICE" }]).Violation);

        Assert.NotNull(TariffComponentCalculator.Normalize([Nominal("A", 1), Nominal("a", 2)]).Violation);

        var sameName = new TariffComponentInput { ComponentCode = "B", ComponentName = "NAMA A", ValueType = "NOMINAL", InputValue = 1 };
        Assert.NotNull(TariffComponentCalculator.Normalize([Nominal("A", 1), sameName]).Violation);
    }

    // ------------------------------------------------------------------ murni: interval (akhir eksklusif)

    [Theory]
    [InlineData("2026-01-01", "2026-02-01", "2026-02-01", "2026-03-01", false)] // berurutan: akhir eksklusif
    [InlineData("2026-01-01", "2026-02-02", "2026-02-01", "2026-03-01", true)]
    [InlineData(null, null, "2026-02-01", "2026-03-01", true)]                   // terbuka dua sisi
    [InlineData("2026-01-01", null, "2026-02-01", null, true)]
    [InlineData("2026-03-01", null, null, "2026-03-01", false)]                  // berakhir tepat saat yang lain mulai
    public void Interval_efektif_bersifat_setengah_terbuka(string? aStart, string? aEnd, string? bStart, string? bEnd, bool expected)
    {
        static DateTime? D(string? s) => s == null ? null : DateTime.Parse(s);
        Assert.Equal(expected, TariffComponentPricingService.Overlaps(D(aStart), D(aEnd), D(bStart), D(bEnd)));
    }

    // ------------------------------------------------------------------ pratinjau (baca-saja)

    [Fact]
    public async Task Pratinjau_menghitung_rincian_dan_tidak_menyimpan_apa_pun()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var before = await _db.Set<MstTariffComponent>().CountAsync();

        var preview = await _service.PreviewAsync(procedureId, [Percent("JASA", 25), Nominal("ADM", 5_000)]);

        Assert.Null(preview.ViolationCode);
        Assert.Equal(100_000m, preview.UnitCostAmount);
        Assert.Equal(new[] { 25_000m, 5_000m }, preview.Components.Select(x => x.CalculatedAmount));
        Assert.Equal(30_000m, preview.ComponentTotal);
        Assert.Equal(130_000m, preview.ComputedPrice);
        Assert.Equal(before, await _db.Set<MstTariffComponent>().CountAsync());
        Assert.Equal(0, await _db.Set<MstTariff>().CountAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Pratinjau_tanpa_unit_cost_aktif_tidak_mengganti_dengan_nol(bool mapped)
    {
        Guid procedureId;
        if (mapped)
            procedureId = await AddProcedureWithUnitCostAsync(100_000m, active: false);
        else
        {
            var procedure = new MstProcedure { ProcedureCode = $"P-{Unique(10)}", ProcedureName = "Tanpa UC" };
            _db.Set<MstProcedure>().Add(procedure);
            await _db.SaveChangesAsync();
            procedureId = procedure.Id;
        }

        var preview = await _service.PreviewAsync(procedureId, [Nominal("A", 5_000)]);

        Assert.Equal(TariffComponentErrorCodes.UnitCostUnavailable, preview.ViolationCode);
        Assert.Null(preview.UnitCostAmount);
        Assert.Null(preview.ComputedPrice);
    }

    [Fact]
    public async Task Pratinjau_melaporkan_masukan_tidak_sah_sebagai_pelanggaran_bukan_galat()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var preview = await _service.PreviewAsync(procedureId, [Nominal("A", -1)]);
        Assert.Equal(TariffComponentErrorCodes.Invalid, preview.ViolationCode);
        Assert.Null(preview.ComputedPrice);
    }

    // ------------------------------------------------------------------ simpan

    [Fact]
    public async Task Simpan_menetapkan_harga_dari_backend_dan_mengosongkan_persentase()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId, price: 1m, percentage: 20m);

        var detail = await _service.SaveAsync(tariff.Id, Save(Percent("JASA", 25), Nominal("ADM", 5_000)), _actor);

        Assert.Equal("COMPONENT_BASED", detail.PricingMode);
        Assert.Equal(130_000m, detail.NormalPrice);
        Assert.Equal(100_000m, detail.UnitCostSnapshotAmount);
        Assert.Equal(2, detail.Components.Count);

        var row = await _db.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == tariff.Id);
        Assert.Equal(130_000m, row.NormalPrice);
        Assert.Null(row.ProfitPercentage);
        Assert.NotNull(row.PricingCalculatedAt);
        Assert.Equal(TariffPricingReviewStatuses.ComponentCurrent, detail.ReviewStatus);
    }

    [Fact]
    public async Task Simpan_tidak_menerima_hasil_hitung_dari_klien()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId);

        // CalculatedAmount bukan bagian masukan: hanya InputValue yang dibaca.
        Assert.DoesNotContain(typeof(TariffComponentInput).GetProperties(), p => p.Name == "CalculatedAmount");

        var detail = await _service.SaveAsync(tariff.Id, Save(Nominal("A", 7_000)), _actor);
        Assert.Equal(107_000m, detail.NormalPrice);
    }

    [Fact]
    public async Task Simpan_ulang_memperbarui_menurut_kode_menghapus_lunak_yang_hilang_dan_menambah_baru()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId);
        await _service.SaveAsync(tariff.Id, Save(Nominal("A", 1_000), Nominal("B", 2_000)), _actor);
        var idOfA = (await _db.Set<MstTariffComponent>().AsNoTracking().SingleAsync(x => x.TariffId == tariff.Id && x.ComponentCode == "A")).Id;

        var detail = await _service.SaveAsync(tariff.Id, Save(Nominal("A", 4_000), Nominal("C", 500)), _actor);

        Assert.Equal(104_500m, detail.NormalPrice);
        Assert.Equal(new[] { "A", "C" }, detail.Components.Select(x => x.ComponentCode));
        Assert.Equal(idOfA, detail.Components.Single(x => x.ComponentCode == "A").Id); // baris yang sama diperbarui, bukan dibuat ulang
        var b = await _db.Set<MstTariffComponent>().AsNoTracking().SingleAsync(x => x.TariffId == tariff.Id && x.ComponentCode == "B");
        Assert.True(b.IsDelete);
        Assert.False(b.IsActive);
    }

    [Fact]
    public async Task Komponen_nonaktif_tidak_ikut_dijumlahkan()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId);

        var detail = await _service.SaveAsync(tariff.Id, Save(Nominal("A", 1_000), Nominal("B", 9_000, active: false)), _actor);

        Assert.Equal(101_000m, detail.NormalPrice);
        Assert.Equal(1_000m, detail.ComponentTotal);
    }

    [Fact]
    public async Task Simpan_gagal_tanpa_unit_cost_aktif_dan_tidak_mengubah_tarif()
    {
        var procedure = new MstProcedure { ProcedureCode = $"P-{Unique(10)}", ProcedureName = "Tanpa UC" };
        _db.Set<MstProcedure>().Add(procedure);
        await _db.SaveChangesAsync();
        var tariff = await AddTariffAsync(procedure.Id, price: 777m);

        await AssertRejectedAsync(
            () => _service.SaveAsync(tariff.Id, Save(Nominal("A", 1)), _actor),
            TariffComponentErrorCodes.UnitCostUnavailable, 400);

        var row = await _db.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == tariff.Id);
        Assert.Equal("LEGACY_PRICE", row.PricingMode);
        Assert.Equal(777m, row.NormalPrice);
        Assert.Equal(0, await _db.Set<MstTariffComponent>().CountAsync());
    }

    [Fact]
    public async Task Simpan_ditolak_bila_jasa_dokter_melebihi_harga_hasil_hitung()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(1_000m);
        var tariff = await AddTariffAsync(procedureId, doctorService: 5_000m);

        await AssertRejectedAsync(
            () => _service.SaveAsync(tariff.Id, Save(Nominal("A", 100)), _actor),
            TariffComponentErrorCodes.DoctorServiceExceedsPrice, 400);
    }

    [Fact]
    public async Task Jasa_dokter_tidak_dijumlahkan_ke_harga_komponen()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId, doctorService: 40_000m);

        var detail = await _service.SaveAsync(tariff.Id, Save(Nominal("A", 10_000)), _actor);

        Assert.Equal(110_000m, detail.NormalPrice);
        Assert.Equal(40_000m, detail.DoctorServiceAmount);
    }

    [Theory]
    [InlineData("tanpa-tindakan")]
    [InlineData("paket")]
    public async Task Simpan_ditolak_untuk_tarif_yang_tidak_layak(string kind)
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = kind == "paket"
            ? await AddTariffAsync(procedureId, isPackage: true)
            : await AddTariffAsync(null);

        await AssertRejectedAsync(
            () => _service.SaveAsync(tariff.Id, Save(Nominal("A", 1)), _actor),
            TariffComponentErrorCodes.NotEligible, 400);
    }

    [Fact]
    public async Task Simpan_tarif_tidak_ada_menghasilkan_404()
        => await AssertRejectedAsync(
            () => _service.SaveAsync(Guid.NewGuid(), Save(Nominal("A", 1)), _actor),
            TariffComponentErrorCodes.NotFound, 404);

    [Fact]
    public async Task Tarif_yang_sudah_dirujuk_tagihan_tidak_boleh_diubah_komponennya()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId);
        await _service.SaveAsync(tariff.Id, Save(Nominal("A", 1_000)), _actor);

        _db.Set<BilInvoiceItem>().Add(new BilInvoiceItem
        {
            InvoiceId = Guid.NewGuid(),
            SourceDomain = "TEST",
            SourceDetailId = Unique(8),
            SourceContractVersion = "1",
            SourceStatus = "OK",
            CategoryId = tariff.TariffCategoryId,
            TariffId = tariff.Id,
            DescriptionSnapshot = "x",
            Quantity = 1,
            UnitPrice = 101_000m,
            SourcePayloadHash = "h"
        });
        await _db.SaveChangesAsync();

        await AssertRejectedAsync(
            () => _service.SaveAsync(tariff.Id, Save(Nominal("A", 2_000)), _actor),
            TariffComponentErrorCodes.Referenced, 409);
        await AssertRejectedAsync(
            () => _service.RevertToLegacyAsync(tariff.Id, null, _actor),
            TariffComponentErrorCodes.Referenced, 409);

        var row = await _db.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == tariff.Id);
        Assert.Equal(101_000m, row.NormalPrice); // harga lama tidak berubah
        Assert.True((await _service.GetAsync(tariff.Id))!.IsReferencedByTransactions);
    }

    [Fact]
    public async Task Token_versi_basi_ditolak_409()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId);
        var first = await _service.SaveAsync(tariff.Id, Save(Nominal("A", 1_000)), _actor);

        var stale = new SaveTariffComponentsRequest { ExpectedRowVersion = "1", Components = [Nominal("A", 2_000)] };
        await AssertRejectedAsync(() => _service.SaveAsync(tariff.Id, stale, _actor), TariffComponentErrorCodes.Stale, 409);

        var fresh = new SaveTariffComponentsRequest { ExpectedRowVersion = first.RowVersion, Components = [Nominal("A", 2_000)] };
        Assert.Equal(102_000m, (await _service.SaveAsync(tariff.Id, fresh, _actor)).NormalPrice);
    }

    // ------------------------------------------------------------------ saklar pilot (Fase 3)

    [Theory]
    [InlineData(false)]
    [InlineData(null)] // konfigurasi tidak ada = MATI
    public async Task Saklar_mati_menolak_simpan_409_tanpa_mengubah_tarif_tetapi_pratinjau_dan_baca_tetap_jalan(bool? enabled)
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId, price: 555m);
        var off = CreateService(enabled);

        await AssertRejectedAsync(
            () => off.SaveAsync(tariff.Id, Save(Nominal("A", 1_000)), _actor),
            TariffComponentErrorCodes.Disabled, 409);

        var row = await _db.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == tariff.Id);
        Assert.Equal("LEGACY_PRICE", row.PricingMode);
        Assert.Equal(555m, row.NormalPrice);

        var preview = await off.PreviewAsync(procedureId, [Nominal("A", 1_000)]);
        Assert.Null(preview.ViolationCode);
        Assert.Equal(101_000m, preview.ComputedPrice);
        Assert.False(preview.ComponentPricingEnabled);
        Assert.False((await off.GetAsync(tariff.Id))!.ComponentPricingEnabled);
    }

    [Fact]
    public async Task Saklar_mati_tidak_menutup_jalan_kembali_ke_legacy()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId);
        await _service.SaveAsync(tariff.Id, Save(Nominal("A", 5_000)), _actor);

        var detail = await CreateService(enabled: false).RevertToLegacyAsync(tariff.Id, null, _actor);

        Assert.Equal("LEGACY_PRICE", detail.PricingMode);
        Assert.Equal(105_000m, detail.NormalPrice);
    }

    [Fact]
    public async Task Saklar_menyala_dilaporkan_di_pratinjau_dan_detail()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId);

        Assert.True((await _service.PreviewAsync(procedureId, [Nominal("A", 1)])).ComponentPricingEnabled);
        Assert.True((await _service.GetAsync(tariff.Id))!.ComponentPricingEnabled);
    }

    // ------------------------------------------------------------------ tanggal efektif / dimensi

    [Fact]
    public async Task Tarif_aktif_berdimensi_sama_dengan_interval_tumpang_tindih_ditolak()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var category = Guid.NewGuid();
        await AddTariffAsync(procedureId, category, start: new DateTime(2026, 1, 1), end: new DateTime(2026, 7, 1));
        var overlapping = await AddTariffAsync(procedureId, category, start: new DateTime(2026, 6, 1));

        await AssertRejectedAsync(
            () => _service.SaveAsync(overlapping.Id, Save(Nominal("A", 1)), _actor),
            TariffComponentErrorCodes.Overlap, 409);

        var row = await _db.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == overlapping.Id);
        Assert.Equal("LEGACY_PRICE", row.PricingMode); // ditolak sebelum entitas diubah
    }

    [Fact]
    public async Task Tarif_baru_yang_mulai_tepat_saat_tarif_lama_berakhir_tidak_tumpang_tindih()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var category = Guid.NewGuid();
        await AddTariffAsync(procedureId, category, start: new DateTime(2026, 1, 1), end: new DateTime(2026, 7, 1));
        var next = await AddTariffAsync(procedureId, category, start: new DateTime(2026, 7, 1));

        var detail = await _service.SaveAsync(next.Id, Save(Nominal("A", 1_000)), _actor);

        Assert.Equal(101_000m, detail.NormalPrice);
    }

    [Fact]
    public async Task Dimensi_berbeda_atau_tarif_nonaktif_tidak_dianggap_tumpang_tindih()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var category = Guid.NewGuid();
        await AddTariffAsync(procedureId, category);                       // aktif, kategori sama
        await AddTariffAsync(procedureId, Guid.NewGuid());                 // kategori lain
        var inactiveOther = await AddTariffAsync(procedureId, category, isActive: false);

        // Tarif nonaktif tidak diperiksa saat disimpan, dan lawannya aktif-nya pun tidak menghalangi tarif kategori lain.
        Assert.NotNull(await _service.SaveAsync(inactiveOther.Id, Save(Nominal("A", 1)), _actor));

        var otherCategory = await AddTariffAsync(procedureId, Guid.NewGuid());
        Assert.NotNull(await _service.SaveAsync(otherCategory.Id, Save(Nominal("A", 1)), _actor));
    }

    // ------------------------------------------------------------------ kembali ke legacy & DEC-05

    [Fact]
    public async Task Kembali_ke_legacy_menghapus_komponen_dan_mempertahankan_harga()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId);
        await _service.SaveAsync(tariff.Id, Save(Nominal("A", 5_000)), _actor);

        var detail = await _service.RevertToLegacyAsync(tariff.Id, null, _actor);

        Assert.Equal("LEGACY_PRICE", detail.PricingMode);
        Assert.Equal(105_000m, detail.NormalPrice);
        Assert.Empty(detail.Components);
        Assert.Null(detail.UnitCostSnapshotAmount);
    }

    [Fact]
    public async Task Kembali_ke_legacy_pada_tarif_yang_bukan_komponen_ditolak()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId);

        await AssertRejectedAsync(
            () => _service.RevertToLegacyAsync(tariff.Id, null, _actor),
            TariffComponentErrorCodes.NotComponentBased, 409);
    }

    [Fact]
    public async Task Perubahan_unit_cost_hanya_menandai_review_dan_tidak_mengubah_harga()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId);
        await _service.SaveAsync(tariff.Id, Save(Nominal("A", 5_000)), _actor);

        var unitCost = await _db.Set<MstUnitCostTariff>().SingleAsync(x => x.ProcedureId == procedureId);
        unitCost.UnitCostAmount = 150_000m;
        await _db.SaveChangesAsync();

        var detail = (await _service.GetAsync(tariff.Id))!;
        Assert.Equal(TariffPricingReviewStatuses.UnitCostChanged, detail.ReviewStatus);
        Assert.Equal(105_000m, detail.NormalPrice);             // harga tidak berubah otomatis
        Assert.Equal(150_000m, detail.UnitCostAmount);          // Unit Cost terkini ditampilkan terpisah
        Assert.Equal(100_000m, detail.UnitCostSnapshotAmount);  // potret saat harga dihitung

        unitCost.IsActive = false;
        await _db.SaveChangesAsync();
        Assert.Equal(TariffPricingReviewStatuses.UnitCostUnavailable, (await _service.GetAsync(tariff.Id))!.ReviewStatus);
    }

    // ------------------------------------------------------------------ tarif lama tidak berubah

    [Fact]
    public async Task Tarif_lama_tetap_legacy_tanpa_komponen_dan_dinilai_dengan_aturan_markup()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var legacy = await AddTariffAsync(procedureId, price: 90_000m, percentage: 25m);

        var detail = (await _service.GetAsync(legacy.Id))!;
        Assert.Equal("LEGACY_PRICE", detail.PricingMode);
        Assert.Equal(TariffPricingReviewStatuses.NotApplicable, detail.ReviewStatus);
        Assert.Empty(detail.Components);

        var evaluation = await new TariffPricingService(_db).DescribeAsync(legacy);
        Assert.Equal(TariffPricingSources.UnitCostMarkup, evaluation!.PricingSource);
        Assert.Equal(TariffPricingReviewStatuses.BelowMinimum, evaluation.ReviewStatus);
        Assert.Equal(125_000m, evaluation.MinimumTariff);

        var row = await _db.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == legacy.Id);
        Assert.Equal(90_000m, row.NormalPrice);
        Assert.Equal(25m, row.ProfitPercentage);
    }

    [Fact]
    public async Task Tarif_komponen_dinilai_tanpa_aturan_markup()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId);
        await _service.SaveAsync(tariff.Id, Save(Nominal("A", 0)), _actor);   // harga = Unit Cost, tanpa keuntungan

        var entity = await _db.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == tariff.Id);
        var evaluation = await new TariffPricingService(_db).DescribeAsync(entity);

        Assert.Equal(TariffPricingSources.ComponentBased, evaluation!.PricingSource);
        Assert.Null(evaluation.MinimumTariff);
        Assert.False(evaluation.IsBelowMinimum);
        Assert.Null(evaluation.ViolationCode);
        Assert.Equal(TariffPricingReviewStatuses.ComponentCurrent, evaluation.ReviewStatus);
    }

    // ------------------------------------------------------------------ tarif pengganti

    private static CreateTariffSuccessorRequest Successor(DateTime start, string? rowVersion = null)
        => new() { EffectiveStartDate = start, ExpectedRowVersion = rowVersion };

    private static Task<string> NextCode() => Task.FromResult($"T-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}");

    [Fact]
    public async Task Tarif_pengganti_menutup_tarif_lama_menyalin_komponen_dan_menghitung_ulang_dari_unit_cost_terkini()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId, start: new DateTime(2026, 1, 1), end: new DateTime(2026, 12, 31), doctorService: 5_000m);
        await _service.SaveAsync(tariff.Id, Save(Nominal("A", 1_000), Percent("B", 10)), _actor);   // 100.000 + 1.000 + 10.000

        // Tarif lama sudah dirujuk transaksi: justru inilah alasan tarif pengganti dibuat.
        _db.Set<BilInvoiceItem>().Add(new BilInvoiceItem
        {
            InvoiceId = Guid.NewGuid(), SourceDomain = "TEST", SourceDetailId = Unique(8), SourceContractVersion = "1",
            SourceStatus = "OK", CategoryId = tariff.TariffCategoryId, TariffId = tariff.Id, DescriptionSnapshot = "x",
            Quantity = 1, UnitPrice = 111_000m, SourcePayloadHash = "h"
        });
        var unitCost = await _db.Set<MstUnitCostTariff>().SingleAsync(x => x.ProcedureId == procedureId);
        unitCost.UnitCostAmount = 200_000m;
        await _db.SaveChangesAsync();

        var result = await _service.CreateSuccessorAsync(tariff.Id, Successor(new DateTime(2026, 7, 1)), _actor, NextCode);

        var oldRow = await _db.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == tariff.Id);
        var newRow = await _db.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == result.NewTariffId);

        Assert.Equal(new DateTime(2026, 7, 1), oldRow.EffectiveEndDate);
        Assert.Equal(111_000m, oldRow.NormalPrice);                       // harga lama tidak berubah
        Assert.Equal(new DateTime(2026, 7, 1), newRow.EffectiveStartDate);
        Assert.Equal(new DateTime(2026, 12, 31), newRow.EffectiveEndDate);
        Assert.NotEqual(oldRow.TariffCode, newRow.TariffCode);
        Assert.Equal(MstTariffPricingModes.ComponentBased, newRow.PricingMode);
        Assert.Equal(200_000m + 1_000m + 20_000m, newRow.NormalPrice);   // 10% x Unit Cost terkini
        Assert.Equal(200_000m, newRow.UnitCostSnapshotAmount);
        Assert.Equal(5_000m, newRow.DoctorServiceAmount);
        Assert.Equal(tariff.ProcedureId, newRow.ProcedureId);
        Assert.Equal(tariff.TariffCategoryId, newRow.TariffCategoryId);
        Assert.Equal(oldRow.TariffCode, result.PreviousTariffCode);
        Assert.Equal(2, (await _db.Set<MstTariffComponent>().CountAsync(x => x.TariffId == result.NewTariffId && !x.IsDelete)));
        Assert.Equal(2, (await _db.Set<MstTariffComponent>().CountAsync(x => x.TariffId == tariff.Id && !x.IsDelete)));
    }

    [Theory]
    [InlineData("2026-01-01")]   // sama dengan tanggal mulai tarif lama
    [InlineData("2025-12-01")]   // sebelum tanggal mulai tarif lama
    [InlineData("2026-12-31")]   // sama dengan tanggal berakhir tarif lama
    [InlineData("2027-02-01")]   // setelah tanggal berakhir tarif lama
    public async Task Tarif_pengganti_menolak_tanggal_mulai_di_luar_rentang_tarif_lama(string start)
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId, start: new DateTime(2026, 1, 1), end: new DateTime(2026, 12, 31));
        await _service.SaveAsync(tariff.Id, Save(Nominal("A", 1_000)), _actor);

        await AssertRejectedAsync(
            () => _service.CreateSuccessorAsync(tariff.Id, Successor(DateTime.Parse(start)), _actor, NextCode),
            TariffComponentErrorCodes.Invalid, 400);

        Assert.Equal(1, await _db.Set<MstTariff>().CountAsync(x => x.ProcedureId == procedureId));
    }

    [Fact]
    public async Task Tarif_pengganti_pada_tarif_tanpa_tanggal_berakhir_mewarisi_tanpa_batas_akhir()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId, start: new DateTime(2026, 1, 1));
        await _service.SaveAsync(tariff.Id, Save(Nominal("A", 1_000)), _actor);

        var result = await _service.CreateSuccessorAsync(tariff.Id, Successor(new DateTime(2026, 6, 1)), _actor, NextCode);

        var newRow = await _db.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == result.NewTariffId);
        Assert.Null(newRow.EffectiveEndDate);
        Assert.Equal(new DateTime(2026, 6, 1), (await _db.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == tariff.Id)).EffectiveEndDate);
    }

    [Fact]
    public async Task Tarif_pengganti_ditolak_untuk_tarif_legacy_saklar_mati_dan_token_basi()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var legacy = await AddTariffAsync(procedureId, start: new DateTime(2026, 1, 1));
        await AssertRejectedAsync(
            () => _service.CreateSuccessorAsync(legacy.Id, Successor(new DateTime(2026, 6, 1)), _actor, NextCode),
            TariffComponentErrorCodes.NotComponentBased, 409);

        var tariff = await AddTariffAsync(await AddProcedureWithUnitCostAsync(100_000m), start: new DateTime(2026, 1, 1));
        await _service.SaveAsync(tariff.Id, Save(Nominal("A", 1_000)), _actor);

        await AssertRejectedAsync(
            () => CreateService(enabled: false).CreateSuccessorAsync(tariff.Id, Successor(new DateTime(2026, 6, 1)), _actor, NextCode),
            TariffComponentErrorCodes.Disabled, 409);
        await AssertRejectedAsync(
            () => _service.CreateSuccessorAsync(tariff.Id, Successor(new DateTime(2026, 6, 1), "1"), _actor, NextCode),
            TariffComponentErrorCodes.Stale, 409);

        Assert.Null((await _db.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == tariff.Id)).EffectiveEndDate);
    }

    [Fact]
    public async Task Tarif_pengganti_gagal_utuh_bila_unit_cost_tidak_tersedia()
    {
        var procedureId = await AddProcedureWithUnitCostAsync(100_000m);
        var tariff = await AddTariffAsync(procedureId, start: new DateTime(2026, 1, 1), end: new DateTime(2026, 12, 31));
        await _service.SaveAsync(tariff.Id, Save(Nominal("A", 1_000)), _actor);

        var unitCost = await _db.Set<MstUnitCostTariff>().SingleAsync(x => x.ProcedureId == procedureId);
        unitCost.IsActive = false;
        await _db.SaveChangesAsync();

        await Assert.ThrowsAsync<TariffComponentException>(
            () => _service.CreateSuccessorAsync(tariff.Id, Successor(new DateTime(2026, 7, 1)), _actor, NextCode));

        // Seluruhnya dibatalkan: tarif lama tidak ditutup dan tidak ada tarif baru.
        using var verify = _database.CreateContext();
        Assert.Equal(new DateTime(2026, 12, 31), (await verify.Set<MstTariff>().AsNoTracking().SingleAsync(x => x.Id == tariff.Id)).EffectiveEndDate);
        Assert.Equal(1, await verify.Set<MstTariff>().CountAsync(x => x.ProcedureId == procedureId));
    }
}

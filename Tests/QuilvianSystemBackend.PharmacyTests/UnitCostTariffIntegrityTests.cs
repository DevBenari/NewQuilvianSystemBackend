using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// UC-BE-01/02/03/05/06 (Fase 2, 18 Des 2026): konsistensi total Tarif UC, deteksi pembaruan basi (token versi), dan informasi
/// pemakaian oleh tarif. Basis data SQLite dalam memori; FOR UPDATE hanya ada di PostgreSQL sehingga TIDAK dibuktikan di sini
/// (penguncian serentak butuh uji PostgreSQL). Build/tes NOT RUN saat ditulis.
/// </summary>
public class UnitCostTariffIntegrityTests : IDisposable
{
    private readonly TestDatabase _database = TestDatabase.Create();
    private readonly ApplicationDbContext _db;
    private readonly UnitCostTariffService _service;
    private readonly Guid _actor = Guid.NewGuid();

    public UnitCostTariffIntegrityTests()
    {
        _db = _database.CreateContext();
        // NumberSeriesAllocator hanya dipakai saat menambah komponen baru atau membuat Tarif UC baru; uji ini tidak menambah.
        _service = new UnitCostTariffService(_db, null!);
    }

    public void Dispose()
    {
        _db.Dispose();
        _database.Dispose();
    }

    private static string Unique(int length) => Guid.NewGuid().ToString("N")[..length].ToUpperInvariant();

    private async Task<MstProcedure> AddProcedureAsync()
    {
        var procedure = new MstProcedure { ProcedureCode = $"P-{Unique(10)}", ProcedureName = $"Tindakan {Unique(6)}" };
        _db.Set<MstProcedure>().Add(procedure);
        await _db.SaveChangesAsync();
        return procedure;
    }

    /// <param name="storedAmount">Total tersimpan di parent; null = jumlah komponen aktif (konsisten).</param>
    private async Task<MstUnitCostTariff> AddTariffAsync(
        Guid procedureId, (decimal Rate, bool Active)[] components, decimal? storedAmount = null, bool isActive = true)
    {
        var tariff = new MstUnitCostTariff
        {
            UnitCostTariffCode = $"UC-{Unique(12)}",
            ProcedureId = procedureId,
            IsActive = isActive,
            UnitCostAmount = storedAmount ?? components.Where(c => c.Active).Sum(c => c.Rate)
        };
        var index = 0;
        foreach (var (rate, active) in components)
        {
            tariff.Components.Add(new MstUnitCostComponent
            {
                UnitCostComponentCode = $"UCC-{Unique(12)}",
                UnitCostComponentName = $"Komponen {++index}",
                UnitCostComponentRate = rate,
                IsActive = active
            });
        }

        _db.Set<MstUnitCostTariff>().Add(tariff);
        await _db.SaveChangesAsync();
        return tariff;
    }

    private async Task AddTariffRowAsync(Guid procedureId, decimal price, decimal? profitPercentage, bool isActive = true)
    {
        _db.Set<MstTariff>().Add(new MstTariff
        {
            TariffCode = $"T-{Unique(12)}",
            TariffName = $"Tarif {Unique(6)}",
            TariffCategoryId = Guid.NewGuid(),
            ProcedureId = procedureId,
            NormalPrice = price,
            ProfitPercentage = profitPercentage,
            IsActive = isActive
        });
        await _db.SaveChangesAsync();
    }

    private async Task<string> CurrentTokenAsync(Guid tariffId)
    {
        var detail = await _service.GetDetailAsync(tariffId);
        Assert.NotNull(detail);
        return detail!.RowVersion;
    }

    private UpdateUnitCostTariffRequest SameComponentsWithRate(MstUnitCostTariff tariff, decimal newRate, string? expectedRowVersion)
    {
        var first = tariff.Components.OrderBy(c => c.UnitCostComponentName).First();
        return new UpdateUnitCostTariffRequest
        {
            ProcedureId = tariff.ProcedureId,
            ExpectedRowVersion = expectedRowVersion,
            Components =
            [
                new UnitCostTariffComponentRequest
                {
                    Id = first.Id,
                    UnitCostComponentName = first.UnitCostComponentName,
                    UnitCostComponentRate = newRate,
                    IsActive = true
                }
            ]
        };
    }

    // ── Konsistensi (UC-BE-01/02/05) ─────────────────────────────────────────────────────

    [Fact]
    public async Task Total_yang_tidak_sama_dengan_jumlah_komponen_aktif_dilaporkan_dan_data_tidak_diubah()
    {
        var procedure = await AddProcedureAsync();
        var tariff = await AddTariffAsync(procedure.Id, [(70m, true), (30m, false)], storedAmount: 100m);

        var hasil = await _service.FindInconsistenciesAsync();

        var temuan = Assert.Single(hasil, x => x.Id == tariff.Id);
        Assert.Equal("AMOUNT_MISMATCH", temuan.Reason);
        Assert.Equal(100m, temuan.StoredUnitCostAmount);
        Assert.Equal(70m, temuan.ComputedUnitCostAmount);
        Assert.Equal(100m, (await _db.Set<MstUnitCostTariff>().AsNoTracking().SingleAsync(x => x.Id == tariff.Id)).UnitCostAmount);
    }

    [Fact]
    public async Task Tarif_UC_yang_konsisten_tidak_dilaporkan()
    {
        var procedure = await AddProcedureAsync();
        var tariff = await AddTariffAsync(procedure.Id, [(70m, true), (30m, true), (5m, false)]);

        var hasil = await _service.FindInconsistenciesAsync();

        Assert.DoesNotContain(hasil, x => x.Id == tariff.Id);
    }

    [Fact]
    public async Task Tarif_UC_tanpa_komponen_aktif_dilaporkan_bukan_dianggap_nol_yang_sah()
    {
        var procedure = await AddProcedureAsync();
        var tariff = await AddTariffAsync(procedure.Id, [(70m, false)]);

        var hasil = await _service.FindInconsistenciesAsync();

        Assert.Equal("NO_ACTIVE_COMPONENT", Assert.Single(hasil, x => x.Id == tariff.Id).Reason);
    }

    // ── Pembaruan basi (UC-BE-06) ────────────────────────────────────────────────────────

    [Fact]
    public async Task Ubah_dengan_token_versi_yang_basi_ditolak_conflict_dan_tidak_mengubah_apa_pun()
    {
        var procedure = await AddProcedureAsync();
        var tariff = await AddTariffAsync(procedure.Id, [(70m, true), (30m, true)]);
        var tokenLama = await CurrentTokenAsync(tariff.Id);

        // Pengguna A menyimpan lebih dulu.
        var a = await _service.UpdateAsync(tariff.Id, SameComponentsWithRate(tariff, 80m, tokenLama), _actor);
        Assert.Equal(UnitCostTariffOutcome.Success, a.Outcome);

        // Pengguna B masih memegang token lama.
        var b = await _service.UpdateAsync(tariff.Id, SameComponentsWithRate(tariff, 10m, tokenLama), _actor);

        Assert.Equal(UnitCostTariffOutcome.Conflict, b.Outcome);
        await using var cek = _database.CreateContext();
        var tersimpan = await cek.Set<MstUnitCostTariff>().AsNoTracking().Include(x => x.Components).SingleAsync(x => x.Id == tariff.Id);
        Assert.Equal(80m + 30m, tersimpan.UnitCostAmount);
    }

    [Fact]
    public async Task Ubah_dengan_token_terkini_berhasil_dan_menghitung_ulang_total_dari_komponen_aktif()
    {
        var procedure = await AddProcedureAsync();
        var tariff = await AddTariffAsync(procedure.Id, [(70m, true), (30m, true)]);
        var token = await CurrentTokenAsync(tariff.Id);

        var hasil = await _service.UpdateAsync(tariff.Id, SameComponentsWithRate(tariff, 90m, token), _actor);

        Assert.Equal(UnitCostTariffOutcome.Success, hasil.Outcome);
        Assert.Equal(120m, hasil.Entity!.UnitCostAmount);
        Assert.NotEqual(token, await CurrentTokenAsync(tariff.Id));
        Assert.Empty((await _service.FindInconsistenciesAsync()).Where(x => x.Id == tariff.Id));
    }

    [Fact]
    public async Task Ubah_tanpa_token_tetap_diterima_agar_klien_lama_tidak_rusak()
    {
        var procedure = await AddProcedureAsync();
        var tariff = await AddTariffAsync(procedure.Id, [(70m, true), (30m, true)]);

        var hasil = await _service.UpdateAsync(tariff.Id, SameComponentsWithRate(tariff, 90m, expectedRowVersion: null), _actor);

        Assert.Equal(UnitCostTariffOutcome.Success, hasil.Outcome);
    }

    [Fact]
    public async Task Ubah_status_dengan_token_basi_ditolak_conflict()
    {
        var procedure = await AddProcedureAsync();
        var tariff = await AddTariffAsync(procedure.Id, [(70m, true)]);
        var tokenLama = await CurrentTokenAsync(tariff.Id);
        await _service.UpdateStatusAsync(tariff.Id, false, _actor);

        var hasil = await _service.UpdateStatusAsync(tariff.Id, true, _actor, expectedRowVersion: tokenLama);

        Assert.Equal(UnitCostTariffOutcome.Conflict, hasil.Outcome);
        Assert.False((await _database.CreateContext().Set<MstUnitCostTariff>().AsNoTracking().SingleAsync(x => x.Id == tariff.Id)).IsActive);
    }

    // ── Pemakaian oleh tarif (UC-BE-03) ──────────────────────────────────────────────────

    [Fact]
    public async Task Detail_menghitung_tarif_pemakai_dan_yang_perlu_ditinjau_tanpa_mengubah_harga()
    {
        var procedure = await AddProcedureAsync();
        var tariff = await AddTariffAsync(procedure.Id, [(100_000m, true)]);   // minimum 125.000 pada 25%
        await AddTariffRowAsync(procedure.Id, 150_000m, 25m);                  // patuh
        await AddTariffRowAsync(procedure.Id, 120_000m, 25m);                  // di bawah minimum → tinjau
        await AddTariffRowAsync(procedure.Id, 200_000m, null);                 // persentase belum diisi → tinjau
        await AddTariffRowAsync(procedure.Id, 1m, 25m, isActive: false);       // nonaktif: dihitung pemakai, tidak ditinjau

        var detail = await _service.GetDetailAsync(tariff.Id);

        Assert.NotNull(detail);
        Assert.Equal(4, detail!.UsedByTariffCount);
        Assert.Equal(2, detail.NeedsReviewTariffCount);
        Assert.Equal(new[] { 1m, 120_000m, 150_000m, 200_000m },
            _db.Set<MstTariff>().AsNoTracking().Where(t => t.ProcedureId == procedure.Id).Select(t => t.NormalPrice).OrderBy(x => x).ToArray());
    }

    [Fact]
    public async Task Tarif_UC_nonaktif_tidak_menandai_tarif_perlu_ditinjau()
    {
        var procedure = await AddProcedureAsync();
        var tariff = await AddTariffAsync(procedure.Id, [(100_000m, true)], isActive: false);
        await AddTariffRowAsync(procedure.Id, 1m, 25m);

        var detail = await _service.GetDetailAsync(tariff.Id);

        Assert.Equal(1, detail!.UsedByTariffCount);
        Assert.Equal(0, detail.NeedsReviewTariffCount);
    }
}

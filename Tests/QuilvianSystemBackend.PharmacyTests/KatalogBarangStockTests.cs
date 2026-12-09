using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;

namespace QuilvianSystemBackend.Tests.Pharmacy
{
    /// <summary>
    /// Keputusan Katalog Barang 2026-12-03: nomor batch dan kedaluwarsa dicatat per stok. Obat selalu
    /// wajib keduanya; barang medis/umum mengikuti "Dilacak per Batch" dan "Memiliki Kadaluarsa".
    /// </summary>
    public class KatalogBarangStockTests
    {
        private static readonly Guid Actor = Guid.NewGuid();

        private static DrugStockService Service(ApplicationDbContext context)
        {
            var accessor = new AccessorTetap(new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    [new Claim(ClaimTypes.NameIdentifier, Actor.ToString())], "Uji"))
            });
            return new DrugStockService(context, accessor, new LoggerService(NullLogger<LoggerService>.Instance, accessor));
        }

        private static RecordOpeningBalanceRequest Opening(Guid drugId, Guid locationId, string batch, DateOnly? expiry)
            => new()
            {
                Batch = new DrugBatchInput { DrugId = drugId, BatchNumber = batch, ExpiryDate = expiry },
                StorageLocationId = locationId,
                Quantity = 5,
                IdempotencyKey = "uji-" + Guid.NewGuid().ToString("N"),
            };

        private static async Task<Guid> AddItemAsync(ApplicationDbContext context, string categoryCode, bool batchTracked, bool expiryTracked, Guid unitId)
        {
            // Data stok lama untuk barang non-obat di MstDrug (alur stok tahap 2 belum memakai tabel baru).
            var typeCode = categoryCode.StartsWith("LGC-MED") ? "MEDICAL" : "GENERAL";
            var typeId = await context.Set<MstCategoryType>().Where(t => t.CategoryTypeCode == typeCode).Select(t => t.Id).SingleAsync();
            var categoryId = Guid.NewGuid();
            context.Add(new MstDrugCategory
            {
                Id = categoryId, DrugCategoryCode = categoryCode + "-" + categoryId.ToString("N")[..4], DrugCategoryName = categoryCode,
                CategoryTypeId = typeId, IsActive = true, CreateDateTime = DateTime.UtcNow, CreateBy = Actor
            });
            var id = Guid.NewGuid();
            context.Add(new MstDrug
            {
                Id = id, DrugCategoryId = categoryId, DrugCode = "UJI-" + id.ToString("N")[..8], DrugName = "Barang uji",
                BaseUnitMeasurementId = unitId, IsBatchTracked = batchTracked, IsExpiryDateTracked = expiryTracked,
                IsPrescribable = false, IsActive = true, CreateDateTime = DateTime.UtcNow, CreateBy = Actor
            });
            await context.SaveChangesAsync();
            return id;
        }

        [Fact]
        public async Task Obat_tetap_wajib_kedaluwarsa_saat_saldo_awal()
        {
            using var harness = new StockRequestApprovalHarness();
            await harness.SediakanMasterObatAsync();
            await using var context = harness.CreateContext();

            var error = await Assert.ThrowsAsync<DrugStockUnprocessableException>(() =>
                Service(context).RecordOpeningBalanceAsync(Opening(harness.ObatId, harness.GudangId, "B-1", null)));
            Assert.Equal("PHM030", error.Code);
        }

        [Fact]
        public async Task Barang_umum_tanpa_pelacakan_boleh_tanpa_batch_dan_kedaluwarsa()
        {
            using var harness = new StockRequestApprovalHarness();
            await using var context = harness.CreateContext();
            await CategoryTypeSeeder.SeedAsync(context, Actor);
            var itemId = await AddItemAsync(context, "LGC-GEN-ATK", batchTracked: false, expiryTracked: false, harness.SatuanId);

            await Service(context).RecordOpeningBalanceAsync(Opening(itemId, harness.GudangId, "", null));

            var batch = await context.Set<PhmDrugBatch>().SingleAsync(b => b.DrugId == itemId);
            Assert.Equal(DrugStockService.NonBatchNumber, batch.BatchNumber);
            Assert.Null(batch.ExpiryDate);
        }

        [Fact]
        public async Task Barang_medis_dengan_kedaluwarsa_tetap_wajib_tanggal()
        {
            using var harness = new StockRequestApprovalHarness();
            await using var context = harness.CreateContext();
            await CategoryTypeSeeder.SeedAsync(context, Actor);
            var itemId = await AddItemAsync(context, "LGC-MED-BMHP", batchTracked: false, expiryTracked: true, harness.SatuanId);

            var error = await Assert.ThrowsAsync<DrugStockUnprocessableException>(() =>
                Service(context).RecordOpeningBalanceAsync(Opening(itemId, harness.GudangId, "", null)));
            Assert.Equal("PHM030", error.Code);
        }

        [Fact]
        public async Task Tanpa_nomor_batch_tiap_tanggal_kedaluwarsa_jadi_batch_sendiri_tanpa_konflik()
        {
            using var harness = new StockRequestApprovalHarness();
            await using var context = harness.CreateContext();
            await CategoryTypeSeeder.SeedAsync(context, Actor);
            var itemId = await AddItemAsync(context, "LGC-MED-BMHP", batchTracked: false, expiryTracked: true, harness.SatuanId);
            var service = Service(context);

            await service.RecordOpeningBalanceAsync(Opening(itemId, harness.GudangId, "", new DateOnly(2028, 1, 31)));
            await service.RecordOpeningBalanceAsync(Opening(itemId, harness.GudangId, "", new DateOnly(2029, 6, 30)));

            var batches = await context.Set<PhmDrugBatch>().Where(b => b.DrugId == itemId)
                .Select(b => b.BatchNumber).OrderBy(x => x).ToListAsync();
            Assert.Equal(new[] { "NON-BATCH-20280131", "NON-BATCH-20290630" }, batches);
        }

        [Fact]
        public async Task Barang_medis_dilacak_per_batch_wajib_nomor_batch()
        {
            using var harness = new StockRequestApprovalHarness();
            await using var context = harness.CreateContext();
            await CategoryTypeSeeder.SeedAsync(context, Actor);
            var itemId = await AddItemAsync(context, "LGC-MED-INJ", batchTracked: true, expiryTracked: false, harness.SatuanId);

            var error = await Assert.ThrowsAsync<DrugStockUnprocessableException>(() =>
                Service(context).RecordOpeningBalanceAsync(Opening(itemId, harness.GudangId, "", null)));
            Assert.Contains("batch", error.Message);
        }

        private sealed class AccessorTetap(HttpContext context) : IHttpContextAccessor
        {
            public HttpContext? HttpContext { get => context; set { } }
        }
    }
}

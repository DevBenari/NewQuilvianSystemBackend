using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;

namespace QuilvianSystemBackend.Tests.Pharmacy
{
    /// <summary>
    /// Permintaan analis 2026-12-04: obat, barang medis, dan barang umum di tabel terpisah
    /// (MstDrug, MstMedicalItem, MstGeneralItem). Tahap 1: master saja.
    /// </summary>
    public class LogisticItemTests
    {
        private static readonly Guid Actor = Guid.NewGuid();

        private static async Task<(TestDatabase db, Guid unitId)> SetupAsync()
        {
            var db = TestDatabase.Create();
            var unitId = Guid.NewGuid();
            await using var context = db.CreateContext();
            await CategoryTypeSeeder.SeedAsync(context, Actor);
            context.Add(new MstMeasurement
            {
                Id = unitId, MeasurementCode = "PCS", MeasurementName = "Pcs",
                IsForDrug = false, IsActive = true, CreateDateTime = DateTime.UtcNow, CreateBy = Actor
            });
            await context.SaveChangesAsync();
            return (db, unitId);
        }

        private static async Task<Guid> CategoryAsync(TestDatabase db, string code)
        {
            await using var context = db.CreateContext();
            return code.StartsWith("LGC-MED")
                ? await context.Set<MstMedicalItemCategory>().Where(c => c.CategoryCode == code).Select(c => c.Id).SingleAsync()
                : await context.Set<MstGeneralItemCategory>().Where(c => c.CategoryCode == code).Select(c => c.Id).SingleAsync();
        }

        private static SaveLogisticItemRequest Request(Guid categoryId, Guid unitId, Action<SaveLogisticItemRequest>? setup = null)
        {
            var request = new SaveLogisticItemRequest { ItemName = "Kasa Steril", ItemCategoryId = categoryId, BaseUnitMeasurementId = unitId };
            setup?.Invoke(request);
            return request;
        }

        [Fact]
        public async Task Barang_medis_dengan_kategori_medis_valid()
        {
            var (db, unit) = await SetupAsync();
            using var _ = db;
            await using var context = db.CreateContext();
            var service = new LogisticItemService<MstMedicalItem>(context, null!);

            Assert.Null(await service.ValidateAsync(Request(await CategoryAsync(db, "LGC-MED-BMHP"), unit), default));
        }

        [Fact]
        public async Task Barang_medis_menolak_kategori_umum()
        {
            var (db, unit) = await SetupAsync();
            using var _ = db;
            await using var context = db.CreateContext();
            var service = new LogisticItemService<MstMedicalItem>(context, null!);

            var error = await service.ValidateAsync(Request(await CategoryAsync(db, "LGC-GEN-ATK"), unit), default);
            Assert.Contains("Kategori barang medis tidak ditemukan", error);
        }

        [Fact]
        public async Task Barang_umum_menolak_kategori_medis()
        {
            var (db, unit) = await SetupAsync();
            using var _ = db;
            await using var context = db.CreateContext();
            var service = new LogisticItemService<MstGeneralItem>(context, null!);

            var error = await service.ValidateAsync(Request(await CategoryAsync(db, "LGC-MED-APD"), unit), default);
            Assert.Contains("Kategori barang umum tidak ditemukan", error);
        }

        [Fact]
        public async Task Reusable_tanpa_maksimal_penggunaan_ditolak()
        {
            var (db, unit) = await SetupAsync();
            using var _ = db;
            await using var context = db.CreateContext();
            var service = new LogisticItemService<MstMedicalItem>(context, null!);

            var error = await service.ValidateAsync(
                Request(await CategoryAsync(db, "LGC-MED-BMHP"), unit, r => r.ReuseType = "REUSABLE"), default);
            Assert.Contains("Maksimal penggunaan", error);
        }

        [Fact]
        public async Task Satuan_tidak_dikenal_ditolak()
        {
            var (db, _) = await SetupAsync();
            using var __ = db;
            await using var context = db.CreateContext();
            var service = new LogisticItemService<MstGeneralItem>(context, null!);

            var error = await service.ValidateAsync(Request(await CategoryAsync(db, "LGC-GEN-ATK"), Guid.NewGuid()), default);
            Assert.Contains("Satuan dasar", error);
        }

        [Fact]
        public void Apply_menormalkan_isian_medis_dan_mengosongkan_maksimal_untuk_sekali_pakai()
        {
            var entity = new MstMedicalItem();
            LogisticItemService<MstMedicalItem>.Apply(entity, Request(Guid.NewGuid(), Guid.NewGuid(), r =>
            {
                r.ItemName = "  Spuit 3 ml ";
                r.SterilityStatus = "sterile";
                r.ReuseType = "single_use";
                r.MaxUsageCount = 4;
                r.IsBatchTracked = true;
                r.ItemSize = " ";
            }));

            Assert.Equal("Spuit 3 ml", entity.ItemName);
            Assert.Equal("STERILE", entity.SterilityStatus);
            Assert.Equal("SINGLE_USE", entity.ReuseType);
            Assert.Null(entity.MaxUsageCount);
            Assert.True(entity.IsBatchTracked);
            Assert.Null(entity.ItemSize);
        }

        [Fact]
        public async Task Master_kategori_barang_medis_menolak_kode_kembar_dan_terpisah_dari_kategori_umum()
        {
            using var db = TestDatabase.Create();
            await using var context = db.CreateContext();
            var medical = new LogisticItemCategoryService<MstMedicalItemCategory>(context);
            var general = new LogisticItemCategoryService<MstGeneralItemCategory>(context);

            var first = await medical.CreateAsync(new SaveLogisticItemCategoryRequest { CategoryCode = " kbm-diag ", CategoryName = "Alat Diagnostik" }, Actor);
            Assert.Equal(LogisticItemCategoryStatus.Success, first.Status);
            Assert.Equal("KBM-DIAG", first.Item!.CategoryCode);

            var duplicate = await medical.CreateAsync(new SaveLogisticItemCategoryRequest { CategoryCode = "KBM-DIAG", CategoryName = "Lain" }, Actor);
            Assert.Equal(LogisticItemCategoryStatus.DuplicateCode, duplicate.Status);

            // Kode yang sama boleh dipakai di master kategori umum: tabelnya terpisah.
            var other = await general.CreateAsync(new SaveLogisticItemCategoryRequest { CategoryCode = "KBM-DIAG", CategoryName = "Umum" }, Actor);
            Assert.Equal(LogisticItemCategoryStatus.Success, other.Status);

            var off = await medical.UpdateStatusAsync(first.Item.Id, false, Actor);
            Assert.False(off.Item!.IsActive);
            Assert.Empty(await medical.GetOptionsAsync());
        }

        [Fact]
        public async Task Data_tersimpan_di_tabel_masing_masing()
        {
            var (db, unit) = await SetupAsync();
            using var _ = db;
            var medicalCategory = await CategoryAsync(db, "LGC-MED-BMHP");
            var generalCategory = await CategoryAsync(db, "LGC-GEN-ATK");

            await using (var context = db.CreateContext())
            {
                var medical = new MstMedicalItem { ItemCode = "BMD-1", CreateDateTime = DateTime.UtcNow, CreateBy = Actor };
                LogisticItemService<MstMedicalItem>.Apply(medical, Request(medicalCategory, unit));
                var general = new MstGeneralItem { ItemCode = "BUM-1", CreateDateTime = DateTime.UtcNow, CreateBy = Actor };
                LogisticItemService<MstGeneralItem>.Apply(general, Request(generalCategory, unit, r => r.ItemName = "Pulpen"));
                context.AddRange(medical, general);
                await context.SaveChangesAsync();
            }

            await using var check = db.CreateContext();
            Assert.Equal(1, await check.Set<MstMedicalItem>().CountAsync());
            Assert.Equal(1, await check.Set<MstGeneralItem>().CountAsync());
            Assert.Equal(0, await check.Set<MstDrug>().CountAsync());

            var summary = await new LogisticItemService<MstGeneralItem>(check, null!).GetSummaryAsync(null, null);
            Assert.Equal(1, summary.Active);
            var page = await new LogisticItemService<MstMedicalItem>(check, null!).GetPagedAsync("kasa", null, null, 1, 25);
            Assert.Equal("MEDICAL", Assert.Single(page.Items).ItemType);
        }
    }
}

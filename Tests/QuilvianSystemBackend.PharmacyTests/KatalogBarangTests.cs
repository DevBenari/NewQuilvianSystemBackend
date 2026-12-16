using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;

namespace QuilvianSystemBackend.Tests.Pharmacy
{
    /// <summary>
    /// Task ClickUp "Master Barang & Gudang" (2026-12-03): Tipe Kategori logistik, profil obat
    /// (Kelayakan Peracikan, Penggunaan Obat), dan spesifikasi Barang Medis/Umum.
    /// </summary>
    public class KatalogBarangTests
    {
        private static CreateDrugRequest Request(Action<CreateDrugRequest>? setup = null)
        {
            var request = new CreateDrugRequest { DrugCategoryId = Guid.NewGuid(), DrugName = "Kasa Steril" };
            setup?.Invoke(request);
            return request;
        }

        [Fact]
        public void Profil_kosong_valid()
            => Assert.Null(DrugItemProfile.Validate(Request()));

        [Theory]
        [InlineData("ALLOWED")]
        [InlineData("not_allowed")]
        [InlineData("CONDITIONAL")]
        [InlineData("UNVERIFIED")]
        public void Kelayakan_peracikan_yang_dikenal_valid(string value)
            => Assert.Null(DrugItemProfile.Validate(Request(r => r.CompoundingEligibility = value)));

        [Fact]
        public void Kelayakan_peracikan_asing_ditolak()
            => Assert.Contains("Kelayakan Peracikan", DrugItemProfile.Validate(Request(r => r.CompoundingEligibility = "XX")));

        [Fact]
        public void Penggunaan_obat_asing_ditolak()
            => Assert.Contains("Penggunaan Obat", DrugItemProfile.Validate(Request(r => r.UsageType = "TRIPLE")));

        [Fact]
        public void Reusable_tanpa_maksimal_penggunaan_ditolak()
            => Assert.Contains("Maksimal penggunaan", DrugItemProfile.Validate(Request(r => r.ReuseType = "REUSABLE")));

        [Fact]
        public void Reusable_dengan_maksimal_penggunaan_valid()
            => Assert.Null(DrugItemProfile.Validate(Request(r => { r.ReuseType = "REUSABLE"; r.MaxUsageCount = 3; })));

        [Fact]
        public void Status_sterilisasi_asing_ditolak()
            => Assert.Contains("Sterilisasi", DrugItemProfile.Validate(Request(r => r.SterilityStatus = "SEMI")));

        [Theory]
        [InlineData("ALLOWED", true)]
        [InlineData("CONDITIONAL", true)]
        [InlineData("NOT_ALLOWED", false)]
        [InlineData("UNVERIFIED", false)]
        public void Kelayakan_peracikan_menyinkronkan_kolom_lama(string value, bool expected)
        {
            var entity = new MstDrug { IsCompoundIngredientAllowed = !expected };
            DrugItemProfile.Apply(entity, Request(r => r.CompoundingEligibility = value));
            Assert.Equal(expected, entity.IsCompoundIngredientAllowed);
        }

        [Fact]
        public void Kelayakan_kosong_tidak_mengubah_kolom_lama()
        {
            var entity = new MstDrug { IsCompoundIngredientAllowed = true };
            DrugItemProfile.Apply(entity, Request());
            Assert.True(entity.IsCompoundIngredientAllowed);
            Assert.Null(entity.CompoundingEligibility);
        }

        [Fact]
        public void Isian_bersyarat_dikosongkan_bila_syarat_tidak_terpenuhi()
        {
            var entity = new MstDrug();
            DrugItemProfile.Apply(entity, Request(r =>
            {
                r.UsageType = "SINGLE_DOSE";
                r.RepeatedUseProvision = "tidak boleh tersimpan";
                r.ReuseType = "SINGLE_USE";
                r.MaxUsageCount = 5;
            }));

            Assert.Null(entity.RepeatedUseProvision);
            Assert.Null(entity.MaxUsageCount);
        }

        [Fact]
        public void Nilai_dinormalkan_ke_huruf_besar_dan_teks_dirapikan()
        {
            var entity = new MstDrug();
            DrugItemProfile.Apply(entity, Request(r =>
            {
                r.SterilityStatus = " sterile ";
                r.UsageType = "multiple_dose";
                r.RepeatedUseProvision = "  tutup rapat  ";
                r.ItemSize = "  ";
            }));

            Assert.Equal("STERILE", entity.SterilityStatus);
            Assert.Equal("MULTIPLE_DOSE", entity.UsageType);
            Assert.Equal("tutup rapat", entity.RepeatedUseProvision);
            Assert.Null(entity.ItemSize);
        }

        [Fact]
        public void Satuan_dispense_dan_dosis_kosong_mengikuti_satuan_dasar()
        {
            var baseUnit = Guid.NewGuid();
            var request = Request(r => r.BaseUnitMeasurementId = baseUnit);
            DrugItemProfile.DefaultUnitsFromBase(request);
            Assert.Equal(baseUnit, request.DispenseUnitMeasurementId);
            Assert.Equal(baseUnit, request.DefaultDoseUnitMeasurementId);
        }

        [Fact]
        public void Satuan_dispense_yang_sudah_diisi_tidak_ditimpa()
        {
            var dispense = Guid.NewGuid();
            var request = Request(r => { r.BaseUnitMeasurementId = Guid.NewGuid(); r.DispenseUnitMeasurementId = dispense; });
            DrugItemProfile.DefaultUnitsFromBase(request);
            Assert.Equal(dispense, request.DispenseUnitMeasurementId);
        }

        [Fact]
        public async Task Seeder_mengisi_tiga_tipe_dan_kategori_barang_di_tabel_sendiri_secara_idempoten()
        {
            using var database = TestDatabase.Create();
            var actor = Guid.NewGuid();

            await using (var context = database.CreateContext())
            {
                await CategoryTypeSeeder.SeedAsync(context, actor);
                await CategoryTypeSeeder.SeedAsync(context, actor);
            }

            await using var check = database.CreateContext();
            var types = await check.Set<MstCategoryType>().Select(x => x.CategoryTypeCode).OrderBy(x => x).ToListAsync();
            Assert.Equal(new[] { "DRUG", "GENERAL", "MEDICAL" }, types);

            // Sejak 2026-12-04 kategori barang medis/umum di tabel sendiri; kategori obat tidak diisi.
            Assert.Equal(0, await check.Set<MstDrugCategory>().CountAsync());
            Assert.Equal(4, await check.Set<MstMedicalItemCategory>().CountAsync());
            Assert.Equal(12, await check.Set<MstGeneralItemCategory>().CountAsync());
        }

        [Fact]
        public async Task Master_obat_menolak_kategori_barang_umum_dan_satuan_bukan_obat()
        {
            using var database = TestDatabase.Create();
            var actor = Guid.NewGuid();
            var pcs = new MstMeasurement
            {
                Id = Guid.NewGuid(), MeasurementCode = "PCS", MeasurementName = "Pcs",
                IsForDrug = false, IsActive = true, CreateDateTime = DateTime.UtcNow, CreateBy = actor
            };
            var drugCategory = new MstDrugCategory
            {
                Id = Guid.NewGuid(), DrugCategoryCode = "DGC-UJI", DrugCategoryName = "Obat Uji",
                IsActive = true, CreateDateTime = DateTime.UtcNow, CreateBy = actor
            };

            await using (var context = database.CreateContext())
            {
                await CategoryTypeSeeder.SeedAsync(context, actor);
                context.Add(pcs);
                context.Add(drugCategory);
                await context.SaveChangesAsync();
            }

            await using var check = database.CreateContext();
            // Kategori obat yang (keliru) diberi tipe Umum tetap ditolak master obat.
            var generalTypeId = await check.Set<MstCategoryType>().Where(x => x.CategoryTypeCode == "GENERAL").Select(x => x.Id).SingleAsync();
            var generalCategoryId = Guid.NewGuid();
            check.Add(new MstDrugCategory
            {
                Id = generalCategoryId, DrugCategoryCode = "DGC-UMUM", DrugCategoryName = "Umum", CategoryTypeId = generalTypeId,
                IsActive = true, CreateDateTime = DateTime.UtcNow, CreateBy = actor
            });
            await check.SaveChangesAsync();
            var service = new DrugRegistrationService(check, null!);

            var generalRequest = Request(r =>
            {
                r.DrugCategoryId = generalCategoryId;
                r.DrugName = "Pulpen";
                r.BaseUnitMeasurementId = pcs.Id;
                r.IsNeedPrescription = true;
                r.IsBatchTracked = false;
            });
            var general = await service.ValidateRequestAsync(null, generalRequest);
            // Barang umum punya tabel sendiri (MstGeneralItem); master obat menolaknya.
            Assert.False(general.IsValid);
            Assert.Contains("Barang Umum", general.ErrorMessage);

            // Kategori lama tanpa tipe = kategori obat: satuan wajib bertanda untuk obat.
            var drugRequest = Request(r =>
            {
                r.DrugCategoryId = drugCategory.Id;
                r.DrugName = "Obat";
                r.BaseUnitMeasurementId = pcs.Id;
                r.IsBatchTracked = false;
                r.IsExpiryDateTracked = false;
            });
            var drug = await service.ValidateRequestAsync(null, drugRequest);
            // Obat selalu dilacak per batch dan kadaluarsa (kartu stok, FEFO).
            Assert.True(drugRequest.IsBatchTracked);
            Assert.True(drugRequest.IsExpiryDateTracked);
            Assert.False(drug.IsValid);
            Assert.Contains("Measurement", drug.ErrorMessage);
        }

        [Fact]
        public async Task Master_tipe_kategori_menolak_kode_kembar()
        {
            using var database = TestDatabase.Create();
            await using var context = database.CreateContext();
            var service = new CategoryTypeService(context);

            var first = await service.CreateAsync(new CreateCategoryTypeRequest { CategoryTypeCode = "drug", CategoryTypeName = "Kategori Obat" }, Guid.NewGuid());
            Assert.Equal(CategoryTypeStatus.Success, first.Status);
            Assert.Equal("DRUG", first.Entity!.CategoryTypeCode);

            var duplicate = await service.CreateAsync(new CreateCategoryTypeRequest { CategoryTypeCode = "DRUG", CategoryTypeName = "Lain" }, Guid.NewGuid());
            Assert.Equal(CategoryTypeStatus.DuplicateCode, duplicate.Status);
        }
    }
}

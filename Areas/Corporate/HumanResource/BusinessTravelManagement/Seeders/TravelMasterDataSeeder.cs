using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.TravelAndExpense.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Seeders
{
    /// <summary>
    /// Data awal master perjalanan dinas dan klaim non-trip (PLAN-REPAIR-048 M1). Tanpa data ini SPPD, tarif uang harian,
    /// dan klaim tidak dapat disimpan, dan belum ada layar untuk mengisinya.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Isi mengikuti keputusan yang sudah disetujui: tiga zona (<c>HRD-DEC-190</c>), uang muka paling banyak 80%
    /// (<c>HRD-DEC-189</c>), settlement paling lambat 7 hari (<c>HRD-DEC-191</c>), dan biaya darurat tanpa nota
    /// (<c>HRD-DEC-192</c>). Tarif uang harian tidak diisi di sini karena ditetapkan rumah sakit lewat layar Matriks Tarif.
    /// </para>
    /// <para>
    /// <b>Idempoten.</b> Setiap baris dicari menurut kodenya, termasuk yang sudah dihapus. Baris yang sudah ada tidak
    /// ditimpa, sehingga perubahan atau penghapusan oleh admin bertahan saat aplikasi start ulang.
    /// </para>
    /// </remarks>
    public static class TravelMasterDataSeeder
    {
        public const string GeneralTravelTypeCode = "TRV-UMUM";
        public const string DefaultPolicyCode = "TRV-KEBIJAKAN-01";
        public const string PerDiemCategoryCode = "TRV-HARIAN";
        public const string OtherCategoryCode = "TRV-LAIN";

        private static readonly Guid TravelTypeId = Guid.Parse("5b1d7e30-0048-4c2a-9f10-7a3e2d4c0001");
        private static readonly Guid PolicyId = Guid.Parse("5b1d7e30-0048-4c2a-9f10-7a3e2d4c0002");

        public static async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(TravelMasterDataSeeder));
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            if (!(configuration.GetValue<bool?>("SeedDefaultData:Enabled") ?? true))
            {
                logger.LogInformation("Seeder master Perjalanan Dinas dilewati karena SeedDefaultData dimatikan.");
                return;
            }

            var added = await SeedAsync(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(), cancellationToken);
            logger.LogInformation("Seeder master Perjalanan Dinas: {Count} baris ditambahkan.", added);
        }

        public static async Task<int> SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var added = 0;

            var travelType = await dbContext.MstTravelTypes.IgnoreQueryFilters()
                .FirstOrDefaultAsync(x => x.TravelTypeCode == GeneralTravelTypeCode, cancellationToken);
            if (travelType == null)
            {
                travelType = new MstTravelType
                {
                    Id = TravelTypeId,
                    TravelTypeCode = GeneralTravelTypeCode,
                    TravelTypeName = "Perjalanan Dinas Umum",
                    TravelScope = "All",
                    Description = "Jenis bawaan untuk rapat, pelatihan, pendampingan pasien rujukan, dan kunjungan kerja.",
                    SortOrder = 1,
                    CreateDateTime = now
                };
                dbContext.MstTravelTypes.Add(travelType);
                added++;
            }

            if (!await dbContext.MstTravelPolicies.IgnoreQueryFilters().AnyAsync(x => x.TravelPolicyCode == DefaultPolicyCode, cancellationToken))
            {
                dbContext.MstTravelPolicies.Add(new MstTravelPolicy
                {
                    Id = PolicyId,
                    TravelTypeId = travelType.Id,
                    TravelPolicyCode = DefaultPolicyCode,
                    TravelPolicyName = "Kebijakan Perjalanan Dinas RS",
                    MaximumAdvancePercentage = 80m,
                    SettlementDueDays = 7,
                    IsDefault = true,
                    SortOrder = 1,
                    Description = "Uang muka paling banyak 80% dari anggaran disetujui; settlement paling lambat 7 hari sesudah pulang.",
                    CreateDateTime = now
                });
                added++;
            }

            var zones = new (string Code, string Name, string Type, bool Domestic, string Note)[]
            {
                ("ZONA1", "Zona 1 - Lokal / Dalam Provinsi", "Local", true, "Perjalanan dinas antar-kota dalam provinsi yang sama"),
                ("ZONA2", "Zona 2 - Luar Provinsi / Nasional", "Domestic", true, "Perjalanan dinas antar-provinsi di wilayah Indonesia"),
                ("ZONA3", "Zona 3 - Internasional", "International", false, "Perjalanan dinas rujukan atau konferensi medis internasional")
            };
            var zoneCodes = await dbContext.MstTravelDestinationZones.IgnoreQueryFilters().Select(x => x.DestinationZoneCode).ToListAsync(cancellationToken);
            for (var i = 0; i < zones.Length; i++)
            {
                var zone = zones[i];
                if (zoneCodes.Contains(zone.Code, StringComparer.OrdinalIgnoreCase)) continue;
                dbContext.MstTravelDestinationZones.Add(new MstTravelDestinationZone
                {
                    DestinationZoneCode = zone.Code,
                    DestinationZoneName = zone.Name,
                    ZoneType = zone.Type,
                    IsDomestic = zone.Domestic,
                    RequiresSpecialApproval = !zone.Domestic,
                    SortOrder = i + 1,
                    Description = zone.Note,
                    CreateDateTime = now
                });
                added++;
            }

            var travelCategories = new (string Code, string Name, string Type, string Unit, bool WithoutReceipt)[]
            {
                (PerDiemCategoryCode, "Uang Harian", "PerDiem", "PerDay", true),
                ("TRV-TRANSPORT", "Transportasi", "Transportation", "Actual", false),
                ("TRV-HOTEL", "Penginapan", "Accommodation", "Actual", false),
                (OtherCategoryCode, "Biaya Lain", "Other", "Actual", true)
            };
            var travelCategoryCodes = await dbContext.MstTravelExpenseCategories.IgnoreQueryFilters().Select(x => x.TravelExpenseCategoryCode).ToListAsync(cancellationToken);
            for (var i = 0; i < travelCategories.Length; i++)
            {
                var category = travelCategories[i];
                if (travelCategoryCodes.Contains(category.Code, StringComparer.OrdinalIgnoreCase)) continue;
                dbContext.MstTravelExpenseCategories.Add(new MstTravelExpenseCategory
                {
                    TravelExpenseCategoryCode = category.Code,
                    TravelExpenseCategoryName = category.Name,
                    ExpenseType = category.Type,
                    UnitType = category.Unit,
                    RequiresReceipt = !category.WithoutReceipt,
                    AllowWithoutReceipt = category.WithoutReceipt,
                    SortOrder = i + 1,
                    CreateDateTime = now
                });
                added++;
            }

            var claimCategories = new (string Code, string Name)[]
            {
                ("EXP-TRANSPORT", "Transportasi & Kurir"),
                ("EXP-KONSUMSI", "Konsumsi Rapat"),
                ("EXP-CITO", "Pembelian Cito"),
                ("EXP-LAIN", "Lain-lain")
            };
            var claimCategoryCodes = await dbContext.MstExpenseCategories.IgnoreQueryFilters().Select(x => x.ExpenseCategoryCode).ToListAsync(cancellationToken);
            for (var i = 0; i < claimCategories.Length; i++)
            {
                var category = claimCategories[i];
                if (claimCategoryCodes.Contains(category.Code, StringComparer.OrdinalIgnoreCase)) continue;
                dbContext.MstExpenseCategories.Add(new MstExpenseCategory
                {
                    ExpenseCategoryCode = category.Code,
                    ExpenseCategoryName = category.Name,
                    CategoryType = "General",
                    RequireCostCenter = false,
                    SortOrder = i + 1,
                    CreateDateTime = now
                });
                added++;
            }

            if (added > 0)
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return added;
        }
    }
}

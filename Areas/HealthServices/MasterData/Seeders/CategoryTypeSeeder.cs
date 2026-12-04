using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Seeders
{
    /// <summary>
    /// Data awal tipe kategori logistik: Obat, Medis, Umum. Idempoten: baris yang sudah ada
    /// (berdasarkan kode) tidak ditimpa, sehingga nama yang diubah admin tetap dipertahankan.
    /// </summary>
    public static class CategoryTypeSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext db, Guid actorUserId, CancellationToken ct = default)
        {
            var definitions = new (string Code, string Name)[]
            {
                (MstCategoryType.DrugCode, "Kategori Obat"),
                (MstCategoryType.MedicalCode, "Kategori Medis"),
                (MstCategoryType.GeneralCode, "Kategori Umum")
            };

            var existingCodes = await db.Set<MstCategoryType>()
                .Where(x => !x.IsDelete)
                .Select(x => x.CategoryTypeCode)
                .ToListAsync(ct);
            var existing = new HashSet<string>(existingCodes, StringComparer.OrdinalIgnoreCase);

            var now = DateTime.UtcNow;
            foreach (var d in definitions.Where(d => !existing.Contains(d.Code)))
            {
                db.Set<MstCategoryType>().Add(new MstCategoryType
                {
                    Id = Guid.NewGuid(),
                    CategoryTypeCode = d.Code,
                    CategoryTypeName = d.Name,
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                });
            }

            await db.SaveChangesAsync(ct);

            await SeedLogisticCategoriesAsync(db, actorUserId, now, ct);
        }

        /// <summary>
        /// Kategori barang medis dan umum dari task ClickUp (Input Barang Medis / Umum). Kategori obat
        /// lama tidak disentuh. Idempoten berdasarkan kode; kategori yang sudah ada tidak ditimpa.
        /// </summary>
        private static async Task SeedLogisticCategoriesAsync(ApplicationDbContext db, Guid actorUserId, DateTime now, CancellationToken ct)
        {
            var types = await db.Set<MstCategoryType>()
                .Where(x => !x.IsDelete)
                .ToDictionaryAsync(x => x.CategoryTypeCode, x => x.Id, StringComparer.OrdinalIgnoreCase, ct);

            var definitions = new (string Type, string Code, string Name, string? Description)[]
            {
                (MstCategoryType.MedicalCode, "LGC-MED-BMHP", "Bahan Medis Habis Pakai (BMHP)", "Contoh: kasa, perban, kapas, plester"),
                (MstCategoryType.MedicalCode, "LGC-MED-INJ", "Alat Injeksi", "Contoh: spuit, jarum suntik"),
                (MstCategoryType.MedicalCode, "LGC-MED-INF", "Alat Infus", "Contoh: infusion set, IV catheter"),
                (MstCategoryType.MedicalCode, "LGC-MED-APD", "Alat Pelindung Diri", "Contoh: masker medis, sarung tangan medis"),
                (MstCategoryType.GeneralCode, "LGC-GEN-ATK", "Alat Kantor", null),
                (MstCategoryType.GeneralCode, "LGC-GEN-ADM", "Perlengkapan Administrasi", null),
                (MstCategoryType.GeneralCode, "LGC-GEN-KBR", "Perlengkapan Kebersihan", null),
                (MstCategoryType.GeneralCode, "LGC-GEN-RT", "Perlengkapan Rumah Tangga", null),
                (MstCategoryType.GeneralCode, "LGC-GEN-LDR", "Perlengkapan Laundry", null),
                (MstCategoryType.GeneralCode, "LGC-GEN-DPR", "Perlengkapan Dapur", null),
                (MstCategoryType.GeneralCode, "LGC-GEN-LST", "Perlengkapan Kelistrikan", null),
                (MstCategoryType.GeneralCode, "LGC-GEN-IT", "Perlengkapan IT", null),
                (MstCategoryType.GeneralCode, "LGC-GEN-BGN", "Bahan Pemeliharaan Bangunan", null),
                (MstCategoryType.GeneralCode, "LGC-GEN-SKC", "Suku Cadang", null),
                (MstCategoryType.GeneralCode, "LGC-GEN-KAM", "Perlengkapan Keamanan", null),
                (MstCategoryType.GeneralCode, "LGC-GEN-CTK", "Perlengkapan Percetakan", null)
            };

            var codes = definitions.Select(d => d.Code).ToList();
            var existingCodes = await db.Set<MstDrugCategory>()
                .Where(x => codes.Contains(x.DrugCategoryCode))
                .Select(x => x.DrugCategoryCode)
                .ToListAsync(ct);
            var existing = new HashSet<string>(existingCodes, StringComparer.OrdinalIgnoreCase);

            var order = 0;
            foreach (var d in definitions)
            {
                order += 10;
                if (existing.Contains(d.Code) || !types.TryGetValue(d.Type, out var typeId))
                    continue;

                db.Set<MstDrugCategory>().Add(new MstDrugCategory
                {
                    Id = Guid.NewGuid(),
                    DrugCategoryCode = d.Code,
                    DrugCategoryName = d.Name,
                    DrugCategoryType = d.Type == MstCategoryType.MedicalCode ? "Consumable" : "Other",
                    IsConsumable = d.Type == MstCategoryType.MedicalCode,
                    CategoryTypeId = typeId,
                    SortOrder = order,
                    Description = d.Description,
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                });
            }

            await db.SaveChangesAsync(ct);
        }
    }
}

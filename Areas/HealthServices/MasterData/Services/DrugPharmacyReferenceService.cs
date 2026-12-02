using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Referensi master farmasi pada Master Persediaan (MstDrug), keputusan pemilik 04 (2026-12-01):
    /// <list type="bullet">
    /// <item>Produsen dan Bentuk Sediaan: Many-to-One (kolom ManufacturerId, DosageFormId di MstDrug).</item>
    /// <item>Generik dan Rute Pemberian: Many-to-Many (MstDrugGeneric, MstDrugMedicationRoute).</item>
    /// </list>
    ///
    /// Service ini hanya MENYIAPKAN perubahan pada DbContext; penyimpanan dilakukan pemanggil dalam satu
    /// SaveChanges bersama data obat, sehingga barang dan relasinya tersimpan bersama atau tidak sama sekali.
    ///
    /// Aturan referensi:
    /// <list type="bullet">
    /// <item>Id harus menunjuk master yang ada dan belum dihapus.</item>
    /// <item>Master NONAKTIF tidak boleh dipilih sebagai referensi BARU; referensi yang sudah terpasang
    /// tetap boleh dipertahankan (riwayat tetap terbaca).</item>
    /// <item>Id kembar dalam satu permintaan ditolak.</item>
    /// <item>Melepas Generik/Rute = soft delete baris penghubung; memasang kembali membuat baris baru.</item>
    /// </list>
    /// Kolom teks lama (GenericName, ManufacturerName, DrugForm, Route) tidak disentuh service ini.
    /// </summary>
    public class DrugPharmacyReferenceService
    {
        private readonly ApplicationDbContext _dbContext;

        public DrugPharmacyReferenceService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>Mengembalikan pesan galat, atau null bila referensi sah.</summary>
        public async Task<string?> ValidateAsync(
            Guid? drugId,
            CreateDrugRequest request,
            CancellationToken cancellationToken = default)
        {
            Guid? currentManufacturerId = null;
            Guid? currentDosageFormId = null;
            var currentGenericIds = new HashSet<Guid>();
            var currentRouteIds = new HashSet<Guid>();

            if (drugId.HasValue)
            {
                var current = await _dbContext.MstDrugs.AsNoTracking()
                    .Where(x => x.Id == drugId.Value)
                    .Select(x => new { x.ManufacturerId, x.DosageFormId })
                    .FirstOrDefaultAsync(cancellationToken);
                currentManufacturerId = current?.ManufacturerId;
                currentDosageFormId = current?.DosageFormId;

                currentGenericIds = (await ActiveGenericLinks(drugId.Value)
                    .Select(x => x.GenericId).ToListAsync(cancellationToken)).ToHashSet();
                currentRouteIds = (await ActiveRouteLinks(drugId.Value)
                    .Select(x => x.MedicationRouteId).ToListAsync(cancellationToken)).ToHashSet();
            }

            if (request.ManufacturerId is { } manufacturerId && manufacturerId != Guid.Empty)
            {
                var manufacturer = await _dbContext.MstManufacturers.AsNoTracking()
                    .Where(x => x.Id == manufacturerId && !x.IsDelete)
                    .Select(x => new { x.IsActive })
                    .FirstOrDefaultAsync(cancellationToken);
                if (manufacturer == null) return "Produsen yang dipilih tidak ditemukan.";
                if (!manufacturer.IsActive && manufacturerId != currentManufacturerId)
                    return "Produsen yang dipilih sudah nonaktif dan tidak dapat dipakai untuk data baru.";
            }

            if (request.DosageFormId is { } dosageFormId && dosageFormId != Guid.Empty)
            {
                var dosageForm = await _dbContext.MstDosageForms.AsNoTracking()
                    .Where(x => x.Id == dosageFormId && !x.IsDelete)
                    .Select(x => new { x.IsActive })
                    .FirstOrDefaultAsync(cancellationToken);
                if (dosageForm == null) return "Bentuk sediaan yang dipilih tidak ditemukan.";
                if (!dosageForm.IsActive && dosageFormId != currentDosageFormId)
                    return "Bentuk sediaan yang dipilih sudah nonaktif dan tidak dapat dipakai untuk data baru.";
            }

            if (request.GenericIds != null)
            {
                var message = await ValidateManyAsync(
                    request.GenericIds,
                    currentGenericIds,
                    "Generik",
                    ids => _dbContext.MstGenerics.AsNoTracking()
                        .Where(x => ids.Contains(x.Id) && !x.IsDelete)
                        .Select(x => new ReferenceState(x.Id, x.IsActive)),
                    cancellationToken);
                if (message != null) return message;
            }

            if (request.MedicationRouteIds != null)
            {
                var message = await ValidateManyAsync(
                    request.MedicationRouteIds,
                    currentRouteIds,
                    "Rute pemberian",
                    ids => _dbContext.MstMedicationRoutes.AsNoTracking()
                        .Where(x => ids.Contains(x.Id) && !x.IsDelete)
                        .Select(x => new ReferenceState(x.Id, x.IsActive)),
                    cancellationToken);
                if (message != null) return message;
            }

            return null;
        }

        /// <summary>
        /// Menerapkan referensi pada obat yang dilacak DbContext (baru maupun lama). Tidak memanggil
        /// SaveChanges.
        /// </summary>
        public async Task ApplyAsync(
            MstDrug drug,
            CreateDrugRequest request,
            Guid actorUserId,
            bool isNewDrug,
            CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            drug.ManufacturerId = NormalizeId(request.ManufacturerId);
            drug.DosageFormId = NormalizeId(request.DosageFormId);

            if (request.GenericIds != null)
            {
                List<MstDrugGeneric> existing = isNewDrug ? new() : await ActiveGenericLinks(drug.Id, tracked: true).ToListAsync(cancellationToken);
                var wanted = request.GenericIds.Where(x => x != Guid.Empty).ToHashSet();

                foreach (var link in existing.Where(x => !wanted.Contains(x.GenericId)))
                    SoftDelete(link, actorUserId, now);

                foreach (var genericId in wanted.Where(id => existing.All(x => x.GenericId != id)))
                {
                    _dbContext.MstDrugGenerics.Add(new MstDrugGeneric
                    {
                        Id = Guid.NewGuid(),
                        DrugId = drug.Id,
                        GenericId = genericId,
                        CreateDateTime = now,
                        CreateBy = actorUserId
                    });
                }
            }

            if (request.MedicationRouteIds != null)
            {
                List<MstDrugMedicationRoute> existing = isNewDrug ? new() : await ActiveRouteLinks(drug.Id, tracked: true).ToListAsync(cancellationToken);
                var wanted = request.MedicationRouteIds.Where(x => x != Guid.Empty).ToHashSet();

                foreach (var link in existing.Where(x => !wanted.Contains(x.MedicationRouteId)))
                    SoftDelete(link, actorUserId, now);

                foreach (var routeId in wanted.Where(id => existing.All(x => x.MedicationRouteId != id)))
                {
                    _dbContext.MstDrugMedicationRoutes.Add(new MstDrugMedicationRoute
                    {
                        Id = Guid.NewGuid(),
                        DrugId = drug.Id,
                        MedicationRouteId = routeId,
                        CreateDateTime = now,
                        CreateBy = actorUserId
                    });
                }
            }
        }

        /// <summary>Mengisi referensi farmasi pada detail Master Persediaan.</summary>
        public async Task FillDetailAsync(DrugDetailResponse response, CancellationToken cancellationToken = default)
        {
            try
            {
                var drug = await _dbContext.MstDrugs.AsNoTracking()
                    .Where(x => x.Id == response.Id)
                    .Select(x => new
                    {
                        x.ManufacturerId,
                        Manufacturer = x.Manufacturer == null ? null : new DrugPharmacyReferenceResponse
                        {
                            Id = x.Manufacturer.Id,
                            Code = x.Manufacturer.ManufacturerCode,
                            Name = x.Manufacturer.ManufacturerName,
                            IsActive = x.Manufacturer.IsActive && !x.Manufacturer.IsDelete
                        },
                        x.DosageFormId,
                        DosageForm = x.DosageForm == null ? null : new DrugPharmacyReferenceResponse
                        {
                            Id = x.DosageForm.Id,
                            Code = x.DosageForm.DosageFormCode,
                            Name = x.DosageForm.DosageFormName,
                            LatinCode = x.DosageForm.LatinCode,
                            IsActive = x.DosageForm.IsActive && !x.DosageForm.IsDelete
                        }
                    })
                    .FirstOrDefaultAsync(cancellationToken);

                if (drug == null) return;

                response.ManufacturerId = drug.ManufacturerId;
                response.Manufacturer = drug.Manufacturer;
                response.DosageFormId = drug.DosageFormId;
                response.DosageFormReference = drug.DosageForm;

                response.Generics = await ActiveGenericLinks(response.Id)
                    .OrderBy(x => x.Generic!.GenericName)
                    .Select(x => new DrugPharmacyReferenceResponse
                    {
                        Id = x.GenericId,
                        Code = x.Generic!.GenericCode,
                        Name = x.Generic.GenericName,
                        IsActive = x.Generic.IsActive && !x.Generic.IsDelete
                    })
                    .ToListAsync(cancellationToken);

                response.MedicationRoutes = await ActiveRouteLinks(response.Id)
                    .OrderBy(x => x.MedicationRoute!.RouteName)
                    .Select(x => new DrugPharmacyReferenceResponse
                    {
                        Id = x.MedicationRouteId,
                        Code = x.MedicationRoute!.RouteCode,
                        Name = x.MedicationRoute.RouteName,
                        IsActive = x.MedicationRoute.IsActive && !x.MedicationRoute.IsDelete
                    })
                    .ToListAsync(cancellationToken);

                response.IsPharmacyReferenceAvailable = true;
            }
            catch (Exception ex) when (MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                // Tabel penghubung belum dimigrasi: detail tetap tampil dengan kolom teks lama.
                response.IsPharmacyReferenceAvailable = false;
            }
        }

        private IQueryable<MstDrugGeneric> ActiveGenericLinks(Guid drugId, bool tracked = false)
        {
            var set = tracked ? _dbContext.MstDrugGenerics : _dbContext.MstDrugGenerics.AsNoTracking();
            return set.Where(x => x.DrugId == drugId && !x.IsDelete);
        }

        private IQueryable<MstDrugMedicationRoute> ActiveRouteLinks(Guid drugId, bool tracked = false)
        {
            var set = tracked ? _dbContext.MstDrugMedicationRoutes : _dbContext.MstDrugMedicationRoutes.AsNoTracking();
            return set.Where(x => x.DrugId == drugId && !x.IsDelete);
        }

        private static async Task<string?> ValidateManyAsync(
            IReadOnlyCollection<Guid> requested,
            IReadOnlySet<Guid> current,
            string label,
            Func<List<Guid>, IQueryable<ReferenceState>> lookup,
            CancellationToken cancellationToken)
        {
            var ids = requested.Where(x => x != Guid.Empty).ToList();
            if (ids.Count != requested.Count)
                return $"{label} yang dipilih tidak valid.";
            if (ids.Distinct().Count() != ids.Count)
                return $"{label} yang sama dipilih lebih dari sekali.";
            if (ids.Count == 0)
                return null;

            var found = await lookup(ids).ToListAsync(cancellationToken);
            if (found.Count != ids.Count)
                return $"Sebagian {label.ToLower()} yang dipilih tidak ditemukan.";
            if (found.Any(x => !x.IsActive && !current.Contains(x.Id)))
                return $"{label} nonaktif tidak dapat dipakai untuk data baru.";

            return null;
        }

        private static void SoftDelete(IdentityModel link, Guid actorUserId, DateTime now)
        {
            link.IsDelete = true;
            link.DeleteBy = actorUserId;
            link.DeleteDateTime = now;
        }

        private static Guid? NormalizeId(Guid? value) => value == Guid.Empty ? null : value;

        private sealed record ReferenceState(Guid Id, bool IsActive);
    }
}

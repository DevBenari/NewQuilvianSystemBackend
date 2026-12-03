using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Lokasi Persediaan: tampilan baru atas MstDrugStorageLocation dengan empat parameter analis
    /// (kode, nama, tipe, grup).
    ///
    /// Tidak membuat master lokasi kedua. Baris yang dikelola tetap MstDrugStorageLocation, sehingga
    /// saldo, mutasi, permintaan, transfer, Stock Opname, retur, dan resep yang sudah merujuknya tidak
    /// berubah.
    ///
    /// Tiga hal dipisahkan tegas (keputusan pemilik 01 dan 03):
    /// <list type="number">
    /// <item>Tipe Lokasi Persediaan → kolom <c>InventoryLocationType</c>.</item>
    /// <item>Grup Lokasi Persediaan → kolom existing <c>LocationGroupName</c> (+ <c>IsPharmacyLocation</c>).</item>
    /// <item>Routing operasional → kolom existing <c>StorageLocationType</c>. Service ini TIDAK PERNAH
    /// mengubahnya; lokasi baru memakai bawaan entity ("General", tidak ikut routing apa pun) dan routing
    /// diatur lewat Konfigurasi Operasional (endpoint drug-storage-locations existing).</item>
    /// </list>
    /// </summary>
    public class InventoryLocationService
    {
        private const int DefaultPageSize = 25;
        private const int MaxPageSize = 100;
        private const string NotFoundMessage = "Lokasi Persediaan tidak ditemukan.";

        /// <summary>Nilai saringan untuk lokasi lama yang belum diberi Tipe.</summary>
        public const string UnclassifiedFilter = "UNCLASSIFIED";

        private readonly ApplicationDbContext _dbContext;

        public InventoryLocationService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<InventoryLocationMetadataResponse> GetMetadataAsync(CancellationToken cancellationToken = default)
            => new()
            {
                Types = InventoryLocationTypes.Options.ToList(),
                Groups = InventoryLocationGroups.Options.ToList(),
                IsTypeAvailable = await IsTypeColumnAvailableAsync(cancellationToken),
                UnclassifiedCount = await SafeUnclassifiedCountAsync(cancellationToken)
            };

        public async Task<PagedResult<InventoryLocationResponse>> GetPagedAsync(
            string? search,
            string? type,
            string? group,
            bool? isActive,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);

            var query = Locations();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(x =>
                    x.StorageLocationCode.ToLower().Contains(keyword) ||
                    x.StorageLocationName.ToLower().Contains(keyword));
            }

            if (!string.IsNullOrWhiteSpace(type))
            {
                var typeValue = type.Trim().ToUpperInvariant();
                query = typeValue == UnclassifiedFilter
                    ? query.Where(x => x.InventoryLocationType == null)
                    : query.Where(x => x.InventoryLocationType == typeValue);
            }

            if (!string.IsNullOrWhiteSpace(group))
            {
                var groupValue = group.Trim();
                query = groupValue == UnclassifiedFilter
                    ? query.Where(x => x.LocationGroupName == null ||
                                       (x.LocationGroupName != InventoryLocationGroups.Pharmacy &&
                                        x.LocationGroupName != InventoryLocationGroups.General))
                    : query.Where(x => x.LocationGroupName == groupValue);
            }

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            var totalData = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(x => x.StorageLocationName)
                .ThenBy(x => x.StorageLocationCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(Project())
                .ToListAsync(cancellationToken);

            return new PagedResult<InventoryLocationResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        public Task<InventoryLocationResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => Locations().Where(x => x.Id == id).Select(Project()).FirstOrDefaultAsync(cancellationToken);

        public async Task<InventoryLocationResult> CreateAsync(
            SaveInventoryLocationRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var validation = Validate(request);
            if (validation != null)
                return InventoryLocationResult.Fail(InventoryLocationStatus.Invalid, validation);

            var code = NormalizeCode(request.InventoryLocationCode);
            if (await CodeIsUsedAsync(code, excludeId: null, cancellationToken))
                return InventoryLocationResult.Fail(InventoryLocationStatus.DuplicateCode, DuplicateCodeMessage(code));

            var group = request.InventoryLocationGroup.Trim();

            // StorageLocationType sengaja tidak diisi: memakai bawaan entity ("General"), artinya lokasi baru
            // tidak otomatis ikut routing depo resep, IGD, maupun karantina. Routing diatur terpisah lewat
            // Konfigurasi Operasional (keputusan pemilik 03).
            var location = new MstDrugStorageLocation
            {
                Id = Guid.NewGuid(),
                StorageLocationCode = code,
                StorageLocationName = request.InventoryLocationName.Trim(),
                InventoryLocationType = request.InventoryLocationType.Trim().ToUpperInvariant(),
                LocationGroupName = group,
                IsPharmacyLocation = group == InventoryLocationGroups.Pharmacy,
                // FIN-23: lokasi baru belum dikonfigurasi untuk pelayanan resep. Routing Rawat Jalan memilih
                // depo berdasarkan Klinik/Unit + IsAllowDispensing, bukan StorageLocationType; dengan nilai
                // false lokasi ini tidak menjadi kandidat depo sampai Konfigurasi Operasional mengaktifkannya.
                IsAllowDispensing = false,
                IsActive = true,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            _dbContext.MstDrugStorageLocations.Add(location);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                _dbContext.Entry(location).State = EntityState.Detached;
                return InventoryLocationResult.Fail(InventoryLocationStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return InventoryLocationResult.Ok(location.Id, code, "Lokasi Persediaan berhasil ditambahkan.");
        }

        public async Task<InventoryLocationResult> UpdateAsync(
            Guid id,
            SaveInventoryLocationRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var location = await _dbContext.MstDrugStorageLocations
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
            if (location == null)
                return InventoryLocationResult.Fail(InventoryLocationStatus.NotFound, NotFoundMessage);

            var validation = Validate(request);
            if (validation != null)
                return InventoryLocationResult.Fail(InventoryLocationStatus.Invalid, validation);

            var code = NormalizeCode(request.InventoryLocationCode);
            if (await CodeIsUsedAsync(code, excludeId: id, cancellationToken))
                return InventoryLocationResult.Fail(InventoryLocationStatus.DuplicateCode, DuplicateCodeMessage(code));

            var group = request.InventoryLocationGroup.Trim();

            // Hanya empat parameter analis. StorageLocationType (routing), izin terima/keluar, suhu, rak, dan
            // induk lokasi tidak disentuh, sehingga routing yang sudah aktif tidak berubah.
            location.StorageLocationCode = code;
            location.StorageLocationName = request.InventoryLocationName.Trim();
            location.InventoryLocationType = request.InventoryLocationType.Trim().ToUpperInvariant();
            location.LocationGroupName = group;
            location.IsPharmacyLocation = group == InventoryLocationGroups.Pharmacy;
            location.UpdateDateTime = DateTime.UtcNow;
            location.UpdateBy = actorUserId;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return InventoryLocationResult.Fail(InventoryLocationStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return InventoryLocationResult.Ok(id, code, "Lokasi Persediaan berhasil diubah.");
        }

        public async Task<InventoryLocationResult> UpdateStatusAsync(
            Guid id,
            bool isActive,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var location = await _dbContext.MstDrugStorageLocations
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
            if (location == null)
                return InventoryLocationResult.Fail(InventoryLocationStatus.NotFound, NotFoundMessage);

            location.IsActive = isActive;
            location.UpdateDateTime = DateTime.UtcNow;
            location.UpdateBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);

            return InventoryLocationResult.Ok(
                id,
                location.StorageLocationCode,
                isActive ? "Lokasi Persediaan berhasil diaktifkan." : "Lokasi Persediaan berhasil dinonaktifkan.");
        }

        private IQueryable<MstDrugStorageLocation> Locations()
            => _dbContext.MstDrugStorageLocations.AsNoTracking().Where(x => !x.IsDelete && !x.IsCancel);

        private static System.Linq.Expressions.Expression<Func<MstDrugStorageLocation, InventoryLocationResponse>> Project()
            => x => new InventoryLocationResponse
            {
                Id = x.Id,
                InventoryLocationCode = x.StorageLocationCode,
                InventoryLocationName = x.StorageLocationName,
                InventoryLocationType = x.InventoryLocationType,
                InventoryLocationGroup = x.LocationGroupName,
                RoutingType = x.StorageLocationType,
                IsActive = x.IsActive,
                CreateDateTime = x.CreateDateTime,
                UpdateDateTime = x.UpdateDateTime
            };

        /// <summary>Sebelum migrasi kolom InventoryLocationType, setiap query lokasi gagal 42703.</summary>
        private async Task<bool> IsTypeColumnAvailableAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _dbContext.MstDrugStorageLocations.AsNoTracking()
                    .Select(x => x.InventoryLocationType)
                    .FirstOrDefaultAsync(cancellationToken);
                return true;
            }
            catch (Exception ex) when (MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return false;
            }
        }

        private async Task<int?> SafeUnclassifiedCountAsync(CancellationToken cancellationToken)
        {
            try
            {
                return await Locations().CountAsync(x => x.InventoryLocationType == null, cancellationToken);
            }
            catch (Exception ex) when (MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return null;
            }
        }

        /// <summary>
        /// Index unik StorageLocationCode tidak bersaring, sehingga kode baris yang sudah dihapus pun tetap
        /// menahan kodenya. Pemeriksaan di sini mengikuti index itu.
        /// </summary>
        private Task<bool> CodeIsUsedAsync(string code, Guid? excludeId, CancellationToken cancellationToken)
        {
            var query = _dbContext.MstDrugStorageLocations
                .AsNoTracking()
                .Where(x => x.StorageLocationCode.ToLower() == code.ToLower());

            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);

            return query.AnyAsync(cancellationToken);
        }

        private static string DuplicateCodeMessage(string code)
            => $"Kode Lokasi Persediaan {code} sudah dipakai lokasi lain.";

        private static string? Validate(SaveInventoryLocationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.InventoryLocationCode))
                return "Kode Lokasi Persediaan wajib diisi.";
            if (request.InventoryLocationCode.Trim().Length > 50)
                return "Kode Lokasi Persediaan terlalu panjang. Batasnya 50 karakter.";
            if (string.IsNullOrWhiteSpace(request.InventoryLocationName))
                return "Nama Lokasi Persediaan wajib diisi.";
            if (request.InventoryLocationName.Trim().Length > 150)
                return "Nama Lokasi Persediaan terlalu panjang. Batasnya 150 karakter.";
            if (!InventoryLocationTypes.IsValid(request.InventoryLocationType?.Trim().ToUpperInvariant()))
                return "Tipe Lokasi Persediaan harus Gudang, Depo, atau Unit.";
            if (!InventoryLocationGroups.IsValid(request.InventoryLocationGroup?.Trim()))
                return "Grup Lokasi Persediaan harus Farmasi atau Umum.";
            return null;
        }

        private static string NormalizeCode(string value) => value.Trim().ToUpperInvariant();
    }

    public enum InventoryLocationStatus
    {
        Success = 0,
        NotFound = 1,
        Invalid = 2,
        DuplicateCode = 3
    }

    public sealed record InventoryLocationResult(InventoryLocationStatus Status, Guid? Id, string? Code, string Message)
    {
        public static InventoryLocationResult Ok(Guid id, string code, string message)
            => new(InventoryLocationStatus.Success, id, code, message);

        public static InventoryLocationResult Fail(InventoryLocationStatus status, string message)
            => new(status, null, null, message);
    }
}

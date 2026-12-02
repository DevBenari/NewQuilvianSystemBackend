using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Master rute pemberian (MstMedicationRoute): daftar, pilihan, detail, tambah, ubah, dan aktif/nonaktif.
    /// Tidak ada hapus; data yang tidak berlaku dinonaktifkan.
    /// </summary>
    public class MedicationRouteService
    {
        private const int DefaultPageSize = 25;
        private const int MaxPageSize = 100;
        private const string NotFoundMessage = "Rute pemberian tidak ditemukan.";

        private readonly ApplicationDbContext _dbContext;

        public MedicationRouteService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PagedResult<MedicationRouteResponse>> GetPagedAsync(
            string? search,
            bool? isActive,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);

            var query = BaseQuery();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(x =>
                    x.RouteCode.ToLower().Contains(keyword) ||
                    x.RouteName.ToLower().Contains(keyword) ||
                    (x.Description != null && x.Description.ToLower().Contains(keyword)));
            }

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            var totalData = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(x => x.RouteName)
                .ThenBy(x => x.RouteCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new MedicationRouteResponse
                {
                    Id = x.Id,
                    RouteCode = x.RouteCode,
                    RouteName = x.RouteName,
                    Description = x.Description,
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime,
                    UpdateDateTime = x.UpdateDateTime
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<MedicationRouteResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        public Task<List<MedicationRouteOptionResponse>> GetOptionsAsync(CancellationToken cancellationToken = default)
            => BaseQuery()
                .Where(x => x.IsActive)
                .OrderBy(x => x.RouteName)
                .Select(x => new MedicationRouteOptionResponse
                {
                    Id = x.Id,
                    RouteCode = x.RouteCode,
                    RouteName = x.RouteName,
                })
                .ToListAsync(cancellationToken);

        public Task<MstMedicationRoute?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => BaseQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<MedicationRouteResult> CreateAsync(
            CreateMedicationRouteRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var validationMessage = Validate(request);
            if (validationMessage != null)
                return Failed(MedicationRouteStatus.Invalid, validationMessage);

            var code = NormalizeCode(request.RouteCode);
            if (await CodeIsUsedAsync(code, excludeId: null, cancellationToken))
                return Failed(MedicationRouteStatus.DuplicateCode, DuplicateCodeMessage(code));

            var entity = new MstMedicationRoute
            {
                Id = Guid.NewGuid(),
                RouteCode = code,
                RouteName = NormalizeText(request.RouteName) ?? string.Empty,
                Description = NormalizeText(request.Description),
                IsActive = request.IsActive,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            _dbContext.Set<MstMedicationRoute>().Add(entity);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                // Penjaga terakhir: dua penyimpanan kode yang sama hampir bersamaan, index unik menolak salah satunya.
                _dbContext.Entry(entity).State = EntityState.Detached;
                return Failed(MedicationRouteStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return new MedicationRouteResult(MedicationRouteStatus.Success, entity, "Rute pemberian berhasil ditambahkan.");
        }

        public async Task<MedicationRouteResult> UpdateAsync(
            Guid id,
            UpdateMedicationRouteRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(MedicationRouteStatus.NotFound, NotFoundMessage);

            var validationMessage = Validate(request);
            if (validationMessage != null)
                return Failed(MedicationRouteStatus.Invalid, validationMessage);

            var code = NormalizeCode(request.RouteCode);
            if (await CodeIsUsedAsync(code, excludeId: id, cancellationToken))
                return Failed(MedicationRouteStatus.DuplicateCode, DuplicateCodeMessage(code));

            entity.RouteCode = code;
            entity.RouteName = NormalizeText(request.RouteName) ?? string.Empty;
            entity.Description = NormalizeText(request.Description);
            entity.IsActive = request.IsActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return Failed(MedicationRouteStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return new MedicationRouteResult(MedicationRouteStatus.Success, entity, "Rute pemberian berhasil diubah.");
        }

        public async Task<MedicationRouteResult> UpdateStatusAsync(
            Guid id,
            bool isActive,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(MedicationRouteStatus.NotFound, NotFoundMessage);

            entity.IsActive = isActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new MedicationRouteResult(
                MedicationRouteStatus.Success,
                entity,
                isActive ? "Rute pemberian berhasil diaktifkan." : "Rute pemberian berhasil dinonaktifkan.");
        }

        public static MedicationRouteResponse ToResponse(MstMedicationRoute entity) => new()
        {
            Id = entity.Id,
            RouteCode = entity.RouteCode,
            RouteName = entity.RouteName,
            Description = entity.Description,
            IsActive = entity.IsActive,
            CreateDateTime = entity.CreateDateTime,
            UpdateDateTime = entity.UpdateDateTime
        };

        private IQueryable<MstMedicationRoute> BaseQuery()
            => _dbContext.Set<MstMedicationRoute>().AsNoTracking().Where(x => !x.IsDelete && !x.IsCancel);

        private Task<MstMedicationRoute?> TrackedAsync(Guid id, CancellationToken cancellationToken)
            => _dbContext.Set<MstMedicationRoute>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && !x.IsCancel, cancellationToken);

        private Task<bool> CodeIsUsedAsync(string code, Guid? excludeId, CancellationToken cancellationToken)
        {
            var query = _dbContext.Set<MstMedicationRoute>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.RouteCode.ToLower() == code.ToLower());

            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);

            return query.AnyAsync(cancellationToken);
        }

        private static string DuplicateCodeMessage(string code)
            => $"Kode rute pemberian {code} sudah dipakai data lain.";

        private static MedicationRouteResult Failed(MedicationRouteStatus status, string message) => new(status, null, message);

        private static string? Validate(CreateMedicationRouteRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RouteCode))
                return "Kode rute wajib diisi.";

            if (string.IsNullOrWhiteSpace(request.RouteName))
                return "Nama rute pemberian wajib diisi.";

            if ((request.RouteCode?.Trim().Length ?? 0) > 50)
                return "Kode rute terlalu panjang. Batasnya 50 karakter.";

            if ((request.RouteName?.Trim().Length ?? 0) > 100)
                return "Nama rute pemberian terlalu panjang. Batasnya 100 karakter.";

            if ((request.Description?.Trim().Length ?? 0) > 500)
                return "Deskripsi terlalu panjang. Batasnya 500 karakter.";

            return null;
        }

        private static string NormalizeCode(string value) => value.Trim().ToUpperInvariant();

        private static string? NormalizeText(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public enum MedicationRouteStatus
    {
        Success = 0,
        NotFound = 1,
        Invalid = 2,
        DuplicateCode = 3
    }

    public sealed record MedicationRouteResult(MedicationRouteStatus Status, MstMedicationRoute? Entity, string Message);
}

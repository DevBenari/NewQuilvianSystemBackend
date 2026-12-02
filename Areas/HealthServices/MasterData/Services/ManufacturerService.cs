using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Master produsen (MstManufacturer): daftar, pilihan, detail, tambah, ubah, dan aktif/nonaktif.
    /// Tidak ada hapus; data yang tidak berlaku dinonaktifkan.
    /// </summary>
    public class ManufacturerService
    {
        private const int DefaultPageSize = 25;
        private const int MaxPageSize = 100;
        private const string NotFoundMessage = "Produsen tidak ditemukan.";

        private readonly ApplicationDbContext _dbContext;

        public ManufacturerService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PagedResult<ManufacturerResponse>> GetPagedAsync(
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
                    x.ManufacturerCode.ToLower().Contains(keyword) ||
                    x.ManufacturerName.ToLower().Contains(keyword));
            }

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            var totalData = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(x => x.ManufacturerName)
                .ThenBy(x => x.ManufacturerCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new ManufacturerResponse
                {
                    Id = x.Id,
                    ManufacturerCode = x.ManufacturerCode,
                    ManufacturerName = x.ManufacturerName,
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime,
                    UpdateDateTime = x.UpdateDateTime
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<ManufacturerResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        public Task<List<ManufacturerOptionResponse>> GetOptionsAsync(CancellationToken cancellationToken = default)
            => BaseQuery()
                .Where(x => x.IsActive)
                .OrderBy(x => x.ManufacturerName)
                .Select(x => new ManufacturerOptionResponse
                {
                    Id = x.Id,
                    ManufacturerCode = x.ManufacturerCode,
                    ManufacturerName = x.ManufacturerName,
                })
                .ToListAsync(cancellationToken);

        public Task<MstManufacturer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => BaseQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<ManufacturerResult> CreateAsync(
            CreateManufacturerRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var validationMessage = Validate(request);
            if (validationMessage != null)
                return Failed(ManufacturerStatus.Invalid, validationMessage);

            var code = NormalizeCode(request.ManufacturerCode);
            if (await CodeIsUsedAsync(code, excludeId: null, cancellationToken))
                return Failed(ManufacturerStatus.DuplicateCode, DuplicateCodeMessage(code));

            var entity = new MstManufacturer
            {
                Id = Guid.NewGuid(),
                ManufacturerCode = code,
                ManufacturerName = NormalizeText(request.ManufacturerName) ?? string.Empty,
                IsActive = request.IsActive,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            _dbContext.Set<MstManufacturer>().Add(entity);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                // Penjaga terakhir: dua penyimpanan kode yang sama hampir bersamaan, index unik menolak salah satunya.
                _dbContext.Entry(entity).State = EntityState.Detached;
                return Failed(ManufacturerStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return new ManufacturerResult(ManufacturerStatus.Success, entity, "Produsen berhasil ditambahkan.");
        }

        public async Task<ManufacturerResult> UpdateAsync(
            Guid id,
            UpdateManufacturerRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(ManufacturerStatus.NotFound, NotFoundMessage);

            var validationMessage = Validate(request);
            if (validationMessage != null)
                return Failed(ManufacturerStatus.Invalid, validationMessage);

            var code = NormalizeCode(request.ManufacturerCode);
            if (await CodeIsUsedAsync(code, excludeId: id, cancellationToken))
                return Failed(ManufacturerStatus.DuplicateCode, DuplicateCodeMessage(code));

            entity.ManufacturerCode = code;
            entity.ManufacturerName = NormalizeText(request.ManufacturerName) ?? string.Empty;
            entity.IsActive = request.IsActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return Failed(ManufacturerStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return new ManufacturerResult(ManufacturerStatus.Success, entity, "Produsen berhasil diubah.");
        }

        public async Task<ManufacturerResult> UpdateStatusAsync(
            Guid id,
            bool isActive,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(ManufacturerStatus.NotFound, NotFoundMessage);

            entity.IsActive = isActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new ManufacturerResult(
                ManufacturerStatus.Success,
                entity,
                isActive ? "Produsen berhasil diaktifkan." : "Produsen berhasil dinonaktifkan.");
        }

        public static ManufacturerResponse ToResponse(MstManufacturer entity) => new()
        {
            Id = entity.Id,
            ManufacturerCode = entity.ManufacturerCode,
            ManufacturerName = entity.ManufacturerName,
            IsActive = entity.IsActive,
            CreateDateTime = entity.CreateDateTime,
            UpdateDateTime = entity.UpdateDateTime
        };

        private IQueryable<MstManufacturer> BaseQuery()
            => _dbContext.Set<MstManufacturer>().AsNoTracking().Where(x => !x.IsDelete && !x.IsCancel);

        private Task<MstManufacturer?> TrackedAsync(Guid id, CancellationToken cancellationToken)
            => _dbContext.Set<MstManufacturer>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && !x.IsCancel, cancellationToken);

        private Task<bool> CodeIsUsedAsync(string code, Guid? excludeId, CancellationToken cancellationToken)
        {
            var query = _dbContext.Set<MstManufacturer>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.ManufacturerCode.ToLower() == code.ToLower());

            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);

            return query.AnyAsync(cancellationToken);
        }

        private static string DuplicateCodeMessage(string code)
            => $"Kode produsen {code} sudah dipakai data lain.";

        private static ManufacturerResult Failed(ManufacturerStatus status, string message) => new(status, null, message);

        private static string? Validate(CreateManufacturerRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ManufacturerCode))
                return "Kode produsen wajib diisi.";

            if (string.IsNullOrWhiteSpace(request.ManufacturerName))
                return "Nama produsen wajib diisi.";

            if ((request.ManufacturerCode?.Trim().Length ?? 0) > 50)
                return "Kode produsen terlalu panjang. Batasnya 50 karakter.";

            if ((request.ManufacturerName?.Trim().Length ?? 0) > 200)
                return "Nama produsen terlalu panjang. Batasnya 200 karakter.";

            return null;
        }

        private static string NormalizeCode(string value) => value.Trim().ToUpperInvariant();

        private static string? NormalizeText(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public enum ManufacturerStatus
    {
        Success = 0,
        NotFound = 1,
        Invalid = 2,
        DuplicateCode = 3
    }

    public sealed record ManufacturerResult(ManufacturerStatus Status, MstManufacturer? Entity, string Message);
}

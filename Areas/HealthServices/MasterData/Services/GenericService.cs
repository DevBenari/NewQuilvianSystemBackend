using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Master generik (MstGeneric): daftar, pilihan, detail, tambah, ubah, dan aktif/nonaktif.
    /// Tidak ada hapus; data yang tidak berlaku dinonaktifkan.
    /// </summary>
    public class GenericService
    {
        private const int DefaultPageSize = 25;
        private const int MaxPageSize = 100;
        private const string NotFoundMessage = "Generik tidak ditemukan.";

        private readonly ApplicationDbContext _dbContext;

        public GenericService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PagedResult<GenericResponse>> GetPagedAsync(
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
                    x.GenericCode.ToLower().Contains(keyword) ||
                    x.GenericName.ToLower().Contains(keyword));
            }

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            var totalData = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(x => x.GenericName)
                .ThenBy(x => x.GenericCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new GenericResponse
                {
                    Id = x.Id,
                    GenericCode = x.GenericCode,
                    GenericName = x.GenericName,
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime,
                    UpdateDateTime = x.UpdateDateTime
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<GenericResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        public Task<List<GenericOptionResponse>> GetOptionsAsync(CancellationToken cancellationToken = default)
            => BaseQuery()
                .Where(x => x.IsActive)
                .OrderBy(x => x.GenericName)
                .Select(x => new GenericOptionResponse
                {
                    Id = x.Id,
                    GenericCode = x.GenericCode,
                    GenericName = x.GenericName,
                })
                .ToListAsync(cancellationToken);

        public Task<MstGeneric?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => BaseQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<GenericResult> CreateAsync(
            CreateGenericRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var validationMessage = Validate(request);
            if (validationMessage != null)
                return Failed(GenericStatus.Invalid, validationMessage);

            var code = NormalizeCode(request.GenericCode);
            if (await CodeIsUsedAsync(code, excludeId: null, cancellationToken))
                return Failed(GenericStatus.DuplicateCode, DuplicateCodeMessage(code));

            var entity = new MstGeneric
            {
                Id = Guid.NewGuid(),
                GenericCode = code,
                GenericName = NormalizeText(request.GenericName) ?? string.Empty,
                IsActive = request.IsActive,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            _dbContext.Set<MstGeneric>().Add(entity);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                // Penjaga terakhir: dua penyimpanan kode yang sama hampir bersamaan, index unik menolak salah satunya.
                _dbContext.Entry(entity).State = EntityState.Detached;
                return Failed(GenericStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return new GenericResult(GenericStatus.Success, entity, "Generik berhasil ditambahkan.");
        }

        public async Task<GenericResult> UpdateAsync(
            Guid id,
            UpdateGenericRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(GenericStatus.NotFound, NotFoundMessage);

            var validationMessage = Validate(request);
            if (validationMessage != null)
                return Failed(GenericStatus.Invalid, validationMessage);

            var code = NormalizeCode(request.GenericCode);
            if (await CodeIsUsedAsync(code, excludeId: id, cancellationToken))
                return Failed(GenericStatus.DuplicateCode, DuplicateCodeMessage(code));

            entity.GenericCode = code;
            entity.GenericName = NormalizeText(request.GenericName) ?? string.Empty;
            entity.IsActive = request.IsActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return Failed(GenericStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return new GenericResult(GenericStatus.Success, entity, "Generik berhasil diubah.");
        }

        public async Task<GenericResult> UpdateStatusAsync(
            Guid id,
            bool isActive,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(GenericStatus.NotFound, NotFoundMessage);

            entity.IsActive = isActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new GenericResult(
                GenericStatus.Success,
                entity,
                isActive ? "Generik berhasil diaktifkan." : "Generik berhasil dinonaktifkan.");
        }

        public static GenericResponse ToResponse(MstGeneric entity) => new()
        {
            Id = entity.Id,
            GenericCode = entity.GenericCode,
            GenericName = entity.GenericName,
            IsActive = entity.IsActive,
            CreateDateTime = entity.CreateDateTime,
            UpdateDateTime = entity.UpdateDateTime
        };

        private IQueryable<MstGeneric> BaseQuery()
            => _dbContext.Set<MstGeneric>().AsNoTracking().Where(x => !x.IsDelete && !x.IsCancel);

        private Task<MstGeneric?> TrackedAsync(Guid id, CancellationToken cancellationToken)
            => _dbContext.Set<MstGeneric>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && !x.IsCancel, cancellationToken);

        private Task<bool> CodeIsUsedAsync(string code, Guid? excludeId, CancellationToken cancellationToken)
        {
            var query = _dbContext.Set<MstGeneric>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.GenericCode.ToLower() == code.ToLower());

            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);

            return query.AnyAsync(cancellationToken);
        }

        private static string DuplicateCodeMessage(string code)
            => $"Kode generik {code} sudah dipakai data lain.";

        private static GenericResult Failed(GenericStatus status, string message) => new(status, null, message);

        private static string? Validate(CreateGenericRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.GenericCode))
                return "Kode generik wajib diisi.";

            if (string.IsNullOrWhiteSpace(request.GenericName))
                return "Nama generik wajib diisi.";

            if ((request.GenericCode?.Trim().Length ?? 0) > 50)
                return "Kode generik terlalu panjang. Batasnya 50 karakter.";

            if ((request.GenericName?.Trim().Length ?? 0) > 200)
                return "Nama generik terlalu panjang. Batasnya 200 karakter.";

            return null;
        }

        private static string NormalizeCode(string value) => value.Trim().ToUpperInvariant();

        private static string? NormalizeText(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public enum GenericStatus
    {
        Success = 0,
        NotFound = 1,
        Invalid = 2,
        DuplicateCode = 3
    }

    public sealed record GenericResult(GenericStatus Status, MstGeneric? Entity, string Message);
}

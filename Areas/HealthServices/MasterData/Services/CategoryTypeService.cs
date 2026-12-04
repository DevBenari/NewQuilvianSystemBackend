using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Master tipe kategori (MstCategoryType): daftar, pilihan, detail, tambah, ubah, dan aktif/nonaktif.
    /// Tidak ada hapus; data yang tidak berlaku dinonaktifkan.
    /// </summary>
    public class CategoryTypeService
    {
        private const int DefaultPageSize = 25;
        private const int MaxPageSize = 100;
        private const string NotFoundMessage = "Tipe kategori tidak ditemukan.";

        private readonly ApplicationDbContext _dbContext;

        public CategoryTypeService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PagedResult<CategoryTypeResponse>> GetPagedAsync(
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
                    x.CategoryTypeCode.ToLower().Contains(keyword) ||
                    x.CategoryTypeName.ToLower().Contains(keyword));
            }

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            var totalData = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(x => x.CategoryTypeName)
                .ThenBy(x => x.CategoryTypeCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new CategoryTypeResponse
                {
                    Id = x.Id,
                    CategoryTypeCode = x.CategoryTypeCode,
                    CategoryTypeName = x.CategoryTypeName,
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime,
                    UpdateDateTime = x.UpdateDateTime
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<CategoryTypeResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        public Task<List<CategoryTypeOptionResponse>> GetOptionsAsync(CancellationToken cancellationToken = default)
            => BaseQuery()
                .Where(x => x.IsActive)
                .OrderBy(x => x.CategoryTypeName)
                .Select(x => new CategoryTypeOptionResponse
                {
                    Id = x.Id,
                    CategoryTypeCode = x.CategoryTypeCode,
                    CategoryTypeName = x.CategoryTypeName,
                })
                .ToListAsync(cancellationToken);

        public Task<MstCategoryType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => BaseQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<CategoryTypeResult> CreateAsync(
            CreateCategoryTypeRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var validationMessage = Validate(request);
            if (validationMessage != null)
                return Failed(CategoryTypeStatus.Invalid, validationMessage);

            var code = NormalizeCode(request.CategoryTypeCode);
            if (await CodeIsUsedAsync(code, excludeId: null, cancellationToken))
                return Failed(CategoryTypeStatus.DuplicateCode, DuplicateCodeMessage(code));

            var entity = new MstCategoryType
            {
                Id = Guid.NewGuid(),
                CategoryTypeCode = code,
                CategoryTypeName = NormalizeText(request.CategoryTypeName) ?? string.Empty,
                IsActive = request.IsActive,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            _dbContext.Set<MstCategoryType>().Add(entity);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                // Penjaga terakhir: dua penyimpanan kode yang sama hampir bersamaan, index unik menolak salah satunya.
                _dbContext.Entry(entity).State = EntityState.Detached;
                return Failed(CategoryTypeStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return new CategoryTypeResult(CategoryTypeStatus.Success, entity, "Tipe kategori berhasil ditambahkan.");
        }

        public async Task<CategoryTypeResult> UpdateAsync(
            Guid id,
            UpdateCategoryTypeRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(CategoryTypeStatus.NotFound, NotFoundMessage);

            var validationMessage = Validate(request);
            if (validationMessage != null)
                return Failed(CategoryTypeStatus.Invalid, validationMessage);

            var code = NormalizeCode(request.CategoryTypeCode);
            if (await CodeIsUsedAsync(code, excludeId: id, cancellationToken))
                return Failed(CategoryTypeStatus.DuplicateCode, DuplicateCodeMessage(code));

            entity.CategoryTypeCode = code;
            entity.CategoryTypeName = NormalizeText(request.CategoryTypeName) ?? string.Empty;
            entity.IsActive = request.IsActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return Failed(CategoryTypeStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return new CategoryTypeResult(CategoryTypeStatus.Success, entity, "Tipe kategori berhasil diubah.");
        }

        public async Task<CategoryTypeResult> UpdateStatusAsync(
            Guid id,
            bool isActive,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(CategoryTypeStatus.NotFound, NotFoundMessage);

            entity.IsActive = isActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new CategoryTypeResult(
                CategoryTypeStatus.Success,
                entity,
                isActive ? "Tipe kategori berhasil diaktifkan." : "Tipe kategori berhasil dinonaktifkan.");
        }

        public static CategoryTypeResponse ToResponse(MstCategoryType entity) => new()
        {
            Id = entity.Id,
            CategoryTypeCode = entity.CategoryTypeCode,
            CategoryTypeName = entity.CategoryTypeName,
            IsActive = entity.IsActive,
            CreateDateTime = entity.CreateDateTime,
            UpdateDateTime = entity.UpdateDateTime
        };

        private IQueryable<MstCategoryType> BaseQuery()
            => _dbContext.Set<MstCategoryType>().AsNoTracking().Where(x => !x.IsDelete && !x.IsCancel);

        private Task<MstCategoryType?> TrackedAsync(Guid id, CancellationToken cancellationToken)
            => _dbContext.Set<MstCategoryType>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && !x.IsCancel, cancellationToken);

        private Task<bool> CodeIsUsedAsync(string code, Guid? excludeId, CancellationToken cancellationToken)
        {
            var query = _dbContext.Set<MstCategoryType>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.CategoryTypeCode.ToLower() == code.ToLower());

            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);

            return query.AnyAsync(cancellationToken);
        }

        private static string DuplicateCodeMessage(string code)
            => $"Kode tipe kategori {code} sudah dipakai data lain.";

        private static CategoryTypeResult Failed(CategoryTypeStatus status, string message) => new(status, null, message);

        private static string? Validate(CreateCategoryTypeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.CategoryTypeCode))
                return "Kode tipe kategori wajib diisi.";

            if (string.IsNullOrWhiteSpace(request.CategoryTypeName))
                return "Nama tipe kategori wajib diisi.";

            if ((request.CategoryTypeCode?.Trim().Length ?? 0) > 50)
                return "Kode tipe kategori terlalu panjang. Batasnya 50 karakter.";

            if ((request.CategoryTypeName?.Trim().Length ?? 0) > 100)
                return "Nama tipe kategori terlalu panjang. Batasnya 100 karakter.";

            return null;
        }

        private static string NormalizeCode(string value) => value.Trim().ToUpperInvariant();

        private static string? NormalizeText(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public enum CategoryTypeStatus
    {
        Success = 0,
        NotFound = 1,
        Invalid = 2,
        DuplicateCode = 3
    }

    public sealed record CategoryTypeResult(CategoryTypeStatus Status, MstCategoryType? Entity, string Message);
}

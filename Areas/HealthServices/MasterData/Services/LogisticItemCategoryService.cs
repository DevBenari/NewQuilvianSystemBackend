using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    public enum LogisticItemCategoryStatus { Success, NotFound, Invalid, DuplicateCode }

    public sealed record LogisticItemCategoryResult(LogisticItemCategoryStatus Status, LogisticItemCategoryResponse? Item, string Message);

    /// <summary>
    /// Master kategori barang medis (MstMedicalItemCategory) dan kategori barang umum
    /// (MstGeneralItemCategory): daftar, pilihan, detail, tambah, ubah, aktif/nonaktif. Tidak ada hapus.
    /// </summary>
    public class LogisticItemCategoryService<T> where T : QuilvianSystemBackend.Models.IdentityModel, ILogisticItemCategory, new()
    {
        private const int DefaultPageSize = 25;
        private const int MaxPageSize = 100;

        private readonly ApplicationDbContext _db;
        private readonly string _label;

        public LogisticItemCategoryService(ApplicationDbContext db)
        {
            _db = db;
            _label = typeof(T) == typeof(MstMedicalItemCategory) ? "Kategori barang medis" : "Kategori barang umum";
        }

        public async Task<PagedResult<LogisticItemCategoryResponse>> GetPagedAsync(
            string? search, bool? isActive, int pageNumber, int pageSize, CancellationToken ct = default)
        {
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);

            var query = BaseQuery();
            if (!string.IsNullOrWhiteSpace(search))
            {
                var k = search.Trim().ToLower();
                query = query.Where(x => x.CategoryCode.ToLower().Contains(k) || x.CategoryName.ToLower().Contains(k));
            }
            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            var total = await query.CountAsync(ct);
            var rows = await query.OrderBy(x => x.CategoryName).ThenBy(x => x.CategoryCode)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(ct);

            return new PagedResult<LogisticItemCategoryResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = total,
                TotalPage = (int)Math.Ceiling(total / (double)pageSize),
                Items = rows.Select(ToResponse).ToList()
            };
        }

        public async Task<List<LogisticItemCategoryOptionResponse>> GetOptionsAsync(CancellationToken ct = default)
            => await BaseQuery().Where(x => x.IsActive).OrderBy(x => x.CategoryName)
                .Select(x => new LogisticItemCategoryOptionResponse { Id = x.Id, CategoryCode = x.CategoryCode, CategoryName = x.CategoryName })
                .ToListAsync(ct);

        public async Task<LogisticItemCategoryResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await BaseQuery().FirstOrDefaultAsync(x => x.Id == id, ct);
            return entity == null ? null : ToResponse(entity);
        }

        public async Task<LogisticItemCategoryResult> CreateAsync(SaveLogisticItemCategoryRequest request, Guid actor, CancellationToken ct = default)
        {
            var error = Validate(request);
            if (error != null)
                return new(LogisticItemCategoryStatus.Invalid, null, error);

            var code = request.CategoryCode.Trim().ToUpperInvariant();
            if (await CodeIsUsedAsync(code, null, ct))
                return new(LogisticItemCategoryStatus.DuplicateCode, null, DuplicateMessage(code));

            var entity = new T { Id = Guid.NewGuid(), CreateDateTime = DateTime.UtcNow, CreateBy = actor };
            Apply(entity, request, code);
            _db.Set<T>().Add(entity);
            await _db.SaveChangesAsync(ct);
            return new(LogisticItemCategoryStatus.Success, ToResponse(entity), $"{_label} berhasil ditambahkan.");
        }

        public async Task<LogisticItemCategoryResult> UpdateAsync(Guid id, SaveLogisticItemCategoryRequest request, Guid actor, CancellationToken ct = default)
        {
            var entity = await Tracked(id, ct);
            if (entity == null)
                return new(LogisticItemCategoryStatus.NotFound, null, NotFoundMessage);

            var error = Validate(request);
            if (error != null)
                return new(LogisticItemCategoryStatus.Invalid, null, error);

            var code = request.CategoryCode.Trim().ToUpperInvariant();
            if (await CodeIsUsedAsync(code, id, ct))
                return new(LogisticItemCategoryStatus.DuplicateCode, null, DuplicateMessage(code));

            Apply(entity, request, code);
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actor;
            await _db.SaveChangesAsync(ct);
            return new(LogisticItemCategoryStatus.Success, ToResponse(entity), $"{_label} berhasil diubah.");
        }

        public async Task<LogisticItemCategoryResult> UpdateStatusAsync(Guid id, bool isActive, Guid actor, CancellationToken ct = default)
        {
            var entity = await Tracked(id, ct);
            if (entity == null)
                return new(LogisticItemCategoryStatus.NotFound, null, NotFoundMessage);

            entity.IsActive = isActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actor;
            await _db.SaveChangesAsync(ct);
            return new(LogisticItemCategoryStatus.Success, ToResponse(entity),
                $"{_label} berhasil {(isActive ? "diaktifkan" : "dinonaktifkan")}.");
        }

        public static LogisticItemCategoryResponse ToResponse(T x) => new()
        {
            Id = x.Id,
            CategoryCode = x.CategoryCode,
            CategoryName = x.CategoryName,
            Description = x.Description,
            IsActive = x.IsActive,
            CreateDateTime = x.CreateDateTime,
            UpdateDateTime = x.UpdateDateTime
        };

        private string NotFoundMessage => $"{_label} tidak ditemukan.";

        private string DuplicateMessage(string code) => $"Kode {_label.ToLower()} {code} sudah dipakai data lain.";

        private IQueryable<T> BaseQuery() => _db.Set<T>().AsNoTracking().Where(x => !x.IsDelete && !x.IsCancel);

        private Task<T?> Tracked(Guid id, CancellationToken ct)
            => _db.Set<T>().FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && !x.IsCancel, ct);

        private Task<bool> CodeIsUsedAsync(string code, Guid? excludeId, CancellationToken ct)
        {
            var query = _db.Set<T>().AsNoTracking().Where(x => !x.IsDelete && x.CategoryCode.ToUpper() == code);
            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);
            return query.AnyAsync(ct);
        }

        private static string? Validate(SaveLogisticItemCategoryRequest r)
        {
            if (string.IsNullOrWhiteSpace(r.CategoryCode))
                return "Kode kategori wajib diisi.";
            if (string.IsNullOrWhiteSpace(r.CategoryName))
                return "Nama kategori wajib diisi.";
            if (r.CategoryCode.Trim().Length > 50)
                return "Kode kategori terlalu panjang. Batasnya 50 karakter.";
            if (r.CategoryName.Trim().Length > 150)
                return "Nama kategori terlalu panjang. Batasnya 150 karakter.";
            return null;
        }

        private static void Apply(T entity, SaveLogisticItemCategoryRequest r, string code)
        {
            entity.CategoryCode = code;
            entity.CategoryName = r.CategoryName.Trim();
            entity.Description = string.IsNullOrWhiteSpace(r.Description) ? null : r.Description.Trim();
            entity.IsActive = r.IsActive;
        }
    }
}

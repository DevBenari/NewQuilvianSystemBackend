using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Master bentuk sediaan (MstDosageForm): daftar, pilihan, detail, tambah, ubah, dan aktif/nonaktif.
    /// Tidak ada hapus; data yang tidak berlaku dinonaktifkan.
    /// </summary>
    public class DosageFormService
    {
        private const int DefaultPageSize = 25;
        private const int MaxPageSize = 100;
        private const string NotFoundMessage = "Bentuk sediaan tidak ditemukan.";

        private readonly ApplicationDbContext _dbContext;

        public DosageFormService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PagedResult<DosageFormResponse>> GetPagedAsync(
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
                    x.DosageFormCode.ToLower().Contains(keyword) ||
                    x.DosageFormName.ToLower().Contains(keyword) ||
                    x.LatinCode.ToLower().Contains(keyword));
            }

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            var totalData = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(x => x.DosageFormName)
                .ThenBy(x => x.DosageFormCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new DosageFormResponse
                {
                    Id = x.Id,
                    DosageFormCode = x.DosageFormCode,
                    DosageFormName = x.DosageFormName,
                    LatinCode = x.LatinCode,
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime,
                    UpdateDateTime = x.UpdateDateTime
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<DosageFormResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        public Task<List<DosageFormOptionResponse>> GetOptionsAsync(CancellationToken cancellationToken = default)
            => BaseQuery()
                .Where(x => x.IsActive)
                .OrderBy(x => x.DosageFormName)
                .Select(x => new DosageFormOptionResponse
                {
                    Id = x.Id,
                    DosageFormCode = x.DosageFormCode,
                    DosageFormName = x.DosageFormName,
                    LatinCode = x.LatinCode,
                })
                .ToListAsync(cancellationToken);

        public Task<MstDosageForm?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => BaseQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<DosageFormResult> CreateAsync(
            CreateDosageFormRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var validationMessage = Validate(request);
            if (validationMessage != null)
                return Failed(DosageFormStatus.Invalid, validationMessage);

            var code = NormalizeCode(request.DosageFormCode);
            if (await CodeIsUsedAsync(code, excludeId: null, cancellationToken))
                return Failed(DosageFormStatus.DuplicateCode, DuplicateCodeMessage(code));

            var entity = new MstDosageForm
            {
                Id = Guid.NewGuid(),
                DosageFormCode = code,
                DosageFormName = NormalizeText(request.DosageFormName) ?? string.Empty,
                LatinCode = NormalizeText(request.LatinCode) ?? string.Empty,
                IsActive = request.IsActive,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            _dbContext.Set<MstDosageForm>().Add(entity);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                // Penjaga terakhir: dua penyimpanan kode yang sama hampir bersamaan, index unik menolak salah satunya.
                _dbContext.Entry(entity).State = EntityState.Detached;
                return Failed(DosageFormStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return new DosageFormResult(DosageFormStatus.Success, entity, "Bentuk sediaan berhasil ditambahkan.");
        }

        public async Task<DosageFormResult> UpdateAsync(
            Guid id,
            UpdateDosageFormRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(DosageFormStatus.NotFound, NotFoundMessage);

            var validationMessage = Validate(request);
            if (validationMessage != null)
                return Failed(DosageFormStatus.Invalid, validationMessage);

            var code = NormalizeCode(request.DosageFormCode);
            if (await CodeIsUsedAsync(code, excludeId: id, cancellationToken))
                return Failed(DosageFormStatus.DuplicateCode, DuplicateCodeMessage(code));

            entity.DosageFormCode = code;
            entity.DosageFormName = NormalizeText(request.DosageFormName) ?? string.Empty;
            entity.LatinCode = NormalizeText(request.LatinCode) ?? string.Empty;
            entity.IsActive = request.IsActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return Failed(DosageFormStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return new DosageFormResult(DosageFormStatus.Success, entity, "Bentuk sediaan berhasil diubah.");
        }

        public async Task<DosageFormResult> UpdateStatusAsync(
            Guid id,
            bool isActive,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(DosageFormStatus.NotFound, NotFoundMessage);

            entity.IsActive = isActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new DosageFormResult(
                DosageFormStatus.Success,
                entity,
                isActive ? "Bentuk sediaan berhasil diaktifkan." : "Bentuk sediaan berhasil dinonaktifkan.");
        }

        public static DosageFormResponse ToResponse(MstDosageForm entity) => new()
        {
            Id = entity.Id,
            DosageFormCode = entity.DosageFormCode,
            DosageFormName = entity.DosageFormName,
            LatinCode = entity.LatinCode,
            IsActive = entity.IsActive,
            CreateDateTime = entity.CreateDateTime,
            UpdateDateTime = entity.UpdateDateTime
        };

        private IQueryable<MstDosageForm> BaseQuery()
            => _dbContext.Set<MstDosageForm>().AsNoTracking().Where(x => !x.IsDelete && !x.IsCancel);

        private Task<MstDosageForm?> TrackedAsync(Guid id, CancellationToken cancellationToken)
            => _dbContext.Set<MstDosageForm>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && !x.IsCancel, cancellationToken);

        private Task<bool> CodeIsUsedAsync(string code, Guid? excludeId, CancellationToken cancellationToken)
        {
            var query = _dbContext.Set<MstDosageForm>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.DosageFormCode.ToLower() == code.ToLower());

            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);

            return query.AnyAsync(cancellationToken);
        }

        private static string DuplicateCodeMessage(string code)
            => $"Kode bentuk sediaan {code} sudah dipakai data lain.";

        private static DosageFormResult Failed(DosageFormStatus status, string message) => new(status, null, message);

        private static string? Validate(CreateDosageFormRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.DosageFormCode))
                return "Kode bentuk sediaan wajib diisi.";

            if (string.IsNullOrWhiteSpace(request.DosageFormName))
                return "Nama bentuk sediaan wajib diisi.";

            if (string.IsNullOrWhiteSpace(request.LatinCode))
                return "Kode Latin wajib diisi.";

            if ((request.DosageFormCode?.Trim().Length ?? 0) > 50)
                return "Kode bentuk sediaan terlalu panjang. Batasnya 50 karakter.";

            if ((request.DosageFormName?.Trim().Length ?? 0) > 100)
                return "Nama bentuk sediaan terlalu panjang. Batasnya 100 karakter.";

            if ((request.LatinCode?.Trim().Length ?? 0) > 30)
                return "Kode Latin terlalu panjang. Batasnya 30 karakter.";

            return null;
        }

        private static string NormalizeCode(string value) => value.Trim().ToUpperInvariant();

        private static string? NormalizeText(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public enum DosageFormStatus
    {
        Success = 0,
        NotFound = 1,
        Invalid = 2,
        DuplicateCode = 3
    }

    public sealed record DosageFormResult(DosageFormStatus Status, MstDosageForm? Entity, string Message);
}

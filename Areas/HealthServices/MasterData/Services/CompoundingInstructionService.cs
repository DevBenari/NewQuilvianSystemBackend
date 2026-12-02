using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Master instruksi peracikan (MstCompoundingInstruction): daftar, pilihan, detail, tambah, ubah, dan aktif/nonaktif.
    /// Tidak ada hapus; data yang tidak berlaku dinonaktifkan.
    /// </summary>
    public class CompoundingInstructionService
    {
        private const int DefaultPageSize = 25;
        private const int MaxPageSize = 100;
        private const string NotFoundMessage = "Instruksi peracikan tidak ditemukan.";

        private readonly ApplicationDbContext _dbContext;

        public CompoundingInstructionService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<PagedResult<CompoundingInstructionResponse>> GetPagedAsync(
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
                    x.InstructionCode.ToLower().Contains(keyword) ||
                    (x.LatinCode != null && x.LatinCode.ToLower().Contains(keyword)) ||
                    x.InstructionName.ToLower().Contains(keyword) ||
                    (x.Description != null && x.Description.ToLower().Contains(keyword)));
            }

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            var totalData = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderBy(x => x.InstructionName)
                .ThenBy(x => x.InstructionCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new CompoundingInstructionResponse
                {
                    Id = x.Id,
                    InstructionCode = x.InstructionCode,
                    LatinCode = x.LatinCode,
                    InstructionName = x.InstructionName,
                    Description = x.Description,
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime,
                    UpdateDateTime = x.UpdateDateTime
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<CompoundingInstructionResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };
        }

        public Task<List<CompoundingInstructionOptionResponse>> GetOptionsAsync(CancellationToken cancellationToken = default)
            => BaseQuery()
                .Where(x => x.IsActive)
                .OrderBy(x => x.InstructionName)
                .Select(x => new CompoundingInstructionOptionResponse
                {
                    Id = x.Id,
                    InstructionCode = x.InstructionCode,
                    InstructionName = x.InstructionName,
                    LatinCode = x.LatinCode,
                })
                .ToListAsync(cancellationToken);

        public Task<MstCompoundingInstruction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => BaseQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<CompoundingInstructionResult> CreateAsync(
            CreateCompoundingInstructionRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var validationMessage = Validate(request);
            if (validationMessage != null)
                return Failed(CompoundingInstructionStatus.Invalid, validationMessage);

            var code = NormalizeCode(request.InstructionCode);
            if (await CodeIsUsedAsync(code, excludeId: null, cancellationToken))
                return Failed(CompoundingInstructionStatus.DuplicateCode, DuplicateCodeMessage(code));

            var entity = new MstCompoundingInstruction
            {
                Id = Guid.NewGuid(),
                InstructionCode = code,
                LatinCode = NormalizeText(request.LatinCode),
                InstructionName = NormalizeText(request.InstructionName) ?? string.Empty,
                Description = NormalizeText(request.Description),
                IsActive = request.IsActive,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            _dbContext.Set<MstCompoundingInstruction>().Add(entity);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                // Penjaga terakhir: dua penyimpanan kode yang sama hampir bersamaan, index unik menolak salah satunya.
                _dbContext.Entry(entity).State = EntityState.Detached;
                return Failed(CompoundingInstructionStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return new CompoundingInstructionResult(CompoundingInstructionStatus.Success, entity, "Instruksi peracikan berhasil ditambahkan.");
        }

        public async Task<CompoundingInstructionResult> UpdateAsync(
            Guid id,
            UpdateCompoundingInstructionRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(CompoundingInstructionStatus.NotFound, NotFoundMessage);

            var validationMessage = Validate(request);
            if (validationMessage != null)
                return Failed(CompoundingInstructionStatus.Invalid, validationMessage);

            var code = NormalizeCode(request.InstructionCode);
            if (await CodeIsUsedAsync(code, excludeId: id, cancellationToken))
                return Failed(CompoundingInstructionStatus.DuplicateCode, DuplicateCodeMessage(code));

            entity.InstructionCode = code;
            entity.LatinCode = NormalizeText(request.LatinCode);
            entity.InstructionName = NormalizeText(request.InstructionName) ?? string.Empty;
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
                return Failed(CompoundingInstructionStatus.DuplicateCode, DuplicateCodeMessage(code));
            }

            return new CompoundingInstructionResult(CompoundingInstructionStatus.Success, entity, "Instruksi peracikan berhasil diubah.");
        }

        public async Task<CompoundingInstructionResult> UpdateStatusAsync(
            Guid id,
            bool isActive,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(CompoundingInstructionStatus.NotFound, NotFoundMessage);

            entity.IsActive = isActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new CompoundingInstructionResult(
                CompoundingInstructionStatus.Success,
                entity,
                isActive ? "Instruksi peracikan berhasil diaktifkan." : "Instruksi peracikan berhasil dinonaktifkan.");
        }

        public static CompoundingInstructionResponse ToResponse(MstCompoundingInstruction entity) => new()
        {
            Id = entity.Id,
            InstructionCode = entity.InstructionCode,
            LatinCode = entity.LatinCode,
            InstructionName = entity.InstructionName,
            Description = entity.Description,
            IsActive = entity.IsActive,
            CreateDateTime = entity.CreateDateTime,
            UpdateDateTime = entity.UpdateDateTime
        };

        private IQueryable<MstCompoundingInstruction> BaseQuery()
            => _dbContext.Set<MstCompoundingInstruction>().AsNoTracking().Where(x => !x.IsDelete && !x.IsCancel);

        private Task<MstCompoundingInstruction?> TrackedAsync(Guid id, CancellationToken cancellationToken)
            => _dbContext.Set<MstCompoundingInstruction>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && !x.IsCancel, cancellationToken);

        private Task<bool> CodeIsUsedAsync(string code, Guid? excludeId, CancellationToken cancellationToken)
        {
            var query = _dbContext.Set<MstCompoundingInstruction>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.InstructionCode.ToLower() == code.ToLower());

            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);

            return query.AnyAsync(cancellationToken);
        }

        private static string DuplicateCodeMessage(string code)
            => $"Kode instruksi peracikan {code} sudah dipakai data lain.";

        private static CompoundingInstructionResult Failed(CompoundingInstructionStatus status, string message) => new(status, null, message);

        private static string? Validate(CreateCompoundingInstructionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.InstructionCode))
                return "Kode instruksi wajib diisi.";

            if (string.IsNullOrWhiteSpace(request.InstructionName))
                return "Nama instruksi wajib diisi.";

            if ((request.InstructionCode?.Trim().Length ?? 0) > 50)
                return "Kode instruksi terlalu panjang. Batasnya 50 karakter.";

            if ((request.LatinCode?.Trim().Length ?? 0) > 30)
                return "Kode Latin terlalu panjang. Batasnya 30 karakter.";

            if ((request.InstructionName?.Trim().Length ?? 0) > 150)
                return "Nama instruksi terlalu panjang. Batasnya 150 karakter.";

            if ((request.Description?.Trim().Length ?? 0) > 500)
                return "Deskripsi terlalu panjang. Batasnya 500 karakter.";

            return null;
        }

        private static string NormalizeCode(string value) => value.Trim().ToUpperInvariant();

        private static string? NormalizeText(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public enum CompoundingInstructionStatus
    {
        Success = 0,
        NotFound = 1,
        Invalid = 2,
        DuplicateCode = 3
    }

    public sealed record CompoundingInstructionResult(CompoundingInstructionStatus Status, MstCompoundingInstruction? Entity, string Message);
}

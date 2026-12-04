using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>Ciri satu jenis barang persediaan bukan obat.</summary>
    public sealed record LogisticItemKind(string ItemType, string CategoryTypeCode, string Label, string SequenceKey, string CodePrefix)
    {
        public static readonly LogisticItemKind Medical = new("MEDICAL", MstCategoryType.MedicalCode, "Barang medis", "MST_MEDICAL_ITEM", "BMD-RSMMC");
        public static readonly LogisticItemKind General = new("GENERAL", MstCategoryType.GeneralCode, "Barang umum", "MST_GENERAL_ITEM", "BUM-RSMMC");
    }

    public enum LogisticItemStatus { Success, NotFound, Invalid }

    public sealed record LogisticItemResult(LogisticItemStatus Status, LogisticItemResponse? Item, string Message);

    /// <summary>
    /// Master barang medis (MstMedicalItem) dan barang umum (MstGeneralItem): daftar, ringkasan,
    /// pilihan, detail, tambah, ubah, aktif/nonaktif. Tidak ada hapus.
    /// </summary>
    public class LogisticItemService<T> where T : QuilvianSystemBackend.Models.IdentityModel, ILogisticItem, new()
    {
        private const int DefaultPageSize = 25;
        private const int MaxPageSize = 100;
        private const int CodeDigits = 5;

        private static readonly HashSet<string> SterilityValues = new(StringComparer.OrdinalIgnoreCase) { "STERILE", "NON_STERILE" };
        private static readonly HashSet<string> ReuseValues = new(StringComparer.OrdinalIgnoreCase) { "SINGLE_USE", "REUSABLE" };

        private readonly ApplicationDbContext _db;
        private readonly NumberSeriesAllocator _allocator;
        private readonly LogisticItemKind _kind;

        public LogisticItemService(ApplicationDbContext db, NumberSeriesAllocator allocator)
        {
            _db = db;
            _allocator = allocator;
            _kind = typeof(T) == typeof(MstMedicalItem) ? LogisticItemKind.Medical : LogisticItemKind.General;
        }

        public LogisticItemKind Kind => _kind;

        public async Task<PagedResult<LogisticItemResponse>> GetPagedAsync(
            string? search, Guid? itemCategoryId, bool? isActive, int pageNumber, int pageSize, CancellationToken ct = default)
        {
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? DefaultPageSize : Math.Min(pageSize, MaxPageSize);

            var query = Filter(BaseQuery(), search, itemCategoryId, isActive);
            var total = await query.CountAsync(ct);
            var rows = await WithReferences(query)
                .OrderBy(x => x.ItemName).ThenBy(x => x.ItemCode)
                .Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<LogisticItemResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = total,
                TotalPage = (int)Math.Ceiling(total / (double)pageSize),
                Items = rows.Select(ToResponse).ToList()
            };
        }

        public async Task<LogisticItemSummaryResponse> GetSummaryAsync(string? search, Guid? itemCategoryId, CancellationToken ct = default)
        {
            var query = Filter(BaseQuery(), search, itemCategoryId, null);
            var total = await query.CountAsync(ct);
            var active = await query.CountAsync(x => x.IsActive, ct);
            return new LogisticItemSummaryResponse { Total = total, Active = active, Inactive = total - active };
        }

        public async Task<List<LogisticItemOptionResponse>> GetOptionsAsync(string? search, CancellationToken ct = default)
        {
            var rows = await WithReferences(Filter(BaseQuery(), search, null, true))
                .OrderBy(x => x.ItemName).Take(50).ToListAsync(ct);
            return rows.Select(x => new LogisticItemOptionResponse
            {
                Id = x.Id,
                ItemCode = x.ItemCode,
                ItemName = x.ItemName,
                BaseUnitMeasurementId = x.BaseUnitMeasurementId,
                BaseUnitMeasurementName = x.BaseUnitMeasurement?.MeasurementName,
                RequiresBatchNumber = x is MstMedicalItem m && m.IsBatchTracked,
                RequiresExpiryDate = x.IsExpiryDateTracked
            }).ToList();
        }

        public async Task<LogisticItemResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var entity = await WithReferences(BaseQuery()).FirstOrDefaultAsync(x => x.Id == id, ct);
            return entity == null ? null : ToResponse(entity);
        }

        public async Task<LogisticItemResult> CreateAsync(SaveLogisticItemRequest request, Guid actor, CancellationToken ct = default)
        {
            var error = await ValidateAsync(request, ct);
            if (error != null)
                return new(LogisticItemStatus.Invalid, null, error);

            string code;
            try
            {
                code = await _allocator.AllocateAsync(new NumberAllocationRequest(
                    SequenceKey: _kind.SequenceKey,
                    Prefix: _kind.CodePrefix,
                    ResetPolicy: NumberSeriesResetPolicies.Never,
                    SequenceDigits: CodeDigits,
                    ActorUserId: actor,
                    Instant: DateTimeOffset.UtcNow), ct);
            }
            catch (NumberSeriesAllocationException)
            {
                return new(LogisticItemStatus.Invalid, null, $"Kode {_kind.Label.ToLower()} gagal diterbitkan. Hubungi administrator sistem.");
            }

            var entity = new T { Id = Guid.NewGuid(), ItemCode = code, CreateDateTime = DateTime.UtcNow, CreateBy = actor };
            Apply(entity, request);
            _db.Set<T>().Add(entity);
            await _db.SaveChangesAsync(ct);

            return new(LogisticItemStatus.Success, await GetByIdAsync(entity.Id, ct), $"{_kind.Label} berhasil ditambahkan.");
        }

        public async Task<LogisticItemResult> UpdateAsync(Guid id, SaveLogisticItemRequest request, Guid actor, CancellationToken ct = default)
        {
            var entity = await Tracked(id, ct);
            if (entity == null)
                return new(LogisticItemStatus.NotFound, null, NotFoundMessage);

            var error = await ValidateAsync(request, ct);
            if (error != null)
                return new(LogisticItemStatus.Invalid, null, error);

            Apply(entity, request);
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actor;
            await _db.SaveChangesAsync(ct);

            return new(LogisticItemStatus.Success, await GetByIdAsync(id, ct), $"{_kind.Label} berhasil diubah.");
        }

        public async Task<LogisticItemResult> UpdateStatusAsync(Guid id, bool isActive, Guid actor, CancellationToken ct = default)
        {
            var entity = await Tracked(id, ct);
            if (entity == null)
                return new(LogisticItemStatus.NotFound, null, NotFoundMessage);

            entity.IsActive = isActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actor;
            await _db.SaveChangesAsync(ct);

            return new(LogisticItemStatus.Success, await GetByIdAsync(id, ct),
                $"{_kind.Label} berhasil {(isActive ? "diaktifkan" : "dinonaktifkan")}.");
        }

        private string NotFoundMessage => $"{_kind.Label} tidak ditemukan.";

        private IQueryable<T> BaseQuery() => _db.Set<T>().AsNoTracking().Where(x => !x.IsDelete && !x.IsCancel);

        private static IQueryable<T> WithReferences(IQueryable<T> query)
            => query.Include("ItemCategory").Include("BaseUnitMeasurement").Include("Manufacturer");

        private Task<T?> Tracked(Guid id, CancellationToken ct)
            => _db.Set<T>().FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && !x.IsCancel, ct);

        private static IQueryable<T> Filter(IQueryable<T> query, string? search, Guid? categoryId, bool? isActive)
        {
            if (!string.IsNullOrWhiteSpace(search))
            {
                var k = search.Trim().ToLower();
                query = query.Where(x =>
                    x.ItemCode.ToLower().Contains(k) ||
                    x.ItemName.ToLower().Contains(k) ||
                    (x.BrandName != null && x.BrandName.ToLower().Contains(k)) ||
                    (x.ItemSpecification != null && x.ItemSpecification.ToLower().Contains(k)));
            }

            if (categoryId.HasValue)
                query = query.Where(x => x.ItemCategoryId == categoryId.Value);

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            return query;
        }

        /// <summary>Validasi isian dan rujukan. Kategori wajib bertipe sesuai jenis barang.</summary>
        public async Task<string?> ValidateAsync(SaveLogisticItemRequest r, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(r.ItemName))
                return "Nama barang wajib diisi.";
            if (r.ItemCategoryId == Guid.Empty)
                return "Kategori barang wajib dipilih.";
            if (r.BaseUnitMeasurementId == Guid.Empty)
                return "Satuan dasar wajib dipilih.";

            if (_kind == LogisticItemKind.Medical)
            {
                if (!string.IsNullOrWhiteSpace(r.SterilityStatus) && !SterilityValues.Contains(r.SterilityStatus.Trim()))
                    return "Status Sterilisasi tidak dikenal. Pilih Steril atau Non-steril.";
                if (!string.IsNullOrWhiteSpace(r.ReuseType) && !ReuseValues.Contains(r.ReuseType.Trim()))
                    return "Jenis Penggunaan tidak dikenal. Pilih Sekali Pakai atau Dapat Digunakan Ulang.";
                if (string.Equals(r.ReuseType?.Trim(), "REUSABLE", StringComparison.OrdinalIgnoreCase) && (r.MaxUsageCount ?? 0) < 1)
                    return "Maksimal penggunaan wajib diisi (minimal 1) untuk barang yang dapat digunakan ulang.";
            }

            // Kategori diambil dari master kategori jenis barang ini sendiri, bukan kategori obat.
            var categoryExists = _kind == LogisticItemKind.Medical
                ? await _db.Set<MstMedicalItemCategory>().AsNoTracking().AnyAsync(c => c.Id == r.ItemCategoryId && !c.IsDelete && c.IsActive, ct)
                : await _db.Set<MstGeneralItemCategory>().AsNoTracking().AnyAsync(c => c.Id == r.ItemCategoryId && !c.IsDelete && c.IsActive, ct);
            if (!categoryExists)
                return $"Kategori {_kind.Label.ToLower()} tidak ditemukan atau tidak aktif.";

            if (!await _db.Set<MstMeasurement>().AsNoTracking().AnyAsync(m => m.Id == r.BaseUnitMeasurementId && !m.IsDelete && m.IsActive, ct))
                return "Satuan dasar tidak ditemukan atau tidak aktif.";

            if (r.ManufacturerId.HasValue && r.ManufacturerId != Guid.Empty &&
                !await _db.Set<MstManufacturer>().AsNoTracking().AnyAsync(m => m.Id == r.ManufacturerId && !m.IsDelete, ct))
                return "Produsen tidak ditemukan.";

            return null;
        }

        public static void Apply(T entity, SaveLogisticItemRequest r)
        {
            entity.ItemName = r.ItemName.Trim();
            entity.ItemCategoryId = r.ItemCategoryId;
            entity.BaseUnitMeasurementId = r.BaseUnitMeasurementId;
            entity.BrandName = Text(r.BrandName);
            entity.ManufacturerId = r.ManufacturerId == Guid.Empty ? null : r.ManufacturerId;
            entity.ItemSpecification = Text(r.ItemSpecification);
            entity.ItemSize = Text(r.ItemSize);
            entity.IsExpiryDateTracked = r.IsExpiryDateTracked;
            entity.StorageInstruction = Text(r.StorageInstruction);
            entity.Description = Text(r.Description);
            entity.IsActive = r.IsActive;

            if (entity is MstMedicalItem medical)
            {
                medical.DistributionPermitNumber = Text(r.DistributionPermitNumber);
                medical.SterilityStatus = Text(r.SterilityStatus)?.ToUpperInvariant();
                medical.ReuseType = Text(r.ReuseType)?.ToUpperInvariant();
                medical.MaxUsageCount = medical.ReuseType == "REUSABLE" ? r.MaxUsageCount : null;
                medical.IsBatchTracked = r.IsBatchTracked;
            }
        }

        public LogisticItemResponse ToResponse(T x)
        {
            var medical = x as MstMedicalItem;
            return new LogisticItemResponse
            {
                Id = x.Id,
                ItemType = _kind.ItemType,
                ItemCode = x.ItemCode,
                ItemName = x.ItemName,
                ItemCategoryId = x.ItemCategoryId,
                ItemCategoryName = x.ItemCategoryName,
                BaseUnitMeasurementId = x.BaseUnitMeasurementId,
                BaseUnitMeasurementName = x.BaseUnitMeasurement?.MeasurementName,
                BrandName = x.BrandName,
                ManufacturerId = x.ManufacturerId,
                ManufacturerName = x.Manufacturer?.ManufacturerName,
                ItemSpecification = x.ItemSpecification,
                ItemSize = x.ItemSize,
                DistributionPermitNumber = medical?.DistributionPermitNumber,
                SterilityStatus = medical?.SterilityStatus,
                ReuseType = medical?.ReuseType,
                MaxUsageCount = medical?.MaxUsageCount,
                IsBatchTracked = medical?.IsBatchTracked ?? false,
                IsExpiryDateTracked = x.IsExpiryDateTracked,
                StorageInstruction = x.StorageInstruction,
                Description = x.Description,
                IsActive = x.IsActive,
                CreateDateTime = x.CreateDateTime,
                UpdateDateTime = x.UpdateDateTime
            };
        }

        private static string? Text(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}

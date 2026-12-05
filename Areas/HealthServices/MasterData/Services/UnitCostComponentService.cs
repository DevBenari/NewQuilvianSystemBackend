using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Repositories.Configurations.HealthServices;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Master komponen Unit Cost (<see cref="MstUnitCostComponent"/>): daftar, ringkasan, metadata filter,
    /// pilihan, detail, tambah, ubah, dan aktif/nonaktif. Tidak ada hapus; komponen yang tidak berlaku
    /// dinonaktifkan dan tetap terbaca di daftar maupun detail.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Kode <c>UC-RSMMC-00001</c> diterbitkan oleh <see cref="NumberSeriesAllocator"/> (QBE-CODE-002/003/006):
    /// atomik di bawah advisory lock, tanpa Count/Max+1, dan nomor yang terbit lalu batal disimpan hangus
    /// (tidak dipakai ulang). Index unik pada kode adalah penjaga terakhir (QBE-CODE-005); index unik pada nama
    /// menutup celah dua simpan bersamaan dengan nama yang sama.
    /// </para>
    /// <para>
    /// Semua kueri baca memakai <c>AsNoTracking</c> dan proyeksi kolom; nama pembuat/pengubah dibaca
    /// dalam satu kueri per halaman, bukan per baris.
    /// </para>
    /// </remarks>
    public class UnitCostComponentService
    {
        public const string TableName = "MstUnitCostComponent";

        private const string SequenceKey = "MST_UNIT_COST_COMPONENT";
        private const string NumberPrefix = "UC-RSMMC";
        private const int SequenceDigits = 5;

        private const int DefaultPageSize = 25;
        private const int MaxPageSize = 100;
        private const int DefaultOptionLimit = 100;
        private const int MaxOptionLimit = 500;

        private const int NameMaxLength = 150;
        private const int DescriptionMaxLength = 250;

        private const string NotFoundMessage = "Komponen Unit Cost tidak ditemukan.";

        private static readonly IReadOnlyDictionary<string, string> SortWhitelist =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["unitCostComponentCode"] = "Kode komponen",
                ["unitCostComponentName"] = "Nama komponen",
                ["createDateTime"] = "Tanggal pembuatan",
                ["updateDateTime"] = "Tanggal update terakhir",
                ["isActive"] = "Status aktif"
            };

        private readonly ApplicationDbContext _dbContext;
        private readonly NumberSeriesAllocator _numberSeriesAllocator;

        public UnitCostComponentService(
            ApplicationDbContext dbContext,
            NumberSeriesAllocator numberSeriesAllocator)
        {
            _dbContext = dbContext;
            _numberSeriesAllocator = numberSeriesAllocator;
        }

        // ---------------------------------------------------------------- baca

        public async Task<UnitCostComponentListResult> GetPagedAsync(
            UnitCostComponentListQuery query,
            CancellationToken cancellationToken = default)
        {
            query ??= new UnitCostComponentListQuery();

            var dateRange = ResolveDateRange(query.StartDate, query.EndDate, query.CustomPeriod);
            if (!dateRange.IsValid)
                return UnitCostComponentListResult.Invalid(dateRange.ErrorMessage!);

            var sortBy = string.IsNullOrWhiteSpace(query.SortBy) ? "createDateTime" : query.SortBy.Trim();
            if (!SortWhitelist.ContainsKey(sortBy))
                return UnitCostComponentListResult.Invalid(
                    $"sortBy tidak dikenali. Pilihan: {string.Join(", ", SortWhitelist.Keys)}.");

            var sortDirection = string.IsNullOrWhiteSpace(query.SortDirection) ? "desc" : query.SortDirection.Trim();
            if (!sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase) &&
                !sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase))
                return UnitCostComponentListResult.Invalid("sortDirection hanya boleh asc atau desc.");

            var pageSize = query.PageSize < 1 ? DefaultPageSize : Math.Min(query.PageSize, MaxPageSize);
            // Batas atas mencegah overflow pada (pageNumber - 1) * pageSize; halaman di luar data memulangkan daftar kosong.
            var pageNumber = query.PageNumber < 1 ? 1 : Math.Min(query.PageNumber, int.MaxValue / pageSize);

            var source = BaseQuery();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.Trim().ToLower();
                source = source.Where(x =>
                    x.UnitCostComponentCode.ToLower().Contains(keyword) ||
                    x.UnitCostComponentName.ToLower().Contains(keyword));
            }

            if (query.IsActive.HasValue)
                source = source.Where(x => x.IsActive == query.IsActive.Value);

            if (dateRange.StartUtc.HasValue)
                source = source.Where(x => x.CreateDateTime >= dateRange.StartUtc.Value);

            if (dateRange.EndExclusiveUtc.HasValue)
                source = source.Where(x => x.CreateDateTime < dateRange.EndExclusiveUtc.Value);

            var totalData = await source.CountAsync(cancellationToken);

            var rows = totalData == 0
                ? new List<UnitCostComponentRow>()
                : await ApplySorting(source, sortBy, sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase))
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(RowProjection)
                    .ToListAsync(cancellationToken);

            var actorNames = await GetActorNameMapAsync(
                rows.Select(x => x.CreateBy).Concat(rows.Select(x => x.UpdateBy)),
                cancellationToken);

            return UnitCostComponentListResult.Ok(new PagedResult<UnitCostComponentResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = rows.Select(x => Fill(new UnitCostComponentResponse(), x, actorNames)).ToList()
            });
        }

        /// <summary>Total, aktif, nonaktif dalam satu kueri GROUP BY.</summary>
        public async Task<UnitCostComponentSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken = default)
        {
            var counts = await BaseQuery()
                .GroupBy(x => x.IsActive)
                .Select(g => new { IsActive = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            var active = counts.Where(x => x.IsActive).Sum(x => x.Count);
            var inactive = counts.Where(x => !x.IsActive).Sum(x => x.Count);

            return new UnitCostComponentSummaryResponse
            {
                TotalUnitCostComponent = active + inactive,
                ActiveUnitCostComponent = active,
                InactiveUnitCostComponent = inactive
            };
        }

        /// <summary>
        /// Pilihan untuk kotak pilihan. Bawaan hanya komponen aktif (komponen nonaktif tidak boleh dipilih);
        /// <paramref name="includeInactive"/> hanya untuk menampilkan ulang nilai lama yang sudah tersimpan.
        /// </summary>
        public Task<List<UnitCostComponentOptionResponse>> GetOptionsAsync(
            string? search,
            bool includeInactive,
            int limit,
            CancellationToken cancellationToken = default)
        {
            var take = limit < 1 ? DefaultOptionLimit : Math.Min(limit, MaxOptionLimit);
            var source = BaseQuery();

            if (!includeInactive)
                source = source.Where(x => x.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                source = source.Where(x =>
                    x.UnitCostComponentCode.ToLower().Contains(keyword) ||
                    x.UnitCostComponentName.ToLower().Contains(keyword));
            }

            return source
                .OrderBy(x => x.UnitCostComponentName)
                .ThenBy(x => x.UnitCostComponentCode)
                .Take(take)
                .Select(x => new UnitCostComponentOptionResponse
                {
                    Id = x.Id,
                    UnitCostComponentCode = x.UnitCostComponentCode,
                    UnitCostComponentName = x.UnitCostComponentName,
                    IsActive = x.IsActive
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<UnitCostComponentDetailResponse?> GetDetailAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var row = await BaseQuery()
                .Where(x => x.Id == id)
                .Select(RowProjection)
                .FirstOrDefaultAsync(cancellationToken);

            if (row == null)
                return null;

            var actorNames = await GetActorNameMapAsync(new[] { row.CreateBy, row.UpdateBy }, cancellationToken);
            return Fill(new UnitCostComponentDetailResponse(), row, actorNames);
        }

        public UnitCostComponentFilterMetadataResponse GetFilterMetadata() => new()
        {
            DefaultFilter = new UnitCostComponentDefaultFilterResponse { PageSize = DefaultPageSize },
            StatusOptions = new List<UnitCostComponentStatusOptionResponse>
            {
                new() { Value = "true", Label = "Aktif" },
                new() { Value = "false", Label = "Nonaktif" }
            },
            CustomPeriods = BuildCustomPeriodOptions(),
            SortOptions = SortWhitelist
                .Select(x => new UnitCostComponentSortOptionResponse { Value = x.Key, Label = x.Value })
                .ToList(),
            SortDirections = new List<string> { "asc", "desc" },
            PageSizeOptions = new List<int> { 10, 25, 50, 100 },
            QueryParameters = BuildQueryParameterInfo(),
            CreateFields = BuildFieldMetadata(isUpdate: false),
            UpdateFields = BuildFieldMetadata(isUpdate: true)
        };

        // ---------------------------------------------------------------- tulis

        /// <summary>
        /// Tambah komponen. Urutan: validasi → cek nama ganda (juga memastikan tabel sudah ada, sehingga nomor
        /// tidak terbakar ketika skema belum dimigrasi) → terbitkan kode → simpan.
        /// </summary>
        public async Task<UnitCostComponentResult> CreateAsync(
            CreateUnitCostComponentRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            if (actorUserId == Guid.Empty)
                return Failed(UnitCostComponentOutcome.Unauthenticated, "Sesi pengguna tidak dikenali. Silakan masuk ulang.");

            var name = NormalizeText(request?.UnitCostComponentName);
            var description = NormalizeText(request?.Description);

            var validationMessage = Validate(name, description);
            if (validationMessage != null)
                return Failed(UnitCostComponentOutcome.Invalid, validationMessage);

            if (await NameIsUsedAsync(name!, excludeId: null, cancellationToken))
                return Failed(UnitCostComponentOutcome.DuplicateName, DuplicateNameMessage(name!));

            string code;
            try
            {
                code = await _numberSeriesAllocator.AllocateAsync(
                    new NumberAllocationRequest(
                        SequenceKey: SequenceKey,
                        Prefix: NumberPrefix,
                        ResetPolicy: NumberSeriesResetPolicies.Never,
                        SequenceDigits: SequenceDigits,
                        ActorUserId: actorUserId,
                        Instant: DateTimeOffset.UtcNow),
                    cancellationToken);
            }
            catch (NumberSeriesAllocationException ex)
            {
                return Failed(UnitCostComponentOutcome.CodeAllocationFailed,
                    $"Kode komponen Unit Cost gagal diterbitkan: {ex.Message}");
            }

            var entity = new MstUnitCostComponent
            {
                Id = Guid.NewGuid(),
                UnitCostComponentCode = code,
                UnitCostComponentName = name!,
                Description = description,
                IsActive = request!.IsActive,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            _dbContext.Set<MstUnitCostComponent>().Add(entity);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                // Nomor sudah terbit dan kini hangus (tidak dipakai ulang). Penyebab yang paling mungkin: komponen lain
                // dengan nama yang sama tersimpan bersamaan setelah lolos cek nama di atas → index unik nama menolak.
                _dbContext.Entry(entity).State = EntityState.Detached;
                if (IsUniqueViolation(ex, MstUnitCostComponentConfiguration.NameUniqueIndexName))
                    return Failed(UnitCostComponentOutcome.DuplicateName, DuplicateNameMessage(name!));

                return Failed(UnitCostComponentOutcome.Conflict,
                    "Komponen Unit Cost gagal disimpan karena bentrok dengan data lain. Muat ulang lalu coba lagi.");
            }

            return Succeeded(entity, "Komponen Unit Cost berhasil ditambahkan.");
        }

        /// <summary>Ubah nama, deskripsi, dan (bila dikirim) status. Kode, ID, dan Create* tidak tersentuh.</summary>
        public async Task<UnitCostComponentResult> UpdateAsync(
            Guid id,
            UpdateUnitCostComponentRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            if (actorUserId == Guid.Empty)
                return Failed(UnitCostComponentOutcome.Unauthenticated, "Sesi pengguna tidak dikenali. Silakan masuk ulang.");

            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(UnitCostComponentOutcome.NotFound, NotFoundMessage);

            var name = NormalizeText(request?.UnitCostComponentName);
            var description = NormalizeText(request?.Description);

            var validationMessage = Validate(name, description);
            if (validationMessage != null)
                return Failed(UnitCostComponentOutcome.Invalid, validationMessage);

            if (await NameIsUsedAsync(name!, excludeId: id, cancellationToken))
                return Failed(UnitCostComponentOutcome.DuplicateName, DuplicateNameMessage(name!));

            entity.UnitCostComponentName = name!;
            entity.Description = description;
            if (request!.IsActive.HasValue)
                entity.IsActive = request.IsActive.Value;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                if (IsUniqueViolation(ex, MstUnitCostComponentConfiguration.NameUniqueIndexName))
                    return Failed(UnitCostComponentOutcome.DuplicateName, DuplicateNameMessage(name!));

                return Failed(UnitCostComponentOutcome.Conflict,
                    "Komponen Unit Cost gagal diubah karena bentrok dengan data lain. Muat ulang lalu coba lagi.");
            }

            return Succeeded(entity, "Komponen Unit Cost berhasil diubah.");
        }

        /// <summary>Aktif/nonaktif. Nonaktif tidak menghapus data; komponen hanya tidak muncul di pilihan.</summary>
        public async Task<UnitCostComponentResult> UpdateStatusAsync(
            Guid id,
            bool isActive,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            if (actorUserId == Guid.Empty)
                return Failed(UnitCostComponentOutcome.Unauthenticated, "Sesi pengguna tidak dikenali. Silakan masuk ulang.");

            var entity = await TrackedAsync(id, cancellationToken);
            if (entity == null)
                return Failed(UnitCostComponentOutcome.NotFound, NotFoundMessage);

            entity.IsActive = isActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return Succeeded(entity, isActive
                ? "Komponen Unit Cost berhasil diaktifkan."
                : "Komponen Unit Cost berhasil dinonaktifkan.");
        }

        // ---------------------------------------------------------------- bantu

        private IQueryable<MstUnitCostComponent> BaseQuery()
            => _dbContext.Set<MstUnitCostComponent>().AsNoTracking().Where(x => !x.IsDelete && !x.IsCancel);

        private Task<MstUnitCostComponent?> TrackedAsync(Guid id, CancellationToken cancellationToken)
            => _dbContext.Set<MstUnitCostComponent>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && !x.IsCancel, cancellationToken);

        /// <summary>
        /// Nama unik tanpa membedakan huruf besar/kecil di antara data yang belum dihapus, aktif maupun
        /// nonaktif — sama dengan aturan nama pada Kategori Tarif. Index unik nama di database (perbandingan
        /// persis) adalah penjaga terakhir untuk simpan bersamaan; pengecekan ini yang menolak beda huruf saja.
        /// </summary>
        private Task<bool> NameIsUsedAsync(string name, Guid? excludeId, CancellationToken cancellationToken)
        {
            var normalized = name.ToLower();
            var query = _dbContext.Set<MstUnitCostComponent>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.UnitCostComponentName.ToLower() == normalized);

            if (excludeId.HasValue)
                query = query.Where(x => x.Id != excludeId.Value);

            return query.AnyAsync(cancellationToken);
        }

        private static IQueryable<MstUnitCostComponent> ApplySorting(
            IQueryable<MstUnitCostComponent> query,
            string sortBy,
            bool descending)
        {
            // Id sebagai pemutus seri supaya urutan stabil antarhalaman.
            IOrderedQueryable<MstUnitCostComponent> ordered = sortBy.ToLowerInvariant() switch
            {
                "unitcostcomponentcode" => descending
                    ? query.OrderByDescending(x => x.UnitCostComponentCode)
                    : query.OrderBy(x => x.UnitCostComponentCode),
                "unitcostcomponentname" => descending
                    ? query.OrderByDescending(x => x.UnitCostComponentName)
                    : query.OrderBy(x => x.UnitCostComponentName),
                "updatedatetime" => descending
                    ? query.OrderByDescending(x => x.UpdateDateTime)
                    : query.OrderBy(x => x.UpdateDateTime),
                "isactive" => descending
                    ? query.OrderByDescending(x => x.IsActive).ThenBy(x => x.UnitCostComponentName)
                    : query.OrderBy(x => x.IsActive).ThenBy(x => x.UnitCostComponentName),
                _ => descending
                    ? query.OrderByDescending(x => x.CreateDateTime)
                    : query.OrderBy(x => x.CreateDateTime)
            };

            return ordered.ThenBy(x => x.Id);
        }

        private static readonly System.Linq.Expressions.Expression<Func<MstUnitCostComponent, UnitCostComponentRow>> RowProjection =
            x => new UnitCostComponentRow
            {
                Id = x.Id,
                UnitCostComponentCode = x.UnitCostComponentCode,
                UnitCostComponentName = x.UnitCostComponentName,
                Description = x.Description,
                IsActive = x.IsActive,
                CreateBy = x.CreateBy,
                CreateDateTime = x.CreateDateTime,
                UpdateBy = x.UpdateBy,
                UpdateDateTime = x.UpdateDateTime
            };

        private static T Fill<T>(T target, UnitCostComponentRow row, IReadOnlyDictionary<Guid, string?> actorNames)
            where T : UnitCostComponentResponse
        {
            target.Id = row.Id;
            target.UnitCostComponentCode = row.UnitCostComponentCode;
            target.UnitCostComponentName = row.UnitCostComponentName;
            target.Description = row.Description;
            target.IsActive = row.IsActive;
            target.CreateByName = ActorName(actorNames, row.CreateBy);
            target.CreateDateTime = row.CreateDateTime;
            target.UpdateByName = ActorName(actorNames, row.UpdateBy);
            target.UpdateDateTime = row.UpdateDateTime;
            return target;
        }

        /// <summary>Respons tulis: nama aktor dibaca ulang supaya bentuknya sama dengan detail.</summary>
        public async Task<UnitCostComponentDetailResponse> ToDetailResponseAsync(
            MstUnitCostComponent entity,
            CancellationToken cancellationToken = default)
        {
            var row = new UnitCostComponentRow
            {
                Id = entity.Id,
                UnitCostComponentCode = entity.UnitCostComponentCode,
                UnitCostComponentName = entity.UnitCostComponentName,
                Description = entity.Description,
                IsActive = entity.IsActive,
                CreateBy = entity.CreateBy,
                CreateDateTime = entity.CreateDateTime,
                UpdateBy = entity.UpdateBy,
                UpdateDateTime = entity.UpdateDateTime
            };

            var actorNames = await GetActorNameMapAsync(new[] { row.CreateBy, row.UpdateBy }, cancellationToken);
            return Fill(new UnitCostComponentDetailResponse(), row, actorNames);
        }

        private async Task<IReadOnlyDictionary<Guid, string?>> GetActorNameMapAsync(
            IEnumerable<Guid> actorIds,
            CancellationToken cancellationToken)
        {
            var ids = actorIds.Where(x => x != Guid.Empty).Distinct().ToList();
            if (ids.Count == 0)
                return new Dictionary<Guid, string?>();

            return await _dbContext.Users
                .AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .Select(x => new { x.Id, Name = x.DisplayName ?? x.UserName ?? x.Email ?? x.UserCode })
                .ToDictionaryAsync(x => x.Id, x => (string?)x.Name, cancellationToken);
        }

        private static string? ActorName(IReadOnlyDictionary<Guid, string?> actorNames, Guid actorId)
            => actorId != Guid.Empty && actorNames.TryGetValue(actorId, out var name) ? name : null;

        private static string? Validate(string? name, string? description)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "Nama komponen Unit Cost wajib diisi dan tidak boleh hanya spasi.";

            if (name.Length > NameMaxLength)
                return $"Nama komponen Unit Cost terlalu panjang. Batasnya {NameMaxLength} karakter.";

            if (description != null && description.Length > DescriptionMaxLength)
                return $"Deskripsi terlalu panjang. Batasnya {DescriptionMaxLength} karakter.";

            return null;
        }

        /// <summary>Pelanggaran index unik tertentu (PostgreSQL 23505 dengan nama index yang cocok).</summary>
        private static bool IsUniqueViolation(DbUpdateException exception, string indexName)
            => exception.InnerException is PostgresException postgres
               && postgres.SqlState == PostgresErrorCodes.UniqueViolation
               && string.Equals(postgres.ConstraintName, indexName, StringComparison.Ordinal);

        private static string DuplicateNameMessage(string name)
            => $"Nama komponen Unit Cost \"{name}\" sudah dipakai komponen lain.";

        private static string? NormalizeText(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static UnitCostComponentResult Failed(UnitCostComponentOutcome outcome, string message)
            => new(outcome, null, message);

        private static UnitCostComponentResult Succeeded(MstUnitCostComponent entity, string message)
            => new(UnitCostComponentOutcome.Success, entity, message);

        /// <summary>
        /// Rentang tanggal pembuatan. Batas dihitung sebagai tanggal operasional (zona waktu aplikasi) lalu
        /// diubah ke UTC, karena CreateDateTime disimpan dalam UTC.
        /// </summary>
        private static DateRange ResolveDateRange(DateTime? startDate, DateTime? endDate, string? customPeriod)
        {
            if (!string.IsNullOrWhiteSpace(customPeriod) &&
                !string.Equals(customPeriod.Trim(), "custom", StringComparison.OrdinalIgnoreCase))
            {
                var today = AppDateTimeHelper.OperationalDate().Date;
                var monthStart = new DateTime(today.Year, today.Month, 1);

                return customPeriod.Trim().ToLowerInvariant() switch
                {
                    "today" => DateRange.FromOperational(today, today.AddDays(1)),
                    "yesterday" => DateRange.FromOperational(today.AddDays(-1), today),
                    "last7days" => DateRange.FromOperational(today.AddDays(-6), today.AddDays(1)),
                    "last30days" => DateRange.FromOperational(today.AddDays(-29), today.AddDays(1)),
                    "thismonth" => DateRange.FromOperational(monthStart, monthStart.AddMonths(1)),
                    "lastmonth" => DateRange.FromOperational(monthStart.AddMonths(-1), monthStart),
                    "thisyear" => DateRange.FromOperational(new DateTime(today.Year, 1, 1), new DateTime(today.Year + 1, 1, 1)),
                    _ => DateRange.Invalid("customPeriod tidak dikenali.")
                };
            }

            var start = startDate?.Date;
            var endExclusive = endDate?.Date.AddDays(1);

            if (start.HasValue && endExclusive.HasValue && start.Value >= endExclusive.Value)
                return DateRange.Invalid("Tanggal mulai tidak boleh lebih besar dari tanggal akhir.");

            return DateRange.FromOperational(start, endExclusive);
        }

        private static List<UnitCostComponentCustomPeriodOptionResponse> BuildCustomPeriodOptions() => new()
        {
            new() { Value = "today", Label = "Hari ini", Description = "Komponen yang dibuat hari ini." },
            new() { Value = "yesterday", Label = "Kemarin", Description = "Komponen yang dibuat kemarin." },
            new() { Value = "last7days", Label = "7 hari terakhir", Description = "Komponen yang dibuat dalam 7 hari terakhir." },
            new() { Value = "last30days", Label = "30 hari terakhir", Description = "Komponen yang dibuat dalam 30 hari terakhir." },
            new() { Value = "thisMonth", Label = "Bulan ini", Description = "Komponen yang dibuat pada bulan berjalan." },
            new() { Value = "lastMonth", Label = "Bulan lalu", Description = "Komponen yang dibuat pada bulan sebelumnya." },
            new() { Value = "thisYear", Label = "Tahun ini", Description = "Komponen yang dibuat pada tahun berjalan." },
            new() { Value = "custom", Label = "Custom", Description = "Gunakan tanggal mulai dan tanggal akhir.", UsesStartDate = true, UsesEndDate = true }
        };

        private static List<UnitCostComponentQueryParameterInfoResponse> BuildQueryParameterInfo() => new()
        {
            new() { Name = "startDate", Type = "date", Description = "Tanggal awal berdasarkan tanggal pembuatan.", Example = "2026-12-01" },
            new() { Name = "endDate", Type = "date", Description = "Tanggal akhir (inklusif) berdasarkan tanggal pembuatan.", Example = "2026-12-31" },
            new() { Name = "customPeriod", Type = "string", Description = "Preset periode. Jika bukan custom, startDate dan endDate diabaikan.", Example = "thisMonth" },
            new() { Name = "search", Type = "string", Description = "Pencarian kode atau nama komponen.", Example = "jasa pelayanan" },
            new() { Name = "isActive", Type = "boolean", Description = "Filter status aktif.", Example = "true" },
            new() { Name = "sortBy", Type = "string", Description = "unitCostComponentCode, unitCostComponentName, createDateTime, updateDateTime, isActive.", Example = "createDateTime" },
            new() { Name = "sortDirection", Type = "string", Description = "asc atau desc.", Example = "desc" },
            new() { Name = "pageNumber", Type = "integer", Description = "Nomor halaman.", Example = "1" },
            new() { Name = "pageSize", Type = "integer", Description = "Jumlah data per halaman (maksimal 100).", Example = "25" }
        };

        private static List<UnitCostComponentFormFieldMetadataResponse> BuildFieldMetadata(bool isUpdate) => new()
        {
            new() { Name = "unitCostComponentCode", Label = "Kode Komponen UC", Section = "Komponen", InputType = "readonly", RequiredType = "AutoGenerated", MaxLength = 50, Description = "Dibuat otomatis oleh sistem dengan format UC-RSMMC-00001 dan tidak dapat diubah.", Example = "UC-RSMMC-00001", SortOrder = 1 },
            new() { Name = "unitCostComponentName", Label = "Nama Komponen UC", Section = "Komponen", InputType = "text", IsRequiredOnCreate = true, IsRequiredOnUpdate = true, RequiredType = "Required", MaxLength = NameMaxLength, SortOrder = 2 },
            new() { Name = "description", Label = "Deskripsi", Section = "Komponen", InputType = "textarea", MaxLength = DescriptionMaxLength, SortOrder = 3 },
            new() { Name = "isActive", Label = "Status Aktif", Section = "Status", InputType = "switch", Description = isUpdate ? "Nonaktif tidak menghapus data; komponen tidak dapat dipilih lagi." : "Bawaan aktif.", SortOrder = 4 }
        };

        private sealed class UnitCostComponentRow
        {
            public Guid Id { get; set; }
            public string UnitCostComponentCode { get; set; } = string.Empty;
            public string UnitCostComponentName { get; set; } = string.Empty;
            public string? Description { get; set; }
            public bool IsActive { get; set; }
            public Guid CreateBy { get; set; }
            public DateTime CreateDateTime { get; set; }
            public Guid UpdateBy { get; set; }
            public DateTime? UpdateDateTime { get; set; }
        }

        private sealed class DateRange
        {
            public bool IsValid { get; private init; }
            public DateTime? StartUtc { get; private init; }
            public DateTime? EndExclusiveUtc { get; private init; }
            public string? ErrorMessage { get; private init; }

            public static DateRange FromOperational(DateTime? start, DateTime? endExclusive) => new()
            {
                IsValid = true,
                StartUtc = start.HasValue ? AppDateTimeHelper.OperationalDateToUtc(start.Value) : null,
                EndExclusiveUtc = endExclusive.HasValue ? AppDateTimeHelper.OperationalDateToUtc(endExclusive.Value) : null
            };

            public static DateRange Invalid(string message) => new() { IsValid = false, ErrorMessage = message };
        }
    }

    public enum UnitCostComponentOutcome
    {
        Success = 0,
        NotFound = 1,
        Invalid = 2,
        DuplicateName = 3,
        Conflict = 4,
        CodeAllocationFailed = 5,
        Unauthenticated = 6
    }

    public sealed record UnitCostComponentResult(UnitCostComponentOutcome Outcome, MstUnitCostComponent? Entity, string Message);

    public sealed record UnitCostComponentListResult(PagedResult<UnitCostComponentResponse>? Data, string? ErrorMessage)
    {
        public bool IsValid => ErrorMessage == null;

        public static UnitCostComponentListResult Ok(PagedResult<UnitCostComponentResponse> data) => new(data, null);

        public static UnitCostComponentListResult Invalid(string message) => new(null, message);
    }
}

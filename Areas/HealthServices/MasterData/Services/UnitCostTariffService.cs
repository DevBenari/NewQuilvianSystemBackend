using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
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
    /// Master Unit Cost: Tarif UC (<see cref="MstUnitCostTariff"/>, parent) per tindakan/pelayanan beserta komponen
    /// Unit Cost-nya (<see cref="MstUnitCostComponent"/>, child). Daftar, ringkasan, metadata filter, pilihan, detail,
    /// tambah, ubah, aktif/nonaktif, dan hapus-lunak Tarif UC beserta seluruh komponennya.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Tarif Unit Cost dihitung backend.</b> Nilainya = jumlah <c>UnitCostComponentRate</c> komponen yang masih aktif
    /// (<see cref="CalculateUnitCostAmount"/>). Komponen yang dinonaktifkan otomatis tidak ikut dijumlahkan, sehingga tarif
    /// berkurang sebesar tarif komponen itu. Hitungan dijalankan ulang pada setiap tambah/ubah dan disimpan di
    /// <c>MstUnitCostTariff.UnitCostAmount</c> dalam satu <c>SaveChanges</c> (satu transaksi) dengan perubahan komponennya;
    /// klien tidak pernah mengirim nilai ini.
    /// </para>
    /// <para>
    /// Kode Tarif UC <c>UC-RSMMC-00001</c> diterbitkan oleh <see cref="NumberSeriesAllocator"/> (QBE-CODE-002/003/006):
    /// atomik di bawah advisory lock, tanpa Count/Max+1, dan nomor yang terbit lalu batal disimpan hangus (tidak dipakai
    /// ulang). Kunci urutan <c>MST_UNIT_COST_COMPONENT</c> sengaja dipertahankan dari versi sebelumnya supaya penomoran
    /// berlanjut. Index unik pada kode adalah penjaga terakhir (QBE-CODE-005).
    /// </para>
    /// <para>
    /// Semua kueri baca memakai <c>AsNoTracking</c> dan proyeksi kolom; nama pembuat/pengubah dibaca dalam satu kueri per
    /// halaman, bukan per baris.
    /// </para>
    /// </remarks>
    public class UnitCostTariffService
    {
        public const string TableName = "MstUnitCostTariff";

        private const string SequenceKey = "MST_UNIT_COST_COMPONENT";
        private const string NumberPrefix = "UC-RSMMC";
        private const int SequenceDigits = 5;

        // Kode Komponen UC (child) memakai deret sendiri; deret di atas dipakai Kode Tarif UC (parent).
        private const string ComponentSequenceKey = "MST_UNIT_COST_COMPONENT_ITEM";
        private const string ComponentNumberPrefix = "UCC-RSMMC";

        private const int DefaultPageSize = 25;
        private const int MaxPageSize = 100;
        private const int DefaultOptionLimit = 100;
        private const int MaxOptionLimit = 500;

        private const int NameMaxLength = 150;
        private const int DescriptionMaxLength = 500;
        private const int MaxComponentsPerTariff = 50;
        private const decimal MaxRate = 9_999_999_999_999.99m;

        private const string NotFoundMessage = "Tarif Unit Cost tidak ditemukan.";

        private static readonly IReadOnlyDictionary<string, string> SortWhitelist =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["unitCostTariffCode"] = "Kode Tarif UC",
                ["procedureName"] = "Tindakan/Pelayanan",
                ["unitCostAmount"] = "Tarif Unit Cost",
                ["createDateTime"] = "Tanggal pembuatan",
                ["updateDateTime"] = "Tanggal update terakhir",
                ["isActive"] = "Status aktif"
            };

        private readonly ApplicationDbContext _dbContext;
        private readonly NumberSeriesAllocator _numberSeriesAllocator;

        public UnitCostTariffService(
            ApplicationDbContext dbContext,
            NumberSeriesAllocator numberSeriesAllocator)
        {
            _dbContext = dbContext;
            _numberSeriesAllocator = numberSeriesAllocator;
        }

        /// <summary>
        /// Tarif Unit Cost = jumlah tarif komponen yang aktif dan belum dihapus/dibatalkan. Komponen nonaktif tidak
        /// ikut dijumlahkan, sehingga menonaktifkan komponen otomatis mengurangi tarif sebesar tarif komponen itu.
        /// </summary>
        public static decimal CalculateUnitCostAmount(IEnumerable<MstUnitCostComponent> components)
            => components
                .Where(x => x.IsActive && !x.IsDelete && !x.IsCancel)
                .Sum(x => x.UnitCostComponentRate);

        /// <summary>
        /// Token versi Tarif UC untuk deteksi pembaruan basi (UC-BE-06), tanpa kolom baru: waktu pembaruan terakhir parent (atau
        /// pembuatan bila belum pernah diubah). Parent selalu disentuh pada setiap perubahan komponen, jadi token berubah pada
        /// setiap perubahan Tarif UC. Klien yang tidak mengirim token tidak diperiksa (kompatibel dengan klien lama).
        /// </summary>
        public static string VersionToken(DateTime createDateTime, DateTime? updateDateTime)
            => (updateDateTime ?? createDateTime).Ticks.ToString(CultureInfo.InvariantCulture);

        /// <summary>Waktu sekarang dipotong ke mikrodetik (ketelitian timestamptz) supaya token yang dikirim balik ke klien sama dengan yang terbaca dari database.</summary>
        private static DateTime UtcNowMicros()
        {
            var now = DateTime.UtcNow;
            return new DateTime(now.Ticks - now.Ticks % 10, DateTimeKind.Utc);
        }

        private static bool IsStaleVersion(string? expectedRowVersion, MstUnitCostTariff tariff)
            => !string.IsNullOrWhiteSpace(expectedRowVersion)
               && !string.Equals(expectedRowVersion.Trim(), VersionToken(tariff.CreateDateTime, tariff.UpdateDateTime), StringComparison.Ordinal);

        private const string StaleVersionMessage =
            "Tarif Unit Cost sudah diperbarui pengguna lain sejak Anda membukanya. Muat ulang lalu ulangi perubahan Anda.";

        /// <summary>
        /// Membuka transaksi dan mengunci baris parent <c>FOR UPDATE</c> (hanya PostgreSQL) SEBELUM data dibaca untuk diubah.
        /// Dua perubahan serentak atas Tarif UC yang sama dengan begitu berjalan berurutan, dan yang kedua menghitung ulang
        /// Tarif Unit Cost dari komponen terbaru; tanpa kunci keduanya menghitung dari potret lama dan total yang tersimpan
        /// bisa tidak sama dengan jumlah komponen. Mengembalikan <c>null</c> bila pemanggil sudah memegang transaksi.
        /// </summary>
        private async Task<IDbContextTransaction?> BeginLockedAsync(Guid id, CancellationToken cancellationToken)
        {
            if (_dbContext.Database.CurrentTransaction != null)
                return null;

            var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            if (_dbContext.Database.IsNpgsql())
            {
                await _dbContext.Database.ExecuteSqlRawAsync(
                    "SELECT 1 FROM public.\"MstUnitCostTariff\" WHERE \"Id\" = {0} FOR UPDATE", [id], cancellationToken);
            }

            return transaction;
        }

        // ---------------------------------------------------------------- baca

        public async Task<UnitCostTariffListResult> GetPagedAsync(
            UnitCostTariffListQuery query,
            CancellationToken cancellationToken = default)
        {
            query ??= new UnitCostTariffListQuery();

            var dateRange = ResolveDateRange(query.StartDate, query.EndDate, query.CustomPeriod);
            if (!dateRange.IsValid)
                return UnitCostTariffListResult.Invalid(dateRange.ErrorMessage!);

            var sortBy = string.IsNullOrWhiteSpace(query.SortBy) ? "createDateTime" : query.SortBy.Trim();
            if (!SortWhitelist.ContainsKey(sortBy))
                return UnitCostTariffListResult.Invalid(
                    $"sortBy tidak dikenali. Pilihan: {string.Join(", ", SortWhitelist.Keys)}.");

            var sortDirection = string.IsNullOrWhiteSpace(query.SortDirection) ? "desc" : query.SortDirection.Trim();
            if (!sortDirection.Equals("asc", StringComparison.OrdinalIgnoreCase) &&
                !sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase))
                return UnitCostTariffListResult.Invalid("sortDirection hanya boleh asc atau desc.");

            var pageSize = query.PageSize < 1 ? DefaultPageSize : Math.Min(query.PageSize, MaxPageSize);
            // Batas atas mencegah overflow pada (pageNumber - 1) * pageSize; halaman di luar data memulangkan daftar kosong.
            var pageNumber = query.PageNumber < 1 ? 1 : Math.Min(query.PageNumber, int.MaxValue / pageSize);

            var source = BaseQuery();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.Trim().ToLower();
                source = source.Where(x =>
                    x.UnitCostTariffCode.ToLower().Contains(keyword) ||
                    x.Procedure!.ProcedureCode.ToLower().Contains(keyword) ||
                    x.Procedure!.ProcedureName.ToLower().Contains(keyword));
            }

            if (query.IsActive.HasValue)
                source = source.Where(x => x.IsActive == query.IsActive.Value);

            if (dateRange.StartUtc.HasValue)
                source = source.Where(x => x.CreateDateTime >= dateRange.StartUtc.Value);

            if (dateRange.EndExclusiveUtc.HasValue)
                source = source.Where(x => x.CreateDateTime < dateRange.EndExclusiveUtc.Value);

            var totalData = await source.CountAsync(cancellationToken);

            var rows = totalData == 0
                ? new List<TariffRow>()
                : await ApplySorting(source, sortBy, sortDirection.Equals("desc", StringComparison.OrdinalIgnoreCase))
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(RowProjection)
                    .ToListAsync(cancellationToken);

            var actorNames = await GetActorNameMapAsync(
                rows.Select(x => x.CreateBy).Concat(rows.Select(x => x.UpdateBy)),
                cancellationToken);

            return UnitCostTariffListResult.Ok(new PagedResult<UnitCostTariffResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = rows.Select(x => Fill(new UnitCostTariffResponse(), x, actorNames)).ToList()
            });
        }

        /// <summary>Total, aktif, nonaktif dalam satu kueri GROUP BY.</summary>
        public async Task<UnitCostTariffSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken = default)
        {
            var counts = await BaseQuery()
                .GroupBy(x => x.IsActive)
                .Select(g => new { IsActive = g.Key, Count = g.Count() })
                .ToListAsync(cancellationToken);

            var active = counts.Where(x => x.IsActive).Sum(x => x.Count);
            var inactive = counts.Where(x => !x.IsActive).Sum(x => x.Count);

            return new UnitCostTariffSummaryResponse
            {
                TotalUnitCostTariff = active + inactive,
                ActiveUnitCostTariff = active,
                InactiveUnitCostTariff = inactive
            };
        }

        /// <summary>
        /// Pilihan Tarif UC untuk kotak pilihan. Bawaan hanya yang aktif; <paramref name="includeInactive"/> hanya untuk
        /// menampilkan ulang nilai lama yang sudah tersimpan.
        /// </summary>
        public Task<List<UnitCostTariffOptionResponse>> GetOptionsAsync(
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
                    x.UnitCostTariffCode.ToLower().Contains(keyword) ||
                    x.Procedure!.ProcedureName.ToLower().Contains(keyword));
            }

            return source
                .OrderBy(x => x.Procedure!.ProcedureName)
                .ThenBy(x => x.UnitCostTariffCode)
                .Take(take)
                .Select(x => new UnitCostTariffOptionResponse
                {
                    Id = x.Id,
                    UnitCostTariffCode = x.UnitCostTariffCode,
                    ProcedureId = x.ProcedureId,
                    ProcedureName = x.Procedure!.ProcedureName,
                    UnitCostAmount = x.UnitCostAmount,
                    IsActive = x.IsActive
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<UnitCostTariffDetailResponse?> GetDetailAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var row = await BaseQuery()
                .Where(x => x.Id == id)
                .Select(RowProjection)
                .FirstOrDefaultAsync(cancellationToken);

            if (row == null)
                return null;

            var components = await _dbContext.Set<MstUnitCostComponent>()
                .AsNoTracking()
                .Where(x => x.UnitCostTariffId == id && !x.IsDelete && !x.IsCancel)
                .OrderBy(x => x.CreateDateTime)
                .ThenBy(x => x.UnitCostComponentName)
                .Select(x => new UnitCostTariffComponentResponse
                {
                    Id = x.Id,
                    UnitCostTariffId = x.UnitCostTariffId,
                    UnitCostComponentCode = x.UnitCostComponentCode,
                    UnitCostComponentName = x.UnitCostComponentName,
                    Description = x.Description,
                    UnitCostComponentRate = x.UnitCostComponentRate,
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime,
                    UpdateDateTime = x.UpdateDateTime
                })
                .ToListAsync(cancellationToken);

            var actorNames = await GetActorNameMapAsync(new[] { row.CreateBy, row.UpdateBy }, cancellationToken);
            var detail = Fill(new UnitCostTariffDetailResponse(), row, actorNames);
            detail.Components = components;

            // UC-BE-03: dipakai oleh berapa tarif, dan berapa yang perlu ditinjau. Hanya dibaca; tidak ada harga yang diubah.
            var usingTariffs = await _dbContext.Set<MstTariff>()
                .AsNoTracking()
                .Where(t => t.ProcedureId == row.ProcedureId && !t.IsDelete)
                .Select(t => new { t.IsActive, t.NormalPrice, t.ProfitPercentage })
                .ToListAsync(cancellationToken);
            detail.UsedByTariffCount = usingTariffs.Count;
            if (row.IsActive && row.UnitCostAmount > 0m)
            {
                detail.NeedsReviewTariffCount = usingTariffs.Count(t => t.IsActive
                    && (!t.ProfitPercentage.HasValue
                        || !TariffPricingService.IsValidPercentage(t.ProfitPercentage.Value)
                        || t.NormalPrice < TariffPricingService.CalculateMinimumTariff(row.UnitCostAmount, t.ProfitPercentage.Value)));
            }

            return detail;
        }

        /// <summary>
        /// UC-BE-01/02/05: Tarif UC yang total tersimpannya tidak sama dengan jumlah komponen aktifnya, atau yang tidak punya
        /// komponen aktif / bernilai nol. Baca-saja: tidak pernah memperbaiki atau mengganti dengan 0; nilai yang tidak dapat
        /// dipercaya sudah tampil sebagai <c>MAPPING_INVALID</c> di harga tarif.
        /// </summary>
        public async Task<List<UnitCostTariffInconsistencyResponse>> FindInconsistenciesAsync(
            CancellationToken cancellationToken = default)
        {
            var rows = await BaseQuery()
                .Select(x => new
                {
                    x.Id,
                    x.UnitCostTariffCode,
                    x.ProcedureId,
                    x.IsActive,
                    Stored = x.UnitCostAmount,
                    // Tarif komponen aktif diambil apa adanya lalu dijumlahkan di memori (rumus yang sama dengan penyimpanan);
                    // agregat decimal di SQL tidak didukung semua penyedia basis data.
                    ActiveRates = x.Components
                        .Where(c => !c.IsDelete && !c.IsCancel && c.IsActive)
                        .Select(c => c.UnitCostComponentRate)
                        .ToList()
                })
                .ToListAsync(cancellationToken);

            return rows
                .Select(r => new
                {
                    Row = new
                    {
                        r.Id, r.UnitCostTariffCode, r.ProcedureId, r.IsActive, r.Stored,
                        ActiveCount = r.ActiveRates.Count,
                        Computed = r.ActiveRates.Sum()
                    }
                })
                .Select(x => new
                {
                    x.Row,
                    Reason = x.Row.Stored != x.Row.Computed ? "AMOUNT_MISMATCH"
                        : x.Row.ActiveCount == 0 ? "NO_ACTIVE_COMPONENT"
                        : x.Row.Stored <= 0m ? "NON_POSITIVE_AMOUNT"
                        : null
                })
                .Where(x => x.Reason != null)
                .OrderBy(x => x.Row.UnitCostTariffCode, StringComparer.Ordinal)
                .Take(500)
                .Select(x => new UnitCostTariffInconsistencyResponse
                {
                    Id = x.Row.Id,
                    UnitCostTariffCode = x.Row.UnitCostTariffCode,
                    ProcedureId = x.Row.ProcedureId,
                    IsActive = x.Row.IsActive,
                    StoredUnitCostAmount = x.Row.Stored,
                    ComputedUnitCostAmount = x.Row.Computed,
                    ActiveComponentCount = x.Row.ActiveCount,
                    Reason = x.Reason!
                })
                .ToList();
        }

        public UnitCostTariffFilterMetadataResponse GetFilterMetadata() => new()
        {
            DefaultFilter = new UnitCostTariffDefaultFilterResponse { PageSize = DefaultPageSize },
            StatusOptions = new List<UnitCostTariffStatusOptionResponse>
            {
                new() { Value = "true", Label = "Aktif" },
                new() { Value = "false", Label = "Nonaktif" }
            },
            CustomPeriods = BuildCustomPeriodOptions(),
            SortOptions = SortWhitelist
                .Select(x => new UnitCostTariffSortOptionResponse { Value = x.Key, Label = x.Value })
                .ToList(),
            SortDirections = new List<string> { "asc", "desc" },
            PageSizeOptions = new List<int> { 10, 25, 50, 100 },
            QueryParameters = BuildQueryParameterInfo(),
            CreateFields = BuildFieldMetadata(isUpdate: false),
            UpdateFields = BuildFieldMetadata(isUpdate: true)
        };

        // ---------------------------------------------------------------- tulis

        /// <summary>
        /// Tambah Tarif UC beserta komponennya. Urutan: validasi → cek tindakan ada dan belum punya Tarif UC (juga
        /// memastikan tabel sudah ada, sehingga nomor tidak terbakar ketika skema belum dimigrasi) → terbitkan kode →
        /// simpan parent dan child dalam satu transaksi dengan Tarif Unit Cost hasil kalkulasi.
        /// </summary>
        public async Task<UnitCostTariffResult> CreateAsync(
            CreateUnitCostTariffRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            if (actorUserId == Guid.Empty)
                return Failed(UnitCostTariffOutcome.Unauthenticated, "Sesi pengguna tidak dikenali. Silakan masuk ulang.");

            var procedureId = request?.ProcedureId ?? Guid.Empty;
            if (procedureId == Guid.Empty)
                return Failed(UnitCostTariffOutcome.Invalid, "Tindakan/Pelayanan wajib dipilih.");

            var normalized = NormalizeComponents(request!.Components, requireAtLeastOne: true);
            if (normalized.Error != null)
                return Failed(UnitCostTariffOutcome.Invalid, normalized.Error);

            if (normalized.Items.Any(x => x.Deleted))
                return Failed(UnitCostTariffOutcome.Invalid, "Komponen pada Tarif UC baru tidak dapat berstatus dihapus.");

            if (!await ProcedureExistsAsync(procedureId, cancellationToken))
                return Failed(UnitCostTariffOutcome.Invalid, "Tindakan/Pelayanan yang dipilih tidak ditemukan.");

            var existingCode = await FindTariffCodeOfProcedureAsync(procedureId, excludeTariffId: null, cancellationToken);
            if (existingCode != null)
                return Failed(UnitCostTariffOutcome.DuplicateProcedure, DuplicateProcedureMessage(existingCode));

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
                return Failed(UnitCostTariffOutcome.CodeAllocationFailed,
                    $"Kode Tarif UC gagal diterbitkan: {ex.Message}");
            }

            var now = DateTime.UtcNow;
            var tariff = new MstUnitCostTariff
            {
                Id = Guid.NewGuid(),
                UnitCostTariffCode = code,
                ProcedureId = procedureId,
                IsActive = request.IsActive,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            foreach (var item in normalized.Items)
            {
                var componentCode = await AllocateComponentCodeAsync(actorUserId, cancellationToken);
                if (componentCode.Error != null)
                    return Failed(UnitCostTariffOutcome.CodeAllocationFailed, componentCode.Error);

                tariff.Components.Add(new MstUnitCostComponent
                {
                    Id = Guid.NewGuid(),
                    UnitCostTariffId = tariff.Id,
                    UnitCostComponentCode = componentCode.Code!,
                    UnitCostComponentName = item.Name,
                    Description = item.Description,
                    UnitCostComponentRate = item.Rate,
                    IsActive = item.IsActive,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                });
            }

            tariff.UnitCostAmount = CalculateUnitCostAmount(tariff.Components);

            _dbContext.Set<MstUnitCostTariff>().Add(tariff);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                // Nomor sudah terbit dan kini hangus (tidak dipakai ulang). Penyebab yang paling mungkin: Tarif UC lain
                // untuk tindakan yang sama tersimpan bersamaan setelah lolos cek di atas → index unik menolak.
                _dbContext.ChangeTracker.Clear();
                return MapSaveConflict(ex, "ditambahkan");
            }

            return Succeeded(tariff, "Tarif Unit Cost berhasil ditambahkan.");
        }

        /// <summary>
        /// Ubah tindakan/pelayanan, status, dan komponen. Komponen ber-<c>Id</c> diubah, tanpa <c>Id</c> ditambahkan,
        /// ber-<c>Id</c> dengan <c>IsDeleted</c> dihapus-lunak, dan yang tidak dikirim tidak tersentuh. Kode, ID, dan
        /// Create* tidak tersentuh. Tarif Unit Cost dihitung ulang dari seluruh komponen yang tersisa dan aktif, jadi
        /// menghapus (atau menonaktifkan) komponen mengurangi tarif sebesar tarif komponen itu.
        /// </summary>
        public async Task<UnitCostTariffResult> UpdateAsync(
            Guid id,
            UpdateUnitCostTariffRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            if (actorUserId == Guid.Empty)
                return Failed(UnitCostTariffOutcome.Unauthenticated, "Sesi pengguna tidak dikenali. Silakan masuk ulang.");

            await using var lockTransaction = await BeginLockedAsync(id, cancellationToken);

            var tariff = await TrackedAsync(id, cancellationToken);
            if (tariff == null)
                return Failed(UnitCostTariffOutcome.NotFound, NotFoundMessage);

            if (IsStaleVersion(request?.ExpectedRowVersion, tariff))
                return Failed(UnitCostTariffOutcome.Conflict, StaleVersionMessage);

            var procedureId = request?.ProcedureId ?? Guid.Empty;
            if (procedureId == Guid.Empty)
                return Failed(UnitCostTariffOutcome.Invalid, "Tindakan/Pelayanan wajib dipilih.");

            var normalized = NormalizeComponents(request!.Components, requireAtLeastOne: false);
            if (normalized.Error != null)
                return Failed(UnitCostTariffOutcome.Invalid, normalized.Error);

            if (procedureId != tariff.ProcedureId)
            {
                if (!await ProcedureExistsAsync(procedureId, cancellationToken))
                    return Failed(UnitCostTariffOutcome.Invalid, "Tindakan/Pelayanan yang dipilih tidak ditemukan.");

                var existingCode = await FindTariffCodeOfProcedureAsync(procedureId, excludeTariffId: id, cancellationToken);
                if (existingCode != null)
                    return Failed(UnitCostTariffOutcome.DuplicateProcedure, DuplicateProcedureMessage(existingCode));
            }

            var existingComponents = tariff.Components.Where(x => !x.IsDelete && !x.IsCancel).ToList();
            var now = UtcNowMicros();
            var addedComponents = new List<MstUnitCostComponent>();
            var removedComponents = new List<MstUnitCostComponent>();

            foreach (var item in normalized.Items)
            {
                if (item.Deleted)
                {
                    var removed = existingComponents.FirstOrDefault(x => x.Id == item.Id!.Value);
                    if (removed == null)
                        return Failed(UnitCostTariffOutcome.Invalid, "Komponen Unit Cost yang dihapus tidak ditemukan pada Tarif UC ini.");

                    removedComponents.Add(removed);
                    continue;
                }

                if (item.Id.HasValue)
                {
                    var component = existingComponents.FirstOrDefault(x => x.Id == item.Id.Value);
                    if (component == null)
                        return Failed(UnitCostTariffOutcome.Invalid, "Komponen Unit Cost tidak ditemukan pada Tarif UC ini.");

                    if (component.UnitCostComponentName != item.Name ||
                        component.Description != item.Description ||
                        component.UnitCostComponentRate != item.Rate ||
                        component.IsActive != item.IsActive)
                    {
                        component.UnitCostComponentName = item.Name;
                        component.Description = item.Description;
                        component.UnitCostComponentRate = item.Rate;
                        component.IsActive = item.IsActive;
                        component.UpdateDateTime = now;
                        component.UpdateBy = actorUserId;
                    }
                }
                else
                {
                    addedComponents.Add(new MstUnitCostComponent
                    {
                        Id = Guid.NewGuid(),
                        UnitCostTariffId = tariff.Id,
                        UnitCostComponentName = item.Name,
                        Description = item.Description,
                        UnitCostComponentRate = item.Rate,
                        IsActive = item.IsActive,
                        CreateDateTime = now,
                        CreateBy = actorUserId
                    });
                }
            }

            // Komponen yang tersisa sesudah penghapusan; hanya ini yang dihitung dan dicek keunikan namanya.
            var finalComponents = existingComponents
                .Where(x => !removedComponents.Contains(x))
                .Concat(addedComponents)
                .ToList();

            if (finalComponents.Count == 0)
                return Failed(UnitCostTariffOutcome.Invalid, "Tarif UC minimal memiliki satu komponen Unit Cost.");

            if (finalComponents.Count > MaxComponentsPerTariff)
                return Failed(UnitCostTariffOutcome.Invalid,
                    $"Satu Tarif UC paling banyak memiliki {MaxComponentsPerTariff} komponen Unit Cost.");

            // Nama unik di dalam Tarif UC setelah perubahan (tanpa membedakan huruf besar/kecil), mencakup komponen yang tidak dikirim.
            var duplicateName = finalComponents
                .GroupBy(x => x.UnitCostComponentName.Trim().ToLowerInvariant())
                .FirstOrDefault(g => g.Count() > 1);
            if (duplicateName != null)
                return Failed(UnitCostTariffOutcome.DuplicateComponent,
                    DuplicateComponentMessage(duplicateName.First().UnitCostComponentName));

            // Kode komponen baru diterbitkan SETELAH seluruh validasi lolos supaya nomor tidak hangus karena permintaan yang ditolak.
            foreach (var added in addedComponents)
            {
                var componentCode = await AllocateComponentCodeAsync(actorUserId, cancellationToken);
                if (componentCode.Error != null)
                    return Failed(UnitCostTariffOutcome.CodeAllocationFailed, componentCode.Error);

                added.UnitCostComponentCode = componentCode.Code!;
            }

            foreach (var removed in removedComponents)
            {
                removed.IsDelete = true;
                removed.DeleteDateTime = now;
                removed.DeleteBy = actorUserId;
                removed.UpdateDateTime = now;
                removed.UpdateBy = actorUserId;
            }

            tariff.ProcedureId = procedureId;
            if (request.IsActive.HasValue)
                tariff.IsActive = request.IsActive.Value;
            tariff.UnitCostAmount = CalculateUnitCostAmount(finalComponents);
            tariff.UpdateDateTime = now;
            tariff.UpdateBy = actorUserId;

            try
            {
                if (removedComponents.Count > 0 && addedComponents.Count > 0)
                {
                    // Penghapusan disimpan lebih dulu, baru komponen baru: index unik nama (terfilter IsDelete = false) dibaca per
                    // perintah, sehingga nama komponen yang dihapus dapat langsung dipakai komponen baru pada simpan yang sama.
                    // Keduanya dalam transaksi penguncian di atas: gagal di tahap mana pun membatalkan semuanya.
                    await _dbContext.SaveChangesAsync(cancellationToken);

                    foreach (var added in addedComponents)
                        _dbContext.Set<MstUnitCostComponent>().Add(added);

                    await _dbContext.SaveChangesAsync(cancellationToken);
                }
                else
                {
                    foreach (var added in addedComponents)
                        _dbContext.Set<MstUnitCostComponent>().Add(added);

                    await _dbContext.SaveChangesAsync(cancellationToken);
                }

                if (lockTransaction != null)
                    await lockTransaction.CommitAsync(cancellationToken);
            }
            catch (DbUpdateException ex) when (!MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                _dbContext.ChangeTracker.Clear();
                return MapSaveConflict(ex, "diubah");
            }

            return Succeeded(tariff, "Tarif Unit Cost berhasil diubah.");
        }

        /// <summary>Aktif/nonaktif Tarif UC. Nonaktif tidak menghapus data dan tidak mengubah tarif komponen.</summary>
        public async Task<UnitCostTariffResult> UpdateStatusAsync(
            Guid id,
            bool isActive,
            Guid actorUserId,
            CancellationToken cancellationToken = default,
            string? expectedRowVersion = null)
        {
            if (actorUserId == Guid.Empty)
                return Failed(UnitCostTariffOutcome.Unauthenticated, "Sesi pengguna tidak dikenali. Silakan masuk ulang.");

            await using var lockTransaction = await BeginLockedAsync(id, cancellationToken);

            var tariff = await _dbContext.Set<MstUnitCostTariff>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && !x.IsCancel, cancellationToken);
            if (tariff == null)
                return Failed(UnitCostTariffOutcome.NotFound, NotFoundMessage);

            if (IsStaleVersion(expectedRowVersion, tariff))
                return Failed(UnitCostTariffOutcome.Conflict, StaleVersionMessage);

            tariff.IsActive = isActive;
            tariff.UpdateDateTime = UtcNowMicros();
            tariff.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);
            if (lockTransaction != null)
                await lockTransaction.CommitAsync(cancellationToken);

            return Succeeded(tariff, isActive
                ? "Tarif Unit Cost berhasil diaktifkan."
                : "Tarif Unit Cost berhasil dinonaktifkan.");
        }

        /// <summary>
        /// Hapus Tarif UC (parent) beserta seluruh komponennya (child). Hapus-lunak: parent dan setiap komponen yang belum
        /// dihapus ditandai <c>IsDelete</c> dengan cap waktu dan pelaku dalam SATU <c>SaveChanges</c> (satu transaksi), jadi
        /// tidak pernah tersisa parent terhapus dengan komponen hidup atau sebaliknya. Tarif Unit Cost yang tersimpan tidak
        /// dihitung ulang supaya jejak nilai terakhir tetap ada. Kode Tarif UC tidak dipakai ulang (index unik kode tanpa
        /// filter); tindakan/pelayanannya bebas dipetakan ke Tarif UC baru (index unik tindakan hanya untuk baris belum dihapus).
        /// Tidak ada tabel lain yang merujuk Tarif UC, sehingga tidak ada pemeriksaan pemakaian.
        /// </summary>
        public async Task<UnitCostTariffResult> DeleteAsync(
            Guid id,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            if (actorUserId == Guid.Empty)
                return Failed(UnitCostTariffOutcome.Unauthenticated, "Sesi pengguna tidak dikenali. Silakan masuk ulang.");

            await using var lockTransaction = await BeginLockedAsync(id, cancellationToken);

            var tariff = await TrackedAsync(id, cancellationToken);
            if (tariff == null)
                return Failed(UnitCostTariffOutcome.NotFound, NotFoundMessage);

            var now = UtcNowMicros();

            foreach (var component in tariff.Components)
            {
                component.IsDelete = true;
                component.DeleteDateTime = now;
                component.DeleteBy = actorUserId;
                component.UpdateDateTime = now;
                component.UpdateBy = actorUserId;
            }

            tariff.IsDelete = true;
            tariff.IsActive = false;
            tariff.DeleteDateTime = now;
            tariff.DeleteBy = actorUserId;
            tariff.UpdateDateTime = now;
            tariff.UpdateBy = actorUserId;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
                if (lockTransaction != null)
                    await lockTransaction.CommitAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                _dbContext.ChangeTracker.Clear();
                return MapSaveConflict(ex, "dihapus");
            }

            return Succeeded(tariff, "Tarif Unit Cost beserta komponennya berhasil dihapus.");
        }

        /// <summary>Ringkasan hasil hapus: dibentuk dari entity yang baru dihapus (detail tidak lagi dapat dibaca).</summary>
        public static UnitCostTariffDeleteResponse ToDeleteResponse(MstUnitCostTariff entity) => new()
        {
            Id = entity.Id,
            UnitCostTariffCode = entity.UnitCostTariffCode,
            DeletedComponentCount = entity.Components.Count(x => x.IsDelete),
            DeleteDateTime = entity.DeleteDateTime ?? DateTime.UtcNow
        };

        // ---------------------------------------------------------------- bantu

        /// <summary>Terbitkan Kode Komponen UC berikutnya (UCC-RSMMC-00001). Galat dikembalikan sebagai teks, bukan dilempar.</summary>
        private async Task<(string? Code, string? Error)> AllocateComponentCodeAsync(
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            try
            {
                var code = await _numberSeriesAllocator.AllocateAsync(
                    new NumberAllocationRequest(
                        SequenceKey: ComponentSequenceKey,
                        Prefix: ComponentNumberPrefix,
                        ResetPolicy: NumberSeriesResetPolicies.Never,
                        SequenceDigits: SequenceDigits,
                        ActorUserId: actorUserId,
                        Instant: DateTimeOffset.UtcNow),
                    cancellationToken);

                return (code, null);
            }
            catch (NumberSeriesAllocationException ex)
            {
                return (null, $"Kode Komponen UC gagal diterbitkan: {ex.Message}");
            }
        }

        private IQueryable<MstUnitCostTariff> BaseQuery()
            => _dbContext.Set<MstUnitCostTariff>().AsNoTracking().Where(x => !x.IsDelete && !x.IsCancel);

        /// <summary>Parent beserta komponen yang belum dihapus/dibatalkan, dilacak untuk diubah.</summary>
        private Task<MstUnitCostTariff?> TrackedAsync(Guid id, CancellationToken cancellationToken)
            => _dbContext.Set<MstUnitCostTariff>()
                .Include(x => x.Components.Where(c => !c.IsDelete && !c.IsCancel))
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && !x.IsCancel, cancellationToken);

        private Task<bool> ProcedureExistsAsync(Guid procedureId, CancellationToken cancellationToken)
            => _dbContext.Set<MstProcedure>()
                .AsNoTracking()
                .AnyAsync(x => x.Id == procedureId && !x.IsDelete, cancellationToken);

        /// <summary>Kode Tarif UC milik tindakan itu bila sudah ada (satu Tarif UC per tindakan/pelayanan); selain itu <c>null</c>.</summary>
        private Task<string?> FindTariffCodeOfProcedureAsync(Guid procedureId, Guid? excludeTariffId, CancellationToken cancellationToken)
        {
            var query = _dbContext.Set<MstUnitCostTariff>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.ProcedureId == procedureId);

            if (excludeTariffId.HasValue)
            {
                var excluded = excludeTariffId.Value;
                query = query.Where(x => x.Id != excluded);
            }

            return query.Select(x => (string?)x.UnitCostTariffCode).FirstOrDefaultAsync(cancellationToken);
        }

        /// <summary>
        /// Komponen dari permintaan: dipangkas, divalidasi (nama, tarif tidak negatif dan paling banyak dua desimal), dan
        /// dicek tidak ada nama kembar (tanpa membedakan huruf besar/kecil) maupun Id kembar dalam satu permintaan.
        /// Komponen yang ditandai dihapus wajib membawa <c>Id</c>; nama dan tarifnya tidak diperiksa dan tidak ikut dicek kembar.
        /// </summary>
        private static NormalizedComponents NormalizeComponents(
            List<UnitCostTariffComponentRequest>? requested,
            bool requireAtLeastOne)
        {
            var items = new List<NormalizedComponent>();
            requested ??= new List<UnitCostTariffComponentRequest>();

            if (requireAtLeastOne && requested.Count == 0)
                return NormalizedComponents.Fail("Tarif UC minimal memiliki satu komponen Unit Cost.");

            if (requested.Count > MaxComponentsPerTariff)
                return NormalizedComponents.Fail(
                    $"Satu Tarif UC paling banyak memiliki {MaxComponentsPerTariff} komponen Unit Cost.");

            foreach (var component in requested)
            {
                if (component?.IsDeleted == true)
                {
                    if (!component.Id.HasValue || component.Id.Value == Guid.Empty)
                        return NormalizedComponents.Fail("Komponen yang dihapus harus menyertakan id komponen yang sudah tersimpan.");

                    items.Add(new NormalizedComponent(component.Id, string.Empty, null, 0m, false, true));
                    continue;
                }

                var name = NormalizeText(component?.UnitCostComponentName);
                if (string.IsNullOrWhiteSpace(name))
                    return NormalizedComponents.Fail("Komponen Unit Cost wajib diisi dan tidak boleh hanya spasi.");

                if (name.Length > NameMaxLength)
                    return NormalizedComponents.Fail($"Komponen Unit Cost terlalu panjang. Batasnya {NameMaxLength} karakter.");

                var description = NormalizeText(component!.Description);
                if (description != null && description.Length > DescriptionMaxLength)
                    return NormalizedComponents.Fail(
                        $"Deskripsi komponen {name} terlalu panjang. Batasnya {DescriptionMaxLength} karakter.");

                var rate = component.UnitCostComponentRate;
                if (!rate.HasValue)
                    return NormalizedComponents.Fail($"Tarif komponen \"{name}\" wajib diisi.");

                if (rate.Value < 0m)
                    return NormalizedComponents.Fail($"Tarif komponen \"{name}\" tidak boleh negatif.");

                if (rate.Value > MaxRate)
                    return NormalizedComponents.Fail($"Tarif komponen \"{name}\" terlalu besar.");

                if (decimal.Round(rate.Value, 2) != rate.Value)
                    return NormalizedComponents.Fail($"Tarif komponen \"{name}\" paling banyak dua angka desimal.");

                items.Add(new NormalizedComponent(component.Id == Guid.Empty ? null : component.Id, name, description, rate.Value, component.IsActive, false));
            }

            var duplicateName = items
                .Where(x => !x.Deleted)
                .GroupBy(x => x.Name.ToLowerInvariant())
                .FirstOrDefault(g => g.Count() > 1);
            if (duplicateName != null)
                return NormalizedComponents.Fail(DuplicateComponentMessage(duplicateName.First().Name));

            var duplicateId = items
                .Where(x => x.Id.HasValue)
                .GroupBy(x => x.Id!.Value)
                .FirstOrDefault(g => g.Count() > 1);
            if (duplicateId != null)
                return NormalizedComponents.Fail("Komponen yang sama dikirim lebih dari sekali.");

            return NormalizedComponents.Ok(items);
        }

        private static IQueryable<MstUnitCostTariff> ApplySorting(
            IQueryable<MstUnitCostTariff> query,
            string sortBy,
            bool descending)
        {
            // Id sebagai pemutus seri supaya urutan stabil antarhalaman.
            IOrderedQueryable<MstUnitCostTariff> ordered = sortBy.ToLowerInvariant() switch
            {
                "unitcosttariffcode" => descending
                    ? query.OrderByDescending(x => x.UnitCostTariffCode)
                    : query.OrderBy(x => x.UnitCostTariffCode),
                "procedurename" => descending
                    ? query.OrderByDescending(x => x.Procedure!.ProcedureName)
                    : query.OrderBy(x => x.Procedure!.ProcedureName),
                "unitcostamount" => descending
                    ? query.OrderByDescending(x => x.UnitCostAmount)
                    : query.OrderBy(x => x.UnitCostAmount),
                "updatedatetime" => descending
                    ? query.OrderByDescending(x => x.UpdateDateTime)
                    : query.OrderBy(x => x.UpdateDateTime),
                "isactive" => descending
                    ? query.OrderByDescending(x => x.IsActive).ThenBy(x => x.UnitCostTariffCode)
                    : query.OrderBy(x => x.IsActive).ThenBy(x => x.UnitCostTariffCode),
                _ => descending
                    ? query.OrderByDescending(x => x.CreateDateTime)
                    : query.OrderBy(x => x.CreateDateTime)
            };

            return ordered.ThenBy(x => x.Id);
        }

        private static readonly System.Linq.Expressions.Expression<Func<MstUnitCostTariff, TariffRow>> RowProjection =
            x => new TariffRow
            {
                Id = x.Id,
                UnitCostTariffCode = x.UnitCostTariffCode,
                ProcedureId = x.ProcedureId,
                ProcedureCode = x.Procedure!.ProcedureCode,
                ProcedureName = x.Procedure!.ProcedureName,
                UnitCostAmount = x.UnitCostAmount,
                ComponentCount = x.Components.Count(c => !c.IsDelete && !c.IsCancel),
                ActiveComponentCount = x.Components.Count(c => !c.IsDelete && !c.IsCancel && c.IsActive),
                IsActive = x.IsActive,
                CreateBy = x.CreateBy,
                CreateDateTime = x.CreateDateTime,
                UpdateBy = x.UpdateBy,
                UpdateDateTime = x.UpdateDateTime
            };

        private static T Fill<T>(T target, TariffRow row, IReadOnlyDictionary<Guid, string?> actorNames)
            where T : UnitCostTariffResponse
        {
            target.Id = row.Id;
            target.UnitCostTariffCode = row.UnitCostTariffCode;
            target.ProcedureId = row.ProcedureId;
            target.ProcedureCode = row.ProcedureCode;
            target.ProcedureName = row.ProcedureName;
            target.UnitCostAmount = row.UnitCostAmount;
            target.ComponentCount = row.ComponentCount;
            target.ActiveComponentCount = row.ActiveComponentCount;
            target.IsActive = row.IsActive;
            target.CreateByName = ActorName(actorNames, row.CreateBy);
            target.CreateDateTime = row.CreateDateTime;
            target.UpdateByName = ActorName(actorNames, row.UpdateBy);
            target.UpdateDateTime = row.UpdateDateTime;
            target.RowVersion = VersionToken(row.CreateDateTime, row.UpdateDateTime);
            return target;
        }

        /// <summary>Respons tulis: dibaca ulang dari database supaya bentuknya sama dengan detail (termasuk nama aktor dan komponen).</summary>
        public async Task<UnitCostTariffDetailResponse?> ToDetailResponseAsync(
            MstUnitCostTariff entity,
            CancellationToken cancellationToken = default)
            => await GetDetailAsync(entity.Id, cancellationToken);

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

        /// <summary>Pelanggaran index unik tertentu (PostgreSQL 23505 dengan nama index yang cocok).</summary>
        private static bool IsUniqueViolation(DbUpdateException exception, string indexName)
            => exception.InnerException is PostgresException postgres
               && postgres.SqlState == PostgresErrorCodes.UniqueViolation
               && string.Equals(postgres.ConstraintName, indexName, StringComparison.Ordinal);

        private static UnitCostTariffResult MapSaveConflict(DbUpdateException exception, string verb)
        {
            if (IsUniqueViolation(exception, MstUnitCostTariffConfiguration.ProcedureUniqueIndexName))
                return Failed(UnitCostTariffOutcome.DuplicateProcedure,
                    "Tindakan/Pelayanan ini sudah memiliki Tarif UC. Muat ulang lalu buka Tarif UC yang ada.");

            if (IsUniqueViolation(exception, MstUnitCostComponentConfiguration.CodeUniqueIndexName))
                return Failed(UnitCostTariffOutcome.Conflict,
                    "Kode Komponen UC bentrok dengan data lain. Muat ulang lalu coba lagi.");

            if (IsUniqueViolation(exception, MstUnitCostComponentConfiguration.NameUniqueIndexName))
                return Failed(UnitCostTariffOutcome.DuplicateComponent,
                    "Ada komponen Unit Cost dengan nama yang sama dalam Tarif UC ini. Muat ulang lalu coba lagi.");

            return Failed(UnitCostTariffOutcome.Conflict,
                $"Tarif Unit Cost gagal {verb} karena bentrok dengan data lain. Muat ulang lalu coba lagi.");
        }

        private static string DuplicateProcedureMessage(string existingCode)
            => $"Tindakan/Pelayanan ini sudah memiliki Tarif UC ({existingCode}). Ubah Tarif UC yang ada, bukan membuat yang baru.";

        private static string DuplicateComponentMessage(string name)
            => $"Komponen Unit Cost \"{name}\" sudah ada dalam Tarif UC ini.";

        private static string? NormalizeText(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static UnitCostTariffResult Failed(UnitCostTariffOutcome outcome, string message)
            => new(outcome, null, message);

        private static UnitCostTariffResult Succeeded(MstUnitCostTariff entity, string message)
            => new(UnitCostTariffOutcome.Success, entity, message);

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

        private static List<UnitCostTariffCustomPeriodOptionResponse> BuildCustomPeriodOptions() => new()
        {
            new() { Value = "today", Label = "Hari ini", Description = "Tarif UC yang dibuat hari ini." },
            new() { Value = "yesterday", Label = "Kemarin", Description = "Tarif UC yang dibuat kemarin." },
            new() { Value = "last7days", Label = "7 hari terakhir", Description = "Tarif UC yang dibuat dalam 7 hari terakhir." },
            new() { Value = "last30days", Label = "30 hari terakhir", Description = "Tarif UC yang dibuat dalam 30 hari terakhir." },
            new() { Value = "thisMonth", Label = "Bulan ini", Description = "Tarif UC yang dibuat pada bulan berjalan." },
            new() { Value = "lastMonth", Label = "Bulan lalu", Description = "Tarif UC yang dibuat pada bulan sebelumnya." },
            new() { Value = "thisYear", Label = "Tahun ini", Description = "Tarif UC yang dibuat pada tahun berjalan." },
            new() { Value = "custom", Label = "Custom", Description = "Gunakan tanggal mulai dan tanggal akhir.", UsesStartDate = true, UsesEndDate = true }
        };

        private static List<UnitCostTariffQueryParameterInfoResponse> BuildQueryParameterInfo() => new()
        {
            new() { Name = "startDate", Type = "date", Description = "Tanggal awal berdasarkan tanggal pembuatan.", Example = "2026-12-01" },
            new() { Name = "endDate", Type = "date", Description = "Tanggal akhir (inklusif) berdasarkan tanggal pembuatan.", Example = "2026-12-31" },
            new() { Name = "customPeriod", Type = "string", Description = "Preset periode. Jika bukan custom, startDate dan endDate diabaikan.", Example = "thisMonth" },
            new() { Name = "search", Type = "string", Description = "Pencarian kode Tarif UC, kode tindakan, atau nama tindakan/pelayanan.", Example = "konsultasi" },
            new() { Name = "isActive", Type = "boolean", Description = "Filter status aktif.", Example = "true" },
            new() { Name = "sortBy", Type = "string", Description = "unitCostTariffCode, procedureName, unitCostAmount, createDateTime, updateDateTime, isActive.", Example = "createDateTime" },
            new() { Name = "sortDirection", Type = "string", Description = "asc atau desc.", Example = "desc" },
            new() { Name = "pageNumber", Type = "integer", Description = "Nomor halaman.", Example = "1" },
            new() { Name = "pageSize", Type = "integer", Description = "Jumlah data per halaman (maksimal 100).", Example = "25" }
        };

        private static List<UnitCostTariffFormFieldMetadataResponse> BuildFieldMetadata(bool isUpdate) => new()
        {
            new() { Name = "unitCostTariffCode", Label = "Kode Tarif UC", Section = "Tarif UC", InputType = "readonly", RequiredType = "AutoGenerated", MaxLength = 50, Description = "Dibuat otomatis oleh sistem dengan format UC-RSMMC-00001 dan tidak dapat diubah.", Example = "UC-RSMMC-00001", SortOrder = 1 },
            new() { Name = "procedureId", Label = "Tindakan/Pelayanan", Section = "Tarif UC", InputType = "select", IsRequiredOnCreate = true, IsRequiredOnUpdate = true, RequiredType = "Required", Description = "Satu tindakan/pelayanan hanya memiliki satu Tarif UC.", SortOrder = 2 },
            new() { Name = "unitCostAmount", Label = "Tarif Unit Cost", Section = "Tarif UC", InputType = "readonly", RequiredType = "Calculated", Description = "Dihitung otomatis: jumlah tarif komponen Unit Cost yang aktif. Komponen yang dinonaktifkan mengurangi tarif.", SortOrder = 3 },
            new() { Name = "isActive", Label = "Status Aktif", Section = "Tarif UC", InputType = "switch", Description = isUpdate ? "Nonaktif tidak menghapus data." : "Bawaan aktif.", SortOrder = 4 },
            new() { Name = "components[].id", Label = "ID Komponen", Section = "Komponen", InputType = "hidden", Description = "Diisi untuk komponen yang sudah ada saat ubah; kosong untuk komponen baru.", SortOrder = 5 },
            new() { Name = "components[].unitCostComponentCode", Label = "Kode Komponen UC", Section = "Komponen", InputType = "readonly", RequiredType = "AutoGenerated", MaxLength = 50, Description = "Dibuat otomatis oleh sistem dengan format UCC-RSMMC-00001 dan tidak dapat diubah.", Example = "UCC-RSMMC-00001", SortOrder = 6 },
            new() { Name = "components[].unitCostComponentName", Label = "Komponen Unit Cost", Section = "Komponen", InputType = "text", IsRequiredOnCreate = true, IsRequiredOnUpdate = true, RequiredType = "Required", MaxLength = NameMaxLength, Description = "Nama unik di dalam satu Tarif UC.", SortOrder = 7 },
            new() { Name = "components[].description", Label = "Deskripsi", Section = "Komponen", InputType = "textarea", RequiredType = "Optional", MaxLength = DescriptionMaxLength, Description = "Opsional. Penjelasan singkat komponen.", SortOrder = 8 },
            new() { Name = "components[].unitCostComponentRate", Label = "Tarif Komponen Unit Cost", Section = "Komponen", InputType = "currency", IsRequiredOnCreate = true, IsRequiredOnUpdate = true, RequiredType = "Required", Description = "Rupiah, tidak negatif, paling banyak dua desimal.", SortOrder = 9 },
            new() { Name = "components[].isActive", Label = "Status Aktif Komponen", Section = "Komponen", InputType = "switch", Description = "Nonaktif membuat tarif komponen tidak ikut dijumlahkan ke Tarif Unit Cost.", SortOrder = 10 }
        };

        private sealed class TariffRow
        {
            public Guid Id { get; set; }
            public string UnitCostTariffCode { get; set; } = string.Empty;
            public Guid ProcedureId { get; set; }
            public string ProcedureCode { get; set; } = string.Empty;
            public string ProcedureName { get; set; } = string.Empty;
            public decimal UnitCostAmount { get; set; }
            public int ComponentCount { get; set; }
            public int ActiveComponentCount { get; set; }
            public bool IsActive { get; set; }
            public Guid CreateBy { get; set; }
            public DateTime CreateDateTime { get; set; }
            public Guid UpdateBy { get; set; }
            public DateTime? UpdateDateTime { get; set; }
        }

        private sealed record NormalizedComponent(Guid? Id, string Name, string? Description, decimal Rate, bool IsActive, bool Deleted);

        private sealed record NormalizedComponents(List<NormalizedComponent> Items, string? Error)
        {
            public static NormalizedComponents Ok(List<NormalizedComponent> items) => new(items, null);

            public static NormalizedComponents Fail(string error) => new(new List<NormalizedComponent>(), error);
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

    public enum UnitCostTariffOutcome
    {
        Success = 0,
        NotFound = 1,
        Invalid = 2,
        DuplicateProcedure = 3,
        DuplicateComponent = 4,
        Conflict = 5,
        CodeAllocationFailed = 6,
        Unauthenticated = 7
    }

    public sealed record UnitCostTariffResult(UnitCostTariffOutcome Outcome, MstUnitCostTariff? Entity, string Message);

    public sealed record UnitCostTariffListResult(PagedResult<UnitCostTariffResponse>? Data, string? ErrorMessage)
    {
        public bool IsValid => ErrorMessage == null;

        public static UnitCostTariffListResult Ok(PagedResult<UnitCostTariffResponse> data) => new(data, null);

        public static UnitCostTariffListResult Invalid(string message) => new(null, message);
    }
}

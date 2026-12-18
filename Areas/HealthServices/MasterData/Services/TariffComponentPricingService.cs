using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.BloodBankManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Enums;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalCheckupManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>Kode galat mesin untuk harga tarif berbasis komponen (FIN-01 / TAR-BE). Dikirim di <c>errors.errorCode</c>.</summary>
    public static class TariffComponentErrorCodes
    {
        public const string Invalid = "TARIFF_COMPONENT_INVALID";
        public const string NotEligible = "TARIFF_COMPONENT_NOT_ELIGIBLE";
        public const string UnitCostUnavailable = "TARIFF_COMPONENT_UNIT_COST_UNAVAILABLE";
        public const string DoctorServiceExceedsPrice = "TARIFF_COMPONENT_DOCTOR_SERVICE_EXCEEDS_PRICE";
        public const string Referenced = "TARIFF_COMPONENT_REFERENCED";
        public const string Overlap = "TARIFF_COMPONENT_OVERLAP";
        public const string Stale = "TARIFF_COMPONENT_STALE";
        public const string PriceLocked = "TARIFF_COMPONENT_PRICE_LOCKED";
        public const string NotComponentBased = "TARIFF_COMPONENT_NOT_COMPONENT_BASED";
        public const string NotFound = "TARIFF_COMPONENT_NOT_FOUND";

        /// <summary>Saklar pilot <c>Tariff:ComponentPricing:Enabled</c> mati: menyimpan komponen ditolak (409). Pratinjau, baca, dan kembali ke legacy tetap boleh.</summary>
        public const string Disabled = "TARIFF_COMPONENT_PRICING_DISABLED";
    }

    /// <summary>Penolakan terstruktur: <see cref="StatusCode"/> 400/404/409, <see cref="Code"/> dari <see cref="TariffComponentErrorCodes"/>.</summary>
    public sealed class TariffComponentException : Exception
    {
        public TariffComponentException(string code, string message, int statusCode, string? field = null)
            : base(message)
        {
            Code = code;
            StatusCode = statusCode;
            Field = field;
        }

        public string Code { get; }
        public int StatusCode { get; }
        public string? Field { get; }
    }

    /// <summary>Baris komponen yang sudah dinormalkan (kode huruf besar, nilai teruji) — belum dihitung rupiahnya.</summary>
    public sealed record NormalizedTariffComponent(
        string Code,
        string Name,
        string? Description,
        int SortOrder,
        string ValueType,
        string CalculationBasis,
        decimal InputValue,
        bool IsActive);

    public sealed record TariffComponentNormalization(
        IReadOnlyList<NormalizedTariffComponent> Components,
        TariffPricingViolation? Violation);

    /// <summary>
    /// Rumus harga komponen yang murni (tanpa akses data). Satu-satunya tempat pembulatan harga komponen.
    /// </summary>
    /// <remarks>
    /// Kebijakan pembulatan (searah dengan <see cref="TariffPricingService"/>, selalu ke ATAS):
    /// komponen <c>PERCENTAGE</c> = <c>ceil(UnitCost x persen / 100, 2 desimal)</c>; komponen <c>NOMINAL</c> = nilai masukan;
    /// harga tarif = <c>ceil(UnitCost + jumlah komponen aktif)</c> ke rupiah penuh. Harga tidak pernah lebih rendah dari nilai
    /// matematisnya dan dapat diketik pada isian harga bilangan bulat.
    /// </remarks>
    public static class TariffComponentCalculator
    {
        public const int MaxComponents = 30;
        public const decimal MaxNominal = 999_999_999_999.99m;
        public const string RoundingRule = "COMPONENT_CEILING_2DP__PRICE_CEILING_WHOLE_RUPIAH";

        private static readonly Regex CodePattern = new("^[A-Z0-9][A-Z0-9_\\-]*$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        /// <summary>Rupiah satu komponen. <paramref name="unitCost"/> hanya dipakai untuk <c>PERCENTAGE</c>.</summary>
        public static decimal CalculateAmount(string valueType, decimal inputValue, decimal unitCost)
            => valueType == MstTariffComponentValueTypes.Percentage
                ? Math.Ceiling(unitCost * inputValue / 100m * 100m) / 100m
                : inputValue;

        /// <summary>Harga tarif = Unit Cost + jumlah komponen aktif, dibulatkan KE ATAS ke rupiah penuh.</summary>
        public static decimal CalculatePrice(decimal unitCost, decimal componentTotal)
            => Math.Ceiling(unitCost + componentTotal);

        /// <summary>
        /// Validasi dan normalkan masukan klien: jumlah, kode/nama wajib dan unik, jenis nilai dikenal, nilai tidak negatif
        /// dengan paling banyak dua desimal, persentase tidak melebihi kapasitas, dan paling sedikit satu komponen aktif.
        /// Urutan permintaan menjadi <c>SortOrder</c>.
        /// </summary>
        public static TariffComponentNormalization Normalize(IReadOnlyList<TariffComponentInput>? input)
        {
            var list = new List<NormalizedTariffComponent>();

            TariffComponentNormalization Fail(string field, string message)
                => new(list, new TariffPricingViolation(TariffComponentErrorCodes.Invalid, field, message));

            if (input == null || input.Count == 0)
                return Fail("components", "Komponen harga jual wajib diisi minimal satu.");

            if (input.Count > MaxComponents)
                return Fail("components", $"Komponen harga jual paling banyak {MaxComponents} baris.");

            var codes = new HashSet<string>(StringComparer.Ordinal);
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (var i = 0; i < input.Count; i++)
            {
                var row = input[i];
                var label = $"Komponen baris {i + 1}";
                var field = $"components[{i}]";

                var code = (row.ComponentCode ?? string.Empty).Trim().ToUpperInvariant();
                if (code.Length == 0)
                    return Fail($"{field}.componentCode", $"{label}: kode wajib diisi.");
                if (code.Length > 50 || !CodePattern.IsMatch(code))
                    return Fail($"{field}.componentCode", $"{label}: kode hanya boleh huruf, angka, garis bawah, atau strip (maksimal 50 karakter).");
                if (!codes.Add(code))
                    return Fail($"{field}.componentCode", $"{label}: kode {code} dipakai dua kali.");

                var name = (row.ComponentName ?? string.Empty).Trim();
                if (name.Length == 0)
                    return Fail($"{field}.componentName", $"{label}: nama wajib diisi.");
                if (name.Length > 150)
                    return Fail($"{field}.componentName", $"{label}: nama maksimal 150 karakter.");
                if (!names.Add(name))
                    return Fail($"{field}.componentName", $"{label}: nama \"{name}\" dipakai dua kali.");

                var description = string.IsNullOrWhiteSpace(row.Description) ? null : row.Description.Trim();
                if (description != null && description.Length > 250)
                    return Fail($"{field}.description", $"{label}: keterangan maksimal 250 karakter.");

                var valueType = (row.ValueType ?? string.Empty).Trim().ToUpperInvariant();
                if (!MstTariffComponentValueTypes.IsKnown(valueType))
                    return Fail($"{field}.valueType", $"{label}: jenis nilai harus NOMINAL atau PERCENTAGE.");

                var basis = string.IsNullOrWhiteSpace(row.CalculationBasis)
                    ? MstTariffComponentBases.UnitCost
                    : row.CalculationBasis.Trim().ToUpperInvariant();
                if (!MstTariffComponentBases.IsKnown(basis))
                    return Fail($"{field}.calculationBasis", $"{label}: dasar perhitungan hanya UNIT_COST.");

                if (!row.InputValue.HasValue)
                    return Fail($"{field}.inputValue", $"{label}: nilai wajib diisi.");

                var value = row.InputValue.Value;
                if (value < 0m)
                    return Fail($"{field}.inputValue", $"{label}: nilai tidak boleh negatif.");
                if (decimal.Round(value, 2) != value)
                    return Fail($"{field}.inputValue", $"{label}: nilai paling banyak dua angka di belakang koma.");
                if (valueType == MstTariffComponentValueTypes.Percentage && value > TariffPricingService.MaxProfitPercentage)
                    return Fail($"{field}.inputValue", $"{label}: persentase terlalu besar (maksimal {TariffPricingService.MaxProfitPercentage.ToString("0.##", CultureInfo.InvariantCulture)}%).");
                if (valueType == MstTariffComponentValueTypes.Nominal && value > MaxNominal)
                    return Fail($"{field}.inputValue", $"{label}: nominal terlalu besar.");

                list.Add(new NormalizedTariffComponent(code, name, description, i + 1, valueType, basis, value, row.IsActive));
            }

            if (!list.Any(x => x.IsActive))
                return Fail("components", "Minimal satu komponen harga jual harus aktif.");

            return new TariffComponentNormalization(list, null);
        }
    }

    /// <summary>
    /// Mesin harga tarif berbasis komponen (FIN-01 BACKEND, TAR-BE-01..09).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Harga = Unit Cost aktif + komponen harga jual (<see cref="MstTariffComponent"/>), seluruhnya dihitung backend; klien tidak
    /// pernah mengirim hasil hitung. Mode saling eksklusif per tarif: pada <c>COMPONENT_BASED</c> persentase keuntungan kosong
    /// dan tidak dijumlahkan. Tarif lama tetap <c>LEGACY_PRICE</c> dan tidak pernah dikonversi massal.
    /// </para>
    /// <para>
    /// Versi harga tanpa tabel versi: tarif yang sudah dirujuk transaksi tidak boleh diubah komponennya; tutup tanggal efektifnya
    /// dan buat baris tarif baru. Interval efektif tarif aktif dengan dimensi yang sama tidak boleh tumpang tindih
    /// (<c>mulai &lt;= t &lt; akhir</c>, akhir eksklusif — sama dengan pemilih tarif Billing).
    /// </para>
    /// <para>
    /// Perubahan Unit Cost hanya menandai tarif "perlu review" (<see cref="TariffPricingService.ReviewComponentBased"/>); harga dan
    /// tagihan lama tidak pernah berubah otomatis.
    /// </para>
    /// </remarks>
    public class TariffComponentPricingService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly TariffPricingService _pricingService;
        private readonly IConfiguration? _configuration;

        public const string EnabledConfigKey = "Tariff:ComponentPricing:Enabled";

        public TariffComponentPricingService(
            ApplicationDbContext dbContext,
            TariffPricingService pricingService,
            IConfiguration? configuration = null)
        {
            _dbContext = dbContext;
            _pricingService = pricingService;
            _configuration = configuration;
        }

        /// <summary>
        /// Saklar pilot (Fase 3): menyimpan komponen hanya bila <c>Tariff:ComponentPricing:Enabled</c> bernilai true. Bawaan MATI,
        /// termasuk saat konfigurasi tidak ada. Dibaca setiap permintaan sehingga perubahan konfigurasi berlaku tanpa kode baru.
        /// Mematikannya tidak mengubah tarif yang sudah berbasis komponen dan tidak menutup jalan kembali ke legacy.
        /// </summary>
        public bool IsEnabled => _configuration?.GetValue<bool>(EnabledConfigKey) ?? false;

        // ---------------------------------------------------------------- util

        public static string VersionToken(DateTime createDateTime, DateTime? updateDateTime)
            => (updateDateTime ?? createDateTime).Ticks.ToString(CultureInfo.InvariantCulture);

        private static DateTime UtcNowMicros()
        {
            var now = DateTime.UtcNow;
            return new DateTime(now.Ticks - now.Ticks % 10, DateTimeKind.Utc);
        }

        private const string StaleMessage =
            "Tarif sudah diperbarui pengguna lain sejak Anda membukanya. Muat ulang lalu ulangi perubahan Anda.";

        private const string ReferencedMessage =
            "Tarif ini sudah dipakai transaksi (tagihan, tindakan, laboratorium, jasa medis, bank darah, atau paket MCU). " +
            "Komponennya tidak boleh diubah: tutup tanggal efektif tarif ini lalu buat tarif baru.";

        // ---------------------------------------------------------------- pratinjau (baca-saja)

        /// <summary>Hitung rincian usulan tanpa menyimpan apa pun. Pelanggaran dikembalikan di respons, bukan sebagai galat.</summary>
        public async Task<TariffComponentBreakdownResponse> PreviewAsync(
            Guid procedureId, IReadOnlyList<TariffComponentInput>? components, CancellationToken cancellationToken = default)
        {
            var mapping = await _pricingService.GetUnitCostMappingAsync(procedureId, lockMapping: false, cancellationToken);
            var normalization = TariffComponentCalculator.Normalize(components);
            var breakdown = BuildBreakdown(procedureId, mapping, normalization);
            breakdown.ComponentPricingEnabled = IsEnabled;
            return breakdown;
        }

        private static TariffComponentBreakdownResponse BuildBreakdown(
            Guid? procedureId, UnitCostMappingSnapshot mapping, TariffComponentNormalization normalization)
        {
            var isMapped = mapping.Status == TariffPricingMappingStatuses.MappedActive && mapping.UnitCostAmount.HasValue;
            var unitCost = isMapped ? mapping.UnitCostAmount : null;

            var response = new TariffComponentBreakdownResponse
            {
                ProcedureId = procedureId,
                MappingStatus = mapping.Status,
                MappingStatusMessage = mapping.Message,
                UnitCostTariffCode = mapping.UnitCostTariffCode,
                UnitCostAmount = unitCost
            };

            foreach (var line in normalization.Components)
            {
                var amount = line.ValueType == MstTariffComponentValueTypes.Nominal
                    ? line.InputValue
                    : unitCost.HasValue
                        ? TariffComponentCalculator.CalculateAmount(line.ValueType, line.InputValue, unitCost.Value)
                        : 0m;

                response.Components.Add(new TariffComponentLineResponse
                {
                    ComponentCode = line.Code,
                    ComponentName = line.Name,
                    Description = line.Description,
                    SortOrder = line.SortOrder,
                    ValueType = line.ValueType,
                    CalculationBasis = line.CalculationBasis,
                    InputValue = line.InputValue,
                    CalculatedAmount = amount,
                    IsActive = line.IsActive
                });
            }

            if (normalization.Violation != null)
            {
                response.ViolationCode = normalization.Violation.Code;
                response.ViolationMessage = normalization.Violation.Message;
                return response;
            }

            if (!unitCost.HasValue)
            {
                response.ViolationCode = TariffComponentErrorCodes.UnitCostUnavailable;
                response.ViolationMessage =
                    "Harga berbasis komponen membutuhkan Unit Cost aktif untuk tindakan ini. " + mapping.Message;
                return response;
            }

            response.ComponentTotal = response.Components.Where(x => x.IsActive).Sum(x => x.CalculatedAmount);
            response.ComputedPrice = TariffComponentCalculator.CalculatePrice(unitCost.Value, response.ComponentTotal.Value);
            return response;
        }

        // ---------------------------------------------------------------- baca tarif tersimpan

        public async Task<TariffComponentDetailResponse?> GetAsync(Guid tariffId, CancellationToken cancellationToken = default)
        {
            var tariff = await _dbContext.Set<MstTariff>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == tariffId && !x.IsDelete, cancellationToken);
            if (tariff == null)
                return null;

            var stored = await _dbContext.Set<MstTariffComponent>()
                .AsNoTracking()
                .Where(x => x.TariffId == tariffId && !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.ComponentCode)
                .ToListAsync(cancellationToken);

            var detail = new TariffComponentDetailResponse
            {
                TariffId = tariff.Id,
                TariffCode = tariff.TariffCode,
                ProcedureId = tariff.ProcedureId,
                PricingMode = tariff.PricingMode,
                ComponentPricingEnabled = IsEnabled,
                NormalPrice = tariff.NormalPrice,
                DoctorServiceAmount = tariff.DoctorServiceAmount,
                UnitCostSnapshotAmount = tariff.UnitCostSnapshotAmount,
                PricingCalculatedAt = tariff.PricingCalculatedAt,
                RowVersion = VersionToken(tariff.CreateDateTime, tariff.UpdateDateTime),
                ReviewStatus = TariffPricingReviewStatuses.NotApplicable,
                IsReferencedByTransactions = await IsReferencedAsync(tariffId, cancellationToken)
            };

            if (tariff.ProcedureId.HasValue)
            {
                var mapping = await _pricingService.GetUnitCostMappingAsync(tariff.ProcedureId.Value, false, cancellationToken);
                detail.MappingStatus = mapping.Status;
                detail.MappingStatusMessage = mapping.Message;
                detail.UnitCostTariffCode = mapping.UnitCostTariffCode;
                detail.UnitCostAmount = mapping.Status == TariffPricingMappingStatuses.MappedActive ? mapping.UnitCostAmount : null;

                if (tariff.PricingMode == MstTariffPricingModes.ComponentBased)
                    detail.ReviewStatus = TariffPricingService.ReviewComponentBased(mapping, tariff.UnitCostSnapshotAmount);
            }

            // Rupiah komponen adalah potret saat disimpan (bukan dihitung ulang dengan Unit Cost terkini): harga TIDAK berubah otomatis.
            foreach (var c in stored)
            {
                detail.Components.Add(new TariffComponentLineResponse
                {
                    Id = c.Id,
                    ComponentCode = c.ComponentCode,
                    ComponentName = c.ComponentName,
                    Description = c.Description,
                    SortOrder = c.SortOrder,
                    ValueType = c.ValueType,
                    CalculationBasis = c.CalculationBasis,
                    InputValue = c.InputValue,
                    CalculatedAmount = c.CalculatedAmount,
                    IsActive = c.IsActive
                });
            }

            if (tariff.PricingMode == MstTariffPricingModes.ComponentBased)
            {
                detail.ComponentTotal = detail.Components.Where(x => x.IsActive).Sum(x => x.CalculatedAmount);
                detail.ComputedPrice = tariff.NormalPrice;
            }

            return detail;
        }

        // ---------------------------------------------------------------- simpan

        /// <summary>
        /// Simpan seluruh komponen satu tarif dan jadikan tarif <c>COMPONENT_BASED</c>; harga normal ditetapkan backend
        /// (DEC-04). Atomik: kegagalan di mana pun membatalkan seluruh perubahan.
        /// </summary>
        public async Task<TariffComponentDetailResponse> SaveAsync(
            Guid tariffId, SaveTariffComponentsRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
        {
            if (!IsEnabled)
            {
                throw Fail(
                    TariffComponentErrorCodes.Disabled,
                    "Harga tarif berbasis komponen belum diaktifkan (masa pilot). Hubungi administrator sistem.",
                    409);
            }

            var normalization = TariffComponentCalculator.Normalize(request.Components);
            if (normalization.Violation != null)
                throw Fail(normalization.Violation.Code, normalization.Violation.Message, 400, normalization.Violation.Field);

            await using var lockTransaction = await BeginLockedAsync(tariffId, cancellationToken);

            var tariff = await _dbContext.Set<MstTariff>()
                .FirstOrDefaultAsync(x => x.Id == tariffId && !x.IsDelete, cancellationToken)
                ?? throw Fail(TariffComponentErrorCodes.NotFound, "Tariff tidak ditemukan.", 404);

            EnsureFresh(request.ExpectedRowVersion, tariff);
            EnsureEligible(tariff);

            if (await IsReferencedAsync(tariffId, cancellationToken))
                throw Fail(TariffComponentErrorCodes.Referenced, ReferencedMessage, 409);

            // FOR SHARE: perubahan Unit Cost oleh pengguna lain menunggu transaksi ini, atau sudah selesai lebih dulu.
            var mapping = await _pricingService.GetUnitCostMappingAsync(tariff.ProcedureId!.Value, lockMapping: true, cancellationToken);
            var breakdown = BuildBreakdown(tariff.ProcedureId, mapping, normalization);
            if (breakdown.ViolationCode != null)
                throw Fail(breakdown.ViolationCode, breakdown.ViolationMessage ?? "Komponen tidak valid.", 400);

            var price = breakdown.ComputedPrice!.Value;
            if (price > 999_999_999_999.99m)
                throw Fail(TariffComponentErrorCodes.Invalid, "Harga hasil hitung terlalu besar.", 400, "components");

            if (tariff.DoctorServiceAmount.HasValue && tariff.DoctorServiceAmount.Value > price)
            {
                throw Fail(
                    TariffComponentErrorCodes.DoctorServiceExceedsPrice,
                    "Komponen jasa dokter tarif ini melebihi harga hasil hitung. Turunkan jasa dokter atau naikkan komponen harga.",
                    400,
                    "doctorServiceAmount");
            }

            // Pemeriksaan tumpang tindih dilakukan SEBELUM entitas diubah agar penolakan tidak meninggalkan perubahan terlacak.
            if (tariff.IsActive)
                await EnsureNoOverlapAsync(tariff, cancellationToken);

            tariff.PricingMode = MstTariffPricingModes.ComponentBased;
            tariff.ProfitPercentage = null;

            var now = UtcNowMicros();
            tariff.NormalPrice = price;
            tariff.UnitCostSnapshotAmount = mapping.UnitCostAmount;
            tariff.PricingCalculatedAt = now;
            tariff.UpdateDateTime = now;
            tariff.UpdateBy = actorUserId;

            var existing = await _dbContext.Set<MstTariffComponent>()
                .Where(x => x.TariffId == tariffId && !x.IsDelete)
                .ToListAsync(cancellationToken);
            var byCode = existing.ToDictionary(x => x.ComponentCode, StringComparer.OrdinalIgnoreCase);
            var keep = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (var i = 0; i < normalization.Components.Count; i++)
            {
                var line = normalization.Components[i];
                var amount = breakdown.Components[i].CalculatedAmount;
                keep.Add(line.Code);

                if (byCode.TryGetValue(line.Code, out var row))
                {
                    row.UpdateDateTime = now;
                    row.UpdateBy = actorUserId;
                }
                else
                {
                    row = new MstTariffComponent
                    {
                        Id = Guid.NewGuid(),
                        TariffId = tariffId,
                        ComponentCode = line.Code,
                        CreateDateTime = now,
                        CreateBy = actorUserId
                    };
                    _dbContext.Set<MstTariffComponent>().Add(row);
                }

                row.ComponentName = line.Name;
                row.Description = line.Description;
                row.SortOrder = line.SortOrder;
                row.ValueType = line.ValueType;
                row.CalculationBasis = line.CalculationBasis;
                row.InputValue = line.InputValue;
                row.CalculatedAmount = amount;
                row.IsActive = line.IsActive;
            }

            foreach (var gone in existing.Where(x => !keep.Contains(x.ComponentCode)))
            {
                gone.IsDelete = true;
                gone.IsActive = false;
                gone.DeleteDateTime = now;
                gone.DeleteBy = actorUserId;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            if (lockTransaction != null)
                await lockTransaction.CommitAsync(cancellationToken);

            return (await GetAsync(tariffId, cancellationToken))!;
        }

        /// <summary>
        /// Tarif pengganti (alur DEC-06 tanpa tabel versi): menutup tarif berbasis komponen lama pada tanggal mulai tarif baru
        /// (akhir eksklusif), membuat baris tarif baru dengan dimensi dan komponen yang sama, lalu menghitung harga baru dari Unit
        /// Cost TERKINI. Satu transaksi: kegagalan di mana pun membatalkan seluruhnya. Berlaku juga untuk tarif yang sudah dirujuk
        /// transaksi (justru itulah kegunaannya); transaksi lama tetap menunjuk tarif lama dan harganya tidak berubah.
        /// </summary>
        public async Task<TariffSuccessorResponse> CreateSuccessorAsync(
            Guid sourceTariffId,
            CreateTariffSuccessorRequest request,
            Guid actorUserId,
            Func<Task<string>> generateTariffCode,
            CancellationToken cancellationToken = default)
        {
            if (!IsEnabled)
            {
                throw Fail(
                    TariffComponentErrorCodes.Disabled,
                    "Harga tarif berbasis komponen belum diaktifkan (masa pilot). Hubungi administrator sistem.",
                    409);
            }

            if (!request.EffectiveStartDate.HasValue)
                throw Fail(TariffComponentErrorCodes.Invalid, "Tanggal mulai tarif pengganti wajib diisi.", 400, "effectiveStartDate");

            var startDate = request.EffectiveStartDate.Value.Date;

            await using var lockTransaction = await BeginLockedAsync(sourceTariffId, cancellationToken);

            var source = await _dbContext.Set<MstTariff>()
                .FirstOrDefaultAsync(x => x.Id == sourceTariffId && !x.IsDelete, cancellationToken)
                ?? throw Fail(TariffComponentErrorCodes.NotFound, "Tariff tidak ditemukan.", 404);

            EnsureFresh(request.ExpectedRowVersion, source);

            if (source.PricingMode != MstTariffPricingModes.ComponentBased)
                throw Fail(TariffComponentErrorCodes.NotComponentBased, "Tarif pengganti hanya untuk tarif berbasis komponen.", 409);

            EnsureEligible(source);

            if (source.EffectiveStartDate.HasValue && startDate <= source.EffectiveStartDate.Value.Date)
            {
                throw Fail(
                    TariffComponentErrorCodes.Invalid,
                    "Tanggal mulai tarif pengganti harus setelah tanggal mulai tarif lama.",
                    400,
                    "effectiveStartDate");
            }

            if (source.EffectiveEndDate.HasValue && startDate >= source.EffectiveEndDate.Value.Date)
            {
                throw Fail(
                    TariffComponentErrorCodes.Invalid,
                    "Tanggal mulai tarif pengganti harus sebelum tanggal berakhir tarif lama.",
                    400,
                    "effectiveStartDate");
            }

            var inputs = (await _dbContext.Set<MstTariffComponent>()
                    .AsNoTracking()
                    .Where(x => x.TariffId == sourceTariffId && !x.IsDelete)
                    .OrderBy(x => x.SortOrder).ThenBy(x => x.ComponentCode)
                    .ToListAsync(cancellationToken))
                .Select(x => new TariffComponentInput
                {
                    ComponentCode = x.ComponentCode,
                    ComponentName = x.ComponentName,
                    Description = x.Description,
                    ValueType = x.ValueType,
                    CalculationBasis = x.CalculationBasis,
                    InputValue = x.InputValue,
                    IsActive = x.IsActive
                })
                .ToList();

            var now = UtcNowMicros();
            var originalEnd = source.EffectiveEndDate;

            var successor = new MstTariff
            {
                Id = Guid.NewGuid(),
                TariffCode = await generateTariffCode(),
                TariffName = source.TariffName,
                TariffCategoryId = source.TariffCategoryId,
                ServiceUnitId = source.ServiceUnitId,
                ClinicId = source.ClinicId,
                PatientClassId = source.PatientClassId,
                ProcedureId = source.ProcedureId,
                DrugId = source.DrugId,
                SurgeryComponentType = source.SurgeryComponentType,
                ChargeBasis = source.ChargeBasis,
                ChargeRounding = source.ChargeRounding,
                ExternalServiceCode = source.ExternalServiceCode,
                ExternalClassCode = source.ExternalClassCode,
                IsSurgeryRelated = source.IsSurgeryRelated,
                IsRoomCharge = source.IsRoomCharge,
                IsAdministrationFee = source.IsAdministrationFee,
                IsRegistrationFee = source.IsRegistrationFee,
                IsConsultationFee = source.IsConsultationFee,
                IsPackageTariff = source.IsPackageTariff,
                IsNeedDoctor = source.IsNeedDoctor,
                IsNeedApproval = source.IsNeedApproval,
                NormalPrice = source.NormalPrice, // sementara; ditimpa hitungan backend di SaveAsync
                DoctorServiceAmount = source.DoctorServiceAmount,
                IsTaxable = source.IsTaxable,
                SortOrder = source.SortOrder,
                Description = source.Description,
                IsActive = source.IsActive,
                EffectiveStartDate = startDate,
                EffectiveEndDate = originalEnd,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            // Tarif lama ditutup lebih dulu dan disimpan, supaya pemeriksaan tumpang tindih tarif baru melihat tanggal berakhirnya.
            source.EffectiveEndDate = startDate;
            source.UpdateDateTime = now;
            source.UpdateBy = actorUserId;
            _dbContext.Set<MstTariff>().Add(successor);
            await _dbContext.SaveChangesAsync(cancellationToken);

            // Memakai transaksi yang sama (BeginLockedAsync mengembalikan null bila transaksi sudah ada), sehingga atomik.
            var detail = await SaveAsync(
                successor.Id,
                new SaveTariffComponentsRequest { Components = inputs },
                actorUserId,
                cancellationToken);

            if (lockTransaction != null)
                await lockTransaction.CommitAsync(cancellationToken);

            return new TariffSuccessorResponse
            {
                PreviousTariffId = source.Id,
                PreviousTariffCode = source.TariffCode,
                PreviousEffectiveEndDate = source.EffectiveEndDate,
                NewTariffId = successor.Id,
                NewTariffCode = successor.TariffCode,
                NewTariff = detail
            };
        }

        /// <summary>
        /// Kembalikan tarif ke <c>LEGACY_PRICE</c>: komponen dihapus-lunak, harga normal tersimpan DIPERTAHANKAN (tidak berubah),
        /// persentase keuntungan tetap kosong sampai diisi lewat pengubahan tarif biasa.
        /// </summary>
        public async Task<TariffComponentDetailResponse> RevertToLegacyAsync(
            Guid tariffId, string? expectedRowVersion, Guid actorUserId, CancellationToken cancellationToken = default)
        {
            await using var lockTransaction = await BeginLockedAsync(tariffId, cancellationToken);

            var tariff = await _dbContext.Set<MstTariff>()
                .FirstOrDefaultAsync(x => x.Id == tariffId && !x.IsDelete, cancellationToken)
                ?? throw Fail(TariffComponentErrorCodes.NotFound, "Tariff tidak ditemukan.", 404);

            EnsureFresh(expectedRowVersion, tariff);

            if (tariff.PricingMode != MstTariffPricingModes.ComponentBased)
                throw Fail(TariffComponentErrorCodes.NotComponentBased, "Tarif ini tidak berbasis komponen.", 409);

            if (await IsReferencedAsync(tariffId, cancellationToken))
                throw Fail(TariffComponentErrorCodes.Referenced, ReferencedMessage, 409);

            var now = UtcNowMicros();
            var components = await _dbContext.Set<MstTariffComponent>()
                .Where(x => x.TariffId == tariffId && !x.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var c in components)
            {
                c.IsDelete = true;
                c.IsActive = false;
                c.DeleteDateTime = now;
                c.DeleteBy = actorUserId;
            }

            tariff.PricingMode = MstTariffPricingModes.LegacyPrice;
            tariff.UnitCostSnapshotAmount = null;
            tariff.PricingCalculatedAt = null;
            tariff.UpdateDateTime = now;
            tariff.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);
            if (lockTransaction != null)
                await lockTransaction.CommitAsync(cancellationToken);

            return (await GetAsync(tariffId, cancellationToken))!;
        }

        // ---------------------------------------------------------------- aturan bersama

        /// <summary>Tarif yang boleh berbasis komponen: tarif tindakan murni (bukan obat, paket, operasi, kamar).</summary>
        public static void EnsureEligible(MstTariff tariff)
        {
            if (!tariff.ProcedureId.HasValue)
                throw NotEligible("Harga berbasis komponen hanya untuk tarif yang terhubung ke tindakan.");
            if (tariff.DrugId.HasValue)
                throw NotEligible("Tarif obat tidak dapat berbasis komponen.");
            if (tariff.SurgeryComponentType != MstSurgeryComponentType.None || tariff.IsSurgeryRelated)
                throw NotEligible("Tarif komponen operasi tidak dapat berbasis komponen.");
            if (tariff.IsPackageTariff)
                throw NotEligible("Tarif paket tidak dapat berbasis komponen.");
            if (tariff.IsRoomCharge)
                throw NotEligible("Tarif kamar tidak dapat berbasis komponen.");
        }

        private static TariffComponentException NotEligible(string message)
            => Fail(TariffComponentErrorCodes.NotEligible, message, 400);

        /// <summary>Tarif sudah dirujuk transaksi sehingga komponennya terkunci (tutup tanggal efektif dan buat tarif baru).</summary>
        public async Task<bool> IsReferencedAsync(Guid tariffId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<BilInvoiceItem>().AsNoTracking().AnyAsync(x => x.TariffId == tariffId, cancellationToken)
                || await _dbContext.Set<TrxPatientProcedure>().AsNoTracking().AnyAsync(x => x.TariffId == tariffId, cancellationToken)
                || await _dbContext.Set<LabExamination>().AsNoTracking().AnyAsync(x => x.TariffId == tariffId, cancellationToken)
                || await _dbContext.Set<MdfServiceFeeDetail>().AsNoTracking().AnyAsync(x => x.TariffId == tariffId, cancellationToken)
                || await _dbContext.Set<BbkBloodBankProcedure>().AsNoTracking().AnyAsync(x => x.TariffId == tariffId, cancellationToken)
                || await _dbContext.Set<McuPackageCompanyPrice>().AsNoTracking().AnyAsync(x => x.TariffId == tariffId, cancellationToken);
        }

        /// <summary>
        /// Dua tarif aktif dengan dimensi sama (kategori, unit, klinik, kelas, tindakan, obat, komponen operasi) tidak boleh
        /// punya interval efektif yang tumpang tindih. Akhir EKSKLUSIF (<c>mulai &lt;= t &lt; akhir</c>), seperti pemilih tarif Billing.
        /// Dikunci advisory per dimensi agar dua penyimpanan serentak tidak sama-sama lolos. Dipanggil di dalam transaksi pemanggil.
        /// </summary>
        public async Task EnsureNoOverlapAsync(MstTariff candidate, CancellationToken cancellationToken = default)
        {
            if (_dbContext.Database.IsNpgsql())
            {
                var key = string.Join('|', "MstTariffDim",
                    candidate.TariffCategoryId, candidate.ServiceUnitId, candidate.ClinicId, candidate.PatientClassId,
                    candidate.ProcedureId, candidate.DrugId, (int)candidate.SurgeryComponentType);
                await _dbContext.Database.ExecuteSqlInterpolatedAsync(
                    $"SELECT pg_advisory_xact_lock(hashtext({key}))", cancellationToken);
            }

            var siblings = await _dbContext.Set<MstTariff>()
                .AsNoTracking()
                .Where(x => x.Id != candidate.Id
                    && !x.IsDelete && !x.IsCancel && x.IsActive
                    && x.TariffCategoryId == candidate.TariffCategoryId
                    && x.ServiceUnitId == candidate.ServiceUnitId
                    && x.ClinicId == candidate.ClinicId
                    && x.PatientClassId == candidate.PatientClassId
                    && x.ProcedureId == candidate.ProcedureId
                    && x.DrugId == candidate.DrugId
                    && x.SurgeryComponentType == candidate.SurgeryComponentType)
                .Select(x => new { x.TariffCode, x.EffectiveStartDate, x.EffectiveEndDate })
                .ToListAsync(cancellationToken);

            foreach (var other in siblings)
            {
                if (Overlaps(candidate.EffectiveStartDate, candidate.EffectiveEndDate, other.EffectiveStartDate, other.EffectiveEndDate))
                {
                    throw Fail(
                        TariffComponentErrorCodes.Overlap,
                        $"Interval tanggal efektif tumpang tindih dengan tarif aktif {other.TariffCode} yang dimensinya sama. " +
                        "Tutup tanggal efektif tarif lama (tanggal akhir = tanggal mulai tarif baru) atau nonaktifkan salah satunya.",
                        409,
                        "effectiveStartDate");
                }
            }
        }

        /// <summary>Interval setengah-terbuka <c>[mulai, akhir)</c>; <c>null</c> = tak terbatas. Murni, dapat diuji.</summary>
        public static bool Overlaps(DateTime? aStart, DateTime? aEnd, DateTime? bStart, DateTime? bEnd)
        {
            var aStartsBeforeBEnds = !aStart.HasValue || !bEnd.HasValue || aStart.Value.Date < bEnd.Value.Date;
            var bStartsBeforeAEnds = !bStart.HasValue || !aEnd.HasValue || bStart.Value.Date < aEnd.Value.Date;
            return aStartsBeforeBEnds && bStartsBeforeAEnds;
        }

        private static void EnsureFresh(string? expectedRowVersion, MstTariff tariff)
        {
            if (!string.IsNullOrWhiteSpace(expectedRowVersion)
                && !string.Equals(expectedRowVersion.Trim(), VersionToken(tariff.CreateDateTime, tariff.UpdateDateTime), StringComparison.Ordinal))
            {
                throw Fail(TariffComponentErrorCodes.Stale, StaleMessage, 409);
            }
        }

        private static TariffComponentException Fail(string code, string message, int status, string? field = null)
            => new(code, message, status, field);

        /// <summary>Transaksi + kunci baris tarif <c>FOR UPDATE</c> (PostgreSQL). <c>null</c> bila pemanggil sudah memegang transaksi.</summary>
        private async Task<IDbContextTransaction?> BeginLockedAsync(Guid tariffId, CancellationToken cancellationToken)
        {
            if (_dbContext.Database.CurrentTransaction != null)
                return null;

            var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            if (_dbContext.Database.IsNpgsql())
            {
                await _dbContext.Database.ExecuteSqlRawAsync(
                    "SELECT 1 FROM public.\"MstTariff\" WHERE \"Id\" = {0} FOR UPDATE", [tariffId], cancellationToken);
            }

            return transaction;
        }
    }
}

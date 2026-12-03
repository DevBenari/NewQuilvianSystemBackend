using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;

/// <summary>
/// Pengaturan "Cakupan Penjamin" biaya ambulans. Satu-satunya yang diatur adalah nilai
/// <c>MstTariffCategory.IsCoveredByInsuranceDefault</c> pada kategori AMBULANCE: kolom yang SUDAH ada dan yang sama dibaca
/// oleh resolver harga (<see cref="BillingAmbulancePriceResolver"/>) dan kalkulasi Billing
/// (<c>BillingCalculationService</c>, penentuan <c>Coverable</c>). Tidak ada tabel, kolom, atau migration baru, dan tidak ada
/// aturan tanggungan yang diubah di sini: aturan (MstInsuranceCoverageRule) dan kontrak harga (MstInsuranceTariff) tetap
/// dikelola di layar masing-masing.
///
/// Mengubah pengaturan ini TIDAK menulis ulang invoice, trip, atau snapshot yang sudah ada. Ia hanya memengaruhi penilaian
/// berikutnya: harga perjalanan yang baru dicatat dan perhitungan ulang invoice yang masih terbuka.
///
/// Ringkasan kesiapan per penjamin bersifat informasi (apakah kontrak dan aturan ambulans sudah ada), supaya pemilik proses
/// tahu penjamin mana yang akan ditahan Billing (409 NEEDS_VERIFICATION) bila pengaturan dinyalakan.
/// </summary>
public sealed class BillingAmbulanceCoverageSettingService
{
    private const string LogCategory = "HealthServices.BillingManagement.Billing";
    private const int MaxProviders = 200;

    private readonly ApplicationDbContext _dbContext;
    private readonly LoggerService _loggerService;

    public BillingAmbulanceCoverageSettingService(ApplicationDbContext dbContext, LoggerService loggerService)
    {
        _dbContext = dbContext;
        _loggerService = loggerService;
    }

    public async Task<AmbulanceCoverageSettingResponse> GetAsync(CancellationToken cancellationToken)
    {
        var category = await FindCategoryAsync(tracking: false, cancellationToken);
        return await BuildResponseAsync(category, cancellationToken);
    }

    public async Task<AmbulanceCoverageSettingResponse> UpdateAsync(
        bool isCoverableByInsurance,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        var category = await FindCategoryAsync(tracking: true, cancellationToken);

        if (category is null || category.IsDelete)
            throw new BillingAmbulanceTariffService.AmbulanceTariffConflictException(
                "Kategori Layanan Ambulans belum ada. Simpan satu tarif ambulans lebih dulu; kategori dibuat otomatis saat itu.");

        if (!category.IsActive)
            throw new BillingAmbulanceTariffService.AmbulanceTariffValidationException(
                "Kategori Layanan Ambulans sedang nonaktif. Aktifkan lebih dulu di Kategori Tarif.");

        if (category.IsCoveredByInsuranceDefault != isCoverableByInsurance)
        {
            var previous = category.IsCoveredByInsuranceDefault;
            category.IsCoveredByInsuranceDefault = isCoverableByInsurance;
            category.UpdateDateTime = DateTime.UtcNow;
            category.UpdateBy = actorUserId;
            await _dbContext.SaveChangesAsync(cancellationToken);

            // Invoice, trip, dan snapshot harga yang sudah tercatat tidak ditulis ulang oleh perubahan ini.
            await _loggerService.AuditAsync(LogCategory, "AmbulanceCoverageSetting.Update",
                "Pengaturan cakupan penjamin biaya ambulans diubah.", new
                {
                    CategoryId = category.Id,
                    category.TariffCategoryCode,
                    PreviousIsCoverableByInsurance = previous,
                    IsCoverableByInsurance = isCoverableByInsurance,
                    ActorUserId = actorUserId
                });
        }

        return await BuildResponseAsync(category, cancellationToken);
    }

    private Task<MstTariffCategory?> FindCategoryAsync(bool tracking, CancellationToken cancellationToken)
    {
        var query = tracking ? _dbContext.MstTariffCategories : _dbContext.MstTariffCategories.AsNoTracking();
        return query.IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.TariffCategoryCode == BillingAmbulanceCatalog.TariffCategoryCode, cancellationToken);
    }

    private async Task<AmbulanceCoverageSettingResponse> BuildResponseAsync(
        MstTariffCategory? category,
        CancellationToken cancellationToken)
    {
        var response = new AmbulanceCoverageSettingResponse
        {
            TariffCategoryCode = BillingAmbulanceCatalog.TariffCategoryCode,
            TariffCategoryName = BillingAmbulanceCatalog.TariffCategoryName,
            CategoryExists = category is { IsDelete: false },
            CategoryIsActive = category is { IsDelete: false, IsActive: true }
        };

        if (category is null || category.IsDelete)
            return response;

        response.IsCoverableByInsurance = category.IsCoveredByInsuranceDefault;
        response.UpdatedAt = category.UpdateDateTime ?? category.CreateDateTime;

        if (!category.IsActive)
            return response;

        var now = DateTime.UtcNow;
        var date = AppDateTimeHelper.OperationalDate().Date;
        var codes = BillingAmbulanceCatalog.TariffClassification.Keys.Select(x => x.ToUpperInvariant()).ToList();

        // Tarif yang benar-benar dapat dipakai hari ini (sama dengan pilihan layar Biaya Ambulans).
        var tariffIds = await _dbContext.MstTariffs.AsNoTracking()
            .Where(x => x.TariffCategoryId == category.Id
                && codes.Contains(x.TariffCode)
                && !x.IsDelete && !x.IsCancel && x.IsActive
                && x.NormalPrice > 0
                && (x.EffectiveStartDate == null || x.EffectiveStartDate <= now)
                && (x.EffectiveEndDate == null || now < x.EffectiveEndDate))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        response.UsableTariffCount = tariffIds.Count;
        if (tariffIds.Count == 0)
            return response;

        var providers = await _dbContext.MstInsuranceProviders.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive)
            .OrderBy(x => x.SortOrder).ThenBy(x => x.InsuranceProviderName)
            .Take(MaxProviders)
            .Select(x => new { x.Id, x.InsuranceProviderName })
            .ToListAsync(cancellationToken);
        if (providers.Count == 0)
            return response;

        var providerIds = providers.Select(x => x.Id).ToList();
        var categoryId = category.Id;

        var contracts = await _dbContext.Set<MstInsuranceTariff>().AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive
                && providerIds.Contains(x.InsuranceProviderId)
                && tariffIds.Contains(x.TariffId)
                && (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= date)
                && (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value.Date >= date))
            .Select(x => new { x.InsuranceProviderId, x.TariffId })
            .ToListAsync(cancellationToken);

        var rules = await _dbContext.MstInsuranceCoverageRules.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive
                && providerIds.Contains(x.InsuranceProviderId)
                && x.CoverageStatus.ToLower() != "notcovered"
                && x.CoveragePercent > 0
                && (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= date)
                && (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value.Date >= date)
                && ((x.ItemType.ToLower() == "tariff" && x.TariffId.HasValue && tariffIds.Contains(x.TariffId.Value))
                    || (x.ItemType.ToLower() == "servicecategory" && x.TariffCategoryId == categoryId)))
            .Select(x => new { x.InsuranceProviderId, x.ItemType, x.TariffId })
            .ToListAsync(cancellationToken);

        var items = new List<AmbulanceCoverageReadinessItem>();
        foreach (var provider in providers)
        {
            var contracted = contracts
                .Where(x => x.InsuranceProviderId == provider.Id)
                .Select(x => x.TariffId)
                .Distinct()
                .Count();

            var providerRules = rules.Where(x => x.InsuranceProviderId == provider.Id).ToList();
            var covered = providerRules.Any(x => string.Equals(x.ItemType, "ServiceCategory", StringComparison.OrdinalIgnoreCase))
                ? tariffIds.Count
                : providerRules
                    .Where(x => x.TariffId.HasValue)
                    .Select(x => x.TariffId!.Value)
                    .Distinct()
                    .Count(id => tariffIds.Contains(id));

            var readiness = contracted >= tariffIds.Count && covered >= tariffIds.Count
                ? BillingAmbulanceCoverageCodes.ReadinessReady
                : contracted == 0 && covered == 0
                    ? BillingAmbulanceCoverageCodes.ReadinessNotReady
                    : BillingAmbulanceCoverageCodes.ReadinessPartial;

            items.Add(new AmbulanceCoverageReadinessItem
            {
                InsuranceProviderId = provider.Id,
                InsuranceProviderName = provider.InsuranceProviderName,
                ContractedTariffCount = contracted,
                CoveredTariffCount = covered,
                Readiness = readiness
            });
        }

        response.Providers = items;
        response.ReadyProviderCount = items.Count(x => x.Readiness == BillingAmbulanceCoverageCodes.ReadinessReady);
        response.PartialProviderCount = items.Count(x => x.Readiness == BillingAmbulanceCoverageCodes.ReadinessPartial);
        response.NotReadyProviderCount = items.Count(x => x.Readiness == BillingAmbulanceCoverageCodes.ReadinessNotReady);
        return response;
    }
}

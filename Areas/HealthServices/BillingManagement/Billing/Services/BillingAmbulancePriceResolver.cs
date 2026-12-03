using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using System.Globalization;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;

/// <summary>
/// Satu-satunya tempat yang memutuskan HARGA SATUAN biaya ambulans (tarif RS reguler vs harga kontrak asuransi).
/// Memakai ulang <see cref="EncounterInsuranceService"/> (penanggung diverifikasi dari kunjungan, bukan dari payload
/// klien), predikat kandidat kontrak <see cref="InsuranceCoverageService.InsuranceTariffScope"/>, dan rumus harga kontrak
/// <see cref="InsuranceCoverageService.ResolveContractUnitPrice"/>. Tidak ada tabel baru dan tidak ada aturan harga baru.
///
/// Yang diputuskan di sini hanya HARGA. Nilai tanggungan penjamin, co-payment, dan sisa non-billable tetap dihitung
/// mesin coverage Billing (<see cref="IBillingCoverageAdapter"/> + <c>BillingCalculationService</c>) atas harga ini:
/// harga kontrak tidak pernah dipakai sebagai jumlah yang ditanggung.
///
/// Aturan:
///  1. Tanpa kunjungan sah: ESTIMATE (tarif RS), penanggung belum terverifikasi. Tidak boleh dipakai memposting charge.
///  2. Kategori ambulans belum berstatus dapat-ditanggung (IsCoveredByInsuranceDefault = false, keputusan pemilik proses
///     per BillingAmbulanceTariffService): item mengikuti jalur pasien, harga = tarif RS. Perilaku lama tidak berubah.
///  3. Penanggung Tunai: tarif RS. Penjamin perusahaan: tarif RS (buku tarif perusahaan tidak dievaluasi di sini).
///  4. Penanggung Asuransi: harga kontrak MstInsuranceTariff yang berlaku pada TANGGAL PELAYANAN OPERASIONAL (bukan
///     DateTime.UtcNow mentah). Kandidat dipilih deterministik: spesifisitas kelas pasien, lalu paket manfaat, lalu
///     Priority. Bila masih lebih dari satu: CONFIGURATION_ERROR (tidak ada pilihan diam-diam).
///  5. Asuransi tanpa kontrak yang sah, penanggung tidak dapat diverifikasi, atau harga kontrak kosong:
///     NEEDS_VERIFICATION. TIDAK dialihkan ke Tunai dan TIDAK jatuh ke tarif RS: posting ditahan.
/// </summary>
public sealed class BillingAmbulancePriceResolver
{
    private readonly ApplicationDbContext _dbContext;
    private readonly EncounterInsuranceService _encounterInsuranceService;

    public BillingAmbulancePriceResolver(
        ApplicationDbContext dbContext,
        EncounterInsuranceService encounterInsuranceService)
    {
        _dbContext = dbContext;
        _encounterInsuranceService = encounterInsuranceService;
    }

    public async Task<AmbulancePricingResponse> ResolveAsync(
        Guid? encounterId,
        MstTariff tariff,
        DateTime? serviceDate,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tariff);
        var map = await ResolveManyAsync(encounterId, [tariff], serviceDate, cancellationToken);
        return map[tariff.Id];
    }

    /// <summary>Resolusi untuk beberapa tarif sekaligus: penanggung dan kandidat kontrak dimuat sekali.</summary>
    public async Task<IReadOnlyDictionary<Guid, AmbulancePricingResponse>> ResolveManyAsync(
        Guid? encounterId,
        IReadOnlyCollection<MstTariff> tariffs,
        DateTime? serviceDate,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(tariffs);

        // Tanggal pelayanan = tanggal operasional RS (WIB), bukan tanggal UTC mentah.
        var date = (serviceDate ?? AppDateTimeHelper.OperationalDate()).Date;
        var result = new Dictionary<Guid, AmbulancePricingResponse>();
        if (tariffs.Count == 0)
            return result;

        if (encounterId is null || encounterId.Value == Guid.Empty)
        {
            foreach (var tariff in tariffs)
                result[tariff.Id] = Estimate(tariff, date);
            return result;
        }

        var categoryIds = tariffs.Select(x => x.TariffCategoryId).Distinct().ToList();
        var coverableCategoryIds = await _dbContext.MstTariffCategories.AsNoTracking()
            .Where(x => categoryIds.Contains(x.Id) && x.IsCoveredByInsuranceDefault)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        // Sumber pembayaran aktif kunjungan: sumber yang sama dengan RegistrationBillingCoverageAdapter, sehingga harga
        // dan mesin coverage membaca penanggung yang sama. Tanpa sumber aktif = Pribadi (sama dengan adapter).
        var paymentSource = await _dbContext.RegPatientEncounterGuarantors.AsNoTracking()
            .FirstOrDefaultAsync(x => x.EncounterId == encounterId.Value && x.IsActive && !x.IsDelete, cancellationToken);
        var paymentType = paymentSource?.PaymentType ?? EncounterPaymentType.Cash;

        EncounterInsuranceContext? insuranceContext = null;
        List<MstInsuranceTariff> candidates = [];
        string? unverifiedMessage = null;

        var needsInsurance = paymentType == EncounterPaymentType.Insurance
            && tariffs.Any(x => coverableCategoryIds.Contains(x.TariffCategoryId));
        if (needsInsurance)
        {
            // Konteks diambil pada saat pelayanan sebenarnya (kelas rawat ditentukan per waktu); tanggal kontrak
            // dipaksa ke tanggal operasional di bawah.
            insuranceContext = await _encounterInsuranceService.GetContextAsync(
                encounterId.Value, DateTime.UtcNow, cancellationToken);

            if (!insuranceContext.IsValid)
            {
                unverifiedMessage = insuranceContext.ErrorMessage ?? "Penanggung kunjungan tidak dapat diverifikasi.";
            }
            else if (!insuranceContext.IsInsuranceReady || !insuranceContext.InsuranceProviderId.HasValue)
            {
                unverifiedMessage = "Penanggung asuransi kunjungan belum siap digunakan (belum eligible, polis tidak aktif, atau perusahaan asuransi belum dipilih).";
            }
            else
            {
                insuranceContext.ServiceDate = date;
                var tariffIds = tariffs.Select(x => x.Id).ToList();
                candidates = await _dbContext.Set<MstInsuranceTariff>().AsNoTracking()
                    .Where(InsuranceCoverageService.InsuranceTariffScope(insuranceContext))
                    .Where(x => tariffIds.Contains(x.TariffId))
                    .ToListAsync(cancellationToken);
            }
        }

        foreach (var tariff in tariffs)
        {
            if (!coverableCategoryIds.Contains(tariff.TariffCategoryId))
            {
                result[tariff.Id] = HospitalPrice(
                    tariff, date,
                    BillingAmbulancePricingCodes.PayerCash,
                    BillingAmbulancePricingCodes.ReasonCategoryNotCoverable,
                    "Kategori ambulans belum ditetapkan dapat ditanggung penjamin (default master kategori), sehingga tagihan mengikuti tarif RS dan menjadi tanggungan pasien.");
                continue;
            }

            switch (paymentType)
            {
                case EncounterPaymentType.Insurance:
                    result[tariff.Id] = ResolveInsurance(tariff, date, insuranceContext, candidates, unverifiedMessage);
                    break;

                case EncounterPaymentType.CompanyGuarantor:
                    result[tariff.Id] = HospitalPrice(
                        tariff, date,
                        BillingAmbulancePricingCodes.PayerCompanyGuarantor,
                        BillingAmbulancePricingCodes.ReasonCompanyGuarantor,
                        "Penjamin perusahaan: biaya ambulans mengikuti tarif RS. Buku tarif perusahaan tidak dievaluasi pada layar ini.");
                    break;

                default:
                    result[tariff.Id] = HospitalPrice(
                        tariff, date,
                        BillingAmbulancePricingCodes.PayerCash,
                        BillingAmbulancePricingCodes.ReasonCashPayer,
                        "Pasien tunai: biaya ambulans mengikuti tarif RS.");
                    break;
            }
        }

        return result;
    }

    private static AmbulancePricingResponse ResolveInsurance(
        MstTariff tariff,
        DateTime date,
        EncounterInsuranceContext? context,
        IReadOnlyList<MstInsuranceTariff> allCandidates,
        string? unverifiedMessage)
    {
        if (context is null || unverifiedMessage is not null)
        {
            return Hold(
                tariff, date, context,
                BillingAmbulancePricingCodes.StatusNeedsVerification,
                BillingAmbulancePricingCodes.ReasonPayerNotVerified,
                $"{BillingAmbulancePricingCodes.ContractMissingMessage}. {unverifiedMessage} " +
                "Lengkapi data penjamin di Registrasi atau ubah penanggung lewat alur resmi Billing.");
        }

        var forTariff = allCandidates.Where(x => x.TariffId == tariff.Id).ToList();
        if (forTariff.Count == 0)
        {
            return Hold(
                tariff, date, context,
                BillingAmbulancePricingCodes.StatusNeedsVerification,
                BillingAmbulancePricingCodes.ReasonContractNotFound,
                $"{BillingAmbulancePricingCodes.ContractMissingMessage}. Belum ada kontrak ambulans aktif untuk " +
                $"{context.InsuranceProviderName ?? "asuransi ini"}{PlanSuffix(context)} pada {FormatDate(date)}. " +
                "Lengkapi di Master Data › Insurance Tariff atau ubah penanggung lewat alur resmi Billing.");
        }

        // Spesifisitas dulu (kelas pasien, lalu paket manfaat), lalu Priority. Urutan spesifisitas sama dengan
        // InsuranceCoverageService.SelectBestInsuranceTariff; Priority ditambahkan sebagai pemecah seri yang eksplisit.
        var best = forTariff
            .Select(x => (Item: x, Key: Rank(x)))
            .OrderByDescending(x => x.Key.HasClass)
            .ThenByDescending(x => x.Key.HasPlan)
            .ThenByDescending(x => x.Key.Priority)
            .ToList();
        var topKey = best[0].Key;
        var top = best.Where(x => x.Key == topKey).Select(x => x.Item).ToList();

        if (top.Count > 1)
        {
            return Hold(
                tariff, date, context,
                BillingAmbulancePricingCodes.StatusConfigurationError,
                BillingAmbulancePricingCodes.ReasonContractAmbiguous,
                "Konfigurasi kontrak ambulans ambigu: lebih dari satu kontrak aktif dengan kekhususan dan prioritas sama " +
                $"({string.Join(", ", top.Select(x => x.InsuranceTariffCode).OrderBy(x => x, StringComparer.Ordinal))}) pada {FormatDate(date)}. " +
                "Perbaiki periode atau prioritasnya di Master Data › Insurance Tariff.");
        }

        var chosen = top[0];
        var unitPrice = Math.Round(
            InsuranceCoverageService.ResolveContractUnitPrice(chosen, tariff.NormalPrice),
            2, MidpointRounding.AwayFromZero);
        if (unitPrice <= 0m)
        {
            return Hold(
                tariff, date, context,
                BillingAmbulancePricingCodes.StatusNeedsVerification,
                BillingAmbulancePricingCodes.ReasonContractPriceMissing,
                $"{BillingAmbulancePricingCodes.ContractMissingMessage}. Kontrak {chosen.InsuranceTariffCode} belum memiliki harga yang valid.");
        }

        var response = Base(tariff, date);
        response.Status = BillingAmbulancePricingCodes.StatusResolved;
        response.ReasonCode = BillingAmbulancePricingCodes.ReasonContractApplied;
        response.Message = $"Harga kontrak {context.InsuranceProviderName ?? "asuransi"}{PlanSuffix(context)} diterapkan " +
            $"(kontrak {chosen.InsuranceTariffCode}).";
        response.PayerKind = BillingAmbulancePricingCodes.PayerInsurance;
        response.PayerName = context.InsuranceProviderName;
        response.InsuranceProviderId = context.InsuranceProviderId;
        response.BenefitPlanCode = context.BenefitPlanCode;
        response.BenefitPlanName = context.BenefitPlanName;
        response.PricingSource = BillingAmbulancePricingCodes.SourceInsuranceContract;
        response.PriceBasis = DescribeBasis(chosen);
        response.UnitPrice = unitPrice;
        response.InsuranceTariffId = chosen.Id;
        response.InsuranceTariffCode = chosen.InsuranceTariffCode;
        response.InsuranceTariffName = chosen.InsuranceTariffName;
        response.ContractEffectiveStartDate = chosen.EffectiveStartDate;
        response.ContractEffectiveEndDate = chosen.EffectiveEndDate;
        response.IsNeedApproval = chosen.IsNeedApproval;
        response.BillingInstruction = chosen.BillingInstruction;
        response.ClaimInstruction = chosen.ClaimInstruction;
        return response;
    }

    private static (int HasClass, int HasPlan, int Priority) Rank(MstInsuranceTariff x) =>
        (x.PatientClassId.HasValue ? 1 : 0, string.IsNullOrWhiteSpace(x.BenefitPlanCode) ? 0 : 1, x.Priority);

    private static string DescribeBasis(MstInsuranceTariff chosen)
    {
        if (chosen.IsUsingContractPrice)
            return BillingAmbulancePricingCodes.BasisContractPrice;
        if (chosen.DiscountPercent.HasValue)
            return BillingAmbulancePricingCodes.BasisHospitalDiscountPercent;
        if (chosen.DiscountAmount.HasValue)
            return BillingAmbulancePricingCodes.BasisHospitalDiscountAmount;
        return BillingAmbulancePricingCodes.BasisContractPrice;
    }

    private static AmbulancePricingResponse Base(MstTariff tariff, DateTime date) => new()
    {
        RegularUnitPrice = tariff.NormalPrice,
        ServiceDate = date
    };

    private static AmbulancePricingResponse Estimate(MstTariff tariff, DateTime date)
    {
        var response = Base(tariff, date);
        response.Status = BillingAmbulancePricingCodes.StatusEstimate;
        response.ReasonCode = BillingAmbulancePricingCodes.ReasonNoEncounter;
        response.IsEstimate = true;
        response.PayerKind = BillingAmbulancePricingCodes.PayerUnverified;
        response.UnitPrice = tariff.NormalPrice;
        response.Message =
            "Penanggung belum dapat diverifikasi karena belum ada kunjungan. Tarif RS ditampilkan sebagai estimasi; " +
            "harga kontrak (bila berlaku) dan tanggungan penjamin ditetapkan Billing setelah pasien terdaftar.";
        return response;
    }

    private static AmbulancePricingResponse HospitalPrice(
        MstTariff tariff, DateTime date, string payerKind, string reasonCode, string message)
    {
        var response = Base(tariff, date);
        response.Status = BillingAmbulancePricingCodes.StatusResolved;
        response.ReasonCode = reasonCode;
        response.Message = message;
        response.PayerKind = payerKind;
        response.UnitPrice = tariff.NormalPrice;
        return response;
    }

    private static AmbulancePricingResponse Hold(
        MstTariff tariff,
        DateTime date,
        EncounterInsuranceContext? context,
        string status,
        string reasonCode,
        string message)
    {
        var response = Base(tariff, date);
        response.Status = status;
        response.ReasonCode = reasonCode;
        response.Message = message;
        response.RequiresVerification = true;
        response.PayerKind = BillingAmbulancePricingCodes.PayerInsurance;
        response.PayerName = context?.InsuranceProviderName;
        response.InsuranceProviderId = context?.InsuranceProviderId;
        response.BenefitPlanCode = context?.BenefitPlanCode;
        response.BenefitPlanName = context?.BenefitPlanName;
        response.UnitPrice = null;
        return response;
    }

    private static string PlanSuffix(EncounterInsuranceContext context) =>
        string.IsNullOrWhiteSpace(context.BenefitPlanName ?? context.BenefitPlanCode)
            ? string.Empty
            : $" (paket {context.BenefitPlanName ?? context.BenefitPlanCode})";

    private static string FormatDate(DateTime date) =>
        date.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("id-ID"));
}

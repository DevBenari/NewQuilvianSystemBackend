using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using System.Globalization;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;

/// <summary>
/// Petunjuk apakah biaya ambulans kemungkinan ditanggung asuransi. BACA-SAJA: tidak menulis apa pun, tidak membuat
/// invoice/charge, dan tidak menghitung nilai tanggungan (itu tetap tugas mesin coverage Billing pada invoice).
///
/// Memakai data dan predikat yang sama dengan mesin yang menagih, supaya petunjuk tidak berbeda dari hasil nanti:
///  - pengaturan kategori AMBULANCE (<c>IsCoveredByInsuranceDefault</c>), yang juga dibaca resolver harga dan kalkulasi Billing;
///  - kartu asuransi aktif pasien (<c>MstPatientInsurance</c>) atau, bila sudah ada kunjungan, penanggung kunjungan
///    (<see cref="EncounterInsuranceService"/>);
///  - aturan tanggungan (<c>MstInsuranceCoverageRule</c>) yang cocok per tarif atau per kategori layanan, diurutkan dengan
///    <see cref="InsuranceCoverageService.OrderCoverageRules"/>;
///  - kontrak harga (<c>MstInsuranceTariff</c>) dengan rumus <see cref="InsuranceCoverageService.ResolveContractUnitPrice"/>.
///
/// Sebelum ada kunjungan kelas pelayanan belum diketahui. Aturan/kontrak tanpa kelas diutamakan; bila hanya yang khusus kelas
/// yang ada, petunjuk ditandai <c>IsClassDependent</c> dan dipastikan Billing setelah pasien terdaftar.
/// </summary>
public sealed class BillingAmbulanceCoverageHintService
{
    private const int MaxPolicies = 10;
    private const string BasisPatient = "PATIENT";
    private const string BasisEncounter = "ENCOUNTER";

    private readonly ApplicationDbContext _dbContext;
    private readonly EncounterInsuranceService _encounterInsuranceService;

    public BillingAmbulanceCoverageHintService(
        ApplicationDbContext dbContext,
        EncounterInsuranceService encounterInsuranceService)
    {
        _dbContext = dbContext;
        _encounterInsuranceService = encounterInsuranceService;
    }

    private sealed record PolicySubject(
        Guid? PatientInsuranceId,
        Guid? ProviderId,
        string ProviderName,
        string? PlanCode,
        string? PlanName,
        string? UnusableReason,
        decimal? AnnualLimit,
        decimal? RemainingLimit,
        bool IsNeedGuaranteeLetter);

    /// <summary>Reservasi Pra-Kedatangan: dari kartu asuransi aktif pasien (belum ada kunjungan).</summary>
    public async Task<AmbulanceCoverageHintResponse> GetForPatientAsync(
        Guid patientId,
        Guid tariffId,
        DateTime? serviceDate,
        CancellationToken cancellationToken)
    {
        var date = (serviceDate ?? AppDateTimeHelper.OperationalDate()).Date;

        var category = await FindCategoryAsync(cancellationToken);
        var tariff = category is null
            ? null
            : await _dbContext.MstTariffs.AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == tariffId && x.TariffCategoryId == category.Id && !x.IsDelete && !x.IsCancel && x.IsActive,
                    cancellationToken);

        if (category is null || tariff is null)
            return Simple(BillingAmbulanceCoverageCodes.HintNotEvaluated, false, date, BasisPatient,
                "Tarif ambulans tidak ditemukan atau belum dapat dipakai, sehingga petunjuk asuransi belum dapat ditampilkan.");

        if (!category.IsCoveredByInsuranceDefault)
            return NotEnabled(date, BasisPatient);

        var policies = await _dbContext.MstPatientInsurances.AsNoTracking()
            .Include(x => x.InsuranceProvider)
            .Where(x => x.PatientId == patientId && !x.IsDelete && x.IsActive)
            .OrderByDescending(x => x.IsPrimary)
            .ThenBy(x => x.CreateDateTime)
            .Take(MaxPolicies)
            .ToListAsync(cancellationToken);

        if (policies.Count == 0)
            return Simple(BillingAmbulanceCoverageCodes.HintNoInsurance, true, date, BasisPatient,
                "Pasien belum memiliki kartu asuransi aktif. Penanggung dapat ditetapkan saat pendaftaran.");

        var subjects = policies.Select(x => BuildPatientSubject(x, date)).ToList();
        var result = await EvaluateAsync(
            category, [tariff], subjects, classKnown: false, patientClassId: null, date, BasisPatient, cancellationToken);
        return result[tariff.Id];
    }

    /// <summary>
    /// Menu Pembayaran: dari penanggung kunjungan. Hanya bermakna untuk penanggung Asuransi; untuk Tunai/Penjamin
    /// Perusahaan tidak ada entri (penjelasan harga sudah ada pada keputusan harga resolver).
    /// </summary>
    public async Task<IReadOnlyDictionary<Guid, AmbulanceCoverageHintResponse>> GetForEncounterAsync(
        Guid encounterId,
        IReadOnlyCollection<MstTariff> tariffs,
        DateTime? serviceDate,
        CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, AmbulanceCoverageHintResponse>();
        if (encounterId == Guid.Empty || tariffs.Count == 0)
            return result;

        var paymentSource = await _dbContext.RegPatientEncounterGuarantors.AsNoTracking()
            .FirstOrDefaultAsync(x => x.EncounterId == encounterId && x.IsActive && !x.IsDelete, cancellationToken);
        if (paymentSource is null || paymentSource.PaymentType != EncounterPaymentType.Insurance)
            return result;

        var date = (serviceDate ?? AppDateTimeHelper.OperationalDate()).Date;
        var categoryId = tariffs.First().TariffCategoryId;
        var category = await _dbContext.MstTariffCategories.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == categoryId && !x.IsDelete, cancellationToken);
        if (category is null)
            return result;

        if (!category.IsCoveredByInsuranceDefault)
        {
            foreach (var tariff in tariffs)
                result[tariff.Id] = NotEnabled(date, BasisEncounter);
            return result;
        }

        var context = await _encounterInsuranceService.GetContextAsync(encounterId, DateTime.UtcNow, cancellationToken);
        var usable = context.IsValid && context.IsInsuranceReady && context.InsuranceProviderId.HasValue;

        var subject = usable
            ? new PolicySubject(
                context.PatientInsuranceId,
                context.InsuranceProviderId,
                string.IsNullOrWhiteSpace(context.InsuranceProviderName) ? "Asuransi" : context.InsuranceProviderName!,
                context.BenefitPlanCode,
                context.BenefitPlanName,
                null,
                context.AnnualLimitAmount,
                context.RemainingLimitAmount,
                context.IsNeedGuaranteeLetter)
            : new PolicySubject(
                paymentSource.PatientInsuranceId,
                paymentSource.InsuranceProviderId,
                string.IsNullOrWhiteSpace(paymentSource.PaymentSourceNameSnapshot) ? "Asuransi" : paymentSource.PaymentSourceNameSnapshot!,
                paymentSource.BenefitPlanCodeSnapshot,
                paymentSource.PlanNameSnapshot,
                context.ErrorMessage ?? "Penanggung asuransi kunjungan belum siap digunakan.",
                null,
                null,
                false);

        return await EvaluateAsync(
            category, tariffs, [subject], classKnown: usable, patientClassId: usable ? context.PatientClassId : null,
            date, BasisEncounter, cancellationToken);
    }

    private Task<MstTariffCategory?> FindCategoryAsync(CancellationToken cancellationToken) =>
        _dbContext.MstTariffCategories.AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.TariffCategoryCode == BillingAmbulanceCatalog.TariffCategoryCode
                    && !x.IsDelete && !x.IsCancel && x.IsActive,
                cancellationToken);

    // Pemeriksaan kelayakan kartu mengikuti EncounterInsuranceService.GetContextAsync supaya alasan penolakannya sama.
    private static PolicySubject BuildPatientSubject(MstPatientInsurance policy, DateTime date)
    {
        var provider = policy.InsuranceProvider;
        string? unusable = null;

        if (provider is null || provider.IsDelete || !provider.IsActive)
            unusable = "Perusahaan asuransi pada kartu ini tidak ditemukan atau tidak aktif.";
        else if (policy.EffectiveStartDate.HasValue && policy.EffectiveStartDate.Value.Date > date)
            unusable = "Polis asuransi belum mulai berlaku pada tanggal pelayanan.";
        else if (policy.EffectiveEndDate.HasValue && policy.EffectiveEndDate.Value.Date < date)
            unusable = "Polis asuransi sudah berakhir pada tanggal pelayanan.";
        else if (provider.ContractStartDate.HasValue && provider.ContractStartDate.Value.Date > date)
            unusable = "Kontrak RS dengan perusahaan asuransi belum mulai berlaku pada tanggal pelayanan.";
        else if (provider.ContractEndDate.HasValue && provider.ContractEndDate.Value.Date < date)
            unusable = "Kontrak RS dengan perusahaan asuransi sudah berakhir pada tanggal pelayanan.";
        else if (!policy.IsEligible)
            unusable = "Kartu asuransi belum dinyatakan eligible untuk digunakan.";

        return new PolicySubject(
            policy.Id,
            policy.InsuranceProviderId,
            provider?.InsuranceProviderName ?? "Asuransi",
            policy.BenefitPlanCode,
            policy.PlanName,
            unusable,
            policy.AnnualLimitAmount,
            policy.RemainingLimitAmount,
            policy.IsNeedGuaranteeLetter || (provider?.IsNeedGuaranteeLetter ?? false));
    }

    private async Task<Dictionary<Guid, AmbulanceCoverageHintResponse>> EvaluateAsync(
        MstTariffCategory category,
        IReadOnlyCollection<MstTariff> tariffs,
        IReadOnlyList<PolicySubject> subjects,
        bool classKnown,
        Guid? patientClassId,
        DateTime date,
        string basis,
        CancellationToken cancellationToken)
    {
        var providerIds = subjects
            .Where(x => x.UnusableReason is null && x.ProviderId.HasValue)
            .Select(x => x.ProviderId!.Value)
            .Distinct()
            .ToList();
        var tariffIds = tariffs.Select(x => x.Id).ToList();
        var categoryId = category.Id;

        List<MstInsuranceTariff> contracts = [];
        List<MstInsuranceCoverageRule> rules = [];

        if (providerIds.Count > 0)
        {
            contracts = await _dbContext.Set<MstInsuranceTariff>().AsNoTracking()
                .Where(x => !x.IsDelete && x.IsActive
                    && providerIds.Contains(x.InsuranceProviderId)
                    && tariffIds.Contains(x.TariffId)
                    && (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= date)
                    && (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value.Date >= date))
                .ToListAsync(cancellationToken);

            // Hanya aturan yang menyasar tarif ambulans ini atau kategori AMBULANCE (aturan obat/tindakan tidak relevan).
            rules = await _dbContext.MstInsuranceCoverageRules.AsNoTracking()
                .Where(x => !x.IsDelete && x.IsActive
                    && providerIds.Contains(x.InsuranceProviderId)
                    && (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= date)
                    && (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value.Date >= date)
                    && ((x.ItemType.ToLower() == "tariff" && x.TariffId.HasValue && tariffIds.Contains(x.TariffId.Value))
                        || (x.ItemType.ToLower() == "servicecategory" && x.TariffCategoryId == categoryId)))
                .ToListAsync(cancellationToken);
        }

        var result = new Dictionary<Guid, AmbulanceCoverageHintResponse>();
        foreach (var tariff in tariffs)
        {
            var policyHints = subjects
                .Select(subject => EvaluatePolicy(subject, tariff, contracts, rules, classKnown, patientClassId))
                .ToList();
            result[tariff.Id] = Summarize(policyHints, date, basis);
        }

        return result;
    }

    private static AmbulanceCoveragePolicyHint EvaluatePolicy(
        PolicySubject subject,
        MstTariff tariff,
        IReadOnlyList<MstInsuranceTariff> contracts,
        IReadOnlyList<MstInsuranceCoverageRule> rules,
        bool classKnown,
        Guid? classId)
    {
        var hint = new AmbulanceCoveragePolicyHint
        {
            PatientInsuranceId = subject.PatientInsuranceId,
            ProviderName = subject.ProviderName,
            PlanName = subject.PlanName
        };

        if (subject.UnusableReason is not null || !subject.ProviderId.HasValue)
        {
            hint.Status = BillingAmbulanceCoverageCodes.PolicyNotUsable;
            hint.Message = subject.UnusableReason ?? "Penanggung asuransi belum dapat diverifikasi.";
            return hint;
        }

        if (subject.AnnualLimit.GetValueOrDefault() > 0m && subject.RemainingLimit.GetValueOrDefault() <= 0m)
        {
            hint.Status = BillingAmbulanceCoverageCodes.PolicyLimitExhausted;
            hint.Message = "Sisa limit polis pasien tercatat sudah habis, sehingga biaya ambulans tidak akan ditanggung.";
            return hint;
        }

        var providerId = subject.ProviderId.Value;

        // Aturan tanggungan: aturan khusus tarif lebih diutamakan daripada aturan kategori (urutan resmi mesin Billing).
        var providerRules = rules
            .Where(x => x.InsuranceProviderId == providerId
                && PlanMatches(x.BenefitPlanCode, subject.PlanCode)
                && (string.Equals(x.ItemType, "Tariff", StringComparison.OrdinalIgnoreCase)
                    ? x.TariffId == tariff.Id
                    : x.TariffCategoryId == tariff.TariffCategoryId))
            .ToList();
        var rulePool = PickByClass(providerRules, x => x.PatientClassId, classKnown, classId, out var ruleClassDependent);
        var rule = InsuranceCoverageService.OrderCoverageRules(rulePool).FirstOrDefault();

        // Kontrak harga: urutan kekhususan sama dengan BillingAmbulancePriceResolver (kelas, paket, lalu Priority).
        var providerContracts = contracts
            .Where(x => x.InsuranceProviderId == providerId
                && x.TariffId == tariff.Id
                && PlanMatches(x.BenefitPlanCode, subject.PlanCode))
            .ToList();
        var contractPool = PickByClass(providerContracts, x => x.PatientClassId, classKnown, classId, out var contractClassDependent);
        var ranked = contractPool
            .Select(x => (Item: x, Key: (HasClass: x.PatientClassId.HasValue ? 1 : 0,
                HasPlan: string.IsNullOrWhiteSpace(x.BenefitPlanCode) ? 0 : 1,
                x.Priority)))
            .OrderByDescending(x => x.Key.HasClass)
            .ThenByDescending(x => x.Key.HasPlan)
            .ThenByDescending(x => x.Key.Priority)
            .ToList();
        var contract = ranked.Count > 0 ? ranked[0].Item : null;
        var ambiguous = ranked.Count > 1 && ranked[1].Key == ranked[0].Key;

        hint.IsClassDependent = ruleClassDependent || contractClassDependent;

        if (rule is null)
        {
            hint.Status = BillingAmbulanceCoverageCodes.PolicyRuleNotFound;
            hint.Message = "Penjamin ini tidak memiliki aturan tanggungan untuk biaya ambulans, sehingga biaya kemungkinan menjadi tanggungan pasien.";
            return hint;
        }

        var coveragePercent = Math.Clamp(rule.CoveragePercent, 0m, 100m);
        if (string.Equals(rule.CoverageStatus, "NotCovered", StringComparison.OrdinalIgnoreCase) || coveragePercent <= 0m)
        {
            hint.Status = BillingAmbulanceCoverageCodes.PolicyRuleNotCovered;
            hint.Message = "Aturan penjamin menetapkan biaya ambulans tidak ditanggung, sehingga menjadi tanggungan pasien.";
            return hint;
        }

        if (contract is null)
        {
            hint.Status = BillingAmbulanceCoverageCodes.PolicyContractMissing;
            hint.Message = "Aturan tanggungan ada, tetapi kontrak harga ambulans untuk penjamin ini belum tersedia. " +
                "Billing akan menahan penagihan sampai kontrak dilengkapi di Master Data › Insurance Tariff.";
            return hint;
        }

        if (ambiguous)
        {
            hint.Status = BillingAmbulanceCoverageCodes.PolicyContractAmbiguous;
            hint.Message = "Lebih dari satu kontrak harga ambulans berlaku dengan kekhususan dan prioritas yang sama. " +
                "Perbaiki periode atau prioritasnya di Master Data › Insurance Tariff.";
            return hint;
        }

        var estimated = Math.Round(
            InsuranceCoverageService.ResolveContractUnitPrice(contract, tariff.NormalPrice),
            2, MidpointRounding.AwayFromZero);
        if (estimated <= 0m)
        {
            hint.Status = BillingAmbulanceCoverageCodes.PolicyContractMissing;
            hint.ContractCode = contract.InsuranceTariffCode;
            hint.Message = $"Kontrak {contract.InsuranceTariffCode} belum memiliki harga yang valid. Billing akan menahan penagihan sampai dilengkapi.";
            return hint;
        }

        hint.Status = BillingAmbulanceCoverageCodes.PolicyLikelyCovered;
        hint.CoveragePercent = coveragePercent;
        hint.EstimatedUnitPrice = estimated;
        hint.ContractCode = contract.InsuranceTariffCode;
        hint.IsNeedApproval = rule.IsNeedApproval
            || contract.IsNeedApproval
            || string.Equals(rule.CoverageStatus, "NeedApproval", StringComparison.OrdinalIgnoreCase);
        hint.IsNeedGuaranteeLetter = rule.IsNeedGuaranteeLetter || subject.IsNeedGuaranteeLetter;
        hint.Message = $"Kemungkinan ditanggung {coveragePercent.ToString("0.##", CultureInfo.GetCultureInfo("id-ID"))}% " +
            $"oleh {subject.ProviderName}{(string.IsNullOrWhiteSpace(subject.PlanName) ? string.Empty : $" (paket {subject.PlanName})")}.";
        return hint;
    }

    // Kelas pelayanan diketahui (ada kunjungan): hanya baris tanpa kelas atau yang sama dengan kelas kunjungan.
    // Belum diketahui: utamakan baris tanpa kelas; bila hanya baris khusus kelas yang ada, pakai semuanya dan tandai bergantung kelas.
    private static List<T> PickByClass<T>(
        List<T> rows,
        Func<T, Guid?> classOf,
        bool classKnown,
        Guid? classId,
        out bool classDependent)
    {
        classDependent = false;
        if (classKnown)
            return rows.Where(x => classOf(x) is null || classOf(x) == classId).ToList();

        var agnostic = rows.Where(x => classOf(x) is null).ToList();
        if (agnostic.Count > 0)
            return agnostic;

        classDependent = rows.Count > 0;
        return rows;
    }

    private static bool PlanMatches(string? rowPlan, string? subjectPlan) =>
        string.IsNullOrWhiteSpace(rowPlan)
        || (!string.IsNullOrWhiteSpace(subjectPlan)
            && string.Equals(rowPlan.Trim(), subjectPlan.Trim(), StringComparison.OrdinalIgnoreCase));

    private static AmbulanceCoverageHintResponse Summarize(
        IReadOnlyList<AmbulanceCoveragePolicyHint> policies,
        DateTime date,
        string basis)
    {
        var response = new AmbulanceCoverageHintResponse
        {
            CategoryCoverageEnabled = true,
            ServiceDate = date,
            Basis = basis,
            Policies = policies
        };

        if (policies.Any(x => x.Status == BillingAmbulanceCoverageCodes.PolicyLikelyCovered))
        {
            response.Status = BillingAmbulanceCoverageCodes.HintLikelyCovered;
            response.Message = basis == BasisEncounter
                ? "Penanggung asuransi kunjungan kemungkinan menanggung biaya ambulans ini."
                : "Asuransi pasien kemungkinan menanggung biaya ambulans ini.";
        }
        else if (policies.Any(x => x.Status is BillingAmbulanceCoverageCodes.PolicyContractMissing
            or BillingAmbulanceCoverageCodes.PolicyContractAmbiguous))
        {
            response.Status = BillingAmbulanceCoverageCodes.HintNeedsReview;
            response.Message = "Aturan tanggungan ada, tetapi kontrak harga ambulans perlu dilengkapi sebelum biaya dapat ditagihkan ke penjamin.";
        }
        else
        {
            response.Status = BillingAmbulanceCoverageCodes.HintNotLikelyCovered;
            response.Message = policies.Count > 0 && !string.IsNullOrWhiteSpace(policies[0].Message)
                ? policies[0].Message
                : "Biaya ambulans kemungkinan menjadi tanggungan pasien.";
        }

        return response;
    }

    private static AmbulanceCoverageHintResponse NotEnabled(DateTime date, string basis) =>
        Simple(
            BillingAmbulanceCoverageCodes.HintCoverageNotEnabled,
            false,
            date,
            basis,
            "Biaya ambulans belum ditetapkan dapat ditanggung penjamin, sehingga akan ditagihkan sebagai tanggungan pasien. " +
            "Minta petugas Master Data mengaktifkannya di Master Data › Tarif Ambulans (Cakupan Penjamin).");

    private static AmbulanceCoverageHintResponse Simple(
        string status,
        bool categoryEnabled,
        DateTime date,
        string basis,
        string message) => new()
    {
        Status = status,
        Message = message,
        CategoryCoverageEnabled = categoryEnabled,
        ServiceDate = date,
        Basis = basis
    };
}

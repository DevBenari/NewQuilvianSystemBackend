using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services
{
    /// <summary>
    /// Menentukan tarif rumah sakit, tarif kontrak asuransi, status coverage,
    /// nominal yang ditanggung, nominal pasien, dan kebutuhan approval.
    /// Service ini menjadi satu-satunya tempat kalkulasi coverage untuk resep
    /// maupun tindakan agar frontend tidak menghitung sendiri.
    /// </summary>
    public class InsuranceCoverageService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly EncounterInsuranceService _encounterInsuranceService;
        private readonly CompanyGuarantorCoverageService? _companyGuarantorCoverageService;

        public InsuranceCoverageService(
            ApplicationDbContext dbContext,
            EncounterInsuranceService encounterInsuranceService,
            CompanyGuarantorCoverageService? companyGuarantorCoverageService = null)
        {
            _dbContext = dbContext;
            _encounterInsuranceService = encounterInsuranceService;
            _companyGuarantorCoverageService = companyGuarantorCoverageService;
        }

        public async Task<InsuranceCoverageResult> ResolveDrugAsync(
            Guid encounterId,
            Guid drugId,
            decimal quantity = 1,
            DateTime? serviceDate = null,
            CancellationToken cancellationToken = default,
            EncounterInsuranceContext? explicitContext = null)
        {
            var context = explicitContext ?? await _encounterInsuranceService.GetContextAsync(
                encounterId,
                serviceDate,
                cancellationToken);

            if (!context.IsValid)
                return InsuranceCoverageResult.Fail(context.ErrorMessage ?? "Konteks encounter tidak valid.");

            var tariffResolution = await FindDrugTariffAsync(
                drugId,
                context,
                cancellationToken);

            if (tariffResolution.Tariff == null)
            {
                return BuildMissingTariffResult(context, "Tarif sesuai kelas kamar maupun tarif umum obat belum tersedia. Lengkapi tarif sebelum menyimpan resep.");
            }

            return await ResolveTariffInternalAsync(
                tariffResolution.Tariff,
                context,
                quantity,
                cancellationToken,
                tariffResolution.IsFallback,
                tariffResolution.Warning);
        }

        public async Task<InsuranceCoverageResult> ResolveProcedureAsync(
            Guid encounterId,
            Guid procedureId,
            decimal quantity = 1,
            DateTime? serviceDate = null,
            CancellationToken cancellationToken = default,
            EncounterInsuranceContext? explicitContext = null)
        {
            var context = explicitContext ?? await _encounterInsuranceService.GetContextAsync(
                encounterId,
                serviceDate,
                cancellationToken);

            if (!context.IsValid)
                return InsuranceCoverageResult.Fail(context.ErrorMessage ?? "Konteks encounter tidak valid.");

            var tariff = await FindProcedureTariffAsync(
                procedureId,
                context,
                cancellationToken);

            if (tariff == null)
            {
                return InsuranceCoverageResult.Fail(
                    "Tarif rumah sakit untuk tindakan belum dikonfigurasi.",
                    coverageStatus: "ConfigurationMissing");
            }

            return await ResolveTariffInternalAsync(
                tariff,
                context,
                quantity,
                cancellationToken);
        }

        /// <summary>
        /// Versi batch <see cref="ResolveProcedureAsync"/> untuk katalog tindakan (PLAN-REPAIR-INS-002
        /// FIX-05). Tarif RS, buku tarif asuransi, dan aturan coverage dimuat sekali untuk seluruh
        /// tindakan; pemilihan kandidat memakai predikat dan urutan yang sama dengan jalur per item,
        /// sehingga hasilnya identik dengan yang tersimpan saat tindakan dipilih.
        /// </summary>
        public async Task<IReadOnlyDictionary<Guid, InsuranceCoverageResult>> ResolveProceduresAsync(
            IReadOnlyCollection<Guid> procedureIds,
            EncounterInsuranceContext context,
            decimal quantity = 1,
            CancellationToken cancellationToken = default)
        {
            var results = new Dictionary<Guid, InsuranceCoverageResult>();
            var ids = procedureIds.Where(x => x != Guid.Empty).Distinct().ToList();
            if (ids.Count == 0)
                return results;

            if (!context.IsValid)
            {
                foreach (var id in ids)
                    results[id] = InsuranceCoverageResult.Fail(context.ErrorMessage ?? "Konteks encounter tidak valid.");
                return results;
            }

            var tariffs = await _dbContext.Set<MstTariff>()
                .AsNoTracking()
                .Include(x => x.Procedure)
                .Include(x => x.TariffCategory)
                .Where(ProcedureTariffScope(context))
                .Where(x => ids.Contains(x.ProcedureId!.Value))
                .ToListAsync(cancellationToken);

            var tariffByProcedure = tariffs
                .GroupBy(x => x.ProcedureId!.Value)
                .ToDictionary(g => g.Key, g => SelectBestTariff(g)!);

            CoveragePrefetch? prefetch = null;
            if (context.IsInsuranceReady && context.InsuranceProviderId.HasValue && tariffByProcedure.Count > 0)
            {
                var tariffIds = tariffByProcedure.Values.Select(x => x.Id).ToList();
                var drugIds = tariffByProcedure.Values.Where(x => x.DrugId.HasValue).Select(x => x.DrugId!.Value).Distinct().ToList();
                var tariffCategoryIds = tariffByProcedure.Values.Select(x => x.TariffCategoryId).Distinct().ToList();
                var insuranceTariffs = await _dbContext.Set<MstInsuranceTariff>()
                    .AsNoTracking()
                    .Where(InsuranceTariffScope(context))
                    .Where(x => tariffIds.Contains(x.TariffId))
                    .ToListAsync(cancellationToken);
                // Hanya aturan yang mungkin cocok dengan tarif-tarif ini; pencocokan akhir tetap
                // memakai CoverageRuleMatches yang sama dengan jalur per item.
                var rules = await _dbContext.Set<MstInsuranceCoverageRule>()
                    .AsNoTracking()
                    .Where(CoverageRuleScope(context))
                    .Where(x =>
                        (x.ItemType == "Tariff" && x.TariffId.HasValue && tariffIds.Contains(x.TariffId.Value)) ||
                        (x.ItemType == "Procedure" && x.ProcedureId.HasValue && ids.Contains(x.ProcedureId.Value)) ||
                        (x.ItemType == "Drug" && x.DrugId.HasValue && drugIds.Contains(x.DrugId.Value)) ||
                        x.ItemType == "DrugCategory" ||
                        (x.ItemType == "ServiceCategory" && x.TariffCategoryId.HasValue && tariffCategoryIds.Contains(x.TariffCategoryId.Value)))
                    .ToListAsync(cancellationToken);

                prefetch = new CoveragePrefetch(
                    insuranceTariffs.GroupBy(x => x.TariffId).ToDictionary(g => g.Key, g => g.ToList()),
                    rules);
            }

            foreach (var id in ids)
            {
                results[id] = tariffByProcedure.TryGetValue(id, out var tariff)
                    ? await ResolveTariffInternalAsync(tariff, context, quantity, cancellationToken, prefetch: prefetch)
                    : InsuranceCoverageResult.Fail(
                        "Tarif rumah sakit untuk tindakan belum dikonfigurasi.",
                        coverageStatus: "ConfigurationMissing");
            }

            return results;
        }

        public async Task<InsuranceCoverageResult> ResolveTariffAsync(
            Guid encounterId,
            Guid tariffId,
            decimal quantity = 1,
            DateTime? serviceDate = null,
            CancellationToken cancellationToken = default,
            EncounterInsuranceContext? explicitContext = null)
        {
            var context = explicitContext ?? await _encounterInsuranceService.GetContextAsync(
                encounterId,
                serviceDate,
                cancellationToken);

            if (!context.IsValid)
                return InsuranceCoverageResult.Fail(context.ErrorMessage ?? "Konteks encounter tidak valid.");

            var tariff = await _dbContext.Set<MstTariff>()
                .AsNoTracking()
                .Include(x => x.Drug)
                    .ThenInclude(x => x!.DrugCategory)
                .Include(x => x.Procedure)
                .Include(x => x.TariffCategory)
                .FirstOrDefaultAsync(
                    x => x.Id == tariffId &&
                         !x.IsDelete &&
                         x.IsActive,
                    cancellationToken);

            if (tariff == null)
                return InsuranceCoverageResult.Fail("Tarif rumah sakit tidak ditemukan atau tidak aktif.");

            if (!IsEffective(tariff.EffectiveStartDate, tariff.EffectiveEndDate, context.ServiceDate))
                return InsuranceCoverageResult.Fail("Tarif rumah sakit belum atau tidak lagi berlaku.");

            return await ResolveTariffInternalAsync(
                tariff,
                context,
                quantity,
                cancellationToken);
        }

        private async Task<InsuranceCoverageResult> ResolveTariffInternalAsync(
            MstTariff tariff,
            EncounterInsuranceContext context,
            decimal quantity,
            CancellationToken cancellationToken,
            bool isFallbackTariff = false,
            string? pricingWarning = null,
            CoveragePrefetch? prefetch = null)
        {
            quantity = quantity <= 0 ? 1 : quantity;
            var hospitalUnitPrice = Math.Max(0, tariff.NormalPrice);
            var hospitalTotalPrice = RoundMoney(hospitalUnitPrice * quantity);

            if (context.PaymentType == EncounterPaymentType.CompanyGuarantor)
            {
                if (_companyGuarantorCoverageService != null && context.CompanyGuarantorId.HasValue)
                {
                    try
                    {
                        var compResult = await _companyGuarantorCoverageService.ResolveTariffAsync(
                            context.EncounterId,
                            tariff.Id,
                            quantity,
                            context.ServiceOccurredAt,
                            cancellationToken);

                        if (compResult.IsValid)
                        {
                            var isCompanyGuarantorNeedApproval = compResult.IsNeedApproval ||
                                (tariff.ProcedureId.HasValue && context.IsNeedApprovalForProcedure) ||
                                (tariff.DrugId.HasValue && context.IsNeedApprovalForDrug);
                            var guarantorName = !string.IsNullOrWhiteSpace(compResult.CompanyGuarantorName)
                                ? compResult.CompanyGuarantorName
                                : (!string.IsNullOrWhiteSpace(context.CompanyGuarantorName) ? context.CompanyGuarantorName : "Penjamin Perusahaan");
                            var note = compResult.CoverageNote ?? pricingWarning;
                            if (isCompanyGuarantorNeedApproval)
                            {
                                var approvalNotice = $"Perlu persetujuan {guarantorName}";
                                note = string.IsNullOrWhiteSpace(note)
                                    ? approvalNotice
                                    : (note.Contains("Perlu persetujuan") ? note : $"{note} · {approvalNotice}");
                            }

                            return new InsuranceCoverageResult
                            {
                                IsValid = true,
                                TariffId = tariff.Id,
                                TariffCode = tariff.TariffCode,
                                TariffName = tariff.TariffName,
                                PaymentType = EncounterPaymentType.CompanyGuarantor,
                                PaymentTypeName = "Penjamin Perusahaan",
                                PricingSource = compResult.PricingSource,
                                IsCoverageApplicable = compResult.IsCoverageApplicable,
                                IsCovered = compResult.IsCovered,
                                CoverageStatus = compResult.CoverageStatus,
                                CoveragePercent = compResult.CoveragePercent,
                                Quantity = quantity,
                                HospitalUnitPrice = compResult.HospitalUnitPrice,
                                UnitPrice = compResult.UnitPrice,
                                TotalPrice = compResult.TotalPrice,
                                CoveredAmount = compResult.CoveredAmount,
                                PatientPayAmount = compResult.PatientPayAmount,
                                CoPaymentAmount = compResult.CoPaymentAmount,
                                IsNeedApproval = tariff.IsNeedApproval,
                                IsNeedGuarantorApproval = isCompanyGuarantorNeedApproval,
                                IsNeedGuaranteeLetter = compResult.IsNeedGuaranteeLetter,
                                IsAllowExcessPaymentByPatient = compResult.IsAllowExcessPaymentByPatient,
                                IsFallbackTariff = isFallbackTariff,
                                PricingWarning = pricingWarning,
                                CoverageNote = note,
                                Warnings = compResult.Warnings != null && compResult.Warnings.Count > 0
                                    ? compResult.Warnings
                                    : (string.IsNullOrWhiteSpace(pricingWarning) ? new List<string>() : new List<string> { pricingWarning })
                            };
                        }
                    }
                    catch
                    {
                        // Fallback ke tarif rumah sakit jika service aturan mengalami kendala
                    }
                }

                var fallbackCompanyResult = BuildCashResult(
                    tariff,
                    context,
                    quantity,
                    hospitalUnitPrice,
                    hospitalTotalPrice,
                    isFallbackTariff,
                    pricingWarning);

                fallbackCompanyResult.IsCoverageApplicable = true;
                fallbackCompanyResult.IsCovered = false;
                fallbackCompanyResult.CoverageStatus = "NotCovered";
                var compName = !string.IsNullOrWhiteSpace(context.CompanyGuarantorName) ? context.CompanyGuarantorName : "Penjamin Perusahaan";
                var isGuarAppr = (tariff.ProcedureId.HasValue && context.IsNeedApprovalForProcedure) || (tariff.DrugId.HasValue && context.IsNeedApprovalForDrug);
                fallbackCompanyResult.IsNeedGuarantorApproval = isGuarAppr;
                var baseNote = "Belum ada aturan tanggungan perusahaan untuk item ini.";
                if (isGuarAppr)
                {
                    baseNote += $" · Perlu persetujuan {compName}";
                }
                fallbackCompanyResult.CoverageNote = string.IsNullOrWhiteSpace(pricingWarning) ? baseNote : $"{baseNote} {pricingWarning}";
                return fallbackCompanyResult;
            }

            if (context.PaymentType == EncounterPaymentType.Cash || !context.HasInsurance)
            {
                return BuildCashResult(
                    tariff,
                    context,
                    quantity,
                    hospitalUnitPrice,
                    hospitalTotalPrice,
                    isFallbackTariff,
                    pricingWarning);
            }

            if (!context.IsInsuranceReady || !context.InsuranceProviderId.HasValue)
            {
                return InsuranceCoverageResult.Fail(
                    "Konteks asuransi encounter belum siap digunakan.");
            }

            var insuranceTariff = prefetch != null
                ? prefetch.FindInsuranceTariff(tariff.Id)
                : await FindInsuranceTariffAsync(
                    tariff.Id,
                    context,
                    cancellationToken);

            // Positive list: tidak ada insurance tariff berarti tidak dicover.
            if (insuranceTariff == null)
            {
                return BuildNotCoveredResult(
                    tariff,
                    context,
                    quantity,
                    hospitalUnitPrice,
                    hospitalTotalPrice,
                    "Item tidak terdapat pada buku tarif asuransi.",
                    isFallbackTariff: isFallbackTariff,
                    pricingWarning: pricingWarning);
            }

            var contractUnitPrice = ResolveContractUnitPrice(
                insuranceTariff,
                hospitalUnitPrice);

            var totalPrice = RoundMoney(contractUnitPrice * quantity);

            var rule = prefetch != null
                ? prefetch.FindRule(tariff)
                : await FindCoverageRuleAsync(
                    tariff,
                    context,
                    cancellationToken);

            // Bila tidak ada aturan coverage (MstInsuranceCoverageRule) yang mencakup item/kategori ini,
            // provider tidak menanggung item tersebut (konsisten dengan RegistrationBillingCoverageAdapter dan CompanyGuarantorCoverageService).
            if (rule == null)
            {
                return BuildNotCoveredResult(
                    tariff,
                    context,
                    quantity,
                    hospitalUnitPrice,
                    hospitalTotalPrice,
                    "Item tidak memiliki aturan coverage yang cocok pada asuransi ini.",
                    insuranceTariff,
                    rule: null,
                    isFallbackTariff: isFallbackTariff,
                    pricingWarning: pricingWarning);
            }

            var coverageStatus = NormalizeCoverageStatus(rule.CoverageStatus ?? "Covered");

            if (coverageStatus == "NotCovered")
            {
                return BuildNotCoveredResult(
                    tariff,
                    context,
                    quantity,
                    hospitalUnitPrice,
                    hospitalTotalPrice,
                    rule.Description ?? "Item dikecualikan oleh aturan coverage.",
                    insuranceTariff,
                    rule,
                    isFallbackTariff,
                    pricingWarning);
            }

            var warnings = new List<string>();
            if (!string.IsNullOrWhiteSpace(pricingWarning))
                warnings.Add(pricingWarning);

            var coveragePercent = Math.Clamp(rule?.CoveragePercent ?? 100m, 0m, 100m);

            // Bug fix (di luar roadmap, laporan pengguna): form master data Insurance Coverage Rule
            // sudah lama menjanjikan "Isi 0 jika tidak dibatasi" untuk kelima field batas ini -
            // tapi kode di bawah sebelumnya memakai HasValue saja (true bahkan untuk 0), sehingga
            // rule yang diisi 0 mengikuti instruksi form itu justru MEMOTONG coverage jadi nol.
            // GetValueOrDefault() > 0 menyelaraskan kode dengan janji form: 0 sama seperti kosong.
            decimal coveredQuantity = quantity;
            if (rule?.MaxQuantityPerVisit.GetValueOrDefault() > 0 &&
                coveredQuantity > rule.MaxQuantityPerVisit!.Value)
            {
                coveredQuantity = rule.MaxQuantityPerVisit.Value;
                warnings.Add("Jumlah yang melebihi batas per kunjungan menjadi tanggungan pasien.");
            }

            var eligibleAmount = RoundMoney(contractUnitPrice * coveredQuantity);
            var coveredAmount = RoundMoney(eligibleAmount * coveragePercent / 100m);

            if (rule?.MaxCoverageAmount.GetValueOrDefault() > 0)
                coveredAmount = Math.Min(coveredAmount, rule.MaxCoverageAmount!.Value);

            if (rule?.MaxAmountPerVisit.GetValueOrDefault() > 0)
                coveredAmount = Math.Min(coveredAmount, rule.MaxAmountPerVisit!.Value);

            // Batas sisa limit polis pasien (MstPatientInsurance):
            // 1. Bila pasien memiliki plafon limit tahunan (AnnualLimitAmount > 0) dan sisa limit <= 0,
            //    berarti limit polis telah habis terpakai.
            // 2. Bila sisa limit positif (RemainingLimitAmount > 0), batasi porsi tanggungan hingga sisa limit tersebut.
            // 3. Bila AnnualLimitAmount dan RemainingLimitAmount bernilai 0 (atau null), artinya polis
            //    tidak dibatasi plafon limit (unlimited) — 0 sama dengan tidak dibatasi (konsisten dengan janji form master).
            var hasAnnualLimit = context.AnnualLimitAmount.GetValueOrDefault() > 0;
            if (hasAnnualLimit && context.RemainingLimitAmount.GetValueOrDefault() <= 0)
            {
                coveredAmount = 0m;
                warnings.Add("Sisa limit polis pasien telah habis.");
            }
            else if (context.RemainingLimitAmount.GetValueOrDefault() > 0)
            {
                coveredAmount = Math.Min(coveredAmount, context.RemainingLimitAmount.Value);
                if (context.RemainingLimitAmount.Value < totalPrice)
                    warnings.Add("Coverage dibatasi oleh sisa limit polis pasien.");
            }

            // Keputusan pengguna (di luar roadmap): CoveragePercent dan CoPaymentPercent SALING
            // MELENGKAPI (selalu berjumlah 100), bukan dua pengurang independen - CoveragePercent
            // (dipakai di atas) satu-satunya input yang menentukan porsi tertanggung,
            // CoPaymentPercent murni nilai turunan/tampilan (diturunkan server-side di
            // InsuranceCoverageRuleController), TIDAK dipakai sebagai pengurang terpisah di sini
            // lagi. Sebelumnya kode ini MENUMPUK keduanya (coveredAmount dipotong lagi persentase
            // co-payment dari nilai yang sudah dipotong CoveragePercent). CoPaymentAmount TETAP
            // independen (nominal tetap, bukan persentase yang tumpang tindih).
            var coPaymentAmount = rule?.CoPaymentAmount
                ?? context.PolicyCoPaymentAmount
                ?? 0m;
            var totalCoPayment = RoundMoney(Math.Max(0m, coPaymentAmount));

            coveredAmount = Math.Max(0m, RoundMoney(coveredAmount - totalCoPayment));
            var patientPayAmount = Math.Max(0m, RoundMoney(totalPrice - coveredAmount));

            var allowExcessPayment = rule?.IsAllowExcessPaymentByPatient
                ?? context.IsAllowExcessPaymentByPatient;

            if (!allowExcessPayment && patientPayAmount > 0)
                warnings.Add("Provider tidak mengizinkan excess dibayar pasien. Perlu konfirmasi petugas.");

            if (rule?.MaxQuantityPerMonth.GetValueOrDefault() > 0 ||
                rule?.MaxAmountPerMonth.GetValueOrDefault() > 0)
            {
                warnings.Add("Rule mempunyai batas bulanan dan memerlukan pemeriksaan pemakaian kumulatif.");
            }

            var isGuarantorNeedApproval =
                insuranceTariff.IsNeedApproval ||
                (tariff.Drug != null && context.IsNeedApprovalForDrug) ||
                (tariff.Procedure != null && context.IsNeedApprovalForProcedure) ||
                (rule?.IsNeedApproval ?? false) ||
                coverageStatus == "NeedApproval";

            var providerName = !string.IsNullOrWhiteSpace(context.InsuranceProviderName)
                ? context.InsuranceProviderName
                : "Asuransi";

            var isNeedGuaranteeLetter =
                context.IsNeedGuaranteeLetter ||
                (rule?.IsNeedGuaranteeLetter ?? false);

            if (coverageStatus == "NeedApproval")
                coverageStatus = "NeedApproval";
            else if (coveredAmount <= 0)
                coverageStatus = "NotCovered";
            else if (patientPayAmount > 0 || coveragePercent < 100m)
                coverageStatus = "PartiallyCovered";
            else
                coverageStatus = "Covered";

            var coverageNote = BuildCoverageNote(rule, warnings);
            if (isGuarantorNeedApproval)
            {
                var approvalNotice = $"Perlu persetujuan {providerName}";
                coverageNote = string.IsNullOrWhiteSpace(coverageNote)
                    ? approvalNotice
                    : (coverageNote.Contains("Perlu persetujuan") ? coverageNote : $"{coverageNote} · {approvalNotice}");
            }

            return new InsuranceCoverageResult
            {
                IsValid = true,
                TariffId = tariff.Id,
                TariffCode = tariff.TariffCode,
                TariffName = tariff.TariffName,
                InsuranceTariffId = insuranceTariff.Id,
                InsuranceCoverageRuleId = rule?.Id,
                PaymentType = context.PaymentType,
                PaymentTypeName = context.PaymentTypeName,
                PricingSource = "InsuranceTariff",
                IsCoverageApplicable = true,
                IsCovered = coveredAmount > 0,
                CoverageStatus = coverageStatus,
                CoveragePercent = coveragePercent,
                Quantity = quantity,
                HospitalUnitPrice = hospitalUnitPrice,
                ContractUnitPrice = contractUnitPrice,
                UnitPrice = contractUnitPrice,
                TotalPrice = totalPrice,
                CoveredAmount = coveredAmount,
                PatientPayAmount = patientPayAmount,
                CoPaymentAmount = totalCoPayment,
                IsNeedApproval = tariff.IsNeedApproval,
                IsNeedGuarantorApproval = isGuarantorNeedApproval,
                IsNeedGuaranteeLetter = isNeedGuaranteeLetter,
                IsAllowExcessPaymentByPatient = allowExcessPayment,
                InsuranceProviderId = context.InsuranceProviderId,
                InsuranceProviderName = context.InsuranceProviderName,
                BenefitPlanCode = context.BenefitPlanCode,
                BenefitPlanName = context.BenefitPlanName,
                ApprovalInstruction = rule?.ApprovalInstruction,
                BillingInstruction = rule?.BillingInstruction
                    ?? insuranceTariff.BillingInstruction,
                CoverageNote = coverageNote,
                IsFallbackTariff = isFallbackTariff,
                PricingWarning = pricingWarning,
                Warnings = warnings
            };
        }

        private async Task<TariffResolution> FindDrugTariffAsync(
            Guid drugId,
            EncounterInsuranceContext context,
            CancellationToken cancellationToken)
        {
            var date = context.ServiceDate;

            var allCandidates = await _dbContext.Set<MstTariff>()
                .AsNoTracking()
                .Include(x => x.Drug)
                    .ThenInclude(x => x!.DrugCategory)
                .Include(x => x.TariffCategory)
                .Where(x =>
                    !x.IsDelete &&
                    x.IsActive &&
                    x.DrugId == drugId &&
                    (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= date) &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value.Date >= date))
                .ToListAsync(cancellationToken);

            if (allCandidates.Count == 0)
                return TariffResolution.NotFound();

            var compatible = allCandidates
                .Where(x =>
                    (!x.ServiceUnitId.HasValue || x.ServiceUnitId == context.ServiceUnitId) &&
                    (!x.ClinicId.HasValue || x.ClinicId == context.ClinicId) &&
                    (!x.PatientClassId.HasValue || x.PatientClassId == context.PatientClassId))
                .ToList();

            var exact = SelectBestTariff(compatible);
            if (exact != null)
                return TariffResolution.Exact(exact);

            // Fallback global tetap aman untuk tunai maupun asuransi karena tidak
            // mengikat unit, klinik, atau kelas pasien tertentu.
            var global = SelectBestTariff(allCandidates.Where(x =>
                !x.ServiceUnitId.HasValue &&
                !x.ClinicId.HasValue &&
                !x.PatientClassId.HasValue));

            if (global != null)
            {
                return TariffResolution.Fallback(
                    global,
                    "Tarif global digunakan karena tidak ditemukan tarif dengan scope encounter yang lebih spesifik.");
            }

            return TariffResolution.NotFound();
        }

        private static InsuranceCoverageResult BuildMissingTariffResult(EncounterInsuranceContext context, string message) => new()
        {
            IsValid = false,
            ErrorMessage = message,
            CoverageStatus = "ConfigurationMissing",
            IsCoverageApplicable = context.PaymentType != EncounterPaymentType.Cash,
            PaymentType = context.PaymentType,
            PaymentTypeName = context.PaymentTypeName,
            PricingWarning = message,
            CoverageNote = "Cakupan belum dapat ditentukan karena tarif belum tersedia.",
            Warnings = new List<string> { message }
        };

        private static MstTariff? SelectBestTariff(IEnumerable<MstTariff> candidates)
        {
            return candidates
                .OrderByDescending(x => x.ClinicId.HasValue)
                .ThenByDescending(x => x.ServiceUnitId.HasValue)
                .ThenByDescending(x => x.PatientClassId.HasValue)
                .ThenByDescending(x => x.EffectiveStartDate)
                .ThenBy(x => x.SortOrder)
                .ThenBy(x => x.Id)
                .FirstOrDefault();
        }

        private async Task<MstTariff?> FindProcedureTariffAsync(
            Guid procedureId,
            EncounterInsuranceContext context,
            CancellationToken cancellationToken)
        {
            var candidates = await _dbContext.Set<MstTariff>()
                .AsNoTracking()
                .Include(x => x.Procedure)
                .Include(x => x.TariffCategory)
                .Where(ProcedureTariffScope(context))
                .Where(x => x.ProcedureId == procedureId)
                .ToListAsync(cancellationToken);

            return SelectBestTariff(candidates);
        }

        private async Task<MstInsuranceTariff?> FindInsuranceTariffAsync(
            Guid tariffId,
            EncounterInsuranceContext context,
            CancellationToken cancellationToken)
        {
            if (!context.InsuranceProviderId.HasValue)
                return null;

            var candidates = await _dbContext.Set<MstInsuranceTariff>()
                .AsNoTracking()
                .Where(InsuranceTariffScope(context))
                .Where(x => x.TariffId == tariffId)
                .ToListAsync(cancellationToken);

            return SelectBestInsuranceTariff(candidates);
        }

        private async Task<MstInsuranceCoverageRule?> FindCoverageRuleAsync(
            MstTariff tariff,
            EncounterInsuranceContext context,
            CancellationToken cancellationToken)
        {
            if (!context.InsuranceProviderId.HasValue)
                return null;

            var candidates = await _dbContext.Set<MstInsuranceCoverageRule>()
                .AsNoTracking()
                .Where(CoverageRuleScope(context))
                .Where(CoverageRuleMatches(tariff))
                .ToListAsync(cancellationToken);

            return OrderCoverageRules(candidates).FirstOrDefault();
        }

        // Predikat kandidat dipakai bersama oleh jalur per item (query DB) dan jalur batch
        // ResolveProceduresAsync (query DB sekali lalu disaring di memori) agar hasilnya identik.
        private static Expression<Func<MstTariff, bool>> ProcedureTariffScope(EncounterInsuranceContext context)
        {
            var date = context.ServiceDate;
            var serviceUnitId = context.ServiceUnitId;
            var clinicId = context.ClinicId;
            var patientClassId = context.PatientClassId;

            return x =>
                !x.IsDelete &&
                x.IsActive &&
                x.ProcedureId.HasValue &&
                (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= date) &&
                (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value.Date >= date) &&
                (!x.ServiceUnitId.HasValue || x.ServiceUnitId == serviceUnitId) &&
                (!x.ClinicId.HasValue || x.ClinicId == clinicId) &&
                (!x.PatientClassId.HasValue || x.PatientClassId == patientClassId);
        }

        // internal: dipakai juga oleh BillingAmbulancePriceResolver supaya predikat kandidat kontrak satu sumber.
        internal static Expression<Func<MstInsuranceTariff, bool>> InsuranceTariffScope(EncounterInsuranceContext context)
        {
            var providerId = context.InsuranceProviderId;
            var date = context.ServiceDate;
            var planCode = NormalizeNullable(context.BenefitPlanCode);
            var patientClassId = context.PatientClassId;

            return x =>
                !x.IsDelete &&
                x.IsActive &&
                x.InsuranceProviderId == providerId &&
                (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= date) &&
                (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value.Date >= date) &&
                (!x.PatientClassId.HasValue || x.PatientClassId == patientClassId) &&
                (x.BenefitPlanCode == null || x.BenefitPlanCode == "" ||
                 (planCode != null && x.BenefitPlanCode.ToUpper() == planCode));
        }

        private static MstInsuranceTariff? SelectBestInsuranceTariff(IEnumerable<MstInsuranceTariff> candidates)
        {
            return candidates
                .OrderByDescending(x => x.PatientClassId.HasValue)
                .ThenByDescending(x => !string.IsNullOrWhiteSpace(x.BenefitPlanCode))
                .ThenByDescending(x => x.EffectiveStartDate)
                .ThenBy(x => x.SortOrder)
                .ThenBy(x => x.Id)
                .FirstOrDefault();
        }

        private static Expression<Func<MstInsuranceCoverageRule, bool>> CoverageRuleScope(EncounterInsuranceContext context)
        {
            var providerId = context.InsuranceProviderId;
            var date = context.ServiceDate;
            var planCode = NormalizeNullable(context.BenefitPlanCode);
            var patientClassId = context.PatientClassId;

            return x =>
                !x.IsDelete &&
                x.IsActive &&
                x.InsuranceProviderId == providerId &&
                (!x.PatientClassId.HasValue || x.PatientClassId == patientClassId) &&
                (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= date) &&
                (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value.Date >= date) &&
                (x.BenefitPlanCode == null || x.BenefitPlanCode == "" ||
                 (planCode != null && x.BenefitPlanCode.ToUpper() == planCode));
        }

        private static Expression<Func<MstInsuranceCoverageRule, bool>> CoverageRuleMatches(MstTariff tariff)
        {
            var tariffId = tariff.Id;
            var drugId = tariff.DrugId;
            var drugCategoryId = tariff.Drug?.DrugCategoryId;
            var procedureId = tariff.ProcedureId;
            var tariffCategoryId = tariff.TariffCategoryId;

            return x =>
                (x.ItemType == "Tariff" && x.TariffId == tariffId) ||
                (x.ItemType == "Drug" && drugId.HasValue && x.DrugId == drugId) ||
                (x.ItemType == "DrugCategory" && drugCategoryId.HasValue && x.DrugCategoryId == drugCategoryId) ||
                (x.ItemType == "Procedure" && procedureId.HasValue && x.ProcedureId == procedureId) ||
                (x.ItemType == "ServiceCategory" && x.TariffCategoryId == tariffCategoryId);
        }

        private sealed class CoveragePrefetch(
            Dictionary<Guid, List<MstInsuranceTariff>> insuranceTariffsByTariff,
            List<MstInsuranceCoverageRule> providerRules)
        {
            public MstInsuranceTariff? FindInsuranceTariff(Guid tariffId) =>
                insuranceTariffsByTariff.TryGetValue(tariffId, out var candidates)
                    ? SelectBestInsuranceTariff(candidates)
                    : null;

            public MstInsuranceCoverageRule? FindRule(MstTariff tariff) =>
                OrderCoverageRules(providerRules.Where(CoverageRuleMatches(tariff).Compile())).FirstOrDefault();
        }

        internal static IOrderedEnumerable<MstInsuranceCoverageRule> OrderCoverageRules(IEnumerable<MstInsuranceCoverageRule> rules) =>
            rules.OrderByDescending(x => GetRuleSpecificity(x.ItemType))
                .ThenByDescending(x => x.PatientClassId.HasValue)
                .ThenByDescending(x => !string.IsNullOrWhiteSpace(x.BenefitPlanCode))
                .ThenByDescending(x => x.Priority)
                .ThenByDescending(x => x.EffectiveStartDate)
                .ThenBy(x => x.SortOrder)
                .ThenBy(x => x.Id);

        private static InsuranceCoverageResult BuildCashResult(
            MstTariff tariff,
            EncounterInsuranceContext context,
            decimal quantity,
            decimal unitPrice,
            decimal totalPrice,
            bool isFallbackTariff = false,
            string? pricingWarning = null)
        {
            return new InsuranceCoverageResult
            {
                IsValid = true,
                TariffId = tariff.Id,
                TariffCode = tariff.TariffCode,
                TariffName = tariff.TariffName,
                PaymentType = context.PaymentType,
                PaymentTypeName = context.PaymentTypeName,
                PricingSource = "HospitalTariff",
                IsCoverageApplicable = false,
                IsCovered = false,
                CoverageStatus = "NotApplicable",
                CoveragePercent = 0,
                Quantity = quantity,
                HospitalUnitPrice = unitPrice,
                UnitPrice = unitPrice,
                TotalPrice = totalPrice,
                CoveredAmount = 0,
                PatientPayAmount = totalPrice,
                IsNeedApproval = tariff.IsNeedApproval,
                IsNeedGuaranteeLetter = false,
                IsAllowExcessPaymentByPatient = true,
                IsFallbackTariff = isFallbackTariff,
                PricingWarning = pricingWarning,
                CoverageNote = pricingWarning,
                Warnings = string.IsNullOrWhiteSpace(pricingWarning)
                    ? new List<string>()
                    : new List<string> { pricingWarning }
            };
        }

        private static InsuranceCoverageResult BuildNotCoveredResult(
            MstTariff tariff,
            EncounterInsuranceContext context,
            decimal quantity,
            decimal hospitalUnitPrice,
            decimal hospitalTotalPrice,
            string note,
            MstInsuranceTariff? insuranceTariff = null,
            MstInsuranceCoverageRule? rule = null,
            bool isFallbackTariff = false,
            string? pricingWarning = null)
        {
            var isGuarantorNeedApproval = (rule?.IsNeedApproval ?? false) ||
                (tariff.Drug != null && context.IsNeedApprovalForDrug) ||
                (tariff.Procedure != null && context.IsNeedApprovalForProcedure);

            var noteWithGuarantor = note;
            if (isGuarantorNeedApproval)
            {
                var pName = !string.IsNullOrWhiteSpace(context.InsuranceProviderName) ? context.InsuranceProviderName : "Penjamin";
                var aNote = $"Perlu persetujuan {pName}";
                if (!noteWithGuarantor.Contains("Perlu persetujuan"))
                {
                    noteWithGuarantor = string.IsNullOrWhiteSpace(noteWithGuarantor) ? aNote : $"{noteWithGuarantor} · {aNote}";
                }
            }

            return new InsuranceCoverageResult
            {
                IsValid = true,
                TariffId = tariff.Id,
                TariffCode = tariff.TariffCode,
                TariffName = tariff.TariffName,
                InsuranceTariffId = insuranceTariff?.Id,
                InsuranceCoverageRuleId = rule?.Id,
                PaymentType = context.PaymentType,
                PaymentTypeName = context.PaymentTypeName,
                PricingSource = "HospitalTariff",
                IsCoverageApplicable = true,
                IsCovered = false,
                CoverageStatus = "NotCovered",
                CoveragePercent = 0,
                Quantity = quantity,
                HospitalUnitPrice = hospitalUnitPrice,
                ContractUnitPrice = insuranceTariff?.ContractPrice,
                UnitPrice = hospitalUnitPrice,
                TotalPrice = hospitalTotalPrice,
                CoveredAmount = 0,
                PatientPayAmount = hospitalTotalPrice,
                IsNeedApproval = tariff.IsNeedApproval,
                IsNeedGuarantorApproval = isGuarantorNeedApproval,
                IsNeedGuaranteeLetter = rule?.IsNeedGuaranteeLetter
                    ?? context.IsNeedGuaranteeLetter,
                IsAllowExcessPaymentByPatient = rule?.IsAllowExcessPaymentByPatient
                    ?? context.IsAllowExcessPaymentByPatient,
                InsuranceProviderId = context.InsuranceProviderId,
                InsuranceProviderName = context.InsuranceProviderName,
                BenefitPlanCode = context.BenefitPlanCode,
                BenefitPlanName = context.BenefitPlanName,
                CoverageNote = string.IsNullOrWhiteSpace(pricingWarning)
                    ? noteWithGuarantor
                    : $"{noteWithGuarantor} {pricingWarning}",
                ApprovalInstruction = rule?.ApprovalInstruction,
                BillingInstruction = rule?.BillingInstruction,
                IsFallbackTariff = isFallbackTariff,
                PricingWarning = pricingWarning,
                Warnings = string.IsNullOrWhiteSpace(pricingWarning)
                    ? new List<string>()
                    : new List<string> { pricingWarning }
            };
        }

        // internal: rumus harga kontrak yang sama dipakai BillingAmbulancePriceResolver (tanpa duplikasi aturan).
        internal static decimal ResolveContractUnitPrice(
            MstInsuranceTariff insuranceTariff,
            decimal hospitalUnitPrice)
        {
            if (insuranceTariff.IsUsingContractPrice)
                return Math.Max(0m, insuranceTariff.ContractPrice);

            if (insuranceTariff.DiscountPercent.HasValue)
            {
                var percent = Math.Clamp(insuranceTariff.DiscountPercent.Value, 0m, 100m);
                return Math.Max(0m, RoundMoney(hospitalUnitPrice * (100m - percent) / 100m));
            }

            if (insuranceTariff.DiscountAmount.HasValue)
                return Math.Max(0m, RoundMoney(hospitalUnitPrice - insuranceTariff.DiscountAmount.Value));

            return Math.Max(0m, insuranceTariff.ContractPrice);
        }

        private static int GetRuleSpecificity(string? itemType)
        {
            return itemType?.Trim().ToLowerInvariant() switch
            {
                "tariff" => 500,
                "drug" => 400,
                "procedure" => 400,
                "drugcategory" => 300,
                "servicecategory" => 200,
                _ => 0
            };
        }

        private static bool IsEffective(
            DateTime? startDate,
            DateTime? endDate,
            DateTime serviceDate)
        {
            return (!startDate.HasValue || startDate.Value.Date <= serviceDate.Date) &&
                   (!endDate.HasValue || endDate.Value.Date >= serviceDate.Date);
        }

        private static string NormalizeCoverageStatus(string? value)
        {
            return value?.Trim().ToLowerInvariant() switch
            {
                "covered" => "Covered",
                "partialcovered" => "PartiallyCovered",
                "partiallycovered" => "PartiallyCovered",
                "notcovered" => "NotCovered",
                "needapproval" => "NeedApproval",
                _ => "Covered"
            };
        }

        private static string? NormalizeNullable(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim().ToUpperInvariant();
        }

        private static decimal RoundMoney(decimal value)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }

        private static string? BuildCoverageNote(
            MstInsuranceCoverageRule? rule,
            IReadOnlyCollection<string> warnings)
        {
            var values = new List<string>();

            if (!string.IsNullOrWhiteSpace(rule?.Description))
                values.Add(rule.Description.Trim());

            values.AddRange(warnings.Where(x => !string.IsNullOrWhiteSpace(x)));

            return values.Count == 0
                ? null
                : string.Join(" ", values.Distinct());
        }
        private sealed class TariffResolution
        {
            public MstTariff? Tariff { get; private set; }
            public bool IsFallback { get; private set; }
            public string? Warning { get; private set; }

            public static TariffResolution Exact(MstTariff tariff)
            {
                return new TariffResolution
                {
                    Tariff = tariff,
                    IsFallback = false
                };
            }

            public static TariffResolution Fallback(MstTariff tariff, string warning)
            {
                return new TariffResolution
                {
                    Tariff = tariff,
                    IsFallback = true,
                    Warning = warning
                };
            }

            public static TariffResolution NotFound()
            {
                return new TariffResolution();
            }
        }
    }

    public class InsuranceCoverageResult
    {
        public bool IsValid { get; set; }
        public string? ErrorMessage { get; set; }

        public Guid? TariffId { get; set; }
        public string? TariffCode { get; set; }
        public string? TariffName { get; set; }
        public Guid? InsuranceTariffId { get; set; }
        public Guid? InsuranceCoverageRuleId { get; set; }

        public EncounterPaymentType PaymentType { get; set; }
        public string PaymentTypeName { get; set; } = string.Empty;
        public string PricingSource { get; set; } = string.Empty;
        public bool IsFallbackTariff { get; set; }
        public string? PricingWarning { get; set; }

        public bool IsCoverageApplicable { get; set; }
        public bool IsCovered { get; set; }
        public string CoverageStatus { get; set; } = "Unknown";
        public decimal CoveragePercent { get; set; }

        public decimal Quantity { get; set; }
        public decimal HospitalUnitPrice { get; set; }
        public decimal? ContractUnitPrice { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public decimal CoveredAmount { get; set; }
        public decimal PatientPayAmount { get; set; }
        public decimal CoPaymentAmount { get; set; }

        public bool IsNeedApproval { get; set; }
        public bool IsNeedGuarantorApproval { get; set; }
        public bool IsNeedGuaranteeLetter { get; set; }
        public bool IsAllowExcessPaymentByPatient { get; set; }

        public Guid? InsuranceProviderId { get; set; }
        public string? InsuranceProviderName { get; set; }
        public string? BenefitPlanCode { get; set; }
        public string? BenefitPlanName { get; set; }

        public string? ApprovalInstruction { get; set; }
        public string? BillingInstruction { get; set; }
        public string? CoverageNote { get; set; }
        public List<string> Warnings { get; set; } = new();

        public static InsuranceCoverageResult Fail(
            string message,
            string coverageStatus = "Invalid")
        {
            return new InsuranceCoverageResult
            {
                IsValid = false,
                ErrorMessage = message,
                CoverageStatus = coverageStatus
            };
        }
    }
}

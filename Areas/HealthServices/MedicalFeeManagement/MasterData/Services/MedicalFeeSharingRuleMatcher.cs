using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Services
{
    /// <summary>
    /// Status hasil pencocokan baris aturan tarif bagi hasil dokter (MDF-DES-020).
    /// </summary>
    public enum MedicalFeeSharingRuleMatchStatus
    {
        /// <summary>Ditemukan tepat satu baris aturan tarif yang sah dan paling spesifik.</summary>
        Matched,

        /// <summary>Tidak ditemukan baris aturan tarif yang berlaku (keadaan bisnis normal).</summary>
        NoRule,

        /// <summary>Ditemukan lebih dari satu baris aturan tarif pada tingkat kekhususan tertinggi (konflik konfigurasi data).</summary>
        Overlap
    }

    /// <summary>
    /// Hasil resolusi pemilihan baris aturan tarif bagi hasil dokter (MDF-DES-020).
    /// </summary>
    public sealed record MedicalFeeSharingRuleMatchResult(
        MedicalFeeSharingRuleMatchStatus Status,
        MdfSharingRule? Rule = null,
        int? Specificity = null,
        int? ConflictCount = null,
        string? ReasonCode = null,
        string? Message = null,
        int? PayerSpecificity = null)
    {
        public static MedicalFeeSharingRuleMatchResult Matched(MdfSharingRule rule, int specificity, int payerSpecificity = 0) =>
            new(MedicalFeeSharingRuleMatchStatus.Matched, rule, specificity, ReasonCode: "RESOLVED", PayerSpecificity: payerSpecificity);

        public static MedicalFeeSharingRuleMatchResult NoRule(string reasonCode, string message) =>
            new(MedicalFeeSharingRuleMatchStatus.NoRule, ReasonCode: reasonCode, Message: message);

        public static MedicalFeeSharingRuleMatchResult Overlap(int conflictCount, int specificity, string message) =>
            new(MedicalFeeSharingRuleMatchStatus.Overlap, Specificity: specificity, ConflictCount: conflictCount, ReasonCode: "MDF_RULE_OVERLAP", Message: message);
    }

    /// <summary>
    /// Komponen bersama untuk pencocokan baris aturan tarif bagi hasil dokter (MDF-DES-020, MDF-INTEGRATION-1.1 §4.4).
    /// Digunakan secara identik oleh:
    /// 1. Port in-process Billing <c>MedicalFeeDoctorShareResolver</c> (<c>IBillingDoctorShareResolver</c>)
    /// 2. Mesin perhitungan jasa medis bulanan <c>MedicalFeeCalculationService</c>
    ///
    /// Menegakkan hierarki tingkat kekhususan (Specificity):
    /// 4 = Tarif spesifik (<c>TariffId</c> cocok persis)
    /// 3 = Kategori tarif (<c>TariffCategoryId</c> cocok)
    /// 2 = Bawaan peran (<c>TariffId</c> dan <c>TariffCategoryId</c> kosong)
    /// 1 = Tidak cocok
    ///
    /// Dimensi penjamin (<c>PayerKind</c>, <c>InsuranceProviderId</c>) ditimbang LEBIH DULU daripada lingkup tarif:
    /// 2 = perusahaan asuransi tertentu, 1 = jenis penjamin, 0 = semua penjamin. Bila sebuah penjamin punya aturan untuk
    /// peran itu, aturan penjamin itu yang dipakai; bila tidak, jatuh ke aturan "semua penjamin". Penjamin layanan yang tidak
    /// diketahui (<paramref name="payerKind"/> null) hanya dicocokkan dengan aturan "semua penjamin".
    /// </summary>
    public class MedicalFeeSharingRuleMatcher
    {
        /// <summary>
        /// Mencocokkan baris aturan tarif yang paling spesifik untuk satu peran, tanggal layanan, dan lingkup tarif.
        /// </summary>
        public MedicalFeeSharingRuleMatchResult MatchRule(
            IEnumerable<MdfSharingRule> rules,
            Guid roleId,
            DateOnly serviceDate,
            Guid? tariffId,
            Guid? tariffCategoryId,
            string? roleCode = null,
            string? serviceDescription = null,
            string? agreementNumber = null,
            string? payerKind = null,
            Guid? insuranceProviderId = null)
        {
            var normalizedPayerKind = MdfSharingPayerKinds.Normalize(payerKind);

            var roleRules = rules
                .Where(r => !r.IsDelete &&
                            r.RoleId == roleId &&
                            r.EffectiveStart <= serviceDate &&
                            (r.EffectiveEnd == null || r.EffectiveEnd >= serviceDate))
                .ToList();

            var candidateRules = roleRules
                .Where(r => PayerSpecificity(r, normalizedPayerKind, insuranceProviderId) >= 0)
                .ToList();

            if (candidateRules.Count == 0)
            {
                var roleLabel = !string.IsNullOrWhiteSpace(roleCode) ? $"'{roleCode}'" : $"ID {roleId}";
                var agreementLabel = !string.IsNullOrWhiteSpace(agreementNumber) ? $" pada kesepakatan {agreementNumber}" : string.Empty;

                if (roleRules.Count > 0)
                {
                    // Ada aturan untuk peran ini, tetapi seluruhnya khusus penjamin lain.
                    var payerLabel = normalizedPayerKind == null
                        ? "belum diketahui"
                        : $"adalah {MdfSharingPayerKinds.Label(normalizedPayerKind)}";
                    return MedicalFeeSharingRuleMatchResult.NoRule(
                        "RULE_MISSING",
                        $"Aturan tarif untuk peran {roleLabel}{agreementLabel} per {serviceDate} hanya berlaku untuk penjamin tertentu, sedangkan penjamin layanan ini {payerLabel}. Tambahkan aturan untuk penjamin tersebut atau aturan Semua Penjamin.");
                }

                return MedicalFeeSharingRuleMatchResult.NoRule(
                    "RULE_MISSING",
                    $"Tidak ditemukan aturan tarif untuk peran {roleLabel}{agreementLabel} per {serviceDate}.");
            }

            var ruleGroups = candidateRules
                .Select(r => new
                {
                    Rule = r,
                    PayerSpecificity = PayerSpecificity(r, normalizedPayerKind, insuranceProviderId),
                    Specificity = r.TariffId.HasValue && tariffId.HasValue && r.TariffId == tariffId ? 4 :
                                  r.TariffCategoryId.HasValue && tariffCategoryId.HasValue && r.TariffCategoryId == tariffCategoryId ? 3 :
                                  !r.TariffId.HasValue && !r.TariffCategoryId.HasValue ? 2 : 1
                })
                .Where(x => x.Specificity > 1 || (!candidateRules.Any(cr => cr.TariffId.HasValue || cr.TariffCategoryId.HasValue)))
                .OrderByDescending(x => x.PayerSpecificity)
                .ThenByDescending(x => x.Specificity)
                .ToList();

            if (ruleGroups.Count == 0)
            {
                var descLabel = !string.IsNullOrWhiteSpace(serviceDescription) ? $" untuk layanan '{serviceDescription}'." : ".";
                return MedicalFeeSharingRuleMatchResult.NoRule(
                    "RULE_MISSING",
                    $"Tidak ada baris tarif dengan lingkup tindakan yang cocok{descLabel}");
            }

            var topSpecificity = ruleGroups[0].Specificity;
            var topPayerSpecificity = ruleGroups[0].PayerSpecificity;
            var bestMatches = ruleGroups
                .Where(x => x.Specificity == topSpecificity && x.PayerSpecificity == topPayerSpecificity)
                .Select(x => x.Rule)
                .ToList();

            if (bestMatches.Count > 1)
            {
                var roleLabel = !string.IsNullOrWhiteSpace(roleCode) ? $"'{roleCode}'" : $"ID {roleId}";
                return MedicalFeeSharingRuleMatchResult.Overlap(
                    bestMatches.Count,
                    topSpecificity,
                    $"MDF_RULE_OVERLAP: Ditemukan {bestMatches.Count} baris aturan tarif yang bertabrakan pada tingkat kekhususan {topSpecificity} untuk peran {roleLabel} pada tanggal {serviceDate}.");
            }

            // MDF-BE-01: aturan yang meminta basis selain bruto tagihan belum dihitung mesin. Tertahan sebagai belum terhitung,
            // tidak dihitung diam-diam dengan basis bruto.
            if (!MdfSharingBaseTypes.IsSupported(bestMatches[0].SharingBaseType))
            {
                var roleLabel = !string.IsNullOrWhiteSpace(roleCode) ? $"'{roleCode}'" : $"ID {roleId}";
                return MedicalFeeSharingRuleMatchResult.NoRule(
                    "SHARING_BASE_UNSUPPORTED",
                    $"Aturan tarif untuk peran {roleLabel} per {serviceDate} memakai basis '{MdfSharingBaseTypes.Label(bestMatches[0].SharingBaseType)}' yang belum didukung mesin perhitungan. Ubah basis aturan ke Bruto tagihan Billing atau tunggu dukungan basis tersebut.");
            }

            return MedicalFeeSharingRuleMatchResult.Matched(bestMatches[0], topSpecificity, topPayerSpecificity);
        }

        /// <summary>
        /// Kecocokan baris aturan dengan penjamin layanan: -1 = tidak cocok, 0 = semua penjamin, 1 = jenis penjamin,
        /// 2 = perusahaan asuransi tertentu.
        /// </summary>
        private static int PayerSpecificity(MdfSharingRule rule, string? payerKind, Guid? insuranceProviderId)
        {
            if (rule.InsuranceProviderId.HasValue)
            {
                return string.Equals(payerKind, MdfSharingPayerKinds.Insurance, StringComparison.Ordinal) &&
                       insuranceProviderId == rule.InsuranceProviderId
                    ? 2
                    : -1;
            }

            var ruleKind = MdfSharingPayerKinds.Normalize(rule.PayerKind);
            if (ruleKind == null)
            {
                return 0;
            }

            return string.Equals(ruleKind, payerKind, StringComparison.Ordinal) ? 1 : -1;
        }
    }
}


using System.Text.RegularExpressions;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Penentu jenis PPh dan jenis perhitungan sebuah kebijakan (PAY-BE-FIX-040). PrlTaxPolicy belum punya kolom jenis, sehingga jenis
/// dibaca dari nama dan catatan kebijakan. Aturannya hanya ada di sini supaya layar, pemeriksaan irisan, mesin payroll, dan pajak
/// jasa medis Finance tidak pernah menilai jenis dengan cara yang berbeda.
/// </summary>
public static class PayrollTaxPolicyClassifier
{
    private static readonly Regex TerWord = new(@"\bTER\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static string Article(PrlTaxPolicy policy)
    {
        if (Contains(policy.Title, "PPh 23") || Contains(policy.Title, "PPH23") || (policy.Notes != null && Contains(policy.Notes, "PPH23")))
            return TaxArticles.Pph23;

        return TaxArticles.Pph21;
    }

    public static string CalculationType(PrlTaxPolicy policy)
    {
        var title = policy.Title;
        if (Article(policy) == TaxArticles.Pph23)
        {
            if (Contains(title, "Outsourcing")) return TaxPolicyCalculationTypes.Pph23OutsourcingServices;
            if (Contains(title, "Manajemen") || Contains(title, "Konsultasi")) return TaxPolicyCalculationTypes.Pph23ManagementConsulting;
            if (Contains(title, "Teknik")) return TaxPolicyCalculationTypes.Pph23TechnicalServices;
            if (Contains(title, "Sewa")) return TaxPolicyCalculationTypes.Pph23RentAsset;
            if (Contains(title, "Royalti") || Contains(title, "Bunga")) return TaxPolicyCalculationTypes.Pph23RoyaltyInterest;
            return TaxPolicyCalculationTypes.Pph23OtherServicesPmk141;
        }

        if (Contains(title, "Dokter") || Contains(title, "Tenaga Ahli")) return TaxPolicyCalculationTypes.NonEmployeeExpert;
        if (Contains(title, "Honorarium") || Contains(title, "Bukan Pegawai")) return TaxPolicyCalculationTypes.NonEmployeeHonorarium;
        if (Contains(title, "Kontrak")) return TaxPolicyCalculationTypes.ContractEmployeeTer;
        if (Contains(title, "Harian")) return TaxPolicyCalculationTypes.NonPermanentDaily;
        if (Contains(title, "Tidak Tetap")) return TaxPolicyCalculationTypes.NonPermanentMonthly;

        // Label kebijakan pegawai tetap di layar adalah "Pegawai Tetap (TER & Pasal 17)": nama yang menyebutnya tidak boleh terbaca
        // sebagai kebijakan "Pasal 17" saja.
        if (Contains(title, "Pegawai Tetap") || TerWord.IsMatch(title)) return TaxPolicyCalculationTypes.PermanentEmployeeTer;
        if (Contains(title, "Pasal 17")) return TaxPolicyCalculationTypes.Pph21Pasal17;

        return TaxPolicyCalculationTypes.PermanentEmployeeTer;
    }

    private static bool Contains(string value, string term) => value.Contains(term, StringComparison.OrdinalIgnoreCase);
}

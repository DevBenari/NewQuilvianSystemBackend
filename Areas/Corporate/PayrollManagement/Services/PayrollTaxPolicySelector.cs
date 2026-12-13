using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Kebijakan PPh yang berlaku pada satu tanggal, dipilih menurut jenis PPh dan kategori penerima (PAY-BE-FIX-040). Pegawai tetap hanya
/// memakai kebijakan pegawai tetap dan tenaga ahli hanya kebijakan tenaga ahli; kebijakan kategori lain tidak pernah dipinjam, dan
/// kebijakan PPh 23 (badan usaha) tidak pernah dipakai untuk orang pribadi.
/// </summary>
public sealed class PayrollTaxPolicySelector
{
    private readonly DateTime _asOf;
    private readonly List<(string CalculationType, PayrollTaxPolicy Policy)> _candidates;

    public PayrollTaxPolicySelector(DateTime asOf, IEnumerable<PrlTaxPolicy> effectiveNewestFirst)
    {
        _asOf = asOf;
        _candidates = effectiveNewestFirst
            .Where(x => PayrollTaxPolicyClassifier.Article(x) == TaxArticles.Pph21)
            .Select(x => (PayrollTaxPolicyClassifier.CalculationType(x), PayrollTaxPolicy.FromEntity(x)))
            .ToList();
    }

    /// <summary>Kebijakan untuk penerima ini, atau null bila tidak ada kebijakan yang cocok.</summary>
    public PayrollTaxPolicy? For(string? article, string? category)
    {
        var type = CalculationTypeFor(category);
        if (article == TaxArticles.Pph26) return ForPph26(type);
        return type is null
            ? null
            : _candidates.Where(x => x.CalculationType == type).Select(x => x.Policy).FirstOrDefault();
    }

    /// <summary>
    /// Pesan penahan bila kategori ini tidak punya kebijakan padahal kebijakan PPh 21 lain berlaku. Null bila tidak ada kebijakan PPh 21
    /// sama sekali atau kategorinya tidak punya formula; pesan umum mesin yang dipakai.
    /// </summary>
    public string? MissingMessage(string? article, string? category)
    {
        var type = CalculationTypeFor(category);
        if (article != TaxArticles.Pph21 || type is null || _candidates.Count == 0 || For(article, category) is not null) return null;

        var label = type == TaxPolicyCalculationTypes.NonEmployeeExpert ? "tenaga ahli" : "pegawai tetap";
        var others = string.Join(", ", _candidates.Select(x => x.Policy.Version));
        return $"Belum ada kebijakan PPh 21 {label} yang berlaku pada {_asOf:dd-MM-yyyy}. Kebijakan lain yang berlaku ({others}) "
            + "terbaca sebagai kategori lain sehingga tidak dipakai; periksa kategori dan nama kebijakan di Kebijakan Tarif PPh.";
    }

    private static string? CalculationTypeFor(string? category) => category switch
    {
        TaxRecipientCategories.PermanentEmployee => TaxPolicyCalculationTypes.PermanentEmployeeTer,
        TaxRecipientCategories.NonEmployeeExpert => TaxPolicyCalculationTypes.NonEmployeeExpert,
        _ => null
    };

    // Tarif PPh 26 tidak bergantung kategori: kebijakan PPh 21 yang memuat tarifnya didahulukan, lalu yang kategorinya cocok. Tarif P3B
    // pada profil pajak tetap bisa dihitung walaupun kebijakan tidak memuat tarif PPh 26.
    private PayrollTaxPolicy? ForPph26(string? type) => _candidates
        .OrderByDescending(x => x.Policy.Pph26RatePercent.HasValue)
        .ThenByDescending(x => x.CalculationType == type)
        .Select(x => x.Policy)
        .FirstOrDefault();
}

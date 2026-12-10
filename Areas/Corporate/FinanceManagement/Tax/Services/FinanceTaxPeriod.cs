using System.Text.RegularExpressions;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Services;

/// <summary>
/// Pembantu masa pajak <c>YYYY-MM</c> yang dipakai register setoran dan ringkasan masa (FIN-VAL-332, FIN-VAL-345).
/// Satu sumber agar kedua layanan menolak masa yang tidak sah dengan pesan yang sama.
/// </summary>
internal static class FinanceTaxPeriod
{
    private static readonly Regex Pattern = new(
        @"^(?<year>\d{4})-(?<month>0[1-9]|1[0-2])$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <summary>Masa harus <c>YYYY-MM</c>, bulan 01–12, tahun 2000–2100. Selain itu 400.</summary>
    public static (int Year, int Month) Parse(string? value)
    {
        var match = value is null ? null : Pattern.Match(value.Trim());
        if (match is null || !match.Success
            || !int.TryParse(match.Groups["year"].Value, out var year) || year is < 2000 or > 2100)
        {
            throw new TaxDepositBadRequestException("Masa pajak harus berbentuk tahun-bulan, misalnya 2027-07.");
        }

        return (year, int.Parse(match.Groups["month"].Value));
    }

    public static string Format(int year, int month) => $"{year:0000}-{month:00}";

    /// <summary>Menambah bulan secara kalender, mis. (2027, 11) + 2 → (2028, 1).</summary>
    public static (int Year, int Month) AddMonths(int year, int month, int months)
    {
        var index = (year * 12 + (month - 1)) + months;
        return (index / 12, index % 12 + 1);
    }

    /// <summary>Urutan kronologis masa: negatif bila a sebelum b.</summary>
    public static int Compare((int Year, int Month) a, (int Year, int Month) b) =>
        (a.Year * 12 + a.Month).CompareTo(b.Year * 12 + b.Month);
}

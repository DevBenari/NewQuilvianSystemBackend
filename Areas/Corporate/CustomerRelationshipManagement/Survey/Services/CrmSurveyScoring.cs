namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;

/// <summary>Nilai satu unsur IKM dari satu jawaban: nomor unsur (1–9) dan nilai skala 1–4.</summary>
public readonly record struct CrmIkmElementValue(int ElementNumber, int Value);

/// <summary>IKM unit beserta kategori mutunya.</summary>
public sealed record CrmIkmResult(decimal Score, string Category);

/// <summary>
/// Rumus skor survei (<c>G-09</c>, <c>CRM-ASM-007</c>; <c>02-backend-architecture.md</c> 26.2). Aturan murni tanpa basis data,
/// dipakai saat jawaban diterima dan oleh ringkasan hasil.
///
/// <list type="bullet">
/// <item><b>IKM per jawaban</b> = rata-rata unsur jawaban itu × 25, dua desimal. Hanya untuk rincian.</item>
/// <item><b>IKM unit</b> mengikuti Permenpan RB 14/2017: rata-rata tiap unsur dari seluruh jawaban, lalu rata-rata tertimbang
/// unsur-unsur itu dengan bobot sama, × 25. Bila setiap jawaban mengisi semua unsur, hasilnya sama dengan rata-rata seluruh
/// nilai unsur × 25. Contoh <c>AT-130</c>: rata-rata unsur 3,5 dan 3,0 → 81,25, kategori B.</item>
/// <item><b>Kategori mutu</b>: A 88,31–100; B 76,61–88,30; C 65,00–76,60; D 25,00–64,99.</item>
/// <item><b>Skor rendah</b>: NPS ≤ <c>LowNpsMax</c>, atau sedikitnya satu unsur ≤ <c>LowIkmItemMax</c>.</item>
/// </list>
/// </summary>
public static class CrmSurveyScoring
{
    public const decimal IkmMultiplier = 25m;

    public const decimal CategoryAMin = 88.31m;
    public const decimal CategoryBMin = 76.61m;
    public const decimal CategoryCMin = 65.00m;

    /// <summary>Rata-rata unsur satu jawaban × 25; kosong bila jawaban tanpa unsur IKM.</summary>
    public static decimal? ResponseIkm(IEnumerable<int> elementValues)
    {
        var values = elementValues.ToList();
        return values.Count == 0 ? null : Round((decimal)values.Sum() / values.Count * IkmMultiplier);
    }

    /// <summary>IKM unit dari nilai unsur seluruh jawaban dalam periode; kosong bila tidak ada nilai.</summary>
    public static CrmIkmResult? UnitIkm(IEnumerable<CrmIkmElementValue> values)
    {
        var elementAverages = values
            .GroupBy(x => x.ElementNumber)
            .Select(g => (decimal)g.Sum(x => x.Value) / g.Count())
            .ToList();
        if (elementAverages.Count == 0)
        {
            return null;
        }

        var score = Round(elementAverages.Sum() / elementAverages.Count * IkmMultiplier);
        return new CrmIkmResult(score, Category(score));
    }

    /// <summary>Kategori mutu Permenpan RB 14/2017 untuk nilai IKM (sudah dibulatkan dua desimal).</summary>
    public static string Category(decimal ikm) => Round(ikm) switch
    {
        >= CategoryAMin => "A",
        >= CategoryBMin => "B",
        >= CategoryCMin => "C",
        _ => "D"
    };

    /// <summary>Skor rendah menurut <c>CRM-ASM-007</c>.</summary>
    public static bool IsLowScore(int? npsScore, IEnumerable<int> elementValues, int lowNpsMax, int lowIkmItemMax) =>
        (npsScore is { } nps && nps <= lowNpsMax) || elementValues.Any(x => x <= lowIkmItemMax);

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}

using System.Text.RegularExpressions;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;

/// <summary>Identitas pihak yang sudah siap dikirim ke Accounting: nama orang tersamar, NPWP hanya empat digit terakhir.</summary>
public sealed record FinanceTaxParty(AccTaxPartyKind Kind, string Name, string? TaxIdMasked);

/// <summary>
/// Penyamaran identitas pihak pada antarmuka pajak (FIN-DEC-298, Lampiran A 14.3 butir 12). Badan usaha dan penjamin tampil
/// utuh; orang perorangan dan jenis yang tidak dapat dipastikan disamarkan. Nilai utuh NPWP/NIK tidak pernah keluar dari sini.
/// </summary>
public static class FinanceTaxPartyMasker
{
    // Penanda pihak yang tidak teridentifikasi. Sengaja satu karakter: Accounting menyamarkan ulang setiap kata untuk pihak
    // yang bukan badan usaha, sehingga kalimat seperti "Tidak diketahui" akan berubah menjadi "T**** d********".
    public const string UnknownName = "-";

    private const int MaxNameLength = 200;
    private const int VisibleDigits = 4;

    // Bentuk badan yang memastikan pihak adalah badan usaha. UD, PD, dan Toko sengaja tidak masuk: usaha perorangan sering
    // membawa nama pemiliknya, jadi diperlakukan "tidak dapat dipastikan" dan disamarkan.
    private static readonly HashSet<string> LegalForms = new(StringComparer.OrdinalIgnoreCase)
    {
        "PT", "CV", "FIRMA", "FA", "KOPERASI", "YAYASAN", "PERUM", "PERUMDA", "PERSERO", "TBK", "PERKUMPULAN"
    };

    private static readonly char[] NameSeparators = [' ', '.', ',', '(', ')'];

    private static readonly Regex Word = new(@"\S+", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public static FinanceTaxParty Person(string? name, string? taxId) =>
        new(AccTaxPartyKind.Person, Cut(MaskName(OrUnknown(name))), MaskTaxId(taxId));

    public static FinanceTaxParty Business(string? name, string? taxId) =>
        new(AccTaxPartyKind.Business, Cut(OrUnknown(name)), MaskTaxId(taxId));

    public static FinanceTaxParty Uncertain(string? name, string? taxId) =>
        new(AccTaxPartyKind.Unknown, Cut(MaskName(OrUnknown(name))), MaskTaxId(taxId));

    /// <summary>
    /// Master supplier tidak mencatat apakah pemasok badan usaha atau perorangan. Hanya nama yang jelas berbentuk badan
    /// (PT, CV, Yayasan, dan sejenisnya) yang tampil utuh; selain itu disamarkan.
    /// </summary>
    public static FinanceTaxParty Supplier(string? supplierName, string? legalName, string? taxNumber)
    {
        var name = string.IsNullOrWhiteSpace(legalName) ? supplierName : legalName;

        return HasLegalForm(legalName) || HasLegalForm(supplierName)
            ? Business(name, taxNumber)
            : Uncertain(name, taxNumber);
    }

    /// <summary>Huruf awal tiap kata diikuti bintang sepanjang sisa kata, mis. "Budi Santoso" → "B*** S******".</summary>
    public static string MaskName(string name) =>
        Word.Replace(name, m => m.Value.Length <= 1 ? m.Value : m.Value[0] + new string('*', m.Value.Length - 1));

    /// <summary>
    /// Hanya empat digit terakhir yang tampak. Nomor dengan empat digit atau kurang dianggap belum tercatat, supaya tidak
    /// pernah ada nomor yang terkirim utuh.
    /// </summary>
    public static string? MaskTaxId(string? value)
    {
        var digits = new string((value ?? string.Empty).Where(char.IsDigit).ToArray());
        if (digits.Length <= VisibleDigits) return null;

        return new string('•', digits.Length - VisibleDigits) + digits[^VisibleDigits..];
    }

    private static bool HasLegalForm(string? name)
    {
        var tokens = (name ?? string.Empty).Split(NameSeparators, StringSplitOptions.RemoveEmptyEntries);

        return tokens.Length > 1 && (LegalForms.Contains(tokens[0]) || LegalForms.Contains(tokens[^1]));
    }

    private static string OrUnknown(string? name) => string.IsNullOrWhiteSpace(name) ? UnknownName : name.Trim();

    private static string Cut(string value) => value.Length <= MaxNameLength ? value : value[..MaxNameLength];
}

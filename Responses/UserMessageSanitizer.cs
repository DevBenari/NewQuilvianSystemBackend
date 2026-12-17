using System.Text.RegularExpressions;

namespace QuilvianSystemBackend.Responses
{
    /// <summary>
    /// Membuang kode aturan internal (mis. "(VR-REC-02)", "VR-ONB-35:", "[INT-HR-41]") dari pesan yang dibaca pengguna.
    /// Service tetap menulis kodenya supaya mudah dilacak di source, test, dan log; pengguna cukup membaca kalimatnya.
    /// </summary>
    public static class UserMessageSanitizer
    {
        private const string Code =
            @"(?<!\w)(?:VR-[A-Z]{2,5}-\d+[A-Za-z]?" +
            @"|HRD-(?:DEC|BR|ASM)-\d+" +
            @"|AT-HRD-[A-Z0-9]+(?:-[A-Z0-9]+)*" +
            @"|INT-HR(?:-[A-Z]+)*-\d+" +
            @"|(?:PAY|BEN|LEV|PRF|DED|ATT|TRN|SCH|REC|ONB|EMP|TRV|OPP|CRD)-B\d+" +
            @"|AUD-HRD\d+-\d+" +
            @"|(?:FIN-HRD-\d+-BE|BE-HRD)-\d+" +
            @"|WF-W\d+" +
            @"|M\d{2}-P\d-\d+" +
            @"|P0-[A-Z])(?!\w)";

        private const string CodeList =
            Code + @"(?:\s*(?:,|/|;|&|\+|dan|–|-)\s*" + Code + @"|\s*(?:s\.d\.|–)\s*\d+)*";

        private const RegexOptions Options = RegexOptions.Compiled | RegexOptions.CultureInvariant;

        // Pesan tanpa kode dikembalikan apa adanya, supaya teks biasa tidak pernah tersentuh perapian di bawah.
        private static readonly Regex AnyCode = new(@"\b(?:VR-[A-Z]{2,5}-\d|HRD-(?:DEC|BR|ASM)-\d|INT-HR-|AT-HRD-)", Options);

        // "VR-ONB-35: …", "VR-SCH-02 (B2): …", "[VR-HRS-15] …"
        private static readonly Regex LeadingCode = new(@"^\s*\[?" + CodeList + @"\]?(?:\s*\([^)]*\))?\s*[:—–-]?\s*(?=\S)", Options);

        // "… (VR-REC-12, HRD-DEC-077)", "… (HRD-DEC-085 butir 9)"
        private static readonly Regex CodeOnlyBrackets = new(@"\s*[\(\[]\s*" + CodeList + @"(?:\s+butir\s+\d+)?\s*[\)\]]", Options);

        // "(HRD-DEC-216: teks)" menjadi "(teks)"
        private static readonly Regex CodeAtBracketStart = new(@"(?<=[\(\[])\s*" + CodeList + @"\s*[:—–-]?\s*", Options);

        // "… sesuai aturan VR-EMP-01", "…, HRD-DEC-110)", "Validasi VR-OPP-01 Gagal"
        private static readonly Regex InlineCode = new(
            @"\s*[,/;–—-]?\s*\b(?:(?:sesuai|berdasarkan|menurut|lihat)(?:\s+dengan)?\s+)?(?:(?:aturan|ketentuan|keputusan|kebijakan|gerbang|syarat|per)\s+)?" + CodeList,
            Options);

        private static readonly Regex EmptyBrackets = new(@"\s*[\(\[]\s*[,/;:–-]*\s*[\)\]]", Options);
        private static readonly Regex AfterOpenBracket = new(@"([\(\[])\s*[,/;:]?\s+", Options);
        private static readonly Regex BeforeCloseBracket = new(@"\s*[,/;:]?\s*([\)\]])", Options);
        private static readonly Regex SpaceBeforePunctuation = new(@"\s+([.,;:])", Options);
        private static readonly Regex RepeatedSpace = new(@"\s{2,}", Options);

        public static string Clean(string? message)
        {
            if (string.IsNullOrWhiteSpace(message) || !AnyCode.IsMatch(message))
            {
                return message ?? string.Empty;
            }

            var text = LeadingCode.Replace(message, string.Empty);
            text = CodeOnlyBrackets.Replace(text, string.Empty);
            text = CodeAtBracketStart.Replace(text, string.Empty);
            text = InlineCode.Replace(text, string.Empty);
            text = EmptyBrackets.Replace(text, string.Empty);
            text = AfterOpenBracket.Replace(text, "$1");
            text = BeforeCloseBracket.Replace(text, "$1");
            text = SpaceBeforePunctuation.Replace(text, "$1");
            text = RepeatedSpace.Replace(text, " ").Trim();

            if (text.Length == 0)
            {
                return message;
            }

            return char.IsLower(text[0]) && !char.IsLower(message.TrimStart()[0])
                ? char.ToUpperInvariant(text[0]) + text[1..]
                : text;
        }
    }
}

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace QuilvianSystemBackend.Areas.HealthServices.RadiologyManagement.Services
{
    /// <summary>
    /// Penjaga data yang keluar ke penyedia AI (<c>RAD-OPEN-014</c>, pengaman 1–2).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Gambar.</b> Metadata berkas dibuang sebelum dikirim: segmen JPEG APP1 (EXIF/XMP), APP3–APP13,
    /// APP15, dan COM; chunk PNG <c>tEXt</c>, <c>zTXt</c>, <c>iTXt</c>, <c>eXIf</c>, <c>tIME</c>. Ekspor
    /// alat rontgen kerap menaruh nama atau No. RM di situ. Berkas yang strukturnya tak terbaca
    /// ditolak, tidak dikirim apa adanya. Tulisan yang <i>tergambar</i> di piksel tidak dapat dibuang
    /// di sini — petugas wajib mengunggah gambar tanpa identitas tercetak.
    /// </para>
    /// <para>
    /// <b>Informasi klinis.</b> Ditolak bila memuat nama, No. RM, nomor identitas, nomor telepon,
    /// atau tanggal lahir pasien pesanan itu, atau deret 16 angka berbentuk NIK. Pemeriksaan ini
    /// jaring pengaman, bukan jaminan: identitas orang lain atau penulisan yang disamarkan tetap lolos.
    /// </para>
    /// </remarks>
    public static class RadAiPrivacyGuard
    {
        public sealed record PatientIdentity(
            string? FullName,
            string? NickName,
            string? MedicalRecordNumber,
            string? IdentityNumber,
            string? PhoneNumber,
            DateTime? BirthDate);

        private const int MinNameTokenLength = 4;
        private const int MinNumberLength = 6;

        private static readonly Regex NikPattern = new(@"(?<!\d)\d{16}(?!\d)", RegexOptions.Compiled);

        /// <summary>
        /// Jenis identitas pertama yang ditemukan (untuk pesan galat; nilainya tidak pernah
        /// dikembalikan), atau <c>null</c> bila tidak ada.
        /// </summary>
        public static string? FindIdentity(string text, PatientIdentity patient)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            var words = " " + NormalizeWords(text) + " ";
            var alnum = OnlyAlphanumeric(text);
            var digitRuns = Regex.Matches(text, @"\d[\d\s.\-/]*\d|\d")
                .Select(m => OnlyDigits(m.Value))
                .ToList();

            if (ContainsName(words, patient.FullName) || ContainsName(words, patient.NickName))
                return "nama pasien";

            var mrn = OnlyAlphanumeric(patient.MedicalRecordNumber);
            if (mrn.Length >= 4 && alnum.Contains(mrn, StringComparison.Ordinal))
                return "No. RM pasien";

            if (MatchesNumber(digitRuns, patient.IdentityNumber) || NikPattern.IsMatch(text))
                return "nomor identitas (NIK)";

            if (MatchesNumber(digitRuns, patient.PhoneNumber))
                return "nomor telepon pasien";

            if (patient.BirthDate is DateTime lahir && ContainsDate(text, lahir))
                return "tanggal lahir pasien";

            return null;
        }

        private static bool ContainsName(string words, string? name)
        {
            var normalized = NormalizeWords(name);
            if (normalized.Length == 0)
                return false;

            if (words.Contains(" " + normalized + " ", StringComparison.Ordinal))
                return true;

            return normalized
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(t => t.Length >= MinNameTokenLength)
                .Any(t => words.Contains(" " + t + " ", StringComparison.Ordinal));
        }

        private static bool MatchesNumber(List<string> digitRuns, string? number)
        {
            var digits = OnlyDigits(number);
            if (digits.Length < MinNumberLength)
                return false;

            // Nomor telepon 08… dan +628… / 628… dianggap sama.
            var tail = digits.StartsWith("62", StringComparison.Ordinal) ? digits[2..]
                : digits.StartsWith('0') ? digits[1..]
                : digits;

            return digitRuns.Any(run => run.Contains(digits, StringComparison.Ordinal) ||
                                        (tail.Length >= MinNumberLength && run.EndsWith(tail, StringComparison.Ordinal)));
        }

        private static bool ContainsDate(string text, DateTime date)
        {
            var formats = new[] { "dd-MM-yyyy", "dd/MM/yyyy", "dd.MM.yyyy", "d-M-yyyy", "d/M/yyyy", "yyyy-MM-dd", "yyyy/MM/dd", "ddMMyyyy" };
            var compact = Regex.Replace(text, @"\s+", string.Empty);

            if (formats.Any(f => compact.Contains(date.ToString(f, CultureInfo.InvariantCulture), StringComparison.Ordinal)))
                return true;

            // "12 Maret 1980"
            var indo = CultureInfo.GetCultureInfo("id-ID");
            var spoken = NormalizeWords(date.ToString("d MMMM yyyy", indo));
            return (" " + NormalizeWords(text) + " ").Contains(" " + spoken + " ", StringComparison.Ordinal);
        }

        private static string NormalizeWords(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            var builder = new StringBuilder(value.Length);
            foreach (var c in value.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
                    continue;
                builder.Append(char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : ' ');
            }

            return Regex.Replace(builder.ToString(), @"\s+", " ").Trim();
        }

        private static string OnlyAlphanumeric(string? value) =>
            new((value ?? string.Empty).Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray());

        private static string OnlyDigits(string? value) =>
            new((value ?? string.Empty).Where(char.IsAsciiDigit).ToArray());

        /* ================================================================ *
         * Metadata gambar
         * ================================================================ */

        /// <summary>
        /// Salinan gambar tanpa metadata teks, atau <c>null</c> bila struktur berkas tak dikenali.
        /// </summary>
        public static byte[]? StripMetadata(byte[] bytes, string contentType) => contentType switch
        {
            "image/jpeg" => StripJpeg(bytes),
            "image/png" => StripPng(bytes),
            _ => null,
        };

        private static byte[]? StripJpeg(byte[] b)
        {
            if (b.Length < 4 || b[0] != 0xFF || b[1] != 0xD8)
                return null;

            using var output = new MemoryStream(b.Length);
            output.Write(b, 0, 2);
            var pos = 2;

            while (pos < b.Length)
            {
                if (b[pos] != 0xFF)
                    return null;

                // Byte pengisi 0xFF boleh mendahului penanda.
                var markerPos = pos;
                while (markerPos < b.Length && b[markerPos] == 0xFF)
                    markerPos++;
                if (markerPos >= b.Length)
                    return null;

                var marker = b[markerPos];

                // Penanda tanpa panjang: TEM dan RST0–RST7.
                if (marker == 0x01 || marker is >= 0xD0 and <= 0xD7)
                {
                    output.WriteByte(0xFF);
                    output.WriteByte(marker);
                    pos = markerPos + 1;
                    continue;
                }

                // SOS: sisanya data citra terkompresi sampai EOI — disalin utuh.
                if (marker == 0xDA)
                {
                    output.WriteByte(0xFF);
                    output.Write(b, markerPos, b.Length - markerPos);
                    return output.ToArray();
                }

                if (marker == 0xD9)
                {
                    output.WriteByte(0xFF);
                    output.WriteByte(marker);
                    return output.ToArray();
                }

                if (markerPos + 2 >= b.Length)
                    return null;

                var length = (b[markerPos + 1] << 8) | b[markerPos + 2];
                var end = markerPos + 1 + length;
                if (length < 2 || end > b.Length)
                    return null;

                // Disimpan: APP0 (JFIF), APP2 (profil warna ICC), APP14 (Adobe, menentukan warna).
                var buang = marker == 0xE1 || marker is >= 0xE3 and <= 0xED || marker == 0xEF || marker == 0xFE;
                if (!buang)
                {
                    output.WriteByte(0xFF);
                    output.Write(b, markerPos, end - markerPos);
                }

                pos = end;
            }

            return null;
        }

        private static readonly HashSet<string> PngTextChunks = new(StringComparer.Ordinal)
        {
            "tEXt", "zTXt", "iTXt", "eXIf", "tIME",
        };

        private static byte[]? StripPng(byte[] b)
        {
            if (b.Length < 8)
                return null;

            using var output = new MemoryStream(b.Length);
            output.Write(b, 0, 8);
            var pos = 8;

            while (pos + 12 <= b.Length)
            {
                var length = (long)((uint)b[pos] << 24 | (uint)b[pos + 1] << 16 | (uint)b[pos + 2] << 8 | b[pos + 3]);
                var total = 12 + length;
                if (pos + total > b.Length)
                    return null;

                var type = Encoding.ASCII.GetString(b, pos + 4, 4);
                if (!PngTextChunks.Contains(type))
                    output.Write(b, pos, (int)total);

                pos += (int)total;
                if (type == "IEND")
                    return output.ToArray();
            }

            return null;
        }
    }
}

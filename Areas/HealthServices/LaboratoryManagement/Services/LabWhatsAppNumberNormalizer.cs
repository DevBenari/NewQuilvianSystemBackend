namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Normalisasi nomor WhatsApp data induk pasien (<c>LAB-DEC-292</c>; <c>BE-LAB-41</c>) — aturan yang
    /// sama dengan <c>normalizeWhatsAppPhone</c> Registrasi di frontend (<c>CAP-P34-12</c>), disalin ke
    /// backend supaya ada <b>satu</b> aturan: frontend tidak menormalkan ulang.
    ///
    /// <list type="number">
    /// <item>Buang semua karakter selain angka (<c>+62 812-3456-7890</c> → <c>6281234567890</c>).</item>
    /// <item>Awalan <c>0</c> → <c>62</c> (<c>0812…</c> → <c>62812…</c>); awalan <c>8</c> → <c>62</c> di depannya.</item>
    /// <item>Hasil wajib berawalan <c>628</c> dan panjang 10–15 angka.</item>
    /// </list>
    ///
    /// Nomor yang gagal diperlakukan sama dengan kosong oleh pemanggil (<c>PatientPhoneInvalid</c>);
    /// data induk tidak diubah Laboratorium.
    /// </summary>
    public static class LabWhatsAppNumberNormalizer
    {
        /// <summary>Nomor ternormalkan <c>628…</c>, atau <c>null</c> bila kosong atau tidak sah.</summary>
        public static string? Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;

            var digits = new string(value.Where(char.IsAsciiDigit).ToArray());
            if (digits.Length == 0) return null;

            if (digits.StartsWith('0')) digits = "62" + digits[1..];
            else if (digits.StartsWith('8')) digits = "62" + digits;

            return digits.StartsWith("628", StringComparison.Ordinal) && digits.Length is >= 10 and <= 15
                ? digits
                : null;
        }
    }
}

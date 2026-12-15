using System.Globalization;
using System.Security.Claims;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Services.Security
{
    /// <summary>
    /// PLAN-REPAIR-042: akun yang masih memakai sandi awal wajib menggantinya sebelum memakai aplikasi.
    /// </summary>
    /// <remarks>
    /// Sandi awal dibentuk dari tanggal lahir, jadi siapa pun yang tahu tanggal lahir pegawai bisa masuk ke akunnya.
    /// Aturan ini hanya untuk akun milik orang. Akun perangkat (kiosk, layar antrean, tablet bed) dan akun sistem masuk
    /// tanpa orang yang bisa mengganti sandinya; mewajibkannya akan menghentikan layanan pasien. Di basis data tanda
    /// <c>MustChangePassword</c> pada akun perangkat tetap menyala karena mengikuti nilai bawaan.
    /// </remarks>
    public static class InitialPasswordPolicy
    {
        /// <summary>Klaim token yang menandai sesi dengan sandi awal.</summary>
        public const string PendingClaim = "password_change_required";

        /// <summary>Kode galat yang dibaca frontend untuk membuka halaman ganti sandi.</summary>
        public const string ErrorCode = "PASSWORD_CHANGE_REQUIRED";

        public const string BlockedMessage = "Ganti sandi awal Anda terlebih dahulu sebelum memakai aplikasi.";

        /// <summary>Kalimat aturan sandi awal yang dibaca petugas; formatnya sama dengan <see cref="FromBirthDate"/>.</summary>
        public const string RuleText = "tanggal lahir (format ddMMMyyyy, mis. 04Apr1995) dan wajib diganti saat login berikutnya";

        /// <summary>Sandi awal dari tanggal lahir, contoh 4 April 1995 menjadi 04Apr1995.</summary>
        public static string FromBirthDate(DateTime birthDate) => birthDate.ToString("ddMMMyyyy", CultureInfo.InvariantCulture);

        public static bool IsChangeRequired(ApplicationUser user, bool isDeviceAccount) =>
            user.MustChangePassword &&
            !isDeviceAccount &&
            user.UserType is UserType.SuperAdmin
                or UserType.Employee
                or UserType.PermanentDoctor
                or UserType.GuestDoctor
                or UserType.ExternalUser;

        public static bool HasPendingClaim(ClaimsPrincipal principal) =>
            principal.HasClaim(PendingClaim, "true");
    }
}

using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Services.Security
{
    /// <summary>
    /// PLAN-REPAIR-043: mengembalikan sandi pegawai atau dokter yang lupa ke sandi awal (tanggal lahir). Akun yang terkunci
    /// karena salah sandi ikut dibuka, dan sandinya wajib diganti saat login berikutnya.
    /// </summary>
    /// <remarks>
    /// Petugas yang mereset tahu sandi sementaranya. Karena itu akun SuperAdmin hanya boleh direset SuperAdmin lain;
    /// tanpa batas ini petugas SDM bisa mereset akun SuperAdmin lalu masuk dengan hak penuh.
    /// </remarks>
    public sealed class AccountPasswordResetService
    {
        /// <summary>Di bawah umur ini tanggal lahir dianggap salah isi, sehingga tidak layak menjadi sandi.</summary>
        private const int MinimumAge = 17;

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AccessPermissionService _accessPermissionService;

        public AccountPasswordResetService(
            UserManager<ApplicationUser> userManager,
            AccessPermissionService accessPermissionService)
        {
            _userManager = userManager;
            _accessPermissionService = accessPermissionService;
        }

        public async Task<AccountPasswordResetResult> ResetAsync(ApplicationUser? user, DateTime? birthDate, ClaimsPrincipal actor)
        {
            if (user == null)
            {
                return Reject("Orang ini belum memiliki akun login.");
            }

            if (user.Id.ToString() == actor.FindFirstValue(ClaimTypes.NameIdentifier))
            {
                return Reject("Sandi Anda sendiri diganti lewat Profil, bukan direset.");
            }

            if (!user.IsActive)
            {
                return Reject("Akun login ini tidak aktif, sehingga sandinya tidak direset.");
            }

            if (await _accessPermissionService.IsSuperAdminAccountAsync(user) &&
                !await _accessPermissionService.IsSuperAdminAsync(actor))
            {
                return new AccountPasswordResetResult(
                    StatusCodes.Status403Forbidden,
                    "Akun ini berhak SuperAdmin. Sandinya hanya dapat direset oleh SuperAdmin lain.");
            }

            if (birthDate == null || birthDate.Value.Year < 1900 || birthDate.Value.Date > DateTime.UtcNow.Date.AddYears(-MinimumAge))
            {
                return Reject("Tanggal lahir belum terisi atau tidak wajar. Perbaiki tanggal lahir terlebih dahulu, karena dipakai sebagai sandi sementara.");
            }

            // Diisi sebelum sandinya direset supaya semuanya tersimpan sekaligus; sandi sementara tidak pernah berlaku tanpa tanda wajib ganti.
            user.MustChangePassword = true;
            user.LockoutEnd = null;
            user.AccessFailedCount = 0;
            user.UpdateDateTime = DateTime.UtcNow;

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, InitialPasswordPolicy.FromBirthDate(birthDate.Value));

            return result.Succeeded
                ? new AccountPasswordResetResult(StatusCodes.Status200OK, $"Sandi {user.DisplayName} direset ke {InitialPasswordPolicy.RuleText}.")
                : Reject("Sandi gagal direset. Coba lagi beberapa saat.");
        }

        private static AccountPasswordResetResult Reject(string message) => new(StatusCodes.Status400BadRequest, message);
    }

    public sealed record AccountPasswordResetResult(int StatusCode, string Message)
    {
        public bool IsSuccess => StatusCode == StatusCodes.Status200OK;
    }
}

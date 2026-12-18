using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.DTOs.Auth
{
    public class ChangeInitialPasswordRequest
    {
        [Required(ErrorMessage = "Sandi saat ini wajib diisi.")]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sandi baru wajib diisi.")]
        [MinLength(8, ErrorMessage = "Sandi baru minimal 8 karakter.")]
        [MaxLength(128, ErrorMessage = "Sandi baru maksimal 128 karakter.")]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ulangi sandi baru wajib diisi.")]
        [Compare(nameof(NewPassword), ErrorMessage = "Ulangan sandi baru tidak sama.")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }
}

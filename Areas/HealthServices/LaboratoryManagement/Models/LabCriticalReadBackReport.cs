using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Laporan baca ulang nilai kritis — satu per kejadian (<c>INV-93</c>). Kehadirannya yang
    /// menuntaskan kejadian. Isinya tidak diubah sesudah disimpan; perbaikan lewat
    /// <see cref="LabCriticalReadBackAddendum"/>.
    /// </summary>
    [Table("LabCriticalReadBackReport", Schema = "public")]
    public class LabCriticalReadBackReport : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LabCriticalEventId { get; set; }

        /// <summary>Pelapor = akun yang login.</summary>
        [Required]
        public Guid ReporterUserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string ReporterNameSnapshot { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? ReporterPositionNameSnapshot { get; set; }

        public Guid? RecipientDoctorId { get; set; }

        /// <summary>Penerima berupa pengguna. Tanpa FK.</summary>
        public Guid? RecipientUserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string RecipientNameSnapshot { get; set; } = string.Empty;

        /// <summary>Misalnya <i>DPJP</i>, <i>Perawat ruangan</i>.</summary>
        [Required]
        [MaxLength(100)]
        public string RecipientRoleText { get; set; } = string.Empty;

        /// <summary>Waktu pelaporan menurut pelapor (<c>VAL-195</c>).</summary>
        public DateTime ReportedAt { get; set; }

        /// <summary>Saat disimpan — saat kejadian tuntas.</summary>
        public DateTime RecordedAt { get; set; }

        public LabCriticalReportChannel Channel { get; set; }

        /// <summary>Wajib bila <see cref="Channel"/> = <c>Other</c>.</summary>
        [MaxLength(200)]
        public string? ChannelNote { get; set; }

        /// <summary>Penerima telah membacakan ulang nilainya. Hanya <c>true</c> yang sah (CHECK).</summary>
        public bool ReadBackConfirmed { get; set; }

        /// <summary>Teks yang dibacakan ulang penerima. <b>Sensitif</b> — nilai klinis.</summary>
        [Required]
        [MaxLength(500)]
        public string ReadBackText { get; set; } = string.Empty;

        /// <summary>Sama untuk laporan yang disimpan sekelompok (37.10 butir 5).</summary>
        public Guid? RecordingBatchId { get; set; }

        public LabCriticalEvent? LabCriticalEvent { get; set; }

        public ICollection<LabCriticalReadBackAddendum> Addenda { get; set; } = new List<LabCriticalReadBackAddendum>();
    }
}

using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Satu percobaan pemberitahuan kejadian kritis kepada satu penerima pada satu tingkat.
    /// Notifikasi aplikasi ditulis lewat layanan notifikasi SDM (<c>INT-12</c>); WhatsApp hanya
    /// dicatat petugas. Pemberitahuan <b>bukan</b> pelaporan — kejadian baru tuntas lewat laporan
    /// baca ulang.
    /// </summary>
    [Table("LabCriticalNotificationAttempt", Schema = "public")]
    public class LabCriticalNotificationAttempt : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LabCriticalEventId { get; set; }

        public LabCriticalRecipientRole RecipientRole { get; set; }

        /// <summary>Terisi bila penerima berasal dari tingkat eskalasi.</summary>
        public int? LevelNumber { get; set; }

        /// <summary>Akun penerima. Tanpa FK (<c>REG-ACTOR-FK</c>).</summary>
        public Guid? RecipientUserId { get; set; }

        public Guid? RecipientDoctorId { get; set; }

        /// <summary>Nama penerima atau nama jabatan.</summary>
        [Required]
        [MaxLength(200)]
        public string RecipientNameSnapshot { get; set; } = string.Empty;

        public LabCriticalNotificationChannel Channel { get; set; }

        public LabCriticalNotificationOutcome Outcome { get; set; } = LabCriticalNotificationOutcome.Pending;

        /// <summary>Jumlah percobaan kirim; paling banyak 5.</summary>
        public int AttemptCount { get; set; }

        public DateTime? LastAttemptAt { get; set; }

        public DateTime? NextAttemptAt { get; set; }

        /// <summary>Kode kegagalan saja, tanpa isi pesan.</summary>
        [MaxLength(60)]
        public string? FailureCode { get; set; }

        /// <summary>Notifikasi SDM yang terbentuk; dibaca untuk tanda <i>dibaca</i>. Tanpa FK lintas modul.</summary>
        public Guid? HrdNotificationId { get; set; }

        /// <summary>Nomor WhatsApp saat dicatat. <b>Sensitif</b> — kontak.</summary>
        [MaxLength(30)]
        public string? WhatsAppNumberSnapshot { get; set; }

        /// <summary>Petugas yang mencatat WhatsApp manual.</summary>
        public Guid? RecordedByUserId { get; set; }

        /// <summary>Catatan singkat tanpa data klinis.</summary>
        [MaxLength(200)]
        public string? Note { get; set; }

        /// <summary>
        /// <c>{eventId}:{role}:{level}:{userId}</c> untuk saluran aplikasi — satu (kejadian, penerima,
        /// tingkat) hanya diberi tahu sekali walau pekerja berjalan dua kali.
        /// </summary>
        [MaxLength(150)]
        public string? DedupKey { get; set; }

        public LabCriticalEvent? LabCriticalEvent { get; set; }
    }
}

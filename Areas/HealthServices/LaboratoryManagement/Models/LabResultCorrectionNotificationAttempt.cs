using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Satu lonceng koreksi tidak kritis kepada satu penerima — sekaligus kotak keluar pekerja latar
    /// (<c>S6-1</c>, <c>LAB-DC-104</c>; data dictionary 27.4).
    /// </summary>
    /// <remarks>
    /// Hanya untuk pengajuan yang disetujui dan versi barunya tidak kritis; dikirim di luar transaksi
    /// persetujuan (<c>INV-106</c>) lewat layanan notifikasi Human Resource (<c>INT-12</c>).
    /// Satu lonceng per akun penerima per pengajuan.
    /// </remarks>
    [Table("LabResultCorrectionNotificationAttempt", Schema = "public")]
    public class LabResultCorrectionNotificationAttempt : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LabResultCorrectionRequestId { get; set; }

        /// <summary><see cref="LabCriticalRecipientRole.OrderingDoctor"/> atau <see cref="LabCriticalRecipientRole.Dpjp"/>.</summary>
        public LabCriticalRecipientRole RecipientRole { get; set; }

        /// <summary>Akun penerima; kosong → <see cref="LabCriticalNotificationOutcome.NoAccount"/>. Tanpa FK (<c>REG-ACTOR-FK</c>).</summary>
        public Guid? RecipientUserId { get; set; }

        public Guid? RecipientDoctorId { get; set; }

        [Required]
        [MaxLength(200)]
        public string RecipientNameSnapshot { get; set; } = string.Empty;

        public LabCriticalNotificationOutcome Outcome { get; set; } = LabCriticalNotificationOutcome.Pending;

        /// <summary>Jumlah percobaan kirim; paling banyak 5.</summary>
        public int AttemptCount { get; set; }

        public DateTime? LastAttemptAt { get; set; }

        public DateTime? NextAttemptAt { get; set; }

        /// <summary>Kode kegagalan saja, tanpa isi pesan.</summary>
        [MaxLength(100)]
        public string? FailureCode { get; set; }

        /// <summary>Notifikasi SDM yang terbentuk; dibaca untuk tanda <i>dibaca</i>. Tanpa FK lintas modul.</summary>
        public Guid? HrdNotificationId { get; set; }

        /// <summary><c>LAB-CORR:{Id}</c> — kirim ulang tidak menggandakan notifikasi.</summary>
        [MaxLength(150)]
        public string? DedupKey { get; set; }

        public LabResultCorrectionRequest? LabResultCorrectionRequest { get; set; }
    }
}

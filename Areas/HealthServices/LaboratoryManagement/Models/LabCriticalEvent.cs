using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Satu kejadian nilai kritis — akar aggregate <c>AGG-LAB-05</c> (<c>S5</c>, <c>LAB-DC-089</c>).
    ///
    /// Lahir saat hasil kritis <b>dirilis</b>, tepat satu per sumber dan versi hasil (<c>INV-89</c>,
    /// diamandemen <c>INV-110</c>): satu baris pemeriksaan PK/MB atau satu laporan PA. Keadaannya (menunggu laporan, terlambat, tuntas)
    /// <b>tidak disimpan</b>; ia dibaca dari ada-tidaknya laporan baca ulang dan dari batas waktu
    /// tingkat, sehingga tidak ada kolom status yang dapat tertinggal dari faktanya.
    /// </summary>
    [Table("LabCriticalEvent", Schema = "public")]
    public class LabCriticalEvent : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LabOrderId { get; set; }

        /// <summary>Sumber PK/MB. Tepat satu dari ini dan <see cref="LabPathologyReportId"/> terisi.</summary>
        public Guid? LabExaminationId { get; set; }

        /// <summary>Sumber PA.</summary>
        public Guid? LabPathologyReportId { get; set; }

        /// <summary>Disalin dari pesanan; penyaring daftar pantau.</summary>
        public LabDiscipline Discipline { get; set; }

        /// <summary>Waktu rilis — awal jam batas waktu.</summary>
        public DateTime OpenedAt { get; set; }

        /// <summary>
        /// Ringkasan nilai kritis yang dibekukan saat rilis. <b>Sensitif</b> — nilai klinis; dilarang
        /// masuk logger.
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string CriticalSummarySnapshot { get; set; } = string.Empty;

        /// <summary>Setelan batas waktu yang berlaku saat rilis. Kosong = tanpa batas waktu (<c>INV-91</c>).</summary>
        public Guid? SlaVersionId { get; set; }

        /// <summary>Token konkurensi — laporan baca ulang dan eskalasi tidak boleh saling menimpa.</summary>
        public int Version { get; set; }

        /// <summary>
        /// Versi hasil sumber kejadian (<c>S6-1</c>, <c>INV-110</c> mengamandemen <c>INV-89</c>):
        /// satu kejadian per (sumber, versi). Rilis pertama = 1; kejadian lama terisi 1 lewat bawaan.
        /// </summary>
        public int ResultVersionNumber { get; set; } = 1;

        /// <summary>Saat ditutup <i>digantikan koreksi</i>. Terisi bersama <see cref="SupersededByCorrectionRequestId"/>.</summary>
        public DateTime? SupersededAt { get; set; }

        /// <summary>Pengajuan koreksi yang menutup kejadian ini.</summary>
        public Guid? SupersededByCorrectionRequestId { get; set; }

        public LabOrder? LabOrder { get; set; }

        public LabResultCorrectionRequest? SupersededByCorrectionRequest { get; set; }

        public LabExamination? LabExamination { get; set; }

        public LabPathologyReport? LabPathologyReport { get; set; }

        public LabCriticalSlaVersion? SlaVersion { get; set; }

        public ICollection<LabCriticalEventLevel> Levels { get; set; } = new List<LabCriticalEventLevel>();

        public ICollection<LabCriticalNotificationAttempt> NotificationAttempts { get; set; } = new List<LabCriticalNotificationAttempt>();

        public ICollection<LabCriticalEscalation> Escalations { get; set; } = new List<LabCriticalEscalation>();

        public LabCriticalReadBackReport? ReadBackReport { get; set; }
    }
}

using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Satu pengajuan koreksi ganti nilai sesudah rilis — akar aggregate <c>AGG-LAB-06</c>
    /// (<c>S6-1</c>, <c>LAB-DC-100</c>; data dictionary 27.1).
    /// </summary>
    /// <remarks>
    /// Sasarannya tepat satu: baris pemeriksaan PK/MB atau laporan PA. Paling banyak satu pengajuan
    /// <see cref="LabBoundChangeStatus.Submitted"/> per sasaran (<c>INV-103</c>, index unik
    /// tersaring). Isi usulan disimpan utuh sebagai JSON <c>LabResultContent</c> skema bernomor;
    /// kolom hasil tidak berubah sampai pengajuan disetujui. Baris tidak pernah dihapus.
    /// </remarks>
    [Table("LabResultCorrectionRequest", Schema = "public")]
    public class LabResultCorrectionRequest : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Disalin dari sasaran — penjaga penyelesaian order dan gerbang penyerahan.</summary>
        [Required]
        public Guid LabOrderId { get; set; }

        /// <summary>Sasaran PK/MB. Tepat satu dari ini dan <see cref="LabPathologyReportId"/> terisi.</summary>
        public Guid? LabExaminationId { get; set; }

        /// <summary>Sasaran PA.</summary>
        public Guid? LabPathologyReportId { get; set; }

        /// <summary>Diturunkan dari sasaran — aktivasi, kode klinis, penyaring daftar.</summary>
        public LabDiscipline Discipline { get; set; }

        public LabBoundChangeStatus RequestStatus { get; set; } = LabBoundChangeStatus.Submitted;

        /// <summary>Nomor versi berlaku saat diajukan (<i>versi lama</i>, <c>LAB-DEC-348</c>).</summary>
        public int BaseVersionNumber { get; set; }

        /// <summary>
        /// Isi usulan lengkap, JSON <c>LabResultContent</c> skema <see cref="ContentSchemaVersion"/>.
        /// <b>Sensitif</b> — nilai klinis; dilarang masuk logger.
        /// </summary>
        [Required]
        public string ProposedContentSnapshot { get; set; } = string.Empty;

        public int ContentSchemaVersion { get; set; } = 1;

        public Guid ReasonId { get; set; }

        [Required]
        [MaxLength(50)]
        public string ReasonCodeSnapshot { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string ReasonNameSnapshot { get; set; } = string.Empty;

        /// <summary>Wajib bila alasan menuntut catatan. <b>Sensitif</b> — dapat berisi keterangan klinis.</summary>
        [MaxLength(500)]
        public string? ReasonNote { get; set; }

        /// <summary>Akun login pengaju; tidak pernah dari body. Tanpa FK (<c>REG-ACTOR-FK</c>).</summary>
        public Guid ProposedByUserId { get; set; }

        public Guid? ProposedByPositionId { get; set; }

        [MaxLength(200)]
        public string? ProposedByPositionNameSnapshot { get; set; }

        /// <summary>Penunjukan <c>LAB-VAL-{disiplin}</c> yang berlaku saat diajukan (<c>INV-104</c>).</summary>
        public Guid ProposedByPrivilegeId { get; set; }

        public DateTime ProposedAt { get; set; }

        /// <summary>Penyetuju atau penolak; pada <see cref="LabBoundChangeStatus.Withdrawn"/> = pengaju.</summary>
        public Guid? DecidedByUserId { get; set; }

        public Guid? DecidedByPositionId { get; set; }

        [MaxLength(200)]
        public string? DecidedByPositionNameSnapshot { get; set; }

        /// <summary>Penunjukan <c>LAB-REL-{disiplin}</c> saat menyetujui atau menolak (<c>INV-104</c>).</summary>
        public Guid? DecidedByPrivilegeId { get; set; }

        public DateTime? DecidedAt { get; set; }

        /// <summary>Wajib saat menolak. <b>Sensitif</b>.</summary>
        [MaxLength(500)]
        public string? DecisionNote { get; set; }

        /// <summary>Pengaju sendiri yang menyetujui — hanya PK/MB beralasan (<c>LAB-DEC-346</c>).</summary>
        public bool IsSelfApproval { get; set; }

        public Guid? SelfApprovalExceptionReasonId { get; set; }

        [MaxLength(200)]
        public string? SelfApprovalExceptionReasonNameSnapshot { get; set; }

        /// <summary><b>Sensitif</b>.</summary>
        [MaxLength(500)]
        public string? SelfApprovalExceptionNote { get; set; }

        /// <summary>= <see cref="BaseVersionNumber"/> + 1 saat disetujui (<i>versi baru</i>).</summary>
        public int? ResultingVersionNumber { get; set; }

        /// <summary>Token konkurensi — setujui, tolak, dan tarik serentak tidak saling menimpa.</summary>
        public int Version { get; set; }

        public LabOrder? LabOrder { get; set; }

        public LabExamination? LabExamination { get; set; }

        public LabPathologyReport? LabPathologyReport { get; set; }

        public LabResultCorrectionReason? Reason { get; set; }

        public LabFourEyesExceptionReason? SelfApprovalExceptionReason { get; set; }

        public ICollection<LabResultCorrectionNotificationAttempt> NotificationAttempts { get; set; } = new List<LabResultCorrectionNotificationAttempt>();
    }
}

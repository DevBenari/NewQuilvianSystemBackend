using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Satu versi hasil beku pemeriksaan PK/MB atau laporan PA — anggota <c>AGG-LAB-01</c>
    /// (<c>S6-1</c>, <c>LAB-DC-101</c>; data dictionary 27.2).
    /// </summary>
    /// <remarks>
    /// Kolom hasil pemeriksaan/laporan tetap mencerminkan versi berlaku (<c>ARCH-GAP-LAB-37</c>).
    /// Hasil yang tidak pernah dikoreksi <b>tidak punya baris di sini</b>; versi 1 disalin saat
    /// koreksi pertama disetujui. Nomor versi unik dan berurut per sasaran (<c>INV-107</c>), tepat
    /// satu <see cref="LabResultVersionStatus.Current"/> per sasaran.
    /// </remarks>
    [Table("LabResultVersion", Schema = "public")]
    public class LabResultVersion : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LabOrderId { get; set; }

        /// <summary>Sasaran PK/MB. Tepat satu dari ini dan <see cref="LabPathologyReportId"/> terisi.</summary>
        public Guid? LabExaminationId { get; set; }

        /// <summary>Sasaran PA.</summary>
        public Guid? LabPathologyReportId { get; set; }

        public LabDiscipline Discipline { get; set; }

        /// <summary>Mulai 1, berurut tanpa lompatan per sasaran.</summary>
        public int VersionNumber { get; set; }

        public LabResultVersionStatus Status { get; set; } = LabResultVersionStatus.Current;

        public LabResultVersionOrigin Origin { get; set; }

        /// <summary>
        /// Isi beku, JSON <c>LabResultContent</c> skema <see cref="ContentSchemaVersion"/>.
        /// <b>Sensitif</b> — nilai klinis; dilarang masuk logger.
        /// </summary>
        [Required]
        public string ContentSnapshot { get; set; } = string.Empty;

        public int ContentSchemaVersion { get; set; } = 1;

        /// <summary>Hasil penilai kritis saat versi ini berlaku (<c>LAB-DC-088</c> per versi).</summary>
        public bool IsCritical { get; set; }

        /// <summary>PA selalu <see cref="LabCriticalFlagSource.None"/> — kritis PA dari tingkat temuan.</summary>
        public LabCriticalFlagSource CriticalSource { get; set; } = LabCriticalFlagSource.None;

        /// <summary>Versi koreksi = saat persetujuan.</summary>
        public DateTime? CriticalEvaluatedAt { get; set; }

        /// <summary>Versi 1 = waktu rilis; versi 2 dan seterusnya = waktu persetujuan koreksi (<c>LAB-DEC-351</c>).</summary>
        public DateTime EffectiveAt { get; set; }

        /// <summary>Versi 1 = perilis; versi 2 dan seterusnya = penyetuju koreksi. Tanpa FK (<c>REG-ACTOR-FK</c>).</summary>
        public Guid ApprovedByUserId { get; set; }

        /// <summary>Terisi tepat bila <see cref="Origin"/> = <see cref="LabResultVersionOrigin.Correction"/>.</summary>
        public Guid? LabResultCorrectionRequestId { get; set; }

        public DateTime? SupersededAt { get; set; }

        public LabOrder? LabOrder { get; set; }

        public LabExamination? LabExamination { get; set; }

        public LabPathologyReport? LabPathologyReport { get; set; }

        public LabResultCorrectionRequest? LabResultCorrectionRequest { get; set; }
    }
}

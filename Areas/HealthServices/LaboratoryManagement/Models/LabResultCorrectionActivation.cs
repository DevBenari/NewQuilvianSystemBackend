using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Satu perubahan aktivasi koreksi sesudah rilis untuk satu disiplin (<c>S6-1</c>,
    /// <c>LAB-DC-103</c>; data dictionary 27.3). Keadaan kini = baris terbaru per disiplin;
    /// <b>tanpa baris = nonaktif</b> (<c>LAB-DEC-350</c>).
    /// </summary>
    /// <remarks>
    /// Tabel tersendiri berbentuk <see cref="LabPatientDeliveryActivation"/>, bukan perluasannya
    /// (<c>ARCH-GAP-LAB-38</c>): pemegangnya sama, keputusannya berbeda. PK dan MB hanya dapat
    /// diaktifkan dengan penegasan teken klinis <c>LAB-SIGN-002</c> (CHECK). Baris tidak pernah
    /// diubah atau dihapus.
    /// </remarks>
    [Table("LabResultCorrectionActivation", Schema = "public")]
    public class LabResultCorrectionActivation : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public LabDiscipline Discipline { get; set; }

        /// <summary>Keadaan sesudah perubahan ini.</summary>
        public bool Enabled { get; set; }

        /// <summary>Alasan perubahan — jejak keputusan.</summary>
        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        /// <summary>Teken klinis <c>LAB-SIGN-002</c> sudah ada — wajib saat mengaktifkan PK/MB.</summary>
        public bool ClinicalSignOffConfirmed { get; set; }

        /// <summary>Rujukan dokumen teken, mis. nomor dan tanggalnya.</summary>
        [MaxLength(200)]
        public string? ClinicalSignOffReference { get; set; }

        /// <summary>Akun login pengubah. Tanpa FK (<c>REG-ACTOR-FK</c>).</summary>
        public Guid ChangedByUserId { get; set; }

        public DateTime ChangedAt { get; set; }
    }
}

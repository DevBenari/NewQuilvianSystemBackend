using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Satu versi setelan batas waktu pelaporan kritis per disiplin (<c>LAB-DEC-333</c>). Setiap
    /// perubahan adalah versi baru yang menempuh pola pengajuan bersama (<c>LAB-DEC-335</c>); versi
    /// yang berlaku pada waktu <i>t</i> = <c>Approved</c>, bukan <c>Retire</c>, efektif ≤ <i>t</i>, dan
    /// belum berakhir.
    /// </summary>
    [Table("LabCriticalSlaVersion", Schema = "public")]
    public class LabCriticalSlaVersion : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        public LabDiscipline Discipline { get; set; }

        /// <summary>Berurutan per disiplin.</summary>
        public int VersionNumber { get; set; }

        // ── Pola pengajuan bersama (data-dictionary 26.9) ──

        public LabBoundChangeStatus RequestStatus { get; set; } = LabBoundChangeStatus.Submitted;

        public LabSafetyChangeKind ChangeKind { get; set; }

        /// <summary>Versi berlaku yang diganti atau dipensiunkan.</summary>
        public Guid? SupersedesVersionId { get; set; }

        [Required]
        [MaxLength(500)]
        public string ProposalReason { get; set; } = string.Empty;

        [Required]
        public Guid ProposedByUserId { get; set; }

        public DateTime ProposedAt { get; set; }

        /// <summary>Kosong = berlaku saat disetujui.</summary>
        public DateTime? EffectiveFrom { get; set; }

        /// <summary>Diisi saat pengganti atau pensiunnya disetujui.</summary>
        public DateTime? EffectiveUntil { get; set; }

        public Guid? DecidedByUserId { get; set; }

        public DateTime? DecidedAt { get; set; }

        [MaxLength(500)]
        public string? DecisionNote { get; set; }

        public int Version { get; set; }

        public LabCriticalSlaVersion? SupersedesVersion { get; set; }

        public ICollection<LabCriticalSlaLevel> Levels { get; set; } = new List<LabCriticalSlaLevel>();
    }
}

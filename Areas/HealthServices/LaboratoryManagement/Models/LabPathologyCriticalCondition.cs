using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Satu kondisi yang dianggap kritis pada Patologi Anatomi, diisi Sp.PA penanggung jawab
    /// (<c>DR-LAB-003</c>). Setiap tambah, ganti, atau pensiun menempuh pola pengajuan bersama
    /// (<c>LAB-DEC-335</c>); baris yang diganti tetap ada supaya laporan lama tetap merujuk versi
    /// yang berlaku saat disimpan.
    /// </summary>
    [Table("LabPathologyCriticalCondition", Schema = "public")]
    public class LabPathologyCriticalCondition : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(30)]
        public string ConditionCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        // ── Pola pengajuan bersama (data-dictionary 26.9) ──

        public LabBoundChangeStatus RequestStatus { get; set; } = LabBoundChangeStatus.Submitted;

        public LabSafetyChangeKind ChangeKind { get; set; }

        /// <summary>Baris berlaku yang diganti atau dipensiunkan.</summary>
        public Guid? SupersedesConditionId { get; set; }

        [Required]
        [MaxLength(500)]
        public string ProposalReason { get; set; } = string.Empty;

        [Required]
        public Guid ProposedByUserId { get; set; }

        public DateTime ProposedAt { get; set; }

        public DateTime? EffectiveFrom { get; set; }

        public DateTime? EffectiveUntil { get; set; }

        public Guid? DecidedByUserId { get; set; }

        public DateTime? DecidedAt { get; set; }

        [MaxLength(500)]
        public string? DecisionNote { get; set; }

        public int Version { get; set; }

        public LabPathologyCriticalCondition? SupersedesCondition { get; set; }
    }
}

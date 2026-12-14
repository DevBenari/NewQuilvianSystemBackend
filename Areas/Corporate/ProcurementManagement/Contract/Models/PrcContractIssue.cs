using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Kendala pelaksanaan; tidak mengubah status kontrak (PBJ-DEC-136).
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcContractIssue", Schema = "public")]
    public class PrcContractIssue : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ContractId { get; set; }

        public PrcContract? Contract { get; set; }

        public DateOnly IssueDate { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        /// <summary>Wajib saat diselesaikan.</summary>
        [MaxLength(1000)]
        public string? FollowUp { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = ProcurementStatuses.ContractIssue.Open;

        public DateTimeOffset? ResolvedAt { get; set; }

        public Guid RecordedByUserId { get; set; }
    }
}

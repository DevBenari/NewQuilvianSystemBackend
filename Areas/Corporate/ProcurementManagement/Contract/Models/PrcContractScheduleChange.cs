using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Jejak perubahan tanggal janji tahap, manual (dalam masa kontrak) atau dari addendum (PBJ-DEC-119).
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcContractScheduleChange", Schema = "public")]
    public class PrcContractScheduleChange : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid StageId { get; set; }

        public PrcContractStage? Stage { get; set; }

        public DateOnly OldPromisedDate { get; set; }

        public DateOnly NewPromisedDate { get; set; }

        /// <summary><c>MANUAL</c>/<c>ADDENDUM</c>.</summary>
        [Required]
        [MaxLength(20)]
        public string Source { get; set; } = string.Empty;

        public Guid? AddendumId { get; set; }

        public PrcContractAddendum? Addendum { get; set; }

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        public Guid ChangedByUserId { get; set; }
    }
}

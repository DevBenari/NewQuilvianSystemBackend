using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Termin pembayaran kontrak (PBJ-DEC-012, 118, 135). Status bayar tidak disimpan; dibaca dari Finance. Contoh: termin 2 bersyarat BAST ke-2.
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcContractTerm", Schema = "public")]
    public class PrcContractTerm : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ContractId { get; set; }

        public PrcContract? Contract { get; set; }

        public int TermNo { get; set; }

        public DateOnly PlannedDate { get; set; }

        /// <summary>SENSITIF. Σ termin berlaku = nilai kontrak.</summary>
        public decimal Amount { get; set; }

        /// <summary><c>BAST_COUNT</c>/<c>DATE</c>.</summary>
        [Required]
        [MaxLength(20)]
        public string ConditionType { get; set; } = string.Empty;

        /// <summary>Wajib bila <c>BAST_COUNT</c>: terpenuhi bila jumlah BAST berlaku ≥ nilai ini.</summary>
        public int? ConditionBastCount { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = ProcurementStatuses.ContractTerm.Planned;

        public DateTimeOffset? ConditionMetAt { get; set; }
    }
}

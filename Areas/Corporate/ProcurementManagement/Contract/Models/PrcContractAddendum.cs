using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Addendum nilai, waktu, atau lingkup barang kontrak yang ada (PBJ-DEC-116, 133, 137). Satu addendum berjalan per kontrak. Tahap dan termin usulan disimpan sebagai JSON sampai disetujui.
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcContractAddendum", Schema = "public")]
    public class PrcContractAddendum : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ContractId { get; set; }

        public PrcContract? Contract { get; set; }

        /// <summary>ADD-…, saat pengajuan pertama.</summary>
        [MaxLength(20)]
        public string? AddendumNumber { get; set; }

        public bool ChangesValue { get; set; }

        public bool ChangesTime { get; set; }

        public bool ChangesScope { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;

        /// <summary>Wajib bila mengubah waktu.</summary>
        public DateOnly? NewEndDate { get; set; }

        /// <summary>SENSITIF. = Σ kuantitas baru × harga baru.</summary>
        public decimal ProposedValue { get; set; }

        /// <summary>SENSITIF (nilai tahap). Tahap usulan beserta barangnya.</summary>
        [Required]
        public string ProposedStagesJson { get; set; } = "[]";

        /// <summary>SENSITIF. Termin usulan; Σ = nilai usulan.</summary>
        [Required]
        public string ProposedTermsJson { get; set; } = "[]";

        /// <summary>Dihitung saat diajukan (PBJ-DEC-116).</summary>
        public bool IsOverBudget { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = ProcurementStatuses.ContractAddendum.Draft;

        public Guid? WorkflowInstanceId { get; set; }

        public int SubmissionCount { get; set; }

        public DateTimeOffset? SubmittedAt { get; set; }

        public DateTimeOffset? ApprovedAt { get; set; }

        public Guid RowVersion { get; set; } = Guid.NewGuid();

        public List<PrcContractAddendumItem> Items { get; set; } = new();
    }
}

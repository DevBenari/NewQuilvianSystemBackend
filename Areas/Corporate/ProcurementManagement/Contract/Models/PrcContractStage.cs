using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Tahap kirim atau tahap pekerjaan kontrak (PBJ-DEC-119, 129). Status tahap dan keterlambatan dihitung, tidak disimpan. Contoh: tahap 1 dijanjikan 10 Mei 2027.
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcContractStage", Schema = "public")]
    public class PrcContractStage : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ContractId { get; set; }

        public PrcContract? Contract { get; set; }

        public int StageNo { get; set; }

        public DateOnly PromisedDate { get; set; }

        /// <summary>Wajib untuk jasa.</summary>
        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>SENSITIF. Wajib untuk jasa.</summary>
        public decimal? StageValue { get; set; }

        /// <summary>0–100; jasa saja (PBJ-DEC-136).</summary>
        public decimal? ProgressPercent { get; set; }

        public DateTimeOffset? ProgressUpdatedAt { get; set; }

        public List<PrcContractStageItem> Items { get; set; } = new();
    }
}

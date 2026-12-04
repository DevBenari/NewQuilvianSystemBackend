using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Models;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Pemeriksaan kiriman barang (dengan nomor GR BLM) atau tahap jasa (PBJ-DEC-113, 122, 129, 134). Pemeriksa bukan pencatat kontrak. Nomor GR unik per paket di antara pemeriksaan berlaku.
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcInspection", Schema = "public")]
    public class PrcInspection : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>PMR-…</summary>
        [Required]
        [MaxLength(20)]
        public string InspectionNumber { get; set; } = string.Empty;

        public Guid ContractId { get; set; }

        public PrcContract? Contract { get; set; }

        /// <summary>Salinan dari kontrak untuk keunikan nomor GR.</summary>
        public Guid PackageId { get; set; }

        public PrcPackage? Package { get; set; }

        /// <summary>Wajib untuk jasa.</summary>
        public Guid? StageId { get; set; }

        public PrcContractStage? Stage { get; set; }

        /// <summary><c>GOODS</c>/<c>SERVICE</c>.</summary>
        [Required]
        [MaxLength(20)]
        public string InspectionType { get; set; } = string.Empty;

        /// <summary>Wajib untuk barang; tanpa FK ke Finance.</summary>
        [MaxLength(50)]
        public string? GoodsReceiptNumber { get; set; }

        /// <summary>Wajib untuk jasa.</summary>
        [MaxLength(30)]
        public string? ServiceResult { get; set; }

        public DateOnly InspectedAt { get; set; }

        public Guid InspectorUserId { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = ProcurementStatuses.Inspection.Recorded;

        [MaxLength(500)]
        public string? CancelReason { get; set; }

        public Guid RowVersion { get; set; } = Guid.NewGuid();

        public List<PrcInspectionItem> Items { get; set; } = new();
    }
}

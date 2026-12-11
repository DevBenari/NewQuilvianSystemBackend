using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Ketidaksesuaian (NCR) Kritis atau Minor dari pemeriksaan beserta tindak lanjutnya (PBJ-DEC-044, 120, 134). NCR kritis terbuka menahan penyelesaian kontrak kecuali pengecualian disetujui.
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcNonConformance", Schema = "public")]
    public class PrcNonConformance : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>NCR-…</summary>
        [Required]
        [MaxLength(20)]
        public string NcrNumber { get; set; } = string.Empty;

        public Guid ContractId { get; set; }

        public PrcContract? Contract { get; set; }

        public Guid InspectionId { get; set; }

        public PrcInspection? Inspection { get; set; }

        /// <summary>Barang yang bermasalah (barang).</summary>
        public Guid? ContractItemId { get; set; }

        public PrcContractItem? ContractItem { get; set; }

        /// <summary><c>CRITICAL</c>/<c>MINOR</c>.</summary>
        [Required]
        [MaxLength(20)]
        public string Severity { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        public decimal? Quantity { get; set; }

        /// <summary><c>RETURN_REPLACE</c>/<c>REPAIR</c>/<c>ACCEPT_WITH_NOTE</c>.</summary>
        [Required]
        [MaxLength(30)]
        public string FollowUpType { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = ProcurementStatuses.NonConformance.Open;

        /// <summary>Wajib saat ditutup.</summary>
        [MaxLength(1000)]
        public string? ClosingNote { get; set; }

        public DateTimeOffset? ClosedAt { get; set; }

        public Guid? ClosedByUserId { get; set; }

        public Guid RowVersion { get; set; } = Guid.NewGuid();
    }
}

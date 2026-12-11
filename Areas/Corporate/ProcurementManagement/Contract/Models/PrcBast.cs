using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Berita acara serah terima untuk bagian yang diterima pada satu pemeriksaan (PBJ-DEC-122, 134, 135). Urutan per kontrak tidak dipakai ulang. Contoh: BAST-000004, urutan 1, 8 kursi roda.
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcBast", Schema = "public")]
    public class PrcBast : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid InspectionId { get; set; }

        public PrcInspection? Inspection { get; set; }

        public Guid ContractId { get; set; }

        public PrcContract? Contract { get; set; }

        /// <summary>BAST-…</summary>
        [Required]
        [MaxLength(20)]
        public string BastNumber { get; set; } = string.Empty;

        public int BastSequence { get; set; }

        public DateOnly BastDate { get; set; }

        /// <summary>Penerima dari unit pemakai.</summary>
        [Required]
        [MaxLength(150)]
        public string ReceiverName { get; set; } = string.Empty;

        /// <summary>Salah satu unit kontrak; tanpa FK fisik.</summary>
        public Guid ReceiverDepartmentId { get; set; }

        [Required]
        [MaxLength(150)]
        public string ProcurementOfficerName { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = ProcurementStatuses.Inspection.Recorded;
    }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Hasil pemeriksaan satu barang: dikirim = diterima + ditolak.
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcInspectionItem", Schema = "public")]
    public class PrcInspectionItem : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid InspectionId { get; set; }

        public PrcInspection? Inspection { get; set; }

        public Guid ContractItemId { get; set; }

        public PrcContractItem? ContractItem { get; set; }

        public decimal ReceivedQuantity { get; set; }

        public decimal AcceptedQuantity { get; set; }

        public decimal RejectedQuantity { get; set; }
    }
}

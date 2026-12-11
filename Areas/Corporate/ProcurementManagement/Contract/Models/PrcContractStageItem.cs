using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Barang dan kuantitas yang dijanjikan pada satu tahap kirim.
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcContractStageItem", Schema = "public")]
    public class PrcContractStageItem : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid StageId { get; set; }

        public PrcContractStage? Stage { get; set; }

        public Guid ContractItemId { get; set; }

        public PrcContractItem? ContractItem { get; set; }

        public decimal Quantity { get; set; }
    }
}

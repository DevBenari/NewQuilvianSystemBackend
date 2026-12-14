using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Kuantitas dan harga baru satu barang kontrak pada addendum (PBJ-DEC-133).
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcContractAddendumItem", Schema = "public")]
    public class PrcContractAddendumItem : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid AddendumId { get; set; }

        public PrcContractAddendum? Addendum { get; set; }

        public Guid ContractItemId { get; set; }

        public PrcContractItem? ContractItem { get; set; }

        /// <summary>Tidak di bawah kuantitas yang sudah ber-BAST (PBJ-VAL-170).</summary>
        public decimal NewQuantity { get; set; }

        /// <summary>SENSITIF.</summary>
        public decimal NewUnitPrice { get; set; }
    }
}

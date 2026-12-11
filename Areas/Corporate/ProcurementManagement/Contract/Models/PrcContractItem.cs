using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Models;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Barang kontrak, salinan barang paket dengan harga akhir penawaran terpilih. Contoh: 15 kursi roda × Rp 2.750.000.
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcContractItem", Schema = "public")]
    public class PrcContractItem : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ContractId { get; set; }

        public PrcContract? Contract { get; set; }

        public Guid PackageItemId { get; set; }

        public PrcPackageItem? PackageItem { get; set; }

        public Guid ItemId { get; set; }

        public MstProcurementItem? Item { get; set; }

        [MaxLength(2000)]
        public string? Specification { get; set; }

        public decimal OriginalQuantity { get; set; }

        /// <summary>Sesudah addendum; tidak boleh di bawah kuantitas yang sudah ber-BAST.</summary>
        public decimal CurrentQuantity { get; set; }

        /// <summary>SENSITIF. Termasuk PPN.</summary>
        public decimal UnitPrice { get; set; }

        /// <summary>SENSITIF. Awal = nilai baris penawaran; sesudah addendum = round(kuantitas × harga, 2).</summary>
        public decimal CurrentAmount { get; set; }
    }
}

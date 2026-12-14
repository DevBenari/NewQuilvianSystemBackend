using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Models
{
    /// <summary>
    /// Unit sumber kontrak (salinan unit baris PR paket) untuk cakupan data. Contoh: IGD dan Rawat Inap.
    /// </summary>
    /// <remarks>BE-PBJ-KP-003; kamus data <c>kontrak-pelaksanaan</c> bagian 3–4.</remarks>
    [Table("PrcContractUnit", Schema = "public")]
    public class PrcContractUnit : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid ContractId { get; set; }

        public PrcContract? Contract { get; set; }

        /// <summary>Tanpa FK fisik (pola cakupan unit Pengadaan).</summary>
        public Guid DepartmentId { get; set; }
    }
}

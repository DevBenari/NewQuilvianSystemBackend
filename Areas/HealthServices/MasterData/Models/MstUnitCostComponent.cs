using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Child mapping Tindakan/Pelayanan ke Unit Cost: satu baris = satu komponen Unit Cost milik satu
    /// Tarif UC (<see cref="MstUnitCostTariff"/>), lengkap dengan tarif komponennya dan statusnya.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Satu Tarif UC dapat memiliki lebih dari satu komponen. Nama komponen unik di dalam satu Tarif UC (bukan lagi
    /// unik global), karena komponen yang sama, misalnya "Jasa Dokter", dipakai di banyak Tarif UC.
    /// </para>
    /// <para>
    /// <see cref="IsActive"/> = nonaktif membuat tarif komponen ini tidak ikut dijumlahkan ke
    /// <see cref="MstUnitCostTariff.UnitCostAmount"/>; backend menghitung ulang tarif parent dalam transaksi yang
    /// sama. Komponen satuan tidak dihapus dari form ubah (yang tidak berlaku dinonaktifkan); komponen hanya ikut
    /// terhapus-lunak bersama Tarif UC induknya (<c>IsDelete</c>).
    /// </para>
    /// <para>
    /// Berbeda dari <c>AstUnitCostCenter</c> (pusat biaya unit di modul Aset). Kolom audit Create*/Update* diwarisi
    /// dari <see cref="IdentityModel"/>.
    /// </para>
    /// </remarks>
    [Table("MstUnitCostComponent", Schema = "public")]
    public class MstUnitCostComponent : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Tarif UC (parent) pemilik komponen ini.</summary>
        public Guid UnitCostTariffId { get; set; }

        /// <summary>Komponen Unit Cost (nama komponen).</summary>
        [Required, MaxLength(150)]
        public string UnitCostComponentName { get; set; } = string.Empty;

        /// <summary>Tarif Komponen Unit Cost (rupiah, dua desimal, tidak negatif).</summary>
        [Column(TypeName = "numeric(18,2)")]
        public decimal UnitCostComponentRate { get; set; }

        public bool IsActive { get; set; } = true;

        public MstUnitCostTariff? UnitCostTariff { get; set; }
    }
}

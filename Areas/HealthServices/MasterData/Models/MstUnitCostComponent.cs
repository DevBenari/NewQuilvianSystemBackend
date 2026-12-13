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
    /// sama. Pada form ubah, komponen dapat dihapus-lunak lewat <c>IsDeleted</c> (tarif parent dihitung ulang tanpa komponen
    /// itu); komponen juga ikut terhapus-lunak bersama Tarif UC induknya (<c>IsDelete</c>).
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

        /// <summary>
        /// Kode Komponen UC (format <c>UCC-RSMMC-00001</c>). Diterbitkan sistem lewat <c>NumberSeriesAllocator</c>, tidak
        /// pernah dari klien, tidak pernah berubah, dan tidak pernah dipakai ulang walau komponennya dihapus-lunak.
        /// </summary>
        [Required, MaxLength(50)]
        public string UnitCostComponentCode { get; set; } = string.Empty;

        /// <summary>Tarif UC (parent) pemilik komponen ini.</summary>
        public Guid UnitCostTariffId { get; set; }

        /// <summary>Komponen Unit Cost (nama komponen).</summary>
        [Required, MaxLength(150)]
        public string UnitCostComponentName { get; set; } = string.Empty;

        /// <summary>Deskripsi komponen (opsional, paling banyak 500 karakter).</summary>
        [MaxLength(500)]
        public string? Description { get; set; }

        /// <summary>Tarif Komponen Unit Cost (rupiah, dua desimal, tidak negatif).</summary>
        [Column(TypeName = "numeric(18,2)")]
        public decimal UnitCostComponentRate { get; set; }

        public bool IsActive { get; set; } = true;

        public MstUnitCostTariff? UnitCostTariff { get; set; }
    }
}

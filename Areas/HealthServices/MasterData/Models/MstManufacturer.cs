using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Perusahaan yang memproduksi obat, misalnya PT Kalbe Farma Tbk.
    ///
    /// Berbeda dengan Supplier (MstDrugSupplier): supplier memasok barang ke rumah sakit, produsen
    /// membuatnya. Satu produsen dapat dipasok banyak supplier dan sebaliknya, sehingga kedua master
    /// sengaja terpisah dan master ini tidak menyentuh MstDrugSupplier.
    /// </summary>
    [Table("MstManufacturer", Schema = "public")]
    public class MstManufacturer : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string ManufacturerCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string ManufacturerName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}

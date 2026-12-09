using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Kategori barang medis, contoh: BMHP, alat injeksi, alat infus, APD. Tabel sendiri, terpisah
    /// dari MstDrugCategory yang khusus obat (2026-12-04).
    /// </summary>
    [Table("MstMedicalItemCategory", Schema = "public")]
    public class MstMedicalItemCategory : IdentityModel, ILogisticItemCategory
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string CategoryCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string CategoryName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }

    /// <summary>Kategori barang umum, contoh: alat kantor, kebersihan, rumah tangga (2026-12-04).</summary>
    [Table("MstGeneralItemCategory", Schema = "public")]
    public class MstGeneralItemCategory : IdentityModel, ILogisticItemCategory
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string CategoryCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string CategoryName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

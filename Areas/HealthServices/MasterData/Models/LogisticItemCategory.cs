using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Kolom bersama kategori barang bukan obat. Bukan entity: kategori barang medis dan kategori
    /// barang umum masing-masing punya tabel sendiri (permintaan 2026-12-04), terpisah dari
    /// MstDrugCategory yang khusus obat.
    /// </summary>
    public abstract class LogisticItemCategoryBase : IdentityModel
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

    /// <summary>Kategori barang medis, contoh: BMHP, alat injeksi, alat infus, APD.</summary>
    [Table("MstMedicalItemCategory", Schema = "public")]
    public class MstMedicalItemCategory : LogisticItemCategoryBase
    {
    }

    /// <summary>Kategori barang umum, contoh: alat kantor, kebersihan, rumah tangga.</summary>
    [Table("MstGeneralItemCategory", Schema = "public")]
    public class MstGeneralItemCategory : LogisticItemCategoryBase
    {
    }
}

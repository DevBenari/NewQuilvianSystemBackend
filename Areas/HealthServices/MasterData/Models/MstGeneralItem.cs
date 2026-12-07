using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Barang umum non-medis (ATK, kebersihan, linen, rumah tangga, cetakan). Tabel terpisah dari
    /// MstDrug (permintaan analis 2026-12-04). Tahap 1 hanya master; alur stok menyusul.
    /// </summary>
    [Table("MstGeneralItem", Schema = "public")]
    public class MstGeneralItem : IdentityModel, ILogisticItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Kategori dari master MstGeneralItemCategory.</summary>
        public Guid ItemCategoryId { get; set; }

        [Required]
        [MaxLength(50)]
        public string ItemCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string ItemName { get; set; } = string.Empty;

        public Guid BaseUnitMeasurementId { get; set; }

        [MaxLength(200)]
        public string? BrandName { get; set; }

        public Guid? ManufacturerId { get; set; }

        [MaxLength(500)]
        public string? ItemSpecification { get; set; }

        [MaxLength(100)]
        public string? ItemSize { get; set; }

        /// <summary>Ya: tanggal kedaluwarsa dicatat per stok saat penerimaan.</summary>
        public bool IsExpiryDateTracked { get; set; }

        [MaxLength(2000)]
        public string? StorageInstruction { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public MstGeneralItemCategory? ItemCategory { get; set; }
        public MstMeasurement? BaseUnitMeasurement { get; set; }
        public MstManufacturer? Manufacturer { get; set; }

        [NotMapped]
        public string? ItemCategoryName => ItemCategory?.CategoryName;
    }
}

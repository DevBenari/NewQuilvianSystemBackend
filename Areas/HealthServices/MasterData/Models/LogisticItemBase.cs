using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Kolom bersama barang persediaan bukan obat. Bukan entity: masing-masing turunan punya tabel
    /// sendiri (MstMedicalItem, MstGeneralItem) sesuai permintaan analis 2026-12-04 agar data obat,
    /// barang medis, dan barang umum tidak bercampur dalam satu tabel.
    /// </summary>
    public abstract class LogisticItemBase : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Kategori dari master kategori jenis barang ini (MstMedicalItemCategory / MstGeneralItemCategory).</summary>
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

        /// <summary>Nama kategori dari navigasi turunan; diisi saat kategori ikut dimuat.</summary>
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public abstract string? ItemCategoryName { get; }
        public MstMeasurement? BaseUnitMeasurement { get; set; }
        public MstManufacturer? Manufacturer { get; set; }
    }
}

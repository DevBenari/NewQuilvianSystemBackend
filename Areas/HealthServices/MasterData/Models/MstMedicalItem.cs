using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Barang medis selain obat (BMHP, alat kesehatan, APD). Tabel terpisah dari MstDrug
    /// (permintaan analis 2026-12-04). Tahap 1 hanya master; alur stok menyusul.
    /// </summary>
    [Table("MstMedicalItem", Schema = "public")]
    public class MstMedicalItem : IdentityModel, ILogisticItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Kategori dari master MstMedicalItemCategory.</summary>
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

        /// <summary>Nomor izin edar alat kesehatan (AKL/AKD/PKRT) bila ada.</summary>
        [MaxLength(100)]
        public string? DistributionPermitNumber { get; set; }

        /// <summary>STERILE / NON_STERILE.</summary>
        [MaxLength(30)]
        public string? SterilityStatus { get; set; }

        /// <summary>SINGLE_USE / REUSABLE.</summary>
        [MaxLength(30)]
        public string? ReuseType { get; set; }

        /// <summary>Hanya untuk REUSABLE.</summary>
        public int? MaxUsageCount { get; set; }

        /// <summary>Ya: nomor batch wajib dicatat per stok saat penerimaan.</summary>
        public bool IsBatchTracked { get; set; }

        /// <summary>Ya: tanggal kedaluwarsa dicatat per stok saat penerimaan.</summary>
        public bool IsExpiryDateTracked { get; set; }

        [MaxLength(2000)]
        public string? StorageInstruction { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public MstMedicalItemCategory? ItemCategory { get; set; }
        public MstMeasurement? BaseUnitMeasurement { get; set; }
        public MstManufacturer? Manufacturer { get; set; }

        [NotMapped]
        public string? ItemCategoryName => ItemCategory?.CategoryName;
    }
}

using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>Satu barang medis atau barang umum. Kolom khusus medis bernilai null untuk barang umum.</summary>
    public class LogisticItemResponse
    {
        public Guid Id { get; set; }
        public string ItemType { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public Guid ItemCategoryId { get; set; }
        public string? ItemCategoryName { get; set; }
        public Guid BaseUnitMeasurementId { get; set; }
        public string? BaseUnitMeasurementName { get; set; }
        public string? BrandName { get; set; }
        public Guid? ManufacturerId { get; set; }
        public string? ManufacturerName { get; set; }
        public string? ItemSpecification { get; set; }
        public string? ItemSize { get; set; }
        public string? DistributionPermitNumber { get; set; }
        public string? SterilityStatus { get; set; }
        public string? ReuseType { get; set; }
        public int? MaxUsageCount { get; set; }
        public bool IsBatchTracked { get; set; }
        public bool IsExpiryDateTracked { get; set; }
        public string? StorageInstruction { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

    public class LogisticItemOptionResponse
    {
        public Guid Id { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public Guid BaseUnitMeasurementId { get; set; }
        public string? BaseUnitMeasurementName { get; set; }
        public bool RequiresBatchNumber { get; set; }
        public bool RequiresExpiryDate { get; set; }
    }

    public class LogisticItemSummaryResponse
    {
        public int Total { get; set; }
        public int Active { get; set; }
        public int Inactive { get; set; }
    }

    /// <summary>Tambah/ubah barang medis atau umum. Kode diterbitkan sistem.</summary>
    public class SaveLogisticItemRequest
    {
        [Required(ErrorMessage = "Nama barang wajib diisi.")]
        [MaxLength(200, ErrorMessage = "Nama barang terlalu panjang. Batasnya 200 karakter.")]
        public string ItemName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kategori barang wajib dipilih.")]
        public Guid ItemCategoryId { get; set; }

        [Required(ErrorMessage = "Satuan dasar wajib dipilih.")]
        public Guid BaseUnitMeasurementId { get; set; }

        [MaxLength(200)] public string? BrandName { get; set; }
        public Guid? ManufacturerId { get; set; }
        [MaxLength(500)] public string? ItemSpecification { get; set; }
        [MaxLength(100)] public string? ItemSize { get; set; }
        [MaxLength(100)] public string? DistributionPermitNumber { get; set; }
        [MaxLength(30)] public string? SterilityStatus { get; set; }
        [MaxLength(30)] public string? ReuseType { get; set; }
        public int? MaxUsageCount { get; set; }
        public bool IsBatchTracked { get; set; }
        public bool IsExpiryDateTracked { get; set; }
        [MaxLength(2000)] public string? StorageInstruction { get; set; }
        [MaxLength(500)] public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateLogisticItemStatusRequest
    {
        public bool IsActive { get; set; }
    }
}

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    public class LogisticItemCategoryResponse
    {
        public Guid Id { get; set; }
        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

    public class LogisticItemCategoryOptionResponse
    {
        public Guid Id { get; set; }
        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
    }

    public class SaveLogisticItemCategoryRequest
    {
        [Required(ErrorMessage = "Kode kategori wajib diisi.")]
        [MaxLength(50, ErrorMessage = "Kode kategori terlalu panjang. Batasnya 50 karakter.")]
        public string CategoryCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama kategori wajib diisi.")]
        [MaxLength(150, ErrorMessage = "Nama kategori terlalu panjang. Batasnya 150 karakter.")]
        public string CategoryName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

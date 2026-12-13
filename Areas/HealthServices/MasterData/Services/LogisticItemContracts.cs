using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Isian bersama barang persediaan bukan obat (MstMedicalItem, MstGeneralItem). Setiap entitas
    /// tetap mewarisi IdentityModel langsung (QBE-ENT-001); antarmuka ini hanya agar satu layanan
    /// generik dapat melayani keduanya.
    /// </summary>
    public interface ILogisticItem
    {
        DateTime CreateDateTime { get; set; }
        Guid CreateBy { get; set; }
        DateTime? UpdateDateTime { get; set; }
        Guid UpdateBy { get; set; }
        bool IsDelete { get; set; }
        bool IsCancel { get; set; }
        Guid Id { get; set; }
        Guid ItemCategoryId { get; set; }
        string ItemCode { get; set; }
        string ItemName { get; set; }
        Guid BaseUnitMeasurementId { get; set; }
        string? BrandName { get; set; }
        Guid? ManufacturerId { get; set; }
        string? ItemSpecification { get; set; }
        string? ItemSize { get; set; }
        bool IsExpiryDateTracked { get; set; }
        string? StorageInstruction { get; set; }
        string? Description { get; set; }
        bool IsActive { get; set; }
        string? ItemCategoryName { get; }
        MstMeasurement? BaseUnitMeasurement { get; set; }
        MstManufacturer? Manufacturer { get; set; }
    }

    /// <summary>Isian bersama kategori barang medis dan kategori barang umum.</summary>
    public interface ILogisticItemCategory
    {
        DateTime CreateDateTime { get; set; }
        Guid CreateBy { get; set; }
        DateTime? UpdateDateTime { get; set; }
        Guid UpdateBy { get; set; }
        bool IsDelete { get; set; }
        bool IsCancel { get; set; }
        Guid Id { get; set; }
        string CategoryCode { get; set; }
        string CategoryName { get; set; }
        string? Description { get; set; }
        bool IsActive { get; set; }
    }
}

using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Barang umum non-medis (ATK, kebersihan, linen, rumah tangga, cetakan). Tabel terpisah dari
    /// MstDrug (permintaan analis 2026-12-04). Tahap 1 hanya master; alur stok menyusul.
    /// </summary>
    [Table("MstGeneralItem", Schema = "public")]
    public class MstGeneralItem : LogisticItemBase
    {
        public MstGeneralItemCategory? ItemCategory { get; set; }

        public override string? ItemCategoryName => ItemCategory?.CategoryName;
    }
}

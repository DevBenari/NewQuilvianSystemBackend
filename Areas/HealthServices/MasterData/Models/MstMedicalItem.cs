using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Barang medis selain obat (BMHP, alat kesehatan, APD, cairan infus non-obat). Tabel terpisah
    /// dari MstDrug (permintaan analis 2026-12-04). Tahap 1 hanya master; alur stok menyusul.
    /// </summary>
    [Table("MstMedicalItem", Schema = "public")]
    public class MstMedicalItem : LogisticItemBase
    {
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

        public MstMedicalItemCategory? ItemCategory { get; set; }

        public override string? ItemCategoryName => ItemCategory?.CategoryName;
    }
}

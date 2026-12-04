using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Tipe kategori logistik: pengelompokan teratas kategori barang persediaan.
    /// Data awal: Kategori Obat (DRUG), Kategori Medis (MEDICAL, barang/alat medis selain obat),
    /// dan Kategori Umum (GENERAL). Kategori pada MstDrugCategory merujuk ke sini lewat CategoryTypeId.
    /// </summary>
    [Table("MstCategoryType", Schema = "public")]
    public class MstCategoryType : IdentityModel
    {
        public const string DrugCode = "DRUG";
        public const string MedicalCode = "MEDICAL";
        public const string GeneralCode = "GENERAL";

        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string CategoryTypeCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string CategoryTypeName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}

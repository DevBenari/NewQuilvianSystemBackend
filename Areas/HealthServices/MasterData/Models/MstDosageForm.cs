using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Bentuk sediaan obat, misalnya Tablet (tab.) atau Kapsul (caps.).
    ///
    /// Bukan satuan: satuan ukur, satuan beli/jual, satuan kemasan, dan konversi satuan tetap di
    /// MstMeasurement dan MstDrugUnitConversion. LatinCode wajib (ketentuan analis); isinya harus
    /// berasal dari referensi farmasi yang sudah diverifikasi, dan sistem tidak mengarangnya.
    /// </summary>
    [Table("MstDosageForm", Schema = "public")]
    public class MstDosageForm : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string DosageFormCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string DosageFormName { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string LatinCode { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}

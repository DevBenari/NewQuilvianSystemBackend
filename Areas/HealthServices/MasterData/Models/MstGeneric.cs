using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Zat aktif atau bahan aktif yang terkandung dalam obat, misalnya Paracetamol atau Amoxicillin.
    ///
    /// Bukan merek dagang. Satu obat kombinasi dapat mengandung lebih dari satu zat aktif, sehingga
    /// hubungan obat ke generik TIDAK dibuat satu-ke-satu di sini; tabel penghubungnya menunggu
    /// keputusan analis (REQUIRES CONFIRMATION, laporan Master Data Farmasi bagian M).
    /// </summary>
    [Table("MstGeneric", Schema = "public")]
    public class MstGeneric : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string GenericCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string GenericName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}

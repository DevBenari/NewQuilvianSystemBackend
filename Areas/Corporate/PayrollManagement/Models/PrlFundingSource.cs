using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models
{
    /// <summary>
    /// Sumber Dana penggajian (keputusan pemilik 16 Desember 2026): daftar sederhana yang diisi pengguna dan dipasang per komponen
    /// penghasilan, hanya untuk pelaporan. Tidak mengubah hitungan gaji, pembayaran, maupun jurnal.
    /// </summary>
    [Table("PrlFundingSource", Schema = "public")]
    public class PrlFundingSource : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(50)]
        public string FundingSourceCode { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string FundingSourceName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

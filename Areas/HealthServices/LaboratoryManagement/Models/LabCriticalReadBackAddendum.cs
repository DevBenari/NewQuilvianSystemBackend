using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Catatan tambahan atas laporan baca ulang. Laporan aslinya tidak pernah diubah; kesalahan
    /// dicatat di sini beserta alasannya.
    /// </summary>
    [Table("LabCriticalReadBackAddendum", Schema = "public")]
    public class LabCriticalReadBackAddendum : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid ReadBackReportId { get; set; }

        /// <summary>Isi catatan. <b>Sensitif</b>.</summary>
        [Required]
        [MaxLength(1000)]
        public string Content { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        [Required]
        public Guid ActorUserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string ActorNameSnapshot { get; set; } = string.Empty;

        public DateTime RecordedAt { get; set; }

        public LabCriticalReadBackReport? ReadBackReport { get; set; }
    }
}

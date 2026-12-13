using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Salinan satu tingkat setelan batas waktu pada saat kejadian dibuka. Disalin, bukan dirujuk,
    /// supaya perubahan setelan sesudahnya tidak menggeser batas waktu kejadian yang sedang berjalan.
    /// </summary>
    [Table("LabCriticalEventLevel", Schema = "public")]
    public class LabCriticalEventLevel : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LabCriticalEventId { get; set; }

        /// <summary>1..5; unik per kejadian.</summary>
        public int LevelNumber { get; set; }

        /// <summary>Menit dari tingkat sebelumnya (1..1440).</summary>
        public int DelayMinutes { get; set; }

        /// <summary><c>OpenedAt</c> + jumlah menit tingkat 1..n.</summary>
        public DateTime DueAt { get; set; }

        /// <summary>Penerima setelan dalam JSON: <c>[{kind, departmentId, positionId, userId, name}]</c>.</summary>
        [Required]
        public string RecipientsSnapshot { get; set; } = "[]";

        public LabCriticalEvent? LabCriticalEvent { get; set; }
    }
}

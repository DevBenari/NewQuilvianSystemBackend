using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>Satu tingkat pada satu versi setelan batas waktu kritis.</summary>
    [Table("LabCriticalSlaLevel", Schema = "public")]
    public class LabCriticalSlaLevel : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid SlaVersionId { get; set; }

        /// <summary>1..5; unik per versi.</summary>
        public int LevelNumber { get; set; }

        /// <summary>Menit dari tingkat sebelumnya (1..1440).</summary>
        public int DelayMinutes { get; set; }

        public LabCriticalSlaVersion? SlaVersion { get; set; }

        public ICollection<LabCriticalSlaRecipient> Recipients { get; set; } = new List<LabCriticalSlaRecipient>();
    }
}

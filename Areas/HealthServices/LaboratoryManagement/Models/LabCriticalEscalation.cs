using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Fakta bahwa satu tingkat eskalasi telah dijalankan — paling banyak sekali per tingkat per
    /// kejadian (<c>INV-94</c>).
    /// </summary>
    [Table("LabCriticalEscalation", Schema = "public")]
    public class LabCriticalEscalation : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LabCriticalEventId { get; set; }

        public int LevelNumber { get; set; }

        /// <summary>Disalin dari tingkat kejadian.</summary>
        public DateTime DueAt { get; set; }

        public DateTime RecordedAt { get; set; }

        /// <summary>Penerima yang terurai saat itu, JSON <c>[{userId, name}]</c>.</summary>
        [Required]
        public string RecipientsResolvedSnapshot { get; set; } = "[]";

        /// <summary>0 = jabatan tanpa pemegang.</summary>
        public int RecipientCount { get; set; }

        public LabCriticalEvent? LabCriticalEvent { get; set; }
    }
}

using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Satu penerima pada satu tingkat setelan: pemegang jabatan (departemen + jabatan) atau satu
    /// pengguna. Rujukan departemen, jabatan, dan pengguna sengaja tanpa FK lintas modul; namanya
    /// disalin supaya setelan tetap terbaca walau master berubah.
    /// </summary>
    [Table("LabCriticalSlaRecipient", Schema = "public")]
    public class LabCriticalSlaRecipient : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid SlaLevelId { get; set; }

        public LabCriticalSlaRecipientKind RecipientKind { get; set; }

        /// <summary>Wajib bila <see cref="RecipientKind"/> = <c>Position</c>.</summary>
        public Guid? DepartmentId { get; set; }

        /// <summary>Wajib bila <see cref="RecipientKind"/> = <c>Position</c>.</summary>
        public Guid? PositionId { get; set; }

        /// <summary>Wajib bila <see cref="RecipientKind"/> = <c>User</c>.</summary>
        public Guid? UserId { get; set; }

        [Required]
        [MaxLength(200)]
        public string NameSnapshot { get; set; } = string.Empty;

        public LabCriticalSlaLevel? SlaLevel { get; set; }
    }
}

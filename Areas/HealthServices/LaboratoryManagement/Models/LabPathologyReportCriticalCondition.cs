using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models
{
    /// <summary>
    /// Kondisi kritis yang dipilih patolog pada satu laporan PA. Merujuk <b>baris versi</b> yang
    /// berlaku saat disimpan, bukan kodenya, sehingga penggantian daftar kondisi sesudahnya tidak
    /// mengubah arti laporan lama.
    /// </summary>
    [Table("LabPathologyReportCriticalCondition", Schema = "public")]
    public class LabPathologyReportCriticalCondition : IdentityModel
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LabPathologyReportId { get; set; }

        [Required]
        public Guid LabPathologyCriticalConditionId { get; set; }

        public LabPathologyReport? LabPathologyReport { get; set; }

        public LabPathologyCriticalCondition? LabPathologyCriticalCondition { get; set; }
    }
}

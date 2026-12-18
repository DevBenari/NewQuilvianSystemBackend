using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Models
{
    [Table("MstWorkflowCategory", Schema = "public")]
    public class MstWorkflowCategory : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string CategoryCode { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string CategoryName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string ModuleCode { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public bool IsSystemDefined { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models
{
    [Table("AccCostAllocationRule", Schema = "public")]
    public class AccCostAllocationRule : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LegalEntityId { get; set; }

        [Required]
        public Guid SourceCostCenterId { get; set; }

        [Required]
        [MaxLength(50)]
        public string BasisUnitName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public MstLegalEntity? LegalEntity { get; set; }

        public MstCostCenter? SourceCostCenter { get; set; }

        public ICollection<AccCostAllocationRuleTarget> Targets { get; set; } = new List<AccCostAllocationRuleTarget>();
    }
}

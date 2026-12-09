using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models
{
    [Table("AccCostAllocationRuleTarget", Schema = "public")]
    public class AccCostAllocationRuleTarget : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid RuleId { get; set; }

        [Required]
        public Guid TargetCostCenterId { get; set; }

        public decimal BasisValue { get; set; }

        public AccCostAllocationRule? Rule { get; set; }

        public MstCostCenter? TargetCostCenter { get; set; }
    }
}

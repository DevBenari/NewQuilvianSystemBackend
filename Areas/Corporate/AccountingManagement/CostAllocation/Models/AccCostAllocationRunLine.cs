using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models
{
    [Table("AccCostAllocationRunLine", Schema = "public")]
    public class AccCostAllocationRunLine : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid RunId { get; set; }

        [Required]
        public Guid RuleId { get; set; }

        [Required]
        public Guid SourceCostCenterId { get; set; }

        [Required]
        [MaxLength(50)]
        public string BasisUnitName { get; set; } = string.Empty;

        public decimal PoolAmount { get; set; }

        public decimal TotalBasisValue { get; set; }

        [Required]
        public Guid TargetCostCenterId { get; set; }

        public decimal BasisValue { get; set; }

        public decimal Proportion { get; set; }

        public decimal Amount { get; set; }

        public int LineOrder { get; set; }

        public AccCostAllocationRun? Run { get; set; }

        public AccCostAllocationRule? Rule { get; set; }

        public MstCostCenter? SourceCostCenter { get; set; }

        public MstCostCenter? TargetCostCenter { get; set; }
    }
}

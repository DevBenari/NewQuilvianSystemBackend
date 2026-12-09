using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models
{
    [Table("AccCostAllocationSetting", Schema = "public")]
    public class AccCostAllocationSetting : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LegalEntityId { get; set; }

        [Required]
        public Guid AllocationOutAccountId { get; set; }

        [Required]
        public Guid AllocationInAccountId { get; set; }

        public MstLegalEntity? LegalEntity { get; set; }

        public AccChartOfAccount? AllocationOutAccount { get; set; }

        public AccChartOfAccount? AllocationInAccount { get; set; }
    }
}

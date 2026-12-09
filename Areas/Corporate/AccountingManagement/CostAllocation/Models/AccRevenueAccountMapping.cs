using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models
{
    [Table("AccRevenueAccountMapping", Schema = "public")]
    public class AccRevenueAccountMapping : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LegalEntityId { get; set; }

        [Required]
        public Guid AccountId { get; set; }

        [Required]
        public Guid CostCenterId { get; set; }

        public MstLegalEntity? LegalEntity { get; set; }

        public AccChartOfAccount? Account { get; set; }

        public MstCostCenter? CostCenter { get; set; }
    }
}

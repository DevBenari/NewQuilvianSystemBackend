using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models
{
    [Table("AccBudgetLine", Schema = "public")]
    public class AccBudgetLine : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid BudgetId { get; set; }

        [Required]
        public Guid AccountId { get; set; }

        public Guid? CostCenterId { get; set; }

        public decimal Amount01 { get; set; }

        public decimal Amount02 { get; set; }

        public decimal Amount03 { get; set; }

        public decimal Amount04 { get; set; }

        public decimal Amount05 { get; set; }

        public decimal Amount06 { get; set; }

        public decimal Amount07 { get; set; }

        public decimal Amount08 { get; set; }

        public decimal Amount09 { get; set; }

        public decimal Amount10 { get; set; }

        public decimal Amount11 { get; set; }

        public decimal Amount12 { get; set; }

        public AccBudget? Budget { get; set; }

        public AccChartOfAccount? Account { get; set; }

        public MstCostCenter? CostCenter { get; set; }
    }
}

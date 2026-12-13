using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models
{
    [Table("AccBudgetApprovalRound", Schema = "public")]
    public class AccBudgetApprovalRound : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid BudgetId { get; set; }

        public int RoundNumber { get; set; }

        public int RequiredApprovalLevels { get; set; }

        [Required]
        public Guid SubmittedBy { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public AccBudget? Budget { get; set; }
    }
}

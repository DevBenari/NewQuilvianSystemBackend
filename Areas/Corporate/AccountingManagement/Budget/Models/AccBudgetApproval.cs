using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models
{
    [Table("AccBudgetApproval", Schema = "public")]
    public class AccBudgetApproval : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid BudgetId { get; set; }

        public BudgetApprovalAction ApprovalAction { get; set; }

        [Required]
        public Guid ActionBy { get; set; }

        public DateTime ActionAt { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string? Reason { get; set; }

        public int ApprovalRound { get; set; }

        public int? ApprovalLevel { get; set; }

        public AccBudget? Budget { get; set; }
    }
}

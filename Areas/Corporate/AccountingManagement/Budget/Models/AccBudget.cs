using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models
{
    [Table("AccBudget", Schema = "public")]
    public class AccBudget : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LegalEntityId { get; set; }

        public int FiscalYear { get; set; }

        public int VersionNo { get; set; }

        public BudgetStatus BudgetStatus { get; set; } = BudgetStatus.Draft;

        [MaxLength(500)]
        public string? Description { get; set; }

        public Guid? SourceBudgetId { get; set; }

        public Guid? SubmittedBy { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public Guid? ApprovedBy { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public Guid? RejectedBy { get; set; }

        public DateTime? RejectedAt { get; set; }

        [MaxLength(500)]
        public string? RejectionReason { get; set; }

        public DateTime? SupersededAt { get; set; }

        public int ApprovalRound { get; set; }

        public int? CurrentApprovalLevel { get; set; }

        public MstLegalEntity? LegalEntity { get; set; }

        public AccBudget? SourceBudget { get; set; }

        public ICollection<AccBudgetLine> Lines { get; set; } = new List<AccBudgetLine>();

        public ICollection<AccBudgetApproval> Approvals { get; set; } = new List<AccBudgetApproval>();
    }
}

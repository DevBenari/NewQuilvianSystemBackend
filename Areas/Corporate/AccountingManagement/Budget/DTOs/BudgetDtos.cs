using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.DTOs
{
    public class BudgetPagedQuery
    {
        public Guid LegalEntityId { get; set; }

        public int? FiscalYear { get; set; }

        public BudgetStatus? Status { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 25;
    }

    public class CreateBudgetRequest
    {
        [Required]
        public Guid LegalEntityId { get; set; }

        [Required]
        public int? FiscalYear { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }
    }

    public class UpdateBudgetHeaderRequest
    {
        [MaxLength(500)]
        public string? Description { get; set; }
    }

    public class BudgetListResponse
    {
        public Guid Id { get; set; }

        public Guid LegalEntityId { get; set; }

        public int FiscalYear { get; set; }

        public int VersionNo { get; set; }

        public BudgetStatus BudgetStatus { get; set; }

        public string? Description { get; set; }

        public decimal TotalRevenue { get; set; }

        public decimal TotalExpense { get; set; }

        public int LineCount { get; set; }

        public string? SubmittedByName { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public string? ApprovedByName { get; set; }

        public DateTime? ApprovedAt { get; set; }
    }

    public class BudgetDetailResponse : BudgetListResponse
    {
        public Guid? SourceBudgetId { get; set; }

        public int? SourceVersionNo { get; set; }

        public string? RejectedByName { get; set; }

        public DateTime? RejectedAt { get; set; }

        public string? RejectionReason { get; set; }

        public DateTime? SupersededAt { get; set; }

        public List<int> LockedMonths { get; set; } = new();

        public List<BudgetMonthTotalResponse> MonthTotals { get; set; } = new();

        public List<BudgetLineResponse> Lines { get; set; } = new();

        public List<BudgetApprovalResponse> Approvals { get; set; } = new();

        public List<string> AvailableActions { get; set; } = new();
    }

    public class BudgetMonthTotalResponse
    {
        public int Month { get; set; }

        public decimal Revenue { get; set; }

        public decimal Expense { get; set; }

        public decimal Difference { get; set; }
    }

    public class BudgetLineResponse
    {
        public Guid Id { get; set; }

        public Guid AccountId { get; set; }

        public string AccountCode { get; set; } = string.Empty;

        public string AccountName { get; set; } = string.Empty;

        public AccountType AccountType { get; set; }

        public Guid? CostCenterId { get; set; }

        public string? CostCenterCode { get; set; }

        public string? CostCenterName { get; set; }

        public List<decimal> Amounts { get; set; } = new();

        public decimal Total { get; set; }
    }

    public class BudgetApprovalResponse
    {
        public BudgetApprovalAction ApprovalAction { get; set; }

        public string? ActionByName { get; set; }

        public DateTime ActionAt { get; set; }

        public string? Reason { get; set; }
    }

    public sealed record BudgetActorPermissions(
        bool CanCreate,
        bool CanUpdate,
        bool CanApprove,
        bool CanDelete)
    {
        public static BudgetActorPermissions Kosong { get; } = new(false, false, false, false);
    }
}

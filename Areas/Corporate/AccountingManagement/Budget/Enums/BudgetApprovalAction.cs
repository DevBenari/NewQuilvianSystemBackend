using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Enums
{
    public enum BudgetApprovalAction
    {
        [Display(Name = "Diajukan")]
        Submitted = 1,

        [Display(Name = "Ditarik")]
        Withdrawn = 2,

        [Display(Name = "Disetujui")]
        Approved = 3,

        [Display(Name = "Ditolak")]
        Rejected = 4
    }
}

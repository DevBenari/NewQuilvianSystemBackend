using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Enums
{
    public enum BudgetStatus
    {
        [Display(Name = "Draft")]
        Draft = 1,

        [Display(Name = "Diajukan")]
        Submitted = 2,

        [Display(Name = "Disetujui")]
        Approved = 3,

        [Display(Name = "Ditolak")]
        Rejected = 4,

        [Display(Name = "Digantikan")]
        Superseded = 5
    }
}

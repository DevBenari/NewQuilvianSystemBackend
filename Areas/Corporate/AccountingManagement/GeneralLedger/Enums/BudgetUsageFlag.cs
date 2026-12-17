using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums
{
    public enum BudgetUsageFlag
    {
        [Display(Name = "Melebihi anggaran")]
        OverBudget = 1,

        [Display(Name = "Tanpa anggaran")]
        NoBudget = 2
    }
}

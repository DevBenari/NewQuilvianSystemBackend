using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Enums
{
    public enum AccountGroupLockAction
    {
        [Display(Name = "Dikunci")]
        Locked = 1,

        [Display(Name = "Dibuka")]
        Unlocked = 2
    }
}

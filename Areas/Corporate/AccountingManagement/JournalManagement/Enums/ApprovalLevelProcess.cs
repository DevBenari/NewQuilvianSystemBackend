using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums
{
    public enum ApprovalLevelProcess
    {
        [Display(Name = "Anggaran")]
        Budget = 1,

        [Display(Name = "Penutupan Periode")]
        PeriodClosing = 2
    }
}

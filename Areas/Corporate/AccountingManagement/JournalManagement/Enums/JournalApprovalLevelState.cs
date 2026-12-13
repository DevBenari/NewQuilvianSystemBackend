using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums
{
    public enum JournalApprovalLevelState
    {
        [Display(Name = "Disetujui")]
        Approved = 1,

        [Display(Name = "Menunggu")]
        Waiting = 2,

        [Display(Name = "Ditolak")]
        Rejected = 3,

        [Display(Name = "Belum sampai")]
        NotReached = 4
    }
}

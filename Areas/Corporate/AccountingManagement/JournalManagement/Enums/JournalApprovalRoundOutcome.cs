using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums
{
    public enum JournalApprovalRoundOutcome
    {
        [Display(Name = "Berjalan")]
        InProgress = 1,

        [Display(Name = "Disetujui")]
        Approved = 2,

        [Display(Name = "Ditolak")]
        Rejected = 3,

        [Display(Name = "Ditarik")]
        Withdrawn = 4
    }
}

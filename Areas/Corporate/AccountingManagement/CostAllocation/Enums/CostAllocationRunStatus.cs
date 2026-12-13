using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Enums
{
    public enum CostAllocationRunStatus
    {
        [Display(Name = "Diajukan")]
        PendingApproval = 1,

        [Display(Name = "Disetujui")]
        Approved = 2,

        [Display(Name = "Berlaku")]
        Effective = 3,

        [Display(Name = "Pembalikan Diproses")]
        ReversalInProgress = 4,

        [Display(Name = "Digantikan")]
        Superseded = 5,

        [Display(Name = "Ditolak")]
        Rejected = 6,

        [Display(Name = "Dihapus")]
        Deleted = 7
    }
}

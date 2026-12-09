using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Enums
{
    public enum CostAllocationPeriodState
    {
        [Display(Name = "Belum dijalankan")]
        NotRun = 1,

        [Display(Name = "Menunggu pengesahan")]
        InProgress = 2,

        [Display(Name = "Berlaku")]
        Effective = 3,

        [Display(Name = "Usang")]
        Stale = 4,

        [Display(Name = "Pembalikan diproses")]
        ReversalInProgress = 5
    }
}

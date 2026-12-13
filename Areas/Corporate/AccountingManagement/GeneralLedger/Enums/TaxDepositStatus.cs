using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums
{
    public enum TaxDepositStatus
    {
        [Display(Name = "Belum disetor")]
        NotDeposited = 1,

        [Display(Name = "Disetor sebagian")]
        PartiallyDeposited = 2,

        [Display(Name = "Disetor")]
        Deposited = 3,

        [Display(Name = "Disetor pemotong")]
        DepositedByWithholder = 4,

        [Display(Name = "Lihat setoran PPN masa ini")]
        SeeMonthlyDeposit = 5,

        [Display(Name = "Mengikuti masa asal")]
        FollowsOriginalPeriod = 6,

        [Display(Name = "Status setor tidak tersedia")]
        Unavailable = 7
    }
}

using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums
{
    public enum AccTaxRowStatus
    {
        [Display(Name = "Aktif")]
        Active = 1,

        [Display(Name = "Dibatalkan")]
        Cancelled = 2,

        [Display(Name = "Pembalik")]
        Reversal = 3,

        [Display(Name = "Pengganti")]
        Replacement = 4
    }
}

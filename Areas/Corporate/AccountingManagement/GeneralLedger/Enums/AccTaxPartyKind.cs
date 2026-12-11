using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums
{
    public enum AccTaxPartyKind
    {
        [Display(Name = "Badan usaha")]
        Business = 1,

        [Display(Name = "Orang perorangan")]
        Person = 2,

        [Display(Name = "Tidak dapat dipastikan")]
        Unknown = 3
    }
}

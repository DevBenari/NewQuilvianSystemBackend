using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums
{
    public enum TaxReconciliationSide
    {
        [Display(Name = "Kredit akun utang")]
        LiabilityCredit = 1,

        [Display(Name = "Debit akun aset")]
        AssetDebit = 2,

        [Display(Name = "Tidak direkonsiliasi")]
        NotReconciled = 3
    }
}

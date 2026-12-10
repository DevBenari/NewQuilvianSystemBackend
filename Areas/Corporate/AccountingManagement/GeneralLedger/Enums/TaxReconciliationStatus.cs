using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums
{
    public enum TaxReconciliationStatus
    {
        [Display(Name = "Cocok")]
        Matched = 1,

        [Display(Name = "Tidak cocok")]
        Mismatched = 2,

        [Display(Name = "Sumber belum lengkap")]
        SourceIncomplete = 3,

        [Display(Name = "Tidak direkonsiliasi")]
        NotReconciled = 4
    }
}

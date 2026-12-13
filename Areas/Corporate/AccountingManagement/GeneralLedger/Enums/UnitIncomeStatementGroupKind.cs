using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums
{
    public enum UnitIncomeStatementGroupKind
    {
        [Display(Name = "Pusat Laba")]
        ProfitCenter = 1,

        [Display(Name = "Unit Penunjang")]
        SupportUnit = 2,

        [Display(Name = "Belum Diklasifikasi")]
        Unclassified = 3,

        [Display(Name = "Belum Teratribusi")]
        Unattributed = 4
    }
}

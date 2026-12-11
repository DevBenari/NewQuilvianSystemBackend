using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums
{
    public enum AccTaxDirection
    {
        [Display(Name = "Dipotong/dipungut RS")]
        WithheldByHospital = 1,

        [Display(Name = "Dipotong/dipungut pihak lain atas RS")]
        WithheldFromHospital = 2,

        [Display(Name = "Dibayar sendiri")]
        SelfPaid = 3
    }
}

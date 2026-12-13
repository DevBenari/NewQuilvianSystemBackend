using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Enums
{
    public enum CostCenterClassification
    {
        [Display(Name = "Pusat Laba")]
        ProfitCenter = 1,

        [Display(Name = "Unit Penunjang")]
        SupportUnit = 2
    }
}

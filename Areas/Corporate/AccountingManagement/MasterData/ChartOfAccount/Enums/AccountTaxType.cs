using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums
{
    public enum AccountTaxType
    {
        [Display(Name = "PPh 21")]
        Pph21 = 1,

        [Display(Name = "PPh 22")]
        Pph22 = 2,

        [Display(Name = "PPh 23")]
        Pph23 = 3,

        [Display(Name = "PPh 4(2)")]
        Pph4Ayat2 = 4,

        [Display(Name = "PPh 26")]
        Pph26 = 5,

        [Display(Name = "PPh 25/29 (Badan)")]
        Pph25Dan29 = 6,

        [Display(Name = "PPN Masukan")]
        PpnMasukan = 7,

        [Display(Name = "PPN Keluaran")]
        PpnKeluaran = 8,

        [Display(Name = "Pajak Lainnya")]
        Lainnya = 9
    }
}

using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums
{
    public enum TaxJournalLinkStatus
    {
        [Display(Name = "Bertaut")]
        Linked = 1,

        [Display(Name = "Jurnal di bulan lain")]
        JournalInOtherMonth = 2,

        [Display(Name = "Jurnal belum disahkan")]
        JournalNotPosted = 3,

        [Display(Name = "Kejadian belum dijurnal")]
        EventNotJournaled = 4,

        [Display(Name = "Kejadian tidak ditemukan")]
        EventNotFound = 5,

        [Display(Name = "Tanpa rujukan kejadian")]
        NoEventReference = 6
    }
}

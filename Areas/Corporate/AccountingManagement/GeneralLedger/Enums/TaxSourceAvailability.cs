using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums
{
    public enum TaxSourceAvailability
    {
        [Display(Name = "Tersedia")]
        Available = 1,

        [Display(Name = "Belum menyediakan antarmuka")]
        NotRegistered = 2,

        [Display(Name = "Tidak tersedia menurut modul")]
        Unavailable = 3,

        [Display(Name = "Gagal dibaca")]
        Failed = 4,

        [Display(Name = "Tidak menjawab dalam 30 detik")]
        TimedOut = 5
    }
}

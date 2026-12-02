using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Models
{
    /// <summary>
    /// Rencana biaya ambulans pada Reservasi Pra-Kedatangan IGD (satu rencana per reservasi). Menyimpan data perjalanan
    /// terstruktur SEBELUM pasien punya encounter, lalu menjadi sumber charge Billing saat encounter yang sah diketahui
    /// (check-in). Bukan transaksi keuangan: harga TIDAK disimpan di sini (diambil server dari Master Tarif saat charge
    /// dibuat), dan hanya <c>BilAmbulanceTrip</c> + item invoice yang menjadi tagihan sebenarnya.
    ///
    /// Hubungan: Reservasi -> (check-in) Encounter -> Invoice -> InvoiceItem -> BilAmbulanceTrip. Referensi ke Billing
    /// baru terisi setelah Billing berhasil membuat charge (<see cref="EmergencyAmbulancePlanStatuses.Posted"/>).
    /// <see cref="IdempotencyKey"/> dibuat sekali dan dipakai untuk setiap percobaan kirim ke Billing, sehingga retry
    /// tidak pernah membuat charge kedua untuk perjalanan yang sama.
    /// </summary>
    [Table("EmgPreArrivalAmbulancePlan", Schema = "public")]
    public class EmgPreArrivalAmbulancePlan : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid ReservationId { get; set; }

        [Required]
        public Guid TariffId { get; set; }

        /// <summary>ANTAR | JEMPUT.</summary>
        [Required, MaxLength(10)]
        public string ServiceDirection { get; set; } = string.Empty;

        /// <summary>NEAR | FAR | OUTSIDE_JABODETABEK.</summary>
        [Required, MaxLength(30)]
        public string DistanceCategory { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string OriginLocation { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string DestinationLocation { get; set; } = string.Empty;

        public decimal DistanceKm { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        /// <summary>MERGED_WITH_IGD | SEPARATE_BILLING (<see cref="EmergencyAmbulanceBillingMethods"/>).</summary>
        [Required, MaxLength(30)]
        public string BillingMethod { get; set; } = EmergencyAmbulanceBillingMethods.MergedWithIgd;

        [Required, MaxLength(40)]
        public string IntegrationStatus { get; set; } = EmergencyAmbulancePlanStatuses.PendingRegistration;

        /// <summary>Pesan hasil percobaan terakhir (galat atau keterangan penautan). Tanpa alamat pasien.</summary>
        [MaxLength(500)]
        public string? IntegrationMessage { get; set; }

        public Guid IdempotencyKey { get; set; } = Guid.NewGuid();

        /// <summary>Encounter yang sah, diisi saat check-in (bukan sebelumnya).</summary>
        public Guid? EncounterId { get; set; }

        public Guid? BillingInvoiceId { get; set; }

        public Guid? BillingInvoiceItemId { get; set; }

        public Guid? AmbulanceTripId { get; set; }

        public DateTime? LastAttemptAt { get; set; }

        public DateTime? PostedAt { get; set; }

        public EmgPreArrivalReservation? Reservation { get; set; }
    }

    public static class EmergencyAmbulanceBillingMethods
    {
        public const string MergedWithIgd = "MERGED_WITH_IGD";
        public const string SeparateBilling = "SEPARATE_BILLING";

        public static bool IsKnown(string? value) =>
            value is MergedWithIgd or SeparateBilling;
    }

    /// <summary>
    /// Status integrasi rencana biaya ambulans. Hanya status yang benar-benar ditulis backend:
    /// "Siap Ditagihkan" sengaja tidak ada karena bukan keadaan yang bertahan (rencana langsung dikirim saat check-in).
    /// </summary>
    public static class EmergencyAmbulancePlanStatuses
    {
        /// <summary>Menunggu Registrasi: belum ada encounter yang sah; tidak ada invoice atau charge.</summary>
        public const string PendingRegistration = "PENDING_REGISTRATION";

        /// <summary>Sudah Masuk Billing: Billing berhasil membuat charge; referensi invoice/item/perjalanan terisi.</summary>
        public const string Posted = "POSTED";

        /// <summary>Gagal Sinkronisasi: percobaan kirim ke Billing ditolak atau gagal; dapat dicoba ulang dengan kunci yang sama.</summary>
        public const string Failed = "FAILED";

        /// <summary>Dibatalkan: reservasi dibatalkan, rencana diubah menjadi tanpa ambulans, atau dilepas petugas.</summary>
        public const string Cancelled = "CANCELLED";

        /// <summary>
        /// Perlu Penagihan Manual: metode "Ditagihkan Terpisah (Invoice Mandiri)" dipilih, tetapi Billing hanya memiliki
        /// satu invoice per encounter sehingga tidak ada invoice mandiri. Rencana TIDAK dikirim otomatis.
        /// </summary>
        public const string SeparateBillingManual = "SEPARATE_BILLING_MANUAL";

        public static string Label(string? status) => status switch
        {
            PendingRegistration => "Menunggu Registrasi",
            Posted => "Sudah Masuk Billing",
            Failed => "Gagal Sinkronisasi",
            Cancelled => "Dibatalkan",
            SeparateBillingManual => "Perlu Penagihan Manual",
            _ => status ?? "-"
        };
    }
}

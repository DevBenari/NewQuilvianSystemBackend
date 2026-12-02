using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Enums;
using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.DTOs
{
    public sealed class CreateEmergencyPreArrivalReservationRequest
    {
        public Guid? PatientId { get; set; }

        public Guid? PatientMembershipId { get; set; }

        public Guid? MembershipTierId { get; set; }

        [Required(ErrorMessage = "Nama pemanggil/penghubung wajib diisi.")]
        [MaxLength(150)]
        public string CallerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nomor telepon pemanggil wajib diisi.")]
        [MaxLength(50)]
        public string CallerPhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Estimasi waktu tiba wajib diisi.")]
        public DateTime EstimatedArrivalDateTime { get; set; }

        [MaxLength(1000)]
        public string? ChiefComplaint { get; set; }

        public bool RequiresAmbulance { get; set; }

        public Guid? AmbulanceArrivalModeId { get; set; }

        [MaxLength(500)]
        public string? AmbulancePickupAddress { get; set; }

        [MaxLength(150)]
        public string? AssignedEscortStaffName { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        /// <summary>Rencana biaya ambulans terstruktur (opsional; klien lama tanpa field ini tetap sah).</summary>
        public EmergencyPreArrivalAmbulancePlanRequest? AmbulancePlan { get; set; }
    }

    /// <summary>
    /// Rencana biaya ambulans. Harga, nama tarif, dan kuantitas TIDAK dikirim klien: backend mengambilnya dari Master Tarif
    /// saat charge Billing dibuat. Klien hanya memilih tarif dan mengisi data perjalanan.
    /// </summary>
    public sealed class EmergencyPreArrivalAmbulancePlanRequest
    {
        public Guid TariffId { get; set; }

        [MaxLength(10)]
        public string? ServiceDirection { get; set; }

        [MaxLength(30)]
        public string? DistanceCategory { get; set; }

        [MaxLength(250)]
        public string? OriginLocation { get; set; }

        [MaxLength(250)]
        public string? DestinationLocation { get; set; }

        public decimal DistanceKm { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        /// <summary>MERGED_WITH_IGD (bawaan) | SEPARATE_BILLING.</summary>
        [MaxLength(30)]
        public string? BillingMethod { get; set; }
    }

    public sealed class UpdateEmergencyPreArrivalReservationRequest
    {
        [Required(ErrorMessage = "Nama pemanggil/penghubung wajib diisi.")]
        [MaxLength(150)]
        public string CallerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nomor telepon pemanggil wajib diisi.")]
        [MaxLength(50)]
        public string CallerPhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Estimasi waktu tiba wajib diisi.")]
        public DateTime EstimatedArrivalDateTime { get; set; }

        [MaxLength(1000)]
        public string? ChiefComplaint { get; set; }

        public bool RequiresAmbulance { get; set; }

        public Guid? AmbulanceArrivalModeId { get; set; }

        [MaxLength(500)]
        public string? AmbulancePickupAddress { get; set; }

        [MaxLength(150)]
        public string? AssignedEscortStaffName { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        /// <summary>Null = rencana biaya ambulans yang sudah tersimpan tidak diubah; RequiresAmbulance=false membatalkannya.</summary>
        public EmergencyPreArrivalAmbulancePlanRequest? AmbulancePlan { get; set; }
    }

    public sealed class CancelEmergencyPreArrivalReservationRequest
    {
        [Required(ErrorMessage = "Alasan pembatalan wajib diisi.")]
        [MaxLength(500)]
        public string CancellationReason { get; set; } = string.Empty;
    }

    public sealed class CheckInEmergencyPreArrivalReservationRequest
    {
        public DateTime? ArrivalDateTime { get; set; }

        public Guid? ArrivalModeId { get; set; }

        public Guid? CaseTypeId { get; set; }

        [MaxLength(1000)]
        public string? ChiefComplaint { get; set; }

        [MaxLength(250)]
        public string? ArrivalLocation { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }
    }

    public sealed class EmergencyPreArrivalReservationResponse
    {
        public Guid Id { get; set; }

        public string ReservationNumber { get; set; } = string.Empty;

        public Guid? PatientId { get; set; }

        public string? PatientName { get; set; }

        public string? MedicalRecordNumber { get; set; }

        public Guid? PatientMembershipId { get; set; }

        public string? MemberNumber { get; set; }

        public Guid? MembershipTierId { get; set; }

        public string? TierCode { get; set; }

        public string? TierName { get; set; }

        public int PriorityLevel { get; set; }

        public string CallerName { get; set; } = string.Empty;

        public string CallerPhoneNumber { get; set; } = string.Empty;

        public DateTime EstimatedArrivalDateTime { get; set; }

        public string? ChiefComplaint { get; set; }

        public bool RequiresAmbulance { get; set; }

        public Guid? AmbulanceArrivalModeId { get; set; }

        public string? AmbulanceArrivalModeName { get; set; }

        public string? AmbulancePickupAddress { get; set; }

        public string? AssignedEscortStaffName { get; set; }

        public EmergencyPreArrivalStatus Status { get; set; }

        public string StatusName { get; set; } = string.Empty;

        public Guid? ResultEmergencyVisitId { get; set; }

        public string? EmergencyVisitNumber { get; set; }

        public DateTime? ArrivedAt { get; set; }

        public DateTime? CancelledAt { get; set; }

        public Guid? CancelledByUserId { get; set; }

        public string? CancellationReason { get; set; }

        public string? Notes { get; set; }

        public DateTime CreateDateTime { get; set; }

        public Guid RowVersion { get; set; }

        /// <summary>Rencana biaya ambulans beserta status integrasi Billing; null bila belum ada rencana (reservasi lama / tanpa ambulans).</summary>
        public EmergencyPreArrivalAmbulancePlanResponse? AmbulancePlan { get; set; }
    }

    public sealed class EmergencyPreArrivalAmbulancePlanResponse
    {
        public Guid Id { get; set; }
        public Guid TariffId { get; set; }
        public string? TariffName { get; set; }

        /// <summary>Harga tarif saat ini di Master Tarif (informasi; belum menjadi tagihan sampai Sudah Masuk Billing).</summary>
        public decimal? CurrentUnitPrice { get; set; }

        /// <summary>Harga yang benar-benar ditagihkan (dari perjalanan Billing); terisi setelah Sudah Masuk Billing.</summary>
        public decimal? PostedUnitPrice { get; set; }

        // Sumber harga final (snapshot perjalanan Billing); terisi setelah Sudah Masuk Billing. Sebelum itu penanggung
        // belum terverifikasi (belum ada kunjungan), sehingga CurrentUnitPrice hanya estimasi tarif RS.
        /// <summary>HOSPITAL_TARIFF | INSURANCE_CONTRACT.</summary>
        public string? PostedPricingSource { get; set; }
        public string? PostedPriceBasis { get; set; }
        public decimal? PostedRegularUnitPrice { get; set; }
        public string? PostedPayerKind { get; set; }
        public string? PostedInsuranceProviderName { get; set; }
        public string? PostedBenefitPlanCode { get; set; }
        public string? PostedInsuranceTariffCode { get; set; }

        public string ServiceDirection { get; set; } = string.Empty;
        public string DistanceCategory { get; set; } = string.Empty;
        public string OriginLocation { get; set; } = string.Empty;
        public string DestinationLocation { get; set; } = string.Empty;
        public decimal DistanceKm { get; set; }
        public string? Notes { get; set; }
        public string BillingMethod { get; set; } = string.Empty;

        public string IntegrationStatus { get; set; } = string.Empty;
        public string IntegrationStatusName { get; set; } = string.Empty;
        public string? IntegrationMessage { get; set; }

        public Guid? EncounterId { get; set; }
        public Guid? BillingInvoiceId { get; set; }
        public string? InvoiceNumber { get; set; }
        public Guid? BillingInvoiceItemId { get; set; }
        public Guid? AmbulanceTripId { get; set; }

        /// <summary>ACTIVE | VOIDED (status item invoice); VOIDED berarti biaya dibatalkan lewat koreksi resmi di Billing.</summary>
        public string? BillingItemStatus { get; set; }

        public DateTime? LastAttemptAt { get; set; }
        public DateTime? PostedAt { get; set; }

        /// <summary>Selalu menyatakan bahwa wilayah dan jarak adalah isian petugas yang belum diverifikasi sistem.</summary>
        public string RegionVerificationNote { get; set; } =
            "Wilayah dan jarak perjalanan adalah isian petugas dan belum diverifikasi sistem.";
    }

    public sealed class RetryAmbulanceBillingResponse
    {
        public EmergencyPreArrivalReservationResponse Reservation { get; set; } = null!;
        public bool Succeeded { get; set; }
        public string? Message { get; set; }
    }

    public sealed class ReleaseAmbulanceBillingRequest
    {
        [Required(ErrorMessage = "Alasan wajib diisi.")]
        [MaxLength(300)]
        public string Reason { get; set; } = string.Empty;
    }

    public class EmergencyPreArrivalReservationOptionResponse
    {
        public Guid Id { get; set; }
        public string ReservationNumber { get; set; } = string.Empty;
        public string PatientName { get; set; } = string.Empty;
        public EmergencyPreArrivalStatus Status { get; set; }
        public DateTime EstimatedArrivalDateTime { get; set; }
    }

    public class EmergencyPreArrivalReservationSummaryResponse
    {
        public int TotalReservation { get; set; }
        public int IncomingReservation { get; set; }
        public int CheckedInReservation { get; set; }
        public int CancelledReservation { get; set; }
        public int ExpiredReservation { get; set; }
    }

    public class EmergencyPreArrivalReservationDefaultFilterResponse
    {
        public string? Search { get; set; }
        public EmergencyPreArrivalStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class EmergencyPreArrivalReservationFilterMetadataResponse
    {
        public EmergencyPreArrivalReservationDefaultFilterResponse DefaultFilter { get; set; } = new();
        public List<int> PageSizeOptions { get; set; } = new() { 10, 20, 50, 100 };
        public List<string> SortableFields { get; set; } = new() { "estimatedarrivaldatetime", "createdatetime" };
    }
}

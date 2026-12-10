using QuilvianSystemBackend.Areas.Administrator.MasterData.Enums;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.DTOs
{
    public class DoctorQueueSummaryResponse
    {
        public int TotalQueue { get; set; }
        public int WaitingForDoctorQueue { get; set; }
        public int CalledByDoctorQueue { get; set; }
        public int InConsultationQueue { get; set; }
        public int CompletedQueue { get; set; }
        public int SkippedQueue { get; set; }
        public int NoShowQueue { get; set; }
        public int PriorityQueue { get; set; }
    }

    public class DoctorQueueResponse
    {
        public Guid Id { get; set; }
        public Guid EncounterId { get; set; }
        public string EncounterNumber { get; set; } = string.Empty;

        // Jenis kunjungan. Hanya rawat jalan yang tindakannya ikut diselesaikan saat Simpan
        // Konsultasi (MF-DEC-031), sehingga layar dokter perlu membedakannya.
        public EncounterType EncounterType { get; set; }

        public Guid PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string MedicalRecordNumber { get; set; } = string.Empty;
        public Guid ServiceUnitId { get; set; }
        public string ServiceUnitName { get; set; } = string.Empty;
        public Guid? ClinicId { get; set; }
        public string? ClinicName { get; set; }
        public Guid? RoomId { get; set; }
        public string? RoomCode { get; set; }
        public string? RoomName { get; set; }
        public string? RoomNumber { get; set; }
        public string? RoomLocationName { get; set; }
        public string? RoomFloorName { get; set; }
        public Guid? DoctorId { get; set; }
        public string? DoctorName { get; set; }
        public string? DoctorCode { get; set; }
        public string? DoctorNumber { get; set; }
        public Guid? DoctorWorkforceProfileId { get; set; }
        public string? DoctorSpecialistName { get; set; }
        public string? DoctorSubSpecialistName { get; set; }

        public Guid? DoctorStrCredentialLicenseId { get; set; }
        public string? DoctorStrNumber { get; set; }
        public DateTime? DoctorStrIssueDate { get; set; }
        public DateTime? DoctorStrExpiredDate { get; set; }
        public bool DoctorStrIsVerified { get; set; }
        public bool DoctorStrIsCurrentlyValid { get; set; }

        public Guid? DoctorSipCredentialLicenseId { get; set; }
        public string? DoctorSipNumber { get; set; }
        public DateTime? DoctorSipIssueDate { get; set; }
        public DateTime? DoctorSipExpiredDate { get; set; }
        public string? DoctorSipPracticeLocation { get; set; }
        public bool DoctorSipIsVerified { get; set; }
        public bool DoctorSipIsCurrentlyValid { get; set; }

        public string? DoctorRegistrationNumber { get; set; }
        public string? DoctorLicenseNumber { get; set; }
        public string? DoctorCredentialLicenseType { get; set; }
        public string? DoctorCredentialLicenseNumber { get; set; }
        public DateTime? DoctorCredentialLicenseExpiredDate { get; set; }
        public bool DoctorCredentialLicenseIsVerified { get; set; }
        public bool DoctorCredentialLicenseIsCurrentlyValid { get; set; }

        public string? DoctorProfilePhotoPath { get; set; }
        public string? DoctorProfilePhotoUrl { get; set; }
        public string? DoctorPhotoPath { get; set; }
        public string? DoctorPhotoUrl { get; set; }
        public DateTime QueueDate { get; set; }
        public int QueueNumber { get; set; }
        public string QueueCode { get; set; } = string.Empty;
        public QueueStatus QueueStatus { get; set; }
        public string QueueStatusName { get; set; } = string.Empty;
        public int DoctorCallAttemptCount { get; set; }
        public DateTime? LastDoctorCalledAt { get; set; }
        public DateTime? DoctorCallExpiresAt { get; set; }
        public DateTime ServerNowUtc { get; set; }
        public int DoctorCallRemainingSeconds { get; set; }
        public DateTime? ScreeningCompletedAt { get; set; }
        public Guid? ConsultationId { get; set; }
        public string? ConsultationNumber { get; set; }
        public DoctorConsultationStatus? ConsultationStatus { get; set; }
        public DateTime? ConsultationStartedAt { get; set; }
        public DateTime? ConsultationCompletedAt { get; set; }
        public int SkipCount { get; set; }
        public DateTime? LastSkippedAt { get; set; }
        public string? SkipReason { get; set; }
        public int RequeueCount { get; set; }
        public DateTime? NoShowAt { get; set; }
        public string? NoShowReason { get; set; }
        public bool IsPriorityQueue { get; set; }

        /// <summary>
        /// rawat-jalan Amendment RP (BE-RJP-011, RJ-PRI-DEC-017/018): nama ruang tunggu prioritas dari
        /// konfigurasi bila antrean prioritas, selain itu <c>null</c>.
        /// </summary>
        public string? PriorityWaitingLocationName { get; set; }

        /// <summary>Penanda internal staf (RJ-DOC-DEC-055); bukan untuk layar publik.</summary>
        public bool IsMemberQueue { get; set; }

        public QueueAudience QueueAudience { get; set; }
        public bool IsDoctorRequired { get; set; }
        public bool CanCall { get; set; }
        public bool CanSkip { get; set; }
        public bool CanNoShow { get; set; }
        public bool CanStartConsultation { get; set; }
        public bool CanFinishConsultation { get; set; }

        public EncounterPaymentType PaymentType { get; set; }
        public string PaymentTypeName { get; set; } = string.Empty;
        public Guid? PaymentMethodId { get; set; }
        public string? PaymentMethodName { get; set; }
        public string? PaymentSourceNameSnapshot { get; set; }
        public Guid? PatientInsuranceId { get; set; }
        public Guid? InsuranceProviderId { get; set; }
        public string? InsuranceProviderName { get; set; }
        public bool IsInsuranceEligible { get; set; }
        public bool IsInsurancePolicyActive { get; set; }

        // RJ-DOC-REV-BE-001 — penjamin utama dari sumber pembayaran aktif kunjungan.
        public string PrimaryGuarantorNameSnapshot { get; set; } = string.Empty;
        public string PrimaryGuarantorTypeSnapshot { get; set; } = string.Empty;
        public bool IsInsurancePatient { get; set; }
        public bool IsCompanyPatient { get; set; }

        // RJ-DOC-REV-BE-001 — identitas klinis ringkas untuk header workspace dokter.
        public string? GenderName { get; set; }
        public DateTime? BirthDate { get; set; }
        public string? AllergySummary { get; set; }
        public bool HasAllergy { get; set; }
        public string? PatientPhotoPath { get; set; }
        /// <summary>Path dokumen identitas utama (KTP). Bisa berupa path lokal kiosk yang tidak dapat disajikan.</summary>
        public string? IdentityDocumentPath { get; set; }
        /// <summary>Path gambar kartu asuransi yang dipakai kunjungan ini.</summary>
        public string? InsuranceCardImagePath { get; set; }

        public int PatientTotalVisitCount { get; set; }
        public int PatientVisitNumber { get; set; }

        public string? ChiefComplaint { get; set; }
        public string? AgeTextAtEncounter { get; set; }
        public string? AgeCategoryCodeSnapshot { get; set; }
        public string? AgeCategoryNameSnapshot { get; set; }
        public string? Notes { get; set; }
        public DateTime CreateDateTime { get; set; }
    }

    /// <summary>
    /// Satu konsultasi tertunda: antrean hari sebelumnya yang masih Sedang Konsultasi dengan
    /// konsultasi aktif (RJ-DOC-DEC-029, RJ-DOC-DEC-030). Bentuknya sama dengan antrean hari ini
    /// supaya workspace dokter dapat membukanya tanpa pemetaan kedua (RJ-DOC-REV-BE-012).
    /// </summary>
    public class DoctorPendingConsultationResponse : DoctorQueueResponse
    {
        /// <summary>Resep draf aktif yang akan diteruskan ke farmasi saat konsultasi disimpan.</summary>
        public int DraftPrescriptionCount { get; set; }

        /// <summary>Tindakan aktif milik konsultasi.</summary>
        public int ProcedureCount { get; set; }

        /// <summary>Jumlah hari sejak tanggal antrean sampai tanggal operasional hari ini.</summary>
        public int PendingDays { get; set; }

        /// <summary>Penanda tampilan: pengguna memegang <c>DoctorConsultation : Cancel</c>.</summary>
        public bool CanCancelConsultation { get; set; }
    }

    public class DoctorQueueActionRequest
    {
        [MaxLength(250)]
        public string? Reason { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        /// <summary>
        /// Khusus <c>finish-consultation</c>: kunci peringatan validasi (<c>issueKey</c>) yang sudah
        /// dibaca dokter. Peringatan yang belum dikonfirmasi menahan finalisasi.
        /// </summary>
        [MaxLength(100)]
        public List<string>? AcknowledgedWarningKeys { get; set; }
    }

    public class DoctorQueueActionResponse
    {
        public Guid QueueId { get; set; }
        public Guid EncounterId { get; set; }
        public QueueStatus QueueStatus { get; set; }
        public string QueueStatusName { get; set; } = string.Empty;
        public EncounterStatus EncounterStatus { get; set; }
        public string EncounterStatusName { get; set; } = string.Empty;
        public int DoctorCallAttemptCount { get; set; }
        public DateTime? DoctorCallExpiresAt { get; set; }
        public DateTime ServerNowUtc { get; set; }
        public int DoctorCallRemainingSeconds { get; set; }
        public int SkipCount { get; set; }
        public DateTime? LastSkippedAt { get; set; }
        public DateTime? NoShowAt { get; set; }
        public bool CanCall { get; set; }
        public bool CanSkip { get; set; }
        public bool CanNoShow { get; set; }
        public bool CanStartConsultation { get; set; }
        public bool CanFinishConsultation { get; set; }
        public Guid? ConsultationId { get; set; }
        public string? ConsultationNumber { get; set; }
        public DoctorConsultationStatus? ConsultationStatus { get; set; }
        public DateTime? ConsultationStartedAt { get; set; }
        public DateTime? ConsultationCompletedAt { get; set; }

        /// <summary>
        /// Masalah penyerahan tagihan saat konsultasi diselesaikan dari antrean (<c>BE-RJE-013</c>,
        /// <c>RJ-E2E-CONTRACT-001@1.0.1</c>). Disalin apa adanya dari hasil finalisasi canonical;
        /// kosong bila tidak ada masalah atau untuk aksi antrean lain. Konsultasi tetap selesai.
        /// </summary>
        public List<string> BillingHandoffIssues { get; set; } = new();

        public bool IsDoctorCallClusterLocked { get; set; }
        public Guid? DoctorCallScopeId { get; set; }
        public Guid? DoctorCallClusterId { get; set; }
        public Guid? ActiveClusterDoctorCallQueueId { get; set; }
        public Guid? ActiveClusterDoctorId { get; set; }
        public string? ActiveClusterDoctorName { get; set; }
        public Guid? ActiveClusterClinicId { get; set; }
        public string? ActiveClusterClinicName { get; set; }
        public DateTime? DoctorCallClusterExpiresAt { get; set; }
        public int DoctorCallClusterRemainingSeconds { get; set; }
        public int DoctorCallDurationSeconds { get; set; }

        public string Message { get; set; } = string.Empty;
        public bool VoiceEnabled { get; set; }
        public bool VoiceGenerated { get; set; }
        public bool VoiceFromCache { get; set; }
        public string? VoiceText { get; set; }
        public string? VoiceAudioUrl { get; set; }
        public string? VoiceAudioDownloadUrl { get; set; }
        public string? VoiceAudioFileName { get; set; }
        public string? VoiceDateKey { get; set; }
        public string? VoiceContentType { get; set; }
        public string? VoiceErrorMessage { get; set; }
    }

    public class DoctorQueueCallLockResponse
    {
        public bool IsLocked { get; set; }
        public Guid? ScopeId { get; set; }
        public Guid? ClusterId { get; set; }
        public Guid? ActiveQueueId { get; set; }
        public Guid? ActiveDoctorId { get; set; }
        public string? ActiveDoctorName { get; set; }
        public Guid? ActiveClinicId { get; set; }
        public string? ActiveClinicName { get; set; }
        public DateTime? ExpiresAt { get; set; }
        public DateTime ServerNowUtc { get; set; }
        public int RemainingSeconds { get; set; }
        public int CallDurationSeconds { get; set; }
    }

    public class DoctorQueueFilterMetadataResponse
    {
        public string DateFormat { get; set; } = "yyyy-MM-dd";
        public DoctorQueueDefaultFilterResponse DefaultFilter { get; set; } = new();
        public List<DoctorQueueSortOptionResponse> SortOptions { get; set; } = new();
        public List<string> SortDirections { get; set; } = new();
        public List<int> PageSizeOptions { get; set; } = new();
        public List<DoctorQueueStatusOptionResponse> QueueStatusOptions { get; set; } = new();
        public string ResetButtonLabel { get; set; } = "Reset";
    }

    public class DoctorQueueDefaultFilterResponse
    {
        public DateTime? QueueDate { get; set; }
        public QueueStatus? QueueStatus { get; set; }
        public string? Search { get; set; }
        public string SortBy { get; set; } = "queueNumber";
        public string SortDirection { get; set; } = "asc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    public class DoctorQueueSortOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class DoctorQueueStatusOptionResponse
    {
        public int Value { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }
}

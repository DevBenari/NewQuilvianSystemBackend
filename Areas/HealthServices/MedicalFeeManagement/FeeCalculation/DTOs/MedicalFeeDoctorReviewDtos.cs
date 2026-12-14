using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs
{
    // =========================================================================
    // Request DTOs
    // =========================================================================

    /// <summary>Mengatur wajib ACC dokter dan batas waktunya untuk satu periode.</summary>
    public class UpsertDoctorReviewSettingRequest
    {
        /// <summary>True = setiap penerima wajib ACC (atau dikecualikan) sebelum verifikasi dan pengesahan.</summary>
        public bool IsRequired { get; set; }

        /// <summary>Batas waktu ACC (UTC). Wajib bila IsRequired = true. Lewat batas = terlambat, bukan disetujui otomatis.</summary>
        public DateTime? DueAt { get; set; }

        [MaxLength(500)]
        public string? Note { get; set; }

        /// <summary>Token konkurensi pengaturan; kosong saat pengaturan belum pernah dibuat.</summary>
        public Guid? ExpectedRowVersion { get; set; }
    }

    /// <summary>Dokter menyetujui versi draf yang sedang berlaku.</summary>
    public class ApproveDoctorReviewRequest
    {
        /// <summary>Token konkurensi review; berubah bila versi berganti.</summary>
        public Guid? ExpectedRowVersion { get; set; }
    }

    /// <summary>Dokter mengajukan sanggahan atas versi draf yang sedang berlaku.</summary>
    public class DisputeDoctorReviewRequest
    {
        /// <summary>Alasan sanggahan, 10 sampai 1000 karakter.</summary>
        [Required]
        [MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;

        public Guid? ExpectedRowVersion { get; set; }
    }

    /// <summary>Pejabat berwenang mengecualikan ACC dokter untuk versi draf yang sedang berlaku.</summary>
    public class ExemptDoctorReviewRequest
    {
        /// <summary>Alasan pengecualian, 10 sampai 1000 karakter.</summary>
        [Required]
        [MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;

        public Guid? ExpectedRowVersion { get; set; }
    }

    /// <summary>Petugas menyelesaikan sanggahan. Dokter tetap harus meninjau ulang versi berlaku.</summary>
    public class ResolveDoctorDisputeRequest
    {
        /// <summary>REJECTED (sanggahan ditolak dengan alasan) atau CORRECTED (perhitungan sudah dikoreksi).</summary>
        [Required]
        [MaxLength(20)]
        public string ResolutionType { get; set; } = string.Empty;

        /// <summary>Catatan penyelesaian, 10 sampai 1000 karakter.</summary>
        [Required]
        [MaxLength(1000)]
        public string Note { get; set; } = string.Empty;

        public Guid? ExpectedRowVersion { get; set; }
    }

    /// <summary>Filter daftar review untuk petugas (monitoring ACC) maupun dokter.</summary>
    public class DoctorReviewPagedQuery
    {
        public Guid? PeriodId { get; set; }

        public string? Status { get; set; }

        public string? PayeeType { get; set; }

        public Guid? PayeeReferenceId { get; set; }

        /// <summary>True = hanya review menunggu yang sudah melewati batas waktu.</summary>
        public bool OverdueOnly { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 25;
    }

    /// <summary>Filter daftar sanggahan untuk petugas.</summary>
    public class DoctorDisputePagedQuery
    {
        public Guid? PeriodId { get; set; }

        public string? Status { get; set; }

        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 25;
    }

    /// <summary>Filter daftar tindakan milik dokter yang belum masuk perhitungan.</summary>
    public class MyPendingServicePagedQuery
    {
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 25;
    }

    // =========================================================================
    // Response DTOs
    // =========================================================================

    public class DoctorReviewSettingResponse
    {
        public Guid PeriodId { get; set; }
        public string PeriodCode { get; set; } = string.Empty;
        public string PeriodStatus { get; set; } = string.Empty;

        /// <summary>False bila pengaturan belum pernah dibuat (ACC tidak wajib).</summary>
        public bool Exists { get; set; }

        public bool IsRequired { get; set; }
        public DateTime? DueAt { get; set; }
        public string? Note { get; set; }
        public Guid? RowVersion { get; set; }
    }

    public class RequestDoctorReviewsResponse
    {
        public Guid PeriodId { get; set; }
        public int TotalPayees { get; set; }

        /// <summary>Review versi 1 yang dibuat baru.</summary>
        public int CreatedCount { get; set; }

        /// <summary>Versi baru yang dibuat karena nominal atau rincian berubah (ACC lama tidak berlaku).</summary>
        public int NewVersionCount { get; set; }

        /// <summary>Penerima yang versi review-nya sudah sesuai dan tidak disentuh.</summary>
        public int UnchangedCount { get; set; }
    }

    public class DoctorReviewItemResponse
    {
        public Guid Id { get; set; }
        public Guid PeriodId { get; set; }
        public string PeriodCode { get; set; } = string.Empty;
        public string PeriodStatus { get; set; } = string.Empty;
        public string PayeeType { get; set; } = string.Empty;
        public Guid PayeeReferenceId { get; set; }
        public string? PayeeName { get; set; }

        /// <summary>Hasil jasa terkini milik penerima (untuk membuka rincian). Null bila periode sedang dihitung ulang.</summary>
        public Guid? ServiceFeeId { get; set; }
        public string? FeeNumber { get; set; }

        public int VersionNo { get; set; }
        public string Status { get; set; } = string.Empty;
        public string StatusLabel { get; set; } = string.Empty;
        public bool IsCurrent { get; set; }

        /// <summary>True bila nilai/rincian terkini sudah berbeda dari versi review ini (butuh permintaan review ulang).</summary>
        public bool IsStale { get; set; }

        /// <summary>True bila menunggu keputusan dan sudah lewat batas waktu. Tidak pernah berarti disetujui.</summary>
        public bool IsOverdue { get; set; }

        public decimal GrossAmount { get; set; }
        public decimal AdjustmentAmount { get; set; }
        public decimal FinalAmount { get; set; }

        /// <summary>Nilai akhir terkini (hanya diisi bila IsStale), supaya dokter tahu selisihnya.</summary>
        public decimal? CurrentFinalAmount { get; set; }

        public DateTime RequestedAt { get; set; }
        public DateTime? DueAt { get; set; }
        public DateTime? DecidedAt { get; set; }
        public string? DecisionReason { get; set; }

        /// <summary>Sanggahan terbuka pada review ini, bila ada.</summary>
        public Guid? OpenDisputeId { get; set; }

        /// <summary>True bila dokter pemilik boleh menyetujui atau menyanggah versi ini sekarang.</summary>
        public bool CanRespond { get; set; }

        public Guid RowVersion { get; set; }
    }

    public class DoctorReviewEventResponse
    {
        public Guid Id { get; set; }
        public Guid ReviewId { get; set; }
        public int VersionNo { get; set; }
        public string EventType { get; set; } = string.Empty;
        public string EventLabel { get; set; } = string.Empty;
        public Guid ActorUserId { get; set; }
        public DateTime OccurredAt { get; set; }
        public string? Reason { get; set; }
    }

    public class DoctorDisputeItemResponse
    {
        public Guid Id { get; set; }
        public Guid ReviewId { get; set; }
        public Guid PeriodId { get; set; }
        public string PeriodCode { get; set; } = string.Empty;
        public string PayeeType { get; set; } = string.Empty;
        public Guid PayeeReferenceId { get; set; }
        public string? PayeeName { get; set; }
        public int VersionNo { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string StatusLabel { get; set; } = string.Empty;
        public DateTime RaisedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string? ResolutionNote { get; set; }

        /// <summary>Hasil jasa terkini milik penerima, untuk membuka rincian transaksi terkait.</summary>
        public Guid? ServiceFeeId { get; set; }

        public Guid RowVersion { get; set; }
    }

    public class DoctorReviewBlockerResponse
    {
        public string PayeeType { get; set; } = string.Empty;
        public Guid PayeeReferenceId { get; set; }
        public string? PayeeName { get; set; }
        public string? FeeNumber { get; set; }

        /// <summary>REVIEW_NOT_REQUESTED, REVIEW_PENDING, REVIEW_STALE, DISPUTE_OPEN.</summary>
        public string Code { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class DoctorReviewGateResponse
    {
        public Guid PeriodId { get; set; }
        public bool IsRequired { get; set; }
        public bool IsSatisfied { get; set; }
        public int BlockerCount { get; set; }
        public List<DoctorReviewBlockerResponse> Blockers { get; set; } = new();
    }

    public class DoctorReviewMetadataResponse
    {
        public List<DoctorReviewOptionResponse> Statuses { get; set; } = new();
        public List<DoctorReviewOptionResponse> DisputeStatuses { get; set; } = new();
        public List<DoctorReviewOptionResponse> ResolutionTypes { get; set; } = new();
    }

    public class DoctorReviewOptionResponse
    {
        public string Key { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    /// <summary>Tindakan milik dokter yang belum bisa dihitung jasanya, terpisah dari draf jasa medis.</summary>
    public class MyPendingServiceItemResponse
    {
        public Guid Id { get; set; }
        public Guid PeriodId { get; set; }
        public string PeriodCode { get; set; } = string.Empty;
        public string SourceDomain { get; set; } = string.Empty;
        public string SourceDetailId { get; set; } = string.Empty;
        public string? TariffName { get; set; }
        public DateOnly ServiceDate { get; set; }
        public decimal? BaseAmount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string ReasonLabel { get; set; } = string.Empty;
        public string? ReasonDetail { get; set; }
        public DateTime DetectedAt { get; set; }
    }

    /// <summary>Label bahasa Indonesia untuk status dan jenis kejadian review.</summary>
    public static class DoctorReviewLabels
    {
        public static string Status(string status) => status switch
        {
            MdfReviewStatuses.PendingReview => "Menunggu ACC Dokter",
            MdfReviewStatuses.Approved => "Disetujui Dokter",
            MdfReviewStatuses.Disputed => "Disanggah",
            MdfReviewStatuses.Exempted => "Dikecualikan",
            MdfReviewStatuses.Superseded => "Digantikan Versi Baru",
            _ => status
        };

        public static string DisputeStatus(string status) => status switch
        {
            MdfDisputeStatuses.Open => "Terbuka",
            MdfDisputeStatuses.Rejected => "Ditolak",
            MdfDisputeStatuses.Corrected => "Sudah Dikoreksi",
            _ => status
        };

        public static string Event(string eventType) => eventType switch
        {
            MdfReviewEventTypes.Requested => "Review diminta",
            MdfReviewEventTypes.VersionCreated => "Versi baru dibuat",
            MdfReviewEventTypes.Superseded => "Digantikan versi baru",
            MdfReviewEventTypes.Approved => "Disetujui dokter",
            MdfReviewEventTypes.Disputed => "Sanggahan diajukan",
            MdfReviewEventTypes.DisputeRejected => "Sanggahan ditolak",
            MdfReviewEventTypes.DisputeCorrected => "Sanggahan dikoreksi",
            MdfReviewEventTypes.Exempted => "ACC dikecualikan",
            _ => eventType
        };

        public static string UnresolvedReason(string reason) => reason switch
        {
            MdfUnresolvedReasons.PerformerMissing => "Pelaksana belum ditentukan",
            MdfUnresolvedReasons.AgreementMissing => "Kesepakatan tarif belum ada",
            MdfUnresolvedReasons.RuleMissing => "Aturan persentase belum ada",
            MdfUnresolvedReasons.ContractExpired => "Kontrak kerja sudah berakhir",
            MdfUnresolvedReasons.RoleUnmapped => "Peran belum dipetakan",
            MdfUnresolvedReasons.SourceUnsupported => "Jenis layanan belum didukung",
            _ => reason
        };
    }
}

using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models
{
    /// <summary>
    /// Status review (ACC) dokter atas satu versi draf hasil jasa. Dimensi status ini TERPISAH dari
    /// <see cref="MdfServiceFeeStatuses"/> (Calculated, Verified, Approved, HandedOff) dan tidak pernah mengubahnya.
    /// </summary>
    public static class MdfReviewStatuses
    {
        /// <summary>Menunggu keputusan dokter pada versi berlaku.</summary>
        public const string PendingReview = "PendingReview";

        /// <summary>Dokter menyetujui versi ini.</summary>
        public const string Approved = "Approved";

        /// <summary>Dokter mengajukan sanggahan; ada sanggahan terbuka yang menahan finalisasi.</summary>
        public const string Disputed = "Disputed";

        /// <summary>ACC dikecualikan oleh pejabat berwenang untuk versi ini (beralasan, terbawa ke audit).</summary>
        public const string Exempted = "Exempted";

        /// <summary>Versi ini digantikan versi yang lebih baru karena nominal atau rincian berubah.</summary>
        public const string Superseded = "Superseded";

        public static readonly string[] All = { PendingReview, Approved, Disputed, Exempted, Superseded };
    }

    /// <summary>Jenis kejadian pada riwayat review (append-only).</summary>
    public static class MdfReviewEventTypes
    {
        public const string Requested = "Requested";
        public const string VersionCreated = "VersionCreated";
        public const string Superseded = "Superseded";
        public const string Approved = "Approved";
        public const string Disputed = "Disputed";
        public const string DisputeRejected = "DisputeRejected";
        public const string DisputeCorrected = "DisputeCorrected";
        public const string Exempted = "Exempted";

        public static readonly string[] All =
        {
            Requested, VersionCreated, Superseded, Approved, Disputed, DisputeRejected, DisputeCorrected, Exempted
        };
    }

    /// <summary>Status sanggahan dokter.</summary>
    public static class MdfDisputeStatuses
    {
        public const string Open = "Open";

        /// <summary>Petugas menolak sanggahan dengan alasan; dokter meninjau ulang.</summary>
        public const string Rejected = "Rejected";

        /// <summary>Petugas menyatakan perhitungan sudah dikoreksi; dokter meninjau ulang versi terbaru.</summary>
        public const string Corrected = "Corrected";

        public static readonly string[] All = { Open, Rejected, Corrected };
    }

    /// <summary>
    /// Pengaturan wajib ACC dokter untuk satu periode. Tidak ada baris = ACC tidak wajib (bawaan mati, periode lama tidak terpengaruh).
    /// </summary>
    [Table("MdfDoctorReviewSetting", Schema = "public")]
    public class MdfDoctorReviewSetting : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>FK ke MdfFeePeriod.Id (Restrict). Satu baris aktif per periode.</summary>
        [Required]
        public Guid PeriodId { get; set; }

        /// <summary>True: setiap penerima wajib ACC (atau dikecualikan) sebelum verifikasi dan pengesahan.</summary>
        public bool IsRequired { get; set; }

        /// <summary>Batas waktu ACC (UTC). Lewat batas = terlambat dan muncul di monitoring; TIDAK pernah menyetujui otomatis.</summary>
        public DateTime? DueAt { get; set; }

        [MaxLength(500)]
        public string? Note { get; set; }

        public Guid RowVersion { get; set; } = Guid.NewGuid();

        public MdfFeePeriod? Period { get; set; }
    }

    /// <summary>
    /// Review (ACC) dokter atas satu versi draf hasil jasa satu penerima pada satu periode. Kuncinya
    /// (PeriodId, PayeeType, PayeeReferenceId, VersionNo) — BUKAN MdfServiceFee.Id — karena hitung ulang periode
    /// menghapus lunak dan membuat ulang MdfServiceFee dengan Id baru.
    /// </summary>
    [Table("MdfServiceFeeReview", Schema = "public")]
    public class MdfServiceFeeReview : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid PeriodId { get; set; }

        /// <summary>Doctor atau Workforce (MdfPayeeTypes).</summary>
        [Required]
        [MaxLength(30)]
        public string PayeeType { get; set; } = MdfPayeeTypes.Doctor;

        /// <summary>Rujukan polimorfik ke MstDoctor atau MstWorkforceProfile. Tanpa FK database.</summary>
        [Required]
        public Guid PayeeReferenceId { get; set; }

        /// <summary>Nomor versi draf, mulai 1, naik setiap nilai atau rincian berubah.</summary>
        public int VersionNo { get; set; } = 1;

        /// <summary>SHA-256 (hex) dari nilai dan rincian yang berpengaruh pada nominal; dasar deteksi perubahan versi.</summary>
        [Required]
        [MaxLength(64)]
        public string ContentHash { get; set; } = string.Empty;

        /// <summary>Salinan nilai pada saat versi dibuat (bukti historis; bukan sumber nominal pembayaran).</summary>
        public decimal GrossAmount { get; set; }
        public decimal AdjustmentAmount { get; set; }
        public decimal FinalAmount { get; set; }

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = MdfReviewStatuses.PendingReview;

        /// <summary>True hanya untuk versi terbaru per penerima per periode.</summary>
        public bool IsCurrent { get; set; } = true;

        public DateTime RequestedAt { get; set; }

        /// <summary>Salinan batas waktu ACC saat versi dibuat (UTC).</summary>
        public DateTime? DueAt { get; set; }

        public DateTime? DecidedAt { get; set; }

        /// <summary>Pengguna yang memutuskan (dokter, atau pejabat pemberi pengecualian).</summary>
        public Guid? DecidedBy { get; set; }

        [MaxLength(1000)]
        public string? DecisionReason { get; set; }

        public Guid RowVersion { get; set; } = Guid.NewGuid();

        public MdfFeePeriod? Period { get; set; }
        public ICollection<MdfServiceFeeReviewEvent> Events { get; set; } = new List<MdfServiceFeeReviewEvent>();
        public ICollection<MdfServiceFeeDispute> Disputes { get; set; } = new List<MdfServiceFeeDispute>();
    }

    /// <summary>Riwayat keputusan review (append-only): identitas aktor, waktu, versi, jenis kejadian, dan alasan.</summary>
    [Table("MdfServiceFeeReviewEvent", Schema = "public")]
    public class MdfServiceFeeReviewEvent : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid ReviewId { get; set; }

        [Required]
        public Guid PeriodId { get; set; }

        [Required]
        [MaxLength(30)]
        public string PayeeType { get; set; } = MdfPayeeTypes.Doctor;

        [Required]
        public Guid PayeeReferenceId { get; set; }

        public int VersionNo { get; set; }

        [Required]
        [MaxLength(30)]
        public string EventType { get; set; } = MdfReviewEventTypes.Requested;

        /// <summary>Pengguna pelaku; Guid.Empty untuk kejadian sistem.</summary>
        public Guid ActorUserId { get; set; }

        public DateTime OccurredAt { get; set; }

        [MaxLength(1000)]
        public string? Reason { get; set; }

        public MdfServiceFeeReview? Review { get; set; }
    }

    /// <summary>Sanggahan dokter atas satu versi draf. Sanggahan Open menahan verifikasi dan pengesahan periode.</summary>
    [Table("MdfServiceFeeDispute", Schema = "public")]
    public class MdfServiceFeeDispute : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid ReviewId { get; set; }

        [Required]
        public Guid PeriodId { get; set; }

        [Required]
        [MaxLength(30)]
        public string PayeeType { get; set; } = MdfPayeeTypes.Doctor;

        [Required]
        public Guid PayeeReferenceId { get; set; }

        public int VersionNo { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Reason { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = MdfDisputeStatuses.Open;

        public Guid RaisedBy { get; set; }

        public DateTime RaisedAt { get; set; }

        public Guid? ResolvedBy { get; set; }

        public DateTime? ResolvedAt { get; set; }

        [MaxLength(1000)]
        public string? ResolutionNote { get; set; }

        public Guid RowVersion { get; set; } = Guid.NewGuid();

        public MdfServiceFeeReview? Review { get; set; }
    }
}

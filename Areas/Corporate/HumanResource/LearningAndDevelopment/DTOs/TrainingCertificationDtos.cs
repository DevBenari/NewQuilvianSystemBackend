using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.DTOs
{
    public class IssueCertificateRequestDto
    {
        [Required(ErrorMessage = "TrainingParticipantId wajib diisi.")]
        public Guid TrainingParticipantId { get; set; }

        public Guid? CertificationTypeId { get; set; }

        public int ValidityYears { get; set; } = 3;

        /// <summary>Kosong = "Bagian Pendidikan dan Pelatihan {nama situs utama RS}".</summary>
        [MaxLength(250)]
        public string? IssuerName { get; set; }

        [MaxLength(1000)]
        public string? CertificateFilePath { get; set; }

        public decimal CreditPointEarned { get; set; } = 2.0m;

        [MaxLength(1000)]
        public string? Notes { get; set; }
    }

    /// <summary>
    /// PLAN-REPAIR-014 M17: peserta satu sesi beserta status kelulusan dan sertifikatnya, sumber tombol
    /// "Terbitkan Sertifikat" di layar Asesmen (POST issue membutuhkan TrainingParticipantId).
    /// </summary>
    public class TrainingCertificateCandidateDto
    {
        public Guid TrainingParticipantId { get; set; }
        public Guid WorkforceProfileId { get; set; }
        public string StaffName { get; set; } = string.Empty;
        public string ParticipantStatus { get; set; } = string.Empty;
        public bool IsPassed { get; set; }
        public decimal? BestScore { get; set; }
        public Guid? CertificateId { get; set; }
        public string? CertificateNumber { get; set; }
        public DateTime? IssuedDate { get; set; }
        public DateTime? ExpiredDate { get; set; }
    }

    public class TrainingCertificateDto
    {
        public Guid Id { get; set; }
        public Guid TrainingParticipantId { get; set; }
        public Guid WorkforceProfileId { get; set; }
        public string? StaffName { get; set; }
        public string TrainingSessionName { get; set; } = string.Empty;
        public string CertificateNumber { get; set; } = string.Empty;
        public DateTime IssuedDate { get; set; }
        public DateTime? ExpiredDate { get; set; }
        public string? IssuerName { get; set; }
        public string? CertificateFilePath { get; set; }
        public string? FileChecksum { get; set; }
        public string? VerificationUrl { get; set; }
        public bool IsVerified { get; set; }
        public Guid? TrainingRecordId { get; set; }
        public bool IsSyncedToEdossier { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

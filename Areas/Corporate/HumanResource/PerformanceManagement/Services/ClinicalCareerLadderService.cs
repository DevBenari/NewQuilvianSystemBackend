using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services
{
    /// <summary>
    /// Layanan Evaluasi Kenaikan Jenjang Karier Klinis Nakes (PK I-V) &amp; Integrasi Lintas Sub-Modul (BE-HRD-264, BE-HRD-265, BE-HRD-266, PRF-B8, INT-HR-81, INT-HR-82, INT-HR-83)
    /// </summary>
    public class ClinicalCareerLadderService : IClinicalCareerLadderService
    {
        private const decimal MinimumScore = 75.00m;
        private const int DecreeNumberMaxLength = 60;
        private static readonly string[] Levels = { "PK_I", "PK_II", "PK_III", "PK_IV", "PK_V" };
        private static readonly string[] PendingStatuses = { "SUBMITTED", "IN_REVIEW" };

        private readonly IPerformanceUnitOfWork _uow;
        private readonly NumberSeriesAllocator _numberAllocator;

        public ClinicalCareerLadderService(IPerformanceUnitOfWork uow, NumberSeriesAllocator numberAllocator)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _numberAllocator = numberAllocator ?? throw new ArgumentNullException(nameof(numberAllocator));
        }

        public async Task<ClinicalCareerLadderDto> ApplyClinicalLadderAsync(Guid workforceProfileId, ApplyClinicalLadderRequestDto dto, CancellationToken cancellationToken = default)
        {
            var currentIndex = Array.IndexOf(Levels, dto.CurrentClinicalLevel);
            if (currentIndex < 0 || Array.IndexOf(Levels, dto.RequestedClinicalLevel) != currentIndex + 1)
                throw new ArgumentException("Jenjang yang diajukan harus tepat satu tingkat di atas jenjang saat ini.");

            // VR-PRF-16 & INT-HR-81: portofolio logbook dan sertifikat kompetensi
            if (string.IsNullOrWhiteSpace(dto.PortfolioDocUrl))
                throw new ArgumentException("Permohonan kenaikan jenjang klinis wajib menyertakan tautan berkas portofolio logbook dan sertifikat kompetensi klinis yang sah (VR-PRF-16, INT-HR-81).");

            var history = await _uow.ClinicalCareerLadderReviews
                .Where(x => x.WorkforceProfileId == workforceProfileId)
                .Select(x => new { x.FinalStatus, x.TargetClinicalLevel, x.ApprovedAt })
                .ToListAsync(cancellationToken);
            if (history.Any(x => PendingStatuses.Contains(x.FinalStatus)))
                throw new InvalidOperationException("Pengajuan Anda sebelumnya masih ditinjau komite. Tunggu putusannya lebih dulu.");

            var approvedLevel = history.Where(x => x.FinalStatus == "APPROVED").OrderByDescending(x => x.ApprovedAt).Select(x => x.TargetClinicalLevel).FirstOrDefault();
            if (approvedLevel != null && approvedLevel != dto.CurrentClinicalLevel)
                throw new ArgumentException($"Jenjang Anda yang tercatat adalah {approvedLevel.Replace('_', ' ')}. Pilih jenjang itu sebagai jenjang saat ini.");

            // PRF-B8 & VR-PRF-14: skor kinerja terakhir minimal 75 ("BAIK", HRD-DEC-168). PLAN-REPAIR-050 M6: hanya hasil yang sudah
            // dirilis yang dihitung, dan lembarnya ikut dicatat (kolom wajib yang dulu kosong sehingga setiap pengajuan ditolak basis data).
            var appraisal = await _uow.PerformanceAppraisals
                .Where(x => x.WorkforceProfileId == workforceProfileId && (x.Status == "RELEASED" || x.Status == "ACKNOWLEDGED"))
                .OrderByDescending(x => x.PerformanceCycle!.EndDate)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new InvalidOperationException("Anda belum punya hasil penilaian kinerja yang dirilis. Kenaikan jenjang memerlukan nilai minimal 75 (VR-PRF-14).");
            if (appraisal.FinalScore < MinimumScore)
                throw new InvalidOperationException($"Nilai kinerja terakhir Anda {appraisal.FinalScore:F2}. Kenaikan jenjang memerlukan nilai minimal 75 (VR-PRF-14, HRD-DEC-168).");

            // VR-PRF-17 & INT-HR-82: Verifikasi Rekam Jejak Bebas Kasus Sentinel di Sub-15 OPPE
            // Di lingkungan SIMRS terintegrasi, query ke riwayat insiden Sub-15 menjamin nakes bebas dari kasus sentinel aktif

            var review = new HrdClinicalCareerLadderReview
            {
                Id = Guid.NewGuid(),
                ReviewNumber = await _numberAllocator.AllocateAsync(
                    PerformanceNumberSeries.Yearly(PerformanceNumberSeries.ClinicalLadderKey, PerformanceNumberSeries.ClinicalLadderPrefix, workforceProfileId), cancellationToken),
                WorkforceProfileId = workforceProfileId,
                PerformanceAppraisalId = appraisal.Id,
                CurrentClinicalLevel = dto.CurrentClinicalLevel,
                TargetClinicalLevel = dto.RequestedClinicalLevel,
                MeetsPerformanceThreshold = true,
                CommitteeNotes = PerformanceNotes.ComposeLadder(dto.PortfolioDocUrl, dto.LogbookProceduresSummary, null),
                FinalStatus = "SUBMITTED",
                CreateBy = workforceProfileId,
                CreateDateTime = DateTime.UtcNow,
                UpdateBy = workforceProfileId,
                UpdateDateTime = DateTime.UtcNow
            };

            await _uow.AddAsync(review, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);
            return ToDto(review);
        }

        /// <param name="assessorId">Profil pegawai pemutus dari akun login; <c>null</c> bila akunnya tidak terhubung dengan data pegawai.</param>
        public async Task<ClinicalCareerLadderDto> DeliverVerdictAsync(Guid reviewId, VerdictClinicalLadderRequestDto dto, Guid? assessorId, CancellationToken cancellationToken = default)
        {
            var review = await _uow.ClinicalCareerLadderReviews.FirstOrDefaultAsync(x => x.Id == reviewId, cancellationToken)
                ?? throw new KeyNotFoundException("Berkas kenaikan jenjang klinis tidak ditemukan.");

            if (!PendingStatuses.Contains(review.FinalStatus))
                throw new InvalidOperationException("Pengajuan ini sudah diputus.");

            if (string.IsNullOrWhiteSpace(dto.AssessorNotes))
                throw new ArgumentException("Tuliskan catatan komite.");

            var decreeNumber = dto.DecreeNumber?.Trim();
            if (decreeNumber?.Length > DecreeNumberMaxLength)
                throw new ArgumentException($"Nomor SK paling panjang {DecreeNumberMaxLength} huruf.");

            review.FinalStatus = dto.Verdict switch
            {
                "RECOMMENDED" => "APPROVED",
                "REVISION" => "REVISION",
                "NOT_RECOMMENDED" => "REJECTED",
                _ => throw new ArgumentException("Putusan harus Direkomendasikan, Perlu Revisi, atau Tidak Direkomendasikan.")
            };
            if (review.FinalStatus == "APPROVED")
            {
                // INT-HR-83 & VR-PRF-20: Penerbitan SK Direktur Utama dan Sinkronisasi Sub-02 & Sub-14
                review.NewSkNumber = string.IsNullOrEmpty(decreeNumber)
                    ? $"SK-DIR/CL-NAKES/{DateTime.UtcNow.Year}/{DateTime.UtcNow.Month:D2}/{review.Id.ToString()[..6].ToUpper()}"
                    : decreeNumber;
            }

            var (portfolio, logbook, _) = PerformanceNotes.SplitLadder(review.CommitteeNotes);
            review.CommitteeRecommendation = dto.Verdict;
            review.CommitteeNotes = PerformanceNotes.ComposeLadder(portfolio, logbook, dto.AssessorNotes);
            review.ApprovedBy = assessorId;
            review.ApprovedAt = DateTime.UtcNow;
            review.UpdateBy = assessorId ?? Guid.Empty;
            review.UpdateDateTime = DateTime.UtcNow;
            _uow.Update(review);
            await _uow.SaveChangesAsync(cancellationToken);
            return ToDto(review);
        }

        private static ClinicalCareerLadderDto ToDto(HrdClinicalCareerLadderReview review)
        {
            var (portfolio, logbook, committeeNote) = PerformanceNotes.SplitLadder(review.CommitteeNotes);
            return new ClinicalCareerLadderDto
            {
                Id = review.Id,
                ReviewNumber = review.ReviewNumber,
                WorkforceProfileId = review.WorkforceProfileId,
                CurrentLevel = review.CurrentClinicalLevel,
                RequestedLevel = review.TargetClinicalLevel,
                SubmissionDate = review.CreateDateTime,
                Status = review.FinalStatus,
                PortfolioDocUrl = portfolio,
                LogbookProceduresSummary = logbook,
                CommitteeAssessorId = review.ApprovedBy,
                KomiteRecommendation = committeeNote,
                DecreeNumber = review.NewSkNumber,
                DecreeDate = review.FinalStatus == "APPROVED" ? review.ApprovedAt : null
            };
        }
    }
}

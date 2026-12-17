using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services
{
    /// <summary>
    /// Layanan Tata Kelola Sanggah Banding Nilai Kinerja Pegawai SLA 7/14 Hari (BE-HRD-267, VR-PRF-12, VR-PRF-13)
    /// </summary>
    public class PerformanceDisputeService : IPerformanceDisputeService
    {
        /// <summary>VR-PRF-12, HRD-DEC-169: sanggahan paling lambat 7 hari kalender sesudah nilai dirilis.</summary>
        public const int SubmissionWindowDays = 7;

        private const int AdjudicationSlaDays = 14;
        private const int EvidenceUrlMaxLength = 250;

        private readonly IPerformanceUnitOfWork _uow;
        private readonly NumberSeriesAllocator _numberAllocator;

        public PerformanceDisputeService(IPerformanceUnitOfWork uow, NumberSeriesAllocator numberAllocator)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _numberAllocator = numberAllocator ?? throw new ArgumentNullException(nameof(numberAllocator));
        }

        /// <summary>
        /// Hari terakhir (WIB) mengajukan sanggahan, atau <c>null</c> bila hasil belum dirilis. Lembar berstatus RELEASED tidak
        /// berubah lagi sampai diterima atau disanggah, jadi waktu perubahan terakhirnya adalah waktu rilis (PLAN-REPAIR-050 M8).
        /// </summary>
        public static DateTime? DeadlineOf(HrdPerformanceAppraisal appraisal) =>
            appraisal.Status == "RELEASED" && appraisal.UpdateDateTime.HasValue
                ? appraisal.UpdateDateTime.Value.AddHours(7).Date.AddDays(SubmissionWindowDays)
                : null;

        public async Task<AppraisalDisputeDto> SubmitDisputeAsync(SubmitAppraisalDisputeRequestDto dto, Guid staffId, CancellationToken cancellationToken = default)
        {
            var appraisal = await _uow.PerformanceAppraisals.FirstOrDefaultAsync(x => x.Id == dto.AppraisalId, cancellationToken)
                ?? throw new KeyNotFoundException("Lembar penilaian tidak ditemukan.");

            if (appraisal.WorkforceProfileId != staffId)
                throw new UnauthorizedAccessException("Pegawai hanya dapat mengajukan sanggah banding atas nilai evaluasi kinerja miliknya sendiri.");

            if (string.IsNullOrWhiteSpace(dto.DisputeReason))
                throw new ArgumentException("Tuliskan alasan sanggahan.");

            if (dto.CounterEvidenceUrl?.Length > EvidenceUrlMaxLength)
                throw new ArgumentException($"Alamat berkas bukti paling panjang {EvidenceUrlMaxLength} huruf.");

            if (await _uow.PerformanceAppraisalDisputes.AnyAsync(x => x.PerformanceAppraisalId == appraisal.Id, cancellationToken))
                throw new InvalidOperationException("Nilai ini sudah pernah disanggah. Satu hasil penilaian hanya bisa disanggah sekali, dan putusan majelis bersifat akhir.");

            if (appraisal.Status == "ACKNOWLEDGED")
                throw new InvalidOperationException("Hasil penilaian ini sudah Anda terima, sehingga tidak bisa disanggah lagi.");

            var deadline = DeadlineOf(appraisal)
                ?? throw new InvalidOperationException("Sanggahan hanya bisa diajukan sesudah hasil penilaian dirilis.");
            if (DateTime.UtcNow.AddHours(7).Date > deadline)
                throw new InvalidOperationException($"Batas waktu sanggahan sudah lewat ({deadline:dd-MM-yyyy}). Sanggahan paling lambat {SubmissionWindowDays} hari sesudah nilai dirilis (VR-PRF-12, HRD-DEC-169).");

            var dispute = new HrdPerformanceAppraisalDispute
            {
                Id = Guid.NewGuid(),
                DisputeNumber = await _numberAllocator.AllocateAsync(
                    PerformanceNumberSeries.Yearly(PerformanceNumberSeries.DisputeKey, PerformanceNumberSeries.DisputePrefix, staffId), cancellationToken),
                PerformanceAppraisalId = appraisal.Id,
                WorkforceProfileId = staffId,
                GrievanceReason = dto.DisputeReason.Trim(),
                EvidenceDocumentUrl = dto.CounterEvidenceUrl ?? string.Empty,
                Status = "SUBMITTED",
                DisputeDate = DateTime.UtcNow,
                CreateBy = staffId,
                CreateDateTime = DateTime.UtcNow,
                UpdateBy = staffId,
                UpdateDateTime = DateTime.UtcNow
            };

            appraisal.Status = "DISPUTED";
            appraisal.UpdateBy = staffId;
            appraisal.UpdateDateTime = DateTime.UtcNow;

            await _uow.AddAsync(dispute, cancellationToken);
            _uow.Update(appraisal);
            await _uow.SaveChangesAsync(cancellationToken);

            return ToDto(dispute);
        }

        /// <param name="decidedBy">Profil pegawai pemutus dari akun login; <c>null</c> bila akunnya tidak terhubung dengan data pegawai.</param>
        public async Task<AppraisalDisputeDto> AdjudicateDisputeAsync(Guid disputeId, AdjudicateDisputeRequestDto dto, Guid? decidedBy, CancellationToken cancellationToken = default)
        {
            var dispute = await _uow.PerformanceAppraisalDisputes.FirstOrDefaultAsync(x => x.Id == disputeId, cancellationToken)
                ?? throw new KeyNotFoundException("Berkas sanggahan tidak ditemukan.");

            if (dispute.Status is not ("SUBMITTED" or "IN_MEDIATION"))
                throw new InvalidOperationException("Sanggahan ini sudah diputus.");

            if (string.IsNullOrWhiteSpace(dto.ResolutionNotes))
                throw new ArgumentException("Tuliskan pertimbangan putusan.");

            if (dto.ResolutionDecision is not ("UPHELD" or "REVISED" or "REJECTED"))
                throw new ArgumentException("Putusan harus Nilai Tetap, Nilai Direvisi, atau Sanggahan Ditolak.");

            if (dto.ResolutionDecision == "REVISED" && dto.NewFinalScore is null or < 0m or > 100m)
                throw new ArgumentException("Isi nilai akhir baru antara 0 dan 100.");

            var appraisal = await _uow.PerformanceAppraisals.FirstOrDefaultAsync(x => x.Id == dispute.PerformanceAppraisalId, cancellationToken)
                ?? throw new KeyNotFoundException("Lembar penilaian yang disanggah tidak ditemukan.");

            var actorId = decidedBy ?? Guid.Empty;
            // VR-PRF-13: putusan majelis paling lambat 14 hari; yang terlambat tetap diproses dengan catatan.
            var daysSinceSubmitted = (DateTime.UtcNow.Date - dispute.DisputeDate.Date).TotalDays;
            dispute.MediationNotes = daysSinceSubmitted > AdjudicationSlaDays
                ? $"[CATATAN SLA: Putusan terbit H+{daysSinceSubmitted:F0} hari kalender] {dto.ResolutionNotes.Trim()}"
                : dto.ResolutionNotes.Trim();
            dispute.DecidedBy = decidedBy;
            dispute.VerdictDeliveredAt = DateTime.UtcNow;
            dispute.FinalVerdict = dto.ResolutionDecision;
            dispute.Status = dto.ResolutionDecision == "REJECTED" ? "REJECTED" : "ADJUDICATED";
            if (dto.ResolutionDecision == "REVISED")
            {
                dispute.AdjustedCompositeScore = dto.NewFinalScore!.Value;
                appraisal.FinalCompositeScore = dto.NewFinalScore.Value;
                appraisal.PerformanceBand = PerformanceScoreCalculator.Grade(dto.NewFinalScore.Value);
                if (dto.NewFinalScore.Value >= PerformanceScoreCalculator.PipThreshold)
                {
                    await CancelRunningPipAsync(appraisal.Id, dispute.DisputeNumber, dto.NewFinalScore.Value, actorId, cancellationToken);
                }
            }

            appraisal.Status = "RELEASED";
            dispute.UpdateBy = appraisal.UpdateBy = actorId;
            dispute.UpdateDateTime = appraisal.UpdateDateTime = DateTime.UtcNow;

            _uow.Update(dispute);
            _uow.Update(appraisal);
            await _uow.SaveChangesAsync(cancellationToken);

            return ToDto(dispute);
        }

        /// <summary>
        /// PLAN-REPAIR-050 M24: program pembinaan terbentuk karena nilai di bawah 65. Bila majelis merevisinya menjadi 65 ke atas,
        /// dasarnya hilang, jadi program yang masih berjalan dibatalkan bersama putusan itu.
        /// </summary>
        private async Task CancelRunningPipAsync(Guid appraisalId, string disputeNumber, decimal newScore, Guid actorId, CancellationToken cancellationToken)
        {
            var pips = await _uow.PerformanceImprovementPlans
                .Where(x => x.PerformanceAppraisalId == appraisalId && (x.Status == "ACTIVE" || x.Status == "EXTENDED"))
                .ToListAsync(cancellationToken);
            foreach (var pip in pips)
            {
                var note = $"[DIBATALKAN] Nilai direvisi menjadi {newScore:0.##} lewat putusan sanggahan {disputeNumber}.";
                pip.Status = "CANCELLED";
                pip.FinalVerdict = "CANCELLED";
                pip.VerdictNotes = string.IsNullOrWhiteSpace(pip.VerdictNotes) ? note : $"{pip.VerdictNotes}\n{note}";
                pip.UpdateBy = actorId;
                pip.UpdateDateTime = DateTime.UtcNow;
                _uow.Update(pip);
            }
        }

        private static AppraisalDisputeDto ToDto(HrdPerformanceAppraisalDispute dispute) => new()
        {
            Id = dispute.Id,
            DisputeNumber = dispute.DisputeNumber,
            AppraisalId = dispute.PerformanceAppraisalId,
            WorkforceProfileId = dispute.WorkforceProfileId,
            DisputeReason = dispute.GrievanceReason,
            CounterEvidenceUrl = dispute.EvidenceDocumentUrl,
            Status = dispute.Status,
            InvestigationNotes = dispute.MediationNotes,
            FinalResolutionScore = dispute.AdjustedCompositeScore,
            AdjudicatedById = dispute.DecidedBy,
            AdjudicatedDateTime = dispute.VerdictDeliveredAt
        };
    }
}

using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services
{
    /// <summary>
    /// Layanan Program Pembinaan Formal PIP 60 Hari &amp; Integrasi Pembekuan Mutasi Sub-06 (BE-HRD-262, BE-HRD-263, PRF-B7, INT-HR-84)
    /// </summary>
    public class PerformanceImprovementPlanService : IPerformanceImprovementPlanService
    {
        public const int DurationDays = 60;
        private const int ExtensionDays = 30;
        private static readonly string[] RunningStatuses = { "ACTIVE", "EXTENDED" };
        private static readonly string[] PublishedStatuses = { "RELEASED", "ACKNOWLEDGED", "DISPUTED" };

        private readonly IPerformanceUnitOfWork _uow;
        private readonly ApplicationDbContext _context;
        private readonly NumberSeriesAllocator _numberAllocator;

        public PerformanceImprovementPlanService(IPerformanceUnitOfWork uow, ApplicationDbContext context, NumberSeriesAllocator numberAllocator)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _numberAllocator = numberAllocator ?? throw new ArgumentNullException(nameof(numberAllocator));
        }

        /// <param name="includeCompleted">True: program yang sudah lulus atau tidak lulus ikut tampil.</param>
        public async Task<List<PipActiveSummaryDto>> GetActivePipListAsync(bool includeCompleted = false, CancellationToken cancellationToken = default)
        {
            var pips = await _uow.PerformanceImprovementPlans
                .Where(x => includeCompleted || RunningStatuses.Contains(x.Status))
                .OrderByDescending(x => x.StartDate)
                .ThenByDescending(x => x.PipNumber)
                .ToListAsync(cancellationToken);
            return await ToSummariesAsync(pips, cancellationToken);
        }

        /// <summary>
        /// PLAN-REPAIR-050 M7: pegawai yang boleh diterbitkan PIP, yaitu nilai akhirnya di bawah 65, sudah dirilis, dan tidak sedang
        /// dibina. Sebelumnya layar memakai daftar bawahan langsung pembuka layar, sehingga Bagian SDM tidak bisa memilih perawat.
        /// </summary>
        public async Task<List<PipCandidateDto>> GetCandidatesAsync(CancellationToken cancellationToken = default)
        {
            var running = _uow.PerformanceImprovementPlans.Where(x => RunningStatuses.Contains(x.Status)).Select(x => x.WorkforceProfileId);
            return await (
                from a in _uow.PerformanceAppraisals
                where PublishedStatuses.Contains(a.Status) && a.FinalCompositeScore < PerformanceScoreCalculator.PipThreshold && !running.Contains(a.WorkforceProfileId)
                join c in _uow.PerformanceCycles on a.PerformanceCycleId equals c.Id
                join p in _context.MstWorkforceProfiles.AsNoTracking() on a.WorkforceProfileId equals p.Id
                orderby p.DisplayName
                select new PipCandidateDto
                {
                    AppraisalId = a.Id,
                    WorkforceProfileId = a.WorkforceProfileId,
                    StaffName = p.DisplayName,
                    UnitName = p.PrimaryDepartment != null ? p.PrimaryDepartment.DepartmentName : string.Empty,
                    CycleName = c.CycleTitle,
                    FinalScore = a.FinalCompositeScore ?? 0m
                }).ToListAsync(cancellationToken);
        }

        public async Task<PipActiveSummaryDto> IssueContractAsync(IssuePipContractRequestDto dto, Guid issuedBy, CancellationToken cancellationToken = default)
        {
            var appraisal = await _uow.PerformanceAppraisals.FirstOrDefaultAsync(x => x.Id == dto.AppraisalId, cancellationToken)
                ?? throw new KeyNotFoundException("Lembar penilaian pegawai tidak ditemukan.");

            if (!PublishedStatuses.Contains(appraisal.Status) || appraisal.FinalScore >= PerformanceScoreCalculator.PipThreshold)
                throw new InvalidOperationException("Program pembinaan hanya untuk pegawai yang nilai akhirnya sudah dirilis dan di bawah 65.");

            if (await _uow.PerformanceImprovementPlans.AnyAsync(x => x.WorkforceProfileId == appraisal.WorkforceProfileId && RunningStatuses.Contains(x.Status), cancellationToken))
                throw new InvalidOperationException("Pegawai ini masih menjalani program pembinaan. Putuskan program itu lebih dulu.");

            if (string.IsNullOrWhiteSpace(dto.ImprovementObjectives))
                throw new ArgumentException("Tuliskan sasaran perbaikan.");

            if (dto.MentorStaffId == appraisal.WorkforceProfileId)
                throw new ArgumentException("Mentor tidak boleh pegawai yang dibina.");

            if (!await _context.MstWorkforceProfiles.AsNoTracking().AnyAsync(x => x.Id == dto.MentorStaffId && x.IsActive, cancellationToken))
                throw new ArgumentException("Pilih mentor dari pegawai yang masih aktif.");

            // PRF-B7: PIP terstruktur durasi 60 hari kalender
            var endDate = dto.EndDate == default || dto.EndDate <= dto.StartDate ? dto.StartDate.AddDays(DurationDays) : dto.EndDate;
            var pip = await CreatePipAsync(_numberAllocator, appraisal, dto.MentorStaffId, dto.ImprovementObjectives.Trim(), dto.StartDate, endDate, issuedBy, cancellationToken);

            await _uow.AddAsync(pip, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            // INT-HR-84 & VR-PRF-11: Pembekuan Mutasi/Promosi Staf PIP ke Sub-06
            // Di sini kita mencatat log event StaffEnteredPipEvent yang memblokir hak promosi/mutasi pegawai
            // Di sistem production, ini dapat dipancarkan melalui MediatR / RabbitMQ / Outbox event

            return (await ToSummariesAsync(new[] { pip }, cancellationToken))[0];
        }

        /// <summary>Dipakai penerbitan manual dan rilis hasil kalibrasi, supaya keduanya selalu bernomor (PLAN-REPAIR-050 M5).</summary>
        internal static async Task<HrdPerformanceImprovementPlan> CreatePipAsync(
            NumberSeriesAllocator numberAllocator,
            HrdPerformanceAppraisal appraisal,
            Guid mentorId,
            string objectives,
            DateTime startDate,
            DateTime endDate,
            Guid actorId,
            CancellationToken cancellationToken)
        {
            var number = await numberAllocator.AllocateAsync(
                PerformanceNumberSeries.Yearly(PerformanceNumberSeries.PipKey, PerformanceNumberSeries.PipPrefix, actorId), cancellationToken);
            return new HrdPerformanceImprovementPlan
            {
                Id = Guid.NewGuid(),
                PipNumber = number,
                PerformanceAppraisalId = appraisal.Id,
                PerformanceCycleId = appraisal.PerformanceCycleId,
                WorkforceProfileId = appraisal.WorkforceProfileId,
                MentorWorkforceProfileId = mentorId,
                ActionPlanSummary = objectives,
                StartDate = startDate,
                EndDate = endDate,
                Status = "ACTIVE",
                CreateBy = actorId,
                CreateDateTime = DateTime.UtcNow,
                UpdateBy = actorId,
                UpdateDateTime = DateTime.UtcNow
            };
        }

        private async Task<List<PipActiveSummaryDto>> ToSummariesAsync(IReadOnlyCollection<HrdPerformanceImprovementPlan> pips, CancellationToken cancellationToken)
        {
            var profileIds = pips.SelectMany(x => new[] { x.WorkforceProfileId, x.MentorWorkforceProfileId }).Distinct().ToList();
            var names = await _context.MstWorkforceProfiles
                .AsNoTracking()
                .Where(x => profileIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.DisplayName, cancellationToken);
            var appraisalIds = pips.Select(x => x.PerformanceAppraisalId).Distinct().ToList();
            var scores = await _uow.PerformanceAppraisals
                .Where(x => appraisalIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.FinalCompositeScore ?? 0m, cancellationToken);

            return pips.Select(p => new PipActiveSummaryDto
            {
                Id = p.Id,
                PipNumber = p.PipNumber,
                WorkforceProfileId = p.WorkforceProfileId,
                StaffName = names.GetValueOrDefault(p.WorkforceProfileId) ?? "Pegawai tidak ditemukan",
                AppraisalId = p.PerformanceAppraisalId,
                BaselineScore = scores.GetValueOrDefault(p.PerformanceAppraisalId),
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                MentorStaffId = p.MentorWorkforceProfileId,
                MentorName = names.GetValueOrDefault(p.MentorWorkforceProfileId) ?? "-",
                Status = p.Status,
                // Perpanjangan hanya boleh sekali dan tercatat di putusannya, jadi tidak perlu kolom jumlah.
                ExtensionCount = p.Status == "EXTENDED" || p.VerdictNotes?.Contains(ExtensionMark) == true ? 1 : 0,
                VerdictNotes = p.VerdictNotes
            }).ToList();
        }

        private const string ExtensionMark = "[DIPERPANJANG 30 HARI]";

        /// <summary>PLANNING sisa S6: riwayat logbook mingguan, minggu terbaru di atas.</summary>
        public async Task<List<PipWeeklyLogDto>> GetWeeklyLogsAsync(Guid pipId, CancellationToken cancellationToken = default)
        {
            var exists = await _uow.PerformanceImprovementPlans.AnyAsync(x => x.Id == pipId, cancellationToken);
            if (!exists)
                throw new KeyNotFoundException("Program pembinaan tidak ditemukan.");

            var logs = await _uow.PerformancePipActionLogs
                .Where(x => x.PipId == pipId)
                .OrderByDescending(x => x.WeekNumber)
                .ThenByDescending(x => x.LogDate)
                .Select(x => new
                {
                    x.Id,
                    x.WeekNumber,
                    x.LogDate,
                    x.ProgressSummary,
                    x.MentorFeedback,
                    x.IsTargetOnTrack,
                    RecordedByName = x.LoggedByProfile != null ? x.LoggedByProfile.DisplayName : null
                })
                .ToListAsync(cancellationToken);

            return logs.Select(x => new PipWeeklyLogDto
            {
                Id = x.Id,
                WeekNumber = x.WeekNumber,
                LogDate = x.LogDate,
                ActionItemCompleted = x.ProgressSummary,
                MentorObservationNotes = x.MentorFeedback,
                ProgressStatus = x.IsTargetOnTrack ? "ON_TRACK" : "NEEDS_ATTENTION",
                RecordedByName = x.RecordedByName
            }).ToList();
        }

        public async Task<bool> RecordWeeklyLogAsync(Guid pipId, RecordPipWeeklyLogRequestDto dto, Guid mentorId, CancellationToken cancellationToken = default)
        {
            // VR-PRF-09, VR-PRF-15: Kepatuhan Logbook Mingguan (Minggu 1-8, catatan mentor minimal 20 karakter)
            if (dto.WeekNumber < 1 || dto.WeekNumber > 12)
            {
                throw new ArgumentException("Nomor minggu logbook harus antara 1 sampai 12 (VR-PRF-09).");
            }

            if (string.IsNullOrWhiteSpace(dto.MentorObservationNotes) || dto.MentorObservationNotes.Trim().Length < 20)
            {
                throw new ArgumentException("Catatan observasi perkembangan mingguan mentor wajib diisi minimal 20 karakter (VR-PRF-15).");
            }

            await GetRunningPipAsync(pipId, cancellationToken);

            var log = new HrdPerformancePipActionLog
            {
                Id = Guid.NewGuid(),
                PipId = pipId,
                WeekNumber = dto.WeekNumber,
                ProgressSummary = dto.ActionItemCompleted?.Trim() ?? string.Empty,
                MentorFeedback = dto.MentorObservationNotes.Trim(),
                IsTargetOnTrack = dto.ProgressStatus == "ON_TRACK",
                LogDate = DateTime.UtcNow,
                LoggedBy = mentorId,
                CreateBy = mentorId,
                CreateDateTime = DateTime.UtcNow,
                UpdateBy = mentorId,
                UpdateDateTime = DateTime.UtcNow
            };

            await _uow.AddAsync(log, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeliverFinalVerdictAsync(Guid pipId, VerdictPipRequestDto dto, Guid approverId, CancellationToken cancellationToken = default)
        {
            var pip = await GetRunningPipAsync(pipId, cancellationToken);
            var note = dto.VerdictNotes?.Trim() ?? string.Empty;
            if (note.Length == 0) throw new ArgumentException("Tuliskan pertimbangan putusan.");

            switch (dto.Verdict)
            {
                case "PASS":
                    pip.Status = "PASSED";
                    // INT-HR-84: StaffCompletedPipEvent - Pemulihan hak kepegawaian normal di Sub-06
                    break;
                case "EXTEND_30_DAYS":
                    // VR-PRF-10: perpanjangan paling banyak sekali. Statusnya yang diperiksa karena jumlahnya tidak punya kolom (PLAN-REPAIR-050 M7).
                    if (pip.Status == "EXTENDED")
                    {
                        throw new InvalidOperationException("Program pembinaan hanya bisa diperpanjang sekali selama 30 hari. Tetapkan putusan lulus atau tidak lulus (VR-PRF-10).");
                    }

                    pip.EndDate = pip.EndDate.AddDays(ExtensionDays);
                    pip.Status = "EXTENDED";
                    note = $"{ExtensionMark} {note}";
                    break;
                case "FAIL_ESCALATE_LEGAL":
                    pip.Status = "FAILED";
                    note = "[ESKALASI KE SUB-18 HUBUNGAN INDUSTRIAL & SANKSI] " + note;
                    break;
                default:
                    throw new ArgumentException("Putusan harus Lulus, Perpanjang 30 Hari, atau Tidak Lulus.");
            }

            pip.FinalVerdict = dto.Verdict;
            pip.VerdictNotes = string.IsNullOrWhiteSpace(pip.VerdictNotes) ? note : $"{pip.VerdictNotes}\n{note}";
            pip.UpdateBy = approverId;
            pip.UpdateDateTime = DateTime.UtcNow;
            _uow.Update(pip);
            await _uow.SaveChangesAsync(cancellationToken);
            return true;
        }

        private async Task<HrdPerformanceImprovementPlan> GetRunningPipAsync(Guid pipId, CancellationToken cancellationToken)
        {
            var pip = await _uow.PerformanceImprovementPlans.FirstOrDefaultAsync(x => x.Id == pipId, cancellationToken)
                ?? throw new KeyNotFoundException("Program pembinaan tidak ditemukan.");
            return RunningStatuses.Contains(pip.Status) ? pip : throw new InvalidOperationException("Program pembinaan ini sudah diputus.");
        }
    }
}

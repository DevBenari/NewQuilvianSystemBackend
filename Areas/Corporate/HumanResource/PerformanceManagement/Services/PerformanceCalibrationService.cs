using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services
{
    /// <summary>
    /// Layanan Sidang Pleno Kalibrasi Manajemen & Guiding Distribution (BE-HRD-261, PRF-B6, VR-PRF-05, VR-PRF-12)
    /// </summary>
    public class PerformanceCalibrationService : IPerformanceCalibrationService
    {
        private readonly IPerformanceUnitOfWork _uow;
        private readonly ApplicationDbContext _context;
        private readonly NumberSeriesAllocator _numberAllocator;

        // PLAN-REPAIR-014 M3: hanya lembar yang sudah selesai ditinjau yang boleh dikalibrasi dan dirilis.
        private static readonly string[] ReviewedStatuses = { "SECOND_LINE_APPROVED", "CALIBRATED" };

        public PerformanceCalibrationService(IPerformanceUnitOfWork uow, ApplicationDbContext context, NumberSeriesAllocator numberAllocator)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _numberAllocator = numberAllocator ?? throw new ArgumentNullException(nameof(numberAllocator));
        }

        /// <summary>PLAN-REPAIR-014 M2: daftar sesi kalibrasi per siklus (sebelumnya hanya tersimpan di layar).</summary>
        public async Task<List<CalibrationSessionDto>> GetSessionsAsync(Guid? cycleId, CancellationToken cancellationToken = default)
        {
            var query = _uow.PerformanceCalibrationSessions.AsNoTracking();
            if (cycleId.HasValue && cycleId.Value != Guid.Empty)
            {
                query = query.Where(x => x.PerformanceCycleId == cycleId.Value);
            }

            return await query
                .OrderByDescending(x => x.SessionDate)
                .ThenByDescending(x => x.CreateDateTime)
                .Select(x => new CalibrationSessionDto
                {
                    Id = x.Id,
                    PerformanceCycleId = x.PerformanceCycleId,
                    SessionCode = x.SessionCode,
                    SessionDate = x.SessionDate,
                    CommitteeChairpersonId = x.CommitteeChairpersonId,
                    Status = x.Status,
                    MinutesOfMeeting = x.MinutesOfMeeting
                })
                .ToListAsync(cancellationToken);
        }

        /// <summary>
        /// PLAN-REPAIR-014 M4: seluruh lembar penilaian dalam satu siklus untuk komite kalibrasi
        /// (sebelumnya layar memakai daftar bawahan langsung pengguna).
        /// </summary>
        public async Task<List<PerformanceAppraisalDto>> GetCycleAppraisalsAsync(Guid cycleId, CancellationToken cancellationToken = default)
        {
            var cycleName = await _uow.PerformanceCycles
                .Where(x => x.Id == cycleId)
                .Select(x => x.CycleName)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

            var appraisals = await _uow.PerformanceAppraisals
                .AsNoTracking()
                .Where(x => x.PerformanceCycleId == cycleId)
                .ToListAsync(cancellationToken);

            var profileIds = appraisals.Select(x => x.WorkforceProfileId).Distinct().ToList();
            var profiles = await _context.MstWorkforceProfiles
                .AsNoTracking()
                .Where(x => profileIds.Contains(x.Id))
                .Select(x => new { x.Id, x.DisplayName, x.PrimaryDepartmentId })
                .ToListAsync(cancellationToken);
            var departmentIds = profiles.Where(x => x.PrimaryDepartmentId.HasValue).Select(x => x.PrimaryDepartmentId!.Value).Distinct().ToList();
            var departments = await _context.MstDepartments
                .AsNoTracking()
                .Where(x => departmentIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.DepartmentName, cancellationToken);
            var profileById = profiles.ToDictionary(x => x.Id);
            var withoutSecondLine = await FindAppraisalsWithoutSecondLineAsync(appraisals, cancellationToken);
            var appraisalIds = appraisals.Select(x => x.Id).ToList();
            var disputedIds = (await _uow.PerformanceAppraisalDisputes
                .Where(x => appraisalIds.Contains(x.PerformanceAppraisalId))
                .Select(x => x.PerformanceAppraisalId)
                .ToListAsync(cancellationToken)).ToHashSet();

            return appraisals
                .Select(app =>
                {
                    profileById.TryGetValue(app.WorkforceProfileId, out var profile);
                    var (managerNote, secondLineNote) = PerformanceNotes.SplitFeedback(app.ManagerFeedbackNotes);
                    var unitName = profile?.PrimaryDepartmentId is Guid departmentId && departments.TryGetValue(departmentId, out var name) ? name : string.Empty;
                    return new PerformanceAppraisalDto
                    {
                        Id = app.Id,
                        PerformanceCycleId = app.PerformanceCycleId,
                        CycleName = cycleName,
                        WorkforceProfileId = app.WorkforceProfileId,
                        StaffName = string.IsNullOrWhiteSpace(profile?.DisplayName) ? "Pegawai" : profile!.DisplayName,
                        UnitName = unitName,
                        Status = app.Status,
                        SelfScoreQuantitative = app.SelfScoreQuantitative,
                        SelfScoreBehavioral = app.SelfScoreBehavioral,
                        SelfOverallScore = app.SelfOverallScore,
                        ManagerScoreQuantitative = app.ManagerScoreQuantitative,
                        ManagerScoreBehavioral = app.ManagerScoreBehavioral,
                        ManagerOverallScore = app.ManagerOverallScore,
                        CalibratedScore = app.CalibratedScore,
                        FinalScore = app.FinalScore,
                        FinalGrade = app.FinalGrade,
                        HasDispute = disputedIds.Contains(app.Id),
                        ManagerFeedbackNotes = managerNote,
                        SecondLineReviewNotes = secondLineNote,
                        IsReadyForCalibration = IsReadyForCalibration(app, withoutSecondLine)
                    };
                })
                .OrderBy(x => x.UnitName)
                .ThenBy(x => x.StaffName)
                .ToList();
        }

        /// <summary>
        /// Lembar siap dikalibrasi/dirilis: sudah disetujui atasan kedua, sudah dikalibrasi, atau sudah dinilai atasan
        /// langsung sementara pegawai tidak punya atasan kedua (mis. kepala bidang yang langsung di bawah direktur).
        /// </summary>
        private static bool IsReadyForCalibration(HrdPerformanceAppraisal app, HashSet<Guid> withoutSecondLine) =>
            ReviewedStatuses.Contains(app.Status) || (app.Status == "MANAGER_REVIEWED" && withoutSecondLine.Contains(app.Id));

        private async Task<HashSet<Guid>> FindAppraisalsWithoutSecondLineAsync(IReadOnlyCollection<HrdPerformanceAppraisal> appraisals, CancellationToken cancellationToken)
        {
            var candidates = appraisals.Where(x => x.Status == "MANAGER_REVIEWED" && x.SecondLineManagerId == null).ToList();
            if (candidates.Count == 0) return new HashSet<Guid>();

            var today = DateTime.UtcNow.Date;
            var firstLineIds = candidates.Where(x => x.FirstLineManagerId != Guid.Empty).Select(x => x.FirstLineManagerId).Distinct().ToList();
            var managersWithManager = await _context.WfpManagerAssignments
                .AsNoTracking()
                .Where(x => firstLineIds.Contains(x.WorkforceProfileId) &&
                            x.IsActive &&
                            !x.IsDelete &&
                            x.EffectiveStartDate <= today &&
                            (x.EffectiveEndDate == null || x.EffectiveEndDate >= today))
                .Select(x => x.WorkforceProfileId)
                .Distinct()
                .ToListAsync(cancellationToken);
            var hasSecondLine = managersWithManager.ToHashSet();

            return candidates
                .Where(x => x.FirstLineManagerId == Guid.Empty || !hasSecondLine.Contains(x.FirstLineManagerId))
                .Select(x => x.Id)
                .ToHashSet();
        }

        public async Task<CalibrationDistributionMatrixDto> GetDistributionMatrixAsync(Guid cycleId, CancellationToken cancellationToken = default)
        {
            // Lembar yang belum dinilai atasan belum punya nilai, jadi tidak dihitung sebagai Sangat Kurang.
            var appraisals = await _uow.PerformanceAppraisals
                .Where(x => x.PerformanceCycleId == cycleId && x.FinalCompositeScore != null)
                .ToListAsync(cancellationToken);

            int total = appraisals.Count;
            if (total == 0)
            {
                return new CalibrationDistributionMatrixDto { TotalStaff = 0, IsWithinGuidingDistribution = true };
            }

            int countA = appraisals.Count(x => x.FinalScore >= 90.0m);
            int countB = appraisals.Count(x => x.FinalScore >= 75.0m && x.FinalScore < 90.0m);
            int countC = appraisals.Count(x => x.FinalScore >= 65.0m && x.FinalScore < 75.0m);
            int countD = appraisals.Count(x => x.FinalScore >= 50.0m && x.FinalScore < 65.0m);
            int countE = appraisals.Count(x => x.FinalScore < 50.0m);

            decimal pctA = Math.Round(((decimal)countA / total) * 100m, 1);
            decimal pctB = Math.Round(((decimal)countB / total) * 100m, 1);
            decimal pctC = Math.Round(((decimal)countC / total) * 100m, 1);
            decimal pctD = Math.Round(((decimal)countD / total) * 100m, 1);
            decimal pctE = Math.Round(((decimal)countE / total) * 100m, 1);

            // Guiding Distribution PRF-B6: A (10-15%), B (70-80%), C/D/E (5-10%)
            bool isWithin = (pctA >= 10m && pctA <= 20m) && (pctB >= 65m && pctB <= 85m);

            return new CalibrationDistributionMatrixDto
            {
                TotalStaff = total,
                CountGradeA = countA,
                PercentageGradeA = pctA,
                CountGradeB = countB,
                PercentageGradeB = pctB,
                CountGradeC = countC,
                PercentageGradeC = pctC,
                CountGradeD = countD,
                PercentageGradeD = pctD,
                CountGradeE = countE,
                PercentageGradeE = pctE,
                IsWithinGuidingDistribution = isWithin
            };
        }

        public async Task<CalibrationSessionDto> CreateSessionAsync(CreateCalibrationSessionRequestDto dto, Guid createdBy, CancellationToken cancellationToken = default)
        {
            var code = dto.SessionCode?.Trim() ?? string.Empty;
            if (code.Length is 0 or > 50) throw new ArgumentException("Kode sesi wajib diisi, paling panjang 50 huruf.");
            var codeLower = code.ToLower();
            if (await _uow.PerformanceCalibrationSessions.AnyAsync(x => x.SessionNumber.ToLower() == codeLower, cancellationToken))
                throw new InvalidOperationException($"Kode sesi {code} sudah dipakai. Gunakan kode lain.");
            if (!await _uow.PerformanceCycles.AnyAsync(x => x.Id == dto.PerformanceCycleId, cancellationToken))
                throw new KeyNotFoundException("Siklus penilaian kinerja tidak ditemukan.");

            var session = new HrdPerformanceCalibrationSession
            {
                Id = Guid.NewGuid(),
                PerformanceCycleId = dto.PerformanceCycleId,
                SessionNumber = code,
                SessionDate = dto.SessionDate,
                // Ketua komite menunjuk data pegawai; Guid kosong ditolak basis data (PLAN-REPAIR-050 M4).
                CompletedBy = dto.CommitteeChairpersonId == Guid.Empty ? null : dto.CommitteeChairpersonId,
                Status = "SCHEDULED",
                MinutesOfMeetingUrl = MinutesText(dto.Notes),
                CreateBy = createdBy,
                CreateDateTime = DateTime.UtcNow,
                UpdateBy = createdBy,
                UpdateDateTime = DateTime.UtcNow
            };

            await _uow.AddAsync(session, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return new CalibrationSessionDto
            {
                Id = session.Id,
                PerformanceCycleId = session.PerformanceCycleId,
                SessionCode = session.SessionCode,
                SessionDate = session.SessionDate,
                CommitteeChairpersonId = session.CommitteeChairpersonId,
                Status = session.Status,
                MinutesOfMeeting = session.MinutesOfMeeting
            };
        }

        public async Task<bool> OverrideScoreAsync(OverrideCalibrationScoreRequestDto dto, Guid committeeMemberId, CancellationToken cancellationToken = default)
        {
            // VR-PRF-05, VR-PRF-12: Kewajiban Nota Justifikasi Tertulis Minimal 50 Karakter
            if (string.IsNullOrWhiteSpace(dto.OverrideJustificationNotes) || dto.OverrideJustificationNotes.Trim().Length < 50)
            {
                throw new ArgumentException("Penyesuaian skor kalibrasi wajib menyertakan nota pertimbangan tertulis minimal 50 karakter (VR-PRF-05, VR-PRF-12).");
            }

            var appraisal = await _uow.PerformanceAppraisals.FirstOrDefaultAsync(x => x.Id == dto.AppraisalId, cancellationToken);
            if (appraisal == null)
                throw new KeyNotFoundException($"Lembar evaluasi kinerja ID {dto.AppraisalId} tidak ditemukan.");

            if (dto.CalibratedScore < 0m || dto.CalibratedScore > 100m)
            {
                throw new ArgumentException("Skor kalibrasi harus 0 sampai 100.");
            }

            // PLAN-REPAIR-014 M3: lembar yang belum selesai ditinjau atasan tidak boleh dikalibrasi.
            var withoutSecondLine = await FindAppraisalsWithoutSecondLineAsync(new[] { appraisal }, cancellationToken);
            if (!IsReadyForCalibration(appraisal, withoutSecondLine))
            {
                throw new InvalidOperationException("Skor hanya dapat dikalibrasi setelah penilaian atasan langsung dan atasan berikutnya selesai.");
            }

            appraisal.CalibratedScore = dto.CalibratedScore;
            appraisal.FinalScore = dto.CalibratedScore;
            appraisal.FinalGrade = PerformanceScoreCalculator.Grade(dto.CalibratedScore);
            appraisal.CalibrationNotes = dto.OverrideJustificationNotes;
            appraisal.Status = "CALIBRATED";
            appraisal.UpdateBy = committeeMemberId;
            appraisal.UpdateDateTime = DateTime.UtcNow;

            _uow.Update(appraisal);
            await _uow.SaveChangesAsync(cancellationToken);
            return true;
        }

        /// <summary>
        /// Mengesahkan sesi kalibrasi dan (bila diminta) merilis hasil ke pegawai. Mengembalikan jumlah lembar yang dirilis.
        /// PLAN-REPAIR-014 M3: hanya lembar yang sudah selesai ditinjau yang dirilis (sebelumnya seluruh lembar siklus,
        /// termasuk draf berskor 0 yang lalu otomatis mendapat PIP). Sesi yang sudah difinalisasi boleh dipanggil lagi
        /// hanya untuk merilis hasil yang tertunda.
        /// </summary>
        public async Task<int> FinalizeSessionAsync(Guid sessionId, FinalizeCalibrationSessionRequestDto dto, Guid finalizedBy, CancellationToken cancellationToken = default)
        {
            var session = await _uow.PerformanceCalibrationSessions.FirstOrDefaultAsync(x => x.Id == sessionId, cancellationToken);
            if (session == null)
                throw new KeyNotFoundException($"Sesi kalibrasi ID {sessionId} tidak ditemukan.");

            var alreadyFinalized = session.Status == "FINALIZED";
            if (alreadyFinalized && !dto.ReleaseImmediatelyToEss)
            {
                throw new InvalidOperationException("Sesi kalibrasi ini sudah difinalisasi.");
            }

            if (!alreadyFinalized)
            {
                session.Status = "FINALIZED";
                session.CompletedAt = DateTime.UtcNow;
                session.MinutesOfMeetingUrl = MinutesText(dto.MinutesOfMeeting) ?? session.MinutesOfMeetingUrl;
                session.UpdateBy = finalizedBy;
                session.UpdateDateTime = DateTime.UtcNow;
                _uow.Update(session);
            }

            var releasedCount = 0;
            if (dto.ReleaseImmediatelyToEss)
            {
                var cycleAppraisals = await _uow.PerformanceAppraisals
                    .Where(x => x.PerformanceCycleId == session.PerformanceCycleId)
                    .ToListAsync(cancellationToken);
                var withoutSecondLine = await FindAppraisalsWithoutSecondLineAsync(cycleAppraisals, cancellationToken);
                var appraisals = cycleAppraisals.Where(x => IsReadyForCalibration(x, withoutSecondLine)).ToList();
                releasedCount = appraisals.Count;

                foreach (var app in appraisals)
                {
                    app.Status = "RELEASED";
                    app.UpdateBy = finalizedBy;
                    app.UpdateDateTime = DateTime.UtcNow;
                    _uow.Update(app);

                    // VR-PRF-08 & PRF-B7: Pemicu Otomatis Program PIP untuk Skor Akhir < 65.00
                    if (app.FinalScore < PerformanceScoreCalculator.PipThreshold)
                    {
                        var hasPip = await _uow.PerformanceImprovementPlans
                            .AnyAsync(p => p.PerformanceAppraisalId == app.Id, cancellationToken);

                        if (!hasPip)
                        {
                            var today = DateTime.UtcNow.Date;
                            var pip = await PerformanceImprovementPlanService.CreatePipAsync(
                                _numberAllocator,
                                app,
                                app.FirstLineManagerId,
                                "Perbaikan kinerja klinis dan kepatuhan standar mutu RS berdasarkan hasil evaluasi kinerja di bawah ambang batas minimal 65.00.",
                                today,
                                today.AddDays(PerformanceImprovementPlanService.DurationDays), // PRF-B7: 60 hari kalender
                                finalizedBy,
                                cancellationToken);
                            await _uow.AddAsync(pip, cancellationToken);
                        }
                    }
                }
            }

            await _uow.SaveChangesAsync(cancellationToken);
            return releasedCount;
        }

        private const int MinutesMaxLength = 250;

        private static string? MinutesText(string? value)
        {
            var text = value?.Trim();
            if (string.IsNullOrEmpty(text)) return null;
            return text.Length > MinutesMaxLength ? throw new ArgumentException($"Notulen sidang paling panjang {MinutesMaxLength} huruf. Tulis ringkasannya saja.") : text;
        }
    }
}

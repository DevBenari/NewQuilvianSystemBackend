using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services
{
    /// <summary>
    /// Layanan Domain Evaluasi Tiga Tingkat Berjenjang (Self -> Karu -> Kabid) & Formula Baku 60:40 (BE-HRD-259, PRF-B3, PRF-B4)
    /// </summary>
    public class PerformanceAppraisalService : IPerformanceAppraisalService
    {
        private const string GoalSettingStatus = "GOAL_SETTING";

        private static readonly string[] OpenCycleStatuses = { "ACTIVE_ASSESSMENT", "CALIBRATION", GoalSettingStatus };

        // Status yang hasilnya sudah boleh dilihat pegawai.
        private static readonly string[] PublishedStatuses = { "RELEASED", "ACKNOWLEDGED", "DISPUTED" };

        private readonly IPerformanceUnitOfWork _uow;
        private readonly ApplicationDbContext _context;

        public PerformanceAppraisalService(IPerformanceUnitOfWork uow, ApplicationDbContext context)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// MSL-02 (18 Nov 2026): profil pegawai ditentukan dari akun login oleh controller, siklus ditentukan server,
        /// dan GET tidak lagi membuat baris. Bila lembar belum ada, yang dikembalikan adalah draf belum tersimpan
        /// (Id kosong) berisi butir KPI aktif; lembar baru tersimpan saat pegawai mengirim evaluasi mandiri (POST self-submit).
        /// </summary>
        public async Task<PerformanceAppraisalDto> GetMyAppraisalAsync(Guid workforceProfileId, Guid? cycleId, CancellationToken cancellationToken = default)
        {
            var cycle = await ResolveCycleAsync(cycleId, cancellationToken)
                ?? throw new KeyNotFoundException("Belum ada siklus penilaian kinerja yang sedang berjalan. Penilaian dapat diisi setelah bagian SDM membuka siklus penilaian.");

            var appraisal = await _uow.PerformanceAppraisals
                .FirstOrDefaultAsync(x => x.WorkforceProfileId == workforceProfileId && x.PerformanceCycleId == cycle.Id, cancellationToken);

            if (appraisal != null)
            {
                var mine = await MapToDtoAsync(appraisal, cancellationToken);
                if (CanFillSelf(appraisal.Status))
                {
                    // PLAN-REPAIR-050 M2/M3: butir yang diisi selalu butir terkini (sasaran terkunci atau KPI profesinya); nilai lama dibawa.
                    var oldByMetric = mine.Details.Where(x => x.MetricCatalogId != Guid.Empty).GroupBy(x => x.MetricCatalogId).ToDictionary(x => x.Key, x => x.First());
                    var current = await GetExpectedItemsAsync(workforceProfileId, cycle.Id, cancellationToken);
                    mine.Details = current.Select(x => ToDraftDetail(x, oldByMetric.GetValueOrDefault(x.Metric.Id))).ToList();
                }

                return HideUnpublishedResult(mine);
            }

            var items = await GetExpectedItemsAsync(workforceProfileId, cycle.Id, cancellationToken);
            return new PerformanceAppraisalDto
            {
                Id = Guid.Empty,
                PerformanceCycleId = cycle.Id,
                CycleName = cycle.CycleName,
                WorkforceProfileId = workforceProfileId,
                StaffName = await GetProfileNameAsync(workforceProfileId, cancellationToken),
                Status = "DRAFT",
                Details = items.Select(x => ToDraftDetail(x, null)).ToList()
            };
        }

        private static bool CanFillSelf(string status) => status is "DRAFT" or "REVISION_REQUESTED";

        /// <summary>
        /// Butir yang wajib dinilai. KPI diambil dari sasaran yang sudah dikunci beserta bobot dan targetnya; bila pegawai belum punya
        /// sasaran terkunci, KPI aktif sesuai kelompok profesinya dengan bobot sama. Butir perilaku selalu ikut (PLAN-REPAIR-050 M3).
        /// </summary>
        private async Task<List<ExpectedItem>> GetExpectedItemsAsync(Guid workforceProfileId, Guid cycleId, CancellationToken cancellationToken)
        {
            var profile = await _context.MstWorkforceProfiles
                .AsNoTracking()
                .Where(x => x.Id == workforceProfileId)
                .Select(x => new { x.UserType, PositionName = x.PrimaryPosition != null ? x.PrimaryPosition.PositionName : null })
                .FirstOrDefaultAsync(cancellationToken);
            var group = profile == null ? PerformanceProfessionGroup.Administration : PerformanceProfessionGroup.Resolve(profile.UserType, profile.PositionName);

            var catalogs = await _uow.KpiMetricCatalogs.OrderBy(x => x.MetricCode).ToListAsync(cancellationToken);
            var catalogById = catalogs.ToDictionary(x => x.Id);
            var goals = (await _uow.PerformanceGoals
                    .Where(x => x.WorkforceProfileId == workforceProfileId && x.PerformanceCycleId == cycleId)
                    .ToListAsync(cancellationToken))
                .Where(x => x.IsLocked && catalogById.TryGetValue(x.KpiMetricCatalogId, out var metric) && !PerformanceScoreCalculator.IsBehavior(metric.ComponentType))
                .ToList();

            var active = catalogs.Where(x => x.IsActive && PerformanceProfessionGroup.Applies(x.TargetProfessionGroup, group)).ToList();
            List<ExpectedItem> kpiItems;
            if (goals.Count > 0)
            {
                kpiItems = goals
                    .Select(x => new ExpectedItem(catalogById[x.KpiMetricCatalogId], x.WeightPercentage, x.TargetValue, x))
                    .OrderByDescending(x => x.Weight)
                    .ThenBy(x => x.Metric.MetricCode)
                    .ToList();
            }
            else
            {
                var kpis = active.Where(x => !PerformanceScoreCalculator.IsBehavior(x.ComponentType)).ToList();
                var weight = kpis.Count == 0 ? 0m : Math.Round(100m / kpis.Count, 2);
                kpiItems = kpis.Select(x => new ExpectedItem(x, weight, null, null)).ToList();
            }

            return kpiItems
                .Concat(active.Where(x => PerformanceScoreCalculator.IsBehavior(x.ComponentType)).Select(x => new ExpectedItem(x, 0m, null, null)))
                .ToList();
        }

        private static PerformanceAppraisalDetailDto ToDraftDetail(ExpectedItem item, PerformanceAppraisalDetailDto? previous) => new()
        {
            Id = previous?.Id ?? Guid.Empty,
            MetricCatalogId = item.Metric.Id,
            MetricCode = item.Metric.MetricCode,
            MetricName = item.Metric.MetricName,
            ComponentType = item.Metric.ComponentType,
            WeightPercentage = item.Weight,
            HasTarget = item.Goal != null,
            TargetValue = item.Target ?? 0m,
            ActualValue = item.Goal?.ActualValue ?? 0m,
            SelfRatingScore = previous?.SelfRatingScore ?? 0m,
            EvidenceUrl = previous?.EvidenceUrl
        };

        /// <summary>Nilai atasan dan skor akhir baru terlihat pegawai sesudah dirilis dari sidang kalibrasi (PLAN-REPAIR-050 M9).</summary>
        private static PerformanceAppraisalDto HideUnpublishedResult(PerformanceAppraisalDto dto)
        {
            if (dto.IsPublished) return dto;

            dto.ManagerScoreQuantitative = dto.ManagerScoreBehavioral = dto.ManagerOverallScore = dto.CalibratedScore = dto.FinalScore = 0m;
            dto.FinalGrade = string.Empty;
            dto.ManagerFeedbackNotes = null;
            if (dto.Status != "REVISION_REQUESTED") dto.SecondLineReviewNotes = null;
            foreach (var item in dto.Details)
            {
                item.ManagerRatingScore = item.WeightedScore = 0m;
                item.Comments = null;
            }

            return dto;
        }

        public async Task<PerformanceAppraisalDto> SubmitSelfAppraisalAsync(Guid workforceProfileId, SubmitSelfAppraisalRequestDto dto, CancellationToken cancellationToken = default)
        {
            var appraisal = await _uow.PerformanceAppraisals
                .FirstOrDefaultAsync(x => x.WorkforceProfileId == workforceProfileId && x.PerformanceCycleId == dto.PerformanceCycleId, cancellationToken);

            // PLAN-REPAIR-028 M5: lembar yang baru dibuat sudah berstatus Added; Update() di akhir dulu mengubahnya menjadi
            // Modified sehingga baris induk tidak pernah di-INSERT dan detail gagal FK (409 pada pengisian mandiri pertama).
            var isNewAppraisal = appraisal == null;
            if (appraisal == null)
            {
                var cycle = await _uow.PerformanceCycles.FirstOrDefaultAsync(x => x.Id == dto.PerformanceCycleId, cancellationToken)
                    ?? throw new KeyNotFoundException("Siklus penilaian kinerja tidak ditemukan.");
                if (!OpenCycleStatuses.Contains(cycle.Status))
                {
                    throw new InvalidOperationException("Siklus penilaian ini sudah ditutup atau belum dibuka, sehingga evaluasi mandiri tidak dapat dikirim.");
                }

                // Lembar dibuat di aksi POST yang eksplisit, lengkap dengan atasan langsung dan atasan kedua dari penugasan atasan aktif.
                var firstLineManagerId = await ResolveActiveManagerAsync(workforceProfileId, cancellationToken)
                    ?? throw new InvalidOperationException("Atasan langsung Anda belum tercatat di data kepegawaian, sehingga penilaian belum bisa dikirim. Hubungi bagian SDM.");
                var secondLineManagerId = await ResolveActiveManagerAsync(firstLineManagerId, cancellationToken);

                appraisal = new HrdPerformanceAppraisal
                {
                    Id = Guid.NewGuid(),
                    PerformanceCycleId = dto.PerformanceCycleId,
                    WorkforceProfileId = workforceProfileId,
                    FirstLineManagerId = firstLineManagerId,
                    SecondLineManagerId = secondLineManagerId,
                    Status = "DRAFT",
                    CreateBy = workforceProfileId,
                    CreateDateTime = DateTime.UtcNow
                };
                await _uow.AddAsync(appraisal, cancellationToken);
            }

            if (!CanFillSelf(appraisal.Status))
            {
                throw new InvalidOperationException("Evaluasi mandiri sudah dikirim, sehingga tidak dapat diisi lagi kecuali dikembalikan atasan.");
            }

            var expected = await GetExpectedItemsAsync(workforceProfileId, appraisal.PerformanceCycleId, cancellationToken);
            var submitted = ValidateSelfRatings(expected, dto.Details);

            // Hapus detail sebelumnya jika ada
            var oldDetails = await _uow.PerformanceAppraisalDetails
                .Where(x => x.PerformanceAppraisalId == appraisal.Id)
                .ToListAsync(cancellationToken);
            foreach (var od in oldDetails)
            {
                _uow.SoftDelete(od, workforceProfileId);
            }

            foreach (var item in expected)
            {
                var rating = submitted[item.Metric.Id];
                await _uow.AddAsync(new HrdPerformanceAppraisalDetail
                {
                    Id = Guid.NewGuid(),
                    PerformanceAppraisalId = appraisal.Id,
                    // PLAN-REPAIR-050 M2: kode, nama, dan jenis butir disimpan; sebelumnya hanya MetricCatalogId yang tidak punya kolom.
                    ComponentType = item.Metric.ComponentType,
                    MetricOrCode = item.Metric.MetricCode,
                    ItemTitle = item.Metric.MetricName,
                    WeightPercentage = item.Weight,
                    SelfScore = rating.RatingScore,
                    EvidenceDocumentUrl = string.IsNullOrWhiteSpace(rating.EvidenceUrl) ? null : rating.EvidenceUrl.Trim(),
                    CreateBy = workforceProfileId,
                    CreateDateTime = DateTime.UtcNow,
                    UpdateBy = workforceProfileId,
                    UpdateDateTime = DateTime.UtcNow
                }, cancellationToken);

                if (item.Goal != null)
                {
                    item.Goal.ActualValue = rating.ActualValue;
                    item.Goal.AchievementPercentage = AchievementOf(item.Metric.TargetPolarity, item.Goal.TargetValue, rating.ActualValue!.Value);
                    item.Goal.UpdateBy = workforceProfileId;
                    item.Goal.UpdateDateTime = DateTime.UtcNow;
                    _uow.Update(item.Goal);
                }
            }

            appraisal.Status = "SELF_SUBMITTED"; // PRF-B3
            appraisal.UpdateBy = workforceProfileId;
            appraisal.UpdateDateTime = DateTime.UtcNow;

            if (!isNewAppraisal)
            {
                _uow.Update(appraisal);
            }
            await _uow.SaveChangesAsync(cancellationToken);

            return HideUnpublishedResult(await MapToDtoAsync(appraisal, cancellationToken));
        }

        /// <summary>Setiap butir wajib dinilai tepat sekali, nilai 1 sampai 5, dan nilai 5 wajib berbukti (VR-PRF-22).</summary>
        private static Dictionary<Guid, SubmitAppraisalDetailDto> ValidateSelfRatings(IReadOnlyCollection<ExpectedItem> expected, IReadOnlyCollection<SubmitAppraisalDetailDto> details)
        {
            if (expected.Count == 0)
            {
                throw new InvalidOperationException("Belum ada indikator penilaian yang berlaku untuk Anda. Hubungi bagian SDM.");
            }

            var byMetric = details.GroupBy(x => x.MetricCatalogId).ToDictionary(x => x.Key, x => x.Last());
            if (byMetric.Count != details.Count || byMetric.Count != expected.Count || expected.Any(x => !byMetric.ContainsKey(x.Metric.Id)))
            {
                throw new ArgumentException("Daftar indikator penilaian Anda sudah berubah. Muat ulang halaman, lalu isi kembali semua butirnya.");
            }

            foreach (var item in expected)
            {
                var rating = byMetric[item.Metric.Id];
                if (rating.RatingScore < PerformanceScoreCalculator.MinimumRating || rating.RatingScore > PerformanceScoreCalculator.MaximumRating)
                {
                    throw new ArgumentException($"Nilai butir \"{item.Metric.MetricName}\" harus 1 sampai 5.");
                }

                if (rating.RatingScore >= PerformanceScoreCalculator.MaximumRating && string.IsNullOrWhiteSpace(rating.EvidenceUrl))
                {
                    throw new ArgumentException($"Nilai 5 pada butir \"{item.Metric.MetricName}\" wajib disertai berkas bukti capaian (VR-PRF-22).");
                }

                if (item.Goal != null && (rating.ActualValue is null || rating.ActualValue < 0m))
                {
                    throw new ArgumentException($"Isi capaian nyata untuk sasaran \"{item.Metric.MetricName}\".");
                }
            }

            return byMetric;
        }

        /// <summary>Persentase capaian terhadap target, dibatasi 0 sampai 999,99. Arah NEGATIVE berarti makin rendah makin baik.</summary>
        private static decimal AchievementOf(string? polarity, decimal target, decimal actual)
        {
            var lowerIsBetter = string.Equals(polarity, "NEGATIVE", StringComparison.OrdinalIgnoreCase);
            decimal ratio;
            if (lowerIsBetter) ratio = actual == 0m ? 1m : target / actual;
            else ratio = target == 0m ? 1m : actual / target;
            return Math.Clamp(Math.Round(ratio * 100m, 2), 0m, 999.99m);
        }

        public async Task<List<PerformanceAppraisalDto>> GetSubordinateAppraisalsAsync(Guid managerId, Guid? cycleId, CancellationToken cancellationToken = default)
        {
            var cycle = await ResolveCycleAsync(cycleId, cancellationToken);
            if (cycle == null)
            {
                return new List<PerformanceAppraisalDto>();
            }

            // MSL-02: hanya lembar bawahan langsung atau bawahan lini kedua milik atasan login.
            // PLAN-REPAIR-050: lembar yang dibuat sebelum atasan langsungnya punya atasan (SecondLineManagerId kosong) ikut tampil,
            // karena ProcessSecondLineReviewAsync sudah menerima atasan kedua yang berlaku sekarang.
            var today = DateTime.UtcNow.Date;
            var reportingManagers = await _context.WfpManagerAssignments
                .AsNoTracking()
                .Where(x => x.ManagerWorkforceProfileId == managerId &&
                            x.IsActive &&
                            !x.IsDelete &&
                            x.EffectiveStartDate <= today &&
                            (x.EffectiveEndDate == null || x.EffectiveEndDate >= today))
                .Select(x => x.WorkforceProfileId)
                .ToListAsync(cancellationToken);
            var appraisals = await _uow.PerformanceAppraisals
                .Where(x => x.PerformanceCycleId == cycle.Id &&
                            (x.FirstLineManagerId == managerId ||
                             x.SecondLineManagerId == managerId ||
                             (x.SecondLineManagerId == null && reportingManagers.Contains(x.FirstLineManagerId))))
                .ToListAsync(cancellationToken);

            var result = new List<PerformanceAppraisalDto>();
            foreach (var app in appraisals)
            {
                var dto = await MapToDtoAsync(app, cancellationToken);
                dto.IsFirstLineManager = app.FirstLineManagerId == managerId;
                result.Add(dto);
            }
            return result;
        }

        public async Task<PerformanceAppraisalDto> SubmitManagerAppraisalAsync(Guid appraisalId, Guid managerId, SubmitManagerAppraisalRequestDto dto, CancellationToken cancellationToken = default)
        {
            var appraisal = await _uow.PerformanceAppraisals.FirstOrDefaultAsync(x => x.Id == appraisalId, cancellationToken);
            if (appraisal == null)
                throw new KeyNotFoundException("Lembar evaluasi kinerja tidak ditemukan.");

            if (appraisal.FirstLineManagerId != managerId)
            {
                throw new UnauthorizedAccessException("Lembar ini hanya dapat dinilai oleh atasan langsung pegawai yang bersangkutan.");
            }

            // PRF-B3 & VR-PRF-04: Pegawai harus menuntaskan evaluasi mandiri terlebih dahulu
            if (appraisal.Status != "SELF_SUBMITTED" && appraisal.Status != "MANAGER_REVIEWED")
            {
                throw new InvalidOperationException("Evaluasi atasan hanya dapat dilakukan setelah pegawai menyerahkan evaluasi mandiri (VR-PRF-04, PRF-B3).");
            }

            var details = await _uow.PerformanceAppraisalDetails
                .Where(x => x.PerformanceAppraisalId == appraisalId)
                .ToListAsync(cancellationToken);

            var ratings = dto.Details.GroupBy(x => x.AppraisalDetailId).ToDictionary(x => x.Key, x => x.Last());
            foreach (var detail in details)
            {
                if (!ratings.TryGetValue(detail.Id, out var rating) ||
                    rating.ManagerRatingScore < PerformanceScoreCalculator.MinimumRating ||
                    rating.ManagerRatingScore > PerformanceScoreCalculator.MaximumRating)
                {
                    throw new ArgumentException($"Beri nilai 1 sampai 5 untuk butir \"{detail.ItemTitle}\".");
                }
            }

            // PRF-B4: formula baku 60:40 pada skala 100 (PLAN-REPAIR-050 M1).
            var score = PerformanceScoreCalculator.Calculate(details
                .Select(x => new PerformanceScoreCalculator.RatedItem(PerformanceScoreCalculator.IsBehavior(x.ComponentType), ratings[x.Id].ManagerRatingScore, x.WeightPercentage))
                .ToList());
            for (var i = 0; i < details.Count; i++)
            {
                var detail = details[i];
                var rating = ratings[detail.Id];
                detail.ManagerScore = rating.ManagerRatingScore;
                detail.FinalScore = score.Contributions[i];
                detail.EvaluatorNotes = string.IsNullOrWhiteSpace(rating.ManagerComments) ? null : rating.ManagerComments.Trim();
                detail.UpdateBy = managerId;
                detail.UpdateDateTime = DateTime.UtcNow;
                _uow.Update(detail);
            }

            appraisal.KpiScore = score.Kpi;
            appraisal.BehaviorScore = score.Behavior;
            appraisal.PreCalibrationScore = score.Overall;
            appraisal.FinalCompositeScore = score.Overall;
            appraisal.PerformanceBand = PerformanceScoreCalculator.Grade(score.Overall);
            appraisal.ManagerFeedbackNotes = PerformanceNotes.ComposeFeedback(dto.ManagerFeedbackNotes, PerformanceNotes.SplitFeedback(appraisal.ManagerFeedbackNotes).SecondLineNote);
            appraisal.Status = "MANAGER_REVIEWED"; // PRF-B3
            appraisal.UpdateBy = managerId;
            appraisal.UpdateDateTime = DateTime.UtcNow;

            _uow.Update(appraisal);
            await _uow.SaveChangesAsync(cancellationToken);

            return await MapToDtoAsync(appraisal, cancellationToken);
        }

        public async Task<PerformanceAppraisalDto> ProcessSecondLineReviewAsync(Guid appraisalId, Guid secondLineId, ProcessSecondLineReviewDto dto, CancellationToken cancellationToken = default)
        {
            var appraisal = await _uow.PerformanceAppraisals.FirstOrDefaultAsync(x => x.Id == appraisalId, cancellationToken);
            if (appraisal == null)
                throw new KeyNotFoundException("Lembar evaluasi kinerja tidak ditemukan.");

            var expectedSecondLine = appraisal.SecondLineManagerId ?? await ResolveActiveManagerAsync(appraisal.FirstLineManagerId, cancellationToken);
            if (expectedSecondLine != secondLineId)
            {
                throw new UnauthorizedAccessException("Lembar ini hanya dapat ditelaah oleh atasan kedua (atasan dari atasan langsung) pegawai yang bersangkutan.");
            }

            if (appraisal.Status != "MANAGER_REVIEWED")
            {
                throw new InvalidOperationException("Penelaahan atasan kedua (Kabid) hanya dapat dilakukan setelah atasan langsung (Karu) menyelesaikan penilaian resmi (PRF-B3).");
            }

            switch (dto.Decision)
            {
                case "APPROVE":
                    appraisal.Status = "SECOND_LINE_APPROVED";
                    break;
                case "REQUEST_REVISION" when string.IsNullOrWhiteSpace(dto.SecondLineNotes):
                    throw new ArgumentException("Tuliskan bagian yang perlu direvisi supaya pegawai tahu apa yang harus diperbaiki.");
                case "REQUEST_REVISION":
                    appraisal.Status = "REVISION_REQUESTED";
                    // Nilai lama tidak berlaku lagi sampai pegawai mengisi ulang dan atasan menilai ulang.
                    appraisal.KpiScore = appraisal.BehaviorScore = appraisal.PreCalibrationScore = appraisal.FinalCompositeScore = null;
                    appraisal.PerformanceBand = null;
                    break;
                default:
                    throw new ArgumentException("Keputusan tinjauan harus Setujui atau Minta Revisi.");
            }

            appraisal.SecondLineManagerId = secondLineId;
            // PLAN-REPAIR-050 M9: alasan atasan kedua dulu hilang karena tidak punya kolom.
            appraisal.ManagerFeedbackNotes = PerformanceNotes.ComposeFeedback(PerformanceNotes.SplitFeedback(appraisal.ManagerFeedbackNotes).ManagerNote, dto.SecondLineNotes);
            appraisal.UpdateBy = secondLineId;
            appraisal.UpdateDateTime = DateTime.UtcNow;

            _uow.Update(appraisal);
            await _uow.SaveChangesAsync(cancellationToken);

            return await MapToDtoAsync(appraisal, cancellationToken);
        }

        public async Task<PerformanceAppraisalDto> AcknowledgeAppraisalAsync(Guid appraisalId, Guid staffId, AcknowledgeAppraisalRequestDto dto, CancellationToken cancellationToken = default)
        {
            var appraisal = await _uow.PerformanceAppraisals.FirstOrDefaultAsync(x => x.Id == appraisalId, cancellationToken);
            if (appraisal == null)
                throw new KeyNotFoundException("Lembar evaluasi kinerja tidak ditemukan.");

            if (appraisal.WorkforceProfileId != staffId)
            {
                throw new UnauthorizedAccessException("Hasil penilaian hanya dapat dikonfirmasi oleh pegawai pemilik lembar.");
            }

            if (appraisal.Status != "RELEASED")
            {
                throw new InvalidOperationException("Konfirmasi penerimaan nilai oleh pegawai hanya dapat dilakukan setelah skor resmi dirilis pasca sidang kalibrasi.");
            }

            if (!dto.IsAgreed)
            {
                // Lembar yang sudah diterima tidak bisa disanggah lagi, jadi "tidak setuju" tidak boleh tercatat sebagai diterima.
                throw new InvalidOperationException("Bila Anda tidak setuju dengan hasilnya, gunakan Ajukan Sanggahan. Menerima hasil berarti nilainya dianggap final.");
            }

            appraisal.EmployeeAcknowledgedAt = DateTime.UtcNow;
            appraisal.Status = "ACKNOWLEDGED";
            appraisal.UpdateBy = staffId;
            appraisal.UpdateDateTime = DateTime.UtcNow;

            _uow.Update(appraisal);
            await _uow.SaveChangesAsync(cancellationToken);

            return await MapToDtoAsync(appraisal, cancellationToken);
        }

        private async Task<PerformanceAppraisalDto> MapToDtoAsync(HrdPerformanceAppraisal app, CancellationToken cancellationToken)
        {
            var cycle = await _uow.PerformanceCycles.FirstOrDefaultAsync(x => x.Id == app.PerformanceCycleId, cancellationToken);
            var details = await _uow.PerformanceAppraisalDetails
                .Where(x => x.PerformanceAppraisalId == app.Id)
                .ToListAsync(cancellationToken);

            var codes = details.Select(d => d.MetricOrCode).Where(x => x != string.Empty).Distinct().ToList();
            var metricIdByCode = (await _uow.KpiMetricCatalogs
                    .Where(m => codes.Contains(m.MetricCode))
                    .Select(m => new { m.Id, m.MetricCode })
                    .ToListAsync(cancellationToken))
                .ToDictionary(m => m.MetricCode, m => m.Id);
            var goalByMetric = (await _uow.PerformanceGoals
                    .Where(g => g.WorkforceProfileId == app.WorkforceProfileId && g.PerformanceCycleId == app.PerformanceCycleId)
                    .ToListAsync(cancellationToken))
                .Where(g => g.IsLocked)
                .GroupBy(g => g.KpiMetricCatalogId)
                .ToDictionary(g => g.Key, g => g.First());
            var hasDispute = await _uow.PerformanceAppraisalDisputes.AnyAsync(x => x.PerformanceAppraisalId == app.Id, cancellationToken);
            var unitName = await _context.MstWorkforceProfiles
                .AsNoTracking()
                .Where(x => x.Id == app.WorkforceProfileId)
                .Select(x => x.PrimaryDepartment != null ? x.PrimaryDepartment.DepartmentName : null)
                .FirstOrDefaultAsync(cancellationToken);

            var selfRated = details.Where(x => x.SelfScore.HasValue).ToList();
            var self = selfRated.Count == 0
                ? null
                : PerformanceScoreCalculator.Calculate(selfRated
                    .Select(x => new PerformanceScoreCalculator.RatedItem(PerformanceScoreCalculator.IsBehavior(x.ComponentType), x.SelfScore!.Value, x.WeightPercentage))
                    .ToList());
            var (managerNote, secondLineNote) = PerformanceNotes.SplitFeedback(app.ManagerFeedbackNotes);

            return new PerformanceAppraisalDto
            {
                Id = app.Id,
                PerformanceCycleId = app.PerformanceCycleId,
                CycleName = cycle?.CycleName ?? string.Empty,
                WorkforceProfileId = app.WorkforceProfileId,
                StaffName = await GetProfileNameAsync(app.WorkforceProfileId, cancellationToken),
                UnitName = unitName ?? string.Empty,
                Status = app.Status,
                IsPublished = PublishedStatuses.Contains(app.Status),
                DisputeDeadline = PerformanceDisputeService.DeadlineOf(app),
                SelfScoreQuantitative = self?.Kpi ?? 0m,
                SelfScoreBehavioral = self?.Behavior ?? 0m,
                SelfOverallScore = self?.Overall ?? 0m,
                ManagerScoreQuantitative = app.ManagerScoreQuantitative,
                ManagerScoreBehavioral = app.ManagerScoreBehavioral,
                ManagerOverallScore = app.ManagerOverallScore,
                CalibratedScore = app.CalibratedScore,
                FinalScore = app.FinalScore,
                FinalGrade = app.FinalGrade,
                HasDispute = hasDispute,
                ManagerFeedbackNotes = managerNote,
                SecondLineReviewNotes = secondLineNote,
                Details = details
                    .OrderBy(d => PerformanceScoreCalculator.IsBehavior(d.ComponentType))
                    .ThenByDescending(d => d.WeightPercentage)
                    .ThenBy(d => d.MetricOrCode)
                    .Select(d =>
                    {
                        var metricId = metricIdByCode.GetValueOrDefault(d.MetricOrCode);
                        var goal = metricId == Guid.Empty ? null : goalByMetric.GetValueOrDefault(metricId);
                        return new PerformanceAppraisalDetailDto
                        {
                            Id = d.Id,
                            MetricCatalogId = metricId,
                            MetricCode = d.MetricOrCode,
                            MetricName = d.ItemTitle,
                            ComponentType = d.ComponentType,
                            WeightPercentage = d.WeightPercentage,
                            HasTarget = goal != null,
                            TargetValue = goal?.TargetValue ?? 0m,
                            ActualValue = goal?.ActualValue ?? 0m,
                            SelfRatingScore = d.SelfRatingScore,
                            ManagerRatingScore = d.ManagerRatingScore,
                            WeightedScore = d.WeightedScore,
                            EvidenceUrl = d.EvidenceUrl,
                            Comments = d.Comments
                        };
                    }).ToList()
            };
        }

        private async Task<HrdPerformanceCycle?> ResolveCycleAsync(Guid? cycleId, CancellationToken cancellationToken)
        {
            if (cycleId.HasValue && cycleId.Value != Guid.Empty)
            {
                return await _uow.PerformanceCycles.FirstOrDefaultAsync(x => x.Id == cycleId.Value, cancellationToken);
            }

            var openCycles = await _uow.PerformanceCycles
                .Where(x => x.IsActive && OpenCycleStatuses.Contains(x.Status))
                .ToListAsync(cancellationToken);
            // PLAN-REPAIR-050 M10: siklus terlama yang belum ditutup diselesaikan lebih dulu. Sebelumnya yang terbaru, sehingga begitu
            // siklus 2027 berjalan, pegawai tidak bisa lagi membuka penilaian 2026 miliknya. Siklus yang masih menetapkan sasaran terakhir.
            return openCycles
                .OrderBy(x => x.Status == GoalSettingStatus)
                .ThenBy(x => x.StartDate)
                .FirstOrDefault();
        }

        /// <summary>Atasan langsung aktif (MstWorkforceProfile.Id) dari penugasan atasan, atau null bila belum tercatat.</summary>
        private async Task<Guid?> ResolveActiveManagerAsync(Guid workforceProfileId, CancellationToken cancellationToken)
        {
            var today = DateTime.UtcNow.Date;
            return await _context.WfpManagerAssignments
                .AsNoTracking()
                .Where(x => x.WorkforceProfileId == workforceProfileId &&
                            x.IsActive &&
                            !x.IsDelete &&
                            x.EffectiveStartDate <= today &&
                            (x.EffectiveEndDate == null || x.EffectiveEndDate >= today))
                .OrderByDescending(x => x.IsPrimaryManager)
                .ThenByDescending(x => x.EffectiveStartDate)
                .Select(x => (Guid?)x.ManagerWorkforceProfileId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<string> GetProfileNameAsync(Guid workforceProfileId, CancellationToken cancellationToken)
        {
            var name = await _context.MstWorkforceProfiles
                .AsNoTracking()
                .Where(x => x.Id == workforceProfileId)
                .Select(x => x.DisplayName)
                .FirstOrDefaultAsync(cancellationToken);
            return string.IsNullOrWhiteSpace(name) ? "Pegawai" : name;
        }

        /// <param name="Goal">Sasaran terkunci asal butir ini; <c>null</c> untuk KPI bawaan profesi dan butir perilaku.</param>
        private sealed record ExpectedItem(MstKpiMetricCatalog Metric, decimal Weight, decimal? Target, HrdPerformanceGoal? Goal);
    }
}

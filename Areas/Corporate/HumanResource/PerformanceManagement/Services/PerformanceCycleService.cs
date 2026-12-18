using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Models;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services
{
    /// <summary>
    /// Layanan Siklus Kinerja, Guard Periode & Validasi Anti-Tumpang-Tindih (BE-HRD-257, PRF-B1, VR-PRF-01, VR-PRF-02)
    /// </summary>
    public class PerformanceCycleService : IPerformanceCycleService
    {
        private readonly IPerformanceUnitOfWork _uow;

        public PerformanceCycleService(IPerformanceUnitOfWork uow)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
        }

        public async Task<List<PerformanceCycleDto>> GetCyclesAsync(CancellationToken cancellationToken = default)
        {
            var cycles = await _uow.PerformanceCycles
                .OrderByDescending(x => x.StartDate)
                .ToListAsync(cancellationToken);

            return cycles.Select(c => new PerformanceCycleDto
            {
                Id = c.Id,
                CycleCode = c.CycleCode,
                CycleName = c.CycleName,
                CycleType = c.CycleType,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                GoalSettingDeadline = c.GoalSettingDeadline ?? c.StartDate,
                SelfAssessmentDeadline = c.SelfAssessmentDeadline ?? c.StartDate,
                ManagerAssessmentDeadline = c.ManagerAssessmentDeadline ?? c.StartDate,
                CalibrationDeadline = c.CalibrationDeadline,
                Status = c.Status,
                Description = c.Description,
                IsActive = c.IsActive
            }).ToList();
        }

        public async Task<PerformanceCycleDto> GetCycleByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var c = await _uow.PerformanceCycles.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (c == null)
                throw new KeyNotFoundException($"Siklus evaluasi kinerja dengan ID {id} tidak ditemukan.");

            return new PerformanceCycleDto
            {
                Id = c.Id,
                CycleCode = c.CycleCode,
                CycleName = c.CycleName,
                CycleType = c.CycleType,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                GoalSettingDeadline = c.GoalSettingDeadline ?? c.StartDate,
                SelfAssessmentDeadline = c.SelfAssessmentDeadline ?? c.StartDate,
                ManagerAssessmentDeadline = c.ManagerAssessmentDeadline ?? c.StartDate,
                CalibrationDeadline = c.CalibrationDeadline,
                Status = c.Status,
                Description = c.Description,
                IsActive = c.IsActive
            };
        }

        public async Task<PerformanceCycleDto> CreateCycleAsync(CreatePerformanceCycleRequestDto dto, Guid createdBy, CancellationToken cancellationToken = default)
        {
            if (dto.StartDate >= dto.EndDate)
                throw new ArgumentException("Tanggal mulai siklus harus lebih awal dari tanggal selesai.");

            var code = dto.CycleCode?.Trim() ?? string.Empty;
            var name = dto.CycleName?.Trim() ?? string.Empty;
            if (code.Length is 0 or > 50) throw new ArgumentException("Kode siklus wajib diisi, paling panjang 50 huruf.");
            if (name.Length is 0 or > 150) throw new ArgumentException("Nama siklus wajib diisi, paling panjang 150 huruf.");

            // PLAN-REPAIR-050 M10: tenggat harus berurutan; penilaian boleh selesai sesudah periode siklusnya berakhir.
            if (dto.GoalSettingDeadline < dto.StartDate ||
                dto.SelfAssessmentDeadline < dto.GoalSettingDeadline ||
                dto.ManagerAssessmentDeadline < dto.SelfAssessmentDeadline ||
                dto.CalibrationDeadline < dto.ManagerAssessmentDeadline)
            {
                throw new ArgumentException("Urutan tenggat harus: penetapan sasaran, evaluasi mandiri, penilaian atasan, lalu kalibrasi.");
            }

            var codeLower = code.ToLower();
            var sameCode = await _uow.PerformanceCycles.Where(x => x.CycleCode.ToLower() == codeLower).Select(x => x.Status).FirstOrDefaultAsync(cancellationToken);
            if (sameCode != null)
            {
                throw new InvalidOperationException($"Kode siklus {code} sudah dipakai ({StageLabel(sameCode)}). Gunakan kode lain.");
            }

            // PRF-B1 & VR-PRF-01: Larangan Overlapping Periode Kinerja Aktif
            var hasOverlap = await _uow.PerformanceCycles.AnyAsync(x =>
                x.CycleType == dto.CycleType &&
                x.Status != "CLOSED" &&
                x.Status != "CANCELLED" &&
                ((dto.StartDate >= x.StartDate && dto.StartDate <= x.EndDate) ||
                 (dto.EndDate >= x.StartDate && dto.EndDate <= x.EndDate) ||
                 (dto.StartDate <= x.StartDate && dto.EndDate >= x.EndDate)),
                cancellationToken);

            if (hasOverlap)
            {
                throw new InvalidOperationException("Konflik jadwal: Masih terdapat siklus kinerja aktif pada rentang tanggal tersebut yang belum ditutup resmi (VR-PRF-01, PRF-B1).");
            }

            var cycle = new HrdPerformanceCycle
            {
                Id = Guid.NewGuid(),
                CycleCode = code,
                CycleTitle = name,
                EvaluationYear = dto.StartDate.Year,
                CycleType = dto.CycleType,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                GoalSettingDeadline = dto.GoalSettingDeadline,
                SelfAssessmentDeadline = dto.SelfAssessmentDeadline,
                ManagerAssessmentDeadline = dto.ManagerAssessmentDeadline,
                CalibrationDeadline = dto.CalibrationDeadline,
                Status = "DRAFT",
                Description = dto.Description,
                IsActive = true,
                CreateBy = createdBy,
                CreateDateTime = DateTime.UtcNow,
                UpdateBy = createdBy,
                UpdateDateTime = DateTime.UtcNow
            };

            await _uow.AddAsync(cycle, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return await GetCycleByIdAsync(cycle.Id, cancellationToken);
        }

        private static readonly Dictionary<string, string> CycleStageLabels = new()
        {
            { "DRAFT", "Draf" },
            { "GOAL_SETTING", "Penetapan Sasaran" },
            { "ACTIVE_ASSESSMENT", "Penilaian Berjalan" },
            { "CALIBRATION", "Kalibrasi" },
            { "CLOSED", "Ditutup" },
            { "CANCELLED", "Dibatalkan" }
        };

        private static string StageLabel(string? status) =>
            status != null && CycleStageLabels.TryGetValue(status, out var label) ? label : (status ?? "-");

        public async Task<bool> TransitionCycleStatusAsync(Guid cycleId, string newStatus, Guid updatedBy, CancellationToken cancellationToken = default)
        {
            var cycle = await _uow.PerformanceCycles.FirstOrDefaultAsync(x => x.Id == cycleId, cancellationToken);
            if (cycle == null)
                throw new KeyNotFoundException($"Siklus kinerja ID {cycleId} tidak ditemukan.");

            // VR-PRF-02: Validasi State Transition
            var validTransitions = new Dictionary<string, List<string>>
            {
                { "DRAFT", new() { "GOAL_SETTING", "CANCELLED" } },
                { "GOAL_SETTING", new() { "ACTIVE_ASSESSMENT", "CANCELLED" } },
                { "ACTIVE_ASSESSMENT", new() { "CALIBRATION" } },
                { "CALIBRATION", new() { "CLOSED" } },
                { "CLOSED", new() }
            };

            // PLAN-REPAIR-014 M1: status tujuan wajib dikenal; pesan memakai nama tahap yang dibaca pengguna.
            if (!CycleStageLabels.ContainsKey(newStatus ?? string.Empty))
            {
                throw new ArgumentException("Tahap tujuan siklus tidak dikenal.");
            }

            // Tahap yang tidak punya lanjutan (Ditutup, Dibatalkan) tidak bisa dipindah ke mana pun.
            if (!validTransitions.TryGetValue(cycle.Status, out var nextStages) || !nextStages.Contains(newStatus!))
            {
                throw new InvalidOperationException($"Siklus berstatus {StageLabel(cycle.Status)} tidak dapat dipindah ke tahap {StageLabel(newStatus)}.");
            }

            cycle.Status = newStatus!;
            cycle.UpdateBy = updatedBy;
            cycle.UpdateDateTime = DateTime.UtcNow;
            if (newStatus == "CLOSED" || newStatus == "CANCELLED")
            {
                cycle.IsActive = false;
            }

            _uow.Update(cycle);
            await _uow.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<List<KpiMetricCatalogDto>> GetKpiCatalogsAsync(string? category = null, string? targetProfession = null, bool includeInactive = false, CancellationToken cancellationToken = default)
        {
            var query = _uow.KpiMetricCatalogs.Where(x => includeInactive || x.IsActive);
            if (!string.IsNullOrEmpty(category))
                query = query.Where(x => x.Category == category);
            if (!string.IsNullOrEmpty(targetProfession) && targetProfession != "ALL")
                query = query.Where(x => x.TargetProfessionGroup == targetProfession || x.TargetProfessionGroup == "ALL");

            var metrics = await query.OrderBy(x => x.MetricCode).ToListAsync(cancellationToken);

            return metrics.Select(ToDto).ToList();
        }

        public async Task<KpiMetricCatalogDto> CreateKpiCatalogAsync(CreateKpiMetricCatalogRequestDto dto, Guid createdBy, CancellationToken cancellationToken = default)
        {
            var code = dto.MetricCode?.Trim() ?? string.Empty;
            if (code.Length is 0 or > 50) throw new ArgumentException("Kode indikator wajib diisi, paling panjang 50 huruf.");
            if (dto.ComponentType is not (PerformanceScoreCalculator.KpiComponent or PerformanceScoreCalculator.BehaviorComponent))
                throw new ArgumentException("Komponen indikator harus KPI atau perilaku.");

            var codeLower = code.ToLower();
            if (await _uow.KpiMetricCatalogs.AnyAsync(x => x.MetricCode.ToLower() == codeLower, cancellationToken))
                throw new InvalidOperationException($"Indikator dengan kode {code} sudah terdaftar.");

            var metric = new MstKpiMetricCatalog
            {
                Id = Guid.NewGuid(),
                MetricCode = code,
                ComponentType = dto.ComponentType,
                ScoringRubricJson = dto.ScoringRubricJson,
                CreateBy = createdBy,
                CreateDateTime = DateTime.UtcNow
            };
            Apply(metric, dto.MetricName, dto.Category, dto.TargetProfessionGroup, dto.UnitOfMeasure, dto.TargetPolarity, dto.DefaultTargetValue, dto.IsActive, createdBy);

            await _uow.AddAsync(metric, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);
            return ToDto(metric);
        }

        /// <summary>PLAN-REPAIR-050 M10: ubah atau nonaktifkan indikator. Kode dan komponennya tetap karena dirujuk lembar penilaian lama.</summary>
        public async Task<KpiMetricCatalogDto> UpdateKpiCatalogAsync(Guid id, UpdateKpiMetricCatalogRequestDto dto, Guid updatedBy, CancellationToken cancellationToken = default)
        {
            var metric = await _uow.KpiMetricCatalogs.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw new KeyNotFoundException("Indikator tidak ditemukan.");
            Apply(metric, dto.MetricName, dto.Category, dto.TargetProfessionGroup, dto.UnitOfMeasure, dto.TargetPolarity, dto.DefaultTargetValue, dto.IsActive, updatedBy);
            _uow.Update(metric);
            await _uow.SaveChangesAsync(cancellationToken);
            return ToDto(metric);
        }

        private static void Apply(MstKpiMetricCatalog metric, string? name, string? category, string? professionGroup, string? unit, string? polarity, decimal target, bool isActive, Guid actorId)
        {
            metric.MetricName = Text(name, "Nama indikator", 150);
            metric.Category = Text(category, "Kategori", 50);
            metric.UnitOfMeasure = Text(unit, "Satuan ukur", 30);
            var group = string.IsNullOrWhiteSpace(professionGroup) ? PerformanceProfessionGroup.All : professionGroup.Trim().ToUpperInvariant();
            metric.TargetProfessionGroup = PerformanceProfessionGroup.Values.Contains(group) || group == metric.TargetProfessionGroup
                ? group
                : throw new ArgumentException("Kelompok profesi harus Semua, Medis, Keperawatan, Farmasi, Penunjang, atau Administrasi.");
            metric.TargetPolarity = polarity is "POSITIVE" or "NEGATIVE" ? polarity : throw new ArgumentException("Arah target tidak dikenal.");
            metric.DefaultTargetValue = target;
            metric.IsActive = isActive;
            metric.UpdateBy = actorId;
            metric.UpdateDateTime = DateTime.UtcNow;
        }

        private static string Text(string? value, string label, int maxLength)
        {
            var text = value?.Trim() ?? string.Empty;
            return text.Length is 0 || text.Length > maxLength ? throw new ArgumentException($"{label} wajib diisi, paling panjang {maxLength} huruf.") : text;
        }

        private static KpiMetricCatalogDto ToDto(MstKpiMetricCatalog m) => new()
        {
            Id = m.Id,
            MetricCode = m.MetricCode,
            MetricName = m.MetricName,
            ComponentType = m.ComponentType,
            Category = m.Category,
            TargetProfessionGroup = m.TargetProfessionGroup,
            UnitOfMeasure = m.UnitOfMeasure ?? string.Empty,
            TargetPolarity = m.TargetPolarity,
            DefaultTargetValue = m.DefaultTargetValue ?? 0m,
            ScoringRubricJson = m.ScoringRubricJson,
            IsActive = m.IsActive
        };
    }
}

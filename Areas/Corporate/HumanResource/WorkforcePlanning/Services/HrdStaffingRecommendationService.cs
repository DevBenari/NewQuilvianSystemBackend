using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services
{
    /// <summary>
    /// Layanan kalkulasi rekomendasi kebutuhan tenaga kerja per baris standar (BE-HRD-035).
    /// Mengimplementasikan rumus Backend Architecture Bagian 16.9 dan kriteria 4:
    /// - FixedMinimum: MinimumHeadcount
    /// - WorkloadRatio: (WorkloadValue ÷ RatioWorkloadQuantity × RatioStaffQuantity) per shift × ShiftsPerDay × ReliefFactor
    /// - ServiceCoverage: ShiftsPerDay × StaffPerShift × ReliefFactor
    /// </summary>
    public sealed class HrdStaffingRecommendationService : IHrdStaffingRecommendationService
    {
        private static readonly CultureInfo IdCulture = new("id-ID");
        private readonly ApplicationDbContext _dbContext;

        public HrdStaffingRecommendationService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<StaffingRecommendationResponse> CalculateRecommendationAsync(
            HrdStaffingStandard standard,
            DateOnly periodStartDate,
            CancellationToken cancellationToken = default)
        {
            if (standard == null)
            {
                throw new ArgumentNullException(nameof(standard));
            }

            var activeLines = standard.Lines.Where(l => !l.IsDelete).ToList();
            var needsWorkload = activeLines.Any(l => l.CalculationMethod == StaffingCalculationMethod.WorkloadRatio);

            // Ambil angka beban kerja hanya bila ada baris dengan metode Rasio Beban Kerja;
            // metode Jumlah Tetap dan Cakupan Layanan tidak bergantung pada Angka Beban.
            var workloads = needsWorkload
                ? await _dbContext.HrdStaffingWorkloadInputs.AsNoTracking()
                    .Where(w => w.OrganizationUnitId == standard.OrganizationUnitId &&
                                !w.IsDelete &&
                                w.PeriodStartDate <= periodStartDate &&
                                w.PeriodEndDate >= periodStartDate)
                    .ToListAsync(cancellationToken)
                : new List<HrdStaffingWorkloadInput>();

            var workloadMap = workloads
                .GroupBy(w => w.PositionId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(w => w.PeriodStartDate).First());

            var response = new StaffingRecommendationResponse
            {
                StaffingStandardId = standard.Id,
                StandardNumber = standard.StandardNumber,
                VersionNumber = standard.VersionNumber,
                OrganizationUnitId = standard.OrganizationUnitId,
                OrganizationUnitName = standard.OrganizationUnit?.UnitName,
                PeriodStartDate = periodStartDate,
                HasSavedLines = activeLines.Count > 0,
                SavedLineCount = activeLines.Count,
                StatusMessage = activeLines.Count == 0
                    ? "Belum ada baris standar tersimpan. Tambahkan baris jabatan dan klik Simpan Draf terlebih dahulu."
                    : "Rekomendasi kebutuhan tenaga kerja berhasil dihitung.",
                Lines = new List<StaffingLineRecommendationResponse>()
            };

            foreach (var line in activeLines)
            {
                var posCode = line.Position?.PositionCode;
                var posName = line.Position?.PositionName;
                var workloadUnit = string.IsNullOrWhiteSpace(line.WorkloadUnit) ? null : line.WorkloadUnit.Trim();

                decimal? recommendedQuantity = null;
                string? breakdown = null;
                string? missingInput = null;
                Guid? workloadInputId = null;
                DateOnly? workloadPeriodStartDate = null;
                DateOnly? workloadPeriodEndDate = null;
                decimal? workloadValueUsed = null;
                bool? isWorkloadUnitVerified = null;
                string? workloadUnitWarning = null;

                var hasValidRounding = Enum.IsDefined(typeof(StaffingRoundingMethod), line.RoundingMethod) &&
                                       line.RoundingMethod != 0;

                if (!hasValidRounding)
                {
                    missingInput = "cara pembulatan belum dipilih";
                }
                else
                {
                    switch (line.CalculationMethod)
                    {
                        case StaffingCalculationMethod.FixedMinimum:
                            if (!line.MinimumHeadcount.HasValue || line.MinimumHeadcount.Value <= 0m)
                            {
                                missingInput = "angka minimum tenaga belum diisi atau tidak valid";
                            }
                            else
                            {
                                var fixedMin = line.MinimumHeadcount.Value;
                                recommendedQuantity = ApplyRounding(fixedMin, line.RoundingMethod);
                                breakdown = $"Jumlah tetap: {FormatNumber(fixedMin)} → {FormatNumber(recommendedQuantity.Value)}";
                            }
                            break;

                        case StaffingCalculationMethod.WorkloadRatio:
                            var workloadRatioMissing = new List<string>();
                            if (!line.RatioWorkloadQuantity.HasValue || line.RatioWorkloadQuantity.Value <= 0m)
                                workloadRatioMissing.Add("angka rasio beban belum diisi atau tidak valid");
                            if (!line.RatioStaffQuantity.HasValue || line.RatioStaffQuantity.Value <= 0m)
                                workloadRatioMissing.Add("angka rasio tenaga belum diisi atau tidak valid");
                            if (string.IsNullOrWhiteSpace(workloadUnit))
                                workloadRatioMissing.Add("satuan beban belum diisi");
                            if (!line.ShiftsPerDay.HasValue || line.ShiftsPerDay.Value <= 0)
                                workloadRatioMissing.Add("jumlah shift per hari belum diisi atau tidak valid");
                            if (!line.ReliefFactor.HasValue || line.ReliefFactor.Value < 1.00m)
                                workloadRatioMissing.Add("faktor cadangan belum dipilih atau kurang dari 1,00");

                            if (workloadRatioMissing.Count > 0)
                            {
                                missingInput = string.Join("; ", workloadRatioMissing);
                            }
                            else if (!workloadMap.TryGetValue(line.PositionId, out var workloadInput))
                            {
                                // Kriteria 4: Angka beban belum diisi → rekomendasi null dan missingInput "angka beban belum diisi", BUKAN 0
                                missingInput = "angka beban belum diisi";
                            }
                            else
                            {
                                var workload = workloadInput.WorkloadValue;
                                var ratioWorkload = line.RatioWorkloadQuantity!.Value;
                                var ratioStaff = line.RatioStaffQuantity!.Value;
                                var shifts = line.ShiftsPerDay!.Value;
                                var relief = line.ReliefFactor!.Value;

                                var perShift = (workload / ratioWorkload) * ratioStaff;
                                var subtotal = perShift * shifts;
                                var beforeRounding = subtotal * relief;
                                recommendedQuantity = ApplyRounding(beforeRounding, line.RoundingMethod);

                                workloadInputId = workloadInput.Id;
                                workloadPeriodStartDate = workloadInput.PeriodStartDate;
                                workloadPeriodEndDate = workloadInput.PeriodEndDate;
                                workloadValueUsed = workload;
                                // WFP-008: Tabel HrdStaffingWorkloadInput belum menyimpan kolom WorkloadUnit terverifikasi.
                                isWorkloadUnitVerified = false;
                                workloadUnitWarning = $"Satuan angka beban input belum terverifikasi secara terstruktur; pastikan nilai {FormatNumber(workload)} menggunakan satuan '{workloadUnit}'.";

                                breakdown = $"{FormatNumber(workload)} ÷ {FormatNumber(ratioWorkload)} × {FormatNumber(ratioStaff)} = {FormatNumber(perShift)} per shift; {FormatNumber(perShift)} × {shifts} = {FormatNumber(subtotal)}; {FormatNumber(subtotal)} × {FormatNumber(relief)} = {FormatNumber(beforeRounding)} → {FormatNumber(recommendedQuantity.Value)} ({workloadUnit}; satuan input belum terverifikasi)";
                            }
                            break;

                        case StaffingCalculationMethod.ServiceCoverage:
                            var coverageMissing = new List<string>();
                            if (!line.ShiftsPerDay.HasValue || line.ShiftsPerDay.Value <= 0)
                                coverageMissing.Add("jumlah shift per hari belum diisi atau tidak valid");
                            if (!line.StaffPerShift.HasValue || line.StaffPerShift.Value <= 0m)
                                coverageMissing.Add("jumlah tenaga per shift belum diisi atau tidak valid");
                            if (!line.ReliefFactor.HasValue || line.ReliefFactor.Value < 1.00m)
                                coverageMissing.Add("faktor cadangan belum dipilih atau kurang dari 1,00");

                            if (coverageMissing.Count > 0)
                            {
                                missingInput = string.Join("; ", coverageMissing);
                            }
                            else
                            {
                                var coverageShifts = line.ShiftsPerDay!.Value;
                                var staffPerShift = line.StaffPerShift!.Value;
                                var coverageRelief = line.ReliefFactor!.Value;

                                var coverageSubtotal = coverageShifts * staffPerShift;
                                var coverageBeforeRounding = coverageSubtotal * coverageRelief;
                                recommendedQuantity = ApplyRounding(coverageBeforeRounding, line.RoundingMethod);

                                breakdown = $"{coverageShifts} × {FormatNumber(staffPerShift)} = {FormatNumber(coverageSubtotal)}; {FormatNumber(coverageSubtotal)} × {FormatNumber(coverageRelief)} = {FormatNumber(coverageBeforeRounding)} → {FormatNumber(recommendedQuantity.Value)}";
                            }
                            break;

                        case StaffingCalculationMethod.WorkloadAnalysis:
                            missingInput = "Metode Analisis Beban Kerja belum didukung";
                            break;

                        default:
                            missingInput = "metode perhitungan tidak valid";
                            break;
                    }
                }

                response.Lines.Add(new StaffingLineRecommendationResponse
                {
                    PositionId = line.PositionId,
                    PositionCode = posCode,
                    PositionName = posName,
                    CalculationMethod = line.CalculationMethod,
                    RecommendedQuantity = recommendedQuantity,
                    Breakdown = breakdown,
                    MissingInput = missingInput,
                    WorkloadUnit = workloadUnit,
                    WorkloadInputId = workloadInputId,
                    WorkloadPeriodStartDate = workloadPeriodStartDate,
                    WorkloadPeriodEndDate = workloadPeriodEndDate,
                    WorkloadValueUsed = workloadValueUsed,
                    IsWorkloadUnitVerified = isWorkloadUnitVerified,
                    WorkloadUnitWarning = workloadUnitWarning
                });
            }

            return response;
        }

        public static decimal ApplyRounding(decimal value, StaffingRoundingMethod method)
        {
            return method switch
            {
                StaffingRoundingMethod.Ceiling => Math.Ceiling(value),
                StaffingRoundingMethod.Floor => Math.Floor(value),
                StaffingRoundingMethod.Nearest => Math.Round(value, MidpointRounding.AwayFromZero),
                StaffingRoundingMethod.NoRounding => value,
                _ => Math.Ceiling(value)
            };
        }

        private static string FormatNumber(decimal value)
        {
            return value.ToString("0.##", IdCulture);
        }
    }
}

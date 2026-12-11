using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.DTOs;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services
{
    /// <summary>
    /// Layanan estimasi biaya penambahan headcount dari gaji tengah grade dan penyamaran biaya (BE-HRD-038).
    /// </summary>
    public sealed class HrdWorkforcePlanningCostService : IHrdWorkforcePlanningCostService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<HrdWorkforcePlanningCostService> _logger;
        private readonly AccessPermissionService? _accessPermissionService;

        public HrdWorkforcePlanningCostService(
            ApplicationDbContext dbContext,
            ILogger<HrdWorkforcePlanningCostService> logger,
            AccessPermissionService? accessPermissionService = null)
        {
            _dbContext = dbContext;
            _logger = logger;
            _accessPermissionService = accessPermissionService;
        }

        public async Task<CostEstimationResult> CalculateEstimatedCostAsync(
            Guid? salaryGradeId,
            decimal workloadPortion,
            int months,
            DateOnly asOfDate,
            ClaimsPrincipal? user,
            CancellationToken cancellationToken = default)
        {
            var isCostVisible = await HasCostReadPermissionAsync(user, cancellationToken);
            var internalCost = await CalculateInternalEstimatedCostAsync(
                salaryGradeId,
                workloadPortion,
                months,
                asOfDate,
                cancellationToken);

            if (internalCost.RateStatus == CostRateStatus.RateUnavailable)
            {
                return new CostEstimationResult
                {
                    EstimatedCost = null,
                    MidpointSalary = null,
                    Months = internalCost.Months,
                    WorkloadPortion = internalCost.WorkloadPortion,
                    RateStatus = CostRateStatus.RateUnavailable,
                    Note = internalCost.Note,
                    CostVisible = isCostVisible
                };
            }

            if (!isCostVisible)
            {
                return new CostEstimationResult
                {
                    EstimatedCost = null,
                    MidpointSalary = null,
                    Months = internalCost.Months,
                    WorkloadPortion = internalCost.WorkloadPortion,
                    RateStatus = CostRateStatus.Available,
                    Note = "Biaya disamarkan (tidak memiliki wewenang akses biaya)",
                    CostVisible = false
                };
            }

            return internalCost;
        }

        public async Task<CostEstimationResult> CalculateInternalEstimatedCostAsync(
            Guid? salaryGradeId,
            decimal workloadPortion,
            int months,
            DateOnly asOfDate,
            CancellationToken cancellationToken = default)
        {
            if (!salaryGradeId.HasValue || salaryGradeId.Value == Guid.Empty)
            {
                return new CostEstimationResult
                {
                    EstimatedCost = null,
                    MidpointSalary = null,
                    Months = months,
                    WorkloadPortion = workloadPortion,
                    RateStatus = CostRateStatus.RateUnavailable,
                    Note = "Grade gaji tidak dipilih",
                    CostVisible = true
                };
            }

            var asOfDateTime = asOfDate.ToDateTime(TimeOnly.MinValue);

            var salaryGrade = await _dbContext.MstSalaryGrades
                .AsNoTracking()
                .Where(g => !g.IsDelete &&
                            g.Id == salaryGradeId.Value &&
                            g.IsActive &&
                            (!g.EffectiveStartDate.HasValue || g.EffectiveStartDate.Value <= asOfDateTime) &&
                            (!g.EffectiveEndDate.HasValue || g.EffectiveEndDate.Value >= asOfDateTime))
                .FirstOrDefaultAsync(cancellationToken);

            if (salaryGrade == null || salaryGrade.MidpointSalary <= 0m)
            {
                _logger.LogInformation("Tarif gaji tengah tidak tersedia untuk SalaryGradeId={SalaryGradeId}", salaryGradeId);

                return new CostEstimationResult
                {
                    EstimatedCost = null,
                    MidpointSalary = null,
                    Months = months,
                    WorkloadPortion = workloadPortion,
                    RateStatus = CostRateStatus.RateUnavailable,
                    Note = "Tarif gaji tengah belum diatur untuk grade ini",
                    CostVisible = true
                };
            }

            var midpoint = salaryGrade.MidpointSalary;
            var estimatedCost = workloadPortion * midpoint * months;

            return new CostEstimationResult
            {
                EstimatedCost = estimatedCost,
                MidpointSalary = midpoint,
                Months = months,
                WorkloadPortion = workloadPortion,
                RateStatus = CostRateStatus.Available,
                Note = "Estimasi berdasarkan gaji tengah grade",
                CostVisible = true
            };
        }

        public bool HasCostReadPermission(ClaimsPrincipal? user)
        {
            if (user == null) return false;

            // Memeriksa role berwenang atau claim permission WorkforcePlanningCost:Read
            if (user.IsInRole("SuperAdmin") ||
                user.IsInRole("Admin") ||
                user.IsInRole("FinanceAdmin") ||
                user.IsInRole("FinanceManager") ||
                user.IsInRole("HospitalDirector") ||
                user.IsInRole("HRManager"))
            {
                return true;
            }

            // Memeriksa claim permission khusus
            return user.HasClaim("permission", "WorkforcePlanningCost:Read") ||
                   user.HasClaim("permission", "WorkforcePlanning:CostRead");
        }

        public async Task<bool> HasCostReadPermissionAsync(
            ClaimsPrincipal? user,
            CancellationToken cancellationToken = default)
        {
            if (user == null) return false;

            if (HasCostReadPermission(user))
            {
                return true;
            }

            if (_accessPermissionService != null)
            {
                return await _accessPermissionService.HasAccessAsync(user, "WorkforcePlanningCost", "Read");
            }

            return false;
        }

        public decimal? MaskCost(decimal? cost, ClaimsPrincipal? user)
        {
            return HasCostReadPermission(user) ? cost : null;
        }
    }
}

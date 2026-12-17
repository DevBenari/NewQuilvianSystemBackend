using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services
{
    /// <summary>Plafon dan kelas kamar yang berlaku untuk satu orang pada satu paket manfaat.</summary>
    public sealed record BenefitPlanCoverage(decimal? CoverageLimitAmount, string? InpatientRoomClass, string? GradeCode, string? GradeName, bool IsGradeRuleApplied);

    /// <summary>
    /// PLAN-REPAIR-049 M5: aturan golongan paket (plafon khusus dan kelas kamar) dulu tersimpan tetapi tidak pernah dipakai.
    /// Golongan dibaca dari penetapan gaji utama yang sah menurut kebijakan Penggajian: persetujuan manual hanya disyaratkan bila
    /// Payroll:Policy:RequireApprovedSalaryAssignment menyala (PAY-BE-FIX-008). Tanpa golongan atau tanpa aturan yang cocok, plafon
    /// paket yang berlaku.
    /// </summary>
    public static class BenefitPlanCoverageResolver
    {
        private const string Permanent = "Permanent";
        private const string Contract = "Contract";
        private const string Probation = "Probation";
        private const string AllTypes = "All";

        public static async Task<BenefitPlanCoverage> ResolveAsync(
            ApplicationDbContext dbContext, MstBenefitPlan plan, Guid workforceProfileId, bool requireApprovedSalary, CancellationToken cancellationToken)
        {
            var rules = await dbContext.HrdBenefitGradeEligibilities.AsNoTracking()
                .Where(x => x.BenefitPlanId == plan.Id && !x.IsDelete && x.IsActive)
                .ToListAsync(cancellationToken);
            var grade = await FindGradeAsync(dbContext, workforceProfileId, requireApprovedSalary, cancellationToken);

            HrdBenefitGradeEligibility? rule = null;
            if (grade is not null)
            {
                var forGrade = rules.Where(x => string.Equals(x.GradeLevelCode, grade.Value.Code, StringComparison.OrdinalIgnoreCase)).ToList();
                if (forGrade.Count > 0)
                {
                    var employmentType = await FindEmploymentTypeAsync(dbContext, workforceProfileId, cancellationToken);
                    rule = forGrade.FirstOrDefault(x => string.Equals(x.EmploymentTypeCode, employmentType, StringComparison.OrdinalIgnoreCase))
                        ?? forGrade.FirstOrDefault(x => string.Equals(x.EmploymentTypeCode, AllTypes, StringComparison.OrdinalIgnoreCase));
                }
            }

            // Tanpa aturan yang cocok, kelas hanya dapat dipastikan bila semua aturan paket menunjuk kelas yang sama.
            var classes = rules.Select(x => x.InpatientRoomClass).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
            var roomClass = rule is not null ? rule.InpatientRoomClass : classes.Count == 1 ? classes[0] : null;
            var limit = rule?.SpecificAnnualLimit is > 0 ? rule.SpecificAnnualLimit : plan.CoverageLimitAmount;
            return new BenefitPlanCoverage(limit, roomClass, grade?.Code, grade?.Name, rule is not null);
        }

        private static async Task<(string Code, string Name)?> FindGradeAsync(
            ApplicationDbContext dbContext, Guid workforceProfileId, bool requireApprovedSalary, CancellationToken cancellationToken)
        {
            var today = AppDateTimeHelper.OperationalDate();
            var grade = await (from s in dbContext.WfpSalaryAssignments.AsNoTracking()
                               join g in dbContext.MstEmployeeGrades.AsNoTracking() on s.EmployeeGradeId equals g.Id
                               where s.WorkforceProfileId == workforceProfileId && !s.IsDelete && s.IsActive && s.IsPrimary
                                     && (!requireApprovedSalary || (s.ApprovedAt != null && s.ApprovedByUserId != null))
                                     && s.EffectiveStartDate <= today && (s.EffectiveEndDate == null || s.EffectiveEndDate >= today)
                                     && !g.IsDelete
                               orderby s.EffectiveStartDate descending
                               select new { g.GradeCode, g.GradeName })
                .FirstOrDefaultAsync(cancellationToken);
            return grade is null ? null : (grade.GradeCode, grade.GradeName);
        }

        /// <summary>Jenis kepegawaian HR diterjemahkan ke pilihan pada aturan golongan (Tetap, Kontrak, Masa Percobaan).</summary>
        private static async Task<string> FindEmploymentTypeAsync(
            ApplicationDbContext dbContext, Guid workforceProfileId, CancellationToken cancellationToken)
        {
            var userType = await dbContext.MstWorkforceProfiles.AsNoTracking()
                .Where(x => x.Id == workforceProfileId).Select(x => x.UserType).FirstOrDefaultAsync(cancellationToken);
            if (userType == UserType.PermanentDoctor) return Permanent;

            var employee = await dbContext.MstEmployees.AsNoTracking()
                .Where(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete)
                .Select(x => new { x.ProbationEndDate, Code = x.EmploymentType != null ? x.EmploymentType.EmploymentTypeCode : null })
                .FirstOrDefaultAsync(cancellationToken);
            if (employee is null) return Permanent;
            if (employee.ProbationEndDate.HasValue && employee.ProbationEndDate.Value.Date >= AppDateTimeHelper.OperationalDate()) return Probation;
            return (employee.Code ?? string.Empty).Trim().ToUpperInvariant() switch
            {
                "KONTRAK" or "CONTRACT" or "PKWT" => Contract,
                _ => Permanent
            };
        }
    }
}

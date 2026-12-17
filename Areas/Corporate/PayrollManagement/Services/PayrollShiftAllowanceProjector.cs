using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.AttendanceAndSchedule.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Repositories;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Menerjemahkan kebijakan Tunjangan Shift (<see cref="MstShiftAllowancePolicy"/>) dan kehadiran harian yang sudah diserahkan HRD ke
/// Payroll Run (<see cref="PrlPayrollAttendanceInput"/>) menjadi tunjangan per pegawai untuk periode run. Hasilnya objek
/// <see cref="PrlWorkforceAllowance"/> di memori (tidak pernah disimpan), diproses mesin hitung persis seperti tunjangan pegawai: pagar
/// ganda terhadap Struktur Gaji, pajak, dan batas maksimum jenis. Hanya dipanggil bila saklar
/// <c>Payroll:Policy:EnableShiftAllowanceInPayroll</c> menyala.
///
/// Aturan (keputusan pemilik 2026-12-17, rancangan Tunjangan Shift):
///   - Dibayar otomatis untuk pegawai yang punya kehadiran pada shift dan masuk cakupan kebijakan; tanpa penetapan per pegawai.
///   - Satu hari dihitung bila hadir (IsPresent, bukan absen), punya shift yang bukan shift libur, dan memenuhi syarat kebijakan
///     (menit minimum, shift selesai, jenis hari, hanya shift malam). Shift malam = MstShift.IsNightShift.
///   - Satu hari memakai SATU kebijakan: yang paling spesifik, lalu Priority, lalu IsDefault. Bila masih seri, hari itu tidak dibayar
///     dan pegawai ditahan (pesan jelas), tidak dipilihkan diam-diam.
///   - Kebijakan yang dibatasi Grade Pegawai tidak dinilai (nilai itu belum tersedia di data payroll): dilewati dengan peringatan.
///   - Metode FixedPerShift dan PerHour dihitung. PercentageOfBaseSalary belum (rumus belum diputuskan): dilewati dengan peringatan.
///   - Bila pegawai sudah punya Penghasilan Variabel berkomponen sama dengan jenis tunjangan ini, tunjangan otomatis tidak dibayar
///     dan pegawai ditahan, supaya tidak dibayar dua kali.
/// </summary>
internal static class PayrollShiftAllowanceProjector
{
    public const string FixedPerShift = "FixedPerShift";
    public const string PerHour = "PerHour";
    public const string PercentageOfBaseSalary = "PercentageOfBaseSalary";

    private static readonly HashSet<string> PayingVariableStatuses = new(StringComparer.OrdinalIgnoreCase)
    {
        "Submitted", "Verified", "Approved", "Applied", "Processed", "Posted"
    };

    internal sealed class Result
    {
        /// <summary>Tunjangan hasil proyeksi per WorkforceProfileId.</summary>
        public Dictionary<Guid, List<PrlWorkforceAllowance>> Allowances { get; } = new();

        /// <summary>Penahan pengajuan run per WorkforceProfileId (kebijakan seri, pembayaran ganda).</summary>
        public Dictionary<Guid, string> Holds { get; } = new();

        /// <summary>Peringatan per WorkforceProfileId (kebijakan dilewati).</summary>
        public Dictionary<Guid, List<string>> Warnings { get; } = new();
    }

    private sealed record DayFact(
        DateOnly Date, Guid? ShiftId, Guid? SiteId, Guid? UnitId, int ActualMinutes, bool IsHoliday, bool IsComplete);

    private sealed record ShiftFact(Guid Id, Guid? ShiftGroupId, bool IsNight, bool IsOff);

    private sealed record Candidate(MstShiftAllowancePolicy Policy, int Specificity);

    private sealed class PolicyTotal
    {
        public required MstShiftAllowancePolicy Policy { get; init; }
        public int Shifts { get; set; }
        public int Minutes { get; set; }
    }

    public static async Task<Result> ProjectAsync(
        ApplicationDbContext dbContext,
        IReadOnlyCollection<PrlPayrollRunEmployee> employees,
        IReadOnlyDictionary<Guid, List<WfpSalaryAssignment>> salaryAssignments,
        DateTime periodStart,
        DateTime periodEnd,
        CancellationToken cancellationToken)
    {
        var result = new Result();
        if (employees.Count == 0) return result;

        var allPolicies = await dbContext.Set<MstShiftAllowancePolicy>().AsNoTracking()
            .Where(p => !p.IsDelete && p.IsActive
                && (p.EffectiveStartDate == null || p.EffectiveStartDate <= periodEnd)
                && (p.EffectiveEndDate == null || p.EffectiveEndDate >= periodStart))
            .ToListAsync(cancellationToken);
        if (allPolicies.Count == 0) return result;

        var typeIds = allPolicies.Select(p => p.AllowanceTypeId).Distinct().ToList();
        var types = await dbContext.MstAllowanceTypes.AsNoTracking()
            .Where(t => !t.IsDelete && t.IsActive && typeIds.Contains(t.Id))
            .ToDictionaryAsync(t => t.Id, cancellationToken);

        // Kebijakan dengan jenis tunjangan yang sudah tidak aktif tidak dibayar. Yang dibatasi Grade Pegawai tidak dapat dinilai.
        var policies = allPolicies.Where(p => types.ContainsKey(p.AllowanceTypeId) && !p.EmployeeGradeId.HasValue).ToList();
        var gradeLimited = allPolicies.Where(p => types.ContainsKey(p.AllowanceTypeId) && p.EmployeeGradeId.HasValue).ToList();
        if (policies.Count == 0 && gradeLimited.Count == 0) return result;

        var workforceIds = employees.Select(e => e.WorkforceProfileId).Distinct().ToList();
        var employeeScopes = new Dictionary<Guid, (Guid CategoryId, Guid TypeId)>();
        foreach (var item in await dbContext.MstEmployees.AsNoTracking()
                     .Where(x => !x.IsDelete && workforceIds.Contains(x.WorkforceProfileId))
                     .Select(x => new { x.WorkforceProfileId, x.EmployeeCategoryId, x.EmploymentTypeId })
                     .ToListAsync(cancellationToken))
            employeeScopes[item.WorkforceProfileId] = (item.EmployeeCategoryId, item.EmploymentTypeId);

        var dailyIds = employees
            .SelectMany(e => e.AttendanceInputs)
            .Where(a => !a.IsDelete && a.IsActive && a.AttendanceDailyId.HasValue)
            .Select(a => a.AttendanceDailyId!.Value)
            .Distinct()
            .ToList();
        if (dailyIds.Count == 0) return result;

        var dailies = (await dbContext.Set<HrdAttendanceDaily>().AsNoTracking()
                .Where(d => dailyIds.Contains(d.Id))
                .Select(d => new
                {
                    d.Id, d.ShiftId, d.HospitalSiteId, d.OrganizationUnitId, d.IsPresent, d.IsAbsent, d.HasMissingPunch, d.LastCheckOutAt
                })
                .ToListAsync(cancellationToken))
            .ToDictionary(d => d.Id);

        var shiftIds = dailies.Values.Where(d => d.ShiftId.HasValue).Select(d => d.ShiftId!.Value).Distinct().ToList();
        var shifts = (await dbContext.Set<MstShift>().AsNoTracking()
                .Where(s => shiftIds.Contains(s.Id))
                .Select(s => new ShiftFact(s.Id, s.ShiftGroupId, s.IsNightShift, s.IsOffShift))
                .ToListAsync(cancellationToken))
            .ToDictionary(s => s.Id);

        foreach (var employee in employees)
        {
            var workforceId = employee.WorkforceProfileId;
            employeeScopes.TryGetValue(workforceId, out var scope);
            salaryAssignments.TryGetValue(workforceId, out var assignmentList);

            var days = new List<DayFact>();
            foreach (var input in employee.AttendanceInputs.Where(a => !a.IsDelete && a.IsActive && a.AttendanceDailyId.HasValue))
            {
                if (!dailies.TryGetValue(input.AttendanceDailyId!.Value, out var daily)) continue;
                if (!daily.IsPresent || daily.IsAbsent) continue;
                days.Add(new DayFact(
                    input.AttendanceDate, daily.ShiftId, daily.HospitalSiteId, daily.OrganizationUnitId, input.ActualWorkMinutes,
                    input.IsHoliday, !daily.HasMissingPunch && daily.LastCheckOutAt.HasValue));
            }
            if (days.Count == 0) continue;

            var warnings = new List<string>();
            var holds = new List<string>();
            if (gradeLimited.Count > 0)
                warnings.Add("Kebijakan Tunjangan Shift yang dibatasi Grade Pegawai tidak dinilai mesin payroll dan dilewati: "
                    + string.Join(", ", gradeLimited.Select(p => p.ShiftAllowancePolicyName).Distinct()) + ".");

            var totals = new Dictionary<Guid, PolicyTotal>();
            foreach (var day in days.OrderBy(d => d.Date))
            {
                if (!day.ShiftId.HasValue || !shifts.TryGetValue(day.ShiftId.Value, out var shift) || shift.IsOff) continue;

                var assignment = PickAssignment(assignmentList, day.Date);
                var candidates = new List<Candidate>();
                foreach (var policy in policies)
                    if (IsEligible(policy, day, shift, assignment, scope.CategoryId, scope.TypeId))
                        candidates.Add(new Candidate(policy, Specificity(policy)));
                if (candidates.Count == 0) continue;

                var ranked = candidates
                    .OrderByDescending(c => c.Specificity)
                    .ThenByDescending(c => c.Policy.Priority)
                    .ThenByDescending(c => c.Policy.IsDefault)
                    .ToList();
                var top = ranked[0];
                var tied = ranked
                    .Where(c => c.Specificity == top.Specificity && c.Policy.Priority == top.Policy.Priority
                        && c.Policy.IsDefault == top.Policy.IsDefault)
                    .ToList();
                if (tied.Count > 1)
                {
                    holds.Add($"Lebih dari satu kebijakan Tunjangan Shift sama-sama cocok pada {day.Date:dd/MM/yyyy} ("
                        + string.Join(", ", tied.Select(c => c.Policy.ShiftAllowancePolicyName))
                        + "); tunjangan shift pada tanggal itu tidak dihitung. Perbaiki prioritas atau cakupan kebijakan, lalu hitung ulang.");
                    continue;
                }

                if (!totals.TryGetValue(top.Policy.Id, out var total))
                    totals[top.Policy.Id] = total = new PolicyTotal { Policy = top.Policy };
                total.Shifts++;
                total.Minutes += Math.Max(0, day.ActualMinutes);
            }

            // Satu tunjangan per jenis (kebijakan berbeda pada jenis yang sama digabung) supaya tidak terbaca sebagai penetapan ganda.
            var allowances = new List<PrlWorkforceAllowance>();
            foreach (var typeGroup in totals.Values.GroupBy(t => t.Policy.AllowanceTypeId))
            {
                var type = types[typeGroup.Key];
                var parts = new List<object>();
                var formulaParts = new List<string>();
                decimal sum = 0m;
                var currencies = typeGroup.Select(t => t.Policy.CurrencyCode).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                if (currencies.Count > 1)
                {
                    holds.Add($"Kebijakan Tunjangan Shift untuk {type.AllowanceTypeName} memakai lebih dari satu mata uang; tunjangan tidak dihitung.");
                    continue;
                }

                foreach (var total in typeGroup.OrderBy(t => t.Policy.ShiftAllowancePolicyCode, StringComparer.Ordinal))
                {
                    var policy = total.Policy;
                    decimal amount;
                    if (string.Equals(policy.CalculationMethod, FixedPerShift, StringComparison.OrdinalIgnoreCase))
                        amount = total.Shifts * policy.RateAmount;
                    else if (string.Equals(policy.CalculationMethod, PerHour, StringComparison.OrdinalIgnoreCase))
                        amount = Math.Round(total.Minutes / 60m * policy.RateAmount, 2, MidpointRounding.AwayFromZero);
                    else
                    {
                        warnings.Add($"Kebijakan {policy.ShiftAllowancePolicyName} bermetode {policy.CalculationMethod} belum dapat dihitung mesin payroll; "
                            + $"{total.Shifts} shift pada kebijakan itu tidak dibayar.");
                        continue;
                    }

                    var beforeCap = amount;
                    if (policy.MaximumAmountPerPeriod is > 0m && amount > policy.MaximumAmountPerPeriod.Value)
                        amount = policy.MaximumAmountPerPeriod.Value;
                    amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
                    if (amount <= 0m) continue;

                    sum += amount;
                    parts.Add(new
                    {
                        policyId = policy.Id,
                        policyCode = policy.ShiftAllowancePolicyCode,
                        policyName = policy.ShiftAllowancePolicyName,
                        method = policy.CalculationMethod,
                        rate = policy.RateAmount,
                        shifts = total.Shifts,
                        minutes = total.Minutes,
                        amountBeforeCap = beforeCap,
                        maximumAmountPerPeriod = policy.MaximumAmountPerPeriod,
                        amount
                    });
                    formulaParts.Add(string.Equals(policy.CalculationMethod, FixedPerShift, StringComparison.OrdinalIgnoreCase)
                        ? string.Create(CultureInfo.InvariantCulture, $"{total.Shifts} shift x {policy.RateAmount:0.##}")
                        : string.Create(CultureInfo.InvariantCulture, $"{total.Minutes / 60m:0.##} jam x {policy.RateAmount:0.##}"));
                }
                if (sum <= 0m) continue;

                // Penghasilan Variabel berkomponen sama yang masih bisa dibayar: tidak boleh ada dua pembayaran untuk hak yang sama.
                if (type.PayrollComponentId.HasValue
                    && employee.VariableInputs.Any(v => !v.IsDelete && v.IsActive && v.PayrollComponentId == type.PayrollComponentId.Value
                        && PayingVariableStatuses.Contains(v.InputStatus)))
                {
                    holds.Add($"Pegawai sudah punya Penghasilan Variabel untuk {type.AllowanceTypeName} pada periode ini, jadi tunjangan shift otomatis tidak dibayar "
                        + "agar tidak dibayar dua kali. Nonaktifkan salah satunya, lalu hitung ulang.");
                    continue;
                }

                allowances.Add(new PrlWorkforceAllowance
                {
                    Id = StableId($"shift-allowance|{workforceId}|{typeGroup.Key}|{periodStart:yyyyMMdd}"),
                    WorkforceProfileId = workforceId,
                    AllowanceTypeId = typeGroup.Key,
                    AllowanceType = type,
                    PayrollComponentId = type.PayrollComponentId,
                    AssignmentSource = WorkforceAllowanceAssignmentSources.Direct,
                    CalculationMethod = SalaryStructureAllowanceCalculationMethods.FixedAmount,
                    Amount = sum,
                    CurrencyCode = currencies[0],
                    IsTaxable = type.IsTaxable,
                    IsProrated = false,
                    MaximumAmount = type.MaximumAmount,
                    EffectiveStartDate = PayrollDateNormalizer.ToUtcDate(periodStart),
                    EffectiveEndDate = PayrollDateNormalizer.ToUtcDate(periodEnd),
                    AllowanceStatus = WorkforceAllowanceStatuses.Approved,
                    IsActive = true,
                    ActivityFormula = "tunjangan shift dari kehadiran: " + string.Join(" + ", formulaParts) + ", dibatasi maksimum kebijakan bila ada",
                    ActivityDetail = new { source = "ShiftAllowancePolicy", policies = parts }
                });
            }

            if (allowances.Count > 0) result.Allowances[workforceId] = allowances;
            if (holds.Count > 0) result.Holds[workforceId] = string.Join(" ", holds.Distinct());
            if (warnings.Count > 0) result.Warnings[workforceId] = warnings.Distinct().ToList();
        }

        return result;
    }

    private static bool Lenient(Guid? policy, Guid? employee) => !policy.HasValue || !employee.HasValue || policy.Value == employee.Value;

    /// <summary>Banyaknya batasan cakupan yang diisi kebijakan; makin banyak makin spesifik.</summary>
    private static int Specificity(MstShiftAllowancePolicy p) =>
        (p.ShiftId.HasValue ? 1 : 0) + (p.ShiftGroupId.HasValue ? 1 : 0) + (p.SalaryStructureId.HasValue ? 1 : 0)
        + (p.SalaryGradeId.HasValue ? 1 : 0) + (p.OrganizationUnitId.HasValue ? 1 : 0) + (p.HospitalSiteId.HasValue ? 1 : 0)
        + (p.EmployeeCategoryId.HasValue ? 1 : 0) + (p.EmploymentTypeId.HasValue ? 1 : 0);

    private static WfpSalaryAssignment? PickAssignment(List<WfpSalaryAssignment>? list, DateOnly date)
    {
        if (list is null || list.Count == 0) return null;
        var day = date.ToDateTime(TimeOnly.MinValue);
        return list
            .Where(a => a.EffectiveStartDate.Date <= day && (a.EffectiveEndDate == null || a.EffectiveEndDate.Value.Date >= day))
            .OrderByDescending(a => a.IsPrimary)
            .ThenByDescending(a => a.EffectiveStartDate)
            .FirstOrDefault();
    }

    private static bool IsEligible(
        MstShiftAllowancePolicy p, DayFact day, ShiftFact shift, WfpSalaryAssignment? assignment, Guid employeeCategoryId, Guid employeeTypeId)
    {
        var dayStart = day.Date.ToDateTime(TimeOnly.MinValue);
        if (p.EffectiveStartDate.HasValue && p.EffectiveStartDate.Value.Date > dayStart) return false;
        if (p.EffectiveEndDate.HasValue && p.EffectiveEndDate.Value.Date < dayStart) return false;

        if (p.ShiftId.HasValue && p.ShiftId != day.ShiftId) return false;
        if (p.ShiftGroupId.HasValue && p.ShiftGroupId != shift.ShiftGroupId) return false;
        if (p.ApplyOnlyNightShift && !shift.IsNight) return false;

        var weekend = day.Date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        if (day.IsHoliday ? !p.ApplyOnHoliday : weekend ? !p.ApplyOnWeekend : !p.ApplyOnWorkday) return false;

        if (p.RequireCompletedShift && !day.IsComplete) return false;
        if (p.MinimumEligibleMinutes > 0 && day.ActualMinutes < p.MinimumEligibleMinutes) return false;

        if (p.SalaryGradeId.HasValue && p.SalaryGradeId != assignment?.SalaryGradeId) return false;
        if (p.SalaryStructureId.HasValue && p.SalaryStructureId != assignment?.SalaryStructureId) return false;

        return Lenient(p.HospitalSiteId, day.SiteId)
            && Lenient(p.OrganizationUnitId, day.UnitId)
            && Lenient(p.EmployeeCategoryId, employeeCategoryId == Guid.Empty ? null : employeeCategoryId)
            && Lenient(p.EmploymentTypeId, employeeTypeId == Guid.Empty ? null : employeeTypeId);
    }

    /// <summary>Id turunan yang sama untuk pegawai, jenis, dan periode yang sama, supaya baris run tidak berganti-ganti.</summary>
    private static Guid StableId(string key) => new(SHA256.HashData(Encoding.UTF8.GetBytes(key)).AsSpan(0, 16).ToArray());
}

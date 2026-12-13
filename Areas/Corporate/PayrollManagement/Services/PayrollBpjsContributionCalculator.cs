using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>Satu tunjangan sebulan penuh beserta klasifikasinya untuk dasar upah iuran. Null = belum diklasifikasikan.</summary>
public sealed record PayrollBpjsWageComponent(string Name, decimal MonthlyAmount, bool? IsFixedAllowance, bool? IncludeInBpjsWageBase);

/// <summary>Masukan iuran BPJS satu penerima pada satu masa. Nominal sebulan penuh, tanpa prorata (K-09).</summary>
/// <param name="MembershipRequired">False untuk bukan pegawai (tenaga ahli): program tanpa catatan kepesertaan dilewati, bukan "belum diisi".</param>
public sealed record PayrollBpjsContributionInput(
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    bool MembershipRequired,
    IReadOnlyList<PrlBpjsMembership> Memberships,
    IReadOnlyDictionary<string, PrlBpjsProgramRate> Rates,
    decimal MonthlyBaseSalary,
    IReadOnlyList<PayrollBpjsWageComponent> Allowances);

public sealed record PayrollBpjsContributionResult(
    IReadOnlyList<PayrollBpjsContributionSnapshot> Contributions,
    IReadOnlyList<PayrollInsuranceLine> Lines,
    bool BasisComplete,
    IReadOnlyList<string> MissingMessages);

/// <summary>
/// Perhitungan iuran BPJS per program (PAY-BE-FIX-045). Murni, tanpa akses data dan tanpa angka tarif. Urutan sumber nilai:
/// tidak ikut/dikecualikan = nol yang sah; belum dicatat = belum diisi; nominal khusus per sisi; selain itu tarif master x dasar upah
/// (dibatasi batas bawah dan atas). Dasar upah = upah terdaftar bila diisi, bila tidak gaji pokok ditambah tunjangan tetap yang
/// ditandai masuk dasar upah; lembur dan THR tidak masuk. Data yang kurang tidak pernah menjadi Rp0 diam-diam dan tidak menahan
/// hitungan: program ditandai (BasisComplete false) beserta alasannya.
/// </summary>
public static class PayrollBpjsContributionCalculator
{
    public const string StatusAmount = "AMOUNT";
    public const string StatusZero = "ZERO";
    public const string StatusMissing = "MISSING";

    public const string SourceRate = "RATE";
    public const string SourceOverride = "OVERRIDE";
    public const string SourceNotRecorded = "NOT_RECORDED";

    public const string ReasonNotRecorded = "NOT_RECORDED";
    public const string ReasonRateMissing = "RATE_MISSING";
    public const string ReasonWageBaseUnclassified = "WAGE_BASE_UNCLASSIFIED";

    private static readonly string[] MonthNames =
    {
        "Januari", "Februari", "Maret", "April", "Mei", "Juni", "Juli", "Agustus", "September", "Oktober", "November", "Desember"
    };

    public static PayrollBpjsContributionResult Calculate(PayrollBpjsContributionInput input)
    {
        var contributions = new List<PayrollBpjsContributionSnapshot>();
        var lines = new List<PayrollInsuranceLine>();

        // Tetap dan masuk dasar upah ditambahkan; belum diklasifikasikan tidak ditambahkan tetapi disebut namanya.
        var included = input.Allowances
            .Where(a => a.IsFixedAllowance == true && a.IncludeInBpjsWageBase == true)
            .Sum(a => a.MonthlyAmount);
        var unclassified = input.Allowances
            .Where(a => a.MonthlyAmount > 0m && (a.IsFixedAllowance is null || (a.IsFixedAllowance == true && a.IncludeInBpjsWageBase is null)))
            .Select(a => a.Name)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        foreach (var program in PayrollBpjsPrograms.All)
        {
            var membership = input.Memberships
                .Where(m => m.ProgramCode == program && m.EffectiveStartDate <= input.PeriodEnd
                    && (m.EffectiveEndDate == null || m.EffectiveEndDate >= input.PeriodStart))
                .OrderByDescending(m => m.EffectiveStartDate)
                .FirstOrDefault();

            if (membership is null)
            {
                if (input.MembershipRequired)
                    contributions.Add(new PayrollBpjsContributionSnapshot(program, StatusMissing, SourceNotRecorded, null, null, null, null, null,
                        null, null, ReasonNotRecorded, $"{program}: kepesertaan belum dicatat"));
                continue;
            }

            if (membership.ParticipationStatus != PayrollBpjsParticipationStatuses.Enrolled)
            {
                // Tidak ikut dan dikecualikan: nol yang sah; sumbernya kode status kepesertaan itu sendiri.
                contributions.Add(new PayrollBpjsContributionSnapshot(program, StatusZero, membership.ParticipationStatus, membership.Id, null,
                    null, null, null, 0m, 0m, null, null));
                continue;
            }

            var hasEmployeeShare = PayrollBpjsPrograms.HasEmployeeShare(program);
            var employerOverride = membership.EmployerAmountOverride;
            var employeeOverride = hasEmployeeShare ? membership.EmployeeAmountOverride : null;
            var needsRate = employerOverride is null || (hasEmployeeShare && employeeOverride is null);

            PrlBpjsProgramRate? rate = null;
            decimal? wageBase = null;
            string? reason = null;
            string? message = null;
            if (needsRate)
            {
                if (!input.Rates.TryGetValue(program, out rate))
                {
                    reason = ReasonRateMissing;
                    message = $"{program}: tarif untuk {MonthNames[input.PeriodEnd.Month - 1]} {input.PeriodEnd.Year} belum diisi";
                }
                else
                {
                    if (membership.RegisteredWageAmount is { } registered)
                    {
                        wageBase = registered;
                    }
                    else
                    {
                        wageBase = input.MonthlyBaseSalary + included;
                        if (unclassified.Count > 0)
                        {
                            reason = ReasonWageBaseUnclassified;
                            message = $"{program}: tunjangan {string.Join(", ", unclassified.Select(n => $"'{n}'"))} belum ditandai masuk atau tidak masuk dasar upah";
                        }
                    }

                    if (rate.WageFloorAmount is { } floor && wageBase < floor) wageBase = floor;
                    if (rate.WageCapAmount is { } cap && wageBase > cap) wageBase = cap;
                    wageBase = Round(wageBase.Value);
                }
            }

            // Tarif ada selalu berarti dasar upah sudah dibentuk di atas.
            decimal? employer = employerOverride
                ?? (rate is null ? (decimal?)null : RoundToRupiah(wageBase!.Value * rate.EmployerRatePercent / 100m));
            decimal? employee = !hasEmployeeShare
                ? 0m
                : employeeOverride ?? (rate is null ? (decimal?)null : RoundToRupiah(wageBase!.Value * rate.EmployeeRatePercent / 100m));
            var employerRate = employerOverride is null ? rate?.EmployerRatePercent : null;
            var employeeRate = hasEmployeeShare && employeeOverride is null ? rate?.EmployeeRatePercent : null;
            var status = reason == ReasonRateMissing ? StatusMissing : (employer ?? 0m) == 0m && (employee ?? 0m) == 0m ? StatusZero : StatusAmount;
            var source = employerOverride is not null || employeeOverride is not null ? SourceOverride : SourceRate;

            contributions.Add(new PayrollBpjsContributionSnapshot(program, status, source, membership.Id, rate?.Id, wageBase,
                employerRate, employeeRate, employer, employee, reason, message));

            var (employeeCode, employerCode) = ComponentCodes(program);
            var label = PayrollBpjsPrograms.Label(program);
            if (employee is > 0m && employeeCode is not null)
                lines.Add(new PayrollInsuranceLine(employeeCode, $"Iuran {label} - Pegawai", program, true, wageBase ?? 0m, employeeRate ?? 0m, employee.Value));
            if (employer is > 0m)
                lines.Add(new PayrollInsuranceLine(employerCode, $"Iuran {label} - Perusahaan", program, false, wageBase ?? 0m, employerRate ?? 0m, employer.Value));
        }

        var missing = contributions.Where(c => c.Reason is not null).Select(c => c.Message!).ToList();
        return new PayrollBpjsContributionResult(contributions, lines, missing.Count == 0, missing);
    }

    private static (string? Employee, string Employer) ComponentCodes(string program) => program switch
    {
        PayrollBpjsPrograms.Health => (PayrollInsuranceComponentCodes.BpjsHealthEmployee, PayrollInsuranceComponentCodes.BpjsHealthEmployer),
        PayrollBpjsPrograms.OldAge => (PayrollInsuranceComponentCodes.BpjsJhtEmployee, PayrollInsuranceComponentCodes.BpjsJhtEmployer),
        PayrollBpjsPrograms.Pension => (PayrollInsuranceComponentCodes.BpjsJpEmployee, PayrollInsuranceComponentCodes.BpjsJpEmployer),
        PayrollBpjsPrograms.WorkAccident => (null, PayrollInsuranceComponentCodes.BpjsJkkEmployer),
        PayrollBpjsPrograms.Death => (null, PayrollInsuranceComponentCodes.BpjsJkmEmployer),
        _ => throw new InvalidOperationException($"Program BPJS tidak dikenal: {program}")
    };

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Iuran hasil tarif dibulatkan ke rupiah penuh (kebiasaan umum; cocokkan dengan tagihan BPJS). Nominal khusus dipakai apa adanya.</summary>
    private static decimal RoundToRupiah(decimal value) => Math.Round(value, 0, MidpointRounding.AwayFromZero);
}

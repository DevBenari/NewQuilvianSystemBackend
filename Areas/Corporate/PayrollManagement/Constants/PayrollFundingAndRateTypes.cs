namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;

/// <summary>Nilai PrlAllowanceTargetRate.TargetType.</summary>
public static class AllowanceRateTargetTypes
{
    public const string Position = "Position";
    public const string Profession = "Profession";

    public static readonly IReadOnlyList<string> All = new[] { Position, Profession };
}

/// <summary>
/// Baris hasil mesin hitung yang tidak menunjuk komponen master, sehingga Sumber Dananya dipasang lewat kodenya sendiri. Baris lain
/// (tunjangan struktur, tunjangan pegawai, input variabel) dipetakan lewat komponen masternya.
/// </summary>
public static class FundingSourceSystemComponents
{
    public static readonly IReadOnlyList<(string Code, string Name)> All = new[]
    {
        (PayrollEngineComponentCodes.BaseSalary, "Gaji Pokok"),
        (PayrollEngineComponentCodes.FixedAllowance, "Tunjangan Tetap (profil payroll)"),
        (PayrollEngineComponentCodes.Overtime, "Lembur"),
        (PayrollEngineComponentCodes.AttendanceAllowance, "Tunjangan Kehadiran"),
        (PayrollEngineComponentCodes.TransportAllowance, "Tunjangan Transportasi"),
        (PayrollEngineComponentCodes.TaxAllowance, "Tunjangan Pajak")
    };
}

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;

// Kosakata iuran BPJS (PAY-BE-FIX-043 s.d. 046). Tidak ada tarif, batas upah, atau angka regulasi di sini: seluruhnya diisi pada master
// PrlBpjsProgramRate.

/// <summary>Program iuran BPJS. Kode yang sama dipakai kebijakan PPh (EmployerPremiumPrograms, PensionDeductionPrograms).</summary>
public static class PayrollBpjsPrograms
{
    public const string Health = "KES";
    public const string WorkAccident = "JKK";
    public const string Death = "JKM";
    public const string OldAge = "JHT";
    public const string Pension = "JP";

    public static readonly IReadOnlyList<string> All = new[] { Health, WorkAccident, Death, OldAge, Pension };

    /// <summary>JKK dan JKM seluruhnya ditanggung pemberi kerja; tidak ada komponen potongan pegawai untuk keduanya.</summary>
    public static bool HasEmployeeShare(string program) => program is Health or OldAge or Pension;

    public static string Label(string program) => program switch
    {
        Health => "BPJS Kesehatan",
        WorkAccident => "Jaminan Kecelakaan Kerja (JKK)",
        Death => "Jaminan Kematian (JKM)",
        OldAge => "Jaminan Hari Tua (JHT)",
        Pension => "Jaminan Pensiun (JP)",
        _ => program
    };
}

/// <summary>Status kepesertaan per program. Tanpa baris kepesertaan = belum dicatat, bukan salah satu dari ketiganya.</summary>
public static class PayrollBpjsParticipationStatuses
{
    public const string Enrolled = "ENROLLED";
    public const string NotParticipating = "NOT_PARTICIPATING";
    public const string Exempt = "EXEMPT";

    public static readonly IReadOnlyList<string> All = new[] { Enrolled, NotParticipating, Exempt };

    public static string Label(string status) => status switch
    {
        Enrolled => "Terdaftar",
        NotParticipating => "Tidak ikut",
        Exempt => "Dikecualikan",
        _ => status
    };
}

/// <summary>Status tarif BPJS, diturunkan dari tanggal berlaku dan pensiun (tidak disimpan).</summary>
public static class PayrollBpjsRateStatuses
{
    public const string Scheduled = "Terjadwal";
    public const string Active = "Berlaku";
    public const string Expired = "Berakhir";
    public const string Retired = "Dipensiunkan";

    public static readonly IReadOnlyList<string> All = new[] { Scheduled, Active, Expired, Retired };
}

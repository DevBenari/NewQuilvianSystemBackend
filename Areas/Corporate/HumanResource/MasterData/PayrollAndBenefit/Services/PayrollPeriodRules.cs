using System.Text.RegularExpressions;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Services;

/// <summary>
/// Kode status internal MstPayrollPeriod.PayrollPeriodStatus (kolom string, tanpa perubahan skema). Delapan kode lama tetap
/// dipertahankan karena dibaca modul lain (Attendance, Leave, Overtime, Finance, Payroll Run); lapisan bisnis tiga status ada di
/// <see cref="PayrollPeriodStatusMap"/>.
/// </summary>
public static class PayrollPeriodStatuses
{
    public const string Draft = "Draft";
    public const string Open = "Open";
    public const string Processing = "Processing";
    public const string Review = "Review";
    public const string Approved = "Approved";
    public const string Closed = "Closed";
    public const string Posted = "Posted";
    public const string Cancelled = "Cancelled";

    public static readonly string[] All = { Draft, Open, Processing, Review, Approved, Closed, Posted, Cancelled };

    public static bool Is(string? status, string expected) =>
        string.Equals(status?.Trim(), expected, StringComparison.OrdinalIgnoreCase);
}

/// <summary>Tiga status bisnis yang tampil kepada pengguna, ditambah <see cref="Legacy"/> untuk kondisi historis read-only.</summary>
public static class PayrollPeriodBusinessStatuses
{
    public const string Open = "Open";
    public const string Processing = "Processing";
    public const string Completed = "Completed";
    public const string Legacy = "Legacy";
}

/// <summary>Aksi alur status periode. Setiap aksi divalidasi backend; tidak ada perpindahan status bebas.</summary>
public static class PayrollPeriodActions
{
    public const string Open = "Open";
    public const string StartProcessing = "StartProcessing";
    public const string CancelProcessing = "CancelProcessing";
    public const string Finalize = "Finalize";
    public const string Reopen = "Reopen";
    public const string Cancel = "Cancel";

    public static readonly string[] Public = { Open, StartProcessing, CancelProcessing, Finalize, Reopen };

    public static bool RequiresReason(string action) =>
        string.Equals(action, CancelProcessing, StringComparison.OrdinalIgnoreCase)
        || string.Equals(action, Reopen, StringComparison.OrdinalIgnoreCase)
        || string.Equals(action, Cancel, StringComparison.OrdinalIgnoreCase);
}

public sealed record PayrollPeriodBusinessStatus(string Code, string Label, bool IsLegacy);

/// <summary>
/// Pemetaan status internal ke status bisnis. Pemetaan sengaja konservatif: Approved tidak menjadi Selesai, Cancelled tidak menjadi
/// Selesai, dan Posted hanya dianggap Selesai bila periodenya juga terkunci.
/// </summary>
public static class PayrollPeriodStatusMap
{
    public static PayrollPeriodBusinessStatus Resolve(string? internalStatus, bool isLocked)
    {
        var status = internalStatus?.Trim() ?? string.Empty;
        if (PayrollPeriodStatuses.Is(status, PayrollPeriodStatuses.Open))
            return new(PayrollPeriodBusinessStatuses.Open, "Dibuka", false);
        if (PayrollPeriodStatuses.Is(status, PayrollPeriodStatuses.Processing))
            return new(PayrollPeriodBusinessStatuses.Processing, "Diproses", false);
        if (PayrollPeriodStatuses.Is(status, PayrollPeriodStatuses.Review))
            return new(PayrollPeriodBusinessStatuses.Processing, "Diproses (status lama: Ditinjau)", true);
        if (PayrollPeriodStatuses.Is(status, PayrollPeriodStatuses.Approved))
            return new(PayrollPeriodBusinessStatuses.Processing, "Diproses (status lama: Disetujui)", true);
        if (PayrollPeriodStatuses.Is(status, PayrollPeriodStatuses.Closed))
            return new(PayrollPeriodBusinessStatuses.Completed, "Selesai", false);
        if (PayrollPeriodStatuses.Is(status, PayrollPeriodStatuses.Posted))
            return isLocked
                ? new(PayrollPeriodBusinessStatuses.Completed, "Selesai (status lama: Diposting)", true)
                : new(PayrollPeriodBusinessStatuses.Legacy, "Diposting, belum terkunci (status lama)", true);
        if (PayrollPeriodStatuses.Is(status, PayrollPeriodStatuses.Draft))
            return new(PayrollPeriodBusinessStatuses.Legacy, "Draft (status lama)", true);
        if (PayrollPeriodStatuses.Is(status, PayrollPeriodStatuses.Cancelled))
            return new(PayrollPeriodBusinessStatuses.Legacy, "Dibatalkan", true);
        return new(PayrollPeriodBusinessStatuses.Legacy, string.IsNullOrWhiteSpace(status) ? "Tidak diketahui" : status, true);
    }

    /// <summary>Aksi yang layak ditawarkan menurut status saja; syarat lengkap (run, approval, posting) diperiksa saat aksi dijalankan.</summary>
    public static IReadOnlyList<string> AvailableActions(string? internalStatus, bool isLocked)
    {
        var business = Resolve(internalStatus, isLocked);
        if (PayrollPeriodStatuses.Is(internalStatus, PayrollPeriodStatuses.Draft)) return new[] { PayrollPeriodActions.Open };
        if (PayrollPeriodStatuses.Is(internalStatus, PayrollPeriodStatuses.Open)) return new[] { PayrollPeriodActions.StartProcessing };
        if (business.Code == PayrollPeriodBusinessStatuses.Processing)
            return new[] { PayrollPeriodActions.Finalize, PayrollPeriodActions.CancelProcessing };
        if (business.Code == PayrollPeriodBusinessStatuses.Completed) return new[] { PayrollPeriodActions.Reopen };
        return Array.Empty<string>();
    }

    /// <summary>Periode yang tidak boleh diubah datanya lewat pembaruan biasa: Selesai atau Dibatalkan.</summary>
    public static bool IsReadOnly(string? internalStatus, bool isLocked)
    {
        var business = Resolve(internalStatus, isLocked);
        return business.Code == PayrollPeriodBusinessStatuses.Completed
            || PayrollPeriodStatuses.Is(internalStatus, PayrollPeriodStatuses.Cancelled)
            || PayrollPeriodStatuses.Is(internalStatus, PayrollPeriodStatuses.Posted);
    }
}

/// <summary>
/// Aturan hubungan Nama, Tipe, Tahun Fiskal, Nomor Periode, dan rentang tanggal. Kalender payroll boleh lintas bulan (mis. periode
/// Januari 2027 berisi 21 Des 2026 sampai 20 Jan 2027), sehingga hubungan bulan-tanggal hanya peringatan; yang ditolak adalah yang
/// pasti keliru (tahun fiskal jauh dari tanggal, nomor di luar tipe, nama baku "Bulan Tahun" yang bertentangan dengan angka).
/// </summary>
public static class PayrollPeriodCalendarRules
{
    public const int MinFiscalYear = 2000;
    public const int MaxFiscalYear = 2200;

    private static readonly string[] IndonesianMonths =
    {
        "januari", "februari", "maret", "april", "mei", "juni",
        "juli", "agustus", "september", "oktober", "november", "desember"
    };

    private static readonly Regex StrictMonthName = new(
        @"^\s*(januari|februari|maret|april|mei|juni|juli|agustus|september|oktober|november|desember)\s+(\d{4})\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static string MonthName(int month) =>
        month is >= 1 and <= 12 ? char.ToUpperInvariant(IndonesianMonths[month - 1][0]) + IndonesianMonths[month - 1][1..] : month.ToString();

    public static int MaxPeriodNumber(string periodType) => periodType.Trim().ToLowerInvariant() switch
    {
        "monthly" => 12,
        "biweekly" => 27,
        "weekly" => 53,
        _ => 366
    };

    /// <summary>Galat yang pasti keliru (menolak simpan); kosong bila konsisten.</summary>
    public static List<string> Validate(string name, string periodType, int fiscalYear, int periodNumber, DateTime startDate, DateTime endDate)
    {
        var errors = new List<string>();

        if (fiscalYear < MinFiscalYear || fiscalYear > MaxFiscalYear)
            errors.Add($"Tahun fiskal {fiscalYear} tidak valid; isi tahun antara {MinFiscalYear} dan {MaxFiscalYear}.");

        var maxNumber = MaxPeriodNumber(periodType);
        if (periodNumber < 1 || periodNumber > maxNumber)
            errors.Add($"Nomor periode {periodNumber} tidak sesuai tipe {periodType}; isi 1 sampai {maxNumber}.");

        var start = startDate.Date;
        var end = endDate.Date;
        if (end < start)
            errors.Add("Tanggal selesai tidak boleh lebih awal dari tanggal mulai.");
        else if (fiscalYear >= MinFiscalYear && fiscalYear <= MaxFiscalYear
                 && (fiscalYear < start.Year - 1 || fiscalYear > end.Year + 1))
            errors.Add($"Tahun fiskal {fiscalYear} tidak sesuai rentang tanggal {start:dd MMM yyyy} sampai {end:dd MMM yyyy}; tahun fiskal harus berada paling jauh satu tahun dari tahun tanggal periode.");

        if (string.Equals(periodType.Trim(), "Monthly", StringComparison.OrdinalIgnoreCase))
        {
            var match = StrictMonthName.Match(name ?? string.Empty);
            if (match.Success)
            {
                var nameMonth = Array.IndexOf(IndonesianMonths, match.Groups[1].Value.ToLowerInvariant()) + 1;
                var nameYear = int.Parse(match.Groups[2].Value);
                if (nameYear != fiscalYear || nameMonth != periodNumber)
                    errors.Add($"Nama periode \"{match.Value.Trim()}\" tidak sesuai dengan Tahun Fiskal {fiscalYear} dan Nomor Periode {periodNumber}; periode bulanan memakai nomor bulan payroll.");
            }
        }

        return errors;
    }

    /// <summary>Peringatan tidak memblokir: hubungan bulan payroll dengan tanggal yang perlu dipastikan sesuai kalender payroll.</summary>
    public static List<string> Warnings(string periodType, int fiscalYear, int periodNumber, DateTime startDate, DateTime endDate)
    {
        var warnings = new List<string>();
        if (!string.Equals(periodType.Trim(), "Monthly", StringComparison.OrdinalIgnoreCase)) return warnings;
        if (periodNumber < 1 || periodNumber > 12 || endDate.Date < startDate.Date) return warnings;

        bool InPayrollMonth(DateTime d) => d.Year == fiscalYear && d.Month == periodNumber;
        if (!InPayrollMonth(startDate) && !InPayrollMonth(endDate))
            warnings.Add($"Periode {MonthName(periodNumber)} {fiscalYear} memakai rentang {startDate:dd MMM yyyy} sampai {endDate:dd MMM yyyy}, yang tidak menyentuh bulan {MonthName(periodNumber)} {fiscalYear}. Pastikan ini sesuai kalender payroll (mis. cut-off lintas bulan).");
        return warnings;
    }
}

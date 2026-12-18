namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;

/// <summary>Hasil satu pemeriksaan kesiapan jalur Payroll jasa medis (PAY-BE-01).</summary>
public static class PayrollMedicalFeeReadinessStatuses
{
    public const string Pass = "PASS";

    /// <summary>Gagal dan menghalangi saklar dinyalakan (bila <see cref="PayrollMedicalFeeReadinessCheck.Blocking"/>).</summary>
    public const string Fail = "FAIL";

    /// <summary>Perlu perhatian tetapi tidak menghalangi saklar.</summary>
    public const string Warn = "WARN";

    /// <summary>Informasi saja.</summary>
    public const string Info = "INFO";

    /// <summary>Tidak dapat diperiksa dari aplikasi (mis. bukan PostgreSQL); periksa manual.</summary>
    public const string Unknown = "UNKNOWN";
}

public static class PayrollMedicalFeeReadinessVerdicts
{
    /// <summary>Semua pemeriksaan penghalang lulus: saklar boleh dinyalakan.</summary>
    public const string Ready = "READY";

    /// <summary>Ada pemeriksaan penghalang yang gagal; saklar belum boleh dinyalakan.</summary>
    public const string NotReady = "NOT_READY";

    /// <summary>Saklar sudah menyala tetapi ada pemeriksaan penghalang yang gagal; run akan ditolak 422 atau salah hitung.</summary>
    public const string EnabledWithGaps = "ENABLED_WITH_GAPS";
}

public sealed class PayrollMedicalFeeReadinessCheck
{
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;

    /// <summary>Salah satu <see cref="PayrollMedicalFeeReadinessStatuses"/>.</summary>
    public string Status { get; set; } = PayrollMedicalFeeReadinessStatuses.Info;

    /// <summary>True bila kegagalan pemeriksaan ini menghalangi saklar dinyalakan.</summary>
    public bool Blocking { get; set; }

    public string Detail { get; set; } = string.Empty;

    /// <summary>Pihak yang menindaklanjuti (Payroll, HR, Finance, Medical Fee, Pemilik); kosong bila tidak perlu tindakan.</summary>
    public string? Owner { get; set; }
    public int? Count { get; set; }
}

/// <summary>
/// Kesiapan lingkungan sebelum saklar jalur Payroll jasa medis dinyalakan (PAY-BE-01). Baca-saja. Panel ini tidak memblokir halaman
/// Persiapan Penggajian sampai kebijakan disahkan; yang memblokir adalah penolakan 422 saat run dihitung bila saklar menyala dan
/// komponen jasa tidak memenuhi syarat.
/// </summary>
public sealed class PayrollMedicalFeeReadinessResponse
{
    public bool PayrollPathEnabled { get; set; }
    public string Verdict { get; set; } = PayrollMedicalFeeReadinessVerdicts.NotReady;
    public int BlockingFailureCount { get; set; }
    public int WarningCount { get; set; }
    public DateTime GeneratedAt { get; set; }
    public List<PayrollMedicalFeeReadinessCheck> Checks { get; set; } = new();
}

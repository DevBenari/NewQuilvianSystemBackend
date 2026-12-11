using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;

// ---------------- Master tarif BPJS (PAY-BE-FIX-043) ----------------

public sealed class PayrollBpjsRateQuery
{
    public string? ProgramCode { get; set; }

    /// <summary>Terjadwal | Berlaku | Berakhir | Dipensiunkan.</summary>
    public string? Status { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class SavePayrollBpjsRateRequest
{
    [Required, MaxLength(10)] public string ProgramCode { get; set; } = string.Empty;
    [Required, MaxLength(50)] public string PolicyVersion { get; set; } = string.Empty;

    /// <summary>Wajib; 0 adalah nol yang sah.</summary>
    [Required] public decimal? EmployerRatePercent { get; set; }
    [Required] public decimal? EmployeeRatePercent { get; set; }
    public decimal? WageFloorAmount { get; set; }
    public decimal? WageCapAmount { get; set; }

    /// <summary>1..5; wajib untuk JKK, harus kosong untuk program lain.</summary>
    public short? JkkRiskLevel { get; set; }
    [Required, MaxLength(1000)] public string LegalBasis { get; set; } = string.Empty;
    [Required] public DateOnly? EffectiveStartDate { get; set; }
    public DateOnly? EffectiveEndDate { get; set; }
}

public sealed class UpdatePayrollBpjsRateRequest : SavePayrollBpjsRateRequest
{
    /// <summary>Token versi dari response; kosong = tanpa pemeriksaan, berbeda = 409.</summary>
    [MaxLength(40)] public string? ExpectedRowVersion { get; set; }
}

public sealed class RetirePayrollBpjsRateRequest
{
    [Required, MaxLength(500)] public string Reason { get; set; } = string.Empty;
}

public sealed class PayrollBpjsRateActionsResponse
{
    public bool CanUpdate { get; set; }
    public bool CanRevise { get; set; }
    public bool CanRetire { get; set; }
    public bool CanDelete { get; set; }
}

public sealed class PayrollBpjsRateResponse
{
    public Guid Id { get; set; }
    public string ProgramCode { get; set; } = string.Empty;
    public string ProgramLabel { get; set; } = string.Empty;
    public string PolicyVersion { get; set; } = string.Empty;
    public decimal EmployerRatePercent { get; set; }
    public decimal EmployeeRatePercent { get; set; }
    public decimal? WageFloorAmount { get; set; }
    public decimal? WageCapAmount { get; set; }
    public short? JkkRiskLevel { get; set; }
    public string LegalBasis { get; set; } = string.Empty;
    public DateOnly EffectiveStartDate { get; set; }
    public DateOnly? EffectiveEndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? StatusReason { get; set; }

    /// <summary>Hanya pada detail: versi ini sudah dipakai payroll run yang diajukan, sehingga isinya terkunci.</summary>
    public bool IsUsed { get; set; }
    public string RowVersion { get; set; } = string.Empty;
    public PayrollBpjsRateActionsResponse? Actions { get; set; }
}

public sealed class PayrollBpjsEffectiveRateResponse
{
    public string ProgramCode { get; set; } = string.Empty;
    public string ProgramLabel { get; set; } = string.Empty;

    /// <summary>Null = tarif belum diisi untuk tanggal itu.</summary>
    public PayrollBpjsRateResponse? Rate { get; set; }
}

public sealed class PayrollBpjsOptionResponse
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public sealed class PayrollBpjsRateMetadataResponse
{
    public List<PayrollBpjsOptionResponse> ProgramOptions { get; set; } = new();
    public List<PayrollBpjsOptionResponse> StatusOptions { get; set; } = new();
    public List<PayrollBpjsOptionResponse> JkkRiskLevelOptions { get; set; } = new();
}

// ---------------- Kepesertaan BPJS (PAY-BE-FIX-044) ----------------

public class SavePayrollBpjsMembershipRequest
{
    [Required, MaxLength(10)] public string ProgramCode { get; set; } = string.Empty;

    /// <summary>ENROLLED | NOT_PARTICIPATING | EXEMPT.</summary>
    [Required, MaxLength(20)] public string ParticipationStatus { get; set; } = string.Empty;

    [MaxLength(50)] public string? MembershipNumber { get; set; }
    [Required] public DateOnly? EffectiveStartDate { get; set; }
    public DateOnly? EffectiveEndDate { get; set; }

    /// <summary>Upah terdaftar BPJS; kosong = dasar upah dibentuk sistem.</summary>
    public decimal? RegisteredWageAmount { get; set; }

    /// <summary>Nominal khusus per bulan. Kosong = tidak ada nilai khusus; 0 = nol yang sah.</summary>
    public decimal? EmployerAmountOverride { get; set; }
    public decimal? EmployeeAmountOverride { get; set; }
    [MaxLength(500)] public string? OverrideReason { get; set; }

    /// <summary>Wajib bila tidak ikut atau dikecualikan.</summary>
    [MaxLength(500)] public string? StatusReason { get; set; }
}

public sealed class UpdatePayrollBpjsMembershipRequest : SavePayrollBpjsMembershipRequest
{
    /// <summary>Token versi dari response; kosong = tanpa pemeriksaan, berbeda = 409.</summary>
    [MaxLength(40)] public string? ExpectedRowVersion { get; set; }
}

public sealed class EndPayrollBpjsMembershipRequest
{
    [Required] public DateOnly? EndDate { get; set; }
    [Required, MaxLength(500)] public string Reason { get; set; } = string.Empty;

    [MaxLength(40)] public string? ExpectedRowVersion { get; set; }
}

public sealed class PayrollBpjsMembershipActionsResponse
{
    public bool CanUpdate { get; set; }
    public bool CanEnd { get; set; }
    public bool CanDelete { get; set; }
}

public sealed class PayrollBpjsMembershipResponse
{
    public Guid Id { get; set; }
    public Guid WorkforceProfileId { get; set; }
    public string ProgramCode { get; set; } = string.Empty;
    public string ProgramLabel { get; set; } = string.Empty;
    public string ParticipationStatus { get; set; } = string.Empty;
    public string ParticipationStatusLabel { get; set; } = string.Empty;
    public string? MembershipNumber { get; set; }
    public DateOnly EffectiveStartDate { get; set; }
    public DateOnly? EffectiveEndDate { get; set; }
    public decimal? RegisteredWageAmount { get; set; }
    public decimal? EmployerAmountOverride { get; set; }
    public decimal? EmployeeAmountOverride { get; set; }
    public string? OverrideReason { get; set; }
    public string? StatusReason { get; set; }

    /// <summary>Sudah dipakai payroll run yang diajukan atau sesudahnya: tidak dapat diubah atau dihapus, hanya diakhiri.</summary>
    public bool IsUsed { get; set; }
    public string RowVersion { get; set; } = string.Empty;
    public PayrollBpjsMembershipActionsResponse? Actions { get; set; }
}

public sealed class PayrollBpjsMembershipListResponse
{
    public Guid WorkforceProfileId { get; set; }

    /// <summary>Seluruh riwayat, terbaru dahulu per program.</summary>
    public List<PayrollBpjsMembershipResponse> Items { get; set; } = new();

    /// <summary>Program yang belum punya catatan berlaku hari ini ("belum dicatat").</summary>
    public List<string> UnrecordedPrograms { get; set; } = new();

    /// <summary>Nomor lama pada profil asuransi, hanya untuk mengisi awal formulir; tidak dipakai mesin hitung.</summary>
    public string? LegacyHealthNumber { get; set; }
    public string? LegacyEmploymentNumber { get; set; }
}

public sealed class PayrollBpjsMembershipMetadataResponse
{
    public List<PayrollBpjsOptionResponse> ProgramOptions { get; set; } = new();
    public List<PayrollBpjsOptionResponse> ParticipationStatusOptions { get; set; } = new();
}

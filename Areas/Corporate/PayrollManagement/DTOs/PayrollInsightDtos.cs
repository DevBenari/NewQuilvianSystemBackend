using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;

// DTO baca-saja untuk dashboard dan laporan lintas run Payroll. Nominal bertipe nullable bernilai null bila pemanggil tidak berwenang
// ViewAmount; null tidak sama dengan nol.

public sealed class PayrollDashboardQuery
{
    /// <summary>Tahun untuk tren biaya. Kosong = tahun berjalan.</summary>
    public int? FiscalYear { get; set; }

    /// <summary>Periode untuk ringkasan, unit, dan remunerasi. Kosong = seluruh periode pada FiscalYear.</summary>
    public Guid? PayrollPeriodId { get; set; }

    /// <summary>Nama unit (snapshot departemen pada run). Kosong = seluruh unit.</summary>
    public string? Unit { get; set; }
}

public sealed class PayrollDashboardResponse
{
    public bool AmountsVisible { get; set; }
    public int FiscalYear { get; set; }
    public int RunCount { get; set; }
    public int EmployeeCount { get; set; }
    public decimal? GrossPay { get; set; }
    public decimal? TotalDeduction { get; set; }
    public decimal? NetPay { get; set; }
    public decimal? EmployerContribution { get; set; }
    public List<string> UnitOptions { get; set; } = new();
    public List<PayrollDashboardStatusResponse> ByStatus { get; set; } = new();
    public List<PayrollDashboardUnitResponse> ByUnit { get; set; } = new();
    public List<PayrollDashboardPendingResponse> Pending { get; set; } = new();
    public List<PayrollDashboardRunResponse> PendingRuns { get; set; } = new();

    /// <summary>Komposisi penghasilan dari run yang sudah disahkan.</summary>
    public List<PayrollDashboardRemunerationResponse> Remuneration { get; set; } = new();
    public decimal? RemunerationTotal { get; set; }

    /// <summary>Biaya per periode dari run yang sudah disahkan pada FiscalYear.</summary>
    public List<PayrollDashboardTrendResponse> Trend { get; set; } = new();
}

public sealed class PayrollDashboardStatusResponse
{
    public string RunStatus { get; set; } = string.Empty;
    public int RunCount { get; set; }
}

public sealed class PayrollDashboardUnitResponse
{
    public string Unit { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public decimal? GrossPay { get; set; }
    public decimal? TotalDeduction { get; set; }
    public decimal? NetPay { get; set; }
}

public sealed class PayrollDashboardPendingResponse
{
    public string Code { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
}

public sealed class PayrollDashboardRunResponse
{
    public Guid PayrollRunId { get; set; }
    public string RunNumber { get; set; } = string.Empty;
    public string PeriodCode { get; set; } = string.Empty;
    public string RunStatus { get; set; } = string.Empty;
    public int TotalEmployeeCount { get; set; }
    public int ErrorEmployeeCount { get; set; }
}

public sealed class PayrollDashboardRemunerationResponse
{
    public string Source { get; set; } = string.Empty;
    public string ComponentName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public decimal? Amount { get; set; }
}

public sealed class PayrollDashboardTrendResponse
{
    public string PeriodCode { get; set; } = string.Empty;
    public int Year { get; set; }
    public int PeriodNumber { get; set; }
    public int RunCount { get; set; }
    public int EmployeeCount { get; set; }
    public decimal? GrossPay { get; set; }
    public decimal? NetPay { get; set; }
    public decimal? EmployerContribution { get; set; }
}

/// <summary>Saringan bersama laporan berbasis run.</summary>
public class PayrollInsightPagedQuery
{
    public Guid? PayrollPeriodId { get; set; }
    public string? Search { get; set; }
    public string? Status { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

public sealed class PayrollManualInputReportQuery : PayrollInsightPagedQuery
{
    /// <summary>Incentive, Bonus, atau AdditionalDutyHonorarium. Kosong = seluruh input manual.</summary>
    public string? InputType { get; set; }
}

public sealed class PayrollServiceFeeReportQuery
{
    /// <summary>Kode periode Medical Fee. Kosong = seluruh periode.</summary>
    public string? PeriodCode { get; set; }

    /// <summary>Doctor atau Workforce. Kosong = seluruh penerima.</summary>
    public string? PayeeType { get; set; }

    /// <summary>PAYROLL (termasuk HELD), FINANCE_AP, atau ALL. Kosong = PAYROLL.</summary>
    public string? Route { get; set; }

    /// <summary>Domain sumber layanan; hanya untuk rincian per layanan.</summary>
    public string? SourceDomain { get; set; }
    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

public sealed class PayrollOvertimeRecapItemResponse
{
    public Guid PayrollRunEmployeeId { get; set; }
    public Guid PayrollRunId { get; set; }
    public string RunNumber { get; set; } = string.Empty;
    public string RunStatus { get; set; } = string.Empty;
    public string? EmployeeNumber { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public int OvertimeDays { get; set; }
    public int ApprovedMinutes { get; set; }
    public int VerifiedMinutes { get; set; }
    public decimal? Amount { get; set; }
}

public sealed class PayrollManualInputReportItemResponse
{
    public Guid Id { get; set; }
    public Guid PayrollRunId { get; set; }
    public string RunNumber { get; set; } = string.Empty;
    public string InputNumber { get; set; } = string.Empty;
    public DateOnly InputDate { get; set; }
    public string InputType { get; set; } = string.Empty;
    public string InputStatus { get; set; } = string.Empty;
    public string? EmployeeNumber { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string ComponentName { get; set; } = string.Empty;

    /// <summary>Earning atau Deduction; Penyesuaian Remunerasi bisa menjadi pengurang.</summary>
    public string ComponentType { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
    public string? Notes { get; set; }
}

/// <summary>Ringkasan remunerasi satu run yang menunggu persetujuan (Persetujuan Remunerasi, baca-saja).</summary>
public sealed class PayrollRemunerationApprovalItemResponse
{
    public Guid PayrollRunId { get; set; }
    public string RunNumber { get; set; } = string.Empty;
    public string PeriodCode { get; set; } = string.Empty;
    public DateTime? SubmittedAt { get; set; }
    public int EmployeeCount { get; set; }
    public decimal SalaryAndAllowance { get; set; }
    /// <summary>null = pemanggil tidak memegang PayrollReport:ViewMedicalFeeAmount (bukan nol). Nol berarti memang tanpa jasa medis.</summary>
    public decimal? MedicalServiceFee { get; set; }
    public decimal IncentiveAndBonus { get; set; }
    public decimal AdjustmentAddition { get; set; }
    public decimal AdjustmentDeduction { get; set; }
    public decimal GrossPay { get; set; }
    public decimal TotalDeduction { get; set; }
    public decimal NetPay { get; set; }
}

public sealed class PayrollServiceFeeSummaryResponse
{
    public string Route { get; set; } = string.Empty;
    public string PayeeType { get; set; } = string.Empty;
    public int FeeCount { get; set; }
    public decimal FinalAmount { get; set; }
}

public sealed class PayrollServiceFeeItemResponse
{
    public Guid ServiceFeeId { get; set; }
    public string FeeNumber { get; set; } = string.Empty;
    public string PeriodCode { get; set; } = string.Empty;
    public string PayeeType { get; set; } = string.Empty;
    public string PayeeName { get; set; } = string.Empty;
    public string FeeStatus { get; set; } = string.Empty;
    public string? PaymentRoute { get; set; }
    public int ServiceCount { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal AdjustmentAmount { get; set; }
    public decimal FinalAmount { get; set; }

    /// <summary>Nomor run Payroll yang mengklaim hasil jasa ini; null bila belum diklaim.</summary>
    public string? ClaimRunNumber { get; set; }
}

public sealed class PayrollServiceFeeReportResponse
{
    public List<string> PeriodOptions { get; set; } = new();
    public List<PayrollServiceFeeSummaryResponse> Summary { get; set; } = new();
    public PagedResult<PayrollServiceFeeItemResponse> Result { get; set; } = new();
}

public sealed class PayrollServiceFeeLineResponse
{
    public Guid Id { get; set; }
    public string FeeNumber { get; set; } = string.Empty;
    public string PeriodCode { get; set; } = string.Empty;
    public string FeeStatus { get; set; } = string.Empty;
    public string PayeeType { get; set; } = string.Empty;
    public string PayeeName { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public string SourceDomain { get; set; } = string.Empty;
    public string SourceDetailId { get; set; } = string.Empty;
    public DateOnly ServiceDate { get; set; }
    public decimal BaseAmount { get; set; }
    public decimal SharingPercentage { get; set; }
    public decimal CalculatedAmount { get; set; }
}

public sealed class PayrollServiceFeeLineReportResponse
{
    public List<string> PeriodOptions { get; set; } = new();
    public PagedResult<PayrollServiceFeeLineResponse> Result { get; set; } = new();
}

public sealed class PayrollRemunerationDetailItemResponse
{
    public Guid PayrollRunEmployeeId { get; set; }
    public string RunNumber { get; set; } = string.Empty;
    public string PeriodCode { get; set; } = string.Empty;
    public string? EmployeeNumber { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string? Unit { get; set; }

    /// <summary>Gaji dan tunjangan (komponen penghasilan selain jasa medis dan input manual).</summary>
    public decimal SalaryAndAllowance { get; set; }
    /// <summary>Null tanpa izin PayrollReport : ViewMedicalFeeAmount.</summary>
    public decimal? MedicalServiceFee { get; set; }

    /// <summary>Insentif, bonus, honor tugas tambahan, dan penyesuaian penambah.</summary>
    public decimal IncentiveAndBonus { get; set; }
    public decimal GrossPay { get; set; }
    public decimal TotalDeduction { get; set; }
    public decimal NetPay { get; set; }
}

public sealed class PayrollPaymentReportItemResponse
{
    public Guid PaymentId { get; set; }
    public Guid PayrollRunId { get; set; }
    public string RunNumber { get; set; } = string.Empty;
    public string PeriodCode { get; set; } = string.Empty;
    public string PaymentNumber { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string? PayeeName { get; set; }
    public string? BankName { get; set; }

    /// <summary>Hanya empat digit terakhir; nomor rekening penuh tidak dikirim laporan ini.</summary>
    public string? BankAccountMasked { get; set; }
    public decimal PaymentAmount { get; set; }
    public decimal ReversedAmount { get; set; }
    public decimal NetPaidAmount { get; set; }
    public string? PaymentReferenceNumber { get; set; }
    public DateTime? ScheduledPaymentAt { get; set; }
    public DateTime? PaidAt { get; set; }
}

public sealed class PayrollPaymentStatusSummaryResponse
{
    public string PaymentStatus { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal Amount { get; set; }
}

public sealed class PayrollPaymentReportResponse
{
    public List<PayrollPaymentStatusSummaryResponse> Summary { get; set; } = new();
    public PagedResult<PayrollPaymentReportItemResponse> Result { get; set; } = new();
}

public sealed class PayrollJournalReferenceItemResponse
{
    public Guid PayrollRunId { get; set; }
    public string RunNumber { get; set; } = string.Empty;
    public string PeriodCode { get; set; } = string.Empty;
    public string RunStatus { get; set; } = string.Empty;
    public decimal GrossPay { get; set; }
    public decimal NetPay { get; set; }
    public decimal EmployerContribution { get; set; }

    /// <summary>Rujukan jurnal Accounting; null selama belum ada integrasi posting.</summary>
    public Guid? GlHeaderId { get; set; }
    public DateTime? PostedAt { get; set; }
}

public sealed class PayrollJournalReferenceResponse
{
    public string IntegrationNote { get; set; } = string.Empty;
    public PagedResult<PayrollJournalReferenceItemResponse> Result { get; set; } = new();
}

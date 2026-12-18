namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Dtos;

// Fase 10 master plan (ACC-BE-01..05, ACC-FE-01, REC-BE-01..14): konsol rekonsiliasi jasa medis lintas modul, baca-saja.
// Keputusan pemilik 18 Des 2026: cakupan = rantai jasa medis + akuntansi (REC-04..11, 13, 14); REC-01..03 dan REC-12
// ditandai TIDAK DICAKUP secara eksplisit; penyesuaian utang tanpa kejadian PENYESUAIAN-HUTANG hanya DILAPORKAN
// (tidak ada kejadian baru yang ditulis). Tidak memuat nama pasien/penerima; telusur lewat id dan nomor dokumen.

/// <summary>Pemilik modul sumber: siapa yang memperbaiki bila pengecualian muncul. Laporan tidak memperbaiki apa pun.</summary>
public static class ServiceFeeReconciliationOwners
{
    public const string MedicalFee = "MEDICAL_FEE";
    public const string FinanceAp = "FINANCE_AP";
    public const string Payroll = "PAYROLL";
    public const string AccountingIntegration = "ACCOUNTING_INTEGRATION";
    public const string Billing = "BILLING";
    public const string TaxPayroll = "TAX_PAYROLL";
}

public static class ServiceFeeReconciliationCodes
{
    // REC-04
    public const string UnitDuplication = "UNIT_DUPLICATION";
    // REC-05
    public const string MedicalFeeTotalMismatch = "MEDICAL_FEE_TOTAL_MISMATCH";
    // REC-06
    public const string SharingRuleUnresolved = "SHARING_RULE_UNRESOLVED";
    // REC-07 (kode sama dengan jejak Medical Fee dan laporan FIN-02)
    public const string PaymentRouteConflict = "PAYMENT_ROUTE_CONFLICT";
    public const string PaymentRouteMismatch = "PAYMENT_ROUTE_MISMATCH";
    public const string FeeNotRouted = "FEE_NOT_ROUTED";
    // REC-08
    public const string PayrollClaimMismatch = "PAYROLL_CLAIM_MISMATCH";
    // REC-09, REC-10
    public const string ApPayableMismatch = "AP_PAYABLE_MISMATCH";
    public const string ApBalanceMismatch = "AP_BALANCE_MISMATCH";
    // REC-11
    public const string PaymentStatusMismatch = "PAYMENT_STATUS_MISMATCH";
    // REC-13
    public const string AccountingEventMissing = "ACCOUNTING_EVENT_MISSING";
    public const string AccountingEventPending = "ACCOUNTING_EVENT_PENDING";
    public const string AccountingEventFailed = "ACCOUNTING_EVENT_FAILED";
    public const string AccountingEventAmountMismatch = "ACCOUNTING_EVENT_AMOUNT_MISMATCH";
    public const string AccountingEventDateMismatch = "ACCOUNTING_EVENT_DATE_MISMATCH";
    public const string AccountingEventDuplicate = "ACCOUNTING_EVENT_DUPLICATE";
    public const string AccountingEventNotEmitted = "ACCOUNTING_EVENT_NOT_EMITTED";
    // REC-14
    public const string TaxGrossMissing = "TAX_GROSS_MISSING";
}

public static class ServiceFeeReconciliationStatuses
{
    public const string Ok = "OK";
    public const string Exception = "EXCEPTION";
    public const string NotCovered = "NOT_COVERED";
}

public static class ServiceFeeReconciliationLimits
{
    /// <summary>Hasil jasa yang dipindai per panggilan. Lewat ini hasil dipotong dan ditandai Truncated.</summary>
    public const int MaxFeeScan = 5000;
    public const int DefaultMaxRows = 200;
    public const int MaxAllowedRows = 500;
}

public class ServiceFeeReconciliationQuery
{
    /// <summary>MdfFeePeriod.PeriodCode, contoh 2027-01. Kosong = seluruh periode (dipindai terbatas).</summary>
    public string? PeriodCode { get; set; }

    /// <summary>Saring daftar baris menurut kode pengecualian (hitungan per kode tetap seluruhnya).</summary>
    public string? Code { get; set; }

    /// <summary>Saring daftar baris menurut pemilik modul sumber.</summary>
    public string? Owner { get; set; }

    /// <summary>1–500, bawaan 200.</summary>
    public int? MaxRows { get; set; }
}

/// <summary>Satu butir REC pada konsol: status per pemeriksaan, termasuk yang sengaja belum dicakup.</summary>
public sealed class ServiceFeeReconciliationCheck
{
    public string RecId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;

    /// <summary>OK, EXCEPTION, atau NOT_COVERED (belum dicakup di fase ini — bukan berarti lulus).</summary>
    public string Status { get; set; } = ServiceFeeReconciliationStatuses.Ok;

    public int ExceptionCount { get; set; }
    public string OwnerModule { get; set; } = string.Empty;
    public List<string> Codes { get; set; } = [];

    /// <summary>Alasan untuk NOT_COVERED, atau catatan batas pemeriksaan.</summary>
    public string? Note { get; set; }
}

/// <summary>Perbandingan dua angka dari sumber berbeda untuk contoh rekonsiliasi yang ditandatangani. Grain dicantumkan.</summary>
public sealed class ServiceFeeReconciliationTieOut
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string LeftSource { get; set; } = string.Empty;
    public string RightSource { get; set; } = string.Empty;
    public decimal Left { get; set; }
    public decimal Right { get; set; }
    public decimal Difference { get; set; }
    public bool Matches { get; set; }
}

public sealed class ServiceFeeReconciliationEventStatusCount
{
    public string EventTypeCode { get; set; } = string.Empty;

    /// <summary>MISSING bila kejadian yang seharusnya ada tidak ditemukan; selain itu FinAccountingEventDeliveryStatuses.</summary>
    public string DeliveryStatus { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal Amount { get; set; }
}

public sealed class ServiceFeeReconciliationRow
{
    public string Code { get; set; } = string.Empty;
    public string RecId { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string OwnerModule { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Guid? ServiceFeeId { get; set; }
    public string? FeeNumber { get; set; }
    public string? PeriodCode { get; set; }
    public Guid? PayableId { get; set; }
    public string? PayableNumber { get; set; }
    public string? PaymentNumber { get; set; }
    public string? EventNumber { get; set; }
    public string? EventDeliveryStatus { get; set; }
    public decimal? Expected { get; set; }
    public decimal? Actual { get; set; }
}

public sealed class ServiceFeeReconciliationResponse
{
    public string? PeriodCode { get; set; }

    /// <summary>True bila pindai terpotong batas hasil jasa; persempit dengan periode.</summary>
    public bool Truncated { get; set; }

    public int FeeCount { get; set; }
    public int PayableCount { get; set; }
    public int PaymentCount { get; set; }
    public int ExceptionCount { get; set; }

    public List<ServiceFeeReconciliationCheck> Checks { get; set; } = [];
    public List<ServiceFeeReconciliationTieOut> TieOuts { get; set; } = [];
    public List<ServiceFeeReconciliationEventStatusCount> EventStatuses { get; set; } = [];
    public List<ServiceFeeReconciliationRow> Rows { get; set; } = [];

    /// <summary>Catatan cakupan yang harus terlihat di layar.</summary>
    public List<string> Notes { get; set; } = [];
}

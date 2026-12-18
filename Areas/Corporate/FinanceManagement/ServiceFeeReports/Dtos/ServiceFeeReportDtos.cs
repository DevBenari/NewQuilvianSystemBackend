namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Dtos;

// Fase 9 master plan (F02-BE-01..08): laporan FIN-02 "Periode dan Perhitungan Jasa", baca-saja.
// Keputusan pemilik 18 Des 2026: basis bawaan INVOICE (tanggal bisnis finalisasi, WIB); unit = unit kunjungan (ServiceUnit);
// lima kategori alokasi DITUNDA (DEC-08) sehingga yang ditampilkan hanya Pendapatan, Jasa Dokter, dan Belum Dialokasikan.
// Nominal per penerima dan identitas pasien tidak pernah ditulis ke log.

/// <summary>Basis tanggal laporan (<c>periodBasis</c>).</summary>
public static class ServiceFeePeriodBases
{
    /// <summary>Tanggal bisnis finalisasi invoice (WIB). Bawaan.</summary>
    public const string Invoice = "INVOICE";

    /// <summary>Tanggal layanan (waktu kejadian sumber pada baris invoice).</summary>
    public const string Service = "SERVICE";

    /// <summary>Akhir periode jasa Medical Fee.</summary>
    public const string MedicalFee = "MEDICAL_FEE";

    /// <summary>Tanggal alokasi pembayaran pasien ke invoice.</summary>
    public const string Payment = "PAYMENT";

    public static readonly IReadOnlyList<string> All = [Invoice, Service, MedicalFee, Payment];

    /// <summary>Penjelasan satu kalimat untuk header laporan.</summary>
    public static string Describe(string basis) => basis switch
    {
        Invoice => "Tanggal bisnis finalisasi invoice (WIB). Hanya invoice yang sudah final.",
        Service => "Tanggal layanan pada baris invoice (WIB). Hanya invoice yang sudah final.",
        MedicalFee => "Akhir periode jasa Medical Fee. Hanya baris yang sudah punya hak jasa pada periode itu.",
        Payment => "Tanggal alokasi pembayaran ke invoice (WIB). Nilai invoice penuh, penerimaan hanya yang jatuh pada rentang.",
        _ => string.Empty
    };
}

/// <summary>Filter bersama ketiga tab dan pengecualian.</summary>
public class ServiceFeeReportQuery
{
    /// <summary>INVOICE (bawaan), SERVICE, MEDICAL_FEE, atau PAYMENT.</summary>
    public string? PeriodBasis { get; set; }

    /// <summary>Awal rentang (WIB, inklusif). Kosong = awal bulan ini.</summary>
    public DateOnly? StartDate { get; set; }

    /// <summary>Akhir rentang (WIB, inklusif). Kosong = hari ini. Rentang maksimal 366 hari.</summary>
    public DateOnly? EndDate { get; set; }

    /// <summary>MstServiceUnit.Id unit kunjungan.</summary>
    public Guid? ServiceUnitId { get; set; }

    /// <summary>Telusur dari Detail Transaksi: batasi ke satu invoice (BilInvoice.Id).</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Jenis penjamin pada baris invoice (BilInvoiceItemPayerAssignment.PayerKind), contoh CASH.</summary>
    public string? PayerKind { get; set; }

    /// <summary>Id penerima jasa (MdfServiceFee.PayeeReferenceId).</summary>
    public Guid? PayeeReferenceId { get; set; }

    /// <summary>Tab Detail Transaksi: status invoice. Tab Jasa Dokter: status hasil jasa (Calculated, Verified, Approved, HandedOff).</summary>
    public string? Status { get; set; }

    /// <summary>Tab Jasa Dokter: FINANCE_AP, PAYROLL, atau HELD.</summary>
    public string? PaymentRoute { get; set; }

    /// <summary>Tab Detail Transaksi: nomor invoice (mengandung).</summary>
    public string? Search { get; set; }

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;

    /// <summary>Tab pengecualian: batas baris, 1–500. Bawaan 200.</summary>
    public int? MaxRows { get; set; }
}

public static class ServiceFeeReportLimits
{
    public const int MaxRangeDays = 366;
    public const int MaxPageSize = 100;
    public const int DefaultPageSize = 25;

    /// <summary>Batas pindai pengecualian (baris invoice dan rincian jasa) per panggilan.</summary>
    public const int MaxExceptionScan = 5000;
    public const int DefaultExceptionRows = 200;
    public const int MaxExceptionRows = 500;
}

/// <summary>Rentang dan basis yang benar-benar dipakai, supaya layar menjelaskannya.</summary>
public sealed class ServiceFeeReportScopeInfo
{
    public string PeriodBasis { get; set; } = string.Empty;
    public string PeriodBasisDescription { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    /// <summary>True bila tanggal dari server (pengguna tidak mengisi) — layar menampilkannya agar tidak menyesatkan.</summary>
    public bool DatesDefaulted { get; set; }

    /// <summary>Catatan cakupan yang harus terlihat di layar (mis. refund tidak termasuk).</summary>
    public List<string> Notes { get; set; } = [];
}

// ── Tab 1: Rekap Unit Pelayanan ──────────────────────────────────────────────────────────

public sealed class ServiceFeeUnitSummaryResponse
{
    public ServiceFeeReportScopeInfo Scope { get; set; } = new();
    public List<ServiceFeeUnitSummaryRow> Rows { get; set; } = [];
    public ServiceFeeUnitSummaryTotals Totals { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalData { get; set; }
    public int TotalPage { get; set; }
}

/// <summary>
/// Grain = baris invoice (BilInvoiceItem) per unit kunjungan. Pendapatan, Jasa Dokter, dan Belum Dialokasikan (DEC-08);
/// Jasa Dokter adalah hak jasa dan BUKAN pendapatan kedua.
/// </summary>
public sealed class ServiceFeeUnitSummaryRow
{
    /// <summary>Null = unit tidak diketahui (kunjungan atau unit hilang) — baris pengecualian, bukan nol.</summary>
    public Guid? ServiceUnitId { get; set; }
    public string ServiceUnitName { get; set; } = string.Empty;

    public int ItemCount { get; set; }

    /// <summary>DISTINCT invoice pada unit ini. Jumlah antarunit tidak sama dengan total bila satu invoice menyentuh banyak unit.</summary>
    public int InvoiceCount { get; set; }

    /// <summary>Gross charge: kuantitas × harga satuan baris aktif.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Diskon yang melekat pada baris (diskon tingkat invoice tidak dialokasikan ke unit).</summary>
    public decimal ItemDiscountAmount { get; set; }

    /// <summary>Net charge = gross − diskon baris.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Kategori Pendapatan (= net charge).</summary>
    public decimal RevenueAmount { get; set; }

    /// <summary>Kategori Jasa Dokter: hak jasa disetujui (hasil jasa Approved/HandedOff).</summary>
    public decimal FeeApprovedAmount { get; set; }

    /// <summary>Hak jasa yang belum disetujui (Calculated/Verified); belum menjadi kewajiban.</summary>
    public decimal FeePendingAmount { get; set; }

    /// <summary>Kategori Belum Dialokasikan = Pendapatan − seluruh hak jasa (disetujui + belum). Bukan kategori RS.</summary>
    public decimal UnallocatedAmount { get; set; }

    /// <summary>Jumlah baris pembawa jasa yang belum punya rincian jasa.</summary>
    public int FeeMissingItemCount { get; set; }

    /// <summary>COMPLETE, PARTIAL (ada jasa belum terhitung), atau EXCEPTION (unit tidak diketahui atau jasa melebihi pendapatan).</summary>
    public string DataStatus { get; set; } = ServiceFeeDataStatuses.Complete;
}

public sealed class ServiceFeeUnitSummaryTotals
{
    public int ItemCount { get; set; }

    /// <summary>DISTINCT invoice se-laporan (bukan jumlah per unit).</summary>
    public int InvoiceCount { get; set; }

    public decimal GrossAmount { get; set; }
    public decimal ItemDiscountAmount { get; set; }

    /// <summary>Diskon tingkat invoice (tanpa baris): diinformasikan terpisah dan tidak masuk net per unit.</summary>
    public decimal InvoiceLevelDiscountAmount { get; set; }

    public decimal NetAmount { get; set; }
    public decimal FeeApprovedAmount { get; set; }
    public decimal FeePendingAmount { get; set; }
    public decimal UnallocatedAmount { get; set; }

    /// <summary>
    /// Penerimaan bersih pasien pada invoice se-laporan (alokasi dikurangi pembalikan). Tingkat invoice: tidak dipecah ke unit.
    /// Basis PAYMENT: hanya yang jatuh pada rentang tanggal.
    /// </summary>
    public decimal CollectedAmount { get; set; }
}

public static class ServiceFeeDataStatuses
{
    public const string Complete = "COMPLETE";
    public const string Partial = "PARTIAL";
    public const string Exception = "EXCEPTION";
}

// ── Tab 2: Detail Transaksi ──────────────────────────────────────────────────────────────

public sealed class ServiceFeeTransactionRow
{
    public Guid InvoiceItemId { get; set; }
    public Guid InvoiceId { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public string InvoiceStatus { get; set; } = string.Empty;

    /// <summary>Tanggal bisnis finalisasi (WIB).</summary>
    public DateOnly? InvoiceBusinessDate { get; set; }
    public DateOnly VisitDate { get; set; }
    public DateOnly? ServiceDate { get; set; }

    public Guid? ServiceUnitId { get; set; }
    public string ServiceUnitName { get; set; } = string.Empty;

    /// <summary>Null bila pemanggil tidak berhak ReadPatientIdentity.</summary>
    public string? PatientName { get; set; }
    public string? MedicalRecordNumber { get; set; }
    public bool IsPatientIdentityMasked { get; set; }

    public string Description { get; set; } = string.Empty;
    public string SourceDomain { get; set; } = string.Empty;
    public string PayerKind { get; set; } = string.Empty;

    public decimal GrossAmount { get; set; }
    public decimal ItemDiscountAmount { get; set; }
    public decimal NetAmount { get; set; }

    /// <summary>Hak jasa pada baris ini; null bila pemanggil tidak berhak ReadFees.</summary>
    public decimal? FeeAmount { get; set; }
    public int FeeDetailCount { get; set; }

    /// <summary>NOT_APPLICABLE, NOT_CALCULATED, CALCULATED, atau APPROVED (turunan; bukan status per penerima).</summary>
    public string FeeStatus { get; set; } = ServiceFeeRowFeeStatuses.NotApplicable;

    /// <summary>Selalu positif atau nol; Belum Dialokasikan = net − hak jasa (hanya bila ReadFees).</summary>
    public decimal? UnallocatedAmount { get; set; }

    // Tingkat INVOICE: nilai sama berulang pada setiap baris invoice yang sama; jangan dijumlahkan.
    public decimal InvoicePatientAmount { get; set; }
    public decimal InvoicePrimaryAmount { get; set; }
    public decimal InvoiceCollectedAmount { get; set; }

    /// <summary>NO_PATIENT_AMOUNT, NOT_PAID, PARTIAL, atau PAID (bagian pasien; penjamin tidak dinilai di sini).</summary>
    public string SettlementStatus { get; set; } = string.Empty;
}

public static class ServiceFeeRowFeeStatuses
{
    public const string NotApplicable = "NOT_APPLICABLE";
    public const string NotCalculated = "NOT_CALCULATED";
    public const string Calculated = "CALCULATED";
    public const string Approved = "APPROVED";
}

public static class ServiceFeeSettlementStatuses
{
    public const string NoPatientAmount = "NO_PATIENT_AMOUNT";
    public const string NotPaid = "NOT_PAID";
    public const string Partial = "PARTIAL";
    public const string Paid = "PAID";
}

// ── Tab 3: Jasa Dokter ───────────────────────────────────────────────────────────────────

public sealed class ServiceFeeMedicalFeeReportResponse
{
    public ServiceFeeReportScopeInfo Scope { get; set; } = new();
    public ServiceFeeMedicalFeeSummary Summary { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalData { get; set; }
    public int TotalPage { get; set; }
    public List<ServiceFeeMedicalFeeRow> Rows { get; set; } = [];
}

public sealed class ServiceFeeMedicalFeeSummary
{
    public int DetailCount { get; set; }

    /// <summary>DISTINCT hasil jasa (MdfServiceFee).</summary>
    public int FeeCount { get; set; }

    /// <summary>Jumlah hak jasa per rincian (grain rincian).</summary>
    public decimal DetailTotalAmount { get; set; }

    /// <summary>Jumlah nilai akhir DISTINCT hasil jasa (grain hasil jasa, termasuk koreksi). Tidak sama dengan rincian bila ada koreksi atau rincian di luar rentang.</summary>
    public decimal FeeFinalTotalAmount { get; set; }

    public int FinanceApFeeCount { get; set; }
    public int PayrollFeeCount { get; set; }
    public int HeldFeeCount { get; set; }
    public int UnroutedFeeCount { get; set; }
}

public sealed class ServiceFeeMedicalFeeRow
{
    public Guid ServiceFeeDetailId { get; set; }
    public Guid ServiceFeeId { get; set; }
    public string FeeNumber { get; set; } = string.Empty;
    public string PeriodCode { get; set; } = string.Empty;

    public string PayeeType { get; set; } = string.Empty;
    public Guid PayeeReferenceId { get; set; }
    public string PayeeDisplayName { get; set; } = string.Empty;
    public bool IsPayeeNameMasked { get; set; }

    /// <summary>HOSPITAL, EXTERNAL, UNCLASSIFIED, NOT_APPLICABLE (kategori administratif dari HR, terpisah dari jalur).</summary>
    public string? DoctorCategory { get; set; }

    public DateOnly ServiceDate { get; set; }
    public string SourceDomain { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;

    public Guid? InvoiceItemId { get; set; }
    public Guid? InvoiceId { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? PatientName { get; set; }
    public bool IsPatientIdentityMasked { get; set; }
    public string? ServiceUnitName { get; set; }
    public string? Description { get; set; }

    public decimal BaseAmount { get; set; }
    public decimal SharingPercentage { get; set; }

    /// <summary>Hak jasa rincian ini (grain rincian).</summary>
    public decimal CalculatedAmount { get; set; }

    // Tingkat HASIL JASA: berulang pada setiap rincian milik hasil jasa yang sama; jangan dijumlahkan.
    public string FeeStatus { get; set; } = string.Empty;
    public decimal FeeGrossAmount { get; set; }
    public decimal FeeAdjustmentAmount { get; set; }
    public decimal FeeFinalAmount { get; set; }
    public string? PaymentRoute { get; set; }
    public string? PaymentRouteLabel { get; set; }

    /// <summary>Status pembayaran dari sumbernya (klaim Payroll atau utang AP), bukan dari jalur: MdfPaymentTraceStatuses.</summary>
    public string PaymentStatus { get; set; } = string.Empty;

    public string? PayrollClaimStatus { get; set; }
    public string? PayrollRunNumber { get; set; }
    public string? PayrollRunStatus { get; set; }
    public string? PayableNumber { get; set; }
    public string? PayableStatus { get; set; }
    public decimal? PayableOutstandingAmount { get; set; }
    public decimal? PayablePaidAmount { get; set; }

    public List<string> ExceptionCodes { get; set; } = [];
}

// ── Pengecualian ─────────────────────────────────────────────────────────────────────────

public static class ServiceFeeReportExceptionCodes
{
    public const string UnitUnknown = "UNIT_UNKNOWN";
    public const string FeeNotCalculated = "FEE_NOT_CALCULATED";
    public const string FeeExceedsRevenue = "FEE_EXCEEDS_REVENUE";
    public const string FeeDetailWithoutInvoiceItem = "FEE_DETAIL_WITHOUT_INVOICE_ITEM";
    public const string FeeNotRouted = "FEE_NOT_ROUTED";
    public const string PaymentRouteMismatch = "PAYMENT_ROUTE_MISMATCH";
    public const string PaymentRouteConflict = "PAYMENT_ROUTE_CONFLICT";
    public const string ApPayableMismatch = "AP_PAYABLE_MISMATCH";
}

public static class ServiceFeeExceptionSeverities
{
    /// <summary>Data belum lengkap atau menunggu proses; bukan salah nilai.</summary>
    public const string Warning = "WARNING";

    /// <summary>Nilai atau jalur bertentangan; perlu ditangani pemilik modul sumber.</summary>
    public const string Error = "ERROR";
}

public sealed class ServiceFeeExceptionsResponse
{
    public ServiceFeeReportScopeInfo Scope { get; set; } = new();

    /// <summary>True bila pindai terpotong batas; persempit rentang.</summary>
    public bool Truncated { get; set; }

    public int ExceptionCount { get; set; }
    public List<ServiceFeeExceptionCodeCount> CountsByCode { get; set; } = [];
    public List<ServiceFeeExceptionRow> Rows { get; set; } = [];
}

public sealed class ServiceFeeExceptionCodeCount
{
    public string Code { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public int Count { get; set; }
}

/// <summary>Satu pengecualian. Tidak memuat identitas pasien atau penerima; telusur lewat id. Laporan tidak mengubah nilai sumber.</summary>
public sealed class ServiceFeeExceptionRow
{
    public string Code { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Guid? InvoiceId { get; set; }
    public string? InvoiceNumber { get; set; }
    public Guid? InvoiceItemId { get; set; }
    public Guid? ServiceFeeId { get; set; }
    public string? FeeNumber { get; set; }
    public Guid? ServiceFeeDetailId { get; set; }
    public decimal? Expected { get; set; }
    public decimal? Actual { get; set; }
}

public sealed class ServiceFeeTransactionReportResponse
{
    public ServiceFeeReportScopeInfo Scope { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalData { get; set; }
    public int TotalPage { get; set; }
    public List<ServiceFeeTransactionRow> Rows { get; set; } = [];
}

/// <summary>Input tidak sah (basis, rentang, ukuran). Dipetakan controller ke 400.</summary>
public sealed class ServiceFeeReportBadRequestException(string message) : Exception(message);

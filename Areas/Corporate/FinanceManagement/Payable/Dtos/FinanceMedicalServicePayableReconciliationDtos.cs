namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;

// AP-BE-08 (Fase 8, master plan 4.7): rekonsiliasi baca-saja utang jasa medis. Tidak memuat nama penerima; hanya nomor
// utang, nomor pembayaran, dan nilai. Tidak mengubah data apa pun.

/// <summary>Query rekonsiliasi (GET /medical-service-payables/reconciliation).</summary>
public sealed class MedicalServicePayableReconciliationQuery
{
    /// <summary>Kode periode jasa, contoh "2027-07". Kosong = semua periode (dibatasi <see cref="MedicalServicePayableReconciliationLimits.MaxScan"/> utang).</summary>
    public string? PeriodCode { get; set; }

    /// <summary>Batas baris pengecualian yang dikembalikan, 1–500. Bawaan 200. Hitungan per kode tetap lengkap.</summary>
    public int? MaxExceptions { get; set; }
}

public static class MedicalServicePayableReconciliationLimits
{
    public const int MaxScan = 5000;
    public const int DefaultMaxExceptions = 200;
    public const int MaxAllowedExceptions = 500;
}

/// <summary>Kode pengecualian rekonsiliasi (MedicalServicePayableReconciliationExceptionCodes).</summary>
public static class MedicalServicePayableReconciliationExceptionCodes
{
    /// <summary>Original ≠ Outstanding + Paid + Adjusted.</summary>
    public const string BalanceInvariant = "BALANCE_INVARIANT";

    /// <summary>Sisa utang negatif.</summary>
    public const string NegativeOutstanding = "NEGATIVE_OUTSTANDING";

    /// <summary>Status tidak sesuai saldo (contoh PAID padahal masih ada sisa).</summary>
    public const string StatusBalanceMismatch = "STATUS_BALANCE_MISMATCH";

    /// <summary>Saldo sesudah mutasi terakhir ≠ sisa utang, atau utang tanpa mutasi.</summary>
    public const string MovementBalanceMismatch = "MOVEMENT_BALANCE_MISMATCH";

    /// <summary>Jumlah mutasi PEMBAYARAN-DOKUMEN ≠ PaidAmount.</summary>
    public const string MovementPaidMismatch = "MOVEMENT_PAID_MISMATCH";

    /// <summary>PaidAmount ≠ jumlah alokasi bersih pada pembayaran PAID.</summary>
    public const string PaidAllocationMismatch = "PAID_ALLOCATION_MISMATCH";

    /// <summary>Nilai jasa di Medical Fee ≠ nilai efektif utang, atau ada penyesuaian menunggu (R-1).</summary>
    public const string FeeAmountMismatch = "FEE_AMOUNT_MISMATCH";

    /// <summary>Jalur bayar hasil jasa bukan FINANCE_AP, atau Payroll punya klaim aktif atas hasil jasa yang sama.</summary>
    public const string PathConflict = "PATH_CONFLICT";

    /// <summary>Transfer bersih ≠ total − potongan + tambahan − deposit pada dokumen pembayaran.</summary>
    public const string PaymentNetMismatch = "PAYMENT_NET_MISMATCH";

    /// <summary>Total pembayaran ≠ jumlah alokasi tidak-pembalik.</summary>
    public const string PaymentAllocationTotalMismatch = "PAYMENT_ALLOCATION_TOTAL_MISMATCH";

    /// <summary>Lebih dari satu baris PPh 21 efektif pada satu pembayaran (pajak dobel).</summary>
    public const string TaxDuplicated = "TAX_DUPLICATED";
}

public sealed class MedicalServicePayableReconciliationResponse
{
    public string? PeriodCode { get; set; }

    /// <summary>Jumlah utang yang diperiksa.</summary>
    public int PayableCount { get; set; }

    /// <summary>True bila jumlah utang melebihi batas pindai; hasil hanya mencakup sebagian dan harus dipersempit per periode.</summary>
    public bool Truncated { get; set; }

    public decimal TotalOriginal { get; set; }
    public decimal TotalAdjusted { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal TotalOutstanding { get; set; }

    /// <summary>Jumlah nilai akhir hasil jasa di Medical Fee untuk utang yang diperiksa.</summary>
    public decimal TotalFeeFinal { get; set; }

    /// <summary>Alokasi bersih pada pembayaran berstatus PAID (pembanding TotalPaid).</summary>
    public decimal TotalPaidAllocated { get; set; }

    /// <summary>Jumlah dokumen pembayaran yang menyentuh utang yang diperiksa (selain DRAFT/REJECTED/CANCELLED).</summary>
    public int PaymentCount { get; set; }

    /// <summary>Jumlah transfer bersih pada pembayaran PAID.</summary>
    public decimal TotalNetTransfer { get; set; }

    /// <summary>Jumlah PPh 21 efektif pada pembayaran PAID.</summary>
    public decimal TotalPph21Withheld { get; set; }

    public int ExceptionCount { get; set; }
    public List<MedicalServicePayableReconciliationCodeCount> ExceptionsByCode { get; set; } = [];

    /// <summary>Paling banyak MaxExceptions baris, urut menurut kode lalu nomor.</summary>
    public List<MedicalServicePayableReconciliationException> Exceptions { get; set; } = [];

    /// <summary>True bila tidak ada pengecualian dan hasil tidak terpotong.</summary>
    public bool IsReconciled => ExceptionCount == 0 && !Truncated;
}

public sealed class MedicalServicePayableReconciliationCodeCount
{
    public string Code { get; set; } = string.Empty;
    public int Count { get; set; }
}

public sealed class MedicalServicePayableReconciliationException
{
    public string Code { get; set; } = string.Empty;
    public Guid? PayableId { get; set; }
    public string? PayableNumber { get; set; }
    public Guid? PaymentId { get; set; }
    public string? PaymentNumber { get; set; }
    public string Message { get; set; } = string.Empty;

    /// <summary>Nilai yang seharusnya; null bila pengecualian tidak berbentuk nilai.</summary>
    public decimal? Expected { get; set; }

    /// <summary>Nilai yang tercatat.</summary>
    public decimal? Actual { get; set; }
}

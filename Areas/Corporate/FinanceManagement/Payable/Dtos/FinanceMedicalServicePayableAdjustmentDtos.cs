namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;

/// <summary>
/// Kode pengecualian operasional penyesuaian utang jasa medis. Bukan status persetujuan baru: statusnya tetap
/// REQUESTED/APPROVED/REJECTED (keputusan pemilik 18 Desember 2026), pengecualian dihitung dari saldo utang saat dibaca.
/// </summary>
public static class MedicalServicePayableAdjustmentExceptionCodes
{
    /// <summary>
    /// TIDAK LAGI DIKELUARKAN sejak BE-FIN-ADJ-002 (R-2, DR-6): dipecah menjadi <see cref="PayableAlreadyPaid"/> dan
    /// <see cref="ReductionExceedsOutstanding"/>. Konstanta dipertahankan hanya agar rujukan lama tetap terbaca.
    /// </summary>
    public const string OverpaymentReview = "OVERPAYMENT_REVIEW";

    /// <summary>Utang sudah lunas dibayar (sisa 0, ada pembayaran): pengurangan tidak mungkin diposting.</summary>
    public const string PayableAlreadyPaid = "PAYABLE_ALREADY_PAID";

    /// <summary>Pengurangan melebihi sisa utang (sebagian jasa sudah dibayar): tidak diposting sebagian, tanpa piutang otomatis.</summary>
    public const string ReductionExceedsOutstanding = "REDUCTION_EXCEEDS_OUTSTANDING";

    /// <summary>
    /// Pengurangan menghabiskan seluruh utang yang belum pernah dibayar: yang dibutuhkan pembatalan penuh terkendali, yang belum
    /// tersedia (menunggu kontrak pembalikan Accounting, DR-4).
    /// </summary>
    public const string FullCancellationRequired = "FULL_CANCELLATION_REQUIRED";
}

/// <summary>Satu penyesuaian utang jasa medis, termasuk tautan ke koreksi Medical Fee asalnya.</summary>
public sealed class MedicalServicePayableAdjustmentResponse
{
    public Guid Id { get; set; }
    public string AdjustmentNumber { get; set; } = string.Empty;
    public Guid MedicalServicePayableId { get; set; }
    public string PayableNumber { get; set; } = string.Empty;
    public string PayableStatus { get; set; } = string.Empty;
    public decimal PayableOutstandingAmount { get; set; }

    /// <summary>Total yang sudah dibayarkan pada utang ini (dasar klasifikasi pengecualian).</summary>
    public decimal PayablePaidAmount { get; set; }

    /// <summary>DEBIT mengurangi utang, CREDIT menambah utang.</summary>
    public string Direction { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Reason { get; set; } = string.Empty;

    /// <summary>REQUESTED, APPROVED, atau REJECTED.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Kode pengecualian bila perlu penyelesaian Finance (lihat <see cref="MedicalServicePayableAdjustmentExceptionCodes"/>); selain itu null.</summary>
    public string? ExceptionCode { get; set; }
    public string? ExceptionMessage { get; set; }

    public Guid? MdfServiceFeeAdjustmentId { get; set; }
    public string? MedicalFeeAdjustmentNumber { get; set; }
    public Guid? ServiceFeeId { get; set; }

    public Guid RequestedBy { get; set; }
    public DateTimeOffset RequestedAt { get; set; }
    public Guid? ApprovedBy { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }
    public Guid RowVersion { get; set; }
}

public sealed class MedicalServicePayableAdjustmentQuery
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;

    /// <summary>REQUESTED, APPROVED, atau REJECTED; kosong = semua.</summary>
    public string? Status { get; set; }

    public Guid? PayableId { get; set; }

    /// <summary>Hanya penyesuaian REQUESTED yang tidak dapat diputuskan karena butuh penyelesaian pengecualian.</summary>
    public bool ExceptionsOnly { get; set; }
}

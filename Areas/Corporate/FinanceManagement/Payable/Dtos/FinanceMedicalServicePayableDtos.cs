namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;

// BE-FIN-150 (FIN-API-1.14 "Corporate / Finance Management / Medical Service Payable", FIN-DES-143/144/150).
// Nominal per penerima dan nama penerima adalah data sensitif: DTO ini tidak pernah ditulis ke custom logger.

/// <summary>Query daftar utang jasa medis (GET /medical-service-payables).</summary>
public sealed class MedicalServicePayableQuery
{
    /// <summary>Kode periode jasa, contoh "2027-07" (cocok persis).</summary>
    public string? PeriodCode { get; set; }

    /// <summary>Id penerima jasa (MstDoctor untuk DOCTOR, MstWorkforceProfile untuk jenis lain).</summary>
    public Guid? PayeeReferenceId { get; set; }

    /// <summary>OUTSTANDING, PARTIAL, PAID, atau CANCELLED.</summary>
    public string? Status { get; set; }

    /// <summary>Mencari nomor utang atau kode periode. Nama penerima sengaja tidak dapat dicari.</summary>
    public string? Search { get; set; }

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

/// <summary>Satu baris daftar utang jasa medis.</summary>
public class MedicalServicePayableListItem
{
    public Guid Id { get; set; }
    public string PayableNumber { get; set; } = string.Empty;
    public string PeriodCode { get; set; } = string.Empty;

    /// <summary>DOCTOR, NURSE, atau OTHER_PRACTITIONER.</summary>
    public string PayeeType { get; set; } = string.Empty;
    public Guid PayeeReferenceId { get; set; }

    /// <summary>
    /// Nama penerima: utuh bila pemanggil berhak FinanceMedicalServicePayable : ReadPayeeIdentity, selain itu tersamar
    /// (contoh "B**** S*****"). "-" bila data master tidak ditemukan.
    /// </summary>
    public string PayeeDisplayName { get; set; } = string.Empty;

    /// <summary>True bila <see cref="PayeeDisplayName"/> tersamar karena pemanggil tidak berhak ReadPayeeIdentity.</summary>
    public bool IsPayeeNameMasked { get; set; }

    public decimal OriginalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal AdjustedAmount { get; set; }
    public decimal OutstandingAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset RecognizedAt { get; set; }
    public Guid RowVersion { get; set; }
}

/// <summary>Detail utang jasa medis: item, buku mutasi, dan pembayaran yang menyentuhnya.</summary>
public sealed class MedicalServicePayableDetail : MedicalServicePayableListItem
{
    /// <summary>Hasil jasa Medical Fee asal utang ini (MdfServiceFee.Id).</summary>
    public Guid SourceMedicalServiceFeeId { get; set; }

    public List<MedicalServicePayableItemResponse> Items { get; set; } = [];
    public List<MedicalServicePayableMovementResponse> Movements { get; set; } = [];
    public List<MedicalServicePayablePaymentResponse> Payments { get; set; } = [];
}

public sealed class MedicalServicePayableItemResponse
{
    public Guid Id { get; set; }
    public Guid? SourceServiceFeeDetailId { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public sealed class MedicalServicePayableMovementResponse
{
    public Guid Id { get; set; }

    /// <summary>PENGAKUAN, PEMBAYARAN-DOKUMEN, atau PENYESUAIAN.</summary>
    public string MovementType { get; set; } = string.Empty;

    /// <summary>Selalu positif; arah mengikuti jenis mutasi.</summary>
    public decimal Amount { get; set; }
    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }
    public DateOnly BusinessDate { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public Guid? PaymentId { get; set; }
    public Guid? PaymentAllocationId { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
}

public sealed class MedicalServicePayablePaymentResponse
{
    public Guid PaymentId { get; set; }
    public Guid PaymentAllocationId { get; set; }
    public string PaymentNumber { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTimeOffset? PaidAt { get; set; }

    /// <summary>Nilai alokasi ke utang ini (bukan transfer bersih).</summary>
    public decimal AllocatedAmount { get; set; }
    public bool IsReversal { get; set; }
}

/// <summary>Ringkasan penyerahan Medical Fee yang menunggu diterima (GET /intake-status).</summary>
public sealed class MedicalServicePayableIntakeStatusResponse
{
    /// <summary>Jumlah penyerahan berstatus Created.</summary>
    public int PendingCount { get; set; }

    /// <summary>Jumlah nilai kotor penyerahan berstatus Created.</summary>
    public decimal PendingAmount { get; set; }

    /// <summary>Nilai saklar Finance:MedicalServicePayableIntake:Enabled.</summary>
    public bool WorkerEnabled { get; set; }

    /// <summary>
    /// Waktu utang jasa medis terakhir diterima (RecognizedAt terbaru). Tanpa tabel riwayat proses, waktu proses yang
    /// tidak menghasilkan utang tidak terekam; null bila belum pernah ada utang.
    /// </summary>
    public DateTimeOffset? LastRunAt { get; set; }
}

/// <summary>Permintaan Ambil Penyerahan (POST /intake).</summary>
public sealed class MedicalServicePayableIntakeRequest
{
    /// <summary>Batas penyerahan yang diolah, 1–500. Bawaan 200.</summary>
    public int? MaxCount { get; set; }
}

/// <summary>Hasil satu kali Ambil Penyerahan.</summary>
public sealed class MedicalServicePayableIntakeResponse
{
    /// <summary>Penyerahan yang menjadi utang baru.</summary>
    public int AcceptedCount { get; set; }

    /// <summary>Penyerahan yang ditolak Finance (dinyatakan Failed di Medical Fee beserta alasannya).</summary>
    public int FailedCount { get; set; }

    /// <summary>Penyerahan yang tidak menghasilkan utang baru: utangnya sudah ada (hanya dikonfirmasi ulang) atau statusnya berubah.</summary>
    public int SkippedCount { get; set; }

    /// <summary>Penyerahan yang gagal karena kendala teknis; tetap Created dan dicoba lagi pada pengambilan berikutnya.</summary>
    public int ErrorCount { get; set; }

    public List<MedicalServicePayableIntakeItemResponse> Items { get; set; } = [];

    public int Total => AcceptedCount + FailedCount + SkippedCount + ErrorCount;
}

public sealed class MedicalServicePayableIntakeItemResponse
{
    public Guid HandoffId { get; set; }
    public Guid ServiceFeeId { get; set; }

    /// <summary>Nomor hasil jasa dari Medical Fee; kosong bila Medical Fee tidak dipanggil (status sudah berubah atau kendala teknis).</summary>
    public string FeeNumber { get; set; } = string.Empty;

    /// <summary>ACCEPTED, FAILED, SKIPPED, atau ERROR (MedicalServicePayableIntakeOutcomes).</summary>
    public string Outcome { get; set; } = string.Empty;

    public string? Reason { get; set; }

    /// <summary>Nomor utang yang dibuat atau yang sudah ada.</summary>
    public string? PayableNumber { get; set; }
}

public static class MedicalServicePayableIntakeOutcomes
{
    public const string Accepted = "ACCEPTED";
    public const string Failed = "FAILED";
    public const string Skipped = "SKIPPED";
    public const string Error = "ERROR";
}

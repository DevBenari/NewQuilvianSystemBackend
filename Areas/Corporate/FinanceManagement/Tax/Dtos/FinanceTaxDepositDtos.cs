namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Dtos;

/// <summary>
/// Parameter daftar setoran pajak (BE-FIN-159, FIN-API-1.15). Semua saringan opsional.
/// </summary>
public sealed class TaxDepositQuery
{
    /// <summary>Masa pajak berbentuk <c>YYYY-MM</c>.</summary>
    public string? PeriodCode { get; set; }

    /// <summary>Salah satu delapan kode jenis setoran (PPH21, PPH23, PPH4_2, PPH26, PPH25, PPH29, PPN, OTHER).</summary>
    public string? DepositTaxType { get; set; }

    /// <summary><c>ACTIVE</c>, <c>CANCELLED</c>, atau <c>ALL</c> (bawaan).</summary>
    public string? Status { get; set; } = "ALL";

    /// <summary>Nomor setoran atau NTPN (sebagian).</summary>
    public string? Search { get; set; }

    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

/// <summary>Satu baris pada daftar setoran pajak.</summary>
public class TaxDepositListItem
{
    public Guid Id { get; set; }
    public string DepositNumber { get; set; } = string.Empty;
    public string DepositTaxType { get; set; } = string.Empty;
    public string DepositTaxTypeLabel { get; set; } = string.Empty;

    /// <summary>Masa pajak <c>YYYY-MM</c>.</summary>
    public string PeriodCode { get; set; } = string.Empty;

    public DateOnly DepositDate { get; set; }
    public string Ntpn { get; set; } = string.Empty;
    public decimal Amount { get; set; }

    /// <summary>Nama bank + empat digit terakhir rekening. Nomor rekening utuh tidak pernah dikirim.</summary>
    public string SourceBankAccountLabel { get; set; } = string.Empty;

    /// <summary><c>ACTIVE</c> atau <c>CANCELLED</c> (diturunkan dari kolom batal, tidak disimpan).</summary>
    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
    public string? CreatedByName { get; set; }
}

/// <summary>Detail setoran pajak: seluruh field daftar ditambah identitas badan hukum, catatan, dan data pembatalan.</summary>
public sealed class TaxDepositDetail : TaxDepositListItem
{
    public string LegalEntityName { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? CancelReason { get; set; }
    public DateTime? CancelledAt { get; set; }
    public string? CancelledByName { get; set; }
    public Guid RowVersion { get; set; }
}

/// <summary>
/// Permintaan catat setoran pajak (FIN-VAL-331..337, 343). Badan hukum tidak dikirim klien: server mengisinya
/// dari badan hukum utama (FIN-DES-151).
/// </summary>
public sealed class CreateTaxDepositRequest
{
    public string? DepositTaxType { get; set; }

    /// <summary>Masa pajak <c>YYYY-MM</c>.</summary>
    public string? PeriodCode { get; set; }

    /// <summary>Tanggal setor <c>YYYY-MM-DD</c>.</summary>
    public DateOnly? DepositDate { get; set; }

    /// <summary>NTPN; spasi dibuang dan huruf dibesarkan oleh server.</summary>
    public string? Ntpn { get; set; }

    public decimal Amount { get; set; }
    public Guid SourceBankAccountId { get; set; }
    public string? Notes { get; set; }
}

/// <summary>Permintaan batal setoran pajak (FIN-VAL-340, 342).</summary>
public sealed class CancelTaxDepositRequest
{
    /// <summary>Alasan, 10–500 karakter setelah dipangkas.</summary>
    public string? Reason { get; set; }

    /// <summary>Token konkurensi dari <see cref="TaxDepositDetail.RowVersion"/>.</summary>
    public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Pilihan rekening bank sumber untuk form catat setoran.</summary>
public sealed class TaxSourceBankAccountOption
{
    public Guid Value { get; set; }

    /// <summary>Nama bank + empat digit terakhir rekening.</summary>
    public string Label { get; set; } = string.Empty;

    public string? BankName { get; set; }
    public string? AccountName { get; set; }
}

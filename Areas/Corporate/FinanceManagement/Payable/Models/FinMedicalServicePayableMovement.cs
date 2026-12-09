using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;

/// <summary>
/// Buku mutasi utang jasa tenaga medis (FIN-DES-145, memenuhi FIN-DES-091; BE-FIN-148).
/// Bentuknya mengikuti FinSupplierPayableMovement: setiap perubahan OutstandingAmount pada
/// FinMedicalServicePayable menulis satu baris di transaksi yang sama, sehingga posisi utang per
/// tanggal (kelompok UTANG-JASA-MEDIS, FIN-DEC-122) dapat dihitung dari buku ini.
///
/// Invariant (data-dictionary.md bagian X.1, FIN-VAL-330):
/// - MovementType IN ('PENGAKUAN','PEMBAYARAN-DOKUMEN','PENYESUAIAN') (CK_FinMedicalServicePayableMovement_Type).
/// - Amount &gt; 0; arah ditentukan jenis mutasi (CK_FinMedicalServicePayableMovement_Amount).
/// - BalanceBefore &gt;= 0 dan BalanceAfter &gt;= 0 (CK_FinMedicalServicePayableMovement_BalanceNonNegative).
/// - PENGAKUAN menambah saldo, PEMBAYARAN-DOKUMEN mengurangi saldo, PENYESUAIAN boleh ke dua arah
///   (CK_FinMedicalServicePayableMovement_Balance).
/// - PEMBAYARAN-DOKUMEN wajib membawa PaymentId dan PaymentAllocationId
///   (CK_FinMedicalServicePayableMovement_PaymentReference).
/// Amount, BalanceBefore, dan BalanceAfter adalah penghasilan tenaga medis (sensitif): jangan dicatat ke custom logger.
/// </summary>
[Table("FinMedicalServicePayableMovement", Schema = "public")]
public sealed class FinMedicalServicePayableMovement : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>FK ke utang jasa tenaga medis induk (Restrict).</summary>
    public Guid MedicalServicePayableId { get; set; }
    public FinMedicalServicePayable? MedicalServicePayable { get; set; }

    /// <summary>PENGAKUAN, PEMBAYARAN-DOKUMEN, atau PENYESUAIAN (FinMedicalServicePayableMovementTypes).</summary>
    [Required, MaxLength(30)]
    public string MovementType { get; set; } = string.Empty;

    /// <summary>Selalu positif; arah (menambah atau mengurangi saldo) ditentukan MovementType.</summary>
    public decimal Amount { get; set; }

    public decimal BalanceBefore { get; set; }
    public decimal BalanceAfter { get; set; }

    /// <summary>Tanggal bisnis WIB.</summary>
    public DateOnly BusinessDate { get; set; }

    /// <summary>Waktu kejadian (UTC).</summary>
    public DateTimeOffset OccurredAt { get; set; }

    /// <summary>FK ke FinPayment; wajib untuk PEMBAYARAN-DOKUMEN.</summary>
    public Guid? PaymentId { get; set; }

    /// <summary>FK ke FinPaymentAllocation (satu baris per alokasi); wajib untuk PEMBAYARAN-DOKUMEN.</summary>
    public Guid? PaymentAllocationId { get; set; }

    /// <summary>Nomor pembayaran atau nomor penyerahan Medical Fee.</summary>
    [MaxLength(100)]
    public string? ReferenceNumber { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    /// <summary>Jejak lintas modul.</summary>
    public Guid CorrelationId { get; set; }
    public Guid CausationId { get; set; }
}

public static class FinMedicalServicePayableMovementTypes
{
    public const string Pengakuan = "PENGAKUAN";
    public const string PembayaranDokumen = "PEMBAYARAN-DOKUMEN";
    public const string Penyesuaian = "PENYESUAIAN";
}

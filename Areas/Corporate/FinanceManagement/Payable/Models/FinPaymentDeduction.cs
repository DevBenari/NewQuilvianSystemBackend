using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;

/// <summary>
/// Rincian potongan dan tambahan pembayaran (FIN-DES-026, FIN-DES-027, Amendment A.3, FR-FIN-050).
/// Dipakai saat menyusun pembayaran rekap, terutama untuk honor tenaga medis/dokter kotor
/// yang terkena PPh 21, kasbon, iuran, potongan utang pasien yang dijamin potong honor,
/// atau tambahan sitting fee.
///
/// Invariant:
/// - Direction IN ('DEDUCTION','ADDITION') (CK_FinPaymentDeduction_Direction).
/// - Amount > 0 (CK_FinPaymentDeduction_Amount).
/// - DeductionType IN ('PPH21','PPH23','PPH4_2','KASBON','PATIENT_DEBT','SITTING_FEE','KSO','IURAN','OTHER')
///   (CK_FinPaymentDeduction_Type; PPH23 dan PPH4_2 ditambahkan BE-FIN-148, FIN-DES-148).
/// - DeductionType != 'OTHER' OR Reason IS NOT NULL (CK_FinPaymentDeduction_OtherReason).
/// - IsReversal = true ⇒ ReversalOfDeductionId IS NOT NULL (CK_FinPaymentDeduction_Reversal, FIN-VAL-326).
/// - Satu baris hanya dapat dibalik sekali (unique parsial IX_FinPaymentDeduction_ReversalOfDeductionId).
/// - TaxPeriodMonth NULL atau 1–12 (CK_FinPaymentDeduction_TaxPeriodMonth).
///
/// Kolom rincian pajak (BE-FIN-148, FIN-DES-148/149, data-dictionary.md bagian X.2) hanya disimpan; aturan
/// pengisiannya ditegakkan service pada task BE-FIN-153..155. TaxableGrossAmount, TaxBaseAmount, dan
/// TaxCalculationJson sensitif dan tidak boleh masuk custom logger.
/// </summary>
[Table("FinPaymentDeduction", Schema = "public")]
public sealed class FinPaymentDeduction : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>FK ke induk pembayaran FinPayment.</summary>
    public Guid PaymentId { get; set; }
    public FinPayment? Payment { get; set; }

    /// <summary>PPH21, KASBON, PATIENT_DEBT, SITTING_FEE, KSO, IURAN, atau OTHER.</summary>
    [Required, MaxLength(30)] public string DeductionType { get; set; } = string.Empty;

    /// <summary>DEDUCTION (mengurangi transfer) atau ADDITION (menambah transfer).</summary>
    [Required, MaxLength(10)] public string Direction { get; set; } = FinPaymentDeductionDirections.Deduction;

    /// <summary>Selalu positif; arah ditentukan kolom Direction.</summary>
    public decimal Amount { get; set; }

    /// <summary>Keterangan, wajib diisi bila DeductionType = OTHER.</summary>
    [MaxLength(500)] public string? Reason { get; set; }

    /// <summary>Nomor bukti rujukan (misalnya nomor kasbon, nomor bukti setor iuran, dll.).</summary>
    [MaxLength(100)] public string? ReferenceNumber { get; set; }

    // ── Rincian pajak dan pembalik (BE-FIN-148, FIN-DES-148, FIN-DES-149) ──

    /// <summary>Bruto dasar pajak: jumlah alokasi untuk PPh 21 jasa medis; nilai jasa/sewa untuk baris ketik.</summary>
    public decimal? TaxableGrossAmount { get; set; }

    /// <summary>Dasar Pengenaan Pajak. Jasa medis bukan pegawai: 50% × bruto. Wajib untuk baris pajak baru (service).</summary>
    public decimal? TaxBaseAmount { get; set; }

    /// <summary>Tarif efektif (persen, 4 desimal). Progresif: Amount / TaxBaseAmount × 100; tarif tunggal untuk baris ketik.</summary>
    public decimal? TaxRatePercent { get; set; }

    /// <summary>
    /// Versi Kebijakan PPh yang dipakai baris yang dihitung sistem. Panjang 100 mengikuti PrlTaxPolicy.PolicyVersion (Payroll);
    /// kamus data X.2 menulis 50 — dilebarkan BE-FIN-154 supaya versi yang sah tidak gagal tersimpan.
    /// </summary>
    [MaxLength(100)] public string? TaxPolicyVersion { get; set; }

    /// <summary>Rincian hitung dari mesin pajak (jsonb). Sensitif — tidak boleh masuk custom logger.</summary>
    public string? TaxCalculationJson { get; set; }

    /// <summary>Baris yang dihitung sistem; tidak dapat dibuat atau diubah klien.</summary>
    public bool IsSystemCalculated { get; set; }

    /// <summary>Baris pembalik koreksi potongan pajak; wajib menunjuk ReversalOfDeductionId.</summary>
    public bool IsReversal { get; set; }

    /// <summary>FK ke baris potongan yang dibalik (Restrict). Satu baris hanya dapat dibalik sekali.</summary>
    public Guid? ReversalOfDeductionId { get; set; }

    /// <summary>Tahun masa pajak; diisi saat PAID dari tanggal bayar (WIB). Pembalik/pengganti menyalin masa baris asli.</summary>
    public int? TaxPeriodYear { get; set; }

    /// <summary>Bulan masa pajak (1–12).</summary>
    public short? TaxPeriodMonth { get; set; }

    /// <summary>Alasan koreksi; wajib pada pembalik dan pengganti, 10–500 karakter (service).</summary>
    [MaxLength(500)] public string? CorrectionReason { get; set; }
}

public static class FinPaymentDeductionTypes
{
    public const string Pph21 = "PPH21";
    public const string Pph23 = "PPH23";
    public const string Pph4_2 = "PPH4_2";
    public const string Kasbon = "KASBON";
    public const string PatientDebt = "PATIENT_DEBT";
    public const string SittingFee = "SITTING_FEE";
    public const string Kso = "KSO";
    public const string Iuran = "IURAN";
    public const string Other = "OTHER";
}

public static class FinPaymentDeductionDirections
{
    public const string Deduction = "DEDUCTION";
    public const string Addition = "ADDITION";
}

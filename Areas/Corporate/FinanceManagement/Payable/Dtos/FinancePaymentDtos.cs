using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;

public sealed class PaymentAllocationResponse
{
    public Guid Id { get; set; }
    public string PayableType { get; set; } = string.Empty;
    public Guid? SupplierPayableId { get; set; }
    public Guid? MedicalServicePayableId { get; set; }
    public decimal Amount { get; set; }
    public bool IsReversal { get; set; }
    public Guid? ReversalOfAllocationId { get; set; }
}

public sealed class PaymentDeductionResponse
{
    public Guid Id { get; set; }
    public string DeductionType { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Reason { get; set; }
    public string? ReferenceNumber { get; set; }

    // BE-FIN-153 (FIN-DES-148/149): rincian pajak dan pembalik. TaxCalculationJson sengaja TIDAK dikirim (sensitif).

    /// <summary>Bruto dasar pajak.</summary>
    public decimal? TaxableGrossAmount { get; set; }

    /// <summary>DPP.</summary>
    public decimal? TaxBaseAmount { get; set; }

    /// <summary>Tarif (persen) — tarif tunggal untuk baris ketik, tarif efektif untuk baris sistem.</summary>
    public decimal? TaxRatePercent { get; set; }

    /// <summary>Versi Kebijakan PPh untuk baris yang dihitung sistem.</summary>
    public string? TaxPolicyVersion { get; set; }

    /// <summary>True untuk baris PPh 21 yang dihitung sistem; tidak dapat diubah dari layar.</summary>
    public bool IsSystemCalculated { get; set; }

    public bool IsReversal { get; set; }
    public Guid? ReversalOfDeductionId { get; set; }
    public int? TaxPeriodYear { get; set; }
    public int? TaxPeriodMonth { get; set; }
    public string? CorrectionReason { get; set; }

    /// <summary>BE-FIN-155: true bila baris ini sudah dibalik oleh Koreksi Potongan Pajak (tidak dapat dikoreksi lagi).</summary>
    public bool IsCorrected { get; set; }
}

public class PaymentResponse
{
    public Guid Id { get; set; }
    public string PaymentNumber { get; set; } = string.Empty;
    public string PaymentType { get; set; } = string.Empty;
    public Guid PayeeReferenceId { get; set; }
    public Guid BankAccountId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal AllocatedAmount { get; set; }
    public decimal DeductionAmount { get; set; }
    public decimal AdditionAmount { get; set; }
    public decimal DepositAppliedAmount { get; set; }
    public decimal NetTransferAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? ApprovalTier { get; set; }
    public Guid RequestedBy { get; set; }
    public DateTimeOffset RequestedAt { get; set; }
    public Guid? ApprovedBy { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
    public DateTimeOffset? PaidAt { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? RejectionReason { get; set; }
    public string? Notes { get; set; }
    public Guid RowVersion { get; set; }
}

public sealed class PaymentReturnDepositResponse
{
    public Guid Id { get; set; }
    public Guid SupplierReturnDepositId { get; set; }
    public string ReturnNumber { get; set; } = string.Empty;
    public decimal UsedAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset UsedAt { get; set; }
    public DateTimeOffset? ReleasedAt { get; set; }
}

public sealed class PaymentDetailResponse : PaymentResponse
{
    public List<PaymentAllocationResponse> Allocations { get; set; } = [];
    public List<PaymentDeductionResponse> Deductions { get; set; } = [];
    public List<PaymentReturnDepositResponse> ReturnDeposits { get; set; } = [];
}

public sealed class AddPaymentReturnDepositRequest
{
    public Guid SupplierReturnDepositId { get; set; }
    public decimal UsedAmount { get; set; }
    public Guid ExpectedRowVersion { get; set; }
}

public sealed class PaymentAllocationRequestDto
{
    public string PayableType { get; set; } = string.Empty;
    public Guid PayableId { get; set; }
    public decimal Amount { get; set; }
}

public sealed class PaymentDeductionRequestDto
{
    public string DeductionType { get; set; } = string.Empty;
    public string Direction { get; set; } = string.Empty;

    /// <summary>
    /// Nilai potongan/tambahan. Untuk baris pajak (PPH21, PPH23, PPH4_2) wajib sama dengan DPP × tarif / 100 dibulatkan ke rupiah;
    /// boleh dikosongkan (0) agar diisi hasil hitung server.
    /// </summary>
    public decimal Amount { get; set; }
    public string? Reason { get; set; }
    public string? ReferenceNumber { get; set; }

    // BE-FIN-153 (FIN-DES-148, FIN-VAL-321/322): hanya untuk baris pajak yang diketik petugas.

    /// <summary>Bruto dasar pajak (nilai jasa/sewa). Opsional.</summary>
    public decimal? TaxableGrossAmount { get; set; }

    /// <summary>DPP. Wajib untuk baris pajak, &gt; 0, maksimal 2 desimal.</summary>
    public decimal? TaxBaseAmount { get; set; }

    /// <summary>Tarif persen. Wajib untuk baris pajak, 0–100, maksimal 4 desimal.</summary>
    public decimal? TaxRatePercent { get; set; }

    /// <summary>Dikirim true → 400. Baris yang dihitung sistem hanya dibuat server.</summary>
    public bool? IsSystemCalculated { get; set; }
}

public sealed class CreatePaymentRequest
{
    public string PaymentType { get; set; } = string.Empty;
    public Guid PayeeReferenceId { get; set; }
    public Guid BankAccountId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public List<PaymentAllocationRequestDto> Allocations { get; set; } = [];
    public List<PaymentDeductionRequestDto>? Deductions { get; set; }
}

public sealed class UpdatePaymentRequest
{
    public Guid ExpectedRowVersion { get; set; }
    public Guid BankAccountId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public List<PaymentAllocationRequestDto> Allocations { get; set; } = [];
    public List<PaymentDeductionRequestDto>? Deductions { get; set; }
}

public sealed class PaymentRowVersionRequest
{
    public Guid ExpectedRowVersion { get; set; }
}

public sealed class RejectPaymentRequest
{
    public Guid ExpectedRowVersion { get; set; }
    public string RejectionReason { get; set; } = string.Empty;
}

public sealed class MarkPaymentPaidRequest
{
    public Guid ExpectedRowVersion { get; set; }
    public string? ReferenceNumber { get; set; }
}

/// <summary>GET / — daftar pembayaran keluar berpaging (FIN-API-1.0, kolom Request `PaymentQuery`,
/// BE-FIN-122). Kontrak hanya menyebut "beserta statusnya"; filter yang disediakan adalah jenis
/// pembayaran, penerima, dan status.</summary>
public sealed class PaymentQuery
{
    public string? PaymentType { get; set; }
    public Guid? PayeeReferenceId { get; set; }
    public string? Status { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}


// ------------------------------------------------------------------------------------------------------------------------
// BE-FIN-152 (FIN-API-1.14, FIN-DES-147): pratinjau PPh 21 jasa medis bukan pegawai. Tidak menyimpan apa pun.
// ------------------------------------------------------------------------------------------------------------------------

/// <summary>Satu alokasi utang jasa medis yang akan dibayar, untuk pratinjau pajak.</summary>
public sealed class MedicalServiceTaxPreviewAllocation
{
    /// <summary>Id FinMedicalServicePayable.</summary>
    public Guid PayableId { get; set; }

    /// <summary>Nominal alokasi (> 0, ≤ sisa utang).</summary>
    public decimal Amount { get; set; }
}

/// <summary>Permintaan POST /payments/medical-service-tax-preview.</summary>
public sealed class MedicalServiceTaxPreviewRequest
{
    /// <summary>DOCTOR, NURSE, atau OTHER_PRACTITIONER.</summary>
    public string PayeeType { get; set; } = string.Empty;

    /// <summary>Id penerima: MstDoctor.Id untuk DOCTOR, MstWorkforceProfile.Id untuk jenis lain.</summary>
    public Guid PayeeReferenceId { get; set; }

    public List<MedicalServiceTaxPreviewAllocation>? Allocations { get; set; }

    /// <summary>Tanggal hitung (menentukan versi Kebijakan PPh dan masa pajak). Kosong = hari ini (WIB).</summary>
    public DateOnly? CalculationDate { get; set; }
}

/// <summary>Hasil pratinjau PPh 21 bukan pegawai.</summary>
public sealed class MedicalServiceTaxPreviewResponse
{
    /// <summary>Bruto dasar pajak (K-18): dokter = komponen jasa dokter sebanding bagian dibayar; selain dokter = jumlah alokasi.</summary>
    public decimal GrossAmount { get; set; }

    /// <summary>Jumlah alokasi utang yang akan dibayar.</summary>
    public decimal AllocatedAmount { get; set; }

    /// <summary>DPP = bruto × dasar pengenaan bukan pegawai kebijakan (contoh 50%).</summary>
    public decimal TaxBaseAmount { get; set; }

    /// <summary>PPh 21. Null bila mesin menahan perhitungan; alasannya di <see cref="Issues"/>.</summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>Tarif efektif = PPh / DPP × 100 (4 desimal). Null bila PPh tidak dapat dihitung.</summary>
    public decimal? EffectiveRatePercent { get; set; }

    /// <summary>Versi Kebijakan PPh yang dipakai.</summary>
    public string PolicyVersion { get; set; } = string.Empty;

    /// <summary>
    /// Cara hitung dari kebijakan: PER_PAYMENT (tarif atas gabungan bruto satu masa pajak, dikurangi PPh yang sudah dipotong pada
    /// masa itu; K-04) atau CUMULATIVE. <see cref="GrossAmount"/> dan <see cref="TaxBaseAmount"/> tetap milik pembayaran ini.
    /// </summary>
    public string Method { get; set; } = string.Empty;

    public DateOnly CalculationDate { get; set; }
    public int TaxYear { get; set; }
    public int TaxMonth { get; set; }

    /// <summary>Penahan dari mesin pajak; kosong bila perhitungan sah.</summary>
    public List<string> Issues { get; set; } = [];
}

// ------------------------------------------------------------------------------------------------------------------------
// BE-FIN-155 (FIN-API-1.14, FIN-DES-149, FIN-VAL-323..326): Koreksi Potongan Pajak pada pembayaran PAID.
// ------------------------------------------------------------------------------------------------------------------------

/// <summary>Permintaan POST /payments/{id}/tax-deductions/{deductionId}/correction.</summary>
public sealed class PaymentTaxCorrectionRequest
{
    /// <summary>RECALCULATE (baris PPh 21 sistem, dihitung ulang mesin) atau MANUAL (baris yang diketik petugas).</summary>
    public string Mode { get; set; } = string.Empty;

    /// <summary>DPP pengganti. Wajib untuk MANUAL; diabaikan untuk RECALCULATE.</summary>
    public decimal? TaxBaseAmount { get; set; }

    /// <summary>Tarif pengganti (persen). Wajib untuk MANUAL; diabaikan untuk RECALCULATE.</summary>
    public decimal? TaxRatePercent { get; set; }

    /// <summary>Nilai pengganti, hanya MANUAL. Kosong → DPP × tarif dibulatkan rupiah; diisi → wajib sama dengan hasil itu.</summary>
    public decimal? Amount { get; set; }

    /// <summary>Alasan koreksi, 10–500 karakter. Disimpan pada baris pembalik dan pengganti.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>RowVersion pembayaran yang terakhir dibaca layar.</summary>
    public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Hasil koreksi: detail pembayaran terbaru beserta id baris yang terlibat dan selisihnya.</summary>
public sealed class PaymentTaxCorrectionResponse
{
    /// <summary>Detail pembayaran: baris asli (isCorrected = true), pembalik, dan pengganti.</summary>
    public PaymentDetailResponse Payment { get; set; } = new();

    public Guid OriginalDeductionId { get; set; }
    public Guid ReversalDeductionId { get; set; }

    /// <summary>Null bila nilai pengganti nol (tidak ada baris pengganti).</summary>
    public Guid? ReplacementDeductionId { get; set; }

    /// <summary>Nilai asli − nilai pengganti. Positif = kelebihan potong; negatif = kekurangan potong.</summary>
    public decimal DifferenceAmount { get; set; }
}

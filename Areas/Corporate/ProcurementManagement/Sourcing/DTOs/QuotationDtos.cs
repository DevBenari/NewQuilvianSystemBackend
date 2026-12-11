using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.DTOs;

// =====================================================================================
// BE-PBJ-PS-010 — pencatatan penawaran (PBJ-PS-API 1.0 §Procurement Quotation: catat, ubah, batalkan, daftar, detail).
//
// Harga terbatas (PBJ-DEC-079): setiap field harga di bawah bertipe nullable dan berisi null bagi pengguna tanpa
// ProcurementPackage : ReadPrice. Semua angka uang termasuk PPN kecuali yang bernama BeforeTax (PBJ-DEC-084).
// Waktu terima tanpa zona waktu dibaca jam dinding WIB (NFR-005), sama dengan batas waktu RFQ.
// =====================================================================================

/// <summary>Harga satu baris paket sebelum pajak. Contoh: kursi roda Rp 2.500.000.</summary>
public sealed class QuotationLineRequest
{
    public Guid PackageItemId { get; set; }
    public decimal UnitPriceBeforeTax { get; set; }
}

/// <summary>
/// Catat penawaran (<c>POST /procurement-quotations</c>; PBJ-DEC-067). Contoh:
/// <c>{ "rfqId": "…", "supplierId": "…", "receivedAt": "2027-04-10T15:20:00+07:00", "taxPercent": 11,
/// "lines": [{ "packageItemId": "…", "unitPriceBeforeTax": 2500000 }] }</c>. <see cref="TaxPercent"/> kosong = bawaan
/// <c>MstSupplier</c> (kena pajak → tarifnya, selain itu 0).
/// </summary>
public sealed class RecordQuotationRequest
{
    public Guid RfqId { get; set; }
    public Guid SupplierId { get; set; }
    public DateTime? ReceivedAt { get; set; }
    public decimal? TaxPercent { get; set; }
    public List<QuotationLineRequest> Lines { get; set; } = new();
}

/// <summary>Ubah catatan penawaran sebelum ada evaluasi atau negosiasi; hanya pencatatnya. Baris yang tidak disebut dilepas.</summary>
public sealed class UpdateQuotationRequest
{
    public DateTime? ReceivedAt { get; set; }
    public decimal? TaxPercent { get; set; }
    public List<QuotationLineRequest> Lines { get; set; } = new();
    public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Batalkan catatan yang salah (<c>VOID</c>). Contoh alasan: "Salah vendor, seharusnya PT Alkes Maju."</summary>
public sealed class VoidQuotationRequest
{
    [MaxLength(500)] public string? Reason { get; set; }
    public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Saringan daftar penawaran: tepat satu dari <see cref="RfqId"/> atau <see cref="PackageId"/>.</summary>
public sealed class QuotationQuery
{
    public Guid? RfqId { get; set; }
    public Guid? PackageId { get; set; }

    /// <summary>Ikutkan catatan <c>VOID</c>; bawaan tidak.</summary>
    public bool IncludeVoid { get; set; }
}

/// <summary>
/// Satu penawaran pada daftar. <see cref="IsValid"/> = sah: <c>RECORDED</c>, tidak terlambat, lengkap, dan RFQ-nya tidak
/// <c>FAILED</c>/<c>CANCELLED</c>. Contoh: PT Sehat Medika, diterima 10-04-2027 15.20, sah, total Rp 41.625.000.
/// </summary>
public sealed class QuotationListItem
{
    public Guid Id { get; set; }
    public Guid RfqId { get; set; }
    public string? RfqNumber { get; set; }
    public string RfqStatus { get; set; } = string.Empty;
    public Guid PackageId { get; set; }
    public Guid SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public DateTimeOffset ReceivedAt { get; set; }
    public bool IsLate { get; set; }
    public bool IsComplete { get; set; }
    public bool IsValid { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public decimal TaxPercent { get; set; }
    public decimal? TotalBeforeTax { get; set; }
    public decimal? TaxAmount { get; set; }
    public decimal? TotalAmount { get; set; }
    public Guid RecordedByUserId { get; set; }
    public string? RecordedByName { get; set; }
    public DateTime CreateDateTime { get; set; }
}

/// <summary>Satu baris penawaran. Contoh: kursi roda 15 unit, Rp 2.500.000 + PPN 11% = Rp 2.775.000/unit, Rp 41.625.000.</summary>
public sealed class QuotationLineResponse
{
    public Guid Id { get; set; }
    public Guid PackageItemId { get; set; }
    public int LineNo { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string? MeasurementName { get; set; }
    public decimal? OfferedUnitPriceBeforeTax { get; set; }
    public decimal? CurrentUnitPriceBeforeTax { get; set; }
    public decimal? FinalUnitPrice { get; set; }
    public decimal? LineAmount { get; set; }
}

/// <summary>Ringkasan putaran negosiasi (dicatat lewat <c>BE-PBJ-PS-012</c>). Ringkasan bisa memuat harga, sehingga ikut ditutup.</summary>
public sealed class QuotationNegotiationResponse
{
    public Guid Id { get; set; }
    public int RoundNo { get; set; }
    public DateTimeOffset NegotiatedAt { get; set; }
    public string Participants { get; set; } = string.Empty;
    public string? Summary { get; set; }
    public Guid RecordedByUserId { get; set; }
    public string? RecordedByName { get; set; }

    /// <summary>Baris yang harganya dibahas pada putaran ini (BE-PBJ-PS-012).</summary>
    public List<QuotationNegotiationLineResponse> Lines { get; set; } = new();
}

/// <summary>Harga sebelum dan sesudah satu putaran negosiasi, sebelum pajak. Contoh: kursi roda 2.850.000 → 2.750.000.</summary>
public sealed class QuotationNegotiationLineResponse
{
    public Guid QuotationLineId { get; set; }
    public Guid PackageItemId { get; set; }
    public decimal? PreviousUnitPriceBeforeTax { get; set; }
    public decimal? NewUnitPriceBeforeTax { get; set; }
}

// =====================================================================================
// BE-PBJ-PS-012 — negosiasi per putaran dan perbandingan harga (PBJ-ASM-005, PBJ-DEC-073, 076, 085).
// =====================================================================================

/// <summary>Harga baru sebelum pajak untuk satu baris penawaran; tidak boleh naik (422 <c>PBJ-VAL-137</c>).</summary>
public sealed class NegotiationLineRequest
{
    public Guid QuotationLineId { get; set; }
    public decimal NewUnitPriceBeforeTax { get; set; }
}

/// <summary>
/// Catat satu putaran negosiasi (<c>POST /procurement-quotations/{id}/negotiations</c>; PBJ-ASM-005). Contoh:
/// <c>{ "negotiatedAt": "2027-04-12T10:00:00+07:00", "participants": "Andi (Pengadaan), Budi (PT Sehat Medika)",
/// "summary": "Vendor bersedia turun karena volume 15 unit.", "lines": [{ "quotationLineId": "…",
/// "newUnitPriceBeforeTax": 2750000 }], "expectedRowVersion": "…" }</c>. Baris yang tidak disebut tetap pada harga terkininya.
/// </summary>
public sealed class RecordNegotiationRequest
{
    public DateTime? NegotiatedAt { get; set; }
    [MaxLength(500)] public string? Participants { get; set; }
    [MaxLength(2000)] public string? Summary { get; set; }
    public List<NegotiationLineRequest> Lines { get; set; } = new();
    public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Simpulan satu evaluator atas satu penawaran (tanpa harga).</summary>
public sealed class EvaluatorConclusionResponse
{
    public Guid EvaluatorUserId { get; set; }
    public string? EvaluatorName { get; set; }

    /// <summary><c>PASS</c>, <c>FAIL</c>, atau <c>INCOMPLETE</c>.</summary>
    public string Conclusion { get; set; } = string.Empty;
}

/// <summary>Kelayakan vendor terkini untuk semua kategori paket (PBJ-DEC-076); dibaca dari manajemen-vendor.</summary>
public sealed class ComparisonEligibilityResponse
{
    public bool IsEligible { get; set; }
    public bool IsRestricted { get; set; }
    public List<string> Reasons { get; set; } = new();
    public List<string> Warnings { get; set; } = new();
}

/// <summary>
/// Satu penawaran pada tabel perbandingan. <see cref="IsRankable"/> = sah, <i>Lulus</i>, dan vendornya layak; hanya baris ini
/// yang diberi peringkat (PBJ-DEC-085). Contoh: PT Sehat Medika, sah, Lulus, layak, total Rp 41.250.000, peringkat 1, terendah.
/// </summary>
public sealed class QuotationComparisonRow
{
    public Guid QuotationId { get; set; }
    public Guid RfqId { get; set; }
    public string? RfqNumber { get; set; }
    public Guid SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public DateTimeOffset ReceivedAt { get; set; }
    public bool IsLate { get; set; }
    public bool IsComplete { get; set; }
    public bool IsValid { get; set; }

    /// <summary><c>PASS</c>, <c>FAIL</c>, <c>INCOMPLETE</c>, atau <c>NOT_REQUIRED</c> (metode tanpa evaluasi teknis).</summary>
    public string EvaluationStatus { get; set; } = string.Empty;
    public bool IsPassed { get; set; }
    public List<EvaluatorConclusionResponse> Evaluators { get; set; } = new();
    public ComparisonEligibilityResponse Eligibility { get; set; } = new();
    public bool IsRankable { get; set; }
    public int NegotiationRounds { get; set; }
    public decimal TaxPercent { get; set; }
    public decimal? TotalBeforeTax { get; set; }
    public decimal? TaxAmount { get; set; }
    public decimal? TotalAmount { get; set; }

    /// <summary>Total akhir di atas HPS yang disetujui (PBJ-DEC-073).</summary>
    public bool? IsOverHps { get; set; }
    public int? Rank { get; set; }
    public bool? IsLowest { get; set; }
}

/// <summary>
/// Perbandingan penawaran satu paket (<c>GET /procurement-quotations/comparison?packageId=</c>; PBJ-DEC-085). Harga, HPS,
/// peringkat, dan tanda terendah/melebihi HPS <c>null</c> tanpa <c>ProcurementPackage : ReadPrice</c>.
/// </summary>
public sealed class QuotationComparisonResponse
{
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string PackageStatus { get; set; } = string.Empty;
    public string PackageStatusLabel { get; set; } = string.Empty;
    public string? MethodName { get; set; }
    public bool MethodRequiresTechnicalEvaluation { get; set; }
    public int? MethodMinimumQuotationCount { get; set; }
    public decimal? ApprovedHpsTotal { get; set; }

    /// <summary>Penawaran sah (tepat waktu, lengkap, RFQ berlaku) dibanding minimum metode (PBJ-DEC-075).</summary>
    public int ValidCount { get; set; }
    public bool MeetsMinimum { get; set; }
    public int RankableCount { get; set; }
    public bool CanViewPrice { get; set; }
    public List<QuotationComparisonRow> Rows { get; set; } = new();
}

public sealed class QuotationResponse
{
    public Guid Id { get; set; }
    public Guid RfqId { get; set; }
    public string? RfqNumber { get; set; }
    public string RfqStatus { get; set; } = string.Empty;
    public DateTimeOffset RfqDeadline { get; set; }
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public Guid SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public DateTimeOffset ReceivedAt { get; set; }
    public bool IsLate { get; set; }
    public bool IsComplete { get; set; }
    public bool IsValid { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public string? VoidReason { get; set; }
    public decimal TaxPercent { get; set; }
    public decimal? TotalBeforeTax { get; set; }
    public decimal? TaxAmount { get; set; }
    public decimal? TotalAmount { get; set; }
    public Guid RecordedByUserId { get; set; }
    public string? RecordedByName { get; set; }

    /// <summary>Sudah ada hasil evaluasi teknis atau negosiasi; catatan tidak dapat diubah lagi.</summary>
    public bool IsLocked { get; set; }
    public bool CanViewPrice { get; set; }
    public Guid RowVersion { get; set; }
    public List<QuotationLineResponse> Lines { get; set; } = new();
    public List<QuotationNegotiationResponse> Negotiations { get; set; } = new();
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }
}

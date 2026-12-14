using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.DTOs;

// =====================================================================================
// BE-PBJ-PS-011 — evaluasi teknis (PBJ-PS-API 1.0 §Technical Evaluation; PBJ-DEC-074, 079).
//
// Seluruh DTO di berkas ini SENGAJA tidak punya satu pun field harga, HPS, PPN, total, atau peringkat (PBJ-AC-029): evaluator
// menilai teknis tanpa terpengaruh harga. Jangan menambahkan field harga ke sini; perbandingan harga milik
// /procurement-quotations/comparison (BE-PBJ-PS-012).
// =====================================================================================

/// <summary>Saringan daftar paket yang menugaskan pengguna login. Contoh: status <c>EVALUATION</c>, cari "kursi".</summary>
public sealed class TechnicalEvaluationQuery
{
    /// <summary>Cari di nomor dan judul paket.</summary>
    public string? Search { get; set; }
    public string? Status { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>
/// Satu paket pada daftar evaluasi saya. Contoh: PKT-000012 "Kursi Roda 2027", Evaluasi, 3 penawaran, 24 dari 36 butir
/// sudah saya nilai.
/// </summary>
public sealed class EvaluationPackageListItem
{
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public string? MethodName { get; set; }
    public bool MethodRequiresTechnicalEvaluation { get; set; }
    public int ItemCount { get; set; }
    public int QuotationCount { get; set; }

    /// <summary>Butir (baris penawaran × kriteria) yang dapat saya nilai, dan yang sudah saya nilai.</summary>
    public int AssessableCount { get; set; }
    public int EvaluatedCount { get; set; }
    public bool CanEvaluate { get; set; }
    public DateTime AssignedAt { get; set; }
}

public sealed class EvaluationCriterionResponse
{
    public Guid Id { get; set; }
    public int CriterionNo { get; set; }
    public string CriterionText { get; set; } = string.Empty;
}

/// <summary>Barang paket beserta spesifikasi dan kriteria teknisnya. Contoh: kursi roda 15 unit, "rangka baja, beban 120 kg".</summary>
public sealed class EvaluationItemResponse
{
    public Guid PackageItemId { get; set; }
    public int LineNo { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string? Specification { get; set; }
    public decimal Quantity { get; set; }
    public string? MeasurementName { get; set; }
    public List<EvaluationCriterionResponse> Criteria { get; set; } = new();
}

/// <summary>Hasil saya untuk satu kriteria pada satu baris penawaran.</summary>
public sealed class EvaluationResultResponse
{
    public Guid CriterionId { get; set; }
    public string Result { get; set; } = string.Empty;
    public string? Reason { get; set; }
    public DateTimeOffset EvaluatedAt { get; set; }
}

public sealed class EvaluationQuotationLineResponse
{
    public Guid QuotationLineId { get; set; }
    public Guid PackageItemId { get; set; }
    public List<EvaluationResultResponse> MyResults { get; set; } = new();
}

/// <summary>
/// Satu penawaran untuk dinilai, tanpa harga. <see cref="RecordedByMe"/> = saya pencatatnya, sehingga tidak boleh menilai
/// (PBJ-DEC-074, 403 <c>PBJ-VAL-135</c>). <see cref="MyConclusion"/>: <c>PASS</c> bila semua butir saya Lulus,
/// <c>FAIL</c> bila ada yang Tidak lulus, <c>INCOMPLETE</c> bila belum semua dinilai.
/// </summary>
public sealed class EvaluationQuotationResponse
{
    public Guid QuotationId { get; set; }
    public Guid RfqId { get; set; }
    public string? RfqNumber { get; set; }
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public DateTimeOffset ReceivedAt { get; set; }
    public bool IsLate { get; set; }
    public bool IsComplete { get; set; }
    public bool IsValid { get; set; }
    public bool RecordedByMe { get; set; }
    public bool CanEvaluate { get; set; }
    public string MyConclusion { get; set; } = string.Empty;
    public List<EvaluationQuotationLineResponse> Lines { get; set; } = new();
}

/// <summary>
/// Data teknis paket untuk evaluator (<c>GET /technical-evaluations/{packageId}</c>). Lampiran penawaran dibuka lewat
/// <c>/attachments?documentType=PBJ_RFQ&amp;documentId={rfqId}</c>; lampiran jenis harga tidak terdaftar bagi evaluator.
/// </summary>
public sealed class EvaluationPackageResponse
{
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public string? MethodName { get; set; }
    public bool MethodRequiresTechnicalEvaluation { get; set; }

    /// <summary>Penilaian dapat diisi: paket <c>EVALUATION</c> dan saya evaluator aktif.</summary>
    public bool CanEvaluate { get; set; }
    public List<EvaluationItemResponse> Items { get; set; } = new();
    public List<EvaluationQuotationResponse> Quotations { get; set; } = new();
}

/// <summary>
/// Satu penilaian: baris penawaran × kriteria. <c>result</c> = <c>PASS</c> atau <c>FAIL</c>; alasan wajib untuk <c>FAIL</c>
/// (422 <c>PBJ-VAL-136</c>). Contoh: <c>{ "quotationLineId": "…", "criterionId": "…", "result": "FAIL", "reason": "Brosur
/// menyebut beban maksimum 100 kg." }</c>.
/// </summary>
public sealed class EvaluationResultRequest
{
    public Guid QuotationLineId { get; set; }
    public Guid CriterionId { get; set; }
    public string? Result { get; set; }
    [MaxLength(500)] public string? Reason { get; set; }
}

/// <summary>Isi atau perbarui sebagian atau seluruh penilaian saya atas satu penawaran.</summary>
public sealed class SubmitEvaluationResultRequest
{
    public List<EvaluationResultRequest> Results { get; set; } = new();
}

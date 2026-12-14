using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;

// =====================================================================================
// DTO ketidaksesuaian (NCR) susulan dan penutupan (BE-PBJ-KP-009; PBJ-KP-API 1.0 §Procurement Non Conformance; PBJ-DEC-044,
// 120, 134, 138). NCR tidak memuat nilai uang, sehingga tidak ada field yang ditutup izin harga. NCR awal yang dicatat bersama
// pemeriksaan memakai InspectionNonConformanceRequest (BE-PBJ-KP-008).
// =====================================================================================

/// <summary>
/// Saringan menu 9 Ketidaksesuaian (<c>GET /procurement-nonconformances</c>; PBJ-FE-004). Periode = tanggal NCR dicatat.
/// Contoh: NCR kritis yang masih terbuka bulan ini → <c>severity=CRITICAL&amp;status=OPEN&amp;customPeriod=THIS_MONTH</c>.
/// </summary>
public sealed class NonConformanceQuery
{
    /// <summary>
    /// Cari di nomor NCR, nomor pemeriksaan, nomor GR, nomor kontrak, nomor PO, judul atau nomor paket, nama vendor, nama barang,
    /// dan uraian.
    /// </summary>
    public string? Search { get; set; }
    /// <summary><c>CRITICAL</c> atau <c>MINOR</c>.</summary>
    public string? Severity { get; set; }
    /// <summary><c>RETURN_REPLACE</c>, <c>REPAIR</c>, atau <c>ACCEPT_WITH_NOTE</c>.</summary>
    public string? FollowUpType { get; set; }
    /// <summary><c>OPEN</c> atau <c>CLOSED</c>.</summary>
    public string? Status { get; set; }
    public Guid? ContractId { get; set; }
    public Guid? InspectionId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>
/// NCR susulan dari pemeriksaan berlaku (<c>POST /procurement-nonconformances</c>). Contoh: seminggu sesudah PMR-000007 diterima,
/// satu kursi roda ternyata remnya blong → Kritis, 1 unit, "Rem tidak mengunci", tindak lanjut <c>REPAIR</c>.
/// </summary>
public sealed class CreateNonConformanceRequest
{
    /// <summary>Pemeriksaan asal; harus <c>RECORDED</c> (409 <c>PBJ-VAL-160</c>).</summary>
    [Required] public Guid? InspectionId { get; set; }
    /// <summary>Barang yang bermasalah: pada pemeriksaan barang harus salah satu barang yang diperiksa; kosong untuk jasa.</summary>
    public Guid? ContractItemId { get; set; }
    /// <summary><c>CRITICAL</c> atau <c>MINOR</c>.</summary>
    [Required] [MaxLength(20)] public string? Severity { get; set; }
    [Required] [MaxLength(1000)] public string? Description { get; set; }
    [Range(typeof(decimal), "0.001", "999999999999999", ErrorMessage = "Kuantitas NCR harus lebih dari 0.")]
    public decimal? Quantity { get; set; }
    /// <summary><c>RETURN_REPLACE</c>, <c>REPAIR</c>, atau <c>ACCEPT_WITH_NOTE</c>.</summary>
    [Required] [MaxLength(30)] public string? FollowUpType { get; set; }
}

/// <summary>
/// Tutup NCR setelah tindak lanjut terverifikasi (<c>POST /procurement-nonconformances/{id}/close</c>; PBJ-DEC-120). Catatan
/// sengaja tidak <c>[Required]</c>: catatan kosong dijawab 422 <c>PBJ-VAL-179</c>, bukan 400. Contoh: "2 unit pengganti sudah
/// diperiksa dan diterima pada PMR-000009".
/// </summary>
public sealed class CloseNonConformanceRequest
{
    [MaxLength(1000)] public string? ClosingNote { get; set; }
    [Required] public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Opsi saringan menu Ketidaksesuaian dan isian NCR susulan.</summary>
public sealed class NcrFilterMetadataResponse
{
    public List<ProcurementPeriodOptionResponse> CustomPeriods { get; set; } = ProcurementPeriodOptionResponse.Defaults();
    public NonConformanceQuery DefaultFilter { get; set; } = new();
    public List<ContractOptionValue> SeverityOptions { get; set; } = new();
    public List<ContractOptionValue> FollowUpTypeOptions { get; set; } = new();
    public List<ContractOptionValue> StatusOptions { get; set; } = new();
    public List<int> PageSizeOptions { get; set; } = [10, 25, 50, 100];
    public string DateFormat { get; set; } = "yyyy-MM-dd";
    public string ResetButtonLabel { get; set; } = "Atur ulang";
}

/// <summary>Baris daftar NCR. Contoh: NCR-000003, PMR-000007, SPK-000004, kursi roda, Kritis, 2 unit, Retur dan ganti, Terbuka.</summary>
public sealed class NcrListItem
{
    public Guid Id { get; set; }
    public string NcrNumber { get; set; } = string.Empty;
    public Guid ContractId { get; set; }
    public string? ContractNumber { get; set; }
    public string ContractType { get; set; } = string.Empty;
    public string ContractTypeLabel { get; set; } = string.Empty;
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public Guid InspectionId { get; set; }
    public string InspectionNumber { get; set; } = string.Empty;
    public string InspectionType { get; set; } = string.Empty;
    public string InspectionTypeLabel { get; set; } = string.Empty;
    public string? GoodsReceiptNumber { get; set; }
    public DateOnly InspectedAt { get; set; }
    public Guid? ContractItemId { get; set; }
    public string? ItemName { get; set; }
    public string Severity { get; set; } = string.Empty;
    public string SeverityLabel { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? Quantity { get; set; }
    public string FollowUpType { get; set; } = string.Empty;
    public string FollowUpTypeLabel { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public DateTimeOffset? ClosedAt { get; set; }
    public DateTime CreateDateTime { get; set; }
}

/// <summary>Detail NCR beserta pemeriksaan dan kontrak asalnya, catatan penutupan, dan versi data untuk aksi tutup.</summary>
public sealed class NcrResponse
{
    public Guid Id { get; set; }
    public string NcrNumber { get; set; } = string.Empty;
    public Guid ContractId { get; set; }
    public string? ContractNumber { get; set; }
    public string ContractType { get; set; } = string.Empty;
    public string ContractTypeLabel { get; set; } = string.Empty;
    public string ContractStatus { get; set; } = string.Empty;
    public string ContractStatusLabel { get; set; } = string.Empty;
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public Guid InspectionId { get; set; }
    public string InspectionNumber { get; set; } = string.Empty;
    public string InspectionType { get; set; } = string.Empty;
    public string InspectionTypeLabel { get; set; } = string.Empty;
    public string InspectionStatus { get; set; } = string.Empty;
    public string InspectionStatusLabel { get; set; } = string.Empty;
    public string? GoodsReceiptNumber { get; set; }
    public DateOnly InspectedAt { get; set; }
    public int? StageNo { get; set; }
    public Guid? ContractItemId { get; set; }
    public string? ItemName { get; set; }
    public string? MeasurementName { get; set; }
    public string Severity { get; set; } = string.Empty;
    public string SeverityLabel { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal? Quantity { get; set; }
    public string FollowUpType { get; set; } = string.Empty;
    public string FollowUpTypeLabel { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public string? ClosingNote { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
    public Guid? ClosedByUserId { get; set; }
    public string? ClosedByName { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string? CreatedByName { get; set; }
    public Guid RowVersion { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }
}

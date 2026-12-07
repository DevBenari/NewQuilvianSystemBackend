using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;

// =====================================================================================
// DTO pemeriksaan, BAST, NCR awal, dan tampilan baca PO/GR (BE-PBJ-KP-008; PBJ-KP-API 1.0 §Procurement Inspection,
// §Procurement BAST, purchasing-references; PBJ-DEC-113, 122, 125, 129, 134, 135). Pemeriksaan tidak memuat nilai uang, sehingga
// tidak ada field yang ditutup izin harga.
// =====================================================================================

/// <summary>Hasil pemeriksaan satu barang kontrak: dikirim = diterima + ditolak.</summary>
public sealed class InspectionItemRequest
{
    [Required] public Guid? ContractItemId { get; set; }
    [Required] [Range(typeof(decimal), "0.001", "999999999999999", ErrorMessage = "Kuantitas dikirim harus lebih dari 0.")]
    public decimal? ReceivedQuantity { get; set; }
    [Required] [Range(typeof(decimal), "0", "999999999999999", ErrorMessage = "Kuantitas diterima tidak boleh negatif.")]
    public decimal? AcceptedQuantity { get; set; }
    [Required] [Range(typeof(decimal), "0", "999999999999999", ErrorMessage = "Kuantitas ditolak tidak boleh negatif.")]
    public decimal? RejectedQuantity { get; set; }
}

/// <summary>
/// Data BAST; dipakai hanya bila ada barang/pekerjaan yang diterima (PBJ-DEC-134). Penerima berasal dari salah satu unit kontrak
/// (PBJ-DEC-122). Contoh: 10 Mei 2027, penerima "Ns. Sari" dari IGD, petugas Pengadaan "Andi".
/// </summary>
public sealed class InspectionBastRequest
{
    [Required] public DateOnly? BastDate { get; set; }
    [Required] [MaxLength(150)] public string? ReceiverName { get; set; }
    [Required] public Guid? ReceiverDepartmentId { get; set; }
    [Required] [MaxLength(150)] public string? ProcurementOfficerName { get; set; }
}

/// <summary>
/// NCR awal yang dicatat bersama pemeriksaan (PBJ-DEC-120, 134). Contoh: kursi roda, Kritis, 2 unit, "Rangka bengkok",
/// tindak lanjut <c>RETURN_REPLACE</c>.
/// </summary>
public sealed class InspectionNonConformanceRequest
{
    /// <summary>Barang yang bermasalah (pemeriksaan barang); kosong untuk jasa.</summary>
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
/// Catat pemeriksaan + BAST (bila ada yang diterima) + NCR awal dalam satu simpan (<c>POST /procurement-inspections</c>).
/// Barang: nomor GR BLM wajib dan unik per paket, barang dan kuantitas wajib. Jasa: tahap dan hasil wajib, tanpa GR dan tanpa
/// barang. Contoh barang: GR-2027-0877, kursi roda dikirim 10, diterima 8, ditolak 2 + NCR kritis.
/// </summary>
public sealed class RecordInspectionRequest
{
    [Required] public Guid? ContractId { get; set; }
    /// <summary>Tahap yang diperiksa; wajib untuk jasa, opsional untuk barang.</summary>
    public Guid? StageId { get; set; }
    /// <summary>Opsional; bila diisi harus sama dengan jenis kontrak (<c>GOODS</c>/<c>SERVICE</c>).</summary>
    [MaxLength(20)] public string? InspectionType { get; set; }
    [MaxLength(50)] public string? GoodsReceiptNumber { get; set; }
    /// <summary>Jasa: <c>ACCEPTED</c>, <c>ACCEPTED_WITH_NOTES</c>, atau <c>REJECTED</c>.</summary>
    [MaxLength(30)] public string? ServiceResult { get; set; }
    [Required] public DateOnly? InspectedAt { get; set; }
    [MaxLength(1000)] public string? Notes { get; set; }
    public List<InspectionItemRequest> Items { get; set; } = new();
    public InspectionBastRequest? Bast { get; set; }
    public List<InspectionNonConformanceRequest> NonConformances { get; set; } = new();
}

/// <summary>
/// Batalkan pemeriksaan beserta BAST-nya (PBJ-DEC-134). Alasan wajib (<c>PBJ-VAL-177</c>); NCR pemeriksaan itu harus sudah
/// ditutup (<c>PBJ-VAL-178</c>). Contoh: "Salah hitung, yang diterima 7 bukan 8".
/// </summary>
public sealed class CancelInspectionRequest
{
    [Required] public Guid ExpectedRowVersion { get; set; }
    [MaxLength(500)] public string? Reason { get; set; }
}

/// <summary>
/// Saringan Pemeriksaan Barang/Jasa dan Serah Terima Pengerjaan (<c>GET /procurement-inspections</c>; PBJ-FE-004). Periode =
/// tanggal pemeriksaan. Contoh: menu Serah Terima Pengerjaan memanggil <c>inspectionType=SERVICE</c>.
/// </summary>
public sealed class InspectionQuery
{
    /// <summary>Cari di nomor pemeriksaan, nomor GR, nomor kontrak, nomor PO, judul atau nomor paket, dan nama vendor.</summary>
    public string? Search { get; set; }
    /// <summary><c>GOODS</c> atau <c>SERVICE</c>.</summary>
    public string? InspectionType { get; set; }
    /// <summary><c>RECORDED</c> atau <c>CANCELLED</c>.</summary>
    public string? Status { get; set; }
    public Guid? ContractId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>Saringan daftar BAST (<c>GET /procurement-basts</c>, menu 9). Periode = tanggal BAST.</summary>
public sealed class BastQuery
{
    /// <summary>Cari di nomor BAST, nomor pemeriksaan, nomor GR, nomor kontrak, judul atau nomor paket, nama vendor, dan penerima.</summary>
    public string? Search { get; set; }
    /// <summary><c>RECORDED</c> atau <c>CANCELLED</c>.</summary>
    public string? Status { get; set; }
    public Guid? ContractId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>
/// Tampilan baca Purchase Order (menu 7, <c>kind=PO</c>: nomor PO paket berkontrak) dan Serah Terima Barang (menu 9,
/// <c>kind=GR</c>: nomor GR pemeriksaan berlaku) — PBJ-DEC-125. Periode PO = tanggal kontrak dibuat; periode GR = tanggal
/// pemeriksaan.
/// </summary>
public sealed class PurchasingReferenceQuery
{
    /// <summary><c>PO</c> (bawaan) atau <c>GR</c>.</summary>
    [MaxLength(5)] public string Kind { get; set; } = "PO";
    /// <summary>Cari di nomor PO/GR, nomor kontrak, nomor pemeriksaan, judul atau nomor paket, dan nama vendor.</summary>
    public string? Search { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

public sealed class InspectionFilterMetadataResponse
{
    public List<ProcurementPeriodOptionResponse> CustomPeriods { get; set; } = ProcurementPeriodOptionResponse.Defaults();
    public InspectionQuery DefaultFilter { get; set; } = new();
    public List<ContractOptionValue> InspectionTypeOptions { get; set; } = new();
    public List<ContractOptionValue> StatusOptions { get; set; } = new();
    public List<ContractOptionValue> ServiceResultOptions { get; set; } = new();
    public List<ContractOptionValue> SeverityOptions { get; set; } = new();
    public List<ContractOptionValue> FollowUpTypeOptions { get; set; } = new();
    public List<int> PageSizeOptions { get; set; } = [10, 25, 50, 100];
    public string DateFormat { get; set; } = "yyyy-MM-dd";
    public string ResetButtonLabel { get; set; } = "Atur ulang";
}

/// <summary>Baris daftar pemeriksaan. Contoh: PMR-000007, SPK-000004 tahap 1, GR-2027-0877, dikirim 10, diterima 8, ditolak 2.</summary>
public sealed class InspectionListItem
{
    public Guid Id { get; set; }
    public string InspectionNumber { get; set; } = string.Empty;
    public Guid ContractId { get; set; }
    public string? ContractNumber { get; set; }
    public string ContractType { get; set; } = string.Empty;
    public string ContractTypeLabel { get; set; } = string.Empty;
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public Guid? StageId { get; set; }
    public int? StageNo { get; set; }
    public string InspectionType { get; set; } = string.Empty;
    public string InspectionTypeLabel { get; set; } = string.Empty;
    public string? GoodsReceiptNumber { get; set; }
    public string? ServiceResult { get; set; }
    public string? ServiceResultLabel { get; set; }
    public DateOnly InspectedAt { get; set; }
    public Guid InspectorUserId { get; set; }
    public string? InspectorName { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal AcceptedQuantity { get; set; }
    public decimal RejectedQuantity { get; set; }
    public string? BastNumber { get; set; }
    public int NonConformanceCount { get; set; }
    public int OpenNonConformanceCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public DateTime CreateDateTime { get; set; }
}

public sealed class InspectionItemResponse
{
    public Guid Id { get; set; }
    public Guid ContractItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string? MeasurementName { get; set; }
    /// <summary>Kuantitas kontrak yang berlaku.</summary>
    public decimal ContractQuantity { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal AcceptedQuantity { get; set; }
    public decimal RejectedQuantity { get; set; }
}

/// <summary>BAST pada detail pemeriksaan atau kontrak. Contoh: BAST-000004, urutan 1, 10 Mei 2027, penerima Ns. Sari (IGD).</summary>
public sealed class BastSummaryResponse
{
    public Guid Id { get; set; }
    public Guid InspectionId { get; set; }
    public string BastNumber { get; set; } = string.Empty;
    public int BastSequence { get; set; }
    public DateOnly BastDate { get; set; }
    public string ReceiverName { get; set; } = string.Empty;
    public Guid ReceiverDepartmentId { get; set; }
    public string? ReceiverDepartmentName { get; set; }
    public string ProcurementOfficerName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
}

/// <summary>NCR pada detail pemeriksaan atau kontrak. Contoh: NCR-000003, kursi roda, Kritis, 2 unit, Retur/ganti, Terbuka.</summary>
public sealed class NonConformanceSummaryResponse
{
    public Guid Id { get; set; }
    public string NcrNumber { get; set; } = string.Empty;
    public Guid InspectionId { get; set; }
    public string? InspectionNumber { get; set; }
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

/// <summary>Detail pemeriksaan beserta barangnya, BAST (bila ada yang diterima), dan NCR.</summary>
public sealed class InspectionResponse
{
    public Guid Id { get; set; }
    public string InspectionNumber { get; set; } = string.Empty;
    public Guid ContractId { get; set; }
    public string? ContractNumber { get; set; }
    public string ContractType { get; set; } = string.Empty;
    public string ContractTypeLabel { get; set; } = string.Empty;
    public string ContractStatus { get; set; } = string.Empty;
    public string ContractStatusLabel { get; set; } = string.Empty;
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public Guid? StageId { get; set; }
    public int? StageNo { get; set; }
    public string? StageDescription { get; set; }
    public DateOnly? StagePromisedDate { get; set; }
    public string InspectionType { get; set; } = string.Empty;
    public string InspectionTypeLabel { get; set; } = string.Empty;
    public string? GoodsReceiptNumber { get; set; }
    public string? ServiceResult { get; set; }
    public string? ServiceResultLabel { get; set; }
    public DateOnly InspectedAt { get; set; }
    public Guid InspectorUserId { get; set; }
    public string? InspectorName { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public string? CancelReason { get; set; }
    public List<InspectionItemResponse> Items { get; set; } = new();
    public BastSummaryResponse? Bast { get; set; }
    public List<NonConformanceSummaryResponse> NonConformances { get; set; } = new();
    public Guid RowVersion { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }
}

/// <summary>Baris daftar BAST (menu 9). Contoh: BAST-000004, urutan 1, SPK-000004, PMR-000007, GR-2027-0877, 8 unit diterima.</summary>
public sealed class BastListItem
{
    public Guid Id { get; set; }
    public string BastNumber { get; set; } = string.Empty;
    public int BastSequence { get; set; }
    public DateOnly BastDate { get; set; }
    public Guid ContractId { get; set; }
    public string? ContractNumber { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public Guid InspectionId { get; set; }
    public string InspectionNumber { get; set; } = string.Empty;
    public string InspectionType { get; set; } = string.Empty;
    public string InspectionTypeLabel { get; set; } = string.Empty;
    public string? GoodsReceiptNumber { get; set; }
    public int? StageNo { get; set; }
    public decimal AcceptedQuantity { get; set; }
    public string ReceiverName { get; set; } = string.Empty;
    public string? ReceiverDepartmentName { get; set; }
    public string ProcurementOfficerName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
}

public sealed class BastItemResponse
{
    public Guid ContractItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string? MeasurementName { get; set; }
    public decimal AcceptedQuantity { get; set; }
}

/// <summary>Detail BAST: kepala, barang dan kuantitas diterima (barang) atau tahap pekerjaan (jasa), dan para pihak.</summary>
public sealed class BastResponse
{
    public Guid Id { get; set; }
    public string BastNumber { get; set; } = string.Empty;
    public int BastSequence { get; set; }
    public DateOnly BastDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public Guid ContractId { get; set; }
    public string? ContractNumber { get; set; }
    public string ContractType { get; set; } = string.Empty;
    public string ContractTypeLabel { get; set; } = string.Empty;
    public string? DocumentNumber { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public string? VendorSignatoryName { get; set; }
    public string? VendorSignatoryPosition { get; set; }
    public Guid InspectionId { get; set; }
    public string InspectionNumber { get; set; } = string.Empty;
    public string InspectionType { get; set; } = string.Empty;
    public string InspectionTypeLabel { get; set; } = string.Empty;
    public string? GoodsReceiptNumber { get; set; }
    public string? ServiceResult { get; set; }
    public string? ServiceResultLabel { get; set; }
    public DateOnly InspectedAt { get; set; }
    public string? InspectorName { get; set; }
    public int? StageNo { get; set; }
    public string? StageDescription { get; set; }
    public string ReceiverName { get; set; } = string.Empty;
    public Guid ReceiverDepartmentId { get; set; }
    public string? ReceiverDepartmentName { get; set; }
    public string ProcurementOfficerName { get; set; } = string.Empty;
    public List<BastItemResponse> Items { get; set; } = new();
}

/// <summary>
/// Baris tampilan baca PO/GR (PBJ-DEC-125). <c>PO</c>: satu baris per kontrak hidup beserta nomor PO paketnya. <c>GR</c>: satu
/// baris per pemeriksaan barang berlaku beserta nomor GR-nya. Contoh GR: GR-2027-0877, PMR-000007, BAST-000004, SPK-000004.
/// </summary>
public sealed class PurchasingReferenceItem
{
    public string Kind { get; set; } = string.Empty;
    /// <summary>Nomor PO (<c>PO</c>) atau nomor GR (<c>GR</c>).</summary>
    public string ReferenceNumber { get; set; } = string.Empty;
    public DateOnly? ReferenceDate { get; set; }
    public Guid ContractId { get; set; }
    public string? ContractNumber { get; set; }
    public string ContractType { get; set; } = string.Empty;
    public string ContractTypeLabel { get; set; } = string.Empty;
    public string ContractStatus { get; set; } = string.Empty;
    public string ContractStatusLabel { get; set; } = string.Empty;
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public Guid? InspectionId { get; set; }
    public string? InspectionNumber { get; set; }
    public string? BastNumber { get; set; }
    public decimal? AcceptedQuantity { get; set; }
}

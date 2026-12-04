using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;

// =====================================================================================
// DTO kontrak bagian baca dan draf (BE-PBJ-KP-004; PBJ-KP-API 1.0 §Procurement Contract; arsitektur backend bagian 4.4).
// Nilai uang bertipe nullable: null bagi pengguna tanpa ProcurementContract : ReadPrice (PBJ-DEC-131), dan respons detail
// memuat canViewPrice. Tahap, termin, dan barang ikut ditutup, sehingga nilai tidak bocor lewat DTO bersarang.
// =====================================================================================

/// <summary>
/// Saringan daftar kontrak (<c>GET /procurement-contracts</c>; PBJ-FE-004). Contoh: menu SPK memanggil
/// <c>contractType=SPK</c>; layar paket memanggil <c>packageId=…</c> untuk status pelaksanaan paket.
/// </summary>
public sealed class ContractQuery
{
    /// <summary>Cari di nomor kontrak, nomor dokumen fisik, nomor PO, judul atau nomor paket, dan nama vendor.</summary>
    public string? Search { get; set; }
    public string? Status { get; set; }
    /// <summary><c>SPK</c> atau <c>CONTRACT</c>.</summary>
    public string? ContractType { get; set; }
    public Guid? PackageId { get; set; }
    public int? FiscalYear { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    public string SortBy { get; set; } = "createdAt";
    public string SortDirection { get; set; } = "desc";
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>Cari dan halaman untuk "paket siap kontrak" (<c>GET /procurement-contracts/orderable-packages</c>).</summary>
public sealed class OrderablePackageQuery
{
    /// <summary>Cari di nomor dan judul paket.</summary>
    public string? Search { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

public sealed class ContractOptionValue
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public sealed class ContractFilterMetadataResponse
{
    public List<ProcurementPeriodOptionResponse> CustomPeriods { get; set; } = ProcurementPeriodOptionResponse.Defaults();
    public ContractQuery DefaultFilter { get; set; } = new();
    public List<ContractOptionValue> StatusOptions { get; set; } = new();
    public List<ContractOptionValue> ContractTypeOptions { get; set; } = new();
    public List<int> FiscalYearOptions { get; set; } = new();
    public List<ContractOptionValue> SortOptions { get; set; } = new();
    public List<string> SortDirections { get; set; } = ["asc", "desc"];
    public List<int> PageSizeOptions { get; set; } = [10, 25, 50, 100];
    public string DateFormat { get; set; } = "yyyy-MM-dd";
    public string ResetButtonLabel { get; set; } = "Atur ulang";
}

public sealed class ContractStatusCount
{
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public int Count { get; set; }
}

/// <summary>Jumlah kontrak per status dalam cakupan unit pengguna.</summary>
public sealed class ContractSummaryResponse
{
    public int Total { get; set; }
    public List<ContractStatusCount> ByStatus { get; set; } = new();
}

/// <summary>
/// Satu baris daftar kontrak. Contoh: SPK, belum bernomor, PKT-000014 "Kursi Roda 2027", PT Sehat Medika, PO-BLM-2027-0091,
/// <c>DRAFT</c>, nilai Rp 41.250.000 (atau null tanpa izin harga).
/// </summary>
public sealed class ContractListItem
{
    public Guid Id { get; set; }
    public string? ContractNumber { get; set; }
    public string ContractType { get; set; } = string.Empty;
    public string ContractTypeLabel { get; set; } = string.Empty;
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public string? DocumentNumber { get; set; }
    public DateOnly? SignedDate { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    /// <summary>Nilai berlaku; null tanpa <c>ProcurementContract : ReadPrice</c>.</summary>
    public decimal? CurrentValue { get; set; }
    public List<string> DepartmentNames { get; set; } = new();
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }
}

/// <summary>
/// Paket <c>ORDERED</c> tanpa kontrak hidup beserta jenis dokumen hasil aturan (PBJ-DEC-111, 112, 122). Contoh: PKT-000014,
/// PO-BLM-2027-0091, PT Sehat Medika, IGD + Rawat Inap, jenis SPK dari aturan <c>SPK_CONTOH</c>. Tanpa harga.
/// <see cref="ContractType"/> null berarti belum ada aturan yang cocok: membuat kontrak dari paket ini akan ditolak
/// <c>PBJ-VAL-163</c>.
/// </summary>
public sealed class OrderablePackageItem
{
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public string ProcurementTypeCode { get; set; } = string.Empty;
    public string ProcurementTypeName { get; set; } = string.Empty;
    public string? MethodName { get; set; }
    public string? PurchaseOrderNumber { get; set; }
    public DateTimeOffset? PurchaseOrderRecordedAt { get; set; }
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public List<string> DepartmentNames { get; set; } = new();
    public string? ContractType { get; set; }
    public string? ContractTypeLabel { get; set; }
    public string? ContractTypeRuleCode { get; set; }
    public string? ContractTypeRuleName { get; set; }
}

/// <summary>Barang yang dijanjikan pada satu tahap (kontrak barang). Contoh: kursi roda, 10 unit.</summary>
public sealed class ContractStageItemRequest
{
    public Guid PackageItemId { get; set; }
    public decimal Quantity { get; set; }
}

/// <summary>
/// Satu tahap jadwal (PBJ-DEC-129). Barang: tanggal janji + barang dan kuantitas. Jasa: tanggal janji + uraian + nilai tahap.
/// </summary>
public sealed class ContractStageRequest
{
    public int StageNo { get; set; }
    public DateOnly? PromisedDate { get; set; }
    [MaxLength(1000)] public string? Description { get; set; }
    /// <summary>Hanya kontrak jasa; butuh <c>ProcurementContract : ReadPrice</c>.</summary>
    public decimal? StageValue { get; set; }
    public List<ContractStageItemRequest> Items { get; set; } = new();
}

/// <summary>
/// Satu termin (PBJ-DEC-012, 118). Contoh: termin 1, 15 Mei 2027, Rp 27.500.000, syarat <c>BAST_COUNT</c> 1 (BAST ke-1).
/// </summary>
public sealed class ContractTermRequest
{
    public int TermNo { get; set; }
    public DateOnly? PlannedDate { get; set; }
    public decimal Amount { get; set; }
    /// <summary><c>BAST_COUNT</c> atau <c>DATE</c>.</summary>
    public string? ConditionType { get; set; }
    public int? ConditionBastCount { get; set; }
}

/// <summary>
/// Buat kontrak draf dari paket <c>ORDERED</c> (PBJ-DEC-111, 115, 128). Barang, nilai, vendor, nomor PO, dan unit disalin dari
/// paket; jenis SPK/Kontrak dari aturan. Tahap dan termin boleh kosong selama draf; keduanya diperiksa lengkap saat diajukan
/// (<c>BE-PBJ-KP-006</c>). Termin dan nilai tahap jasa butuh <c>ProcurementContract : ReadPrice</c> (403).
/// </summary>
public sealed class CreateContractRequest
{
    public Guid PackageId { get; set; }
    [MaxLength(100)] public string? DocumentNumber { get; set; }
    public DateOnly? SignedDate { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(150)] public string? HospitalSignatoryName { get; set; }
    [MaxLength(150)] public string? HospitalSignatoryPosition { get; set; }
    [MaxLength(150)] public string? VendorSignatoryName { get; set; }
    [MaxLength(150)] public string? VendorSignatoryPosition { get; set; }
    [MaxLength(2000)] public string? TermsSummary { get; set; }
    public List<ContractStageRequest>? Stages { get; set; }
    public List<ContractTermRequest>? Terms { get; set; }
}

/// <summary>
/// Ubah draf (<c>DRAFT</c>/<c>RETURNED</c>). <see cref="Stages"/> dan <see cref="Terms"/> menggantikan seluruh isi bila
/// diisi; <c>null</c> = tidak diubah, sehingga pengguna tanpa izin harga tetap dapat mengubah jadwal barang tanpa menyentuh
/// termin.
/// </summary>
public sealed class UpdateContractRequest
{
    [MaxLength(100)] public string? DocumentNumber { get; set; }
    public DateOnly? SignedDate { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(150)] public string? HospitalSignatoryName { get; set; }
    [MaxLength(150)] public string? HospitalSignatoryPosition { get; set; }
    [MaxLength(150)] public string? VendorSignatoryName { get; set; }
    [MaxLength(150)] public string? VendorSignatoryPosition { get; set; }
    [MaxLength(2000)] public string? TermsSummary { get; set; }
    public List<ContractStageRequest>? Stages { get; set; }
    public List<ContractTermRequest>? Terms { get; set; }
    public Guid ExpectedRowVersion { get; set; }
}

public sealed class ContractUnitResponse
{
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
}

/// <summary>Barang kontrak. Harga satuan dan nilai null tanpa izin harga.</summary>
public sealed class ContractItemResponse
{
    public Guid Id { get; set; }
    public Guid PackageItemId { get; set; }
    public Guid ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string? MeasurementName { get; set; }
    public string? Specification { get; set; }
    public decimal OriginalQuantity { get; set; }
    public decimal CurrentQuantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal? CurrentAmount { get; set; }
}

public sealed class ContractStageItemResponse
{
    public Guid Id { get; set; }
    public Guid ContractItemId { get; set; }
    public Guid PackageItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
}

/// <summary>Tahap jadwal. Status dan keterlambatan tahap dihitung oleh monitoring (<c>BE-PBJ-KP-007</c>).</summary>
public sealed class ContractStageResponse
{
    public Guid Id { get; set; }
    public int StageNo { get; set; }
    public DateOnly PromisedDate { get; set; }
    public string? Description { get; set; }
    /// <summary>Nilai tahap jasa; null untuk barang atau tanpa izin harga.</summary>
    public decimal? StageValue { get; set; }
    public decimal? ProgressPercent { get; set; }
    public List<ContractStageItemResponse> Items { get; set; } = new();
}

public sealed class ContractTermResponse
{
    public Guid Id { get; set; }
    public int TermNo { get; set; }
    public DateOnly PlannedDate { get; set; }
    /// <summary>Null tanpa izin harga.</summary>
    public decimal? Amount { get; set; }
    public string ConditionType { get; set; } = string.Empty;
    public int? ConditionBastCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTimeOffset? ConditionMetAt { get; set; }
}

/// <summary>
/// Detail kontrak. Bagian addendum, pemeriksaan, BAST, NCR, dan kendala ditambahkan task yang membuat datanya
/// (<c>BE-PBJ-KP-007</c>..<c>010</c>).
/// </summary>
public sealed class ContractResponse
{
    public Guid Id { get; set; }
    public string? ContractNumber { get; set; }
    public string ContractType { get; set; } = string.Empty;
    public string ContractTypeLabel { get; set; } = string.Empty;
    public Guid? ContractTypeRuleId { get; set; }
    public string? ContractTypeRuleCode { get; set; }
    public string? ContractTypeRuleName { get; set; }
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public Guid AwardId { get; set; }
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string PurchaseOrderNumber { get; set; } = string.Empty;
    public string ProcurementTypeCode { get; set; } = string.Empty;
    public string ProcurementTypeName { get; set; } = string.Empty;
    /// <summary><c>true</c> = barang (jadwal per kuantitas); <c>false</c> = jasa (jadwal per uraian dan nilai tahap).</summary>
    public bool IsGoods { get; set; }
    public int FiscalYear { get; set; }
    public string? DocumentNumber { get; set; }
    public DateOnly? SignedDate { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal? OriginalValue { get; set; }
    public decimal? CurrentValue { get; set; }
    public string? HospitalSignatoryName { get; set; }
    public string? HospitalSignatoryPosition { get; set; }
    public string? VendorSignatoryName { get; set; }
    public string? VendorSignatoryPosition { get; set; }
    public string? TermsSummary { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public Guid? WorkflowInstanceId { get; set; }
    public int SubmissionCount { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
    public string? CompletionReason { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public string? TerminationReason { get; set; }
    public DateTimeOffset? TerminatedAt { get; set; }
    public Guid RecordedByUserId { get; set; }
    public string? RecordedByName { get; set; }
    public List<ContractUnitResponse> Units { get; set; } = new();
    public List<ContractItemResponse> Items { get; set; } = new();
    public List<ContractStageResponse> Stages { get; set; } = new();
    public List<ContractTermResponse> Terms { get; set; } = new();
    public bool CanViewPrice { get; set; }
    public Guid RowVersion { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }
}

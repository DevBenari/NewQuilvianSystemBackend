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
    /// <summary>Saringan daftar monitoring (BE-PBJ-KP-007): status serah terima tahap, jenis tahap, status termin, kendala, sumber perubahan jadwal.</summary>
    public List<ContractOptionValue> DeliveryStatusOptions { get; set; } = new();
    public List<ContractOptionValue> InspectionTypeOptions { get; set; } = new();
    public List<ContractOptionValue> TermStatusOptions { get; set; } = new();
    public List<ContractOptionValue> IssueStatusOptions { get; set; } = new();
    public List<ContractOptionValue> ScheduleChangeSourceOptions { get; set; } = new();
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

// =====================================================================================
// BE-PBJ-KP-006 — persetujuan kontrak: ajukan dan tarik (PBJ-KP-API 1.0 submit, withdraw).
// =====================================================================================

/// <summary>
/// Ajukan kontrak <c>DRAFT</c>/<c>RETURNED</c> ke <c>Wfl</c> <c>PBJ-KTR</c>. Header <c>Idempotency-Key</c> membuat tekan-ganda tidak
/// mengajukan dua kali.
/// </summary>
public sealed class SubmitContractRequest
{
    [Required] public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Tarik pengajuan kontrak yang belum diputus (hanya pengaju). Alasan opsional, mis. "nilai termin 2 salah ketik".</summary>
public sealed class WithdrawContractRequest
{
    [Required] public Guid ExpectedRowVersion { get; set; }
    [MaxLength(500)] public string? Reason { get; set; }
}

// =====================================================================================
// BE-PBJ-KP-011 — penyelesaian dan pemutusan (PBJ-KP-API 1.0 complete, terminate).
// =====================================================================================

/// <summary>
/// Selesaikan kontrak <c>ACTIVE</c>. Alasan wajib (kosong → 422 <c>PBJ-VAL-177</c>), mis. "Seluruh 15 kursi roda diterima; retur 2 unit
/// sudah diganti". Tanpa NCR kritis terbuka → langsung <c>COMPLETED</c>; dengan NCR kritis terbuka → <c>PBJ-KTR-SELESAI</c>.
/// </summary>
public sealed class CompleteContractRequest
{
    [Required] public Guid ExpectedRowVersion { get; set; }
    [MaxLength(500)] public string? Reason { get; set; }
}

/// <summary>
/// Ajukan pemutusan kontrak <c>ACTIVE</c> ke <c>PBJ-KTR-PUTUS</c>. Alasan wajib (kosong → 422 <c>PBJ-VAL-177</c>), mis. "Vendor
/// tidak sanggup mengirim sisa 10 unit".
/// </summary>
public sealed class TerminateContractRequest
{
    [Required] public Guid ExpectedRowVersion { get; set; }
    [MaxLength(500)] public string? Reason { get; set; }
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
    /// <summary>Σ kuantitas diterima dari BAST berlaku (BE-PBJ-KP-007); sisa = <see cref="CurrentQuantity"/> − ini.</summary>
    public decimal AcceptedQuantity { get; set; }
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
    /// <summary>Kuantitas diterima (BAST berlaku) yang jatuh ke tahap ini; penerimaan dibagi ke tahap 1 lebih dulu.</summary>
    public decimal AcceptedQuantity { get; set; }
}

/// <summary>
/// Tahap jadwal beserta status dan keterlambatan yang <b>dihitung</b> (BE-PBJ-KP-007; PBJ-DEC-119, 136). Contoh: tahap 1 janji
/// 10 Mei 2027, hari ini 14 Mei, belum ada BAST → <c>deliveryStatus: NOT_DELIVERED</c>, <c>isLate: true</c>, <c>lateDays: 4</c>.
/// </summary>
public sealed class ContractStageResponse
{
    public Guid Id { get; set; }
    public int StageNo { get; set; }
    public DateOnly PromisedDate { get; set; }
    public string? Description { get; set; }
    /// <summary>Nilai tahap jasa; null untuk barang atau tanpa izin harga.</summary>
    public decimal? StageValue { get; set; }
    public decimal? ProgressPercent { get; set; }
    public DateTimeOffset? ProgressUpdatedAt { get; set; }
    /// <summary><c>NOT_DELIVERED</c>, <c>PARTIAL</c> (barang saja), atau <c>DELIVERED</c>.</summary>
    public string DeliveryStatus { get; set; } = string.Empty;
    public string DeliveryStatusLabel { get; set; } = string.Empty;
    /// <summary>Tanggal BAST yang menuntaskan tahap.</summary>
    public DateOnly? DeliveredAt { get; set; }
    public bool IsLate { get; set; }
    public int LateDays { get; set; }
    /// <summary>Belum diserahterimakan dan tanggal janji 0–3 hari lagi (PBJ-DEC-136).</summary>
    public bool IsDueSoon { get; set; }
    public int? DaysUntilDue { get; set; }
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
    /// <summary>Contoh: "BAST ke-2" atau "Tanggal 15 Mei 2027".</summary>
    public string ConditionLabel { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public DateTimeOffset? ConditionMetAt { get; set; }
    /// <summary>Status bayar dibaca dari Finance; di MVP selalu <c>NOT_AVAILABLE</c> (PBJ-DEC-118).</summary>
    public string PaymentStatus { get; set; } = string.Empty;
    /// <summary>"Belum tersedia" sampai Finance dapat mencari PO menurut nomor (<c>PBJ-CAP-014</c>).</summary>
    public string PaymentStatusLabel { get; set; } = string.Empty;
}

/// <summary>
/// Detail kontrak. Bagian addendum dari <c>BE-PBJ-KP-010</c>; kendala dan status tahap
/// dari <c>BE-PBJ-KP-007</c>; pemeriksaan, BAST, dan NCR dari <c>BE-PBJ-KP-008</c>.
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
    /// <summary>Instance <c>Wfl</c> <c>PBJ-KTR-SELESAI</c> terakhir (pengecualian NCR kritis terbuka); linimasa <c>?process=COMPLETION</c>.</summary>
    public Guid? CompletionWorkflowInstanceId { get; set; }
    public string? CompletionReason { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    /// <summary>Instance <c>Wfl</c> <c>PBJ-KTR-PUTUS</c> terakhir; linimasa <c>?process=TERMINATION</c>.</summary>
    public Guid? TerminationWorkflowInstanceId { get; set; }
    public string? TerminationReason { get; set; }
    public DateTimeOffset? TerminatedAt { get; set; }
    public Guid RecordedByUserId { get; set; }
    public string? RecordedByName { get; set; }
    public List<ContractUnitResponse> Units { get; set; } = new();
    public List<ContractItemResponse> Items { get; set; } = new();
    public List<ContractStageResponse> Stages { get; set; } = new();
    public List<ContractTermResponse> Terms { get; set; } = new();
    /// <summary>Kendala pelaksanaan, terbaru dahulu (BE-PBJ-KP-007).</summary>
    public List<ContractIssueItem> Issues { get; set; } = new();
    /// <summary>Pemeriksaan kontrak ini, terbaru dahulu, termasuk yang dibatalkan (BE-PBJ-KP-008).</summary>
    public List<InspectionListItem> Inspections { get; set; } = new();
    /// <summary>BAST kontrak ini menurut urutan, termasuk yang dibatalkan (BE-PBJ-KP-008).</summary>
    public List<BastSummaryResponse> Basts { get; set; } = new();
    /// <summary>NCR kontrak ini menurut nomor (BE-PBJ-KP-008).</summary>
    public List<NonConformanceSummaryResponse> NonConformances { get; set; } = new();
    /// <summary>
    /// Addendum kontrak ini, terbaru dahulu (BE-PBJ-KP-010). Kosong bagi pengguna tanpa <c>ProcurementContractAddendum : Read</c>;
    /// nilai null tanpa izin harga.
    /// </summary>
    public List<AddendumListItem> Addenda { get; set; } = new();
    public bool CanViewPrice { get; set; }
    public Guid RowVersion { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }
}

// =====================================================================================
// BE-PBJ-KP-007 — monitoring dan termin (PBJ-KP-API 1.0 stages, reschedule, progress, issues, schedule-changes, terms;
// PBJ-DEC-114, 118, 119, 136). Daftar lintas kontrak hanya memuat kontrak yang sudah berjalan (ACTIVE sampai COMPLETED/
// TERMINATED) dalam cakupan unit pengguna.
// =====================================================================================

/// <summary>
/// Geser tanggal janji satu tahap di dalam masa kontrak (PBJ-DEC-119). Contoh: tahap 1 dari 10 Mei ke 20 Mei 2027, alasan
/// "Gudang vendor banjir". Melewati tanggal akhir kontrak → 422 <c>PBJ-VAL-167</c> (ajukan addendum waktu); alasan kosong → 422
/// <c>PBJ-VAL-177</c>.
/// </summary>
public sealed class RescheduleStageRequest
{
    [Required] public Guid ExpectedRowVersion { get; set; }
    [Required] public DateOnly? NewPromisedDate { get; set; }
    [MaxLength(500)] public string? Reason { get; set; }
}

/// <summary>Catat persen progres tahap jasa (PBJ-DEC-136). Contoh: kalibrasi tahap 1, 60%, catatan "12 dari 20 alat".</summary>
public sealed class UpdateStageProgressRequest
{
    [Required] public Guid ExpectedRowVersion { get; set; }
    [Required]
    [Range(typeof(decimal), "0", "100", ErrorMessage = "Progres harus antara 0 dan 100 persen.")]
    public decimal? ProgressPercent { get; set; }
    [MaxLength(500)] public string? Note { get; set; }
}

/// <summary>Catat kendala pada kontrak <c>ACTIVE</c>. Tanggal kosong = hari ini (WIB). Contoh: "Teknisi vendor sakit".</summary>
public sealed class CreateIssueRequest
{
    public DateOnly? IssueDate { get; set; }
    [Required] [MaxLength(1000)] public string? Description { get; set; }
}

/// <summary>
/// Ubah atau selesaikan kendala yang masih Terbuka. Field <c>null</c> = tidak diubah. <see cref="Resolve"/> = <c>true</c>
/// menyelesaikan kendala dan mewajibkan tindak lanjut. Status kontrak tidak berubah (PBJ-DEC-136).
/// </summary>
public sealed class UpdateIssueRequest
{
    public DateOnly? IssueDate { get; set; }
    [MaxLength(1000)] public string? Description { get; set; }
    [MaxLength(1000)] public string? FollowUp { get; set; }
    public bool Resolve { get; set; }
}

/// <summary>
/// Saringan Jadwal Kirim, Progres Jasa, dan Keterlambatan (<c>GET /procurement-contracts/stages</c>). Periode = rentang tanggal
/// janji. Contoh: menu Keterlambatan memanggil <c>lateOnly=true</c>; menu Progres Jasa memanggil <c>inspectionType=SERVICE</c>.
/// </summary>
public sealed class ContractStageQuery
{
    /// <summary>Cari di nomor kontrak, nomor PO, judul atau nomor paket, nama vendor, dan uraian tahap.</summary>
    public string? Search { get; set; }
    /// <summary><c>GOODS</c> (jadwal kirim barang) atau <c>SERVICE</c> (tahap pekerjaan jasa).</summary>
    public string? InspectionType { get; set; }
    /// <summary>Hanya tahap terlambat: sudah diserahterimakan melewati janji, atau janji lewat dan belum diserahterimakan.</summary>
    public bool LateOnly { get; set; }
    /// <summary>Hanya tahap bertanda jatuh tempo (≤ 3 hari lagi).</summary>
    public bool DueSoonOnly { get; set; }
    /// <summary><c>NOT_DELIVERED</c>, <c>PARTIAL</c>, atau <c>DELIVERED</c>.</summary>
    public string? DeliveryStatus { get; set; }
    public Guid? ContractId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    /// <summary><c>promisedDate</c> (bawaan) atau <c>contractNumber</c>.</summary>
    public string SortBy { get; set; } = "promisedDate";
    public string SortDirection { get; set; } = "asc";
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>
/// Satu tahap lintas kontrak. Contoh: SPK-000003, tahap 1, janji 10 Mei 2027, belum ada BAST, hari ini 14 Mei → "Terlambat 4
/// hari"; tahap 2 janji 16 Mei → jatuh tempo 2 hari lagi.
/// </summary>
public sealed class ContractStageItem
{
    public Guid StageId { get; set; }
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
    public bool IsGoods { get; set; }
    public DateOnly ContractEndDate { get; set; }
    public int StageNo { get; set; }
    public DateOnly PromisedDate { get; set; }
    public string? Description { get; set; }
    /// <summary>Nilai tahap jasa; null untuk barang atau tanpa izin harga.</summary>
    public decimal? StageValue { get; set; }
    public decimal? ProgressPercent { get; set; }
    public DateTimeOffset? ProgressUpdatedAt { get; set; }
    public string DeliveryStatus { get; set; } = string.Empty;
    public string DeliveryStatusLabel { get; set; } = string.Empty;
    public DateOnly? DeliveredAt { get; set; }
    public bool IsLate { get; set; }
    public int LateDays { get; set; }
    public bool IsDueSoon { get; set; }
    public int? DaysUntilDue { get; set; }
    public List<ContractStageItemResponse> Items { get; set; } = new();
}

/// <summary>Saringan Perubahan Jadwal (<c>GET /procurement-contracts/schedule-changes</c>); periode = tanggal perubahan dicatat.</summary>
public sealed class ScheduleChangeQuery
{
    /// <summary>Cari di nomor kontrak, judul atau nomor paket, nama vendor, dan alasan.</summary>
    public string? Search { get; set; }
    /// <summary><c>MANUAL</c> atau <c>ADDENDUM</c>.</summary>
    public string? Source { get; set; }
    public Guid? ContractId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>Jejak perubahan tanggal janji. Contoh: SPK-000003 tahap 1, 10 → 20 Mei 2027 (+10 hari), Manual, "Gudang vendor banjir".</summary>
public sealed class ScheduleChangeItem
{
    public Guid Id { get; set; }
    public Guid ContractId { get; set; }
    public string? ContractNumber { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public Guid StageId { get; set; }
    public int StageNo { get; set; }
    public DateOnly OldPromisedDate { get; set; }
    public DateOnly NewPromisedDate { get; set; }
    public int ShiftDays { get; set; }
    public string Source { get; set; } = string.Empty;
    public string SourceLabel { get; set; } = string.Empty;
    public Guid? AddendumId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public Guid ChangedByUserId { get; set; }
    public string? ChangedByName { get; set; }
    public DateTime ChangedAt { get; set; }
}

/// <summary>Saringan Kendala (<c>GET /procurement-contracts/issues</c>); periode = tanggal kendala.</summary>
public sealed class ContractIssueQuery
{
    /// <summary>Cari di nomor kontrak, judul atau nomor paket, nama vendor, dan uraian kendala.</summary>
    public string? Search { get; set; }
    /// <summary><c>OPEN</c> atau <c>RESOLVED</c>.</summary>
    public string? Status { get; set; }
    public Guid? ContractId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>Kendala pelaksanaan. Contoh: SPK-000003, 12 Mei 2027, "Teknisi vendor sakit", Terbuka.</summary>
public sealed class ContractIssueItem
{
    public Guid Id { get; set; }
    public Guid ContractId { get; set; }
    public string? ContractNumber { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public DateOnly IssueDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? FollowUp { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public DateTimeOffset? ResolvedAt { get; set; }
    public Guid RecordedByUserId { get; set; }
    public string? RecordedByName { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }
}

/// <summary>Saringan Termin Pembayaran (<c>GET /procurement-contracts/terms</c>); periode = tanggal rencana termin.</summary>
public sealed class ContractTermQuery
{
    /// <summary>Cari di nomor kontrak, nomor PO, judul atau nomor paket, dan nama vendor.</summary>
    public string? Search { get; set; }
    /// <summary><c>PLANNED</c>, <c>CONDITION_MET</c>, atau <c>NOT_APPLICABLE</c>.</summary>
    public string? Status { get; set; }
    /// <summary><c>SPK</c> atau <c>CONTRACT</c>.</summary>
    public string? ContractType { get; set; }
    public Guid? ContractId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>
/// Termin lintas kontrak. Contoh: KTR-000001 termin 2, 30 Mei 2027, Rp 13.750.000 (null tanpa izin harga), syarat "BAST ke-2",
/// Direncanakan, status bayar "Belum tersedia" (PBJ-DEC-118).
/// </summary>
public sealed class ContractTermItem
{
    public Guid TermId { get; set; }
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
    public int TermNo { get; set; }
    public DateOnly PlannedDate { get; set; }
    public decimal? Amount { get; set; }
    public string ConditionType { get; set; } = string.Empty;
    public int? ConditionBastCount { get; set; }
    public string ConditionLabel { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public DateTimeOffset? ConditionMetAt { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public string PaymentStatusLabel { get; set; } = string.Empty;
}

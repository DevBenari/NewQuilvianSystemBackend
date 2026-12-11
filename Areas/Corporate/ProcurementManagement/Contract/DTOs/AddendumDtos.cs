using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;

// =====================================================================================
// DTO addendum kontrak (BE-PBJ-KP-010; PBJ-KP-API 1.0 §Procurement Contract Addendum; PBJ-KP-STATE 1.0 bagian 2; PBJ-DEC-116,
// 117, 131, 133, 137). Nilai uang (harga satuan, nilai usulan, nilai tahap jasa, termin, pratinjau komitmen) bernilai null tanpa
// ProcurementContract : ReadPrice. Tahap dan termin usulan memakai bentuk yang sama dengan form kontrak (ContractStageRequest,
// ContractTermRequest) supaya form addendum dan form kontrak berbagi komponen.
// =====================================================================================

/// <summary>
/// Saringan menu 7 Perubahan Kontrak (<c>GET /procurement-contract-addenda</c>; PBJ-FE-004). Periode = tanggal addendum dibuat.
/// Contoh: addendum yang menunggu persetujuan bulan ini → <c>status=PENDING_APPROVAL&amp;customPeriod=thismonth</c>; tab Addendum
/// pada detail kontrak → <c>contractId={id}</c>.
/// </summary>
public sealed class AddendumQuery
{
    /// <summary>Cari di nomor addendum, alasan, nomor kontrak, nomor PO, judul atau nomor paket, dan nama vendor.</summary>
    public string? Search { get; set; }
    /// <summary><c>DRAFT</c>, <c>PENDING_APPROVAL</c>, <c>RETURNED</c>, <c>APPROVED</c>, atau <c>REJECTED</c>.</summary>
    public string? Status { get; set; }
    /// <summary>Jenis perubahan: <c>VALUE</c> (nilai), <c>TIME</c> (waktu), atau <c>SCOPE</c> (lingkup barang).</summary>
    public string? ChangeType { get; set; }
    public Guid? ContractId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>
/// Kuantitas dan harga satuan baru satu barang kontrak (PBJ-DEC-133: hanya barang yang sudah ada; boleh turun sampai 0).
/// Field yang <c>null</c> = tetap seperti sekarang (atau seperti usulan tersimpan saat mengubah). Contoh: kunjungan pemeliharaan
/// AC 12 → 13, harga tetap → <c>{ contractItemId, newQuantity: 13 }</c>.
/// </summary>
public sealed class AddendumItemRequest
{
    public Guid ContractItemId { get; set; }
    public decimal? NewQuantity { get; set; }
    /// <summary>Butuh <c>ProcurementContract : ReadPrice</c> (403 tanpa izin itu).</summary>
    public decimal? NewUnitPrice { get; set; }
}

/// <summary>
/// Buat addendum draf dari kontrak <c>ACTIVE</c> (PBJ-KP-STATE bagian 2). Barang yang tidak disebut, tahap (<c>stages</c> null),
/// dan termin (<c>terms</c> null) disalin dari kontrak sekarang, sehingga addendum waktu cukup mengisi <c>changesTime</c>,
/// <c>newEndDate</c>, dan tahap yang digeser. Termin dan nilai tahap jasa butuh <c>ProcurementContract : ReadPrice</c> (403).
/// Contoh AT-KP-32: nilai +10% untuk 15 kursi roda = harga satuan Rp 2.750.000 → Rp 3.025.000, termin baru Σ Rp 45.375.000.
/// </summary>
public sealed class CreateAddendumRequest
{
    [Required] public Guid? ContractId { get; set; }
    public bool ChangesValue { get; set; }
    public bool ChangesTime { get; set; }
    public bool ChangesScope { get; set; }
    [MaxLength(1000)] public string? Reason { get; set; }
    /// <summary>Wajib bila <see cref="ChangesTime"/>; hanya boleh diisi untuk addendum waktu.</summary>
    public DateOnly? NewEndDate { get; set; }
    public List<AddendumItemRequest>? Items { get; set; }
    public List<ContractStageRequest>? Stages { get; set; }
    public List<ContractTermRequest>? Terms { get; set; }
}

/// <summary>
/// Ubah addendum <c>DRAFT</c>/<c>RETURNED</c>. Barang yang disebut menimpa usulan tersimpan; <c>stages</c>/<c>terms</c> yang diisi
/// menggantikan seluruh usulan tahap/termin, <c>null</c> = tidak diubah.
/// </summary>
public sealed class UpdateAddendumRequest
{
    public bool ChangesValue { get; set; }
    public bool ChangesTime { get; set; }
    public bool ChangesScope { get; set; }
    [MaxLength(1000)] public string? Reason { get; set; }
    public DateOnly? NewEndDate { get; set; }
    public List<AddendumItemRequest>? Items { get; set; }
    public List<ContractStageRequest>? Stages { get; set; }
    public List<ContractTermRequest>? Terms { get; set; }
    [Required] public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Ajukan addendum ke <c>Wfl</c> <c>PBJ-KTR-ADD</c>; header <c>Idempotency-Key</c> mencegah pengajuan ganda.</summary>
public sealed class SubmitAddendumRequest
{
    [Required] public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Tarik pengajuan addendum yang belum diputus; hanya pengaju.</summary>
public sealed class WithdrawAddendumRequest
{
    [Required] public Guid ExpectedRowVersion { get; set; }
    [MaxLength(500)] public string? Reason { get; set; }
}

/// <summary>Opsi saringan menu Perubahan Kontrak.</summary>
public sealed class AddendumFilterMetadataResponse
{
    public List<ProcurementPeriodOptionResponse> CustomPeriods { get; set; } = ProcurementPeriodOptionResponse.Defaults();
    public AddendumQuery DefaultFilter { get; set; } = new();
    public List<ContractOptionValue> StatusOptions { get; set; } = new();
    public List<ContractOptionValue> ChangeTypeOptions { get; set; } = new();
    public List<int> PageSizeOptions { get; set; } = [10, 25, 50, 100];
    public string DateFormat { get; set; } = "yyyy-MM-dd";
    public string ResetButtonLabel { get; set; } = "Atur ulang";
}

/// <summary>Baris daftar addendum (menu 7 dan tab Addendum detail kontrak). Nilai null tanpa izin harga.</summary>
public sealed class AddendumListItem
{
    public Guid Id { get; set; }
    public string? AddendumNumber { get; set; }
    public Guid ContractId { get; set; }
    public string? ContractNumber { get; set; }
    public string ContractType { get; set; } = string.Empty;
    public string ContractTypeLabel { get; set; } = string.Empty;
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public bool ChangesValue { get; set; }
    public bool ChangesTime { get; set; }
    public bool ChangesScope { get; set; }
    /// <summary>Contoh: "Nilai, Waktu".</summary>
    public string ChangeTypeLabel { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    /// <summary>Nilai kontrak saat ini (sesudah addendum yang sudah disetujui diterapkan).</summary>
    public decimal? CurrentValue { get; set; }
    public decimal? ProposedValue { get; set; }
    /// <summary>Tanggal akhir kontrak saat ini.</summary>
    public DateOnly CurrentEndDate { get; set; }
    public DateOnly? NewEndDate { get; set; }
    public bool IsOverBudget { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public DateTimeOffset? SubmittedAt { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string? CreatedByName { get; set; }
    public DateTime CreateDateTime { get; set; }
}

/// <summary>Satu barang: sekarang vs usulan. Harga dan nilai null tanpa izin harga.</summary>
public sealed class AddendumItemResponse
{
    public Guid ContractItemId { get; set; }
    public Guid PackageItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string? MeasurementName { get; set; }
    public decimal CurrentQuantity { get; set; }
    /// <summary>Σ kuantitas diterima dari BAST berlaku; kuantitas baru tidak boleh lebih kecil (<c>PBJ-VAL-170</c>).</summary>
    public decimal AcceptedQuantity { get; set; }
    public decimal NewQuantity { get; set; }
    public decimal? CurrentUnitPrice { get; set; }
    public decimal? NewUnitPrice { get; set; }
    public decimal? CurrentAmount { get; set; }
    public decimal? NewAmount { get; set; }
    public bool IsChanged { get; set; }
}

public sealed class AddendumStageItemResponse
{
    public Guid PackageItemId { get; set; }
    public Guid? ContractItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
}

/// <summary>Tahap sekarang atau usulan. Nilai tahap jasa null tanpa izin harga.</summary>
public sealed class AddendumStageResponse
{
    public int StageNo { get; set; }
    public DateOnly PromisedDate { get; set; }
    public string? Description { get; set; }
    public decimal? StageValue { get; set; }
    public List<AddendumStageItemResponse> Items { get; set; } = new();
}

/// <summary>Termin sekarang atau usulan. Nilai null tanpa izin harga.</summary>
public sealed class AddendumTermResponse
{
    public int TermNo { get; set; }
    public DateOnly PlannedDate { get; set; }
    public decimal? Amount { get; set; }
    public string ConditionType { get; set; } = string.Empty;
    public int? ConditionBastCount { get; set; }
    /// <summary>Contoh: "BAST ke-2" atau "Tanggal 15 Mei 2027".</summary>
    public string ConditionLabel { get; set; } = string.Empty;
}

/// <summary>Satu garis pagu (tahun, unit, kategori, sumber dana) pada pratinjau komitmen addendum (PBJ-DEC-117, 137).</summary>
public sealed class AddendumCommitmentLineResponse
{
    public int FiscalYear { get; set; }
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public Guid ItemCategoryId { get; set; }
    public string ItemCategoryName { get; set; } = string.Empty;
    public Guid FundSourceId { get; set; }
    public string FundSourceName { get; set; } = string.Empty;
    /// <summary><c>false</c> = garis pagu berlaku belum ada; penerapan tertunda sampai pagu disusun lalu disinkron ulang.</summary>
    public bool HasBudgetLine { get; set; }
    public decimal CurrentAmount { get; set; }
    public decimal NewAmount { get; set; }
    public decimal RemainingBudget { get; set; }
    /// <summary>Kenaikan melewati sisa pagu garis ini ("melewati pagu").</summary>
    public bool Exceeds { get; set; }
}

/// <summary>
/// Pratinjau komitmen penetapan per unit bila addendum disetujui. Contoh: IGD Rp 27.500.000 → Rp 30.250.000 dengan sisa pagu
/// Rp 1.000.000 → <c>exceeds: true</c>, <c>exceedsAny: true</c>.
/// </summary>
public sealed class AddendumCommitmentPreviewResponse
{
    public decimal CurrentTotal { get; set; }
    public decimal NewTotal { get; set; }
    public bool ExceedsAny { get; set; }
    public List<AddendumCommitmentLineResponse> Lines { get; set; } = new();
}

/// <summary>
/// Detail addendum: perbandingan sekarang vs usulan (barang, tanggal akhir, tahap, termin, nilai) dan pratinjau komitmen. Tanpa
/// izin harga seluruh nilai uang null dan <see cref="CommitmentPreview"/> null.
/// </summary>
public sealed class AddendumResponse
{
    public Guid Id { get; set; }
    public string? AddendumNumber { get; set; }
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
    /// <summary><c>true</c> = barang (tahap per kuantitas); <c>false</c> = jasa (tahap per uraian dan nilai).</summary>
    public bool IsGoods { get; set; }
    public bool ChangesValue { get; set; }
    public bool ChangesTime { get; set; }
    public bool ChangesScope { get; set; }
    public string ChangeTypeLabel { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public DateOnly ContractStartDate { get; set; }
    public DateOnly CurrentEndDate { get; set; }
    public DateOnly? NewEndDate { get; set; }
    public decimal? CurrentValue { get; set; }
    public decimal? ProposedValue { get; set; }
    public decimal? ValueDifference { get; set; }
    public decimal? CurrentTermTotal { get; set; }
    public decimal? ProposedTermTotal { get; set; }
    public bool IsOverBudget { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public Guid? WorkflowInstanceId { get; set; }
    public int SubmissionCount { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
    /// <summary>
    /// Galat penerapan terakhir sesudah persetujuan (garis pagu belum ada), selama addendum masih <c>PENDING_APPROVAL</c>. Susun
    /// pagunya lalu <c>POST /{id}/workflow/synchronize</c>.
    /// </summary>
    public string? ApplyError { get; set; }
    public List<AddendumItemResponse> Items { get; set; } = new();
    public List<AddendumStageResponse> CurrentStages { get; set; } = new();
    public List<AddendumStageResponse> ProposedStages { get; set; } = new();
    public List<AddendumTermResponse> CurrentTerms { get; set; } = new();
    public List<AddendumTermResponse> ProposedTerms { get; set; } = new();
    /// <summary>Dihitung saat dibaca selama addendum belum final dan kontrak masih berjalan; null tanpa izin harga.</summary>
    public AddendumCommitmentPreviewResponse? CommitmentPreview { get; set; }
    public bool CanViewPrice { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string? CreatedByName { get; set; }
    public Guid RowVersion { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }
}

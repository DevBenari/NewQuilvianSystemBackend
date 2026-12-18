using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Planning.DTOs;

// =====================================================================================
// BE-PBJ-009 — DTO rencana kebutuhan tahunan (PBJ-PP-API bagian Need Plan).
// Total, versi, nomor, dan pemakaian baris hanya diisi server.
// =====================================================================================

public sealed class NeedPlanQuery
{
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    /// <summary>Cari nomor rencana.</summary>
    public string? Search { get; set; }
    public Guid? DepartmentId { get; set; }
    public int? FiscalYear { get; set; }
    public string? Status { get; set; }

    /// <summary>false (bawaan) = versi yang digantikan (<c>SUPERSEDED</c>) disembunyikan.</summary>
    public bool IncludeHistory { get; set; }

    /// <summary>
    /// Tampilan daftar (PBJ-DEC-102, BE-PBJ-013): <c>submission</c> = unit penempatan sendiri pada tahap pengajuan
    /// (draf, dikembalikan, menunggu Kepala Departemen); <c>history</c> = unit penempatan sendiri, semua status dan
    /// versi; <c>plan</c> = halaman utama (sudah lewat Kepala Departemen, ditambah draf/dikembalikan bagi pemegang
    /// <c>Update</c> lintas unit). Kosong = semua yang terlihat oleh pengguna.
    /// </summary>
    [MaxLength(20)] public string? View { get; set; }

    public string SortBy { get; set; } = "createdAt";
    public string SortDirection { get; set; } = "desc";
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

public sealed class NeedPlanLineRequest
{
    /// <summary>
    /// Isi dengan <c>lineKey</c> dari respons untuk mengubah baris yang sudah ada; kosongkan untuk
    /// baris baru. Barang pada baris yang sudah ada tidak dapat diganti.
    /// </summary>
    public Guid? LineKey { get; set; }
    [Required] public Guid ItemId { get; set; }
    public decimal Quantity { get; set; }
    public decimal EstimatedUnitPrice { get; set; }
    [Range(1, 12)] public int? NeededMonth { get; set; }
    public Guid? FundSourceId { get; set; }
    [MaxLength(1000)] public string? Justification { get; set; }
    [MaxLength(1000)] public string? Specification { get; set; }
}

public sealed class CreateNeedPlanRequest
{
    [Required] public Guid DepartmentId { get; set; }
    [Range(2000, 2100)] public int FiscalYear { get; set; }
    public List<NeedPlanLineRequest> Lines { get; set; } = new();
}

/// <summary>Unit dan tahun tidak dapat diubah setelah rencana dibuat; yang diubah hanya baris.</summary>
public sealed class UpdateNeedPlanRequest
{
    /// <summary>Versi data yang terakhir dibaca klien; selisih → 409 PBJ-VAL-090.</summary>
    [Required] public Guid ExpectedRowVersion { get; set; }
    public List<NeedPlanLineRequest> Lines { get; set; } = new();
}

/// <summary>Isi aksi batal dan buat revisi.</summary>
public sealed class NeedPlanReasonRequest
{
    [MaxLength(1000)] public string? Reason { get; set; }
}

public sealed class NeedPlanLineResponse
{
    public Guid Id { get; set; }
    public Guid LineKey { get; set; }
    public Guid ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string ProcurementTypeCode { get; set; } = string.Empty;
    public Guid ItemCategoryId { get; set; }
    public string ItemCategoryName { get; set; } = string.Empty;
    public string MeasurementName { get; set; } = string.Empty;

    /// <summary>Satuan boleh pecahan (<c>MstMeasurement.IsDecimalAllowed</c>); baca saja, untuk aturan isian layar (PBJ-VAL-003).</summary>
    public bool IsDecimalAllowed { get; set; }

    // Angka baris bernilai null bila tertutup bagi pembaca (PBJ-DEC-101); lihat NeedPlanResponse.ValuesVisible.
    public decimal? Quantity { get; set; }
    public decimal? EstimatedUnitPrice { get; set; }
    public decimal? EstimatedTotal { get; set; }
    public int? NeededMonth { get; set; }
    public Guid? FundSourceId { get; set; }
    public string? FundSourceName { get; set; }
    public string? Justification { get; set; }
    public string? Specification { get; set; }

    /// <summary>"Sudah dipakai PR": Σ kuantitas dalam rencana pada PR berstatus pemakan.</summary>
    public decimal? UsedByPurchaseRequest { get; set; }

    /// <summary>"Dialokasikan paket": Σ alokasi rencana paket yang masih hidup.</summary>
    public decimal? AllocatedToPackage { get; set; }

    /// <summary>Sisa untuk PR = kuantitas − dipakai PR (tidak kurang dari 0).</summary>
    public decimal? RemainingForPurchaseRequest { get; set; }

    /// <summary>true bila baris pernah dikoreksi Keuangan (BE-PBJ-014; PBJ-DEC-099).</summary>
    public bool IsFinanceCorrected { get; set; }

    /// <summary>
    /// Nilai sebelum koreksi Keuangan pertama; null bila belum pernah dikoreksi atau angka tertutup. Contoh: baris
    /// 10 @Rp 3.000.000 dikoreksi menjadi 8 @Rp 2.900.000 → <c>OriginalTotal</c> 30.000.000.
    /// </summary>
    public decimal? OriginalQuantity { get; set; }
    public decimal? OriginalUnitPrice { get; set; }
    public decimal? OriginalTotal { get; set; }
}

/// <summary>Satu baris koreksi Keuangan (PBJ-DEC-099). Total dihitung server.</summary>
public sealed class NeedPlanFinanceCorrectionLineRequest
{
    [Required] public Guid LineKey { get; set; }
    public decimal Quantity { get; set; }
    public decimal EstimatedUnitPrice { get; set; }
    [MaxLength(1000)] public string? Reason { get; set; }
}

/// <summary>Isi <c>POST /need-plans/{id}/finance-corrections</c> (BE-PBJ-014).</summary>
public sealed class NeedPlanFinanceCorrectionRequest
{
    /// <summary>Versi data yang terakhir dibaca klien; selisih → 409 PBJ-VAL-090.</summary>
    [Required] public Guid ExpectedRowVersion { get; set; }
    public List<NeedPlanFinanceCorrectionLineRequest> Lines { get; set; } = new();
}

public sealed class NeedPlanFinanceCorrectionLineResponse
{
    public Guid LineKey { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string MeasurementName { get; set; } = string.Empty;
    public decimal? BeforeQuantity { get; set; }
    public decimal? AfterQuantity { get; set; }
    public decimal? BeforeUnitPrice { get; set; }
    public decimal? AfterUnitPrice { get; set; }
    public decimal? BeforeTotal { get; set; }
    public decimal? AfterTotal { get; set; }
    public string Reason { get; set; } = string.Empty;
}

/// <summary>Satu peristiwa koreksi Keuangan beserta pelaku dan waktunya; angka null bila tertutup bagi pembaca.</summary>
public sealed class NeedPlanFinanceCorrectionResponse
{
    public Guid Id { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public Guid ActorUserId { get; set; }
    public string? ActorName { get; set; }
    public decimal? BeforeTotal { get; set; }
    public decimal? AfterTotal { get; set; }
    public List<NeedPlanFinanceCorrectionLineResponse> Lines { get; set; } = new();
}

public sealed class NeedPlanResponse
{
    public Guid Id { get; set; }
    public string? PlanNumber { get; set; }
    public int FiscalYear { get; set; }
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int VersionNo { get; set; }
    public Guid? PreviousVersionId { get; set; }
    public bool IsCurrentVersion { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public string? RevisionReason { get; set; }

    /// <summary>Null bila angka tertutup bagi pembaca (PBJ-DEC-101).</summary>
    public decimal? EstimatedTotal { get; set; }
    public int LineCount { get; set; }

    /// <summary>
    /// true bila kuantitas, harga, dan nominal pada respons ini terisi. Contoh: petugas Pengadaan tanpa
    /// <c>ReadAmount</c> membuka RKB unit lain di tahap Keuangan → false, seluruh angka null.
    /// </summary>
    public bool ValuesVisible { get; set; }

    /// <summary>
    /// Status tiga tahap (PBJ-DEC-098): <c>NOT_STARTED</c>, <c>IN_PROGRESS</c>, <c>APPROVED</c>, <c>RETURNED</c>,
    /// <c>REJECTED</c>, <c>CANCELLED</c>, atau <c>SKIPPED</c>, dibaca dari langkah instance Wfl yang tertaut.
    /// </summary>
    public string HeadApprovalStatus { get; set; } = NeedPlanStageStatuses.NotStarted;
    public string FinanceReviewStatus { get; set; } = NeedPlanStageStatuses.NotStarted;
    public string FinalApprovalStatus { get; set; } = NeedPlanStageStatuses.NotStarted;

    /// <summary>Kode langkah Wfl yang sedang berjalan (<c>PBJ-RKB-01</c>/<c>02</c>/<c>03</c>); null bila tidak ada.</summary>
    public string? CurrentStepCode { get; set; }

    /// <summary>Sudah lewat Kepala Departemen (state matrix 1.1 bagian 2).</summary>
    public bool IsHeadApproved { get; set; }
    public int SubmissionCount { get; set; }
    public Guid? WorkflowInstanceId { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
    public Guid RowVersion { get; set; }
    public Guid? CreateBy { get; set; }
    public string? CreatedByName { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }

    /// <summary>Kelayakan status untuk menyembunyikan tombol; izin tetap diperiksa server per endpoint.</summary>
    public bool CanEdit { get; set; }
    public bool CanSubmit { get; set; }
    public bool CanCancel { get; set; }
    public bool CanRevise { get; set; }

    /// <summary>
    /// Hanya diisi pada detail: true bila pengguna memegang tugas terbuka langkah Review Keuangan dan bukan
    /// pengusul (PBJ-DEC-099). Izin <c>FinanceCorrect</c> tetap diperiksa server pada endpoint.
    /// </summary>
    public bool CanFinanceCorrect { get; set; }

    /// <summary>Diisi pada detail; kosong pada daftar.</summary>
    public List<NeedPlanLineResponse> Lines { get; set; } = new();
}

/// <summary>Nilai status tahap pada <see cref="NeedPlanResponse"/> (PBJ-DEC-098).</summary>
public static class NeedPlanStageStatuses
{
    public const string NotStarted = "NOT_STARTED";
    public const string InProgress = "IN_PROGRESS";
    public const string Approved = "APPROVED";
    public const string Returned = "RETURNED";
    public const string Rejected = "REJECTED";
    public const string Cancelled = "CANCELLED";
    public const string Skipped = "SKIPPED";
}

/// <summary>Nilai <see cref="NeedPlanQuery.View"/> (PBJ-DEC-102).</summary>
public static class NeedPlanListViews
{
    public const string Submission = "submission";
    public const string History = "history";
    public const string Plan = "plan";
}

public sealed class NeedPlanStatusCount
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public sealed class NeedPlanSummaryResponse
{
    public int Total { get; set; }
    public int CurrentVersions { get; set; }
    public int PendingApproval { get; set; }
    public List<NeedPlanStatusCount> ByStatus { get; set; } = new();
}

public sealed class NeedPlanOptionValue
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public sealed class NeedPlanFilterMetadataResponse
{
    public List<ProcurementPeriodOptionResponse> CustomPeriods { get; set; } = ProcurementPeriodOptionResponse.Defaults();
    public NeedPlanQuery DefaultFilter { get; set; } = new();
    public List<NeedPlanOptionValue> StatusOptions { get; set; } = new();
    public List<NeedPlanOptionValue> SortOptions { get; set; } = new();
    public List<int> FiscalYearOptions { get; set; } = new();
    public List<string> SortDirections { get; set; } = ["asc", "desc"];
    public List<int> PageSizeOptions { get; set; } = [10, 25, 50, 100];
    public string ResetButtonLabel { get; set; } = "Atur ulang";
}

/// <summary>Satu baris perbandingan versi, dikunci <c>LineKey</c>.</summary>
public sealed class NeedPlanVersionCompareLine
{
    public Guid LineKey { get; set; }
    public Guid ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string MeasurementName { get; set; } = string.Empty;

    /// <summary>
    /// <c>ADDED</c>, <c>REMOVED</c>, <c>CHANGED</c>, <c>UNCHANGED</c>, atau <c>HIDDEN</c> (baris ada di kedua versi
    /// tetapi angka salah satu versi tertutup bagi pembaca, PBJ-DEC-101).
    /// </summary>
    public string ChangeType { get; set; } = string.Empty;
    public decimal? BeforeQuantity { get; set; }
    public decimal? AfterQuantity { get; set; }
    public decimal? BeforeUnitPrice { get; set; }
    public decimal? AfterUnitPrice { get; set; }
    public decimal? BeforeTotal { get; set; }
    public decimal? AfterTotal { get; set; }
}

/// <summary>"Sebelum" selalu versi bernomor lebih kecil, "sesudah" versi bernomor lebih besar.</summary>
public sealed class NeedPlanVersionCompareResponse
{
    public Guid BeforeId { get; set; }
    public int BeforeVersionNo { get; set; }

    /// <summary>Null bila angka versi itu tertutup bagi pembaca (PBJ-DEC-101).</summary>
    public decimal? BeforeTotal { get; set; }
    public Guid AfterId { get; set; }
    public int AfterVersionNo { get; set; }
    public decimal? AfterTotal { get; set; }
    public string? RevisionReason { get; set; }
    public List<NeedPlanVersionCompareLine> Lines { get; set; } = new();
}

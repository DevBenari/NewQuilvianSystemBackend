using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Request.DTOs;

// =====================================================================================
// BE-PBJ-006 — DTO permintaan pengadaan (PBJ-PP-API 1.1 bagian Purchase Request).
// Angka hasil hitungan (total, pembagian rencana, kebutuhan beli) hanya diisi server.
// =====================================================================================

public sealed class PurchaseRequestQuery
{
    /// <summary>Cari nomor PR.</summary>
    public string? Search { get; set; }
    public string? Status { get; set; }
    public Guid? DepartmentId { get; set; }
    public int? FiscalYear { get; set; }
    public string? UrgencyLevel { get; set; }
    public bool? IsOutOfPlan { get; set; }
    public bool? IsOverBudget { get; set; }

    /// <summary>true = hanya PR yang dibuat pengguna login ("PR saya").</summary>
    public bool? MineOnly { get; set; }

    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    public string SortBy { get; set; } = "createdAt";
    public string SortDirection { get; set; } = "desc";
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

public sealed class PurchaseRequestLineRequest
{
    [Required] public Guid ItemId { get; set; }
    [MaxLength(1000)] public string? Specification { get; set; }
    public decimal RequestedQuantity { get; set; }
    public decimal EstimatedUnitPrice { get; set; }
    public Guid? NeedPlanLineKey { get; set; }
    [MaxLength(1000)] public string? OutOfPlanReason { get; set; }
}

/// <summary>Isi draf PR. Nomor PR dan seluruh angka hasil hitungan tidak dikirim klien.</summary>
public class CreatePurchaseRequestRequest
{
    [Required] public Guid DepartmentId { get; set; }
    [Range(2000, 2100)] public int FiscalYear { get; set; }
    [Required] public Guid FundSourceId { get; set; }
    public DateOnly NeededByDate { get; set; }
    [Required, MaxLength(20)] public string UrgencyLevel { get; set; } = "NORMAL";
    [MaxLength(1000)] public string? UrgencyReason { get; set; }
    public DateOnly? UrgencyDeadline { get; set; }
    [MaxLength(2000)] public string? Justification { get; set; }
    public List<PurchaseRequestLineRequest> Lines { get; set; } = new();
}

public sealed class UpdatePurchaseRequestRequest : CreatePurchaseRequestRequest
{
    /// <summary>Versi data yang terakhir dibaca klien; selisih → 409 PBJ-VAL-090.</summary>
    [Required] public Guid ExpectedRowVersion { get; set; }
}

public sealed class PurchaseRequestLineResponse
{
    public Guid Id { get; set; }
    public int LineNo { get; set; }
    public Guid ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string ProcurementTypeCode { get; set; } = string.Empty;
    public Guid ItemCategoryId { get; set; }
    public string ItemCategoryName { get; set; } = string.Empty;
    public string MeasurementName { get; set; } = string.Empty;

    /// <summary>Satuan boleh pecahan (<c>MstMeasurement.IsDecimalAllowed</c>); baca saja, untuk aturan isian layar (PBJ-VAL-003).</summary>
    public bool IsDecimalAllowed { get; set; }

    public string? Specification { get; set; }
    public decimal RequestedQuantity { get; set; }
    public decimal EstimatedUnitPrice { get; set; }
    public decimal RequestedAmount { get; set; }
    public Guid? NeedPlanLineKey { get; set; }
    public decimal InPlanQuantity { get; set; }
    public decimal OutOfPlanQuantity { get; set; }
    public string? OutOfPlanReason { get; set; }
    public decimal? StockAvailableQuantity { get; set; }
    public decimal? StockFulfilledQuantity { get; set; }
    public string? StockSourceNote { get; set; }
    public DateTimeOffset? StockCheckedAt { get; set; }
    public decimal PurchaseQuantity { get; set; }
    public decimal PurchaseAmount { get; set; }

    /// <summary>Paket yang memuat baris ini; <c>null</c> = belum dipaketkan (BE-PBJ-PS-003, aditif). Nomor dan status paket dibaca dari <c>/procurement-packages/request-summary</c>.</summary>
    public Guid? PackageId { get; set; }
}

public sealed class PurchaseRequestResponse
{
    public Guid Id { get; set; }
    public string? RequestNumber { get; set; }
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public Guid RequesterUserId { get; set; }
    public string? RequesterName { get; set; }
    public int FiscalYear { get; set; }
    public Guid FundSourceId { get; set; }
    public string FundSourceName { get; set; } = string.Empty;
    public DateOnly NeededByDate { get; set; }
    public string UrgencyLevel { get; set; } = string.Empty;
    public string? UrgencyReason { get; set; }
    public DateOnly? UrgencyDeadline { get; set; }
    public string Justification { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool IsOutOfPlan { get; set; }
    public decimal RequestedTotal { get; set; }
    public decimal PurchaseTotal { get; set; }
    public bool IsOverBudget { get; set; }
    public decimal OverBudgetAmount { get; set; }
    public int SubmissionCount { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public DateTimeOffset? VerifiedAt { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
    public Guid? WorkflowInstanceId { get; set; }
    public string? CancelReason { get; set; }
    public Guid RowVersion { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }

    /// <summary>Aksi yang boleh dilakukan pengguna login saat ini (untuk menyembunyikan tombol).</summary>
    public bool CanEdit { get; set; }

    /// <summary>Pembuat PR dan status <c>DRAFT</c>/<c>RETURNED</c> (BE-PBJ-007).</summary>
    public bool CanSubmit { get; set; }

    /// <summary>Pembuat PR dan status <c>DRAFT</c>/<c>SUBMITTED</c>/<c>RETURNED</c>.</summary>
    public bool CanCancel { get; set; }

    /// <summary>Pembuat PR dan status <c>PENDING_APPROVAL</c>: tarik dari persetujuan.</summary>
    public bool CanWithdraw { get; set; }

    /// <summary>Status <c>SUBMITTED</c> dan pengguna bukan pengusul (verifikator ≠ pengusul, BE-PBJ-008).</summary>
    public bool CanVerify { get; set; }

    /// <summary>Status <c>APPROVED</c> dan belum masuk paket (BE-PBJ-008).</summary>
    public bool CanCancelApproved { get; set; }

    public DateTimeOffset? ClosedAt { get; set; }
    public Guid? VerifiedByUserId { get; set; }
    public string? VerifiedByName { get; set; }

    public List<PurchaseRequestLineResponse> Lines { get; set; } = new();
}

public sealed class PurchaseRequestListItem
{
    public Guid Id { get; set; }
    public string? RequestNumber { get; set; }
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public Guid RequesterUserId { get; set; }
    public string? RequesterName { get; set; }
    public int FiscalYear { get; set; }
    public DateOnly NeededByDate { get; set; }
    public string UrgencyLevel { get; set; } = string.Empty;
    public DateOnly? UrgencyDeadline { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsOutOfPlan { get; set; }
    public bool IsOverBudget { get; set; }
    public decimal RequestedTotal { get; set; }
    public decimal PurchaseTotal { get; set; }
    public int LineCount { get; set; }

    /// <summary>Aksi terakhir pada riwayat dokumen (layar Riwayat Pengajuan); hanya baca.</summary>
    public string? LastActionCode { get; set; }
    public DateTimeOffset? LastActionAt { get; set; }
    public string? LastActorName { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public DateTime CreateDateTime { get; set; }
}

public sealed class PurchaseRequestStatusCount
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public sealed class PurchaseRequestSummaryResponse
{
    public int Total { get; set; }
    public int Urgent { get; set; }
    public int OutOfPlan { get; set; }
    public int OverBudget { get; set; }
    public List<PurchaseRequestStatusCount> ByStatus { get; set; } = new();
}

public sealed class PurchaseRequestOptionValue
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public sealed class PurchaseRequestFilterMetadataResponse
{
    public List<ProcurementPeriodOptionResponse> CustomPeriods { get; set; } = ProcurementPeriodOptionResponse.Defaults();
    public PurchaseRequestQuery DefaultFilter { get; set; } = new();
    public List<PurchaseRequestOptionValue> StatusOptions { get; set; } = new();
    public List<PurchaseRequestOptionValue> UrgencyOptions { get; set; } = new();
    public List<PurchaseRequestOptionValue> SortOptions { get; set; } = new();
    public List<string> SortDirections { get; set; } = ["asc", "desc"];
    public List<int> PageSizeOptions { get; set; } = [10, 25, 50, 100];
    public string DateFormat { get; set; } = "yyyy-MM-dd";
    public string ResetButtonLabel { get; set; } = "Atur ulang";
}

// =====================================================================================
// BE-PBJ-007 — aksi ajukan, batal, tarik, dan pilihan baris rencana.
// =====================================================================================

/// <summary>
/// Isi aksi batal/tarik. Alasan wajib bila PR sudah bernomor atau sedang menunggu persetujuan
/// (PBJ-VAL-030).
/// </summary>
public sealed class CancelPurchaseRequestRequest
{
    [MaxLength(1000)] public string? Reason { get; set; }
}

public sealed class PlanLineOptionsQuery
{
    [Required] public Guid DepartmentId { get; set; }
    [Range(2000, 2100)] public int FiscalYear { get; set; }
    public Guid? ItemId { get; set; }
}

/// <summary>Satu baris rencana berlaku beserta sisanya untuk PR. Sisa dihitung server.</summary>
public sealed class PlanLineQuotaResponse
{
    public Guid LineKey { get; set; }
    public Guid NeedPlanId { get; set; }
    public string? PlanNumber { get; set; }
    public int VersionNo { get; set; }
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public Guid ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string MeasurementName { get; set; } = string.Empty;
    public decimal PlannedQuantity { get; set; }
    public decimal UsedQuantity { get; set; }
    public decimal RemainingQuantity { get; set; }
    public decimal EstimatedUnitPrice { get; set; }
}

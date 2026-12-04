using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.DTOs;

// =====================================================================================
// BE-PBJ-PS-013 — penetapan penyedia dan komitmen pagu (PBJ-PS-API 1.0 §Package Award; PBJ-PS-STATE 1.1 bagian 4).
//
// Harga (PBJ-DEC-079, PBJ-PS-PERM bagian 3 catatan Keuangan): nilai penetapan (awardTotal) dan komitmen pagu tampil bagi
// pemegang ProcurementPackageAward : Read; HPS dan harga per vendor di peringkat tersimpan null tanpa
// ProcurementPackage : ReadPrice.
// =====================================================================================

/// <summary>Saringan daftar penetapan: status, tahun anggaran, periode, cari nomor/judul paket atau vendor.</summary>
public sealed class AwardQuery
{
    public string? Search { get; set; }
    public string? Status { get; set; }
    public int? FiscalYear { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>
/// Ajukan penetapan (<c>POST /procurement-package-awards</c>). Alasan wajib hanya bila kondisinya berlaku: melebihi HPS
/// (PBJ-DEC-073), bukan terendah (PBJ-DEC-085), vendor Dibatasi (PBJ-DEC-047). Contoh:
/// <c>{ "packageId": "…", "quotationId": "…", "nonLowestReason": "Garansi 3 tahun, pesaing 1 tahun." }</c>.
/// </summary>
public sealed class SubmitAwardRequest
{
    public Guid PackageId { get; set; }
    public Guid QuotationId { get; set; }
    [MaxLength(500)] public string? NonLowestReason { get; set; }
    [MaxLength(500)] public string? OverHpsReason { get; set; }
    [MaxLength(500)] public string? RestrictedReason { get; set; }
}

/// <summary>Ajukan ulang penetapan <c>RETURNED</c>; pilihan penawaran dan alasan boleh diubah.</summary>
public sealed class ResubmitAwardRequest
{
    public Guid QuotationId { get; set; }
    [MaxLength(500)] public string? NonLowestReason { get; set; }
    [MaxLength(500)] public string? OverHpsReason { get; set; }
    [MaxLength(500)] public string? RestrictedReason { get; set; }
    public Guid ExpectedRowVersion { get; set; }
}

public sealed class WithdrawAwardRequest
{
    public Guid ExpectedRowVersion { get; set; }
    [MaxLength(500)] public string? Reason { get; set; }
}

/// <summary>Cabut penetapan yang disetujui sebelum nomor PO dicatat (PBJ-DEC-093); alasan wajib.</summary>
public sealed class RevokeAwardRequest
{
    public Guid ExpectedRowVersion { get; set; }
    [MaxLength(500)] public string? Reason { get; set; }
}

/// <summary>Satu baris peringkat yang dibekukan saat penetapan diajukan (<c>RankingSnapshotJson</c>).</summary>
public sealed class AwardRankingEntry
{
    public Guid QuotationId { get; set; }
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public bool IsValid { get; set; }
    public string EvaluationStatus { get; set; } = string.Empty;
    public bool IsEligible { get; set; }
    public bool IsRankable { get; set; }
    public decimal? TotalAmount { get; set; }
    public int? Rank { get; set; }
    public bool IsSelected { get; set; }
}

/// <summary>Komitmen pagu dari penetapan ini per garis pagu. Contoh: IGD · Operasional · Alat Kesehatan 2027 Rp 27.500.000.</summary>
public sealed class AwardCommitmentResponse
{
    public Guid Id { get; set; }
    public Guid BudgetLineageKey { get; set; }
    public string? DepartmentName { get; set; }
    public string? FundSourceName { get; set; }
    public string? ItemCategoryName { get; set; }
    public int? FiscalYear { get; set; }
    public decimal Amount { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset? ReleasedAt { get; set; }
}

public sealed class AwardListItem
{
    public Guid Id { get; set; }
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;

    /// <summary>Nilai penetapan termasuk PPN; tampil bagi pemegang <c>ProcurementPackageAward : Read</c>.</summary>
    public decimal AwardTotal { get; set; }
    public bool IsOverHps { get; set; }
    public bool IsLowest { get; set; }
    public bool IsRestrictedVendor { get; set; }
    public int SubmissionCount { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
    public DateTime CreateDateTime { get; set; }
}

/// <summary>
/// Detail penetapan. <see cref="ApplyError"/> terisi bila <c>Wfl</c> sudah menyetujui tetapi penetapan belum dapat diterapkan
/// (mis. garis pagu belum ada, PBJ-DEC-094); setelah penyebabnya diperbaiki, panggil <c>POST /{id}/workflow/synchronize</c>.
/// </summary>
public sealed class AwardResponse
{
    public Guid Id { get; set; }
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string PackageStatus { get; set; } = string.Empty;
    public string PackageStatusLabel { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public string? PurchaseOrderNumber { get; set; }
    public Guid QuotationId { get; set; }
    public string? RfqNumber { get; set; }
    public Guid SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public decimal AwardTotal { get; set; }
    public decimal? HpsTotalSnapshot { get; set; }
    public bool IsOverHps { get; set; }
    public string? OverHpsReason { get; set; }
    public bool IsLowest { get; set; }
    public string? NonLowestReason { get; set; }
    public bool IsRestrictedVendor { get; set; }
    public string? RestrictedReason { get; set; }
    public List<AwardRankingEntry> Ranking { get; set; } = new();
    public Guid? WorkflowInstanceId { get; set; }
    public string? WorkflowStatus { get; set; }
    public int SubmissionCount { get; set; }
    public DateTimeOffset? SubmittedAt { get; set; }
    public DateTimeOffset? ApprovedAt { get; set; }
    public DateTimeOffset? RevokedAt { get; set; }
    public string? RevokeReason { get; set; }
    public string? NotAppliedReason { get; set; }
    public string? ApplyError { get; set; }
    public Guid SubmittedByUserId { get; set; }
    public string? SubmittedByName { get; set; }
    public List<AwardCommitmentResponse> Commitments { get; set; } = new();
    public bool CanViewPrice { get; set; }
    public Guid RowVersion { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }
}

/// <summary>Ringkasan penetapan terakhir pada detail paket (arsitektur <c>PackageResponse</c> "penetapan aktif").</summary>
public sealed class PackageAwardSummaryResponse
{
    public Guid Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public decimal? AwardTotal { get; set; }
}

/// <summary>
/// Pratinjau komitmen penetapan sesudah nilai per barang berubah (BE-PBJ-PS-017; PBJ-PS-INT 1.2; PBJ-DEC-116, 137). Bukan DTO
/// endpoint: dipakai service addendum <c>kontrak-pelaksanaan</c>. Contoh: addendum +10% kursi roda → IGD Rp 27.500.000 menjadi
/// Rp 30.250.000; sisa pagu IGD Rp 1.000.000 → kenaikan Rp 2.750.000 melewati sisa, <c>ExceedsAny = true</c>.
/// </summary>
public sealed class CommitmentReallocationPreview
{
    public Guid AwardId { get; set; }
    public decimal CurrentTotal { get; set; }
    public decimal NewTotal { get; set; }
    public List<CommitmentReallocationLine> Lines { get; set; } = new();

    /// <summary>Sekurang-kurangnya satu garis pagu terlewati (PBJ-DEC-137: cukup satu garis).</summary>
    public bool ExceedsAny { get; set; }
}

/// <summary>Satu garis pagu (tahun, unit, kategori, sumber dana) pada pratinjau komitmen.</summary>
public sealed class CommitmentReallocationLine
{
    public int FiscalYear { get; set; }
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public Guid ItemCategoryId { get; set; }
    public string ItemCategoryName { get; set; } = string.Empty;
    public Guid FundSourceId { get; set; }
    public string FundSourceName { get; set; } = string.Empty;

    /// <summary><c>false</c> bila garis pagu berlaku belum ada; realokasi akan gagal sampai pagu disusun (pola PBJ-DEC-094).</summary>
    public bool HasBudgetLine { get; set; }

    /// <summary>Komitmen aktif penetapan ini pada garis tersebut sekarang.</summary>
    public decimal CurrentAmount { get; set; }
    public decimal NewAmount { get; set; }

    /// <summary>Sisa pagu garis sesudah seluruh komitmen aktif, termasuk komitmen penetapan ini (0 bila garis belum ada).</summary>
    public decimal RemainingBudget { get; set; }

    /// <summary>Kenaikan (<c>NewAmount − CurrentAmount</c>) lebih besar dari <see cref="RemainingBudget"/>.</summary>
    public bool Exceeds { get; set; }
}

/// <summary>Metadata saringan daftar penetapan.</summary>
public sealed class AwardFilterMetadataResponse
{
    public List<ProcurementPeriodOptionResponse> CustomPeriods { get; set; } = ProcurementPeriodOptionResponse.Defaults();
    public List<PackageOptionValue> StatusOptions { get; set; } = new();
    public List<int> FiscalYearOptions { get; set; } = new();
    public List<int> PageSizeOptions { get; set; } = [10, 25, 50, 100];
}

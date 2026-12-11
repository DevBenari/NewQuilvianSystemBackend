using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.DTOs;

// =====================================================================================
// BE-PBJ-PS-009 — RFQ (PBJ-PS-API 1.0 §Procurement RFQ; PBJ-PS-STATE 1.1 bagian 2).
//
// RFQ tidak memuat harga sama sekali: HPS tidak pernah dikirim ke vendor (PBJ-DEC-087), dan harga penawaran dibaca lewat
// /procurement-quotations (BE-PBJ-PS-010). Waktu dikirim sebagai saat UTC; nilai tanpa zona waktu dibaca sebagai jam
// dinding WIB (NFR-005). Contoh: "2027-04-10T16:00:00" dan "2027-04-10T16:00:00+07:00" sama-sama 10-04-2027 16.00 WIB.
// =====================================================================================

/// <summary>
/// Saringan daftar RFQ (<c>GET /procurement-rfqs</c>; PBJ-DEC-055). Contoh: status <c>SENT</c>, paket PKT-000012, dibuat
/// bulan ini.
/// </summary>
public sealed class RfqQuery
{
    /// <summary>Cari di nomor RFQ, nomor paket, dan judul paket.</summary>
    public string? Search { get; set; }
    public string? Status { get; set; }
    public Guid? PackageId { get; set; }
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    public string SortBy { get; set; } = "createdAt";
    public string SortDirection { get; set; } = "desc";
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

public sealed class RfqFilterMetadataResponse
{
    public List<ProcurementPeriodOptionResponse> CustomPeriods { get; set; } = ProcurementPeriodOptionResponse.Defaults();
    public RfqQuery DefaultFilter { get; set; } = new();
    public List<PackageOptionValue> StatusOptions { get; set; } = new();
    public List<PackageOptionValue> SortOptions { get; set; } = new();
    public List<string> SortDirections { get; set; } = ["asc", "desc"];
    public List<int> PageSizeOptions { get; set; } = [10, 25, 50, 100];
    public string DateFormat { get; set; } = "yyyy-MM-dd";
    public string ResetButtonLabel { get; set; } = "Atur ulang";
}

/// <summary>Satu baris daftar RFQ. Contoh: RFQ-000007, PKT-000012 "Kursi Roda 2027", Terkirim, 3 undangan, batas 10-04-2027 16.00.</summary>
public sealed class RfqListItem
{
    public Guid Id { get; set; }
    public string? RfqNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public DateTimeOffset Deadline { get; set; }
    public DateTimeOffset? SentAt { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
    public int ExtensionCount { get; set; }
    public int InvitationCount { get; set; }
    public int QuotationCount { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }
}

/// <summary>
/// Vendor yang layak untuk <b>semua</b> kategori barang paket (PBJ-ASM-006). Vendor Dibatasi tetap tampil dengan
/// <see cref="IsRestricted"/> dan wajib diberi alasan saat diundang (PBJ-DEC-047). Contoh: PT Sehat Medika, layak untuk
/// Alat Kesehatan dan Umum, peringatan "Dokumen wajib Izin Distribusi Alkes berakhir dalam 20 hari (17-12-2026)."
/// </summary>
public sealed class EligibleVendorResponse
{
    public Guid SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public bool IsEligible { get; set; } = true;
    public bool IsRestricted { get; set; }
    public List<string> Warnings { get; set; } = new();
}

/// <summary>Satu vendor yang diundang. <see cref="RestrictedReason"/> wajib bila vendor sedang Dibatasi.</summary>
public sealed class RfqInvitationRequest
{
    public Guid SupplierId { get; set; }
    [MaxLength(500)] public string? RestrictedReason { get; set; }
}

/// <summary>
/// Buat RFQ draf (<c>POST /procurement-rfqs</c>). Paket wajib <c>READY_FOR_RFQ</c>. Contoh:
/// <c>{ "packageId": "…", "deadline": "2027-04-10T16:00:00+07:00", "invitations": [{ "supplierId": "…" }] }</c>.
/// </summary>
public sealed class CreateRfqRequest
{
    public Guid PackageId { get; set; }

    /// <summary>Batas waktu penawaran; tanpa zona waktu dibaca WIB. Diperiksa harus di masa depan saat dikirim.</summary>
    public DateTime? Deadline { get; set; }

    public List<RfqInvitationRequest> Invitations { get; set; } = new();
}

/// <summary>Ubah RFQ draf: batas waktu dan seluruh daftar undangan (yang tidak disebut dilepas).</summary>
public sealed class UpdateRfqRequest
{
    public DateTime? Deadline { get; set; }
    public List<RfqInvitationRequest> Invitations { get; set; } = new();
    public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Kirim RFQ dan tutup penerimaan: cukup versi data yang dilihat pengguna.</summary>
public sealed class RfqStatusActionRequest
{
    public Guid ExpectedRowVersion { get; set; }
}

/// <summary>
/// Perpanjang batas waktu sebelum lewat (PBJ-DEC-081). Contoh: 10-04-2027 16.00 → 12-04-2027 16.00, alasan "libur nasional".
/// </summary>
public sealed class ExtendRfqDeadlineRequest
{
    public DateTime? NewDeadline { get; set; }
    [MaxLength(500)] public string? Reason { get; set; }
    public Guid ExpectedRowVersion { get; set; }
}

/// <summary>Nyatakan RFQ gagal (PBJ-DEC-075). Contoh alasan: "Penawaran sah 2 dari minimum 3."</summary>
public sealed class FailRfqRequest
{
    [MaxLength(500)] public string? Reason { get; set; }
    public Guid ExpectedRowVersion { get; set; }
}

public sealed class RfqInvitationResponse
{
    public Guid Id { get; set; }
    public Guid SupplierId { get; set; }
    public string SupplierCode { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public bool WasRestricted { get; set; }
    public string? RestrictedReason { get; set; }

    /// <summary>Vendor ini sudah punya catatan penawaran <c>RECORDED</c> pada RFQ ini.</summary>
    public bool HasQuotation { get; set; }
    public DateTime InvitedAt { get; set; }
}

/// <summary>Ringkasan penawaran pada detail RFQ, tanpa harga. Harga dibaca lewat <c>/procurement-quotations</c>.</summary>
public sealed class RfqQuotationSummaryResponse
{
    public Guid Id { get; set; }
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public DateTimeOffset ReceivedAt { get; set; }
    public bool IsLate { get; set; }
    public bool IsComplete { get; set; }
    public string Status { get; set; } = string.Empty;
}

/// <summary>
/// Detail RFQ. Contoh: RFQ-000007 Terkirim 01-04-2027, batas 12-04-2027 16.00 (diperpanjang 1 kali), tiga undangan, satu
/// sudah membalas.
/// </summary>
public sealed class RfqResponse
{
    public Guid Id { get; set; }
    public string? RfqNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public Guid PackageId { get; set; }
    public string? PackageNumber { get; set; }
    public string PackageTitle { get; set; } = string.Empty;
    public string PackageStatus { get; set; } = string.Empty;
    public string PackageStatusLabel { get; set; } = string.Empty;
    public DateTimeOffset Deadline { get; set; }
    public DateTimeOffset? SentAt { get; set; }
    public int ExtensionCount { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }
    public string? FailureReason { get; set; }
    public Guid? InheritedFromRfqId { get; set; }

    /// <summary>Batas waktu sudah lewat menurut jam server.</summary>
    public bool IsDeadlinePassed { get; set; }
    public Guid RowVersion { get; set; }
    public List<RfqInvitationResponse> Invitations { get; set; } = new();
    public List<RfqQuotationSummaryResponse> Quotations { get; set; } = new();
    public DateTime CreateDateTime { get; set; }
    public DateTime? UpdateDateTime { get; set; }
}

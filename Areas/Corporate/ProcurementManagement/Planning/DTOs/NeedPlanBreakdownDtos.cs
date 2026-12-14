using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Planning.DTOs;

// =====================================================================================
// BE-PBJ-016 — rincian Rencana Kebutuhan Tahunan per bagian dan per baris
// (PBJ-PP-API 1.6 Amendment 1.6; PBJ-DEC-145..147). Seluruh angka dan status diturunkan server.
// =====================================================================================

/// <summary>
/// Saringan <c>GET /need-plans/units</c>, <c>/lines</c>, dan <c>/lines/summary</c>. Nilai <see cref="NeedType"/> atau
/// <see cref="Status"/> di luar daftar → 400.
/// </summary>
/// <remarks>
/// Pada <c>/units</c>: <see cref="NeedType"/> diabaikan, <see cref="Search"/> mencari nama bagian, <see cref="NeededMonth"/>
/// menyaring baris yang dihitung, dan <see cref="Status"/> memilih bagian yang punya sekurang-kurangnya satu baris
/// berkelompok status itu. Pada <c>/lines/summary</c> halaman diabaikan.
/// </remarks>
public sealed class NeedPlanBreakdownQuery
{
    [Range(2000, 2100)] public int? FiscalYear { get; set; }

    /// <summary>Bulan kebutuhan baris, 1 (Januari) sampai 12 (Desember).</summary>
    [Range(1, 12)] public int? NeededMonth { get; set; }

    public Guid? DepartmentId { get; set; }

    /// <summary><c>GOODS</c> (Barang) atau <c>SERVICE</c> (Jasa) menurut jenis pengadaan barang; kosong = semua.</summary>
    [RegularExpression("^(?i:GOODS|SERVICE)$", ErrorMessage = "Jenis kebutuhan harus GOODS atau SERVICE.")]
    public string? NeedType { get; set; }

    /// <summary>Kelompok status baris: <c>APPROVED</c>, <c>PENDING</c>, atau <c>HISTORY</c>; kosong = semua.</summary>
    [RegularExpression("^(?i:APPROVED|PENDING|HISTORY)$", ErrorMessage = "Status harus APPROVED, PENDING, atau HISTORY.")]
    public string? Status { get; set; }

    /// <summary><c>/lines</c>: nama atau kode barang. <c>/units</c>: nama bagian.</summary>
    [MaxLength(100)] public string? Search { get; set; }

    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>Satu baris tab Ringkasan Per Bagian: satu bagian × tahun anggaran.</summary>
public sealed class NeedPlanUnitSummaryItem
{
    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int FiscalYear { get; set; }

    /// <summary>Tanggal dibuat versi pertama rencana bagian itu pada tahun tersebut.</summary>
    public DateTime FirstCreatedAt { get; set; }

    public int GoodsItemCount { get; set; }
    public int ServiceItemCount { get; set; }
    public int TotalItemCount { get; set; }
    public int ApprovedCount { get; set; }
    public int PendingCount { get; set; }
    public int HistoryCount { get; set; }

    /// <summary>Jumlah total baris berkelompok <c>APPROVED</c>; <c>null</c> bila angka tertutup bagi pembaca.</summary>
    public decimal? ApprovedTotal { get; set; }

    /// <summary>Versi terbaru yang boleh dibaca — tujuan tombol Buka Dokumen.</summary>
    public Guid LatestPlanId { get; set; }
    public string? LatestPlanNumber { get; set; }
    public int LatestVersionNo { get; set; }
    public string LatestStatus { get; set; } = string.Empty;
    public string LatestStatusLabel { get; set; } = string.Empty;

    public bool ValuesVisible { get; set; } = true;
}

/// <summary>Satu barang/jasa per kunci baris (<c>LineKey</c>) lintas versi, dengan status turunan PBJ-DEC-146.</summary>
public sealed class NeedPlanBreakdownLineItem
{
    public Guid LineKey { get; set; }

    /// <summary>Versi sumber angka dan nama barang.</summary>
    public Guid NeedPlanId { get; set; }
    public string? PlanNumber { get; set; }

    /// <summary>Urutan baris pada versi sumber (urut kode barang, mulai 1).</summary>
    public int LineNo { get; set; }

    public Guid DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int FiscalYear { get; set; }
    public Guid ItemId { get; set; }
    public string ItemCode { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string NeedType { get; set; } = string.Empty;
    public string NeedTypeLabel { get; set; } = string.Empty;
    public string? MeasurementName { get; set; }

    /// <summary>Hanya baris berkelompok <c>APPROVED</c> yang membawa angka.</summary>
    public decimal? ApprovedQuantity { get; set; }
    public decimal? ApprovedTotal { get; set; }

    public string LineStatus { get; set; } = string.Empty;
    public string LineStatusLabel { get; set; } = string.Empty;
    public string StatusGroup { get; set; } = string.Empty;

    /// <summary><c>null</c> bila baris bukan <c>APPROVED</c>.</summary>
    public string? ProgressStatus { get; set; }
    public string? ProgressStatusLabel { get; set; }

    public int? NeededMonth { get; set; }
    public string? FundSourceName { get; set; }

    /// <summary>Alasan koreksi Keuangan terakhir untuk baris ini pada versi sumber ("catatan pembahasan").</summary>
    public string? DiscussionNote { get; set; }

    /// <summary>Tanggal dibuat versi pertama yang memuat baris ini.</summary>
    public DateTime FirstCreatedAt { get; set; }

    public bool ValuesVisible { get; set; } = true;
}

/// <summary>Hitungan dan total seluruh baris yang lolos saringan, bukan hanya satu halaman.</summary>
public sealed class NeedPlanBreakdownSummaryResponse
{
    public int TotalCount { get; set; }
    public int ApprovedCount { get; set; }
    public int PendingCount { get; set; }
    public int HistoryCount { get; set; }

    /// <summary><c>null</c> bila salah satu baris disetujui tertutup bagi pembaca.</summary>
    public decimal? ApprovedTotal { get; set; }

    public bool ValuesVisible { get; set; } = true;
}

/// <summary>Kode status turunan baris rencana (PBJ-DEC-146, PBJ-DEC-147) beserta labelnya.</summary>
public static class NeedPlanBreakdownStatuses
{
    public const string ApprovedFull = "APPROVED_FULL";
    public const string ApprovedAdjusted = "APPROVED_ADJUSTED";
    public const string Pending = "PENDING";
    public const string NotApproved = "NOT_APPROVED";
    public const string RemovedInRevision = "REMOVED_IN_REVISION";

    public static readonly IReadOnlyDictionary<string, string> Labels = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [ApprovedFull] = "Disetujui penuh",
        [ApprovedAdjusted] = "Disetujui dengan penyesuaian",
        [Pending] = "Menunggu persetujuan",
        [NotApproved] = "Tidak disetujui",
        [RemovedInRevision] = "Dihapus pada revisi"
    };

    /// <summary>Kelompok status untuk saringan dan hitungan.</summary>
    public static class Groups
    {
        public const string Approved = "APPROVED";
        public const string Pending = "PENDING";
        public const string History = "HISTORY";
    }

    public static string GroupOf(string lineStatus) => lineStatus switch
    {
        ApprovedFull or ApprovedAdjusted => Groups.Approved,
        Pending => Groups.Pending,
        _ => Groups.History
    };

    /// <summary>Progres pengadaan baris disetujui: pemakaian PR ditambah alokasi rencana paket terhadap kuantitas disetujui.</summary>
    public static class Progress
    {
        public const string NotStarted = "NOT_STARTED";
        public const string Partial = "PARTIAL";
        public const string Completed = "COMPLETED";

        public static readonly IReadOnlyDictionary<string, string> Labels = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [NotStarted] = "Belum diproses",
            [Partial] = "Sebagian diproses",
            [Completed] = "Seluruhnya diproses"
        };
    }

    /// <summary>Jenis kebutuhan dari <c>MstProcurementType.IsGoods</c>.</summary>
    public static class NeedTypes
    {
        public const string Goods = "GOODS";
        public const string Service = "SERVICE";

        public static string LabelOf(string needType) => needType == Goods ? "Barang" : "Jasa";
    }
}

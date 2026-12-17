namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Options;

/// <summary>
/// Konfigurasi <c>CustomerRelationshipManagement:Scheduler</c> (<c>BE-CRM-104</c>, <c>02-backend-architecture.md</c> 24.6).
/// </summary>
public sealed class CrmSchedulerOptions
{
    public const string SectionName = "CustomerRelationshipManagement:Scheduler";

    public const int MinIntervalMinutes = 1;
    public const int MaxIntervalMinutes = 60;
    public const int MaxReadOverlapMinutes = 120;

    /// <summary>
    /// Bawaan menyala. Dimatikan hanya untuk mundur dari modul (bagian 28: "mematikan menu dan scheduler")
    /// atau bila instance lain yang menjalankannya.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Jeda antarputaran dalam menit, 1–60 (bawaan 5). Nilai di luar rentang dipotong ke batasnya.</summary>
    public int IntervalMinutes { get; set; } = 5;

    /// <summary>
    /// Tumpang-tindih baca ulang dalam menit (bawaan 10, <c>INT-12</c>): data sumber dibaca sejak
    /// <c>LastProcessedAt − ReadOverlapMinutes</c> agar transaksi yang tercatat terlambat tidak terlewat.
    /// Aman karena setiap langkah memakai kunci kejadian unik.
    /// </summary>
    public int ReadOverlapMinutes { get; set; } = 10;

    public TimeSpan ResolveInterval() =>
        TimeSpan.FromMinutes(Math.Clamp(IntervalMinutes, MinIntervalMinutes, MaxIntervalMinutes));

    public TimeSpan ResolveReadOverlap() =>
        TimeSpan.FromMinutes(Math.Clamp(ReadOverlapMinutes, 0, MaxReadOverlapMinutes));
}

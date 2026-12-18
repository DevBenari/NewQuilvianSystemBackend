namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>
/// Konversi waktu CRM (<c>NFR-015</c>): disimpan UTC, dihitung dalam WIB untuk batas hari, jendela
/// kirim, dan target. WIB = UTC+7 tetap; Indonesia tidak memakai waktu musim panas, sehingga offset
/// tetap aman dan tidak bergantung pada basis data zona waktu sistem operasi.
/// </summary>
public static class CrmTime
{
    public static readonly TimeSpan WibOffset = TimeSpan.FromHours(7);

    /// <summary>Waktu apa pun dinormalkan ke UTC. <c>Unspecified</c> dianggap sudah UTC (pola Npgsql/SQLite).</summary>
    public static DateTime ToUtc(DateTime value) =>
        value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };

    /// <summary>Tanggal kalender WIB dari waktu UTC.</summary>
    public static DateOnly WibDate(DateTime utc) => DateOnly.FromDateTime(ToUtc(utc).Add(WibOffset));

    /// <summary>Waktu jam dinding WIB pada tanggal tertentu, dikembalikan sebagai UTC.</summary>
    public static DateTime WibToUtc(DateOnly date, TimeOnly time) =>
        DateTime.SpecifyKind(date.ToDateTime(time).Subtract(WibOffset), DateTimeKind.Utc);

    /// <summary>Akhir hari WIB (23.59.59) pada tanggal tertentu, dikembalikan sebagai UTC.</summary>
    public static DateTime EndOfWibDayUtc(DateOnly date) => WibToUtc(date, new TimeOnly(23, 59, 59));
}

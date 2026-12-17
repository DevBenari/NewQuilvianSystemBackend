using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.AttendanceAndSchedule.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>
/// Hasil penambahan hari kerja.
/// </summary>
/// <param name="DueAtUtc">Akhir hari kerja ke-N, 23.59.59 WIB, sebagai UTC.</param>
/// <param name="CalendarMissing">
/// <c>true</c> bila tidak ada kalender kerja yang dapat dipakai, sehingga hanya Sabtu-Minggu yang
/// dikecualikan. Layar pengaturan menampilkannya sebagai peringatan (<c>DSN-CRM-17</c>, <c>INT-19</c>).
/// </param>
public sealed record CrmWorkingDayResult(DateTime DueAtUtc, bool CalendarMissing);

/// <summary>
/// Penghitung hari kerja CRM (<c>DC-26</c>, <c>FR-CRM-242</c>, <c>02-backend-architecture.md</c> 25.1).
///
/// <para>
/// <b>Aturan.</b> Hari kerja = Senin–Jumat yang bukan hari libur kalender kerja. Hari ke-1 adalah
/// hari kerja <b>sesudah</b> tanggal WIB waktu mulai, walaupun waktu mulai jatuh di hari kerja.
/// Hasilnya akhir hari kerja ke-N, 23.59.59 WIB.
/// </para>
///
/// <para>
/// <b>Kalender.</b> <c>MstCrmSetting.WorkCalendarId</c> bila diisi dan masih aktif; bila kosong,
/// seluruh kalender aktif bertanda <c>IsDefault</c> (kalender HR dibuat per tahun, sehingga target
/// yang melewati pergantian tahun tetap membaca libur tahun berikutnya). Tanpa kalender sama sekali,
/// hanya Sabtu-Minggu yang dikecualikan (<c>DSN-CRM-17</c>).
/// </para>
///
/// <para>
/// Contoh (<c>AT-83</c>): diterima Senin 14 Des 2026 10.00 WIB, 3 hari kerja → Kamis 17 Des 23.59.59
/// WIB; 7 hari kerja → Rabu 23 Des 23.59.59 WIB.
/// </para>
/// </summary>
public class CrmWorkingDayCalculator
{
    /// <summary>Batas pengaman: target CRM tidak pernah lebih dari setahun.</summary>
    public const int MaxWorkingDays = 260;

    /// <summary>Jangkauan baca libur. Lebih dari cukup untuk <see cref="MaxWorkingDays"/> plus libur panjang.</summary>
    private const int HolidayLookaheadDays = 450;

    private readonly ApplicationDbContext _dbContext;

    public CrmWorkingDayCalculator(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <summary>Menambah <paramref name="workingDays"/> hari kerja sejak <paramref name="fromUtc"/>.</summary>
    public async Task<CrmWorkingDayResult> AddWorkingDaysAsync(
        DateTime fromUtc,
        int workingDays,
        CancellationToken cancellationToken = default)
    {
        ValidateDays(workingDays);

        var startDate = CrmTime.WibDate(fromUtc);
        var (holidays, calendarMissing) = await LoadHolidaysAsync(startDate, cancellationToken);

        var dueDate = AddWorkingDays(startDate, workingDays, date => holidays.Any(h => h.Covers(date)));
        return new CrmWorkingDayResult(CrmTime.EndOfWibDayUtc(dueDate), calendarMissing);
    }

    /// <summary>
    /// Apakah ada kalender kerja yang dapat dipakai. Dipakai layar pengaturan untuk peringatan
    /// "Kalender bawaan tidak ada, hanya Sabtu-Minggu yang dikecualikan".
    /// </summary>
    public async Task<bool> HasUsableCalendarAsync(CancellationToken cancellationToken = default)
    {
        var calendarIds = await ResolveCalendarIdsAsync(cancellationToken);
        return calendarIds.Count > 0;
    }

    /// <summary>
    /// Inti hitungan tanpa basis data. Hari ke-1 = hari kerja pertama sesudah <paramref name="startDate"/>.
    /// </summary>
    public static DateOnly AddWorkingDays(DateOnly startDate, int workingDays, Func<DateOnly, bool> isHoliday)
    {
        ValidateDays(workingDays);
        ArgumentNullException.ThrowIfNull(isHoliday);

        var date = startDate;
        var counted = 0;
        while (counted < workingDays)
        {
            date = date.AddDays(1);
            if (IsWeekend(date) || isHoliday(date))
            {
                continue;
            }

            counted++;
        }

        return date;
    }

    public static bool IsWeekend(DateOnly date) =>
        date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

    private static void ValidateDays(int workingDays)
    {
        if (workingDays < 1 || workingDays > MaxWorkingDays)
        {
            throw new ArgumentOutOfRangeException(
                nameof(workingDays),
                workingDays,
                $"Jumlah hari kerja wajib 1–{MaxWorkingDays}.");
        }
    }

    private async Task<(List<HolidayRange> Holidays, bool CalendarMissing)> LoadHolidaysAsync(
        DateOnly startDate,
        CancellationToken cancellationToken)
    {
        var calendarIds = await ResolveCalendarIdsAsync(cancellationToken);
        if (calendarIds.Count == 0)
        {
            return ([], true);
        }

        // Tanggal libur HR disimpan sebagai tanggal kalender pada tengah malam UTC; yang dibandingkan
        // bagian tanggalnya saja. Libur berulang tahunan dibaca seluruhnya karena tanggal aslinya
        // bisa bertahun-tahun lalu.
        var from = startDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var until = startDate.AddDays(HolidayLookaheadDays).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

        var rows = await _dbContext.Set<MstHoliday>()
            .AsNoTracking()
            .Where(x =>
                calendarIds.Contains(x.WorkCalendarId) &&
                x.IsActive &&
                !x.IsDelete &&
                !x.IsCancel &&
                (x.IsRecurringAnnually || (x.EndDate >= from && x.StartDate <= until)))
            .Select(x => new { x.StartDate, x.EndDate, x.IsRecurringAnnually })
            .ToListAsync(cancellationToken);

        var holidays = rows
            .Select(x => new HolidayRange(
                DateOnly.FromDateTime(x.StartDate.Date),
                DateOnly.FromDateTime(x.EndDate.Date),
                x.IsRecurringAnnually))
            .ToList();

        return (holidays, false);
    }

    private async Task<List<Guid>> ResolveCalendarIdsAsync(CancellationToken cancellationToken)
    {
        var configuredId = await _dbContext.Set<MstCrmSetting>()
            .AsNoTracking()
            .Where(x => x.SettingCode == MstCrmSetting.DefaultSettingCode && !x.IsDelete)
            .Select(x => x.WorkCalendarId)
            .FirstOrDefaultAsync(cancellationToken);

        var calendars = _dbContext.Set<MstWorkCalendar>()
            .AsNoTracking()
            .Where(x => x.IsActive && !x.IsDelete && !x.IsCancel);

        if (configuredId is Guid id)
        {
            var configured = await calendars.Where(x => x.Id == id).Select(x => x.Id).ToListAsync(cancellationToken);
            if (configured.Count > 0)
            {
                return configured;
            }

            // Kalender pilihan sudah dinonaktifkan: jatuh ke kalender bawaan, bukan ke "tanpa libur".
        }

        return await calendars.Where(x => x.IsDefault).Select(x => x.Id).ToListAsync(cancellationToken);
    }

    /// <summary>Satu rentang libur; logika berulang tahunan sama dengan resolver jadwal HR.</summary>
    private sealed record HolidayRange(DateOnly Start, DateOnly End, bool IsRecurringAnnually)
    {
        public bool Covers(DateOnly date)
        {
            if (!IsRecurringAnnually)
            {
                return date >= Start && date <= End;
            }

            var value = date.Month * 100 + date.Day;
            var startValue = Start.Month * 100 + Start.Day;
            var endValue = End.Month * 100 + End.Day;

            return startValue <= endValue
                ? value >= startValue && value <= endValue
                : value >= startValue || value <= endValue;
        }
    }
}

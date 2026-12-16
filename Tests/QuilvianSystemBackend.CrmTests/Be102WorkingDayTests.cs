using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.AttendanceAndSchedule.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Tests.Crm.Infrastructure;

namespace QuilvianSystemBackend.Tests.Crm;

/// <summary>BE-CRM-102 kriteria (1) AT-84 dan (2) AT-83 bagian kalkulator.</summary>
public class Be102WorkingDayTests
{
    private static DateTime Wib(int year, int month, int day, int hour, int minute = 0, int second = 0) =>
        CrmTime.WibToUtc(new DateOnly(year, month, day), new TimeOnly(hour, minute, second));

    private static async Task<MstWorkCalendar> AddCalendarAsync(ApplicationDbContext ctx, bool isDefault, int year = 2026, bool isActive = true)
    {
        var calendar = new MstWorkCalendar
        {
            WorkCalendarCode = $"CAL-{Guid.NewGuid():N}"[..20],
            WorkCalendarName = "Kalender Uji",
            CalendarYear = year,
            StartDate = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            EndDate = new DateTime(year, 12, 31, 0, 0, 0, DateTimeKind.Utc),
            IsDefault = isDefault,
            IsActive = isActive
        };
        ctx.MstWorkCalendars.Add(calendar);
        await ctx.SaveChangesAsync();
        return calendar;
    }

    private static async Task AddHolidayAsync(ApplicationDbContext ctx, Guid calendarId, DateOnly start, DateOnly? end = null, bool recurring = false, bool isActive = true)
    {
        ctx.MstHolidays.Add(new MstHoliday
        {
            WorkCalendarId = calendarId,
            HolidayCode = $"HL-{Guid.NewGuid():N}"[..20],
            HolidayName = "Libur Uji",
            StartDate = start.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            EndDate = (end ?? start).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
            IsRecurringAnnually = recurring,
            IsActive = isActive
        });
        await ctx.SaveChangesAsync();
    }

    [Fact]
    public async Task AT83_Senin_14_Des_tambah_3_dan_7_hari_kerja()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        await AddCalendarAsync(ctx, isDefault: true);
        var calc = new CrmWorkingDayCalculator(ctx);

        var received = Wib(2026, 12, 14, 10);

        var yellow = await calc.AddWorkingDaysAsync(received, 3);
        Assert.Equal(Wib(2026, 12, 17, 23, 59, 59), yellow.DueAtUtc);
        Assert.Equal(DayOfWeek.Thursday, CrmTime.WibDate(yellow.DueAtUtc).DayOfWeek);
        Assert.False(yellow.CalendarMissing);

        var red = await calc.AddWorkingDaysAsync(received, 7);
        Assert.Equal(Wib(2026, 12, 23, 23, 59, 59), red.DueAtUtc);
        Assert.Equal(DayOfWeek.Wednesday, CrmTime.WibDate(red.DueAtUtc).DayOfWeek);
    }

    [Fact]
    public async Task AT84_Kamis_sebelum_Jumat_libur_melompati_Jumat_dan_akhir_pekan()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var calendar = await AddCalendarAsync(ctx, isDefault: true);
        // Kamis 3 Des 2026 diterima; Jumat 4 Des libur.
        await AddHolidayAsync(ctx, calendar.Id, new DateOnly(2026, 12, 4));
        var calc = new CrmWorkingDayCalculator(ctx);

        var result = await calc.AddWorkingDaysAsync(Wib(2026, 12, 3, 15), 3);

        // Hari ke-1 Senin 7, ke-2 Selasa 8, ke-3 Rabu 9 Des.
        Assert.Equal(Wib(2026, 12, 9, 23, 59, 59), result.DueAtUtc);
        Assert.False(result.CalendarMissing);
    }

    [Fact]
    public async Task AT84_tanpa_kalender_bawaan_hanya_Sabtu_Minggu_dikecualikan()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        // Kalender bukan bawaan beserta liburnya tidak dipakai.
        var other = await AddCalendarAsync(ctx, isDefault: false);
        await AddHolidayAsync(ctx, other.Id, new DateOnly(2026, 12, 4));
        var calc = new CrmWorkingDayCalculator(ctx);

        var result = await calc.AddWorkingDaysAsync(Wib(2026, 12, 3, 15), 3);

        // Jumat 4 dihitung hari ke-1; Senin 7 ke-2; Selasa 8 ke-3.
        Assert.Equal(Wib(2026, 12, 8, 23, 59, 59), result.DueAtUtc);
        Assert.True(result.CalendarMissing);
        Assert.False(await calc.HasUsableCalendarAsync());
    }

    [Fact]
    public async Task Kalender_pilihan_pengaturan_mengalahkan_kalender_bawaan()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var bawaan = await AddCalendarAsync(ctx, isDefault: true);
        await AddHolidayAsync(ctx, bawaan.Id, new DateOnly(2026, 12, 15));
        var pilihan = await AddCalendarAsync(ctx, isDefault: false);
        await AddHolidayAsync(ctx, pilihan.Id, new DateOnly(2026, 12, 16));
        ctx.MstCrmSettings.Add(new MstCrmSetting { WorkCalendarId = pilihan.Id });
        await ctx.SaveChangesAsync();
        var calc = new CrmWorkingDayCalculator(ctx);

        // Senin 14: ke-1 Selasa 15 (bukan libur di kalender pilihan), Rabu 16 libur, ke-2 Kamis 17.
        var result = await calc.AddWorkingDaysAsync(Wib(2026, 12, 14, 10), 2);
        Assert.Equal(Wib(2026, 12, 17, 23, 59, 59), result.DueAtUtc);
    }

    [Fact]
    public async Task Kalender_pilihan_nonaktif_jatuh_ke_kalender_bawaan()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var bawaan = await AddCalendarAsync(ctx, isDefault: true);
        await AddHolidayAsync(ctx, bawaan.Id, new DateOnly(2026, 12, 15));
        var pilihan = await AddCalendarAsync(ctx, isDefault: false, isActive: false);
        ctx.MstCrmSettings.Add(new MstCrmSetting { WorkCalendarId = pilihan.Id });
        await ctx.SaveChangesAsync();
        var calc = new CrmWorkingDayCalculator(ctx);

        var result = await calc.AddWorkingDaysAsync(Wib(2026, 12, 14, 10), 1);
        Assert.Equal(Wib(2026, 12, 16, 23, 59, 59), result.DueAtUtc);
        Assert.False(result.CalendarMissing);
    }

    [Fact]
    public async Task Libur_berulang_dan_libur_lintas_tahun_dari_kalender_bawaan_tahun_berikutnya()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var k2026 = await AddCalendarAsync(ctx, isDefault: true, year: 2026);
        var k2027 = await AddCalendarAsync(ctx, isDefault: true, year: 2027);
        // Natal berulang (tanggal asli 2020) dan cuti bersama 26 Des di 2026; 1 Jan 2027 di kalender 2027.
        await AddHolidayAsync(ctx, k2026.Id, new DateOnly(2020, 12, 25), recurring: true);
        await AddHolidayAsync(ctx, k2027.Id, new DateOnly(2027, 1, 1));
        // Libur nonaktif tidak dihitung.
        await AddHolidayAsync(ctx, k2026.Id, new DateOnly(2026, 12, 28), isActive: false);
        var calc = new CrmWorkingDayCalculator(ctx);

        // Kamis 24 Des 2026: Jumat 25 libur berulang; Senin 28 ke-1; Selasa 29 ke-2; Rabu 30 ke-3;
        // Kamis 31 ke-4; Jumat 1 Jan libur; Senin 4 Jan ke-5.
        var result = await calc.AddWorkingDaysAsync(Wib(2026, 12, 24, 9), 5);
        Assert.Equal(Wib(2027, 1, 4, 23, 59, 59), result.DueAtUtc);
    }

    [Fact]
    public async Task Diterima_menjelang_tengah_malam_WIB_dihitung_dari_tanggal_WIB()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var calc = new CrmWorkingDayCalculator(ctx);

        // Jumat 18 Des 23.30 WIB = 16.30 UTC hari yang sama; hari ke-1 = Senin 21.
        var result = await calc.AddWorkingDaysAsync(Wib(2026, 12, 18, 23, 30), 1);
        Assert.Equal(Wib(2026, 12, 21, 23, 59, 59), result.DueAtUtc);

        // Sabtu 19 Des 00.30 WIB = Jumat 17.30 UTC; tanggal WIB Sabtu, hari ke-1 tetap Senin 21.
        var sabtu = await calc.AddWorkingDaysAsync(Wib(2026, 12, 19, 0, 30), 1);
        Assert.Equal(Wib(2026, 12, 21, 23, 59, 59), sabtu.DueAtUtc);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(CrmWorkingDayCalculator.MaxWorkingDays + 1)]
    public void Jumlah_hari_di_luar_batas_ditolak(int days)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CrmWorkingDayCalculator.AddWorkingDays(new DateOnly(2026, 12, 14), days, _ => false));
    }
}

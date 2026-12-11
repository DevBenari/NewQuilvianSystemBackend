using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.AttendanceAndSchedule.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Shared.HumanResource.Services;

namespace QuilvianSystemBackend.Tests.HumanResource;

// PLAN-REPAIR-026 T4: Absen Masuk tanpa pasangan hanya "aktif" selama jendela absen pulang hari kerjanya terbuka
// (jam selesai + ScanWindowAfterMinutes = 480 menit). Dulu aktif 48 jam, sehingga pegawai yang lupa absen pulang tidak
// dapat Absen Masuk keesokan harinya dan hanya ditawari Absen Pulang (yang tercatat pada hari yang salah).
public sealed class AttendanceSelfServiceOpenPunchTests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _unit = Guid.NewGuid(), _pagi = Guid.NewGuid(), _periode = Guid.NewGuid(), _lokasi = Guid.NewGuid();

    private static DateTime Wib(DateOnly d, int jam, int menit = 0) => new DateTime(d.Year, d.Month, d.Day, jam, menit, 0, DateTimeKind.Utc).AddHours(-7);
    private static DateOnly TanggalWib(DateTime utc) => DateOnly.FromDateTime(utc.AddHours(7));

    public AttendanceSelfServiceOpenPunchTests()
    {
        using var ctx = _db.CreateContext();
        ctx.MstOrganizationUnits.Add(new MstOrganizationUnit { Id = _unit, LegalEntityId = Guid.NewGuid(), UnitCode = "ICU", UnitName = "ICU" });
        ctx.MstShifts.Add(new MstShift { Id = _pagi, ShiftCode = "P", ShiftName = "Pagi", StartTime = new TimeOnly(7, 0), EndTime = new TimeOnly(14, 0), IsActive = true });
        ctx.HrdAttendanceSettings.Add(new HrdAttendanceSetting { HospitalCode = "RSMMC", GracePeriodMinutes = 10, ScanWindowBeforeMinutes = 240, ScanWindowAfterMinutes = 480, IsActive = true });
        ctx.TrxRosterPeriods.Add(new TrxRosterPeriod
        {
            Id = _periode, OrganizationUnitId = _unit, RosterPeriodCode = "R", RosterPeriodName = "R", RosterStatus = "Published", IsPublished = true, VersionNumber = 1,
            PeriodStartDate = new DateOnly(2020, 1, 1), PeriodEndDate = new DateOnly(2030, 12, 31), IsActive = true,
        });
        ctx.Set<MstAttendanceLocation>().Add(new MstAttendanceLocation
        {
            Id = _lokasi, OrganizationUnitId = _unit, AttendanceLocationCode = "LOK-ICU", AttendanceLocationName = "Area ICU",
            Latitude = -6.2m, Longitude = 106.8m, RadiusMeters = 100, AllowMobileAttendance = true, IsActive = true,
        });
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private (Guid Pegawai, Guid Akun) Pegawai(string nama)
    {
        using var ctx = _db.CreateContext();
        var wf = Guid.NewGuid();
        var akun = Guid.NewGuid();
        ctx.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = wf, ProfileCode = nama, DisplayName = nama, UserType = UserType.Employee, IsActive = true });
        ctx.Users.Add(new ApplicationUser
        {
            Id = akun, UserName = nama, UserCode = akun.ToString("N")[..8].ToUpperInvariant(), DisplayName = nama, UserType = UserType.Employee,
            WorkforceProfileId = wf, IsActive = true, IsGeolocationBypassEnabled = true,
        });
        ctx.WfpOrganizationAssignments.Add(new WfpOrganizationAssignment
        {
            WorkforceProfileId = wf, OrganizationUnitId = _unit, DepartmentId = Guid.NewGuid(), PositionId = Guid.NewGuid(), AssignmentType = "Primary", IsPrimary = true,
            EffectiveStartDate = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc), IsActive = true,
        });
        ctx.SaveChanges();
        return (wf, akun);
    }

    private void Shift(Guid pegawai, DateOnly tanggal, DateTime mulai, DateTime selesai)
    {
        using var ctx = _db.CreateContext();
        var ra = Guid.NewGuid();
        ctx.TrxRosterAssignments.Add(new TrxRosterAssignment { Id = ra, RosterPeriodId = _periode, WorkforceProfileId = pegawai, AssignmentStatus = "Published", IsActive = true });
        ctx.TrxShiftAssignments.Add(new TrxShiftAssignment
        {
            RosterAssignmentId = ra, WorkforceProfileId = pegawai, ShiftId = _pagi, ShiftDate = tanggal, ScheduledStartAt = mulai, ScheduledEndAt = selesai,
            AssignmentStatus = "Published", IsActive = true,
        });
        ctx.SaveChanges();
    }

    private void AbsenMasuk((Guid Pegawai, Guid Akun) p, DateTime waktu)
    {
        using var ctx = _db.CreateContext();
        ctx.HrdAttendanceRawLogs.Add(new HrdAttendanceRawLog
        {
            UserId = p.Akun, WorkforceProfileId = p.Pegawai, EventAt = waktu, EventType = AttendanceValueConstants.RawLogEventType.CheckIn,
            SourceType = AttendanceValueConstants.RawLogSourceType.WebLogin, ProcessingStatus = AttendanceValueConstants.RawLogProcessingStatus.Matched,
        });
        ctx.SaveChanges();
    }

    private AttendanceSelfServiceCaptureService Layanan(Guid akun)
    {
        var ctx = _db.CreateContext();
        var setelan = new AttendanceSettingService(ctx, NullLogger<AttendanceSettingService>.Instance);
        var resolver = new AttendanceScheduleResolverService(ctx, setelan);
        var proses = new AttendanceProcessingService(ctx, resolver, setelan);
        var penjadwal = new AttendanceSchedulerService(ctx, proses, new AttendancePeriodService(ctx, NullLogger<AttendancePeriodService>.Instance),
            Options.Create(new AttendanceSchedulerOptions { Enabled = false }), NullLogger<AttendanceSchedulerService>.Instance, setelan);
        var userManager = new UserManager<ApplicationUser>(
            new TanpaPeranStore(ctx), Options.Create(new IdentityOptions()), new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(), Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(), new IdentityErrorDescriber(), null!, NullLogger<UserManager<ApplicationUser>>.Instance);
        return new AttendanceSelfServiceCaptureService(
            ctx,
            new HumanResourceContextService(ctx, Pelaku.Sebagai(akun), userManager),
            new AttendanceRawLogService(ctx, penjadwal, NullLogger<AttendanceRawLogService>.Instance),
            resolver,
            proses,
            new ConfigurationBuilder().AddInMemoryCollection().Build());
    }

    private AttendanceSelfServiceCaptureRequest Permintaan() => new() { AttendanceLocationId = _lokasi, ClientRequestId = Guid.NewGuid() };

    // Kasus Novi 8–9 Des 2026: masuk kemarin, lupa pulang, jendela pulang (14.00 + 8 jam = 22.00) sudah tertutup.
    [Fact]
    public async Task Lupa_absen_pulang_kemarin_Absen_Masuk_hari_ini_terbuka_dan_Absen_Pulang_ditolak()
    {
        var novi = Pegawai("NoviLupaPulang");
        var kemarin = TanggalWib(DateTime.UtcNow.AddDays(-1));
        Shift(novi.Pegawai, kemarin, Wib(kemarin, 7), Wib(kemarin, 14));
        AbsenMasuk(novi, Wib(kemarin, 6, 55));

        var status = await Layanan(novi.Akun).GetStatusAsync(novi.Akun);
        Assert.True(status.Success, status.Message);
        Assert.False(status.Data!.IsCheckedIn);
        Assert.True(status.Data.CanCheckIn);
        Assert.False(status.Data.CanCheckOut);
        Assert.Equal(Wib(kemarin, 6, 55), DateTime.SpecifyKind(status.Data.LastCheckInAt!.Value, DateTimeKind.Utc));

        var pulang = await Layanan(novi.Akun).CheckOutAsync(Permintaan(), novi.Akun, null, null);
        Assert.False(pulang.Success);
        Assert.Equal(409, pulang.StatusCode);
        Assert.Contains("Batas Absen Pulang", pulang.Message);
        using (var baca = _db.CreateContext())
        {
            Assert.Equal(1, baca.HrdAttendanceRawLogs.Count(x => x.WorkforceProfileId == novi.Pegawai));   // ditolak tanpa jejak
        }

        var masuk = await Layanan(novi.Akun).CheckInAsync(Permintaan(), novi.Akun, null, null);
        Assert.True(masuk.Success, masuk.Message);
        Assert.Equal(AttendanceValueConstants.RawLogEventType.CheckIn, masuk.Data!.EventType);

        var sesudah = await Layanan(novi.Akun).GetStatusAsync(novi.Akun);
        Assert.True(sesudah.Data!.IsCheckedIn);   // Absen Masuk baru menjadi tap aktif
        Assert.False(sesudah.Data.CanCheckIn);
    }

    // Shift sedang berjalan: Absen Masuk tetap aktif, Absen Masuk kedua ditolak seperti sebelumnya.
    [Fact]
    public async Task Absen_masuk_saat_shift_berjalan_tetap_aktif()
    {
        var now = DateTime.UtcNow;
        var sari = Pegawai("SariBerjalan");
        Shift(sari.Pegawai, TanggalWib(now), now.AddHours(-1), now.AddHours(6));
        AbsenMasuk(sari, now.AddMinutes(-55));

        var status = await Layanan(sari.Akun).GetStatusAsync(sari.Akun);
        Assert.True(status.Data!.IsCheckedIn);
        Assert.False(status.Data.CanCheckIn);
        Assert.False(status.Data.CanCheckOut);   // belum jam pulang

        var lagi = await Layanan(sari.Akun).CheckInAsync(Permintaan(), sari.Akun, null, null);
        Assert.Equal(409, lagi.StatusCode);
        Assert.Contains("masih memiliki check-in aktif", lagi.Message);
    }

    // Jendela pulang masih terbuka sesudah jam selesai (selesai + 8 jam): Absen Pulang terlambat tetap diterima.
    [Fact]
    public async Task Sesudah_jam_selesai_dalam_jendela_Absen_Pulang_masih_terbuka()
    {
        var now = DateTime.UtcNow;
        var budi = Pegawai("BudiPulangTelat");
        Shift(budi.Pegawai, TanggalWib(now.AddHours(-9)), now.AddHours(-9), now.AddHours(-2));
        AbsenMasuk(budi, now.AddHours(-9).AddMinutes(-5));

        var status = await Layanan(budi.Akun).GetStatusAsync(budi.Akun);
        Assert.True(status.Data!.IsCheckedIn);
        Assert.True(status.Data.CanCheckOut);
        Assert.False(status.Data.CanCheckIn);
    }

    // Tanpa jadwal yang dapat diselesaikan: batas 24 jam.
    [Fact]
    public async Task Tanpa_jadwal_Absen_Masuk_aktif_paling_lama_24_jam()
    {
        var now = DateTime.UtcNow;
        var lama = Pegawai("TanpaJadwalLama");
        AbsenMasuk(lama, now.AddHours(-30));
        var baru = Pegawai("TanpaJadwalBaru");
        AbsenMasuk(baru, now.AddHours(-10));

        var sLama = await Layanan(lama.Akun).GetStatusAsync(lama.Akun);
        Assert.False(sLama.Data!.IsCheckedIn);
        Assert.True(sLama.Data.CanCheckIn);

        var sBaru = await Layanan(baru.Akun).GetStatusAsync(baru.Akun);
        Assert.True(sBaru.Data!.IsCheckedIn);
        Assert.False(sBaru.Data.CanCheckIn);
    }
}

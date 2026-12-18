using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Seeders;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OvertimeManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OvertimeManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OvertimeManagement.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.HumanResource;

// PLAN-REPAIR-048 M11, M12, M14 (HRD-DEC-117, HRD-DEC-118) — otorisasi direktur dan verifikasi lembur menyimpan profil pegawai,
// dan lembur berkompensasi libur langsung menjadi tiket di saldo cuti pegawai.
public sealed class OvertimeEscalationAndCtoTests : PengelolaanTenagaKerjaUji
{
    private static readonly DateOnly Tanggal = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1);

    private sealed class SetelanBawaan : IOvertimeSettingService
    {
        public Task<OvertimeSettingDto> GetSettingsAsync(CancellationToken cancellationToken = default) => Task.FromResult(new OvertimeSettingDto { CtoValidityDays = 60 });
        public Task<OvertimeSettingDto> UpdateSettingsAsync(UpdateOvertimeSettingCommand command, Guid? actorUserId = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();
    }

    public OvertimeEscalationAndCtoTests()
    {
        using var ctx = Db.CreateContext();
        LeaveManagementDefaultsSeeder.SeedAsync(ctx).GetAwaiter().GetResult();
    }

    private static CompensatoryTimeOffService Tiket(ApplicationDbContext ctx) =>
        new(ctx, new OvertimeCompensatoryLeaveService(ctx, new OvertimePeriodGuardService(ctx)), new SetelanBawaan(), NullLogger<CompensatoryTimeOffService>.Instance);

    private Guid Klaim(string status, bool eskalasi, string kompensasi = "CompensatoryTimeOff", int menit = 300)
    {
        using var ctx = Db.CreateContext();
        var id = Guid.NewGuid();
        ctx.Set<TrxOvertimeRealization>().Add(new TrxOvertimeRealization
        {
            Id = id, RealizationNumber = "OTR-" + id.ToString("N")[..6], OvertimeRequestId = Guid.NewGuid(), WorkforceProfileId = P["Novi"].Wf, ActualStartDate = Tanggal, ActualEndDate = Tanggal,
            ActualMinutes = menit, CompensationType = kompensasi, RealizationStatus = status, IsMedicalDirectorEscalation = eskalasi, IsActive = true,
        });
        ctx.SaveChanges();
        return id;
    }

    private TrxOvertimeRealization Baca(Guid id) { using var ctx = Db.CreateContext(); return ctx.Set<TrxOvertimeRealization>().AsNoTracking().Single(x => x.Id == id); }

    // M11
    [Fact]
    public async Task Otorisasi_direktur_menyimpan_profil_pegawai()
    {
        var id = Klaim("WaitingApproval", true);
        var perintah = new ApproveMedicalDirectorEscalationCommand { DispensatoryReason = "Operasi cito", MandatoryRestHoursGranted = 11 };
        await using var ctx = Konteks();
        var layanan = new MedicalDirectorOvertimeEscalationService(ctx, NullLogger<MedicalDirectorOvertimeEscalationService>.Instance);

        Assert.Equal(403, (await layanan.ApproveEscalationAsync(id, perintah, P["Novi"].User)).StatusCode);
        Assert.Equal(422, (await layanan.ApproveEscalationAsync(id, perintah, Guid.NewGuid())).StatusCode);
        var r = await layanan.ApproveEscalationAsync(id, perintah, P["Hendra"].User);
        Assert.True(r.Success, r.Message);
        Assert.Equal((P["Hendra"].Wf, "WaitingVerification"), (Baca(id).MedicalDirectorApprovedById!.Value, Baca(id).RealizationStatus));
        Assert.Equal(400, (await layanan.RejectEscalationAsync(id, "Terlambat", P["Hendra"].User)).StatusCode);
    }

    // M12, M14
    [Fact]
    public async Task Verifikasi_manual_menerbitkan_tiket_ke_saldo_pegawai()
    {
        var id = Klaim("WaitingVerification", false);
        OvertimeBiometricVerificationResultDto cocok;
        await using (var ctx = Konteks())
            cocok = await new OvertimeBiometricVerificationService(ctx, Tiket(ctx), NullLogger<OvertimeBiometricVerificationService>.Instance).VerifyBiometricAsync(id, P["Yudha"].User);
        Assert.True(cocok.IsDiscrepancyFlagged);

        await using (var ctx = Konteks())
        {
            var r = await new OvertimeDiscrepancyService(ctx, Tiket(ctx), NullLogger<OvertimeDiscrepancyService>.Instance).ResolveDiscrepancyAsync(
                cocok.VerificationId, new ResolveOvertimeDiscrepancyCommand { ResolutionAction = "ApproveAdjusted", AdjustedMinutes = 240, PhysicalLogbookReferenceNo = "LB-01", ManualAdjustmentNotes = "Sesuai buku jaga" }, P["Yudha"].User);
            Assert.True(r.Success, r.Message);
            Assert.Contains("0,5".Replace(',', System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0]), r.Data!.Message);
        }

        using var baca = Db.CreateContext();
        Assert.Equal(P["Yudha"].Wf, baca.Set<TrxOvertimeVerification>().AsNoTracking().Single().VerifiedByHrAdminId);
        var tiket = baca.Set<TrxCompensatoryTimeOff>().AsNoTracking().Single();
        Assert.Equal((0.5m, 4m, "Available", (DateOnly?)Tanggal.AddDays(60)), (tiket.GrantedDays, tiket.RemainingHours, tiket.CompensatoryStatus, tiket.ExpiryDate));
        var saldo = baca.Set<WfpLeaveBalance>().AsNoTracking().Single();
        Assert.Equal((P["Novi"].Wf, 0.5m, 0.5m), (saldo.WorkforceProfileId, saldo.CompensatoryDays, saldo.AvailableDays));
        Assert.True(saldo.PeriodEndDate >= tiket.ExpiryDate, "Saldo harus tetap dapat dipilih sampai batas pakai tiket (M18).");
        Assert.Equal(saldo.Id, baca.Set<TrxLeaveBalanceTransaction>().AsNoTracking().Single(t => t.Id == tiket.LeaveBalanceTransactionId).LeaveBalanceId);
        Assert.Empty(baca.Set<TrxLeaveBalanceLedger>().AsNoTracking().ToList());
    }

    // M18 — tiket Desember tetap dapat dipakai sesudah tahun berganti.
    [Fact]
    public async Task Saldo_tiket_desember_berlaku_sampai_batas_pakainya()
    {
        var desember = new DateOnly(2026, 12, 14);
        var id = Klaim("Verified", false);
        using (var ctx = Db.CreateContext())
        {
            var klaim = ctx.Set<TrxOvertimeRealization>().Single(x => x.Id == id);
            (klaim.ActualStartDate, klaim.ActualEndDate, klaim.VerifiedMinutes) = (desember, desember, 240);
            ctx.SaveChanges();
        }

        await using (var ctx = Konteks()) Assert.True((await Tiket(ctx).GenerateCompensatoryTimeOffAsync(id, P["Yudha"].User)).Success);

        using var baca = Db.CreateContext();
        var saldo = baca.Set<WfpLeaveBalance>().AsNoTracking().Single();
        Assert.Equal((2026, new DateOnly(2026, 1, 1), desember.AddDays(60)), (saldo.Year, saldo.PeriodStartDate, saldo.PeriodEndDate));
    }

    // M12 — tiket yang lewat masa berlaku hangus dari saldo pegawai.
    [Fact]
    public async Task Proses_kedaluwarsa_mengurangi_saldo_pegawai()
    {
        var id = Klaim("Verified", false);
        using (var ctx = Db.CreateContext()) { ctx.Set<TrxOvertimeRealization>().Single(x => x.Id == id).VerifiedMinutes = 480; ctx.SaveChanges(); }
        await using (var ctx = Konteks()) Assert.True((await Tiket(ctx).GenerateCompensatoryTimeOffAsync(id, P["Yudha"].User)).Success);
        await using (var ctx = Konteks()) Assert.Equal(409, (await Tiket(ctx).GenerateCompensatoryTimeOffAsync(id, P["Yudha"].User)).StatusCode);

        CompensatoryTimeOffExpirationService Kedaluwarsa(ApplicationDbContext ctx) =>
            new(ctx, new OvertimeCompensatoryExpiryService(ctx, NullLogger<OvertimeCompensatoryExpiryService>.Instance), NullLogger<CompensatoryTimeOffExpirationService>.Instance);
        await using (var ctx = Konteks()) Assert.Equal(0, (await Kedaluwarsa(ctx).ExecuteExpirationRunAsync(P["Hartini"].User)).ExpiredTicketsCount);
        using (var ctx = Db.CreateContext()) { ctx.Set<TrxCompensatoryTimeOff>().Single().ExpiryDate = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-1); ctx.SaveChanges(); }

        await using (var ctx = Konteks())
        {
            var r = await Kedaluwarsa(ctx).ExecuteExpirationRunAsync(P["Hartini"].User);
            Assert.Equal((1, 1m, 8m), (r.ExpiredTicketsCount, r.TotalForfeitedDays, r.TotalForfeitedHours));
        }

        using var baca = Db.CreateContext();
        Assert.Equal(0m, baca.Set<WfpLeaveBalance>().AsNoTracking().Single().AvailableDays);
        Assert.Equal("Expired", baca.Set<TrxCompensatoryTimeOff>().AsNoTracking().Single().CompensatoryStatus);
    }

    // M12 — yang memilih uang lembur tidak mendapat tiket.
    [Fact]
    public async Task Kompensasi_uang_tidak_menerbitkan_tiket()
    {
        var id = Klaim("WaitingVerification", false, "FinancialPayout", 120);
        using (var ctx = Db.CreateContext())
        {
            ctx.Set<HrdAttendanceDaily>().Add(new HrdAttendanceDaily
            {
                UserId = P["Novi"].User, WorkforceProfileId = P["Novi"].Wf, AttendanceDate = Tanggal, AttendanceStatus = "Present", OvertimeMinutes = 120, IsPresent = true, IsActive = true,
                FirstCheckInAt = DateTime.UtcNow.AddHours(-30), LastCheckOutAt = DateTime.UtcNow.AddHours(-20),
            });
            ctx.SaveChanges();
        }

        await using (var ctx = Konteks())
            Assert.Equal("AutoVerified", (await new OvertimeBiometricVerificationService(ctx, Tiket(ctx), NullLogger<OvertimeBiometricVerificationService>.Instance).VerifyBiometricAsync(id, P["Yudha"].User)).VerificationStatus);
        Assert.Equal(("Verified", 120), (Baca(id).RealizationStatus, Baca(id).VerifiedMinutes));
        using var baca = Db.CreateContext();
        Assert.Empty(baca.Set<TrxCompensatoryTimeOff>().AsNoTracking().ToList());
    }
}

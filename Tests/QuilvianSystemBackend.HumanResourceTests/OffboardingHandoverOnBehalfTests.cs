using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLAN-REPAIR-038 M6: petugas berhak SubmitAllTasks menyerahkan tugas serah terima atas nama pegawai yang keluar.
/// Contoh: Rani resign; tiga tugas standarnya tanpa penanggung jawab dan Rani tidak punya layar serah terima.
/// </summary>
public sealed class OffboardingHandoverOnBehalfTests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _dept = Guid.NewGuid();
    private readonly Guid _posStaf = Guid.NewGuid();
    private readonly Guid _rani = Guid.NewGuid();
    private readonly Guid _yudhaUser = Guid.NewGuid();
    private readonly Guid _novi = Guid.NewGuid();
    private readonly Guid _checklist = Guid.NewGuid();
    private readonly Guid _tugasStandar = Guid.NewGuid();
    private readonly Guid _tugasNovi = Guid.NewGuid();

    public OffboardingHandoverOnBehalfTests()
    {
        using var ctx = _db.CreateContext();
        var yudha = Guid.NewGuid();
        ctx.Set<MstWorkforceProfile>().AddRange(
            new MstWorkforceProfile { Id = _rani, ProfileCode = "WFP-R", DisplayName = "Rani", UserType = UserType.Employee, IsActive = true },
            new MstWorkforceProfile { Id = yudha, ProfileCode = "WFP-Y", DisplayName = "Yudha", UserType = UserType.Employee, IsActive = true },
            new MstWorkforceProfile { Id = _novi, ProfileCode = "WFP-N", DisplayName = "Novi", UserType = UserType.Employee, IsActive = true });
        ctx.Users.Add(new ApplicationUser { Id = _yudhaUser, UserName = "yudha@uji.test", Email = "yudha@uji.test", WorkforceProfileId = yudha, UserType = UserType.Employee, PrimaryDepartmentId = _dept, PrimaryPositionId = _posStaf, IsActive = true });
        ctx.ApplicationUserOrganizations.Add(new ApplicationUserOrganization { UserId = _yudhaUser, DepartmentId = _dept, PositionId = _posStaf, IsActive = true });
        ctx.Set<WfpOffboardingChecklist>().Add(new WfpOffboardingChecklist { Id = _checklist, WorkforceProfileId = _rani, ChecklistNumber = "OFB-UJI-1", OffboardingType = "Resignation", ChecklistStatus = "Active", TotalTask = 2, IsActive = true });
        ctx.Set<WfpOffboardingTask>().AddRange(
            new WfpOffboardingTask { Id = _tugasStandar, OffboardingChecklistId = _checklist, TaskCode = "HO-UNIT-01", TaskName = "Serah terima jadwal dinas", SortOrder = 1 },
            new WfpOffboardingTask { Id = _tugasNovi, OffboardingChecklistId = _checklist, TaskCode = "HO-02", TaskName = "Serah terima logbook", AssignedToWorkforceProfileId = _novi, SortOrder = 2 });
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private void BeriIzin(string aksi)
    {
        using var ctx = _db.CreateContext();
        var c = new SysControllerAccess { ModuleId = Guid.NewGuid(), ControllerName = "OffboardingHandoverAdministration", DisplayName = "Serah Terima" };
        var a = new SysActionAccess { ControllerAccessId = c.Id, ActionName = aksi, DisplayName = aksi, AccessType = "Update" };
        ctx.SysControllerAccesses.Add(c);
        ctx.SysActionAccesses.Add(a);
        ctx.SysAccessPolicies.Add(new SysAccessPolicy { DepartmentId = _dept, PositionId = _posStaf, ControllerAccessId = c.Id, ActionAccessId = a.Id, IsAllowed = true, IsActive = true });
        ctx.SaveChanges();
    }

    private Task<HandoverTaskResponse> Serahkan(Guid tugas, string? catatan)
    {
        var ctx = _db.CreateContext();
        return new OffboardingHandoverService(ctx, Pelaku.Izin(ctx)).SubmitTaskAsync(
            _checklist, tugas, new SubmitHandoverTaskRequest { CompletionNote = catatan }, _yudhaUser, Pelaku.Sebagai(_yudhaUser).HttpContext!.User);
    }

    [Fact]
    public async Task Petugas_berhak_menyerahkan_tugas_standar_atas_nama_pegawai_dan_tercatat()
    {
        BeriIzin(LifecycleExitPermissions.SubmitAllHandoverTasks);

        var hasil = await Serahkan(_tugasStandar, "Rani menyerahkan jadwal langsung ke SDM 14 Des.");

        Assert.Equal("Submitted", hasil.TaskStatus);
        using var ctx = _db.CreateContext();
        var detail = await new OffboardingHandoverService(ctx, Pelaku.Izin(ctx)).GetByIdAsync(_checklist);
        var tugas = detail!.Tasks.Single(t => t.Id == _tugasStandar);
        Assert.True(tugas.IsSubmittedOnBehalf);
        Assert.Equal(_yudhaUser, ctx.Set<WfpOffboardingTask>().Single(t => t.Id == _tugasStandar).CompletedByUserId);
    }

    [Fact]
    public async Task Catatan_wajib_saat_menyerahkan_atas_nama()
    {
        BeriIzin(LifecycleExitPermissions.SubmitAllHandoverTasks);
        await Assert.ThrowsAsync<ArgumentException>(() => Serahkan(_tugasStandar, "  "));
    }

    [Fact]
    public async Task Tanpa_izin_khusus_ditolak()
    {
        BeriIzin("SubmitTask");
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => Serahkan(_tugasStandar, "Catatan"));
    }

    [Fact]
    public async Task Tugas_milik_penanggung_jawab_lain_tetap_ditolak()
    {
        BeriIzin(LifecycleExitPermissions.SubmitAllHandoverTasks);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => Serahkan(_tugasNovi, "Catatan"));
    }

    [Fact]
    public async Task Penyerah_tidak_boleh_memverifikasi_sendiri()
    {
        BeriIzin(LifecycleExitPermissions.SubmitAllHandoverTasks);
        await Serahkan(_tugasStandar, "Diserahkan atas nama Rani.");

        using var ctx = _db.CreateContext();
        var service = new OffboardingHandoverService(ctx, Pelaku.Izin(ctx));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => service.VerifyTaskAsync(
            _checklist, _tugasStandar, new VerifyHandoverTaskRequest { IsApproved = true }, _yudhaUser, Pelaku.Sebagai(_yudhaUser).HttpContext!.User));
    }

    [Fact]
    public async Task Rincian_memberi_tahu_tugas_mana_yang_boleh_diserahkan_pembaca()
    {
        BeriIzin(LifecycleExitPermissions.SubmitAllHandoverTasks);
        using var ctx = _db.CreateContext();
        var detail = await new OffboardingHandoverService(ctx, Pelaku.Izin(ctx))
            .GetByIdAsync(_checklist, default, _yudhaUser, Pelaku.Sebagai(_yudhaUser).HttpContext!.User);

        var standar = detail!.Tasks.Single(t => t.Id == _tugasStandar);
        var milikNovi = detail.Tasks.Single(t => t.Id == _tugasNovi);
        Assert.True(standar.CanSubmit);
        Assert.True(standar.SubmitOnBehalf);
        Assert.False(milikNovi.CanSubmit);
    }
}

using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Workers;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Hubs;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLAN-REPAIR-040: pegawai yang tanggal keluarnya sudah lewat dinonaktifkan beserta akun loginnya.
/// Contoh: Bima (Apoteker) resign, hari terakhir 20 Januari 2027 → ditutup 21 Januari 2027 pukul 09.00 WIB.
/// </summary>
public sealed class SeparationClosureTests : IDisposable
{
    private static readonly DateTime HariTerakhir = new(2027, 1, 20, 0, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime SaatTutup = new(2027, 1, 21, 9, 0, 0);

    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _dept = Guid.NewGuid(), _pos = Guid.NewGuid(), _unit = Guid.NewGuid(), _unitBaru = Guid.NewGuid();
    private readonly Guid _deptSdm = Guid.NewGuid(), _posSdm = Guid.NewGuid(), _akunSdm = Guid.NewGuid();
    private readonly Guid _aktif = Guid.NewGuid(), _resign = Guid.NewGuid(), _phk = Guid.NewGuid();
    private readonly Guid _profil = Guid.NewGuid(), _pegawai = Guid.NewGuid(), _akun = Guid.NewGuid(), _pemisahan = Guid.NewGuid();

    public SeparationClosureTests()
    {
        using var ctx = _db.CreateContext();
        ctx.MstDepartments.AddRange(
            new MstDepartment { Id = _dept, DepartmentCode = "FAR", DepartmentName = "Farmasi", IsActive = true },
            new MstDepartment { Id = _deptSdm, DepartmentCode = "SDM", DepartmentName = "Sumber Daya Manusia", IsActive = true });
        ctx.MstPositions.AddRange(
            new MstPosition { Id = _pos, DepartmentId = _dept, PositionCode = "APT", PositionName = "Apoteker", IsActive = true },
            new MstPosition { Id = _posSdm, DepartmentId = _deptSdm, PositionCode = "KBS", PositionName = "Kepala Bagian SDM", IsActive = true });
        ctx.MstOrganizationUnits.AddRange(
            new MstOrganizationUnit { Id = _unit, DepartmentId = _dept, UnitCode = "FAR-RJ", UnitName = "Farmasi Rawat Jalan", UnitType = "Installation", IsActive = true },
            new MstOrganizationUnit { Id = _unitBaru, DepartmentId = _dept, UnitCode = "FAR-RI", UnitName = "Farmasi Rawat Inap", UnitType = "Installation", IsActive = true });
        ctx.MstEmploymentStatuses.AddRange(
            new MstEmploymentStatus { Id = _aktif, EmploymentStatusCode = "ACTIVE", EmploymentStatusName = "Aktif Bekerja", IsActiveEmployment = true, IsActive = true },
            new MstEmploymentStatus { Id = _resign, EmploymentStatusCode = "RESIGNED", EmploymentStatusName = "Mengundurkan Diri", IsActiveEmployment = false, IsActive = true },
            new MstEmploymentStatus { Id = _phk, EmploymentStatusCode = "TERMINATED", EmploymentStatusName = "Pemberhentian Hubungan Kerja", IsActiveEmployment = false, IsActive = true });

        ctx.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = _profil, ProfileCode = "WFP-UJI-1", DisplayName = "Bima Uji", UserType = UserType.Employee, IsActive = true });
        ctx.MstEmployees.Add(Pegawai(_pegawai, _profil, "Bima Uji"));
        ctx.Users.AddRange(
            new ApplicationUser { Id = _akun, UserName = "bima", UserCode = "USR-1", DisplayName = "Bima Uji", UserType = UserType.Employee, IsActive = true, WorkforceProfileId = _profil, EmployeeId = _pegawai, PrimaryDepartmentId = _dept, PrimaryPositionId = _pos },
            new ApplicationUser { Id = _akunSdm, UserName = "sdm", UserCode = "USR-2", DisplayName = "Petugas SDM", UserType = UserType.Employee, IsActive = true, PrimaryDepartmentId = _deptSdm, PrimaryPositionId = _posSdm });
        ctx.WfpOrganizationAssignments.Add(new WfpOrganizationAssignment { WorkforceProfileId = _profil, OrganizationUnitId = _unit, DepartmentId = _dept, PositionId = _pos, IsPrimary = true, IsActive = true, EffectiveStartDate = new DateTime(2025, 1, 1) });
        ctx.WfpPositionAssignments.Add(new WfpPositionAssignment { WorkforceProfileId = _profil, OrganizationUnitId = _unit, DepartmentId = _dept, PositionId = _pos, IsPrimary = true, IsActive = true, EffectiveStartDate = new DateTime(2025, 1, 1) });
        ctx.WfpContractHistories.Add(new WfpContractHistory { WorkforceProfileId = _profil, ContractTypeId = Guid.NewGuid(), ContractNumber = "CTR-UJI-1", HistoryType = "Initial", ContractStatus = "Active", IsCurrent = true, StartDate = new DateTime(2026, 2, 1), EndDate = new DateTime(2027, 2, 28), IsActive = true });

        var c = new SysControllerAccess { ModuleId = Guid.NewGuid(), ControllerName = "EmployeeSeparation", DisplayName = "Pemisahan" };
        var a = new SysActionAccess { ControllerAccessId = c.Id, ActionName = "Initiate", DisplayName = "Ajukan", AccessType = "Create" };
        ctx.SysControllerAccesses.Add(c);
        ctx.SysActionAccesses.Add(a);
        ctx.SysAccessPolicies.Add(new SysAccessPolicy { DepartmentId = _deptSdm, PositionId = _posSdm, ControllerAccessId = c.Id, ActionAccessId = a.Id, IsAllowed = true, IsActive = true });
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private MstEmployee Pegawai(Guid id, Guid profil, string nama) => new()
    {
        Id = id, WorkforceProfileId = profil, EmployeeCode = $"EMP-{id.ToString()[..8]}", EmployeeNumber = $"NIP-{id.ToString()[..8]}", FullName = nama,
        IdentityType = "KTP", IdentityNumber = id.ToString("N")[..16], Email = $"{id:N}@uji.local", BirthDate = new DateTime(1990, 1, 1), JoinDate = new DateTime(2025, 1, 1),
        PrimaryDepartmentId = _dept, PrimaryPositionId = _pos, WorkforceTypeId = Guid.NewGuid(), EmployeeCategoryId = Guid.NewGuid(), EmploymentTypeId = Guid.NewGuid(),
        EmploymentStatusId = _aktif, IsActive = true,
    };

    private void TambahPemisahan(string status = "Approved", string persetujuan = "Approved", string jenis = "Resignation", Guid? id = null, Guid? profil = null)
    {
        using var ctx = _db.CreateContext();
        var kunci = id ?? _pemisahan;
        ctx.TrxEmployeeSeparations.Add(new TrxEmployeeSeparation
        {
            Id = kunci, SeparationNumber = $"SEP-UJI-{kunci.ToString()[..8]}", WorkforceProfileId = profil ?? _profil, EmployeeId = null,
            SeparationType = jenis, SeparationStatus = status, ApprovalStatus = persetujuan, RequestDate = HariTerakhir.AddDays(-30), EffectiveSeparationDate = HariTerakhir,
        });
        ctx.SaveChanges();
    }

    private async Task<SeparationClosureResult> Jalankan(DateTime waktuWib)
    {
        using var ctx = _db.CreateContext();
        var layanan = new SeparationClosureService(
            ctx,
            new OrganizationAuthorizationProjectionService(ctx, NullLogger<OrganizationAuthorizationProjectionService>.Instance),
            new HrdNotificationService(ctx, new HubTidakAda(), NullLogger<HrdNotificationService>.Instance),
            NullLogger<SeparationClosureService>.Instance);
        return await layanan.CloseDueSeparationsAsync(waktuWib);
    }

    private bool AkunAktif()
    {
        using var ctx = _db.CreateContext();
        return ctx.Users.Single(u => u.Id == _akun).IsActive;
    }

    private List<HrdNotification> Pemberitahuan()
    {
        using var ctx = _db.CreateContext();
        return ctx.HrdNotifications.AsNoTracking().ToList();
    }

    [Fact]
    public async Task Sehari_sesudah_tanggal_keluar_pegawai_akun_penempatan_dan_kontrak_ditutup()
    {
        TambahPemisahan();

        Assert.Equal(new SeparationClosureResult(1, 0, 0, 0), await Jalankan(SaatTutup));

        using var cek = _db.CreateContext();
        var pegawai = cek.MstEmployees.Single();
        Assert.False(pegawai.IsActive);
        Assert.Equal(_resign, pegawai.EmploymentStatusId);
        Assert.Equal(HariTerakhir.Date, pegawai.ResignDate);
        Assert.StartsWith("Mengundurkan diri (SEP-UJI-", pegawai.ResignReason);
        Assert.False(cek.MstWorkforceProfiles.Single(p => p.Id == _profil).IsActive);
        Assert.False(AkunAktif());

        // IsActive penempatan dipertahankan: payroll periode terakhir masih membacanya; formasi hanya melihat tanggal akhir.
        var organisasi = cek.WfpOrganizationAssignments.Single();
        var jabatan = cek.WfpPositionAssignments.Single();
        Assert.Equal((HariTerakhir.Date, true), (organisasi.EffectiveEndDate, organisasi.IsActive));
        Assert.Equal((HariTerakhir.Date, true), (jabatan.EffectiveEndDate, jabatan.IsActive));

        var kontrak = cek.WfpContractHistories.Single();
        Assert.Equal(("Ended", false), (kontrak.ContractStatus, kontrak.IsCurrent));

        var riwayat = cek.WfpEmploymentHistories.Single();
        Assert.Equal(("Separation", _aktif, _resign, _unit), (riwayat.HistoryType, riwayat.OldEmploymentStatusId, riwayat.NewEmploymentStatusId, riwayat.OldOrganizationUnitId));

        var pemisahan = cek.TrxEmployeeSeparations.Single();
        Assert.NotNull(pemisahan.CompletedAt);
        Assert.Equal(_resign, pemisahan.FinalEmploymentStatusId);

        var pesan = Assert.Single(Pemberitahuan());
        Assert.Equal((_akunSdm, "Bima Uji sudah tidak aktif"), (pesan.RecipientUserId, pesan.Title));
        Assert.Contains("20 Januari 2027", pesan.Body);
    }

    // Perpanjangan yang sudah ditandatangani tetapi belum mulai dibatalkan; kontrak penerimaan kembali dibiarkan.
    [Fact]
    public async Task Perpanjangan_yang_belum_mulai_dibatalkan_kontrak_penerimaan_kembali_tidak()
    {
        TambahPemisahan();
        Guid perpanjangan = Guid.NewGuid(), kembali = Guid.NewGuid();
        using (var ctx = _db.CreateContext())
        {
            var lama = ctx.WfpContractHistories.Single().Id;
            ctx.WfpContractHistories.AddRange(
                new WfpContractHistory { Id = perpanjangan, PreviousContractHistoryId = lama, WorkforceProfileId = _profil, ContractTypeId = Guid.NewGuid(), ContractNumber = "CTR-UJI-1-R1", HistoryType = "Renewal", ContractStatus = "Signed", StartDate = new DateTime(2027, 3, 1), IsActive = true },
                new WfpContractHistory { Id = kembali, WorkforceProfileId = _profil, ContractTypeId = Guid.NewGuid(), ContractNumber = "CTR-UJI-2", HistoryType = "Initial", ContractStatus = "Signed", StartDate = new DateTime(2027, 6, 1), IsActive = true });
            ctx.SaveChanges();
        }

        await Jalankan(SaatTutup);

        using var cek = _db.CreateContext();
        Assert.Equal("Cancelled", cek.WfpContractHistories.Single(c => c.Id == perpanjangan).ContractStatus);
        Assert.Equal("Signed", cek.WfpContractHistories.Single(c => c.Id == kembali).ContractStatus);
    }

    // Shift malam hari terakhir berakhir pukul 07.00 dan absen pulang memakai akun ini.
    [Theory]
    [InlineData(20, 23)]
    [InlineData(21, 0)]
    [InlineData(21, 8)]
    public async Task Belum_ditutup_sebelum_pukul_09_hari_berikutnya(int tanggal, int jam)
    {
        TambahPemisahan();

        Assert.Equal(new SeparationClosureResult(0, 0, 0, 0), await Jalankan(new DateTime(2027, 1, tanggal, jam, 59, 0)));
        Assert.True(AkunAktif());
    }

    [Fact]
    public async Task Belum_disetujui_tidak_ditutup_dan_SDM_diingatkan_satu_kali()
    {
        TambahPemisahan("Initiated", "Pending", "DisciplinarySP3");

        Assert.Equal(new SeparationClosureResult(0, 0, 1, 0), await Jalankan(SaatTutup));
        await Jalankan(SaatTutup.AddHours(1));

        Assert.True(AkunAktif());
        Assert.Contains("belum disetujui", Assert.Single(Pemberitahuan()).Title);
    }

    // Data lama: exit clearance sudah final tetapi ApprovalStatus tertinggal "Pending".
    [Fact]
    public async Task PHK_yang_exit_clearance_nya_final_ditutup_sebagai_pemberhentian()
    {
        TambahPemisahan("FinalizedCompleted", "Pending", "DisciplinarySP3");

        Assert.Equal(1, (await Jalankan(SaatTutup)).Closed);

        using var cek = _db.CreateContext();
        Assert.Equal(_phk, cek.MstEmployees.Single().EmploymentStatusId);
        Assert.False(AkunAktif());
    }

    [Theory]
    [InlineData("Cancelled")]
    [InlineData("Draft")]
    public async Task Pemisahan_batal_atau_draf_diabaikan(string status)
    {
        TambahPemisahan(status);

        Assert.Equal(new SeparationClosureResult(0, 0, 0, 0), await Jalankan(SaatTutup));
        Assert.True(AkunAktif());
    }

    [Fact]
    public async Task Pemeriksaan_berikutnya_tidak_menutup_ulang()
    {
        TambahPemisahan();
        await Jalankan(SaatTutup);

        // SDM mengaktifkan akun lagi lewat jalur lain: pemisahan yang sama tidak menutupnya dua kali.
        using (var ctx = _db.CreateContext())
        {
            ctx.Users.Single(u => u.Id == _akun).IsActive = true;
            ctx.SaveChanges();
        }

        Assert.Equal(new SeparationClosureResult(0, 0, 0, 0), await Jalankan(SaatTutup.AddDays(1)));
        Assert.True(AkunAktif());
        using var cek = _db.CreateContext();
        Assert.Single(cek.WfpEmploymentHistories);
    }

    [Fact]
    public async Task Pegawai_yang_sudah_diterima_kembali_tidak_tertutup_oleh_pemisahan_lama()
    {
        TambahPemisahan();
        using (var ctx = _db.CreateContext())
        {
            ctx.MstEmployees.Single().JoinDate = new DateTime(2027, 1, 21);
            ctx.SaveChanges();
        }

        Assert.Equal(new SeparationClosureResult(0, 1, 0, 0), await Jalankan(SaatTutup));
        Assert.True(AkunAktif());
        using var cek = _db.CreateContext();
        Assert.True(cek.MstEmployees.Single().IsActive);
        Assert.NotNull(cek.TrxEmployeeSeparations.Single().CompletedAt);
    }

    [Fact]
    public async Task Bawahan_tanpa_atasan_disebut_di_pemberitahuan()
    {
        TambahPemisahan();
        using (var ctx = _db.CreateContext())
        {
            var bawahan = Guid.NewGuid();
            ctx.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = bawahan, ProfileCode = "WFP-UJI-2", DisplayName = "Sari Uji", UserType = UserType.Employee, IsActive = true });
            ctx.WfpManagerAssignments.Add(new WfpManagerAssignment { WorkforceProfileId = bawahan, ManagerWorkforceProfileId = _profil, IsActive = true, EffectiveStartDate = new DateTime(2026, 1, 1) });
            ctx.SaveChanges();
        }

        await Jalankan(SaatTutup);

        Assert.Contains("Masih ada 1 pegawai", Assert.Single(Pemberitahuan()).Body);
    }

    // Skorsing berakhir sesudah pegawai keluar: worker skorsing tidak boleh menghidupkan kembali akunnya.
    [Fact]
    public async Task Skorsing_yang_berakhir_tidak_menghidupkan_akun_mantan_pegawai()
    {
        TambahPemisahan();
        var skorsing = Guid.NewGuid();
        using (var ctx = _db.CreateContext())
        {
            ctx.HrdDisciplinarySuspensions.Add(new HrdDisciplinarySuspension { SuspensionId = skorsing, InvestigationId = Guid.NewGuid(), EmployeeId = _pegawai, SuspensionNumber = "SKR-UJI-1", StartDate = HariTerakhir.AddDays(-10), ExpectedEndDate = HariTerakhir.AddDays(5), ActualEndDate = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc), Status = "CompletedReinstated" });
            ctx.HrdSuspensionAccessActions.Add(new HrdSuspensionAccessAction { Id = Guid.NewGuid(), SuspensionId = skorsing, EmployeeId = _pegawai, UserId = _akun, ActionType = HrdSuspensionAccessAction.ActionLocked, WasActiveBefore = true, ActionAt = HariTerakhir.AddDays(-10) });
            ctx.SaveChanges();
        }
        await Jalankan(SaatTutup);

        var services = new ServiceCollection();
        services.AddScoped(_ => _db.CreateContext());
        services.AddScoped<IHrdNotificationService>(sp => new HrdNotificationService(sp.GetRequiredService<ApplicationDbContext>(), new HubTidakAda(), NullLogger<HrdNotificationService>.Instance));
        await using var provider = services.BuildServiceProvider();
        var worker = new ItAccessRevocationSyncWorker(provider.GetRequiredService<IServiceScopeFactory>(), NullLogger<ItAccessRevocationSyncWorker>.Instance);
        await worker.StartAsync(CancellationToken.None);
        HrdSuspensionAccessAction? pulih = null;
        for (var i = 0; i < 40 && pulih == null; i++)
        {
            await Task.Delay(250);
            using var ctx = _db.CreateContext();
            pulih = ctx.HrdSuspensionAccessActions.AsNoTracking().FirstOrDefault(x => x.ActionType == HrdSuspensionAccessAction.ActionRestored);
        }
        await worker.StopAsync(CancellationToken.None);

        Assert.NotNull(pulih);
        Assert.Contains("pegawai sudah tidak aktif", pulih!.Notes);
        Assert.False(AkunAktif());
    }

    // Mantan pegawai diterima kembali di unit lain: penempatan lama yang sudah berakhir tidak menahan penempatan baru.
    [Fact]
    public async Task Penerimaan_kembali_mendapat_penempatan_baru()
    {
        TambahPemisahan();
        await Jalankan(SaatTutup);
        using (var ctx = _db.CreateContext())
        {
            ctx.Set<WfpSalaryAssignment>().Add(new WfpSalaryAssignment { WorkforceProfileId = _profil, SalaryStructureId = Guid.NewGuid(), SalaryGradeId = Guid.NewGuid(), BaseSalary = 5_000_000, IsPrimary = true, EffectiveStartDate = new DateTime(2025, 1, 1) });
            ctx.SaveChanges();
        }

        using (var ctx = _db.CreateContext())
        {
            await new WfpNewHireAssignmentService(ctx).AssignNewHirePlacementAndSalaryAsync(
                _profil, Guid.NewGuid(), _unitBaru, _pos, Guid.NewGuid(), 6_000_000, new DateTime(2027, 3, 1), _akunSdm);
            await ctx.SaveChangesAsync();
        }

        using var cek = _db.CreateContext();
        var aktif = Assert.Single(cek.WfpOrganizationAssignments.Where(x => x.IsActive));
        Assert.Equal((_unitBaru, (DateTime?)null), (aktif.OrganizationUnitId!.Value, aktif.EffectiveEndDate));
        Assert.Equal(_unitBaru, Assert.Single(cek.WfpPositionAssignments.Where(x => x.IsActive)).OrganizationUnitId);
        Assert.Equal(2, cek.WfpOrganizationAssignments.Count());
    }

    private sealed class HubTidakAda : IHubContext<HrNotificationHub>
    {
        public IHubClients Clients => throw new NotSupportedException("SignalR tidak dipakai di harness");
        public IGroupManager Groups => throw new NotSupportedException("SignalR tidak dipakai di harness");
    }
}

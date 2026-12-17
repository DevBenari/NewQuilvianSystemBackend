using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using I = QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs.WorkforceDataReadinessItemCodes;
using S = QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs.WorkforceDataReadinessStatuses;

namespace QuilvianSystemBackend.Tests.HumanResource;

// PLANNING_PELENGKAPAN_DATA_SELURUH_PEGAWAI.md: uji aturan 5.1 (Lengkapi RS & Unit) + Fase 2 (pimpinan tertinggi).
public sealed class WorkforcePlacementCompletionTests : IDisposable
{
    private static readonly DateTime Sekarang = new(2026, 12, 11, 3, 0, 0, DateTimeKind.Utc);

    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _legalEntity = Guid.NewGuid();
    private readonly Guid _rsUtama = Guid.NewGuid();
    private readonly Guid _rsLain = Guid.NewGuid();
    private readonly Guid _deptKep = Guid.NewGuid();
    private readonly Guid _deptMedis = Guid.NewGuid();
    private readonly Guid _jabPerawat = Guid.NewGuid();
    private readonly Guid _jabDirektur = Guid.NewGuid();
    private readonly Guid _unitRawatInap = Guid.NewGuid();
    private readonly Guid _unitIgd = Guid.NewGuid();
    private readonly Guid _unitRsLain = Guid.NewGuid();
    private readonly Guid _actor = Guid.NewGuid();

    public WorkforcePlacementCompletionTests()
    {
        using var ctx = _db.CreateContext();
        ctx.MstHospitalSites.AddRange(
            new MstHospitalSite { Id = _rsUtama, LegalEntityId = _legalEntity, SiteCode = "SITE-MMC-001", SiteName = "RS MMC", IsMainSite = true, IsActive = true },
            new MstHospitalSite { Id = _rsLain, LegalEntityId = _legalEntity, SiteCode = "SITE-OTH-002", SiteName = "RS Cabang", IsMainSite = false, IsActive = true });
        ctx.MstDepartments.AddRange(
            new MstDepartment { Id = _deptKep, DepartmentCode = "KEP", DepartmentName = "Keperawatan", IsActive = true },
            new MstDepartment { Id = _deptMedis, DepartmentCode = "MED", DepartmentName = "Medis", IsActive = true });
        ctx.MstPositions.AddRange(
            new MstPosition { Id = _jabPerawat, PositionCode = "PRW", PositionName = "Perawat Rawat Inap", IsActive = true },
            new MstPosition { Id = _jabDirektur, PositionCode = "DIR", PositionName = "Direktur Utama", IsActive = true });
        ctx.MstOrganizationUnits.AddRange(
            new MstOrganizationUnit { Id = _unitRawatInap, LegalEntityId = _legalEntity, HospitalSiteId = _rsUtama, DepartmentId = _deptKep, UnitCode = "RI", UnitName = "Instalasi Rawat Inap", UnitType = "Installation", IsActive = true },
            new MstOrganizationUnit { Id = _unitIgd, LegalEntityId = _legalEntity, HospitalSiteId = _rsUtama, DepartmentId = _deptMedis, UnitCode = "IGD", UnitName = "Instalasi Gawat Darurat", UnitType = "Installation", IsActive = true },
            new MstOrganizationUnit { Id = _unitRsLain, LegalEntityId = _legalEntity, HospitalSiteId = _rsLain, DepartmentId = _deptKep, UnitCode = "RI-2", UnitName = "Rawat Inap Cabang", UnitType = "Installation", IsActive = true });
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private (Guid Employee, Guid Profile) Pegawai(string nama, Guid? dept = null, Guid? pos = null, bool aktif = true)
    {
        using var ctx = _db.CreateContext();
        var profile = Guid.NewGuid();
        var employee = Guid.NewGuid();
        ctx.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = profile, ProfileCode = "WFP-" + nama, DisplayName = nama, UserType = UserType.Employee, IsActive = true });
        ctx.MstEmployees.Add(new MstEmployee
        {
            Id = employee, WorkforceProfileId = profile, EmployeeCode = "EMP-" + nama, EmployeeNumber = "NIP-" + nama, FullName = nama,
            BirthDate = new DateTime(1995, 4, 4, 0, 0, 0, DateTimeKind.Utc), IdentityType = "KTP", IdentityNumber = Guid.NewGuid().ToString("N")[..16],
            Email = nama.ToLowerInvariant().Replace(" ", "") + "@rs.local", PrimaryDepartmentId = dept ?? _deptKep, PrimaryPositionId = pos ?? _jabPerawat,
            WorkforceTypeId = Guid.NewGuid(), EmployeeCategoryId = Guid.NewGuid(), EmploymentTypeId = Guid.NewGuid(), EmploymentStatusId = Guid.NewGuid(),
            JoinDate = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc), IsActive = aktif,
        });
        ctx.SaveChanges();
        return (employee, profile);
    }

    private Guid Penempatan(Guid profile, Guid? rs, Guid? unit, DateTime? endDate = null)
    {
        using var ctx = _db.CreateContext();
        var id = Guid.NewGuid();
        ctx.WfpOrganizationAssignments.Add(new WfpOrganizationAssignment
        {
            Id = id, WorkforceProfileId = profile, DepartmentId = _deptKep, PositionId = _jabPerawat, HospitalSiteId = rs, OrganizationUnitId = unit,
            AssignmentType = "Primary", IsPrimary = true, EffectiveStartDate = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc), EffectiveEndDate = endDate, IsActive = true,
        });
        ctx.SaveChanges();
        return id;
    }

    private void Atasan(Guid bawahanProfile, Guid atasanProfile)
    {
        using var ctx = _db.CreateContext();
        ctx.WfpManagerAssignments.Add(new WfpManagerAssignment
        {
            WorkforceProfileId = bawahanProfile, ManagerWorkforceProfileId = atasanProfile, ManagerType = "Direct", IsPrimaryManager = true,
            CanApproveRequests = true, EffectiveStartDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), IsActive = true,
        });
        ctx.SaveChanges();
    }

    private WorkforcePlacementCompletionService CompletionSvc() => new(_db.CreateContext());

    private HrdWorkforceDataReadinessService ReadinessSvc()
    {
        var ctx = _db.CreateContext();
        return new HrdWorkforceDataReadinessService(ctx, new PayrollHrdSourceReader(ctx), new PayrollStatutoryPolicyResolver(ctx));
    }

    [Fact]
    public async Task Lengkapi_mengisi_kolom_kosong_tanpa_menimpa_kolom_terisi_dan_melewati_yang_tidak_memenuhi()
    {
        var kosongSemua = Pegawai("Andi");
        var penKosong = Penempatan(kosongSemua.Profile, null, null);

        var hanyaUnitTerisi = Pegawai("Siti"); // seperti Siti/IGD: unit sudah terisi, tinggal RS
        var penSiti = Penempatan(hanyaUnitTerisi.Profile, null, _unitIgd);

        var sudahLengkap = Pegawai("Mira");
        Penempatan(sudahLengkap.Profile, _rsUtama, _unitRawatInap);

        var rsBerbeda = Pegawai("Budi");
        Penempatan(rsBerbeda.Profile, _rsLain, null);

        var tanpaPenempatan = Pegawai("Cici");
        Penempatan(tanpaPenempatan.Profile, null, null, endDate: new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc));

        var options = await CompletionSvc().GetOptionsAsync(Sekarang);
        Assert.Single(options.Departments);
        Assert.Equal(3, options.Departments[0].IncompleteCount); // Andi, Siti, Budi (Mira lengkap, Cici tidak berlaku)

        var result = await CompletionSvc().CompleteAsync(new CompleteWorkforcePlacementRequest
        {
            HospitalSiteId = _rsUtama,
            OrganizationUnitId = _unitRawatInap,
            EmployeeIds = new List<Guid> { kosongSemua.Employee, hanyaUnitTerisi.Employee, sudahLengkap.Employee, rsBerbeda.Employee, tanpaPenempatan.Employee }
        }, _actor, Sekarang);

        Assert.True(result.Success, result.Message);
        Assert.Equal(2, result.Data!.UpdatedCount);
        Assert.Equal(3, result.Data.Skipped.Count);
        Assert.Contains(result.Data.Skipped, x => x.EmployeeId == sudahLengkap.Employee && x.Reason.Contains("SK Mutasi"));
        Assert.Contains(result.Data.Skipped, x => x.EmployeeId == rsBerbeda.Employee && x.Reason.Contains("RS penempatan berbeda"));
        Assert.Contains(result.Data.Skipped, x => x.EmployeeId == tanpaPenempatan.Employee && x.Reason.Contains("Tidak ada penempatan utama berlaku"));

        using var verify = _db.CreateContext();
        var updatedAndi = verify.WfpOrganizationAssignments.Single(x => x.Id == penKosong);
        Assert.Equal(_rsUtama, updatedAndi.HospitalSiteId);
        Assert.Equal(_unitRawatInap, updatedAndi.OrganizationUnitId);
        Assert.Equal(_actor, updatedAndi.UpdateBy);

        var updatedSiti = verify.WfpOrganizationAssignments.Single(x => x.Id == penSiti);
        Assert.Equal(_rsUtama, updatedSiti.HospitalSiteId);
        Assert.Equal(_unitIgd, updatedSiti.OrganizationUnitId); // unit lama TIDAK ditimpa!
    }

    [Fact]
    public async Task Lengkapi_menolak_unit_beda_RS_pilihan_kosong_ganda_dan_lebih_dari_200()
    {
        var emp = Pegawai("Dina");
        Penempatan(emp.Profile, null, null);

        var kosong = await CompletionSvc().CompleteAsync(new CompleteWorkforcePlacementRequest
        {
            HospitalSiteId = Guid.Empty,
            OrganizationUnitId = _unitRawatInap,
            EmployeeIds = new List<Guid> { emp.Employee }
        }, _actor, Sekarang);
        Assert.False(kosong.Success);
        Assert.Equal(400, kosong.StatusCode);

        var bedaRs = await CompletionSvc().CompleteAsync(new CompleteWorkforcePlacementRequest
        {
            HospitalSiteId = _rsUtama,
            OrganizationUnitId = _unitRsLain,
            EmployeeIds = new List<Guid> { emp.Employee }
        }, _actor, Sekarang);
        Assert.False(bedaRs.Success);
        Assert.Equal(400, bedaRs.StatusCode);
        Assert.Contains("Unit tidak berada di rumah sakit", bedaRs.Message);

        var ganda = await CompletionSvc().CompleteAsync(new CompleteWorkforcePlacementRequest
        {
            HospitalSiteId = _rsUtama,
            OrganizationUnitId = _unitRawatInap,
            EmployeeIds = new List<Guid> { emp.Employee, emp.Employee }
        }, _actor, Sekarang);
        Assert.False(ganda.Success);
        Assert.Equal(400, ganda.StatusCode);

        var lebih200 = await CompletionSvc().CompleteAsync(new CompleteWorkforcePlacementRequest
        {
            HospitalSiteId = _rsUtama,
            OrganizationUnitId = _unitRawatInap,
            EmployeeIds = Enumerable.Range(0, 201).Select(_ => Guid.NewGuid()).ToList()
        }, _actor, Sekarang);
        Assert.False(lebih200.Success);
        Assert.Equal(400, lebih200.StatusCode);
    }

    [Fact]
    public async Task Pimpinan_tertinggi_dinilai_tidak_berlaku_sedangkan_kepala_unit_tanpa_atasan_tetap_belum_ada()
    {
        var direktur = Pegawai("Hendra", _deptMedis, _jabDirektur);
        var kabag = Pegawai("Hartini");
        var staf = Pegawai("Yudha");
        var kepalaUnitLepas = Pegawai("Wulan"); // tanpa atasan, hanya membawahi 0 orang

        Atasan(kabag.Profile, direktur.Profile);
        Atasan(staf.Profile, kabag.Profile);

        var list = await ReadinessSvc().GetListAsync(new WorkforceDataReadinessQuery { Status = "All", PageSize = 50 }, Sekarang);
        Assert.True(list.Success);

        var barisDirektur = list.Data!.Items.Single(x => x.EmployeeId == direktur.Employee);
        var atasanDirektur = barisDirektur.Items.Single(x => x.Code == I.Manager);
        Assert.Equal(S.NotApplicable, atasanDirektur.Status);
        Assert.Equal("Tidak berlaku", atasanDirektur.StatusLabel);
        Assert.Contains("Pimpinan tertinggi", atasanDirektur.Note);

        // Detail satu pegawai juga tetap mengenali pimpinan tertinggi.
        var detailDirektur = await ReadinessSvc().GetDetailAsync(direktur.Employee, false, Sekarang);
        Assert.True(detailDirektur.Success);
        Assert.Equal(S.NotApplicable, detailDirektur.Data!.Items.Single(x => x.Code == I.Manager).Status);

        var barisWulan = list.Data.Items.Single(x => x.EmployeeId == kepalaUnitLepas.Employee);
        Assert.Equal(S.Missing, barisWulan.Items.Single(x => x.Code == I.Manager).Status);
    }

    [Fact]
    public async Task Pimpinan_tanpa_atasan_seri_tidak_ada_yang_dipilih()
    {
        var pimpinanA = Pegawai("PimpinanA");
        var stafA = Pegawai("StafA");
        var pimpinanB = Pegawai("PimpinanB");
        var stafB = Pegawai("StafB");

        Atasan(stafA.Profile, pimpinanA.Profile);
        Atasan(stafB.Profile, pimpinanB.Profile);

        var list = await ReadinessSvc().GetListAsync(new WorkforceDataReadinessQuery { Status = "All", PageSize = 50 }, Sekarang);
        Assert.True(list.Success);
        Assert.Equal(S.Missing, list.Data!.Items.Single(x => x.EmployeeId == pimpinanA.Employee).Items.Single(x => x.Code == I.Manager).Status);
        Assert.Equal(S.Missing, list.Data.Items.Single(x => x.EmployeeId == pimpinanB.Employee).Items.Single(x => x.Code == I.Manager).Status);
    }
}

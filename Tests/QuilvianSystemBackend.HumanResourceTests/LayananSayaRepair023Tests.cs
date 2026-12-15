using System.Reflection;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Controllers;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OvertimeManagement.Controllers;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Controllers;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Security;
using Xunit;

namespace QuilvianSystemBackend.Tests.HumanResource;

// PLAN-REPAIR-023 (3 Des 2026): hak dasar layanan mandiri otomatis bagi akun yang terhubung data pegawai aktif,
// plus penjaga kepemilikan pada endpoint yang ikut dibuka (Sanggah Nilai, realisasi lembur ESS).
public sealed class LayananSayaRepair023Tests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();

    private readonly Guid _pegawai = Guid.NewGuid();
    private readonly Guid _pegawaiNonaktif = Guid.NewGuid();
    private readonly Guid _tanpaDataPegawai = Guid.NewGuid();
    private readonly Guid _viaProfil = Guid.NewGuid();

    public LayananSayaRepair023Tests()
    {
        using var ctx = _db.CreateContext();
        var aktif = Karyawan(ctx, 1, "Novi", aktif: true);
        var nonaktif = Karyawan(ctx, 2, "Rudi", aktif: false);
        var lewatProfil = Karyawan(ctx, 3, "Sari", aktif: true);

        ctx.Users.AddRange(
            Akun(_pegawai, employeeId: aktif.Id, workforceProfileId: null),
            Akun(_pegawaiNonaktif, employeeId: nonaktif.Id, workforceProfileId: null),
            Akun(_tanpaDataPegawai, employeeId: null, workforceProfileId: null),
            // Akun yang hanya menyimpan WorkforceProfileId (tanpa EmployeeId) tetap dikenali lewat MstEmployee.WorkforceProfileId.
            Akun(_viaProfil, employeeId: null, workforceProfileId: lewatProfil.WorkforceProfileId));

        Daftar(ctx, "MyLeaveRequest", "Read");
        Daftar(ctx, "MyLeaveRequest", "Create");
        Daftar(ctx, "MyPayslip", "Read");
        Daftar(ctx, "RestitutionClaim", "ViewOwn");
        Daftar(ctx, "RestitutionClaim", "ApproveFinal");
        Daftar(ctx, "OvertimePlan", "ViewSelf");
        Daftar(ctx, "OvertimePlan", "CancelSelf");
        Daftar(ctx, "MyOvertime", "Read", systemOnly: true);
        // Jasa Medis: dua aksi penerima ikut hak dasar, aksi petugas tidak.
        Daftar(ctx, "MedicalFeeDoctorReviews", "ViewMine");
        Daftar(ctx, "MedicalFeeDoctorReviews", "Respond");
        Daftar(ctx, "MedicalFeeDoctorReviews", "Monitor");
        Daftar(ctx, "MedicalFeeServiceFees", "View");
        Daftar(ctx, "MedicalFeeServiceFees", "Verify");
        Daftar(ctx, "MedicalFeePeriods", "Read");
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private static ApplicationUser Akun(Guid id, Guid? employeeId, Guid? workforceProfileId) => new()
    {
        Id = id, UserName = id.ToString(), UserCode = id.ToString("N")[..8], DisplayName = "Uji", UserType = UserType.Employee,
        EmployeeId = employeeId, WorkforceProfileId = workforceProfileId, IsActive = true,
    };

    private static MstEmployee Karyawan(ApplicationDbContext ctx, int n, string nama, bool aktif)
    {
        var e = new MstEmployee
        {
            WorkforceProfileId = Guid.NewGuid(), EmployeeCode = $"EMP-{n:000}", EmployeeNumber = $"NIP-{n:000}", FullName = nama, IdentityType = "KTP",
            IdentityNumber = $"3171{n:000000000000}", Email = $"k{n}@uji.local", BirthDate = new DateTime(1990, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            JoinDate = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc), PrimaryDepartmentId = Guid.NewGuid(), PrimaryPositionId = Guid.NewGuid(),
            WorkforceTypeId = Guid.NewGuid(), EmployeeCategoryId = Guid.NewGuid(), EmploymentTypeId = Guid.NewGuid(), EmploymentStatusId = Guid.NewGuid(),
            IsActive = aktif,
        };
        ctx.MstEmployees.Add(e);
        return e;
    }

    private static void Daftar(ApplicationDbContext ctx, string resource, string aksi, bool systemOnly = false)
    {
        var c = ctx.SysControllerAccesses.Local.FirstOrDefault(x => x.ControllerName == resource);
        if (c == null)
        {
            c = new SysControllerAccess { ModuleId = Guid.NewGuid(), ControllerName = resource, DisplayName = resource };
            ctx.SysControllerAccesses.Add(c);
        }
        ctx.SysActionAccesses.Add(new SysActionAccess
        {
            ControllerAccessId = c.Id, ActionName = aksi, DisplayName = aksi, AccessType = "Read", IsSystemOnly = systemOnly,
        });
    }

    private async Task<bool> Boleh(Guid user, string resource, string aksi)
    {
        using var ctx = _db.CreateContext();
        return await Pelaku.Izin(ctx).HasAccessAsync(Pelaku.Sebagai(user).HttpContext!.User, resource, aksi);
    }

    [Fact]
    public async Task Pegawai_aktif_tanpa_kebijakan_jabatan_mendapat_hak_dasar()
    {
        Assert.True(await Boleh(_pegawai, "MyLeaveRequest", "Read"));
        Assert.True(await Boleh(_pegawai, "MyLeaveRequest", "Create"));
        Assert.True(await Boleh(_pegawai, "MyPayslip", "Read"));
        Assert.True(await Boleh(_pegawai, "RestitutionClaim", "ViewOwn"));
        Assert.True(await Boleh(_pegawai, "OvertimePlan", "ViewSelf"));
        Assert.True(await Boleh(_viaProfil, "MyLeaveRequest", "Read"));
    }

    [Fact]
    public async Task Aksi_atasan_SDM_dan_system_only_tidak_ikut_hak_dasar()
    {
        Assert.False(await Boleh(_pegawai, "RestitutionClaim", "ApproveFinal"));
        Assert.False(await Boleh(_pegawai, "OvertimePlan", "CancelSelf"));
        Assert.False(await Boleh(_pegawai, "MyOvertime", "Read"));
        Assert.False(await Boleh(_pegawai, "MyLeaveRequest", "TidakTerdaftar"));
    }

    [Fact]
    public async Task Akun_tanpa_data_pegawai_dan_pegawai_nonaktif_tidak_mendapat_hak_dasar()
    {
        Assert.False(await Boleh(_tanpaDataPegawai, "MyLeaveRequest", "Read"));
        Assert.False(await Boleh(_pegawaiNonaktif, "MyLeaveRequest", "Read"));
    }

    [Fact]
    public async Task Menu_Jasa_Medis_penerima_tampil_bagi_pegawai_aktif_tanpa_membuka_aksi_petugas()
    {
        // Hasil Jasa Saya + Review Draf Jasa.
        Assert.True(await Boleh(_pegawai, "MedicalFeeServiceFees", "View"));
        Assert.True(await Boleh(_pegawai, "MedicalFeeDoctorReviews", "ViewMine"));
        Assert.True(await Boleh(_pegawai, "MedicalFeeDoctorReviews", "Respond"));
        Assert.True(await Boleh(_viaProfil, "MedicalFeeServiceFees", "View"));

        // Menu petugas (Periode, Monitoring ACC) dan aksi verifikasi tetap diatur per jabatan.
        Assert.False(await Boleh(_pegawai, "MedicalFeePeriods", "Read"));
        Assert.False(await Boleh(_pegawai, "MedicalFeeDoctorReviews", "Monitor"));
        Assert.False(await Boleh(_pegawai, "MedicalFeeServiceFees", "Verify"));

        // Akun tanpa data pegawai aktif tidak ikut.
        Assert.False(await Boleh(_tanpaDataPegawai, "MedicalFeeServiceFees", "View"));
        Assert.False(await Boleh(_pegawaiNonaktif, "MedicalFeeDoctorReviews", "ViewMine"));

        // Daftar izin efektif untuk sidebar harus sama dengan penjaga.
        using var ctx = _db.CreateContext();
        var set = await Pelaku.Izin(ctx).GetEffectivePermissionsAsync(Pelaku.Sebagai(_pegawai).HttpContext!.User);
        var kunci = set.Permissions.Select(p => $"{p.Resource}:{p.Action}").ToHashSet();
        Assert.Contains("MedicalFeeServiceFees:View", kunci);
        Assert.Contains("MedicalFeeDoctorReviews:ViewMine", kunci);
        Assert.Contains("MedicalFeeDoctorReviews:Respond", kunci);
        Assert.DoesNotContain("MedicalFeePeriods:Read", kunci);
        Assert.DoesNotContain("MedicalFeeDoctorReviews:Monitor", kunci);
        Assert.DoesNotContain("MedicalFeeServiceFees:Verify", kunci);
    }

    [Fact]
    public async Task Daftar_izin_efektif_sama_dengan_penjaga()
    {
        using var ctx = _db.CreateContext();
        var set = await Pelaku.Izin(ctx).GetEffectivePermissionsAsync(Pelaku.Sebagai(_pegawai).HttpContext!.User);
        var kunci = set.Permissions.Select(p => $"{p.Resource}:{p.Action}").ToHashSet();

        Assert.Contains("MyLeaveRequest:Read", kunci);
        Assert.Contains("MyLeaveRequest:Create", kunci);
        Assert.Contains("MyPayslip:Read", kunci);
        Assert.Contains("RestitutionClaim:ViewOwn", kunci);
        Assert.Contains("OvertimePlan:ViewSelf", kunci);
        Assert.DoesNotContain("RestitutionClaim:ApproveFinal", kunci);
        Assert.DoesNotContain("OvertimePlan:CancelSelf", kunci);
        Assert.DoesNotContain("MyOvertime:Read", kunci);

        using var ctx2 = _db.CreateContext();
        var kosong = await Pelaku.Izin(ctx2).GetEffectivePermissionsAsync(Pelaku.Sebagai(_tanpaDataPegawai).HttpContext!.User);
        Assert.Empty(kosong.Permissions);
    }

    [Fact]
    public void Setiap_pasangan_hak_dasar_dipakai_endpoint_nyata()
    {
        var dipakai = typeof(PerformanceCalibrationController).Assembly.GetTypes()
            .SelectMany(t => t.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly))
            .SelectMany(m => m.GetCustomAttributes<AccessPermissionAttribute>())
            .Select(a => $"{a.Arguments![0]}:{a.Arguments[1]}")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var salahKetik = EmployeeSelfServiceBaseline.ExplicitPairs
            .Select(p => $"{p.Resource}:{p.Action}")
            .Where(k => !dipakai.Contains(k))
            .ToList();
        Assert.Empty(salahKetik);

        // Resource bertanda "*" wajib bernama My* (milik sendiri menurut konvensi Areas/SelfServices).
        Assert.All(EmployeeSelfServiceBaseline.WildcardResources, r => Assert.StartsWith("My", r));
    }

    [Fact]
    public void Sanggah_nilai_dan_realisasi_lembur_ESS_tidak_lagi_menerima_ID_pegawai_dari_query()
    {
        var sanggah = typeof(PerformanceCalibrationController).GetMethod(nameof(PerformanceCalibrationController.SubmitDispute))!;
        Assert.DoesNotContain(sanggah.GetParameters(), p => p.Name == "staffId");

        // Daftar kelas untuk pegawai memakai hak pendaftaran (hak dasar), bukan TrainingSession : Read milik Diklat.
        var kelas = typeof(TrainingEnrollmentsController).GetMethod(nameof(TrainingEnrollmentsController.GetOpenSessions))!;
        var izinKelas = kelas.GetCustomAttribute<AccessPermissionAttribute>()!;
        Assert.Equal("TrainingEnrollment", izinKelas.Arguments![0]);
        Assert.Equal("Submit", izinKelas.Arguments[1]);

        var riwayat = typeof(OvertimeRealizationEssController).GetMethod(nameof(OvertimeRealizationEssController.GetMyRealizations))!;
        Assert.DoesNotContain(riwayat.GetParameters(), p => p.Name == "workforceProfileId");
    }
}

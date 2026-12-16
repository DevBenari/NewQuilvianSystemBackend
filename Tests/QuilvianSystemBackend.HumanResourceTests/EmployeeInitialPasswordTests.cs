using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLAN-REPAIR-041: akun pegawai hasil rekrutmen dibuat saat serah terima, sebelum data master pegawainya ada.
/// Sandi awalnya tanggal lahir pelamar; dulu tanggal bawaan sistem sehingga semua pegawai baru bersandi sama.
/// </summary>
public sealed class EmployeeInitialPasswordTests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _dept = Guid.NewGuid(), _pos = Guid.NewGuid(), _profil = Guid.NewGuid();

    public EmployeeInitialPasswordTests()
    {
        using var ctx = _db.CreateContext();
        ctx.MstDepartments.Add(new MstDepartment { Id = _dept, DepartmentCode = "KEP", DepartmentName = "Keperawatan", IsActive = true });
        ctx.MstPositions.Add(new MstPosition { Id = _pos, DepartmentId = _dept, PositionCode = "PRW-IGD", PositionName = "Perawat IGD", IsActive = true });
        ctx.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = _profil, ProfileCode = "WFP-UJI-0041", DisplayName = "Rani Uji", UserType = UserType.Employee, PrimaryPositionId = _pos, PrimaryDepartmentId = _dept });
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private void SerahTerima(DateOnly tanggalLahir)
    {
        using var ctx = _db.CreateContext();
        var pelamar = new HrdCandidate { Id = Guid.NewGuid(), CandidateCode = "CAN-UJI-41", NationalIdNumber = "9999011998050041", FullName = "Rani Uji", Gender = "Perempuan", BirthDate = tanggalLahir, Email = "rani@uji.test", PhoneNumber = "081299000041" };
        ctx.Set<HrdCandidate>().Add(pelamar);
        ctx.HrdCandidateHiringHandoffs.Add(new HrdCandidateHiringHandoff { Id = Guid.NewGuid(), HandoffNumber = "HND-UJI-41", OfferId = Guid.NewGuid(), CandidateId = pelamar.Id, WorkforceProfileId = _profil, CreateDateTime = DateTime.UtcNow });
        ctx.SaveChanges();
    }

    private void DataPegawai(DateTime tanggalLahir)
    {
        using var ctx = _db.CreateContext();
        ctx.MstEmployees.Add(new MstEmployee
        {
            WorkforceProfileId = _profil, EmployeeCode = "EMP-41", EmployeeNumber = "NIP-41", FullName = "Rani Uji", IdentityType = "KTP", IdentityNumber = "9999011998050041", Email = "rani@uji.test",
            BirthDate = tanggalLahir, JoinDate = new DateTime(2026, 12, 14), PrimaryDepartmentId = _dept, PrimaryPositionId = _pos, WorkforceTypeId = Guid.NewGuid(), EmployeeCategoryId = Guid.NewGuid(),
            EmploymentTypeId = Guid.NewGuid(), EmploymentStatusId = Guid.NewGuid(), IsActive = true,
        });
        ctx.SaveChanges();
    }

    private async Task<(bool Success, string Message, ApplicationUser? User, string? InitialPassword)> BuatAkun()
    {
        using var ctx = _db.CreateContext();
        return await new EmployeeUserAccountService(ctx, Pengelola(ctx)).CreateForWorkforceProfileAsync(_profil, Guid.NewGuid());
    }

    // Aturan sandi sama dengan Program.cs.
    private static UserManager<ApplicationUser> Pengelola(ApplicationDbContext ctx)
    {
        var opsi = new IdentityOptions();
        opsi.Password.RequireNonAlphanumeric = false;
        opsi.Password.RequiredLength = 8;
        return new UserManager<ApplicationUser>(
            new UserStore<ApplicationUser, ApplicationRole, ApplicationDbContext, Guid>(ctx), Options.Create(opsi), new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(), [new PasswordValidator<ApplicationUser>()],
            new UpperInvariantLookupNormalizer(), new IdentityErrorDescriber(), null!, NullLogger<UserManager<ApplicationUser>>.Instance);
    }

    private async Task<bool> SandiCocok(string sandi)
    {
        using var ctx = _db.CreateContext();
        return await Pengelola(ctx).CheckPasswordAsync(ctx.Users.Single(u => u.WorkforceProfileId == _profil), sandi);
    }

    [Fact]
    public async Task Pegawai_hasil_rekrutmen_memakai_tanggal_lahir_pelamar()
    {
        SerahTerima(new DateOnly(1998, 5, 14));

        var hasil = await BuatAkun();

        Assert.True(hasil.Success, hasil.Message);
        Assert.True(hasil.User!.MustChangePassword);
        Assert.True(await SandiCocok("14May1998"));
        Assert.False(await SandiCocok("01Jan1990"));
        Assert.False(await SandiCocok("Quilvian@01011990"));
    }

    [Fact]
    public async Task Data_pegawai_didahulukan_dari_data_pelamar()
    {
        SerahTerima(new DateOnly(1998, 5, 14));
        DataPegawai(new DateTime(1998, 5, 15));

        Assert.True((await BuatAkun()).Success);
        Assert.True(await SandiCocok("15May1998"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Tanpa_tanggal_lahir_akun_tidak_dibuat(bool adaPelamar)
    {
        if (adaPelamar) SerahTerima(default);

        var hasil = await BuatAkun();

        Assert.False(hasil.Success);
        Assert.StartsWith("Tanggal lahir pegawai belum terisi", hasil.Message);
        using var cek = _db.CreateContext();
        Assert.Empty(cek.Users.Where(u => u.WorkforceProfileId == _profil));
    }
}

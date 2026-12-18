using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Controllers;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLAN-REPAIR-043: petugas mereset sandi pegawai yang lupa. Contoh: Novi lupa sandi barunya dan akunnya terkunci sesudah
/// lima kali salah; sesudah direset, Novi masuk dengan tanggal lahirnya dan langsung diminta membuat sandi baru.
/// </summary>
public sealed class AccountPasswordResetTests : IDisposable
{
    private const string SandiLama = "SandiLama#1";
    private static readonly DateTime Lahir = new(1995, 4, 4);

    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly ServiceProvider _provider;
    private readonly Guid _novi = Guid.NewGuid(), _petugas = Guid.NewGuid(), _super = Guid.NewGuid();

    public AccountPasswordResetTests()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDataProtection();
        services.AddScoped(_ => _db.CreateContext());
        services.AddIdentityCore<ApplicationUser>(o => { o.Password.RequireNonAlphanumeric = false; o.Password.RequiredLength = 8; })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();
        _provider = services.BuildServiceProvider();

        Akun(_novi, "novi", UserType.Employee).GetAwaiter().GetResult();
        Akun(_petugas, "petugas", UserType.Employee).GetAwaiter().GetResult();
        Akun(_super, "super", UserType.SuperAdmin).GetAwaiter().GetResult();
    }

    public void Dispose()
    {
        _provider.Dispose();
        _db.Dispose();
    }

    private async Task Akun(Guid id, string nama, UserType jenis)
    {
        using var scope = _provider.CreateScope();
        var hasil = await scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>().CreateAsync(
            new ApplicationUser { Id = id, UserName = nama, Email = $"{nama}@uji.local", UserCode = $"USR-{nama}", DisplayName = nama, UserType = jenis, IsActive = true, MustChangePassword = false },
            SandiLama);
        Assert.True(hasil.Succeeded, string.Join("; ", hasil.Errors.Select(x => x.Description)));
    }

    private void Ubah(Guid id, Action<ApplicationUser> ubah)
    {
        using var ctx = _db.CreateContext();
        ubah(ctx.Users.Single(u => u.Id == id));
        ctx.SaveChanges();
    }

    private async Task<AccountPasswordResetResult> Reset(Guid? target, DateTime? lahir, Guid? pelaku = null)
    {
        using var scope = _provider.CreateScope();
        var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var layanan = new AccountPasswordResetService(scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(), Pelaku.Izin(ctx));
        var id = (pelaku ?? _petugas).ToString();
        var petugas = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, id), new Claim("user_id", id)], "Uji"));
        return await layanan.ResetAsync(target == null ? null : ctx.Users.Single(u => u.Id == target), lahir, petugas);
    }

    private async Task<bool> SandiCocok(Guid id, string sandi)
    {
        using var scope = _provider.CreateScope();
        var manager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        return await manager.CheckPasswordAsync((await manager.FindByIdAsync(id.ToString()))!, sandi);
    }

    [Fact]
    public async Task Sandi_kembali_ke_tanggal_lahir_kunci_dibuka_dan_wajib_diganti()
    {
        Ubah(_novi, u => { u.LockoutEnd = DateTimeOffset.UtcNow.AddHours(1); u.AccessFailedCount = 4; });

        var hasil = await Reset(_novi, Lahir);

        Assert.True(hasil.IsSuccess, hasil.Message);
        Assert.Contains("04Apr1995", hasil.Message);
        Assert.True(await SandiCocok(_novi, "04Apr1995"));
        Assert.False(await SandiCocok(_novi, SandiLama));
        using var cek = _db.CreateContext();
        var akun = cek.Users.Single(u => u.Id == _novi);
        Assert.Equal((true, (DateTimeOffset?)null, 0), (akun.MustChangePassword, akun.LockoutEnd, akun.AccessFailedCount));
    }

    // Petugas tahu tanggal lahirnya, jadi mereset akun SuperAdmin sama dengan mengambil alih hak penuh.
    [Fact]
    public async Task Akun_SuperAdmin_hanya_direset_SuperAdmin_lain()
    {
        var ditolak = await Reset(_super, Lahir);
        Assert.Equal(403, ditolak.StatusCode);
        Assert.True(await SandiCocok(_super, SandiLama));

        var superLain = Guid.NewGuid();
        await Akun(superLain, "superlain", UserType.SuperAdmin);
        Assert.True((await Reset(_super, Lahir, superLain)).IsSuccess);
    }

    [Fact]
    public async Task Ditolak_untuk_akun_sendiri_akun_nonaktif_dan_tanpa_akun()
    {
        Assert.Contains("lewat Profil", (await Reset(_petugas, Lahir)).Message);
        Assert.Contains("belum memiliki akun", (await Reset(null, Lahir)).Message);

        Ubah(_novi, u => u.IsActive = false);
        Assert.Contains("tidak aktif", (await Reset(_novi, Lahir)).Message);
        Assert.True(await SandiCocok(_novi, SandiLama));
    }

    // Di DB dev banyak dokter bertanggal lahir 1 Januari 2026: isian asal tidak boleh menjadi sandi.
    [Theory]
    [InlineData(null)]
    [InlineData("0001-01-01")]
    [InlineData("2026-01-01")]
    public async Task Tanggal_lahir_kosong_atau_tidak_wajar_ditolak(string? tanggal)
    {
        var hasil = await Reset(_novi, tanggal == null ? null : DateTime.Parse(tanggal));

        Assert.Equal(400, hasil.StatusCode);
        Assert.Contains("Tanggal lahir", hasil.Message);
        Assert.True(await SandiCocok(_novi, SandiLama));
    }

    [Theory]
    [InlineData(typeof(EmployeeController), "ResetEmployeeUserPassword")]
    [InlineData(typeof(DoctorController), "ResetDoctorUserPassword")]
    public void Reset_sandi_meminta_izin_ubah_data(Type controller, string aksi) =>
        Assert.NotNull(controller.GetMethod(aksi)!.GetCustomAttribute<AccessPermissionAttribute>());
}

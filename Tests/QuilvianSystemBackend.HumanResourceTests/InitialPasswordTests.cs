using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Controllers;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Middlewares;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>PLAN-REPAIR-042: akun yang belum mengganti sandi awal hanya bisa memakai layanan login dan ganti sandi.</summary>
public sealed class InitialPasswordTests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _akun = Guid.NewGuid();

    public void Dispose() => _db.Dispose();

    private void Akun(bool wajibGanti)
    {
        using var ctx = _db.CreateContext();
        ctx.Users.Add(new ApplicationUser { Id = _akun, UserName = "bima", UserCode = "USR-42", DisplayName = "Bima Uji", UserType = UserType.Employee, IsActive = true, MustChangePassword = wajibGanti });
        ctx.SaveChanges();
    }

    private async Task<(bool Diteruskan, int Status, string Kode)> Panggil(bool tokenBertanda, params object[] metadata)
    {
        var diteruskan = false;
        var http = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, _akun.ToString()), new Claim(InitialPasswordPolicy.PendingClaim, tokenBertanda ? "true" : "false")], "Uji")),
        };
        http.Response.Body = new MemoryStream();
        http.SetEndpoint(new Endpoint(null, new EndpointMetadataCollection(metadata), "uji"));

        using var ctx = _db.CreateContext();
        await new InitialPasswordMiddleware(_ => { diteruskan = true; return Task.CompletedTask; }).InvokeAsync(http, ctx);

        http.Response.Body.Position = 0;
        var isi = await new StreamReader(http.Response.Body).ReadToEndAsync();
        var kode = isi.Length == 0 ? "" : JsonDocument.Parse(isi).RootElement.GetProperty("errors").GetProperty("code").GetString()!;
        return (diteruskan, http.Response.StatusCode, kode);
    }

    [Theory]
    [InlineData(UserType.Employee, true)]
    [InlineData(UserType.SuperAdmin, true)]
    [InlineData(UserType.PermanentDoctor, true)]
    [InlineData(UserType.GuestDoctor, true)]
    [InlineData(UserType.ExternalUser, true)]
    [InlineData(UserType.SystemUser, false)]
    [InlineData((UserType)0, false)] // akun kiosk dan layar antrean tidak punya jenis pengguna
    public void Hanya_akun_milik_orang_yang_wajib_ganti_sandi(UserType jenis, bool wajib)
    {
        var akun = new ApplicationUser { UserType = jenis, MustChangePassword = true };

        Assert.Equal(wajib, InitialPasswordPolicy.IsChangeRequired(akun, isDeviceAccount: false));
        Assert.False(InitialPasswordPolicy.IsChangeRequired(akun, isDeviceAccount: true));
        akun.MustChangePassword = false;
        Assert.False(InitialPasswordPolicy.IsChangeRequired(akun, isDeviceAccount: false));
    }

    [Fact]
    public async Task Permintaan_lain_ditolak_dengan_kode_yang_dibaca_layar()
    {
        Akun(wajibGanti: true);
        Assert.Equal((false, 403, "PASSWORD_CHANGE_REQUIRED"), await Panggil(tokenBertanda: true));
    }

    [Fact]
    public async Task Layanan_login_dan_alamat_publik_tetap_bisa_dipanggil()
    {
        Akun(wajibGanti: true);
        Assert.True((await Panggil(true, new AllowInitialPasswordAttribute())).Diteruskan);
        Assert.True((await Panggil(true, new AllowAnonymousAttribute())).Diteruskan);
    }

    [Fact]
    public async Task Sesi_tanpa_tanda_tidak_diperiksa()
    {
        Akun(wajibGanti: true);
        Assert.True((await Panggil(tokenBertanda: false)).Diteruskan);
    }

    // Tab lain masih memegang token lama sesudah sandinya diganti.
    [Fact]
    public async Task Sesudah_sandi_diganti_token_lama_langsung_diterima()
    {
        Akun(wajibGanti: false);
        Assert.True((await Panggil(tokenBertanda: true)).Diteruskan);
    }

    // Dokter dan pengguna eksternal tidak otomatis punya izin Profile : Update; ganti sandi awal tidak boleh memintanya.
    [Fact]
    public void Ganti_sandi_awal_tidak_meminta_izin_jabatan()
    {
        var aksi = typeof(AuthController).GetMethod(nameof(AuthController.ChangeInitialPassword))!;

        Assert.Null(aksi.GetCustomAttribute<AccessPermissionAttribute>());
        Assert.NotNull(aksi.GetCustomAttribute<AuthorizeAttribute>());
        Assert.Equal("initial-password", aksi.GetCustomAttribute<HttpPostAttribute>()!.Template);
        Assert.NotNull(typeof(AuthController).GetCustomAttribute<AllowInitialPasswordAttribute>());
    }
}

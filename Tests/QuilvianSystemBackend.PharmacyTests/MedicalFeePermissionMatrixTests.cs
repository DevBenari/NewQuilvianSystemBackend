using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Attributes;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// INT-SAFE (Fase 1, 18 Des 2026): matriks izin modul Medical Fee pada tingkat HTTP.
/// </summary>
/// <remarks>
/// <para>
/// Yang dikunci adalah kontrak izin yang TERPASANG pada endpoint, bukan jawaban 403 saat runtime (itu bergantung pada pemetaan
/// peran-ke-izin milik lingkungan). Polanya sama dengan <see cref="PermissionMatrixTests"/> (Farmasi): refleksi atas atribut yang
/// benar-benar terpasang, bukan pencarian teks.
/// </para>
/// <para>
/// Ditulis tanpa dijalankan (build dan tes NOT RUN). Angka jumlah controller/endpoint dihitung dari source pada 18 Des 2026;
/// bila berbeda saat dijalankan, periksa dulu apakah controller/endpoint baru juga dijaga, baru perbarui angkanya.
/// </para>
/// </remarks>
public class MedicalFeePermissionMatrixTests
{
    private const string ModulMedicalFee = "MEDICAL_FEE_MANAGEMENT";

    private static readonly Assembly AssemblyMedicalFee = typeof(MedicalFeePeriodWindow).Assembly;

    /// <summary>Aksi izin yang hanya membaca. Endpoint non-GET tidak boleh memakainya.</summary>
    private static readonly string[] AksiBaca = ["Read", "View", "ViewMine", "Monitor"];

    private static IEnumerable<Type> Controllers() =>
        AssemblyMedicalFee.GetTypes()
            .Where(x => x.Namespace?.Contains("HealthServices.MedicalFeeManagement") == true
                        && x.Namespace.EndsWith(".Controllers", StringComparison.Ordinal))
            .Where(x => typeof(ControllerBase).IsAssignableFrom(x) && !x.IsAbstract);

    private static IEnumerable<MethodInfo> Aksi(Type controller) =>
        controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(x => x.GetCustomAttributes<HttpMethodAttribute>().Any());

    public static TheoryData<string> NamaController()
    {
        var data = new TheoryData<string>();
        foreach (var controller in Controllers()) data.Add(controller.FullName!);
        return data;
    }

    private static Type Ambil(string nama) => AssemblyMedicalFee.GetType(nama)!;

    private static (string Resource, string Action) Izin(MethodInfo aksi)
    {
        var izin = aksi.GetCustomAttributes<AccessPermissionAttribute>().Single();
        return ((string)izin.Arguments![0]!, (string)izin.Arguments[1]!);
    }

    private static MethodInfo Endpoint(string namaController, string namaMetode) =>
        Aksi(Controllers().Single(x => x.Name == namaController)).Single(x => x.Name == namaMetode);

    // ── Sanity ────────────────────────────────────────────────────────────────────────────

    [Fact]
    public void Modul_medical_fee_memiliki_controller_yang_terdeteksi()
    {
        Assert.NotEmpty(Controllers());
    }

    /// <summary>
    /// Dikunci supaya controller/endpoint baru tidak masuk tanpa ikut diperiksa uji di bawah.
    /// Dihitung dari source 18 Des 2026: 8 controller (6 FeeCalculation + 2 MasterData), 88 endpoint (Fase 5 menambah GetSourceTrace; Fase 6 menambah 3 endpoint jalur Ditahan).
    /// </summary>
    [Fact]
    public void Jumlah_controller_dan_endpoint_medical_fee_sesuai_yang_tercatat()
    {
        var controllers = Controllers().ToList();

        Assert.Equal(8, controllers.Count);
        Assert.Equal(88, controllers.Sum(x => Aksi(x).Count()));
    }

    // ── Login dan pendaftaran modul ───────────────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(NamaController))]
    public void Setiap_controller_menuntut_login(string namaController)
    {
        var controller = Ambil(namaController);

        Assert.True(controller.GetCustomAttribute<AuthorizeAttribute>() is not null,
            $"{controller.Name} tidak menuntut login.");
    }

    [Theory]
    [MemberData(nameof(NamaController))]
    public void Tidak_ada_controller_atau_endpoint_yang_dibebaskan_dari_login(string namaController)
    {
        var controller = Ambil(namaController);

        Assert.Null(controller.GetCustomAttribute<AllowAnonymousAttribute>());
        foreach (var aksi in Aksi(controller))
        {
            Assert.Null(aksi.GetCustomAttribute<AllowAnonymousAttribute>());
        }
    }

    [Theory]
    [MemberData(nameof(NamaController))]
    public void Setiap_controller_terdaftar_pada_modul_medical_fee(string namaController)
    {
        var controller = Ambil(namaController);

        var akses = controller.GetCustomAttribute<AccessControllerAttribute>();

        Assert.True(akses is not null, $"{controller.Name} tidak terdaftar pada modul izin mana pun.");
        Assert.Equal(ModulMedicalFee, akses!.ModuleCode);
        Assert.False(string.IsNullOrWhiteSpace(akses.ControllerName), $"{controller.Name} tanpa ControllerName eksplisit.");
    }

    // ── Izin per endpoint ─────────────────────────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(NamaController))]
    public void Setiap_endpoint_menuntut_tepat_satu_izin(string namaController)
    {
        var controller = Ambil(namaController);

        foreach (var aksi in Aksi(controller))
        {
            var jumlah = aksi.GetCustomAttributes<AccessPermissionAttribute>().Count();
            Assert.True(jumlah == 1, $"{controller.Name}.{aksi.Name} memiliki {jumlah} izin (seharusnya 1).");
        }
    }

    /// <summary>
    /// Izin sebuah endpoint harus atas sumber daya controller-nya sendiri. Izin sumber daya modul lain berarti pemeriksaan
    /// otorisasi menyimpang dari yang ditampilkan di Akses Role.
    /// </summary>
    [Theory]
    [MemberData(nameof(NamaController))]
    public void Izin_endpoint_mengacu_pada_sumber_daya_controllernya_sendiri(string namaController)
    {
        var controller = Ambil(namaController);
        var sumberDaya = controller.GetCustomAttribute<AccessControllerAttribute>()!.ControllerName;

        foreach (var aksi in Aksi(controller))
        {
            Assert.True(Izin(aksi).Resource == sumberDaya,
                $"{controller.Name}.{aksi.Name} memeriksa sumber daya '{Izin(aksi).Resource}', seharusnya '{sumberDaya}'.");
        }
    }

    /// <summary>
    /// Endpoint yang mengubah data tidak boleh hanya menuntut izin baca. Ini penjaga terhadap salah salin atribut
    /// (mis. POST yang tertinggal memakai View).
    /// </summary>
    [Theory]
    [MemberData(nameof(NamaController))]
    public void Endpoint_yang_mengubah_data_tidak_memakai_izin_baca(string namaController)
    {
        var controller = Ambil(namaController);

        foreach (var aksi in Aksi(controller).Where(x => x.GetCustomAttributes<HttpMethodAttribute>().All(h => !h.HttpMethods.Contains("GET"))))
        {
            Assert.True(!AksiBaca.Contains(Izin(aksi).Action),
                $"{controller.Name}.{aksi.Name} mengubah data tetapi hanya menuntut izin '{Izin(aksi).Action}'.");
        }
    }

    /// <summary>Kebalikannya: GET tidak boleh menuntut izin tulis, supaya peran baca-saja tidak terkunci dari layar daftar.</summary>
    [Theory]
    [MemberData(nameof(NamaController))]
    public void Endpoint_get_hanya_memakai_izin_baca(string namaController)
    {
        var controller = Ambil(namaController);

        foreach (var aksi in Aksi(controller).Where(x => x.GetCustomAttributes<HttpMethodAttribute>().Any(h => h.HttpMethods.Contains("GET"))))
        {
            Assert.True(AksiBaca.Contains(Izin(aksi).Action),
                $"{controller.Name}.{aksi.Name} adalah GET tetapi menuntut izin '{Izin(aksi).Action}'.");
        }
    }

    // ── Pemisahan tugas pada aksi sensitif ────────────────────────────────────────────────

    /// <summary>
    /// Pengajuan dan persetujuan koreksi memakai izin berbeda (maker-checker tidak boleh runtuh menjadi satu izin).
    /// Penolakan memakai izin persetujuan.
    /// </summary>
    [Fact]
    public void Pengajuan_dan_persetujuan_koreksi_memakai_izin_berbeda()
    {
        var ajukan = Izin(Endpoint("MedicalFeeServiceFeesController", "RequestAdjustment"));
        var setujui = Izin(Endpoint("MedicalFeeServiceFeesController", "ApproveAdjustment"));
        var tolak = Izin(Endpoint("MedicalFeeServiceFeesController", "RejectAdjustment"));

        Assert.Equal(("MedicalFeeServiceFees", "RequestAdjustment"), ajukan);
        Assert.Equal(("MedicalFeeServiceFees", "ApproveAdjustment"), setujui);
        Assert.Equal(setujui, tolak);
        Assert.NotEqual(ajukan, setujui);
    }

    [Fact]
    public void Pengisian_bruto_pajak_memakai_izin_khusus()
    {
        Assert.Equal(("MedicalFeeServiceFees", "SetTaxGross"), Izin(Endpoint("MedicalFeeServiceFeesController", "SetTaxGross")));
    }

    /// <summary>
    /// Hasil jasa diverifikasi dengan izin Verify (bukan View), dan jejak pembayaran lintas modul hanya baca.
    /// </summary>
    [Fact]
    public void Verifikasi_hasil_jasa_menuntut_izin_verify_dan_jejak_pembayaran_hanya_baca()
    {
        Assert.Equal("Verify", Izin(Endpoint("MedicalFeeServiceFeesController", "Verify")).Action);
        Assert.Equal("Verify", Izin(Endpoint("MedicalFeeServiceFeesController", "BatchVerify")).Action);
        Assert.Equal("View", Izin(Endpoint("MedicalFeeServiceFeesController", "GetPaymentTrace")).Action);
    }

    [Fact]
    public void Persetujuan_dan_penutupan_periode_memakai_izin_terpisah_dari_perhitungan()
    {
        var hitung = Izin(Endpoint("MedicalFeePeriodsController", "Calculate")).Action;
        var setujui = Izin(Endpoint("MedicalFeePeriodsController", "Approve")).Action;
        var tutup = Izin(Endpoint("MedicalFeePeriodsController", "Close")).Action;

        Assert.Equal(3, new[] { hitung, setujui, tutup }.Distinct().Count());
    }

    [Fact]
    public void Penyerahan_ke_finance_membedakan_konfirmasi_dan_pengelolaan()
    {
        Assert.Equal("Acknowledge", Izin(Endpoint("MedicalFeeHandoffsController", "Acknowledge")).Action);
        Assert.Equal("Manage", Izin(Endpoint("MedicalFeeHandoffsController", "Resend")).Action);
        Assert.Equal("Manage", Izin(Endpoint("MedicalFeeHandoffsController", "RerouteEmployeeHandoffs")).Action);
        // Fase 6: melihat kesiapan = View, penilaian ulang = Manage, keputusan manual ke Finance = izin tersendiri.
        Assert.Equal("View", Izin(Endpoint("MedicalFeeHandoffsController", "GetHeldRoutes")).Action);
        Assert.Equal("Manage", Izin(Endpoint("MedicalFeeHandoffsController", "ReassessHeldRoutes")).Action);
        Assert.Equal("DecideHeldRoute", Izin(Endpoint("MedicalFeeHandoffsController", "DecideHeldRoute")).Action);
    }
}

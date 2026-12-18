using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Controllers;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Controllers;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Controllers;
using QuilvianSystemBackend.Attributes;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// INT-SAFE (Fase 1, 18 Des 2026): izin pada jalur hilir jasa medis — Finance (utang jasa medis, pembayaran) dan Payroll
/// (klaim jasa medis, laporan). Pelengkap <see cref="MedicalFeePermissionMatrixTests"/>.
/// </summary>
/// <remarks>
/// Ditulis tanpa dijalankan (build dan tes NOT RUN). Mengunci kontrak izin yang terpasang, bukan jawaban 403 runtime.
/// </remarks>
public class MedicalFeeDownstreamPermissionTests
{
    private static IEnumerable<MethodInfo> Aksi(Type controller) =>
        controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(x => x.GetCustomAttributes<HttpMethodAttribute>().Any());

    private static (string Resource, string Action) Izin(Type controller, string metode)
    {
        var aksi = Aksi(controller).Single(x => x.Name == metode);
        var izin = aksi.GetCustomAttributes<AccessPermissionAttribute>().Single();
        return ((string)izin.Arguments![0]!, (string)izin.Arguments[1]!);
    }

    public static TheoryData<Type> ControllerHilir() => new()
    {
        typeof(FinanceMedicalServicePayablesController),
        typeof(PayrollMedicalFeeIntakeController),
        typeof(PayrollVariableInputsController),
        typeof(PayrollReportsController),
        typeof(FinancePaymentsController),
        typeof(ServiceFeeReportsController),
        typeof(ServiceFeeReconciliationController)
    };

    // ── Umum ──────────────────────────────────────────────────────────────────────────────

    [Theory]
    [MemberData(nameof(ControllerHilir))]
    public void Controller_hilir_menuntut_login_tanpa_pengecualian_anonim(Type controller)
    {
        Assert.NotNull(controller.GetCustomAttribute<AuthorizeAttribute>());
        Assert.Null(controller.GetCustomAttribute<AllowAnonymousAttribute>());

        foreach (var aksi in Aksi(controller))
        {
            Assert.Null(aksi.GetCustomAttribute<AllowAnonymousAttribute>());
            Assert.True(aksi.GetCustomAttributes<AccessPermissionAttribute>().Count() == 1,
                $"{controller.Name}.{aksi.Name} tidak memiliki tepat satu izin.");
        }
    }

    [Theory]
    [MemberData(nameof(ControllerHilir))]
    public void Izin_endpoint_hilir_mengacu_pada_sumber_daya_controllernya(Type controller)
    {
        var sumberDaya = controller.GetCustomAttribute<AccessControllerAttribute>()!.ControllerName;

        foreach (var aksi in Aksi(controller))
        {
            var izin = aksi.GetCustomAttributes<AccessPermissionAttribute>().Single();
            Assert.True((string)izin.Arguments![0]! == sumberDaya,
                $"{controller.Name}.{aksi.Name} memeriksa '{(string)izin.Arguments[0]!}', seharusnya '{sumberDaya}'.");
        }
    }

    // ── Finance: laporan FIN-02 (Fase 9) ──────────────────────────────────────────────────

    [Fact]
    public void Laporan_FIN02_membaca_dengan_read_dan_tab_jasa_dokter_menuntut_ReadFees()
    {
        var c = typeof(ServiceFeeReportsController);

        Assert.Equal(("FinanceServiceFeeReport", "Read"), Izin(c, "GetUnitSummary"));
        Assert.Equal(("FinanceServiceFeeReport", "Read"), Izin(c, "GetTransactions"));
        Assert.Equal(("FinanceServiceFeeReport", "Read"), Izin(c, "GetExceptions"));
        Assert.Equal(("FinanceServiceFeeReport", "ReadFees"), Izin(c, "GetMedicalFees"));
        Assert.All(Aksi(c), a => Assert.NotNull(a.GetCustomAttribute<HttpGetAttribute>()));
    }

    [Fact]
    public void Konsol_rekonsiliasi_FIN03_hanya_membaca_dengan_izin_Read()
    {
        var c = typeof(ServiceFeeReconciliationController);

        Assert.Equal(("FinanceServiceFeeReconciliation", "Read"), Izin(c, "Reconcile"));
        Assert.All(Aksi(c), a => Assert.NotNull(a.GetCustomAttribute<HttpGetAttribute>()));
        Assert.Single(Aksi(c));
    }

    // ── Finance: utang jasa medis ─────────────────────────────────────────────────────────

    [Fact]
    public void Finance_utang_jasa_medis_membaca_dengan_read_dan_mengubah_dengan_izin_khusus()
    {
        var c = typeof(FinanceMedicalServicePayablesController);

        Assert.Equal(("FinanceMedicalServicePayable", "Read"), Izin(c, "GetPaged"));
        Assert.Equal(("FinanceMedicalServicePayable", "Read"), Izin(c, "GetById"));
        Assert.Equal(("FinanceMedicalServicePayable", "Read"), Izin(c, "GetAdjustments"));
        Assert.Equal(("FinanceMedicalServicePayable", "Read"), Izin(c, "Reconcile"));
        Assert.Equal(("FinanceMedicalServicePayable", "Intake"), Izin(c, "Intake"));
    }

    /// <summary>
    /// Persetujuan dan penolakan penyesuaian utang memakai izin khusus, dan izin itu BERBEDA dari izin persetujuan koreksi di
    /// sisi Medical Fee (maker-checker AP independen dari Medical Fee, K2).
    /// </summary>
    [Fact]
    public void Persetujuan_penyesuaian_utang_memakai_izin_finance_sendiri_bukan_izin_medical_fee()
    {
        var finance = typeof(FinanceMedicalServicePayablesController);

        var setujui = Izin(finance, "ApproveAdjustment");
        var tolak = Izin(finance, "RejectAdjustment");

        Assert.Equal(("FinanceMedicalServicePayable", "ApproveAdjustment"), setujui);
        Assert.Equal(setujui, tolak);
        Assert.NotEqual(("MedicalFeeServiceFees", "ApproveAdjustment"), setujui);
    }

    // ── Payroll: klaim jasa medis ─────────────────────────────────────────────────────────

    [Fact]
    public void Payroll_klaim_jasa_medis_membedakan_membaca_dan_mengklaim()
    {
        var c = typeof(PayrollMedicalFeeIntakeController);

        Assert.Equal(("PayrollMedicalFeeIntake", "Read"), Izin(c, "GetCandidates"));
        Assert.Equal(("PayrollMedicalFeeIntake", "Claim"), Izin(c, "Claim"));
        // Fase 7 (PAY-BE-01): kesiapan lingkungan hanya baca.
        Assert.Equal(("PayrollMedicalFeeIntake", "Read"), Izin(c, "GetReadiness"));
    }

    /// <summary>
    /// Input variabel manual memiliki izin per langkah (buat, ubah, ajukan, setujui, tolak, batal, impor). Setiap langkah
    /// tidak boleh runtuh ke izin baca.
    /// </summary>
    [Theory]
    [InlineData("Create", "Create")]
    [InlineData("Import", "Import")]
    [InlineData("UpdateContent", "Update")]
    [InlineData("Submit", "Submit")]
    [InlineData("Approve", "Approve")]
    [InlineData("Reject", "Reject")]
    [InlineData("Cancel", "Cancel")]
    [InlineData("BulkSubmit", "Submit")]
    [InlineData("BulkApprove", "Approve")]
    public void Input_variabel_payroll_memakai_izin_per_langkah(string metode, string aksiIzin)
    {
        Assert.Equal(("PayrollVariableInput", aksiIzin), Izin(typeof(PayrollVariableInputsController), metode));
    }

    // ── Payroll: laporan jasa medis ───────────────────────────────────────────────────────

    /// <summary>
    /// Nominal jasa per penerima dan rincian layanan hanya untuk pemegang izin ViewMedicalFeeAmount (bukan Read/ViewAmount biasa).
    /// </summary>
    [Theory]
    [InlineData("GetServiceFees")]
    [InlineData("GetServiceFeeLines")]
    public void Laporan_jasa_medis_per_penerima_menuntut_izin_view_medical_fee_amount(string metode)
    {
        Assert.Equal(("PayrollReport", "ViewMedicalFeeAmount"), Izin(typeof(PayrollReportsController), metode));
    }

    /// <summary>
    /// Rincian remunerasi per pegawai butuh ViewEmployeeAmount, dan kolom jasa medis di dalamnya disembunyikan tanpa
    /// ViewMedicalFeeAmount (dikunci pada controller: izin kedua dibaca lewat AccessPermissionService).
    /// </summary>
    [Fact]
    public void Rincian_remunerasi_per_pegawai_menuntut_view_employee_amount()
    {
        Assert.Equal(("PayrollReport", "ViewEmployeeAmount"), Izin(typeof(PayrollReportsController), "GetRemunerationDetails"));
    }

    // ── Finance: pembayaran ───────────────────────────────────────────────────────────────

    /// <summary>
    /// Pembayaran utang jasa medis memakai izin FinancePayment yang SAMA dengan pembayaran pemasok (belum ada izin khusus).
    /// Tes ini mengunci keadaan sekarang supaya perubahan yang disengaja terlihat, bukan menyatakannya sudah ideal; lihat temuan
    /// di laporan audit. Pemisahan tugas ditegakkan oleh Submit/Approve/MarkPaid yang terpisah dan maker-checker di service.
    /// </summary>
    [Fact]
    public void Pembayaran_finance_memisahkan_buat_ajukan_setujui_dan_tandai_dibayar()
    {
        var c = typeof(FinancePaymentsController);

        var buat = Izin(c, "Create");
        var ajukan = Izin(c, "Submit");
        var setujui = Izin(c, "Approve");
        var bayar = Izin(c, "MarkPaid");

        Assert.Equal(4, new[] { buat.Action, ajukan.Action, setujui.Action, bayar.Action }.Distinct().Count());
        Assert.Equal(setujui, Izin(c, "Reject"));
        Assert.Equal(("FinancePayment", "CorrectTax"), Izin(c, "CorrectTaxDeduction"));
    }
}

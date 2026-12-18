using System.Reflection;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Controllers;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// INT-SAFE F-1 (18 Des 2026): nominal jasa medis pada Persetujuan Remunerasi hanya untuk pemegang
/// <c>PayrollReport:ViewMedicalFeeAmount</c>; tanpa izin itu nilainya <c>null</c> (bukan nol), sementara rumus komponen lain
/// tetap memakai nilai sebenarnya.
/// </summary>
/// <remarks>
/// Build dan tes NOT RUN. Yang TIDAK diuji di sini: dashboard (<c>GetDashboardAsync</c>, baris sumber "Jasa tenaga medis" kini
/// ikut disembunyikan) karena memuat banyak tabel lain; dan inferensi nominal dari total (bruto/netto) — itu butuh keputusan
/// pemilik dan belum ditutup.
/// </remarks>
public class PayrollInsightMedicalFeeMaskingTests : IDisposable
{
    private readonly TestDatabase _database;
    private readonly ApplicationDbContext _db;
    private readonly PayrollInsightService _service;

    public PayrollInsightMedicalFeeMaskingTests()
    {
        _database = TestDatabase.Create();
        _db = _database.CreateContext();
        _service = new PayrollInsightService(_db);
    }

    public void Dispose()
    {
        _db.Dispose();
        _database.Dispose();
    }

    /// <summary>Satu run Submitted berisi satu pegawai: gaji pokok 7 jt, insentif 1 jt, jasa medis sesuai argumen.</summary>
    private async Task SeedRunAsync(decimal medicalFee)
    {
        var period = new MstPayrollPeriod
        {
            PayrollPeriodCode = "2027-01",
            PayrollPeriodName = "Januari 2027",
            FiscalYear = 2027,
            PeriodNumber = 1,
            StartDate = new DateTime(2027, 1, 1),
            EndDate = new DateTime(2027, 1, 31)
        };
        var run = new PrlPayrollRun
        {
            PayrollPeriodId = period.Id,
            RunNumber = "RUN-2027-01-0001",
            RunStatus = PayrollRunStatuses.Submitted,
            PeriodStartDateSnapshot = period.StartDate,
            PeriodEndDateSnapshot = period.EndDate,
            SubmittedAt = DateTime.UtcNow
        };
        var gross = 7_000_000m + 1_000_000m + medicalFee;
        var employee = new PrlPayrollRunEmployee
        {
            PayrollRunId = run.Id,
            WorkforceProfileId = Guid.NewGuid(),
            EmployeeNameSnapshot = "Pegawai Uji",
            GrossPay = gross,
            NetPay = gross
        };
        _db.MstPayrollPeriods.Add(period);
        _db.PrlPayrollRuns.Add(run);
        _db.PrlPayrollRunEmployees.Add(employee);
        _db.PrlPayrollEmployeeComponents.AddRange(
            Line(employee.Id, "Master", "Gaji Pokok", 7_000_000m),
            Line(employee.Id, PayrollVariableInputSources.ManualInput, "Insentif", 1_000_000m));
        if (medicalFee > 0m)
            _db.PrlPayrollEmployeeComponents.Add(Line(employee.Id, PayrollVariableInputSources.MedicalServiceFee, "Jasa Medis", medicalFee));
        await _db.SaveChangesAsync();
    }

    private static PrlPayrollEmployeeComponent Line(Guid runEmployeeId, string sourceType, string name, decimal amount) =>
        new()
        {
            PayrollRunEmployeeId = runEmployeeId,
            SourceType = sourceType,
            ComponentCodeSnapshot = name.Replace(' ', '_').ToUpperInvariant(),
            ComponentNameSnapshot = name,
            ComponentTypeSnapshot = "Earning",
            Amount = amount
        };

    private async Task<PayrollRemunerationApprovalItemResponse> LoadSingleAsync(bool includeMedicalFee)
    {
        var page = await _service.GetRemunerationApprovalsAsync(new PayrollInsightPagedQuery(), includeMedicalFee, CancellationToken.None);
        return Assert.Single(page.Items);
    }

    [Fact]
    public async Task Tanpa_izin_jasa_medis_nominalnya_null_bukan_nol()
    {
        await SeedRunAsync(medicalFee: 2_000_000m);

        var item = await LoadSingleAsync(includeMedicalFee: false);

        Assert.Null(item.MedicalServiceFee);
    }

    [Fact]
    public async Task Dengan_izin_jasa_medis_nominal_sebenarnya_dikirim()
    {
        await SeedRunAsync(medicalFee: 2_000_000m);

        var item = await LoadSingleAsync(includeMedicalFee: true);

        Assert.Equal(2_000_000m, item.MedicalServiceFee);
    }

    [Fact]
    public async Task Jasa_medis_yang_memang_nol_tampil_nol_bagi_yang_berizin_dan_null_bagi_yang_tidak()
    {
        await SeedRunAsync(medicalFee: 0m);

        Assert.Equal(0m, (await LoadSingleAsync(includeMedicalFee: true)).MedicalServiceFee);
        Assert.Null((await LoadSingleAsync(includeMedicalFee: false)).MedicalServiceFee);
    }

    /// <summary>
    /// Menyembunyikan nominal tidak boleh mengubah angka lain: Gaji &amp; Tunjangan dan Insentif sama persis dengan yang dilihat
    /// pemegang izin (rumus memakai nilai sebenarnya).
    /// </summary>
    [Fact]
    public async Task Menyembunyikan_jasa_medis_tidak_mengubah_komponen_lain()
    {
        await SeedRunAsync(medicalFee: 2_000_000m);

        var tersembunyi = await LoadSingleAsync(includeMedicalFee: false);
        var terlihat = await LoadSingleAsync(includeMedicalFee: true);

        Assert.Equal(7_000_000m, tersembunyi.SalaryAndAllowance);
        Assert.Equal(1_000_000m, tersembunyi.IncentiveAndBonus);
        Assert.Equal(terlihat.SalaryAndAllowance, tersembunyi.SalaryAndAllowance);
        Assert.Equal(terlihat.IncentiveAndBonus, tersembunyi.IncentiveAndBonus);
        Assert.Equal(terlihat.GrossPay, tersembunyi.GrossPay);
    }

    /// <summary>
    /// KETERBATASAN YANG DIKETAHUI (bukan kebenaran yang diinginkan): pada run satu pegawai, jasa medis tersembunyi dapat
    /// dihitung dari Bruto dikurangi komponen lain. Tes ini mendokumentasikan kebocoran inferensi itu supaya keputusan pemilik
    /// (batas agregat minimum / sembunyikan bruto) terlihat saat nanti diubah; bila perilaku diubah, ubah tes ini.
    /// </summary>
    [Fact]
    public async Task Run_satu_pegawai_masih_membuka_nominal_lewat_aritmetika_bruto_DIKETAHUI()
    {
        await SeedRunAsync(medicalFee: 2_000_000m);

        var item = await LoadSingleAsync(includeMedicalFee: false);

        var inferensi = item.GrossPay - item.SalaryAndAllowance - item.IncentiveAndBonus - item.AdjustmentAddition;
        Assert.Equal(2_000_000m, inferensi);
    }

    // ── Kontrak izin endpoint ─────────────────────────────────────────────────────────────

    [Fact]
    public void Endpoint_persetujuan_remunerasi_tetap_menuntut_view_amount()
    {
        var aksi = typeof(PayrollReportsController).GetMethod("GetRemunerationApprovals")!;
        var izin = aksi.GetCustomAttributes<AccessPermissionAttribute>().Single();

        Assert.Equal("PayrollReport", (string)izin.Arguments![0]!);
        Assert.Equal("ViewAmount", (string)izin.Arguments[1]!);
    }
}

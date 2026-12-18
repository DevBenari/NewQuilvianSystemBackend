using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Controllers;

/// <summary>
/// Laporan rekap dan rekonsiliasi penggajian (CT-PAY-15). Arketipe: monitoring read-only (standar transaksi 2.4). Rekap berisi agregat
/// tanpa gaji per orang; nominal agregat hanya bagi pemilik izin ViewAmount. Rekonsiliasi memuat nominal sehingga dijaga ViewAmount.
/// Tidak ada jurnal yang dibuat dari laporan ini (mapping COA Payroll belum disahkan, NEEDS CONFIRMATION).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/corporate/payroll-management/reports")]
[AccessController(
    moduleCode: "CORPORATE_PAYROLL_REPORT",
    moduleName: "Corporate Payroll Report",
    displayName: "Payroll Report",
    AreaName = "Corporate",
    ControllerName = "PayrollReport",
    Description = "Rekap penggajian dan rekonsiliasi Payroll-Finance-Accounting",
    SortOrder = 63)]
[Tags("Corporate / Payroll Management / Report")]
public sealed class PayrollReportsController : ControllerBase
{
    private const string Resource = "PayrollReport";

    private readonly PayrollReportService _service;
    private readonly PayrollInsightService _insightService;
    private readonly PayrollFundingSourceService _fundingSourceService;
    private readonly AccessPermissionService _accessPermissionService;

    public PayrollReportsController(
        PayrollReportService service, PayrollInsightService insightService, PayrollFundingSourceService fundingSourceService,
        AccessPermissionService accessPermissionService)
    {
        _service = service;
        _insightService = insightService;
        _fundingSourceService = fundingSourceService;
        _accessPermissionService = accessPermissionService;
    }

    [HttpGet("recap")]
    [AccessAction("Read", "Read Payroll Recap", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollReport", "Read")]
    public async Task<IActionResult> GetRecap([FromQuery] PayrollRecapQuery query, CancellationToken cancellationToken)
    {
        var includeAmounts = await _accessPermissionService.HasAccessAsync(User, Resource, "ViewAmount");
        return await PayrollControllerSupport.RunAsync(
            () => _service.GetRecapAsync(query, includeAmounts, cancellationToken), "Rekap penggajian berhasil dimuat.");
    }

    /// <summary>Rekonsiliasi memuat nominal run, instruksi, hasil bank, dan potongan piutang; karena itu dijaga izin ViewAmount.</summary>
    [HttpGet("reconciliation")]
    [AccessAction("ViewAmount", "View Payroll Reconciliation", AccessType = AccessTypes.Read, SortOrder = 2)]
    [AccessPermission("PayrollReport", "ViewAmount")]
    public async Task<IActionResult> GetReconciliation([FromQuery] Guid payrollRunId, CancellationToken cancellationToken)
    {
        // Total run adalah agregat; rincian selisih menyebut nama dan nominal per orang.
        var includePersonDetails = await _accessPermissionService.HasAccessAsync(User, Resource, "ViewEmployeeAmount");
        return await PayrollControllerSupport.RunAsync(async () =>
        {
            var report = await _service.GetReconciliationAsync(payrollRunId, cancellationToken);
            if (!includePersonDetails)
            {
                foreach (var check in report.Checks.Where(x => x.Details.Count > 0))
                    check.Details = new List<string> { "Rincian per orang memerlukan izin PayrollReport : ViewEmployeeAmount." };
            }
            return report;
        }, "Rekonsiliasi penggajian berhasil dimuat.");
    }

    /// <summary>
    /// PAY-BE-22: beban gaji per Cost Center per komponen dari run yang sudah disahkan (pengganti menu Jurnal). Memuat nominal,
    /// sehingga dijaga ViewAmount. Tanpa run disahkan: hasil kosong dengan keterangan RPT-01.
    /// </summary>
    [HttpGet("expense-summary")]
    [AccessAction("ViewAmount", "View Payroll Reconciliation", AccessType = AccessTypes.Read, SortOrder = 2)]
    [AccessPermission("PayrollReport", "ViewAmount")]
    public Task<IActionResult> GetExpenseSummary([FromQuery] PayrollExpenseSummaryQuery query, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.GetExpenseSummaryAsync(query, cancellationToken), "Laporan beban gaji berhasil dimuat.");

    /// <summary>PAY-BE-22: PPh 21 dan iuran/asuransi pegawai dari run yang sudah disahkan. Dijaga ViewAmount.</summary>
    [HttpGet("tax-contribution")]
    [AccessAction("ViewEmployeeAmount", "View Individual Payroll Amount", AccessType = AccessTypes.Read, SortOrder = 3)]
    [AccessPermission("PayrollReport", "ViewEmployeeAmount")]
    public Task<IActionResult> GetTaxContribution([FromQuery] PayrollTaxContributionQuery query, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.GetTaxContributionAsync(query, cancellationToken), "Laporan PPh dan iuran pegawai berhasil dimuat.");

    /// <summary>
    /// PAY-BE-FIX-046: rekap iuran BPJS satu bulan per penerima dan program beserta total per badan penyelenggara, dari run yang sudah
    /// disahkan. Dasar penyetoran oleh Finance; bukan jurnal dan bukan pelacakan setoran. Dijaga ViewAmount.
    /// </summary>
    [HttpGet("bpjs-contribution")]
    [AccessAction("ViewEmployeeAmount", "View Individual Payroll Amount", AccessType = AccessTypes.Read, SortOrder = 3)]
    [AccessPermission("PayrollReport", "ViewEmployeeAmount")]
    public Task<IActionResult> GetBpjsContribution([FromQuery] PayrollBpjsContributionQuery query, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.GetBpjsContributionAsync(query, cancellationToken), "Rekap iuran BPJS berhasil dimuat.");

    /// <summary>Ringkasan, proses tertunda, komposisi remunerasi, dan tren biaya. Nominal hanya bagi pemilik ViewAmount.</summary>
    [HttpGet("dashboard")]
    [AccessAction("Read", "Read Payroll Recap", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollReport", "Read")]
    public async Task<IActionResult> GetDashboard([FromQuery] PayrollDashboardQuery query, CancellationToken cancellationToken)
    {
        var includeAmounts = await _accessPermissionService.HasAccessAsync(User, Resource, "ViewAmount");
        // INT-SAFE F-1: baris "Jasa tenaga medis" pada rincian sumber penghasilan butuh ViewMedicalFeeAmount.
        var includeMedicalFee = includeAmounts && await _accessPermissionService.HasAccessAsync(User, Resource, "ViewMedicalFeeAmount");
        return await PayrollControllerSupport.RunAsync(
            () => _insightService.GetDashboardAsync(query, includeAmounts, includeMedicalFee, cancellationToken), "Dashboard payroll berhasil dimuat.");
    }

    /// <summary>Lembur terverifikasi yang sudah diimpor ke payroll run; pencatatan dan persetujuan lembur tetap milik HRD.</summary>
    [HttpGet("overtime-recap")]
    [AccessAction("Read", "Read Payroll Recap", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollReport", "Read")]
    public async Task<IActionResult> GetOvertimeRecap([FromQuery] PayrollInsightPagedQuery query, CancellationToken cancellationToken)
    {
        // Baris per pegawai: nominalnya memerlukan izin penghasilan individual, bukan izin agregat.
        var includeAmounts = await _accessPermissionService.HasAccessAsync(User, Resource, "ViewEmployeeAmount");
        return await PayrollControllerSupport.RunAsync(
            () => _insightService.GetOvertimeRecapAsync(query, includeAmounts, cancellationToken), "Rekap lembur berhasil dimuat.");
    }

    /// <summary>Insentif, bonus, dan honor tugas tambahan lintas run. Penambahan dan persetujuan tetap di layar input variabel run.</summary>
    [HttpGet("manual-inputs")]
    [AccessAction("Read", "Read Payroll Recap", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollReport", "Read")]
    public async Task<IActionResult> GetManualInputs([FromQuery] PayrollManualInputReportQuery query, CancellationToken cancellationToken)
    {
        // Baris per pegawai: nominalnya memerlukan izin penghasilan individual, bukan izin agregat.
        var includeAmounts = await _accessPermissionService.HasAccessAsync(User, Resource, "ViewEmployeeAmount");
        return await PayrollControllerSupport.RunAsync(
            () => _insightService.GetManualInputsAsync(query, includeAmounts, cancellationToken), "Daftar input manual berhasil dimuat.");
    }

    /// <summary>Hasil jasa Medical Fee yang sudah disetujui, per penerima. Baca-saja.</summary>
    [HttpGet("service-fees")]
    [AccessAction("ViewMedicalFeeAmount", "View Individual Medical Fee Amount", AccessType = AccessTypes.Read, SortOrder = 4)]
    [AccessPermission("PayrollReport", "ViewMedicalFeeAmount")]
    public Task<IActionResult> GetServiceFees([FromQuery] PayrollServiceFeeReportQuery query, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _insightService.GetServiceFeesAsync(query, cancellationToken), "Rekap jasa tenaga medis berhasil dimuat.");

    /// <summary>Rincian layanan, peran, dan persentase dari hasil jasa Medical Fee yang sudah disetujui. Baca-saja.</summary>
    [HttpGet("service-fee-lines")]
    [AccessAction("ViewMedicalFeeAmount", "View Individual Medical Fee Amount", AccessType = AccessTypes.Read, SortOrder = 4)]
    [AccessPermission("PayrollReport", "ViewMedicalFeeAmount")]
    public Task<IActionResult> GetServiceFeeLines([FromQuery] PayrollServiceFeeReportQuery query, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _insightService.GetServiceFeeLinesAsync(query, cancellationToken), "Rincian layanan jasa berhasil dimuat.");

    /// <summary>Komposisi penghasilan per pegawai dari run yang sudah disahkan.</summary>
    [HttpGet("remuneration-details")]
    [AccessAction("ViewEmployeeAmount", "View Individual Payroll Amount", AccessType = AccessTypes.Read, SortOrder = 3)]
    [AccessPermission("PayrollReport", "ViewEmployeeAmount")]
    public async Task<IActionResult> GetRemunerationDetails([FromQuery] PayrollInsightPagedQuery query, CancellationToken cancellationToken)
    {
        var includeMedicalFee = await _accessPermissionService.HasAccessAsync(User, Resource, "ViewMedicalFeeAmount");
        return await PayrollControllerSupport.RunAsync(
            () => _insightService.GetRemunerationDetailsAsync(query, includeMedicalFee, cancellationToken),
            "Rincian remunerasi berhasil dimuat.");
    }

    /// <summary>Ringkasan remunerasi run yang menunggu persetujuan. Keputusan setuju/tolak tetap di Persetujuan Payroll.</summary>
    [HttpGet("remuneration-approvals")]
    [AccessAction("ViewAmount", "View Payroll Reconciliation", AccessType = AccessTypes.Read, SortOrder = 2)]
    [AccessPermission("PayrollReport", "ViewAmount")]
    public async Task<IActionResult> GetRemunerationApprovals([FromQuery] PayrollInsightPagedQuery query, CancellationToken cancellationToken)
    {
        // INT-SAFE F-1: nominal jasa medis hanya untuk pemegang ViewMedicalFeeAmount, sama seperti remuneration-details.
        var includeMedicalFee = await _accessPermissionService.HasAccessAsync(User, Resource, "ViewMedicalFeeAmount");
        return await PayrollControllerSupport.RunAsync(
            () => _insightService.GetRemunerationApprovalsAsync(query, includeMedicalFee, cancellationToken),
            "Ringkasan persetujuan remunerasi berhasil dimuat.");
    }

    /// <summary>Nilai komponen penghasilan run yang sudah disahkan per Sumber Dana (hanya pelaporan, tanpa jurnal).</summary>
    [HttpGet("funding-sources")]
    [AccessAction("ViewAmount", "View Payroll Reconciliation", AccessType = AccessTypes.Read, SortOrder = 2)]
    [AccessPermission("PayrollReport", "ViewAmount")]
    public Task<IActionResult> GetFundingSourceSummary([FromQuery] Guid? payrollPeriodId, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _fundingSourceService.GetSummaryAsync(payrollPeriodId, cancellationToken), "Rekap sumber dana berhasil dimuat.");

    /// <summary>Instruksi pembayaran lintas run beserta statusnya; nomor rekening disamarkan. Pelaksanaan bayar milik Finance.</summary>
    [HttpGet("payments")]
    [AccessAction("ViewEmployeeAmount", "View Individual Payroll Amount", AccessType = AccessTypes.Read, SortOrder = 3)]
    [AccessPermission("PayrollReport", "ViewEmployeeAmount")]
    public Task<IActionResult> GetPayments([FromQuery] PayrollInsightPagedQuery query, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _insightService.GetPaymentsAsync(query, cancellationToken), "Daftar instruksi pembayaran berhasil dimuat.");

    /// <summary>Nilai run yang sudah disahkan dan rujukan jurnal Accounting bila ada. Tidak membuat jurnal.</summary>
    [HttpGet("journal-references")]
    [AccessAction("ViewAmount", "View Payroll Reconciliation", AccessType = AccessTypes.Read, SortOrder = 2)]
    [AccessPermission("PayrollReport", "ViewAmount")]
    public Task<IActionResult> GetJournalReferences([FromQuery] PayrollInsightPagedQuery query, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _insightService.GetJournalReferencesAsync(query, cancellationToken), "Rujukan jurnal berhasil dimuat.");
}

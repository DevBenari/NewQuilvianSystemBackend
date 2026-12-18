using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Controllers;

/// <summary>
/// Intake jasa medis ke jalur PAYROLL dengan jalur bayar tunggal (CT-PAY-14). Perhitungan dan aturan sharing tetap milik Medical Fee;
/// endpoint ini hanya menampilkan posisi jalur dan (bila kebijakan diaktifkan) mengklaim hasil jasa yang belum punya jalur lain.
/// Jalur PAYROLL nonaktif secara bawaan (NEEDS CONFIRMATION): klaim ditolak dengan 409 dan seluruh jasa medis dibayar lewat Finance AP.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/corporate/payroll-management/medical-fee-intake")]
[AccessController(
    moduleCode: "CORPORATE_PAYROLL_MEDICAL_FEE_INTAKE",
    moduleName: "Corporate Payroll Medical Fee Intake",
    displayName: "Payroll Medical Fee Intake",
    AreaName = "Corporate",
    ControllerName = "PayrollMedicalFeeIntake",
    Description = "Posisi jalur bayar jasa medis (Payroll atau Finance AP) dan klaim ke jalur Payroll",
    SortOrder = 62)]
[Tags("Corporate / Payroll Management / Medical Fee Intake")]
public sealed class PayrollMedicalFeeIntakeController : ControllerBase
{
    private readonly PayrollMedicalFeeIntakeService _service;
    private readonly PayrollMedicalFeeReadinessService _readinessService;
    private readonly AccessPermissionService _accessPermissionService;

    public PayrollMedicalFeeIntakeController(
        PayrollMedicalFeeIntakeService service,
        PayrollMedicalFeeReadinessService readinessService,
        AccessPermissionService accessPermissionService)
    {
        _service = service;
        _readinessService = readinessService;
        _accessPermissionService = accessPermissionService;
    }

    /// <summary>
    /// Kesiapan lingkungan sebelum saklar jalur Payroll jasa medis dinyalakan (PAY-BE-01): komponen, indeks, periode, jasa ditahan.
    /// Baca-saja dan tidak memblokir halaman mana pun.
    /// </summary>
    [HttpGet("readiness")]
    [AccessAction("Read", "Read Payroll Medical Fee Intake", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollMedicalFeeIntake", "Read")]
    public Task<IActionResult> GetReadiness(CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _readinessService.GetAsync(cancellationToken), "Kesiapan jalur Payroll jasa medis berhasil dimuat.");

    [HttpGet]
    [AccessAction("Read", "Read Payroll Medical Fee Intake", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollMedicalFeeIntake", "Read")]
    public async Task<IActionResult> GetCandidates([FromQuery] PayrollMedicalFeeQuery query, CancellationToken cancellationToken)
    {
        // Dasar bruto/pajak/net penerima di run mengandung gaji pokok: hanya untuk yang boleh membaca rincian penerima run.
        var canViewRunAmounts = await _accessPermissionService.HasAccessAsync(User, "PayrollRun", "ReadEmployeeDetail");
        return await PayrollControllerSupport.RunAsync(
            () => _service.GetCandidatesAsync(query, canViewRunAmounts, cancellationToken), "Posisi jalur jasa medis berhasil dimuat.");
    }

    [HttpPost]
    [AccessAction("Claim", "Claim Medical Fee Into Payroll", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("PayrollMedicalFeeIntake", "Claim")]
    public Task<IActionResult> Claim([FromBody] PayrollMedicalFeeIntakeRequest request, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(
            () => _service.ClaimAsync(request, PayrollControllerSupport.CurrentUserId(User), cancellationToken), "Klaim jasa medis diproses.");
}

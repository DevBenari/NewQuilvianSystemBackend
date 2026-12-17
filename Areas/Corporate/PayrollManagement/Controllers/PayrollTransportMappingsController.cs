using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Controllers;

/// <summary>
/// Mapping Tunjangan Transportasi: Kebijakan Tunjangan umum berjenis Transportasi beserta tarif per Grade Gaji. Mapping hanya
/// mengatur tarif; hak tunjangan pegawai tetap dibuat lewat Tambah Tunjangan (penetapan), dan jalur transportasi lama tidak diaktifkan
/// kembali. Nominal null bagi pemanggil tanpa ViewAmount; menulis mapping mewajibkan ViewAmount agar nominal tidak disimpan buta.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/corporate/payroll-management/transport-allowance-mappings")]
[AccessController(
    moduleCode: "CORPORATE_PAYROLL_COMPENSATION",
    moduleName: "Corporate Payroll Compensation",
    displayName: "Payroll Transport Allowance Mapping",
    AreaName = "Corporate",
    ControllerName = "PayrollTransportMapping",
    Description = "Mapping tunjangan transportasi: kebijakan dan tarif per Grade Gaji",
    SortOrder = 69)]
[Tags("Corporate / Payroll Management / Transport Allowance Mapping")]
public sealed class PayrollTransportMappingsController : ControllerBase
{
    private const string Resource = "PayrollTransportMapping";

    private readonly PayrollTransportMappingService _service;
    private readonly AccessPermissionService _accessPermissionService;

    public PayrollTransportMappingsController(PayrollTransportMappingService service, AccessPermissionService accessPermissionService)
    {
        _service = service;
        _accessPermissionService = accessPermissionService;
    }

    private Guid CurrentUserId() => PayrollControllerSupport.CurrentUserId(User);

    private Task<bool> CanViewAmountAsync() => _accessPermissionService.HasAccessAsync(User, Resource, "ViewAmount");

    private async Task<IActionResult?> RequireViewAmountAsync()
    {
        if (await CanViewAmountAsync()) return null;
        return PayrollControllerSupport.Failure(new PayrollForbiddenActionException(
            "Mengelola mapping transportasi memerlukan izin melihat nominal."));
    }

    [HttpGet]
    [AccessAction("Read", "Read Payroll Transport Mapping", Description = "Melihat mapping tunjangan transportasi", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollTransportMapping", "Read")]
    public async Task<IActionResult> List([FromQuery] PayrollTransportMappingQuery query, CancellationToken cancellationToken)
    {
        var canViewAmount = await CanViewAmountAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.GetPagedAsync(query, canViewAmount, cancellationToken), "Mapping transportasi berhasil dimuat.");
    }

    [HttpGet("options")]
    [AccessAction("Read", "Read Payroll Transport Mapping", Description = "Melihat mapping tunjangan transportasi", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollTransportMapping", "Read")]
    public async Task<IActionResult> Options(CancellationToken cancellationToken)
    {
        var canViewAmount = await CanViewAmountAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.GetOptionsAsync(canViewAmount, cancellationToken), "Pilihan mapping transportasi berhasil dimuat.");
    }

    [HttpGet("legacy-policies")]
    [AccessAction("Read", "Read Payroll Transport Mapping", Description = "Melihat mapping tunjangan transportasi", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollTransportMapping", "Read")]
    public async Task<IActionResult> LegacyPolicies([FromQuery] PayrollTransportMappingQuery query, CancellationToken cancellationToken)
    {
        var canViewAmount = await CanViewAmountAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.GetLegacyPoliciesAsync(query, canViewAmount, cancellationToken), "Kebijakan transportasi lama berhasil dimuat.");
    }

    [HttpGet("{id:guid}")]
    [AccessAction("Read", "Read Payroll Transport Mapping", Description = "Melihat mapping tunjangan transportasi", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollTransportMapping", "Read")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var canViewAmount = await CanViewAmountAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.GetAsync(id, canViewAmount, cancellationToken), "Detail mapping transportasi berhasil dimuat.");
    }

    [HttpGet("{id:guid}/assignments")]
    [AccessAction("Read", "Read Payroll Transport Mapping", Description = "Melihat mapping tunjangan transportasi", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollTransportMapping", "Read")]
    public async Task<IActionResult> Assignments(Guid id, [FromQuery] PayrollTransportMappingAssignmentQuery query, CancellationToken cancellationToken)
    {
        var canViewAmount = await CanViewAmountAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.GetAssignmentsAsync(id, query, canViewAmount, cancellationToken), "Penetapan pegawai berhasil dimuat.");
    }

    /// <summary>Pintu izin nominal (pola ViewAmount di repo), supaya kemampuan ini muncul di layar Akses Role.</summary>
    [HttpGet("{id:guid}/amount")]
    [AccessAction("ViewAmount", "View Payroll Transport Mapping Amount", Description = "Melihat nominal mapping tunjangan transportasi", AccessType = AccessTypes.Read, SortOrder = 2)]
    [AccessPermission("PayrollTransportMapping", "ViewAmount")]
    public Task<IActionResult> GetAmount(Guid id, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.GetAsync(id, includeAmounts: true, cancellationToken), "Nominal mapping berhasil dimuat.");

    [HttpPost]
    [AccessAction("Create", "Create Payroll Transport Mapping", Description = "Menambah mapping tunjangan transportasi", AccessType = AccessTypes.Create, SortOrder = 3)]
    [AccessPermission("PayrollTransportMapping", "Create")]
    public async Task<IActionResult> Create([FromBody] SavePayrollTransportMappingRequest request, CancellationToken cancellationToken)
    {
        var denied = await RequireViewAmountAsync();
        if (denied is not null) return denied;
        return await PayrollControllerSupport.RunAsync(
            () => _service.CreateAsync(request, CurrentUserId(), true, cancellationToken), "Mapping transportasi berhasil dibuat.");
    }

    [HttpPut("{id:guid}")]
    [AccessAction("Update", "Update Payroll Transport Mapping", Description = "Mengubah mapping tunjangan transportasi", AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission("PayrollTransportMapping", "Update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] SavePayrollTransportMappingRequest request, CancellationToken cancellationToken)
    {
        var denied = await RequireViewAmountAsync();
        if (denied is not null) return denied;
        return await PayrollControllerSupport.RunAsync(
            () => _service.UpdateAsync(id, request, CurrentUserId(), true, cancellationToken), "Mapping transportasi berhasil diubah.");
    }

    [HttpPatch("{id:guid}/status")]
    [AccessAction("Update", "Update Payroll Transport Mapping", Description = "Mengubah mapping tunjangan transportasi", AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission("PayrollTransportMapping", "Update")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdatePayrollTransportMappingStatusRequest request, CancellationToken cancellationToken)
    {
        var canViewAmount = await CanViewAmountAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.SetStatusAsync(id, request.IsActive, CurrentUserId(), canViewAmount, cancellationToken),
            request.IsActive ? "Mapping transportasi diaktifkan." : "Mapping transportasi dinonaktifkan.");
    }
}

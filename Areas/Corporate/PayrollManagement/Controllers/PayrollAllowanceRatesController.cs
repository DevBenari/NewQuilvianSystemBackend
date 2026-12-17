using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Controllers;

/// <summary>
/// Tarif Tunjangan Jabatan dan Tunjangan Profesi. Nominal tetap per jabatan/profesi; mesin hitung membayarnya otomatis kepada
/// pemegangnya. Nominal null bagi pemanggil tanpa ViewAmount.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/corporate/payroll-management/allowance-rates")]
[AccessController(
    moduleCode: "CORPORATE_PAYROLL_COMPENSATION",
    moduleName: "Corporate Payroll Compensation",
    displayName: "Payroll Allowance Rate",
    AreaName = "Corporate",
    ControllerName = "PayrollAllowanceRate",
    Description = "Tarif tunjangan per jabatan dan per profesi",
    SortOrder = 68)]
[Tags("Corporate / Payroll Management / Allowance Rate")]
public sealed class PayrollAllowanceRatesController : ControllerBase
{
    private const string Resource = "PayrollAllowanceRate";

    private readonly PayrollAllowanceRateService _service;
    private readonly AccessPermissionService _accessPermissionService;

    public PayrollAllowanceRatesController(PayrollAllowanceRateService service, AccessPermissionService accessPermissionService)
    {
        _service = service;
        _accessPermissionService = accessPermissionService;
    }

    private Guid CurrentUserId() => PayrollControllerSupport.CurrentUserId(User);

    private Task<bool> CanViewAmountAsync() => _accessPermissionService.HasAccessAsync(User, Resource, "ViewAmount");

    [HttpGet]
    [AccessAction("Read", "Read Payroll Allowance Rate", Description = "Melihat tarif tunjangan jabatan dan profesi", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollAllowanceRate", "Read")]
    public async Task<IActionResult> List([FromQuery] PayrollAllowanceRateQuery query, CancellationToken cancellationToken)
    {
        var canViewAmount = await CanViewAmountAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.GetPagedAsync(query, canViewAmount, cancellationToken), "Tarif tunjangan berhasil dimuat.");
    }

    [HttpGet("type-options")]
    [AccessAction("Read", "Read Payroll Allowance Rate", Description = "Melihat tarif tunjangan jabatan dan profesi", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollAllowanceRate", "Read")]
    public async Task<IActionResult> TypeOptions([FromQuery] string targetType, CancellationToken cancellationToken)
    {
        var canViewAmount = await CanViewAmountAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.GetTypeOptionsAsync(targetType, canViewAmount, cancellationToken), "Jenis tunjangan berhasil dimuat.");
    }

    [HttpGet("target-options")]
    [AccessAction("Read", "Read Payroll Allowance Rate", Description = "Melihat tarif tunjangan jabatan dan profesi", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollAllowanceRate", "Read")]
    public Task<IActionResult> TargetOptions([FromQuery] string targetType, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(
            () => _service.GetTargetOptionsAsync(targetType, cancellationToken), "Pilihan sasaran berhasil dimuat.");

    [HttpGet("{id:guid}/recipients")]
    [AccessAction("Read", "Read Payroll Allowance Rate", Description = "Melihat tarif tunjangan jabatan dan profesi", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollAllowanceRate", "Read")]
    public Task<IActionResult> Recipients(Guid id, [FromQuery] PayrollAllowanceRateRecipientQuery query, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(
            () => _service.GetRecipientsAsync(id, query, cancellationToken), "Penerima tarif berhasil dimuat.");

    /// <summary>Pintu izin nominal (pola ViewAmount di repo), supaya kemampuan ini muncul di layar Akses Role.</summary>
    [HttpGet("{id:guid}/amount")]
    [AccessAction("ViewAmount", "View Payroll Allowance Rate Amount", Description = "Melihat nominal tarif tunjangan", AccessType = AccessTypes.Read, SortOrder = 2)]
    [AccessPermission("PayrollAllowanceRate", "ViewAmount")]
    public Task<IActionResult> GetAmount(Guid id, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.GetAsync(id, includeAmounts: true, cancellationToken), "Nominal tarif berhasil dimuat.");

    [HttpPost]
    [AccessAction("Create", "Create Payroll Allowance Rate", Description = "Menambah tarif tunjangan", AccessType = AccessTypes.Create, SortOrder = 3)]
    [AccessPermission("PayrollAllowanceRate", "Create")]
    public async Task<IActionResult> Create([FromBody] SavePayrollAllowanceRateRequest request, CancellationToken cancellationToken)
    {
        var canViewAmount = await CanViewAmountAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.CreateAsync(request, CurrentUserId(), canViewAmount, cancellationToken), "Tarif tunjangan berhasil dibuat.");
    }

    [HttpPut("{id:guid}")]
    [AccessAction("Update", "Update Payroll Allowance Rate", Description = "Mengubah tarif tunjangan", AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission("PayrollAllowanceRate", "Update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] SavePayrollAllowanceRateRequest request, CancellationToken cancellationToken)
    {
        var canViewAmount = await CanViewAmountAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.UpdateAsync(id, request, CurrentUserId(), canViewAmount, cancellationToken), "Tarif tunjangan berhasil diubah.");
    }

    [HttpDelete("{id:guid}")]
    [AccessAction("Delete", "Delete Payroll Allowance Rate", Description = "Menghapus tarif yang belum dipakai payroll run", AccessType = AccessTypes.Delete, SortOrder = 5)]
    [AccessPermission("PayrollAllowanceRate", "Delete")]
    public Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.DeleteAsync(id, CurrentUserId(), cancellationToken), "Tarif tunjangan berhasil dihapus.");
}

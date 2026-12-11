using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Controllers;

/// <summary>
/// Master tarif iuran BPJS per program dan masa berlaku (PAY-BE-FIX-043). Master dengan versi: perubahan atas versi yang sudah dipakai
/// dilakukan lewat <c>revise</c>, penghentian lewat <c>retire</c>.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/corporate/payroll-management/bpjs-program-rates")]
[AccessController(
    moduleCode: "CORPORATE_PAYROLL_COMPENSATION",
    moduleName: "Corporate Payroll Compensation",
    displayName: "Payroll BPJS Rate",
    AreaName = "Corporate",
    ControllerName = "PayrollBpjsRate",
    Description = "Tarif iuran BPJS Kesehatan dan Ketenagakerjaan per program, batas upah, dan masa berlaku",
    SortOrder = 71)]
[Tags("Corporate / Payroll Management / BPJS Program Rate")]
public sealed class PayrollBpjsProgramRatesController : ControllerBase
{
    private const string Resource = "PayrollBpjsRate";

    private readonly PayrollBpjsRateService _service;
    private readonly AccessPermissionService _accessPermissionService;

    public PayrollBpjsProgramRatesController(PayrollBpjsRateService service, AccessPermissionService accessPermissionService)
    {
        _service = service;
        _accessPermissionService = accessPermissionService;
    }

    private Task<bool> HasAsync(string action) => _accessPermissionService.HasAccessAsync(User, Resource, action);

    private async Task<PayrollBpjsRateCaller> ResolveCallerAsync() => new(
        CanCreate: await HasAsync("Create"),
        CanUpdate: await HasAsync("Update"),
        CanRetire: await HasAsync("Retire"),
        CanDelete: await HasAsync("Delete"));

    [HttpGet("filters/metadata")]
    [AccessAction("Read", "Read Payroll BPJS Rate", Description = "Melihat tarif iuran BPJS", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollBpjsRate", "Read")]
    public IActionResult GetMetadata() =>
        Ok(ApiResponse<PayrollBpjsRateMetadataResponse>.Ok(PayrollBpjsRateService.Metadata(), "Metadata tarif BPJS berhasil dimuat."));

    [HttpGet]
    [AccessAction("Read", "Read Payroll BPJS Rate", Description = "Melihat tarif iuran BPJS", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollBpjsRate", "Read")]
    public Task<IActionResult> List([FromQuery] PayrollBpjsRateQuery query, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.ListAsync(query, cancellationToken), "Daftar tarif BPJS berhasil dimuat.");

    /// <summary>Tarif berlaku tiap program pada tanggal tertentu (bawaan hari ini); program tanpa tarif bernilai null.</summary>
    [HttpGet("effective")]
    [AccessAction("Read", "Read Payroll BPJS Rate", Description = "Melihat tarif iuran BPJS", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollBpjsRate", "Read")]
    public Task<IActionResult> GetEffective([FromQuery] DateOnly? asOf, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.GetEffectiveAsync(asOf, cancellationToken), "Tarif BPJS berlaku berhasil dimuat.");

    [HttpGet("{id:guid}")]
    [AccessAction("Read", "Read Payroll BPJS Rate", Description = "Melihat tarif iuran BPJS", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollBpjsRate", "Read")]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var caller = await ResolveCallerAsync();
        return await PayrollControllerSupport.RunAsync(() => _service.GetAsync(id, caller, cancellationToken), "Tarif BPJS berhasil dimuat.");
    }

    [HttpPost]
    [AccessAction("Create", "Create Payroll BPJS Rate", Description = "Menambah tarif BPJS atau membuat versi baru", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("PayrollBpjsRate", "Create")]
    public async Task<IActionResult> Create([FromBody] SavePayrollBpjsRateRequest request, CancellationToken cancellationToken)
    {
        var caller = await ResolveCallerAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.CreateAsync(request, PayrollControllerSupport.CurrentUserId(User), caller, cancellationToken),
            "Tarif BPJS berhasil disimpan.");
    }

    [HttpPut("{id:guid}")]
    [AccessAction("Update", "Update Payroll BPJS Rate", Description = "Mengubah tarif BPJS yang belum dipakai payroll run", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("PayrollBpjsRate", "Update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePayrollBpjsRateRequest request, CancellationToken cancellationToken)
    {
        var caller = await ResolveCallerAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.UpdateAsync(id, request, PayrollControllerSupport.CurrentUserId(User), caller, cancellationToken),
            "Tarif BPJS berhasil diperbarui.");
    }

    [HttpPost("{id:guid}/revise")]
    [AccessAction("Create", "Create Payroll BPJS Rate", Description = "Menambah tarif BPJS atau membuat versi baru", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("PayrollBpjsRate", "Create")]
    public async Task<IActionResult> Revise(Guid id, [FromBody] SavePayrollBpjsRateRequest request, CancellationToken cancellationToken)
    {
        var caller = await ResolveCallerAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.ReviseAsync(id, request, PayrollControllerSupport.CurrentUserId(User), caller, cancellationToken),
            "Versi baru tarif BPJS berhasil dibuat.");
    }

    [HttpPost("{id:guid}/retire")]
    [AccessAction("Retire", "Retire Payroll BPJS Rate", Description = "Mempensiunkan tarif BPJS (riwayat tetap tersimpan)", AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission("PayrollBpjsRate", "Retire")]
    public async Task<IActionResult> Retire(Guid id, [FromBody] RetirePayrollBpjsRateRequest request, CancellationToken cancellationToken)
    {
        var caller = await ResolveCallerAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.RetireAsync(id, request.Reason, PayrollControllerSupport.CurrentUserId(User), caller, cancellationToken),
            "Tarif BPJS berhasil dipensiunkan.");
    }

    [HttpDelete("{id:guid}")]
    [AccessAction("Delete", "Delete Payroll BPJS Rate", Description = "Menghapus tarif BPJS yang belum dipakai payroll run", AccessType = AccessTypes.Delete, SortOrder = 5)]
    [AccessPermission("PayrollBpjsRate", "Delete")]
    public Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(
            () => _service.DeleteAsync(id, PayrollControllerSupport.CurrentUserId(User), cancellationToken), "Tarif BPJS berhasil dihapus.");
}

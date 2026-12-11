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
/// Kepesertaan BPJS satu orang (PAY-BE-FIX-044). Arketipe: sub-proses ter-scope induk. Catatan yang sudah dipakai payroll run tidak
/// diubah; diakhiri lewat <c>end</c> lalu dicatat yang baru.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/corporate/payroll-management/workforce-profiles/{workforceProfileId:guid}/bpjs-memberships")]
[AccessController(
    moduleCode: "CORPORATE_PAYROLL_COMPENSATION",
    moduleName: "Corporate Payroll Compensation",
    displayName: "Payroll BPJS Membership",
    AreaName = "Corporate",
    ControllerName = "PayrollBpjsMembership",
    Description = "Kepesertaan BPJS per orang dan program, nomor peserta, upah terdaftar, dan nominal khusus",
    SortOrder = 72)]
[Tags("Corporate / Payroll Management / BPJS Membership")]
public sealed class PayrollBpjsMembershipsController : ControllerBase
{
    private const string Resource = "PayrollBpjsMembership";

    private readonly PayrollBpjsMembershipService _service;
    private readonly AccessPermissionService _accessPermissionService;

    public PayrollBpjsMembershipsController(PayrollBpjsMembershipService service, AccessPermissionService accessPermissionService)
    {
        _service = service;
        _accessPermissionService = accessPermissionService;
    }

    private Task<bool> HasAsync(string action) => _accessPermissionService.HasAccessAsync(User, Resource, action);

    private async Task<PayrollBpjsMembershipCaller> ResolveCallerAsync() => new(
        CanUpdate: await HasAsync("Update"),
        CanDelete: await HasAsync("Delete"));

    [HttpGet("filters/metadata")]
    [AccessAction("Read", "Read Payroll BPJS Membership", Description = "Melihat kepesertaan BPJS", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollBpjsMembership", "Read")]
    public IActionResult GetMetadata(Guid workforceProfileId) =>
        Ok(ApiResponse<PayrollBpjsMembershipMetadataResponse>.Ok(
            PayrollBpjsMembershipService.Metadata(), "Metadata kepesertaan BPJS berhasil dimuat."));

    [HttpGet]
    [AccessAction("Read", "Read Payroll BPJS Membership", Description = "Melihat kepesertaan BPJS", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollBpjsMembership", "Read")]
    public async Task<IActionResult> List(Guid workforceProfileId, CancellationToken cancellationToken)
    {
        var caller = await ResolveCallerAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.ListAsync(workforceProfileId, caller, cancellationToken), "Kepesertaan BPJS berhasil dimuat.");
    }

    [HttpPost]
    [AccessAction("Create", "Create Payroll BPJS Membership", Description = "Mencatat kepesertaan BPJS", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("PayrollBpjsMembership", "Create")]
    public async Task<IActionResult> Create(
        Guid workforceProfileId, [FromBody] SavePayrollBpjsMembershipRequest request, CancellationToken cancellationToken)
    {
        var caller = await ResolveCallerAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.CreateAsync(workforceProfileId, request, PayrollControllerSupport.CurrentUserId(User), caller, cancellationToken),
            "Kepesertaan BPJS berhasil dicatat.");
    }

    [HttpPut("{id:guid}")]
    [AccessAction("Update", "Update Payroll BPJS Membership", Description = "Mengubah atau mengakhiri kepesertaan BPJS", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("PayrollBpjsMembership", "Update")]
    public async Task<IActionResult> Update(
        Guid workforceProfileId, Guid id, [FromBody] UpdatePayrollBpjsMembershipRequest request, CancellationToken cancellationToken)
    {
        var caller = await ResolveCallerAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.UpdateAsync(workforceProfileId, id, request, PayrollControllerSupport.CurrentUserId(User), caller, cancellationToken),
            "Kepesertaan BPJS berhasil diperbarui.");
    }

    [HttpPost("{id:guid}/end")]
    [AccessAction("Update", "Update Payroll BPJS Membership", Description = "Mengubah atau mengakhiri kepesertaan BPJS", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("PayrollBpjsMembership", "Update")]
    public async Task<IActionResult> End(
        Guid workforceProfileId, Guid id, [FromBody] EndPayrollBpjsMembershipRequest request, CancellationToken cancellationToken)
    {
        var caller = await ResolveCallerAsync();
        return await PayrollControllerSupport.RunAsync(
            () => _service.EndAsync(workforceProfileId, id, request, PayrollControllerSupport.CurrentUserId(User), caller, cancellationToken),
            "Kepesertaan BPJS berhasil diakhiri.");
    }

    [HttpDelete("{id:guid}")]
    [AccessAction("Delete", "Delete Payroll BPJS Membership", Description = "Menghapus kepesertaan BPJS yang belum dipakai payroll run", AccessType = AccessTypes.Delete, SortOrder = 4)]
    [AccessPermission("PayrollBpjsMembership", "Delete")]
    public Task<IActionResult> Delete(Guid workforceProfileId, Guid id, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(
            () => _service.DeleteAsync(workforceProfileId, id, PayrollControllerSupport.CurrentUserId(User), cancellationToken),
            "Kepesertaan BPJS berhasil dihapus.");
}

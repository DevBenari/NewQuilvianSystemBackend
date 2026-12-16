using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Controllers;

/// <summary>
/// Sumber Dana penggajian dan pemasangannya per komponen penghasilan. Hanya untuk pelaporan (rekapnya ada di laporan Payroll);
/// tidak ada efek ke hitungan, pembayaran, atau jurnal.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/corporate/payroll-management/funding-sources")]
[AccessController(
    moduleCode: "CORPORATE_PAYROLL_COMPENSATION",
    moduleName: "Corporate Payroll Compensation",
    displayName: "Payroll Funding Source",
    AreaName = "Corporate",
    ControllerName = "PayrollFundingSource",
    Description = "Daftar sumber dana dan pemasangannya per komponen penghasilan",
    SortOrder = 67)]
[Tags("Corporate / Payroll Management / Funding Source")]
public sealed class PayrollFundingSourcesController : ControllerBase
{
    private readonly PayrollFundingSourceService _service;

    public PayrollFundingSourcesController(PayrollFundingSourceService service)
    {
        _service = service;
    }

    private Guid CurrentUserId() => PayrollControllerSupport.CurrentUserId(User);

    [HttpGet]
    [AccessAction("Read", "Read Payroll Funding Source", Description = "Melihat sumber dana dan pemasangannya", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollFundingSource", "Read")]
    public Task<IActionResult> List([FromQuery] PayrollFundingSourceQuery query, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.GetPagedAsync(query, cancellationToken), "Sumber dana berhasil dimuat.");

    [HttpGet("components")]
    [AccessAction("Read", "Read Payroll Funding Source", Description = "Melihat sumber dana dan pemasangannya", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("PayrollFundingSource", "Read")]
    public Task<IActionResult> Components([FromQuery] PayrollFundingComponentQuery query, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.GetComponentsAsync(query, cancellationToken), "Komponen penghasilan berhasil dimuat.");

    [HttpPost]
    [AccessAction("Create", "Create Payroll Funding Source", Description = "Menambah sumber dana", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("PayrollFundingSource", "Create")]
    public Task<IActionResult> Create([FromBody] SavePayrollFundingSourceRequest request, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.CreateAsync(request, CurrentUserId(), cancellationToken), "Sumber dana berhasil dibuat.");

    [HttpPut("{id:guid}")]
    [AccessAction("Update", "Update Payroll Funding Source", Description = "Mengubah sumber dana dan memasangnya pada komponen", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("PayrollFundingSource", "Update")]
    public Task<IActionResult> Update(Guid id, [FromBody] SavePayrollFundingSourceRequest request, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.UpdateAsync(id, request, CurrentUserId(), cancellationToken), "Sumber dana berhasil diubah.");

    [HttpPut("components")]
    [AccessAction("Update", "Update Payroll Funding Source", Description = "Mengubah sumber dana dan memasangnya pada komponen", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("PayrollFundingSource", "Update")]
    public Task<IActionResult> Assign([FromBody] AssignPayrollFundingSourceRequest request, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.AssignAsync(request, CurrentUserId(), cancellationToken), "Sumber dana komponen berhasil disimpan.");

    [HttpDelete("{id:guid}")]
    [AccessAction("Delete", "Delete Payroll Funding Source", Description = "Menghapus sumber dana yang tidak dipakai", AccessType = AccessTypes.Delete, SortOrder = 4)]
    [AccessPermission("PayrollFundingSource", "Delete")]
    public Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        PayrollControllerSupport.RunAsync(() => _service.DeleteAsync(id, CurrentUserId(), cancellationToken), "Sumber dana berhasil dihapus.");
}

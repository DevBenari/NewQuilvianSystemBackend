using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.Controllers;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/corporate/asset-management/valuation/accounting-outbox")]
[AccessController("CORPORATE_ASSET_MANAGEMENT_VALUATION", "Corporate Asset Management Valuation", "Accounting Outbox",
    AreaName = "Corporate", ControllerName = "AssetAccountingOutbox", Description = "Status pengiriman kejadian nilai aset ke Akuntansi dan coba ulang kiriman yang gagal", SortOrder = 7)]
[Tags("Corporate / Asset Management / Valuation / Accounting Outbox")]
public sealed class AssetAccountingOutboxController : AssetMasterControllerBase
{
    private readonly AssetAccountingOutboxService _service;

    public AssetAccountingOutboxController(AssetAccountingOutboxService service) => _service = service;

    [HttpGet("filters/metadata")]
    [AccessAction("Read", "Read Accounting Outbox", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetAccountingOutbox", "Read")]
    [ProducesResponseType(typeof(ApiResponse<AssetMasterFilterMetadataResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetMetadata() =>
        ExecuteAsync(() => Task.FromResult(_service.GetMetadata()), "Metadata kotak keluar Akuntansi berhasil diambil.");

    [HttpGet("summary")]
    [AccessAction("Read", "Read Accounting Outbox", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetAccountingOutbox", "Read")]
    [ProducesResponseType(typeof(ApiResponse<AccountingOutboxSummaryResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetSummary(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetSummaryAsync(cancellationToken), "Ringkasan kotak keluar Akuntansi berhasil diambil.");

    [HttpGet]
    [AccessAction("Read", "Read Accounting Outbox", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetAccountingOutbox", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AccountingOutboxItemResponse>>), StatusCodes.Status200OK)]
    public Task<IActionResult> Get([FromQuery] AccountingOutboxPagedQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetListAsync(request, cancellationToken), "Daftar kiriman ke Akuntansi berhasil diambil.");

    [HttpPost("{id:guid}/retry")]
    [AccessAction("Retry", "Retry Accounting Outbox", AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission("AssetAccountingOutbox", "Retry")]
    [ProducesResponseType(typeof(ApiResponse<AccountingOutboxItemResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> Retry(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.RetryAsync(id, CurrentUserId(), cancellationToken), "Kiriman dikembalikan ke antrean pengiriman ke Akuntansi.");
}

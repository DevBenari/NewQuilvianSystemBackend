using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.Controllers;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/corporate/asset-management/valuation/books")]
[AccessController("CORPORATE_ASSET_MANAGEMENT_VALUATION", "Corporate Asset Management Valuation", "Asset Book",
    AreaName = "Corporate", ControllerName = "AssetBook", Description = "Buku nilai, harga perolehan, dan riwayat nilai aset", SortOrder = 6)]
[Tags("Corporate / Asset Management / Valuation / Asset Book")]
public sealed class AssetBooksController : AssetMasterControllerBase
{
    private readonly AssetValuationQueryService _service;

    public AssetBooksController(AssetValuationQueryService service) => _service = service;

    [HttpGet("{assetId:guid}/entries")]
    [AccessAction("Read", "Read Asset Book", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetBook", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AssetValueEntryResponse>>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetEntries(Guid assetId, [FromQuery] AssetValueEntryQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetEntriesAsync(assetId, request, cancellationToken), "Riwayat perubahan nilai aset berhasil diambil.");
}

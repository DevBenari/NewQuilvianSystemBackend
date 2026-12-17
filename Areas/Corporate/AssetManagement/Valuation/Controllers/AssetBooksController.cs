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

    [HttpGet("filters/metadata")]
    [AccessAction("Read", "Read Asset Book", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetBook", "Read")]
    [ProducesResponseType(typeof(ApiResponse<AssetBookMetadataResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetMetadata(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetBookMetadataAsync(cancellationToken), "Metadata buku nilai berhasil diambil.");

    [HttpGet("summary")]
    [AccessAction("Read", "Read Asset Book", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetBook", "Read")]
    [ProducesResponseType(typeof(ApiResponse<AssetBookTotalsResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetSummary([FromQuery] AssetBookPagedQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetBookTotalsAsync(request, cancellationToken), "Ringkasan nilai aset berhasil diambil.");

    [HttpGet]
    [AccessAction("Read", "Read Asset Book", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetBook", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AssetBookListItemResponse>>), StatusCodes.Status200OK)]
    public Task<IActionResult> Get([FromQuery] AssetBookPagedQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetBooksAsync(request, cancellationToken), "Nilai buku aset berhasil diambil.");

    [HttpGet("acquisition-costs")]
    [AccessAction("Read", "Read Asset Book", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetBook", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AssetBookListItemResponse>>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetAcquisitionCosts([FromQuery] AssetBookPagedQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetAcquisitionCostsAsync(request, cancellationToken), "Harga perolehan aset berhasil diambil.");

    [HttpGet("{assetId:guid}")]
    [AccessAction("Read", "Read Asset Book", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetBook", "Read")]
    [ProducesResponseType(typeof(ApiResponse<AssetBookDetailResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetById(Guid assetId, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetBookAsync(assetId, cancellationToken), "Rincian buku nilai aset berhasil diambil.");

    [HttpGet("{assetId:guid}/entries")]
    [AccessAction("Read", "Read Asset Book", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetBook", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AssetValueEntryResponse>>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetEntries(Guid assetId, [FromQuery] AssetValueEntryQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetEntriesAsync(assetId, request, cancellationToken), "Riwayat perubahan nilai aset berhasil diambil.");
}

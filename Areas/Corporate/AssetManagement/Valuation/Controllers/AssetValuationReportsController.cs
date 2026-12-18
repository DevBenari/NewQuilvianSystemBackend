using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.Controllers;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/corporate/asset-management/valuation/reports")]
[AccessController("CORPORATE_ASSET_MANAGEMENT_VALUATION", "Corporate Asset Management Valuation", "Asset Book",
    AreaName = "Corporate", ControllerName = "AssetBook", Description = "Buku nilai, harga perolehan, dan riwayat nilai aset", SortOrder = 6)]
[Tags("Corporate / Asset Management / Valuation / Report")]
public sealed class AssetValuationReportsController : AssetMasterControllerBase
{
    private readonly AssetValuationQueryService _service;

    public AssetValuationReportsController(AssetValuationQueryService service) => _service = service;

    [HttpGet("valuation")]
    [AccessAction("Read", "Read Asset Book", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetBook", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AssetBookListItemResponse>>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetValuation([FromQuery] AssetBookPagedQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetValuationReportAsync(request, cancellationToken), "Laporan nilai aset berhasil diambil.");

    [HttpGet("valuation/export")]
    [AccessAction("Read", "Read Asset Book", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetBook", "Read")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, AssetReportWorkbook.ContentType)]
    public async Task<IActionResult> ExportValuation([FromQuery] AssetBookPagedQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var file = await _service.ExportValuationReportAsync(request, CurrentUserId(), cancellationToken);
            return File(file.Content, AssetReportWorkbook.ContentType, file.FileName);
        }
        catch (AssetManagementException exception)
        {
            return StatusCode(exception.StatusCode, ApiResponse<object>.Fail(exception.StatusCode, exception.Message, new { code = exception.Code }));
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.Controllers;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/corporate/asset-management/valuation/value-changes")]
[AccessController("CORPORATE_ASSET_MANAGEMENT_VALUATION", "Corporate Asset Management Valuation", "Value Change",
    AreaName = "Corporate", ControllerName = "AssetValueChange", Description = "Pengajuan dan persetujuan perubahan nilai aset", SortOrder = 5)]
[Tags("Corporate / Asset Management / Valuation / Value Change")]
public sealed class AssetValueChangesController : AssetMasterControllerBase
{
    private readonly AssetValueChangeService _service;

    public AssetValueChangesController(AssetValueChangeService service) => _service = service;

    [HttpGet("filters/metadata")]
    [AccessAction("Read", "Read Value Change", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetValueChange", "Read")]
    [ProducesResponseType(typeof(ApiResponse<AssetMasterFilterMetadataResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetMetadata() =>
        ExecuteAsync(() => Task.FromResult(_service.GetMetadata()), "Metadata perubahan nilai berhasil diambil.");

    [HttpGet("summary")]
    [AccessAction("Read", "Read Value Change", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetValueChange", "Read")]
    [ProducesResponseType(typeof(ApiResponse<ValueChangeSummaryResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetSummary(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetSummaryAsync(CurrentUserId(), cancellationToken), "Ringkasan perubahan nilai berhasil diambil.");

    [HttpGet("assets")]
    [AccessAction("Create", "Create Value Change", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("AssetValueChange", "Create")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ValueChangeAssetResponse>>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetEligibleAssets([FromQuery] ValueChangeAssetQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetEligibleAssetsAsync(request, cancellationToken), "Daftar aset bernilai buku berhasil diambil.");

    [HttpGet]
    [AccessAction("Read", "Read Value Change", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetValueChange", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ValueChangeResponse>>), StatusCodes.Status200OK)]
    public Task<IActionResult> Get([FromQuery] ValueChangePagedQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetListAsync(request, CurrentUserId(), cancellationToken), "Daftar pengajuan perubahan nilai berhasil diambil.");

    [HttpGet("{id:guid}")]
    [AccessAction("Read", "Read Value Change", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetValueChange", "Read")]
    [ProducesResponseType(typeof(ApiResponse<ValueChangeResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetAsync(id, CurrentUserId(), cancellationToken), "Rincian pengajuan perubahan nilai berhasil diambil.");

    [HttpGet("{id:guid}/evidence")]
    [AccessAction("Read", "Read Value Change", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetValueChange", "Read")]
    [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEvidence(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var content = await _service.OpenEvidenceAsync(id, CurrentUserId(), cancellationToken);
            return File(content.Stream, content.ContentType, content.FileName);
        }
        catch (AssetManagementException exception)
        {
            return StatusCode(exception.StatusCode, ApiResponse<object>.Fail(exception.StatusCode, exception.Message, new { code = exception.Code }));
        }
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [AccessAction("Create", "Create Value Change", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("AssetValueChange", "Create")]
    [ProducesResponseType(typeof(ApiResponse<ValueChangeResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> Create([FromForm] ValueChangeCreateRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CreateAsync(request, CurrentUserId(), cancellationToken), "Perubahan nilai berhasil diajukan dan menunggu persetujuan Kepala Akuntansi.");

    [HttpPost("{id:guid}/decide")]
    [AccessAction("Approve", "Approve Value Change", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("AssetValueChange", "Approve")]
    [ProducesResponseType(typeof(ApiResponse<ValueChangeResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> Decide(Guid id, [FromBody] ValueChangeDecisionRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _service.DecideAsync(id, request, CurrentUserId(), cancellationToken),
            request?.Approve == false ? "Pengajuan perubahan nilai ditolak." : "Perubahan nilai disetujui dan diterapkan ke buku nilai.");

    [HttpPost("{id:guid}/cancel")]
    [AccessAction("Create", "Create Value Change", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("AssetValueChange", "Create")]
    [ProducesResponseType(typeof(ApiResponse<ValueChangeResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> Cancel(Guid id, [FromBody] ValueChangeDecisionRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CancelAsync(id, request, CurrentUserId(), cancellationToken), "Pengajuan perubahan nilai dibatalkan.");
}

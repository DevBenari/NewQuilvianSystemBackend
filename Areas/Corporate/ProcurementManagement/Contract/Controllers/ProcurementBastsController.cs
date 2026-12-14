using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Controllers;

/// <summary>
/// BAST (PBJ-KP-API 1.0 §Procurement BAST; BE-PBJ-KP-008): daftar (menu 9), detail, dan dokumen PDF untuk ditandatangani. BAST
/// lahir dan batal bersama pemeriksaannya, sehingga controller ini baca saja.
/// </summary>
/// <remarks>
/// Memakai resource hak akses <c>ProcurementInspection</c> yang sama dengan <see cref="ProcurementInspectionsController"/>
/// (PBJ-KP-PERM 1.0: BAST tidak punya resource sendiri; pola dua controller satu resource seperti
/// <c>PackagePlansController</c>/<c>PlanConsolidationsController</c>). Controller hanya meneruskan ke
/// <see cref="ProcurementInspectionService"/> (QBE-SVC-001).
/// </remarks>
[ApiController]
[Authorize]
[Route("api/v1/corporate/procurement-management/procurement-basts")]
[AccessController(ProcurementPermissions.ContractModuleCode, ProcurementPermissions.ContractModuleName, "Procurement Inspection",
    AreaName = ProcurementPermissions.AreaName, ControllerName = ProcurementPermissions.InspectionResource,
    Description = "Pemeriksaan barang/jasa dan BAST", SortOrder = 3)]
[Tags("Corporate / Procurement Management / Contract / Procurement BAST")]
public sealed class ProcurementBastsController : ControllerBase
{
    private const string Resource = ProcurementPermissions.InspectionResource;
    private readonly ProcurementInspectionService _service;

    public ProcurementBastsController(ProcurementInspectionService service)
    {
        _service = service;
    }

    /// <summary>Daftar BAST dalam cakupan unit; periode = tanggal BAST.</summary>
    [HttpGet]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Inspection", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<BastListItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> GetPaged([FromQuery] BastQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetBastPagedAsync(User, request, cancellationToken), "Daftar BAST berhasil diambil.");

    [HttpGet("{id:guid}")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Inspection", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<BastResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetBastByIdAsync(User, id, cancellationToken), "Detail BAST berhasil diambil.");

    /// <summary>Dokumen BAST PDF (tanpa nilai uang); BAST batal diberi tanda "DIBATALKAN".</summary>
    [HttpGet("{id:guid}/document")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Inspection", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocument(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var document = await _service.GetBastDocumentAsync(User, id, cancellationToken);
            return File(document.Content, "application/pdf", document.FileName);
        }
        catch (KeyNotFoundException exception) { return NotFound(ApiResponse<object>.Fail(404, exception.Message)); }
    }

    private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> command, string message)
    {
        try
        {
            return Ok(ApiResponse<T>.Ok(await command(), message));
        }
        catch (KeyNotFoundException exception) { return NotFound(ApiResponse<object>.Fail(404, exception.Message)); }
        catch (ProcurementPeriodFilterException exception) { return UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message, new { code = exception.Code })); }
    }
}

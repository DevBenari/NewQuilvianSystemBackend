using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Controllers;

/// <summary>
/// Ketidaksesuaian/NCR (PBJ-KP-API 1.0 §Procurement Non Conformance; BE-PBJ-KP-009): metadata saringan, daftar (menu 9
/// Ketidaksesuaian), NCR susulan dari pemeriksaan berlaku, detail, tutup dengan catatan tindak lanjut, dan riwayat.
/// </summary>
/// <remarks>
/// Transaksi ber-lifecycle: tidak ada <c>GET /options</c>, <c>PUT</c>, <c>PATCH /{id}/status</c>, atau <c>DELETE /{id}</c>;
/// perpindahan <c>OPEN</c> → <c>CLOSED</c> lewat <c>POST /{id}/close</c>. NCR awal tetap dicatat bersama pemeriksaannya
/// (<c>POST /procurement-inspections</c>). Cakupan = cakupan unit kontrak; di luar cakupan dijawab 404. Controller hanya
/// meneruskan ke <see cref="ProcurementNonConformanceService"/> (QBE-SVC-001).
/// </remarks>
[ApiController]
[Authorize]
[Route("api/v1/corporate/procurement-management/procurement-nonconformances")]
[AccessController(ProcurementPermissions.ContractModuleCode, ProcurementPermissions.ContractModuleName, "Procurement Non Conformance",
    AreaName = ProcurementPermissions.AreaName, ControllerName = ProcurementPermissions.NonConformanceResource,
    Description = "Ketidaksesuaian (NCR) hasil pemeriksaan dan penutupannya", SortOrder = 4)]
[Tags("Corporate / Procurement Management / Contract / Procurement Non Conformance")]
public sealed class ProcurementNonConformancesController : ControllerBase
{
    private const string Resource = ProcurementPermissions.NonConformanceResource;
    private readonly ProcurementNonConformanceService _service;

    public ProcurementNonConformancesController(ProcurementNonConformanceService service)
    {
        _service = service;
    }

    [HttpGet("filters/metadata")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Non Conformance", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<NcrFilterMetadataResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetFilterMetadata() =>
        ExecuteAsync(() => _service.GetFilterMetadataAsync(), "Metadata filter NCR berhasil diambil.");

    /// <summary>Daftar NCR dalam cakupan unit; periode = tanggal NCR dicatat.</summary>
    [HttpGet]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Non Conformance", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<NcrListItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> GetPaged([FromQuery] NonConformanceQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetPagedAsync(User, request, cancellationToken), "Daftar NCR berhasil diambil.");

    /// <summary>NCR susulan dari pemeriksaan berlaku (<c>RECORDED</c>); pemeriksaan batal → 409 <c>PBJ-VAL-160</c>.</summary>
    [HttpPost]
    [AccessAction(ProcurementPermissions.CreateAction, "Create Procurement Non Conformance", Description = "Mencatat NCR susulan dari pemeriksaan berlaku", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.CreateAction)]
    [ProducesResponseType(typeof(ApiResponse<NcrResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> Create([FromBody] CreateNonConformanceRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CreateAsync(User, request, cancellationToken), "NCR berhasil dicatat.", StatusCodes.Status201Created);

    [HttpGet("{id:guid}")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Non Conformance", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<NcrResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetByIdAsync(User, id, cancellationToken), "Detail NCR berhasil diambil.");

    /// <summary>Tutup NCR setelah tindak lanjut terverifikasi; catatan kosong → 422 <c>PBJ-VAL-179</c> (PBJ-DEC-120).</summary>
    [HttpPost("{id:guid}/close")]
    [AccessAction(ProcurementPermissions.CloseAction, "Close Procurement Non Conformance", Description = "Menutup NCR dengan catatan tindak lanjut", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission(Resource, ProcurementPermissions.CloseAction)]
    [ProducesResponseType(typeof(ApiResponse<NcrResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Close(Guid id, [FromBody] CloseNonConformanceRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CloseAsync(User, id, request, cancellationToken), "NCR berhasil ditutup.");

    [HttpGet("{id:guid}/history")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Non Conformance", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<List<DocumentHistoryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetHistory(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetHistoryAsync(User, id, cancellationToken), "Riwayat NCR berhasil diambil.");

    private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> command, string message, int successStatus = StatusCodes.Status200OK)
    {
        try
        {
            var result = ApiResponse<T>.Ok(await command(), message);
            return successStatus == StatusCodes.Status200OK ? Ok(result) : StatusCode(successStatus, result);
        }
        catch (KeyNotFoundException exception) { return NotFound(ApiResponse<object>.Fail(404, exception.Message)); }
        catch (ProcurementContractBadRequestException exception) { return BadRequest(ApiResponse<object>.Fail(400, exception.Message)); }
        catch (ProcurementContractForbiddenException exception) { return StatusCode(StatusCodes.Status403Forbidden, ForbiddenBody(exception)); }
        catch (ProcurementPeriodFilterException exception) { return UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message, new { code = exception.Code })); }
        catch (ProcurementContractValidationException exception) { return UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message, new { code = exception.Code })); }
        catch (ProcurementContractConflictException exception) { return Conflict(ApiResponse<object>.Fail(409, exception.Message, new { code = exception.Code })); }
    }

    private static ApiResponse<object> ForbiddenBody(ProcurementContractForbiddenException exception) =>
        exception.Code == null
            ? ApiResponse<object>.Fail(403, exception.Message)
            : ApiResponse<object>.Fail(403, exception.Message, new { code = exception.Code });
}

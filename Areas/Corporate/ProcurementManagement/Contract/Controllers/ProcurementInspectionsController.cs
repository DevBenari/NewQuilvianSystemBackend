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
/// Pemeriksaan barang/jasa (PBJ-KP-API 1.0 §Procurement Inspection; BE-PBJ-KP-008): metadata saringan, daftar (menu 9
/// Pemeriksaan Barang/Jasa dan menu 8 Serah Terima Pengerjaan lewat <c>inspectionType=SERVICE</c>), detail, riwayat, catat
/// pemeriksaan + BAST + NCR awal dalam satu simpan, dan batalkan beserta BAST-nya.
/// </summary>
/// <remarks>
/// Transaksi ber-lifecycle: tidak ada <c>GET /options</c>, <c>PUT</c>, <c>PATCH /{id}/status</c>, atau <c>DELETE /{id}</c>;
/// pemeriksaan yang salah dibatalkan lewat <c>POST /{id}/cancel</c>. Cakupan = cakupan unit kontrak; di luar cakupan dijawab
/// 404. Pemeriksa ≠ pencatat kontrak diperiksa service (403 <c>PBJ-VAL-171</c>, PBJ-DEC-122), bukan dari nama peran. Controller
/// hanya meneruskan ke <see cref="ProcurementInspectionService"/> (QBE-SVC-001).
/// </remarks>
[ApiController]
[Authorize]
[Route("api/v1/corporate/procurement-management/procurement-inspections")]
[AccessController(ProcurementPermissions.ContractModuleCode, ProcurementPermissions.ContractModuleName, "Procurement Inspection",
    AreaName = ProcurementPermissions.AreaName, ControllerName = ProcurementPermissions.InspectionResource,
    Description = "Pemeriksaan barang/jasa dan BAST", SortOrder = 3)]
[Tags("Corporate / Procurement Management / Contract / Procurement Inspection")]
public sealed class ProcurementInspectionsController : ControllerBase
{
    private const string Resource = ProcurementPermissions.InspectionResource;
    private readonly ProcurementInspectionService _service;

    public ProcurementInspectionsController(ProcurementInspectionService service)
    {
        _service = service;
    }

    [HttpGet("filters/metadata")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Inspection", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<InspectionFilterMetadataResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetFilterMetadata() =>
        ExecuteAsync(() => _service.GetFilterMetadataAsync(), "Metadata filter pemeriksaan berhasil diambil.");

    /// <summary>Daftar pemeriksaan dalam cakupan unit; periode = tanggal pemeriksaan.</summary>
    [HttpGet]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Inspection", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<InspectionListItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> GetPaged([FromQuery] InspectionQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetPagedAsync(User, request, cancellationToken), "Daftar pemeriksaan berhasil diambil.");

    [HttpGet("{id:guid}")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Inspection", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<InspectionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetByIdAsync(User, id, cancellationToken), "Detail pemeriksaan berhasil diambil.");

    [HttpGet("{id:guid}/history")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Inspection", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<List<DocumentHistoryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetHistory(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetHistoryAsync(User, id, cancellationToken), "Riwayat pemeriksaan berhasil diambil.");

    /// <summary>
    /// Catat pemeriksaan + BAST (bila ada yang diterima) + NCR awal dalam satu simpan; syarat termin dihitung ulang
    /// (PBJ-DEC-134, 135).
    /// </summary>
    [HttpPost]
    [AccessAction(ProcurementPermissions.CreateAction, "Create Procurement Inspection", Description = "Mencatat pemeriksaan, BAST, dan NCR awal", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.CreateAction)]
    [ProducesResponseType(typeof(ApiResponse<InspectionResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Record([FromBody] RecordInspectionRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.RecordAsync(User, request, cancellationToken), "Pemeriksaan berhasil dicatat.", StatusCodes.Status201Created);

    /// <summary>Batalkan pemeriksaan beserta BAST-nya; NCR pemeriksaan itu harus sudah ditutup (PBJ-VAL-178).</summary>
    [HttpPost("{id:guid}/cancel")]
    [AccessAction(ProcurementPermissions.CancelAction, "Cancel Procurement Inspection", Description = "Membatalkan pemeriksaan beserta BAST-nya", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission(Resource, ProcurementPermissions.CancelAction)]
    [ProducesResponseType(typeof(ApiResponse<InspectionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Cancel(Guid id, [FromBody] CancelInspectionRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CancelAsync(User, id, request, cancellationToken), "Pemeriksaan berhasil dibatalkan.");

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

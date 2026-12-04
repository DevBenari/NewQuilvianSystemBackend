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
/// SPK/Kontrak — bagian baca dan draf (BE-PBJ-KP-004; PBJ-KP-API 1.0 §Procurement Contract): metadata saringan, ringkasan,
/// daftar (saringan jenis, paket, tahun), paket siap kontrak, buat draf, detail, ubah draf, riwayat. Ajukan dan persetujuan
/// (<c>BE-PBJ-KP-006</c>), monitoring (<c>BE-PBJ-KP-007</c>), serta selesai dan putus (<c>BE-PBJ-KP-011</c>) ditambahkan task-nya.
/// </summary>
/// <remarks>
/// Transaksi ber-lifecycle, bukan master data: tidak ada <c>GET /options</c>, <c>PATCH /{id}/status</c>, atau
/// <c>DELETE /{id}</c>. Kontrak di luar cakupan unit pengguna dijawab 404. Controller hanya meneruskan ke
/// <see cref="ProcurementContractService"/> (QBE-SVC-001).
/// </remarks>
[ApiController]
[Authorize]
[Route("api/v1/corporate/procurement-management/procurement-contracts")]
[AccessController(ProcurementPermissions.ContractModuleCode, ProcurementPermissions.ContractModuleName, "Procurement Contract",
    AreaName = ProcurementPermissions.AreaName, ControllerName = ProcurementPermissions.ContractResource,
    Description = "SPK dan kontrak dari paket yang sudah dipesan", SortOrder = 1)]
[Tags("Corporate / Procurement Management / Contract / Procurement Contract")]
public sealed class ProcurementContractsController : ControllerBase
{
    private const string Resource = ProcurementPermissions.ContractResource;
    private readonly ProcurementContractService _service;

    public ProcurementContractsController(ProcurementContractService service)
    {
        _service = service;
    }

    [HttpGet("filters/metadata")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractFilterMetadataResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetFilterMetadata(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetFilterMetadataAsync(cancellationToken), "Metadata filter kontrak berhasil diambil.");

    [HttpGet("summary")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractSummaryResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetSummary(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetSummaryAsync(User, cancellationToken), "Ringkasan kontrak berhasil diambil.");

    /// <summary>Daftar kontrak untuk menu SPK, Kontrak, Arsip, Penyelesaian, dan Monitoring Pesanan; nilai null tanpa izin harga.</summary>
    [HttpGet]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ContractListItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Get([FromQuery] ContractQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetPagedAsync(User, request, cancellationToken), "Daftar kontrak berhasil diambil.");

    /// <summary>Paket <c>ORDERED</c> tanpa kontrak hidup dalam cakupan unit, beserta jenis dokumen hasil aturan; tanpa harga.</summary>
    [HttpGet("orderable-packages")]
    [AccessAction(ProcurementPermissions.CreateAction, "Create Procurement Contract", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.CreateAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<OrderablePackageItem>>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetOrderablePackages([FromQuery] OrderablePackageQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetOrderablePackagesAsync(User, request, cancellationToken), "Paket siap kontrak berhasil diambil.");

    [HttpGet("{id:guid}")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetByIdAsync(User, id, cancellationToken), "Detail kontrak berhasil diambil.");

    [HttpGet("{id:guid}/history")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<List<DocumentHistoryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetHistory(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetHistoryAsync(User, id, cancellationToken), "Riwayat kontrak berhasil diambil.");

    /// <summary>Buat SPK/kontrak draf dari paket <c>ORDERED</c>; barang, nilai, vendor, dan unit disalin dari paket.</summary>
    [HttpPost]
    [AccessAction(ProcurementPermissions.CreateAction, "Create Procurement Contract", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.CreateAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Create([FromBody] CreateContractRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CreateAsync(User, request, cancellationToken), "Draf kontrak berhasil dibuat.", StatusCodes.Status201Created);

    /// <summary>Ubah draf <c>DRAFT</c>/<c>RETURNED</c>: data minimum, tahap, termin.</summary>
    [HttpPut("{id:guid}")]
    [AccessAction(ProcurementPermissions.UpdateAction, "Update Procurement Contract", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission(Resource, ProcurementPermissions.UpdateAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(Guid id, [FromBody] UpdateContractRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.UpdateAsync(User, id, request, cancellationToken), "Draf kontrak berhasil disimpan.");

    private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> command, string message, int successStatus = StatusCodes.Status200OK)
    {
        try
        {
            var result = ApiResponse<T>.Ok(await command(), message);
            return successStatus == StatusCodes.Status200OK ? Ok(result) : StatusCode(successStatus, result);
        }
        catch (KeyNotFoundException exception) { return NotFound(ApiResponse<object>.Fail(404, exception.Message)); }
        catch (ProcurementContractBadRequestException exception) { return BadRequest(ApiResponse<object>.Fail(400, exception.Message)); }
        catch (ProcurementContractForbiddenException exception) { return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<object>.Fail(403, exception.Message)); }
        catch (ProcurementPeriodFilterException exception) { return UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message, new { code = exception.Code })); }
        catch (ProcurementContractValidationException exception) { return UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message, new { code = exception.Code })); }
        catch (ProcurementContractConflictException exception) { return Conflict(ApiResponse<object>.Fail(409, exception.Message, new { code = exception.Code })); }
    }
}

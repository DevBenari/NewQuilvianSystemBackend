using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Controllers;

/// <summary>
/// Penawaran vendor yang dicatat Tim Pengadaan (BE-PBJ-PS-010; PBJ-PS-API 1.0 §Procurement Quotation; PBJ-PS-STATE 1.1 bagian 3):
/// daftar per RFQ atau paket, detail, catat, ubah, batalkan catatan salah; negosiasi per putaran dan perbandingan harga
/// (BE-PBJ-PS-012).
/// </summary>
/// <remarks>
/// Transaksi ber-lifecycle tanpa portal vendor (PBJ-DEC-067): tidak ada <c>GET /options</c>, <c>PATCH /{id}/status</c>, atau
/// <c>DELETE /{id}</c>; catatan salah dibatalkan lewat aksi <c>void</c>. Harga dikosongkan bagi pengguna tanpa
/// <c>ProcurementPackage : ReadPrice</c>. Penawaran paket di luar cakupan unit pengguna dijawab 404. Controller hanya
/// meneruskan ke <see cref="ProcurementQuotationService"/> (QBE-SVC-001).
/// </remarks>
[ApiController]
[Authorize]
[Route("api/v1/corporate/procurement-management/procurement-quotations")]
[AccessController(ProcurementPermissions.SourcingModuleCode, ProcurementPermissions.SourcingModuleName, "Procurement Quotation",
    AreaName = ProcurementPermissions.AreaName, ControllerName = ProcurementPermissions.QuotationResource,
    Description = "Penawaran vendor yang dicatat Tim Pengadaan dari RFQ", SortOrder = 3)]
[Tags("Corporate / Procurement Management / Sourcing / Procurement Quotation")]
public sealed class ProcurementQuotationsController : ControllerBase
{
    private const string Resource = ProcurementPermissions.QuotationResource;
    private readonly ProcurementQuotationService _service;

    public ProcurementQuotationsController(ProcurementQuotationService service) => _service = service;

    /// <summary>Penawaran per RFQ (<c>rfqId</c>) atau per paket (<c>packageId</c>); catatan <c>VOID</c> hanya bila diminta.</summary>
    [HttpGet]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Quotation", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<List<QuotationListItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> Get([FromQuery] QuotationQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetListAsync(User, request, cancellationToken), "Daftar penawaran berhasil diambil.");

    /// <summary>
    /// Perbandingan penawaran paket: keabsahan, hasil evaluasi, kelayakan vendor, total akhir, peringkat, terendah (BE-PBJ-PS-012;
    /// PBJ-DEC-085). Harga, peringkat, dan tanda terendah kosong tanpa <c>ProcurementPackage : ReadPrice</c>.
    /// </summary>
    [HttpGet("comparison")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Quotation", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<QuotationComparisonResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetComparison([FromQuery] Guid packageId, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetComparisonAsync(User, packageId, cancellationToken), "Perbandingan penawaran berhasil diambil.");

    [HttpGet("{id:guid}")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Quotation", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<QuotationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetByIdAsync(User, id, cancellationToken), "Detail penawaran berhasil diambil.");

    /// <summary>Catat penawaran vendor yang diundang; PPN bawaan dari Master Data vendor, harga akhir termasuk PPN.</summary>
    [HttpPost]
    [AccessAction(ProcurementPermissions.CreateAction, "Create Procurement Quotation", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.CreateAction)]
    [ProducesResponseType(typeof(ApiResponse<QuotationResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Record([FromBody] RecordQuotationRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.RecordAsync(User, request, cancellationToken), "Penawaran berhasil dicatat.", StatusCodes.Status201Created);

    /// <summary>Ubah catatan sebelum evaluasi atau negosiasi; hanya pencatatnya.</summary>
    [HttpPut("{id:guid}")]
    [AccessAction(ProcurementPermissions.UpdateAction, "Update Procurement Quotation", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission(Resource, ProcurementPermissions.UpdateAction)]
    [ProducesResponseType(typeof(ApiResponse<QuotationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> Update(Guid id, [FromBody] UpdateQuotationRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.UpdateAsync(User, id, request, cancellationToken), "Catatan penawaran berhasil diubah.");

    /// <summary>Batalkan catatan penawaran yang salah; alasan wajib.</summary>
    [HttpPost("{id:guid}/void")]
    [AccessAction(ProcurementPermissions.CancelAction, "Cancel Procurement Quotation", Description = "Membatalkan catatan penawaran yang salah", AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission(Resource, ProcurementPermissions.CancelAction)]
    [ProducesResponseType(typeof(ApiResponse<QuotationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> VoidQuotation(Guid id, [FromBody] VoidQuotationRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.VoidAsync(User, id, request, cancellationToken), "Catatan penawaran berhasil dibatalkan.");

    /// <summary>Catat satu putaran negosiasi; hanya penawaran sah dan Lulus, harga tidak boleh naik (BE-PBJ-PS-012; PBJ-ASM-005).</summary>
    [HttpPost("{id:guid}/negotiations")]
    [AccessAction(ProcurementPermissions.NegotiateAction, "Negotiate Procurement Quotation", Description = "Mencatat putaran negosiasi harga penawaran", AccessType = AccessTypes.Update, SortOrder = 5)]
    [AccessPermission(Resource, ProcurementPermissions.NegotiateAction)]
    [ProducesResponseType(typeof(ApiResponse<QuotationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Negotiate(Guid id, [FromBody] RecordNegotiationRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.NegotiateAsync(User, id, request, cancellationToken), "Negosiasi berhasil dicatat.");

    private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> command, string message, int successStatus = StatusCodes.Status200OK)
    {
        try
        {
            var result = ApiResponse<T>.Ok(await command(), message);
            return successStatus == StatusCodes.Status200OK ? Ok(result) : StatusCode(successStatus, result);
        }
        catch (KeyNotFoundException exception) { return NotFound(ApiResponse<object>.Fail(404, exception.Message)); }
        catch (ProcurementSourcingBadRequestException exception) { return BadRequest(ApiResponse<object>.Fail(400, exception.Message)); }
        catch (ProcurementSourcingForbiddenException exception) { return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<object>.Fail(403, exception.Message)); }
        catch (ProcurementSourcingValidationException exception) { return UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message, new { code = exception.Code })); }
        catch (ProcurementSourcingConflictException exception) { return Conflict(ApiResponse<object>.Fail(409, exception.Message, new { code = exception.Code })); }
    }
}

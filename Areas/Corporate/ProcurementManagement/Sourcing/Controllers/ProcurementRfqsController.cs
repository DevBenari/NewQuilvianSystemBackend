using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Sourcing.Controllers;

/// <summary>
/// RFQ ke vendor layak (BE-PBJ-PS-009; PBJ-PS-API 1.0 §Procurement RFQ; PBJ-PS-STATE 1.1 bagian 2): metadata saringan, daftar,
/// vendor layak, buat/ubah draf, detail, riwayat, kirim, perpanjang batas waktu, tutup, gagal, dokumen PDF untuk vendor.
/// </summary>
/// <remarks>
/// Transaksi ber-lifecycle, bukan master data: tidak ada <c>GET /options</c>, <c>PATCH /{id}/status</c>, atau
/// <c>DELETE /{id}</c>. RFQ yang tidak jadi dipakai dinyatakan gagal, atau ikut dibatalkan saat persiapan paket dibuka ulang.
/// RFQ paket di luar cakupan unit pengguna dijawab 404. Controller hanya meneruskan ke <see cref="ProcurementRfqService"/>
/// (QBE-SVC-001).
/// </remarks>
[ApiController]
[Authorize]
[Route("api/v1/corporate/procurement-management/procurement-rfqs")]
[AccessController(ProcurementPermissions.SourcingModuleCode, ProcurementPermissions.SourcingModuleName, "Procurement RFQ",
    AreaName = ProcurementPermissions.AreaName, ControllerName = ProcurementPermissions.RfqResource,
    Description = "Permintaan penawaran ke vendor layak untuk paket yang persiapannya disetujui", SortOrder = 2)]
[Tags("Corporate / Procurement Management / Sourcing / Procurement RFQ")]
public sealed class ProcurementRfqsController : ControllerBase
{
    private const string Resource = ProcurementPermissions.RfqResource;
    private readonly ProcurementRfqService _service;

    public ProcurementRfqsController(ProcurementRfqService service) => _service = service;

    [HttpGet("filters/metadata")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement RFQ", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<RfqFilterMetadataResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetFilterMetadata() =>
        ExecuteAsync(() => Task.FromResult(_service.GetFilterMetadata()), "Metadata filter RFQ berhasil diambil.");

    [HttpGet]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement RFQ", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<RfqListItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Get([FromQuery] RfqQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetPagedAsync(User, request, cancellationToken), "Daftar RFQ berhasil diambil.");

    /// <summary>Vendor yang layak untuk semua kategori barang paket (PBJ-ASM-006).</summary>
    [HttpGet("eligible-vendors")]
    [AccessAction(ProcurementPermissions.CreateAction, "Create Procurement RFQ", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.CreateAction)]
    [ProducesResponseType(typeof(ApiResponse<List<EligibleVendorResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetEligibleVendors([FromQuery] Guid packageId, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetEligibleVendorsAsync(User, packageId, cancellationToken), "Vendor layak berhasil diambil.");

    [HttpGet("{id:guid}")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement RFQ", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<RfqResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetByIdAsync(User, id, cancellationToken), "Detail RFQ berhasil diambil.");

    [HttpGet("{id:guid}/history")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement RFQ", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<List<DocumentHistoryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetHistory(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetHistoryAsync(User, id, cancellationToken), "Riwayat RFQ berhasil diambil.");

    /// <summary>Dokumen RFQ (PDF) untuk dikirim ke vendor lewat email di luar sistem; tanpa HPS dan harga (PBJ-DEC-087).</summary>
    [HttpGet("{id:guid}/document")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement RFQ", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocument(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var document = await _service.GetDocumentAsync(User, id, cancellationToken);
            return File(document.Content, "application/pdf", document.FileName);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(404, exception.Message));
        }
    }

    [HttpPost]
    [AccessAction(ProcurementPermissions.CreateAction, "Create Procurement RFQ", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.CreateAction)]
    [ProducesResponseType(typeof(ApiResponse<RfqResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Create([FromBody] CreateRfqRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CreateAsync(User, request, cancellationToken), "Draf RFQ berhasil dibuat.", StatusCodes.Status201Created);

    [HttpPut("{id:guid}")]
    [AccessAction(ProcurementPermissions.UpdateAction, "Update Procurement RFQ", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission(Resource, ProcurementPermissions.UpdateAction)]
    [ProducesResponseType(typeof(ApiResponse<RfqResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(Guid id, [FromBody] UpdateRfqRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.UpdateAsync(User, id, request, cancellationToken), "Draf RFQ berhasil disimpan.");

    /// <summary>Kirim RFQ: nomor <c>RFQ-…</c> dialokasikan dan paket menjadi RFQ Berjalan.</summary>
    [HttpPost("{id:guid}/send")]
    [AccessAction(ProcurementPermissions.SendAction, "Send Procurement RFQ", Description = "Mengirim RFQ ke vendor yang diundang", AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission(Resource, ProcurementPermissions.SendAction)]
    [ProducesResponseType(typeof(ApiResponse<RfqResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Send(
        Guid id,
        [FromBody] RfqStatusActionRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.SendAsync(User, id, request, idempotencyKey, cancellationToken), "RFQ berhasil dikirim.");

    /// <summary>Perpanjang batas waktu sebelum lewat; berlaku untuk semua undangan dan tercatat di riwayat (PBJ-DEC-081).</summary>
    [HttpPost("{id:guid}/extend-deadline")]
    [AccessAction(ProcurementPermissions.UpdateAction, "Update Procurement RFQ", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission(Resource, ProcurementPermissions.UpdateAction)]
    [ProducesResponseType(typeof(ApiResponse<RfqResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ExtendDeadline(Guid id, [FromBody] ExtendRfqDeadlineRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.ExtendDeadlineAsync(User, id, request, cancellationToken), "Batas waktu RFQ berhasil diperpanjang.");

    /// <summary>Tutup penerimaan penawaran; paket masuk Evaluasi.</summary>
    [HttpPost("{id:guid}/close")]
    [AccessAction(ProcurementPermissions.CloseAction, "Close Procurement RFQ", Description = "Menutup penerimaan penawaran dan menyatakan RFQ gagal", AccessType = AccessTypes.Update, SortOrder = 5)]
    [AccessPermission(Resource, ProcurementPermissions.CloseAction)]
    [ProducesResponseType(typeof(ApiResponse<RfqResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> Close(
        Guid id,
        [FromBody] RfqStatusActionRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CloseAsync(User, id, request, idempotencyKey, cancellationToken), "RFQ berhasil ditutup.");

    /// <summary>Nyatakan RFQ gagal (PBJ-DEC-075); paket kembali Siap RFQ untuk RFQ ulang bernomor baru.</summary>
    [HttpPost("{id:guid}/fail")]
    [AccessAction(ProcurementPermissions.CloseAction, "Close Procurement RFQ", Description = "Menutup penerimaan penawaran dan menyatakan RFQ gagal", AccessType = AccessTypes.Update, SortOrder = 5)]
    [AccessPermission(Resource, ProcurementPermissions.CloseAction)]
    [ProducesResponseType(typeof(ApiResponse<RfqResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Fail(
        Guid id,
        [FromBody] FailRfqRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.FailAsync(User, id, request, idempotencyKey, cancellationToken), "RFQ dinyatakan gagal.");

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
        catch (ProcurementPeriodFilterException exception) { return UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message, new { code = exception.Code })); }
        catch (ProcurementSourcingValidationException exception) { return UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message, new { code = exception.Code })); }
        catch (ProcurementSourcingConflictException exception) { return Conflict(ApiResponse<object>.Fail(409, exception.Message, new { code = exception.Code })); }
    }
}

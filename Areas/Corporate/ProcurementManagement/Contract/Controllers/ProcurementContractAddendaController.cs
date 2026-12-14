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
/// Addendum kontrak (PBJ-KP-API 1.0 §Procurement Contract Addendum; BE-PBJ-KP-010): metadata saringan, daftar menu 7 Perubahan
/// Kontrak, buat draf dari kontrak <c>ACTIVE</c>, detail (perbandingan sekarang vs usulan dan pratinjau komitmen), ubah draf,
/// ajukan ke <c>Wfl</c> <c>PBJ-KTR-ADD</c>, tarik, linimasa persetujuan, sinkron ulang, riwayat.
/// </summary>
/// <remarks>
/// Transaksi ber-lifecycle, bukan master data: tidak ada <c>GET /options</c>, <c>PATCH /{id}/status</c>, atau
/// <c>DELETE /{id}</c>; perpindahan status lewat <c>POST /{id}/&lt;aksi&gt;</c>. Addendum dengan kontrak di luar cakupan unit pengguna
/// dijawab 404. Controller hanya meneruskan ke <see cref="ProcurementContractAddendumService"/> dan
/// <see cref="ProcurementApprovalTimelineService"/> (QBE-SVC-001).
/// </remarks>
[ApiController]
[Authorize]
[Route("api/v1/corporate/procurement-management/procurement-contract-addenda")]
[AccessController(ProcurementPermissions.ContractModuleCode, ProcurementPermissions.ContractModuleName, "Procurement Contract Addendum",
    AreaName = ProcurementPermissions.AreaName, ControllerName = ProcurementPermissions.ContractAddendumResource,
    Description = "Addendum nilai, waktu, atau lingkup kontrak berjalan", SortOrder = 2)]
[Tags("Corporate / Procurement Management / Contract / Procurement Contract Addendum")]
public sealed class ProcurementContractAddendaController : ControllerBase
{
    private const string Resource = ProcurementPermissions.ContractAddendumResource;
    private const string SubmitDescription = "Mengajukan, menarik, dan menyinkronkan persetujuan addendum";
    private readonly ProcurementContractAddendumService _service;
    private readonly ProcurementApprovalTimelineService _approvalTimeline;

    public ProcurementContractAddendaController(
        ProcurementContractAddendumService service,
        ProcurementApprovalTimelineService approvalTimeline)
    {
        _service = service;
        _approvalTimeline = approvalTimeline;
    }

    [HttpGet("filters/metadata")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract Addendum", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<AddendumFilterMetadataResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetFilterMetadata() =>
        ExecuteAsync(() => _service.GetFilterMetadataAsync(), "Metadata filter addendum berhasil diambil.");

    /// <summary>Perubahan Kontrak (menu 7); <c>contractId</c> untuk tab Addendum detail kontrak. Nilai null tanpa izin harga.</summary>
    [HttpGet]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract Addendum", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AddendumListItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Get([FromQuery] AddendumQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetPagedAsync(User, request, cancellationToken), "Daftar addendum berhasil diambil.");

    /// <summary>Detail: perbandingan barang, tanggal akhir, tahap, termin, nilai sekarang vs usulan, dan pratinjau komitmen per unit.</summary>
    [HttpGet("{id:guid}")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract Addendum", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<AddendumResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetByIdAsync(User, id, cancellationToken), "Detail addendum berhasil diambil.");

    [HttpGet("{id:guid}/history")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract Addendum", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<List<DocumentHistoryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetHistory(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetHistoryAsync(User, id, cancellationToken), "Riwayat addendum berhasil diambil.");

    /// <summary>Langkah dan keputusan persetujuan <c>Wfl</c> addendum; <c>data</c> kosong bila belum pernah diajukan.</summary>
    [HttpGet("{id:guid}/approval")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract Addendum", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<ProcurementApprovalTimelineResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetApproval(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _approvalTimeline.GetAsync(User, ProcurementDocumentTypes.ContractAddendum, id, cancellationToken),
            "Persetujuan addendum berhasil diambil.");

    /// <summary>
    /// Buat addendum draf dari kontrak <c>ACTIVE</c>. Barang, tahap, dan termin yang tidak diisi disalin dari kontrak. Termin,
    /// harga satuan, dan nilai tahap jasa butuh <c>ProcurementContract : ReadPrice</c> (403).
    /// </summary>
    [HttpPost]
    [AccessAction(ProcurementPermissions.CreateAction, "Create Procurement Contract Addendum", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.CreateAction)]
    [ProducesResponseType(typeof(ApiResponse<AddendumResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Create([FromBody] CreateAddendumRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CreateAsync(User, request, cancellationToken), "Draf addendum berhasil dibuat.", StatusCodes.Status201Created);

    [HttpPut("{id:guid}")]
    [AccessAction(ProcurementPermissions.UpdateAction, "Update Procurement Contract Addendum", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission(Resource, ProcurementPermissions.UpdateAction)]
    [ProducesResponseType(typeof(ApiResponse<AddendumResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(Guid id, [FromBody] UpdateAddendumRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.UpdateAsync(User, id, request, cancellationToken), "Draf addendum berhasil disimpan.");

    /// <summary>
    /// Ajukan ke <c>PBJ-KTR-ADD</c>. <c>isOverBudget</c> dihitung dari pratinjau komitmen; bila benar, langkah bersyarat
    /// <c>PBJ_OVER_BUDGET</c> ikut aktif. Nomor <c>ADD-…</c> saat pengajuan pertama.
    /// </summary>
    [HttpPost("{id:guid}/submit")]
    [AccessAction(ProcurementPermissions.SubmitAction, "Submit Procurement Contract Addendum", Description = SubmitDescription, AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission(Resource, ProcurementPermissions.SubmitAction)]
    [ProducesResponseType(typeof(ApiResponse<AddendumResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Submit(
        Guid id,
        [FromBody] SubmitAddendumRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.SubmitAsync(User, id, request, idempotencyKey, cancellationToken), "Addendum berhasil diajukan.");

    [HttpPost("{id:guid}/withdraw")]
    [AccessAction(ProcurementPermissions.SubmitAction, "Submit Procurement Contract Addendum", Description = SubmitDescription, AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission(Resource, ProcurementPermissions.SubmitAction)]
    [ProducesResponseType(typeof(ApiResponse<AddendumResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> Withdraw(Guid id, [FromBody] WithdrawAddendumRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.WithdrawAsync(User, id, request, cancellationToken), "Pengajuan addendum berhasil ditarik.");

    /// <summary>Sinkron ulang persetujuan yang belum diterapkan, mis. sesudah garis pagu yang hilang disusun.</summary>
    [HttpPost("{id:guid}/workflow/synchronize")]
    [AccessAction(ProcurementPermissions.SubmitAction, "Submit Procurement Contract Addendum", Description = SubmitDescription, AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission(Resource, ProcurementPermissions.SubmitAction)]
    [ProducesResponseType(typeof(ApiResponse<AddendumResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> SynchronizeWorkflow(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.SynchronizeWorkflowAsync(User, id, cancellationToken), "Status persetujuan addendum berhasil disinkronkan.");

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

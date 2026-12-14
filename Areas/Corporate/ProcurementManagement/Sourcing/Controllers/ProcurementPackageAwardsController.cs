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
/// Penetapan penyedia (BE-PBJ-PS-013; PBJ-PS-API 1.0 §Package Award; PBJ-PS-STATE 1.1 bagian 4): metadata, daftar, detail, riwayat,
/// ajukan, ajukan ulang, tarik, cabut sebelum PO, sinkron ulang <c>Wfl</c>.
/// </summary>
/// <remarks>
/// Transaksi ber-lifecycle: tidak ada <c>GET /options</c>, <c>PATCH /{id}/status</c>, atau <c>DELETE /{id}</c>; penetapan yang
/// berakhir disimpan sebagai riwayat dan penetapan baru dibuat sebagai baris baru. Penetapan paket di luar cakupan unit pengguna
/// dijawab 404. Controller hanya meneruskan ke <see cref="ProcurementAwardService"/> (QBE-SVC-001).
/// </remarks>
[ApiController]
[Authorize]
[Route("api/v1/corporate/procurement-management/procurement-package-awards")]
[AccessController(ProcurementPermissions.SourcingModuleCode, ProcurementPermissions.SourcingModuleName, "Procurement Package Award",
    AreaName = ProcurementPermissions.AreaName, ControllerName = ProcurementPermissions.PackageAwardResource,
    Description = "Penetapan penyedia paket lewat persetujuan dan komitmen pagu", SortOrder = 5)]
[Tags("Corporate / Procurement Management / Sourcing / Package Award")]
public sealed class ProcurementPackageAwardsController : ControllerBase
{
    private const string Resource = ProcurementPermissions.PackageAwardResource;
    private const string SubmitDescription = "Mengajukan, mengajukan ulang, menarik, dan menyinkronkan penetapan penyedia";
    private readonly ProcurementAwardService _service;
    private readonly ProcurementApprovalTimelineService _approvalTimeline;

    public ProcurementPackageAwardsController(ProcurementAwardService service, ProcurementApprovalTimelineService approvalTimeline)
    {
        _service = service;
        _approvalTimeline = approvalTimeline;
    }

    [HttpGet("filters/metadata")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Package Award", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<AwardFilterMetadataResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetFilterMetadata(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetFilterMetadataAsync(cancellationToken), "Metadata filter penetapan berhasil diambil.");

    [HttpGet]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Package Award", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<AwardListItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Get([FromQuery] AwardQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetPagedAsync(User, request, cancellationToken), "Daftar penetapan berhasil diambil.");

    [HttpGet("{id:guid}")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Package Award", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<AwardResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetByIdAsync(User, id, cancellationToken), "Detail penetapan berhasil diambil.");

    [HttpGet("{id:guid}/history")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Package Award", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<List<DocumentHistoryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetHistory(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetHistoryAsync(User, id, cancellationToken), "Riwayat penetapan berhasil diambil.");

    /// <summary>
    /// Langkah dan keputusan persetujuan <c>Wfl</c> penetapan (amandemen BE-PBJ-PS-013, 2 Desember 2026); <c>data</c> kosong bila
    /// belum diajukan. Langkah tambahan karena harga di atas HPS tampil di sini (<c>AT-PS-40</c>).
    /// </summary>
    [HttpGet("{id:guid}/approval")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Package Award", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<ProcurementApprovalTimelineResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetApproval(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _approvalTimeline.GetAsync(User, ProcurementDocumentTypes.PackageAward, id, cancellationToken),
            "Persetujuan penetapan berhasil diambil.");

    /// <summary>Ajukan penetapan ke <c>Wfl</c> <c>PBJ-PKT-PENETAPAN</c>.</summary>
    [HttpPost]
    [AccessAction(ProcurementPermissions.SubmitAction, "Submit Procurement Package Award", Description = SubmitDescription, AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.SubmitAction)]
    [ProducesResponseType(typeof(ApiResponse<AwardResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Submit([FromBody] SubmitAwardRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.SubmitAsync(User, request, cancellationToken), "Penetapan berhasil diajukan.", StatusCodes.Status201Created);

    [HttpPost("{id:guid}/resubmit")]
    [AccessAction(ProcurementPermissions.SubmitAction, "Submit Procurement Package Award", Description = SubmitDescription, AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.SubmitAction)]
    [ProducesResponseType(typeof(ApiResponse<AwardResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Resubmit(Guid id, [FromBody] ResubmitAwardRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.ResubmitAsync(User, id, request, cancellationToken), "Penetapan berhasil diajukan ulang.");

    [HttpPost("{id:guid}/withdraw")]
    [AccessAction(ProcurementPermissions.SubmitAction, "Submit Procurement Package Award", Description = SubmitDescription, AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.SubmitAction)]
    [ProducesResponseType(typeof(ApiResponse<AwardResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> Withdraw(Guid id, [FromBody] WithdrawAwardRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.WithdrawAsync(User, id, request, cancellationToken), "Pengajuan penetapan berhasil ditarik.");

    /// <summary>Cabut penetapan yang disetujui sebelum nomor PO dicatat; komitmen pagu dilepas (PBJ-DEC-093).</summary>
    [HttpPost("{id:guid}/revoke")]
    [AccessAction(ProcurementPermissions.RevokeAction, "Revoke Procurement Package Award", Description = "Mencabut penetapan yang disetujui sebelum nomor PO dicatat", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission(Resource, ProcurementPermissions.RevokeAction)]
    [ProducesResponseType(typeof(ApiResponse<AwardResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Revoke(Guid id, [FromBody] RevokeAwardRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.RevokeAsync(User, id, request, cancellationToken), "Penetapan berhasil dicabut.");

    /// <summary>Sinkron ulang hasil <c>Wfl</c>, mis. setelah garis pagu yang kurang dibuat (PBJ-DEC-094).</summary>
    [HttpPost("{id:guid}/workflow/synchronize")]
    [AccessAction(ProcurementPermissions.SubmitAction, "Submit Procurement Package Award", Description = SubmitDescription, AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.SubmitAction)]
    [ProducesResponseType(typeof(ApiResponse<AwardResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> SynchronizeWorkflow(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.SynchronizeWorkflowAsync(User, id, cancellationToken), "Status persetujuan penetapan berhasil disinkronkan.");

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

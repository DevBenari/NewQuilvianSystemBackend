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
/// Evaluasi teknis oleh evaluator yang ditunjuk per paket (BE-PBJ-PS-011; PBJ-PS-API 1.0 §Technical Evaluation): daftar paket
/// yang menugaskan saya, data teknis tanpa harga, isi penilaian per baris × kriteria.
/// </summary>
/// <remarks>
/// Sub-permukaan per audiens (evaluator), bukan master data: tidak ada <c>GET /options</c>, <c>PATCH /{id}/status</c>, atau
/// <c>DELETE</c>. Cakupan ditentukan penugasan, bukan unit: paket yang tidak menugaskan pengguna dijawab 404. Tidak satu pun
/// respons memuat harga (PBJ-AC-029). Controller hanya meneruskan ke <see cref="ProcurementTechnicalEvaluationService"/>
/// (QBE-SVC-001).
/// </remarks>
[ApiController]
[Authorize]
[Route("api/v1/corporate/procurement-management/technical-evaluations")]
[AccessController(ProcurementPermissions.SourcingModuleCode, ProcurementPermissions.SourcingModuleName, "Technical Evaluation",
    AreaName = ProcurementPermissions.AreaName, ControllerName = ProcurementPermissions.TechnicalEvaluationResource,
    Description = "Evaluasi teknis penawaran tanpa harga oleh evaluator yang ditunjuk", SortOrder = 4)]
[Tags("Corporate / Procurement Management / Sourcing / Technical Evaluation")]
public sealed class TechnicalEvaluationsController : ControllerBase
{
    private const string Resource = ProcurementPermissions.TechnicalEvaluationResource;
    private readonly ProcurementTechnicalEvaluationService _service;

    public TechnicalEvaluationsController(ProcurementTechnicalEvaluationService service) => _service = service;

    /// <summary>Paket yang menugaskan pengguna login sebagai evaluator, beserta kemajuan penilaiannya.</summary>
    [HttpGet]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Technical Evaluation", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<EvaluationPackageListItem>>), StatusCodes.Status200OK)]
    public Task<IActionResult> Get([FromQuery] TechnicalEvaluationQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetAssignedAsync(User, request, cancellationToken), "Daftar paket evaluasi berhasil diambil.");

    /// <summary>Barang, spesifikasi, kriteria, dan penawaran tanpa harga.</summary>
    [HttpGet("{packageId:guid}")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Technical Evaluation", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<EvaluationPackageResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetById(Guid packageId, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetPackageAsync(User, packageId, cancellationToken), "Data evaluasi paket berhasil diambil.");

    /// <summary>Isi penilaian Lulus/Tidak lulus per baris × kriteria; Tidak lulus wajib beralasan.</summary>
    [HttpPut("{packageId:guid}/quotations/{quotationId:guid}")]
    [AccessAction(ProcurementPermissions.EvaluateAction, "Evaluate Technical Evaluation", Description = "Mengisi hasil evaluasi teknis penawaran pada paket yang ditugaskan", AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.EvaluateAction)]
    [ProducesResponseType(typeof(ApiResponse<EvaluationPackageResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Submit(
        Guid packageId, Guid quotationId, [FromBody] SubmitEvaluationResultRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.SubmitAsync(User, packageId, quotationId, request, cancellationToken), "Penilaian teknis berhasil disimpan.");

    private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> command, string message)
    {
        try
        {
            return Ok(ApiResponse<T>.Ok(await command(), message));
        }
        catch (KeyNotFoundException exception) { return NotFound(ApiResponse<object>.Fail(404, exception.Message)); }
        catch (ProcurementSourcingBadRequestException exception) { return BadRequest(ApiResponse<object>.Fail(400, exception.Message)); }
        catch (ProcurementSourcingForbiddenException exception)
        {
            return StatusCode(StatusCodes.Status403Forbidden, exception.Code == null
                ? ApiResponse<object>.Fail(403, exception.Message)
                : ApiResponse<object>.Fail(403, exception.Message, new { code = exception.Code }));
        }
        catch (ProcurementSourcingValidationException exception) { return UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message, new { code = exception.Code })); }
        catch (ProcurementSourcingConflictException exception) { return Conflict(ApiResponse<object>.Fail(409, exception.Message, new { code = exception.Code })); }
    }
}

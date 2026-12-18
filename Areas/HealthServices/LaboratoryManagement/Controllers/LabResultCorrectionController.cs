using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Controllers
{
    // BE-LAB-126 — LAB-API-v1 r55 bagian 50.2 (enam dari delapan endpoint; approve/reject menyusul BE-LAB-127),
    // LAB-PERM-v1 rev 23 bagian 25. Pengajuan koreksi ganti nilai sesudah rilis (S6-1).
    // 403 = kode klinis / bukan pengaju (VAL-211, VAL-216); 409 = keadaan (membawa code); 422 = isian;
    // 503 = data kewenangan klinis tidak terbaca.
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/laboratory-management/lab-result-corrections")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_LABORATORY_MANAGEMENT",
        moduleName: "Health Service Laboratory Management",
        displayName: "Lab Result Correction",
        AreaName = "HealthServices",
        ControllerName = ResourceName,
        Description = "Pengajuan dan keputusan koreksi hasil laboratorium sesudah rilis",
        SortOrder = 33
    )]
    [Tags("Health Services / Laboratory Management / Lab Result Correction")]
    public class LabResultCorrectionController : ControllerBase
    {
        private const string ResourceName = "LabResultCorrection";

        private readonly LabResultCorrectionService _service;
        private readonly AccessPermissionService _permissions;

        public LabResultCorrectionController(
            LabResultCorrectionService service,
            AccessPermissionService permissions)
        {
            _service = service;
            _permissions = permissions;
        }

        [HttpGet("filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<LabResultCorrectionFilterMetadataResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [AccessAction("Read", "Read Lab Result Correction", Description = "Melihat pilihan penyaring dan alasan koreksi hasil", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(ResourceName, "Read")]
        public async Task<IActionResult> GetFilterMetadata(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetFilterMetadataAsync(cancellationToken);

            return Ok(ApiResponse<LabResultCorrectionFilterMetadataResponse>.Ok(
                result, "Metadata koreksi hasil berhasil diambil."));
        }

        // Daftar Koreksi Menunggu; bawaan Submitted, paling lama diajukan di atas. Tanpa nilai hasil.
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<LabResultCorrectionListItemResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Read", "Read Lab Result Correction", Description = "Melihat daftar pengajuan koreksi hasil", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(ResourceName, "Read")]
        public Task<IActionResult> GetPaged(
            [FromQuery] LabResultCorrectionPagedQuery query,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.ReadQueueAsync(query, cancellationToken),
                "Daftar koreksi hasil berhasil diambil.");

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LabResultCorrectionDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Lab Result Correction", Description = "Melihat rincian pengajuan koreksi hasil", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(ResourceName, "Read")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var access = await ReadAccessAsync();

            return await ExecuteAsync(
                () => _service.ReadDetailAsync(id, access, cancellationToken),
                "Rincian koreksi hasil berhasil diambil.");
        }

        // Izin LabExamination : Read (r55 50.2) — riwayat versi terbaca dari layar hasil.
        [HttpGet("by-order/{labOrderId:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LabOrderResultCorrectionsResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Lab Result Correction", Description = "Melihat versi dan pengajuan koreksi hasil satu pesanan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabExamination", "Read")]
        public Task<IActionResult> GetByOrder(
            Guid labOrderId,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.ReadByOrderAsync(labOrderId, cancellationToken),
                "Riwayat koreksi hasil pesanan berhasil diambil.");

        // Pengaju = akun login; disiplin diturunkan dari sasaran.
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<LabResultCorrectionDetailResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Submit", "Submit Lab Result Correction", Description = "Mengajukan dan menarik koreksi hasil sesudah rilis", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission(ResourceName, "Submit")]
        public async Task<IActionResult> Submit(
            [FromBody] SubmitLabResultCorrectionRequest request,
            CancellationToken cancellationToken = default)
        {
            var access = await ReadAccessAsync();

            return await ExecuteAsync(
                () => _service.SubmitAsync(request, access, cancellationToken),
                "Koreksi hasil berhasil diajukan.",
                StatusCodes.Status201Created);
        }

        [HttpPost("{id:guid}/withdraw")]
        [ProducesResponseType(typeof(ApiResponse<LabResultCorrectionDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Submit", "Submit Lab Result Correction", Description = "Mengajukan dan menarik koreksi hasil sesudah rilis", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission(ResourceName, "Submit")]
        public async Task<IActionResult> Withdraw(
            Guid id,
            [FromBody] WithdrawLabResultCorrectionRequest request,
            CancellationToken cancellationToken = default)
        {
            var access = await ReadAccessAsync();

            return await ExecuteAsync(
                () => _service.WithdrawAsync(id, request, access, cancellationToken),
                "Pengajuan koreksi hasil berhasil ditarik.");
        }

        private async Task<LabResultCorrectionAccess> ReadAccessAsync() =>
            new(
                await _permissions.HasAccessAsync(User, ResourceName, "Submit"),
                await _permissions.HasAccessAsync(User, ResourceName, "Approve"));

        private async Task<IActionResult> ExecuteAsync<T>(
            Func<Task<T>> action,
            string successMessage,
            int successStatus = StatusCodes.Status200OK)
        {
            try
            {
                var result = await action();
                var body = ApiResponse<T>.Ok(result, successMessage);

                return successStatus == StatusCodes.Status200OK
                    ? Ok(body)
                    : StatusCode(successStatus, body);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
            }
            catch (LabResultCorrectionForbiddenException exception)
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse<object>.Fail(StatusCodes.Status403Forbidden, exception.Message));
            }
            catch (LabResultCorrectionConflictException exception)
            {
                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict, exception.Message, new { code = exception.Code }));
            }
            catch (LabResultCorrectionValidationException exception)
            {
                return UnprocessableEntity(ApiResponse<object>.Fail(
                    StatusCodes.Status422UnprocessableEntity, exception.Message));
            }
            catch (LabPrivilegeReadException exception)
            {
                // Fail-closed: data kewenangan yang tidak terbaca tidak pernah dianggap izin.
                return StatusCode(
                    StatusCodes.Status503ServiceUnavailable,
                    ApiResponse<object>.Fail(StatusCodes.Status503ServiceUnavailable, exception.Message));
            }
            catch (UnauthorizedAccessException exception)
            {
                return Unauthorized(ApiResponse<object>.Fail(StatusCodes.Status401Unauthorized, exception.Message));
            }
        }
    }
}

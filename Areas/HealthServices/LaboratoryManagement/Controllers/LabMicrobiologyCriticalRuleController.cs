using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Controllers
{
    /// <summary>
    /// Data induk aturan nilai kritis Mikrobiologi (<c>LAB-API-v1</c> <c>r26</c> bagian 21.6,
    /// <c>r53</c> 48.4; <c>LAB-DEC-103</c>, <c>LAB-DEC-327</c>).
    ///
    /// <b>Sejak <c>S5</c> setiap tulis adalah pengajuan.</b> <c>POST</c>, <c>PUT</c>, dan <c>DELETE</c>
    /// mengajukan tambah, ganti, dan pensiun; aturan baru menandai sesudah disetujui pemegang
    /// <c>LabCriticalBound : Approve</c> yang bukan pengusulnya. Hak tulis pengajuannya tetap dipegang
    /// wewenang klinis Mikrobiologi (<c>DR-LAB-002</c>).
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/laboratory-management/lab-microbiology-critical-rules")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_LABORATORY_MANAGEMENT",
        moduleName: "Health Service Laboratory Management",
        displayName: "Lab Microbiology Critical Rule",
        AreaName = "HealthServices",
        ControllerName = "LabMicrobiologyCriticalRule",
        Description = "Pengelolaan aturan nilai kritis Mikrobiologi",
        SortOrder = 21
    )]
    [Tags("Health Services / Laboratory Management / Lab Microbiology Critical Rule")]
    public class LabMicrobiologyCriticalRuleController : ControllerBase
    {
        private readonly LabMicrobiologyCriticalRuleService _service;

        public LabMicrobiologyCriticalRuleController(LabMicrobiologyCriticalRuleService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<LabMicrobiologyCriticalRuleResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Lab Microbiology Critical Rule", Description = "Melihat daftar aturan nilai kritis", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabMicrobiologyCriticalRule", "Read")]
        public async Task<IActionResult> GetList(
            [FromQuery] LabMicrobiologyCriticalRulePagedQuery query,
            CancellationToken cancellationToken = default)
        {
            var result = await _service.GetListAsync(query, cancellationToken);

            return Ok(ApiResponse<PagedResult<LabMicrobiologyCriticalRuleResponse>>.Ok(
                result, "Daftar aturan nilai kritis berhasil diambil."));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LabMicrobiologyCriticalRuleResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Lab Microbiology Critical Rule Detail", Description = "Melihat satu aturan", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("LabMicrobiologyCriticalRule", "Read")]
        public Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.GetByIdAsync(id, cancellationToken),
                "Aturan nilai kritis berhasil diambil.");

        // Mengajukan aturan baru (Add). Belum menandai sampai disetujui dan berlaku.
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<LabMicrobiologyCriticalRuleResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Create", "Create Lab Microbiology Critical Rule", Description = "Mengajukan aturan nilai kritis baru", AccessType = AccessTypes.Create, SortOrder = 3)]
        [AccessPermission("LabMicrobiologyCriticalRule", "Create")]
        public Task<IActionResult> Create(
            [FromBody] CreateLabMicrobiologyCriticalRuleRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.CreateAsync(request, cancellationToken),
                "Pengajuan aturan nilai kritis berhasil dibuat.",
                StatusCodes.Status201Created);

        // Mengajukan penggantian aturan yang berlaku (Replace). Aturan lama tetap menandai
        // sampai penggantinya disetujui dan berlaku.
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LabMicrobiologyCriticalRuleResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Update", "Update Lab Microbiology Critical Rule", Description = "Mengajukan penggantian aturan nilai kritis", AccessType = AccessTypes.Update, SortOrder = 4)]
        [AccessPermission("LabMicrobiologyCriticalRule", "Update")]
        public Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateLabMicrobiologyCriticalRuleRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.UpdateAsync(id, request, cancellationToken),
                "Pengajuan penggantian aturan nilai kritis berhasil dibuat.");

        // Mengajukan pensiun (Retire). Tidak menghapus apa pun; aturan tetap menandai sampai
        // pensiunnya disetujui dan berlaku.
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LabMicrobiologyCriticalRuleResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Delete", "Deactivate Lab Microbiology Critical Rule", Description = "Mengajukan pensiun aturan nilai kritis", AccessType = AccessTypes.Delete, SortOrder = 5)]
        [AccessPermission("LabMicrobiologyCriticalRule", "Delete")]
        public Task<IActionResult> Deactivate(
            Guid id,
            [FromBody] RetireLabSafetyProposalRequest? request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.RetireAsync(id, request, cancellationToken),
                "Pengajuan pensiun aturan nilai kritis berhasil dibuat.");

        // Ditolak 403 bila yang memutuskan adalah pengusulnya sendiri (VAL-33).
        [HttpPost("{id:guid}/approve")]
        [ProducesResponseType(typeof(ApiResponse<LabMicrobiologyCriticalRuleResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Approve", "Decide Lab Microbiology Critical Rule", Description = "Menyetujui pengajuan aturan nilai kritis", AccessType = AccessTypes.Update, SortOrder = 6)]
        [AccessPermission("LabCriticalBound", "Approve")]
        public Task<IActionResult> Approve(
            Guid id,
            [FromBody] DecideLabSafetyProposalRequest? request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.ApproveAsync(id, request, cancellationToken),
                "Pengajuan aturan nilai kritis disetujui.");

        [HttpPost("{id:guid}/reject")]
        [ProducesResponseType(typeof(ApiResponse<LabMicrobiologyCriticalRuleResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Approve", "Decide Lab Microbiology Critical Rule", Description = "Menolak pengajuan aturan nilai kritis", AccessType = AccessTypes.Update, SortOrder = 6)]
        [AccessPermission("LabCriticalBound", "Approve")]
        public Task<IActionResult> Reject(
            Guid id,
            [FromBody] DecideLabSafetyProposalRequest? request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.RejectAsync(id, request, cancellationToken),
                "Pengajuan aturan nilai kritis ditolak.");

        // Hanya pengusul yang boleh menarik (VAL-35).
        [HttpPost("{id:guid}/withdraw")]
        [ProducesResponseType(typeof(ApiResponse<LabMicrobiologyCriticalRuleResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Create", "Create Lab Microbiology Critical Rule", Description = "Menarik pengajuan aturan nilai kritis", AccessType = AccessTypes.Create, SortOrder = 3)]
        [AccessPermission("LabMicrobiologyCriticalRule", "Create")]
        public Task<IActionResult> Withdraw(
            Guid id,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.WithdrawAsync(id, cancellationToken),
                "Pengajuan aturan nilai kritis ditarik.");

        private async Task<IActionResult> ExecuteAsync(
            Func<Task<LabMicrobiologyCriticalRuleResponse>> action,
            string successMessage,
            int successStatus = StatusCodes.Status200OK)
        {
            try
            {
                var result = await action();
                var body = ApiResponse<LabMicrobiologyCriticalRuleResponse>.Ok(result, successMessage);

                return successStatus == StatusCodes.Status200OK ? Ok(body) : StatusCode(successStatus, body);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
            }
            catch (LabCriticalBoundForbiddenException exception)
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse<object>.Fail(StatusCodes.Status403Forbidden, exception.Message));
            }
            catch (LabCriticalBoundConflictException exception)
            {
                return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
            }
            catch (LabCriticalBoundValidationException exception)
            {
                return UnprocessableEntity(ApiResponse<object>.Fail(
                    StatusCodes.Status422UnprocessableEntity, exception.Message));
            }
            catch (ArgumentException exception)
            {
                // VAL-106 dan data induk tidak berlaku — tetap 400 seperti sebelum S5.
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, exception.Message));
            }
        }
    }
}

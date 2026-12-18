using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/corporate/human-resource/lifecycle-management/offboarding-templates")]
    [AccessController(
        moduleCode: "HUMAN_RESOURCE_LIFECYCLE_MANAGEMENT",
        moduleName: "Human Resource Lifecycle Management",
        displayName: "Master Template Offboarding",
        AreaName = "Corporate",
        ControllerName = "OffboardingTemplate",
        Description = "Pengelolaan master template daftar tugas serah terima pekerjaan offboarding",
        SortOrder = 24)]
    [Tags("Corporate / Human Resource / Lifecycle Management / Offboarding Template")]
    public class OffboardingTemplateController : ControllerBase
    {
        private readonly IOffboardingTemplateService _service;

        public OffboardingTemplateController(IOffboardingTemplateService service)
        {
            _service = service ?? throw new ArgumentNullException(nameof(service));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<OffboardingTemplateListResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Melihat Template Offboarding", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("OffboardingTemplate", "Read")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] string? separationType,
            [FromQuery] bool? isActive,
            [FromQuery] string? search,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 25,
            CancellationToken cancellationToken = default)
        {
            var result = await _service.GetPagedAsync(separationType, isActive, search, pageNumber, pageSize, cancellationToken);
            return Ok(ApiResponse<PagedResult<OffboardingTemplateListResponse>>.Ok(result, "Daftar template offboarding berhasil diambil."));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<OffboardingTemplateDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Melihat Detail Template Offboarding", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("OffboardingTemplate", "Read")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            if (result == null)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Template offboarding tidak ditemukan."));
            }

            return Ok(ApiResponse<OffboardingTemplateDetailResponse>.Ok(result, "Detail template offboarding berhasil diambil."));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<OffboardingTemplateDetailResponse>), StatusCodes.Status201Created)]
        [AccessAction("Create", "Membuat Template Offboarding", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("OffboardingTemplate", "Create")]
        public async Task<IActionResult> Create(
            [FromBody] CreateOffboardingTemplateRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var actorUserId)) return UnauthorizedResponse();
            try
            {
                var result = await _service.CreateAsync(request, actorUserId, cancellationToken);
                return StatusCode(StatusCodes.Status201Created, ApiResponse<OffboardingTemplateDetailResponse>.Ok(result, "Template offboarding berhasil dibuat."));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, ex.Message));
            }
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<OffboardingTemplateDetailResponse>), StatusCodes.Status200OK)]
        [AccessAction("Update", "Mengubah Template Offboarding", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("OffboardingTemplate", "Update")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateOffboardingTemplateRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var actorUserId)) return UnauthorizedResponse();
            try
            {
                var result = await _service.UpdateAsync(id, request, actorUserId, cancellationToken);
                return Ok(ApiResponse<OffboardingTemplateDetailResponse>.Ok(result, "Template offboarding berhasil diperbarui."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, ex.Message));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, ex.Message));
            }
        }

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<OffboardingTemplateDetailResponse>), StatusCodes.Status200OK)]
        [AccessAction("Update", "Mengubah Status Template Offboarding", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("OffboardingTemplate", "Update")]
        public async Task<IActionResult> ToggleStatus(
            Guid id,
            [FromBody] ToggleOffboardingTemplateStatusRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var actorUserId)) return UnauthorizedResponse();
            try
            {
                var result = await _service.ToggleStatusAsync(id, request.IsActive, actorUserId, cancellationToken);
                return Ok(ApiResponse<OffboardingTemplateDetailResponse>.Ok(result, request.IsActive ? "Template offboarding diaktifkan." : "Template offboarding dinonaktifkan."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, ex.Message));
            }
        }

        [HttpPost("{id:guid}/tasks")]
        [ProducesResponseType(typeof(ApiResponse<OffboardingTemplateTaskResponse>), StatusCodes.Status201Created)]
        [AccessAction("Update", "Menambah Tugas Template Offboarding", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("OffboardingTemplate", "Update")]
        public async Task<IActionResult> AddTask(
            Guid id,
            [FromBody] OffboardingTemplateTaskRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var actorUserId)) return UnauthorizedResponse();
            try
            {
                var result = await _service.AddTaskAsync(id, request, actorUserId, cancellationToken);
                return StatusCode(StatusCodes.Status201Created, ApiResponse<OffboardingTemplateTaskResponse>.Ok(result, "Tugas template offboarding berhasil ditambahkan."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, ex.Message));
            }
        }

        [HttpPut("{id:guid}/tasks/{taskId:guid}")]
        [ProducesResponseType(typeof(ApiResponse<OffboardingTemplateTaskResponse>), StatusCodes.Status200OK)]
        [AccessAction("Update", "Mengubah Tugas Template Offboarding", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("OffboardingTemplate", "Update")]
        public async Task<IActionResult> UpdateTask(
            Guid id,
            Guid taskId,
            [FromBody] OffboardingTemplateTaskRequest request,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var actorUserId)) return UnauthorizedResponse();
            try
            {
                var result = await _service.UpdateTaskAsync(id, taskId, request, actorUserId, cancellationToken);
                return Ok(ApiResponse<OffboardingTemplateTaskResponse>.Ok(result, "Tugas template offboarding berhasil diperbarui."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, ex.Message));
            }
        }

        [HttpDelete("{id:guid}/tasks/{taskId:guid}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [AccessAction("Update", "Menghapus Tugas Template Offboarding", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("OffboardingTemplate", "Update")]
        public async Task<IActionResult> DeleteTask(
            Guid id,
            Guid taskId,
            CancellationToken cancellationToken)
        {
            if (!TryGetUserId(out var actorUserId)) return UnauthorizedResponse();
            try
            {
                await _service.DeleteTaskAsync(id, taskId, actorUserId, cancellationToken);
                return Ok(ApiResponse<object>.Ok(new { id = taskId }, "Tugas template offboarding berhasil dihapus."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, ex.Message));
            }
        }

        private bool TryGetUserId(out Guid userId)
        {
            var raw = User.FindFirstValue("user_id") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(raw, out userId) && userId != Guid.Empty;
        }

        private IActionResult UnauthorizedResponse() =>
            Unauthorized(ApiResponse<object>.Fail(StatusCodes.Status401Unauthorized, "Identitas pengguna tidak valid."));
    }
}

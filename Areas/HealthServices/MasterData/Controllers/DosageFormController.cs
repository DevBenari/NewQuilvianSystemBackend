using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Controllers
{
    /// <summary>
    /// Master bentuk sediaan. Sebelum tabel MstDosageForm dimigrasi, setiap endpoint menjawab 503
    /// (BLOCKED_SCHEMA), bukan galat basis data mentah.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/master-data/dosage-forms")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_MASTER_DATA",
        moduleName: "Health Service Master Data",
        displayName: "Dosage Form",
        AreaName = "HealthServices",
        ControllerName = "DosageForm",
        Description = "Mengelola master bentuk sediaan",
        SortOrder = 102
    )]
    [Tags("Health Services / Master Data / Dosage Form")]
    public class DosageFormController : ControllerBase
    {
        private const string LogCategory = "HealthServices.MasterData.Pharmacy";

        private readonly DosageFormService _service;
        private readonly LoggerService _loggerService;

        public DosageFormController(DosageFormService service, LoggerService loggerService)
        {
            _service = service;
            _loggerService = loggerService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<DosageFormResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Dosage Form", Description = "Melihat daftar bentuk sediaan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("DosageForm", "Read")]
        public Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] bool? isActive,
            [FromQuery] int page = 1,
            [FromQuery] int pageNumber = 0,
            [FromQuery] int pageSize = 25,
            CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.GetPagedAsync(
                    search, isActive, pageNumber > 0 ? pageNumber : page, pageSize, cancellationToken);
                return Ok(ApiResponse<PagedResult<DosageFormResponse>>.Ok(result, "Daftar bentuk sediaan berhasil diambil."));
            });

        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<List<DosageFormOptionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Dosage Form", Description = "Melihat pilihan bentuk sediaan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("DosageForm", "Read")]
        public Task<IActionResult> GetOptions(CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.GetOptionsAsync(cancellationToken);
                return Ok(ApiResponse<List<DosageFormOptionResponse>>.Ok(result, "Pilihan bentuk sediaan berhasil diambil."));
            });

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<DosageFormResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Dosage Form", Description = "Melihat detail bentuk sediaan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("DosageForm", "Read")]
        public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var entity = await _service.GetByIdAsync(id, cancellationToken);
                if (entity == null)
                    return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Bentuk sediaan tidak ditemukan."));

                return Ok(ApiResponse<DosageFormResponse>.Ok(DosageFormService.ToResponse(entity), "Detail bentuk sediaan berhasil diambil."));
            });

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<DosageFormResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Create", "Create Dosage Form", Description = "Menambah bentuk sediaan", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("DosageForm", "Create")]
        public Task<IActionResult> Create([FromBody] CreateDosageFormRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.CreateAsync(request, GetCurrentUserId(), cancellationToken);
                if (result.Status != DosageFormStatus.Success)
                    return MapFailure(result);

                await AuditAsync("Create", result.Entity!.Id, result.Entity.DosageFormCode);
                return Ok(ApiResponse<DosageFormResponse>.Ok(DosageFormService.ToResponse(result.Entity), result.Message));
            });

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<DosageFormResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Dosage Form", Description = "Mengubah bentuk sediaan", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("DosageForm", "Update")]
        public Task<IActionResult> Update(Guid id, [FromBody] UpdateDosageFormRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateAsync(id, request, GetCurrentUserId(), cancellationToken);
                if (result.Status != DosageFormStatus.Success)
                    return MapFailure(result);

                await AuditAsync("Update", id, result.Entity!.DosageFormCode);
                return Ok(ApiResponse<DosageFormResponse>.Ok(DosageFormService.ToResponse(result.Entity), result.Message));
            });

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<DosageFormResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update Dosage Form Status", Description = "Mengubah status aktif bentuk sediaan", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("DosageForm", "Update")]
        public Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateDosageFormStatusRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateStatusAsync(id, request.IsActive, GetCurrentUserId(), cancellationToken);
                if (result.Status != DosageFormStatus.Success)
                    return MapFailure(result);

                await AuditAsync("UpdateStatus", id, result.Entity!.DosageFormCode, request.IsActive);
                return Ok(ApiResponse<DosageFormResponse>.Ok(DosageFormService.ToResponse(result.Entity), result.Message));
            });

        /// <summary>Tabel belum dimigrasi → 503 BLOCKED_SCHEMA, bukan 500.</summary>
        private async Task<IActionResult> Guarded(Func<Task<IActionResult>> action)
        {
            try
            {
                return await action();
            }
            catch (Exception ex) when (MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return MasterDataSchemaGuard.Unavailable(this, "MstDosageForm");
            }
        }

        private Task AuditAsync(string action, Guid entityId, string code, bool? isActive = null)
            => _loggerService.InfoAsync(
                LogCategory,
                $"DosageForm.{action}",
                $"{action} master bentuk sediaan.",
                new { EntityId = entityId, Code = code, IsActive = isActive, Controller = "DosageForm", Action = action });

        private IActionResult MapFailure(DosageFormResult result)
            => result.Status switch
            {
                DosageFormStatus.NotFound => NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message)),
                DosageFormStatus.DuplicateCode => Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, result.Message)),
                _ => BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.Message))
            };

        private Guid GetCurrentUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}

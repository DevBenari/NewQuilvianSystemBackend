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
    /// Master generik. Sebelum tabel MstGeneric dimigrasi, setiap endpoint menjawab 503
    /// (BLOCKED_SCHEMA), bukan galat basis data mentah.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/master-data/generics")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_MASTER_DATA",
        moduleName: "Health Service Master Data",
        displayName: "Generic",
        AreaName = "HealthServices",
        ControllerName = "Generic",
        Description = "Mengelola master generik",
        SortOrder = 100
    )]
    [Tags("Health Services / Master Data / Generic")]
    public class GenericController : ControllerBase
    {
        private const string LogCategory = "HealthServices.MasterData.Pharmacy";

        private readonly GenericService _service;
        private readonly LoggerService _loggerService;

        public GenericController(GenericService service, LoggerService loggerService)
        {
            _service = service;
            _loggerService = loggerService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<GenericResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Generic", Description = "Melihat daftar generik", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("Generic", "Read")]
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
                return Ok(ApiResponse<PagedResult<GenericResponse>>.Ok(result, "Daftar generik berhasil diambil."));
            });

        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<List<GenericOptionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Generic", Description = "Melihat pilihan generik", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("Generic", "Read")]
        public Task<IActionResult> GetOptions(CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.GetOptionsAsync(cancellationToken);
                return Ok(ApiResponse<List<GenericOptionResponse>>.Ok(result, "Pilihan generik berhasil diambil."));
            });

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<GenericResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Generic", Description = "Melihat detail generik", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("Generic", "Read")]
        public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var entity = await _service.GetByIdAsync(id, cancellationToken);
                if (entity == null)
                    return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Generik tidak ditemukan."));

                return Ok(ApiResponse<GenericResponse>.Ok(GenericService.ToResponse(entity), "Detail generik berhasil diambil."));
            });

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<GenericResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Create", "Create Generic", Description = "Menambah generik", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("Generic", "Create")]
        public Task<IActionResult> Create([FromBody] CreateGenericRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.CreateAsync(request, GetCurrentUserId(), cancellationToken);
                if (result.Status != GenericStatus.Success)
                    return MapFailure(result);

                await AuditAsync("Create", result.Entity!.Id, result.Entity.GenericCode);
                return Ok(ApiResponse<GenericResponse>.Ok(GenericService.ToResponse(result.Entity), result.Message));
            });

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<GenericResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Generic", Description = "Mengubah generik", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("Generic", "Update")]
        public Task<IActionResult> Update(Guid id, [FromBody] UpdateGenericRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateAsync(id, request, GetCurrentUserId(), cancellationToken);
                if (result.Status != GenericStatus.Success)
                    return MapFailure(result);

                await AuditAsync("Update", id, result.Entity!.GenericCode);
                return Ok(ApiResponse<GenericResponse>.Ok(GenericService.ToResponse(result.Entity), result.Message));
            });

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<GenericResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update Generic Status", Description = "Mengubah status aktif generik", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("Generic", "Update")]
        public Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateGenericStatusRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateStatusAsync(id, request.IsActive, GetCurrentUserId(), cancellationToken);
                if (result.Status != GenericStatus.Success)
                    return MapFailure(result);

                await AuditAsync("UpdateStatus", id, result.Entity!.GenericCode, request.IsActive);
                return Ok(ApiResponse<GenericResponse>.Ok(GenericService.ToResponse(result.Entity), result.Message));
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
                return MasterDataSchemaGuard.Unavailable(this, "MstGeneric");
            }
        }

        private Task AuditAsync(string action, Guid entityId, string code, bool? isActive = null)
            => _loggerService.InfoAsync(
                LogCategory,
                $"Generic.{action}",
                $"{action} master generik.",
                new { EntityId = entityId, Code = code, IsActive = isActive, Controller = "Generic", Action = action });

        private IActionResult MapFailure(GenericResult result)
            => result.Status switch
            {
                GenericStatus.NotFound => NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message)),
                GenericStatus.DuplicateCode => Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, result.Message)),
                _ => BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.Message))
            };

        private Guid GetCurrentUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}

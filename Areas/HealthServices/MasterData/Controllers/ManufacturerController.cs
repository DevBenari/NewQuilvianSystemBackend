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
    /// Master produsen. Sebelum tabel MstManufacturer dimigrasi, setiap endpoint menjawab 503
    /// (BLOCKED_SCHEMA), bukan galat basis data mentah.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/master-data/manufacturers")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_MASTER_DATA",
        moduleName: "Health Service Master Data",
        displayName: "Manufacturer",
        AreaName = "HealthServices",
        ControllerName = "Manufacturer",
        Description = "Mengelola master produsen",
        SortOrder = 101
    )]
    [Tags("Health Services / Master Data / Manufacturer")]
    public class ManufacturerController : ControllerBase
    {
        private const string LogCategory = "HealthServices.MasterData.Pharmacy";

        private readonly ManufacturerService _service;
        private readonly LoggerService _loggerService;

        public ManufacturerController(ManufacturerService service, LoggerService loggerService)
        {
            _service = service;
            _loggerService = loggerService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<ManufacturerResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Manufacturer", Description = "Melihat daftar produsen", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("Manufacturer", "Read")]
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
                return Ok(ApiResponse<PagedResult<ManufacturerResponse>>.Ok(result, "Daftar produsen berhasil diambil."));
            });

        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<List<ManufacturerOptionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Manufacturer", Description = "Melihat pilihan produsen", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("Manufacturer", "Read")]
        public Task<IActionResult> GetOptions(CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.GetOptionsAsync(cancellationToken);
                return Ok(ApiResponse<List<ManufacturerOptionResponse>>.Ok(result, "Pilihan produsen berhasil diambil."));
            });

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<ManufacturerResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Manufacturer", Description = "Melihat detail produsen", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("Manufacturer", "Read")]
        public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var entity = await _service.GetByIdAsync(id, cancellationToken);
                if (entity == null)
                    return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Produsen tidak ditemukan."));

                return Ok(ApiResponse<ManufacturerResponse>.Ok(ManufacturerService.ToResponse(entity), "Detail produsen berhasil diambil."));
            });

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ManufacturerResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Create", "Create Manufacturer", Description = "Menambah produsen", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("Manufacturer", "Create")]
        public Task<IActionResult> Create([FromBody] CreateManufacturerRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.CreateAsync(request, GetCurrentUserId(), cancellationToken);
                if (result.Status != ManufacturerStatus.Success)
                    return MapFailure(result);

                await AuditAsync("Create", result.Entity!.Id, result.Entity.ManufacturerCode);
                return Ok(ApiResponse<ManufacturerResponse>.Ok(ManufacturerService.ToResponse(result.Entity), result.Message));
            });

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<ManufacturerResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Manufacturer", Description = "Mengubah produsen", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("Manufacturer", "Update")]
        public Task<IActionResult> Update(Guid id, [FromBody] UpdateManufacturerRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateAsync(id, request, GetCurrentUserId(), cancellationToken);
                if (result.Status != ManufacturerStatus.Success)
                    return MapFailure(result);

                await AuditAsync("Update", id, result.Entity!.ManufacturerCode);
                return Ok(ApiResponse<ManufacturerResponse>.Ok(ManufacturerService.ToResponse(result.Entity), result.Message));
            });

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<ManufacturerResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update Manufacturer Status", Description = "Mengubah status aktif produsen", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("Manufacturer", "Update")]
        public Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateManufacturerStatusRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateStatusAsync(id, request.IsActive, GetCurrentUserId(), cancellationToken);
                if (result.Status != ManufacturerStatus.Success)
                    return MapFailure(result);

                await AuditAsync("UpdateStatus", id, result.Entity!.ManufacturerCode, request.IsActive);
                return Ok(ApiResponse<ManufacturerResponse>.Ok(ManufacturerService.ToResponse(result.Entity), result.Message));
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
                return MasterDataSchemaGuard.Unavailable(this, "MstManufacturer");
            }
        }

        private Task AuditAsync(string action, Guid entityId, string code, bool? isActive = null)
            => _loggerService.InfoAsync(
                LogCategory,
                $"Manufacturer.{action}",
                $"{action} master produsen.",
                new { EntityId = entityId, Code = code, IsActive = isActive, Controller = "Manufacturer", Action = action });

        private IActionResult MapFailure(ManufacturerResult result)
            => result.Status switch
            {
                ManufacturerStatus.NotFound => NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message)),
                ManufacturerStatus.DuplicateCode => Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, result.Message)),
                _ => BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.Message))
            };

        private Guid GetCurrentUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}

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
    /// Master rute pemberian. Sebelum tabel MstMedicationRoute dimigrasi, setiap endpoint menjawab 503
    /// (BLOCKED_SCHEMA), bukan galat basis data mentah.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/master-data/medication-routes")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_MASTER_DATA",
        moduleName: "Health Service Master Data",
        displayName: "Medication Route",
        AreaName = "HealthServices",
        ControllerName = "MedicationRoute",
        Description = "Mengelola master rute pemberian",
        SortOrder = 104
    )]
    [Tags("Health Services / Master Data / Medication Route")]
    public class MedicationRouteController : ControllerBase
    {
        private const string LogCategory = "HealthServices.MasterData.Pharmacy";

        private readonly MedicationRouteService _service;
        private readonly LoggerService _loggerService;

        public MedicationRouteController(MedicationRouteService service, LoggerService loggerService)
        {
            _service = service;
            _loggerService = loggerService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<MedicationRouteResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Medication Route", Description = "Melihat daftar rute pemberian", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("MedicationRoute", "Read")]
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
                return Ok(ApiResponse<PagedResult<MedicationRouteResponse>>.Ok(result, "Daftar rute pemberian berhasil diambil."));
            });

        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<List<MedicationRouteOptionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Medication Route", Description = "Melihat pilihan rute pemberian", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("MedicationRoute", "Read")]
        public Task<IActionResult> GetOptions(CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.GetOptionsAsync(cancellationToken);
                return Ok(ApiResponse<List<MedicationRouteOptionResponse>>.Ok(result, "Pilihan rute pemberian berhasil diambil."));
            });

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<MedicationRouteResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Medication Route", Description = "Melihat detail rute pemberian", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("MedicationRoute", "Read")]
        public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var entity = await _service.GetByIdAsync(id, cancellationToken);
                if (entity == null)
                    return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Rute pemberian tidak ditemukan."));

                return Ok(ApiResponse<MedicationRouteResponse>.Ok(MedicationRouteService.ToResponse(entity), "Detail rute pemberian berhasil diambil."));
            });

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<MedicationRouteResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Create", "Create Medication Route", Description = "Menambah rute pemberian", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("MedicationRoute", "Create")]
        public Task<IActionResult> Create([FromBody] CreateMedicationRouteRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.CreateAsync(request, GetCurrentUserId(), cancellationToken);
                if (result.Status != MedicationRouteStatus.Success)
                    return MapFailure(result);

                await AuditAsync("Create", result.Entity!.Id, result.Entity.RouteCode);
                return Ok(ApiResponse<MedicationRouteResponse>.Ok(MedicationRouteService.ToResponse(result.Entity), result.Message));
            });

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<MedicationRouteResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Medication Route", Description = "Mengubah rute pemberian", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("MedicationRoute", "Update")]
        public Task<IActionResult> Update(Guid id, [FromBody] UpdateMedicationRouteRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateAsync(id, request, GetCurrentUserId(), cancellationToken);
                if (result.Status != MedicationRouteStatus.Success)
                    return MapFailure(result);

                await AuditAsync("Update", id, result.Entity!.RouteCode);
                return Ok(ApiResponse<MedicationRouteResponse>.Ok(MedicationRouteService.ToResponse(result.Entity), result.Message));
            });

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<MedicationRouteResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update Medication Route Status", Description = "Mengubah status aktif rute pemberian", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("MedicationRoute", "Update")]
        public Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateMedicationRouteStatusRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateStatusAsync(id, request.IsActive, GetCurrentUserId(), cancellationToken);
                if (result.Status != MedicationRouteStatus.Success)
                    return MapFailure(result);

                await AuditAsync("UpdateStatus", id, result.Entity!.RouteCode, request.IsActive);
                return Ok(ApiResponse<MedicationRouteResponse>.Ok(MedicationRouteService.ToResponse(result.Entity), result.Message));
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
                return MasterDataSchemaGuard.Unavailable(this, "MstMedicationRoute");
            }
        }

        private Task AuditAsync(string action, Guid entityId, string code, bool? isActive = null)
            => _loggerService.InfoAsync(
                LogCategory,
                $"MedicationRoute.{action}",
                $"{action} master rute pemberian.",
                new { EntityId = entityId, Code = code, IsActive = isActive, Controller = "MedicationRoute", Action = action });

        private IActionResult MapFailure(MedicationRouteResult result)
            => result.Status switch
            {
                MedicationRouteStatus.NotFound => NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message)),
                MedicationRouteStatus.DuplicateCode => Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, result.Message)),
                _ => BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.Message))
            };

        private Guid GetCurrentUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}

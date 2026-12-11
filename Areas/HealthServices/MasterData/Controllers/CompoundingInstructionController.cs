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
    /// Master instruksi peracikan. Sebelum tabel MstCompoundingInstruction dimigrasi, setiap endpoint menjawab 503
    /// (BLOCKED_SCHEMA), bukan galat basis data mentah.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/master-data/compounding-instructions")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_MASTER_DATA",
        moduleName: "Health Service Master Data",
        displayName: "Compounding Instruction",
        AreaName = "HealthServices",
        ControllerName = "CompoundingInstruction",
        Description = "Mengelola master instruksi peracikan",
        SortOrder = 103
    )]
    [Tags("Health Services / Master Data / Compounding Instruction")]
    public class CompoundingInstructionController : ControllerBase
    {
        private const string LogCategory = "HealthServices.MasterData.Pharmacy";

        private readonly CompoundingInstructionService _service;
        private readonly LoggerService _loggerService;

        public CompoundingInstructionController(CompoundingInstructionService service, LoggerService loggerService)
        {
            _service = service;
            _loggerService = loggerService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<CompoundingInstructionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Compounding Instruction", Description = "Melihat daftar instruksi peracikan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CompoundingInstruction", "Read")]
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
                return Ok(ApiResponse<PagedResult<CompoundingInstructionResponse>>.Ok(result, "Daftar instruksi peracikan berhasil diambil."));
            });

        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<List<CompoundingInstructionOptionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Compounding Instruction", Description = "Melihat pilihan instruksi peracikan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CompoundingInstruction", "Read")]
        public Task<IActionResult> GetOptions(CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.GetOptionsAsync(cancellationToken);
                return Ok(ApiResponse<List<CompoundingInstructionOptionResponse>>.Ok(result, "Pilihan instruksi peracikan berhasil diambil."));
            });

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<CompoundingInstructionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Compounding Instruction", Description = "Melihat detail instruksi peracikan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CompoundingInstruction", "Read")]
        public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var entity = await _service.GetByIdAsync(id, cancellationToken);
                if (entity == null)
                    return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Instruksi peracikan tidak ditemukan."));

                return Ok(ApiResponse<CompoundingInstructionResponse>.Ok(CompoundingInstructionService.ToResponse(entity), "Detail instruksi peracikan berhasil diambil."));
            });

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CompoundingInstructionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Create", "Create Compounding Instruction", Description = "Menambah instruksi peracikan", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("CompoundingInstruction", "Create")]
        public Task<IActionResult> Create([FromBody] CreateCompoundingInstructionRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.CreateAsync(request, GetCurrentUserId(), cancellationToken);
                if (result.Status != CompoundingInstructionStatus.Success)
                    return MapFailure(result);

                await AuditAsync("Create", result.Entity!.Id, result.Entity.InstructionCode);
                return Ok(ApiResponse<CompoundingInstructionResponse>.Ok(CompoundingInstructionService.ToResponse(result.Entity), result.Message));
            });

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<CompoundingInstructionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Compounding Instruction", Description = "Mengubah instruksi peracikan", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("CompoundingInstruction", "Update")]
        public Task<IActionResult> Update(Guid id, [FromBody] UpdateCompoundingInstructionRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateAsync(id, request, GetCurrentUserId(), cancellationToken);
                if (result.Status != CompoundingInstructionStatus.Success)
                    return MapFailure(result);

                await AuditAsync("Update", id, result.Entity!.InstructionCode);
                return Ok(ApiResponse<CompoundingInstructionResponse>.Ok(CompoundingInstructionService.ToResponse(result.Entity), result.Message));
            });

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<CompoundingInstructionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update Compounding Instruction Status", Description = "Mengubah status aktif instruksi peracikan", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("CompoundingInstruction", "Update")]
        public Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateCompoundingInstructionStatusRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateStatusAsync(id, request.IsActive, GetCurrentUserId(), cancellationToken);
                if (result.Status != CompoundingInstructionStatus.Success)
                    return MapFailure(result);

                await AuditAsync("UpdateStatus", id, result.Entity!.InstructionCode, request.IsActive);
                return Ok(ApiResponse<CompoundingInstructionResponse>.Ok(CompoundingInstructionService.ToResponse(result.Entity), result.Message));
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
                return MasterDataSchemaGuard.Unavailable(this, "MstCompoundingInstruction");
            }
        }

        private Task AuditAsync(string action, Guid entityId, string code, bool? isActive = null)
            => _loggerService.InfoAsync(
                LogCategory,
                $"CompoundingInstruction.{action}",
                $"{action} master instruksi peracikan.",
                new { EntityId = entityId, Code = code, IsActive = isActive, Controller = "CompoundingInstruction", Action = action });

        private IActionResult MapFailure(CompoundingInstructionResult result)
            => result.Status switch
            {
                CompoundingInstructionStatus.NotFound => NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message)),
                CompoundingInstructionStatus.DuplicateCode => Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, result.Message)),
                _ => BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.Message))
            };

        private Guid GetCurrentUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}

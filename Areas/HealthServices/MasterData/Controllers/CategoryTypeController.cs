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
    /// Master tipe kategori. Sebelum tabel MstCategoryType dimigrasi, setiap endpoint menjawab 503
    /// (BLOCKED_SCHEMA), bukan galat basis data mentah.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/master-data/category-types")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_MASTER_DATA",
        moduleName: "Health Service Master Data",
        displayName: "CategoryType",
        AreaName = "HealthServices",
        ControllerName = "CategoryType",
        Description = "Mengelola master tipe kategori",
        SortOrder = 99
    )]
    [Tags("Health Services / Master Data / CategoryType")]
    public class CategoryTypeController : ControllerBase
    {
        private const string LogCategory = "HealthServices.MasterData.Pharmacy";

        private readonly CategoryTypeService _service;
        private readonly LoggerService _loggerService;

        public CategoryTypeController(CategoryTypeService service, LoggerService loggerService)
        {
            _service = service;
            _loggerService = loggerService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<CategoryTypeResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read CategoryType", Description = "Melihat daftar tipe kategori", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CategoryType", "Read")]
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
                return Ok(ApiResponse<PagedResult<CategoryTypeResponse>>.Ok(result, "Daftar tipe kategori berhasil diambil."));
            });

        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<List<CategoryTypeOptionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read CategoryType", Description = "Melihat pilihan tipe kategori", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CategoryType", "Read")]
        public Task<IActionResult> GetOptions(CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.GetOptionsAsync(cancellationToken);
                return Ok(ApiResponse<List<CategoryTypeOptionResponse>>.Ok(result, "Pilihan tipe kategori berhasil diambil."));
            });

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryTypeResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read CategoryType", Description = "Melihat detail tipe kategori", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CategoryType", "Read")]
        public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var entity = await _service.GetByIdAsync(id, cancellationToken);
                if (entity == null)
                    return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Tipe kategori tidak ditemukan."));

                return Ok(ApiResponse<CategoryTypeResponse>.Ok(CategoryTypeService.ToResponse(entity), "Detail tipe kategori berhasil diambil."));
            });

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<CategoryTypeResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Create", "Create CategoryType", Description = "Menambah tipe kategori", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("CategoryType", "Create")]
        public Task<IActionResult> Create([FromBody] CreateCategoryTypeRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.CreateAsync(request, GetCurrentUserId(), cancellationToken);
                if (result.Status != CategoryTypeStatus.Success)
                    return MapFailure(result);

                await AuditAsync("Create", result.Entity!.Id, result.Entity.CategoryTypeCode);
                return Ok(ApiResponse<CategoryTypeResponse>.Ok(CategoryTypeService.ToResponse(result.Entity), result.Message));
            });

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<CategoryTypeResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update CategoryType", Description = "Mengubah tipe kategori", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("CategoryType", "Update")]
        public Task<IActionResult> Update(Guid id, [FromBody] UpdateCategoryTypeRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateAsync(id, request, GetCurrentUserId(), cancellationToken);
                if (result.Status != CategoryTypeStatus.Success)
                    return MapFailure(result);

                await AuditAsync("Update", id, result.Entity!.CategoryTypeCode);
                return Ok(ApiResponse<CategoryTypeResponse>.Ok(CategoryTypeService.ToResponse(result.Entity), result.Message));
            });

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<CategoryTypeResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update CategoryType Status", Description = "Mengubah status aktif tipe kategori", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("CategoryType", "Update")]
        public Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateCategoryTypeStatusRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateStatusAsync(id, request.IsActive, GetCurrentUserId(), cancellationToken);
                if (result.Status != CategoryTypeStatus.Success)
                    return MapFailure(result);

                await AuditAsync("UpdateStatus", id, result.Entity!.CategoryTypeCode, request.IsActive);
                return Ok(ApiResponse<CategoryTypeResponse>.Ok(CategoryTypeService.ToResponse(result.Entity), result.Message));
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
                return MasterDataSchemaGuard.Unavailable(this, "MstCategoryType");
            }
        }

        private Task AuditAsync(string action, Guid entityId, string code, bool? isActive = null)
            => _loggerService.InfoAsync(
                LogCategory,
                $"CategoryType.{action}",
                $"{action} master tipe kategori.",
                new { EntityId = entityId, Code = code, IsActive = isActive, Controller = "CategoryType", Action = action });

        private IActionResult MapFailure(CategoryTypeResult result)
            => result.Status switch
            {
                CategoryTypeStatus.NotFound => NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message)),
                CategoryTypeStatus.DuplicateCode => Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, result.Message)),
                _ => BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.Message))
            };

        private Guid GetCurrentUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}

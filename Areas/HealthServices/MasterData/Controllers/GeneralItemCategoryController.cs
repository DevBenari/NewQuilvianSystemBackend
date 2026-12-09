using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Controllers
{
    /// <summary>
    /// Master kategori barang umum (tabel MstGeneralItemCategory, terpisah dari kategori obat).
    /// Sebelum tabel dimigrasi, setiap endpoint menjawab 503 (BLOCKED_SCHEMA).
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/master-data/general-item-categories")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_MASTER_DATA",
        moduleName: "Health Service Master Data",
        displayName: "GeneralItemCategory",
        AreaName = "HealthServices",
        ControllerName = "GeneralItemCategory",
        Description = "Mengelola master kategori barang umum",
        SortOrder = 99
    )]
    [Tags("Health Services / Master Data / GeneralItemCategory")]
    public class GeneralItemCategoryController : ControllerBase
    {
        private const string Resource = "GeneralItemCategory";
        private const string Table = "MstGeneralItemCategory";

        private readonly LogisticItemCategoryService<MstGeneralItemCategory> _service;
        private readonly LoggerService _logger;

        public GeneralItemCategoryController(LogisticItemCategoryService<MstGeneralItemCategory> service, LoggerService logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<LogisticItemCategoryResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read GeneralItemCategory", Description = "Melihat daftar kategori barang umum", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(Resource, "Read")]
        public Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] bool? isActive,
            [FromQuery] int page = 1, [FromQuery] int pageNumber = 0, [FromQuery] int pageSize = 25, CancellationToken ct = default)
            => Guarded(async () => Ok(ApiResponse<PagedResult<LogisticItemCategoryResponse>>.Ok(
                await _service.GetPagedAsync(search, isActive, pageNumber > 0 ? pageNumber : page, pageSize, ct),
                "Daftar kategori barang umum berhasil diambil.")));

        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<List<LogisticItemCategoryOptionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read GeneralItemCategory", Description = "Melihat pilihan kategori barang umum", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(Resource, "Read")]
        public Task<IActionResult> GetOptions(CancellationToken ct = default)
            => Guarded(async () => Ok(ApiResponse<List<LogisticItemCategoryOptionResponse>>.Ok(
                await _service.GetOptionsAsync(ct), "Pilihan kategori barang umum berhasil diambil.")));

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LogisticItemCategoryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read GeneralItemCategory", Description = "Melihat detail kategori barang umum", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(Resource, "Read")]
        public Task<IActionResult> GetById(Guid id, CancellationToken ct = default)
            => Guarded(async () =>
            {
                var item = await _service.GetByIdAsync(id, ct);
                return item == null
                    ? NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Kategori barang umum tidak ditemukan."))
                    : Ok(ApiResponse<LogisticItemCategoryResponse>.Ok(item, "Detail kategori barang umum berhasil diambil."));
            });

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<LogisticItemCategoryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Create", "Create GeneralItemCategory", Description = "Menambah kategori barang umum", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission(Resource, "Create")]
        public Task<IActionResult> Create([FromBody] SaveLogisticItemCategoryRequest request, CancellationToken ct = default)
            => Guarded(async () => await Respond("Create", await _service.CreateAsync(request, UserId(), ct)));

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LogisticItemCategoryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update GeneralItemCategory", Description = "Mengubah kategori barang umum", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission(Resource, "Update")]
        public Task<IActionResult> Update(Guid id, [FromBody] SaveLogisticItemCategoryRequest request, CancellationToken ct = default)
            => Guarded(async () => await Respond("Update", await _service.UpdateAsync(id, request, UserId(), ct)));

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<LogisticItemCategoryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update GeneralItemCategory Status", Description = "Mengubah status aktif kategori barang umum", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission(Resource, "Update")]
        public Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateLogisticItemStatusRequest request, CancellationToken ct = default)
            => Guarded(async () => await Respond("UpdateStatus", await _service.UpdateStatusAsync(id, request.IsActive, UserId(), ct)));

        private async Task<IActionResult> Respond(string action, LogisticItemCategoryResult result)
        {
            switch (result.Status)
            {
                case LogisticItemCategoryStatus.NotFound:
                    return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message));
                case LogisticItemCategoryStatus.DuplicateCode:
                    return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, result.Message));
                case LogisticItemCategoryStatus.Invalid:
                    return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.Message));
            }

            await _logger.InfoAsync("HealthServices.MasterData.Logistics", $"{Resource}.{action}", $"{action} master kategori barang umum.",
                new { EntityId = result.Item!.Id, Code = result.Item.CategoryCode, result.Item.IsActive, Controller = Resource, Action = action });
            return Ok(ApiResponse<LogisticItemCategoryResponse>.Ok(result.Item, result.Message));
        }

        private async Task<IActionResult> Guarded(Func<Task<IActionResult>> action)
        {
            try
            {
                return await action();
            }
            catch (Exception ex) when (MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return MasterDataSchemaGuard.Unavailable(this, Table);
            }
        }

        private Guid UserId()
            => Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
    }
}

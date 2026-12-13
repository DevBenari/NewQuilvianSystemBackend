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
    /// Master barang umum (tabel MstGeneralItem, terpisah dari obat). Sebelum tabel dimigrasi,
    /// setiap endpoint menjawab 503 (BLOCKED_SCHEMA).
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/master-data/general-items")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_MASTER_DATA",
        moduleName: "Health Service Master Data",
        displayName: "GeneralItem",
        AreaName = "HealthServices",
        ControllerName = "GeneralItem",
        Description = "Mengelola master barang umum",
        SortOrder = 99
    )]
    [Tags("Health Services / Master Data / GeneralItem")]
    public class GeneralItemController : ControllerBase
    {
        private const string Resource = "GeneralItem";
        private const string Table = "MstGeneralItem";

        private readonly LogisticItemService<MstGeneralItem> _service;
        private readonly LoggerService _logger;

        public GeneralItemController(LogisticItemService<MstGeneralItem> service, LoggerService logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<LogisticItemResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read GeneralItem", Description = "Melihat daftar barang umum", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(Resource, "Read")]
        public Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] Guid? itemCategoryId, [FromQuery] bool? isActive,
            [FromQuery] int page = 1, [FromQuery] int pageNumber = 0, [FromQuery] int pageSize = 25, CancellationToken ct = default)
            => Guarded(async () => Ok(ApiResponse<PagedResult<LogisticItemResponse>>.Ok(
                await _service.GetPagedAsync(search, itemCategoryId, isActive, pageNumber > 0 ? pageNumber : page, pageSize, ct),
                "Daftar barang umum berhasil diambil.")));

        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<LogisticItemSummaryResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read GeneralItem", Description = "Melihat ringkasan barang umum", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(Resource, "Read")]
        public Task<IActionResult> GetSummary([FromQuery] string? search, [FromQuery] Guid? itemCategoryId, CancellationToken ct = default)
            => Guarded(async () => Ok(ApiResponse<LogisticItemSummaryResponse>.Ok(
                await _service.GetSummaryAsync(search, itemCategoryId, ct), "Ringkasan barang umum berhasil diambil.")));

        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<List<LogisticItemOptionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read GeneralItem", Description = "Melihat pilihan barang umum", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(Resource, "Read")]
        public Task<IActionResult> GetOptions([FromQuery] string? search, CancellationToken ct = default)
            => Guarded(async () => Ok(ApiResponse<List<LogisticItemOptionResponse>>.Ok(
                await _service.GetOptionsAsync(search, ct), "Pilihan barang umum berhasil diambil.")));

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LogisticItemResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read GeneralItem", Description = "Melihat detail barang umum", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(Resource, "Read")]
        public Task<IActionResult> GetById(Guid id, CancellationToken ct = default)
            => Guarded(async () =>
            {
                var item = await _service.GetByIdAsync(id, ct);
                return item == null
                    ? NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Barang umum tidak ditemukan."))
                    : Ok(ApiResponse<LogisticItemResponse>.Ok(item, "Detail barang umum berhasil diambil."));
            });

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<LogisticItemResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [AccessAction("Create", "Create GeneralItem", Description = "Menambah barang umum", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission(Resource, "Create")]
        public Task<IActionResult> Create([FromBody] SaveLogisticItemRequest request, CancellationToken ct = default)
            => Guarded(async () => await Respond("Create", await _service.CreateAsync(request, UserId(), ct)));

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LogisticItemResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update GeneralItem", Description = "Mengubah barang umum", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission(Resource, "Update")]
        public Task<IActionResult> Update(Guid id, [FromBody] SaveLogisticItemRequest request, CancellationToken ct = default)
            => Guarded(async () => await Respond("Update", await _service.UpdateAsync(id, request, UserId(), ct)));

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<LogisticItemResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update GeneralItem Status", Description = "Mengubah status aktif barang umum", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission(Resource, "Update")]
        public Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateLogisticItemStatusRequest request, CancellationToken ct = default)
            => Guarded(async () => await Respond("UpdateStatus", await _service.UpdateStatusAsync(id, request.IsActive, UserId(), ct)));

        private async Task<IActionResult> Respond(string action, LogisticItemResult result)
        {
            if (result.Status == LogisticItemStatus.NotFound)
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message));
            if (result.Status != LogisticItemStatus.Success)
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.Message));

            await _logger.InfoAsync("HealthServices.MasterData.Logistics", $"{Resource}.{action}", $"{action} master barang umum.",
                new { EntityId = result.Item!.Id, Code = result.Item.ItemCode, result.Item.IsActive, Controller = Resource, Action = action });
            return Ok(ApiResponse<LogisticItemResponse>.Ok(result.Item, result.Message));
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

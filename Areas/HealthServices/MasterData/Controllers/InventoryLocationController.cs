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
    /// Lokasi Persediaan (gudang, depo, unit) dengan empat parameter analis. Routing operasional
    /// (StorageLocationType) tidak diubah di sini; diatur lewat endpoint drug-storage-locations existing.
    ///
    /// Memakai izin <c>DrugStorageLocation</c> yang sudah ada, karena datanya sama (MstDrugStorageLocation);
    /// jabatan yang sudah memegang izin lokasi tidak perlu diberi izin baru. Endpoint lama
    /// <c>drug-storage-locations</c> tetap ada untuk konsumen lain (pilihan lokasi di layar stok,
    /// Operasi, Optik) dan tidak diubah.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/master-data/inventory-locations")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_MASTER_DATA",
        moduleName: "Health Service Master Data",
        displayName: "Inventory Location",
        AreaName = "HealthServices",
        ControllerName = "InventoryLocation",
        Description = "Mengelola Lokasi Persediaan (gudang, depo, unit)",
        SortOrder = 105
    )]
    [Tags("Health Services / Master Data / Inventory Location")]
    public class InventoryLocationController : ControllerBase
    {
        private const string LogCategory = "HealthServices.MasterData.InventoryLocation";
        private const string Permission = "DrugStorageLocation";

        private readonly InventoryLocationService _service;
        private readonly LoggerService _loggerService;

        public InventoryLocationController(InventoryLocationService service, LoggerService loggerService)
        {
            _service = service;
            _loggerService = loggerService;
        }

        [HttpGet("metadata")]
        [ProducesResponseType(typeof(ApiResponse<InventoryLocationMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Inventory Location", Description = "Melihat pilihan tipe dan grup Lokasi Persediaan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(Permission, "Read")]
        public async Task<IActionResult> GetMetadata(CancellationToken cancellationToken = default)
            => Ok(ApiResponse<InventoryLocationMetadataResponse>.Ok(
                await _service.GetMetadataAsync(cancellationToken),
                "Pilihan Lokasi Persediaan berhasil diambil."));

        private const string SchemaTable = "MstDrugStorageLocation.InventoryLocationType";

        /// <summary>Kolom Tipe belum dimigrasi → 503 BLOCKED_SCHEMA, bukan 500.</summary>
        private async Task<IActionResult> Guarded(Func<Task<IActionResult>> action)
        {
            try
            {
                return await action();
            }
            catch (Exception ex) when (MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return MasterDataSchemaGuard.Unavailable(this, SchemaTable);
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<InventoryLocationResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Read", "Read Inventory Location", Description = "Melihat daftar Lokasi Persediaan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(Permission, "Read")]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] string? type,
            [FromQuery] string? group,
            [FromQuery] bool? isActive,
            [FromQuery] int page = 1,
            [FromQuery] int pageNumber = 0,
            [FromQuery] int pageSize = 25,
            CancellationToken cancellationToken = default)
            => await Guarded(async () =>
            {
                var result = await _service.GetPagedAsync(
                    search, type, group, isActive, pageNumber > 0 ? pageNumber : page, pageSize, cancellationToken);
                return Ok(ApiResponse<PagedResult<InventoryLocationResponse>>.Ok(result, "Daftar Lokasi Persediaan berhasil diambil."));
            });

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<InventoryLocationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Inventory Location", Description = "Melihat detail Lokasi Persediaan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(Permission, "Read")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
            => await Guarded(async () =>
            {
                var item = await _service.GetByIdAsync(id, cancellationToken);
                if (item == null)
                    return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Lokasi Persediaan tidak ditemukan."));

                return Ok(ApiResponse<InventoryLocationResponse>.Ok(item, "Detail Lokasi Persediaan berhasil diambil."));
            });

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<InventoryLocationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Create", "Create Inventory Location", Description = "Menambah Lokasi Persediaan", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission(Permission, "Create")]
        public async Task<IActionResult> Create([FromBody] SaveInventoryLocationRequest request, CancellationToken cancellationToken = default)
            => await Guarded(async () => await Respond(await _service.CreateAsync(request, GetCurrentUserId(), cancellationToken), "Create", cancellationToken));

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<InventoryLocationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Update", "Update Inventory Location", Description = "Mengubah Lokasi Persediaan", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission(Permission, "Update")]
        public async Task<IActionResult> Update(Guid id, [FromBody] SaveInventoryLocationRequest request, CancellationToken cancellationToken = default)
            => await Guarded(async () => await Respond(await _service.UpdateAsync(id, request, GetCurrentUserId(), cancellationToken), "Update", cancellationToken));

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<InventoryLocationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update Inventory Location Status", Description = "Mengubah status aktif Lokasi Persediaan", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission(Permission, "Update")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateInventoryLocationStatusRequest request, CancellationToken cancellationToken = default)
            => await Guarded(async () => await Respond(await _service.UpdateStatusAsync(id, request.IsActive, GetCurrentUserId(), cancellationToken), "UpdateStatus", cancellationToken));

        private async Task<IActionResult> Respond(InventoryLocationResult result, string action, CancellationToken cancellationToken)
        {
            switch (result.Status)
            {
                case InventoryLocationStatus.NotFound:
                    return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message));
                case InventoryLocationStatus.DuplicateCode:
                    return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, result.Message));
                case InventoryLocationStatus.Invalid:
                    return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.Message));
            }

            await _loggerService.InfoAsync(
                LogCategory,
                $"InventoryLocation.{action}",
                $"{action} Lokasi Persediaan.",
                new { EntityId = result.Id, result.Code, Controller = "InventoryLocation", Action = action });

            var item = await _service.GetByIdAsync(result.Id!.Value, cancellationToken);
            return Ok(ApiResponse<InventoryLocationResponse?>.Ok(item, result.Message));
        }

        private Guid GetCurrentUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}

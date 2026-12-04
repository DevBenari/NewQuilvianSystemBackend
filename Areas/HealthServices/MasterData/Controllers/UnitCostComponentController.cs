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
    /// Master komponen Unit Cost (menu "Master Unit Cost" pada Master Pelayanan Kesehatan).
    /// </summary>
    /// <remarks>
    /// Controller tipis: seluruh kueri, validasi, dan penerbitan kode ada di <see cref="UnitCostComponentService"/>
    /// (QBE-SVC-001, QBE-CODE-002). Tidak ada <c>DELETE</c>: komponen yang tidak berlaku dinonaktifkan.
    /// Sebelum tabel <c>MstUnitCostComponent</c> dimigrasi, setiap endpoint menjawab 503 <c>BLOCKED_SCHEMA</c>,
    /// bukan galat basis data mentah.
    /// </remarks>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/master-data/unit-cost-components")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_MASTER_DATA",
        moduleName: "Health Service Master Data",
        displayName: "Unit Cost Component",
        AreaName = "HealthServices",
        ControllerName = "UnitCostComponent",
        Description = "Mengelola master komponen pembentuk Unit Cost",
        SortOrder = 8
    )]
    [Tags("Health Services / Master Data / Unit Cost Component")]
    public class UnitCostComponentController : ControllerBase
    {
        private const string LogCategory = "HealthServices.MasterData";
        private const string PermissionResource = "UnitCostComponent";

        private readonly UnitCostComponentService _service;
        private readonly LoggerService _loggerService;

        public UnitCostComponentController(UnitCostComponentService service, LoggerService loggerService)
        {
            _service = service;
            _loggerService = loggerService;
        }

        /// <summary>Metadata filter, pengurutan, dan field form.</summary>
        [HttpGet("filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<UnitCostComponentFilterMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Unit Cost Component", Description = "Melihat master komponen Unit Cost", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("UnitCostComponent", "Read")]
        public IActionResult GetFilterMetadata()
            => Ok(ApiResponse<UnitCostComponentFilterMetadataResponse>.Ok(
                _service.GetFilterMetadata(),
                "Metadata filter komponen Unit Cost berhasil diambil."));

        /// <summary>Total, aktif, dan nonaktif (tidak terpengaruh filter daftar).</summary>
        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<UnitCostComponentSummaryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Read", "Read Unit Cost Component", Description = "Melihat master komponen Unit Cost", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("UnitCostComponent", "Read")]
        public Task<IActionResult> GetSummary(CancellationToken cancellationToken = default)
            => Guarded(async () => Ok(ApiResponse<UnitCostComponentSummaryResponse>.Ok(
                await _service.GetSummaryAsync(cancellationToken),
                "Ringkasan komponen Unit Cost berhasil diambil.")));

        /// <summary>Daftar berhalaman: cari kode/nama, filter status dan tanggal pembuatan, urut whitelist.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<UnitCostComponentResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Read", "Read Unit Cost Component", Description = "Melihat master komponen Unit Cost", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("UnitCostComponent", "Read")]
        public Task<IActionResult> GetAll([FromQuery] UnitCostComponentListQuery query, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.GetPagedAsync(query, cancellationToken);
                if (!result.IsValid)
                    return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.ErrorMessage!));

                return Ok(ApiResponse<PagedResult<UnitCostComponentResponse>>.Ok(
                    result.Data,
                    "Daftar komponen Unit Cost berhasil diambil."));
            });

        /// <summary>Pilihan komponen. Bawaan hanya yang aktif; komponen nonaktif tidak dapat dipilih.</summary>
        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<List<UnitCostComponentOptionResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Read", "Read Unit Cost Component", Description = "Melihat master komponen Unit Cost", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("UnitCostComponent", "Read")]
        public Task<IActionResult> GetOptions(
            [FromQuery] string? search,
            [FromQuery] bool includeInactive = false,
            [FromQuery] int limit = 100,
            CancellationToken cancellationToken = default)
            => Guarded(async () => Ok(ApiResponse<List<UnitCostComponentOptionResponse>>.Ok(
                await _service.GetOptionsAsync(search, includeInactive, limit, cancellationToken),
                "Pilihan komponen Unit Cost berhasil diambil.")));

        /// <summary>Detail komponen: informasi komponen dan audit.</summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<UnitCostComponentDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Read", "Read Unit Cost Component", Description = "Melihat master komponen Unit Cost", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("UnitCostComponent", "Read")]
        public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var detail = await _service.GetDetailAsync(id, cancellationToken);
                if (detail == null)
                    return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Komponen Unit Cost tidak ditemukan."));

                return Ok(ApiResponse<UnitCostComponentDetailResponse>.Ok(detail, "Detail komponen Unit Cost berhasil diambil."));
            });

        /// <summary>Tambah komponen. Kode diterbitkan sistem (UC-RSMMC-00001), bukan dari klien.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<UnitCostComponentDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Create", "Create Unit Cost Component", Description = "Menambah komponen Unit Cost", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("UnitCostComponent", "Create")]
        public Task<IActionResult> Create([FromBody] CreateUnitCostComponentRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.CreateAsync(request, GetCurrentUserId(), cancellationToken);
                if (result.Outcome != UnitCostComponentOutcome.Success)
                    return MapFailure(result);

                var entity = result.Entity!;
                await AuditAsync("Create", entity.Id, entity.UnitCostComponentCode, entity.IsActive);

                var response = await _service.ToDetailResponseAsync(entity, cancellationToken);
                return Ok(ApiResponse<UnitCostComponentDetailResponse>.Ok(response, result.Message));
            });

        /// <summary>Ubah nama, deskripsi, dan status. Kode, ID, dan data pembuatan tidak berubah.</summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<UnitCostComponentDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Update", "Update Unit Cost Component", Description = "Mengubah komponen Unit Cost, termasuk status aktif", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("UnitCostComponent", "Update")]
        public Task<IActionResult> Update(Guid id, [FromBody] UpdateUnitCostComponentRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateAsync(id, request, GetCurrentUserId(), cancellationToken);
                if (result.Outcome != UnitCostComponentOutcome.Success)
                    return MapFailure(result);

                var entity = result.Entity!;
                await AuditAsync("Update", entity.Id, entity.UnitCostComponentCode, entity.IsActive);

                var response = await _service.ToDetailResponseAsync(entity, cancellationToken);
                return Ok(ApiResponse<UnitCostComponentDetailResponse>.Ok(response, result.Message));
            });

        /// <summary>Aktif/nonaktif saja. Hak akses mengikuti Update.</summary>
        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<UnitCostComponentDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Update", "Update Unit Cost Component", Description = "Mengubah komponen Unit Cost, termasuk status aktif", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("UnitCostComponent", "Update")]
        public Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateUnitCostComponentStatusRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateStatusAsync(id, request.IsActive!.Value, GetCurrentUserId(), cancellationToken);
                if (result.Outcome != UnitCostComponentOutcome.Success)
                    return MapFailure(result);

                var entity = result.Entity!;
                await AuditAsync("UpdateStatus", entity.Id, entity.UnitCostComponentCode, entity.IsActive);

                var response = await _service.ToDetailResponseAsync(entity, cancellationToken);
                return Ok(ApiResponse<UnitCostComponentDetailResponse>.Ok(response, result.Message));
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
                return MasterDataSchemaGuard.Unavailable(this, UnitCostComponentService.TableName);
            }
        }

        /// <summary>Jejak audit ringkas: tanpa nama/deskripsi, cukup identitas dan status.</summary>
        private Task AuditAsync(string action, Guid entityId, string code, bool isActive)
            => _loggerService.InfoAsync(
                LogCategory,
                $"UnitCostComponent.{action}",
                $"{action} master komponen Unit Cost.",
                new
                {
                    EntityId = entityId,
                    Code = code,
                    IsActive = isActive,
                    ActorUserId = GetCurrentUserId(),
                    Controller = PermissionResource,
                    Action = action
                });

        private IActionResult MapFailure(UnitCostComponentResult result)
            => result.Outcome switch
            {
                UnitCostComponentOutcome.NotFound => NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message)),
                UnitCostComponentOutcome.DuplicateName or UnitCostComponentOutcome.Conflict
                    => Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, result.Message)),
                UnitCostComponentOutcome.Unauthenticated
                    => Unauthorized(ApiResponse<object>.Fail(StatusCodes.Status401Unauthorized, result.Message)),
                UnitCostComponentOutcome.CodeAllocationFailed
                    => StatusCode(StatusCodes.Status500InternalServerError,
                        ApiResponse<object>.Fail(StatusCodes.Status500InternalServerError, result.Message)),
                _ => BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.Message))
            };

        private Guid GetCurrentUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("user_id");
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}

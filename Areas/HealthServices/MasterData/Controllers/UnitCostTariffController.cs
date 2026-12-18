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
    /// Master Unit Cost: Tarif UC per tindakan/pelayanan beserta komponen Unit Cost-nya (menu "Master Unit Cost" pada
    /// Master Pelayanan Kesehatan).
    /// </summary>
    /// <remarks>
    /// Controller tipis: seluruh kueri, validasi, kalkulasi Tarif Unit Cost, dan penerbitan kode ada di
    /// <see cref="UnitCostTariffService"/> (QBE-SVC-001, QBE-CODE-002). <c>DELETE</c> adalah hapus-lunak parent beserta
    /// seluruh komponennya. Komponen (child) dikelola lewat Tarif UC (parent) dalam satu permintaan tambah/ubah.
    /// Sebelum tabel <c>MstUnitCostTariff</c> dan kolom baru <c>MstUnitCostComponent</c> dimigrasi, setiap endpoint
    /// menjawab 503 <c>BLOCKED_SCHEMA</c>, bukan galat basis data mentah.
    /// </remarks>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/master-data/unit-cost-tariffs")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_MASTER_DATA",
        moduleName: "Health Service Master Data",
        displayName: "Unit Cost Tariff",
        AreaName = "HealthServices",
        ControllerName = "UnitCostTariff",
        Description = "Mengelola Tarif Unit Cost per tindakan/pelayanan beserta komponen pembentuknya",
        SortOrder = 8
    )]
    [Tags("Health Services / Master Data / Unit Cost Tariff")]
    public class UnitCostTariffController : ControllerBase
    {
        private const string LogCategory = "HealthServices.MasterData";
        private const string PermissionResource = "UnitCostTariff";

        private readonly UnitCostTariffService _service;
        private readonly LoggerService _loggerService;

        public UnitCostTariffController(UnitCostTariffService service, LoggerService loggerService)
        {
            _service = service;
            _loggerService = loggerService;
        }

        /// <summary>Metadata filter, pengurutan, dan field form.</summary>
        [HttpGet("filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<UnitCostTariffFilterMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Unit Cost Tariff", Description = "Melihat Tarif Unit Cost dan komponennya", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("UnitCostTariff", "Read")]
        public IActionResult GetFilterMetadata()
            => Ok(ApiResponse<UnitCostTariffFilterMetadataResponse>.Ok(
                _service.GetFilterMetadata(),
                "Metadata filter Tarif Unit Cost berhasil diambil."));

        /// <summary>Total, aktif, dan nonaktif (tidak terpengaruh filter daftar).</summary>
        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<UnitCostTariffSummaryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Read", "Read Unit Cost Tariff", Description = "Melihat Tarif Unit Cost dan komponennya", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("UnitCostTariff", "Read")]
        public Task<IActionResult> GetSummary(CancellationToken cancellationToken = default)
            => Guarded(async () => Ok(ApiResponse<UnitCostTariffSummaryResponse>.Ok(
                await _service.GetSummaryAsync(cancellationToken),
                "Ringkasan Tarif Unit Cost berhasil diambil.")));

        /// <summary>
        /// UC-BE-01/02/05: Tarif UC yang total tersimpannya tidak sama dengan jumlah komponen aktifnya, tanpa komponen aktif, atau
        /// bernilai nol. Baca-saja; daftar kosong = tidak ada penyimpangan. Tidak memperbaiki data.
        /// </summary>
        [HttpGet("consistency")]
        [ProducesResponseType(typeof(ApiResponse<List<UnitCostTariffInconsistencyResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Read", "Read Unit Cost Tariff", Description = "Melihat Tarif Unit Cost dan komponennya", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("UnitCostTariff", "Read")]
        public Task<IActionResult> GetConsistency(CancellationToken cancellationToken = default)
            => Guarded(async () => Ok(ApiResponse<List<UnitCostTariffInconsistencyResponse>>.Ok(
                await _service.FindInconsistenciesAsync(cancellationToken),
                "Pemeriksaan konsistensi Tarif Unit Cost selesai.")));

        /// <summary>Daftar berhalaman: cari kode/tindakan, filter status dan tanggal pembuatan, urut whitelist.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<UnitCostTariffResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Read", "Read Unit Cost Tariff", Description = "Melihat Tarif Unit Cost dan komponennya", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("UnitCostTariff", "Read")]
        public Task<IActionResult> GetAll([FromQuery] UnitCostTariffListQuery query, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.GetPagedAsync(query, cancellationToken);
                if (!result.IsValid)
                    return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.ErrorMessage!));

                return Ok(ApiResponse<PagedResult<UnitCostTariffResponse>>.Ok(
                    result.Data,
                    "Daftar Tarif Unit Cost berhasil diambil."));
            });

        /// <summary>Pilihan Tarif UC. Bawaan hanya yang aktif.</summary>
        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<List<UnitCostTariffOptionResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Read", "Read Unit Cost Tariff", Description = "Melihat Tarif Unit Cost dan komponennya", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("UnitCostTariff", "Read")]
        public Task<IActionResult> GetOptions(
            [FromQuery] string? search,
            [FromQuery] bool includeInactive = false,
            [FromQuery] int limit = 100,
            CancellationToken cancellationToken = default)
            => Guarded(async () => Ok(ApiResponse<List<UnitCostTariffOptionResponse>>.Ok(
                await _service.GetOptionsAsync(search, includeInactive, limit, cancellationToken),
                "Pilihan Tarif Unit Cost berhasil diambil.")));

        /// <summary>Detail Tarif UC: informasi parent, audit, dan seluruh komponen (aktif maupun nonaktif).</summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<UnitCostTariffDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Read", "Read Unit Cost Tariff", Description = "Melihat Tarif Unit Cost dan komponennya", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("UnitCostTariff", "Read")]
        public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var detail = await _service.GetDetailAsync(id, cancellationToken);
                if (detail == null)
                    return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Tarif Unit Cost tidak ditemukan."));

                return Ok(ApiResponse<UnitCostTariffDetailResponse>.Ok(detail, "Detail Tarif Unit Cost berhasil diambil."));
            });

        /// <summary>
        /// Tambah Tarif UC beserta komponennya. Kode diterbitkan sistem (UC-RSMMC-00001); Tarif Unit Cost dihitung dari
        /// komponen aktif. Keduanya bukan dari klien.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<UnitCostTariffDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Create", "Create Unit Cost Tariff", Description = "Menambah Tarif Unit Cost beserta komponennya", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("UnitCostTariff", "Create")]
        public Task<IActionResult> Create([FromBody] CreateUnitCostTariffRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.CreateAsync(request, GetCurrentUserId(), cancellationToken);
                if (result.Outcome != UnitCostTariffOutcome.Success)
                    return MapFailure(result);

                var entity = result.Entity!;
                await AuditAsync("Create", entity.Id, entity.UnitCostTariffCode, entity.IsActive, entity.UnitCostAmount);

                var response = await _service.ToDetailResponseAsync(entity, cancellationToken);
                return Ok(ApiResponse<UnitCostTariffDetailResponse>.Ok(response, result.Message));
            });

        /// <summary>Ubah tindakan/pelayanan, status, dan komponen. Kode, ID, dan data pembuatan tidak berubah.</summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<UnitCostTariffDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Update", "Update Unit Cost Tariff", Description = "Mengubah Tarif Unit Cost, komponen, dan status aktif", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("UnitCostTariff", "Update")]
        public Task<IActionResult> Update(Guid id, [FromBody] UpdateUnitCostTariffRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateAsync(id, request, GetCurrentUserId(), cancellationToken);
                if (result.Outcome != UnitCostTariffOutcome.Success)
                    return MapFailure(result);

                var entity = result.Entity!;
                await AuditAsync("Update", entity.Id, entity.UnitCostTariffCode, entity.IsActive, entity.UnitCostAmount);

                var response = await _service.ToDetailResponseAsync(entity, cancellationToken);
                return Ok(ApiResponse<UnitCostTariffDetailResponse>.Ok(response, result.Message));
            });

        /// <summary>Aktif/nonaktif Tarif UC saja. Hak akses mengikuti Update.</summary>
        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<UnitCostTariffDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Update", "Update Unit Cost Tariff", Description = "Mengubah Tarif Unit Cost, komponen, dan status aktif", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("UnitCostTariff", "Update")]
        public Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateUnitCostTariffStatusRequest request, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.UpdateStatusAsync(
                    id, request.IsActive!.Value, GetCurrentUserId(), cancellationToken, request.ExpectedRowVersion);
                if (result.Outcome != UnitCostTariffOutcome.Success)
                    return MapFailure(result);

                var entity = result.Entity!;
                await AuditAsync("UpdateStatus", entity.Id, entity.UnitCostTariffCode, entity.IsActive, entity.UnitCostAmount);

                var response = await _service.ToDetailResponseAsync(entity, cancellationToken);
                return Ok(ApiResponse<UnitCostTariffDetailResponse>.Ok(response, result.Message));
            });

        /// <summary>
        /// Hapus Tarif UC beserta seluruh komponennya (hapus-lunak, satu transaksi). Nomor kode tidak dipakai ulang;
        /// tindakan/pelayanannya dapat dipetakan ke Tarif UC baru.
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<UnitCostTariffDeleteResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        [AccessAction("Delete", "Delete Unit Cost Tariff", Description = "Menghapus Tarif Unit Cost beserta seluruh komponennya", AccessType = AccessTypes.Delete, SortOrder = 4)]
        [AccessPermission("UnitCostTariff", "Delete")]
        public Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken = default)
            => Guarded(async () =>
            {
                var result = await _service.DeleteAsync(id, GetCurrentUserId(), cancellationToken);
                if (result.Outcome != UnitCostTariffOutcome.Success)
                    return MapFailure(result);

                var entity = result.Entity!;
                await AuditAsync("Delete", entity.Id, entity.UnitCostTariffCode, entity.IsActive, entity.UnitCostAmount);

                return Ok(ApiResponse<UnitCostTariffDeleteResponse>.Ok(
                    UnitCostTariffService.ToDeleteResponse(entity),
                    result.Message));
            });

        /// <summary>Tabel atau kolom belum dimigrasi → 503 BLOCKED_SCHEMA, bukan 500.</summary>
        private async Task<IActionResult> Guarded(Func<Task<IActionResult>> action)
        {
            try
            {
                return await action();
            }
            catch (Exception ex) when (MasterDataSchemaGuard.IsMissingSchema(ex))
            {
                return MasterDataSchemaGuard.Unavailable(this, UnitCostTariffService.TableName);
            }
        }

        /// <summary>Jejak audit ringkas: tanpa nama tindakan/komponen, cukup identitas, status, dan tarif hasil kalkulasi.</summary>
        private Task AuditAsync(string action, Guid entityId, string code, bool isActive, decimal unitCostAmount)
            => _loggerService.InfoAsync(
                LogCategory,
                $"UnitCostTariff.{action}",
                $"{action} Tarif Unit Cost.",
                new
                {
                    EntityId = entityId,
                    Code = code,
                    IsActive = isActive,
                    UnitCostAmount = unitCostAmount,
                    ActorUserId = GetCurrentUserId(),
                    Controller = PermissionResource,
                    Action = action
                });

        private IActionResult MapFailure(UnitCostTariffResult result)
            => result.Outcome switch
            {
                UnitCostTariffOutcome.NotFound => NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message)),
                UnitCostTariffOutcome.DuplicateProcedure or UnitCostTariffOutcome.DuplicateComponent or UnitCostTariffOutcome.Conflict
                    => Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, result.Message)),
                UnitCostTariffOutcome.Unauthenticated
                    => Unauthorized(ApiResponse<object>.Fail(StatusCodes.Status401Unauthorized, result.Message)),
                UnitCostTariffOutcome.CodeAllocationFailed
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

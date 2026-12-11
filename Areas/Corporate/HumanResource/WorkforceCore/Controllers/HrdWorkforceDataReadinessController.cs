using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Controllers
{
    /// <summary>
    /// Kesiapan Data Pegawai (PLANNING_KESIAPAN_DATA_PEGAWAI.md): daftar kekurangan data wajib per pegawai aktif dan pengaturan
    /// sekali isi yang belum dibuat. Murni baca; perbaikan dilakukan di layar sumber masing-masing data.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/corporate/human-resource/workforce-data-readiness")]
    [AccessController(
        moduleCode: "HUMAN_RESOURCE_WORKFORCE_CORE",
        moduleName: "Human Resource Workforce Core",
        displayName: "Kesiapan Data Pegawai",
        AreaName = "Corporate",
        ControllerName = "HrdWorkforceDataReadiness",
        Description = "Daftar data wajib pegawai yang masih kosong (akun, penempatan, atasan, TMT, kontrak, jadwal, saldo cuti, STR/SIP) dan pengaturan sekali isi",
        SortOrder = 24)]
    [Tags("Corporate / Human Resource / Workforce Core / Workforce Data Readiness")]
    public class HrdWorkforceDataReadinessController : ControllerBase
    {
        private readonly HrdWorkforceDataReadinessService _service;
        private readonly WorkforcePlacementCompletionService _placementCompletionService;

        public HrdWorkforceDataReadinessController(
            HrdWorkforceDataReadinessService service,
            WorkforcePlacementCompletionService placementCompletionService)
        {
            _service = service;
            _placementCompletionService = placementCompletionService;
        }

        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<WorkforceDataReadinessSummaryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [AccessAction(
            "Read",
            "Melihat Kesiapan Data Pegawai",
            Description = "Melihat kekurangan data wajib per pegawai dan pengaturan sekali isi",
            AccessType = AccessTypes.Read,
            SortOrder = 1)]
        [AccessPermission("HrdWorkforceDataReadiness", "Read")]
        public async Task<IActionResult> GetSummary([FromQuery] bool includePayroll, CancellationToken cancellationToken)
        {
            var result = await _service.GetSummaryAsync(includePayroll, cancellationToken: cancellationToken);
            return Ok(ApiResponse<WorkforceDataReadinessSummaryResponse>.Ok(result, "Ringkasan kesiapan data pegawai berhasil diambil."));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<WorkforceDataReadinessRowResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [AccessAction(
            "Read",
            "Melihat Kesiapan Data Pegawai",
            Description = "Melihat kekurangan data wajib per pegawai dan pengaturan sekali isi",
            AccessType = AccessTypes.Read,
            SortOrder = 1)]
        [AccessPermission("HrdWorkforceDataReadiness", "Read")]
        public async Task<IActionResult> GetList([FromQuery] WorkforceDataReadinessQuery query, CancellationToken cancellationToken)
        {
            var result = await _service.GetListAsync(query, cancellationToken: cancellationToken);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, ApiResponse<object>.Fail(result.StatusCode, result.Message ?? "Permintaan tidak valid."));
            }

            return Ok(ApiResponse<PagedResult<WorkforceDataReadinessRowResponse>>.Ok(result.Data!, "Daftar kesiapan data pegawai berhasil diambil."));
        }

        [HttpGet("{employeeId:guid}")]
        [ProducesResponseType(typeof(ApiResponse<WorkforceDataReadinessRowResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [AccessAction(
            "Read",
            "Melihat Kesiapan Data Pegawai",
            Description = "Melihat kekurangan data wajib per pegawai dan pengaturan sekali isi",
            AccessType = AccessTypes.Read,
            SortOrder = 1)]
        [AccessPermission("HrdWorkforceDataReadiness", "Read")]
        public async Task<IActionResult> GetDetail(Guid employeeId, [FromQuery] bool includePayroll, CancellationToken cancellationToken)
        {
            var result = await _service.GetDetailAsync(employeeId, includePayroll, cancellationToken: cancellationToken);
            if (!result.Success)
            {
                return StatusCode(result.StatusCode, ApiResponse<object>.Fail(result.StatusCode, result.Message ?? "Pegawai tidak ditemukan."));
            }

            return Ok(ApiResponse<WorkforceDataReadinessRowResponse>.Ok(result.Data!, "Detail kesiapan data pegawai berhasil diambil."));
        }

        [HttpGet("placement-completion/options")]
        [ProducesResponseType(typeof(ApiResponse<WorkforcePlacementCompletionOptionsResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [AccessAction(
            "Read",
            "Melihat Kesiapan Data Pegawai",
            Description = "Melihat opsi departemen, rumah sakit, unit, dan pegawai yang RS/unit penempatannya belum lengkap",
            AccessType = AccessTypes.Read,
            SortOrder = 1)]
        [AccessPermission("HrdWorkforceDataReadiness", "Read")]
        public async Task<IActionResult> GetPlacementCompletionOptions(CancellationToken cancellationToken)
        {
            var result = await _placementCompletionService.GetOptionsAsync(cancellationToken: cancellationToken);
            return Ok(ApiResponse<WorkforcePlacementCompletionOptionsResponse>.Ok(
                result,
                "Opsi pelengkapan RS & unit penempatan berhasil diambil."));
        }

        [HttpPost("placement-completion")]
        [ProducesResponseType(typeof(ApiResponse<CompleteWorkforcePlacementResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [AccessAction(
            "Update",
            "Melengkapi RS & Unit Penempatan",
            Description = "Mengisi kolom rumah sakit dan unit yang masih kosong pada penempatan utama aktif pegawai",
            AccessType = AccessTypes.Update,
            SortOrder = 2)]
        [AccessPermission("WfpOrganizationAssignment", "Update")]
        public async Task<IActionResult> CompletePlacement(
            [FromBody] CompleteWorkforcePlacementRequest request,
            CancellationToken cancellationToken)
        {
            var actorUserId = GetCurrentUserId();
            var result = await _placementCompletionService.CompleteAsync(request, actorUserId, cancellationToken: cancellationToken);
            if (!result.Success)
            {
                return StatusCode(
                    result.StatusCode,
                    ApiResponse<object>.Fail(result.StatusCode, result.Message ?? "Permintaan tidak valid."));
            }

            return Ok(ApiResponse<CompleteWorkforcePlacementResponse>.Ok(
                result.Data!,
                $"{result.Data!.UpdatedCount} pegawai dilengkapi, {result.Data.Skipped.Count} dilewati."));
        }

        private Guid GetCurrentUserId()
        {
            var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("UserId");
            return Guid.TryParse(raw, out var id) ? id : Guid.Empty;
        }
    }
}

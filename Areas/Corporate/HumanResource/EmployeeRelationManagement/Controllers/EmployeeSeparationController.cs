using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Controllers
{
    [ApiController]
    [Authorize]
    [AccessController(
        moduleCode: "HUMAN_RESOURCE_EMPLOYEE_RELATION",
        moduleName: "Human Resource Employee Relation",
        displayName: "Terminasi & Pesangon",
        AreaName = "Corporate",
        ControllerName = "EmployeeSeparation",
        Description = "Pengajuan terminasi kerja, kalkulasi pesangon PP 35/2021, dan pengesahan keuangan",
        SortOrder = 13)]
    [Tags("Corporate - HRD Employee Separation & PP35 Severance")]
    [Route("api/v1/hrd/separations")]
    public class EmployeeSeparationController : ControllerBase
    {
        private readonly IEmployeeSeparationService _separationService;
        private readonly ISeveranceCalculationEngine _severanceEngine;

        public EmployeeSeparationController(
            IEmployeeSeparationService separationService,
            ISeveranceCalculationEngine severanceEngine)
        {
            _separationService = separationService ?? throw new ArgumentNullException(nameof(separationService));
            _severanceEngine = severanceEngine ?? throw new ArgumentNullException(nameof(severanceEngine));
        }

        [HttpPost]
        [AccessAction("Initiate", "Mengajukan Terminasi Kerja", AccessType = AccessTypes.Create, SortOrder = 1)]
        [AccessPermission("EmployeeSeparation", "Initiate")]
        public async Task<IActionResult> InitiateSeparation([FromBody] InitiateSeparationRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var actorEmail = ResolveActorName();
                var result = await _separationService.InitiateSeparationAsync(request, actorEmail, cancellationToken);
                return StatusCode(201, ApiResponse<SeparationResponseDto>.Ok(result, "Proses terminasi dan checklist exit clearance 5 departemen berhasil diinisiasi."));
            }
            catch (KeyNotFoundException ex)
            {
                // PLAN-REPAIR-018 M12: pegawai tidak ditemukan → 404.
                return NotFound(ApiResponse<SeparationResponseDto>.Fail(404, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return UnprocessableEntity(ApiResponse<SeparationResponseDto>.Fail(422, ex.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<SeparationResponseDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        [HttpGet]
        [AccessAction("Read", "Melihat Daftar Proses Terminasi", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("EmployeeSeparation", "Read")]
        public async Task<IActionResult> GetSeparations(
            [FromQuery] string? status,
            [FromQuery] string? separationReason,
            [FromQuery] Guid? departmentId,
            [FromQuery] int? pageNumber,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var targetPage = pageNumber ?? page;
                var result = await _separationService.GetSeparationsAsync(status, separationReason, departmentId, targetPage, pageSize, cancellationToken);
                return Ok(ApiResponse<PagedResult<SeparationResponseDto>>.Ok(result, "Daftar proses terminasi kerja berhasil diambil."));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<PagedResult<SeparationResponseDto>>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        [HttpPost("{separationId}/calculate-severance")]
        [AccessAction("CalculateSeverance", "Menghitung Pesangon", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("EmployeeSeparation", "CalculateSeverance")]
        public async Task<IActionResult> CalculateSeverance(Guid separationId, [FromBody] CalculateSeveranceRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var actorEmail = ResolveActorName();
                request.SeparationId = separationId;
                var result = await _severanceEngine.CalculateSeveranceAsync(request, actorEmail, cancellationToken);
                return Ok(ApiResponse<SeveranceCalculationResponseDto>.Ok(result, "Pesangon berhasil dihitung menurut UU 27/2026."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<SeveranceCalculationResponseDto>.Fail(404, ex.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<SeveranceCalculationResponseDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        [HttpGet("{separationId}/severance-breakdown")]
        [AccessAction("ViewSeverance", "Melihat Rincian Pesangon", AccessType = AccessTypes.Read, SortOrder = 4)]
        [AccessPermission("EmployeeSeparation", "ViewSeverance")]
        public async Task<IActionResult> GetSeveranceBreakdown(Guid separationId, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _severanceEngine.GetSeveranceBreakdownAsync(separationId, cancellationToken);
                if (result == null)
                {
                    return NotFound(ApiResponse<SeveranceCalculationDetailDto>.Fail(404, $"Lembar rincian pesangon untuk proses terminasi {separationId} belum dihitung."));
                }
                return Ok(ApiResponse<SeveranceCalculationDetailDto>.Ok(result, "Rincian pesangon berhasil dimuat."));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<SeveranceCalculationDetailDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        [HttpPost("{separationId}/approve-severance")]
        [AccessAction("ApproveSeveranceFinance", "Mengesahkan Pencairan Pesangon", AccessType = AccessTypes.Update, SortOrder = 5)]
        [AccessPermission("EmployeeSeparation", "ApproveSeveranceFinance")]
        public async Task<IActionResult> ApproveSeverance(Guid separationId, [FromBody] ApproveSeveranceRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var actorEmail = ResolveActorName();
                var result = await _severanceEngine.ApproveSeveranceAsync(separationId, request, actorEmail, cancellationToken);
                return Ok(ApiResponse<SeveranceCalculationResponseDto>.Ok(result, "Keputusan Manajer Finance atas pesangon berhasil dicatat."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<SeveranceCalculationResponseDto>.Fail(404, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                // PLAN-REPAIR-045: penghitung dan pengesah orang yang sama → 422.
                return UnprocessableEntity(ApiResponse<SeveranceCalculationResponseDto>.Fail(422, ex.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<SeveranceCalculationResponseDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        /// <summary>
        /// Nama pengguna yang sedang login untuk jejak aktor. Sengaja tidak memakai aktor cadangan:
        /// permintaan tanpa identitas ditolak, bukan dicatat atas nama orang lain.
        /// </summary>
        private string ResolveActorName()
        {
            var actorName = User.Identity?.Name;

            if (string.IsNullOrWhiteSpace(actorName))
            {
                throw new UnauthorizedAccessException("Identitas user pada token tidak valid.");
            }

            return actorName;
        }
    }
}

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
        displayName: "Disiplin & Sanksi Pegawai",
        AreaName = "Corporate",
        ControllerName = "EmployeeDisciplinary",
        Description = "Insiden tata tertib, investigasi BAP, sanksi SP, banding, dan skorsing pegawai",
        SortOrder = 10)]
    [Tags("Corporate - HRD Employee Disciplinary & Just Culture")]
    [Route("api/v1/hrd/disciplinary")]
    public class EmployeeDisciplinaryController : ControllerBase
    {
        private readonly IDisciplinaryIncidentService _incidentService;
        private readonly IDisciplinaryInvestigationService _investigationService;
        private readonly IDisciplinarySanctionService _sanctionService;
        private readonly IDisciplinarySuspensionService _suspensionService;

        public EmployeeDisciplinaryController(
            IDisciplinaryIncidentService incidentService,
            IDisciplinaryInvestigationService investigationService,
            IDisciplinarySanctionService sanctionService,
            IDisciplinarySuspensionService suspensionService)
        {
            _incidentService = incidentService ?? throw new ArgumentNullException(nameof(incidentService));
            _investigationService = investigationService ?? throw new ArgumentNullException(nameof(investigationService));
            _sanctionService = sanctionService ?? throw new ArgumentNullException(nameof(sanctionService));
            _suspensionService = suspensionService ?? throw new ArgumentNullException(nameof(suspensionService));
        }

        [HttpPost("incidents")]
        [AccessAction("CreateIncident", "Melaporkan Insiden Disiplin", AccessType = AccessTypes.Create, SortOrder = 1)]
        [AccessPermission("EmployeeDisciplinary", "CreateIncident")]
        public async Task<IActionResult> ReportIncident([FromBody] CreateIncidentReportRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var actorEmail = ResolveActorName();
                var result = await _incidentService.ReportIncidentAsync(request, actorEmail, cancellationToken);
                return StatusCode(201, ApiResponse<IncidentReportResponseDto>.Ok(result, "Laporan insiden berhasil dicatat dengan klasifikasi Just Culture."));
            }
            catch (InvalidOperationException ex)
            {
                return UnprocessableEntity(ApiResponse<IncidentReportResponseDto>.Fail(422, ex.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<IncidentReportResponseDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        [HttpGet("incidents")]
        [AccessAction("ViewIncidents", "Melihat Laporan Insiden Disiplin", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("EmployeeDisciplinary", "ViewIncidents")]
        public async Task<IActionResult> GetIncidents(
            [FromQuery] Guid? employeeId,
            [FromQuery] string? justCultureClassification,
            [FromQuery] string? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _incidentService.GetIncidentsAsync(employeeId, justCultureClassification, status, page, pageSize, cancellationToken);
                return Ok(ApiResponse<PagedResult<IncidentReportResponseDto>>.Ok(result, "Daftar laporan insiden berhasil diambil."));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<PagedResult<IncidentReportResponseDto>>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        [HttpGet("incidents/{incidentId}")]
        [AccessAction("ViewIncidents", "Melihat Laporan Insiden Disiplin", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("EmployeeDisciplinary", "ViewIncidents")]
        public async Task<IActionResult> GetIncidentById(Guid incidentId, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _incidentService.GetIncidentByIdAsync(incidentId, cancellationToken);
                if (result == null)
                {
                    return NotFound(ApiResponse<IncidentReportDetailDto>.Fail(404, $"Laporan insiden dengan ID {incidentId} tidak ditemukan."));
                }
                return Ok(ApiResponse<IncidentReportDetailDto>.Ok(result, "Detail laporan insiden dan histori investigasi berhasil dimuat."));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<IncidentReportDetailDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        [HttpPost("investigations")]
        [AccessAction("ConductInvestigation", "Melaksanakan Investigasi Disiplin", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("EmployeeDisciplinary", "ConductInvestigation")]
        public async Task<IActionResult> InitiateInvestigation([FromBody] InitiateInvestigationRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var actorEmail = ResolveActorName();
                var result = await _investigationService.InitiateInvestigationAsync(request, actorEmail, cancellationToken);
                return StatusCode(201, ApiResponse<InvestigationRecordResponseDto>.Ok(result, "Berkas Berita Acara Pemeriksaan (BAP) formal berhasil diinisiasi."));
            }
            catch (InvalidOperationException ex)
            {
                return UnprocessableEntity(ApiResponse<InvestigationRecordResponseDto>.Fail(422, ex.Message));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<InvestigationRecordResponseDto>.Fail(404, ex.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<InvestigationRecordResponseDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        [HttpPut("investigations/{investigationId}/findings")]
        [AccessAction("ConductInvestigation", "Melaksanakan Investigasi Disiplin", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("EmployeeDisciplinary", "ConductInvestigation")]
        public async Task<IActionResult> RecordFindings(Guid investigationId, [FromBody] RecordBapFindingsRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var actorEmail = ResolveActorName();
                var result = await _investigationService.RecordFindingsAsync(investigationId, request, actorEmail, cancellationToken);
                return Ok(ApiResponse<InvestigationRecordResponseDto>.Ok(result, "BAP tersimpan dan terkunci."));
            }
            catch (InvalidOperationException ex)
            {
                return UnprocessableEntity(ApiResponse<InvestigationRecordResponseDto>.Fail(422, ex.Message));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<InvestigationRecordResponseDto>.Fail(404, ex.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<InvestigationRecordResponseDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        [HttpPost("sanctions")]
        [AccessAction("IssueSanction", "Menerbitkan Surat Peringatan", AccessType = AccessTypes.Create, SortOrder = 4)]
        [AccessPermission("EmployeeDisciplinary", "IssueSanction")]
        public async Task<IActionResult> IssueSanction([FromBody] IssueSanctionRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var actorEmail = ResolveActorName();
                var result = await _sanctionService.IssueSanctionAsync(request, actorEmail, cancellationToken);
                return StatusCode(201, ApiResponse<SanctionResponseDto>.Ok(result, "Surat sanksi disiplin berhasil diterbitkan dan diarsipkan permanen."));
            }
            catch (KeyNotFoundException ex)
            {
                // PLAN-REPAIR-018 M3: pegawai/BAP tidak ditemukan → 404, bukan 500.
                return NotFound(ApiResponse<SanctionResponseDto>.Fail(404, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return UnprocessableEntity(ApiResponse<SanctionResponseDto>.Fail(422, ex.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<SanctionResponseDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        [HttpGet("sanctions/employee/{employeeId}")]
        [AccessAction("ViewSanctions", "Melihat Riwayat Sanksi Pegawai", AccessType = AccessTypes.Read, SortOrder = 5)]
        [AccessPermission("EmployeeDisciplinary", "ViewSanctions")]
        public async Task<IActionResult> GetSanctionsByEmployee(Guid employeeId, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _sanctionService.GetSanctionsByEmployeeIdAsync(employeeId, cancellationToken);
                return Ok(ApiResponse<List<SanctionResponseDto>>.Ok(result, "Riwayat sanksi pegawai berhasil dimuat."));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<List<SanctionResponseDto>>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        [HttpPost("sanctions/{sanctionId}/appeal")]
        [AccessAction("AppealSanction", "Mengajukan Banding Sanksi", AccessType = AccessTypes.Create, SortOrder = 6)]
        [AccessPermission("EmployeeDisciplinary", "AppealSanction")]
        public async Task<IActionResult> AppealSanction(Guid sanctionId, [FromBody] AppealSanctionRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var actorEmail = ResolveActorName();
                var result = await _sanctionService.AppealSanctionAsync(sanctionId, request, actorEmail, cancellationToken);
                return Ok(ApiResponse<SanctionAppealResponseDto>.Ok(result, result.Message));
            }
            catch (InvalidOperationException ex)
            {
                return UnprocessableEntity(ApiResponse<SanctionAppealResponseDto>.Fail(422, ex.Message));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<SanctionAppealResponseDto>.Fail(404, ex.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<SanctionAppealResponseDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        /// <summary>Surat peringatan milik pegawai yang sedang masuk (PLAN-REPAIR-051 M11).</summary>
        [HttpGet("my-sanctions")]
        [AccessAction("ViewOwnSanction", "Melihat Surat Peringatan Sendiri", AccessType = AccessTypes.Read, SortOrder = 22)]
        [AccessPermission("EmployeeDisciplinary", "ViewOwnSanction")]
        [ProducesResponseType(typeof(ApiResponse<List<SanctionResponseDto>>), 200)]
        public async Task<IActionResult> GetOwnSanctions(CancellationToken cancellationToken = default)
        {
            var result = await _sanctionService.GetOwnSanctionsAsync(ResolveIdentity(), cancellationToken);
            return Ok(ApiResponse<List<SanctionResponseDto>>.Ok(result, "Surat peringatan Anda berhasil dimuat."));
        }

        /// <summary>Ajukan banding atas surat peringatan sendiri (PLAN-REPAIR-051 M11).</summary>
        [HttpPost("my-sanctions/{sanctionId:guid}/appeal")]
        [AccessAction("AppealOwnSanction", "Mengajukan Banding Surat Peringatan Sendiri", AccessType = AccessTypes.Create, SortOrder = 23)]
        [AccessPermission("EmployeeDisciplinary", "AppealOwnSanction")]
        [ProducesResponseType(typeof(ApiResponse<SanctionAppealResponseDto>), 200)]
        public async Task<IActionResult> AppealOwnSanction(Guid sanctionId, [FromBody] AppealSanctionRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _sanctionService.AppealOwnSanctionAsync(sanctionId, request, ResolveIdentity(), ResolveActorName(), cancellationToken);
                return Ok(ApiResponse<SanctionAppealResponseDto>.Ok(result, result.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<SanctionAppealResponseDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        /// <summary>Putuskan banding: diterima (surat dicabut) atau ditolak (surat tetap berlaku) (PLAN-REPAIR-051 M11).</summary>
        [HttpPost("sanctions/{sanctionId:guid}/appeal-decision")]
        [AccessAction("DecideAppeal", "Memutus Banding Surat Peringatan", AccessType = AccessTypes.Update, SortOrder = 24)]
        [AccessPermission("EmployeeDisciplinary", "DecideAppeal")]
        [ProducesResponseType(typeof(ApiResponse<SanctionResponseDto>), 200)]
        public async Task<IActionResult> DecideAppeal(Guid sanctionId, [FromBody] DecideSanctionAppealRequestDto request, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _sanctionService.DecideAppealAsync(sanctionId, request, ResolveActorName(), cancellationToken);
                return Ok(ApiResponse<SanctionResponseDto>.Ok(result, request.IsAccepted ? "Banding diterima. Surat peringatan dicabut." : "Banding ditolak. Surat peringatan tetap berlaku."));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<SanctionResponseDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        private GrievanceComplainantIdentity ResolveIdentity() =>
            new(User.ResolveWorkforceProfileId(), User.GetEmployeeId(), User.RequireUserId());

        [HttpPost("suspensions")]
        [AccessAction("IssueSuspension", "Menerbitkan Surat Skorsing", AccessType = AccessTypes.Create, SortOrder = 7)]
        [AccessPermission("EmployeeDisciplinary", "IssueSuspension")]
        public async Task<IActionResult> IssueSuspension([FromBody] IssueSuspensionRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var actorEmail = ResolveActorName();
                var result = await _suspensionService.IssueSuspensionAsync(request, actorEmail, cancellationToken);
                return StatusCode(201, ApiResponse<SuspensionResponseDto>.Ok(result, "Skorsing diterbitkan. Akun pegawai terkunci paling lambat 15 menit lagi."));
            }
            catch (InvalidOperationException ex)
            {
                return UnprocessableEntity(ApiResponse<SuspensionResponseDto>.Fail(422, ex.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<SuspensionResponseDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
            }
        }

        [HttpPost("suspensions/{suspensionId}/reinstate")]
        [AccessAction("ManageSuspension", "Memulihkan Pegawai Diskorsing", AccessType = AccessTypes.Update, SortOrder = 8)]
        [AccessPermission("EmployeeDisciplinary", "ManageSuspension")]
        public async Task<IActionResult> ReinstateEmployee(Guid suspensionId, [FromBody] ReinstateEmployeeRequestDto request, CancellationToken cancellationToken)
        {
            try
            {
                var actorEmail = ResolveActorName();
                var result = await _suspensionService.ReinstateEmployeeAsync(suspensionId, request, actorEmail, cancellationToken);
                return Ok(ApiResponse<SuspensionResponseDto>.Ok(result, "Skorsing berakhir. Akun pegawai bisa dipakai lagi paling lambat 15 menit lagi."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<SuspensionResponseDto>.Fail(404, ex.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return StatusCode(HrSafeError.StatusFor(ex), ApiResponse<SuspensionResponseDto>.Fail(HrSafeError.StatusFor(ex), ex.Message));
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

        /// <summary>
        /// Daftar sanksi seluruh pegawai. Filter: search, status, level, activeOnly, pageNumber, pageSize (MSL-14, DEC-FER-05 opsi A, 18 Nov 2026).
        /// </summary>
        [HttpGet("sanctions")]
        [AccessAction("ViewSanctions", "Melihat Daftar Sanksi Seluruh Pegawai", AccessType = AccessTypes.Read, SortOrder = 20)]
        [AccessPermission("EmployeeDisciplinary", "ViewSanctions")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<SanctionListItemDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        public async Task<IActionResult> GetSanctionList(
            [FromQuery] DisciplinaryListQuery query,
            [FromServices] IDisciplinaryListQueryService listService,
            CancellationToken cancellationToken = default)
        {
            // BE-HRD-456: filter beberapa status untuk Riwayat Penyelesaian (VR-PKB-04, VR-PKB-05).
            var filterError = DisciplinaryListQueryService.ValidateSanctionStatusFilter(query);
            if (filterError != null)
            {
                return BadRequest(ApiResponse<object>.Fail(400, filterError));
            }

            var result = await listService.GetSanctionsAsync(query, cancellationToken);
            return Ok(ApiResponse<PagedResult<SanctionListItemDto>>.Ok(result, "Daftar berhasil diambil."));
        }

        /// <summary>
        /// Daftar skorsing seluruh pegawai. Filter: search, status, activeOnly, pageNumber, pageSize (MSL-14, DEC-FER-05 opsi A, 18 Nov 2026).
        /// </summary>
        [HttpGet("suspensions")]
        [AccessAction("ManageSuspension", "Melihat Daftar Skorsing Seluruh Pegawai", AccessType = AccessTypes.Read, SortOrder = 21)]
        [AccessPermission("EmployeeDisciplinary", "ManageSuspension")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<SuspensionListItemDto>>), 200)]
        public async Task<IActionResult> GetSuspensionList(
            [FromQuery] DisciplinaryListQuery query,
            [FromServices] IDisciplinaryListQueryService listService,
            CancellationToken cancellationToken = default)
        {
            var result = await listService.GetSuspensionsAsync(query, cancellationToken);
            return Ok(ApiResponse<PagedResult<SuspensionListItemDto>>.Ok(result, "Daftar berhasil diambil."));
        }
    }
}

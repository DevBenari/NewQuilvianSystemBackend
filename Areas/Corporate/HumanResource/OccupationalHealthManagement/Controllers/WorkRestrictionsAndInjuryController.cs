using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Services.Features;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Controllers
{
    /// <summary>
    /// REST API Controller untuk Pembatasan Tugas Medis (Work Restriction), Return-to-Work & Klaim Kecelakaan Kerja BPJS JKK (Kontrak API v23 - Tag 29.5)
    /// </summary>
    [HrDomainExceptionFilter] // PLAN-REPAIR-018 M2: galat bisnis → 404/400/403, bukan 500
    [ApiController]
    [Route("api/v1/hrd/occupational-health")]
    [Authorize]
    [AccessController(
        moduleCode: "HUMAN_RESOURCE_OCCUPATIONAL_HEALTH",
        moduleName: "Human Resource Occupational Health",
        displayName: "Restriksi Kerja & Kecelakaan Kerja",
        AreaName = "Corporate",
        ControllerName = "WorkRestrictionAndInjury",
        Description = "Surat pembatasan tugas, return-to-work, laporan KAK/PAK, dan formulir BPJS JKK",
        SortOrder = 14)]
    [Tags("Corporate - HRD Work Restriction & Injury BPJS JKK")]
    public class WorkRestrictionsAndInjuryController : ControllerBase
    {
        private readonly IWorkRestrictionService _restrictionService;
        private readonly IReturnToWorkService _rtwService;
        private readonly IOccupationalInjuryService _injuryService;
        private readonly IBpjsFeatureGate _bpjsGate;

        public WorkRestrictionsAndInjuryController(
            IWorkRestrictionService restrictionService,
            IReturnToWorkService rtwService,
            IOccupationalInjuryService injuryService,
            IBpjsFeatureGate bpjsGate)
        {
            _bpjsGate = bpjsGate ?? throw new ArgumentNullException(nameof(bpjsGate));
            _restrictionService = restrictionService ?? throw new ArgumentNullException(nameof(restrictionService));
            _rtwService = rtwService ?? throw new ArgumentNullException(nameof(rtwService));
            _injuryService = injuryService ?? throw new ArgumentNullException(nameof(injuryService));
        }

        private Guid GetCurrentUserId()
        {
            var raw = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(raw, out var uid) && uid != Guid.Empty)
            {
                return uid;
            }

            // Tidak memakai aktor cadangan: jejak audit tanpa identitas asli lebih berbahaya
            // daripada permintaan yang ditolak.
            throw new UnauthorizedAccessException("Identitas user pada token tidak valid.");
        }

        /// <summary>
        /// Terbitkan surat rekomendasi pembatasan tugas dinas medis (Work Restriction)
        /// </summary>
        [HttpPost("restrictions")]
        [AccessAction("IssueWorkRestriction", "Menerbitkan Restriksi Kerja", AccessType = AccessTypes.Create, SortOrder = 1)]
        [AccessPermission("WorkRestrictionAndInjury", "IssueWorkRestriction")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<WorkRestrictionDto>), 201)]
        public async Task<IActionResult> IssueWorkRestriction([FromBody] IssueWorkRestrictionRequestDto request, CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var result = await _restrictionService.IssueRestrictionAsync(request, userId, cancellationToken);
            return StatusCode(201, ApiResponse<WorkRestrictionDto>.Ok(result, "Surat rekomendasi pembatasan tugas kerja berhasil diterbitkan. Hard-stop roster Sub-06 diaktifkan."));
        }

        /// <summary>
        /// Endpoint verifikasi hard-stop jadwal roster dinas Sub-06 (INT-HR-89)
        /// </summary>
        [HttpGet("restrictions/validate-schedule/{employeeId:guid}")]
        [AccessAction("Read", "Memeriksa Jadwal terhadap Restriksi", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("WorkRestrictionAndInjury", "Read")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<ScheduleValidationResultDto>), 200)]
        public async Task<IActionResult> ValidateSchedule(
            Guid employeeId,
            [FromQuery] DateTime shiftDate,
            [FromQuery] string shiftType,
            [FromQuery] Guid? unitId = null,
            CancellationToken cancellationToken = default)
        {
            var result = await _restrictionService.ValidateScheduleAsync(employeeId, shiftDate, shiftType, unitId, cancellationToken);
            return Ok(ApiResponse<ScheduleValidationResultDto>.Ok(result, "Hasil validasi jadwal terhadap restriksi K3RS berhasil dievaluasi."));
        }

        /// <summary>
        /// Asesmen pemeriksaan fisik kelaikan kembali bekerja penuh oleh dokter K3RS
        /// </summary>
        [HttpPost("restrictions/{restrictionId:guid}/return-to-work")]
        [AccessAction("AssessReturnToWork", "Menilai Kelaikan Kembali Bekerja", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("WorkRestrictionAndInjury", "AssessReturnToWork")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<ReturnToWorkAssessmentDto>), 200)]
        public async Task<IActionResult> RecordReturnToWork(Guid restrictionId, [FromBody] RecordReturnToWorkRequestDto request, CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var result = await _rtwService.AssessReturnToWorkAsync(restrictionId, request, userId, cancellationToken);
            return Ok(ApiResponse<ReturnToWorkAssessmentDto>.Ok(result, result.IsRestrictionLifted
                ? "Penilaian kembali bekerja tersimpan. Pembatasan tugas dicabut dan jadwalnya bisa diisi lagi."
                : "Penilaian kembali bekerja tersimpan. Pembatasan tugas masih berlaku."));
        }

        /// <summary>
        /// Registrasi laporan insiden kecelakaan kerja (KAK/PAK) dan investigasi CAPA
        /// </summary>
        [HttpPost("injuries")]
        [AccessAction("ReportOccupationalInjury", "Melaporkan Kecelakaan Kerja", AccessType = AccessTypes.Create, SortOrder = 4)]
        [AccessPermission("WorkRestrictionAndInjury", "ReportOccupationalInjury")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<EmployeeInjuryResponseDto>), 201)]
        public async Task<IActionResult> ReportInjury([FromBody] ReportEmployeeInjuryRequestDto request, CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId();
            var result = await _injuryService.ReportInjuryAsync(request, userId, cancellationToken);
            var message = _bpjsGate.IsEnabled
                ? "Laporan kecelakaan kerja (KAK/PAK) berhasil dicatat. Tiket klaim BPJS JKK Tahap I terdaftar."
                : "Laporan kecelakaan kerja (KAK/PAK) berhasil dicatat.";
            return StatusCode(201, ApiResponse<EmployeeInjuryResponseDto>.Ok(result, message));
        }

        /// <summary>
        /// Rincian satu laporan kecelakaan kerja beserta lokasi, akar masalah, tindakan korektif, dan tim investigatornya (PLAN-REPAIR-051 M5)
        /// </summary>
        [HttpGet("injuries/{injuryId:guid}")]
        [AccessAction("Read", "Melihat Daftar Kecelakaan Kerja Seluruh Pegawai", AccessType = AccessTypes.Read, SortOrder = 21)]
        [AccessPermission("WorkRestrictionAndInjury", "Read")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<EmployeeInjuryDetailDto>), 200)]
        public async Task<IActionResult> GetInjuryDetail(Guid injuryId, CancellationToken cancellationToken = default)
        {
            var result = await _injuryService.GetInjuryDetailAsync(injuryId, cancellationToken);
            return Ok(ApiResponse<EmployeeInjuryDetailDto>.Ok(result, "Rincian kecelakaan kerja berhasil diambil."));
        }

        /// <summary>
        /// Generator berkas resmi pelaporan klaim JKK BPJS Ketenagakerjaan Tahap I/II
        /// </summary>
        [HttpGet("injuries/{injuryId:guid}/bpjs-jkk-form")]
        [BpjsFeatureRequired] // Formulir klaim BPJS JKK tidak dibuat saat fitur BPJS nonaktif (409); pencatatan KAK/PAK tidak terpengaruh.
        [AccessAction("PrepareBpjsClaimStage1", "Menyiapkan Formulir BPJS JKK Tahap I", AccessType = AccessTypes.Read, SortOrder = 5)]
        [AccessPermission("WorkRestrictionAndInjury", "PrepareBpjsClaimStage1")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<BpjsJkkClaimFormDto>), 200)]
        public async Task<IActionResult> GenerateBpjsForm(Guid injuryId, [FromQuery] int stage = 1, CancellationToken cancellationToken = default)
        {
            var result = await _injuryService.GenerateBpjsFormAsync(injuryId, stage, cancellationToken);
            return Ok(ApiResponse<BpjsJkkClaimFormDto>.Ok(result, $"Formulir klaim JKK BPJS Ketenagakerjaan Tahap {stage} berhasil dibuat."));
        }

        /// <summary>
        /// Daftar pembatasan kerja seluruh pegawai (MSL-14, DEC-FER-05 opsi A, 18 Nov 2026). Filter: search, status, activeOnly, pageNumber, pageSize.
        /// </summary>
        [HttpGet("restrictions")]
        [AccessAction("Read", "Melihat Daftar Restriksi Kerja Seluruh Pegawai", AccessType = AccessTypes.Read, SortOrder = 20)]
        [AccessPermission("WorkRestrictionAndInjury", "Read")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<WorkRestrictionListItemDto>>), 200)]
        public async Task<IActionResult> GetRestrictionList(
            [FromQuery] OccupationalHealthListQuery query,
            [FromServices] IOccupationalHealthListQueryService listService,
            CancellationToken cancellationToken = default)
        {
            var result = await listService.GetRestrictionsAsync(query, cancellationToken);
            return Ok(ApiResponse<PagedResult<WorkRestrictionListItemDto>>.Ok(result, "Daftar berhasil diambil."));
        }

        /// <summary>
        /// Daftar kecelakaan kerja seluruh pegawai (MSL-14, DEC-FER-05 opsi A, 18 Nov 2026). Filter: search, status, activeOnly, pageNumber, pageSize.
        /// </summary>
        [HttpGet("injuries")]
        [AccessAction("Read", "Melihat Daftar Kecelakaan Kerja Seluruh Pegawai", AccessType = AccessTypes.Read, SortOrder = 21)]
        [AccessPermission("WorkRestrictionAndInjury", "Read")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<InjuryListItemDto>>), 200)]
        public async Task<IActionResult> GetInjuryList(
            [FromQuery] OccupationalHealthListQuery query,
            [FromServices] IOccupationalHealthListQueryService listService,
            CancellationToken cancellationToken = default)
        {
            var result = await listService.GetInjuriesAsync(query, cancellationToken);
            return Ok(ApiResponse<PagedResult<InjuryListItemDto>>.Ok(result, "Daftar berhasil diambil."));
        }
    }
}

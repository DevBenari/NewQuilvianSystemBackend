using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Controllers
{
    /// <summary>
    /// REST API Controller untuk Program Pembinaan Formal PIP 60 Hari & Evaluasi Jenjang Karier Klinis Nakes PK I-V (Kontrak v21 - Tag 27.4)
    /// </summary>
    [ApiController]
    [Route("api/v1/corporate/hrd/performance")]
    [Authorize]
    [AccessController(
        moduleCode: "HUMAN_RESOURCE_PERFORMANCE",
        moduleName: "Human Resource Performance",
        displayName: "PIP & Jenjang Karier Klinis",
        AreaName = "Corporate",
        ControllerName = "PerformancePipAndCareer",
        Description = "Program perbaikan kinerja 60 hari dan sidang jenjang karier klinis",
        SortOrder = 17)]
    [Tags("Corporate - HRD Performance Improvement Plan & Clinical Ladder")]
    public class PerformancePipAndCareerController : ControllerBase
    {
        private readonly IPerformanceImprovementPlanService _pipService;
        private readonly IClinicalCareerLadderService _careerService;

        public PerformancePipAndCareerController(
            IPerformanceImprovementPlanService pipService,
            IClinicalCareerLadderService careerService)
        {
            _pipService = pipService ?? throw new ArgumentNullException(nameof(pipService));
            _careerService = careerService ?? throw new ArgumentNullException(nameof(careerService));
        }

        private IActionResult ProfileNotLinked() =>
            StatusCode(403, ApiResponse<string>.Fail(403, "Akun Anda belum terhubung dengan data pegawai. Hubungi bagian SDM."));

        #region PIP

        /// <summary>
        /// Pegawai yang nilainya di bawah 65 dan belum sedang dibina, untuk pilihan Terbitkan PIP (PLAN-REPAIR-050 M7)
        /// </summary>
        [HttpGet("pip/candidates")]
        [AccessAction("ManagePip", "Mengelola Program PIP", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("PerformancePipAndCareer", "ManagePip")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<PipCandidateDto>>), 200)]
        public async Task<IActionResult> GetPipCandidates(CancellationToken cancellationToken = default)
        {
            var result = await _pipService.GetCandidatesAsync(cancellationToken);
            return Ok(ApiResponse<List<PipCandidateDto>>.Ok(result, "Daftar calon peserta program pembinaan berhasil diambil."));
        }
        /// <summary>
        /// Menampilkan daftar pegawai yang sedang menjalani Program Peningkatan Kinerja (skor komposit < 65.00, VR-PRF-08)
        /// </summary>
        [HttpGet("pip/active-list")]
        [AccessAction("ViewPip", "Melihat Daftar PIP Aktif", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("PerformancePipAndCareer", "ViewPip")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<PipActiveSummaryDto>>), 200)]
        public async Task<IActionResult> GetActivePipList([FromQuery] bool includeCompleted = false, CancellationToken cancellationToken = default)
        {
            var result = await _pipService.GetActivePipListAsync(includeCompleted, cancellationToken);
            return Ok(ApiResponse<List<PipActiveSummaryDto>>.Ok(result, "Daftar pegawai berstatus pembinaan PIP aktif berhasil diambil."));
        }

        /// <summary>
        /// Menerbitkan kontrak pembinaan formal PIP 60 hari kalender, sasaran perbaikan, dan penugasan mentor (VR-PRF-08, PRF-B7)
        /// </summary>
        [HttpPost("pip/issue-contract")]
        [AccessAction("ManagePip", "Mengelola Program PIP", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("PerformancePipAndCareer", "ManagePip")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<PipActiveSummaryDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        public async Task<IActionResult> IssuePipContract(
            [FromBody] IssuePipContractRequestDto dto,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _pipService.IssueContractAsync(dto, User.GetWorkforceProfileId() ?? Guid.Empty, cancellationToken);
                return StatusCode(201, ApiResponse<PipActiveSummaryDto>.Ok(result, "Surat kontrak pembinaan formal PIP 60 hari berhasil diterbitkan."));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return BadRequest(ApiResponse<string>.Fail(400, ex.Message));
            }
        }

        /// <summary>
        /// Menginput catatan observasi monitoring mingguan (Minggu 1 s.d. 8) oleh mentor dan atasan (VR-PRF-09, VR-PRF-15)
        /// </summary>
        [HttpGet("pip/{id:guid}/weekly-logs")]
        [AccessAction("ViewPip", "Melihat Daftar PIP Aktif", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("PerformancePipAndCareer", "ViewPip")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<PipWeeklyLogDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 404)]
        public async Task<IActionResult> GetPipWeeklyLogs([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _pipService.GetWeeklyLogsAsync(id, cancellationToken);
                return Ok(ApiResponse<List<PipWeeklyLogDto>>.Ok(result, "Riwayat logbook mingguan PIP berhasil diambil."));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<string>.Fail(404, ex.Message));
            }
        }

        [HttpPost("pip/{id}/weekly-logs")]
        [AccessAction("ManagePip", "Mengelola Program PIP", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("PerformancePipAndCareer", "ManagePip")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        public async Task<IActionResult> RecordPipWeeklyLog(
            [FromRoute] Guid id,
            [FromBody] RecordPipWeeklyLogRequestDto dto = null!,
            CancellationToken cancellationToken = default)
        {
            // PLAN-REPAIR-050 M4: pencatat = akun login (kolom LoggedBy wajib menunjuk data pegawai).
            var recorderId = User.GetWorkforceProfileId();
            if (recorderId == null) return ProfileNotLinked();

            try
            {
                var result = await _pipService.RecordWeeklyLogAsync(id, dto, recorderId.Value, cancellationToken);
                return Ok(ApiResponse<bool>.Ok(result, "Logbook pemantauan mingguan mentor PIP berhasil dicatat."));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return BadRequest(ApiResponse<string>.Fail(400, ex.Message));
            }
        }

        /// <summary>
        /// Menerbitkan putusan akhir sidang PIP (Lulus, Perpanjang 30 Hari, atau Eskalasi HR Legal, VR-PRF-10)
        /// </summary>
        [HttpPost("pip/{id}/final-verdict")]
        [AccessAction("ManagePip", "Mengelola Program PIP", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("PerformancePipAndCareer", "ManagePip")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 422)]
        public async Task<IActionResult> DeliverPipFinalVerdict(
            [FromRoute] Guid id,
            [FromBody] VerdictPipRequestDto dto = null!,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _pipService.DeliverFinalVerdictAsync(id, dto, User.GetWorkforceProfileId() ?? Guid.Empty, cancellationToken);
                return Ok(ApiResponse<bool>.Ok(result, "Putusan sidang akhir evaluasi hari ke-60 PIP berhasil ditetapkan."));
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(422, ApiResponse<string>.Fail(422, ex.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return BadRequest(ApiResponse<string>.Fail(400, ex.Message));
            }
        }
        #endregion

        #region CLINICAL LADDER
        /// <summary>
        /// Pengajuan kenaikan jenjang klinis nakes (PK I-V) via ESS dengan validasi gate KPI >= 75 (VR-PRF-14, PRF-B8)
        /// </summary>
        [HttpPost("clinical-ladder/apply")]
        [AccessAction("ApplyClinicalCareer", "Mengajukan Jenjang Karier Klinis", AccessType = AccessTypes.Create, SortOrder = 3)]
        [AccessPermission("PerformancePipAndCareer", "ApplyClinicalCareer")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<ClinicalCareerLadderDto>), 201)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        [ProducesResponseType(typeof(ApiResponse<string>), 422)]
        public async Task<IActionResult> ApplyClinicalLadder(
            [FromBody] ApplyClinicalLadderRequestDto dto = null!,
            CancellationToken cancellationToken = default)
        {
            // PLAN-REPAIR-050 M4: pemohon = akun login. Query lama tidak pernah dikirim layar dan bisa dipakai mengajukan atas nama orang lain.
            var staffId = User.GetWorkforceProfileId();
            if (staffId == null) return ProfileNotLinked();

            try
            {
                var result = await _careerService.ApplyClinicalLadderAsync(staffId.Value, dto, cancellationToken);
                return StatusCode(201, ApiResponse<ClinicalCareerLadderDto>.Ok(result, "Permohonan asesmen kenaikan jenjang klinis nakes berhasil diajukan ke Komite Keperawatan."));
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(422, ApiResponse<string>.Fail(422, ex.Message));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return BadRequest(ApiResponse<string>.Fail(400, ex.Message));
            }
        }

        /// <summary>
        /// Pengesahan rekomendasi sidang Komite Keperawatan dan sinkronisasi SK jenjang baru ke Sub-02/14 (INT-HR-83)
        /// </summary>
        [HttpPost("clinical-ladder/{id}/verdict")]
        [AccessAction("ManageClinicalCareer", "Memutus Jenjang Karier Klinis", AccessType = AccessTypes.Update, SortOrder = 4)]
        [AccessPermission("PerformancePipAndCareer", "ManageClinicalCareer")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<ClinicalCareerLadderDto>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 400)]
        public async Task<IActionResult> DeliverClinicalLadderVerdict(
            [FromRoute] Guid id,
            [FromBody] VerdictClinicalLadderRequestDto dto = null!,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _careerService.DeliverVerdictAsync(id, dto, User.GetWorkforceProfileId(), cancellationToken);
                return Ok(ApiResponse<ClinicalCareerLadderDto>.Ok(result, "Putusan komite jenjang karier klinis berhasil disimpan."));
            }
            catch (Exception ex) when (HrSafeError.IsDomain(ex))
            {
                return BadRequest(ApiResponse<string>.Fail(400, ex.Message));
            }
        }
        #endregion

        /// <summary>
        /// Daftar pengajuan jenjang karier klinis seluruh pegawai. Filter: search, status, pageNumber, pageSize (MSL-14, DEC-FER-05 opsi A, 18 Nov 2026).
        /// </summary>
        [HttpGet("clinical-ladder/my-applications")]
        [AccessAction("ApplyClinicalCareer", "Mengajukan Jenjang Karier Klinis", AccessType = AccessTypes.Create, SortOrder = 3)]
        [AccessPermission("PerformancePipAndCareer", "ApplyClinicalCareer")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<CareerLadderApplicationListItemDto>>), 200)]
        [ProducesResponseType(typeof(ApiResponse<string>), 403)]
        public async Task<IActionResult> GetMyCareerLadderApplications(
            [FromQuery] PerformanceListQuery query,
            [FromServices] IPerformanceListQueryService listService,
            CancellationToken cancellationToken = default)
        {
            // PLANNING sisa S3: pegawai memantau pengajuannya sendiri sesudah halaman ditutup.
            var staffId = User.GetWorkforceProfileId();
            if (staffId == null)
                return StatusCode(403, ApiResponse<string>.Fail(403, "Akun Anda belum terhubung dengan data pegawai. Hubungi bagian SDM."));
            var result = await listService.GetCareerLadderApplicationsAsync(query, cancellationToken, staffId.Value);
            return Ok(ApiResponse<PagedResult<CareerLadderApplicationListItemDto>>.Ok(result, "Daftar pengajuan Anda berhasil diambil."));
        }

        [HttpGet("clinical-ladder/applications")]
        [AccessAction("ManageClinicalCareer", "Melihat Daftar Pengajuan Jenjang Klinis", AccessType = AccessTypes.Read, SortOrder = 20)]
        [AccessPermission("PerformancePipAndCareer", "ManageClinicalCareer")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<CareerLadderApplicationListItemDto>>), 200)]
        public async Task<IActionResult> GetCareerLadderApplicationList(
            [FromQuery] PerformanceListQuery query,
            [FromServices] IPerformanceListQueryService listService,
            CancellationToken cancellationToken = default)
        {
            var result = await listService.GetCareerLadderApplicationsAsync(query, cancellationToken);
            return Ok(ApiResponse<PagedResult<CareerLadderApplicationListItemDto>>.Ok(result, "Daftar berhasil diambil."));
        }
    }
}

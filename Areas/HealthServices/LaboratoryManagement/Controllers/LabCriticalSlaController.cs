using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Controllers
{
    /// <summary>
    /// Setelan batas waktu pelaporan kritis per disiplin (<c>LAB-API-v1</c> <c>r53</c> 48.3,
    /// <c>LAB-DEC-327</c>, <c>LAB-DEC-329</c>, <c>LAB-DEC-335</c>).
    ///
    /// Setiap perubahan diajukan sebagai versi baru dan baru dipakai sesudah disetujui pemegang
    /// <c>LabCriticalBound : Approve</c> yang bukan pengusulnya — penyetuju yang sama dengan batas
    /// kritis PK (37.10 butir 1), tanpa aksi penyetuju baru.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/laboratory-management/lab-critical-sla-versions")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_LABORATORY_MANAGEMENT",
        moduleName: "Health Service Laboratory Management",
        displayName: "Lab Critical Sla",
        AreaName = "HealthServices",
        ControllerName = "LabCriticalSla",
        Description = "Batas waktu dan penerima eskalasi pelaporan hasil kritis per disiplin",
        SortOrder = 29
    )]
    [Tags("Health Services / Laboratory Management / Lab Critical Sla")]
    public class LabCriticalSlaController : ControllerBase
    {
        private readonly LabCriticalSlaService _service;

        public LabCriticalSlaController(LabCriticalSlaService service)
        {
            _service = service;
        }

        // Bentuk layar: disiplin, status pengajuan, jenis penerima, batas tingkat 1..5 dan menit
        // 1..1440. Tidak menyentuh database.
        [HttpGet("filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalSlaFilterMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Lab Critical Sla", Description = "Melihat pilihan penyaring setelan batas waktu pelaporan kritis", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabCriticalSla", "Read")]
        public IActionResult GetFilterMetadata()
        {
            var result = _service.GetFilterMetadata();

            return Ok(ApiResponse<LabCriticalSlaFilterMetadataResponse>.Ok(
                result, "Metadata penyaring setelan batas waktu kritis berhasil diambil."));
        }

        // Per disiplin: versi berlaku, versi terjadwal, pengajuan terbuka.
        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalSlaSummaryResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Lab Critical Sla", Description = "Melihat rekap setelan batas waktu per disiplin", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabCriticalSla", "Read")]
        public async Task<IActionResult> GetSummary(CancellationToken cancellationToken = default)
        {
            var result = await _service.GetSummaryAsync(cancellationToken);

            return Ok(ApiResponse<LabCriticalSlaSummaryResponse>.Ok(
                result, "Rekap setelan batas waktu kritis berhasil diambil."));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<LabCriticalSlaVersionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Lab Critical Sla", Description = "Melihat daftar versi setelan batas waktu", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabCriticalSla", "Read")]
        public async Task<IActionResult> GetList(
            [FromQuery] LabCriticalSlaPagedQuery query,
            CancellationToken cancellationToken = default)
        {
            var result = await _service.GetListAsync(query, cancellationToken);

            return Ok(ApiResponse<PagedResult<LabCriticalSlaVersionResponse>>.Ok(
                result, "Daftar versi setelan batas waktu kritis berhasil diambil."));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalSlaVersionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Lab Critical Sla", Description = "Melihat satu versi setelan batas waktu", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("LabCriticalSla", "Read")]
        public Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.GetByIdAsync(id, cancellationToken),
                "Versi setelan batas waktu kritis berhasil diambil.");

        // Pilihan penerima eskalasi bagi formulir pengajuan (r54 bagian 49, LAB-DEC-339): jabatan
        // aktif atau pengguna aktif, dengan penyaring yang sama dengan pemeriksaan saat pengajuan.
        // Dijaga aksi pengusul, bukan Read: hanya pengusul yang mengisi penerima.
        [HttpGet("recipient-options")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<LabCriticalSlaRecipientOptionResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Update", "Propose Lab Critical Sla", Description = "Mengajukan setelan batas waktu pelaporan kritis", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("LabCriticalSla", "Update")]
        public async Task<IActionResult> GetRecipientOptions(
            [FromQuery] LabCriticalSlaRecipientOptionQuery query,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _service.GetRecipientOptionsAsync(query, cancellationToken);

                return Ok(ApiResponse<PagedResult<LabCriticalSlaRecipientOptionResponse>>.Ok(
                    result, "Pilihan penerima setelan batas waktu kritis berhasil diambil."));
            }
            catch (LabCriticalBoundValidationException exception)
            {
                return UnprocessableEntity(ApiResponse<object>.Fail(
                    StatusCodes.Status422UnprocessableEntity, exception.Message));
            }
        }

        // Mengajukan versi baru satu disiplin (menggantikan seluruh tingkat), atau penghapusan
        // setelan bila retire = true. Belum dipakai sampai disetujui dan saat berlakunya tiba.
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalSlaVersionResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Update", "Propose Lab Critical Sla", Description = "Mengajukan setelan batas waktu pelaporan kritis", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("LabCriticalSla", "Update")]
        public Task<IActionResult> Propose(
            [FromBody] ProposeLabCriticalSlaVersionRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.ProposeAsync(request, cancellationToken),
                "Pengajuan setelan batas waktu kritis berhasil dibuat.",
                StatusCodes.Status201Created);

        // Ditolak 403 bila yang memutuskan adalah pengusulnya sendiri (VAL-33).
        [HttpPost("{id:guid}/approve")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalSlaVersionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Approve", "Decide Lab Critical Sla", Description = "Menyetujui setelan batas waktu pelaporan kritis", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("LabCriticalBound", "Approve")]
        public Task<IActionResult> Approve(
            Guid id,
            [FromBody] DecideLabSafetyProposalRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.ApproveAsync(id, request, cancellationToken),
                "Setelan batas waktu kritis disetujui.");

        [HttpPost("{id:guid}/reject")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalSlaVersionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Approve", "Decide Lab Critical Sla", Description = "Menolak setelan batas waktu pelaporan kritis", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("LabCriticalBound", "Approve")]
        public Task<IActionResult> Reject(
            Guid id,
            [FromBody] DecideLabSafetyProposalRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.RejectAsync(id, request, cancellationToken),
                "Pengajuan setelan batas waktu kritis ditolak.");

        // Hanya pengusul yang boleh menarik (VAL-35).
        [HttpPost("{id:guid}/withdraw")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalSlaVersionResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Propose Lab Critical Sla", Description = "Menarik pengajuan setelan batas waktu", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("LabCriticalSla", "Update")]
        public Task<IActionResult> Withdraw(
            Guid id,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.WithdrawAsync(id, cancellationToken),
                "Pengajuan setelan batas waktu kritis ditarik.");

        private async Task<IActionResult> ExecuteAsync(
            Func<Task<LabCriticalSlaVersionResponse>> action,
            string successMessage,
            int successStatus = StatusCodes.Status200OK)
        {
            try
            {
                var result = await action();
                var body = ApiResponse<LabCriticalSlaVersionResponse>.Ok(result, successMessage);

                return successStatus == StatusCodes.Status200OK
                    ? Ok(body)
                    : StatusCode(successStatus, body);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound, exception.Message));
            }
            catch (LabCriticalBoundForbiddenException exception)
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse<object>.Fail(StatusCodes.Status403Forbidden, exception.Message));
            }
            catch (LabCriticalBoundConflictException exception)
            {
                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict, exception.Message));
            }
            catch (LabCriticalBoundValidationException exception)
            {
                return UnprocessableEntity(ApiResponse<object>.Fail(
                    StatusCodes.Status422UnprocessableEntity, exception.Message));
            }
        }
    }
}

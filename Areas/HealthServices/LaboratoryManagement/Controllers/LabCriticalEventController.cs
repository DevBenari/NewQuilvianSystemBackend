using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Controllers
{
    /// <summary>
    /// Kejadian kritis sesudah rilis (<c>LAB-API-v1</c> <c>r53</c> 48.2): daftar pantau, rincian,
    /// laporan baca ulang, catatan tambahan, dan WhatsApp manual (<c>LAB-DEC-177</c>, <c>328</c>,
    /// <c>332</c>, <c>333</c>).
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/laboratory-management/lab-critical-events")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_LABORATORY_MANAGEMENT",
        moduleName: "Health Service Laboratory Management",
        displayName: "Lab Critical Event",
        AreaName = "HealthServices",
        ControllerName = "LabCriticalEvent",
        Description = "Daftar pantau dan pelaporan baca ulang hasil laboratorium kritis",
        SortOrder = 31
    )]
    [Tags("Health Services / Laboratory Management / Lab Critical Event")]
    public class LabCriticalEventController : ControllerBase
    {
        private const string ResourceName = "LabCriticalEvent";

        private readonly LabCriticalEventService _service;
        private readonly AccessPermissionService _permissions;

        public LabCriticalEventController(
            LabCriticalEventService service,
            AccessPermissionService permissions)
        {
            _service = service;
            _permissions = permissions;
        }

        // Pilihan disiplin, keadaan, urutan, ukuran halaman, sarana pelaporan. Tidak menyentuh database.
        [HttpGet("filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalEventFilterMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Lab Critical Event", Description = "Melihat pilihan penyaring daftar pantau kejadian kritis", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(ResourceName, "Read")]
        public IActionResult GetFilterMetadata()
        {
            return Ok(ApiResponse<LabCriticalEventFilterMetadataResponse>.Ok(
                _service.GetFilterMetadata(), "Metadata penyaring kejadian kritis berhasil diambil."));
        }

        // Hitungan kejadian belum tuntas per disiplin.
        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalEventSummaryResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Lab Critical Event", Description = "Melihat rekap kejadian kritis per disiplin", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(ResourceName, "Read")]
        public async Task<IActionResult> GetSummary(
            [FromQuery] LabDiscipline? discipline,
            CancellationToken cancellationToken = default)
        {
            var result = await _service.GetSummaryAsync(discipline, cancellationToken);

            return Ok(ApiResponse<LabCriticalEventSummaryResponse>.Ok(
                result, "Rekap kejadian kritis berhasil diambil."));
        }

        // Daftar pantau; bawaan hanya yang belum tuntas, paling lama dibuka di atas. Tanpa nilai kritis.
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<LabCriticalEventListItemResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Lab Critical Event", Description = "Melihat daftar pantau kejadian kritis", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(ResourceName, "Read")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] LabCriticalEventPagedQuery query,
            CancellationToken cancellationToken = default)
        {
            var result = await _service.GetPagedAsync(query, cancellationToken);

            return Ok(ApiResponse<PagedResult<LabCriticalEventListItemResponse>>.Ok(
                result, "Daftar pantau kejadian kritis berhasil diambil."));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalEventDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Lab Critical Event", Description = "Melihat rincian kejadian kritis", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(ResourceName, "Read")]
        public async Task<IActionResult> GetById(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var canReport = await CanReportAsync();

            return await ExecuteAsync(
                () => _service.GetDetailAsync(id, canReport, cancellationToken),
                "Rincian kejadian kritis berhasil diambil.");
        }

        [HttpGet("by-order/{labOrderId:guid}")]
        [ProducesResponseType(typeof(ApiResponse<List<LabCriticalEventDetailResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Lab Critical Event", Description = "Melihat seluruh kejadian kritis satu pesanan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission(ResourceName, "Read")]
        public async Task<IActionResult> GetByOrder(
            Guid labOrderId,
            CancellationToken cancellationToken = default)
        {
            var canReport = await CanReportAsync();

            return await ExecuteAsync(
                () => _service.GetByOrderAsync(labOrderId, canReport, cancellationToken),
                "Kejadian kritis pesanan berhasil diambil.");
        }

        // Penerima utama kejadian lebih dulu, lalu dokter kunjungan/jaga/aktif; bernomor WhatsApp bila ada.
        [HttpGet("{id:guid}/recipient-options")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalRecipientOptionsResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Report", "Report Lab Critical Event", Description = "Mencatat laporan baca ulang hasil kritis", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission(ResourceName, "Report")]
        public Task<IActionResult> GetRecipientOptions(
            Guid id,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.GetRecipientOptionsAsync(id, cancellationToken),
                "Pilihan penerima laporan berhasil diambil.");

        // Pelapor = akun login. Menuntaskan kejadian ini dan additionalEventIds sepesanan.
        [HttpPost("{id:guid}/read-back-report")]
        [ProducesResponseType(typeof(ApiResponse<List<LabCriticalEventDetailResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Report", "Report Lab Critical Event", Description = "Mencatat laporan baca ulang hasil kritis", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission(ResourceName, "Report")]
        public Task<IActionResult> RecordReadBack(
            Guid id,
            [FromBody] RecordLabCriticalReadBackRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.RecordReadBackAsync(id, request, cancellationToken),
                "Laporan baca ulang hasil kritis berhasil dicatat.");

        // Laporan tidak pernah diubah; perbaikan dicatat sebagai catatan tambahan.
        [HttpPost("{id:guid}/read-back-report/addenda")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalEventDetailResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Report", "Report Lab Critical Event", Description = "Menambah catatan tambahan laporan baca ulang", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission(ResourceName, "Report")]
        public Task<IActionResult> AddAddendum(
            Guid id,
            [FromBody] AddLabCriticalReadBackAddendumRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.AddAddendumAsync(id, request, cancellationToken),
                "Catatan tambahan laporan baca ulang berhasil dicatat.",
                StatusCodes.Status201Created);

        // Teks hanya menyebut nomor order — tanpa nama pasien, pemeriksaan, nilai, maupun diagnosis.
        [HttpGet("{id:guid}/whatsapp-preparation")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalWhatsAppPreparationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Report", "Report Lab Critical Event", Description = "Menyiapkan WhatsApp manual hasil kritis", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission(ResourceName, "Report")]
        public Task<IActionResult> PrepareWhatsApp(
            Guid id,
            [FromQuery] Guid? doctorId,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.PrepareWhatsAppAsync(id, doctorId, cancellationToken),
                "Bahan WhatsApp berhasil disiapkan.");

        // Mencatat hasil WhatsApp manual; tidak menuntaskan kejadian.
        [HttpPost("{id:guid}/whatsapp-attempts")]
        [ProducesResponseType(typeof(ApiResponse<LabCriticalEventDetailResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Report", "Report Lab Critical Event", Description = "Mencatat hasil WhatsApp manual hasil kritis", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission(ResourceName, "Report")]
        public Task<IActionResult> RecordWhatsAppAttempt(
            Guid id,
            [FromBody] RecordLabCriticalWhatsAppAttemptRequest request,
            CancellationToken cancellationToken = default) =>
            ExecuteAsync(
                () => _service.RecordWhatsAppAttemptAsync(id, request, cancellationToken),
                "Percobaan WhatsApp berhasil dicatat.",
                StatusCodes.Status201Created);

        private Task<bool> CanReportAsync() =>
            _permissions.HasAccessAsync(User, ResourceName, "Report");

        private async Task<IActionResult> ExecuteAsync<T>(
            Func<Task<T>> action,
            string successMessage,
            int successStatus = StatusCodes.Status200OK)
        {
            try
            {
                var result = await action();
                var body = ApiResponse<T>.Ok(result, successMessage);

                return successStatus == StatusCodes.Status200OK
                    ? Ok(body)
                    : StatusCode(successStatus, body);
            }
            catch (KeyNotFoundException exception)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
            }
            catch (LabCriticalEventForbiddenException exception)
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse<object>.Fail(StatusCodes.Status403Forbidden, exception.Message));
            }
            catch (LabCriticalEventConflictException exception)
            {
                return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
            }
            catch (LabCriticalEventValidationException exception)
            {
                return UnprocessableEntity(ApiResponse<object>.Fail(
                    StatusCodes.Status422UnprocessableEntity, exception.Message));
            }
        }
    }
}

using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/emergency-installation-management/pre-arrival-reservations")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_EMERGENCY_INSTALLATION_MANAGEMENT",
        moduleName: "Health Service Emergency Installation Management",
        displayName: "Emergency Pre-Arrival Reservation",
        AreaName = "HealthServices",
        ControllerName = "EmergencyPreArrivalReservation",
        Description = "Mengelola reservasi pra-kedatangan dan penjemputan ambulans pasien prioritas IGD",
        SortOrder = 14
    )]
    [Tags("Health Services / Emergency Installation Management / Emergency Pre-Arrival Reservation")]
    public class EmergencyPreArrivalReservationController : ControllerBase
    {
        private const string LogCategory = "HealthServices.EmergencyInstallation";
        private const string NamaController = "EmergencyPreArrivalReservation";

        private readonly ApplicationDbContext _dbContext;
        private readonly EmergencyPreArrivalReservationService _service;
        private readonly LoggerService _loggerService;
        private readonly BillingAmbulanceChargeService _ambulanceChargeService;
        private readonly BillingAmbulanceCoverageHintService _ambulanceCoverageHintService;

        public EmergencyPreArrivalReservationController(
            ApplicationDbContext dbContext,
            EmergencyPreArrivalReservationService service,
            LoggerService loggerService,
            BillingAmbulanceChargeService ambulanceChargeService,
            BillingAmbulanceCoverageHintService ambulanceCoverageHintService)
        {
            _dbContext = dbContext;
            _service = service;
            _loggerService = loggerService;
            _ambulanceChargeService = ambulanceChargeService;
            _ambulanceCoverageHintService = ambulanceCoverageHintService;
        }

        // Pilihan form ambulans (jenis layanan, kategori jarak, tarif aktif dari Master Tarif). Memakai service Billing yang sama
        // dengan Menu Pembayaran, tetapi dibuka lewat izin Pre-Arrival agar petugas IGD tidak butuh izin Billing hanya untuk melihat tarif.
        [HttpGet("ambulance-options")]
        [ProducesResponseType(typeof(ApiResponse<AmbulanceChargeOptionsResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Emergency Pre-Arrival Reservation", Description = "Melihat data reservasi pra-kedatangan IGD", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("EmergencyPreArrivalReservation", "Read")]
        public async Task<IActionResult> GetAmbulanceOptions(CancellationToken cancellationToken = default)
        {
            var result = await _ambulanceChargeService.GetOptionsAsync(cancellationToken);
            return Ok(ApiResponse<AmbulanceChargeOptionsResponse>.Ok(
                result, "Pilihan biaya ambulans berhasil diambil."));
        }

        // Petunjuk apakah biaya ambulans kemungkinan ditanggung asuransi pasien. BACA-SAJA dan informasi saja: belum ada kunjungan,
        // jadi penanggung final belum ditetapkan dan tidak ada invoice/charge yang dibuat. Memakai kartu asuransi aktif pasien,
        // aturan tanggungan, kontrak harga, dan pengaturan kategori ambulans. Respons tidak memuat nomor polis atau kartu.
        [HttpGet("ambulance-insurance-hint")]
        [ProducesResponseType(typeof(ApiResponse<AmbulanceCoverageHintResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [AccessAction("Read", "Read Emergency Pre-Arrival Reservation", Description = "Melihat data reservasi pra-kedatangan IGD", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("EmergencyPreArrivalReservation", "Read")]
        public async Task<IActionResult> GetAmbulanceInsuranceHint(
            [FromQuery] Guid patientId,
            [FromQuery] Guid tariffId,
            [FromQuery] DateTime? serviceDate = null,
            CancellationToken cancellationToken = default)
        {
            if (patientId == Guid.Empty)
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Pasien wajib dipilih untuk melihat petunjuk asuransi."));
            if (tariffId == Guid.Empty)
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Tarif ambulans wajib dipilih untuk melihat petunjuk asuransi."));

            var result = await _ambulanceCoverageHintService.GetForPatientAsync(patientId, tariffId, serviceDate, cancellationToken);
            return Ok(ApiResponse<AmbulanceCoverageHintResponse>.Ok(
                result, "Petunjuk asuransi biaya ambulans berhasil diambil."));
        }

        [HttpGet("filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<EmergencyPreArrivalReservationFilterMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Emergency Pre-Arrival Reservation", Description = "Melihat metadata filter reservasi pra-kedatangan IGD", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("EmergencyPreArrivalReservation", "Read")]
        public IActionResult GetFilterMetadata()
        {
            var result = new EmergencyPreArrivalReservationFilterMetadataResponse
            {
                DefaultFilter = new EmergencyPreArrivalReservationDefaultFilterResponse(),
                PageSizeOptions = new List<int> { 10, 20, 50, 100 },
                SortableFields = new List<string> { "estimatedarrivaldatetime", "createdatetime" }
            };

            return Ok(ApiResponse<EmergencyPreArrivalReservationFilterMetadataResponse>.Ok(result, "Metadata filter reservasi pra-kedatangan IGD berhasil diambil."));
        }

        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<EmergencyPreArrivalReservationSummaryResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Emergency Pre-Arrival Reservation", Description = "Melihat ringkasan reservasi pra-kedatangan IGD", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("EmergencyPreArrivalReservation", "Read")]
        public async Task<IActionResult> GetSummary(CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Set<EmgPreArrivalReservation>().AsNoTracking().Where(x => !x.IsDelete);

            var summary = new EmergencyPreArrivalReservationSummaryResponse
            {
                TotalReservation = await query.CountAsync(cancellationToken),
                IncomingReservation = await query.CountAsync(x => x.Status == EmergencyPreArrivalStatus.PendingArrival, cancellationToken),
                CheckedInReservation = await query.CountAsync(x => x.Status == EmergencyPreArrivalStatus.Arrived, cancellationToken),
                CancelledReservation = await query.CountAsync(x => x.Status == EmergencyPreArrivalStatus.Cancelled, cancellationToken),
                ExpiredReservation = 0
            };

            return Ok(ApiResponse<EmergencyPreArrivalReservationSummaryResponse>.Ok(summary, "Ringkasan reservasi pra-kedatangan IGD berhasil diambil."));
        }

        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<List<EmergencyPreArrivalReservationOptionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Emergency Pre-Arrival Reservation Options", Description = "Melihat pilihan reservasi pra-kedatangan IGD", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("EmergencyPreArrivalReservation", "Read")]
        public async Task<IActionResult> GetOptions(
            [FromQuery] string? search = null,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.Set<EmgPreArrivalReservation>().AsNoTracking()
                .Include(x => x.Patient)
                .Where(x => !x.IsDelete);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(x => x.ReservationNumber.ToLower().Contains(keyword)
                    || x.CallerName.ToLower().Contains(keyword)
                    || (x.Patient != null && x.Patient.FullName.ToLower().Contains(keyword)));
            }

            var items = await query.OrderByDescending(x => x.EstimatedArrivalDateTime)
                .Take(100)
                .Select(x => new EmergencyPreArrivalReservationOptionResponse
                {
                    Id = x.Id,
                    ReservationNumber = x.ReservationNumber,
                    PatientName = x.Patient != null ? x.Patient.FullName : x.CallerName,
                    Status = x.Status,
                    EstimatedArrivalDateTime = x.EstimatedArrivalDateTime
                })
                .ToListAsync(cancellationToken);

            return Ok(ApiResponse<List<EmergencyPreArrivalReservationOptionResponse>>.Ok(items, "Pilihan reservasi pra-kedatangan IGD berhasil diambil."));
        }
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<EmergencyPreArrivalReservationResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Emergency Pre-Arrival Reservation", Description = "Melihat data reservasi pra-kedatangan IGD", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("EmergencyPreArrivalReservation", "Read")]
        public async Task<IActionResult> GetAll(
            [FromQuery] string? search,
            [FromQuery] EmergencyPreArrivalStatus? status,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken cancellationToken = default)
        {
            var data = await _service.GetListAsync(search, status, fromDate, toDate, page, pageSize, cancellationToken);
            return Ok(ApiResponse<PagedResult<EmergencyPreArrivalReservationResponse>>.Ok(
                data, "Daftar reservasi pra-kedatangan IGD berhasil diambil."));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<EmergencyPreArrivalReservationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Emergency Pre-Arrival Reservation", Description = "Melihat data reservasi pra-kedatangan IGD", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("EmergencyPreArrivalReservation", "Read")]
        public async Task<IActionResult> GetById(
            [FromRoute] Guid id,
            CancellationToken cancellationToken = default)
        {
            var data = await _service.GetDetailAsync(id, cancellationToken);
            if (data == null)
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound, "Reservasi pra-kedatangan tidak ditemukan."));

            return Ok(ApiResponse<EmergencyPreArrivalReservationResponse>.Ok(
                data, "Detail reservasi pra-kedatangan berhasil diambil."));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<EmergencyPreArrivalReservationResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [AccessAction("Create", "Create Emergency Pre-Arrival Reservation", Description = "Membuat reservasi pra-kedatangan IGD", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("EmergencyPreArrivalReservation", "Create")]
        public async Task<IActionResult> Create(
            [FromBody] CreateEmergencyPreArrivalReservationRequest request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = GetCurrentUserId();
            var hasil = await _service.CreateReservationAsync(request, actorUserId, cancellationToken);

            if (!hasil.Berhasil)
                return StatusCode(hasil.StatusCode, ApiResponse<object>.Fail(hasil.StatusCode, hasil.Penolakan!));

            await _loggerService.InfoAsync(
                LogCategory,
                "EmergencyPreArrivalReservation.Create",
                "Membuat data reservasi pra-kedatangan IGD.",
                new { EntityId = hasil.Data!.Id, Controller = NamaController, Action = "Create", hasil.Data.ReservationNumber }
            );

            return CreatedAtAction(
                nameof(GetById),
                new { id = hasil.Data.Id },
                ApiResponse<EmergencyPreArrivalReservationResponse>.Ok(hasil.Data, "Reservasi pra-kedatangan IGD berhasil dibuat."));
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<EmergencyPreArrivalReservationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update Emergency Pre-Arrival Reservation", Description = "Mengubah data reservasi pra-kedatangan IGD", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("EmergencyPreArrivalReservation", "Update")]
        public async Task<IActionResult> Update(
            [FromRoute] Guid id,
            [FromBody] UpdateEmergencyPreArrivalReservationRequest request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = GetCurrentUserId();
            var hasil = await _service.UpdateReservationAsync(id, request, actorUserId, cancellationToken);

            if (!hasil.Berhasil)
                return StatusCode(hasil.StatusCode, ApiResponse<object>.Fail(hasil.StatusCode, hasil.Penolakan!));

            await _loggerService.InfoAsync(
                LogCategory,
                "EmergencyPreArrivalReservation.Update",
                "Memperbarui data reservasi pra-kedatangan IGD.",
                new { EntityId = id, Controller = NamaController, Action = "Update" }
            );

            return Ok(ApiResponse<EmergencyPreArrivalReservationResponse>.Ok(
                hasil.Data!, "Reservasi pra-kedatangan IGD berhasil diperbarui."));
        }

        [HttpPost("{id:guid}/cancel")]
        [ProducesResponseType(typeof(ApiResponse<EmergencyPreArrivalReservationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update Emergency Pre-Arrival Reservation", Description = "Mengubah data reservasi pra-kedatangan IGD", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("EmergencyPreArrivalReservation", "Update")]
        public async Task<IActionResult> Cancel(
            [FromRoute] Guid id,
            [FromBody] CancelEmergencyPreArrivalReservationRequest request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = GetCurrentUserId();
            var hasil = await _service.CancelReservationAsync(id, request, actorUserId, cancellationToken);

            if (!hasil.Berhasil)
                return StatusCode(hasil.StatusCode, ApiResponse<object>.Fail(hasil.StatusCode, hasil.Penolakan!));

            await _loggerService.InfoAsync(
                LogCategory,
                "EmergencyPreArrivalReservation.Cancel",
                "Membatalkan reservasi pra-kedatangan IGD.",
                new { EntityId = id, Controller = NamaController, Action = "Cancel", request.CancellationReason }
            );

            return Ok(ApiResponse<EmergencyPreArrivalReservationResponse>.Ok(
                hasil.Data!, "Reservasi pra-kedatangan IGD berhasil dibatalkan."));
        }

        [HttpPost("{id:guid}/check-in")]
        [ProducesResponseType(typeof(ApiResponse<EmergencyPreArrivalReservationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Emergency Pre-Arrival Reservation", Description = "Mengubah data reservasi pra-kedatangan IGD", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("EmergencyPreArrivalReservation", "Update")]
        public async Task<IActionResult> CheckIn(
            [FromRoute] Guid id,
            [FromBody] CheckInEmergencyPreArrivalReservationRequest request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = GetCurrentUserId();
            var hasil = await _service.CheckInReservationAsync(id, request, actorUserId, cancellationToken);

            if (!hasil.Berhasil)
                return StatusCode(hasil.StatusCode, ApiResponse<object>.Fail(hasil.StatusCode, hasil.Penolakan!));

            await _loggerService.InfoAsync(
                LogCategory,
                "EmergencyPreArrivalReservation.CheckIn",
                "Melakukan check-in fisik kedatangan reservasi pra-kedatangan IGD.",
                new { EntityId = id, Controller = NamaController, Action = "CheckIn", hasil.Data!.ResultEmergencyVisitId, hasil.Data.EmergencyVisitNumber }
            );

            return Ok(ApiResponse<EmergencyPreArrivalReservationResponse>.Ok(
                hasil.Data, "Check-in reservasi berhasil. Kunjungan IGD aktif telah dibuat."));
        }

        // Ulangi pengiriman biaya ambulans ke Billing untuk reservasi yang sudah check-in tetapi handoff-nya gagal / belum terkirim.
        // Idempoten: kunci idempotensi tersimpan di rencana, jadi pengulangan tidak membuat charge ganda.
        [HttpPost("{id:guid}/ambulance-billing/retry")]
        [ProducesResponseType(typeof(ApiResponse<RetryAmbulanceBillingResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Update", "Update Emergency Pre-Arrival Reservation", Description = "Mengubah data reservasi pra-kedatangan IGD", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("EmergencyPreArrivalReservation", "Update")]
        public async Task<IActionResult> RetryAmbulanceBilling(
            [FromRoute] Guid id,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = GetCurrentUserId();
            var outcome = await _service.RetryAmbulanceBillingAsync(id, actorUserId, cancellationToken);

            await _loggerService.InfoAsync(
                LogCategory,
                "EmergencyPreArrivalReservation.RetryAmbulanceBilling",
                "Mengulang pengiriman biaya ambulans reservasi pra-kedatangan ke Billing.",
                new { EntityId = id, Controller = NamaController, Action = "RetryAmbulanceBilling", outcome.Succeeded, outcome.StatusCode }
            );

            // 404/409 berarti permintaan tidak bisa diproses sama sekali (tidak ada reservasi/rencana atau status tidak mengizinkan).
            if (!outcome.Succeeded
                && (outcome.StatusCode == StatusCodes.Status404NotFound || outcome.StatusCode == StatusCodes.Status409Conflict))
            {
                return StatusCode(outcome.StatusCode, ApiResponse<object>.Fail(outcome.StatusCode, outcome.Message ?? "Permintaan tidak dapat diproses."));
            }

            var detail = await _service.GetDetailAsync(id, cancellationToken);
            if (detail == null)
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Reservasi pra-kedatangan tidak ditemukan."));

            // Kegagalan Billing (mis. tarif nonaktif, encounter tidak valid) dikembalikan sebagai 200 + Succeeded=false supaya layar
            // bisa menampilkan status "Gagal Sinkronisasi" terbaru beserta alasannya tanpa memperlakukannya sebagai error jaringan.
            return Ok(ApiResponse<RetryAmbulanceBillingResponse>.Ok(
                new RetryAmbulanceBillingResponse
                {
                    Reservation = detail,
                    Succeeded = outcome.Succeeded,
                    Message = outcome.Message
                },
                outcome.Succeeded ? "Biaya ambulans berhasil dikirim ke Billing." : "Biaya ambulans belum berhasil dikirim ke Billing."));
        }

        // Melepas rencana biaya ambulans yang belum masuk Billing (mis. gagal sinkronisasi atau perlu penagihan manual).
        // Tidak menyentuh item invoice yang sudah posted: koreksi biaya posted hanya lewat jalur resmi di Billing.
        [HttpPost("{id:guid}/ambulance-billing/release")]
        [ProducesResponseType(typeof(ApiResponse<EmergencyPreArrivalReservationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Emergency Pre-Arrival Reservation", Description = "Mengubah data reservasi pra-kedatangan IGD", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("EmergencyPreArrivalReservation", "Update")]
        public async Task<IActionResult> ReleaseAmbulanceBilling(
            [FromRoute] Guid id,
            [FromBody] ReleaseAmbulanceBillingRequest request,
            CancellationToken cancellationToken = default)
        {
            var actorUserId = GetCurrentUserId();
            var outcome = await _service.ReleaseAmbulanceBillingAsync(id, request.Reason, actorUserId, cancellationToken);

            if (!outcome.Succeeded)
                return StatusCode(outcome.StatusCode, ApiResponse<object>.Fail(outcome.StatusCode, outcome.Message ?? "Permintaan tidak dapat diproses."));

            // Alasan tidak dicatat di log umum; alasan tersimpan pada rencana dan audit service. Alamat pasien tidak pernah dicatat.
            await _loggerService.InfoAsync(
                LogCategory,
                "EmergencyPreArrivalReservation.ReleaseAmbulanceBilling",
                "Melepas rencana biaya ambulans reservasi pra-kedatangan.",
                new { EntityId = id, Controller = NamaController, Action = "ReleaseAmbulanceBilling" }
            );

            var detail = await _service.GetDetailAsync(id, cancellationToken);
            if (detail == null)
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Reservasi pra-kedatangan tidak ditemukan."));

            return Ok(ApiResponse<EmergencyPreArrivalReservationResponse>.Ok(
                detail, outcome.Message ?? "Rencana biaya ambulans dilepas."));
        }

        private Guid GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(claim, out var userId) ? userId : Guid.Empty;
        }
    }
}

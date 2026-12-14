using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Controllers
{
    /// <summary>
    /// Controller ACC dokter atas draf hasil jasa medis dan sanggahannya.
    /// Arketipe: Transaksi (aggregate ber-lifecycle) dengan dua sisi: dokter ("my-reviews") dan petugas ("reviews", "disputes", "periods/...").
    ///
    /// CATATAN PENTING:
    /// 1. Identitas dokter diturunkan di backend (klaim atau tabel Users) lewat MedicalFeeAccessGuard; tidak pernah dari parameter FE.
    ///    Izin di controller ini TIDAK menjadikan pemegangnya "tanpa batas" pada MedicalFeeAccessGuard.
    /// 2. Dokter hanya dapat menyetujui atau menyanggah draf miliknya; review milik orang lain dijawab 404.
    /// 3. Dimensi status review terpisah dari status periode dan status hasil jasa; endpoint ini tidak mengubah keduanya.
    /// 4. Tidak ada persetujuan otomatis dan tidak ada notifikasi; keterlambatan hanya ditampilkan pada layar petugas.
    /// </summary>
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/medical-fee-management/doctor-reviews")]
    [AccessController(
        moduleCode: "MEDICAL_FEE_MANAGEMENT",
        moduleName: "Medical Fee Management",
        displayName: "Medical Fee Doctor Review",
        AreaName = "HealthServices",
        ControllerName = "MedicalFeeDoctorReviews",
        Description = "ACC dokter atas draf hasil jasa medis, sanggahan, pengecualian ACC, dan pemantauan keterlambatan",
        SortOrder = 7
    )]
    [Tags("Health Services / Medical Fee Management / Doctor Reviews")]
    public class MedicalFeeDoctorReviewsController : ControllerBase
    {
        private const string LogCategory = "HealthServices.MedicalFeeManagement.FeeCalculation.DoctorReview";

        private readonly MedicalFeeDoctorReviewService _reviewService;
        private readonly MedicalFeeAccessGuard _accessGuard;
        private readonly LoggerService _loggerService;

        public MedicalFeeDoctorReviewsController(
            MedicalFeeDoctorReviewService reviewService,
            MedicalFeeAccessGuard accessGuard,
            LoggerService loggerService)
        {
            _reviewService = reviewService;
            _accessGuard = accessGuard;
            _loggerService = loggerService;
        }

        // =====================================================================
        // Metadata
        // =====================================================================

        /// <summary>Opsi status review, status sanggahan, dan jenis penyelesaian sanggahan.</summary>
        [HttpGet("filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<DoctorReviewMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Medical Fee Doctor Review Metadata", Description = "Melihat opsi status review dan sanggahan dokter", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("MedicalFeeDoctorReviews", AccessTypes.Read)]
        public IActionResult GetMetadata()
        {
            return Ok(ApiResponse<DoctorReviewMetadataResponse>.Ok(_reviewService.GetMetadata(), "Metadata review dokter berhasil diambil."));
        }

        // =====================================================================
        // Sisi dokter
        // =====================================================================

        /// <summary>Daftar draf hasil jasa milik dokter yang sedang masuk (versi berlaku).</summary>
        [HttpGet("my-reviews")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<DoctorReviewItemResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [AccessAction("ViewMine", "View My Medical Fee Reviews", Description = "Dokter melihat draf hasil jasa miliknya yang perlu di-ACC", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("MedicalFeeDoctorReviews", "ViewMine")]
        public Task<IActionResult> GetMyReviews([FromQuery] DoctorReviewPagedQuery query, CancellationToken ct = default) =>
            ExecuteAsync("GetMyReviews", "Daftar draf hasil jasa berhasil diambil.", new { query.PeriodId, query.Status },
                async actor => await _reviewService.GetMyReviewsAsync(query, actor, ct), ct);

        /// <summary>Tindakan milik dokter yang belum masuk perhitungan (terpisah dari draf jasa).</summary>
        [HttpGet("my-reviews/pending-services")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<MyPendingServiceItemResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [AccessAction("ViewMine", "View My Pending Medical Fee Services", Description = "Dokter melihat tindakannya yang belum dapat dihitung jasanya", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("MedicalFeeDoctorReviews", "ViewMine")]
        public Task<IActionResult> GetMyPendingServices([FromQuery] MyPendingServicePagedQuery query, CancellationToken ct = default) =>
            ExecuteAsync("GetMyPendingServices", "Daftar tindakan menunggu perhitungan berhasil diambil.", new { query.PageNumber },
                async actor => await _reviewService.GetMyPendingServicesAsync(query, actor, ct), ct);

        /// <summary>Detail satu draf milik dokter.</summary>
        [HttpGet("my-reviews/{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<DoctorReviewItemResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("ViewMine", "View My Medical Fee Review Detail", Description = "Dokter melihat detail draf hasil jasa miliknya", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("MedicalFeeDoctorReviews", "ViewMine")]
        public Task<IActionResult> GetMyReview(Guid id, CancellationToken ct = default) =>
            ExecuteAsync("GetMyReview", "Detail draf hasil jasa berhasil diambil.", new { id },
                async actor => await _reviewService.GetMyReviewAsync(id, actor, ct), ct);

        /// <summary>Riwayat keputusan (seluruh versi) atas draf milik dokter.</summary>
        [HttpGet("my-reviews/{id:guid}/events")]
        [ProducesResponseType(typeof(ApiResponse<List<DoctorReviewEventResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("ViewMine", "View My Medical Fee Review History", Description = "Dokter melihat riwayat ACC dan sanggahan atas drafnya", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("MedicalFeeDoctorReviews", "ViewMine")]
        public Task<IActionResult> GetMyReviewEvents(Guid id, CancellationToken ct = default) =>
            ExecuteAsync("GetMyReviewEvents", "Riwayat review berhasil diambil.", new { id },
                async actor => await _reviewService.GetMyReviewEventsAsync(id, actor, ct), ct);

        /// <summary>Dokter menyetujui (ACC) versi draf yang sedang berlaku.</summary>
        [HttpPost("my-reviews/{id:guid}/approval")]
        [ProducesResponseType(typeof(ApiResponse<DoctorReviewItemResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Respond", "Respond Medical Fee Review", Description = "Dokter menyetujui atau menyanggah draf hasil jasa miliknya", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("MedicalFeeDoctorReviews", "Respond")]
        public Task<IActionResult> Approve(Guid id, [FromBody] ApproveDoctorReviewRequest request, CancellationToken ct = default) =>
            ExecuteAsync("Approve", "Draf hasil jasa berhasil disetujui.", new { id },
                async actor => await _reviewService.ApproveAsync(id, request, actor, ct), ct);

        /// <summary>Dokter mengajukan sanggahan atas versi draf yang sedang berlaku (alasan wajib).</summary>
        [HttpPost("my-reviews/{id:guid}/dispute")]
        [ProducesResponseType(typeof(ApiResponse<DoctorReviewItemResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("Respond", "Respond Medical Fee Review", Description = "Dokter menyetujui atau menyanggah draf hasil jasa miliknya", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("MedicalFeeDoctorReviews", "Respond")]
        public Task<IActionResult> Dispute(Guid id, [FromBody] DisputeDoctorReviewRequest request, CancellationToken ct = default) =>
            ExecuteAsync("Dispute", "Sanggahan berhasil diajukan.", new { id },
                async actor => await _reviewService.DisputeAsync(id, request, actor, ct), ct);

        // =====================================================================
        // Sisi petugas
        // =====================================================================

        /// <summary>Monitoring ACC: seluruh review berlaku, dengan filter periode, status, penerima, dan terlambat.</summary>
        [HttpGet("reviews")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<DoctorReviewItemResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Monitor", "Monitor Medical Fee Doctor Reviews", Description = "Petugas memantau ACC dokter, sanggahan, dan keterlambatan", AccessType = AccessTypes.Read, SortOrder = 4)]
        [AccessPermission("MedicalFeeDoctorReviews", "Monitor")]
        public Task<IActionResult> GetReviews([FromQuery] DoctorReviewPagedQuery query, CancellationToken ct = default) =>
            ExecuteAsync("GetReviews", "Daftar review dokter berhasil diambil.", new { query.PeriodId, query.Status, query.OverdueOnly },
                async actor => await _reviewService.GetReviewsPagedAsync(query, actor, ct), ct);

        /// <summary>Riwayat keputusan (seluruh versi) untuk petugas.</summary>
        [HttpGet("reviews/{id:guid}/events")]
        [ProducesResponseType(typeof(ApiResponse<List<DoctorReviewEventResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Monitor", "Monitor Medical Fee Doctor Reviews", Description = "Petugas memantau ACC dokter, sanggahan, dan keterlambatan", AccessType = AccessTypes.Read, SortOrder = 4)]
        [AccessPermission("MedicalFeeDoctorReviews", "Monitor")]
        public Task<IActionResult> GetReviewEvents(Guid id, CancellationToken ct = default) =>
            ExecuteAsync("GetReviewEvents", "Riwayat review berhasil diambil.", new { id },
                async actor => await _reviewService.GetEventsAsync(id, actor, ct), ct);

        /// <summary>Gerbang periode (baca-saja): daftar penerima yang menahan verifikasi/pengesahan.</summary>
        [HttpGet("periods/{periodId:guid}/review-gate")]
        [ProducesResponseType(typeof(ApiResponse<DoctorReviewGateResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Monitor", "Monitor Medical Fee Doctor Reviews", Description = "Petugas memantau ACC dokter, sanggahan, dan keterlambatan", AccessType = AccessTypes.Read, SortOrder = 4)]
        [AccessPermission("MedicalFeeDoctorReviews", "Monitor")]
        public Task<IActionResult> GetGate(Guid periodId, CancellationToken ct = default) =>
            ExecuteAsync("GetGate", "Status gerbang ACC dokter berhasil diambil.", new { periodId },
                async actor =>
                {
                    MedicalFeeDoctorReviewService.RequireOfficer(actor);
                    return await _reviewService.EvaluateGateAsync(periodId, ct);
                }, ct);

        /// <summary>Daftar sanggahan dokter (terbuka lebih dulu).</summary>
        [HttpGet("disputes")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<DoctorDisputeItemResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Monitor", "Monitor Medical Fee Doctor Reviews", Description = "Petugas memantau ACC dokter, sanggahan, dan keterlambatan", AccessType = AccessTypes.Read, SortOrder = 4)]
        [AccessPermission("MedicalFeeDoctorReviews", "Monitor")]
        public Task<IActionResult> GetDisputes([FromQuery] DoctorDisputePagedQuery query, CancellationToken ct = default) =>
            ExecuteAsync("GetDisputes", "Daftar sanggahan berhasil diambil.", new { query.PeriodId, query.Status },
                async actor => await _reviewService.GetDisputesPagedAsync(query, actor, ct), ct);

        /// <summary>Pengaturan wajib ACC dan batas waktu untuk satu periode.</summary>
        [HttpGet("periods/{periodId:guid}/review-setting")]
        [ProducesResponseType(typeof(ApiResponse<DoctorReviewSettingResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Monitor", "Monitor Medical Fee Doctor Reviews", Description = "Petugas memantau ACC dokter, sanggahan, dan keterlambatan", AccessType = AccessTypes.Read, SortOrder = 4)]
        [AccessPermission("MedicalFeeDoctorReviews", "Monitor")]
        public Task<IActionResult> GetSetting(Guid periodId, CancellationToken ct = default) =>
            ExecuteAsync("GetSetting", "Pengaturan ACC dokter berhasil diambil.", new { periodId },
                async actor =>
                {
                    MedicalFeeDoctorReviewService.RequireOfficer(actor);
                    return await _reviewService.GetSettingAsync(periodId, ct);
                }, ct);

        /// <summary>Mengatur wajib ACC dokter dan batas waktunya untuk satu periode.</summary>
        [HttpPut("periods/{periodId:guid}/review-setting")]
        [ProducesResponseType(typeof(ApiResponse<DoctorReviewSettingResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("ManageSetting", "Manage Medical Fee Doctor Review Setting", Description = "Petugas mengatur wajib ACC dokter dan meminta ACC per periode", AccessType = AccessTypes.Update, SortOrder = 5)]
        [AccessPermission("MedicalFeeDoctorReviews", "ManageSetting")]
        public Task<IActionResult> UpsertSetting(Guid periodId, [FromBody] UpsertDoctorReviewSettingRequest request, CancellationToken ct = default) =>
            ExecuteAsync("UpsertSetting", "Pengaturan ACC dokter berhasil disimpan.", new { periodId, request.IsRequired, request.DueAt },
                async actor => await _reviewService.UpsertSettingAsync(periodId, request, actor, ct), ct);

        /// <summary>
        /// Meminta (atau memperbarui) ACC dokter untuk seluruh penerima pada periode: membuat review versi 1,
        /// atau versi baru bila nilai/rincian berubah sejak versi sebelumnya (ACC lama tidak berlaku).
        /// </summary>
        [HttpPost("periods/{periodId:guid}/review-requests")]
        [ProducesResponseType(typeof(ApiResponse<RequestDoctorReviewsResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("ManageSetting", "Manage Medical Fee Doctor Review Setting", Description = "Petugas mengatur wajib ACC dokter dan meminta ACC per periode", AccessType = AccessTypes.Update, SortOrder = 5)]
        [AccessPermission("MedicalFeeDoctorReviews", "ManageSetting")]
        public Task<IActionResult> RequestReviews(Guid periodId, CancellationToken ct = default) =>
            ExecuteAsync("RequestReviews", "Permintaan ACC dokter berhasil diproses.", new { periodId },
                async actor => await _reviewService.RequestReviewsAsync(periodId, actor, ct), ct);

        /// <summary>Menyelesaikan sanggahan (tolak dengan alasan, atau tandai sudah dikoreksi). Dokter tetap harus meninjau ulang.</summary>
        [HttpPost("disputes/{id:guid}/resolution")]
        [ProducesResponseType(typeof(ApiResponse<DoctorDisputeItemResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("ResolveDispute", "Resolve Medical Fee Doctor Dispute", Description = "Petugas menyelesaikan sanggahan dokter atas draf hasil jasa", AccessType = AccessTypes.Update, SortOrder = 6)]
        [AccessPermission("MedicalFeeDoctorReviews", "ResolveDispute")]
        public Task<IActionResult> ResolveDispute(Guid id, [FromBody] ResolveDoctorDisputeRequest request, CancellationToken ct = default) =>
            ExecuteAsync("ResolveDispute", "Sanggahan berhasil diselesaikan.", new { id, request.ResolutionType },
                async actor => await _reviewService.ResolveDisputeAsync(id, request, actor, ct), ct);

        /// <summary>Mengecualikan ACC dokter untuk versi draf yang berlaku (alasan wajib, tercatat pada riwayat).</summary>
        [HttpPost("reviews/{id:guid}/exception")]
        [ProducesResponseType(typeof(ApiResponse<DoctorReviewItemResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
        [AccessAction("GrantException", "Grant Medical Fee Doctor Review Exception", Description = "Pejabat berwenang mengecualikan ACC dokter dengan alasan tercatat", AccessType = AccessTypes.Update, SortOrder = 7)]
        [AccessPermission("MedicalFeeDoctorReviews", "GrantException")]
        public Task<IActionResult> Exempt(Guid id, [FromBody] ExemptDoctorReviewRequest request, CancellationToken ct = default) =>
            ExecuteAsync("Exempt", "ACC dokter berhasil dikecualikan.", new { id },
                async actor => await _reviewService.ExemptAsync(id, request, actor, ct), ct);

        // =====================================================================
        // Internal Helpers
        // =====================================================================

        private async Task<IActionResult> ExecuteAsync<T>(
            string action,
            string okMessage,
            object logContext,
            Func<MedicalFeeActorContext, Task<T>> work,
            CancellationToken ct)
        {
            try
            {
                var actor = await _accessGuard.ResolveActorContextAsync(User, ct);
                var result = await work(actor);
                return Ok(ApiResponse<T>.Ok(result, okMessage));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, ex.Message));
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, ApiResponse<object>.Fail(StatusCodes.Status403Forbidden, ex.Message));
            }
            catch (ArgumentException ex)
            {
                await _loggerService.WarningAsync(LogCategory, $"MedicalFeeDoctorReview.{action}", ex.Message, logContext);
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, ex.Message, ErrorDetails(ex.Message)));
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                await _loggerService.WarningAsync(LogCategory, $"MedicalFeeDoctorReview.{action}", ex.Message, logContext);
                return UnprocessableEntity(ApiResponse<object>.Fail(StatusCodes.Status422UnprocessableEntity, ex.Message, ErrorDetails(ex.Message)));
            }
        }

        /// <summary>Mengambil kode galat berawalan "MDF_..." dari pesan (format "KODE: pesan"), bila ada.</summary>
        private static object? ErrorDetails(string message)
        {
            if (!message.StartsWith("MDF_", StringComparison.Ordinal))
            {
                return null;
            }

            var separator = message.IndexOf(':');
            if (separator <= 0)
            {
                return null;
            }

            return new { errorCode = message[..separator] };
        }
    }
}

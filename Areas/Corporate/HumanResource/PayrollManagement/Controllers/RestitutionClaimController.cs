using Microsoft.AspNetCore.Authorization;
using System.Linq;
using Microsoft.AspNetCore.Http;
using QuilvianSystemBackend.Responses;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PayrollManagement.Services;
using System.Security.Claims;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Services.Security;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.PayrollManagement.Controllers
{
    [ApiController]
    [Route("api/hr-deductions")]
    [Authorize]
    [AccessController(
        moduleCode: "HUMAN_RESOURCE_PAYROLL_MANAGEMENT",
        moduleName: "Human Resource Payroll Management",
        displayName: "Klaim Restitusi Pegawai",
        AreaName = "Corporate",
        ControllerName = "RestitutionClaim",
        Description = "Klaim restitusi salah potong, persetujuan berjenjang, koreksi gaji, dan injeksi ke payroll",
        SortOrder = 40)]
    public class RestitutionClaimController : ControllerBase
    {
        private readonly IRestitutionClaimService _claimService;
        private readonly ILogger<RestitutionClaimController> _logger;
        private readonly AccessPermissionService _accessPermissionService;

        public RestitutionClaimController(
            IRestitutionClaimService claimService,
            ILogger<RestitutionClaimController> logger,
            AccessPermissionService accessPermissionService)
        {
            _claimService = claimService;
            _logger = logger;
            _accessPermissionService = accessPermissionService;
        }

        private Guid GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(claim, out var uid) && uid != Guid.Empty)
            {
                return uid;
            }

            // Tidak memakai aktor cadangan: jejak audit tanpa identitas asli lebih berbahaya
            // daripada permintaan yang ditolak.
            throw new UnauthorizedAccessException("Identitas user pada token tidak valid.");
        }

        /// <summary>MstEmployee.Id milik pengguna login dari klaim employee_id, atau null bila akun belum terhubung.</summary>
        private Guid? CurrentEmployeeId() => User.GetEmployeeId();

        private IActionResult EmployeeNotLinked() => StatusCode(StatusCodes.Status403Forbidden,
            new { message = "Akun Anda belum terhubung dengan data pegawai, sehingga klaim restitusi belum dapat diproses. Hubungi bagian SDM." });

        /// <summary>
        /// MSL-07 (18 Nov 2026): anti-persetujuan-diri ditegakkan server. Pegawai tidak boleh memutuskan klaim miliknya sendiri,
        /// dibandingkan lewat MstEmployee.Id (sebelumnya dibandingkan dengan ID akun sehingga tidak pernah cocok).
        /// </summary>
        /// <summary>
        /// PLAN-REPAIR-028 M3: keputusan pada status yang tidak sesuai (mis. review SDM sebelum atasan menyetujui) dulu menjadi
        /// 500 karena InvalidOperationException tidak ditangkap. Kini 409 dengan pesan layanan; klaim tidak ada → 404.
        /// </summary>
        private async Task<IActionResult> DecideAsync(Func<Task<RestitutionClaimResponseDto>> decide)
        {
            try
            {
                return Ok(await decide());
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, ex.Message));
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, ex.Message));
            }
        }

        private async Task<IActionResult?> RejectOwnClaimDecisionAsync(Guid claimId, CancellationToken cancellationToken)
        {
            var claim = await _claimService.GetClaimByIdAsync(claimId, cancellationToken);
            if (claim == null) return NotFound(new { message = "Berkas klaim restitusi tidak ditemukan." });

            var me = CurrentEmployeeId();
            if (me != null && claim.EmployeeId == me.Value)
            {
                return StatusCode(StatusCodes.Status403Forbidden,
                    new { message = "Anda tidak dapat memutuskan klaim restitusi milik Anda sendiri (DED-B8). Klaim ini harus diputuskan pejabat lain." });
            }

            return null;
        }

        /// <summary>
        /// Mengambil sisa kuota plafon tahunan pegawai untuk kategori tertentu (VR-DED-10, DED-W2).
        /// Tanpa <c>employeeId</c>, yang dihitung adalah kuota pegawai login. Kuota pegawai lain hanya untuk pemegang
        /// hak <c>RestitutionClaim : Read</c> (MSL-07).
        /// </summary>
        [HttpGet("claims/quota")]
        [AccessAction("ViewOwn", "Melihat Kuota Restitusi Sendiri", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("RestitutionClaim", "ViewOwn")]
        [Tags("HR Deductions - Restitution Claims")]
        public async Task<IActionResult> GetRemainingQuota(
            [FromQuery] Guid? employeeId,
            [FromQuery] string benefitCategory,
            CancellationToken cancellationToken)
        {
            var me = CurrentEmployeeId();
            var target = employeeId is { } requested && requested != Guid.Empty ? requested : me;
            if (target == null) return EmployeeNotLinked();

            if (target != me && !await _accessPermissionService.HasAccessAsync(User, "RestitutionClaim", "Read"))
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Anda hanya dapat melihat kuota restitusi milik Anda sendiri." });
            }

            var result = await _claimService.GetEmployeeRemainingQuotaAsync(target.Value, benefitCategory, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Pengajuan klaim restitusi mandiri oleh pegawai di portal ESS (filter kuitansi < 60 hari & upload nota).
        /// </summary>
        [HttpPost("claims")]
        [AccessAction("Submit", "Mengajukan Klaim Restitusi", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("RestitutionClaim", "Submit")]
        [Tags("HR Deductions - Restitution Claims")]
        public async Task<IActionResult> SubmitClaim(
            [FromBody] SubmitRestitutionClaimRequestDto request,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // MSL-07: klaim mandiri selalu atas nama pegawai login; isian employeeId lain ditolak.
            var me = CurrentEmployeeId();
            if (me == null) return EmployeeNotLinked();
            if (request.EmployeeId != Guid.Empty && request.EmployeeId != me.Value)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = "Klaim restitusi hanya dapat diajukan atas nama Anda sendiri." });
            }

            request.EmployeeId = me.Value;
            var result = await _claimService.SubmitClaimAsync(request, GetCurrentUserId(), cancellationToken);
            return CreatedAtAction(nameof(GetMyClaimById), new { id = result.Id }, result);
        }

        /// <summary>
        /// Riwayat klaim restitusi milik pegawai login (portal ESS). Cukup hak <c>RestitutionClaim : ViewOwn</c> (MSL-07).
        /// </summary>
        [HttpGet("claims/mine")]
        [AccessAction("ViewOwn", "Melihat Kuota Restitusi Sendiri", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("RestitutionClaim", "ViewOwn")]
        [Tags("HR Deductions - Restitution Claims")]
        public async Task<IActionResult> GetMyClaims(
            [FromQuery] RestitutionClaimFilterDto filter,
            CancellationToken cancellationToken)
        {
            var me = CurrentEmployeeId();
            if (me == null) return EmployeeNotLinked();

            filter.EmployeeId = me.Value;
            var result = await _claimService.GetClaimsAsync(filter, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Detail satu klaim milik pegawai login. Klaim pegawai lain dijawab "tidak ditemukan" (MSL-07).
        /// </summary>
        [HttpGet("claims/mine/{id:guid}")]
        [AccessAction("ViewOwn", "Melihat Kuota Restitusi Sendiri", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("RestitutionClaim", "ViewOwn")]
        [Tags("HR Deductions - Restitution Claims")]
        public async Task<IActionResult> GetMyClaimById(Guid id, CancellationToken cancellationToken)
        {
            var me = CurrentEmployeeId();
            if (me == null) return EmployeeNotLinked();

            var result = await _claimService.GetClaimByIdAsync(id, cancellationToken);
            if (result == null || result.EmployeeId != me.Value) return NotFound(new { message = "Berkas klaim restitusi tidak ditemukan." });
            return Ok(result);
        }

        /// <summary>
        /// Mengambil daftar klaim restitusi pegawai dengan filter kategori, status, dan cito.
        /// </summary>
        [HttpGet("claims")]
        [AccessAction("Read", "Melihat Klaim Restitusi", AccessType = AccessTypes.Read, SortOrder = 3)]
        [AccessPermission("RestitutionClaim", "Read")]
        [Tags("HR Deductions - Restitution Claims")]
        public async Task<IActionResult> GetClaims(
            [FromQuery] RestitutionClaimFilterDto filter,
            CancellationToken cancellationToken)
        {
            var result = await _claimService.GetClaimsAsync(filter, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Mengambil detail satu berkas klaim restitusi berdasarkan ID.
        /// </summary>
        [HttpGet("claims/{id:guid}")]
        [AccessAction("Read", "Melihat Klaim Restitusi", AccessType = AccessTypes.Read, SortOrder = 3)]
        [AccessPermission("RestitutionClaim", "Read")]
        [Tags("HR Deductions - Restitution Claims")]
        public async Task<IActionResult> GetClaimById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _claimService.GetClaimByIdAsync(id, cancellationToken);
            if (result == null) return NotFound(new { message = "Berkas klaim restitusi tidak ditemukan." });
            return Ok(result);
        }

        /// <summary>
        /// Persetujuan tingkat pertama oleh atasan langsung / Supervisor (DED-B8 Anti-Self-Approval).
        /// </summary>
        [HttpPost("claims/{id:guid}/approve-supervisor")]
        [AccessAction("ApproveSupervisor", "Menyetujui Restitusi (Atasan)", AccessType = AccessTypes.Update, SortOrder = 4)]
        [AccessPermission("RestitutionClaim", "ApproveSupervisor")]
        [Tags("HR Deductions - Restitution Claims")]
        public async Task<IActionResult> ApproveBySupervisor(
            Guid id,
            [FromBody] SupervisorApprovalRequestDto request,
            CancellationToken cancellationToken)
        {
            var ownClaimBlock = await RejectOwnClaimDecisionAsync(id, cancellationToken);
            if (ownClaimBlock != null) return ownClaimBlock;

            return await DecideAsync(() => _claimService.ApproveBySupervisorAsync(id, request, GetCurrentUserId(), cancellationToken));
        }

        /// <summary>
        /// Review verifikasi keabsahan nota dan dokumen medis oleh HR C&B Reviewer (Tier-2).
        /// </summary>
        [HttpPost("claims/{id:guid}/review-hr")]
        [AccessAction("ReviewHr", "Mereview Restitusi (HR)", AccessType = AccessTypes.Update, SortOrder = 5)]
        [AccessPermission("RestitutionClaim", "ReviewHr")]
        [Tags("HR Deductions - Restitution Claims")]
        public async Task<IActionResult> ReviewByHr(
            Guid id,
            [FromBody] HrReviewRequestDto request,
            CancellationToken cancellationToken)
        {
            var ownClaimBlock = await RejectOwnClaimDecisionAsync(id, cancellationToken);
            if (ownClaimBlock != null) return ownClaimBlock;

            return await DecideAsync(() => _claimService.ReviewByHrAsync(id, request, GetCurrentUserId(), cancellationToken));
        }

        /// <summary>
        /// Pengesahan final klaim oleh HR Manager (Tier-3) dan pembentukan komponen restitusi payroll.
        /// </summary>
        [HttpPost("claims/{id:guid}/approve-final")]
        [AccessAction("ApproveFinal", "Menyetujui Final Restitusi", AccessType = AccessTypes.Update, SortOrder = 6)]
        [AccessPermission("RestitutionClaim", "ApproveFinal")]
        [Tags("HR Deductions - Restitution Claims")]
        public async Task<IActionResult> FinalApprove(
            Guid id,
            [FromBody] FinalApprovalRequestDto request,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var ownClaimBlock = await RejectOwnClaimDecisionAsync(id, cancellationToken);
            if (ownClaimBlock != null) return ownClaimBlock;

            return await DecideAsync(() => _claimService.FinalApproveAsync(id, request, GetCurrentUserId(), cancellationToken));
        }

        /// <summary>
        /// Penolakan klaim restitusi dengan kewajiban alasan penolakan audit minimal 15 karakter (VR-DED-22).
        /// </summary>
        [HttpPost("claims/{id:guid}/reject")]
        [AccessAction("Reject", "Menolak Klaim Restitusi", AccessType = AccessTypes.Update, SortOrder = 7)]
        [AccessPermission("RestitutionClaim", "Reject")]
        [Tags("HR Deductions - Restitution Claims")]
        public async Task<IActionResult> RejectClaim(
            Guid id,
            [FromBody] RejectClaimRequestDto request,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var ownClaimBlock = await RejectOwnClaimDecisionAsync(id, cancellationToken);
            if (ownClaimBlock != null) return ownClaimBlock;

            return await DecideAsync(() => _claimService.RejectClaimAsync(id, request, GetCurrentUserId(), cancellationToken));
        }

        /// <summary>
        /// Menerbitkan kompensasi salah potong masa lalu tanpa revisi slip lama berstatus non-pajak (PAY-B6, DED-B4, DED-B5).
        /// </summary>
        [HttpPost("restitutions/salary-correction")]
        [AccessAction("Correct", "Mengoreksi Gaji", AccessType = AccessTypes.Update, SortOrder = 8)]
        [AccessPermission("RestitutionClaim", "Correct")]
        [Tags("HR Deductions - Restitutions")]
        public async Task<IActionResult> CreateSalaryCorrection(
            [FromBody] CreateSalaryCorrectionRequestDto request,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _claimService.CreateSalaryCorrectionAsync(request, GetCurrentUserId(), cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Investigasi keluhan salah potong gaji oleh HR Payroll Officer dan penerbitan restitusi koreksi bebas PPh 21 (BE-HRD-171, DED-B5, HRD-ASM-33).
        /// </summary>
        [HttpPost("restitutions/grievance-investigation")]
        [AccessAction("Correct", "Mengoreksi Gaji", AccessType = AccessTypes.Update, SortOrder = 8)]
        [AccessPermission("RestitutionClaim", "Correct")]
        [Tags("HR Deductions - Restitutions")]
        public async Task<IActionResult> InvestigateAndResolveSalaryGrievance(
            [FromBody] SalaryGrievanceInvestigationRequestDto request,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var result = await _claimService.InvestigateAndResolveSalaryGrievanceAsync(request, GetCurrentUserId(), cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Mengambil daftar komponen restitusi dan koreksi penggajian.
        /// </summary>
        [HttpGet("restitutions")]
        [AccessAction("Read", "Melihat Klaim Restitusi", AccessType = AccessTypes.Read, SortOrder = 3)]
        [AccessPermission("RestitutionClaim", "Read")]
        [Tags("HR Deductions - Restitutions")]
        public async Task<IActionResult> GetPayrollRestitutions(
            [FromQuery] Guid? employeeId,
            [FromQuery] Guid? targetPayrollRunId,
            [FromQuery] string? status,
            CancellationToken cancellationToken)
        {
            var result = await _claimService.GetPayrollRestitutionsAsync(employeeId, targetPayrollRunId, status, cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Injeksi otomatis seluruh komponen restitusi approved ke payroll run berjalan tgl 25 sebagai komponen non-pajak.
        /// </summary>
        [HttpPost("restitutions/inject-to-payroll/{payrollRunId:guid}")]
        [AccessAction("InjectToPayroll", "Menginjeksi Restitusi ke Payroll", AccessType = AccessTypes.Update, SortOrder = 9)]
        [AccessPermission("RestitutionClaim", "InjectToPayroll")]
        [Tags("HR Deductions - Restitutions")]
        public async Task<IActionResult> InjectApprovedRestitutions(
            Guid payrollRunId,
            CancellationToken cancellationToken)
        {
            var result = await _claimService.InjectApprovedRestitutionsToPayrollAsync(payrollRunId, GetCurrentUserId(), cancellationToken);
            return Ok(result);
        }

        /// <summary>
        /// Unggah nota/kuitansi atau resume medis klaim restitusi (MSL-15, DEC-FER-02 opsi A, 18 Nov 2026). Multipart: <c>file</c>; query <c>category</c>
        /// ("restitution-receipt", "restitution-medical-resume"). Jawaban berisi <c>key</c> yang disimpan di kolom lampiran fitur. PDF/JPG/PNG/WEBP/Word/Excel, maks 10 MB.
        /// </summary>
        [HttpPost("claims/attachments")]
        [AccessAction("Submit", "Mengajukan Klaim Restitusi", AccessType = AccessTypes.Create, SortOrder = 30)]
        [AccessPermission("RestitutionClaim", "Submit")]
        [Tags("HR Deductions - Restitution Claims")]
        [RequestSizeLimit(HrAttachmentStorage.DefaultMaximumFileSizeBytes + 1024 * 1024)]
        [ProducesResponseType(typeof(ApiResponse<HrStoredAttachment>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UploadAttachment(
            [FromForm] IFormFile file,
            [FromQuery] string? category,
            [FromServices] HrAttachmentStorage storage,
            CancellationToken cancellationToken = default)
        {
            var resolvedCategory = string.IsNullOrWhiteSpace(category) ? "restitution-receipt" : category.Trim();
            if (!new[] { "restitution-receipt", "restitution-medical-resume" }.Contains(resolvedCategory))
            {
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Jenis lampiran tidak dikenal untuk fitur ini."));
            }

            try
            {
                var stored = await storage.SaveAsync(resolvedCategory, User.GetUserId(), file, cancellationToken);
                return StatusCode(StatusCodes.Status201Created, ApiResponse<HrStoredAttachment>.Ok(stored, "Lampiran berhasil diunggah."));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, ex.Message));
            }
        }

        /// <summary>
        /// Unduh lampiran klaim restitusi (MSL-15). Boleh untuk pengunggah, atau pemegang hak Read, ApproveSupervisor, ReviewHr, ApproveFinal pada fitur ini.
        /// Lampiran milik orang lain tanpa hak dijawab 404 agar keberadaannya tidak bocor.
        /// </summary>
        [HttpGet("claims/attachments/download")]
        [AccessAction("ViewOwn", "Melihat Kuota Restitusi Sendiri", AccessType = AccessTypes.Read, SortOrder = 31)]
        [AccessPermission("RestitutionClaim", "ViewOwn")]
        [Tags("HR Deductions - Restitution Claims")]
        [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DownloadAttachment(
            [FromQuery] string key,
            [FromServices] HrAttachmentStorage storage,
            [FromServices] AccessPermissionService accessPermissionService)
        {
            var category = HrAttachmentStorage.CategoryOf(key);
            if (category == null || !new[] { "restitution-receipt", "restitution-medical-resume" }.Contains(category))
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Lampiran tidak ditemukan."));
            }

            try
            {
                var attachment = storage.Open(key, category);
                var allowed = attachment.OwnerUserId == User.GetUserId() || await accessPermissionService.HasAccessAsync(User, "RestitutionClaim", "Read") || await accessPermissionService.HasAccessAsync(User, "RestitutionClaim", "ApproveSupervisor") || await accessPermissionService.HasAccessAsync(User, "RestitutionClaim", "ReviewHr") || await accessPermissionService.HasAccessAsync(User, "RestitutionClaim", "ApproveFinal");
                if (!allowed)
                {
                    return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Lampiran tidak ditemukan."));
                }

                return PhysicalFile(attachment.PhysicalPath, attachment.ContentType, attachment.DownloadName);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, ex.Message));
            }
        }
    }
}

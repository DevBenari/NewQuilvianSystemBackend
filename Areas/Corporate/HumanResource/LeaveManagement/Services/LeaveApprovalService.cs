using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.LeaveAndOvertime.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Constants;
using QuilvianSystemBackend.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Services
{
    /// <summary>
    /// Service persetujuan cuti atasan dengan kalkulasi kuota pelayanan unit 24/7 (Safe Staffing Coverage Warning)
    /// dan pemotongan saldo (BE-HRD-124, HRD-DEC-110, HRD-DEC-111, HRD-DEC-114, VR-LEV-21, INT-HR-45, INT-HR-47).
    /// </summary>
    /// <remarks>
    /// PLAN-REPAIR-048 M7: keputusan diteruskan ke alur persetujuan resmi lewat <see cref="IWorkflowApprovalActionService"/>,
    /// sama dengan Kotak Persetujuan. Alur itu yang mengubah status cuti, memotong atau melepas saldo pegawai, dan menutup
    /// tugas penyetuju. Dulu layanan ini mengubah status sendiri dan memeriksa buku saldo lain yang kosong, sehingga
    /// menyetujui cuti tahunan selalu gagal dan menolak cuti meninggalkan saldo yang tertahan.
    /// </remarks>
    public class LeaveApprovalService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly SafeStaffingCoverageGuard _coverageGuard;
        private readonly IApprovalInboxQueryService _inboxQueryService;
        private readonly IWorkflowApprovalActionService _approvalActionService;
        private readonly ILogger<LeaveApprovalService> _logger;

        public LeaveApprovalService(
            ApplicationDbContext dbContext,
            SafeStaffingCoverageGuard coverageGuard,
            IApprovalInboxQueryService inboxQueryService,
            IWorkflowApprovalActionService approvalActionService,
            ILogger<LeaveApprovalService> logger)
        {
            _dbContext = dbContext;
            _coverageGuard = coverageGuard;
            _inboxQueryService = inboxQueryService;
            _approvalActionService = approvalActionService;
            _logger = logger;
        }

        /// <summary>
        /// Kotak masuk persetujuan cuti bawahan dengan indikator kuota pelayanan dan status surat dokter (HRD-DEC-111).
        /// </summary>
        public async Task<LeaveBalanceLedgerServiceResult<List<LeaveApprovalInboxItemDto>>> GetApprovalInboxAsync(
            Guid approverUserId,
            Guid? unitId = null,
            string? status = null,
            CancellationToken cancellationToken = default)
        {
            var targetStatuses = new List<string> { "Submitted", "WaitingApproval", "WaitingSupervisorApproval" };
            if (!string.IsNullOrWhiteSpace(status))
            {
                targetStatuses = new List<string> { status };
            }

            // PLAN-REPAIR-048 M7: hanya permohonan yang memang menunggu keputusan akun ini (termasuk sebagai pelaksana harian).
            var waitingIds = (await LoadWaitingTasksAsync(approverUserId)).Keys.ToList();

            var query = _dbContext.Set<WfpLeaveRequest>()
                .Include(r => r.WorkforceProfile)
                .Include(r => r.LeaveType)
                .Include(r => r.Department)
                .Include(r => r.OrganizationUnit)
                .Include(r => r.Attachments)
                .AsNoTracking()
                .Where(r => !r.IsDelete && waitingIds.Contains(r.Id) && targetStatuses.Contains(r.LeaveRequestStatus));

            if (unitId.HasValue && unitId.Value != Guid.Empty)
            {
                query = query.Where(r => r.OrganizationUnitId == unitId.Value || r.DepartmentId == unitId.Value);
            }

            var requests = await query
                .OrderByDescending(r => r.SubmittedAt ?? r.CreateDateTime)
                .ToListAsync(cancellationToken);

            var items = new List<LeaveApprovalInboxItemDto>();
            foreach (var r in requests)
            {
                // Evaluasi atau baca flag staffing coverage warning
                bool hasWarning = r.HasStaffingCoverageWarning;
                string? warningDetails = r.CoverageWarningDetails;

                if (!hasWarning && r.OrganizationUnitId.HasValue)
                {
                    var eval = await _coverageGuard.EvaluateLeaveRequestCoverageAsync(
                        r.WorkforceProfileId, r.StartDate, r.EndDate, cancellationToken);
                    if (eval.IsWarningTriggered)
                    {
                        hasWarning = true;
                        warningDetails = eval.AdvisoryMessage;
                    }
                }

                var activeMedicalAttachment = r.Attachments?
                    .FirstOrDefault(a => a.IsActive && !a.IsDelete && a.IsMedicalCertificate);

                items.Add(new LeaveApprovalInboxItemDto
                {
                    LeaveRequestId = r.Id,
                    RequestNumber = r.RequestNumber,
                    WorkforceProfileId = r.WorkforceProfileId,
                    EmployeeCode = r.WorkforceProfile?.ProfileCode ?? string.Empty,
                    EmployeeName = r.WorkforceProfile?.DisplayName ?? string.Empty,
                    DepartmentName = r.Department?.DepartmentName ?? string.Empty,
                    UnitName = r.OrganizationUnit?.UnitName ?? string.Empty,
                    LeaveTypeId = r.LeaveTypeId,
                    LeaveTypeCode = r.LeaveType?.LeaveTypeCode ?? string.Empty,
                    LeaveTypeName = r.LeaveType?.LeaveTypeName ?? string.Empty,
                    StartDate = r.StartDate,
                    EndDate = r.EndDate,
                    RequestedDays = r.CalculatedWorkingDays > 0 ? r.CalculatedWorkingDays : r.RequestedDays,
                    IsHalfDay = r.IsHalfDay,
                    HalfDayPeriod = r.HalfDayPeriod,
                    Reason = r.Reason,
                    Status = r.LeaveRequestStatus,
                    SubmittedAt = r.SubmittedAt ?? r.CreateDateTime,
                    HasStaffingCoverageWarning = hasWarning,
                    CoverageWarningDetails = warningDetails,
                    RequiresMedicalCertificate = r.LeaveType?.RequiresMedicalCertificate ?? false,
                    HasMedicalAttachment = activeMedicalAttachment != null,
                    IsDoctorNoteVerified = r.IsDoctorNoteVerified,
                    DoctorNoteFaskesName = r.DoctorNoteFaskesName,
                    DoctorSipNumber = r.DoctorSipNumber
                });
            }

            return LeaveBalanceLedgerServiceResult<List<LeaveApprovalInboxItemDto>>.Ok(
                items,
                $"Berhasil mengambil {items.Count} permohonan cuti pada kotak masuk persetujuan.");
        }

        /// <summary>
        /// Menyetujui permohonan cuti dengan pengecekan mitigasi perawat pengganti bila kuota warning (VR-LEV-21)
        /// dan mendebit buku besar saldo cuti secara atomik (HRD-DEC-110).
        /// </summary>
        public async Task<LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>> ApproveAsync(
            Guid requestId,
            Guid approverUserId,
            ApproveLeaveRequestCommand command,
            CancellationToken cancellationToken = default)
        {
            var request = await _dbContext.Set<WfpLeaveRequest>()
                .Include(r => r.LeaveType)
                .FirstOrDefaultAsync(r => r.Id == requestId && !r.IsDelete, cancellationToken);

            if (request == null)
            {
                return LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Fail(StatusCodes.Status404NotFound, "Permohonan cuti tidak ditemukan.");
            }

            // Pencegahan self-approval
            if (request.CreateBy == approverUserId)
            {
                return LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Fail(
                    StatusCodes.Status403Forbidden,
                    "Persetujuan mandiri dilarang. Atasan langsung wajib menyetujui cuti bawahan (VR-OT-03).");
            }

            // Evaluasi coverage kuota staf
            var eval = await _coverageGuard.EvaluateLeaveRequestCoverageAsync(
                request.WorkforceProfileId, request.StartDate, request.EndDate, cancellationToken);

            bool isWarning = request.HasStaffingCoverageWarning || eval.IsWarningTriggered;

            // Jika terpicu warning, catatan mitigasi perawat pengganti WAJIB diisi (VR-LEV-21, HRD-DEC-111)
            if (isWarning && string.IsNullOrWhiteSpace(command.MitigationNotes))
            {
                return LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Catatan mitigasi penugasan staf pengganti wajib diisi saat menyetujui cuti berperingatan kuota pelayanan (VR-LEV-21, HRD-DEC-111).");
            }

            var task = (await LoadWaitingTasksAsync(approverUserId)).GetValueOrDefault(request.Id);
            if (task == Guid.Empty)
            {
                return NotWaiting(request.LeaveRequestStatus);
            }

            var notes = string.Join(" | ", new[]
            {
                string.IsNullOrWhiteSpace(command.ApprovalNotes) ? null : command.ApprovalNotes.Trim(),
                isWarning ? $"Mitigasi staf: {command.MitigationNotes!.Trim()}" : null
            }.Where(x => x != null));
            var decision = await _approvalActionService.ApproveAsync(
                task,
                new ApproveActionRequestDto { Note = notes.Length == 0 ? null : notes },
                approverUserId,
                cancellationToken);
            if (!decision.Success)
            {
                return LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Fail(decision.StatusCode, decision.Message);
            }

            request = await _dbContext.Set<WfpLeaveRequest>().FirstAsync(r => r.Id == requestId, cancellationToken);
            await _dbContext.Entry(request).ReloadAsync(cancellationToken);
            var now = DateTime.UtcNow;
            var isApproved = request.LeaveRequestStatus == LeaveRequestValueConstants.Status.Approved;

            request.HasStaffingCoverageWarning = isWarning;
            if (isWarning)
            {
                request.CoverageWarningDetails = eval.AdvisoryMessage;
                request.CoverageMitigationNotes = command.MitigationNotes!.Trim();
            }

            // Deteksi keterlambatan approval pasca closing/cut-off payroll (25th of month) (HRD-DEC-114, LEV-W5)
            var isPendingPayroll = isApproved && now.AddHours(7).Day >= 25;
            request.IsPendingPayrollReconciliation = isPendingPayroll;
            request.UpdateBy = approverUserId;
            request.UpdateDateTime = now;

            if (isApproved)
            {
                request.SupervisorApprovedAt = now;

                // Sinkronkan status jadwal shift di Roster (INT-HR-47)
                var shiftsInRange = await _dbContext.Set<TrxShiftAssignment>()
                    .Where(s => !s.IsDelete && !s.IsCancel &&
                                s.WorkforceProfileId == request.WorkforceProfileId &&
                                s.ShiftDate >= request.StartDate &&
                                s.ShiftDate <= request.EndDate)
                    .ToListAsync(cancellationToken);

                foreach (var shift in shiftsInRange)
                {
                    shift.HasLeaveConflict = true;
                    shift.AssignmentStatus = "OnLeave";
                    shift.UpdateBy = approverUserId;
                    shift.UpdateDateTime = now;
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Permohonan cuti {RequestId} diputuskan oleh atasan {UserId}: {Status}. Mitigasi: {Mitigation}.",
                request.Id, approverUserId, request.LeaveRequestStatus, request.CoverageMitigationNotes ?? "None");

            var availableDays = request.LeaveBalanceId.HasValue
                ? await _dbContext.Set<WfpLeaveBalance>().AsNoTracking()
                    .Where(b => b.Id == request.LeaveBalanceId.Value)
                    .Select(b => (decimal?)b.AvailableDays)
                    .FirstOrDefaultAsync(cancellationToken)
                : null;

            return LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Ok(
                new LeaveApprovalResultDto
                {
                    LeaveRequestId = request.Id,
                    RequestNumber = request.RequestNumber,
                    Status = request.LeaveRequestStatus,
                    HasStaffingCoverageWarning = isWarning,
                    MitigationNotes = request.CoverageMitigationNotes,
                    BalanceRemaining = availableDays,
                    IsPendingPayrollReconciliation = isPendingPayroll,
                    ActionAt = now,
                    Message = !isApproved
                        ? "Persetujuan Anda dicatat. Permohonan cuti diteruskan ke penyetuju berikutnya."
                        : isWarning
                            ? "Permohonan cuti berhasil disetujui dengan catatan mitigasi staf pengganti."
                            : "Permohonan cuti berhasil disetujui."
                },
                "Persetujuan cuti berhasil diproses.");
        }

        /// <summary>
        /// Menolak permohonan cuti bawahan dengan alasan operasional sah.
        /// </summary>
        public async Task<LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>> RejectAsync(
            Guid requestId,
            Guid approverUserId,
            RejectLeaveRequestCommand command,
            CancellationToken cancellationToken = default)
        {
            var request = await _dbContext.Set<WfpLeaveRequest>()
                .FirstOrDefaultAsync(r => r.Id == requestId && !r.IsDelete, cancellationToken);

            if (request == null)
            {
                return LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Fail(StatusCodes.Status404NotFound, "Permohonan cuti tidak ditemukan.");
            }

            var task = (await LoadWaitingTasksAsync(approverUserId)).GetValueOrDefault(request.Id);
            if (task == Guid.Empty)
            {
                return NotWaiting(request.LeaveRequestStatus);
            }

            // Alur persetujuan mewajibkan alasan berkode. Layar ini memakai isian bebas, jadi dipakai alasan "Lainnya" dan
            // tulisan penyetuju menjadi catatannya.
            var reasonId = await _dbContext.Set<MstRejectionReason>().AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete &&
                            (x.RequestType == "LeaveRequest" || x.RequestType == LeaveRequestValueConstants.WorkflowReferenceType) &&
                            x.RejectAction == WorkflowValueConstants.RejectAction.CloseRequest)
                .OrderByDescending(x => x.ReasonName.StartsWith("Lainnya")).ThenBy(x => x.ReasonCode)
                .Select(x => (Guid?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);
            if (reasonId == null)
            {
                return LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Fail(
                    StatusCodes.Status409Conflict,
                    "Alasan penolakan cuti belum tersedia di master data alur persetujuan. Hubungi admin sistem.");
            }

            var decision = await _approvalActionService.RejectAsync(
                task,
                new RejectActionRequestDto { RejectionReasonId = reasonId, Comment = command.RejectionReason },
                approverUserId,
                cancellationToken);
            if (!decision.Success)
            {
                return LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Fail(decision.StatusCode, decision.Message);
            }

            var now = DateTime.UtcNow;
            await _dbContext.Entry(request).ReloadAsync(cancellationToken);

            _logger.LogInformation("Permohonan cuti {RequestId} ditolak oleh atasan {UserId}. Alasan: {Reason}.",
                request.Id, approverUserId, command.RejectionReason);

            return LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Ok(
                new LeaveApprovalResultDto
                {
                    LeaveRequestId = request.Id,
                    RequestNumber = request.RequestNumber,
                    Status = request.LeaveRequestStatus,
                    ActionAt = now,
                    Message = $"Permohonan cuti ditolak: {command.RejectionReason}"
                },
                "Permohonan cuti berhasil ditolak.");
        }

        /// <summary>
        /// Meminta revisi tanggal/durasi permohonan cuti kepada staf pemohon.
        /// </summary>
        public async Task<LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>> ReviseAsync(
            Guid requestId,
            Guid approverUserId,
            ReviseLeaveRequestCommand command,
            CancellationToken cancellationToken = default)
        {
            var request = await _dbContext.Set<WfpLeaveRequest>()
                .FirstOrDefaultAsync(r => r.Id == requestId && !r.IsDelete, cancellationToken);

            if (request == null)
            {
                return LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Fail(StatusCodes.Status404NotFound, "Permohonan cuti tidak ditemukan.");
            }

            var task = (await LoadWaitingTasksAsync(approverUserId)).GetValueOrDefault(request.Id);
            if (task == Guid.Empty)
            {
                return NotWaiting(request.LeaveRequestStatus);
            }

            var decision = await _approvalActionService.ReturnForRevisionAsync(
                task,
                new ReturnForRevisionRequestDto { RevisionNotes = command.RevisionNotes },
                approverUserId,
                cancellationToken);
            if (!decision.Success)
            {
                return LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Fail(decision.StatusCode, decision.Message);
            }

            var now = DateTime.UtcNow;
            await _dbContext.Entry(request).ReloadAsync(cancellationToken);

            _logger.LogInformation("Permohonan cuti {RequestId} diminta revisi oleh atasan {UserId}. Catatan: {Notes}.",
                request.Id, approverUserId, command.RevisionNotes);

            return LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Ok(
                new LeaveApprovalResultDto
                {
                    LeaveRequestId = request.Id,
                    RequestNumber = request.RequestNumber,
                    Status = request.LeaveRequestStatus,
                    ActionAt = now,
                    Message = $"Permohonan cuti dikembalikan untuk revisi: {command.RevisionNotes}"
                },
                "Permohonan cuti berhasil dikembalikan untuk revisi.");
        }

        /// <summary>Tugas persetujuan cuti yang menunggu akun ini: ID permohonan cuti → ID tahap alur persetujuan.</summary>
        private async Task<Dictionary<Guid, Guid>> LoadWaitingTasksAsync(Guid approverUserId)
        {
            var inbox = await _inboxQueryService.GetInboxAsync(
                approverUserId, null, LeaveRequestValueConstants.WorkflowReferenceType, null, null, 1, int.MaxValue);
            return (inbox.Items ?? new List<ApprovalInboxItemV2ResponseDto>())
                .GroupBy(x => x.ReferenceId)
                .ToDictionary(g => g.Key, g => g.First().StepInstanceId);
        }

        private static LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto> NotWaiting(string status) =>
            status == LeaveRequestValueConstants.Status.Submitted || status == LeaveRequestValueConstants.Status.WaitingApproval
                ? LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Fail(
                    StatusCodes.Status403Forbidden,
                    "Permohonan cuti ini menunggu keputusan penyetuju lain, bukan akun Anda.")
                : LeaveBalanceLedgerServiceResult<LeaveApprovalResultDto>.Fail(
                    StatusCodes.Status409Conflict,
                    "Permohonan cuti ini tidak lagi menunggu keputusan.");
    }
}

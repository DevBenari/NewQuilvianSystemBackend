using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services
{
    public class TrainingEnrollmentService : ITrainingEnrollmentService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TrainingEnrollmentService> _logger;

        public TrainingEnrollmentService(
            ApplicationDbContext context,
            ILogger<TrainingEnrollmentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<TrainingEnrollmentDto>> GetEnrollmentsAsync(
            Guid? sessionId,
            Guid? workforceProfileId,
            string? status,
            CancellationToken cancellationToken = default)
        {
            var query = _context.TrxTrainingEnrollmentRequests
                .AsNoTracking()
                .Include(r => r.TrainingPlan)
                .Include(r => r.TrainingSession)
                .Include(r => r.WorkforceProfile)
                .Where(r => !r.IsDelete);

            if (sessionId.HasValue)
            {
                query = query.Where(r => r.TrainingSessionId == sessionId.Value);
            }

            if (workforceProfileId.HasValue)
            {
                query = query.Where(r => r.WorkforceProfileId == workforceProfileId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(r => r.RequestStatus == status);
            }

            var enrollments = await query
                .OrderByDescending(r => r.CreateDateTime)
                .ToListAsync(cancellationToken);

            return enrollments.Select(MapToDto).ToList();
        }

        public async Task<TrainingEnrollmentDto?> GetEnrollmentByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var enrollment = await _context.TrxTrainingEnrollmentRequests
                .AsNoTracking()
                .Include(r => r.TrainingPlan)
                .Include(r => r.TrainingSession)
                .Include(r => r.WorkforceProfile)
                .FirstOrDefaultAsync(r => r.Id == id && !r.IsDelete, cancellationToken);

            return enrollment == null ? null : MapToDto(enrollment);
        }

        public async Task<TrainingEnrollmentDto> SubmitEssEnrollmentAsync(
            SubmitEnrollmentRequestDto request,
            string submittedBy,
            CancellationToken cancellationToken = default,
            Guid? submittedByUserId = null)
        {
            TrxTrainingEnrollmentRequest? rejected = null;

            // Validasi keberadaan Training Plan
            var plan = await _context.TrxTrainingPlans
                .FirstOrDefaultAsync(p => p.Id == request.TrainingPlanId && !p.IsDelete, cancellationToken);

            if (plan == null)
            {
                throw new KeyNotFoundException($"Training Plan dengan ID {request.TrainingPlanId} tidak ditemukan.");
            }

            // Jika memilih sesi tertentu, validasi kuota kapasitas (VR-TRN-07)
            if (request.TrainingSessionId.HasValue)
            {
                var session = await _context.TrxTrainingSessions
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == request.TrainingSessionId.Value && !s.IsDelete, cancellationToken);

                if (session == null)
                {
                    throw new KeyNotFoundException($"Sesi pelatihan dengan ID {request.TrainingSessionId} tidak ditemukan.");
                }

                if (session.SessionStatus != "RegistrationOpen")
                {
                    throw new InvalidOperationException($"Pendaftaran kelas {session.SessionCode} tidak sedang dibuka (status: {TrainingSessionService.StatusLabel(session.SessionStatus)}).");
                }

                if (session.RegistrationCloseAt.HasValue && DateTime.UtcNow > session.RegistrationCloseAt.Value)
                {
                    throw new InvalidOperationException($"Pendaftaran kelas {session.SessionCode} sudah ditutup {session.RegistrationCloseAt.Value.AddHours(7):dd-MM-yyyy HH:mm} WIB.");
                }

                // PLAN-REPAIR-050 M18: navigasi TrxTrainingSession.EnrollmentRequests memakai kolom bayangan TrxTrainingSessionId yang
                // selalu kosong, sehingga kuota dan pendaftaran ganda dulu tidak pernah diperiksa. Baca lewat TrainingSessionId.
                var enrollments = await _context.TrxTrainingEnrollmentRequests
                    .Where(r => r.TrainingSessionId == session.Id && !r.IsDelete)
                    .ToListAsync(cancellationToken);

                // Cegah pendaftaran ganda staf pada sesi yang sama
                if (enrollments.Any(r => r.WorkforceProfileId == request.WorkforceProfileId && r.RequestStatus != "Rejected"))
                {
                    throw new InvalidOperationException("Pegawai telah terdaftar pada sesi pelatihan ini sebelumnya.");
                }

                var registeredCount = enrollments.Count(r => TrainingSessionService.SeatHoldingStatuses.Contains(r.RequestStatus));

                if (registeredCount >= session.Capacity)
                {
                    throw new InvalidOperationException(
                        $"Kuota kelas pelatihan {session.SessionCode} telah penuh ({registeredCount}/{session.Capacity} peserta) (VR-TRN-07). Silakan pilih sesi lainnya.");
                }

                rejected = enrollments.FirstOrDefault(r => r.WorkforceProfileId == request.WorkforceProfileId);
            }

            if (rejected != null)
            {
                // PLAN-REPAIR-050 M13: satu pegawai satu baris per sesi (indeks unik), jadi pendaftaran yang ditolak dibuka kembali.
                rejected.RequestStatus = "PendingSupervisor";
                rejected.DevelopmentNeed = request.DevelopmentNeed.Trim();
                rejected.RequestReason = request.RequestReason.Trim();
                rejected.AttachmentPath = request.AttachmentPath ?? rejected.AttachmentPath;
                rejected.RequestDate = DateTime.UtcNow;
                rejected.SubmittedAt = DateTime.UtcNow;
                rejected.SubmittedByUserId = submittedByUserId;
                rejected.ManagerActionNote = string.IsNullOrWhiteSpace(rejected.ManagerActionNote)
                    ? null
                    : Fit($"Penolakan sebelumnya: {rejected.ManagerActionNote}");
                rejected.ManagerActionAt = null;
                rejected.ManagerActionByUserId = null;
                rejected.UpdateDateTime = DateTime.UtcNow;
                await _context.SaveChangesAsync(cancellationToken);
                return MapToDto(rejected);
            }

            var currentYear = DateTime.UtcNow.Year;
            var countThisYear = await _context.TrxTrainingEnrollmentRequests
                .IgnoreQueryFilters()
                .CountAsync(r => r.RequestDate.Year == currentYear, cancellationToken);

            var requestNumber = $"ENR-TRN-{currentYear}-{(countThisYear + 1):D5}";

            var entity = new TrxTrainingEnrollmentRequest
            {
                Id = Guid.NewGuid(),
                TrainingPlanId = request.TrainingPlanId,
                TrainingSessionId = request.TrainingSessionId,
                WorkforceProfileId = request.WorkforceProfileId,
                EmployeeId = request.EmployeeId,
                RequestNumber = requestNumber,
                RequestDate = DateTime.UtcNow,
                EnrollmentType = string.IsNullOrWhiteSpace(request.EnrollmentType) ? "Internal" : request.EnrollmentType,
                RequestStatus = "PendingSupervisor",
                DevelopmentNeed = request.DevelopmentNeed.Trim(),
                RequestReason = request.RequestReason.Trim(),
                ExternalProviderName = request.ExternalProviderName,
                ExternalTrainingName = request.ExternalTrainingName,
                ExternalStartDate = request.ExternalStartDate,
                ExternalEndDate = request.ExternalEndDate,
                RequestedCost = request.RequestedCost,
                CurrencyCode = string.IsNullOrWhiteSpace(request.CurrencyCode) ? "IDR" : request.CurrencyCode,
                AttachmentPath = request.AttachmentPath,
                SubmittedAt = DateTime.UtcNow,
                SubmittedByUserId = submittedByUserId,
                IsActive = true,
                CreateDateTime = DateTime.UtcNow
            };

            _context.TrxTrainingEnrollmentRequests.Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Permohonan pendaftaran diklat via ESS berhasil diajukan: {RequestNumber} oleh {SubmittedBy}",
                entity.RequestNumber, submittedBy);

            return MapToDto(entity);
        }

        /// <summary>
        /// PLANNING_PENGEMBANGAN_KINERJA_SISA_GO_LIVE S1: pendaftaran bawahan langsung (penugasan atasan aktif)
        /// yang menunggu persetujuan atasan.
        /// </summary>
        public async Task<List<TrainingEnrollmentDto>> GetTeamPendingEnrollmentsAsync(Guid managerProfileId, CancellationToken cancellationToken = default)
        {
            var today = DateTime.UtcNow.Date;
            var reportIds = await _context.WfpManagerAssignments
                .AsNoTracking()
                .Where(x => x.ManagerWorkforceProfileId == managerProfileId &&
                            x.IsActive &&
                            !x.IsDelete &&
                            x.EffectiveStartDate <= today &&
                            (x.EffectiveEndDate == null || x.EffectiveEndDate >= today))
                .Select(x => x.WorkforceProfileId)
                .Distinct()
                .ToListAsync(cancellationToken);
            if (reportIds.Count == 0) return new List<TrainingEnrollmentDto>();

            var enrollments = await _context.TrxTrainingEnrollmentRequests
                .AsNoTracking()
                .Include(r => r.TrainingPlan)
                .Include(r => r.TrainingSession)
                .Include(r => r.WorkforceProfile)
                .Where(r => !r.IsDelete && r.RequestStatus == "PendingSupervisor" && reportIds.Contains(r.WorkforceProfileId))
                .OrderBy(r => r.RequestDate)
                .ToListAsync(cancellationToken);
            return enrollments.Select(MapToDto).ToList();
        }

        private async Task<bool> IsActiveManagerAsync(Guid workforceProfileId, Guid managerProfileId, CancellationToken cancellationToken)
        {
            var today = DateTime.UtcNow.Date;
            return await _context.WfpManagerAssignments
                .AsNoTracking()
                .AnyAsync(x => x.WorkforceProfileId == workforceProfileId &&
                               x.ManagerWorkforceProfileId == managerProfileId &&
                               x.IsActive &&
                               !x.IsDelete &&
                               x.EffectiveStartDate <= today &&
                               (x.EffectiveEndDate == null || x.EffectiveEndDate >= today), cancellationToken);
        }

        public async Task<TrainingEnrollmentDto> ProcessApprovalWorkflowAsync(
            Guid id,
            ProcessEnrollmentApprovalDto request,
            string reviewerUser,
            CancellationToken cancellationToken = default,
            Guid? reviewerProfileId = null,
            Guid? reviewerUserId = null)
        {
            if (request.Action is not ("Approved" or "Rejected"))
            {
                throw new InvalidOperationException("Putusan harus Setujui atau Tolak.");
            }

            if (request.Stage is not ("Supervisor" or "Diklat"))
            {
                throw new InvalidOperationException("Tahap persetujuan tidak dikenal.");
            }

            var enrollment = await _context.TrxTrainingEnrollmentRequests
                .Include(r => r.TrainingPlan)
                .Include(r => r.TrainingSession)
                .Include(r => r.WorkforceProfile)
                .FirstOrDefaultAsync(r => r.Id == id && !r.IsDelete, cancellationToken);

            if (enrollment == null)
            {
                throw new KeyNotFoundException($"Permohonan pendaftaran dengan ID {id} tidak ditemukan.");
            }

            if (request.Stage == "Supervisor")
            {
                if (enrollment.RequestStatus != "PendingSupervisor")
                {
                    throw new InvalidOperationException("Pendaftaran ini tidak sedang menunggu persetujuan atasan.");
                }

                // PLANNING sisa S1: tahap atasan hanya oleh atasan langsung aktif pegawai.
                if (!reviewerProfileId.HasValue || !await IsActiveManagerAsync(enrollment.WorkforceProfileId, reviewerProfileId.Value, cancellationToken))
                {
                    throw new UnauthorizedAccessException("Tahap persetujuan atasan hanya dapat diproses oleh atasan langsung pegawai.");
                }

                if (request.Action == "Approved")
                {
                    enrollment.RequestStatus = "PendingDiklat";
                    enrollment.ManagerActionAt = DateTime.UtcNow;
                    enrollment.ManagerActionNote = string.IsNullOrWhiteSpace(request.ActionNote) ? "Disetujui Kepala Ruangan / Supervisor" : request.ActionNote;
                }
                else
                {
                    enrollment.RequestStatus = "Rejected";
                    enrollment.ManagerActionAt = DateTime.UtcNow;
                    enrollment.ManagerActionNote = string.IsNullOrWhiteSpace(request.ActionNote) ? "Ditolak Atasan Langsung" : request.ActionNote;
                }
            }
            else if (request.Stage == "Diklat")
            {
                if (enrollment.RequestStatus != "PendingDiklat")
                {
                    throw new InvalidOperationException("Pendaftaran ini tidak sedang menunggu persetujuan Diklat.");
                }

                if (request.Action == "Approved")
                {
                    enrollment.RequestStatus = "Approved";
                    var note = string.IsNullOrWhiteSpace(request.ActionNote) ? "Disetujui" : request.ActionNote.Trim();
                    enrollment.ManagerActionNote = string.IsNullOrWhiteSpace(enrollment.ManagerActionNote)
                        ? $"Diklat: {note}"
                        : $"{enrollment.ManagerActionNote} | Diklat: {note}";
                }
                else
                {
                    enrollment.RequestStatus = "Rejected";
                    enrollment.ManagerActionNote = string.IsNullOrWhiteSpace(enrollment.ManagerActionNote)
                        ? $"Ditolak Diklat: {request.ActionNote}"
                        : $"{enrollment.ManagerActionNote} | Diklat: {request.ActionNote}";
                }
            }

            enrollment.ManagerActionByUserId = reviewerUserId ?? enrollment.ManagerActionByUserId;
            enrollment.ManagerActionNote = Fit(enrollment.ManagerActionNote);
            enrollment.UpdateDateTime = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Workflow approval pendaftaran {RequestNumber} ({Stage}) diproses: {Action} oleh {Reviewer}",
                enrollment.RequestNumber, request.Stage, request.Action, reviewerUser);

            return MapToDto(enrollment);
        }

        public async Task<bool> DeleteEnrollmentAsync(Guid id, string deletedBy, CancellationToken cancellationToken = default)
        {
            var enrollment = await _context.TrxTrainingEnrollmentRequests
                .FirstOrDefaultAsync(r => r.Id == id && !r.IsDelete, cancellationToken);

            if (enrollment == null) return false;

            if (enrollment.RequestStatus == "Approved")
            {
                throw new InvalidOperationException("Pendaftaran pelatihan yang sudah disetujui resmi oleh Diklat tidak dapat dihapus.");
            }

            enrollment.IsDelete = true;
            enrollment.DeleteDateTime = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        private const int NoteMaxLength = 2000;

        private static string? Fit(string? text) => text?.Length > NoteMaxLength ? text[..NoteMaxLength] : text;

        private static TrainingEnrollmentDto MapToDto(TrxTrainingEnrollmentRequest entity)
        {
            return new TrainingEnrollmentDto
            {
                Id = entity.Id,
                RequestNumber = entity.RequestNumber,
                RequestDate = entity.RequestDate,
                TrainingPlanId = entity.TrainingPlanId,
                TrainingPlanName = entity.TrainingPlan?.TrainingPlanName,
                TrainingSessionId = entity.TrainingSessionId,
                SessionCode = entity.TrainingSession?.SessionCode,
                SessionName = entity.TrainingSession?.SessionName,
                WorkforceProfileId = entity.WorkforceProfileId,
                StaffName = entity.WorkforceProfile?.DisplayName,
                EnrollmentType = entity.EnrollmentType,
                RequestStatus = entity.RequestStatus,
                DevelopmentNeed = entity.DevelopmentNeed,
                RequestReason = entity.RequestReason,
                ExternalProviderName = entity.ExternalProviderName,
                ExternalTrainingName = entity.ExternalTrainingName,
                ExternalStartDate = entity.ExternalStartDate,
                ExternalEndDate = entity.ExternalEndDate,
                RequestedCost = entity.RequestedCost,
                CurrencyCode = entity.CurrencyCode,
                AttachmentPath = entity.AttachmentPath,
                SubmittedAt = entity.SubmittedAt,
                ManagerActionAt = entity.ManagerActionAt,
                ManagerActionNote = entity.ManagerActionNote,
                CreatedAt = entity.CreateDateTime,
                IsActive = entity.IsActive
            };
        }
    }
}

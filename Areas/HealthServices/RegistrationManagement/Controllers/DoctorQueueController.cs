using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Enums.HumanResource;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;
using System.Security.Claims;

using PharmacyPrescription = QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models.PhmPrescription;
using PharmacyPrescriptionStatus = QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Enums.PrescriptionStatus;
using ResponseDoctorPendingConsultationPagedResult = QuilvianSystemBackend.Responses.PagedResult<QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.DTOs.DoctorPendingConsultationResponse>;
using ResponseDoctorQueuePagedResult =QuilvianSystemBackend.Responses.PagedResult<QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.DTOs.DoctorQueueResponse>;

namespace QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/registration-management/doctor-queues")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_REGISTRATION_MANAGEMENT",
        moduleName: "Health Service Registration Management",
        displayName: "Doctor Queue",
        AreaName = "HealthServices",
        ControllerName = "DoctorQueue",
        Description = "Operasional antrean pemeriksaan dokter",
        SortOrder = 5
    )]
    [Tags("Health Services / Registration Management / Doctor Queue")]
    public class DoctorQueueController : ControllerBase
    {
        private const string LogCategory = "HealthServices.RegistrationManagement";
        private const int DoctorCallDurationSeconds = 15;
        private const string DefaultDoctorProfilePhotoPathFallback = "/uploads/default-profile-photos/dokter.png";

        private static readonly QueueStatus[] DoctorWorkflowStatuses =
        {
            QueueStatus.WaitingForDoctor,
            QueueStatus.CalledByDoctor,
            QueueStatus.InConsultation,
            QueueStatus.Skipped,
            QueueStatus.NoShow,
            QueueStatus.Cancelled,
            QueueStatus.Completed
        };

        private readonly ApplicationDbContext _dbContext;
        private readonly LoggerService _loggerService;
        private readonly QueueVoiceService _queueVoiceService;
        private readonly QueueRealtimeService _queueRealtimeService;
        private readonly DoctorConsultationLifecycleService _doctorConsultationLifecycleService;
        private readonly ClinicalDocumentIntegrityService _integrityService;

        // RJ-DOC-BE-001. Jalur antrean memakai implementasi finalisasi yang sama dengan endpoint
        // konsultasi canonical. Dependency-nya service, bukan controller.
        private readonly ConsultationFinalizationService _consultationFinalizationService;
        private readonly DoctorQueuePatientContextService _patientContextService;

        // RJ-DOC-REV-BE-012. Hanya untuk penanda tampilan canCancelConsultation pada konsultasi
        // tertunda; endpoint batal konsultasi tetap menegakkan haknya sendiri.
        private readonly AccessPermissionService _accessPermissionService;

        public DoctorQueueController(
            ApplicationDbContext dbContext,
            LoggerService loggerService,
            QueueVoiceService queueVoiceService,
            QueueRealtimeService queueRealtimeService,
            DoctorConsultationLifecycleService doctorConsultationLifecycleService,
            ClinicalDocumentIntegrityService integrityService,
            ConsultationFinalizationService consultationFinalizationService,
            DoctorQueuePatientContextService patientContextService,
            AccessPermissionService accessPermissionService)
        {
            _accessPermissionService = accessPermissionService;
            _dbContext = dbContext;
            _loggerService = loggerService;
            _queueVoiceService = queueVoiceService;
            _queueRealtimeService = queueRealtimeService;
            _doctorConsultationLifecycleService = doctorConsultationLifecycleService;
            _integrityService = integrityService;
            _consultationFinalizationService = consultationFinalizationService;
            _patientContextService = patientContextService;
        }

        [HttpGet("filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<DoctorQueueFilterMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Doctor Queue", Description = "Melihat metadata filter antrean dokter", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("DoctorQueue", "Read")]
        public IActionResult GetFilterMetadata()
        {
            var result = new DoctorQueueFilterMetadataResponse
            {
                SortOptions = new List<DoctorQueueSortOptionResponse>
                {
                    new() { Value = "queueNumber", Label = "Nomor antrean" },
                    new() { Value = "queueDate", Label = "Tanggal antrean" },
                    new() { Value = "queueStatus", Label = "Status antrean" },
                    new() { Value = "patientName", Label = "Nama pasien" },
                    new() { Value = "clinicName", Label = "Poli" },
                    new() { Value = "roomName", Label = "Ruangan" },
                    new() { Value = "createDateTime", Label = "Tanggal dibuat" }
                },
                SortDirections = new List<string> { "asc", "desc" },
                PageSizeOptions = new List<int> { 10, 25, 50, 100 },
                QueueStatusOptions = BuildQueueStatusOptions(),
                ResetButtonLabel = "Reset"
            };

            return Ok(ApiResponse<DoctorQueueFilterMetadataResponse>.Ok(result, "Metadata filter antrean dokter berhasil diambil."));
        }

        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<DoctorQueueSummaryResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Doctor Queue", Description = "Melihat ringkasan antrean dokter", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("DoctorQueue", "Read")]
        public async Task<IActionResult> GetSummary([FromQuery] DateTime? queueDate, [FromQuery] Guid? doctorId)
        {
            var isSuperAdmin = await IsCurrentUserSuperAdminAsync();
            var allowedDoctorId = isSuperAdmin && (!doctorId.HasValue || doctorId.Value == Guid.Empty)
                ? null
                : await ResolveAllowedDoctorIdAsync(doctorId);

            if (!isSuperAdmin && !allowedDoctorId.HasValue) return Forbid();

            var query = BuildQueueBaseQuery(queueDate, allowedDoctorId);

            var result = new DoctorQueueSummaryResponse
            {
                TotalQueue = await query.CountAsync(),
                WaitingForDoctorQueue = await query.CountAsync(x => x.QueueStatus == QueueStatus.WaitingForDoctor),
                CalledByDoctorQueue = await query.CountAsync(x => x.QueueStatus == QueueStatus.CalledByDoctor),
                InConsultationQueue = await query.CountAsync(x => x.QueueStatus == QueueStatus.InConsultation),
                CompletedQueue = await query.CountAsync(x => x.QueueStatus == QueueStatus.Completed || x.CompletedAt.HasValue),
                SkippedQueue = await query.CountAsync(x => x.QueueStatus == QueueStatus.Skipped),
                NoShowQueue = await query.CountAsync(x => x.NoShowAt.HasValue),
                PriorityQueue = await query.CountAsync(x => x.IsPriorityQueue)
            };

            return Ok(ApiResponse<DoctorQueueSummaryResponse>.Ok(result, "Ringkasan antrean dokter berhasil diambil."));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<ResponseDoctorQueuePagedResult>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Doctor Queue", Description = "Melihat antrean pasien dokter login", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("DoctorQueue", "Read")]
        public async Task<IActionResult> GetQueues(
            [FromQuery] DateTime? queueDate,
            [FromQuery] Guid? doctorId,
            [FromQuery] QueueStatus? queueStatus,
            [FromQuery] string? search,
            [FromQuery] string? sortBy = "queueNumber",
            [FromQuery] string? sortDirection = "asc",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 25)
        {
            var paging = NormalizePaging(pageNumber, pageSize);
            pageNumber = paging.PageNumber;
            pageSize = paging.PageSize;

            var isSuperAdmin = await IsCurrentUserSuperAdminAsync();
            var allowedDoctorId = isSuperAdmin && (!doctorId.HasValue || doctorId.Value == Guid.Empty)
                ? null
                : await ResolveAllowedDoctorIdAsync(doctorId);

            if (!isSuperAdmin && !allowedDoctorId.HasValue) return Forbid();

            var query = BuildQueueBaseQuery(queueDate, allowedDoctorId);
            query = ApplyStandardFilter(query, queueStatus, search);

            var totalData = await query.CountAsync();
            var queues = await ApplySorting(query, sortBy, sortDirection)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var items = await MapResponsesAsync(queues);

            var result = new ResponseDoctorQueuePagedResult
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };

            return Ok(ApiResponse<ResponseDoctorQueuePagedResult>.Ok(result, "Data antrean dokter berhasil diambil."));
        }

        /// <summary>
        /// Konsultasi tertunda milik dokter yang login: antrean hari sebelumnya yang masih Sedang
        /// Konsultasi dan belum disimpan atau dibatalkan (RJ-DOC-REV-BE-012,
        /// RJ-DOC-PENDCONS-001@1.0.0). Cakupan dokter sama dengan daftar antrean hari ini.
        /// </summary>
        [HttpGet("pending-consultations")]
        [ProducesResponseType(typeof(ApiResponse<ResponseDoctorPendingConsultationPagedResult>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [AccessAction("Read", "Read Doctor Queue", Description = "Melihat konsultasi tertunda dokter login", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("DoctorQueue", "Read")]
        public async Task<IActionResult> GetPendingConsultations(
            [FromQuery] Guid? doctorId,
            [FromQuery] Guid? queueId,
            [FromQuery] string? search,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 25,
            CancellationToken ct = default)
        {
            var paging = NormalizePaging(pageNumber, pageSize);
            pageNumber = paging.PageNumber;
            pageSize = paging.PageSize;

            var isSuperAdmin = await IsCurrentUserSuperAdminAsync();
            var allowedDoctorId = isSuperAdmin && (!doctorId.HasValue || doctorId.Value == Guid.Empty)
                ? null
                : await ResolveAllowedDoctorIdAsync(doctorId);

            if (!isSuperAdmin && !allowedDoctorId.HasValue) return Forbid();

            var query = BuildPendingConsultationQuery(allowedDoctorId);

            if (queueId.HasValue && queueId.Value != Guid.Empty)
            {
                query = query.Where(x => x.Id == queueId.Value);
            }

            // Kode antrean, pasien, no. RM, no. kunjungan, poli, dan ruang — sama dengan antrean hari ini.
            query = ApplySearchFilter(query, search);

            var totalData = await query.CountAsync(ct);
            var queues = await query
                .OrderBy(x => x.QueueDate)
                .ThenBy(x => x.QueueNumber)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var items = await MapResponsesAsync<DoctorPendingConsultationResponse>(queues);

            if (items.Count > 0)
            {
                var queueIds = items.Select(x => x.Id).ToList();
                var consultationByQueue = await _dbContext.Set<TrxDoctorConsultation>()
                    .AsNoTracking()
                    .Where(c =>
                        c.QueueId != null &&
                        queueIds.Contains(c.QueueId.Value) &&
                        !c.IsDelete &&
                        !c.IsCancel &&
                        (c.ConsultationStatus == DoctorConsultationStatus.Draft ||
                         c.ConsultationStatus == DoctorConsultationStatus.InProgress))
                    .Select(c => new { QueueId = c.QueueId!.Value, c.Id })
                    .ToListAsync(ct);
                var consultationIds = consultationByQueue.Select(x => x.Id).ToList();

                // Hitungan mengikuti aturan ConsultationFinalizationService: resep draf aktif
                // diteruskan saat disimpan, tindakan aktif ikut terhitung.
                var prescriptionCounts = await _dbContext.Set<PharmacyPrescription>()
                    .AsNoTracking()
                    .Where(p =>
                        consultationIds.Contains(p.ConsultationId) &&
                        !p.IsDelete && !p.IsCancel && p.IsActive &&
                        p.PrescriptionStatus == PharmacyPrescriptionStatus.Draft)
                    .GroupBy(p => p.ConsultationId)
                    .Select(g => new { ConsultationId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.ConsultationId, x => x.Count, ct);
                var procedureCounts = await _dbContext.Set<TrxPatientProcedure>()
                    .AsNoTracking()
                    .Where(p =>
                        p.ConsultationId != null &&
                        consultationIds.Contains(p.ConsultationId.Value) &&
                        !p.IsDelete && !p.IsCancel && p.IsActive)
                    .GroupBy(p => p.ConsultationId!.Value)
                    .Select(g => new { ConsultationId = g.Key, Count = g.Count() })
                    .ToDictionaryAsync(x => x.ConsultationId, x => x.Count, ct);

                var canCancelConsultation = await _accessPermissionService.HasAccessAsync(
                    User, "DoctorConsultation", "Cancel");
                var today = AppDateTimeHelper.OperationalDate().Date;

                foreach (var item in items)
                {
                    var consultationIdsOfQueue = consultationByQueue
                        .Where(x => x.QueueId == item.Id)
                        .Select(x => x.Id)
                        .ToList();

                    item.DraftPrescriptionCount = consultationIdsOfQueue.Sum(id => prescriptionCounts.GetValueOrDefault(id));
                    item.ProcedureCount = consultationIdsOfQueue.Sum(id => procedureCounts.GetValueOrDefault(id));
                    item.PendingDays = Math.Max(1, (today - item.QueueDate.Date).Days);
                    item.CanCancelConsultation = canCancelConsultation;
                }
            }

            var result = new ResponseDoctorPendingConsultationPagedResult
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };

            return Ok(ApiResponse<ResponseDoctorPendingConsultationPagedResult>.Ok(result, "Konsultasi tertunda berhasil diambil."));
        }

        [HttpGet("call-lock")]
        [ProducesResponseType(typeof(ApiResponse<DoctorQueueCallLockResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Doctor Queue Call Lock", Description = "Melihat status lock panggilan dokter dalam cluster", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("DoctorQueue", "Read")]
        public async Task<IActionResult> GetCallLock(
            [FromQuery] DateTime? queueDate,
            [FromQuery] Guid? doctorId,
            CancellationToken ct)
        {
            var isSuperAdmin = await IsCurrentUserSuperAdminAsync();
            var allowedDoctorId = isSuperAdmin && (!doctorId.HasValue || doctorId.Value == Guid.Empty)
                ? null
                : await ResolveAllowedDoctorIdAsync(doctorId);

            if (!isSuperAdmin && !allowedDoctorId.HasValue)
            {
                return Forbid();
            }

            var clinicIds = await BuildQueueBaseQuery(queueDate, allowedDoctorId)
                .Where(x => x.ClinicId.HasValue && x.ClinicId.Value != Guid.Empty)
                .Select(x => x.ClinicId!.Value)
                .Distinct()
                .ToListAsync(ct);

            var serverNowUtc = DateTime.UtcNow;
            DoctorQueueCallLockResponse? activeLock = null;
            var processedScopeIds = new HashSet<Guid>();

            foreach (var clinicId in clinicIds)
            {
                var scope = await ResolveDoctorCallScopeAsync(clinicId, ct);
                if (!processedScopeIds.Add(scope.ScopeId))
                {
                    continue;
                }

                var activeQueue = await FindActiveDoctorCallQueueAsync(
                    scope,
                    null,
                    serverNowUtc,
                    ct);

                if (activeQueue == null)
                {
                    continue;
                }

                var candidate = BuildCallLockResponse(scope, activeQueue, serverNowUtc);
                if (activeLock == null ||
                    (candidate.ExpiresAt ?? DateTime.MinValue) > (activeLock.ExpiresAt ?? DateTime.MinValue))
                {
                    activeLock = candidate;
                }
            }

            var result = activeLock ?? new DoctorQueueCallLockResponse
            {
                IsLocked = false,
                ServerNowUtc = serverNowUtc,
                RemainingSeconds = 0,
                CallDurationSeconds = DoctorCallDurationSeconds
            };

            return Ok(ApiResponse<DoctorQueueCallLockResponse>.Ok(
                result,
                result.IsLocked
                    ? "Cluster sedang digunakan untuk panggilan dokter."
                    : "Cluster tersedia untuk panggilan dokter."));
        }

        [HttpPost("{id:guid}/call")]
        [AccessAction("Call", "Call Doctor Queue", Description = "Memanggil pasien ke dokter", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("DoctorQueue", "Call")]
        public async Task<IActionResult> Call(Guid id, CancellationToken ct)
        {
            var queue = await GetAllowedQueueWithEncounterAsync(id);
            if (queue == null) return QueueNotFound();

            var preliminaryNow = DateTime.UtcNow;
            if (!CanEnterDoctorCallWorkflow(queue))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Antrean tidak dalam status menunggu, dipanggil, atau dilewati dokter."
                ));
            }

            if (IsDoctorCallTimerRunning(queue, preliminaryNow))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Timer panggilan dokter masih berjalan."
                ));
            }

            if (!queue.ClinicId.HasValue || queue.ClinicId.Value == Guid.Empty)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Poli antrean dokter belum tersedia sehingga lock cluster tidak dapat ditentukan."
                ));
            }

            var scope = await ResolveDoctorCallScopeAsync(queue.ClinicId.Value, ct);

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(ct);
            await AcquireDoctorCallScopeLockAsync(scope.ScopeId, ct);
            await _dbContext.Entry(queue).ReloadAsync(ct);

            var now = DateTime.UtcNow;
            if (!CanEnterDoctorCallWorkflow(queue))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Status antrean berubah dan sudah tidak dapat dipanggil."
                ));
            }

            if (IsDoctorCallTimerRunning(queue, now))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Timer panggilan dokter masih berjalan."
                ));
            }

            var activeClusterQueue = await FindActiveDoctorCallQueueAsync(
                scope,
                queue.Id,
                now,
                ct);

            if (activeClusterQueue != null)
            {
                var activeLock = BuildCallLockResponse(scope, activeClusterQueue, now);
                var doctorName = NormalizeNullableText(activeLock.ActiveDoctorName) ?? "dokter lain";
                var clinicName = NormalizeNullableText(activeLock.ActiveClinicName);
                var ownerName = clinicName == null
                    ? doctorName
                    : $"{doctorName} - {clinicName}";

                return Conflict(new
                {
                    success = false,
                    statusCode = StatusCodes.Status409Conflict,
                    message = $"{ownerName} sedang melakukan panggilan pasien. Tunggu {activeLock.RemainingSeconds} detik sampai panggilan selesai.",
                    data = activeLock
                });
            }

            var actorUserId = GetCurrentUserId();
            queue.QueueStatus = QueueStatus.CalledByDoctor;
            queue.DoctorCallAttemptCount += 1;
            queue.LastDoctorCalledAt = now;
            queue.LastDoctorCalledByUserId = actorUserId;
            queue.DoctorCallExpiresAt = now.AddSeconds(DoctorCallDurationSeconds);
            queue.UpdateDateTime = now;
            queue.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            var message = $"Pasien berhasil dipanggil oleh dokter. Panggilan ke-{queue.DoctorCallAttemptCount}, timer {DoctorCallDurationSeconds} detik.";
            await _queueRealtimeService.NotifyQueueCalledByDoctorAsync(queue, actorUserId, message);

            var voiceResult = await _queueVoiceService.GetOrCreateQueueCallAudioAsync(
                queue,
                QueueVoiceCallTypes.Doctor);

            var callLock = BuildCallLockResponse(scope, queue, DateTime.UtcNow);

            return Ok(ApiResponse<DoctorQueueActionResponse>.Ok(
                BuildActionResponse(queue, message, voiceResult, callLock),
                message
            ));
        }

        [HttpPost("{id:guid}/start-consultation")]
        [AccessAction("StartConsultation", "Start Doctor Consultation", Description = "Memulai konsultasi dokter", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("DoctorQueue", "StartConsultation")]
        public async Task<IActionResult> StartConsultation(Guid id, CancellationToken ct)
        {
            var queue = await GetAllowedQueueWithEncounterAsync(id);
            if (queue == null) return QueueNotFound();

            var isAlreadyInConsultation = queue.QueueStatus == QueueStatus.InConsultation;
            if (queue.QueueStatus != QueueStatus.CalledByDoctor &&
                queue.QueueStatus != QueueStatus.WaitingForDoctor &&
                !isAlreadyInConsultation)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Antrean belum siap untuk konsultasi dokter."));
            }

            if (!isAlreadyInConsultation)
            {
                var activeClusterCall = await FindOtherActiveDoctorCallLockAsync(queue, ct);
                if (activeClusterCall != null)
                {
                    return BuildDoctorCallLockConflict(activeClusterCall);
                }
            }

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();
            TrxDoctorConsultation consultation;

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(ct);

            try
            {
                consultation = await _doctorConsultationLifecycleService
                    .GetOrCreateForQueueAsync(queue, actorUserId, now, ct);

                queue.QueueStatus = QueueStatus.InConsultation;
                queue.ConsultationStartedAt ??= now;
                queue.UpdateDateTime = now;
                queue.UpdateBy = actorUserId;

                if (queue.Encounter != null)
                {
                    queue.Encounter.EncounterStatus = EncounterStatus.InConsultation;
                    queue.Encounter.UpdateDateTime = now;
                    queue.Encounter.UpdateBy = actorUserId;
                }

                await _dbContext.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch (InvalidOperationException exception)
            {
                await transaction.RollbackAsync(ct);

                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    exception.Message));
            }

            const string message = "Konsultasi dokter dimulai.";
            await _queueRealtimeService.NotifyQueueConsultationStartedAsync(
                queue,
                actorUserId,
                message);

            return Ok(ApiResponse<DoctorQueueActionResponse>.Ok(
                BuildActionResponse(
                    queue,
                    message,
                    consultation: consultation),
                message));
        }

        [HttpPost("{id:guid}/finish-consultation")]
        [AccessAction("FinishConsultation", "Finish Doctor Consultation", Description = "Menyelesaikan konsultasi dokter", AccessType = AccessTypes.Update, SortOrder = 4)]
        [AccessPermission("DoctorQueue", "FinishConsultation")]
        public async Task<IActionResult> FinishConsultation(
            Guid id, [FromBody] DoctorQueueActionRequest? request = null, CancellationToken cancellationToken = default)
        {
            var queue = await GetAllowedQueueWithEncounterAsync(id);
            if (queue == null) return QueueNotFound();

            if (queue.QueueStatus != QueueStatus.InConsultation)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Konsultasi dokter belum dimulai."));
            }

            var consultation = await _doctorConsultationLifecycleService
                .ResolveFinalizableForQueueAsync(queue.Id, queue.EncounterId, cancellationToken);

            if (consultation == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Konsultasi dokter yang dapat diselesaikan untuk antrean ini tidak ditemukan."));
            }

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();

            queue.Notes = MergeNotes(queue.Notes, request?.Notes);

            if (queue.Encounter != null)
            {
                // BE-28 / RM-DEC-068: sumber penutupan klinis jalur ini.
                await _integrityService.LockOpenDocumentsForEncounterAsync(
                    queue.Encounter.Id,
                    actorUserId,
                    now,
                    now,
                    closureSource: QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Enums.ClinicalClosureSource.DoctorQueue,
                    cancellationToken: cancellationToken);
            }

            var result = await _consultationFinalizationService.FinalizeAsync(
                consultation.Id,
                new FinalizeDoctorConsultationRequest
                {
                    AcknowledgedWarningKeys = (request?.AcknowledgedWarningKeys ?? new List<string>())
                        .Where(key => !string.IsNullOrWhiteSpace(key))
                        .Select(key => key.Trim())
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .ToList(),
                    FinalizationNote = NormalizeNullableText(request?.Notes)
                },
                actorUserId,
                cancellationToken);

            if (result.IsConflict)
            {
                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    result.ErrorMessage ?? "Data konsultasi telah berubah."));
            }

            if (!result.IsSuccess)
            {
                // Rincian validasi ikut dikirim. Sebelumnya hanya pesan umum yang keluar, sehingga
                // dokter tidak tahu bagian mana (SOAP, diagnosis, resep, tindakan) yang kurang.
                var issues = (result.Validation?.Sections ?? new List<ConsultationFinalizationSectionResponse>())
                    .SelectMany(section => section.Issues)
                    .Where(issue => issue.Severity != ConsultationValidationSeverity.Information)
                    .OrderByDescending(issue => issue.Severity)
                    .Select(issue => new
                    {
                        issue.Code,
                        Severity = issue.Severity.ToString(),
                        issue.Message,
                        issue.TabKey,
                        issue.IssueKey
                    })
                    .ToList();

                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    result.ErrorMessage ?? "Konsultasi belum dapat diselesaikan.",
                    issues.Count > 0
                        ? new { Issues = issues, result.RequiresWarningAcknowledgement }
                        : null));
            }

            await _queueRealtimeService.NotifyQueueConsultationFinishedAsync(
                queue,
                actorUserId,
                "Konsultasi dokter selesai.");

            var response = BuildActionResponse(queue, "Konsultasi dokter selesai.");
            // BE-RJE-013: dokter yang menyelesaikan dari antrean juga harus melihat masalah
            // penyerahan tagihan, sama seperti jalur PATCH /doctor-consultations/{id}/complete.
            response.BillingHandoffIssues = result.Data?.BillingHandoffIssues ?? new List<string>();

            return Ok(ApiResponse<DoctorQueueActionResponse>.Ok(
                response,
                "Konsultasi dokter selesai."));
        }

        [HttpPost("{id:guid}/skip")]
        [AccessAction("Skip", "Skip Doctor Queue", Description = "Melewati pasien yang tidak hadir saat dipanggil dokter", AccessType = AccessTypes.Update, SortOrder = 5)]
        [AccessPermission("DoctorQueue", "Skip")]
        public async Task<IActionResult> Skip(Guid id, CancellationToken ct, [FromBody] DoctorQueueActionRequest? request = null)
        {
            var queue = await GetAllowedQueueWithEncounterAsync(id);
            if (queue == null) return QueueNotFound();

            var now = DateTime.UtcNow;
            if (queue.QueueStatus != QueueStatus.CalledByDoctor)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Pasien hanya bisa dilewati setelah berada dalam status dipanggil dokter."
                ));
            }

            if (queue.DoctorCallAttemptCount <= 0 || !queue.LastDoctorCalledAt.HasValue)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Pasien hanya bisa dilewati setelah pernah dipanggil dokter minimal satu kali."
                ));
            }

            if (IsDoctorCallTimerRunning(queue, now))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Timer panggilan dokter masih berjalan."
                ));
            }

            var activeClusterCall = await FindOtherActiveDoctorCallLockAsync(queue, ct);
            if (activeClusterCall != null)
            {
                return BuildDoctorCallLockConflict(activeClusterCall);
            }

            var actorUserId = GetCurrentUserId();
            queue.QueueStatus = QueueStatus.Skipped;
            queue.SkipCount += 1;
            queue.LastSkippedAt = now;
            queue.LastSkippedByUserId = actorUserId;
            queue.SkipReason = NormalizeNullableText(request?.Reason) ?? "Tidak hadir saat dipanggil dokter.";
            queue.DoctorCallExpiresAt = null;
            queue.Notes = MergeNotes(queue.Notes, request?.Notes);
            queue.UpdateDateTime = now;
            queue.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync();
            await _queueRealtimeService.NotifyQueueSkippedByDoctorAsync(queue, actorUserId, "Pasien berhasil dilewati.");

            return Ok(ApiResponse<DoctorQueueActionResponse>.Ok(BuildActionResponse(queue, "Pasien berhasil dilewati."), "Pasien berhasil dilewati."));
        }

        [HttpPost("{id:guid}/no-show")]
        [AccessAction("NoShow", "No Show Doctor Queue", Description = "Menandai pasien tidak hadir di antrean dokter", AccessType = AccessTypes.Update, SortOrder = 6)]
        [AccessPermission("DoctorQueue", "NoShow")]
        public async Task<IActionResult> NoShow(Guid id, CancellationToken ct, [FromBody] DoctorQueueActionRequest? request = null)
        {
            var queue = await GetAllowedQueueWithEncounterAsync(id);
            if (queue == null) return QueueNotFound();

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();

            if (queue.SkipCount <= 0 && !queue.LastSkippedAt.HasValue)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Pasien hanya bisa ditandai tidak hadir setelah pernah dilewati minimal satu kali."
                ));
            }

            if (queue.QueueStatus != QueueStatus.Skipped && queue.QueueStatus != QueueStatus.CalledByDoctor)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Pasien hanya bisa ditandai tidak hadir dari status dilewati atau dipanggil dokter."
                ));
            }

            if (IsDoctorCallTimerRunning(queue, now))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Timer panggilan dokter masih berjalan."
                ));
            }

            var activeClusterCall = await FindOtherActiveDoctorCallLockAsync(queue, ct);
            if (activeClusterCall != null)
            {
                return BuildDoctorCallLockConflict(activeClusterCall);
            }

            queue.QueueStatus = QueueStatus.NoShow;
            queue.NoShowAt = now;
            queue.NoShowByUserId = actorUserId;
            queue.NoShowReason = NormalizeNullableText(request?.Reason) ?? "Pasien tidak hadir setelah dipanggil dan dilewati di antrean dokter.";
            queue.DoctorCallExpiresAt = null;
            queue.Notes = MergeNotes(queue.Notes, request?.Notes);
            queue.UpdateDateTime = now;
            queue.UpdateBy = actorUserId;

            if (queue.Encounter != null)
            {
                queue.Encounter.EncounterStatus = EncounterStatus.NoShow;
                queue.Encounter.NoShowAt = now;
                queue.Encounter.NoShowByUserId = actorUserId;
                queue.Encounter.NoShowReason = queue.NoShowReason;
                queue.Encounter.UpdateDateTime = now;
                queue.Encounter.UpdateBy = actorUserId;
            }

            await _dbContext.SaveChangesAsync();

            return Ok(ApiResponse<DoctorQueueActionResponse>.Ok(
                BuildActionResponse(queue, "Pasien berhasil ditandai tidak hadir."),
                "Pasien berhasil ditandai tidak hadir."
            ));
        }

        [HttpPost("{id:guid}/requeue")]
        [AccessAction("Requeue", "Requeue Doctor Queue", Description = "Mengembalikan pasien ke antrean dokter", AccessType = AccessTypes.Update, SortOrder = 7)]
        [AccessPermission("DoctorQueue", "Requeue")]
        public async Task<IActionResult> Requeue(Guid id, [FromBody] DoctorQueueActionRequest request)
        {
            var queue = await GetAllowedQueueWithEncounterAsync(id);
            if (queue == null) return QueueNotFound();
            if (queue.QueueStatus != QueueStatus.Skipped)
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Hanya antrean skipped yang bisa dikembalikan."));

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();

            queue.QueueStatus = QueueStatus.WaitingForDoctor;
            queue.RequeueCount += 1;
            queue.LastRequeuedAt = now;
            queue.LastRequeuedByUserId = actorUserId;
            queue.RequeueReason = NormalizeNullableText(request.Reason);
            queue.DoctorCallAttemptCount = 0;
            queue.DoctorCallExpiresAt = null;
            queue.UpdateDateTime = now;
            queue.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync();
            await _queueRealtimeService.NotifyQueueRequeuedToDoctorAsync(queue, actorUserId, "Pasien berhasil dikembalikan ke antrean dokter.");

            return Ok(ApiResponse<DoctorQueueActionResponse>.Ok(BuildActionResponse(queue, "Pasien berhasil dikembalikan ke antrean dokter."), "Pasien berhasil dikembalikan ke antrean dokter."));
        }

        private IQueryable<RegQueue> BuildQueueBaseQuery(DateTime? queueDate, Guid? allowedDoctorId)
        {
            var selectedDate = AppDateTimeHelper.ResolveOperationalDate(queueDate);

            var query = BuildQueueDisplayQuery()
                .Where(x =>
                    !x.IsDelete &&
                    x.IsActive &&
                    x.IsDoctorRequired &&
                    x.DoctorId.HasValue &&
                    x.QueueDate.Date == selectedDate &&
                    DoctorWorkflowStatuses.Contains(x.QueueStatus));

            if (allowedDoctorId.HasValue && allowedDoctorId.Value != Guid.Empty)
            {
                query = query.Where(x => x.DoctorId == allowedDoctorId.Value);
            }

            return query;
        }

        /// <summary>
        /// Antrean dengan relasi yang dibutuhkan kartu dan header workspace dokter.
        /// </summary>
        private IQueryable<RegQueue> BuildQueueDisplayQuery() =>
            _dbContext.Set<RegQueue>()
                .AsNoTracking()
                .Include(x => x.Encounter)
                    .ThenInclude(x => x.PaymentMethod)
                .Include(x => x.Encounter)
                    .ThenInclude(x => x.PaymentSource)
                        .ThenInclude(x => x.InsuranceProvider)
                .Include(x => x.Encounter)
                    .ThenInclude(x => x.PaymentSource)
                        .ThenInclude(x => x.CompanyGuarantor)
                .Include(x => x.Encounter)
                    .ThenInclude(x => x.Room)
                .Include(x => x.Patient)
                .Include(x => x.ServiceUnit)
                .Include(x => x.Clinic)
                .Include(x => x.Doctor);

        /// <summary>
        /// Konsultasi tertunda (RJ-DOC-REV-BE-012, RJ-DOC-DEC-029, RJ-DOC-DEC-030): antrean
        /// sebelum hari ini yang masih Sedang Konsultasi, kunjungannya Rawat Jalan berklinik
        /// berstatus 6 yang belum batal/selesai, dan masih punya konsultasi Draft/InProgress.
        /// Status antrean wajib InConsultation karena finish-consultation menuntutnya
        /// (RJ-DOC-OQ-012).
        /// </summary>
        private IQueryable<RegQueue> BuildPendingConsultationQuery(Guid? allowedDoctorId)
        {
            var today = AppDateTimeHelper.OperationalDate().Date;
            var outpatientClinicEncounters = _dbContext.Set<RegPatientEncounter>()
                .WhereOutpatientClinicEncounter(_dbContext);

            var query = BuildQueueDisplayQuery()
                .Where(x =>
                    !x.IsDelete &&
                    x.IsActive &&
                    x.IsDoctorRequired &&
                    x.DoctorId.HasValue &&
                    x.QueueDate.Date < today &&
                    x.QueueStatus == QueueStatus.InConsultation &&
                    outpatientClinicEncounters.Any(e =>
                        e.Id == x.EncounterId &&
                        !e.IsCancel &&
                        e.CompletedAt == null &&
                        e.EncounterStatus == EncounterStatus.InConsultation) &&
                    _dbContext.Set<TrxDoctorConsultation>().Any(c =>
                        c.QueueId == x.Id &&
                        !c.IsDelete &&
                        !c.IsCancel &&
                        (c.ConsultationStatus == DoctorConsultationStatus.Draft ||
                         c.ConsultationStatus == DoctorConsultationStatus.InProgress)));

            if (allowedDoctorId.HasValue && allowedDoctorId.Value != Guid.Empty)
            {
                query = query.Where(x => x.DoctorId == allowedDoctorId.Value);
            }

            return query;
        }

        private static IQueryable<RegQueue> ApplyStandardFilter(IQueryable<RegQueue> query, QueueStatus? queueStatus, string? search)
        {
            query = queueStatus.HasValue
                ? query.Where(x => x.QueueStatus == queueStatus.Value)
                : ApplyDoctorOperationalStatusFilter(query);

            return ApplySearchFilter(query, search);
        }

        private static IQueryable<RegQueue> ApplySearchFilter(IQueryable<RegQueue> query, string? search)
        {
            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(x =>
                    x.QueueCode.ToLower().Contains(keyword) ||
                    (x.Patient != null && x.Patient.FullName.ToLower().Contains(keyword)) ||
                    (x.Patient != null && x.Patient.MedicalRecordNumber.ToLower().Contains(keyword)) ||
                    (x.Encounter != null && x.Encounter.EncounterNumber.ToLower().Contains(keyword)) ||
                    (x.Clinic != null && x.Clinic.ClinicName.ToLower().Contains(keyword)) ||
                    (x.Encounter != null && x.Encounter.Room != null && x.Encounter.Room.RoomName.ToLower().Contains(keyword)) ||
                    (x.Encounter != null && x.Encounter.Room != null && x.Encounter.Room.RoomNumber != null && x.Encounter.Room.RoomNumber.ToLower().Contains(keyword)));
            }
            return query;
        }

        private static IQueryable<RegQueue> ApplyDoctorOperationalStatusFilter(IQueryable<RegQueue> query)
        {
            return query.Where(x =>
                x.QueueStatus == QueueStatus.WaitingForDoctor ||
                x.QueueStatus == QueueStatus.CalledByDoctor ||
                x.QueueStatus == QueueStatus.InConsultation ||
                x.QueueStatus == QueueStatus.Skipped);
        }

        private static IOrderedQueryable<RegQueue> ApplySorting(IQueryable<RegQueue> query, string? sortBy, string? sortDirection)
        {
            var isDescending = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);

            return (sortBy ?? "queueNumber").Trim().ToLowerInvariant() switch
            {
                "queuedate" => isDescending
                    ? query.OrderByDescending(x => x.QueueDate)
                        .ThenByDescending(x => x.IsPriorityQueue)
                        .ThenByDescending(x => x.LastSkippedAt ?? x.CreateDateTime)
                        .ThenByDescending(x => x.QueueNumber)
                    : query.OrderBy(x => x.QueueDate)
                        .ThenByDescending(x => x.IsPriorityQueue)
                        .ThenBy(x => x.LastSkippedAt ?? x.CreateDateTime)
                        .ThenBy(x => x.QueueNumber),

                "queuestatus" => isDescending
                    ? query.OrderByDescending(x => x.QueueStatus)
                        .ThenByDescending(x => x.IsPriorityQueue)
                        .ThenBy(x => x.LastSkippedAt ?? x.CreateDateTime)
                        .ThenBy(x => x.QueueNumber)
                    : query.OrderBy(x => x.QueueStatus)
                        .ThenByDescending(x => x.IsPriorityQueue)
                        .ThenBy(x => x.LastSkippedAt ?? x.CreateDateTime)
                        .ThenBy(x => x.QueueNumber),

                "patientname" => isDescending
                    ? query.OrderByDescending(x => x.Patient!.FullName)
                        .ThenByDescending(x => x.IsPriorityQueue)
                        .ThenBy(x => x.LastSkippedAt ?? x.CreateDateTime)
                        .ThenBy(x => x.QueueNumber)
                    : query.OrderBy(x => x.Patient!.FullName)
                        .ThenByDescending(x => x.IsPriorityQueue)
                        .ThenBy(x => x.LastSkippedAt ?? x.CreateDateTime)
                        .ThenBy(x => x.QueueNumber),

                "clinicname" => isDescending
                    ? query.OrderByDescending(x => x.Clinic!.ClinicName)
                        .ThenByDescending(x => x.IsPriorityQueue)
                        .ThenBy(x => x.LastSkippedAt ?? x.CreateDateTime)
                        .ThenBy(x => x.QueueNumber)
                    : query.OrderBy(x => x.Clinic!.ClinicName)
                        .ThenByDescending(x => x.IsPriorityQueue)
                        .ThenBy(x => x.LastSkippedAt ?? x.CreateDateTime)
                        .ThenBy(x => x.QueueNumber),

                "roomname" => isDescending
                    ? query.OrderByDescending(x => x.Encounter != null && x.Encounter.Room != null ? x.Encounter.Room.RoomName : string.Empty)
                        .ThenByDescending(x => x.IsPriorityQueue)
                        .ThenBy(x => x.LastSkippedAt ?? x.CreateDateTime)
                        .ThenBy(x => x.QueueNumber)
                    : query.OrderBy(x => x.Encounter != null && x.Encounter.Room != null ? x.Encounter.Room.RoomName : string.Empty)
                        .ThenByDescending(x => x.IsPriorityQueue)
                        .ThenBy(x => x.LastSkippedAt ?? x.CreateDateTime)
                        .ThenBy(x => x.QueueNumber),

                "createdatetime" => isDescending
                    ? query.OrderByDescending(x => x.CreateDateTime)
                        .ThenByDescending(x => x.QueueNumber)
                    : query.OrderBy(x => x.CreateDateTime)
                        .ThenBy(x => x.QueueNumber),

                _ => isDescending
                    ? query.OrderByDescending(x => x.IsPriorityQueue)
                        .ThenByDescending(x => x.LastSkippedAt ?? x.CreateDateTime)
                        .ThenByDescending(x => x.QueueNumber)
                    : query.OrderByDescending(x => x.IsPriorityQueue)
                        .ThenBy(x => x.LastSkippedAt ?? x.CreateDateTime)
                        .ThenBy(x => x.QueueNumber)
            };
        }

        private async Task<bool> IsCurrentUserSuperAdminAsync()
        {
            if (User.IsInRole("SuperAdmin"))
            {
                return true;
            }

            var roleClaims = User.FindAll(ClaimTypes.Role)
                .Concat(User.FindAll("role"))
                .Concat(User.FindAll("roles"))
                .Select(x => x.Value);

            if (roleClaims.Any(x => x.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            var userTypeClaim =
                User.FindFirstValue("user_type") ??
                User.FindFirstValue("UserType") ??
                User.FindFirstValue("userType");

            if (IsSuperAdminValue(userTypeClaim))
            {
                return true;
            }

            var currentUserId = GetCurrentUserId();
            if (currentUserId == Guid.Empty)
            {
                return false;
            }

            var currentUser = await _dbContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == currentUserId && x.IsActive);

            if (currentUser == null)
            {
                return false;
            }

            var userTypeProperty = currentUser.GetType().GetProperty("UserType");
            var userTypeValue = userTypeProperty?.GetValue(currentUser);

            return IsSuperAdminValue(userTypeValue);
        }

        private static bool IsSuperAdminValue(object? value)
        {
            if (value == null)
            {
                return false;
            }

            if (value is int intValue)
            {
                return intValue == 1;
            }

            if (value is long longValue)
            {
                return longValue == 1;
            }

            var valueType = value.GetType();
            if (valueType.IsEnum && Enum.TryParse(valueType, "SuperAdmin", true, out var superAdminValue))
            {
                return Equals(value, superAdminValue);
            }

            var text = value.ToString();
            return text == "1" || text?.Equals("SuperAdmin", StringComparison.OrdinalIgnoreCase) == true;
        }

        private async Task<Guid?> ResolveAllowedDoctorIdAsync(Guid? requestedDoctorId)
        {
            if (await IsCurrentUserSuperAdminAsync())
            {
                return requestedDoctorId.HasValue && requestedDoctorId.Value != Guid.Empty
                    ? requestedDoctorId.Value
                    : null;
            }

            var doctorIdClaim = User.FindFirstValue("doctor_id") ?? User.FindFirstValue("DoctorId");
            if (Guid.TryParse(doctorIdClaim, out var doctorId))
            {
                if (!requestedDoctorId.HasValue || requestedDoctorId.Value == Guid.Empty || requestedDoctorId.Value == doctorId)
                    return doctorId;
            }

            var workforceClaim = User.FindFirstValue("workforce_profile_id") ?? User.FindFirstValue("WorkforceProfileId");
            if (Guid.TryParse(workforceClaim, out var workforceProfileId))
            {
                var doctorByWorkforce = await _dbContext.Set<MstDoctor>()
                    .AsNoTracking()
                    .Where(x => !x.IsDelete && x.IsActive && x.WorkforceProfileId == workforceProfileId)
                    .Select(x => x.Id)
                    .FirstOrDefaultAsync();

                if (doctorByWorkforce != Guid.Empty && (!requestedDoctorId.HasValue || requestedDoctorId.Value == Guid.Empty || requestedDoctorId.Value == doctorByWorkforce))
                    return doctorByWorkforce;
            }

            var currentUserId = GetCurrentUserId();
            var currentUser = await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == currentUserId);
            if (currentUser?.Email != null)
            {
                var email = currentUser.Email.ToLower();
                var doctorByEmail = await _dbContext.Set<MstDoctor>()
                    .AsNoTracking()
                    .Where(x => !x.IsDelete && x.IsActive && x.Email.ToLower() == email)
                    .Select(x => x.Id)
                    .FirstOrDefaultAsync();

                if (doctorByEmail != Guid.Empty && (!requestedDoctorId.HasValue || requestedDoctorId.Value == Guid.Empty || requestedDoctorId.Value == doctorByEmail))
                    return doctorByEmail;
            }

            return null;
        }

        private async Task<RegQueue?> GetAllowedQueueWithEncounterAsync(Guid id)
        {
            var query = _dbContext.Set<RegQueue>()
                .Include(x => x.Encounter)
                    .ThenInclude(x => x.PaymentMethod)
                .Include(x => x.Encounter)
                    .ThenInclude(x => x.PaymentSource)
                        .ThenInclude(x => x.InsuranceProvider)
                .Include(x => x.Encounter)
                    .ThenInclude(x => x.PaymentSource)
                        .ThenInclude(x => x.CompanyGuarantor)
                .Include(x => x.Encounter)
                    .ThenInclude(x => x.Room)
                .Include(x => x.Patient)
                .Include(x => x.ServiceUnit)
                .Include(x => x.Clinic)
                .Include(x => x.Doctor)
                .Where(x => x.Id == id && !x.IsDelete && x.IsActive);

            if (await IsCurrentUserSuperAdminAsync())
            {
                return await query.FirstOrDefaultAsync();
            }

            var allowedDoctorId = await ResolveAllowedDoctorIdAsync(null);
            if (!allowedDoctorId.HasValue)
            {
                return null;
            }

            return await query.FirstOrDefaultAsync(x => x.DoctorId == allowedDoctorId.Value);
        }

        private async Task<DoctorQueueCallLockResponse?> FindOtherActiveDoctorCallLockAsync(
            RegQueue queue,
            CancellationToken ct)
        {
            if (!queue.ClinicId.HasValue || queue.ClinicId.Value == Guid.Empty)
            {
                return null;
            }

            var serverNowUtc = DateTime.UtcNow;
            var scope = await ResolveDoctorCallScopeAsync(queue.ClinicId.Value, ct);
            var activeQueue = await FindActiveDoctorCallQueueAsync(
                scope,
                queue.Id,
                serverNowUtc,
                ct);

            return activeQueue == null
                ? null
                : BuildCallLockResponse(scope, activeQueue, serverNowUtc);
        }

        private IActionResult BuildDoctorCallLockConflict(
            DoctorQueueCallLockResponse activeLock)
        {
            var doctorName = NormalizeNullableText(activeLock.ActiveDoctorName)
                ?? "dokter lain";
            var clinicName = NormalizeNullableText(activeLock.ActiveClinicName);
            var ownerName = clinicName == null
                ? doctorName
                : $"{doctorName} - {clinicName}";

            return Conflict(new
            {
                success = false,
                statusCode = StatusCodes.Status409Conflict,
                message = $"{ownerName} sedang melakukan panggilan pasien. Tunggu {activeLock.RemainingSeconds} detik sampai panggilan selesai.",
                data = activeLock
            });
        }

        private static bool CanEnterDoctorCallWorkflow(RegQueue queue)
        {
            return queue.QueueStatus == QueueStatus.WaitingForDoctor ||
                   queue.QueueStatus == QueueStatus.CalledByDoctor ||
                   queue.QueueStatus == QueueStatus.Skipped;
        }

        private async Task<DoctorCallScope> ResolveDoctorCallScopeAsync(
            Guid clinicId,
            CancellationToken ct)
        {
            var clusterId = await _dbContext.Set<MstNurseStationClusterClinic>()
                .AsNoTracking()
                .Where(x =>
                    !x.IsDelete &&
                    x.IsActive &&
                    x.ClinicId == clinicId)
                .Select(x => (Guid?)x.NurseStationClusterId)
                .FirstOrDefaultAsync(ct);

            return clusterId.HasValue && clusterId.Value != Guid.Empty
                ? DoctorCallScope.ForCluster(clusterId.Value, clinicId)
                : DoctorCallScope.ForClinic(clinicId);
        }

        private async Task AcquireDoctorCallScopeLockAsync(
            Guid scopeId,
            CancellationToken ct)
        {
            var lockKey = BuildDoctorCallAdvisoryLockKey(scopeId);

            await _dbContext.Database.ExecuteSqlRawAsync(
                "SELECT pg_advisory_xact_lock({0});",
                new object[] { lockKey },
                ct);
        }

        private async Task<RegQueue?> FindActiveDoctorCallQueueAsync(
            DoctorCallScope scope,
            Guid? excludedQueueId,
            DateTime serverNowUtc,
            CancellationToken ct)
        {
            var query = _dbContext.Set<RegQueue>()
                .AsNoTracking()
                .Include(x => x.Doctor)
                .Include(x => x.Clinic)
                .Where(x =>
                    !x.IsDelete &&
                    x.IsActive &&
                    x.IsDoctorRequired &&
                    x.DoctorCallExpiresAt.HasValue &&
                    x.DoctorCallExpiresAt.Value > serverNowUtc &&
                    x.LastDoctorCalledAt.HasValue);

            if (excludedQueueId.HasValue && excludedQueueId.Value != Guid.Empty)
            {
                query = query.Where(x => x.Id != excludedQueueId.Value);
            }

            if (scope.ClusterId.HasValue)
            {
                var clinicIds = await _dbContext.Set<MstNurseStationClusterClinic>()
                    .AsNoTracking()
                    .Where(x =>
                        !x.IsDelete &&
                        x.IsActive &&
                        x.NurseStationClusterId == scope.ClusterId.Value)
                    .Select(x => x.ClinicId)
                    .Distinct()
                    .ToListAsync(ct);

                if (!clinicIds.Any())
                {
                    clinicIds.Add(scope.ClinicId);
                }

                query = query.Where(x =>
                    x.ClinicId.HasValue &&
                    clinicIds.Contains(x.ClinicId.Value));
            }
            else
            {
                query = query.Where(x => x.ClinicId == scope.ClinicId);
            }

            return await query
                .OrderByDescending(x => x.DoctorCallExpiresAt)
                .ThenByDescending(x => x.LastDoctorCalledAt)
                .FirstOrDefaultAsync(ct);
        }

        private static DoctorQueueCallLockResponse BuildCallLockResponse(
            DoctorCallScope scope,
            RegQueue activeQueue,
            DateTime serverNowUtc)
        {
            var remainingSeconds = CalculateDoctorCallRemainingSeconds(
                activeQueue.DoctorCallExpiresAt,
                serverNowUtc);

            return new DoctorQueueCallLockResponse
            {
                IsLocked = remainingSeconds > 0,
                ScopeId = scope.ScopeId,
                ClusterId = scope.ClusterId,
                ActiveQueueId = activeQueue.Id,
                ActiveDoctorId = activeQueue.DoctorId,
                ActiveDoctorName = activeQueue.Doctor?.FullName,
                ActiveClinicId = activeQueue.ClinicId,
                ActiveClinicName = activeQueue.Clinic?.ClinicName,
                ExpiresAt = activeQueue.DoctorCallExpiresAt,
                ServerNowUtc = serverNowUtc,
                RemainingSeconds = remainingSeconds,
                CallDurationSeconds = DoctorCallDurationSeconds
            };
        }

        private static long BuildDoctorCallAdvisoryLockKey(Guid scopeId)
        {
            const ulong fnvOffsetBasis = 14695981039346656037UL;
            const ulong fnvPrime = 1099511628211UL;
            const ulong doctorCallNamespace = 0x444F43544F524C4FUL;

            var hash = fnvOffsetBasis ^ doctorCallNamespace;
            foreach (var value in scopeId.ToByteArray())
            {
                hash ^= value;
                hash *= fnvPrime;
            }

            return unchecked((long)hash);
        }

        private Task<List<DoctorQueueResponse>> MapResponsesAsync(List<RegQueue> queues) =>
            MapResponsesAsync<DoctorQueueResponse>(queues);

        // RJ-DOC-REV-BE-012. Generik agar konsultasi tertunda memakai pemetaan yang sama persis
        // dengan antrean hari ini, lalu hanya menambah field miliknya.
        private async Task<List<TResponse>> MapResponsesAsync<TResponse>(List<RegQueue> queues)
            where TResponse : DoctorQueueResponse, new()
        {
            if (queues.Count == 0)
            {
                return new List<TResponse>();
            }

            var patientIds = queues
                .Select(x => x.PatientId)
                .Where(x => x != Guid.Empty)
                .Distinct()
                .ToList();

            var visitCounts = await _dbContext.Set<RegPatientEncounter>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && patientIds.Contains(x.PatientId))
                .GroupBy(x => x.PatientId)
                .Select(x => new
                {
                    PatientId = x.Key,
                    Count = x.Count()
                })
                .ToDictionaryAsync(x => x.PatientId, x => x.Count);

            var doctorIds = queues
                .Where(x => x.DoctorId.HasValue && x.DoctorId.Value != Guid.Empty)
                .Select(x => x.DoctorId!.Value)
                .Distinct()
                .ToList();

            var doctorPhotoRows = doctorIds.Count == 0
                ? new List<DoctorUserPhotoSnapshot>()
                : await _dbContext.Users
                    .AsNoTracking()
                    .Where(x => x.DoctorId.HasValue && doctorIds.Contains(x.DoctorId.Value))
                    .Select(x => new DoctorUserPhotoSnapshot
                    {
                        DoctorId = x.DoctorId!.Value,
                        ProfilePhotoPath = x.ProfilePhotoPath,
                        IsActive = x.IsActive,
                        LastUpdatedAt = x.UpdateDateTime ?? x.CreateDateTime
                    })
                    .ToListAsync();

            var doctorPhotoPaths = doctorPhotoRows
                .GroupBy(x => x.DoctorId)
                .ToDictionary(
                    x => x.Key,
                    x => NormalizeNullableText(
                        x.OrderByDescending(y => y.IsActive)
                            .ThenByDescending(y => y.LastUpdatedAt)
                            .Select(y => y.ProfilePhotoPath)
                            .FirstOrDefault()
                    ) ?? DefaultDoctorProfilePhotoPathFallback
                );

            var workforceProfileIds = queues
                .Select(x => x.Doctor?.WorkforceProfileId ?? Guid.Empty)
                .Where(x => x != Guid.Empty)
                .Distinct()
                .ToList();

            var doctorCredentialSnapshots = await BuildDoctorCredentialSnapshotsAsync(workforceProfileIds);

            var queueIds = queues
                .Select(x => x.Id)
                .Where(x => x != Guid.Empty)
                .Distinct()
                .ToList();

            var consultationRows = await _dbContext.Set<TrxDoctorConsultation>()
                .AsNoTracking()
                .Where(x =>
                    !x.IsDelete &&
                    x.ConsultationStatus != DoctorConsultationStatus.Cancelled &&
                    // BE-IGD-028 - TrxDoctorConsultation.QueueId kini boleh kosong untuk
                    // konsultasi IGD. Layar antrean dokter hanya mengurus pasien berantre,
                    // sehingga baris tanpa antrean memang tidak pernah cocok di sini.
                    x.QueueId != null &&
                    queueIds.Contains(x.QueueId.Value))
                .Select(x => new DoctorConsultationQueueSnapshot
                {
                    Id = x.Id,
                    QueueId = x.QueueId!.Value,
                    ConsultationNumber = x.ConsultationNumber,
                    ConsultationStatus = x.ConsultationStatus,
                    IsActive = x.IsActive,
                    UpdatedAt = x.UpdateDateTime ?? x.CreateDateTime
                })
                .ToListAsync();

            var consultationMap = consultationRows
                .GroupBy(x => x.QueueId)
                .ToDictionary(
                    x => x.Key,
                    x => x
                        .OrderByDescending(y => y.IsActive)
                        .ThenByDescending(y => y.ConsultationStatus == DoctorConsultationStatus.InProgress)
                        .ThenByDescending(y => y.UpdatedAt)
                        .First());

            var serverNowUtc = DateTime.UtcNow;

            // RJ-DOC-REV-BE-001 — alergi, foto, KTP, dan kartu asuransi untuk header dokter.
            var patientContexts = await _patientContextService.LoadAsync(
                queues
                    .Select(x => (x.PatientId, x.EncounterId, x.Encounter?.PaymentSource?.PatientInsuranceId))
                    .ToList());

            // rawat-jalan BE-RJP-011: penanda ruang tunggu prioritas dari konfigurasi.
            var priorityReservationOptions = HttpContext.RequestServices
                .GetRequiredService<IOptions<PriorityReservationOptions>>().Value;

            var responses = queues
                .Select(x => MapResponse<TResponse>(
                    x,
                    visitCounts,
                    doctorPhotoPaths,
                    doctorCredentialSnapshots,
                    consultationMap,
                    patientContexts,
                    serverNowUtc))
                .ToList();

            foreach (var response in responses)
            {
                response.PriorityWaitingLocationName = priorityReservationOptions.ResolveWaitingLocationFor(response.IsPriorityQueue);
            }

            return responses;
        }

        private static TResponse MapResponse<TResponse>(
            RegQueue x,
            IReadOnlyDictionary<Guid, int> visitCounts,
            IReadOnlyDictionary<Guid, string> doctorPhotoPaths,
            IReadOnlyDictionary<Guid, DoctorWorkforceCredentialSnapshot> doctorCredentialSnapshots,
            IReadOnlyDictionary<Guid, DoctorConsultationQueueSnapshot> consultationMap,
            IReadOnlyDictionary<Guid, DoctorQueuePatientContext> patientContexts,
            DateTime serverNowUtc)
            where TResponse : DoctorQueueResponse, new()
        {
            var encounter = x.Encounter;
            var primaryPayer = EncounterPrimaryPayerSummary.From(encounter);
            var patientContext = patientContexts.TryGetValue(x.EncounterId, out var contextSnapshot)
                ? contextSnapshot
                : DoctorQueuePatientContext.Empty;
            var doctorPhotoPath = ResolveDoctorPhotoPath(x.DoctorId, doctorPhotoPaths);
            var paymentType = encounter?.PaymentType ?? EncounterPaymentType.Cash;
            var paymentSourceName = NormalizeNullableText(
                encounter?.PaymentSource?.PaymentSourceNameSnapshot
                ?? encounter?.PaymentSource?.InsuranceProvider?.InsuranceProviderName);
            var totalVisitCount = visitCounts.TryGetValue(x.PatientId, out var count) ? count : 0;
            var workforceProfileId = x.Doctor?.WorkforceProfileId ?? Guid.Empty;
            var doctorCredential = workforceProfileId != Guid.Empty && doctorCredentialSnapshots.TryGetValue(workforceProfileId, out var snapshot)
                ? snapshot
                : DoctorWorkforceCredentialSnapshot.Empty;
            var primaryCredential = doctorCredential.Sip ?? doctorCredential.Str;
            var consultation = consultationMap.TryGetValue(x.Id, out var consultationSnapshot)
                ? consultationSnapshot
                : null;

            return new TResponse
            {
                Id = x.Id,
                EncounterId = x.EncounterId,
                EncounterNumber = encounter != null ? encounter.EncounterNumber : string.Empty,
                EncounterType = encounter?.EncounterType ?? EncounterType.Unknown,
                PatientId = x.PatientId,
                PatientName = x.Patient != null ? x.Patient.FullName : string.Empty,
                MedicalRecordNumber = x.Patient != null ? x.Patient.MedicalRecordNumber : string.Empty,
                ServiceUnitId = x.ServiceUnitId,
                ServiceUnitName = x.ServiceUnit != null ? x.ServiceUnit.ServiceUnitName : string.Empty,
                ClinicId = x.ClinicId,
                ClinicName = x.Clinic != null ? x.Clinic.ClinicName : null,
                RoomId = encounter?.RoomId,
                RoomCode = encounter?.Room?.RoomCode,
                RoomName = encounter?.Room?.RoomName,
                RoomNumber = encounter?.Room?.RoomNumber,
                RoomLocationName = encounter?.Room?.LocationName,
                RoomFloorName = encounter?.Room?.FloorName,
                DoctorId = x.DoctorId,
                DoctorName = x.Doctor != null ? x.Doctor.FullName : null,
                DoctorCode = x.Doctor != null ? x.Doctor.DoctorCode : null,
                DoctorNumber = x.Doctor != null ? x.Doctor.DoctorNumber : null,
                DoctorWorkforceProfileId = workforceProfileId == Guid.Empty ? null : workforceProfileId,
                DoctorSpecialistName = x.Doctor != null ? x.Doctor.SpecialistName : null,
                DoctorSubSpecialistName = x.Doctor != null ? x.Doctor.SubSpecialistName : null,

                DoctorStrCredentialLicenseId = doctorCredential.Str?.Id,
                DoctorStrNumber = doctorCredential.Str?.LicenseNumber,
                DoctorStrIssueDate = doctorCredential.Str?.IssueDate,
                DoctorStrExpiredDate = doctorCredential.Str?.ExpiredDate,
                DoctorStrIsVerified = doctorCredential.Str?.IsVerified ?? false,
                DoctorStrIsCurrentlyValid = doctorCredential.Str?.IsCurrentlyValid ?? false,

                DoctorSipCredentialLicenseId = doctorCredential.Sip?.Id,
                DoctorSipNumber = doctorCredential.Sip?.LicenseNumber,
                DoctorSipIssueDate = doctorCredential.Sip?.IssueDate,
                DoctorSipExpiredDate = doctorCredential.Sip?.ExpiredDate,
                DoctorSipPracticeLocation = doctorCredential.Sip?.PracticeLocation,
                DoctorSipIsVerified = doctorCredential.Sip?.IsVerified ?? false,
                DoctorSipIsCurrentlyValid = doctorCredential.Sip?.IsCurrentlyValid ?? false,

                DoctorRegistrationNumber = doctorCredential.Str?.LicenseNumber,
                DoctorLicenseNumber = primaryCredential?.LicenseNumber,
                DoctorCredentialLicenseType = primaryCredential?.LicenseType,
                DoctorCredentialLicenseNumber = primaryCredential?.LicenseNumber,
                DoctorCredentialLicenseExpiredDate = primaryCredential?.ExpiredDate,
                DoctorCredentialLicenseIsVerified = primaryCredential?.IsVerified ?? false,
                DoctorCredentialLicenseIsCurrentlyValid = primaryCredential?.IsCurrentlyValid ?? false,
                DoctorProfilePhotoPath = doctorPhotoPath,
                DoctorProfilePhotoUrl = doctorPhotoPath,
                DoctorPhotoPath = doctorPhotoPath,
                DoctorPhotoUrl = doctorPhotoPath,
                QueueDate = x.QueueDate,
                QueueNumber = x.QueueNumber,
                QueueCode = x.QueueCode,
                QueueStatus = x.QueueStatus,
                QueueStatusName = x.QueueStatus.ToString(),
                DoctorCallAttemptCount = x.DoctorCallAttemptCount,
                LastDoctorCalledAt = x.LastDoctorCalledAt,
                DoctorCallExpiresAt = x.DoctorCallExpiresAt,
                ServerNowUtc = serverNowUtc,
                DoctorCallRemainingSeconds = CalculateDoctorCallRemainingSeconds(x.DoctorCallExpiresAt, serverNowUtc),
                ScreeningCompletedAt = x.ScreeningCompletedAt,
                ConsultationId = consultation?.Id,
                ConsultationNumber = consultation?.ConsultationNumber,
                ConsultationStatus = consultation?.ConsultationStatus,
                ConsultationStartedAt = x.ConsultationStartedAt,
                ConsultationCompletedAt = x.ConsultationCompletedAt,
                SkipCount = x.SkipCount,
                LastSkippedAt = x.LastSkippedAt,
                SkipReason = x.SkipReason,
                RequeueCount = x.RequeueCount,
                NoShowAt = x.NoShowAt,
                NoShowReason = x.NoShowReason,
                IsPriorityQueue = x.IsPriorityQueue,
                IsMemberQueue = x.PatientMembershipIdSnapshot.HasValue,
                QueueAudience = x.QueueAudienceSnapshot,
                IsDoctorRequired = x.IsDoctorRequired,
                CanCall = CanCallDoctor(x, serverNowUtc),
                CanSkip = CanSkipDoctor(x, serverNowUtc),
                CanNoShow = CanNoShowDoctor(x, serverNowUtc),
                CanStartConsultation = CanStartConsultationDoctor(x),
                CanFinishConsultation = CanFinishConsultationDoctor(x),
                PaymentType = paymentType,
                PaymentTypeName = BuildPaymentTypeDisplayName(paymentType, paymentSourceName, encounter?.PaymentMethod?.PaymentMethodName),
                PaymentMethodId = encounter?.PaymentMethodId,
                PaymentMethodName = encounter?.PaymentMethod?.PaymentMethodName,
                PaymentSourceNameSnapshot = paymentSourceName,
                PatientInsuranceId = encounter?.PaymentSource?.PatientInsuranceId,
                InsuranceProviderId = encounter?.PaymentSource?.InsuranceProviderId,
                InsuranceProviderName = encounter?.PaymentSource?.InsuranceProvider?.InsuranceProviderName
                    ?? encounter?.PaymentSource?.PaymentSourceNameSnapshot,
                IsInsuranceEligible = encounter?.PaymentSource?.IsEligible ?? paymentType == EncounterPaymentType.Cash,
                IsInsurancePolicyActive = encounter?.PaymentSource?.IsPolicyActive ?? false,
                PrimaryGuarantorNameSnapshot = primaryPayer.PrimaryGuarantorName,
                PrimaryGuarantorTypeSnapshot = primaryPayer.PrimaryGuarantorTypeName,
                IsInsurancePatient = primaryPayer.IsInsurancePatient,
                IsCompanyPatient = primaryPayer.IsCompanyPatient,
                GenderName = BuildGenderName(x.Patient?.Gender),
                BirthDate = x.Patient?.BirthDate,
                HasAllergy = patientContext.HasAllergy,
                AllergySummary = patientContext.AllergySummary,
                PatientPhotoPath = patientContext.PatientPhotoPath,
                IdentityDocumentPath = patientContext.IdentityDocumentPath,
                InsuranceCardImagePath = patientContext.InsuranceCardImagePath,
                PatientTotalVisitCount = totalVisitCount,
                PatientVisitNumber = totalVisitCount,
                ChiefComplaint = encounter?.ChiefComplaint,
                AgeTextAtEncounter = encounter?.AgeTextAtEncounter,
                AgeCategoryCodeSnapshot = encounter?.AgeCategoryCodeSnapshot,
                AgeCategoryNameSnapshot = encounter?.AgeCategoryNameSnapshot,
                Notes = x.Notes,
                CreateDateTime = x.CreateDateTime
            };
        }

        private async Task<IReadOnlyDictionary<Guid, DoctorWorkforceCredentialSnapshot>> BuildDoctorCredentialSnapshotsAsync(List<Guid> workforceProfileIds)
        {
            if (workforceProfileIds.Count == 0)
            {
                return new Dictionary<Guid, DoctorWorkforceCredentialSnapshot>();
            }

            var credentialRows = await _dbContext.Set<WfpCredentialLicense>()
                .AsNoTracking()
                .Where(x =>
                    !x.IsDelete &&
                    x.IsActive &&
                    workforceProfileIds.Contains(x.WorkforceProfileId) &&
                    (x.LicenseType == "STR" || x.LicenseType == "SIP"))
                .Select(x => new DoctorCredentialLicenseSnapshot
                {
                    Id = x.Id,
                    WorkforceProfileId = x.WorkforceProfileId,
                    LicenseType = x.LicenseType,
                    LicenseNumber = x.LicenseNumber,
                    IssueDate = x.IssueDate,
                    ExpiredDate = x.ExpiredDate,
                    PracticeLocation = x.PracticeLocation,
                    VerificationStatus = x.VerificationStatus,
                    IsVerified = x.IsVerified,
                    IsPrimary = x.IsPrimary,
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime
                })
                .ToListAsync();

            var today = AppDateTimeHelper.OperationalDate().Date;

            foreach (var item in credentialRows)
            {
                item.IsExpired = item.ExpiredDate.Date < today;
                item.IsCurrentlyValid = item.IsActive &&
                    item.IsVerified &&
                    item.VerificationStatus == CredentialVerificationStatus.Verified &&
                    item.ExpiredDate.Date >= today;
            }

            return credentialRows
                .GroupBy(x => x.WorkforceProfileId)
                .ToDictionary(
                    x => x.Key,
                    x => new DoctorWorkforceCredentialSnapshot
                    {
                        Str = SelectPreferredCredential(x, "STR"),
                        Sip = SelectPreferredCredential(x, "SIP")
                    });
        }

        private static DoctorCredentialLicenseSnapshot? SelectPreferredCredential(
            IEnumerable<DoctorCredentialLicenseSnapshot> credentials,
            string licenseType)
        {
            return credentials
                .Where(x => x.LicenseType.Equals(licenseType, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(x => x.IsCurrentlyValid)
                .ThenByDescending(x => x.IsPrimary)
                .ThenByDescending(x => x.IsVerified)
                .ThenBy(x => x.IsExpired)
                .ThenByDescending(x => x.ExpiredDate)
                .ThenByDescending(x => x.IssueDate)
                .ThenByDescending(x => x.CreateDateTime)
                .FirstOrDefault();
        }

        private static string ResolveDoctorPhotoPath(Guid? doctorId, IReadOnlyDictionary<Guid, string> doctorPhotoPaths)
        {
            if (doctorId.HasValue && doctorId.Value != Guid.Empty &&
                doctorPhotoPaths.TryGetValue(doctorId.Value, out var photoPath) &&
                !string.IsNullOrWhiteSpace(photoPath))
            {
                return photoPath.Trim();
            }

            return DefaultDoctorProfilePhotoPathFallback;
        }

        private static string BuildPaymentTypeDisplayName(
            EncounterPaymentType paymentType,
            string? paymentSourceName,
            string? paymentMethodName)
        {
            var normalizedPaymentSourceName = NormalizeNullableText(paymentSourceName);
            if (normalizedPaymentSourceName != null)
            {
                return normalizedPaymentSourceName;
            }

            var methodName = NormalizeNullableText(paymentMethodName);
            if (methodName != null)
            {
                return methodName;
            }

            return paymentType == EncounterPaymentType.Insurance
                ? "Asuransi"
                : "Tunai";
        }

        private sealed class DoctorUserPhotoSnapshot
        {
            public Guid DoctorId { get; set; }
            public string? ProfilePhotoPath { get; set; }
            public bool IsActive { get; set; }
            public DateTime LastUpdatedAt { get; set; }
        }

        private sealed class DoctorCallScope
        {
            public Guid ScopeId { get; private set; }
            public Guid? ClusterId { get; private set; }
            public Guid ClinicId { get; private set; }

            public static DoctorCallScope ForCluster(Guid clusterId, Guid clinicId)
            {
                return new DoctorCallScope
                {
                    ScopeId = clusterId,
                    ClusterId = clusterId,
                    ClinicId = clinicId
                };
            }

            public static DoctorCallScope ForClinic(Guid clinicId)
            {
                return new DoctorCallScope
                {
                    ScopeId = clinicId,
                    ClusterId = null,
                    ClinicId = clinicId
                };
            }
        }

        private sealed class DoctorWorkforceCredentialSnapshot
        {
            public static DoctorWorkforceCredentialSnapshot Empty { get; } = new();

            public DoctorCredentialLicenseSnapshot? Str { get; set; }
            public DoctorCredentialLicenseSnapshot? Sip { get; set; }
        }

        private sealed class DoctorCredentialLicenseSnapshot
        {
            public Guid Id { get; set; }
            public Guid WorkforceProfileId { get; set; }
            public string LicenseType { get; set; } = string.Empty;
            public string LicenseNumber { get; set; } = string.Empty;
            public DateTime IssueDate { get; set; }
            public DateTime ExpiredDate { get; set; }
            public string? PracticeLocation { get; set; }
            public CredentialVerificationStatus VerificationStatus { get; set; }
            public bool IsVerified { get; set; }
            public bool IsPrimary { get; set; }
            public bool IsActive { get; set; }
            public bool IsExpired { get; set; }
            public bool IsCurrentlyValid { get; set; }
            public DateTime CreateDateTime { get; set; }
        }

        private sealed class DoctorConsultationQueueSnapshot
        {
            public Guid Id { get; set; }
            public Guid QueueId { get; set; }
            public string ConsultationNumber { get; set; } = string.Empty;
            public DoctorConsultationStatus ConsultationStatus { get; set; }
            public bool IsActive { get; set; }
            public DateTime UpdatedAt { get; set; }
        }

        private static DoctorQueueActionResponse BuildActionResponse(
            RegQueue queue,
            string message,
            QueueVoiceGenerateResponse? voiceResult = null,
            DoctorQueueCallLockResponse? callLock = null,
            TrxDoctorConsultation? consultation = null)
        {
            var serverNowUtc = DateTime.UtcNow;

            return new DoctorQueueActionResponse
            {
                QueueId = queue.Id,
                EncounterId = queue.EncounterId,
                QueueStatus = queue.QueueStatus,
                QueueStatusName = queue.QueueStatus.ToString(),
                EncounterStatus = queue.Encounter?.EncounterStatus ?? EncounterStatus.Registered,
                EncounterStatusName = (queue.Encounter?.EncounterStatus ?? EncounterStatus.Registered).ToString(),
                DoctorCallAttemptCount = queue.DoctorCallAttemptCount,
                DoctorCallExpiresAt = queue.DoctorCallExpiresAt,
                ServerNowUtc = serverNowUtc,
                DoctorCallRemainingSeconds = CalculateDoctorCallRemainingSeconds(queue.DoctorCallExpiresAt, serverNowUtc),
                SkipCount = queue.SkipCount,
                LastSkippedAt = queue.LastSkippedAt,
                NoShowAt = queue.NoShowAt,
                CanCall = CanCallDoctor(queue, serverNowUtc),
                CanSkip = CanSkipDoctor(queue, serverNowUtc),
                CanNoShow = CanNoShowDoctor(queue, serverNowUtc),
                CanStartConsultation = CanStartConsultationDoctor(queue),
                CanFinishConsultation = CanFinishConsultationDoctor(queue),
                ConsultationId = consultation?.Id,
                ConsultationNumber = consultation?.ConsultationNumber,
                ConsultationStatus = consultation?.ConsultationStatus,
                ConsultationStartedAt = queue.ConsultationStartedAt,
                ConsultationCompletedAt = queue.ConsultationCompletedAt,
                IsDoctorCallClusterLocked = callLock?.IsLocked ?? false,
                DoctorCallScopeId = callLock?.ScopeId,
                DoctorCallClusterId = callLock?.ClusterId,
                ActiveClusterDoctorCallQueueId = callLock?.ActiveQueueId,
                ActiveClusterDoctorId = callLock?.ActiveDoctorId,
                ActiveClusterDoctorName = callLock?.ActiveDoctorName,
                ActiveClusterClinicId = callLock?.ActiveClinicId,
                ActiveClusterClinicName = callLock?.ActiveClinicName,
                DoctorCallClusterExpiresAt = callLock?.ExpiresAt,
                DoctorCallClusterRemainingSeconds = callLock?.RemainingSeconds ?? 0,
                DoctorCallDurationSeconds = DoctorCallDurationSeconds,
                Message = message,
                VoiceEnabled = voiceResult?.Enabled ?? false,
                VoiceGenerated = voiceResult?.Generated ?? false,
                VoiceFromCache = voiceResult?.FromCache ?? false,
                VoiceText = voiceResult?.Text,
                VoiceAudioUrl = voiceResult?.AudioUrl,
                VoiceAudioDownloadUrl = voiceResult?.DownloadUrl,
                VoiceAudioFileName = voiceResult?.FileName,
                VoiceDateKey = voiceResult?.DateKey,
                VoiceContentType = voiceResult?.ContentType,
                VoiceErrorMessage = voiceResult?.ErrorMessage
            };
        }

        private static bool IsDoctorCallTimerRunning(RegQueue queue, DateTime serverNowUtc)
        {
            return queue.QueueStatus == QueueStatus.CalledByDoctor &&
                   queue.DoctorCallExpiresAt.HasValue &&
                   queue.DoctorCallExpiresAt.Value > serverNowUtc;
        }

        private static bool CanCallDoctor(RegQueue queue, DateTime serverNowUtc)
        {
            return (queue.QueueStatus == QueueStatus.WaitingForDoctor ||
                    queue.QueueStatus == QueueStatus.CalledByDoctor ||
                    queue.QueueStatus == QueueStatus.Skipped) &&
                   !IsDoctorCallTimerRunning(queue, serverNowUtc);
        }

        private static bool CanSkipDoctor(RegQueue queue, DateTime serverNowUtc)
        {
            return queue.QueueStatus == QueueStatus.CalledByDoctor &&
                   queue.DoctorCallAttemptCount > 0 &&
                   queue.LastDoctorCalledAt.HasValue &&
                   !IsDoctorCallTimerRunning(queue, serverNowUtc);
        }

        private static bool CanNoShowDoctor(RegQueue queue, DateTime serverNowUtc)
        {
            return (queue.SkipCount > 0 || queue.LastSkippedAt.HasValue) &&
                   (queue.QueueStatus == QueueStatus.Skipped || queue.QueueStatus == QueueStatus.CalledByDoctor) &&
                   !IsDoctorCallTimerRunning(queue, serverNowUtc);
        }

        private static bool CanStartConsultationDoctor(RegQueue queue)
        {
            return queue.QueueStatus == QueueStatus.WaitingForDoctor ||
                   queue.QueueStatus == QueueStatus.CalledByDoctor;
        }

        private static bool CanFinishConsultationDoctor(RegQueue queue)
        {
            return queue.QueueStatus == QueueStatus.InConsultation;
        }

        private static int CalculateDoctorCallRemainingSeconds(DateTime? expiresAt, DateTime serverNowUtc)
        {
            if (!expiresAt.HasValue) return 0;

            var remainingSeconds = (int)Math.Ceiling((expiresAt.Value - serverNowUtc).TotalSeconds);

            if (remainingSeconds <= 0) return 0;
            return Math.Min(DoctorCallDurationSeconds, remainingSeconds);
        }

        private static List<DoctorQueueStatusOptionResponse> BuildQueueStatusOptions()
        {
            return DoctorWorkflowStatuses
                .Select(x => new DoctorQueueStatusOptionResponse { Value = Convert.ToInt32(x), Name = x.ToString(), Label = x.ToString() })
                .ToList();
        }

        private IActionResult QueueNotFound()
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Antrean tidak ditemukan atau tidak termasuk dokter login."));
        }

        private static (int PageNumber, int PageSize) NormalizePaging(int pageNumber, int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 25;
            if (pageSize > 100) pageSize = 100;
            return (pageNumber, pageSize);
        }

        private static string? NormalizeNullableText(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private static string? BuildGenderName(Enum? gender)
        {
            if (gender == null) return null;
            var display = gender.GetType().GetMember(gender.ToString()).FirstOrDefault()?
                .GetCustomAttributes(typeof(System.ComponentModel.DataAnnotations.DisplayAttribute), false)
                .OfType<System.ComponentModel.DataAnnotations.DisplayAttribute>()
                .FirstOrDefault();
            return display?.Name ?? gender.ToString();
        }

        private static string? MergeNotes(string? currentNotes, string? newNotes)
        {
            var normalized = NormalizeNullableText(newNotes);
            if (normalized == null) return currentNotes;
            return string.IsNullOrWhiteSpace(currentNotes) ? normalized : currentNotes.Trim() + Environment.NewLine + normalized;
        }

        private Guid GetCurrentUserId()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("user_id");
            return Guid.TryParse(userIdValue, out var userId) ? userId : Guid.Empty;
        }
    }
}

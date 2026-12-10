using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services
{
    public class EarlyLeavePermissionServiceResult<T>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static EarlyLeavePermissionServiceResult<T> Ok(
            T data,
            string message = "Berhasil.",
            int statusCode = StatusCodes.Status200OK)
        {
            return new EarlyLeavePermissionServiceResult<T>
            {
                Success = true,
                StatusCode = statusCode,
                Message = message,
                Data = data
            };
        }

        public static EarlyLeavePermissionServiceResult<T> Fail(
            int statusCode,
            string message)
        {
            return new EarlyLeavePermissionServiceResult<T>
            {
                Success = false,
                StatusCode = statusCode,
                Message = message,
                Data = default
            };
        }
    }

    /// <summary>
    /// Service pengelolaan permohonan izin pulang cepat administratif non-deductible dan waiver pinalti presensi (BE-HRD-108, HRD-DEC-107, menutup HRD-Q-47).
    /// </summary>
    public class EarlyLeavePermissionService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EarlyLeavePermissionService> _logger;

        public EarlyLeavePermissionService(
            ApplicationDbContext context,
            ILogger<EarlyLeavePermissionService> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<EarlyLeavePermissionPagedResponse> GetPagedAsync(
            EarlyLeavePermissionQueryRequest query,
            CancellationToken cancellationToken = default)
        {
            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize < 1 ? 20 : (query.PageSize > 100 ? 100 : query.PageSize);

            var dbQuery = _context.Set<HrdEarlyLeavePermission>()
                .Include(p => p.WorkforceProfile)
                .Include(p => p.AttendanceDaily)
                .Include(p => p.ApprovedByWorkforce)
                .Where(p => !p.IsDelete)
                .AsNoTracking();

            if (query.WorkforceProfileId.HasValue)
            {
                dbQuery = dbQuery.Where(p => p.WorkforceProfileId == query.WorkforceProfileId.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                var trimmedStatus = query.Status.Trim();
                dbQuery = dbQuery.Where(p => p.Status == trimmedStatus);
            }

            if (query.StartDate.HasValue)
            {
                dbQuery = dbQuery.Where(p => p.AttendanceDaily != null && p.AttendanceDaily.AttendanceDate >= query.StartDate.Value);
            }

            if (query.EndDate.HasValue)
            {
                dbQuery = dbQuery.Where(p => p.AttendanceDaily != null && p.AttendanceDaily.AttendanceDate <= query.EndDate.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.SearchTerm))
            {
                var term = query.SearchTerm.Trim().ToLower();
                dbQuery = dbQuery.Where(p =>
                    (p.WorkforceProfile != null && (p.WorkforceProfile.DisplayName.ToLower().Contains(term) || p.WorkforceProfile.ProfileCode.ToLower().Contains(term))) ||
                    p.Reason.ToLower().Contains(term));
            }

            var totalData = await dbQuery.CountAsync(cancellationToken);
            var totalPage = (int)Math.Ceiling(totalData / (double)pageSize);

            var items = await dbQuery
                .OrderByDescending(p => p.RequestedEarlyLeaveAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new EarlyLeavePermissionResponse
                {
                    Id = p.Id,
                    AttendanceDailyId = p.AttendanceDailyId,
                    WorkforceProfileId = p.WorkforceProfileId,
                    EmployeeName = p.WorkforceProfile != null ? p.WorkforceProfile.DisplayName : string.Empty,
                    EmployeeNik = p.WorkforceProfile != null ? p.WorkforceProfile.ProfileCode : string.Empty,
                    DepartmentName = p.AttendanceDaily != null && p.AttendanceDaily.Department != null ? p.AttendanceDaily.Department.DepartmentName : null,
                    AttendanceDate = p.AttendanceDaily != null ? p.AttendanceDaily.AttendanceDate : default,
                    ScheduledCheckInAt = p.AttendanceDaily != null ? p.AttendanceDaily.ScheduledCheckInAt : null,
                    ScheduledCheckOutAt = p.AttendanceDaily != null ? p.AttendanceDaily.ScheduledCheckOutAt : null,
                    RequestedEarlyLeaveAt = p.RequestedEarlyLeaveAt,
                    Reason = p.Reason,
                    Status = p.Status,
                    ApprovedByWorkforceId = p.ApprovedByWorkforceId,
                    ApproverName = p.ApprovedByWorkforce != null ? p.ApprovedByWorkforce.DisplayName : null,
                    ApprovedAt = p.ApprovedAt,
                    RejectionReason = p.RejectionReason,
                    IsDeductible = p.IsDeductible,
                    IsActive = p.IsActive,
                    CreateDateTime = p.CreateDateTime,
                    CancelDateTime = p.CancelDateTime
                })
                .ToListAsync(cancellationToken);

            return new EarlyLeavePermissionPagedResponse
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = totalPage,
                Items = items
            };
        }

        public async Task<EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var entity = await _context.Set<HrdEarlyLeavePermission>()
                .Include(p => p.WorkforceProfile)
                .Include(p => p.AttendanceDaily)
                    .ThenInclude(d => d!.Department)
                .Include(p => p.ApprovedByWorkforce)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDelete, cancellationToken);

            if (entity == null)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    "Permohonan izin pulang cepat tidak ditemukan.");
            }

            var response = new EarlyLeavePermissionResponse
            {
                Id = entity.Id,
                AttendanceDailyId = entity.AttendanceDailyId,
                WorkforceProfileId = entity.WorkforceProfileId,
                EmployeeName = entity.WorkforceProfile?.DisplayName ?? string.Empty,
                EmployeeNik = entity.WorkforceProfile?.ProfileCode ?? string.Empty,
                DepartmentName = entity.AttendanceDaily?.Department?.DepartmentName,
                AttendanceDate = entity.AttendanceDaily?.AttendanceDate ?? default,
                ScheduledCheckInAt = entity.AttendanceDaily?.ScheduledCheckInAt,
                ScheduledCheckOutAt = entity.AttendanceDaily?.ScheduledCheckOutAt,
                RequestedEarlyLeaveAt = entity.RequestedEarlyLeaveAt,
                Reason = entity.Reason,
                Status = entity.Status,
                ApprovedByWorkforceId = entity.ApprovedByWorkforceId,
                ApproverName = entity.ApprovedByWorkforce?.DisplayName,
                ApprovedAt = entity.ApprovedAt,
                RejectionReason = entity.RejectionReason,
                IsDeductible = entity.IsDeductible,
                IsActive = entity.IsActive,
                CreateDateTime = entity.CreateDateTime,
                CancelDateTime = entity.CancelDateTime
            };

            return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Ok(response);
        }

        public async Task<EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>> CreateAsync(
            CreateEarlyLeavePermissionRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            if (request.AttendanceDailyId == Guid.Empty || request.WorkforceProfileId == Guid.Empty)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "AttendanceDailyId dan WorkforceProfileId wajib diisi.");
            }

            if (string.IsNullOrWhiteSpace(request.Reason))
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Alasan permohonan izin pulang cepat wajib diisi.");
            }

            var daily = await _context.Set<HrdAttendanceDaily>()
                .Include(d => d.WorkforceProfile)
                .FirstOrDefaultAsync(d => d.Id == request.AttendanceDailyId && !d.IsDelete, cancellationToken);

            if (daily == null)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    "Rekaman kehadiran harian (AttendanceDaily) tidak ditemukan.");
            }

            if (daily.WorkforceProfileId != request.WorkforceProfileId)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "WorkforceProfileId tidak cocok dengan data kehadiran harian yang dipilih.");
            }

            // Guard HRD-DEC-028: Periode kehadiran tertutup
            var isPeriodClosed = await _context.Set<HrdAttendancePeriod>().AsNoTracking()
                .AnyAsync(p => p.StartDate <= daily.AttendanceDate && p.EndDate >= daily.AttendanceDate &&
                               p.PeriodStatus == AttendanceValueConstants.AttendancePeriodStatus.Closed &&
                               !p.IsDelete, cancellationToken);
            if (isPeriodClosed)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Periode kehadiran untuk tanggal {daily.AttendanceDate:yyyy-MM-dd} telah ditutup (Closed). Permohonan izin pulang cepat ditolak.");
            }

            // Validasi jadwal
            if (daily.ScheduledCheckInAt.HasValue && request.RequestedEarlyLeaveAt < daily.ScheduledCheckInAt.Value)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Jam izin pulang cepat tidak boleh lebih awal dari jam mulai kerja yang dijadwalkan.");
            }

            // Guard duplicate active request
            var existingActive = await _context.Set<HrdEarlyLeavePermission>().AsNoTracking()
                .AnyAsync(p => p.AttendanceDailyId == daily.Id &&
                               p.Status != "Rejected" &&
                               p.Status != "Cancelled" &&
                               !p.IsDelete, cancellationToken);
            if (existingActive)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Sudah ada permohonan izin pulang cepat yang sedang aktif atau telah disetujui untuk hari ini.");
            }

            var entity = new HrdEarlyLeavePermission
            {
                Id = Guid.NewGuid(),
                AttendanceDailyId = daily.Id,
                WorkforceProfileId = request.WorkforceProfileId,
                RequestedEarlyLeaveAt = request.RequestedEarlyLeaveAt,
                Reason = request.Reason.Trim(),
                Status = "Submitted",
                IsDeductible = false, // Menutup HRD-Q-47 & HRD-DEC-107: Tidak memotong saldo cuti tahunan
                IsActive = true,
                CreateBy = currentUserId,
                CreateDateTime = DateTime.UtcNow
            };

            daily.EarlyLeavePermissionId = entity.Id;

            _context.Set<HrdEarlyLeavePermission>().Add(entity);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Permohonan izin pulang cepat non-deductible diajukan: {PermissionId} untuk pegawai {WorkforceProfileId} pada tanggal {AttendanceDate}",
                entity.Id, entity.WorkforceProfileId, daily.AttendanceDate);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>> ApproveAsync(
            Guid id,
            ApproveEarlyLeavePermissionRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await _context.Set<HrdEarlyLeavePermission>()
                .Include(p => p.AttendanceDaily)
                    .ThenInclude(d => d!.Exceptions)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDelete, cancellationToken);

            if (entity == null)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    "Permohonan izin pulang cepat tidak ditemukan.");
            }

            if (await IsOwnRequestAsync(currentUserId, entity.WorkforceProfileId, cancellationToken))
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(StatusCodes.Status403Forbidden, SelfDecisionMessage);
            }

            if (entity.Status != "Submitted" && entity.Status != "Draft")
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"Permohonan tidak dapat disetujui karena berstatus '{entity.Status}'.");
            }

            var daily = entity.AttendanceDaily;
            if (daily != null)
            {
                // Guard HRD-DEC-028: Periode kehadiran tertutup
                var isPeriodClosed = await _context.Set<HrdAttendancePeriod>().AsNoTracking()
                    .AnyAsync(p => p.StartDate <= daily.AttendanceDate && p.EndDate >= daily.AttendanceDate &&
                                   p.PeriodStatus == AttendanceValueConstants.AttendancePeriodStatus.Closed &&
                                   !p.IsDelete, cancellationToken);
                if (isPeriodClosed)
                {
                    return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                        StatusCodes.Status409Conflict,
                        $"Periode kehadiran untuk tanggal {daily.AttendanceDate:yyyy-MM-dd} telah ditutup (Closed). Persetujuan izin pulang cepat ditolak.");
                }

                // Tandai flag pada HrdAttendanceDaily
                daily.IsEarlyLeave = true;
                daily.EarlyLeavePermissionId = entity.Id;

                // Acceptance criteria 3: Mengaktifkan flag waiver penalti presensi (Waived) pada exceptions terkait
                if (daily.Exceptions != null)
                {
                    var earlyExceptions = daily.Exceptions
                        .Where(e => (e.ExceptionType == "EarlyLeave" || e.ExceptionType == "MissingCheckOut") &&
                                    e.ExceptionStatus != "Closed" &&
                                    !e.IsDelete)
                        .ToList();

                    foreach (var exc in earlyExceptions)
                    {
                        exc.ExceptionStatus = "Waived";
                        exc.IsPayrollBlocking = false;
                        exc.ResolvedAt = DateTime.UtcNow;
                        exc.ResolvedByUserId = currentUserId;
                        exc.ResolutionNote = $"[Waiver] Izin pulang cepat non-deductible disetujui (HRD-DEC-107). Catatan: {request.ApprovalNote ?? entity.Reason}";
                    }
                }
            }

            entity.Status = "Approved";
            // PLAN-REPAIR-028 M10 (VR-PK-36): pemutus = profil pegawai akun login; isian approverWorkforceProfileId dari klien diabaikan.
            entity.ApprovedByWorkforceId = await ResolveActorProfileIdAsync(currentUserId, cancellationToken);
            entity.ApprovedAt = DateTime.UtcNow;
            entity.UpdateBy = currentUserId;
            entity.UpdateDateTime = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Permohonan izin pulang cepat {PermissionId} disetujui oleh {ApproverId} dengan waiver penalti presensi.",
                entity.Id, entity.ApprovedByWorkforceId);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        public async Task<EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>> RejectAsync(
            Guid id,
            RejectEarlyLeavePermissionRequest request,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await _context.Set<HrdEarlyLeavePermission>()
                .Include(p => p.AttendanceDaily)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDelete, cancellationToken);

            if (entity == null)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    "Permohonan izin pulang cepat tidak ditemukan.");
            }

            if (await IsOwnRequestAsync(currentUserId, entity.WorkforceProfileId, cancellationToken))
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(StatusCodes.Status403Forbidden, SelfDecisionMessage);
            }

            if (entity.Status != "Submitted" && entity.Status != "Draft")
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"Permohonan tidak dapat ditolak karena berstatus '{entity.Status}'.");
            }

            if (string.IsNullOrWhiteSpace(request.RejectionReason))
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Alasan penolakan izin pulang cepat wajib diisi.");
            }

            if (entity.AttendanceDaily != null && entity.AttendanceDaily.EarlyLeavePermissionId == entity.Id)
            {
                entity.AttendanceDaily.EarlyLeavePermissionId = null;
            }

            entity.Status = "Rejected";
            entity.RejectionReason = request.RejectionReason.Trim();
            // PLAN-REPAIR-028 M10 (VR-PK-36): pemutus = profil pegawai akun login; isian approverWorkforceProfileId dari klien diabaikan.
            entity.ApprovedByWorkforceId = await ResolveActorProfileIdAsync(currentUserId, cancellationToken);
            entity.ApprovedAt = DateTime.UtcNow;
            entity.UpdateBy = currentUserId;
            entity.UpdateDateTime = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Permohonan izin pulang cepat {PermissionId} ditolak oleh {ApproverId}. Alasan: {Reason}",
                entity.Id, entity.ApprovedByWorkforceId, request.RejectionReason);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        // ---------------------------------------------------------------- Layanan Mandiri (HRD-DEC-252, desain 39.9.3)
        // Identitas pegawai hanya dari sesi (VR-PK-34): controller ESS meneruskan WorkforceProfileId akun login.

        private const string SelfProfileMissingMessage = "Akun ini belum terhubung ke profil pegawai.";
        private const string SelfDecisionMessage = "Anda tidak dapat memutuskan pengajuan Anda sendiri.";
        private const string NotFoundMessage = "Permohonan izin pulang cepat tidak ditemukan.";
        private const int SelfMaxPageSize = 100;
        private const int MaxReasonLength = 500;

        public async Task<EarlyLeavePermissionServiceResult<EarlyLeavePermissionPagedResponse>> GetPagedForSelfAsync(
            Guid? workforceProfileId,
            DateOnly? fromDate,
            DateOnly? toDate,
            string? status,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            if (!await IsActiveProfileAsync(workforceProfileId, cancellationToken))
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionPagedResponse>.Fail(StatusCodes.Status404NotFound, SelfProfileMissingMessage);
            }

            var page = await GetPagedAsync(new EarlyLeavePermissionQueryRequest
            {
                WorkforceProfileId = workforceProfileId!.Value,
                StartDate = fromDate,
                EndDate = toDate,
                Status = status,
                PageNumber = pageNumber,
                PageSize = Math.Clamp(pageSize, 1, SelfMaxPageSize)
            }, cancellationToken);

            return EarlyLeavePermissionServiceResult<EarlyLeavePermissionPagedResponse>.Ok(page, "Daftar izin pulang cepat Anda berhasil diambil.");
        }

        /// <summary>Detail milik sendiri; pengajuan pegawai lain diperlakukan tidak ditemukan (404).</summary>
        public async Task<EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>> GetByIdForSelfAsync(
            Guid id,
            Guid? workforceProfileId,
            CancellationToken cancellationToken = default)
        {
            if (!await IsActiveProfileAsync(workforceProfileId, cancellationToken))
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(StatusCodes.Status404NotFound, SelfProfileMissingMessage);
            }

            var result = await GetByIdAsync(id, cancellationToken);
            return result.Success && result.Data!.WorkforceProfileId != workforceProfileId!.Value
                ? EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(StatusCodes.Status404NotFound, NotFoundMessage)
                : result;
        }

        /// <summary>
        /// Pegawai mengajukan izin pulang cepat untuk dirinya (VR-PK-32): rekap harian miliknya pada tanggal itu wajib ada dan
        /// belum terkunci, lalu aturan <see cref="CreateAsync"/> yang sama dengan layar HR.
        /// </summary>
        public async Task<EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>> CreateForSelfAsync(
            Guid? workforceProfileId,
            DateOnly attendanceDate,
            DateTime requestedEarlyLeaveAt,
            string? reason,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            if (!await IsActiveProfileAsync(workforceProfileId, cancellationToken))
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(StatusCodes.Status404NotFound, SelfProfileMissingMessage);
            }

            if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > MaxReasonLength)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Alasan izin pulang cepat wajib diisi, paling banyak 500 karakter.");
            }

            var profileId = workforceProfileId!.Value;
            var daily = await _context.Set<HrdAttendanceDaily>()
                .AsNoTracking()
                .Where(d => d.WorkforceProfileId == profileId && d.AttendanceDate == attendanceDate && !d.IsDelete)
                .OrderBy(d => d.ScheduledCheckInAt)
                .Select(d => new { d.Id, d.IsLocked })
                .FirstOrDefaultAsync(cancellationToken);

            if (daily == null)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Belum ada jadwal atau rekap kehadiran Anda pada tanggal ini.");
            }

            var isPeriodClosed = await _context.Set<HrdAttendancePeriod>().AsNoTracking()
                .AnyAsync(p => p.StartDate <= attendanceDate && p.EndDate >= attendanceDate &&
                               p.PeriodStatus == AttendanceValueConstants.AttendancePeriodStatus.Closed &&
                               !p.IsDelete, cancellationToken);
            if (daily.IsLocked || isPeriodClosed)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Periode kehadiran tanggal ini sudah ditutup.");
            }

            return await CreateAsync(new CreateEarlyLeavePermissionRequest
            {
                AttendanceDailyId = daily.Id,
                WorkforceProfileId = profileId,
                RequestedEarlyLeaveAt = requestedEarlyLeaveAt,
                Reason = reason.Trim()
            }, currentUserId, cancellationToken);
        }

        /// <summary>
        /// Pemohon membatalkan pengajuannya yang masih Submitted (VR-PK-33). Alasan wajib (1–500 karakter); kontrak v31 tidak
        /// menyediakan kolom maupun ruas log untuk alasan ini, sehingga hanya divalidasi.
        /// </summary>
        public async Task<EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>> CancelBySelfAsync(
            Guid id,
            Guid? workforceProfileId,
            string? cancelReason,
            Guid currentUserId,
            CancellationToken cancellationToken = default)
        {
            if (!await IsActiveProfileAsync(workforceProfileId, cancellationToken))
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(StatusCodes.Status404NotFound, SelfProfileMissingMessage);
            }

            var profileId = workforceProfileId!.Value;
            var entity = await _context.Set<HrdEarlyLeavePermission>()
                .Include(p => p.AttendanceDaily)
                .FirstOrDefaultAsync(p => p.Id == id && p.WorkforceProfileId == profileId && !p.IsDelete, cancellationToken);

            if (entity == null)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(StatusCodes.Status404NotFound, NotFoundMessage);
            }

            if (string.IsNullOrWhiteSpace(cancelReason) || cancelReason.Trim().Length > MaxReasonLength)
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Alasan pembatalan wajib diisi.");
            }

            if (entity.Status != "Submitted")
            {
                return EarlyLeavePermissionServiceResult<EarlyLeavePermissionResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Pengajuan sudah diputuskan dan tidak dapat dibatalkan.");
            }

            // Sama dengan penolakan: rekap harian tidak lagi menunjuk izin yang tidak berlaku.
            if (entity.AttendanceDaily != null && entity.AttendanceDaily.EarlyLeavePermissionId == entity.Id)
            {
                entity.AttendanceDaily.EarlyLeavePermissionId = null;
            }

            var now = DateTime.UtcNow;
            entity.Status = "Cancelled";
            entity.IsCancel = true;
            entity.CancelBy = currentUserId;
            entity.CancelDateTime = now;
            entity.UpdateBy = currentUserId;
            entity.UpdateDateTime = now;

            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Permohonan izin pulang cepat {PermissionId} dibatalkan pemohon {WorkforceProfileId}.", entity.Id, entity.WorkforceProfileId);

            return await GetByIdAsync(entity.Id, cancellationToken);
        }

        private async Task<bool> IsActiveProfileAsync(Guid? workforceProfileId, CancellationToken cancellationToken)
        {
            if (!workforceProfileId.HasValue)
            {
                return false;
            }

            var profileId = workforceProfileId.Value;
            return await _context.Set<MstWorkforceProfile>().AsNoTracking()
                .AnyAsync(w => w.Id == profileId && w.IsActive && !w.IsDelete, cancellationToken);
        }

        // PLAN-REPAIR-028 M10: profil pegawai akun login (null bila akun tidak terhubung data pegawai, mis. superadmin).
        private Task<Guid?> ResolveActorProfileIdAsync(Guid currentUserId, CancellationToken cancellationToken) =>
            _context.Users.AsNoTracking()
                .Where(u => u.Id == currentUserId)
                .Select(u => u.WorkforceProfileId)
                .FirstOrDefaultAsync(cancellationToken);

        // VR-PK-36 (prinsip VR-WF-02): profil pegawai pemutus ditentukan dari akun login, bukan dari body request.
        private async Task<bool> IsOwnRequestAsync(Guid currentUserId, Guid ownerWorkforceProfileId, CancellationToken cancellationToken)
        {
            var profileId = await _context.Users.AsNoTracking()
                .Where(u => u.Id == currentUserId)
                .Select(u => u.WorkforceProfileId)
                .FirstOrDefaultAsync(cancellationToken);
            return profileId.HasValue && profileId.Value == ownerWorkforceProfileId;
        }
    }
}

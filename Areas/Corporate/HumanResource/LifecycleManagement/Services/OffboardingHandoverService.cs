using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services
{
    public class OffboardingHandoverService
    {
        public const string OffboardingChecklistSequenceKey = "HRD_LC_OFFBOARDING_CHECKLIST";
        public const string OffboardingChecklistPrefix = "OFB";

        private readonly ApplicationDbContext _dbContext;
        private readonly QuilvianSystemBackend.Services.Security.AccessPermissionService _accessPermissionService;
        private readonly NumberSeriesAllocator? _numberSeriesAllocator;

        public OffboardingHandoverService(
            ApplicationDbContext dbContext,
            QuilvianSystemBackend.Services.Security.AccessPermissionService accessPermissionService,
            NumberSeriesAllocator? numberSeriesAllocator = null)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
            _accessPermissionService = accessPermissionService ?? throw new ArgumentNullException(nameof(accessPermissionService));
            _numberSeriesAllocator = numberSeriesAllocator;
        }

        /// <summary>
        /// PLAN-REPAIR-035 FIX-HRD-035-01: Daftar 3 tugas serah terima standar RS saat Master Template Offboarding belum tersedia.
        /// </summary>
        public static List<WfpOffboardingTask> BuildDefaultHandoverTasks(
            Guid checklistId,
            DateTime targetCompletionDate,
            Guid actorUserId,
            DateTime now)
        {
            var baseDate = DateTime.SpecifyKind(targetCompletionDate.Date, DateTimeKind.Utc);
            return new List<WfpOffboardingTask>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    OffboardingChecklistId = checklistId,
                    OffboardingTemplateTaskId = null,
                    TaskCode = "HO-UNIT-01",
                    TaskName = "Serah terima tanggung jawab pekerjaan & jadwal dinas unit",
                    TaskCategory = "WorkUnitHandover",
                    Description = "Penyerahan daftar pekerjaan berjalan, tanggung jawab harian, dan jadwal dinas unit kerja kepada atasan langsung atau pejabat pengganti.",
                    DueDate = baseDate.AddDays(-3),
                    TaskStatus = "Pending",
                    IsRequired = true,
                    RequiresDocument = false,
                    SortOrder = 1,
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    OffboardingChecklistId = checklistId,
                    OffboardingTemplateTaskId = null,
                    TaskCode = "HO-DOC-02",
                    TaskName = "Serah terima dokumen kerja, berkas fisik/digital, dan logbook",
                    TaskCategory = "DocumentHandover",
                    Description = "Penyerahan dokumen SOP, berkas operasional unit, arsip digital, serta logbook kerja.",
                    DueDate = baseDate.AddDays(-2),
                    TaskStatus = "Pending",
                    IsRequired = true,
                    RequiresDocument = false,
                    SortOrder = 2,
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    OffboardingChecklistId = checklistId,
                    OffboardingTemplateTaskId = null,
                    TaskCode = "HO-ASSET-03",
                    TaskName = "Pengembalian kunci ruangan, kartu akses unit, dan inventaris kerja",
                    TaskCategory = "PhysicalAssetHandover",
                    Description = "Pengembalian kunci lemari/ruangan, alat kerja operasional unit, serta kartu akses unit kerja.",
                    DueDate = baseDate.AddDays(-1),
                    TaskStatus = "Pending",
                    IsRequired = true,
                    RequiresDocument = false,
                    SortOrder = 3,
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                }
            };
        }

        public async Task<HandoverSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken = default)
        {
            var checklists = await _dbContext.WfpOffboardingChecklists
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.IsActive)
                .Select(x => new { x.ChecklistStatus, x.ProgressPercentage })
                .ToListAsync(cancellationToken);

            var pendingTasks = await _dbContext.WfpOffboardingTasks
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.IsActive && x.TaskStatus == "Submitted")
                .CountAsync(cancellationToken);

            return new HandoverSummaryResponse
            {
                TotalData = checklists.Count,
                Active = checklists.Count(x => x.ChecklistStatus == "Active"),
                InProgress = checklists.Count(x => x.ChecklistStatus == "InProgress" || (x.ChecklistStatus == "Active" && x.ProgressPercentage > 0 && x.ProgressPercentage < 100)),
                Completed = checklists.Count(x => x.ChecklistStatus == "Completed" || x.ProgressPercentage >= 100),
                PendingVerification = pendingTasks
            };
        }

        public async Task<PagedResult<HandoverChecklistListResponse>> GetPagedAsync(
            string? status,
            string? search,
            int pageNumber = 1,
            int pageSize = 25,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.WfpOffboardingChecklists
                .AsNoTracking()
                .Include(x => x.WorkforceProfile)
                    .ThenInclude(w => w!.Employee)
                .Include(x => x.WorkforceProfile)
                    .ThenInclude(w => w!.PrimaryDepartment)
                .Include(x => x.ManagerWorkforceProfile)
                .Where(x => !x.IsDelete && x.IsActive);

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(x => x.ChecklistStatus.ToLower() == status.Trim().ToLower());
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(x =>
                    x.ChecklistNumber.ToLower().Contains(term) ||
                    (x.WorkforceProfile != null && x.WorkforceProfile.DisplayName.ToLower().Contains(term)) ||
                    (x.WorkforceProfile != null && x.WorkforceProfile.ProfileCode.ToLower().Contains(term)) ||
                    (x.WorkforceProfile != null && x.WorkforceProfile.Employee != null && x.WorkforceProfile.Employee.EmployeeNumber.ToLower().Contains(term)));
            }

            var totalItems = await query.CountAsync(cancellationToken);
            var safePageNumber = Math.Max(1, pageNumber);
            var safePageSize = Math.Clamp(pageSize, 1, 100);

            var items = await query
                .OrderByDescending(x => x.CreateDateTime)
                .Skip((safePageNumber - 1) * safePageSize)
                .Take(safePageSize)
                .Select(x => new HandoverChecklistListResponse
                {
                    Id = x.Id,
                    ChecklistNumber = x.ChecklistNumber,
                    WorkforceProfileId = x.WorkforceProfileId,
                    EmployeeId = x.EmployeeId ?? (x.WorkforceProfile != null && x.WorkforceProfile.Employee != null ? x.WorkforceProfile.Employee.Id : null),
                    EmployeeName = x.WorkforceProfile != null ? x.WorkforceProfile.DisplayName : string.Empty,
                    EmployeeNip = x.WorkforceProfile != null && x.WorkforceProfile.Employee != null ? x.WorkforceProfile.Employee.EmployeeNumber : (x.WorkforceProfile != null ? x.WorkforceProfile.ProfileCode : string.Empty),
                    DepartmentName = x.WorkforceProfile != null && x.WorkforceProfile.PrimaryDepartment != null ? x.WorkforceProfile.PrimaryDepartment.DepartmentName : string.Empty,
                    OffboardingType = x.OffboardingType,
                    PlannedStartDate = x.PlannedStartDate,
                    PlannedCompletionDate = x.PlannedCompletionDate,
                    ActualCompletionDate = x.ActualCompletionDate,
                    ChecklistStatus = x.ChecklistStatus,
                    TotalTask = x.TotalTask,
                    RequiredTask = x.RequiredTask,
                    CompletedTask = x.CompletedTask,
                    ProgressPercentage = x.ProgressPercentage,
                    ManagerName = x.ManagerWorkforceProfile != null ? x.ManagerWorkforceProfile.DisplayName : null,
                    CreateDateTime = x.CreateDateTime
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<HandoverChecklistListResponse>
            {
                PageNumber = safePageNumber,
                PageSize = safePageSize,
                TotalData = totalItems,
                TotalPage = (int)Math.Ceiling(totalItems / (double)safePageSize),
                Items = items
            };
        }

        public async Task<HandoverChecklistDetailResponse?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default,
            Guid? actorUserId = null,
            System.Security.Claims.ClaimsPrincipal? user = null)
        {
            var x = await _dbContext.WfpOffboardingChecklists
                .AsNoTracking()
                .Include(c => c.WorkforceProfile)
                    .ThenInclude(w => w!.Employee)
                .Include(c => c.WorkforceProfile)
                    .ThenInclude(w => w!.PrimaryDepartment)
                .Include(c => c.ManagerWorkforceProfile)
                .Include(c => c.EmployeeSeparation)
                .Include(c => c.Tasks)
                    .ThenInclude(t => t.AssignedToWorkforceProfile)
                .Include(c => c.Tasks)
                    .ThenInclude(t => t.CompletedByUser)
                .Include(c => c.Tasks)
                    .ThenInclude(t => t.VerifiedByUser)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDelete, cancellationToken);

            if (x == null) return null;

            var actorProfileId = actorUserId.HasValue
                ? await GetUserWorkforceProfileIdAsync(actorUserId.Value, cancellationToken)
                : null;
            var canSubmitAll = user != null && await CanSubmitAllTasksAsync(user);

            var taskResponses = x.Tasks
                .Where(t => !t.IsDelete && t.IsActive)
                .OrderBy(t => t.SortOrder)
                .Select(t => new HandoverTaskResponse
                {
                    Id = t.Id,
                    OffboardingChecklistId = t.OffboardingChecklistId,
                    TaskCode = t.TaskCode,
                    TaskName = t.TaskName,
                    TaskCategory = t.TaskCategory,
                    Description = t.Description,
                    AssignedToWorkforceProfileId = t.AssignedToWorkforceProfileId,
                    AssignedToName = t.AssignedToWorkforceProfile != null ? t.AssignedToWorkforceProfile.DisplayName : null,
                    DueDate = t.DueDate,
                    CompletedAt = t.CompletedAt,
                    CompletedByName = t.CompletedByUser != null ? t.CompletedByUser.DisplayName : null,
                    VerifiedAt = t.VerifiedAt,
                    VerifiedByName = t.VerifiedByUser != null ? t.VerifiedByUser.DisplayName : null,
                    TaskStatus = t.TaskStatus,
                    IsRequired = t.IsRequired,
                    RequiresDocument = t.RequiresDocument,
                    DocumentPath = t.DocumentPath,
                    OriginalFileName = t.OriginalFileName,
                    SortOrder = t.SortOrder,
                    CompletionNote = t.CompletionNote,
                    VerificationNote = t.VerificationNote,
                    CanSubmit = IsSubmittableStatus(t) &&
                        (IsTaskOwner(t, x.WorkforceProfileId, actorUserId, actorProfileId) ||
                         (canSubmitAll && IsOwnedByDepartingEmployee(t, x.WorkforceProfileId))),
                    SubmitOnBehalf = IsSubmittableStatus(t) &&
                        canSubmitAll && IsOwnedByDepartingEmployee(t, x.WorkforceProfileId) &&
                        !IsTaskOwner(t, x.WorkforceProfileId, actorUserId, actorProfileId),
                    IsSubmittedOnBehalf = t.CompletedByUserId.HasValue &&
                        !IsTaskOwner(t, x.WorkforceProfileId, t.CompletedByUserId, t.CompletedByUser?.WorkforceProfileId)
                })
                .ToList();

            var profile = x.WorkforceProfile;
            var emp = profile?.Employee;

            return new HandoverChecklistDetailResponse
            {
                Id = x.Id,
                ChecklistNumber = x.ChecklistNumber,
                WorkforceProfileId = x.WorkforceProfileId,
                EmployeeId = x.EmployeeId ?? emp?.Id,
                EmployeeName = profile?.DisplayName ?? string.Empty,
                EmployeeNip = emp?.EmployeeNumber ?? profile?.ProfileCode ?? string.Empty,
                DepartmentName = profile?.PrimaryDepartment?.DepartmentName ?? string.Empty,
                OffboardingType = x.OffboardingType,
                PlannedStartDate = x.PlannedStartDate,
                PlannedCompletionDate = x.PlannedCompletionDate,
                ActualCompletionDate = x.ActualCompletionDate,
                ChecklistStatus = x.ChecklistStatus,
                TotalTask = x.TotalTask,
                RequiredTask = x.RequiredTask,
                CompletedTask = x.CompletedTask,
                ProgressPercentage = x.ProgressPercentage,
                ManagerName = x.ManagerWorkforceProfile != null ? x.ManagerWorkforceProfile.DisplayName : null,
                CreateDateTime = x.CreateDateTime,
                EmployeeSeparationId = x.EmployeeSeparationId,
                SeparationNumber = x.EmployeeSeparation != null ? x.EmployeeSeparation.SeparationNumber : null,
                ManagerWorkforceProfileId = x.ManagerWorkforceProfileId,
                Notes = x.Notes,
                Tasks = taskResponses
            };
        }

        /// <summary>
        /// PLAN-REPAIR-035 FIX-HRD-035-01: Membuka berkas serah terima pekerjaan untuk proses pemisahan aktif
        /// yang belum memiliki checklist (memakai Master Template Offboarding bila ada, atau 3 butir standar RS).
        /// </summary>
        public async Task<HandoverChecklistDetailResponse> CreateFromSeparationAsync(
            CreateHandoverChecklistRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            if (request == null || request.EmployeeSeparationId == Guid.Empty)
                throw new ArgumentException("ID pemisahan pegawai wajib diisi.");

            var separation = await _dbContext.TrxEmployeeSeparations
                .FirstOrDefaultAsync(x => x.Id == request.EmployeeSeparationId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Data pemisahan pegawai tidak ditemukan.");

            var exists = await _dbContext.WfpOffboardingChecklists
                .AnyAsync(x => x.EmployeeSeparationId == separation.Id && !x.IsDelete && x.IsActive, cancellationToken);
            if (exists)
                throw new InvalidOperationException($"Berkas serah terima untuk pemisahan '{separation.SeparationNumber}' sudah tersedia.");

            var now = DateTime.UtcNow;
            var sepType = string.IsNullOrWhiteSpace(separation.SeparationType) ? "General" : separation.SeparationType;
            var targetDate = DateTime.SpecifyKind((separation.LastWorkingDate ?? separation.EffectiveSeparationDate).Date, DateTimeKind.Utc);

            MstOffboardingTemplate? template = null;
            if (request.OffboardingTemplateId.HasValue && request.OffboardingTemplateId.Value != Guid.Empty)
            {
                template = await _dbContext.MstOffboardingTemplates
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == request.OffboardingTemplateId.Value && x.IsActive && !x.IsDelete, cancellationToken);
                if (template == null)
                    throw new ArgumentException("Template offboarding yang dipilih tidak ditemukan atau tidak aktif.");
            }
            else
            {
                template = await _dbContext.MstOffboardingTemplates
                    .AsNoTracking()
                    .Where(x => x.IsActive && !x.IsDelete &&
                        (x.SeparationType == sepType || x.SeparationType == "General") &&
                        (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value <= now) &&
                        (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= now))
                    .OrderByDescending(x => x.SeparationType == sepType)
                    .ThenByDescending(x => x.IsDefault)
                    .ThenByDescending(x => x.Version)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            var managerProfileId = await _dbContext.WfpManagerAssignments
                .AsNoTracking()
                .Where(x => x.WorkforceProfileId == separation.WorkforceProfileId &&
                    x.IsActive && !x.IsDelete && x.IsPrimaryManager &&
                    x.EffectiveStartDate <= now &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= now))
                .OrderByDescending(x => x.EffectiveStartDate)
                .Select(x => (Guid?)x.ManagerWorkforceProfileId)
                .FirstOrDefaultAsync(cancellationToken);

            var checklistNumber = _numberSeriesAllocator != null
                ? await _numberSeriesAllocator.AllocateAsync(
                    new NumberAllocationRequest(
                        SequenceKey: OffboardingChecklistSequenceKey,
                        Prefix: OffboardingChecklistPrefix,
                        ResetPolicy: NumberSeriesResetPolicies.Monthly,
                        SequenceDigits: 4,
                        ActorUserId: actorUserId,
                        Instant: DateTimeOffset.UtcNow),
                    cancellationToken)
                : $"OFB-{now:yyyyMM}-{Guid.NewGuid():N}"[..16];

            var checklist = new WfpOffboardingChecklist
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = separation.WorkforceProfileId,
                EmployeeId = separation.EmployeeId,
                OffboardingTemplateId = template?.Id,
                EmployeeSeparationId = separation.Id,
                ChecklistNumber = checklistNumber,
                OffboardingType = sepType,
                PlannedStartDate = now,
                PlannedCompletionDate = targetDate,
                ChecklistStatus = "Active",
                ManagerWorkforceProfileId = managerProfileId,
                Notes = string.IsNullOrWhiteSpace(request.Notes)
                    ? $"Dibuka dari pemisahan {separation.SeparationNumber}."
                    : request.Notes.Trim(),
                IsActive = true,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            List<WfpOffboardingTask> tasks;
            if (template != null)
            {
                var templateTasks = await _dbContext.MstOffboardingTemplateTasks
                    .AsNoTracking()
                    .Where(x => x.OffboardingTemplateId == template.Id && x.IsActive && !x.IsDelete)
                    .OrderBy(x => x.SortOrder)
                    .ToListAsync(cancellationToken);

                tasks = templateTasks.Count > 0
                    ? templateTasks.Select(t => new WfpOffboardingTask
                    {
                        Id = Guid.NewGuid(),
                        OffboardingChecklistId = checklist.Id,
                        OffboardingTemplateTaskId = t.Id,
                        TaskCode = t.TaskCode,
                        TaskName = t.TaskName,
                        TaskCategory = t.TaskCategory,
                        Description = t.Description,
                        DueDate = targetDate.AddDays(t.DueDayOffset),
                        TaskStatus = "Pending",
                        IsRequired = t.IsRequired,
                        RequiresDocument = t.RequiresDocument,
                        SortOrder = t.SortOrder,
                        IsActive = true,
                        CreateDateTime = now,
                        CreateBy = actorUserId
                    }).ToList()
                    : BuildDefaultHandoverTasks(checklist.Id, targetDate, actorUserId, now);
            }
            else
            {
                tasks = BuildDefaultHandoverTasks(checklist.Id, targetDate, actorUserId, now);
            }

            checklist.TotalTask = tasks.Count;
            checklist.RequiredTask = tasks.Count(t => t.IsRequired);
            checklist.CompletedTask = 0;
            checklist.CompletedRequiredTask = 0;
            checklist.ProgressPercentage = 0;

            _dbContext.WfpOffboardingChecklists.Add(checklist);
            _dbContext.WfpOffboardingTasks.AddRange(tasks);

            var clearance = await _dbContext.TrxExitClearances
                .FirstOrDefaultAsync(x => x.EmployeeSeparationId == separation.Id && !x.IsDelete, cancellationToken);
            if (clearance != null && !clearance.OffboardingChecklistId.HasValue)
            {
                clearance.OffboardingChecklistId = checklist.Id;
                clearance.UpdateBy = actorUserId;
                clearance.UpdateDateTime = now;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return (await GetByIdAsync(checklist.Id, cancellationToken))!;
        }

        public async Task<HandoverTaskResponse> AddTaskAsync(
            Guid checklistId,
            AddHandoverTaskRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var checklist = await _dbContext.WfpOffboardingChecklists
                .Include(c => c.Tasks)
                .FirstOrDefaultAsync(c => c.Id == checklistId && !c.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Berkas checklist serah terima tidak ditemukan.");

            if (checklist.ChecklistStatus is "Completed" or "Cancelled")
            {
                throw new InvalidOperationException("Berkas serah terima sudah ditutup. Tugas baru tidak dapat ditambahkan.");
            }

            var now = DateTime.UtcNow;
            var seq = checklist.Tasks.Count(t => !t.IsDelete);
            var taskCode = $"TSK-{seq + 1:D2}";
            while (checklist.Tasks.Any(t => t.TaskCode == taskCode && !t.IsDelete))
            {
                seq++;
                taskCode = $"TSK-{seq + 1:D2}";
            }

            var task = new WfpOffboardingTask
            {
                Id = Guid.NewGuid(),
                OffboardingChecklistId = checklistId,
                TaskCode = taskCode,
                TaskName = request.TaskName.Trim(),
                TaskCategory = string.IsNullOrWhiteSpace(request.TaskCategory) ? "WorkUnitHandover" : request.TaskCategory.Trim(),
                Description = request.Description?.Trim(),
                AssignedToWorkforceProfileId = request.AssignedToWorkforceProfileId,
                DueDate = request.DueDate,
                TaskStatus = "Pending",
                IsRequired = request.IsRequired,
                RequiresDocument = request.RequiresDocument,
                SortOrder = request.SortOrder,
                IsActive = true,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            _dbContext.WfpOffboardingTasks.Add(task);
            RecalculateProgress(checklist);
            checklist.UpdateDateTime = now;
            checklist.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new HandoverTaskResponse
            {
                Id = task.Id,
                OffboardingChecklistId = task.OffboardingChecklistId,
                TaskCode = task.TaskCode,
                TaskName = task.TaskName,
                TaskCategory = task.TaskCategory,
                Description = task.Description,
                AssignedToWorkforceProfileId = task.AssignedToWorkforceProfileId,
                DueDate = task.DueDate,
                TaskStatus = task.TaskStatus,
                IsRequired = task.IsRequired,
                RequiresDocument = task.RequiresDocument,
                SortOrder = task.SortOrder
            };
        }

        /// <summary>
        /// True bila <paramref name="actorUserId"/> adalah atasan utama aktif (hari ini, tanggal server) dari
        /// salah satu profil pada <paramref name="workforceProfileIds"/>.
        /// </summary>
        private async Task<bool> IsActivePrimaryManagerAsync(
            Guid actorUserId,
            IReadOnlyCollection<Guid> workforceProfileIds,
            CancellationToken cancellationToken)
        {
            if (actorUserId == Guid.Empty || workforceProfileIds.Count == 0)
            {
                return false;
            }

            var actorProfileId = await _dbContext.Users
                .AsNoTracking()
                .Where(x => x.Id == actorUserId)
                .Select(x => x.WorkforceProfileId)
                .FirstOrDefaultAsync(cancellationToken);

            if (!actorProfileId.HasValue || actorProfileId.Value == Guid.Empty)
            {
                return false;
            }

            var today = DateTime.UtcNow.Date;
            return await _dbContext.WfpManagerAssignments
                .AsNoTracking()
                .AnyAsync(x =>
                    workforceProfileIds.Contains(x.WorkforceProfileId) &&
                    x.ManagerWorkforceProfileId == actorProfileId.Value &&
                    x.IsPrimaryManager &&
                    x.IsActive &&
                    !x.IsDelete &&
                    x.EffectiveStartDate <= today &&
                    (x.EffectiveEndDate == null || x.EffectiveEndDate >= today),
                    cancellationToken);
        }

        private static bool IsSubmittableStatus(WfpOffboardingTask task) =>
            string.Equals(task.TaskStatus, "Pending", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(task.TaskStatus, "Returned", StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// BE-HRD-365: pemilik tugas = penanggung jawab; tugas tanpa penanggung jawab dimiliki pegawai yang keluar.
        /// </summary>
        private static bool IsTaskOwner(
            WfpOffboardingTask task,
            Guid departingProfileId,
            Guid? actorUserId,
            Guid? actorProfileId)
        {
            if (task.AssignedToUserId.HasValue && actorUserId.HasValue && task.AssignedToUserId.Value == actorUserId.Value)
                return true;
            if (!actorProfileId.HasValue || actorProfileId.Value == Guid.Empty)
                return false;
            if (task.AssignedToWorkforceProfileId.HasValue)
                return task.AssignedToWorkforceProfileId.Value == actorProfileId.Value;
            return !task.AssignedToUserId.HasValue && departingProfileId == actorProfileId.Value;
        }

        /// <summary>
        /// PLAN-REPAIR-038 M6: hanya tugas milik pegawai yang keluar yang boleh diserahkan petugas atas namanya.
        /// Tugas yang ditugaskan ke orang lain tetap diserahkan orang itu sendiri.
        /// </summary>
        private static bool IsOwnedByDepartingEmployee(WfpOffboardingTask task, Guid departingProfileId) =>
            !task.AssignedToUserId.HasValue &&
            (!task.AssignedToWorkforceProfileId.HasValue || task.AssignedToWorkforceProfileId.Value == departingProfileId);

        private Task<bool> CanSubmitAllTasksAsync(System.Security.Claims.ClaimsPrincipal user) =>
            _accessPermissionService.HasAccessAsync(
                user, "OffboardingHandoverAdministration", LifecycleExitPermissions.SubmitAllHandoverTasks);

        private async Task<Guid?> GetUserWorkforceProfileIdAsync(Guid userId, CancellationToken cancellationToken) =>
            await _dbContext.Users
                .AsNoTracking()
                .Where(x => x.Id == userId)
                .Select(x => x.WorkforceProfileId)
                .FirstOrDefaultAsync(cancellationToken);

        public async Task<HandoverTaskResponse> SubmitTaskAsync(
            Guid checklistId,
            Guid taskId,
            SubmitHandoverTaskRequest request,
            Guid actorUserId,
            System.Security.Claims.ClaimsPrincipal? user = null,
            CancellationToken cancellationToken = default)
        {
            var task = await _dbContext.WfpOffboardingTasks
                .Include(t => t.OffboardingChecklist)
                .FirstOrDefaultAsync(t => t.Id == taskId && t.OffboardingChecklistId == checklistId && !t.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Item tugas serah terima tidak ditemukan.");

            if (task.TaskStatus == "Completed")
            {
                throw new InvalidOperationException("Item tugas serah terima sudah berstatus 'Completed' dan tidak dapat diserahkan kembali.");
            }

            // BE-HRD-365: hanya pemilik tugas yang menyerahkan; tugas tanpa penanggung jawab milik pegawai yang keluar.
            // PLAN-REPAIR-038 M6: petugas berhak SubmitAllTasks boleh menyerahkan atas nama pegawai yang keluar, wajib
            // dengan catatan. Penyerah tercatat di CompletedByUserId dan tetap tidak boleh memverifikasi tugas ini.
            var actorProfileId = await GetUserWorkforceProfileIdAsync(actorUserId, cancellationToken);
            var departingProfileId = task.OffboardingChecklist?.WorkforceProfileId ?? Guid.Empty;

            if (!IsTaskOwner(task, departingProfileId, actorUserId, actorProfileId))
            {
                if (!IsOwnedByDepartingEmployee(task, departingProfileId) || user == null || !await CanSubmitAllTasksAsync(user))
                {
                    throw new UnauthorizedAccessException("Tugas serah terima hanya dapat diserahkan oleh penanggung jawabnya, atau oleh petugas berhak atas nama pegawai yang keluar.");
                }

                if (string.IsNullOrWhiteSpace(request?.CompletionNote))
                {
                    throw new ArgumentException("Catatan wajib diisi saat menyerahkan tugas atas nama pegawai yang keluar.");
                }
            }

            var now = DateTime.UtcNow;
            task.TaskStatus = "Submitted";
            task.CompletedAt = now;
            task.CompletedByUserId = actorUserId;
            if (request != null)
            {
                task.CompletionNote = request.CompletionNote?.Trim();
                if (!string.IsNullOrWhiteSpace(request.DocumentPath))
                {
                    task.DocumentPath = request.DocumentPath.Trim();
                    task.OriginalFileName = request.OriginalFileName?.Trim();
                }
            }
            task.UpdateDateTime = now;
            task.UpdateBy = actorUserId;

            if (task.OffboardingChecklist != null)
            {
                task.OffboardingChecklist.ChecklistStatus = "InProgress";
                task.OffboardingChecklist.UpdateDateTime = now;
                task.OffboardingChecklist.UpdateBy = actorUserId;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new HandoverTaskResponse
            {
                Id = task.Id,
                OffboardingChecklistId = task.OffboardingChecklistId,
                TaskCode = task.TaskCode,
                TaskName = task.TaskName,
                TaskCategory = task.TaskCategory,
                Description = task.Description,
                DueDate = task.DueDate,
                CompletedAt = task.CompletedAt,
                TaskStatus = task.TaskStatus,
                IsRequired = task.IsRequired,
                RequiresDocument = task.RequiresDocument,
                DocumentPath = task.DocumentPath,
                OriginalFileName = task.OriginalFileName,
                SortOrder = task.SortOrder,
                CompletionNote = task.CompletionNote
            };
        }

        public async Task<HandoverTaskResponse> VerifyTaskAsync(
            Guid checklistId,
            Guid taskId,
            VerifyHandoverTaskRequest request,
            Guid actorUserId,
            System.Security.Claims.ClaimsPrincipal? user = null,
            CancellationToken cancellationToken = default)
        {
            var checklist = await _dbContext.WfpOffboardingChecklists
                .Include(c => c.Tasks)
                .FirstOrDefaultAsync(c => c.Id == checklistId && !c.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Berkas checklist serah terima tidak ditemukan.");

            var task = checklist.Tasks.FirstOrDefault(t => t.Id == taskId && !t.IsDelete)
                ?? throw new KeyNotFoundException("Item tugas serah terima tidak ditemukan.");

            if (!string.Equals(task.TaskStatus, "Submitted", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Hanya item tugas serah terima berstatus 'Submitted' yang dapat diverifikasi (status saat ini: '{task.TaskStatus}').");
            }

            // BE-HRD-365: penyerah tidak memverifikasi tugasnya sendiri; verifikator adalah atasan langsung aktif
            // pegawai yang keluar, atau pemegang hak VerifyAllTasks (Akses Role).
            if (task.CompletedByUserId.HasValue && task.CompletedByUserId.Value == actorUserId)
            {
                throw new UnauthorizedAccessException("Penyerah tugas tidak boleh memverifikasi tugasnya sendiri.");
            }

            var canVerifyAll = user != null && await _accessPermissionService.HasAccessAsync(
                user, "OffboardingHandoverAdministration", LifecycleExitPermissions.VerifyAllHandoverTasks);
            if (!canVerifyAll &&
                !await IsActivePrimaryManagerAsync(actorUserId, new[] { checklist.WorkforceProfileId }, cancellationToken))
            {
                throw new UnauthorizedAccessException("Tugas serah terima hanya dapat diverifikasi oleh atasan langsung pegawai yang keluar atau petugas berhak.");
            }

            var now = DateTime.UtcNow;
            if (request.IsApproved)
            {
                task.TaskStatus = "Completed";
                task.VerifiedAt = now;
                task.VerifiedByUserId = actorUserId;
            }
            else
            {
                task.TaskStatus = "Returned";
                task.VerifiedAt = now;
                task.VerifiedByUserId = actorUserId;
            }

            task.VerificationNote = request.VerificationNote?.Trim();
            task.UpdateDateTime = now;
            task.UpdateBy = actorUserId;

            RecalculateProgress(checklist);
            checklist.UpdateDateTime = now;
            checklist.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return new HandoverTaskResponse
            {
                Id = task.Id,
                OffboardingChecklistId = task.OffboardingChecklistId,
                TaskCode = task.TaskCode,
                TaskName = task.TaskName,
                TaskCategory = task.TaskCategory,
                Description = task.Description,
                DueDate = task.DueDate,
                CompletedAt = task.CompletedAt,
                VerifiedAt = task.VerifiedAt,
                TaskStatus = task.TaskStatus,
                IsRequired = task.IsRequired,
                RequiresDocument = task.RequiresDocument,
                DocumentPath = task.DocumentPath,
                OriginalFileName = task.OriginalFileName,
                SortOrder = task.SortOrder,
                CompletionNote = task.CompletionNote,
                VerificationNote = task.VerificationNote
            };
        }

        public async Task<HandoverChecklistDetailResponse> CompleteChecklistAsync(
            Guid checklistId,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var checklist = await _dbContext.WfpOffboardingChecklists
                .Include(c => c.Tasks)
                .Include(c => c.EmployeeSeparation)
                .FirstOrDefaultAsync(c => c.Id == checklistId && !c.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Berkas checklist serah terima tidak ditemukan.");

            var activeTasks = checklist.Tasks.Where(t => !t.IsDelete && t.IsActive).ToList();
            if (activeTasks.Count == 0)
            {
                throw new InvalidOperationException("Checklist serah terima belum memiliki item tugas sehingga belum dapat diselesaikan.");
            }

            var uncompletedRequired = activeTasks.Where(t => t.IsRequired && t.TaskStatus != "Completed").ToList();

            if (uncompletedRequired.Count > 0)
            {
                throw new InvalidOperationException($"Masih ada {uncompletedRequired.Count} item serah terima wajib yang belum selesai diverifikasi.");
            }

            var now = DateTime.UtcNow;
            checklist.ChecklistStatus = "Completed";
            checklist.ActualCompletionDate = now;
            checklist.ProgressPercentage = 100;
            checklist.UpdateDateTime = now;
            checklist.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);

            return (await GetByIdAsync(checklistId, cancellationToken))!;
        }

        private static void RecalculateProgress(WfpOffboardingChecklist checklist)
        {
            var activeTasks = checklist.Tasks.Where(t => !t.IsDelete && t.IsActive).ToList();
            checklist.TotalTask = activeTasks.Count;
            checklist.RequiredTask = activeTasks.Count(t => t.IsRequired);
            checklist.CompletedTask = activeTasks.Count(t => t.TaskStatus == "Completed");
            checklist.CompletedRequiredTask = activeTasks.Count(t => t.IsRequired && t.TaskStatus == "Completed");

            if (checklist.RequiredTask > 0)
            {
                checklist.ProgressPercentage = Math.Round((decimal)checklist.CompletedRequiredTask / checklist.RequiredTask * 100, 2);
            }
            else if (checklist.TotalTask > 0)
            {
                checklist.ProgressPercentage = Math.Round((decimal)checklist.CompletedTask / checklist.TotalTask * 100, 2);
            }
            else
            {
                checklist.ProgressPercentage = 0;
            }

            if (checklist.ProgressPercentage >= 100 && checklist.ChecklistStatus != "Completed")
            {
                checklist.ChecklistStatus = "Completed";
                checklist.ActualCompletionDate = DateTime.UtcNow;
            }
            else if (checklist.ProgressPercentage > 0 && checklist.ChecklistStatus == "Draft")
            {
                checklist.ChecklistStatus = "InProgress";
            }
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Receivable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Receivable.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services
{
    public class ResignationLifecycleHandoffService
    {
        private const string ExitClearanceSequenceKey = "HRD_LC_EXIT_CLEARANCE";
        private const string ExitClearancePrefix = "EXC";
        private const int SequenceDigits = 4;

        private readonly ApplicationDbContext _dbContext;
        private readonly FinanceReceivableClearanceService _financeClearanceService;
        private readonly FinanceReceivableSeparationNoticeService _separationNoticeService;
        private readonly NumberSeriesAllocator? _numberSeriesAllocator;

        public ResignationLifecycleHandoffService(
            ApplicationDbContext dbContext,
            FinanceReceivableClearanceService financeClearanceService,
            FinanceReceivableSeparationNoticeService separationNoticeService,
            NumberSeriesAllocator? numberSeriesAllocator = null)
        {
            _dbContext = dbContext;
            _financeClearanceService = financeClearanceService;
            _separationNoticeService = separationNoticeService;
            _numberSeriesAllocator = numberSeriesAllocator;
        }

        public async Task<ResignationServiceResult<ResignationHandoffResponse>> HandoffAsync(
            Guid resignationRequestId,
            ResignationHandoffRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

            var resignation = await _dbContext.TrxResignationRequests
                .FirstOrDefaultAsync(x => x.Id == resignationRequestId && !x.IsDelete, cancellationToken);

            if (resignation == null)
            {
                return ResignationServiceResult<ResignationHandoffResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    "Pengajuan resign tidak ditemukan.");
            }

            if (resignation.EmployeeSeparationId.HasValue)
            {
                var existing = await BuildExistingResponseAsync(resignation, cancellationToken);
                await transaction.RollbackAsync(cancellationToken);
                return ResignationServiceResult<ResignationHandoffResponse>.Ok(
                    existing,
                    "Pengajuan resign sudah pernah di-handoff ke separation.");
            }

            if (resignation.RequestStatus != ResignationValueConstants.Status.Approved)
            {
                return ResignationServiceResult<ResignationHandoffResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Hanya pengajuan resign berstatus Approved yang dapat di-handoff.");
            }

            var now = DateTime.UtcNow;
            var separationNumber = await AllocateNumberAsync(
                EmployeeRelationNumberSeries.Keys.Separation,
                EmployeeRelationNumberSeries.Prefixes.Separation,
                EmployeeRelationNumberSeries.ResetPolicies.Separation,
                actorUserId,
                cancellationToken);
            var separation = new TrxEmployeeSeparation
            {
                Id = Guid.NewGuid(),
                SeparationNumber = separationNumber,
                WorkforceProfileId = resignation.WorkforceProfileId,
                EmployeeId = resignation.EmployeeId,
                SeparationType = "Resignation",
                RequestReasonId = resignation.RequestReasonId,
                RejectionReasonId = resignation.RejectionReasonId,
                FinalEmploymentStatusId = NormalizeGuid(request.FinalEmploymentStatusId),
                FinalPayrollPeriodId = NormalizeGuid(request.FinalPayrollPeriodId),
                WorkflowDefinitionId = resignation.WorkflowDefinitionId,
                WorkflowInstanceId = resignation.WorkflowInstanceId,
                RequestDate = resignation.RequestDate,
                ApprovedDate = resignation.ApprovedAt,
                EffectiveSeparationDate = resignation.ProposedLastWorkingDate,
                LastWorkingDate = resignation.ProposedLastWorkingDate,
                NoticePeriodDays = resignation.NoticePeriodDays,
                SeparationStatus = "Approved",
                ApprovalStatus = "Approved",
                IsEligibleForRehire = request.IsEligibleForRehire,
                ApprovedByUserId = resignation.ApprovedByUserId ?? actorUserId,
                ReasonText = resignation.ResignationReason,
                Notes = NormalizeText(request.Notes),
                IsActive = true,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            _dbContext.TrxEmployeeSeparations.Add(separation);

            WfpOffboardingChecklist? checklist = null;
            var createdTaskCount = 0;

            if (request.CreateOffboardingChecklist)
            {
                var template = await ResolveTemplateAsync(
                    resignation,
                    request.OffboardingTemplateId,
                    cancellationToken);

                if (request.OffboardingTemplateId.HasValue && template == null)
                {
                    return ResignationServiceResult<ResignationHandoffResponse>.Fail(
                        StatusCodes.Status400BadRequest,
                        "Offboarding template tidak ditemukan atau tidak aktif.");
                }

                // PLAN-REPAIR-035 FIX-HRD-035-01: Jika Master Template Offboarding belum diisi (template == null),
                // tetap bentuk berkas serah terima menggunakan 3 butir standar RS agar S-37 tidak pernah kosong.
                var managerProfileId = await ResolvePrimaryManagerAsync(
                    resignation.WorkforceProfileId,
                    cancellationToken);

                var checklistNumber = await AllocateNumberAsync(
                    OffboardingHandoverService.OffboardingChecklistSequenceKey,
                    OffboardingHandoverService.OffboardingChecklistPrefix,
                    NumberSeriesResetPolicies.Monthly,
                    actorUserId,
                    cancellationToken);

                checklist = new WfpOffboardingChecklist
                {
                    Id = Guid.NewGuid(),
                    WorkforceProfileId = resignation.WorkforceProfileId,
                    EmployeeId = resignation.EmployeeId,
                    OffboardingTemplateId = template?.Id,
                    EmployeeSeparationId = separation.Id,
                    ChecklistNumber = checklistNumber,
                    OffboardingType = "Resignation",
                    PlannedStartDate = now,
                    PlannedCompletionDate = resignation.ProposedLastWorkingDate,
                    ChecklistStatus = "Active",
                    CompletedTask = 0,
                    CompletedRequiredTask = 0,
                    ProgressPercentage = 0,
                    ManagerWorkforceProfileId = managerProfileId,
                    Notes = template == null
                        ? $"Dibuat otomatis dengan daftar tugas serah terima standar RS dari pengunduran diri {resignation.RequestNumber}."
                        : $"Created from resignation request {resignation.RequestNumber}.",
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                };

                List<WfpOffboardingTask> tasksToCreate;
                if (template != null)
                {
                    var templateTasks = await _dbContext.MstOffboardingTemplateTasks
                        .AsNoTracking()
                        .Where(x =>
                            x.OffboardingTemplateId == template.Id &&
                            x.IsActive &&
                            !x.IsDelete)
                        .OrderBy(x => x.SortOrder)
                        .ToListAsync(cancellationToken);

                    tasksToCreate = templateTasks.Count > 0
                        ? templateTasks.Select(templateTask => new WfpOffboardingTask
                        {
                            Id = Guid.NewGuid(),
                            OffboardingChecklistId = checklist.Id,
                            OffboardingTemplateTaskId = templateTask.Id,
                            TaskCode = templateTask.TaskCode,
                            TaskName = templateTask.TaskName,
                            TaskCategory = templateTask.TaskCategory,
                            Description = templateTask.Description,
                            DueDate = resignation.ProposedLastWorkingDate.AddDays(templateTask.DueDayOffset),
                            TaskStatus = "Pending",
                            IsRequired = templateTask.IsRequired,
                            RequiresDocument = templateTask.RequiresDocument,
                            SortOrder = templateTask.SortOrder,
                            IsActive = true,
                            CreateDateTime = now,
                            CreateBy = actorUserId
                        }).ToList()
                        : OffboardingHandoverService.BuildDefaultHandoverTasks(
                            checklist.Id,
                            resignation.ProposedLastWorkingDate,
                            actorUserId,
                            now);
                }
                else
                {
                    tasksToCreate = OffboardingHandoverService.BuildDefaultHandoverTasks(
                        checklist.Id,
                        resignation.ProposedLastWorkingDate,
                        actorUserId,
                        now);
                }

                checklist.TotalTask = tasksToCreate.Count;
                checklist.RequiredTask = tasksToCreate.Count(x => x.IsRequired);

                _dbContext.WfpOffboardingChecklists.Add(checklist);
                _dbContext.WfpOffboardingTasks.AddRange(tasksToCreate);
                createdTaskCount = tasksToCreate.Count;
            }

            // BE-FIN-112: Inisiasi Exit Clearance dan evaluasi gerbang Finance (INT-HR-FIN-002 §P.4)
            bool isFinanceCleared = false;
            if (resignation.EmployeeId.HasValue)
            {
                var financeClearance = await _financeClearanceService.GetAsync(resignation.EmployeeId.Value, cancellationToken);
                isFinanceCleared = financeClearance.IsCleared;
            }

            var clearanceNumber = await AllocateNumberAsync(
                ExitClearanceSequenceKey,
                ExitClearancePrefix,
                NumberSeriesResetPolicies.Monthly,
                actorUserId,
                cancellationToken);

            var exitClearance = new TrxExitClearance
            {
                Id = Guid.NewGuid(),
                ClearanceNumber = clearanceNumber,
                EmployeeSeparationId = separation.Id,
                WorkforceProfileId = resignation.WorkforceProfileId,
                EmployeeId = resignation.EmployeeId,
                OffboardingChecklistId = checklist?.Id,
                StartDate = now,
                DueDate = resignation.ProposedLastWorkingDate,
                ClearanceStatus = "Draft",
                IsFinanceCleared = isFinanceCleared,
                IsDepartmentCleared = false,
                IsAssetCleared = false,
                IsPayrollCleared = false,
                IsItAccessCleared = false,
                IsHrCleared = false,
                TotalItem = 6,
                ClearedItem = isFinanceCleared ? 1 : 0,
                ProgressPercentage = isFinanceCleared ? Math.Round(1m / 6m * 100m, 2) : 0m,
                Notes = $"Inisiasi exit clearance dari pemisahan pegawai {separation.SeparationNumber}.",
                IsActive = true,
                CreateDateTime = now,
                CreateBy = actorUserId
            };
            _dbContext.TrxExitClearances.Add(exitClearance);

            // BE-FIN-112 & INT-HR-FIN-003 §P.5: Kirim notifikasi pemisahan pegawai ke Finance
            if (resignation.EmployeeId.HasValue)
            {
                await _separationNoticeService.ProcessNoticeAsync(new SeparationNoticeRequest
                {
                    EmployeeId = resignation.EmployeeId.Value,
                    SeparationDate = DateOnly.FromDateTime(resignation.ProposedLastWorkingDate),
                    Reason = resignation.ResignationReason,
                    SeparationId = separation.Id
                }, cancellationToken);
            }

            resignation.EmployeeSeparationId = separation.Id;
            resignation.RequestStatus = ResignationValueConstants.Status.HandoffCompleted;
            resignation.UpdateDateTime = now;
            resignation.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return ResignationServiceResult<ResignationHandoffResponse>.Ok(
                new ResignationHandoffResponse
                {
                    ResignationRequestId = resignation.Id,
                    EmployeeSeparationId = separation.Id,
                    SeparationNumber = separation.SeparationNumber,
                    OffboardingChecklistId = checklist?.Id,
                    OffboardingChecklistNumber = checklist?.ChecklistNumber,
                    CreatedTaskCount = createdTaskCount,
                    RequestStatus = resignation.RequestStatus
                },
                checklist == null
                    ? "Pengajuan resign berhasil di-handoff ke separation. Checklist belum dibuat karena template tidak tersedia atau tidak dipilih."
                    : "Pengajuan resign berhasil di-handoff ke separation dan offboarding checklist.");
        }

        private async Task<ResignationHandoffResponse> BuildExistingResponseAsync(
            TrxResignationRequest resignation,
            CancellationToken cancellationToken)
        {
            var separation = await _dbContext.TrxEmployeeSeparations
                .AsNoTracking()
                .FirstAsync(x => x.Id == resignation.EmployeeSeparationId, cancellationToken);
            var checklist = await _dbContext.WfpOffboardingChecklists
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.EmployeeSeparationId == separation.Id &&
                    !x.IsDelete,
                    cancellationToken);

            return new ResignationHandoffResponse
            {
                ResignationRequestId = resignation.Id,
                EmployeeSeparationId = separation.Id,
                SeparationNumber = separation.SeparationNumber,
                OffboardingChecklistId = checklist?.Id,
                OffboardingChecklistNumber = checklist?.ChecklistNumber,
                CreatedTaskCount = checklist?.TotalTask ?? 0,
                RequestStatus = resignation.RequestStatus
            };
        }

        private async Task<MstOffboardingTemplate?> ResolveTemplateAsync(
            TrxResignationRequest resignation,
            Guid? requestedTemplateId,
            CancellationToken cancellationToken)
        {
            var today = DateTime.UtcNow;
            var query = _dbContext.MstOffboardingTemplates
                .AsNoTracking()
                .Where(x =>
                    x.IsActive &&
                    !x.IsDelete &&
                    (x.SeparationType == "Resignation" || x.SeparationType == "General") &&
                    (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value <= today) &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= today));

            if (requestedTemplateId.HasValue)
            {
                return await query.FirstOrDefaultAsync(x => x.Id == requestedTemplateId.Value, cancellationToken);
            }

            var organization = await _dbContext.WfpOrganizationAssignments
                .AsNoTracking()
                .Where(x =>
                    x.WorkforceProfileId == resignation.WorkforceProfileId &&
                    x.IsActive &&
                    !x.IsDelete &&
                    x.EffectiveStartDate <= today &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= today))
                .OrderByDescending(x => x.IsPrimary)
                .ThenByDescending(x => x.EffectiveStartDate)
                .FirstOrDefaultAsync(cancellationToken);

            return await query
                .OrderByDescending(x =>
                    organization != null &&
                    x.LegalEntityId == organization.LegalEntityId)
                .ThenByDescending(x =>
                    organization != null &&
                    x.HospitalSiteId == organization.HospitalSiteId)
                .ThenByDescending(x =>
                    organization != null &&
                    x.OrganizationUnitId == organization.OrganizationUnitId)
                .ThenByDescending(x =>
                    organization != null &&
                    x.DepartmentId == organization.DepartmentId)
                .ThenByDescending(x =>
                    organization != null &&
                    x.PositionId == organization.PositionId)
                .ThenByDescending(x => x.IsDefault)
                .ThenByDescending(x => x.Version)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<Guid?> ResolvePrimaryManagerAsync(
            Guid workforceProfileId,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            return await _dbContext.WfpManagerAssignments
                .AsNoTracking()
                .Where(x =>
                    x.WorkforceProfileId == workforceProfileId &&
                    x.IsActive &&
                    !x.IsDelete &&
                    x.IsPrimaryManager &&
                    x.EffectiveStartDate <= now &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= now))
                .OrderByDescending(x => x.EffectiveStartDate)
                .Select(x => (Guid?)x.ManagerWorkforceProfileId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private static Guid? NormalizeGuid(Guid? value)
        {
            return value.HasValue && value.Value != Guid.Empty ? value : null;
        }

        private static string? NormalizeText(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        public async Task<ResignationServiceResult<ResignationHandoffResponse>> HandoffLifecycleSeparationAsync(
            Guid workforceProfileId,
            Guid? employeeId,
            string separationType,
            DateOnly lastWorkingDate,
            string? reasonText,
            string? notes,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var lastWorkingDateTime = lastWorkingDate.ToDateTime(TimeOnly.MinValue);

            // PLAN-REPAIR-044 M6: pemanggil (keputusan kontrak, masa percobaan) hanya tahu profilnya. Tanpa EmployeeId, Finance tidak
            // menerima pemberitahuan dan exit clearance tidak pernah dapat diselesaikan.
            employeeId ??= await _dbContext.MstEmployees
                .Where(e => e.WorkforceProfileId == workforceProfileId && !e.IsDelete)
                .Select(e => (Guid?)e.Id)
                .FirstOrDefaultAsync(cancellationToken);

            // 1. Cek idempoten: jika sudah ada pemisahan berstatus bukan delete dengan rujukan sama
            var existingSeparation = await _dbContext.TrxEmployeeSeparations
                .FirstOrDefaultAsync(x =>
                    x.WorkforceProfileId == workforceProfileId &&
                    x.SeparationType == separationType &&
                    !x.IsDelete,
                    cancellationToken);

            if (existingSeparation != null)
            {
                return ResignationServiceResult<ResignationHandoffResponse>.Ok(
                    new ResignationHandoffResponse
                    {
                        EmployeeSeparationId = existingSeparation.Id,
                        SeparationNumber = existingSeparation.SeparationNumber,
                        RequestStatus = existingSeparation.SeparationStatus
                    },
                    $"Pemisahan {separationType} sudah pernah dibuat sebelumnya.");
            }

            // 2. Buat TrxEmployeeSeparation
            var sepNumber = await AllocateNumberAsync(
                EmployeeRelationNumberSeries.Keys.Separation,
                EmployeeRelationNumberSeries.Prefixes.Separation,
                EmployeeRelationNumberSeries.ResetPolicies.Separation,
                actorUserId,
                cancellationToken);
            var separation = new TrxEmployeeSeparation
            {
                Id = Guid.NewGuid(),
                SeparationNumber = sepNumber,
                WorkforceProfileId = workforceProfileId,
                EmployeeId = employeeId,
                SeparationType = separationType,
                RequestDate = now,
                ApprovedDate = now,
                EffectiveSeparationDate = lastWorkingDateTime,
                LastWorkingDate = lastWorkingDateTime,
                SeparationStatus = "Approved",
                ApprovalStatus = "Approved",
                ApprovedByUserId = actorUserId,
                ReasonText = NormalizeText(reasonText) ?? $"Pemisahan {separationType}",
                Notes = NormalizeText(notes),
                IsActive = true,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            _dbContext.TrxEmployeeSeparations.Add(separation);

            // 3. Evaluasi Finance Clearance
            bool isFinanceCleared = false;
            if (employeeId.HasValue)
            {
                var financeClearance = await _financeClearanceService.GetAsync(employeeId.Value, cancellationToken);
                isFinanceCleared = financeClearance.IsCleared;
            }

            // 4. Buat TrxExitClearance
            var excNumber = await AllocateNumberAsync(
                ExitClearanceSequenceKey,
                ExitClearancePrefix,
                NumberSeriesResetPolicies.Monthly,
                actorUserId,
                cancellationToken);
            var exitClearance = new TrxExitClearance
            {
                Id = Guid.NewGuid(),
                ClearanceNumber = excNumber,
                EmployeeSeparationId = separation.Id,
                WorkforceProfileId = workforceProfileId,
                EmployeeId = employeeId,
                StartDate = now,
                DueDate = lastWorkingDateTime,
                ClearanceStatus = "Draft",
                IsFinanceCleared = isFinanceCleared,
                IsDepartmentCleared = false,
                IsAssetCleared = false,
                IsPayrollCleared = false,
                IsItAccessCleared = false,
                IsHrCleared = false,
                TotalItem = 6,
                ClearedItem = isFinanceCleared ? 1 : 0,
                ProgressPercentage = isFinanceCleared ? Math.Round(1m / 6m * 100m, 2) : 0m,
                Notes = $"Inisiasi exit clearance dari pemisahan {separationType} {separation.SeparationNumber}.",
                IsActive = true,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            _dbContext.TrxExitClearances.Add(exitClearance);

            // 5. Notifikasi Finance jika employeeId tersedia
            if (employeeId.HasValue)
            {
                await _separationNoticeService.ProcessNoticeAsync(new SeparationNoticeRequest
                {
                    EmployeeId = employeeId.Value,
                    SeparationDate = lastWorkingDate,
                    Reason = reasonText,
                    SeparationId = separation.Id
                }, cancellationToken);
            }

            // Simpan perubahan dalam transaksi pemanggil
            await _dbContext.SaveChangesAsync(cancellationToken);

            return ResignationServiceResult<ResignationHandoffResponse>.Ok(
                new ResignationHandoffResponse
                {
                    EmployeeSeparationId = separation.Id,
                    SeparationNumber = separation.SeparationNumber,
                    RequestStatus = separation.SeparationStatus
                },
                $"Pemisahan {separationType} berhasil dibuat dan exit clearance dibuka.");
        }

        private Task<string> AllocateNumberAsync(
            string sequenceKey,
            string prefix,
            string resetPolicy,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            if (_numberSeriesAllocator != null)
            {
                return _numberSeriesAllocator.AllocateAsync(
                    new NumberAllocationRequest(
                        SequenceKey: sequenceKey,
                        Prefix: prefix,
                        ResetPolicy: resetPolicy,
                        SequenceDigits: SequenceDigits,
                        ActorUserId: actorUserId,
                        Instant: DateTimeOffset.UtcNow),
                    cancellationToken);
            }

            return Task.FromResult($"{prefix}-{DateTime.UtcNow:yyyyMM}-{Guid.NewGuid():N}"[..16]);
        }
    }
}

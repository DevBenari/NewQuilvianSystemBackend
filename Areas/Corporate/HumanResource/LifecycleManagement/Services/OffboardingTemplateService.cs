using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services
{
    public class OffboardingTemplateService : IOffboardingTemplateService
    {
        private static readonly HashSet<string> AllowedSeparationTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "General",
            "Resignation",
            "Retirement",
            "Termination"
        };

        private readonly ApplicationDbContext _dbContext;

        public OffboardingTemplateService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public async Task<PagedResult<OffboardingTemplateListResponse>> GetPagedAsync(
            string? separationType,
            bool? isActive,
            string? search,
            int pageNumber = 1,
            int pageSize = 25,
            CancellationToken cancellationToken = default)
        {
            var query = _dbContext.MstOffboardingTemplates
                .AsNoTracking()
                .Include(x => x.OrganizationUnit)
                .Include(x => x.Department)
                .Include(x => x.Tasks)
                .Where(x => !x.IsDelete);

            if (!string.IsNullOrWhiteSpace(separationType))
            {
                var sep = separationType.Trim().ToLowerInvariant();
                query = query.Where(x => x.SeparationType.ToLower() == sep);
            }

            if (isActive.HasValue)
            {
                query = query.Where(x => x.IsActive == isActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLowerInvariant();
                query = query.Where(x =>
                    x.TemplateCode.ToLower().Contains(term) ||
                    x.TemplateName.ToLower().Contains(term));
            }

            var totalData = await query.CountAsync(cancellationToken);
            var safePage = Math.Max(1, pageNumber);
            var safeSize = Math.Clamp(pageSize, 1, 100);

            var items = await query
                .OrderByDescending(x => x.IsActive)
                .ThenByDescending(x => x.IsDefault)
                .ThenByDescending(x => x.CreateDateTime)
                .Skip((safePage - 1) * safeSize)
                .Take(safeSize)
                .Select(x => new OffboardingTemplateListResponse
                {
                    Id = x.Id,
                    TemplateCode = x.TemplateCode,
                    TemplateName = x.TemplateName,
                    SeparationType = x.SeparationType,
                    Version = x.Version,
                    OrganizationUnitId = x.OrganizationUnitId,
                    OrganizationUnitName = x.OrganizationUnit != null ? x.OrganizationUnit.UnitName : null,
                    DepartmentId = x.DepartmentId,
                    DepartmentName = x.Department != null ? x.Department.DepartmentName : null,
                    TargetCompletionDays = x.TargetCompletionDays,
                    IsDefault = x.IsDefault,
                    IsActive = x.IsActive,
                    TaskCount = x.Tasks.Count(t => !t.IsDelete && t.IsActive),
                    Description = x.Description,
                    CreateDateTime = x.CreateDateTime
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<OffboardingTemplateListResponse>
            {
                Items = items,
                TotalData = totalData,
                PageNumber = safePage,
                PageSize = safeSize,
                TotalPage = (int)Math.Ceiling((double)totalData / safeSize)
            };
        }

        public async Task<OffboardingTemplateDetailResponse?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var entity = await _dbContext.MstOffboardingTemplates
                .AsNoTracking()
                .Include(x => x.OrganizationUnit)
                .Include(x => x.Department)
                .Include(x => x.Tasks)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken);

            return entity == null ? null : MapDetail(entity);
        }

        public async Task<OffboardingTemplateDetailResponse> CreateAsync(
            CreateOffboardingTemplateRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var code = request.TemplateCode.Trim().ToUpperInvariant();
            var name = request.TemplateName.Trim();
            var sepType = NormalizeSeparationType(request.SeparationType);

            var duplicateCode = await _dbContext.MstOffboardingTemplates
                .AnyAsync(x => !x.IsDelete && x.TemplateCode.ToLower() == code.ToLower(), cancellationToken);
            if (duplicateCode)
            {
                throw new InvalidOperationException($"Kode template offboarding '{code}' sudah digunakan.");
            }

            var now = DateTime.UtcNow;

            if (request.IsDefault)
            {
                await ClearSiblingDefaultsAsync(sepType, request.OrganizationUnitId, request.DepartmentId, null, actorUserId, now, cancellationToken);
            }

            var entity = new MstOffboardingTemplate
            {
                Id = Guid.NewGuid(),
                TemplateCode = code,
                TemplateName = name,
                SeparationType = sepType,
                Version = 1,
                OrganizationUnitId = NormalizeGuid(request.OrganizationUnitId),
                DepartmentId = NormalizeGuid(request.DepartmentId),
                PositionId = NormalizeGuid(request.PositionId),
                TargetCompletionDays = request.TargetCompletionDays,
                AutoCreateChecklist = true,
                IsDefault = request.IsDefault,
                Description = request.Description?.Trim(),
                IsActive = true,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            _dbContext.MstOffboardingTemplates.Add(entity);

            if (request.Tasks is { Count: > 0 })
            {
                var order = 1;
                foreach (var t in request.Tasks)
                {
                    _dbContext.MstOffboardingTemplateTasks.Add(new MstOffboardingTemplateTask
                    {
                        Id = Guid.NewGuid(),
                        OffboardingTemplateId = entity.Id,
                        TaskCode = t.TaskCode.Trim().ToUpperInvariant(),
                        TaskName = t.TaskName.Trim(),
                        TaskCategory = string.IsNullOrWhiteSpace(t.TaskCategory) ? "WorkUnitHandover" : t.TaskCategory.Trim(),
                        ResponsiblePartyType = string.IsNullOrWhiteSpace(t.ResponsiblePartyType) ? "UnitHead" : t.ResponsiblePartyType.Trim(),
                        DueDayOffset = t.DueDayOffset,
                        IsRequired = t.IsRequired,
                        RequiresDocument = t.RequiresDocument,
                        RequiresVerification = t.RequiresVerification,
                        CompletionSource = "Manual",
                        SortOrder = t.SortOrder > 0 ? t.SortOrder : order,
                        Description = t.Description?.Trim(),
                        IsActive = true,
                        CreateDateTime = now,
                        CreateBy = actorUserId
                    });
                    order++;
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return (await GetByIdAsync(entity.Id, cancellationToken))!;
        }

        public async Task<OffboardingTemplateDetailResponse> UpdateAsync(
            Guid id,
            UpdateOffboardingTemplateRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await _dbContext.MstOffboardingTemplates
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Template offboarding tidak ditemukan.");

            var sepType = NormalizeSeparationType(request.SeparationType);
            var now = DateTime.UtcNow;

            if (request.IsDefault && entity.IsActive)
            {
                await ClearSiblingDefaultsAsync(sepType, request.OrganizationUnitId, request.DepartmentId, entity.Id, actorUserId, now, cancellationToken);
            }

            entity.TemplateName = request.TemplateName.Trim();
            entity.SeparationType = sepType;
            entity.OrganizationUnitId = NormalizeGuid(request.OrganizationUnitId);
            entity.DepartmentId = NormalizeGuid(request.DepartmentId);
            entity.PositionId = NormalizeGuid(request.PositionId);
            entity.TargetCompletionDays = request.TargetCompletionDays;
            entity.IsDefault = request.IsDefault;
            entity.Description = request.Description?.Trim();
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return (await GetByIdAsync(entity.Id, cancellationToken))!;
        }

        public async Task<OffboardingTemplateDetailResponse> ToggleStatusAsync(
            Guid id,
            bool isActive,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await _dbContext.MstOffboardingTemplates
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Template offboarding tidak ditemukan.");

            var now = DateTime.UtcNow;
            entity.IsActive = isActive;
            if (!isActive)
            {
                entity.IsDefault = false;
            }
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return (await GetByIdAsync(entity.Id, cancellationToken))!;
        }

        public async Task<OffboardingTemplateTaskResponse> AddTaskAsync(
            Guid templateId,
            OffboardingTemplateTaskRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var templateExists = await _dbContext.MstOffboardingTemplates
                .AnyAsync(x => x.Id == templateId && !x.IsDelete, cancellationToken);
            if (!templateExists)
            {
                throw new KeyNotFoundException("Template offboarding tidak ditemukan.");
            }

            var taskCode = request.TaskCode.Trim().ToUpperInvariant();
            var duplicateTaskCode = await _dbContext.MstOffboardingTemplateTasks
                .AnyAsync(x => x.OffboardingTemplateId == templateId && !x.IsDelete && x.TaskCode.ToLower() == taskCode.ToLower(), cancellationToken);
            if (duplicateTaskCode)
            {
                throw new InvalidOperationException($"Kode tugas '{taskCode}' sudah ada pada template ini.");
            }

            var now = DateTime.UtcNow;
            var entity = new MstOffboardingTemplateTask
            {
                Id = Guid.NewGuid(),
                OffboardingTemplateId = templateId,
                TaskCode = taskCode,
                TaskName = request.TaskName.Trim(),
                TaskCategory = string.IsNullOrWhiteSpace(request.TaskCategory) ? "WorkUnitHandover" : request.TaskCategory.Trim(),
                ResponsiblePartyType = string.IsNullOrWhiteSpace(request.ResponsiblePartyType) ? "UnitHead" : request.ResponsiblePartyType.Trim(),
                DueDayOffset = request.DueDayOffset,
                IsRequired = request.IsRequired,
                RequiresDocument = request.RequiresDocument,
                RequiresVerification = request.RequiresVerification,
                CompletionSource = "Manual",
                SortOrder = request.SortOrder > 0 ? request.SortOrder : 1,
                Description = request.Description?.Trim(),
                IsActive = true,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            _dbContext.MstOffboardingTemplateTasks.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return MapTask(entity);
        }

        public async Task<OffboardingTemplateTaskResponse> UpdateTaskAsync(
            Guid templateId,
            Guid taskId,
            OffboardingTemplateTaskRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await _dbContext.MstOffboardingTemplateTasks
                .FirstOrDefaultAsync(x => x.Id == taskId && x.OffboardingTemplateId == templateId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Tugas template offboarding tidak ditemukan.");

            var taskCode = request.TaskCode.Trim().ToUpperInvariant();
            var duplicateTaskCode = await _dbContext.MstOffboardingTemplateTasks
                .AnyAsync(x => x.OffboardingTemplateId == templateId && x.Id != taskId && !x.IsDelete && x.TaskCode.ToLower() == taskCode.ToLower(), cancellationToken);
            if (duplicateTaskCode)
            {
                throw new InvalidOperationException($"Kode tugas '{taskCode}' sudah ada pada template ini.");
            }

            entity.TaskCode = taskCode;
            entity.TaskName = request.TaskName.Trim();
            entity.TaskCategory = string.IsNullOrWhiteSpace(request.TaskCategory) ? "WorkUnitHandover" : request.TaskCategory.Trim();
            entity.ResponsiblePartyType = string.IsNullOrWhiteSpace(request.ResponsiblePartyType) ? "UnitHead" : request.ResponsiblePartyType.Trim();
            entity.DueDayOffset = request.DueDayOffset;
            entity.IsRequired = request.IsRequired;
            entity.RequiresDocument = request.RequiresDocument;
            entity.RequiresVerification = request.RequiresVerification;
            entity.SortOrder = request.SortOrder > 0 ? request.SortOrder : entity.SortOrder;
            entity.Description = request.Description?.Trim();
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync(cancellationToken);
            return MapTask(entity);
        }

        public async Task DeleteTaskAsync(
            Guid templateId,
            Guid taskId,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = await _dbContext.MstOffboardingTemplateTasks
                .FirstOrDefaultAsync(x => x.Id == taskId && x.OffboardingTemplateId == templateId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Tugas template offboarding tidak ditemukan.");

            var now = DateTime.UtcNow;
            entity.IsDelete = true;
            entity.IsActive = false;
            entity.DeleteBy = actorUserId;
            entity.DeleteDateTime = now;
            entity.UpdateBy = actorUserId;
            entity.UpdateDateTime = now;

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        private async Task ClearSiblingDefaultsAsync(
            string separationType,
            Guid? organizationUnitId,
            Guid? departmentId,
            Guid? excludeId,
            Guid actorUserId,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var normUnit = NormalizeGuid(organizationUnitId);
            var normDept = NormalizeGuid(departmentId);

            var siblings = await _dbContext.MstOffboardingTemplates
                .Where(x =>
                    !x.IsDelete &&
                    x.IsDefault &&
                    x.SeparationType == separationType &&
                    x.OrganizationUnitId == normUnit &&
                    x.DepartmentId == normDept &&
                    (!excludeId.HasValue || x.Id != excludeId.Value))
                .ToListAsync(cancellationToken);

            foreach (var s in siblings)
            {
                s.IsDefault = false;
                s.UpdateBy = actorUserId;
                s.UpdateDateTime = now;
            }
        }

        private static string NormalizeSeparationType(string? value)
        {
            var trimmed = value?.Trim() ?? string.Empty;
            var match = AllowedSeparationTypes.FirstOrDefault(x => string.Equals(x, trimmed, StringComparison.OrdinalIgnoreCase));
            if (match == null)
            {
                throw new ArgumentException($"Jenis pemberhentian tidak valid: '{value}'. Nilai yang diizinkan: General, Resignation, Retirement, Termination.");
            }
            return match;
        }

        private static Guid? NormalizeGuid(Guid? value) =>
            value.HasValue && value.Value != Guid.Empty ? value : null;

        private static OffboardingTemplateDetailResponse MapDetail(MstOffboardingTemplate x) => new()
        {
            Id = x.Id,
            TemplateCode = x.TemplateCode,
            TemplateName = x.TemplateName,
            SeparationType = x.SeparationType,
            Version = x.Version,
            OrganizationUnitId = x.OrganizationUnitId,
            OrganizationUnitName = x.OrganizationUnit?.UnitName,
            DepartmentId = x.DepartmentId,
            DepartmentName = x.Department?.DepartmentName,
            TargetCompletionDays = x.TargetCompletionDays,
            AutoCreateChecklist = x.AutoCreateChecklist,
            RequiresExitInterview = x.RequiresExitInterview,
            RequiresAssetClearance = x.RequiresAssetClearance,
            RequiresAccessRevocation = x.RequiresAccessRevocation,
            RequiresFinalPayrollClearance = x.RequiresFinalPayrollClearance,
            EffectiveStartDate = x.EffectiveStartDate,
            EffectiveEndDate = x.EffectiveEndDate,
            IsDefault = x.IsDefault,
            IsActive = x.IsActive,
            TaskCount = x.Tasks.Count(t => !t.IsDelete && t.IsActive),
            Description = x.Description,
            CreateDateTime = x.CreateDateTime,
            Tasks = x.Tasks
                .Where(t => !t.IsDelete)
                .OrderBy(t => t.SortOrder)
                .ThenBy(t => t.CreateDateTime)
                .Select(MapTask)
                .ToList()
        };

        private static OffboardingTemplateTaskResponse MapTask(MstOffboardingTemplateTask t) => new()
        {
            Id = t.Id,
            OffboardingTemplateId = t.OffboardingTemplateId,
            TaskCode = t.TaskCode,
            TaskName = t.TaskName,
            TaskCategory = t.TaskCategory,
            ResponsiblePartyType = t.ResponsiblePartyType,
            DueDayOffset = t.DueDayOffset,
            IsRequired = t.IsRequired,
            RequiresDocument = t.RequiresDocument,
            RequiresVerification = t.RequiresVerification,
            SortOrder = t.SortOrder,
            Description = t.Description,
            IsActive = t.IsActive
        };
    }
}

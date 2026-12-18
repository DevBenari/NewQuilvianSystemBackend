using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Services
{
    public class WorkflowCategoryService : IWorkflowCategoryService
    {
        private readonly ApplicationDbContext _dbContext;

        public WorkflowCategoryService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<WorkflowCategorySummaryResponse> GetSummaryAsync(CancellationToken cancellationToken)
        {
            var query = BaseQuery();
            return new WorkflowCategorySummaryResponse
            {
                TotalCategory = await query.CountAsync(cancellationToken),
                ActiveCategory = await query.CountAsync(x => x.IsActive, cancellationToken),
                InactiveCategory = await query.CountAsync(x => !x.IsActive, cancellationToken),
                SystemDefinedCategory = await query.CountAsync(x => x.IsSystemDefined, cancellationToken)
            };
        }

        public async Task<PagedResult<WorkflowCategoryResponse>> GetListAsync(
            string? search,
            string? moduleCode,
            bool? isActive,
            bool? isSystemDefined,
            string? sortBy,
            string? sortDirection,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            (pageNumber, pageSize) = NormalizePaging(pageNumber, pageSize);
            var query = ApplyFilters(BaseQuery(), search, moduleCode, isActive, isSystemDefined);
            var totalData = await query.CountAsync(cancellationToken);

            var rows = await ApplySorting(query, sortBy, sortDirection)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new WorkflowCategoryProjection
                {
                    Id = x.Id,
                    CategoryCode = x.CategoryCode,
                    CategoryName = x.CategoryName,
                    ModuleCode = x.ModuleCode,
                    Description = x.Description,
                    IsSystemDefined = x.IsSystemDefined,
                    IsActive = x.IsActive,
                    WorkflowDefinitionCount = _dbContext.Set<MstWorkflowDefinition>().Count(d =>
                        !d.IsDelete && d.WorkflowCategory.ToLower() == x.CategoryCode.ToLower()),
                    ActiveWorkflowDefinitionCount = _dbContext.Set<MstWorkflowDefinition>().Count(d =>
                        !d.IsDelete && d.IsActive && d.WorkflowCategory.ToLower() == x.CategoryCode.ToLower()),
                    DraftWorkflowDefinitionCount = _dbContext.Set<MstWorkflowDefinition>().Count(d =>
                        !d.IsDelete && d.WorkflowStatus == "Draft" && d.WorkflowCategory.ToLower() == x.CategoryCode.ToLower()),
                    CreateDateTime = x.CreateDateTime,
                    CreateBy = x.CreateBy,
                    CreateByName = x.CreateBy == Guid.Empty
                        ? null
                        : _dbContext.Users.Where(u => u.Id == x.CreateBy)
                            .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                            .FirstOrDefault(),
                    UpdateDateTime = x.UpdateDateTime,
                    UpdateBy = x.UpdateBy,
                    UpdateByName = x.UpdateBy == Guid.Empty
                        ? null
                        : _dbContext.Users.Where(u => u.Id == x.UpdateBy)
                            .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                            .FirstOrDefault()
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<WorkflowCategoryResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = totalData == 0 ? 0 : (int)Math.Ceiling(totalData / (double)pageSize),
                Items = rows.Select(MapProjection).ToList()
            };
        }

        public async Task<PagedResult<WorkflowCategoryOptionResponse>> GetOptionsAsync(
            string? search,
            string? moduleCode,
            bool onlyActive,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            (pageNumber, pageSize) = NormalizePaging(pageNumber, pageSize);
            var query = BaseQuery();
            if (onlyActive)
                query = query.Where(x => x.IsActive);
            if (!string.IsNullOrWhiteSpace(moduleCode))
            {
                var module = moduleCode.Trim().ToLower();
                query = query.Where(x => x.ModuleCode.ToLower() == module);
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(x =>
                    x.CategoryCode.ToLower().Contains(keyword) ||
                    x.CategoryName.ToLower().Contains(keyword));
            }

            var totalData = await query.CountAsync(cancellationToken);
            var rows = await query
                .OrderBy(x => x.CategoryName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new
                {
                    x.Id,
                    x.CategoryCode,
                    x.CategoryName,
                    x.ModuleCode,
                    x.IsActive
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<WorkflowCategoryOptionResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = totalData == 0 ? 0 : (int)Math.Ceiling(totalData / (double)pageSize),
                Items = rows.Select(x =>
                {
                    var module = WorkflowCategoryIntegrationRegistry.FindModule(x.ModuleCode);
                    return new WorkflowCategoryOptionResponse
                    {
                        Id = x.Id,
                        Value = x.CategoryCode,
                        Label = x.CategoryName,
                        ModuleCode = x.ModuleCode,
                        ModuleName = module?.ModuleName ?? x.ModuleCode,
                        IsModuleIntegrated = module?.IsIntegrated == true,
                        IsActive = x.IsActive
                    };
                }).ToList()
            };
        }

        public async Task<WorkflowCategoryDetailResponse> GetDetailAsync(Guid id, CancellationToken cancellationToken)
        {
            var category = await BaseQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                ?? throw NotFound();

            var normalizedCode = category.CategoryCode.ToLower();
            var definitions = await _dbContext.Set<MstWorkflowDefinition>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.WorkflowCategory.ToLower() == normalizedCode)
                .OrderBy(x => x.WorkflowName)
                .ThenByDescending(x => x.Version)
                .Select(x => new WorkflowCategoryDefinitionResponse
                {
                    Id = x.Id,
                    WorkflowCode = x.WorkflowCode,
                    WorkflowName = x.WorkflowName,
                    RequestType = x.RequestType,
                    Version = x.Version,
                    WorkflowStatus = x.WorkflowStatus,
                    IsActive = x.IsActive
                })
                .ToListAsync(cancellationToken);

            var response = await BuildResponseAsync(category, cancellationToken);
            return new WorkflowCategoryDetailResponse
            {
                Id = response.Id,
                CategoryCode = response.CategoryCode,
                CategoryName = response.CategoryName,
                ModuleCode = response.ModuleCode,
                ModuleName = response.ModuleName,
                IsModuleIntegrated = response.IsModuleIntegrated,
                Description = response.Description,
                IsSystemDefined = response.IsSystemDefined,
                IsActive = response.IsActive,
                WorkflowDefinitionCount = response.WorkflowDefinitionCount,
                ActiveWorkflowDefinitionCount = response.ActiveWorkflowDefinitionCount,
                InactiveWorkflowDefinitionCount = response.InactiveWorkflowDefinitionCount,
                DraftWorkflowDefinitionCount = response.DraftWorkflowDefinitionCount,
                CanChangeCode = response.CanChangeCode,
                CanChangeModule = response.CanChangeModule,
                CanDelete = response.CanDelete,
                DeleteRestrictionReason = response.DeleteRestrictionReason,
                CreateDateTime = response.CreateDateTime,
                CreateBy = response.CreateBy,
                CreateByName = response.CreateByName,
                UpdateDateTime = response.UpdateDateTime,
                UpdateBy = response.UpdateBy,
                UpdateByName = response.UpdateByName,
                WorkflowDefinitions = definitions
            };
        }

        public async Task<WorkflowCategoryMutationResponse> CreateAsync(
            CreateWorkflowCategoryRequest request,
            Guid actorId,
            CancellationToken cancellationToken)
        {
            var normalized = await ValidateRequestAsync(null, request, cancellationToken);
            var entity = new MstWorkflowCategory
            {
                Id = Guid.NewGuid(),
                CategoryCode = normalized.CategoryCode,
                CategoryName = normalized.CategoryName,
                ModuleCode = normalized.ModuleCode,
                Description = normalized.Description,
                IsSystemDefined = false,
                IsActive = request.IsActive,
                IsDelete = false,
                IsCancel = false,
                CreateBy = actorId,
                CreateDateTime = DateTime.UtcNow
            };

            _dbContext.Set<MstWorkflowCategory>().Add(entity);
            await SaveMutationAsync(cancellationToken);
            return MapMutation(entity);
        }

        public async Task<WorkflowCategoryMutationResponse> UpdateAsync(
            Guid id,
            UpdateWorkflowCategoryRequest request,
            Guid actorId,
            CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Set<MstWorkflowCategory>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw NotFound();
            var normalized = await ValidateRequestAsync(id, request, cancellationToken);
            var used = await IsUsedAsync(entity.CategoryCode, cancellationToken);

            if ((entity.IsSystemDefined || used) &&
                !string.Equals(entity.CategoryCode, normalized.CategoryCode, StringComparison.Ordinal))
            {
                throw BadRequest("Kode kategori bawaan sistem atau yang sudah digunakan tidak dapat diubah.");
            }

            if ((entity.IsSystemDefined || used) &&
                !string.Equals(entity.ModuleCode, normalized.ModuleCode, StringComparison.OrdinalIgnoreCase))
            {
                throw BadRequest("Modul kategori bawaan sistem atau yang sudah digunakan tidak dapat diubah.");
            }

            entity.CategoryCode = normalized.CategoryCode;
            entity.CategoryName = normalized.CategoryName;
            entity.ModuleCode = normalized.ModuleCode;
            entity.Description = normalized.Description;
            entity.IsActive = request.IsActive;
            entity.UpdateBy = actorId;
            entity.UpdateDateTime = DateTime.UtcNow;

            await SaveMutationAsync(cancellationToken);
            return MapMutation(entity);
        }

        public async Task<WorkflowCategoryMutationResponse> UpdateStatusAsync(
            Guid id,
            bool isActive,
            Guid actorId,
            CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Set<MstWorkflowCategory>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw NotFound();

            if (isActive)
            {
                var module = WorkflowCategoryIntegrationRegistry.FindModule(entity.ModuleCode);
                if (module?.IsIntegrated != true)
                    throw BadRequest("Kategori tidak dapat diaktifkan karena modul belum terintegrasi dengan Workflow Engine.");
            }

            entity.IsActive = isActive;
            entity.UpdateBy = actorId;
            entity.UpdateDateTime = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
            return MapMutation(entity);
        }

        public async Task DeleteAsync(Guid id, Guid actorId, CancellationToken cancellationToken)
        {
            var entity = await _dbContext.Set<MstWorkflowCategory>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw NotFound();

            if (entity.IsSystemDefined)
                throw BadRequest("Kategori bawaan sistem tidak dapat dihapus.");
            if (await IsUsedAsync(entity.CategoryCode, cancellationToken))
                throw BadRequest("Kategori tidak dapat dihapus karena sudah digunakan oleh definisi workflow.");

            var now = DateTime.UtcNow;
            entity.IsDelete = true;
            entity.IsActive = false;
            entity.DeleteBy = actorId;
            entity.DeleteDateTime = now;
            entity.UpdateBy = actorId;
            entity.UpdateDateTime = now;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        private IQueryable<MstWorkflowCategory> BaseQuery() =>
            _dbContext.Set<MstWorkflowCategory>().AsNoTracking().Where(x => !x.IsDelete);

        private static IQueryable<MstWorkflowCategory> ApplyFilters(
            IQueryable<MstWorkflowCategory> query,
            string? search,
            string? moduleCode,
            bool? isActive,
            bool? isSystemDefined)
        {
            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(x =>
                    x.CategoryCode.ToLower().Contains(keyword) ||
                    x.CategoryName.ToLower().Contains(keyword) ||
                    (x.Description != null && x.Description.ToLower().Contains(keyword)));
            }
            if (!string.IsNullOrWhiteSpace(moduleCode))
            {
                var module = moduleCode.Trim().ToLower();
                query = query.Where(x => x.ModuleCode.ToLower() == module);
            }
            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);
            if (isSystemDefined.HasValue)
                query = query.Where(x => x.IsSystemDefined == isSystemDefined.Value);
            return query;
        }

        private static IOrderedQueryable<MstWorkflowCategory> ApplySorting(
            IQueryable<MstWorkflowCategory> query,
            string? sortBy,
            string? sortDirection)
        {
            var desc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
            return (sortBy ?? "categoryName").Trim().ToLowerInvariant() switch
            {
                "categorycode" => desc ? query.OrderByDescending(x => x.CategoryCode) : query.OrderBy(x => x.CategoryCode),
                "modulecode" => desc ? query.OrderByDescending(x => x.ModuleCode) : query.OrderBy(x => x.ModuleCode),
                "issystemdefined" => desc ? query.OrderByDescending(x => x.IsSystemDefined) : query.OrderBy(x => x.IsSystemDefined),
                "isactive" => desc ? query.OrderByDescending(x => x.IsActive) : query.OrderBy(x => x.IsActive),
                "createdatetime" => desc ? query.OrderByDescending(x => x.CreateDateTime) : query.OrderBy(x => x.CreateDateTime),
                _ => desc ? query.OrderByDescending(x => x.CategoryName) : query.OrderBy(x => x.CategoryName)
            };
        }

        private async Task<WorkflowCategoryResponse> BuildResponseAsync(
            MstWorkflowCategory entity,
            CancellationToken cancellationToken)
        {
            var normalized = entity.CategoryCode.ToLower();
            var definitions = _dbContext.Set<MstWorkflowDefinition>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.WorkflowCategory.ToLower() == normalized);
            var total = await definitions.CountAsync(cancellationToken);
            var active = await definitions.CountAsync(x => x.IsActive, cancellationToken);
            var draft = await definitions.CountAsync(x => x.WorkflowStatus == "Draft", cancellationToken);
            var module = WorkflowCategoryIntegrationRegistry.FindModule(entity.ModuleCode);
            var createByName = entity.CreateBy == Guid.Empty
                ? null
                : await _dbContext.Users.Where(x => x.Id == entity.CreateBy)
                    .Select(x => x.DisplayName ?? x.UserName ?? x.Email ?? x.UserCode)
                    .FirstOrDefaultAsync(cancellationToken);
            var updateByName = entity.UpdateBy == Guid.Empty
                ? null
                : await _dbContext.Users.Where(x => x.Id == entity.UpdateBy)
                    .Select(x => x.DisplayName ?? x.UserName ?? x.Email ?? x.UserCode)
                    .FirstOrDefaultAsync(cancellationToken);

            return MapCommon(
                entity.Id,
                entity.CategoryCode,
                entity.CategoryName,
                entity.ModuleCode,
                entity.Description,
                entity.IsSystemDefined,
                entity.IsActive,
                total,
                active,
                draft,
                entity.CreateDateTime,
                entity.CreateBy,
                createByName,
                entity.UpdateDateTime,
                entity.UpdateBy,
                updateByName,
                module);
        }

        private static WorkflowCategoryResponse MapProjection(WorkflowCategoryProjection row) =>
            MapCommon(
                row.Id,
                row.CategoryCode,
                row.CategoryName,
                row.ModuleCode,
                row.Description,
                row.IsSystemDefined,
                row.IsActive,
                row.WorkflowDefinitionCount,
                row.ActiveWorkflowDefinitionCount,
                row.DraftWorkflowDefinitionCount,
                row.CreateDateTime,
                row.CreateBy,
                row.CreateByName,
                row.UpdateDateTime,
                row.UpdateBy,
                row.UpdateByName,
                WorkflowCategoryIntegrationRegistry.FindModule(row.ModuleCode));

        private static WorkflowCategoryResponse MapCommon(
            Guid id,
            string categoryCode,
            string categoryName,
            string moduleCode,
            string? description,
            bool isSystemDefined,
            bool isActive,
            int total,
            int active,
            int draft,
            DateTime createDateTime,
            Guid createBy,
            string? createByName,
            DateTime? updateDateTime,
            Guid updateBy,
            string? updateByName,
            WorkflowModuleIntegrationRegistration? module)
        {
            var canDelete = !isSystemDefined && total == 0;
            return new WorkflowCategoryResponse
            {
                Id = id,
                CategoryCode = categoryCode,
                CategoryName = categoryName,
                ModuleCode = moduleCode,
                ModuleName = module?.ModuleName ?? moduleCode,
                IsModuleIntegrated = module?.IsIntegrated == true,
                Description = description,
                IsSystemDefined = isSystemDefined,
                IsActive = isActive,
                WorkflowDefinitionCount = total,
                ActiveWorkflowDefinitionCount = active,
                InactiveWorkflowDefinitionCount = Math.Max(0, total - active),
                DraftWorkflowDefinitionCount = draft,
                CanChangeCode = !isSystemDefined && total == 0,
                CanChangeModule = !isSystemDefined && total == 0,
                CanDelete = canDelete,
                DeleteRestrictionReason = canDelete
                    ? null
                    : isSystemDefined
                        ? "Kategori bawaan sistem tidak dapat dihapus."
                        : "Kategori sudah digunakan oleh definisi workflow.",
                CreateDateTime = createDateTime,
                CreateBy = createBy == Guid.Empty ? null : createBy,
                CreateByName = createByName,
                UpdateDateTime = updateDateTime,
                UpdateBy = updateBy == Guid.Empty ? null : updateBy,
                UpdateByName = updateByName
            };
        }

        private async Task<NormalizedRequest> ValidateRequestAsync(
            Guid? excludeId,
            CreateWorkflowCategoryRequest request,
            CancellationToken cancellationToken)
        {
            var categoryCode = request.CategoryCode?.Trim() ?? string.Empty;
            var categoryName = request.CategoryName?.Trim() ?? string.Empty;
            var module = WorkflowCategoryIntegrationRegistry.FindModule(request.ModuleCode);

            if (string.IsNullOrWhiteSpace(categoryCode))
                throw BadRequest("Kode kategori wajib diisi.");
            if (string.IsNullOrWhiteSpace(categoryName))
                throw BadRequest("Nama kategori wajib diisi.");
            if (module == null)
                throw BadRequest("Modul workflow tidak terdaftar pada registry integrasi.");
            if (request.IsActive && !module.IsIntegrated)
                throw BadRequest("Kategori aktif hanya dapat menggunakan modul yang sudah terintegrasi.");

            var normalizedCode = categoryCode.ToLower();
            var duplicate = _dbContext.Set<MstWorkflowCategory>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.CategoryCode.ToLower() == normalizedCode);
            if (excludeId.HasValue)
                duplicate = duplicate.Where(x => x.Id != excludeId.Value);
            if (await duplicate.AnyAsync(cancellationToken))
                throw Conflict("Kode kategori sudah digunakan. Perbedaan huruf besar dan kecil tidak dianggap berbeda.");

            return new NormalizedRequest(
                categoryCode,
                categoryName,
                module.ModuleCode,
                string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim());
        }

        private async Task<bool> IsUsedAsync(string categoryCode, CancellationToken cancellationToken)
        {
            var normalized = categoryCode.ToLower();
            return await _dbContext.Set<MstWorkflowDefinition>()
                .AsNoTracking()
                .AnyAsync(x => !x.IsDelete && x.WorkflowCategory.ToLower() == normalized, cancellationToken);
        }

        private async Task SaveMutationAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException)
            {
                throw Conflict("Kode kategori sudah digunakan.");
            }
        }

        private static (int PageNumber, int PageSize) NormalizePaging(int pageNumber, int pageSize) =>
            (pageNumber < 1 ? 1 : pageNumber, pageSize < 1 ? 25 : Math.Min(pageSize, 100));

        private static WorkflowCategoryMutationResponse MapMutation(MstWorkflowCategory entity) => new()
        {
            Id = entity.Id,
            CategoryCode = entity.CategoryCode,
            CategoryName = entity.CategoryName,
            IsActive = entity.IsActive
        };

        private static WorkflowCategoryServiceException NotFound() =>
            new(StatusCodes.Status404NotFound, "Kategori workflow tidak ditemukan atau sudah dihapus.");

        private static WorkflowCategoryServiceException BadRequest(string message) =>
            new(StatusCodes.Status400BadRequest, message);

        private static WorkflowCategoryServiceException Conflict(string message) =>
            new(StatusCodes.Status409Conflict, message);

        private sealed record NormalizedRequest(
            string CategoryCode,
            string CategoryName,
            string ModuleCode,
            string? Description);

        private sealed class WorkflowCategoryProjection
        {
            public Guid Id { get; set; }
            public string CategoryCode { get; set; } = string.Empty;
            public string CategoryName { get; set; } = string.Empty;
            public string ModuleCode { get; set; } = string.Empty;
            public string? Description { get; set; }
            public bool IsSystemDefined { get; set; }
            public bool IsActive { get; set; }
            public int WorkflowDefinitionCount { get; set; }
            public int ActiveWorkflowDefinitionCount { get; set; }
            public int DraftWorkflowDefinitionCount { get; set; }
            public DateTime CreateDateTime { get; set; }
            public Guid CreateBy { get; set; }
            public string? CreateByName { get; set; }
            public DateTime? UpdateDateTime { get; set; }
            public Guid UpdateBy { get; set; }
            public string? UpdateByName { get; set; }
        }
    }
}

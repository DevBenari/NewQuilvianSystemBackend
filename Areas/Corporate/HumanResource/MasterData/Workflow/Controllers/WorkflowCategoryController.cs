using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/corporate/human-resource/master-data/workflow-categories")]
    [AccessController(
        moduleCode: "HUMAN_RESOURCE_MASTER_DATA",
        moduleName: "Human Resource Master Data",
        displayName: "Workflow Category",
        AreaName = "Corporate",
        ControllerName = "WorkflowCategory",
        Description = "Master kategori Workflow Engine lintas modul",
        SortOrder = 69)]
    [Tags("Corporate / Human Resource / Master Data / Workflow Category")]
    public class WorkflowCategoryController : ControllerBase
    {
        private const string LogCategory = "Corporate.HumanResource.MasterData";
        private readonly IWorkflowCategoryService _service;
        private readonly LoggerService _loggerService;

        public WorkflowCategoryController(
            IWorkflowCategoryService service,
            LoggerService loggerService)
        {
            _service = service;
            _loggerService = loggerService;
        }

        [HttpGet("filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<WorkflowCategoryFilterMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Workflow Category", Description = "Melihat metadata filter kategori workflow", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("WorkflowCategory", "Read")]
        public IActionResult GetFilterMetadata()
        {
            var result = new WorkflowCategoryFilterMetadataResponse
            {
                DefaultFilter = new WorkflowCategoryDefaultFilterResponse(),
                SortOptions =
                [
                    new() { Value = "categoryCode", Label = "Kode kategori" },
                    new() { Value = "categoryName", Label = "Nama kategori" },
                    new() { Value = "moduleCode", Label = "Modul" },
                    new() { Value = "isSystemDefined", Label = "Jenis kategori" },
                    new() { Value = "isActive", Label = "Status" },
                    new() { Value = "createDateTime", Label = "Tanggal dibuat" }
                ],
                SortDirections = ["asc", "desc"],
                PageSizeOptions = [10, 25, 50, 100],
                ModuleOptions = WorkflowCategoryIntegrationRegistry.GetAll()
                    .OrderBy(x => x.ModuleName)
                    .Select(x => new WorkflowCategoryModuleOptionResponse
                    {
                        Value = x.ModuleCode,
                        Label = x.ModuleName,
                        IsIntegrated = x.IsIntegrated
                    })
                    .ToList(),
                StatusOptions =
                [
                    new() { Value = "true", Label = "Aktif" },
                    new() { Value = "false", Label = "Nonaktif" }
                ],
                CategoryTypeOptions =
                [
                    new() { Value = "true", Label = "Kategori Sistem" },
                    new() { Value = "false", Label = "Kategori Konfigurasi" }
                ]
            };

            return Ok(ApiResponse<WorkflowCategoryFilterMetadataResponse>.Ok(
                result,
                "Metadata kategori workflow berhasil diambil."));
        }

        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<WorkflowCategorySummaryResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Workflow Category", Description = "Melihat ringkasan kategori workflow", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("WorkflowCategory", "Read")]
        public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
        {
            var result = await _service.GetSummaryAsync(cancellationToken);
            return Ok(ApiResponse<WorkflowCategorySummaryResponse>.Ok(
                result,
                "Ringkasan kategori workflow berhasil diambil."));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<WorkflowCategoryResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Workflow Category", Description = "Melihat daftar kategori workflow", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("WorkflowCategory", "Read")]
        public async Task<IActionResult> GetList(
            [FromQuery] string? search,
            [FromQuery] string? moduleCode,
            [FromQuery] bool? isActive,
            [FromQuery] bool? isSystemDefined,
            [FromQuery] string? sortBy = "categoryName",
            [FromQuery] string? sortDirection = "asc",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 25,
            CancellationToken cancellationToken = default)
        {
            var result = await _service.GetListAsync(
                search,
                moduleCode,
                isActive,
                isSystemDefined,
                sortBy,
                sortDirection,
                pageNumber,
                pageSize,
                cancellationToken);
            return Ok(ApiResponse<PagedResult<WorkflowCategoryResponse>>.Ok(
                result,
                "Daftar kategori workflow berhasil diambil."));
        }

        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<WorkflowCategoryOptionResponse>>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Workflow Category", Description = "Melihat pilihan kategori workflow", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("WorkflowCategory", "Read")]
        public async Task<IActionResult> GetOptions(
            [FromQuery] string? search,
            [FromQuery] string? moduleCode,
            [FromQuery] bool onlyActive = true,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 100,
            CancellationToken cancellationToken = default)
        {
            var result = await _service.GetOptionsAsync(
                search,
                moduleCode,
                onlyActive,
                pageNumber,
                pageSize,
                cancellationToken);
            return Ok(ApiResponse<PagedResult<WorkflowCategoryOptionResponse>>.Ok(
                result,
                "Pilihan kategori workflow berhasil diambil."));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<WorkflowCategoryDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Workflow Category", Description = "Melihat detail kategori workflow", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("WorkflowCategory", "Read")]
        public async Task<IActionResult> GetDetail(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.GetDetailAsync(id, cancellationToken);
                return Ok(ApiResponse<WorkflowCategoryDetailResponse>.Ok(
                    result,
                    "Detail kategori workflow berhasil diambil."));
            }
            catch (WorkflowCategoryServiceException exception)
            {
                return Error(exception);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<WorkflowCategoryMutationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Create", "Create Workflow Category", Description = "Membuat kategori workflow", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("WorkflowCategory", "Create")]
        public async Task<IActionResult> Create(
            [FromBody] CreateWorkflowCategoryRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.CreateAsync(
                    request,
                    WorkflowMasterDataSupport.GetCurrentUserId(User),
                    cancellationToken);
                await LogMutationAsync("Create", "Membuat kategori workflow.", result);
                return Ok(ApiResponse<WorkflowCategoryMutationResponse>.Ok(
                    result,
                    "Kategori workflow berhasil ditambahkan."));
            }
            catch (WorkflowCategoryServiceException exception)
            {
                return Error(exception);
            }
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<WorkflowCategoryMutationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Workflow Category", Description = "Mengubah kategori workflow", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("WorkflowCategory", "Update")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateWorkflowCategoryRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateAsync(
                    id,
                    request,
                    WorkflowMasterDataSupport.GetCurrentUserId(User),
                    cancellationToken);
                await LogMutationAsync("Update", "Mengubah kategori workflow.", result);
                return Ok(ApiResponse<WorkflowCategoryMutationResponse>.Ok(
                    result,
                    "Kategori workflow berhasil diperbarui."));
            }
            catch (WorkflowCategoryServiceException exception)
            {
                return Error(exception);
            }
        }

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<WorkflowCategoryMutationResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update Workflow Category Status", Description = "Mengubah status kategori workflow", AccessType = AccessTypes.Update, SortOrder = 4)]
        [AccessPermission("WorkflowCategory", "Update")]
        public async Task<IActionResult> UpdateStatus(
            Guid id,
            [FromBody] UpdateWorkflowMasterStatusRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.UpdateStatusAsync(
                    id,
                    request.IsActive,
                    WorkflowMasterDataSupport.GetCurrentUserId(User),
                    cancellationToken);
                await LogMutationAsync("UpdateStatus", "Mengubah status kategori workflow.", result);
                return Ok(ApiResponse<WorkflowCategoryMutationResponse>.Ok(
                    result,
                    "Status kategori workflow berhasil diperbarui."));
            }
            catch (WorkflowCategoryServiceException exception)
            {
                return Error(exception);
            }
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Delete", "Delete Workflow Category", Description = "Menghapus kategori workflow", AccessType = AccessTypes.Delete, SortOrder = 5)]
        [AccessPermission("WorkflowCategory", "Delete")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            try
            {
                var actor = WorkflowMasterDataSupport.GetCurrentUserId(User);
                await _service.DeleteAsync(id, actor, cancellationToken);
                await LogMutationAsync("Delete", "Menghapus kategori workflow.", new { Id = id, ActorId = actor });
                return Ok(ApiResponse<object>.Ok(null, "Kategori workflow berhasil dihapus."));
            }
            catch (WorkflowCategoryServiceException exception)
            {
                return Error(exception);
            }
        }

        private ObjectResult Error(WorkflowCategoryServiceException exception) =>
            StatusCode(
                exception.StatusCode,
                ApiResponse<object>.Fail(exception.StatusCode, exception.Message));

        private Task LogMutationAsync(string action, string message, object payload) =>
            _loggerService.InfoAsync(
                LogCategory,
                $"WorkflowCategory.{action}",
                message,
                payload);
    }
}

using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.DTOs
{
    public class WorkflowCategorySummaryResponse
    {
        public int TotalCategory { get; set; }
        public int ActiveCategory { get; set; }
        public int InactiveCategory { get; set; }
        public int SystemDefinedCategory { get; set; }
    }

    public class WorkflowCategoryResponse : WorkflowMasterAuditResponse
    {
        public Guid Id { get; set; }
        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ModuleCode { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public bool IsModuleIntegrated { get; set; }
        public string? Description { get; set; }
        public bool IsSystemDefined { get; set; }
        public bool IsActive { get; set; }
        public int WorkflowDefinitionCount { get; set; }
        public int ActiveWorkflowDefinitionCount { get; set; }
        public int InactiveWorkflowDefinitionCount { get; set; }
        public int DraftWorkflowDefinitionCount { get; set; }
        public bool CanChangeCode { get; set; }
        public bool CanChangeModule { get; set; }
        public bool CanDelete { get; set; }
        public string? DeleteRestrictionReason { get; set; }
    }

    public class WorkflowCategoryDetailResponse : WorkflowCategoryResponse
    {
        public List<WorkflowCategoryDefinitionResponse> WorkflowDefinitions { get; set; } = new();
    }

    public class WorkflowCategoryDefinitionResponse
    {
        public Guid Id { get; set; }
        public string WorkflowCode { get; set; } = string.Empty;
        public string WorkflowName { get; set; } = string.Empty;
        public string RequestType { get; set; } = string.Empty;
        public int Version { get; set; }
        public string WorkflowStatus { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class WorkflowCategoryOptionResponse
    {
        public Guid Id { get; set; }
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string ModuleCode { get; set; } = string.Empty;
        public string ModuleName { get; set; } = string.Empty;
        public bool IsModuleIntegrated { get; set; }
        public bool IsActive { get; set; }
    }

    public class WorkflowCategoryModuleOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public bool IsIntegrated { get; set; }
    }

    public class WorkflowCategoryDefaultFilterResponse
    {
        public string? Search { get; set; }
        public string? ModuleCode { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsSystemDefined { get; set; }
        public string SortBy { get; set; } = "categoryName";
        public string SortDirection { get; set; } = "asc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    public class WorkflowCategoryFilterMetadataResponse
    {
        public WorkflowCategoryDefaultFilterResponse DefaultFilter { get; set; } = new();
        public List<WorkflowMasterSortOptionResponse> SortOptions { get; set; } = new();
        public List<string> SortDirections { get; set; } = new();
        public List<int> PageSizeOptions { get; set; } = new();
        public List<WorkflowCategoryModuleOptionResponse> ModuleOptions { get; set; } = new();
        public List<WorkflowMasterLookupOptionResponse> StatusOptions { get; set; } = new();
        public List<WorkflowMasterLookupOptionResponse> CategoryTypeOptions { get; set; } = new();
        public string ResetButtonLabel { get; set; } = "Reset filter";
    }

    public class CreateWorkflowCategoryRequest
    {
        [Required, MaxLength(100)]
        public string CategoryCode { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string CategoryName { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string ModuleCode { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateWorkflowCategoryRequest : CreateWorkflowCategoryRequest
    {
    }

    public class WorkflowCategoryMutationResponse
    {
        public Guid Id { get; set; }
        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }
}

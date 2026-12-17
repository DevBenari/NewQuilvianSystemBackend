using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.DTOs;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Services
{
    public interface IWorkflowCategoryService
    {
        Task<WorkflowCategorySummaryResponse> GetSummaryAsync(CancellationToken cancellationToken);

        Task<PagedResult<WorkflowCategoryResponse>> GetListAsync(
            string? search,
            string? moduleCode,
            bool? isActive,
            bool? isSystemDefined,
            string? sortBy,
            string? sortDirection,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken);

        Task<PagedResult<WorkflowCategoryOptionResponse>> GetOptionsAsync(
            string? search,
            string? moduleCode,
            bool onlyActive,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken);

        Task<WorkflowCategoryDetailResponse> GetDetailAsync(Guid id, CancellationToken cancellationToken);

        Task<WorkflowCategoryMutationResponse> CreateAsync(
            CreateWorkflowCategoryRequest request,
            Guid actorId,
            CancellationToken cancellationToken);

        Task<WorkflowCategoryMutationResponse> UpdateAsync(
            Guid id,
            UpdateWorkflowCategoryRequest request,
            Guid actorId,
            CancellationToken cancellationToken);

        Task<WorkflowCategoryMutationResponse> UpdateStatusAsync(
            Guid id,
            bool isActive,
            Guid actorId,
            CancellationToken cancellationToken);

        Task DeleteAsync(Guid id, Guid actorId, CancellationToken cancellationToken);
    }

    public sealed class WorkflowCategoryServiceException : Exception
    {
        public WorkflowCategoryServiceException(int statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }

        public int StatusCode { get; }
    }
}

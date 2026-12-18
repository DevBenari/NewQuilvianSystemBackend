using System;
using System.Threading;
using System.Threading.Tasks;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.DTOs;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services
{
    public interface IOffboardingTemplateService
    {
        Task<PagedResult<OffboardingTemplateListResponse>> GetPagedAsync(
            string? separationType,
            bool? isActive,
            string? search,
            int pageNumber = 1,
            int pageSize = 25,
            CancellationToken cancellationToken = default);

        Task<OffboardingTemplateDetailResponse?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<OffboardingTemplateDetailResponse> CreateAsync(
            CreateOffboardingTemplateRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default);

        Task<OffboardingTemplateDetailResponse> UpdateAsync(
            Guid id,
            UpdateOffboardingTemplateRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default);

        Task<OffboardingTemplateDetailResponse> ToggleStatusAsync(
            Guid id,
            bool isActive,
            Guid actorUserId,
            CancellationToken cancellationToken = default);

        Task<OffboardingTemplateTaskResponse> AddTaskAsync(
            Guid templateId,
            OffboardingTemplateTaskRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default);

        Task<OffboardingTemplateTaskResponse> UpdateTaskAsync(
            Guid templateId,
            Guid taskId,
            OffboardingTemplateTaskRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default);

        Task DeleteTaskAsync(
            Guid templateId,
            Guid taskId,
            Guid actorUserId,
            CancellationToken cancellationToken = default);
    }
}

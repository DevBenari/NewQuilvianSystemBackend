using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Controllers;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/corporate/customer-relationship-management/master-data")]
[AccessController("CORPORATE_CRM_MASTER_DATA", "Corporate CRM Master Data", "CRM",
    AreaName = "Corporate", ControllerName = "CrmMasterData",
    Description = "Kategori pengaduan, target tingkat, dan pengaturan CRM")]
[Tags("Corporate / Customer Relationship Management / Master Data")]
public sealed class CrmMasterDataController : CrmControllerBase
{
    private readonly CrmMasterDataService _service;

    public CrmMasterDataController(CrmMasterDataService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet("complaint-categories")]
    [AccessAction("Read", "Read CRM Master Data", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("CrmMasterData", "Read")]
    [ProducesResponseType(typeof(ApiResponse<List<CrmComplaintCategoryResponse>>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetComplaintCategories([FromQuery] bool includeInactive, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetComplaintCategoriesAsync(includeInactive, cancellationToken), "Kategori pengaduan berhasil diambil.");

    [HttpPost("complaint-categories")]
    [AccessAction("Update", "Update CRM Master Data", AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission("CrmMasterData", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintCategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> CreateComplaintCategory([FromBody] UpsertCrmComplaintCategoryRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CreateComplaintCategoryAsync(request, CurrentUserId(), cancellationToken), "Kategori pengaduan berhasil ditambahkan.");

    [HttpPut("complaint-categories/{id:guid}")]
    [AccessAction("Update", "Update CRM Master Data", AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission("CrmMasterData", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintCategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> UpdateComplaintCategory(Guid id, [FromBody] UpsertCrmComplaintCategoryRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.UpdateComplaintCategoryAsync(id, request, CurrentUserId(), cancellationToken), "Kategori pengaduan berhasil diubah.");

    [HttpGet("complaint-level-targets")]
    [AccessAction("Read", "Read CRM Master Data", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("CrmMasterData", "Read")]
    [ProducesResponseType(typeof(ApiResponse<List<CrmComplaintLevelTargetResponse>>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetComplaintLevelTargets(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetComplaintLevelTargetsAsync(cancellationToken), "Target tingkat pengaduan berhasil diambil.");

    [HttpPut("complaint-level-targets/{level}")]
    [AccessAction("Update", "Update CRM Master Data", AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission("CrmMasterData", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintLevelTargetResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> UpdateComplaintLevelTarget(CrmComplaintLevel level, [FromBody] UpdateCrmComplaintLevelTargetRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.UpdateComplaintLevelTargetAsync(level, request, CurrentUserId(), cancellationToken), "Target tingkat pengaduan berhasil diubah.");

    [HttpGet("settings")]
    [AccessAction("Read", "Read CRM Master Data", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("CrmMasterData", "Read")]
    [ProducesResponseType(typeof(ApiResponse<CrmSettingResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetSetting(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetSettingAsync(cancellationToken), "Pengaturan CRM berhasil diambil.");

    [HttpPut("settings")]
    [AccessAction("Update", "Update CRM Master Data", AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission("CrmMasterData", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmSettingResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> UpdateSetting([FromBody] UpdateCrmSettingRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.UpdateSettingAsync(request, CurrentUserId(), cancellationToken), "Pengaturan CRM berhasil disimpan.");
}

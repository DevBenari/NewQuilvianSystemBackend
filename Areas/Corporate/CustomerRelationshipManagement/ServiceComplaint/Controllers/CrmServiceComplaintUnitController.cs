using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Controllers;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/corporate/customer-relationship-management/service-complaint-inbox")]
[AccessController("CORPORATE_CRM_SERVICE_COMPLAINT_UNIT", "Corporate CRM Service Complaint Unit", "CRM",
    AreaName = "Corporate", ControllerName = "CrmServiceComplaintUnit",
    Description = "Kotak masuk unit: pengaduan yang diteruskan ke departemen pengguna dan jawaban unit")]
[Tags("Corporate / Customer Relationship Management / Service Complaint Unit Inbox")]
public sealed class CrmServiceComplaintUnitController : CrmControllerBase
{
    private readonly CrmServiceComplaintUnitService _service;

    public CrmServiceComplaintUnitController(CrmServiceComplaintUnitService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet]
    [AccessAction("Read", "Read CRM Service Complaint Unit Inbox", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("CrmServiceComplaintUnit", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CrmUnitComplaintListItemResponse>>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetList([FromQuery] CrmUnitComplaintListQuery query, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.ListAsync(query, User, cancellationToken), "Kotak masuk unit berhasil diambil.");

    [HttpGet("{id:guid}")]
    [AccessAction("Read", "Read CRM Service Complaint Unit Inbox", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("CrmServiceComplaintUnit", "Read")]
    [ProducesResponseType(typeof(ApiResponse<CrmUnitComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetDetail(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetDetailAsync(id, User, cancellationToken), "Detail pengaduan berhasil diambil.");

    [HttpPost("{id:guid}/responses")]
    [AccessAction("Respond", "Respond CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission("CrmServiceComplaintUnit", "Respond")]
    [ProducesResponseType(typeof(ApiResponse<CrmUnitComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> SubmitResponse(Guid id, [FromBody] SubmitCrmUnitResponseRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _service.SubmitResponseAsync(id, request, User, CurrentUserId(), cancellationToken),
            "Jawaban unit berhasil dikirim.");
}

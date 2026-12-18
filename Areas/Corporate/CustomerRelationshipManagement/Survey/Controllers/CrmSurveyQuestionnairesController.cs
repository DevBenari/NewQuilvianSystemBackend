using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Controllers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/corporate/customer-relationship-management/survey-questionnaires")]
[AccessController("CORPORATE_CRM_SURVEY", "Corporate CRM Survey", "CRM",
    AreaName = "Corporate", ControllerName = "CrmSurvey",
    Description = "Survei kepuasan pasien: kuesioner, hasil, dan mode tablet")]
[Tags("Corporate / Customer Relationship Management / Survey Questionnaire")]
public sealed class CrmSurveyQuestionnairesController : CrmControllerBase
{
    private readonly CrmSurveyQuestionnaireService _service;

    public CrmSurveyQuestionnairesController(CrmSurveyQuestionnaireService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    [HttpGet]
    [AccessAction("ManageQuestionnaire", "Manage CRM Survey Questionnaire", AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission("CrmSurvey", "ManageQuestionnaire")]
    [ProducesResponseType(typeof(ApiResponse<List<CrmQuestionnaireListItemResponse>>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetQuestionnaires([FromQuery] CrmQuestionnaireListQuery query, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.ListAsync(query, cancellationToken), "Daftar kuesioner berhasil diambil.");

    [HttpGet("{id:guid}")]
    [AccessAction("ManageQuestionnaire", "Manage CRM Survey Questionnaire", AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission("CrmSurvey", "ManageQuestionnaire")]
    [ProducesResponseType(typeof(ApiResponse<CrmQuestionnaireDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetQuestionnaire(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetAsync(id, cancellationToken), "Detail kuesioner berhasil diambil.");

    [HttpPost]
    [AccessAction("ManageQuestionnaire", "Manage CRM Survey Questionnaire", AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission("CrmSurvey", "ManageQuestionnaire")]
    [ProducesResponseType(typeof(ApiResponse<CrmQuestionnaireDetailResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> CreateQuestionnaire([FromBody] CreateCrmQuestionnaireRequest request, CancellationToken cancellationToken) =>
        ExecuteCreatedAsync(() => _service.CreateAsync(request, CurrentUserId(), cancellationToken), "Draf kuesioner berhasil dibuat.");

    [HttpPut("{id:guid}")]
    [AccessAction("ManageQuestionnaire", "Manage CRM Survey Questionnaire", AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission("CrmSurvey", "ManageQuestionnaire")]
    [ProducesResponseType(typeof(ApiResponse<CrmQuestionnaireDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> UpdateQuestionnaire(Guid id, [FromBody] UpdateCrmQuestionnaireRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.UpdateAsync(id, request, CurrentUserId(), cancellationToken), "Draf kuesioner berhasil diubah.");

    [HttpPost("{id:guid}/activate")]
    [AccessAction("ManageQuestionnaire", "Manage CRM Survey Questionnaire", AccessType = AccessTypes.Update, SortOrder = 2)]
    [AccessPermission("CrmSurvey", "ManageQuestionnaire")]
    [ProducesResponseType(typeof(ApiResponse<CrmQuestionnaireDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> ActivateQuestionnaire(Guid id, [FromBody] RowVersionRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.ActivateAsync(id, request.ExpectedRowVersion, CurrentUserId(), cancellationToken), "Kuesioner berhasil diaktifkan.");
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Controllers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.DTOs;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/corporate/customer-relationship-management/service-complaints")]
[AccessController("CORPORATE_CRM_SERVICE_COMPLAINT", "Corporate CRM Service Complaint", "CRM",
    AreaName = "Corporate", ControllerName = "CrmServiceComplaint",
    Description = "Pengaduan layanan: catat, daftar, detail, dan alur koordinasi dengan unit")]
[Tags("Corporate / Customer Relationship Management / Service Complaint")]
public sealed class CrmServiceComplaintsController : CrmControllerBase
{
    private readonly CrmServiceComplaintService _service;
    private readonly CrmServiceComplaintQueryService _queryService;

    public CrmServiceComplaintsController(CrmServiceComplaintService service, CrmServiceComplaintQueryService queryService)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _queryService = queryService ?? throw new ArgumentNullException(nameof(queryService));
    }

    [HttpGet("filters/metadata")]
    [AccessAction("Read", "Read CRM Service Complaint", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("CrmServiceComplaint", "Read")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintFilterMetadataResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetFilterMetadata(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _queryService.GetFilterMetadataAsync(cancellationToken), "Pilihan filter pengaduan berhasil diambil.");

    [HttpGet("summary")]
    [AccessAction("Read", "Read CRM Service Complaint", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("CrmServiceComplaint", "Read")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public Task<IActionResult> GetSummary([FromQuery] CrmComplaintListQuery query, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _queryService.GetSummaryAsync(query, cancellationToken), "Ringkasan pengaduan berhasil diambil.");

    [HttpGet]
    [AccessAction("Read", "Read CRM Service Complaint", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("CrmServiceComplaint", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CrmComplaintListItemResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public Task<IActionResult> GetList([FromQuery] CrmComplaintListQuery query, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _queryService.ListAsync(query, cancellationToken), "Daftar pengaduan berhasil diambil.");

    [HttpGet("suspected-incidents")]
    [AccessAction("ReceiveSuspectedIncident", "Receive CRM Suspected Patient Safety Incident", AccessType = AccessTypes.Read, SortOrder = 6)]
    [AccessPermission("CrmServiceComplaint", "ReceiveSuspectedIncident")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CrmIncidentListItemResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public Task<IActionResult> GetSuspectedIncidents([FromQuery] CrmComplaintListQuery query, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _queryService.ListSuspectedIncidentsAsync(query, cancellationToken), "Daftar pengaduan Diduga IKP berhasil diambil.");

    [HttpGet("escalations")]
    [AccessAction("ReceiveEscalation", "Receive CRM Service Complaint Escalation", AccessType = AccessTypes.Read, SortOrder = 7)]
    [AccessPermission("CrmServiceComplaint", "ReceiveEscalation")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CrmIncidentListItemResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public Task<IActionResult> GetEscalations([FromQuery] CrmComplaintListQuery query, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _queryService.ListEscalationsAsync(query, cancellationToken), "Daftar eskalasi pengaduan berhasil diambil.");

    [HttpGet("supervision")]
    [AccessAction("Supervise", "Supervise CRM Service Complaint", AccessType = AccessTypes.Read, SortOrder = 8)]
    [AccessPermission("CrmServiceComplaint", "Supervise")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CrmComplaintListItemResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public Task<IActionResult> GetSupervision([FromQuery] CrmComplaintListQuery query, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _queryService.ListSupervisionAsync(query, cancellationToken), "Daftar pengawasan pengaduan berhasil diambil.");

    [HttpGet("form-options")]
    [AccessAction("Read", "Read CRM Service Complaint", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("CrmServiceComplaint", "Read")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintFormOptionsResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetFormOptions(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _queryService.GetFormOptionsAsync(cancellationToken), "Pilihan formulir pengaduan berhasil diambil.");

    [HttpGet("patient-lookup")]
    [AccessAction("Create", "Create CRM Service Complaint", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("CrmServiceComplaint", "Create")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CrmPatientSummaryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public Task<IActionResult> LookupPatients([FromQuery] CrmPatientSearchQuery query, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _queryService.LookupPatientsAsync(query, cancellationToken), "Pencarian pasien berhasil.");

    [HttpGet("{id:guid}")]
    [AccessAction("Read", "Read CRM Service Complaint", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("CrmServiceComplaint", "Read")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetDetail(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _queryService.GetDetailAsync(id, cancellationToken), "Detail pengaduan berhasil diambil.");

    [HttpPost]
    [AccessAction("Create", "Create CRM Service Complaint", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("CrmServiceComplaint", "Create")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> Create([FromBody] CreateCrmComplaintRequest request, CancellationToken cancellationToken) =>
        ExecuteCreatedAsync(() => _service.CreateAsync(request, CurrentUserId(), cancellationToken), "Pengaduan berhasil dicatat.");

    [HttpPut("{id:guid}/content")]
    [AccessAction("Update", "Update CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("CrmServiceComplaint", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> CorrectContent(Guid id, [FromBody] CorrectCrmComplaintContentRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CorrectContentAsync(id, request, CurrentUserId(), cancellationToken), "Isi pengaduan berhasil dikoreksi.");

    [HttpPost("{id:guid}/level")]
    [AccessAction("Update", "Update CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("CrmServiceComplaint", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> ChangeLevel(Guid id, [FromBody] ChangeCrmComplaintLevelRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.ChangeLevelAsync(id, request, CurrentUserId(), cancellationToken), "Tingkat pengaduan berhasil diubah.");

    [HttpPost("{id:guid}/forward")]
    [AccessAction("Update", "Update CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("CrmServiceComplaint", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> Forward(Guid id, [FromBody] ForwardCrmComplaintRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.ForwardAsync(id, request, CurrentUserId(), cancellationToken), "Pengaduan berhasil diteruskan.");

    [HttpPost("{id:guid}/reassign")]
    [AccessAction("Update", "Update CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("CrmServiceComplaint", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> Reassign(Guid id, [FromBody] ReassignCrmComplaintRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.ReassignAsync(id, request, CurrentUserId(), cancellationToken), "Unit penanggung jawab berhasil dialihkan.");

    [HttpPost("{id:guid}/responses/{responseId:guid}/accept")]
    [AccessAction("Update", "Update CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("CrmServiceComplaint", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> AcceptResponse(Guid id, Guid responseId, [FromBody] RowVersionRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _service.AcceptResponseAsync(id, responseId, request?.ExpectedRowVersion ?? Guid.Empty, CurrentUserId(), cancellationToken),
            "Jawaban unit berhasil diterima.");

    [HttpPost("{id:guid}/responses/{responseId:guid}/return")]
    [AccessAction("Update", "Update CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("CrmServiceComplaint", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> ReturnResponse(
        Guid id,
        Guid responseId,
        [FromBody] ReturnCrmComplaintResponseRequest request,
        CancellationToken cancellationToken) =>
        ExecuteAsync(
            () => _service.ReturnResponseAsync(id, responseId, request, CurrentUserId(), cancellationToken),
            "Jawaban unit berhasil dikembalikan.");

    [HttpPost("{id:guid}/initial-response")]
    [AccessAction("Update", "Update CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("CrmServiceComplaint", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> RecordInitialResponse(Guid id, [FromBody] RecordCrmInitialResponseRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.RecordInitialResponseAsync(id, request, CurrentUserId(), cancellationToken), "Tanggapan awal berhasil dicatat.");

    [HttpPost("{id:guid}/suspected-incident")]
    [AccessAction("FlagSuspectedIncident", "Flag CRM Suspected Patient Safety Incident", AccessType = AccessTypes.Update, SortOrder = 5)]
    [AccessPermission("CrmServiceComplaint", "FlagSuspectedIncident")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> SetSuspectedIncident(Guid id, [FromBody] SetCrmSuspectedIncidentRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.SetSuspectedIncidentAsync(id, request, CurrentUserId(), cancellationToken), "Tanda Diduga IKP berhasil diperbarui.");

    [HttpPost("{id:guid}/incident-reference")]
    [AccessAction("Update", "Update CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("CrmServiceComplaint", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> RecordIncidentReference(Guid id, [FromBody] RecordCrmIncidentReferenceRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.RecordIncidentReferenceAsync(id, request, CurrentUserId(), cancellationToken), "Nomor laporan IKP berhasil dicatat.");

    [HttpPost("{id:guid}/result-conveyed")]
    [AccessAction("Update", "Update CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("CrmServiceComplaint", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> RecordResultConveyed(Guid id, [FromBody] RecordCrmResultConveyedRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.RecordResultConveyedAsync(id, request, CurrentUserId(), cancellationToken), "Penyampaian hasil berhasil dicatat.");

    [HttpPost("{id:guid}/close")]
    [AccessAction("Close", "Close CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission("CrmServiceComplaint", "Close")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> Close(Guid id, [FromBody] CloseCrmComplaintRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CloseAsync(id, request, CurrentUserId(), cancellationToken), "Pengaduan berhasil ditutup.");

    [HttpPost("{id:guid}/close-as-duplicate")]
    [AccessAction("Close", "Close CRM Service Complaint", AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission("CrmServiceComplaint", "Close")]
    [ProducesResponseType(typeof(ApiResponse<CrmComplaintDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> CloseAsDuplicate(Guid id, [FromBody] CloseCrmComplaintAsDuplicateRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CloseAsDuplicateAsync(id, request, CurrentUserId(), cancellationToken), "Pengaduan berhasil ditutup sebagai duplikat.");
}

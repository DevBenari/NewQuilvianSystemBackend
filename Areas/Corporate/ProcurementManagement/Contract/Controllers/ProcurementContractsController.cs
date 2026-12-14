using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Contract.Controllers;

/// <summary>
/// SPK/Kontrak (PBJ-KP-API 1.0 §Procurement Contract) — bagian baca dan draf (BE-PBJ-KP-004): metadata saringan, ringkasan,
/// daftar (saringan jenis, paket, tahun), paket siap kontrak, buat draf, detail, ubah draf, riwayat; persetujuan (BE-PBJ-KP-006):
/// ajukan, tarik, linimasa persetujuan, sinkron ulang <c>Wfl</c>; monitoring (BE-PBJ-KP-007): tahap, perubahan jadwal, kendala,
/// termin lintas kontrak, geser jadwal, progres jasa, catat dan selesaikan kendala; tampilan baca PO/GR (BE-PBJ-KP-008,
/// <c>purchasing-references</c>); selesaikan dan putuskan beserta linimasa per proses (BE-PBJ-KP-011).
/// </summary>
/// <remarks>
/// Transaksi ber-lifecycle, bukan master data: tidak ada <c>GET /options</c>, <c>PATCH /{id}/status</c>, atau
/// <c>DELETE /{id}</c>. Kontrak di luar cakupan unit pengguna dijawab 404. Controller hanya meneruskan ke
/// <see cref="ProcurementContractService"/>, <see cref="ProcurementContractApprovalService"/>,
/// <see cref="ProcurementContractMonitoringService"/>, <see cref="ProcurementInspectionService"/>, dan
/// <see cref="ProcurementApprovalTimelineService"/> (QBE-SVC-001).
/// </remarks>
[ApiController]
[Authorize]
[Route("api/v1/corporate/procurement-management/procurement-contracts")]
[AccessController(ProcurementPermissions.ContractModuleCode, ProcurementPermissions.ContractModuleName, "Procurement Contract",
    AreaName = ProcurementPermissions.AreaName, ControllerName = ProcurementPermissions.ContractResource,
    Description = "SPK dan kontrak dari paket yang sudah dipesan", SortOrder = 1)]
[Tags("Corporate / Procurement Management / Contract / Procurement Contract")]
public sealed class ProcurementContractsController : ControllerBase
{
    private const string Resource = ProcurementPermissions.ContractResource;
    private const string SubmitDescription = "Mengajukan, menarik, dan menyinkronkan persetujuan SPK/kontrak";
    private const string MonitorDescription = "Menggeser jadwal tahap, mencatat progres jasa, dan mencatat kendala kontrak berjalan";
    private const string CompleteDescription = "Menyelesaikan kontrak yang seluruh barang/pekerjaannya sudah diserahterimakan";
    private const string TerminateDescription = "Mengajukan pemutusan kontrak berjalan";
    private readonly ProcurementContractService _service;
    private readonly ProcurementContractApprovalService _approvalService;
    private readonly ProcurementContractMonitoringService _monitoringService;
    private readonly ProcurementInspectionService _inspectionService;
    private readonly ProcurementApprovalTimelineService _approvalTimeline;

    public ProcurementContractsController(
        ProcurementContractService service,
        ProcurementContractApprovalService approvalService,
        ProcurementContractMonitoringService monitoringService,
        ProcurementInspectionService inspectionService,
        ProcurementApprovalTimelineService approvalTimeline)
    {
        _service = service;
        _approvalService = approvalService;
        _monitoringService = monitoringService;
        _inspectionService = inspectionService;
        _approvalTimeline = approvalTimeline;
    }

    [HttpGet("filters/metadata")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractFilterMetadataResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetFilterMetadata(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetFilterMetadataAsync(cancellationToken), "Metadata filter kontrak berhasil diambil.");

    [HttpGet("summary")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractSummaryResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetSummary(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetSummaryAsync(User, cancellationToken), "Ringkasan kontrak berhasil diambil.");

    /// <summary>Daftar kontrak untuk menu SPK, Kontrak, Arsip, Penyelesaian, dan Monitoring Pesanan; nilai null tanpa izin harga.</summary>
    [HttpGet]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ContractListItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Get([FromQuery] ContractQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetPagedAsync(User, request, cancellationToken), "Daftar kontrak berhasil diambil.");

    /// <summary>Paket <c>ORDERED</c> tanpa kontrak hidup dalam cakupan unit, beserta jenis dokumen hasil aturan; tanpa harga.</summary>
    [HttpGet("orderable-packages")]
    [AccessAction(ProcurementPermissions.CreateAction, "Create Procurement Contract", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.CreateAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<OrderablePackageItem>>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetOrderablePackages([FromQuery] OrderablePackageQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetOrderablePackagesAsync(User, request, cancellationToken), "Paket siap kontrak berhasil diambil.");

    /// <summary>
    /// Tampilan baca Purchase Order (<c>kind=PO</c>, menu 7) dan Serah Terima Barang (<c>kind=GR</c>, menu 9): nomor PO paket
    /// berkontrak dan nomor GR pemeriksaan berlaku (PBJ-DEC-125). Tautan ke Finance diputuskan frontend.
    /// </summary>
    [HttpGet("purchasing-references")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PurchasingReferenceItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> GetPurchasingReferences([FromQuery] PurchasingReferenceQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _inspectionService.GetPurchasingReferencesAsync(User, request, cancellationToken), "Daftar referensi PO/GR berhasil diambil.");

    [HttpGet("{id:guid}")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetByIdAsync(User, id, cancellationToken), "Detail kontrak berhasil diambil.");

    [HttpGet("{id:guid}/history")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<List<DocumentHistoryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetHistory(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetHistoryAsync(User, id, cancellationToken), "Riwayat kontrak berhasil diambil.");

    /// <summary>Buat SPK/kontrak draf dari paket <c>ORDERED</c>; barang, nilai, vendor, dan unit disalin dari paket.</summary>
    [HttpPost]
    [AccessAction(ProcurementPermissions.CreateAction, "Create Procurement Contract", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission(Resource, ProcurementPermissions.CreateAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Create([FromBody] CreateContractRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.CreateAsync(User, request, cancellationToken), "Draf kontrak berhasil dibuat.", StatusCodes.Status201Created);

    /// <summary>Ubah draf <c>DRAFT</c>/<c>RETURNED</c>: data minimum, tahap, termin.</summary>
    [HttpPut("{id:guid}")]
    [AccessAction(ProcurementPermissions.UpdateAction, "Update Procurement Contract", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission(Resource, ProcurementPermissions.UpdateAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(Guid id, [FromBody] UpdateContractRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.UpdateAsync(User, id, request, cancellationToken), "Draf kontrak berhasil disimpan.");

    /// <summary>
    /// Ajukan kontrak <c>DRAFT</c>/<c>RETURNED</c> ke <c>Wfl</c> <c>PBJ-KTR</c>; nomor <c>KTR-…</c>/<c>SPK-…</c> diberikan pada pengajuan
    /// pertama. Definisi tidak aktif → 409 <c>PBJ-VAL-091</c>, kontrak tetap draf.
    /// </summary>
    [HttpPost("{id:guid}/submit")]
    [AccessAction(ProcurementPermissions.SubmitAction, "Submit Procurement Contract", Description = SubmitDescription, AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission(Resource, ProcurementPermissions.SubmitAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Submit(
        Guid id,
        [FromBody] SubmitContractRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken) =>
        ExecuteAsync(() => _approvalService.SubmitAsync(User, id, request, idempotencyKey, cancellationToken), "Kontrak berhasil diajukan.");

    /// <summary>Tarik pengajuan yang belum diputus; hanya pengaju. Kontrak kembali draf.</summary>
    [HttpPost("{id:guid}/withdraw")]
    [AccessAction(ProcurementPermissions.SubmitAction, "Submit Procurement Contract", Description = SubmitDescription, AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission(Resource, ProcurementPermissions.SubmitAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> Withdraw(Guid id, [FromBody] WithdrawContractRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _approvalService.WithdrawAsync(User, id, request, cancellationToken), "Pengajuan kontrak berhasil ditarik.");

    /// <summary>
    /// Langkah dan keputusan persetujuan <c>Wfl</c>; <c>data</c> kosong bila proses itu belum pernah diajukan. <c>process</c>:
    /// <c>CONTRACT</c> (bawaan, <c>PBJ-KTR</c>), <c>COMPLETION</c> (pengecualian penyelesaian <c>PBJ-KTR-SELESAI</c>), atau
    /// <c>TERMINATION</c> (pemutusan <c>PBJ-KTR-PUTUS</c>); nilai lain → 400.
    /// </summary>
    [HttpGet("{id:guid}/approval")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<ProcurementApprovalTimelineResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public Task<IActionResult> GetApproval(Guid id, [FromQuery] string? process, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _approvalTimeline.GetAsync(
                User, ProcurementContractApprovalService.ApprovalDocumentTypeOf(process), id, cancellationToken),
            "Persetujuan kontrak berhasil diambil.");

    /// <summary>
    /// Selesaikan kontrak <c>ACTIVE</c> yang seluruh barang/tahapnya sudah ber-BAST (422 <c>PBJ-VAL-176</c> bila belum); alasan wajib
    /// (422 <c>PBJ-VAL-177</c>); addendum berjalan → 409 <c>PBJ-VAL-168</c>. Tanpa NCR kritis terbuka → langsung <c>COMPLETED</c>;
    /// dengan NCR kritis terbuka → <c>COMPLETION_PENDING_APPROVAL</c> lewat <c>PBJ-KTR-SELESAI</c> (409 <c>PBJ-VAL-091</c> bila belum
    /// dikonfigurasi). Status akhir tidak dapat dibuka ulang.
    /// </summary>
    [HttpPost("{id:guid}/complete")]
    [AccessAction(ProcurementPermissions.CompleteAction, "Complete Procurement Contract", Description = CompleteDescription, AccessType = AccessTypes.Update, SortOrder = 6)]
    [AccessPermission(Resource, ProcurementPermissions.CompleteAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Complete(Guid id, [FromBody] CompleteContractRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _approvalService.CompleteAsync(User, id, request, cancellationToken), "Penyelesaian kontrak berhasil diproses.");

    /// <summary>
    /// Ajukan pemutusan kontrak <c>ACTIVE</c> ke <c>PBJ-KTR-PUTUS</c>; alasan wajib (422 <c>PBJ-VAL-177</c>); addendum berjalan → 409
    /// <c>PBJ-VAL-168</c>. Disetujui → <c>TERMINATED</c>, komitmen = nilai ber-BAST, termin belum terpenuhi tidak berlaku; ditolak,
    /// dikembalikan, atau ditarik → kembali <c>ACTIVE</c>.
    /// </summary>
    [HttpPost("{id:guid}/terminate")]
    [AccessAction(ProcurementPermissions.TerminateAction, "Terminate Procurement Contract", Description = TerminateDescription, AccessType = AccessTypes.Update, SortOrder = 7)]
    [AccessPermission(Resource, ProcurementPermissions.TerminateAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Terminate(Guid id, [FromBody] TerminateContractRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _approvalService.TerminateAsync(User, id, request, cancellationToken), "Pemutusan kontrak berhasil diajukan.");

    /// <summary>Sinkron ulang hasil <c>Wfl</c> persetujuan kontrak yang belum diterapkan.</summary>
    [HttpPost("{id:guid}/workflow/synchronize")]
    [AccessAction(ProcurementPermissions.SubmitAction, "Submit Procurement Contract", Description = SubmitDescription, AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission(Resource, ProcurementPermissions.SubmitAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> SynchronizeWorkflow(Guid id, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _approvalService.SynchronizeWorkflowAsync(User, id, cancellationToken), "Status persetujuan kontrak berhasil disinkronkan.");

    // ------------------------------------------------------------------ monitoring (BE-PBJ-KP-007)

    /// <summary>
    /// Jadwal Kirim, Progres Jasa (<c>inspectionType=SERVICE</c>), dan Keterlambatan (<c>lateOnly=true</c>) lintas kontrak berjalan;
    /// status serah terima, hari terlambat, dan tanda jatuh tempo ≤ 3 hari dihitung. Periode = rentang tanggal janji.
    /// </summary>
    [HttpGet("stages")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ContractStageItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> GetStages([FromQuery] ContractStageQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _monitoringService.GetStagesAsync(User, request, cancellationToken), "Daftar tahap kontrak berhasil diambil.");

    /// <summary>Perubahan Jadwal lintas kontrak berjalan: jejak tanggal janji lama/baru, sumber, dan alasan.</summary>
    [HttpGet("schedule-changes")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ScheduleChangeItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> GetScheduleChanges([FromQuery] ScheduleChangeQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _monitoringService.GetScheduleChangesAsync(User, request, cancellationToken), "Daftar perubahan jadwal berhasil diambil.");

    /// <summary>Kendala lintas kontrak berjalan; periode = tanggal kendala.</summary>
    [HttpGet("issues")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ContractIssueItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> GetIssues([FromQuery] ContractIssueQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _monitoringService.GetIssuesAsync(User, request, cancellationToken), "Daftar kendala berhasil diambil.");

    /// <summary>Termin Pembayaran lintas kontrak berjalan; status bayar "Belum tersedia" sampai Finance siap (PBJ-DEC-118).</summary>
    [HttpGet("terms")]
    [AccessAction(ProcurementPermissions.ReadAction, "Read Procurement Contract", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission(Resource, ProcurementPermissions.ReadAction)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ContractTermItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> GetTerms([FromQuery] ContractTermQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _monitoringService.GetTermsAsync(User, request, cancellationToken), "Daftar termin berhasil diambil.");

    /// <summary>
    /// Geser tanggal janji tahap kontrak <c>ACTIVE</c> di dalam masa kontrak, beralasan; jejak <c>MANUAL</c>. Melewati akhir kontrak →
    /// 422 <c>PBJ-VAL-167</c>; alasan kosong → 422 <c>PBJ-VAL-177</c>.
    /// </summary>
    [HttpPost("{id:guid}/stages/{stageId:guid}/reschedule")]
    [AccessAction(ProcurementPermissions.MonitorAction, "Monitor Procurement Contract", Description = MonitorDescription, AccessType = AccessTypes.Update, SortOrder = 5)]
    [AccessPermission(Resource, ProcurementPermissions.MonitorAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> RescheduleStage(Guid id, Guid stageId, [FromBody] RescheduleStageRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _monitoringService.RescheduleStageAsync(User, id, stageId, request, cancellationToken), "Jadwal tahap berhasil digeser.");

    /// <summary>Catat persen progres tahap jasa kontrak <c>ACTIVE</c> (PBJ-DEC-136).</summary>
    [HttpPut("{id:guid}/stages/{stageId:guid}/progress")]
    [AccessAction(ProcurementPermissions.MonitorAction, "Monitor Procurement Contract", Description = MonitorDescription, AccessType = AccessTypes.Update, SortOrder = 5)]
    [AccessPermission(Resource, ProcurementPermissions.MonitorAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> UpdateStageProgress(Guid id, Guid stageId, [FromBody] UpdateStageProgressRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _monitoringService.UpdateStageProgressAsync(User, id, stageId, request, cancellationToken), "Progres tahap berhasil dicatat.");

    /// <summary>Catat kendala pada kontrak <c>ACTIVE</c>; status kontrak tidak berubah (PBJ-DEC-136).</summary>
    [HttpPost("{id:guid}/issues")]
    [AccessAction(ProcurementPermissions.MonitorAction, "Monitor Procurement Contract", Description = MonitorDescription, AccessType = AccessTypes.Update, SortOrder = 5)]
    [AccessPermission(Resource, ProcurementPermissions.MonitorAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractIssueItem>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> CreateIssue(Guid id, [FromBody] CreateIssueRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _monitoringService.CreateIssueAsync(User, id, request, cancellationToken), "Kendala berhasil dicatat.", StatusCodes.Status201Created);

    /// <summary>Ubah atau selesaikan (<c>resolve=true</c>, tindak lanjut wajib) kendala yang masih Terbuka.</summary>
    [HttpPut("{id:guid}/issues/{issueId:guid}")]
    [AccessAction(ProcurementPermissions.MonitorAction, "Monitor Procurement Contract", Description = MonitorDescription, AccessType = AccessTypes.Update, SortOrder = 5)]
    [AccessPermission(Resource, ProcurementPermissions.MonitorAction)]
    [ProducesResponseType(typeof(ApiResponse<ContractIssueItem>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public Task<IActionResult> UpdateIssue(Guid id, Guid issueId, [FromBody] UpdateIssueRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _monitoringService.UpdateIssueAsync(User, id, issueId, request, cancellationToken), "Kendala berhasil disimpan.");

    private async Task<IActionResult> ExecuteAsync<T>(Func<Task<T>> command, string message, int successStatus = StatusCodes.Status200OK)
    {
        try
        {
            var result = ApiResponse<T>.Ok(await command(), message);
            return successStatus == StatusCodes.Status200OK ? Ok(result) : StatusCode(successStatus, result);
        }
        catch (KeyNotFoundException exception) { return NotFound(ApiResponse<object>.Fail(404, exception.Message)); }
        catch (ProcurementContractBadRequestException exception) { return BadRequest(ApiResponse<object>.Fail(400, exception.Message)); }
        catch (ProcurementContractForbiddenException exception) { return StatusCode(StatusCodes.Status403Forbidden, ForbiddenBody(exception)); }
        catch (ProcurementPeriodFilterException exception) { return UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message, new { code = exception.Code })); }
        catch (ProcurementContractValidationException exception) { return UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message, new { code = exception.Code })); }
        catch (ProcurementContractConflictException exception) { return Conflict(ApiResponse<object>.Fail(409, exception.Message, new { code = exception.Code })); }
    }

    /// <summary>403 membawa <c>errors.code</c> bila aturannya punya kode (mis. <c>PBJ-VAL-171</c>); 403 izin harga tanpa kode.</summary>
    private static ApiResponse<object> ForbiddenBody(ProcurementContractForbiddenException exception) =>
        exception.Code == null
            ? ApiResponse<object>.Fail(403, exception.Message)
            : ApiResponse<object>.Fail(403, exception.Message, new { code = exception.Code });
}

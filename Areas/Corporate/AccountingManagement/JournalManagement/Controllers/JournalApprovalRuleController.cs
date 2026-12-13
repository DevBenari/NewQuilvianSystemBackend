using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/corporate/accounting/master-data/journal-approval-rules")]
    [AccessController(
        moduleCode: "ACCOUNTING_MASTER_DATA",
        moduleName: "Accounting Master Data",
        displayName: "Approval Rule",
        AreaName = "Corporate",
        ControllerName = "JournalApprovalRule",
        Description = "Corporate accounting master data approval rule for journals, budgets, and period closing",
        SortOrder = 6)]
    [Tags("Corporate / Accounting / Master Data / Journal Approval Rule")]
    public class JournalApprovalRuleController : ControllerBase
    {
        private const string LogCategory = "Corporate.Accounting.MasterData";

        private readonly AccJournalApprovalRuleService _service;
        private readonly LoggerService _loggerService;

        public JournalApprovalRuleController(
            AccJournalApprovalRuleService service,
            LoggerService loggerService)
        {
            _service = service;
            _loggerService = loggerService;
        }

        [HttpGet("filters/metadata")]
        [AccessAction("Read", "Read Journal Approval Rule", Description = "Melihat metadata saringan dan form aturan persetujuan jurnal", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("JournalApprovalRule", "Read")]
        [ProducesResponseType(typeof(ApiResponse<JournalApprovalRuleFilterMetadataResponse>), StatusCodes.Status200OK)]
        public IActionResult GetFilterMetadata()
            => ToActionResult(_service.GetFilterMetadata());

        [HttpGet("summary")]
        [AccessAction("Read", "Read Journal Approval Rule", Description = "Melihat ringkasan aturan persetujuan jurnal", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("JournalApprovalRule", "Read")]
        [ProducesResponseType(typeof(ApiResponse<JournalApprovalRuleSummaryResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetSummary([FromQuery] JournalApprovalRuleLegalEntityQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetSummaryAsync(query.LegalEntityId, ct));

        [HttpGet]
        [AccessAction("Read", "Read Journal Approval Rule", Description = "Melihat daftar aturan persetujuan jurnal", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("JournalApprovalRule", "Read")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<JournalApprovalRuleResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPaged([FromQuery] JournalApprovalRuleQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetPagedAsync(query, ct));

        [HttpGet("options")]
        [AccessAction("Read", "Read Journal Approval Rule", Description = "Melihat pilihan aturan persetujuan jurnal", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("JournalApprovalRule", "Read")]
        [ProducesResponseType(typeof(ApiResponse<List<JournalApprovalRuleOptionResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetOptions([FromQuery] JournalApprovalRuleOptionQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetOptionsAsync(query, ct));

        [HttpGet("{id:guid}")]
        [AccessAction("Read", "Read Journal Approval Rule", Description = "Melihat rincian aturan persetujuan jurnal", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("JournalApprovalRule", "Read")]
        [ProducesResponseType(typeof(ApiResponse<JournalApprovalRuleResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
            => ToActionResult(await _service.GetByIdAsync(id, ct));

        [HttpPost]
        [AccessAction("Create", "Create Journal Approval Rule", Description = "Menambah ambang persetujuan jurnal", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("JournalApprovalRule", "Create")]
        [ProducesResponseType(typeof(ApiResponse<JournalApprovalRuleResponse>), StatusCodes.Status201Created)]
        public async Task<IActionResult> Create([FromBody] CreateJournalApprovalRuleRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.CreateAsync(request, actor, ct);

            await CatatAsync("JournalApprovalRule.Create", hasil.Success, hasil.StatusCode, hasil.Message, hasil.Data?.Id);

            return ToActionResult(hasil);
        }

        [HttpPut("{id:guid}")]
        [AccessAction("Update", "Update Journal Approval Rule", Description = "Mengubah ambang persetujuan jurnal", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("JournalApprovalRule", "Update")]
        [ProducesResponseType(typeof(ApiResponse<JournalApprovalRuleResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateJournalApprovalRuleRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var (hasil, berubah) = await _service.UpdateAsync(id, request, actor, ct);

            if (!hasil.Success || berubah)
                await CatatAsync("JournalApprovalRule.Update", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil);
        }

        [HttpPatch("{id:guid}/status")]
        [AccessAction("Update", "Update Journal Approval Rule", Description = "Mengaktifkan atau menonaktifkan ambang persetujuan jurnal", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("JournalApprovalRule", "Update")]
        [ProducesResponseType(typeof(ApiResponse<JournalApprovalRuleResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateJournalApprovalRuleStatusRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var (hasil, berubah) = await _service.UpdateStatusAsync(id, request, actor, ct);

            if (!hasil.Success || berubah)
                await CatatAsync("JournalApprovalRule.UpdateStatus", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil);
        }

        [HttpDelete("{id:guid}")]
        [AccessAction("Delete", "Delete Journal Approval Rule", Description = "Menghapus ambang persetujuan jurnal", AccessType = AccessTypes.Delete, SortOrder = 4)]
        [AccessPermission("JournalApprovalRule", "Delete")]
        [ProducesResponseType(typeof(ApiResponse<JournalApprovalRuleDeleteResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.DeleteAsync(id, actor, ct);

            await CatatAsync("JournalApprovalRule.Delete", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil);
        }

        [HttpGet("process-levels")]
        [AccessAction("Read", "Read Journal Approval Rule", Description = "Melihat jumlah tingkat persetujuan anggaran dan penutupan periode", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("JournalApprovalRule", "Read")]
        [ProducesResponseType(typeof(ApiResponse<List<ApprovalProcessLevelResponse>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetProcessLevels([FromQuery] JournalApprovalRuleLegalEntityQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetProcessLevelsAsync(query.LegalEntityId, ct));

        [HttpPut("process-levels")]
        [AccessAction("Update", "Update Journal Approval Rule", Description = "Mengubah jumlah tingkat persetujuan anggaran atau penutupan periode", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("JournalApprovalRule", "Update")]
        [ProducesResponseType(typeof(ApiResponse<ApprovalProcessLevelResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> UpdateProcessLevel([FromBody] UpdateApprovalProcessLevelRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var (hasil, pesanLog) = await _service.UpdateProcessLevelAsync(request, actor, ct);

            await CatatAsync("JournalApprovalRule.UpdateProcessLevel", hasil.Success, hasil.StatusCode, pesanLog, request.LegalEntityId);

            return ToActionResult(hasil);
        }

        private IActionResult ToActionResult<T>(AccountingServiceResult<T> result)
        {
            return result.Success
                ? StatusCode(result.StatusCode, ApiResponse<T>.Ok(result.Data, result.Message))
                : StatusCode(result.StatusCode, ApiResponse<object>.Fail(result.StatusCode, result.Message));
        }

        private IActionResult IdentitasTidakValid()
            => Unauthorized(ApiResponse<object>.Fail(
                StatusCodes.Status401Unauthorized, "Identitas user login tidak valid."));

        private Task CatatAsync(string aksi, bool berhasil, int kodeStatus, string pesan, Guid? id)
        {
            var muatan = new
            {
                EntityId = id,
                StatusCode = kodeStatus
            };

            return berhasil
                ? _loggerService.InfoAsync(LogCategory, aksi, pesan, muatan)
                : _loggerService.WarningAsync(LogCategory, aksi, pesan, muatan);
        }

        private Guid GetCurrentUserId()
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("user_id");
            return Guid.TryParse(value, out var id) ? id : Guid.Empty;
        }
    }
}

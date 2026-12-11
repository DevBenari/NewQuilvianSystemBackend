using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/corporate/accounting/budgets")]
    [AccessController(
        moduleCode: "ACCOUNTING_BUDGET",
        moduleName: "Accounting Budget",
        displayName: "Budget",
        AreaName = "Corporate",
        ControllerName = "Budget",
        Description = "Corporate accounting budget management",
        SortOrder = 1)]
    [Tags("Corporate / Accounting / Budget")]
    public class BudgetController : ControllerBase
    {
        private const string LogCategory = "Corporate.Accounting.Budget";

        private readonly AccBudgetService _service;
        private readonly LoggerService _loggerService;
        private readonly AccessPermissionService _accessPermissionService;

        public BudgetController(
            AccBudgetService service,
            LoggerService loggerService,
            AccessPermissionService accessPermissionService)
        {
            _service = service;
            _loggerService = loggerService;
            _accessPermissionService = accessPermissionService;
        }

        [HttpGet]
        [AccessAction("Read", "Read Budget", Description = "Melihat daftar versi anggaran", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("Budget", "Read")]
        public async Task<IActionResult> GetPaged([FromQuery] BudgetPagedQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetPagedAsync(query, ct));

        [HttpGet("{id:guid}")]
        [AccessAction("Read", "Read Budget", Description = "Melihat rincian versi anggaran", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("Budget", "Read")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
            => ToActionResult(await _service.GetByIdAsync(id, await AmbilIzinAsync(), ct));

        [HttpPost]
        [AccessAction("Create", "Create Budget", Description = "Membuat anggaran versi 1 untuk satu tahun buku", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("Budget", "Create")]
        public async Task<IActionResult> Create([FromBody] CreateBudgetRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.CreateAsync(request, actor, await AmbilIzinAsync(), ct);

            await CatatAsync("Budget.Create", hasil.Success, hasil.StatusCode, hasil.Message, hasil.Data?.Id);

            return ToActionResult(hasil);
        }

        [HttpPut("{id:guid}")]
        [AccessAction("Update", "Update Budget", Description = "Mengubah keterangan anggaran Draft atau Ditolak", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("Budget", "Update")]
        public async Task<IActionResult> UpdateHeader(Guid id, [FromBody] UpdateBudgetHeaderRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.UpdateHeaderAsync(id, request, actor, await AmbilIzinAsync(), ct);

            await CatatAsync("Budget.Update", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil);
        }

        [HttpPut("{id:guid}/lines")]
        [AccessAction("Update", "Update Budget", Description = "Menyimpan seluruh baris anggaran Draft atau Ditolak", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("Budget", "Update")]
        public async Task<IActionResult> ReplaceLines(Guid id, [FromBody] ReplaceBudgetLinesRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var (hasil, galat) = await _service.ReplaceLinesAsync(id, request, actor, await AmbilIzinAsync(), ct);

            await CatatAsync("Budget.Lines", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil, galat);
        }

        [HttpPost("{id:guid}/lines/import")]
        [AccessAction("Update", "Update Budget", Description = "Mengunggah CSV pengganti seluruh baris anggaran", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("Budget", "Update")]
        [RequestSizeLimit(AccBudgetService.BatasUkuranBerkas + 1024 * 1024)]
        public async Task<IActionResult> ImportLines(Guid id, [FromForm] IFormFile? file, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var (hasil, galat) = await _service.ImportLinesAsync(id, file, actor, await AmbilIzinAsync(), ct);

            await CatatAsync("Budget.Lines", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil, galat);
        }

        [HttpGet("{id:guid}/lines/export")]
        [AccessAction("Read", "Read Budget", Description = "Mengunduh baris atau templat anggaran sebagai CSV", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("Budget", "Read")]
        public async Task<IActionResult> ExportLines(Guid id, CancellationToken ct)
        {
            var hasil = await _service.BuildLinesCsvAsync(id, ct);

            if (!hasil.Success) return ToActionResult(hasil);

            return File(hasil.Data!.Content, AccLedgerCsv.ContentType, hasil.Data.FileName);
        }

        [HttpPost("{id:guid}/submit")]
        [AccessAction("Update", "Update Budget", Description = "Mengajukan anggaran Draft atau Ditolak untuk disetujui", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("Budget", "Update")]
        public async Task<IActionResult> Submit(Guid id, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.SubmitAsync(id, actor, await AmbilIzinAsync(), ct);

            await CatatAsync("Budget.Submit", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil);
        }

        [HttpPost("{id:guid}/withdraw")]
        [AccessAction("Update", "Update Budget", Description = "Menarik kembali pengajuan anggaran oleh pengajunya", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("Budget", "Update")]
        public async Task<IActionResult> Withdraw(Guid id, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.WithdrawAsync(id, actor, await AmbilIzinAsync(), ct);

            await CatatAsync("Budget.Withdraw", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil);
        }

        [HttpPost("{id:guid}/approve")]
        [AccessAction("Approve", "Approve Budget", Description = "Menyetujui anggaran yang diajukan pengguna lain", AccessType = AccessTypes.Update, SortOrder = 4)]
        [AccessPermission("Budget", "Approve")]
        public Task<IActionResult> Approve(Guid id, CancellationToken ct)
            => SetujuiTingkatAsync(id, 1, ct);

        [HttpPost("{id:guid}/reject")]
        [AccessAction("Approve", "Approve Budget", Description = "Menolak anggaran yang diajukan pengguna lain beserta alasannya", AccessType = AccessTypes.Update, SortOrder = 4)]
        [AccessPermission("Budget", "Approve")]
        public Task<IActionResult> Reject(Guid id, [FromBody] RejectBudgetRequest request, CancellationToken ct)
            => TolakTingkatAsync(id, 1, request, ct);

        [HttpPost("{id:guid}/approve/level-2")]
        [AccessAction("ApproveLevel2", "Approve Budget Level 2", Description = "Menyetujui anggaran di tingkat 2", AccessType = AccessTypes.Update, SortOrder = 6)]
        [AccessPermission("Budget", "ApproveLevel2")]
        public Task<IActionResult> ApproveLevel2(Guid id, CancellationToken ct)
            => SetujuiTingkatAsync(id, 2, ct);

        [HttpPost("{id:guid}/reject/level-2")]
        [AccessAction("ApproveLevel2", "Approve Budget Level 2", Description = "Menolak anggaran di tingkat 2 beserta alasannya", AccessType = AccessTypes.Update, SortOrder = 6)]
        [AccessPermission("Budget", "ApproveLevel2")]
        public Task<IActionResult> RejectLevel2(Guid id, [FromBody] RejectBudgetRequest request, CancellationToken ct)
            => TolakTingkatAsync(id, 2, request, ct);

        [HttpPost("{id:guid}/approve/level-3")]
        [AccessAction("ApproveLevel3", "Approve Budget Level 3", Description = "Menyetujui anggaran di tingkat 3", AccessType = AccessTypes.Update, SortOrder = 7)]
        [AccessPermission("Budget", "ApproveLevel3")]
        public Task<IActionResult> ApproveLevel3(Guid id, CancellationToken ct)
            => SetujuiTingkatAsync(id, 3, ct);

        [HttpPost("{id:guid}/reject/level-3")]
        [AccessAction("ApproveLevel3", "Approve Budget Level 3", Description = "Menolak anggaran di tingkat 3 beserta alasannya", AccessType = AccessTypes.Update, SortOrder = 7)]
        [AccessPermission("Budget", "ApproveLevel3")]
        public Task<IActionResult> RejectLevel3(Guid id, [FromBody] RejectBudgetRequest request, CancellationToken ct)
            => TolakTingkatAsync(id, 3, request, ct);

        [HttpPost("{id:guid}/revise")]
        [AccessAction("Create", "Create Budget", Description = "Membuat versi revisi dari anggaran yang disetujui", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("Budget", "Create")]
        public async Task<IActionResult> Revise(Guid id, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.ReviseAsync(id, actor, await AmbilIzinAsync(), ct);

            await CatatAsync("Budget.Revise", hasil.Success, hasil.StatusCode, hasil.Message, hasil.Data?.Id ?? id);

            return ToActionResult(hasil);
        }

        [HttpDelete("{id:guid}")]
        [AccessAction("Delete", "Delete Budget", Description = "Menghapus anggaran Draft atau Ditolak", AccessType = AccessTypes.Delete, SortOrder = 5)]
        [AccessPermission("Budget", "Delete")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.DeleteAsync(id, actor, ct);

            await CatatAsync("Budget.Delete", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil);
        }

        private async Task<IActionResult> SetujuiTingkatAsync(Guid id, int tingkat, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.ApproveAsync(id, tingkat, actor, await AmbilIzinAsync(), ct);

            await CatatAsync("Budget.Approve", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil);
        }

        private async Task<IActionResult> TolakTingkatAsync(Guid id, int tingkat, RejectBudgetRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.RejectAsync(id, tingkat, request, actor, await AmbilIzinAsync(), ct);

            await CatatAsync("Budget.Reject", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil);
        }

        private async Task<BudgetActorPermissions> AmbilIzinAsync()
        {
            async Task<bool> Boleh(string aksi)
                => await _accessPermissionService.HasAccessAsync(User, "Budget", aksi);

            return new BudgetActorPermissions(
                CanCreate: await Boleh("Create"),
                CanUpdate: await Boleh("Update"),
                CanApprove: await Boleh("Approve"),
                CanDelete: await Boleh("Delete"),
                CanApproveLevel2: await Boleh("ApproveLevel2"),
                CanApproveLevel3: await Boleh("ApproveLevel3"),
                ActorUserId: GetCurrentUserId());
        }

        private IActionResult ToActionResult<T>(AccountingServiceResult<T> result)
        {
            return result.Success
                ? StatusCode(result.StatusCode, ApiResponse<T>.Ok(result.Data, result.Message))
                : StatusCode(result.StatusCode, ApiResponse<object>.Fail(result.StatusCode, result.Message));
        }

        private IActionResult ToActionResult<T>(AccountingServiceResult<T> result, List<BudgetImportErrorResponse> galat)
        {
            if (result.Success || galat.Count == 0) return ToActionResult(result);

            return StatusCode(result.StatusCode, ApiResponse<object>.Fail(result.StatusCode, result.Message, galat));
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

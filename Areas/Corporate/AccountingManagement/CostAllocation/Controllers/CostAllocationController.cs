using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/corporate/accounting/cost-allocation")]
    [AccessController(
        moduleCode: "ACCOUNTING_COST_ALLOCATION",
        moduleName: "Accounting Cost Allocation",
        displayName: "Cost Allocation",
        AreaName = "Corporate",
        ControllerName = "CostAllocation",
        Description = "Corporate accounting cost and profit center allocation",
        SortOrder = 1)]
    [Tags("Corporate / Accounting / Cost Allocation")]
    public class CostAllocationController : ControllerBase
    {
        private const string LogCategory = "Corporate.Accounting.CostAllocation";

        private readonly AccCostAllocationService _service;
        private readonly LoggerService _loggerService;

        public CostAllocationController(
            AccCostAllocationService service,
            LoggerService loggerService)
        {
            _service = service;
            _loggerService = loggerService;
        }

        [HttpGet("cost-centers")]
        [AccessAction("Read", "Read Cost Allocation", Description = "Melihat unit biaya beserta klasifikasi pusat laba dan unit penunjang", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CostAllocation", "Read")]
        public async Task<IActionResult> GetCostCenters([FromQuery] CostAllocationLegalEntityQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetCostCentersAsync(query.LegalEntityId, ct));

        [HttpPut("cost-centers/{costCenterId:guid}/classification")]
        [AccessAction("Update", "Update Cost Allocation", Description = "Menetapkan atau mengosongkan klasifikasi unit biaya", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("CostAllocation", "Update")]
        public async Task<IActionResult> SetClassification(Guid costCenterId, [FromBody] SetCostCenterClassificationRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var (hasil, berubah) = await _service.SetClassificationAsync(costCenterId, request, actor, ct);

            if (!hasil.Success || berubah)
                await CatatAsync("CostAllocation.Classification", hasil.Success, hasil.StatusCode, hasil.Message, costCenterId);

            return ToActionResult(hasil);
        }

        [HttpGet("revenue-account-mappings")]
        [AccessAction("Read", "Read Cost Allocation", Description = "Melihat peta akun pendapatan ke pusat laba", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CostAllocation", "Read")]
        public async Task<IActionResult> GetRevenueAccountMappings([FromQuery] CostAllocationLegalEntityQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetRevenueAccountMappingsAsync(query.LegalEntityId, ct));

        [HttpPut("revenue-account-mappings/{accountId:guid}")]
        [AccessAction("Update", "Update Cost Allocation", Description = "Menetapkan atau menghapus peta akun pendapatan ke pusat laba", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("CostAllocation", "Update")]
        public async Task<IActionResult> SetRevenueAccountMapping(Guid accountId, [FromBody] SetRevenueAccountMappingRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var (hasil, berubah) = await _service.SetRevenueAccountMappingAsync(accountId, request, actor, ct);

            if (!hasil.Success || berubah)
                await CatatAsync("CostAllocation.RevenueMapping", hasil.Success, hasil.StatusCode, hasil.Message, accountId);

            return ToActionResult(hasil);
        }

        [HttpGet("rules")]
        [AccessAction("Read", "Read Cost Allocation", Description = "Melihat daftar aturan alokasi biaya", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CostAllocation", "Read")]
        public async Task<IActionResult> GetRules([FromQuery] CostAllocationLegalEntityQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetRulesAsync(query.LegalEntityId, ct));

        [HttpGet("rules/{id:guid}")]
        [AccessAction("Read", "Read Cost Allocation", Description = "Melihat rincian aturan alokasi biaya", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CostAllocation", "Read")]
        public async Task<IActionResult> GetRule(Guid id, CancellationToken ct)
            => ToActionResult(await _service.GetRuleAsync(id, ct));

        [HttpPost("rules")]
        [AccessAction("Update", "Update Cost Allocation", Description = "Membuat aturan alokasi untuk satu unit penunjang", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("CostAllocation", "Update")]
        public async Task<IActionResult> CreateRule([FromBody] CreateCostAllocationRuleRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.CreateRuleAsync(request, actor, ct);

            await CatatAsync("CostAllocation.RuleCreate", hasil.Success, hasil.StatusCode, hasil.Message, hasil.Data?.Id);

            return ToActionResult(hasil);
        }

        [HttpPut("rules/{id:guid}")]
        [AccessAction("Update", "Update Cost Allocation", Description = "Mengubah satuan, keterangan, dan seluruh tujuan aturan alokasi", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("CostAllocation", "Update")]
        public async Task<IActionResult> UpdateRule(Guid id, [FromBody] UpdateCostAllocationRuleRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.UpdateRuleAsync(id, request, actor, ct);

            await CatatAsync("CostAllocation.RuleUpdate", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil);
        }

        [HttpPatch("rules/{id:guid}/status")]
        [AccessAction("Update", "Update Cost Allocation", Description = "Mengaktifkan atau menonaktifkan aturan alokasi", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("CostAllocation", "Update")]
        public async Task<IActionResult> SetRuleStatus(Guid id, [FromBody] SetCostAllocationRuleStatusRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var (hasil, berubah) = await _service.SetRuleStatusAsync(id, request, actor, ct);

            if (!hasil.Success || berubah)
                await CatatAsync("CostAllocation.RuleStatus", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil);
        }

        [HttpDelete("rules/{id:guid}")]
        [AccessAction("Update", "Update Cost Allocation", Description = "Menghapus aturan alokasi", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("CostAllocation", "Update")]
        public async Task<IActionResult> DeleteRule(Guid id, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var hasil = await _service.DeleteRuleAsync(id, actor, ct);

            await CatatAsync("CostAllocation.RuleDelete", hasil.Success, hasil.StatusCode, hasil.Message, id);

            return ToActionResult(hasil);
        }

        [HttpGet("settings")]
        [AccessAction("Read", "Read Cost Allocation", Description = "Melihat dua akun alokasi badan hukum", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CostAllocation", "Read")]
        public async Task<IActionResult> GetSetting([FromQuery] CostAllocationLegalEntityQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetSettingAsync(query.LegalEntityId, ct));

        [HttpPut("settings")]
        [AccessAction("Update", "Update Cost Allocation", Description = "Menetapkan dua akun alokasi badan hukum", AccessType = AccessTypes.Update, SortOrder = 2)]
        [AccessPermission("CostAllocation", "Update")]
        public async Task<IActionResult> SaveSetting([FromBody] SaveCostAllocationSettingRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var (hasil, berubah) = await _service.SaveSettingAsync(request, actor, ct);

            if (!hasil.Success || berubah)
                await CatatAsync("CostAllocation.Setting", hasil.Success, hasil.StatusCode, hasil.Message, request.LegalEntityId);

            return ToActionResult(hasil);
        }

        [HttpGet("simulation")]
        [AccessAction("Read", "Read Cost Allocation", Description = "Melihat simulasi alokasi biaya satu periode", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CostAllocation", "Read")]
        public async Task<IActionResult> GetSimulation([FromQuery] CostAllocationPeriodQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetSimulationAsync(query.LegalEntityId, query.PeriodCode, ct));

        [HttpPost("runs")]
        [AccessAction("Generate", "Generate Cost Allocation", Description = "Membuat jurnal alokasi biaya satu periode dan alokasi ulang", AccessType = AccessTypes.Create, SortOrder = 3)]
        [AccessPermission("CostAllocation", "Generate")]
        public async Task<IActionResult> Generate([FromBody] GenerateCostAllocationRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var (hasil, pesanLog) = await _service.GenerateAsync(request, actor, ct);

            await CatatAsync("CostAllocation.Generate", hasil.Success, hasil.StatusCode, pesanLog ?? hasil.Message, hasil.Data?.Id);

            return ToActionResult(hasil);
        }

        [HttpGet("runs")]
        [AccessAction("Read", "Read Cost Allocation", Description = "Melihat riwayat alokasi biaya", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CostAllocation", "Read")]
        public async Task<IActionResult> GetRuns([FromQuery] CostAllocationRunListQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetRunsAsync(query.LegalEntityId, query.FiscalYear, ct));

        [HttpGet("runs/{id:guid}")]
        [AccessAction("Read", "Read Cost Allocation", Description = "Melihat rincian satu alokasi biaya", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("CostAllocation", "Read")]
        public async Task<IActionResult> GetRun(Guid id, CancellationToken ct)
            => ToActionResult(await _service.GetRunAsync(id, ct));

        [HttpPost("runs/{id:guid}/reallocate")]
        [AccessAction("Generate", "Generate Cost Allocation", Description = "Membalik jurnal alokasi yang berlaku untuk alokasi ulang", AccessType = AccessTypes.Create, SortOrder = 3)]
        [AccessPermission("CostAllocation", "Generate")]
        public async Task<IActionResult> Reallocate(Guid id, [FromBody] ReallocateCostAllocationRequest request, CancellationToken ct)
        {
            var actor = GetCurrentUserId();
            if (actor == Guid.Empty) return IdentitasTidakValid();

            var (hasil, pesanLog) = await _service.ReallocateAsync(id, request, actor, ct);

            await CatatAsync("CostAllocation.Reallocate", hasil.Success, hasil.StatusCode, pesanLog ?? hasil.Message, id);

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

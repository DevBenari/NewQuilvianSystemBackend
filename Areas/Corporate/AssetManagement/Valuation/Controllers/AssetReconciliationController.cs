using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.Controllers;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/corporate/asset-management/valuation/reconciliation")]
[AccessController("CORPORATE_ASSET_MANAGEMENT_VALUATION", "Corporate Asset Management Valuation", "Reconciliation",
    AreaName = "Corporate", ControllerName = "AssetReconciliation", Description = "Saldo subledger aset per akun kontrol, status kirimnya ke Akuntansi, dan kirim ulang saldo satu periode", SortOrder = 8)]
[Tags("Corporate / Asset Management / Valuation / Reconciliation")]
public sealed class AssetReconciliationController : AssetMasterControllerBase
{
    private readonly AssetSubledgerSnapshotService _service;

    public AssetReconciliationController(AssetSubledgerSnapshotService service) => _service = service;

    [HttpGet("filters/metadata")]
    [AccessAction("Read", "Read Reconciliation", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetReconciliation", "Read")]
    [ProducesResponseType(typeof(ApiResponse<SubledgerReconciliationMetadataResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> GetMetadata(CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetMetadataAsync(cancellationToken), "Metadata rekonsiliasi aset berhasil diambil.");

    [HttpGet]
    [AccessAction("Read", "Read Reconciliation", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("AssetReconciliation", "Read")]
    [ProducesResponseType(typeof(ApiResponse<SubledgerReconciliationResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> Get([FromQuery] SubledgerReconciliationQuery request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.GetAsync(request, cancellationToken), "Saldo subledger aset berhasil diambil.");

    [HttpPost("resend")]
    [AccessAction("Send", "Send Reconciliation Balance", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("AssetReconciliation", "Send")]
    [ProducesResponseType(typeof(ApiResponse<SubledgerReconciliationResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> Resend([FromBody] SubledgerResendRequest request, CancellationToken cancellationToken) =>
        ExecuteAsync(() => _service.ResendAsync(request, CurrentUserId(), cancellationToken), "Saldo subledger diantrekan ulang ke Akuntansi sebagai versi baru.");
}

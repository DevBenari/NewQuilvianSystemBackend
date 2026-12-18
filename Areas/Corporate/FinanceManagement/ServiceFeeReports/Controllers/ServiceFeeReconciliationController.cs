using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Controllers;

/// <summary>
/// Konsol rekonsiliasi jasa medis lintas modul (Fase 10, ACC-BE-01..05, REC-BE-04..11/13/14). BACA-SAJA: tidak ada aksi tulis,
/// tidak ada posting ulang, tidak ada perbaikan nilai. Resource <c>FinanceServiceFeeReconciliation</c>: <c>Read</c>.
/// Hasil tidak memuat nama pasien atau penerima; telusur lewat nomor dokumen dan id.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/corporate/finance-management/service-fee-reconciliation")]
[AccessController("CORPORATE_FINANCE_MANAGEMENT_SERVICE_FEE_RECONCILIATION", "Corporate Finance Management Service Fee Reconciliation", "Service Fee Reconciliation",
    AreaName = "Corporate", ControllerName = "FinanceServiceFeeReconciliation", Description = "Konsol rekonsiliasi jasa medis lintas modul — baca-saja", SortOrder = 44)]
[Tags("Corporate / Finance Management / Service Fee Reconciliation")]
public sealed class ServiceFeeReconciliationController : ControllerBase
{
    private readonly ServiceFeeReconciliationService _service;
    private readonly ILogger<ServiceFeeReconciliationController> _logger;

    public ServiceFeeReconciliationController(ServiceFeeReconciliationService service, ILogger<ServiceFeeReconciliationController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>Hasil pemeriksaan per butir REC, tie-out antar sumber, status kejadian akuntansi, dan daftar pengecualian berpemilik.</summary>
    [HttpGet]
    [AccessAction("Read", "Read Service Fee Reconciliation", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("FinanceServiceFeeReconciliation", "Read")]
    [ProducesResponseType(typeof(ApiResponse<ServiceFeeReconciliationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Reconcile([FromQuery] ServiceFeeReconciliationQuery query, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.ReconcileAsync(query, cancellationToken);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("user_id") ?? "-";
            // Jejak akses tanpa nominal, nama, atau filter penerima.
            _logger.LogInformation(
                "Akses rekonsiliasi jasa medis oleh {UserId}: {Fees} hasil jasa, {Exceptions} pengecualian.",
                userId, result.FeeCount, result.ExceptionCount);
            return Ok(ApiResponse<ServiceFeeReconciliationResponse>.Ok(result, "Rekonsiliasi jasa medis berhasil dibuat."));
        }
        catch (ServiceFeeReportBadRequestException exception) { return BadRequest(ApiResponse<object>.Fail(400, exception.Message)); }
    }
}

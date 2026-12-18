using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Controllers;

/// <summary>
/// Laporan FIN-02 "Periode dan Perhitungan Jasa" (Fase 9, API-11..14): Rekap Unit, Detail Transaksi, Jasa Dokter, dan
/// pengecualian. Seluruhnya baca-saja; tidak ada aksi tulis dan tidak ada nilai sumber yang diubah. Resource
/// <c>FinanceServiceFeeReport</c>: <c>Read</c> (rekap, transaksi, pengecualian), <c>ReadFees</c> (tab Jasa Dokter dan nilai jasa
/// per transaksi), serta penanda <c>ReadPatientIdentity</c> dan <c>ReadPayeeIdentity</c> (tanpa hak: nama tersamar).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/corporate/finance-management/service-fee-reports")]
[AccessController("CORPORATE_FINANCE_MANAGEMENT_SERVICE_FEE_REPORT", "Corporate Finance Management Service Fee Report", "Service Fee Report",
    AreaName = "Corporate", ControllerName = "FinanceServiceFeeReport", Description = "Laporan FIN-02 periode dan perhitungan jasa — rekap unit, detail transaksi, jasa dokter, pengecualian", SortOrder = 43)]
[Tags("Corporate / Finance Management / Service Fee Report")]
public sealed class ServiceFeeReportsController : ControllerBase
{
    private const string Resource = "FinanceServiceFeeReport";

    private readonly ServiceFeeReportService _service;
    private readonly AccessPermissionService _accessPermissionService;
    private readonly ILogger<ServiceFeeReportsController> _logger;

    public ServiceFeeReportsController(
        ServiceFeeReportService service,
        AccessPermissionService accessPermissionService,
        ILogger<ServiceFeeReportsController> logger)
    {
        _service = service;
        _accessPermissionService = accessPermissionService;
        _logger = logger;
    }

    private Task<bool> HasAsync(string action) => _accessPermissionService.HasAccessAsync(User, Resource, action);

    /// <summary>Rekap Unit Pelayanan: pendapatan, jasa dokter, dan belum dialokasikan per unit kunjungan.</summary>
    [HttpGet("unit-summary")]
    [AccessAction("Read", "Read Service Fee Report", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("FinanceServiceFeeReport", "Read")]
    [ProducesResponseType(typeof(ApiResponse<ServiceFeeUnitSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetUnitSummary([FromQuery] ServiceFeeReportQuery query, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetUnitSummaryAsync(query, cancellationToken);
            return Ok(ApiResponse<ServiceFeeUnitSummaryResponse>.Ok(result, "Rekap unit pelayanan berhasil diambil."));
        }
        catch (ServiceFeeReportBadRequestException exception) { return BadRequest(ApiResponse<object>.Fail(400, exception.Message)); }
    }

    /// <summary>Detail Transaksi per baris invoice. Nilai jasa hanya untuk ReadFees; identitas pasien tersamar tanpa ReadPatientIdentity.</summary>
    [HttpGet("transactions")]
    [AccessAction("Read", "Read Service Fee Report", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("FinanceServiceFeeReport", "Read")]
    [ProducesResponseType(typeof(ApiResponse<ServiceFeeTransactionReportResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetTransactions([FromQuery] ServiceFeeReportQuery query, CancellationToken cancellationToken)
    {
        try
        {
            var includeFees = await HasAsync("ReadFees");
            var includePatient = await HasAsync("ReadPatientIdentity");
            var result = await _service.GetTransactionsAsync(query, includeFees, includePatient, cancellationToken);
            Audit("transactions", includePatient, includePayee: false, result.TotalData);
            return Ok(ApiResponse<ServiceFeeTransactionReportResponse>.Ok(result, "Detail transaksi berhasil diambil."));
        }
        catch (ServiceFeeReportBadRequestException exception) { return BadRequest(ApiResponse<object>.Fail(400, exception.Message)); }
    }

    /// <summary>Jasa Dokter per rincian jasa. Nilai per penerima: butuh ReadFees. Nama penerima/pasien tersamar tanpa hak identitas.</summary>
    [HttpGet("medical-fees")]
    [AccessAction("ReadFees", "Read Service Fee Report Fees", AccessType = AccessTypes.Read, SortOrder = 2)]
    [AccessPermission("FinanceServiceFeeReport", "ReadFees")]
    [ProducesResponseType(typeof(ApiResponse<ServiceFeeMedicalFeeReportResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetMedicalFees([FromQuery] ServiceFeeReportQuery query, CancellationToken cancellationToken)
    {
        try
        {
            var includePayee = await HasAsync("ReadPayeeIdentity");
            var includePatient = await HasAsync("ReadPatientIdentity");
            var result = await _service.GetMedicalFeesAsync(query, includePayee, includePatient, cancellationToken);
            Audit("medical-fees", includePatient, includePayee, result.TotalData);
            return Ok(ApiResponse<ServiceFeeMedicalFeeReportResponse>.Ok(result, "Jasa dokter berhasil diambil."));
        }
        catch (ServiceFeeReportBadRequestException exception) { return BadRequest(ApiResponse<object>.Fail(400, exception.Message)); }
    }

    /// <summary>Pengecualian data: baris tanpa unit, jasa belum terhitung, jasa melebihi pendapatan, dan jalur bayar bertentangan. Tidak memperbaiki nilai apa pun.</summary>
    [HttpGet("exceptions")]
    [AccessAction("Read", "Read Service Fee Report", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("FinanceServiceFeeReport", "Read")]
    [ProducesResponseType(typeof(ApiResponse<ServiceFeeExceptionsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetExceptions([FromQuery] ServiceFeeReportQuery query, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetExceptionsAsync(query, cancellationToken);
            return Ok(ApiResponse<ServiceFeeExceptionsResponse>.Ok(result, "Pengecualian laporan jasa berhasil diambil."));
        }
        catch (ServiceFeeReportBadRequestException exception) { return BadRequest(ApiResponse<object>.Fail(400, exception.Message)); }
    }

    /// <summary>Jejak akses data sensitif: siapa membuka tab apa dan apakah identitas utuh dibuka. Tanpa nama, nominal, atau filter penerima.</summary>
    private void Audit(string tab, bool includePatient, bool includePayee, int totalData)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("user_id");
        _logger.LogInformation(
            "Akses laporan FIN-02 tab {Tab} oleh {UserId}: identitas pasien {Patient}, identitas penerima {Payee}, {Total} baris dalam cakupan.",
            tab, value ?? "-", includePatient ? "utuh" : "tersamar", includePayee ? "utuh" : "tersamar", totalData);
    }
}

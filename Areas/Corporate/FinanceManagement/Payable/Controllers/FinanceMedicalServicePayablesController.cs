using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Security;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Controllers;

/// <summary>
/// Utang jasa tenaga medis bukan pegawai (BE-FIN-150, FIN-API-1.14, FIN-DES-143/144/150). Resource permission
/// <c>FinanceMedicalServicePayable</c> dengan action <c>Read</c> dan <c>Intake</c> (permission-audit-matrix.md X), ditambah
/// penanda <c>ReadPayeeIdentity</c> (keputusan pemilik 4 Desember 2026): tanpa hak itu nama penerima tersamar.
/// Transaksi berarketipe worklist + read-only: utang lahir dari penyerahan Medical Fee (intake), bukan dari form,
/// jadi tidak ada POST/PUT/DELETE utang di sini. Pembayaran memakai /payments (BE-FIN-154).
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/corporate/finance-management/medical-service-payables")]
[AccessController("CORPORATE_FINANCE_MANAGEMENT_MEDICAL_SERVICE_PAYABLE", "Corporate Finance Management Medical Service Payable", "Medical Service Payable",
    AreaName = "Corporate", ControllerName = "FinanceMedicalServicePayable", Description = "Utang jasa tenaga medis Finance — daftar, detail, dan ambil penyerahan Medical Fee", SortOrder = 42)]
[Tags("Corporate / Finance Management / Medical Service Payable")]
public sealed class FinanceMedicalServicePayablesController : ControllerBase
{
    private const string Resource = "FinanceMedicalServicePayable";
    private const string ReadPayeeIdentityAction = "ReadPayeeIdentity";

    private readonly FinanceMedicalServicePayableService _service;
    private readonly FinanceMedicalServicePayableIntakeService _intakeService;
    private readonly AccessPermissionService _accessPermissionService;

    public FinanceMedicalServicePayablesController(
        FinanceMedicalServicePayableService service,
        FinanceMedicalServicePayableIntakeService intakeService,
        AccessPermissionService accessPermissionService)
    {
        _service = service;
        _intakeService = intakeService;
        _accessPermissionService = accessPermissionService;
    }

    /// <summary>Penanda ReadPayeeIdentity dari layar Akses Role; bukan daftar peran di kode.</summary>
    private Task<bool> CanReadPayeeIdentityAsync() => _accessPermissionService.HasAccessAsync(User, Resource, ReadPayeeIdentityAction);

    /// <summary>Daftar utang jasa medis. Nama penerima tersamar kecuali pemanggil berhak ReadPayeeIdentity.</summary>
    [HttpGet]
    [AccessAction("Read", "Read Medical Service Payable", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("FinanceMedicalServicePayable", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<MedicalServicePayableListItem>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged([FromQuery] MedicalServicePayableQuery query, CancellationToken cancellationToken)
    {
        var result = await _service.GetPagedAsync(query, await CanReadPayeeIdentityAsync(), cancellationToken);
        return Ok(ApiResponse<PagedResult<MedicalServicePayableListItem>>.Ok(result, "Daftar utang jasa medis berhasil diambil."));
    }

    /// <summary>Ringkasan penyerahan Medical Fee yang menunggu diterima.</summary>
    [HttpGet("intake-status")]
    [AccessAction("Read", "Read Medical Service Payable", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("FinanceMedicalServicePayable", "Read")]
    [ProducesResponseType(typeof(ApiResponse<MedicalServicePayableIntakeStatusResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetIntakeStatus(CancellationToken cancellationToken)
    {
        var result = await _service.GetIntakeStatusAsync(cancellationToken);
        return Ok(ApiResponse<MedicalServicePayableIntakeStatusResponse>.Ok(result, "Status penyerahan jasa medis berhasil diambil."));
    }

    /// <summary>Detail utang jasa medis: item, buku mutasi, dan pembayaran. Nama penerima mengikuti ReadPayeeIdentity.</summary>
    [HttpGet("{id:guid}")]
    [AccessAction("Read", "Read Medical Service Payable", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("FinanceMedicalServicePayable", "Read")]
    [ProducesResponseType(typeof(ApiResponse<MedicalServicePayableDetail>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByIdAsync(id, await CanReadPayeeIdentityAsync(), cancellationToken);
            return Ok(ApiResponse<MedicalServicePayableDetail>.Ok(result, "Detail utang jasa medis berhasil diambil."));
        }
        catch (KeyNotFoundException exception) { return NotFound(ApiResponse<object>.Fail(404, exception.Message)); }
    }

    /// <summary>
    /// Ambil Penyerahan sekarang: mengolah penyerahan Medical Fee berstatus Created menjadi utang (FIN-DES-143).
    /// Tetap berjalan walau worker dimatikan.
    /// </summary>
    [HttpPost("intake")]
    [AccessAction("Intake", "Intake Medical Service Payable", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("FinanceMedicalServicePayable", "Intake")]
    [ProducesResponseType(typeof(ApiResponse<MedicalServicePayableIntakeResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Intake([FromBody] MedicalServicePayableIntakeRequest? request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _intakeService.RunAsync(request?.MaxCount, CurrentUserId(), "MANUAL", cancellationToken);
            return Ok(ApiResponse<MedicalServicePayableIntakeResponse>.Ok(result,
                $"Ambil penyerahan selesai: {result.AcceptedCount} diterima, {result.FailedCount} ditolak, " +
                $"{result.SkippedCount} dilewati, {result.ErrorCount} kendala teknis."));
        }
        catch (PayableBadRequestException exception) { return BadRequest(ApiResponse<object>.Fail(400, exception.Message)); }
    }

    private Guid CurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("user_id");
        return Guid.TryParse(value, out var userId) ? userId : Guid.Empty;
    }
}

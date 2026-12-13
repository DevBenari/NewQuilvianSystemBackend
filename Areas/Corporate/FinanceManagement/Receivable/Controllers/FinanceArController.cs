using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Receivable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Receivable.DTOs;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Receivable.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Receivable.Controllers;

/// <summary>
/// Endpoint API Finance Management V2 - Accounts Receivable (AR).
/// Menyediakan operasi pengelolaan piutang: listing, detail, direct payment, direct write-off, aging, dan report summary.
/// </summary>
[ApiController]
[Authorize]
[Route("api/finance/receivable")]
[AccessController("FINANCE_AR", "Finance AR", "Finance.AR",
    AreaName = "Corporate", ControllerName = "Finance.AR", Description = "Manajemen Piutang Finance V2", SortOrder = 31)]
[Tags("Corporate / Finance Management / AR V2")]
public sealed class FinanceArController : ControllerBase
{
    private readonly FinanceReceivableService _service;

    public FinanceArController(FinanceReceivableService service) => _service = service;

    [HttpGet]
    [AccessAction("View", "View AR", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("Finance.AR", "View")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<ReceivableResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get([FromQuery] ReceivableQuery request, CancellationToken cancellationToken)
    {
        var result = await _service.GetPagedAsync(request, cancellationToken);
        return Ok(ApiResponse<PagedResult<ReceivableResponse>>.Ok(result, "Daftar piutang berhasil diambil."));
    }

    [HttpGet("{id:guid}")]
    [AccessAction("View", "View AR", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("Finance.AR", "View")]
    [ProducesResponseType(typeof(ApiResponse<ReceivableDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetByIdAsync(id, cancellationToken);
            return Ok(ApiResponse<ReceivableDetailResponse>.Ok(result, "Detail piutang berhasil diambil."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(404, exception.Message));
        }
    }

    [HttpGet("{id:guid}/documents")]
    [AccessAction("View", "View AR", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("Finance.AR", "View")]
    [ProducesResponseType(typeof(ApiResponse<ReceivableDocumentsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDocuments(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetDocumentsAsync(id, cancellationToken);
            return Ok(ApiResponse<ReceivableDocumentsResponse>.Ok(result, "Dokumen piutang berhasil diambil."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(404, exception.Message));
        }
    }

    // BE-FIN-077: metode, sumber dana, nomor rujukan, dan ProofId kini wajib dan tersimpan di baris
    // mutasi (FIN-DES-085). PERUBAHAN MEMUTUS — lihat laporan task BE-FIN-077 bagian 7 untuk urutan
    // rilis bersama FE-FIN-030. Batas nominal pembayaran langsung dicabut oleh FIN-DEC-310
    // (10 Desember 2026).
    [HttpPost("payment")]
    [AccessAction("Payment", "Payment AR", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("Finance.AR", "Payment")]
    [ProducesResponseType(typeof(ApiResponse<ReceivablePaymentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecordPayment([FromBody] RecordReceivablePaymentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.RecordPaymentAsync(
                request.ReceivableId,
                request.Amount,
                request.PaymentMethod,
                request.BankAccountId,
                request.ReferenceNumber,
                request.ProofId,
                request.Notes,
                CurrentUserId(),
                cancellationToken);
            return Ok(ApiResponse<ReceivablePaymentResponse>.Ok(result, "Pembayaran piutang berhasil dicatat."));
        }
        catch (Exception exception) when (IsHandled(exception))
        {
            return Failure(exception);
        }
    }

    [HttpPost("writeoff")]
    [AccessAction("Create", "Create AR WriteOff", AccessType = AccessTypes.Create, SortOrder = 3)]
    [AccessPermission("Finance.AR", "Create")]
    [ProducesResponseType(typeof(ApiResponse<ReceivableWriteOffResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DirectWriteOff([FromBody] DirectReceivableWriteOffRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.DirectWriteOffAsync(
                request.ReceivableId,
                request.Amount,
                request.Reason,
                CurrentUserId(),
                cancellationToken);
            return Ok(ApiResponse<ReceivableWriteOffResponse>.Ok(
                FinanceReceivableService.MapWriteOff(result),
                "Penghapusan piutang (write-off) berhasil dicatat."));
        }
        catch (Exception exception) when (IsHandled(exception))
        {
            return Failure(exception);
        }
    }

    // BE-FIN-100 (FR-FIN-219, FIN-DEC-176): request.DebtorType sudah ada di ReceivableAgingQuery
    // sejak BE-FIN-055, tetapi TIDAK PERNAH diteruskan ke service di controller ini (gap legacy
    // ditemukan, bukan diperkenalkan task ini) — berbeda dari FinanceReceivablesController.GetAging
    // (route v1) yang sudah benar. Diwiring sekarang supaya kedua controller konsisten memakai
    // kemampuan yang sama yang sudah disetujui BE-FIN-055.
    [HttpGet("aging")]
    [AccessAction("View", "View AR", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("Finance.AR", "View")]
    [ProducesResponseType(typeof(ApiResponse<List<ReceivableAgingBucketResult>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAging([FromQuery] ReceivableAgingQuery request, CancellationToken cancellationToken)
    {
        var result = await _service.GetAgingSummaryAsync(request.AsOfDate, cancellationToken, request.DebtorType);
        return Ok(ApiResponse<List<ReceivableAgingBucketResult>>.Ok(result, "Rekap umur piutang (aging) berhasil diambil."));
    }

    // BE-FIN-100 (FR-FIN-219, FIN-DEC-176): parameter debtorType opsional ditambahkan pada laporan
    // rekapitulasi — pola yang sama dengan GET /aging di atas. Null/kosong berarti seluruh
    // FinReceivable tanpa saringan (perilaku bawaan sebelum task ini, tidak berubah).
    [HttpGet("report")]
    [AccessAction("View", "View AR", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("Finance.AR", "View")]
    [ProducesResponseType(typeof(ApiResponse<ReceivableReportResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReport([FromQuery] DateOnly? asOfDate, [FromQuery] string? debtorType, CancellationToken cancellationToken)
    {
        var result = await _service.GetReportSummaryAsync(asOfDate, cancellationToken, debtorType);
        return Ok(ApiResponse<ReceivableReportResponse>.Ok(result, "Laporan ringkasan piutang berhasil diambil."));
    }

    private IActionResult Failure(Exception exception) => exception switch
    {
        KeyNotFoundException => NotFound(ApiResponse<object>.Fail(404, exception.Message)),
        ReceivableConflictException => Conflict(ApiResponse<object>.Fail(409, exception.Message)),
        ReceivableValidationException => UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message)),
        ReceivableBadRequestException => BadRequest(ApiResponse<object>.Fail(400, exception.Message)),
        _ => throw exception
    };

    private static bool IsHandled(Exception exception) => exception is
        KeyNotFoundException or ReceivableConflictException or ReceivableValidationException or ReceivableBadRequestException;

    private Guid CurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("user_id");
        return Guid.TryParse(value, out var userId) ? userId : Guid.Empty;
    }
}

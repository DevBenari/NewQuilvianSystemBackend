using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Controllers;

/// <summary>
/// Register setoran pajak (BE-FIN-159, FIN-API-1.15, FIN-DES-151..155). Resource permission
/// <c>FinanceTaxDeposit</c> dengan action <c>Read</c>, <c>Create</c>, dan <c>Cancel</c>. Arketipe transaksi
/// ber-lifecycle (catat → batal): tanpa PUT, PATCH /status, DELETE, dan GET /options generik. Ringkasan masa
/// (<c>GET /period-summary</c>) dikerjakan bertahap oleh BE-FIN-160.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/corporate/finance-management/tax-deposits")]
[AccessController("CORPORATE_FINANCE_MANAGEMENT_TAX_DEPOSIT", "Corporate Finance Management Tax Deposit", "Tax Deposit",
    AreaName = "Corporate", ControllerName = "FinanceTaxDeposit", Description = "Register setoran pajak — catat, batalkan, ringkasan masa", SortOrder = 77)]
[Tags("Corporate / Finance Management / Tax Deposit")]
public sealed class FinanceTaxDepositsController : ControllerBase
{
    private readonly FinanceTaxDepositService _service;
    private readonly FinanceTaxPeriodSummaryService _summaryService;

    public FinanceTaxDepositsController(FinanceTaxDepositService service, FinanceTaxPeriodSummaryService summaryService)
    {
        _service = service;
        _summaryService = summaryService;
    }

    /// <summary>Daftar setoran pajak, tersaring menurut masa, jenis, status, dan pencarian nomor setoran atau NTPN.</summary>
    [HttpGet]
    [AccessAction("Read", "Read Tax Deposit", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("FinanceTaxDeposit", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<TaxDepositListItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPaged([FromQuery] TaxDepositQuery query, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.ListAsync(query, cancellationToken);
            return Ok(ApiResponse<PagedResult<TaxDepositListItem>>.Ok(result, "Daftar setoran pajak berhasil diambil."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    /// <summary>
    /// Ringkasan satu masa pajak: setoran aktif per jenis, setoran terakhir, jendela baca, dan pembanding PPN.
    /// Nilai yang belum dapat dihitung dikirim null beserta alasannya.
    /// </summary>
    [HttpGet("period-summary")]
    [AccessAction("Read", "Read Tax Deposit", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("FinanceTaxDeposit", "Read")]
    [ProducesResponseType(typeof(ApiResponse<TaxPeriodSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> GetPeriodSummary([FromQuery] string? periodCode, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _summaryService.GetAsync(periodCode, cancellationToken);
            return Ok(ApiResponse<TaxPeriodSummaryResponse>.Ok(result, "Ringkasan masa pajak berhasil diambil."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    /// <summary>Pilihan rekening bank sumber (aktif) untuk form catat setoran.</summary>
    [HttpGet("source-bank-account-options")]
    [AccessAction("Create", "Create Tax Deposit", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("FinanceTaxDeposit", "Create")]
    [ProducesResponseType(typeof(ApiResponse<List<TaxSourceBankAccountOption>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSourceBankAccountOptions([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var result = await _service.GetSourceBankAccountOptionsAsync(search, cancellationToken);
        return Ok(ApiResponse<List<TaxSourceBankAccountOption>>.Ok(result, "Pilihan rekening bank sumber berhasil diambil."));
    }

    /// <summary>Detail satu setoran pajak.</summary>
    [HttpGet("{id:guid}")]
    [AccessAction("Read", "Read Tax Deposit", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("FinanceTaxDeposit", "Read")]
    [ProducesResponseType(typeof(ApiResponse<TaxDepositDetail>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetAsync(id, cancellationToken);
            return Ok(ApiResponse<TaxDepositDetail>.Ok(result, "Detail setoran pajak berhasil diambil."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    /// <summary>Catat setoran pajak. Badan hukum diisi server; tidak dikirim klien.</summary>
    [HttpPost]
    [AccessAction("Create", "Create Tax Deposit", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("FinanceTaxDeposit", "Create")]
    [ProducesResponseType(typeof(ApiResponse<TaxDepositDetail>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] CreateTaxDepositRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.CreateAsync(request, CurrentUserId(), cancellationToken);
            var body = ApiResponse<TaxDepositDetail>.Ok(result, "Setoran pajak berhasil dicatat.");
            body.StatusCode = StatusCodes.Status201Created;
            return StatusCode(StatusCodes.Status201Created, body);
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    /// <summary>Batalkan setoran pajak. Setoran tidak diubah atau dihapus; yang keliru dibatalkan lalu dicatat ulang.</summary>
    [HttpPost("{id:guid}/cancel")]
    [AccessAction("Cancel", "Cancel Tax Deposit", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("FinanceTaxDeposit", "Cancel")]
    [ProducesResponseType(typeof(ApiResponse<TaxDepositDetail>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] CancelTaxDepositRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.CancelAsync(id, request, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<TaxDepositDetail>.Ok(result, "Setoran pajak berhasil dibatalkan."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    private IActionResult Failure(Exception exception) => exception switch
    {
        KeyNotFoundException => NotFound(ApiResponse<object>.Fail(404, exception.Message)),
        TaxDepositConflictException => Conflict(ApiResponse<object>.Fail(409, exception.Message)),
        TaxDepositValidationException => UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message)),
        TaxDepositBadRequestException => BadRequest(ApiResponse<object>.Fail(400, exception.Message)),
        _ => throw exception
    };

    private static bool IsHandled(Exception exception) => exception is
        KeyNotFoundException or TaxDepositConflictException or TaxDepositValidationException or TaxDepositBadRequestException;

    private Guid CurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("user_id");
        return Guid.TryParse(value, out var userId) ? userId : Guid.Empty;
    }
}

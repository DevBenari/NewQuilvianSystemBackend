using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Purchasing.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Controllers;

/// <summary>
/// Resource permission `FinancePayment` — nama kanonikal penuh sejak `BE-FIN-042`
/// (`FIN-DEC-078`, `permission-audit-matrix.md` §D.5). Sebelumnya memakai nama pendek `Payment`.
/// Hanya endpoint yang sudah punya logika service nyata yang dibangun di sini (BE-FIN-020,
/// pembaruan 23 September 2026): rincian, susun/ubah draft, ajukan, setujui/tolak, tandai lunas,
/// batalkan. Potongan/tambahan disusun sebagai bagian body `Create`/`Update` — service ini tidak
/// punya method tulis terpisah untuk `POST/DELETE /payments/{id}/deductions`, jadi kedua endpoint
/// itu **tidak** dibangun di sini (dicatat sebagai gap terbuka, bukan dikarang). `GET /payments`
/// (daftar berpaging) pada `FIN-API-1.0` ditambahkan `BE-FIN-122`.
///
/// Ambang nominal approval berjenjang (Rp 50.000.000) sudah diratifikasi `FIN-DEC-052`.
/// `FinancePaymentService` menghitungnya lewat `FinanceApprovalTierResolver` (BE-FIN-028),
/// resolver bersama yang juga dipakai Purchase Order dan Purchasing Invoice. Controller ini
/// mengekspos `ApprovalTier` hasil resolver itu apa adanya; tidak ada logika ambang baru
/// ditambahkan atau diasumsikan di sini.
///
/// BE-FIN-036: Endpoint GET/POST/DELETE /payments/{id}/return-deposits ditambahkan (FIN-API-1.2 §C.1,
/// FIN-PERM-1.2 §C.1). PaymentDetailResponse diperluas dengan depositAppliedAmount dan returnDeposits.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/corporate/finance-management/payments")]
[AccessController("CORPORATE_FINANCE_MANAGEMENT_PAYMENT", "Corporate Finance Management Payment", "Payment",
    AreaName = "Corporate", ControllerName = "FinancePayment", Description = "Pembayaran keluar Finance — draft, pengajuan, persetujuan berjenjang, dan pelunasan", SortOrder = 41)]
[Tags("Corporate / Finance Management / Payment")]
public sealed class FinancePaymentsController : ControllerBase
{
    private readonly FinancePaymentService _service;
    private readonly FinanceMedicalServiceTaxService _medicalServiceTaxService;
    private readonly FinancePaymentTaxCorrectionService _taxCorrectionService;

    public FinancePaymentsController(
        FinancePaymentService service,
        FinanceMedicalServiceTaxService medicalServiceTaxService,
        FinancePaymentTaxCorrectionService taxCorrectionService)
    {
        _service = service;
        _medicalServiceTaxService = medicalServiceTaxService;
        _taxCorrectionService = taxCorrectionService;
    }

    [HttpGet]
    [AccessAction("Read", "Read Payment", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("FinancePayment", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PaymentResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetList([FromQuery] PaymentQuery query, CancellationToken cancellationToken)
    {
        var result = await _service.GetPagedAsync(query, cancellationToken);
        var mapped = new PagedResult<PaymentResponse>
        {
            Items = result.Items.Select(MapPayment).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalData = result.TotalData,
            TotalPage = result.TotalPage
        };
        return Ok(ApiResponse<PagedResult<PaymentResponse>>.Ok(mapped, "Daftar pembayaran berhasil diambil."));
    }

    [HttpGet("{id:guid}")]
    [AccessAction("Read", "Read Payment", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("FinancePayment", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PaymentDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var payment = await _service.GetByIdAsync(id, cancellationToken);
        if (payment is null) return NotFound(ApiResponse<object>.Fail(404, "Pembayaran tidak ditemukan."));
        var returnDeposits = await _service.GetReturnDepositsByPaymentIdAsync(id, cancellationToken);
        return Ok(ApiResponse<PaymentDetailResponse>.Ok(Map(payment, returnDeposits), "Detail pembayaran berhasil diambil."));
    }

    [HttpPost]
    [AccessAction("Create", "Create Payment", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("FinancePayment", "Create")]
    public async Task<IActionResult> Create([FromBody] CreatePaymentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var allocations = MapAllocationRequests(request.Allocations);
            var deductions = MapDeductionRequests(request.Deductions);
            var payment = await _service.CreateDraftAsync(
                request.PaymentType, request.PayeeReferenceId, request.BankAccountId, request.PaymentMethod, request.Notes,
                allocations, deductions, CurrentUserId(), cancellationToken);
            return StatusCode(201, ApiResponse<PaymentResponse>.Ok(MapPayment(payment), "Draft pembayaran berhasil disusun."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    /// <summary>
    /// Pratinjau PPh 21 jasa medis bukan pegawai untuk layar pembayaran (BE-FIN-152, FIN-API-1.14, FIN-DES-147). Dihitung mesin
    /// pajak Payroll dari Kebijakan PPh yang berlaku; tidak menyimpan apa pun. Hak akses sama dengan menyusun pembayaran.
    /// </summary>
    [HttpPost("medical-service-tax-preview")]
    [AccessAction("Create", "Create Payment", AccessType = AccessTypes.Create, SortOrder = 2)]
    [AccessPermission("FinancePayment", "Create")]
    [ProducesResponseType(typeof(ApiResponse<MedicalServiceTaxPreviewResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PreviewMedicalServiceTax(
        [FromBody] MedicalServiceTaxPreviewRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _medicalServiceTaxService.PreviewAsync(request, cancellationToken);
            var message = result.Issues.Count == 0
                ? "Pratinjau PPh 21 jasa medis berhasil dihitung."
                : "PPh 21 jasa medis belum dapat dihitung; lihat daftar masalah.";
            return Ok(ApiResponse<MedicalServiceTaxPreviewResponse>.Ok(result, message));
        }
        catch (MedicalServiceTaxException exception)
        {
            // FIN-VAL-319/320: kode dikirim di errors.code (pola Fail(422, pesan, new { code })).
            return UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message, new { code = exception.Code }));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    [HttpPut("{id:guid}")]
    [AccessAction("Update", "Update Payment", AccessType = AccessTypes.Update, SortOrder = 3)]
    [AccessPermission("FinancePayment", "Update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePaymentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var allocations = MapAllocationRequests(request.Allocations);
            var deductions = MapDeductionRequests(request.Deductions);
            var payment = await _service.UpdateDraftAsync(
                id, request.ExpectedRowVersion, request.BankAccountId, request.PaymentMethod, request.Notes,
                allocations, deductions, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<PaymentResponse>.Ok(MapPayment(payment), "Draft pembayaran berhasil diperbarui."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    [HttpPost("{id:guid}/submit")]
    [AccessAction("Submit", "Submit Payment", AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission("FinancePayment", "Submit")]
    public async Task<IActionResult> Submit(Guid id, [FromBody] PaymentRowVersionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _service.SubmitAsync(id, request.ExpectedRowVersion, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<PaymentResponse>.Ok(MapPayment(payment), "Pembayaran berhasil diajukan."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    [HttpPost("{id:guid}/approve")]
    [AccessAction("Approve", "Approve Payment", AccessType = AccessTypes.Update, SortOrder = 5)]
    [AccessPermission("FinancePayment", "Approve")]
    [ProducesResponseType(typeof(ApiResponse<PaymentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, [FromBody] PaymentRowVersionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _service.ApproveAsync(id, request.ExpectedRowVersion, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<PaymentResponse>.Ok(MapPayment(payment), "Pembayaran berhasil disetujui."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    [HttpPost("{id:guid}/reject")]
    [AccessAction("Approve", "Approve Payment", AccessType = AccessTypes.Update, SortOrder = 5)]
    [AccessPermission("FinancePayment", "Approve")]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectPaymentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _service.RejectAsync(id, request.ExpectedRowVersion, request.RejectionReason, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<PaymentResponse>.Ok(MapPayment(payment), "Pembayaran berhasil ditolak."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    [HttpPost("{id:guid}/mark-paid")]
    [AccessAction("MarkPaid", "Mark Payment Paid", AccessType = AccessTypes.Update, SortOrder = 6)]
    [AccessPermission("FinancePayment", "MarkPaid")]
    public async Task<IActionResult> MarkPaid(Guid id, [FromBody] MarkPaymentPaidRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _service.MarkPaidAsync(id, request.ExpectedRowVersion, request.ReferenceNumber, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<PaymentResponse>.Ok(MapPayment(payment), "Pembayaran berhasil ditandai lunas."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    [HttpPost("{id:guid}/cancel")]
    [AccessAction("Cancel", "Cancel Payment", AccessType = AccessTypes.Update, SortOrder = 7)]
    [AccessPermission("FinancePayment", "Cancel")]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] PaymentRowVersionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _service.CancelAsync(id, request.ExpectedRowVersion, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<PaymentResponse>.Ok(MapPayment(payment), "Pembayaran berhasil dibatalkan."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    [HttpGet("{id:guid}/return-deposits")]
    [AccessAction("Read", "Read Payment", AccessType = AccessTypes.Read, SortOrder = 8)]
    [AccessPermission("FinancePayment", "Read")]
    [ProducesResponseType(typeof(ApiResponse<List<PaymentReturnDepositResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReturnDeposits(Guid id, CancellationToken cancellationToken)
    {
        var items = await _service.GetReturnDepositsByPaymentIdAsync(id, cancellationToken);
        return Ok(ApiResponse<List<PaymentReturnDepositResponse>>.Ok(items, "Daftar pemakaian Deposit Retur berhasil diambil."));
    }

    [HttpPost("{id:guid}/return-deposits")]
    [AccessAction("Update", "Update Payment", AccessType = AccessTypes.Update, SortOrder = 9)]
    [AccessPermission("FinancePayment", "Update")]
    [ProducesResponseType(typeof(ApiResponse<PaymentDetailResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddReturnDeposit(Guid id, [FromBody] AddPaymentReturnDepositRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _service.AddReturnDepositAsync(
                id, request.ExpectedRowVersion, request.SupplierReturnDepositId, request.UsedAmount, CurrentUserId(), cancellationToken);
            var detail = await _service.GetByIdAsync(id, cancellationToken);
            var returnDeposits = await _service.GetReturnDepositsByPaymentIdAsync(id, cancellationToken);
            return Ok(ApiResponse<PaymentDetailResponse>.Ok(Map(detail ?? payment, returnDeposits), "Deposit Retur berhasil diterapkan pada pembayaran."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    [HttpDelete("{id:guid}/return-deposits/{usageId:guid}")]
    [AccessAction("Update", "Update Payment", AccessType = AccessTypes.Update, SortOrder = 10)]
    [AccessPermission("FinancePayment", "Update")]
    [ProducesResponseType(typeof(ApiResponse<PaymentDetailResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ReleaseReturnDeposit(Guid id, Guid usageId, [FromQuery] Guid expectedRowVersion, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _service.ReleaseReturnDepositAsync(
                id, usageId, expectedRowVersion, CurrentUserId(), cancellationToken);
            var detail = await _service.GetByIdAsync(id, cancellationToken);
            var returnDeposits = await _service.GetReturnDepositsByPaymentIdAsync(id, cancellationToken);
            return Ok(ApiResponse<PaymentDetailResponse>.Ok(Map(detail ?? payment, returnDeposits), "Deposit Retur berhasil dilepas dari pembayaran."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    private static List<PaymentAllocationRequest> MapAllocationRequests(List<PaymentAllocationRequestDto> dtos) =>
        (dtos ?? []).Select(a => new PaymentAllocationRequest(a.PayableType, a.PayableId, a.Amount)).ToList();

    /// <summary>
    /// Koreksi Potongan Pajak pada pembayaran yang sudah dibayar (BE-FIN-155, FIN-DES-149, FIN-DEC-297). Menambah baris pembalik
    /// dan pengganti bermasa pajak asal; transfer bersih dan sisa utang tidak berubah. Kode: 200; 400 isian tidak sah; 403; 404;
    /// 409 sudah dikoreksi atau data berubah; 422 pembayaran belum PAID, baris bukan pajak, atau data pajak penerima tidak ada.
    /// </summary>
    [HttpPost("{id:guid}/tax-deductions/{deductionId:guid}/correction")]
    [AccessAction("CorrectTax", "Correct Payment Tax", AccessType = AccessTypes.Update, SortOrder = 11)]
    [AccessPermission("FinancePayment", "CorrectTax")]
    [ProducesResponseType(typeof(ApiResponse<PaymentTaxCorrectionResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CorrectTaxDeduction(
        Guid id, Guid deductionId, [FromBody] PaymentTaxCorrectionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _taxCorrectionService.CorrectAsync(id, deductionId, request, CurrentUserId(), cancellationToken);
            var payment = await _service.GetByIdAsync(id, cancellationToken)
                ?? throw new KeyNotFoundException("Pembayaran tidak ditemukan.");
            var returnDeposits = await _service.GetReturnDepositsByPaymentIdAsync(id, cancellationToken);
            var response = new PaymentTaxCorrectionResponse
            {
                Payment = Map(payment, returnDeposits),
                OriginalDeductionId = result.OriginalDeductionId,
                ReversalDeductionId = result.ReversalDeductionId,
                ReplacementDeductionId = result.ReplacementDeductionId,
                DifferenceAmount = result.DifferenceAmount
            };
            return Ok(ApiResponse<PaymentTaxCorrectionResponse>.Ok(response, "Koreksi potongan pajak berhasil dicatat."));
        }
        catch (Exception exception) when (IsHandled(exception)) { return Failure(exception); }
    }

    private static List<PaymentDeductionRequest>? MapDeductionRequests(List<PaymentDeductionRequestDto>? dtos) =>
        dtos is null ? null : dtos.Select(d => new PaymentDeductionRequest(
            d.DeductionType, d.Direction, d.Amount, d.Reason, d.ReferenceNumber,
            d.TaxableGrossAmount, d.TaxBaseAmount, d.TaxRatePercent, d.IsSystemCalculated == true)).ToList();

    private static PaymentResponse MapPayment(FinPayment payment) => new()
    {
        Id = payment.Id,
        PaymentNumber = payment.PaymentNumber,
        PaymentType = payment.PaymentType,
        PayeeReferenceId = payment.PayeeReferenceId,
        BankAccountId = payment.BankAccountId,
        PaymentMethod = payment.PaymentMethod,
        TotalAmount = payment.TotalAmount,
        AllocatedAmount = payment.AllocatedAmount,
        DeductionAmount = payment.DeductionAmount,
        AdditionAmount = payment.AdditionAmount,
        DepositAppliedAmount = payment.DepositAppliedAmount,
        NetTransferAmount = payment.NetTransferAmount,
        Status = payment.Status,
        ApprovalTier = payment.ApprovalTier,
        RequestedBy = payment.RequestedBy,
        RequestedAt = payment.RequestedAt,
        ApprovedBy = payment.ApprovedBy,
        ApprovedAt = payment.ApprovedAt,
        PaidAt = payment.PaidAt,
        ReferenceNumber = payment.ReferenceNumber,
        RejectionReason = payment.RejectionReason,
        Notes = payment.Notes,
        RowVersion = payment.RowVersion
    };

    private static PaymentDetailResponse Map(FinPayment payment, List<PaymentReturnDepositResponse>? returnDeposits = null)
    {
        var mapped = MapPayment(payment);
        return new PaymentDetailResponse
        {
            Id = mapped.Id,
            PaymentNumber = mapped.PaymentNumber,
            PaymentType = mapped.PaymentType,
            PayeeReferenceId = mapped.PayeeReferenceId,
            BankAccountId = mapped.BankAccountId,
            PaymentMethod = mapped.PaymentMethod,
            TotalAmount = mapped.TotalAmount,
            AllocatedAmount = mapped.AllocatedAmount,
            DeductionAmount = mapped.DeductionAmount,
            AdditionAmount = mapped.AdditionAmount,
            DepositAppliedAmount = mapped.DepositAppliedAmount,
            NetTransferAmount = mapped.NetTransferAmount,
            Status = mapped.Status,
            ApprovalTier = mapped.ApprovalTier,
            RequestedBy = mapped.RequestedBy,
            RequestedAt = mapped.RequestedAt,
            ApprovedBy = mapped.ApprovedBy,
            ApprovedAt = mapped.ApprovedAt,
            PaidAt = mapped.PaidAt,
            ReferenceNumber = mapped.ReferenceNumber,
            RejectionReason = mapped.RejectionReason,
            Notes = mapped.Notes,
            RowVersion = mapped.RowVersion,
            Allocations = payment.Allocations.Select(a => new PaymentAllocationResponse
            {
                Id = a.Id,
                PayableType = a.PayableType,
                SupplierPayableId = a.SupplierPayableId,
                MedicalServicePayableId = a.MedicalServicePayableId,
                Amount = a.Amount,
                IsReversal = a.IsReversal,
                ReversalOfAllocationId = a.ReversalOfAllocationId
            }).ToList(),
            Deductions = payment.Deductions.Select(d => new PaymentDeductionResponse
            {
                Id = d.Id,
                DeductionType = d.DeductionType,
                Direction = d.Direction,
                Amount = d.Amount,
                Reason = d.Reason,
                ReferenceNumber = d.ReferenceNumber,
                TaxableGrossAmount = d.TaxableGrossAmount,
                TaxBaseAmount = d.TaxBaseAmount,
                TaxRatePercent = d.TaxRatePercent,
                TaxPolicyVersion = d.TaxPolicyVersion,
                IsSystemCalculated = d.IsSystemCalculated,
                IsReversal = d.IsReversal,
                ReversalOfDeductionId = d.ReversalOfDeductionId,
                TaxPeriodYear = d.TaxPeriodYear,
                TaxPeriodMonth = d.TaxPeriodMonth,
                CorrectionReason = d.CorrectionReason,
                IsCorrected = payment.Deductions.Any(r => !r.IsDelete && r.ReversalOfDeductionId == d.Id)
            }).ToList(),
            ReturnDeposits = returnDeposits ?? []
        };
    }

    private IActionResult Failure(Exception exception) => exception switch
    {
        // BE-FIN-154 (FIN-VAL-319/320, JM-UAT-05): data pajak penerima/kebijakan PPh tidak ada → 422 berkode errors.code.
        MedicalServiceTaxException taxException => UnprocessableEntity(
            ApiResponse<object>.Fail(422, taxException.Message, new { code = taxException.Code })),
        // BE-FIN-ADJ-003 (R-1): utang jasa medis berselisih dari nilai jasa → 422 berkode errors.code.
        PaymentUnresolvedDifferenceException differenceException => UnprocessableEntity(
            ApiResponse<object>.Fail(422, differenceException.Message, new
            {
                code = PaymentUnresolvedDifferenceException.ErrorCode,
                reason = differenceException.Reason,
                payableId = differenceException.PayableId
            })),
        KeyNotFoundException => NotFound(ApiResponse<object>.Fail(404, exception.Message)),
        PaymentForbiddenException => StatusCode(403, ApiResponse<object>.Fail(403, exception.Message)),
        PaymentConflictException or PurchasingConflictException => Conflict(ApiResponse<object>.Fail(409, exception.Message)),
        PaymentValidationException or PurchasingValidationException => UnprocessableEntity(ApiResponse<object>.Fail(422, exception.Message)),
        PaymentBadRequestException or PurchasingBadRequestException => BadRequest(ApiResponse<object>.Fail(400, exception.Message)),
        _ => throw exception
    };

    private static bool IsHandled(Exception exception) => exception is
        MedicalServiceTaxException
        or PaymentUnresolvedDifferenceException
        or KeyNotFoundException
        or PaymentForbiddenException
        or PaymentConflictException or PurchasingConflictException
        or PaymentValidationException or PurchasingValidationException
        or PaymentBadRequestException or PurchasingBadRequestException;

    private Guid CurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("user_id");
        return Guid.TryParse(value, out var userId) ? userId : Guid.Empty;
    }
}

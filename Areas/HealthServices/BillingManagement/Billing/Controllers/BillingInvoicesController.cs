using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/health-services/billing-management/billing/invoices")]
[AccessController("HEALTH_SERVICE_BILLING_MANAGEMENT", "Health Service Billing Management", "Billing Invoice",
    AreaName = "HealthServices", ControllerName = "BillingInvoice", Description = "Running invoice and idempotent source charge", SortOrder = 1)]
[Tags("Health Services / Billing Management / Billing / Invoices")]
public sealed class BillingInvoicesController : ControllerBase
{
    private readonly BillingInvoiceService _service;
    private readonly BillingCalculationService _calculationService;
    private readonly BillingPayerEditService _payerEditService;
    private readonly BillingDiscountService _discountService;
    private readonly BillingInsuranceInvoiceDocumentService _insuranceInvoiceDocumentService;
    private readonly BillingCompanyGuarantorInvoiceDocumentService _companyGuarantorInvoiceDocumentService;
    private readonly BillingReminderService _reminderService;
    private readonly BillingFinalizationService _finalizationService;
    private readonly BillingEncounterPaymentHistoryService _encounterPaymentHistoryService;
    private readonly BillingAmbulanceChargeService _ambulanceChargeService;

    public BillingInvoicesController(
        BillingAmbulanceChargeService ambulanceChargeService,
        BillingInvoiceService service,
        BillingCalculationService calculationService,
        BillingPayerEditService payerEditService,
        BillingDiscountService discountService,
        BillingInsuranceInvoiceDocumentService insuranceInvoiceDocumentService,
        BillingCompanyGuarantorInvoiceDocumentService companyGuarantorInvoiceDocumentService,
        BillingReminderService reminderService,
        BillingFinalizationService finalizationService,
        BillingEncounterPaymentHistoryService encounterPaymentHistoryService)
    {
        _encounterPaymentHistoryService = encounterPaymentHistoryService;
        _ambulanceChargeService = ambulanceChargeService;
        _service = service;
        _calculationService = calculationService;
        _payerEditService = payerEditService;
        _discountService = discountService;
        _insuranceInvoiceDocumentService = insuranceInvoiceDocumentService;
        _companyGuarantorInvoiceDocumentService = companyGuarantorInvoiceDocumentService;
        _reminderService = reminderService;
        _finalizationService = finalizationService;
    }

    [HttpGet]
    [AccessAction("Read", "Read Billing Invoice", AccessType = AccessTypes.Read, SortOrder = 1)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<InvoiceSummaryResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get([FromQuery] BillingInvoiceQuery request, CancellationToken cancellationToken)
    {
        var result = await _service.GetPagedAsync(request, cancellationToken);
        return Ok(ApiResponse<PagedResult<InvoiceSummaryResponse>>.Ok(result, "Invoice Billing berhasil diambil."));
    }

    // Ad-hoc, di luar roadmap, permintaan langsung pengguna: halaman "Riwayat Pembayaran" lintas
    // invoice/pasien - beda dari Get() di atas (Running Invoice) yang tidak membawa info
    // penjamin/pembayaran. Hak akses dipakai ulang (BillingInvoice:Read) - murni view baca lain
    // atas data invoice yang sama, tidak ada kewenangan baru.
    [HttpGet("payment-history")]
    [AccessAction("Read", "Read Billing Payment History", AccessType = AccessTypes.Read, SortOrder = 16)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<PaymentHistoryItemResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaymentHistory(
        [FromQuery] PaymentHistoryQuery request, CancellationToken cancellationToken)
    {
        var result = await _service.GetPaymentHistoryAsync(request, cancellationToken);
        return Ok(ApiResponse<PagedResult<PaymentHistoryItemResponse>>.Ok(result, "Riwayat pembayaran berhasil diambil."));
    }

    // Riwayat pembayaran GABUNGAN satu kunjungan untuk tab "Riwayat Pembayaran" Menu Pembayaran: tender pada
    // seluruh invoice kunjungan, top-up deposit, dan pemakaian deposit (yang tidak punya tender). Baca saja;
    // hak akses dipakai ulang (BillingInvoice:Read) seperti payment-history di atas dan cashier-overview yang
    // juga membawa info deposit, jadi tidak ada kewenangan baru.
    [HttpGet("encounters/{encounterId:guid}/payment-history")]
    [AccessAction("Read", "Read Encounter Payment History", AccessType = AccessTypes.Read, SortOrder = 24)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<EncounterPaymentHistoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GetEncounterPaymentHistory(Guid encounterId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _encounterPaymentHistoryService.GetAsync(encounterId, cancellationToken);
            if (result is null)
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Kunjungan tidak ditemukan."));

            return Ok(ApiResponse<EncounterPaymentHistoryResponse>.Ok(
                result, "Riwayat pembayaran kunjungan berhasil diambil."));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    // Halaman "Invoice & Billing Kasir" (Cashier Overview): ringkasan operasional kasir terpadu
    // yang menggabungkan status tagihan, tanggal bayar terakhir, sisa tagihan, info & status deposit,
    // serta umur tagihan dan reminder dalam satu baris per invoice/kunjungan.
    [HttpGet("cashier-overview")]
    [AccessAction("Read", "Read Cashier Billing Overview", AccessType = AccessTypes.Read, SortOrder = 17)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<CashierBillingInvoiceListItemResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCashierOverview(
        [FromQuery] CashierBillingInvoiceQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetCashierOverviewAsync(request, cancellationToken);
            return Ok(ApiResponse<PagedResult<CashierBillingInvoiceListItemResponse>>.Ok(
                result, "Daftar invoice & billing kasir berhasil diambil."));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    // Aksi kasir: Kirim pengingat pembayaran ke pasien (WhatsApp/Chat).
    // Memeriksa bahwa tagihan belum lunas, mencatat entri audit BilPaymentReminder,
    // dan secara transparan melaporkan batasan penyedia gateway (tanpa memalsukan status pengiriman).
    [HttpPost("{id:guid}/reminders")]
    [AccessAction("Create", "Send Billing Payment Reminder", AccessType = AccessTypes.Create, SortOrder = 18)]
    [AccessPermission("BillingInvoice", "Create")]
    [ProducesResponseType(typeof(ApiResponse<SendPaymentReminderResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SendReminder(
        Guid id,
        [FromBody] SendPaymentReminderRequest? request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _reminderService.SendReminderAsync(
                id, request, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<SendPaymentReminderResponse>.Ok(
                result, result.Message));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    /// <summary>
    /// Antrean invoice "perlu diperiksa" — BE-RWI-155, kontrak integrasi-billing 1.1.0 API 3.9.
    /// Invoice di sini tidak dapat difinalkan sebelum pemeriksaannya diselesaikan (BIL-FIN-020).
    /// </summary>
    [HttpGet("review-queue")]
    [AccessAction("Read", "Read Billing Invoice Review Queue", AccessType = AccessTypes.Read, SortOrder = 19)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<InvoiceReviewItemResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReviewQueue(
        [FromQuery] InvoiceReviewQueueQuery request, CancellationToken cancellationToken)
    {
        var result = await _service.GetReviewQueueAsync(request, cancellationToken);
        return Ok(ApiResponse<PagedResult<InvoiceReviewItemResponse>>.Ok(
            result, "Antrean invoice perlu diperiksa berhasil diambil."));
    }

    /// <summary>
    /// Kasir menyatakan pemeriksaan invoice selesai setelah membatalkan baris biaya kamar yang dobel.
    /// </summary>
    [HttpPost("{id:guid}/review-resolution")]
    [AccessAction("Update", "Resolve Billing Invoice Review", AccessType = AccessTypes.Update, SortOrder = 20)]
    [AccessPermission("BillingInvoice", "Update")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ResolveReview(
        Guid id,
        [FromBody] ResolveInvoiceReviewRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.ResolveReviewAsync(id, request, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<InvoiceDetailResponse>.Ok(result, "Pemeriksaan invoice berhasil diselesaikan."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingInvoiceConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingInvoiceReviewException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message, new { exception.Code }));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    [HttpGet("{id:guid}")]
    [AccessAction("Read", "Read Billing Invoice Detail", AccessType = AccessTypes.Read, SortOrder = 2)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDetailResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDetail(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(ApiResponse<InvoiceDetailResponse>.Ok(await _service.GetDetailAsync(id, cancellationToken), "Detail invoice Billing berhasil diambil."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
    }

    // FIN Fase 4 / BIL-BE-06: basis jumlah + pemeriksaan invarian versi kalkulasi berlaku. Baca saja; izin dipakai ulang.
    [HttpGet("{id:guid}/financial-basis")]
    [AccessAction("Read", "Read Billing Financial Basis", AccessType = AccessTypes.Read, SortOrder = 28)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceFinancialBasisResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFinancialBasis(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(ApiResponse<InvoiceFinancialBasisResponse>.Ok(
                await _service.GetFinancialBasisAsync(id, cancellationToken), "Basis jumlah invoice berhasil diambil."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
    }

    [HttpGet("{id:guid}/payment-preview")]
    [AccessAction("Read", "Read Billing Payment Preview", AccessType = AccessTypes.Read, SortOrder = 21)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PaymentPreviewResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaymentPreview(
        Guid id,
        [FromQuery] string? paymentMethod,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetPaymentPreviewAsync(id, paymentMethod, cancellationToken);
            return Ok(ApiResponse<PaymentPreviewResponse>.Ok(result, "Preview pembayaran berhasil diambil."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    [HttpPost("from-source")]
    [AccessAction("Create", "Create or Update Charge From Source", AccessType = AccessTypes.Create, SortOrder = 3)]
    [AccessPermission("BillingInvoice", "Create")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDetailResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> FromSource(
        [FromHeader(Name = "Idempotency-Key")] Guid idempotencyKey,
        [FromBody] UpsertChargeRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.UpsertManualChargeAsync(request, idempotencyKey, CurrentUserId(), cancellationToken);
            var message = result.IsReplay ? "Charge sudah diproses; hasil sebelumnya dikembalikan." : "Charge berhasil dicatat pada invoice Billing.";
            return Ok(ApiResponse<InvoiceDetailResponse>.Ok(result, message));
        }
        catch (BillingManualClinicalSourceException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message,
                new { Code = BillingManualClinicalSourceException.Code }));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingInvoiceConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    [HttpPost("{id:guid}/recalculate")]
    [AccessAction("Update", "Recalculate Billing Invoice", AccessType = AccessTypes.Update, SortOrder = 4)]
    [AccessPermission("BillingInvoice", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CalculationResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Recalculate(
        Guid id,
        [FromBody] RecalculateInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _calculationService.RecalculateAsync(
                id, request, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<CalculationResponse>.Ok(
                result, "Versi kalkulasi invoice berhasil dibuat."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingCalculationConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingCalculationValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    // Rekap tagihan satu kunjungan per kategori biaya. Angkanya dihitung backend dari mesin
    // kalkulasi yang sama dengan Menu Pembayaran, bukan dijumlah ulang di client.
    [HttpGet("encounters/{encounterId:guid}/charge-summary")]
    [AccessAction("Read", "Read Encounter Charge Summary", AccessType = AccessTypes.Read, SortOrder = 12)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<EncounterChargeSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetChargeSummaryByEncounter(
        Guid encounterId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetChargeSummaryByEncounterAsync(
                encounterId, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<EncounterChargeSummaryResponse>.Ok(
                result, "Rekap tagihan kunjungan berhasil diambil."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
        catch (BillingCalculationValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    // Harga dan deskripsi ditentukan server dari MstTariff - klien hanya mengirim TariffId dan
    // kuantitas, tidak bisa memanipulasi harga seperti pada biaya lain-lain bebas (other-charges).
    [HttpPost("catalog-charges")]
    [AccessAction("Create", "Add Billing Catalog Charge", AccessType = AccessTypes.Create, SortOrder = 13)]
    [AccessPermission("BillingInvoice", "Create")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDetailResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddCatalogCharge(
        [FromBody] AddCatalogChargeRequest request,
        [FromHeader(Name = "Idempotency-Key")] Guid idempotencyKey,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.AddCatalogChargeAsync(
                request, idempotencyKey, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<InvoiceDetailResponse>.Ok(
                result, "Item tarif berhasil ditambahkan."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingInvoiceConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    // Preview advisory, read-only: TIDAK menambah baris tagihan. Angka final tetap ditentukan
    // saat kalkulasi invoice sungguhan (lihat catatan pada CatalogChargeCoveragePreviewResponse).
    [HttpGet("catalog-charges/coverage-preview")]
    [AccessAction("Read", "Preview Catalog Charge Coverage", AccessType = AccessTypes.Read, SortOrder = 14)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<CatalogChargeCoveragePreviewResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCatalogChargeCoveragePreview(
        [FromQuery] Guid encounterId,
        [FromQuery] Guid tariffId,
        [FromQuery] decimal quantity,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetCatalogChargeCoveragePreviewAsync(
                encounterId, tariffId, quantity <= 0 ? 1 : quantity, cancellationToken);
            return Ok(ApiResponse<CatalogChargeCoveragePreviewResponse>.Ok(
                result, "Preview coverage tarif berhasil diambil."));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    // Biaya Ambulans: pilihan layar (jenis layanan, kategori jarak, tarif aktif dari Master Tarif). Baca-saja.
    [HttpGet("ambulance-charges/options")]
    [AccessAction("Read", "Read Billing Ambulance Charge Options", AccessType = AccessTypes.Read, SortOrder = 25)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<AmbulanceChargeOptionsResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAmbulanceChargeOptions(
        [FromQuery] Guid? encounterId,
        CancellationToken cancellationToken)
    {
        // encounterId opsional: dengan kunjungan, tiap tarif membawa keputusan harga backend (tarif RS vs harga kontrak
        // penanggung kunjungan). Penanggung selalu dibaca dari kunjungan, tidak pernah dari klien.
        var result = await _ambulanceChargeService.GetOptionsAsync(encounterId, cancellationToken);
        return Ok(ApiResponse<AmbulanceChargeOptionsResponse>.Ok(
            result, "Pilihan biaya ambulans berhasil diambil."));
    }

    // Riwayat perjalanan ambulans pada satu kunjungan (termasuk yang sudah dibatalkan).
    [HttpGet("ambulance-charges")]
    [AccessAction("Read", "Read Billing Ambulance Trips", AccessType = AccessTypes.Read, SortOrder = 26)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<AmbulanceTripResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAmbulanceTrips(
        [FromQuery] Guid encounterId,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _ambulanceChargeService.GetTripsAsync(encounterId, cancellationToken);
            return Ok(ApiResponse<IReadOnlyList<AmbulanceTripResponse>>.Ok(
                result, "Riwayat perjalanan ambulans berhasil diambil."));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    // Harga ditentukan server dari MstTariff; klien mengirim TariffId + data perjalanan. Satu perjalanan = satu item
    // invoice (tidak digabung menjadi quantity). Idempotency-Key wajib: submit ulang mengembalikan hasil yang sama.
    [HttpPost("ambulance-charges")]
    [AccessAction("Create", "Add Billing Ambulance Charge", AccessType = AccessTypes.Create, SortOrder = 27)]
    [AccessPermission("BillingInvoice", "Create")]
    [ProducesResponseType(typeof(ApiResponse<AddAmbulanceChargeResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddAmbulanceCharge(
        [FromBody] AddAmbulanceChargeRequest request,
        [FromHeader(Name = "Idempotency-Key")] Guid idempotencyKey,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _ambulanceChargeService.AddAsync(
                request, idempotencyKey, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<AddAmbulanceChargeResponse>.Ok(
                result, "Biaya ambulans berhasil ditambahkan."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingInvoiceConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    [HttpGet("other-charge-types")]
    [AccessAction("Read", "Read Other Charge Type", AccessType = AccessTypes.Read, SortOrder = 10)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<List<OtherChargeTypeOptionResponse>>), StatusCodes.Status200OK)]
    public IActionResult GetOtherChargeTypes() =>
        Ok(ApiResponse<List<OtherChargeTypeOptionResponse>>.Ok(
            BillingInvoiceService.GetOtherChargeTypeOptions(),
            "Jenis biaya lain-lain berhasil diambil."));

    // Kasir tidak mengirim Id kategori billing: backend menetapkannya ke "Biaya Lain-Lain".
    [HttpPost("other-charges")]
    [AccessAction("Create", "Add Billing Other Charge", AccessType = AccessTypes.Create, SortOrder = 11)]
    [AccessPermission("BillingInvoice", "Create")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDetailResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> AddOtherCharge(
        [FromBody] AddOtherChargeRequest request,
        [FromHeader(Name = "Idempotency-Key")] Guid idempotencyKey,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.AddOtherChargeAsync(
                request, idempotencyKey, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<InvoiceDetailResponse>.Ok(
                result, "Biaya lain-lain berhasil ditambahkan."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingInvoiceConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    [HttpGet("encounter-options")]
    [AccessAction("Read", "Read Active Encounter Option", AccessType = AccessTypes.Read, SortOrder = 9)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<List<ActiveEncounterOptionResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetActiveEncounterOptions(
        [FromQuery] string? search,
        [FromQuery] int limit,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetActiveEncounterOptionsAsync(
            search, limit <= 0 ? 25 : limit, cancellationToken);
        return Ok(ApiResponse<List<ActiveEncounterOptionResponse>>.Ok(
            result, "Daftar kunjungan aktif berhasil diambil."));
    }

    // Kalkulasi tampilan: tidak menulis versi baru. Menu Pembayaran memanggilnya saat halaman
    // dibuka supaya angka selalu segar tanpa melahirkan baris BilCalculationVersion tiap kunjungan.
    [HttpGet("{id:guid}/calculation-preview")]
    [AccessAction("Read", "Preview Billing Calculation", AccessType = AccessTypes.Read, SortOrder = 8)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<CalculationResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> PreviewCalculation(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _calculationService.PreviewCalculationAsync(
                id, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<CalculationResponse>.Ok(
                result, "Pratinjau kalkulasi invoice berhasil dihitung."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingCalculationValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    // BKC-DEC-065-069: lembar dokumen murni baca, disusun dari mesin kalkulasi yang sama dengan
    // Menu Pembayaran. Kunjungan tunai/penjamin perusahaan/tanpa data penjamin bukan galat -
    // seluruhnya 200 dengan isPrintable=false beserta warnings (BKC-DES-008), lihat service.
    // SortOrder 15: rencana desain menyebut 9, tetapi nomor itu sudah dipakai
    // GetActiveEncounterOptions sejak amendment 2 September 2026 - 14 adalah nomor tertinggi yang
    // sudah dipakai controller ini (coverage-preview), sehingga endpoint ini melanjutkan ke 15.
    [HttpGet("{id:guid}/insurance-invoice-document")]
    [AccessAction("Read", "Read Insurance Invoice Document", AccessType = AccessTypes.Read, SortOrder = 15)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<InsuranceInvoiceDocumentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetInsuranceInvoiceDocument(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _insuranceInvoiceDocumentService.GetDocumentAsync(
                id, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<InsuranceInvoiceDocumentResponse>.Ok(
                result, "Dokumen Invoice Asuransi berhasil disusun."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingCalculationValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    [HttpPost("{id:guid}/items/{itemId:guid}/void")]
    [AccessAction("Update", "Void Eligible Billing Invoice Item", AccessType = AccessTypes.Update, SortOrder = 7)]
    [AccessPermission("BillingInvoice", "Update")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceDetailResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> VoidItem(
        Guid id,
        Guid itemId,
        [FromHeader(Name = "Idempotency-Key")] Guid idempotencyKey,
        [FromBody] VoidInvoiceItemRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.VoidItemAsync(
                id, itemId, request, idempotencyKey, CurrentUserId(), cancellationToken);
            var message = result.IsReplay
                ? "Pembatalan item sudah diproses; hasil sebelumnya dikembalikan."
                : "Item invoice berhasil dibatalkan dan versi kalkulasi baru dibuat.";
            return Ok(ApiResponse<InvoiceDetailResponse>.Ok(result, message));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingInvoiceConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingInvoiceValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    [HttpPost("{id:guid}/discounts")]
    [AccessAction("Create", "Apply Billing Discount", AccessType = AccessTypes.Create, SortOrder = 5)]
    [AccessPermission("BillingDiscount", "Create")]
    [ProducesResponseType(typeof(ApiResponse<DiscountResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> ApplyDiscount(
        Guid id,
        [FromBody] ApplyDiscountRequest request,
        CancellationToken cancellationToken) =>
        ExecuteDiscountCommandAsync(() => _discountService.ApplyAsync(
            id, request, CurrentUserId(), cancellationToken), "Diskon berhasil diterapkan pada invoice.");

    [HttpPost("{id:guid}/discounts/{discountId:guid}/approve")]
    [AccessAction("Approve", "Approve Own Doctor Discount", AccessType = AccessTypes.Update, SortOrder = 6)]
    [AccessPermission("BillingDoctorDiscount", "Approve")]
    [ProducesResponseType(typeof(ApiResponse<DiscountResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> ApproveDoctorDiscount(
        Guid id,
        Guid discountId,
        [FromBody] ApproveDiscountRequest request,
        CancellationToken cancellationToken) =>
        ExecuteDiscountCommandAsync(() => _discountService.ApproveDoctorAsync(
            id, discountId, request, CurrentUserId(), cancellationToken), "Diskon jasa dokter berhasil disetujui.");

    // K-19: dokter pemilik layanan menyatakan porsi diskon item yang ia tanggung. Memakai hak akses persetujuan diskon
    // dokter yang sudah ada, karena tindakannya sama-sama persetujuan dokter atas beban pada jasanya.
    [HttpPost("{id:guid}/discounts/{discountId:guid}/doctor-portion")]
    [AccessAction("Approve", "Approve Own Doctor Discount", AccessType = AccessTypes.Update, SortOrder = 6)]
    [AccessPermission("BillingDoctorDiscount", "Approve")]
    [ProducesResponseType(typeof(ApiResponse<DiscountResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> SetDiscountDoctorPortion(
        Guid id,
        Guid discountId,
        [FromBody] SetDiscountDoctorPortionRequest request,
        CancellationToken cancellationToken) =>
        ExecuteDiscountCommandAsync(() => _discountService.SetDoctorPortionAsync(
            id, discountId, request, CurrentUserId(), cancellationToken),
            "Porsi dokter pada diskon berhasil dicatat.");

    [HttpPost("{id:guid}/discounts/{discountId:guid}/cancel")]
    [AccessAction("Update", "Cancel Billing Discount", AccessType = AccessTypes.Update, SortOrder = 8)]
    [AccessPermission("BillingDiscount", "Update")]
    [ProducesResponseType(typeof(ApiResponse<DiscountResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> CancelDiscount(
        Guid id,
        Guid discountId,
        [FromBody] CancelDiscountRequest? request,
        CancellationToken cancellationToken) =>
        ExecuteDiscountCommandAsync(() => _discountService.CancelAsync(
            id, discountId, request ?? new CancelDiscountRequest(), CurrentUserId(), cancellationToken),
            "Penerapan diskon/voucher berhasil dibatalkan.");

    [HttpDelete("{id:guid}/discounts/{discountId:guid}")]
    [AccessAction("Delete", "Delete Billing Discount", AccessType = AccessTypes.Delete, SortOrder = 9)]
    [AccessPermission("BillingDiscount", "Delete")]
    [ProducesResponseType(typeof(ApiResponse<DiscountResponse>), StatusCodes.Status200OK)]
    public Task<IActionResult> DeleteDiscount(
        Guid id,
        Guid discountId,
        [FromQuery] Guid? expectedRowVersion,
        CancellationToken cancellationToken) =>
        ExecuteDiscountCommandAsync(() => _discountService.CancelAsync(
            id, discountId, new CancelDiscountRequest { ExpectedRowVersion = expectedRowVersion ?? Guid.Empty }, CurrentUserId(), cancellationToken),
            "Penerapan diskon/voucher berhasil dibatalkan.");

    // Antrean approval milik dokter yang login - dipakai layar "Persetujuan Diskon Dokter" yang
    // berdiri sendiri, supaya dokter tidak perlu masuk Menu Pembayaran milik kasir untuk
    // menyetujui. Kepemilikan disaring di service dari DPJP encounter, bukan dari query client.
    [HttpGet("doctor-discounts/pending")]
    [AccessAction("Read", "Read Pending Doctor Discount Approval", AccessType = AccessTypes.Read, SortOrder = 7)]
    [AccessPermission("BillingDoctorDiscount", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<DoctorDiscountApprovalResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPendingDoctorDiscounts(
        [FromQuery] DoctorDiscountApprovalQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _discountService.GetPendingDoctorApprovalsAsync(
            request, CurrentUserId(), cancellationToken);
        return Ok(ApiResponse<PagedResult<DoctorDiscountApprovalResponse>>.Ok(
            result, "Antrean approval diskon jasa dokter berhasil diambil."));
    }

    /// <summary>
    /// Memuat seluruh bahan layar Edit Tagihan dalam satu panggilan gabungan (BE-BKC-047, MPY-DES-015, BIL-API-1.0).
    /// </summary>
    [HttpGet("{id:guid}/edit-context")]
    [AccessAction("Read", "Read Invoice Edit Context", AccessType = AccessTypes.Read, SortOrder = 18)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceEditContextResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEditContext(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _payerEditService.GetEditContextAsync(id, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<InvoiceEditContextResponse>.Ok(result, "Konteks layar edit tagihan berhasil diambil."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
    }

    /// <summary>
    /// Menghitung pratinjau perbandingan perhitungan antara payer yang sedang berlaku dengan payer kandidat
    /// tanpa efek samping apa pun (BE-BKC-047, MPY-DES-005, BIL-API-1.0).
    /// </summary>
    [HttpPost("{id:guid}/payer-comparison-preview")]
    [AccessAction("Read", "Read Payer Comparison Preview", AccessType = AccessTypes.Read, SortOrder = 19)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<PayerComparisonPreviewResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> PreviewPayerComparison(
        Guid id,
        [FromBody] PayerComparisonPreviewRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _payerEditService.PreviewPayerComparisonAsync(id, request, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<PayerComparisonPreviewResponse>.Ok(result, "Pratinjau perbandingan penanggung berhasil diambil."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingPayerEditBadRequestException exception)
        {
            return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, exception.Message));
        }
        catch (BillingPayerEditValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    /// <summary>
    /// Mengganti sumber pembayaran / penanggung kunjungan yang berlaku dan menghitung ulang tagihan secara atomik
    /// (BE-BKC-047, MPY-DES-001, MPY-DES-003, MPY-DES-009, MPY-DES-016, BIL-API-1.0).
    /// </summary>
    [HttpPut("{id:guid}/payment-source")]
    [AccessAction("Update", "Update Invoice Payment Source", AccessType = AccessTypes.Update, SortOrder = 20)]
    [AccessPermission("BillingInvoice", "Update")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceEditResultResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SwitchPaymentSource(
        Guid id,
        [FromBody] SwitchPaymentSourceRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _payerEditService.SwitchPaymentSourceAsync(
                id, request, CurrentUserId(), idempotencyKey, cancellationToken);
            return Ok(ApiResponse<InvoiceEditResultResponse>.Ok(result, "Penanggung kunjungan berhasil diubah dan tagihan telah dihitung ulang."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingPayerEditBadRequestException exception)
        {
            return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, exception.Message));
        }
        catch (BillingPayerEditConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingPayerEditValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
        catch (BillingCalculationConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingCalculationValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    /// <summary>
    /// Mengubah penanggung beberapa baris biaya sekaligus dan menghitung ulang tagihan secara atomik
    /// (BE-BKC-048, MPY-DES-008, MPY-DEC-004, BIL-API-1.0).
    /// </summary>
    [HttpPut("{id:guid}/item-payer-assignments")]
    [AccessAction("Update", "Update Invoice Item Payer Assignments", AccessType = AccessTypes.Update, SortOrder = 21)]
    [AccessPermission("BillingInvoice", "Update")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceEditResultResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateItemPayerAssignments(
        Guid id,
        [FromBody] UpdateItemPayerAssignmentsRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _payerEditService.UpdateItemPayerAssignmentsAsync(
                id, request, CurrentUserId(), idempotencyKey, cancellationToken);
            return Ok(ApiResponse<InvoiceEditResultResponse>.Ok(result, "Penanggung baris biaya berhasil diperbarui dan tagihan telah dihitung ulang."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingPayerEditBadRequestException exception)
        {
            return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, exception.Message));
        }
        catch (BillingPayerEditConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingPayerEditValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
        catch (BillingCalculationConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingCalculationValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    /// <summary>
    /// Mengatur disposisi penebusan obat tagihan (ALL_REDEEMED, PARTIAL_REDEEMED, NOT_REDEEMED)
    /// dan menghitung ulang tagihan secara atomik (BE-BKC-049, MPY-DES-010, MPY-DEC-009, BIL-API-1.0).
    /// </summary>
    [HttpPut("{id:guid}/drug-billing-disposition")]
    [AccessAction("Update", "Update Invoice Drug Billing Disposition", AccessType = AccessTypes.Update, SortOrder = 22)]
    [AccessPermission("BillingInvoice", "Update")]
    [ProducesResponseType(typeof(ApiResponse<InvoiceEditResultResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateDrugBillingDisposition(
        Guid id,
        [FromBody] UpdateDrugBillingDispositionRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _payerEditService.UpdateDrugBillingDispositionAsync(
                id, request, CurrentUserId(), idempotencyKey, cancellationToken);
            return Ok(ApiResponse<InvoiceEditResultResponse>.Ok(result, "Disposisi penebusan obat berhasil diperbarui dan tagihan telah dihitung ulang."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingPayerEditBadRequestException exception)
        {
            return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, exception.Message));
        }
        catch (BillingPayerEditConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingPayerEditValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
        catch (BillingCalculationConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingCalculationValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    // MPY-DEC-006 / MPY-DES-013 / CAP-38: lembar dokumen tagihan penjamin perusahaan (Company Guarantor Invoice).
    // Murni baca, disusun dari mesin kalkulasi yang sama dengan Menu Pembayaran / Invoice Asuransi.
    // Kunjungan tunai/asuransi pribadi/tanpa data penjamin bukan galat - seluruhnya 200 dengan isPrintable=false
    // beserta warnings (BKC-DES-008, MPY-DES-013).
    // Hak akses BillingInvoice:Read dipakai ulang (MPY-DEC-006, CAP-38).
    [HttpGet("{id:guid}/company-guarantor-invoice-document")]
    [AccessAction("Read", "Read Company Guarantor Invoice Document", AccessType = AccessTypes.Read, SortOrder = 23)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<CompanyGuarantorInvoiceDocumentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GetCompanyGuarantorInvoiceDocument(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _companyGuarantorInvoiceDocumentService.GetDocumentAsync(
                id, CurrentUserId(), cancellationToken);
            return Ok(ApiResponse<CompanyGuarantorInvoiceDocumentResponse>.Ok(
                result, "Dokumen Tagihan Penjamin Perusahaan berhasil disusun."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingCalculationValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    private async Task<IActionResult> ExecuteDiscountCommandAsync(
        Func<Task<DiscountResponse>> command,
        string successMessage)
    {
        try
        {
            return Ok(ApiResponse<DiscountResponse>.Ok(await command(), successMessage));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingDiscountForbiddenException exception)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                ApiResponse<object>.Fail(StatusCodes.Status403Forbidden, exception.Message));
        }
        catch (BillingDiscountConflictException exception)
        {
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message));
        }
        catch (BillingDiscountValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }

    private Guid CurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("user_id");
        return Guid.TryParse(value, out var userId) ? userId : Guid.Empty;
    }

    // =========================================================================
    // REVISI REQUIREMENT: CATATAN PENTING, REFUND DUA KATEGORI, DAN AKSI RIWAYAT PEMBAYARAN
    // =========================================================================

    [HttpGet("{id:guid}/important-notes")]
    [HttpGet("{id:guid}/patient-journey-notes")]
    [AccessAction("ReadNotes", "Read Patient Journey Notes", AccessType = AccessTypes.Read, SortOrder = 19)]
    [AccessPermission("BillingInvoice", "Read")]
    [ProducesResponseType(typeof(ApiResponse<List<PatientJourneyNoteResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPatientJourneyNotes(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _service.GetPatientJourneyNotesAsync(id, cancellationToken);
            return Ok(ApiResponse<List<PatientJourneyNoteResponse>>.Ok(result, "Catatan perjalanan pasien berhasil diambil."));
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
    }

    // QBE-AUTH-001 (perbaikan verifier otorisasi, 25 September 2026): GetRefundableItems,
    // GetRemainingDeposit, dan CreateRefund (route "{id:guid}/refunds") dipindahkan ke
    // BillingFinancialExceptionsController (lihat method *FromInvoice di sana) - resource
    // "BillingRefund" HARUS terdaftar tepat pada satu module (invarian verifier #3), dan
    // BillingFinancialExceptionsController/HEALTH_SERVICE_BILLING_MANAGEMENT_BILLING_FINANCIAL_EXCEPTION
    // adalah pemilik kanonik resource ini. Rute lama dipertahankan persis via HttpGet/HttpPost
    // absolut di controller tujuan sehingga frontend TIDAK berubah. CreateAdjustment (route
    // "{id:guid}/adjustments") dan CreateWriteOff (route "{id:guid}/write-offs") DIHAPUS, bukan
    // dipindah - dikonfirmasi tidak dipanggil satu pun caller frontend (frontend memakai
    // "/financial-exceptions/adjustments" dan ".../write-offs" milik
    [HttpPost("{id:guid}/complete")]
    [AccessAction("Update", "Complete Billing Invoice Without Patient Payment", AccessType = AccessTypes.Update, SortOrder = 20)]
    [AccessPermission("BillingInvoice", "Update")]
    [ProducesResponseType(typeof(ApiResponse<CompleteInvoiceResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<CompleteInvoiceResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<FinalizationPreviewResponse>), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete(
        Guid id,
        [FromHeader(Name = "Idempotency-Key")] Guid idempotencyKey,
        [FromBody] CompleteInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _finalizationService.CompleteInvoiceWithoutPatientPaymentAsync(
                id, request, idempotencyKey, CurrentUserId(), cancellationToken);
            var statusCode = result.IsReplay
                ? StatusCodes.Status200OK
                : StatusCodes.Status201Created;
            return StatusCode(statusCode, new ApiResponse<CompleteInvoiceResponse>
            {
                Success = true,
                StatusCode = statusCode,
                Message = result.IsReplay
                    ? "Penyelesaian invoice sudah diproses; hasil sebelumnya dikembalikan."
                    : "Invoice berhasil diselesaikan tanpa pembayaran pasien (ditanggung penuh penjamin).",
                Data = result
            });
        }
        catch (BillingFinalizationBlockedException exception)
        {
            return UnprocessableEntity(new ApiResponse<FinalizationPreviewResponse>
            {
                Success = false,
                StatusCode = StatusCodes.Status422UnprocessableEntity,
                Message = exception.Message,
                Data = exception.Checklist
            });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, exception.Message));
        }
        catch (BillingFinalizationConflictException exception)
        {
            object? errors = null;
            if (!string.IsNullOrEmpty(exception.Code))
            {
                errors = new[]
                {
                    new
                    {
                        code = exception.Code,
                        currentRowVersion = exception.CurrentRowVersion
                    }
                };
            }
            return Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, exception.Message, errors));
        }
        catch (BillingFinalizationValidationException exception)
        {
            return UnprocessableEntity(ApiResponse<object>.Fail(
                StatusCodes.Status422UnprocessableEntity, exception.Message));
        }
    }
}

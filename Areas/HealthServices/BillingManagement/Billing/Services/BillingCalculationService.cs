using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.MasterData.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using System.Data;
using System.Text.Json;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;

public interface IBillingCalculationService
{
    Task<CalculationResponse> RecalculateAsync(
        Guid invoiceId,
        RecalculateInvoiceRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken);
}

public class BillingCalculationService : IBillingCalculationService
{
    private const string LogCategory = "HealthServices.BillingManagement.Billing";
    private static readonly JsonSerializerOptions SnapshotJsonOptions = new(JsonSerializerDefaults.Web);

    private readonly ApplicationDbContext _dbContext;
    private readonly IBillingCoverageAdapter _coverageAdapter;
    private readonly BillingAllocationService _allocationService;
    private readonly LoggerService _loggerService;
    private readonly IAdministrationFeeCalculationService _adminFeeCalculationService;

    public BillingCalculationService(
        ApplicationDbContext dbContext,
        IBillingCoverageAdapter coverageAdapter,
        BillingAllocationService allocationService,
        LoggerService loggerService,
        IAdministrationFeeCalculationService? adminFeeCalculationService = null)
    {
        _dbContext = dbContext;
        _coverageAdapter = coverageAdapter;
        _allocationService = allocationService;
        _loggerService = loggerService;
        _adminFeeCalculationService = adminFeeCalculationService ?? new AdministrationFeeCalculationService(dbContext);
    }

    public virtual Task<CalculationResponse> RecalculateAsync(
        Guid invoiceId,
        RecalculateInvoiceRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken) =>
        CalculateAsync(invoiceId, request, actorUserId, persist: true, cancellationToken);

    /// <summary>
    /// Menghitung invoice tanpa menyimpan apa pun: tidak ada baris BilCalculationVersion baru,
    /// RowVersion invoice tidak berubah, dan tidak ada audit.
    ///
    /// Dipakai Menu Pembayaran saat halaman dibuka. Membuka halaman bukan peristiwa bisnis, jadi
    /// tidak layak melahirkan versi kalkulasi; versi yang tersimpan hanya lahir saat kasir benar-
    /// benar memulai pembayaran. Angka dari sini murni untuk ditampilkan.
    /// </summary>
    public async Task<CalculationResponse> PreviewCalculationAsync(
        Guid invoiceId,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        var invoice = await _dbContext.BilInvoices.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == invoiceId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Invoice Billing tidak ditemukan.");

        // Invoice FINAL/CLOSED/dst.: kalkulasinya terkunci. Membuka halamannya (Pembayaran, Detail, Dokumen Kasir) bukan
        // permintaan menghitung ulang, jadi pratinjau di sini = versi kalkulasi TERSIMPAN yang berlaku, murni baca. Sebelumnya
        // CalculateAsync melempar "Hanya invoice OPEN yang dapat dihitung ulang." dan layar menampilkannya sebagai galat
        // walau pengguna tidak meminta hitung ulang. Menghitung ulang sungguhan tetap hanya untuk invoice OPEN.
        if (invoice.Status != BillingInvoiceStatuses.Open)
        {
            var stored = await _dbContext.BilCalculationVersions.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.InvoiceId == invoiceId && !x.IsDelete
                        && x.VersionNo == invoice.CurrentCalculationVersion, cancellationToken)
                ?? await _dbContext.BilCalculationVersions.AsNoTracking()
                    .Where(x => x.InvoiceId == invoiceId && !x.IsDelete)
                    .OrderByDescending(x => x.VersionNo)
                    .FirstOrDefaultAsync(cancellationToken)
                ?? throw new BillingCalculationValidationException("Invoice belum memiliki hasil perhitungan tersimpan.");

            var storedFunds = await GetInvoicePaymentPositionAsync(invoiceId, stored.PatientAmount, cancellationToken);
            return MapResponse(stored, invoice.RowVersion, storedFunds.PaidAmount, storedFunds.RemainingAmount);
        }

        return await CalculateAsync(
            invoiceId,
            new RecalculateInvoiceRequest
            {
                ExpectedRowVersion = invoice.RowVersion,
                Reason = "Pratinjau kalkulasi (tidak disimpan).",
            },
            actorUserId,
            persist: false,
            cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Menghitung pratinjau kalkulasi tagihan dengan konteks payer kandidat eksplisit (BE-BKC-046, MPY-DES-005, CAP-34).
    /// Murni membaca data (100% read-only, AsNoTracking), TIDAK menyimpan versi kalkulasi baru,
    /// dan TIDAK mengubah versi baris (row version) maupun data penjamin persistent pada kunjungan.
    /// </summary>
    public async Task<CalculationResponse> PreviewCandidateCalculationAsync(
        Guid invoiceId,
        CandidatePayerContext candidatePayer,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        var invoice = await _dbContext.BilInvoices.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == invoiceId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Invoice Billing tidak ditemukan.");

        return await CalculateAsync(
            invoiceId,
            new RecalculateInvoiceRequest
            {
                ExpectedRowVersion = invoice.RowVersion,
                Reason = "Pratinjau kalkulasi payer kandidat (tidak disimpan).",
            },
            actorUserId,
            persist: false,
            cancellationToken: cancellationToken,
            candidatePayer: candidatePayer);
    }

    private async Task<CalculationResponse> CalculateAsync(
        Guid invoiceId,
        RecalculateInvoiceRequest request,
        Guid actorUserId,
        bool persist,
        CancellationToken cancellationToken,
        CandidatePayerContext? candidatePayer = null)
    {
        if (request.ExpectedRowVersion == Guid.Empty)
            throw new BillingCalculationValidationException("ExpectedRowVersion wajib diisi.");
        if (string.IsNullOrWhiteSpace(request.Reason))
            throw new BillingCalculationValidationException("Alasan perhitungan ulang wajib diisi.");

        var lockContext = await (
            from invoice in _dbContext.BilInvoices.AsNoTracking()
            join encounter in _dbContext.RegPatientEncounters.AsNoTracking()
                on invoice.EncounterId equals encounter.Id
            where invoice.Id == invoiceId && !invoice.IsDelete && !encounter.IsDelete && !encounter.IsCancel
            select new { invoice.EncounterId, encounter.PatientId, encounter.EncounterDate })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException("Invoice Billing atau encounter tidak ditemukan.");
        var lockedEffectiveAt = ToInstant(lockContext.EncounterDate);
        var lockedBusinessDate = AdministrationFeePolicyService.GetBusinessDate(lockedEffectiveAt);

        IDbContextTransaction? transaction = null;
        try
        {
            if (persist && _dbContext.Database.IsRelational() && _dbContext.Database.CurrentTransaction is null)
            {
                transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            }
            if (persist && _dbContext.Database.IsRelational())
            {
                await AcquireLockAsync($"BIL_CALCULATION_{invoiceId:N}", cancellationToken);
                await AcquireLockAsync($"BIL_ENCOUNTER_{lockContext.EncounterId:N}", cancellationToken);
                await AcquireLockAsync(
                    $"BIL_ADMIN_{lockContext.PatientId:N}_{lockedBusinessDate:yyyyMMdd}", cancellationToken);
            }

            var invoiceQuery = _dbContext.BilInvoices
                .Include(x => x.Items).ThenInclude(x => x.Category)
                // Tariff/Tariff.Drug: dibutuhkan BuildCoverageComponents untuk menurunkan
                // ProcedureId/DrugId/DrugCategoryId rujukan rule asuransi per item.
                .Include(x => x.Items).ThenInclude(x => x.Tariff).ThenInclude(x => x!.Drug)
                .Include(x => x.DiscountApplications).ThenInclude(x => x.DiscountPolicy);
            var invoice = await (persist ? invoiceQuery : invoiceQuery.AsNoTracking())
                .FirstOrDefaultAsync(x => x.Id == invoiceId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Invoice Billing tidak ditemukan.");
            if (invoice.Status != BillingInvoiceStatuses.Open)
                throw new BillingCalculationValidationException("Hanya invoice OPEN yang dapat dihitung ulang.");
            if (invoice.RowVersion != request.ExpectedRowVersion)
                throw new BillingCalculationConflictException("Data telah berubah. Muat ulang sebelum melanjutkan.");

            var encounter = await _dbContext.RegPatientEncounters.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == invoice.EncounterId && !x.IsDelete && !x.IsCancel, cancellationToken)
                ?? throw new KeyNotFoundException("Encounter invoice tidak ditemukan.");
            if (encounter.PatientId != lockContext.PatientId
                || AdministrationFeePolicyService.GetBusinessDate(ToInstant(encounter.EncounterDate)) != lockedBusinessDate)
                throw new BillingCalculationConflictException(
                    "Konteks pasien atau tanggal pelayanan berubah. Muat ulang sebelum melanjutkan.");
            // Disposisi penebusan obat (BE-BKC-049, MPY-DES-010, MPY-DEC-009):
            // Baris obat yang tidak ditebus (disposisi EXCLUDED) dikeluarkan dari nominal yang layak
            // dihitung sebelum mesin tanggungan dipanggil, sehingga tidak muncul sebagai porsi penjamin maupun pasien.
            var candidateItemIds = invoice.Items
                .Where(x => !x.IsDelete && x.Status != BillingInvoiceItemStatuses.Voided)
                .Select(x => x.Id)
                .ToList();

            var excludedDrugItemIds = await _dbContext.BilInvoiceItemBillingDispositions.AsNoTracking()
                .Where(x => candidateItemIds.Contains(x.InvoiceItemId) && x.IsActive && !x.IsDelete && x.Disposition == "EXCLUDED")
                .Select(x => x.InvoiceItemId)
                .ToListAsync(cancellationToken);
            var excludedDrugItemSet = new HashSet<Guid>(excludedDrugItemIds);

            var activeItems = invoice.Items
                .Where(x => !x.IsDelete && x.Status != BillingInvoiceItemStatuses.Voided && !excludedDrugItemSet.Contains(x.Id))
                .OrderBy(x => x.CreateDateTime)
                .ToList();

            var calculatedAt = DateTimeOffset.UtcNow;
            var effectiveAt = ToInstant(encounter.EncounterDate);
            // BE-RWI-155 / AC-RWF-013: tarif kamar dihitung lebih dulu supaya invoice RANAP yang
            // baru berisi tarif kamar (belum ada item layanan) tetap mendapat biaya administrasi.
            var roomCharge = invoice.ServiceType == AdministrationFeeServiceTypes.Ranap
                ? await CalculateRoomChargeAsync(invoice, calculatedAt, cancellationToken)
                : new RoomChargeCalculationResponse();
            var shouldCalculateAdminFee = activeItems.Count > 0
                || roomCharge.AppliedAmount > 0
                || invoice.ServiceType == AdministrationFeeServiceTypes.Ranap
                || invoice.ServiceType == AdministrationFeeServiceTypes.Rajal;

            var administrationFee = shouldCalculateAdminFee
                ? await CalculateAdministrationFeeAsync(
                    invoice, encounter, effectiveAt, activeItems, roomCharge.AppliedAmount, cancellationToken)
                : new AdministrationFeeCalculationResponse
                {
                    BusinessDate = AdministrationFeePolicyService.GetBusinessDate(effectiveAt)
                };
            var approvedDiscounts = invoice.DiscountApplications
                .Where(x => !x.IsDelete && x.ApprovalStatus == BillingDiscountApprovalStatuses.Approved)
                .OrderBy(x => x.CreateDateTime)
                .ThenBy(x => x.Id)
                .ToList();
            var itemResult = activeItems.Count == 0
                ? new ItemTaxResult([], [], [])
                : await CalculateItemsAndTaxesAsync(activeItems, approvedDiscounts, cancellationToken);

            var grossAmount = itemResult.Items.Sum(x => x.GrossAmount);
            var itemDiscount = itemResult.Items.Sum(x => x.ItemDiscount);

            // Bug fix (di luar roadmap, permintaan pengguna): PPN Indonesia hanya atas penyerahan
            // barang (obat-obatan/alkes) - jasa pelayanan kesehatan dikecualikan (Pasal 4A UU PPN).
            // Biaya admin dan room charge adalah jasa, jadi tidak lagi ikut basis pajak sama sekali;
            // ApplyInvoiceTax membatasi basisnya sendiri ke item berkategori Pharmacy/Drug/Consumable.
            //
            // Klarifikasi lanjutan pengguna: faktor penentunya BUKAN status coverage (dicover
            // asuransi vs mandiri/excess - keduanya SAMA-SAMA kena PPN untuk rawat jalan), tapi
            // rawat jalan vs rawat inap. Obat/Alkes rawat JALAN tetap kena PPN apa pun status
            // coverage-nya; obat/Alkes rawat INAP dibebaskan PPN sepenuhnya (bagian dari paket
            // layanan rawat inap yang sudah dibebaskan PPN sebagai jasa kesehatan).
            var isOutpatientForTax = invoice.ServiceType != AdministrationFeeServiceTypes.Ranap;
            var taxRule = await LoadInvoiceTaxRuleAsync(effectiveAt, cancellationToken);
            var taxResult = ApplyInvoiceTax(itemResult.Items, taxRule, isOutpatientForTax);
            var taxes = taxResult.Taxes;
            var taxAmount = taxes.Sum(x => x.TaxAmount);
            var roundingAmount = 0m;
            var eligibleAmount = grossAmount + administrationFee.AppliedAmount + roomCharge.AppliedAmount
                - itemDiscount + taxAmount + roundingAmount;
            if (eligibleAmount < 0)
                throw new BillingCalculationValidationException("Nilai akhir invoice tidak boleh negatif.");

            // Biaya administrasi bukan BilInvoiceItem, jadi tidak punya CategoryId snapshot sendiri
            // seperti item biasa. TariffCategoryId komponennya diturunkan dari kategori tarif yang
            // ditandai IsAdministrationFee, supaya rule ServiceCategory dapat menyasar Administration
            // secara spesifik tanpa ikut menutupi item generik lain yang juga jatuh ke ItemType
            // "ServiceCategory" (lihat CoverageItemType).
            Guid? administrationFeeCategoryId = null;
            if (administrationFee.AppliedAmount > 0)
            {
                administrationFeeCategoryId = await _dbContext.Set<MstTariffCategory>()
                    .AsNoTracking()
                    .Where(x => x.IsAdministrationFee && x.IsActive && !x.IsDelete)
                    .Select(x => (Guid?)x.Id)
                    .FirstOrDefaultAsync(cancellationToken);
            }

            var components = BuildCoverageComponents(
                activeItems, itemResult, taxResult, administrationFee, roomCharge, administrationFeeCategoryId);
            var coverage = await _coverageAdapter.ResolveAsync(
                new BillingCoverageContext(invoice.Id, invoice.EncounterId, calculatedAt, eligibleAmount, components, candidatePayer),
                cancellationToken);
            var coverageResult = ApplyCoverageWaterfall(eligibleAmount, components, coverage);

            // Bug fix (di luar roadmap, laporan pengguna): salin hasil waterfall PER KOMPONEN balik
            // ke masing-masing item/admin-fee/room-charge, supaya badge status per baris dan split
            // Subtotal/Pajak Mandiri-Asuransi di Menu Pembayaran eksak (bukan lagi memakai flag
            // Coverable tingkat kategori sebagai pendekatan). Komponen yang tidak muncul di
            // coverage.ComponentOutcomes (mis. jalur SelfPay) sengaja dibiarkan default 0/0 -
            // pemanggil menurunkan porsi Patient-nya sebagai (basis - Primary - Unresolved).
            var outcomeByComponent = coverage.ComponentOutcomes
                .ToDictionary(x => (x.ComponentId, x.ComponentType));
            foreach (var calcItem in itemResult.Items)
            {
                if (outcomeByComponent.TryGetValue((calcItem.InvoiceItemId, "ITEM"), out var itemOutcome))
                {
                    calcItem.ItemPrimaryAmount = itemOutcome.PrimaryAmount;
                    calcItem.ItemUnresolvedAmount = itemOutcome.UnresolvedAmount;
                    calcItem.ItemDataAnomalyAmount = itemOutcome.DataAnomalyAmount;
                    calcItem.ItemNonBillableResidualAmount = itemOutcome.NonBillableResidualAmount;
                    // Item non-coverable tidak masuk daftar outcome, jadi alasan di sini selalu milik
                    // penilaian penjamin; alasan "Pribadi/Tunai" sudah diisi CalculateItemsAndTaxesAsync.
                    calcItem.CoverageReason = itemOutcome.CoverageReason;
                }
                if (outcomeByComponent.TryGetValue((calcItem.InvoiceItemId, "TAX"), out var taxOutcome))
                {
                    calcItem.TaxPrimaryAmount = taxOutcome.PrimaryAmount;
                    calcItem.TaxUnresolvedAmount = taxOutcome.UnresolvedAmount;
                    calcItem.TaxDataAnomalyAmount = taxOutcome.DataAnomalyAmount;
                    calcItem.TaxNonBillableResidualAmount = taxOutcome.NonBillableResidualAmount;
                }
            }
            if (outcomeByComponent.TryGetValue(
                    (administrationFee.PolicyId ?? Guid.Empty, "ADMINISTRATION_FEE"), out var adminOutcome))
            {
                administrationFee.PrimaryAmount = adminOutcome.PrimaryAmount;
                administrationFee.UnresolvedAmount = adminOutcome.UnresolvedAmount;
                administrationFee.DataAnomalyAmount = adminOutcome.DataAnomalyAmount;
                administrationFee.NonBillableResidualAmount = adminOutcome.NonBillableResidualAmount;
            }
            if (outcomeByComponent.TryGetValue(
                    (roomCharge.PolicyId ?? Guid.Empty, "ROOM_CHARGE"), out var roomOutcome))
            {
                roomCharge.PrimaryAmount = roomOutcome.PrimaryAmount;
                roomCharge.UnresolvedAmount = roomOutcome.UnresolvedAmount;
                roomCharge.DataAnomalyAmount = roomOutcome.DataAnomalyAmount;
                roomCharge.NonBillableResidualAmount = roomOutcome.NonBillableResidualAmount;
            }

            var discountableItemIds = activeItems.Where(x => !x.Category.IsAdministrationFee)
                .Select(x => x.Id).ToHashSet();
            var patientPromos = ApplyPatientPromos(
                approvedDiscounts.Where(x => x.DiscountType == DiscountPolicyValues.PromoTotal),
                Math.Max(0, coverageResult.PatientAmount - administrationFee.AppliedAmount),
                itemResult.Items.Where(x => discountableItemIds.Contains(x.InvoiceItemId)).Sum(x => x.NetAmount)
                    + roomCharge.AppliedAmount);
            coverageResult.PatientAmount = Money(coverageResult.PatientAmount - patientPromos.TotalAmount);

            // BKC-DEC-119 / BKC-DES-085 (BE-BKC-084): Kredit administrasi rawat jalan asal pada tagihan rawat inap
            // Kredit dikurangkan dari porsi pasien SESUDAH promo, dibatasi porsi pasien (F19: porsi pasien tidak boleh negatif).
            // Yang terpakai disimpan di ReferredOutpatientAdminCreditAmount, sisanya di ReferredOutpatientAdminUnappliedCreditAmount.
            var totalReferredAdminCredit = administrationFee.ReferredOutpatientAdminOrigins.Sum(x => x.CreditAmount);
            var appliedReferredAdminCredit = 0m;
            var unappliedReferredAdminCredit = 0m;

            if (invoice.ServiceType == AdministrationFeeServiceTypes.Ranap && totalReferredAdminCredit > 0)
            {
                appliedReferredAdminCredit = Math.Min(coverageResult.PatientAmount, totalReferredAdminCredit);
                unappliedReferredAdminCredit = totalReferredAdminCredit - appliedReferredAdminCredit;
                coverageResult.PatientAmount = Money(coverageResult.PatientAmount - appliedReferredAdminCredit);
            }

            administrationFee.ReferredOutpatientAdminCreditedAmount = appliedReferredAdminCredit;
            administrationFee.ReferredOutpatientAdminUnappliedCreditAmount = unappliedReferredAdminCredit;

            // Pembulatan (keputusan pemilik Billing, 2 Desember 2026): dilakukan SESUDAH tagihan ditambah pajak (dan sesudah
            // promo serta kredit administrasi), sehingga yang dibulatkan KE ATAS ke rupiah penuh adalah total yang harus dibayar
            // pasien. Selisihnya menjadi RoundingAmount (bagian dari Total Tagihan) dan masuk PatientAmount, bukan lagi
            // penyesuaian terpisah saat pembayaran. Porsi penjamin tidak dibulatkan. Pembulatan saat pembayaran
            // (BillingPaymentRounding di Settlement/Invoice) tetap sebagai jaring pengaman untuk versi kalkulasi lama; untuk versi
            // baru nilainya sudah bulat sehingga selisihnya nol.
            if (coverageResult.PatientAmount > 0m)
            {
                roundingAmount = Money(BillingPaymentRounding.RoundUp(coverageResult.PatientAmount) - coverageResult.PatientAmount);
                coverageResult.PatientAmount = Money(coverageResult.PatientAmount + roundingAmount);
            }

            var totalDiscount = itemDiscount + patientPromos.TotalAmount;
            var appliedDiscounts = itemResult.Discounts.Concat(patientPromos.Discounts).ToList();
            if (persist)
            {
                foreach (var discount in appliedDiscounts)
                {
                    var application = approvedDiscounts.Single(x => x.Id == discount.DiscountApplicationId);
                    if (application.Amount == discount.AppliedAmount) continue;
                    application.Amount = discount.AppliedAmount;
                    // Dicap pada waktu hitung: IsCalculationCurrentAsync membandingkan perubahan diskon terakhir dengan
                    // CalculatedAt. Dengan UtcNow (selalu sesudah CalculatedAt, yang diambil di awal) versi yang baru
                    // saja disimpan sudah dianggap tertinggal — penyesuaian nominal oleh hitungan ini bukan perubahan
                    // yang terjadi SESUDAH hitungan.
                    application.UpdateDateTime = calculatedAt.UtcDateTime;
                    application.UpdateBy = actorUserId;
                }
            }

            var breakdown = new CalculationBreakdownResponse
            {
                ContractVersion = BillingCalculationContract.Version,
                PayerKind = coverageResult.PayerKind,
                AdministrationFee = administrationFee,
                RoomCharge = roomCharge,
                Items = itemResult.Items,
                Discounts = appliedDiscounts,
                Taxes = taxes,
                Coverage = coverageResult
            };

            var version = new BilCalculationVersion
            {
                InvoiceId = invoice.Id,
                VersionNo = invoice.CurrentCalculationVersion + 1,
                GrossAmount = grossAmount,
                AdministrationFeeAmount = administrationFee.AppliedAmount,
                RoomChargeAmount = roomCharge.AppliedAmount,
                ItemDiscount = itemDiscount,
                TotalDiscount = totalDiscount,
                TaxAmount = taxAmount,
                PatientAmount = coverageResult.PatientAmount,
                PrimaryAmount = coverageResult.PrimaryAmount,
                ExcessAmount = coverageResult.ExcessAmount,
                UnresolvedCoverageAmount = coverageResult.UnresolvedAmount,
                NonBillableResidualAmount = coverageResult.NonBillableResidualAmount,
                RoundingAmount = roundingAmount,
                ReferredOutpatientAdminCreditAmount = appliedReferredAdminCredit,
                ReferredOutpatientAdminUnappliedCreditAmount = unappliedReferredAdminCredit,
                IsLocked = false,
                CalculatedAt = calculatedAt,
                Reason = request.Reason.Trim(),
                BreakdownSnapshot = JsonSerializer.Serialize(breakdown, SnapshotJsonOptions),
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            };

            var previousVersion = invoice.CurrentCalculationVersion;
            var previousTotal = await _dbContext.BilCalculationVersions.AsNoTracking()
                .Where(x => x.InvoiceId == invoice.Id && x.VersionNo == previousVersion && !x.IsDelete)
                .Select(x => (decimal?)(x.PatientAmount + x.PrimaryAmount + x.ExcessAmount + x.UnresolvedCoverageAmount))
                .FirstOrDefaultAsync(cancellationToken) ?? 0;

            if (!persist)
            {
                // Nomor versi dikembalikan apa adanya (versi berjalan), bukan Current + 1: tidak ada
                // versi baru yang lahir, dan client tidak boleh mengira ada.
                version.VersionNo = invoice.CurrentCalculationVersion;
                var previewFunds = await GetInvoicePaymentPositionAsync(invoice.Id, version.PatientAmount, cancellationToken);
                return MapResponse(version, invoice.RowVersion, previewFunds.PaidAmount, previewFunds.RemainingAmount);
            }

            _dbContext.BilCalculationVersions.Add(version);
            invoice.CurrentCalculationVersion = version.VersionNo;
            invoice.RowVersion = Guid.NewGuid();
            invoice.UpdateDateTime = DateTime.UtcNow;
            invoice.UpdateBy = actorUserId;

            // BE-RWI-155 / INV-RWF-08 / kontrak state 5.5: invoice RANAP yang memuat biaya kamar
            // manual kasir DAN tarif kamar otomatis sekaligus ditandai "perlu diperiksa", supaya
            // biaya kamar tidak tertagih dua kali. Tanda ini menahan finalisasi (BIL-FIN-020)
            // sampai kasir membatalkan salah satunya lalu menyelesaikan pemeriksaan.
            if (!invoice.RequiresReview
                && invoice.ServiceType == AdministrationFeeServiceTypes.Ranap
                && roomCharge.AppliedAmount > 0
                && activeItems.Any(IsManualRoomChargeItem))
            {
                invoice.RequiresReview = true;
                invoice.ReviewReasonCode = BillingInvoiceReviewReasonCodes.ManualAndAutomaticRoomCharge;
                invoice.ReviewFlaggedAt = calculatedAt;
                invoice.ReviewResolvedAt = null;
                invoice.ReviewResolvedByUserId = null;
                invoice.ReviewResolutionNote = null;
            }
            var refundableCredit = await _allocationService.ReconcileCalculationExcessAsync(
                invoice, version, actorUserId, calculatedAt, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
            if (transaction is not null) await transaction.CommitAsync(cancellationToken);

            await _loggerService.AuditAsync(LogCategory, "BillingInvoice.Recalculate", "Versi kalkulasi invoice dibuat.", new
            {
                InvoiceId = invoice.Id,
                Version = version.VersionNo,
                PreviousTotal = previousTotal,
                CurrentTotal = eligibleAmount - patientPromos.TotalAmount,
                version.PatientAmount,
                version.PrimaryAmount,
                version.ExcessAmount,
                version.UnresolvedCoverageAmount,
                RefundableCredit = refundableCredit,
                UserId = actorUserId,
                ActorUserId = actorUserId,
                Reason = version.Reason
            });

            var persistedFunds = await GetInvoicePaymentPositionAsync(invoice.Id, version.PatientAmount, cancellationToken);
            return MapResponse(version, invoice.RowVersion, persistedFunds.PaidAmount, persistedFunds.RemainingAmount);
        }
        catch (DbUpdateException exception)
        {
            if (transaction is not null) await transaction.RollbackAsync(CancellationToken.None);
            throw new BillingCalculationConflictException(
                "Versi kalkulasi tidak dapat disimpan karena invoice telah berubah.", exception);
        }
        catch
        {
            if (transaction is not null) await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    /// <summary>
    /// Biaya kamar yang dicatat manual kasir: item <c>ADHOC</c>/<c>ADHOC_CATALOG</c> yang tarif
    /// atau kategorinya bertanda <c>IsRoomCharge</c> (kontrak <c>integrasi-billing</c> <c>1.1.0</c> 9.6).
    /// </summary>
    internal static bool IsManualRoomChargeItem(BilInvoiceItem item) =>
        !item.IsDelete
        && item.Status == BillingInvoiceItemStatuses.Active
        && (string.Equals(item.SourceDomain, "ADHOC", StringComparison.OrdinalIgnoreCase)
            || string.Equals(item.SourceDomain, "ADHOC_CATALOG", StringComparison.OrdinalIgnoreCase))
        && ((item.Tariff?.IsRoomCharge ?? false) || (item.Category?.IsRoomCharge ?? false));

    internal static CalculationResponse MapResponse(
        BilCalculationVersion version,
        Guid invoiceRowVersion,
        decimal? paidAmount = null,
        decimal? remainingAmount = null)
    {
        var totalInvoice = version.GrossAmount + version.AdministrationFeeAmount + version.RoomChargeAmount
            - version.ItemDiscount + version.TaxAmount + version.RoundingAmount;
        var paid = paidAmount ?? 0m;
        var remaining = remainingAmount ?? Math.Max(0m, version.PatientAmount - paid);
        var originalPayable = remaining;
        // BE-BKC-FIX-027: sisa pembayaran dibulatkan KE ATAS ke rupiah penuh (semua metode; BillingPaymentRounding).
        var roundedPayable = BillingPaymentRounding.RoundUp(originalPayable);
        var roundingAdjustment = roundedPayable - originalPayable;
        var isFullyPaid = remaining <= 0m;
        var paymentStatus = isFullyPaid ? "LUNAS" : (paid > 0m ? "SEBAGIAN" : "BELUM_LUNAS");

        return new CalculationResponse
        {
            Id = version.Id,
            InvoiceId = version.InvoiceId,
            VersionNo = version.VersionNo,
            GrossAmount = version.GrossAmount,
            AdministrationFeeAmount = version.AdministrationFeeAmount,
            RoomChargeAmount = version.RoomChargeAmount,
            ItemDiscount = version.ItemDiscount,
            TotalDiscount = version.TotalDiscount,
            TaxAmount = version.TaxAmount,
            PatientAmount = version.PatientAmount,
            PrimaryAmount = version.PrimaryAmount,
            ExcessAmount = version.ExcessAmount,
            UnresolvedCoverageAmount = version.UnresolvedCoverageAmount,
            RoundingAmount = version.RoundingAmount,
            TotalInvoiceAmount = totalInvoice,
            PaidAmount = paid,
            RemainingAmount = remaining,
            OriginalPayableAmount = originalPayable,
            RoundingAdjustmentAmount = roundingAdjustment,
            EffectivePayableAmount = roundedPayable,
            PaymentStatus = paymentStatus,
            IsLocked = version.IsLocked,
            CalculatedAt = version.CalculatedAt,
            Reason = version.Reason,
            InvoiceRowVersion = invoiceRowVersion,
            Breakdown = DeserializeBreakdown(version.BreakdownSnapshot)
        };
    }

    private async Task<(decimal PaidAmount, decimal RemainingAmount)> GetInvoicePaymentPositionAsync(
        Guid invoiceId,
        decimal patientAmount,
        CancellationToken cancellationToken)
    {
        var paidAmount = await _dbContext.BilPaymentAllocations.AsNoTracking()
            .Where(x => x.TargetType == BillingAllocationTargetTypes.Invoice
                && x.TargetId == invoiceId && !x.IsDelete)
            .SumAsync(
                x => (decimal?)(x.ReversesAllocationId.HasValue ? -x.Amount : x.Amount),
                cancellationToken) ?? 0;

        var allocationExcess = await _dbContext.BilRefundableCredits.AsNoTracking()
            .Where(x => x.InvoiceId == invoiceId
                && x.SourceType == BillingRefundableCreditSourceTypes.AllocationExcess
                && !x.IsDelete)
            .SumAsync(x => (decimal?)x.AvailableAmount, cancellationToken) ?? 0;

        var writeOffTotal = await _dbContext.BilWriteOffCases.AsNoTracking()
            .Where(x => x.InvoiceId == invoiceId
                && x.Status == BillingWriteOffCaseStatuses.Posted
                && x.Category == BillingWriteOffCategories.PatientAr && !x.IsDelete)
            .SumAsync(x => (decimal?)x.Amount, cancellationToken) ?? 0;

        var residualCaseIds = await _dbContext.BilWriteOffCases.AsNoTracking()
            .Where(x => x.InvoiceId == invoiceId && x.Category == BillingWriteOffCategories.NonBillableResidual)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);

        var adjustmentNet = await _dbContext.BilAdjustments.AsNoTracking()
            .Where(x => x.InvoiceId == invoiceId
                && x.Status == BillingAdjustmentStatuses.Posted && !x.IsDelete
                && (x.ReversesWriteOffCaseId == null
                    || !residualCaseIds.Contains(x.ReversesWriteOffCaseId.Value)))
            .SumAsync(
                x => (decimal?)(x.Direction == BillingAdjustmentDirections.Credit ? x.Amount : -x.Amount),
                cancellationToken) ?? 0;

        var remainingAmount = Math.Max(
            0m,
            patientAmount - paidAmount + allocationExcess - writeOffTotal - adjustmentNet);

        return (paidAmount, remainingAmount);
    }

    private async Task<AdministrationFeeCalculationResponse> CalculateAdministrationFeeAsync(
        BilInvoice invoice,
        RegPatientEncounter encounter,
        DateTimeOffset effectiveAt,
        IReadOnlyList<BilInvoiceItem> activeItems,
        decimal roomChargeAmount,
        CancellationToken cancellationToken)
    {
        var businessDate = AdministrationFeePolicyService.GetBusinessDate(effectiveAt);

        // Ambil penjamin utama encounter untuk evaluasi sistem paket klaim (BPJS dll - BKC-DEC-121)
        var guarantor = await _dbContext.RegPatientEncounterGuarantors.AsNoTracking()
            .Where(x => x.EncounterId == encounter.Id && x.IsActive && !x.IsDelete)
            .OrderByDescending(x => x.IsPrimary)
            .ThenBy(x => x.Priority)
            .Select(x => new { x.PaymentSourceNameSnapshot, x.PaymentType })
            .FirstOrDefaultAsync(cancellationToken);

        // Hitung subtotal dasar tagihan eligible non-farmasi (BKC-DEC-113).
        // BE-RWI-155 / AC-RWF-013: tarif kamar adalah jasa non-farmasi, sehingga untuk invoice
        // RANAP ikut menjadi dasar. Tarif kamar bukan BilInvoiceItem (dihitung dari linimasa
        // penempatan), jadi ditambahkan terpisah. Contoh: kamar kelas 2 tiga unit x Rp300.000
        // = Rp900.000 tanpa item lain; kebijakan 7% ber-cap menghasilkan biaya admin Rp63.000,
        // bukan Rp0 seperti sebelum perubahan ini.
        var eligibleBaseAmount = activeItems
            .Where(x => !string.Equals(x.SourceDomain, "PHARMACY", StringComparison.OrdinalIgnoreCase)
                        && !(x.Category != null && x.Category.IsPharmacy))
            .Sum(x => x.Quantity * x.UnitPrice)
            + (invoice.ServiceType == AdministrationFeeServiceTypes.Ranap ? Math.Max(0m, roomChargeAmount) : 0m);

        // BKC-DEC-122: Untuk rawat inap, tanggal evaluasi adalah tanggal pemulangan (discharge), bukan admisi awal
        DateTimeOffset? dischargeTime = null;
        if (invoice.ServiceType == AdministrationFeeServiceTypes.Ranap)
        {
            var episode = await _dbContext.Set<InpEpisode>().AsNoTracking()
                .Where(x => x.EncounterId == encounter.Id && !x.IsDelete)
                .Select(x => new { DischargeDateTime = x.PhysicallyLeftAt ?? x.DischargeDecidedAt })
                .FirstOrDefaultAsync(cancellationToken);

            if (episode?.DischargeDateTime != null)
            {
                dischargeTime = new DateTimeOffset(DateTime.SpecifyKind(episode.DischargeDateTime.Value, DateTimeKind.Utc));
            }
            else if (encounter.CompletedAt.HasValue)
            {
                dischargeTime = new DateTimeOffset(DateTime.SpecifyKind(encounter.CompletedAt.Value, DateTimeKind.Utc));
            }
        }

        // Panggil AdministrationFeeCalculationService untuk evaluasi deklaratif kebijakan & capping
        var calcResult = await _adminFeeCalculationService.CalculateAdministrationFeeAsync(
            new AdminFeeCalculationRequest
            {
                InvoiceId = invoice.Id,
                EncounterId = encounter.Id,
                PatientId = encounter.PatientId,
                ServiceType = invoice.ServiceType,
                EligibleBaseAmount = eligibleBaseAmount,
                EffectiveAt = effectiveAt,
                DischargeTime = dischargeTime,
                GuarantorName = guarantor?.PaymentSourceNameSnapshot,
                PaymentType = guarantor?.PaymentType.ToString()
            }, cancellationToken);

        // BKC-DEC-119 / BKC-DES-084 / BKC-DES-085 (BE-BKC-084): Evaluasi penggantian admin rajal lewat tautan aktif
        var replacementResult = await _adminFeeCalculationService.ResolveReferredAdminReplacementAsync(
            invoice, encounter, cancellationToken);

        if (calcResult.PolicyId == null)
        {
            return new AdministrationFeeCalculationResponse
            {
                BusinessDate = businessDate,
                IsSupersededByInpatientAdmission = replacementResult.IsSupersededByInpatientAdmission,
                SupersededByInpatientInvoiceId = replacementResult.SupersededByInpatientInvoiceId,
                SupersededReasonCode = replacementResult.SupersededReasonCode,
                ReferredOutpatientAdminOrigins = replacementResult.ReferredOutpatientAdminOrigins,
                ReferredOutpatientAdminCreditedAmount = 0m,
                ReferredOutpatientAdminUnappliedCreditAmount = 0m
            };
        }

        var appliedAmount = calcResult.AppliedAmount;
        if (replacementResult.IsSupersededByInpatientAdmission)
        {
            // BKC-DEC-119: Admin tagihan rawat jalan OPEN yang bertautan aktif digantikan rawat inap (AppliedAmount = 0)
            appliedAmount = 0m;
        }

        var response = new AdministrationFeeCalculationResponse
        {
            BusinessDate = businessDate,
            PolicyId = calcResult.PolicyId,
            PolicyCode = calcResult.PolicyCode,
            PolicyAmount = calcResult.CalculatedAmount,
            PriorAppliedAmount = calcResult.PriorAppliedAmount,
            AppliedAmount = appliedAmount,
            ReplacementPriority = 100,
            Coverable = true,
            ReplacesEarlierFee = calcResult.ReplacesEarlierFee,
            CalculationType = calcResult.CalculationType,
            Percentage = calcResult.Percentage,
            CapAmount = calcResult.CapAmount,
            EligibleBaseAmount = calcResult.EligibleBaseAmount,
            RawCalculatedAmount = calcResult.RawCalculatedAmount,
            IsCapApplied = calcResult.IsCapApplied,
            IsPackageGuaranteed = calcResult.IsPackageGuaranteed,
            IsSupersededByInpatientAdmission = replacementResult.IsSupersededByInpatientAdmission,
            SupersededByInpatientInvoiceId = replacementResult.SupersededByInpatientInvoiceId,
            SupersededReasonCode = replacementResult.SupersededReasonCode,
            ReferredOutpatientAdminOrigins = replacementResult.ReferredOutpatientAdminOrigins,
            ReferredOutpatientAdminCreditedAmount = 0m,
            ReferredOutpatientAdminUnappliedCreditAmount = 0m
        };

        if (replacementResult.IsSupersededByInpatientAdmission)
        {
            response.NonBillableResidualAmount = 0m;
        }
        else if (calcResult.IsPackageGuaranteed)
        {
            // BKC-DEC-121: Untuk pasien BPJS / paket klaim, porsi pasien adalah Rp 0
            response.NonBillableResidualAmount = calcResult.AppliedAmount;
        }

        return response;
    }

    // BKC-DEC-043: InpBedPlacement adalah source of truth occupancy. Dihitung ulang penuh setiap
    // recalculate (bukan BilInvoiceItem, tidak lewat IBillingChargeSourceAdapter - lihat
    // RoomChargeCalculationResponse). Segment yang masih berjalan (EndDateTime null) dihitung
    // sampai `calculatedAt` sehingga invoice OPEN menunjukkan estimasi live selama pasien masih
    // dirawat.
    private async Task<RoomChargeCalculationResponse> CalculateRoomChargeAsync(
        BilInvoice invoice,
        DateTimeOffset calculatedAt,
        CancellationToken cancellationToken)
    {
        var episode = await _dbContext.Set<InpEpisode>().AsNoTracking()
            .FirstOrDefaultAsync(x => x.EncounterId == invoice.EncounterId && !x.IsDelete, cancellationToken);
        if (episode is null)
            return new RoomChargeCalculationResponse();

        // INV-RWF-07 / BE-RWI-154: penempatan yang sudah digantikan koreksi salah catat
        // (SupersededByCorrectionId terisi) tidak pernah ikut dihitung; barisnya tetap tersimpan
        // sebagai jejak. IsSuperseded TIDAK dipakai sebagai saringan karena artinya "diakhiri
        // transfer" — periode sebelum transfer tetap tertagih.
        var placements = await _dbContext.Set<InpBedPlacement>().AsNoTracking()
            .Where(x => x.EpisodeId == episode.Id && !x.IsDelete && x.SupersededByCorrectionId == null)
            .OrderBy(x => x.SequenceNumber)
            .ToListAsync(cancellationToken);
        if (placements.Count == 0)
            return new RoomChargeCalculationResponse();

        var policies = await _dbContext.Set<MstRoomChargePolicy>().AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive)
            .ToListAsync(cancellationToken);
        var tariffs = await _dbContext.Set<MstTariff>().AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive && x.IsRoomCharge)
            .ToListAsync(cancellationToken);

        var nowUtc = calculatedAt.UtcDateTime;
        var segments = new List<RoomChargeSegmentResponse>();
        Guid? reportedPolicyId = null;
        string? reportedPolicyCode = null;

        foreach (var placement in placements)
        {
            var segmentEndUtc = placement.EndDateTime ?? nowUtc;
            var occupiedMinutes = segmentEndUtc > placement.StartDateTime
                ? (int)Math.Floor((segmentEndUtc - placement.StartDateTime).TotalMinutes)
                : 0;

            var policy = ResolveRoomChargePolicy(policies, placement.StartDateTime);
            if (policy is null || occupiedMinutes == 0)
            {
                segments.Add(EmptyRoomChargeSegment(placement, occupiedMinutes, policy is null));
                continue;
            }

            reportedPolicyId ??= policy.Id;
            reportedPolicyCode ??= policy.Code;

            // Total unit SELALU dihitung sekali atas seluruh masa tinggal segment - MinimumMinutes
            // adalah batas bawah masa tinggal, bukan konsep per-periode, sehingga tidak boleh
            // diterapkan berulang per periode (akan menghitung ganda minimum-nya).
            var units = RoomChargePolicyService.CalculateChargeUnits(
                occupiedMinutes, policy.MinimumMinutes, policy.PeriodMinutes, policy.RemainderRounding);

            if (policy.TariffMoment == RoomChargePolicyValues.OccupancyStart)
            {
                var tariff = ResolveRoomTariff(
                    tariffs, placement.ServiceUnitId, placement.PatientClassId, placement.StartDateTime);
                segments.Add(PricedRoomChargeSegment(placement, occupiedMinutes, units, tariff));
                continue;
            }

            // PERIOD_START ("tarif awal periode", BKC-DEC-043): jumlah unit tetap seperti di atas;
            // hanya tarif per unit yang di-resolve ulang pada awal setiap periode, sehingga
            // perubahan tarif di tengah rawat inap hanya berlaku untuk unit setelahnya - periode
            // yang sudah lewat tetap memakai tarif saat periode itu dimulai.
            var wholeUnits = (int)Math.Floor(units);
            var fractionalUnit = units - wholeUnits;
            var cursor = placement.StartDateTime;
            var missingTariff = false;
            var totalAmount = 0m;
            Guid? representativeTariffId = null;
            string? representativeTariffCode = null;
            var representativeUnitPrice = 0m;

            for (var i = 0; i < wholeUnits; i++)
            {
                var tariff = ResolveRoomTariff(tariffs, placement.ServiceUnitId, placement.PatientClassId, cursor);
                missingTariff |= tariff is null;
                var price = tariff?.NormalPrice ?? 0m;
                totalAmount += price;
                if (representativeTariffId is null)
                {
                    representativeTariffId = tariff?.Id;
                    representativeTariffCode = tariff?.TariffCode;
                    representativeUnitPrice = price;
                }
                cursor = cursor.AddMinutes(policy.PeriodMinutes);
            }

            if (fractionalUnit > 0)
            {
                var tariff = ResolveRoomTariff(tariffs, placement.ServiceUnitId, placement.PatientClassId, cursor);
                missingTariff |= tariff is null;
                var price = tariff?.NormalPrice ?? 0m;
                totalAmount += price * fractionalUnit;
                if (representativeTariffId is null)
                {
                    representativeTariffId = tariff?.Id;
                    representativeTariffCode = tariff?.TariffCode;
                    representativeUnitPrice = price;
                }
            }

            segments.Add(new RoomChargeSegmentResponse
            {
                PlacementId = placement.Id,
                RoomId = placement.RoomId,
                ServiceUnitId = placement.ServiceUnitId,
                PatientClassId = placement.PatientClassId,
                StartDateTime = placement.StartDateTime,
                EndDateTime = placement.EndDateTime,
                IsOngoing = placement.EndDateTime == null,
                OccupiedMinutes = occupiedMinutes,
                ChargeUnits = units,
                TariffId = representativeTariffId,
                TariffCode = representativeTariffCode,
                UnitPrice = representativeUnitPrice,
                SegmentAmount = Money(totalAmount),
                MissingTariff = missingTariff
            });
        }

        return new RoomChargeCalculationResponse
        {
            PolicyId = reportedPolicyId,
            PolicyCode = reportedPolicyCode,
            AppliedAmount = Money(segments.Sum(x => x.SegmentAmount)),
            LeaveRuleEnforced = false,
            Segments = segments
        };
    }

    private static MstRoomChargePolicy? ResolveRoomChargePolicy(
        IReadOnlyList<MstRoomChargePolicy> policies, DateTime momentUtc)
    {
        var momentOffset = new DateTimeOffset(momentUtc, TimeSpan.Zero);
        var matches = policies
            .Where(x => x.EffectiveFrom <= momentOffset && (x.EffectiveTo == null || momentOffset < x.EffectiveTo))
            .ToList();
        if (matches.Count > 1)
            throw new BillingCalculationConflictException(
                "Lebih dari satu room charge policy aktif pada waktu yang sama.");
        return matches.SingleOrDefault();
    }

    private static MstTariff? ResolveRoomTariff(
        IReadOnlyList<MstTariff> tariffs, Guid serviceUnitId, Guid patientClassId, DateTime momentUtc) =>
        tariffs
            .Where(x => x.ServiceUnitId == serviceUnitId
                && (x.PatientClassId == null || x.PatientClassId == patientClassId)
                && (x.EffectiveStartDate == null || momentUtc >= x.EffectiveStartDate)
                && (x.EffectiveEndDate == null || momentUtc < x.EffectiveEndDate))
            .OrderByDescending(x => x.PatientClassId == patientClassId)
            .ThenByDescending(x => x.EffectiveStartDate)
            .FirstOrDefault();

    private static RoomChargeSegmentResponse EmptyRoomChargeSegment(
        InpBedPlacement placement, int occupiedMinutes, bool missingPolicy) => new()
    {
        PlacementId = placement.Id,
        RoomId = placement.RoomId,
        ServiceUnitId = placement.ServiceUnitId,
        PatientClassId = placement.PatientClassId,
        StartDateTime = placement.StartDateTime,
        EndDateTime = placement.EndDateTime,
        IsOngoing = placement.EndDateTime == null,
        OccupiedMinutes = occupiedMinutes,
        MissingTariff = missingPolicy
    };

    private static RoomChargeSegmentResponse PricedRoomChargeSegment(
        InpBedPlacement placement, int occupiedMinutes, decimal units, MstTariff? tariff) => new()
    {
        PlacementId = placement.Id,
        RoomId = placement.RoomId,
        ServiceUnitId = placement.ServiceUnitId,
        PatientClassId = placement.PatientClassId,
        StartDateTime = placement.StartDateTime,
        EndDateTime = placement.EndDateTime,
        IsOngoing = placement.EndDateTime == null,
        OccupiedMinutes = occupiedMinutes,
        ChargeUnits = units,
        TariffId = tariff?.Id,
        TariffCode = tariff?.TariffCode,
        UnitPrice = tariff?.NormalPrice ?? 0m,
        SegmentAmount = Money(units * (tariff?.NormalPrice ?? 0m)),
        MissingTariff = tariff is null
    };

    private async Task<ItemTaxResult> CalculateItemsAndTaxesAsync(
        IReadOnlyList<BilInvoiceItem> activeItems,
        IReadOnlyList<BilDiscountApplication> approvedDiscounts,
        CancellationToken cancellationToken)
    {
        var itemIds = activeItems.Select(x => x.Id).ToList();
        var assignments = await _dbContext.BilInvoiceItemPayerAssignments.AsNoTracking()
            .Where(x => itemIds.Contains(x.InvoiceItemId) && x.IsActive && !x.IsDelete)
            .ToDictionaryAsync(x => x.InvoiceItemId, cancellationToken);

        var items = new List<CalculationItemResponse>();
        var discounts = new List<DiscountCalculationResponse>();
        foreach (var item in activeItems)
        {
            if (item.Category is null)
                throw new BillingCalculationValidationException("Kategori item invoice tidak ditemukan.");

            var gross = Money(item.Quantity * item.UnitPrice);
            var itemDiscount = 0m;
            var doctorDiscount = 0m;
            foreach (var application in approvedDiscounts.Where(x => x.InvoiceItemId == item.Id))
            {
                if (item.Category.IsAdministrationFee)
                    throw new BillingCalculationValidationException("Biaya administrasi tidak dapat didiskon.");

                decimal basis;
                decimal appliedAmount;
                if (application.DiscountType == DiscountPolicyValues.Doctor)
                {
                    basis = Money(item.DoctorShare);
                    appliedAmount = Money(application.Amount);
                    doctorDiscount += appliedAmount;
                    if (doctorDiscount > item.DoctorShare)
                        throw new BillingCalculationValidationException("Diskon dokter melebihi komponen jasa dokter.");
                }
                else if (application.DiscountType == DiscountPolicyValues.PromoItem)
                {
                    basis = Money(gross - itemDiscount);
                    appliedAmount = BillingDiscountService.CalculatePolicyAmount(application.DiscountPolicy, basis);
                }
                else
                {
                    throw new BillingCalculationValidationException("Target aplikasi diskon item tidak valid.");
                }

                itemDiscount = Money(itemDiscount + appliedAmount);
                if (itemDiscount > gross)
                    throw new BillingCalculationValidationException("Total diskon item melebihi nilai bruto item.");
                discounts.Add(MapDiscountCalculation(application, basis, appliedAmount));
            }

            // Tentukan status kelayakan tanggungan (Coverable) per baris biaya (BE-BKC-048, MPY-DES-008, MPY-DEC-004):
            // 1. Bila kasir secara manual/otomatis menandai penanggung pada BilInvoiceItemPayerAssignment:
            //    - CASH: Coverable = false (mandiri / pasien bayar 100%, dilewati oleh mesin coverage asuransi/perusahaan)
            //    - INSURANCE / COMPANY_GUARANTOR: Coverable = true (dinilai oleh aturan tanggungan penjamin)
            // 2. Bila belum ada penandaan aktif, fallback ke default master kategori (item.Category.IsCoveredByInsuranceDefault)
            //
            // Penugasan CASH TIDAK PERNAH diubah oleh perhitungan ulang: baik yang ditetapkan kasir (MANUAL)
            // maupun yang dibuat otomatis (AUTO, mis. reset saat ganti penanggung) dibaca apa adanya. Yang
            // dicatat di sini hanya alasannya, supaya layar dapat membedakan "kasir memilih Pribadi" dari
            // "sistem mengembalikan ke Pribadi" tanpa menimpa pilihan siapa pun.
            bool coverable;
            string? nonCoverableReason = null;
            if (assignments.TryGetValue(item.Id, out var assignment))
            {
                coverable = !string.Equals(assignment.PayerKind, "CASH", StringComparison.OrdinalIgnoreCase);
                if (!coverable)
                    nonCoverableReason = string.Equals(assignment.AssignmentSource, "MANUAL", StringComparison.OrdinalIgnoreCase)
                        ? BillingCoverageReasonCodes.CashAssignedManual
                        : BillingCoverageReasonCodes.CashAssignedAuto;
            }
            else
            {
                coverable = item.Category.IsCoveredByInsuranceDefault;
                if (!coverable) nonCoverableReason = BillingCoverageReasonCodes.CategoryNotCoverable;
            }

            // Pajak TIDAK dihitung di sini - dialokasikan belakangan lewat ApplyInvoiceTax, yang
            // sejak perbaikan PPN (Pasal 4A UU PPN) hanya menghitung basis dari item berkategori
            // Pharmacy/Drug/Consumable-Alkes (IsPharmacy) - biaya admin/room charge tidak lagi
            // pernah ikut kena pajak sama sekali.
            items.Add(new CalculationItemResponse
            {
                InvoiceItemId = item.Id,
                CategoryId = item.CategoryId,
                CategoryCode = item.Category.TariffCategoryCode,
                SourceDomain = item.SourceDomain,
                SourceVersion = item.SourceVersion,
                GrossAmount = gross,
                ItemDiscount = itemDiscount,
                TaxAmount = 0m,
                NetAmount = gross - itemDiscount,
                Coverable = coverable,
                CoverageReason = nonCoverableReason,
                IsPharmacy = item.Category.IsPharmacy
            });
        }

        return new ItemTaxResult(items, [], discounts);
    }

    // Pajak dikenakan atas subtotal tagihan, jadi kategori item tidak dipakai untuk mencocokkan
    // rule. Yang menentukan sebuah rule berlaku hanyalah: aktif, dan periode efektifnya mencakup
    // waktu perhitungan (BKC-DEC-098/099: kolom TaxableCategory pada MstTaxRule sudah dihapus dari
    // model karena sudah tidak punya konsekuensi kalkulasi apa pun).
    private async Task<MstTaxRule?> LoadInvoiceTaxRuleAsync(
        DateTimeOffset effectiveAt,
        CancellationToken cancellationToken)
    {
        var applicable = await _dbContext.MstTaxRules.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive && x.EffectiveFrom <= effectiveAt
                && (x.EffectiveTo == null || effectiveAt < x.EffectiveTo))
            .OrderBy(x => x.Code)
            .ToListAsync(cancellationToken);

        // Dua rule yang sama-sama berlaku tidak boleh dipilih diam-diam: nominal pajak pasien
        // akan bergantung pada urutan baris di database. Kode keduanya disebutkan supaya
        // pengguna tahu persis baris mana yang harus dinonaktifkan.
        if (applicable.Count > 1)
            throw new BillingCalculationConflictException(
                "Lebih dari satu tax rule aktif pada waktu perhitungan: "
                + string.Join(", ", applicable.Select(x => x.Code))
                + ". Nonaktifkan salah satunya, atau batasi periode berlakunya.");

        return applicable.SingleOrDefault();
    }

    // Pajak dihitung sekali atas subtotal, lalu dialokasikan proporsional kembali ke tiap komponen.
    // Alokasi ini yang membuat pembagian porsi pasien dan penjamin tetap bisa dilakukan: coverage
    // bekerja per komponen, sehingga satu angka pajak gelondongan tidak bisa dibagi tanpa dasar.
    //
    // Bug fix (di luar roadmap, permintaan pengguna): PPN Indonesia hanya dikenakan atas penyerahan
    // barang - obat-obatan dan alat kesehatan/alkes (Pasal 4A UU PPN mengecualikan jasa pelayanan
    // kesehatan). Basis pajak karena itu dibatasi HANYA ke item dengan Category.IsPharmacy=true
    // (kategori Pharmacy/Drug/Consumable-Alkes) - biaya admin dan room charge (keduanya jasa) tidak
    // lagi pernah masuk basis pajak sama sekali, sehingga parameter administrationFee/roomCharge
    // yang sebelumnya ada di sini dihapus (AdministrationFeeTax/RoomChargeTax pada InvoiceTaxResult
    // selalu 0 sekarang, dipertahankan apa adanya supaya pemanggil lain - BuildCoverageComponents -
    // tidak perlu ikut berubah).
    //
    // Klarifikasi lanjutan pengguna: faktor penentu KEDUA (di luar IsPharmacy) adalah rawat jalan
    // vs rawat inap - BUKAN status coverage (dicover asuransi vs mandiri/excess sama-sama kena PPN
    // untuk rawat jalan). Obat/Alkes rawat inap dibebaskan PPN sepenuhnya, terlepas dari siapa yang
    // menanggung. isOutpatient dihitung sekali oleh pemanggil dari invoice.ServiceType.
    private static InvoiceTaxResult ApplyInvoiceTax(
        IReadOnlyList<CalculationItemResponse> items,
        MstTaxRule? rule,
        bool isOutpatient)
    {
        var taxes = new List<TaxCalculationResponse>();
        var empty = new InvoiceTaxResult(taxes, 0m, 0m, null);
        if (rule is null || !isOutpatient) return empty;

        var bases = new List<(Guid Key, decimal Base)>();
        foreach (var item in items)
        {
            if (!item.IsPharmacy) continue;
            var componentBase = item.GrossAmount - item.ItemDiscount;
            if (componentBase > 0) bases.Add((item.InvoiceItemId, componentBase));
        }
        if (bases.Count == 0) return empty;

        var taxableBase = Money(bases.Sum(x => x.Base));
        if (taxableBase <= 0) return empty;

        var totalTax = TaxRuleService.CalculateTax(taxableBase, 0m, rule.Rate, rule.RoundingMode, 2);
        if (totalTax <= 0) return empty;

        var allocated = 0m;
        for (var index = 0; index < bases.Count; index++)
        {
            var (key, componentBase) = bases[index];

            // Sisa pembulatan dibebankan ke komponen terakhir supaya jumlah alokasi persis sama
            // dengan pajak yang ditagihkan - tidak boleh ada selisih satu rupiah pun.
            var share = index == bases.Count - 1
                ? Money(totalTax - allocated)
                : Money(totalTax * componentBase / taxableBase);
            allocated += share;

            var item = items.Single(x => x.InvoiceItemId == key);
            item.TaxAmount = share;
            item.NetAmount = item.GrossAmount - item.ItemDiscount + share;

            taxes.Add(new TaxCalculationResponse
            {
                InvoiceItemId = key,
                TaxRuleId = rule.Id,
                TaxRuleCode = rule.Code,
                BasisAmount = componentBase,
                Rate = rule.Rate,
                RoundingMode = rule.RoundingMode,
                AllocationRule = rule.AllocationRule,
                UnroundedAmount = componentBase * rule.Rate / 100m,
                TaxAmount = share
            });
        }

        return new InvoiceTaxResult(taxes, 0m, 0m, rule.AllocationRule);
    }

    private static PatientPromoResult ApplyPatientPromos(
        IEnumerable<BilDiscountApplication> applications,
        decimal patientAmount,
        decimal itemNetAmount)
    {
        var remainingDiscountableAmount = Money(Math.Min(patientAmount, itemNetAmount));
        var discounts = new List<DiscountCalculationResponse>();
        foreach (var application in applications)
        {
            var basis = remainingDiscountableAmount;
            var appliedAmount = BillingDiscountService.CalculatePolicyAmount(application.DiscountPolicy, basis);
            remainingDiscountableAmount = Money(remainingDiscountableAmount - appliedAmount);
            discounts.Add(MapDiscountCalculation(application, basis, appliedAmount));
        }

        return new PatientPromoResult(discounts.Sum(x => x.AppliedAmount), discounts);
    }

    private static DiscountCalculationResponse MapDiscountCalculation(
        BilDiscountApplication application,
        decimal basisAmount,
        decimal appliedAmount) => new()
    {
        DiscountApplicationId = application.Id,
        DiscountPolicyId = application.DiscountPolicyId,
        PolicyCode = application.DiscountPolicy.Code,
        DiscountType = application.DiscountType,
        TargetComponent = application.DiscountPolicy.TargetComponent,
        InvoiceItemId = application.InvoiceItemId,
        ValueType = application.DiscountPolicy.ValueType,
        PolicyValue = application.DiscountPolicy.Value,
        PolicyLimit = application.DiscountPolicy.Limit,
        BasisAmount = basisAmount,
        AppliedAmount = appliedAmount
    };

    private static IReadOnlyList<BillingCoverageComponent> BuildCoverageComponents(
        IReadOnlyList<BilInvoiceItem> activeItems,
        ItemTaxResult itemResult,
        InvoiceTaxResult taxResult,
        AdministrationFeeCalculationResponse administrationFee,
        RoomChargeCalculationResponse roomCharge,
        Guid? administrationFeeCategoryId)
    {
        var taxByItem = taxResult.Taxes.Where(x => x.InvoiceItemId != Guid.Empty)
            .ToDictionary(x => x.InvoiceItemId);
        var resultByItem = itemResult.Items.ToDictionary(x => x.InvoiceItemId);
        var components = new List<BillingCoverageComponent>();

        foreach (var item in activeItems)
        {
            var itemCalculation = resultByItem[item.Id];
            var itemType = CoverageItemType(item);
            // Rujukan per dimensi rule asuransi - item.TariffId (BE-BKC-018) untuk rule spesifik
            // per tarif, item.CategoryId untuk rule per kategori tarif, dan Procedure/Drug/
            // DrugCategory diturunkan dari tarif yang dipilih (butuh Tariff/Tariff.Drug ikut
            // di-include di query invoice - lihat CalculateAsync).
            var tariffId = item.TariffId;
            var procedureId = item.Tariff?.ProcedureId;
            var drugId = item.Tariff?.DrugId;
            var drugCategoryId = item.Tariff?.Drug?.DrugCategoryId;
            var tariffCategoryId = (Guid?)item.CategoryId;

            components.Add(new BillingCoverageComponent(
                item.Id, "ITEM", itemType, tariffId, procedureId, drugId, drugCategoryId, tariffCategoryId,
                item.Quantity,
                itemCalculation.GrossAmount - itemCalculation.ItemDiscount,
                itemCalculation.Coverable, item.SourceOccurredAt));

            if (itemCalculation.TaxAmount > 0 && taxByItem.TryGetValue(item.Id, out var tax))
            {
                var taxCoverable = TaxComponentCoverable(tax.AllocationRule, itemCalculation.Coverable);
                // Bug fix (di luar roadmap, laporan pengguna): ComponentId dulu memakai tax.TaxRuleId
                // - benar untuk matching (tidak dipakai di sana) tapi salah untuk melacak hasil PER
                // ITEM, karena semua item biasanya berbagi SATU tax rule aktif yang sama (lihat
                // LoadInvoiceTaxRuleAsync), sehingga ComponentId-nya jadi identik lintas item. Dipakai
                // item.Id (sama seperti komponen ITEM di atas, beda ComponentType) supaya outcome
                // waterfall bisa dilacak balik ke item yang benar lewat (ComponentId, ComponentType).
                components.Add(new BillingCoverageComponent(
                    item.Id, "TAX", itemType, tariffId, procedureId, drugId, drugCategoryId, tariffCategoryId,
                    item.Quantity,
                    itemCalculation.TaxAmount, taxCoverable, item.SourceOccurredAt));
            }
        }

        if (administrationFee.AppliedAmount > 0)
        {
            components.Add(new BillingCoverageComponent(
                administrationFee.PolicyId ?? Guid.Empty,
                "ADMINISTRATION_FEE",
                "ServiceCategory",
                null, null, null, null, administrationFeeCategoryId,
                1,
                administrationFee.AppliedAmount,
                administrationFee.Coverable));

            // Porsi pajak atas biaya admin wajib ikut jadi komponen. Kalau tidak, batas
            // "coverableAmount" pada waterfall lebih kecil dari kenyataan dan tanggungan penjamin
            // yang sah bisa ditolak.
            if (taxResult.AdministrationFeeTax > 0)
            {
                components.Add(new BillingCoverageComponent(
                    administrationFee.PolicyId ?? Guid.Empty,
                    "TAX",
                    "ServiceCategory",
                    null, null, null, null, administrationFeeCategoryId,
                    1,
                    taxResult.AdministrationFeeTax,
                    TaxComponentCoverable(taxResult.AllocationRule, administrationFee.Coverable)));
            }
        }

        if (roomCharge.AppliedAmount > 0)
        {
            // Room charge diperlakukan coverable/discountable seperti item biasa (bukan seperti
            // admin fee yang sengaja non-discountable) - lihat RoomChargeCalculationResponse.
            components.Add(new BillingCoverageComponent(
                roomCharge.PolicyId ?? Guid.Empty,
                "ROOM_CHARGE",
                "ServiceCategory",
                null, null, null, null, null,
                1,
                roomCharge.AppliedAmount,
                true));

            if (taxResult.RoomChargeTax > 0)
            {
                components.Add(new BillingCoverageComponent(
                    roomCharge.PolicyId ?? Guid.Empty,
                    "TAX",
                    "ServiceCategory",
                    null, null, null, null, null,
                    1,
                    taxResult.RoomChargeTax,
                    TaxComponentCoverable(taxResult.AllocationRule, true)));
            }
        }

        return components;
    }

    private static CoverageCalculationResponse ApplyCoverageWaterfall(
        decimal eligibleAmount,
        IReadOnlyList<BillingCoverageComponent> components,
        BillingCoverageDecision decision)
    {
        var primaryAmount = Money(decision.PrimaryAmount);
        var excessAmount = Money(decision.ExcessAmount);
        var unresolvedAmount = Money(decision.UnresolvedAmount);
        if (primaryAmount < 0 || excessAmount < 0 || unresolvedAmount < 0)
            throw new BillingCalculationValidationException("Nilai coverage tidak boleh negatif.");

        var coverableAmount = components.Where(x => x.Coverable).Sum(x => x.Amount);
        if (primaryAmount + excessAmount + unresolvedAmount > coverableAmount)
            throw new BillingCalculationValidationException(
                "Total tanggungan penjamin melebihi biaya yang memenuhi syarat.");

        if (primaryAmount > eligibleAmount)
            throw new BillingCalculationValidationException(
                "Total tanggungan penjamin melebihi biaya yang memenuhi syarat.");
        var residualAfterPrimary = eligibleAmount - primaryAmount;
        if (excessAmount > residualAfterPrimary)
            throw new BillingCalculationValidationException(
                "Total tanggungan penjamin melebihi biaya yang memenuhi syarat.");
        var residualAfterExcess = residualAfterPrimary - excessAmount;
        if (unresolvedAmount > residualAfterExcess)
            throw new BillingCalculationValidationException(
                "Nilai coverage yang belum terselesaikan melebihi sisa tagihan.");

        // BIL-VAL-043 (BE-BKC-028/BKC-DES-021/022): NonBillableResidualAmount MUST ikut dijumlahkan
        // pada pemeriksaan batas "> coverableAmount" - berlawanan arah dengan DataAnomalyAmount
        // (BIL-VAL-035, dikecualikan). Nominal anomali data sudah terwakili sebagai porsi pasien
        // sehingga menjumlahkannya berarti menghitung dua kali; residual non-billable TIDAK
        // terwakili di suku mana pun (dikeluarkan dari porsi pasien, tidak masuk porsi penjamin)
        // sehingga tanpa dijumlahkan di sini tidak ada penjaga yang mencegahnya membengkak
        // melebihi biaya tagihannya. Diperiksa terpisah dari batas primary+excess+unresolved di
        // atas (yang MUST NOT diubah, BKC-DES-021) supaya pesannya tetap tepat menyebut sebabnya.
        var nonBillableResidualAmount = Money(decision.NonBillableResidualAmount);
        if (nonBillableResidualAmount < 0)
            throw new BillingCalculationValidationException("Nilai coverage tidak boleh negatif.");
        if (primaryAmount + excessAmount + unresolvedAmount + nonBillableResidualAmount > coverableAmount)
            throw new BillingCalculationValidationException(
                "Selisih yang tidak dapat ditagihkan melebihi biaya yang memenuhi syarat; hubungi tim teknis.");

        // BIL-VAL-035 (BE-BKC-025): DataAnomalyAmount MUST NOT ikut dijumlahkan ke pemeriksaan
        // "> coverableAmount" di atas - nominalnya sudah terwakili sebagai porsi pasien lewat
        // PatientAmount di bawah, sehingga menjumlahkannya berarti menghitung uang yang sama dua
        // kali. Diperiksa terpisah terhadap coverableAmount saja.
        var dataAnomalyAmount = Money(decision.DataAnomalyAmount);
        if (dataAnomalyAmount < 0)
            throw new BillingCalculationValidationException("Nilai coverage tidak boleh negatif.");
        if (dataAnomalyAmount > coverableAmount)
            throw new BillingCalculationValidationException(
                "Nilai anomali data penjamin melebihi biaya yang memenuhi syarat; hubungi tim teknis.");

        // BIL-VAL-036 (BKC-DES-012): diretarget dari menguji unresolvedAmount == 0 menjadi
        // menguji dataAnomalyAmount == 0. Tanggungan yang ditolak (REJECTED) boleh berpindah ke
        // pasien HANYA bila kondisinya tercatat sebagai anomali data - bukan diam-diam. Lewat
        // RegistrationBillingCoverageAdapter jalur ini seharusnya tidak pernah tercapai lagi
        // (jalur REJECTED lama sudah diganti Anomaly(), yang mengisi DataAnomalyAmount dan
        // PrimaryStatus="NO_COVERAGE", bukan "REJECTED"); penjaga ini tetap dipertahankan sebagai
        // invariant terhadap IBillingCoverageAdapter lain yang mungkin masih mengklaim REJECTED.
        if (decision.PrimaryStatus.Contains("REJECTED", StringComparison.OrdinalIgnoreCase)
            && dataAnomalyAmount == 0 && coverableAmount > 0)
            throw new BillingCalculationValidationException(
                "Coverage yang ditolak tidak boleh otomatis dipindahkan ke pasien tanpa policy kontrak.");

        // BIL-VAL-037 (BE-BKC-025): invariant internal - setiap anomali WAJIB punya kode dan
        // kalimat penjelas. Seharusnya tidak pernah tercapai lewat Anomaly() (selalu mengisi
        // keduanya bersamaan); penjaga terhadap IBillingCoverageAdapter lain yang keliru mengisi
        // DataAnomalyAmount tanpa Anomalies.
        var hasDataAnomaly = decision.Anomalies.Count > 0;
        var anomalyCodes = decision.Anomalies.Select(x => x.Code).ToList();
        var anomalyMessages = decision.Anomalies.Select(x => x.Message).ToList();
        if (hasDataAnomaly && anomalyCodes.Count == 0)
            throw new BillingCalculationValidationException(
                "Anomali data penjamin terdeteksi tanpa keterangan; hubungi tim teknis.");

        // BIL-VAL-028: rincian tanggungan per komponen wajib menjumlah persis ke total tanggungan.
        // Ambang toleransinya NOL, bukan kelalaian: setiap nominal per komponen sudah dibulatkan dua
        // desimal di sumbernya (BillingCoverageAdapter), sehingga selisih satu rupiah pun berarti bug
        // alokasi, bukan pembulatan. Dibiarkan lolos, selisih itu muncul sebagai lembar tagihan yang
        // tidak menjumlah di meja petugas klaim asuransi - jauh lebih mahal daripada gagal di sini.
        // Jalur SelfPay mengembalikan daftar outcome kosong dengan primary 0, sehingga 0 == 0 lolos.
        var allocatedPrimaryAmount = Money(decision.ComponentOutcomes.Sum(x => x.PrimaryAmount));
        if (allocatedPrimaryAmount != primaryAmount)
            throw new BillingCalculationValidationException(
                "Rincian tanggungan penjamin per baris tidak menjumlah ke total tanggungan; hubungi tim teknis.");

        return new CoverageCalculationResponse
        {
            ContractVersion = decision.ContractVersion,
            PayerKind = decision.PayerKind,
            PrimaryStatus = decision.PrimaryStatus,
            ExcessStatus = decision.ExcessStatus,
            EligibleAmount = eligibleAmount,
            PrimaryAmount = primaryAmount,
            ResidualAfterPrimary = residualAfterPrimary,
            ExcessAmount = excessAmount,
            ResidualAfterExcess = residualAfterExcess,
            UnresolvedAmount = unresolvedAmount,
            // BKC-DES-021/022: suku yang dikurangkan hanya berpindah nama untuk residual yang
            // kontraknya melarang penagihan ke pasien (dulu lewat UnresolvedAmount, kini lewat
            // NonBillableResidualAmount) - hasilnya identik, bukan pengurang baru.
            PatientAmount = residualAfterExcess - unresolvedAmount - nonBillableResidualAmount,
            AppliedRuleIds = decision.AppliedRuleIds,
            // Selalu true di sini karena nilainya baru saja dihitung mesin yang sudah melacak
            // alokasi per komponen. Yang bernilai false hanyalah snapshot lama, yang tidak memuat
            // properti ini sama sekali sehingga jatuh ke default saat dideserialisasi.
            IsPerItemAllocationAvailable = true,
            DataAnomalyAmount = dataAnomalyAmount,
            HasDataAnomaly = hasDataAnomaly,
            AnomalyCodes = anomalyCodes,
            AnomalyMessages = anomalyMessages,
            NonBillableResidualAmount = nonBillableResidualAmount,
            HasNonBillableResidual = nonBillableResidualAmount > 0
        };
    }

    private static string CoverageItemType(BilInvoiceItem item)
    {
        if (item.Category.IsPharmacy
            || item.SourceDomain.Contains("PHARM", StringComparison.OrdinalIgnoreCase))
            return "Drug";
        if (item.Category.IsProcedure || item.SourceDomain.Contains("PROCEDURE", StringComparison.OrdinalIgnoreCase))
            return "Procedure";
        return "ServiceCategory";
    }

    internal static CalculationBreakdownResponse DeserializeBreakdown(string? snapshot)
    {
        if (string.IsNullOrWhiteSpace(snapshot)) return new CalculationBreakdownResponse();
        try
        {
            return JsonSerializer.Deserialize<CalculationBreakdownResponse>(snapshot, SnapshotJsonOptions)
                ?? new CalculationBreakdownResponse();
        }
        catch (JsonException)
        {
            return new CalculationBreakdownResponse();
        }
    }

    private static DateTimeOffset ToInstant(DateTime value)
    {
        var utc = value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value, DateTimeKind.Utc);
        return new DateTimeOffset(utc);
    }

    private static decimal Money(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task AcquireLockAsync(string key, CancellationToken cancellationToken)
    {
        if (_dbContext.Database.IsRelational() && _dbContext.Database.ProviderName != "Microsoft.EntityFrameworkCore.Sqlite")
        {
            await _dbContext.Database.ExecuteSqlRawAsync(
                "SELECT pg_advisory_xact_lock(hashtext({0}));", [key], cancellationToken);
        }
    }

    // PATIENT: pajak selalu ditanggung pasien. GUARANTOR: selalu penjamin. PROPORTIONAL dan
    // lainnya: mengikuti komponen yang dipajaki.
    private static bool TaxComponentCoverable(string? allocationRule, bool underlyingCoverable) =>
        allocationRule switch
        {
            TaxRuleValues.Patient => false,
            TaxRuleValues.Guarantor => true,
            _ => underlyingCoverable
        };

    private sealed record InvoiceTaxResult(
        List<TaxCalculationResponse> Taxes,
        decimal AdministrationFeeTax,
        decimal RoomChargeTax,
        string? AllocationRule);

    private sealed record ItemTaxResult(
        IReadOnlyList<CalculationItemResponse> Items,
        IReadOnlyList<TaxCalculationResponse> Taxes,
        IReadOnlyList<DiscountCalculationResponse> Discounts);

    private sealed record PatientPromoResult(
        decimal TotalAmount,
        IReadOnlyList<DiscountCalculationResponse> Discounts);
}

public sealed class BillingCalculationValidationException(string message) : Exception(message);

public sealed class BillingCalculationConflictException : Exception
{
    public BillingCalculationConflictException(string message) : base(message) { }
    public BillingCalculationConflictException(string message, Exception innerException) : base(message, innerException) { }
}

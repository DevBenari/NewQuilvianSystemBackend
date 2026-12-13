using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Collection.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Purchasing.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Receivable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Receivable.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;

/// <summary>
/// Pembaca baris pajak Finance (BE-FIN-156, Lampiran A 14.3 dan 14.7, surat 26 catatan C1–C6): potongan pembayaran, potongan
/// penerimaan, PPN Masukan faktur pembelian, dan setoran yang dibayar sendiri. Dipisah dari kelas antarmuka supaya dapat
/// dipakai juga oleh ringkasan masa (FIN-DES-156 butir 2) tanpa memanggil diri sendiri.
/// </summary>
/// <remarks>
/// <para>Baca saja: <c>AsNoTracking</c>, query berurutan pada satu <c>DbContext</c>, tanpa kejadian akuntansi.</para>
/// <para>
/// Status setor baris dipotong RS (arah 1) tidak dihitung di sini; pembaca mengisi alasan baku, lalu
/// <see cref="FinanceTaxPeriodSummaryService"/> menggantinya bila total masa dapat dihitung.
/// </para>
/// <para>
/// Kunci kejadian akuntansi (butir 11) dikirim kosong untuk semua baris (BE-FIN-156 kriteria 7) selama slice kejadian pajak
/// Finance (FIN-OQ-156) belum ada.
/// </para>
/// </remarks>
public sealed class FinanceTaxRowReader
{
    public const string ReasonNotRecorded = "belum dicatat modul sumber";
    public const string ReasonNoEvent = "belum ada kejadian akuntansi";
    public const string ReasonNoSlipFromWithholder = "nomor bukti potong dari pemotong belum diterima";
    public const string ReasonNoTaxBase = "transaksi tidak memiliki DPP";
    public const string ReasonNoPartyTaxId = "identitas pajak pihak belum tercatat";
    public const string ReasonDepositedByWithholder = "disetor oleh pemotong";
    public const string ReasonVatNotDerived = "status setor PPN tidak diturunkan per baris (setoran dikompensasi)";
    public const string ReasonSelfPaidWithoutSlip = "dibayar sendiri, tanpa bukti potong";
    public const string ReasonNotDefaultLegalEntity =
        "Finance mencatat seluruh transaksi pada badan hukum utama; badan hukum yang diminta bukan badan hukum utama";
    public const string ReasonNoDefaultLegalEntity = "badan hukum utama belum ditetapkan";

    private const string DepositDocumentType = "Setoran pajak";

    private static readonly string[] PaymentTaxDeductionTypes =
        [FinPaymentDeductionTypes.Pph21, FinPaymentDeductionTypes.Pph23, FinPaymentDeductionTypes.Pph4_2];

    private static readonly string[] RecordedReceiptStatuses =
        [FinReceiptStatuses.Received, FinReceiptStatuses.Allocated, FinReceiptStatuses.Reconciled];

    // Jenis yang barisnya adalah setoran itu sendiri (surat 26 catatan C5).
    private static readonly string[] SelfPaidDepositTypes =
        [FinTaxDepositTypes.Pph25, FinTaxDepositTypes.Pph29, FinTaxDepositTypes.Other];

    private readonly ApplicationDbContext _dbContext;

    public FinanceTaxRowReader(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <summary>
    /// <c>null</c> bila Finance dapat menjawab untuk badan hukum ini; selain itu alasan baku untuk
    /// <c>Available = false</c> (surat 26 catatan C2).
    /// </summary>
    public async Task<string?> GetLegalEntityUnavailableReasonAsync(Guid legalEntityId, CancellationToken cancellationToken)
    {
        var defaultId = await AccountingLegalEntityGuard.AmbilBadanHukumUtamaAsync(_dbContext, cancellationToken);
        if (defaultId is null) return ReasonNoDefaultLegalEntity;

        return defaultId.Value == legalEntityId ? null : ReasonNotDefaultLegalEntity;
    }

    /// <summary>Seluruh baris pajak Finance dengan tanggal pembukuan (WIB) di antara <paramref name="from"/> dan <paramref name="to"/>.</summary>
    public async Task<List<AccTaxTransactionRow>> ReadAsync(
        Guid legalEntityId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var rows = new List<AccTaxTransactionRow>();
        rows.AddRange(await ReadPaymentDeductionsAsync(from, to, cancellationToken));
        rows.AddRange(await ReadReceiptDeductionsAsync(from, to, cancellationToken));
        rows.AddRange(await ReadPurchasingInvoicesAsync(from, to, cancellationToken));
        rows.AddRange(await ReadSelfPaidDepositsAsync(legalEntityId, from, to, cancellationToken));
        return rows;
    }

    // ------------------------------------------------------------------------------------
    // Potongan pembayaran: PPh 21, 23, 4(2) yang dipotong RS.
    // ------------------------------------------------------------------------------------

    private async Task<List<AccTaxTransactionRow>> ReadPaymentDeductionsAsync(
        DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var (start, end) = ToWibRange(from, to);
        var startUtc = start.UtcDateTime;
        var endUtc = end.UtcDateTime;

        // Baris asli dibukukan pada tanggal bayar; pembalik dan pengganti pada tanggal koreksinya (ACC-DEC-262).
        var items = await (
                from deduction in _dbContext.FinPaymentDeductions.AsNoTracking()
                join payment in _dbContext.FinPayments.AsNoTracking() on deduction.PaymentId equals payment.Id
                where !deduction.IsDelete && !payment.IsDelete
                      && payment.Status == FinPaymentStatuses.Paid && payment.PaidAt != null
                      && PaymentTaxDeductionTypes.Contains(deduction.DeductionType)
                      && deduction.Direction == FinPaymentDeductionDirections.Deduction
                      && (((deduction.IsReversal || deduction.CorrectionReason != null)
                           && deduction.CreateDateTime >= startUtc && deduction.CreateDateTime < endUtc)
                          || (!deduction.IsReversal && deduction.CorrectionReason == null
                              && payment.PaidAt >= start && payment.PaidAt < end))
                select new
                {
                    deduction.Id,
                    deduction.PaymentId,
                    deduction.DeductionType,
                    deduction.Amount,
                    deduction.TaxBaseAmount,
                    deduction.TaxRatePercent,
                    deduction.IsReversal,
                    deduction.ReversalOfDeductionId,
                    deduction.CorrectionReason,
                    deduction.TaxPeriodYear,
                    deduction.TaxPeriodMonth,
                    deduction.CreateDateTime,
                    payment.PaymentNumber,
                    payment.PaymentType,
                    payment.PayeeReferenceId,
                    payment.PaidAt
                })
            .ToListAsync(cancellationToken);

        if (items.Count == 0) return [];

        var ids = items.Select(x => x.Id).ToList();
        var correctedIds = (await _dbContext.FinPaymentDeductions.AsNoTracking()
                .Where(x => !x.IsDelete && x.ReversalOfDeductionId != null && ids.Contains(x.ReversalOfDeductionId.Value))
                .Select(x => x.ReversalOfDeductionId!.Value)
                .ToListAsync(cancellationToken))
            .ToHashSet();

        // Baris pengganti tidak menyimpan rujukan ke baris asal. Koreksi menulis pembalik dan pengganti sekaligus
        // (pembayaran, jenis, dan waktu catat sama), sehingga rujukannya diambil dari pembaliknya.
        var replacementPaymentIds = items.Where(x => !x.IsReversal && x.CorrectionReason != null)
            .Select(x => x.PaymentId).Distinct().ToList();
        List<ReversalLink> reversals = replacementPaymentIds.Count == 0
            ? []
            : await _dbContext.FinPaymentDeductions.AsNoTracking()
                .Where(x => !x.IsDelete && x.IsReversal && x.ReversalOfDeductionId != null
                            && replacementPaymentIds.Contains(x.PaymentId))
                .Select(x => new ReversalLink(x.PaymentId, x.DeductionType, x.CreateDateTime, x.ReversalOfDeductionId!.Value))
                .ToListAsync(cancellationToken);

        var parties = await LoadPayeesAsync(
            items.Select(x => (x.PaymentType, x.PayeeReferenceId)).ToList(), cancellationToken);

        var rows = new List<AccTaxTransactionRow>();
        foreach (var item in items)
        {
            var isReplacement = !item.IsReversal && item.CorrectionReason != null;
            var paidDate = FinanceBusinessDate.ToDateOnly(item.PaidAt!.Value);
            var bookingDate = item.IsReversal || isReplacement ? ToWibDate(item.CreateDateTime) : paidDate;

            Guid? correctsId = item.IsReversal
                ? item.ReversalOfDeductionId
                : isReplacement
                    ? reversals.FirstOrDefault(x => x.PaymentId == item.PaymentId
                                                    && x.DeductionType == item.DeductionType
                                                    && x.CreateDateTime == item.CreateDateTime)?.OriginalId
                    : null;

            var row = NewRow(
                $"FIN-PDED-{item.Id:N}",
                bookingDate,
                FinanceTaxPeriod.Format(item.TaxPeriodYear ?? paidDate.Year, item.TaxPeriodMonth ?? paidDate.Month),
                "Pembayaran utang",
                item.PaymentNumber,
                ToTaxType(item.DeductionType),
                AccTaxDirection.WithheldByHospital,
                item.Amount,
                parties[(item.PaymentType, item.PayeeReferenceId)]);

            SetBaseAndRate(row, item.TaxBaseAmount, item.TaxRatePercent, ReasonNotRecorded);
            row.RowStatus = item.IsReversal ? AccTaxRowStatus.Reversal
                : isReplacement ? AccTaxRowStatus.Replacement
                : AccTaxRowStatus.Active;
            row.CorrectsRowId = correctsId is { } original ? $"FIN-PDED-{original:N}" : null;
            row.IsCorrected = correctedIds.Contains(item.Id);
            row.DepositEmptyReason = FinanceTaxPeriodSummaryService.ReasonOtherModulesUnavailable;
            row.WithholdingSlipEmptyReason = ReasonNotRecorded;
            row.Description = row.RowStatus == AccTaxRowStatus.Active ? null : "Koreksi potongan pajak";
            rows.Add(row);
        }

        return rows;
    }

    private sealed record ReversalLink(Guid PaymentId, string DeductionType, DateTime CreateDateTime, Guid OriginalId);

    /// <summary>Penerima pembayaran: supplier dari master supplier; jasa medis selalu orang perorangan.</summary>
    private async Task<Dictionary<(string PaymentType, Guid PayeeId), FinanceTaxParty>> LoadPayeesAsync(
        IReadOnlyCollection<(string PaymentType, Guid PayeeId)> keys, CancellationToken cancellationToken)
    {
        var result = new Dictionary<(string PaymentType, Guid PayeeId), FinanceTaxParty>();

        var supplierIds = keys.Where(x => x.PaymentType != FinPaymentTypes.MedicalService)
            .Select(x => x.PayeeId).Distinct().ToList();
        if (supplierIds.Count > 0)
        {
            var suppliers = await _dbContext.MstSuppliers.AsNoTracking()
                .Where(x => supplierIds.Contains(x.Id))
                .Select(x => new { x.Id, x.SupplierName, x.LegalName, x.TaxNumber })
                .ToDictionaryAsync(x => x.Id, cancellationToken);

            foreach (var key in keys.Where(x => x.PaymentType != FinPaymentTypes.MedicalService).Distinct())
            {
                result[key] = suppliers.TryGetValue(key.PayeeId, out var supplier)
                    ? FinanceTaxPartyMasker.Supplier(supplier.SupplierName, supplier.LegalName, supplier.TaxNumber)
                    : FinanceTaxPartyMasker.Uncertain(null, null);
            }
        }

        var medicalKeys = keys.Where(x => x.PaymentType == FinPaymentTypes.MedicalService).Distinct().ToList();
        if (medicalKeys.Count == 0) return result;

        // DOCTOR menunjuk MstDoctor.Id; jenis lain menunjuk profil tenaga kerja (FIN-DES-143). NPWP melekat pada profil.
        var payeeIds = medicalKeys.Select(x => x.PayeeId).ToList();
        var doctors = await _dbContext.MstDoctors.AsNoTracking()
            .Where(x => payeeIds.Contains(x.Id) || payeeIds.Contains(x.WorkforceProfileId))
            .Select(x => new { x.Id, x.WorkforceProfileId, x.FullName })
            .ToListAsync(cancellationToken);
        var employees = await _dbContext.MstEmployees.AsNoTracking()
            .Where(x => payeeIds.Contains(x.WorkforceProfileId))
            .Select(x => new { x.WorkforceProfileId, x.FullName })
            .ToListAsync(cancellationToken);

        var resolved = new Dictionary<Guid, (string Name, Guid? ProfileId)>();
        foreach (var payeeId in payeeIds)
        {
            var doctor = doctors.FirstOrDefault(x => x.Id == payeeId);
            if (doctor is not null)
            {
                resolved[payeeId] = (doctor.FullName, doctor.WorkforceProfileId);
                continue;
            }

            var name = employees.FirstOrDefault(x => x.WorkforceProfileId == payeeId)?.FullName
                       ?? doctors.FirstOrDefault(x => x.WorkforceProfileId == payeeId)?.FullName;
            resolved[payeeId] = (name ?? string.Empty, payeeId);
        }

        var profileIds = resolved.Values.Where(x => x.ProfileId.HasValue).Select(x => x.ProfileId!.Value).Distinct().ToList();
        var taxNumbers = (await _dbContext.PrlTaxes.AsNoTracking()
                .Where(x => !x.IsDelete && x.IsActive && profileIds.Contains(x.WorkforceProfileId))
                .OrderByDescending(x => x.EffectiveStartDate)
                .Select(x => new { x.WorkforceProfileId, x.NpwpNumber })
                .ToListAsync(cancellationToken))
            .GroupBy(x => x.WorkforceProfileId)
            .ToDictionary(g => g.Key, g => g.First().NpwpNumber);

        foreach (var key in medicalKeys)
        {
            var (name, profileId) = resolved[key.PayeeId];
            var taxNumber = profileId is { } id && taxNumbers.TryGetValue(id, out var value) ? value : null;
            result[key] = FinanceTaxPartyMasker.Person(name, taxNumber);
        }

        return result;
    }

    // ------------------------------------------------------------------------------------
    // Potongan penerimaan: PPh 23 yang dipotong penjamin atas RS.
    // ------------------------------------------------------------------------------------

    private async Task<List<AccTaxTransactionRow>> ReadReceiptDeductionsAsync(
        DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var (start, end) = ToWibRange(from, to);

        var allocated = await (
                from deduction in _dbContext.FinReceiptDeductions.AsNoTracking()
                join allocation in _dbContext.FinReceiptAllocations.AsNoTracking()
                    on deduction.ReceiptAllocationId equals allocation.Id
                join receipt in _dbContext.FinReceipts.AsNoTracking() on deduction.ReceiptId equals receipt.Id
                where !deduction.IsDelete && !allocation.IsDelete && !receipt.IsDelete
                      && deduction.DeductionType == FinReceiptDeductionTypes.Pph23
                      && RecordedReceiptStatuses.Contains(receipt.Status)
                      && allocation.AllocatedAt >= start && allocation.AllocatedAt < end
                select new ReceiptDeductionItem(
                    deduction.Id, deduction.Amount, deduction.ReferenceNumber, deduction.IsReversal,
                    deduction.ReversalOfDeductionId, allocation.ReceivableId, allocation.AllocatedAt,
                    receipt.ReceiptNumber, receipt.ProviderReference, null, null))
            .ToListAsync(cancellationToken);

        // Penerimaan yang dibalik utuh (baris penerimaan REVERSED) tanpa membalik alokasinya: potongannya tetap harus
        // tampil sebagai pembalik. Bila alokasinya sudah dibalik, pembaliknya sudah terbaca di atas.
        var reversedReceipts = await (
                from reversal in _dbContext.FinReceipts.AsNoTracking()
                join deduction in _dbContext.FinReceiptDeductions.AsNoTracking()
                    on reversal.ReversalOfReceiptId equals (Guid?)deduction.ReceiptId
                join allocation in _dbContext.FinReceiptAllocations.AsNoTracking()
                    on deduction.ReceiptAllocationId equals allocation.Id
                join receipt in _dbContext.FinReceipts.AsNoTracking() on deduction.ReceiptId equals receipt.Id
                where !reversal.IsDelete && reversal.Status == FinReceiptStatuses.Reversed
                      && reversal.OccurredAt >= start && reversal.OccurredAt < end
                      && !deduction.IsDelete && !deduction.IsReversal
                      && deduction.DeductionType == FinReceiptDeductionTypes.Pph23
                      && !_dbContext.FinReceiptDeductions.Any(x => !x.IsDelete && x.ReversalOfDeductionId == deduction.Id)
                select new ReceiptDeductionItem(
                    deduction.Id, deduction.Amount, deduction.ReferenceNumber, false,
                    null, allocation.ReceivableId, allocation.AllocatedAt,
                    reversal.ReceiptNumber, receipt.ProviderReference, reversal.Id, reversal.OccurredAt))
            .ToListAsync(cancellationToken);

        var items = allocated.Concat(reversedReceipts).ToList();
        if (items.Count == 0) return [];

        var ids = items.Select(x => x.DeductionId).Distinct().ToList();
        var correctedIds = (await _dbContext.FinReceiptDeductions.AsNoTracking()
                .Where(x => !x.IsDelete && x.ReversalOfDeductionId != null && ids.Contains(x.ReversalOfDeductionId.Value))
                .Select(x => x.ReversalOfDeductionId!.Value)
                .ToListAsync(cancellationToken))
            .ToHashSet();
        correctedIds.UnionWith(await (
                from deduction in _dbContext.FinReceiptDeductions.AsNoTracking()
                join reversal in _dbContext.FinReceipts.AsNoTracking()
                    on (Guid?)deduction.ReceiptId equals reversal.ReversalOfReceiptId
                where ids.Contains(deduction.Id) && !deduction.IsReversal
                      && !reversal.IsDelete && reversal.Status == FinReceiptStatuses.Reversed
                select deduction.Id)
            .ToListAsync(cancellationToken));

        // Masa pajak baris pembalik = masa potongan asalnya.
        var originalIds = items.Where(x => x.ReversalOfDeductionId.HasValue)
            .Select(x => x.ReversalOfDeductionId!.Value).Distinct().ToList();
        var originalDates = originalIds.Count == 0
            ? new Dictionary<Guid, DateTimeOffset>()
            : await (
                    from deduction in _dbContext.FinReceiptDeductions.AsNoTracking()
                    join allocation in _dbContext.FinReceiptAllocations.AsNoTracking()
                        on deduction.ReceiptAllocationId equals allocation.Id
                    where originalIds.Contains(deduction.Id)
                    select new { deduction.Id, allocation.AllocatedAt })
                .ToDictionaryAsync(x => x.Id, x => x.AllocatedAt, cancellationToken);

        var parties = await LoadDebtorsAsync(
            items.Where(x => x.ReceivableId.HasValue).Select(x => x.ReceivableId!.Value).Distinct().ToList(),
            cancellationToken);

        var rows = new List<AccTaxTransactionRow>();
        foreach (var item in items)
        {
            var isSyntheticReversal = item.ReversalReceiptId.HasValue;
            var isReversal = isSyntheticReversal || item.IsReversal;
            var originalId = isSyntheticReversal ? item.DeductionId : item.ReversalOfDeductionId;

            var periodSource = !isSyntheticReversal
                               && originalId is { } source && originalDates.TryGetValue(source, out var originalDate)
                ? originalDate
                : item.AllocatedAt;
            var period = FinanceBusinessDate.ToDateOnly(periodSource);

            var party = item.ReceivableId is { } receivableId && parties.TryGetValue(receivableId, out var found)
                ? found
                : FinanceTaxPartyMasker.Uncertain(null, null);

            var row = NewRow(
                isSyntheticReversal
                    ? $"FIN-RDEDREV-{item.DeductionId:N}-{item.ReversalReceiptId!.Value:N}"
                    : $"FIN-RDED-{item.DeductionId:N}",
                FinanceBusinessDate.ToDateOnly(item.ReversalOccurredAt ?? item.AllocatedAt),
                FinanceTaxPeriod.Format(period.Year, period.Month),
                "Penerimaan piutang",
                item.ReceiptNumber,
                AccountTaxType.Pph23,
                AccTaxDirection.WithheldFromHospital,
                item.Amount,
                party);

            SetBaseAndRate(row, null, null, ReasonNotRecorded);
            row.RowStatus = isReversal ? AccTaxRowStatus.Reversal : AccTaxRowStatus.Active;
            row.CorrectsRowId = isReversal && originalId is { } corrects ? $"FIN-RDED-{corrects:N}" : null;
            row.IsCorrected = !isReversal && correctedIds.Contains(item.DeductionId);
            row.DepositEmptyReason = ReasonDepositedByWithholder;
            row.WithholdingSlipNumber = ResolveSlipNumber(item.ReferenceNumber, item.PaymentReference);
            row.WithholdingSlipEmptyReason = row.WithholdingSlipNumber is null ? ReasonNoSlipFromWithholder : null;
            rows.Add(row);
        }

        return rows;
    }

    private sealed record ReceiptDeductionItem(
        Guid DeductionId, decimal Amount, string? ReferenceNumber, bool IsReversal, Guid? ReversalOfDeductionId,
        Guid? ReceivableId, DateTimeOffset AllocatedAt, string ReceiptNumber, string? PaymentReference,
        Guid? ReversalReceiptId, DateTimeOffset? ReversalOccurredAt);

    /// <summary>
    /// <c>ReferenceNumber</c> potongan PPh 23 adalah nomor bukti potong (FIN-DEC-298), kecuali pelunasan Invoice AR yang
    /// menyalin referensi pembayaran ke setiap potongannya. Referensi yang sama dengan referensi pembayaran bukan bukti potong.
    /// </summary>
    private static string? ResolveSlipNumber(string? referenceNumber, string? paymentReference)
    {
        var value = referenceNumber?.Trim();
        if (string.IsNullOrEmpty(value)) return null;

        return string.Equals(value, paymentReference?.Trim(), StringComparison.OrdinalIgnoreCase) ? null : value;
    }

    /// <summary>Pemotong dilihat dari debitur piutang: penjamin tampil utuh, orang perorangan disamarkan.</summary>
    private async Task<Dictionary<Guid, FinanceTaxParty>> LoadDebtorsAsync(
        IReadOnlyCollection<Guid> receivableIds, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, FinanceTaxParty>();
        if (receivableIds.Count == 0) return result;

        var receivables = await _dbContext.FinReceivables.AsNoTracking()
            .Where(x => receivableIds.Contains(x.Id))
            .Select(x => new { x.Id, x.DebtorType, x.DebtorReferenceId, x.BenefitOwnerId, x.BenefitOwnerWorkforceProfileId })
            .ToListAsync(cancellationToken);

        var referenceIds = receivables.Where(x => x.DebtorReferenceId.HasValue)
            .Select(x => x.DebtorReferenceId!.Value).Distinct().ToList();
        var companies = await _dbContext.MstCompanyGuarantors.AsNoTracking()
            .Where(x => referenceIds.Contains(x.Id))
            .Select(x => new { x.Id, Name = x.CompanyGuarantorName })
            .ToDictionaryAsync(x => x.Id, x => x.Name, cancellationToken);
        var insurers = await _dbContext.MstInsuranceProviders.AsNoTracking()
            .Where(x => referenceIds.Contains(x.Id))
            .Select(x => new { x.Id, Name = x.InsuranceProviderName })
            .ToDictionaryAsync(x => x.Id, x => x.Name, cancellationToken);

        var owners = await FinanceBenefitOwnerDirectory.LoadAsync(
            _dbContext,
            receivables.Where(x => x.DebtorType == FinReceivableDebtorTypes.EmployeeBenefit)
                .Select(x => (x.BenefitOwnerId, x.BenefitOwnerWorkforceProfileId)),
            cancellationToken);

        var patientByReceivable = (await (
                    from item in _dbContext.FinReceivableItems.AsNoTracking()
                    join patient in _dbContext.MstPatients.AsNoTracking() on item.PatientId equals (Guid?)patient.Id
                    where receivableIds.Contains(item.ReceivableId)
                    select new { item.ReceivableId, patient.FullName })
                .ToListAsync(cancellationToken))
            .GroupBy(x => x.ReceivableId)
            .ToDictionary(g => g.Key, g => g.First().FullName);

        foreach (var receivable in receivables)
        {
            if (receivable.DebtorReferenceId is { } referenceId
                && (companies.TryGetValue(referenceId, out var guarantor) || insurers.TryGetValue(referenceId, out guarantor)))
            {
                // Master penjamin belum menyimpan NPWP.
                result[receivable.Id] = FinanceTaxPartyMasker.Business(guarantor, null);
            }
            else if (owners.Find(receivable.BenefitOwnerId, receivable.BenefitOwnerWorkforceProfileId) is { } owner)
            {
                result[receivable.Id] = FinanceTaxPartyMasker.Person(owner.StaffName, null);
            }
            else if (patientByReceivable.TryGetValue(receivable.Id, out var patientName))
            {
                result[receivable.Id] = FinanceTaxPartyMasker.Person(patientName, null);
            }
        }

        return result;
    }

    // ------------------------------------------------------------------------------------
    // PPN Masukan dari faktur pembelian yang disetujui.
    // ------------------------------------------------------------------------------------

    private async Task<List<AccTaxTransactionRow>> ReadPurchasingInvoicesAsync(
        DateOnly fromDate, DateOnly toDate, CancellationToken cancellationToken)
    {
        // Tanggal pembukuan = tanggal faktur supplier, sama dengan tanggal akuntansi kejadian PPN-MASUKAN-PEMBELIAN,
        // supaya baris dan jurnalnya jatuh pada bulan yang sama.
        // Parameternya bukan `from`: di dalam query expression, `from` adalah kata kunci.
        var invoices = await (
                from invoice in _dbContext.FinPurchasingInvoices.AsNoTracking()
                join exchange in _dbContext.FinInvoiceExchanges.AsNoTracking() on invoice.InvoiceExchangeId equals exchange.Id
                where !invoice.IsDelete && invoice.Status == FinPurchasingInvoiceStatuses.Approved && invoice.PPNAmount > 0m
                      && exchange.SupplierInvoiceDate >= fromDate && exchange.SupplierInvoiceDate <= toDate
                select new
                {
                    invoice.Id,
                    invoice.InvoiceNumber,
                    invoice.SupplierId,
                    invoice.PPNAmount,
                    exchange.SupplierInvoiceDate,
                    exchange.SupplierInvoiceNumber
                })
            .ToListAsync(cancellationToken);

        if (invoices.Count == 0) return [];

        var supplierIds = invoices.Select(x => x.SupplierId).Distinct().ToList();
        var suppliers = await _dbContext.MstSuppliers.AsNoTracking()
            .Where(x => supplierIds.Contains(x.Id))
            .Select(x => new { x.Id, x.SupplierName, x.LegalName, x.TaxNumber })
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var rows = new List<AccTaxTransactionRow>();
        foreach (var invoice in invoices)
        {
            var party = suppliers.TryGetValue(invoice.SupplierId, out var supplier)
                ? FinanceTaxPartyMasker.Supplier(supplier.SupplierName, supplier.LegalName, supplier.TaxNumber)
                : FinanceTaxPartyMasker.Uncertain(null, null);

            var row = NewRow(
                $"FIN-PINV-{invoice.Id:N}",
                invoice.SupplierInvoiceDate,
                FinanceTaxPeriod.Format(invoice.SupplierInvoiceDate.Year, invoice.SupplierInvoiceDate.Month),
                "Faktur pembelian",
                invoice.InvoiceNumber,
                AccountTaxType.PpnMasukan,
                AccTaxDirection.WithheldFromHospital,
                invoice.PPNAmount,
                party);

            SetBaseAndRate(row, null, null, ReasonNotRecorded);
            row.RowStatus = AccTaxRowStatus.Active;
            row.DepositEmptyReason = ReasonVatNotDerived;
            row.WithholdingSlipEmptyReason = ReasonNotRecorded;
            row.Description = $"Faktur supplier {invoice.SupplierInvoiceNumber}";
            rows.Add(row);
        }

        return rows;
    }

    // ------------------------------------------------------------------------------------
    // PPh 25, PPh 29, dan Pajak Lainnya: barisnya adalah setoran itu sendiri (FIN-DES-158).
    // ------------------------------------------------------------------------------------

    private async Task<List<AccTaxTransactionRow>> ReadSelfPaidDepositsAsync(
        Guid legalEntityId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var (start, end) = ToWibRange(from, to);
        var startUtc = start.UtcDateTime;
        var endUtc = end.UtcDateTime;

        var deposits = await _dbContext.FinTaxDeposits.AsNoTracking()
            .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId
                        && SelfPaidDepositTypes.Contains(x.DepositTaxType)
                        && ((x.DepositDate >= from && x.DepositDate <= to)
                            || (x.IsCancel && x.CancelDateTime >= startUtc && x.CancelDateTime < endUtc)))
            .ToListAsync(cancellationToken);

        if (deposits.Count == 0) return [];

        var entity = await _dbContext.Set<MstLegalEntity>().AsNoTracking()
            .Where(x => x.Id == legalEntityId)
            .Select(x => new { x.LegalEntityName, x.TaxIdentificationNumber })
            .SingleOrDefaultAsync(cancellationToken);
        var party = FinanceTaxPartyMasker.Business(entity?.LegalEntityName, entity?.TaxIdentificationNumber);

        var rows = new List<AccTaxTransactionRow>();
        foreach (var deposit in deposits)
        {
            var originalRowId = $"FIN-DEP-{deposit.Id:N}";

            if (deposit.DepositDate >= from && deposit.DepositDate <= to)
            {
                var row = NewDepositRow(originalRowId, deposit.DepositDate, deposit, party);
                row.RowStatus = AccTaxRowStatus.Active;
                row.IsCorrected = deposit.IsCancel;
                rows.Add(row);
            }

            if (!deposit.IsCancel || deposit.CancelDateTime is not { } cancelledAt) continue;

            var cancelDate = ToWibDate(cancelledAt);
            if (cancelDate < from || cancelDate > to) continue;

            var reversal = NewDepositRow($"FIN-DEP-REV-{deposit.Id:N}", cancelDate, deposit, party);
            reversal.RowStatus = AccTaxRowStatus.Reversal;
            reversal.CorrectsRowId = originalRowId;
            rows.Add(reversal);
        }

        return rows;
    }

    private static AccTaxTransactionRow NewDepositRow(
        string rowId, DateOnly bookingDate, FinTaxDeposit deposit, FinanceTaxParty party)
    {
        var row = NewRow(
            rowId,
            bookingDate,
            FinanceTaxPeriod.Format(deposit.TaxPeriodYear, deposit.TaxPeriodMonth),
            DepositDocumentType,
            deposit.DepositNumber,
            FinTaxDepositTypes.ToInterfaceTaxType(deposit.DepositTaxType),
            AccTaxDirection.SelfPaid,
            deposit.Amount,
            party);

        SetBaseAndRate(row, null, null, ReasonNoTaxBase);
        row.DepositStatus = 3;
        row.DepositDate = deposit.DepositDate.ToDateTime(TimeOnly.MinValue);
        row.Ntpn = deposit.Ntpn;
        row.WithholdingSlipEmptyReason = ReasonSelfPaidWithoutSlip;
        return row;
    }

    // ------------------------------------------------------------------------------------
    // Pembantu bersama.
    // ------------------------------------------------------------------------------------

    private static AccTaxTransactionRow NewRow(
        string rowId, DateOnly bookingDate, string taxPeriodCode, string documentType, string documentNumber,
        AccountTaxType taxType, AccTaxDirection direction, decimal taxAmount, FinanceTaxParty party) =>
        new()
        {
            RowId = rowId,
            BookingDate = bookingDate.ToDateTime(TimeOnly.MinValue),
            TaxPeriodCode = taxPeriodCode,
            DocumentType = documentType,
            DocumentNumber = documentNumber,
            TaxType = taxType,
            Direction = direction,
            TaxAmount = taxAmount,
            EventEmptyReason = ReasonNoEvent,
            PartyKind = party.Kind,
            PartyName = party.Name,
            PartyTaxIdMasked = party.TaxIdMasked,
            PartyTaxIdEmptyReason = party.TaxIdMasked is null ? ReasonNoPartyTaxId : null
        };

    /// <summary>DPP dan tarif dikirim apa adanya; yang tidak tersimpan dikosongkan beralasan, tidak dihitung balik.</summary>
    private static void SetBaseAndRate(AccTaxTransactionRow row, decimal? taxBase, decimal? ratePercent, string emptyReason)
    {
        row.TaxBase = taxBase;
        row.TaxBaseEmptyReason = taxBase is null ? emptyReason : null;
        row.TaxRatePercent = ratePercent;
        row.TaxRateEmptyReason = ratePercent is null ? emptyReason : null;
    }

    private static AccountTaxType ToTaxType(string deductionType) => deductionType switch
    {
        FinPaymentDeductionTypes.Pph21 => AccountTaxType.Pph21,
        FinPaymentDeductionTypes.Pph23 => AccountTaxType.Pph23,
        _ => AccountTaxType.Pph4Ayat2
    };

    /// <summary>Rentang tanggal WIB menjadi batas waktu UTC: dari awal <paramref name="from"/> sampai sebelum esok <paramref name="to"/>.</summary>
    private static (DateTimeOffset Start, DateTimeOffset End) ToWibRange(DateOnly from, DateOnly to)
    {
        var wib = TimeSpan.FromHours(7);

        return (
            new DateTimeOffset(from.ToDateTime(TimeOnly.MinValue), wib).ToUniversalTime(),
            new DateTimeOffset(to.AddDays(1).ToDateTime(TimeOnly.MinValue), wib).ToUniversalTime());
    }

    private static DateOnly ToWibDate(DateTime utc) =>
        FinanceBusinessDate.ToDateOnly(new DateTimeOffset(DateTime.SpecifyKind(utc, DateTimeKind.Utc)));
}

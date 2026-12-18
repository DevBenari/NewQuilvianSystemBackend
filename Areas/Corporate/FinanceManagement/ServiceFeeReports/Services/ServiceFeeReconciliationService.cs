using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Dtos;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Services;

/// <summary>
/// Fase 10 (ACC-BE-01..05, REC-BE-04..11, 13, 14): rekonsiliasi lintas modul rantai jasa medis — Medical Fee, Payroll, Finance AP,
/// kejadian akuntansi, dan bruto pajak. BACA-SAJA: tidak menulis data, tidak memicu posting ulang, tidak memperbaiki nilai, dan
/// tidak memuat nama pasien atau penerima.
///
/// Kode yang sudah ada di jejak Medical Fee dan laporan FIN-02 (jalur bayar, selisih utang AP) dibaca dari
/// <see cref="ServiceFeeReportService.FeeExceptions"/> supaya satu definisi; sisanya dihitung kumpulan (batch) dengan rumus yang
/// sama dengan <see cref="MedicalFeePaymentTraceReader"/> (dijaga tes paritas). Cakupan sengaja dibatasi (keputusan pemilik
/// 18 Des 2026): REC-01..03 dan REC-12 tampil NOT_COVERED. Jasa yang dibayar lewat Payroll dijurnal oleh run Payroll dan tidak
/// diperiksa pada sisi akuntansi di sini.
///
/// Efisiensi: satu query hasil jasa (batas pindai 5.000), lalu satu query per sumber pembanding yang dibatasi himpunan Id; selebihnya
/// di memori. Tanpa query per baris.
/// </summary>
public sealed class ServiceFeeReconciliationService
{
    private const string ClaimCancelledStatus = "Cancelled";
    private const string ClaimRejectedStatus = "Rejected";
    private const string DeductionComponent = "Deduction";
    private const string MissingEventStatus = "MISSING";

    private readonly ApplicationDbContext _db;
    private readonly ServiceFeeReportService _report;
    private readonly MedicalFeeTaxGrossReader _taxReader;

    public ServiceFeeReconciliationService(ApplicationDbContext db, ServiceFeeReportService report, MedicalFeeTaxGrossReader taxReader)
    {
        _db = db;
        _report = report;
        _taxReader = taxReader;
    }

    // ── Katalog pemeriksaan ──────────────────────────────────────────────────────────────────

    private sealed record CodeInfo(string RecId, string Owner);

    private static readonly Dictionary<string, CodeInfo> Codes = new(StringComparer.Ordinal)
    {
        [ServiceFeeReconciliationCodes.UnitDuplication] = new("REC-04", ServiceFeeReconciliationOwners.Billing),
        [ServiceFeeReconciliationCodes.MedicalFeeTotalMismatch] = new("REC-05", ServiceFeeReconciliationOwners.MedicalFee),
        [ServiceFeeReconciliationCodes.SharingRuleUnresolved] = new("REC-06", ServiceFeeReconciliationOwners.MedicalFee),
        [ServiceFeeReconciliationCodes.PaymentRouteConflict] = new("REC-07", ServiceFeeReconciliationOwners.MedicalFee),
        [ServiceFeeReconciliationCodes.PaymentRouteMismatch] = new("REC-07", ServiceFeeReconciliationOwners.MedicalFee),
        [ServiceFeeReconciliationCodes.FeeNotRouted] = new("REC-07", ServiceFeeReconciliationOwners.MedicalFee),
        [ServiceFeeReconciliationCodes.PayrollClaimMismatch] = new("REC-08", ServiceFeeReconciliationOwners.Payroll),
        [ServiceFeeReconciliationCodes.ApPayableMismatch] = new("REC-09", ServiceFeeReconciliationOwners.FinanceAp),
        [ServiceFeeReconciliationCodes.ApBalanceMismatch] = new("REC-10", ServiceFeeReconciliationOwners.FinanceAp),
        [ServiceFeeReconciliationCodes.PaymentStatusMismatch] = new("REC-11", ServiceFeeReconciliationOwners.FinanceAp),
        [ServiceFeeReconciliationCodes.AccountingEventMissing] = new("REC-13", ServiceFeeReconciliationOwners.AccountingIntegration),
        [ServiceFeeReconciliationCodes.AccountingEventPending] = new("REC-13", ServiceFeeReconciliationOwners.AccountingIntegration),
        [ServiceFeeReconciliationCodes.AccountingEventFailed] = new("REC-13", ServiceFeeReconciliationOwners.AccountingIntegration),
        [ServiceFeeReconciliationCodes.AccountingEventAmountMismatch] = new("REC-13", ServiceFeeReconciliationOwners.AccountingIntegration),
        [ServiceFeeReconciliationCodes.AccountingEventDateMismatch] = new("REC-13", ServiceFeeReconciliationOwners.AccountingIntegration),
        [ServiceFeeReconciliationCodes.AccountingEventDuplicate] = new("REC-13", ServiceFeeReconciliationOwners.AccountingIntegration),
        [ServiceFeeReconciliationCodes.AccountingEventNotEmitted] = new("REC-13", ServiceFeeReconciliationOwners.AccountingIntegration),
        [ServiceFeeReconciliationCodes.TaxGrossMissing] = new("REC-14", ServiceFeeReconciliationOwners.TaxPayroll)
    };

    public static IReadOnlyCollection<string> KnownCodes => Codes.Keys;

    private sealed record CheckDefinition(string RecId, string Title, string Owner, string[] Codes, string? NotCoveredNote, string? Note);

    private static readonly CheckDefinition[] Definitions =
    [
        new("REC-01", "Unit Cost induk = jumlah komponen aktif", "UNIT_COST", [],
            "Belum dicakup di konsol ini (keputusan pemilik 18 Des 2026).", null),
        new("REC-02", "Tarif terbit = snapshot Unit Cost + komponen jual", "TARIFF", [],
            "Belum dicakup di konsol ini (keputusan pemilik 18 Des 2026).", null),
        new("REC-03", "Jejak harga Billing terhadap versi harga", ServiceFeeReconciliationOwners.Billing, [],
            "Belum dicakup di konsol ini (keputusan pemilik 18 Des 2026).", null),
        new("REC-04", "Duplikasi baris transaksi dan rincian jasa", ServiceFeeReconciliationOwners.Billing,
            [ServiceFeeReconciliationCodes.UnitDuplication], null,
            "Memeriksa kunci sumber ganda pada baris invoice aktif dan rincian jasa; bukan penjumlahan antar-unit."),
        new("REC-05", "Rincian jasa + koreksi disetujui = nilai akhir hasil jasa", ServiceFeeReconciliationOwners.MedicalFee,
            [ServiceFeeReconciliationCodes.MedicalFeeTotalMismatch], null, null),
        new("REC-06", "Aturan bagi hasil berlaku pada tanggal layanan", ServiceFeeReconciliationOwners.MedicalFee,
            [ServiceFeeReconciliationCodes.SharingRuleUnresolved], null,
            "Memeriksa aturan ada, perannya sama, dan tanggal layanan jatuh pada masa berlakunya; cakupan penjamin tidak dinilai ulang."),
        new("REC-07", "Satu jalur bayar tanpa klaim/utang yang bertentangan", ServiceFeeReconciliationOwners.MedicalFee,
            [ServiceFeeReconciliationCodes.PaymentRouteConflict, ServiceFeeReconciliationCodes.PaymentRouteMismatch,
             ServiceFeeReconciliationCodes.FeeNotRouted], null, null),
        new("REC-08", "Klaim Payroll = nilai akhir hasil jasa", ServiceFeeReconciliationOwners.Payroll,
            [ServiceFeeReconciliationCodes.PayrollClaimMismatch], null,
            "Nilai efektif klaim = klaim asal + input koreksi aktif. Posting akuntansi Payroll tidak diperiksa."),
        new("REC-09", "Utang AP = nilai akhir hasil jasa", ServiceFeeReconciliationOwners.FinanceAp,
            [ServiceFeeReconciliationCodes.ApPayableMismatch], null, null),
        new("REC-10", "Keseimbangan utang AP (awal = sisa + dibayar + disesuaikan)", ServiceFeeReconciliationOwners.FinanceAp,
            [ServiceFeeReconciliationCodes.ApBalanceMismatch], null, null),
        new("REC-11", "Status dan jumlah terbayar utang sesuai alokasi pembayaran", ServiceFeeReconciliationOwners.FinanceAp,
            [ServiceFeeReconciliationCodes.PaymentStatusMismatch], null, null),
        new("REC-12", "Lima kategori alokasi pendapatan", "FINANCE", [],
            "Menunggu keputusan lima kategori alokasi (DEC-08); tidak dihitung dengan rumus RS = Bruto − Dokter.", null),
        new("REC-13", "Kejadian akuntansi utang jasa medis tercatat, sesuai nilai, dan tidak ganda", ServiceFeeReconciliationOwners.AccountingIntegration,
            [ServiceFeeReconciliationCodes.AccountingEventMissing, ServiceFeeReconciliationCodes.AccountingEventPending,
             ServiceFeeReconciliationCodes.AccountingEventFailed, ServiceFeeReconciliationCodes.AccountingEventAmountMismatch,
             ServiceFeeReconciliationCodes.AccountingEventDateMismatch, ServiceFeeReconciliationCodes.AccountingEventDuplicate,
             ServiceFeeReconciliationCodes.AccountingEventNotEmitted], null,
            "Hanya rantai Finance AP (pengakuan dan pembayaran utang jasa). Status dibaca dari kotak keluar Finance; jurnal di Accounting tidak dibuka. Penyesuaian utang yang disetujui belum mengeluarkan kejadian (menunggu kontrak Accounting) dan dilaporkan sebagai ACCOUNTING_EVENT_NOT_EMITTED."),
        new("REC-14", "Bruto pajak dokter lengkap", ServiceFeeReconciliationOwners.TaxPayroll,
            [ServiceFeeReconciliationCodes.TaxGrossMissing], null,
            "Hanya hasil jasa dokter yang sudah disetujui atau diserahkan.")
    ];

    // ── Baris kerja ──────────────────────────────────────────────────────────────────────────

    private sealed record FeeRow(
        Guid Id, string FeeNumber, string Status, string? Route, string PayeeType, decimal Gross, decimal Adjustment, decimal Final,
        string PeriodCode, DateOnly PeriodEnd);

    private sealed record DetailRow(
        Guid Id, Guid FeeId, Guid? InvoiceItemId, Guid RoleId, Guid RuleId, DateOnly ServiceDate, string SourceDomain,
        string SourceDetailId, decimal Calculated);

    private sealed record PayableRow(
        Guid Id, string Number, string Status, decimal Original, decimal Adjusted, decimal Paid, decimal Outstanding, Guid FeeId);

    private sealed record AllocationRow(
        Guid PayableId, Guid PaymentId, decimal Amount, bool IsReversal, string PaymentStatus, string PaymentNumber,
        string PaymentType, decimal PaymentTotal, decimal PaymentDeposit);

    private sealed record RuleRow(Guid Id, Guid RoleId, DateOnly Start, DateOnly? End);

    private sealed record CorrectionRow(Guid AdjustmentId, string ComponentType, decimal Amount);

    private sealed record AdjRow(string AdjustmentNumber, Guid PayableId, decimal Amount);

    private sealed record EventRow(
        Guid Id, string Number, string TypeCode, string SourceId, string Version, DateOnly AccountingDate, decimal Amount,
        string Status, string? JournalNumber);

    // ── Pemeriksaan ──────────────────────────────────────────────────────────────────────────

    public async Task<ServiceFeeReconciliationResponse> ReconcileAsync(ServiceFeeReconciliationQuery query, CancellationToken ct)
    {
        var maxRows = query.MaxRows ?? ServiceFeeReconciliationLimits.DefaultMaxRows;
        if (maxRows < 1 || maxRows > ServiceFeeReconciliationLimits.MaxAllowedRows)
            throw new ServiceFeeReportBadRequestException($"Batas baris harus 1 sampai {ServiceFeeReconciliationLimits.MaxAllowedRows}.");

        var codeFilter = string.IsNullOrWhiteSpace(query.Code) ? null : query.Code.Trim().ToUpperInvariant();
        if (codeFilter is not null && !Codes.ContainsKey(codeFilter))
            throw new ServiceFeeReportBadRequestException($"Kode pengecualian '{query.Code}' tidak dikenal.");
        var ownerFilter = string.IsNullOrWhiteSpace(query.Owner) ? null : query.Owner.Trim().ToUpperInvariant();
        var periodCode = string.IsNullOrWhiteSpace(query.PeriodCode) ? null : query.PeriodCode.Trim();

        var response = new ServiceFeeReconciliationResponse { PeriodCode = periodCode };
        response.Notes.Add("Laporan baca-saja: tidak mengubah nilai, tidak memicu posting ulang, dan tidak menggeser tanggal asal.");
        response.Notes.Add("REC-01..03 dan REC-12 belum dicakup. Jasa yang dibayar lewat Payroll tidak diperiksa pada sisi akuntansi.");

        var feeQuery =
            from f in _db.MdfServiceFees.AsNoTracking().Where(f => !f.IsDelete)
            join p in _db.MdfFeePeriods.AsNoTracking() on f.PeriodId equals p.Id
            where periodCode == null || p.PeriodCode == periodCode
            orderby f.FeeNumber, f.Id
            select new FeeRow(f.Id, f.FeeNumber, f.Status, f.PaymentRoute, f.PayeeType, f.GrossAmount, f.AdjustmentAmount,
                f.FinalAmount, p.PeriodCode, p.PeriodEnd);

        var scan = ServiceFeeReconciliationLimits.MaxFeeScan;
        var fees = await feeQuery.Take(scan + 1).ToListAsync(ct);
        if (fees.Count > scan)
        {
            response.Truncated = true;
            fees.RemoveAt(fees.Count - 1);
        }

        response.FeeCount = fees.Count;
        var all = new List<ServiceFeeReconciliationRow>();

        if (fees.Count == 0)
        {
            Complete(response, all, codeFilter, ownerFilter, maxRows);
            return response;
        }

        var feeIds = fees.Select(f => f.Id).ToList();
        var feeById = fees.ToDictionary(f => f.Id);

        ServiceFeeReconciliationRow Add(string code, string severity, string message, FeeRow? fee, PayableRow? payable = null,
            string? paymentNumber = null, EventRow? ev = null, decimal? expected = null, decimal? actual = null)
        {
            var info = Codes[code];
            var row = new ServiceFeeReconciliationRow
            {
                Code = code,
                RecId = info.RecId,
                Severity = severity,
                OwnerModule = info.Owner,
                Message = message,
                ServiceFeeId = fee?.Id,
                FeeNumber = fee?.FeeNumber,
                PeriodCode = fee?.PeriodCode,
                PayableId = payable?.Id,
                PayableNumber = payable?.Number,
                PaymentNumber = paymentNumber,
                EventNumber = ev?.Number,
                EventDeliveryStatus = ev?.Status,
                Expected = expected,
                Actual = actual
            };
            all.Add(row);
            return row;
        }

        // ── Sumber: rincian, koreksi, jejak jalur ───────────────────────────────────────────
        var details = await _db.MdfServiceFeeDetails.AsNoTracking()
            .Where(d => !d.IsDelete && feeIds.Contains(d.ServiceFeeId))
            .Select(d => new DetailRow(d.Id, d.ServiceFeeId, d.InvoiceItemId, d.RoleId, d.SharingRuleId, d.ServiceDate,
                d.SourceDomain, d.SourceDetailId, d.CalculatedAmount))
            .ToListAsync(ct);
        var detailsByFee = details.GroupBy(d => d.FeeId).ToDictionary(g => g.Key, g => g.ToList());

        var adjustments = await _db.MdfServiceFeeAdjustments.AsNoTracking()
            .Where(a => !a.IsDelete && feeIds.Contains(a.ServiceFeeId) && a.Status == MdfAdjustmentStatuses.Approved)
            .Select(a => new { a.Id, a.ServiceFeeId, a.Direction, a.Amount })
            .ToListAsync(ct);
        var approvedNetByFee = adjustments.GroupBy(a => a.ServiceFeeId)
            .ToDictionary(g => g.Key, g => g.Sum(a => a.Direction == MdfAdjustmentDirections.Addition ? a.Amount : -a.Amount));

        var traces = await _report.LoadFeeTracesAsync(feeIds, ct);

        // REC-05
        foreach (var fee in fees)
        {
            var detailSum = detailsByFee.TryGetValue(fee.Id, out var list) ? list.Sum(d => d.Calculated) : 0m;
            var approvedNet = approvedNetByFee.GetValueOrDefault(fee.Id);
            if (fee.Gross != detailSum || fee.Adjustment != approvedNet || fee.Final != fee.Gross + fee.Adjustment)
                Add(ServiceFeeReconciliationCodes.MedicalFeeTotalMismatch, ServiceFeeExceptionSeverities.Error,
                    "Nilai hasil jasa tidak sama dengan rincian ditambah koreksi yang disetujui.", fee,
                    expected: detailSum + approvedNet, actual: fee.Final);
        }

        // REC-07, REC-09 (rumus bersama dengan laporan FIN-02 dan jejak Medical Fee)
        var routeCodes = new HashSet<string>(StringComparer.Ordinal)
        {
            ServiceFeeReconciliationCodes.PaymentRouteConflict, ServiceFeeReconciliationCodes.PaymentRouteMismatch,
            ServiceFeeReconciliationCodes.FeeNotRouted, ServiceFeeReconciliationCodes.ApPayableMismatch
        };
        foreach (var fee in fees)
        {
            foreach (var e in ServiceFeeReportService.FeeExceptions(fee.Status, fee.Route, fee.Final, traces[fee.Id]))
            {
                if (!routeCodes.Contains(e.Code)) continue;
                Add(e.Code, e.Severity, e.Message, fee, expected: e.Expected, actual: e.Actual);
            }
        }

        // ── REC-06: aturan bagi hasil ──────────────────────────────────────────────────────
        var ruleIds = details.Select(d => d.RuleId).Distinct().ToList();
        var rules = new Dictionary<Guid, (Guid RoleId, DateOnly Start, DateOnly? End)>();
        if (ruleIds.Count > 0)
        {
            var ruleRows = await _db.MdfSharingRules.AsNoTracking()
                .Where(r => !r.IsDelete && ruleIds.Contains(r.Id))
                .Select(r => new RuleRow(r.Id, r.RoleId, r.EffectiveStart, r.EffectiveEnd))
                .ToListAsync(ct);
            foreach (var rule in ruleRows) rules[rule.Id] = (rule.RoleId, rule.Start, rule.End);
        }
        foreach (var grp in details.GroupBy(d => d.FeeId))
        {
            var bad = grp.Count(d => !rules.TryGetValue(d.RuleId, out var r)
                || r.RoleId != d.RoleId || d.ServiceDate < r.Start || (r.End != null && d.ServiceDate > r.End));
            if (bad > 0)
                Add(ServiceFeeReconciliationCodes.SharingRuleUnresolved, ServiceFeeExceptionSeverities.Error,
                    $"{bad} rincian tidak dapat ditelusuri ke aturan bagi hasil yang berlaku pada tanggal layanannya.", feeById[grp.Key],
                    actual: bad);
        }

        // ── REC-04: duplikasi ───────────────────────────────────────────────────────────────
        var duplicateDetailFees = new Dictionary<Guid, int>();
        foreach (var grp in details.GroupBy(d => d.FeeId))
        {
            var dupGroups = grp.GroupBy(d => (d.SourceDomain, d.SourceDetailId, d.RoleId)).Count(g => g.Count() > 1);
            if (dupGroups > 0) duplicateDetailFees[grp.Key] = dupGroups;
        }
        var itemIds = details.Where(d => d.InvoiceItemId != null).Select(d => d.InvoiceItemId!.Value).Distinct().ToList();
        var duplicateItemFees = new Dictionary<Guid, int>();
        if (itemIds.Count > 0)
        {
            var items = await _db.BilInvoiceItems.AsNoTracking()
                .Where(x => !x.IsDelete && itemIds.Contains(x.Id))
                .Select(x => new { x.Id, x.InvoiceId, x.SourceDomain, x.SourceDetailId })
                .ToListAsync(ct);
            var invoiceIds = items.Select(i => i.InvoiceId).Distinct().ToList();
            var dupKeys = (await _db.BilInvoiceItems.AsNoTracking()
                    .Where(x => !x.IsDelete && x.Status == BillingInvoiceItemStatuses.Active && invoiceIds.Contains(x.InvoiceId))
                    .GroupBy(x => new { x.InvoiceId, x.SourceDomain, x.SourceDetailId })
                    .Where(g => g.Count() > 1)
                    .Select(g => new { g.Key.InvoiceId, g.Key.SourceDomain, g.Key.SourceDetailId })
                    .ToListAsync(ct))
                .Select(k => (k.InvoiceId, k.SourceDomain, k.SourceDetailId))
                .ToHashSet();
            if (dupKeys.Count > 0)
            {
                var dupItemIds = items.Where(i => dupKeys.Contains((i.InvoiceId, i.SourceDomain, i.SourceDetailId)))
                    .Select(i => i.Id).ToHashSet();
                foreach (var grp in details.Where(d => d.InvoiceItemId != null && dupItemIds.Contains(d.InvoiceItemId.Value))
                             .GroupBy(d => d.FeeId))
                    duplicateItemFees[grp.Key] = grp.Select(d => d.InvoiceItemId).Distinct().Count();
            }
        }
        foreach (var feeId in duplicateDetailFees.Keys.Union(duplicateItemFees.Keys))
        {
            var parts = new List<string>();
            if (duplicateDetailFees.TryGetValue(feeId, out var dd)) parts.Add($"{dd} kelompok rincian jasa ganda");
            if (duplicateItemFees.TryGetValue(feeId, out var di)) parts.Add($"{di} baris invoice bersumber ganda");
            Add(ServiceFeeReconciliationCodes.UnitDuplication, ServiceFeeExceptionSeverities.Error,
                $"Terdeteksi {string.Join(" dan ", parts)}; total unit dan jasa berisiko berlipat.", feeById[feeId]);
        }

        // ── REC-08: klaim Payroll ───────────────────────────────────────────────────────────
        var claims = await _db.PrlPayrollVariableInputs.AsNoTracking()
            .Where(x => !x.IsDelete && x.SourceType == PayrollVariableInputSources.MedicalServiceFee
                && x.SourceId != null && feeIds.Contains(x.SourceId.Value)
                && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus)
            .OrderByDescending(x => x.CreateDateTime)
            .Select(x => new { FeeId = x.SourceId!.Value, x.Amount })
            .ToListAsync(ct);
        var claimByFee = claims.GroupBy(c => c.FeeId).ToDictionary(g => g.Key, g => g.First().Amount);
        if (claimByFee.Count > 0)
        {
            var adjFee = adjustments.ToDictionary(a => a.Id, a => a.ServiceFeeId);
            var adjIds = adjFee.Keys.ToList();
            var corrections = new List<CorrectionRow>();
            if (adjIds.Count > 0)
                corrections = await _db.PrlPayrollVariableInputs.AsNoTracking()
                    .Where(x => !x.IsDelete && x.SourceType == PayrollVariableInputSources.MedicalFeeCorrection
                        && x.SourceId != null && adjIds.Contains(x.SourceId.Value)
                        && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus
                        && (x.PayrollRunEmployee == null || x.PayrollRunEmployee.PayrollRun == null
                            || x.PayrollRunEmployee.PayrollRun.RunStatus != PayrollRunStatuses.Cancelled))
                    .Select(x => new CorrectionRow(
                        x.SourceId!.Value,
                        x.PayrollComponent != null ? x.PayrollComponent.ComponentType : "Earning",
                        x.Amount))
                    .ToListAsync(ct);
            var correctionByFee = corrections
                .GroupBy(c => adjFee[c.AdjustmentId])
                .ToDictionary(g => g.Key, g => g.Sum(c => c.ComponentType == DeductionComponent ? -c.Amount : c.Amount));

            foreach (var (feeId, amount) in claimByFee)
            {
                var effective = amount + correctionByFee.GetValueOrDefault(feeId);
                var fee = feeById[feeId];
                if (effective != fee.Final)
                    Add(ServiceFeeReconciliationCodes.PayrollClaimMismatch, ServiceFeeExceptionSeverities.Error,
                        "Nilai efektif klaim Payroll (klaim asal + koreksi aktif) berbeda dari nilai akhir hasil jasa.", fee,
                        expected: fee.Final, actual: effective);
            }
        }

        // ── Utang AP: REC-10, REC-11 ───────────────────────────────────────────────────────
        var payables = await _db.FinMedicalServicePayables.AsNoTracking()
            .Where(p => !p.IsDelete && p.Status != FinMedicalServicePayableStatuses.Cancelled
                && feeIds.Contains(p.SourceMedicalServiceFeeId))
            .Select(p => new PayableRow(p.Id, p.PayableNumber, p.Status, p.OriginalAmount, p.AdjustedAmount, p.PaidAmount,
                p.OutstandingAmount, p.SourceMedicalServiceFeeId))
            .ToListAsync(ct);
        response.PayableCount = payables.Count;
        var payableIds = payables.Select(p => p.Id).ToList();

        var allocations = new List<AllocationRow>();
        if (payableIds.Count > 0)
            allocations = await _db.FinPaymentAllocations.AsNoTracking()
                .Where(a => !a.IsDelete && a.MedicalServicePayableId != null && payableIds.Contains(a.MedicalServicePayableId.Value)
                    && !a.Payment!.IsDelete)
                .Select(a => new AllocationRow(a.MedicalServicePayableId!.Value, a.PaymentId, a.Amount, a.IsReversal,
                    a.Payment!.Status, a.Payment.PaymentNumber, a.Payment.PaymentType, a.Payment.TotalAmount,
                    a.Payment.DepositAppliedAmount))
                .ToListAsync(ct);
        var paidAllocatedByPayable = allocations
            .Where(a => a.PaymentStatus == FinPaymentStatuses.Paid)
            .GroupBy(a => a.PayableId)
            .ToDictionary(g => g.Key, g => g.Sum(a => a.IsReversal ? -a.Amount : a.Amount));

        foreach (var p in payables)
        {
            var fee = feeById[p.FeeId];
            if (p.Original != p.Outstanding + p.Paid + p.Adjusted)
                Add(ServiceFeeReconciliationCodes.ApBalanceMismatch, ServiceFeeExceptionSeverities.Error,
                    "Nilai awal utang tidak sama dengan sisa + dibayar + disesuaikan.", fee, p, expected: p.Original,
                    actual: p.Outstanding + p.Paid + p.Adjusted);

            string? expectedStatus = null;
            if (p.Outstanding == 0m && p.Paid > 0m) expectedStatus = FinMedicalServicePayableStatuses.Paid;
            else if (p.Paid > 0m && p.Outstanding > 0m) expectedStatus = FinMedicalServicePayableStatuses.Partial;
            else if (p.Paid == 0m && p.Outstanding > 0m) expectedStatus = FinMedicalServicePayableStatuses.Outstanding;
            if (expectedStatus != null && expectedStatus != p.Status)
                Add(ServiceFeeReconciliationCodes.PaymentStatusMismatch, ServiceFeeExceptionSeverities.Error,
                    $"Status utang '{p.Status}' tidak sesuai jumlahnya (seharusnya '{expectedStatus}').", fee, p);

            var allocated = paidAllocatedByPayable.GetValueOrDefault(p.Id);
            if (allocated != p.Paid)
                Add(ServiceFeeReconciliationCodes.PaymentStatusMismatch, ServiceFeeExceptionSeverities.Error,
                    "Jumlah terbayar pada utang berbeda dari alokasi pembayaran berstatus Paid (dikurangi pembalikan).", fee, p,
                    expected: allocated, actual: p.Paid);
        }

        // ── REC-13: kejadian akuntansi ──────────────────────────────────────────────────────
        var paymentList = allocations
            .Where(a => a.PaymentStatus == FinPaymentStatuses.Paid && a.PaymentType == FinPaymentTypes.MedicalService)
            .GroupBy(a => a.PaymentId)
            .Select(g => g.First())
            .ToList();
        response.PaymentCount = paymentList.Count;

        var payableNumbers = payables.Select(p => p.Number).ToList();
        var paymentNumbers = paymentList.Select(p => p.PaymentNumber).ToList();
        var approvedAdjustments = new List<AdjRow>();
        if (payableIds.Count > 0)
            approvedAdjustments = await _db.FinPayableAdjustments.AsNoTracking()
                .Where(a => !a.IsDelete && a.PayableType == FinPayableAdjustmentPayableTypes.MedicalService
                    && a.Status == FinPayableAdjustmentStatuses.Approved
                    && a.MedicalServicePayableId != null && payableIds.Contains(a.MedicalServicePayableId.Value))
                .Select(a => new AdjRow(a.AdjustmentNumber, a.MedicalServicePayableId!.Value, a.Amount))
                .ToListAsync(ct);
        var adjustmentNumbers = approvedAdjustments.Select(a => a.AdjustmentNumber).ToList();

        var sourceIds = payableNumbers.Concat(paymentNumbers).Concat(adjustmentNumbers).Distinct().ToList();
        var typeCodes = new[]
        {
            FinAccountingEventTypeCodes.PengakuanHutangDokter, FinAccountingEventTypeCodes.PembayaranHutangDokter,
            FinAccountingEventTypeCodes.PenyesuaianHutang
        };
        var events = new List<EventRow>();
        if (sourceIds.Count > 0)
            events = await _db.FinAccountingEventOutboxes.AsNoTracking()
                .Where(e => !e.IsDelete && typeCodes.Contains(e.EventTypeCode) && sourceIds.Contains(e.SourceTransactionId))
                .Select(e => new EventRow(e.Id, e.EventNumber, e.EventTypeCode, e.SourceTransactionId, e.SourceVersion,
                    e.AccountingDate, e.Amount, e.DeliveryStatus, e.AccountingJournalNumber))
                .ToListAsync(ct);
        var eventsByKey = events.GroupBy(e => (e.TypeCode, e.SourceId)).ToDictionary(g => g.Key, g => g.ToList());

        var eventCounts = new Dictionary<(string Type, string Status), (int Count, decimal Amount)>();
        void CountEvent(string type, string status, decimal amount)
        {
            var key = (type, status);
            eventCounts.TryGetValue(key, out var current);
            eventCounts[key] = (current.Count + 1, current.Amount + amount);
        }

        decimal recognitionExpected = 0m, recognitionActual = 0m, paymentExpected = 0m, paymentActual = 0m;

        // Penilaian satu kejadian terhadap nilai dan tanggal yang diharapkan.
        void Evaluate(string typeCode, string sourceId, decimal expectedAmount, DateOnly? expectedDate, FeeRow? fee, PayableRow? payable,
            string? paymentNumber, ref decimal expectedSum, ref decimal actualSum)
        {
            expectedSum += expectedAmount;
            if (!eventsByKey.TryGetValue((typeCode, sourceId), out var matched) || matched.Count == 0)
            {
                CountEvent(typeCode, MissingEventStatus, expectedAmount);
                Add(ServiceFeeReconciliationCodes.AccountingEventMissing, ServiceFeeExceptionSeverities.Error,
                    "Kejadian akuntansi yang seharusnya lahir bersama fakta ini tidak ditemukan di kotak keluar Finance.", fee, payable,
                    paymentNumber, expected: expectedAmount);
                return;
            }

            if (matched.Count > 1)
                Add(ServiceFeeReconciliationCodes.AccountingEventDuplicate, ServiceFeeExceptionSeverities.Error,
                    $"Ada {matched.Count} kejadian akuntansi untuk fakta yang sama; risiko jurnal ganda.", fee, payable, paymentNumber,
                    matched[0], expected: 1m, actual: matched.Count);

            var ev = matched[0];
            CountEvent(typeCode, ev.Status, ev.Amount);
            actualSum += ev.Amount;

            if (ev.Status is FinAccountingEventDeliveryStatuses.Pending or FinAccountingEventDeliveryStatuses.HeldForFinalization
                or FinAccountingEventDeliveryStatuses.Sent)
                Add(ServiceFeeReconciliationCodes.AccountingEventPending, ServiceFeeExceptionSeverities.Warning,
                    "Kejadian akuntansi belum dikonfirmasi Accounting.", fee, payable, paymentNumber, ev);
            else if (ev.Status is FinAccountingEventDeliveryStatuses.Held or FinAccountingEventDeliveryStatuses.Failed)
                Add(ServiceFeeReconciliationCodes.AccountingEventFailed, ServiceFeeExceptionSeverities.Error,
                    "Kejadian akuntansi tertahan atau gagal; perlu ditangani pemilik integrasi, bukan dikirim ulang bebas.", fee, payable,
                    paymentNumber, ev);

            if (ev.Amount != expectedAmount)
                Add(ServiceFeeReconciliationCodes.AccountingEventAmountMismatch, ServiceFeeExceptionSeverities.Error,
                    "Nilai kejadian akuntansi berbeda dari nilai sumbernya.", fee, payable, paymentNumber, ev,
                    expected: expectedAmount, actual: ev.Amount);

            if (expectedDate != null && ev.AccountingDate != expectedDate)
                Add(ServiceFeeReconciliationCodes.AccountingEventDateMismatch, ServiceFeeExceptionSeverities.Warning,
                    "Tanggal akuntansi kejadian tidak sama dengan tanggal kewajiban (akhir periode jasa).", fee, payable, paymentNumber, ev);
        }

        foreach (var p in payables)
            Evaluate(FinAccountingEventTypeCodes.PengakuanHutangDokter, p.Number, p.Original, feeById[p.FeeId].PeriodEnd, feeById[p.FeeId],
                p, null, ref recognitionExpected, ref recognitionActual);

        foreach (var payment in paymentList)
        {
            var amount = payment.PaymentTotal - payment.PaymentDeposit;
            if (amount <= 0m) continue; // pembayaran nol tidak melahirkan kejadian (FinancePaymentService).
            Evaluate(FinAccountingEventTypeCodes.PembayaranHutangDokter, payment.PaymentNumber, amount, null, null, null,
                payment.PaymentNumber, ref paymentExpected, ref paymentActual);
        }

        // Penyesuaian utang disetujui: kontrak kejadian PENYESUAIAN-HUTANG belum ada (keputusan pemilik: hanya dilaporkan).
        foreach (var adj in approvedAdjustments)
        {
            if (eventsByKey.ContainsKey((FinAccountingEventTypeCodes.PenyesuaianHutang, adj.AdjustmentNumber))) continue;
            var payable = payables.First(p => p.Id == adj.PayableId);
            CountEvent(FinAccountingEventTypeCodes.PenyesuaianHutang, MissingEventStatus, adj.Amount);
            Add(ServiceFeeReconciliationCodes.AccountingEventNotEmitted, ServiceFeeExceptionSeverities.Warning,
                $"Penyesuaian utang {adj.AdjustmentNumber} sudah disetujui tetapi belum mengeluarkan kejadian akuntansi (menunggu kontrak Accounting).",
                feeById[payable.FeeId], payable, expected: null, actual: adj.Amount);
        }

        // Nomor jurnal yang dipakai lebih dari satu kejadian = jurnal ganda.
        foreach (var grp in events.Where(e => !string.IsNullOrWhiteSpace(e.JournalNumber)).GroupBy(e => e.JournalNumber!)
                     .Where(g => g.Count() > 1))
            Add(ServiceFeeReconciliationCodes.AccountingEventDuplicate, ServiceFeeExceptionSeverities.Error,
                $"{grp.Count()} kejadian berbeda memakai nomor jurnal yang sama.", null, ev: grp.First(), actual: grp.Count());

        // ── REC-14: bruto pajak ─────────────────────────────────────────────────────────────
        var doctorFeeIds = fees
            .Where(f => f.PayeeType == MdfPayeeTypes.Doctor && f.Status is MdfServiceFeeStatuses.Approved or MdfServiceFeeStatuses.HandedOff)
            .Select(f => f.Id)
            .ToList();
        if (doctorFeeIds.Count > 0)
        {
            var gross = await _taxReader.ReadAsync(doctorFeeIds, ct);
            foreach (var feeId in doctorFeeIds)
            {
                if (!gross.TryGetValue(feeId, out var g) || g.Amount != null) continue;
                Add(ServiceFeeReconciliationCodes.TaxGrossMissing, ServiceFeeExceptionSeverities.Error,
                    $"Bruto pajak dokter belum lengkap ({g.Missing.Count} butir belum terisi).", feeById[feeId], actual: g.Missing.Count);
            }
        }

        // ── Tie-out ─────────────────────────────────────────────────────────────────────────
        var feesWithPayable = payables.Select(p => p.FeeId).Distinct().ToList();
        response.TieOuts.Add(TieOut("FEE_DETAIL_VS_FEE_GROSS", "Rincian jasa vs jumlah kotor hasil jasa",
            "Rincian jasa (per rincian)", "Hasil jasa (per hasil jasa)", details.Sum(d => d.Calculated), fees.Sum(f => f.Gross)));
        response.TieOuts.Add(TieOut("FEE_FINAL_VS_PAYABLE", "Nilai akhir hasil jasa vs nilai efektif utang AP",
            "Hasil jasa yang punya utang", "Utang AP (awal − disesuaikan)",
            feesWithPayable.Sum(id => feeById[id].Final), payables.Sum(p => p.Original - p.Adjusted)));
        response.TieOuts.Add(TieOut("PAYABLE_VS_RECOGNITION_EVENTS", "Utang diakui vs kejadian pengakuan",
            "Utang AP (nilai awal)", "Kejadian PENGAKUAN-HUTANG-DOKTER", recognitionExpected, recognitionActual));
        response.TieOuts.Add(TieOut("PAYABLE_PAID_VS_ALLOCATIONS", "Terbayar pada utang vs alokasi pembayaran",
            "Utang AP (terbayar)", "Alokasi pembayaran Paid (bersih pembalikan)", payables.Sum(p => p.Paid), paidAllocatedByPayable.Values.Sum()));
        response.TieOuts.Add(TieOut("PAYMENT_VS_PAYMENT_EVENTS", "Pembayaran jasa vs kejadian pembayaran",
            "Pembayaran Paid (total − deposit)", "Kejadian PEMBAYARAN-HUTANG-DOKTER", paymentExpected, paymentActual));

        response.EventStatuses = eventCounts
            .Select(kv => new ServiceFeeReconciliationEventStatusCount
            {
                EventTypeCode = kv.Key.Type, DeliveryStatus = kv.Key.Status, Count = kv.Value.Count, Amount = kv.Value.Amount
            })
            .OrderBy(x => x.EventTypeCode, StringComparer.Ordinal).ThenBy(x => x.DeliveryStatus, StringComparer.Ordinal)
            .ToList();

        Complete(response, all, codeFilter, ownerFilter, maxRows);
        return response;
    }

    private static ServiceFeeReconciliationTieOut TieOut(
        string key, string label, string leftSource, string rightSource, decimal left, decimal right) => new()
    {
        Key = key, Label = label, LeftSource = leftSource, RightSource = rightSource, Left = left, Right = right,
        Difference = left - right, Matches = left == right
    };

    /// <summary>Hitungan per butir REC selalu dari seluruh pengecualian; hanya daftar baris yang disaring dan dibatasi.</summary>
    private static void Complete(
        ServiceFeeReconciliationResponse response, List<ServiceFeeReconciliationRow> all, string? codeFilter, string? ownerFilter, int maxRows)
    {
        response.ExceptionCount = all.Count;
        var countByCode = all.GroupBy(r => r.Code).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);

        response.Checks = Definitions.Select(d =>
        {
            var count = d.Codes.Sum(c => countByCode.GetValueOrDefault(c));
            return new ServiceFeeReconciliationCheck
            {
                RecId = d.RecId,
                Title = d.Title,
                OwnerModule = d.Owner,
                Codes = [.. d.Codes],
                ExceptionCount = count,
                Status = d.NotCoveredNote != null
                    ? ServiceFeeReconciliationStatuses.NotCovered
                    : count > 0 ? ServiceFeeReconciliationStatuses.Exception : ServiceFeeReconciliationStatuses.Ok,
                Note = d.NotCoveredNote ?? d.Note
            };
        }).ToList();

        IEnumerable<ServiceFeeReconciliationRow> rows = all;
        if (codeFilter != null) rows = rows.Where(r => r.Code == codeFilter);
        if (ownerFilter != null) rows = rows.Where(r => r.OwnerModule == ownerFilter);
        response.Rows = rows
            .OrderBy(r => r.Severity == ServiceFeeExceptionSeverities.Error ? 0 : 1)
            .ThenBy(r => r.RecId, StringComparer.Ordinal)
            .ThenBy(r => r.Code, StringComparer.Ordinal)
            .ThenBy(r => r.FeeNumber ?? r.PaymentNumber ?? r.EventNumber, StringComparer.Ordinal)
            .Take(maxRows)
            .ToList();
    }
}

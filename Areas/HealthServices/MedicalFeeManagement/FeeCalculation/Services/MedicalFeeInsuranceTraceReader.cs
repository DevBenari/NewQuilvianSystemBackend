using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>
    /// Membaca jejak penjamin dan cakupan untuk baris tagihan sumber jasa medis. Keputusan cakupan tetap milik Billing:
    /// layanan ini hanya membaca kalkulasi yang sudah terkunci (<c>BilCalculationVersion</c> versi berjalan) dan tidak pernah
    /// menghitung ulang cakupan dari master yang berlaku sekarang. Tidak menulis apa pun.
    /// </summary>
    public sealed class MedicalFeeInsuranceTraceReader
    {
        private readonly ApplicationDbContext _dbContext;

        public MedicalFeeInsuranceTraceReader(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// Jejak per id baris tagihan. <paramref name="includeRestricted"/> = false hanya mengisi kelengkapan jejak, jenis
        /// penjamin, dan alasan cakupan; nama penjamin, harga kontrak, serta nominal tagihan tidak dibaca sama sekali.
        /// </summary>
        public async Task<IReadOnlyDictionary<Guid, MedicalFeeInsuranceTraceResponse>> ReadAsync(
            IReadOnlyCollection<Guid> invoiceItemIds,
            bool includeRestricted,
            CancellationToken ct)
        {
            var result = new Dictionary<Guid, MedicalFeeInsuranceTraceResponse>();
            var ids = invoiceItemIds.Distinct().ToList();
            if (ids.Count == 0)
            {
                return result;
            }

            var items = await _dbContext.BilInvoiceItems.AsNoTracking()
                .Include(i => i.Invoice)
                .Where(i => ids.Contains(i.Id))
                .ToDictionaryAsync(i => i.Id, ct);

            var invoiceIds = items.Values.Select(i => i.InvoiceId).Distinct().ToList();
            var versions = await _dbContext.BilCalculationVersions.AsNoTracking()
                .Where(v => invoiceIds.Contains(v.InvoiceId) && !v.IsDelete && v.VersionNo == v.Invoice.CurrentCalculationVersion)
                .ToListAsync(ct);
            var snapshots = versions
                .GroupBy(v => v.InvoiceId)
                .ToDictionary(g => g.Key, g => ReadSnapshot(g.First()));

            var payers = includeRestricted
                ? await ReadPayersAsync(items.Values.Select(i => i.Invoice.EncounterId).Distinct().ToList(), ct)
                : new List<PayerRow>();
            var orders = includeRestricted
                ? await ReadProcedureOrdersAsync(items.Values, ct)
                : new Dictionary<string, OrderRow>(StringComparer.OrdinalIgnoreCase);

            foreach (var id in ids)
            {
                if (!items.TryGetValue(id, out var item))
                {
                    result[id] = new MedicalFeeInsuranceTraceResponse { TraceStatus = MdfInsuranceTraceStatuses.BillingItemNotFound };
                    continue;
                }

                snapshots.TryGetValue(item.InvoiceId, out var snapshot);
                var line = snapshot?.FindLine(item.Id);

                var trace = new MedicalFeeInsuranceTraceResponse
                {
                    TraceStatus = ResolveStatus(item, snapshot, line),
                    PayerKind = snapshot?.PayerKind,
                    CoverageReasonCode = line?.CoverageReason
                };
                result[id] = trace;

                if (!includeRestricted)
                {
                    continue;
                }

                trace.InvoiceNumber = item.Invoice.InvoiceNumber;
                trace.InvoiceStatus = item.Invoice.Status;
                trace.CalculationVersionNo = snapshot?.VersionNo;
                trace.BillingQuantity = item.Quantity;
                trace.BillingUnitPrice = item.UnitPrice;
                trace.BillingGrossAmount = item.Quantity * item.UnitPrice;

                if (line != null)
                {
                    var covered = line.ItemPrimaryAmount + line.TaxPrimaryAmount;
                    var unresolved = line.ItemUnresolvedAmount + line.TaxUnresolvedAmount;
                    var nonBillable = line.ItemNonBillableResidualAmount + line.TaxNonBillableResidualAmount;

                    trace.BillingDiscountAmount = line.ItemDiscount;
                    trace.CoveredAmount = covered;
                    trace.UnresolvedCoverageAmount = unresolved;
                    trace.NonBillableAmount = nonBillable;
                    trace.PatientPayAmount = line.NetAmount + line.TaxAmount - covered - unresolved - nonBillable;
                }

                ApplyPayer(trace, payers, item.Invoice.EncounterId);

                if (trace.PayerKind != "CASH" && item.SourceDomain == MdfServiceSourceDomains.Procedure &&
                    orders.TryGetValue(item.SourceDetailId, out var order))
                {
                    trace.InsuranceContractPrice = order.InsuranceContractPrice;
                    trace.OrderCoverageStatus = order.CoverageStatus;
                    trace.OrderNeedsApproval = order.IsNeedApproval;
                    trace.OrderIsApproved = order.IsApproved;
                }
            }

            return result;
        }

        private static string ResolveStatus(BilInvoiceItem item, Snapshot? snapshot, CalculationItemResponse? line)
        {
            if (item.IsDelete || item.Status != BillingInvoiceItemStatuses.Active)
            {
                return MdfInsuranceTraceStatuses.BillingItemVoided;
            }

            // Tagihan yang diselesaikan lewat write-off tetap sudah difinalkan; kalkulasinya terkunci dan boleh dibaca.
            if (item.Invoice.Status != BillingInvoiceStatuses.Final &&
                item.Invoice.Status != BillingInvoiceStatuses.Closed &&
                item.Invoice.Status != BillingInvoiceStatuses.SettledByWriteOff)
            {
                return MdfInsuranceTraceStatuses.InvoiceNotFinal;
            }

            if (snapshot == null)
            {
                return MdfInsuranceTraceStatuses.SnapshotUnavailable;
            }

            return line == null
                ? MdfInsuranceTraceStatuses.ItemBreakdownUnavailable
                : MdfInsuranceTraceStatuses.Available;
        }

        private static Snapshot? ReadSnapshot(BilCalculationVersion version)
        {
            if (!version.IsLocked)
            {
                return null;
            }

            var breakdown = BillingCalculationService.DeserializeBreakdown(version.BreakdownSnapshot);

            // Kalkulasi lama tidak menyimpan payerKind; nilai bawaan DTO ("CASH") tidak boleh terbaca sebagai pasien umum.
            var hasPayerKind = version.BreakdownSnapshot?.Contains("\"payerKind\"", StringComparison.OrdinalIgnoreCase) == true;

            return new Snapshot(
                version.VersionNo,
                hasPayerKind ? breakdown.PayerKind : null,
                breakdown.Coverage.IsPerItemAllocationAvailable
                    ? breakdown.Items.GroupBy(i => i.InvoiceItemId).ToDictionary(g => g.Key, g => g.First())
                    : new Dictionary<Guid, CalculationItemResponse>());
        }

        private async Task<List<PayerRow>> ReadPayersAsync(List<Guid> encounterIds, CancellationToken ct) =>
            await _dbContext.RegPatientEncounterGuarantors.AsNoTracking()
                .Where(g => encounterIds.Contains(g.EncounterId) && g.IsActive && !g.IsDelete)
                .OrderByDescending(g => g.IsPrimary)
                .ThenBy(g => g.Priority)
                .Select(g => new PayerRow(
                    g.EncounterId,
                    g.PaymentType,
                    g.InsuranceProviderId,
                    g.InsuranceProvider != null ? g.InsuranceProvider.InsuranceProviderName : null,
                    g.PaymentSourceNameSnapshot))
                .ToListAsync(ct);

        private static void ApplyPayer(MedicalFeeInsuranceTraceResponse trace, List<PayerRow> payers, Guid encounterId)
        {
            EncounterPaymentType? paymentType = trace.PayerKind switch
            {
                "INSURANCE" => EncounterPaymentType.Insurance,
                "COMPANY_GUARANTOR" => EncounterPaymentType.CompanyGuarantor,
                _ => null
            };

            if (paymentType == null)
            {
                return;
            }

            var payer = payers.FirstOrDefault(p => p.EncounterId == encounterId && p.PaymentType == paymentType);
            if (payer == null)
            {
                return;
            }

            trace.InsuranceProviderId = paymentType == EncounterPaymentType.Insurance ? payer.InsuranceProviderId : null;
            trace.PayerName = payer.ProviderName ?? payer.SourceNameSnapshot;
        }

        private async Task<Dictionary<string, OrderRow>> ReadProcedureOrdersAsync(
            IEnumerable<BilInvoiceItem> items,
            CancellationToken ct)
        {
            var procedureIds = items
                .Where(i => i.SourceDomain == MdfServiceSourceDomains.Procedure)
                .Select(i => Guid.TryParse(i.SourceDetailId, out var id) ? id : Guid.Empty)
                .Where(id => id != Guid.Empty)
                .Distinct()
                .ToList();

            if (procedureIds.Count == 0)
            {
                return new Dictionary<string, OrderRow>(StringComparer.OrdinalIgnoreCase);
            }

            var rows = await _dbContext.TrxPatientProcedures.AsNoTracking()
                .Where(p => procedureIds.Contains(p.Id))
                .Select(p => new OrderRow(p.Id, p.InsuranceContractPrice, p.CoverageStatus, p.IsNeedApproval, p.IsApproved))
                .ToListAsync(ct);

            return rows.ToDictionary(r => r.Id.ToString(), r => r, StringComparer.OrdinalIgnoreCase);
        }

        private sealed record Snapshot(int VersionNo, string? PayerKind, Dictionary<Guid, CalculationItemResponse> Lines)
        {
            public CalculationItemResponse? FindLine(Guid invoiceItemId) =>
                Lines.TryGetValue(invoiceItemId, out var line) ? line : null;
        }

        private sealed record PayerRow(
            Guid EncounterId,
            EncounterPaymentType PaymentType,
            Guid? InsuranceProviderId,
            string? ProviderName,
            string? SourceNameSnapshot);

        private sealed record OrderRow(
            Guid Id,
            decimal? InsuranceContractPrice,
            string CoverageStatus,
            bool IsNeedApproval,
            bool IsApproved);
    }
}

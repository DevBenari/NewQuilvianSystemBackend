using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>
    /// Membaca dasar harga dan tanggal bisnis baris tagihan Billing untuk rincian hasil jasa (MDF-BE-02/06, master plan Fase 5).
    /// BACA-SAJA: hanya membaca kolom snapshot yang sudah dikunci Billing (Fase 4) dan tidak pernah menghitung ulang harga.
    /// Tidak memuat nominal Unit Cost/komponen; nominal bagi hasil tetap berasal dari rincian itu sendiri.
    /// </summary>
    public static class MedicalFeeDetailBasisReader
    {
        public static async Task<IReadOnlyDictionary<Guid, MedicalFeeDetailBasisResponse>> ReadAsync(
            ApplicationDbContext dbContext,
            IReadOnlyCollection<Guid> invoiceItemIds,
            CancellationToken ct)
        {
            var result = new Dictionary<Guid, MedicalFeeDetailBasisResponse>();
            var ids = invoiceItemIds.Where(id => id != Guid.Empty).Distinct().ToList();
            if (ids.Count == 0)
            {
                return result;
            }

            var rows = await dbContext.BilInvoiceItems.AsNoTracking()
                .Where(i => ids.Contains(i.Id))
                .Select(i => new
                {
                    i.Id,
                    InvoiceNumber = i.Invoice.InvoiceNumber,
                    i.Invoice.InvoiceDate,
                    i.Invoice.InvoiceBusinessDate,
                    i.PricingBasis,
                    i.PricingMode,
                    i.PricingTariffCode,
                    i.PricingTariffEffectiveStart,
                    i.PricingTariffEffectiveEnd,
                    i.PricingSnapshotVersion
                })
                .ToListAsync(ct);

            foreach (var row in rows)
            {
                DateTime? businessDate = row.InvoiceBusinessDate;
                var derived = false;
                if (businessDate is null && row.InvoiceDate.HasValue)
                {
                    businessDate = BillingBusinessDate.FromInstant(row.InvoiceDate.Value);
                    derived = true;
                }

                result[row.Id] = new MedicalFeeDetailBasisResponse
                {
                    InvoiceNumber = row.InvoiceNumber,
                    InvoiceBusinessDate = businessDate.HasValue ? DateOnly.FromDateTime(businessDate.Value) : null,
                    InvoiceBusinessDateIsDerived = derived,
                    HasPricingSnapshot = row.PricingBasis != null,
                    PricingBasis = row.PricingBasis,
                    PricingBasisLabel = BasisLabel(row.PricingBasis),
                    PricingMode = row.PricingMode,
                    PricingTariffCode = row.PricingTariffCode,
                    PricingTariffEffectiveStart = row.PricingTariffEffectiveStart.HasValue
                        ? DateOnly.FromDateTime(row.PricingTariffEffectiveStart.Value) : null,
                    PricingTariffEffectiveEnd = row.PricingTariffEffectiveEnd.HasValue
                        ? DateOnly.FromDateTime(row.PricingTariffEffectiveEnd.Value) : null,
                    PricingSnapshotVersion = row.PricingSnapshotVersion
                };
            }

            return result;
        }

        public static string BasisLabel(string? basis) => basis switch
        {
            BillingPricingBases.TariffNormalPrice => "Harga normal tarif",
            BillingPricingBases.NonTariffPrice => "Harga non-tarif",
            null => "Tagihan sebelum pencatatan dasar harga",
            _ => basis
        };
    }
}

using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>Penjamin yang menanggung satu baris tagihan: jenisnya dan, untuk asuransi, perusahaan asuransinya.</summary>
    public sealed record MedicalFeePayerScope(string Kind, Guid? InsuranceProviderId);

    /// <summary>
    /// Membaca penjamin per baris tagihan untuk memilih aturan persentase jasa dokter yang sesuai penjamin. Sumbernya
    /// penanggung aktif per baris (<c>BilInvoiceItemPayerAssignment</c>), milik Billing; layanan ini hanya membaca dan tidak
    /// pernah menulis atau menghitung ulang cakupan. Baris tanpa penanggung aktif tidak muncul pada hasil (penjamin tidak
    /// diketahui), sehingga hanya cocok dengan aturan "semua penjamin".
    /// </summary>
    public sealed class MedicalFeePayerScopeReader
    {
        private readonly ApplicationDbContext _dbContext;

        public MedicalFeePayerScopeReader(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyDictionary<Guid, MedicalFeePayerScope>> ReadAsync(
            IReadOnlyCollection<Guid> invoiceItemIds,
            CancellationToken ct)
        {
            var result = new Dictionary<Guid, MedicalFeePayerScope>();
            var ids = invoiceItemIds.Where(id => id != Guid.Empty).Distinct().ToList();
            if (ids.Count == 0)
            {
                return result;
            }

            var rows = await _dbContext.BilInvoiceItemPayerAssignments.AsNoTracking()
                .Where(a => ids.Contains(a.InvoiceItemId) && a.IsActive && !a.IsDelete)
                .Select(a => new
                {
                    a.InvoiceItemId,
                    a.PayerKind,
                    InsuranceProviderId = a.EncounterGuarantor != null ? a.EncounterGuarantor.InsuranceProviderId : null
                })
                .ToListAsync(ct);

            foreach (var row in rows)
            {
                var kind = MdfSharingPayerKinds.Normalize(row.PayerKind);
                if (kind == null || !MdfSharingPayerKinds.All.Contains(kind) || result.ContainsKey(row.InvoiceItemId))
                {
                    continue;
                }

                result[row.InvoiceItemId] = new MedicalFeePayerScope(
                    kind,
                    kind == MdfSharingPayerKinds.Insurance ? row.InsuranceProviderId : null);
            }

            return result;
        }
    }
}

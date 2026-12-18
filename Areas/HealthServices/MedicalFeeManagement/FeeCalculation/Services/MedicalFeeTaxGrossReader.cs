using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>Bruto PPh 21 satu hasil jasa dokter. <c>Amount</c> null berarti belum lengkap; lihat <c>Missing</c>.</summary>
    public sealed record MedicalFeeTaxGross(decimal? Amount, IReadOnlyList<string> Missing);

    /// <summary>
    /// K-18 (PAY-BE-FIX-049): bruto PPh 21 jasa dokter dibaca Finance lewat layanan ini, bukan dari tabel Medical Fee langsung
    /// (MDF-DES-018, Rule 7.1). Bruto = komponen jasa dokter − diskon yang ditanggung dokter, sebelum bagi hasil, ditambah
    /// bagian pajak koreksi yang sudah disetujui sebelum penyerahan, serta koreksi sesudah penyerahan yang penyesuaian
    /// utangnya sudah disetujui Finance (hanya saat itu utang berubah; lihat FinanceMedicalServicePayableAdjustmentService).
    /// Pembagi pro-rata di FinanceMedicalServiceTaxService memakai nilai utang efektif (Original − Adjusted) supaya konsisten.
    /// </summary>
    public sealed class MedicalFeeTaxGrossReader
    {
        private readonly ApplicationDbContext _dbContext;

        public MedicalFeeTaxGrossReader(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IReadOnlyDictionary<Guid, MedicalFeeTaxGross>> ReadAsync(
            IReadOnlyCollection<Guid> serviceFeeIds,
            CancellationToken ct)
        {
            var details = await _dbContext.MdfServiceFeeDetails.AsNoTracking()
                .Where(d => serviceFeeIds.Contains(d.ServiceFeeId) && !d.IsDelete)
                .Select(d => new
                {
                    d.ServiceFeeId,
                    d.DoctorServiceGrossAmount,
                    d.DoctorDiscountAmount,
                    d.DoctorServiceNote,
                    d.ServiceDate,
                    d.SourceDomain,
                    TariffName = d.Tariff != null ? d.Tariff.TariffName : null
                })
                .ToListAsync(ct);

            var adjustments = await _dbContext.MdfServiceFeeAdjustments.AsNoTracking()
                .Where(a => serviceFeeIds.Contains(a.ServiceFeeId) && !a.IsDelete
                    && a.Status == MdfAdjustmentStatuses.Approved)
                .Select(a => new { a.Id, a.ServiceFeeId, a.AdjustmentNumber, a.TaxGrossAmount, a.ApprovedAt })
                .ToListAsync(ct);

            // Koreksi yang disetujui SESUDAH penyerahan hanya mengubah utang bila penyesuaian utangnya (FinPayableAdjustment) sudah
            // disetujui Finance. Selama masih REQUESTED/REJECTED, utang tidak berubah sehingga bruto pajaknya pun tidak ikut.
            var adjustmentIds = adjustments.Select(a => a.Id).ToList();
            var appliedToPayable = adjustmentIds.Count == 0
                ? new HashSet<Guid>()
                : (await _dbContext.FinPayableAdjustments.AsNoTracking()
                    .Where(f => !f.IsDelete && f.Status == FinPayableAdjustmentStatuses.Approved
                        && f.MdfServiceFeeAdjustmentId != null && adjustmentIds.Contains(f.MdfServiceFeeAdjustmentId.Value))
                    .Select(f => f.MdfServiceFeeAdjustmentId!.Value)
                    .ToListAsync(ct)).ToHashSet();

            var handoffs = await _dbContext.MdfFinanceHandoffs.AsNoTracking()
                .Where(h => serviceFeeIds.Contains(h.ServiceFeeId) && !h.IsDelete
                    && h.Status != MdfFinanceHandoffStatuses.Withdrawn)
                .Select(h => new { h.ServiceFeeId, h.CreateDateTime })
                .ToListAsync(ct);

            var result = new Dictionary<Guid, MedicalFeeTaxGross>();
            foreach (var feeId in serviceFeeIds.Distinct())
            {
                var feeDetails = details.Where(d => d.ServiceFeeId == feeId).ToList();
                var handedOffAt = handoffs.Where(h => h.ServiceFeeId == feeId)
                    .Select(h => (DateTime?)h.CreateDateTime).FirstOrDefault();
                var feeAdjustments = adjustments
                    .Where(a => a.ServiceFeeId == feeId
                        && (handedOffAt == null || a.ApprovedAt <= handedOffAt || appliedToPayable.Contains(a.Id)))
                    .ToList();

                var missing = feeDetails
                    .Where(d => d.DoctorServiceGrossAmount == null)
                    .Select(d => $"{d.TariffName ?? d.SourceDomain} {d.ServiceDate:dd-MM-yyyy}"
                        + (string.IsNullOrWhiteSpace(d.DoctorServiceNote) ? string.Empty : $" ({d.DoctorServiceNote})"))
                    .Concat(feeAdjustments.Where(a => a.TaxGrossAmount == null).Select(a => $"koreksi {a.AdjustmentNumber}"))
                    .ToList();

                if (feeDetails.Count == 0 && feeAdjustments.Count == 0)
                    missing.Add("rincian jasa tidak ditemukan");

                var amount = feeDetails.Sum(d => (d.DoctorServiceGrossAmount ?? 0m) - (d.DoctorDiscountAmount ?? 0m))
                    + feeAdjustments.Sum(a => a.TaxGrossAmount ?? 0m);
                if (missing.Count == 0 && amount < 0m)
                    missing.Add("bruto pajak bernilai negatif; periksa koreksinya");

                result[feeId] = new MedicalFeeTaxGross(missing.Count == 0 ? amount : null, missing);
            }

            return result;
        }
    }
}

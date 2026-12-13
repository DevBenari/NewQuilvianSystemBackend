using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.MasterData.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>Angka jasa dokter untuk satu rincian jasa.</summary>
    /// <param name="CalculatedAmount">Hak jasa sesudah dikurangi diskon yang ditanggung dokter itu (MF-DEC-013).</param>
    /// <param name="GrossAmount">Komponen jasa dokter baris tagihan; <c>null</c> bila tidak dapat ditentukan.</param>
    /// <param name="DiscountAmount">Diskon yang ditanggung dokter penerima pada rincian ini.</param>
    /// <param name="Note">Alasan komponen tidak dapat ditentukan otomatis.</param>
    internal sealed record MedicalFeeDoctorServiceFigure(
        decimal CalculatedAmount,
        decimal? GrossAmount,
        decimal? DiscountAmount,
        string? Note);

    /// <summary>
    /// K-18 / K-19 / MF-DEC-013 (PAY-BE-FIX-049): komponen jasa dokter diambil dari salinan pada baris tagihan, dan diskon
    /// dari pernyataan dokter penerima sendiri. Bila angkanya tidak dapat ditentukan tanpa menebak (tarif belum punya
    /// komponen, lebih dari satu dokter pada satu baris, diskon ditanggung dokter lain), komponen dibiarkan kosong beserta
    /// alasannya sehingga Finance menahan pembayaran sampai diisi manual. Komponen tidak pernah dianggap seluruh tarif.
    /// </summary>
    internal sealed class MedicalFeeDoctorServiceFigures
    {
        private readonly Dictionary<Guid, (decimal Quantity, decimal? DoctorServiceAmount)> _items;
        private readonly Dictionary<Guid, int> _doctorRowCounts;
        private readonly Dictionary<(Guid ItemId, Guid DoctorId), decimal> _borne;
        private readonly HashSet<(Guid ItemId, Guid DoctorId)> _unassignedBorne;
        private readonly Dictionary<(Guid ItemId, Guid DoctorId), decimal> _remainingDeduction;

        private MedicalFeeDoctorServiceFigures(
            Dictionary<Guid, (decimal, decimal?)> items,
            Dictionary<Guid, int> doctorRowCounts,
            Dictionary<(Guid, Guid), decimal> borne,
            HashSet<(Guid, Guid)> unassignedBorne)
        {
            _items = items;
            _doctorRowCounts = doctorRowCounts;
            _borne = borne;
            _unassignedBorne = unassignedBorne;
            _remainingDeduction = new Dictionary<(Guid, Guid), decimal>(borne);
        }

        public static async Task<MedicalFeeDoctorServiceFigures> LoadAsync(
            ApplicationDbContext dbContext,
            IReadOnlyCollection<AdaptedServiceItem> services,
            CancellationToken ct)
        {
            var doctorRows = services
                .Where(x => x.PayeeType == MdfPayeeTypes.Doctor && x.InvoiceItemId.HasValue)
                .ToList();
            var itemIds = doctorRows.Select(x => x.InvoiceItemId!.Value).Distinct().ToList();

            var items = await dbContext.BilInvoiceItems.AsNoTracking()
                .Where(x => itemIds.Contains(x.Id))
                .Select(x => new { x.Id, x.Quantity, x.DoctorServiceAmount })
                .ToDictionaryAsync(x => x.Id, x => (x.Quantity, x.DoctorServiceAmount), ct);

            // Hanya diskon berlaku yang membebani dokter: jenis DOCTOR, atau porsi yang dinyatakan dokter pada promo item.
            var discounts = await dbContext.BilDiscountApplications.AsNoTracking()
                .Where(x => x.InvoiceItemId.HasValue && itemIds.Contains(x.InvoiceItemId.Value) && !x.IsDelete
                    && x.ApprovalStatus == BillingDiscountApprovalStatuses.Approved
                    && (x.DiscountType == DiscountPolicyValues.Doctor || x.DoctorServicePortionAmount > 0))
                .Select(x => new
                {
                    ItemId = x.InvoiceItemId!.Value,
                    x.DiscountType,
                    x.Amount,
                    x.DoctorServicePortionAmount,
                    x.ApprovedBy
                })
                .ToListAsync(ct);

            var approverIds = discounts.Where(x => x.ApprovedBy.HasValue)
                .Select(x => x.ApprovedBy!.Value).Distinct().ToList();
            var approverDoctors = await dbContext.Users.AsNoTracking()
                .Where(x => approverIds.Contains(x.Id) && x.DoctorId != null)
                .ToDictionaryAsync(x => x.Id, x => x.DoctorId!.Value, ct);

            var doctorsByItem = doctorRows
                .Where(x => x.PayeeReferenceId.HasValue)
                .GroupBy(x => x.InvoiceItemId!.Value)
                .ToDictionary(g => g.Key, g => g.Select(x => x.PayeeReferenceId!.Value).Distinct().ToList());

            var borne = new Dictionary<(Guid, Guid), decimal>();
            var unassignedBorne = new HashSet<(Guid, Guid)>();
            foreach (var discount in discounts)
            {
                var amount = discount.DiscountType == DiscountPolicyValues.Doctor
                    ? discount.Amount
                    : discount.DoctorServicePortionAmount ?? 0m;
                if (!doctorsByItem.TryGetValue(discount.ItemId, out var doctors)) continue;

                if (discount.ApprovedBy.HasValue
                    && approverDoctors.TryGetValue(discount.ApprovedBy.Value, out var approverDoctorId)
                    && doctors.Contains(approverDoctorId))
                {
                    var key = (discount.ItemId, approverDoctorId);
                    borne[key] = borne.GetValueOrDefault(key) + amount;
                }
                else
                {
                    // Ditanggung dokter lain (mis. DPJP) daripada penerima baris ini: bruto penerima tidak dapat dipastikan.
                    foreach (var doctorId in doctors)
                        unassignedBorne.Add((discount.ItemId, doctorId));
                }
            }

            var rowCounts = doctorRows
                .GroupBy(x => x.InvoiceItemId!.Value)
                .ToDictionary(g => g.Key, g => g.Count());

            return new MedicalFeeDoctorServiceFigures(items, rowCounts, borne, unassignedBorne);
        }

        /// <summary>Dipanggil sekali per rincian yang benar-benar dihitung, sesudah persentase bagi hasil diterapkan.</summary>
        public MedicalFeeDoctorServiceFigure Resolve(AdaptedServiceItem service, decimal sharedAmount)
        {
            if (service.PayeeType != MdfPayeeTypes.Doctor || !service.PayeeReferenceId.HasValue)
                return new MedicalFeeDoctorServiceFigure(sharedAmount, null, null, null);

            if (!service.InvoiceItemId.HasValue || !_items.TryGetValue(service.InvoiceItemId.Value, out var item))
                return new MedicalFeeDoctorServiceFigure(sharedAmount, null, null,
                    "Rincian ini tidak terhubung ke baris tagihan.");

            var itemId = service.InvoiceItemId.Value;
            var key = (itemId, service.PayeeReferenceId.Value);

            // Diskon dipotong sekali per dokter per baris tagihan, walaupun dokter itu punya lebih dari satu rincian.
            var deduction = Math.Min(_remainingDeduction.GetValueOrDefault(key), sharedAmount);
            if (deduction > 0m)
                _remainingDeduction[key] -= deduction;
            var calculated = sharedAmount - deduction;

            var singleDoctorRow = _doctorRowCounts.GetValueOrDefault(itemId) == 1;
            var discount = singleDoctorRow ? _borne.GetValueOrDefault(key) : deduction;

            if (!singleDoctorRow)
                return new MedicalFeeDoctorServiceFigure(calculated, null, discount,
                    "Satu baris tagihan punya lebih dari satu rincian jasa dokter; pembagian komponen jasa dokter belum ditentukan.");

            if (_unassignedBorne.Contains(key))
                return new MedicalFeeDoctorServiceFigure(calculated, null, discount,
                    "Ada diskon yang ditanggung dokter lain pada baris tagihan ini.");

            if (item.DoctorServiceAmount is not decimal perUnit)
                return new MedicalFeeDoctorServiceFigure(calculated, null, discount,
                    "Komponen jasa dokter belum tercatat pada baris tagihan (lengkapi master tarif atau isi manual).");

            var gross = Math.Round(perUnit * item.Quantity, 2, MidpointRounding.AwayFromZero);
            return discount > gross
                ? new MedicalFeeDoctorServiceFigure(calculated, null, discount,
                    "Diskon yang ditanggung dokter melebihi komponen jasa dokter.")
                : new MedicalFeeDoctorServiceFigure(calculated, gross, discount, null);
        }
    }
}

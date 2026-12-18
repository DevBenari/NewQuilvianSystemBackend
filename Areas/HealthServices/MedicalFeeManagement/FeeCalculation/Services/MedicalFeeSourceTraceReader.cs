using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services
{
    /// <summary>
    /// Mencari hak jasa medis dan layanan tertahan dari satu baris tagihan atau satu invoice Billing (MDF-BE-12, master plan Fase 5).
    /// BACA-SAJA: AsNoTracking, tidak menghitung ulang, tidak menulis. Nama penerima hanya untuk petugas; penerima jasa yang
    /// dibatasi hanya melihat haknya sendiri dan tidak melihat layanan tertahan milik orang lain.
    /// </summary>
    public sealed class MedicalFeeSourceTraceReader
    {
        private readonly ApplicationDbContext _dbContext;

        public MedicalFeeSourceTraceReader(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<MedicalFeeSourceTraceResponse> ReadAsync(
            Guid? invoiceId, Guid? invoiceItemId, MedicalFeeActorContext? actorContext, CancellationToken ct)
        {
            if (!invoiceId.HasValue && !invoiceItemId.HasValue)
            {
                throw new ArgumentException("Isi invoiceId atau invoiceItemId.");
            }

            var unrestricted = actorContext == null || actorContext.IsUnrestricted;
            var restrictedPayee = actorContext?.RestrictedPayeeReferenceId ?? Guid.Empty;

            // Baris tagihan yang dicari. Invoice dipakai bila baris tidak disebut; baris yang disebut harus milik invoice itu.
            var itemQuery = _dbContext.BilInvoiceItems.AsNoTracking().AsQueryable();
            if (invoiceItemId.HasValue)
            {
                itemQuery = itemQuery.Where(i => i.Id == invoiceItemId.Value);
            }
            if (invoiceId.HasValue)
            {
                itemQuery = itemQuery.Where(i => i.InvoiceId == invoiceId.Value);
            }

            var itemIds = await itemQuery.Select(i => i.Id).ToListAsync(ct);
            var response = new MedicalFeeSourceTraceResponse
            {
                InvoiceId = invoiceId,
                InvoiceItemId = invoiceItemId,
                IsRestrictedView = !unrestricted
            };
            if (itemIds.Count == 0)
            {
                return response;
            }

            var rights = await _dbContext.MdfServiceFeeDetails.AsNoTracking()
                .Where(d => !d.IsDelete && d.InvoiceItemId != null && itemIds.Contains(d.InvoiceItemId.Value)
                            && d.ServiceFee != null && !d.ServiceFee.IsDelete
                            && d.ServiceFee.Period != null && !d.ServiceFee.Period.IsDelete
                            && (unrestricted || d.ServiceFee.PayeeReferenceId == restrictedPayee))
                .OrderBy(d => d.ServiceDate).ThenBy(d => d.SourceDetailId)
                .Select(d => new
                {
                    d.Id,
                    d.ServiceFeeId,
                    FeeNumber = d.ServiceFee!.FeeNumber,
                    d.ServiceFee.PeriodId,
                    PeriodCode = d.ServiceFee.Period!.PeriodCode,
                    FeeStatus = d.ServiceFee.Status,
                    d.ServiceFee.PaymentRoute,
                    d.ServiceFee.PayeeType,
                    d.ServiceFee.PayeeReferenceId,
                    InvoiceItemId = d.InvoiceItemId!.Value,
                    d.SourceDomain,
                    d.SourceDetailId,
                    d.ServiceDate,
                    RoleCode = d.Role != null ? d.Role.RoleCode : string.Empty,
                    RoleName = d.Role != null ? d.Role.RoleName : null,
                    d.SharingBaseType,
                    d.BaseAmount,
                    d.SharingPercentage,
                    d.CalculatedAmount
                })
                .ToListAsync(ct);

            var names = unrestricted
                ? await ResolveNamesAsync(rights.Select(r => (r.PayeeType, r.PayeeReferenceId)).Distinct().ToList(), ct)
                : new Dictionary<Guid, string>();

            foreach (var r in rights)
            {
                response.Rights.Add(new MedicalFeeSourceTraceRight
                {
                    DetailId = r.Id,
                    ServiceFeeId = r.ServiceFeeId,
                    FeeNumber = r.FeeNumber,
                    PeriodId = r.PeriodId,
                    PeriodCode = r.PeriodCode,
                    FeeStatus = r.FeeStatus,
                    PaymentRoute = r.PaymentRoute,
                    InvoiceItemId = r.InvoiceItemId,
                    SourceDomain = r.SourceDomain,
                    SourceDetailId = r.SourceDetailId,
                    ServiceDate = r.ServiceDate,
                    PayeeType = r.PayeeType,
                    PayeeName = names.TryGetValue(r.PayeeReferenceId, out var name) ? name : string.Empty,
                    RoleCode = r.RoleCode,
                    RoleName = r.RoleName,
                    SharingBaseType = r.SharingBaseType,
                    BaseAmount = r.BaseAmount,
                    SharingPercentage = r.SharingPercentage,
                    CalculatedAmount = r.CalculatedAmount
                });
            }

            // Layanan tertahan memuat pelaksana/alasan internal; penerima jasa yang dibatasi tidak melihatnya.
            if (unrestricted)
            {
                response.Unresolved = await _dbContext.MdfUnresolvedServices.AsNoTracking()
                    .Where(u => !u.IsDelete && u.Status == MdfUnresolvedStatuses.Open
                                && u.InvoiceItemId != null && itemIds.Contains(u.InvoiceItemId.Value))
                    .OrderBy(u => u.DetectedAt)
                    .Select(u => new MedicalFeeSourceTraceUnresolved
                    {
                        Id = u.Id,
                        PeriodId = u.PeriodId,
                        PeriodCode = _dbContext.MdfFeePeriods.Where(p => p.Id == u.PeriodId).Select(p => p.PeriodCode).FirstOrDefault() ?? string.Empty,
                        InvoiceItemId = u.InvoiceItemId!.Value,
                        SourceDomain = u.SourceDomain,
                        SourceDetailId = u.SourceDetailId,
                        Reason = u.Reason,
                        ReasonDetail = u.ReasonDetail,
                        Status = u.Status
                    })
                    .ToListAsync(ct);
            }

            return response;
        }

        private async Task<Dictionary<Guid, string>> ResolveNamesAsync(
            List<(string PayeeType, Guid PayeeReferenceId)> payees, CancellationToken ct)
        {
            var names = new Dictionary<Guid, string>();

            var doctorIds = payees.Where(p => p.PayeeType == MdfPayeeTypes.Doctor).Select(p => p.PayeeReferenceId).ToList();
            if (doctorIds.Count > 0)
            {
                foreach (var d in await _dbContext.MstDoctors.AsNoTracking()
                             .Where(d => doctorIds.Contains(d.Id)).Select(d => new { d.Id, d.FullName }).ToListAsync(ct))
                {
                    names[d.Id] = d.FullName;
                }
            }

            var workforceIds = payees.Where(p => p.PayeeType == MdfPayeeTypes.Workforce).Select(p => p.PayeeReferenceId).ToList();
            if (workforceIds.Count > 0)
            {
                foreach (var w in await _dbContext.MstWorkforceProfiles.AsNoTracking()
                             .Where(w => workforceIds.Contains(w.Id)).Select(w => new { w.Id, w.DisplayName }).ToListAsync(ct))
                {
                    names[w.Id] = w.DisplayName;
                }
            }

            return names;
        }
    }
}

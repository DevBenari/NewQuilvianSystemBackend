using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Services;

/// <summary>
/// Pembaca terpusat laporan FIN-02 (Fase 9, F02-BE-01..08). Hanya membaca; tidak menulis, tidak membuka transaksi, tidak
/// menghitung ulang jasa. Tiga grain yang tidak boleh dicampur:
/// <list type="bullet">
/// <item>Rekap Unit dan Detail Transaksi: baris invoice (<c>BilInvoiceItem</c>) per unit kunjungan. Invoice DISTINCT dihitung terpisah.</item>
/// <item>Jasa Dokter: rincian jasa (<c>MdfServiceFeeDetail</c>). Nilai tingkat hasil jasa dijumlahkan hanya lewat hasil jasa DISTINCT.</item>
/// <item>Penerimaan: alokasi pembayaran per invoice (alokasi − pembalikan), tingkat invoice.</item>
/// </list>
/// Setiap agregat dihitung dari tabel sumbernya sendiri lalu digabung lewat id, bukan dari join invoice ke setiap penerima
/// (mencegah total invoice berlipat per dokter). Lima kategori alokasi ditunda (DEC-08): hanya Pendapatan, Jasa Dokter, dan
/// Belum Dialokasikan; Belum Dialokasikan bukan kategori RS.
/// Tidak tercakup (dinyatakan di <c>Scope.Notes</c>): refund pasien dan pelunasan penghapusan piutang tidak mengurangi penerimaan
/// selain pembalikan alokasi; invoice yang belum final tidak masuk.
/// </summary>
public sealed class ServiceFeeReportService
{
    private static readonly string[] FinalInvoiceStatuses =
    [
        BillingInvoiceStatuses.Final, BillingInvoiceStatuses.Closed, BillingInvoiceStatuses.SettledByWriteOff
    ];

    private const string ClaimCancelledStatus = "Cancelled";
    private const string ClaimRejectedStatus = "Rejected";
    private const string UnknownUnitName = "Unit tidak diketahui";
    private const string UnknownName = "-";

    private readonly ApplicationDbContext _db;

    public ServiceFeeReportService(ApplicationDbContext db) => _db = db;

    // ── Cakupan ──────────────────────────────────────────────────────────────────────────────

    private sealed record Scope(
        string Basis, DateOnly Start, DateOnly End, DateTimeOffset StartUtc, DateTimeOffset EndUtc, bool Defaulted,
        Guid? Unit, string? PayerKind, Guid? Payee, string? Status, string? Route, Guid? Invoice);

    private static Scope ResolveScope(ServiceFeeReportQuery q)
    {
        var basis = string.IsNullOrWhiteSpace(q.PeriodBasis) ? ServiceFeePeriodBases.Invoice : q.PeriodBasis.Trim().ToUpperInvariant();
        if (!ServiceFeePeriodBases.All.Contains(basis))
            throw new ServiceFeeReportBadRequestException(
                $"Basis tanggal '{q.PeriodBasis}' tidak dikenal. Pilih {string.Join(", ", ServiceFeePeriodBases.All)}.");

        var today = FinanceBusinessDate.Today();
        var defaulted = !q.StartDate.HasValue || !q.EndDate.HasValue;
        var end = q.EndDate ?? today;
        var start = q.StartDate ?? new DateOnly(end.Year, end.Month, 1);
        if (start > end)
            throw new ServiceFeeReportBadRequestException("Tanggal awal tidak boleh lebih besar dari tanggal akhir.");
        if (end.DayNumber - start.DayNumber + 1 > ServiceFeeReportLimits.MaxRangeDays)
            throw new ServiceFeeReportBadRequestException($"Rentang tanggal maksimal {ServiceFeeReportLimits.MaxRangeDays} hari.");

        var route = string.IsNullOrWhiteSpace(q.PaymentRoute) ? null : q.PaymentRoute.Trim().ToUpperInvariant();
        if (route is not null && !MdfPaymentRoutes.IsKnown(route))
            throw new ServiceFeeReportBadRequestException("Jalur bayar harus FINANCE_AP, PAYROLL, atau HELD.");

        return new Scope(
            basis, start, end,
            FinanceBusinessDate.GetStartOfDayUtc(start), FinanceBusinessDate.GetStartOfDayUtc(end.AddDays(1)), defaulted,
            q.ServiceUnitId == Guid.Empty ? null : q.ServiceUnitId,
            string.IsNullOrWhiteSpace(q.PayerKind) ? null : q.PayerKind.Trim().ToUpperInvariant(),
            q.PayeeReferenceId == Guid.Empty ? null : q.PayeeReferenceId,
            string.IsNullOrWhiteSpace(q.Status) ? null : q.Status.Trim(),
            route,
            q.InvoiceId == Guid.Empty ? null : q.InvoiceId);
    }

    private static ServiceFeeReportScopeInfo ToInfo(Scope s)
    {
        var info = new ServiceFeeReportScopeInfo
        {
            PeriodBasis = s.Basis,
            PeriodBasisDescription = ServiceFeePeriodBases.Describe(s.Basis),
            StartDate = s.Start,
            EndDate = s.End,
            DatesDefaulted = s.Defaulted
        };
        info.Notes.Add("Hanya invoice yang sudah final. Refund pasien dan penghapusan piutang belum mengurangi penerimaan selain pembalikan alokasi.");
        info.Notes.Add("Lima kategori alokasi belum ditetapkan; Jasa Dokter adalah hak jasa, bukan pendapatan kedua, dan Belum Dialokasikan bukan kategori RS.");
        if (s.Basis == ServiceFeePeriodBases.Payment)
            info.Notes.Add("Basis Pembayaran: nilai invoice penuh; penerimaan hanya yang jatuh pada rentang.");
        return info;
    }

    // ── Pembentuk query ──────────────────────────────────────────────────────────────────────

    private sealed class ItemRow
    {
        public Guid ItemId { get; set; }
        public Guid InvoiceId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public string InvoiceStatus { get; set; } = string.Empty;
        public DateTimeOffset? InvoiceDate { get; set; }
        public DateTime? InvoiceBusinessDate { get; set; }
        public DateTime VisitDate { get; set; }
        public int CurrentCalculationVersion { get; set; }
        public Guid EncounterId { get; set; }
        public Guid? PatientId { get; set; }
        public Guid? UnitId { get; set; }
        public string Description { get; set; } = string.Empty;
        public string SourceDomain { get; set; } = string.Empty;
        public DateTimeOffset SourceOccurredAt { get; set; }
        public bool IsFeeBearing { get; set; }
        public decimal? DoctorServiceAmount { get; set; }
        public decimal Gross { get; set; }
    }

    /// <summary>Baris invoice aktif pada invoice final, dengan unit kunjungan; <paramref name="applyBasis"/> menerapkan basis tanggal.</summary>
    private IQueryable<ItemRow> BuildItems(Scope s, bool applyBasis)
    {
        var invoices = _db.BilInvoices.AsNoTracking()
            .Where(i => !i.IsDelete && i.InvoiceDate != null && FinalInvoiceStatuses.Contains(i.Status));
        var items = _db.BilInvoiceItems.AsNoTracking()
            .Where(x => !x.IsDelete && x.Status == BillingInvoiceItemStatuses.Active);

        if (applyBasis)
        {
            var startUtc = s.StartUtc;
            var endUtc = s.EndUtc;
            var start = s.Start;
            var end = s.End;
            switch (s.Basis)
            {
                case ServiceFeePeriodBases.Invoice:
                    // Tanggal bisnis finalisasi (WIB, DEC-10). Invoice lama belum punya InvoiceBusinessDate (tidak di-backfill):
                    // untuk mereka tanggalnya diturunkan dari instan finalisasi dengan batas hari WIB.
                    var businessStart = s.Start.ToDateTime(TimeOnly.MinValue);
                    var businessEnd = s.End.ToDateTime(TimeOnly.MinValue);
                    invoices = invoices.Where(i =>
                        (i.InvoiceBusinessDate != null && i.InvoiceBusinessDate >= businessStart && i.InvoiceBusinessDate <= businessEnd)
                        || (i.InvoiceBusinessDate == null && i.InvoiceDate >= startUtc && i.InvoiceDate < endUtc));
                    break;
                case ServiceFeePeriodBases.Service:
                    items = items.Where(x => x.SourceOccurredAt >= startUtc && x.SourceOccurredAt < endUtc);
                    break;
                case ServiceFeePeriodBases.Payment:
                    invoices = invoices.Where(i => _db.BilPaymentAllocations.Any(a => !a.IsDelete
                        && a.TargetType == BillingAllocationTargetTypes.Invoice && a.TargetId == i.Id
                        && a.AllocatedAt >= startUtc && a.AllocatedAt < endUtc));
                    break;
                case ServiceFeePeriodBases.MedicalFee:
                    items = items.Where(x => _db.MdfServiceFeeDetails.Any(d => !d.IsDelete && d.InvoiceItemId == x.Id
                        && d.ServiceFee != null && !d.ServiceFee.IsDelete && d.ServiceFee.Period != null
                        && d.ServiceFee.Period.PeriodEnd >= start && d.ServiceFee.Period.PeriodEnd <= end));
                    break;
            }
        }

        if (s.PayerKind is { } payerKind)
            items = items.Where(x => _db.BilInvoiceItemPayerAssignments.Any(p => !p.IsDelete && p.IsActive
                && p.InvoiceItemId == x.Id && p.PayerKind == payerKind));

        if (s.Payee is { } payee)
            items = items.Where(x => _db.MdfServiceFeeDetails.Any(d => !d.IsDelete && d.InvoiceItemId == x.Id
                && d.ServiceFee != null && !d.ServiceFee.IsDelete && d.ServiceFee.PayeeReferenceId == payee));

        var rows =
            from x in items
            join i in invoices on x.InvoiceId equals i.Id
            join e in _db.RegPatientEncounters.AsNoTracking() on i.EncounterId equals e.Id into eg
            from e in eg.DefaultIfEmpty()
            select new ItemRow
            {
                ItemId = x.Id,
                InvoiceId = i.Id,
                InvoiceNumber = i.InvoiceNumber,
                InvoiceStatus = i.Status,
                InvoiceDate = i.InvoiceDate,
                InvoiceBusinessDate = i.InvoiceBusinessDate,
                VisitDate = i.VisitDate,
                CurrentCalculationVersion = i.CurrentCalculationVersion,
                EncounterId = i.EncounterId,
                PatientId = e == null ? (Guid?)null : e.PatientId,
                UnitId = e == null ? (Guid?)null : e.ServiceUnitId,
                Description = x.DescriptionSnapshot,
                SourceDomain = x.SourceDomain,
                SourceOccurredAt = x.SourceOccurredAt,
                IsFeeBearing = x.IsFeeBearing,
                DoctorServiceAmount = x.DoctorServiceAmount,
                Gross = x.Quantity * x.UnitPrice
            };

        if (s.Unit is { } unit) rows = rows.Where(r => r.UnitId == unit);
        if (s.Invoice is { } invoiceId) rows = rows.Where(r => r.InvoiceId == invoiceId);
        return rows;
    }

    private sealed class DetailRow
    {
        public Guid DetailId { get; set; }
        public Guid FeeId { get; set; }
        public Guid? InvoiceItemId { get; set; }
        public string SourceDomain { get; set; } = string.Empty;
        public Guid RoleId { get; set; }
        public decimal Base { get; set; }
        public decimal Percentage { get; set; }
        public decimal Calculated { get; set; }
        public DateOnly ServiceDate { get; set; }
        public string FeeNumber { get; set; } = string.Empty;
        public string FeeStatus { get; set; } = string.Empty;
        public string? Route { get; set; }
        public string PayeeType { get; set; } = string.Empty;
        public Guid PayeeId { get; set; }
        public decimal FeeGross { get; set; }
        public decimal FeeAdjustment { get; set; }
        public decimal FeeFinal { get; set; }
        public string? DoctorCategory { get; set; }
        public string PeriodCode { get; set; } = string.Empty;
        public DateOnly PeriodEnd { get; set; }
    }

    /// <summary>
    /// Rincian jasa dalam cakupan. Basis MEDICAL_FEE: rincian pada periode jasa yang berakhir di rentang. Basis lain: rincian
    /// milik baris invoice yang masuk cakupan; pada SERVICE ditambah rincian tanpa baris invoice bila tanggal layanannya di rentang.
    /// </summary>
    private IQueryable<DetailRow> BuildDetails(Scope s)
    {
        var fees = _db.MdfServiceFees.AsNoTracking().Where(f => !f.IsDelete);
        if (s.Payee is { } payee) fees = fees.Where(f => f.PayeeReferenceId == payee);
        if (s.Status is { } status) fees = fees.Where(f => f.Status == status);
        if (s.Route is { } route) fees = fees.Where(f => f.PaymentRoute == route);

        var q =
            from d in _db.MdfServiceFeeDetails.AsNoTracking().Where(d => !d.IsDelete)
            join f in fees on d.ServiceFeeId equals f.Id
            join p in _db.MdfFeePeriods.AsNoTracking() on f.PeriodId equals p.Id
            select new DetailRow
            {
                DetailId = d.Id,
                FeeId = f.Id,
                InvoiceItemId = d.InvoiceItemId,
                SourceDomain = d.SourceDomain,
                RoleId = d.RoleId,
                Base = d.BaseAmount,
                Percentage = d.SharingPercentage,
                Calculated = d.CalculatedAmount,
                ServiceDate = d.ServiceDate,
                FeeNumber = f.FeeNumber,
                FeeStatus = f.Status,
                Route = f.PaymentRoute,
                PayeeType = f.PayeeType,
                PayeeId = f.PayeeReferenceId,
                FeeGross = f.GrossAmount,
                FeeAdjustment = f.AdjustmentAmount,
                FeeFinal = f.FinalAmount,
                DoctorCategory = f.AdministrativeDoctorCategory,
                PeriodCode = p.PeriodCode,
                PeriodEnd = p.PeriodEnd
            };

        var start = s.Start;
        var end = s.End;
        var filtersByItem = s.Unit != null || s.PayerKind != null || s.Invoice != null;

        if (s.Basis == ServiceFeePeriodBases.MedicalFee)
        {
            q = q.Where(r => r.PeriodEnd >= start && r.PeriodEnd <= end);
            if (filtersByItem)
            {
                var itemIds = BuildItems(s, applyBasis: false).Select(r => r.ItemId);
                q = q.Where(r => r.InvoiceItemId != null && itemIds.Contains(r.InvoiceItemId.Value));
            }

            return q;
        }

        var scopeItemIds = BuildItems(s, applyBasis: true).Select(r => r.ItemId);
        if (s.Basis == ServiceFeePeriodBases.Service && !filtersByItem)
            return q.Where(r => (r.InvoiceItemId != null && scopeItemIds.Contains(r.InvoiceItemId.Value))
                || (r.InvoiceItemId == null && r.ServiceDate >= start && r.ServiceDate <= end));

        return q.Where(r => r.InvoiceItemId != null && scopeItemIds.Contains(r.InvoiceItemId.Value));
    }

    /// <summary>Rincian dibatasi periode jasa pada basis MEDICAL_FEE; basis lain tidak membatasi rincian milik baris yang masuk.</summary>
    private IQueryable<MdfServiceFeeDetail> DetailsForItems(Scope s)
    {
        var details = _db.MdfServiceFeeDetails.AsNoTracking().Where(d => !d.IsDelete && d.InvoiceItemId != null);
        if (s.Basis != ServiceFeePeriodBases.MedicalFee) return details;
        var start = s.Start;
        var end = s.End;
        return details.Where(d => d.ServiceFee != null && d.ServiceFee.Period != null
            && d.ServiceFee.Period.PeriodEnd >= start && d.ServiceFee.Period.PeriodEnd <= end);
    }

    private static bool IsApprovedFee(string status) =>
        status == MdfServiceFeeStatuses.Approved || status == MdfServiceFeeStatuses.HandedOff;

    // ── Tab 1: Rekap Unit ────────────────────────────────────────────────────────────────────

    public async Task<ServiceFeeUnitSummaryResponse> GetUnitSummaryAsync(ServiceFeeReportQuery query, CancellationToken ct)
    {
        var s = ResolveScope(query);
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize < 1 ? ServiceFeeReportLimits.DefaultPageSize : Math.Min(query.PageSize, ServiceFeeReportLimits.MaxPageSize);
        var scope = BuildItems(s, applyBasis: true);

        // Setiap agregat dibaca dari tabel sumbernya sendiri (grain berbeda) dan digabung lewat unit, bukan lewat join berantai.
        var itemGroups = await scope.GroupBy(r => r.UnitId)
            .Select(g => new
            {
                UnitId = g.Key,
                Items = g.Count(),
                Invoices = g.Select(r => r.InvoiceId).Distinct().Count(),
                Gross = g.Sum(r => r.Gross)
            })
            .ToListAsync(ct);

        var discounts = await (
                from d in _db.BilDiscountApplications.AsNoTracking()
                    .Where(d => !d.IsDelete && d.InvoiceItemId != null && d.ApprovalStatus == BillingDiscountApprovalStatuses.Approved)
                join r in scope on d.InvoiceItemId!.Value equals r.ItemId
                group d.Amount by r.UnitId into g
                select new { UnitId = g.Key, Amount = g.Sum() })
            .ToListAsync(ct);

        var fees = await (
                from d in DetailsForItems(s)
                join f in _db.MdfServiceFees.AsNoTracking().Where(f => !f.IsDelete) on d.ServiceFeeId equals f.Id
                join r in scope on d.InvoiceItemId!.Value equals r.ItemId
                group new { d.CalculatedAmount, f.Status } by r.UnitId into g
                select new
                {
                    UnitId = g.Key,
                    Approved = g.Sum(x => x.Status == MdfServiceFeeStatuses.Approved || x.Status == MdfServiceFeeStatuses.HandedOff
                        ? x.CalculatedAmount : 0m),
                    Pending = g.Sum(x => x.Status == MdfServiceFeeStatuses.Approved || x.Status == MdfServiceFeeStatuses.HandedOff
                        ? 0m : x.CalculatedAmount)
                })
            .ToListAsync(ct);

        var missing = await scope
            .Where(r => r.IsFeeBearing && r.DoctorServiceAmount > 0m
                && !_db.MdfServiceFeeDetails.Any(d => !d.IsDelete && d.InvoiceItemId == r.ItemId))
            .GroupBy(r => r.UnitId)
            .Select(g => new { UnitId = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var unitIds = itemGroups.Where(g => g.UnitId != null).Select(g => g.UnitId!.Value).ToList();
        var unitNames = unitIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await _db.MstServiceUnits.AsNoTracking().Where(u => unitIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.ServiceUnitName, ct);

        var rows = itemGroups.Select(g =>
        {
            var discount = discounts.FirstOrDefault(x => x.UnitId == g.UnitId)?.Amount ?? 0m;
            var fee = fees.FirstOrDefault(x => x.UnitId == g.UnitId);
            var missingCount = missing.FirstOrDefault(x => x.UnitId == g.UnitId)?.Count ?? 0;
            var net = g.Gross - discount;
            var approved = fee?.Approved ?? 0m;
            var pending = fee?.Pending ?? 0m;
            var unallocated = net - approved - pending;
            return new ServiceFeeUnitSummaryRow
            {
                ServiceUnitId = g.UnitId,
                ServiceUnitName = g.UnitId is { } id && unitNames.TryGetValue(id, out var name) ? name : UnknownUnitName,
                ItemCount = g.Items,
                InvoiceCount = g.Invoices,
                GrossAmount = g.Gross,
                ItemDiscountAmount = discount,
                NetAmount = net,
                RevenueAmount = net,
                FeeApprovedAmount = approved,
                FeePendingAmount = pending,
                UnallocatedAmount = unallocated,
                FeeMissingItemCount = missingCount,
                DataStatus = g.UnitId == null || unallocated < 0m
                    ? ServiceFeeDataStatuses.Exception
                    : missingCount > 0 ? ServiceFeeDataStatuses.Partial : ServiceFeeDataStatuses.Complete
            };
        })
        .OrderByDescending(r => r.NetAmount).ThenBy(r => r.ServiceUnitName, StringComparer.OrdinalIgnoreCase)
        .ToList();

        // Total: invoice DISTINCT dan penerimaan dihitung terpisah, bukan dijumlahkan dari unit.
        var invoiceIds = scope.Select(r => r.InvoiceId).Distinct();
        var totalInvoices = rows.Count == 0 ? 0 : await invoiceIds.CountAsync(ct);
        var invoiceLevelDiscount = rows.Count == 0 ? 0m : await _db.BilDiscountApplications.AsNoTracking()
            .Where(d => !d.IsDelete && d.InvoiceItemId == null && d.ApprovalStatus == BillingDiscountApprovalStatuses.Approved
                && invoiceIds.Contains(d.InvoiceId))
            .SumAsync(d => (decimal?)d.Amount, ct) ?? 0m;
        var collected = rows.Count == 0 ? 0m : await CollectedAsync(invoiceIds, s, ct);

        var totals = new ServiceFeeUnitSummaryTotals
        {
            ItemCount = rows.Sum(r => r.ItemCount),
            InvoiceCount = totalInvoices,
            GrossAmount = rows.Sum(r => r.GrossAmount),
            ItemDiscountAmount = rows.Sum(r => r.ItemDiscountAmount),
            InvoiceLevelDiscountAmount = invoiceLevelDiscount,
            NetAmount = rows.Sum(r => r.NetAmount),
            FeeApprovedAmount = rows.Sum(r => r.FeeApprovedAmount),
            FeePendingAmount = rows.Sum(r => r.FeePendingAmount),
            UnallocatedAmount = rows.Sum(r => r.UnallocatedAmount),
            CollectedAmount = collected
        };

        return new ServiceFeeUnitSummaryResponse
        {
            Scope = ToInfo(s),
            Totals = totals,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = rows.Count,
            TotalPage = (int)Math.Ceiling(rows.Count / (double)pageSize),
            Rows = rows.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList()
        };
    }

    /// <summary>Penerimaan bersih (alokasi − pembalikan) pada invoice yang diberikan; pada basis PAYMENT hanya yang jatuh di rentang.</summary>
    private async Task<decimal> CollectedAsync(IQueryable<Guid> invoiceIds, Scope s, CancellationToken ct)
    {
        var q = _db.BilPaymentAllocations.AsNoTracking()
            .Where(a => !a.IsDelete && a.TargetType == BillingAllocationTargetTypes.Invoice && invoiceIds.Contains(a.TargetId));
        if (s.Basis == ServiceFeePeriodBases.Payment)
        {
            var startUtc = s.StartUtc;
            var endUtc = s.EndUtc;
            q = q.Where(a => a.AllocatedAt >= startUtc && a.AllocatedAt < endUtc);
        }

        return await q.SumAsync(a => (decimal?)(a.ReversesAllocationId != null ? -a.Amount : a.Amount), ct) ?? 0m;
    }

    // ── Tab 2: Detail Transaksi ──────────────────────────────────────────────────────────────

    public async Task<ServiceFeeTransactionReportResponse> GetTransactionsAsync(
        ServiceFeeReportQuery query, bool includeFees, bool includePatientIdentity, CancellationToken ct)
    {
        var s = ResolveScope(query);
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize < 1 ? ServiceFeeReportLimits.DefaultPageSize : Math.Min(query.PageSize, ServiceFeeReportLimits.MaxPageSize);

        var scope = BuildItems(s, applyBasis: true);
        if (s.Status is { } status) scope = scope.Where(r => r.InvoiceStatus == status);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = BuildContainsPattern(query.Search);
            scope = scope.Where(r => EF.Functions.ILike(r.InvoiceNumber, pattern, "\\"));
        }

        var total = await scope.CountAsync(ct);
        var response = new ServiceFeeTransactionReportResponse
        {
            Scope = ToInfo(s),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize)
        };
        if (total == 0 || (long)(pageNumber - 1) * pageSize >= total) return response;

        var page = await scope
            .OrderByDescending(r => r.InvoiceNumber).ThenBy(r => r.ItemId)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

        var itemIds = page.Select(r => r.ItemId).ToList();
        var invoiceIds = page.Select(r => r.InvoiceId).Distinct().ToList();
        var unitIds = page.Where(r => r.UnitId != null).Select(r => r.UnitId!.Value).Distinct().ToList();
        var patientIds = page.Where(r => r.PatientId != null).Select(r => r.PatientId!.Value).Distinct().ToList();

        var discountByItem = (await _db.BilDiscountApplications.AsNoTracking()
                .Where(d => !d.IsDelete && d.InvoiceItemId != null && itemIds.Contains(d.InvoiceItemId.Value)
                    && d.ApprovalStatus == BillingDiscountApprovalStatuses.Approved)
                .GroupBy(d => d.InvoiceItemId!.Value)
                .Select(g => new { ItemId = g.Key, Amount = g.Sum(x => x.Amount) })
                .ToListAsync(ct))
            .ToDictionary(x => x.ItemId, x => x.Amount);

        var details = await (
                from d in DetailsForItems(s).Where(d => itemIds.Contains(d.InvoiceItemId!.Value))
                join f in _db.MdfServiceFees.AsNoTracking().Where(f => !f.IsDelete) on d.ServiceFeeId equals f.Id
                select new { ItemId = d.InvoiceItemId!.Value, d.CalculatedAmount, f.Status })
            .ToListAsync(ct);
        var detailsByItem = details.GroupBy(d => d.ItemId).ToDictionary(g => g.Key, g => g.ToList());

        var calcs = (await _db.BilCalculationVersions.AsNoTracking()
                .Where(c => !c.IsDelete && invoiceIds.Contains(c.InvoiceId))
                .Select(c => new { c.InvoiceId, c.VersionNo, c.PatientAmount, c.PrimaryAmount })
                .ToListAsync(ct))
            .GroupBy(c => c.InvoiceId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var collectedByInvoice = (await _db.BilPaymentAllocations.AsNoTracking()
                .Where(a => !a.IsDelete && a.TargetType == BillingAllocationTargetTypes.Invoice && invoiceIds.Contains(a.TargetId))
                .GroupBy(a => a.TargetId)
                .Select(g => new { InvoiceId = g.Key, Amount = g.Sum(a => a.ReversesAllocationId != null ? -a.Amount : a.Amount) })
                .ToListAsync(ct))
            .ToDictionary(x => x.InvoiceId, x => x.Amount);

        var payerKinds = (await _db.BilInvoiceItemPayerAssignments.AsNoTracking()
                .Where(p => !p.IsDelete && p.IsActive && itemIds.Contains(p.InvoiceItemId))
                .Select(p => new { p.InvoiceItemId, p.PayerKind })
                .ToListAsync(ct))
            .GroupBy(p => p.InvoiceItemId)
            .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(p => p.PayerKind).Distinct().OrderBy(k => k, StringComparer.Ordinal)));

        var unitNames = unitIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await _db.MstServiceUnits.AsNoTracking().Where(u => unitIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.ServiceUnitName, ct);
        var patients = patientIds.Count == 0
            ? new Dictionary<Guid, (string Name, string Mrn)>()
            : (await _db.MstPatients.AsNoTracking().Where(p => patientIds.Contains(p.Id))
                    .Select(p => new { p.Id, p.FullName, p.MedicalRecordNumber }).ToListAsync(ct))
                .ToDictionary(p => p.Id, p => (Name: p.FullName, Mrn: p.MedicalRecordNumber));

        response.Rows = page.Select(r =>
        {
            var discount = discountByItem.GetValueOrDefault(r.ItemId);
            var net = r.Gross - discount;
            detailsByItem.TryGetValue(r.ItemId, out var itemDetails);
            var feeAmount = itemDetails?.Sum(d => d.CalculatedAmount) ?? 0m;

            var calc = calcs.TryGetValue(r.InvoiceId, out var versions)
                ? versions.FirstOrDefault(v => v.VersionNo == r.CurrentCalculationVersion)
                : null;
            var patientAmount = calc?.PatientAmount ?? 0m;
            var collected = collectedByInvoice.GetValueOrDefault(r.InvoiceId);

            string feeStatus;
            if (itemDetails is { Count: > 0 })
                feeStatus = itemDetails.All(d => IsApprovedFee(d.Status)) ? ServiceFeeRowFeeStatuses.Approved : ServiceFeeRowFeeStatuses.Calculated;
            else
                feeStatus = r.IsFeeBearing && r.DoctorServiceAmount > 0m
                    ? ServiceFeeRowFeeStatuses.NotCalculated : ServiceFeeRowFeeStatuses.NotApplicable;

            patients.TryGetValue(r.PatientId ?? Guid.Empty, out var patient);
            return new ServiceFeeTransactionRow
            {
                InvoiceItemId = r.ItemId,
                InvoiceId = r.InvoiceId,
                InvoiceNumber = r.InvoiceNumber,
                InvoiceStatus = r.InvoiceStatus,
                InvoiceBusinessDate = r.InvoiceBusinessDate.HasValue
                    ? DateOnly.FromDateTime(r.InvoiceBusinessDate.Value)
                    : r.InvoiceDate.HasValue ? FinanceBusinessDate.ToDateOnly(r.InvoiceDate.Value) : null,
                VisitDate = DateOnly.FromDateTime(r.VisitDate),
                ServiceDate = FinanceBusinessDate.ToDateOnly(r.SourceOccurredAt),
                ServiceUnitId = r.UnitId,
                ServiceUnitName = r.UnitId is { } uid && unitNames.TryGetValue(uid, out var unitName) ? unitName : UnknownUnitName,
                PatientName = patient.Name is null ? UnknownName : includePatientIdentity ? patient.Name : PatientNameMasker.Mask(patient.Name),
                MedicalRecordNumber = includePatientIdentity ? patient.Mrn : null,
                IsPatientIdentityMasked = !includePatientIdentity,
                Description = r.Description,
                SourceDomain = r.SourceDomain,
                PayerKind = payerKinds.GetValueOrDefault(r.ItemId) ?? string.Empty,
                GrossAmount = r.Gross,
                ItemDiscountAmount = discount,
                NetAmount = net,
                FeeAmount = includeFees ? feeAmount : null,
                FeeDetailCount = itemDetails?.Count ?? 0,
                FeeStatus = feeStatus,
                UnallocatedAmount = includeFees ? net - feeAmount : null,
                InvoicePatientAmount = patientAmount,
                InvoicePrimaryAmount = calc?.PrimaryAmount ?? 0m,
                InvoiceCollectedAmount = collected,
                SettlementStatus = patientAmount <= 0m
                    ? ServiceFeeSettlementStatuses.NoPatientAmount
                    : collected <= 0m ? ServiceFeeSettlementStatuses.NotPaid
                    : collected >= patientAmount ? ServiceFeeSettlementStatuses.Paid
                    : ServiceFeeSettlementStatuses.Partial
            };
        }).ToList();
        return response;
    }

    // ── Tab 3: Jasa Dokter ───────────────────────────────────────────────────────────────────

    /// <summary>Jejak pembayaran satu hasil jasa, dibaca per kumpulan; satu definisi dengan <see cref="MedicalFeePaymentTraceReader"/>.</summary>
    internal sealed class FeeTrace
    {
        public bool HasClaim { get; set; }
        public string? ClaimStatus { get; set; }
        public string? RunNumber { get; set; }
        public string? RunStatus { get; set; }
        public bool HasPayable { get; set; }
        public string? PayableNumber { get; set; }
        public string? PayableStatus { get; set; }
        public decimal PayableOriginal { get; set; }
        public decimal PayableAdjusted { get; set; }
        public decimal PayablePaid { get; set; }
        public decimal PayableOutstanding { get; set; }
        public bool ActiveHandoff { get; set; }
    }

    internal async Task<Dictionary<Guid, FeeTrace>> LoadFeeTracesAsync(IReadOnlyCollection<Guid> feeIds, CancellationToken ct)
    {
        var result = feeIds.ToDictionary(id => id, _ => new FeeTrace());
        if (feeIds.Count == 0) return result;

        var claims = await _db.PrlPayrollVariableInputs.AsNoTracking()
            .Where(x => !x.IsDelete && x.SourceType == PayrollVariableInputSources.MedicalServiceFee
                && x.SourceId != null && feeIds.Contains(x.SourceId.Value)
                && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus)
            .OrderByDescending(x => x.CreateDateTime)
            .Select(x => new
            {
                FeeId = x.SourceId!.Value,
                x.InputStatus,
                RunNumber = x.PayrollRunEmployee != null && x.PayrollRunEmployee.PayrollRun != null ? x.PayrollRunEmployee.PayrollRun.RunNumber : null,
                RunStatus = x.PayrollRunEmployee != null && x.PayrollRunEmployee.PayrollRun != null ? x.PayrollRunEmployee.PayrollRun.RunStatus : null
            })
            .ToListAsync(ct);
        foreach (var c in claims.GroupBy(c => c.FeeId).Select(g => g.First()))
        {
            var t = result[c.FeeId];
            t.HasClaim = true;
            t.ClaimStatus = c.InputStatus;
            t.RunNumber = c.RunNumber;
            t.RunStatus = c.RunStatus;
        }

        var payables = await _db.FinMedicalServicePayables.AsNoTracking()
            .Where(p => !p.IsDelete && p.Status != FinMedicalServicePayableStatuses.Cancelled && feeIds.Contains(p.SourceMedicalServiceFeeId))
            .Select(p => new
            {
                FeeId = p.SourceMedicalServiceFeeId, p.PayableNumber, p.Status, p.OriginalAmount, p.AdjustedAmount, p.PaidAmount, p.OutstandingAmount
            })
            .ToListAsync(ct);
        foreach (var p in payables.GroupBy(p => p.FeeId).Select(g => g.First()))
        {
            var t = result[p.FeeId];
            t.HasPayable = true;
            t.PayableNumber = p.PayableNumber;
            t.PayableStatus = p.Status;
            t.PayableOriginal = p.OriginalAmount;
            t.PayableAdjusted = p.AdjustedAmount;
            t.PayablePaid = p.PaidAmount;
            t.PayableOutstanding = p.OutstandingAmount;
        }

        var handoffs = await _db.MdfFinanceHandoffs.AsNoTracking()
            .Where(h => !h.IsDelete && h.Status != MdfFinanceHandoffStatuses.Withdrawn && feeIds.Contains(h.ServiceFeeId))
            .Select(h => h.ServiceFeeId)
            .ToListAsync(ct);
        foreach (var id in handoffs) result[id].ActiveHandoff = true;
        return result;
    }

    /// <summary>Pengecualian tingkat hasil jasa; kode dan aturan sama dengan jejak pembayaran Medical Fee.</summary>
    internal static List<(string Code, string Severity, string Message, decimal? Expected, decimal? Actual)> FeeExceptions(
        string feeStatus, string? route, decimal feeFinal, FeeTrace t)
    {
        var list = new List<(string, string, string, decimal?, decimal?)>();

        if (t.HasClaim && (t.HasPayable || t.ActiveHandoff))
            list.Add((ServiceFeeReportExceptionCodes.PaymentRouteConflict, ServiceFeeExceptionSeverities.Error,
                "Payroll mengklaim hasil jasa yang juga sudah diserahkan ke Finance AP.", null, null));

        var apRoute = route == MdfPaymentRoutes.FinanceAp;
        var payrollRoute = route == MdfPaymentRoutes.Payroll || route == MdfPaymentRoutes.Held;
        if ((apRoute && t.HasClaim) || (payrollRoute && (t.HasPayable || t.ActiveHandoff)))
            list.Add((ServiceFeeReportExceptionCodes.PaymentRouteMismatch, ServiceFeeExceptionSeverities.Error,
                "Jalur bayar hasil jasa tidak sesuai dengan jalur yang dipakai pembayarannya.", null, null));

        if (t.HasPayable && MedicalServicePayableDifference.HasAmountMismatch(t.PayableOriginal, t.PayableAdjusted, feeFinal))
            list.Add((ServiceFeeReportExceptionCodes.ApPayableMismatch, ServiceFeeExceptionSeverities.Error,
                "Nilai efektif utang AP berbeda dari nilai akhir hasil jasa.", feeFinal, t.PayableOriginal - t.PayableAdjusted));

        if (route is null && IsApprovedFee(feeStatus))
            list.Add((ServiceFeeReportExceptionCodes.FeeNotRouted, ServiceFeeExceptionSeverities.Warning,
                "Hasil jasa sudah disetujui tetapi belum punya jalur bayar.", null, null));

        return list;
    }

    public async Task<ServiceFeeMedicalFeeReportResponse> GetMedicalFeesAsync(
        ServiceFeeReportQuery query, bool includePayeeIdentity, bool includePatientIdentity, CancellationToken ct)
    {
        var s = ResolveScope(query);
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize < 1 ? ServiceFeeReportLimits.DefaultPageSize : Math.Min(query.PageSize, ServiceFeeReportLimits.MaxPageSize);
        var scope = BuildDetails(s);

        var detailCount = await scope.CountAsync(ct);
        var response = new ServiceFeeMedicalFeeReportResponse
        {
            Scope = ToInfo(s),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = detailCount,
            TotalPage = (int)Math.Ceiling(detailCount / (double)pageSize)
        };
        response.Summary.DetailCount = detailCount;
        if (detailCount == 0) return response;

        response.Summary.DetailTotalAmount = await scope.SumAsync(r => (decimal?)r.Calculated, ct) ?? 0m;

        // Hasil jasa DISTINCT: nilai akhir dan jalur dijumlahkan di tingkat hasil jasa, bukan per rincian.
        var feeIds = scope.Select(r => r.FeeId).Distinct();
        var feeRows = await _db.MdfServiceFees.AsNoTracking()
            .Where(f => feeIds.Contains(f.Id))
            .GroupBy(f => f.PaymentRoute)
            .Select(g => new { Route = g.Key, Count = g.Count(), Final = g.Sum(f => f.FinalAmount) })
            .ToListAsync(ct);
        response.Summary.FeeCount = feeRows.Sum(r => r.Count);
        response.Summary.FeeFinalTotalAmount = feeRows.Sum(r => r.Final);
        response.Summary.FinanceApFeeCount = feeRows.Where(r => r.Route == MdfPaymentRoutes.FinanceAp).Sum(r => r.Count);
        response.Summary.PayrollFeeCount = feeRows.Where(r => r.Route == MdfPaymentRoutes.Payroll).Sum(r => r.Count);
        response.Summary.HeldFeeCount = feeRows.Where(r => r.Route == MdfPaymentRoutes.Held).Sum(r => r.Count);
        response.Summary.UnroutedFeeCount = feeRows.Where(r => r.Route == null).Sum(r => r.Count);

        if ((long)(pageNumber - 1) * pageSize >= detailCount) return response;

        var page = await scope
            .OrderBy(r => r.FeeNumber).ThenBy(r => r.ServiceDate).ThenBy(r => r.DetailId)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .ToListAsync(ct);

        var pageFeeIds = page.Select(r => r.FeeId).Distinct().ToList();
        var traces = await LoadFeeTracesAsync(pageFeeIds, ct);

        var roleIds = page.Select(r => r.RoleId).Distinct().ToList();
        var roleNames = await _db.MstMedicalFeeRoles.AsNoTracking().Where(r => roleIds.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id, r => r.RoleName, ct);

        var itemIds = page.Where(r => r.InvoiceItemId != null).Select(r => r.InvoiceItemId!.Value).Distinct().ToList();
        var itemInfo = itemIds.Count == 0
            ? new Dictionary<Guid, ItemInfo>()
            : await LoadItemInfoAsync(itemIds, includePatientIdentity, ct);

        var payeeNames = await LoadPayeeNamesAsync(page, includePayeeIdentity, ct);

        response.Rows = page.Select(r =>
        {
            var trace = traces[r.FeeId];
            ItemInfo? info = r.InvoiceItemId is { } iid && itemInfo.TryGetValue(iid, out var found) ? found : null;
            return new ServiceFeeMedicalFeeRow
            {
                ServiceFeeDetailId = r.DetailId,
                ServiceFeeId = r.FeeId,
                FeeNumber = r.FeeNumber,
                PeriodCode = r.PeriodCode,
                PayeeType = r.PayeeType,
                PayeeReferenceId = r.PayeeId,
                PayeeDisplayName = payeeNames.GetValueOrDefault((r.PayeeType, r.PayeeId)) ?? UnknownName,
                IsPayeeNameMasked = !includePayeeIdentity,
                DoctorCategory = r.DoctorCategory,
                ServiceDate = r.ServiceDate,
                SourceDomain = r.SourceDomain,
                RoleName = roleNames.GetValueOrDefault(r.RoleId) ?? UnknownName,
                InvoiceItemId = r.InvoiceItemId,
                InvoiceId = info?.InvoiceId,
                InvoiceNumber = info?.InvoiceNumber,
                PatientName = info?.PatientName,
                IsPatientIdentityMasked = !includePatientIdentity,
                ServiceUnitName = info?.UnitName,
                Description = info?.Description,
                BaseAmount = r.Base,
                SharingPercentage = r.Percentage,
                CalculatedAmount = r.Calculated,
                FeeStatus = r.FeeStatus,
                FeeGrossAmount = r.FeeGross,
                FeeAdjustmentAmount = r.FeeAdjustment,
                FeeFinalAmount = r.FeeFinal,
                PaymentRoute = r.Route,
                PaymentRouteLabel = r.Route is not null && MdfPaymentRoutes.Labels.TryGetValue(r.Route, out var label) ? label : null,
                PaymentStatus = MedicalFeePaymentTraceReader.DeriveStatus(
                    trace.HasClaim, trace.RunStatus, trace.HasPayable, trace.PayableStatus, trace.ActiveHandoff),
                PayrollClaimStatus = trace.ClaimStatus,
                PayrollRunNumber = trace.RunNumber,
                PayrollRunStatus = trace.RunStatus,
                PayableNumber = trace.PayableNumber,
                PayableStatus = trace.PayableStatus,
                PayableOutstandingAmount = trace.HasPayable ? trace.PayableOutstanding : null,
                PayablePaidAmount = trace.HasPayable ? trace.PayablePaid : null,
                ExceptionCodes = FeeExceptions(r.FeeStatus, r.Route, r.FeeFinal, trace).Select(e => e.Code).ToList()
            };
        }).ToList();
        return response;
    }

    private sealed record ItemInfo(Guid InvoiceId, string InvoiceNumber, string? PatientName, string? UnitName, string Description);

    private async Task<Dictionary<Guid, ItemInfo>> LoadItemInfoAsync(List<Guid> itemIds, bool includePatientIdentity, CancellationToken ct)
    {
        var rows = await (
                from x in _db.BilInvoiceItems.AsNoTracking().Where(x => itemIds.Contains(x.Id))
                join i in _db.BilInvoices.AsNoTracking() on x.InvoiceId equals i.Id
                join e in _db.RegPatientEncounters.AsNoTracking() on i.EncounterId equals e.Id into eg
                from e in eg.DefaultIfEmpty()
                select new
                {
                    ItemId = x.Id,
                    InvoiceId = i.Id,
                    i.InvoiceNumber,
                    x.DescriptionSnapshot,
                    PatientId = e == null ? (Guid?)null : e.PatientId,
                    UnitId = e == null ? (Guid?)null : e.ServiceUnitId
                })
            .ToListAsync(ct);

        var patientIds = rows.Where(r => r.PatientId != null).Select(r => r.PatientId!.Value).Distinct().ToList();
        var unitIds = rows.Where(r => r.UnitId != null).Select(r => r.UnitId!.Value).Distinct().ToList();
        var patients = patientIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await _db.MstPatients.AsNoTracking().Where(p => patientIds.Contains(p.Id)).ToDictionaryAsync(p => p.Id, p => p.FullName, ct);
        var units = unitIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await _db.MstServiceUnits.AsNoTracking().Where(u => unitIds.Contains(u.Id)).ToDictionaryAsync(u => u.Id, u => u.ServiceUnitName, ct);

        return rows.ToDictionary(
            r => r.ItemId,
            r =>
            {
                string? patient = null;
                if (r.PatientId is { } pid && patients.TryGetValue(pid, out var full))
                    patient = includePatientIdentity ? full : PatientNameMasker.Mask(full);
                string? unit = r.UnitId is { } uid && units.TryGetValue(uid, out var name) ? name : null;
                return new ItemInfo(r.InvoiceId, r.InvoiceNumber, patient, unit, r.DescriptionSnapshot);
            });
    }

    /// <summary>Nama penerima per (jenis, id): DOCTOR → MstDoctor.Id; Workforce → profil tenaga kerja (pegawai lalu dokter). Tersamar tanpa ReadPayeeIdentity.</summary>
    private async Task<Dictionary<(string Type, Guid Id), string>> LoadPayeeNamesAsync(
        IReadOnlyCollection<DetailRow> rows, bool includePayeeIdentity, CancellationToken ct)
    {
        var result = new Dictionary<(string, Guid), string>();
        var doctorIds = rows.Where(r => r.PayeeType == MdfPayeeTypes.Doctor).Select(r => r.PayeeId).Distinct().ToList();
        var workforceIds = rows.Where(r => r.PayeeType != MdfPayeeTypes.Doctor).Select(r => r.PayeeId).Distinct().ToList();

        string Show(string? name) => string.IsNullOrWhiteSpace(name)
            ? UnknownName
            : includePayeeIdentity ? name.Trim() : PatientNameMasker.Mask(name);

        if (doctorIds.Count > 0)
        {
            foreach (var d in await _db.MstDoctors.AsNoTracking().Where(d => !d.IsDelete && doctorIds.Contains(d.Id))
                         .Select(d => new { d.Id, d.FullName }).ToListAsync(ct))
                result[(MdfPayeeTypes.Doctor, d.Id)] = Show(d.FullName);
        }

        if (workforceIds.Count > 0)
        {
            var byWorkforce = new Dictionary<Guid, string>();
            foreach (var e in await _db.MstEmployees.AsNoTracking().Where(e => !e.IsDelete && workforceIds.Contains(e.WorkforceProfileId))
                         .Select(e => new { e.WorkforceProfileId, e.FullName }).ToListAsync(ct))
                byWorkforce.TryAdd(e.WorkforceProfileId, e.FullName);
            var missing = workforceIds.Where(id => !byWorkforce.ContainsKey(id)).ToList();
            if (missing.Count > 0)
                foreach (var d in await _db.MstDoctors.AsNoTracking().Where(d => !d.IsDelete && missing.Contains(d.WorkforceProfileId))
                             .Select(d => new { d.WorkforceProfileId, d.FullName }).ToListAsync(ct))
                    byWorkforce.TryAdd(d.WorkforceProfileId, d.FullName);
            foreach (var row in rows.Where(r => r.PayeeType != MdfPayeeTypes.Doctor).Select(r => (r.PayeeType, r.PayeeId)).Distinct())
                result[row] = Show(byWorkforce.GetValueOrDefault(row.PayeeId));
        }

        return result;
    }

    // ── Pengecualian ─────────────────────────────────────────────────────────────────────────

    public async Task<ServiceFeeExceptionsResponse> GetExceptionsAsync(ServiceFeeReportQuery query, CancellationToken ct)
    {
        var s = ResolveScope(query);
        var maxRows = query.MaxRows ?? ServiceFeeReportLimits.DefaultExceptionRows;
        if (maxRows < 1 || maxRows > ServiceFeeReportLimits.MaxExceptionRows)
            throw new ServiceFeeReportBadRequestException($"Batas baris pengecualian harus 1 sampai {ServiceFeeReportLimits.MaxExceptionRows}.");

        var scan = ServiceFeeReportLimits.MaxExceptionScan;
        var all = new List<ServiceFeeExceptionRow>();
        var response = new ServiceFeeExceptionsResponse { Scope = ToInfo(s) };

        // 1. Baris invoice: unit tidak diketahui, jasa belum terhitung, jasa melebihi pendapatan.
        var items = await BuildItems(s, applyBasis: true)
            .OrderBy(r => r.InvoiceNumber).ThenBy(r => r.ItemId)
            .Take(scan + 1).ToListAsync(ct);
        if (items.Count > scan)
        {
            response.Truncated = true;
            items.RemoveAt(items.Count - 1);
        }

        var itemIds = items.Select(r => r.ItemId).ToList();
        var detailSums = itemIds.Count == 0
            ? new Dictionary<Guid, decimal>()
            : (await DetailsForItems(s).Where(d => itemIds.Contains(d.InvoiceItemId!.Value))
                    .GroupBy(d => d.InvoiceItemId!.Value)
                    .Select(g => new { ItemId = g.Key, Amount = g.Sum(d => d.CalculatedAmount) })
                    .ToListAsync(ct))
                .ToDictionary(x => x.ItemId, x => x.Amount);
        var anyDetail = itemIds.Count == 0
            ? new HashSet<Guid>()
            : (await _db.MdfServiceFeeDetails.AsNoTracking()
                    .Where(d => !d.IsDelete && d.InvoiceItemId != null && itemIds.Contains(d.InvoiceItemId.Value))
                    .Select(d => d.InvoiceItemId!.Value).Distinct().ToListAsync(ct))
                .ToHashSet();
        var discountByItem = itemIds.Count == 0
            ? new Dictionary<Guid, decimal>()
            : (await _db.BilDiscountApplications.AsNoTracking()
                    .Where(d => !d.IsDelete && d.InvoiceItemId != null && itemIds.Contains(d.InvoiceItemId.Value)
                        && d.ApprovalStatus == BillingDiscountApprovalStatuses.Approved)
                    .GroupBy(d => d.InvoiceItemId!.Value)
                    .Select(g => new { ItemId = g.Key, Amount = g.Sum(x => x.Amount) })
                    .ToListAsync(ct))
                .ToDictionary(x => x.ItemId, x => x.Amount);

        foreach (var r in items)
        {
            if (r.UnitId == null)
                all.Add(ItemException(r, ServiceFeeReportExceptionCodes.UnitUnknown, ServiceFeeExceptionSeverities.Warning,
                    "Unit kunjungan tidak diketahui; baris masuk kelompok 'Unit tidak diketahui'."));

            if (r.IsFeeBearing && r.DoctorServiceAmount > 0m && !anyDetail.Contains(r.ItemId))
                all.Add(ItemException(r, ServiceFeeReportExceptionCodes.FeeNotCalculated, ServiceFeeExceptionSeverities.Warning,
                    "Baris pembawa jasa belum punya rincian jasa (periode belum dihitung atau aturan belum ada)."));

            var net = r.Gross - discountByItem.GetValueOrDefault(r.ItemId);
            if (detailSums.TryGetValue(r.ItemId, out var feeSum) && feeSum > net)
            {
                var row = ItemException(r, ServiceFeeReportExceptionCodes.FeeExceedsRevenue, ServiceFeeExceptionSeverities.Error,
                    "Hak jasa pada baris ini melebihi nilai net baris.");
                row.Expected = net;
                row.Actual = feeSum;
                all.Add(row);
            }
        }

        // 2. Rincian jasa: tanpa baris invoice, dan pengecualian tingkat hasil jasa (satu kali per hasil jasa).
        var details = await BuildDetails(s).OrderBy(r => r.FeeNumber).ThenBy(r => r.DetailId).Take(scan + 1).ToListAsync(ct);
        if (details.Count > scan)
        {
            response.Truncated = true;
            details.RemoveAt(details.Count - 1);
        }

        var feeIds = details.Select(d => d.FeeId).Distinct().ToList();
        var traces = await LoadFeeTracesAsync(feeIds, ct);
        foreach (var fee in details.GroupBy(d => d.FeeId).Select(g => g.First()))
        {
            foreach (var e in FeeExceptions(fee.FeeStatus, fee.Route, fee.FeeFinal, traces[fee.FeeId]))
                all.Add(new ServiceFeeExceptionRow
                {
                    Code = e.Code, Severity = e.Severity, Message = e.Message, Expected = e.Expected, Actual = e.Actual,
                    ServiceFeeId = fee.FeeId, FeeNumber = fee.FeeNumber
                });
        }

        // Rincian tanpa baris invoice tidak masuk basis INVOICE/PAYMENT, jadi dicari sendiri menurut tanggal layanannya.
        var start = s.Start;
        var end = s.End;
        var orphans = await (
                from d in _db.MdfServiceFeeDetails.AsNoTracking().Where(d => !d.IsDelete && d.InvoiceItemId == null
                    && d.ServiceDate >= start && d.ServiceDate <= end)
                join f in _db.MdfServiceFees.AsNoTracking().Where(f => !f.IsDelete) on d.ServiceFeeId equals f.Id
                select new { d.Id, FeeId = f.Id, f.FeeNumber, d.CalculatedAmount })
            .OrderBy(x => x.FeeNumber).Take(ServiceFeeReportLimits.MaxExceptionRows).ToListAsync(ct);
        foreach (var o in orphans)
            all.Add(new ServiceFeeExceptionRow
            {
                Code = ServiceFeeReportExceptionCodes.FeeDetailWithoutInvoiceItem,
                Severity = ServiceFeeExceptionSeverities.Warning,
                Message = "Rincian jasa tidak terhubung ke baris invoice sehingga tidak dapat ditelusuri ke pendapatan.",
                ServiceFeeId = o.FeeId, FeeNumber = o.FeeNumber, ServiceFeeDetailId = o.Id, Actual = o.CalculatedAmount
            });

        response.ExceptionCount = all.Count;
        response.CountsByCode = all.GroupBy(e => e.Code)
            .Select(g => new ServiceFeeExceptionCodeCount { Code = g.Key, Severity = g.First().Severity, Count = g.Count() })
            .OrderBy(c => c.Severity == ServiceFeeExceptionSeverities.Error ? 0 : 1).ThenBy(c => c.Code, StringComparer.Ordinal)
            .ToList();
        response.Rows = all
            .OrderBy(e => e.Severity == ServiceFeeExceptionSeverities.Error ? 0 : 1).ThenBy(e => e.Code, StringComparer.Ordinal)
            .ThenBy(e => e.InvoiceNumber ?? e.FeeNumber, StringComparer.Ordinal)
            .Take(maxRows).ToList();
        return response;
    }

    private static ServiceFeeExceptionRow ItemException(ItemRow r, string code, string severity, string message) => new()
    {
        Code = code,
        Severity = severity,
        Message = message,
        InvoiceId = r.InvoiceId,
        InvoiceNumber = r.InvoiceNumber,
        InvoiceItemId = r.ItemId
    };

    private static string BuildContainsPattern(string search)
    {
        var trimmed = search.Trim();
        if (trimmed.Length > 100) trimmed = trimmed[..100];
        var escaped = trimmed.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");
        return $"%{escaped}%";
    }
}

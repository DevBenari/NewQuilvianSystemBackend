using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Planning.DTOs;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Planning.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Planning.Services;

/// <summary>
/// Rencana yang boleh dibaca pada halaman utama (<c>view=plan</c>) dan aturan angka pembaca
/// (<c>departmentId</c>, <c>status</c>, <c>createBy</c> → angka terbuka?). Disediakan
/// <see cref="ProcurementNeedPlanService.ResolvePlanViewAsync"/>.
/// </summary>
internal sealed record NeedPlanPlanView(IQueryable<PrcNeedPlan> Plans, Func<Guid, string, Guid?, bool> CanSeeValues);

/// <summary>
/// Ringkasan per bagian × tahun anggaran dan rincian satu baris per barang lintas versi untuk layar Rencana
/// Kebutuhan Tahunan (BE-PBJ-016; PBJ-PP-API 1.6; PBJ-DEC-145..147). Baca saja; tidak membuka transaksi.
/// </summary>
/// <remarks>
/// <para><b>Cakupan.</b> Sama dengan <c>GET /need-plans?view=plan</c>: rencana yang boleh dibaca dan sudah lewat Kepala
/// Departemen, ditambah draf/dikembalikan bagi pemegang <c>Update</c> + <c>ReadAllUnits</c>. Versi <c>CANCELLED</c>
/// tidak dipakai.</para>
/// <para><b>Status baris (PBJ-DEC-146).</b> Per kunci baris (<c>LineKey</c>) dalam satu bagian × tahun: ada di versi berlaku
/// <c>APPROVED</c> → Disetujui penuh/dengan penyesuaian; selain itu ada di versi <c>PENDING_APPROVAL</c> → Menunggu
/// persetujuan; selain itu versi terakhir yang memuatnya <c>REJECTED</c> → Tidak disetujui, <c>SUPERSEDED</c> → Dihapus
/// pada revisi. Baris draf/dikembalikan tidak dihitung.</para>
/// <para><b>Contoh.</b> v1 IGD 2027 disetujui memuat Komputer, Printer, UPS; revisi v2 disetujui memuat Komputer dan Printer
/// (Printer dikoreksi Keuangan); revisi v3 di Review Keuangan menambah Scanner → Komputer Disetujui penuh, Printer
/// Disetujui dengan penyesuaian, Scanner Menunggu persetujuan, UPS Dihapus pada revisi.</para>
/// <para><b>Volume.</b> Satu kueri rencana, satu kueri baris, satu kueri riwayat koreksi, dan (untuk <c>/lines</c>) satu
/// kueri pemakaian per permintaan; saring, hitung, urut, dan potong halaman di memori.</para>
/// </remarks>
public sealed class ProcurementNeedPlanBreakdownService
{
    /// <summary>Versi yang barisnya dihitung. Draf/dikembalikan hanya menentukan "versi terbaru" pada ringkasan.</summary>
    private static readonly string[] CountedStatuses =
    [
        ProcurementStatuses.Plan.Approved,
        ProcurementStatuses.Plan.Superseded,
        ProcurementStatuses.Plan.Rejected,
        ProcurementStatuses.Plan.PendingApproval
    ];

    private readonly ApplicationDbContext _dbContext;
    private readonly ProcurementNeedPlanService _needPlanService;
    private readonly ProcurementPlanQuotaService _quotaService;

    public ProcurementNeedPlanBreakdownService(
        ApplicationDbContext dbContext,
        ProcurementNeedPlanService needPlanService,
        ProcurementPlanQuotaService quotaService)
    {
        _dbContext = dbContext;
        _needPlanService = needPlanService;
        _quotaService = quotaService;
    }

    /// <summary>Tab Ringkasan Per Bagian: satu baris per bagian × tahun, urut tahun turun lalu nama bagian.</summary>
    public async Task<PagedResult<NeedPlanUnitSummaryItem>> GetUnitsAsync(
        ClaimsPrincipal user, NeedPlanBreakdownQuery request, CancellationToken cancellationToken)
    {
        var groups = await LoadAsync(user, request, cancellationToken);
        var search = Clean(request.Search);
        var status = Upper(request.Status);
        var units = new List<NeedPlanUnitSummaryItem>();

        foreach (var group in groups)
        {
            if (search != null && !group.DepartmentName.Contains(search, StringComparison.OrdinalIgnoreCase)) continue;

            var lines = group.Lines.Where(x => !request.NeededMonth.HasValue || x.NeededMonth == request.NeededMonth).ToList();
            if (status != null && !lines.Any(x => x.StatusGroup == status)) continue;
            // Bagian yang hanya punya draf/dikembalikan tetap tampil (hitungan 0) selama tidak ada saringan baris.
            if (lines.Count == 0 && (group.Lines.Count > 0 || request.NeededMonth.HasValue)) continue;

            var approved = lines.Where(x => x.StatusGroup == NeedPlanBreakdownStatuses.Groups.Approved).ToList();
            var valuesVisible = approved.All(x => x.ValuesVisible);
            units.Add(new NeedPlanUnitSummaryItem
            {
                DepartmentId = group.DepartmentId,
                DepartmentName = group.DepartmentName,
                FiscalYear = group.FiscalYear,
                FirstCreatedAt = group.FirstCreatedAt,
                GoodsItemCount = lines.Count(x => x.NeedType == NeedPlanBreakdownStatuses.NeedTypes.Goods),
                ServiceItemCount = lines.Count(x => x.NeedType == NeedPlanBreakdownStatuses.NeedTypes.Service),
                TotalItemCount = lines.Count,
                ApprovedCount = approved.Count,
                PendingCount = lines.Count(x => x.StatusGroup == NeedPlanBreakdownStatuses.Groups.Pending),
                HistoryCount = lines.Count(x => x.StatusGroup == NeedPlanBreakdownStatuses.Groups.History),
                ApprovedTotal = valuesVisible ? approved.Sum(x => x.ApprovedTotal ?? 0) : null,
                LatestPlanId = group.Latest.Id,
                LatestPlanNumber = group.Latest.PlanNumber,
                LatestVersionNo = group.Latest.VersionNo,
                LatestStatus = group.Latest.Status,
                LatestStatusLabel = ProcurementStatuses.Plan.LabelOf(group.Latest.Status),
                ValuesVisible = valuesVisible
            });
        }

        // groups sudah urut tahun turun lalu nama bagian.
        return Page(units, request.PageNumber, request.PageSize);
    }

    /// <summary>
    /// Tab Seluruh Rincian Kebutuhan dan halaman rincian bagian: satu baris per <c>LineKey</c>, urut tahun turun, nama
    /// bagian, bulan kebutuhan, lalu nomor urut baris. Progres pengadaan dihitung untuk baris pada halaman ini saja.
    /// </summary>
    public async Task<PagedResult<NeedPlanBreakdownLineItem>> GetLinesAsync(
        ClaimsPrincipal user, NeedPlanBreakdownQuery request, CancellationToken cancellationToken)
    {
        var lines = FilterLines(await LoadAsync(user, request, cancellationToken), request);
        var page = Page(lines, request.PageNumber, request.PageSize);
        await ApplyProgressAsync(page.Items, cancellationToken);
        return page;
    }

    /// <summary>Keterangan "a disetujui · b menunggu · c histori" dan baris total untuk seluruh baris yang lolos saringan.</summary>
    public async Task<NeedPlanBreakdownSummaryResponse> GetLinesSummaryAsync(
        ClaimsPrincipal user, NeedPlanBreakdownQuery request, CancellationToken cancellationToken)
    {
        var lines = FilterLines(await LoadAsync(user, request, cancellationToken), request);
        var approved = lines.Where(x => x.StatusGroup == NeedPlanBreakdownStatuses.Groups.Approved).ToList();
        var valuesVisible = approved.All(x => x.ValuesVisible);
        return new NeedPlanBreakdownSummaryResponse
        {
            TotalCount = lines.Count,
            ApprovedCount = approved.Count,
            PendingCount = lines.Count(x => x.StatusGroup == NeedPlanBreakdownStatuses.Groups.Pending),
            HistoryCount = lines.Count(x => x.StatusGroup == NeedPlanBreakdownStatuses.Groups.History),
            ApprovedTotal = valuesVisible ? approved.Sum(x => x.ApprovedTotal ?? 0) : null,
            ValuesVisible = valuesVisible
        };
    }

    // ------------------------------------------------------------------ penurunan data

    private sealed record PlanRow(
        Guid Id, string? PlanNumber, int VersionNo, Guid DepartmentId, string DepartmentName, int FiscalYear,
        string Status, bool IsCurrentVersion, Guid CreateBy, DateTime CreateDateTime);

    private sealed record LineRow(
        Guid NeedPlanId, Guid LineKey, Guid ItemId, string ItemCode, string ItemName, bool IsGoods, string? MeasurementName,
        decimal Quantity, decimal EstimatedTotal, int? NeededMonth, string? FundSourceName);

    private sealed record PlanLine(LineRow Row, int LineNo);

    private sealed record UnitGroup(
        Guid DepartmentId, string DepartmentName, int FiscalYear, DateTime FirstCreatedAt, PlanRow Latest,
        List<NeedPlanBreakdownLineItem> Lines);

    /// <summary>
    /// Memuat rencana dalam cakupan (saringan tahun dan bagian diterapkan di basis data), lalu menurunkan status setiap
    /// <c>LineKey</c> per bagian × tahun. Hasil urut tahun turun lalu nama bagian.
    /// </summary>
    private async Task<List<UnitGroup>> LoadAsync(ClaimsPrincipal user, NeedPlanBreakdownQuery request, CancellationToken cancellationToken)
    {
        var view = await _needPlanService.ResolvePlanViewAsync(user, cancellationToken);
        var query = view.Plans.Where(x => x.Status != ProcurementStatuses.Plan.Cancelled);
        if (request.FiscalYear.HasValue) query = query.Where(x => x.FiscalYear == request.FiscalYear.Value);
        if (request.DepartmentId.HasValue) query = query.Where(x => x.DepartmentId == request.DepartmentId.Value);

        var plans = await query
            .Select(x => new PlanRow(
                x.Id, x.PlanNumber, x.VersionNo, x.DepartmentId, x.Department!.DepartmentName, x.FiscalYear,
                x.Status, x.IsCurrentVersion, x.CreateBy, x.CreateDateTime))
            .ToListAsync(cancellationToken);
        if (plans.Count == 0) return new List<UnitGroup>();

        var countedIds = plans.Where(x => CountedStatuses.Contains(x.Status)).Select(x => x.Id).ToList();
        var lineRows = countedIds.Count == 0
            ? new List<LineRow>()
            : await _dbContext.PrcNeedPlanLines.AsNoTracking()
                .Where(x => countedIds.Contains(x.NeedPlanId) && !x.IsDelete)
                .Select(x => new LineRow(
                    x.NeedPlanId, x.LineKey, x.ItemId, x.Item!.ItemCode, x.Item.ItemName,
                    x.Item.ProcurementType == null || x.Item.ProcurementType.IsGoods,
                    x.Item.Measurement != null ? x.Item.Measurement.MeasurementName : null,
                    x.Quantity, x.EstimatedTotal, x.NeededMonth,
                    x.FundSource != null ? x.FundSource.FundSourceName : null))
                .ToListAsync(cancellationToken);
        var notes = await _needPlanService.ReadCorrectionNotesAsync(countedIds, cancellationToken);

        // Nomor urut baris per versi: urut kode barang seperti detail rencana, mulai 1.
        var linesByPlan = lineRows
            .GroupBy(x => x.NeedPlanId)
            .ToDictionary(g => g.Key, g => NumberLines(g));

        return plans
            .GroupBy(x => (x.DepartmentId, x.FiscalYear))
            .Select(g => BuildGroup(g.ToList(), linesByPlan, notes, view.CanSeeValues))
            .OrderByDescending(x => x.FiscalYear)
            .ThenBy(x => x.DepartmentName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.DepartmentId)
            .ToList();
    }

    private static Dictionary<Guid, PlanLine> NumberLines(IEnumerable<LineRow> planLines)
    {
        var result = new Dictionary<Guid, PlanLine>();
        var lineNo = 0;
        foreach (var row in planLines.OrderBy(x => x.ItemCode, StringComparer.Ordinal).ThenBy(x => x.LineKey))
        {
            lineNo++;
            result.TryAdd(row.LineKey, new PlanLine(row, lineNo));
        }
        return result;
    }

    private static UnitGroup BuildGroup(
        List<PlanRow> groupPlans,
        IReadOnlyDictionary<Guid, Dictionary<Guid, PlanLine>> linesByPlan,
        IReadOnlyDictionary<Guid, Dictionary<Guid, string>> notes,
        Func<Guid, string, Guid?, bool> canSeeValues)
    {
        var chronological = groupPlans.OrderBy(x => x.CreateDateTime).ThenBy(x => x.VersionNo).ToList();
        var first = chronological[0];
        var latest = chronological[^1];
        var counted = chronological.Where(x => CountedStatuses.Contains(x.Status)).ToList();
        var current = counted.FirstOrDefault(x => x.IsCurrentVersion && x.Status == ProcurementStatuses.Plan.Approved);
        var pending = counted.Where(x => x.Status == ProcurementStatuses.Plan.PendingApproval).Reverse().ToList();

        Dictionary<Guid, PlanLine> LinesOf(PlanRow plan) =>
            linesByPlan.TryGetValue(plan.Id, out var found) ? found : new Dictionary<Guid, PlanLine>();

        var lineKeys = counted.SelectMany(x => LinesOf(x).Keys).Distinct().ToList();
        var items = new List<NeedPlanBreakdownLineItem>(lineKeys.Count);
        foreach (var key in lineKeys)
        {
            PlanRow source;
            string lineStatus;
            if (current != null && LinesOf(current).ContainsKey(key))
            {
                source = current;
                var corrected = notes.TryGetValue(current.Id, out var currentNotes) && currentNotes.ContainsKey(key);
                lineStatus = corrected ? NeedPlanBreakdownStatuses.ApprovedAdjusted : NeedPlanBreakdownStatuses.ApprovedFull;
            }
            else if (pending.FirstOrDefault(x => LinesOf(x).ContainsKey(key)) is { } pendingPlan)
            {
                source = pendingPlan;
                lineStatus = NeedPlanBreakdownStatuses.Pending;
            }
            else
            {
                source = counted.Last(x => LinesOf(x).ContainsKey(key));
                lineStatus = source.Status == ProcurementStatuses.Plan.Rejected
                    ? NeedPlanBreakdownStatuses.NotApproved
                    : NeedPlanBreakdownStatuses.RemovedInRevision;
            }

            var line = LinesOf(source)[key];
            var row = line.Row;
            var statusGroup = NeedPlanBreakdownStatuses.GroupOf(lineStatus);
            var valuesVisible = canSeeValues(source.DepartmentId, source.Status, source.CreateBy);
            var carriesValues = statusGroup == NeedPlanBreakdownStatuses.Groups.Approved && valuesVisible;
            var needType = row.IsGoods ? NeedPlanBreakdownStatuses.NeedTypes.Goods : NeedPlanBreakdownStatuses.NeedTypes.Service;

            items.Add(new NeedPlanBreakdownLineItem
            {
                LineKey = key,
                NeedPlanId = source.Id,
                PlanNumber = source.PlanNumber,
                LineNo = line.LineNo,
                DepartmentId = source.DepartmentId,
                DepartmentName = source.DepartmentName,
                FiscalYear = source.FiscalYear,
                ItemId = row.ItemId,
                ItemCode = row.ItemCode,
                ItemName = row.ItemName,
                NeedType = needType,
                NeedTypeLabel = NeedPlanBreakdownStatuses.NeedTypes.LabelOf(needType),
                MeasurementName = row.MeasurementName,
                ApprovedQuantity = carriesValues ? row.Quantity : null,
                ApprovedTotal = carriesValues ? row.EstimatedTotal : null,
                LineStatus = lineStatus,
                LineStatusLabel = NeedPlanBreakdownStatuses.Labels[lineStatus],
                StatusGroup = statusGroup,
                NeededMonth = row.NeededMonth,
                FundSourceName = row.FundSourceName,
                DiscussionNote = notes.TryGetValue(source.Id, out var sourceNotes) && sourceNotes.TryGetValue(key, out var note) ? note : null,
                FirstCreatedAt = counted.First(x => LinesOf(x).ContainsKey(key)).CreateDateTime,
                ValuesVisible = valuesVisible
            });
        }

        return new UnitGroup(first.DepartmentId, first.DepartmentName, first.FiscalYear, first.CreateDateTime, latest, items);
    }

    private static List<NeedPlanBreakdownLineItem> FilterLines(List<UnitGroup> groups, NeedPlanBreakdownQuery request)
    {
        var needType = Upper(request.NeedType);
        var status = Upper(request.Status);
        var search = Clean(request.Search);
        return groups
            .SelectMany(x => x.Lines)
            .Where(x => !request.NeededMonth.HasValue || x.NeededMonth == request.NeededMonth)
            .Where(x => needType == null || x.NeedType == needType)
            .Where(x => status == null || x.StatusGroup == status)
            .Where(x => search == null ||
                        x.ItemName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        x.ItemCode.Contains(search, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(x => x.FiscalYear)
            .ThenBy(x => x.DepartmentName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.DepartmentId)
            .ThenBy(x => x.NeededMonth ?? int.MaxValue)
            .ThenBy(x => x.LineNo)
            .ThenBy(x => x.ItemCode, StringComparer.Ordinal)
            .ThenBy(x => x.LineKey)
            .ToList();
    }

    /// <summary>
    /// Progres baris disetujui yang angkanya terbuka: pemakaian PR + alokasi rencana paket dibanding kuantitas disetujui.
    /// Contoh: disetujui 10, dipakai PR 4, dialokasikan paket 0 → Sebagian diproses; dipakai 6 + dialokasikan 4 → Seluruhnya.
    /// </summary>
    private async Task ApplyProgressAsync(List<NeedPlanBreakdownLineItem> items, CancellationToken cancellationToken)
    {
        var approved = items.Where(x => x.StatusGroup == NeedPlanBreakdownStatuses.Groups.Approved && x.ApprovedQuantity.HasValue).ToList();
        if (approved.Count == 0) return;

        var usage = await _quotaService.GetUsageAsync(approved.Select(x => x.LineKey).ToList(), null, cancellationToken);
        foreach (var item in approved)
        {
            var used = usage.GetValueOrDefault(item.LineKey) ?? PlanLineUsage.None;
            var processed = used.UsedByPurchaseRequest + used.AllocatedToPackage;
            item.ProgressStatus = processed <= 0
                ? NeedPlanBreakdownStatuses.Progress.NotStarted
                : processed >= item.ApprovedQuantity!.Value
                    ? NeedPlanBreakdownStatuses.Progress.Completed
                    : NeedPlanBreakdownStatuses.Progress.Partial;
            item.ProgressStatusLabel = NeedPlanBreakdownStatuses.Progress.Labels[item.ProgressStatus];
        }
    }

    private static PagedResult<T> Page<T>(List<T> items, int pageNumber, int pageSize) => new()
    {
        PageNumber = pageNumber,
        PageSize = pageSize,
        TotalData = items.Count,
        TotalPage = pageSize <= 0 ? 0 : (int)Math.Ceiling(items.Count / (double)pageSize),
        Items = items.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList()
    };

    private static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string? Upper(string? value) => Clean(value)?.ToUpperInvariant();
}

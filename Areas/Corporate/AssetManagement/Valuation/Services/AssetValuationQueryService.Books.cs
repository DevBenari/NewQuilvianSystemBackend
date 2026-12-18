using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Models;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;

public sealed partial class AssetValuationQueryService
{
    private const string DefaultBookSort = "inventorynumber";
    private const string DefaultReportSort = "group";
    private const int MaxPeriodOptions = 120;

    private static readonly CultureInfo Indonesian = CultureInfo.GetCultureInfo("id-ID");

    public async Task<AssetBookMetadataResponse> GetBookMetadataAsync(CancellationToken cancellationToken = default)
    {
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var current = AssetValuationPeriod.Current();
        var books = ScopedBooks(entity.LegalEntityId);
        var processed = (await ProcessedPeriodsQuery(entity.LegalEntityId).ToListAsync(cancellationToken)).ToHashSet();
        var lastProcessed = processed.Count == 0 ? (DateOnly?)null : processed.Max();

        var firstPeriod = await _context.AstAssetValueEntries
            .AsNoTracking()
            .Where(x => !x.IsDelete && books.Any(b => b.AssetId == x.AssetId))
            .MinAsync(x => (DateOnly?)x.Period, cancellationToken);
        var start = firstPeriod is { } first && AssetValuationPeriod.Of(first) < current ? AssetValuationPeriod.Of(first) : current;
        var periods = new List<AssetBookPeriodOptionResponse>();
        for (var period = current; period >= start && periods.Count < MaxPeriodOptions; period = period.AddMonths(-1))
        {
            periods.Add(new AssetBookPeriodOptionResponse
            {
                Value = PeriodValue(period),
                Label = AssetValuationPeriod.Format(period),
                IsProcessed = processed.Contains(period)
            });
        }

        var groups = await books
            .Select(x => new AssetBookFilterOptionResponse
            {
                Id = x.Asset!.AssetGroupId,
                Code = x.Asset.AssetGroup != null ? x.Asset.AssetGroup.InventoryCode : string.Empty,
                Name = x.Asset.AssetGroup != null ? x.Asset.AssetGroup.GroupName : string.Empty
            })
            .Distinct()
            .OrderBy(x => x.Code)
            .ToListAsync(cancellationToken);

        var units = await _context.AstAssetPlacements
            .AsNoTracking()
            .Where(x => !x.IsDelete && books.Any(b => b.AssetId == x.AssetId))
            .Select(x => new AssetBookFilterOptionResponse
            {
                Id = x.OrganizationUnitId,
                Code = x.OrganizationUnit != null ? x.OrganizationUnit.UnitCode : string.Empty,
                Name = x.OrganizationUnit != null ? x.OrganizationUnit.UnitName : string.Empty
            })
            .Distinct()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return new AssetBookMetadataResponse
        {
            CurrentPeriod = PeriodValue(current),
            CurrentPeriodLabel = AssetValuationPeriod.Format(current),
            LastProcessedPeriod = lastProcessed is { } last ? PeriodValue(last) : null,
            LastProcessedPeriodLabel = lastProcessed is { } lastLabel ? AssetValuationPeriod.Format(lastLabel) : null,
            Periods = periods,
            Groups = groups,
            Units = units,
            SortOptions =
            [
                Sort("inventoryNumber", "Nomor Inventaris"),
                Sort("name", "Nama Aset"),
                Sort("group", "Kelompok"),
                Sort("unit", "Unit"),
                Sort("capitalizedCost", "Biaya Tercatat"),
                Sort("netBookValue", "Nilai Buku")
            ],
            ReportSortOptions =
            [
                Sort("group", "Kelompok dan Unit"),
                Sort("unit", "Unit"),
                Sort("inventoryNumber", "Nomor Inventaris"),
                Sort("netBookValue", "Nilai Buku")
            ],
            QueryParameters =
            [
                Parameter("asOfPeriod", "string", "Periode YYYY-MM; nilai dihitung dari entri buku sampai akhir periode itu. Kosong = bulan berjalan", "2026-11"),
                Parameter("search", "string", "Mencari pada nomor inventaris dan nama aset", null),
                Parameter("assetGroupId", "guid", "Kelompok aset", null),
                Parameter("organizationUnitId", "guid", "Unit tempat aset ditempatkan pada akhir periode", null),
                Parameter("isCapitalized", "boolean", "true = hanya aset yang dikapitalisasi", "true"),
                Parameter("sortBy", "string", "Lihat sortOptions atau reportSortOptions", "inventoryNumber"),
                Parameter("sortDirection", "string", "asc atau desc", "asc"),
                Parameter("pageNumber", "integer", "Halaman, mulai 1", "1"),
                Parameter("pageSize", "integer", $"Jumlah baris per halaman, maksimal {MaxPageSize}", "25")
            ],
            MaxExportRows = AssetReportQueryService.MaxExportRows
        };
    }

    public Task<PagedResult<AssetBookListItemResponse>> GetBooksAsync(AssetBookPagedQuery request, CancellationToken cancellationToken = default) =>
        PageBooksAsync(request, DefaultBookSort, cancellationToken);

    public Task<PagedResult<AssetBookListItemResponse>> GetAcquisitionCostsAsync(AssetBookPagedQuery request, CancellationToken cancellationToken = default) =>
        PageBooksAsync(request, DefaultBookSort, cancellationToken);

    public Task<PagedResult<AssetBookListItemResponse>> GetValuationReportAsync(AssetBookPagedQuery request, CancellationToken cancellationToken = default) =>
        PageBooksAsync(request, DefaultReportSort, cancellationToken);

    public async Task<AssetBookTotalsResponse> GetBookTotalsAsync(AssetBookPagedQuery request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var asOf = ResolveAsOfPeriod(request.AsOfPeriod);
        var values = await QueryBooks(entity.LegalEntityId, asOf, request, null)
            .Select(x => new
            {
                x.IsCapitalized,
                x.AcquisitionCost,
                x.PriceCorrection,
                x.CapitalizedImprovement,
                x.CapitalizedCost,
                x.AccumulatedDepreciation,
                x.AccumulatedImpairment,
                x.NetBookValue,
                x.PeriodDepreciation
            })
            .ToListAsync(cancellationToken);
        var processedPeriods = ProcessedPeriodsQuery(entity.LegalEntityId);
        var isProcessed = await processedPeriods.AnyAsync(x => x == asOf, cancellationToken);
        var lastProcessed = await processedPeriods.MaxAsync(x => (DateOnly?)x, cancellationToken);

        return new AssetBookTotalsResponse
        {
            AsOfPeriod = asOf,
            AsOfPeriodLabel = AssetValuationPeriod.Format(asOf),
            IsPeriodProcessed = isProcessed,
            LastProcessedPeriod = lastProcessed,
            LastProcessedPeriodLabel = lastProcessed is { } last ? AssetValuationPeriod.Format(last) : null,
            AssetCount = values.Count,
            CapitalizedCount = values.Count(x => x.IsCapitalized),
            AcquisitionCost = values.Sum(x => x.AcquisitionCost),
            CapitalizedAcquisitionCost = values.Where(x => x.IsCapitalized).Sum(x => x.AcquisitionCost),
            PriceCorrection = values.Sum(x => x.PriceCorrection),
            CapitalizedImprovement = values.Sum(x => x.CapitalizedImprovement),
            CapitalizedCost = values.Sum(x => x.CapitalizedCost),
            AccumulatedDepreciation = values.Sum(x => x.AccumulatedDepreciation),
            AccumulatedImpairment = values.Sum(x => x.AccumulatedImpairment),
            NetBookValue = values.Sum(x => x.NetBookValue),
            PeriodDepreciation = values.Sum(x => x.PeriodDepreciation)
        };
    }

    public async Task<AssetBookDetailResponse> GetBookAsync(Guid assetId, CancellationToken cancellationToken = default)
    {
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var detail = await ScopedBooks(entity.LegalEntityId)
            .Where(x => x.AssetId == assetId)
            .Select(x => new AssetBookDetailResponse
            {
                AssetId = x.AssetId,
                InventoryNumber = x.Asset!.InventoryNumber,
                AssetName = x.Asset.AssetName,
                AssetGroupId = x.Asset.AssetGroupId,
                InventoryCode = x.Asset.AssetGroup != null ? x.Asset.AssetGroup.InventoryCode : null,
                GroupName = x.Asset.AssetGroup != null ? x.Asset.AssetGroup.GroupName : null,
                CategoryName = x.Asset.AssetGroup != null && x.Asset.AssetGroup.Category != null ? x.Asset.AssetGroup.Category.CategoryName : null,
                OrganizationUnitId = x.Asset.CurrentOrganizationUnitId,
                OrganizationUnitName = x.Asset.CurrentOrganizationUnit != null ? x.Asset.CurrentOrganizationUnit.UnitName : null,
                LocationName = x.Asset.CurrentLocation != null ? x.Asset.CurrentLocation.LocationName : null,
                AcquisitionType = x.Asset.AcquisitionType,
                AcquisitionDate = x.Asset.AcquisitionDate,
                ReadyForUseDate = x.Asset.ReadyForUseDate,
                IsCapitalized = x.IsCapitalized,
                IsDepreciable = x.IsDepreciable,
                BookStatus = x.BookStatus,
                StoppedAt = x.StoppedAt,
                AcquisitionCost = x.AcquisitionCost,
                CapitalizedCost = x.CapitalizedCost,
                AccumulatedDepreciation = x.AccumulatedDepreciation,
                AccumulatedImpairment = x.AccumulatedImpairment,
                NetBookValue = x.CapitalizedCost - x.AccumulatedDepreciation - x.AccumulatedImpairment,
                ResidualValue = x.ResidualValue,
                UsefulLifeMonths = x.UsefulLifeMonths,
                DepreciatedMonths = x.DepreciatedMonths,
                HasEstimateOverride = x.HasEstimateOverride,
                DepreciationStartPeriod = x.DepreciationStartPeriod,
                LastDepreciatedPeriod = x.LastDepreciatedPeriod
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AssetManagementException.NotFound(AssetValuationErrorCodes.NotFound, AssetValuationMessages.BookNotFound);

        var entries = await _context.AstAssetValueEntries
            .AsNoTracking()
            .Where(x => x.AssetId == assetId && !x.IsDelete)
            .GroupBy(x => x.AssetId)
            .Select(x => new
            {
                Count = x.Count(),
                PriceCorrection = x.Sum(e => e.EntryType == ValueEntryType.KoreksiHargaPerolehan ? e.CostDelta : 0m),
                CapitalizedImprovement = x.Sum(e => e.EntryType == ValueEntryType.PerbaikanBesar ? e.CostDelta : 0m)
            })
            .FirstOrDefaultAsync(cancellationToken);
        var openRequest = await _context.AstValueChangeRequests
            .AsNoTracking()
            .Where(x => x.AssetId == assetId && x.Status == ValueChangeStatus.Diajukan && !x.IsDelete)
            .Select(x => new { x.Id, x.RequestNumber })
            .FirstOrDefaultAsync(cancellationToken);

        detail.EntryCount = entries?.Count ?? 0;
        detail.PriceCorrection = entries?.PriceCorrection ?? 0m;
        detail.CapitalizedImprovement = entries?.CapitalizedImprovement ?? 0m;
        detail.RemainingMonths = Math.Max(0, detail.UsefulLifeMonths - detail.DepreciatedMonths);
        detail.AcquisitionTypeName = AssetRegisterLabels.AcquisitionType(detail.AcquisitionType);
        detail.BookStatusName = AssetValuationLabels.BookStatus(detail.BookStatus);
        detail.DepreciationStartPeriodLabel = AssetValuationPeriod.Format(detail.DepreciationStartPeriod);
        detail.LastDepreciatedPeriodLabel = detail.LastDepreciatedPeriod is { } lastPeriod ? AssetValuationPeriod.Format(lastPeriod) : null;
        detail.OpenValueChangeId = openRequest?.Id;
        detail.OpenValueChangeNumber = openRequest?.RequestNumber;
        return detail;
    }

    private async Task<PagedResult<AssetBookListItemResponse>> PageBooksAsync(AssetBookPagedQuery request, string defaultSort, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var asOf = ResolveAsOfPeriod(request.AsOfPeriod);
        var rows = QueryBooks(entity.LegalEntityId, asOf, request, defaultSort);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 25 : Math.Min(request.PageSize, MaxPageSize);
        var total = await rows.CountAsync(cancellationToken);
        var items = await rows.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        items.ForEach(DescribeBook);

        return new PagedResult<AssetBookListItemResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize),
            Items = items
        };
    }

    private IQueryable<AssetBookListItemResponse> QueryBooks(Guid legalEntityId, DateOnly asOf, AssetBookPagedQuery request, string? defaultSort)
    {
        var cutoff = AssetDepreciationRunService.PeriodEndUtc(asOf);
        var placements = _context.AstAssetPlacements
            .AsNoTracking()
            .Where(x => !x.IsDelete && x.StartAt < cutoff && (x.EndAt == null || x.EndAt >= cutoff));
        var totals = _context.AstAssetValueEntries
            .AsNoTracking()
            .Where(x => !x.IsDelete && x.Period <= asOf)
            .GroupBy(x => x.AssetId)
            .Select(x => new
            {
                AssetId = x.Key,
                CapitalizedCost = x.Sum(e => e.CostDelta),
                PriceCorrection = x.Sum(e => e.EntryType == ValueEntryType.KoreksiHargaPerolehan ? e.CostDelta : 0m),
                CapitalizedImprovement = x.Sum(e => e.EntryType == ValueEntryType.PerbaikanBesar ? e.CostDelta : 0m),
                AccumulatedDepreciation = x.Sum(e => e.AccumulatedDepreciationDelta),
                AccumulatedImpairment = x.Sum(e => e.AccumulatedImpairmentDelta),
                PeriodDepreciation = x.Sum(e =>
                    e.Period == asOf && (e.EntryType == ValueEntryType.Penyusutan || e.EntryType == ValueEntryType.PenyesuaianPenyusutan)
                        ? e.AccumulatedDepreciationDelta
                        : 0m)
            });

        var query = from book in ScopedBooks(legalEntityId)
                    join total in totals on book.AssetId equals total.AssetId
                    select new
                    {
                        Book = book,
                        Total = total,
                        UnitId = placements
                            .Where(p => p.AssetId == book.AssetId)
                            .OrderByDescending(p => p.StartAt)
                            .Select(p => (Guid?)p.OrganizationUnitId)
                            .FirstOrDefault(),
                        UnitName = placements
                            .Where(p => p.AssetId == book.AssetId)
                            .OrderByDescending(p => p.StartAt)
                            .Select(p => p.OrganizationUnit!.UnitName)
                            .FirstOrDefault()
                    };

        if (request.AssetGroupId is { } groupId && groupId != Guid.Empty)
        {
            query = query.Where(x => x.Book.Asset!.AssetGroupId == groupId);
        }

        if (request.OrganizationUnitId is { } unitId && unitId != Guid.Empty)
        {
            query = query.Where(x => x.UnitId == unitId);
        }

        if (request.IsCapitalized is { } isCapitalized)
        {
            query = query.Where(x => x.Book.IsCapitalized == isCapitalized);
        }

        var keyword = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim().ToUpper();
        if (keyword != null)
        {
            query = query.Where(x =>
                (x.Book.Asset!.InventoryNumber != null && x.Book.Asset.InventoryNumber.ToUpper().Contains(keyword)) ||
                x.Book.Asset.AssetName.ToUpper().Contains(keyword));
        }

        if (defaultSort != null)
        {
            var descending = string.Equals(request.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);
            var key = string.IsNullOrWhiteSpace(request.SortBy) ? defaultSort : request.SortBy.Trim().ToLowerInvariant();
            var ordered = key switch
            {
                "name" => descending ? query.OrderByDescending(x => x.Book.Asset!.AssetName) : query.OrderBy(x => x.Book.Asset!.AssetName),
                "group" => (descending
                        ? query.OrderByDescending(x => x.Book.Asset!.AssetGroup!.InventoryCode)
                        : query.OrderBy(x => x.Book.Asset!.AssetGroup!.InventoryCode))
                    .ThenBy(x => x.UnitName),
                "unit" => descending ? query.OrderByDescending(x => x.UnitName) : query.OrderBy(x => x.UnitName),
                "capitalizedcost" => descending ? query.OrderByDescending(x => x.Total.CapitalizedCost) : query.OrderBy(x => x.Total.CapitalizedCost),
                "netbookvalue" => descending
                    ? query.OrderByDescending(x => x.Total.CapitalizedCost - x.Total.AccumulatedDepreciation - x.Total.AccumulatedImpairment)
                    : query.OrderBy(x => x.Total.CapitalizedCost - x.Total.AccumulatedDepreciation - x.Total.AccumulatedImpairment),
                _ => descending ? query.OrderByDescending(x => x.Book.Asset!.InventoryNumber) : query.OrderBy(x => x.Book.Asset!.InventoryNumber)
            };
            query = ordered.ThenBy(x => x.Book.Asset!.InventoryNumber).ThenBy(x => x.Book.AssetId);
        }

        return query.Select(x => new AssetBookListItemResponse
        {
            AssetId = x.Book.AssetId,
            InventoryNumber = x.Book.Asset!.InventoryNumber,
            AssetName = x.Book.Asset.AssetName,
            AssetGroupId = x.Book.Asset.AssetGroupId,
            InventoryCode = x.Book.Asset.AssetGroup != null ? x.Book.Asset.AssetGroup.InventoryCode : null,
            GroupName = x.Book.Asset.AssetGroup != null ? x.Book.Asset.AssetGroup.GroupName : null,
            CategoryName = x.Book.Asset.AssetGroup != null && x.Book.Asset.AssetGroup.Category != null ? x.Book.Asset.AssetGroup.Category.CategoryName : null,
            OrganizationUnitId = x.UnitId,
            OrganizationUnitName = x.UnitName,
            AcquisitionType = x.Book.Asset.AcquisitionType,
            AcquisitionDate = x.Book.Asset.AcquisitionDate,
            IsCapitalized = x.Book.IsCapitalized,
            IsDepreciable = x.Book.IsDepreciable,
            BookStatus = x.Book.BookStatus,
            AcquisitionCost = x.Book.AcquisitionCost,
            PriceCorrection = x.Total.PriceCorrection,
            CapitalizedImprovement = x.Total.CapitalizedImprovement,
            CapitalizedCost = x.Total.CapitalizedCost,
            AccumulatedDepreciation = x.Total.AccumulatedDepreciation,
            AccumulatedImpairment = x.Total.AccumulatedImpairment,
            NetBookValue = x.Total.CapitalizedCost - x.Total.AccumulatedDepreciation - x.Total.AccumulatedImpairment,
            PeriodDepreciation = x.Total.PeriodDepreciation
        });
    }

    private IQueryable<AstAssetBook> ScopedBooks(Guid legalEntityId) =>
        _context.AstAssetBooks
            .AsNoTracking()
            .Where(x => !x.IsDelete && !x.Asset!.IsDelete && x.Asset.LegalEntityId == legalEntityId);

    private IQueryable<DateOnly> ProcessedPeriodsQuery(Guid legalEntityId) =>
        _context.AstDepreciationRuns
            .AsNoTracking()
            .Where(x => x.LegalEntityId == legalEntityId && !x.IsDelete)
            .Select(x => x.Period);

    private static DateOnly ResolveAsOfPeriod(string? value)
    {
        var current = AssetValuationPeriod.Current();
        if (string.IsNullOrWhiteSpace(value))
        {
            return current;
        }

        var period = AssetDepreciationRunService.ParsePeriod(value);
        if (period > current)
        {
            throw AssetManagementException.Invalid(
                AssetValuationErrorCodes.Field,
                string.Format(Indonesian, AssetValuationMessages.AsOfPeriodFutureFormat, AssetValuationPeriod.Format(current)));
        }

        return period;
    }

    private static void DescribeBook(AssetBookListItemResponse item)
    {
        item.AcquisitionTypeName = AssetRegisterLabels.AcquisitionType(item.AcquisitionType);
        item.BookStatusName = AssetValuationLabels.BookStatus(item.BookStatus);
    }

    private static string PeriodValue(DateOnly period) => period.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    private static AssetMasterSortOptionResponse Sort(string value, string label) => new() { Value = value, Label = label };

    private static AssetMasterQueryParameterResponse Parameter(string name, string type, string description, string? example) =>
        new() { Name = name, Type = type, Description = description, Example = example };
}

using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;

public sealed partial class AssetValuationQueryService
{
    private const int MaxPageSize = 100;

    private readonly ApplicationDbContext _context;
    private readonly AssetEntityResolver _entityResolver;

    public AssetValuationQueryService(ApplicationDbContext context, AssetEntityResolver entityResolver)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _entityResolver = entityResolver ?? throw new ArgumentNullException(nameof(entityResolver));
    }

    public async Task<PagedResult<AssetValueEntryResponse>> GetEntriesAsync(Guid assetId, AssetValueEntryQuery request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var hasBook = await _context.AstAssetBooks
            .AsNoTracking()
            .AnyAsync(x => x.AssetId == assetId && !x.IsDelete && !x.Asset!.IsDelete && x.Asset.LegalEntityId == entity.LegalEntityId, cancellationToken);
        if (!hasBook)
        {
            throw AssetManagementException.NotFound(AssetValuationErrorCodes.NotFound, AssetValuationMessages.BookNotFound);
        }

        var query = _context.AstAssetValueEntries.AsNoTracking().Where(x => x.AssetId == assetId && !x.IsDelete);
        if (request.EntryType is { } entryType)
        {
            query = query.Where(x => x.EntryType == entryType);
        }

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 25 : Math.Min(request.PageSize, MaxPageSize);
        var total = await query.CountAsync(cancellationToken);
        var items = await ProjectEntries(query
                .OrderByDescending(x => x.EntryDate)
                .ThenByDescending(x => x.Period)
                .ThenBy(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize))
            .ToListAsync(cancellationToken);
        await DescribeEntriesAsync(_context, items, cancellationToken);

        return new PagedResult<AssetValueEntryResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize),
            Items = items
        };
    }

    internal static IQueryable<AssetValueEntryResponse> ProjectEntries(IQueryable<AstAssetValueEntry> query) =>
        query.Select(x => new AssetValueEntryResponse
        {
            Id = x.Id,
            AssetId = x.AssetId,
            EntryType = x.EntryType,
            Period = x.Period,
            EntryDate = x.EntryDate,
            CostDelta = x.CostDelta,
            AccumulatedDepreciationDelta = x.AccumulatedDepreciationDelta,
            AccumulatedImpairmentDelta = x.AccumulatedImpairmentDelta,
            CostCenterId = x.CostCenterId,
            CostCenterCode = x.CostCenter != null ? x.CostCenter.CostCenterCode : null,
            CostCenterName = x.CostCenter != null ? x.CostCenter.CostCenterName : null,
            SourceDocumentType = x.SourceDocumentType,
            SourceDocumentId = x.SourceDocumentId,
            SourceDocumentNumber = x.SourceDocumentNumber,
            Note = x.Note,
            ActorUserId = x.ActorUserId
        });

    internal static async Task DescribeEntriesAsync(ApplicationDbContext context, IReadOnlyCollection<AssetValueEntryResponse> entries, CancellationToken cancellationToken)
    {
        var actorIds = entries.Select(x => x.ActorUserId).Where(x => x != Guid.Empty).Distinct().ToList();
        var names = actorIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await context.Users.AsNoTracking().Where(x => actorIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, x => x.DisplayName, cancellationToken);
        foreach (var entry in entries)
        {
            entry.EntryTypeName = AssetValuationLabels.ValueEntryType(entry.EntryType);
            entry.PeriodLabel = AssetValuationPeriod.Format(entry.Period);
            entry.ActorName = names.GetValueOrDefault(entry.ActorUserId);
        }
    }
}

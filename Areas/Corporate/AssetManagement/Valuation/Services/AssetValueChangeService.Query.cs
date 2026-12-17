using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Enums;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Models;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;

public sealed partial class AssetValueChangeService
{
    private const int MaxPageSize = 100;

    public AssetMasterFilterMetadataResponse GetMetadata() => new()
    {
        DefaultFilter = new AssetMasterDefaultFilterResponse { SortBy = "requestedAt", SortDirection = "desc" },
        SortOptions = [new() { Value = "requestedAt", Label = "Tanggal Diajukan" }],
        FlagOptions =
        [
            AssetPlacementService.EnumOptions("status", "Status Pengajuan", Enum.GetValues<ValueChangeStatus>(), AssetValuationLabels.ValueChangeStatus),
            AssetPlacementService.EnumOptions("changeType", "Jenis Perubahan Nilai", Enum.GetValues<ValueChangeType>(), AssetValuationLabels.ValueChangeType)
        ],
        QueryParameters =
        [
            new() { Name = "search", Type = "string", Description = "Mencari pada nomor pengajuan, nomor inventaris, dan nama aset" },
            new() { Name = "status", Type = "integer", Description = "Lihat flagOptions status" },
            new() { Name = "changeType", Type = "integer", Description = "Lihat flagOptions changeType" },
            new() { Name = "assetId", Type = "guid", Description = "Pengajuan untuk satu aset" },
            new() { Name = "awaitingMyDecision", Type = "boolean", Description = "true = pengajuan Diajukan yang bukan milik saya (untuk pemegang hak Approve)", Example = "true" },
            new() { Name = "requestedByMe", Type = "boolean", Description = "true = hanya pengajuan saya", Example = "true" },
            new() { Name = "from", Type = "date", Description = "Tanggal diajukan paling awal (WIB), inklusif", Example = "2026-12-16" },
            new() { Name = "to", Type = "date", Description = "Tanggal diajukan paling akhir (WIB), inklusif", Example = "2026-12-16" },
            new() { Name = "sortDirection", Type = "string", Description = "asc atau desc", Example = "desc" },
            new() { Name = "pageNumber", Type = "integer", Description = "Halaman, mulai 1", Example = "1" },
            new() { Name = "pageSize", Type = "integer", Description = $"Jumlah baris per halaman, maksimal {MaxPageSize}", Example = "25" }
        ]
    };

    public async Task<ValueChangeSummaryResponse> GetSummaryAsync(Guid actorUserId, CancellationToken cancellationToken = default)
    {
        EnsureActor(actorUserId);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var query = Scoped(entity.LegalEntityId);
        var counts = await query
            .GroupBy(x => x.Status)
            .Select(x => new { Status = x.Key, Count = x.Count() })
            .ToListAsync(cancellationToken);
        var open = query.Where(x => x.Status == ValueChangeStatus.Diajukan);
        var permissions = await GetPermissionsAsync();
        var awaiting = permissions.CanApprove ? await open.CountAsync(x => x.RequestedBy != actorUserId, cancellationToken) : 0;
        var mine = await open.CountAsync(x => x.RequestedBy == actorUserId, cancellationToken);

        int CountOf(ValueChangeStatus status) => counts.FirstOrDefault(x => x.Status == status)?.Count ?? 0;
        return new ValueChangeSummaryResponse
        {
            Total = counts.Sum(x => x.Count),
            Submitted = CountOf(ValueChangeStatus.Diajukan),
            Approved = CountOf(ValueChangeStatus.Disetujui),
            Rejected = CountOf(ValueChangeStatus.Ditolak),
            Cancelled = CountOf(ValueChangeStatus.Dibatalkan),
            AwaitingMyDecision = awaiting,
            MyOpen = mine
        };
    }

    public async Task<PagedResult<ValueChangeResponse>> GetListAsync(ValueChangePagedQuery request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        EnsureActor(actorUserId);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var query = Scoped(entity.LegalEntityId);

        if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        if (request.ChangeType is { } changeType)
        {
            query = query.Where(x => x.ChangeType == changeType);
        }

        if (request.AssetId is { } assetId && assetId != Guid.Empty)
        {
            query = query.Where(x => x.AssetId == assetId);
        }

        if (request.AwaitingMyDecision == true)
        {
            query = query.Where(x => x.Status == ValueChangeStatus.Diajukan && x.RequestedBy != actorUserId);
        }

        if (request.RequestedByMe == true)
        {
            query = query.Where(x => x.RequestedBy == actorUserId);
        }

        if (request.From is { } from)
        {
            var fromUtc = AppDateTimeHelper.OperationalDateToUtc(from.ToDateTime(TimeOnly.MinValue));
            query = query.Where(x => x.RequestedAt >= fromUtc);
        }

        if (request.To is { } to)
        {
            var toUtcExclusive = AppDateTimeHelper.OperationalDateToUtc(to.AddDays(1).ToDateTime(TimeOnly.MinValue));
            query = query.Where(x => x.RequestedAt < toUtcExclusive);
        }

        var keyword = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim().ToUpper();
        if (keyword != null)
        {
            query = query.Where(x =>
                x.RequestNumber.ToUpper().Contains(keyword) ||
                (x.Asset!.InventoryNumber != null && x.Asset.InventoryNumber.ToUpper().Contains(keyword)) ||
                x.Asset.AssetName.ToUpper().Contains(keyword));
        }

        var ordered = string.Equals(request.SortDirection, "asc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderBy(x => x.RequestedAt)
            : query.OrderByDescending(x => x.RequestedAt);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 25 : Math.Min(request.PageSize, MaxPageSize);
        var total = await query.CountAsync(cancellationToken);
        var items = await Project(ordered.ThenBy(x => x.Id).Skip((pageNumber - 1) * pageSize).Take(pageSize)).ToListAsync(cancellationToken);
        await DescribeAsync(items, actorUserId, cancellationToken);

        return new PagedResult<ValueChangeResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize),
            Items = items
        };
    }

    public async Task<ValueChangeResponse> GetAsync(Guid id, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        EnsureActor(actorUserId);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var response = await Project(Scoped(entity.LegalEntityId).Where(x => x.Id == id)).FirstOrDefaultAsync(cancellationToken)
            ?? throw RequestNotFound();
        await DescribeAsync([response], actorUserId, cancellationToken);

        var book = await ProjectBooks(_context.AstAssetBooks.AsNoTracking().Where(x => x.AssetId == response.AssetId && !x.IsDelete))
            .FirstOrDefaultAsync(cancellationToken);
        if (book != null)
        {
            var effectivePeriod = await ResolveEffectivePeriodAsync(entity.LegalEntityId, cancellationToken);
            var policies = await LoadPoliciesAsync([response.AssetGroupId], effectivePeriod, cancellationToken);
            var state = StateOf(book, response.AssetGroupId, policies);
            response.Book = ToBookResponse(state, book.LastDepreciatedPeriod, ValueChangeCalculator.MonthlyDepreciation(state), 0m);

            if (response.Status == ValueChangeStatus.Diajukan)
            {
                response.EffectivePeriod = effectivePeriod;
                response.EffectivePeriodLabel = AssetValuationPeriod.Format(effectivePeriod);
                try
                {
                    var outcome = ValueChangeCalculator.Apply(state, new ValueChangeInput(
                        response.ChangeType, response.Amount, response.AdditionalLifeMonths, response.NewUsefulLifeMonths, response.NewResidualValue));
                    var after = state with
                    {
                        CapitalizedCost = outcome.CapitalizedCost,
                        AccumulatedImpairment = outcome.AccumulatedImpairment,
                        ResidualValue = outcome.ResidualValue,
                        UsefulLifeMonths = outcome.UsefulLifeMonths,
                        HasEstimateOverride = outcome.HasEstimateOverride
                    };
                    response.Projection = ToBookResponse(after, book.LastDepreciatedPeriod, outcome.MonthlyDepreciation, outcome.PriceCorrectionAdjustment);
                }
                catch (AssetManagementException exception)
                {
                    response.ProjectionErrorCode = exception.Code;
                    response.ProjectionError = exception.Message;
                }
            }
        }

        if (response.AppliedEntryId is { } entryId)
        {
            var entries = await AssetValuationQueryService.ProjectEntries(_context.AstAssetValueEntries.AsNoTracking().Where(x => x.Id == entryId))
                .ToListAsync(cancellationToken);
            await AssetValuationQueryService.DescribeEntriesAsync(_context, entries, cancellationToken);
            response.AppliedEntry = entries.FirstOrDefault();
            if (response.AppliedEntry != null)
            {
                response.EffectivePeriod = response.AppliedEntry.Period;
                response.EffectivePeriodLabel = response.AppliedEntry.PeriodLabel;
            }
        }

        return response;
    }

    public async Task<PagedResult<ValueChangeAssetResponse>> GetEligibleAssetsAsync(ValueChangeAssetQuery request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var query = _context.AstAssetBooks
            .AsNoTracking()
            .Where(x => !x.IsDelete && x.IsCapitalized && x.BookStatus == AssetBookStatus.Aktif &&
                        !x.Asset!.IsDelete && x.Asset.LegalEntityId == entity.LegalEntityId && x.Asset.RecordStatus == AssetRecordStatus.Terdaftar);

        if (request.AssetGroupId is { } groupId && groupId != Guid.Empty)
        {
            query = query.Where(x => x.Asset!.AssetGroupId == groupId);
        }

        var keyword = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim().ToUpper();
        if (keyword != null)
        {
            query = query.Where(x =>
                (x.Asset!.InventoryNumber != null && x.Asset.InventoryNumber.ToUpper().Contains(keyword)) ||
                x.Asset.AssetName.ToUpper().Contains(keyword));
        }

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 25 : Math.Min(request.PageSize, MaxPageSize);
        var total = await query.CountAsync(cancellationToken);
        var page = query.OrderBy(x => x.Asset!.InventoryNumber).ThenBy(x => x.AssetId).Skip((pageNumber - 1) * pageSize).Take(pageSize);
        var books = await ProjectBooks(page).ToListAsync(cancellationToken);
        var assets = await page
            .Select(x => new
            {
                x.AssetId,
                x.Asset!.InventoryNumber,
                x.Asset.AssetName,
                x.Asset.AssetGroupId,
                InventoryCode = x.Asset.AssetGroup != null ? x.Asset.AssetGroup.InventoryCode : null,
                GroupName = x.Asset.AssetGroup != null ? x.Asset.AssetGroup.GroupName : null,
                x.Asset.CurrentOrganizationUnitId,
                UnitName = x.Asset.CurrentOrganizationUnit != null ? x.Asset.CurrentOrganizationUnit.UnitName : null
            })
            .ToDictionaryAsync(x => x.AssetId, cancellationToken);

        var effectivePeriod = await ResolveEffectivePeriodAsync(entity.LegalEntityId, cancellationToken);
        var policies = await LoadPoliciesAsync(assets.Values.Select(x => x.AssetGroupId).Distinct().ToList(), effectivePeriod, cancellationToken);
        var assetIds = assets.Keys.ToList();
        var openRequests = await _context.AstValueChangeRequests
            .AsNoTracking()
            .Where(x => assetIds.Contains(x.AssetId) && x.Status == ValueChangeStatus.Diajukan && !x.IsDelete)
            .Select(x => new { x.AssetId, x.Id, x.RequestNumber })
            .ToListAsync(cancellationToken);

        var items = books.Select(book =>
        {
            var asset = assets[book.AssetId];
            var state = StateOf(book, asset.AssetGroupId, policies);
            var open = openRequests.FirstOrDefault(x => x.AssetId == book.AssetId);
            return new ValueChangeAssetResponse
            {
                AssetId = book.AssetId,
                InventoryNumber = asset.InventoryNumber,
                AssetName = asset.AssetName,
                AssetGroupId = asset.AssetGroupId,
                InventoryCode = asset.InventoryCode,
                GroupName = asset.GroupName,
                OrganizationUnitId = asset.CurrentOrganizationUnitId,
                OrganizationUnitName = asset.UnitName,
                Book = ToBookResponse(state, book.LastDepreciatedPeriod, ValueChangeCalculator.MonthlyDepreciation(state), 0m),
                OpenRequestId = open?.Id,
                OpenRequestNumber = open?.RequestNumber
            };
        }).ToList();

        return new PagedResult<ValueChangeAssetResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize),
            Items = items
        };
    }

    public async Task<AssetAttachmentContent> OpenEvidenceAsync(Guid id, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        EnsureActor(actorUserId);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var attachmentId = await Scoped(entity.LegalEntityId)
            .Where(x => x.Id == id)
            .Select(x => (Guid?)x.EvidenceAttachmentId)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw RequestNotFound();
        return await _attachmentService.OpenReadAsync(attachmentId, actorUserId, cancellationToken);
    }

    private IQueryable<AstValueChangeRequest> Scoped(Guid legalEntityId) =>
        _context.AstValueChangeRequests
            .AsNoTracking()
            .Where(x => !x.IsDelete && !x.Asset!.IsDelete && x.Asset.LegalEntityId == legalEntityId);

    private static IQueryable<ValueChangeResponse> Project(IQueryable<AstValueChangeRequest> query) =>
        query.Select(x => new ValueChangeResponse
        {
            Id = x.Id,
            RequestNumber = x.RequestNumber,
            AssetId = x.AssetId,
            InventoryNumber = x.Asset!.InventoryNumber,
            AssetName = x.Asset.AssetName,
            AssetGroupId = x.Asset.AssetGroupId,
            InventoryCode = x.Asset.AssetGroup != null ? x.Asset.AssetGroup.InventoryCode : null,
            GroupName = x.Asset.AssetGroup != null ? x.Asset.AssetGroup.GroupName : null,
            OrganizationUnitId = x.Asset.CurrentOrganizationUnitId,
            OrganizationUnitName = x.Asset.CurrentOrganizationUnit != null ? x.Asset.CurrentOrganizationUnit.UnitName : null,
            ChangeType = x.ChangeType,
            Amount = x.Amount,
            AdditionalLifeMonths = x.AdditionalLifeMonths,
            NewUsefulLifeMonths = x.NewUsefulLifeMonths,
            NewResidualValue = x.NewResidualValue,
            InvoiceNumber = x.InvoiceNumber,
            Reason = x.Reason,
            Evidence = x.EvidenceAttachment != null
                ? new ValueChangeAttachmentResponse
                {
                    Id = x.EvidenceAttachment.Id,
                    FileName = x.EvidenceAttachment.OriginalFileName,
                    ContentType = x.EvidenceAttachment.ContentType,
                    SizeBytes = x.EvidenceAttachment.SizeBytes
                }
                : null,
            Status = x.Status,
            Requested = x.RequestedBy != null ? new ValueChangeActorResponse { UserId = x.RequestedBy.Value, At = x.RequestedAt ?? x.CreateDateTime } : null,
            Decided = x.DecidedBy != null ? new ValueChangeActorResponse { UserId = x.DecidedBy.Value, At = x.DecidedAt ?? x.CreateDateTime } : null,
            DecisionReason = x.DecisionReason,
            AppliedEntryId = x.AppliedEntryId,
            RowVersion = x.RowVersion
        });

    private static IQueryable<BookRow> ProjectBooks(IQueryable<AstAssetBook> query) =>
        query.Select(x => new BookRow(
            x.AssetId,
            x.IsCapitalized,
            x.IsDepreciable,
            x.BookStatus,
            x.CapitalizedCost,
            x.AccumulatedDepreciation,
            x.AccumulatedImpairment,
            x.ResidualValue,
            x.UsefulLifeMonths,
            x.DepreciatedMonths,
            x.HasEstimateOverride,
            x.LastDepreciatedPeriod));

    private async Task<Dictionary<Guid, (int UsefulLifeMonths, decimal ResidualValuePercent)>> LoadPoliciesAsync(
        IReadOnlyCollection<Guid> groupIds,
        DateOnly period,
        CancellationToken cancellationToken)
    {
        if (groupIds.Count == 0)
        {
            return new Dictionary<Guid, (int UsefulLifeMonths, decimal ResidualValuePercent)>();
        }

        var rows = await _context.AstDepreciationPolicies
            .AsNoTracking()
            .Where(x => groupIds.Contains(x.AssetGroupId) && !x.IsDelete)
            .Select(x => new { x.AssetGroupId, x.EffectiveFromPeriod, x.UsefulLifeMonths, x.ResidualValuePercent })
            .ToListAsync(cancellationToken);

        return rows
            .GroupBy(x => x.AssetGroupId)
            .ToDictionary(
                x => x.Key,
                x =>
                {
                    var policy = x.Where(p => p.EffectiveFromPeriod <= period).MaxBy(p => p.EffectiveFromPeriod) ?? x.MinBy(p => p.EffectiveFromPeriod)!;
                    return (policy.UsefulLifeMonths, policy.ResidualValuePercent);
                });
    }

    private static ValueChangeBookState StateOf(
        BookRow book,
        Guid assetGroupId,
        IReadOnlyDictionary<Guid, (int UsefulLifeMonths, decimal ResidualValuePercent)> policies) =>
        policies.TryGetValue(assetGroupId, out var policy)
            ? ToState(book, policy.UsefulLifeMonths, policy.ResidualValuePercent)
            : ToState(book, null, null);

    private static ValueChangeBookResponse ToBookResponse(ValueChangeBookState state, DateOnly? lastDepreciatedPeriod, decimal monthly, decimal adjustment) => new()
    {
        IsDepreciable = state.IsDepreciable,
        CapitalizedCost = state.CapitalizedCost,
        AccumulatedDepreciation = state.AccumulatedDepreciation,
        AccumulatedImpairment = state.AccumulatedImpairment,
        NetBookValue = state.NetBookValue,
        ResidualValue = state.ResidualValue,
        MaximumImpairment = state.ImpairmentHeadroom,
        UsefulLifeMonths = state.UsefulLifeMonths,
        DepreciatedMonths = state.DepreciatedMonths,
        RemainingMonths = state.RemainingMonths,
        HasEstimateOverride = state.HasEstimateOverride,
        MonthlyDepreciation = monthly,
        PriceCorrectionAdjustment = adjustment,
        LastDepreciatedPeriod = lastDepreciatedPeriod,
        LastDepreciatedPeriodLabel = lastDepreciatedPeriod is { } period ? AssetValuationPeriod.Format(period) : null
    };

    private async Task DescribeAsync(IReadOnlyCollection<ValueChangeResponse> items, Guid actorUserId, CancellationToken cancellationToken)
    {
        var steps = items
            .SelectMany(x => new[] { x.Requested, x.Decided })
            .OfType<ValueChangeActorResponse>()
            .ToList();
        var userIds = steps.Select(x => x.UserId).Where(x => x != Guid.Empty).Distinct().ToList();
        if (userIds.Count > 0)
        {
            var profiles = await _context.Users
                .AsNoTracking()
                .Where(x => userIds.Contains(x.Id))
                .Select(x => new { x.Id, x.DisplayName, PositionName = x.PrimaryPosition != null ? x.PrimaryPosition.PositionName : null })
                .ToDictionaryAsync(x => x.Id, cancellationToken);
            foreach (var step in steps)
            {
                if (profiles.TryGetValue(step.UserId, out var profile))
                {
                    step.Name = profile.DisplayName;
                    step.PositionName = profile.PositionName;
                }
            }
        }

        var permissions = await GetPermissionsAsync();
        foreach (var item in items)
        {
            item.ChangeTypeName = AssetValuationLabels.ValueChangeType(item.ChangeType);
            item.StatusName = AssetValuationLabels.ValueChangeStatus(item.Status);
            item.AvailableActions = [];

            if (item.Status == ValueChangeStatus.Diajukan)
            {
                var isRequester = item.Requested?.UserId == actorUserId;
                if (permissions.CanApprove && !isRequester)
                {
                    item.AvailableActions.Add("approve");
                    item.AvailableActions.Add("reject");
                }

                if (permissions.CanCreate && isRequester)
                {
                    item.AvailableActions.Add("cancel");
                }
            }

            if (item.Evidence != null)
            {
                item.AvailableActions.Add("evidence");
            }
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;

public sealed class AssetAccountingOutboxService
{
    public const string PermissionResource = "AssetAccountingOutbox";
    public const string RetryAction = "Retry";
    private const string LogCategory = "Corporate.AssetManagement.Valuation";
    private const int MaxPageSize = 100;
    private const int DefaultPageSize = 25;

    private readonly ApplicationDbContext _context;
    private readonly AssetEntityResolver _entityResolver;
    private readonly AssetAccountingDispatchOptions _options;
    private readonly AccessPermissionService _accessPermissionService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly LoggerService _loggerService;
    private bool? _canRetry;

    public AssetAccountingOutboxService(
        ApplicationDbContext context,
        AssetEntityResolver entityResolver,
        IOptions<AssetAccountingDispatchOptions> options,
        AccessPermissionService accessPermissionService,
        IHttpContextAccessor httpContextAccessor,
        LoggerService loggerService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _entityResolver = entityResolver ?? throw new ArgumentNullException(nameof(entityResolver));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _accessPermissionService = accessPermissionService ?? throw new ArgumentNullException(nameof(accessPermissionService));
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        _loggerService = loggerService ?? throw new ArgumentNullException(nameof(loggerService));
    }

    public AssetMasterFilterMetadataResponse GetMetadata() => new()
    {
        DefaultFilter = new AssetMasterDefaultFilterResponse { SortBy = "createdAt", SortDirection = "desc" },
        SortOptions = [new() { Value = "createdAt", Label = "Tanggal Dicatat" }],
        FlagOptions =
        [
            AssetPlacementService.EnumOptions("status", "Status Kiriman", Enum.GetValues<AccountingOutboxStatus>(), AssetValuationLabels.OutboxStatus),
            new AssetMasterOptionSourceResponse
            {
                Name = "eventTypeCode",
                Label = "Jenis Kejadian",
                Options = AssetAccountingEventCodes.All
                    .Order(StringComparer.Ordinal)
                    .Select(code => new AssetMasterSortOptionResponse { Value = code, Label = AssetValuationLabels.AccountingEventType(code) })
                    .ToList()
            }
        ],
        QueryParameters =
        [
            new() { Name = "search", Type = "string", Description = "Mencari pada ID transaksi sumber, nomor pengajuan perubahan nilai, dan nomor inventaris aset hibah" },
            new() { Name = "status", Type = "integer", Description = "Lihat flagOptions status" },
            new() { Name = "eventTypeCode", Type = "string", Description = "Lihat flagOptions eventTypeCode", Example = AssetAccountingEventCodes.Depreciation },
            new() { Name = "sourceDocumentId", Type = "guid", Description = "Kiriman milik satu dokumen sumber, misalnya satu proses penyusutan" },
            new() { Name = "sortDirection", Type = "string", Description = "asc atau desc", Example = "desc" },
            new() { Name = "pageNumber", Type = "integer", Description = "Halaman, mulai 1", Example = "1" },
            new() { Name = "pageSize", Type = "integer", Description = $"Jumlah baris per halaman, maksimal {MaxPageSize}", Example = "25" }
        ]
    };

    public async Task<AccountingOutboxSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        await _entityResolver.ResolveAsync(cancellationToken);
        var counts = await Active()
            .GroupBy(x => new { x.EventTypeCode, x.Status })
            .Select(x => new { x.Key.EventTypeCode, x.Key.Status, Count = x.Count() })
            .ToListAsync(cancellationToken);

        int CountOf(string? code, AccountingOutboxStatus status) =>
            counts.Where(x => (code == null || x.EventTypeCode == code) && x.Status == status).Sum(x => x.Count);

        var codes = AssetAccountingEventCodes.All
            .Union(counts.Select(x => x.EventTypeCode), StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .Select(code => new AccountingOutboxCodeSummaryResponse
            {
                EventTypeCode = code,
                EventTypeLabel = AssetValuationLabels.AccountingEventType(code),
                IsListed = _options.IsCodeListed(code),
                IsDispatching = _options.IsDispatching(code),
                Pending = CountOf(code, AccountingOutboxStatus.Pending),
                Held = CountOf(code, AccountingOutboxStatus.Held),
                Acknowledged = CountOf(code, AccountingOutboxStatus.Acknowledged),
                Failed = CountOf(code, AccountingOutboxStatus.Failed)
            })
            .ToList();

        return new AccountingOutboxSummaryResponse
        {
            DispatchEnabled = _options.Enabled,
            MaxAttempts = _options.EffectiveMaxAttempts,
            Total = counts.Sum(x => x.Count),
            Pending = CountOf(null, AccountingOutboxStatus.Pending),
            Held = CountOf(null, AccountingOutboxStatus.Held),
            Acknowledged = CountOf(null, AccountingOutboxStatus.Acknowledged),
            Failed = CountOf(null, AccountingOutboxStatus.Failed),
            Codes = codes
        };
    }

    public async Task<PagedResult<AccountingOutboxItemResponse>> GetListAsync(AccountingOutboxPagedQuery request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        await _entityResolver.ResolveAsync(cancellationToken);
        var query = Active();

        if (request.Status is { } status)
        {
            query = query.Where(x => x.Status == status);
        }

        var eventTypeCode = request.EventTypeCode?.Trim();
        if (!string.IsNullOrWhiteSpace(eventTypeCode))
        {
            query = query.Where(x => x.EventTypeCode == eventTypeCode);
        }

        if (request.SourceDocumentId is { } sourceDocumentId && sourceDocumentId != Guid.Empty)
        {
            query = query.Where(x => x.SourceDocumentId == sourceDocumentId);
        }

        var keyword = string.IsNullOrWhiteSpace(request.Search) ? null : request.Search.Trim().ToUpper();
        if (keyword != null)
        {
            query = query.Where(x =>
                x.SourceTransactionId.ToUpper().Contains(keyword) ||
                (x.SourceDocumentType == AssetValueChangeService.DocumentType &&
                 _context.AstValueChangeRequests.Any(v => v.Id == x.SourceDocumentId && v.RequestNumber.ToUpper().Contains(keyword))) ||
                (x.SourceDocumentType == AssetBookService.AssetDocumentType &&
                 _context.AstAssets.Any(a => a.Id == x.SourceDocumentId && a.InventoryNumber != null && a.InventoryNumber.ToUpper().Contains(keyword))));
        }

        var ordered = string.Equals(request.SortDirection, "asc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderBy(x => x.CreateDateTime)
            : query.OrderByDescending(x => x.CreateDateTime);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? DefaultPageSize : Math.Min(request.PageSize, MaxPageSize);
        var total = await query.CountAsync(cancellationToken);
        var rows = await ordered
            .ThenBy(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<AccountingOutboxItemResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize),
            Items = await DescribeAsync(rows, cancellationToken)
        };
    }

    public async Task<AccountingOutboxItemResponse> RetryAsync(Guid id, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (actorUserId == Guid.Empty)
        {
            throw AssetManagementException.Forbidden(AssetRegisterErrorCodes.OutsideUnit, AssetRegisterMessages.OutsideUnit);
        }

        await _entityResolver.ResolveAsync(cancellationToken);

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        var row = await _context.AstAccountingOutboxes
            .FromSqlInterpolated($"SELECT * FROM public.\"AstAccountingOutbox\" WHERE \"Id\" = {id} AND \"IsDelete\" = false FOR UPDATE")
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AssetManagementException.NotFound(AssetValuationErrorCodes.NotFound, AssetValuationMessages.OutboxNotFound);

        if (row.Status != AccountingOutboxStatus.Failed)
        {
            throw AssetManagementException.Conflict(AssetValuationErrorCodes.RetryNotFailed, AssetValuationMessages.RetryNotFailed);
        }

        var previousAttempts = row.AttemptCount;
        row.Status = _options.IsDispatching(row.EventTypeCode) ? AccountingOutboxStatus.Pending : AccountingOutboxStatus.Held;
        row.AttemptCount = 0;
        row.UpdateBy = actorUserId;
        row.UpdateDateTime = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        await _loggerService.AuditAsync(
            LogCategory,
            "AssetAccountingOutbox.Retry",
            $"Kiriman {row.EventTypeCode} {row.Id} dicoba ulang oleh {actorUserId}: Gagal → {AssetValuationLabels.OutboxStatus(row.Status)}; percobaan direset dari {previousAttempts} ke 0.");

        return (await DescribeAsync([row], cancellationToken))[0];
    }

    private IQueryable<AstAccountingOutbox> Active() =>
        _context.AstAccountingOutboxes.AsNoTracking().Where(x => !x.IsDelete);

    private async Task<List<AccountingOutboxItemResponse>> DescribeAsync(IReadOnlyList<AstAccountingOutbox> rows, CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return [];
        }

        var costCenterIds = rows.Where(x => x.CostCenterId != null).Select(x => x.CostCenterId!.Value).Distinct().ToList();
        var costCenters = await _context.MstCostCenters.AsNoTracking()
            .Where(x => costCenterIds.Contains(x.Id))
            .Select(x => new { x.Id, x.CostCenterCode, x.CostCenterName })
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var documentIds = rows.Select(x => x.SourceDocumentId).Distinct().ToList();
        var runs = await _context.AstDepreciationRuns.AsNoTracking()
            .Where(x => documentIds.Contains(x.Id))
            .Select(x => new { x.Id, x.Period })
            .ToDictionaryAsync(x => x.Id, x => AssetValuationPeriod.Format(x.Period), cancellationToken);
        var changes = await _context.AstValueChangeRequests.AsNoTracking()
            .Where(x => documentIds.Contains(x.Id))
            .Select(x => new { x.Id, x.RequestNumber })
            .ToDictionaryAsync(x => x.Id, x => x.RequestNumber, cancellationToken);
        var assets = await _context.AstAssets.AsNoTracking()
            .Where(x => documentIds.Contains(x.Id))
            .Select(x => new { x.Id, x.InventoryNumber, x.AssetName })
            .ToDictionaryAsync(x => x.Id, x => x.InventoryNumber ?? x.AssetName, cancellationToken);

        var canRetry = await CanRetryAsync();
        var maxAttempts = _options.EffectiveMaxAttempts;

        return rows.Select(row =>
        {
            costCenters.TryGetValue(row.CostCenterId ?? Guid.Empty, out var costCenter);
            return new AccountingOutboxItemResponse
            {
                Id = row.Id,
                EventNumber = AssetAccountingPayload.EventNumber(row.Id),
                EventTypeCode = row.EventTypeCode,
                EventTypeLabel = AssetValuationLabels.AccountingEventType(row.EventTypeCode),
                IsCodeDispatching = _options.IsDispatching(row.EventTypeCode),
                SourceTransactionId = row.SourceTransactionId,
                SourceVersion = row.SourceVersion,
                AccountingDate = row.AccountingDate,
                DocumentDate = row.DocumentDate,
                Amount = row.Amount,
                CostCenterId = row.CostCenterId,
                CostCenterCode = costCenter?.CostCenterCode,
                CostCenterName = costCenter?.CostCenterName,
                Components = AssetAccountingPayload.ReadComponents(row.ComponentsJson),
                SubledgerBalance = AssetAccountingPayload.ReadSubledger(row.SubledgerJson),
                SourceDocumentType = row.SourceDocumentType,
                SourceDocumentTypeLabel = AssetValuationLabels.SourceDocumentType(row.SourceDocumentType),
                SourceDocumentId = row.SourceDocumentId,
                SourceDocumentNumber = row.SourceDocumentType switch
                {
                    AssetDepreciationRunService.RunDocumentType => runs.TryGetValue(row.SourceDocumentId, out var runPeriod) ? "Penyusutan " + runPeriod : null,
                    AssetSubledgerSnapshotService.DocumentType => runs.TryGetValue(row.SourceDocumentId, out var balancePeriod) ? "Saldo " + balancePeriod : null,
                    AssetValueChangeService.DocumentType => changes.GetValueOrDefault(row.SourceDocumentId),
                    AssetBookService.AssetDocumentType => assets.GetValueOrDefault(row.SourceDocumentId),
                    _ => null
                },
                Status = row.Status,
                StatusLabel = AssetValuationLabels.OutboxStatus(row.Status),
                AttemptCount = row.AttemptCount,
                MaxAttempts = maxAttempts,
                LastAttemptAt = row.LastAttemptAt,
                LastError = AssetAccountingPayload.Sanitize(row.LastError, _options.AccessToken),
                AccountingEventId = row.AccountingEventId,
                CreatedAt = row.CreateDateTime,
                CanRetry = canRetry && row.Status == AccountingOutboxStatus.Failed
            };
        }).ToList();
    }

    private async Task<bool> CanRetryAsync()
    {
        if (_canRetry is { } cached)
        {
            return cached;
        }

        var user = _httpContextAccessor.HttpContext?.User;
        _canRetry = user != null && await _accessPermissionService.HasAccessAsync(user, PermissionResource, RetryAction);
        return _canRetry.Value;
    }
}

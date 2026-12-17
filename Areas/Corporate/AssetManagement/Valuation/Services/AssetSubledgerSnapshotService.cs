using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Register.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;

public sealed record SubledgerQueuedAccount(string Code, string Version, AccountingOutboxStatus Status);

public sealed record SubledgerQueueResult(DateOnly Period, IReadOnlyList<SubledgerQueuedAccount> Accounts, IReadOnlyList<DepreciationIssueResponse> Warnings);

public sealed class AssetSubledgerSnapshotService
{
    public const string DocumentType = "AstSubledgerBalance";
    public const string PermissionResource = "AssetReconciliation";
    public const string SendAction = "Send";
    public const string RoleCost = "Cost";
    public const string RoleAccumulatedDepreciation = "AccumulatedDepreciation";
    public const string RoleAccumulatedImpairment = "AccumulatedImpairment";
    private const string LogCategory = "Corporate.AssetManagement.Valuation";
    private const string SourceTransactionPrefix = "SUB:";
    private const string NotQueuedLabel = "Belum Diantrekan";
    private const int MaxPeriodOptions = 120;

    private static readonly CultureInfo Indonesian = CultureInfo.GetCultureInfo("id-ID");

    private readonly ApplicationDbContext _context;
    private readonly AssetEntityResolver _entityResolver;
    private readonly AssetAccountingEventService _accountingEvents;
    private readonly AssetAccountingDispatchOptions _options;
    private readonly AccessPermissionService _accessPermissionService;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly LoggerService _loggerService;
    private bool? _canSend;
    private bool? _canRetry;

    public AssetSubledgerSnapshotService(
        ApplicationDbContext context,
        AssetEntityResolver entityResolver,
        AssetAccountingEventService accountingEvents,
        IOptions<AssetAccountingDispatchOptions> options,
        AccessPermissionService accessPermissionService,
        IHttpContextAccessor httpContextAccessor,
        LoggerService loggerService)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _entityResolver = entityResolver ?? throw new ArgumentNullException(nameof(entityResolver));
        _accountingEvents = accountingEvents ?? throw new ArgumentNullException(nameof(accountingEvents));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _accessPermissionService = accessPermissionService ?? throw new ArgumentNullException(nameof(accessPermissionService));
        _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        _loggerService = loggerService ?? throw new ArgumentNullException(nameof(loggerService));
    }

    public static string PeriodCode(DateOnly period) => period.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    public static string SourceTransactionId(Guid legalEntityId, DateOnly period, string accountCode) =>
        SourceTransactionPrefixFor(legalEntityId, period) + accountCode;

    public static string RoleLabel(string role) => role switch
    {
        RoleCost => "Harga Perolehan",
        RoleAccumulatedDepreciation => "Akumulasi Penyusutan",
        RoleAccumulatedImpairment => "Akumulasi Penurunan Nilai",
        _ => role
    };

    public async Task<SubledgerReconciliationMetadataResponse> GetMetadataAsync(CancellationToken cancellationToken = default)
    {
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var current = AssetValuationPeriod.Current();
        var processed = await ProcessedRuns(entity.LegalEntityId)
            .OrderByDescending(x => x.Period)
            .Take(MaxPeriodOptions)
            .Select(x => x.Period)
            .ToListAsync(cancellationToken);

        return new SubledgerReconciliationMetadataResponse
        {
            CurrentPeriod = PeriodCode(current),
            CurrentPeriodLabel = AssetValuationPeriod.Format(current),
            LastProcessedPeriod = processed.Count > 0 ? PeriodCode(processed[0]) : null,
            LastProcessedPeriodLabel = processed.Count > 0 ? AssetValuationPeriod.Format(processed[0]) : null,
            Periods = processed
                .Select(x => new AssetBookPeriodOptionResponse { Value = PeriodCode(x), Label = AssetValuationPeriod.Format(x), IsProcessed = true })
                .ToList(),
            DispatchEnabled = _options.Enabled,
            IsCodeDispatching = _options.IsDispatching(AssetAccountingEventCodes.SubledgerBalance),
            CanResend = await CanSendAsync(),
            CanRetry = await CanRetryAsync(),
            QueryParameters =
            [
                new() { Name = "period", Type = "string", Description = "Periode YYYY-MM. Kosong = periode terakhir yang sudah diproses", Example = "2026-11" }
            ]
        };
    }

    public async Task<SubledgerReconciliationResponse> GetAsync(SubledgerReconciliationQuery request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);
        var period = string.IsNullOrWhiteSpace(request.Period)
            ? await ProcessedRuns(entity.LegalEntityId).MaxAsync(x => (DateOnly?)x.Period, cancellationToken) ?? AssetValuationPeriod.Current()
            : ResolvePeriod(request.Period);
        return await BuildAsync(entity.LegalEntityId, period, cancellationToken);
    }

    public async Task<SubledgerReconciliationResponse> ResendAsync(SubledgerResendRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (actorUserId == Guid.Empty)
        {
            throw AssetManagementException.Forbidden(AssetRegisterErrorCodes.OutsideUnit, AssetRegisterMessages.OutsideUnit);
        }

        if (string.IsNullOrWhiteSpace(request.Period))
        {
            throw AssetManagementException.Invalid(AssetValuationErrorCodes.Field, AssetValuationMessages.RunPeriodFormat);
        }

        var period = ResolvePeriod(request.Period);
        var entity = await _entityResolver.ResolveAsync(cancellationToken);

        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        var run = await _context.AstDepreciationRuns
            .FromSqlInterpolated($"SELECT * FROM public.\"AstDepreciationRun\" WHERE \"LegalEntityId\" = {entity.LegalEntityId} AND \"Period\" = {period} AND \"IsDelete\" = false FOR UPDATE")
            .AsNoTracking()
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AssetManagementException.Conflict(
                AssetValuationErrorCodes.ResendNotProcessed,
                string.Format(Indonesian, AssetValuationMessages.ResendNotProcessedFormat, AssetValuationPeriod.Format(period)));

        var result = await QueueAsync(entity.LegalEntityId, run.Id, period, actorUserId, cancellationToken);
        if (result.Accounts.Count == 0)
        {
            throw AssetManagementException.Conflict(AssetValuationErrorCodes.RunGroupWithoutAccount, AssetValuationMessages.NoSubledgerAccount);
        }

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw AssetManagementException.Conflict(AssetValuationErrorCodes.Concurrent, AssetValuationMessages.Concurrent, exception);
        }

        await AuditQueuedAsync("AssetReconciliation.Resend", result, actorUserId);
        return await BuildAsync(entity.LegalEntityId, period, cancellationToken);
    }

    public Task<SubledgerQueueResult> QueueForRunAsync(Guid legalEntityId, Guid runId, DateOnly period, Guid actorUserId, CancellationToken cancellationToken = default) =>
        QueueAsync(legalEntityId, runId, period, actorUserId, cancellationToken);

    public Task AuditQueuedAsync(string action, SubledgerQueueResult result, Guid actorUserId)
    {
        ArgumentNullException.ThrowIfNull(result);
        var accounts = result.Accounts.Count == 0
            ? "tidak ada akun kontrol"
            : string.Join(", ", result.Accounts.Select(x => $"{x.Code} versi {x.Version} {AssetValuationLabels.OutboxStatus(x.Status)}"));
        var warnings = result.Warnings.Count == 0
            ? string.Empty
            : " Peringatan: " + string.Join(" ", result.Warnings.Select(x => x.Message));
        return _loggerService.AuditAsync(
            LogCategory,
            action,
            $"Saldo subledger {AssetValuationPeriod.Format(result.Period)} diantrekan ke Akuntansi oleh {actorUserId}: {result.Accounts.Count} akun kontrol ({accounts}).{warnings}");
    }

    private async Task<SubledgerQueueResult> QueueAsync(Guid legalEntityId, Guid runId, DateOnly period, Guid actorUserId, CancellationToken cancellationToken)
    {
        var snapshot = await ComputeAsync(legalEntityId, period, cancellationToken);
        var sourceIds = snapshot.Accounts.Select(x => SourceTransactionId(legalEntityId, period, x.Code)).ToList();
        var existing = await _context.AstAccountingOutboxes
            .AsNoTracking()
            .Where(x => x.EventTypeCode == AssetAccountingEventCodes.SubledgerBalance && sourceIds.Contains(x.SourceTransactionId))
            .Select(x => new { x.SourceTransactionId, x.SourceVersion })
            .ToListAsync(cancellationToken);

        var accountingDate = AssetValuationPeriod.Next(period).AddDays(-1);
        var periodCode = PeriodCode(period);
        var queued = new List<SubledgerQueuedAccount>(snapshot.Accounts.Count);
        foreach (var account in snapshot.Accounts)
        {
            var sourceId = SourceTransactionId(legalEntityId, period, account.Code);
            var version = existing
                .Where(x => x.SourceTransactionId == sourceId)
                .Select(x => ParseVersion(x.SourceVersion))
                .DefaultIfEmpty(0)
                .Max() + 1;
            var row = await _accountingEvents.QueueAsync(new AssetAccountingEventRequest(
                AssetAccountingEventCodes.SubledgerBalance,
                sourceId,
                version.ToString(CultureInfo.InvariantCulture),
                accountingDate,
                accountingDate,
                account.Balance,
                null,
                null,
                JsonSerializer.Serialize(new AccountingOutboxSubledgerResponse { AccountingPeriodCode = periodCode, ControlAccountCode = account.Code }),
                DocumentType,
                runId,
                actorUserId), cancellationToken);
            queued.Add(new SubledgerQueuedAccount(account.Code, row.SourceVersion, row.Status));
        }

        return new SubledgerQueueResult(period, queued, snapshot.Warnings);
    }

    private async Task<SubledgerReconciliationResponse> BuildAsync(Guid legalEntityId, DateOnly period, CancellationToken cancellationToken)
    {
        var run = await ProcessedRuns(legalEntityId)
            .Where(x => x.Period == period)
            .Select(x => new { x.Id, x.ProcessedAt })
            .FirstOrDefaultAsync(cancellationToken);
        var snapshot = await ComputeAsync(legalEntityId, period, cancellationToken);
        var prefix = SourceTransactionPrefixFor(legalEntityId, period);
        var rows = await _context.AstAccountingOutboxes
            .AsNoTracking()
            .Where(x => !x.IsDelete && x.EventTypeCode == AssetAccountingEventCodes.SubledgerBalance && x.SourceTransactionId.StartsWith(prefix))
            .ToListAsync(cancellationToken);

        string CodeOf(AstAccountingOutbox row) =>
            AssetAccountingPayload.ReadSubledger(row.SubledgerJson)?.ControlAccountCode is { Length: > 0 } code
                ? code
                : row.SourceTransactionId[prefix.Length..];

        var sentByCode = rows
            .GroupBy(CodeOf, StringComparer.Ordinal)
            .ToDictionary(
                x => x.Key,
                x => x.OrderByDescending(r => ParseVersion(r.SourceVersion)).ThenByDescending(r => r.CreateDateTime).ToList(),
                StringComparer.Ordinal);

        var orphanCodes = sentByCode.Keys.Where(code => snapshot.Accounts.All(x => x.Code != code)).ToList();
        var accountInfo = orphanCodes.Count == 0
            ? snapshot.KnownAccounts
            : await LoadAccountsAsync(legalEntityId, snapshot.Accounts.Select(x => x.Code).Concat(orphanCodes).ToList(), cancellationToken);

        var canRetry = await CanRetryAsync();
        var maxAttempts = _options.EffectiveMaxAttempts;
        var items = snapshot.Accounts
            .Select(x => (x.Code, Configured: true, x.Balance, x.Groups))
            .Concat(orphanCodes.Select(code => (Code: code, Configured: false, Balance: 0m, Groups: new List<SubledgerBalanceGroupResponse>())))
            .OrderBy(x => x.Code, StringComparer.Ordinal)
            .Select(x =>
            {
                accountInfo.TryGetValue(x.Code, out var account);
                var versions = sentByCode.GetValueOrDefault(x.Code) ?? [];
                var latest = versions.FirstOrDefault();
                return new SubledgerBalanceResponse
                {
                    ControlAccountCode = x.Code,
                    ControlAccountName = account?.Name,
                    IsKnownAccount = account is { IsActive: true, IsPostable: true },
                    IsControlAccount = account?.IsControlAccount ?? false,
                    IsConfigured = x.Configured,
                    Balance = x.Balance,
                    Groups = x.Groups,
                    SourceTransactionId = SourceTransactionId(legalEntityId, period, x.Code),
                    VersionCount = versions.Count,
                    OutboxId = latest?.Id,
                    EventNumber = latest == null ? null : AssetAccountingPayload.EventNumber(latest.Id),
                    SourceVersion = latest?.SourceVersion,
                    SentAmount = latest?.Amount,
                    Status = latest?.Status,
                    StatusLabel = latest == null ? NotQueuedLabel : AssetValuationLabels.OutboxStatus(latest.Status),
                    AttemptCount = latest?.AttemptCount ?? 0,
                    MaxAttempts = maxAttempts,
                    LastAttemptAt = latest?.LastAttemptAt,
                    LastError = AssetAccountingPayload.Sanitize(latest?.LastError, _options.AccessToken),
                    AccountingEventId = latest?.AccountingEventId,
                    QueuedAt = latest?.CreateDateTime,
                    HasChanged = latest != null && latest.Amount != x.Balance,
                    CanRetry = canRetry && latest?.Status == AccountingOutboxStatus.Failed
                };
            })
            .ToList();

        var warnings = snapshot.Warnings.ToList();
        foreach (var code in orphanCodes)
        {
            warnings.Add(new DepreciationIssueResponse
            {
                Code = AssetValuationErrorCodes.RunGroupWithoutAccount,
                Message = string.Format(Indonesian, AssetValuationMessages.AccountNoLongerUsedFormat, code)
            });
        }

        var isProcessed = run != null;
        return new SubledgerReconciliationResponse
        {
            Period = period,
            PeriodCode = PeriodCode(period),
            PeriodLabel = AssetValuationPeriod.Format(period),
            AccountingDate = AssetValuationPeriod.Next(period).AddDays(-1),
            IsProcessed = isProcessed,
            RunId = run?.Id,
            ProcessedAt = run?.ProcessedAt,
            DispatchEnabled = _options.Enabled,
            IsCodeDispatching = _options.IsDispatching(AssetAccountingEventCodes.SubledgerBalance),
            CanResend = isProcessed && snapshot.Accounts.Count > 0 && await CanSendAsync(),
            Totals = new SubledgerReconciliationTotalsResponse
            {
                AssetCount = snapshot.AssetCount,
                CapitalizedCost = snapshot.CapitalizedCost,
                AccumulatedDepreciation = snapshot.AccumulatedDepreciation,
                AccumulatedImpairment = snapshot.AccumulatedImpairment,
                NetBookValue = snapshot.CapitalizedCost - snapshot.AccumulatedDepreciation - snapshot.AccumulatedImpairment,
                AccountCount = items.Count,
                NotQueued = items.Count(x => x.Status == null),
                Held = items.Count(x => x.Status == AccountingOutboxStatus.Held),
                Pending = items.Count(x => x.Status == AccountingOutboxStatus.Pending),
                Acknowledged = items.Count(x => x.Status == AccountingOutboxStatus.Acknowledged),
                Failed = items.Count(x => x.Status == AccountingOutboxStatus.Failed),
                Changed = items.Count(x => x.HasChanged)
            },
            Items = items,
            Warnings = warnings
        };
    }

    private async Task<SubledgerSnapshot> ComputeAsync(Guid legalEntityId, DateOnly period, CancellationToken cancellationToken)
    {
        var cutoff = AssetDepreciationRunService.PeriodEndUtc(period);
        var books = _context.AstAssetBooks
            .AsNoTracking()
            .Where(x => !x.IsDelete && x.IsCapitalized && !x.Asset!.IsDelete && x.Asset.LegalEntityId == legalEntityId &&
                        (x.BookStatus == AssetBookStatus.Aktif || (x.StoppedAt != null && x.StoppedAt >= cutoff)));
        var totals = await _context.AstAssetValueEntries
            .AsNoTracking()
            .Where(x => !x.IsDelete && x.Period <= period)
            .Join(books, entry => entry.AssetId, book => book.AssetId, (entry, book) => new
            {
                book.AssetId,
                book.Asset!.AssetGroupId,
                entry.CostDelta,
                entry.AccumulatedDepreciationDelta,
                entry.AccumulatedImpairmentDelta
            })
            .GroupBy(x => x.AssetGroupId)
            .Select(x => new
            {
                AssetGroupId = x.Key,
                AssetCount = x.Select(e => e.AssetId).Distinct().Count(),
                Cost = x.Sum(e => e.CostDelta),
                Depreciation = x.Sum(e => e.AccumulatedDepreciationDelta),
                Impairment = x.Sum(e => e.AccumulatedImpairmentDelta)
            })
            .ToListAsync(cancellationToken);

        var setups = await _context.AstSubledgerAccountSetups
            .AsNoTracking()
            .Where(x => !x.IsDelete && !x.AssetGroup!.IsDelete)
            .Select(x => new
            {
                x.AssetGroupId,
                x.CostControlAccountCode,
                x.AccumulatedDepreciationControlAccountCode,
                x.AccumulatedImpairmentControlAccountCode
            })
            .ToListAsync(cancellationToken);

        var groupIds = totals.Select(x => x.AssetGroupId).Concat(setups.Select(x => x.AssetGroupId)).Distinct().ToList();
        var groups = await _context.MstAssetGroups
            .AsNoTracking()
            .Where(x => groupIds.Contains(x.Id))
            .Select(x => new { x.Id, x.InventoryCode, x.GroupName })
            .ToDictionaryAsync(x => x.Id, cancellationToken);

        var accounts = new Dictionary<string, AccountBuilder>(StringComparer.Ordinal);
        var warnings = new List<DepreciationIssueResponse>();

        void Add(string? code, string role, Guid groupId, int assetCount, decimal amount)
        {
            var key = code?.Trim();
            if (string.IsNullOrEmpty(key))
            {
                return;
            }

            if (!accounts.TryGetValue(key, out var builder))
            {
                builder = new AccountBuilder(key);
                accounts[key] = builder;
            }

            var group = groups.GetValueOrDefault(groupId);
            builder.Groups.Add(new SubledgerBalanceGroupResponse
            {
                AssetGroupId = groupId,
                InventoryCode = group?.InventoryCode ?? string.Empty,
                GroupName = group?.GroupName ?? string.Empty,
                Role = role,
                RoleLabel = RoleLabel(role),
                AssetCount = assetCount,
                Amount = AssetValuationMoney.Round(amount)
            });
        }

        foreach (var setup in setups.OrderBy(x => groups.GetValueOrDefault(x.AssetGroupId)?.InventoryCode, StringComparer.Ordinal))
        {
            var total = totals.FirstOrDefault(x => x.AssetGroupId == setup.AssetGroupId);
            var assetCount = total?.AssetCount ?? 0;
            Add(setup.CostControlAccountCode, RoleCost, setup.AssetGroupId, assetCount, total?.Cost ?? 0m);
            Add(setup.AccumulatedDepreciationControlAccountCode, RoleAccumulatedDepreciation, setup.AssetGroupId, assetCount, total?.Depreciation ?? 0m);
            if (!string.IsNullOrWhiteSpace(setup.AccumulatedImpairmentControlAccountCode))
            {
                Add(setup.AccumulatedImpairmentControlAccountCode, RoleAccumulatedImpairment, setup.AssetGroupId, assetCount, total?.Impairment ?? 0m);
            }
            else if (total != null && total.Impairment != 0m)
            {
                warnings.Add(new DepreciationIssueResponse
                {
                    Code = AssetValuationErrorCodes.RunGroupWithoutAccount,
                    Message = string.Format(Indonesian, AssetValuationMessages.ImpairmentWithoutAccountFormat, groups.GetValueOrDefault(setup.AssetGroupId)?.InventoryCode ?? "-"),
                    AssetCount = total.AssetCount,
                    AssetGroupId = setup.AssetGroupId
                });
            }
        }

        foreach (var total in totals
                     .Where(x => setups.All(s => s.AssetGroupId != x.AssetGroupId))
                     .OrderBy(x => groups.GetValueOrDefault(x.AssetGroupId)?.InventoryCode, StringComparer.Ordinal))
        {
            warnings.Add(new DepreciationIssueResponse
            {
                Code = AssetValuationErrorCodes.RunGroupWithoutAccount,
                Message = string.Format(Indonesian, AssetValuationMessages.GroupWithoutAccountFormat, groups.GetValueOrDefault(total.AssetGroupId)?.InventoryCode ?? "-"),
                AssetCount = total.AssetCount,
                AssetGroupId = total.AssetGroupId
            });
        }

        var accountInfo = await LoadAccountsAsync(legalEntityId, accounts.Keys.ToList(), cancellationToken);
        foreach (var code in accounts.Keys.Order(StringComparer.Ordinal))
        {
            if (!accountInfo.TryGetValue(code, out var account) || !account.IsActive || !account.IsPostable)
            {
                warnings.Add(new DepreciationIssueResponse { Code = AssetValuationErrorCodes.AccountCode, Message = string.Format(Indonesian, AssetValuationMessages.AccountUnknownFormat, code) });
            }
            else if (!account.IsControlAccount)
            {
                warnings.Add(new DepreciationIssueResponse { Code = AssetValuationErrorCodes.AccountCode, Message = string.Format(Indonesian, AssetValuationMessages.AccountNotControlFormat, code) });
            }
        }

        return new SubledgerSnapshot(
            accounts.Values
                .OrderBy(x => x.Code, StringComparer.Ordinal)
                .Select(x => new SubledgerAccount(x.Code, AssetValuationMoney.Round(x.Groups.Sum(g => g.Amount)), x.Groups))
                .ToList(),
            warnings,
            accountInfo,
            totals.Sum(x => x.AssetCount),
            AssetValuationMoney.Round(totals.Sum(x => x.Cost)),
            AssetValuationMoney.Round(totals.Sum(x => x.Depreciation)),
            AssetValuationMoney.Round(totals.Sum(x => x.Impairment)));
    }

    private async Task<IReadOnlyDictionary<string, AccountInfo>> LoadAccountsAsync(Guid legalEntityId, IReadOnlyCollection<string> codes, CancellationToken cancellationToken)
    {
        if (codes.Count == 0)
        {
            return new Dictionary<string, AccountInfo>(StringComparer.Ordinal);
        }

        var rows = await _context.AccChartOfAccounts
            .AsNoTracking()
            .Where(x => x.LegalEntityId == legalEntityId && !x.IsDelete && codes.Contains(x.AccountCode))
            .Select(x => new AccountInfo(x.AccountCode, x.AccountName, x.IsActive, x.IsPostable, x.IsControlAccount))
            .ToListAsync(cancellationToken);
        return rows
            .GroupBy(x => x.Code, StringComparer.Ordinal)
            .ToDictionary(x => x.Key, x => x.OrderByDescending(a => a.IsActive).First(), StringComparer.Ordinal);
    }

    private IQueryable<AstDepreciationRun> ProcessedRuns(Guid legalEntityId) =>
        _context.AstDepreciationRuns.AsNoTracking().Where(x => x.LegalEntityId == legalEntityId && !x.IsDelete);

    private static DateOnly ResolvePeriod(string value)
    {
        var period = AssetDepreciationRunService.ParsePeriod(value);
        var current = AssetValuationPeriod.Current();
        if (period > current)
        {
            throw AssetManagementException.Invalid(
                AssetValuationErrorCodes.Field,
                string.Format(Indonesian, AssetValuationMessages.AsOfPeriodFutureFormat, AssetValuationPeriod.Format(current)));
        }

        return period;
    }

    private static string SourceTransactionPrefixFor(Guid legalEntityId, DateOnly period) =>
        SourceTransactionPrefix + legalEntityId.ToString("N", CultureInfo.InvariantCulture) + ":" + period.ToString("yyyyMM", CultureInfo.InvariantCulture) + ":";

    private static int ParseVersion(string? value) =>
        int.TryParse(value?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var version) && version > 0 ? version : 0;

    private async Task<bool> CanSendAsync()
    {
        if (_canSend is { } cached)
        {
            return cached;
        }

        var user = _httpContextAccessor.HttpContext?.User;
        _canSend = user != null && await _accessPermissionService.HasAccessAsync(user, PermissionResource, SendAction);
        return _canSend.Value;
    }

    private async Task<bool> CanRetryAsync()
    {
        if (_canRetry is { } cached)
        {
            return cached;
        }

        var user = _httpContextAccessor.HttpContext?.User;
        _canRetry = user != null && await _accessPermissionService.HasAccessAsync(user, AssetAccountingOutboxService.PermissionResource, AssetAccountingOutboxService.RetryAction);
        return _canRetry.Value;
    }

    private sealed class AccountBuilder(string code)
    {
        public string Code { get; } = code;
        public List<SubledgerBalanceGroupResponse> Groups { get; } = [];
    }

    private sealed record AccountInfo(string Code, string Name, bool IsActive, bool IsPostable, bool IsControlAccount);

    private sealed record SubledgerAccount(string Code, decimal Balance, List<SubledgerBalanceGroupResponse> Groups);

    private sealed record SubledgerSnapshot(
        IReadOnlyList<SubledgerAccount> Accounts,
        IReadOnlyList<DepreciationIssueResponse> Warnings,
        IReadOnlyDictionary<string, AccountInfo> KnownAccounts,
        int AssetCount,
        decimal CapitalizedCost,
        decimal AccumulatedDepreciation,
        decimal AccumulatedImpairment);
}

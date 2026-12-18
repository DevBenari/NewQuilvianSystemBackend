using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.AssetManagement.Valuation.Services;

public static partial class AssetAccountingPayload
{
    public const string SourceModule = "AssetManagement";
    public const string CurrencyCode = "IDR";
    public const string AccountingEventsPath = "api/v1/corporate/accounting/accounting-events";
    public const int MaxErrorLength = 1000;
    private const string EventNumberPrefix = "AST-EVT-";
    private const string Mask = "***";

    private static readonly JsonSerializerOptions ReadOptions = new() { PropertyNameCaseInsensitive = true };

    public static string EventNumber(Guid outboxId) => EventNumberPrefix + outboxId.ToString("N").ToUpperInvariant();

    public static List<AccountingOutboxComponentResponse> ReadComponents(string? componentsJson)
    {
        if (string.IsNullOrWhiteSpace(componentsJson))
        {
            return [];
        }

        try
        {
            return (JsonSerializer.Deserialize<List<AccountingOutboxComponentResponse>>(componentsJson, ReadOptions) ?? [])
                .Where(x => !string.IsNullOrWhiteSpace(x.ComponentCode))
                .ToList();
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public static AccountingOutboxSubledgerResponse? ReadSubledger(string? subledgerJson)
    {
        if (string.IsNullOrWhiteSpace(subledgerJson))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<AccountingOutboxSubledgerResponse>(subledgerJson, ReadOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static string Build(AstAccountingOutbox row, Guid legalEntityId)
    {
        ArgumentNullException.ThrowIfNull(row);

        var payload = new Dictionary<string, object?>
        {
            ["EventNumber"] = EventNumber(row.Id),
            ["EventTypeCode"] = row.EventTypeCode,
            ["SourceModule"] = SourceModule,
            ["SourceTransactionId"] = row.SourceTransactionId,
            ["SourceVersion"] = row.SourceVersion,
            ["EventOccurredAt"] = new DateTimeOffset(DateTime.SpecifyKind(row.CreateDateTime, DateTimeKind.Utc)),
            ["AccountingDate"] = row.AccountingDate.ToDateTime(TimeOnly.MinValue),
            ["Amount"] = row.Amount,
            ["CurrencyCode"] = CurrencyCode,
            ["LegalEntityId"] = legalEntityId,
            ["CorrelationId"] = row.Id,
            ["CausationId"] = row.SourceDocumentId == Guid.Empty ? row.Id : row.SourceDocumentId,
            ["CostCenterId"] = row.CostCenterId,
            ["DocumentDate"] = row.DocumentDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["SourceDocumentType"] = row.SourceDocumentType,
            ["SourceDocumentId"] = row.SourceDocumentId
        };

        var components = ReadComponents(row.ComponentsJson);
        if (components.Count > 0)
        {
            payload["Components"] = components.Select(x => new { x.ComponentCode, x.Amount }).ToList();
        }

        var subledger = ReadSubledger(row.SubledgerJson);
        if (subledger != null)
        {
            payload["SubledgerBalance"] = new { subledger.AccountingPeriodCode, subledger.ControlAccountCode };
        }

        return JsonSerializer.Serialize(payload);
    }

    public static Guid? ReadAccountingEventId(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            if (TryGetProperty(root, "data", out var data) && data.ValueKind == JsonValueKind.Object &&
                TryReadGuid(data, "accountingEventId") is { } nested)
            {
                return nested;
            }

            return TryReadGuid(root, "accountingEventId");
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static string? ReadMessage(string? body)
    {
        if (string.IsNullOrWhiteSpace(body))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(body);
            return document.RootElement.ValueKind == JsonValueKind.Object &&
                   TryGetProperty(document.RootElement, "message", out var message) &&
                   message.ValueKind == JsonValueKind.String
                ? message.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static string? Sanitize(string? text, string? accessToken)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return null;
        }

        var cleaned = text.Trim();
        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            cleaned = cleaned.Replace(accessToken.Trim(), Mask, StringComparison.Ordinal);
        }

        cleaned = BearerPattern().Replace(cleaned, "Bearer " + Mask);
        cleaned = JwtPattern().Replace(cleaned, Mask);
        cleaned = WhitespacePattern().Replace(cleaned, " ");
        return cleaned.Length > MaxErrorLength ? cleaned[..MaxErrorLength] : cleaned;
    }

    private static bool TryGetProperty(JsonElement element, string name, out JsonElement value)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }

        value = default;
        return false;
    }

    private static Guid? TryReadGuid(JsonElement element, string name) =>
        TryGetProperty(element, name, out var value) && value.ValueKind == JsonValueKind.String &&
        Guid.TryParse(value.GetString(), out var parsed) && parsed != Guid.Empty
            ? parsed
            : null;

    [GeneratedRegex(@"Bearer\s+[A-Za-z0-9\-\._~\+/]+=*", RegexOptions.IgnoreCase)]
    private static partial Regex BearerPattern();

    [GeneratedRegex(@"eyJ[A-Za-z0-9_\-]+\.[A-Za-z0-9_\-]+\.[A-Za-z0-9_\-]*")]
    private static partial Regex JwtPattern();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespacePattern();
}

public sealed class AssetAccountingDispatchWorker : BackgroundService
{
    private const int MinimumPollIntervalSeconds = 10;
    private const int MinimumHttpTimeoutSeconds = 5;
    private const string LogCategory = "Corporate.AssetManagement.Valuation";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly AssetAccountingDispatchOptions _options;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AssetAccountingDispatchWorker> _logger;

    public AssetAccountingDispatchWorker(
        IServiceScopeFactory scopeFactory,
        IOptions<AssetAccountingDispatchOptions> options,
        IConfiguration configuration,
        ILogger<AssetAccountingDispatchWorker> logger)
    {
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("Pengirim kejadian Aset ke Akuntansi dinonaktifkan melalui konfigurasi {Section}:Enabled. Nol baris dikirim.", AssetAccountingDispatchOptions.SectionName);
            return;
        }

        var role = (_configuration["Runtime:Role"] ?? "All").Trim();
        if (!role.Equals("All", StringComparison.OrdinalIgnoreCase) && !role.Equals("Worker", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("Pengirim kejadian Aset ke Akuntansi tidak dijalankan pada Runtime:Role {Role}.", role);
            return;
        }

        if (!TryResolveEndpoint(out var endpoint))
        {
            _logger.LogError("Pengirim kejadian Aset ke Akuntansi berhenti: {Section}:BaseUrl belum diatur atau bukan alamat http/https.", AssetAccountingDispatchOptions.SectionName);
            return;
        }

        var codes = _options.ListedEventCodes();
        if (codes.Length == 0)
        {
            _logger.LogInformation("Pengirim kejadian Aset ke Akuntansi aktif tetapi {Section}:EnabledEventCodes kosong. Seluruh kejadian tetap Ditahan.", AssetAccountingDispatchOptions.SectionName);
            return;
        }

        var interval = Math.Max(MinimumPollIntervalSeconds, _options.PollIntervalSeconds);
        _logger.LogInformation(
            "Pengirim kejadian Aset ke Akuntansi aktif. Jeda={Interval}s, Batch={Batch}, MaxAttempts={MaxAttempts}, Kode={Codes}.",
            interval,
            _options.EffectiveBatchSize,
            _options.EffectiveMaxAttempts,
            string.Join(", ", codes));

        using var httpClient = CreateHttpClient(endpoint);
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(interval));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunCycleAsync(httpClient, codes, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                _logger.LogError("Siklus pengirim kejadian Aset ke Akuntansi gagal: {Error}", AssetAccountingPayload.Sanitize($"{exception.GetType().Name}: {exception.Message}", _options.AccessToken));
            }

            try
            {
                if (!await timer.WaitForNextTickAsync(stoppingToken))
                {
                    break;
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task RunCycleAsync(HttpClient httpClient, string[] codes, CancellationToken cancellationToken)
    {
        Guid legalEntityId;
        List<Guid> candidateIds;
        int released;
        var codeList = codes.ToList();

        using (var scope = _scopeFactory.CreateScope())
        {
            var entity = await scope.ServiceProvider.GetRequiredService<AssetEntityResolver>().ResolveAsync(cancellationToken);
            legalEntityId = entity.LegalEntityId;

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var now = DateTime.UtcNow;
            released = await context.AstAccountingOutboxes
                .Where(x => !x.IsDelete && x.Status == AccountingOutboxStatus.Held && codeList.Contains(x.EventTypeCode))
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(x => x.Status, AccountingOutboxStatus.Pending)
                    .SetProperty(x => x.UpdateDateTime, now), cancellationToken);

            candidateIds = await context.AstAccountingOutboxes
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.Status == AccountingOutboxStatus.Pending && codeList.Contains(x.EventTypeCode))
                .OrderBy(x => x.CreateDateTime)
                .ThenBy(x => x.Id)
                .Take(_options.EffectiveBatchSize)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);
        }

        if (released > 0)
        {
            _logger.LogInformation("{Released} kiriman Aset Ditahan dilepas menjadi Menunggu Kirim karena kodenya dinyalakan.", released);
        }

        if (candidateIds.Count == 0)
        {
            return;
        }

        var acknowledged = 0;
        var failed = 0;
        var retrying = 0;
        var skipped = 0;

        foreach (var outboxId in candidateIds)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                break;
            }

            try
            {
                switch (await DispatchOneAsync(outboxId, legalEntityId, httpClient, codes, cancellationToken))
                {
                    case AccountingOutboxStatus.Acknowledged:
                        acknowledged++;
                        break;
                    case AccountingOutboxStatus.Failed:
                        failed++;
                        break;
                    case AccountingOutboxStatus.Pending:
                        retrying++;
                        break;
                    default:
                        skipped++;
                        break;
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                skipped++;
                _logger.LogWarning("Kiriman Aset {OutboxId} tidak dapat diproses pada siklus ini: {Error}", outboxId, AssetAccountingPayload.Sanitize($"{exception.GetType().Name}: {exception.Message}", _options.AccessToken));
            }
        }

        _logger.LogInformation(
            "Siklus pengirim kejadian Aset selesai. Diterima={Acknowledged}, MenungguUlang={Retrying}, Gagal={Failed}, Dilewati={Skipped}.",
            acknowledged,
            retrying,
            failed,
            skipped);
    }

    private async Task<AccountingOutboxStatus?> DispatchOneAsync(
        Guid outboxId,
        Guid legalEntityId,
        HttpClient httpClient,
        string[] codes,
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var loggerService = scope.ServiceProvider.GetRequiredService<LoggerService>();

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);
        var row = await context.AstAccountingOutboxes
            .FromSqlInterpolated($"SELECT * FROM public.\"AstAccountingOutbox\" WHERE \"Id\" = {outboxId} AND \"IsDelete\" = false FOR UPDATE SKIP LOCKED")
            .FirstOrDefaultAsync(cancellationToken);

        if (row == null || row.Status != AccountingOutboxStatus.Pending || !codes.Contains(row.EventTypeCode, StringComparer.Ordinal))
        {
            await transaction.RollbackAsync(cancellationToken);
            return null;
        }

        var maxAttempts = _options.EffectiveMaxAttempts;
        var now = DateTime.UtcNow;

        if (row.AttemptCount >= maxAttempts)
        {
            row.Status = AccountingOutboxStatus.Failed;
            row.UpdateDateTime = now;
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            await loggerService.AuditAsync(
                LogCategory,
                "AssetAccountingOutbox.Dispatch",
                $"Kiriman {row.EventTypeCode} {row.Id} ditandai Gagal tanpa dikirim karena percobaan {row.AttemptCount} sudah mencapai batas {maxAttempts}.");
            return row.Status;
        }

        var outcome = await SendAsync(row, legalEntityId, httpClient, cancellationToken);
        row.AttemptCount += 1;
        row.LastAttemptAt = now;
        row.UpdateDateTime = now;

        if (outcome.Succeeded)
        {
            row.Status = AccountingOutboxStatus.Acknowledged;
            row.AccountingEventId = outcome.AccountingEventId ?? row.AccountingEventId;
            row.LastError = null;
        }
        else
        {
            row.LastError = outcome.Error;
            if (row.AttemptCount >= maxAttempts)
            {
                row.Status = AccountingOutboxStatus.Failed;
            }
        }

        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        var result = outcome.Succeeded
            ? $"diterima Akuntansi (HTTP {outcome.StatusCode}, kejadian {row.AccountingEventId?.ToString() ?? "-"})"
            : $"gagal: {row.LastError}";
        await loggerService.AuditAsync(
            LogCategory,
            "AssetAccountingOutbox.Dispatch",
            $"Kiriman {row.EventTypeCode} {row.Id} percobaan ke-{row.AttemptCount}/{maxAttempts} {result}. Status {AssetValuationLabels.OutboxStatus(row.Status)}.");

        return row.Status;
    }

    private async Task<DispatchOutcome> SendAsync(AstAccountingOutbox row, Guid legalEntityId, HttpClient httpClient, CancellationToken cancellationToken)
    {
        try
        {
            using var content = new StringContent(AssetAccountingPayload.Build(row, legalEntityId), Encoding.UTF8, "application/json");
            using var response = await httpClient.PostAsync(string.Empty, content, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var statusCode = (int)response.StatusCode;

            if (statusCode is StatusCodes.Status200OK or StatusCodes.Status201Created)
            {
                return new DispatchOutcome(true, statusCode, AssetAccountingPayload.ReadAccountingEventId(body), null);
            }

            var message = AssetAccountingPayload.ReadMessage(body) ?? response.ReasonPhrase ?? "Tanpa pesan";
            return new DispatchOutcome(false, statusCode, null, AssetAccountingPayload.Sanitize($"HTTP {statusCode}: {message}", _options.AccessToken));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (TaskCanceledException)
        {
            return new DispatchOutcome(false, null, null, $"Akuntansi tidak menjawab dalam {Math.Max(MinimumHttpTimeoutSeconds, _options.HttpTimeoutSeconds)} detik.");
        }
        catch (Exception exception)
        {
            return new DispatchOutcome(false, null, null, AssetAccountingPayload.Sanitize($"{exception.GetType().Name}: {exception.Message}", _options.AccessToken));
        }
    }

    private bool TryResolveEndpoint(out Uri endpoint)
    {
        endpoint = null!;
        var baseUrl = _options.BaseUrl?.Trim();
        if (string.IsNullOrWhiteSpace(baseUrl) ||
            !Uri.TryCreate(baseUrl.TrimEnd('/') + "/", UriKind.Absolute, out var baseUri) ||
            (baseUri.Scheme != Uri.UriSchemeHttp && baseUri.Scheme != Uri.UriSchemeHttps))
        {
            return false;
        }

        endpoint = new Uri(baseUri, AssetAccountingPayload.AccountingEventsPath);
        return true;
    }

    private HttpClient CreateHttpClient(Uri endpoint)
    {
        var client = new HttpClient
        {
            BaseAddress = endpoint,
            Timeout = TimeSpan.FromSeconds(Math.Max(MinimumHttpTimeoutSeconds, _options.HttpTimeoutSeconds))
        };

        if (!string.IsNullOrWhiteSpace(_options.AccessToken))
        {
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _options.AccessToken.Trim());
        }

        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        return client;
    }

    private sealed record DispatchOutcome(bool Succeeded, int? StatusCode, Guid? AccountingEventId, string? Error);
}

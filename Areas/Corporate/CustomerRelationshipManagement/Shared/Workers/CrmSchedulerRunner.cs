using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Workers;

public enum CrmSchedulerRoundOutcome
{
    Completed = 1,
    /// <summary>Putaran sebelumnya di proses ini belum selesai.</summary>
    AlreadyRunning = 2,
    /// <summary>Instance lain sedang menjalankan putaran (kunci sesi PostgreSQL).</summary>
    HeldByOtherInstance = 3,
    /// <summary>Migration CRM belum diterapkan.</summary>
    TablesMissing = 4
}

public enum CrmSchedulerStepOutcome
{
    Succeeded = 1,
    /// <summary>Putaran pertama langkah ini: checkpoint dibuat dengan waktu aktif, langkah belum dijalankan.</summary>
    Initialized = 2,
    Failed = 3
}

public sealed record CrmSchedulerStepRun(string JobName, CrmSchedulerStepOutcome Outcome, string? Summary);

public sealed record CrmSchedulerRoundResult(CrmSchedulerRoundOutcome Outcome, IReadOnlyList<CrmSchedulerStepRun> Steps)
{
    public static CrmSchedulerRoundResult Skipped(CrmSchedulerRoundOutcome outcome) => new(outcome, []);
}

/// <summary>
/// Satu putaran scheduler CRM (<c>BE-CRM-104</c>, <c>FR-CRM-244</c>, <c>NFR-014</c>).
///
/// <list type="bullet">
/// <item>Kunci per putaran: satu putaran per proses (<see cref="SemaphoreSlim"/>) dan satu putaran per
/// basis data (<c>pg_try_advisory_lock</c>, pola <c>SpkRkkExpiryMonitoringWorker</c>), sehingga putaran
/// yang lama atau lebih dari satu instance Worker tidak tumpang-tindih.</item>
/// <item>Langkah tanpa checkpoint: checkpoint dibuat dengan waktu putaran sebagai waktu aktif, dan langkah
/// belum dijalankan. Data sumber sebelum waktu aktif tidak pernah diproses (kedatangan lama tidak diundang).</item>
/// <item>Setiap langkah berjalan di scope DI sendiri. Langkah yang gagal dicatat di log, checkpoint-nya tidak
/// dimajukan, dan langkah berikutnya tetap berjalan.</item>
/// </list>
/// </summary>
public sealed class CrmSchedulerRunner : IDisposable
{
    public const string RoundLockKey = "crm-scheduler-round";
    public const int JobNameMaxLength = 60;
    public const int SummaryMaxLength = 500;
    public const string InitializedSummary = "checkpoint awal";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptionsMonitor<CrmSchedulerOptions> _options;
    private readonly ILogger<CrmSchedulerRunner> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public CrmSchedulerRunner(
        IServiceScopeFactory scopeFactory,
        IOptionsMonitor<CrmSchedulerOptions> options,
        ILogger<CrmSchedulerRunner> logger)
    {
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<CrmSchedulerRoundResult> RunRoundAsync(DateTime nowUtc, CancellationToken cancellationToken = default)
    {
        nowUtc = CrmTime.ToUtc(nowUtc);

        if (!await _gate.WaitAsync(0, cancellationToken))
        {
            _logger.LogInformation("Putaran scheduler CRM dilewati: putaran sebelumnya belum selesai.");
            return CrmSchedulerRoundResult.Skipped(CrmSchedulerRoundOutcome.AlreadyRunning);
        }

        try
        {
            using var lockScope = _scopeFactory.CreateScope();
            var lockContext = lockScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await using var roundLock = await RoundLock.TryAcquireAsync(lockContext, cancellationToken);
            if (!roundLock.Acquired)
            {
                _logger.LogInformation("Putaran scheduler CRM dilewati: instance lain sedang menjalankan putaran.");
                return CrmSchedulerRoundResult.Skipped(CrmSchedulerRoundOutcome.HeldByOtherInstance);
            }

            if (!await CheckpointTableExistsAsync(lockContext, cancellationToken))
            {
                return CrmSchedulerRoundResult.Skipped(CrmSchedulerRoundOutcome.TablesMissing);
            }

            var steps = DescribeSteps(lockScope.ServiceProvider);
            var overlap = _options.CurrentValue.ResolveReadOverlap();
            var runs = new List<CrmSchedulerStepRun>(steps.Count);

            foreach (var step in steps)
            {
                cancellationToken.ThrowIfCancellationRequested();
                runs.Add(await RunStepAsync(step, nowUtc, overlap, cancellationToken));
            }

            return new CrmSchedulerRoundResult(CrmSchedulerRoundOutcome.Completed, runs);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// Migration CRM sudah diterapkan? Diperiksa lewat <c>to_regclass</c>, bukan dengan menjalankan kueri yang gagal
    /// <c>42P01</c>, agar basis data yang belum dimigrasi tidak mengisi log dengan galat EF tiap putaran.
    /// </summary>
    private static async Task<bool> CheckpointTableExistsAsync(ApplicationDbContext context, CancellationToken cancellationToken)
    {
        if (!context.Database.IsNpgsql())
        {
            return true;
        }

        return await context.Database
            .SqlQueryRaw<bool>("SELECT to_regclass('public.\"CrmJobCheckpoint\"') IS NOT NULL AS \"Value\"")
            .SingleAsync(cancellationToken);
    }

    /// <summary>Urutan langkah terdaftar; nama kosong, terlalu panjang, atau ganda adalah salah pasang dan menghentikan putaran.</summary>
    private static List<StepDescriptor> DescribeSteps(IServiceProvider provider)
    {
        var steps = provider.GetServices<ICrmSchedulerStep>()
            .Select((step, index) => new StepDescriptor(index, step.JobName?.Trim() ?? string.Empty, step.RunOrder))
            .ToList();

        var invalid = steps.FirstOrDefault(x => x.JobName.Length is 0 or > JobNameMaxLength);
        if (invalid is not null)
        {
            throw new InvalidOperationException(
                $"Langkah scheduler CRM ke-{invalid.Index + 1} wajib punya JobName 1–{JobNameMaxLength} karakter.");
        }

        var duplicate = steps.GroupBy(x => x.JobName, StringComparer.OrdinalIgnoreCase).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
        {
            throw new InvalidOperationException($"JobName scheduler CRM '{duplicate.Key}' didaftarkan lebih dari sekali.");
        }

        return steps.OrderBy(x => x.RunOrder).ThenBy(x => x.JobName, StringComparer.Ordinal).ToList();
    }

    private async Task<CrmSchedulerStepRun> RunStepAsync(
        StepDescriptor descriptor,
        DateTime nowUtc,
        TimeSpan overlap,
        CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        try
        {
            var checkpoint = await context.CrmJobCheckpoints
                .FirstOrDefaultAsync(x => x.JobName == descriptor.JobName && !x.IsDelete, cancellationToken);

            if (checkpoint is null)
            {
                context.CrmJobCheckpoints.Add(new CrmJobCheckpoint
                {
                    JobName = descriptor.JobName,
                    LastProcessedAt = nowUtc,
                    LastRunAt = nowUtc,
                    LastRunSummary = InitializedSummary,
                    CreateDateTime = nowUtc
                });
                await context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation(
                    "Scheduler CRM {JobName}: checkpoint awal {ActivatedAt:o}; data sebelum waktu ini tidak diproses.",
                    descriptor.JobName, nowUtc);
                return new CrmSchedulerStepRun(descriptor.JobName, CrmSchedulerStepOutcome.Initialized, InitializedSummary);
            }

            var activatedAt = CrmTime.ToUtc(checkpoint.CreateDateTime);
            var lastProcessedAt = checkpoint.LastProcessedAt is DateTime last ? CrmTime.ToUtc(last) : activatedAt;
            var readFrom = lastProcessedAt - overlap;
            if (readFrom < activatedAt)
            {
                readFrom = activatedAt;
            }

            var step = scope.ServiceProvider.GetServices<ICrmSchedulerStep>().ElementAt(descriptor.Index);
            var result = await step.RunAsync(
                new CrmSchedulerStepContext(nowUtc, activatedAt, lastProcessedAt, readFrom),
                cancellationToken);

            // Perubahan langkah yang tidak disimpan langkah itu sendiri tidak ikut tersimpan bersama checkpoint.
            context.ChangeTracker.Clear();

            var processedUntil = CrmTime.ToUtc(result.ProcessedUntilUtc);
            if (processedUntil > nowUtc)
            {
                processedUntil = nowUtc;
            }

            if (processedUntil < lastProcessedAt)
            {
                processedUntil = lastProcessedAt;
            }

            var summary = Truncate(result.Summary);
            await SaveCheckpointAsync(context, checkpoint.Id, nowUtc, processedUntil, summary, cancellationToken);

            _logger.LogInformation("Scheduler CRM {JobName} selesai: {Summary}.", descriptor.JobName, summary);
            return new CrmSchedulerStepRun(descriptor.JobName, CrmSchedulerStepOutcome.Succeeded, summary);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Scheduler CRM {JobName} gagal; checkpoint tidak dimajukan, putaran berikutnya membaca ulang.", descriptor.JobName);

            var summary = Truncate($"gagal: {ex.GetType().Name}");
            try
            {
                context.ChangeTracker.Clear();
                var checkpointId = await context.CrmJobCheckpoints
                    .Where(x => x.JobName == descriptor.JobName && !x.IsDelete)
                    .Select(x => (Guid?)x.Id)
                    .FirstOrDefaultAsync(cancellationToken);
                if (checkpointId is Guid id)
                {
                    await SaveCheckpointAsync(context, id, nowUtc, processedUntil: null, summary, cancellationToken);
                }
            }
            catch (Exception inner) when (inner is not OperationCanceledException)
            {
                _logger.LogWarning(inner, "Scheduler CRM {JobName}: catatan kegagalan pada checkpoint tidak tersimpan.", descriptor.JobName);
            }

            return new CrmSchedulerStepRun(descriptor.JobName, CrmSchedulerStepOutcome.Failed, summary);
        }
    }

    private static async Task SaveCheckpointAsync(
        ApplicationDbContext context,
        Guid checkpointId,
        DateTime nowUtc,
        DateTime? processedUntil,
        string summary,
        CancellationToken cancellationToken)
    {
        var checkpoint = await context.CrmJobCheckpoints.FirstAsync(x => x.Id == checkpointId, cancellationToken);
        if (processedUntil is DateTime until)
        {
            checkpoint.LastProcessedAt = until;
        }

        checkpoint.LastRunAt = nowUtc;
        checkpoint.LastRunSummary = summary;
        checkpoint.UpdateDateTime = nowUtc;
        await context.SaveChangesAsync(cancellationToken);
    }

    private static string Truncate(string? summary)
    {
        var value = string.IsNullOrWhiteSpace(summary) ? "-" : summary.Trim();
        return value.Length <= SummaryMaxLength ? value : value[..SummaryMaxLength];
    }

    public void Dispose() => _gate.Dispose();

    private sealed record StepDescriptor(int Index, string JobName, int RunOrder);

    /// <summary>Kunci sesi PostgreSQL selama satu putaran; di penyedia lain selalu didapat.</summary>
    private sealed class RoundLock : IAsyncDisposable
    {
        private readonly ApplicationDbContext? _heldBy;

        private RoundLock(bool acquired, ApplicationDbContext? heldBy)
        {
            Acquired = acquired;
            _heldBy = heldBy;
        }

        public bool Acquired { get; }

        public static async Task<RoundLock> TryAcquireAsync(ApplicationDbContext context, CancellationToken cancellationToken)
        {
            if (!context.Database.IsNpgsql())
            {
                return new RoundLock(true, null);
            }

            await context.Database.OpenConnectionAsync(cancellationToken);
            bool acquired;
            try
            {
                acquired = await context.Database
                    .SqlQueryRaw<bool>("SELECT pg_try_advisory_lock(hashtext({0})) AS \"Value\"", RoundLockKey)
                    .SingleAsync(cancellationToken);
            }
            catch
            {
                await context.Database.CloseConnectionAsync();
                throw;
            }

            if (!acquired)
            {
                await context.Database.CloseConnectionAsync();
                return new RoundLock(false, null);
            }

            return new RoundLock(true, context);
        }

        public async ValueTask DisposeAsync()
        {
            if (_heldBy is null)
            {
                return;
            }

            try
            {
                await _heldBy.Database.ExecuteSqlRawAsync("SELECT pg_advisory_unlock(hashtext({0}));", [RoundLockKey], CancellationToken.None);
            }
            finally
            {
                await _heldBy.Database.CloseConnectionAsync();
            }
        }
    }
}

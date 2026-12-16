using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Options;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Workers;

/// <summary>
/// Scheduler CRM (<c>BE-CRM-104</c>, <c>FR-CRM-244</c>): satu putaran <see cref="CrmSchedulerRunner"/> saat
/// mulai, lalu tiap <see cref="CrmSchedulerOptions.IntervalMinutes"/> (bawaan 5 menit).
///
/// <para>
/// Didaftarkan di blok <c>runBackgroundJobs</c> <c>Program.cs</c>. Sebagai pengaman kedua, layanan ini juga
/// memeriksa <c>Runtime:Role</c> sendiri dan tidak berjalan selain pada <c>All</c>/<c>Worker</c>.
/// </para>
/// </summary>
public sealed class CrmSchedulerHostedService : BackgroundService
{
    private readonly CrmSchedulerRunner _runner;
    private readonly IOptionsMonitor<CrmSchedulerOptions> _options;
    private readonly IConfiguration _configuration;
    private readonly ILogger<CrmSchedulerHostedService> _logger;
    private readonly TimeProvider _timeProvider;
    private bool _missingTableReported;

    public CrmSchedulerHostedService(
        CrmSchedulerRunner runner,
        IOptionsMonitor<CrmSchedulerOptions> options,
        IConfiguration configuration,
        ILogger<CrmSchedulerHostedService> logger,
        TimeProvider? timeProvider = null)
    {
        _runner = runner ?? throw new ArgumentNullException(nameof(runner));
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    /// <summary>Peran yang menjalankan pekerjaan latar, sama dengan <c>runBackgroundJobs</c> di <c>Program.cs</c>.</summary>
    public static bool RunsOnRole(string? runtimeRole)
    {
        var role = (runtimeRole ?? "All").Trim();
        return role.Equals("All", StringComparison.OrdinalIgnoreCase) ||
               role.Equals("Worker", StringComparison.OrdinalIgnoreCase);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var role = _configuration["Runtime:Role"];
        if (!RunsOnRole(role))
        {
            _logger.LogInformation("Scheduler CRM tidak dijalankan pada Runtime:Role {Role}.", role);
            return;
        }

        if (!_options.CurrentValue.Enabled)
        {
            _logger.LogInformation("Scheduler CRM dinonaktifkan melalui konfigurasi.");
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            if (_options.CurrentValue.Enabled)
            {
                await RunRoundAsync(stoppingToken);
            }

            try
            {
                await Task.Delay(_options.CurrentValue.ResolveInterval(), _timeProvider, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task RunRoundAsync(CancellationToken stoppingToken)
    {
        try
        {
            var result = await _runner.RunRoundAsync(_timeProvider.GetUtcNow().UtcDateTime, stoppingToken);
            if (result.Outcome == CrmSchedulerRoundOutcome.TablesMissing)
            {
                if (!_missingTableReported)
                {
                    _missingTableReported = true;
                    _logger.LogWarning(
                        "Scheduler CRM menunggu: tabel CRM belum ada. Terapkan migration AddCrmFoundationComplaintSurvey; " +
                        "scheduler mencoba lagi tiap putaran tanpa peringatan ulang.");
                }

                return;
            }

            _missingTableReported = false;
            if (result.Outcome == CrmSchedulerRoundOutcome.Completed)
            {
                _logger.LogDebug(
                    "Putaran scheduler CRM selesai: {Succeeded} sukses, {Initialized} checkpoint awal, {Failed} gagal.",
                    result.Steps.Count(x => x.Outcome == CrmSchedulerStepOutcome.Succeeded),
                    result.Steps.Count(x => x.Outcome == CrmSchedulerStepOutcome.Initialized),
                    result.Steps.Count(x => x.Outcome == CrmSchedulerStepOutcome.Failed));
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Aplikasi berhenti.
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Putaran scheduler CRM mengalami error.");
        }
    }
}

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;

/// <summary>
/// Worker berselang intake penyerahan jasa tenaga medis (BE-FIN-150, FIN-DES-144). Setiap <c>IntervalMinutes</c>
/// memanggil <see cref="FinanceMedicalServicePayableIntakeService.RunAsync"/> — jalur yang sama dengan tombol Ambil
/// Penyerahan — di dalam scope DI baru.
///
/// DIBANGUN MATI: <see cref="FinanceMedicalServicePayableIntakeOptions.Enabled"/> = false adalah nilai bawaan, pola yang
/// sama dengan <c>FinanceEmployeeBenefitArIntakeSchedulerHostedService</c>. Nyalakan di sebuah lingkungan hanya SESUDAH
/// pengalihan penyerahan lama Medical Fee (MDF-DES-026, BE-MDF-024) dijalankan di lingkungan itu. Log hanya memuat
/// jumlah, bukan nominal atau nama penerima.
/// </summary>
public sealed class FinanceMedicalServicePayableIntakeWorker : BackgroundService
{
    private const int MinimumIntervalMinutes = 1;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly FinanceMedicalServicePayableIntakeOptions _options;
    private readonly ILogger<FinanceMedicalServicePayableIntakeWorker> _logger;

    public FinanceMedicalServicePayableIntakeWorker(
        IServiceScopeFactory scopeFactory,
        IOptions<FinanceMedicalServicePayableIntakeOptions> options,
        ILogger<FinanceMedicalServicePayableIntakeWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation(
                "Worker intake utang jasa medis Finance dinonaktifkan melalui konfigurasi " +
                "(Finance:MedicalServicePayableIntake:Enabled = false). Penyerahan hanya diambil lewat tombol Ambil Penyerahan.");
            return;
        }

        var interval = TimeSpan.FromMinutes(Math.Max(MinimumIntervalMinutes, _options.IntervalMinutes));
        var maxPerCycle = Math.Clamp(_options.MaxPerCycle, 1, FinanceMedicalServicePayableIntakeService.MaxAllowedCount);
        using var timer = new PeriodicTimer(interval);

        _logger.LogInformation(
            "Worker intake utang jasa medis Finance aktif. Selang={Selang}menit, MaksPerSiklus={Maks}, AktorSistem={Aktor}.",
            interval.TotalMinutes, maxPerCycle, _options.SystemActorUserId?.ToString() ?? "(kosong: Guid.Empty)");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOneCycleAsync(maxPerCycle, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Siklus worker intake utang jasa medis Finance gagal secara keseluruhan.");
            }

            if (!await timer.WaitForNextTickAsync(stoppingToken))
                break;
        }
    }

    private async Task RunOneCycleAsync(int maxPerCycle, CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var service = scope.ServiceProvider.GetRequiredService<FinanceMedicalServicePayableIntakeService>();

        var result = await service.RunAsync(maxPerCycle, _options.SystemActorUserId ?? Guid.Empty, "WORKER", cancellationToken);
        if (result.Total == 0) return;

        _logger.LogInformation(
            "Siklus intake utang jasa medis selesai. Diterima={Diterima}, Ditolak={Ditolak}, Dilewati={Dilewati}, Kendala={Kendala}.",
            result.AcceptedCount, result.FailedCount, result.SkippedCount, result.ErrorCount);

        if (result.ErrorCount > 0)
        {
            _logger.LogWarning(
                "{Kendala} penyerahan jasa medis gagal karena kendala teknis dan tetap menunggu; dicoba lagi pada siklus berikutnya.",
                result.ErrorCount);
        }
    }
}

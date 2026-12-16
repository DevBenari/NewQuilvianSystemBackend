namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Pekerja latar nilai kritis (<c>BE-LAB-120</c>; rancangan 37.4, 37.10 butir 12). Setiap satu
    /// menit menjalankan satu putaran <see cref="LabCriticalNotificationDispatcher"/> — kirim
    /// pemberitahuan, eskalasi, terapkan batas kritis terjadwal — di dalam cakupan DI baru, lalu
    /// berhenti bersih saat aplikasi berhenti. Pola <c>CliTransfusionReactionNoticeWorker</c>.
    ///
    /// <para>
    /// Didaftarkan hanya bila <c>runBackgroundJobs</c> hidup (peran runtime <c>All</c> atau
    /// <c>Worker</c>). Tanpa itu tidak ada pengiriman maupun eskalasi; rilis tetap menulis
    /// percobaan <i>Pending</i>, dan percobaan itu terkirim begitu pekerja hidup.
    /// </para>
    /// </summary>
    public class LabCriticalEventWorker : BackgroundService
    {
        public static readonly TimeSpan Interval = TimeSpan.FromMinutes(1);

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<LabCriticalEventWorker> _logger;

        public LabCriticalEventWorker(IServiceScopeFactory scopeFactory, ILogger<LabCriticalEventWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(Interval);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var dispatcher = scope.ServiceProvider.GetRequiredService<LabCriticalNotificationDispatcher>();
                    var hasil = await dispatcher.RunOnceAsync(DateTime.UtcNow, stoppingToken);

                    // Log putaran hanya hitungan (37.11).
                    if (hasil.Sent + hasil.Failed + hasil.GaveUp + hasil.EscalationsRecorded + hasil.BoundsApplied > 0)
                    {
                        _logger.LogInformation(
                            "Pekerja nilai kritis: {Sent} terkirim, {Failed} gagal (dicoba ulang), {GaveUp} berhenti dicoba, " +
                            "{Escalations} tingkat eskalasi, {Applied} batas terjadwal diterapkan.",
                            hasil.Sent, hasil.Failed, hasil.GaveUp, hasil.EscalationsRecorded, hasil.BoundsApplied);
                    }
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Putaran pekerja nilai kritis gagal.");
                }

                try
                {
                    if (!await timer.WaitForNextTickAsync(stoppingToken)) break;
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
            }
        }
    }
}

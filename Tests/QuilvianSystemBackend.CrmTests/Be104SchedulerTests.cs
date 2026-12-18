using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Workers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Tests.Crm.Infrastructure;

namespace QuilvianSystemBackend.Tests.Crm;

/// <summary>BE-CRM-104: (1) tidak berjalan pada Runtime:Role=Web, (2) langkah gagal tidak menghentikan langkah lain, (3) checkpoint awal = waktu aktif.</summary>
public class Be104SchedulerTests
{
    private static readonly DateTime T0 = new(2026, 12, 16, 3, 0, 0, DateTimeKind.Utc); // 10.00 WIB

    // ------------------------------------------------------------------
    // Perangkat uji
    // ------------------------------------------------------------------

    private sealed class Harness : IDisposable
    {
        public Harness(TestDatabase db, Action<IServiceCollection>? register = null, string? role = null, bool enabled = true)
        {
            Db = db;
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Runtime:Role"] = role,
                    ["CustomerRelationshipManagement:Scheduler:Enabled"] = enabled ? "true" : "false",
                    ["CustomerRelationshipManagement:Scheduler:IntervalMinutes"] = "5"
                })
                .Build();

            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddLogging(b => b.AddProvider(Logs).SetMinimumLevel(LogLevel.Debug));
            services.AddScoped(_ => db.CreateContext());
            services.AddCustomerRelationshipManagement(configuration);
            // Uji ini tentang runner: langkah asli (mulai BE-CRM-113) dicabut, diganti langkah tiruan per uji.
            services.RemoveAll<ICrmSchedulerStep>();
            register?.Invoke(services);
            Provider = services.BuildServiceProvider();
        }

        public TestDatabase Db { get; }
        public CapturingLoggerProvider Logs { get; } = new();
        public ServiceProvider Provider { get; }
        public CrmSchedulerRunner Runner => Provider.GetRequiredService<CrmSchedulerRunner>();

        public CrmJobCheckpoint? Checkpoint(string jobName)
        {
            using var ctx = Db.CreateContext();
            return ctx.CrmJobCheckpoints.AsNoTracking().SingleOrDefault(x => x.JobName == jobName);
        }

        public void Dispose() => Provider.Dispose();
    }

    /// <summary>Langkah tiruan; setiap scope membuat instans baru seperti langkah asli yang didaftarkan <c>AddScoped</c>.</summary>
    private sealed class FakeStep(string jobName, int order, Func<CrmSchedulerStepContext, ApplicationDbContext, Task<CrmSchedulerStepResult>> body, ApplicationDbContext context)
        : ICrmSchedulerStep
    {
        public string JobName => jobName;
        public int RunOrder => order;
        public Task<CrmSchedulerStepResult> RunAsync(CrmSchedulerStepContext ctx, CancellationToken cancellationToken) => body(ctx, context);
    }

    private static Action<IServiceCollection> Step(
        string jobName, int order, Func<CrmSchedulerStepContext, ApplicationDbContext, Task<CrmSchedulerStepResult>> body) =>
        services => services.AddScoped<ICrmSchedulerStep>(sp => new FakeStep(jobName, order, body, sp.GetRequiredService<ApplicationDbContext>()));

    private static Action<IServiceCollection> Steps(params Action<IServiceCollection>[] steps) =>
        services => { foreach (var s in steps) s(services); };

    public sealed class CapturingLoggerProvider : ILoggerProvider
    {
        public ConcurrentQueue<(LogLevel Level, string Category, string Message, Exception? Error)> Entries { get; } = new();

        public ILogger CreateLogger(string categoryName) => new Logger(this, categoryName);

        public void Dispose()
        {
        }

        private sealed class Logger(CapturingLoggerProvider owner, string category) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
                owner.Entries.Enqueue((logLevel, category, formatter(state, exception), exception));
        }
    }

    // ------------------------------------------------------------------
    // (3) Checkpoint awal = waktu modul aktif
    // ------------------------------------------------------------------

    [Fact]
    public async Task Kriteria3_putaran_pertama_mencatat_waktu_aktif_dan_kedatangan_lama_tidak_diundang()
    {
        using var db = TestDatabase.Create();
        // Kedatangan selesai: dua sebelum modul aktif, sisanya sesudah.
        var arrivals = new[] { T0.AddDays(-3), T0.AddMinutes(-5), T0.AddMinutes(2), T0.AddMinutes(7), T0.AddMinutes(14) };
        var invited = new List<DateTime>();
        var contexts = new List<CrmSchedulerStepContext>();

        using var h = new Harness(db, Step("SurveyArrivals", 1, (ctx, _) =>
        {
            contexts.Add(ctx);
            foreach (var at in arrivals.Where(a => a >= ctx.ReadFromUtc && a <= ctx.NowUtc && !invited.Contains(a)))
            {
                invited.Add(at); // kunci unik per kedatangan menahan ganda saat jendela tumpang-tindih
            }

            return Task.FromResult(new CrmSchedulerStepResult(ctx.NowUtc, $"dibuat {invited.Count}"));
        }));

        var first = await h.Runner.RunRoundAsync(T0);

        Assert.Equal(CrmSchedulerRoundOutcome.Completed, first.Outcome);
        Assert.Equal(CrmSchedulerStepOutcome.Initialized, Assert.Single(first.Steps).Outcome);
        Assert.Empty(contexts);
        var checkpoint = h.Checkpoint("SurveyArrivals")!;
        Assert.Equal(T0, DateTime.SpecifyKind(checkpoint.LastProcessedAt!.Value, DateTimeKind.Utc));
        Assert.Equal(T0, DateTime.SpecifyKind(checkpoint.CreateDateTime, DateTimeKind.Utc));
        Assert.Equal(CrmSchedulerRunner.InitializedSummary, checkpoint.LastRunSummary);

        await h.Runner.RunRoundAsync(T0.AddMinutes(5));
        await h.Runner.RunRoundAsync(T0.AddMinutes(10));
        await h.Runner.RunRoundAsync(T0.AddMinutes(30));

        // Putaran 2: tumpang-tindih 10 menit tidak boleh menjangkau sebelum waktu aktif.
        Assert.Equal((T0, T0, T0), (contexts[0].ActivatedAtUtc, contexts[0].LastProcessedAtUtc, contexts[0].ReadFromUtc));
        // Putaran 3 (T0+5 − 10 menit) dan putaran 4 (T0+10 − 10 menit) tetap dipotong di waktu aktif.
        Assert.Equal(T0, contexts[1].ReadFromUtc);
        Assert.Equal(T0.AddMinutes(10), contexts[2].LastProcessedAtUtc);
        Assert.Equal(T0, contexts[2].ReadFromUtc);

        Assert.Equal(new[] { T0.AddMinutes(2), T0.AddMinutes(7), T0.AddMinutes(14) }, invited);
        var last = h.Checkpoint("SurveyArrivals")!;
        Assert.Equal(T0.AddMinutes(30), DateTime.SpecifyKind(last.LastProcessedAt!.Value, DateTimeKind.Utc));
        Assert.Equal("dibuat 3", last.LastRunSummary);
    }

    [Fact]
    public async Task Jendela_baca_memakai_tumpang_tindih_10_menit_sesudah_lewat_waktu_aktif()
    {
        using var db = TestDatabase.Create();
        var contexts = new List<CrmSchedulerStepContext>();
        using var h = new Harness(db, Step("PostDischarge", 1, (ctx, _) =>
        {
            contexts.Add(ctx);
            return Task.FromResult(new CrmSchedulerStepResult(ctx.NowUtc, "ok"));
        }));

        await h.Runner.RunRoundAsync(T0);
        await h.Runner.RunRoundAsync(T0.AddHours(1));
        await h.Runner.RunRoundAsync(T0.AddHours(1).AddMinutes(5));

        Assert.Equal(T0.AddHours(1), contexts[1].LastProcessedAtUtc);
        Assert.Equal(T0.AddMinutes(50), contexts[1].ReadFromUtc);
    }

    [Fact]
    public async Task Batas_diproses_tidak_mundur_dan_tidak_melewati_waktu_putaran()
    {
        using var db = TestDatabase.Create();
        var reply = T0.AddHours(5);
        using var h = new Harness(db, Step("MembershipExpiry", 1, (ctx, _) =>
            Task.FromResult(new CrmSchedulerStepResult(reply, new string('9', 700)))));

        await h.Runner.RunRoundAsync(T0);
        await h.Runner.RunRoundAsync(T0.AddMinutes(5));
        var ahead = h.Checkpoint("MembershipExpiry")!;
        Assert.Equal(T0.AddMinutes(5), DateTime.SpecifyKind(ahead.LastProcessedAt!.Value, DateTimeKind.Utc));
        Assert.Equal(CrmSchedulerRunner.SummaryMaxLength, ahead.LastRunSummary!.Length);

        reply = T0.AddDays(-1);
        await h.Runner.RunRoundAsync(T0.AddMinutes(10));
        Assert.Equal(T0.AddMinutes(5), DateTime.SpecifyKind(h.Checkpoint("MembershipExpiry")!.LastProcessedAt!.Value, DateTimeKind.Utc));
    }

    // ------------------------------------------------------------------
    // (2) Langkah gagal tidak menghentikan langkah lain dan tercatat di log
    // ------------------------------------------------------------------

    [Fact]
    public async Task Kriteria2_langkah_gagal_tidak_menghentikan_langkah_lain_dan_tercatat_di_log()
    {
        using var db = TestDatabase.Create();
        var failing = true;
        var failedContexts = new List<CrmSchedulerStepContext>();
        var healthyRuns = 0;

        using var h = new Harness(db, Steps(
            // Didaftarkan lebih dulu tetapi urutan jalannya kedua.
            Step("ZHealthy", 2, (ctx, _) =>
            {
                healthyRuns++;
                return Task.FromResult(new CrmSchedulerStepResult(ctx.NowUtc, "dibuat 1"));
            }),
            Step("AFailing", 1, async (ctx, context) =>
            {
                failedContexts.Add(ctx);
                // Perubahan yang belum disimpan langkah gagal tidak boleh ikut tersimpan.
                context.CrmJobCheckpoints.Add(new CrmJobCheckpoint { JobName = "SampahLangkahGagal" });
                if (failing)
                {
                    throw new InvalidOperationException("Sumber data tidak terjangkau.");
                }

                await context.SaveChangesAsync();
                return new CrmSchedulerStepResult(ctx.NowUtc, "pulih");
            })));

        await h.Runner.RunRoundAsync(T0);
        var round = await h.Runner.RunRoundAsync(T0.AddMinutes(5));

        Assert.Equal(new[] { "AFailing", "ZHealthy" }, round.Steps.Select(x => x.JobName));
        Assert.Equal(CrmSchedulerStepOutcome.Failed, round.Steps[0].Outcome);
        Assert.Equal(CrmSchedulerStepOutcome.Succeeded, round.Steps[1].Outcome);
        Assert.Equal(1, healthyRuns);

        var failedCheckpoint = h.Checkpoint("AFailing")!;
        Assert.Equal(T0, DateTime.SpecifyKind(failedCheckpoint.LastProcessedAt!.Value, DateTimeKind.Utc));
        Assert.Equal(T0.AddMinutes(5), DateTime.SpecifyKind(failedCheckpoint.LastRunAt!.Value, DateTimeKind.Utc));
        Assert.Equal("gagal: InvalidOperationException", failedCheckpoint.LastRunSummary);
        Assert.Equal(T0.AddMinutes(5), DateTime.SpecifyKind(h.Checkpoint("ZHealthy")!.LastProcessedAt!.Value, DateTimeKind.Utc));
        Assert.Null(h.Checkpoint("SampahLangkahGagal"));

        var error = Assert.Single(h.Logs.Entries, x => x.Level == LogLevel.Error);
        Assert.Contains("AFailing", error.Message);
        Assert.IsType<InvalidOperationException>(error.Error);

        // Putaran berikutnya membaca ulang jendela yang sama, lalu pulih.
        failing = false;
        var next = await h.Runner.RunRoundAsync(T0.AddMinutes(10));
        Assert.Equal(T0, failedContexts[^1].LastProcessedAtUtc);
        Assert.All(next.Steps, x => Assert.Equal(CrmSchedulerStepOutcome.Succeeded, x.Outcome));
        Assert.Equal(T0.AddMinutes(10), DateTime.SpecifyKind(h.Checkpoint("AFailing")!.LastProcessedAt!.Value, DateTimeKind.Utc));
    }

    [Fact]
    public async Task Putaran_bersamaan_di_proses_yang_sama_dilewati()
    {
        using var db = TestDatabase.Create();
        var release = new TaskCompletionSource();
        var entered = new TaskCompletionSource();
        using var h = new Harness(db, Step("Lambat", 1, async (ctx, _) =>
        {
            entered.TrySetResult();
            await release.Task;
            return new CrmSchedulerStepResult(ctx.NowUtc, "ok");
        }));

        await h.Runner.RunRoundAsync(T0);
        var slow = h.Runner.RunRoundAsync(T0.AddMinutes(5));
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(30));

        var overlapping = await h.Runner.RunRoundAsync(T0.AddMinutes(6));
        Assert.Equal(CrmSchedulerRoundOutcome.AlreadyRunning, overlapping.Outcome);

        release.SetResult();
        Assert.Equal(CrmSchedulerRoundOutcome.Completed, (await slow).Outcome);
        Assert.Equal(CrmSchedulerRoundOutcome.Completed, (await h.Runner.RunRoundAsync(T0.AddMinutes(10))).Outcome);
    }

    [Fact]
    public async Task JobName_ganda_atau_kosong_ditolak_sebagai_salah_pasang()
    {
        using var db = TestDatabase.Create();
        Func<CrmSchedulerStepContext, ApplicationDbContext, Task<CrmSchedulerStepResult>> ok =
            (ctx, _) => Task.FromResult(new CrmSchedulerStepResult(ctx.NowUtc, "ok"));

        using (var dup = new Harness(db, Steps(Step("SurveyEmail", 1, ok), Step("surveyemail", 2, ok))))
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => dup.Runner.RunRoundAsync(T0));
        }

        using var empty = new Harness(db, Step(" ", 1, ok));
        await Assert.ThrowsAsync<InvalidOperationException>(() => empty.Runner.RunRoundAsync(T0));
    }

    [Fact]
    public async Task Tanpa_langkah_terdaftar_putaran_selesai_kosong()
    {
        using var db = TestDatabase.Create();
        using var h = new Harness(db);

        var round = await h.Runner.RunRoundAsync(T0);

        Assert.Equal(CrmSchedulerRoundOutcome.Completed, round.Outcome);
        Assert.Empty(round.Steps);
    }

    // ------------------------------------------------------------------
    // (1) Runtime:Role
    // ------------------------------------------------------------------

    [Theory]
    [InlineData("Web", false)]
    [InlineData(" web ", false)]
    [InlineData("Worker", true)]
    [InlineData("All", true)]
    [InlineData(null, true)]
    public void Kriteria1_peran_yang_menjalankan_sama_dengan_runBackgroundJobs(string? role, bool runs) =>
        Assert.Equal(runs, CrmSchedulerHostedService.RunsOnRole(role));

    [Fact]
    public async Task Kriteria1_pada_Runtime_Role_Web_scheduler_tidak_berjalan()
    {
        using var db = TestDatabase.Create();
        var runs = 0;
        using var h = new Harness(db, Step("SurveyArrivals", 1, (ctx, _) =>
        {
            runs++;
            return Task.FromResult(new CrmSchedulerStepResult(ctx.NowUtc, "ok"));
        }), role: "Web");

        using var service = ActivatorUtilities.CreateInstance<CrmSchedulerHostedService>(h.Provider);
        await service.StartAsync(CancellationToken.None);
        await service.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(30));
        await service.StopAsync(CancellationToken.None);

        Assert.True(service.ExecuteTask.IsCompletedSuccessfully);
        Assert.Equal(0, runs);
        Assert.Null(h.Checkpoint("SurveyArrivals"));
        Assert.Contains(h.Logs.Entries, x => x.Message.Contains("tidak dijalankan pada Runtime:Role Web"));
    }

    [Theory]
    [InlineData("Worker")]
    [InlineData("All")]
    public async Task Kriteria1_pada_Worker_dan_All_putaran_pertama_berjalan_saat_mulai(string role)
    {
        using var db = TestDatabase.Create();
        using var h = new Harness(db, Step("SurveyArrivals", 1, (ctx, _) =>
            Task.FromResult(new CrmSchedulerStepResult(ctx.NowUtc, "ok"))), role: role);

        using var service = ActivatorUtilities.CreateInstance<CrmSchedulerHostedService>(h.Provider);
        await service.StartAsync(CancellationToken.None);

        var deadline = DateTime.UtcNow.AddSeconds(30);
        while (h.Checkpoint("SurveyArrivals") is null && DateTime.UtcNow < deadline)
        {
            await Task.Delay(100);
        }

        await service.StopAsync(CancellationToken.None);

        Assert.Equal(CrmSchedulerRunner.InitializedSummary, h.Checkpoint("SurveyArrivals")?.LastRunSummary);
        Assert.False(service.ExecuteTask!.IsFaulted);
    }

    [Fact]
    public async Task Scheduler_dimatikan_lewat_konfigurasi_tidak_berjalan()
    {
        using var db = TestDatabase.Create();
        using var h = new Harness(db, Step("SurveyArrivals", 1, (ctx, _) =>
            Task.FromResult(new CrmSchedulerStepResult(ctx.NowUtc, "ok"))), role: "Worker", enabled: false);

        using var service = ActivatorUtilities.CreateInstance<CrmSchedulerHostedService>(h.Provider);
        await service.StartAsync(CancellationToken.None);
        await service.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(30));
        await service.StopAsync(CancellationToken.None);

        Assert.Null(h.Checkpoint("SurveyArrivals"));
    }

    [Fact]
    public void Opsi_bawaan_dan_batas_interval()
    {
        var defaults = new CrmSchedulerOptions();
        Assert.Equal((true, TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(10)),
            (defaults.Enabled, defaults.ResolveInterval(), defaults.ResolveReadOverlap()));
        Assert.Equal(TimeSpan.FromMinutes(1), new CrmSchedulerOptions { IntervalMinutes = 0 }.ResolveInterval());
        Assert.Equal(TimeSpan.FromMinutes(60), new CrmSchedulerOptions { IntervalMinutes = 600 }.ResolveInterval());
        Assert.Equal(TimeSpan.Zero, new CrmSchedulerOptions { ReadOverlapMinutes = -5 }.ResolveReadOverlap());
    }
}

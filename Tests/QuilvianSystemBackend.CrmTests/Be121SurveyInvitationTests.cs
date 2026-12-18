using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Seeders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Workers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Workers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Workers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ContactProfile.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Notification;
using QuilvianSystemBackend.Tests.Crm.Infrastructure;

namespace QuilvianSystemBackend.Tests.Crm;

/// <summary>
/// BE-CRM-121: undangan survei dari kedatangan selesai. AT-112 (IGD lanjut rawat inap), AT-113 (Telemedicine, Batal,
/// Tidak Hadir), AT-114 (MCU), AT-115 (meninggal), bagian AT-116 (cara pulang <c>Unknown</c>), AT-129 (jadwal kirim),
/// satu kedatangan satu undangan walau scheduler berjalan ulang, kirim email lewat SMTP tiruan, coba ulang, batal,
/// kedaluwarsa. Scheduler memakai <see cref="CrmSchedulerRunner"/> dan registrasi DI asli dengan jam tetap per putaran;
/// email dikirim <see cref="SmtpEmailSender"/> asli ke server SMTP tiruan di 127.0.0.1.
///
/// <para>
/// Harness SQLite melepas <c>IsUnique</c> pada index tersaring, sehingga index unik undangan (<c>EncounterId</c>,
/// <c>InpatientEpisodeId</c>) dibuat ulang lewat <see cref="EnforceUniqueIndexesAsync"/>.
/// </para>
/// </summary>
public class Be121SurveyInvitationTests
{
    private const string BaseUrl = "https://rs.test/survei";
    private const string PatientEmail = "pasien.uji@contoh.test";

    private static readonly Guid QuestionnaireRj = Guid.Parse("7c2e4a10-0401-4b7d-8e51-3f0a9c6d2e41");
    private static readonly Guid QuestionnaireIgd = Guid.Parse("7c2e4a10-0402-4b7d-8e51-3f0a9c6d2e42");
    private static readonly Guid QuestionnaireRi = Guid.Parse("7c2e4a10-0403-4b7d-8e51-3f0a9c6d2e43");
    private static readonly Guid QuestionnaireMcu = Guid.Parse("7c2e4a10-0404-4b7d-8e51-3f0a9c6d2e44");

    private static int _counter;

    private static DateTime Wib(int d, int h, int min) => CrmTime.WibToUtc(new DateOnly(2026, 12, d), new TimeOnly(h, min));

    /// <summary>Senin 14 Des 2026 07.00 WIB: putaran pertama, checkpoint langkah dibuat.</summary>
    private static readonly DateTime Activation = Wib(14, 7, 0);

    // ------------------------------------------------------------------
    // SMTP tiruan
    // ------------------------------------------------------------------

    /// <summary>Server SMTP minimal di 127.0.0.1 untuk <see cref="SmtpEmailSender"/> asli; dapat diatur menolak DATA.</summary>
    private sealed class FakeSmtpServer : IDisposable
    {
        private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
        private readonly CancellationTokenSource _stop = new();

        public FakeSmtpServer()
        {
            _listener.Start();
            Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
            _ = Task.Run(AcceptLoopAsync);
        }

        public int Port { get; }

        public bool Reject { get; set; }

        public int DataCommands => _dataCommands;

        public ConcurrentQueue<(string To, string Body)> Messages { get; } = new();

        private int _dataCommands;

        private async Task AcceptLoopAsync()
        {
            while (!_stop.IsCancellationRequested)
            {
                TcpClient client;
                try
                {
                    client = await _listener.AcceptTcpClientAsync(_stop.Token);
                }
                catch
                {
                    return;
                }

                _ = Task.Run(() => HandleAsync(client));
            }
        }

        private async Task HandleAsync(TcpClient client)
        {
            using (client)
            {
                var stream = client.GetStream();
                var reader = new StreamReader(stream, Encoding.ASCII);
                var writer = new StreamWriter(stream, Encoding.ASCII) { NewLine = "\r\n", AutoFlush = true };
                await writer.WriteLineAsync("220 localhost ESMTP uji");
                string? to = null;
                while (await reader.ReadLineAsync() is { } line)
                {
                    var command = line.ToUpperInvariant();
                    if (command.StartsWith("RCPT TO:", StringComparison.Ordinal))
                    {
                        to = line[8..].Trim().Trim('<', '>');
                        await writer.WriteLineAsync("250 OK");
                    }
                    else if (command == "DATA")
                    {
                        Interlocked.Increment(ref _dataCommands);
                        if (Reject)
                        {
                            await writer.WriteLineAsync("554 ditolak");
                            continue;
                        }

                        await writer.WriteLineAsync("354 lanjut");
                        var data = new StringBuilder();
                        while (await reader.ReadLineAsync() is { } dataLine && dataLine != ".")
                        {
                            data.Append(dataLine.StartsWith("..", StringComparison.Ordinal) ? dataLine[1..] : dataLine).Append("\r\n");
                        }

                        Messages.Enqueue((to ?? string.Empty, Decode(data.ToString())));
                        await writer.WriteLineAsync("250 diterima");
                    }
                    else if (command == "QUIT")
                    {
                        await writer.WriteLineAsync("221 selesai");
                        return;
                    }
                    else
                    {
                        await writer.WriteLineAsync("250 OK");
                    }
                }
            }
        }

        /// <summary>Isi teks dari pesan MIME satu bagian (base64 atau quoted-printable).</summary>
        private static string Decode(string raw)
        {
            var split = raw.IndexOf("\r\n\r\n", StringComparison.Ordinal);
            var headers = split < 0 ? string.Empty : raw[..split];
            var body = split < 0 ? raw : raw[(split + 4)..];
            if (headers.Contains("Content-Transfer-Encoding: base64", StringComparison.OrdinalIgnoreCase))
            {
                return Encoding.UTF8.GetString(Convert.FromBase64String(string.Concat(body.Split("\r\n"))));
            }

            if (headers.Contains("Content-Transfer-Encoding: quoted-printable", StringComparison.OrdinalIgnoreCase))
            {
                var joined = body.Replace("=\r\n", string.Empty);
                var bytes = new List<byte>();
                for (var i = 0; i < joined.Length; i++)
                {
                    if (joined[i] == '=' && i + 2 < joined.Length)
                    {
                        bytes.Add(Convert.ToByte(joined.Substring(i + 1, 2), 16));
                        i += 2;
                    }
                    else
                    {
                        bytes.AddRange(Encoding.UTF8.GetBytes(joined[i].ToString()));
                    }
                }

                return Encoding.UTF8.GetString(bytes.ToArray());
            }

            return body;
        }

        public void Dispose()
        {
            _stop.Cancel();
            _listener.Stop();
            _stop.Dispose();
        }
    }

    // ------------------------------------------------------------------
    // Perangkat uji
    // ------------------------------------------------------------------

    private sealed class Host : IDisposable
    {
        public Host(TestDatabase db, FakeSmtpServer? smtp, string baseUrl = BaseUrl, bool smtpEnabled = true, IInterceptor? interceptor = null)
        {
            Db = db;
            Smtp = smtp;
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["CustomerRelationshipManagement:Scheduler:Enabled"] = "true",
                    ["CustomerRelationshipManagement:Scheduler:ReadOverlapMinutes"] = "10",
                    ["CustomerRelationshipManagement:Survey:PublicSurveyBaseUrl"] = baseUrl,
                    ["Email:Smtp:Enabled"] = smtpEnabled ? "true" : "false",
                    ["Email:Smtp:Host"] = "127.0.0.1",
                    ["Email:Smtp:Port"] = (smtp?.Port ?? 1).ToString(),
                    ["Email:Smtp:EnableSsl"] = "false",
                    ["Email:Smtp:FromAddress"] = "crm@rs.test",
                    ["Email:Smtp:TimeoutSeconds"] = "5"
                })
                .Build();
            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddLogging(b => b.AddProvider(Logs));
            services.AddScoped(_ => db.CreateContext(interceptor: interceptor));
            services.AddScoped<IHrdNotificationService>(sp => CrmTestData.NotificationService(sp.GetRequiredService<ApplicationDbContext>()));
            services.Configure<SmtpEmailOptions>(configuration.GetSection(SmtpEmailOptions.SectionName));
            services.AddScoped<SmtpEmailSender>();
            services.AddCustomerRelationshipManagement(configuration);
            Provider = services.BuildServiceProvider();
        }

        public TestDatabase Db { get; }
        public FakeSmtpServer? Smtp { get; }
        public Be104SchedulerTests.CapturingLoggerProvider Logs { get; } = new();
        public ServiceProvider Provider { get; }
        public CrmSchedulerRunner Runner => Provider.GetRequiredService<CrmSchedulerRunner>();

        /// <summary>Satu putaran; langkah undangan wajib Succeeded (atau Initialized di putaran pertama). Mengembalikan ringkasannya.</summary>
        public async Task<string> RoundAsync(DateTime nowUtc)
        {
            var result = await Runner.RunRoundAsync(nowUtc);
            Assert.Equal(CrmSchedulerRoundOutcome.Completed, result.Outcome);
            var step = Assert.Single(result.Steps, x => x.JobName == CrmSurveyInvitationStep.StepJobName);
            Assert.True(
                step.Outcome is CrmSchedulerStepOutcome.Succeeded or CrmSchedulerStepOutcome.Initialized,
                $"Langkah undangan {step.Outcome}: {step.Summary}");
            return step.Summary ?? string.Empty;
        }

        public void Dispose() => Provider.Dispose();
    }

    private static async Task<TestDatabase> CreateDbAsync()
    {
        var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        await CrmMasterDataSeeder.SeedAsync(ctx, NullLogger.Instance);
        await EnforceUniqueIndexesAsync(db);
        return db;
    }

    /// <summary>Index unik tersaring undangan seperti di migration (dilepas <c>ModelUjiSqlite</c>).</summary>
    private static async Task EnforceUniqueIndexesAsync(TestDatabase db)
    {
        using var ctx = db.CreateContext();
        foreach (var (name, column) in new[] { ("IX_CrmSurveyInvitation_EncounterId", "EncounterId"), ("IX_CrmSurveyInvitation_InpatientEpisodeId", "InpatientEpisodeId") })
        {
            await ctx.Database.ExecuteSqlRawAsync($"DROP INDEX IF EXISTS \"{name}\";");
            await ctx.Database.ExecuteSqlRawAsync(
                $"CREATE UNIQUE INDEX \"{name}\" ON \"CrmSurveyInvitation\" (\"{column}\") WHERE \"{column}\" IS NOT NULL;");
        }
    }

    private static async Task<Guid> UnitAsync(TestDatabase db, string name)
    {
        using var ctx = db.CreateContext();
        var n = Interlocked.Increment(ref _counter);
        var unit = new MstServiceUnit { ServiceUnitCode = $"SU-UJI-{n:D4}", ServiceUnitName = name };
        ctx.MstServiceUnits.Add(unit);
        await ctx.SaveChangesAsync();
        return unit.Id;
    }

    private static async Task<Guid> PatientAsync(TestDatabase db, string? email = PatientEmail, Action<MstPatientAdjust>? adjust = null)
    {
        using var ctx = db.CreateContext();
        var patient = await CrmTestData.AddPatientAsync(ctx, p =>
        {
            p.Email = email;
            var a = new MstPatientAdjust();
            adjust?.Invoke(a);
            p.IsDeceased = a.IsDeceased;
            p.IsActive = a.IsActive;
            p.MergedToPatientId = a.MergedTo;
        });
        return patient.Id;
    }

    private sealed class MstPatientAdjust
    {
        public bool IsDeceased { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid? MergedTo { get; set; }
    }

    private static async Task ProfileAsync(TestDatabase db, Guid patientId, bool doNotContact = false, bool anonymized = false)
    {
        using var ctx = db.CreateContext();
        var profile = await ctx.CrmContactProfiles.FirstOrDefaultAsync(x => x.PatientId == patientId);
        if (profile is null)
        {
            profile = new CrmContactProfile { SubjectType = CrmSubjectType.Patient, PatientId = patientId, CreateDateTime = Activation };
            ctx.CrmContactProfiles.Add(profile);
        }

        profile.IsDoNotContact = doNotContact;
        profile.IsAnonymized = anonymized;
        await ctx.SaveChangesAsync();
    }

    private static async Task<Guid> EncounterAsync(
        TestDatabase db,
        Guid patientId,
        Guid unitId,
        EncounterType type,
        EncounterStatus status,
        DateTime? completedAt,
        Guid? sourceEncounterId = null,
        Guid? doctorId = null)
    {
        using var ctx = db.CreateContext();
        var n = Interlocked.Increment(ref _counter);
        var registeredAt = (completedAt ?? Activation).AddHours(-1);
        var encounter = new RegPatientEncounter
        {
            EncounterNumber = $"ENC-UJI-{n:D5}",
            PatientId = patientId,
            ServiceUnitId = unitId,
            DoctorId = doctorId,
            EncounterType = type,
            EncounterStatus = status,
            EncounterDate = registeredAt,
            RegisteredAt = registeredAt,
            CompletedAt = completedAt,
            SourceEncounterId = sourceEncounterId,
            CreateDateTime = registeredAt
        };
        ctx.RegPatientEncounters.Add(encounter);
        await ctx.SaveChangesAsync();
        return encounter.Id;
    }

    private static async Task<Guid> EpisodeAsync(
        TestDatabase db,
        Guid encounterId,
        Guid patientId,
        Guid unitId,
        DateTime? leftAt,
        InpDischargeType dischargeType,
        InpEpisodeStatus status = InpEpisodeStatus.Closed)
    {
        using var ctx = db.CreateContext();
        var n = Interlocked.Increment(ref _counter);
        var episode = new InpEpisode
        {
            EpisodeNumber = $"EPS-UJI-{n:D5}",
            EncounterId = encounterId,
            PatientId = patientId,
            ServiceUnitId = unitId,
            PatientClassId = Guid.NewGuid(),
            EpisodeStatus = status,
            AdmittedAt = (leftAt ?? Activation).AddDays(-2),
            PhysicallyLeftAt = leftAt,
            DischargeType = dischargeType,
            CreateDateTime = Activation
        };
        ctx.InpEpisodes.Add(episode);
        await ctx.SaveChangesAsync();
        return episode.Id;
    }

    private static async Task<List<CrmSurveyInvitation>> InvitationsAsync(TestDatabase db)
    {
        using var ctx = db.CreateContext();
        return await ctx.CrmSurveyInvitations.AsNoTracking().ToListAsync();
    }

    private static async Task<List<CrmEmailAttempt>> AttemptsAsync(TestDatabase db)
    {
        using var ctx = db.CreateContext();
        return await ctx.CrmEmailAttempts.AsNoTracking().OrderBy(x => x.AttemptedAt).ToListAsync();
    }

    private static DateTime Utc(DateTime value) => CrmTime.ToUtc(value);

    // ------------------------------------------------------------------
    // AT-129 / G-05: jadwal kirim dan masa berlaku (unit)
    // ------------------------------------------------------------------

    [Fact]
    public void AT129_selesai_1930_dikirim_0800_esok_dan_tautan_berlaku_7_hari()
    {
        var schedule = CrmSurveySchedule.From(new MstCrmSetting());

        Assert.Equal(Wib(15, 8, 0), schedule.ScheduledSendAt(Wib(14, 19, 30)));
        Assert.Equal(Wib(21, 19, 30), schedule.ExpiresAt(Wib(14, 19, 30)));

        // Di dalam jendela: selesai + 60 menit apa adanya; batas akhir 20.00 masih di dalam jendela.
        Assert.Equal(Wib(14, 11, 0), schedule.ScheduledSendAt(Wib(14, 10, 0)));
        Assert.Equal(Wib(14, 20, 0), schedule.ScheduledSendAt(Wib(14, 19, 0)));
        Assert.Equal(Wib(15, 8, 0), schedule.ScheduledSendAt(Wib(14, 19, 1)));

        // Sebelum jendela: 08.00 hari itu; lewat tengah malam: 08.00 hari tanggal kirimnya.
        Assert.Equal(Wib(14, 8, 0), schedule.ScheduledSendAt(Wib(14, 5, 0)));
        Assert.Equal(Wib(15, 8, 0), schedule.ScheduledSendAt(Wib(14, 23, 30)));

        Assert.True(schedule.IsWithinSendWindow(Wib(14, 8, 0)));
        Assert.True(schedule.IsWithinSendWindow(Wib(14, 20, 0)));
        Assert.False(schedule.IsWithinSendWindow(Wib(14, 20, 1)));
        Assert.False(schedule.IsWithinSendWindow(Wib(14, 7, 59)));

        // Pengaturan diikuti; jendela tidak sah jatuh ke jendela bawaan.
        var custom = CrmSurveySchedule.From(new MstCrmSetting
        {
            SurveySendDelayMinutes = 0,
            SurveyLinkValidityDays = 3,
            SurveySendWindowStart = new TimeOnly(9, 0),
            SurveySendWindowEnd = new TimeOnly(17, 0)
        });
        Assert.Equal(Wib(14, 9, 0), custom.ScheduledSendAt(Wib(14, 8, 30)));
        Assert.Equal(Wib(15, 9, 0), custom.ScheduledSendAt(Wib(14, 17, 30)));
        Assert.Equal(Wib(17, 8, 30), custom.ExpiresAt(Wib(14, 8, 30)));

        var invalid = CrmSurveySchedule.From(new MstCrmSetting
        {
            SurveySendWindowStart = new TimeOnly(20, 0),
            SurveySendWindowEnd = new TimeOnly(8, 0)
        });
        Assert.Equal(new TimeOnly(8, 0), invalid.WindowStart);
        Assert.Equal(new TimeOnly(20, 0), invalid.WindowEnd);
    }

    [Fact]
    public async Task AT129_rawat_jalan_selesai_1930_terbentuk_dengan_jadwal_0800_esok_dan_terkirim_baru_pukul_0800()
    {
        using var db = await CreateDbAsync();
        using var smtp = new FakeSmtpServer();
        using var host = new Host(db, smtp);
        await host.RoundAsync(Activation);

        var unit = await UnitAsync(db, "Poli Anak");
        var patient = await PatientAsync(db);
        var doctor = Guid.NewGuid();
        var encounter = await EncounterAsync(db, patient, unit, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 19, 30), doctorId: doctor);

        await host.RoundAsync(Wib(14, 19, 35));
        var invitation = Assert.Single(await InvitationsAsync(db));
        Assert.Equal(CrmArrivalType.Outpatient, invitation.ArrivalType);
        Assert.Equal(encounter, invitation.EncounterId);
        Assert.Null(invitation.InpatientEpisodeId);
        Assert.Equal(patient, invitation.PatientId);
        Assert.Equal(unit, invitation.ServiceUnitId);
        Assert.Equal(doctor, invitation.DoctorId);
        Assert.Equal(QuestionnaireRj, invitation.QuestionnaireId);
        Assert.Equal(Wib(14, 19, 30), Utc(invitation.ArrivalCompletedAt));
        Assert.Equal(Wib(15, 8, 0), Utc(invitation.ScheduledSendAt));
        Assert.Equal(Wib(21, 19, 30), Utc(invitation.ExpiresAt));
        Assert.Equal(CrmSurveyInvitationStatus.Pending, invitation.Status);
        Assert.Matches("^[0-9a-f]{64}$", invitation.TokenHash);

        // Malam dan dini hari: belum jatuh tempo, tidak ada percobaan.
        await host.RoundAsync(Wib(14, 23, 0));
        await host.RoundAsync(Wib(15, 7, 55));
        Assert.Empty(await AttemptsAsync(db));
        Assert.Empty(smtp.Messages);

        await host.RoundAsync(Wib(15, 8, 0));
        var sent = Assert.Single(await InvitationsAsync(db));
        Assert.Equal(CrmSurveyInvitationStatus.Sent, sent.Status);
        Assert.Equal(Wib(15, 8, 0), Utc(sent.SentAt!.Value));
        Assert.Single(smtp.Messages);
    }

    // ------------------------------------------------------------------
    // AT-112: IGD lanjut rawat inap
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT112_IGD_lanjut_rawat_inap_tidak_diundang_dan_undangan_rawat_inap_terbentuk_saat_pulang()
    {
        using var db = await CreateDbAsync();
        using var smtp = new FakeSmtpServer();
        using var host = new Host(db, smtp);
        await host.RoundAsync(Activation);

        var igd = await UnitAsync(db, "IGD");
        var bangsal = await UnitAsync(db, "Bangsal Melati");
        var transferred = await PatientAsync(db);
        var wentHome = await PatientAsync(db);

        var igdA = await EncounterAsync(db, transferred, igd, EncounterType.Emergency, EncounterStatus.Completed, Wib(14, 9, 0));
        var igdB = await EncounterAsync(db, wentHome, igd, EncounterType.Emergency, EncounterStatus.Completed, Wib(14, 9, 0));

        // Jeda kirim belum lewat: IGD belum dinilai sama sekali, sehingga transfer yang terbentuk kemudian masih terlihat.
        var early = await host.RoundAsync(Wib(14, 9, 5));
        Assert.Empty(await InvitationsAsync(db));
        Assert.Contains("dibentuk 0", early);

        // Kunjungan rawat inap hasil transfer terbentuk 10 menit kemudian.
        var admission = await EncounterAsync(db, transferred, bangsal, EncounterType.Inpatient, EncounterStatus.Registered, null, sourceEncounterId: igdA);
        await host.RoundAsync(Wib(14, 9, 15));
        Assert.Empty(await InvitationsAsync(db));

        // Sesudah 10.00 (selesai + 60 menit): IGD pulang diundang walau di luar jendela baca biasa; IGD transfer tidak.
        var due = await host.RoundAsync(Wib(14, 10, 5));
        var igdInvitation = Assert.Single(await InvitationsAsync(db));
        Assert.Equal(igdB, igdInvitation.EncounterId);
        Assert.Equal(CrmArrivalType.Emergency, igdInvitation.ArrivalType);
        Assert.Equal(QuestionnaireIgd, igdInvitation.QuestionnaireId);
        Assert.Contains("IGD lanjut rawat inap 1", due);

        // Pasien transfer pulang dari rawat inap Rabu 11.00 atas persetujuan dokter.
        var episode = await EpisodeAsync(db, admission, transferred, bangsal, Wib(16, 11, 0), InpDischargeType.DoctorApproved);
        await host.RoundAsync(Wib(16, 11, 5));

        var all = await InvitationsAsync(db);
        Assert.Equal(2, all.Count);
        Assert.DoesNotContain(all, x => x.EncounterId == igdA);
        var inpatient = Assert.Single(all, x => x.ArrivalType == CrmArrivalType.Inpatient);
        Assert.Equal(episode, inpatient.InpatientEpisodeId);
        Assert.Null(inpatient.EncounterId);
        Assert.Equal(transferred, inpatient.PatientId);
        Assert.Equal(bangsal, inpatient.ServiceUnitId);
        Assert.Equal((int)InpDischargeType.DoctorApproved, inpatient.DischargeType);
        Assert.Equal(QuestionnaireRi, inpatient.QuestionnaireId);
        Assert.Equal(Wib(16, 12, 0), Utc(inpatient.ScheduledSendAt));
        Assert.Equal(Wib(23, 11, 0), Utc(inpatient.ExpiresAt));
    }

    // ------------------------------------------------------------------
    // AT-113 / AT-114: pengecualian dan MCU
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT113_AT114_Telemedicine_Batal_Tidak_Hadir_tidak_diundang_MCU_diundang_dengan_kuesioner_MCU()
    {
        using var db = await CreateDbAsync();
        using var host = new Host(db, smtp: null, baseUrl: string.Empty);
        await host.RoundAsync(Activation);

        var poli = await UnitAsync(db, "Poli Dalam");
        var mcu = await UnitAsync(db, "Klinik MCU");
        var patient = await PatientAsync(db);
        var done = Wib(14, 10, 0);

        await EncounterAsync(db, patient, poli, EncounterType.Telemedicine, EncounterStatus.Completed, done);
        await EncounterAsync(db, patient, poli, EncounterType.Outpatient, EncounterStatus.Cancelled, done);
        await EncounterAsync(db, patient, poli, EncounterType.Outpatient, EncounterStatus.NoShow, done);
        await EncounterAsync(db, patient, poli, EncounterType.Outpatient, EncounterStatus.ConsultationCompleted, done);
        await EncounterAsync(db, patient, poli, EncounterType.Outpatient, EncounterStatus.Completed, completedAt: null);
        // Kunjungan berjenis rawat inap dibaca lewat episode, tidak pernah sebagai kunjungan.
        await EncounterAsync(db, patient, poli, EncounterType.Inpatient, EncounterStatus.Completed, done);

        await host.RoundAsync(Wib(14, 10, 5));
        Assert.Empty(await InvitationsAsync(db));

        var checkup = await EncounterAsync(db, patient, mcu, EncounterType.MedicalCheckup, EncounterStatus.Completed, Wib(14, 10, 10));
        var summary = await host.RoundAsync(Wib(14, 10, 15));

        var invitation = Assert.Single(await InvitationsAsync(db));
        Assert.Equal(checkup, invitation.EncounterId);
        Assert.Equal(CrmArrivalType.MedicalCheckup, invitation.ArrivalType);
        Assert.Equal(QuestionnaireMcu, invitation.QuestionnaireId);
        Assert.Contains("dibentuk 1", summary);
    }

    // ------------------------------------------------------------------
    // AT-115 / FR-CRM-171: subjek yang tidak boleh dihubungi
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT115_pasien_meninggal_Jangan_dihubungi_dianonimkan_digabung_tidak_diundang_tanpa_email_tetap_diundang()
    {
        using var db = await CreateDbAsync();
        using var host = new Host(db, smtp: null, baseUrl: string.Empty);
        await host.RoundAsync(Activation);

        var poli = await UnitAsync(db, "Poli Saraf");
        var deceased = await PatientAsync(db, adjust: a => a.IsDeceased = true);
        var doNotContact = await PatientAsync(db);
        await ProfileAsync(db, doNotContact, doNotContact: true);
        var anonymized = await PatientAsync(db);
        await ProfileAsync(db, anonymized, anonymized: true);
        var merged = await PatientAsync(db, adjust: a => a.MergedTo = Guid.NewGuid());
        var noEmail = await PatientAsync(db, email: null);

        foreach (var patient in new[] { deceased, doNotContact, anonymized, merged, noEmail })
        {
            await EncounterAsync(db, patient, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 10, 0));
        }

        var summary = await host.RoundAsync(Wib(14, 10, 5));

        var invitation = Assert.Single(await InvitationsAsync(db));
        Assert.Equal(noEmail, invitation.PatientId);
        Assert.Equal(CrmSurveyInvitationStatus.Pending, invitation.Status);
        Assert.Contains("dibentuk 1, tidak layak 4", summary);
    }

    // ------------------------------------------------------------------
    // AT-116 (bagian BE-CRM-121): cara pulang Unknown
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT116_rawat_inap_cara_pulang_Unknown_tidak_diundang_episode_batal_dan_belum_pulang_tidak_dibaca()
    {
        using var db = await CreateDbAsync();
        using var host = new Host(db, smtp: null, baseUrl: string.Empty);
        await host.RoundAsync(Activation);

        var bangsal = await UnitAsync(db, "Bangsal Mawar");
        var patient = await PatientAsync(db);
        var left = Wib(14, 11, 0);

        // Setiap episode punya kunjungan rawat inap sendiri (relasi wajib, seperti di PostgreSQL).
        async Task<Guid> Admission() =>
            await EncounterAsync(db, patient, bangsal, EncounterType.Inpatient, EncounterStatus.Registered, null);

        await EpisodeAsync(db, await Admission(), patient, bangsal, left, InpDischargeType.Unknown);
        await EpisodeAsync(db, await Admission(), patient, bangsal, left, InpDischargeType.DoctorApproved, InpEpisodeStatus.Cancelled);
        await EpisodeAsync(db, await Admission(), patient, bangsal, leftAt: null, InpDischargeType.DoctorApproved, InpEpisodeStatus.Admitted);
        var aps = await EpisodeAsync(db, await Admission(), patient, bangsal, left, InpDischargeType.AgainstMedicalAdvice);
        var referred = await EpisodeAsync(db, await Admission(), patient, bangsal, left, InpDischargeType.Referred);

        var summary = await host.RoundAsync(Wib(14, 11, 5));

        var invitations = await InvitationsAsync(db);
        Assert.Equal(2, invitations.Count);
        Assert.Equal(new[] { aps, referred }.OrderBy(x => x), invitations.Select(x => x.InpatientEpisodeId!.Value).OrderBy(x => x));
        Assert.Contains("cara pulang belum diisi 1", summary);
    }

    // ------------------------------------------------------------------
    // Satu kedatangan satu undangan: putaran ulang, putaran gagal, index unik
    // ------------------------------------------------------------------

    /// <summary>Menggagalkan penyimpanan undangan baru sekali, meniru basis data putus di tengah putaran.</summary>
    private sealed class FailFirstInvitationSave : SaveChangesInterceptor
    {
        public int Thrown;

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (eventData.Context!.ChangeTracker.Entries<CrmSurveyInvitation>().Any(x => x.State == EntityState.Added)
                && Interlocked.Exchange(ref Thrown, 1) == 0)
            {
                throw new InvalidOperationException("basis data putus");
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }

    [Fact]
    public async Task Satu_kedatangan_satu_undangan_walau_putaran_berulang_dan_putaran_gagal_tidak_memajukan_checkpoint()
    {
        using var db = await CreateDbAsync();
        var failOnce = new FailFirstInvitationSave();
        using var host = new Host(db, smtp: null, baseUrl: string.Empty, interceptor: failOnce);
        await host.RoundAsync(Wib(14, 8, 0));

        var poli = await UnitAsync(db, "Poli Mata");
        var patient = await PatientAsync(db);
        var encounter = await EncounterAsync(db, patient, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 8, 30));

        // Putaran 09.00 gagal menyimpan: checkpoint tetap 08.00.
        var failed = await host.Runner.RunRoundAsync(Wib(14, 9, 0));
        var failedStep = Assert.Single(failed.Steps, x => x.JobName == CrmSurveyInvitationStep.StepJobName);
        Assert.Equal(CrmSchedulerStepOutcome.Failed, failedStep.Outcome);
        Assert.Empty(await InvitationsAsync(db));
        using (var ctx = db.CreateContext())
        {
            var checkpoint = await ctx.CrmJobCheckpoints.AsNoTracking().SingleAsync(x => x.JobName == CrmSurveyInvitationStep.StepJobName);
            Assert.Equal(Wib(14, 8, 0), Utc(checkpoint.LastProcessedAt!.Value));
        }

        // Putaran 10.00 membaca sejak 07.50 (bila checkpoint maju ke 09.00, 08.30 terlewat).
        await host.RoundAsync(Wib(14, 10, 0));
        var invitation = Assert.Single(await InvitationsAsync(db));
        Assert.Equal(encounter, invitation.EncounterId);

        // Putaran berulang dengan tumpang-tindih dan pemanggilan ulang jendela yang sama: tetap satu.
        await host.RoundAsync(Wib(14, 10, 5));
        await host.RoundAsync(Wib(14, 10, 5));
        using (var scope = host.Provider.CreateScope())
        {
            var service = scope.ServiceProvider.GetRequiredService<CrmSurveyInvitationService>();
            await service.RunAsync(Wib(14, 7, 0), Wib(14, 7, 0), Wib(14, 10, 10));
            await service.RunAsync(Wib(14, 7, 0), Wib(14, 7, 0), Wib(14, 10, 10));
        }

        Assert.Single(await InvitationsAsync(db));

        // Index unik menahan baris kedua untuk kedatangan yang sama.
        using (var ctx = db.CreateContext())
        {
            ctx.CrmSurveyInvitations.Add(new CrmSurveyInvitation
            {
                ArrivalType = CrmArrivalType.Outpatient,
                EncounterId = encounter,
                PatientId = patient,
                ServiceUnitId = poli,
                ArrivalCompletedAt = Wib(14, 8, 30),
                QuestionnaireId = QuestionnaireRj,
                TokenHash = CrmSurveyInvitationService.HashToken(CrmSurveyInvitationService.NewToken()),
                ScheduledSendAt = Wib(14, 9, 30),
                ExpiresAt = Wib(21, 8, 30)
            });
            await Assert.ThrowsAsync<DbUpdateException>(() => ctx.SaveChangesAsync());
        }
    }

    [Fact]
    public async Task Kedatangan_tanpa_kuesioner_aktif_tidak_dibentuk_dan_tercatat_di_ringkasan_serta_log()
    {
        using var db = await CreateDbAsync();
        using (var ctx = db.CreateContext())
        {
            var rj = await ctx.CrmSurveyQuestionnaires.SingleAsync(x => x.Id == QuestionnaireRj);
            rj.Status = CrmQuestionnaireStatus.Superseded;
            await ctx.SaveChangesAsync();
        }

        using var host = new Host(db, smtp: null, baseUrl: string.Empty);
        await host.RoundAsync(Activation);
        var poli = await UnitAsync(db, "Poli Kulit");
        var patient = await PatientAsync(db);
        await EncounterAsync(db, patient, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 10, 0));
        await EncounterAsync(db, patient, poli, EncounterType.MedicalCheckup, EncounterStatus.Completed, Wib(14, 10, 0));

        var summary = await host.RoundAsync(Wib(14, 10, 5));

        Assert.Equal(CrmArrivalType.MedicalCheckup, Assert.Single(await InvitationsAsync(db)).ArrivalType);
        Assert.Contains("tanpa kuesioner aktif 1", summary);
        Assert.Contains(host.Logs.Entries, x => x.Level == LogLevel.Warning && x.Message.Contains("belum ada kuesioner Aktif"));
    }

    // ------------------------------------------------------------------
    // Kirim email (INT-15, DSN-CRM-19)
    // ------------------------------------------------------------------

    [Fact]
    public async Task Email_terkirim_sekali_dengan_token_yang_hashnya_tersimpan_tanpa_nama_pasien()
    {
        using var db = await CreateDbAsync();
        using var smtp = new FakeSmtpServer();
        using var host = new Host(db, smtp);
        await host.RoundAsync(Activation);

        var poli = await UnitAsync(db, "Poli Anak");
        var patient = await PatientAsync(db);
        string patientName, mrn;
        using (var ctx = db.CreateContext())
        {
            var row = await ctx.MstPatients.AsNoTracking().SingleAsync(x => x.Id == patient);
            (patientName, mrn) = (row.FullName, row.MedicalRecordNumber);
        }

        await EncounterAsync(db, patient, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 10, 0));
        await host.RoundAsync(Wib(14, 10, 30));
        var formed = Assert.Single(await InvitationsAsync(db));
        Assert.Empty(smtp.Messages);

        await host.RoundAsync(Wib(14, 11, 5));
        await host.RoundAsync(Wib(14, 11, 10));

        var message = Assert.Single(smtp.Messages);
        Assert.Equal(PatientEmail, message.To);
        Assert.Contains("Poli Anak", message.Body);
        Assert.DoesNotContain(patientName, message.Body);
        Assert.DoesNotContain(mrn, message.Body);
        var token = Regex.Match(message.Body, Regex.Escape(BaseUrl) + "/([A-Za-z0-9_-]{43})").Groups[1].Value;
        Assert.NotEmpty(token);

        var sent = Assert.Single(await InvitationsAsync(db));
        Assert.Equal(CrmSurveyInvitationStatus.Sent, sent.Status);
        Assert.Equal(Wib(14, 11, 5), Utc(sent.SentAt!.Value));
        Assert.Equal(CrmSurveyInvitationService.HashToken(token), sent.TokenHash);
        Assert.NotEqual(formed.TokenHash, sent.TokenHash);
        Assert.NotEqual(formed.RowVersion, sent.RowVersion);
        Assert.DoesNotContain(token, string.Join("\n", host.Logs.Entries.Select(x => x.Message)));

        var attempt = Assert.Single(await AttemptsAsync(db));
        Assert.Equal(CrmEmailSourceType.SurveyInvitation, attempt.SourceType);
        Assert.Equal(sent.Id, attempt.SourceId);
        Assert.Equal(CrmEmailAttemptOutcome.Sent, attempt.Outcome);
    }

    [Fact]
    public async Task Email_hanya_dikirim_di_dalam_jendela_kirim()
    {
        using var db = await CreateDbAsync();
        using var smtp = new FakeSmtpServer();
        using var host = new Host(db, smtp);
        await host.RoundAsync(Activation);

        var poli = await UnitAsync(db, "Poli Gigi");
        var patient = await PatientAsync(db);
        await EncounterAsync(db, patient, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 18, 55));

        await host.RoundAsync(Wib(14, 19, 50));
        Assert.Equal(Wib(14, 19, 55), Utc(Assert.Single(await InvitationsAsync(db)).ScheduledSendAt));

        // Jatuh tempo 19.55, tetapi putaran berikutnya 20.10 sudah di luar jendela.
        await host.RoundAsync(Wib(14, 20, 10));
        Assert.Empty(smtp.Messages);
        Assert.Empty(await AttemptsAsync(db));
        Assert.Equal(CrmSurveyInvitationStatus.Pending, Assert.Single(await InvitationsAsync(db)).Status);

        await host.RoundAsync(Wib(15, 8, 0));
        Assert.Single(smtp.Messages);
        Assert.Equal(CrmSurveyInvitationStatus.Sent, Assert.Single(await InvitationsAsync(db)).Status);
    }

    [Fact]
    public async Task Email_gagal_tetap_Menunggu_dicoba_ulang_paling_banyak_tiga_kali()
    {
        using var db = await CreateDbAsync();
        using var smtp = new FakeSmtpServer { Reject = true };
        using var host = new Host(db, smtp);
        await host.RoundAsync(Activation);

        var poli = await UnitAsync(db, "Poli THT");
        var withEmail = await PatientAsync(db);
        var withoutEmail = await PatientAsync(db, email: null);
        await EncounterAsync(db, withEmail, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 9, 0));
        await EncounterAsync(db, withoutEmail, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 9, 0));
        await host.RoundAsync(Wib(14, 9, 30));

        var first = await host.RoundAsync(Wib(14, 10, 5));
        Assert.Contains("gagal 2", first);
        for (var minute = 10; minute <= 25; minute += 5)
        {
            await host.RoundAsync(Wib(14, 10, minute));
        }

        var invitations = await InvitationsAsync(db);
        Assert.All(invitations, x => Assert.Equal(CrmSurveyInvitationStatus.Pending, x.Status));
        var attempts = await AttemptsAsync(db);
        Assert.Equal(6, attempts.Count);
        Assert.All(attempts, x => Assert.Equal(CrmEmailAttemptOutcome.Failed, x.Outcome));

        var byInvitation = attempts.GroupBy(x => x.SourceId).ToDictionary(g => g.Key, g => g.ToList());
        var sendFailures = byInvitation[invitations.Single(x => x.PatientId == withEmail).Id];
        var noAddress = byInvitation[invitations.Single(x => x.PatientId == withoutEmail).Id];
        Assert.Equal(3, sendFailures.Count);
        Assert.All(sendFailures, x => Assert.Equal(CrmEmailDispatcher.FailureSend, x.FailureCategory));
        Assert.Equal(3, noAddress.Count);
        Assert.All(noAddress, x => Assert.Equal(CrmEmailDispatcher.FailureNoAddress, x.FailureCategory));
        Assert.Equal(3, smtp.DataCommands);
    }

    [Fact]
    public async Task Email_dimatikan_tidak_dicoba_ulang_dan_alamat_halaman_kosong_tidak_menghabiskan_percobaan()
    {
        using var db = await CreateDbAsync();
        using (var noLink = new Host(db, smtp: null, baseUrl: "  "))
        {
            await noLink.RoundAsync(Activation);
            var poli = await UnitAsync(db, "Poli Jantung");
            var patient = await PatientAsync(db);
            await EncounterAsync(db, patient, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 9, 0));

            var summary = await noLink.RoundAsync(Wib(14, 10, 5));
            Assert.Contains("alamat halaman survei belum diatur", summary);
            Assert.Empty(await AttemptsAsync(db));
            Assert.Equal(CrmSurveyInvitationStatus.Pending, Assert.Single(await InvitationsAsync(db)).Status);
        }

        using (var disabled = new Host(db, smtp: null, smtpEnabled: false))
        {
            var summary = await disabled.RoundAsync(Wib(14, 10, 10));
            Assert.Contains("email dimatikan 1", summary);
            await disabled.RoundAsync(Wib(14, 10, 15));
            await disabled.RoundAsync(Wib(14, 10, 20));
        }

        var attempt = Assert.Single(await AttemptsAsync(db));
        Assert.Equal(CrmEmailAttemptOutcome.EmailDisabled, attempt.Outcome);
        Assert.Equal(CrmSurveyInvitationStatus.Pending, Assert.Single(await InvitationsAsync(db)).Status);
    }

    // ------------------------------------------------------------------
    // Batal dan kedaluwarsa
    // ------------------------------------------------------------------

    [Fact]
    public async Task Jangan_dihubungi_dan_meninggal_membatalkan_undangan_Menunggu_dan_Terkirim_Diisi_tidak_berubah()
    {
        using var db = await CreateDbAsync();
        using var smtp = new FakeSmtpServer();
        using var host = new Host(db, smtp);
        await host.RoundAsync(Activation);

        var poli = await UnitAsync(db, "Poli Paru");
        var flagged = await PatientAsync(db);
        var dies = await PatientAsync(db);
        var sentEncounter = await EncounterAsync(db, flagged, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 8, 0));
        var completedEncounter = await EncounterAsync(db, flagged, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 8, 0));
        await EncounterAsync(db, dies, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 8, 0));
        await host.RoundAsync(Wib(14, 9, 5));
        Assert.Equal(3, smtp.Messages.Count);

        var pendingEncounter = await EncounterAsync(db, flagged, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 9, 30));
        await host.RoundAsync(Wib(14, 9, 35));

        using (var ctx = db.CreateContext())
        {
            var done = await ctx.CrmSurveyInvitations.SingleAsync(x => x.EncounterId == completedEncounter);
            done.Status = CrmSurveyInvitationStatus.Completed;
            done.CompletedAt = Wib(14, 9, 40);
            await ctx.SaveChangesAsync();
            var patient = await ctx.MstPatients.SingleAsync(x => x.Id == dies);
            patient.IsDeceased = true;
            await ctx.SaveChangesAsync();
        }

        await ProfileAsync(db, flagged, doNotContact: true);
        var summary = await host.RoundAsync(Wib(14, 9, 45));
        Assert.Contains("dibatalkan 3", summary);

        var invitations = await InvitationsAsync(db);
        var sent = invitations.Single(x => x.EncounterId == sentEncounter);
        Assert.Equal(CrmSurveyInvitationStatus.Cancelled, sent.Status);
        Assert.Equal(CrmContactBlockReason.DoNotContact, sent.CancelReason);
        var pending = invitations.Single(x => x.EncounterId == pendingEncounter);
        Assert.Equal(CrmSurveyInvitationStatus.Cancelled, pending.Status);
        Assert.Equal(CrmContactBlockReason.DoNotContact, pending.CancelReason);
        var deceased = invitations.Single(x => x.PatientId == dies);
        Assert.Equal(CrmSurveyInvitationStatus.Cancelled, deceased.Status);
        Assert.Equal(CrmContactBlockReason.Deceased, deceased.CancelReason);
        var completed = invitations.Single(x => x.EncounterId == completedEncounter);
        Assert.Equal(CrmSurveyInvitationStatus.Completed, completed.Status);
        Assert.Null(completed.CancelReason);

        // Yang dibatalkan tidak pernah dikirim lagi.
        await host.RoundAsync(Wib(14, 10, 35));
        Assert.Equal(3, smtp.Messages.Count);
    }

    [Fact]
    public async Task Menunggu_dan_Terkirim_kedaluwarsa_sesudah_ExpiresAt_Diisi_tidak_berubah()
    {
        using var db = await CreateDbAsync();
        using var smtp = new FakeSmtpServer();
        using var host = new Host(db, smtp);
        await host.RoundAsync(Activation);

        var poli = await UnitAsync(db, "Poli Bedah");
        var withEmail = await PatientAsync(db);
        var noEmail = await PatientAsync(db, email: null);
        var sentEncounter = await EncounterAsync(db, withEmail, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 8, 0));
        var completedEncounter = await EncounterAsync(db, withEmail, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 8, 0));
        await EncounterAsync(db, noEmail, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 8, 0));
        await host.RoundAsync(Wib(14, 9, 5));

        using (var ctx = db.CreateContext())
        {
            var done = await ctx.CrmSurveyInvitations.SingleAsync(x => x.EncounterId == completedEncounter);
            done.Status = CrmSurveyInvitationStatus.Completed;
            await ctx.SaveChangesAsync();
        }

        await host.RoundAsync(Wib(21, 7, 55));
        Assert.DoesNotContain(await InvitationsAsync(db), x => x.Status == CrmSurveyInvitationStatus.Expired);

        var summary = await host.RoundAsync(Wib(21, 8, 0));
        Assert.Contains("kedaluwarsa 2", summary);
        var invitations = await InvitationsAsync(db);
        Assert.Equal(CrmSurveyInvitationStatus.Expired, invitations.Single(x => x.EncounterId == sentEncounter).Status);
        Assert.Equal(CrmSurveyInvitationStatus.Expired, invitations.Single(x => x.PatientId == noEmail).Status);
        Assert.Equal(CrmSurveyInvitationStatus.Completed, invitations.Single(x => x.EncounterId == completedEncounter).Status);
    }

    // ------------------------------------------------------------------
    // Konkurensi: undangan berubah di tempat lain saat dikirim
    // ------------------------------------------------------------------

    /// <summary>Tepat sebelum percobaan kirim disimpan, undangan diisi lewat tablet oleh "petugas lain".</summary>
    private sealed class CompleteBeforeAttemptSave(TestDatabase db) : SaveChangesInterceptor
    {
        public int Fired;

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (eventData.Context!.ChangeTracker.Entries<CrmEmailAttempt>().Any(x => x.State == EntityState.Added)
                && Interlocked.Exchange(ref Fired, 1) == 0)
            {
                using var other = db.CreateContext();
                await other.Database.ExecuteSqlRawAsync(
                    "UPDATE \"CrmSurveyInvitation\" SET \"Status\" = 3, \"RowVersion\" = '" + Guid.NewGuid().ToString().ToUpperInvariant() + "' WHERE \"Status\" = 1;",
                    cancellationToken);
            }

            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }

    [Fact]
    public async Task Undangan_yang_diisi_saat_dikirim_tidak_ditimpa_dan_tercatat_bentrok()
    {
        using var db = await CreateDbAsync();
        using var smtp = new FakeSmtpServer();
        var interceptor = new CompleteBeforeAttemptSave(db);
        using var host = new Host(db, smtp, interceptor: interceptor);
        await host.RoundAsync(Activation);

        var poli = await UnitAsync(db, "Poli Urologi");
        var patient = await PatientAsync(db);
        await EncounterAsync(db, patient, poli, EncounterType.Outpatient, EncounterStatus.Completed, Wib(14, 9, 0));
        await host.RoundAsync(Wib(14, 9, 30));

        var summary = await host.RoundAsync(Wib(14, 10, 5));

        Assert.Equal(1, interceptor.Fired);
        Assert.Contains("bentrok 1", summary);
        var invitation = Assert.Single(await InvitationsAsync(db));
        Assert.Equal(CrmSurveyInvitationStatus.Completed, invitation.Status);
        Assert.Null(invitation.SentAt);
        Assert.Empty(await AttemptsAsync(db));

        await host.RoundAsync(Wib(14, 10, 10));
        Assert.Equal(CrmSurveyInvitationStatus.Completed, Assert.Single(await InvitationsAsync(db)).Status);
    }

    // ------------------------------------------------------------------
    // Registrasi
    // ------------------------------------------------------------------

    [Fact]
    public async Task Langkah_undangan_terdaftar_lewat_DI_asli_dan_berjalan_sesudah_langkah_pengaduan()
    {
        using var db = await CreateDbAsync();
        using var host = new Host(db, smtp: null, baseUrl: string.Empty);

        var steps = host.Provider.CreateScope().ServiceProvider.GetServices<ICrmSchedulerStep>().ToList();
        var step = Assert.Single(steps, x => x is CrmSurveyInvitationStep);
        Assert.Equal("crm-survey-invitations", step.JobName);
        Assert.InRange(step.JobName.Length, 1, CrmSchedulerRunner.JobNameMaxLength);
        Assert.True(step.RunOrder > steps.Single(x => x is CrmServiceComplaintAlertStep).RunOrder);

        var init = await host.Runner.RunRoundAsync(Activation);
        Assert.Equal(
            new[] { CrmServiceComplaintAlertStep.StepJobName, CrmSurveyInvitationStep.StepJobName },
            init.Steps.Select(x => x.JobName));
        Assert.All(init.Steps, x => Assert.Equal(CrmSchedulerStepOutcome.Initialized, x.Outcome));

        var second = await host.Runner.RunRoundAsync(Activation.AddMinutes(5));
        Assert.All(second.Steps, x => Assert.Equal(CrmSchedulerStepOutcome.Succeeded, x.Outcome));
    }
}

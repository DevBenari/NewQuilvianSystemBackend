using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ContactProfile.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Seeders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Controllers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Services;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Tests.Crm.Infrastructure;
using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace QuilvianSystemBackend.Tests.Crm;

/// <summary>
/// BE-CRM-122: halaman survei publik bertoken dan skor. AT-127 (token acak, kedaluwarsa, terpakai → 404 sama, log tanpa
/// token), AT-128 (permintaan ke-11 dalam semenit → 429), AT-130 (IKM unit 81,25 kategori B), VAL-45 s.d. 47, formulir
/// tanpa nama pasien, skor rendah (CRM-ASM-007), satu kedatangan satu jawaban walau dua pengiriman berpacu.
///
/// <para>
/// Uji service memakai registrasi DI asli (<c>AddCustomerRelationshipManagement</c>) dan jam tetap. Uji HTTP menjalankan
/// controller asli di Kestrel 127.0.0.1 (port acak) dengan policy batas laju, jawaban 429, dan penyamaran path yang sama
/// dengan <c>Program.cs</c>, serta Serilog asli yang seluruh event-nya ditangkap untuk mencari token.
/// </para>
/// </summary>
public class Be122SurveyPublicTests
{
    private const string HospitalName = "RS Uji Sejahtera";
    private const string UnitName = "Poli Anak";
    private const string PatientName = "Sari Wulandari Uji";
    private const string PatientMrn = "RM-UJI-122";

    private static int _counter;

    private static DateTime Wib(int d, int h, int min) => CrmTime.WibToUtc(new DateOnly(2026, 12, d), new TimeOnly(h, min));

    /// <summary>Selasa 15 Des 2026 10.00 WIB.</summary>
    private static readonly DateTime Now = Wib(15, 10, 0);

    // ------------------------------------------------------------------
    // Perangkat uji
    // ------------------------------------------------------------------

    private sealed class FixedTime(DateTime utc) : TimeProvider
    {
        public DateTime Utc { get; set; } = utc;

        public override DateTimeOffset GetUtcNow() => new(DateTime.SpecifyKind(Utc, DateTimeKind.Utc));
    }

    /// <summary>Layanan CRM asli di atas SQLite; satu scope per panggilan.</summary>
    private sealed class Host : IDisposable
    {
        public Host(TestDatabase db, IInterceptor? interceptor = null)
        {
            Db = db;
            var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>()).Build();
            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddLogging(b => b.AddProvider(Logs));
            services.AddSingleton<TimeProvider>(Clock);
            services.AddScoped(_ => db.CreateContext(interceptor: interceptor));
            services.AddScoped<IHrdNotificationService>(sp => CrmTestData.NotificationService(sp.GetRequiredService<ApplicationDbContext>()));
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped<LoggerService>();
            services.AddScoped<HospitalSiteProfileQueryService>();
            services.AddCustomerRelationshipManagement(configuration);
            Provider = services.BuildServiceProvider();
        }

        public TestDatabase Db { get; }
        public FixedTime Clock { get; } = new(Now);
        public Be104SchedulerTests.CapturingLoggerProvider Logs { get; } = new();
        public ServiceProvider Provider { get; }

        public async Task<T> RunAsync<T>(Func<CrmSurveyResponseService, Task<T>> action)
        {
            using var scope = Provider.CreateScope();
            return await action(scope.ServiceProvider.GetRequiredService<CrmSurveyResponseService>());
        }

        public Task<CrmSurveyFormResponse> FormAsync(string token) => RunAsync(s => s.GetPublicFormAsync(token));

        public Task<CrmSurveySubmittedResponse> SubmitAsync(string token, SubmitCrmSurveyRequest request) =>
            RunAsync(s => s.SubmitPublicAsync(token, request, "/" + CrmSurveyPublicController.RoutePrefix + "/{token}/responses"));

        public void Dispose() => Provider.Dispose();
    }

    private sealed record Arrival(Guid InvitationId, string Token, Guid PatientId, Guid QuestionnaireId);

    private static async Task<TestDatabase> CreateDbAsync()
    {
        var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        await CrmMasterDataSeeder.SeedAsync(ctx, NullLogger.Instance);
        ctx.MstHospitalSites.Add(new MstHospitalSite
        {
            LegalEntityId = Guid.NewGuid(),
            SiteCode = "RS-UJI",
            SiteName = HospitalName,
            IsMainSite = true,
            IsActive = true
        });
        await ctx.SaveChangesAsync();
        return db;
    }

    /// <summary>Kunjungan RJ selesai Senin 14 Des 19.30 WIB dengan undangan Terkirim bertoken baru.</summary>
    private static async Task<Arrival> ArrivalAsync(
        TestDatabase db,
        CrmSurveyInvitationStatus status = CrmSurveyInvitationStatus.Sent,
        DateTime? expiresAt = null,
        bool withPatient = true)
    {
        using var ctx = db.CreateContext();
        var n = Interlocked.Increment(ref _counter);
        var unit = await ctx.MstServiceUnits.FirstOrDefaultAsync(x => x.ServiceUnitName == UnitName);
        if (unit is null)
        {
            unit = new MstServiceUnit { ServiceUnitCode = "SU-UJI-122", ServiceUnitName = UnitName };
            ctx.MstServiceUnits.Add(unit);
            await ctx.SaveChangesAsync();
        }

        var patient = await CrmTestData.AddPatientAsync(ctx, p =>
        {
            p.FullName = PatientName;
            p.MedicalRecordNumber = $"{PatientMrn}-{n}";
            p.Email = $"pasien.{n}@contoh.test";
        });
        var completedAt = Wib(14, 19, 30);
        var encounter = new RegPatientEncounter
        {
            EncounterNumber = $"ENC-UJI-122-{n:D4}",
            PatientId = patient.Id,
            ServiceUnitId = unit.Id,
            EncounterType = EncounterType.Outpatient,
            EncounterStatus = EncounterStatus.Completed,
            EncounterDate = completedAt.AddHours(-1),
            RegisteredAt = completedAt.AddHours(-1),
            CompletedAt = completedAt,
            CreateDateTime = completedAt
        };
        ctx.RegPatientEncounters.Add(encounter);

        var questionnaireId = await ctx.CrmSurveyQuestionnaires
            .Where(x => x.ArrivalType == CrmArrivalType.Outpatient && x.Status == CrmQuestionnaireStatus.Active)
            .Select(x => x.Id)
            .SingleAsync();
        var token = CrmSurveyInvitationService.NewToken();
        var invitation = new CrmSurveyInvitation
        {
            ArrivalType = CrmArrivalType.Outpatient,
            EncounterId = withPatient ? encounter.Id : null,
            PatientId = withPatient ? patient.Id : null,
            ServiceUnitId = unit.Id,
            ArrivalCompletedAt = completedAt,
            QuestionnaireId = questionnaireId,
            TokenHash = CrmSurveyInvitationService.HashToken(token),
            Status = status,
            ScheduledSendAt = Wib(15, 8, 0),
            SentAt = status == CrmSurveyInvitationStatus.Sent ? Wib(15, 8, 0) : null,
            ExpiresAt = expiresAt ?? Wib(21, 19, 30),
            CreateDateTime = completedAt
        };
        ctx.CrmSurveyInvitations.Add(invitation);
        await ctx.SaveChangesAsync();
        return new Arrival(invitation.Id, token, patient.Id, questionnaireId);
    }

    private static async Task<List<CrmSurveyQuestion>> QuestionsAsync(TestDatabase db, Guid questionnaireId)
    {
        using var ctx = db.CreateContext();
        return await ctx.CrmSurveyQuestions.AsNoTracking()
            .Where(x => x.QuestionnaireId == questionnaireId)
            .OrderBy(x => x.QuestionNumber)
            .ToListAsync();
    }

    /// <summary>Jawaban lengkap: U1–U9 bernilai <paramref name="likert"/> (atau per unsur), NPS, komentar opsional.</summary>
    private static SubmitCrmSurveyRequest Answers(
        List<CrmSurveyQuestion> questions,
        int nps,
        Func<int, int>? likert = null,
        string? comment = null)
    {
        var answers = new List<CrmSurveyAnswerRequest>();
        foreach (var q in questions)
        {
            switch (q.AnswerType)
            {
                case CrmSurveyAnswerType.Likert:
                    answers.Add(new CrmSurveyAnswerRequest { QuestionId = q.Id, LikertValue = likert?.Invoke(q.IkmElementNumber!.Value) ?? 4 });
                    break;
                case CrmSurveyAnswerType.Nps:
                    answers.Add(new CrmSurveyAnswerRequest { QuestionId = q.Id, NpsValue = nps });
                    break;
                case CrmSurveyAnswerType.FreeText when comment is not null:
                    answers.Add(new CrmSurveyAnswerRequest { QuestionId = q.Id, TextValue = comment });
                    break;
            }
        }

        return new SubmitCrmSurveyRequest { Answers = answers };
    }

    private static async Task<(CrmSurveyInvitation Invitation, List<CrmSurveyResponse> Responses)> StateAsync(TestDatabase db, Guid invitationId)
    {
        using var ctx = db.CreateContext();
        var invitation = await ctx.CrmSurveyInvitations.AsNoTracking().SingleAsync(x => x.Id == invitationId);
        var responses = await ctx.CrmSurveyResponses.AsNoTracking().Include(x => x.Answers)
            .Where(x => x.InvitationId == invitationId).ToListAsync();
        return (invitation, responses);
    }

    // ------------------------------------------------------------------
    // AT-130 / G-09: IKM (unit)
    // ------------------------------------------------------------------

    [Fact]
    public void AT130_dua_jawaban_rata_rata_unsur_3_5_dan_3_0_IKM_unit_81_25_kategori_B()
    {
        // Jawaban 1: unsur 1–4 bernilai 4, 3, 4, 3 (rata-rata 3,5). Jawaban 2: semuanya 3 (rata-rata 3,0).
        // Rata-rata per unsur 3,5; 3,0; 3,5; 3,0 → 3,25 × 25 = 81,25.
        var answer1 = new[] { 4, 3, 4, 3 };
        var answer2 = new[] { 3, 3, 3, 3 };
        Assert.Equal(87.50m, CrmSurveyScoring.ResponseIkm(answer1));
        Assert.Equal(75.00m, CrmSurveyScoring.ResponseIkm(answer2));

        var values = answer1.Select((v, i) => new CrmIkmElementValue(i + 1, v))
            .Concat(answer2.Select((v, i) => new CrmIkmElementValue(i + 1, v)));
        var unit = CrmSurveyScoring.UnitIkm(values);
        Assert.NotNull(unit);
        Assert.Equal(81.25m, unit!.Score);
        Assert.Equal("B", unit.Category);

        Assert.Null(CrmSurveyScoring.ResponseIkm(Array.Empty<int>()));
        Assert.Null(CrmSurveyScoring.UnitIkm(Array.Empty<CrmIkmElementValue>()));

        // Rata-rata tertimbang unsur (Permenpan): unsur 1 diisi dua jawaban, unsur 2 satu jawaban.
        // Per unsur: 3,0 dan 4,0 → 3,5 × 25 = 87,50 (bukan rata-rata seluruh nilai 3,33 × 25).
        var weighted = CrmSurveyScoring.UnitIkm(new[] { new CrmIkmElementValue(1, 3), new CrmIkmElementValue(1, 3), new CrmIkmElementValue(2, 4) });
        Assert.Equal(87.50m, weighted!.Score);
    }

    [Theory]
    [InlineData("100", "A")]
    [InlineData("88.31", "A")]
    [InlineData("88.30", "B")]
    [InlineData("76.61", "B")]
    [InlineData("76.60", "C")]
    [InlineData("65.00", "C")]
    [InlineData("64.99", "D")]
    [InlineData("25", "D")]
    public void G09_kategori_mutu_Permenpan_RB_14_2017(string ikm, string expected) =>
        Assert.Equal(expected, CrmSurveyScoring.Category(decimal.Parse(ikm, System.Globalization.CultureInfo.InvariantCulture)));

    // ------------------------------------------------------------------
    // Formulir (J14): tanpa nama pasien, versi kuesioner saat diundang
    // ------------------------------------------------------------------

    [Fact]
    public async Task Formulir_tanpa_identitas_pasien_dan_memakai_versi_kuesioner_saat_diundang()
    {
        using var db = await CreateDbAsync();
        using var host = new Host(db);
        var arrival = await ArrivalAsync(db);
        var pending = await ArrivalAsync(db, CrmSurveyInvitationStatus.Pending);

        // Versi baru diaktifkan sesudah undangan dibentuk: formulir tetap memakai versi undangan.
        using (var ctx = db.CreateContext())
        {
            var v1 = await ctx.CrmSurveyQuestionnaires.SingleAsync(x => x.Id == arrival.QuestionnaireId);
            v1.Status = CrmQuestionnaireStatus.Superseded;
            var v2 = new CrmSurveyQuestionnaire
            {
                QuestionnaireCode = v1.QuestionnaireCode,
                VersionNumber = v1.VersionNumber + 1,
                QuestionnaireName = v1.QuestionnaireName,
                ArrivalType = v1.ArrivalType,
                Status = CrmQuestionnaireStatus.Active
            };
            v2.Questions.Add(new CrmSurveyQuestion
            {
                QuestionCode = "BARU",
                QuestionNumber = 1,
                QuestionText = "Pertanyaan versi baru",
                AnswerType = CrmSurveyAnswerType.FreeText,
                IsRequired = false
            });
            ctx.CrmSurveyQuestionnaires.Add(v2);
            await ctx.SaveChangesAsync();
        }

        var form = await host.FormAsync(arrival.Token);

        Assert.Equal(HospitalName, form.HospitalName);
        Assert.Equal(UnitName, form.ServiceUnitName);
        Assert.Equal(CrmArrivalType.Outpatient, form.ArrivalType);
        Assert.Equal("Rawat jalan", form.ArrivalTypeLabel);
        Assert.Equal(new DateOnly(2026, 12, 14), form.ArrivalDate); // 19.30 WIB, bukan tanggal UTC
        Assert.Equal(Wib(21, 19, 30), form.ExpiresAt);
        Assert.Equal(11, form.Questions.Count);
        Assert.Equal(Enumerable.Range(1, 11), form.Questions.Select(x => x.QuestionNumber));
        Assert.DoesNotContain(form.Questions, x => x.QuestionText == "Pertanyaan versi baru");
        var u1 = form.Questions[0];
        Assert.Equal((CrmSurveyAnswerType.Likert, 1, 4, (int?)null, true), (u1.AnswerType, u1.MinValue!.Value, u1.MaxValue!.Value, u1.MaxLength, u1.IsRequired));
        var nps = Assert.Single(form.Questions, x => x.AnswerType == CrmSurveyAnswerType.Nps);
        Assert.Equal((0, 10, true), (nps.MinValue!.Value, nps.MaxValue!.Value, nps.IsRequired));
        var comment = Assert.Single(form.Questions, x => x.AnswerType == CrmSurveyAnswerType.FreeText);
        Assert.Equal((2000, false, (int?)null), (comment.MaxLength!.Value, comment.IsRequired, comment.MinValue));

        // Tanpa identitas pasien di seluruh isi formulir.
        var json = JsonSerializer.Serialize(form);
        Assert.DoesNotContain(PatientName, json);
        Assert.DoesNotContain(PatientMrn, json);
        Assert.DoesNotContain(arrival.PatientId.ToString(), json);
        Assert.DoesNotContain("contoh.test", json);

        // Undangan Menunggu (mis. pasien tanpa email, belum terkirim) juga dapat dibuka (state matrix).
        Assert.Equal(11, (await host.FormAsync(pending.Token)).Questions.Count);

        // Situs utama belum ditetapkan: nama rumah sakit kosong, tidak ditebak.
        using (var ctx = db.CreateContext())
        {
            await ctx.MstHospitalSites.ExecuteUpdateAsync(s => s.SetProperty(x => x.IsMainSite, false));
        }

        Assert.Null((await host.FormAsync(arrival.Token)).HospitalName);
    }

    // ------------------------------------------------------------------
    // Kirim jawaban dan skor (FR-CRM-175, 177; CRM-ASM-007)
    // ------------------------------------------------------------------

    [Fact]
    public async Task Kirim_jawaban_menyimpan_skor_dan_undangan_menjadi_Diisi_dengan_audit_tanpa_token()
    {
        using var db = await CreateDbAsync();
        using var host = new Host(db);
        var arrival = await ArrivalAsync(db);
        var questions = await QuestionsAsync(db, arrival.QuestionnaireId);

        // Unsur 1–4 bernilai 4, unsur 5–9 bernilai 3: rata-rata 31/9 = 3,444… × 25 = 86,11. NPS 9.
        var result = await host.SubmitAsync(
            arrival.Token,
            Answers(questions, nps: 9, likert: e => e <= 4 ? 4 : 3, comment: "  Perawat ramah, antrean farmasi lama.  "));

        Assert.Equal(Now, result.SubmittedAt);
        Assert.Equal(CrmSurveyResponseService.SubmittedMessage, result.Message);

        var (invitation, responses) = await StateAsync(db, arrival.InvitationId);
        Assert.Equal(CrmSurveyInvitationStatus.Completed, invitation.Status);
        Assert.Equal(Now, CrmTime.ToUtc(invitation.CompletedAt!.Value));
        var response = Assert.Single(responses);
        Assert.Equal(CrmSurveyFillChannel.EmailLink, response.FillChannel);
        Assert.Equal(arrival.QuestionnaireId, response.QuestionnaireId);
        Assert.Equal(CrmArrivalType.Outpatient, response.ArrivalType);
        Assert.Equal(invitation.ServiceUnitId, response.ServiceUnitId);
        Assert.Equal(new DateOnly(2026, 12, 14), response.ArrivalDate);
        Assert.Null(response.OpenedByUserId);
        Assert.Equal(9, response.NpsScore);
        Assert.Equal(86.11m, response.IkmScore);
        Assert.False(response.IsLowScore);
        Assert.Equal(11, response.Answers.Count);
        Assert.Equal("Perawat ramah, antrean farmasi lama.", Assert.Single(response.Answers, x => x.TextValue != null).TextValue);

        // Audit: InvitationId dan saluran; tanpa token, path asli, maupun isi komentar.
        var audit = Assert.Single(host.Logs.Entries, x => x.Message.Contains("SUBMITPUBLICRESPONSE", StringComparison.OrdinalIgnoreCase)
            || x.Message.Contains("SubmitPublicResponse", StringComparison.Ordinal));
        Assert.Contains($"InvitationId={arrival.InvitationId}", audit.Message);
        Assert.Contains("{token}", audit.Message);
        Assert.Contains("Ip=\"-\"", audit.Message);
        Assert.All(host.Logs.Entries, x =>
        {
            Assert.DoesNotContain(arrival.Token, x.Message);
            Assert.DoesNotContain("antrean farmasi", x.Message);
        });
    }

    [Fact]
    public async Task Skor_rendah_menurut_ambang_pengaturan()
    {
        using var db = await CreateDbAsync();
        using var host = new Host(db);
        var cases = new (int Nps, Func<int, int> Likert, bool Low)[]
        {
            (6, _ => 4, true),               // NPS 6 ≤ 6
            (7, _ => 3, false),              // NPS 7, semua unsur 3
            (10, e => e == 5 ? 2 : 4, true), // satu unsur bernilai 2
            (0, _ => 1, true)
        };

        foreach (var (nps, likert, low) in cases)
        {
            var arrival = await ArrivalAsync(db);
            var questions = await QuestionsAsync(db, arrival.QuestionnaireId);
            await host.SubmitAsync(arrival.Token, Answers(questions, nps, likert));
            var response = Assert.Single((await StateAsync(db, arrival.InvitationId)).Responses);
            Assert.True(low == response.IsLowScore, $"NPS {nps}: IsLowScore {response.IsLowScore}");
        }

        // Ambang mengikuti pengaturan DEFAULT: NPS rendah ≤ 4, unsur rendah ≤ 1.
        using (var ctx = db.CreateContext())
        {
            var setting = await ctx.MstCrmSettings.SingleAsync();
            setting.LowNpsMax = 4;
            setting.LowIkmItemMax = 1;
            await ctx.SaveChangesAsync();
        }

        var next = await ArrivalAsync(db);
        await host.SubmitAsync(next.Token, Answers(await QuestionsAsync(db, next.QuestionnaireId), 6, e => e == 5 ? 2 : 4));
        Assert.False(Assert.Single((await StateAsync(db, next.InvitationId)).Responses).IsLowScore);
    }

    // ------------------------------------------------------------------
    // VAL-46, VAL-47
    // ------------------------------------------------------------------

    [Fact]
    public async Task VAL46_pertanyaan_wajib_kosong_ditolak_tanpa_menyimpan_dan_komentar_boleh_dilewati()
    {
        using var db = await CreateDbAsync();
        using var host = new Host(db);
        var arrival = await ArrivalAsync(db);
        var questions = await QuestionsAsync(db, arrival.QuestionnaireId);
        var full = Answers(questions, 8);

        var withoutNps = new SubmitCrmSurveyRequest { Answers = full.Answers!.Where(x => x.NpsValue is null).ToList() };
        var withoutU3 = new SubmitCrmSurveyRequest { Answers = full.Answers!.Select(x => x.QuestionId == questions[2].Id ? new CrmSurveyAnswerRequest { QuestionId = x.QuestionId } : x).ToList() };
        foreach (var request in new[] { withoutNps, withoutU3, new SubmitCrmSurveyRequest(), new SubmitCrmSurveyRequest { Answers = new() } })
        {
            var error = await Assert.ThrowsAsync<CrmValidationException>(() => host.SubmitAsync(arrival.Token, request));
            Assert.Equal("VAL-46", error.Code);
            Assert.Equal("Mohon jawab semua pertanyaan bertanda bintang.", error.Message);
        }

        var (invitation, responses) = await StateAsync(db, arrival.InvitationId);
        Assert.Equal(CrmSurveyInvitationStatus.Sent, invitation.Status);
        Assert.Empty(responses);

        // Komentar tidak wajib: jawaban tanpa komentar diterima; komentar berisi spasi saja dianggap tidak dijawab.
        var blankComment = Answers(questions, 8, comment: "   ");
        await host.SubmitAsync(arrival.Token, blankComment);
        var response = Assert.Single((await StateAsync(db, arrival.InvitationId)).Responses);
        Assert.Equal(10, response.Answers.Count);
    }

    [Fact]
    public async Task VAL47_nilai_di_luar_rentang_atau_tidak_sesuai_pertanyaan_ditolak()
    {
        using var db = await CreateDbAsync();
        using var host = new Host(db);
        var arrival = await ArrivalAsync(db);
        var questions = await QuestionsAsync(db, arrival.QuestionnaireId);
        var u1 = questions[0].Id;
        var npsId = questions.Single(x => x.AnswerType == CrmSurveyAnswerType.Nps).Id;
        var commentId = questions.Single(x => x.AnswerType == CrmSurveyAnswerType.FreeText).Id;

        SubmitCrmSurveyRequest With(Guid questionId, CrmSurveyAnswerRequest replacement, bool append = false)
        {
            var answers = Answers(questions, 8).Answers!;
            answers = append ? answers.Append(replacement).ToList() : answers.Select(x => x.QuestionId == questionId ? replacement : x).ToList();
            return new SubmitCrmSurveyRequest { Answers = answers };
        }

        var invalid = new (string Case, SubmitCrmSurveyRequest Request)[]
        {
            ("skala 5", With(u1, new CrmSurveyAnswerRequest { QuestionId = u1, LikertValue = 5 })),
            ("skala 0", With(u1, new CrmSurveyAnswerRequest { QuestionId = u1, LikertValue = 0 })),
            ("NPS 11", With(npsId, new CrmSurveyAnswerRequest { QuestionId = npsId, NpsValue = 11 })),
            ("NPS -1", With(npsId, new CrmSurveyAnswerRequest { QuestionId = npsId, NpsValue = -1 })),
            ("teks 2001", With(commentId, new CrmSurveyAnswerRequest { QuestionId = commentId, TextValue = new string('a', 2001) }, append: true)),
            ("NPS di pertanyaan skala", With(u1, new CrmSurveyAnswerRequest { QuestionId = u1, NpsValue = 3 })),
            ("skala dan teks sekaligus", With(u1, new CrmSurveyAnswerRequest { QuestionId = u1, LikertValue = 3, TextValue = "x" })),
            ("pertanyaan versi lain", With(u1, new CrmSurveyAnswerRequest { QuestionId = Guid.NewGuid(), LikertValue = 3 }, append: true)),
            ("pertanyaan dijawab dua kali", With(u1, new CrmSurveyAnswerRequest { QuestionId = u1, LikertValue = 3 }, append: true)),
            ("butir null", new SubmitCrmSurveyRequest { Answers = Answers(questions, 8).Answers!.Append(null!).ToList() })
        };

        foreach (var (name, request) in invalid)
        {
            var error = await Assert.ThrowsAsync<CrmValidationException>(() => host.SubmitAsync(arrival.Token, request));
            Assert.True(error.Code == "VAL-47", $"{name}: {error.Code}");
            Assert.Equal("Nilai jawaban tidak sah.", error.Message);
        }

        Assert.Empty((await StateAsync(db, arrival.InvitationId)).Responses);

        // Batas atas termasuk: teks tepat 2000 karakter, skala 1 dan 4, NPS 0 dan 10.
        await host.SubmitAsync(arrival.Token, Answers(questions, 0, e => e % 2 == 0 ? 1 : 4, comment: new string('b', 2000)));
        var saved = Assert.Single((await StateAsync(db, arrival.InvitationId)).Responses);
        Assert.Equal(2000, saved.Answers.Single(x => x.TextValue != null).TextValue!.Length);
        Assert.Equal(0, saved.NpsScore);
    }

    // ------------------------------------------------------------------
    // AT-127 / VAL-45: tautan tidak berlaku, satu jawaban per kedatangan
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT127_token_acak_kedaluwarsa_terpakai_dan_tidak_berlaku_lain_404_dengan_pesan_yang_sama()
    {
        using var db = await CreateDbAsync();
        using var host = new Host(db);
        var questions = await QuestionsAsync(db, (await ArrivalAsync(db)).QuestionnaireId);

        var used = await ArrivalAsync(db);
        await host.SubmitAsync(used.Token, Answers(questions, 9));

        var expiredByTime = await ArrivalAsync(db, expiresAt: Now); // tepat ExpiresAt, scheduler belum menandai
        var expired = await ArrivalAsync(db, CrmSurveyInvitationStatus.Expired);
        var cancelled = await ArrivalAsync(db, CrmSurveyInvitationStatus.Cancelled);
        var anonymized = await ArrivalAsync(db, withPatient: false);
        var doNotContact = await ArrivalAsync(db);
        var deceased = await ArrivalAsync(db);
        var replaced = await ArrivalAsync(db);
        using (var ctx = db.CreateContext())
        {
            ctx.CrmContactProfiles.Add(new CrmContactProfile { SubjectType = CrmSubjectType.Patient, PatientId = doNotContact.PatientId, IsDoNotContact = true, CreateDateTime = Now });
            var patient = await ctx.MstPatients.SingleAsync(x => x.Id == deceased.PatientId);
            patient.IsDeceased = true;
            // Kirim ulang membuat token baru (DSN-CRM-19): token lama mati.
            var invitation = await ctx.CrmSurveyInvitations.SingleAsync(x => x.Id == replaced.InvitationId);
            invitation.TokenHash = CrmSurveyInvitationService.HashToken(CrmSurveyInvitationService.NewToken());
            await ctx.SaveChangesAsync();
        }

        var tokens = new Dictionary<string, string>
        {
            ["acak"] = CrmSurveyInvitationService.NewToken(),
            ["terpakai"] = used.Token,
            ["lewat ExpiresAt"] = expiredByTime.Token,
            ["Kedaluwarsa"] = expired.Token,
            ["Dibatalkan"] = cancelled.Token,
            ["dianonimkan"] = anonymized.Token,
            ["Jangan dihubungi sesudah terkirim"] = doNotContact.Token,
            ["meninggal sesudah terkirim"] = deceased.Token,
            ["diganti kirim ulang"] = replaced.Token,
            ["terlalu panjang"] = new string('A', 129),
            ["spasi"] = "   "
        };

        foreach (var (name, token) in tokens)
        {
            var get = await Assert.ThrowsAsync<CrmNotFoundException>(() => host.FormAsync(token));
            var post = await Assert.ThrowsAsync<CrmNotFoundException>(() => host.SubmitAsync(token, Answers(questions, 9)));
            Assert.True(get.Message == "Tautan survei tidak berlaku. Terima kasih atas waktu Anda.", name);
            Assert.Equal(get.Message, post.Message);
        }

        // Isian tidak sah pada tautan tidak berlaku tetap 404, bukan 400: penebak tidak mendapat petunjuk.
        await Assert.ThrowsAsync<CrmNotFoundException>(() => host.SubmitAsync(expired.Token, new SubmitCrmSurveyRequest()));

        using (var ctx = db.CreateContext())
        {
            Assert.Equal(1, await ctx.CrmSurveyResponses.CountAsync());
        }

        Assert.All(host.Logs.Entries, x => Assert.All(tokens.Values.Where(t => t.Trim().Length > 0), t => Assert.DoesNotContain(t, x.Message)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Satu_kedatangan_satu_jawaban_walau_dua_pengiriman_berpacu(bool otherAlsoCompletesInvitation)
    {
        using var db = await CreateDbAsync();
        var arrival = await ArrivalAsync(db);
        var questions = await QuestionsAsync(db, arrival.QuestionnaireId);

        // Tepat sebelum pengiriman pertama disimpan, pengiriman lain (mis. tablet) menyimpan jawabannya lebih dulu.
        // true: pengiriman lain juga mengubah undangan (token konkurensi); false: hanya jawaban (index unik InvitationId).
        var interceptor = new RaceInterceptor(db, arrival, otherAlsoCompletesInvitation);
        using var host = new Host(db, interceptor);

        var error = await Assert.ThrowsAsync<CrmNotFoundException>(() => host.SubmitAsync(arrival.Token, Answers(questions, 9)));
        Assert.Equal(CrmSurveyResponseService.InvalidLinkMessage, error.Message);
        Assert.True(interceptor.Fired);

        var (invitation, responses) = await StateAsync(db, arrival.InvitationId);
        var response = Assert.Single(responses);
        Assert.Equal(CrmSurveyFillChannel.Tablet, response.FillChannel);
        if (otherAlsoCompletesInvitation)
        {
            Assert.Equal(CrmSurveyInvitationStatus.Completed, invitation.Status);
        }

        // Pengiriman berikutnya lewat tautan juga 404.
        using var plain = new Host(db);
        await Assert.ThrowsAsync<CrmNotFoundException>(() => plain.SubmitAsync(arrival.Token, Answers(questions, 9)));
    }

    private sealed class RaceInterceptor(TestDatabase db, Arrival arrival, bool completeInvitation) : SaveChangesInterceptor
    {
        public bool Fired { get; private set; }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            if (!Fired && eventData.Context!.ChangeTracker.Entries<CrmSurveyResponse>().Any(x => x.State == EntityState.Added))
            {
                Fired = true;
                using var other = db.CreateContext();
                other.CrmSurveyResponses.Add(new CrmSurveyResponse
                {
                    InvitationId = arrival.InvitationId,
                    QuestionnaireId = arrival.QuestionnaireId,
                    FillChannel = CrmSurveyFillChannel.Tablet,
                    SubmittedAt = Now,
                    ArrivalType = CrmArrivalType.Outpatient,
                    ServiceUnitId = (await other.CrmSurveyInvitations.SingleAsync(x => x.Id == arrival.InvitationId, cancellationToken)).ServiceUnitId,
                    ArrivalDate = new DateOnly(2026, 12, 14)
                });
                if (completeInvitation)
                {
                    var invitation = await other.CrmSurveyInvitations.SingleAsync(x => x.Id == arrival.InvitationId, cancellationToken);
                    invitation.Status = CrmSurveyInvitationStatus.Completed;
                    invitation.CompletedAt = Now;
                    invitation.RowVersion = Guid.NewGuid();
                }

                await other.SaveChangesAsync(cancellationToken);
            }

            return result;
        }
    }

    // ------------------------------------------------------------------
    // HTTP: controller asli di Kestrel, Serilog asli
    // ------------------------------------------------------------------

    /// <summary>Menangkap seluruh event Serilog (pesan dan properti, termasuk scope hosting <c>RequestPath</c>).</summary>
    private sealed class CapturingSink : ILogEventSink
    {
        public ConcurrentQueue<LogEvent> Events { get; } = new();

        public void Emit(LogEvent logEvent) => Events.Enqueue(logEvent);

        public IEnumerable<string> Texts() => Events.Select(e =>
            e.RenderMessage() + " | " + string.Join(" | ", e.Properties.Select(p => $"{p.Key}={p.Value}")) + " | " + e.Exception);

        /// <summary>Gagal dengan daftar event (template, sumber, properti) yang memuat <paramref name="secret"/>.</summary>
        public void AssertAbsent(string secret)
        {
            var leaks = Events
                .Where(e => (e.RenderMessage() + e.Exception).Contains(secret, StringComparison.Ordinal)
                    || e.Properties.Any(p => p.Value.ToString().Contains(secret, StringComparison.Ordinal)))
                .Select(e =>
                    $"[{e.Level}] {(e.Properties.TryGetValue("SourceContext", out var source) ? source.ToString() : "-")} " +
                    $"\"{e.MessageTemplate.Text}\" properti=" +
                    string.Join(",", e.Properties.Where(p => p.Value.ToString().Contains(secret, StringComparison.Ordinal)).Select(p => p.Key)) +
                    ((e.RenderMessage() + e.Exception).Contains(secret, StringComparison.Ordinal) ? " +pesan" : string.Empty))
                .Distinct()
                .ToList();
            Assert.True(leaks.Count == 0, "Token tercatat di log:\n" + string.Join("\n", leaks));
        }
    }

    private sealed class HttpHost : IAsyncDisposable
    {
        private readonly WebApplication _app;

        private HttpHost(WebApplication app, HttpClient client, CapturingSink sink)
        {
            _app = app;
            Client = client;
            Sink = sink;
        }

        public HttpClient Client { get; }
        public CapturingSink Sink { get; }

        /// <param name="brokenDatabase">Basis data gagal dibuka: setiap permintaan berakhir galat tak terduga (500).</param>
        public static async Task<HttpHost> StartAsync(TestDatabase db, bool brokenDatabase = false)
        {
            var sink = new CapturingSink();
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Testing" });
            builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
            // Level sama dengan bawaan Program.cs/appsettings (SerilogSettings): Information; Microsoft, Microsoft.AspNetCore,
            // dan System Warning.
            var serilog = new LoggerConfiguration()
                .MinimumLevel.Information()
                .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
                .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
                .MinimumLevel.Override("System", LogEventLevel.Warning)
                .Enrich.FromLogContext()
                .WriteTo.Sink(sink)
                .CreateLogger();
            builder.Host.UseSerilog(serilog, dispose: true);

            var services = builder.Services;
            services.AddControllers().AddApplicationPart(typeof(CrmSurveyPublicController).Assembly);
            services.AddAuthorization();
            services.AddHttpContextAccessor();
            services.AddScoped<ApplicationDbContext>(_ => brokenDatabase
                ? throw new InvalidOperationException("Basis data uji sengaja dibuat gagal.")
                : db.CreateContext());
            services.AddScoped<IHrdNotificationService>(sp => CrmTestData.NotificationService(sp.GetRequiredService<ApplicationDbContext>()));
            services.AddScoped<LoggerService>();
            services.AddScoped<HospitalSiteProfileQueryService>();
            services.AddSingleton<TimeProvider>(new FixedTime(Now));
            services.AddCustomerRelationshipManagement(builder.Configuration);
            // Sama dengan Program.cs: policy CrmSurveyPublic dan cabang 429-nya.
            services.AddRateLimiter(options =>
            {
                CrmSurveyPublicController.AddRateLimitPolicy(options);
                options.OnRejected = (context, cancellationToken) =>
                    new ValueTask(CrmSurveyPublicController.WriteRateLimitedAsync(context.HttpContext, cancellationToken));
            });

            var app = builder.Build();
            // Urutan Program.cs: (routing otomatis WebApplication di awal) → log permintaan HTTP → penyamaran path sesudah
            // pipeline → ProtectTokenAsync → GlobalExceptionMiddleware → autorisasi → batas laju → controller.
            // Program.cs memakai Log.Logger statis (diisi UseSerilog); uji memakai logger yang sama secara eksplisit.
            app.UseSerilogRequestLogging(options => options.Logger = serilog);
            app.Use(async (context, next) =>
            {
                try
                {
                    await next();
                }
                finally
                {
                    CrmSurveyPublicController.RedactRequestPath(context);
                }
            });
            app.Use(CrmSurveyPublicController.ProtectTokenAsync);
            app.UseMiddleware<QuilvianSystemBackend.Middlewares.GlobalExceptionMiddleware>();
            app.UseAuthorization();
            app.UseRateLimiter();
            app.MapControllers();
            await app.StartAsync();

            var address = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
            var client = new HttpClient { BaseAddress = new Uri(address.TrimEnd('/') + "/" + CrmSurveyPublicController.RoutePrefix + "/") };
            return new HttpHost(app, client, sink);
        }

        public Task<HttpResponseMessage> GetAsync(string token) => Client.GetAsync(Uri.EscapeDataString(token));

        public Task<HttpResponseMessage> PostAsync(string token, object body) =>
            Client.PostAsync(
                Uri.EscapeDataString(token) + "/responses",
                new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json"));

        public async ValueTask DisposeAsync()
        {
            Client.Dispose();
            await _app.StopAsync();
            await _app.DisposeAsync();
        }
    }

    private static async Task<JsonElement> JsonAsync(HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.Clone();

    [Fact]
    public async Task AT127_HTTP_anonim_formulir_jawaban_dan_tiga_token_tidak_berlaku_dengan_log_tanpa_token()
    {
        using var db = await CreateDbAsync();
        var arrival = await ArrivalAsync(db);
        var expired = await ArrivalAsync(db, expiresAt: Now.AddMinutes(-1));
        var random = CrmSurveyInvitationService.NewToken();
        var questions = await QuestionsAsync(db, arrival.QuestionnaireId);
        await using var http = await HttpHost.StartAsync(db);

        // 1. Formulir tanpa login; bentuk kontrak ApiResponse<CrmSurveyFormResponse>, camelCase, tanpa nama pasien.
        var get = await http.GetAsync(arrival.Token);
        var getText = await get.Content.ReadAsStringAsync();
        Assert.True(get.StatusCode == HttpStatusCode.OK, getText);
        Assert.Equal("no-store", get.Headers.CacheControl?.ToString());
        var form = JsonDocument.Parse(getText).RootElement;
        Assert.True(form.GetProperty("success").GetBoolean());
        var data = form.GetProperty("data");
        Assert.Equal(HospitalName, data.GetProperty("hospitalName").GetString());
        Assert.Equal(UnitName, data.GetProperty("serviceUnitName").GetString());
        Assert.Equal("2026-12-14", data.GetProperty("arrivalDate").GetString());
        Assert.Equal(1, data.GetProperty("arrivalType").GetInt32());
        Assert.Equal(11, data.GetProperty("questions").GetArrayLength());
        var question = data.GetProperty("questions")[0];
        foreach (var field in new[] { "questionId", "questionNumber", "questionText", "answerType", "answerTypeLabel", "isRequired", "minValue", "maxValue", "maxLength" })
        {
            Assert.True(question.TryGetProperty(field, out _), field);
        }

        Assert.DoesNotContain(PatientName, getText);
        Assert.DoesNotContain(PatientMrn, getText);

        // 2. Isian tidak lengkap: 400 VAL-46 dalam ApiResponse.
        var incomplete = await http.PostAsync(arrival.Token, new { answers = Array.Empty<object>() });
        Assert.Equal(HttpStatusCode.BadRequest, incomplete.StatusCode);
        var incompleteJson = await JsonAsync(incomplete);
        Assert.Equal("Mohon jawab semua pertanyaan bertanda bintang.", incompleteJson.GetProperty("message").GetString());
        Assert.Equal("VAL-46", incompleteJson.GetProperty("errors").GetProperty("code").GetString());

        // 3. Jawaban lengkap: 200 ApiResponse<CrmSurveySubmittedResponse>.
        var submit = await http.PostAsync(arrival.Token, Answers(questions, 10, comment: "Rahasia komentar uji 122"));
        var submitText = await submit.Content.ReadAsStringAsync();
        Assert.True(submit.StatusCode == HttpStatusCode.OK, submitText);
        var submitted = JsonDocument.Parse(submitText).RootElement.GetProperty("data");
        Assert.Equal(CrmSurveyResponseService.SubmittedMessage, submitted.GetProperty("message").GetString());
        Assert.True(submitted.TryGetProperty("submittedAt", out _));
        Assert.DoesNotContain("ikm", submitText, StringComparison.OrdinalIgnoreCase);

        // 4. AT-127: token acak, kedaluwarsa, terpakai → 404 dengan isi yang sama, GET dan POST.
        var bodies = new List<string>();
        foreach (var token in new[] { random, expired.Token, arrival.Token })
        {
            foreach (var response in new[] { await http.GetAsync(token), await http.PostAsync(token, Answers(questions, 10)) })
            {
                Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
                var json = await JsonAsync(response);
                Assert.Equal("Tautan survei tidak berlaku. Terima kasih atas waktu Anda.", json.GetProperty("message").GetString());
                Assert.Equal(JsonValueKind.Null, json.GetProperty("data").ValueKind);
                bodies.Add(json.GetProperty("message").GetString() + "|" + json.GetProperty("statusCode").GetInt32() + "|" + json.GetProperty("errors"));
            }
        }

        Assert.Single(bodies.Distinct());

        // Log: tidak ada event (pesan maupun properti, termasuk scope hosting) yang memuat token mana pun atau isi komentar.
        await http.DisposeAsync();
        var texts = http.Sink.Texts().ToList();
        Assert.NotEmpty(texts);
        foreach (var token in new[] { arrival.Token, expired.Token, random })
        {
            http.Sink.AssertAbsent(token);
        }

        http.Sink.AssertAbsent("Rahasia komentar");

        // Log permintaan HTTP memuat path tersamar; audit kirim jawaban memuat InvitationId dan path tersamar.
        var requestLogs = http.Sink.Events.Where(e => e.MessageTemplate.Text.StartsWith("HTTP", StringComparison.Ordinal)).ToList();
        Assert.Equal(9, requestLogs.Count);
        Assert.All(requestLogs, e => AssertRedacted(e.Properties["RequestPath"]));
        var audit = Assert.Single(http.Sink.Events, e => e.RenderMessage().Contains("SubmitPublicResponse", StringComparison.OrdinalIgnoreCase)
            && e.RenderMessage().Contains($"InvitationId={arrival.InvitationId}", StringComparison.Ordinal));
        AssertRedacted(audit.Properties["RequestPath"], "/responses");
        AssertRedacted(audit.Properties["Path"], "/responses");
        Assert.Equal("\"-\"", audit.Properties["Ip"].ToString());
    }

    [Fact]
    public async Task AT128_HTTP_permintaan_ke_11_dalam_satu_menit_dari_satu_IP_ditolak_429()
    {
        using var db = await CreateDbAsync();
        var arrival = await ArrivalAsync(db);
        await using var http = await HttpHost.StartAsync(db);

        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 10; i++)
        {
            statuses.Add((await http.GetAsync(i == 0 ? arrival.Token : CrmSurveyInvitationService.NewToken())).StatusCode);
        }

        Assert.Equal(HttpStatusCode.OK, statuses[0]);
        Assert.All(statuses.Skip(1), s => Assert.Equal(HttpStatusCode.NotFound, s));

        // Ke-11 (token sah sekalipun) dan ke-12 (POST) ditolak.
        var eleventh = await http.GetAsync(arrival.Token);
        Assert.Equal((HttpStatusCode)429, eleventh.StatusCode);
        var json = await JsonAsync(eleventh);
        Assert.Equal(CrmSurveyPublicController.RateLimitedMessage, json.GetProperty("message").GetString());
        Assert.Equal(429, json.GetProperty("statusCode").GetInt32());
        Assert.Equal((HttpStatusCode)429, (await http.PostAsync(arrival.Token, new { answers = Array.Empty<object>() })).StatusCode);

        await http.DisposeAsync();
        http.Sink.AssertAbsent(arrival.Token);
        var rejected = http.Sink.Events
            .Where(e => e.MessageTemplate.Text.StartsWith("HTTP", StringComparison.Ordinal) && e.Properties["StatusCode"].ToString() == "429")
            .ToList();
        Assert.Equal(2, rejected.Count);
        Assert.All(rejected, e => AssertRedacted(e.Properties["RequestPath"]));

        // Undangan tidak tersentuh oleh permintaan yang ditolak.
        Assert.Empty((await StateAsync(db, arrival.InvitationId)).Responses);
    }

    [Fact]
    public async Task HTTP_galat_tak_terduga_dicatat_GlobalExceptionMiddleware_tanpa_token()
    {
        using var db = await CreateDbAsync();
        var arrival = await ArrivalAsync(db);
        await using var http = await HttpHost.StartAsync(db, brokenDatabase: true);

        // Galat terjadi saat controller dibuat (sebelum action menyamarkan path); log galat ditulis level Error.
        var get = await http.GetAsync(arrival.Token);
        var post = await http.PostAsync(arrival.Token, new { answers = Array.Empty<object>() });
        Assert.Equal(HttpStatusCode.InternalServerError, get.StatusCode);
        Assert.Equal(HttpStatusCode.InternalServerError, post.StatusCode);

        await http.DisposeAsync();
        http.Sink.AssertAbsent(arrival.Token);
        var errors = http.Sink.Events
            .Where(e => e.Level == LogEventLevel.Error && e.RenderMessage().Contains("UnhandledException", StringComparison.Ordinal))
            .ToList();
        Assert.Equal(2, errors.Count);
        Assert.All(errors, e =>
        {
            AssertRedacted(e.Properties["Path"]);
            AssertRedacted(e.Properties["RequestPath"]);
        });
        var failedRequests = http.Sink.Events
            .Where(e => e.MessageTemplate.Text.StartsWith("HTTP", StringComparison.Ordinal) && e.Properties["StatusCode"].ToString() == "500")
            .ToList();
        Assert.Equal(2, failedRequests.Count);
        Assert.All(failedRequests, e => AssertRedacted(e.Properties["RequestPath"]));
    }

    /// <summary>Path tersamar; <c>PathString.ToString()</c> menulis kurung kurawal sebagai <c>%7B</c>/<c>%7D</c>.</summary>
    private static void AssertRedacted(LogEventPropertyValue value, string suffix = "")
    {
        var text = value.ToString();
        Assert.True(
            text.Contains("/public/surveys/{token}" + suffix, StringComparison.Ordinal)
                || text.Contains("/public/surveys/%7Btoken%7D" + suffix, StringComparison.Ordinal),
            text);
    }
}

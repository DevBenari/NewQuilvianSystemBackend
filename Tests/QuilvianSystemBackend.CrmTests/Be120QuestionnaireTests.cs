using System.Diagnostics;
using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Seeders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Controllers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Filters;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;
using QuilvianSystemBackend.Tests.Crm.Infrastructure;

namespace QuilvianSystemBackend.Tests.Crm;

/// <summary>
/// BE-CRM-120: kuesioner survei berversi. AT-97 (versi yang sudah dijawab 409, versi 2 dibuat dan diaktifkan, jawaban lama
/// tetap menunjuk versi 1), aktivasi menolak Draf tanpa pertanyaan atau dengan nomor unsur IKM ganda (VAL-48), satu versi Aktif
/// per jenis kedatangan (INV-CRM-27) termasuk dua aktivasi yang berpacu, validasi isian, dan izin ManageQuestionnaire.
/// Index unik tersaring "satu Aktif per jenis kedatangan" dilepas harness SQLite; uji yang membuktikannya memasangnya lagi
/// lewat <see cref="EnforceActiveIndexAsync"/>.
/// </summary>
public class Be120QuestionnaireTests
{
    private static readonly DateTime Now = new(2026, 12, 17, 3, 0, 0, DateTimeKind.Utc);

    private sealed class Clock(DateTime utcNow) : TimeProvider
    {
        public DateTime UtcNow { get; set; } = utcNow;

        public override DateTimeOffset GetUtcNow() => new(UtcNow, TimeSpan.Zero);
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = "Testing";
        public string ApplicationName { get; set; } = "Uji";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    /// <summary>
    /// Menjalankan satu aksi tepat sebelum transaksi pertama konteks ini dimulai, yaitu sesudah service membaca versi Aktif
    /// lama dan sebelum menulis apa pun: meniru petugas lain yang menyimpan lebih dulu. Titiknya transaksi, bukan
    /// <c>SaveChanges</c>, karena semua konteks harness berbagi satu koneksi SQLite yang tidak mendukung transaksi bersarang.
    /// </summary>
    private sealed class BeforeFirstTransaction(Func<Task> action) : DbTransactionInterceptor
    {
        private bool _done;

        public override async ValueTask<InterceptionResult<System.Data.Common.DbTransaction>> TransactionStartingAsync(
            System.Data.Common.DbConnection connection,
            TransactionStartingEventData eventData,
            InterceptionResult<System.Data.Common.DbTransaction> result,
            CancellationToken cancellationToken = default)
        {
            if (!_done)
            {
                _done = true;
                await action();
            }

            return result;
        }
    }

    private sealed class Env : IDisposable
    {
        public required TestDatabase Db { get; init; }
        public required Clock Clock { get; init; }
        public required ApplicationDbContext Context { get; init; }
        public required LoggerService Logger { get; init; }
        public required AccessPermissionService Access { get; init; }
        public required CrmSurveyQuestionnaireService Service { get; init; }
        public required Be104SchedulerTests.CapturingLoggerProvider Logs { get; init; }

        /// <summary>Kepala CRM: CrmSurvey ManageQuestionnaire.</summary>
        public Guid Kepala { get; init; }

        /// <summary>Petugas CRM: CrmSurvey Read saja.</summary>
        public Guid Petugas { get; init; }

        public CrmSurveyQuestionnairesController Controller(Guid userId) =>
            new(Service)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = As(userId) } }
            };

        public CrmSurveyQuestionnaireService NewService(ApplicationDbContext context) => new(context, Logger, Clock);

        public void Dispose()
        {
            Context.Dispose();
            Db.Dispose();
        }
    }

    private static async Task<Env> CreateAsync(bool seed = true)
    {
        var db = TestDatabase.Create();
        var clock = new Clock(Now);
        var logs = new Be104SchedulerTests.CapturingLoggerProvider();
        var crm = new MstDepartment { DepartmentCode = "CRM", DepartmentName = "Customer Service" };
        var kepalaPosition = Guid.NewGuid();
        var petugasPosition = Guid.NewGuid();
        Guid kepala, petugas;

        using (var ctx = db.CreateContext())
        {
            if (seed)
            {
                await CrmMasterDataSeeder.SeedAsync(ctx, NullLogger.Instance);
            }

            ctx.MstDepartments.Add(crm);
            await ctx.SaveChangesAsync();
            await CrmTestData.GrantAsync(ctx, await CrmTestData.AddPermissionAsync(ctx, "CrmSurvey", "ManageQuestionnaire"), crm.Id, kepalaPosition);
            await CrmTestData.GrantAsync(ctx, await CrmTestData.AddPermissionAsync(ctx, "CrmSurvey", "Read"), crm.Id, petugasPosition);

            kepala = await CrmTestData.AddUserAsync(ctx);
            await CrmTestData.PlaceAsync(ctx, kepala, crm.Id, kepalaPosition, isPrimary: true);
            petugas = await CrmTestData.AddUserAsync(ctx);
            await CrmTestData.PlaceAsync(ctx, petugas, crm.Id, petugasPosition, isPrimary: true);
        }

        var context = db.CreateContext();
        var loggerFactory = LoggerFactory.Create(b => b.AddProvider(logs));
        var logger = new LoggerService(loggerFactory.CreateLogger<LoggerService>(), new HttpContextAccessor());
        var userManager = new UserManager<ApplicationUser>(
            new UserStore<ApplicationUser, ApplicationRole, ApplicationDbContext, Guid>(context),
            Options.Create(new IdentityOptions()),
            new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null!,
            NullLogger<UserManager<ApplicationUser>>.Instance);
        var access = new AccessPermissionService(
            context, userManager, new ConfigurationBuilder().AddInMemoryCollection().Build(), new TestHostEnvironment());

        return new Env
        {
            Db = db,
            Clock = clock,
            Context = context,
            Logger = logger,
            Access = access,
            Service = new CrmSurveyQuestionnaireService(context, logger, clock),
            Logs = logs,
            Kepala = kepala,
            Petugas = petugas
        };
    }

    /// <summary>Memasang lagi index unik tersaring INV-CRM-27 yang dilepas harness (PostgreSQL menegakkannya).</summary>
    private static async Task EnforceActiveIndexAsync(Env env)
    {
        using var ctx = env.Db.CreateContext();
        await ctx.Database.ExecuteSqlRawAsync("DROP INDEX IF EXISTS \"IX_CrmSurveyQuestionnaire_ActivePerArrivalType\";");
        await ctx.Database.ExecuteSqlRawAsync(
            "CREATE UNIQUE INDEX \"IX_CrmSurveyQuestionnaire_ActivePerArrivalType\" ON \"CrmSurveyQuestionnaire\" (\"ArrivalType\") WHERE \"Status\" = 2;");
    }

    private static ClaimsPrincipal As(Guid userId) =>
        new(new ClaimsIdentity([new Claim("user_id", userId.ToString())], "uji"));

    private static int Status(IActionResult result) => Assert.IsAssignableFrom<ObjectResult>(result).StatusCode!.Value;

    private static string Message(IActionResult result) =>
        Assert.IsType<ApiResponse<object>>(Assert.IsAssignableFrom<ObjectResult>(result).Value).Message!;

    private static T Data<T>(IActionResult result)
    {
        var value = Assert.IsAssignableFrom<ObjectResult>(result).Value;
        if (value is ApiResponse<object> failure)
        {
            Assert.Fail($"Diharapkan sukses, tetapi {failure.StatusCode}: {failure.Message}");
        }

        return Assert.IsType<ApiResponse<T>>(value).Data!;
    }

    private static async Task<CrmSurveyQuestionnaire> SeededAsync(Env env, CrmArrivalType arrivalType)
    {
        using var ctx = env.Db.CreateContext();
        return await ctx.CrmSurveyQuestionnaires.AsNoTracking().SingleAsync(x => x.ArrivalType == arrivalType && x.VersionNumber == 1);
    }

    private static async Task<Guid> AddResponseAsync(Env env, Guid questionnaireId, CrmArrivalType arrivalType)
    {
        using var ctx = env.Db.CreateContext();
        var response = new CrmSurveyResponse
        {
            InvitationId = Guid.NewGuid(),
            QuestionnaireId = questionnaireId,
            FillChannel = CrmSurveyFillChannel.Tablet,
            SubmittedAt = Now.AddDays(-1),
            ArrivalType = arrivalType,
            ServiceUnitId = Guid.NewGuid(),
            ArrivalDate = new DateOnly(2026, 12, 16),
            NpsScore = 9,
            IkmScore = 87.5m,
            CreateDateTime = Now.AddDays(-1)
        };
        ctx.CrmSurveyResponses.Add(response);
        await ctx.SaveChangesAsync();
        return response.Id;
    }

    private static CrmQuestionnaireQuestionRequest Q(string code, CrmSurveyAnswerType type = CrmSurveyAnswerType.Likert, int? ikm = null, string? text = null, bool required = true) =>
        new() { QuestionCode = code, QuestionText = text ?? $"Pertanyaan {code}?", AnswerType = type, IkmElementNumber = ikm, IsRequired = required };

    private static async Task<List<(CrmQuestionnaireStatus Status, int Version, string Code)>> StatesAsync(Env env, CrmArrivalType arrivalType)
    {
        using var ctx = env.Db.CreateContext();
        return (await ctx.CrmSurveyQuestionnaires.AsNoTracking()
                .Where(x => x.ArrivalType == arrivalType)
                .OrderBy(x => x.QuestionnaireCode).ThenBy(x => x.VersionNumber)
                .Select(x => new { x.Status, x.VersionNumber, x.QuestionnaireCode })
                .ToListAsync())
            .Select(x => (x.Status, x.VersionNumber, x.QuestionnaireCode))
            .ToList();
    }

    private List<string> AuditLines(Env env) =>
        env.Logs.Entries.Select(x => x.Message).Where(x => x.Contains("Kuesioner", StringComparison.Ordinal) || x.Contains("kuesioner", StringComparison.Ordinal)).ToList();

    // ------------------------------------------------------------------
    // AT-97
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT97_versi_1_yang_dijawab_409_versi_2_dibuat_diaktifkan_dan_jawaban_lama_tetap_versi_1()
    {
        using var env = await CreateAsync();
        await EnforceActiveIndexAsync(env);
        var v1 = await SeededAsync(env, CrmArrivalType.Outpatient);
        var responseId = await AddResponseAsync(env, v1.Id, CrmArrivalType.Outpatient);
        var controller = env.Controller(env.Kepala);

        // Admin mengubah versi 1 yang sudah dijawab → 409 VAL-48, tanpa perubahan.
        var edit = await controller.UpdateQuestionnaire(v1.Id, new UpdateCrmQuestionnaireRequest
        {
            QuestionnaireName = "Survei Rawat Jalan diubah",
            Questions = [Q("U1", ikm: 1)],
            ExpectedRowVersion = v1.RowVersion
        }, default);
        Assert.Equal(409, Status(edit));
        Assert.Equal(CrmSurveyQuestionnaireService.QuestionnaireInUseMessage, Message(edit));

        var detailV1 = Data<CrmQuestionnaireDetailResponse>(await controller.GetQuestionnaire(v1.Id, default));
        Assert.Equal(("Survei Kepuasan Rawat Jalan", 11, 1, false, v1.RowVersion), (detailV1.QuestionnaireName, detailV1.Questions.Count, detailV1.ResponseCount, detailV1.IsEditable, detailV1.RowVersion));

        // Versi 2 disalin dari versi 1 → Draf IKM-RJ v2 dengan 11 pertanyaan yang sama.
        var created = await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest { CopyFromQuestionnaireId = v1.Id }, default);
        Assert.Equal(201, Status(created));
        var v2 = Data<CrmQuestionnaireDetailResponse>(created);
        Assert.Equal(("IKM-RJ", 2, CrmQuestionnaireStatus.Draft, "Draf", CrmArrivalType.Outpatient, "Rawat jalan", true, 0),
            (v2.QuestionnaireCode, v2.VersionNumber, v2.Status, v2.StatusName, v2.ArrivalType, v2.ArrivalTypeName, v2.IsEditable, v2.ResponseCount));
        Assert.Equal(detailV1.Questions.Select(x => (x.QuestionNumber, x.QuestionCode, x.QuestionText, x.AnswerType, x.IkmElementNumber, x.IsRequired)),
            v2.Questions.Select(x => (x.QuestionNumber, x.QuestionCode, x.QuestionText, x.AnswerType, x.IkmElementNumber, x.IsRequired)));
        Assert.DoesNotContain(v2.Questions, x => detailV1.Questions.Any(o => o.Id == x.Id));

        // Ubah Draf versi 2: teks U3 diganti, satu pertanyaan ditambah.
        var questions = v2.Questions.Select(x => Q(x.QuestionCode, x.AnswerType, x.IkmElementNumber, x.QuestionText, x.IsRequired)).ToList();
        questions[2].QuestionText = "Bagaimana pendapat Saudara tentang lama waktu tunggu di poliklinik?";
        questions.Insert(10, Q("PARKIR", text: "Bagaimana kemudahan parkir?", required: false));
        var updated = Data<CrmQuestionnaireDetailResponse>(await controller.UpdateQuestionnaire(v2.Id, new UpdateCrmQuestionnaireRequest
        {
            QuestionnaireName = "Survei Kepuasan Rawat Jalan 2027",
            Questions = questions,
            ExpectedRowVersion = v2.RowVersion
        }, default));
        Assert.Equal(12, updated.Questions.Count);
        Assert.Equal(Enumerable.Range(1, 12), updated.Questions.Select(x => x.QuestionNumber));
        Assert.Equal(("PARKIR", 11, (int?)null), (updated.Questions[10].QuestionCode, updated.Questions[10].QuestionNumber, updated.Questions[10].IkmElementNumber));
        Assert.Equal(("KOMENTAR", 12), (updated.Questions[11].QuestionCode, updated.Questions[11].QuestionNumber));
        Assert.NotEqual(v2.RowVersion, updated.RowVersion);

        // Aktifkan versi 2 → versi 1 Digantikan dalam transaksi yang sama.
        env.Clock.UtcNow = Now.AddMinutes(5);
        var activated = await controller.ActivateQuestionnaire(v2.Id, new RowVersionRequest { ExpectedRowVersion = updated.RowVersion }, default);
        var active = Data<CrmQuestionnaireDetailResponse>(activated);
        Assert.Equal(200, Status(activated));
        Assert.Equal((CrmQuestionnaireStatus.Active, Now.AddMinutes(5), env.Kepala, false),
            (active.Status, active.ActivatedAt!.Value, active.ActivatedByUserId!.Value, active.IsEditable));
        Assert.Equal(
            new[] { (CrmQuestionnaireStatus.Superseded, 1, "IKM-RJ"), (CrmQuestionnaireStatus.Active, 2, "IKM-RJ") },
            await StatesAsync(env, CrmArrivalType.Outpatient));

        // Jawaban lama tetap menunjuk versi 1; versi 1 tetap terbaca dengan isi lamanya dan tetap tidak dapat diubah atau diaktifkan lagi.
        using (var ctx = env.Db.CreateContext())
        {
            Assert.Equal(v1.Id, (await ctx.CrmSurveyResponses.AsNoTracking().SingleAsync(x => x.Id == responseId)).QuestionnaireId);
        }

        var oldVersion = Data<CrmQuestionnaireDetailResponse>(await controller.GetQuestionnaire(v1.Id, default));
        Assert.Equal((CrmQuestionnaireStatus.Superseded, "Digantikan", 11, 1), (oldVersion.Status, oldVersion.StatusName, oldVersion.Questions.Count, oldVersion.ResponseCount));
        Assert.Equal(detailV1.Questions[2].QuestionText, oldVersion.Questions[2].QuestionText);
        Assert.Equal(409, Status(await controller.UpdateQuestionnaire(v1.Id, new UpdateCrmQuestionnaireRequest
        {
            QuestionnaireName = "x",
            ExpectedRowVersion = oldVersion.RowVersion
        }, default)));
        var reactivate = await controller.ActivateQuestionnaire(v1.Id, new RowVersionRequest { ExpectedRowVersion = oldVersion.RowVersion }, default);
        Assert.Equal(409, Status(reactivate));
        Assert.Equal(CrmSurveyQuestionnaireService.SupersededCannotActivateMessage, Message(reactivate));

        // Versi Aktif tanpa jawaban pun tidak dapat diubah (state matrix: Aktif → Draf tidak sah) dan tidak diaktifkan dua kali.
        Assert.Equal(CrmSurveyQuestionnaireService.QuestionnaireInUseMessage, Message(await controller.UpdateQuestionnaire(v2.Id, new UpdateCrmQuestionnaireRequest
        {
            QuestionnaireName = "x",
            ExpectedRowVersion = active.RowVersion
        }, default)));
        Assert.Equal(CrmSurveyQuestionnaireService.AlreadyActiveMessage, Message(await controller.ActivateQuestionnaire(v2.Id, new RowVersionRequest { ExpectedRowVersion = active.RowVersion }, default)));

        // Daftar per jenis kedatangan: versi terbaru lebih dulu, hitungan jawaban dan pertanyaan.
        var list = Data<List<CrmQuestionnaireListItemResponse>>(await controller.GetQuestionnaires(new CrmQuestionnaireListQuery { ArrivalType = CrmArrivalType.Outpatient }, default));
        Assert.Equal(new[] { (2, CrmQuestionnaireStatus.Active, 12, 0), (1, CrmQuestionnaireStatus.Superseded, 11, 1) },
            list.Select(x => (x.VersionNumber, x.Status, x.QuestionCount, x.ResponseCount)));

        // Jenis kedatangan lain tidak tersentuh.
        Assert.Equal(new[] { (CrmQuestionnaireStatus.Active, 1, "IKM-IGD") }, await StatesAsync(env, CrmArrivalType.Emergency));

        var audit = AuditLines(env);
        Assert.Contains(audit, x => x.Contains($"Kuesioner IKM-RJ v2 (Rawat jalan) ({v2.Id}) dibuat sebagai Draf, 11 pertanyaan, menyalin IKM-RJ v1.", StringComparison.Ordinal));
        Assert.Contains(audit, x => x.Contains($"Draf kuesioner IKM-RJ v2 (Rawat jalan) ({v2.Id}) diubah: nama diganti, pertanyaan 11 → 12.", StringComparison.Ordinal));
        Assert.Contains(audit, x => x.Contains($"Kuesioner IKM-RJ v2 (Rawat jalan) ({v2.Id}) diaktifkan; IKM-RJ v1 menjadi Digantikan.", StringComparison.Ordinal));
        Assert.DoesNotContain(env.Logs.Entries, x => x.Message.Contains("waktu tunggu di poliklinik", StringComparison.Ordinal));
    }

    // ------------------------------------------------------------------
    // Aktivasi (VAL-48)
    // ------------------------------------------------------------------

    [Fact]
    public async Task Aktivasi_menolak_Draf_tanpa_pertanyaan_IKM_ganda_NPS_ganda_dan_versi_basi_tanpa_mengubah_apa_pun()
    {
        using var env = await CreateAsync();
        await EnforceActiveIndexAsync(env);
        var controller = env.Controller(env.Kepala);
        var before = await StatesAsync(env, CrmArrivalType.Emergency);

        async Task<CrmQuestionnaireDetailResponse> DraftAsync(List<CrmQuestionnaireQuestionRequest>? questions) =>
            Data<CrmQuestionnaireDetailResponse>(await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest
            {
                QuestionnaireCode = "IKM-IGD",
                QuestionnaireName = "Survei IGD baru",
                ArrivalType = CrmArrivalType.Emergency,
                Questions = questions
            }, default));

        var empty = await DraftAsync(null);
        Assert.Equal((2, 0), (empty.VersionNumber, empty.Questions.Count));
        var noQuestion = await controller.ActivateQuestionnaire(empty.Id, new RowVersionRequest { ExpectedRowVersion = empty.RowVersion }, default);
        Assert.Equal(409, Status(noQuestion));
        Assert.Equal(CrmSurveyQuestionnaireService.NoQuestionMessage, Message(noQuestion));

        var duplicateIkm = await DraftAsync([Q("U1", ikm: 1), Q("U3", ikm: 3), Q("U3B", ikm: 3), Q("NPS", CrmSurveyAnswerType.Nps)]);
        var ikm = await controller.ActivateQuestionnaire(duplicateIkm.Id, new RowVersionRequest { ExpectedRowVersion = duplicateIkm.RowVersion }, default);
        Assert.Equal(409, Status(ikm));
        Assert.Equal("Nomor unsur IKM 3 dipakai lebih dari satu pertanyaan (U3, U3B). Setiap unsur hanya boleh satu pertanyaan.", Message(ikm));

        var doubleNps = await DraftAsync([Q("U1", ikm: 1), Q("NPS", CrmSurveyAnswerType.Nps), Q("NPS2", CrmSurveyAnswerType.Nps)]);
        var nps = await controller.ActivateQuestionnaire(doubleNps.Id, new RowVersionRequest { ExpectedRowVersion = doubleNps.RowVersion }, default);
        Assert.Equal(409, Status(nps));
        Assert.Equal(CrmSurveyQuestionnaireService.MultipleNpsMessage, Message(nps));

        var valid = await DraftAsync([Q("U1", ikm: 1), Q("NPS", CrmSurveyAnswerType.Nps), Q("SARAN", CrmSurveyAnswerType.FreeText, required: false)]);
        var stale = await controller.ActivateQuestionnaire(valid.Id, new RowVersionRequest { ExpectedRowVersion = Guid.NewGuid() }, default);
        Assert.Equal(409, Status(stale));
        Assert.Equal(CrmSurveyQuestionnaireService.StaleRowVersionMessage, Message(stale));
        Assert.Equal(404, Status(await controller.ActivateQuestionnaire(Guid.NewGuid(), new RowVersionRequest { ExpectedRowVersion = valid.RowVersion }, default)));

        // Semua penolakan: versi 1 tetap Aktif, Draf tetap Draf dengan RowVersion yang sama, tidak ada audit aktivasi.
        var states = await StatesAsync(env, CrmArrivalType.Emergency);
        Assert.Equal(before[0], states[0]);
        Assert.All(states.Skip(1), x => Assert.Equal(CrmQuestionnaireStatus.Draft, x.Status));
        Assert.Equal(valid.RowVersion, Data<CrmQuestionnaireDetailResponse>(await controller.GetQuestionnaire(valid.Id, default)).RowVersion);
        Assert.DoesNotContain(AuditLines(env), x => x.Contains("diaktifkan", StringComparison.Ordinal));

        // Draf yang memenuhi syarat diaktifkan; Draf lain tetap Draf.
        Assert.Equal(200, Status(await controller.ActivateQuestionnaire(valid.Id, new RowVersionRequest { ExpectedRowVersion = valid.RowVersion }, default)));
        Assert.Equal(
            new[] { CrmQuestionnaireStatus.Superseded, CrmQuestionnaireStatus.Draft, CrmQuestionnaireStatus.Draft, CrmQuestionnaireStatus.Draft, CrmQuestionnaireStatus.Active },
            (await StatesAsync(env, CrmArrivalType.Emergency)).Select(x => x.Status));
    }

    [Fact]
    public async Task Jenis_kedatangan_tanpa_versi_Aktif_diaktifkan_tanpa_menggantikan_apa_pun()
    {
        using var env = await CreateAsync(seed: false);
        await EnforceActiveIndexAsync(env);
        var controller = env.Controller(env.Kepala);

        var draft = Data<CrmQuestionnaireDetailResponse>(await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest
        {
            QuestionnaireCode = " ikm-mcu ",
            QuestionnaireName = "  Survei MCU  ",
            ArrivalType = CrmArrivalType.MedicalCheckup,
            Questions = [Q(" u1 ", ikm: 1), Q("NPS", CrmSurveyAnswerType.Nps)]
        }, default));
        Assert.Equal(("IKM-MCU", 1, "Survei MCU", "U1"), (draft.QuestionnaireCode, draft.VersionNumber, draft.QuestionnaireName, draft.Questions[0].QuestionCode));

        var active = Data<CrmQuestionnaireDetailResponse>(await controller.ActivateQuestionnaire(draft.Id, new RowVersionRequest { ExpectedRowVersion = draft.RowVersion }, default));
        Assert.Equal(CrmQuestionnaireStatus.Active, active.Status);
        Assert.Contains(AuditLines(env), x => x.Contains($"Kuesioner IKM-MCU v1 (MCU) ({draft.Id}) diaktifkan; sebelumnya belum ada versi Aktif.", StringComparison.Ordinal));
    }

    // ------------------------------------------------------------------
    // INV-CRM-27: dua aktivasi berpacu
    // ------------------------------------------------------------------

    private static async Task<(CrmQuestionnaireDetailResponse A, CrmQuestionnaireDetailResponse B)> TwoDraftsAsync(Env env, CrmArrivalType arrivalType, string code)
    {
        var controller = env.Controller(env.Kepala);
        async Task<CrmQuestionnaireDetailResponse> OneAsync(string name) =>
            Data<CrmQuestionnaireDetailResponse>(await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest
            {
                QuestionnaireCode = code,
                QuestionnaireName = name,
                ArrivalType = arrivalType,
                Questions = [Q("U1", ikm: 1), Q("NPS", CrmSurveyAnswerType.Nps)]
            }, default));
        return (await OneAsync("Draf A"), await OneAsync("Draf B"));
    }

    [Fact]
    public async Task Dua_aktivasi_berpacu_menggantikan_versi_Aktif_yang_sama_yang_kedua_409_dan_hanya_satu_Aktif()
    {
        using var env = await CreateAsync();
        await EnforceActiveIndexAsync(env);
        var (a, b) = await TwoDraftsAsync(env, CrmArrivalType.Inpatient, "IKM-RI");

        // Petugas B memuat versi Aktif lama; tepat sebelum B menyimpan, petugas A mengaktifkan Draf A lebih dulu.
        using var contextB = env.Db.CreateContext(interceptor: new BeforeFirstTransaction(async () =>
        {
            using var contextA = env.Db.CreateContext();
            await env.NewService(contextA).ActivateAsync(a.Id, a.RowVersion, env.Kepala);
        }));
        var conflict = await Assert.ThrowsAsync<QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services.CrmConflictException>(
            () => env.NewService(contextB).ActivateAsync(b.Id, b.RowVersion, env.Kepala));
        Assert.Equal(CrmSurveyQuestionnaireService.StaleRowVersionMessage, conflict.Message);

        Assert.Equal(
            new[] { (CrmQuestionnaireStatus.Superseded, 1, "IKM-RI"), (CrmQuestionnaireStatus.Active, 2, "IKM-RI"), (CrmQuestionnaireStatus.Draft, 3, "IKM-RI") },
            await StatesAsync(env, CrmArrivalType.Inpatient));
    }

    [Fact]
    public async Task Dua_aktivasi_berpacu_tanpa_versi_Aktif_ditahan_index_unik_yang_kedua_409()
    {
        using var env = await CreateAsync(seed: false);
        await EnforceActiveIndexAsync(env);
        var (a, b) = await TwoDraftsAsync(env, CrmArrivalType.MedicalCheckup, "IKM-MCU");

        using var contextB = env.Db.CreateContext(interceptor: new BeforeFirstTransaction(async () =>
        {
            using var contextA = env.Db.CreateContext();
            await env.NewService(contextA).ActivateAsync(a.Id, a.RowVersion, env.Kepala);
        }));
        var conflict = await Assert.ThrowsAsync<QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services.CrmConflictException>(
            () => env.NewService(contextB).ActivateAsync(b.Id, b.RowVersion, env.Kepala));
        Assert.Equal("Kuesioner Aktif untuk MCU baru saja diganti petugas lain. Muat ulang lalu coba lagi.", conflict.Message);

        Assert.Equal(
            new[] { (CrmQuestionnaireStatus.Active, 1, "IKM-MCU"), (CrmQuestionnaireStatus.Draft, 2, "IKM-MCU") },
            await StatesAsync(env, CrmArrivalType.MedicalCheckup));
    }

    // ------------------------------------------------------------------
    // Buat dan ubah Draf
    // ------------------------------------------------------------------

    [Fact]
    public async Task Buat_Draf_validasi_isian_400_tanpa_menyimpan_dan_sumber_asing_404()
    {
        using var env = await CreateAsync();
        var controller = env.Controller(env.Kepala);
        var countBefore = await env.Context.CrmSurveyQuestionnaires.CountAsync();

        var invalid = await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest
        {
            QuestionnaireCode = "IKM RJ!",
            QuestionnaireName = " ",
            ArrivalType = (CrmArrivalType)9,
            Questions =
            [
                Q("U1", ikm: 1),
                Q("u1", ikm: 2),
                Q("U2", text: new string('a', 501)),
                Q("NPS", CrmSurveyAnswerType.Nps, ikm: 4),
                Q("U10", ikm: 10),
                Q("X", (CrmSurveyAnswerType)7),
                Q("")
            ]
        }, default);
        Assert.Equal(400, Status(invalid));
        var body = Assert.IsType<ApiResponse<object>>(Assert.IsAssignableFrom<ObjectResult>(invalid).Value);
        var errors = ((IReadOnlyList<QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services.CrmFieldError>)body.Errors!.GetType().GetProperty("errors")!.GetValue(body.Errors)!)
            .Select(x => x.Field).ToList();
        Assert.Equal(
            new[]
            {
                "QuestionnaireCode", "QuestionnaireName", "ArrivalType",
                "Questions[1].QuestionCode", "Questions[2].QuestionText", "Questions[3].IkmElementNumber",
                "Questions[4].IkmElementNumber", "Questions[5].AnswerType", "Questions[6].QuestionCode"
            },
            errors);

        var tooMany = await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest
        {
            QuestionnaireCode = "IKM-X",
            QuestionnaireName = "Terlalu banyak",
            ArrivalType = CrmArrivalType.Outpatient,
            Questions = Enumerable.Range(1, 51).Select(i => Q($"Q{i}")).ToList()
        }, default);
        Assert.Equal((400, "Kuesioner paling banyak 50 pertanyaan."), (Status(tooMany), Message(tooMany)));

        // Kode yang sudah dipakai jenis kedatangan lain.
        var otherArrival = await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest
        {
            QuestionnaireCode = "IKM-RJ",
            QuestionnaireName = "Salah jenis",
            ArrivalType = CrmArrivalType.Emergency
        }, default);
        Assert.Equal((400, "Kode kuesioner IKM-RJ dipakai untuk Rawat jalan. Pakai kode lain untuk IGD."), (Status(otherArrival), Message(otherArrival)));

        // Menyalin ke kode sumber dengan jenis kedatangan lain juga ditolak.
        var v1 = await SeededAsync(env, CrmArrivalType.Outpatient);
        Assert.Equal(400, Status(await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest
        {
            CopyFromQuestionnaireId = v1.Id,
            ArrivalType = CrmArrivalType.Inpatient
        }, default)));

        var unknownSource = await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest { CopyFromQuestionnaireId = Guid.NewGuid() }, default);
        Assert.Equal((404, "Kuesioner sumber tidak ditemukan."), (Status(unknownSource), Message(unknownSource)));

        using var verify = env.Db.CreateContext();
        Assert.Equal(countBefore, await verify.CrmSurveyQuestionnaires.CountAsync());
        Assert.Empty(AuditLines(env));
    }

    [Fact]
    public async Task Salin_ke_kode_baru_dengan_jenis_kedatangan_lain_mulai_versi_1_dan_kode_lama_lanjut_bernomor()
    {
        using var env = await CreateAsync();
        var controller = env.Controller(env.Kepala);
        var rj = await SeededAsync(env, CrmArrivalType.Outpatient);

        var copy = Data<CrmQuestionnaireDetailResponse>(await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest
        {
            CopyFromQuestionnaireId = rj.Id,
            QuestionnaireCode = "IKM-RJ-ANAK",
            QuestionnaireName = "Survei Poli Anak",
            ArrivalType = CrmArrivalType.Outpatient,
            Questions = [Q("U1", ikm: 1, text: "Pertanyaan khusus anak?")]
        }, default));
        Assert.Equal(("IKM-RJ-ANAK", 1, "Survei Poli Anak", 1), (copy.QuestionnaireCode, copy.VersionNumber, copy.QuestionnaireName, copy.Questions.Count));

        var igd = await SeededAsync(env, CrmArrivalType.Emergency);
        var igdCopy = Data<CrmQuestionnaireDetailResponse>(await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest
        {
            CopyFromQuestionnaireId = igd.Id,
            QuestionnaireCode = "IKM-RI-BARU",
            ArrivalType = CrmArrivalType.Inpatient
        }, default));
        Assert.Equal(("IKM-RI-BARU", 1, CrmArrivalType.Inpatient, "Survei Kepuasan IGD", 11),
            (igdCopy.QuestionnaireCode, igdCopy.VersionNumber, igdCopy.ArrivalType, igdCopy.QuestionnaireName, igdCopy.Questions.Count));

        var second = Data<CrmQuestionnaireDetailResponse>(await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest { CopyFromQuestionnaireId = rj.Id }, default));
        var third = Data<CrmQuestionnaireDetailResponse>(await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest { CopyFromQuestionnaireId = second.Id }, default));
        Assert.Equal((2, 3), (second.VersionNumber, third.VersionNumber));

        var drafts = Data<List<CrmQuestionnaireListItemResponse>>(await controller.GetQuestionnaires(new CrmQuestionnaireListQuery { Status = CrmQuestionnaireStatus.Draft }, default));
        Assert.Equal(
            new[] { ("IKM-RJ", 3), ("IKM-RJ", 2), ("IKM-RJ-ANAK", 1), ("IKM-RI-BARU", 1) },
            drafts.Select(x => (x.QuestionnaireCode, x.VersionNumber)));
        Assert.All(drafts, x => Assert.True(x.IsEditable));

        var all = Data<List<CrmQuestionnaireListItemResponse>>(await controller.GetQuestionnaires(new CrmQuestionnaireListQuery(), default));
        Assert.Equal(8, all.Count);
        Assert.Equal(4, all.Count(x => x.Status == CrmQuestionnaireStatus.Active));
    }

    [Fact]
    public async Task Ubah_Draf_menukar_kode_mengosongkan_mempertahankan_pertanyaan_dan_menolak_versi_basi_atau_id_asing()
    {
        using var env = await CreateAsync();
        var controller = env.Controller(env.Kepala);
        var draft = Data<CrmQuestionnaireDetailResponse>(await controller.CreateQuestionnaire(new CreateCrmQuestionnaireRequest
        {
            QuestionnaireCode = "IKM-RI",
            QuestionnaireName = "Draf RI",
            ArrivalType = CrmArrivalType.Inpatient,
            Questions = [Q("U1", ikm: 1, text: "Satu?"), Q("U2", ikm: 2, text: "Dua?")]
        }, default));

        // Kode U1 dan U2 bertukar tempat: index unik (QuestionnaireId, QuestionCode) tidak bentrok karena pertanyaan lama dihapus lebih dulu.
        var swapped = Data<CrmQuestionnaireDetailResponse>(await controller.UpdateQuestionnaire(draft.Id, new UpdateCrmQuestionnaireRequest
        {
            QuestionnaireName = "Draf RI",
            Questions = [Q("U2", ikm: 2, text: "Dua?"), Q("U1", ikm: 1, text: "Satu?")],
            ExpectedRowVersion = draft.RowVersion
        }, default));
        Assert.Equal(new[] { (1, "U2"), (2, "U1") }, swapped.Questions.Select(x => (x.QuestionNumber, x.QuestionCode)));

        // Questions null: hanya nama yang berubah.
        var renamed = Data<CrmQuestionnaireDetailResponse>(await controller.UpdateQuestionnaire(draft.Id, new UpdateCrmQuestionnaireRequest
        {
            QuestionnaireName = "Draf RI baru",
            ExpectedRowVersion = swapped.RowVersion
        }, default));
        Assert.Equal("Draf RI baru", renamed.QuestionnaireName);
        Assert.Equal(new[] { "U2", "U1" }, renamed.Questions.Select(x => x.QuestionCode));
        Assert.Equal(swapped.Questions.Select(x => x.Id), renamed.Questions.Select(x => x.Id));

        // Versi basi dan id asing.
        var stale = await controller.UpdateQuestionnaire(draft.Id, new UpdateCrmQuestionnaireRequest
        {
            QuestionnaireName = "Ditimpa",
            Questions = [],
            ExpectedRowVersion = swapped.RowVersion
        }, default);
        Assert.Equal((409, CrmSurveyQuestionnaireService.StaleRowVersionMessage), (Status(stale), Message(stale)));
        Assert.Equal(404, Status(await controller.UpdateQuestionnaire(Guid.NewGuid(), new UpdateCrmQuestionnaireRequest { QuestionnaireName = "x" }, default)));
        Assert.Equal(404, Status(await controller.GetQuestionnaire(Guid.NewGuid(), default)));

        // Isian salah: 400 dan tidak tersimpan.
        var invalid = await controller.UpdateQuestionnaire(draft.Id, new UpdateCrmQuestionnaireRequest
        {
            QuestionnaireName = new string('n', 151),
            Questions = [],
            ExpectedRowVersion = renamed.RowVersion
        }, default);
        Assert.Equal(400, Status(invalid));
        var unchanged = Data<CrmQuestionnaireDetailResponse>(await controller.GetQuestionnaire(draft.Id, default));
        Assert.Equal((renamed.RowVersion, 2), (unchanged.RowVersion, unchanged.Questions.Count));

        // Daftar kosong: semua pertanyaan dihapus.
        var emptied = Data<CrmQuestionnaireDetailResponse>(await controller.UpdateQuestionnaire(draft.Id, new UpdateCrmQuestionnaireRequest
        {
            QuestionnaireName = "Draf RI baru",
            Questions = [],
            ExpectedRowVersion = renamed.RowVersion
        }, default));
        Assert.Empty(emptied.Questions);
        using (var ctx = env.Db.CreateContext())
        {
            Assert.Equal(0, await ctx.CrmSurveyQuestions.CountAsync(x => x.QuestionnaireId == draft.Id));
        }

        var audit = AuditLines(env);
        Assert.Contains(audit, x => x.Contains("diubah: nama tetap, pertanyaan 2 → 2.", StringComparison.Ordinal));
        Assert.Contains(audit, x => x.Contains("diubah: nama diganti, pertanyaan tidak diubah.", StringComparison.Ordinal));
        Assert.Contains(audit, x => x.Contains("diubah: nama tetap, pertanyaan 2 → 0.", StringComparison.Ordinal));
        Assert.DoesNotContain(audit, x => x.Contains("Satu?", StringComparison.Ordinal));
    }

    // ------------------------------------------------------------------
    // Izin (permission-audit-matrix v3)
    // ------------------------------------------------------------------

    private static async Task<int?> AuthorizeAsync(Env env, string action, Guid userId)
    {
        var method = typeof(CrmSurveyQuestionnairesController).GetMethod(action)!;
        var arguments = method.GetCustomAttribute<AccessPermissionAttribute>()!.Arguments!.Cast<string>().ToArray();
        var filter = new AccessPermissionFilter(env.Access, env.Logger, arguments[0], arguments[1], arguments[2], arguments[3]);
        var context = new AuthorizationFilterContext(
            new ActionContext(new DefaultHttpContext { User = As(userId) }, new RouteData(), new ActionDescriptor()),
            new List<IFilterMetadata>());

        await filter.OnAuthorizationAsync(context);
        return context.Result is null ? null : Assert.IsAssignableFrom<ObjectResult>(context.Result).StatusCode;
    }

    [Fact]
    public async Task Izin_endpoint_kuesioner_ManageQuestionnaire_dan_ditegakkan_pemeriksa_asli()
    {
        var controllerAttribute = typeof(CrmSurveyQuestionnairesController).GetCustomAttribute<AccessControllerAttribute>()!;
        Assert.Equal(("CORPORATE_CRM_SURVEY", "CrmSurvey"), (controllerAttribute.ModuleCode, controllerAttribute.ControllerName));
        Assert.Equal("api/v1/corporate/customer-relationship-management/survey-questionnaires",
            typeof(CrmSurveyQuestionnairesController).GetCustomAttribute<RouteAttribute>()!.Template);

        var expected = new Dictionary<string, (string Verb, string? Route)>
        {
            [nameof(CrmSurveyQuestionnairesController.GetQuestionnaires)] = ("GET", null),
            [nameof(CrmSurveyQuestionnairesController.GetQuestionnaire)] = ("GET", "{id:guid}"),
            [nameof(CrmSurveyQuestionnairesController.CreateQuestionnaire)] = ("POST", null),
            [nameof(CrmSurveyQuestionnairesController.UpdateQuestionnaire)] = ("PUT", "{id:guid}"),
            [nameof(CrmSurveyQuestionnairesController.ActivateQuestionnaire)] = ("POST", "{id:guid}/activate")
        };

        var actions = typeof(CrmSurveyQuestionnairesController).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        Assert.Equal(expected.Keys.OrderBy(x => x), actions.Select(x => x.Name).OrderBy(x => x));
        foreach (var (name, value) in expected)
        {
            var method = typeof(CrmSurveyQuestionnairesController).GetMethod(name)!;
            Assert.Equal(new[] { "CrmSurvey", "ManageQuestionnaire" }, method.GetCustomAttribute<AccessPermissionAttribute>()!.Arguments!.Take(2).Cast<string>());
            var accessAction = method.GetCustomAttribute<AccessActionAttribute>()!;
            Assert.Equal(("ManageQuestionnaire", "Update"), (accessAction.ActionName, accessAction.AccessType));
            var http = method.GetCustomAttributes().OfType<Microsoft.AspNetCore.Mvc.Routing.HttpMethodAttribute>().Single();
            Assert.Equal((value.Verb, value.Route), (http.HttpMethods.Single(), http.Template));
            Assert.Null(method.GetCustomAttribute<Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute>());
        }

        using var env = await CreateAsync();
        foreach (var name in expected.Keys)
        {
            Assert.Null(await AuthorizeAsync(env, name, env.Kepala));
            Assert.Equal(403, await AuthorizeAsync(env, name, env.Petugas));
        }
    }

    [Fact]
    public void Endpoint_kuesioner_lolos_PermissionRegistryValidator()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(new DiagnosticListener("uji"));
        services.AddSingleton<DiagnosticSource>(sp => sp.GetRequiredService<DiagnosticListener>());
        services.AddControllers().AddApplicationPart(typeof(CrmSurveyQuestionnairesController).Assembly);
        using var provider = services.BuildServiceProvider();
        var actions = provider.GetRequiredService<IActionDescriptorCollectionProvider>();

        var result = new PermissionRegistryValidator(actions, NullLogger<PermissionRegistryValidator>.Instance)
            .ValidateAndReport(throwOnFailure: false);
        var findings = result.UnregisterableEndpoints
            .Concat(result.DuplicateResourceIdentities)
            .Concat(result.InvalidAccessTypes)
            .Concat(result.UnenforcedEndpoints)
            .Concat(result.NakedBusinessEndpoints)
            .Where(x => x.Contains("CrmSurvey", StringComparison.Ordinal) || x.Contains("CustomerRelationshipManagement", StringComparison.Ordinal))
            .ToList();

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
        Assert.Equal(5, actions.ActionDescriptors.Items.Count(x =>
            x.DisplayName != null && x.DisplayName.Contains(".Survey.Controllers.CrmSurveyQuestionnairesController.", StringComparison.Ordinal)));
    }
}

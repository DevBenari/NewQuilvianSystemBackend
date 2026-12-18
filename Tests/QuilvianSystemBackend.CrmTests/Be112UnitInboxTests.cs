using System.Diagnostics;
using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Seeders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Controllers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Filters;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;
using QuilvianSystemBackend.Tests.Crm.Infrastructure;

namespace QuilvianSystemBackend.Tests.Crm;

/// <summary>
/// BE-CRM-112: kotak masuk unit. AT-88 (departemen lain 404), AT-89 (unit menutup 403), AT-90 (jawab,
/// dikembalikan, jawab ulang), VAL-65, VAL-17, VAL-42, cakupan dengan beberapa penempatan, superadmin,
/// pengalihan unit, privasi pelapor, izin endpoint, dan audit. Pemeriksaan izin memakai
/// <see cref="AccessPermissionService"/> dan <see cref="AccessPermissionFilter"/> asli di basis data uji.
/// </summary>
public class Be112UnitInboxTests
{
    /// <summary>Senin 14 Des 2026 10.30 WIB.</summary>
    private static readonly DateTime Now = Wib(2026, 12, 14, 10, 30);

    private const string Secret = "RAHASIA";
    private const string ReporterName = "Ani Lestari";
    private const string ReporterContact = "081234567890";
    private const string ReporterRelationship = "Keponakan";
    private const string ReturnReason = "Penyebab belum dijelaskan, mohon dilengkapi.";

    private static DateTime Wib(int y, int m, int d, int h, int min) => CrmTime.WibToUtc(new DateOnly(y, m, d), new TimeOnly(h, min));

    // ------------------------------------------------------------------
    // Perangkat uji
    // ------------------------------------------------------------------

    private sealed class Clock(DateTime utcNow) : TimeProvider
    {
        public DateTime UtcNow { get; set; } = utcNow;
        public override DateTimeOffset GetUtcNow() => new(DateTime.SpecifyKind(UtcNow, DateTimeKind.Utc));
    }

    private sealed class Factory(TestDatabase db) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => db.CreateContext();
    }

    private sealed class TestHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = "Development";
        public string ApplicationName { get; set; } = "CrmTests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }

    /// <summary>Layanan di atas satu konteks basis data. Konteks kedua dipakai untuk uji tabrakan versi.</summary>
    private sealed class Services : IDisposable
    {
        public Services(TestDatabase db, Clock clock, Be104SchedulerTests.CapturingLoggerProvider logs)
        {
            Context = db.CreateContext();
            var loggerFactory = LoggerFactory.Create(b => b.AddProvider(logs));
            Logger = new LoggerService(loggerFactory.CreateLogger<LoggerService>(), new HttpContextAccessor());
            var userManager = new UserManager<ApplicationUser>(
                new UserStore<ApplicationUser, ApplicationRole, ApplicationDbContext, Guid>(Context),
                Options.Create(new IdentityOptions()),
                new PasswordHasher<ApplicationUser>(),
                Array.Empty<IUserValidator<ApplicationUser>>(),
                Array.Empty<IPasswordValidator<ApplicationUser>>(),
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                null!,
                NullLogger<UserManager<ApplicationUser>>.Instance);
            Access = new AccessPermissionService(
                Context, userManager, new ConfigurationBuilder().AddInMemoryCollection().Build(), new TestHostEnvironment());

            var patients = new CrmPatientReadService(Context);
            Query = new CrmServiceComplaintQueryService(Context, patients, clock);
            Crm = new CrmServiceComplaintService(
                Context,
                Query,
                new CrmWorkingDayCalculator(Context),
                new CrmNumberingService(new NumberSeriesAllocator(new Factory(db))),
                patients,
                CrmTestData.AlertService(Context),
                Logger,
                clock);
            Unit = new CrmServiceComplaintUnitService(Context, new CrmDepartmentScopeService(Context, Access), Logger, clock);
        }

        public ApplicationDbContext Context { get; }
        public LoggerService Logger { get; }
        public AccessPermissionService Access { get; }
        public CrmServiceComplaintQueryService Query { get; }
        public CrmServiceComplaintService Crm { get; }
        public CrmServiceComplaintUnitService Unit { get; }

        public void Dispose() => Context.Dispose();
    }

    private sealed class Env : IDisposable
    {
        public required TestDatabase Db { get; init; }
        public required Clock Clock { get; init; }
        public required Services S { get; init; }
        public Be104SchedulerTests.CapturingLoggerProvider Logs { get; init; } = new();

        public Guid PoliAnak { get; init; }
        public Guid Kebersihan { get; init; }

        /// <summary>Petugas CRM: Read, Create, Update, Close pengaduan.</summary>
        public Guid Officer { get; init; }

        /// <summary>Kepala Poli Anak: unit Read + Respond di Poli Anak.</summary>
        public Guid Nabila { get; init; }

        /// <summary>Kepala Kebersihan: unit Read + Respond di Kebersihan.</summary>
        public Guid KepalaKebersihan { get; init; }

        /// <summary>Staf Poli Anak: unit Read saja.</summary>
        public Guid StafPoliAnak { get; init; }

        /// <summary>Staf Poli Anak (penempatan utama) + Kepala Kebersihan (penempatan sekunder).</summary>
        public Guid DuaPenempatan { get; init; }

        /// <summary>Kepala Poli Anak yang penempatannya sudah berakhir.</summary>
        public Guid Berakhir { get; init; }

        public Guid SuperAdmin { get; init; }

        public Services Second() => new(Db, Clock, Logs);

        public void Dispose()
        {
            S.Dispose();
            Db.Dispose();
        }
    }

    private static async Task<Env> CreateAsync()
    {
        var db = TestDatabase.Create();
        var clock = new Clock(Now);
        var logs = new Be104SchedulerTests.CapturingLoggerProvider();

        var poliAnak = new MstDepartment { DepartmentCode = "PAN", DepartmentName = "Poli Anak" };
        var kebersihan = new MstDepartment { DepartmentCode = "KBR", DepartmentName = "Kebersihan" };
        var crm = new MstDepartment { DepartmentCode = "CRM", DepartmentName = "Customer Service" };
        var kepala = Guid.NewGuid();
        var staf = Guid.NewGuid();
        var petugas = Guid.NewGuid();

        Guid officer, nabila, kepalaKebersihan, stafPoliAnak, duaPenempatan, berakhir, superAdmin;
        using (var ctx = db.CreateContext())
        {
            await CrmMasterDataSeeder.SeedAsync(ctx, NullLogger.Instance);
            ctx.MstDepartments.AddRange(poliAnak, kebersihan, crm);
            await ctx.SaveChangesAsync();

            var unitRead = await CrmTestData.AddPermissionAsync(ctx, "CrmServiceComplaintUnit", "Read");
            var unitRespond = await CrmTestData.AddPermissionAsync(ctx, "CrmServiceComplaintUnit", "Respond");
            foreach (var department in new[] { poliAnak.Id, kebersihan.Id })
            {
                await CrmTestData.GrantAsync(ctx, unitRead, department, kepala);
                await CrmTestData.GrantAsync(ctx, unitRespond, department, kepala);
            }

            await CrmTestData.GrantAsync(ctx, unitRead, poliAnak.Id, staf);

            foreach (var action in new[] { "Read", "Create", "Update", "Close" })
            {
                await CrmTestData.GrantAsync(ctx, await CrmTestData.AddPermissionAsync(ctx, "CrmServiceComplaint", action), crm.Id, petugas);
            }

            officer = await CrmTestData.AddUserAsync(ctx);
            await CrmTestData.PlaceAsync(ctx, officer, crm.Id, petugas, isPrimary: true);

            nabila = await CrmTestData.AddUserAsync(ctx);
            await CrmTestData.PlaceAsync(ctx, nabila, poliAnak.Id, kepala, isPrimary: true);

            kepalaKebersihan = await CrmTestData.AddUserAsync(ctx);
            await CrmTestData.PlaceAsync(ctx, kepalaKebersihan, kebersihan.Id, kepala, isPrimary: true);

            stafPoliAnak = await CrmTestData.AddUserAsync(ctx);
            await CrmTestData.PlaceAsync(ctx, stafPoliAnak, poliAnak.Id, staf, isPrimary: true);

            duaPenempatan = await CrmTestData.AddUserAsync(ctx);
            await CrmTestData.PlaceAsync(ctx, duaPenempatan, poliAnak.Id, staf, isPrimary: true);
            await CrmTestData.PlaceAsync(ctx, duaPenempatan, kebersihan.Id, kepala, isPrimary: false);

            berakhir = await CrmTestData.AddUserAsync(ctx);
            await CrmTestData.PlaceAsync(ctx, berakhir, poliAnak.Id, kepala, isPrimary: true,
                p => p.EffectiveEndDate = Wib(2026, 11, 30, 0, 0));

            superAdmin = await CrmTestData.AddUserAsync(ctx);
            var admin = await ctx.Users.SingleAsync(x => x.Id == superAdmin);
            admin.UserType = UserType.SuperAdmin;
            await ctx.SaveChangesAsync();
        }

        return new Env
        {
            Db = db,
            Clock = clock,
            Logs = logs,
            S = new Services(db, clock, logs),
            PoliAnak = poliAnak.Id,
            Kebersihan = kebersihan.Id,
            Officer = officer,
            Nabila = nabila,
            KepalaKebersihan = kepalaKebersihan,
            StafPoliAnak = stafPoliAnak,
            DuaPenempatan = duaPenempatan,
            Berakhir = berakhir,
            SuperAdmin = superAdmin
        };
    }

    private static ClaimsPrincipal As(Guid userId) =>
        new(new ClaimsIdentity([new Claim("user_id", userId.ToString())], "uji"));

    private static CrmServiceComplaintUnitController UnitController(CrmServiceComplaintUnitService service, Guid userId) =>
        new(service)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = As(userId) } }
        };

    private static int Status(IActionResult result) => Assert.IsAssignableFrom<ObjectResult>(result).StatusCode!.Value;

    private static string Message(IActionResult result) =>
        Assert.IsType<ApiResponse<object>>(Assert.IsAssignableFrom<ObjectResult>(result).Value).Message!;

    private static T Data<T>(IActionResult result) =>
        Assert.IsType<ApiResponse<T>>(Assert.IsAssignableFrom<ObjectResult>(result).Value).Data!;

    private static async Task<Guid> CategoryAsync(ApplicationDbContext ctx) =>
        (await ctx.MstCrmComplaintCategories.AsNoTracking().FirstAsync(x => x.CategoryCode == "FAS")).Id;

    private static async Task<CrmComplaintDetailResponse> FamilyAsync(Env env, CrmComplaintLevel level = CrmComplaintLevel.Yellow) =>
        await env.S.Crm.CreateAsync(new CreateCrmComplaintRequest
        {
            ReceivedAt = Wib(2026, 12, 14, 10, 0),
            IntakeChannel = CrmComplaintIntakeChannel.Direct,
            ReporterType = CrmComplaintReporterType.FamilyOrVisitor,
            ReporterName = ReporterName,
            ReporterRelationship = ReporterRelationship,
            ReporterContact = ReporterContact,
            Description = "Perawat Poli Anak berbicara kasar saat pendaftaran ulang.",
            CategoryId = await CategoryAsync(env.S.Context),
            Level = level
        }, env.Officer);

    private static async Task<Guid> RvAsync(Env env, Guid id)
    {
        using var ctx = env.Db.CreateContext();
        return await ctx.CrmServiceComplaints.AsNoTracking().Where(x => x.Id == id).Select(x => x.RowVersion).SingleAsync();
    }

    private static async Task<CrmComplaintDetailResponse> ForwardAsync(Env env, Guid id, Guid departmentId) =>
        await env.S.Crm.ForwardAsync(id, new ForwardCrmComplaintRequest
        {
            DepartmentId = departmentId,
            ExpectedRowVersion = await RvAsync(env, id)
        }, env.Officer);

    private static async Task<CrmComplaintDetailResponse> ForwardedAsync(Env env, Guid departmentId, CrmComplaintLevel level = CrmComplaintLevel.Yellow)
    {
        var created = await FamilyAsync(env, level);
        return await ForwardAsync(env, created.Id, departmentId);
    }

    private static async Task<SubmitCrmUnitResponseRequest> AnswerAsync(Env env, Guid id, string cause = "Perawat kelelahan karena antrean RAHASIA panjang.") =>
        new()
        {
            Cause = cause,
            ActionTaken = "Perawat sudah dibina kepala ruangan.",
            Resolution = "Jadwal jaga ditambah satu perawat pada jam sibuk.",
            ExpectedRowVersion = await RvAsync(env, id)
        };

    // ------------------------------------------------------------------
    // AT-88 / DSN-CRM-07 / 25.3: departemen lain 404
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT88_unit_Poli_Anak_membuka_pengaduan_Kebersihan_404_tanpa_menyebut_departemen()
    {
        using var env = await CreateAsync();
        var kebersihan = await ForwardedAsync(env, env.Kebersihan);
        var poliAnak = await ForwardedAsync(env, env.PoliAnak);
        var controller = UnitController(env.S.Unit, env.Nabila);

        var detail = await controller.GetDetail(kebersihan.Id, default);
        Assert.Equal(404, Status(detail));
        Assert.Equal(CrmServiceComplaintUnitService.NotFoundMessage, Message(detail));
        Assert.DoesNotContain("Kebersihan", Message(detail), StringComparison.Ordinal);

        // Menjawab pengaduan departemen lain juga 404, dan tidak ada jawaban yang tercatat.
        var respond = await controller.SubmitResponse(kebersihan.Id, await AnswerAsync(env, kebersihan.Id), default);
        Assert.Equal(404, Status(respond));
        Assert.False(await env.S.Context.CrmServiceComplaintResponses.AnyAsync(x => x.ComplaintId == kebersihan.Id));

        // Pengaduan departemen sendiri tetap terbuka (contoh 25.3: Nabila tetap dapat menjawab PGD Poli Anak).
        Assert.Equal(200, Status(await controller.GetDetail(poliAnak.Id, default)));
        var list = Data<PagedResult<CrmUnitComplaintListItemResponse>>(await controller.GetList(new CrmUnitComplaintListQuery(), default));
        Assert.Equal(new[] { poliAnak.Id }, list.Items.Select(x => x.Id));
        Assert.Equal(1, list.TotalData);

        // Kontrol: kepala Kebersihan melihat pengaduan Kebersihan, tidak melihat Poli Anak.
        var kebersihanController = UnitController(env.S.Unit, env.KepalaKebersihan);
        Assert.Equal(200, Status(await kebersihanController.GetDetail(kebersihan.Id, default)));
        Assert.Equal(404, Status(await kebersihanController.GetDetail(poliAnak.Id, default)));
    }

    [Fact]
    public async Task Pengaduan_Diterima_belum_diteruskan_dan_id_tak_dikenal_404()
    {
        using var env = await CreateAsync();
        var received = await FamilyAsync(env);
        var controller = UnitController(env.S.Unit, env.SuperAdmin);

        Assert.Equal(404, Status(await controller.GetDetail(received.Id, default)));
        Assert.Equal(404, Status(await controller.GetDetail(Guid.NewGuid(), default)));
        Assert.Equal(404, Status(await controller.SubmitResponse(received.Id, await AnswerAsync(env, received.Id), default)));
        Assert.Empty(Data<PagedResult<CrmUnitComplaintListItemResponse>>(await controller.GetList(new CrmUnitComplaintListQuery(), default)).Items);
    }

    // ------------------------------------------------------------------
    // AT-89: akun unit menutup → 403 (pemeriksa izin asli)
    // ------------------------------------------------------------------

    private static async Task<int?> AuthorizeAsync(Env env, MethodInfo action, Guid userId)
    {
        var permission = action.GetCustomAttribute<AccessPermissionAttribute>()!;
        var arguments = permission.Arguments!.Cast<string>().ToArray();
        var filter = new AccessPermissionFilter(env.S.Access, env.S.Logger, arguments[0], arguments[1], arguments[2], arguments[3]);
        var context = new AuthorizationFilterContext(
            new ActionContext(new DefaultHttpContext { User = As(userId) }, new RouteData(), new ActionDescriptor()),
            new List<IFilterMetadata>());

        await filter.OnAuthorizationAsync(context);
        return context.Result is null ? null : Assert.IsAssignableFrom<ObjectResult>(context.Result).StatusCode;
    }

    [Fact]
    public async Task AT89_akun_unit_memanggil_close_403_petugas_CRM_lolos()
    {
        using var env = await CreateAsync();
        var close = typeof(CrmServiceComplaintsController).GetMethod(nameof(CrmServiceComplaintsController.Close))!;
        var closeAsDuplicate = typeof(CrmServiceComplaintsController).GetMethod(nameof(CrmServiceComplaintsController.CloseAsDuplicate))!;
        var respond = typeof(CrmServiceComplaintUnitController).GetMethod(nameof(CrmServiceComplaintUnitController.SubmitResponse))!;

        // Akun unit (Read + Respond) tanpa CrmServiceComplaint : Close.
        Assert.Equal(403, await AuthorizeAsync(env, close, env.Nabila));
        Assert.Equal(403, await AuthorizeAsync(env, closeAsDuplicate, env.Nabila));
        Assert.Equal(403, await AuthorizeAsync(env, close, env.DuaPenempatan));

        // Kontrol positif: petugas CRM lolos penutupan, Nabila lolos jawaban unit.
        Assert.Null(await AuthorizeAsync(env, close, env.Officer));
        Assert.Null(await AuthorizeAsync(env, respond, env.Nabila));

        // Kontrol negatif: staf yang hanya memegang Read tidak lolos Respond; petugas CRM tidak lolos kotak masuk unit.
        Assert.Equal(403, await AuthorizeAsync(env, respond, env.StafPoliAnak));
        Assert.Equal(403, await AuthorizeAsync(env, respond, env.Officer));
    }

    // ------------------------------------------------------------------
    // AT-90: jawab, dikembalikan, jawab ulang
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT90_unit_menjawab_CRM_mengembalikan_unit_menjawab_ulang()
    {
        using var env = await CreateAsync();
        var forwarded = await ForwardedAsync(env, env.PoliAnak);
        var controller = UnitController(env.S.Unit, env.Nabila);

        var before = Data<CrmUnitComplaintDetailResponse>(await controller.GetDetail(forwarded.Id, default));
        Assert.True(before.CanRespond);
        Assert.Empty(before.Answers);

        var first = await controller.SubmitResponse(forwarded.Id, await AnswerAsync(env, forwarded.Id), default);
        Assert.Equal(200, Status(first));
        var answered = Data<CrmUnitComplaintDetailResponse>(first);
        Assert.Equal(CrmComplaintStatus.Answered, answered.Status);
        Assert.False(answered.CanRespond);
        var firstAnswer = Assert.Single(answered.Answers);
        Assert.Equal(CrmComplaintResponseReview.Pending, firstAnswer.ReviewOutcome);
        Assert.Equal("Perawat sudah dibina kepala ruangan.", firstAnswer.ActionTaken);
        Assert.NotEqual(before.RowVersion, answered.RowVersion);

        // Petugas CRM melihat jawaban unit di detailnya dan mengembalikannya dengan alasan.
        var crmView = await env.S.Query.GetDetailAsync(forwarded.Id);
        var crmAnswer = Assert.Single(crmView.UnitAnswers);
        Assert.Equal(firstAnswer.Id, crmAnswer.Id);
        Assert.Equal(env.PoliAnak, crmAnswer.DepartmentId);
        await env.S.Crm.ReturnResponseAsync(forwarded.Id, crmAnswer.Id, new ReturnCrmComplaintResponseRequest
        {
            Reason = ReturnReason,
            ExpectedRowVersion = crmView.RowVersion
        }, env.Officer);

        var returned = Data<CrmUnitComplaintDetailResponse>(await controller.GetDetail(forwarded.Id, default));
        Assert.Equal(CrmComplaintStatus.Forwarded, returned.Status);
        Assert.True(returned.CanRespond);
        var returnedAnswer = Assert.Single(returned.Answers);
        Assert.Equal((CrmComplaintResponseReview.Returned, ReturnReason), (returnedAnswer.ReviewOutcome, returnedAnswer.ReturnReason));
        var listItem = Assert.Single(Data<PagedResult<CrmUnitComplaintListItemResponse>>(
            await controller.GetList(new CrmUnitComplaintListQuery(), default)).Items);
        Assert.Equal((true, CrmComplaintResponseReview.Returned), (listItem.IsAwaitingAnswer, listItem.LatestAnswerReview));

        env.Clock.UtcNow = Now.AddHours(2);
        var second = await controller.SubmitResponse(forwarded.Id, new SubmitCrmUnitResponseRequest
        {
            Cause = "Perawat baru belum mendapat orientasi komunikasi.",
            ActionTaken = "Perawat mengikuti orientasi komunikasi efektif.",
            Resolution = "Kepala ruangan memantau selama dua minggu.",
            ExpectedRowVersion = returned.RowVersion
        }, default);
        Assert.Equal(200, Status(second));

        var final = Data<CrmUnitComplaintDetailResponse>(second);
        Assert.Equal(CrmComplaintStatus.Answered, final.Status);
        Assert.Equal(2, final.Answers.Count);
        Assert.Equal((CrmComplaintResponseReview.Returned, ReturnReason), (final.Answers[0].ReviewOutcome, final.Answers[0].ReturnReason));
        Assert.Equal((CrmComplaintResponseReview.Pending, (string?)null), (final.Answers[1].ReviewOutcome, final.Answers[1].ReturnReason));
        Assert.True(final.Answers[0].RespondedAt < final.Answers[1].RespondedAt);

        using var ctx = env.Db.CreateContext();
        var rows = await ctx.CrmServiceComplaintResponses.AsNoTracking().Where(x => x.ComplaintId == forwarded.Id).ToListAsync();
        Assert.Equal(2, rows.Count);
        Assert.All(rows, x => Assert.Equal((env.PoliAnak, env.Nabila), (x.DepartmentId, x.RespondedByUserId)));
        var events = await ctx.CrmServiceComplaintEvents.AsNoTracking()
            .Where(x => x.ComplaintId == forwarded.Id)
            .OrderBy(x => x.OccurredAt).ThenBy(x => x.EventType)
            .Select(x => new { x.EventType, x.FromValue, x.ToValue, x.ActorUserId })
            .ToListAsync();
        Assert.Equal(2, events.Count(x => x.EventType == CrmComplaintEventType.Answered));
        Assert.All(events.Where(x => x.EventType == CrmComplaintEventType.Answered),
            x => Assert.Equal(("Diteruskan", "Dijawab", (Guid?)env.Nabila), (x.FromValue, x.ToValue, x.ActorUserId)));
        Assert.Single(events, x => x.EventType == CrmComplaintEventType.Returned);

        // Jawaban kedua dapat diterima lalu ditutup oleh CRM: alur BE-CRM-111 berjalan di atas jawaban unit sungguhan.
        var crmFinal = await env.S.Query.GetDetailAsync(forwarded.Id);
        await env.S.Crm.AcceptResponseAsync(forwarded.Id, crmFinal.UnitAnswers[^1].Id, crmFinal.RowVersion, env.Officer);
        Assert.Equal(CrmComplaintResponseReview.Accepted,
            Data<CrmUnitComplaintDetailResponse>(await controller.GetDetail(forwarded.Id, default)).Answers[^1].ReviewOutcome);
    }

    // ------------------------------------------------------------------
    // VAL-65, VAL-17, VAL-42
    // ------------------------------------------------------------------

    [Fact]
    public async Task VAL65_menunggu_tinjauan_409_isian_pendek_dan_panjang_400()
    {
        using var env = await CreateAsync();
        var forwarded = await ForwardedAsync(env, env.PoliAnak);
        var controller = UnitController(env.S.Unit, env.Nabila);

        var invalid = await Assert.ThrowsAsync<CrmValidationException>(() => env.S.Unit.SubmitResponseAsync(forwarded.Id,
            new SubmitCrmUnitResponseRequest
            {
                Cause = "pendek",
                ActionTaken = "   ",
                Resolution = new string('x', CrmServiceComplaintUnitService.AnswerMaxLength + 1),
                ExpectedRowVersion = forwarded.RowVersion
            }, As(env.Nabila), env.Nabila));
        Assert.Equal("VAL-65", invalid.Code);
        Assert.Equal(
            new[] { nameof(SubmitCrmUnitResponseRequest.Cause), nameof(SubmitCrmUnitResponseRequest.ActionTaken), nameof(SubmitCrmUnitResponseRequest.Resolution) },
            invalid.Errors.Select(x => x.Field));
        Assert.Equal("Tulis penyebab minimal 10 karakter.", invalid.Message);
        Assert.Equal("Penyelesaian paling panjang 2000 karakter.", invalid.Errors[2].Message);
        Assert.Equal(forwarded.RowVersion, await RvAsync(env, forwarded.Id));

        // Batas tepat 10 dan 2000 karakter diterima.
        var boundary = await controller.SubmitResponse(forwarded.Id, new SubmitCrmUnitResponseRequest
        {
            Cause = new string('a', CrmServiceComplaintUnitService.AnswerMinLength),
            ActionTaken = new string('b', CrmServiceComplaintUnitService.AnswerMaxLength),
            Resolution = "  Sudah diperbaiki.  ",
            ExpectedRowVersion = forwarded.RowVersion
        }, default);
        Assert.Equal(200, Status(boundary));
        Assert.Equal("Sudah diperbaiki.", Data<CrmUnitComplaintDetailResponse>(boundary).Answers.Single().Resolution);

        // Sudah Dijawab dan menunggu tinjauan CRM: jawab ulang 409 dengan pesan VAL-65.
        var again = await controller.SubmitResponse(forwarded.Id, await AnswerAsync(env, forwarded.Id), default);
        Assert.Equal(409, Status(again));
        Assert.Equal(CrmServiceComplaintUnitService.NotAwaitingAnswerMessage, Message(again));
        Assert.Equal(1, await env.S.Context.CrmServiceComplaintResponses.CountAsync(x => x.ComplaintId == forwarded.Id));
    }

    [Fact]
    public async Task VAL17_versi_lama_409_dan_dua_akun_unit_menjawab_bersamaan_satu_berhasil()
    {
        using var env = await CreateAsync();
        var forwarded = await ForwardedAsync(env, env.PoliAnak);

        var stale = await UnitController(env.S.Unit, env.Nabila).SubmitResponse(forwarded.Id, new SubmitCrmUnitResponseRequest
        {
            Cause = "Perawat kelelahan karena antrean panjang.",
            ActionTaken = "Perawat sudah dibina kepala ruangan.",
            Resolution = "Jadwal jaga ditambah satu perawat.",
            ExpectedRowVersion = Guid.NewGuid()
        }, default);
        Assert.Equal(409, Status(stale));
        Assert.Equal(CrmServiceComplaintService.StaleRowVersionMessage, Message(stale));

        // Akun kedua sudah membaca baris (versi sama) sebelum akun pertama menyimpan: pemeriksaan di memori lolos,
        // sehingga yang menolak adalah token konkurensi RowVersion pada UPDATE.
        using var second = env.Second();
        await second.Context.CrmServiceComplaints.SingleAsync(x => x.Id == forwarded.Id);

        var request = await AnswerAsync(env, forwarded.Id);
        Assert.Equal(200, Status(await UnitController(env.S.Unit, env.Nabila).SubmitResponse(forwarded.Id, request, default)));
        var loser = await UnitController(second.Unit, env.Nabila).SubmitResponse(forwarded.Id, request, default);
        Assert.Equal(409, Status(loser));
        Assert.Equal(CrmServiceComplaintService.StaleRowVersionMessage, Message(loser));

        using var ctx = env.Db.CreateContext();
        Assert.Equal(1, await ctx.CrmServiceComplaintResponses.CountAsync(x => x.ComplaintId == forwarded.Id));
        Assert.Equal(1, await ctx.CrmServiceComplaintEvents.CountAsync(x => x.ComplaintId == forwarded.Id && x.EventType == CrmComplaintEventType.Answered));
    }

    [Fact]
    public async Task VAL42_pengaduan_Selesai_tetap_terlihat_tetapi_tidak_dapat_dijawab()
    {
        using var env = await CreateAsync();
        var forwarded = await ForwardedAsync(env, env.PoliAnak);
        var controller = UnitController(env.S.Unit, env.Nabila);
        await controller.SubmitResponse(forwarded.Id, await AnswerAsync(env, forwarded.Id), default);

        var crmView = await env.S.Query.GetDetailAsync(forwarded.Id);
        await env.S.Crm.AcceptResponseAsync(forwarded.Id, crmView.UnitAnswers.Single().Id, crmView.RowVersion, env.Officer);
        await env.S.Crm.RecordResultConveyedAsync(forwarded.Id, new RecordCrmResultConveyedRequest
        {
            Method = CrmResultConveyMethod.Phone,
            ExpectedRowVersion = await RvAsync(env, forwarded.Id)
        }, env.Officer);
        await env.S.Crm.CloseAsync(forwarded.Id, new CloseCrmComplaintRequest { ExpectedRowVersion = await RvAsync(env, forwarded.Id) }, env.Officer);

        var closed = Data<CrmUnitComplaintDetailResponse>(await controller.GetDetail(forwarded.Id, default));
        Assert.Equal(CrmComplaintStatus.Closed, closed.Status);
        Assert.NotNull(closed.ClosedAt);
        Assert.False(closed.CanRespond);
        Assert.Equal(CrmComplaintResponseReview.Accepted, closed.Answers.Single().ReviewOutcome);

        var respond = await controller.SubmitResponse(forwarded.Id, await AnswerAsync(env, forwarded.Id), default);
        Assert.Equal(409, Status(respond));
        Assert.Equal(CrmServiceComplaintService.ClosedComplaintMessage, Message(respond));
    }

    // ------------------------------------------------------------------
    // Cakupan: Read tanpa Respond, beberapa penempatan, penempatan berakhir, superadmin
    // ------------------------------------------------------------------

    [Fact]
    public async Task Pemegang_Read_saja_melihat_tetapi_menjawab_404()
    {
        using var env = await CreateAsync();
        var forwarded = await ForwardedAsync(env, env.PoliAnak);
        var controller = UnitController(env.S.Unit, env.StafPoliAnak);

        var detail = Data<CrmUnitComplaintDetailResponse>(await controller.GetDetail(forwarded.Id, default));
        Assert.False(detail.CanRespond);
        Assert.Equal(404, Status(await controller.SubmitResponse(forwarded.Id, await AnswerAsync(env, forwarded.Id), default)));
    }

    [Fact]
    public async Task Beberapa_penempatan_melihat_gabungan_departemen_dan_penempatan_berakhir_tidak_melihat_apa_pun()
    {
        using var env = await CreateAsync();
        var poliAnak = await ForwardedAsync(env, env.PoliAnak);
        var kebersihan = await ForwardedAsync(env, env.Kebersihan);

        // Staf Poli Anak (utama, Read) + Kepala Kebersihan (sekunder, Read + Respond).
        var multi = UnitController(env.S.Unit, env.DuaPenempatan);
        var list = Data<PagedResult<CrmUnitComplaintListItemResponse>>(await multi.GetList(new CrmUnitComplaintListQuery(), default));
        Assert.Equal(new[] { poliAnak.Id, kebersihan.Id }.OrderBy(x => x), list.Items.Select(x => x.Id).OrderBy(x => x));
        Assert.False(Data<CrmUnitComplaintDetailResponse>(await multi.GetDetail(poliAnak.Id, default)).CanRespond);
        Assert.True(Data<CrmUnitComplaintDetailResponse>(await multi.GetDetail(kebersihan.Id, default)).CanRespond);
        Assert.Equal(404, Status(await multi.SubmitResponse(poliAnak.Id, await AnswerAsync(env, poliAnak.Id), default)));
        Assert.Equal(200, Status(await multi.SubmitResponse(kebersihan.Id, await AnswerAsync(env, kebersihan.Id), default)));

        var expired = UnitController(env.S.Unit, env.Berakhir);
        var expiredList = Data<PagedResult<CrmUnitComplaintListItemResponse>>(await expired.GetList(new CrmUnitComplaintListQuery(), default));
        Assert.Empty(expiredList.Items);
        Assert.Equal(0, expiredList.TotalData);
        Assert.Equal(404, Status(await expired.GetDetail(poliAnak.Id, default)));
    }

    [Fact]
    public async Task Superadmin_melihat_semua_dan_menunggu_jawaban_tampil_lebih_dulu_serta_filter()
    {
        using var env = await CreateAsync();
        var answered = await ForwardedAsync(env, env.Kebersihan, CrmComplaintLevel.Red);
        await UnitController(env.S.Unit, env.KepalaKebersihan).SubmitResponse(answered.Id, await AnswerAsync(env, answered.Id), default);
        var awaiting = await ForwardedAsync(env, env.PoliAnak, CrmComplaintLevel.Green);
        await FamilyAsync(env); // Diterima: belum punya unit, tidak tampil.

        var admin = UnitController(env.S.Unit, env.SuperAdmin);
        var all = Data<PagedResult<CrmUnitComplaintListItemResponse>>(await admin.GetList(new CrmUnitComplaintListQuery(), default));
        Assert.Equal(new[] { awaiting.Id, answered.Id }, all.Items.Select(x => x.Id));
        Assert.Equal((true, false), (all.Items[0].IsAwaitingAnswer, all.Items[1].IsAwaitingAnswer));
        Assert.Equal(CrmComplaintResponseReview.Pending, all.Items[1].LatestAnswerReview);
        Assert.Null(all.Items[0].LatestAnswerReview);
        var redName = await env.S.Context.MstCrmComplaintLevelTargets.AsNoTracking()
            .Where(x => x.Level == CrmComplaintLevel.Red).Select(x => x.DisplayName).SingleAsync();
        Assert.Equal(("Kebersihan", redName), (all.Items[1].DepartmentName, all.Items[1].LevelName));
        Assert.False(string.IsNullOrEmpty(all.Items[1].LevelColorHex));

        var onlyAnswered = Data<PagedResult<CrmUnitComplaintListItemResponse>>(await admin.GetList(new CrmUnitComplaintListQuery
        {
            Status = [CrmComplaintStatus.Answered]
        }, default));
        Assert.Equal(new[] { answered.Id }, onlyAnswered.Items.Select(x => x.Id));

        var receivedOnly = Data<PagedResult<CrmUnitComplaintListItemResponse>>(await admin.GetList(new CrmUnitComplaintListQuery
        {
            Status = [CrmComplaintStatus.Received]
        }, default));
        Assert.Empty(receivedOnly.Items);

        var green = Data<PagedResult<CrmUnitComplaintListItemResponse>>(await admin.GetList(new CrmUnitComplaintListQuery
        {
            Level = [CrmComplaintLevel.Green],
            PageSize = 1000
        }, default));
        Assert.Equal(new[] { awaiting.Id }, green.Items.Select(x => x.Id));
        Assert.Equal(CrmServiceComplaintQueryService.MaxPageSize, green.PageSize);

        // Terlambat dihitung saat diminta: lewat target selesai Hijau (24 jam).
        env.Clock.UtcNow = Now.AddDays(2);
        var late = Data<PagedResult<CrmUnitComplaintListItemResponse>>(await admin.GetList(new CrmUnitComplaintListQuery(), default));
        Assert.True(late.Items.Single(x => x.Id == awaiting.Id).IsResolutionLate);
    }

    // ------------------------------------------------------------------
    // Pengalihan unit (G-04): unit lama kehilangan akses, unit baru tidak melihat jawaban unit lama
    // ------------------------------------------------------------------

    [Fact]
    public async Task Sesudah_dialihkan_unit_lama_404_dan_unit_baru_tidak_melihat_jawaban_unit_lama()
    {
        using var env = await CreateAsync();
        var forwarded = await ForwardedAsync(env, env.PoliAnak);
        await UnitController(env.S.Unit, env.Nabila).SubmitResponse(forwarded.Id, await AnswerAsync(env, forwarded.Id), default);
        var crmView = await env.S.Query.GetDetailAsync(forwarded.Id);
        await env.S.Crm.ReturnResponseAsync(forwarded.Id, crmView.UnitAnswers.Single().Id, new ReturnCrmComplaintResponseRequest
        {
            Reason = ReturnReason,
            ExpectedRowVersion = crmView.RowVersion
        }, env.Officer);
        await env.S.Crm.ReassignAsync(forwarded.Id, new ReassignCrmComplaintRequest
        {
            DepartmentId = env.Kebersihan,
            Reason = "Keluhan ternyata tentang kebersihan ruang tunggu.",
            ExpectedRowVersion = await RvAsync(env, forwarded.Id)
        }, env.Officer);

        Assert.Equal(404, Status(await UnitController(env.S.Unit, env.Nabila).GetDetail(forwarded.Id, default)));

        var kebersihan = Data<CrmUnitComplaintDetailResponse>(await UnitController(env.S.Unit, env.KepalaKebersihan).GetDetail(forwarded.Id, default));
        Assert.Equal(env.Kebersihan, kebersihan.DepartmentId);
        Assert.True(kebersihan.CanRespond);
        Assert.Empty(kebersihan.Answers);
    }

    // ------------------------------------------------------------------
    // Privasi pelapor, audit, dan izin endpoint
    // ------------------------------------------------------------------

    [Fact]
    public async Task Respons_unit_tanpa_identitas_maupun_kontak_pelapor()
    {
        using var env = await CreateAsync();
        var forwarded = await ForwardedAsync(env, env.PoliAnak);
        var controller = UnitController(env.S.Unit, env.Nabila);

        var json = JsonSerializer.Serialize(new object[]
        {
            Data<PagedResult<CrmUnitComplaintListItemResponse>>(await controller.GetList(new CrmUnitComplaintListQuery(), default)),
            Data<CrmUnitComplaintDetailResponse>(await controller.GetDetail(forwarded.Id, default))
        });
        Assert.Contains("Perawat Poli Anak berbicara kasar", json, StringComparison.Ordinal);
        Assert.DoesNotContain(ReporterName, json, StringComparison.Ordinal);
        Assert.DoesNotContain(ReporterContact, json, StringComparison.Ordinal);
        Assert.DoesNotContain(ReporterRelationship, json, StringComparison.Ordinal);

        // Kontrol: detail petugas CRM memang memuat identitas yang sama, jadi ketiadaannya di atas bukan kebetulan data.
        var crmJson = JsonSerializer.Serialize(await env.S.Query.GetDetailAsync(forwarded.Id));
        Assert.Contains(ReporterContact, crmJson, StringComparison.Ordinal);

        foreach (var type in new[] { typeof(CrmUnitComplaintListItemResponse), typeof(CrmUnitComplaintDetailResponse), typeof(CrmUnitComplaintAnswerResponse) })
        {
            var names = type.GetProperties().Select(x => x.Name).ToList();
            Assert.DoesNotContain(names, x => x.StartsWith("Reporter", StringComparison.Ordinal) && x != "ReporterType");
            Assert.DoesNotContain(names, x => x is "PatientSummary" or "PatientId" or "SocialMediaUrl" or "Events" or "IsSuspectedIncident");
        }
    }

    [Fact]
    public async Task Audit_jawaban_unit_tanpa_isi_jawaban_maupun_identitas_pelapor()
    {
        using var env = await CreateAsync();
        var forwarded = await ForwardedAsync(env, env.PoliAnak);
        var controller = UnitController(env.S.Unit, env.Nabila);
        await controller.SubmitResponse(forwarded.Id, await AnswerAsync(env, forwarded.Id), default);
        var crmView = await env.S.Query.GetDetailAsync(forwarded.Id);
        await env.S.Crm.ReturnResponseAsync(forwarded.Id, crmView.UnitAnswers.Single().Id, new ReturnCrmComplaintResponseRequest
        {
            Reason = ReturnReason,
            ExpectedRowVersion = crmView.RowVersion
        }, env.Officer);
        await controller.SubmitResponse(forwarded.Id, await AnswerAsync(env, forwarded.Id), default);

        var audits = env.Logs.Entries
            .Select(x => x.Message)
            .Where(x => x.Contains("Jawaban unit departemen", StringComparison.Ordinal))
            .ToList();
        Assert.Equal(2, audits.Count);
        Assert.Contains(audits, x => x.Contains($"departemen Poli Anak ({env.PoliAnak:D}) atas pengaduan {forwarded.ComplaintNumber}", StringComparison.Ordinal) &&
                                     x.Contains("dikirim: status Diteruskan → Dijawab.", StringComparison.Ordinal));
        Assert.Contains(audits, x => x.Contains("dikirim ulang (jawaban ke-2): status Diteruskan → Dijawab.", StringComparison.Ordinal));

        var all = env.Logs.Entries.Select(x => x.Message).ToList();
        Assert.DoesNotContain(all, x => x.Contains(Secret, StringComparison.Ordinal));
        Assert.DoesNotContain(all, x => x.Contains(ReporterName, StringComparison.Ordinal) || x.Contains(ReporterContact, StringComparison.Ordinal));
        Assert.DoesNotContain(all, x => x.Contains("berbicara kasar", StringComparison.Ordinal));
    }

    [Fact]
    public void Izin_endpoint_kotak_masuk_unit_Read_dan_Respond()
    {
        var actions = typeof(CrmServiceComplaintUnitController)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttributes().Any(a => a is Microsoft.AspNetCore.Mvc.Routing.HttpMethodAttribute))
            .ToDictionary(m => m.Name, m => m.GetCustomAttribute<AccessPermissionAttribute>()!.Arguments!.Take(2).Cast<string>().ToArray());

        Assert.Equal(3, actions.Count);
        Assert.Equal(new[] { "CrmServiceComplaintUnit", "Read" }, actions[nameof(CrmServiceComplaintUnitController.GetList)]);
        Assert.Equal(new[] { "CrmServiceComplaintUnit", "Read" }, actions[nameof(CrmServiceComplaintUnitController.GetDetail)]);
        Assert.Equal(new[] { "CrmServiceComplaintUnit", "Respond" }, actions[nameof(CrmServiceComplaintUnitController.SubmitResponse)]);

        var controller = typeof(CrmServiceComplaintUnitController);
        Assert.NotNull(controller.GetCustomAttribute<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>());
        Assert.Equal("api/v1/corporate/customer-relationship-management/service-complaint-inbox",
            controller.GetCustomAttribute<RouteAttribute>()!.Template);
        Assert.Equal(new[] { "Corporate / Customer Relationship Management / Service Complaint Unit Inbox" },
            controller.GetCustomAttribute<TagsAttribute>()!.Tags);
    }

    [Fact]
    public void Endpoint_kotak_masuk_unit_lolos_PermissionRegistryValidator()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(new DiagnosticListener("uji"));
        services.AddSingleton<DiagnosticSource>(sp => sp.GetRequiredService<DiagnosticListener>());
        services.AddControllers().AddApplicationPart(typeof(CrmServiceComplaintUnitController).Assembly);
        using var provider = services.BuildServiceProvider();
        var actions = provider.GetRequiredService<IActionDescriptorCollectionProvider>();

        var result = new PermissionRegistryValidator(actions, NullLogger<PermissionRegistryValidator>.Instance)
            .ValidateAndReport(throwOnFailure: false);
        var findings = result.UnregisterableEndpoints
            .Concat(result.DuplicateResourceIdentities)
            .Concat(result.InvalidAccessTypes)
            .Concat(result.UnenforcedEndpoints)
            .Concat(result.NakedBusinessEndpoints)
            .Where(x => x.Contains("CustomerRelationshipManagement", StringComparison.Ordinal) || x.Contains("CrmServiceComplaintUnit", StringComparison.Ordinal))
            .ToList();

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
        Assert.Equal(3, actions.ActionDescriptors.Items.Count(x =>
            x.DisplayName != null && x.DisplayName.Contains(".CrmServiceComplaintUnitController.", StringComparison.Ordinal)));
    }
}

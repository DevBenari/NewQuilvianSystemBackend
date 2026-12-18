using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Seeders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Controllers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Workers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Workers;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Filters;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Notification;
using QuilvianSystemBackend.Services.Security;
using QuilvianSystemBackend.Tests.Crm.Infrastructure;

namespace QuilvianSystemBackend.Tests.Crm;

/// <summary>
/// BE-CRM-113: Diduga IKP, eskalasi Merah, Terlambat, dan daftar pengawasan. AT-85 (scheduler dua kali, satu
/// pemberitahuan), AT-91 (IKP memaksa Merah, turun 409), AT-92 (pasang-lepas-pasang, satu pemberitahuan per penerima,
/// tanpa identitas pelapor), AT-93 (tanpa penerima → tanda + peringatan Supervise), AT-94 (penempatan sekunder).
/// Pemberitahuan memakai <see cref="HrdNotificationService"/> asli; scheduler memakai <see cref="CrmSchedulerRunner"/>
/// dan registrasi DI asli <c>AddCustomerRelationshipManagement</c>.
/// </summary>
public class Be113IncidentEscalationTests
{
    /// <summary>Senin 14 Des 2026 10.30 WIB.</summary>
    private static readonly DateTime Now = Wib(2026, 12, 14, 10, 30);

    private const string ReporterName = "Ani Lestari";
    private const string ReporterContact = "081234567890";
    private const string ReporterRelationship = "Keponakan";
    private const string ValidReason = "Keluarga melaporkan obat yang salah diberikan di bangsal.";
    private const string SecretReason = "Alasan RAHASIA-IKP berisi nama dokter penanggung jawab.";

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

    /// <summary>Pusat pemberitahuan HR asli yang bisa "dimatikan" untuk menguji kegagalan sesudah commit.</summary>
    private sealed class SwitchableHr(IHrdNotificationService inner) : IHrdNotificationService
    {
        public bool Down { get; set; }

        public Task<int> NotifyUsersAsync(IEnumerable<Guid> userIds, HrdNotificationRequest request, CancellationToken cancellationToken = default) =>
            Down ? throw new InvalidOperationException("pusat pemberitahuan mati") : inner.NotifyUsersAsync(userIds, request, cancellationToken);

        public Task<int> NotifyUserAsync(Guid userId, HrdNotificationRequest request, CancellationToken cancellationToken = default) =>
            NotifyUsersAsync([userId], request, cancellationToken);

        public Task<int> NotifyWorkforceProfileAsync(Guid workforceProfileId, HrdNotificationRequest request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<int> NotifyEmployeeAsync(Guid employeeId, HrdNotificationRequest request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<int> NotifyPermissionHoldersAsync(string controllerName, string actionName, HrdNotificationRequest request, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<PagedResult<HrdNotificationDto>> GetMyNotificationsAsync(Guid userId, bool? unreadOnly, string? category, int pageNumber, int pageSize, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<HrdNotificationUnreadCountDto> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<HrdNotificationMarkReadResultDto> MarkReadAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public Task<HrdNotificationMarkReadResultDto> MarkAllReadAsync(Guid userId, CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }

    private sealed class Env : IDisposable
    {
        public required TestDatabase Db { get; init; }
        public required Clock Clock { get; init; }
        public required ApplicationDbContext Context { get; init; }
        public required SwitchableHr Hr { get; init; }
        public required LoggerService Logger { get; init; }
        public required AccessPermissionService Access { get; init; }
        public required CrmServiceComplaintQueryService Query { get; init; }
        public required CrmServiceComplaintService Crm { get; init; }
        public required CrmServiceComplaintAlertService Alert { get; init; }
        public required Be104SchedulerTests.CapturingLoggerProvider Logs { get; init; }

        public Guid CrmDepartment { get; init; }
        public Guid MutuDepartment { get; init; }
        public Guid MutuPosition { get; init; }
        public (Guid ControllerId, Guid ActionId) ReceiveIncident { get; init; }

        /// <summary>Petugas CRM: Read, Create, Update, Close, FlagSuspectedIncident.</summary>
        public Guid Officer { get; init; }

        /// <summary>Kepala CRM: Read + Supervise.</summary>
        public Guid Kepala { get; init; }

        /// <summary>Penerima IKP lewat penempatan utama (kosong bila tanpa penerima).</summary>
        public Guid Mutu1 { get; init; }

        /// <summary>Penerima IKP lewat penempatan <b>sekunder</b>; penempatan utamanya tanpa izin (AT-94).</summary>
        public Guid Mutu2 { get; init; }

        /// <summary>Direksi: ReceiveEscalation.</summary>
        public Guid Direksi { get; init; }

        public CrmServiceComplaintsController Controller(Guid userId) =>
            new(Crm, Query)
            {
                ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = As(userId) } }
            };

        public void Dispose()
        {
            Context.Dispose();
            Db.Dispose();
        }
    }

    private static async Task<Env> CreateAsync(bool incidentRecipients = true, bool supervisors = true)
    {
        var db = TestDatabase.Create();
        var clock = new Clock(Now);
        var logs = new Be104SchedulerTests.CapturingLoggerProvider();

        var crm = new MstDepartment { DepartmentCode = "CRM", DepartmentName = "Customer Service" };
        var mutu = new MstDepartment { DepartmentCode = "MTU", DepartmentName = "Komite Mutu" };
        var direksi = new MstDepartment { DepartmentCode = "DIR", DepartmentName = "Direksi" };
        var poliAnak = new MstDepartment { DepartmentCode = "PAN", DepartmentName = "Poli Anak" };
        var petugas = Guid.NewGuid();
        var kepala = Guid.NewGuid();
        var anggotaMutu = Guid.NewGuid();
        var direktur = Guid.NewGuid();
        var staf = Guid.NewGuid();

        Guid officer, kepalaCrm, mutu1 = Guid.Empty, mutu2 = Guid.Empty, direktorat;
        (Guid, Guid) receiveIncident;
        using (var ctx = db.CreateContext())
        {
            await CrmMasterDataSeeder.SeedAsync(ctx, NullLogger.Instance);
            ctx.MstDepartments.AddRange(crm, mutu, direksi, poliAnak);
            await ctx.SaveChangesAsync();

            const string resource = "CrmServiceComplaint";
            foreach (var action in new[] { "Read", "Create", "Update", "Close", "FlagSuspectedIncident" })
            {
                await CrmTestData.GrantAsync(ctx, await CrmTestData.AddPermissionAsync(ctx, resource, action), crm.Id, petugas);
            }

            await CrmTestData.GrantAsync(ctx, await CrmTestData.AddPermissionAsync(ctx, resource, "Supervise"), crm.Id, kepala);
            receiveIncident = await CrmTestData.AddPermissionAsync(ctx, resource, "ReceiveSuspectedIncident");
            await CrmTestData.GrantAsync(ctx, receiveIncident, mutu.Id, anggotaMutu);
            await CrmTestData.GrantAsync(ctx, await CrmTestData.AddPermissionAsync(ctx, resource, "ReceiveEscalation"), direksi.Id, direktur);

            officer = await CrmTestData.AddUserAsync(ctx);
            await CrmTestData.PlaceAsync(ctx, officer, crm.Id, petugas, isPrimary: true);

            kepalaCrm = await CrmTestData.AddUserAsync(ctx);
            if (supervisors)
            {
                await CrmTestData.PlaceAsync(ctx, kepalaCrm, crm.Id, kepala, isPrimary: true);
            }

            if (incidentRecipients)
            {
                mutu1 = await CrmTestData.AddUserAsync(ctx);
                await CrmTestData.PlaceAsync(ctx, mutu1, mutu.Id, anggotaMutu, isPrimary: true);

                mutu2 = await CrmTestData.AddUserAsync(ctx);
                await CrmTestData.PlaceAsync(ctx, mutu2, poliAnak.Id, staf, isPrimary: true);
                await CrmTestData.PlaceAsync(ctx, mutu2, mutu.Id, anggotaMutu, isPrimary: false);
            }

            direktorat = await CrmTestData.AddUserAsync(ctx);
            await CrmTestData.PlaceAsync(ctx, direktorat, direksi.Id, direktur, isPrimary: true);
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
        var hr = new SwitchableHr(CrmTestData.NotificationService(context));
        var alert = new CrmServiceComplaintAlertService(
            context,
            new CrmStaffNotifier(context, new CrmRecipientResolver(context), hr, loggerFactory.CreateLogger<CrmStaffNotifier>()),
            loggerFactory.CreateLogger<CrmServiceComplaintAlertService>());
        var patients = new CrmPatientReadService(context);
        var query = new CrmServiceComplaintQueryService(context, patients, clock);
        var service = new CrmServiceComplaintService(
            context,
            query,
            new CrmWorkingDayCalculator(context),
            new CrmNumberingService(new NumberSeriesAllocator(new Factory(db))),
            patients,
            alert,
            logger,
            clock);

        return new Env
        {
            Db = db,
            Clock = clock,
            Context = context,
            Hr = hr,
            Logger = logger,
            Access = access,
            Query = query,
            Crm = service,
            Alert = alert,
            Logs = logs,
            CrmDepartment = crm.Id,
            MutuDepartment = mutu.Id,
            MutuPosition = anggotaMutu,
            ReceiveIncident = receiveIncident,
            Officer = officer,
            Kepala = kepalaCrm,
            Mutu1 = mutu1,
            Mutu2 = mutu2,
            Direksi = direktorat
        };
    }

    private static ClaimsPrincipal As(Guid userId) =>
        new(new ClaimsIdentity([new Claim("user_id", userId.ToString())], "uji"));

    private static int Status(IActionResult result) => Assert.IsAssignableFrom<ObjectResult>(result).StatusCode!.Value;

    private static string Message(IActionResult result) =>
        Assert.IsType<ApiResponse<object>>(Assert.IsAssignableFrom<ObjectResult>(result).Value).Message!;

    private static T Data<T>(IActionResult result) =>
        Assert.IsType<ApiResponse<T>>(Assert.IsAssignableFrom<ObjectResult>(result).Value).Data!;

    private static async Task<Guid> CategoryAsync(ApplicationDbContext ctx) =>
        (await ctx.MstCrmComplaintCategories.AsNoTracking().FirstAsync(x => x.CategoryCode == "FAS")).Id;

    private static readonly string LongDescription =
        "Anak saya diberi obat yang salah di bangsal anak pada pagi hari. " + new string('x', 300) + " EKOR-URAIAN";

    private static async Task<CrmComplaintDetailResponse> FamilyAsync(
        Env env,
        CrmComplaintLevel level = CrmComplaintLevel.Green,
        bool suspected = false,
        string? description = null) =>
        await env.Crm.CreateAsync(new CreateCrmComplaintRequest
        {
            ReceivedAt = Wib(2026, 12, 14, 10, 0),
            IntakeChannel = CrmComplaintIntakeChannel.Direct,
            ReporterType = CrmComplaintReporterType.FamilyOrVisitor,
            ReporterName = ReporterName,
            ReporterRelationship = ReporterRelationship,
            ReporterContact = ReporterContact,
            IncidentAt = Wib(2026, 12, 14, 8, 15),
            Description = description ?? LongDescription,
            CategoryId = await CategoryAsync(env.Context),
            Level = level,
            IsSuspectedIncident = suspected,
            SuspectedIncidentReason = suspected ? SecretReason : null
        }, env.Officer);

    private static async Task<Guid> RvAsync(Env env, Guid id)
    {
        using var ctx = env.Db.CreateContext();
        return await ctx.CrmServiceComplaints.AsNoTracking().Where(x => x.Id == id).Select(x => x.RowVersion).SingleAsync();
    }

    private static async Task<SetCrmSuspectedIncidentRequest> FlagAsync(Env env, Guid id, bool flag, string reason = SecretReason) =>
        new() { IsSuspectedIncident = flag, Reason = reason, ExpectedRowVersion = await RvAsync(env, id) };

    private static async Task<List<HrdNotification>> NotificationsAsync(Env env, Guid? userId = null)
    {
        using var ctx = env.Db.CreateContext();
        return await ctx.HrdNotifications.AsNoTracking()
            .Where(x => userId == null || x.RecipientUserId == userId)
            .OrderBy(x => x.CreateDateTime)
            .ToListAsync();
    }

    private static async Task<List<(CrmComplaintEventType Type, string? To, int? Count)>> AlertEventsAsync(Env env, Guid complaintId)
    {
        using var ctx = env.Db.CreateContext();
        var rows = await ctx.CrmServiceComplaintEvents.AsNoTracking()
            .Where(x => x.ComplaintId == complaintId && x.EventType >= CrmComplaintEventType.OverdueNotified)
            .OrderBy(x => x.OccurredAt).ThenBy(x => x.CreateDateTime)
            .Select(x => new { x.EventType, x.ToValue, x.RecipientCount })
            .ToListAsync();
        return rows.Select(x => (x.EventType, x.ToValue, x.RecipientCount)).ToList();
    }

    /// <summary>Majukan jam satu menit: perintah berurutan tidak terjadi pada detik yang sama.</summary>
    private static void Tick(Env env) => env.Clock.UtcNow = env.Clock.UtcNow.AddMinutes(1);

    private static void AssertNoReporterIdentity(HrdNotification n)
    {
        foreach (var secret in new[] { ReporterName, ReporterContact, ReporterRelationship, "RAHASIA-IKP" })
        {
            Assert.DoesNotContain(secret, n.Title, StringComparison.Ordinal);
            Assert.DoesNotContain(secret, n.Body, StringComparison.Ordinal);
        }
    }

    // ------------------------------------------------------------------
    // AT-91 / VAL-40 / INV-CRM-08
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT91_IKP_pada_Hijau_menjadi_Merah_dan_penurunan_409_sampai_tanda_dilepas()
    {
        using var env = await CreateAsync();
        var created = await FamilyAsync(env, CrmComplaintLevel.Green);
        var controller = env.Controller(env.Officer);

        var flagged = Data<CrmComplaintDetailResponse>(await controller.SetSuspectedIncident(created.Id, await FlagAsync(env, created.Id, true), default));

        var redTargets = await env.Crm.CalculateTargetsAsync(created.ReceivedAt, CrmComplaintLevel.Red, CrmComplaintReporterType.FamilyOrVisitor);
        Assert.Equal((CrmComplaintLevel.Red, true), (flagged.Level, flagged.IsSuspectedIncident));
        Assert.Equal(redTargets.ResolutionDueAt, flagged.ResolutionDueAt);
        Assert.Equal(CrmTime.EndOfWibDayUtc(new DateOnly(2026, 12, 23)), flagged.ResolutionDueAt);
        Assert.Equal(created.InitialResponseDueAt, flagged.InitialResponseDueAt);
        var evt = Assert.Single(flagged.Events, x => x.EventType == CrmComplaintEventType.IncidentFlagged);
        Assert.Equal(("Hijau", "Merah", SecretReason, (int?)null), (evt.FromValue, evt.ToValue, evt.Reason, evt.RecipientCount));

        var lower = await controller.ChangeLevel(created.Id, new ChangeCrmComplaintLevelRequest
        {
            Level = CrmComplaintLevel.Yellow, Reason = ValidReason, ExpectedRowVersion = await RvAsync(env, created.Id)
        }, default);
        Assert.Equal(409, Status(lower));
        Assert.Equal(CrmServiceComplaintService.IncidentMustStayRedMessage, Message(lower));

        // Lepas tanda: tingkat tetap Merah, baru sesudahnya boleh diturunkan.
        var unflagged = Data<CrmComplaintDetailResponse>(await controller.SetSuspectedIncident(created.Id, await FlagAsync(env, created.Id, false), default));
        Assert.Equal((CrmComplaintLevel.Red, false, false), (unflagged.Level, unflagged.IsSuspectedIncident, unflagged.IncidentRecipientMissing));
        Assert.Single(unflagged.Events, x => x.EventType == CrmComplaintEventType.IncidentUnflagged && x.Reason == SecretReason);

        var lowered = await controller.ChangeLevel(created.Id, new ChangeCrmComplaintLevelRequest
        {
            Level = CrmComplaintLevel.Yellow, Reason = ValidReason, ExpectedRowVersion = await RvAsync(env, created.Id)
        }, default);
        Assert.Equal(200, Status(lowered));
        Assert.Equal(CrmComplaintLevel.Yellow, Data<CrmComplaintDetailResponse>(lowered).Level);
    }

    // ------------------------------------------------------------------
    // AT-92 / AT-94 / CRM-DEC-061, 074 / INT-14
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT92_AT94_pasang_lepas_pasang_setiap_penerima_satu_pemberitahuan_tanpa_identitas_pelapor()
    {
        using var env = await CreateAsync();
        var created = await FamilyAsync(env, CrmComplaintLevel.Yellow);
        var controller = env.Controller(env.Officer);

        Assert.Equal(200, Status(await controller.SetSuspectedIncident(created.Id, await FlagAsync(env, created.Id, true), default)));
        Tick(env);
        Assert.Equal(200, Status(await controller.SetSuspectedIncident(created.Id, await FlagAsync(env, created.Id, false), default)));
        Tick(env);
        var again = await controller.SetSuspectedIncident(created.Id, await FlagAsync(env, created.Id, true), default);
        Assert.Equal(200, Status(again));
        Assert.False(Data<CrmComplaintDetailResponse>(again).IncidentRecipientMissing);

        var incident = (await NotificationsAsync(env)).Where(x => x.Title.StartsWith("Pengaduan Diduga IKP", StringComparison.Ordinal)).ToList();
        Assert.Equal(2, incident.Count);
        Assert.Equal(new[] { env.Mutu1, env.Mutu2 }.OrderBy(x => x), incident.Select(x => x.RecipientUserId).OrderBy(x => x));

        // AT-94: Mutu2 memegang izin hanya lewat penempatan sekunder dan tetap menerima.
        Assert.Single(incident, x => x.RecipientUserId == env.Mutu2);

        var dedup = CrmStaffNotifier.BuildDedupKey("complaint", created.Id, CrmServiceComplaintAlertService.IncidentVariant);
        foreach (var n in incident)
        {
            Assert.Equal($"Pengaduan Diduga IKP: {created.ComplaintNumber}", n.Title);
            Assert.StartsWith("Unit belum diteruskan. Waktu kejadian menurut pelapor: 14 Des 2026 08.15 WIB. Uraian pelapor: Anak saya diberi obat", n.Body, StringComparison.Ordinal);
            Assert.EndsWith("…", n.Body, StringComparison.Ordinal);
            Assert.DoesNotContain("EKOR-URAIAN", n.Body, StringComparison.Ordinal);
            Assert.Equal(LongDescription[..CrmServiceComplaintAlertService.IncidentDescriptionMaxLength] + "…",
                n.Body[(n.Body.IndexOf("Uraian pelapor: ", StringComparison.Ordinal) + "Uraian pelapor: ".Length)..]);
            Assert.Equal(("CRM", "CRM", "CrmServiceComplaint", (Guid?)created.Id), (n.Category, n.SourceModule, n.ReferenceType, n.ReferenceId));
            Assert.Equal(HrdNotificationPriorities.Critical, n.Priority);
            Assert.Equal("/corporate/customer-relationship-management/service-complaints/suspected-incidents", n.DeepLinkUrl);
            Assert.StartsWith(dedup + "|", n.DedupKey, StringComparison.Ordinal);
            AssertNoReporterIdentity(n);
        }

        // Tanda memaksa Merah → manajemen diberi tahu sekali walau tanda dipasang dua kali.
        var escalation = Assert.Single(await NotificationsAsync(env, env.Direksi));
        Assert.Equal($"Pengaduan Merah: {created.ComplaintNumber}", escalation.Title);
        AssertNoReporterIdentity(escalation);

        // Pemberitahuan tidak sampai ke petugas pemasang maupun kepala CRM.
        Assert.Empty(await NotificationsAsync(env, env.Officer));
        Assert.Empty(await NotificationsAsync(env, env.Kepala));

        // Riwayat: dua percobaan IKP, masing-masing menyasar dua penerima; satu eskalasi.
        var events = await AlertEventsAsync(env, created.Id);
        Assert.Equal(2, events.Count(x => x.Type == CrmComplaintEventType.IncidentNotified && x.Count == 2));
        Assert.Single(events, x => x.Type == CrmComplaintEventType.EscalationNotified && x.Count == 1);
    }

    [Fact]
    public async Task IKP_saat_pencatatan_memberi_tahu_penerima_dan_manajemen()
    {
        using var env = await CreateAsync();

        var created = await FamilyAsync(env, CrmComplaintLevel.Green, suspected: true);

        Assert.Equal((CrmComplaintLevel.Red, true, false), (created.Level, created.IsSuspectedIncident, created.IncidentRecipientMissing));
        Assert.Single(await NotificationsAsync(env, env.Mutu1));
        Assert.Single(await NotificationsAsync(env, env.Mutu2));
        Assert.Single(await NotificationsAsync(env, env.Direksi));
        Assert.Contains(created.Events, x => x.EventType == CrmComplaintEventType.IncidentNotified && x.RecipientCount == 2);
        Assert.Contains(created.Events, x => x.EventType == CrmComplaintEventType.EscalationNotified && x.RecipientCount == 1);
    }

    // ------------------------------------------------------------------
    // AT-93 / CRM-DEC-074 / FR-CRM-162
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT93_tanpa_penerima_IKP_tanda_terpasang_dan_Supervise_diperingatkan_lalu_pulih_sesudah_izin_dipasang()
    {
        using var env = await CreateAsync(incidentRecipients: false);

        var created = await FamilyAsync(env, CrmComplaintLevel.Green, suspected: true);

        Assert.True(created.IsSuspectedIncident);
        Assert.True(created.IncidentRecipientMissing);
        var warning = Assert.Single(await NotificationsAsync(env, env.Kepala));
        Assert.Equal(CrmServiceComplaintAlertService.IncidentRecipientMissingTitle, warning.Title);
        Assert.Equal(
            $"Pengaduan {created.ComplaintNumber} ditandai Diduga IKP, tetapi tidak ada pemegang izin penerima. Pasang izin di Role Access.",
            warning.Body);
        Assert.Equal($"/corporate/customer-relationship-management/service-complaints/{created.Id:D}", warning.DeepLinkUrl);
        Assert.Empty(await NotificationsAsync(env, env.Officer));
        Assert.Single(created.Events, x => x.EventType == CrmComplaintEventType.IncidentRecipientMissingWarning && x.RecipientCount == 1);

        // Daftar pengawasan menampilkannya paling atas walau belum Terlambat.
        var supervision = Data<PagedResult<CrmComplaintListItemResponse>>(
            await env.Controller(env.Kepala).GetSupervision(new CrmComplaintListQuery(), default));
        var first = supervision.Items.First();
        Assert.Equal((created.Id, true, false), (first.Id, first.IncidentRecipientMissing, first.IsInitialResponseLate));

        // Rekonsiliasi INT-14: pasang izin penerima, lalu lepas dan pasang ulang tanda.
        Guid mutu;
        using (var ctx = env.Db.CreateContext())
        {
            mutu = await CrmTestData.AddUserAsync(ctx);
            await CrmTestData.PlaceAsync(ctx, mutu, env.MutuDepartment, env.MutuPosition, isPrimary: true);
        }

        var controller = env.Controller(env.Officer);
        Tick(env);
        await controller.SetSuspectedIncident(created.Id, await FlagAsync(env, created.Id, false), default);
        Tick(env);
        var reflagged = Data<CrmComplaintDetailResponse>(
            await controller.SetSuspectedIncident(created.Id, await FlagAsync(env, created.Id, true), default));

        Assert.False(reflagged.IncidentRecipientMissing);
        Assert.Single(await NotificationsAsync(env, mutu));
        Assert.Single(await NotificationsAsync(env, env.Kepala));
        var empty = Data<PagedResult<CrmComplaintListItemResponse>>(
            await env.Controller(env.Kepala).GetSupervision(new CrmComplaintListQuery(), default));
        Assert.DoesNotContain(empty.Items, x => x.Id == created.Id);
    }

    [Fact]
    public async Task Tanpa_penerima_sama_sekali_putaran_berulang_tidak_menumpuk_kejadian()
    {
        using var env = await CreateAsync(incidentRecipients: false, supervisors: false);
        var created = await FamilyAsync(env, CrmComplaintLevel.Green, suspected: true);

        Assert.True(created.IncidentRecipientMissing);
        var activated = Now.AddMinutes(-1);
        var first = await env.Alert.RunPendingAsync(Now.AddMinutes(5), activated);
        var second = await env.Alert.RunPendingAsync(Now.AddMinutes(10), activated);

        var events = await AlertEventsAsync(env, created.Id);
        Assert.Single(events, x => x.Type == CrmComplaintEventType.IncidentRecipientMissingWarning && x.Count == 0);
        Assert.Single(events, x => x.Type == CrmComplaintEventType.EscalationNotified);
        Assert.True(first.Skipped >= 1 && second.Skipped >= 1);
        Assert.Equal(1, (await NotificationsAsync(env)).Count);
    }

    // ------------------------------------------------------------------
    // INT-14: gagal sesudah commit tidak membatalkan; diulang scheduler
    // ------------------------------------------------------------------

    [Fact]
    public async Task Pusat_pemberitahuan_mati_tanda_tetap_tersimpan_dan_putaran_berikutnya_mengirim_sekali()
    {
        using var env = await CreateAsync();
        var created = await FamilyAsync(env, CrmComplaintLevel.Yellow);
        env.Hr.Down = true;

        var result = await env.Controller(env.Officer).SetSuspectedIncident(created.Id, await FlagAsync(env, created.Id, true), default);

        Assert.Equal(200, Status(result));
        using (var check = env.Db.CreateContext())
        {
            var stored = await check.CrmServiceComplaints.AsNoTracking().SingleAsync(x => x.Id == created.Id);
            Assert.Equal((true, CrmComplaintLevel.Red, false), (stored.IsSuspectedIncident, stored.Level, stored.IncidentRecipientMissing));
        }

        Assert.Empty(await NotificationsAsync(env));
        var failed = await AlertEventsAsync(env, created.Id);
        Assert.Contains(failed, x => x.Type == CrmComplaintEventType.IncidentNotified && x.Count == 0);
        Assert.Contains(failed, x => x.Type == CrmComplaintEventType.EscalationNotified && x.Count == 0);
        Assert.Contains(env.Logs.Entries, x => x.Level == LogLevel.Error && x.Category.Contains(nameof(CrmStaffNotifier), StringComparison.Ordinal));

        env.Hr.Down = false;
        var activated = Now.AddMinutes(-1);
        var retried = await env.Alert.RunPendingAsync(Now.AddMinutes(5), activated);
        var again = await env.Alert.RunPendingAsync(Now.AddMinutes(10), activated);

        Assert.Equal((1, 1), (retried.IncidentSent, retried.EscalationSent));
        Assert.Equal((0, 0), (again.IncidentSent, again.EscalationSent));
        Assert.Single(await NotificationsAsync(env, env.Mutu1));
        Assert.Single(await NotificationsAsync(env, env.Mutu2));
        Assert.Single(await NotificationsAsync(env, env.Direksi));
        var events = await AlertEventsAsync(env, created.Id);
        Assert.Single(events, x => x.Type == CrmComplaintEventType.IncidentNotified && x.Count == 2);
        Assert.Single(events, x => x.Type == CrmComplaintEventType.EscalationNotified && x.Count == 1);
    }

    // ------------------------------------------------------------------
    // Eskalasi Merah (FR-CRM-160, G-03)
    // ------------------------------------------------------------------

    [Fact]
    public async Task Eskalasi_Merah_dari_pencatatan_dan_ubah_tingkat_sekali_per_pengaduan_tanpa_identitas()
    {
        using var env = await CreateAsync();
        var red = await FamilyAsync(env, CrmComplaintLevel.Red);
        var yellow = await FamilyAsync(env, CrmComplaintLevel.Yellow);
        Assert.Single(await NotificationsAsync(env, env.Direksi));

        var controller = env.Controller(env.Officer);
        async Task ChangeAsync(CrmComplaintLevel level) =>
            Assert.Equal(200, Status(await controller.ChangeLevel(yellow.Id, new ChangeCrmComplaintLevelRequest
            {
                Level = level, Reason = ValidReason, ExpectedRowVersion = await RvAsync(env, yellow.Id)
            }, default)));
        await ChangeAsync(CrmComplaintLevel.Red);
        await ChangeAsync(CrmComplaintLevel.Yellow);
        await ChangeAsync(CrmComplaintLevel.Red);

        var notes = await NotificationsAsync(env, env.Direksi);
        Assert.Equal(2, notes.Count);
        Assert.Equal(new[] { red.Id, yellow.Id }.OrderBy(x => x), notes.Select(x => x.ReferenceId!.Value).OrderBy(x => x));
        var categoryName = (await env.Context.MstCrmComplaintCategories.AsNoTracking().SingleAsync(x => x.CategoryCode == "FAS")).CategoryName;
        foreach (var n in notes)
        {
            Assert.StartsWith($"Kategori {categoryName}. Unit belum diteruskan. Target selesai ", n.Body, StringComparison.Ordinal);
            Assert.EndsWith(" WIB.", n.Body, StringComparison.Ordinal);
            Assert.Equal("/corporate/customer-relationship-management/service-complaints/escalations", n.DeepLinkUrl);
            Assert.Equal(HrdNotificationPriorities.High, n.Priority);
            AssertNoReporterIdentity(n);
        }

        Assert.Contains("23 Des 2026 23.59", notes.Single(x => x.ReferenceId == red.Id).Body, StringComparison.Ordinal);

        // Bukan Merah tidak memberi tahu siapa pun.
        await FamilyAsync(env, CrmComplaintLevel.Green);
        Assert.Equal(2, (await NotificationsAsync(env)).Count);
    }

    [Fact]
    public async Task Eskalasi_mengikuti_master_EscalateToManagement()
    {
        using var env = await CreateAsync();
        var yellowTarget = await env.Context.MstCrmComplaintLevelTargets.SingleAsync(x => x.Level == CrmComplaintLevel.Yellow);
        yellowTarget.EscalateToManagement = true;
        var redTarget = await env.Context.MstCrmComplaintLevelTargets.SingleAsync(x => x.Level == CrmComplaintLevel.Red);
        redTarget.EscalateToManagement = false;
        await env.Context.SaveChangesAsync();

        var yellow = await FamilyAsync(env, CrmComplaintLevel.Yellow);
        await FamilyAsync(env, CrmComplaintLevel.Red);

        var note = Assert.Single(await NotificationsAsync(env, env.Direksi));
        Assert.Equal($"Pengaduan Kuning: {yellow.ComplaintNumber}", note.Title);
        var list = Data<PagedResult<CrmIncidentListItemResponse>>(await env.Controller(env.Direksi).GetEscalations(new CrmComplaintListQuery(), default));
        Assert.Equal(yellow.Id, Assert.Single(list.Items).Id);
    }

    // ------------------------------------------------------------------
    // AT-85 / FR-CRM-159 / 25.2: scheduler asli lewat DI
    // ------------------------------------------------------------------

    private sealed class SchedulerHost : IDisposable
    {
        public SchedulerHost(TestDatabase db)
        {
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["CustomerRelationshipManagement:Scheduler:Enabled"] = "true",
                    ["CustomerRelationshipManagement:Scheduler:IntervalMinutes"] = "5"
                })
                .Build();
            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddLogging(b => b.AddProvider(Logs));
            services.AddScoped(_ => db.CreateContext());
            services.AddScoped<IHrdNotificationService>(sp => CrmTestData.NotificationService(sp.GetRequiredService<ApplicationDbContext>()));
            // Seperti Program.cs: langkah undangan survei (BE-CRM-121) memakai SmtpEmailSender (Email:Smtp mati di uji ini).
            services.Configure<SmtpEmailOptions>(configuration.GetSection(SmtpEmailOptions.SectionName));
            services.AddScoped<SmtpEmailSender>();
            services.AddCustomerRelationshipManagement(configuration);
            Provider = services.BuildServiceProvider();
        }

        public Be104SchedulerTests.CapturingLoggerProvider Logs { get; } = new();
        public ServiceProvider Provider { get; }
        public CrmSchedulerRunner Runner => Provider.GetRequiredService<CrmSchedulerRunner>();

        public void Dispose() => Provider.Dispose();
    }

    [Fact]
    public async Task AT85_scheduler_berjalan_dua_kali_Supervise_menerima_satu_pemberitahuan_per_pelanggaran()
    {
        using var env = await CreateAsync();
        using var host = new SchedulerHost(env.Db);

        var steps = host.Provider.CreateScope().ServiceProvider.GetServices<ICrmSchedulerStep>().ToList();
        Assert.Contains(steps, x => x is CrmServiceComplaintAlertStep && x.JobName == CrmServiceComplaintAlertStep.StepJobName);

        var init = await host.Runner.RunRoundAsync(Now);
        Assert.Equal(CrmSchedulerStepOutcome.Initialized,
            Assert.Single(init.Steps, x => x.JobName == CrmServiceComplaintAlertStep.StepJobName).Outcome);

        // Diterima Senin 10.00: tanggapan awal paling lambat Selasa 10.00, selesai Kamis 17 Des 23.59.
        var created = await FamilyAsync(env, CrmComplaintLevel.Yellow);
        Assert.Equal(Wib(2026, 12, 15, 10, 0), created.InitialResponseDueAt);

        await host.Runner.RunRoundAsync(Wib(2026, 12, 15, 9, 55));
        Assert.Empty(await NotificationsAsync(env, env.Kepala));

        var late1 = await host.Runner.RunRoundAsync(Wib(2026, 12, 15, 10, 5));
        var late2 = await host.Runner.RunRoundAsync(Wib(2026, 12, 15, 10, 10));
        Assert.All(late1.Steps.Concat(late2.Steps), x => Assert.Equal(CrmSchedulerStepOutcome.Succeeded, x.Outcome));

        var initial = Assert.Single(await NotificationsAsync(env, env.Kepala));
        Assert.Equal($"Pengaduan terlambat: {created.ComplaintNumber}", initial.Title);
        Assert.Equal("Tingkat Kuning (sedang). Unit belum diteruskan. Target tanggapan awal 15 Des 2026 10.00 WIB terlewati.", initial.Body);
        Assert.Equal("/corporate/customer-relationship-management/service-complaints/supervision", initial.DeepLinkUrl);
        Assert.StartsWith(CrmStaffNotifier.BuildDedupKey("complaint", created.Id, CrmServiceComplaintAlertService.InitialResponseOverdueVariant) + "|",
            initial.DedupKey, StringComparison.Ordinal);
        AssertNoReporterIdentity(initial);
        Assert.Empty(await NotificationsAsync(env, env.Officer));
        Assert.Contains("terlambat 1", late1.Steps.Single(x => x.JobName == CrmServiceComplaintAlertStep.StepJobName).Summary, StringComparison.Ordinal);
        Assert.Contains("terlambat 0", late2.Steps.Single(x => x.JobName == CrmServiceComplaintAlertStep.StepJobName).Summary, StringComparison.Ordinal);

        // Tanda Terlambat di daftar dan di pengawasan.
        env.Clock.UtcNow = Wib(2026, 12, 15, 10, 10);
        var list = await env.Query.ListAsync(new CrmComplaintListQuery { IsLate = CrmComplaintLateFilter.InitialResponse });
        Assert.True(Assert.Single(list.Items).IsInitialResponseLate);
        var supervision = Data<PagedResult<CrmComplaintListItemResponse>>(
            await env.Controller(env.Kepala).GetSupervision(new CrmComplaintListQuery(), default));
        Assert.Equal(created.Id, Assert.Single(supervision.Items).Id);

        // Penyelesaian terlambat adalah pelanggaran kedua: satu pemberitahuan lagi, tidak lebih.
        await host.Runner.RunRoundAsync(Wib(2026, 12, 18, 0, 5));
        await host.Runner.RunRoundAsync(Wib(2026, 12, 18, 0, 10));
        var all = await NotificationsAsync(env, env.Kepala);
        Assert.Equal(2, all.Count);
        Assert.Equal("Tingkat Kuning (sedang). Unit belum diteruskan. Target penyelesaian 17 Des 2026 23.59 WIB terlewati.", all[1].Body);

        var events = await AlertEventsAsync(env, created.Id);
        Assert.Equal(
            new[] { CrmServiceComplaintAlertService.InitialResponseTargetLabel, CrmServiceComplaintAlertService.ResolutionTargetLabel },
            events.Where(x => x.Type == CrmComplaintEventType.OverdueNotified).Select(x => x.To));
        Assert.All(events.Where(x => x.Type == CrmComplaintEventType.OverdueNotified), x => Assert.Equal(1, x.Count));
    }

    [Fact]
    public async Task Pelanggaran_sebelum_langkah_aktif_tidak_diberitahukan_dan_tanggapan_awal_tercatat_menghentikan()
    {
        using var env = await CreateAsync();
        using var host = new SchedulerHost(env.Db);
        var early = await FamilyAsync(env, CrmComplaintLevel.Yellow);
        env.Clock.UtcNow = Wib(2026, 12, 14, 11, 0);
        var responded = await FamilyAsync(env, CrmComplaintLevel.Yellow);
        await env.Crm.RecordInitialResponseAsync(responded.Id, new RecordCrmInitialResponseRequest
        {
            Note = "Pelapor sudah ditelepon.", ExpectedRowVersion = await RvAsync(env, responded.Id)
        }, env.Officer);

        // Langkah baru aktif Rabu: target tanggapan awal Selasa sudah lewat sebelum aktif.
        await host.Runner.RunRoundAsync(Wib(2026, 12, 16, 12, 0));
        await host.Runner.RunRoundAsync(Wib(2026, 12, 16, 12, 5));
        Assert.Empty(await NotificationsAsync(env, env.Kepala));

        // Target penyelesaian Kamis sesudah aktif tetap diberitahukan, untuk kedua pengaduan.
        await host.Runner.RunRoundAsync(Wib(2026, 12, 18, 0, 5));
        var notes = await NotificationsAsync(env, env.Kepala);
        Assert.Equal(2, notes.Count);
        Assert.All(notes, x => Assert.Contains("Target penyelesaian", x.Body, StringComparison.Ordinal));
        Assert.Equal(new[] { early.Id, responded.Id }.OrderBy(x => x), notes.Select(x => x.ReferenceId!.Value).OrderBy(x => x));
    }

    // ------------------------------------------------------------------
    // Daftar Diduga IKP, eskalasi, pengawasan
    // ------------------------------------------------------------------

    [Fact]
    public async Task Daftar_IKP_dan_eskalasi_tanpa_identitas_pelapor_dan_cari_nama_tidak_membuka_identitas()
    {
        using var env = await CreateAsync();
        var plain = await FamilyAsync(env, CrmComplaintLevel.Yellow, description: "Antrean farmasi terlalu lama sore ini.");
        var ikp = await FamilyAsync(env, CrmComplaintLevel.Green, suspected: true);
        var red = await FamilyAsync(env, CrmComplaintLevel.Red, description: "Lift rawat inap mati dua jam.");
        await env.Controller(env.Officer).RecordIncidentReference(ikp.Id, new RecordCrmIncidentReferenceRequest
        {
            IncidentReportReference = "IKP-2026-0012", ExpectedRowVersion = await RvAsync(env, ikp.Id)
        }, default);

        var incidents = Data<PagedResult<CrmIncidentListItemResponse>>(
            await env.Controller(env.Mutu1).GetSuspectedIncidents(new CrmComplaintListQuery(), default));
        var item = Assert.Single(incidents.Items);
        Assert.Equal((ikp.Id, LongDescription, Wib(2026, 12, 14, 8, 15), "IKP-2026-0012"),
            (item.Id, item.Description, item.IncidentAt!.Value, item.IncidentReportReference));
        Assert.Equal((CrmComplaintLevel.Red, "Merah (berat)", true), (item.Level, item.LevelName, item.IsSuspectedIncident));

        var escalations = Data<PagedResult<CrmIncidentListItemResponse>>(
            await env.Controller(env.Direksi).GetEscalations(new CrmComplaintListQuery(), default));
        Assert.Equal(new[] { ikp.Id, red.Id }.OrderBy(x => x), escalations.Items.Select(x => x.Id).OrderBy(x => x));
        Assert.DoesNotContain(escalations.Items, x => x.Id == plain.Id);

        // Bentuk kontrak: tanpa reporterDisplay maupun identitas pelapor apa pun.
        var json = JsonSerializer.Serialize(incidents.Items.Concat(escalations.Items), new JsonSerializerOptions(JsonSerializerDefaults.Web));
        foreach (var forbidden in new[] { "reporterDisplay", "reporterName", "reporterContact", "patientId", "socialMediaUrl", ReporterName, ReporterContact, ReporterRelationship })
        {
            Assert.DoesNotContain(forbidden, json, StringComparison.Ordinal);
        }

        Assert.DoesNotContain(typeof(CrmIncidentListItemResponse).GetProperties(), p => p.Name.StartsWith("Reporter", StringComparison.Ordinal) && p.Name != "ReporterType");

        // Cari nama pelapor: daftar petugas menemukan tiga, daftar IKP dan eskalasi tidak menemukan apa pun.
        var byName = new CrmComplaintListQuery { Search = "Lestari" };
        Assert.Equal(3, (await env.Query.ListAsync(byName)).TotalData);
        Assert.Equal(0, (await env.Query.ListSuspectedIncidentsAsync(byName)).TotalData);
        Assert.Equal(0, (await env.Query.ListEscalationsAsync(byName)).TotalData);
        Assert.Equal(1, (await env.Query.ListSuspectedIncidentsAsync(new CrmComplaintListQuery { Search = ikp.ComplaintNumber })).TotalData);

        // Filter daftar petugas tetap berlaku (status).
        Assert.Equal(0, (await env.Query.ListEscalationsAsync(new CrmComplaintListQuery { Status = [CrmComplaintStatus.Closed] })).TotalData);
    }

    [Fact]
    public async Task Daftar_pengawasan_berisi_Terlambat_jenis_apa_pun_dan_tanpa_penerima_IKP()
    {
        using var env = await CreateAsync();
        var a = await FamilyAsync(env, CrmComplaintLevel.Yellow, description: "Antrean farmasi terlalu lama sore ini.");
        var b = await FamilyAsync(env, CrmComplaintLevel.Green, description: "Kamar mandi bangsal kotor sejak pagi.");
        var controller = env.Controller(env.Kepala);

        Assert.Empty(Data<PagedResult<CrmComplaintListItemResponse>>(await controller.GetSupervision(new CrmComplaintListQuery(), default)).Items);

        // Selasa 11.00: tanggapan awal keduanya lewat; Hijau (24 jam) juga lewat target selesai.
        env.Clock.UtcNow = Wib(2026, 12, 15, 11, 0);
        var page = Data<PagedResult<CrmComplaintListItemResponse>>(await controller.GetSupervision(new CrmComplaintListQuery(), default));
        Assert.Equal(new[] { b.Id, a.Id }, page.Items.Select(x => x.Id));
        Assert.Equal(ReporterName, page.Items[0].ReporterDisplay);

        var resolutionOnly = Data<PagedResult<CrmComplaintListItemResponse>>(
            await controller.GetSupervision(new CrmComplaintListQuery { IsLate = CrmComplaintLateFilter.Resolution }, default));
        Assert.Equal(b.Id, Assert.Single(resolutionOnly.Items).Id);
    }

    // ------------------------------------------------------------------
    // Validasi, konflik, rollback, audit
    // ------------------------------------------------------------------

    [Fact]
    public async Task Pasang_IKP_menolak_alasan_pendek_id_asing_versi_basi_keadaan_sama_dan_pengaduan_Selesai()
    {
        using var env = await CreateAsync();
        var created = await FamilyAsync(env, CrmComplaintLevel.Green);
        var controller = env.Controller(env.Officer);

        var shortReason = await controller.SetSuspectedIncident(created.Id, await FlagAsync(env, created.Id, true, "pendek"), default);
        Assert.Equal(400, Status(shortReason));
        Assert.Equal("Tulis alasan minimal 10 karakter.", Message(shortReason));

        Assert.Equal(404, Status(await controller.SetSuspectedIncident(Guid.NewGuid(), await FlagAsync(env, created.Id, true), default)));

        var stale = await controller.SetSuspectedIncident(created.Id, new SetCrmSuspectedIncidentRequest
        {
            IsSuspectedIncident = true, Reason = ValidReason, ExpectedRowVersion = Guid.NewGuid()
        }, default);
        Assert.Equal(409, Status(stale));
        Assert.Equal(CrmServiceComplaintService.StaleRowVersionMessage, Message(stale));

        var unflagNothing = await controller.SetSuspectedIncident(created.Id, await FlagAsync(env, created.Id, false), default);
        Assert.Equal(400, Status(unflagNothing));

        // Rollback: penolakan tidak mengubah tingkat, tidak mencatat riwayat, dan tidak memberi tahu siapa pun.
        using (var check = env.Db.CreateContext())
        {
            var stored = await check.CrmServiceComplaints.AsNoTracking().SingleAsync(x => x.Id == created.Id);
            Assert.Equal((CrmComplaintLevel.Green, false, created.RowVersion), (stored.Level, stored.IsSuspectedIncident, stored.RowVersion));
            Assert.False(await check.CrmServiceComplaintEvents.AnyAsync(x => x.ComplaintId == created.Id && x.EventType == CrmComplaintEventType.IncidentFlagged));
        }

        Assert.Empty(await NotificationsAsync(env));

        // VAL-42: pengaduan Selesai.
        var other = await FamilyAsync(env, CrmComplaintLevel.Green);
        await env.Crm.CloseAsDuplicateAsync(other.Id, new CloseCrmComplaintAsDuplicateRequest
        {
            DuplicateOfComplaintId = created.Id, ExpectedRowVersion = await RvAsync(env, other.Id)
        }, env.Officer);
        var closed = await controller.SetSuspectedIncident(other.Id, await FlagAsync(env, other.Id, true), default);
        Assert.Equal(409, Status(closed));
        Assert.Equal(CrmServiceComplaintService.ClosedComplaintMessage, Message(closed));
        Assert.Equal(409, Status(await controller.RecordIncidentReference(other.Id, new RecordCrmIncidentReferenceRequest
        {
            IncidentReportReference = "IKP-2026-0099", ExpectedRowVersion = await RvAsync(env, other.Id)
        }, default)));
    }

    [Fact]
    public async Task Nomor_laporan_IKP_dicatat_diganti_divalidasi_dan_audit_tanpa_alasan()
    {
        using var env = await CreateAsync();
        var created = await FamilyAsync(env, CrmComplaintLevel.Green);
        var controller = env.Controller(env.Officer);
        await controller.SetSuspectedIncident(created.Id, await FlagAsync(env, created.Id, true), default);

        async Task<IActionResult> RecordAsync(string? value) =>
            await controller.RecordIncidentReference(created.Id, new RecordCrmIncidentReferenceRequest
            {
                IncidentReportReference = value, ExpectedRowVersion = await RvAsync(env, created.Id)
            }, default);

        Assert.Equal(400, Status(await RecordAsync("   ")));
        Assert.Equal(400, Status(await RecordAsync(new string('9', CrmServiceComplaintService.IncidentReportReferenceMaxLength + 1))));

        var first = Data<CrmComplaintDetailResponse>(await RecordAsync("  IKP-2026-0012 "));
        Assert.Equal("IKP-2026-0012", first.IncidentReportReference);
        Assert.Equal(400, Status(await RecordAsync("IKP-2026-0012")));
        var replaced = Data<CrmComplaintDetailResponse>(await RecordAsync("IKP-2026-0013"));
        Assert.Equal("IKP-2026-0013", replaced.IncidentReportReference);
        var history = replaced.Events.Where(x => x.EventType == CrmComplaintEventType.IncidentReportReferenceRecorded).ToList();
        Assert.Equal(
            new (string?, string?)[] { (null, "IKP-2026-0012"), ("IKP-2026-0012", "IKP-2026-0013") },
            history.Select(x => (x.FromValue, x.ToValue)));

        var audits = env.Logs.Entries.Select(x => x.Message).ToList();
        Assert.Contains(audits, x => x.Contains("ServiceComplaint.SetSuspectedIncident", StringComparison.Ordinal) &&
                                     x.Contains($"Diduga IKP dipasang pada pengaduan {created.ComplaintNumber}", StringComparison.Ordinal) &&
                                     x.Contains("Hijau → Merah", StringComparison.Ordinal));
        Assert.Contains(audits, x => x.Contains($"Nomor laporan IKP pengaduan {created.ComplaintNumber} ({created.Id:D}) diganti.", StringComparison.Ordinal));
        Assert.DoesNotContain(audits, x => x.Contains("RAHASIA-IKP", StringComparison.Ordinal));
        Assert.DoesNotContain(audits, x => x.Contains(ReporterName, StringComparison.Ordinal) || x.Contains(ReporterContact, StringComparison.Ordinal));
        Assert.DoesNotContain(audits, x => x.Contains("obat yang salah", StringComparison.Ordinal));
    }

    // ------------------------------------------------------------------
    // Izin (permission-audit-matrix v3) dengan pemeriksa izin asli
    // ------------------------------------------------------------------

    private static async Task<int?> AuthorizeAsync(Env env, string action, Guid userId)
    {
        var method = typeof(CrmServiceComplaintsController).GetMethod(action)!;
        var arguments = method.GetCustomAttribute<AccessPermissionAttribute>()!.Arguments!.Cast<string>().ToArray();
        var filter = new AccessPermissionFilter(env.Access, env.Logger, arguments[0], arguments[1], arguments[2], arguments[3]);
        var context = new AuthorizationFilterContext(
            new ActionContext(new DefaultHttpContext { User = As(userId) }, new RouteData(), new ActionDescriptor()),
            new List<IFilterMetadata>());

        await filter.OnAuthorizationAsync(context);
        return context.Result is null ? null : Assert.IsAssignableFrom<ObjectResult>(context.Result).StatusCode;
    }

    [Fact]
    public async Task Izin_endpoint_BE_CRM_113_sesuai_matriks_dan_ditegakkan_pemeriksa_asli()
    {
        var expected = new Dictionary<string, (string Action, string AccessType, string Route)>
        {
            [nameof(CrmServiceComplaintsController.SetSuspectedIncident)] = ("FlagSuspectedIncident", "Update", "{id:guid}/suspected-incident"),
            [nameof(CrmServiceComplaintsController.RecordIncidentReference)] = ("Update", "Update", "{id:guid}/incident-reference"),
            [nameof(CrmServiceComplaintsController.GetSuspectedIncidents)] = ("ReceiveSuspectedIncident", "Read", "suspected-incidents"),
            [nameof(CrmServiceComplaintsController.GetEscalations)] = ("ReceiveEscalation", "Read", "escalations"),
            [nameof(CrmServiceComplaintsController.GetSupervision)] = ("Supervise", "Read", "supervision")
        };

        foreach (var (name, value) in expected)
        {
            var method = typeof(CrmServiceComplaintsController).GetMethod(name)!;
            var permission = method.GetCustomAttribute<AccessPermissionAttribute>()!.Arguments!.Take(2).Cast<string>().ToArray();
            Assert.Equal(new[] { "CrmServiceComplaint", value.Action }, permission);
            var accessAction = method.GetCustomAttribute<AccessActionAttribute>()!;
            Assert.Equal((value.Action, value.AccessType), (accessAction.ActionName, accessAction.AccessType));
            Assert.Equal(value.Route, method.GetCustomAttributes().OfType<Microsoft.AspNetCore.Mvc.Routing.HttpMethodAttribute>().Single().Template);
            Assert.Null(method.GetCustomAttribute<Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute>());
        }

        using var env = await CreateAsync();
        var supervision = nameof(CrmServiceComplaintsController.GetSupervision);
        var incidents = nameof(CrmServiceComplaintsController.GetSuspectedIncidents);
        var escalations = nameof(CrmServiceComplaintsController.GetEscalations);
        var flag = nameof(CrmServiceComplaintsController.SetSuspectedIncident);
        var reference = nameof(CrmServiceComplaintsController.RecordIncidentReference);

        Assert.Null(await AuthorizeAsync(env, supervision, env.Kepala));
        Assert.Equal(403, await AuthorizeAsync(env, supervision, env.Officer));
        Assert.Null(await AuthorizeAsync(env, incidents, env.Mutu1));
        Assert.Null(await AuthorizeAsync(env, incidents, env.Mutu2));
        Assert.Equal(403, await AuthorizeAsync(env, incidents, env.Officer));
        Assert.Equal(403, await AuthorizeAsync(env, incidents, env.Direksi));
        Assert.Null(await AuthorizeAsync(env, escalations, env.Direksi));
        Assert.Equal(403, await AuthorizeAsync(env, escalations, env.Mutu1));
        Assert.Null(await AuthorizeAsync(env, flag, env.Officer));
        Assert.Equal(403, await AuthorizeAsync(env, flag, env.Kepala));
        Assert.Null(await AuthorizeAsync(env, reference, env.Officer));
        Assert.Equal(403, await AuthorizeAsync(env, reference, env.Mutu1));
    }
}

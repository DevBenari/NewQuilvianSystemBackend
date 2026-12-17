using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Security;
using QuilvianSystemBackend.Tests.Crm.Infrastructure;

namespace QuilvianSystemBackend.Tests.Crm;

/// <summary>BE-CRM-102 kriteria (3) AT-94 dan (4) notifikasi sekali per kunci kejadian.</summary>
public class Be102RecipientAndNotifierTests
{
    private const string Resource = "CrmServiceComplaint";
    private const string Action = "ReceiveSuspectedIncident";

    private static readonly DateTime Now = new(2026, 12, 16, 3, 0, 0, DateTimeKind.Utc);

    private sealed record Setup(
        Guid PrimaryHolder,
        Guid SecondaryHolder,
        Guid InactivePlacement,
        Guid ExpiredPlacement,
        Guid FuturePlacement,
        Guid CancelledPlacement,
        Guid InactiveUser,
        Guid DeniedPolicy,
        Guid OtherPermission,
        Guid IkpDepartment,
        Guid OtherDepartment);

    /// <summary>
    /// Departemen IKP × jabatan Komite memegang izin. Hanya dua pengguna yang sah: satu lewat
    /// penempatan utama, satu lewat penempatan sekunder (utamanya di departemen lain tanpa izin).
    /// </summary>
    private static async Task<Setup> SeedAsync(ApplicationDbContext ctx)
    {
        var ikpDept = Guid.NewGuid();
        var komite = Guid.NewGuid();
        var otherDept = Guid.NewGuid();
        var staff = Guid.NewGuid();
        var deniedDept = Guid.NewGuid();

        var permission = await CrmTestData.AddPermissionAsync(ctx, Resource, Action);
        var other = await CrmTestData.AddPermissionAsync(ctx, Resource, "Supervise");
        await CrmTestData.GrantAsync(ctx, permission, ikpDept, komite);
        await CrmTestData.GrantAsync(ctx, permission, deniedDept, komite, isAllowed: false);

        async Task<Guid> User(bool active = true) => await CrmTestData.AddUserAsync(ctx, active);

        var primary = await User();
        await CrmTestData.PlaceAsync(ctx, primary, ikpDept, komite, isPrimary: true);

        var secondary = await User();
        await CrmTestData.PlaceAsync(ctx, secondary, otherDept, staff, isPrimary: true);
        await CrmTestData.PlaceAsync(ctx, secondary, ikpDept, komite, isPrimary: false,
            p => { p.EffectiveStartDate = Now.AddDays(-10); p.EffectiveEndDate = Now.AddDays(10); });

        var inactivePlacement = await User();
        await CrmTestData.PlaceAsync(ctx, inactivePlacement, ikpDept, komite, isPrimary: false, p => p.IsActive = false);

        var expired = await User();
        await CrmTestData.PlaceAsync(ctx, expired, ikpDept, komite, isPrimary: false, p => p.EffectiveEndDate = Now.AddDays(-1));

        var future = await User();
        await CrmTestData.PlaceAsync(ctx, future, ikpDept, komite, isPrimary: false, p => p.EffectiveStartDate = Now.AddDays(1));

        var cancelled = await User();
        await CrmTestData.PlaceAsync(ctx, cancelled, ikpDept, komite, isPrimary: false, p => p.IsCancel = true);

        var inactiveUser = await User(active: false);
        await CrmTestData.PlaceAsync(ctx, inactiveUser, ikpDept, komite, isPrimary: true);

        var denied = await User();
        await CrmTestData.PlaceAsync(ctx, denied, deniedDept, komite, isPrimary: true);

        // Pemegang izin lain (Supervise) tidak ikut menerima IKP.
        var supervisor = await User();
        await CrmTestData.GrantAsync(ctx, other, otherDept, komite);
        await CrmTestData.PlaceAsync(ctx, supervisor, otherDept, komite, isPrimary: true);

        return new Setup(primary, secondary, inactivePlacement, expired, future, cancelled, inactiveUser, denied, supervisor, ikpDept, otherDept);
    }

    [Fact]
    public async Task AT94_penempatan_sekunder_ikut_dan_penempatan_tidak_sah_tidak()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var s = await SeedAsync(ctx);

        var recipients = await new CrmRecipientResolver(ctx).ResolveAsync(Resource, Action, Now);

        Assert.Equal(new[] { s.PrimaryHolder, s.SecondaryHolder }.OrderBy(x => x), recipients);
        Assert.DoesNotContain(s.InactivePlacement, recipients);
        Assert.DoesNotContain(s.ExpiredPlacement, recipients);
        Assert.DoesNotContain(s.FuturePlacement, recipients);
        Assert.DoesNotContain(s.CancelledPlacement, recipients);
        Assert.DoesNotContain(s.InactiveUser, recipients);
        Assert.DoesNotContain(s.DeniedPolicy, recipients);
        Assert.DoesNotContain(s.OtherPermission, recipients);
    }

    [Fact]
    public async Task Izin_tidak_terdaftar_atau_nonaktif_memberi_daftar_kosong()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        await SeedAsync(ctx);
        var resolver = new CrmRecipientResolver(ctx);

        Assert.Empty(await resolver.ResolveAsync(Resource, "TidakAda", Now));

        var action = await ctx.SysActionAccesses.SingleAsync(x => x.ActionName == Action);
        action.IsActive = false;
        await ctx.SaveChangesAsync();
        Assert.Empty(await resolver.ResolveAsync(Resource, Action, Now));
    }

    [Fact]
    public async Task Cakupan_departemen_menghitung_penempatan_sekunder()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var s = await SeedAsync(ctx);
        var service = new CrmDepartmentScopeService(
            ctx,
            // Jalur pengguna tertentu tidak memakai pemeriksa superadmin; instance tanpa konstruktor cukup.
            (AccessPermissionService)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(AccessPermissionService)));

        var secondary = await service.GetUserScopeAsync(s.SecondaryHolder, Resource, Action, Now);
        Assert.False(secondary.IsUnrestricted);
        Assert.Equal(new[] { s.IkpDepartment }, secondary.DepartmentIds);
        Assert.True(secondary.Includes(s.IkpDepartment));
        Assert.False(secondary.Includes(s.OtherDepartment));

        var expired = await service.GetUserScopeAsync(s.ExpiredPlacement, Resource, Action, Now);
        Assert.True(expired.IsEmpty);
    }

    private static CrmStaffNotifier Notifier(ApplicationDbContext ctx, IHrdNotificationService? hr = null) =>
        new(ctx, new CrmRecipientResolver(ctx), hr ?? CrmTestData.NotificationService(ctx), NullLogger<CrmStaffNotifier>.Instance);

    private static CrmStaffNotification Ikp(Guid complaintId) => new(
        Title: "Pengaduan Diduga IKP: PGD-000012",
        Body: "Unit Poli Anak. Waktu kejadian menurut pelapor 15 Des 09.00.",
        ReferenceType: "CrmServiceComplaint",
        ReferenceId: complaintId,
        DedupKey: CrmStaffNotifier.BuildDedupKey("complaint", complaintId, "suspected-incident"));

    [Fact]
    public async Task Notifikasi_dengan_DedupKey_sama_dua_kali_hanya_terkirim_sekali()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var s = await SeedAsync(ctx);
        var complaintId = Guid.NewGuid();

        var first = await Notifier(ctx).NotifyPermissionHoldersAsync(Resource, Action, Ikp(complaintId), Now);
        Assert.Equal(new CrmStaffNotificationResult(2, 2, false), first);

        using var ctx2 = db.CreateContext();
        var second = await Notifier(ctx2).NotifyPermissionHoldersAsync(Resource, Action, Ikp(complaintId), Now);
        Assert.Equal(new CrmStaffNotificationResult(2, 0, false), second);

        using var check = db.CreateContext();
        var rows = await check.HrdNotifications.Where(x => x.ReferenceId == complaintId).ToListAsync();
        Assert.Equal(2, rows.Count);
        Assert.Equal(new[] { s.PrimaryHolder, s.SecondaryHolder }.OrderBy(x => x), rows.Select(x => x.RecipientUserId).OrderBy(x => x));
        Assert.All(rows, x =>
        {
            Assert.Equal("CRM", x.Category);
            Assert.Equal("CRM", x.SourceModule);
            Assert.Equal("CrmServiceComplaint", x.ReferenceType);
            Assert.StartsWith($"crm-complaint:{complaintId:D}:suspected-incident", x.DedupKey);
        });

        // Kunci kejadian lain (mis. eskalasi Merah) tetap terkirim.
        var red = Ikp(complaintId) with { DedupKey = CrmStaffNotifier.BuildDedupKey("complaint", complaintId, "red") };
        using var ctx3 = db.CreateContext();
        Assert.Equal(2, (await Notifier(ctx3).NotifyPermissionHoldersAsync(Resource, Action, red, Now)).CreatedCount);
    }

    [Fact]
    public async Task Tanpa_pemegang_izin_jumlah_penerima_nol()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        await CrmTestData.AddPermissionAsync(ctx, Resource, Action);

        var result = await Notifier(ctx).NotifyPermissionHoldersAsync(Resource, Action, Ikp(Guid.NewGuid()), Now);

        Assert.Equal(new CrmStaffNotificationResult(0, 0, false), result);
        Assert.Equal(0, await ctx.HrdNotifications.CountAsync());
    }

    [Fact]
    public async Task Perubahan_belum_tersimpan_ditolak_agar_tidak_ikut_tersimpan_oleh_HR()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var s = await SeedAsync(ctx);
        ctx.CrmJobCheckpoints.Add(new() { JobName = "uji" });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            Notifier(ctx).NotifyUsersAsync([s.PrimaryHolder], Ikp(Guid.NewGuid())));

        using var check = db.CreateContext();
        Assert.Equal(0, await check.CrmJobCheckpoints.CountAsync());
        Assert.Equal(0, await check.HrdNotifications.CountAsync());
    }

    [Fact]
    public async Task Pusat_pemberitahuan_gagal_tidak_melempar_dan_ditandai_gagal()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var s = await SeedAsync(ctx);

        var result = await Notifier(ctx, new FailingHr()).NotifyUsersAsync([s.PrimaryHolder], Ikp(Guid.NewGuid()));

        Assert.Equal(new CrmStaffNotificationResult(1, 0, true), result);
        Assert.False(ctx.ChangeTracker.HasChanges());
    }

    [Fact]
    public void DedupKey_berformat_crm_jenis_id_varian()
    {
        var id = Guid.Parse("11111111-2222-3333-4444-555555555555");
        Assert.Equal("crm-complaint:11111111-2222-3333-4444-555555555555", CrmStaffNotifier.BuildDedupKey("complaint", id));
        Assert.Equal("crm-complaint:11111111-2222-3333-4444-555555555555:overdue-resolution",
            CrmStaffNotifier.BuildDedupKey("complaint", id, "overdue-resolution"));
    }

    private sealed class FailingHr : IHrdNotificationService
    {
        public Task<int> NotifyUsersAsync(IEnumerable<Guid> userIds, HrdNotificationRequest request, CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("pusat pemberitahuan mati");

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
}

using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Hubs;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.Crm.Infrastructure;

/// <summary>Pembuat data uji CRM di basis data SQLite memori.</summary>
public static class CrmTestData
{
    private static int _counter;

    public static async Task<Guid> AddUserAsync(ApplicationDbContext ctx, bool isActive = true)
    {
        var n = Interlocked.Increment(ref _counter);
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = $"crm.uji.{n}",
            NormalizedUserName = $"CRM.UJI.{n}",
            Email = $"crm.uji.{n}@contoh.test",
            NormalizedEmail = $"CRM.UJI.{n}@CONTOH.TEST",
            UserCode = $"CRMUJI{n:D5}",
            DisplayName = $"Pengguna Uji {n}",
            IsActive = isActive,
            SecurityStamp = Guid.NewGuid().ToString()
        };
        ctx.Users.Add(user);
        await ctx.SaveChangesAsync();
        return user.Id;
    }

    /// <summary>Mendaftarkan izin <c>Resource : Action</c> dan mengembalikan id aksinya.</summary>
    public static async Task<(Guid ControllerId, Guid ActionId)> AddPermissionAsync(ApplicationDbContext ctx, string resource, string action)
    {
        var controller = await ctx.SysControllerAccesses.FirstOrDefaultAsync(x => x.ControllerName == resource);
        if (controller is null)
        {
            controller = new SysControllerAccess { ControllerName = resource, DisplayName = resource, ModuleId = Guid.NewGuid() };
            ctx.SysControllerAccesses.Add(controller);
        }

        var actionAccess = new SysActionAccess { ControllerAccessId = controller.Id, ActionName = action, DisplayName = action };
        ctx.SysActionAccesses.Add(actionAccess);
        await ctx.SaveChangesAsync();
        return (controller.Id, actionAccess.Id);
    }

    public static async Task GrantAsync(ApplicationDbContext ctx, (Guid ControllerId, Guid ActionId) permission, Guid departmentId, Guid positionId, bool isAllowed = true)
    {
        ctx.SysAccessPolicies.Add(new SysAccessPolicy
        {
            DepartmentId = departmentId,
            PositionId = positionId,
            ControllerAccessId = permission.ControllerId,
            ActionAccessId = permission.ActionId,
            IsAllowed = isAllowed
        });
        await ctx.SaveChangesAsync();
    }

    public static async Task<ApplicationUserOrganization> PlaceAsync(
        ApplicationDbContext ctx,
        Guid userId,
        Guid departmentId,
        Guid positionId,
        bool isPrimary,
        Action<ApplicationUserOrganization>? adjust = null)
    {
        var placement = new ApplicationUserOrganization
        {
            UserId = userId,
            DepartmentId = departmentId,
            PositionId = positionId,
            IsPrimary = isPrimary
        };
        adjust?.Invoke(placement);
        ctx.ApplicationUserOrganizations.Add(placement);
        await ctx.SaveChangesAsync();
        return placement;
    }

    public static async Task<MstPatient> AddPatientAsync(ApplicationDbContext ctx, Action<MstPatient>? adjust = null)
    {
        var n = Interlocked.Increment(ref _counter);
        var patient = new MstPatient
        {
            PatientCode = $"PSN-UJI-{n:D5}",
            MedicalRecordNumber = $"RM{n:D6}",
            FullName = $"Pasien Uji {n}"
        };
        adjust?.Invoke(patient);
        ctx.MstPatients.Add(patient);
        await ctx.SaveChangesAsync();
        return patient;
    }

    /// <summary>Pemberitahuan pengaduan (BE-CRM-113) dengan pusat pemberitahuan HR asli kecuali <paramref name="hr"/> diberikan.</summary>
    public static CrmServiceComplaintAlertService AlertService(ApplicationDbContext ctx, IHrdNotificationService? hr = null) =>
        new(
            ctx,
            new CrmStaffNotifier(ctx, new CrmRecipientResolver(ctx), hr ?? NotificationService(ctx), NullLogger<CrmStaffNotifier>.Instance),
            NullLogger<CrmServiceComplaintAlertService>.Instance);

    public static HrdNotificationService NotificationService(ApplicationDbContext ctx) =>
        new(ctx, new NoopHubContext(), NullLogger<HrdNotificationService>.Instance);

    /// <summary>Hub SignalR tiruan: kiriman realtime diabaikan.</summary>
    private sealed class NoopHubContext : IHubContext<HrNotificationHub>
    {
        public IHubClients Clients { get; } = new NoopClients();
        public IGroupManager Groups { get; } = new NoopGroups();

        private sealed class NoopClients : IHubClients
        {
            private static readonly IClientProxy Proxy = new NoopProxy();
            public IClientProxy All => Proxy;
            public IClientProxy AllExcept(IReadOnlyList<string> excludedConnectionIds) => Proxy;
            public IClientProxy Client(string connectionId) => Proxy;
            public IClientProxy Clients(IReadOnlyList<string> connectionIds) => Proxy;
            public IClientProxy Group(string groupName) => Proxy;
            public IClientProxy GroupExcept(string groupName, IReadOnlyList<string> excludedConnectionIds) => Proxy;
            public IClientProxy Groups(IReadOnlyList<string> groupNames) => Proxy;
            public IClientProxy User(string userId) => Proxy;
            public IClientProxy Users(IReadOnlyList<string> userIds) => Proxy;
        }

        private sealed class NoopProxy : IClientProxy
        {
            public Task SendCoreAsync(string method, object?[] args, CancellationToken cancellationToken = default) => Task.CompletedTask;
        }

        private sealed class NoopGroups : IGroupManager
        {
            public Task AddToGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default) => Task.CompletedTask;
            public Task RemoveFromGroupAsync(string connectionId, string groupName, CancellationToken cancellationToken = default) => Task.CompletedTask;
        }
    }
}

using System.Data.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;
using QuilvianSystemBackend.Shared.HumanResource.Services;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// Dasar uji PLAN-REPAIR-048: mesin alur persetujuan NYATA di SQLite dengan penangan SPPD, cuti, dan penyesuaian saldo. Tokohnya:
/// Yudha (staf SDM, atasan Hartini), Novi (perawat, atasan Endang), Bambang (Manajer Finance), Hendra (Direktur Utama).
/// </summary>
public abstract class PengelolaanTenagaKerjaUji : IDisposable
{
    protected readonly TestDatabase Db = TestDatabase.Create();
    protected readonly Dictionary<string, (Guid Wf, Guid User)> P = new();
    protected readonly Guid Departemen = Guid.NewGuid();

    // Kunci baris memakai SQL PostgreSQL; SQLite tidak mengenalnya.
    private sealed class KunciPostgresKeSqlite : DbCommandInterceptor
    {
        private static void Ubah(DbCommand c)
        {
            if (c.CommandText.Contains("pg_advisory_xact_lock", StringComparison.OrdinalIgnoreCase)) { c.CommandText = "SELECT 1;"; return; }
            if (!c.CommandText.Contains("FOR UPDATE", StringComparison.Ordinal)) return;
            c.CommandText = c.CommandText.Replace("public.\"", "\"", StringComparison.Ordinal).Replace("FOR UPDATE", string.Empty, StringComparison.Ordinal);
        }

        public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand c, CommandEventData e, InterceptionResult<DbDataReader> r) { Ubah(c); return r; }

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand c, CommandEventData e, InterceptionResult<DbDataReader> r, CancellationToken t = default) { Ubah(c); return ValueTask.FromResult(r); }

        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand c, CommandEventData e, InterceptionResult<int> r, CancellationToken t = default) { Ubah(c); return ValueTask.FromResult(r); }
    }

    protected sealed class PabrikKonteks(TestDatabase db) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => db.CreateContext(new KunciPostgresKeSqlite());
    }

    private sealed class TanpaNotifikasi : IUnifiedNotificationGatewayService
    {
        public Task SendInstantNotificationAsync(Guid recipientEmployeeId, string title, string message, string channel = "WebPush") => Task.CompletedTask;
        public Task SendInstantNotificationToUserAsync(Guid recipientUserId, string title, string message, string? deepLinkUrl = null, Guid? workflowInstanceId = null, string priority = HrdNotificationPriorities.Normal, string? dedupKey = null) => Task.CompletedTask;
        public Task<int> SendApprovalDigestAsync() => Task.FromResult(0);
    }

    protected PengelolaanTenagaKerjaUji()
    {
        using var ctx = Db.CreateContext();
        var mulai = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var unit = Guid.NewGuid();
        ctx.MstOrganizationUnits.Add(new MstOrganizationUnit { Id = unit, LegalEntityId = Guid.NewGuid(), UnitCode = "RI", UnitName = "Rawat Inap" });
        foreach (var nama in new[] { "Yudha", "Hartini", "Novi", "Endang", "Bambang", "Hendra" })
        {
            var (wf, user) = (Guid.NewGuid(), Guid.NewGuid());
            P[nama] = (wf, user);
            ctx.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = wf, ProfileCode = "P-" + nama, DisplayName = nama, UserType = UserType.Employee, PrimaryDepartmentId = Departemen, IsActive = true });
            ctx.Users.Add(new ApplicationUser { Id = user, UserName = nama, UserCode = nama.ToUpperInvariant().PadRight(8, 'X')[..8], DisplayName = nama, UserType = UserType.Employee, WorkforceProfileId = wf, IsActive = true });
            ctx.WfpOrganizationAssignments.Add(new WfpOrganizationAssignment
            {
                WorkforceProfileId = wf, OrganizationUnitId = unit, DepartmentId = Departemen, PositionId = Guid.NewGuid(), AssignmentType = "Primary",
                IsPrimary = true, EffectiveStartDate = mulai, IsActive = true,
            });
        }

        foreach (var (bawahan, atasan) in new[] { ("Yudha", "Hartini"), ("Novi", "Endang"), ("Bambang", "Hendra") })
        {
            ctx.WfpManagerAssignments.Add(new WfpManagerAssignment
            {
                WorkforceProfileId = P[bawahan].Wf, ManagerWorkforceProfileId = P[atasan].Wf, ManagerType = "Direct", EffectiveStartDate = mulai,
                IsPrimaryManager = true, CanApproveRequests = true, IsActive = true,
            });
        }

        ctx.SaveChanges();
    }

    public void Dispose() => Db.Dispose();

    protected ApplicationDbContext Konteks() => Db.CreateContext(new KunciPostgresKeSqlite());

    /// <summary>Penangan siklus referensi: SPPD, cuti, dan penyesuaian saldo cuti.</summary>
    protected static WorkflowReferenceLifecycleService Siklus(ApplicationDbContext ctx)
    {
        var sppd = new BusinessTravelWorkflowLifecycleHandler(ctx, new TravelAttendanceAndRosterLockService(ctx), NullLogger<BusinessTravelWorkflowLifecycleHandler>.Instance);
        var cuti = new LeaveRequestWorkflowLifecycleService(ctx, new LeaveRequestBalanceLifecycleService(ctx), NullLogger<LeaveRequestWorkflowLifecycleService>.Instance);
        var penyesuaian = new LeaveAdjustmentWorkflowLifecycleService(ctx, new LeaveAdjustmentPostingService(ctx));
        return new WorkflowReferenceLifecycleService(
            ctx, null!, null!, penyesuaian, cuti, null!, null!, null!, null!, null!, null!, null!,
            NullLogger<WorkflowReferenceLifecycleService>.Instance, new IWorkflowReferenceLifecycleHandler[] { sppd });
    }

    protected static WorkflowService Alur(ApplicationDbContext ctx, Guid pelaku)
    {
        var http = Pelaku.Sebagai(pelaku);
        var userManager = new UserManager<ApplicationUser>(
            new TanpaPeranStore(ctx), Options.Create(new IdentityOptions()), new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(), Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(), new IdentityErrorDescriber(), null!, NullLogger<UserManager<ApplicationUser>>.Instance);
        return new WorkflowService(ctx, new HumanResourceContextService(ctx, http, userManager), userManager, http, Siklus(ctx));
    }

    protected WorkflowApprovalActionService Kotak(ApplicationDbContext ctx, string pelaku) =>
        new(ctx, Alur(ctx, P[pelaku].User), new ApprovalInboxQueryService(ctx), new TanpaNotifikasi(), NullLogger<WorkflowApprovalActionService>.Instance);
}

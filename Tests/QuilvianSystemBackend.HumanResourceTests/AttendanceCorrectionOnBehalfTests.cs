using System.Data.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Shared.HumanResource.Services;

namespace QuilvianSystemBackend.Tests.HumanResource;

// PLAN-REPAIR-047 M5 (HRD-DEC-028) — koreksi presensi atas nama pegawai langsung diajukan dengan pegawai sebagai pemohon.
// Yudha (SDM, atasan Hartini) mengajukan untuk Rani (atasan Endang); Tono tanpa atasan; Dina tanpa akun.
public sealed class AttendanceCorrectionOnBehalfTests : IDisposable
{
    private static readonly DateOnly Hari = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(-1);
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Dictionary<string, (Guid Wf, Guid User, Guid Daily)> _p = new();

    // Workflow V2 mengunci baris dengan SQL PostgreSQL; SQLite tidak mengenalnya.
    private sealed class KunciPostgresKeSqlite : DbCommandInterceptor
    {
        private static void Ubah(DbCommand c)
        {
            if (!c.CommandText.Contains("FOR UPDATE", StringComparison.Ordinal)) return;
            c.CommandText = c.CommandText.Replace("public.\"", "\"", StringComparison.Ordinal).Replace("FOR UPDATE", string.Empty, StringComparison.Ordinal);
        }

        public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand c, CommandEventData e, InterceptionResult<DbDataReader> r) { Ubah(c); return r; }

        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand c, CommandEventData e, InterceptionResult<DbDataReader> r, CancellationToken t = default) { Ubah(c); return ValueTask.FromResult(r); }
    }

    public AttendanceCorrectionOnBehalfTests()
    {
        using var ctx = _db.CreateContext();
        var mulai = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var unit = Guid.NewGuid();
        ctx.MstOrganizationUnits.Add(new MstOrganizationUnit { Id = unit, LegalEntityId = Guid.NewGuid(), UnitCode = "RI", UnitName = "Rawat Inap" });
        foreach (var nama in new[] { "Yudha", "Hartini", "Rani", "Endang", "Tono", "Dina" })
        {
            var (wf, user, daily) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
            _p[nama] = (wf, user, daily);
            ctx.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = wf, ProfileCode = "P-" + nama, DisplayName = nama, UserType = UserType.Employee, IsActive = true });
            if (nama != "Dina")
            {
                ctx.Users.Add(new ApplicationUser { Id = user, UserName = nama, UserCode = nama.ToUpperInvariant().PadRight(8, 'X')[..8], DisplayName = nama, UserType = UserType.Employee, WorkforceProfileId = wf, IsActive = true });
            }

            ctx.WfpOrganizationAssignments.Add(new WfpOrganizationAssignment
            {
                WorkforceProfileId = wf, OrganizationUnitId = unit, DepartmentId = Guid.NewGuid(), PositionId = Guid.NewGuid(), AssignmentType = "Primary",
                IsPrimary = true, EffectiveStartDate = mulai, IsActive = true,
            });
        }

        foreach (var (bawahan, atasan) in new[] { ("Yudha", "Hartini"), ("Rani", "Endang") })
        {
            ctx.WfpManagerAssignments.Add(new WfpManagerAssignment
            {
                WorkforceProfileId = _p[bawahan].Wf, ManagerWorkforceProfileId = _p[atasan].Wf, ManagerType = "Direct", EffectiveStartDate = mulai,
                IsPrimaryManager = true, CanApproveRequests = true, IsActive = true,
            });
        }

        var definisi = Guid.NewGuid();
        ctx.Set<MstWorkflowDefinition>().Add(new MstWorkflowDefinition
        {
            Id = definisi, WorkflowCode = AttendanceCorrectionService.DefaultWorkflowCode, WorkflowName = "Persetujuan Koreksi Presensi", RequestType = "AttendanceCorrection",
            WorkflowCategory = "Attendance", Version = 1, WorkflowStatus = "Active", IsActive = true, StopOnRejection = true, IsDefault = true,
        });
        ctx.Set<MstWorkflowStep>().Add(new MstWorkflowStep
        {
            WorkflowDefinitionId = definisi, StepCode = "ATASAN", StepName = "Atasan langsung pemohon", StepOrder = 1, StepType = WorkflowValueConstants.StepType.Approval,
            ApprovalMode = WorkflowValueConstants.ApprovalMode.Any, RequiredApprovalCount = 1, ApproverSourceType = WorkflowValueConstants.ApproverSource.RequesterManager,
            IsRequired = true, AllowSelfApproval = false, IsActive = true,
        });
        ctx.SaveChanges();

        foreach (var nama in new[] { "Rani", "Tono", "Dina" })
        {
            ctx.Set<HrdAttendanceDaily>().Add(new HrdAttendanceDaily
            {
                Id = _p[nama].Daily, WorkforceProfileId = _p[nama].Wf, UserId = nama == "Dina" ? _p["Yudha"].User : _p[nama].User, UserType = UserType.Employee,
                AttendanceDate = Hari, AttendanceStatus = "NoScan", ProcessingStatus = "Processed", IsActive = true,
            });
        }

        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private async Task<AttendanceCorrectionServiceResult<AttendanceCorrectionDetailResponse>> AjukanAsync(string pegawai)
    {
        await using var ctx = _db.CreateContext(new KunciPostgresKeSqlite());
        var http = Pelaku.Sebagai(_p["Yudha"].User);
        var userManager = new UserManager<ApplicationUser>(
            new TanpaPeranStore(ctx), Options.Create(new IdentityOptions()), new PasswordHasher<ApplicationUser>(),
            Array.Empty<IUserValidator<ApplicationUser>>(), Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(), new IdentityErrorDescriber(), null!, NullLogger<UserManager<ApplicationUser>>.Instance);
        var koreksi = new AttendanceCorrectionWorkflowLifecycleService(ctx, NullLogger<AttendanceCorrectionWorkflowLifecycleService>.Instance, null!);
        var lifecycle = new WorkflowReferenceLifecycleService(
            ctx, null!, koreksi, null!, null!, null!, null!, null!, null!, null!, null!, null!,
            NullLogger<WorkflowReferenceLifecycleService>.Instance, Array.Empty<IWorkflowReferenceLifecycleHandler>());
        var workflow = new WorkflowService(ctx, new HumanResourceContextService(ctx, http, userManager), userManager, http, lifecycle);
        var service = new AttendanceCorrectionOnBehalfService(
            ctx, new LoggerService(NullLogger<LoggerService>.Instance, http), new AttendanceCorrectionService(ctx, workflow, koreksi, null!));

        return await service.CreateOnBehalfAsync(new CreateAttendanceCorrectionOnBehalfRequest
        {
            WorkforceProfileId = _p[pegawai].Wf, AttendanceDailyId = _p[pegawai].Daily, CorrectionType = "AttendanceTime",
            Reason = "Lupa absen", OnBehalfReason = "Pegawai tidak bisa membuka aplikasi",
            Details = new() { new AttendanceCorrectionDetailInputRequest { FieldName = "FirstCheckInAt", RequestedValue = $"{Hari:yyyy-MM-dd}T08:00:00+07:00" } },
        }, _p["Yudha"].User);
    }

    private List<HrdAttendanceCorrectionRequest> Tersimpan(string pegawai)
    {
        using var ctx = _db.CreateContext();
        return ctx.HrdAttendanceCorrectionRequests.AsNoTracking().Where(x => x.AttendanceDailyId == _p[pegawai].Daily && !x.IsDelete).ToList();
    }

    [Fact]
    public async Task Langsung_diajukan_dan_penyetujunya_atasan_pegawai_bukan_atasan_petugas_SDM()
    {
        var r = await AjukanAsync("Rani");
        Assert.True(r.Success, r.Message);

        var koreksi = Assert.Single(Tersimpan("Rani"));
        Assert.NotEqual("Draft", koreksi.RequestStatus);
        Assert.True(koreksi.IsOnBehalf);
        Assert.Equal(_p["Yudha"].User, koreksi.InitiatedByUserId);

        using var ctx = _db.CreateContext();
        var workflow = ctx.Set<TrxWorkflowInstance>().AsNoTracking().Single(x => x.ReferenceId == koreksi.Id);
        Assert.Equal(koreksi.WorkflowInstanceId, workflow.Id);
        Assert.Equal(_p["Rani"].User, workflow.RequestedByUserId);
        var penyetuju = ctx.Set<TrxWorkflowApproverAssignment>().AsNoTracking().Where(x => x.WorkflowInstanceId == workflow.Id).Select(x => x.AssignedApproverUserId).ToList();
        Assert.Equal(_p["Endang"].User, Assert.Single(penyetuju));
    }

    // Pengajuan yang gagal tidak meninggalkan draf yang menolak pengajuan berikutnya pada hari yang sama.
    [Fact]
    public async Task Pegawai_tanpa_atasan_ditolak_tanpa_meninggalkan_draf()
    {
        var pertama = await AjukanAsync("Tono");
        Assert.False(pertama.Success);
        Assert.Empty(Tersimpan("Tono"));

        var kedua = await AjukanAsync("Tono");
        Assert.Equal(pertama.Message, kedua.Message);

        using var ctx = _db.CreateContext();
        Assert.Empty(ctx.Set<TrxWorkflowInstance>().Where(x => !x.IsDelete).ToList());
    }

    [Fact]
    public async Task Pegawai_tanpa_akun_ditolak_422()
    {
        var r = await AjukanAsync("Dina");
        Assert.Equal(422, r.StatusCode);
        Assert.Empty(Tersimpan("Dina"));
    }
}

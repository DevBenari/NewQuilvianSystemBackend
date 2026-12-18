using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Seeders;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.LeaveAndOvertime.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.HumanResource;

// PLAN-REPAIR-048 M7–M9 (HRD-DEC-110, HRD-DEC-113) — setujui, tolak, panggilan kembali, dan penyesuaian cuti memakai satu buku
// saldo: saldo yang dilihat pegawai.
public sealed class LeaveSingleBalanceTests : PengelolaanTenagaKerjaUji
{
    private static readonly DateOnly Mulai = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));
    private readonly Guid _jenis = Guid.NewGuid();
    private readonly Guid _kebijakan = Guid.NewGuid();
    private readonly Guid _periode = Guid.NewGuid();
    private readonly Guid _saldo = Guid.NewGuid();
    private readonly Guid _alasan = Guid.NewGuid();

    public LeaveSingleBalanceTests()
    {
        using var ctx = Db.CreateContext();
        LeaveManagementDefaultsSeeder.SeedAsync(ctx).GetAwaiter().GetResult();
        ctx.Set<MstLeaveType>().Add(new MstLeaveType { Id = _jenis, LeaveTypeCode = "LVT-01", LeaveTypeName = "Cuti Tahunan", LeaveCategory = "Annual", IsBalanceDeducted = true, IsActive = true });
        ctx.Set<MstLeavePolicy>().Add(new MstLeavePolicy
        {
            Id = _kebijakan, LeaveTypeId = _jenis, LeavePolicyCode = "LVP-01", LeavePolicyName = "Kebijakan Cuti Tahunan", IsDefault = true, IsActive = true,
            ReservationTiming = LeaveValueConstants.ReservationTiming.OnSubmit, DeductionTiming = LeaveValueConstants.DeductionTiming.OnApproval,
        });
        ctx.Set<TrxLeaveEntitlementPeriod>().Add(new TrxLeaveEntitlementPeriod
        {
            Id = _periode, LeaveTypeId = _jenis, PeriodCode = "LEP", PeriodName = "Periode", PeriodYear = Mulai.Year, StartDate = new DateOnly(Mulai.Year, 1, 1),
            EndDate = new DateOnly(Mulai.Year, 12, 31), PeriodStatus = LeaveValueConstants.PeriodStatus.Open, IsActive = true,
        });
        ctx.Set<WfpLeaveBalance>().Add(new WfpLeaveBalance
        {
            Id = _saldo, WorkforceProfileId = P["Novi"].Wf, LeaveTypeId = _jenis, LeavePolicyId = _kebijakan, LeaveEntitlementPeriodId = _periode, Year = Mulai.Year,
            PeriodStartDate = new DateOnly(Mulai.Year, 1, 1), PeriodEndDate = new DateOnly(Mulai.Year, 12, 31), EntitlementDays = 12, RemainingDays = 12, AvailableDays = 12,
            BalanceStatus = LeaveValueConstants.BalanceStatus.Active, IsActive = true,
        });
        ctx.Set<MstLeaveAdjustmentReason>().Add(new MstLeaveAdjustmentReason { Id = _alasan, ReasonCode = "LAR-01", ReasonName = "Koreksi Pemulihan Cuti", RequiresApproval = true, IsActive = true });

        var definisi = Guid.NewGuid();
        ctx.Set<MstWorkflowDefinition>().Add(new MstWorkflowDefinition
        {
            Id = definisi, WorkflowCode = "LEAVE_REQUEST", WorkflowName = "Persetujuan Cuti", RequestType = "LeaveRequest", WorkflowCategory = "HumanResource", Version = 1,
            WorkflowStatus = "Active", IsActive = true, IsDefault = true, StopOnRejection = true, AllowRequesterCancel = true, AllowRequesterWithdraw = true,
        });
        ctx.Set<MstWorkflowStep>().Add(new MstWorkflowStep
        {
            WorkflowDefinitionId = definisi, StepCode = "ATASAN", StepName = "Atasan langsung", StepOrder = 1, StepType = WorkflowValueConstants.StepType.Approval,
            ApprovalMode = WorkflowValueConstants.ApprovalMode.Any, RequiredApprovalCount = 1, ApproverSourceType = WorkflowValueConstants.ApproverSource.RequesterManager, IsRequired = true, IsActive = true,
        });
        foreach (var (kode, nama) in new[] { ("LV-01", "Tenaga unit tidak mencukupi"), ("LV-02", "Lainnya (jelaskan di catatan)") })
            ctx.Set<MstRejectionReason>().Add(new MstRejectionReason { RequestType = "LeaveRequest", ReasonCode = kode, ReasonName = nama, RejectAction = WorkflowValueConstants.RejectAction.CloseRequest, IsCommentRequired = true, IsActive = true });
        ctx.SaveChanges();
    }

    private WfpLeaveBalance Saldo() { using var ctx = Db.CreateContext(); return ctx.Set<WfpLeaveBalance>().AsNoTracking().Single(b => b.Id == _saldo); }

    private WfpLeaveRequest Cuti(Guid id) { using var ctx = Db.CreateContext(); return ctx.Set<WfpLeaveRequest>().AsNoTracking().Single(r => r.Id == id); }

    private LeaveApprovalService Layanan(ApplicationDbContext ctx, string pelaku) =>
        new(ctx, new SafeStaffingCoverageGuard(ctx, NullLogger<SafeStaffingCoverageGuard>.Instance), new ApprovalInboxQueryService(ctx), Kotak(ctx, pelaku), NullLogger<LeaveApprovalService>.Instance);

    /// <summary>Novi mengajukan cuti 2 hari lewat mesin alur; saldonya tertahan 2 hari.</summary>
    private async Task<Guid> AjukanAsync()
    {
        var id = Guid.NewGuid();
        using (var ctx = Db.CreateContext())
        {
            ctx.Set<WfpLeaveRequest>().Add(new WfpLeaveRequest
            {
                Id = id, RequestNumber = "LR-" + id.ToString("N")[..6], WorkforceProfileId = P["Novi"].Wf, LeaveTypeId = _jenis, LeavePolicyId = _kebijakan, LeaveBalanceId = _saldo,
                StartDate = Mulai, EndDate = Mulai.AddDays(1), RequestedDays = 2, CalculatedWorkingDays = 2, EstimatedBalanceDeduction = 2, Reason = "Keperluan keluarga",
                LeaveRequestStatus = "Draft", IsActive = true, CreateBy = P["Novi"].User,
            });
            ctx.SaveChanges();
        }

        await using var kerja = Konteks();
        var alur = Alur(kerja, P["Novi"].User);
        var dibuat = await alur.CreateAsync(new CreateWorkflowInstanceRequest { WorkflowDefinitionCode = "LEAVE_REQUEST", ReferenceType = "LEAVE_REQUEST", ReferenceId = id });
        Assert.True(dibuat.Success, dibuat.Message);
        var diajukan = await alur.SubmitAsync(dibuat.Data!.Id, new WorkflowSubmitRequest());
        Assert.True(diajukan.Success, diajukan.Message);
        Assert.Equal((10m, 2m), (Saldo().AvailableDays, Saldo().ReservedDays));
        return id;
    }

    // M7
    [Fact]
    public async Task Setujui_memotong_saldo_pegawai_dan_menutup_tugas()
    {
        var id = await AjukanAsync();
        await using (var ctx = Konteks())
        {
            Assert.Empty((await Layanan(ctx, "Hartini").GetApprovalInboxAsync(P["Hartini"].User)).Data!);
            Assert.Equal(403, (await Layanan(ctx, "Hartini").ApproveAsync(id, P["Hartini"].User, new ApproveLeaveRequestCommand())).StatusCode);
            Assert.Equal(id, Assert.Single((await Layanan(ctx, "Endang").GetApprovalInboxAsync(P["Endang"].User)).Data!).LeaveRequestId);
        }

        await using (var ctx = Konteks())
        {
            var r = await Layanan(ctx, "Endang").ApproveAsync(id, P["Endang"].User, new ApproveLeaveRequestCommand { ApprovalNotes = "Silakan", MitigationNotes = "Diganti Dina" });
            Assert.True(r.Success, r.Message);
            Assert.Equal(10m, r.Data!.BalanceRemaining);
        }

        Assert.Equal("Approved", Cuti(id).LeaveRequestStatus);
        Assert.Equal((10m, 0m, 2m), (Saldo().AvailableDays, Saldo().ReservedDays, Saldo().UsedDays));
        await using var sesudah = Konteks();
        Assert.Empty((await new ApprovalInboxQueryService(sesudah).GetInboxAsync(P["Endang"].User, null, null, null, null, 1, 25)).Items!);
        Assert.Empty(sesudah.Set<TrxLeaveBalanceLedger>().AsNoTracking().ToList());
        Assert.Equal(409, (await Layanan(sesudah, "Endang").RejectAsync(id, P["Endang"].User, new RejectLeaveRequestCommand { RejectionReason = "Terlambat" })).StatusCode);
    }

    // M7
    [Fact]
    public async Task Tolak_melepas_saldo_yang_tertahan()
    {
        var id = await AjukanAsync();
        await using (var ctx = Konteks())
        {
            var r = await Layanan(ctx, "Endang").RejectAsync(id, P["Endang"].User, new RejectLeaveRequestCommand { RejectionReason = "Bangsal penuh pada tanggal itu" });
            Assert.True(r.Success, r.Message);
        }

        Assert.Equal("Rejected", Cuti(id).LeaveRequestStatus);
        Assert.Equal("Bangsal penuh pada tanggal itu", Cuti(id).ApprovalNotes);
        Assert.Equal((12m, 0m), (Saldo().AvailableDays, Saldo().ReservedDays));
    }

    // M8
    [Fact]
    public async Task Panggilan_kembali_menambah_saldo_pegawai_satu_kali()
    {
        var id = await AjukanAsync();
        await using (var ctx = Konteks()) Assert.True((await Layanan(ctx, "Endang").ApproveAsync(id, P["Endang"].User, new ApproveLeaveRequestCommand { MitigationNotes = "Diganti Dina" })).Success);

        Guid tiket;
        await using (var ctx = Konteks())
        {
            var usul = await new LeaveRecallWorkflowService(ctx, new LeaveExecutionBalanceService(ctx), NullLogger<LeaveRecallWorkflowService>.Instance)
                .InitiateRecallAsync(new InitiateLeaveRecallCommand { LeaveRequestId = id, EffectiveRecallDate = Mulai.AddDays(1), EmergencyCategory = "ClinicalSurge", RecallReason = "Bangsal penuh" }, P["Endang"].User);
            Assert.True(usul.Success, usul.Message);
            tiket = usul.Data!.Id;
        }

        await using (var ctx = Konteks())
        {
            var setuju = await new LeaveRecallWorkflowService(ctx, new LeaveExecutionBalanceService(ctx), NullLogger<LeaveRecallWorkflowService>.Instance)
                .ApproveRecallAsync(tiket, P["Hartini"].User, true, new ApproveLeaveRecallCommand());
            Assert.True(setuju.Success, setuju.Message);
            Assert.Equal(11m, setuju.Data!.BalanceRemaining);
        }

        Assert.Equal((11m, 1m), (Saldo().AvailableDays, Saldo().UsedDays));
        Assert.Equal("Recalled", Cuti(id).LeaveRequestStatus);
        await using var lagi = Konteks();
        Assert.Equal(409, (await new LeaveRecallWorkflowService(lagi, new LeaveExecutionBalanceService(lagi), NullLogger<LeaveRecallWorkflowService>.Instance)
            .ApproveRecallAsync(tiket, P["Hartini"].User, true, new ApproveLeaveRecallCommand())).StatusCode);
    }

    // M9 — penyesuaian lewat persetujuan atasan pembuat; saldo berubah otomatis sesudah disetujui.
    [Fact]
    public async Task Penyesuaian_saldo_berlaku_sesudah_disetujui()
    {
        Guid draf;
        await using (var ctx = Konteks())
        {
            var alur = Alur(ctx, P["Yudha"].User);
            var layanan = new LeaveAdjustmentService(ctx, alur, Siklus(ctx), new LeaveAdjustmentPostingService(ctx));
            var dibuat = await layanan.CreateAsync(new CreateLeaveAdjustmentRequest
            {
                LeaveBalanceId = _saldo, LeaveAdjustmentReasonId = _alasan, AdjustmentType = "ManualAdjustment", Direction = "Credit", RequestedDays = 3, EffectiveDate = Mulai, Reason = "Koreksi dua panggilan kembali",
            }, P["Yudha"].User);
            Assert.True(dibuat.Success, dibuat.Message);
            draf = dibuat.Data!.Adjustment.Id;
            var diajukan = await layanan.SubmitAsync(draf, new SubmitLeaveAdjustmentRequest(), P["Yudha"].User);
            Assert.True(diajukan.Success, diajukan.Message);
        }

        Assert.Equal(12m, Saldo().AvailableDays);
        await using (var ctx = Konteks())
        {
            var tugas = Assert.Single((await new ApprovalInboxQueryService(ctx).GetInboxAsync(P["Hartini"].User, null, null, null, null, 1, 25)).Items!);
            var r = await Kotak(ctx, "Hartini").ApproveAsync(tugas.StepInstanceId, new ApproveActionRequestDto(), P["Hartini"].User);
            Assert.True(r.Success, r.Message);
        }

        Assert.Equal((15m, 3m), (Saldo().AvailableDays, Saldo().AdjustmentDays));
        using var baca = Db.CreateContext();
        Assert.Equal("Posted", baca.Set<TrxLeaveAdjustment>().AsNoTracking().Single(a => a.Id == draf).AdjustmentStatus);
    }

    [Fact]
    public async Task Data_bawaan_cuti_tidak_menimpa_isian_admin()
    {
        using (var ctx = Db.CreateContext()) { ctx.Set<MstWorkflowDefinition>().Single(x => x.WorkflowCode == "LEAVE_ADJUSTMENT").IsActive = false; ctx.SaveChanges(); }
        await using var lagi = Db.CreateContext();
        Assert.Equal(0, await LeaveManagementDefaultsSeeder.SeedAsync(lagi));
        Assert.False(lagi.Set<MstWorkflowDefinition>().AsNoTracking().Single(x => x.WorkflowCode == "LEAVE_ADJUSTMENT").IsActive);
        Assert.Equal("Compensatory", lagi.Set<MstLeaveType>().AsNoTracking().Single(x => x.LeaveTypeCode == "CTO").LeaveCategory);
    }
}

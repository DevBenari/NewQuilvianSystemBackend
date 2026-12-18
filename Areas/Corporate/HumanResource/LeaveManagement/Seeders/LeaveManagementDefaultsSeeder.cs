using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.LeaveAndOvertime.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OvertimeManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Seeders
{
    /// <summary>
    /// Data awal yang dibutuhkan Pengelolaan Cuti dan Lembur (PLAN-REPAIR-048): alur persetujuan Penyesuaian Saldo Cuti beserta
    /// alasan penolakannya, serta jenis cuti dan kebijakan Cuti Pengganti Lembur.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Tanpa alur <c>LEAVE_ADJUSTMENT</c>, draf penyesuaian saldo tidak dapat diajukan. Tanpa jenis cuti kategori
    /// <c>Compensatory</c>, tiket libur pengganti lembur (<c>HRD-DEC-118</c>) tidak dapat diterbitkan.
    /// </para>
    /// <para>
    /// <b>Idempoten.</b> Setiap baris dicari menurut kodenya, termasuk yang sudah dihapus. Baris yang sudah ada tidak pernah
    /// ditimpa, sehingga perubahan admin di Master Workflow dan Data Master Cuti bertahan saat aplikasi start ulang.
    /// </para>
    /// </remarks>
    public static class LeaveManagementDefaultsSeeder
    {
        public const string AdjustmentWorkflowCode = LeaveValueConstants.WorkflowReferenceType.LeaveAdjustment;
        public const string CompensatoryLeaveTypeCode = "CTO";
        private const string AdjustmentStepCode = "HRD_LVADJ_01";

        private static readonly Guid WorkflowDefinitionId = Guid.Parse("5b1d7e30-0048-4c2a-9f10-7a3e2d4c1001");
        private static readonly Guid CompensatoryLeaveTypeId = Guid.Parse("5b1d7e30-0048-4c2a-9f10-7a3e2d4c1002");

        public static async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
        {
            using var scope = serviceProvider.CreateScope();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(LeaveManagementDefaultsSeeder));
            var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            if (!(configuration.GetValue<bool?>("SeedDefaultData:Enabled") ?? true))
            {
                logger.LogInformation("Seeder bawaan Cuti dan Lembur dilewati karena SeedDefaultData dimatikan.");
                return;
            }

            var added = await SeedAsync(scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(), cancellationToken);
            logger.LogInformation("Seeder bawaan Cuti dan Lembur: {Count} baris ditambahkan.", added);
        }

        public static async Task<int> SeedAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var added = 0;

            var definition = await dbContext.Set<MstWorkflowDefinition>()
                .Where(x => x.WorkflowCode == AdjustmentWorkflowCode && x.Version == 1)
                .Select(x => new { x.Id, x.IsDelete })
                .FirstOrDefaultAsync(cancellationToken);
            if (definition is not { IsDelete: true })
            {
                var definitionId = definition?.Id ?? WorkflowDefinitionId;
                if (definition == null)
                {
                    dbContext.Set<MstWorkflowDefinition>().Add(new MstWorkflowDefinition
                    {
                        Id = WorkflowDefinitionId,
                        WorkflowCode = AdjustmentWorkflowCode,
                        WorkflowName = "Persetujuan Penyesuaian Saldo Cuti",
                        RequestType = AdjustmentWorkflowCode,
                        WorkflowCategory = "HumanResource",
                        Version = 1,
                        WorkflowStatus = "Active",
                        IsActive = true,
                        AllowRequesterCancel = true,
                        AllowRequesterWithdraw = true,
                        AllowParallelApproval = false,
                        AllowStepSkip = false,
                        StopOnRejection = true,
                        IsDefault = true,
                        Description = "Saldo awal, koreksi, dan penyesuaian saldo cuti. Saldo berubah otomatis sesudah disetujui.",
                        CreateDateTime = now
                    });
                    added++;
                }

                if (!await dbContext.Set<MstWorkflowStep>().AnyAsync(x => x.WorkflowDefinitionId == definitionId && x.StepCode == AdjustmentStepCode, cancellationToken))
                {
                    dbContext.Set<MstWorkflowStep>().Add(new MstWorkflowStep
                    {
                        WorkflowDefinitionId = definitionId,
                        StepCode = AdjustmentStepCode,
                        StepName = "Atasan langsung pembuat",
                        StepOrder = 1,
                        StepType = WorkflowValueConstants.StepType.Approval,
                        ApprovalMode = WorkflowValueConstants.ApprovalMode.Any,
                        RequiredApprovalCount = 1,
                        ApproverSourceType = WorkflowValueConstants.ApproverSource.RequesterManager,
                        IsRequired = true,
                        IsParallel = false,
                        AllowDelegation = true,
                        AllowSelfApproval = false,
                        EscalationAfterHours = 48,
                        Instructions = "Periksa nomor SK atau memo dan jumlah harinya. Saldo pegawai berubah begitu disetujui.",
                        IsActive = true,
                        CreateDateTime = now
                    });
                    added++;
                }

                var reasons = new (string Code, string Name)[]
                {
                    ("LVADJ_TOLAK_01", "Dasar SK atau memo belum sesuai"),
                    ("LVADJ_TOLAK_02", "Jumlah hari tidak sesuai perhitungan"),
                    ("LVADJ_TOLAK_03", "Lainnya (jelaskan di catatan)")
                };
                var reasonCodes = await dbContext.Set<MstRejectionReason>()
                    .Where(x => x.RequestType == AdjustmentWorkflowCode)
                    .Select(x => x.ReasonCode)
                    .ToListAsync(cancellationToken);
                for (var i = 0; i < reasons.Length; i++)
                {
                    if (reasonCodes.Contains(reasons[i].Code, StringComparer.OrdinalIgnoreCase)) continue;
                    dbContext.Set<MstRejectionReason>().Add(new MstRejectionReason
                    {
                        RequestType = AdjustmentWorkflowCode,
                        ReasonCode = reasons[i].Code,
                        ReasonName = reasons[i].Name,
                        RejectAction = WorkflowValueConstants.RejectAction.CloseRequest,
                        IsCommentRequired = true,
                        AllowResubmit = false,
                        SortOrder = i + 1,
                        IsActive = true,
                        CreateDateTime = now
                    });
                    added++;
                }
            }

            // Jenis cuti kategori Compensatory yang dibuat admin dengan kode lain tetap dihormati.
            var compensatoryCategory = OvertimeValueConstants.CompensatoryLedger.LeaveCategory;
            if (!await dbContext.Set<MstLeaveType>().AnyAsync(x => x.LeaveTypeCode == CompensatoryLeaveTypeCode || x.LeaveCategory == compensatoryCategory, cancellationToken))
            {
                dbContext.Set<MstLeaveType>().Add(new MstLeaveType
                {
                    Id = CompensatoryLeaveTypeId,
                    LeaveTypeCode = CompensatoryLeaveTypeCode,
                    LeaveTypeName = "Cuti Pengganti Lembur",
                    LeaveCategory = compensatoryCategory,
                    IsPaidLeave = true,
                    IsBalanceDeducted = true,
                    AllowHalfDay = true,
                    Description = "Libur pengganti lembur: 8 jam lembur terverifikasi = 1 hari (HRD-DEC-118).",
                    IsActive = true,
                    CreateDateTime = now
                });
                dbContext.Set<MstLeavePolicy>().Add(new MstLeavePolicy
                {
                    LeaveTypeId = CompensatoryLeaveTypeId,
                    LeavePolicyCode = "CTO-KEBIJAKAN-01",
                    LeavePolicyName = "Kebijakan Cuti Pengganti Lembur",
                    AllowDuringProbation = true,
                    IsFallback = true,
                    IsDefault = true,
                    ReservationTiming = LeaveValueConstants.ReservationTiming.OnSubmit,
                    DeductionTiming = LeaveValueConstants.DeductionTiming.OnApproval,
                    Description = "Dapat dipakai sejak tiket libur pengganti terbit, termasuk oleh pegawai masa percobaan.",
                    IsActive = true,
                    CreateDateTime = now
                });
                added += 2;
            }

            if (added > 0)
            {
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            return added;
        }
    }
}

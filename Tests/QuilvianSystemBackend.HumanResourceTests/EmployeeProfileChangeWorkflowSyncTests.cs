using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLAN-REPAIR-038 M1: sinkronisasi ulang workflow Perubahan Data yang sudah selesai tidak boleh memundurkan status
/// "Applied" (data sudah diterapkan ke master pegawai) menjadi "Approved".
/// </summary>
public sealed class EmployeeProfileChangeWorkflowSyncTests : IDisposable
{
    private static readonly DateTime Selesai = new(2026, 12, 14, 6, 43, 17, DateTimeKind.Utc);
    private readonly TestDatabase _db = TestDatabase.Create();

    public void Dispose() => _db.Dispose();

    [Theory]
    [InlineData("Applied", true, "Applied")]   // sinkronisasi ulang sesudah diterapkan otomatis
    [InlineData("Approved", true, "Applied")]  // berkas yang terlanjur mundur pulih
    [InlineData("Approved", false, "Approved")] // disetujui tetapi belum diterapkan: tetap Approved
    public async Task Sinkronisasi_workflow_selesai_menjaga_status_diterapkan(string statusAwal, bool sudahDiterapkan, string statusHarapan)
    {
        var requestId = Guid.NewGuid();
        var workflowId = Guid.NewGuid();
        using (var seed = _db.CreateContext())
        {
            seed.Set<TrxEmployeeProfileChangeRequest>().Add(new TrxEmployeeProfileChangeRequest
            {
                Id = requestId,
                WorkforceProfileId = Guid.NewGuid(),
                RequestNumber = "EPC-UJI-0001",
                RequestCategory = "Contact",
                RequestStatus = statusAwal,
                ApprovedAt = Selesai,
                AppliedAt = sudahDiterapkan ? Selesai.AddSeconds(1) : null,
            });
            seed.Set<TrxEmployeeProfileChangeDetail>().Add(new TrxEmployeeProfileChangeDetail
            {
                Id = Guid.NewGuid(),
                ProfileChangeRequestId = requestId,
                TargetEntityName = "MstEmployee",
                FieldName = "PhoneNumber",
                NewValue = "081299000111",
                RequiresVerification = true,
                DetailStatus = sudahDiterapkan ? "Applied" : "Verified",
            });
            seed.Set<TrxWorkflowInstance>().Add(new TrxWorkflowInstance
            {
                Id = workflowId,
                WorkflowDefinitionId = Guid.NewGuid(),
                RequestedByUserId = Guid.NewGuid(),
                ReferenceType = WorkflowReferenceLifecycleService.EmployeeProfileChangeReferenceType,
                ReferenceId = requestId,
                RequestNumber = "WF-UJI-0001",
                WorkflowStatus = "Completed",
                CompletedAt = Selesai,
            });
            seed.SaveChanges();
        }

        using (var ctx = _db.CreateContext())
        {
            var service = new WorkflowReferenceLifecycleService(
                ctx, null!, null!, null!, null!, null!, null!, null!, null!, null!, null!, null!,
                NullLogger<WorkflowReferenceLifecycleService>.Instance, Array.Empty<IWorkflowReferenceLifecycleHandler>());
            await service.SynchronizeAsync(workflowId, Guid.NewGuid(), allowAutoApply: false);
        }

        using var check = _db.CreateContext();
        Assert.Equal(statusHarapan, check.Set<TrxEmployeeProfileChangeRequest>().Single().RequestStatus);
        Assert.Equal(sudahDiterapkan ? "Applied" : "Verified", check.Set<TrxEmployeeProfileChangeDetail>().Single().DetailStatus);
    }
}

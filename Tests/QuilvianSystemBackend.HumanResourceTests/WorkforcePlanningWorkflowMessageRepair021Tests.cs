using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services;
using Xunit;

namespace QuilvianSystemBackend.HumanResourceTests;

/// <summary>
/// PLAN-REPAIR-021 M2 (3 Des 2026): alur persetujuan Perencanaan SDM yang belum punya langkah aktif
/// (mis. T13 Pembatalan Kursi Formasi) tidak boleh menampilkan teks teknis "Workflow definition belum
/// memiliki step aktif." ke pengguna rumah sakit.
/// </summary>
public class WorkforcePlanningWorkflowMessageRepair021Tests
{
    [Fact]
    public void Langkah_alur_kosong_diterjemahkan_ke_kalimat_yang_bisa_ditindaklanjuti()
    {
        var raw = WorkflowServiceResult<WorkflowInstanceDetailResponse>.Fail(400, "Workflow definition belum memiliki step aktif.");

        var translated = HrdWorkforcePlanningWorkflowIntegrationService.TranslateWorkflowStartFailure(raw);

        Assert.False(translated.Success);
        Assert.Equal(400, translated.StatusCode);
        Assert.Equal(HrdWorkforcePlanningWorkflowIntegrationService.MissingApprovalStepMessage, translated.Message);
        Assert.DoesNotContain("Workflow definition", translated.Message);
        Assert.DoesNotContain("step", translated.Message);
        Assert.Contains("Langkah Workflow", translated.Message);
    }

    [Fact]
    public void Akun_tanpa_data_pegawai_diberi_pesan_bahasa_pengguna()
    {
        var raw = WorkflowServiceResult<WorkflowInstanceDetailResponse>.Fail(400, "Akun login belum terhubung dengan workforce profile.");

        var translated = HrdWorkforcePlanningWorkflowIntegrationService.TranslateWorkflowStartFailure(raw);

        Assert.Equal(400, translated.StatusCode);
        Assert.Equal(HrdWorkforcePlanningWorkflowIntegrationService.RequesterWithoutEmployeeMessage, translated.Message);
        Assert.DoesNotContain("workforce profile", translated.Message);
        Assert.Contains("data pegawai", translated.Message);
    }

    [Fact]
    public void Galat_lain_dan_hasil_sukses_tidak_diubah()
    {
        var other = WorkflowServiceResult<WorkflowInstanceDetailResponse>.Fail(409, "Dokumen ini sudah memiliki alur persetujuan aktif.");
        Assert.Same(other, HrdWorkforcePlanningWorkflowIntegrationService.TranslateWorkflowStartFailure(other));

        var ok = WorkflowServiceResult<WorkflowInstanceDetailResponse>.Ok(new WorkflowInstanceDetailResponse(), "ok");
        Assert.Same(ok, HrdWorkforcePlanningWorkflowIntegrationService.TranslateWorkflowStartFailure(ok));
    }
}

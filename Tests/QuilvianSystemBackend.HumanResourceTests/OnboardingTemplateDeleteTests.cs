using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>PLAN-REPAIR-037 butir 06 (K-037-02): template onboarding hanya boleh dihapus bila belum dipakai kasus.</summary>
public sealed class OnboardingTemplateDeleteTests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _template = Guid.NewGuid();
    private readonly Guid _tugas = Guid.NewGuid();

    public OnboardingTemplateDeleteTests()
    {
        using var ctx = _db.CreateContext();
        ctx.MstOnboardingTemplates.Add(new MstOnboardingTemplate { Id = _template, TemplateCode = "TPL-UJI", TemplateName = "Template uji", IsActive = true });
        ctx.Set<MstOnboardingTemplateTask>().Add(new MstOnboardingTemplateTask { Id = _tugas, OnboardingTemplateId = _template, TaskCode = "T1", TaskName = "Orientasi unit" });
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task Template_belum_dipakai_terhapus_lunak_beserta_butirnya()
    {
        using (var ctx = _db.CreateContext())
            Assert.True((await new HrdOnboardingTemplateService(ctx).DeleteAsync(_template, Guid.NewGuid())).Success);

        using var check = _db.CreateContext();
        Assert.True(check.MstOnboardingTemplates.Single(t => t.Id == _template).IsDelete);
        Assert.True(check.Set<MstOnboardingTemplateTask>().Single(t => t.Id == _tugas).IsDelete);
    }

    [Fact]
    public async Task Template_yang_sudah_dipakai_kasus_ditolak()
    {
        using (var seed = _db.CreateContext())
        {
            seed.HrdOnboardingCaseItems.Add(new HrdOnboardingCaseItem { Id = Guid.NewGuid(), OnboardingCaseId = Guid.NewGuid(), SourceTemplateTaskId = _tugas, ItemName = "Orientasi unit" });
            seed.SaveChanges();
        }

        using (var ctx = _db.CreateContext())
        {
            var hasil = await new HrdOnboardingTemplateService(ctx).DeleteAsync(_template, Guid.NewGuid());
            Assert.Equal(422, hasil.StatusCode);
            Assert.Contains("sudah digunakan", hasil.Message);
        }

        using var check = _db.CreateContext();
        Assert.False(check.MstOnboardingTemplates.Single(t => t.Id == _template).IsDelete);
    }
}

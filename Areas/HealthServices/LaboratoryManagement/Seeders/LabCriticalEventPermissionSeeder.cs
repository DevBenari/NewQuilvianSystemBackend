using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Seeders;

/// <summary>
/// Pemberian bawaan hak <c>S5</c> nilai kritis (<c>BE-LAB-113</c>, <c>LAB-PERM-v1</c> revision 22
/// bagian 24.3): setiap peran (departemen + jabatan) yang memegang kebijakan aktif aksi sumber
/// memperoleh aksi sasaran.
/// </summary>
/// <remarks>
/// <para>
/// <b>Pemetaan.</b>
/// <list type="table">
/// <item><term><c>LabCriticalEvent : Read</c></term><description><c>LabWorklist : Read</c></description></item>
/// <item><term><c>LabCriticalEvent : Report</c></term><description><c>LabExaminationResult : Update</c> ∪ <c>: Validate</c> (<c>LAB-DEC-332</c>)</description></item>
/// <item><term><c>LabCriticalSla : Read</c> / <c>Update</c></term><description><c>LabDisciplineSetting : Read</c> / <c>Update</c></description></item>
/// <item><term><c>LabPathologyCriticalCondition : Read</c> / <c>Create</c> / <c>Update</c> / <c>Delete</c></term><description><c>LabPathologyParameter : Read</c> / <c>Create</c> / <c>Update</c> / <c>Update</c></description></item>
/// </list>
/// <c>LabCriticalBound : Approve</c> <b>tidak pernah</b> diberikan dari sini — persetujuan nilai
/// keselamatan tetap ditunjuk pihak klinis.
/// </para>
/// <para>
/// <b>Sekali jalan per aksi.</b> Satu aksi sasaran disalin hanya bila ia belum pernah punya baris
/// kebijakan sama sekali (termasuk yang sudah dicabut); sesudah itu admin yang memegang kendali.
/// Aksi sasaran baru terdaftar oleh <c>AccessMenuSeeder</c> ketika endpointnya ada
/// (<c>BE-LAB-114</c>..<c>120</c>); sebelum itu seeder ini tidak melakukan apa pun. Wajib dijalankan
/// sesudah <c>AccessMenuSeeder</c>. Pola <see cref="LabPatientResultPermissionSeeder"/>.
/// </para>
/// </remarks>
public static class LabCriticalEventPermissionSeeder
{
    public const string ModuleCode = "HEALTH_SERVICE_LABORATORY_MANAGEMENT";

    /// <summary>Satu aksi sasaran beserta aksi sumber yang pemegangnya disalin.</summary>
    public sealed record Grant(string TargetResource, string TargetAction, (string Resource, string Action)[] Sources);

    public static readonly Grant[] Grants =
    {
        new("LabCriticalEvent", "Read", new[] { ("LabWorklist", "Read") }),
        new("LabCriticalEvent", "Report", new[] { ("LabExaminationResult", "Update"), ("LabExaminationResult", "Validate") }),
        new("LabCriticalSla", "Read", new[] { ("LabDisciplineSetting", "Read") }),
        new("LabCriticalSla", "Update", new[] { ("LabDisciplineSetting", "Update") }),
        new("LabPathologyCriticalCondition", "Read", new[] { ("LabPathologyParameter", "Read") }),
        new("LabPathologyCriticalCondition", "Create", new[] { ("LabPathologyParameter", "Create") }),
        new("LabPathologyCriticalCondition", "Update", new[] { ("LabPathologyParameter", "Update") }),
        new("LabPathologyCriticalCondition", "Delete", new[] { ("LabPathologyParameter", "Update") }),
    };

    public static async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger(nameof(LabCriticalEventPermissionSeeder));

        var copied = await SeedAsync(db, cancellationToken);
        foreach (var (target, count) in copied)
            logger.LogInformation(
                "Salinan hak nilai kritis → {Target}: {Count} kebijakan peran ditambahkan.", target, count);
    }

    /// <returns>Aksi sasaran (<c>Resource : Action</c>) beserta jumlah kebijakan yang ditambahkan; kosong bila tidak ada.</returns>
    public static async Task<IReadOnlyDictionary<string, int>> SeedAsync(
        ApplicationDbContext db,
        CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<string, int>();
        var now = DateTime.UtcNow;

        foreach (var grant in Grants)
        {
            var targetControllerId = await FindControllerIdAsync(db, grant.TargetResource, cancellationToken);
            if (targetControllerId is null) continue;

            var targetActionId = await FindActionIdAsync(db, grant.TargetResource, grant.TargetAction, requireActive: true, cancellationToken);
            if (targetActionId is null) continue;

            // Sekali jalan: begitu aksi ini pernah punya kebijakan — aktif maupun dicabut — keputusan
            // berikutnya milik admin.
            var hasPolicy = await db.SysAccessPolicies.AsNoTracking()
                .AnyAsync(x => x.ActionAccessId == targetActionId.Value, cancellationToken);
            if (hasPolicy) continue;

            var sourceActionIds = new List<Guid>();
            foreach (var (resource, action) in grant.Sources)
            {
                var id = await FindActionIdAsync(db, resource, action, requireActive: false, cancellationToken);
                if (id is not null) sourceActionIds.Add(id.Value);
            }
            if (sourceActionIds.Count == 0) continue;

            // Gabungan pemegang seluruh aksi sumber, satu baris per peran.
            var holders = await db.SysAccessPolicies.AsNoTracking()
                .Where(x => sourceActionIds.Contains(x.ActionAccessId) && x.IsAllowed && x.IsActive && !x.IsDelete)
                .Select(x => new { x.DepartmentId, x.PositionId })
                .Distinct()
                .ToListAsync(cancellationToken);
            if (holders.Count == 0) continue;

            foreach (var holder in holders)
            {
                db.SysAccessPolicies.Add(new SysAccessPolicy
                {
                    Id = Guid.NewGuid(),
                    DepartmentId = holder.DepartmentId,
                    PositionId = holder.PositionId,
                    ControllerAccessId = targetControllerId.Value,
                    ActionAccessId = targetActionId.Value,
                    IsAllowed = true,
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = Guid.Empty
                });
            }

            result[$"{grant.TargetResource} : {grant.TargetAction}"] = holders.Count;
        }

        if (result.Count > 0)
            await db.SaveChangesAsync(cancellationToken);

        return result;
    }

    private static async Task<Guid?> FindControllerIdAsync(
        ApplicationDbContext db,
        string controllerName,
        CancellationToken cancellationToken) =>
        await db.SysControllerAccesses.AsNoTracking()
            .Where(x => x.ControllerName == controllerName &&
                db.SysApplicationModules.Any(m => m.Id == x.ModuleId && m.ModuleCode == ModuleCode))
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(cancellationToken);

    private static async Task<Guid?> FindActionIdAsync(
        ApplicationDbContext db,
        string controllerName,
        string actionName,
        bool requireActive,
        CancellationToken cancellationToken)
    {
        var controllerId = await FindControllerIdAsync(db, controllerName, cancellationToken);
        if (controllerId is null) return null;

        return await db.SysActionAccesses.AsNoTracking()
            .Where(x => x.ControllerAccessId == controllerId.Value && x.ActionName == actionName &&
                (!requireActive || (x.IsActive && !x.IsDelete)))
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }
}

using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Seeders;

/// <summary>
/// Pemberian bawaan hak <c>S6-1</c> koreksi hasil sesudah rilis (<c>BE-LAB-122</c>,
/// <c>LAB-PERM-v1</c> revision 23 bagian 25.4): setiap peran (departemen + jabatan) yang memegang
/// kebijakan aktif aksi sumber memperoleh aksi sasaran.
/// </summary>
/// <remarks>
/// <para>
/// <b>Pemetaan.</b>
/// <list type="table">
/// <item><term><c>LabResultCorrection : Read</c></term><description><c>LabExaminationResult : Validate</c> ∪ <c>: Release</c></description></item>
/// <item><term><c>LabResultCorrection : Submit</c></term><description><c>LabExaminationResult : Validate</c></description></item>
/// <item><term><c>LabResultCorrection : Approve</c></term><description><c>LabExaminationResult : Release</c></description></item>
/// <item><term><c>LabResultCorrectionSetting : Read</c> / <c>Update</c></term><description><c>LabPatientDeliverySetting : Read</c> / <c>Update</c></description></item>
/// </list>
/// <c>Approve</c> <b>tidak pernah</b> disalin dari pemegang <c>Validate</c> saja — memutus koreksi
/// tetap wewenang perilis. Lapis orang (kode <c>LAB-VAL-*</c>/<c>LAB-REL-*</c>) tetap ditegakkan
/// service di atas lapis jabatan ini.
/// </para>
/// <para>
/// <b>Sekali jalan per aksi.</b> Satu aksi sasaran disalin hanya bila ia belum pernah punya baris
/// kebijakan sama sekali (termasuk yang sudah dicabut); sesudah itu admin yang memegang kendali.
/// Aksi sasaran baru terdaftar oleh <c>AccessMenuSeeder</c> ketika endpointnya ada
/// (<c>BE-LAB-124</c>, <c>126</c>, <c>127</c>); sebelum itu seeder ini tidak melakukan apa pun. Wajib
/// dijalankan sesudah <c>AccessMenuSeeder</c>. Pola <see cref="LabCriticalEventPermissionSeeder"/>.
/// </para>
/// </remarks>
public static class LabResultCorrectionPermissionSeeder
{
    public const string ModuleCode = LabCriticalEventPermissionSeeder.ModuleCode;

    public static readonly LabCriticalEventPermissionSeeder.Grant[] Grants =
    {
        new("LabResultCorrection", "Read", new[] { ("LabExaminationResult", "Validate"), ("LabExaminationResult", "Release") }),
        new("LabResultCorrection", "Submit", new[] { ("LabExaminationResult", "Validate") }),
        new("LabResultCorrection", "Approve", new[] { ("LabExaminationResult", "Release") }),
        new("LabResultCorrectionSetting", "Read", new[] { ("LabPatientDeliverySetting", "Read") }),
        new("LabResultCorrectionSetting", "Update", new[] { ("LabPatientDeliverySetting", "Update") }),
    };

    public static async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger(nameof(LabResultCorrectionPermissionSeeder));

        var copied = await SeedAsync(db, cancellationToken);
        foreach (var (target, count) in copied)
            logger.LogInformation(
                "Salinan hak koreksi hasil → {Target}: {Count} kebijakan peran ditambahkan.", target, count);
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

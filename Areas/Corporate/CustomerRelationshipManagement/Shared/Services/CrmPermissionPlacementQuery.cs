using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>Satu penempatan pengguna yang memegang izin: pasangan pengguna × departemen.</summary>
public sealed record CrmPermissionPlacement(Guid UserId, Guid DepartmentId);

/// <summary>
/// Kueri bersama "penempatan mana yang memegang <c>Resource : Action</c>" untuk
/// <see cref="CrmRecipientResolver"/> dan <see cref="CrmDepartmentScopeService"/>.
///
/// <para>
/// <b>Penyaringnya wajib sama dengan <c>AccessPermissionService.HasAccessAsync</c></b>: aksi dan
/// controller aktif, tidak dihapus, bukan khusus sistem; penempatan aktif, tidak dihapus, tidak
/// dibatalkan, dan berlaku pada <c>now</c>; kebijakan diizinkan, aktif, tidak dihapus.
/// <c>IsPrimary</c> sengaja tidak diperiksa, sehingga penempatan sekunder ikut dihitung
/// (<c>FR-CRM-243</c>, <c>AT-94</c>). Bila pemeriksaan izin berubah, kueri ini ikut berubah.
/// </para>
/// </summary>
internal static class CrmPermissionPlacementQuery
{
    public static async Task<List<CrmPermissionPlacement>> LoadAsync(
        ApplicationDbContext dbContext,
        string resource,
        string action,
        DateTime nowUtc,
        Guid? userId,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resource);
        ArgumentException.ThrowIfNullOrWhiteSpace(action);

        var actionAccess = await dbContext.SysActionAccesses
            .AsNoTracking()
            .Where(x =>
                x.ActionName == action &&
                x.IsActive &&
                !x.IsDelete &&
                !x.IsSystemOnly &&
                x.ControllerAccess != null &&
                x.ControllerAccess.ControllerName == resource &&
                x.ControllerAccess.IsActive &&
                !x.ControllerAccess.IsDelete &&
                !x.ControllerAccess.IsSystemOnly)
            .Select(x => new { ActionAccessId = x.Id, x.ControllerAccessId })
            .FirstOrDefaultAsync(cancellationToken);

        // Izin yang belum terdaftar: tidak ada pemegang. Aman-tertutup (NFR-019).
        if (actionAccess is null)
        {
            return [];
        }

        var now = CrmTime.ToUtc(nowUtc);

        var query =
            from organization in dbContext.ApplicationUserOrganizations.AsNoTracking()
            join policy in dbContext.SysAccessPolicies.AsNoTracking()
                on new { organization.DepartmentId, organization.PositionId }
                equals new { policy.DepartmentId, policy.PositionId }
            join user in dbContext.Users.AsNoTracking() on organization.UserId equals user.Id
            where organization.IsActive
                  && !organization.IsDelete
                  && !organization.IsCancel
                  && (!organization.EffectiveStartDate.HasValue || organization.EffectiveStartDate.Value <= now)
                  && (!organization.EffectiveEndDate.HasValue || organization.EffectiveEndDate.Value >= now)
                  && policy.ControllerAccessId == actionAccess.ControllerAccessId
                  && policy.ActionAccessId == actionAccess.ActionAccessId
                  && policy.IsAllowed
                  && policy.IsActive
                  && !policy.IsDelete
                  && user.IsActive
            select new { organization.UserId, organization.DepartmentId };

        if (userId is Guid id)
        {
            query = query.Where(x => x.UserId == id);
        }

        var rows = await query.Distinct().ToListAsync(cancellationToken);
        return rows.Select(x => new CrmPermissionPlacement(x.UserId, x.DepartmentId)).ToList();
    }
}

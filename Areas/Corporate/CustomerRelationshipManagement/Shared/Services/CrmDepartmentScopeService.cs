using System.Security.Claims;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>
/// Cakupan departemen satu pengguna untuk satu izin.
/// </summary>
/// <param name="IsUnrestricted">Superadmin: seluruh departemen.</param>
/// <param name="DepartmentIds">Departemen yang pasangan departemen-jabatannya memegang izin.</param>
public sealed record CrmDepartmentScope(bool IsUnrestricted, IReadOnlyList<Guid> DepartmentIds)
{
    public static CrmDepartmentScope None { get; } = new(false, []);

    public bool Includes(Guid departmentId) => IsUnrestricted || DepartmentIds.Contains(departmentId);

    /// <summary>Tanpa departemen sama sekali: daftar kosong, detail 404 (aman-tertutup).</summary>
    public bool IsEmpty => !IsUnrestricted && DepartmentIds.Count == 0;
}

/// <summary>
/// Departemen tempat pengguna memegang suatu izin (<c>DSN-CRM-07</c>, <c>DSN-CRM-13</c>, 25.3):
/// kotak masuk unit pengaduan dan tablet survei. Penempatan sekunder ikut dihitung, sama dengan
/// pemeriksaan izin. Pengaduan di luar cakupan dijawab 404 oleh service pemanggil, bukan 403.
/// </summary>
public class CrmDepartmentScopeService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly AccessPermissionService _accessPermissionService;

    public CrmDepartmentScopeService(ApplicationDbContext dbContext, AccessPermissionService accessPermissionService)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _accessPermissionService = accessPermissionService ?? throw new ArgumentNullException(nameof(accessPermissionService));
    }

    /// <summary>Cakupan pengguna yang sedang login. Superadmin melihat semuanya.</summary>
    public async Task<CrmDepartmentScope> GetCurrentUserScopeAsync(
        ClaimsPrincipal user,
        string resource,
        string action,
        DateTime nowUtc,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (await _accessPermissionService.IsSuperAdminAsync(user))
        {
            return new CrmDepartmentScope(true, []);
        }

        var userIdText = user.FindFirstValue("user_id") ?? user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdText, out var userId) || userId == Guid.Empty)
        {
            return CrmDepartmentScope.None;
        }

        return await GetUserScopeAsync(userId, resource, action, nowUtc, cancellationToken);
    }

    /// <summary>Cakupan pengguna tertentu menurut kebijakan akses saja (tanpa pengecualian superadmin).</summary>
    public async Task<CrmDepartmentScope> GetUserScopeAsync(
        Guid userId,
        string resource,
        string action,
        DateTime nowUtc,
        CancellationToken cancellationToken = default)
    {
        if (userId == Guid.Empty)
        {
            return CrmDepartmentScope.None;
        }

        var placements = await CrmPermissionPlacementQuery.LoadAsync(
            _dbContext, resource, action, nowUtc, userId, cancellationToken);

        var departments = placements
            .Select(x => x.DepartmentId)
            .Where(x => x != Guid.Empty)
            .Distinct()
            .OrderBy(x => x)
            .ToList();

        return new CrmDepartmentScope(false, departments);
    }
}

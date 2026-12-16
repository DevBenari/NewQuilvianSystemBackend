using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>
/// Penerima berbasis izin (<c>DC-37</c>, <c>FR-CRM-243</c>): seluruh pengguna aktif yang memegang
/// <c>Resource : Action</c> lewat penempatan aktif yang berlaku, utama <b>maupun sekunder</b>.
///
/// <para>
/// <c>HrdNotificationService.NotifyPermissionHoldersAsync</c> sengaja tidak dipakai: ia hanya membaca
/// penempatan utama, sehingga pemegang izin lewat penempatan sekunder tidak menerima pemberitahuan IKP,
/// padahal pemeriksaan izin backend menghitungnya (<c>02-backend-architecture.md</c> 24.6).
/// </para>
///
/// <para>
/// Superadmin tidak otomatis ikut: penerima ditentukan admin lewat Role Access. Daftar kosong
/// dikembalikan apa adanya; pemanggil yang memutuskan peringatan (<c>CRM-DEC-074</c>, <c>NFR-019</c>).
/// </para>
/// </summary>
public class CrmRecipientResolver
{
    private readonly ApplicationDbContext _dbContext;

    public CrmRecipientResolver(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <summary>Id pengguna pemegang izin, unik dan berurutan stabil.</summary>
    public async Task<IReadOnlyList<Guid>> ResolveAsync(
        string resource,
        string action,
        DateTime nowUtc,
        CancellationToken cancellationToken = default)
    {
        var placements = await CrmPermissionPlacementQuery.LoadAsync(
            _dbContext, resource, action, nowUtc, userId: null, cancellationToken);

        return placements
            .Select(x => x.UserId)
            .Where(x => x != Guid.Empty)
            .Distinct()
            .OrderBy(x => x)
            .ToList();
    }
}

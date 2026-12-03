using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using QuilvianSystemBackend.Services.Realtime;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Hubs;

/// <summary>
/// Hub sinyal perubahan data untuk Kasir (Billing), Finance, dan Payroll. HANYA untuk koneksi, langganan grup, dan
/// penerimaan sinyal invalidasi. Tidak ada method yang menjalankan CRUD atau mengubah transaksi bisnis: semua perubahan
/// tetap lewat REST, dan klien membaca data terbaru lewat GET REST yang sudah ada.
/// </summary>
/// <remarks>
/// <para>
/// <b>Otorisasi langganan di server.</b> Klien hanya mengirim topik <c>DOMAIN:ResourceKey</c>. Server memeriksa bahwa
/// resource itu dikenal pada domainnya (<see cref="BusinessRealtimeRegistry"/>) DAN pengguna punya hak
/// <c>ResourceKey : Read</c> (mekanisme <see cref="AccessPermissionService"/> yang sama dengan seluruh endpoint). Nama grup
/// SignalR dibangun server dari topik yang lolos; klien tidak dapat menentukan role, unit, atau cakupan lewat nama grup.
/// Akses Payroll, Finance, dan Kasir terpisah karena hak Read per resource.
/// </para>
/// <para>
/// Keanggotaan grup berlaku selama koneksi hidup. Karena event hanya berisi sinyal tanpa data bisnis dan pembacaan data tetap
/// diperiksa hak aksesnya oleh REST, pencabutan hak di tengah koneksi tidak membuka data; klien hanya masih menerima sinyal
/// sampai koneksinya diperbarui.
/// </para>
/// </remarks>
[Authorize]
public sealed class BusinessRealtimeHub : Hub
{
    private const string SubscribedTopicsKey = "biz.subscribedTopics";

    private readonly AccessPermissionService _accessPermissionService;
    private readonly BusinessRealtimeRegistry _registry;
    private readonly ILogger<BusinessRealtimeHub> _logger;

    public BusinessRealtimeHub(
        AccessPermissionService accessPermissionService,
        BusinessRealtimeRegistry registry,
        ILogger<BusinessRealtimeHub> logger)
    {
        _accessPermissionService = accessPermissionService;
        _registry = registry;
        _logger = logger;
    }

    /// <summary>
    /// Berlangganan sinyal perubahan beberapa resource. Topik yang tidak dikenal atau tanpa hak Read ditolak (dikembalikan
    /// pada <c>Denied</c>) tanpa menggagalkan topik lain. Aman dipanggil ulang (idempoten), mis. setelah reconnect.
    /// </summary>
    public async Task<BusinessRealtimeSubscribeResult> Subscribe(string[]? topics)
    {
        var requested = Normalize(topics);
        if (requested.Count > BusinessRealtimeHubDefaults.MaxTopicsPerCall)
            throw new HubException("Terlalu banyak topik langganan dalam satu permintaan.");

        var joined = GetJoinedTopics();
        var accepted = new List<string>();
        var denied = new List<string>();

        foreach (var topic in requested)
        {
            if (!BusinessRealtimeTopics.TryParse(topic, out var domain, out var resource) ||
                !_registry.TryGetResource(domain, resource, out var canonical))
            {
                denied.Add(topic);
                continue;
            }

            var canonicalTopic = BusinessRealtimeTopics.Build(domain, canonical);
            if (joined.Contains(canonicalTopic))
            {
                accepted.Add(canonicalTopic);
                continue;
            }

            if (joined.Count >= BusinessRealtimeHubDefaults.MaxTopicsPerConnection)
            {
                denied.Add(topic);
                continue;
            }

            if (Context.User == null ||
                !await _accessPermissionService.HasAccessAsync(Context.User, canonical, "Read"))
            {
                denied.Add(topic);
                continue;
            }

            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                BusinessRealtimeTopics.BuildGroupName(domain, canonical),
                Context.ConnectionAborted);

            joined.Add(canonicalTopic);
            accepted.Add(canonicalTopic);
        }

        if (denied.Count > 0)
        {
            // Hanya jumlah dan nama topik (bukan identitas pengguna/token).
            _logger.LogDebug("Langganan realtime ditolak untuk {DeniedCount} topik: {Topics}", denied.Count, string.Join(", ", denied));
        }

        return new BusinessRealtimeSubscribeResult(accepted, denied);
    }

    public async Task Unsubscribe(string[]? topics)
    {
        var joined = GetJoinedTopics();

        foreach (var topic in Normalize(topics))
        {
            if (!BusinessRealtimeTopics.TryParse(topic, out var domain, out var resource) ||
                !_registry.TryGetResource(domain, resource, out var canonical))
            {
                continue;
            }

            var canonicalTopic = BusinessRealtimeTopics.Build(domain, canonical);
            if (!joined.Remove(canonicalTopic))
                continue;

            await Groups.RemoveFromGroupAsync(
                Context.ConnectionId,
                BusinessRealtimeTopics.BuildGroupName(domain, canonical),
                Context.ConnectionAborted);
        }
    }

    private HashSet<string> GetJoinedTopics()
    {
        if (Context.Items.TryGetValue(SubscribedTopicsKey, out var existing) && existing is HashSet<string> set)
            return set;

        var created = new HashSet<string>(StringComparer.Ordinal);
        Context.Items[SubscribedTopicsKey] = created;
        return created;
    }

    private static List<string> Normalize(string[]? topics) =>
        (topics ?? [])
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
}

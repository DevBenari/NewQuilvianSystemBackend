using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;

/// <summary>Isi satu pemberitahuan staf CRM. Tanpa nama pasien maupun kontak pelapor (25.2).</summary>
/// <param name="Title">Judul, contoh "Pengaduan Merah: PGD-000012".</param>
/// <param name="Body">Isi singkat sesuai tabel isi pemberitahuan <c>INT-14</c>.</param>
/// <param name="ReferenceType">Jenis objek sumber, contoh <c>CrmServiceComplaint</c>.</param>
/// <param name="ReferenceId">Id objek sumber.</param>
/// <param name="DedupKey">Kunci kejadian dari <see cref="CrmStaffNotifier.BuildDedupKey"/>.</param>
/// <param name="DeepLinkUrl">Rute layar frontend yang membuka objeknya.</param>
/// <param name="Priority">Normal, High, atau Critical (<see cref="HrdNotificationPriorities"/>).</param>
public sealed record CrmStaffNotification(
    string Title,
    string Body,
    string ReferenceType,
    Guid ReferenceId,
    string DedupKey,
    string? DeepLinkUrl = null,
    string Priority = HrdNotificationPriorities.Normal);

/// <summary>
/// Hasil satu pemberitahuan.
/// </summary>
/// <param name="RecipientCount">
/// Jumlah pemegang izin yang dituju. <b>Nol</b> berarti tidak ada penerima: pemanggil memasang
/// peringatan dan memberi tahu <c>Supervise</c> (<c>CRM-DEC-074</c>).
/// </param>
/// <param name="CreatedCount">
/// Jumlah pemberitahuan yang benar-benar dibuat. Lebih kecil dari <paramref name="RecipientCount"/>
/// bila kunci kejadian yang sama sudah pernah terkirim ke sebagian penerima.
/// </param>
/// <param name="Failed">
/// Pusat pemberitahuan gagal. Perubahan CRM tidak dibatalkan; pemanggil mencatat kejadian dengan
/// penerima nol lalu mencoba ulang pada putaran berikutnya (<c>INT-14</c>).
/// </param>
public sealed record CrmStaffNotificationResult(int RecipientCount, int CreatedCount, bool Failed);

/// <summary>
/// Pemberitahuan staf CRM (<c>J11</c>, <c>INT-14</c>) lewat pusat pemberitahuan HR.
///
/// <para>
/// <b>Dipanggil sesudah commit.</b> <c>HrdNotificationService</c> menyimpan sendiri pada
/// <c>ApplicationDbContext</c> yang sama. Bila masih ada perubahan CRM yang belum tersimpan, perubahan
/// itu ikut tersimpan oleh HR di luar transaksi pemanggil. Karena itu pemanggilan dengan perubahan
/// tertunda ditolak (<see cref="InvalidOperationException"/>).
/// </para>
///
/// <para>
/// <b>Sekali per kejadian.</b> <c>DedupKey</c> disimpan HR per penerima; kunci yang sama dua kali
/// tidak menggandakan pemberitahuan.
/// </para>
/// </summary>
public class CrmStaffNotifier
{
    public const string NotificationCategory = "CRM";
    public const string NotificationSourceModule = "CRM";

    private readonly ApplicationDbContext _dbContext;
    private readonly CrmRecipientResolver _recipientResolver;
    private readonly IHrdNotificationService _notificationService;
    private readonly ILogger<CrmStaffNotifier> _logger;

    public CrmStaffNotifier(
        ApplicationDbContext dbContext,
        CrmRecipientResolver recipientResolver,
        IHrdNotificationService notificationService,
        ILogger<CrmStaffNotifier> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _recipientResolver = recipientResolver ?? throw new ArgumentNullException(nameof(recipientResolver));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Kunci kejadian <c>crm-{jenis}:{id}[:{varian}]</c>, contoh <c>crm-complaint:…:overdue-resolution</c>.
    /// </summary>
    public static string BuildDedupKey(string kind, Guid id, string? variant = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(kind);
        var key = $"crm-{kind.Trim()}:{id:D}";
        return string.IsNullOrWhiteSpace(variant) ? key : $"{key}:{variant.Trim()}";
    }

    /// <summary>Memberi tahu seluruh pemegang <c>Resource : Action</c>.</summary>
    public async Task<CrmStaffNotificationResult> NotifyPermissionHoldersAsync(
        string resource,
        string action,
        CrmStaffNotification notification,
        DateTime nowUtc,
        Guid? actorUserId = null,
        CancellationToken cancellationToken = default)
    {
        var recipients = await _recipientResolver.ResolveAsync(resource, action, nowUtc, cancellationToken);
        return await NotifyUsersAsync(recipients, notification, actorUserId, cancellationToken);
    }

    /// <summary>Memberi tahu pengguna tertentu, mis. petugas pemegang tugas.</summary>
    public async Task<CrmStaffNotificationResult> NotifyUsersAsync(
        IReadOnlyCollection<Guid> userIds,
        CrmStaffNotification notification,
        Guid? actorUserId = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        ArgumentNullException.ThrowIfNull(notification);
        ArgumentException.ThrowIfNullOrWhiteSpace(notification.DedupKey);

        var recipients = userIds.Where(x => x != Guid.Empty).Distinct().ToList();
        if (recipients.Count == 0)
        {
            return new CrmStaffNotificationResult(0, 0, false);
        }

        if (_dbContext.ChangeTracker.HasChanges())
        {
            throw new InvalidOperationException(
                "Pemberitahuan CRM dikirim sesudah perubahan tersimpan; masih ada perubahan yang belum disimpan.");
        }

        var request = new HrdNotificationRequest(
            Title: notification.Title,
            Body: notification.Body,
            Category: NotificationCategory,
            Priority: notification.Priority,
            DeepLinkUrl: notification.DeepLinkUrl,
            SourceModule: NotificationSourceModule,
            ReferenceType: notification.ReferenceType,
            ReferenceId: notification.ReferenceId,
            DedupKey: notification.DedupKey,
            RequestedChannel: HrdNotificationService.ChannelInApp,
            ActorUserId: actorUserId);

        try
        {
            var created = await _notificationService.NotifyUsersAsync(recipients, request, cancellationToken);
            return new CrmStaffNotificationResult(recipients.Count, created, false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Baris HR yang gagal tersimpan tidak boleh terbawa ke penyimpanan CRM berikutnya.
            _dbContext.ChangeTracker.Clear();
            _logger.LogError(
                ex,
                "Pemberitahuan CRM {ReferenceType} {ReferenceId} gagal dikirim ke pusat pemberitahuan.",
                notification.ReferenceType,
                notification.ReferenceId);
            return new CrmStaffNotificationResult(recipients.Count, 0, true);
        }
    }
}

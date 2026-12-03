namespace QuilvianSystemBackend.Services.Realtime;

/// <summary>
/// Domain bisnis yang menerbitkan sinyal perubahan data lewat <c>BusinessRealtimeHub</c>. Satu domain = satu area
/// backend (Billing/Kasir, Finance, Payroll) sehingga akses Payroll tetap terpisah dari Finance dan Kasir.
/// </summary>
public static class BusinessRealtimeDomains
{
    public const string Billing = "BILLING";
    public const string Finance = "FINANCE";
    public const string Payroll = "PAYROLL";

    public static readonly IReadOnlyList<string> All = [Billing, Finance, Payroll];
}

public static class BusinessRealtimeChangeTypes
{
    public const string Created = "CREATED";
    public const string Updated = "UPDATED";
    public const string Deleted = "DELETED";
}

public static class BusinessRealtimeHubDefaults
{
    public const string RoutePath = "/hubs/business";

    /// <summary>Nama pesan server → klien. Payload: <see cref="BusinessRealtimeEvent"/>.</summary>
    public const string EventMethod = "BusinessDataChanged";

    public const int MaxTopicsPerCall = 25;
    public const int MaxTopicsPerConnection = 60;
}

/// <summary>
/// Sinyal invalidasi data. SENGAJA tanpa data bisnis: tidak ada nominal, identitas pasien/pegawai, rekening, NIK, NPWP,
/// atau isi dokumen. Klien wajib membaca data terbaru lewat GET REST yang sudah ada (dengan hak aksesnya sendiri);
/// event ini bukan bukti sukses transaksi dan tidak pernah menjalankan perintah bisnis.
/// </summary>
/// <param name="EventId">Kunci deduplikasi di klien.</param>
/// <param name="Domain">BILLING | FINANCE | PAYROLL.</param>
/// <param name="Resource">Kunci resource hak akses (mis. BillingInvoice, FinanceReceipt, PayrollRun); membatasi halaman yang menyegarkan diri.</param>
/// <param name="EntityId">Id GUID buram dari rute/respons bila ada (untuk menyegarkan detail tertentu); null bila tidak ada.</param>
/// <param name="ChangeType">CREATED | UPDATED | DELETED.</param>
/// <param name="Action">Aksi hak akses yang menghasilkan perubahan (Create, Update, Approve, Cancel, ...).</param>
/// <param name="OccurredAtUtc">Waktu penerbitan (observability).</param>
public sealed record BusinessRealtimeEvent(
    Guid EventId,
    string Domain,
    string Resource,
    Guid? EntityId,
    string ChangeType,
    string Action,
    DateTime OccurredAtUtc);

public sealed record BusinessRealtimeSubscribeResult(
    IReadOnlyList<string> Accepted,
    IReadOnlyList<string> Denied);

public static class BusinessRealtimeTopics
{
    private const char Separator = ':';

    /// <summary>Topik dari klien: <c>DOMAIN:ResourceKey</c> (mis. <c>BILLING:BillingInvoice</c>).</summary>
    public static string Build(string domain, string resource) => $"{domain}{Separator}{resource}";

    /// <summary>Nama grup SignalR sebenarnya. Selalu dibangun server dari topik yang sudah divalidasi, bukan dari string klien.</summary>
    public static string BuildGroupName(string domain, string resource) => $"biz:{domain}{Separator}{resource}";

    public static bool TryParse(string? topic, out string domain, out string resource)
    {
        domain = string.Empty;
        resource = string.Empty;

        if (string.IsNullOrWhiteSpace(topic))
            return false;

        var index = topic.IndexOf(Separator);
        if (index <= 0 || index == topic.Length - 1)
            return false;

        domain = topic[..index].Trim().ToUpperInvariant();
        resource = topic[(index + 1)..].Trim();
        return domain.Length > 0 && resource.Length > 0 && resource.Length <= 120;
    }
}

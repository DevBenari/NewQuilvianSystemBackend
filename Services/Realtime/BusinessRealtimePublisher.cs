using Microsoft.AspNetCore.SignalR;
using QuilvianSystemBackend.Hubs;

namespace QuilvianSystemBackend.Services.Realtime;

/// <summary>
/// Penerbit sinyal perubahan data. Kontrak: TIDAK PERNAH melempar exception ke pemanggil. Kegagalan pengiriman hanya
/// dicatat; transaksi bisnis yang sudah berhasil tidak boleh gagal atau dibatalkan karena notifikasi.
/// </summary>
public interface IBusinessRealtimePublisher
{
    Task PublishAsync(BusinessRealtimeEvent realtimeEvent);
}

public sealed class BusinessRealtimePublisher : IBusinessRealtimePublisher
{
    private readonly IHubContext<BusinessRealtimeHub> _hubContext;
    private readonly ILogger<BusinessRealtimePublisher> _logger;

    public BusinessRealtimePublisher(
        IHubContext<BusinessRealtimeHub> hubContext,
        ILogger<BusinessRealtimePublisher> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task PublishAsync(BusinessRealtimeEvent realtimeEvent)
    {
        try
        {
            // Hanya ke grup resource yang bersangkutan (bukan Clients.All): pelanggan grup sudah lolos pemeriksaan hak akses
            // Read atas resource itu saat Subscribe.
            await _hubContext.Clients
                .Group(BusinessRealtimeTopics.BuildGroupName(realtimeEvent.Domain, realtimeEvent.Resource))
                .SendAsync(BusinessRealtimeHubDefaults.EventMethod, realtimeEvent, CancellationToken.None);
        }
        catch (Exception exception)
        {
            // Payload event tidak dicatat; cukup pengenalnya untuk penelusuran.
            _logger.LogWarning(
                exception,
                "Sinyal realtime gagal dikirim. EventId={EventId} Domain={Domain} Resource={Resource}",
                realtimeEvent.EventId,
                realtimeEvent.Domain,
                realtimeEvent.Resource);
        }
    }
}

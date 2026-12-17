using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services
{
    /// <summary>
    /// Pemberitahuan dalam aplikasi untuk Hubungan Industrial (PLAN-REPAIR-051). Kegagalan mengirim hanya dicatat di log:
    /// surat, keluhan, atau putusan yang sudah tersimpan tidak boleh batal karena pemberitahuannya gagal.
    /// </summary>
    public interface IEmployeeRelationNotifier
    {
        Task NotifyEmployeeAsync(Guid employeeId, HrdNotificationRequest request, CancellationToken cancellationToken = default);
        Task NotifyUserAsync(Guid userId, HrdNotificationRequest request, CancellationToken cancellationToken = default);
        Task NotifyPermissionHoldersAsync(string controllerName, string actionName, HrdNotificationRequest request, CancellationToken cancellationToken = default);
    }

    public class EmployeeRelationNotifier : IEmployeeRelationNotifier
    {
        /// <summary>Halaman Pengaduan di Layanan Saya; memuat keluhan sendiri dan surat peringatan sendiri.</summary>
        public const string SelfServiceRoute = "/portal/grievance";
        public const string GrievanceRoute = "/hrd/relations/grievance";
        public const string SanctionRoute = "/hrd/relations/sanctions";

        private readonly IHrdNotificationService _notificationService;
        private readonly ILogger<EmployeeRelationNotifier> _logger;

        public EmployeeRelationNotifier(IHrdNotificationService notificationService, ILogger<EmployeeRelationNotifier> logger)
        {
            _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task NotifyEmployeeAsync(Guid employeeId, HrdNotificationRequest request, CancellationToken cancellationToken = default) =>
            SendAsync(() => _notificationService.NotifyEmployeeAsync(employeeId, request, cancellationToken), request);

        public Task NotifyUserAsync(Guid userId, HrdNotificationRequest request, CancellationToken cancellationToken = default) =>
            SendAsync(() => _notificationService.NotifyUserAsync(userId, request, cancellationToken), request);

        public Task NotifyPermissionHoldersAsync(string controllerName, string actionName, HrdNotificationRequest request, CancellationToken cancellationToken = default) =>
            SendAsync(() => _notificationService.NotifyPermissionHoldersAsync(controllerName, actionName, request, cancellationToken), request);

        private async Task SendAsync(Func<Task<int>> send, HrdNotificationRequest request)
        {
            try
            {
                await send();
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Pemberitahuan Hubungan Industrial {DedupKey} gagal dikirim.", request.DedupKey);
            }
        }
    }

    /// <summary>Tanggal dari form bisa ber-Kind Unspecified, sedangkan kolom <c>timestamptz</c> hanya menerima UTC.</summary>
    internal static class EmployeeRelationDates
    {
        public static DateTime Utc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };
    }
}

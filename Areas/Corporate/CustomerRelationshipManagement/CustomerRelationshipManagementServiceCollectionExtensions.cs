using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Workers;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement;

/// <summary>
/// Registrasi dependency modul CRM (<c>02-backend-architecture.md</c> 27). Dibuat kosong-awal di
/// BE-CRM-101; layanan bersama didaftarkan BE-CRM-102, master data BE-CRM-103, opsi dan runner scheduler BE-CRM-104.
/// <c>CrmSchedulerHostedService</c> didaftarkan di blok <c>runBackgroundJobs</c> <c>Program.cs</c>; langkah scheduler
/// (<c>ICrmSchedulerStep</c>) didaftarkan di sini oleh task yang memilikinya.
/// Seeder master dipanggil statis dari blok startup seeder di <c>Program.cs</c>.
/// </summary>
public static class CustomerRelationshipManagementServiceCollectionExtensions
{
    public static IServiceCollection AddCustomerRelationshipManagement(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        // Layanan bersama (BE-CRM-102, 24.6). Bergantung pada SmtpEmailSender, NumberSeriesAllocator,
        // IHrdNotificationService, dan AccessPermissionService yang didaftarkan Program.cs.
        services.AddScoped<CrmWorkingDayCalculator>();
        services.AddScoped<CrmRecipientResolver>();
        services.AddScoped<CrmStaffNotifier>();
        services.AddScoped<CrmNumberingService>();
        services.AddScoped<CrmStatusHistoryWriter>();
        services.AddScoped<CrmDepartmentScopeService>();
        services.AddScoped<CrmPatientReadService>();
        services.AddScoped<CrmContactEligibilityService>();
        services.AddScoped<CrmEmailDispatcher>();

        // Master data (BE-CRM-103).
        services.AddScoped<CrmMasterDataService>();

        // Pengaduan layanan (BE-CRM-110).
        services.AddScoped<CrmServiceComplaintQueryService>();
        services.AddScoped<CrmServiceComplaintService>();

        // Scheduler (BE-CRM-104). Runner tunggal agar kunci putaran dalam proses berlaku untuk semua pemanggil.
        services.Configure<CrmSchedulerOptions>(configuration.GetSection(CrmSchedulerOptions.SectionName));
        services.AddSingleton<CrmSchedulerRunner>();

        return services;
    }
}

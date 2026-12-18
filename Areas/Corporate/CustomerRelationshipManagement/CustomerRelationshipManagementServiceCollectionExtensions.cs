using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Workers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Workers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Workers;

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

        // Kotak masuk unit (BE-CRM-112).
        services.AddScoped<CrmServiceComplaintUnitService>();

        // Pemberitahuan IKP, eskalasi Merah, dan Terlambat beserta langkah scheduler-nya (BE-CRM-113).
        services.AddScoped<CrmServiceComplaintAlertService>();
        services.AddScoped<ICrmSchedulerStep, CrmServiceComplaintAlertStep>();

        // Kuesioner survei berversi (BE-CRM-120).
        services.AddScoped<CrmSurveyQuestionnaireService>();

        // Undangan survei dari kedatangan selesai beserta langkah scheduler-nya (BE-CRM-121).
        services.Configure<CrmSurveyOptions>(configuration.GetSection(CrmSurveyOptions.SectionName));
        services.AddScoped<CrmArrivalReader>();
        services.AddScoped<CrmSurveyInvitationService>();
        services.AddScoped<ICrmSchedulerStep, CrmSurveyInvitationStep>();

        // Halaman survei publik bertoken dan skor (BE-CRM-122). Nama rumah sakit dari HospitalSiteProfileQueryService
        // (didaftarkan Program.cs); policy batas laju CrmSurveyPublic juga di Program.cs.
        services.AddScoped<CrmSurveyResponseService>();

        // Scheduler (BE-CRM-104). Runner tunggal agar kunci putaran dalam proses berlaku untuk semua pemanggil.
        services.Configure<CrmSchedulerOptions>(configuration.GetSection(CrmSchedulerOptions.SectionName));
        services.AddSingleton<CrmSchedulerRunner>();

        return services;
    }
}

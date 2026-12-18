using System.Globalization;
using QuilvianSystemBackend.Constants;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingEvent.Services;
using QuilvianSystemBackend.Areas.Corporate.AssetManagement;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.Configuration.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Reconciliation.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.RecurringJournal.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.JournalType.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.EventType.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.PostingRule.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.LeaveAndOvertime.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OvertimeManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PayrollManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Options;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Workers;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Workers;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Cashier.Services;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Operational.Services;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Workers;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.RadiologyManagement.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.RadiologyManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.MasterData.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Areas.HealthServices.BloodBankManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.HemodialysisManagement.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.RehabilitationManagement.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.HemodialysisManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.RehabilitationManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement;
using QuilvianSystemBackend.Areas.HealthServices.MedicalCheckupManagement.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.OpticalManagement.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.OpticalManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalCheckupManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.NurseViewManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Services;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Services.Sources;
using QuilvianSystemBackend.Areas.HealthServices.NutritionManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Seeders;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.OperatingRoomManagement.Options;
using QuilvianSystemBackend.Areas.HealthServices.OperatingRoomManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Services;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Controllers;
using QuilvianSystemBackend.Responses;
using System.Threading.RateLimiting;
using QuilvianSystemBackend.Areas.SelfServices.HumanResource.Services;
using QuilvianSystemBackend.Hubs;
using QuilvianSystemBackend.Middlewares;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Areas.HealthServices.OperatingRoomManagement.Seeders;
using QuilvianSystemBackend.Seeders;
using QuilvianSystemBackend.Services.Language;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Notification;
using QuilvianSystemBackend.Services.Realtime;
using QuilvianSystemBackend.Services.Security;
using QuilvianSystemBackend.Services.System;
using QuilvianSystemBackend.Shared.HumanResource.Services;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Compact;
using System.Diagnostics;
using System.Security.Claims;
using System.Text;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.PettyCash.Services;
// BE-FIN-071/072: Worker pengiriman dan penjadwal snapshot Finance ke Accounting (FIN-DES-078).
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;
// BE-FIN-073: Penjadwal penanda shift kasir Finance dan konfigurasinya (FIN-DES-078).
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.BillingIntake.Services;
// BE-FIN-074: Konfigurasi bukti pembayaran langsung Finance (FIN-DES-092).
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Collection.Services;
// BE-FIN-093: Perjanjian cicilan piutang manfaat karyawan (FIN-DES-099).
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Receivable.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.PatientRefund.Services;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.PettyCash.Services;


Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console(new CompactJsonFormatter())
    .CreateBootstrapLogger();

try
{
    // ISSUE-DOK-001 ISS-01. Culture aplikasi dikunci ke invariant sebelum apa pun dibangun.
    // RangeAttribute(Type, string, string) mem-parsing batasnya memakai CurrentCulture, sehingga
    // pada server ber-locale id-ID batas pecahan seperti "0.0001" melempar FormatException saat
    // validasi model - sebelum controller action sempat jalan, dan untuk request apa pun yang
    // menyentuh DTO tersebut. Mengunci di sini menutup seluruh titik sekaligus dan mencegah
    // atribut baru mengulang cacat yang sama.
    CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
    CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

    // Report Canceled Invoice V2 (export PDF) — organisasi wajib memenuhi syarat QuestPDF
    // Community License (pendapatan kotor tahunan di bawah USD 1 juta, bukan sektor publik/
    // perusahaan publik) sebelum deployment produksi. Dikonfirmasi oleh pemilik produk.
    QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

    var builder = WebApplication.CreateBuilder(args);

    var runtimeRole = (
    builder.Configuration["Runtime:Role"] ?? "All"
    ).Trim();

    var runWebRuntime =
        runtimeRole.Equals("All", StringComparison.OrdinalIgnoreCase) ||
        runtimeRole.Equals("Web", StringComparison.OrdinalIgnoreCase);

    var runBackgroundJobs =
        runtimeRole.Equals("All", StringComparison.OrdinalIgnoreCase) ||
        runtimeRole.Equals("Worker", StringComparison.OrdinalIgnoreCase);

    var runVersionRegistration =
        runtimeRole.Equals("All", StringComparison.OrdinalIgnoreCase) ||
        runtimeRole.Equals("Worker", StringComparison.OrdinalIgnoreCase);

    if (!runWebRuntime && !runBackgroundJobs)
    {
        throw new InvalidOperationException(
            $"Runtime:Role '{runtimeRole}' tidak valid. Gunakan All, Web, atau Worker.");
    }

    var backendVersionManifest = BackendVersionManifest.Load(builder.Environment.ContentRootPath);

    builder.Host.UseSerilog((context, services, loggerConfiguration) =>
    {
        var configuration = context.Configuration;
        var environment = context.HostingEnvironment;

        var appName = configuration["AppInfo:Name"] ?? "Quilvian System Backend";
        var appVersion = backendVersionManifest.BackendVersion;

        var serviceName = configuration["SerilogSettings:ServiceName"] ?? "quilvian-backend";
        var fileNamePattern = configuration["SerilogSettings:FileNamePattern"] ?? "quilvian-backend-.json";

        var configuredLogDirectory = configuration["SerilogSettings:LogDirectory"];
        var logDirectory = !string.IsNullOrWhiteSpace(configuredLogDirectory)
            ? configuredLogDirectory.Trim()
            : environment.IsProduction()
                ? "/app/logs"
                : Path.Combine(environment.ContentRootPath, "Logs");

        if (!Path.IsPathRooted(logDirectory))
        {
            logDirectory = Path.Combine(environment.ContentRootPath, logDirectory);
        }

        Directory.CreateDirectory(logDirectory);

        var logFilePath = Path.Combine(logDirectory, fileNamePattern);

        var minimumLevel = ParseLogEventLevel(
            configuration["SerilogSettings:MinimumLevel"],
            environment.IsDevelopment() ? LogEventLevel.Debug : LogEventLevel.Information
        );

        var microsoftLevel = ParseLogEventLevel(
            configuration["SerilogSettings:MicrosoftMinimumLevel"],
            LogEventLevel.Warning
        );

        var aspNetCoreLevel = ParseLogEventLevel(
            configuration["SerilogSettings:MicrosoftAspNetCoreMinimumLevel"],
            LogEventLevel.Warning
        );

        var systemLevel = ParseLogEventLevel(
            configuration["SerilogSettings:SystemMinimumLevel"],
            LogEventLevel.Warning
        );

        var retainedFileCountLimit = ParseInt(
            configuration["SerilogSettings:RetainedFileCountLimit"],
            environment.IsProduction() ? 30 : 7
        );

        loggerConfiguration
            .ReadFrom.Configuration(configuration)
            .MinimumLevel.Is(minimumLevel)
            .MinimumLevel.Override("Microsoft", microsoftLevel)
            .MinimumLevel.Override("Microsoft.AspNetCore", aspNetCoreLevel)
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Model.Validation", LogEventLevel.Error)
            .MinimumLevel.Override("System", systemLevel)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Application", appName)
            .Enrich.WithProperty("Service", serviceName)
            .Enrich.WithProperty("Environment", environment.EnvironmentName)
            .Enrich.WithProperty("BackendVersion", appVersion)
            .WriteTo.File(
                formatter: new CompactJsonFormatter(),
                path: logFilePath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: retainedFileCountLimit,
                shared: true,
                flushToDiskInterval: TimeSpan.FromSeconds(1)
            );

        if (environment.IsDevelopment())
        {
            loggerConfiguration.WriteTo.Console(
                theme: Serilog.Sinks.SystemConsole.Themes.AnsiConsoleTheme.Code,
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
            );
        }
        else
        {
            loggerConfiguration.WriteTo.Console(new CompactJsonFormatter());
        }
    });

    // Paksa session/JWT/cookie expire 60 menit.
    // Nilai ini akan dibaca oleh AuthController lewat IConfiguration.
    const int AuthExpireMinutes = 60;
    builder.Configuration["Jwt:ExpireMinutes"] = AuthExpireMinutes.ToString();

    // Add services to the container.
    builder.Services.AddControllers(options =>
        {
            // Sinyal realtime perubahan data Billing/Finance/Payroll: terbit hanya setelah aksi tulis sukses (2xx), tanpa
            // mengubah aksi maupun responsnya. Lihat BusinessRealtimePublishFilter.
            options.Filters.Add<QuilvianSystemBackend.Filters.BusinessRealtimePublishFilter>();
        })
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new QuilvianSystemBackend.Helpers.FlexibleNullableTimeSpanConverter());
            options.JsonSerializerOptions.Converters.Add(new QuilvianSystemBackend.Helpers.FlexibleTimeSpanConverter());
        });

    // SignalR untuk realtime antrean nurse station dan doctor queue.
    builder.Services.AddSignalR(options =>
    {
        options.EnableDetailedErrors = builder.Environment.IsDevelopment();
    });

    // Database PostgreSQL
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
    {
        options.UseNpgsql(
            builder.Configuration.GetConnectionString("DefaultConnection")
        );
        options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
    });

    // Factory konteks, dipakai NumberSeriesAllocator untuk membuka koneksi dan transaksinya
    // SENDIRI. Tanpa ini, kenaikan pencacah nomor akan ikut dibatalkan bersama transaksi bisnis
    // pemanggil, sehingga nomor yang sudah sempat terbit dipakai ulang - persis yang dilarang
    // DEC-PLT-008.
    //
    // Lifetime SENGAJA Scoped, bukan Singleton yang menjadi bawaan AddDbContextFactory.
    // Singleton akan mendaftarkan DbContextOptions<ApplicationDbContext> sebagai Singleton pula,
    // berdampingan dengan pendaftaran Scoped milik AddDbContext di atas. Kompatibilitas keduanya
    // sudah diverifikasi, bukan diasumsikan - lihat NumberSeriesCompositionTests, yang dijalankan
    // dengan validateScopes aktif.
    builder.Services.AddDbContextFactory<ApplicationDbContext>(
        options =>
        {
            options.UseNpgsql(
                builder.Configuration.GetConnectionString("DefaultConnection")
            );
            options.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
        },
        lifetime: ServiceLifetime.Scoped);

    // ASP.NET Core Identity
    builder.Services
        .AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            // Untuk tahap awal development.
            // Nanti production bisa diperketat.
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 8;

            options.User.RequireUniqueEmail = true;

            options.SignIn.RequireConfirmedEmail = false;

            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(60);
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.AllowedForNewUsers = true;
        })
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddDefaultTokenProviders();

    // Redis
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = builder.Configuration.GetConnectionString("Redis");
    });

    var allowedCorsOrigins = builder.Configuration
        .GetSection("Cors:AllowedOrigins")
        .Get<string[]>() ?? Array.Empty<string>();

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("FrontendCorsPolicy", policy =>
        {
            policy
                .WithOrigins(allowedCorsOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        });
    });

    // JWT Configuration
    var jwtKey = builder.Configuration["Jwt:Key"];
    var jwtIssuer = builder.Configuration["Jwt:Issuer"];
    var jwtAudience = builder.Configuration["Jwt:Audience"];

    if (string.IsNullOrWhiteSpace(jwtKey))
    {
        throw new InvalidOperationException("Jwt:Key belum dikonfigurasi di appsettings.json.");
    }

    var signingKey = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(jwtKey)
    );

    var jwtCookieName = builder.Configuration["Jwt:CookieName"] ?? "quilvian_access_token";

    builder.Services
        .AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
            options.SaveToken = true;

            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    if (context.Request.Cookies.TryGetValue(jwtCookieName, out var token) &&
                        !string.IsNullOrWhiteSpace(token))
                    {
                        context.Token = token;
                        return Task.CompletedTask;
                    }

                    var accessToken = context.Request.Query["access_token"].FirstOrDefault();
                    var requestPath = context.HttpContext.Request.Path;

                    if (!string.IsNullOrWhiteSpace(accessToken) &&
                        (requestPath.StartsWithSegments("/hubs/queues") ||
                         requestPath.StartsWithSegments("/hubs/notifications") ||
                         requestPath.StartsWithSegments(BusinessRealtimeHubDefaults.RoutePath)))
                    {
                        context.Token = accessToken;
                    }

                    return Task.CompletedTask;
                }
            };

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,

                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });

    builder.Services.AddHttpContextAccessor();

    builder.Services.AddSingleton(backendVersionManifest);
    builder.Services.AddScoped<LanguageService>();
    builder.Services.AddScoped<LoggerService>();
    // BE-FIN-093: belum terdaftar sebelum task ini. Temuan: FinanceBillingIntakeService dan
    // tampaknya sebagian besar service Corporate/FinanceManagement lain juga TIDAK terdaftar di
    // sini (diverifikasi grep "AddScoped<Finance" pada berkas ini: nol hasil) walau controller dan
    // using-nya sudah ada — nol dotnet build pernah membuktikannya, karena build sukses tidak
    // membuktikan DI terselesaikan saat runtime. Dicatat di laporan task, TIDAK diperbaiki di sini
    // untuk service lain — di luar cakupan BE-FIN-093.
    builder.Services.AddScoped<FinancePatientRefundService>();
    builder.Services.AddScoped<FinanceReceivableInstallmentPlanService>();
    builder.Services.AddScoped<FinanceInstallmentDeductionEvidenceService>();
    // BE-FIN-094: pola Configure<T> sama persis dengan LeavePayrollIntegrationOptions (HR).
    builder.Services.Configure<FinanceReceivablePayrollSyncOptions>(
        builder.Configuration.GetSection("Finance:ReceivablePayrollSync"));
    // BE-FIN-150 (FIN-DES-144): saklar intake utang jasa medis. Didaftarkan di luar blok worker karena
    // GET /medical-service-payables/intake-status (proses Web) juga membaca nilai Enabled. Bawaan MATI.
    builder.Services.Configure<QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services.FinanceMedicalServicePayableIntakeOptions>(
        builder.Configuration.GetSection(QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services.FinanceMedicalServicePayableIntakeOptions.SectionName));
    // BE-FIN-095: FinanceSubledgerMovementService dibutuhkan FinanceReceivablePayrollSyncService
    // (mutasi POTONGAN-GAJI) — juga belum terdaftar sebelum task ini, temuan yang sama dengan BE-FIN-093 §3.A.
    builder.Services.AddScoped<FinanceSubledgerMovementService>();
    builder.Services.AddScoped<FinanceReceivablePayrollSyncService>();
    // Modul Payroll mandiri (Areas/Corporate/PayrollManagement): parameter kebijakan terversi (NEEDS CONFIRMATION), pola Configure<T>
    // sama dengan FinanceReceivablePayrollSyncOptions. Nilai bawaan = perilaku sebelum Payroll dipisah dari HRD.
    builder.Services.Configure<PayrollPolicyOptions>(builder.Configuration.GetSection(PayrollPolicyOptions.SectionName));
    // BE-FIN-110: Eksekusi potongan cicilan piutang RS di dalam mesin payroll run (kini milik modul Payroll).
    builder.Services.AddScoped<PayrollInstallmentDeductionService>();
    // Kebijakan regulasi penggajian berversi (tarif PPh): pembaca kebijakan yang disahkan, dipakai mesin hitung dan kelengkapan data.
    builder.Services.AddScoped<PayrollStatutoryPolicyResolver>();
    builder.Services.AddScoped<PayrollTaxPolicyService>();
    // Saldo awal PPh historis (PAY-BE-FIX-016): sumber berbasis tabel PrlOpeningTaxBalance (DDL diterapkan pemilik). Bila tabelnya belum ada,
    // sumber ini menyatakan dirinya TIDAK TERSEDIA (bukan saldo nol) dan payroll tetap berjalan; UnavailablePayrollOpeningTaxBalanceSource tidak dipakai lagi.
    builder.Services.AddScoped<IPayrollOpeningTaxBalanceSource, PayrollOpeningTaxBalanceStoreSource>();
    builder.Services.AddScoped<PayrollOpeningTaxBalanceService>();
    builder.Services.AddScoped<PayrollCalculationService>();
    // Penyiapan profil payroll otomatis dari data HRD tanpa impor CSV (PAY-BE-24): dipanggil di dalam transaksi buka dan hitung payroll run.
    builder.Services.AddScoped<PayrollHrdSourceReader>();
    builder.Services.AddScoped<PayrollProfileProvisioningService>();
    builder.Services.AddScoped<PayrollRunService>();
    // BE-FIN-111: Layanan restitusi salah potong cicilan piutang RS ke slip gaji periode berikutnya.
    builder.Services.AddScoped<PayrollRestitutionService>();
    // Layanan modul Payroll (PAY-BE-03..10).
    builder.Services.AddScoped<PayrollHrdImportService>();
    builder.Services.AddScoped<PayrollCompensationService>();
    builder.Services.AddScoped<PayrollEmployeeDeductionService>();
    builder.Services.AddScoped<PayrollPaymentService>();
    builder.Services.AddScoped<PayrollPayslipService>();
    builder.Services.AddScoped<PayrollMedicalFeeIntakeService>();
    builder.Services.AddScoped<PayrollReportService>();
    // PAY-BE-15: batas gaji struktur di dalam rentang grade (SR-01..SR-04), murni baca.
    builder.Services.AddScoped<PayrollSalaryRangeRuleService>();
    // PAY-BE-16: tunjangan tetap per struktur gaji (SA-01..SA-07).
    builder.Services.AddScoped<PayrollSalaryStructureAllowanceService>();
    // Tunjangan Pegawai pada Detail Profil Penggajian: penetapan tunjangan tetap khusus satu pegawai berbasis Master Tunjangan (PrlWorkforceAllowance).
    builder.Services.AddScoped<PayrollWorkforceAllowanceService>();
    // Alokasi kode kebijakan tunjangan (SAP/OAP/HAP-RSMMC) lewat NumberSeriesAllocator (QBE-CODE-002/006).
    builder.Services.AddScoped<AllowancePolicyCodeService>();
    // PAY-BE-19: penghasilan variabel manual per run (VI-01..VI-09, VI-12); nomor PVI dari NumberSeriesAllocator.
    builder.Services.AddScoped<PayrollVariableInputService>();
    // PAY-BE-21: simulasi payroll di transaksi yang selalu dibatalkan (SIM-01..SIM-03); tanpa impor HR, Finance, number series.
    builder.Services.AddScoped<PayrollSimulationService>();
    // Kelengkapan data payroll per pegawai dan dokter (profil, penetapan gaji, rekening dari HRD); murni baca, tanpa impor.
    builder.Services.AddScoped<PayrollDataReadinessService>();
    // BE-FIN-096: murni baca, nol dependency tambahan selain ApplicationDbContext.
    builder.Services.AddScoped<FinanceReceivableClearanceService>();
    // BE-FIN-112/BE-FIN-113: Notifikasi pemisahan pegawai ke Finance (INT-HR-FIN-003 §P.5).
    builder.Services.AddScoped<FinanceReceivableSeparationNoticeService>();
    // BE-FIN-115: Master peralihan penanganan potongan cicilan ke mesin payroll (FIN-DEC-222, FIN-API-1.11 §S.2).
    builder.Services.AddScoped<PayrollDeductionCutoverService>();
    // BE-FIN-116: Layanan jadwal potongan per periode dan ekspor templat/PDF (FIN-DEC-219, FIN-API-1.11 §S.1).
    builder.Services.AddScoped<FinancePayrollDeductionBatchService>();
    // BE-FIN-098: berdiri sendiri dari FinanceOpeningItemBatchService (wewenang eksplisit pengguna).
    builder.Services.AddScoped<FinanceReceivableMigrationService>();
    builder.Services.AddScoped<IFinanceReceivableNumberGenerator, FinanceReceivableNumberGenerator>();
    // Penutupan Benefit dihapus; jaring pengaman plafon Benefit RS untuk piutang historis (idempoten, dipakai saat membuat Invoice AR).
    builder.Services.AddScoped<FinanceBenefitAllowanceConsumptionService>();
    builder.Services.AddScoped<FinanceBillingArReportService>();
    builder.Services.AddScoped<FinanceReceivableAgingReportService>();
    builder.Services.AddScoped<FinanceSettlementService>();
    builder.Services.AddScoped<FinanceReceivablePaymentReportService>();
    builder.Services.AddScoped<ICompanyGuarantorReimbursementRouteService, CompanyGuarantorReimbursementRouteService>();
    builder.Services.AddScoped<CompanyGuarantorReimbursementRouteService>();
    builder.Services.AddScoped<ICompanyGuarantorCoverageRuleService, CompanyGuarantorCoverageRuleService>();
    builder.Services.AddScoped<CompanyGuarantorCoverageRuleService>();
    builder.Services.AddScoped<WfpCertificationFileStorageService>();
    builder.Services.AddScoped<ApplicationVersionService>();
    // Gerbang fitur BPJS yang tersisa di luar Payroll (Payroll:Policy:EnableBpjsInPayroll): dipakai HRD Benefit, K3, dan GET
    // api/v1/system/features. Payroll tidak lagi memakainya (PAY-BE-FIX-007). Singleton: nilainya dari IOptions.
    builder.Services.AddSingleton<QuilvianSystemBackend.Services.Features.IBpjsFeatureGate, QuilvianSystemBackend.Services.Features.BpjsFeatureGate>();
    builder.Services.AddScoped<AccessPermissionService>();
    builder.Services.AddScoped<PermissionRegistryValidator>();
    builder.Services.AddScoped<OrganizationAuthorizationProjectionService>();
    builder.Services.AddScoped<AccountPasswordResetService>();
    builder.Services.AddScoped<QueueVoiceService>();
    builder.Services.AddScoped<QueueRealtimeService>();
    // Sinyal perubahan data bisnis (Kasir/Finance/Payroll) lewat BusinessRealtimeHub. Registry dibangun sekali dari controller.
    builder.Services.AddSingleton<BusinessRealtimeRegistry>();
    builder.Services.AddSingleton<IBusinessRealtimePublisher, BusinessRealtimePublisher>();
    builder.Services.AddScoped<LabOrderService>();
    builder.Services.AddScoped<LabOrderNumberService>();
    builder.Services.AddScoped<LabSpecimenService>();
    builder.Services.AddScoped<LabValueBoundService>();
    builder.Services.AddScoped<LabCriticalBoundApprovalService>();
    builder.Services.AddScoped<LabCriticalSlaService>();
    builder.Services.AddScoped<LabPathologyCriticalConditionService>();
    builder.Services.AddScoped<LabRejectionReasonService>();
    builder.Services.AddScoped<LabSpecimenTypeService>();
    builder.Services.AddScoped<LabPathologyParameterService>();
    builder.Services.AddScoped<LabPathologyCategoryService>();
    builder.Services.AddScoped<LabProcedurePathologyCategoryService>();
    builder.Services.AddScoped<LabPathologyReportService>();
    builder.Services.AddScoped<LabPathologyReportSignOffService>();
    builder.Services.AddScoped<LabOrganismService>();
    builder.Services.AddScoped<LabAntibioticService>();
    builder.Services.AddScoped<LabResultCorrectionReasonService>();
    builder.Services.AddScoped<LabFourEyesExceptionReasonService>();
    builder.Services.AddScoped<LabSusceptibilityBreakpointService>();
    builder.Services.AddScoped<LabSusceptibilityInterpreter>();
    builder.Services.AddScoped<LabProcedureMicrobiologyProfileService>();
    builder.Services.AddScoped<LabSpecimenDetailTypeService>();
    builder.Services.AddScoped<LabMicrobiologyCriticalRuleService>();
    builder.Services.AddScoped<LabCriticalFlagEvaluator>();
    builder.Services.AddScoped<LabCriticalRecipientResolver>();
    builder.Services.AddScoped<LabCriticalEventOpener>();
    builder.Services.AddScoped<LabCriticalEventService>();
    // BE-LAB-120: tiga pekerjaan latar nilai kritis; dijalankan LabCriticalEventWorker (blok runBackgroundJobs).
    builder.Services.AddScoped<LabCriticalNotificationDispatcher>();
    builder.Services.AddScoped<LabFieldChangeRecorder>();
    builder.Services.AddScoped<LabSpecimenCorrectionService>();
    builder.Services.AddScoped<LabReportNumberService>();
    builder.Services.AddScoped<LabDisciplineSettingService>();
    builder.Services.AddScoped<LabPatientDeliverySettingService>();
    // BE-LAB-124 — aktivasi koreksi ganti nilai per disiplin (S6-1, r55 50.5).
    builder.Services.AddScoped<LabResultCorrectionSettingService>();
    // BE-LAB-125 — potret, bandingkan, sahkan, terapkan isi hasil per disiplin (S6-1, r55 50.3).
    builder.Services.AddScoped<LabResultContentCodec>();
    // BE-LAB-126 — ajukan, tarik, daftar, rincian, riwayat koreksi hasil (S6-1, r55 50.2/50.6).
    builder.Services.AddScoped<LabResultCorrectionService>();
    // BE-LAB-105 — isi dokumen hasil pasien, templat PDF, Preview (02-backend-architecture.md 34.4).
    builder.Services.AddScoped<LabPatientResultContentReader>();
    builder.Services.AddSingleton<LabPatientResultPdfRenderer>();
    // BE-LAB-106 — arsip privat versi dokumen hasil pasien (34.10 no. 6).
    builder.Services.AddScoped<LabPatientResultFileStore>();
    builder.Services.AddScoped<LabPatientResultDocumentService>();
    builder.Services.AddScoped<LabConfirmingDoctorResolver>();
    builder.Services.AddScoped<LabClinicalPrivilegeResolver>();
    builder.Services.AddScoped<LabResultValidationService>();
    builder.Services.AddScoped<LabMicrobiologyResultService>();
    builder.Services.AddScoped<LabExaminationService>();
    builder.Services.AddScoped<LabCitoTurnaroundPolicy>();
    builder.Services.AddScoped<LabWorklistService>();
    builder.Services.AddScoped<LabOrderDemandQuery>();
    builder.Services.AddScoped<LabDashboardService>();
    builder.Services.AddScoped<LabOperationalReportService>();
    builder.Services.AddScoped<LabReportCsvWriter>();
    builder.Services.AddScoped<LabOrderStatisticsReportService>();
    builder.Services.AddScoped<LabCancellationReportService>();
    builder.Services.AddScoped<LabReportXlsxWriter>();
    builder.Services.AddScoped<LabReportOutputLogger>();
    builder.Services.AddScoped<LabMonitoringService>();
    builder.Services.AddScoped<LabCatalogService>();
    builder.Services.AddScoped<LabPatientRegistrationService>();
    builder.Services.AddScoped<RadOrderService>();
    builder.Services.AddScoped<RadOrderImageService>();
    builder.Services.AddScoped<RadOperationalReportService>();
    builder.Services.AddScoped<RadReportTemplateService>();
    builder.Services.AddScoped<RadStudyNumberService>();
    builder.Services.AddScoped<RadStudyService>();
    builder.Services.AddScoped<RadSafetyPolicyService>();
    builder.Services.AddScoped<RadModalityService>();
    builder.Services.AddScoped<RadSafetyRequirementService>();
    builder.Services.AddScoped<RadReportService>();
    builder.Services.AddScoped<RadReportNumberService>();

    // RAD-OPEN-014 — Proses dengan AI pada Form Hasil (penyedia berformat OpenAI, bagian AiSettings).
    // Batas waktu dikendalikan AiSettings:TimeoutSeconds lewat CancellationToken, bukan HttpClient.
    builder.Services.Configure<QuilvianSystemBackend.Services.Ai.AiSettingsOptions>(
        builder.Configuration.GetSection(QuilvianSystemBackend.Services.Ai.AiSettingsOptions.SectionName));
    builder.Services.AddHttpClient(RadAiAnalysisService.HttpClientName, client => client.Timeout = Timeout.InfiniteTimeSpan);
    builder.Services.AddScoped<RadAiAnalysisService>();
    builder.Services.AddScoped<RadOrderNumberService>();
    builder.Services.AddScoped<RadPhotoNumberService>();
    builder.Services.AddScoped<BillingFolioService>();

    // BE-RWI-126 / FR-KEP-082 / RWI-DEC-154. Ringkasan tagihan pasien rawat inap baca-saja tanpa
    // harga per item, dibaca ruang kerja keperawatan lewat hak PatientBillingSummary : Read.
    builder.Services.AddScoped<PatientBillingSummaryService>();
    builder.Services.AddScoped<ClinicalMilestoneFactProducer>();

    builder.Services.AddScoped<EncounterIntakeService>();
    builder.Services.AddScoped<PatientEncounterNumberService>();
    builder.Services.AddScoped<NewbornEncounterPaymentInheritanceService>();
    // RJ-DOC-REV-BE-015 — klasifikasi dan alokator nomor antrean Rawat Jalan (kiosk dan petugas).
    builder.Services.AddScoped<OutpatientQueueClassificationService>();
    builder.Services.AddScoped<DoctorScheduleQuotaService>();
    builder.Services.AddScoped<OutpatientQueueNumberAllocator>();
    // crm-membership BE-CRM-010 — satu aturan "member aktif" untuk seluruh konsumen.
    builder.Services.AddScoped<PatientMembershipStatusResolver>();
    // crm-membership: konfirmasi pelunasan iuran dari Billing (satu-satunya pintu aktivasi setelah bayar).
    builder.Services.AddScoped<PatientMembershipFeeLinkService>();
    builder.Services.AddScoped<PatientMembershipService>();
    // crm-membership BE-CRM-031 — Rekap Iuran Membership (baca saja, INV-15).
    builder.Services.AddScoped<PatientMembershipFeeRecapService>();
    // rawat-jalan Amendment RP (BE-RJP-005) — konfigurasi Reservasi Pasien Prioritas.
    builder.Services.Configure<PriorityReservationOptions>(
        builder.Configuration.GetSection(PriorityReservationOptions.SectionName));
    // BE-RJP-006 — perintah dan kueri Reservasi Prioritas.
    builder.Services.AddScoped<OutpatientPriorityReservationService>();
    // RJ-PRI-DEC-004 — kelipatan nomor prioritas divalidasi saat aplikasi mulai (VAL-RP-21).
    builder.Services.AddOptions<OutpatientQueueNumberOptions>()
        .Bind(builder.Configuration.GetSection(OutpatientQueueNumberOptions.SectionName))
        .Validate(
            options => options.ResolvePriorityNumberMultiple() >= OutpatientQueueNumberOptions.MinimumPriorityNumberMultiple,
            $"{OutpatientQueueNumberOptions.SectionName}:PriorityNumberMultiple wajib bernilai minimal " +
            $"{OutpatientQueueNumberOptions.MinimumPriorityNumberMultiple}.")
        .ValidateOnStart();

    // rawat-jalan Cetak Antrean Admisi v1.1 — tiket antrean admisi anonim dari kiosk, Daftar
    // Antrean Admisi, dan display admisi. Nomor admisi dari NumberSeriesAllocator (QBE-CODE-006).
    builder.Services.AddOptions<AdmissionQueueOptions>()
        .Bind(builder.Configuration.GetSection(AdmissionQueueOptions.SectionName))
        .Validate(
            options => options.IsValid(),
            $"{AdmissionQueueOptions.SectionName}: kode dan awalan kelompok aktif wajib unik, awalan 1-5 huruf, " +
            "dan kode loket aktif wajib unik.")
        .ValidateOnStart();
    builder.Services.AddScoped<AdmissionTicketService>();

    // BE-KSK-001 — Cek Nomor Rekam Medis dari Kiosk (baca-saja).
    builder.Services.AddScoped<KioskPatientLookupService>();

    // kiosk Amendment PO (BE-KSK-PO-003) — captcha Turnstile (INT-PO-01) dan email SMTP
    // (INT-PO-03) untuk halaman publik Pendaftaran Pasien Online. Nilai rahasia hanya dari
    // user-secrets atau variabel lingkungan, tidak dari appsettings.json.
    builder.Services.Configure<TurnstileOptions>(
        builder.Configuration.GetSection(TurnstileOptions.SectionName));
    builder.Services.AddHttpClient(TurnstileVerificationService.HttpClientName);
    builder.Services.AddScoped<TurnstileVerificationService>();
    builder.Services.Configure<SmtpEmailOptions>(
        builder.Configuration.GetSection(SmtpEmailOptions.SectionName));
    builder.Services.AddScoped<SmtpEmailSender>();
    // BE-KSK-PO-001 — konfigurasi Pendaftaran Pasien Online (KSK-DEC-038, KSK-DEC-047).
    builder.Services.Configure<OnlineRegistrationOptions>(
        builder.Configuration.GetSection(OnlineRegistrationOptions.SectionName));
    // BE-KSK-PO-004 — opsi dan pencocokan pasien halaman publik Pendaftaran Pasien Online.
    builder.Services.AddScoped<OnlineRegistrationPublicService>();
    // BE-KSK-PO-006: verifikasi check-in pendaftaran online di kiosk.
    builder.Services.AddScoped<OnlineRegistrationCheckInService>();
    // BE-KSK-PO-009: layar Pendaftaran Online untuk petugas (kueri).
    builder.Services.AddScoped<OnlineRegistrationService>();

    // BE-EXT-05 — penutupan otomatis kunjungan kiosk yang tidak dilanjutkan.
    //
    // Urutannya penting untuk dibaca, bukan untuk dijalankan: penjawab tiap unit didaftarkan
    // sebagai IEncounterContinuationProbe, dan KioskEncounterClosureService hanya menutup
    // kunjungan yang tujuan kiosknya punya penjawab. Mencabut satu baris AddScoped di bawah
    // membuat unit itu berhenti ikut ditutup — bukan membuatnya ditutup membabi buta.
    builder.Services.AddScoped<IEncounterContinuationProbe, LabEncounterContinuationProbe>();
    builder.Services.AddScoped<KioskEncounterClosureService>();
    // RJ-DOC-REV-BE-009 — Daftar Pasien Rawat Jalan bercakupan dokter/perawat.
    builder.Services.AddScoped<ClinicalActorScopeService>();
    builder.Services.AddScoped<OutpatientEncounterListService>();
    builder.Services.AddScoped<OutpatientEncounterDetailService>();
    builder.Services.AddScoped<OutpatientEncounterScheduleService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Services.PatientIdentityDocumentFileService>();
    builder.Services.Configure<KioskEncounterClosureOptions>(
    builder.Configuration.GetSection("HealthServices:KioskEncounterClosure"));
    builder.Services.AddScoped<EncounterPaymentSourceService>();
    builder.Services.AddScoped<RegistrationEmployeeBenefitLookupService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Services.InternalBenefitCardService>();
    builder.Services.AddScoped<IPatientWorkforceIdentityResolver, PatientWorkforceIdentityResolver>();
    builder.Services.AddScoped<DoctorQueuePatientContextService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Services.InpServiceClassResolver>();
    builder.Services.AddScoped<EncounterInsuranceService>();
    // RJ-DOC-REV-BE-013 — penyimpanan foto kartu penjamin pasien hasil scan.
    builder.Services.AddScoped<PatientPayerCardImageService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Services.InsuranceCardScanMatcher>();
    builder.Services.AddScoped<InsuranceCoverageService>();
    builder.Services.AddScoped<CompanyGuarantorCoverageService>();
    builder.Services.AddScoped<PrescriptionNumberService>();
    builder.Services.AddScoped<PrescriptionSummaryService>();
    builder.Services.AddScoped<PrescriptionWorkflowService>();
    builder.Services.AddScoped<PrescriptionWorkspaceService>();
    builder.Services.AddScoped<PrescriptionTemplateService>();
    builder.Services.AddScoped<PrescriptionValidationService>();
    builder.Services.AddScoped<ConsultationValidationService>();
    builder.Services.AddScoped<DoctorConsultationLifecycleService>();
    builder.Services.AddScoped<ConsultationFinalizationService>();
    builder.Services.AddScoped<DoctorCertificateService>();

    // BE-RWI-039 / CON-INP-015. Satu tempat yang menjawab konteks perawatan rawat inap beserta
    // kewenangan dokternya, dipakai bersama jalur catatan dokter dan jalur pengkajian sesuai
    // INT-DOK-09. Tanpa pendaftaran ini controller yang memakainya gagal dibuat oleh dependency
    // injection dan endpoint-nya membalas 500 sebelum kode modul sempat berjalan.
    builder.Services.AddScoped<InpatientClinicalContextService>();
    builder.Services.AddScoped<InpAncillaryOrderAdapter>();
    builder.Services.AddScoped<InpatientDocumentCorrectionAuthorityService>();
    builder.Services.AddScoped<CpptVerificationService>();

    // BE-RWI-097 / R7. Service pesanan tindakan rawat inap oleh dokter atau perawat atas instruksi,
    // aturan penginput (INV-DOK-17), dan pembatalan otomatis saat penutupan episode (Langkah 5).
    builder.Services.AddScoped<PatientProcedureOrderService>();
    // BE-RWI-178: penyelesaian order tindakan diekstrak dari PatientProcedureController.execute.
    builder.Services.AddScoped<PatientProcedureExecutionService>();
    // BE-RWI-183 (P2): serah terima klinis transfer antarunit, dibuat sesudah commit transfer.
    builder.Services.AddScoped<CliTransferHandoverService>();

    // BE-RWI-099 / R4. Resep Harian: saring periode pada zona waktu rumah sakit, butir beserta
    // penghentiannya, dan racikan beserta bahannya. Hanya membaca.
    builder.Services.AddScoped<InpatientPrescriptionService>();

    // BE-RWI-101 / R5. Rekonsiliasi obat bawaan: pencatatan perawat, keputusan dokter berriwayat,
    // dan pengisian butir draft resep untuk keputusan "Lanjut".
    builder.Services.AddScoped<MedicationReconciliationService>();

    // BE-RWI-102 dan BE-RWI-103 / R6. Protokol sliding scale berversi yang disahkan, dan order per
    // pasien yang menyalin rentang versi sah. Nomor order dari NumberSeriesAllocator.
    builder.Services.AddScoped<SlidingScaleTemplateService>();
    builder.Services.AddScoped<SlidingScaleOrderService>();

    // BE-RWI-058 / BE-RWI-064. Pembacaan lini masa pengkajian, keadaan tenggat, dan daftar
    // pantau kepatuhan pengkajian awal. Seluruhnya hanya membaca; nol tabel baru.
    builder.Services.AddScoped<NursingAssessmentMonitoringService>();

    // BE-RWI-059 / CAP-013. Rencana asuhan keperawatan. NursingActorService menemukan pegawai
    // di balik pengguna yang masuk, karena dokumentasi keperawatan menyimpan siapa perawatnya,
    // bukan siapa akunnya. Tanpa pendaftaran ini controller-nya gagal dibuat dependency
    // injection dan endpoint-nya membalas 500 sebelum kode modul sempat berjalan.
    builder.Services.AddScoped<NursingActorService>();
    builder.Services.AddScoped<NursingCarePlanService>();

    // BE-RWI-061 / BE-RWI-062 / CAP-014. Pencatatan tindakan keperawatan, finalisasi, koreksi,
    // dan mesin keadaan pengiriman tagihan yang terpisah dari keadaan klinisnya.
    builder.Services.AddScoped<NursingInterventionService>();

    // BE-RWI-107 s.d. BE-RWI-113, BE-RWI-121 — keperawatan rawat inap revision 7 (KEP-V2-1).
    // Penjaga tulis episode bersama, instrumen klinis berversi beserta pengesahannya, dokumen
    // Pengkajian Pasien V2, progres lima bagian, Evaluasi Awal MPP, dan deret tanda vital per episode.
    builder.Services.AddScoped<NursingEpisodeWriteGuard>();
    builder.Services.AddScoped<ClinicalInstrumentService>();
    builder.Services.AddScoped<NursingAssessmentDocumentService>();
    builder.Services.AddScoped<NursingAssessmentProgressService>();
    builder.Services.AddScoped<CaseManagementEvaluationService>();
    builder.Services.AddScoped<InpatientVitalSignService>();

    // BE-RWI-141 / K5 — tautan SOAP dokter rawat inap ke deret tanda vital pasien: rujukan ke
    // ukuran perawat, atau ukuran dokter sendiri yang ikut masuk deret (nomor lewat
    // NumberSeriesAllocator, QBE-CODE-006).
    builder.Services.AddScoped<DoctorConsultationVitalSignService>();

    // BE-RWI-114 s.d. BE-RWI-123 — keperawatan rawat inap revision 7 (KEP-V2-2). Pengawasan Harian
    // (cairan, GDS bangsal, observasi, shift, balance), dugaan reaksi obat, MAR milik PharmacyManagement
    // beserta pembentukan dosis terjadwal, dan pelaksanaan sliding scale satu transaksi. Pembentukan
    // dosis terjadwal menyala bawaan; MAR yang dibuka tetap membentuk dosisnya sendiri bila dimatikan.
    builder.Services.AddScoped<DailyMonitoringService>();
    builder.Services.AddScoped<AdverseDrugReactionService>();
    builder.Services.AddScoped<MedicationAdministrationService>();
    builder.Services.AddScoped<SlidingScaleExecutionService>();
    builder.Services.Configure<MedicationDoseSchedulerOptions>(
    builder.Configuration.GetSection("HealthServices:MedicationDoseScheduler"));

    // BE-RWI-041 / CAP-025. Kejadian visite dokter beserta penyedia nomor bisnisnya. Nomor
    // dialokasikan service, tidak pernah oleh controller - QBE-CODE-002.
    builder.Services.AddScoped<PhysicianVisitNumberService>();
    builder.Services.AddScoped<PhysicianVisitService>();

    // Modul Rekam Medis — keutuhan dokumen klinis
    builder.Services.AddScoped<ClinicalDocumentIntegrityService>();
    builder.Services.AddScoped<ClinicalNoteAddendumService>();
    builder.Services.AddScoped<ClinicalNoteAuthorDelegationService>();
    builder.Services.AddScoped<MedicalRecordBackfillService>();
    builder.Services.AddScoped<MedicalRecordAccessAuditService>();
    builder.Services.AddScoped<MedicalRecordAccessReviewService>();
    builder.Services.AddScoped<MedicalRecordTimelineService>();

    // BE-39 / RM-DEC-045, 046. Penilaian kelengkapan berkas per kunjungan. Penutupan klinis hanya
    // menaruh id kunjungan di antrean memori; worker menilainya di luar transaksi penutupan.
    builder.Services.AddScoped<MedicalRecordCompletenessService>();
    builder.Services.AddSingleton<MedicalRecordCompletenessQueue>();
    builder.Services.AddHostedService<MedicalRecordCompletenessQueueWorker>();
    // BE-40 / GAP-ARCH-RM-04. Pemeriksaan berkala kunjungan yang belum lengkap (A4.13).
    builder.Services.AddHostedService<MedicalRecordCompletenessRecheckHostedService>();
    // BE-49 / RM-DEC-101. Indikator ketepatan ringkasan pulang untuk OPPE HR. Pembacanya
    // (IDischargeSummaryTimelinessSource) didaftarkan Rawat Inap pada BE-50; selama belum ada,
    // endpoint menjawab 503 sesuai integration 0.4.0 "Kegagalan".
    builder.Services.AddScoped<DischargeSummaryTimelinessService>();

    // Pembaca sumber berkas rekam medis (INT-RM-10). Satu instance per scope dipakai untuk kedua
    // kontraknya, supaya pembaca dokumen dan pembaca uji kelengkapan tidak berbeda pendapat.
    // BE-22: ringkasan pencatatan berkala ClinicalManagement, milik rekam medis sendiri.
    builder.Services.AddScoped<PeriodicObservationSummaryService>();
    builder.Services.AddScoped<IMedicalRecordDocumentSource>(sp => sp.GetRequiredService<PeriodicObservationSummaryService>());
    // BE-23: Laboratorium, persetujuan pemilik RM-DEC-063.
    builder.Services.AddScoped<LabMedicalRecordDocumentSource>();
    builder.Services.AddScoped<IMedicalRecordDocumentSource>(sp => sp.GetRequiredService<LabMedicalRecordDocumentSource>());
    builder.Services.AddScoped<IMedicalRecordCompletenessProbe>(sp => sp.GetRequiredService<LabMedicalRecordDocumentSource>());
    // BE-24: Radiologi, persetujuan pemilik RM-DEC-064.
    builder.Services.AddScoped<RadMedicalRecordDocumentSource>();
    builder.Services.AddScoped<IMedicalRecordDocumentSource>(sp => sp.GetRequiredService<RadMedicalRecordDocumentSource>());
    builder.Services.AddScoped<IMedicalRecordCompletenessProbe>(sp => sp.GetRequiredService<RadMedicalRecordDocumentSource>());
    // BE-36: MCU, persetujuan pemilik RM-DEC-063.
    builder.Services.AddScoped<McuMedicalRecordDocumentSource>();
    builder.Services.AddScoped<IMedicalRecordDocumentSource>(sp => sp.GetRequiredService<McuMedicalRecordDocumentSource>());
    builder.Services.AddScoped<IMedicalRecordCompletenessProbe>(sp => sp.GetRequiredService<McuMedicalRecordDocumentSource>());
    // BE-30: Rawat Inap, persetujuan pemilik RM-DEC-069.
    builder.Services.AddScoped<InpMedicalRecordDocumentSource>();
    builder.Services.AddScoped<IMedicalRecordDocumentSource>(sp => sp.GetRequiredService<InpMedicalRecordDocumentSource>());
    builder.Services.AddScoped<IMedicalRecordCompletenessProbe>(sp => sp.GetRequiredService<InpMedicalRecordDocumentSource>());
    // BE-50: pembaca indikator ketepatan ringkasan pulang (INT-RM-18), persetujuan pemilik RM-DEC-109.
    builder.Services.AddScoped<InpDischargeSummaryTimelinessSource>();
    builder.Services.AddScoped<IDischargeSummaryTimelinessSource>(sp => sp.GetRequiredService<InpDischargeSummaryTimelinessSource>());
    // BE-35: Farmasi, persetujuan pemilik RM-DEC-075. Tanpa kriteria kelengkapan.
    builder.Services.AddScoped<IMedicalRecordDocumentSource, PhmMedicalRecordDocumentSource>();
    // BE-34: Bank Darah, persetujuan pemilik proses BDRS RM-DEC-074. Tanpa kriteria kelengkapan.
    builder.Services.AddScoped<IMedicalRecordDocumentSource, BbkMedicalRecordDocumentSource>();
    // BE-33: Gizi, persetujuan pemilik RM-DEC-073. Tanpa kriteria kelengkapan, jadi bukan pembaca uji.
    builder.Services.AddScoped<IMedicalRecordDocumentSource, GziMedicalRecordDocumentSource>();
    // BE-32: Hemodialisa, persetujuan pemilik RM-DEC-072.
    builder.Services.AddScoped<HmdMedicalRecordDocumentSource>();
    builder.Services.AddScoped<IMedicalRecordDocumentSource>(sp => sp.GetRequiredService<HmdMedicalRecordDocumentSource>());
    builder.Services.AddScoped<IMedicalRecordCompletenessProbe>(sp => sp.GetRequiredService<HmdMedicalRecordDocumentSource>());
    // BE-31: Kamar Operasi, persetujuan pemilik RM-DEC-071.
    builder.Services.AddScoped<OprMedicalRecordDocumentSource>();
    builder.Services.AddScoped<IMedicalRecordDocumentSource>(sp => sp.GetRequiredService<OprMedicalRecordDocumentSource>());
    builder.Services.AddScoped<IMedicalRecordCompletenessProbe>(sp => sp.GetRequiredService<OprMedicalRecordDocumentSource>());
    // BE-29: IGD, persetujuan pemilik RM-DEC-067.
    builder.Services.AddScoped<EmgMedicalRecordDocumentSource>();
    builder.Services.AddScoped<IMedicalRecordDocumentSource>(sp => sp.GetRequiredService<EmgMedicalRecordDocumentSource>());
    builder.Services.AddScoped<IMedicalRecordCompletenessProbe>(sp => sp.GetRequiredService<EmgMedicalRecordDocumentSource>());

    // Patient Management — rekonsiliasi MRN Pilot RSMMC (BE-PAT-MIG-001), sementara, khusus Staging
    builder.Services.AddSingleton(RsmmcPilotApprovedBatchProfile.Canonical);
    builder.Services.AddScoped<IRsmmcPilotMigrationSource, RsmmcPilotMigrationSource>();
    builder.Services.AddScoped<RsmmcPilotMrnReconciliationService>();

    // Patient Management — allocator nomor pasien normal beserta guard reservasi RSMMC (BE-PAT-MIG-003)
    builder.Services.AddScoped<PatientIdentifierAllocationService>();

    // Patient Management — worker migrasi massal pasien RSMMC (BE-PAT-MIG-002), sementara, khusus Staging
    builder.Services.AddSingleton(RsmmcBulkApprovedBatchProfile.Canonical);
    builder.Services.AddSingleton(RsmmcBulkCanaryManifest.CanaryAV1);
    builder.Services.AddScoped<IRsmmcBulkMigrationStore, RsmmcBulkMigrationStore>();
    builder.Services.AddScoped<RsmmcBulkPatientMigrationService>();

    builder.Services.AddScoped<PrescriptionAggregateService>();
    builder.Services.AddScoped<PrescriptionReviewService>();
    builder.Services.AddScoped<PrescriptionPreparationService>();
    builder.Services.AddScoped<PrescriptionFinalCheckService>();
    builder.Services.AddScoped<PrescriptionFinancialClearanceService>();
    builder.Services.AddScoped<PharmacyDepotRoutingService>();
    // Penahanan stok milik resep — PHA-DEC-066.
    builder.Services.AddScoped<PrescriptionStockReservationService>();
    builder.Services.AddScoped<StockRequestService>();
    builder.Services.AddScoped<DrugStockService>();
    // Transaksi Stock Opname Logistik (FIN-LGS-091); tabelnya menunggu migrasi (BLOCKED_SCHEMA sebelum itu).
    builder.Services.AddScoped<StockOpnameService>();
    builder.Services.AddScoped<DrugUnitConversionResolver>();
    builder.Services.AddScoped<StockTransferService>();
    builder.Services.AddScoped<DrugUsageService>();
    builder.Services.AddScoped<DrugReturnService>();
    builder.Services.AddScoped<DrugReturnBillingHandoffService>();
    builder.Services.AddScoped<PrescriptionLabelService>();
    builder.Services.AddScoped<PrescriptionDispensingService>();
    builder.Services.AddScoped<PrescriptionCopyService>();
    builder.Services.AddScoped<NutritionOrderService>();
    builder.Services.AddScoped<NutritionDietService>();
    builder.Services.AddScoped<NutritionRequirementService>();
    builder.Services.AddScoped<NutritionReportService>();

    // Pencari rumus kebutuhan nutrisi. Didaftarkan singleton karena isinya hanya pemetaan
    // kunci ke kelas perhitungan, dan pada V1 pemetaan itu KOSONG: rumus belum diserahkan
    // pemilik proses (`GIZ-OQ-007` ditunda), sehingga nilai kalkulasi dibiarkan kosong dan
    // ahli gizi mengisi nilai final sendiri.
    builder.Services.AddSingleton<NutritionRequirementCalculator>();
    builder.Services.AddSingleton<OperatingRoomRuleRelaxation>();
    builder.Services.AddScoped<OperatingRoomCaseService>();
    builder.Services.AddScoped<OperatingRoomCredentialResolver>();
    // Buffer dan durasi jadwal operasi dikonfigurasi (OPS-DEC-016), bukan ditanam di kode.
    builder.Services.Configure<OperatingRoomSchedulingOptions>(
    builder.Configuration.GetSection("OperatingRoom:Scheduling"));
    builder.Services.AddScoped<OperatingRoomSchedulingService>();
    builder.Services.AddScoped<OperatingRoomPreparationService>();
    // BE-RWI-176: Catatan Pra-Operasi bangsal berversi (API 11.3).
    builder.Services.AddScoped<OprWardPreOpService>();
    builder.Services.AddScoped<OperatingRoomExecutionService>();
    builder.Services.AddScoped<OperatingRoomRecoveryService>();
    // BE-RWI-177: daftar serah terima pasca operasi per unit tujuan (API 11.5.3).
    builder.Services.AddScoped<OperatingRoomHandoverQueryService>();
    builder.Services.AddScoped<OperatingRoomIntegrationService>();
    // BE-RWI-179: efek kasus OK selesai (order tindakan + komponen biaya ke Billing).
    builder.Services.AddScoped<OperatingRoomCompletionEffects>();
    builder.Services.AddScoped<OperatingRoomMaterialService>();
    builder.Services.AddScoped<OperatingRoomInventoryDispatchService>();
    builder.Services.AddScoped<OperatingRoomStockSourceService>();
    builder.Services.AddScoped<OperatingRoomReportService>();
    // BE-RWI-180: ringkasan operasi baca-saja (empat sumber, satu permission).
    builder.Services.AddScoped<OperatingRoomPostOperativeSummaryQuery>();

    // Instalasi Gawat Darurat (IGD). Tanpa pendaftaran ini seluruh controller IGD gagal
    // dibuat oleh dependency injection, sehingga endpoint-nya membalas 500 sebelum kode
    // modul sempat dijalankan. Pola mengikuti service lain: kelas konkret, tanpa interface.
    builder.Services.AddScoped<EmergencyDocumentNumberService>();
    builder.Services.AddScoped<EmergencyRealtimeService>();
    builder.Services.AddScoped<EmergencyVisitService>();
    builder.Services.AddScoped<EmergencyTriageService>();
    builder.Services.AddScoped<EmergencyResuscitationService>();
    builder.Services.AddScoped<EmergencyObservationService>();
    builder.Services.AddScoped<EmergencyDispositionService>();
    builder.Services.AddScoped<EmergencyDepartureService>();
    builder.Services.AddScoped<EmergencyUnitAuthorityService>();
    builder.Services.AddScoped<EmergencyDoctorAssignmentService>();
    builder.Services.AddScoped<EmergencySettingService>();
    builder.Services.AddScoped<EmergencyPreArrivalAmbulanceBillingService>();
    builder.Services.AddScoped<EmergencyPreArrivalReservationService>();

    // Rawat Inap. Tanpa pendaftaran ini seluruh controller Rawat Inap gagal dibuat oleh
    // dependency injection, sehingga endpoint-nya membalas 500 sebelum kode modul sempat
    // dijalankan. Pola mengikuti service lain: kelas konkret, tanpa interface.
    //
    // Urutan pendaftaran tidak menentukan urutan pembentukan — container yang menyusunnya
    // sendiri — tetapi ditulis dari yang paling tidak bergantung supaya rantainya terbaca:
    // InpSettingService dibaca hampir seluruh service lain, dan InpEpisodeNumberService
    // mengambil awalan nomor episode darinya.
    builder.Services.AddScoped<InpSettingService>();
    builder.Services.AddScoped<InpEpisodeNumberService>();
    builder.Services.AddScoped<InpBedOccupancyService>();
    builder.Services.AddScoped<InpBedRealtimeService>();
    builder.Services.AddSingleton<Microsoft.Extensions.Options.IValidateOptions<QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Options.BedManagementOptions>, QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Options.BedManagementOptionsValidator>();
    builder.Services.AddOptions<QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Options.BedManagementOptions>().Bind(builder.Configuration.GetSection("BedManagement")).ValidateOnStart();
    builder.Services.AddScoped<InpBedAccessService>();
    builder.Services.AddScoped<InpBedMutationCoordinator>();
    builder.Services.AddScoped<InpBedManagementQueryService>();
    builder.Services.AddScoped<InpBedClassComparisonService>();
    // Proyeksi denah satu lantai untuk Monitoring dan Pilih Bed (BE-RWI-238, BE-RWI-239).
    builder.Services.AddScoped<InpFloorPlanQueryService>();
    builder.Services.AddScoped<InpBedReadinessService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.MasterData.Services.BedMutationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.MasterData.Services.BedMasterWriteService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.MasterData.Services.RoomMasterWriteService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.MasterData.Services.ServiceUnitMasterWriteService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.MasterData.Services.PatientClassMasterWriteService>();
    // Integrasi Denah ↔ Bed Management: susunan lantai/aktivasi ruang cadangan (BE-RWI-236) dan importer denah (BE-RWI-237).
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.MasterData.Services.FloorPlanLayoutService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.MasterData.Services.FloorPlanImportService>();
    builder.Services.AddScoped<InpBedOperationFilter>();
    builder.Services.AddScoped<InpEpisodeService>();
    builder.Services.AddScoped<InpatientNewbornBirthEventConsumerService>();
    builder.Services.AddScoped<InpDischargeService>();
    builder.Services.AddScoped<CliWsdObservationService>();
    builder.Services.AddScoped<InpDietOrderAdapter>();
    builder.Services.AddScoped<NosocomialRecordNumberService>();
    builder.Services.AddScoped<CliSurgicalSiteSurveillanceService>();
    builder.Services.AddScoped<CliTransfusionMonitoringService>();
    builder.Services.AddScoped<CliTransfusionReactionDeliveryService>();
    builder.Services.AddScoped<BbkTransfusionReactionNoticeService>();
    builder.Services.AddHostedService<CliSurgicalSiteSurveillanceWorker>();
    builder.Services.AddHostedService<CliTransfusionReactionNoticeWorker>();
    builder.Services.AddScoped<InpCensusQueryService>();

    // BE-RWI-071 & BE-RWI-072 — Adapter posisi deposit dan tagihan episode dari Billing
    builder.Services.AddScoped<IInpBillingDepositAdapter, InpBillingDepositAdapter>();
    builder.Services.AddScoped<InpBillingDepositAdapter>();

    // BE-RWI-154 — satu-satunya pembaca status kasir untuk Rawat Inap (INT-RWF-02/03) dan
    // koreksi salah catat penempatan yang memakainya sebagai gerbang status invoice.
    builder.Services.AddScoped<IInpBillingClearanceAdapter, InpBillingClearanceAdapter>();
    builder.Services.AddScoped<InpPlacementCorrectionService>();
    // BE-RWI-175: pemesanan ruang bedah dari bangsal; memanggil OperatingRoomCaseService dalam proses.
    builder.Services.AddScoped<InpSurgeryBookingAdapter>();
    // BE-RWI-177: satu-satunya bacaan lokasi bed pasien untuk Kamar Operasi (INV-RWF-28).
    builder.Services.AddScoped<InpPatientLocationQuery>();
    // BE-RWI-181: permintaan admisi dari kamar pulih (dipanggil OK dan admisi).
    builder.Services.AddScoped<InpAdmissionReferralService>();
    // BE-RWI-206 & BE-RWI-207: antrean dan eksekusi admisi transfer pasien IGD dan Poliklinik.
    builder.Services.AddScoped<InpAdmissionTransferService>();
    // BE-RWI-184 (P2): laporan transfer ruangan dari linimasa penempatan bed.
    builder.Services.AddScoped<InpRoomTransferReportService>();

    // BE-RWI-187 s.d. BE-RWI-189 — service baca milik modul pemilik untuk Workspace PPRI
    // (RWI-DEC-264, disetujui RWI-DEC-266). Hanya membaca dan tidak membuka endpoint baru.
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Services.PatientProfileQueryService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Services.NewbornPatientRegistrationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Services.HospitalSiteProfileQueryService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Services.IJobDescriptionService, QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Services.JobDescriptionService>();
    builder.Services.AddScoped<PatientAllergyQueryService>();

    // BE-RWI-193 s.d. BE-RWI-202 — Workspace PPRI. InpAdmissionSourceReader satu-satunya pintu
    // baca ke modul lain (INV-RWA-14); InpEpisodeService memakai evaluator kelengkapan untuk
    // peringatan Detail Episode, sementara tidak satu pun service di bawah ini memakai balik
    // InpEpisodeService, sehingga tidak ada dependency melingkar.
    builder.Services.AddScoped<InpAdmissionWriteGuard>();
    builder.Services.AddScoped<InpAdmissionSourceReader>();
    builder.Services.AddScoped<InpAdmissionSnapshotBuilder>();
    builder.Services.AddScoped<InpAdmissionCompletenessEvaluator>();
    builder.Services.AddScoped<InpAdmissionPrefillService>();
    builder.Services.AddScoped<InpAdmissionDocumentService>();
    builder.Services.AddScoped<InpAdmissionSignatureService>();
    builder.Services.AddScoped<InpAdmissionPrintService>();
    builder.Services.AddScoped<InpAdmissionWorkspaceQueryService>();
    builder.Services.AddScoped<InpatientAdmissionConsentService>();

    // BE-RWI-086 — penyusun usulan isian resume pulang. Hanya membaca, tidak pernah
    // menyimpan, dan tidak dipakai service Rawat Inap lain; ia dipanggil langsung controller.
    builder.Services.AddScoped<InpDischargeSummaryPrefillService>();

    // BE-RWI-127 s.d. BE-RWI-134 (INP-S22) — Integrasi Rawat Inap ↔ Kasir / Billing.
    // Layanan outbox transaksional, background worker polling outbox, kueri status kasir bangsal,
    // dan gerbang clearance pemulangan / auto-reblock / supervisor override.
    builder.Services.AddScoped<IInpIntegrationOutboxService, InpIntegrationOutboxService>();
    builder.Services.AddScoped<InpIntegrationOutboxService>();
    builder.Services.AddScoped<InpIntegrationReplayService>();
    // BE-RWI-151 / kontrak integrasi-billing 1.1.0 bagian 9.11: masa sewa pemrosesan, ukuran
    // batch, dan batas coba ulang worker outbox dapat diubah lewat konfigurasi tanpa rilis kode.
    builder.Services.Configure<QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Options.InpatientIntegrationOutboxOptions>(
        builder.Configuration.GetSection(
            QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Options.InpatientIntegrationOutboxOptions.SectionName));
    builder.Services.AddScoped<IInpatientBillingQueryService, InpatientBillingQueryService>();
    builder.Services.AddScoped<InpatientBillingQueryService>();

    // Master data Rawat Inap. Dipakai dua controller pada layar admin, bukan oleh service
    // Rawat Inap. Keduanya memegang seluruh pembacaan dan perubahan tabel masternya supaya
    // controller tidak menyentuh ApplicationDbContext langsung.
    builder.Services.AddScoped<InpatientSettingService>();
    builder.Services.AddScoped<InpatientClearanceItemService>();

    // Pembuatan data induk obat, termasuk pendaftaran obat bawaan pasien. Service ini menjaga
    // validasi dan persistence tetap di luar controller serta memakai NumberSeriesAllocator
    // untuk kode DRG-RSMMC yang atomik dan durabel.
    builder.Services.AddScoped<DrugRegistrationService>();
    builder.Services.AddScoped<InsuranceTariffCodeService>();

    // Kode display antrian QDD-RSMMC dialokasikan service ini lewat NumberSeriesAllocator,
    // bukan oleh QueueDisplayDeviceController (QBE-CODE-002/006).
    builder.Services.AddScoped<QueueDisplayDeviceCodeService>();

    // PBJ-BP-001, BE-PBJ-VD-007 (PBJ-DEC-060): satu-satunya penulis status blokir supplier, dipanggil penerapan
    // keputusan usulan blokir/buka blokir Pengadaan dalam transaksinya.
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Administrator.MasterData.Services.SupplierProcurementStatusService>();

    // Master keperluan akses rekam medis. Selama tabelnya kosong, pembukaan berkas pasien di
    // luar rawatan pengguna selalu ditolak — service ini yang memberi unit rekam medis cara
    // mengisinya tanpa meminta perubahan kode.
    builder.Services.AddScoped<MedicalRecordAccessPurposeService>();
    // Master Data Farmasi & Lokasi Persediaan (requirement analis 2026-12-01).
    builder.Services.AddScoped<InventoryLocationService>();
    builder.Services.AddScoped<GenericService>();
    builder.Services.AddScoped<CategoryTypeService>();
    // Barang medis & barang umum: tabel terpisah dari obat (permintaan analis 2026-12-04).
    builder.Services.AddScoped<LogisticItemService<QuilvianSystemBackend.Areas.HealthServices.MasterData.Models.MstMedicalItem>>();
    builder.Services.AddScoped<LogisticItemService<QuilvianSystemBackend.Areas.HealthServices.MasterData.Models.MstGeneralItem>>();
    builder.Services.AddScoped<LogisticItemCategoryService<QuilvianSystemBackend.Areas.HealthServices.MasterData.Models.MstMedicalItemCategory>>();
    builder.Services.AddScoped<LogisticItemCategoryService<QuilvianSystemBackend.Areas.HealthServices.MasterData.Models.MstGeneralItemCategory>>();
    builder.Services.AddScoped<ManufacturerService>();
    // Master Unit Cost (Tarif UC per tindakan/pelayanan beserta komponennya). Kode UC-RSMMC dari NumberSeriesAllocator (QBE-CODE-006).
    builder.Services.AddScoped<UnitCostTariffService>();
    // Harga tarif tindakan terhadap Unit Cost: Unit Cost + persentase keuntungan = tarif minimum (dipakai TariffController).
    builder.Services.AddScoped<TariffPricingService>();
    builder.Services.AddScoped<DosageFormService>();
    builder.Services.AddScoped<CompoundingInstructionService>();
    builder.Services.AddScoped<MedicationRouteService>();

    // BE-37 / RM-DEC-045. Master profil dokumen wajib kelengkapan berkas rekam medis.
    builder.Services.AddScoped<MedicalRecordCompletenessProfileService>();

    // BE-RWI-055 / FR-KEP-010. Master batas waktu pengkajian beserta pemilihan kebijakan
    // yang berlaku saat pengkajian dibuat. Dipakai layar master dan jalur pembuatan
    // pengkajian; selama masternya kosong tidak satu pun pengkajian dinyatakan terlambat.
    builder.Services.AddScoped<ClinicalAssessmentPolicyService>();

    // Master data 3S asuhan keperawatan: Standar Diagnosis (SDKI), Luaran (SLKI), dan Intervensi (SIKI).
    // Menutup keputusan terbuka OQ-RI-011.
    builder.Services.AddScoped<NursingDiagnosisService>();
    builder.Services.AddScoped<DailyNursingActionService>();

    // Daftar pilihan data induk perujuk — baca saja. Tanpa ini, layar pendaftaran rujukan luar
    // tidak punya sumber pilihan dan petugas terpaksa mengetik nama, yang justru dilarang
    // LAB-DEC-035.
    builder.Services.AddScoped<ReferralMasterDataService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Services.EncounterReferralService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Services.ReferralDocumentStorageService>();
    // rawat-jalan RJ-REG-REV-BE-007: General Consent pendaftaran Rawat Jalan pasien baru.
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Services.OutpatientGeneralConsentService>();

    // Pemeriksaan golongan darah Bank Darah — sumber sah golongan darah pasien (DEC-BD-015),
    // bukan MstPatient.BloodType. Service ini memegang deteksi perbedaan hasil (BD-XINV-04)
    // dan penyelesaiannya lewat pemeriksaan ulang (DEC-BD-031); keduanya dijaga dua butir hak
    // akses yang berbeda pada controller, bukan oleh pemeriksaan peran di dalam kode.
    builder.Services.AddScoped<BbkBloodGroupExamService>();
    builder.Services.AddScoped<BbkEncounterStatusReader>();
    builder.Services.AddScoped<BbkBloodOrderService>();
    builder.Services.AddScoped<BbkProviderRequestService>();
    builder.Services.AddScoped<BbkBloodUnitService>();
    builder.Services.AddScoped<BbkBloodBankProcedureService>();

    // Master data Bank Darah: katalog komponen darah, lokasi penyimpanan, dan daftar alasan
    // terkendali. Ketiganya di-inject langsung oleh controller master masing-masing, sehingga
    // tanpa registrasi ini controller-nya gagal diaktifkan dan setiap action-nya menjawab 500 —
    // termasuk jalur yang menyuplai gerbang alokasi BE-BD-006 (VAL-BD-016, VAL-BD-063/064).
    builder.Services.AddScoped<BloodComponentService>();
    builder.Services.AddScoped<BloodStorageLocationService>();
    builder.Services.AddScoped<BloodBankReasonService>();

    // BE-RWI-173: master butir persiapan bedah (Catatan Pra-Operasi bangsal, API 11.4).
    builder.Services.AddScoped<SurgicalPreparationItemService>();

    // HMD-BP-001, BE-HMD-03. Sepuluh service modul Hemodialisa, tanpa interface mengikuti pola
    // modul terdekat. Seluruh controller Hemodialisa menyerahkan CRUD dan orkestrasinya ke sini
    // dan tidak pernah menyentuh ApplicationDbContext langsung (QBE-SVC-001). Penyerahan ke Billing
    // sengaja service tersendiri karena ia dijalankan di luar transaksi pengesahan.
    builder.Services.AddScoped<HmdOrderService>();
    builder.Services.AddScoped<HmdEpisodeService>();
    builder.Services.AddScoped<HmdPrescriptionService>();
    builder.Services.AddScoped<HmdScheduleService>();
    builder.Services.AddScoped<HmdSessionService>();
    builder.Services.AddScoped<HmdSessionFinalizationService>();
    builder.Services.AddScoped<HmdBillingHandoffService>();
    builder.Services.AddScoped<HmdUnitReadinessService>();
    builder.Services.AddScoped<HmdResourceService>();
    builder.Services.AddScoped<HmdCompetencyGateService>();

    // RHB-BP-001. Service modul Rehab Medik, tanpa interface mengikuti pola modul terdekat
    // (Hemodialisa). Controller Rehab menyerahkan CRUD dan orkestrasinya ke sini dan tidak pernah
    // menyentuh ApplicationDbContext langsung (QBE-SVC-001).
    // BE-RHB-004: pintu tunggal dokumen klinis rehab ke mesin keutuhan Rekam Medis.
    builder.Services.AddScoped<RhbDocumentIntegrityGateway>();
    // BE-RHB-005: konfigurasi layanan rehab (disiplin, profesi, tindakan, instrumen).
    builder.Services.AddScoped<RhbConfigurationService>();
    // BE-RHB-006: pilihan form rehab dan kewenangan profesi per disiplin.
    builder.Services.AddScoped<RhbLookupService>();
    builder.Services.AddScoped<RhbProfessionAuthority>();
    // BE-RHB-007: permintaan rehab, disposisi, dan pembukaan episode.
    builder.Services.AddScoped<RhbEpisodeService>();
    builder.Services.AddScoped<RhbRequestService>();
    builder.Services.AddScoped<RhbAssessmentService>();
    builder.Services.AddScoped<RhbEducationService>();
    builder.Services.AddScoped<RhbGoalService>();
    builder.Services.AddScoped<RhbProgramService>();
    builder.Services.AddScoped<RhbSessionService>();
    // BE-RHB-013: handoff billing sesi (TrxPatientProcedure + fakta charge), persetujuan RHB-OQ-015.
    builder.Services.AddScoped<RhbBillingHandoffService>();
    builder.Services.AddScoped<RhbMeasurementRules>();
    builder.Services.AddScoped<RhbProgressReviewService>();
    builder.Services.AddScoped<RhbDischargeService>();
    // BE-RHB-015: pembaca dokumen final Rehab Medik (jenis 47-52) untuk berkas RM, persetujuan pemilik RM RHB-DEC-019 / RHB-OQ-012.
    builder.Services.AddScoped<RhbMedicalRecordDocumentSource>();
    builder.Services.AddScoped<IMedicalRecordDocumentSource>(sp => sp.GetRequiredService<RhbMedicalRecordDocumentSource>());
    // RM BE-45: probe kelengkapan poli Rehabilitasi Medik (RM-DEC-087), persetujuan pemilik Rehab Medik RM-DEC-090.
    builder.Services.AddScoped<IMedicalRecordCompletenessProbe>(sp => sp.GetRequiredService<RhbMedicalRecordDocumentSource>());

    // PBJ-BP-001 — Pengadaan Barang & Jasa (prefix Prc, PBJ-DEC-035). Seluruh service modul ini
    // didaftarkan di ProcurementManagementServiceCollectionExtensions.
    builder.Services.AddProcurementManagement();

    // OPT-BP-001, BE-OPT-004. Nomor dokumen Optik (OPT-EXM/RX/ORD/CLM-RSMMC-) lewat NumberSeriesAllocator
    // (QBE-CODE-006) dan pembaca izin praktik per tanggal kalender WIB (OPT-DEC-012).
    builder.Services.AddScoped<OptNumberService>();
    builder.Services.AddScoped<OptPractitionerLicenseReader>();
    // BE-OPT-005. Data referensi Optik: metadata, katalog + stok depo Optik, profil barang, pengaturan.
    builder.Services.AddScoped<OptReferenceDataService>();
    // BE-OPT-010. Kunjungan Optik lewat EncounterIntakeService (Registrasi tetap pemilik kunjungan).
    builder.Services.AddScoped<OptVisitService>();
    builder.Services.AddScoped<OptPractitionerGuard>();
    // BE-OPT-031: tarif pemeriksaan refraksi sekali saat final lewat ClinicalMilestoneFactProducer.
    builder.Services.AddScoped<OptBillingGateway>();
    builder.Services.AddScoped<OptRefractionExamService>();
    builder.Services.AddScoped<OptPrescriptionService>();
    // BE-OPT-033: potong/kembali stok pesanan Optik lewat DrugStockService (jenis dokumen OpticalOrder, OPT-DEC-054/060).
    builder.Services.AddScoped<OptStockGateway>();
    // BE-OPT-032: pesanan Optik (draf, tagihkan per barang, batal awal) dan pembaca status bayar dari Billing.
    builder.Services.AddScoped<OptOrderPaymentGate>();
    builder.Services.AddScoped<OptOrderService>();
    // BE-OPT-050: keluhan garansi dan remake tanpa tagihan.
    builder.Services.AddScoped<OptWarrantyClaimService>();
    // BE-OPT-052: empat laporan Optik (baca-saja).
    builder.Services.AddScoped<OptReportService>();
    // BE-OPT-013: pembaca Rekam Medis Optik (pemeriksaan refraksi + resep), persetujuan pemilik OPT-APR-007. Tanpa kriteria kelengkapan.
    builder.Services.AddScoped<IMedicalRecordDocumentSource, OptMedicalRecordDocumentSource>();

    // MCU-BP-001, BE-MCU-004. Nomor order MCU-RSMMC- dan nomor impor MCU-IMP- lewat
    // NumberSeriesAllocator (QBE-CODE-006), bukan MAX + 1 seperti Lab/Rad.
    builder.Services.AddScoped<McuOrderNumberService>();
    builder.Services.AddScoped<McuPackageService>();
    builder.Services.AddScoped<McuReferenceDataService>();
    builder.Services.AddScoped<McuScheduleService>();
    builder.Services.AddScoped<McuOrderQueryService>();
    builder.Services.AddScoped<McuBookingService>();
    builder.Services.AddScoped<McuNoShowService>();
    builder.Services.AddScoped<McuCheckInService>();
    builder.Services.AddScoped<McuExaminationService>();
    builder.Services.AddScoped<McuResumeService>();
    builder.Services.AddScoped<McuDeliveryService>();

    builder.Services.AddScoped<NvwDisplayDeviceService>();
    builder.Services.AddScoped<NvwVitalSignIntervalService>();
    builder.Services.AddScoped<NvwDeviceContextService>();
    builder.Services.AddScoped<NvwFloorBoardQueryService>();
    builder.Services.AddScoped<NvwRealtimeService>();
    builder.Services.AddScoped<NvwBedTabletService>();
    builder.Services.AddScoped<NvwPatientCallWaitThresholdService>();
    builder.Services.AddScoped<NvwPatientCallQueryService>();
    builder.Services.AddScoped<NvwBedTabletContextService>();
    builder.Services.AddScoped<NvwPatientCallService>();
    builder.Services.AddScoped<NvwPatientCallReconciliationService>();

    builder.Services.AddAssetManagement(builder.Configuration);
    // crm-membership revisi 2, BE-CRM-101: modul CRM di Corporate, kosong-awal sampai BE-CRM-102.
    builder.Services.AddCustomerRelationshipManagement(builder.Configuration);

    // Alokator nomor bisnis bersama milik Platform. Satu-satunya cara sah menerbitkan nomor
    // bisnis pada kode baru (QBE-CODE-006). Ia membuka koneksi sendiri lewat IDbContextFactory,
    // sehingga pencacahnya bertahan walau transaksi bisnis pemanggil dibatalkan (DEC-PLT-008).
    builder.Services.AddScoped<NumberSeriesAllocator>();

    // Pembaca keadaan deret untuk layar pemantauan administrator (PLT-BE-005). Sengaja terpisah
    // dari alokator: service ini hanya membaca dan tidak pernah memanggil SaveChanges, sehingga
    // jalur layar tidak pernah menjadi jalan masuk untuk menyunting pencacah (INV-PLT-001).
    builder.Services.AddScoped<NumberSeriesQueryService>();

    // Pemantau pelampauan target respons triage. Mengikuti pola lima hosted service pada
    // modul Human Resource; frekuensinya dikonfigurasi, bukan ditanam di kode.
    builder.Services.Configure<EmergencyTriageSlaMonitorOptions>(
        builder.Configuration.GetSection("HealthServices:EmergencyTriageSlaMonitor"));

    builder.Services.AddScoped<HumanResourceContextService>();
    builder.Services.AddScoped<EmployeeProfileChangeService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.WorkforceCoreCrossEmployeeQueryService>();
    // Workforce Core - kelengkapan dan impor data penggajian (penetapan gaji utama dan rekening payroll) yang dikelola HRD.
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.WorkforcePayrollDataService>();
    // Workforce Core - daftar baca penempatan sementara lintas pegawai dalam cakupan unit (BE-HRD-359, HRD-DEC-251).
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.TemporaryAssignmentQueryService>();
    // Workforce Core - Unified SK Kepegawaian, Employee 360, & Initial Batch Placement (BE-HRD-024..027)
    builder.Services.AddScoped<IHrdPersonnelActionOrderService, HrdPersonnelActionOrderService>();
    builder.Services.AddScoped<IHrdEmployee360Service, HrdEmployee360Service>();
    builder.Services.AddScoped<IHrdWorkforceDashboardService, HrdWorkforceDashboardService>(); // Paket B BE-HRD-458: Dashboard SDM
    builder.Services.AddScoped<HrdWorkforceDataReadinessService>(); // PLANNING_KESIAPAN_DATA_PEGAWAI: Kesiapan Data Pegawai
    builder.Services.AddScoped<WorkforcePlacementCompletionService>(); // PLANNING_PELENGKAPAN_DATA_SELURUH_PEGAWAI: Lengkapi RS & Unit
    builder.Services.AddScoped<IHrdInitialPlacementBatchService, HrdInitialPlacementBatchService>();
    // MSL-13 (register-masalah-hr.md, 18 Nov 2026): worker penjadwal SDM hanya berjalan pada Runtime:Role All/Worker.
    // Pada Blue-Green (BLUE/GREEN = Web, satu container Worker) pendaftaran tanpa gerbang membuat setiap worker berjalan tiga kali.
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Workers.PersonnelActionOrderScheduledApplyWorker>();
    builder.Services.AddScoped<WorkflowService>();
    builder.Services.AddScoped<
        QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Services.IWorkflowCategoryService,
        QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Services.WorkflowCategoryService>();
    builder.Services.AddScoped<WorkflowFileStorageService>();
    builder.Services.AddScoped<WorkflowCommentService>();
    builder.Services.AddScoped<WorkflowAttachmentService>();
    builder.Services.AddScoped<ApprovalDelegationService>();
    builder.Services.AddScoped<ApprovalInboxService>();
    builder.Services.AddScoped<WorkflowReferenceLifecycleService>();
    builder.Services.AddScoped<EmployeeProfileChangeWorkflowIntegrationService>();

    // BE-HRD-030: Layanan Integrasi Persetujuan Workflow S-D1 Perencanaan Tenaga Kerja
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdWorkforcePlanningWorkflowIntegrationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdWorkforcePlanningWorkflowIntegrationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdWorkforcePlanningWorkflowIntegrationService>();

    // BE-HRD-031: Pengaturan Kebijakan Perencanaan Tenaga Kerja Rumah Sakit
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdWorkforcePlanningSettingService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdWorkforcePlanningSettingService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdWorkforcePlanningSettingService>();

    // BE-HRD-032: Buku Formasi Berversi dan Penulis Tunggal Formasi
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdPositionFormationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdPositionFormationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdPositionFormationService>();

    // BE-HRD-033: Batch Formasi Awal dan Penerap Keputusan T10
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdInitialFormationBatchService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdInitialFormationBatchService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdInitialFormationBatchService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IWorkforcePlanningDecisionApplier, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdInitialFormationBatchDecisionApplier>();

    // BE-HRD-034: Isian Angka Beban Manual
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdStaffingWorkloadService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdStaffingWorkloadService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdStaffingWorkloadService>();

    // BE-HRD-035: Standar Kebutuhan Tenaga, Angka Rekomendasi, dan Pengesahan T9
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdStaffingRecommendationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdStaffingRecommendationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdStaffingRecommendationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdStaffingStandardService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdStaffingStandardService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdStaffingStandardService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IWorkforcePlanningDecisionApplier, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdStaffingStandardDecisionApplier>();

    // BE-HRD-036: Scheduler Perencanaan dan Aktivasi Standar pada Tanggal Berlaku
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdWorkforcePlanningSchedulerService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdWorkforcePlanningSchedulerService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdWorkforcePlanningSchedulerService>();

    // BE-HRD-037: Gap Tenaga Langsung per Unit x Jabatan
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdStaffingGapCalculationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdStaffingGapCalculationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdStaffingGapCalculationService>();

    // BE-HRD-038: Estimasi Biaya dari Gaji Tengah Grade dan Penyamaran Biaya
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdWorkforcePlanningCostService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdWorkforcePlanningCostService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdWorkforcePlanningCostService>();

    // BE-HRD-039: Potret Gap Pengajuan dan API Baca Potret
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdStaffingGapSnapshotService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdStaffingGapSnapshotService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdStaffingGapSnapshotService>();

    // BE-HRD-040: Permintaan Headcount: Draf, Kursi, Sisa Kursi, Pengajuan, Tarik Kembali, Koreksi Finance
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdHeadcountRequestService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdHeadcountRequestService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdHeadcountRequestService>();

    // BE-HRD-041: Keputusan Akhir T11/T12 Permintaan Headcount
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IWorkforcePlanningDecisionApplier, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdHeadcountRequestDecisionApplier>();

    // BE-HRD-044: Penerap Keputusan T13 Pembatalan Kursi
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IWorkforcePlanningDecisionApplier, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdHeadcountCancellationDecisionApplier>();

    // BE-HRD-047: Penerap Keputusan T10 Rencana Formasi dan Addendum
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IWorkforcePlanningDecisionApplier, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdManpowerPlanDecisionApplier>();

    // BE-HRD-042: Antrean Recruiter dan Perubahan Rencana Pemenuhan
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdRecruitmentQueueService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdRecruitmentQueueService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdRecruitmentQueueService>();

    // BE-HRD-043: Tautan Pemenuhan Kursi dan Langkah Harian Scheduler Permintaan
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdHeadcountFulfilmentService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdHeadcountFulfilmentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdHeadcountFulfilmentService>();

    // BE-HRD-046: Rencana Tahunan dan Addendum: Draf, Hitung Ulang, Pengajuan T10, Koreksi Finance
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.IHrdManpowerPlanService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdManpowerPlanService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdManpowerPlanService>();

    // Slice S-D2: Rekrutmen & Hiring (RecruitmentManagement) - MVP-11
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.IJobRequisitionService, QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.JobRequisitionService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.JobRequisitionService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.IJobVacancyService, QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.JobVacancyService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.JobVacancyService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.ICandidateService, QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.CandidateService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.CandidateService>();

    // Slice S-D2: Rekrutmen & Hiring (RecruitmentManagement) - MVP-12
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.ICandidateScreeningService, QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.CandidateScreeningService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.CandidateScreeningService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.ICandidateEvaluationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.CandidateEvaluationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.CandidateEvaluationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.IJobOfferService, QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.JobOfferService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.JobOfferService>();

    // Slice S-D2: Rekrutmen & Hiring (RecruitmentManagement) - MVP-13
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.IJobOfferApprovalService, QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.JobOfferApprovalService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.JobOfferApprovalService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.IMcuClearanceService, QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.McuClearanceService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.McuClearanceService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.ITalentPoolService, QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.TalentPoolService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.TalentPoolService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.IHiringHandoffService, QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.HiringHandoffService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.HiringHandoffService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.IRecruitmentJourneyService, QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.RecruitmentJourneyService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services.RecruitmentJourneyService>();

    // Slice S-C4-ONB: Onboarding & Manajemen Siklus Kontrak Pegawai (MVP-14)
    // BE-HRD-065: Sinkronisasi 5 Isian Kepegawaian & Penulisan Kontrak Satu Pintu
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Services.IEmployeeEmploymentRecordService, QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Services.EmployeeEmploymentRecordService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Services.EmployeeEmploymentRecordService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Services.IWorkforceIdentityResolverService, QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Services.WorkforceIdentityResolverService>();
    // BE-HRD-401: penjaga reaktivasi purnatugas dan kunci akun skorsing pada Data Induk.
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Services.IWorkforceLifecycleGuardService, QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Services.WorkforceLifecycleGuardService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Services.WorkforceIdentityResolverService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.IWfpContractHistoryWriteService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.WfpContractHistoryWriteService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.WfpContractHistoryWriteService>();

    // BE-HRD-066: Pembuatan Akun Pengguna Pegawai Tersentral
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.IEmployeeUserAccountService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.EmployeeUserAccountService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.EmployeeUserAccountService>();

    // BE-HRD-067: Penempatan & Gaji Awal Pegawai Baru
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.IWfpNewHireAssignmentService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.WfpNewHireAssignmentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.WfpNewHireAssignmentService>();

    // BE-HRD-068: Integrasi Alur Persetujuan Modul 09 T15-T18
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdEmploymentLifecycleWorkflowIntegrationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentLifecycleWorkflowIntegrationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentLifecycleWorkflowIntegrationService>();

    // BE-HRD-069: Number Series, Attachment & Pengaturan Siklus Kepegawaian
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdNumberSeriesService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdNumberSeriesService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdNumberSeriesService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdLifecycleAttachmentService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdLifecycleAttachmentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdLifecycleAttachmentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdEmploymentLifecycleSettingService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentLifecycleSettingService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentLifecycleSettingService>();

    // BE-HRD-070: Template Onboarding Tiga Lapis
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdOnboardingTemplateService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdOnboardingTemplateService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdOnboardingTemplateService>();

    // BE-HRD-071: Masa Percobaan dari Jenis Kontrak
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdProbationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdProbationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdProbationService>();

    // FIN-HRD-08-BE-001: Layanan Kebijakan Hukum PKWT Berversi UU 27/2026
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdFixedTermPolicyService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdFixedTermPolicyService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdFixedTermPolicyService>();

    // BE-HRD-072: Kontrak Pertama Draf, Cetak, dan Tanda Tangan
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdEmploymentContractService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentContractService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentContractService>();

    // BE-HRD-074: Kasus Onboarding dari Serah Terima
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdOnboardingCaseService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdOnboardingCaseService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdOnboardingCaseService>();
    // PLANNING_PEGAWAI_OTOMATIS_DARI_ONBOARDING: data master pegawai + sinkronisasi data rekrutmen saat hadir hari pertama
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IRecruitmentDataSyncService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.RecruitmentDataSyncService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IOnboardingEmployeeMasterService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.OnboardingEmployeeMasterService>();

    // BE-HRD-073: Pendampingan Klinis
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdClinicalPreceptorshipService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdClinicalPreceptorshipService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdClinicalPreceptorshipService>();

    // BE-HRD-077: Permintaan Akun dan Akses Kerja
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdOnboardingAccessService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdOnboardingAccessService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdOnboardingAccessService>();

    // BE-HRD-082: Batch Data Awal Kontrak T18
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdInitialContractBatchService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdInitialContractBatchService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdInitialContractBatchService>();

    // BE-HRD-083: Scheduler Harian Siklus Kontrak dan Butir Otomatis
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.ISeparationClosureService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.SeparationClosureService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdEmploymentLifecycleSchedulerService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentLifecycleSchedulerService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentLifecycleSchedulerService>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentLifecycleSchedulerHostedService>();

    // BE-HRD-084: Kesiapan Penjadwalan & Lifecycle Worklist
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdEmploymentReadinessReadService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentReadinessReadService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentReadinessReadService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IHrdLifecycleWorklistService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdLifecycleWorklistService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdLifecycleWorklistService>();

    builder.Services.AddScoped<ScheduleChangeService>();
    builder.Services.AddScoped<ScheduleChangeWorkflowLifecycleService>();
    builder.Services.AddScoped<ScheduleChangeWorkflowIntegrationService>();
    builder.Services.AddScoped<ShiftSwapService>();
    builder.Services.AddScoped<ShiftSwapWorkflowLifecycleService>();
    builder.Services.AddScoped<ShiftSwapWorkflowIntegrationService>();

    // BE-HRD-009: Engine Roster Shift 24/7, Penggantian Shift & Penugasan Siaga On-Call
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.ISchedulingSettingService, QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.SchedulingSettingService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.SchedulingSettingService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.IRosterValidationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.RosterValidationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.RosterValidationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services.HrdUnitScopeService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.RosterPeriodService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.ShiftReplacementService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.ShiftAssignmentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.ShiftRevisionRecorder>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.TemporaryPlacementRosterImpactService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.OnCallAssignmentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.OnCallCallService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.OnCallCompensationHandoffService>();

    builder.Services.AddScoped<ResignationRequestService>();
    builder.Services.AddScoped<ResignationWorkflowLifecycleService>();
    builder.Services.AddScoped<ResignationWorkflowIntegrationService>();
    builder.Services.AddScoped<ResignationLifecycleHandoffService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.RetirementService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.OffboardingHandoverService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.IOffboardingTemplateService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.OffboardingTemplateService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.OffboardingTemplateService>();
    // BE-FIN-112: Administrasi Exit Clearance HR & penegakan gerbang bebas tanggungan Finance.
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.ExitClearanceService>();

    // BE-FIN-103 (FIN-API-1.10 R.1, R.2): enrollment dan tanggungan benefit pegawai.
    // Resolver pemilik benefit berbasis WorkforceProfileId (karyawan dan dokter tetap); dipakai Enrollment,
    // Eligibility, Registrasi, Billing, dan Finance.
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.WorkforceBenefitOwnerResolver>();
    // BE-FIN-135 (FIN-INTEGRATION-1.11 V.2, FIN-DES-113): implementasi penuh sinkronisasi kartu penjamin pasien otomatis.
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Services.EmployeeBenefitCardSyncService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.IEmployeeBenefitPatientCardSync>(sp =>
        sp.GetRequiredService<QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Services.EmployeeBenefitCardSyncService>());
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.EmployeeBenefitEnrollmentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.EmployeeBenefitDependentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.EmployeeBenefitEligibilityService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.EmployeeBenefitBalanceService>();
    // Laporan HR baca-saja "Piutang Benefit Pegawai" (AR Karyawan dari Billing); nilai finansial tetap milik Finance.
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.EmployeeBenefitReceivableReportService>();
    // Persetujuan penutupan benefit RS internal oleh HRD.

    builder.Services.AddScoped<AttendanceRawLogService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.AttendanceAndSchedule.Services.AttendanceDeviceService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.AttendanceAndSchedule.Services.HolidayService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.SelfServices.HumanResource.Services.MyScheduleSelfService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services.AttendanceReportService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services.AttendanceDashboardService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services.AttendanceDispensationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services.StudyAssignmentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services.AttendanceDeviceIncidentService>();
    builder.Services.AddScoped<AttendanceSelfServiceCaptureService>();
    builder.Services.AddScoped<AttendanceScheduleResolverService>();
    builder.Services.AddScoped<AttendanceProcessingService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services.AttendanceSettingService>();
    builder.Services.AddScoped<AttendanceDailyQueryService>();
    builder.Services.AddScoped<AttendanceCorrectionWorkflowLifecycleService>();
    builder.Services.AddScoped<AttendanceCorrectionService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services.AttendanceCorrectionOnBehalfService>();
    builder.Services.AddScoped<AttendanceCorrectionMonitoringService>();
    builder.Services.AddScoped<AttendancePayrollHandoffService>();
    builder.Services.Configure<AttendanceSchedulerOptions>(
        builder.Configuration.GetSection("HumanResource:AttendanceScheduler"));
    builder.Services.AddScoped<AttendancePeriodService>();
    builder.Services.AddScoped<AttendanceSchedulerService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services.EarlyLeavePermissionService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services.OfficialDutyRequestService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services.AttendanceScheduleMutationConsumer>();

    // CORPORATE - ACCOUNTING MANAGEMENT
    // Satu baris per service modul, sesuai 02-backend-architecture.md bagian 6. Pemanggilan
    // seeder dan logika startup Accounting sengaja TIDAK ditaruh di sini.
    builder.Services.AddScoped<AccChartOfAccountService>();
    builder.Services.AddScoped<AccJournalTypeService>();
    builder.Services.AddScoped<AccEventTypeService>();
    builder.Services.AddScoped<AccPostingRuleService>();
    builder.Services.AddScoped<AccAccountingConfigurationService>();
    builder.Services.AddScoped<AccAccountingPeriodService>();
    builder.Services.AddScoped<AccPeriodClosingService>();
    builder.Services.AddScoped<AccYearEndClosingService>();
    builder.Services.AddScoped<AccRecurringJournalService>();
    builder.Services.Configure<AccRecurringJournalSchedulerOptions>(
        builder.Configuration.GetSection("Accounting:RecurringJournalScheduler"));
    builder.Services.AddScoped<AccJournalService>();
    builder.Services.AddScoped<AccGeneralLedgerService>();
    builder.Services.AddScoped<AccControlAccountReconciliationService>();
    builder.Services.Configure<AccAccountingEventSchedulerOptions>(
        builder.Configuration.GetSection("Accounting:AccountingEventScheduler"));
    builder.Services.AddScoped<AccAccountingEventService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Services.AccBudgetService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Services.AccCostAllocationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Services.AccJournalApprovalRuleService>();

    builder.Services.AddScoped<LeaveBalanceLedgerService>();
    builder.Services.AddScoped<LeaveEntitlementBalanceQueryService>();
    // PLAN-REPAIR-024 putaran 3: buka periode hak cuti tahunan (periode, hak, saldo awal, buku besar).
    builder.Services.AddScoped<LeaveEntitlementOpeningService>();
    builder.Services.AddScoped<LeaveAdjustmentPostingService>();
    builder.Services.AddScoped<LeaveAdjustmentWorkflowLifecycleService>();
    builder.Services.AddScoped<LeaveAdjustmentService>();
    builder.Services.AddScoped<LeaveAdjustmentReasonService>();
    builder.Services.AddScoped<LeaveAccrualPolicyResolverService>();
    builder.Services.AddScoped<LeaveAccrualProcessorService>();
    builder.Services.AddScoped<LeaveAccrualSchedulerService>();
    builder.Services.Configure<LeaveAccrualSchedulerOptions>(
        builder.Configuration.GetSection("HumanResource:LeaveAccrualScheduler"));
    builder.Services.AddScoped<LeaveCarryForwardPolicyResolverService>();
    builder.Services.AddScoped<LeaveCarryForwardProcessorService>();
    builder.Services.AddScoped<LeaveCarryForwardSchedulerService>();
    builder.Services.Configure<LeaveCarryForwardSchedulerOptions>(
        builder.Configuration.GetSection("HumanResource:LeaveCarryForwardScheduler"));
    builder.Services.AddScoped<LeaveRequestCalculationService>();
    builder.Services.AddScoped<LeaveRequestReservationService>();
    builder.Services.AddScoped<SafeStaffingCoverageGuard>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Services.ISafeStaffingQueryService>(
        sp => sp.GetRequiredService<SafeStaffingCoverageGuard>());
    builder.Services.AddScoped<MedicalCertificateVerificationService>();
    builder.Services.AddScoped<LeaveApprovalService>();
    builder.Services.AddScoped<LeaveRequestAttachmentService>();
    builder.Services.AddScoped<LeaveRequestService>();
    builder.Services.AddScoped<LeaveRequestBalanceLifecycleService>();
    builder.Services.AddScoped<LeaveRequestWorkflowLifecycleService>();
    builder.Services.AddScoped<LeaveRequestWorkflowIntegrationService>();
    builder.Services.AddScoped<LeaveExecutionBalanceService>();
    builder.Services.AddScoped<LeaveExecutionProcessorService>();
    builder.Services.AddScoped<LeaveExecutionQueryService>();
    builder.Services.AddScoped<LeaveCalendarService>();
    builder.Services.Configure<LeaveExecutionSchedulerOptions>(
        builder.Configuration.GetSection("HumanResource:LeaveExecutionScheduler"));
    builder.Services.Configure<LeavePayrollIntegrationOptions>(
        builder.Configuration.GetSection("HumanResource:LeavePayrollIntegration"));
    builder.Services.AddScoped<LeavePayrollIntegrationService>();
    builder.Services.AddScoped<LeaveCancellationWorkflowLifecycleService>();
    builder.Services.AddScoped<LeaveRecallWorkflowLifecycleService>();
    builder.Services.AddScoped<LeaveCancellationService>();
    builder.Services.AddScoped<LeaveRecallService>();
    builder.Services.AddScoped<LeaveFinalReconciliationService>();
    builder.Services.AddScoped<LeaveRecallWorkflowService>();
    builder.Services.AddScoped<LeavePayrollReconciliationService>();
    builder.Services.AddScoped<OvertimePolicyResolverService>();
    builder.Services.AddScoped<OvertimeRateResolverService>();
    builder.Services.AddScoped<OvertimePlanQueryService>();
    builder.Services.AddScoped<OvertimePlanningService>();
    builder.Services.AddScoped<OvertimeRequestWorkflowLifecycleService>();
    builder.Services.AddScoped<OvertimeRequestWorkflowIntegrationService>();
    builder.Services.AddScoped<OvertimeAttendanceMatchingService>();
    builder.Services.AddScoped<OvertimeActualCalculationService>();
    builder.Services.AddScoped<OvertimeRealizationQueryService>();
    builder.Services.AddScoped<OvertimeVerificationQueryService>();
    builder.Services.AddScoped<OvertimeVerificationService>();
    builder.Services.AddScoped<OvertimeCompensatoryLeaveQueryService>();
    builder.Services.AddScoped<OvertimeCompensatoryLeaveService>();
    builder.Services.AddScoped<OvertimePayrollHandoffQueryService>();
    builder.Services.AddScoped<OvertimePayrollHandoffService>();
    builder.Services.AddScoped<OvertimePeriodGuardService>();
    builder.Services.AddScoped<OvertimePeriodQueryService>();
    builder.Services.AddScoped<OvertimeFinalReconciliationService>();
    builder.Services.AddScoped<OvertimeCompensatoryExpiryService>();
    builder.Services.AddScoped<OvertimePeriodService>();
    builder.Services.Configure<OvertimeSchedulerOptions>(
        builder.Configuration.GetSection("HumanResource:OvertimeScheduler"));
    builder.Services.AddScoped<OvertimeSchedulerService>();

    builder.Services.AddScoped<OvertimeSelfServiceContextService>();
    builder.Services.AddScoped<OvertimeSelfServiceQueryService>();
    builder.Services.AddScoped<OvertimeSelfServiceService>();

    // Slice S-B3 (Overtime Management) - MVP-27, MVP-28 & MVP-29
    // MSL-10 (18 Nov 2026): Scoped karena kini membaca/menyimpan tabel HrdOvertimeSetting lewat ApplicationDbContext.
    builder.Services.AddScoped<IOvertimeSettingService, OvertimeSettingService>();
    builder.Services.AddScoped<IOvertimeQuotaEnforcementGuard, OvertimeQuotaEnforcementGuard>();
    builder.Services.AddScoped<IOvertimePlanService, OvertimePlanService>();
    builder.Services.AddScoped<IMedicalDirectorOvertimeEscalationService, MedicalDirectorOvertimeEscalationService>();
    builder.Services.AddScoped<IOvertimeApprovalWorkflowService, OvertimeApprovalWorkflowService>();
    builder.Services.AddScoped<IOvertimeRealizationService, OvertimeRealizationService>();
    builder.Services.AddScoped<IOvertimeBiometricVerificationService, OvertimeBiometricVerificationService>();
    builder.Services.AddScoped<IOvertimeDiscrepancyService, OvertimeDiscrepancyService>();
    builder.Services.AddScoped<ICompensatoryTimeOffService, CompensatoryTimeOffService>();
    builder.Services.AddScoped<ICompensatoryTimeOffExpirationService, CompensatoryTimeOffExpirationService>();
    builder.Services.AddScoped<IOvertimePeriodManagementService, OvertimePeriodManagementService>();
    builder.Services.AddScoped<IOvertimePayrollHandoffModernService, OvertimePayrollHandoffModernService>();

    // Slice S-B5 (Payroll Management) - MVP-30
    builder.Services.AddScoped<IPayrollSettingService, PayrollSettingService>();
    builder.Services.AddScoped<IPayrollPreconditionGateService, PayrollPreconditionGateService>();
    builder.Services.AddScoped<IPayrollRunInitializationService, PayrollRunInitializationService>();
    builder.Services.AddScoped<IPayrollEarningsCalculationService, PayrollEarningsCalculationService>();
    builder.Services.AddScoped<IPayrollOvertimeAndShiftIngestionService, PayrollOvertimeAndShiftIngestionService>();
    builder.Services.AddScoped<IPayrollTaxCalculationService, PayrollTaxCalculationService>();

    // Slice S-B5 (Payroll Management) - MVP-31
    builder.Services.AddScoped<IPayrollDeductionsIngestionService, PayrollDeductionsIngestionService>();
    builder.Services.AddScoped<IPayrollVarianceGuardService, PayrollVarianceGuardService>();
    builder.Services.AddScoped<IPayrollVarianceResolutionService, PayrollVarianceResolutionService>();
    builder.Services.AddScoped<IPayrollApprovalWorkflowService, PayrollApprovalWorkflowService>();

    // Slice S-B5 (Payroll Management) - MVP-32 (Finance Handoff, Webhook Reconciler, ESS Payslips)
    builder.Services.AddScoped<IPayrollFinanceHandoffService, PayrollFinanceHandoffService>();
    builder.Services.AddScoped<IPayrollDisbursementReconciliationService, PayrollDisbursementReconciliationService>();
    builder.Services.AddScoped<IPayrollPayslipDistributionService, PayrollPayslipDistributionService>();

    // Slice S-B6 (Restitution & Deduction Integration) - MVP-33 (Settings, Finance Sync, Deduction Engine)
    builder.Services.AddScoped<IRestitutionSettingService, RestitutionSettingService>();
    builder.Services.AddScoped<IFinanceDeductionSyncService, FinanceDeductionSyncService>();
    builder.Services.AddScoped<IFinanceInstallmentScheduleService, FinanceInstallmentScheduleService>();
    builder.Services.AddScoped<IPayrollDeductionEngineService, PayrollDeductionEngineService>();

    // Slice S-B6 (Restitution & Deduction Integration) - MVP-34 (Claims, Approvals, Salary Correction & Payroll Injection)
    builder.Services.AddScoped<IRestitutionClaimService, RestitutionClaimService>();

    // Slice S-B6 (Restitution & Deduction Integration) - MVP-35 (Cashier Voucher Disbursement & Exit Clearance Receivables)
    builder.Services.AddScoped<ICashierVoucherDisbursementService, CashierVoucherDisbursementService>();
    builder.Services.AddScoped<IExitClearanceReceivableService, ExitClearanceReceivableService>();

    // Slice S-D3 (Benefit Management) - MVP-36 (Plans, Eligibility & Grade Rules)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.IBenefitPlanService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.BenefitPlanService>();
    // Slice S-D3 (Benefit Management) - MVP-37 (Insurance Enrollments, ESS Dependents & Verification)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.IBenefitEnrollmentService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.BenefitEnrollmentService>();
    // Slice S-D3 (Benefit Management) - MVP-38 (In-House Healthcare & Balance Ledger)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.IBenefitInHouseService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.BenefitInHouseService>();
    // Slice S-D3 (Benefit Management) - MVP-38 (COB Claims, Settlement & Exit Clearance)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.IBenefitClaimService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.BenefitClaimService>();
    // Slice S-D3 (Benefit Management) - Verifikasi (Year-End Benefit Expiry Background Worker)
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.YearEndBenefitExpiryWorker>();

    // Slice S-D4 (HR Service Management) - MVP-39 (Auto-Numbering Gapless, Catalog & Tickets)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.IDocumentAutoNumberingService, QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.DocumentAutoNumberingService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.IHrServiceCatalogService, QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.HrServiceCatalogService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.IHrServiceTicketService, QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.HrServiceTicketService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.IHrServiceSlaEngine, QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.HrServiceSlaEngine>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Workers.HrServiceSlaMonitoringWorker>();

    // Slice S-D4 (HR Service Management) - MVP-40 & MVP-41 (Profile Sync, Document Issuance 2-Tier, Anti-Manual Guard, PDF Rendering, E-Dossier & Anti-Brute-Force Rate Limiter)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.IWorkforceProfileSyncService, QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.WorkforceProfileSyncService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.IEmployeeDocumentIssuanceService, QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.EmployeeDocumentIssuanceService>();
    // BE-HRD-382..385: Surat Tugas multi-pegawai berjenjang dan registri dokumen administrasi lintas jenis.
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.AssignmentLetterService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.AdministrativeDocumentRegistryService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.IPinRateLimiterService, QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.PinRateLimiterService>(); // Scoped sejak 10 Nov 2026: penghitung PIN kini di tabel HrdPinAttemptRecord (BE-HRD-204)

    // Slice S-C1 (Credentialing, License & Clinical Privilege) - MVP-42 (PSV Kemenkes/KKI & Radar Pemantau SIP 5 Tahun / Fail-Closed H-0)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.ICredentialVerificationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.CredentialVerificationService>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Workers.LicenseExpiryMonitoringWorker>();

    // Slice S-C1 (Credentialing, License & Clinical Privilege) - MVP-43 (Master 3 Komite, Panel Mitra Bestari, Sidang Pleno & Pengesahan SPK-RKK Dirut)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.ICredentialingCommitteeService, QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.CredentialingCommitteeService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.ICredentialingWorkflowService, QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.CredentialingWorkflowService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.ISpkRkkIssuanceService, QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.SpkRkkIssuanceService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.ICredentialingWorklistQueryService, QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.CredentialingWorklistQueryService>(); // MSL-16 (19 Nov 2026)

    // Slice S-C1 (Credentialing, License & Clinical Privilege) - MVP-44 (Gate SIMRS INT-HR-69, Co-Signature, Life-Saving Override & SPK 3-Year Expiry Monitor)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.IClinicalPrivilegeGateService, QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.ClinicalPrivilegeGateService>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Workers.SpkRkkExpiryMonitoringWorker>();

    // Slice S-C1-OPPE (OPPE, FPPE & Recredentialing) - MVP-45 (Clinical Performance Evaluation, ACGME 6 Pillars, SIMRS 60:40 & Read-Audit)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IOppeDataAggregationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.OppeDataAggregationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IClinicalPeerReviewAuditService, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.ClinicalPeerReviewAuditService>();

    // Slice S-C1-OPPE (OPPE, FPPE & Recredentialing) - MVP-46 (FPPE Triggers, Proctoring Workflow, Case Logbook & Plenary Session)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IFppeTriggerDetectionService, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.FppeTriggerDetectionService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IProctoringWorkflowService, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.ProctoringWorkflowService>();

    // Slice S-C1-OPPE (OPPE, FPPE & Recredentialing) - MVP-47 (3-Year Recred Composite, Tier Classification, SIMRS Dispatcher & Proctoring Worker)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IRecredentialingCompositeProvider, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.RecredentialingQualityService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.ISimrsClinicalPrivilegeDispatcher, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.SimrsClinicalPrivilegeDispatcher>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Workers.FppeProctoringMonitoringWorker>();

    // Slice S-C2 (Learning, Training & Competency Management) - MVP-48 (Mandatory Hospital Training STARKES KPS 8, Multi-Tier Expiry Radar, Buddy System & RKK Escalation)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.IMandatoryTrainingRuleService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.MandatoryTrainingRuleService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.ITrainingExpiryRadarService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.TrainingExpiryRadarService>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Workers.MandatoryTrainingExpiryRadarWorker>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.IAnnualTrainingPlanService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.AnnualTrainingPlanService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.ITrainingSessionService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.TrainingSessionService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.ITrainingEnrollmentService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.TrainingEnrollmentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.ITrainingBudgetControlService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.TrainingBudgetControlService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.ITrainingAttendanceService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.TrainingAttendanceService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.ITheoryPostTestAssessmentService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.TheoryPostTestAssessmentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.IClinicalOsceAssessmentService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.ClinicalOsceAssessmentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.ITrainingCertificationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.TrainingCertificationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.ITrainingBondingService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.TrainingBondingService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.IPlataranSehatSkpService, QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services.PlataranSehatSkpService>();
    // Slice S-C3 (Performance Management & Clinical Career) - MVP-51..53 (Kontrak v21)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IPerformanceUnitOfWork, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.PerformanceUnitOfWork>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IPerformanceCycleService, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.PerformanceCycleService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IPerformanceGoalService, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.PerformanceGoalService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IPerformanceAppraisalService, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.PerformanceAppraisalService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IPerformanceCalibrationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.PerformanceCalibrationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IPerformanceDisputeService, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.PerformanceDisputeService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IPerformanceImprovementPlanService, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.PerformanceImprovementPlanService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IClinicalCareerLadderService, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.ClinicalCareerLadderService>();

    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Workers.PerformanceCycleTransitionWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Workers.PerformanceGoalLockingWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Workers.PerformanceCalibrationDeadlineWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Workers.PerformancePipMilestoneMonitoringWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Workers.ClinicalCareerLadderExpiryWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Workers.PerformanceDisputeSlaEnforcementWorker>();

    // Slice S-C5 (Hubungan Industrial & Terminasi / Exit Clearance) - MVP-54..56 (Kontrak v22)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IEmployeeRelationUnitOfWork, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.EmployeeRelationUnitOfWork>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IDisciplinaryIncidentService, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.DisciplinaryIncidentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IDisciplinaryInvestigationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.DisciplinaryInvestigationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IDisciplinarySanctionService, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.DisciplinarySanctionService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IDisciplinarySuspensionService, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.DisciplinarySuspensionService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IEmployeeRelationNotifier, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.EmployeeRelationNotifier>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IGrievanceDeskService, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.GrievanceDeskService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IEmployeeGrievanceService, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.EmployeeGrievanceService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IWhistleblowerCaseService, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.WhistleblowerCaseService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IBipartiteForumService, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.BipartiteForumService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IEmployeeSeparationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.EmployeeSeparationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.ISeveranceCalculationEngine, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.SeveranceCalculationEngine>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IExitClearanceService, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.ExitClearanceService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IExitClearanceStatusProvider, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.ExitClearanceService>();

    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Workers.DisciplinarySanctionExpiryWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Workers.SuspensionPeriodMonitoringWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Workers.GrievanceSlaEscalationWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Workers.PkwtContractExpiryRadarWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Workers.ExitClearanceChecklistReminderWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Workers.ItAccessRevocationSyncWorker>();

    // Slice S-C6 (Occupational Health & Staff Safety / K3RS & Medical Check-Up) - MVP-57..59 (Kontrak v23)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.IOccupationalHealthUnitOfWork, QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.OccupationalHealthUnitOfWork>();
    // PLAN-REPAIR-051 M1: pelindung catatan klinis dan laporan whistleblower.
    builder.Services.AddSingleton<QuilvianSystemBackend.Shared.HumanResource.Helpers.ISensitiveTextProtector, QuilvianSystemBackend.Shared.HumanResource.Helpers.SensitiveTextProtector>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.IHealthRecordService, QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.HealthRecordService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.IFitnessToWorkService, QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.FitnessToWorkService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.IWorkRestrictionService, QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.WorkRestrictionService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.IReturnToWorkService, QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.ReturnToWorkService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.INeedleStickEmergencyService, QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.NeedleStickEmergencyService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.IOccupationalExposureService, QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.OccupationalExposureService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.IStaffVaccinationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.StaffVaccinationService>();
    // MSL-15 (DEC-FER-02 opsi A, 18 Nov 2026): penyimpanan lampiran SDM di luar wwwroot.
    builder.Services.AddScoped<QuilvianSystemBackend.Shared.HumanResource.Helpers.HrAttachmentStorage>();
    // MSL-14 (DEC-FER-05 opsi A, 18 Nov 2026): kueri daftar lintas pegawai K3RS, Hubungan Industrial, dan Kinerja.
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.IOccupationalHealthListQueryService, QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.OccupationalHealthListQueryService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.IDisciplinaryListQueryService, QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services.DisciplinaryListQueryService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.IPerformanceListQueryService, QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services.PerformanceListQueryService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.IHazardSurveillanceService, QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.HazardSurveillanceService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.IMedicalExaminationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.MedicalExaminationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.IOccupationalInjuryService, QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services.OccupationalInjuryService>();

    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Workers.SerialSurveillanceFollowUpWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Workers.WorkRestrictionExpirationWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Workers.VaccineBoosterReminderWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Workers.McuComplianceScheduleWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Workers.RadiationDoseThresholdAlertWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Workers.BPJSOccupationalInjuryFollowUpWorker>();

    // Slice S-A7-V2 (Employee Self-Service & Unified Approval Inbox V2 Hardening) - MVP-60..62 (Kontrak v24)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IWorkflowRoutingMatrixService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.WorkflowRoutingMatrixService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IWorkflowInstanceCreationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.WorkflowInstanceCreationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IApprovalInboxQueryService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.ApprovalInboxQueryService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IAntiSelfApprovalGuardService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.AntiSelfApprovalGuardService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IApprovalDelegationV2Service, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.ApprovalDelegationV2Service>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IWorkflowApprovalActionService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.WorkflowApprovalActionService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IWorkflowSlaEnforcementService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.WorkflowSlaEnforcementService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IBulkApprovalService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.BulkApprovalService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IUnifiedNotificationGatewayService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.UnifiedNotificationGatewayService>();
    // Remediasi Gelombang 2 (BE-HRD-314): pusat pemberitahuan dalam aplikasi HR (tabel HrdNotification + SignalR /hubs/notifications)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.IHrdNotificationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services.HrdNotificationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IWorkflowResubmitService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.WorkflowResubmitService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IIdempotentDownstreamExecutionService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IdempotentDownstreamExecutionService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IWorkflowCommentAndAttachmentService, QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.WorkflowCommentAndAttachmentService>();

    // Slice S-A7-V2: 6 Hosted Background Services (WF-W1..WF-W6)
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Workers.WorkflowSlaEscalationWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Workers.ApprovalDelegationExpiryWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Workers.DailyApprovalDigestWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Workers.WorkflowSlaEarlyWarningWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Workers.ReturnedRequestExpiryWorker>();

    // Slice S-D5 (Business Travel & Expense Reimbursement) - MVP-63..65 (Kontrak v25)
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.IMstTravelAllowanceRateService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.MstTravelAllowanceRateService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.ITravelBudgetAndConflictValidationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.TravelBudgetAndConflictValidationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.IBusinessTravelRequestService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.BusinessTravelRequestService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.ITravelAdvanceRequestService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.TravelAdvanceRequestService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.IAdvanceApprovalAndVoucherService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.AdvanceApprovalAndVoucherService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.IAdvanceDisbursementService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.AdvanceDisbursementService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.ITravelDocumentGenerationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.TravelDocumentGenerationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.IMissingReceiptDeclarationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.MissingReceiptDeclarationService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.ITravelSettlementService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.TravelSettlementService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.IDirectExpenseClaimService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.DirectExpenseClaimService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.IExpenseVerificationAndPaymentService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.ExpenseVerificationAndPaymentService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.ITravelAttendanceAndRosterLockService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.TravelAttendanceAndRosterLockService>();

    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.ITravelAuditTrailService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.TravelAuditTrailService>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.TravelAndExpense.Services.ExpenseCategoryService>();

    // Slice S-D5: 4 Hosted Background Services (TRV-W1, TRV-W2, TRV-W4, RosterLockExpiry)
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Workers.TravelAdvanceSettlementReminderWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Workers.TravelSettlementOverdueWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Workers.TravelCurrencyRateSyncWorker>();
    if (runBackgroundJobs) builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Workers.TravelRosterLockExpiryWorker>();

    // BE-HRD-376 (kontrak v28, INT-HR-109/110): penangan Workflow V2 untuk SPPD, penyelarasan ulang SPPD yang tertinggal,
    // dan worker penyelarasan berkala (keputusan pengguna 19 November 2026, pilihan (a)).
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.BusinessTravelWorkflowLifecycleHandler>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IWorkflowReferenceLifecycleHandler>(sp => sp.GetRequiredService<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.BusinessTravelWorkflowLifecycleHandler>());
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.IBusinessTravelWorkflowReconciliationService, QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services.BusinessTravelWorkflowReconciliationService>();
    builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Workers.TravelWorkflowReconciliationWorker>();
    // B6 (INT-HR-30, PLANNING_PERSETUJUAN_T15_T18_KONTRAK_DAN_MASA_KERJA.md): penangan workflow T15–T18 sub-modul 05.
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentLifecycleWorkflowLifecycleHandler>();
    builder.Services.AddScoped<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services.IWorkflowReferenceLifecycleHandler>(sp => sp.GetRequiredService<QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services.HrdEmploymentLifecycleWorkflowLifecycleHandler>());


    //billing - master data
    builder.Services.AddScoped<AdministrationFeePolicyService>();
    builder.Services.AddScoped<DiscountPolicyService>();
    builder.Services.AddScoped<RegisterService>();
    builder.Services.AddScoped<RoomChargePolicyService>();
    builder.Services.AddScoped<TaxRuleService>();
    // ============================================================
    // BILLING - ADAPTERS
    // ============================================================

    builder.Services.AddScoped<
        IBillingChargeSourceAdapter,
        ContractBillingChargeSourceAdapter>();

    builder.Services.AddScoped<
        IBillingCoverageAdapter,
        RegistrationBillingCoverageAdapter>();

    builder.Services.AddScoped<
        IBillingPaymentProviderAdapter,
        DeferredBillingPaymentProviderAdapter>();


    // ============================================================
    // BILLING - CORE SERVICES
    // ============================================================

    builder.Services.AddScoped<BillingModuleService>();

    builder.Services.AddScoped<BillingNumberSeriesService>();

    // Registrasi ini tertinggal ketika BilConsumerHandoffService dibuat: sembilan service
    // Billing menuntutnya lewat konstruktor, sehingga validasi service provider menolak
    // membangun aplikasi dan backend TIDAK DAPAT START sama sekali — bukan hanya modul
    // Billing. Satu baris ini mengembalikan keadaannya, tanpa menyentuh aturan bisnis.
    builder.Services.AddScoped<BilConsumerHandoffService>();

    builder.Services.AddScoped<BillingAllocationService>();

    builder.Services.AddScoped<BillingCalculationService>();

    builder.Services.AddScoped<BillingInvoiceService>();

    builder.Services.AddScoped<BillingAmbulancePriceResolver>();
    builder.Services.AddScoped<BillingAmbulanceCoverageHintService>();
    builder.Services.AddScoped<BillingAmbulanceChargeService>();

    builder.Services.AddScoped<BillingAmbulanceTariffService>();
    builder.Services.AddScoped<BillingAmbulanceCoverageSettingService>();

    builder.Services.AddScoped<BillingInsuranceInvoiceDocumentService>();

    builder.Services.AddScoped<BillingDiscountService>();

    builder.Services.AddScoped<BillingDepositService>();

    builder.Services.AddScoped<BillingSettlementService>();

    builder.Services.AddScoped<BillingRefundService>();

    builder.Services.AddScoped<BillingFinalizationService>();
    builder.Services.AddScoped<BillingEmployeeBenefitSplitService>();

    // Empat layanan di bawah masuk lewat merge 4ba789b2 dari QuilvianIntegrationBackend
    // bersama BillingManagementServiceCollectionExtensions.AddBillingManagement(), TETAPI
    // extension itu nol pernah dipanggil dari mana pun — sedangkan Program.cs cabang ini
    // mendaftarkan Billing satu per satu. Akibatnya BillingAllocationService,
    // BillingFinalizationService, dan BillingFinancialExceptionService menuntut
    // BilConsumerHandoffService yang tidak terdaftar, dan APLIKASI GAGAL MENYALA pada
    // validasi DI — bukan pada saat dibuild.
    //
    // Mendaftarkannya satu per satu dicoba lebih dulu dan TERBUKTI KELIRU: kekurangannya
    // berantai — BilConsumerHandoffService, lalu FinanceAccountingOutboxService, dan
    // seterusnya. Extension itulah daftar lengkapnya, jadi ia yang dipanggil.
    //
    // Sebagian layanan menjadi terdaftar dua kali, dan itu aman: keduanya Scoped atas tipe
    // implementasi yang sama. Pemilik modul Billing tetap perlu memutuskan satu tempat
    // pendaftaran dan mencabut yang lain.
    builder.Services.AddBillingManagement();

    // BE-RJE-010: pekerja kirim ulang efek folio Rawat Jalan yang belum sampai ke invoice.
    builder.Services.AddHostedService<BilInvoiceSyncWorker>();
    // PHA-DEC-066 butir 6: melepas penahanan stok rawat jalan yang melewati batas 4 jam
    // sebelum pembayaran, supaya stok yang fisiknya ada di rak tidak terkunci selamanya.
    builder.Services
        .AddHostedService<QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Workers
            .PrescriptionReservationExpiryWorker>();
    // BE-RJE-011: pekerja kirim ulang fakta klinis yang hasil penyerahannya belum pasti.
    builder.Services.AddHostedService<ClinicalFactDispatchWorker>();

    builder.Services.AddScoped<BillingArApHandoffService>();

    builder.Services.AddScoped<BillingPayerEditService>();

    builder.Services.AddScoped<BillingCompanyGuarantorInvoiceDocumentService>();

    builder.Services.AddScoped<BillingReminderService>();

    builder.Services.AddScoped<BillingFinancialExceptionService>();
    
    builder.Services.AddScoped<BillingInvoiceClosureService>();

    // ============================================================
    // CASHIER
    // ============================================================

    builder.Services.AddScoped<CashierShiftService>();

    // billing petty cash
    builder.Services.AddScoped<PettyCashCategoryService>();
    builder.Services.AddScoped<PettyCashVoucherService>();
    builder.Services.AddScoped<PettyCashBudgetService>();

    // ============================================================
    // MEDICAL FEE MANAGEMENT
    // ============================================================
    builder.Services.AddScoped<MedicalFeeRoleService>();
    builder.Services.AddScoped<MedicalFeeSharingService>();
    builder.Services.AddScoped<MedicalFeeSharingRuleMatcher>();
    builder.Services.AddScoped<MedicalFeeServiceSourceAdapter>();
    builder.Services.AddScoped<MedicalFeeUnresolvedPayeeResolver>();
    builder.Services.AddScoped<MedicalFeePaymentRouteResolver>();
    builder.Services.AddScoped<MedicalFeeCalculationService>();
    builder.Services.AddScoped<MedicalFeePeriodService>();
    builder.Services.AddScoped<MedicalFeeAdjustmentService>();
    builder.Services.AddScoped<MedicalFeeHandoffService>();
    builder.Services.AddScoped<MedicalFeeAccessGuard>();

    // Registrasi kanonik Billing/Kasir/Petty Cash/Finance. Wajib dipanggil: hanya di sini
    // BilConsumerHandoffService, service Finance, dan options penomoran didaftarkan. Diletakkan
    // setelah registrasi manual di atas supaya adapter payment provider berbasis konfigurasi
    // (Billing:PaymentProvider:AutoAcceptWithoutProvider) yang berlaku.
    builder.Services.AddBillingManagement();

    // BE-MDF-016: Resolusi persentase bagi hasil dokter untuk Billing (MDF-INTEGRATION-1.1 §4, BKC-DEC-169, MDF-DES-019).
    // Menggantikan implementasi bawaan NullBillingDoctorShareResolver dari AddBillingManagement().
    builder.Services.Replace(ServiceDescriptor.Scoped<IBillingDoctorShareResolver, MedicalFeeDoctorShareResolver>());

    // BE-FIN-074: dua kunci konfigurasi bukti pembayaran langsung (FIN-DES-092). Diregistrasi
    // tanpa syarat (bukan di dalam blok runBackgroundJobs) karena dikonsumsi endpoint HTTP
    // (FinanceTransactionProofService, BE-FIN-075), bukan hosted service — harus tetap terbaca
    // pada runtime role "Web". MaxFileSizeBytes sengaja TIDAK diberi nilai bawaan (FIN-OQ-082).
    builder.Services.Configure<FinanceTransactionProofOptions>(
        builder.Configuration.GetSection("FinanceManagement:TransactionProof"));

    // ============================================================
    // RUNTIME ROLE - BACKGROUND WORKERS
    // ============================================================
    //
    // All    = compatibility mode untuk deployment lama.
    // Web    = API/web only, tanpa background scheduler.
    // Worker = background scheduler only.
    //
    // Pada Blue-Green Production, BLUE dan GREEN memakai Web,
    // sedangkan hanya satu container terpisah memakai Worker.
    if (runBackgroundJobs)
    {
        builder.Services.AddHostedService<KioskEncounterClosureHostedService>();
        // BE-LAB-120 (LAB-INT-v1 r9 13.1): kirim pemberitahuan nilai kritis, eskalasi, terapkan batas
        // kritis terjadwal — setiap 1 menit. Tanpa peran Worker/All tidak ada pengiriman maupun eskalasi.
        builder.Services.AddHostedService<LabCriticalEventWorker>();
        // crm-membership BE-CRM-020: kedaluwarsa, mulai periode Terjadwal, batal tidak dibayar, dan
        // penyelarasan status member pasien. Bawaan menyala (PatientMembership:Lifecycle:Enabled).
        builder.Services.Configure<PatientMembershipLifecycleOptions>(
            builder.Configuration.GetSection(PatientMembershipLifecycleOptions.SectionName));
        builder.Services.AddHostedService<PatientMembershipLifecycleHostedService>();
        // crm-membership revisi 2 BE-CRM-104: scheduler CRM, satu putaran tiap
        // CustomerRelationshipManagement:Scheduler:IntervalMinutes (bawaan 5). Opsi dan runner didaftarkan
        // AddCustomerRelationshipManagement; langkah-langkahnya diisi task CRM berikutnya.
        builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Workers.CrmSchedulerHostedService>();
        // MCU-BP-001 BE-MCU-012: tutup hari MCU — Terjadwal yang tanggalnya lewat menjadi Tidak Hadir dan
        // kuotanya dilepas. Saat start lalu tiap 23.59 WIB; saklar MedicalCheckup:NoShowEnabled.
        builder.Services.Configure<McuNoShowOptions>(
            builder.Configuration.GetSection(McuNoShowOptions.SectionName));
        builder.Services.AddHostedService<McuNoShowHostedService>();
        // optik BE-OPT-062: tarif pemeriksaan yang belum tercatat dikirim ulang otomatis. Saklar
        // OpticalManagement:ExamChargeRetry:Enabled, bawaan menyala.
        builder.Services.Configure<OptExamChargeRetryOptions>(
            builder.Configuration.GetSection(OptExamChargeRetryOptions.SectionName));
        builder.Services.AddHostedService<OptExamChargeRetryHostedService>();
        // rawat-jalan BE-RJP-009: reservasi prioritas yang tidak datang ditutup saat start dan 00.05 WIB.
        builder.Services.AddHostedService<OutpatientPriorityReservationClosureHostedService>();
        // kiosk Amendment PO (BE-KSK-PO-008): pendaftaran online yang tidak check-in ditutup Tidak Datang saat start dan 00.05 WIB.
        builder.Services.AddHostedService<OnlineRegistrationClosureHostedService>();
        builder.Services.AddHostedService<MedicationDoseSchedulerHostedService>();
        builder.Services.AddHostedService<InpatientIntegrationOutboxWorker>();
        builder.Services.AddHostedService<EmergencyTriageSlaMonitorHostedService>();
        builder.Services.AddHostedService<NvwPatientCallReconciliationHostedService>();
        builder.Services.AddHostedService<AttendanceSchedulerHostedService>();
        builder.Services.AddHostedService<AccRecurringJournalSchedulerHostedService>();
        builder.Services.AddHostedService<AccAccountingEventSchedulerHostedService>();
        // BE-FIN-071: Worker pengiriman baris outbox Finance ke Accounting (FIN-DES-078).
        // Dibangun mati: Enabled = false adalah nilai bawaan FinanceAccountingDispatchWorkerOptions.
        // Aktifkan hanya setelah Finance:AccountingDispatch:AccountingInboxUrl dan ApiKey diisi
        // dari konfigurasi lingkungan — BUKAN dari source code (G3).
        builder.Services.Configure<FinanceAccountingDispatchWorkerOptions>(
            builder.Configuration.GetSection("Finance:AccountingDispatch"));
        builder.Services.AddHostedService<FinanceAccountingDispatchWorker>();
        // BE-FIN-072: Penjadwal snapshot saldo subledger harian Finance (FIN-DES-078, FIN-DEC-092, FIN-DEC-114).
        // Dibangun mati: Enabled = false adalah nilai bawaan FinanceSubledgerSnapshotSchedulerOptions.
        // Jam jalan (WIB) dan actor sistemnya dibaca dari Finance:SubledgerSnapshotScheduler.
        builder.Services.Configure<FinanceSubledgerSnapshotSchedulerOptions>(
            builder.Configuration.GetSection("Finance:SubledgerSnapshotScheduler"));
        builder.Services.AddHostedService<FinanceSubledgerSnapshotSchedulerHostedService>();
        // BE-FIN-073: Penjadwal sinkronisasi penanda shift kasir Finance (FIN-DES-078, FIN-DEC-118).
        // Dibangun mati: Enabled = false adalah nilai bawaan FinanceCashierShiftMarkerSchedulerOptions.
        // Memanggil SyncCashierShiftClosureMarkersAsync yang sudah ada (BE-FIN-045/070), tidak diubah.
        builder.Services.Configure<FinanceCashierShiftMarkerSchedulerOptions>(
            builder.Configuration.GetSection("Finance:CashierShiftMarkerScheduler"));
        builder.Services.AddHostedService<FinanceCashierShiftMarkerSchedulerHostedService>();
        // Intake otomatis AR Karyawan (EMPLOYEE_BENEFIT) Finance. Dibangun mati: Enabled = false adalah nilai bawaan
        // FinanceEmployeeBenefitArIntakeSchedulerOptions. Hanya menemukan dan mengolah handoff AR Karyawan yang sudah
        // melewati masa tunggu, lewat FinanceBillingIntakeService.ProcessAsync yang sudah ada; jenis fakta lain tetap manual.
        builder.Services.AddScoped<IBillingIntakeProcessor, BillingIntakeProcessor>();
        builder.Services.AddScoped<FinanceEmployeeBenefitArAutoIntakeService>();
        builder.Services.Configure<FinanceEmployeeBenefitArIntakeSchedulerOptions>(
            builder.Configuration.GetSection("Finance:EmployeeBenefitArIntakeScheduler"));
        builder.Services.AddHostedService<FinanceEmployeeBenefitArIntakeSchedulerHostedService>();
        // BE-FIN-150 (FIN-DES-144): worker intake utang jasa medis. Dibangun MATI (Finance:MedicalServicePayableIntake:Enabled
        // = false). Nyalakan hanya SESUDAH pengalihan penyerahan lama Medical Fee (MDF-DES-026, BE-MDF-024) di lingkungan itu.
        builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services.FinanceMedicalServicePayableIntakeWorker>();
        builder.Services.AddHostedService<LeaveAccrualSchedulerHostedService>();
        builder.Services.AddHostedService<LeaveCarryForwardSchedulerHostedService>();
        builder.Services.AddHostedService<LeaveExecutionSchedulerHostedService>();
        builder.Services.AddHostedService<OvertimeSchedulerHostedService>();

        // BE-HRD-036: Scheduler Perencanaan Tenaga Kerja (Workforce Planning)
        builder.Services.Configure<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdWorkforcePlanningSchedulerOptions>(
            builder.Configuration.GetSection(QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdWorkforcePlanningSchedulerOptions.SectionName));
        builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services.HrdWorkforcePlanningSchedulerHostedService>();

        // BE-FIN-136 (FIN-INTEGRATION-1.11 V.3, FIN-DES-113, FIN-DES-117, FIN-DES-125):
        // Penjadwal rekonsiliasi sinkronisasi kartu penjamin internal pasien (Benefit Karyawan RS).
        // Dibangun MATI secara bawaan: Enabled = false. Memerlukan ActivationCutoffUtc bila dinyalakan.
        builder.Services.Configure<QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Services.EmployeeBenefitCardSyncSchedulerOptions>(
            builder.Configuration.GetSection("PatientManagement:EmployeeBenefitCardSyncScheduler"));
        builder.Services.AddHostedService<QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Services.EmployeeBenefitCardSyncSchedulerHostedService>();

        // BE-FIN-137 (FIN-STATE-1.11 V.1, FIN-DEC-235, FIN-DES-111, FIN-OQ-127):
        // Penjadwal aktivasi otomatis benefit pegawai berstatus Approved yang tanggal mulai berlakunya sudah tiba.
        // Dibangun MATI secara bawaan: Enabled = false.
        builder.Services.Configure<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.EmployeeBenefitActivationSchedulerOptions>(
            builder.Configuration.GetSection("HumanResource:EmployeeBenefitActivationScheduler"));
        builder.Services.AddHostedService<QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services.EmployeeBenefitActivationSchedulerHostedService>();
    }

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy(AuthorizationPolicies.KioskRead, policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireAssertion(context =>
            {
                var user = context.User;

                return
                    user.IsInRole("SuperAdmin") ||
                    user.IsInRole("Administrator") ||
                    user.IsInRole("Kiosk") ||

                    // Kiosk berdasarkan UserType SystemUser
                    user.HasClaim("is_kiosk", "true") ||
                    user.HasClaim("user_type_id", "6") ||
                    user.HasClaim("user_type", "SystemUser") ||

                    // Kiosk berdasarkan hasil ResolveKioskLoginContextAsync
                    user.HasClaim("is_kiosk_account", "true") ||
                    user.HasClaim("profile_type", "KioskDevice");
            });
        });

        // Policy khusus akun display antrian.
        // Dipakai untuk endpoint runtime display supaya akun QueueDisplayDevice
        // tidak perlu lewat AccessPermission role/menu aplikasi umum.
        options.AddPolicy(AuthorizationPolicies.QueueDisplayRuntimeRead, policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireAssertion(context =>
            {
                var user = context.User;

                return
                    user.IsInRole("SuperAdmin") ||
                    user.IsInRole("Administrator") ||
                    user.IsInRole("QueueDisplayDevice") ||
                    user.IsInRole("QueueDisplay") ||
                    user.IsInRole("DisplayQueue") ||

                    // Claim khusus dari AuthController saat login akun display antrian.
                    user.HasClaim("is_queue_display_account", "true") ||
                    user.HasClaim("profile_type", "QueueDisplayDevice") ||
                    user.HasClaim("queue_display_runtime_read", "true") ||
                    user.HasClaim("queue_display_read", "true") ||
                    user.HasClaim("can_access_queue_display_runtime", "true") ||

                    // Fallback claim identitas perangkat display.
                    user.HasClaim(claim => claim.Type == "queue_display_device_id" && !string.IsNullOrWhiteSpace(claim.Value)) ||
                    user.HasClaim(claim => claim.Type == "display_device_id" && !string.IsNullOrWhiteSpace(claim.Value)) ||
                    user.HasClaim(claim => claim.Type == "queue_display_code" && !string.IsNullOrWhiteSpace(claim.Value)) ||
                    user.HasClaim(claim => claim.Type == "display_code" && !string.IsNullOrWhiteSpace(claim.Value));
            });
        });

        // Alias jika nanti ada controller lain yang ingin memakai nama policy lebih umum.
        options.AddPolicy(AuthorizationPolicies.QueueDisplayRead, policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireAssertion(context =>
            {
                var user = context.User;

                return
                    user.IsInRole("SuperAdmin") ||
                    user.IsInRole("Administrator") ||
                    user.IsInRole("QueueDisplayDevice") ||
                    user.IsInRole("QueueDisplay") ||
                    user.IsInRole("DisplayQueue") ||
                    user.HasClaim("is_queue_display_account", "true") ||
                    user.HasClaim("profile_type", "QueueDisplayDevice") ||
                    user.HasClaim("queue_display_runtime_read", "true") ||
                    user.HasClaim("queue_display_read", "true") ||
                    user.HasClaim("can_access_queue_display_runtime", "true") ||
                    user.HasClaim(claim => claim.Type == "queue_display_device_id" && !string.IsNullOrWhiteSpace(claim.Value)) ||
                    user.HasClaim(claim => claim.Type == "display_device_id" && !string.IsNullOrWhiteSpace(claim.Value)) ||
                    user.HasClaim(claim => claim.Type == "queue_display_code" && !string.IsNullOrWhiteSpace(claim.Value)) ||
                    user.HasClaim(claim => claim.Type == "display_code" && !string.IsNullOrWhiteSpace(claim.Value));
            });
        });

        options.AddPolicy(AuthorizationPolicies.NurseViewDisplayRead, policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireAssertion(context =>
                context.User.HasClaim(claim =>
                    claim.Type == NvwDeviceContextService.DeviceIdClaim &&
                    !string.IsNullOrWhiteSpace(claim.Value)));
        });

        options.AddPolicy(AuthorizationPolicies.NurseViewBedTabletAccess, policy =>
        {
            policy.RequireAuthenticatedUser();

            policy.RequireAssertion(context =>
                context.User.HasClaim(claim =>
                    claim.Type == NvwBedTabletContextService.TabletIdClaim &&
                    !string.IsNullOrWhiteSpace(claim.Value)));
        });
    });

    // BE-KSK-002 — batas Cek Nomor Rekam Medis per akun perangkat Kiosk (KSK-DEC-011, KSK-DSN-005).
    // Sengaja hanya policy bernama, tanpa GlobalLimiter: endpoint lain tidak ikut terbatas.
    // Setiap perangkat Kiosk punya akun login sendiri, sehingga partisi per NameIdentifier sama
    // dengan partisi per perangkat. Alamat IP hanya cadangan bila klaim itu kosong.
    var kioskPatientLookupPermitPerMinute = Math.Max(
        1,
        builder.Configuration.GetValue<int?>("KioskPatientLookup:PermitPerMinute") ?? 10);

    // rawat-jalan BE-RJP-012 — batas link publik per IP (RJ-PRI-OQ-003, bawaan 20 per menit).
    var priorityReservationArrivalPermitPerMinute = Math.Max(
        1,
        builder.Configuration.GetValue<int?>($"{PriorityReservationOptions.SectionName}:ArrivalLinkPermitPerMinute") ?? 20);

    // kiosk Amendment PO (BE-KSK-PO-004, KSK-DEC-038): halaman publik Pendaftaran Pasien Online
    // dibatasi per IP. Angka dari konfigurasi; bawaan 60 opsi per menit dan 20 pencocokan per jam.
    var onlineRegistrationOptionsPermitPerMinute = Math.Max(
        1,
        builder.Configuration.GetValue<int?>($"{OnlineRegistrationOptions.SectionName}:OptionsPermitPerMinute") ?? 60);
    var onlineRegistrationMatchPermitPerHour = Math.Max(
        1,
        builder.Configuration.GetValue<int?>($"{OnlineRegistrationOptions.SectionName}:MatchPermitPerHour") ?? 20);
    // BE-KSK-PO-005 (KSK-VAL-PO-033): pengiriman pendaftaran, bawaan 10 per jam per IP.
    var onlineRegistrationSubmitPermitPerHour = Math.Max(
        1,
        builder.Configuration.GetValue<int?>($"{OnlineRegistrationOptions.SectionName}:RegistrationPermitPerHour") ?? 10);
    // BE-KSK-PO-006 (KSK-VAL-PO-044): verifikasi check-in per akun kiosk, bawaan 10 per menit.
    var onlineRegistrationCheckInPermitPerMinute = Math.Max(
        1,
        builder.Configuration.GetValue<int?>($"{OnlineRegistrationOptions.SectionName}:CheckInPermitPerMinute") ?? 10);

    builder.Services.AddRateLimiter(options =>
    {
        options.AddPolicy(KioskPatientLookupController.RateLimitPolicy, httpContext =>
        {
            var partitionKey =
                httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                "ip:" + (httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown");

            return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = kioskPatientLookupPermitPerMinute,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            });
        });

        // SDM MSL-16 (19 Nov 2026): verifikasi publik SPK-RKK lewat QR dibatasi 30 per menit per IP. Lapisan kedua;
        // pengamanan utamanya hash SHA-256 (64 karakter heksadesimal) yang tidak bisa ditebak.
        options.AddPolicy(QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Controllers.SpkRkkPublicVerificationController.RateLimitPolicy, httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                "ip:" + (httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 30,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));

        // rawat-jalan BE-RJP-012 (VAL-RP-09, NFR-RP-007): link publik konfirmasi kedatangan dibatasi
        // per IP. Lapisan kedua; pengamanan utamanya kode acak 256 bit.
        options.AddPolicy(PriorityReservationArrivalController.RateLimitPolicy, httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                "ip:" + (httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = priorityReservationArrivalPermitPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));

        // crm-membership BE-CRM-122 (NFR-018): halaman survei publik bertoken, 10 permintaan per menit per IP.
        // Lapisan kedua; pengamanan utamanya token acak 256 bit.
        QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Controllers.CrmSurveyPublicController.AddRateLimitPolicy(options);

        // kiosk Amendment PO (BE-KSK-PO-004): opsi halaman publik per IP per menit.
        options.AddPolicy(OnlineRegistrationPublicController.OptionsRateLimitPolicy, httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                "ip:" + (httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = onlineRegistrationOptionsPermitPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));

        // kiosk Amendment PO (BE-KSK-PO-004, KSK-VAL-PO-012): pencocokan pasien per IP per jam,
        // supaya NIK/No. RM dan tanggal lahir tidak dapat ditebak beruntun.
        options.AddPolicy(OnlineRegistrationPublicController.MatchRateLimitPolicy, httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                "ip:" + (httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = onlineRegistrationMatchPermitPerHour,
                    Window = TimeSpan.FromHours(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));

        // kiosk Amendment PO (BE-KSK-PO-005, KSK-VAL-PO-033): pengiriman pendaftaran online per IP
        // per jam, sehingga satu jaringan tidak dapat menghabiskan kuota appointment.
        options.AddPolicy(OnlineRegistrationPublicController.SubmitRateLimitPolicy, httpContext =>
            RateLimitPartition.GetFixedWindowLimiter(
                "ip:" + (httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"),
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = onlineRegistrationSubmitPermitPerHour,
                    Window = TimeSpan.FromHours(1),
                    QueueLimit = 0,
                    AutoReplenishment = true
                }));

        // kiosk Amendment PO (BE-KSK-PO-006, KSK-VAL-PO-044): verifikasi check-in per akun kiosk per
        // menit, pola yang sama dengan KioskPatientLookup. Menahan penebakan kode dari satu kiosk.
        options.AddPolicy(OnlineRegistrationCheckInController.RateLimitPolicy, httpContext =>
        {
            var partitionKey =
                httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                "ip:" + (httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown");

            return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = onlineRegistrationCheckInPermitPerMinute,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            });
        });

        // 429 wajib terbaca sebagai "coba lagi", bukan "pasien belum terdaftar" (KSK-INV-002).
        options.OnRejected = async (context, cancellationToken) =>
        {
            var response = context.HttpContext.Response;
            response.StatusCode = StatusCodes.Status429TooManyRequests;

            if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            {
                response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
            }

            var rateLimitPolicyName = context.HttpContext.GetEndpoint()?.Metadata
                .GetMetadata<EnableRateLimitingAttribute>()?.PolicyName;

            if (rateLimitPolicyName == QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Controllers.SpkRkkPublicVerificationController.RateLimitPolicy)
            {
                // Path memuat hash verifikasi, jadi tidak ikut dicatat.
                Log.Warning("Verifikasi publik SPK-RKK ditolak batas laju.");
                await response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail(
                        StatusCodes.Status429TooManyRequests,
                        "Terlalu banyak permintaan verifikasi. Silakan coba lagi dalam satu menit."),
                    cancellationToken);
                return;
            }

            if (rateLimitPolicyName == QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Controllers.CrmSurveyPublicController.RateLimitPolicy)
            {
                // crm-membership BE-CRM-122: path memuat token survei, jadi tidak dicatat (begitu pula IP).
                Log.Warning("Halaman survei publik CRM ditolak batas laju.");
                await QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Controllers.CrmSurveyPublicController
                    .WriteRateLimitedAsync(context.HttpContext, cancellationToken);
                return;
            }

            if (rateLimitPolicyName == PriorityReservationArrivalController.RateLimitPolicy)
            {
                // Path memuat kode link, jadi hanya dihitung tanpa path maupun IP (permission-audit-matrix RP-4).
                Log.Warning("Link konfirmasi reservasi prioritas ditolak batas laju.");
                PriorityReservationArrivalController.RedactRequestPath(context.HttpContext);
                await response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail(
                        StatusCodes.Status429TooManyRequests,
                        PriorityReservationArrivalController.RateLimitedMessage),
                    cancellationToken);
                return;
            }

            if (rateLimitPolicyName == OnlineRegistrationCheckInController.RateLimitPolicy)
            {
                // Kiosk: hanya nama policy yang dicatat, tanpa akun, IP, maupun isi permintaan.
                Log.Warning("Verifikasi check-in pendaftaran online ditolak batas laju. Policy={Policy}", rateLimitPolicyName);
                await response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail(
                        StatusCodes.Status429TooManyRequests,
                        OnlineRegistrationCheckInController.RateLimitedMessage),
                    cancellationToken);
                return;
            }

            if (rateLimitPolicyName is OnlineRegistrationPublicController.OptionsRateLimitPolicy
                or OnlineRegistrationPublicController.MatchRateLimitPolicy
                or OnlineRegistrationPublicController.SubmitRateLimitPolicy)
            {
                // Halaman publik: hanya nama policy yang dicatat, tanpa IP maupun isi permintaan.
                Log.Warning("Halaman publik Pendaftaran Pasien Online ditolak batas laju. Policy={Policy}", rateLimitPolicyName);
                await response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail(
                        StatusCodes.Status429TooManyRequests,
                        OnlineRegistrationPublicController.RateLimitedMessage),
                    cancellationToken);
                return;
            }

            context.HttpContext.RequestServices
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger("KioskPatientLookupRateLimit")
                .LogWarning(
                    "Kiosk patient lookup ditolak rate limit. DeviceUserId={DeviceUserId} Path={Path}",
                    context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "-",
                    context.HttpContext.Request.Path.Value);

            await response.WriteAsJsonAsync(
                ApiResponse<object>.Fail(
                    StatusCodes.Status429TooManyRequests,
                    "Terlalu banyak percobaan. Silakan coba lagi sebentar."),
                cancellationToken);
        };
    });

    builder.Services.AddDistributedMemoryCache();

    // Swagger / OpenAPI
    builder.Services.AddEndpointsApiExplorer();

    var appName = builder.Configuration["AppInfo:Name"] ?? "Quilvian System Backend API";
    var appVersion = backendVersionManifest.BackendVersion;
    var apiVersion = builder.Configuration["AppInfo:ApiVersion"] ?? "v1";

    builder.Services.AddSwaggerGen(options =>
    {
        // Keterangan pada endpoint, parameter, dan DTO ikut ditampilkan di halaman Swagger.
        //
        // Diperlukan karena beberapa perubahan perilaku tidak terlihat dari bentuk permintaan
        // maupun responsnya — misalnya kolom yang tetap diterima tetapi nilainya diabaikan.
        // Tanpa ini, satu-satunya cara mengetahuinya adalah membaca source.
        //
        // includeControllerXmlComments SENGAJA DIBIARKAN MATI. Bila dinyalakan, Swashbuckle
        // menambahkan satu tag tingkat dokumen untuk tiap controller, dinamai menurut nama
        // KELAS controller. Project ini mengelompokkan endpoint memakai atribut [Tags(...)]
        // yang isinya kalimat panjang, sehingga kedua nama itu tidak pernah bertemu: tag dari
        // nama kelas tidak dipakai satu endpoint pun, lalu tampil di Swagger sebagai judul grup
        // besar yang kosong isinya.
        //
        // Mematikannya tidak menghilangkan keterangan apa pun yang dibutuhkan. Keterangan pada
        // endpoint, parameter, dan schema tetap terbaca — di situlah keterangan perubahan
        // perilaku diletakkan.
        //
        // Diperiksa keberadaannya lebih dulu supaya aplikasi tetap berjalan bila berkas
        // dokumentasinya tidak ikut terbawa pada suatu keluaran build.
        var xmlDokumentasi = Path.Combine(
            AppContext.BaseDirectory,
            $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml");

        if (File.Exists(xmlDokumentasi))
        {
            options.IncludeXmlComments(xmlDokumentasi, includeControllerXmlComments: false);
        }

        options.SwaggerDoc("auth", new OpenApiInfo
        {
            Title = $"{appName} - Authentication",
            Version = apiVersion,
            Description = $"Application Version {appVersion}"
        });

        options.SwaggerDoc("administrator", new OpenApiInfo
        {
            Title = $"{appName} - Administrator",
            Version = apiVersion,
            Description = $"Application Version {appVersion}"
        });

        options.SwaggerDoc("corporate", new OpenApiInfo
        {
            Title = $"{appName} - Corporate",
            Version = apiVersion,
            Description = $"Application Version {appVersion}"
        });

        options.SwaggerDoc("health-services", new OpenApiInfo
        {
            Title = $"{appName} - Health Services",
            Version = apiVersion,
            Description = $"Application Version {appVersion}"
        });

        options.SwaggerDoc("self-services", new OpenApiInfo
        {
            Title = $"{appName} - Self Services",
            Version = apiVersion,
            Description = $"Application Version {appVersion}"
        });

        // Dua DTO bernama sama di modul berbeda membuat seluruh dokumen Swagger gagal dibuat.
        // Nama pendek tetap dipakai; hanya tipe kedua yang bentrok diberi awalan namespace.
        var defaultSchemaIdSelector = new Swashbuckle.AspNetCore.SwaggerGen.SchemaGeneratorOptions().SchemaIdSelector;
        var schemaIdOwners = new System.Collections.Concurrent.ConcurrentDictionary<string, Type>();
        options.CustomSchemaIds(type =>
        {
            var schemaId = defaultSchemaIdSelector(type);
            return schemaIdOwners.GetOrAdd(schemaId, type) == type
                ? schemaId
                : $"{type.Namespace?.Replace('.', '_')}_{schemaId}";
        });

        options.DocInclusionPredicate((docName, apiDesc) =>
        {
            var path = apiDesc.RelativePath?.ToLowerInvariant() ?? string.Empty;

            return docName switch
            {
                "auth" =>
                    path.StartsWith("api/v1/auth") ||
                    path.StartsWith("api/v1/version"),

                "administrator" =>
                    path.StartsWith("api/v1/administrator"),

                "corporate" =>
                    path.StartsWith("api/v1/corporate") ||
                    path.StartsWith("api/v1/hrd"),

                "health-services" =>
                    path.StartsWith("api/v1/health-services") ||
                    path.StartsWith("api/v1/healthservices") ||
                    path.StartsWith("api/v1/health-service"),

                "self-services" =>
                    path.StartsWith("api/v1/self-service") ||
                    path.StartsWith("api/v1/selfservices") ||
                    path.StartsWith("api/v1/profile"),

                _ => false
            };
        });

        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "Bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Masukkan token JWT dengan format: Bearer {token}"
        });

        options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    builder.Services.AddHealthChecks();

    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders =
            ForwardedHeaders.XForwardedFor |
            ForwardedHeaders.XForwardedProto |
            ForwardedHeaders.XForwardedHost;

        options.KnownNetworks.Clear();
        options.KnownProxies.Clear();
    });

    var dataProtectionKeysPath =
        builder.Configuration["DataProtection:KeysPath"] ??
        "/app/dataprotection-keys";

    var dataProtectionApplicationName =
        builder.Configuration["DataProtection:ApplicationName"] ??
        "QuilvianSystemBackend";

    Directory.CreateDirectory(dataProtectionKeysPath);

    builder.Services
        .AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionKeysPath))
        .SetApplicationName(dataProtectionApplicationName);

    var app = builder.Build();

    // BE-KSK-PO-003: captcha yang dimatikan atau tanpa secret wajib terlihat di log sejak awal.
    TurnstileVerificationService.WarnIfMisconfigured(app.Services);

    static async Task SeedPrescriptionReviewCriteriaAsync(
    IServiceProvider services,
    CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("PrescriptionReviewCriterionSeeder");

        var systemUserId = await dbContext.Users
            .AsNoTracking()
            .Where(x =>
                x.NormalizedUserName == "SUPERADMIN" ||
                x.NormalizedEmail == "SUPERADMIN@ADMIN.COM")
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (systemUserId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Seeder kriteria telaah resep membutuhkan akun SuperAdmin.");
        }

        logger.LogInformation(
            "Memulai seeder master kriteria telaah resep.");

        await PrescriptionReviewCriterionSeeder.SeedAsync(
            dbContext,
            systemUserId,
            cancellationToken);

        logger.LogInformation(
            "Seeder master kriteria telaah resep selesai.");
    }

    static async Task SeedCategoryTypesAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var systemUserId = await dbContext.Users
            .AsNoTracking()
            .Where(x =>
                x.NormalizedUserName == "SUPERADMIN" ||
                x.NormalizedEmail == "SUPERADMIN@ADMIN.COM")
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (systemUserId == Guid.Empty)
            throw new InvalidOperationException("Seeder tipe kategori logistik membutuhkan akun SuperAdmin.");

        await QuilvianSystemBackend.Areas.HealthServices.MasterData.Seeders.CategoryTypeSeeder.SeedAsync(
            dbContext, systemUserId, cancellationToken);
    }

    static async Task SeedDrugStorageLocationsAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DrugStorageLocationSeeder");

        var systemUserId = await dbContext.Users
            .AsNoTracking()
            .Where(x =>
                x.NormalizedUserName == "SUPERADMIN" ||
                x.NormalizedEmail == "SUPERADMIN@ADMIN.COM")
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (systemUserId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Seeder master lokasi penyimpanan obat membutuhkan akun SuperAdmin.");
        }

        logger.LogInformation(
            "Memulai seeder master lokasi penyimpanan obat.");

        var result = await DrugStorageLocationSeeder.SeedAsync(
            dbContext,
            systemUserId,
            cancellationToken);

        logger.LogInformation(
            "Seeder master lokasi penyimpanan obat selesai. Ditambahkan {Inserted}, dilewati {Skipped}.",
            result.Inserted,
            result.Skipped);
    }

    static async Task SeedPharmacyOpeningStockAsync(
        IServiceProvider services,
        IHostEnvironment environment,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("PharmacyOpeningStockSeeder");

        var systemUserId = await dbContext.Users
            .AsNoTracking()
            .Where(x =>
                x.NormalizedUserName == "SUPERADMIN" ||
                x.NormalizedEmail == "SUPERADMIN@ADMIN.COM")
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (systemUserId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Seeder stok Farmasi Rawat Jalan membutuhkan akun SuperAdmin.");
        }

        var result = await PharmacyOpeningStockSeeder.SeedAsync(
            dbContext,
            environment.EnvironmentName,
            systemUserId,
            ct: cancellationToken);

        if (result.RefusedReason is not null)
        {
            logger.LogWarning("[PharmacyOpeningStock] {Reason}", result.RefusedReason);
            return;
        }

        if (result.UnknownDrugCodes.Count > 0 || result.ExpiryConflicts.Count > 0)
        {
            logger.LogWarning(
                "[PharmacyOpeningStock] Dilewati: {Unknown} kode obat tidak dikenal, {Conflict} batch berbeda kedaluwarsa.",
                result.UnknownDrugCodes.Count,
                result.ExpiryConflicts.Count);
        }

        logger.LogInformation(
            "Seeder stok Farmasi Rawat Jalan selesai. Saldo baru {Balances}, batch baru {Batches}, " +
            "kartu stok {Mutations}, dilewati {Skipped}, tautan Rawat Jalan {Linked}.",
            result.BalancesCreated,
            result.BatchesCreated,
            result.MutationsCreated,
            result.Skipped,
            result.LinkedServiceUnit);
    }

    static async Task SeedOperatingRoomDemoAsync(
        IServiceProvider services,
        IHostEnvironment environment,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("OperatingRoomDemoSeeder");

        // Akun yang akan ditautkan ke dokter demo. Bila kosong, dipakai SuperAdmin hasil
        // SuperAdminSeeder, karena itulah satu-satunya akun yang pasti ada di database baru.
        var targetUserName = configuration["Seeders:OperatingRoomDemoTargetUserName"];
        if (string.IsNullOrWhiteSpace(targetUserName))
        {
            targetUserName = configuration["SeedSuperAdmin:Username"];
        }

        var result = await OperatingRoomDemoSeeder.SeedAsync(
            dbContext,
            environment.EnvironmentName,
            targetUserName,
            configuration.GetValue<bool>("Seeders:OperatingRoomDemoCreateCase"),
            cancellationToken);

        if (result.RefusedReason is not null)
        {
            logger.LogWarning("[OperatingRoomDemo] {Reason}", result.RefusedReason);
            return;
        }

        logger.LogInformation(
            "[OperatingRoomDemo] Dibuat: {Created}. Dipakai ulang: {Reused}.",
            result.Created.Count == 0 ? "tidak ada" : string.Join(", ", result.Created),
            result.Reused.Count == 0 ? "tidak ada" : string.Join(", ", result.Reused));

        logger.LogInformation(
            "[OperatingRoomDemo] Pakai nilai ini di form Kasus Operasi -> PatientId={PatientId}, " +
            "EncounterId={EncounterId}, DoctorId={DoctorId}, PatientProcedureId={ProcedureIds}",
            result.PatientId, result.EncounterId, result.DoctorId,
            string.Join(", ", result.PatientProcedureIds));

        logger.LogInformation(
            "[OperatingRoomDemo] Penjadwalan -> RoomId={RoomId}, KetuaTim(WorkforceId)={SurgeonWorkforceId}, " +
            "AnggotaTimLain={TeamWorkforceIds}",
            result.RoomId, result.SurgeonWorkforceId, string.Join(", ", result.TeamWorkforceIds));

        logger.LogInformation(
            "[OperatingRoomDemo] Material -> ItemId={MaterialItemIds}. Serah terima -> UnitTujuan={DestinationUnitId}",
            string.Join(", ", result.MaterialItemIds), result.DestinationUnitId);

        logger.LogInformation("[OperatingRoomDemo] {Note}", result.UserLinkNote);

        var demoUserNotes = await OperatingRoomDemoSeeder.EnsureDemoUsersAsync(
            scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(),
            result,
            // Ikut kata sandi SuperAdmin bila tidak ditentukan sendiri, supaya seluruh akun
            // demo di basis data pengembangan memakai sandi yang sama.
            string.IsNullOrWhiteSpace(configuration["Seeders:OperatingRoomDemoUserPassword"])
                ? configuration["SeedSuperAdmin:Password"]
                : configuration["Seeders:OperatingRoomDemoUserPassword"],
            cancellationToken);

        foreach (var note in demoUserNotes)
        {
            logger.LogInformation("[OperatingRoomDemo] {Note}", note);
        }

        if (result.CaseId != Guid.Empty)
        {
            logger.LogInformation(
                "[OperatingRoomDemo] Kasus contoh siap dicoba: CaseId={CaseId}. Kasus ini dibuat " +
                "seeder, bukan lewat layar, jadi ia belum membuktikan form pembuatan berfungsi.",
                result.CaseId);
        }
    }

    // BE-RWI-186: pemanggil seeder master Rawat Inap dipulihkan. Kunci konfigurasi
    // Seeders:RunInpatientMasterDataSeed sudah ada di appsettings sejak BE-RWI-002 tetapi tidak
    // lagi dibaca siapa pun, sehingga butir STPB-* dan nilai cetak V1 tidak pernah sampai ke
    // lingkungan pengembangan. Seeder-nya sendiri menolak produksi (RWI-DEC-048).
    static async Task SeedInpatientMasterDataAsync(
        IServiceProvider services,
        string environmentName,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("InpatientMasterDataSeeder");

        var systemUserId = await dbContext.Users
            .AsNoTracking()
            .Where(x =>
                x.NormalizedUserName == "SUPERADMIN" ||
                x.NormalizedEmail == "SUPERADMIN@ADMIN.COM")
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (systemUserId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Seeder master data Rawat Inap membutuhkan akun SuperAdmin.");
        }

        var seedResult = await InpatientMasterDataSeeder.SeedAsync(
            dbContext,
            systemUserId,
            environmentName,
            cancellationToken);

        if (seedResult.Refused)
        {
            logger.LogWarning(
                "Seeder master data Rawat Inap tidak dijalankan: {Reason}",
                seedResult.RefusedReason);

            return;
        }

        logger.LogInformation(
            "Seeder master data Rawat Inap selesai. Baris baru: pengaturan {Setting}, butir " +
            "penutupan {ClearanceItem}, butir serah terima {HandoverItem}; isian cetak V1 diisi " +
            "{PrintValues}. Dilewati karena sudah ada: butir penutupan {ClearanceSkipped}, butir " +
            "serah terima {HandoverSkipped}.",
            seedResult.SettingInserted,
            seedResult.ClearanceItemInserted,
            seedResult.HandoverItemInserted,
            seedResult.SettingPrintValuesFilled,
            seedResult.ClearanceItemSkipped,
            seedResult.HandoverItemSkipped);

        if (seedResult.HandoverSuggestionSourceDropped > 0)
        {
            logger.LogWarning(
                "{Count} butir serah terima ditambahkan tanpa sumber saran karena sumbernya sudah " +
                "dipakai butir serah terima aktif lain (MST-ICI-004).",
                seedResult.HandoverSuggestionSourceDropped);
        }
    }

    // BE-IGD-003: pemanggil seeder master IGD dipulihkan. Kunci `Seeders:RunEmergencyMasterDataSeed` ada di
    // appsettings dan `using` seeder-nya masih ada di berkas ini, tetapi fungsi pemanggil dan pemanggilnya hilang
    // sehingga kunci itu tidak dibaca siapa pun: master Jenis Tindak Lanjut (dan master IGD lain) tidak pernah terisi
    // dan dropdown "Jenis Tindak Lanjut" pada layar dokter IGD kosong. Seeder hanya MENAMBAH kode yang belum ada,
    // tidak pernah menimpa, dan menolak mengisi master yang sudah berisi kode dari sumber lain.
    static async Task SeedEmergencyMasterDataAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("EmergencyMasterDataSeeder");

        var systemUserId = await dbContext.Users
            .AsNoTracking()
            .Where(x =>
                x.NormalizedUserName == "SUPERADMIN" ||
                x.NormalizedEmail == "SUPERADMIN@ADMIN.COM")
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (systemUserId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Seeder master data IGD membutuhkan akun SuperAdmin.");
        }

        var seedResult = await EmergencyMasterDataSeeder.SeedAsync(
            dbContext,
            systemUserId,
            cancellationToken);

        logger.LogInformation(
            "Seeder master data IGD selesai. Baris baru: level triase {TriageLevel}, indikator {Indicator}, " +
            "cara kedatangan {ArrivalMode}, jenis kasus {CaseType}, jenis tindak lanjut {DispositionType}, " +
            "pengaturan {Setting}.",
            seedResult.TriageLevelInserted,
            seedResult.TriageIndicatorInserted,
            seedResult.ArrivalModeInserted,
            seedResult.CaseTypeInserted,
            seedResult.DispositionTypeInserted,
            seedResult.SettingInserted);

        var skipped = new[]
        {
            seedResult.TriageLevelSkippedReason,
            seedResult.TriageIndicatorSkippedReason,
            seedResult.ArrivalModeSkippedReason,
            seedResult.CaseTypeSkippedReason,
            seedResult.DispositionTypeSkippedReason,
            seedResult.SettingSkippedReason
        };

        foreach (var reason in skipped.Where(x => !string.IsNullOrWhiteSpace(x)))
        {
            logger.LogWarning("Bagian seeder master data IGD dilewati: {Reason}", reason);
        }
    }

    // Seeder yang gagal ketika `Seeders:ContinueOnFailure` menyala. Dilaporkan sekali lagi
    // sebagai ringkasan sesudah seluruh seeder selesai, karena satu baris log di tengah ratusan
    // baris startup terlalu mudah terlewat.
    var seederYangGagal = new List<string>();

    // Boleh melanjutkan startup ketika satu seeder gagal.
    //
    // OPT-IN, dan bawaannya `false` supaya perilaku setiap lingkungan yang sudah berjalan tidak
    // berubah diam-diam oleh perubahan ini.
    //
    // DIABAIKAN DI PRODUCTION, mengikuti pola `Security:Authorization:Enabled`: kemudahan
    // pengembangan tidak boleh melemahkan produksi. Rumah sakit yang berjalan dengan data master
    // separuh terisi lebih berbahaya daripada rumah sakit yang menolak boot, karena yang pertama
    // gagal pada saat petugas sedang melayani pasien dan sebabnya tidak terlihat.
    var lanjutkanSaatSeederGagal =
        builder.Configuration.GetValue<bool>("Seeders:ContinueOnFailure")
        && !app.Environment.IsProduction();

    // Catatan polaritas, karena berkas ini memuat dua aturan yang tampak berlawanan.
    //
    // `PermissionRegistryValidator` di bawah justru MENGHENTIKAN startup di luar Production dan
    // hanya mencatat Critical di Production. Itu benar untuk kasusnya: yang diperiksanya anotasi
    // pada source, jadi kegagalannya adalah cacat kode yang harus tertangkap sebelum rilis.
    //
    // Seeder data master berbeda. Kegagalannya hampir selalu berarti basis datanya belum lengkap
    // — tabelnya belum dibuat migration yang belum dijalankan — dan itu keadaan NORMAL pada
    // lingkungan pengembangan, bukan cacat kode. Mematikan seluruh aplikasi karenanya membuat
    // seluruh modul tidak dapat dijalankan hanya karena satu data master milik modul lain belum
    // ada. Karena itu kelonggarannya dibuka untuk pengembangan saja, dan tetap harus diminta
    // secara sadar.
    async Task RunStartupSeederAsync(string seederName, Func<Task> seed)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await seed();
        }
        catch (Exception ex) when (lanjutkanSaatSeederGagal)
        {
            stopwatch.Stop();
            seederYangGagal.Add(seederName);

            // Error, bukan Warning: ini bukan hal yang boleh dianggap wajar. Yang berubah hanya
            // bahwa startup tidak ikut mati — bukan bahwa kegagalannya menjadi tidak penting.
            Log.Error(
                ex,
                "[StartupSeed] {Seeder} GAGAL setelah {ElapsedMilliseconds} ms. Startup " +
                "dilanjutkan karena Seeders:ContinueOnFailure menyala pada lingkungan {Environment}. " +
                "Data master yang disiapkan seeder ini TIDAK tersedia, sehingga fitur yang " +
                "bergantung padanya akan gagal saat dipakai.",
                seederName,
                stopwatch.ElapsedMilliseconds,
                app.Environment.EnvironmentName);

            return;
        }

        stopwatch.Stop();
        Log.Information("[StartupSeed] {Seeder} completed in {ElapsedMilliseconds} ms", seederName, stopwatch.ElapsedMilliseconds);
    }

    Log.Information(
        "Starting {Application} {BackendVersion} in {Environment} environment. RuntimeRole={RuntimeRole}.",
        appName,
        appVersion,
        app.Environment.EnvironmentName,
        runtimeRole
    );

    var uploadRootPath = builder.Configuration["FileStorage:UploadRootPath"];
    var publicRequestPath = builder.Configuration["FileStorage:PublicRequestPath"] ?? "/uploads";

    if (!string.IsNullOrWhiteSpace(publicRequestPath))
    {
        publicRequestPath = publicRequestPath.Replace("\\", "/").Trim();

        if (!publicRequestPath.StartsWith('/'))
        {
            publicRequestPath = "/" + publicRequestPath;
        }

        publicRequestPath = publicRequestPath.TrimEnd('/');
    }

    if (!string.IsNullOrWhiteSpace(uploadRootPath))
    {
        uploadRootPath = uploadRootPath.Trim();

        if (!Path.IsPathRooted(uploadRootPath))
        {
            uploadRootPath = Path.Combine(app.Environment.ContentRootPath, uploadRootPath);
        }

        uploadRootPath = Path.GetFullPath(uploadRootPath);

        Directory.CreateDirectory(uploadRootPath);

        // BE-HRD-397 / HRD-DEC-053: dokumen personal dan ijazah pegawai tidak boleh terbuka lewat
        // URL statis tanpa login. Berkas di bawah human-resource/workforce hanya disajikan oleh
        // endpoint unduh yang memeriksa hak akses dan kerahasiaan
        // (/workforce-profiles/{id}/documents/{docId}/file, /educations/{eduId}/file).
        var protectedWorkforceFilePath = new PathString($"{publicRequestPath}/human-resource/workforce");
        // BE-HRD-432: PDF SPK/RKK (nama nakes + rincian kewenangan) hanya lewat endpoint unduh berizin
        // /credentialing/spk-rkk/{id}/files; gambar QR (hanya berisi hash) tetap boleh statis.
        var protectedSpkRkkFilePath = new PathString($"{publicRequestPath}/storage/spk-rkk");
        app.Use(async (context, next) =>
        {
            if (context.Request.Path.StartsWithSegments(protectedWorkforceFilePath, StringComparison.OrdinalIgnoreCase)
                || context.Request.Path.StartsWithSegments(protectedSpkRkkFilePath, StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }

            await next();
        });

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(uploadRootPath),
            RequestPath = publicRequestPath
        });
    }

    app.UseForwardedHeaders();

    var enableRequestLogging = builder.Configuration.GetValue<bool?>(
        "SerilogSettings:EnableRequestLogging"
    ) ?? true;

    if (enableRequestLogging)
    {
        var slowRequestMs = builder.Configuration.GetValue<double?>(
            "SerilogSettings:SlowRequestThresholdMs"
        ) ?? 3000;

        app.UseSerilogRequestLogging(options =>
        {
            options.MessageTemplate =
                builder.Environment.IsDevelopment()
                    ? "\n[{RequestMethod}] {RequestPath} => {StatusCode} ({Elapsed:0.0} ms)\n"
                    : "{DisplayMessage}";

            options.GetLevel = (httpContext, elapsed, exception) =>
            {
                if (exception != null || httpContext.Response.StatusCode >= 500)
                {
                    return Serilog.Events.LogEventLevel.Error;
                }

                if (httpContext.Response.StatusCode >= 400)
                {
                    return Serilog.Events.LogEventLevel.Warning;
                }

                return Serilog.Events.LogEventLevel.Information;
            };

            options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
            {
                var endpoint = httpContext.GetEndpoint();

                var userId =
                    httpContext.User.FindFirst("user_id")?.Value ??
                    httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

                var userName =
                    httpContext.User.FindFirst("username")?.Value ??
                    httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;

                var email =
                    httpContext.User.FindFirst("email")?.Value ??
                    httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

                var ip =
                    httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',')[0].Trim();

                if (string.IsNullOrWhiteSpace(ip))
                {
                    ip = httpContext.Request.Headers["X-Real-IP"].FirstOrDefault();
                }

                if (string.IsNullOrWhiteSpace(ip))
                {
                    ip = httpContext.Connection.RemoteIpAddress?.ToString();
                }

                var userAgent = httpContext.Request.Headers["User-Agent"].FirstOrDefault() ?? "-";
                var lang = httpContext.Request.Headers["Accept-Language"].FirstOrDefault() ?? "-";
                var client = BuildClientInfo(userAgent);

                diagnosticContext.Set("TraceId", httpContext.TraceIdentifier);
                diagnosticContext.Set("RemoteIpAddress", ip);
                diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
                diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
                diagnosticContext.Set("UserId", userId);
                diagnosticContext.Set("UserName", userName);
                diagnosticContext.Set("Email", email);
                diagnosticContext.Set("Client", client);
                diagnosticContext.Set("Lang", lang);
                diagnosticContext.Set("EndpointName", endpoint?.DisplayName);

                diagnosticContext.Set("LogType", "HttpRequest");
                diagnosticContext.Set("EventCode", "HTTP_REQUEST");
                diagnosticContext.Set("Module", "HTTP");
                diagnosticContext.Set("Action", httpContext.Request.Method);
                diagnosticContext.Set("Path", httpContext.Request.Path.ToString());
                diagnosticContext.Set("Method", httpContext.Request.Method);
                diagnosticContext.Set("StatusCode", httpContext.Response.StatusCode);

                // Elapsed asli tetap otomatis masuk dari Serilog sebagai property Elapsed.
                // Untuk DisplayMessage, kita isi 0 dulu karena nilai elapsed final dihitung internal middleware.
                // Di Grafana nanti tetap ada property Elapsed asli dari Serilog.
                diagnosticContext.Set("DisplayMessage", BuildHttpDisplayMessage(httpContext, 0));
            };
        });

        // rawat-jalan BE-RJP-012 (INV-RP-05): kode link konfirmasi ada di path, jadi path disamarkan
        // sesudah pipeline selesai dan sebelum log permintaan di atas ditulis.
        app.Use(async (context, next) =>
        {
            try
            {
                await next();
            }
            finally
            {
                PriorityReservationArrivalController.RedactRequestPath(context);
                // crm-membership BE-CRM-122 (NFR-018): token survei publik ada di path.
                QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Controllers.CrmSurveyPublicController.RedactRequestPath(context);
            }
        });
    }

    // crm-membership BE-CRM-122 (NFR-018): token survei publik ada di path. Scope log RequestPath tersamar dan path
    // tersamar untuk seluruh sisa pipeline, termasuk log galat GlobalExceptionMiddleware di bawah.
    app.Use(QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Controllers.CrmSurveyPublicController.ProtectTokenAsync);

    app.UseMiddleware<GlobalExceptionMiddleware>();

    app.MapHealthChecks("/health");

    if (builder.Configuration.GetValue("OperatingRoom:RelaxClinicalRules", false))
    {
        if (app.Environment.IsProduction())
        {
            Log.Warning(
                "[Security] OperatingRoom:RelaxClinicalRules bernilai true, tetapi DIABAIKAN " +
                "karena lingkungan ini produksi. Aturan pelaku klinis tetap berjalan penuh.");
        }
        else
        {
            Log.Warning(
                "[Security] ATURAN KLINIS MODUL OPERASI DILEPAS pada lingkungan {Environment}. " +
                "Siapa pun dapat membuat permintaan atas nama dokter lain, memulai operasi, dan " +
                "memberi ketiga sign-off sendirian. Kesiapan tidak lagi menunggu consent maupun " +
                "checklist. Kembalikan dengan OperatingRoom:RelaxClinicalRules = false sebelum " +
                "menguji keselamatan atau menyerahkan lingkungan ini kepada orang lain.",
                app.Environment.EnvironmentName);
        }
    }

    // Peringatan mencolok bila pemeriksaan hak akses sedang dimatikan, supaya keadaan ini
    // tidak berlalu tanpa disadari dan tidak ikut terbawa saat lingkungan disalin.
    if (!builder.Configuration.GetValue("Security:Authorization:Enabled", true))
    {
        if (app.Environment.IsProduction())
        {
            Log.Warning(
                "[Security] Security:Authorization:Enabled bernilai false, tetapi DIABAIKAN " +
                "karena lingkungan ini produksi. Pemeriksaan hak akses tetap berjalan penuh.");
        }
        else
        {
            Log.Warning(
                "[Security] PEMERIKSAAN HAK AKSES DIMATIKAN pada lingkungan {Environment}. " +
                "Setiap pengguna yang berhasil login dapat membuka dan mengubah apa pun. " +
                "Nyalakan kembali dengan Security:Authorization:Enabled = true sebelum " +
                "menguji hak akses atau menyerahkan lingkungan ini kepada orang lain.",
                app.Environment.EnvironmentName);
        }
    }

    if (runVersionRegistration)
    {
        await RunStartupSeederAsync("AppVersionSeeder", () => AppVersionSeeder.SeedAsync(app.Services));
    }

    if (runWebRuntime)
    {
        await RunStartupSeederAsync("DefaultWorkScheduleSeeder", () => DefaultWorkScheduleSeeder.SeedAsync(app.Services));
        // BE-HRD-239 (10 Nov 2026): 5 aturan pelatihan wajib STARKES KPS 8 dipindah dari daftar in-memory service ke data awal database.
        await RunStartupSeederAsync("MandatoryTrainingRuleSeeder", () => MandatoryTrainingRuleSeeder.SeedAsync(app.Services));
        await RunStartupSeederAsync("SuperAdminSeeder", () => SuperAdminSeeder.SeedAsync(app.Services));
        // PLAN-REPAIR-024 putaran 3: aktor job otomatis (HumanResource:AttendanceScheduler:SystemActorUserId).
        await RunStartupSeederAsync("SystemSchedulerAccountSeeder", () => SystemSchedulerAccountSeeder.SeedAsync(app.Services));
        await RunStartupSeederAsync("FinanceApprovalRoleSeeder", () => FinanceApprovalRoleSeeder.SeedAsync(app.Services));
        // Konsolidasi kode modul Farmasi WAJIB mendahului AccessMenuSeeder. Seeder registry
        // mengenali baris dari pasangan (ModuleId, ControllerName); kalau perpindahan modulnya
        // belum terjadi, ia membuat baris baru ber-Id baru dan menutup yang lama, sehingga
        // seluruh SysAccessPolicy Farmasi kehilangan acuan tanpa satu pun galat.
        await RunStartupSeederAsync("PharmacyModuleCodeConsolidationSeeder",
            () => PharmacyModuleCodeConsolidationSeeder.SeedAsync(app.Services));
        // ISS-BKC-004-01: delapan controller Billing terpecah ke tujuh kode modul berbeda
        // dengan nama tampilan yang sama persis, sehingga layar Manajemen Role menampilkan
        // delapan kartu "Billing" yang tidak bisa dibedakan. Alasan WAJIB mendahului
        // AccessMenuSeeder sama persis dengan Farmasi di atas - lihat dokumentasi
        // BillingModuleCodeConsolidationSeeder.
        await RunStartupSeederAsync("BillingModuleCodeConsolidationSeeder",
            () => BillingModuleCodeConsolidationSeeder.SeedAsync(app.Services));
        await RunStartupSeederAsync("AccessMenuSeeder", () => AccessMenuSeeder.SeedAsync(app.Services));
        // BE-RWI-177 / data awal E8: salin hak OperatingRoomHandover : Update → : Send pada peran yang
        // sama, sekali jalan. Hak : Receive TIDAK disalin (RWI-DEC-189). Wajib sesudah AccessMenuSeeder.
        await RunStartupSeederAsync("OperatingRoomHandoverPermissionSeeder",
            () => OperatingRoomHandoverPermissionSeeder.SeedAsync(app.Services));
        // BE-LAB-102 / LAB-DEC-274: peran pemegang LabOrder : Hold memperoleh LabOrder : Reschedule,
        // sekali jalan (pencabutan admin tidak dipulihkan). Wajib sesudah AccessMenuSeeder.
        await RunStartupSeederAsync("LabOrderReschedulePermissionSeeder",
            () => LabOrderReschedulePermissionSeeder.SeedAsync(app.Services));
        // BE-LAB-104 / LAB-PERM-v1 rev 19 21.4: pemegang LabOrder : Hold memperoleh LabPatientResult : Send
        // dan : Print, sekali jalan per aksi; Approve tidak pernah. Wajib sesudah AccessMenuSeeder.
        await RunStartupSeederAsync("LabPatientResultPermissionSeeder",
            () => LabPatientResultPermissionSeeder.SeedAsync(app.Services));
        // BE-LAB-113 / LAB-PERM-v1 rev 22 24.3: hak S5 nilai kritis disalin dari pemegang aksi sumber,
        // sekali jalan per aksi; LabCriticalBound : Approve tidak pernah. Wajib sesudah AccessMenuSeeder.
        await RunStartupSeederAsync("LabCriticalEventPermissionSeeder",
            () => LabCriticalEventPermissionSeeder.SeedAsync(app.Services));
        // BE-LAB-122 / LAB-PERM-v1 rev 23 25.4: hak S6-1 koreksi hasil disalin dari pemegang aksi sumber,
        // sekali jalan per aksi; Approve hanya dari pemegang Release. Wajib sesudah AccessMenuSeeder.
        await RunStartupSeederAsync("LabResultCorrectionPermissionSeeder",
            () => LabResultCorrectionPermissionSeeder.SeedAsync(app.Services));
        // BE-BKC-088 / BKC-DEC-162: hak akses awal Supervisor Kasir pada modul tinjauan void biaya admin. Wajib sesudah AccessMenuSeeder.
        await RunStartupSeederAsync("BillingSupersededItemReviewPermissionSeeder",
            () => BillingSupersededItemReviewPermissionSeeder.SeedAsync(app.Services));
        // Data induk OPERASIONAL Laboratorium. Keduanya sengaja tetap berdiri: alasan penolakan
        // wadah dan jenis specimen adalah data yang dibutuhkan modul sejak hari pertama, bukan data
        // contoh. Environment baru yang berangkat tanpa keduanya akan menolak setiap penerimaan
        // wadah tanpa sebab yang dapat dipilih petugas.
        //
        // Hanya LabDummyDataSeeder yang dicabut 2026-09-17 atas instruksi pemilik modul — ia memang
        // data CONTOH, mati secara bawaan dan menolak berjalan di produksi.
        await RunStartupSeederAsync("LabRejectionReasonSeeder", () => LabRejectionReasonSeeder.SeedAsync(app.Services));
        await RunStartupSeederAsync("LabSpecimenTypeSeeder", () => LabSpecimenTypeSeeder.SeedAsync(app.Services));

        // Data induk Patologi Anatomi: golongan, ruas isian, dan keberlakuannya. Ketiganya TETAP —
        // isinya datang dari LAB-EVD-003 bagian 5.6, bukan dari kebiasaan satu rumah sakit.
        //
        // Data induk KEEMPAT — pemetaan jenis pemeriksaan ke golongan — sengaja TIDAK diseed; ia
        // bergantung katalog rumah sakit yang bersangkutan dan diisi kepala instalasi. Selama ia
        // kosong, formulir hasil Patologi Anatomi kosong sama sekali (INV-39), dan seeder ini
        // menuliskan peringatan penyalaan untuk keadaan itu.
        await RunStartupSeederAsync("LabPathologyMasterDataSeeder", () => LabPathologyMasterDataSeeder.SeedAsync(app.Services));
        await RunStartupSeederAsync("LabSpecimenDetailTypeSeeder", () => LabSpecimenDetailTypeSeeder.SeedAsync(app.Services));

        await RunStartupSeederAsync("LabDisciplineSettingSeeder", () => LabDisciplineSettingSeeder.SeedAsync(app.Services));

        // Data master Radiologi. Mengisi alat pencitraan dan butir keselamatan, lalu menyusun
        // usulan aturan keselamatan sebagai DRAF — tidak pernah Active. Aturan yang menentukan
        // kapan pasien boleh disinari hanya berlaku setelah disahkan penanggung jawab klinis
        // (RJ-BIL-DEC-014, DEC-RAD-005).
        await RunStartupSeederAsync("RadiologyMasterDataSeeder", () => RadiologyMasterDataSeeder.SeedAsync(app.Services));

        // HMD-BP-001, BE-HMD-03. Data master awal Hemodialisa: unit HD, tindakan hemodialisis, dua belas
        // butir checklist Pra-HD yang SELURUHNYA tidak boleh dilewati (HMD-ASM-001), lima butir kesiapan
        // unit, dan satu baris pengaturan unit. Idempoten — baris yang sudah ada tidak diisi ulang.
        await RunStartupSeederAsync("HemodialysisMasterDataSeeder", () => HemodialysisMasterDataSeeder.SeedAsync(app.Services));

        // RHB-BP-001, BE-RHB-005. Konfigurasi awal Rehab Medik: empat disiplin (seluruhnya tidak aktif
        // dan tanpa profesi sampai admin memetakan profesi HR) serta peta jenis instrumen asesmen.
        // Idempoten — baris yang sudah ada atau sudah dihapus admin tidak diisi ulang.
        await RunStartupSeederAsync("RehabilitationMasterDataSeeder", () => RehabilitationMasterDataSeeder.SeedAsync(app.Services));

        // PBJ-BP-001, BE-PBJ-003. Data awal master Pengadaan: empat jenis pengadaan, kategori UMUM,
        // dan sumber dana OPERASIONAL/INVESTASI. Idempoten; data yang diubah atau dihapus admin tidak diisi ulang.
        await RunStartupSeederAsync("ProcurementMasterDataSeeder", () => QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Seeders.ProcurementMasterDataSeeder.SeedAsync(app.Services));

        // PBJ-BP-001, BE-PBJ-VD-001. Data awal master vendor: lima jenis dokumen legalitas dan tiga kriteria
        // penilaian kategori UMUM (nilai awal, final dari SOP). Dokumen wajib per kategori sengaja kosong
        // (PBJ-DEC-061). Dijalankan sesudah master Pengadaan karena kriteria menunjuk kategori UMUM. Idempoten.
        await RunStartupSeederAsync("ProcurementVendorMasterSeeder", () => QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Seeders.ProcurementVendorMasterSeeder.SeedAsync(app.Services));

        // PBJ-BP-001, BE-PBJ-PS-001. Data awal master pemilihan penyedia: dua metode CONTOH (IsSample, bukan SOP —
        // PBJ-DEC-069), enam jenis dokumen paket, dan empat dokumen wajib. Dijalankan sesudah master Pengadaan karena
        // dokumen wajib menunjuk jenis SERVICE dan ASSET. Idempoten.
        await RunStartupSeederAsync("ProcurementSourcingMasterSeeder", () => QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Seeders.ProcurementSourcingMasterSeeder.SeedAsync(app.Services));

        // PBJ-BP-001, BE-PBJ-KP-001. Data awal master kontrak dan pelaksanaan: dua aturan SPK/Kontrak CONTOH (IsSample,
        // bukan SOP — PBJ-OQ-042) untuk semua metode. Idempoten. Membutuhkan migration AddProcurementContractMasterData.
        await RunStartupSeederAsync("ProcurementContractMasterSeeder", () => QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.Seeders.ProcurementContractMasterSeeder.SeedAsync(app.Services));

        // PBJ-BP-001, BE-PBJ-005, BE-PBJ-VD-001, BE-PBJ-PS-001, BE-PBJ-KP-001. Kerangka tiga belas definisi approval
        // Pengadaan pada mesin workflow bersama (termasuk PBJ-VND-BLOKIR/BUKA, PBJ-PKT-PERSIAPAN/PENETAPAN, dan PBJ-KTR*),
        // dibuat TIDAK AKTIF sampai admin mengisi jabatan penyetuju sesuai SOP (PBJ-OQ-019). Idempoten.
        await RunStartupSeederAsync("WorkflowCategorySeeder", () => QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Seeders.WorkflowCategorySeeder.SeedAsync(app.Services));
        await RunStartupSeederAsync("ProcurementWorkflowDefinitionSeeder", () => QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Seeders.ProcurementWorkflowDefinitionSeeder.SeedAsync(app.Services));

        // HRD-BP-001, BE-HRD-374 (kontrak v28, HRD-DEC-224). Definisi workflow "Persetujuan Perjalanan Dinas"
        // dengan satu tahap atasan langsung pemohon, dibuat AKTIF karena tahap itu tidak butuh isian admin
        // (HRD-Q-222). Idempoten; definisi atau tahap yang diubah/dihapus admin tidak ditimpa.
        await RunStartupSeederAsync("BusinessTravelWorkflowDefinitionSeeder", () => QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Seeders.BusinessTravelWorkflowDefinitionSeeder.SeedAsync(app.Services));
        // PLAN-REPAIR-048. Master perjalanan dinas dan klaim, serta alur penyesuaian saldo cuti. Idempoten; isian admin tidak ditimpa.
        await RunStartupSeederAsync("TravelMasterDataSeeder", () => QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Seeders.TravelMasterDataSeeder.SeedAsync(app.Services));
        await RunStartupSeederAsync("LeaveManagementDefaultsSeeder", () => QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Seeders.LeaveManagementDefaultsSeeder.SeedAsync(app.Services));

        // MCU-BP-001, BE-MCU-004. Kategori kelayakan dan jenis Pemeriksaan MCU USULAN — bertanda
        // belum diratifikasi pada keterangannya (MCU-OQ-002/003). Idempoten; isian yang sudah
        // diubah admin tidak ditimpa.
        await RunStartupSeederAsync("McuReferenceDataSeeder", () => McuReferenceDataSeeder.SeedAsync(app.Services));

        // OPT-BP-001, BE-OPT-001/004. Satu unit layanan Optik (ServiceUnitType.Optical, SU-OPT-001) dan satu
        // OptSetting bawaan. Idempoten; nilai yang sudah diubah admin tidak disentuh. Bila migration
        // AddOpticalManagement belum diterapkan, pengaturan dilewati dengan peringatan (startup tidak mati).
        await RunStartupSeederAsync("OptReferenceDataSeeder", () => OptReferenceDataSeeder.SeedAsync(app.Services));

        // crm-membership revisi 2, BE-CRM-101. Tujuh kategori pengaduan (G-06), tiga target tingkat (CRM-DEC-059),
        // pengaturan DEFAULT, dan satu kuesioner Aktif per jenis kedatangan (9 unsur IKM Permenpan RB 14/2017, NPS,
        // komentar). Idempoten; isian yang diubah atau dihapus admin tidak ditimpa. Bila migration
        // AddCrmFoundationComplaintSurvey belum diterapkan, dilewati dengan peringatan (startup tidak mati).
        await RunStartupSeederAsync("CrmMasterDataSeeder", () => QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Seeders.CrmMasterDataSeeder.SeedAsync(app.Services));

        // RM-BP-001, BE-37. Sebelas profil dokumen wajib awal (A4.8) — bukan SOP rumah sakit
        // (RM-DEC-047). Idempoten; profil yang sudah diubah petugas rekam medis tidak ditimpa.
        await RunStartupSeederAsync("MedicalRecordCompletenessProfileSeeder",
            () => MedicalRecordCompletenessProfileSeeder.SeedAsync(app.Services));

        // Gerbang integritas permission (Phase A0).
        //
        // Menyandingkan setiap [AccessPermission] dengan baris registry yang benar-benar dibuat
        // seeder. Selisih di antara keduanya menghasilkan 403 permanen yang tidak dapat diperbaiki
        // admin, dan tidak terlihat saat diuji dengan SuperAdmin karena SuperAdmin melewati seluruh
        // pemeriksaan.
        //
        // Sengaja dijalankan SESUDAH seluruh seeder registry, termasuk RadiologyMasterDataSeeder,
        // supaya yang diperiksa adalah keadaan akhir registry — bukan keadaan setengah jadi.
        //
        // Di luar Production kegagalan menghentikan startup supaya ketahuan sebelum rilis. Di
        // Production ia hanya mencatat Critical: rumah sakit tidak boleh gagal boot karena satu
        // anotasi yang salah.
        using (var permissionValidationScope = app.Services.CreateScope())
        {
            var permissionRegistryValidator = permissionValidationScope.ServiceProvider
                .GetRequiredService<PermissionRegistryValidator>();

            permissionRegistryValidator.ValidateAndReport(
                throwOnFailure: !app.Environment.IsProduction());
        }


        // Data induk contoh Laboratorium. Mati secara bawaan dan menolak berjalan di produksi.
        var runLabDummySeed = builder.Configuration.GetValue<bool>("Seeders:RunLabDummySeed");


        // BE-RWI-107 / RWI-DEC-124 butir 4.
        // Instrumen dan formulir klinis awal sebagai DRAFT — tidak pernah
        // disahkan oleh seeder.
        await RunStartupSeederAsync(
            "ClinicalInstrumentDraftSeeder",
            () => ClinicalInstrumentDraftSeeder.SeedAsync(app.Services));

    // RJ-DOC-REV-BE-006 — kelompok ICD Diagnosa (DTD) dan pemetaannya ke MstDiagnosis.
    // Idempoten; sesudah impor pertama hanya diagnosa yang kelompoknya masih kosong diperiksa.
    await RunStartupSeederAsync(
        "IcdDiagnosisGroupSeeder",
        () => IcdDiagnosisGroupSeeder.SeedAsync(app.Services));

    // Master data 3S asuhan keperawatan (SDKI, SLKI, SIKI) — 10 diagnosa prioritas rawat inap.
    await RunStartupSeederAsync(
        "MstNursingDiagnosisSeeder",
        () => MstNursingDiagnosisSeeder.SeedAsync(app.Services));

    // Master data tindakan harian keperawatan rawat inap (19 tindakan standar RS)
    await RunStartupSeederAsync(
        "MstDailyNursingActionSeeder",
        () => MstDailyNursingActionSeeder.SeedAsync(app.Services));

    // BE-RWI-173 / data awal E8: butir persiapan bedah empat kelompok RWI-DEC-173. Idempoten,
    // menolak berjalan di Production — isi checklist produksi disahkan pemilik klinis.
    await RunStartupSeederAsync(
        "SurgicalPreparationItemSeeder",
        () => SurgicalPreparationItemSeeder.SeedAsync(app.Services));

    // LabDummyDataSeeder DICABUT 2026-09-17 atas instruksi pemilik modul, dan berkasnya
    // dihapus pada commit 0bc921b0. Pemanggilnya sempat hidup kembali lewat merge
    // 4ba789b2 dari QuilvianIntegrationBackend — cabang itu belum menerima pencabutannya —
    // sehingga HEAD memanggil kelas yang tidak ada pada kedua sisi merge dan GAGAL DIBUILD.
    // Dicabut ulang 2026-09-22 supaya instruksi pemilik modul kembali berlaku.
    //
    // Pengaturan `Seeders:RunLabDummySeed` dibiarkan ada pada appsettings dan nol dibaca.
    // Mencabutnya adalah perubahan konfigurasi milik pemilik modul, bukan perbaikan build.

        // BE-RWI-186: master Rawat Inap (pengaturan, butir penutupan, butir serah terima STPB-*,
        // nilai cetak V1). Bawaannya mati supaya menjalankan aplikasi tidak otomatis menulis ke
        // basis data bersama; di produksi seeder menolak walaupun konfigurasinya dinyalakan.
        if (builder.Configuration.GetValue<bool>("Seeders:RunInpatientMasterDataSeed"))
        {
            await RunStartupSeederAsync(
                "InpatientMasterDataSeeder",
                () => SeedInpatientMasterDataAsync(app.Services, app.Environment.EnvironmentName));
        }

        // BE-IGD-003: master IGD (level triase, indikator, cara kedatangan, jenis kasus, jenis tindak lanjut,
        // pengaturan). Bawaannya mati supaya menjalankan aplikasi tidak otomatis menulis ke basis data bersama;
        // seeder hanya menambah kode yang belum ada dan tidak pernah menimpa.
        if (builder.Configuration.GetValue<bool>("Seeders:RunEmergencyMasterDataSeed"))
        {
            await RunStartupSeederAsync(
                "EmergencyMasterDataSeeder",
                () => SeedEmergencyMasterDataAsync(app.Services));
        }

        var runOperatingRoomDemoSeed =
            builder.Configuration.GetValue<bool>("Seeders:RunOperatingRoomDemoSeed");

        if (runOperatingRoomDemoSeed)
        {
            await RunStartupSeederAsync(
                "OperatingRoomDemoSeeder",
                () => SeedOperatingRoomDemoAsync(
                    app.Services,
                    app.Environment,
                    builder.Configuration));
        }

        var runPrescriptionReviewCriterionSeed =
        builder.Configuration.GetValue<bool>(
            "Seeders:RunPrescriptionReviewCriterionSeed");

        if (runPrescriptionReviewCriterionSeed)
        {
            await RunStartupSeederAsync(
                "PrescriptionReviewCriterionSeeder",
                () => SeedPrescriptionReviewCriteriaAsync(app.Services));
        }

        if (builder.Configuration.GetValue<bool>("Seeders:RunCategoryTypeSeed"))
        {
            await RunStartupSeederAsync(
                "CategoryTypeSeeder",
                () => SeedCategoryTypesAsync(app.Services));
        }

        var runDrugStorageLocationSeed =
            builder.Configuration.GetValue<bool>(
                "Seeders:RunDrugStorageLocationSeed");

        if (runDrugStorageLocationSeed)
        {
            await RunStartupSeederAsync(
                "DrugStorageLocationSeeder",
                () => SeedDrugStorageLocationsAsync(app.Services));
        }

        // PLAN-REPAIR-051 M13: tiga komite kredensial bawaan. Fungsinya sudah ada tetapi tidak pernah dipanggil, sehingga
        // permohonan kredensial tidak bisa dibuat. Hanya menambah komite yang belum ada.
        await RunStartupSeederAsync(
            "CredentialingCommitteeSeeder",
            async () =>
            {
                await using var committeeScope = app.Services.CreateAsyncScope();
                await committeeScope.ServiceProvider
                    .GetRequiredService<QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services.ICredentialingCommitteeService>()
                    .EnsureDefaultCommitteesExistAsync(Guid.Empty);
            });

        await RunStartupSeederAsync(
            "WorkforcePlanningRuntimeDevSeeder",
            () => WorkforcePlanningRuntimeDevSeeder.SeedAsync(app.Services));

        await RunStartupSeederAsync(
            "OnboardingRuntimeDevSeeder",
            () => OnboardingRuntimeDevSeeder.SeedAsync(app.Services));

        // Sesudah DrugStorageLocationSeeder karena saldonya ditempatkan di GDG-023 (RJ-DOC-DEC-091).
        var runPharmacyOpeningStockSeed =
            builder.Configuration.GetValue<bool>(
                "Seeders:RunPharmacyOpeningStockSeed");

        if (runPharmacyOpeningStockSeed)
        {
            await RunStartupSeederAsync(
                "PharmacyOpeningStockSeeder",
                () => SeedPharmacyOpeningStockAsync(app.Services, app.Environment));
        }

        // Seed Awal Saja
        // var icd10FolderPath = Path.Combine(
        //     app.Environment.ContentRootPath,
        //     "SeedData",
        //     "ICD10"
        // );

        // await Icd10DiagnosisSeeder.SeedAsync(app.Services, icd10FolderPath);

        var runIcdSeed = builder.Configuration.GetValue<bool>("Seeders:RunIcdSeed");
        var icdSeedPath = builder.Configuration["Seeders:IcdFolderPath"];

        if (runIcdSeed && !string.IsNullOrWhiteSpace(icdSeedPath))
        {
            await Icd10DiagnosisSeeder.SeedAsync(app.Services, icdSeedPath);
        }
    }

    // Ringkasan seeder yang dilewati karena gagal. Tanpa ini, kegagalannya terkubur di antara
    // ratusan baris log startup dan aplikasi tampak sehat padahal sebagian data master kosong.
    if (seederYangGagal.Count > 0)
    {
        Log.Error(
            "[StartupSeed] {JumlahGagal} seeder GAGAL dan dilewati: {DaftarSeeder}. Aplikasi " +
            "berjalan, tetapi data master yang disiapkan seeder itu tidak tersedia. Penyebab " +
            "paling umum adalah migration yang belum dijalankan pada basis data ini — periksa " +
            "__EFMigrationsHistory terhadap berkas di Migrations/ sebelum menyimpulkan ada cacat " +
            "kode. Matikan Seeders:ContinueOnFailure untuk kembali menggagalkan startup.",
            seederYangGagal.Count,
            string.Join(", ", seederYangGagal));
    }

    if (runWebRuntime && app.Environment.IsDevelopment())
    {
        app.UseSwagger();

        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/auth/swagger.json", "01 - Authentication");
            options.SwaggerEndpoint("/swagger/administrator/swagger.json", "02 - Administrator");
            options.SwaggerEndpoint("/swagger/corporate/swagger.json", "03 - Corporate");
            options.SwaggerEndpoint("/swagger/health-services/swagger.json", "04 - Health Services");
            options.SwaggerEndpoint("/swagger/self-services/swagger.json", "05 - Self Services");

            options.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
            options.DefaultModelsExpandDepth(-1);
            options.DisplayRequestDuration();
        });

        app.MapGet("/docs", async context =>
        {
            context.Response.ContentType = "text/html; charset=utf-8";
            await context.Response.WriteAsync(BuildDocsIndexHtml());
        });

        app.MapGet("/docs/auth", async context =>
        {
            context.Response.ContentType = "text/html; charset=utf-8";

            await context.Response.WriteAsync(BuildRedocHtml(
                "Quilvian Authentication API Documentation",
                "Dokumentasi API Authentication Quilvian System.",
                "/swagger/auth/swagger.json"
            ));
        });

        app.MapGet("/docs/administrator", async context =>
        {
            context.Response.ContentType = "text/html; charset=utf-8";

            await context.Response.WriteAsync(BuildRedocHtml(
                "Quilvian Administrator API Documentation",
                "Dokumentasi API Administrator Quilvian System.",
                "/swagger/administrator/swagger.json"
            ));
        });

        app.MapGet("/docs/corporate", async context =>
        {
            context.Response.ContentType = "text/html; charset=utf-8";

            await context.Response.WriteAsync(BuildRedocHtml(
                "Quilvian Corporate API Documentation",
                "Dokumentasi API Corporate Quilvian System.",
                "/swagger/corporate/swagger.json"
            ));
        });

        app.MapGet("/docs/health-services", async context =>
        {
            context.Response.ContentType = "text/html; charset=utf-8";

            await context.Response.WriteAsync(BuildRedocHtml(
                "Quilvian Health Services API Documentation",
                "Dokumentasi API Health Services Quilvian System.",
                "/swagger/health-services/swagger.json"
            ));
        });

        app.MapGet("/docs/self-services", async context =>
        {
            context.Response.ContentType = "text/html; charset=utf-8";

            await context.Response.WriteAsync(BuildRedocHtml(
                "Quilvian Self Services API Documentation",
                "Dokumentasi API Self Services Quilvian System.",
                "/swagger/self-services/swagger.json"
            ));
        });
    }

    app.UseHttpsRedirection();

    app.UseCors("FrontendCorsPolicy");

    app.UseAuthentication();
    app.UseAuthorization();

    // PLAN-REPAIR-042 — sesudah otorisasi agar sesi yang tidak sah tetap dijawab 401.
    app.UseMiddleware<InitialPasswordMiddleware>();

    // BE-KSK-002 — setelah autentikasi agar partisi membaca user perangkat Kiosk.
    app.UseRateLimiter();

    if (runWebRuntime)
    {
        app.MapControllers();
        app.MapHub<QueueHub>("/hubs/queues");
        app.MapHub<HrNotificationHub>(HrNotificationHub.RoutePath);
        app.MapHub<BusinessRealtimeHub>(BusinessRealtimeHubDefaults.RoutePath);
    }

    app.Run();

    static string BuildHttpDisplayMessage(HttpContext httpContext, double elapsedMs)
    {
        var now = DateTime.Now;

        var method = httpContext.Request.Method;
        var path = httpContext.Request.Path.ToString();
        var statusCode = httpContext.Response.StatusCode;

        var level = statusCode >= 500 ? "ERR" :
                    statusCode >= 400 ? "WRN" :
                    "INF";

        var message = statusCode >= 500 ? "Request gagal karena server error." :
                      statusCode >= 400 ? "Request gagal karena client error." :
                      "Request berhasil.";

        var userId =
            httpContext.User.FindFirst("user_id")?.Value ??
            httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ??
            "-";

        var userName =
            httpContext.User.FindFirst("username")?.Value ??
            httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value ??
            "-";

        var email =
            httpContext.User.FindFirst("email")?.Value ??
            httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ??
            "-";

        var ip =
            httpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()?.Split(',')[0].Trim();

        if (string.IsNullOrWhiteSpace(ip))
        {
            ip = httpContext.Request.Headers["X-Real-IP"].FirstOrDefault();
        }

        if (string.IsNullOrWhiteSpace(ip))
        {
            ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "-";
        }

        var userAgent = httpContext.Request.Headers["User-Agent"].FirstOrDefault() ?? "-";
        var lang = httpContext.Request.Headers["Accept-Language"].FirstOrDefault() ?? "-";

        var client = BuildClientInfo(userAgent);

        return
            $"{now:yyyy-MM-dd HH:mm:ss} " +
            $"[{level}] HTTP_REQUEST | " +
            $"Module=\"HTTP\" " +
            $"Action=\"{SanitizeLogValue(method)}\" " +
            $"Message=\"{SanitizeLogValue(message)}\" " +
            $"Path=\"{SanitizeLogValue(path)}\" " +
            $"StatusCode=\"{statusCode}\" " +
            $"ElapsedMs=\"{elapsedMs:0.0000}\" " +
            $"| ------> " +
            $"UserId=\"{SanitizeLogValue(userId)}\" " +
            $"User=\"{SanitizeLogValue(userName)}\" " +
            $"Email=\"{SanitizeLogValue(email)}\" " +
            $"Ip=\"{SanitizeLogValue(ip)}\" " +
            $"Client=\"{SanitizeLogValue(client)}\" " +
            $"Lang=\"{SanitizeLogValue(lang)}\"";
    }

    static string BuildClientInfo(string userAgent)
    {
        var browser = "Unknown Browser";
        var os = "Unknown OS";
        var device = "Desktop";

        if (string.IsNullOrWhiteSpace(userAgent) || userAgent == "-")
        {
            return "-";
        }

        if (userAgent.Contains("Edg/"))
        {
            browser = "Microsoft Edge";
        }
        else if (userAgent.Contains("Chrome/"))
        {
            browser = "Google Chrome";
        }
        else if (userAgent.Contains("Firefox/"))
        {
            browser = "Mozilla Firefox";
        }
        else if (userAgent.Contains("Safari/") && !userAgent.Contains("Chrome/"))
        {
            browser = "Safari";
        }
        else if (userAgent.Contains("PostmanRuntime"))
        {
            browser = "Postman";
        }

        if (userAgent.Contains("Windows NT 10.0"))
        {
            os = "Windows 10 / Windows 11";
        }
        else if (userAgent.Contains("Windows"))
        {
            os = "Windows";
        }
        else if (userAgent.Contains("Android"))
        {
            os = "Android";
        }
        else if (userAgent.Contains("iPhone") || userAgent.Contains("iPad"))
        {
            os = "iOS / iPadOS";
        }
        else if (userAgent.Contains("Mac OS X"))
        {
            os = "macOS";
        }
        else if (userAgent.Contains("Linux"))
        {
            os = "Linux";
        }

        if (userAgent.Contains("Mobile") || userAgent.Contains("Android") || userAgent.Contains("iPhone"))
        {
            device = "Mobile";
        }
        else if (userAgent.Contains("iPad") || userAgent.Contains("Tablet"))
        {
            device = "Tablet";
        }

        return $"{browser} / {os} / {device}";
    }

    static string SanitizeLogValue(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "-";
        }

        return value
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"")
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Trim();
    }
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly.");
    throw;
}
finally
{
    Log.CloseAndFlush();
}

static LogEventLevel ParseLogEventLevel(string? value, LogEventLevel defaultValue)
{
    return Enum.TryParse(value, ignoreCase: true, out LogEventLevel result)
        ? result
        : defaultValue;
}

static int ParseInt(string? value, int defaultValue)
{
    return int.TryParse(value, out var result)
        ? result
        : defaultValue;
}

static string BuildDocsIndexHtml()
{
    return @"<!doctype html>
<html>
<head>
    <title>Quilvian API Documentation</title>
    <meta charset=""utf-8""/>
    <meta name=""viewport"" content=""width=device-width, initial-scale=1"">
    <style>
        body {
            margin: 0;
            padding: 0;
            font-family: Arial, Helvetica, sans-serif;
            background: #f8fafc;
        }

        .docs-home {
            max-width: 980px;
            margin: 0 auto;
            padding: 48px 24px;
        }

        .docs-title {
            font-size: 32px;
            font-weight: 700;
            color: #0f172a;
            margin-bottom: 8px;
        }

        .docs-subtitle {
            font-size: 16px;
            color: #64748b;
            margin-bottom: 32px;
            line-height: 1.6;
        }

        .docs-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(260px, 1fr));
            gap: 16px;
        }

        .docs-card {
            display: block;
            background: #ffffff;
            border: 1px solid #e2e8f0;
            border-radius: 16px;
            padding: 22px;
            color: #0f172a;
            text-decoration: none;
            box-shadow: 0 8px 24px rgba(15, 23, 42, 0.06);
            transition: all 0.2s ease;
        }

        .docs-card:hover {
            transform: translateY(-2px);
            box-shadow: 0 14px 32px rgba(15, 23, 42, 0.1);
            border-color: #38bdf8;
        }

        .docs-card-title {
            font-size: 18px;
            font-weight: 700;
            margin-bottom: 8px;
        }

        .docs-card-desc {
            font-size: 14px;
            color: #64748b;
            line-height: 1.5;
        }
    </style>
</head>
<body>
    <main class=""docs-home"">
        <div class=""docs-title"">Quilvian System API Documentation</div>
        <div class=""docs-subtitle"">
            Dokumentasi API berbasis OpenAPI untuk kebutuhan internal developer dan integrasi vendor.
            Pilih modul dokumentasi di bawah ini.
        </div>

        <section class=""docs-grid"">
            <a class=""docs-card"" href=""/docs/auth"">
                <div class=""docs-card-title"">Authentication API</div>
                <div class=""docs-card-desc"">
                    Endpoint login, token, profile, dan autentikasi aplikasi.
                </div>
            </a>

            <a class=""docs-card"" href=""/docs/administrator"">
                <div class=""docs-card-title"">Administrator API</div>
                <div class=""docs-card-desc"">
                    Endpoint master data, akses, user, role, dan konfigurasi administrator.
                </div>
            </a>

            <a class=""docs-card"" href=""/docs/corporate"">
                <div class=""docs-card-title"">Corporate API</div>
                <div class=""docs-card-desc"">
                    Endpoint HR, workforce, employee, attendance, dan corporate module.
                </div>
            </a>

            <a class=""docs-card"" href=""/docs/health-services"">
                <div class=""docs-card-title"">Health Services API</div>
                <div class=""docs-card-desc"">
                    Endpoint layanan kesehatan, pasien, kiosk, antrian, klinik, dan clinical flow.
                </div>
            </a>

            <a class=""docs-card"" href=""/docs/self-services"">
                <div class=""docs-card-title"">Self Services API</div>
                <div class=""docs-card-desc"">
                    Endpoint self service, profile, kiosk, dan akses mandiri.
                </div>
            </a>
        </section>
    </main>
</body>
</html>";
}

static string BuildRedocHtml(
    string title,
    string description,
    string specUrl)
{
    var safeTitle = System.Net.WebUtility.HtmlEncode(title);
    var safeDescription = System.Net.WebUtility.HtmlEncode(description);
    var safeSpecUrl = System.Net.WebUtility.HtmlEncode(specUrl);

    return @"<!doctype html>
                <html>
                <head>
                    <title>{{TITLE}}</title>
                    <meta charset=""utf-8""/>
                    <meta name=""viewport"" content=""width=device-width, initial-scale=1"">
                    <meta name=""description"" content=""{{DESCRIPTION}}"">
                    <style>
                        body {
                            margin: 0;
                            padding: 0;
                        }

                        redoc {
                            display: block;
                        }
                    </style>
                </head>
                <body>
                    <redoc
                        spec-url=""{{SPEC_URL}}""
                        required-props-first=""true""
                        sort-props-alphabetically=""true""
                        hide-download-button=""false""
                        expand-responses=""200,201"">
                    </redoc>

                    <script src=""https://cdn.redoc.ly/redoc/latest/bundles/redoc.standalone.js""></script>
                </body>
                </html>"
        .Replace("{{TITLE}}", safeTitle)
        .Replace("{{DESCRIPTION}}", safeDescription)
        .Replace("{{SPEC_URL}}", safeSpecUrl);
}

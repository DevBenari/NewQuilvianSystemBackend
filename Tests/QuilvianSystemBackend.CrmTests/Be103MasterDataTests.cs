using System.Diagnostics;
using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Controllers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Seeders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.AttendanceAndSchedule.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Notification;
using QuilvianSystemBackend.Services.Security;
using QuilvianSystemBackend.Tests.Crm.Infrastructure;

namespace QuilvianSystemBackend.Tests.Crm;

/// <summary>BE-CRM-103 kriteria (1) target baru tidak menyentuh pengaduan lama, (2) VAL-64, (3) izin Update, (4) peringatan unit.</summary>
public class Be103MasterDataTests
{
    private static readonly Guid Actor = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000103");

    private static CrmMasterDataService Service(ApplicationDbContext ctx, bool emailEnabled = true) =>
        new(
            ctx,
            new CrmWorkingDayCalculator(ctx),
            new LoggerService(NullLogger<LoggerService>.Instance, new HttpContextAccessor()),
            Options.Create(new SmtpEmailOptions { Enabled = emailEnabled }));

    private static async Task SeedMasterAsync(TestDatabase db)
    {
        using var ctx = db.CreateContext();
        await CrmMasterDataSeeder.SeedAsync(ctx, NullLogger.Instance);
    }

    private static UpdateCrmSettingRequest ValidSetting(Guid? rowVersion) => new()
    {
        InitialResponseHours = 24,
        ComplaintDueSoonHours = 4,
        SurveyLinkValidityDays = 7,
        SurveySendDelayMinutes = 60,
        SurveySendWindowStart = new TimeOnly(8, 0),
        SurveySendWindowEnd = new TimeOnly(20, 0),
        LowNpsMax = 6,
        LowIkmItemMax = 2,
        MembershipExpiryReminderDays = 30,
        LeadUncontactedDays = 3,
        PostDischargeCallDay = 3,
        CampaignEmailBatchSize = 50,
        ExpectedRowVersion = rowVersion
    };

    // ------------------------------------------------------------------
    // (1) Target baru berlaku untuk pengaduan baru, tidak untuk yang sudah ada
    // ------------------------------------------------------------------

    [Fact]
    public async Task Kriteria1_target_Kuning_menjadi_5_hari_kerja_tidak_mengubah_pengaduan_lama()
    {
        using var db = TestDatabase.Create();
        await SeedMasterAsync(db);

        var received = CrmTime.WibToUtc(new DateOnly(2026, 12, 14), new TimeOnly(10, 0));
        var oldDue = CrmTime.EndOfWibDayUtc(new DateOnly(2026, 12, 17));
        Guid complaintId;
        using (var ctx = db.CreateContext())
        {
            var category = await ctx.MstCrmComplaintCategories.FirstAsync();
            var complaint = new CrmServiceComplaint
            {
                ComplaintNumber = "PGD-000001",
                CategoryId = category.Id,
                Level = CrmComplaintLevel.Yellow,
                IntakeChannel = CrmComplaintIntakeChannel.Direct,
                ReporterType = CrmComplaintReporterType.Anonymous,
                ReceivedAt = received,
                ResolutionDueAt = oldDue,
                Description = "AC kamar 305 rusak"
            };
            ctx.CrmServiceComplaints.Add(complaint);
            await ctx.SaveChangesAsync();
            complaintId = complaint.Id;
        }

        using (var ctx = db.CreateContext())
        {
            var service = Service(ctx);
            var yellow = (await service.GetComplaintLevelTargetsAsync()).Single(x => x.Level == CrmComplaintLevel.Yellow);
            Assert.Equal((3, CrmTargetUnit.WorkingDays), (yellow.ResolutionTargetValue, yellow.ResolutionTargetUnit));

            var updated = await service.UpdateComplaintLevelTargetAsync(CrmComplaintLevel.Yellow, new UpdateCrmComplaintLevelTargetRequest
            {
                DisplayName = yellow.DisplayName,
                ColorHex = "#f9a825",
                ResolutionTargetValue = 5,
                ResolutionTargetUnit = CrmTargetUnit.WorkingDays,
                EscalateToManagement = false,
                ExpectedRowVersion = yellow.RowVersion
            }, Actor);

            Assert.Equal((5, "#F9A825"), (updated.ResolutionTargetValue, updated.ColorHex));
            Assert.NotEqual(yellow.RowVersion, updated.RowVersion);
        }

        using (var check = db.CreateContext())
        {
            var complaint = await check.CrmServiceComplaints.SingleAsync(x => x.Id == complaintId);
            Assert.Equal(oldDue, complaint.ResolutionDueAt);
            var target = await check.MstCrmComplaintLevelTargets.SingleAsync(x => x.Level == CrmComplaintLevel.Yellow);
            Assert.Equal((5, Actor), (target.ResolutionTargetValue, target.UpdateBy));

            // Pengaduan baru yang diterima pada saat yang sama memakai target baru: Senin 14 + 5 = Senin 21 Des.
            var newDue = await new CrmWorkingDayCalculator(check).AddWorkingDaysAsync(received, target.ResolutionTargetValue);
            Assert.Equal(CrmTime.EndOfWibDayUtc(new DateOnly(2026, 12, 21)), newDue.DueAtUtc);
        }
    }

    [Fact]
    public async Task Target_tingkat_RowVersion_lama_409_dan_isian_salah_400()
    {
        using var db = TestDatabase.Create();
        await SeedMasterAsync(db);
        using var ctx = db.CreateContext();
        var service = Service(ctx);
        var red = (await service.GetComplaintLevelTargetsAsync()).Single(x => x.Level == CrmComplaintLevel.Red);

        UpdateCrmComplaintLevelTargetRequest Request(int value, CrmTargetUnit unit, string color = "#C62828", Guid? version = null) => new()
        {
            DisplayName = red.DisplayName, ColorHex = color, ResolutionTargetValue = value, ResolutionTargetUnit = unit,
            EscalateToManagement = true, ExpectedRowVersion = version ?? red.RowVersion
        };

        await Assert.ThrowsAsync<CrmConflictException>(() =>
            service.UpdateComplaintLevelTargetAsync(CrmComplaintLevel.Red, Request(7, CrmTargetUnit.WorkingDays, version: Guid.NewGuid()), Actor));
        await Assert.ThrowsAsync<CrmValidationException>(() =>
            service.UpdateComplaintLevelTargetAsync(CrmComplaintLevel.Red, Request(0, CrmTargetUnit.WorkingDays), Actor));
        await Assert.ThrowsAsync<CrmValidationException>(() =>
            service.UpdateComplaintLevelTargetAsync(CrmComplaintLevel.Red, Request(261, CrmTargetUnit.WorkingDays), Actor));
        await Assert.ThrowsAsync<CrmValidationException>(() =>
            service.UpdateComplaintLevelTargetAsync(CrmComplaintLevel.Red, Request(7, CrmTargetUnit.WorkingDays, "merah"), Actor));
        await Assert.ThrowsAsync<CrmValidationException>(() =>
            service.UpdateComplaintLevelTargetAsync(CrmComplaintLevel.Red, Request(7, (CrmTargetUnit)9), Actor));
        await Assert.ThrowsAsync<CrmNotFoundException>(() =>
            service.UpdateComplaintLevelTargetAsync((CrmComplaintLevel)9, Request(7, CrmTargetUnit.WorkingDays), Actor));

        // Jam boleh sampai 8760.
        var hours = await service.UpdateComplaintLevelTargetAsync(CrmComplaintLevel.Red, Request(48, CrmTargetUnit.Hours), Actor);
        Assert.Equal((48, CrmTargetUnit.Hours), (hours.ResolutionTargetValue, hours.ResolutionTargetUnit));
    }

    // ------------------------------------------------------------------
    // (2) VAL-64 — pengaturan di luar rentang → 400
    // ------------------------------------------------------------------

    [Theory]
    [InlineData(nameof(UpdateCrmSettingRequest.InitialResponseHours), 0)]
    [InlineData(nameof(UpdateCrmSettingRequest.InitialResponseHours), 169)]
    [InlineData(nameof(UpdateCrmSettingRequest.ComplaintDueSoonHours), 73)]
    [InlineData(nameof(UpdateCrmSettingRequest.SurveyLinkValidityDays), 31)]
    [InlineData(nameof(UpdateCrmSettingRequest.SurveySendDelayMinutes), -1)]
    [InlineData(nameof(UpdateCrmSettingRequest.SurveySendDelayMinutes), 1441)]
    [InlineData(nameof(UpdateCrmSettingRequest.LowNpsMax), 11)]
    [InlineData(nameof(UpdateCrmSettingRequest.LowIkmItemMax), 0)]
    [InlineData(nameof(UpdateCrmSettingRequest.LowIkmItemMax), 5)]
    [InlineData(nameof(UpdateCrmSettingRequest.MembershipExpiryReminderDays), 91)]
    [InlineData(nameof(UpdateCrmSettingRequest.LeadUncontactedDays), 31)]
    [InlineData(nameof(UpdateCrmSettingRequest.PostDischargeCallDay), 0)]
    [InlineData(nameof(UpdateCrmSettingRequest.CampaignEmailBatchSize), 501)]
    public async Task Kriteria2_VAL64_pengaturan_di_luar_rentang_ditolak(string field, int value)
    {
        using var db = TestDatabase.Create();
        await SeedMasterAsync(db);
        using var ctx = db.CreateContext();
        var service = Service(ctx);
        var current = await service.GetSettingAsync();
        var request = ValidSetting(current.RowVersion);
        typeof(UpdateCrmSettingRequest).GetProperty(field)!.SetValue(request, value);

        var ex = await Assert.ThrowsAsync<CrmValidationException>(() => service.UpdateSettingAsync(request, Actor));

        Assert.Equal("VAL-64", ex.Code);
        Assert.Equal(field, Assert.Single(ex.Errors).Field);
        using var check = db.CreateContext();
        Assert.Equal(current.RowVersion, (await check.MstCrmSettings.SingleAsync()).RowVersion);
    }

    [Fact]
    public async Task Kriteria2_pesan_VAL64_jendela_kirim_dan_kalender_nonaktif()
    {
        using var db = TestDatabase.Create();
        await SeedMasterAsync(db);
        using var ctx = db.CreateContext();
        var inactive = new MstWorkCalendar { WorkCalendarCode = "CAL-OFF", WorkCalendarName = "Nonaktif", IsActive = false };
        ctx.MstWorkCalendars.Add(inactive);
        await ctx.SaveChangesAsync();
        var service = Service(ctx);
        var current = await service.GetSettingAsync();

        var link = ValidSetting(current.RowVersion);
        link.SurveyLinkValidityDays = 45;
        var linkError = await Assert.ThrowsAsync<CrmValidationException>(() => service.UpdateSettingAsync(link, Actor));
        Assert.Equal("Masa berlaku tautan survei harus 1–30 hari.", linkError.Message);

        var window = ValidSetting(current.RowVersion);
        window.SurveySendWindowStart = new TimeOnly(20, 0);
        window.SurveySendWindowEnd = new TimeOnly(8, 0);
        window.WorkCalendarId = inactive.Id;
        var many = await Assert.ThrowsAsync<CrmValidationException>(() => service.UpdateSettingAsync(window, Actor));
        Assert.Equal(
            new[] { nameof(UpdateCrmSettingRequest.SurveySendWindowStart), nameof(UpdateCrmSettingRequest.WorkCalendarId) },
            many.Errors.Select(x => x.Field));
    }

    [Fact]
    public async Task Pengaturan_sah_tersimpan_RowVersion_lama_409_dan_daftar_kata_dirapikan()
    {
        using var db = TestDatabase.Create();
        await SeedMasterAsync(db);
        using var ctx = db.CreateContext();
        var calendar = new MstWorkCalendar { WorkCalendarCode = "CAL-RS", WorkCalendarName = "Kalender RS 2026", IsDefault = true };
        ctx.MstWorkCalendars.Add(calendar);
        await ctx.SaveChangesAsync();
        var service = Service(ctx);
        var current = await service.GetSettingAsync();
        Assert.True(current.IsSaved);

        var request = ValidSetting(current.RowVersion);
        request.InitialResponseHours = 12;
        request.SurveySendDelayMinutes = 0;
        request.LowNpsMax = 0;
        request.WorkCalendarId = calendar.Id;
        request.ClinicalKeywordBlocklist = " diagnosis, ,Diagnosis,  kanker ,hiv ";

        var saved = await service.UpdateSettingAsync(request, Actor);

        Assert.Equal((12, 0, 0), (saved.InitialResponseHours, saved.SurveySendDelayMinutes, saved.LowNpsMax));
        Assert.Equal("Kalender RS 2026", saved.WorkCalendarName);
        Assert.Equal("diagnosis, kanker, hiv", saved.ClinicalKeywordBlocklist);
        Assert.NotEqual(current.RowVersion, saved.RowVersion);

        // RowVersion yang sudah usang ditolak.
        await Assert.ThrowsAsync<CrmConflictException>(() => service.UpdateSettingAsync(ValidSetting(current.RowVersion), Actor));
    }

    [Fact]
    public async Task Pengaturan_belum_ada_tampil_bawaan_lalu_dibuat_saat_disimpan()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var service = Service(ctx);

        var empty = await service.GetSettingAsync();
        Assert.False(empty.IsSaved);
        Assert.Null(empty.RowVersion);
        Assert.Equal((24, 7), (empty.InitialResponseHours, empty.SurveyLinkValidityDays));

        var saved = await service.UpdateSettingAsync(ValidSetting(null), Actor);
        Assert.True(saved.IsSaved);
        Assert.Equal(1, await ctx.MstCrmSettings.CountAsync());
    }

    // ------------------------------------------------------------------
    // (4) Peringatan data
    // ------------------------------------------------------------------

    [Fact]
    public async Task Kriteria4_peringatan_unit_layanan_tanpa_departemen_menyebut_jumlahnya()
    {
        using var db = TestDatabase.Create();
        await SeedMasterAsync(db);
        using var ctx = db.CreateContext();
        var mapped = new MstOrganizationUnit { UnitCode = "OU-POLI", UnitName = "Poli Anak", DepartmentId = Guid.NewGuid() };
        var noDept = new MstOrganizationUnit { UnitCode = "OU-NODEPT", UnitName = "Tanpa Departemen" };
        var inactiveOu = new MstOrganizationUnit { UnitCode = "OU-OFF", UnitName = "Nonaktif", DepartmentId = Guid.NewGuid(), IsActive = false };
        ctx.AddRange(mapped, noDept, inactiveOu);
        ctx.AddRange(
            new MstServiceUnit { ServiceUnitCode = "SU-1", ServiceUnitName = "Poli Anak", OrganizationUnitId = mapped.Id },
            new MstServiceUnit { ServiceUnitCode = "SU-2", ServiceUnitName = "Tanpa Unit Organisasi" },
            new MstServiceUnit { ServiceUnitCode = "SU-3", ServiceUnitName = "Unit tanpa departemen", OrganizationUnitId = noDept.Id },
            new MstServiceUnit { ServiceUnitCode = "SU-4", ServiceUnitName = "Unit organisasi nonaktif", OrganizationUnitId = inactiveOu.Id },
            new MstServiceUnit { ServiceUnitCode = "SU-5", ServiceUnitName = "Unit layanan nonaktif", IsActive = false },
            new MstServiceUnit { ServiceUnitCode = "SU-6", ServiceUnitName = "Unit layanan terhapus", IsDelete = true });
        await ctx.SaveChangesAsync();

        var setting = await Service(ctx, emailEnabled: false).GetSettingAsync();

        var unit = Assert.Single(setting.Warnings, x => x.Code == CrmMasterDataService.WarningServiceUnitWithoutDepartment);
        Assert.Equal(3, unit.Count);
        Assert.StartsWith("3 unit layanan aktif belum dipetakan ke departemen", unit.Message);
        Assert.Contains(setting.Warnings, x => x.Code == CrmMasterDataService.WarningDefaultCalendarMissing);
        Assert.Contains(setting.Warnings, x => x.Code == CrmMasterDataService.WarningEmailDisabled);
    }

    [Fact]
    public async Task Tanpa_masalah_data_tidak_ada_peringatan_dan_kalender_pilihan_nonaktif_diperingatkan()
    {
        using var db = TestDatabase.Create();
        await SeedMasterAsync(db);
        using var ctx = db.CreateContext();
        var bawaan = new MstWorkCalendar { WorkCalendarCode = "CAL-RS", WorkCalendarName = "Kalender RS", IsDefault = true };
        ctx.MstWorkCalendars.Add(bawaan);
        await ctx.SaveChangesAsync();

        Assert.Empty((await Service(ctx).GetSettingAsync()).Warnings);

        var pilihan = new MstWorkCalendar { WorkCalendarCode = "CAL-X", WorkCalendarName = "Kalender lama" };
        ctx.MstWorkCalendars.Add(pilihan);
        (await ctx.MstCrmSettings.SingleAsync()).WorkCalendarId = pilihan.Id;
        await ctx.SaveChangesAsync();
        pilihan.IsActive = false;
        await ctx.SaveChangesAsync();

        var warning = Assert.Single((await Service(ctx).GetSettingAsync()).Warnings);
        Assert.Equal(CrmMasterDataService.WarningConfiguredCalendarInactive, warning.Code);
    }

    // ------------------------------------------------------------------
    // Kategori
    // ------------------------------------------------------------------

    [Fact]
    public async Task Kategori_tambah_ubah_nonaktif_dan_kode_ganda()
    {
        using var db = TestDatabase.Create();
        await SeedMasterAsync(db);
        using var ctx = db.CreateContext();
        var service = Service(ctx);

        var created = await service.CreateComplaintCategoryAsync(
            new UpsertCrmComplaintCategoryRequest { CategoryCode = " prk ", CategoryName = "Parkir", Description = "Antrean parkir" }, Actor);
        Assert.Equal(("PRK", "Parkir", true), (created.CategoryCode, created.CategoryName, created.IsActive));

        await Assert.ThrowsAsync<CrmConflictException>(() => service.CreateComplaintCategoryAsync(
            new UpsertCrmComplaintCategoryRequest { CategoryCode = "PLY", CategoryName = "Ganda" }, Actor));
        await Assert.ThrowsAsync<CrmValidationException>(() => service.CreateComplaintCategoryAsync(
            new UpsertCrmComplaintCategoryRequest { CategoryCode = "KODE DENGAN SPASI", CategoryName = "x" }, Actor));
        await Assert.ThrowsAsync<CrmValidationException>(() => service.CreateComplaintCategoryAsync(
            new UpsertCrmComplaintCategoryRequest { CategoryCode = "ABC", CategoryName = new string('x', 101) }, Actor));

        var updated = await service.UpdateComplaintCategoryAsync(created.Id,
            new UpsertCrmComplaintCategoryRequest { CategoryName = "Parkir dan kendaraan", IsActive = false }, Actor);
        Assert.Equal(("PRK", "Parkir dan kendaraan", false), (updated.CategoryCode, updated.CategoryName, updated.IsActive));

        await Assert.ThrowsAsync<CrmValidationException>(() => service.UpdateComplaintCategoryAsync(created.Id,
            new UpsertCrmComplaintCategoryRequest { CategoryCode = "LAIN", CategoryName = "Parkir" }, Actor));
        await Assert.ThrowsAsync<CrmNotFoundException>(() => service.UpdateComplaintCategoryAsync(Guid.NewGuid(),
            new UpsertCrmComplaintCategoryRequest { CategoryName = "x" }, Actor));

        var active = await service.GetComplaintCategoriesAsync(includeInactive: false);
        var all = await service.GetComplaintCategoriesAsync(includeInactive: true);
        Assert.Equal(7, active.Count);
        Assert.Equal(8, all.Count);
        Assert.Equal(all.Select(x => x.CategoryName).OrderBy(x => x, StringComparer.Ordinal), all.Select(x => x.CategoryName));
    }

    // ------------------------------------------------------------------
    // Controller: kode status dan izin
    // ------------------------------------------------------------------

    private static CrmMasterDataController Controller(ApplicationDbContext ctx)
    {
        var controller = new CrmMasterDataController(Service(ctx));
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("user_id", Actor.ToString())], "uji"))
            }
        };
        return controller;
    }

    [Fact]
    public async Task Kriteria2_controller_mengembalikan_400_404_409_dan_200()
    {
        using var db = TestDatabase.Create();
        await SeedMasterAsync(db);
        using var ctx = db.CreateContext();
        var controller = Controller(ctx);
        var current = await Service(ctx).GetSettingAsync();

        var bad = ValidSetting(current.RowVersion);
        bad.SurveyLinkValidityDays = 0;
        var badResult = Assert.IsType<ObjectResult>(await controller.UpdateSetting(bad, default));
        Assert.Equal(400, badResult.StatusCode);
        Assert.Equal("Masa berlaku tautan survei harus 1–30 hari.", Assert.IsType<ApiResponse<object>>(badResult.Value).Message);

        var stale = Assert.IsType<ObjectResult>(await controller.UpdateSetting(ValidSetting(Guid.NewGuid()), default));
        Assert.Equal(409, stale.StatusCode);

        var missing = Assert.IsType<ObjectResult>(await controller.UpdateComplaintCategory(
            Guid.NewGuid(), new UpsertCrmComplaintCategoryRequest { CategoryName = "x" }, default));
        Assert.Equal(404, missing.StatusCode);

        var ok = Assert.IsType<OkObjectResult>(await controller.UpdateSetting(ValidSetting(current.RowVersion), default));
        var body = Assert.IsType<ApiResponse<CrmSettingResponse>>(ok.Value);
        Assert.True(body.Success);
        Assert.Equal(Actor, (await ctx.MstCrmSettings.AsNoTracking().SingleAsync()).UpdateBy);
    }

    [Fact]
    public void Kriteria3_setiap_perintah_ubah_dijaga_CrmMasterData_Update_dan_baca_dijaga_Read()
    {
        var actions = typeof(CrmMasterDataController)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttributes().Any(a => a is Microsoft.AspNetCore.Mvc.Routing.HttpMethodAttribute))
            .ToList();

        Assert.Equal(7, actions.Count);
        foreach (var action in actions)
        {
            var permission = action.GetCustomAttribute<AccessPermissionAttribute>();
            Assert.NotNull(permission);
            var isRead = action.GetCustomAttribute<HttpGetAttribute>() is not null;
            Assert.Equal(new object[] { "CrmMasterData", isRead ? "Read" : "Update" }, permission!.Arguments!.Take(2));
        }

        Assert.NotNull(typeof(CrmMasterDataController).GetCustomAttribute<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>());
        var controllerAccess = typeof(CrmMasterDataController).GetCustomAttribute<AccessControllerAttribute>()!;
        Assert.Equal(("CORPORATE_CRM_MASTER_DATA", "CrmMasterData", "Corporate"),
            (controllerAccess.ModuleCode, controllerAccess.ControllerName, controllerAccess.AreaName));
    }

    [Fact]
    public async Task Kriteria3_tanpa_Update_ditolak_pemeriksa_izin_dengan_Read_saja()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var dept = Guid.NewGuid();
        var position = Guid.NewGuid();
        var read = await CrmTestData.AddPermissionAsync(ctx, "CrmMasterData", "Read");
        await CrmTestData.AddPermissionAsync(ctx, "CrmMasterData", "Update");
        await CrmTestData.GrantAsync(ctx, read, dept, position);
        var user = await CrmTestData.AddUserAsync(ctx);
        await CrmTestData.PlaceAsync(ctx, user, dept, position, isPrimary: true);

        // Pemeriksa izin memakai penyaring yang sama dengan CrmPermissionPlacementQuery (BE-CRM-102).
        var resolver = new CrmRecipientResolver(ctx);
        Assert.Contains(user, await resolver.ResolveAsync("CrmMasterData", "Read", DateTime.UtcNow));
        Assert.DoesNotContain(user, await resolver.ResolveAsync("CrmMasterData", "Update", DateTime.UtcNow));
    }

    [Fact]
    public void Endpoint_CRM_lolos_PermissionRegistryValidator()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(new DiagnosticListener("uji"));
        services.AddSingleton<DiagnosticSource>(sp => sp.GetRequiredService<DiagnosticListener>());
        services.AddControllers().AddApplicationPart(typeof(CrmMasterDataController).Assembly);

        using var provider = services.BuildServiceProvider();
        var actions = provider.GetRequiredService<IActionDescriptorCollectionProvider>();

        var result = new PermissionRegistryValidator(actions, NullLogger<PermissionRegistryValidator>.Instance)
            .ValidateAndReport(throwOnFailure: false);

        const string crmNamespace = "QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement";
        var findings = result.UnregisterableEndpoints
            .Concat(result.DuplicateResourceIdentities)
            .Concat(result.InvalidAccessTypes)
            .Concat(result.UnenforcedEndpoints)
            .Concat(result.NakedBusinessEndpoints)
            .Where(x => x.Contains(crmNamespace, StringComparison.Ordinal) || x.Contains("CrmMasterData", StringComparison.Ordinal))
            .ToList();

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));

        var masterDataEndpoints = actions.ActionDescriptors.Items
            .Count(x => x.DisplayName != null && x.DisplayName.Contains(crmNamespace + ".MasterData.Controllers.CrmMasterDataController.", StringComparison.Ordinal));
        Assert.Equal(7, masterDataEndpoints);
    }
}

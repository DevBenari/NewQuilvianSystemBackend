using System.Diagnostics;
using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Controllers;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// WFP-024: Akses referensi Grade Gaji pada Rencana Tahunan (least privilege), pemisahan
/// perhitungan estimasi biaya internal dari penyamaran response, serta visibilitas Finance.
/// </summary>
public sealed class ManpowerPlanSalaryGradeAndCostTests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _hospitalSiteId = Guid.NewGuid();
    private readonly Guid _unitIcuId = Guid.NewGuid();
    private readonly Guid _posPerawatId = Guid.NewGuid();
    private readonly Guid _gradeAktif1Id = Guid.NewGuid();
    private readonly Guid _gradeAktif2Id = Guid.NewGuid();
    private readonly Guid _gradeNonaktifId = Guid.NewGuid();
    private readonly Guid _gradeTerhapusId = Guid.NewGuid();

    private readonly Guid _deptHrId = Guid.NewGuid();
    private readonly Guid _deptKepId = Guid.NewGuid();
    private readonly Guid _posKabagSdmId = Guid.NewGuid();
    private readonly Guid _posPerawatBiasaId = Guid.NewGuid();
    private readonly Guid _userHartiniId = Guid.NewGuid();
    private readonly Guid _userNoviId = Guid.NewGuid();
    private readonly Guid _userFinanceManagerId = Guid.NewGuid();
    private readonly Guid _userAuditorCostId = Guid.NewGuid();
    private readonly Guid _deptFinId = Guid.NewGuid();
    private readonly Guid _posAuditorId = Guid.NewGuid();

    public ManpowerPlanSalaryGradeAndCostTests()
    {
        using var ctx = _db.CreateContext();
        var start = new DateTime(2025, 8, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = new DateTime(2030, 8, 1, 0, 0, 0, DateTimeKind.Utc);

        ctx.MstHospitalSites.Add(new MstHospitalSite
        {
            Id = _hospitalSiteId,
            SiteCode = "RS-UJI",
            SiteName = "RS MMC Uji",
            IsActive = true
        });
        ctx.MstOrganizationUnits.Add(new MstOrganizationUnit
        {
            Id = _unitIcuId,
            HospitalSiteId = _hospitalSiteId,
            UnitCode = "ICU",
            UnitName = "Instalasi Perawatan Intensif",
            IsActive = true
        });
        ctx.MstPositions.AddRange(
            new MstPosition
            {
                Id = _posPerawatId,
                PositionCode = "PRW",
                PositionName = "Perawat Klinis",
                IsActive = true
            },
            new MstPosition
            {
                Id = _posKabagSdmId,
                PositionCode = "POS-SDM-1",
                PositionName = "Kepala Bagian SDM",
                IsActive = true
            },
            new MstPosition
            {
                Id = _posPerawatBiasaId,
                PositionCode = "POS-KEP-4",
                PositionName = "Perawat Rawat Inap",
                IsActive = true
            },
            new MstPosition
            {
                Id = _posAuditorId,
                PositionCode = "POS-AUD-1",
                PositionName = "Auditor Biaya",
                IsActive = true
            });

        ctx.MstDepartments.AddRange(
            new MstDepartment { Id = _deptHrId, DepartmentCode = "DPT-HR", DepartmentName = "Human Resource", IsActive = true },
            new MstDepartment { Id = _deptKepId, DepartmentCode = "DPT-KEP", DepartmentName = "Keperawatan", IsActive = true },
            new MstDepartment { Id = _deptFinId, DepartmentCode = "DPT-FIN", DepartmentName = "Finance", IsActive = true });

        ctx.MstSalaryGrades.AddRange(
            new MstSalaryGrade
            {
                Id = _gradeAktif1Id,
                SalaryGradeCode = "SGR-RSMMC-00002",
                SalaryGradeName = "Operasional dan Pendukung Dasar",
                GradeLevel = 1,
                CurrencyCode = "IDR",
                MinimumSalary = 5_500_000m,
                MidpointSalary = 6_500_000m,
                MaximumSalary = 7_500_000m,
                EffectiveStartDate = start,
                EffectiveEndDate = end,
                IsActive = true
            },
            new MstSalaryGrade
            {
                Id = _gradeAktif2Id,
                SalaryGradeCode = "SGR-RSMMC-00003",
                SalaryGradeName = "Tenaga Klinis Profesional",
                GradeLevel = 3,
                CurrencyCode = "IDR",
                MinimumSalary = 10_000_000m,
                MidpointSalary = 13_000_000m,
                MaximumSalary = 16_000_000m,
                EffectiveStartDate = start,
                EffectiveEndDate = end,
                IsActive = true
            },
            new MstSalaryGrade
            {
                Id = _gradeNonaktifId,
                SalaryGradeCode = "SGR-NONAKTIF",
                SalaryGradeName = "Grade Nonaktif",
                GradeLevel = 9,
                CurrencyCode = "IDR",
                MinimumSalary = 1_000_000m,
                MidpointSalary = 2_000_000m,
                MaximumSalary = 3_000_000m,
                IsActive = false
            },
            new MstSalaryGrade
            {
                Id = _gradeTerhapusId,
                SalaryGradeCode = "SGR-HAPUS",
                SalaryGradeName = "Grade Terhapus",
                GradeLevel = 10,
                CurrencyCode = "IDR",
                MinimumSalary = 1_000_000m,
                MidpointSalary = 2_000_000m,
                MaximumSalary = 3_000_000m,
                IsActive = true,
                IsDelete = true
            });

        ctx.Users.AddRange(
            new ApplicationUser { Id = _userHartiniId, UserName = "hartini", UserCode = "HARTINI1", Email = "hartini.sulistyowati@rsmmc.local", IsActive = true },
            new ApplicationUser { Id = _userNoviId, UserName = "novi", UserCode = "NOVI0001", Email = "novi.ariyanti@rsmmc.local", IsActive = true },
            new ApplicationUser { Id = _userFinanceManagerId, UserName = "finance", UserCode = "FINANCE1", Email = "finance.manager@rsmmc.local", IsActive = true },
            new ApplicationUser { Id = _userAuditorCostId, UserName = "auditor", UserCode = "AUDITOR1", Email = "auditor@rsmmc.local", IsActive = true });

        ctx.ApplicationUserOrganizations.AddRange(
            new ApplicationUserOrganization
            {
                Id = Guid.NewGuid(),
                UserId = _userHartiniId,
                DepartmentId = _deptHrId,
                PositionId = _posKabagSdmId,
                IsPrimary = true,
                IsActive = true
            },
            new ApplicationUserOrganization
            {
                Id = Guid.NewGuid(),
                UserId = _userNoviId,
                DepartmentId = _deptKepId,
                PositionId = _posPerawatBiasaId,
                IsPrimary = true,
                IsActive = true
            },
            new ApplicationUserOrganization
            {
                Id = Guid.NewGuid(),
                UserId = _userAuditorCostId,
                DepartmentId = _deptFinId,
                PositionId = _posAuditorId,
                IsPrimary = true,
                IsActive = true
            });

        var moduleWfp = new SysApplicationModule { Id = Guid.NewGuid(), ModuleCode = "HUMAN_RESOURCE_WORKFORCE_PLANNING", ModuleName = "Human Resource Workforce Planning", IsActive = true };
        var moduleMaster = new SysApplicationModule { Id = Guid.NewGuid(), ModuleCode = "HUMAN_RESOURCE_MASTER_DATA", ModuleName = "Human Resource Master Data", IsActive = true };
        ctx.SysApplicationModules.AddRange(moduleWfp, moduleMaster);

        var ctrlPlan = new SysControllerAccess { Id = Guid.NewGuid(), ModuleId = moduleWfp.Id, ControllerName = "WorkforceManpowerPlan", DisplayName = "Manpower Plan", IsActive = true, VisibleInRoleAccess = true };
        var ctrlCost = new SysControllerAccess { Id = Guid.NewGuid(), ModuleId = moduleWfp.Id, ControllerName = "WorkforcePlanningCost", DisplayName = "Workforce Planning Cost", IsActive = true, VisibleInRoleAccess = true };
        var ctrlSalaryGrade = new SysControllerAccess { Id = Guid.NewGuid(), ModuleId = moduleMaster.Id, ControllerName = "SalaryGrade", DisplayName = "Salary Grade", IsActive = true, VisibleInRoleAccess = true };
        ctx.SysControllerAccesses.AddRange(ctrlPlan, ctrlCost, ctrlSalaryGrade);

        var actPlanRead = new SysActionAccess { Id = Guid.NewGuid(), ControllerAccessId = ctrlPlan.Id, ActionName = "Read", DisplayName = "Read", AccessType = AccessTypes.Read, IsActive = true, VisibleInRoleAccess = true };
        var actCostRead = new SysActionAccess { Id = Guid.NewGuid(), ControllerAccessId = ctrlCost.Id, ActionName = "Read", DisplayName = "Read", AccessType = AccessTypes.Read, IsActive = true, VisibleInRoleAccess = true };
        var actGradeRead = new SysActionAccess { Id = Guid.NewGuid(), ControllerAccessId = ctrlSalaryGrade.Id, ActionName = "Read", DisplayName = "Read", AccessType = AccessTypes.Read, IsActive = true, VisibleInRoleAccess = true };
        ctx.SysActionAccesses.AddRange(actPlanRead, actCostRead, actGradeRead);

        // Hartini memegang WorkforceManpowerPlan:Read tanpa SalaryGrade:Read dan tanpa WorkforcePlanningCost:Read
        ctx.SysAccessPolicies.AddRange(
            new SysAccessPolicy
            {
                Id = Guid.NewGuid(),
                DepartmentId = _deptHrId,
                PositionId = _posKabagSdmId,
                ControllerAccessId = ctrlPlan.Id,
                ActionAccessId = actPlanRead.Id,
                IsAllowed = true,
                IsActive = true
            },
            new SysAccessPolicy
            {
                Id = Guid.NewGuid(),
                DepartmentId = _deptFinId,
                PositionId = _posAuditorId,
                ControllerAccessId = ctrlCost.Id,
                ActionAccessId = actCostRead.Id,
                IsAllowed = true,
                IsActive = true
            });

        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private static ClaimsPrincipal Principal(Guid userId, params string[] roles)
    {
        var claims = new List<Claim> { new("user_id", userId.ToString()) };
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Uji"));
    }

    private HrdManpowerPlanService CreatePlanService(ApplicationDbContext ctx)
    {
        var permSvc = Pelaku.Izin(ctx);
        var settingSvc = new HrdWorkforcePlanningSettingService(ctx, NullLogger<HrdWorkforcePlanningSettingService>.Instance);
        return new HrdManpowerPlanService(
            ctx,
            new HrdPositionFormationService(ctx, NullLogger<HrdPositionFormationService>.Instance),
            new HrdStaffingRecommendationService(ctx),
            new HrdWorkforcePlanningCostService(ctx, NullLogger<HrdWorkforcePlanningCostService>.Instance, permSvc),
            new HrdStaffingGapSnapshotService(ctx, new HrdStaffingGapCalculationService(ctx, settingSvc)),
            Pengganti.Buat<IHrdWorkforcePlanningWorkflowIntegrationService>(),
            new NumberSeriesAllocator(new PabrikKonteks(_db)));
    }

    private HrdHeadcountRequestService CreateHeadcountService(ApplicationDbContext ctx)
    {
        var permSvc = Pelaku.Izin(ctx);
        var settingSvc = new HrdWorkforcePlanningSettingService(ctx, NullLogger<HrdWorkforcePlanningSettingService>.Instance);
        return new HrdHeadcountRequestService(
            ctx,
            new HrdWorkforcePlanningCostService(ctx, NullLogger<HrdWorkforcePlanningCostService>.Instance, permSvc),
            new HrdStaffingGapSnapshotService(ctx, new HrdStaffingGapCalculationService(ctx, settingSvc)),
            Pengganti.Buat<IHrdWorkforcePlanningWorkflowIntegrationService>(),
            new NumberSeriesAllocator(new PabrikKonteks(_db)));
    }

    [Fact]
    public void Endpoint_referensi_grade_gaji_sah_di_PermissionRegistryValidator_dan_DTO_tanpa_nominal()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(new DiagnosticListener("uji"));
        services.AddSingleton<DiagnosticSource>(sp => sp.GetRequiredService<DiagnosticListener>());
        services.AddControllers().AddApplicationPart(typeof(HrdManpowerPlanController).Assembly);
        using var provider = services.BuildServiceProvider();
        var actions = provider.GetRequiredService<IActionDescriptorCollectionProvider>();

        var result = new PermissionRegistryValidator(actions, NullLogger<PermissionRegistryValidator>.Instance)
            .ValidateAndReport(throwOnFailure: false);

        var findings = result.UnregisterableEndpoints
            .Concat(result.DuplicateResourceIdentities)
            .Concat(result.InvalidAccessTypes)
            .Concat(result.UnenforcedEndpoints)
            .Concat(result.NakedBusinessEndpoints)
            .Where(x => x.StartsWith("WorkforceManpowerPlan.", StringComparison.Ordinal) ||
                        x.Contains("'WorkforceManpowerPlan'", StringComparison.Ordinal))
            .ToList();

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));

        var method = typeof(HrdManpowerPlanController).GetMethod(nameof(HrdManpowerPlanController.GetSalaryGradeOptions))!;
        var perm = method.GetCustomAttribute<AccessPermissionAttribute>();
        Assert.NotNull(perm);
        Assert.Equal("WorkforceManpowerPlan", perm!.Arguments![0]);
        Assert.Equal("Read", perm.Arguments[1]);

        var propNames = typeof(ManpowerPlanSalaryGradeOptionResponse)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name)
            .OrderBy(n => n, StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(new[] { "GradeLevel", "Id", "SalaryGradeCode", "SalaryGradeName" }, propNames);
    }

    [Fact]
    public async Task AccessPermission_Hartini_berwenang_rencana_tanpa_SalaryGrade_sedangkan_pengguna_tanpa_perencanaan_ditolak()
    {
        await using var ctx = _db.CreateContext();
        var permSvc = Pelaku.Izin(ctx);

        var hartini = Principal(_userHartiniId);
        var novi = Principal(_userNoviId);

        Assert.True(await permSvc.HasAccessAsync(hartini, "WorkforceManpowerPlan", "Read"));
        Assert.False(await permSvc.HasAccessAsync(hartini, "SalaryGrade", "Read"));
        Assert.False(await permSvc.HasAccessAsync(novi, "WorkforceManpowerPlan", "Read"));
    }

    [Fact]
    public async Task GetSalaryGradeOptionsAsync_mengembalikan_grade_aktif_saja_terurut_tanpa_duplikat_atau_nominal()
    {
        await using var ctx = _db.CreateContext();
        var svc = CreatePlanService(ctx);

        var res = await svc.GetSalaryGradeOptionsAsync(onlyActive: true, search: null, pageNumber: 1, pageSize: 25);
        Assert.True(res.Success, res.Message);
        Assert.Equal(2, res.Data!.TotalData);
        Assert.Equal(new[] { _gradeAktif1Id, _gradeAktif2Id }, res.Data.Items.Select(x => x.Id).ToArray());
        Assert.Equal(new[] { "SGR-RSMMC-00002", "SGR-RSMMC-00003" }, res.Data.Items.Select(x => x.SalaryGradeCode).ToArray());

        var filtered = await svc.GetSalaryGradeOptionsAsync(onlyActive: true, search: "klinis", pageNumber: 1, pageSize: 25);
        Assert.True(filtered.Success, filtered.Message);
        var single = Assert.Single(filtered.Data!.Items);
        Assert.Equal(_gradeAktif2Id, single.Id);
    }

    [Fact]
    public async Task Simpan_rencana_oleh_Hartini_menyimpan_estimasi_internal_namun_menyamarkan_response_dan_terlihat_oleh_FinanceManager()
    {
        var hartini = Principal(_userHartiniId);
        var financeManager = Principal(_userFinanceManagerId, "FinanceManager", "User");
        var auditorPolicy = Principal(_userAuditorCostId);
        Guid planId;

        // 1. Hartini membuat PLN dan menambah baris (2 FTE * 6.500.000 * 12 = 156.000.000)
        await using (var ctx = _db.CreateContext())
        {
            var svc = CreatePlanService(ctx);
            var created = await svc.CreateAnnualPlanAsync(new CreateAnnualPlanRequest
            {
                HospitalSiteId = _hospitalSiteId,
                PlanYear = 2027,
                PeriodStartDate = new DateOnly(2027, 1, 1),
                PeriodEndDate = new DateOnly(2027, 12, 31),
                ReferenceDate = new DateOnly(2026, 12, 1),
                Justification = "Rencana awal"
            }, hartini);

            Assert.True(created.Success, created.Message);
            planId = created.Data!.Id;

            var updated = await svc.UpdateDraftAsync(planId, new UpdateManpowerPlanRequest
            {
                Justification = "Tambah baris perawat ICU",
                Lines =
                {
                    new ManpowerPlanLineRequest
                    {
                        OrganizationUnitId = _unitIcuId,
                        PositionId = _posPerawatId,
                        SalaryGradeId = _gradeAktif1Id,
                        ProposedFormationQuantity = 2m,
                        EffectiveStartDate = new DateOnly(2027, 1, 1)
                    }
                }
            }, hartini);

            Assert.True(updated.Success, updated.Message);
            Assert.False(updated.Data!.CostVisible);
            Assert.Null(updated.Data.TotalEstimatedCost);
            var lineDto = Assert.Single(updated.Data.Lines);
            Assert.Equal(_gradeAktif1Id, lineDto.SalaryGradeId);
            Assert.Equal("Operasional dan Pendukung Dasar", lineDto.SalaryGradeName);
            Assert.False(lineDto.CostVisible);
            Assert.Null(lineDto.MonthlyRateSnapshot);
            Assert.Null(lineDto.EstimatedCost);
            Assert.Null(lineDto.IncrementalCost);
            Assert.Equal(CostCalculationStatus.Calculated, lineDto.CostStatus);
        }

        // 2. Pastikan estimasi internal BENAR-BENAR tersimpan di DB (tidak tersamar sebelum simpan)
        await using (var ctxCheck = _db.CreateContext())
        {
            var persistedPlan = await ctxCheck.HrdManpowerPlans
                .AsNoTracking()
                .Include(p => p.Lines)
                .FirstAsync(p => p.Id == planId);

            Assert.Equal(156_000_000m, persistedPlan.TotalEstimatedCost);
            var persistedLine = Assert.Single(persistedPlan.Lines);
            Assert.Equal(6_500_000m, persistedLine.MonthlyRateSnapshot);
            Assert.Equal(156_000_000m, persistedLine.EstimatedCost);
            Assert.Equal(156_000_000m, persistedLine.IncrementalCost);
            Assert.Equal(CostCalculationStatus.Calculated, persistedLine.CostStatus);
        }

        // 3. Refresh oleh Hartini tetap menyamarkan biaya namun baris tetap ada
        await using (var ctxHartini = _db.CreateContext())
        {
            var svc = CreatePlanService(ctxHartini);
            var refreshed = await svc.GetByIdAsync(planId, hartini);
            Assert.True(refreshed.Success, refreshed.Message);
            Assert.False(refreshed.Data!.CostVisible);
            Assert.Null(refreshed.Data.TotalEstimatedCost);
            var line = Assert.Single(refreshed.Data.Lines);
            Assert.Equal("Operasional dan Pendukung Dasar", line.SalaryGradeName);
            Assert.Null(line.EstimatedCost);
        }

        // 4. Manager Keuangan (FinanceManager) dan pemegang SysAccessPolicy WorkforcePlanningCost:Read melihat estimasi biaya
        await using (var ctxFin = _db.CreateContext())
        {
            var svc = CreatePlanService(ctxFin);
            var finDetail = await svc.GetByIdAsync(planId, financeManager);
            Assert.True(finDetail.Success, finDetail.Message);
            Assert.True(finDetail.Data!.CostVisible);
            Assert.Equal(156_000_000m, finDetail.Data.TotalEstimatedCost);
            var finLine = Assert.Single(finDetail.Data.Lines);
            Assert.True(finLine.CostVisible);
            Assert.Equal(6_500_000m, finLine.MonthlyRateSnapshot);
            Assert.Equal(156_000_000m, finLine.EstimatedCost);

            var finList = await svc.GetPagedListAsync(new ManpowerPlanPagedQuery(), financeManager);
            Assert.True(finList.Success, finList.Message);
            var listItem = Assert.Single(finList.Data!.Items);
            Assert.True(listItem.CostVisible);
            Assert.Equal(156_000_000m, listItem.TotalEstimatedCost);

            var policyDetail = await svc.GetByIdAsync(planId, auditorPolicy);
            Assert.True(policyDetail.Success, policyDetail.Message);
            Assert.True(policyDetail.Data!.CostVisible);
            Assert.Equal(156_000_000m, policyDetail.Data.TotalEstimatedCost);
        }
    }

    [Fact]
    public async Task HeadcountRequest_oleh_user_tanpa_izin_biaya_menyimpan_estimasi_internal_dan_menyamarkan_response()
    {
        var hartini = Principal(_userHartiniId);
        var financeManager = Principal(_userFinanceManagerId, "FinanceManager", "User");
        Guid reqId;

        await using (var ctx = _db.CreateContext())
        {
            var svc = CreateHeadcountService(ctx);
            var created = await svc.CreateDraftAsync(new CreateHeadcountRequest
            {
                HospitalSiteId = _hospitalSiteId,
                OrganizationUnitId = _unitIcuId,
                PositionId = _posPerawatId,
                SalaryGradeId = _gradeAktif1Id,
                RequestType = HeadcountRequestType.AdditionalBeyondFormation,
                RequiredStartDate = new DateOnly(2027, 1, 1),
                Justification = "Kebutuhan perawat",
                ExternalSeatCount = 1,
                InternalSeatCount = 0,
                Seats = { new HeadcountSeatRequest { SeatNumber = 1, SeatFte = 1m, FulfilmentSource = HeadcountFulfilmentSource.External } }
            }, hartini);

            Assert.True(created.Success, created.Message);
            reqId = created.Data!.Id;
            Assert.False(created.Data.CostVisible);
            Assert.Null(created.Data.EstimatedMonthlyRate);
            Assert.Null(created.Data.EstimatedCost);
        }

        await using (var ctxFin = _db.CreateContext())
        {
            var svc = CreateHeadcountService(ctxFin);
            var finRes = await svc.GetByIdAsync(reqId, financeManager);
            Assert.True(finRes.Success, finRes.Message);
            Assert.True(finRes.Data!.CostVisible);
            Assert.Equal(6_500_000m, finRes.Data.EstimatedMonthlyRate);
            Assert.Equal(78_000_000m, finRes.Data.EstimatedCost);
        }
    }

    private sealed class PabrikKonteks(TestDatabase db) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => db.CreateContext();
    }
}

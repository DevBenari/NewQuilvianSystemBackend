using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLAN-REPAIR-015 M1: simpan draf Rencana Kebutuhan Tenaga. Baris baru dulu ikut koleksi induk yang dilacak dengan Id
/// terisi sehingga EF menganggapnya baris lama (UPDATE 0 baris -> 409 "baru saja diubah oleh pengguna lain"), dan baris lama
/// yang hanya ditandai IsDelete tetap memegang index unik (PlanId, OrganizationUnitId, PositionId).
/// </summary>
public sealed class ManpowerPlanUpdateDraftTests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _hospitalSiteId = Guid.NewGuid();
    private readonly Guid _unitIcuId = Guid.NewGuid();
    private readonly Guid _posPerawatIcuId = Guid.NewGuid();
    private readonly Guid _posDokterJagaId = Guid.NewGuid();
    private readonly Guid _salaryGradeId = Guid.NewGuid();
    private readonly Guid _userId = Guid.NewGuid();

    public ManpowerPlanUpdateDraftTests()
    {
        using var ctx = _db.CreateContext();
        var start = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc);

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
            UnitName = "Unit Perawatan Intensif (ICU)",
            IsActive = true
        });
        ctx.MstPositions.AddRange(
            new MstPosition
            {
                Id = _posPerawatIcuId,
                PositionCode = "PRW-ICU",
                PositionName = "Perawat Pelaksana ICU",
                IsActive = true
            },
            new MstPosition
            {
                Id = _posDokterJagaId,
                PositionCode = "DR-JAGA",
                PositionName = "Dokter Jaga ICU",
                IsActive = true
            });
        ctx.MstSalaryGrades.Add(new MstSalaryGrade
        {
            Id = _salaryGradeId,
            SalaryGradeCode = "GRD-03",
            SalaryGradeName = "Grade Perawat Madya",
            CurrencyCode = "IDR",
            MinimumSalary = 6000000m,
            MidpointSalary = 7500000m,
            MaximumSalary = 9000000m,
            EffectiveStartDate = start,
            IsActive = true
        });
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private ClaimsPrincipal Principal() =>
        new(new ClaimsIdentity(new[] { new Claim("user_id", _userId.ToString()) }, "Uji"));

    private HrdManpowerPlanService Layanan(ApplicationDbContext ctx)
    {
        var settingService = new HrdWorkforcePlanningSettingService(ctx, NullLogger<HrdWorkforcePlanningSettingService>.Instance);
        return new HrdManpowerPlanService(
            ctx,
            new HrdPositionFormationService(ctx, NullLogger<HrdPositionFormationService>.Instance),
            new HrdStaffingRecommendationService(ctx),
            new HrdWorkforcePlanningCostService(ctx, NullLogger<HrdWorkforcePlanningCostService>.Instance),
            new HrdStaffingGapSnapshotService(ctx, new HrdStaffingGapCalculationService(ctx, settingService)),
            Pengganti.Buat<IHrdWorkforcePlanningWorkflowIntegrationService>(),
            new NumberSeriesAllocator(new PabrikKonteks(_db)));
    }

    private ManpowerPlanLineRequest Baris(Guid positionId, decimal jumlah) => new()
    {
        OrganizationUnitId = _unitIcuId,
        PositionId = positionId,
        SalaryGradeId = _salaryGradeId,
        ProposedFormationQuantity = jumlah,
        EffectiveStartDate = new DateOnly(2027, 1, 1)
    };

    private async Task<Guid> BuatDrafAsync()
    {
        await using var ctx = _db.CreateContext();
        var created = await Layanan(ctx).CreateAnnualPlanAsync(
            new CreateAnnualPlanRequest
            {
                HospitalSiteId = _hospitalSiteId,
                PlanYear = 2027,
                PeriodStartDate = new DateOnly(2027, 1, 1),
                PeriodEndDate = new DateOnly(2027, 12, 31),
                ReferenceDate = new DateOnly(2026, 12, 1),
                Justification = "Rencana kebutuhan tenaga 2027 untuk pembukaan 4 bed ICU baru.",
                Lines = { Baris(_posPerawatIcuId, 12m) }
            },
            Principal());
        Assert.True(created.Success, created.Message);
        return created.Data!.Id;
    }

    [Fact]
    public async Task Simpan_draf_rencana_berulang_dengan_unit_dan_jabatan_sama_berhasil_tanpa_konflik_palsu()
    {
        var planId = await BuatDrafAsync();

        // Ubah formasi Perawat Pelaksana ICU 12 -> 14 -> 16; tiap simpan memakai konteks baru seperti request HTTP terpisah.
        foreach (var jumlah in new[] { 14m, 16m })
        {
            await using var ctx = _db.CreateContext();
            var updated = await Layanan(ctx).UpdateDraftAsync(
                planId,
                new UpdateManpowerPlanRequest
                {
                    Justification = "Revisi formasi Perawat Pelaksana ICU.",
                    Lines = { Baris(_posPerawatIcuId, jumlah) }
                },
                Principal());

            Assert.True(updated.Success, updated.Message);
            var line = Assert.Single(updated.Data!.Lines);
            Assert.Equal(jumlah, line.ProposedFormationQuantity);
        }

        await using var ctxCek = _db.CreateContext();
        var baris = await ctxCek.HrdManpowerPlanLines.AsNoTracking().Where(l => l.PlanId == planId).ToListAsync();
        var satu = Assert.Single(baris);
        Assert.False(satu.IsDelete);
        Assert.Equal(16m, satu.ProposedFormationQuantity);
    }

    [Fact]
    public async Task Simpan_draf_rencana_menambah_dan_mengosongkan_baris_berhasil()
    {
        var planId = await BuatDrafAsync();

        await using (var ctx = _db.CreateContext())
        {
            var updated = await Layanan(ctx).UpdateDraftAsync(
                planId,
                new UpdateManpowerPlanRequest
                {
                    Justification = "Tambah Dokter Jaga ICU.",
                    Lines = { Baris(_posPerawatIcuId, 12m), Baris(_posDokterJagaId, 4m) }
                },
                Principal());
            Assert.True(updated.Success, updated.Message);
            Assert.Equal(2, updated.Data!.Lines.Count);
        }

        await using (var ctx = _db.CreateContext())
        {
            var updated = await Layanan(ctx).UpdateDraftAsync(
                planId,
                new UpdateManpowerPlanRequest { Justification = "Kosongkan untuk disusun ulang." },
                Principal());
            Assert.True(updated.Success, updated.Message);
            Assert.Empty(updated.Data!.Lines);
        }

        await using var ctxCek = _db.CreateContext();
        Assert.Equal(0, await ctxCek.HrdManpowerPlanLines.CountAsync(l => l.PlanId == planId));
    }

    private sealed class PabrikKonteks(TestDatabase db) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => db.CreateContext();
    }
}

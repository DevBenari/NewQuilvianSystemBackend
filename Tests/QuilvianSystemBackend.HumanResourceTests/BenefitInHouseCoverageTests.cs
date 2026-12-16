using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Features;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLAN-REPAIR-016 M4 & M9 (2 Des 2026): hak berobat tidak lagi memakai plafon/kelas/diskon karangan, enrollment yang dibaca
/// adalah enrollment terbuka yang relevan (bukan sembarang/Dibatalkan), dan antrean verifikasi tanggungan membawa nama unit.
/// </summary>
public sealed class BenefitInHouseCoverageTests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _wfRina = Guid.NewGuid();
    private readonly Guid _wfAmanda = Guid.NewGuid();
    private readonly Guid _planRs = Guid.NewGuid();
    private readonly Guid _enrCancelled = Guid.NewGuid();
    private readonly Guid _enrActive = Guid.NewGuid();
    private readonly Guid _deptId = Guid.NewGuid();
    private readonly Guid _dependentId = Guid.NewGuid();

    public BenefitInHouseCoverageTests()
    {
        using var ctx = _db.CreateContext();
        ctx.MstDepartments.Add(new MstDepartment { Id = _deptId, DepartmentCode = "DPT-KEP", DepartmentName = "Keperawatan", IsActive = true });
        ctx.MstWorkforceProfiles.AddRange(
            new MstWorkforceProfile { Id = _wfRina, ProfileCode = "WFP-RINA", DisplayName = "Rina Kartika", UserType = UserType.Employee, PrimaryDepartmentId = _deptId, IsActive = true },
            new MstWorkforceProfile { Id = _wfAmanda, ProfileCode = "WFP-AMANDA", DisplayName = "Amanda Fitriani", UserType = UserType.Employee, IsActive = true });
        ctx.MstBenefitPlans.Add(new MstBenefitPlan
        {
            Id = _planRs, BenefitTypeId = Guid.NewGuid(), BenefitPlanCode = "PKT-RS-STAF", BenefitPlanName = "Fasilitas Berobat Staf RS",
            BenefitCategory = "InHouse_HospitalCare", CoverageType = "Family", CurrencyCode = "IDR", HospitalDiscountPercentage = 12.5m, IsActive = true,
        });
        ctx.HrdBenefitGradeEligibilities.AddRange(
            new HrdBenefitGradeEligibility { BenefitPlanId = _planRs, GradeLevelCode = "III-A", EmploymentTypeCode = "Permanent", InpatientRoomClass = "Kelas 2", IsActive = true },
            new HrdBenefitGradeEligibility { BenefitPlanId = _planRs, GradeLevelCode = "III-B", EmploymentTypeCode = "Permanent", InpatientRoomClass = "Kelas 2", IsActive = true });
        // Enrollment Dibatalkan dibuat lebih dulu (lebih baru tanggalnya) agar urutan sisipan tidak "menolong" tes.
        ctx.TrxEmployeeBenefitEnrollments.AddRange(
            new TrxEmployeeBenefitEnrollment
            {
                Id = _enrCancelled, WorkforceProfileId = _wfRina, BenefitPlanId = _planRs, EnrollmentNumber = "EBE-0001", EnrollmentStatus = "Cancelled",
                CoverageLevel = "Family", CurrencyCode = "IDR", EffectiveStartDate = new DateTime(2026, 11, 1), CoverageLimitAmount = 5_000_000m, RemainingAmount = 5_000_000m,
            },
            new TrxEmployeeBenefitEnrollment
            {
                Id = _enrActive, WorkforceProfileId = _wfRina, BenefitPlanId = _planRs, EnrollmentNumber = "EBE-0002", EnrollmentStatus = "Active",
                CoverageLevel = "Family", CurrencyCode = "IDR", EffectiveStartDate = new DateTime(2026, 1, 1), CoverageLimitAmount = 15_000_000m, UsedAmount = 3_000_000m, RemainingAmount = 12_000_000m,
            });
        ctx.TrxEmployeeBenefitDependents.Add(new TrxEmployeeBenefitDependent
        {
            Id = _dependentId, EmployeeBenefitEnrollmentId = _enrActive, WorkforceProfileId = _wfRina, DependentName = "Budi Santoso", RelationshipType = "Spouse",
            NationalIdNumber = "3174010101800001", IdentityNumber = "3174010101800001", VerificationStatus = "Submitted", DependentStatus = "Requested",
            RequestedAt = DateTime.UtcNow, IsActive = true,
        });
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private BenefitInHouseService CreateService(ApplicationDbContext ctx) =>
        new(ctx, NullLogger<BenefitInHouseService>.Instance, new NumberSeriesAllocator(new Factory(() => _db.CreateContext())));

    [Fact]
    public async Task Pegawai_belum_terdaftar_tidak_diberi_plafon_kelas_atau_diskon_karangan()
    {
        using var ctx = _db.CreateContext();
        var result = await CreateService(ctx).InquireCoverageAsync(new InHouseCoverageInquiryQuery { WorkforceProfileId = _wfAmanda }, CancellationToken.None);

        Assert.False(result.IsEligible);
        Assert.Equal("Amanda Fitriani", result.PatientName);
        Assert.Null(result.BenefitPlanName);
        Assert.Null(result.InpatientRoomClass);
        Assert.Equal(0m, result.HospitalDiscountPercentage);
        Assert.Equal(0m, result.AnnualQuotaLimit);
        Assert.Equal(0m, result.RemainingBalance);
        Assert.Contains("belum terdaftar", result.IneligibilityReason);
    }

    [Fact]
    public async Task Enrollment_aktif_dipilih_walau_ada_enrollment_dibatalkan_yang_lebih_baru()
    {
        using var ctx = _db.CreateContext();
        var result = await CreateService(ctx).InquireCoverageAsync(new InHouseCoverageInquiryQuery { WorkforceProfileId = _wfRina }, CancellationToken.None);

        Assert.True(result.IsEligible);
        Assert.Equal("Fasilitas Berobat Staf RS", result.BenefitPlanName);
        Assert.Equal(15_000_000m, result.AnnualQuotaLimit);
        Assert.Equal(12_000_000m, result.RemainingBalance);
        Assert.Equal(12.5m, result.HospitalDiscountPercentage);
        Assert.Equal("Kelas 2", result.InpatientRoomClass);
        Assert.Null(result.IneligibilityReason);
    }

    [Fact]
    public async Task Kelas_kamar_kosong_bila_aturan_golongan_paket_berbeda_kelas()
    {
        using (var seed = _db.CreateContext())
        {
            seed.HrdBenefitGradeEligibilities.Add(new HrdBenefitGradeEligibility { BenefitPlanId = _planRs, GradeLevelCode = "IV-A", EmploymentTypeCode = "Permanent", InpatientRoomClass = "Kelas 1", IsActive = true });
            seed.SaveChanges();
        }

        using var ctx = _db.CreateContext();
        var result = await CreateService(ctx).InquireCoverageAsync(new InHouseCoverageInquiryQuery { WorkforceProfileId = _wfRina }, CancellationToken.None);
        Assert.Null(result.InpatientRoomClass);
    }

    [Fact]
    public async Task Tanggungan_mengikuti_paket_enrollment_induk_tanpa_plafon_karangan()
    {
        using var ctx = _db.CreateContext();
        var result = await CreateService(ctx).InquireCoverageAsync(new InHouseCoverageInquiryQuery { NationalIdNumber = "3174010101800001" }, CancellationToken.None);

        Assert.False(result.IsEligible);
        Assert.Equal("Fasilitas Berobat Staf RS", result.BenefitPlanName);
        Assert.Equal(12.5m, result.HospitalDiscountPercentage);
        Assert.Equal(0m, result.AnnualQuotaLimit);
        Assert.Equal("Kelas 2", result.InpatientRoomClass);
        Assert.Equal("Berkas tanggungan menunggu verifikasi HR.", result.IneligibilityReason);
    }

    // PLAN-REPAIR-016 M11 (keputusan K4): penyesuaian saldo manual dinonaktifkan karena buku besar hanya menerima USE/RETURN.
    [Fact]
    public async Task Penyesuaian_saldo_manual_ditolak_jelas_tanpa_mengubah_saldo_atau_buku_besar()
    {
        using (var ctx = _db.CreateContext())
        {
            var error = await Assert.ThrowsAsync<InvalidOperationException>(() => CreateService(ctx).AdjustLedgerBalanceAsync(
                new AdjustBalanceManualRequestDto { WorkforceProfileId = _wfRina, AdjustmentAmount = 250_000m, Reason = "Pengembalian kelebihan potong kasir", ReferenceNumber = "BA-UJI-001" },
                Guid.NewGuid(), CancellationToken.None));
            Assert.Contains("tidak tersedia", error.Message);
            Assert.Contains("Billing", error.Message);
        }

        using var check = _db.CreateContext();
        Assert.Equal(12_000_000m, (await check.TrxEmployeeBenefitEnrollments.SingleAsync(x => x.Id == _enrActive)).RemainingAmount);
        Assert.Equal(0, await check.HrdBenefitBalanceMovements.CountAsync());
    }

    [Fact]
    public async Task Antrean_verifikasi_tanggungan_menampilkan_unit_pegawai()
    {
        using var ctx = _db.CreateContext();
        var service = new BenefitEnrollmentService(ctx, NullLogger<BenefitEnrollmentService>.Instance, new NumberSeriesAllocator(new Factory(() => _db.CreateContext())), new BpjsOff());
        var page = await service.GetPendingDependentVerificationsAsync(new PendingDependentVerificationQuery { Page = 1, PageSize = 10 }, CancellationToken.None);

        var row = Assert.Single(page.Items);
        Assert.Equal("Budi Santoso", row.DependentName);
        Assert.Equal("Keperawatan", row.DepartmentName);
    }

    private sealed class Factory(Func<ApplicationDbContext> create) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => create();
    }

    private sealed class BpjsOff : IBpjsFeatureGate
    {
        public bool IsEnabled => false;
        public string DisabledMessage => "BPJS nonaktif";
    }
}

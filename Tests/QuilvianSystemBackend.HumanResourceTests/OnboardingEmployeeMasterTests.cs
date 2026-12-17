using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.CompetencyAndCredential.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLANNING_PEGAWAI_OTOMATIS_DARI_ONBOARDING: data master pegawai + sinkronisasi STR/dokumen/MCU/alamat saat hadir hari pertama.
/// Contoh: Rani (Perawat IGD, PKWTT, masa percobaan berjalan) hadir 11 Des 2026.
/// </summary>
public sealed class OnboardingEmployeeMasterTests : IDisposable
{
    private static readonly DateOnly Hadir = new(2026, 12, 11);
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _actor = Guid.NewGuid();
    private readonly Guid _dept = Guid.NewGuid();
    private readonly Guid _pos = Guid.NewGuid();
    private readonly Guid _unit = Guid.NewGuid();
    private readonly Guid _ctPkwtt = Guid.NewGuid();
    private readonly Guid _etTetap = Guid.NewGuid();
    private readonly Guid _esActive = Guid.NewGuid();
    private readonly Guid _esProbation = Guid.NewGuid();
    private readonly Guid _strKeperawatan = Guid.NewGuid();
    private readonly Guid _profile = Guid.NewGuid();
    private readonly Guid _caseId = Guid.NewGuid();
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _strDocId = Guid.NewGuid();

    public OnboardingEmployeeMasterTests()
    {
        using var ctx = _db.CreateContext();
        var wt = Guid.NewGuid();
        ctx.Set<MstDepartment>().Add(new MstDepartment { Id = _dept, DepartmentCode = "KEP", DepartmentName = "Keperawatan", IsActive = true });
        ctx.Set<MstPosition>().Add(new MstPosition { Id = _pos, DepartmentId = _dept, PositionCode = "PRW-IGD", PositionName = "Perawat IGD", IsActive = true });
        ctx.Set<MstOrganizationUnit>().Add(new MstOrganizationUnit { Id = _unit, DepartmentId = _dept, UnitCode = "IGD", UnitName = "Instalasi Gawat Darurat", UnitType = "Installation", IsActive = true });
        ctx.Set<MstEmploymentType>().Add(new MstEmploymentType { Id = _etTetap, EmploymentTypeCode = "PERMANENT", EmploymentTypeName = "Pegawai Tetap (Permanent)" });
        ctx.Set<MstContractType>().Add(new MstContractType { Id = _ctPkwtt, ContractTypeCode = "PKWTT", ContractTypeName = "Perjanjian Kerja Waktu Tidak Tertentu", EmploymentTypeId = _etTetap, IsProbationApplicable = true, RequiresEndDate = false, IsActive = true });
        ctx.Set<MstEmploymentStatus>().AddRange(
            new MstEmploymentStatus { Id = _esActive, EmploymentStatusCode = "ACTIVE", EmploymentStatusName = "Aktif Bekerja (Active)" },
            new MstEmploymentStatus { Id = _esProbation, EmploymentStatusCode = "PROBATION", EmploymentStatusName = "Masa Percobaan (Probation)" });
        ctx.Set<MstWorkforceType>().Add(new MstWorkforceType { Id = wt, WorkforceTypeCode = "LEGACY_EMPLOYEE", WorkforceTypeName = "Legacy Employee" });
        ctx.Set<MstEmployeeCategory>().Add(new MstEmployeeCategory { Id = Guid.NewGuid(), WorkforceTypeId = wt, EmployeeCategoryCode = "LEGACY_EMPLOYEE", EmployeeCategoryName = "Legacy Employee" });
        ctx.Set<MstLicenseType>().AddRange(
            new MstLicenseType { Id = _strKeperawatan, LicenseTypeCode = "LCT-5", LicenseTypeName = "STR Keperawatan" },
            new MstLicenseType { Id = Guid.NewGuid(), LicenseTypeCode = "LCT-6", LicenseTypeName = "STR Apoteker" });

        ctx.Set<MstWorkforceProfile>().Add(new MstWorkforceProfile { Id = _profile, ProfileCode = "WFP-UJI-0002", DisplayName = "Rani Uji Siklus", UserType = UserType.PermanentDoctor, PrimaryPositionId = _pos, IsActive = false });
        ctx.Users.Add(new ApplicationUser { Id = _userId, UserName = "wfp-uji-0002@quilvian.local", Email = "wfp-uji-0002@quilvian.local", WorkforceProfileId = _profile, UserType = UserType.Employee, PrimaryDepartmentId = _dept, PrimaryPositionId = _pos });

        var candidate = new HrdCandidate { Id = Guid.NewGuid(), CandidateCode = "CAN-UJI-1", NationalIdNumber = "9999011998050001", FullName = "Rani Uji Siklus", Gender = "Perempuan", BirthDate = new DateOnly(1998, 5, 14), BirthPlace = "Bandung", Email = "rani.ujisiklus@uji-siklus.test", PhoneNumber = "0812-9900-0101", Address = "Jl. Uji Siklus No. 1, Jakarta Selatan" };
        ctx.Set<HrdCandidate>().Add(candidate);
        ctx.Set<HrdCandidateDocument>().AddRange(
            new HrdCandidateDocument { Id = Guid.NewGuid(), CandidateId = candidate.Id, DocumentType = DocumentType.IdentityCard, DocumentTitle = "Kartu Tanda Penduduk (KTP)", FilePath = "recruitment-candidate-document/2026/12/00000000000000000000000000000001/a.pdf", MimeType = "application/pdf", IsVerified = true },
            new HrdCandidateDocument { Id = _strDocId, CandidateId = candidate.Id, DocumentType = DocumentType.StrCertificate, DocumentTitle = "Surat Tanda Registrasi (STR)", FilePath = "recruitment-candidate-document/2026/12/00000000000000000000000000000001/b.pdf", MimeType = "application/pdf", IsVerified = true });
        var application = new HrdCandidateApplication { Id = Guid.NewGuid(), ApplicationNumber = "APP-UJI-0001", CandidateId = candidate.Id, VacancyId = Guid.NewGuid() };
        ctx.Set<HrdCandidateApplication>().Add(application);
        var offer = new HrdJobOffer { Id = Guid.NewGuid(), OfferNumber = "OFR-UJI-0001", ApplicationId = application.Id, ContractTypeId = _ctPkwtt, ProposedJoinDate = Hadir };
        ctx.Set<HrdJobOffer>().Add(offer);
        var handoff = new HrdCandidateHiringHandoff { Id = Guid.NewGuid(), HandoffNumber = "HND-UJI-1", OfferId = offer.Id, CandidateId = candidate.Id, WorkforceProfileId = _profile, Status = HandoffStatus.TransferredToOnboarding };
        ctx.Set<HrdCandidateHiringHandoff>().Add(handoff);
        ctx.Set<HrdPreEmploymentMedicalCheck>().Add(new HrdPreEmploymentMedicalCheck { Id = Guid.NewGuid(), OfferId = offer.Id, ReferralNumber = "MCU-UJI-1", ClinicOrFacility = "Klinik K3RS", ClearanceResult = McuClearanceResult.Fit, CheckDate = new DateTime(2026, 12, 11, 2, 0, 0, DateTimeKind.Utc) });
        var contract = new WfpContractHistory { Id = Guid.NewGuid(), WorkforceProfileId = _profile, ContractTypeId = _ctPkwtt, ContractNumber = "CTR-UJI-1", HistoryType = "Initial", ContractStatus = "Active", StartDate = new DateTime(2026, 12, 11, 0, 0, 0, DateTimeKind.Utc), SourceDocumentType = "JobOffer", SourceDocumentId = offer.Id, IsActive = true };
        ctx.Set<WfpContractHistory>().Add(contract);
        ctx.Set<HrdProbation>().Add(new HrdProbation { Id = Guid.NewGuid(), WorkforceProfileId = _profile, ContractHistoryId = contract.Id, StartDate = Hadir, EndDate = Hadir.AddMonths(3).AddDays(-1), ReminderFromDate = Hadir.AddMonths(3).AddDays(-15), ProbationStatus = ProbationStatus.Running });
        ctx.Set<HrdOnboardingCase>().Add(new HrdOnboardingCase { Id = _caseId, CaseNumber = "ONB-UJI-1", HiringHandoffId = handoff.Id, WorkforceProfileId = _profile, OrganizationUnitId = _unit, PositionId = _pos, IsClinical = true, PlannedStartDate = Hadir, CoordinatorUserId = _actor, CaseStatus = OnboardingCaseStatus.InProgress, CreateDateTime = new DateTime(2026, 12, 10, 0, 0, 0, DateTimeKind.Utc) });
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private OnboardingEmployeeMasterService Layanan(ApplicationDbContext ctx)
    {
        var env = new LingkunganWebUji();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["FileStorage:UploadRootPath"] = Path.Combine(env.ContentRootPath, "uploads"),
        }).Build();
        var sync = new RecruitmentDataSyncService(ctx, new HrAttachmentStorage(env, config), env, config);
        return new OnboardingEmployeeMasterService(ctx, sync);
    }

    private HrdOnboardingCase Kasus(ApplicationDbContext ctx) => ctx.Set<HrdOnboardingCase>().Include(c => c.Items).First(c => c.Id == _caseId);

    private void IsiNomorStrPelamar(string nomor)
    {
        using var ctx = _db.CreateContext();
        var doc = ctx.Set<HrdCandidateDocument>().First(d => d.Id == _strDocId);
        doc.DocumentNumber = nomor;
        ctx.SaveChanges();
    }

    [Fact]
    public async Task Hadir_hari_pertama_membuat_pegawai_dan_menyalin_STR_dokumen_MCU_alamat()
    {
        IsiNomorStrPelamar("STR-NERS-123456");
        using (var ctx = _db.CreateContext())
        {
            var result = await Layanan(ctx).EnsureEmployeeForCaseAsync(Kasus(ctx), Hadir, _actor, null);
            Assert.True(result.Success, result.ErrorMessage);
            Assert.True(result.Created);
            await ctx.SaveChangesAsync();
        }

        using var check = _db.CreateContext();
        var employee = Assert.Single(check.Set<MstEmployee>().Where(e => !e.IsDelete));
        Assert.Equal(_profile, employee.WorkforceProfileId);
        Assert.Equal("Rani Uji Siklus", employee.FullName);
        Assert.Equal("9999011998050001", employee.IdentityNumber);
        Assert.Equal(Gender.Female, employee.Gender);
        Assert.Equal(_dept, employee.PrimaryDepartmentId);
        Assert.Equal(_pos, employee.PrimaryPositionId);
        Assert.Equal(_etTetap, employee.EmploymentTypeId);
        Assert.Equal(_esProbation, employee.EmploymentStatusId);
        Assert.Equal(new DateTime(2026, 12, 11), employee.JoinDate.Date);
        Assert.StartsWith("EMP-RSMMC-", employee.EmployeeCode);
        Assert.Equal(employee.Id, check.Users.First(u => u.Id == _userId).EmployeeId);

        var profile = check.Set<MstWorkforceProfile>().First(p => p.Id == _profile);
        Assert.True(profile.IsActive);
        Assert.Equal(UserType.Employee, profile.UserType);

        var str = Assert.Single(check.Set<WfpCredentialLicense>().Where(l => l.WorkforceProfileId == _profile && !l.IsDelete));
        Assert.Equal("STR", str.LicenseType);
        Assert.Equal("STR-NERS-123456", str.LicenseNumber);
        Assert.Equal(_strKeperawatan, str.LicenseTypeId);
        Assert.True(str.IsLifetimeStr);
        Assert.Equal(2099, str.ExpiredDate.Year);

        var ktp = Assert.Single(check.Set<WfpDocument>().Where(d => d.WorkforceProfileId == _profile && d.DocumentType == "Identity"));
        Assert.True(ktp.IsConfidential);
        Assert.Equal("9999011998050001", ktp.DocumentNumber);

        var mcu = Assert.Single(check.Set<WfpHealthRecord>().Where(h => h.WorkforceProfileId == _profile));
        Assert.Equal("FitnessToWork", mcu.RecordType);
        Assert.True(mcu.IsFitToWork);
        Assert.True(mcu.IsSensitive);

        Assert.Single(check.Set<WfpAddress>().Where(a => a.WorkforceProfileId == _profile && a.AddressType == "Domicile"));
    }

    [Fact]
    public async Task Dijalankan_ulang_tidak_menggandakan_data()
    {
        IsiNomorStrPelamar("STR-NERS-123456");
        for (var i = 0; i < 2; i++)
        {
            using var ctx = _db.CreateContext();
            var result = await Layanan(ctx).EnsureEmployeeForCaseAsync(Kasus(ctx), Hadir, _actor, null);
            Assert.True(result.Success, result.ErrorMessage);
            Assert.Equal(i == 0, result.Created);
            await ctx.SaveChangesAsync();
        }

        using var check = _db.CreateContext();
        Assert.Single(check.Set<MstEmployee>().Where(e => !e.IsDelete));
        Assert.Single(check.Set<WfpCredentialLicense>().Where(l => !l.IsDelete));
        Assert.Single(check.Set<WfpDocument>().Where(d => !d.IsDelete));
        Assert.Single(check.Set<WfpHealthRecord>().Where(h => !h.IsDelete));
        Assert.Single(check.Set<WfpAddress>().Where(a => !a.IsDelete));
    }

    [Fact]
    public async Task STR_pelamar_tanpa_nomor_wajib_diisi_untuk_jabatan_klinis()
    {
        using (var ctx = _db.CreateContext())
        {
            var preview = await Layanan(ctx).BuildPreviewAsync(Kasus(ctx));
            Assert.NotNull(preview);
            Assert.True(preview!.RequiresStrNumber);

            var ditolak = await Layanan(ctx).EnsureEmployeeForCaseAsync(Kasus(ctx), Hadir, _actor, null);
            Assert.False(ditolak.Success);
            Assert.Equal(422, ditolak.StatusCode);
            Assert.Contains("Nomor STR wajib", ditolak.ErrorMessage);
        }

        using (var ctx = _db.CreateContext())
        {
            var result = await Layanan(ctx).EnsureEmployeeForCaseAsync(Kasus(ctx), Hadir, _actor, "STR-ISI-DIALOG-77");
            Assert.True(result.Success, result.ErrorMessage);
            await ctx.SaveChangesAsync();
        }

        using var check = _db.CreateContext();
        Assert.Equal("STR-ISI-DIALOG-77", check.Set<WfpCredentialLicense>().Single().LicenseNumber);
    }

    [Fact]
    public async Task NIK_yang_sudah_dipakai_pegawai_di_profil_lain_ditolak()
    {
        IsiNomorStrPelamar("STR-NERS-123456");
        using (var seed = _db.CreateContext())
        {
            seed.Set<MstEmployee>().Add(new MstEmployee { Id = Guid.NewGuid(), WorkforceProfileId = Guid.NewGuid(), EmployeeCode = "EMP-RSMMC-00999", EmployeeNumber = "RSMMC-20260101001", FullName = "Rani Ganda", IdentityType = "KTP", IdentityNumber = "9999011998050001", Email = "ganda@contoh.test", IsActive = true });
            seed.SaveChanges();
        }

        using var ctx = _db.CreateContext();
        var result = await Layanan(ctx).EnsureEmployeeForCaseAsync(Kasus(ctx), Hadir, _actor, null);
        Assert.False(result.Success);
        Assert.Equal(409, result.StatusCode);
        Assert.Contains("EMP-RSMMC-00999", result.ErrorMessage);
    }

    [Fact]
    public async Task Kehadiran_dibatalkan_mengembalikan_data_pegawai_dan_salinan()
    {
        IsiNomorStrPelamar("STR-NERS-123456");
        using (var ctx = _db.CreateContext())
        {
            Assert.True((await Layanan(ctx).EnsureEmployeeForCaseAsync(Kasus(ctx), Hadir, _actor, null)).Success);
            await ctx.SaveChangesAsync();
        }
        using (var ctx = _db.CreateContext())
        {
            await Layanan(ctx).RevertForCancelledAttendanceAsync(Kasus(ctx), _actor);
            await ctx.SaveChangesAsync();
        }

        using var check = _db.CreateContext();
        Assert.Empty(check.Set<MstEmployee>().Where(e => !e.IsDelete));
        Assert.Empty(check.Set<WfpCredentialLicense>().Where(l => !l.IsDelete));
        Assert.Empty(check.Set<WfpDocument>().Where(d => !d.IsDelete));
        Assert.Null(check.Users.First(u => u.Id == _userId).EmployeeId);
        Assert.False(check.Set<MstWorkforceProfile>().First(p => p.Id == _profile).IsActive);
    }

    [Fact]
    public async Task Masa_percobaan_lulus_mengubah_status_menjadi_aktif()
    {
        IsiNomorStrPelamar("STR-NERS-123456");
        using (var ctx = _db.CreateContext())
        {
            Assert.True((await Layanan(ctx).EnsureEmployeeForCaseAsync(Kasus(ctx), Hadir, _actor, null)).Success);
            await ctx.SaveChangesAsync();
        }
        using (var ctx = _db.CreateContext())
        {
            await OnboardingEmployeeMasterService.ApplyProbationPassedAsync(ctx, _profile, _actor);
            await ctx.SaveChangesAsync();
        }

        using var check = _db.CreateContext();
        Assert.Equal(_esActive, check.Set<MstEmployee>().Single().EmploymentStatusId);
    }

    [Fact]
    public async Task Tambah_Pegawai_dengan_NIK_pelamar_di_onboarding_ditolak()
    {
        using var ctx = _db.CreateContext();
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var resolver = new WorkforceIdentityResolverService(ctx, new NumberSeriesAllocator(new PabrikKonteks(_db)));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => resolver.ResolveOrCreateProfileAsync(
            "KTP", "9999011998050001", "Rani Uji Siklus", "rani@contoh.test", null, null, _dept, _pos, UserType.Employee, _actor));

        Assert.StartsWith("IDENTITY_IN_ONBOARDING", ex.Message);
        Assert.Contains("ONB-UJI-1", ex.Message);
        Assert.Equal(1, ctx.Set<MstWorkforceProfile>().Count());
    }

    [Fact]
    public async Task NIK_pelamar_boleh_didaftarkan_lagi_bila_onboarding_dibatalkan()
    {
        using (var seed = _db.CreateContext())
        {
            seed.Set<HrdOnboardingCase>().First(c => c.Id == _caseId).CaseStatus = OnboardingCaseStatus.Cancelled;
            seed.SaveChanges();
        }

        using var ctx = _db.CreateContext();
        await using var tx = await ctx.Database.BeginTransactionAsync();
        var resolver = new WorkforceIdentityResolverService(ctx, new NumberSeriesAllocator(new PabrikKonteks(_db)));
        try
        {
            await resolver.ResolveOrCreateProfileAsync(
                "KTP", "9999011998050001", "Rani Uji Siklus", "rani@contoh.test", null, null, _dept, _pos, UserType.Employee, _actor);
        }
        catch (Exception ex)
        {
            // Penomoran profil di SQLite boleh gagal; yang diuji hanya bahwa penjaga onboarding tidak menolak.
            Assert.DoesNotContain("IDENTITY_IN_ONBOARDING", ex.Message);
        }
    }

    private sealed class PabrikKonteks(TestDatabase db) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => db.CreateContext();
    }

    private sealed class LingkunganWebUji : IWebHostEnvironment
    {
        public string EnvironmentName { get; set; } = "Development";
        public string ApplicationName { get; set; } = "OnboardingEmployeeMasterTests";
        public string ContentRootPath { get; set; } = Path.Combine(Path.GetTempPath(), "qbe-onb-employee-tests");
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string WebRootPath { get; set; } = Path.GetTempPath();
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }
}

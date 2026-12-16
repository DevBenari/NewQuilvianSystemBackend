using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// Pengujian regresi PLAN-REPAIR-033, 034, 035, 036, dan 037 (Siklus Kepegawaian).
/// </summary>
public sealed class SiklusKepegawaianPlanRepair033To037Tests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();

    private sealed class PabrikKonteks(TestDatabase db) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => db.CreateContext();
    }

    private sealed class StubLifecycleAttachmentService : IHrdLifecycleAttachmentService
    {
        public Task<(bool IsSuccess, string? ErrorMessage, string? StoragePath, string? FileName, string? ContentType, long? FileSize)> ValidateAndSaveAttachmentAsync(
            IFormFile file, string subFolder, CancellationToken cancellationToken = default)
            => Task.FromResult<(bool, string?, string?, string?, string?, long?)>((true, null, "stub/path.pdf", "stub.pdf", "application/pdf", 128));

        public Task<(bool Exists, Stream? Stream, string? ContentType, string? FileName)> GetAttachmentStreamAsync(
            string storagePath, CancellationToken cancellationToken = default)
            => Task.FromResult<(bool, Stream?, string?, string?)>((false, null, null, null));

        public Task DeleteAttachmentAsync(string? storagePath, CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }

    public void Dispose() => _db.Dispose();

    private static DateTime Utc(int y, int m, int d) => new(y, m, d, 0, 0, 0, DateTimeKind.Utc);

    private static ClaimsPrincipal BuatPrincipal(Guid userId, string email, params string[] permissions)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new("sub", userId.ToString()),
            new(ClaimTypes.Name, email),
            new(ClaimTypes.Email, email),
        };
        foreach (var p in permissions)
        {
            claims.Add(new Claim("Permission", p));
        }
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
    }

    [Fact]
    public async Task PlanRepair033_SkMutasiUnit_MemperbaruiUnitPenempatanJabatan_DanTanggalTutupTidakTerbalik()
    {
        var deptId = Guid.NewGuid();
        var unitIgdId = Guid.NewGuid();
        var unitIrnaId = Guid.NewGuid();
        var posPerawatId = Guid.NewGuid();
        var posSeniorId = Guid.NewGuid();
        var profileId = Guid.NewGuid();
        var creatorId = Guid.NewGuid();
        var approverId = Guid.NewGuid();

        using (var seed = _db.CreateContext())
        {
            seed.MstDepartments.Add(new MstDepartment { Id = deptId, DepartmentCode = "KEP", DepartmentName = "Keperawatan", IsActive = true });
            seed.MstOrganizationUnits.AddRange(
                new MstOrganizationUnit { Id = unitIgdId, DepartmentId = deptId, UnitCode = "IGD", UnitName = "Instalasi Gawat Darurat", UnitType = "Installation", IsActive = true },
                new MstOrganizationUnit { Id = unitIrnaId, DepartmentId = deptId, UnitCode = "IRNA", UnitName = "Instalasi Rawat Inap", UnitType = "Installation", IsActive = true });
            seed.MstPositions.AddRange(
                new MstPosition { Id = posPerawatId, DepartmentId = deptId, PositionCode = "PRW-1", PositionName = "Perawat Pelaksana", IsActive = true },
                new MstPosition { Id = posSeniorId, DepartmentId = deptId, PositionCode = "PRW-2", PositionName = "Perawat Senior", IsActive = true });
            seed.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = profileId, ProfileCode = "WFP-033", DisplayName = "Rani Uji Mutasi", UserType = UserType.Employee, PrimaryDepartmentId = deptId, PrimaryPositionId = posPerawatId, IsActive = true });

            var orgAssign = new WfpOrganizationAssignment
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = profileId,
                OrganizationUnitId = unitIgdId,
                DepartmentId = deptId,
                PositionId = posPerawatId,
                AssignmentType = "Primary",
                IsPrimary = true,
                EffectiveStartDate = Utc(2026, 12, 11),
                IsActive = true
            };
            seed.WfpOrganizationAssignments.Add(orgAssign);
            seed.WfpPositionAssignments.Add(new WfpPositionAssignment
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = profileId,
                OrganizationAssignmentId = orgAssign.Id,
                OrganizationUnitId = unitIgdId,
                DepartmentId = deptId,
                PositionId = posPerawatId,
                AssignmentType = "Substantive",
                IsPrimary = true,
                EffectiveStartDate = Utc(2026, 12, 11),
                IsActive = true
            });
            seed.SaveChanges();
        }

        // 1. SK Mutasi hanya mengubah Unit (IGD -> IRNA) pada tanggal efektif yang sama (2026-12-11)
        using (var ctx = _db.CreateContext())
        {
            var svc = new HrdPersonnelActionOrderService(ctx, new NumberSeriesAllocator(new PabrikKonteks(_db)));
            var draft = await svc.CreateDraftOrderAsync(new CreatePersonnelActionOrderRequest
            {
                WorkforceProfileId = profileId,
                ActionCategory = "Mutation",
                EffectiveDate = Utc(2026, 12, 11),
                TargetOrganizationUnitId = unitIrnaId,
                ReasonText = "Mutasi penempatan unit kerja ke Instalasi Rawat Inap sesuai kebutuhan ruangan."
            }, creatorId);

            // Lampirkan scan SK agar lolos gerbang HRD-DEC-056
            var entity = await ctx.HrdPersonnelActionOrders.FirstAsync(x => x.Id == draft.Id);
            entity.SignedDocumentPath = "signed/sk-mutasi-033.pdf";
            await ctx.SaveChangesAsync();

            await svc.SubmitOrderAsync(draft.Id, creatorId);
            await svc.ApproveOrderAsync(draft.Id, approverId);
        }

        // Cek: WfpPositionAssignment lama tertutup dengan EffectiveEndDate >= EffectiveStartDate, dan yg aktif berada di IRNA!
        using (var check = _db.CreateContext())
        {
            var allPos = await check.WfpPositionAssignments.Where(x => x.WorkforceProfileId == profileId && !x.IsDelete).ToListAsync();
            Assert.Equal(2, allPos.Count);

            var closedPos = allPos.Single(x => !x.IsActive);
            Assert.Equal(unitIgdId, closedPos.OrganizationUnitId);
            Assert.NotNull(closedPos.EffectiveEndDate);
            Assert.True(closedPos.EffectiveEndDate!.Value.Date >= closedPos.EffectiveStartDate.Date,
                $"Tanggal berakhir ({closedPos.EffectiveEndDate}) tidak boleh lebih kecil dari tanggal mulai ({closedPos.EffectiveStartDate}).");

            var activePos = allPos.Single(x => x.IsActive);
            Assert.Equal(unitIrnaId, activePos.OrganizationUnitId);
            Assert.Equal(posPerawatId, activePos.PositionId);
        }

        // 2. SK Promosi berikutnya hanya mengisi TargetPositionId (tanpa TargetOrganizationUnitId) -> harus tetap mewarisi IRNA!
        using (var ctx = _db.CreateContext())
        {
            var svc = new HrdPersonnelActionOrderService(ctx, new NumberSeriesAllocator(new PabrikKonteks(_db)));
            var draft = await svc.CreateDraftOrderAsync(new CreatePersonnelActionOrderRequest
            {
                WorkforceProfileId = profileId,
                ActionCategory = "Promotion",
                EffectiveDate = Utc(2026, 12, 11),
                TargetPositionId = posSeniorId,
                ReasonText = "Promosi jabatan menjadi Perawat Senior berdasarkan penilaian kinerja tahunan."
            }, creatorId);

            var entity = await ctx.HrdPersonnelActionOrders.FirstAsync(x => x.Id == draft.Id);
            entity.SignedDocumentPath = "signed/sk-promosi-033.pdf";
            await ctx.SaveChangesAsync();

            await svc.SubmitOrderAsync(draft.Id, creatorId);
            await svc.ApproveOrderAsync(draft.Id, approverId);
        }

        using (var check = _db.CreateContext())
        {
            var activePos = await check.WfpPositionAssignments
                .SingleAsync(x => x.WorkforceProfileId == profileId && x.IsActive && !x.IsDelete);
            Assert.Equal(unitIrnaId, activePos.OrganizationUnitId);
            Assert.Equal(posSeniorId, activePos.PositionId);
        }
    }

    [Fact]
    public async Task PlanRepair037_08_SkPltTanpaTargetPenempatan_Ditolak()
    {
        var profileId = Guid.NewGuid();
        using (var seed = _db.CreateContext())
        {
            seed.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = profileId, ProfileCode = "WFP-PLT", DisplayName = "Pegawai Uji Plt", UserType = UserType.Employee, IsActive = true });
            seed.SaveChanges();
        }

        using var ctx = _db.CreateContext();
        var svc = new HrdPersonnelActionOrderService(ctx, new NumberSeriesAllocator(new PabrikKonteks(_db)));

        var ex = await Assert.ThrowsAsync<ArgumentException>(() => svc.CreateDraftOrderAsync(new CreatePersonnelActionOrderRequest
        {
            WorkforceProfileId = profileId,
            ActionCategory = "TemporaryAssignment",
            EffectiveDate = Utc(2026, 12, 11),
            ReasonText = "Penugasan sementara tanpa tujuan penempatan seharusnya ditolak."
        }, Guid.NewGuid()));

        Assert.Contains("minimal satu tujuan", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task PlanRepair035_OffboardingTemplateCrud_DanFallbackTigaTugasStandar()
    {
        var actorId = Guid.NewGuid();
        using (var ctx = _db.CreateContext())
        {
            var svc = new OffboardingTemplateService(ctx);
            var created = await svc.CreateAsync(new CreateOffboardingTemplateRequest
            {
                TemplateCode = "OFT-RS-01",
                TemplateName = "Template Serah Terima Standar RS",
                SeparationType = "Resignation",
                TargetCompletionDays = 14,
                IsDefault = true,
                Tasks = new List<OffboardingTemplateTaskRequest>
                {
                    new() { TaskCode = "T-01", TaskName = "Serah terima berkas ruangan", TaskCategory = "WorkUnitHandover", ResponsiblePartyType = "UnitHead", DueDayOffset = -3, IsRequired = true, SortOrder = 1 }
                }
            }, actorId);

            Assert.Equal("OFT-RS-01", created.TemplateCode);
            Assert.Single(created.Tasks);

            var addedTask = await svc.AddTaskAsync(created.Id, new OffboardingTemplateTaskRequest
            {
                TaskCode = "T-02",
                TaskName = "Pengembalian kartu akses",
                TaskCategory = "AssetReturn",
                ResponsiblePartyType = "GeneralAffairs",
                DueDayOffset = -1,
                IsRequired = true,
                SortOrder = 2
            }, actorId);
            Assert.Equal("T-02", addedTask.TaskCode);

            var detail = await svc.GetByIdAsync(created.Id);
            Assert.NotNull(detail);
            Assert.Equal(2, detail!.Tasks.Count);

            var toggled = await svc.ToggleStatusAsync(created.Id, false, actorId);
            Assert.False(toggled.IsActive);
        }

        // Fallback 3 tugas standar RS saat template kosong
        var fallbackTasks = OffboardingHandoverService.BuildDefaultHandoverTasks(Guid.NewGuid(), Utc(2027, 1, 15), actorId, DateTime.UtcNow);
        Assert.Equal(3, fallbackTasks.Count);
        Assert.Equal(new[] { "HO-UNIT-01", "HO-DOC-02", "HO-ASSET-03" }, fallbackTasks.Select(t => t.TaskCode).ToArray());
    }

    [Fact]
    public async Task PlanRepair036_PreceptorshipDetail_CanDeclareIndependentHanyaTrueUntukKepalaUnit()
    {
        var unitIgdId = Guid.NewGuid();
        var deptId = Guid.NewGuid();
        var posId = Guid.NewGuid();
        var newHireProfileId = Guid.NewGuid();
        var preceptorProfileId = Guid.NewGuid();
        var unitHeadProfileId = Guid.NewGuid();
        var unitHeadUserId = Guid.NewGuid();
        var hrUserId = Guid.NewGuid();
        var onboardingCaseId = Guid.NewGuid();
        var preceptorshipId = Guid.NewGuid();

        using (var seed = _db.CreateContext())
        {
            seed.MstDepartments.Add(new MstDepartment { Id = deptId, DepartmentCode = "KEP", DepartmentName = "Keperawatan", IsActive = true });
            seed.MstOrganizationUnits.Add(new MstOrganizationUnit { Id = unitIgdId, DepartmentId = deptId, UnitCode = "IGD", UnitName = "IGD", UnitType = "Installation", IsActive = true });
            seed.MstPositions.Add(new MstPosition { Id = posId, DepartmentId = deptId, PositionCode = "PRW", PositionName = "Perawat", IsActive = true });
            seed.MstWorkforceProfiles.AddRange(
                new MstWorkforceProfile { Id = newHireProfileId, ProfileCode = "WFP-NH", DisplayName = "Perawat Baru", UserType = UserType.Employee, IsActive = true },
                new MstWorkforceProfile { Id = preceptorProfileId, ProfileCode = "WFP-PC", DisplayName = "Preceptor IGD", UserType = UserType.Employee, IsActive = true },
                new MstWorkforceProfile { Id = unitHeadProfileId, ProfileCode = "WFP-KU", DisplayName = "Kepala Ruangan IGD", UserType = UserType.Employee, IsActive = true });
            seed.Users.AddRange(
                new ApplicationUser { Id = unitHeadUserId, UserName = "karu.igd", Email = "karu@rs.test", DisplayName = "Kepala Ruangan IGD", UserCode = "KU01", UserType = UserType.Employee, WorkforceProfileId = unitHeadProfileId, IsActive = true },
                new ApplicationUser { Id = hrUserId, UserName = "hr.staff", Email = "hr@rs.test", DisplayName = "Staf HR", UserCode = "HR01", UserType = UserType.Employee, IsActive = true });
            seed.WfpOrganizationAssignments.Add(new WfpOrganizationAssignment
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = unitHeadProfileId,
                OrganizationUnitId = unitIgdId,
                DepartmentId = deptId,
                PositionId = posId,
                AssignmentType = "Primary",
                IsManagerialAssignment = true,
                EffectiveStartDate = Utc(2026, 1, 1),
                IsActive = true
            });
            seed.HrdOnboardingCases.Add(new HrdOnboardingCase
            {
                Id = onboardingCaseId,
                CaseNumber = "ONB-036-0001",
                HiringHandoffId = Guid.NewGuid(),
                WorkforceProfileId = newHireProfileId,
                OrganizationUnitId = unitIgdId,
                PositionId = posId,
                IsClinical = true,
                PlannedStartDate = new DateOnly(2026, 12, 11),
                CoordinatorUserId = hrUserId,
                CaseStatus = OnboardingCaseStatus.InProgress,
                CreateDateTime = DateTime.UtcNow
            });
            seed.HrdClinicalPreceptorships.Add(new HrdClinicalPreceptorship
            {
                Id = preceptorshipId,
                OnboardingCaseId = onboardingCaseId,
                WorkforceProfileId = newHireProfileId,
                OrganizationUnitId = unitIgdId,
                AccompaniedSince = new DateOnly(2026, 12, 11),
                PreceptorshipStatus = PreceptorshipStatus.Accompanied,
                CreateDateTime = DateTime.UtcNow
            });
            seed.SaveChanges();
        }

        using var ctx = _db.CreateContext();
        var svc = new HrdClinicalPreceptorshipService(ctx, new StubLifecycleAttachmentService());

        var unitHeadUser = BuatPrincipal(unitHeadUserId, "karu@rs.test", "WorkforcePreceptorship:Read", "WorkforcePreceptorship:Manage");
        var hrUser = BuatPrincipal(hrUserId, "hr@rs.test", "WorkforcePreceptorship:Read", "WorkforcePreceptorship:Manage", "WorkforceOnboardingCase:ReadAllUnits");

        var resUnitHead = await svc.GetByIdAsync(preceptorshipId, unitHeadUser);
        Assert.True(resUnitHead.Success, resUnitHead.Message);
        Assert.True(resUnitHead.Data!.CanDeclareIndependent);
        Assert.True(resUnitHead.Data!.CanChangePreceptor);

        var resHr = await svc.GetByIdAsync(preceptorshipId, hrUser);
        Assert.True(resHr.Success, resHr.Message);
        Assert.False(resHr.Data!.CanDeclareIndependent);
        Assert.False(resHr.Data!.CanChangePreceptor);
    }

    [Fact]
    public async Task PlanRepair037_03_OfferApproval_MenolakPenyetujuSamaTahapDua_DanSimpanNamaLengkap()
    {
        var creatorId = Guid.NewGuid();
        var approver1Id = Guid.NewGuid();
        var approver2Id = Guid.NewGuid();
        var approver1ProfileId = Guid.NewGuid();
        var approver2ProfileId = Guid.NewGuid();
        var offerId = Guid.NewGuid();

        using (var seed = _db.CreateContext())
        {
            var candidate = new HrdCandidate { Id = Guid.NewGuid(), CandidateCode = "CAN-037", FullName = "Pelamar Uji Offer", Email = "pelamar@uji.test", NationalIdNumber = "3171000000000037" };
            var app = new HrdCandidateApplication { Id = Guid.NewGuid(), ApplicationNumber = "APP-037", CandidateId = candidate.Id, VacancyId = Guid.NewGuid() };
            seed.HrdCandidates.Add(candidate);
            seed.HrdCandidateApplications.Add(app);
            seed.MstWorkforceProfiles.AddRange(
                new MstWorkforceProfile { Id = approver1ProfileId, ProfileCode = "WFP-H1", DisplayName = "Hartini, S.Psi", UserType = UserType.Employee, IsActive = true },
                new MstWorkforceProfile { Id = approver2ProfileId, ProfileCode = "WFP-H2", DisplayName = "dr. Hendra Wijaya", UserType = UserType.Employee, IsActive = true });
            seed.Users.AddRange(
                new ApplicationUser { Id = approver1Id, UserName = "hartini", Email = "hartini@rs.test", DisplayName = "Hartini", UserCode = "HR01", UserType = UserType.Employee, WorkforceProfileId = approver1ProfileId, IsActive = true },
                new ApplicationUser { Id = approver2Id, UserName = "hendra", Email = "hendra@rs.test", DisplayName = "Hendra", UserCode = "DR01", UserType = UserType.Employee, WorkforceProfileId = approver2ProfileId, IsActive = true });
            seed.HrdJobOffers.Add(new HrdJobOffer
            {
                Id = offerId,
                OfferNumber = "OFR-037-0001",
                ApplicationId = app.Id,
                ApprovalTier = JobOfferApprovalTier.Tier13Standard,
                Status = JobOfferStatus.Draft,
                OfferedBasicSalary = 6000000m,
                OfferedPositionTitle = "Perawat IGD",
                ProposedJoinDate = new DateOnly(2027, 1, 2),
                CreateBy = creatorId,
                CreateDateTime = DateTime.UtcNow
            });
            seed.SaveChanges();
        }

        using var ctx = _db.CreateContext();
        var svc = new JobOfferApprovalService(ctx);

        var approver1 = BuatPrincipal(approver1Id, "hartini@rs.test");
        var approver2 = BuatPrincipal(approver2Id, "hendra@rs.test");

        // Tahap 1 oleh Hartini -> sukses, nama tersimpan "Hartini, S.Psi"
        var step1 = await svc.ApproveOfferStepAsync(offerId, new ApproveJobOfferRequest { Notes = "Disetujui tahap 1" }, approver1);
        Assert.True(step1.Success);
        Assert.Equal("Hartini, S.Psi", step1.Data!.ApproverName);

        // Tahap 2 oleh Hartini lagi -> ditolak 403 (K-037-01 Opsi 1)
        var step2Same = await svc.ApproveOfferStepAsync(offerId, new ApproveJobOfferRequest { Notes = "Coba setuju lagi" }, approver1);
        Assert.False(step2Same.Success);
        Assert.Equal(403, step2Same.StatusCode);

        // Tahap 2 oleh dr. Hendra -> sukses & status offer menjadi Approved
        var step2Diff = await svc.ApproveOfferStepAsync(offerId, new ApproveJobOfferRequest { Notes = "Disetujui tahap 2" }, approver2);
        Assert.True(step2Diff.Success);
        Assert.Equal("dr. Hendra Wijaya", step2Diff.Data!.ApproverName);

        var updatedOffer = await ctx.HrdJobOffers.FirstAsync(o => o.Id == offerId);
        Assert.Equal(JobOfferStatus.Approved, updatedOffer.Status);
    }

    [Fact]
    public async Task PlanRepair037_15_Dan_16_PhkMengisiNamaNip_PeringatanSp3_DanSinkronApproval()
    {
        var profileId = Guid.NewGuid();
        var employeeId = Guid.NewGuid();
        using (var seed = _db.CreateContext())
        {
            seed.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = profileId, ProfileCode = "WFP-037", DisplayName = "Wulan Uji Siklus", UserType = UserType.Employee, IsActive = true });
            seed.MstEmployees.Add(new MstEmployee
            {
                Id = employeeId,
                WorkforceProfileId = profileId,
                EmployeeCode = "EMP-037",
                EmployeeNumber = "EMP-RSMMC-00099",
                FullName = "Wulan Uji Siklus",
                IdentityType = "KTP",
                IdentityNumber = "3171000000000099",
                Email = "wulan.uji@rs.test",
                BirthDate = Utc(1995, 4, 10),
                JoinDate = Utc(2023, 1, 1),
                PrimaryDepartmentId = Guid.NewGuid(),
                PrimaryPositionId = Guid.NewGuid(),
                WorkforceTypeId = Guid.NewGuid(),
                EmployeeCategoryId = Guid.NewGuid(),
                EmploymentTypeId = Guid.NewGuid(),
                EmploymentStatusId = Guid.NewGuid(),
                IsActive = true
            });
            // PLAN-REPAIR-045: penghitung dan pengesah pesangon wajib akun yang dikenal dan berbeda orang.
            foreach (var email in new[] { "hr@rs.test", "finance@rs.test" })
            {
                seed.Users.Add(new ApplicationUser { Id = Guid.NewGuid(), UserName = email, NormalizedUserName = email.ToUpperInvariant(), Email = email, NormalizedEmail = email.ToUpperInvariant(), UserCode = email[..2].ToUpperInvariant() + "XXXXXX", DisplayName = email, UserType = UserType.Employee, IsActive = true });
            }
            seed.SaveChanges();
        }

        Guid separationId;
        using (var ctx = _db.CreateContext())
        {
            var uow = new EmployeeRelationUnitOfWork(ctx);
            var sepSvc = new EmployeeSeparationService(uow, new NumberSeriesAllocator(new PabrikKonteks(_db)));

            var initiated = await sepSvc.InitiateSeparationAsync(new InitiateSeparationRequestDto
            {
                EmployeeId = employeeId,
                SeparationReason = "DisciplinarySP3",
                NoticeDate = Utc(2026, 12, 11),
                EffectiveDate = Utc(2027, 1, 15)
            }, "hr@rs.test");

            separationId = initiated.SeparationId;
            Assert.Equal("Wulan Uji Siklus", initiated.EmployeeName);
            Assert.Equal("EMP-RSMMC-00099", initiated.EmployeeNumber);
            Assert.False(string.IsNullOrWhiteSpace(initiated.WarningMessage));

            var list = await sepSvc.GetSeparationsAsync(null, null, null, 1, 10);
            var row = Assert.Single(list.Items);
            Assert.Equal("Wulan Uji Siklus", row.EmployeeName);
            Assert.Equal("EMP-RSMMC-00099", row.EmployeeNumber);

            var sevSvc = new SeveranceCalculationEngine(uow);
            await sevSvc.CalculateSeveranceAsync(new CalculateSeveranceRequestDto
            {
                SeparationId = separationId,
                BaseMonthlyWage = 6000000m,
                UnusedLeaveDays = 2
            }, "hr@rs.test");

            await sevSvc.ApproveSeveranceAsync(separationId, new ApproveSeveranceRequestDto
            {
                IsApproved = true,
                Notes = "Disetujui keuangan"
            }, "finance@rs.test");
        }

        using (var verify = _db.CreateContext())
        {
            var sep = await verify.TrxEmployeeSeparations.SingleAsync(x => x.Id == separationId);
            Assert.Equal("Approved", sep.ApprovalStatus);
        }
    }
}

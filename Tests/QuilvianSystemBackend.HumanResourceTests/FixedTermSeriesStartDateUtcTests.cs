using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Models;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.HumanResource;

// PLAN-REPAIR-019 (2 Des 2026) — memastikan FixedTermSeriesStartDate (kolom PostgreSQL timestamp with time zone)
// selalu ditulis dengan DateTimeKind.Utc pada:
//   1. HiringHandoffService.GenerateHandoffAsync -> CreateFromHandoffAsync -> CreateDraftFromOfferAsync (PKWT)
//   2. HrdEmploymentContractService.CreateFollowUpDraftAsync (fallback dari parent.StartDate bertipe date / Unspecified)
//   3. HrdInitialContractBatchService.ApplyInitialBatchAsync (batch data awal PKWT)
//   4. WfpContractHistoryWriteService (penjaga terpusat normalisasi timestamp)
public sealed class FixedTermSeriesStartDateUtcTests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly TimestamptzKindGuardInterceptor _timestamptzGuard = new();

    private sealed class TimestamptzKindGuardInterceptor : SaveChangesInterceptor
    {
        public List<(string Entity, DateTime Value)> CapturedFixedTermSeriesStartDates { get; } = new();

        private void Validate(DbContext? context)
        {
            if (context == null) return;
            foreach (var entry in context.ChangeTracker.Entries()
                         .Where(e => e.State is EntityState.Added or EntityState.Modified))
            {
                foreach (var prop in entry.Properties)
                {
                    if (entry.State == EntityState.Modified && !prop.IsModified) continue;
                    if (prop.Metadata.GetColumnType() != "timestamp with time zone") continue;
                    if (prop.CurrentValue is DateTime dt)
                    {
                        if (dt.Kind != DateTimeKind.Utc)
                        {
                            throw new ArgumentException(
                                $"Cannot write DateTime with Kind={dt.Kind} to PostgreSQL type 'timestamp with time zone' on {entry.Metadata.ClrType.Name}.{prop.Metadata.Name}.");
                        }

                        if (prop.Metadata.Name == nameof(WfpContractHistory.FixedTermSeriesStartDate))
                        {
                            CapturedFixedTermSeriesStartDates.Add((entry.Metadata.ClrType.Name, dt));
                        }
                    }
                }
            }
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            Validate(eventData.Context);
            return result;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            Validate(eventData.Context);
            return ValueTask.FromResult(result);
        }
    }

    private sealed class StubUserAccountService : IEmployeeUserAccountService
    {
        public Task<(bool Success, string Message, ApplicationUser? User, string? InitialPassword)> CreateForWorkforceProfileAsync(
            Guid workforceProfileId,
            Guid actorUserId,
            bool isFingerprintRegistrationEnabled = false,
            string? fingerprintRegistrationReason = null,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<(bool, string, ApplicationUser?, string?)>((false, "Uji tanpa pembuatan akun.", null, null));

        public Task<(bool Success, string Message)> ActivateAsync(
            Guid applicationUserId,
            Guid actorUserId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult((true, "OK"));
    }

    public void Dispose() => _db.Dispose();

    private ApplicationDbContext CreateGuardedContext() => _db.CreateContext(_timestamptzGuard);

    private static HrdEmploymentContractService BuildContractService(ApplicationDbContext ctx, Guid actorId)
    {
        var permissionService = Pelaku.Izin(ctx);
        var writeService = new WfpContractHistoryWriteService(ctx, new EmployeeEmploymentRecordService(ctx));
        return new HrdEmploymentContractService(
            ctx,
            writeService,
            Pengganti.Buat<IWfpNewHireAssignmentService>(),
            Pengganti.Buat<IHrdProbationService>(),
            Pengganti.Buat<IHrdLifecycleAttachmentService>(),
            new HrdNumberSeriesService(ctx),
            new ResignationLifecycleHandoffService(ctx, null!, null!),
            Pengganti.Buat<IHrdEmploymentLifecycleWorkflowIntegrationService>(),
            new HrdFixedTermPolicyService(),
            permissionService,
            new HrdUnitScopeService(ctx, permissionService, Pelaku.Sebagai(actorId)));
    }

    private static ClaimsPrincipal MakeActor(Guid actorId) =>
        new(new ClaimsIdentity(
            new[]
            {
                new Claim(ClaimTypes.NameIdentifier, actorId.ToString()),
                new Claim("user_id", actorId.ToString())
            },
            "Uji"));

    [Fact]
    public async Task GenerateHandoff_PKWT_Menyimpan_FixedTermSeriesStartDate_Dengan_Utc_Dan_Tanggal_Kalender_Utuh()
    {
        var actorId = Guid.NewGuid();
        var siteId = Guid.NewGuid();
        var unitId = Guid.NewGuid();
        var positionId = Guid.NewGuid();
        var salaryGradeId = Guid.NewGuid();
        var contractTypePkwtId = Guid.NewGuid();
        var headcountId = Guid.NewGuid();
        var seatId = Guid.NewGuid();
        var reqId = Guid.NewGuid();
        var vacancyId = Guid.NewGuid();
        var candidateId = Guid.NewGuid();
        var applicationId = Guid.NewGuid();
        var offerId = Guid.NewGuid();
        var joinDate = new DateOnly(2026, 12, 5);

        using (var seed = _db.CreateContext())
        {
            seed.Users.Add(new ApplicationUser
            {
                Id = actorId,
                UserName = "hartini.uji",
                UserCode = "USR-UJI-1",
                DisplayName = "Hartini Uji",
                Email = "hartini.uji@rsmmc.local",
                UserType = UserType.Employee,
                IsActive = true
            });
            seed.MstHospitalSites.Add(new MstHospitalSite { Id = siteId, SiteCode = "MMC", SiteName = "RS MMC", IsActive = true });
            seed.MstOrganizationUnits.Add(new MstOrganizationUnit { Id = unitId, UnitCode = "IGD", UnitName = "IGD", IsActive = true });
            seed.MstPositions.Add(new MstPosition { Id = positionId, PositionCode = "PRW-IGD", PositionName = "Perawat IGD", IsActive = true });
            seed.MstSalaryGrades.Add(new MstSalaryGrade
            {
                Id = salaryGradeId,
                SalaryGradeCode = "SG-PRW",
                SalaryGradeName = "Grade Perawat",
                CurrencyCode = "IDR",
                MinimumSalary = 5000000m,
                MidpointSalary = 6000000m,
                MaximumSalary = 7500000m,
                IsActive = true
            });
            seed.MstContractTypes.Add(new MstContractType
            {
                Id = contractTypePkwtId,
                ContractTypeCode = "PKWT",
                ContractTypeName = "Perjanjian Kerja Waktu Tertentu (Kontrak)",
                RequiresEndDate = true,
                IsProbationApplicable = false,
                DefaultDurationMonths = 12,
                IsActive = true
            });
            seed.HrdHeadcountRequests.Add(new HrdHeadcountRequest
            {
                Id = headcountId,
                RequestNumber = "REQ-202611-0002",
                HospitalSiteId = siteId,
                OrganizationUnitId = unitId,
                PositionId = positionId,
                SalaryGradeId = salaryGradeId,
                RequestedQuantity = 1m,
                ExternalSeatCount = 1,
                RequestStatus = HeadcountRequestStatus.ReadyForRecruitment
            });
            seed.HrdHeadcountRequestSeats.Add(new HrdHeadcountRequestSeat
            {
                Id = seatId,
                HeadcountRequestId = headcountId,
                SeatNumber = 1,
                FulfilmentSource = HeadcountFulfilmentSource.External,
                SeatStatus = HeadcountSeatStatus.Open
            });
            seed.HrdJobRequisitions.Add(new HrdJobRequisition
            {
                Id = reqId,
                RequisitionNumber = "JRQ-202611-0001",
                HeadcountRequestId = headcountId,
                HospitalSiteId = siteId,
                OrganizationUnitId = unitId,
                PositionId = positionId,
                RequestedSeats = 1,
                ApprovedSeats = 1,
                Status = JobRequisitionStatus.Approved
            });
            seed.HrdJobVacancies.Add(new HrdJobVacancy
            {
                Id = vacancyId,
                VacancyNumber = "VAC-202611-0001",
                RequisitionId = reqId,
                Title = "Perawat IGD",
                IsClinical = true,
                QuotaSeats = 1,
                Status = JobVacancyStatus.Published
            });
            seed.HrdCandidates.Add(new HrdCandidate
            {
                Id = candidateId,
                CandidateCode = "CND-202611-0001",
                FullName = "Aulia Rahma Pratama",
                NationalIdNumber = "3174010101990001",
                Email = "aulia.rahma@uji.local",
                PhoneNumber = "081234567890",
                Status = CandidateStatus.Active
            });
            seed.HrdCandidateApplications.Add(new HrdCandidateApplication
            {
                Id = applicationId,
                ApplicationNumber = "APP-202611-0001",
                CandidateId = candidateId,
                VacancyId = vacancyId,
                CurrentStage = ApplicationStage.MedicalCheckup,
                StageStatus = "McuCleared"
            });
            seed.HrdJobOffers.Add(new HrdJobOffer
            {
                Id = offerId,
                OfferNumber = "OFR-20261126-0001",
                ApplicationId = applicationId,
                SalaryGradeId = salaryGradeId,
                ContractTypeId = contractTypePkwtId,
                ContractDurationMonths = 12,
                OfferedBasicSalary = 6000000m,
                MaximumGradeSalary = 7500000m,
                OfferedPositionTitle = "Perawat IGD",
                ProposedJoinDate = joinDate,
                OfferDate = DateTime.UtcNow.AddDays(-5),
                ExpiryDate = DateTime.UtcNow.AddDays(5),
                Status = JobOfferStatus.FinalAccepted
            });
            seed.HrdPreEmploymentMedicalChecks.Add(new HrdPreEmploymentMedicalCheck
            {
                Id = Guid.NewGuid(),
                OfferId = offerId,
                ReferralNumber = "MCU-202611-0001",
                ClearanceResult = McuClearanceResult.Fit,
                ExaminingDoctorName = "dr. K3RS"
            });
            seed.SaveChanges();
        }

        using var ctx = CreateGuardedContext();
        var contractSvc = BuildContractService(ctx, actorId);
        var onboardingSvc = new HrdOnboardingCaseService(
            ctx,
            new HrdNumberSeriesService(ctx),
            contractSvc,
            new StubUserAccountService(),
            Pengganti.Buat<IHrdLifecycleAttachmentService>(),
            Pengganti.Buat<IHrdClinicalPreceptorshipService>(),
            Pelaku.Izin(ctx),
            new HrdUnitScopeService(ctx, Pelaku.Izin(ctx), Pelaku.Sebagai(actorId)));
        var handoffSvc = new HiringHandoffService(ctx, onboardingSvc);

        var res = await handoffSvc.GenerateHandoffAsync(new GenerateHiringHandoffRequest
        {
            OfferId = offerId,
            HeadcountRequestSeatId = seatId,
            Notes = "Diteruskan ke onboarding"
        }, MakeActor(actorId));

        Assert.True(res.Success, res.Message);

        var captured = Assert.Single(_timestamptzGuard.CapturedFixedTermSeriesStartDates);
        Assert.Equal(DateTimeKind.Utc, captured.Value.Kind);
        Assert.Equal(new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc), captured.Value);

        var savedContract = await ctx.WfpContractHistories
            .AsNoTracking()
            .SingleAsync(c => c.SourceDocumentId == offerId && !c.IsDelete);

        Assert.NotNull(savedContract.FixedTermSeriesStartDate);
        Assert.Equal(joinDate, DateOnly.FromDateTime(savedContract.FixedTermSeriesStartDate!.Value));
    }

    [Fact]
    public async Task CreateDraftFromOffer_PKWTT_Tetap_Membiarkan_FixedTermSeriesStartDate_Null()
    {
        var actorId = Guid.NewGuid();
        var wfId = Guid.NewGuid();
        var contractTypePkwttId = Guid.NewGuid();
        var offerId = Guid.NewGuid();

        using (var seed = _db.CreateContext())
        {
            seed.MstWorkforceProfiles.Add(new MstWorkforceProfile
            {
                Id = wfId,
                ProfileCode = "WFP-UJI-PKWTT",
                DisplayName = "Pegawai Tetap Uji",
                UserType = UserType.Employee,
                IsActive = false
            });
            seed.MstContractTypes.Add(new MstContractType
            {
                Id = contractTypePkwttId,
                ContractTypeCode = "PKWTT",
                ContractTypeName = "Pegawai Tetap",
                RequiresEndDate = false,
                IsProbationApplicable = true,
                DefaultDurationMonths = 3,
                IsActive = true
            });
            seed.SaveChanges();
        }

        var offer = new HrdJobOffer
        {
            Id = offerId,
            OfferNumber = "OFR-PKWTT-0001",
            ContractTypeId = contractTypePkwttId,
            ProposedJoinDate = new DateOnly(2026, 12, 5),
            ContractDurationMonths = null
        };

        using var ctx = CreateGuardedContext();
        var contractSvc = BuildContractService(ctx, actorId);
        var created = await contractSvc.CreateDraftFromOfferAsync(wfId, offer, actorId);

        Assert.Null(created.FixedTermSeriesStartDate);
        Assert.NotNull(created.ProbationEndDate);
    }

    [Fact]
    public async Task CreateFollowUpDraft_Fallback_ParentStartDate_Unspecified_Menormalisasi_Ke_Utc()
    {
        var actorId = Guid.NewGuid();
        var wfId = Guid.NewGuid();
        var contractTypePkwtId = Guid.NewGuid();
        var parentId = Guid.NewGuid();

        using (var seed = _db.CreateContext())
        {
            seed.MstWorkforceProfiles.Add(new MstWorkforceProfile
            {
                Id = wfId,
                ProfileCode = "WFP-UJI-REN",
                DisplayName = "Perawat Kontrak",
                UserType = UserType.Employee,
                IsActive = true
            });
            seed.MstContractTypes.Add(new MstContractType
            {
                Id = contractTypePkwtId,
                ContractTypeCode = "PKWT",
                ContractTypeName = "PKWT",
                RequiresEndDate = true,
                IsActive = true
            });
            seed.WfpContractHistories.Add(new WfpContractHistory
            {
                Id = parentId,
                WorkforceProfileId = wfId,
                ContractTypeId = contractTypePkwtId,
                ContractNumber = "CTR-2025-0001",
                HistoryType = "Initial",
                ContractStatus = "Active",
                StartDate = new DateTime(2025, 12, 5, 0, 0, 0, DateTimeKind.Unspecified),
                EndDate = new DateTime(2026, 12, 4, 0, 0, 0, DateTimeKind.Unspecified),
                FixedTermSeriesStartDate = null,
                IsCurrent = true,
                IsActive = true
            });
            seed.SaveChanges();
        }

        using var ctx = CreateGuardedContext();
        var contractSvc = BuildContractService(ctx, actorId);
        var renewal = await contractSvc.CreateFollowUpDraftAsync(
            parentId,
            ContractDecisionType.Extend,
            new DateOnly(2026, 12, 5),
            new DateOnly(2027, 12, 4),
            actorId);

        Assert.NotNull(renewal.FixedTermSeriesStartDate);
        Assert.Equal(DateTimeKind.Utc, renewal.FixedTermSeriesStartDate!.Value.Kind);
        Assert.Equal(new DateTime(2025, 12, 5, 0, 0, 0, DateTimeKind.Utc), renewal.FixedTermSeriesStartDate.Value);
    }

    [Fact]
    public async Task InitialContractBatch_ApplyInitialBatch_Menyimpan_FixedTermSeriesStartDate_Dengan_Utc()
    {
        var submitterId = Guid.NewGuid();
        var deciderId = Guid.NewGuid();
        var siteId = Guid.NewGuid();
        var wfId = Guid.NewGuid();
        var contractTypePkwtId = Guid.NewGuid();
        var batchId = Guid.NewGuid();

        using (var seed = _db.CreateContext())
        {
            seed.MstHospitalSites.Add(new MstHospitalSite { Id = siteId, SiteCode = "MMC", SiteName = "RS MMC", IsActive = true });
            seed.MstWorkforceProfiles.Add(new MstWorkforceProfile
            {
                Id = wfId,
                ProfileCode = "WFP-BATCH-001",
                DisplayName = "Pegawai Batch",
                UserType = UserType.Employee,
                IsActive = true
            });
            seed.MstContractTypes.Add(new MstContractType
            {
                Id = contractTypePkwtId,
                ContractTypeCode = "PKWT",
                ContractTypeName = "PKWT",
                RequiresEndDate = true,
                IsActive = true
            });
            seed.HrdInitialContractBatches.Add(new HrdInitialContractBatch
            {
                Id = batchId,
                BatchNumber = "ICB-2026-0001",
                HospitalSiteId = siteId,
                BatchStatus = InitialContractBatchStatus.Submitted,
                SubmittedByUserId = submitterId,
                SubmittedAt = DateTime.UtcNow,
                TotalRows = 1,
                ValidRows = 1,
                Rows =
                {
                    new HrdInitialContractBatchRow
                    {
                        Id = Guid.NewGuid(),
                        WorkforceProfileId = wfId,
                        ContractTypeId = contractTypePkwtId,
                        ContractNumber = "CTR-INIT-0001",
                        StartDate = new DateOnly(2026, 6, 1),
                        EndDate = new DateOnly(2027, 5, 31),
                        FixedTermSeriesStartDate = new DateOnly(2025, 6, 1),
                        IsValid = true
                    }
                }
            });
            seed.SaveChanges();
        }

        using var ctx = CreateGuardedContext();
        var batchSvc = new HrdInitialContractBatchService(
            ctx,
            new HrdNumberSeriesService(ctx),
            Pengganti.Buat<IHrdEmploymentLifecycleWorkflowIntegrationService>());

        var result = await batchSvc.ApplyInitialBatchAsync(batchId, deciderId, isApproved: true, decisionNote: null);
        Assert.True(result.Success, result.Message);

        var captured = Assert.Single(_timestamptzGuard.CapturedFixedTermSeriesStartDates);
        Assert.Equal(DateTimeKind.Utc, captured.Value.Kind);
        Assert.Equal(new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc), captured.Value);

        var created = await ctx.WfpContractHistories
            .AsNoTracking()
            .SingleAsync(c => c.SourceDocumentId == batchId && !c.IsDelete);

        Assert.NotNull(created.FixedTermSeriesStartDate);
        Assert.Equal(new DateOnly(2025, 6, 1), DateOnly.FromDateTime(created.FixedTermSeriesStartDate!.Value));
    }

    [Fact]
    public async Task WfpContractHistoryWriteService_Menormalkan_Timestamp_Unspecified_Ke_Utc()
    {
        var actorId = Guid.NewGuid();
        var wfId = Guid.NewGuid();
        using (var seed = _db.CreateContext())
        {
            seed.MstWorkforceProfiles.Add(new MstWorkforceProfile
            {
                Id = wfId,
                ProfileCode = "WFP-WRITE-001",
                DisplayName = "Pegawai Guard",
                UserType = UserType.Employee,
                IsActive = true
            });
            seed.SaveChanges();
        }

        using var ctx = CreateGuardedContext();
        var writeSvc = new WfpContractHistoryWriteService(ctx, new EmployeeEmploymentRecordService(ctx));
        var draft = new WfpContractHistory
        {
            WorkforceProfileId = wfId,
            ContractNumber = "CTR-GUARD-0001",
            ContractStatus = "Draft",
            StartDate = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Unspecified),
            EndDate = new DateTime(2027, 12, 4, 0, 0, 0, DateTimeKind.Unspecified),
            FixedTermSeriesStartDate = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Unspecified)
        };

        var saved = await writeSvc.CreateInitialContractAsync(draft, actorId);
        Assert.NotNull(saved.FixedTermSeriesStartDate);
        Assert.Equal(DateTimeKind.Utc, saved.FixedTermSeriesStartDate!.Value.Kind);
        Assert.Equal(new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc), saved.FixedTermSeriesStartDate.Value);
    }
}

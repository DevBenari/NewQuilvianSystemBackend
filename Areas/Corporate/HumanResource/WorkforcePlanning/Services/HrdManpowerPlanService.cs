using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Services
{
    /// <summary>
    /// Layanan pengelolaan rencana kebutuhan tenaga tahunan dan addendum (BE-HRD-046).
    /// </summary>
    public sealed class HrdManpowerPlanService : IHrdManpowerPlanService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IHrdPositionFormationService _formationService;
        private readonly IHrdStaffingRecommendationService _recommendationService;
        private readonly IHrdWorkforcePlanningCostService _costService;
        private readonly IHrdStaffingGapSnapshotService _snapshotService;
        private readonly IHrdWorkforcePlanningWorkflowIntegrationService _workflowService;
        private readonly NumberSeriesAllocator _numberSeriesAllocator;

        public HrdManpowerPlanService(
            ApplicationDbContext dbContext,
            IHrdPositionFormationService formationService,
            IHrdStaffingRecommendationService recommendationService,
            IHrdWorkforcePlanningCostService costService,
            IHrdStaffingGapSnapshotService snapshotService,
            IHrdWorkforcePlanningWorkflowIntegrationService workflowService,
            NumberSeriesAllocator numberSeriesAllocator)
        {
            _dbContext = dbContext;
            _formationService = formationService;
            _recommendationService = recommendationService;
            _costService = costService;
            _snapshotService = snapshotService;
            _workflowService = workflowService;
            _numberSeriesAllocator = numberSeriesAllocator;
        }

        public async Task<WorkforcePlanningResult<PagedResult<ManpowerPlanListItemResponse>>> GetPagedListAsync(
            ManpowerPlanPagedQuery query,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var isCostVisible = await _costService.HasCostReadPermissionAsync(user, cancellationToken);

            var dbQuery = _dbContext.HrdManpowerPlans
                .AsNoTracking()
                .Include(p => p.HospitalSite)
                .Include(p => p.Lines)
                .Where(p => !p.IsDelete);

            if (query.HospitalSiteId.HasValue)
            {
                dbQuery = dbQuery.Where(p => p.HospitalSiteId == query.HospitalSiteId.Value);
            }

            if (query.PlanYear.HasValue)
            {
                dbQuery = dbQuery.Where(p => p.PlanYear == query.PlanYear.Value);
            }

            if (query.PlanKind.HasValue)
            {
                dbQuery = dbQuery.Where(p => p.PlanKind == query.PlanKind.Value);
            }

            if (query.Status.HasValue)
            {
                dbQuery = dbQuery.Where(p => p.PlanStatus == query.Status.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim().ToLower();
                dbQuery = dbQuery.Where(p => p.PlanNumber.ToLower().Contains(term) ||
                                             (p.Justification != null && p.Justification.ToLower().Contains(term)));
            }

            var totalCount = await dbQuery.CountAsync(cancellationToken);
            var pageNumber = Math.Max(1, query.PageNumber);
            var pageSize = Math.Clamp(query.PageSize, 1, 100);

            var items = await dbQuery
                .OrderByDescending(p => p.CreateDateTime)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ManpowerPlanListItemResponse
                {
                    Id = p.Id,
                    PlanNumber = p.PlanNumber,
                    PlanKind = p.PlanKind,
                    HospitalSiteId = p.HospitalSiteId,
                    HospitalSiteName = p.HospitalSite != null ? p.HospitalSite.SiteName : null,
                    PlanYear = p.PlanYear,
                    PeriodStartDate = p.PeriodStartDate,
                    PeriodEndDate = p.PeriodEndDate,
                    ParentPlanId = p.ParentPlanId,
                    AddendumSequence = p.AddendumSequence,
                    PlanStatus = p.PlanStatus,
                    TotalLines = p.Lines.Count(l => !l.IsDelete),
                    TotalEstimatedCost = isCostVisible ? p.TotalEstimatedCost : null,
                    FinanceAdjustedTotal = isCostVisible ? p.FinanceAdjustedTotal : null,
                    CostVisible = isCostVisible,
                    CreatedAt = p.CreateDateTime,
                    RowVersion = p.RowVersion
                })
                .ToListAsync(cancellationToken);

            return WorkforcePlanningResult<PagedResult<ManpowerPlanListItemResponse>>.Ok(
                new PagedResult<ManpowerPlanListItemResponse>
                {
                    Items = items,
                    TotalData = totalCount,
                    TotalPage = pageSize > 0 ? (int)Math.Ceiling((double)totalCount / pageSize) : 0,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                },
                "Daftar rencana kebutuhan tenaga berhasil diambil.");
        }

        public async Task<WorkforcePlanningResult<ManpowerPlanResponse>> GetByIdAsync(
            Guid id,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var isCostVisible = await _costService.HasCostReadPermissionAsync(user, cancellationToken);

            var entity = await _dbContext.HrdManpowerPlans
                .AsNoTracking()
                .Include(p => p.HospitalSite)
                .Include(p => p.Lines.Where(l => !l.IsDelete))
                    .ThenInclude(l => l.OrganizationUnit)
                .Include(p => p.Lines.Where(l => !l.IsDelete))
                    .ThenInclude(l => l.Position)
                .Include(p => p.Lines.Where(l => !l.IsDelete))
                    .ThenInclude(l => l.SalaryGrade)
                .FirstOrDefaultAsync(p => !p.IsDelete && p.Id == id, cancellationToken);

            if (entity == null)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Data tidak ditemukan.", 404);
            }

            return WorkforcePlanningResult<ManpowerPlanResponse>.Ok(
                MapToResponse(entity, isCostVisible),
                "Detail rencana kebutuhan tenaga berhasil diambil.");
        }

        public async Task<WorkforcePlanningResult<ManpowerPlanResponse>> CreateAnnualPlanAsync(
            CreateAnnualPlanRequest request,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            if (request == null)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Data permintaan tidak boleh kosong.", 400);
            }

            if (user == null)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Pengguna tidak terautentikasi.", 401);
            }

            if (request.PeriodStartDate == default || request.PeriodEndDate == default)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Periode awal dan akhir rencana wajib diisi.", 422);
            }

            if (request.PeriodEndDate < request.PeriodStartDate)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Akhir periode tidak boleh sebelum awal periode.", 422);
            }

            var refDateValidation = ValidateReferenceDate(request.ReferenceDate, request.PeriodEndDate);
            if (!refDateValidation.Success)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail(refDateValidation.Message, refDateValidation.StatusCode);
            }

            if (!string.IsNullOrEmpty(request.Justification) && request.Justification.Trim().Length > 2000)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Justifikasi maksimal 2000 karakter.", 422);
            }

            var userId = GetCurrentUserId(user);

            // Validasi: Rencana tahunan kedua untuk RS dan tahun yang sama (VR-WFP-15)
            var activeDuplicate = await _dbContext.HrdManpowerPlans
                .AnyAsync(p => !p.IsDelete &&
                               p.HospitalSiteId == request.HospitalSiteId &&
                               p.PlanYear == request.PlanYear &&
                               p.PlanKind == ManpowerPlanKind.AnnualPlan &&
                               p.PlanStatus != ManpowerPlanStatus.Rejected,
                          cancellationToken);

            if (activeDuplicate)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail(
                    $"Rencana tahunan untuk rumah sakit dan tahun {request.PlanYear} sudah ada. Buat addendum jika ingin melakukan perubahan.", 409);
            }

            var requestLines = request.Lines ?? new List<ManpowerPlanLineRequest>();
            var lineValidation = await ValidatePlanLinesAsync(requestLines, null, cancellationToken);
            if (!lineValidation.Success)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail(lineValidation.Message, lineValidation.StatusCode);
            }

            string planNumber;
            try
            {
                planNumber = await _numberSeriesAllocator.AllocateAsync(new NumberAllocationRequest(
                    SequenceKey: WorkforcePlanningValueConstants.NumberSeriesKeys.ManpowerPlan,
                    // PLAN-REPAIR-011 M3: NumberSeriesAllocator sudah menyisipkan "-" sesudah awalan; awalan berakhiran "-" menghasilkan "PLN--000001".
                    Prefix: "PLN",
                    ResetPolicy: NumberSeriesResetPolicies.Never,
                    SequenceDigits: 6,
                    ActorUserId: userId,
                    Instant: DateTimeOffset.UtcNow), cancellationToken);
            }
            catch
            {
                planNumber = $"PLN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
            }

            var now = DateTime.UtcNow;
            var plan = new HrdManpowerPlan
            {
                Id = Guid.NewGuid(),
                PlanNumber = planNumber,
                PlanKind = ManpowerPlanKind.AnnualPlan,
                HospitalSiteId = request.HospitalSiteId,
                PlanYear = request.PlanYear,
                PeriodStartDate = request.PeriodStartDate,
                PeriodEndDate = request.PeriodEndDate,
                ReferenceDate = request.ReferenceDate,
                PlanStatus = ManpowerPlanStatus.Draft,
                Justification = request.Justification,
                CurrencyCode = "IDR",
                CreateDateTime = now,
                CreateBy = userId
            };

            foreach (var lineReq in requestLines)
            {
                plan.Lines.Add(new HrdManpowerPlanLine
                {
                    Id = Guid.NewGuid(),
                    PlanId = plan.Id,
                    OrganizationUnitId = lineReq.OrganizationUnitId,
                    PositionId = lineReq.PositionId,
                    SalaryGradeId = lineReq.SalaryGradeId,
                    ProposedFormationQuantity = lineReq.ProposedFormationQuantity,
                    DeviationReason = lineReq.DeviationReason,
                    EffectiveStartDate = lineReq.EffectiveStartDate,
                    MonthsInPeriod = 12,
                    CreateDateTime = now,
                    CreateBy = userId
                });
            }

            _dbContext.HrdManpowerPlans.Add(plan);
            await _dbContext.SaveChangesAsync(cancellationToken);

            // Hitung ulang formasi, rekomendasi, dan biaya internal sebelum penyamaran response
            await InternalRecalculateAsync(plan.Id, cancellationToken);

            return await GetByIdAsync(plan.Id, user, cancellationToken);
        }

        public async Task<WorkforcePlanningResult<ManpowerPlanResponse>> CreatePlanAddendumAsync(
            CreatePlanAddendumRequest request,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            if (request == null)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Data permintaan tidak boleh kosong.", 400);
            }

            if (user == null)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Pengguna tidak terautentikasi.", 401);
            }

            var userId = GetCurrentUserId(user);

            // Validasi: Addendum hanya dari rencana Approved (VR-WFP-16)
            var parentPlan = await _dbContext.HrdManpowerPlans
                .FirstOrDefaultAsync(p => !p.IsDelete && p.Id == request.ParentPlanId, cancellationToken);

            if (parentPlan == null)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Rencana induk tidak ditemukan.", 404);
            }

            if (parentPlan.PlanStatus != ManpowerPlanStatus.Approved)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Addendum hanya dapat dibuat dari rencana yang telah disetujui (Approved).", 422);
            }

            var refDateValidation = ValidateReferenceDate(request.ReferenceDate, parentPlan.PeriodEndDate);
            if (!refDateValidation.Success)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail(refDateValidation.Message, refDateValidation.StatusCode);
            }

            if (!string.IsNullOrEmpty(request.Justification) && request.Justification.Trim().Length > 2000)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Justifikasi maksimal 2000 karakter.", 422);
            }

            if (request.Lines == null || request.Lines.Count == 0)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Addendum wajib memuat sekurangnya satu baris perubahan.", 422);
            }

            var addendumValidation = await ValidatePlanLinesAsync(request.Lines, null, cancellationToken);
            if (!addendumValidation.Success)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail(addendumValidation.Message, addendumValidation.StatusCode);
            }

            var nextSeq = await _dbContext.HrdManpowerPlans
                .Where(p => !p.IsDelete && p.ParentPlanId == parentPlan.Id)
                .MaxAsync(p => (int?)p.AddendumSequence, cancellationToken) ?? 0;
            nextSeq += 1;

            string planNumber;
            try
            {
                planNumber = await _numberSeriesAllocator.AllocateAsync(new NumberAllocationRequest(
                    SequenceKey: WorkforcePlanningValueConstants.NumberSeriesKeys.ManpowerPlan,
                    Prefix: "ADD",
                    ResetPolicy: NumberSeriesResetPolicies.Never,
                    SequenceDigits: 6,
                    ActorUserId: userId,
                    Instant: DateTimeOffset.UtcNow), cancellationToken);
            }
            catch
            {
                planNumber = $"ADD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..4].ToUpperInvariant()}";
            }

            var now = DateTime.UtcNow;
            var addendum = new HrdManpowerPlan
            {
                Id = Guid.NewGuid(),
                PlanNumber = planNumber,
                PlanKind = ManpowerPlanKind.Addendum,
                HospitalSiteId = parentPlan.HospitalSiteId,
                PlanYear = parentPlan.PlanYear,
                PeriodStartDate = parentPlan.PeriodStartDate,
                PeriodEndDate = parentPlan.PeriodEndDate,
                ParentPlanId = parentPlan.Id,
                AddendumSequence = nextSeq,
                ReferenceDate = request.ReferenceDate,
                PlanStatus = ManpowerPlanStatus.Draft,
                Justification = request.Justification,
                CurrencyCode = "IDR",
                CreateDateTime = now,
                CreateBy = userId
            };

            foreach (var lineReq in request.Lines)
            {
                addendum.Lines.Add(new HrdManpowerPlanLine
                {
                    Id = Guid.NewGuid(),
                    PlanId = addendum.Id,
                    OrganizationUnitId = lineReq.OrganizationUnitId,
                    PositionId = lineReq.PositionId,
                    SalaryGradeId = lineReq.SalaryGradeId,
                    ProposedFormationQuantity = lineReq.ProposedFormationQuantity,
                    DeviationReason = lineReq.DeviationReason,
                    EffectiveStartDate = lineReq.EffectiveStartDate,
                    MonthsInPeriod = 12,
                    CreateDateTime = now,
                    CreateBy = userId
                });
            }

            _dbContext.HrdManpowerPlans.Add(addendum);
            await _dbContext.SaveChangesAsync(cancellationToken);

            await InternalRecalculateAsync(addendum.Id, cancellationToken);

            return await GetByIdAsync(addendum.Id, user, cancellationToken);
        }

        public async Task<WorkforcePlanningResult<ManpowerPlanResponse>> UpdateDraftAsync(
            Guid id,
            UpdateManpowerPlanRequest request,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            if (request == null)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Data permintaan tidak boleh kosong.", 400);
            }

            if (user == null)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Pengguna tidak terautentikasi.", 401);
            }

            var userId = GetCurrentUserId(user);

            var entity = await _dbContext.HrdManpowerPlans
                .Include(p => p.Lines)
                .FirstOrDefaultAsync(p => !p.IsDelete && p.Id == id, cancellationToken);

            if (entity == null)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Data tidak ditemukan.", 404);
            }

            // Validasi: Mengubah rencana Approved (VR-WFP-17)
            if (entity.PlanStatus == ManpowerPlanStatus.Approved)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail(
                    "Rencana yang sudah disetujui (Approved) terkunci dan tidak dapat diubah. Buat addendum untuk melakukan perubahan.", 409);
            }

            if (entity.PlanStatus != ManpowerPlanStatus.Draft &&
                entity.PlanStatus != ManpowerPlanStatus.Returned)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Hanya draf atau rencana yang dikembalikan yang dapat diubah.", 400);
            }

            if (request.ReferenceDate.HasValue)
            {
                var refDateValidation = ValidateReferenceDate(request.ReferenceDate.Value, entity.PeriodEndDate);
                if (!refDateValidation.Success)
                {
                    return WorkforcePlanningResult<ManpowerPlanResponse>.Fail(refDateValidation.Message, refDateValidation.StatusCode);
                }
            }

            if (!string.IsNullOrEmpty(request.Justification) && request.Justification.Trim().Length > 2000)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Justifikasi maksimal 2000 karakter.", 422);
            }

            var now = DateTime.UtcNow;
            var requestLines = request.Lines ?? new List<ManpowerPlanLineRequest>();
            var existingGradeIds = entity.Lines
                .Where(l => !l.IsDelete && l.SalaryGradeId != Guid.Empty)
                .Select(l => l.SalaryGradeId)
                .ToHashSet();
            var lineValidation = await ValidatePlanLinesAsync(requestLines, existingGradeIds, cancellationToken);
            if (!lineValidation.Success)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail(lineValidation.Message, lineValidation.StatusCode);
            }

            var ownTransaction = _dbContext.Database.IsRelational() && _dbContext.Database.CurrentTransaction == null;
            await using var transaction = ownTransaction
                ? await _dbContext.Database.BeginTransactionAsync(cancellationToken)
                : null;

            try
            {
                if (request.ReferenceDate.HasValue)
                {
                    entity.ReferenceDate = request.ReferenceDate.Value;
                }

                entity.Justification = string.IsNullOrWhiteSpace(request.Justification) ? null : request.Justification.Trim();
                entity.UpdateDateTime = now;
                entity.UpdateBy = userId;
                entity.RowVersion = Guid.NewGuid();

                // PLAN-REPAIR-015 M1: baris draf lama dihapus permanen dan disimpan lebih dulu. Index unik
                // (PlanId, OrganizationUnitId, PositionId) tidak menyaring IsDelete, jadi baris yang hanya ditandai
                // hapus akan berbenturan dengan baris baru untuk unit + jabatan yang sama.
                if (entity.Lines.Count > 0)
                {
                    _dbContext.HrdManpowerPlanLines.RemoveRange(entity.Lines);
                    entity.Lines.Clear();
                }

                await _dbContext.SaveChangesAsync(cancellationToken);

                // Baris baru didaftarkan lewat DbSet.AddRange (EntityState.Added -> INSERT). Bila hanya ditambahkan ke
                // koleksi induk yang dilacak dengan Id terisi, EF menganggapnya baris lama (UPDATE 0 baris -> 409).
                var newLines = requestLines.Select(lineReq => new HrdManpowerPlanLine
                {
                    Id = Guid.NewGuid(),
                    PlanId = entity.Id,
                    OrganizationUnitId = lineReq.OrganizationUnitId,
                    PositionId = lineReq.PositionId,
                    SalaryGradeId = lineReq.SalaryGradeId,
                    ProposedFormationQuantity = lineReq.ProposedFormationQuantity,
                    DeviationReason = lineReq.DeviationReason,
                    EffectiveStartDate = lineReq.EffectiveStartDate,
                    MonthsInPeriod = 12,
                    CreateDateTime = now,
                    CreateBy = userId
                }).ToList();

                if (newLines.Count > 0)
                {
                    _dbContext.HrdManpowerPlanLines.AddRange(newLines);
                    await _dbContext.SaveChangesAsync(cancellationToken);
                }

                if (transaction != null)
                {
                    await transaction.CommitAsync(cancellationToken);
                }
            }
            catch
            {
                if (transaction != null)
                {
                    await transaction.RollbackAsync(CancellationToken.None);
                }

                _dbContext.ChangeTracker.Clear();
                throw;
            }

            _dbContext.ChangeTracker.Clear();
            await InternalRecalculateAsync(entity.Id, cancellationToken);

            return await GetByIdAsync(entity.Id, user, cancellationToken);
        }

        public async Task<WorkforcePlanningResult<ManpowerPlanResponse>> RecalculateAsync(
            Guid id,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            if (user == null)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Pengguna tidak terautentikasi.", 401);
            }

            var entity = await _dbContext.HrdManpowerPlans
                .FirstOrDefaultAsync(p => !p.IsDelete && p.Id == id, cancellationToken);

            if (entity == null)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Data tidak ditemukan.", 404);
            }

            if (entity.PlanStatus != ManpowerPlanStatus.Draft &&
                entity.PlanStatus != ManpowerPlanStatus.Returned)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Hanya draf rencana yang dapat dihitung ulang.", 400);
            }

            entity.UpdateBy = GetCurrentUserId(user);
            await InternalRecalculateAsync(id, cancellationToken);
            return await GetByIdAsync(id, user, cancellationToken);
        }

        public async Task<WorkforcePlanningResult<ManpowerPlanResponse>> SubmitAsync(
            Guid id,
            SubmitManpowerPlanRequest request,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId(user);

            HrdManpowerPlan? entity;
            ManpowerPlanStatus previousStatus;
            Guid? previousSubmittedByUserId;
            DateTime? previousSubmittedAt;
            Guid? previousWorkflowInstanceId;
            Guid snapshotId;
            string planNumber;
            Guid planRowVersion;

            var ownTransaction = _dbContext.Database.IsRelational() && _dbContext.Database.CurrentTransaction == null;
            await using (var transaction = ownTransaction
                ? await _dbContext.Database.BeginTransactionAsync(cancellationToken)
                : null)
            {
                try
                {
                    entity = await _dbContext.HrdManpowerPlans
                        .Include(p => p.Lines.Where(l => !l.IsDelete))
                        .FirstOrDefaultAsync(p => !p.IsDelete && p.Id == id, cancellationToken);

                    if (entity == null)
                    {
                        return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Data tidak ditemukan.", 404);
                    }

                    if (entity.PlanStatus != ManpowerPlanStatus.Draft &&
                        entity.PlanStatus != ManpowerPlanStatus.Returned)
                    {
                        return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Hanya draf atau rencana yang dikembalikan yang dapat diajukan.", 400);
                    }

                    // Validasi baris rencana (VR-WFP-18, VR-WFP-19)
                    foreach (var line in entity.Lines)
                    {
                        if (line.SalaryGradeId == Guid.Empty)
                        {
                            return WorkforcePlanningResult<ManpowerPlanResponse>.Fail(
                                $"Baris unit {line.OrganizationUnitId} jabatan {line.PositionId} wajib memilih kelas gaji (SalaryGradeId).", 422);
                        }

                        if (line.RecommendedQuantity.HasValue &&
                            line.ProposedFormationQuantity != line.RecommendedQuantity.Value &&
                            string.IsNullOrWhiteSpace(line.DeviationReason))
                        {
                            return WorkforcePlanningResult<ManpowerPlanResponse>.Fail(
                                $"Usulan formasi ({line.ProposedFormationQuantity}) berbeda dari rekomendasi ({line.RecommendedQuantity.Value}) pada suatu baris tanpa mencantumkan alasan penyimpangan.", 422);
                        }
                    }

                    previousStatus = entity.PlanStatus;
                    previousSubmittedByUserId = entity.SubmittedByUserId;
                    previousSubmittedAt = entity.SubmittedAt;
                    previousWorkflowInstanceId = entity.WorkflowInstanceId;
                    planNumber = entity.PlanNumber;

                    // Rekam potret gap pengajuan (BE-HRD-039)
                    snapshotId = await _snapshotService.CaptureSubmissionSnapshotAsync(
                        entity.HospitalSiteId,
                        null,
                        PositionFormationSourceType.ManpowerPlan,
                        entity.Id,
                        entity.ReferenceDate,
                        userId,
                        cancellationToken);

                    entity.PlanStatus = ManpowerPlanStatus.Submitted;
                    entity.SubmittedByUserId = userId;
                    entity.SubmittedAt = DateTime.UtcNow;
                    entity.UpdateDateTime = DateTime.UtcNow;
                    entity.UpdateBy = userId;
                    entity.RowVersion = Guid.NewGuid();
                    planRowVersion = entity.RowVersion;

                    await _dbContext.SaveChangesAsync(cancellationToken);

                    if (transaction != null)
                    {
                        await transaction.CommitAsync(cancellationToken);
                    }
                }
                catch (Exception)
                {
                    if (transaction != null)
                    {
                        await transaction.RollbackAsync(CancellationToken.None);
                    }

                    _dbContext.ChangeTracker.Clear();
                    throw;
                }
            }

            // WorkflowService membuka transaksinya sendiri (IsolationLevel.Serializable);
            // panggil di luar transaksi lokal lalu kompensasi gagal-tertutup bila ditolak atau error.
            var submitComment = string.IsNullOrWhiteSpace(request?.Note)
                ? "Pengajuan Rencana Formasi Kebutuhan Tenaga"
                : request.Note.Trim();

            WorkflowServiceResult<WorkflowInstanceDetailResponse> workflowResult;
            try
            {
                if (previousStatus == ManpowerPlanStatus.Returned && previousWorkflowInstanceId.HasValue)
                {
                    var existingInstance = await _dbContext.TrxWorkflowInstances
                        .AsNoTracking()
                        .Where(w => w.Id == previousWorkflowInstanceId.Value && !w.IsDelete)
                        .Select(w => new { w.Id, w.WorkflowStatus })
                        .FirstOrDefaultAsync(cancellationToken);

                    if (existingInstance != null &&
                        (string.Equals(existingInstance.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.RevisionRequested, StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(existingInstance.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.Returned, StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(existingInstance.WorkflowStatus, WorkflowValueConstants.WorkflowStatus.Draft, StringComparison.OrdinalIgnoreCase)))
                    {
                        workflowResult = await _workflowService.ResubmitWorkflowAsync(
                            existingInstance.Id,
                            submitComment,
                            cancellationToken);
                    }
                    else
                    {
                        workflowResult = await _workflowService.StartWorkflowAsync(new StartWorkforcePlanningWorkflowRequest
                        {
                            WorkflowDefinitionCode = WorkforcePlanningValueConstants.WorkflowDefinitionCodes.ManpowerPlanAndInitialFormation,
                            ReferenceType = WorkforcePlanningValueConstants.WorkflowReferenceTypes.WorkforceManpowerPlan,
                            ReferenceId = id,
                            DocumentNumber = planNumber,
                            IdempotencyKey = $"hrd-manpower-plan:{id:N}:{planRowVersion:N}",
                            SubmitComment = submitComment,
                            AutoSubmit = true
                        }, cancellationToken);
                    }
                }
                else
                {
                    workflowResult = await _workflowService.StartWorkflowAsync(new StartWorkforcePlanningWorkflowRequest
                    {
                        WorkflowDefinitionCode = WorkforcePlanningValueConstants.WorkflowDefinitionCodes.ManpowerPlanAndInitialFormation,
                        ReferenceType = WorkforcePlanningValueConstants.WorkflowReferenceTypes.WorkforceManpowerPlan,
                        ReferenceId = id,
                        DocumentNumber = planNumber,
                        IdempotencyKey = $"hrd-manpower-plan:{id:N}:{planRowVersion:N}",
                        SubmitComment = submitComment,
                        AutoSubmit = true
                    }, cancellationToken);
                }
            }
            catch (Exception)
            {
                await CompensateFailedSubmissionAsync(
                    id,
                    snapshotId,
                    previousStatus,
                    previousSubmittedByUserId,
                    previousSubmittedAt,
                    userId,
                    CancellationToken.None);
                throw;
            }

            if (!workflowResult.Success || workflowResult.Data == null)
            {
                await CompensateFailedSubmissionAsync(
                    id,
                    snapshotId,
                    previousStatus,
                    previousSubmittedByUserId,
                    previousSubmittedAt,
                    userId,
                    cancellationToken);

                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail(
                    $"Gagal mendaftarkan alur persetujuan rencana: {workflowResult.Message}",
                    workflowResult.StatusCode);
            }

            var submittedEntity = await _dbContext.HrdManpowerPlans
                .FirstOrDefaultAsync(p => !p.IsDelete && p.Id == id, cancellationToken);

            if (submittedEntity != null)
            {
                submittedEntity.WorkflowInstanceId = workflowResult.Data.Id;
                submittedEntity.WorkflowDefinitionId = workflowResult.Data.WorkflowDefinitionId;
                submittedEntity.UpdateDateTime = DateTime.UtcNow;
                submittedEntity.UpdateBy = userId;
                await _dbContext.SaveChangesAsync(cancellationToken);
            }

            return await GetByIdAsync(id, user, cancellationToken);
        }

        private async Task CompensateFailedSubmissionAsync(
            Guid planId,
            Guid snapshotId,
            ManpowerPlanStatus previousStatus,
            Guid? previousSubmittedByUserId,
            DateTime? previousSubmittedAt,
            Guid userId,
            CancellationToken cancellationToken)
        {
            _dbContext.ChangeTracker.Clear();

            var plan = await _dbContext.HrdManpowerPlans
                .FirstOrDefaultAsync(p => !p.IsDelete && p.Id == planId, cancellationToken);

            if (plan != null)
            {
                plan.PlanStatus = previousStatus;
                plan.SubmittedByUserId = previousSubmittedByUserId;
                plan.SubmittedAt = previousSubmittedAt;
                plan.UpdateDateTime = DateTime.UtcNow;
                plan.UpdateBy = userId;
                plan.RowVersion = Guid.NewGuid();
            }

            var snapshot = await _dbContext.HrdStaffingGapSnapshots
                .FirstOrDefaultAsync(s => s.Id == snapshotId && !s.IsDelete, cancellationToken);

            if (snapshot != null)
            {
                snapshot.IsDelete = true;
                snapshot.DeleteDateTime = DateTime.UtcNow;
                snapshot.DeleteBy = userId;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<WorkforcePlanningResult<ManpowerPlanResponse>> FinanceAdjustmentAsync(
            Guid id,
            FinancePlanAdjustmentRequest request,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var userId = GetCurrentUserId(user);

            if (!await _costService.HasCostReadPermissionAsync(user, cancellationToken))
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail(
                    "Hanya peninjau Keuangan (Finance) yang berwenang mengoreksi total biaya rencana.", 403);
            }

            var entity = await _dbContext.HrdManpowerPlans
                .FirstOrDefaultAsync(p => !p.IsDelete && p.Id == id, cancellationToken);

            if (entity == null)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Data tidak ditemukan.", 404);
            }

            if (entity.PlanStatus != ManpowerPlanStatus.Submitted)
            {
                return WorkforcePlanningResult<ManpowerPlanResponse>.Fail("Koreksi total biaya hanya dapat dilakukan saat rencana dalam tahap persetujuan.", 400);
            }

            entity.FinanceAdjustedTotal = request.AdjustedTotal;
            entity.FinanceAdjustmentReason = request.Reason;
            entity.FinanceAdjustedByUserId = userId;
            entity.FinanceAdjustedAt = DateTime.UtcNow;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = userId;
            entity.RowVersion = Guid.NewGuid();

            await _dbContext.SaveChangesAsync(cancellationToken);

            return await GetByIdAsync(entity.Id, user, cancellationToken);
        }

        public async Task<WorkforcePlanningResult<List<StaffingGapSnapshotListItemResponse>>> GetGapSnapshotsAsync(
            Guid id,
            ClaimsPrincipal user,
            CancellationToken cancellationToken = default)
        {
            var snapshots = await _dbContext.HrdStaffingGapSnapshots
                .AsNoTracking()
                .Include(s => s.HospitalSite)
                .Include(s => s.Lines)
                .Where(s => !s.IsDelete &&
                            s.SourceDocumentType == PositionFormationSourceType.ManpowerPlan &&
                            s.SourceDocumentId == id)
                .OrderByDescending(s => s.TakenAt)
                .Select(s => new StaffingGapSnapshotListItemResponse
                {
                    Id = s.Id,
                    SnapshotType = s.SnapshotType,
                    HospitalSiteId = s.HospitalSiteId,
                    HospitalSiteName = s.HospitalSite != null ? s.HospitalSite.SiteName : null,
                    ReferenceDate = s.ReferenceDate,
                    SourceDocumentType = s.SourceDocumentType,
                    SourceDocumentId = s.SourceDocumentId,
                    PeriodMonth = s.PeriodMonth,
                    TakenAt = s.TakenAt,
                    ReconstructedAt = s.ReconstructedAt,
                    TotalLines = s.Lines.Count(l => !l.IsDelete)
                })
                .ToListAsync(cancellationToken);

            return WorkforcePlanningResult<List<StaffingGapSnapshotListItemResponse>>.Ok(
                snapshots,
                "Potret gap rencana berhasil diambil.");
        }

        public async Task<WorkforcePlanningResult<PagedResult<ManpowerPlanSalaryGradeOptionResponse>>> GetSalaryGradeOptionsAsync(
            bool onlyActive = true,
            string? search = null,
            int pageNumber = 1,
            int pageSize = 25,
            CancellationToken cancellationToken = default)
        {
            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var dbQuery = _dbContext.MstSalaryGrades
                .AsNoTracking()
                .Where(g => !g.IsDelete);

            if (onlyActive)
            {
                dbQuery = dbQuery.Where(g => g.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                dbQuery = dbQuery.Where(g =>
                    g.SalaryGradeCode.ToLower().Contains(term) ||
                    g.SalaryGradeName.ToLower().Contains(term));
            }

            var totalCount = await dbQuery.CountAsync(cancellationToken);

            var items = await dbQuery
                .OrderBy(g => g.GradeLevel)
                .ThenBy(g => g.SalaryGradeName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(g => new ManpowerPlanSalaryGradeOptionResponse
                {
                    Id = g.Id,
                    SalaryGradeCode = g.SalaryGradeCode,
                    SalaryGradeName = g.SalaryGradeName,
                    GradeLevel = g.GradeLevel
                })
                .ToListAsync(cancellationToken);

            return WorkforcePlanningResult<PagedResult<ManpowerPlanSalaryGradeOptionResponse>>.Ok(
                new PagedResult<ManpowerPlanSalaryGradeOptionResponse>
                {
                    Items = items,
                    TotalData = totalCount,
                    TotalPage = pageSize > 0 ? (int)Math.Ceiling((double)totalCount / pageSize) : 0,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                },
                "Pilihan referensi grade gaji rencana berhasil diambil.");
        }

        public ManpowerPlanFilterMetadataResponse GetFilterMetadata()
        {
            return new ManpowerPlanFilterMetadataResponse
            {
                Statuses = Enum.GetNames<ManpowerPlanStatus>().ToList(),
                PlanKinds = Enum.GetNames<ManpowerPlanKind>().ToList()
            };
        }

        private async Task<(bool Success, int StatusCode, string Message)> ValidatePlanLinesAsync(
            IReadOnlyCollection<ManpowerPlanLineRequest> lines,
            IReadOnlySet<Guid>? existingGradeIds,
            CancellationToken cancellationToken)
        {
            if (lines.Count == 0)
            {
                return (true, 200, string.Empty);
            }

            var seenKeys = new HashSet<(Guid OrganizationUnitId, Guid PositionId)>();
            foreach (var line in lines)
            {
                if (line.OrganizationUnitId == Guid.Empty || line.PositionId == Guid.Empty)
                {
                    return (false, 422, "Unit dan jabatan wajib dipilih pada setiap baris rencana.");
                }

                if (line.SalaryGradeId == Guid.Empty)
                {
                    return (false, 422, "Grade gaji wajib dipilih untuk setiap baris rencana.");
                }

                if (line.ProposedFormationQuantity < 0m)
                {
                    return (false, 422, "Usulan formasi tidak boleh bernilai negatif.");
                }

                if (!seenKeys.Add((line.OrganizationUnitId, line.PositionId)))
                {
                    return (false, 409, "Unit dan jabatan yang sama tidak boleh muncul lebih dari satu kali dalam satu rencana.");
                }
            }

            var requestedGradeIds = lines.Select(l => l.SalaryGradeId).Distinct().ToList();
            var grades = await _dbContext.MstSalaryGrades
                .AsNoTracking()
                .Where(g => requestedGradeIds.Contains(g.Id) && !g.IsDelete)
                .Select(g => new { g.Id, g.IsActive })
                .ToListAsync(cancellationToken);

            var activeOrExisting = grades
                .Where(g => g.IsActive || (existingGradeIds != null && existingGradeIds.Contains(g.Id)))
                .Select(g => g.Id)
                .ToHashSet();

            if (requestedGradeIds.Any(id => !activeOrExisting.Contains(id)))
            {
                return (false, 422, "Grade gaji yang dipilih tidak ditemukan atau tidak aktif.");
            }

            return (true, 200, string.Empty);
        }

        private async Task InternalRecalculateAsync(
            Guid planId,
            CancellationToken cancellationToken)
        {
            var plan = await _dbContext.HrdManpowerPlans
                .Include(p => p.Lines.Where(l => !l.IsDelete))
                .FirstOrDefaultAsync(p => !p.IsDelete && p.Id == planId, cancellationToken);

            if (plan == null) return;

            var formationAsOfDate = plan.ReferenceDate != default
                ? plan.ReferenceDate
                : (plan.PeriodStartDate != default ? plan.PeriodStartDate : DateOnly.FromDateTime(DateTime.UtcNow));

            decimal totalEstimated = 0m;
            var hasCalculatedLine = false;

            foreach (var line in plan.Lines)
            {
                // 1. Ambil formasi yang berlaku pada tanggal acuan rencana
                var formation = await _formationService.GetEffectiveFormationForPositionAsync(
                    line.OrganizationUnitId,
                    line.PositionId,
                    formationAsOfDate,
                    cancellationToken);

                line.CurrentFormationQuantity = formation?.FormationQuantity ?? 0m;
                line.ChangeQuantity = line.ProposedFormationQuantity - line.CurrentFormationQuantity;

                // 2. Ambil rekomendasi standar kebutuhan tenaga yang telah disahkan (Active atau Scheduled)
                // untuk periode perencanaan terkait, tanpa mengubah status standar sebelum waktu berlakunya.
                var standardEffectiveDate = line.EffectiveStartDate != default &&
                                            (plan.PeriodStartDate == default || line.EffectiveStartDate >= plan.PeriodStartDate)
                    ? line.EffectiveStartDate
                    : (plan.PeriodStartDate != default ? plan.PeriodStartDate : formationAsOfDate);

                if (plan.ReferenceDate != default &&
                    plan.ReferenceDate > standardEffectiveDate &&
                    (plan.PeriodEndDate == default || plan.ReferenceDate <= plan.PeriodEndDate))
                {
                    standardEffectiveDate = plan.ReferenceDate;
                }

                var standard = await _dbContext.HrdStaffingStandards
                    .AsNoTracking()
                    .Include(s => s.Lines.Where(l => !l.IsDelete))
                    .Where(s => !s.IsDelete &&
                                s.OrganizationUnitId == line.OrganizationUnitId &&
                                (s.StandardStatus == StaffingStandardStatus.Active ||
                                 s.StandardStatus == StaffingStandardStatus.Scheduled) &&
                                s.EffectiveStartDate <= standardEffectiveDate &&
                                (!s.EffectiveEndDate.HasValue || s.EffectiveEndDate.Value >= standardEffectiveDate))
                    .OrderByDescending(s => s.EffectiveStartDate)
                    .ThenByDescending(s => s.VersionNumber)
                    .FirstOrDefaultAsync(cancellationToken);

                if (standard != null)
                {
                    var rec = await _recommendationService.CalculateRecommendationAsync(
                        standard,
                        standardEffectiveDate,
                        cancellationToken);
                    var lineRec = rec.Lines.FirstOrDefault(r => r.PositionId == line.PositionId);
                    if (lineRec != null)
                    {
                        line.RecommendedQuantity = lineRec.RecommendedQuantity;
                        line.RecommendationBreakdown = TruncateBreakdown(lineRec.Breakdown ?? lineRec.MissingInput);
                    }
                    else
                    {
                        line.RecommendedQuantity = null;
                        line.RecommendationBreakdown = TruncateBreakdown(
                            $"Jabatan belum tercantum pada standar {standard.StandardNumber}.");
                    }
                }
                else
                {
                    // Bersihkan nilai rekomendasi lama apabila tidak ada standar sah yang memenuhi syarat
                    line.RecommendedQuantity = null;
                    line.RecommendationBreakdown =
                        "Belum ada standar kebutuhan tenaga yang disahkan dan berlaku untuk unit pada periode rencana.";
                }

                // 3. Hitung estimasi biaya internal tanpa penyamaran agar tetap tersimpan di DB
                var cost = await _costService.CalculateInternalEstimatedCostAsync(
                    line.SalaryGradeId,
                    line.ProposedFormationQuantity,
                    line.MonthsInPeriod > 0 ? line.MonthsInPeriod : 12,
                    formationAsOfDate,
                    cancellationToken);

                line.MonthlyRateSnapshot = cost.MidpointSalary;
                line.EstimatedCost = cost.EstimatedCost;
                line.IncrementalCost = line.ChangeQuantity > 0 && cost.MidpointSalary.HasValue
                    ? line.ChangeQuantity * cost.MidpointSalary.Value * (line.MonthsInPeriod > 0 ? line.MonthsInPeriod : 12)
                    : 0m;
                line.CostStatus = cost.RateStatus == CostRateStatus.Available
                    ? CostCalculationStatus.Calculated
                    : CostCalculationStatus.RateUnavailable;

                if (line.EstimatedCost.HasValue)
                {
                    totalEstimated += line.EstimatedCost.Value;
                    hasCalculatedLine = true;
                }
            }

            plan.TotalEstimatedCost = plan.Lines.Count == 0
                ? 0m
                : (hasCalculatedLine ? totalEstimated : null);
            plan.UpdateDateTime = DateTime.UtcNow;
            plan.RowVersion = Guid.NewGuid();
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        private ManpowerPlanResponse MapToResponse(HrdManpowerPlan entity, bool isCostVisible)
        {
            return new ManpowerPlanResponse
            {
                Id = entity.Id,
                PlanNumber = entity.PlanNumber,
                PlanKind = entity.PlanKind,
                HospitalSiteId = entity.HospitalSiteId,
                HospitalSiteName = entity.HospitalSite?.SiteName,
                PlanYear = entity.PlanYear,
                PeriodStartDate = entity.PeriodStartDate,
                PeriodEndDate = entity.PeriodEndDate,
                ParentPlanId = entity.ParentPlanId,
                AddendumSequence = entity.AddendumSequence,
                ReferenceDate = entity.ReferenceDate,
                PlanStatus = entity.PlanStatus,
                Justification = entity.Justification,
                CurrencyCode = entity.CurrencyCode,
                TotalEstimatedCost = isCostVisible ? entity.TotalEstimatedCost : null,
                FinanceAdjustedTotal = isCostVisible ? entity.FinanceAdjustedTotal : null,
                FinanceAdjustmentReason = isCostVisible ? entity.FinanceAdjustmentReason : null,
                FinanceAdjustedAt = entity.FinanceAdjustedAt,
                CostVisible = isCostVisible,
                WorkflowInstanceId = entity.WorkflowInstanceId,
                SubmittedAt = entity.SubmittedAt,
                ApprovedAt = entity.ApprovedAt,
                RowVersion = entity.RowVersion,
                Lines = entity.Lines
                    .Where(l => !l.IsDelete)
                    .Select(l => new ManpowerPlanLineResponse
                    {
                        Id = l.Id,
                        OrganizationUnitId = l.OrganizationUnitId,
                        OrganizationUnitCode = l.OrganizationUnit?.UnitCode,
                        OrganizationUnitName = l.OrganizationUnit?.UnitName,
                        PositionId = l.PositionId,
                        PositionCode = l.Position?.PositionCode,
                        PositionName = l.Position?.PositionName,
                        SalaryGradeId = l.SalaryGradeId,
                        SalaryGradeName = l.SalaryGrade?.SalaryGradeName,
                        CurrentFormationQuantity = l.CurrentFormationQuantity,
                        RecommendedQuantity = l.RecommendedQuantity,
                        RecommendationBreakdown = l.RecommendationBreakdown,
                        ProposedFormationQuantity = l.ProposedFormationQuantity,
                        ChangeQuantity = l.ChangeQuantity,
                        DeviationReason = l.DeviationReason,
                        EffectiveStartDate = l.EffectiveStartDate,
                        MonthlyRateSnapshot = isCostVisible ? l.MonthlyRateSnapshot : null,
                        MonthsInPeriod = l.MonthsInPeriod,
                        EstimatedCost = isCostVisible ? l.EstimatedCost : null,
                        IncrementalCost = isCostVisible ? l.IncrementalCost : null,
                        CostStatus = l.CostStatus,
                        CostVisible = isCostVisible
                    })
                    .ToList()
            };
        }

        private static (bool Success, int StatusCode, string Message) ValidateReferenceDate(
            DateOnly referenceDate,
            DateOnly periodEndDate)
        {
            if (referenceDate == default || referenceDate.Year < 1900 || referenceDate.Year > 2200)
            {
                return (false, 422, "Tanggal acuan wajib diisi dengan tanggal yang valid.");
            }

            if (periodEndDate != default && referenceDate > periodEndDate)
            {
                return (false, 422, "Tanggal acuan tidak boleh melewati akhir periode rencana.");
            }

            return (true, 200, string.Empty);
        }

        private static string? TruncateBreakdown(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            var trimmed = text.Trim();
            return trimmed.Length <= 1000 ? trimmed : trimmed[..1000];
        }

        private static Guid GetCurrentUserId(ClaimsPrincipal user)
        {
            var value = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("user_id");
            return Guid.TryParse(value, out var userId) ? userId : Guid.Empty;
        }
    }
}

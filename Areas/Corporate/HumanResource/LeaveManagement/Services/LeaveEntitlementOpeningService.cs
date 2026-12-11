using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.LeaveAndOvertime.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Repositories;
using System.Text.Json;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Services
{
    /// <summary>
    /// Membuka periode hak cuti tahunan (PLAN-REPAIR-024 putaran 3). Sebelumnya tidak ada kode yang membuat
    /// <see cref="TrxLeaveEntitlementPeriod"/>, <see cref="TrxLeaveEntitlement"/>, maupun saldo awal
    /// <see cref="WfpLeaveBalance"/>; akrual, carry-forward, dan penyesuaian hanya mengubah saldo yang sudah ada,
    /// sehingga tidak satu pun pegawai pernah punya saldo cuti. Service ini memberi hak sekali di awal periode
    /// (<c>AnnualGrant</c>, tahun kalender) per pegawai aktif yang memenuhi kebijakan, lengkap dengan transaksi
    /// buku besar <c>Entitlement</c>. Pegawai yang sudah punya saldo pada periode itu dilewati (idempoten; indeks
    /// unik saldo per pegawai + jenis cuti + periode menjadi pengaman terakhir).
    /// </summary>
    public class LeaveEntitlementOpeningService
    {
        private const int MaximumSkippedItems = 100;
        private const string SourceTypeAnnualGrant = "AnnualGrant";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private readonly ApplicationDbContext _dbContext;
        private readonly ILogger<LeaveEntitlementOpeningService> _logger;

        public LeaveEntitlementOpeningService(
            ApplicationDbContext dbContext,
            ILogger<LeaveEntitlementOpeningService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        public async Task<LeaveAccrualServiceResult<OpenLeaveEntitlementPeriodResponse>> OpenAsync(
            OpenLeaveEntitlementPeriodRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            if (request == null)
            {
                return Fail(StatusCodes.Status400BadRequest, "Payload buka periode hak cuti wajib diisi.");
            }

            if (request.PeriodYear < 2000 || request.PeriodYear > 2100)
            {
                return Fail(StatusCodes.Status400BadRequest, "Tahun periode hak cuti tidak valid.");
            }

            if (!request.IsDryRun && actorUserId == Guid.Empty)
            {
                return Fail(StatusCodes.Status401Unauthorized, "Identitas user login tidak valid.");
            }

            var year = request.PeriodYear;
            var periodStart = new DateOnly(year, 1, 1);
            var periodEnd = new DateOnly(year, 12, 31);
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var asOfDate = request.AsOfDate ?? (today >= periodStart && today <= periodEnd ? today : periodStart);
            if (asOfDate < periodStart || asOfDate > periodEnd)
            {
                return Fail(StatusCodes.Status400BadRequest, "Tanggal penilaian harus berada di dalam tahun periode hak cuti.");
            }

            var asOfStart = asOfDate.ToDateTime(TimeOnly.MinValue);
            var asOfEnd = asOfDate.ToDateTime(TimeOnly.MaxValue);

            var entitlementPolicies = await _dbContext.Set<MstLeaveEntitlementPolicy>()
                .AsNoTracking()
                .Include(x => x.LeavePolicy)
                .Where(x =>
                    x.IsActive &&
                    !x.IsDelete &&
                    x.EntitlementMethod == LeaveValueConstants.EntitlementMethod.AnnualGrant &&
                    x.PeriodBasis == LeaveValueConstants.PeriodBasis.CalendarYear &&
                    (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= asOfStart) &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value.Date >= asOfStart) &&
                    x.LeavePolicy != null &&
                    x.LeavePolicy.IsActive &&
                    !x.LeavePolicy.IsDelete)
                .ToListAsync(cancellationToken);

            if (request.LeaveTypeId.HasValue)
            {
                entitlementPolicies = entitlementPolicies
                    .Where(x => x.LeavePolicy!.LeaveTypeId == request.LeaveTypeId.Value)
                    .ToList();
            }

            var leaveTypeIds = entitlementPolicies.Select(x => x.LeavePolicy!.LeaveTypeId).Distinct().ToList();
            var leaveTypes = await _dbContext.Set<MstLeaveType>()
                .AsNoTracking()
                .Where(x => leaveTypeIds.Contains(x.Id) && x.IsActive && !x.IsDelete && x.IsBalanceDeducted)
                .OrderBy(x => x.LeaveTypeName)
                .ToListAsync(cancellationToken);

            if (leaveTypes.Count == 0)
            {
                return Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    "Belum ada kebijakan hak cuti tahunan aktif (metode AnnualGrant, basis tahun kalender) untuk jenis cuti yang memotong saldo. Isi Jenis Cuti, Kebijakan Cuti, dan Kebijakan Hak Cuti lebih dulu.");
            }

            var policies = await _dbContext.Set<MstLeavePolicy>()
                .AsNoTracking()
                .Where(x =>
                    leaveTypeIds.Contains(x.LeaveTypeId) &&
                    x.IsActive &&
                    !x.IsDelete &&
                    (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= asOfStart) &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value.Date >= asOfStart))
                .ToListAsync(cancellationToken);

            var employees = await _dbContext.Set<MstEmployee>()
                .AsNoTracking()
                .Include(x => x.WorkforceProfile)
                .Where(x =>
                    x.IsActive &&
                    !x.IsDelete &&
                    x.WorkforceProfileId != Guid.Empty &&
                    x.WorkforceProfile != null &&
                    x.WorkforceProfile.IsActive &&
                    !x.WorkforceProfile.IsDelete &&
                    (!x.ResignDate.HasValue || x.ResignDate.Value.Date >= asOfStart))
                .OrderBy(x => x.FullName)
                .ToListAsync(cancellationToken);

            var workforceIds = employees.Select(x => x.WorkforceProfileId).Distinct().ToList();
            var assignmentByWorkforce = (await _dbContext.Set<WfpOrganizationAssignment>()
                    .AsNoTracking()
                    .Where(x =>
                        workforceIds.Contains(x.WorkforceProfileId) &&
                        x.IsActive &&
                        !x.IsDelete &&
                        !x.IsCancel &&
                        x.EffectiveStartDate <= asOfEnd &&
                        (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= asOfStart))
                    .OrderByDescending(x => x.IsPrimary)
                    .ThenByDescending(x => x.EffectiveStartDate)
                    .ToListAsync(cancellationToken))
                .GroupBy(x => x.WorkforceProfileId)
                .ToDictionary(x => x.Key, x => x.First());

            var response = new OpenLeaveEntitlementPeriodResponse
            {
                PeriodYear = year,
                AsOfDate = asOfDate,
                IsDryRun = request.IsDryRun
            };

            foreach (var leaveType in leaveTypes)
            {
                var typeResult = await OpenForLeaveTypeAsync(
                    leaveType,
                    entitlementPolicies.Where(x => x.LeavePolicy!.LeaveTypeId == leaveType.Id).ToList(),
                    policies.Where(x => x.LeaveTypeId == leaveType.Id).ToList(),
                    employees,
                    assignmentByWorkforce,
                    year,
                    periodStart,
                    periodEnd,
                    asOfDate,
                    request,
                    actorUserId,
                    cancellationToken);

                response.LeaveTypes.Add(typeResult);
            }

            response.TotalGranted = response.LeaveTypes.Sum(x => x.GrantedCount);
            response.TotalGrantedDays = response.LeaveTypes.Sum(x => x.GrantedDays);
            response.TotalAlreadyGranted = response.LeaveTypes.Sum(x => x.AlreadyGrantedCount);
            response.TotalSkipped = response.LeaveTypes.Sum(x => x.SkippedCount);

            if (!request.IsDryRun)
            {
                _logger.LogInformation(
                    "Periode hak cuti {Year} dibuka: {Granted} hak baru ({Days} hari), {Already} sudah ada, {Skipped} dilewati.",
                    year,
                    response.TotalGranted,
                    response.TotalGrantedDays,
                    response.TotalAlreadyGranted,
                    response.TotalSkipped);
            }

            return LeaveAccrualServiceResult<OpenLeaveEntitlementPeriodResponse>.Ok(
                response,
                request.IsDryRun
                    ? "Pratinjau buka periode hak cuti berhasil dihitung."
                    : "Periode hak cuti berhasil dibuka.");
        }

        private async Task<OpenLeaveEntitlementPeriodTypeResult> OpenForLeaveTypeAsync(
            MstLeaveType leaveType,
            List<MstLeaveEntitlementPolicy> typeEntitlementPolicies,
            List<MstLeavePolicy> typePolicies,
            List<MstEmployee> employees,
            IReadOnlyDictionary<Guid, WfpOrganizationAssignment> assignmentByWorkforce,
            int year,
            DateOnly periodStart,
            DateOnly periodEnd,
            DateOnly asOfDate,
            OpenLeaveEntitlementPeriodRequest request,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            var result = new OpenLeaveEntitlementPeriodTypeResult
            {
                LeaveTypeId = leaveType.Id,
                LeaveTypeCode = leaveType.LeaveTypeCode,
                LeaveTypeName = leaveType.LeaveTypeName
            };

            var period = await _dbContext.Set<TrxLeaveEntitlementPeriod>()
                .FirstOrDefaultAsync(x =>
                    x.LeaveTypeId == leaveType.Id &&
                    x.PeriodYear == year &&
                    x.PeriodBasis == LeaveValueConstants.PeriodBasis.CalendarYear &&
                    !x.LegalEntityId.HasValue &&
                    !x.HospitalSiteId.HasValue &&
                    !x.OrganizationUnitId.HasValue &&
                    !x.DepartmentId.HasValue &&
                    x.IsActive &&
                    !x.IsDelete,
                    cancellationToken);

            if (period != null &&
                (period.IsLocked ||
                 period.PeriodStatus == LeaveValueConstants.PeriodStatus.Closed ||
                 period.PeriodStatus == LeaveValueConstants.PeriodStatus.Cancelled))
            {
                result.LeaveEntitlementPeriodId = period.Id;
                result.PeriodCode = period.PeriodCode;
                result.Message = "Periode hak cuti sudah dikunci, ditutup, atau dibatalkan; tidak ada hak baru yang dibuat.";
                return result;
            }

            var grantedWorkforceIds = period == null
                ? new HashSet<Guid>()
                : (await _dbContext.Set<WfpLeaveBalance>()
                        .AsNoTracking()
                        .Where(x => x.LeaveEntitlementPeriodId == period.Id && x.LeaveTypeId == leaveType.Id && !x.IsDelete)
                        .Select(x => x.WorkforceProfileId)
                        .ToListAsync(cancellationToken))
                    .ToHashSet();

            var grants = new List<GrantCandidate>();
            foreach (var employee in employees)
            {
                var displayName = employee.WorkforceProfile?.DisplayName ?? employee.FullName;
                if (grantedWorkforceIds.Contains(employee.WorkforceProfileId))
                {
                    result.AlreadyGrantedCount++;
                    continue;
                }

                assignmentByWorkforce.TryGetValue(employee.WorkforceProfileId, out var assignment);
                var actor = BuildActorContext(employee, assignment);

                var policy = LeaveRequestCalculationService.SelectPolicyForActor(actor, typePolicies);
                if (policy == null)
                {
                    AddSkipped(result, employee, displayName, "NO_POLICY", "Tidak ada kebijakan cuti yang cocok dengan penempatan pegawai.");
                    continue;
                }

                var entitlementPolicy = typeEntitlementPolicies
                    .Where(x => x.LeavePolicyId == policy.Id)
                    .OrderByDescending(x => x.IsDefault)
                    .ThenByDescending(x => x.EffectiveStartDate ?? DateTime.MinValue)
                    .FirstOrDefault();
                if (entitlementPolicy == null)
                {
                    AddSkipped(result, employee, displayName, "NO_ENTITLEMENT_POLICY", $"Kebijakan cuti {policy.LeavePolicyCode} belum punya kebijakan hak tahunan.");
                    continue;
                }

                if (employee.JoinDate == default)
                {
                    AddSkipped(result, employee, displayName, "NO_JOIN_DATE", "Tanggal masuk kerja pegawai belum diisi.");
                    continue;
                }

                var joinDate = DateOnly.FromDateTime(employee.JoinDate);
                var serviceMonths = CalculateServiceMonths(joinDate, asOfDate);
                var minimumServiceMonths = Math.Max(policy.MinimumServiceMonths, entitlementPolicy.MinimumServiceMonths);
                if (serviceMonths < minimumServiceMonths)
                {
                    AddSkipped(
                        result,
                        employee,
                        displayName,
                        "MINIMUM_SERVICE",
                        $"Masa kerja {serviceMonths} bulan per {asOfDate:yyyy-MM-dd}; kebijakan mensyaratkan minimal {minimumServiceMonths} bulan. Jalankan ulang setelah syarat terpenuhi.");
                    continue;
                }

                var days = entitlementPolicy.AnnualEntitlementDays;
                var isProrated = false;
                if (entitlementPolicy.IsProratedOnJoin && joinDate > periodStart)
                {
                    var remainingMonths = 12 - joinDate.Month + 1;
                    days = days * remainingMonths / 12m;
                    isProrated = true;
                }

                days = LeaveAccrualProcessorService.RoundDays(days, entitlementPolicy.RoundingMethod);
                if (entitlementPolicy.MaximumBalanceDays.HasValue)
                {
                    days = Math.Min(days, entitlementPolicy.MaximumBalanceDays.Value);
                }

                if (days <= 0)
                {
                    AddSkipped(result, employee, displayName, "ZERO_ENTITLEMENT", "Hasil perhitungan hak cuti nol hari.");
                    continue;
                }

                grants.Add(new GrantCandidate(employee, policy, entitlementPolicy, days, isProrated, serviceMonths));
            }

            if (request.IsDryRun)
            {
                result.LeaveEntitlementPeriodId = period?.Id;
                result.PeriodCode = period?.PeriodCode ?? BuildPeriodCode(year, leaveType);
                result.GrantedCount = grants.Count;
                result.GrantedDays = grants.Sum(x => x.Days);
                return result;
            }

            if (grants.Count == 0 && period == null)
            {
                result.PeriodCode = BuildPeriodCode(year, leaveType);
                result.Message = "Tidak ada pegawai yang memenuhi syarat; periode tidak dibuat.";
                return result;
            }

            if (period == null)
            {
                period = await CreatePeriodAsync(leaveType, year, periodStart, periodEnd, request.Notes, actorUserId, cancellationToken);
                result.IsPeriodCreated = true;
            }

            result.LeaveEntitlementPeriodId = period.Id;
            result.PeriodCode = period.PeriodCode;

            foreach (var grant in grants)
            {
                var posted = await PostGrantAsync(grant, leaveType, period, asOfDate, request.Notes, actorUserId, cancellationToken);
                if (posted)
                {
                    result.GrantedCount++;
                    result.GrantedDays += grant.Days;
                }
                else
                {
                    result.AlreadyGrantedCount++;
                }
            }

            return result;
        }

        private async Task<TrxLeaveEntitlementPeriod> CreatePeriodAsync(
            MstLeaveType leaveType,
            int year,
            DateOnly periodStart,
            DateOnly periodEnd,
            string? notes,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var period = new TrxLeaveEntitlementPeriod
            {
                Id = Guid.NewGuid(),
                LeaveTypeId = leaveType.Id,
                PeriodCode = BuildPeriodCode(year, leaveType),
                PeriodName = Limit($"Periode Hak {leaveType.LeaveTypeName} {year}", 150),
                PeriodBasis = LeaveValueConstants.PeriodBasis.CalendarYear,
                PeriodYear = year,
                StartDate = periodStart,
                EndDate = periodEnd,
                PeriodStatus = LeaveValueConstants.PeriodStatus.Open,
                Description = string.IsNullOrWhiteSpace(notes) ? "Dibuka lewat proses Buka Periode Hak Cuti." : Limit(notes.Trim(), 1000),
                IsActive = true,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            _dbContext.Add(period);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return period;
        }

        /// <returns>True bila hak baru diposting; false bila pegawai ternyata sudah punya saldo (proses lain).</returns>
        private async Task<bool> PostGrantAsync(
            GrantCandidate grant,
            MstLeaveType leaveType,
            TrxLeaveEntitlementPeriod period,
            DateOnly asOfDate,
            string? notes,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            var workforceProfileId = grant.Employee.WorkforceProfileId;
            var idempotencyKey = $"LEAVE-OPEN:{period.Id:N}:{workforceProfileId:N}";
            var postedBy = actorUserId == Guid.Empty ? (Guid?)null : actorUserId;

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var now = DateTime.UtcNow;

                // Tiga langkah simpan karena saldo, hak, dan transaksi buku besar saling merujuk (FK melingkar).
                var balance = new WfpLeaveBalance
                {
                    Id = Guid.NewGuid(),
                    WorkforceProfileId = workforceProfileId,
                    LeaveTypeId = leaveType.Id,
                    LeavePolicyId = grant.Policy.Id,
                    LeaveEntitlementPolicyId = grant.EntitlementPolicy.Id,
                    LeaveEntitlementPeriodId = period.Id,
                    Year = period.PeriodYear,
                    PeriodStartDate = period.StartDate,
                    PeriodEndDate = period.EndDate,
                    EntitlementDays = grant.Days,
                    RemainingDays = grant.Days,
                    AvailableDays = grant.Days,
                    BalanceStatus = LeaveValueConstants.BalanceStatus.Active,
                    LastTransactionSequence = 1,
                    BalanceVersion = 1,
                    LastCalculatedAt = now,
                    Description = Limit($"Hak {leaveType.LeaveTypeName} {period.PeriodYear}", 500),
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                };
                _dbContext.Add(balance);
                await _dbContext.SaveChangesAsync(cancellationToken);

                var entitlement = new TrxLeaveEntitlement
                {
                    Id = Guid.NewGuid(),
                    EntitlementNumber = GenerateNumber("LEN"),
                    WorkforceProfileId = workforceProfileId,
                    LeaveTypeId = leaveType.Id,
                    LeavePolicyId = grant.Policy.Id,
                    LeaveEntitlementPolicyId = grant.EntitlementPolicy.Id,
                    LeaveEntitlementPeriodId = period.Id,
                    LeaveBalanceId = balance.Id,
                    EntitlementYear = period.PeriodYear,
                    PeriodStartDate = period.StartDate,
                    PeriodEndDate = period.EndDate,
                    GrantDate = asOfDate,
                    AvailableFromDate = asOfDate,
                    ExpiryDate = period.EndDate,
                    BaseEntitlementDays = grant.EntitlementPolicy.AnnualEntitlementDays,
                    ProratedEntitlementDays = grant.IsProrated ? grant.Days : 0,
                    TotalEntitlementDays = grant.Days,
                    IsProrated = grant.IsProrated,
                    ServiceMonthsAtGrant = grant.ServiceMonths,
                    IdempotencyKey = idempotencyKey,
                    EntitlementStatus = LeaveValueConstants.EntitlementStatus.Posted,
                    SourceType = SourceTypeAnnualGrant,
                    SourceReferenceId = period.Id,
                    SourceReferenceNumber = period.PeriodCode,
                    GeneratedAt = now,
                    GeneratedByUserId = postedBy,
                    PostedAt = now,
                    PostedByUserId = postedBy,
                    CalculationDetailJson = JsonSerializer.Serialize(new
                    {
                        method = grant.EntitlementPolicy.EntitlementMethod,
                        annualEntitlementDays = grant.EntitlementPolicy.AnnualEntitlementDays,
                        joinDate = DateOnly.FromDateTime(grant.Employee.JoinDate),
                        asOfDate,
                        serviceMonths = grant.ServiceMonths,
                        isProrated = grant.IsProrated,
                        roundingMethod = grant.EntitlementPolicy.RoundingMethod,
                        grantedDays = grant.Days,
                        leavePolicyCode = grant.Policy.LeavePolicyCode,
                        entitlementPolicyCode = grant.EntitlementPolicy.EntitlementPolicyCode
                    }, JsonOptions),
                    Notes = string.IsNullOrWhiteSpace(notes) ? null : Limit(notes.Trim(), 1000),
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                };
                _dbContext.Add(entitlement);
                await _dbContext.SaveChangesAsync(cancellationToken);

                var ledger = new TrxLeaveBalanceTransaction
                {
                    Id = Guid.NewGuid(),
                    TransactionNumber = GenerateNumber("LBT"),
                    LeaveBalanceId = balance.Id,
                    WorkforceProfileId = workforceProfileId,
                    LeaveTypeId = leaveType.Id,
                    LeaveEntitlementPeriodId = period.Id,
                    LeaveEntitlementId = entitlement.Id,
                    TransactionDateTime = now,
                    EffectiveDate = asOfDate,
                    TransactionSequence = 1,
                    TransactionType = LeaveValueConstants.TransactionType.Entitlement,
                    Direction = LeaveValueConstants.TransactionDirection.Credit,
                    TransactionDays = grant.Days,
                    EntitlementDelta = grant.Days,
                    AvailableDelta = grant.Days,
                    PreviousOpeningBalanceDays = 0,
                    PreviousAvailableDays = 0,
                    PreviousReservedDays = 0,
                    NewAvailableDays = grant.Days,
                    NewReservedDays = 0,
                    NewUsedDays = 0,
                    IdempotencyKey = $"LEDGER:{idempotencyKey}",
                    PostingBatchType = LeaveValueConstants.PostingBatchType.Entitlement,
                    PostingBatchId = period.Id,
                    SourceType = SourceTypeAnnualGrant,
                    SourceReferenceId = period.Id,
                    SourceReferenceNumber = period.PeriodCode,
                    TransactionStatus = LeaveValueConstants.TransactionStatus.Posted,
                    PostedAt = now,
                    PostedByUserId = postedBy,
                    Remarks = $"Hak {leaveType.LeaveTypeName} {period.PeriodYear} dibuka.",
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                };
                _dbContext.Add(ledger);
                await _dbContext.SaveChangesAsync(cancellationToken);

                balance.LastTransactionId = ledger.Id;
                entitlement.EntitlementTransactionId = ledger.Id;
                await _dbContext.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
                return true;
            }
            catch (DbUpdateException ex)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                _dbContext.ChangeTracker.Clear();

                var alreadyGranted = await _dbContext.Set<WfpLeaveBalance>()
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.WorkforceProfileId == workforceProfileId &&
                        x.LeaveTypeId == leaveType.Id &&
                        x.LeaveEntitlementPeriodId == period.Id &&
                        !x.IsDelete,
                        CancellationToken.None);
                if (alreadyGranted)
                {
                    return false;
                }

                _logger.LogError(ex, "Gagal memposting hak cuti {LeaveTypeCode} {Year} untuk workforce {WorkforceProfileId}.", leaveType.LeaveTypeCode, period.PeriodYear, workforceProfileId);
                throw;
            }
        }

        private static LeaveRequestActorContext BuildActorContext(
            MstEmployee employee,
            WfpOrganizationAssignment? assignment)
        {
            var workforce = employee.WorkforceProfile;
            return new LeaveRequestActorContext
            {
                WorkforceProfileId = employee.WorkforceProfileId,
                EmployeeId = employee.Id,
                WorkforceProfileCode = workforce?.ProfileCode,
                WorkforceDisplayName = workforce?.DisplayName,
                LegalEntityId = assignment?.LegalEntityId,
                HospitalSiteId = assignment?.HospitalSiteId,
                OrganizationUnitId = assignment?.OrganizationUnitId,
                DepartmentId = assignment?.DepartmentId ?? workforce?.PrimaryDepartmentId,
                PositionId = assignment?.PositionId ?? workforce?.PrimaryPositionId,
                WorkLocationId = assignment?.WorkLocationId,
                OrganizationAssignmentId = assignment?.Id,
                WorkforceTypeId = employee.WorkforceTypeId,
                EmployeeCategoryId = employee.EmployeeCategoryId,
                EmploymentTypeId = employee.EmploymentTypeId,
                EmploymentStatusId = employee.EmploymentStatusId,
                ContractTypeId = employee.ContractTypeId,
                JoinDate = employee.JoinDate,
                ProbationEndDate = employee.ProbationEndDate
            };
        }

        /// <summary>Jumlah bulan kerja penuh dari tanggal masuk sampai tanggal penilaian.</summary>
        internal static int CalculateServiceMonths(DateOnly joinDate, DateOnly asOfDate)
        {
            if (asOfDate < joinDate)
            {
                return 0;
            }

            var months = (asOfDate.Year - joinDate.Year) * 12 + asOfDate.Month - joinDate.Month;
            if (asOfDate.Day < joinDate.Day)
            {
                months--;
            }

            return Math.Max(0, months);
        }

        private static void AddSkipped(
            OpenLeaveEntitlementPeriodTypeResult result,
            MstEmployee employee,
            string? displayName,
            string reasonCode,
            string reason)
        {
            result.SkippedCount++;
            if (result.SkippedItems.Count < MaximumSkippedItems)
            {
                result.SkippedItems.Add(new OpenLeaveEntitlementSkippedItem
                {
                    WorkforceProfileId = employee.WorkforceProfileId,
                    WorkforceDisplayName = displayName,
                    ReasonCode = reasonCode,
                    Reason = reason
                });
            }
        }

        private static string BuildPeriodCode(int year, MstLeaveType leaveType) =>
            Limit($"LEP-{year}-{leaveType.LeaveTypeCode}", 50);

        private static string GenerateNumber(string prefix) =>
            $"{prefix}-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        private static string Limit(string value, int maxLength) =>
            value.Length <= maxLength ? value : value[..maxLength];

        private static LeaveAccrualServiceResult<OpenLeaveEntitlementPeriodResponse> Fail(int statusCode, string message) =>
            LeaveAccrualServiceResult<OpenLeaveEntitlementPeriodResponse>.Fail(statusCode, message);

        private sealed record GrantCandidate(
            MstEmployee Employee,
            MstLeavePolicy Policy,
            MstLeaveEntitlementPolicy EntitlementPolicy,
            decimal Days,
            bool IsProrated,
            int ServiceMonths);
    }
}

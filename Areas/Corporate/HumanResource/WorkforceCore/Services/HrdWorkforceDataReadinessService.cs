using System.Globalization;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.AttendanceAndSchedule.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.CompetencyAndCredential.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.LeaveAndOvertime.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using I = QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs.WorkforceDataReadinessItemCodes;
using S = QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs.WorkforceDataReadinessStatuses;
using U = QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs.WorkforceDataReadinessSetupCodes;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services
{
    /// <summary>
    /// Kesiapan Data Pegawai (PLANNING_KESIAPAN_DATA_PEGAWAI.md): per pegawai aktif, butir data wajib mana yang kosong atau
    /// bermasalah, ditambah pengaturan sekali isi yang belum dibuat. Murni baca.
    /// </summary>
    /// <remarks>
    /// Data dimuat dengan beberapa kueri massal lalu dinilai di memori (tidak ada kueri per pegawai). Aturan tiap butir meniru
    /// layanan yang memakainya: konteks pegawai (<c>HumanResourceContextService</c>), penyetuju atasan (<c>WorkflowService</c>),
    /// Jadwal Saya (<c>MyScheduleSelfService</c>), buka periode hak cuti (<c>LeaveEntitlementOpeningService</c>), tahapan kontrak
    /// (<see cref="ContractRenewalBuckets"/>), dan kelengkapan data payroll (<see cref="PayrollReadinessEvaluator"/>).
    /// Respons tidak memuat nominal gaji, NIK, atau nomor izin.
    /// </remarks>
    public class HrdWorkforceDataReadinessService
    {
        public const int MaxPageSize = 100;
        public const int MaxSearchLength = 100;
        public const int DefaultMinimumServiceMonths = 12;
        public const int ScheduleWarningDays = 14;
        public const int LicenseWarningDays = 30;
        public const string EmployeeNotFoundMessage = "Pegawai tidak ditemukan atau sudah tidak aktif.";
        public const string InvalidQueryMessage = "Parameter halaman, pencarian, status, atau butir tidak valid.";

        /// <summary>Jenis pengajuan pegawai yang wajib punya workflow aktif (bagian 5.2, butir WORKFLOWS).</summary>
        public static readonly IReadOnlyList<(string RequestType, string Label)> EmployeeRequestWorkflows = new[]
        {
            ("LeaveRequest", "Cuti"),
            ("LeaveCancellation", "Pembatalan cuti"),
            ("AttendanceCorrection", "Koreksi presensi"),
            ("ShiftSwap", "Tukar shift"),
            ("SCHEDULE_CHANGE_REQUEST", "Perubahan jadwal"),
            ("HRD_TRV_REQUEST", "Perjalanan dinas"),
            ("Resignation", "Pengunduran diri"),
        };

        private static readonly string[] PublishedRosterStatuses = { "Published", "Closed" };

        private static readonly string[] AcceptedShiftStatuses =
        {
            AttendanceValueConstants.ShiftAssignmentStatus.Published,
            AttendanceValueConstants.ShiftAssignmentStatus.Confirmed,
            AttendanceValueConstants.ShiftAssignmentStatus.Completed
        };

        private readonly ApplicationDbContext _dbContext;
        private readonly PayrollHrdSourceReader _payrollSource;
        private readonly PayrollStatutoryPolicyResolver _policyResolver;

        public HrdWorkforceDataReadinessService(
            ApplicationDbContext dbContext,
            PayrollHrdSourceReader payrollSource,
            PayrollStatutoryPolicyResolver policyResolver)
        {
            _dbContext = dbContext;
            _payrollSource = payrollSource;
            _policyResolver = policyResolver;
        }

        // =============================================================================================
        // API publik
        // =============================================================================================

        public async Task<WorkforceDataReadinessSummaryResponse> GetSummaryAsync(
            bool includePayroll,
            DateTime? utcNow = null,
            CancellationToken cancellationToken = default)
        {
            var clock = Clock.From(utcNow);
            var evaluation = await EvaluateAsync(includePayroll, null, clock, cancellationToken);
            var rows = evaluation.Rows;

            var response = new WorkforceDataReadinessSummaryResponse
            {
                OperationalDate = clock.Today,
                GeneratedAt = clock.UtcNow,
                ActiveEmployeeCount = rows.Count,
                CompleteCount = rows.Count(x => x.Row.IsComplete),
                IncompleteCount = rows.Count(x => !x.Row.IsComplete),
                UnderMinimumServiceCount = rows.Count(x => x.IsUnderMinimumService),
                MinimumServiceMonths = evaluation.MinimumServiceMonths,
                IncludePayroll = includePayroll,
                SetupItems = await BuildSetupItemsAsync(includePayroll, evaluation, clock, cancellationToken)
            };

            foreach (var code in includePayroll ? I.All : I.Required)
            {
                var statuses = rows
                    .Select(x => x.Row.Items.FirstOrDefault(i => i.Code == code))
                    .Where(x => x != null)
                    .ToList();
                response.ItemCounts.Add(new WorkforceDataReadinessItemCountResponse
                {
                    Code = code,
                    Label = ItemLabel(code, clock.Today.Year),
                    MissingCount = statuses.Count(x => x!.Status == S.Missing),
                    PartialCount = statuses.Count(x => x!.Status == S.Partial),
                    NotApplicableCount = statuses.Count(x => x!.Status == S.NotApplicable)
                });
            }

            response.Departments = rows
                .Where(x => x.Row.DepartmentId.HasValue)
                .GroupBy(x => x.Row.DepartmentId!.Value)
                .Select(g => new WorkforceDataReadinessOptionResponse
                {
                    Id = g.Key,
                    Name = g.First().Row.DepartmentName ?? "-",
                    EmployeeCount = g.Count()
                })
                .OrderBy(x => x.Name)
                .ToList();

            response.OrganizationUnits = rows
                .Where(x => x.Row.OrganizationUnitId.HasValue)
                .GroupBy(x => x.Row.OrganizationUnitId!.Value)
                .Select(g => new WorkforceDataReadinessOptionResponse
                {
                    Id = g.Key,
                    Name = g.First().Row.OrganizationUnitName ?? "-",
                    EmployeeCount = g.Count()
                })
                .OrderBy(x => x.Name)
                .ToList();

            return response;
        }

        public async Task<WorkforceDataReadinessResult<PagedResult<WorkforceDataReadinessRowResponse>>> GetListAsync(
            WorkforceDataReadinessQuery query,
            DateTime? utcNow = null,
            CancellationToken cancellationToken = default)
        {
            query ??= new WorkforceDataReadinessQuery();
            var status = string.IsNullOrWhiteSpace(query.Status)
                ? WorkforceDataReadinessRowFilters.Incomplete
                : query.Status.Trim();
            var item = string.IsNullOrWhiteSpace(query.Item) ? null : query.Item.Trim().ToUpperInvariant();
            var search = query.Search?.Trim();

            var statusValid = status is WorkforceDataReadinessRowFilters.All
                or WorkforceDataReadinessRowFilters.Incomplete
                or WorkforceDataReadinessRowFilters.Complete;
            if (query.PageNumber < 1 ||
                query.PageSize < 1 ||
                query.PageSize > MaxPageSize ||
                (search?.Length ?? 0) > MaxSearchLength ||
                !statusValid ||
                (item != null && !I.All.Contains(item)))
            {
                return WorkforceDataReadinessResult<PagedResult<WorkforceDataReadinessRowResponse>>.Fail(
                    StatusCodes.Status400BadRequest,
                    InvalidQueryMessage);
            }

            var includePayroll = query.IncludePayroll || item == I.Payroll;
            var clock = Clock.From(utcNow);
            var evaluation = await EvaluateAsync(includePayroll, null, clock, cancellationToken);

            IEnumerable<WorkforceDataReadinessRowResponse> rows = evaluation.Rows.Select(x => x.Row);

            if (!string.IsNullOrWhiteSpace(search))
            {
                rows = rows.Where(x =>
                    Contains(x.FullName, search) ||
                    Contains(x.EmployeeNumber, search) ||
                    Contains(x.EmployeeCode, search) ||
                    Contains(x.ProfileCode, search));
            }

            if (query.DepartmentId.HasValue)
            {
                rows = rows.Where(x => x.DepartmentId == query.DepartmentId.Value);
            }

            if (query.OrganizationUnitId.HasValue)
            {
                rows = rows.Where(x => x.OrganizationUnitId == query.OrganizationUnitId.Value);
            }

            rows = status switch
            {
                WorkforceDataReadinessRowFilters.Incomplete => rows.Where(x => !x.IsComplete),
                WorkforceDataReadinessRowFilters.Complete => rows.Where(x => x.IsComplete),
                _ => rows
            };

            if (item != null)
            {
                rows = rows.Where(x => x.Items.Any(i =>
                    i.Code == item && (i.Status == S.Missing || i.Status == S.Partial)));
            }

            var filtered = rows
                .OrderBy(x => x.DepartmentName ?? "￿", StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.FullName, StringComparer.OrdinalIgnoreCase)
                .ToList();

            var totalData = filtered.Count;
            var result = new PagedResult<WorkforceDataReadinessRowResponse>
            {
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalData = totalData,
                TotalPage = totalData == 0 ? 0 : (int)Math.Ceiling(totalData / (double)query.PageSize),
                Items = filtered
                    .Skip((query.PageNumber - 1) * query.PageSize)
                    .Take(query.PageSize)
                    .ToList()
            };

            return WorkforceDataReadinessResult<PagedResult<WorkforceDataReadinessRowResponse>>.Ok(result);
        }

        public async Task<WorkforceDataReadinessResult<WorkforceDataReadinessRowResponse>> GetDetailAsync(
            Guid employeeId,
            bool includePayroll,
            DateTime? utcNow = null,
            CancellationToken cancellationToken = default)
        {
            var clock = Clock.From(utcNow);
            var evaluation = await EvaluateAsync(includePayroll, employeeId, clock, cancellationToken);
            var row = evaluation.Rows.FirstOrDefault()?.Row;

            return row == null
                ? WorkforceDataReadinessResult<WorkforceDataReadinessRowResponse>.Fail(
                    StatusCodes.Status404NotFound,
                    EmployeeNotFoundMessage)
                : WorkforceDataReadinessResult<WorkforceDataReadinessRowResponse>.Ok(row);
        }

        // =============================================================================================
        // Penilaian per pegawai
        // =============================================================================================

        private async Task<Evaluation> EvaluateAsync(
            bool includePayroll,
            Guid? employeeId,
            Clock clock,
            CancellationToken cancellationToken)
        {
            var now = clock.UtcNow;
            var todayUtc = clock.TodayUtc;
            var today = clock.Today;
            var year = today.Year;

            // --- Pegawai aktif ---
            var employeeQuery = _dbContext.Set<MstEmployee>()
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete);
            if (employeeId.HasValue)
            {
                employeeQuery = employeeQuery.Where(x => x.Id == employeeId.Value);
            }

            var employees = await employeeQuery
                .Select(x => new EmployeeFacts(
                    x.Id,
                    x.WorkforceProfileId,
                    x.FullName,
                    x.EmployeeNumber,
                    x.EmployeeCode,
                    x.JoinDate,
                    x.ProfessionId,
                    x.PrimaryDepartmentId,
                    x.PrimaryPositionId))
                .ToListAsync(cancellationToken);

            var profileIds = employees.Select(x => x.WorkforceProfileId).Distinct().ToList();
            var employeeIds = employees.Select(x => x.Id).ToList();

            var profileCodes = await _dbContext.Set<MstWorkforceProfile>()
                .AsNoTracking()
                .Where(x => profileIds.Contains(x.Id))
                .Select(x => new { x.Id, x.ProfileCode })
                .ToDictionaryAsync(x => x.Id, x => x.ProfileCode, cancellationToken);

            // --- Akun login ---
            var users = await _dbContext.Users
                .AsNoTracking()
                .Where(u =>
                    (u.WorkforceProfileId.HasValue && profileIds.Contains(u.WorkforceProfileId.Value)) ||
                    (u.EmployeeId.HasValue && employeeIds.Contains(u.EmployeeId.Value)))
                .Select(u => new UserFacts(u.WorkforceProfileId, u.EmployeeId, u.IsActive, u.Email ?? u.UserName))
                .ToListAsync(cancellationToken);

            // --- Penempatan utama berlaku (aturan HumanResourceContextService) ---
            var placements = (await _dbContext.Set<WfpOrganizationAssignment>()
                    .AsNoTracking()
                    .Where(x =>
                        profileIds.Contains(x.WorkforceProfileId) &&
                        x.IsActive &&
                        !x.IsDelete &&
                        !x.IsCancel &&
                        x.IsPrimary &&
                        x.EffectiveStartDate <= now &&
                        (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= now))
                    .Select(x => new PlacementFacts(
                        x.Id,
                        x.WorkforceProfileId,
                        x.DepartmentId,
                        x.PositionId,
                        x.HospitalSiteId,
                        x.OrganizationUnitId,
                        x.EffectiveStartDate))
                    .ToListAsync(cancellationToken))
                .GroupBy(x => x.WorkforceProfileId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.EffectiveStartDate).First());

            var departmentIds = placements.Values.Select(x => x.DepartmentId)
                .Concat(employees.Select(x => x.PrimaryDepartmentId))
                .Distinct()
                .ToList();
            var positionIds = placements.Values.Select(x => x.PositionId)
                .Concat(employees.Select(x => x.PrimaryPositionId))
                .Distinct()
                .ToList();
            var unitIds = placements.Values.Where(x => x.OrganizationUnitId.HasValue)
                .Select(x => x.OrganizationUnitId!.Value)
                .Distinct()
                .ToList();

            var departmentNames = await _dbContext.Set<MstDepartment>().AsNoTracking()
                .Where(x => departmentIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.DepartmentName, cancellationToken);
            var positionNames = await _dbContext.Set<MstPosition>().AsNoTracking()
                .Where(x => positionIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.PositionName, cancellationToken);
            var unitNames = await _dbContext.Set<MstOrganizationUnit>().AsNoTracking()
                .Where(x => unitIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.UnitName, cancellationToken);

            // --- Atasan langsung (aturan penyetuju RequesterManager di WorkflowService) ---
            var managerRows = await _dbContext.Set<WfpManagerAssignment>()
                .AsNoTracking()
                .Where(x =>
                    profileIds.Contains(x.WorkforceProfileId) &&
                    x.IsActive &&
                    !x.IsDelete &&
                    !x.IsCancel &&
                    x.EffectiveStartDate <= now &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= now))
                .Select(x => new ManagerFacts(
                    x.Id,
                    x.WorkforceProfileId,
                    x.ManagerWorkforceProfileId,
                    x.IsPrimaryManager,
                    x.CanApproveRequests,
                    x.EffectiveStartDate))
                .ToListAsync(cancellationToken);
            var managersByProfile = managerRows
                .GroupBy(x => x.WorkforceProfileId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.IsPrimaryManager).ThenByDescending(x => x.EffectiveStartDate).ToList());
            var managerProfileIds = managerRows.Select(x => x.ManagerWorkforceProfileId).Distinct().ToList();
            var activeManagerNames = await _dbContext.Set<MstWorkforceProfile>().AsNoTracking()
                .Where(x => managerProfileIds.Contains(x.Id) && x.IsActive && !x.IsDelete)
                .ToDictionaryAsync(x => x.Id, x => x.DisplayName, cancellationToken);
            var allManagerNames = await _dbContext.Set<MstWorkforceProfile>().AsNoTracking()
                .Where(x => managerProfileIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.DisplayName, cancellationToken);
            var managersWithAccount = (await _dbContext.Users.AsNoTracking()
                    .Where(u => u.IsActive && u.WorkforceProfileId.HasValue && managerProfileIds.Contains(u.WorkforceProfileId.Value))
                    .Select(u => u.WorkforceProfileId!.Value)
                    .ToListAsync(cancellationToken))
                .ToHashSet();

            // PLANNING_PELENGKAPAN_DATA_SELURUH_PEGAWAI Fase 2: pimpinan tertinggi di puncak pohon atasan tidak wajib punya atasan.
            var topLeaderProfileIds = await ResolveTopLeaderProfileIdsAsync(
                employees,
                managersByProfile,
                employeeId.HasValue,
                now,
                cancellationToken);

            // --- Kontrak / SK berjalan ---
            var contracts = (await _dbContext.Set<WfpContractHistory>()
                    .AsNoTracking()
                    .Where(x => profileIds.Contains(x.WorkforceProfileId) && x.IsActive && !x.IsDelete && x.IsCurrent)
                    .Select(x => new ContractFacts(x.Id, x.WorkforceProfileId, x.ContractNumber, x.StartDate, x.EndDate))
                    .ToListAsync(cancellationToken))
                .GroupBy(x => x.WorkforceProfileId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.StartDate).ToList());

            // --- Jadwal tetap dan shift terbit ---
            var fixedSchedules = (await _dbContext.Set<WfpWorkScheduleAssignment>()
                    .AsNoTracking()
                    .Where(x =>
                        profileIds.Contains(x.WorkforceProfileId) &&
                        x.IsActive &&
                        !x.IsDelete &&
                        !x.IsCancel &&
                        x.EffectiveStartDate <= today &&
                        (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= today))
                    .Select(x => new { x.WorkforceProfileId, x.WorkScheduleId, x.EffectiveStartDate })
                    .ToListAsync(cancellationToken))
                .GroupBy(x => x.WorkforceProfileId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.EffectiveStartDate).First().WorkScheduleId);
            var scheduleIds = fixedSchedules.Values.Distinct().ToList();
            var scheduleNames = await _dbContext.Set<MstWorkSchedule>().AsNoTracking()
                .Where(x => scheduleIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.ScheduleName, cancellationToken);

            var shiftRanges = (await (
                    from s in _dbContext.Set<TrxShiftAssignment>().AsNoTracking()
                    join ra in _dbContext.Set<TrxRosterAssignment>().AsNoTracking() on s.RosterAssignmentId equals ra.Id
                    join rp in _dbContext.Set<TrxRosterPeriod>().AsNoTracking() on ra.RosterPeriodId equals rp.Id
                    where profileIds.Contains(s.WorkforceProfileId) &&
                          s.ShiftDate >= today &&
                          s.IsActive && !s.IsDelete && !s.IsCancel &&
                          AcceptedShiftStatuses.Contains(s.AssignmentStatus) &&
                          !rp.IsDelete && PublishedRosterStatuses.Contains(rp.RosterStatus)
                    select new { s.WorkforceProfileId, s.ShiftDate })
                    .ToListAsync(cancellationToken))
                .GroupBy(x => x.WorkforceProfileId)
                .ToDictionary(g => g.Key, g => (First: g.Min(x => x.ShiftDate), Last: g.Max(x => x.ShiftDate)));

            // --- Hak cuti tahunan (aturan LeaveEntitlementOpeningService) ---
            var leave = await LoadAnnualLeaveFactsAsync(today, cancellationToken);
            var balanceQuery = _dbContext.Set<WfpLeaveBalance>()
                .AsNoTracking()
                .Where(x => profileIds.Contains(x.WorkforceProfileId) && x.IsActive && !x.IsDelete && x.Year == year);
            if (leave.LeaveTypeIds.Count > 0)
            {
                balanceQuery = balanceQuery.Where(x => leave.LeaveTypeIds.Contains(x.LeaveTypeId));
            }

            var balances = (await balanceQuery
                    .Select(x => new { x.WorkforceProfileId, x.AvailableDays })
                    .ToListAsync(cancellationToken))
                .GroupBy(x => x.WorkforceProfileId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.AvailableDays));

            // --- STR/SIP (Persyaratan Kredensial berjenis izin) ---
            var todayStart = today.ToDateTime(TimeOnly.MinValue);
            var requirements = await _dbContext.Set<MstCredentialingRequirement>()
                .AsNoTracking()
                .Where(x =>
                    x.IsActive &&
                    !x.IsDelete &&
                    x.IsMandatory &&
                    x.LicenseTypeId.HasValue &&
                    (x.PositionId.HasValue || x.ProfessionId.HasValue) &&
                    (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value <= todayStart) &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= todayStart))
                .Select(x => new RequirementFacts(x.PositionId, x.ProfessionId, x.LicenseTypeId!.Value))
                .ToListAsync(cancellationToken);
            var requiredLicenseTypeIds = requirements.Select(x => x.LicenseTypeId).Distinct().ToList();
            var licenseTypeNames = requiredLicenseTypeIds.Count == 0
                ? new Dictionary<Guid, string>()
                : await _dbContext.Set<MstLicenseType>().AsNoTracking()
                    .Where(x => requiredLicenseTypeIds.Contains(x.Id))
                    .ToDictionaryAsync(x => x.Id, x => x.LicenseTypeName, cancellationToken);
            var licenses = requiredLicenseTypeIds.Count == 0
                ? new Dictionary<Guid, List<LicenseFacts>>()
                : (await _dbContext.Set<WfpCredentialLicense>()
                        .AsNoTracking()
                        .Where(x =>
                            profileIds.Contains(x.WorkforceProfileId) &&
                            x.IsActive &&
                            !x.IsDelete &&
                            !x.IsRevoked &&
                            x.LicenseTypeId.HasValue &&
                            requiredLicenseTypeIds.Contains(x.LicenseTypeId.Value))
                        .Select(x => new LicenseFacts(x.WorkforceProfileId, x.LicenseTypeId!.Value, x.ExpiredDate, x.IsLifetimeStr))
                        .ToListAsync(cancellationToken))
                    .GroupBy(x => x.WorkforceProfileId)
                    .ToDictionary(g => g.Key, g => g.ToList());

            // --- Data gaji (opsional; penilai yang sama dengan Kelengkapan Data Payroll) ---
            Dictionary<Guid, PayrollHrdSalary> salaries = new();
            Dictionary<Guid, PayrollHrdBank> banks = new();
            HashSet<Guid> taxProfiles = new();
            if (includePayroll && profileIds.Count > 0)
            {
                salaries = await _payrollSource.LoadSalariesAsync(todayUtc, todayUtc, cancellationToken, profileIds);
                banks = await _payrollSource.LoadBanksAsync(todayUtc, cancellationToken, profileIds);
                taxProfiles = (await _dbContext.Set<PrlTax>()
                        .AsNoTracking()
                        .Where(x =>
                            profileIds.Contains(x.WorkforceProfileId) &&
                            x.IsActive &&
                            !x.IsDelete &&
                            (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value <= todayUtc) &&
                            (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= todayUtc))
                        .Select(x => x.WorkforceProfileId)
                        .ToListAsync(cancellationToken))
                    .ToHashSet();
            }

            // --- Nilai setiap pegawai ---
            var rows = new List<EvaluatedRow>(employees.Count);
            foreach (var employee in employees)
            {
                placements.TryGetValue(employee.WorkforceProfileId, out var placement);
                var departmentId = placement?.DepartmentId ?? employee.PrimaryDepartmentId;
                var positionId = placement?.PositionId ?? employee.PrimaryPositionId;

                var hasJoinDate = employee.JoinDate != default;
                var joinDate = hasJoinDate ? DateOnly.FromDateTime(employee.JoinDate) : (DateOnly?)null;
                var serviceMonths = joinDate.HasValue
                    ? LeaveEntitlementOpeningService.CalculateServiceMonths(joinDate.Value, today)
                    : (int?)null;

                var row = new WorkforceDataReadinessRowResponse
                {
                    EmployeeId = employee.Id,
                    WorkforceProfileId = employee.WorkforceProfileId,
                    FullName = employee.FullName,
                    EmployeeNumber = NullIfBlank(employee.EmployeeNumber),
                    EmployeeCode = NullIfBlank(employee.EmployeeCode),
                    ProfileCode = profileCodes.GetValueOrDefault(employee.WorkforceProfileId),
                    DepartmentId = departmentId,
                    DepartmentName = departmentNames.GetValueOrDefault(departmentId),
                    PositionName = positionNames.GetValueOrDefault(positionId),
                    OrganizationUnitId = placement?.OrganizationUnitId,
                    OrganizationUnitName = placement?.OrganizationUnitId is Guid unitId ? unitNames.GetValueOrDefault(unitId) : null
                };

                row.Items.Add(EvaluateAccount(employee, users));
                row.Items.Add(EvaluatePlacement(placement, departmentNames, positionNames, unitNames));
                row.Items.Add(EvaluateManager(
                    employee.WorkforceProfileId,
                    managersByProfile.GetValueOrDefault(employee.WorkforceProfileId),
                    activeManagerNames,
                    allManagerNames,
                    managersWithAccount,
                    topLeaderProfileIds));
                row.Items.Add(EvaluateJoinDate(joinDate, serviceMonths));
                row.Items.Add(EvaluateContract(contracts.GetValueOrDefault(employee.WorkforceProfileId), todayUtc));
                row.Items.Add(EvaluateSchedule(
                    fixedSchedules.TryGetValue(employee.WorkforceProfileId, out var scheduleId) ? scheduleNames.GetValueOrDefault(scheduleId, "Jadwal tetap") : null,
                    shiftRanges.TryGetValue(employee.WorkforceProfileId, out var range) ? range : null,
                    today));
                row.Items.Add(EvaluateLeaveBalance(
                    joinDate,
                    serviceMonths,
                    balances.TryGetValue(employee.WorkforceProfileId, out var available) ? available : null,
                    leave.MinimumServiceMonths,
                    year));
                row.Items.Add(EvaluateLicense(
                    requirements,
                    positionId,
                    employee.ProfessionId,
                    licenses.GetValueOrDefault(employee.WorkforceProfileId),
                    licenseTypeNames,
                    today));

                if (includePayroll)
                {
                    row.Items.Add(EvaluatePayroll(
                        salaries.GetValueOrDefault(employee.WorkforceProfileId),
                        banks.GetValueOrDefault(employee.WorkforceProfileId),
                        taxProfiles.Contains(employee.WorkforceProfileId)));
                }

                var required = row.Items.Where(x => I.Required.Contains(x.Code)).ToList();
                row.ApplicableCount = required.Count(x => x.Status != S.NotApplicable);
                row.CompletedCount = required.Count(x => x.Status is S.Complete or S.Partial);
                row.IsComplete = required.All(x => x.Status != S.Missing);

                rows.Add(new EvaluatedRow(
                    row,
                    serviceMonths.HasValue && serviceMonths.Value < leave.MinimumServiceMonths));
            }

            return new Evaluation(rows, leave.MinimumServiceMonths, leave.LeaveTypeIds.Count > 0, requirements.Count);
        }

        private static WorkforceDataReadinessItemStatusResponse EvaluateAccount(EmployeeFacts employee, List<UserFacts> users)
        {
            var linked = users
                .Where(u => u.WorkforceProfileId == employee.WorkforceProfileId || u.EmployeeId == employee.Id)
                .ToList();
            var active = linked.FirstOrDefault(u => u.IsActive);

            if (active != null)
            {
                return Item(I.Account, S.Complete, "Aktif", active.Login);
            }

            return linked.Count > 0
                ? Item(I.Account, S.Missing, "Nonaktif",
                    "Akun login ada tetapi nonaktif, sehingga pegawai tidak bisa login.", shortLabel: "Akun nonaktif")
                : Item(I.Account, S.Missing, "Belum ada",
                    "Pegawai belum bisa login, sehingga tidak bisa memakai layanan mandiri (jadwal, cuti, presensi).",
                    shortLabel: "Akun login");
        }

        private static WorkforceDataReadinessItemStatusResponse EvaluatePlacement(
            PlacementFacts? placement,
            IReadOnlyDictionary<Guid, string> departmentNames,
            IReadOnlyDictionary<Guid, string> positionNames,
            IReadOnlyDictionary<Guid, string> unitNames)
        {
            if (placement == null)
            {
                return Item(I.Placement, S.Missing, "Belum ada",
                    "Tidak ada penempatan utama yang berlaku hari ini; titik absensi dan roster tidak dapat ditentukan.",
                    shortLabel: "Penempatan");
            }

            var parts = new[]
            {
                departmentNames.GetValueOrDefault(placement.DepartmentId),
                placement.OrganizationUnitId is Guid unitId ? unitNames.GetValueOrDefault(unitId) : null,
                positionNames.GetValueOrDefault(placement.PositionId)
            };
            var description = string.Join(" · ", parts.Where(x => !string.IsNullOrWhiteSpace(x)));

            var missingSite = !placement.HospitalSiteId.HasValue;
            var missingUnit = !placement.OrganizationUnitId.HasValue;
            if (!missingSite && !missingUnit)
            {
                return Item(I.Placement, S.Complete, "Lengkap", description, placement.Id);
            }

            var gap = missingSite && missingUnit
                ? "Rumah sakit dan unit/ruangan belum diisi"
                : missingUnit ? "Unit/ruangan belum diisi" : "Rumah sakit belum diisi";
            var shortLabel = missingSite && missingUnit
                ? "RS & unit belum diisi"
                : missingUnit ? "Unit belum diisi" : "RS belum diisi";

            return Item(I.Placement, S.Partial, "Sebagian",
                $"{gap}. Layanan masih berjalan lewat departemen, tetapi roster per ruangan belum bisa dibuat.",
                placement.Id, shortLabel);
        }

        private async Task<HashSet<Guid>> ResolveTopLeaderProfileIdsAsync(
            List<EmployeeFacts> employees,
            Dictionary<Guid, List<ManagerFacts>> managersByProfile,
            bool isSingleEmployeeQuery,
            DateTime now,
            CancellationToken cancellationToken)
        {
            if (employees.Count == 0 || employees.All(e => managersByProfile.ContainsKey(e.WorkforceProfileId)))
            {
                return new HashSet<Guid>();
            }

            var activeProfileIds = isSingleEmployeeQuery
                ? (await _dbContext.Set<MstEmployee>()
                        .AsNoTracking()
                        .Where(x => x.IsActive && !x.IsDelete)
                        .Select(x => x.WorkforceProfileId)
                        .ToListAsync(cancellationToken))
                    .ToHashSet()
                : employees.Select(e => e.WorkforceProfileId).ToHashSet();

            if (activeProfileIds.Count < 2)
            {
                return new HashSet<Guid>();
            }

            var activeEdges = await _dbContext.Set<WfpManagerAssignment>()
                .AsNoTracking()
                .Where(x =>
                    x.IsActive &&
                    !x.IsDelete &&
                    !x.IsCancel &&
                    x.EffectiveStartDate <= now &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= now))
                .Select(x => new { x.WorkforceProfileId, x.ManagerWorkforceProfileId })
                .ToListAsync(cancellationToken);

            var hasManager = activeEdges.Select(x => x.WorkforceProfileId).ToHashSet();
            var directReports = new Dictionary<Guid, List<Guid>>();
            foreach (var edge in activeEdges)
            {
                if (!activeProfileIds.Contains(edge.WorkforceProfileId))
                {
                    continue;
                }

                if (!directReports.TryGetValue(edge.ManagerWorkforceProfileId, out var list))
                {
                    list = new List<Guid>();
                    directReports[edge.ManagerWorkforceProfileId] = list;
                }

                list.Add(edge.WorkforceProfileId);
            }

            Guid? bestCandidate = null;
            var bestSubordinateCount = 0;
            var isTie = false;

            foreach (var candidate in activeProfileIds)
            {
                if (hasManager.Contains(candidate))
                {
                    continue;
                }

                var visited = new HashSet<Guid> { candidate };
                var queue = new Queue<Guid>();
                queue.Enqueue(candidate);

                while (queue.Count > 0)
                {
                    var current = queue.Dequeue();
                    if (!directReports.TryGetValue(current, out var reports))
                    {
                        continue;
                    }

                    foreach (var subordinate in reports)
                    {
                        if (visited.Add(subordinate))
                        {
                            queue.Enqueue(subordinate);
                        }
                    }
                }

                var subordinateCount = visited.Count - 1;
                if (subordinateCount <= 0)
                {
                    continue;
                }

                if (subordinateCount > bestSubordinateCount)
                {
                    bestSubordinateCount = subordinateCount;
                    bestCandidate = candidate;
                    isTie = false;
                }
                else if (subordinateCount == bestSubordinateCount)
                {
                    isTie = true;
                }
            }

            return !isTie && bestCandidate.HasValue
                ? new HashSet<Guid> { bestCandidate.Value }
                : new HashSet<Guid>();
        }

        private static WorkforceDataReadinessItemStatusResponse EvaluateManager(
            Guid workforceProfileId,
            List<ManagerFacts>? managers,
            IReadOnlyDictionary<Guid, string> activeManagerNames,
            IReadOnlyDictionary<Guid, string> allManagerNames,
            HashSet<Guid> managersWithAccount,
            HashSet<Guid> topLeaderProfileIds)
        {
            if (managers == null || managers.Count == 0)
            {
                if (topLeaderProfileIds.Contains(workforceProfileId))
                {
                    return Item(I.Manager, S.NotApplicable, "Tidak berlaku",
                        "Pimpinan tertinggi; pengajuannya disetujui di luar atasan langsung.");
                }

                return Item(I.Manager, S.Missing, "Belum ada",
                    "Cuti, koreksi presensi, dan tukar shift akan ditolak sampai atasan diisi.",
                    shortLabel: "Atasan");
            }

            // Penyetuju dipilih seperti WorkflowService: relasi berwenang menyetujui, utama dulu, lalu yang terbaru.
            var approver = managers.FirstOrDefault(x => x.CanApproveRequests);
            if (approver == null)
            {
                var first = managers[0];
                return Item(I.Manager, S.Missing, "Tanpa wewenang",
                    $"Relasi atasan ke {allManagerNames.GetValueOrDefault(first.ManagerWorkforceProfileId, "-")} tidak diberi wewenang menyetujui, sehingga pengajuan tetap ditolak.",
                    first.Id, "Atasan tanpa wewenang");
            }

            if (!activeManagerNames.TryGetValue(approver.ManagerWorkforceProfileId, out var managerName))
            {
                return Item(I.Manager, S.Missing, "Atasan nonaktif",
                    $"Profil atasan {allManagerNames.GetValueOrDefault(approver.ManagerWorkforceProfileId, "-")} sudah tidak aktif.",
                    approver.Id, "Atasan nonaktif");
            }

            if (!managersWithAccount.Contains(approver.ManagerWorkforceProfileId))
            {
                return Item(I.Manager, S.Missing, "Atasan tanpa akun",
                    $"Atasan {managerName} belum punya akun login aktif, sehingga tidak bisa menyetujui pengajuan.",
                    approver.Id, "Atasan tanpa akun");
            }

            return Item(I.Manager, S.Complete, "Ada", managerName, approver.Id);
        }

        private static WorkforceDataReadinessItemStatusResponse EvaluateJoinDate(DateOnly? joinDate, int? serviceMonths)
        {
            if (!joinDate.HasValue || !serviceMonths.HasValue)
            {
                return Item(I.JoinDate, S.Missing, "Belum diisi",
                    "Masa kerja, hak cuti, dan usia pensiun tidak dapat dihitung.", shortLabel: "TMT");
            }

            return Item(I.JoinDate, S.Complete, FormatDate(joinDate.Value), $"Masa kerja {FormatServiceMonths(serviceMonths.Value)}");
        }

        private static WorkforceDataReadinessItemStatusResponse EvaluateContract(List<ContractFacts>? contracts, DateTime todayUtc)
        {
            if (contracts == null || contracts.Count == 0)
            {
                return Item(I.Contract, S.Missing, "Belum ada",
                    "Tidak ada kontrak/SK yang berlaku; pengingat habis kontrak tidak berjalan.", shortLabel: "Kontrak");
            }

            var running = contracts.FirstOrDefault(x =>
                x.StartDate.Date <= todayUtc && (!x.EndDate.HasValue || x.EndDate.Value.Date >= todayUtc));
            if (running != null)
            {
                if (!running.EndDate.HasValue)
                {
                    return Item(I.Contract, S.Complete, "Berlaku", $"{running.ContractNumber} · tanpa batas waktu", running.Id);
                }

                var end = DateOnly.FromDateTime(running.EndDate.Value);
                var daysLeft = (running.EndDate.Value.Date - todayUtc).Days;
                return daysLeft <= ContractRenewalBuckets.ExpiringWindowDays
                    ? Item(I.Contract, S.Partial, "Segera berakhir",
                        $"{running.ContractNumber} berakhir {FormatDate(end)} ({daysLeft} hari lagi).",
                        running.Id, $"Kontrak berakhir {FormatDate(end)}")
                    : Item(I.Contract, S.Complete, "Berlaku", $"{running.ContractNumber} · s.d. {FormatDate(end)}", running.Id);
            }

            var upcoming = contracts.FirstOrDefault(x => x.StartDate.Date > todayUtc);
            if (upcoming != null)
            {
                var start = DateOnly.FromDateTime(upcoming.StartDate);
                return Item(I.Contract, S.Partial, "Belum mulai",
                    $"{upcoming.ContractNumber} baru berlaku mulai {FormatDate(start)}.",
                    upcoming.Id, $"Kontrak mulai {FormatDate(start)}");
            }

            var last = contracts.Where(x => x.EndDate.HasValue).OrderByDescending(x => x.EndDate).FirstOrDefault() ?? contracts[0];
            return Item(I.Contract, S.Missing, "Berakhir",
                last.EndDate.HasValue
                    ? $"Kontrak terakhir {last.ContractNumber} berakhir {FormatDate(DateOnly.FromDateTime(last.EndDate.Value))}."
                    : "Kontrak terakhir tidak berlaku lagi.",
                last.Id, "Kontrak berakhir");
        }

        private static WorkforceDataReadinessItemStatusResponse EvaluateSchedule(
            string? fixedScheduleName,
            (DateOnly First, DateOnly Last)? range,
            DateOnly today)
        {
            if (fixedScheduleName != null)
            {
                return Item(I.Schedule, S.Complete, "Jadwal tetap", fixedScheduleName);
            }

            if (range == null)
            {
                return Item(I.Schedule, S.Missing, "Belum ada",
                    "Jadwal Saya kosong, cuti hari kerja ditolak, dan presensi tidak bisa menilai telat/alpa.",
                    shortLabel: "Jadwal");
            }

            var (first, last) = range.Value;
            if (first > today)
            {
                return Item(I.Schedule, S.Partial, "Belum mulai",
                    $"Roster terbit baru mulai {FormatDate(first)} s.d. {FormatDate(last)}; hari ini belum ada jadwal.",
                    shortLabel: $"Jadwal mulai {FormatDate(first)}");
            }

            return last < today.AddDays(ScheduleWarningDays)
                ? Item(I.Schedule, S.Partial, "Segera habis",
                    $"Roster terbit hanya s.d. {FormatDate(last)}; susun roster periode berikutnya.",
                    shortLabel: $"Jadwal habis {FormatDate(last)}")
                : Item(I.Schedule, S.Complete, "Roster", $"Terbit s.d. {FormatDate(last)}");
        }

        private static WorkforceDataReadinessItemStatusResponse EvaluateLeaveBalance(
            DateOnly? joinDate,
            int? serviceMonths,
            decimal? availableDays,
            int minimumServiceMonths,
            int year)
        {
            if (availableDays.HasValue)
            {
                return Item(I.LeaveBalance, S.Complete, "Ada", $"Sisa {availableDays.Value.ToString("0.##", CultureInfo.InvariantCulture)} hari", year: year);
            }

            if (!joinDate.HasValue || !serviceMonths.HasValue)
            {
                return Item(I.LeaveBalance, S.Missing, "Tidak dapat dinilai",
                    "TMT belum diisi, sehingga hak cuti tidak dapat dihitung.", shortLabel: $"Saldo cuti {year}", year: year);
            }

            if (serviceMonths.Value < minimumServiceMonths)
            {
                var eligibleDate = joinDate.Value.AddMonths(minimumServiceMonths);
                return Item(I.LeaveBalance, S.NotApplicable, "Belum berhak",
                    $"Masa kerja {FormatServiceMonths(serviceMonths.Value)}; berhak mulai {FormatDate(eligibleDate)}.", year: year);
            }

            return Item(I.LeaveBalance, S.Missing, "Belum dibuka",
                $"Masa kerja sudah memenuhi syarat, tetapi saldo {year} belum dibuat. Buka Periode Hak Cuti {year}; tanpa saldo, pengajuan cuti ditolak.",
                shortLabel: $"Saldo cuti {year}", year: year);
        }

        private static WorkforceDataReadinessItemStatusResponse EvaluateLicense(
            List<RequirementFacts> requirements,
            Guid positionId,
            Guid? professionId,
            List<LicenseFacts>? licenses,
            IReadOnlyDictionary<Guid, string> licenseTypeNames,
            DateOnly today)
        {
            if (requirements.Count == 0)
            {
                return Item(I.License, S.NotApplicable, "Tidak wajib", "Aturan STR/SIP per jabatan belum diatur.");
            }

            var requiredTypes = requirements
                .Where(x => x.PositionId == positionId || (professionId.HasValue && x.ProfessionId == professionId.Value))
                .Select(x => x.LicenseTypeId)
                .Distinct()
                .ToList();
            if (requiredTypes.Count == 0)
            {
                return Item(I.License, S.NotApplicable, "Tidak wajib", "Jabatan/profesi ini tidak mewajibkan STR/SIP.");
            }

            var missing = new List<string>();
            var expiringDates = new List<DateOnly>();
            var validUntil = new List<DateOnly>();
            foreach (var typeId in requiredTypes)
            {
                var name = licenseTypeNames.GetValueOrDefault(typeId, "Izin praktik");
                var valid = (licenses ?? new List<LicenseFacts>())
                    .Where(x => x.LicenseTypeId == typeId && (x.IsLifetime || DateOnly.FromDateTime(x.ExpiredDate) >= today))
                    .OrderByDescending(x => x.IsLifetime)
                    .ThenByDescending(x => x.ExpiredDate)
                    .FirstOrDefault();
                if (valid == null)
                {
                    missing.Add(name);
                    continue;
                }

                if (!valid.IsLifetime)
                {
                    var expiry = DateOnly.FromDateTime(valid.ExpiredDate);
                    validUntil.Add(expiry);
                    if (expiry < today.AddDays(LicenseWarningDays))
                    {
                        expiringDates.Add(expiry);
                    }
                }
            }

            if (missing.Count > 0)
            {
                return Item(I.License, S.Missing, "Belum ada / kedaluwarsa",
                    $"Belum ada izin berlaku: {string.Join(", ", missing)}.", shortLabel: "STR/SIP");
            }

            if (expiringDates.Count > 0)
            {
                var soonest = expiringDates.Min();
                return Item(I.License, S.Partial, "Segera habis",
                    $"Izin praktik berakhir {FormatDate(soonest)}; ajukan perpanjangan.", shortLabel: $"STR/SIP habis {FormatDate(soonest)}");
            }

            return Item(I.License, S.Complete, "Berlaku",
                validUntil.Count == 0 ? "Seumur hidup" : $"Berlaku s.d. {FormatDate(validUntil.Min())}");
        }

        private static WorkforceDataReadinessItemStatusResponse EvaluatePayroll(
            PayrollHrdSalary? salary,
            PayrollHrdBank? bank,
            bool hasTaxProfile)
        {
            var hrd = PayrollReadinessEvaluator.AssessHrd(salary, bank);
            var issues = new List<string>(hrd.Issues);
            if (!hasTaxProfile)
            {
                issues.Add("Profil pajak (NPWP, status PTKP, metode) belum diisi di HRD.");
            }

            return issues.Count == 0
                ? Item(I.Payroll, S.Complete, "Siap", "Penetapan gaji, rekening payroll, dan profil pajak lengkap.")
                : Item(I.Payroll, S.Missing, "Belum siap", string.Join(" ", issues), shortLabel: "Data gaji");
        }

        // =============================================================================================
        // Pengaturan sekali isi
        // =============================================================================================

        private async Task<List<WorkforceDataReadinessSetupItemResponse>> BuildSetupItemsAsync(
            bool includePayroll,
            Evaluation evaluation,
            Clock clock,
            CancellationToken cancellationToken)
        {
            var today = clock.Today;
            var year = today.Year;
            var isDecember = today.Month == 12;
            var items = new List<WorkforceDataReadinessSetupItemResponse>();

            // Kalender kerja dan hari libur.
            var years = isDecember ? new[] { year, year + 1 } : new[] { year };
            var calendars = await _dbContext.Set<MstWorkCalendar>().AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete && years.Contains(x.CalendarYear))
                .Select(x => new { x.Id, x.CalendarYear })
                .ToListAsync(cancellationToken);
            var calendarIds = calendars.Select(x => x.Id).ToList();
            var holidayCounts = (await _dbContext.Set<MstHoliday>().AsNoTracking()
                    .Where(x => calendarIds.Contains(x.WorkCalendarId) && x.IsActive && !x.IsDelete)
                    .Select(x => x.WorkCalendarId)
                    .ToListAsync(cancellationToken))
                .GroupBy(x => x)
                .ToDictionary(g => g.Key, g => g.Count());
            var calendarParts = new List<string>();
            var calendarReady = true;
            foreach (var y in years)
            {
                var ids = calendars.Where(x => x.CalendarYear == y).Select(x => x.Id).ToList();
                var holidays = ids.Sum(id => holidayCounts.GetValueOrDefault(id));
                if (ids.Count == 0)
                {
                    calendarReady = false;
                    calendarParts.Add($"Kalender {y} belum dibuat");
                }
                else if (holidays == 0)
                {
                    calendarReady = false;
                    calendarParts.Add($"Kalender {y} belum berisi hari libur");
                }
                else
                {
                    calendarParts.Add($"{y}: {holidays} hari libur");
                }
            }

            items.Add(Setup(U.Calendar, "Kalender kerja & hari libur", calendarReady, string.Join("; ", calendarParts), WorkforceDataReadinessSetupActions.Link));

            var locationCount = await _dbContext.Set<MstAttendanceLocation>().AsNoTracking()
                .CountAsync(x => x.IsActive && !x.IsDelete && x.AllowMobileAttendance, cancellationToken);
            items.Add(Setup(U.AttendanceLocation, "Lokasi absensi", locationCount > 0,
                locationCount > 0 ? $"{locationCount} titik untuk absen ponsel" : "Belum ada titik absensi untuk absen ponsel",
                null));

            var hasAttendanceSetting = await _dbContext.Set<HrdAttendanceSetting>().AsNoTracking()
                .AnyAsync(x => x.IsActive && !x.IsDelete, cancellationToken);
            items.Add(Setup(U.AttendanceSetting, "Pengaturan presensi", hasAttendanceSetting,
                hasAttendanceSetting ? "Toleransi telat dan jendela pindai sudah diatur" : "Belum ada pengaturan presensi",
                WorkforceDataReadinessSetupActions.Link));

            var shiftCount = await _dbContext.Set<MstShift>().AsNoTracking()
                .CountAsync(x => x.IsActive && !x.IsDelete, cancellationToken);
            items.Add(Setup(U.Shift, "Jenis shift", shiftCount > 0,
                shiftCount > 0 ? $"{shiftCount} jenis shift aktif" : "Belum ada jenis shift", WorkforceDataReadinessSetupActions.Link));

            items.Add(Setup(U.LeavePolicy, "Jenis & kebijakan cuti", evaluation.HasAnnualLeavePolicy,
                evaluation.HasAnnualLeavePolicy
                    ? $"Kebijakan hak cuti tahunan aktif; syarat masa kerja {evaluation.MinimumServiceMonths} bulan"
                    : "Belum ada kebijakan hak cuti tahunan (AnnualGrant, tahun kalender)",
                WorkforceDataReadinessSetupActions.Link));

            var periodYears = (await _dbContext.Set<TrxLeaveEntitlementPeriod>().AsNoTracking()
                    .Where(x =>
                        x.IsActive &&
                        !x.IsDelete &&
                        (x.PeriodYear == year || x.PeriodYear == year + 1) &&
                        x.PeriodStatus != LeaveValueConstants.PeriodStatus.Cancelled)
                    .Select(x => x.PeriodYear)
                    .ToListAsync(cancellationToken))
                .ToHashSet();
            items.Add(LeavePeriodSetup(U.LeavePeriodCurrent, year, periodYears.Contains(year)));
            if (isDecember)
            {
                items.Add(LeavePeriodSetup(U.LeavePeriodNext, year + 1, periodYears.Contains(year + 1)));
            }

            var overtimePolicyCount = await _dbContext.Set<MstOvertimePolicy>().AsNoTracking()
                .CountAsync(x => x.IsActive && !x.IsDelete, cancellationToken);
            items.Add(Setup(U.OvertimePolicy, "Kebijakan lembur", overtimePolicyCount > 0,
                overtimePolicyCount > 0
                    ? $"{overtimePolicyCount} kebijakan lembur aktif"
                    : "Belum ada kebijakan lembur; pengajuan lembur akan ditolak",
                WorkforceDataReadinessSetupActions.Link));

            // Workflow pengajuan pegawai: aturan pemilihan definisi di WorkflowService (aktif, status Active, berlaku hari ini).
            var todayStart = today.ToDateTime(TimeOnly.MinValue);
            var requestTypes = EmployeeRequestWorkflows.Select(x => x.RequestType).ToList();
            var activeTypes = (await (
                    from d in _dbContext.Set<MstWorkflowDefinition>().AsNoTracking()
                    where d.IsActive && !d.IsDelete && d.WorkflowStatus == "Active" &&
                          requestTypes.Contains(d.RequestType) &&
                          (!d.EffectiveStartDate.HasValue || d.EffectiveStartDate.Value <= todayStart) &&
                          (!d.EffectiveEndDate.HasValue || d.EffectiveEndDate.Value >= todayStart) &&
                          _dbContext.Set<MstWorkflowStep>().Any(s => s.WorkflowDefinitionId == d.Id && s.IsActive && !s.IsDelete)
                    select d.RequestType)
                    .ToListAsync(cancellationToken))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var missingWorkflows = EmployeeRequestWorkflows.Where(x => !activeTypes.Contains(x.RequestType)).Select(x => x.Label).ToList();
            var workflowCount = EmployeeRequestWorkflows.Count - missingWorkflows.Count;
            items.Add(Setup(U.Workflows, "Workflow pengajuan pegawai", missingWorkflows.Count == 0,
                missingWorkflows.Count == 0
                    ? $"{workflowCount}/{EmployeeRequestWorkflows.Count} jenis pengajuan punya alur persetujuan"
                    : $"{workflowCount}/{EmployeeRequestWorkflows.Count}; belum ada: {string.Join(", ", missingWorkflows)}",
                WorkforceDataReadinessSetupActions.Link));

            items.Add(Setup(U.LicenseRules, "Aturan STR/SIP per jabatan", evaluation.LicenseRuleCount > 0,
                evaluation.LicenseRuleCount > 0
                    ? $"{evaluation.LicenseRuleCount} aturan izin praktik wajib"
                    : "Belum diatur; sistem belum tahu jabatan mana yang wajib STR/SIP",
                WorkforceDataReadinessSetupActions.Link));

            if (includePayroll)
            {
                var availability = await _policyResolver.GetAvailabilityAsync(clock.TodayUtc, cancellationToken);
                items.Add(Setup(U.TaxPolicy, "Kebijakan tarif PPh berlaku", availability.TaxApproved,
                    availability.TaxApproved
                        ? $"Versi {availability.TaxVersion} berlaku"
                        : "Belum ada kebijakan tarif PPh yang berlaku; PPh tidak dapat dihitung",
                    WorkforceDataReadinessSetupActions.Link, isPayroll: true));

                var hasPayrollPeriod = await _dbContext.Set<MstPayrollPeriod>().AsNoTracking()
                    .AnyAsync(x =>
                        x.IsActive &&
                        !x.IsDelete &&
                        x.StartDate.Date <= clock.TodayUtc &&
                        x.EndDate.Date >= clock.TodayUtc,
                        cancellationToken);
                items.Add(Setup(U.PayrollPeriod, $"Periode payroll {MonthName(today.Month)} {year}", hasPayrollPeriod,
                    hasPayrollPeriod ? "Periode payroll bulan ini sudah dibuat" : "Periode payroll bulan ini belum dibuat",
                    WorkforceDataReadinessSetupActions.Link, isPayroll: true));
            }

            return items;
        }

        private async Task<AnnualLeaveFacts> LoadAnnualLeaveFactsAsync(DateOnly today, CancellationToken cancellationToken)
        {
            var asOf = today.ToDateTime(TimeOnly.MinValue);
            var policies = await _dbContext.Set<MstLeaveEntitlementPolicy>()
                .AsNoTracking()
                .Where(x =>
                    x.IsActive &&
                    !x.IsDelete &&
                    x.EntitlementMethod == LeaveValueConstants.EntitlementMethod.AnnualGrant &&
                    x.PeriodBasis == LeaveValueConstants.PeriodBasis.CalendarYear &&
                    (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= asOf) &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value.Date >= asOf))
                .Join(
                    _dbContext.Set<MstLeavePolicy>().AsNoTracking().Where(p => p.IsActive && !p.IsDelete),
                    e => e.LeavePolicyId,
                    p => p.Id,
                    (e, p) => new
                    {
                        p.LeaveTypeId,
                        EntitlementMinimum = e.MinimumServiceMonths,
                        PolicyMinimum = p.MinimumServiceMonths
                    })
                .ToListAsync(cancellationToken);

            var candidateTypeIds = policies.Select(x => x.LeaveTypeId).Distinct().ToList();
            var leaveTypeIds = await _dbContext.Set<MstLeaveType>()
                .AsNoTracking()
                .Where(x => candidateTypeIds.Contains(x.Id) && x.IsActive && !x.IsDelete && x.IsBalanceDeducted)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            var minimum = policies
                .Where(x => leaveTypeIds.Contains(x.LeaveTypeId))
                .Select(x => Math.Max(x.EntitlementMinimum, x.PolicyMinimum))
                .DefaultIfEmpty(DefaultMinimumServiceMonths)
                .Min();

            return new AnnualLeaveFacts(leaveTypeIds, minimum);
        }

        // =============================================================================================
        // Pembantu
        // =============================================================================================

        private static WorkforceDataReadinessItemStatusResponse Item(
            string code,
            string status,
            string statusLabel,
            string? note,
            Guid? referenceId = null,
            string? shortLabel = null,
            int? year = null) => new()
            {
                Code = code,
                Label = ItemLabel(code, year),
                Status = status,
                StatusLabel = statusLabel,
                Note = note,
                ReferenceId = referenceId,
                ShortLabel = status is S.Missing or S.Partial ? shortLabel ?? ItemLabel(code, year) : null
            };

        private static WorkforceDataReadinessSetupItemResponse Setup(
            string code,
            string label,
            bool isReady,
            string summary,
            string? actionType,
            bool isPayroll = false,
            int? periodYear = null) => new()
            {
                Code = code,
                Label = label,
                IsReady = isReady,
                Summary = summary,
                ActionType = actionType,
                IsPayroll = isPayroll,
                PeriodYear = periodYear
            };

        private static WorkforceDataReadinessSetupItemResponse LeavePeriodSetup(string code, int year, bool isOpen) =>
            Setup(code, $"Periode hak cuti {year}", isOpen,
                isOpen ? $"Periode hak cuti {year} sudah dibuka" : $"Periode hak cuti {year} belum dibuka; pegawai belum punya saldo {year}",
                WorkforceDataReadinessSetupActions.OpenLeavePeriod,
                periodYear: year);

        internal static string ItemLabel(string code, int? year = null) => code switch
        {
            I.Account => "Akun login",
            I.Placement => "Penempatan",
            I.Manager => "Atasan langsung",
            I.JoinDate => "TMT",
            I.Contract => "Kontrak / SK",
            I.Schedule => "Jadwal",
            I.LeaveBalance => year.HasValue ? $"Saldo cuti {year}" : "Saldo cuti",
            I.License => "STR/SIP",
            I.Payroll => "Data gaji",
            _ => code
        };

        private static string FormatDate(DateOnly date) => date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);

        private static string FormatServiceMonths(int months)
        {
            var years = months / 12;
            var rest = months % 12;
            if (years == 0) return $"{rest} bulan";
            return rest == 0 ? $"{years} tahun" : $"{years} tahun {rest} bulan";
        }

        private static readonly string[] MonthNames =
        {
            "Januari", "Februari", "Maret", "April", "Mei", "Juni",
            "Juli", "Agustus", "September", "Oktober", "November", "Desember"
        };

        private static string MonthName(int month) => MonthNames[Math.Clamp(month, 1, 12) - 1];

        private static bool Contains(string? value, string search) =>
            !string.IsNullOrEmpty(value) && value.Contains(search, StringComparison.OrdinalIgnoreCase);

        private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

        private sealed record Clock(DateTime UtcNow, DateTime TodayUtc, DateOnly Today)
        {
            public static Clock From(DateTime? utcNow)
            {
                var now = DateTime.SpecifyKind(utcNow ?? DateTime.UtcNow, DateTimeKind.Utc);
                var local = AppDateTimeHelper.UtcToLocal(now);
                return new Clock(now, now.Date, DateOnly.FromDateTime(local));
            }
        }

        private sealed record EmployeeFacts(
            Guid Id,
            Guid WorkforceProfileId,
            string FullName,
            string? EmployeeNumber,
            string? EmployeeCode,
            DateTime JoinDate,
            Guid? ProfessionId,
            Guid PrimaryDepartmentId,
            Guid PrimaryPositionId);

        private sealed record UserFacts(Guid? WorkforceProfileId, Guid? EmployeeId, bool IsActive, string? Login);

        private sealed record PlacementFacts(
            Guid Id,
            Guid WorkforceProfileId,
            Guid DepartmentId,
            Guid PositionId,
            Guid? HospitalSiteId,
            Guid? OrganizationUnitId,
            DateTime EffectiveStartDate);

        private sealed record ManagerFacts(
            Guid Id,
            Guid WorkforceProfileId,
            Guid ManagerWorkforceProfileId,
            bool IsPrimaryManager,
            bool CanApproveRequests,
            DateTime EffectiveStartDate);

        private sealed record ContractFacts(Guid Id, Guid WorkforceProfileId, string ContractNumber, DateTime StartDate, DateTime? EndDate);

        private sealed record RequirementFacts(Guid? PositionId, Guid? ProfessionId, Guid LicenseTypeId);

        private sealed record LicenseFacts(Guid WorkforceProfileId, Guid LicenseTypeId, DateTime ExpiredDate, bool IsLifetime);

        private sealed record AnnualLeaveFacts(List<Guid> LeaveTypeIds, int MinimumServiceMonths);

        private sealed record EvaluatedRow(WorkforceDataReadinessRowResponse Row, bool IsUnderMinimumService);

        private sealed record Evaluation(
            List<EvaluatedRow> Rows,
            int MinimumServiceMonths,
            bool HasAnnualLeavePolicy,
            int LicenseRuleCount);
    }
}

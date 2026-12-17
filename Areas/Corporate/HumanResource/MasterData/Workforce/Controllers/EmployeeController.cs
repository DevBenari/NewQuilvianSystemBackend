using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.CompetencyAndCredential.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Services;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;
using System.Globalization;
using System.Security.Claims;

using ResponseEmployeePagedResult =
    QuilvianSystemBackend.Responses.PagedResult<
        QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.DTOs.EmployeeResponse>;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/corporate/human-resource/master-data/employees")]
    [AccessController(
        moduleCode: "HUMAN_RESOURCE_MASTER_DATA",
        moduleName: "Human Resource Master Data",
        displayName: "Employee",
        AreaName = "Corporate",
        ControllerName = "Employee",
        Description = "Corporate human resource master data employee",
        SortOrder = 4
    )]
    [Tags("Corporate / Human Resource / Master Data / Employee")]
    public class EmployeeController : ControllerBase
    {
        private const string DefaultUserProfilePhotoPathFallback = "/uploads/default-profile-photos/user.png";
        private const string LogCategory = "Corporate.HumanResource.MasterData";
        private const string HospitalCode = "RSMMC";

        private readonly ApplicationDbContext _dbContext;
        private readonly LoggerService _loggerService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly OrganizationAuthorizationProjectionService _authorizationProjection;
        private readonly IWorkforceIdentityResolverService _identityResolver;
        private readonly IWorkforceLifecycleGuardService _lifecycleGuard;

        public EmployeeController(
            ApplicationDbContext dbContext,
            LoggerService loggerService,
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            OrganizationAuthorizationProjectionService authorizationProjection,
            IWorkforceIdentityResolverService identityResolver,
            IWorkforceLifecycleGuardService lifecycleGuard)
        {
            _dbContext = dbContext;
            _loggerService = loggerService;
            _userManager = userManager;
            _configuration = configuration;
            _authorizationProjection = authorizationProjection;
            _identityResolver = identityResolver;
            _lifecycleGuard = lifecycleGuard;
        }

        private static List<EmployeeDetailTabMetadataResponse> BuildEmployeeDetailTabs()
        {
            return new List<EmployeeDetailTabMetadataResponse>
            {
                new()
                {
                    Key = "organization",
                    Label = "Organization",
                    Icon = "organization",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/organizations",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = true,
                    CanUpdate = true,
                    CanDelete = false,
                    SortOrder = 1
                },
                new()
                {
                    Key = "documents",
                    Label = "Documents",
                    Icon = "document",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/documents",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = true,
                    CanUpdate = true,
                    CanDelete = true,
                    SortOrder = 2
                },
                new()
                {
                    Key = "education",
                    Label = "Education",
                    Icon = "education",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/educations",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = true,
                    CanUpdate = true,
                    CanDelete = true,
                    SortOrder = 3
                },
                new()
                {
                    Key = "training",
                    Label = "Training",
                    Icon = "training",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/training-records",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = true,
                    CanUpdate = true,
                    CanDelete = true,
                    SortOrder = 4
                },
                new()
                {
                    Key = "certification",
                    Label = "Certification",
                    Icon = "certification",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/certifications",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = true,
                    CanUpdate = true,
                    CanDelete = true,
                    SortOrder = 5
                },
                new()
                {
                    Key = "credentialLicense",
                    Label = "Credential License",
                    Icon = "license",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/credential-licenses",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = true,
                    CanUpdate = true,
                    CanDelete = true,
                    SortOrder = 6
                },
                new()
                {
                    Key = "bank",
                    Label = "Bank",
                    Icon = "bank",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/bank-accounts",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = true,
                    CanUpdate = true,
                    CanDelete = true,
                    SortOrder = 7
                },
                new()
                {
                    Key = "transportAllowance",
                    Label = "Transport",
                    Icon = "transport",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/transport-allowance",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = false,
                    CanUpdate = true,
                    CanDelete = false,
                    SortOrder = 8
                },
                new()
                {
                    Key = "payroll",
                    Label = "Payroll",
                    Icon = "payroll",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/payroll-profile",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = false,
                    CanUpdate = true,
                    CanDelete = false,
                    SortOrder = 9
                },
                new()
                {
                    Key = "tax",
                    Label = "Tax",
                    Icon = "tax",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/tax-profile",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = false,
                    CanUpdate = true,
                    CanDelete = false,
                    SortOrder = 10
                },
                new()
                {
                    Key = "insurance",
                    Label = "Insurance",
                    Icon = "insurance",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/insurance-profile",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = false,
                    CanUpdate = true,
                    CanDelete = false,
                    SortOrder = 11
                },
                new()
                {
                    Key = "attendance",
                    Label = "Attendance",
                    Icon = "attendance",
                    Endpoint = "/api/v1/corporate/human-resource/master-data/employees/{employeeId}/attendance",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = false,
                    CanCreate = false,
                    CanUpdate = false,
                    CanDelete = false,
                    SortOrder = 12
                },
                new()
                {
                    Key = "disciplinaryActions",
                    Label = "Disciplinary Actions",
                    Icon = "warning",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/disciplinary-actions",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = true,
                    CanUpdate = true,
                    CanDelete = true,
                    SortOrder = 13
                },
                new()
                {
                    Key = "complianceAlerts",
                    Label = "Compliance Alerts",
                    Icon = "alert",
                    Endpoint = "/api/v1/corporate/human-resource/workforce/compliance-alerts?workforceProfileId={workforceProfileId}",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = false,
                    CanCreate = false,
                    CanUpdate = true,
                    CanDelete = false,
                    SortOrder = 14
                },
                new()
                {
                    Key = "scheduleChangeRequests",
                    Label = "Schedule Change Requests",
                    Icon = "calendar-edit",
                    Endpoint = "/api/v1/corporate/human-resource/workforce-profiles/{workforceProfileId}/schedule-change-requests",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = true,
                    CanUpdate = true,
                    CanDelete = true,
                    SortOrder = 15
                },
                new()
                {
                    Key = "shiftSwapRequests",
                    Label = "Shift Swap Requests",
                    Icon = "swap",
                    Endpoint = "/api/v1/corporate/human-resource/workforce/shift-swap-requests?workforceProfileId={workforceProfileId}",
                    IsVisibleInDetail = true,
                    IsVisibleInUpdate = true,
                    CanCreate = true,
                    CanUpdate = true,
                    CanDelete = true,
                    SortOrder = 16
                }
            }
            .OrderBy(x => x.SortOrder)
            .ToList();
        }

        [HttpGet("filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<EmployeeFilterMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction(
            "Read",
            "Read Employee",
            Description = "Melihat data employee",
            AccessType = AccessTypes.Read,
            SortOrder = 1
        )]
        [AccessPermission("Employee", "Read")]
        public async Task<IActionResult> GetFilterMetadata()
        {
            var result = new EmployeeFilterMetadataResponse
            {
                DefaultFilter = new EmployeeDefaultFilterResponse
                {
                    StartDate = null,
                    EndDate = null,
                    Period = null,
                    DepartmentId = null,
                    PositionId = null,
                    IsActive = null,
                    Search = null,
                    SortBy = "createDateTime",
                    SortDirection = "desc",
                    PageNumber = 1,
                    PageSize = 25
                },
                Periods = BuildCustomPeriodOptions(),
                SortOptions = new List<EmployeeSortOptionResponse>
                {
                    new() { Value = "createDateTime", Label = "Tanggal dibuat" },
                    new() { Value = "employeeCode", Label = "Kode employee" },
                    new() { Value = "employeeNumber", Label = "Nomor employee" },
                    new() { Value = "fullName", Label = "Nama employee" },
                    new() { Value = "departmentName", Label = "Nama department" },
                    new() { Value = "positionName", Label = "Nama position" },
                    new() { Value = "joinDate", Label = "Tanggal bergabung" },
                    new() { Value = "isActive", Label = "Status aktif" }
                },
                SortDirections = new List<string> { "asc", "desc" },
                PageSizeOptions = new List<int> { 10, 25, 50, 100 },
                GenderOptions = BuildEnumOptions<Gender>(),
                ReligionOptions = BuildEnumOptions<Religion>(),
                MaritalStatusOptions = BuildEnumOptions<MaritalStatus>(),
                BloodTypeOptions = BuildEnumOptions<BloodType>(),
                TransportAllowanceModes = new List<string>
                {
                    "None",
                    "FixedMonthly",
                    "DailyAttendance",
                    "NightShift",
                    "MonthlyAndNightShift",
                    "Manual"
                },
                TransportTransactionStatuses = new List<string>
                {
                    "Draft",
                    "Calculated",
                    "Approved",
                    "PostedToPayroll",
                    "Cancelled"
                },
                TransportAllowanceTypes = new List<string>
                {
                    "Regular",
                    "Monthly",
                    "Night",
                    "Adjustment",
                    "Manual"
                },
                QueryParameters = BuildQueryParameterInfo(),
                CreateFields = BuildCreateEmployeeFieldMetadata(),
                UpdateFields = BuildUpdateEmployeeFieldMetadata(),
                DetailTabs = BuildEmployeeDetailTabs()
            };

            await PopulateEmployeeMasterOptionsAsync(result);

            await _loggerService.InfoAsync(
                LogCategory,
                "Employee.GetFilterMetadata",
                "Mengambil metadata filter employee.",
                result
            );

            return Ok(ApiResponse<EmployeeFilterMetadataResponse>.Ok(
                result,
                "Metadata filter employee berhasil diambil."
            ));
        }

        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<EmployeeSummaryResponse>), StatusCodes.Status200OK)]
        [AccessAction(
            "Read",
            "Read Employee",
            Description = "Melihat data employee",
            AccessType = AccessTypes.Read,
            SortOrder = 1
        )]
        [AccessPermission("Employee", "Read")]
        public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
        {
            var employeeQuery = _dbContext.Set<MstEmployee>()
                .AsNoTracking()
                .Where(x => !x.IsDelete);

            // EffectiveStartDate/EffectiveEndDate are mapped to PostgreSQL
            // "timestamp with time zone". AppDateTimeHelper.OperationalDate()
            // intentionally returns the application's calendar date, but that value
            // has DateTimeKind.Unspecified. Npgsql rejects an unspecified DateTime
            // when binding it to a timestamptz parameter, causing this read-only
            // summary endpoint to fail before any aggregate can be returned.
            var operationalDate = DateTime.SpecifyKind(
                AppDateTimeHelper.OperationalDate(),
                DateTimeKind.Utc
            );

            var transportProfileQuery = _dbContext.Set<PrlTransportAllowance>()
                .AsNoTracking()
                .Where(x => !x.IsDelete);

            // PrlTransportAllowance versi Payroll Management tidak lagi menggunakan
            // IsEligible dan IsNightTransportEligible.
            // Eligibility ditentukan dari status profile, periode efektif, dan policy aktif.
            var activeTransportProfileQuery = transportProfileQuery
                .Where(x =>
                    x.IsActive &&
                    x.AllowanceStatus == "Active" &&
                    (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value <= operationalDate) &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= operationalDate));

            var result = new EmployeeSummaryResponse
            {
                TotalEmployee = await employeeQuery.CountAsync(cancellationToken),
                ActiveEmployee = await employeeQuery.CountAsync(x => x.IsActive, cancellationToken),
                InactiveEmployee = await employeeQuery.CountAsync(x => !x.IsActive, cancellationToken),
                EmployeeWithTransportAllowanceProfile = await employeeQuery.CountAsync(x =>
                    x.WorkforceProfileId != Guid.Empty &&
                    transportProfileQuery.Any(t => t.WorkforceProfileId == x.WorkforceProfileId),
                    cancellationToken),
                TransportEligibleEmployee = await employeeQuery.CountAsync(x =>
                    x.WorkforceProfileId != Guid.Empty &&
                    activeTransportProfileQuery.Any(t =>
                        t.WorkforceProfileId == x.WorkforceProfileId &&
                        (
                            t.TransportAllowancePolicyId.HasValue ||
                            t.MonthlyAmount > 0 ||
                            t.PerAttendanceAmount > 0 ||
                            t.MaximumMonthlyAmount > 0
                        )),
                    cancellationToken),
                NightTransportEligibleEmployee = await employeeQuery.CountAsync(x =>
                    x.WorkforceProfileId != Guid.Empty &&
                    activeTransportProfileQuery.Any(t =>
                        t.WorkforceProfileId == x.WorkforceProfileId &&
                        t.TransportAllowancePolicy != null &&
                        t.TransportAllowancePolicy.IsActive &&
                        !t.TransportAllowancePolicy.IsDelete &&
                        (
                            t.TransportAllowancePolicy.CalculationMethod == "NightShift" ||
                            (t.TransportAllowancePolicy.PolicyCode ?? "").ToLower().Contains("night") ||
                            (t.TransportAllowancePolicy.PolicyName ?? "").ToLower().Contains("night")
                        )),
                    cancellationToken)
            };

            await _loggerService.InfoAsync(
                LogCategory,
                "Employee.GetSummary",
                "Mengambil ringkasan data employee.",
                result
            );

            return Ok(ApiResponse<EmployeeSummaryResponse>.Ok(
                result,
                "Ringkasan employee berhasil diambil."
            ));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<ResponseEmployeePagedResult>), StatusCodes.Status200OK)]
        [AccessAction(
            "Read",
            "Read Employee",
            Description = "Melihat data employee",
            AccessType = AccessTypes.Read,
            SortOrder = 1
        )]
        [AccessPermission("Employee", "Read")]
        public async Task<IActionResult> GetEmployees(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] string? period,
            [FromQuery] Guid? departmentId,
            [FromQuery] Guid? positionId,
            [FromQuery] bool? isActive,
            [FromQuery] string? search,
            [FromQuery] string? sortBy = "createDateTime",
            [FromQuery] string? sortDirection = "desc",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 25)
        {
            var paging = NormalizePaging(pageNumber, pageSize);
            pageNumber = paging.PageNumber;
            pageSize = paging.PageSize;

            var dateRange = ResolveDateRange(startDate, endDate, period);

            if (!dateRange.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    dateRange.ErrorMessage ?? "Filter tanggal tidak valid."
                ));
            }

            var query = _dbContext.Set<MstEmployee>()
                .AsNoTracking()
                .Where(x => !x.IsDelete);

            if (dateRange.Start.HasValue)
            {
                query = query.Where(x => x.CreateDateTime >= dateRange.Start.Value);
            }

            if (dateRange.EndExclusive.HasValue)
            {
                query = query.Where(x => x.CreateDateTime < dateRange.EndExclusive.Value);
            }

            if (departmentId.HasValue && departmentId.Value != Guid.Empty)
            {
                query = query.Where(x => x.PrimaryDepartmentId == departmentId.Value);
            }

            if (positionId.HasValue && positionId.Value != Guid.Empty)
            {
                query = query.Where(x => x.PrimaryPositionId == positionId.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(x => x.IsActive == isActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();

                query = query.Where(x =>
                    x.EmployeeCode.ToLower().Contains(keyword) ||
                    x.EmployeeNumber.ToLower().Contains(keyword) ||
                    x.FullName.ToLower().Contains(keyword) ||
                    x.NickName != null && x.NickName.ToLower().Contains(keyword) ||
                    x.PhoneNumber != null && x.PhoneNumber.ToLower().Contains(keyword) ||
                    x.WhatsAppNumber != null && x.WhatsAppNumber.ToLower().Contains(keyword) ||
                    x.Email != null && x.Email.ToLower().Contains(keyword) ||
                    x.IdentityNumber != null && x.IdentityNumber.ToLower().Contains(keyword) ||
                    x.PrimaryDepartment != null && x.PrimaryDepartment.DepartmentCode.ToLower().Contains(keyword) ||
                    x.PrimaryDepartment != null && x.PrimaryDepartment.DepartmentName.ToLower().Contains(keyword) ||
                    x.PrimaryPosition != null && x.PrimaryPosition.PositionCode.ToLower().Contains(keyword) ||
                    x.PrimaryPosition != null && x.PrimaryPosition.PositionName.ToLower().Contains(keyword));
            }

            var totalData = await query.CountAsync();
            var defaultEmployeeProfilePhotoPath = GetDefaultUserProfilePhotoPath();

            var items = await ApplyEmployeeSorting(query, sortBy, sortDirection)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new EmployeeResponse
                {
                    Id = x.Id,
                    WorkforceProfileId = x.WorkforceProfileId,
                    EmployeeCode = x.EmployeeCode,
                    EmployeeNumber = x.EmployeeNumber,
                    FullName = x.FullName,
                    NickName = x.NickName,
                    Gender = x.Gender,
                    PhoneNumber = x.PhoneNumber,
                    WhatsAppNumber = x.WhatsAppNumber,
                    Email = x.Email,
                    ProfilePhotoPath = _dbContext.Users
                        .Where(u =>
                            u.EmployeeId == x.Id &&
                            u.UserType == UserType.Employee)
                        .OrderByDescending(u => u.IsActive)
                        .ThenByDescending(u => u.UpdateDateTime ?? u.CreateDateTime)
                        .Select(u => u.ProfilePhotoPath)
                        .FirstOrDefault() ?? defaultEmployeeProfilePhotoPath,

                    CountryId = x.CountryId,
                    CountryName = x.Country != null ? x.Country.CountryName : null,
                    ProvinceId = x.ProvinceId,
                    ProvinceName = x.Province != null ? x.Province.ProvinceName : null,
                    CityId = x.CityId,
                    CityName = x.City != null ? x.City.CityName : null,
                    DistrictId = x.DistrictId,
                    DistrictName = x.District != null ? x.District.DistrictName : null,
                    PostalCodeId = x.PostalCodeId,
                    PostalCode = x.PostalCode != null ? x.PostalCode.PostalCode : null,
                    VillageName = x.PostalCode != null ? x.PostalCode.VillageName : null,

                    PrimaryDepartmentId = x.PrimaryDepartmentId,
                    PrimaryDepartmentCode = x.PrimaryDepartment != null ? x.PrimaryDepartment.DepartmentCode : string.Empty,
                    PrimaryDepartmentName = x.PrimaryDepartment != null ? x.PrimaryDepartment.DepartmentName : string.Empty,
                    PrimaryPositionId = x.PrimaryPositionId,
                    PrimaryPositionCode = x.PrimaryPosition != null ? x.PrimaryPosition.PositionCode : string.Empty,
                    PrimaryPositionName = x.PrimaryPosition != null ? x.PrimaryPosition.PositionName : string.Empty,

                    WorkforceTypeId = x.WorkforceTypeId,
                    WorkforceTypeCode = x.WorkforceType != null ? x.WorkforceType.WorkforceTypeCode : string.Empty,
                    WorkforceTypeName = x.WorkforceType != null ? x.WorkforceType.WorkforceTypeName : string.Empty,
                    EmployeeCategoryId = x.EmployeeCategoryId,
                    EmployeeCategoryCode = x.EmployeeCategory != null ? x.EmployeeCategory.EmployeeCategoryCode : string.Empty,
                    EmployeeCategoryName = x.EmployeeCategory != null ? x.EmployeeCategory.EmployeeCategoryName : string.Empty,
                    EmploymentTypeId = x.EmploymentTypeId,
                    EmploymentTypeCode = x.EmploymentType != null ? x.EmploymentType.EmploymentTypeCode : string.Empty,
                    EmploymentTypeName = x.EmploymentType != null ? x.EmploymentType.EmploymentTypeName : string.Empty,
                    EmploymentStatusId = x.EmploymentStatusId,
                    EmploymentStatusCode = x.EmploymentStatus != null ? x.EmploymentStatus.EmploymentStatusCode : string.Empty,
                    EmploymentStatusName = x.EmploymentStatus != null ? x.EmploymentStatus.EmploymentStatusName : string.Empty,
                    ContractTypeId = x.ContractTypeId,
                    ContractTypeCode = x.ContractType != null ? x.ContractType.ContractTypeCode : null,
                    ContractTypeName = x.ContractType != null ? x.ContractType.ContractTypeName : null,
                    WorkerSourceId = x.WorkerSourceId,
                    WorkerSourceCode = x.WorkerSource != null ? x.WorkerSource.WorkerSourceCode : null,
                    WorkerSourceName = x.WorkerSource != null ? x.WorkerSource.WorkerSourceName : null,
                    ProfessionId = x.ProfessionId,
                    ProfessionCode = x.Profession != null ? x.Profession.ProfessionCode : null,
                    ProfessionName = x.Profession != null ? x.Profession.ProfessionName : null,
                    JobFamilyId = x.JobFamilyId,
                    JobFamilyCode = x.JobFamily != null ? x.JobFamily.JobFamilyCode : null,
                    JobFamilyName = x.JobFamily != null ? x.JobFamily.JobFamilyName : null,
                    GradeLevel = x.GradeLevel,
                    WorkLocation = x.WorkLocation,
                    JoinDate = x.JoinDate,
                    ContractEndDate = x.ContractEndDate,
                    ResignDate = x.ResignDate,
                    HasUserAccount = _dbContext.Users.Any(u =>
                        u.EmployeeId == x.Id &&
                        u.UserType == UserType.Employee),
                    HasTransportAllowanceProfile = x.WorkforceProfileId != Guid.Empty &&
                        _dbContext.Set<PrlTransportAllowance>()
                            .Any(t =>
                                t.WorkforceProfileId == x.WorkforceProfileId &&
                                !t.IsDelete),
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime,
                    CreateBy = x.CreateBy != Guid.Empty ? x.CreateBy : null,
                    CreateByName = x.CreateBy != Guid.Empty
                        ? _dbContext.Users
                            .Where(u => u.Id == x.CreateBy)
                            .Select(u =>
                                u.DisplayName ??
                                u.UserName ??
                                u.Email ??
                                u.UserCode)
                            .FirstOrDefault()
                        : null
                })
                .ToListAsync();

            foreach (var item in items)
            {
                EnrichEmployeePhotoFields(item);
            }

            var result = new ResponseEmployeePagedResult
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };

            await _loggerService.InfoAsync(
                LogCategory,
                "Employee.GetEmployees",
                "Mengambil data employee.",
                new
                {
                    startDate,
                    endDate,
                    period,
                    AppliedStartDate = dateRange.Start,
                    AppliedEndExclusive = dateRange.EndExclusive,
                    departmentId,
                    positionId,
                    isActive,
                    search,
                    sortBy,
                    sortDirection,
                    pageNumber,
                    pageSize,
                    totalData
                }
            );

            return Ok(ApiResponse<ResponseEmployeePagedResult>.Ok(
                result,
                "Data employee berhasil diambil."
            ));
        }

        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<EmployeeOptionResponse>>), StatusCodes.Status200OK)]
        [AccessAction(
            "Read",
            "Read Employee",
            Description = "Melihat pilihan employee",
            AccessType = AccessTypes.Read,
            SortOrder = 1
        )]
        [AccessPermission("Employee", "Read")]
        public async Task<IActionResult> GetEmployeeOptions(
            [FromQuery] Guid? departmentId,
            [FromQuery] Guid? positionId,
            [FromQuery] bool onlyActive = true,
            [FromQuery] string? search = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 25)
        {
            var paging = NormalizePaging(pageNumber, pageSize);
            pageNumber = paging.PageNumber;
            pageSize = paging.PageSize;

            var query = _dbContext.Set<MstEmployee>()
                .AsNoTracking()
                .Where(x => !x.IsDelete);

            if (onlyActive)
            {
                query = query.Where(x => x.IsActive);
            }

            if (departmentId.HasValue && departmentId.Value != Guid.Empty)
            {
                query = query.Where(x => x.PrimaryDepartmentId == departmentId.Value);
            }

            if (positionId.HasValue && positionId.Value != Guid.Empty)
            {
                query = query.Where(x => x.PrimaryPositionId == positionId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();

                query = query.Where(x =>
                    x.EmployeeCode.ToLower().Contains(keyword) ||
                    x.EmployeeNumber.ToLower().Contains(keyword) ||
                    x.FullName.ToLower().Contains(keyword) ||
                    x.PrimaryDepartment != null && x.PrimaryDepartment.DepartmentName.ToLower().Contains(keyword) ||
                    x.PrimaryPosition != null && x.PrimaryPosition.PositionName.ToLower().Contains(keyword));
            }

            var totalData = await query.CountAsync();
            var defaultEmployeeProfilePhotoPath = GetDefaultUserProfilePhotoPath();

            var items = await query
                .OrderBy(x => x.FullName)
                .ThenBy(x => x.EmployeeCode)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new EmployeeOptionResponse
                {
                    Id = x.Id,
                    WorkforceProfileId = x.WorkforceProfileId,
                    EmployeeCode = x.EmployeeCode,
                    EmployeeNumber = x.EmployeeNumber,
                    FullName = x.FullName,
                    ProfilePhotoPath = _dbContext.Users
                        .Where(u =>
                            u.EmployeeId == x.Id &&
                            u.UserType == UserType.Employee)
                        .OrderByDescending(u => u.IsActive)
                        .ThenByDescending(u => u.UpdateDateTime ?? u.CreateDateTime)
                        .Select(u => u.ProfilePhotoPath)
                        .FirstOrDefault() ?? defaultEmployeeProfilePhotoPath,
                    PrimaryDepartmentId = x.PrimaryDepartmentId,
                    PrimaryDepartmentName = x.PrimaryDepartment != null ? x.PrimaryDepartment.DepartmentName : string.Empty,
                    PrimaryPositionId = x.PrimaryPositionId,
                    PrimaryPositionName = x.PrimaryPosition != null ? x.PrimaryPosition.PositionName : string.Empty
                })
                .ToListAsync();

            foreach (var item in items)
            {
                EnrichEmployeePhotoFields(item);
            }

            var result = new PagedResult<EmployeeOptionResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };

            return Ok(ApiResponse<PagedResult<EmployeeOptionResponse>>.Ok(
                result,
                "Data pilihan employee berhasil diambil."
            ));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<EmployeeDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction(
            "Read",
            "Read Employee",
            Description = "Melihat data employee",
            AccessType = AccessTypes.Read,
            SortOrder = 1
        )]
        [AccessPermission("Employee", "Read")]
        public async Task<IActionResult> GetEmployeeById(Guid id)
        {
            var defaultEmployeeProfilePhotoPath = GetDefaultUserProfilePhotoPath();

            var data = await _dbContext.Set<MstEmployee>()
                .AsNoTracking()
                .Where(x => x.Id == id && !x.IsDelete)
                .Select(x => new EmployeeDetailResponse
                {
                    Id = x.Id,
                    WorkforceProfileId = x.WorkforceProfileId,
                    EmployeeCode = x.EmployeeCode,
                    EmployeeNumber = x.EmployeeNumber,
                    FullName = x.FullName,
                    NickName = x.NickName,
                    Gender = x.Gender,
                    BirthPlace = x.BirthPlace,
                    BirthDate = x.BirthDate,
                    Religion = x.Religion,
                    MaritalStatus = x.MaritalStatus,
                    BloodType = x.BloodType,
                    IdentityType = x.IdentityType,
                    IdentityNumber = x.IdentityNumber,
                    PhoneNumber = x.PhoneNumber,
                    WhatsAppNumber = x.WhatsAppNumber,
                    Email = x.Email,
                    ProfilePhotoPath = _dbContext.Users
                        .Where(u =>
                            u.EmployeeId == x.Id &&
                            u.UserType == UserType.Employee)
                        .OrderByDescending(u => u.IsActive)
                        .ThenByDescending(u => u.UpdateDateTime ?? u.CreateDateTime)
                        .Select(u => u.ProfilePhotoPath)
                        .FirstOrDefault() ?? defaultEmployeeProfilePhotoPath,
                    Address = x.Address,

                    CountryId = x.CountryId,
                    CountryName = x.Country != null ? x.Country.CountryName : null,
                    ProvinceId = x.ProvinceId,
                    ProvinceName = x.Province != null ? x.Province.ProvinceName : null,
                    CityId = x.CityId,
                    CityName = x.City != null ? x.City.CityName : null,
                    DistrictId = x.DistrictId,
                    DistrictName = x.District != null ? x.District.DistrictName : null,
                    PostalCodeId = x.PostalCodeId,
                    PostalCode = x.PostalCode != null ? x.PostalCode.PostalCode : null,
                    VillageName = x.PostalCode != null ? x.PostalCode.VillageName : null,

                    PrimaryDepartmentId = x.PrimaryDepartmentId,
                    PrimaryDepartmentCode = x.PrimaryDepartment != null ? x.PrimaryDepartment.DepartmentCode : string.Empty,
                    PrimaryDepartmentName = x.PrimaryDepartment != null ? x.PrimaryDepartment.DepartmentName : string.Empty,
                    PrimaryPositionId = x.PrimaryPositionId,
                    PrimaryPositionCode = x.PrimaryPosition != null ? x.PrimaryPosition.PositionCode : string.Empty,
                    PrimaryPositionName = x.PrimaryPosition != null ? x.PrimaryPosition.PositionName : string.Empty,

                    WorkforceTypeId = x.WorkforceTypeId,
                    WorkforceTypeCode = x.WorkforceType != null ? x.WorkforceType.WorkforceTypeCode : string.Empty,
                    WorkforceTypeName = x.WorkforceType != null ? x.WorkforceType.WorkforceTypeName : string.Empty,
                    EmployeeCategoryId = x.EmployeeCategoryId,
                    EmployeeCategoryCode = x.EmployeeCategory != null ? x.EmployeeCategory.EmployeeCategoryCode : string.Empty,
                    EmployeeCategoryName = x.EmployeeCategory != null ? x.EmployeeCategory.EmployeeCategoryName : string.Empty,
                    EmploymentTypeId = x.EmploymentTypeId,
                    EmploymentTypeCode = x.EmploymentType != null ? x.EmploymentType.EmploymentTypeCode : string.Empty,
                    EmploymentTypeName = x.EmploymentType != null ? x.EmploymentType.EmploymentTypeName : string.Empty,
                    EmploymentStatusId = x.EmploymentStatusId,
                    EmploymentStatusCode = x.EmploymentStatus != null ? x.EmploymentStatus.EmploymentStatusCode : string.Empty,
                    EmploymentStatusName = x.EmploymentStatus != null ? x.EmploymentStatus.EmploymentStatusName : string.Empty,
                    ContractTypeId = x.ContractTypeId,
                    ContractTypeCode = x.ContractType != null ? x.ContractType.ContractTypeCode : null,
                    ContractTypeName = x.ContractType != null ? x.ContractType.ContractTypeName : null,
                    WorkerSourceId = x.WorkerSourceId,
                    WorkerSourceCode = x.WorkerSource != null ? x.WorkerSource.WorkerSourceCode : null,
                    WorkerSourceName = x.WorkerSource != null ? x.WorkerSource.WorkerSourceName : null,
                    ProfessionId = x.ProfessionId,
                    ProfessionCode = x.Profession != null ? x.Profession.ProfessionCode : null,
                    ProfessionName = x.Profession != null ? x.Profession.ProfessionName : null,
                    JobFamilyId = x.JobFamilyId,
                    JobFamilyCode = x.JobFamily != null ? x.JobFamily.JobFamilyCode : null,
                    JobFamilyName = x.JobFamily != null ? x.JobFamily.JobFamilyName : null,
                    GradeLevel = x.GradeLevel,
                    WorkLocation = x.WorkLocation,
                    JoinDate = x.JoinDate,
                    ProbationEndDate = x.ProbationEndDate,
                    ContractStartDate = x.ContractStartDate,
                    ContractEndDate = x.ContractEndDate,
                    ResignDate = x.ResignDate,
                    ResignReason = x.ResignReason,
                    EmergencyContactName = x.EmergencyContactName,
                    EmergencyContactRelation = x.EmergencyContactRelation,
                    EmergencyContactPhone = x.EmergencyContactPhone,
                    EmergencyContactAddress = x.EmergencyContactAddress,
                    HasTransportAllowanceProfile = x.WorkforceProfileId != Guid.Empty &&
                        _dbContext.Set<PrlTransportAllowance>()
                            .Any(t =>
                                t.WorkforceProfileId == x.WorkforceProfileId &&
                                !t.IsDelete),
                    HasUserAccount = _dbContext.Users.Any(u =>
                        u.EmployeeId == x.Id &&
                        u.UserType == UserType.Employee),
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime,
                    CreateBy = x.CreateBy != Guid.Empty ? x.CreateBy : null,
                    CreateByName = x.CreateBy != Guid.Empty
                        ? _dbContext.Users
                            .Where(u => u.Id == x.CreateBy)
                            .Select(u =>
                                u.DisplayName ??
                                u.UserName ??
                                u.Email ??
                                u.UserCode)
                            .FirstOrDefault()
                        : null,

                    UpdateDateTime = x.UpdateDateTime,
                    UpdateBy = x.UpdateBy != Guid.Empty ? x.UpdateBy : null,
                    UpdateByName = x.UpdateBy != Guid.Empty
                        ? _dbContext.Users
                            .Where(u => u.Id == x.UpdateBy)
                            .Select(u =>
                                u.DisplayName ??
                                u.UserName ??
                                u.Email ??
                                u.UserCode)
                            .FirstOrDefault()
                        : null
                })
                .FirstOrDefaultAsync();

            if (data == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Employee tidak ditemukan."
                ));
            }

            EnrichEmployeePhotoFields(data);
            data.UserAccount = await BuildEmployeeUserAccountCompactResponseAsync(id);
            EnrichEmployeeUserAccountPhotoFields(data.UserAccount);
            data.ChildSummary = await BuildEmployeeChildSummaryAsync(id);

            return Ok(ApiResponse<EmployeeDetailResponse>.Ok(
                data,
                "Detail employee berhasil diambil."
            ));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<EmployeeCreateResponse>), StatusCodes.Status200OK)]
        [AccessAction(
            "Create",
            "Create Employee",
            Description = "Membuat data employee",
            AccessType = AccessTypes.Create,
            SortOrder = 2
        )]
        [AccessPermission("Employee", "Create")]
        public async Task<IActionResult> CreateEmployee([FromBody] CreateEmployeeRequest request)
        {
            var requiredValidation = ValidateRequiredEmployeeRequest(request);

            if (!requiredValidation.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    requiredValidation.ErrorMessage ?? "Data wajib employee belum lengkap."
                ));
            }

            if (request.CreateLoginAccount)
            {
                if (string.IsNullOrWhiteSpace(request.Email))
                {
                    return BadRequest(ApiResponse<object>.Fail(
                        StatusCodes.Status400BadRequest,
                        "Email wajib diisi jika ingin membuat akun login."
                    ));
                }

                if (request.BirthDate == default)
                {
                    return BadRequest(ApiResponse<object>.Fail(
                        StatusCodes.Status400BadRequest,
                        "BirthDate wajib diisi untuk generate password awal akun login."
                    ));
                }
            }

            if (!request.CreateLoginAccount && request.IsFingerprintRegistrationEnabled)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Fingerprint registration hanya bisa diaktifkan jika akun login dibuat."
                ));
            }

            if (request.IsFingerprintRegistrationEnabled &&
                string.IsNullOrWhiteSpace(request.FingerprintRegistrationReason))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Alasan aktivasi fingerprint wajib diisi."
                ));
            }

            var masterValidation = await ValidateEmployeeMasterReferencesAsync(
                workforceTypeId: request.WorkforceTypeId,
                employeeCategoryId: request.EmployeeCategoryId,
                employmentTypeId: request.EmploymentTypeId,
                employmentStatusId: request.EmploymentStatusId,
                contractTypeId: request.ContractTypeId,
                workerSourceId: request.WorkerSourceId,
                professionId: request.ProfessionId,
                jobFamilyId: request.JobFamilyId,
                contractEndDate: request.ContractEndDate
            );

            if (!masterValidation.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    masterValidation.ErrorMessage ?? "Referensi master employee tidak valid."
                ));
            }

            var validation = await ValidateEmployeeRequestAsync(
                excludeEmployeeId: null,
                primaryDepartmentId: request.PrimaryDepartmentId,
                primaryPositionId: request.PrimaryPositionId,
                countryId: request.CountryId,
                provinceId: request.ProvinceId,
                cityId: request.CityId,
                districtId: request.DistrictId,
                postalCodeId: request.PostalCodeId,
                identityNumber: request.IdentityNumber,
                phoneNumber: request.PhoneNumber,
                whatsAppNumber: request.WhatsAppNumber,
                emergencyContactPhone: request.EmergencyContactPhone,
                email: request.Email,
                identityType: request.IdentityType
            );

            if (!validation.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    validation.ErrorMessage ?? "Data employee tidak valid."
                ));
            }

            if (!_identityResolver.IsValidIdentity(request.IdentityType, request.IdentityNumber, out var identityErr))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    identityErr ?? "Nomor identitas tidak valid."
                ));
            }

            var initialPlacementValidation = await ValidateInitialPlacementSiteUnitAsync(
                request.HospitalSiteId,
                request.OrganizationUnitId);
            if (!initialPlacementValidation.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    initialPlacementValidation.ErrorMessage ?? "Rumah sakit atau unit penempatan tidak valid."
                ));
            }

            var now = DateTime.UtcNow;
            var userId = GetCurrentUserId();

            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                ResolvedWorkforceProfileResult profileResult;
                try
                {
                    profileResult = await _identityResolver.ResolveOrCreateProfileAsync(
                        request.IdentityType,
                        request.IdentityNumber,
                        request.FullName,
                        request.Email,
                        request.PhoneNumber,
                        request.WhatsAppNumber,
                        request.PrimaryDepartmentId,
                        request.PrimaryPositionId,
                        UserType.Employee,
                        userId
                    );
                }
                catch (InvalidOperationException ex) when (ex.Message.StartsWith("DUPLICATE_ROLE"))
                {
                    await transaction.RollbackAsync();
                    return StatusCode(StatusCodes.Status409Conflict, ApiResponse<object>.Fail(
                        StatusCodes.Status409Conflict,
                        "Pegawai dengan nomor identitas ini sudah terdaftar.",
                        "DUPLICATE_IDENTITY_NUMBER"
                    ));
                }
                catch (InvalidOperationException ex) when (ex.Message.StartsWith("IDENTITY_IN_ONBOARDING"))
                {
                    await transaction.RollbackAsync();
                    return StatusCode(StatusCodes.Status409Conflict, ApiResponse<object>.Fail(
                        StatusCodes.Status409Conflict,
                        ex.Message["IDENTITY_IN_ONBOARDING:".Length..].Trim(),
                        "IDENTITY_IN_ONBOARDING"
                    ));
                }

                var workforceProfile = profileResult.Profile;

                var entity = new MstEmployee
                {
                    Id = Guid.NewGuid(),
                    WorkforceProfileId = workforceProfile.Id,
                    EmployeeCode = await GenerateEmployeeCodeAsync(),
                    EmployeeNumber = await GenerateEmployeeNumberAsync(request.JoinDate),
                    FullName = request.FullName.Trim(),
                    NickName = NormalizeNullableText(request.NickName),
                    Gender = request.Gender,
                    BirthPlace = NormalizeNullableText(request.BirthPlace),
                    BirthDate = request.BirthDate,
                    Religion = request.Religion,
                    MaritalStatus = request.MaritalStatus,
                    BloodType = request.BloodType,
                    IdentityType = request.IdentityType.Trim(),
                    IdentityNumber = _identityResolver.NormalizeIdentityNumber(request.IdentityType, request.IdentityNumber),
                    PhoneNumber = NormalizeDigitsOnly(request.PhoneNumber),
                    WhatsAppNumber = NormalizeDigitsOnly(request.WhatsAppNumber),
                    Email = request.Email.Trim().ToLowerInvariant(),
                    Address = NormalizeNullableText(request.Address),
                    CountryId = NormalizeNullableGuid(request.CountryId),
                    ProvinceId = NormalizeNullableGuid(request.ProvinceId),
                    CityId = NormalizeNullableGuid(request.CityId),
                    DistrictId = NormalizeNullableGuid(request.DistrictId),
                    PostalCodeId = NormalizeNullableGuid(request.PostalCodeId),
                    PrimaryDepartmentId = request.PrimaryDepartmentId,
                    PrimaryPositionId = request.PrimaryPositionId,
                    WorkforceTypeId = request.WorkforceTypeId,
                    EmployeeCategoryId = request.EmployeeCategoryId,
                    EmploymentTypeId = request.EmploymentTypeId,
                    EmploymentStatusId = request.EmploymentStatusId,
                    ContractTypeId = NormalizeNullableGuid(request.ContractTypeId),
                    WorkerSourceId = NormalizeNullableGuid(request.WorkerSourceId),
                    ProfessionId = NormalizeNullableGuid(request.ProfessionId),
                    JobFamilyId = NormalizeNullableGuid(request.JobFamilyId),
                    GradeLevel = NormalizeNullableText(request.GradeLevel),
                    WorkLocation = NormalizeNullableText(request.WorkLocation),
                    JoinDate = request.JoinDate,
                    ProbationEndDate = request.ProbationEndDate,
                    ContractStartDate = request.ContractStartDate,
                    ContractEndDate = request.ContractEndDate,
                    EmergencyContactName = NormalizeNullableText(request.EmergencyContactName),
                    EmergencyContactRelation = NormalizeNullableText(request.EmergencyContactRelation),
                    EmergencyContactPhone = NormalizeDigitsOnly(request.EmergencyContactPhone),
                    EmergencyContactAddress = NormalizeNullableText(request.EmergencyContactAddress),
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = userId,
                    IsDelete = false,
                    IsCancel = false
                };

                _dbContext.Set<MstEmployee>().Add(entity);
                await _dbContext.SaveChangesAsync();

                var organizationAssignment = new WfpOrganizationAssignment
                {
                    Id = Guid.NewGuid(),
                    WorkforceProfileId = workforceProfile.Id,
                    DepartmentId = entity.PrimaryDepartmentId,
                    PositionId = entity.PrimaryPositionId,
                    HospitalSiteId = initialPlacementValidation.HospitalSiteId,
                    OrganizationUnitId = initialPlacementValidation.OrganizationUnitId,
                    IsPrimary = true,
                    IsActive = true,
                    EffectiveStartDate = entity.JoinDate.Date,
                    EffectiveEndDate = null,
                    Description = "Initial primary organization assignment",
                    CreateDateTime = now,
                    CreateBy = userId,
                    IsDelete = false,
                    IsCancel = false
                };

                _dbContext.Set<WfpOrganizationAssignment>().Add(organizationAssignment);
                await _dbContext.SaveChangesAsync();

                EmployeeLoginAccountResponse? loginAccount = null;

                if (request.CreateLoginAccount)
                {
                    var accountResult = await CreateLoginAccountForEmployeeAsync(
                        employee: entity,
                        isFingerprintRegistrationEnabled: request.IsFingerprintRegistrationEnabled,
                        fingerprintRegistrationReason: request.FingerprintRegistrationReason,
                        actorUserId: userId
                    );

                    if (!accountResult.IsSuccess)
                    {
                        await transaction.RollbackAsync();

                        return BadRequest(ApiResponse<object>.Fail(
                            StatusCodes.Status400BadRequest,
                            accountResult.ErrorMessage ?? "Akun login employee gagal dibuat."
                        ));
                    }

                    loginAccount = accountResult.Response;

                    if (loginAccount?.UserId.HasValue == true)
                    {
                        await SyncUserOrganizationProjectionAsync(entity.WorkforceProfileId, userId);

                        await _dbContext.SaveChangesAsync();
                    }
                }

                await transaction.CommitAsync();

                var response = new EmployeeCreateResponse
                {
                    Id = entity.Id,
                    WorkforceProfileId = entity.WorkforceProfileId,
                    EmployeeCode = entity.EmployeeCode,
                    EmployeeNumber = entity.EmployeeNumber,
                    FullName = entity.FullName,
                    IsActive = entity.IsActive,
                    LoginAccount = loginAccount
                };

                await _loggerService.InfoAsync(
                    LogCategory,
                    "Employee.CreateEmployee",
                    "Employee berhasil dibuat.",
                    new
                    {
                        entity.Id,
                        entity.WorkforceProfileId,
                        entity.EmployeeCode,
                        entity.EmployeeNumber,
                        entity.FullName,
                        entity.PrimaryDepartmentId,
                        entity.PrimaryPositionId,
                        LoginAccountCreated = loginAccount?.IsCreated ?? false,
                        loginAccount?.UserId,
                        loginAccount?.UserCode
                    }
                );

                return Ok(ApiResponse<EmployeeCreateResponse>.Ok(
                    response,
                    request.CreateLoginAccount
                        ? "Employee dan akun login berhasil dibuat."
                        : "Employee berhasil dibuat."
                ));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                await _loggerService.ErrorAsync(
                    LogCategory,
                    "Employee.CreateEmployee",
                    "Gagal membuat employee.",
                    ex
                );

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail(
                        StatusCodes.Status500InternalServerError,
                        "Terjadi kesalahan saat membuat employee."
                    )
                );
            }
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction(
            "Update",
            "Update Employee",
            Description = "Mengubah data employee",
            AccessType = AccessTypes.Update,
            SortOrder = 3
        )]
        [AccessPermission("Employee", "Update")]
        public async Task<IActionResult> UpdateEmployee(
            Guid id,
            [FromBody] UpdateEmployeeRequest request)
        {
            var entity = await _dbContext.Set<MstEmployee>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (entity == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Employee tidak ditemukan."
                ));
            }

            // Guard HRD-DEC-047: Perubahan Unit Organisasi atau Jabatan Utama tidak boleh melalui Master Data form
            if (entity.PrimaryDepartmentId != request.PrimaryDepartmentId || entity.PrimaryPositionId != request.PrimaryPositionId)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Perubahan Unit Organisasi atau Jabatan Utama tidak dapat dilakukan langsung melalui Master Data Pegawai. Perubahan struktur kepegawaian wajib diajukan melalui Surat Keputusan (SK) Kepegawaian (Personnel Action Order)."
                ));
            }

            // Guard VR-ONB-33 (HRD-DEC-085 butir 2, HRD-DEC-096 butir 5): Lima isian kepegawaian dikunci bila pegawai telah memiliki riwayat kontrak
            var hasContracts = await _dbContext.WfpContractHistories
                .AnyAsync(c => c.WorkforceProfileId == entity.WorkforceProfileId && !c.IsDelete);

            if (hasContracts)
            {
                var changedContractType = entity.ContractTypeId != request.ContractTypeId;
                var changedEmploymentType = entity.EmploymentTypeId != request.EmploymentTypeId;
                var changedEmploymentStatus = entity.EmploymentStatusId != request.EmploymentStatusId;
                var changedJoinDate = entity.JoinDate.Date != request.JoinDate.Date;
                var changedContractEndDate = entity.ContractEndDate?.Date != request.ContractEndDate?.Date;
                var changedProbationEndDate = entity.ProbationEndDate?.Date != request.ProbationEndDate?.Date;

                if (changedContractType || changedEmploymentType || changedEmploymentStatus || changedJoinDate || changedContractEndDate || changedProbationEndDate)
                {
                    return StatusCode(StatusCodes.Status409Conflict, ApiResponse<object>.Fail(
                        StatusCodes.Status409Conflict,
                        "Perubahan jenis kontrak, jenis kepegawaian, status kepegawaian, tanggal masuk, tanggal akhir kontrak, dan tanggal akhir masa percobaan dikelola secara terpusat melalui siklus kontrak (VR-ONB-33).",
                        "EMPLOYMENT_FIELDS_MANAGED_BY_CONTRACT"
                    ));
                }
            }

            // Guard FIN-HRD-04-BE-003 / HRD-DEC-052 (BE-HRD-389): Data identitas resmi dan status pernikahan sensitif dikunci dari edit langsung.
            // Pembanding nilai lama vs baru memakai normalisasi resolver identitas, sehingga perubahan huruf paspor
            // maupun jenis identitas (KTP <-> Paspor) ikut tertangkap; PUT penuh dengan nilai yang sama tetap lolos.
            var oldIdentity = _identityResolver.NormalizeIdentityNumber(entity.IdentityType, entity.IdentityNumber);
            var newIdentity = _identityResolver.NormalizeIdentityNumber(request.IdentityType, request.IdentityNumber);
            var identityTypeChanged = !string.Equals(
                (entity.IdentityType ?? string.Empty).Trim(),
                (request.IdentityType ?? string.Empty).Trim(),
                StringComparison.OrdinalIgnoreCase);
            if (!string.Equals(oldIdentity, newIdentity, StringComparison.OrdinalIgnoreCase) || identityTypeChanged)
            {
                return StatusCode(StatusCodes.Status409Conflict, ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    "Perubahan Nomor Identitas (NIK/Paspor) adalah data sensitif dan tidak dapat diubah langsung melalui Master Data Pegawai. Silakan ajukan melalui Menu 06 Pengajuan Perubahan Data (HRD-DEC-052).",
                    "SENSITIVE_IDENTITY_FIELD_LOCKED"
                ));
            }

            if (entity.MaritalStatus != request.MaritalStatus && entity.MaritalStatus != MaritalStatus.Unknown)
            {
                return StatusCode(StatusCodes.Status409Conflict, ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    "Perubahan Status Pernikahan adalah data sensitif yang memengaruhi pajak dan benefit, tidak dapat diubah langsung melalui Master Data Pegawai. Silakan ajukan melalui Menu 06 Pengajuan Perubahan Data (HRD-DEC-052).",
                    "SENSITIVE_MARITAL_STATUS_LOCKED"
                ));
            }

            var requiredValidation = ValidateRequiredEmployeeRequest(request);

            if (!requiredValidation.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    requiredValidation.ErrorMessage ?? "Data wajib employee belum lengkap."
                ));
            }

            var masterValidation = await ValidateEmployeeMasterReferencesAsync(
                workforceTypeId: request.WorkforceTypeId,
                employeeCategoryId: request.EmployeeCategoryId,
                employmentTypeId: request.EmploymentTypeId,
                employmentStatusId: request.EmploymentStatusId,
                contractTypeId: request.ContractTypeId,
                workerSourceId: request.WorkerSourceId,
                professionId: request.ProfessionId,
                jobFamilyId: request.JobFamilyId,
                contractEndDate: request.ContractEndDate
            );

            if (!masterValidation.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    masterValidation.ErrorMessage ?? "Referensi master employee tidak valid."
                ));
            }

            var validation = await ValidateEmployeeRequestAsync(
                excludeEmployeeId: id,
                primaryDepartmentId: request.PrimaryDepartmentId,
                primaryPositionId: request.PrimaryPositionId,
                countryId: request.CountryId,
                provinceId: request.ProvinceId,
                cityId: request.CityId,
                districtId: request.DistrictId,
                postalCodeId: request.PostalCodeId,
                identityNumber: entity.IdentityNumber,
                phoneNumber: request.PhoneNumber,
                whatsAppNumber: request.WhatsAppNumber,
                emergencyContactPhone: request.EmergencyContactPhone,
                email: request.Email,
                identityType: entity.IdentityType
            );

            if (!validation.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    validation.ErrorMessage ?? "Data employee tidak valid."
                ));
            }

            var now = DateTime.UtcNow;
            var userId = GetCurrentUserId();

            entity.FullName = request.FullName.Trim();
            entity.NickName = NormalizeNullableText(request.NickName);
            entity.Gender = request.Gender;
            entity.BirthPlace = NormalizeNullableText(request.BirthPlace);
            entity.BirthDate = request.BirthDate;
            entity.Religion = request.Religion;
            entity.MaritalStatus = request.MaritalStatus;
            entity.BloodType = request.BloodType;
            // IdentityType dan IdentityNumber tidak ditulis ulang: guard di atas memastikan nilainya sama,
            // dan perubahan resminya hanya lewat Menu 06 (HRD-DEC-052, BE-HRD-389).
            entity.PhoneNumber = NormalizeDigitsOnly(request.PhoneNumber);
            entity.WhatsAppNumber = NormalizeDigitsOnly(request.WhatsAppNumber);
            var previousEmail = entity.Email;
            entity.Email = request.Email.Trim().ToLowerInvariant();
            entity.Address = NormalizeNullableText(request.Address);
            entity.CountryId = NormalizeNullableGuid(request.CountryId);
            entity.ProvinceId = NormalizeNullableGuid(request.ProvinceId);
            entity.CityId = NormalizeNullableGuid(request.CityId);
            entity.DistrictId = NormalizeNullableGuid(request.DistrictId);
            entity.PostalCodeId = NormalizeNullableGuid(request.PostalCodeId);
            // PLAN-REPAIR-051 M23: unit dan jabatan mengikuti penempatan yang sedang berlaku. Pegawai yang dimutasi atau dipromosikan
            // sebelum perbaikan ini masih menyimpan jabatan lamanya di sini; tanpa penyelarasan, menyimpan form membatalkan SK-nya.
            var currentPlacement = entity.WorkforceProfileId == Guid.Empty
                ? null
                : await _dbContext.Set<WfpOrganizationAssignment>()
                    .AsNoTracking()
                    .Where(x => x.WorkforceProfileId == entity.WorkforceProfileId && x.IsPrimary && x.IsActive && !x.IsDelete)
                    .Select(x => new { x.DepartmentId, x.PositionId })
                    .FirstOrDefaultAsync();
            entity.PrimaryDepartmentId = currentPlacement?.DepartmentId ?? request.PrimaryDepartmentId;
            entity.PrimaryPositionId = currentPlacement?.PositionId ?? request.PrimaryPositionId;
            entity.WorkforceTypeId = request.WorkforceTypeId;
            entity.EmployeeCategoryId = request.EmployeeCategoryId;
            entity.EmploymentTypeId = request.EmploymentTypeId;
            entity.EmploymentStatusId = request.EmploymentStatusId;
            entity.ContractTypeId = NormalizeNullableGuid(request.ContractTypeId);
            entity.WorkerSourceId = NormalizeNullableGuid(request.WorkerSourceId);
            entity.ProfessionId = NormalizeNullableGuid(request.ProfessionId);
            entity.JobFamilyId = NormalizeNullableGuid(request.JobFamilyId);
            entity.GradeLevel = NormalizeNullableText(request.GradeLevel);
            entity.WorkLocation = NormalizeNullableText(request.WorkLocation);
            entity.JoinDate = request.JoinDate;
            entity.ProbationEndDate = request.ProbationEndDate;
            entity.ContractStartDate = request.ContractStartDate;
            entity.ContractEndDate = request.ContractEndDate;
            entity.ResignDate = request.ResignDate;
            entity.ResignReason = NormalizeNullableText(request.ResignReason);
            entity.EmergencyContactName = NormalizeNullableText(request.EmergencyContactName);
            entity.EmergencyContactRelation = NormalizeNullableText(request.EmergencyContactRelation);
            entity.EmergencyContactPhone = NormalizeDigitsOnly(request.EmergencyContactPhone);
            entity.EmergencyContactAddress = NormalizeNullableText(request.EmergencyContactAddress);
            // BE-HRD-401: pegawai/akun purnatugas tidak diaktifkan kembali lewat Data Induk.
            if (!entity.IsActive && request.IsActive &&
                await _lifecycleGuard.IsSeparationFinalizedAsync(entity.WorkforceProfileId))
            {
                return StatusCode(StatusCodes.Status409Conflict, ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    "Pemberhentian orang ini sudah final. Data Induk tidak dapat mengaktifkan kembali pegawai atau akun purnatugas; penerimaan kembali dilakukan melalui Rekrutmen dan Onboarding.",
                    "SEPARATED_WORKFORCE_REACTIVATION_BLOCKED"
                ));
            }

            entity.IsActive = request.IsActive;
            entity.UpdateDateTime = now;
            entity.UpdateBy = userId;

            if (entity.WorkforceProfileId != Guid.Empty)
            {
                var workforceProfile = await _dbContext.Set<MstWorkforceProfile>()
                    .FirstOrDefaultAsync(x => x.Id == entity.WorkforceProfileId && !x.IsDelete);

                if (workforceProfile != null)
                {
                    workforceProfile.DisplayName = entity.FullName;
                    workforceProfile.Email = entity.Email;
                    workforceProfile.PhoneNumber = entity.PhoneNumber;
                    workforceProfile.WhatsAppNumber = entity.WhatsAppNumber;
                    workforceProfile.PrimaryDepartmentId = entity.PrimaryDepartmentId;
                    workforceProfile.PrimaryPositionId = entity.PrimaryPositionId;
                    workforceProfile.IsActive = entity.IsActive;
                    workforceProfile.UpdateDateTime = now;
                    workforceProfile.UpdateBy = userId;
                }
            }

            var linkedUser = await _dbContext.Users.FirstOrDefaultAsync(x =>
                x.EmployeeId == entity.Id &&
                x.UserType == UserType.Employee);

            if (linkedUser != null)
            {
                linkedUser.DisplayName = entity.FullName;
                // PLAN-REPAIR-051 M28: email login hanya berganti bila email pegawai memang diubah. Sebelumnya mengisi profesi
                // pun mengganti email login tanpa pemberitahuan, sehingga pegawai mendadak tidak bisa masuk.
                if (!string.Equals(previousEmail, entity.Email, StringComparison.OrdinalIgnoreCase))
                {
                    linkedUser.Email = entity.Email;
                    linkedUser.UserName = entity.Email;
                    linkedUser.NormalizedEmail = entity.Email?.ToUpperInvariant();
                    linkedUser.NormalizedUserName = entity.Email?.ToUpperInvariant();
                }
                linkedUser.PrimaryDepartmentId = entity.PrimaryDepartmentId;
                linkedUser.PrimaryPositionId = entity.PrimaryPositionId;
                linkedUser.WorkforceProfileId = entity.WorkforceProfileId;
                // BE-HRD-401: akun yang dikunci karena skorsing tetap terkunci sampai skorsing berakhir.
                linkedUser.IsActive = entity.IsActive && !await _lifecycleGuard.HasActiveSuspensionLockAsync(linkedUser.Id);
                linkedUser.UpdateDateTime = now;
            }

            await EnsureWorkforcePrimaryOrganizationAssignmentAsync(entity, now, userId);

            if (linkedUser != null)
            {
                await SyncUserOrganizationProjectionAsync(entity.WorkforceProfileId, userId);
            }

            var changedFields = CaptureChangedFieldNames(entity);

            await _dbContext.SaveChangesAsync();

            await _loggerService.InfoAsync(
                LogCategory,
                "Employee.UpdateEmployee",
                "Employee berhasil diperbarui.",
                new
                {
                    entity.Id,
                    entity.WorkforceProfileId,
                    entity.EmployeeCode,
                    entity.EmployeeNumber,
                    entity.FullName,
                    entity.IsActive,
                    entity.UpdateBy,
                    ChangedFields = changedFields
                }
            );

            return Ok(ApiResponse<object>.Ok(
                null,
                "Employee berhasil diperbarui."
            ));
        }

        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction(
            "Update",
            "Update Employee",
            Description = "Mengubah data employee",
            AccessType = AccessTypes.Update,
            SortOrder = 3
        )]
        [AccessPermission("Employee", "Update")]
        public async Task<IActionResult> UpdateEmployeeStatus(
            Guid id,
            [FromBody] UpdateEmployeeStatusRequest request)
        {
            var entity = await _dbContext.Set<MstEmployee>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (entity == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Employee tidak ditemukan."
                ));
            }

            var employmentStatusExists = await _dbContext.Set<MstEmploymentStatus>()
                .AsNoTracking()
                .AnyAsync(x =>
                    x.Id == request.EmploymentStatusId &&
                    x.IsActive &&
                    !x.IsDelete);

            if (!employmentStatusExists)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Employment status tidak ditemukan atau sudah tidak aktif."
                ));
            }

            var now = DateTime.UtcNow;
            var userId = GetCurrentUserId();

            // BE-HRD-401: pegawai/akun purnatugas tidak diaktifkan kembali lewat Data Induk.
            if (!entity.IsActive && request.IsActive &&
                await _lifecycleGuard.IsSeparationFinalizedAsync(entity.WorkforceProfileId))
            {
                return StatusCode(StatusCodes.Status409Conflict, ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    "Pemberhentian orang ini sudah final. Data Induk tidak dapat mengaktifkan kembali pegawai atau akun purnatugas; penerimaan kembali dilakukan melalui Rekrutmen dan Onboarding.",
                    "SEPARATED_WORKFORCE_REACTIVATION_BLOCKED"
                ));
            }

            entity.IsActive = request.IsActive;
            entity.EmploymentStatusId = request.EmploymentStatusId;
            entity.ResignDate = request.ResignDate;
            entity.ResignReason = NormalizeNullableText(request.ResignReason);
            entity.UpdateDateTime = now;
            entity.UpdateBy = userId;

            if (entity.WorkforceProfileId != Guid.Empty)
            {
                var workforceProfile = await _dbContext.Set<MstWorkforceProfile>()
                    .FirstOrDefaultAsync(x => x.Id == entity.WorkforceProfileId && !x.IsDelete);

                if (workforceProfile != null)
                {
                    workforceProfile.IsActive = request.IsActive;
                    workforceProfile.UpdateDateTime = now;
                    workforceProfile.UpdateBy = userId;
                }
            }

            var linkedUser = await _dbContext.Users.FirstOrDefaultAsync(x =>
                x.EmployeeId == id &&
                x.UserType == UserType.Employee);

            if (linkedUser != null)
            {
                // BE-HRD-401: akun yang dikunci karena skorsing tetap terkunci sampai skorsing berakhir.
                linkedUser.IsActive = request.IsActive && !await _lifecycleGuard.HasActiveSuspensionLockAsync(linkedUser.Id);
                linkedUser.UpdateDateTime = now;
            }

            await _dbContext.SaveChangesAsync();

            // Penempatan otoritatif sudah ditutup di atas; proyeksi otorisasi diselaraskan
            // lewat service kanonik, bukan ditulis langsung dari controller.
            await SyncUserOrganizationProjectionAsync(entity.WorkforceProfileId, userId);

            return Ok(ApiResponse<object>.Ok(
                null,
                "Status employee berhasil diperbarui."
            ));
        }

        [HttpPatch("{id:guid}/user-account/geolocation-bypass")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction(
            "Update",
            "Update Employee",
            Description = "Mengubah pengaturan geolocation bypass akun employee",
            AccessType = AccessTypes.Update,
            SortOrder = 3
        )]
        [AccessPermission("Employee", "Update")]
        public async Task<IActionResult> UpdateEmployeeUserGeolocationBypass(
            Guid id, [FromBody] UpdateEmployeeUserGeolocationBypassRequest request)
        {
            var employeeExists = await _dbContext.Set<MstEmployee>()
                .AsNoTracking()
                .AnyAsync(x => x.Id == id && !x.IsDelete);

            if (!employeeExists)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Employee tidak ditemukan."
                ));
            }

            var linkedUser = await _dbContext.Users.FirstOrDefaultAsync(x =>
                x.EmployeeId == id &&
                x.UserType == UserType.Employee);

            if (linkedUser == null)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Employee belum memiliki akun login, sehingga geolocation bypass tidak dapat diubah."
                ));
            }

            if (request.IsGeolocationBypassEnabled &&
                request.GeolocationBypassUntil.HasValue &&
                request.GeolocationBypassUntil.Value <= DateTime.UtcNow)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Batas waktu geolocation bypass harus lebih besar dari waktu sekarang."
                ));
            }

            if (request.IsGeolocationBypassEnabled &&
                string.IsNullOrWhiteSpace(request.GeolocationBypassReason))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Alasan geolocation bypass wajib diisi."
                ));
            }

            var now = DateTime.UtcNow;

            linkedUser.IsGeolocationBypassEnabled = request.IsGeolocationBypassEnabled;

            linkedUser.GeolocationBypassUntil = request.IsGeolocationBypassEnabled
                ? request.GeolocationBypassUntil
                : null;

            linkedUser.GeolocationBypassReason = request.IsGeolocationBypassEnabled
                ? NormalizeNullableText(request.GeolocationBypassReason)
                : null;

            linkedUser.UpdateDateTime = now;

            var updateResult = await _userManager.UpdateAsync(linkedUser);

            if (!updateResult.Succeeded)
            {
                var errors = string.Join("; ", updateResult.Errors.Select(x => x.Description));

                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"Pengaturan geolocation bypass gagal diperbarui: {errors}"
                ));
            }

            await _loggerService.InfoAsync(
                LogCategory,
                "Employee.UpdateEmployeeUserGeolocationBypass",
                "Pengaturan geolocation bypass akun employee berhasil diperbarui.",
                new
                {
                    EmployeeId = id,
                    UserId = linkedUser.Id,
                    linkedUser.UserName,
                    linkedUser.Email,
                    linkedUser.IsGeolocationBypassEnabled,
                    linkedUser.GeolocationBypassUntil,
                    linkedUser.GeolocationBypassReason
                }
            );

            return Ok(ApiResponse<object>.Ok(
                new
                {
                    EmployeeId = id,
                    UserId = linkedUser.Id,
                    linkedUser.IsGeolocationBypassEnabled,
                    linkedUser.GeolocationBypassUntil,
                    linkedUser.GeolocationBypassReason
                },
                request.IsGeolocationBypassEnabled
                    ? "Geolocation bypass akun employee berhasil diaktifkan."
                    : "Geolocation bypass akun employee berhasil dinonaktifkan."
            ));
        }

        /// <summary>
        /// Mengembalikan sandi pegawai yang lupa ke tanggal lahir dan mewajibkannya mengganti sandi saat login berikutnya
        /// (PLAN-REPAIR-043). Sandinya tidak dikirim balik; petugas menyampaikan aturannya.
        /// </summary>
        [HttpPost("{id:guid}/user-account/reset-password")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction(
            "Update",
            "Update Employee",
            Description = "Mereset sandi akun login employee",
            AccessType = AccessTypes.Update,
            SortOrder = 3
        )]
        [AccessPermission("Employee", "Update")]
        public async Task<IActionResult> ResetEmployeeUserPassword(
            Guid id, [FromServices] AccountPasswordResetService passwordResetService)
        {
            var employee = await _dbContext.Set<MstEmployee>()
                .AsNoTracking()
                .Where(x => x.Id == id && !x.IsDelete)
                .Select(x => new { x.WorkforceProfileId, BirthDate = (DateTime?)x.BirthDate })
                .FirstOrDefaultAsync();

            if (employee == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Pegawai tidak ditemukan."
                ));
            }

            var account = await _dbContext.Users.FirstOrDefaultAsync(x =>
                x.EmployeeId == id ||
                x.WorkforceProfileId == employee.WorkforceProfileId);

            var result = await passwordResetService.ResetAsync(account, employee.BirthDate, User);

            await _loggerService.InfoAsync(
                LogCategory,
                "Employee.ResetUserPassword",
                result.IsSuccess ? "Sandi akun login direset." : "Reset sandi akun login ditolak.",
                new { EmployeeId = id, UserId = account?.Id, ActorUserId = GetCurrentUserId(), result.StatusCode }
            );

            return StatusCode(
                result.StatusCode,
                result.IsSuccess
                    ? ApiResponse<object>.Ok(null, result.Message)
                    : ApiResponse<object>.Fail(result.StatusCode, result.Message));
        }

        /// <summary>
        /// Buat akun login untuk pegawai lama yang belum punya akun (Kesiapan Data Pegawai, tombol cepat). Aturannya sama dengan
        /// pembuatan akun saat pegawai baru dibuat: email dan tanggal lahir wajib, email belum dipakai akun lain, dan satu profil
        /// hanya punya satu akun. Sandi awal tidak dikirim balik; pegawai memakai tanggal lahir (ddMMMyyyy) dan wajib menggantinya.
        /// </summary>
        [HttpPost("{id:guid}/user-account")]
        [ProducesResponseType(typeof(ApiResponse<EmployeeLoginAccountResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction(
            "Update",
            "Update Employee",
            Description = "Membuat akun login untuk employee yang belum memiliki akun",
            AccessType = AccessTypes.Update,
            SortOrder = 3
        )]
        [AccessPermission("Employee", "Update")]
        public async Task<IActionResult> CreateEmployeeUserAccount(
            Guid id, [FromBody] CreateEmployeeUserAccountRequest? request)
        {
            request ??= new CreateEmployeeUserAccountRequest();

            if (request.IsFingerprintRegistrationEnabled &&
                string.IsNullOrWhiteSpace(request.FingerprintRegistrationReason))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Alasan fingerprint registration wajib diisi jika fingerprint registration diaktifkan."
                ));
            }

            var employee = await _dbContext.Set<MstEmployee>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (employee == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Employee tidak ditemukan."
                ));
            }

            if (!employee.IsActive)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Employee tidak aktif, sehingga akun login tidak dapat dibuat."
                ));
            }

            var alreadyHasAccount = await _dbContext.Users
                .AsNoTracking()
                .AnyAsync(x =>
                    x.EmployeeId == employee.Id ||
                    x.WorkforceProfileId == employee.WorkforceProfileId);

            if (alreadyHasAccount)
            {
                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    "Pegawai ini sudah punya akun login."
                ));
            }

            var userId = GetCurrentUserId();

            await using var transaction = await _dbContext.Database.BeginTransactionAsync();

            try
            {
                var accountResult = await CreateLoginAccountForEmployeeAsync(
                    employee: employee,
                    isFingerprintRegistrationEnabled: request.IsFingerprintRegistrationEnabled,
                    fingerprintRegistrationReason: request.FingerprintRegistrationReason,
                    actorUserId: userId
                );

                if (!accountResult.IsSuccess || accountResult.Response == null)
                {
                    await transaction.RollbackAsync();

                    return BadRequest(ApiResponse<object>.Fail(
                        StatusCodes.Status400BadRequest,
                        accountResult.ErrorMessage ?? "Akun login employee gagal dibuat."
                    ));
                }

                await SyncUserOrganizationProjectionAsync(employee.WorkforceProfileId, userId);
                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();

                var response = accountResult.Response;
                response.InitialPassword = null;
                response.Message = "Akun login berhasil dibuat. Sandi awal = tanggal lahir pegawai (format ddMMMyyyy, mis. 04Apr1995) dan wajib diganti saat login pertama.";

                await _loggerService.InfoAsync(
                    LogCategory,
                    "Employee.CreateEmployeeUserAccount",
                    "Akun login employee lama berhasil dibuat.",
                    new
                    {
                        EmployeeId = employee.Id,
                        employee.WorkforceProfileId,
                        response.UserId,
                        response.UserCode,
                        response.UserName
                    }
                );

                return Ok(ApiResponse<EmployeeLoginAccountResponse>.Ok(response, response.Message));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();

                await _loggerService.ErrorAsync(
                    LogCategory,
                    "Employee.CreateEmployeeUserAccount",
                    "Gagal membuat akun login employee.",
                    ex
                );

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail(
                        StatusCodes.Status500InternalServerError,
                        "Terjadi kesalahan saat membuat akun login employee."
                    )
                );
            }
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction(
            "Delete",
            "Delete Employee",
            Description = "Menghapus data employee",
            AccessType = AccessTypes.Delete,
            SortOrder = 4
        )]
        [AccessPermission("Employee", "Delete")]
        public async Task<IActionResult> DeleteEmployee(Guid id)
        {
            var entity = await _dbContext.Set<MstEmployee>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (entity == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Employee tidak ditemukan."
                ));
            }

            var now = DateTime.UtcNow;
            var userId = GetCurrentUserId();

            entity.IsDelete = true;
            entity.IsActive = false;
            entity.DeleteDateTime = now;
            entity.DeleteBy = userId;

            if (entity.WorkforceProfileId != Guid.Empty)
            {
                var workforceProfile = await _dbContext.Set<MstWorkforceProfile>()
                    .FirstOrDefaultAsync(x => x.Id == entity.WorkforceProfileId && !x.IsDelete);

                if (workforceProfile != null)
                {
                    workforceProfile.IsActive = false;
                    workforceProfile.UpdateDateTime = now;
                    workforceProfile.UpdateBy = userId;
                }

                var organizationAssignments = await _dbContext.Set<WfpOrganizationAssignment>()
                    .Where(x =>
                        x.WorkforceProfileId == entity.WorkforceProfileId &&
                        !x.IsDelete)
                    .ToListAsync();

                foreach (var item in organizationAssignments)
                {
                    item.IsActive = false;
                    item.IsDelete = true;
                    item.DeleteDateTime = now;
                    item.DeleteBy = userId;
                }
            }

            var linkedUser = await _dbContext.Users.FirstOrDefaultAsync(x =>
                x.EmployeeId == id &&
                x.UserType == UserType.Employee);

            if (linkedUser != null)
            {
                linkedUser.IsActive = false;
                linkedUser.UpdateDateTime = now;
            }

            await _dbContext.SaveChangesAsync();

            return Ok(ApiResponse<object>.Ok(
                null,
                "Employee berhasil dihapus."
            ));
        }

        private async Task<string> GenerateEmployeeCodeAsync()
        {
            const string menuCode = "EMP";
            const string prefix = $"{menuCode}-{HospitalCode}-";

            var existingCount = await _dbContext.Set<MstEmployee>()
                .IgnoreQueryFilters()
                .CountAsync(x => x.EmployeeCode.StartsWith(prefix));

            var nextNumber = existingCount + 1;

            while (true)
            {
                var code = $"{prefix}{nextNumber:D5}";

                var exists = await _dbContext.Set<MstEmployee>()
                    .IgnoreQueryFilters()
                    .AnyAsync(x => x.EmployeeCode == code);

                if (!exists)
                {
                    return code;
                }

                nextNumber++;
            }
        }

        private async Task<string> GenerateEmployeeNumberAsync(DateTime joinDate)
        {
            var date = joinDate.Date;
            var dateCode = date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
            var prefix = $"{HospitalCode}-{dateCode}";

            var existingCount = await _dbContext.Set<MstEmployee>()
                .IgnoreQueryFilters()
                .CountAsync(x => x.EmployeeNumber.StartsWith(prefix));

            var nextNumber = existingCount + 1;

            while (true)
            {
                var employeeNumber = $"{prefix}{nextNumber.ToString("D3")}";

                var exists = await _dbContext.Set<MstEmployee>()
                    .AnyAsync(x => x.EmployeeNumber == employeeNumber);

                if (!exists)
                {
                    return employeeNumber;
                }

                nextNumber++;
            }
        }

        private async Task<EmployeeUserAccountCompactResponse?> BuildEmployeeUserAccountCompactResponseAsync(Guid employeeId)
        {
            var now = DateTime.UtcNow;

            var user = await _dbContext.Users
                .AsNoTracking()
                .Where(x =>
                    x.EmployeeId == employeeId &&
                    x.UserType == UserType.Employee)
                .Select(x => new EmployeeUserAccountCompactResponse
                {
                    IsAvailable = true,
                    UserId = x.Id,
                    UserCode = x.UserCode,
                    UserName = x.UserName,
                    Email = x.Email,
                    DisplayName = x.DisplayName,
                    UserType = x.UserType,
                    IsActive = x.IsActive,
                    MustChangePassword = x.MustChangePassword,
                    ProfilePhotoPath = x.ProfilePhotoPath,

                    IsFingerprintRegistrationEnabled = x.IsFingerprintRegistrationEnabled,
                    FingerprintRegistrationReason = x.FingerprintRegistrationReason,
                    FingerprintRegistrationEnabledAt = x.FingerprintRegistrationEnabledAt,

                    IsGeolocationBypassEnabled = x.IsGeolocationBypassEnabled,
                    GeolocationBypassReason = x.GeolocationBypassReason,
                    GeolocationBypassUntil = x.GeolocationBypassUntil,
                    IsGeolocationBypassActive =
                        x.IsGeolocationBypassEnabled &&
                        (!x.GeolocationBypassUntil.HasValue || x.GeolocationBypassUntil.Value >= now)
                })
                .FirstOrDefaultAsync();

            if (user != null)
            {
                EnrichEmployeeUserAccountPhotoFields(user);
                return user;
            }

            return new EmployeeUserAccountCompactResponse
            {
                IsAvailable = false,
                IsActive = false,
                MustChangePassword = false,
                IsGeolocationBypassEnabled = false,
                IsGeolocationBypassActive = false
            };
        }

        private async Task<EmployeeChildSummaryResponse> BuildEmployeeChildSummaryAsync(Guid employeeId)
        {
            var employee = await _dbContext.Set<MstEmployee>()
                .AsNoTracking()
                .Where(x => x.Id == employeeId && !x.IsDelete)
                .Select(x => new
                {
                    x.Id,
                    x.WorkforceProfileId
                })
                .FirstOrDefaultAsync();

            if (employee == null || employee.WorkforceProfileId == Guid.Empty)
            {
                return new EmployeeChildSummaryResponse();
            }

            var workforceProfileId = employee.WorkforceProfileId;

            var organizationQuery = _dbContext.Set<WfpOrganizationAssignment>()
                .AsNoTracking()
                .Where(x =>
                    x.WorkforceProfileId == workforceProfileId &&
                    !x.IsDelete);

            return new EmployeeChildSummaryResponse
            {
                OrganizationCount = await organizationQuery.CountAsync(),
                ActiveOrganizationCount = await organizationQuery.CountAsync(x => x.IsActive),
                PrimaryOrganizationCount = await organizationQuery.CountAsync(x => x.IsPrimary && x.IsActive),

                BankAccountCount = await _dbContext.Set<WfpBankAccount>()
                    .AsNoTracking()
                    .CountAsync(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete),

                DocumentCount = await _dbContext.Set<WfpDocument>()
                    .AsNoTracking()
                    .CountAsync(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete),

                PayrollProfileCount = await _dbContext.Set<PrlPayroll>()
                    .AsNoTracking()
                    .CountAsync(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete),

                TaxProfileCount = await _dbContext.Set<PrlTax>()
                    .AsNoTracking()
                    .CountAsync(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete),

                InsuranceProfileCount = await _dbContext.Set<PrlInsurance>()
                    .AsNoTracking()
                    .CountAsync(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete),

                TransportAllowanceProfileCount = await _dbContext.Set<PrlTransportAllowance>()
                    .AsNoTracking()
                    .CountAsync(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete),

                TransportAllowanceTransactionCount = await _dbContext.Set<PrlTransportAllowanceTransaction>()
                    .AsNoTracking()
                    .CountAsync(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete),

                LeaveCount = 0,

                ShiftAssignmentCount = await _dbContext.Set<WfpWorkScheduleAssignment>()
                    .AsNoTracking()
                    .CountAsync(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete),

                AttendanceCount = await _dbContext.Set<HrdAttendance>()
                    .AsNoTracking()
                    .CountAsync(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete),

                SalaryCount = 0,

                TrainingCount = await _dbContext.Set<WfpTrainingRecord>()
                    .AsNoTracking()
                    .CountAsync(x => x.WorkforceProfileId == workforceProfileId && !x.IsDelete),

                WarningLetterCount = 0,
                PerformanceReviewCount = 0
            };
        }

        private async Task<(bool IsValid, string? ErrorMessage)> ValidateEmployeeMasterReferencesAsync(
            Guid workforceTypeId,
            Guid employeeCategoryId,
            Guid employmentTypeId,
            Guid employmentStatusId,
            Guid? contractTypeId,
            Guid? workerSourceId,
            Guid? professionId,
            Guid? jobFamilyId,
            DateTime? contractEndDate)
        {
            if (workforceTypeId == Guid.Empty)
                return (false, "Jenis tenaga kerja wajib dipilih.");

            var workforceTypeExists = await _dbContext.Set<MstWorkforceType>()
                .AsNoTracking()
                .AnyAsync(x => x.Id == workforceTypeId && x.IsActive && !x.IsDelete);

            if (!workforceTypeExists)
                return (false, "Jenis tenaga kerja tidak ditemukan atau sudah tidak aktif.");

            if (employeeCategoryId == Guid.Empty)
                return (false, "Kategori pegawai wajib dipilih.");

            var employeeCategory = await _dbContext.Set<MstEmployeeCategory>()
                .AsNoTracking()
                .Where(x => x.Id == employeeCategoryId && x.IsActive && !x.IsDelete)
                .Select(x => new { x.WorkforceTypeId })
                .FirstOrDefaultAsync();

            if (employeeCategory == null)
                return (false, "Kategori pegawai tidak ditemukan atau sudah tidak aktif.");

            if (employeeCategory.WorkforceTypeId.HasValue &&
                employeeCategory.WorkforceTypeId.Value != workforceTypeId)
            {
                return (false, "Kategori pegawai tidak sesuai dengan jenis tenaga kerja yang dipilih.");
            }

            var employmentType = await _dbContext.Set<MstEmploymentType>()
                .AsNoTracking()
                .Where(x => x.Id == employmentTypeId && x.IsActive && !x.IsDelete)
                .Select(x => new { x.RequiresContractEndDate })
                .FirstOrDefaultAsync();

            if (employmentType == null)
                return (false, "Jenis kepegawaian tidak ditemukan atau sudah tidak aktif.");

            if (employmentType.RequiresContractEndDate && !contractEndDate.HasValue)
                return (false, "Tanggal akhir kontrak wajib diisi untuk jenis kepegawaian yang dipilih.");

            var employmentStatusExists = await _dbContext.Set<MstEmploymentStatus>()
                .AsNoTracking()
                .AnyAsync(x => x.Id == employmentStatusId && x.IsActive && !x.IsDelete);

            if (!employmentStatusExists)
                return (false, "Status kepegawaian tidak ditemukan atau sudah tidak aktif.");

            if (contractTypeId.HasValue && contractTypeId.Value != Guid.Empty)
            {
                var contractType = await _dbContext.Set<MstContractType>()
                    .AsNoTracking()
                    .Where(x => x.Id == contractTypeId.Value && x.IsActive && !x.IsDelete)
                    .Select(x => new { x.RequiresEndDate })
                    .FirstOrDefaultAsync();

                if (contractType == null)
                    return (false, "Jenis kontrak tidak ditemukan atau sudah tidak aktif.");

                if (contractType.RequiresEndDate && !contractEndDate.HasValue)
                    return (false, "Tanggal akhir kontrak wajib diisi untuk jenis kontrak yang dipilih.");
            }

            if (workerSourceId.HasValue && workerSourceId.Value != Guid.Empty &&
                !await _dbContext.Set<MstWorkerSource>().AsNoTracking()
                    .AnyAsync(x => x.Id == workerSourceId.Value && x.IsActive && !x.IsDelete))
            {
                return (false, "Sumber tenaga kerja tidak ditemukan atau sudah tidak aktif.");
            }

            if (professionId.HasValue && professionId.Value != Guid.Empty &&
                !await _dbContext.Set<MstProfession>().AsNoTracking()
                    .AnyAsync(x => x.Id == professionId.Value && x.IsActive && !x.IsDelete))
            {
                return (false, "Profesi tidak ditemukan atau sudah tidak aktif.");
            }

            if (jobFamilyId.HasValue && jobFamilyId.Value != Guid.Empty &&
                !await _dbContext.Set<MstJobFamily>().AsNoTracking()
                    .AnyAsync(x => x.Id == jobFamilyId.Value && x.IsActive && !x.IsDelete))
            {
                return (false, "Rumpun pekerjaan tidak ditemukan atau sudah tidak aktif.");
            }

            return (true, null);
        }

        private async Task<(bool IsValid, string? ErrorMessage)> ValidateEmployeeRequestAsync(
            Guid? excludeEmployeeId,
            Guid primaryDepartmentId,
            Guid primaryPositionId,
            Guid? countryId,
            Guid? provinceId,
            Guid? cityId,
            Guid? districtId,
            Guid? postalCodeId,
            string? identityNumber,
            string? phoneNumber,
            string? whatsAppNumber,
            string? emergencyContactPhone,
            string? email,
            string? identityType = null)
        {
            if (primaryDepartmentId == Guid.Empty)
            {
                return (false, "Primary department wajib dipilih.");
            }

            if (primaryPositionId == Guid.Empty)
            {
                return (false, "Primary position wajib dipilih.");
            }

            var departmentExists = await _dbContext.MstDepartments
                .AsNoTracking()
                .AnyAsync(x => x.Id == primaryDepartmentId && x.IsActive && !x.IsDelete);

            if (!departmentExists)
            {
                return (false, "Primary department tidak valid atau tidak aktif.");
            }

            var positionExists = await _dbContext.MstPositions
                .AsNoTracking()
                .AnyAsync(x =>
                    x.Id == primaryPositionId &&
                    x.DepartmentId == primaryDepartmentId &&
                    x.IsActive &&
                    !x.IsDelete);

            if (!positionExists)
            {
                return (false, "Primary position tidak valid, tidak aktif, atau tidak sesuai department.");
            }

            var regionValidation = await ValidateRegionAsync(
                countryId,
                provinceId,
                cityId,
                districtId,
                postalCodeId);

            if (!regionValidation.IsValid)
            {
                return regionValidation;
            }

            // BE-HRD-387: bentuk normal nomor identitas mengikuti resolver identitas (NIK = digit,
            // paspor = huruf besar tanpa spasi), sehingga pencocokan lintas peran memakai nilai yang sama.
            // Format NIK/paspor divalidasi resolver (IsValidIdentity) sebelum data ditulis.
            var normalizedIdentityNumber = _identityResolver.NormalizeIdentityNumber(identityType, identityNumber);
            var normalizedPhoneNumber = NormalizeDigitsOnly(phoneNumber);
            var normalizedWhatsAppNumber = NormalizeDigitsOnly(whatsAppNumber);
            var normalizedEmergencyContactPhone = NormalizeDigitsOnly(emergencyContactPhone);
            var normalizedEmail = NormalizeNullableText(email);

            if (!string.IsNullOrWhiteSpace(normalizedPhoneNumber) &&
                normalizedPhoneNumber.Length > 13)
            {
                return (false, "Nomor telepon maksimal 13 digit.");
            }

            if (!string.IsNullOrWhiteSpace(normalizedWhatsAppNumber) &&
                normalizedWhatsAppNumber.Length > 13)
            {
                return (false, "Nomor WhatsApp maksimal 13 digit.");
            }

            if (!string.IsNullOrWhiteSpace(normalizedEmergencyContactPhone) &&
                normalizedEmergencyContactPhone.Length > 13)
            {
                return (false, "Nomor telepon kontak darurat maksimal 13 digit.");
            }

            if (!string.IsNullOrWhiteSpace(normalizedIdentityNumber))
            {
                var exists = await _dbContext.Set<MstEmployee>()
                    .AnyAsync(x =>
                        x.Id != excludeEmployeeId &&
                        x.IdentityNumber == normalizedIdentityNumber &&
                        !x.IsDelete);

                if (exists)
                {
                    return (false, "Nomor identitas sudah digunakan.");
                }
            }

            if (!string.IsNullOrWhiteSpace(normalizedEmail))
            {
                var emailLower = normalizedEmail.ToLower();

                var exists = await _dbContext.Set<MstEmployee>()
                    .AnyAsync(x =>
                        x.Id != excludeEmployeeId &&
                        x.Email != null &&
                        x.Email.ToLower() == emailLower &&
                        !x.IsDelete);

                if (exists)
                {
                    return (false, "Email sudah digunakan.");
                }
            }

            return (true, null);
        }

        private async Task<(bool IsValid, string? ErrorMessage, Guid? HospitalSiteId, Guid? OrganizationUnitId)>
            ValidateInitialPlacementSiteUnitAsync(Guid? hospitalSiteId, Guid? organizationUnitId)
        {
            var normalizedSiteId = NormalizeNullableGuid(hospitalSiteId);
            var normalizedUnitId = NormalizeNullableGuid(organizationUnitId);

            if (!normalizedSiteId.HasValue && !normalizedUnitId.HasValue)
            {
                return (true, null, null, null);
            }

            if (normalizedSiteId.HasValue)
            {
                var siteExists = await _dbContext.Set<MstHospitalSite>()
                    .AsNoTracking()
                    .AnyAsync(x => x.Id == normalizedSiteId.Value && x.IsActive && !x.IsDelete);
                if (!siteExists)
                {
                    return (false, "Rumah sakit tidak ditemukan atau tidak aktif.", null, null);
                }
            }

            if (normalizedUnitId.HasValue)
            {
                var unit = await _dbContext.Set<MstOrganizationUnit>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == normalizedUnitId.Value && x.IsActive && !x.IsDelete);
                if (unit == null)
                {
                    return (false, "Unit/ruangan tidak ditemukan atau tidak aktif.", null, null);
                }

                if (normalizedSiteId.HasValue)
                {
                    if (unit.HospitalSiteId != normalizedSiteId.Value)
                    {
                        return (false, "Unit tidak berada di rumah sakit yang dipilih.", null, null);
                    }
                }
                else if (unit.HospitalSiteId.HasValue)
                {
                    var unitSiteExists = await _dbContext.Set<MstHospitalSite>()
                        .AsNoTracking()
                        .AnyAsync(x => x.Id == unit.HospitalSiteId.Value && x.IsActive && !x.IsDelete);
                    if (!unitSiteExists)
                    {
                        return (false, "Rumah sakit tidak ditemukan atau tidak aktif.", null, null);
                    }

                    normalizedSiteId = unit.HospitalSiteId.Value;
                }
            }

            return (true, null, normalizedSiteId, normalizedUnitId);
        }

        private async Task EnsureWorkforcePrimaryOrganizationAssignmentAsync(
    MstEmployee employee,
    DateTime now,
    Guid actorUserId)
        {
            if (employee.WorkforceProfileId == Guid.Empty)
            {
                return;
            }

            var workforceProfileId = employee.WorkforceProfileId;

            var currentPrimaries = await _dbContext.Set<WfpOrganizationAssignment>()
                .Where(x =>
                    x.WorkforceProfileId == workforceProfileId &&
                    x.IsPrimary &&
                    !x.IsDelete)
                .ToListAsync();

            // PLAN-REPAIR-051 M23: pegawai yang pernah mutasi punya beberapa baris penempatan dengan unit dan jabatan yang sama.
            // Bila penempatan aktifnya sudah cocok, riwayat tidak disentuh. Sebelumnya baris lama dihidupkan kembali, sehingga
            // penyimpanan ditolak (satu penempatan utama aktif) atau tanggal riwayatnya tertimpa.
            if (employee.IsActive && currentPrimaries.Any(x =>
                    x.IsActive && x.DepartmentId == employee.PrimaryDepartmentId && x.PositionId == employee.PrimaryPositionId))
            {
                return;
            }

            foreach (var item in currentPrimaries)
            {
                item.IsPrimary = false;
                item.UpdateDateTime = now;
                item.UpdateBy = actorUserId;
            }

            var existing = await _dbContext.Set<WfpOrganizationAssignment>()
                .Where(x =>
                    x.WorkforceProfileId == workforceProfileId &&
                    x.DepartmentId == employee.PrimaryDepartmentId &&
                    x.PositionId == employee.PrimaryPositionId &&
                    !x.IsDelete)
                .OrderByDescending(x => x.IsActive)
                .ThenByDescending(x => x.EffectiveStartDate)
                .FirstOrDefaultAsync();

            if (existing == null)
            {
                existing = new WfpOrganizationAssignment
                {
                    Id = Guid.NewGuid(),
                    WorkforceProfileId = workforceProfileId,
                    DepartmentId = employee.PrimaryDepartmentId,
                    PositionId = employee.PrimaryPositionId,
                    IsPrimary = true,
                    IsActive = employee.IsActive,
                    EffectiveStartDate = employee.JoinDate.Date,
                    EffectiveEndDate = null,
                    Description = "Primary organization assignment synced from employee update",
                    CreateDateTime = now,
                    CreateBy = actorUserId,
                    IsDelete = false,
                    IsCancel = false
                };

                _dbContext.Set<WfpOrganizationAssignment>().Add(existing);
            }
            else
            {
                existing.IsPrimary = true;
                existing.IsActive = employee.IsActive;
                existing.EffectiveStartDate = employee.JoinDate.Date;
                existing.EffectiveEndDate = null;
                existing.Description = "Primary organization assignment synced from employee update";
                existing.IsCancel = false;
                existing.CancelDateTime = null;
                existing.CancelBy = Guid.Empty;
                existing.UpdateDateTime = now;
                existing.UpdateBy = actorUserId;
            }
        }

        private async Task<(bool IsValid, string? ErrorMessage)> ValidateRegionAsync(
            Guid? countryId,
            Guid? provinceId,
            Guid? cityId,
            Guid? districtId,
            Guid? postalCodeId)
        {
            countryId = NormalizeNullableGuid(countryId);
            provinceId = NormalizeNullableGuid(provinceId);
            cityId = NormalizeNullableGuid(cityId);
            districtId = NormalizeNullableGuid(districtId);
            postalCodeId = NormalizeNullableGuid(postalCodeId);

            if (provinceId.HasValue && !countryId.HasValue)
            {
                return (false, "Country wajib dipilih jika province diisi.");
            }

            if (cityId.HasValue && !provinceId.HasValue)
            {
                return (false, "Province wajib dipilih jika city diisi.");
            }

            if (districtId.HasValue && !cityId.HasValue)
            {
                return (false, "City wajib dipilih jika district diisi.");
            }

            if (postalCodeId.HasValue && !districtId.HasValue)
            {
                return (false, "District wajib dipilih jika postal code diisi.");
            }

            if (countryId.HasValue)
            {
                var exists = await _dbContext.MstCountries
                    .AsNoTracking()
                    .AnyAsync(x => x.Id == countryId.Value && x.IsActive && !x.IsDelete);

                if (!exists)
                {
                    return (false, "Country tidak valid atau tidak aktif.");
                }
            }

            if (provinceId.HasValue)
            {
                var exists = await _dbContext.MstProvinces
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.Id == provinceId.Value &&
                        x.CountryId == countryId!.Value &&
                        x.IsActive &&
                        !x.IsDelete);

                if (!exists)
                {
                    return (false, "Province tidak valid, tidak aktif, atau tidak sesuai country.");
                }
            }

            if (cityId.HasValue)
            {
                var exists = await _dbContext.MstCities
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.Id == cityId.Value &&
                        x.ProvinceId == provinceId!.Value &&
                        x.IsActive &&
                        !x.IsDelete);

                if (!exists)
                {
                    return (false, "City tidak valid, tidak aktif, atau tidak sesuai province.");
                }
            }

            if (districtId.HasValue)
            {
                var exists = await _dbContext.MstDistricts
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.Id == districtId.Value &&
                        x.CityId == cityId!.Value &&
                        x.IsActive &&
                        !x.IsDelete);

                if (!exists)
                {
                    return (false, "District tidak valid, tidak aktif, atau tidak sesuai city.");
                }
            }

            if (postalCodeId.HasValue)
            {
                var exists = await _dbContext.MstPostalCodes
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.Id == postalCodeId.Value &&
                        x.DistrictId == districtId!.Value &&
                        x.IsActive &&
                        !x.IsDelete);

                if (!exists)
                {
                    return (false, "Postal code tidak valid, tidak aktif, atau tidak sesuai district.");
                }
            }

            return (true, null);
        }

        private static (int PageNumber, int PageSize) NormalizePaging(int pageNumber, int pageSize)
        {
            pageNumber = pageNumber <= 0 ? 1 : pageNumber;
            pageSize = pageSize <= 0 ? 25 : pageSize;
            pageSize = pageSize > 100 ? 100 : pageSize;

            return (pageNumber, pageSize);
        }

        private static DateRangeResolveResult ResolveDateRange(
            DateTime? startDate,
            DateTime? endDate,
            string? period)
        {
            var selectedPeriod = period?.Trim().ToLower();
            var today = AppDateTimeHelper.OperationalDate();

            DateTime? start = null;
            DateTime? endExclusive = null;

            switch (selectedPeriod)
            {
                case null:
                case "":
                case "custom":
                    if (startDate.HasValue)
                    {
                        start = DateTime.SpecifyKind(startDate.Value.Date, DateTimeKind.Utc);
                    }

                    if (endDate.HasValue)
                    {
                        endExclusive = DateTime.SpecifyKind(endDate.Value.Date.AddDays(1), DateTimeKind.Utc);
                    }

                    break;

                case "today":
                    start = today;
                    endExclusive = today.AddDays(1);
                    break;

                case "yesterday":
                    start = today.AddDays(-1);
                    endExclusive = today;
                    break;

                case "last7days":
                    start = today.AddDays(-6);
                    endExclusive = today.AddDays(1);
                    break;

                case "last30days":
                    start = today.AddDays(-29);
                    endExclusive = today.AddDays(1);
                    break;

                case "last90days":
                    start = today.AddDays(-89);
                    endExclusive = today.AddDays(1);
                    break;

                case "thismonth":
                    start = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                    endExclusive = start.Value.AddMonths(1);
                    break;

                case "lastmonth":
                    var thisMonth = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                    start = thisMonth.AddMonths(-1);
                    endExclusive = thisMonth;
                    break;

                case "thisyear":
                    start = new DateTime(today.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                    endExclusive = start.Value.AddYears(1);
                    break;

                default:
                    return DateRangeResolveResult.Invalid(
                        $"period '{period}' tidak valid. Gunakan endpoint filters/metadata untuk melihat daftar period yang tersedia."
                    );
            }

            if (start.HasValue && endExclusive.HasValue && start.Value >= endExclusive.Value)
            {
                return DateRangeResolveResult.Invalid(
                    "startDate tidak boleh lebih besar atau sama dengan endDate."
                );
            }

            return DateRangeResolveResult.Valid(start, endExclusive);
        }

        private static IOrderedQueryable<MstEmployee> ApplyEmployeeSorting(
            IQueryable<MstEmployee> query,
            string? sortBy,
            string? sortDirection)
        {
            var field = NormalizeSortBy(sortBy);
            var desc = IsDescending(sortDirection);

            return field switch
            {
                "employeecode" => desc
                    ? query.OrderByDescending(x => x.EmployeeCode).ThenBy(x => x.FullName)
                    : query.OrderBy(x => x.EmployeeCode).ThenBy(x => x.FullName),

                "employeenumber" => desc
                    ? query.OrderByDescending(x => x.EmployeeNumber).ThenBy(x => x.FullName)
                    : query.OrderBy(x => x.EmployeeNumber).ThenBy(x => x.FullName),

                "fullname" => desc
                    ? query.OrderByDescending(x => x.FullName).ThenBy(x => x.EmployeeCode)
                    : query.OrderBy(x => x.FullName).ThenBy(x => x.EmployeeCode),

                "departmentname" => desc
                    ? query.OrderByDescending(x => x.PrimaryDepartment != null ? x.PrimaryDepartment.DepartmentName : string.Empty).ThenBy(x => x.FullName)
                    : query.OrderBy(x => x.PrimaryDepartment != null ? x.PrimaryDepartment.DepartmentName : string.Empty).ThenBy(x => x.FullName),

                "positionname" => desc
                    ? query.OrderByDescending(x => x.PrimaryPosition != null ? x.PrimaryPosition.PositionName : string.Empty).ThenBy(x => x.FullName)
                    : query.OrderBy(x => x.PrimaryPosition != null ? x.PrimaryPosition.PositionName : string.Empty).ThenBy(x => x.FullName),

                "joindate" => desc
                    ? query.OrderByDescending(x => x.JoinDate).ThenBy(x => x.FullName)
                    : query.OrderBy(x => x.JoinDate).ThenBy(x => x.FullName),

                "isactive" => desc
                    ? query.OrderByDescending(x => x.IsActive).ThenBy(x => x.FullName)
                    : query.OrderBy(x => x.IsActive).ThenBy(x => x.FullName),

                _ => desc
                    ? query.OrderByDescending(x => x.CreateDateTime).ThenBy(x => x.FullName)
                    : query.OrderBy(x => x.CreateDateTime).ThenBy(x => x.FullName)
            };
        }

        private static string NormalizeSortBy(string? sortBy)
        {
            return string.IsNullOrWhiteSpace(sortBy)
                ? "createdatetime"
                : sortBy.Trim().Replace("_", string.Empty).ToLower();
        }

        private static bool IsDescending(string? sortDirection)
        {
            return !string.Equals(
                sortDirection?.Trim(),
                "asc",
                StringComparison.OrdinalIgnoreCase
            );
        }

        private static List<EmployeeCustomPeriodOptionResponse> BuildCustomPeriodOptions()
        {
            return new List<EmployeeCustomPeriodOptionResponse>
            {
                new()
                {
                    Value = "custom",
                    Label = "Custom Date Range",
                    Description = "Frontend mengirim startDate dan/atau endDate manual. Format tanggal: yyyy-MM-dd.",
                    UsesStartDate = true,
                    UsesEndDate = true
                },
                new()
                {
                    Value = "today",
                    Label = "Hari Ini",
                    Description = "Filter data yang dibuat hari ini berdasarkan waktu UTC.",
                    UsesStartDate = false,
                    UsesEndDate = false
                },
                new()
                {
                    Value = "yesterday",
                    Label = "Kemarin",
                    Description = "Filter data yang dibuat kemarin berdasarkan waktu UTC.",
                    UsesStartDate = false,
                    UsesEndDate = false
                },
                new()
                {
                    Value = "last7days",
                    Label = "7 Hari Terakhir",
                    Description = "Filter data dari 7 hari terakhir termasuk hari ini.",
                    UsesStartDate = false,
                    UsesEndDate = false
                },
                new()
                {
                    Value = "last30days",
                    Label = "30 Hari Terakhir",
                    Description = "Filter data dari 30 hari terakhir termasuk hari ini.",
                    UsesStartDate = false,
                    UsesEndDate = false
                },
                new()
                {
                    Value = "last90days",
                    Label = "90 Hari Terakhir",
                    Description = "Filter data dari 90 hari terakhir termasuk hari ini.",
                    UsesStartDate = false,
                    UsesEndDate = false
                },
                new()
                {
                    Value = "thismonth",
                    Label = "Bulan Ini",
                    Description = "Filter data dari tanggal 1 bulan berjalan sampai akhir bulan berjalan.",
                    UsesStartDate = false,
                    UsesEndDate = false
                },
                new()
                {
                    Value = "lastmonth",
                    Label = "Bulan Lalu",
                    Description = "Filter data dari tanggal 1 bulan lalu sampai akhir bulan lalu.",
                    UsesStartDate = false,
                    UsesEndDate = false
                },
                new()
                {
                    Value = "thisyear",
                    Label = "Tahun Ini",
                    Description = "Filter data dari tanggal 1 Januari tahun berjalan sampai akhir tahun berjalan.",
                    UsesStartDate = false,
                    UsesEndDate = false
                }
            };
        }

        private static List<EmployeeQueryParameterInfoResponse> BuildQueryParameterInfo()
        {
            return new List<EmployeeQueryParameterInfoResponse>
            {
                new()
                {
                    Name = "startDate",
                    Type = "date",
                    Description = "Tanggal mulai filter berdasarkan CreateDateTime. Digunakan jika period kosong atau custom.",
                    Example = "2026-01-01"
                },
                new()
                {
                    Name = "endDate",
                    Type = "date",
                    Description = "Tanggal akhir filter berdasarkan CreateDateTime. Digunakan jika period kosong atau custom.",
                    Example = "2026-01-31"
                },
                new()
                {
                    Name = "period",
                    Type = "string",
                    Description = "Pilihan periode cepat. Jika period selain custom diisi, startDate dan endDate akan diabaikan.",
                    Example = "last30days"
                },
                new()
                {
                    Name = "departmentId",
                    Type = "guid",
                    Description = "Relasi filter 1: filter berdasarkan primary department."
                },
                new()
                {
                    Name = "positionId",
                    Type = "guid",
                    Description = "Relasi filter 2: filter berdasarkan primary position."
                },
                new()
                {
                    Name = "isActive",
                    Type = "boolean",
                    Description = "Filter status aktif employee.",
                    Example = "true"
                },
                new()
                {
                    Name = "search",
                    Type = "string",
                    Description = "Pencarian employee code, employee number, nama, email, phone, department, dan position.",
                    Example = "budi"
                },
                new()
                {
                    Name = "sortBy",
                    Type = "string",
                    Description = "Field sorting. Nilai tersedia dari SortOptions.",
                    Example = "fullName"
                },
                new()
                {
                    Name = "sortDirection",
                    Type = "string",
                    Description = "Arah sorting: asc atau desc.",
                    Example = "asc"
                },
                new()
                {
                    Name = "pageNumber",
                    Type = "integer",
                    Description = "Nomor halaman. Minimal 1.",
                    Example = "1"
                },
                new()
                {
                    Name = "pageSize",
                    Type = "integer",
                    Description = "Jumlah data per halaman. Maksimal 100.",
                    Example = "25"
                }
            };
        }

        private static List<EmployeeFormFieldMetadataResponse> BuildCreateEmployeeFieldMetadata()
        {
            var fields = BuildEmployeeFieldMetadata(isUpdate: false);

            // PLANNING_PELENGKAPAN_DATA_SELURUH_PEGAWAI Fase 6: RS & unit penempatan awal (opsional, khusus tambah pegawai).
            fields.Add(new EmployeeFormFieldMetadataResponse
            {
                Name = "hospitalSiteId",
                Label = "Rumah Sakit",
                Section = "Organisasi",
                InputType = "select",
                IsRequiredOnCreate = false,
                IsRequiredOnUpdate = false,
                RequiredType = "Optional",
                OptionsSource = "organization.hospitalSites.options",
                Description = "Rumah sakit penempatan awal (opsional).",
                SortOrder = 303
            });

            fields.Add(new EmployeeFormFieldMetadataResponse
            {
                Name = "organizationUnitId",
                Label = "Unit / Ruangan",
                Section = "Organisasi",
                InputType = "select",
                IsRequiredOnCreate = false,
                IsRequiredOnUpdate = false,
                RequiredType = "Optional",
                DependsOn = "hospitalSiteId",
                OptionsSource = "organization.organizationUnits.options",
                Description = "Unit atau ruangan penempatan awal (opsional, difilter menurut rumah sakit).",
                SortOrder = 304
            });

            return fields;
        }

        private static List<EmployeeFormFieldMetadataResponse> BuildUpdateEmployeeFieldMetadata()
        {
            var fields = BuildEmployeeFieldMetadata(isUpdate: true);

            fields.Add(new EmployeeFormFieldMetadataResponse
            {
                Name = "isActive",
                Label = "Status Aktif",
                Section = "Status",
                InputType = "boolean",
                IsRequiredOnCreate = false,
                IsRequiredOnUpdate = true,
                RequiredType = "Required",
                Description = "Status aktif employee.",
                Example = "true",
                SortOrder = 900
            });

            fields.Add(new EmployeeFormFieldMetadataResponse
            {
                Name = "resignDate",
                Label = "Tanggal Resign",
                Section = "Status",
                InputType = "date",
                IsRequiredOnCreate = false,
                IsRequiredOnUpdate = false,
                RequiredType = "Optional",
                Description = "Diisi jika employee resign atau dinonaktifkan.",
                Example = "2026-05-07",
                SortOrder = 901
            });

            fields.Add(new EmployeeFormFieldMetadataResponse
            {
                Name = "resignReason",
                Label = "Alasan Resign",
                Section = "Status",
                InputType = "textarea",
                IsRequiredOnCreate = false,
                IsRequiredOnUpdate = false,
                RequiredType = "Optional",
                MaxLength = 250,
                DependsOn = "resignDate",
                Description = "Alasan resign atau nonaktif.",
                Example = "Mengundurkan diri.",
                SortOrder = 902
            });

            return fields.OrderBy(x => x.SortOrder).ToList();
        }

        private static List<EmployeeFormFieldMetadataResponse> BuildEmployeeFieldMetadata(bool isUpdate)
        {
            return new List<EmployeeFormFieldMetadataResponse>
            {
                new()
                {
                    Name = "fullName",
                    Label = "Nama Lengkap",
                    Section = "Identitas Utama",
                    InputType = "text",
                    IsRequiredOnCreate = true,
                    IsRequiredOnUpdate = true,
                    RequiredType = "Required",
                    MaxLength = 200,
                    Description = "Nama lengkap employee.",
                    Example = "Maya Lestari",
                    SortOrder = 1
                },
                new()
                {
                    Name = "nickName",
                    Label = "Nama Panggilan",
                    Section = "Identitas Utama",
                    InputType = "text",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    MaxLength = 100,
                    Example = "Maya",
                    SortOrder = 2
                },
                new()
                {
                    Name = "gender",
                    Label = "Jenis Kelamin",
                    Section = "Identitas Utama",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    OptionsSource = "genderOptions",
                    Example = "2",
                    SortOrder = 3
                },
                new()
                {
                    Name = "birthPlace",
                    Label = "Tempat Lahir",
                    Section = "Identitas Utama",
                    InputType = "text",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    MaxLength = 100,
                    Example = "Bandung",
                    SortOrder = 4
                },
                new()
                {
                    Name = "birthDate",
                    Label = "Tanggal Lahir",
                    Section = "Identitas Utama",
                    InputType = "date",
                    IsRequiredOnCreate = true,
                    IsRequiredOnUpdate = true,
                    RequiredType = "Required",
                    Description = "Tanggal lahir wajib diisi. Digunakan juga untuk password awal akun login dengan format ddMMMyyyy.",
                    Example = "2025-01-01",
                    SortOrder = 5
                },
                new()
                {
                    Name = "religion",
                    Label = "Agama",
                    Section = "Identitas Utama",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    OptionsSource = "religionOptions",
                    Example = "1",
                    SortOrder = 6
                },
                new()
                {
                    Name = "maritalStatus",
                    Label = "Status Pernikahan",
                    Section = "Identitas Utama",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    OptionsSource = "maritalStatusOptions",
                    Example = "1",
                    SortOrder = 7
                },
                new()
                {
                    Name = "bloodType",
                    Label = "Golongan Darah",
                    Section = "Identitas Utama",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    OptionsSource = "bloodTypeOptions",
                    Example = "1",
                    SortOrder = 8
                },
                new()
                {
                    Name = "identityType",
                    Label = "Tipe Identitas",
                    Section = "Identitas Legal & Kontak",
                    InputType = "text",
                    IsRequiredOnCreate = true,
                    IsRequiredOnUpdate = true,
                    RequiredType = "Required",
                    MaxLength = 50,
                    Example = "KTP",
                    SortOrder = 101
                },
                new()
                {
                    Name = "identityNumber",
                    Label = "Nomor Identitas",
                    Section = "Identitas Legal & Kontak",
                    InputType = "text",
                    IsRequiredOnCreate = true,
                    IsRequiredOnUpdate = true,
                    RequiredType = "Required",
                    MaxLength = 16,
                    ValidationRule = "digits:16;unique",
                    Description = "Nomor identitas wajib 16 digit dan harus unik.",
                    Example = "3273010101250005",
                    SortOrder = 102
                },
                new()
                {
                    Name = "phoneNumber",
                    Label = "Nomor Telepon",
                    Section = "Identitas Legal & Kontak",
                    InputType = "text",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    MaxLength = 13,
                    ValidationRule = "digits;max:13",
                    Description = "Nomor maksimal 13 digit.",
                    SortOrder = 103
                },
                new()
                {
                    Name = "whatsAppNumber",
                    Label = "Nomor WhatsApp",
                    Section = "Identitas Legal & Kontak",
                    InputType = "text",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    MaxLength = 13,
                    ValidationRule = "digits;max:13",
                    Description = "Nomor maksimal 13 digit.",
                    Example = "0812345678902",
                    SortOrder = 104
                },
                new()
                {
                    Name = "email",
                    Label = "Email",
                    Section = "Identitas Legal & Kontak",
                    InputType = "email",
                    IsRequiredOnCreate = true,
                    IsRequiredOnUpdate = true,
                    RequiredType = "Required",
                    MaxLength = 200,
                    ValidationRule = "email;unique",
                    Description = "Email wajib diisi dan harus unik. Digunakan juga sebagai username login.",
                    Example = "maya@admin.com",
                    SortOrder = 105
                },
                new()
                {
                    Name = "address",
                    Label = "Alamat",
                    Section = "Identitas Legal & Kontak",
                    InputType = "textarea",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    MaxLength = 500,
                    Example = "Jl. Kenanga No. 8",
                    SortOrder = 106
                },
                new()
                {
                    Name = "countryId",
                    Label = "Negara",
                    Section = "Region",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    OptionsSource = "region.countries.options",
                    SortOrder = 201
                },
                new()
                {
                    Name = "provinceId",
                    Label = "Provinsi",
                    Section = "Region",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Conditional",
                    DependsOn = "countryId",
                    OptionsSource = "region.provinces.options",
                    Description = "Wajib jika cityId diisi. Harus sesuai countryId.",
                    SortOrder = 202
                },
                new()
                {
                    Name = "cityId",
                    Label = "Kota/Kabupaten",
                    Section = "Region",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Conditional",
                    DependsOn = "provinceId",
                    OptionsSource = "region.cities.options",
                    Description = "Wajib jika districtId diisi. Harus sesuai provinceId.",
                    SortOrder = 203
                },
                new()
                {
                    Name = "districtId",
                    Label = "Kecamatan",
                    Section = "Region",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Conditional",
                    DependsOn = "cityId",
                    OptionsSource = "region.districts.options",
                    Description = "Wajib jika postalCodeId diisi. Harus sesuai cityId.",
                    SortOrder = 204
                },
                new()
                {
                    Name = "postalCodeId",
                    Label = "Kode Pos / Kelurahan",
                    Section = "Region",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    DependsOn = "districtId",
                    OptionsSource = "region.postal-codes.options",
                    Description = "Jika diisi harus sesuai districtId.",
                    SortOrder = 205
                },
                new()
                {
                    Name = "primaryDepartmentId",
                    Label = "Department Utama",
                    Section = "Organisasi",
                    InputType = "select",
                    IsRequiredOnCreate = true,
                    IsRequiredOnUpdate = true,
                    RequiredType = "Required",
                    OptionsSource = "organization.departments.options",
                    Description = "Department utama wajib dipilih.",
                    SortOrder = 301
                },
                new()
                {
                    Name = "primaryPositionId",
                    Label = "Position Utama",
                    Section = "Organisasi",
                    InputType = "select",
                    IsRequiredOnCreate = true,
                    IsRequiredOnUpdate = true,
                    RequiredType = "Required",
                    DependsOn = "primaryDepartmentId",
                    OptionsSource = "organization.positions.options",
                    Description = "Position utama wajib dipilih dan harus sesuai department.",
                    SortOrder = 302
                },
                new()
                {
                    Name = "workforceTypeId",
                    Label = "Jenis Tenaga Kerja",
                    Section = "Employment",
                    InputType = "select",
                    IsRequiredOnCreate = true,
                    IsRequiredOnUpdate = true,
                    RequiredType = "Required",
                    OptionsSource = "workforceTypeOptions",
                    SortOrder = 401
                },
                new()
                {
                    Name = "employeeCategoryId",
                    Label = "Kategori Pegawai",
                    Section = "Employment",
                    InputType = "select",
                    IsRequiredOnCreate = true,
                    IsRequiredOnUpdate = true,
                    RequiredType = "Required",
                    DependsOn = "workforceTypeId",
                    OptionsSource = "employeeCategoryOptions",
                    SortOrder = 402
                },
                new()
                {
                    Name = "employmentTypeId",
                    Label = "Jenis Kepegawaian",
                    Section = "Employment",
                    InputType = "select",
                    IsRequiredOnCreate = true,
                    IsRequiredOnUpdate = true,
                    RequiredType = "Required",
                    OptionsSource = "employmentTypeOptions",
                    SortOrder = 403
                },
                new()
                {
                    Name = "employmentStatusId",
                    Label = "Status Kepegawaian",
                    Section = "Employment",
                    InputType = "select",
                    IsRequiredOnCreate = true,
                    IsRequiredOnUpdate = true,
                    RequiredType = "Required",
                    OptionsSource = "employmentStatusOptions",
                    SortOrder = 404
                },
                new()
                {
                    Name = "contractTypeId",
                    Label = "Jenis Kontrak",
                    Section = "Employment",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    OptionsSource = "contractTypeOptions",
                    SortOrder = 405
                },
                new()
                {
                    Name = "workerSourceId",
                    Label = "Sumber Tenaga Kerja",
                    Section = "Employment",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    OptionsSource = "workerSourceOptions",
                    SortOrder = 406
                },
                new()
                {
                    Name = "professionId",
                    Label = "Profesi",
                    Section = "Employment",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    OptionsSource = "professionOptions",
                    SortOrder = 407
                },
                new()
                {
                    Name = "jobFamilyId",
                    Label = "Rumpun Pekerjaan",
                    Section = "Employment",
                    InputType = "select",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    OptionsSource = "jobFamilyOptions",
                    SortOrder = 408
                },
                new()
                {
                    Name = "gradeLevel",
                    Label = "Grade Level",
                    Section = "Employment",
                    InputType = "text",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    MaxLength = 50,
                    Example = "Staff",
                    SortOrder = 420
                },
                new()
                {
                    Name = "workLocation",
                    Label = "Lokasi Kerja",
                    Section = "Employment",
                    InputType = "text",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    MaxLength = 50,
                    Example = "RSMMC",
                    SortOrder = 421
                },
                new()
                {
                    Name = "joinDate",
                    Label = "Tanggal Bergabung",
                    Section = "Employment",
                    InputType = "date",
                    IsRequiredOnCreate = true,
                    IsRequiredOnUpdate = true,
                    RequiredType = "Required",
                    Example = "2026-05-07",
                    SortOrder = 422
                },
                new()
                {
                    Name = "probationEndDate",
                    Label = "Tanggal Selesai Probation",
                    Section = "Employment",
                    InputType = "date",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    Example = "2026-08-07",
                    SortOrder = 423
                },
                new()
                {
                    Name = "contractStartDate",
                    Label = "Tanggal Mulai Kontrak",
                    Section = "Employment",
                    InputType = "date",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    Example = "2026-05-07",
                    SortOrder = 424
                },
                new()
                {
                    Name = "contractEndDate",
                    Label = "Tanggal Akhir Kontrak",
                    Section = "Employment",
                    InputType = "date",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    Example = "2027-05-06",
                    SortOrder = 425
                },
                new()
                {
                    Name = "emergencyContactName",
                    Label = "Nama Kontak Darurat",
                    Section = "Emergency Contact",
                    InputType = "text",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    MaxLength = 200,
                    Example = "Hendra Lestari",
                    SortOrder = 501
                },
                new()
                {
                    Name = "emergencyContactRelation",
                    Label = "Hubungan Kontak Darurat",
                    Section = "Emergency Contact",
                    InputType = "text",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    MaxLength = 50,
                    Example = "Ayah",
                    SortOrder = 502
                },
                new()
                {
                    Name = "emergencyContactPhone",
                    Label = "Telepon Kontak Darurat",
                    Section = "Emergency Contact",
                    InputType = "text",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    MaxLength = 13,
                    ValidationRule = "digits:13",
                    Example = "0812345678912",
                    SortOrder = 503
                },
                new()
                {
                    Name = "emergencyContactAddress",
                    Label = "Alamat Kontak Darurat",
                    Section = "Emergency Contact",
                    InputType = "textarea",
                    IsRequiredOnCreate = false,
                    IsRequiredOnUpdate = false,
                    RequiredType = "Optional",
                    MaxLength = 500,
                    Example = "Jl. Kenanga No. 8",
                    SortOrder = 504
                }
            }
            .OrderBy(x => x.SortOrder)
            .ToList();
        }

        private async Task PopulateEmployeeMasterOptionsAsync(EmployeeFilterMetadataResponse result)
        {
            result.WorkforceTypeOptions = await _dbContext.Set<MstWorkforceType>()
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.WorkforceTypeName)
                .Select(x => new EmployeeMasterOptionResponse
                {
                    Value = x.Id,
                    Code = x.WorkforceTypeCode,
                    Name = x.WorkforceTypeName,
                    Label = x.WorkforceTypeName
                })
                .ToListAsync();

            result.EmployeeCategoryOptions = await _dbContext.Set<MstEmployeeCategory>()
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.EmployeeCategoryName)
                .Select(x => new EmployeeMasterOptionResponse
                {
                    Value = x.Id,
                    Code = x.EmployeeCategoryCode,
                    Name = x.EmployeeCategoryName,
                    Label = x.EmployeeCategoryName,
                    ParentId = x.WorkforceTypeId
                })
                .ToListAsync();

            result.EmploymentTypeOptions = await _dbContext.Set<MstEmploymentType>()
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.EmploymentTypeName)
                .Select(x => new EmployeeMasterOptionResponse
                {
                    Value = x.Id,
                    Code = x.EmploymentTypeCode,
                    Name = x.EmploymentTypeName,
                    Label = x.EmploymentTypeName
                })
                .ToListAsync();

            result.EmploymentStatusOptions = await _dbContext.Set<MstEmploymentStatus>()
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.EmploymentStatusName)
                .Select(x => new EmployeeMasterOptionResponse
                {
                    Value = x.Id,
                    Code = x.EmploymentStatusCode,
                    Name = x.EmploymentStatusName,
                    Label = x.EmploymentStatusName
                })
                .ToListAsync();

            result.ContractTypeOptions = await _dbContext.Set<MstContractType>()
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.ContractTypeName)
                .Select(x => new EmployeeMasterOptionResponse
                {
                    Value = x.Id,
                    Code = x.ContractTypeCode,
                    Name = x.ContractTypeName,
                    Label = x.ContractTypeName
                })
                .ToListAsync();

            result.WorkerSourceOptions = await _dbContext.Set<MstWorkerSource>()
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.WorkerSourceName)
                .Select(x => new EmployeeMasterOptionResponse
                {
                    Value = x.Id,
                    Code = x.WorkerSourceCode,
                    Name = x.WorkerSourceName,
                    Label = x.WorkerSourceName
                })
                .ToListAsync();

            result.ProfessionOptions = await _dbContext.Set<MstProfession>()
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.CreateDateTime)
                .ThenBy(x => x.ProfessionName)
                .Select(x => new EmployeeMasterOptionResponse
                {
                    Value = x.Id,
                    Code = x.ProfessionCode,
                    Name = x.ProfessionName,
                    Label = x.ProfessionName
                })
                .ToListAsync();

            result.JobFamilyOptions = await _dbContext.Set<MstJobFamily>()
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.CreateDateTime)
                .ThenBy(x => x.JobFamilyName)
                .Select(x => new EmployeeMasterOptionResponse
                {
                    Value = x.Id,
                    Code = x.JobFamilyCode,
                    Name = x.JobFamilyName,
                    Label = x.JobFamilyName
                })
                .ToListAsync();
        }

        private static List<EmployeeEnumOptionResponse> BuildEnumOptions<TEnum>() where TEnum : struct, Enum
        {
            return Enum.GetValues<TEnum>()
                .Select(x => new EmployeeEnumOptionResponse
                {
                    Value = Convert.ToInt32(x),
                    Name = x.ToString(),
                    Label = GetEnumDisplayName(x)
                })
                .ToList();
        }

        private static string GetEnumDisplayName<TEnum>(TEnum value) where TEnum : struct, Enum
        {
            var member = typeof(TEnum).GetMember(value.ToString()).FirstOrDefault();

            if (member != null)
            {
                var displayAttribute = Attribute.GetCustomAttribute(
                    member,
                    typeof(System.ComponentModel.DataAnnotations.DisplayAttribute))
                    as System.ComponentModel.DataAnnotations.DisplayAttribute;

                var displayName = displayAttribute?.GetName();

                if (!string.IsNullOrWhiteSpace(displayName))
                {
                    return displayName;
                }
            }

            return BuildEnumLabel(value.ToString());
        }

        private static string BuildEnumLabel(string value)
        {
            return value switch
            {
                "Active" => "Aktif",
                "Inactive" => "Tidak Aktif",
                "Probation" => "Probation",
                "Suspended" => "Suspended",
                "Resigned" => "Resign",
                "Terminated" => "Diberhentikan",
                "Retired" => "Pensiun",
                "ContractEnded" => "Kontrak Berakhir",

                "Permanent" => "Permanent",
                "Contract" => "Kontrak",
                "Internship" => "Magang",
                "PartTime" => "Paruh Waktu",
                "Outsourced" => "Outsourced",
                "DailyWorker" => "Harian",
                "Consultant" => "Konsultan",
                "Volunteer" => "Relawan",

                "GeneralStaff" => "Staff Umum",
                "Nurse" => "Perawat",
                "Midwife" => "Bidan",
                "Pharmacist" => "Apoteker",
                "PharmacyTechnician" => "Tenaga Teknis Kefarmasian",
                "LaboratoryAnalyst" => "Analis Laboratorium",
                "Radiographer" => "Radiografer",
                "Physiotherapist" => "Fisioterapis",
                "Nutritionist" => "Ahli Gizi",
                "MedicalRecordStaff" => "Rekam Medis",
                "BillingStaff" => "Billing",
                "Cashier" => "Kasir",
                "Administrator" => "Administrator",
                "ITStaff" => "IT Staff",
                "FinanceStaff" => "Finance Staff",
                "HRStaff" => "HR Staff",
                "Security" => "Security",
                "CleaningService" => "Cleaning Service",
                "Driver" => "Driver",
                "Maintenance" => "Maintenance",

                "Unknown" => "Tidak Diketahui",
                "Male" => "Laki-laki",
                "Female" => "Perempuan",

                "Islam" => "Islam",
                "ProtestantChristian" => "Kristen Protestan",
                "CatholicChristian" => "Kristen Katolik",
                "Hindu" => "Hindu",
                "Buddhist" => "Buddha",
                "Confucian" => "Konghucu",
                "Other" => "Lainnya",

                "Single" => "Belum Menikah",
                "Married" => "Menikah",
                "Divorced" => "Cerai Hidup",
                "Widowed" => "Cerai Mati",
                "Separated" => "Pisah",

                "APositive" => "A+",
                "ANegative" => "A-",
                "BPositive" => "B+",
                "BNegative" => "B-",
                "ABPositive" => "AB+",
                "ABNegative" => "AB-",
                "OPositive" => "O+",
                "ONegative" => "O-",
                "NotDisclosed" => "Tidak Diinformasikan",
                _ => value
            };
        }

        private Guid GetCurrentUserId()
        {
            var userIdText =
                User.FindFirstValue("user_id") ??
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (Guid.TryParse(userIdText, out var userId))
            {
                return userId;
            }

            return Guid.Empty;
        }

        private static string? NormalizeNullableText(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        private static Guid? NormalizeNullableGuid(Guid? value)
        {
            if (!value.HasValue || value.Value == Guid.Empty)
            {
                return null;
            }

            return value.Value;
        }

        private static string? NormalizeDigitsOnly(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var digits = new string(value.Where(char.IsDigit).ToArray());

            return string.IsNullOrWhiteSpace(digits)
                ? null
                : digits;
        }

        private string GetDefaultUserProfilePhotoPath()
        {
            var configuredPath = _configuration["FileStorage:DefaultUserProfilePhotoPath"];

            return string.IsNullOrWhiteSpace(configuredPath)
                ? DefaultUserProfilePhotoPathFallback
                : configuredPath.Trim();
        }

        private sealed class DateRangeResolveResult
        {
            public bool IsValid { get; private set; }
            public string? ErrorMessage { get; private set; }
            public DateTime? Start { get; private set; }
            public DateTime? EndExclusive { get; private set; }

            public static DateRangeResolveResult Valid(DateTime? start, DateTime? endExclusive)
            {
                return new DateRangeResolveResult
                {
                    IsValid = true,
                    Start = start,
                    EndExclusive = endExclusive
                };
            }

            public static DateRangeResolveResult Invalid(string errorMessage)
            {
                return new DateRangeResolveResult
                {
                    IsValid = false,
                    ErrorMessage = errorMessage
                };
            }
        }

        private async Task<(bool IsSuccess, string? ErrorMessage, EmployeeLoginAccountResponse? Response)>
            CreateLoginAccountForEmployeeAsync(
                MstEmployee employee,
                bool isFingerprintRegistrationEnabled,
                string? fingerprintRegistrationReason,
                Guid actorUserId)
        {
            if (employee.Id == Guid.Empty)
            {
                return (false, "EmployeeId tidak valid.", null);
            }

            if (string.IsNullOrWhiteSpace(employee.Email))
            {
                return (false, "Email employee wajib diisi untuk membuat akun login.", null);
            }

            if (employee.BirthDate == default)
            {
                return (false, "BirthDate employee wajib diisi untuk generate password awal.", null);
            }

            var email = employee.Email.Trim().ToLower();

            var existingByEmail = await _userManager.FindByEmailAsync(email);

            if (existingByEmail != null)
            {
                return (false, "Email sudah digunakan oleh akun login lain.", null);
            }

            var existingByUserName = await _userManager.FindByNameAsync(email);

            if (existingByUserName != null)
            {
                return (false, "Username sudah digunakan oleh akun login lain.", null);
            }

            var existingEmployeeAccount = await _dbContext.Users
                .AsNoTracking()
                .AnyAsync(x =>
                    x.EmployeeId == employee.Id &&
                    x.UserType == UserType.Employee);

            if (existingEmployeeAccount)
            {
                return (false, "Employee ini sudah memiliki akun login.", null);
            }

            // BE-HRD-388: satu profil hanya punya satu akun login (index unik WorkforceProfileId).
            // Orang yang sudah punya akun lewat peran lain (mis. Dokter) memakai akun yang sama.
            var profileAlreadyHasAccount = await _dbContext.Users
                .AsNoTracking()
                .AnyAsync(x => x.WorkforceProfileId == employee.WorkforceProfileId);

            if (profileAlreadyHasAccount)
            {
                return (false, "Orang ini sudah memiliki akun login melalui peran lain pada profil yang sama. Gunakan akun yang ada; jangan centang pembuatan akun login.", null);
            }

            var initialPassword = GenerateInitialPasswordFromBirthDate(employee.BirthDate);

            if (string.IsNullOrWhiteSpace(initialPassword))
            {
                return (false, "Password awal gagal dibuat dari BirthDate.", null);
            }

            var now = DateTime.UtcNow;

            var user = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserCode = await GenerateUserCodeAsync(),
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                DisplayName = employee.FullName,
                UserType = UserType.Employee,
                WorkforceProfileId = employee.WorkforceProfileId,
                EmployeeId = employee.Id,
                DoctorId = null,
                ExternalUserId = null,
                PrimaryDepartmentId = employee.PrimaryDepartmentId,
                PrimaryPositionId = employee.PrimaryPositionId,
                IsGeolocationBypassEnabled = false,
                GeolocationBypassReason = null,
                GeolocationBypassUntil = null,
                IsActive = employee.IsActive,
                MustChangePassword = true,
                AccessValidUntil = null,
                CreateDateTime = now,
                ProfilePhotoPath = GetDefaultUserProfilePhotoPath(),
                IsFingerprintRegistrationEnabled = isFingerprintRegistrationEnabled,
                FingerprintRegistrationReason = isFingerprintRegistrationEnabled
                    ? NormalizeNullableText(fingerprintRegistrationReason)
                    : null,
                FingerprintRegistrationEnabledAt = isFingerprintRegistrationEnabled
                    ? now
                    : null,
                FingerprintRegistrationEnabledByUserId = isFingerprintRegistrationEnabled
                    ? actorUserId
                    : null
            };

            var createResult = await _userManager.CreateAsync(user, initialPassword);

            if (!createResult.Succeeded)
            {
                var errors = string.Join("; ", createResult.Errors.Select(x => x.Description));

                return (false, $"Akun login gagal dibuat: {errors}", null);
            }

            var response = new EmployeeLoginAccountResponse
            {
                IsCreated = true,
                UserId = user.Id,
                UserCode = user.UserCode,
                UserName = user.UserName,
                Email = user.Email,
                DisplayName = user.DisplayName,
                UserType = user.UserType,
                InitialPassword = initialPassword,
                MustChangePassword = user.MustChangePassword,
                ProfilePhotoPath = user.ProfilePhotoPath,
                IsFingerprintRegistrationEnabled = user.IsFingerprintRegistrationEnabled,
                FingerprintRegistrationReason = user.FingerprintRegistrationReason,
                FingerprintRegistrationEnabledAt = user.FingerprintRegistrationEnabledAt,
                Message = "Akun login employee berhasil dibuat. Password awal wajib diganti saat login pertama."
            };

            return (true, null, response);
        }

        /// <summary>
        /// Menyelaraskan proyeksi otorisasi dari penempatan organisasi yang otoritatif.
        ///
        /// Sebelum Phase A0 method ini menulis langsung ke AspNetUserOrganization dan hanya untuk
        /// penempatan primary. Akibatnya penempatan sekunder tidak pernah memberi izin, penempatan
        /// lama tidak pernah ditutup saat pegawai pindah, dan baris yang sudah dihapus dihidupkan
        /// kembali begitu data pegawai disunting.
        /// </summary>
        private Task SyncUserOrganizationProjectionAsync(Guid workforceProfileId, Guid actorUserId) =>
            workforceProfileId == Guid.Empty
                ? Task.CompletedTask
                : _authorizationProjection.ReconcileWorkforceProfileAsync(workforceProfileId, actorUserId);
        private async Task<string> GenerateUserCodeAsync()
        {
            const string prefix = $"USR-{HospitalCode}-";

            var totalData = await _dbContext.Users
                .IgnoreQueryFilters()
                .CountAsync();

            var nextNumber = totalData + 1;

            while (true)
            {
                var userCode = $"{prefix}{nextNumber.ToString("D5")}";

                var exists = await _dbContext.Users
                    .AnyAsync(x => x.UserCode == userCode);

                if (!exists)
                {
                    return userCode;
                }

                nextNumber++;
            }
        }

        private static string GenerateInitialPasswordFromBirthDate(DateTime birthDate)
        {
            return InitialPasswordPolicy.FromBirthDate(birthDate);
        }


        private string ResolveUserProfilePhotoPath(string? profilePhotoPath)
        {
            return string.IsNullOrWhiteSpace(profilePhotoPath)
                ? GetDefaultUserProfilePhotoPath()
                : profilePhotoPath.Trim();
        }

        private string? BuildPublicFileUrl(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return null;
            }

            var normalizedPath = filePath.Trim();

            if (normalizedPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                normalizedPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                normalizedPath.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                return normalizedPath;
            }

            if (!normalizedPath.StartsWith('/'))
            {
                normalizedPath = "/" + normalizedPath;
            }

            var configuredBaseUrl =
                _configuration["FileStorage:PublicBaseUrl"] ??
                _configuration["FileStorage:BaseUrl"] ??
                _configuration["App:PublicBaseUrl"] ??
                _configuration["AppSettings:PublicBaseUrl"];

            var requestBaseUrl = Request?.Host.HasValue == true
                ? $"{Request.Scheme}://{Request.Host.Value}"
                : string.Empty;

            var baseUrl = string.IsNullOrWhiteSpace(configuredBaseUrl)
                ? requestBaseUrl
                : configuredBaseUrl.Trim();

            return string.IsNullOrWhiteSpace(baseUrl)
                ? normalizedPath
                : baseUrl.TrimEnd('/') + normalizedPath;
        }

        private void EnrichEmployeePhotoFields(EmployeeResponse response)
        {
            response.ProfilePhotoPath = ResolveUserProfilePhotoPath(response.ProfilePhotoPath);
            response.ProfilePhotoUrl = BuildPublicFileUrl(response.ProfilePhotoPath);
            response.EmployeePhotoPath = response.ProfilePhotoPath;
            response.EmployeePhotoUrl = response.ProfilePhotoUrl;
        }

        private void EnrichEmployeePhotoFields(EmployeeOptionResponse response)
        {
            response.ProfilePhotoPath = ResolveUserProfilePhotoPath(response.ProfilePhotoPath);
            response.ProfilePhotoUrl = BuildPublicFileUrl(response.ProfilePhotoPath);
            response.EmployeePhotoPath = response.ProfilePhotoPath;
            response.EmployeePhotoUrl = response.ProfilePhotoUrl;
        }

        private void EnrichEmployeeUserAccountPhotoFields(EmployeeUserAccountCompactResponse? response)
        {
            if (response == null)
            {
                return;
            }

            response.ProfilePhotoPath = ResolveUserProfilePhotoPath(response.ProfilePhotoPath);
            response.ProfilePhotoUrl = BuildPublicFileUrl(response.ProfilePhotoPath);
        }

        /// <summary>
        /// Nama kolom yang benar-benar berubah pada entity ini (BE-HRD-389, HRD-DEC-052). Hanya nama
        /// kolom yang dicatat ke log aplikasi, bukan nilainya, supaya data pribadi tidak tersalin ke log.
        /// </summary>
        private List<string> CaptureChangedFieldNames(object entity)
        {
            _dbContext.ChangeTracker.DetectChanges();

            return _dbContext.Entry(entity).Properties
                .Where(p => p.IsModified
                    && p.Metadata.Name != "UpdateBy"
                    && p.Metadata.Name != "UpdateDateTime")
                .Select(p => p.Metadata.Name)
                .OrderBy(name => name)
                .ToList();
        }

        private static (bool IsValid, string? ErrorMessage) ValidateRequiredEmployeeRequest(CreateEmployeeRequest request)
        {
            return ValidateRequiredEmployeeFields(
                fullName: request.FullName,
                birthDate: request.BirthDate,
                identityType: request.IdentityType,
                identityNumber: request.IdentityNumber,
                email: request.Email,
                primaryDepartmentId: request.PrimaryDepartmentId,
                primaryPositionId: request.PrimaryPositionId,
                workforceTypeId: request.WorkforceTypeId,
                employeeCategoryId: request.EmployeeCategoryId,
                employmentTypeId: request.EmploymentTypeId,
                employmentStatusId: request.EmploymentStatusId,
                joinDate: request.JoinDate
            );
        }

        private static (bool IsValid, string? ErrorMessage) ValidateRequiredEmployeeRequest(UpdateEmployeeRequest request)
        {
            return ValidateRequiredEmployeeFields(
                fullName: request.FullName,
                birthDate: request.BirthDate,
                identityType: request.IdentityType,
                identityNumber: request.IdentityNumber,
                email: request.Email,
                primaryDepartmentId: request.PrimaryDepartmentId,
                primaryPositionId: request.PrimaryPositionId,
                workforceTypeId: request.WorkforceTypeId,
                employeeCategoryId: request.EmployeeCategoryId,
                employmentTypeId: request.EmploymentTypeId,
                employmentStatusId: request.EmploymentStatusId,
                joinDate: request.JoinDate
            );
        }

        private static (bool IsValid, string? ErrorMessage) ValidateRequiredEmployeeFields(
    string? fullName,
    DateTime birthDate,
    string? identityType,
    string? identityNumber,
    string? email,
    Guid primaryDepartmentId,
    Guid primaryPositionId,
    Guid workforceTypeId,
    Guid employeeCategoryId,
    Guid employmentTypeId,
    Guid employmentStatusId,
    DateTime joinDate)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return (false, "Nama employee wajib diisi.");
            }

            if (birthDate == default)
            {
                return (false, "Tanggal lahir wajib diisi.");
            }

            if (string.IsNullOrWhiteSpace(identityType))
            {
                return (false, "Tipe identitas wajib diisi.");
            }

            if (string.IsNullOrWhiteSpace(identityNumber))
            {
                return (false, "Nomor identitas wajib diisi.");
            }

            // Format NIK 16 digit / paspor WNA divalidasi IWorkforceIdentityResolverService.IsValidIdentity (BE-HRD-387).

            if (string.IsNullOrWhiteSpace(email))
            {
                return (false, "Email wajib diisi.");
            }

            if (primaryDepartmentId == Guid.Empty)
            {
                return (false, "Primary department wajib dipilih.");
            }

            if (primaryPositionId == Guid.Empty)
            {
                return (false, "Primary position wajib dipilih.");
            }

            if (workforceTypeId == Guid.Empty)
            {
                return (false, "Jenis tenaga kerja wajib dipilih.");
            }

            if (employeeCategoryId == Guid.Empty)
            {
                return (false, "Kategori pegawai wajib dipilih.");
            }

            if (employmentTypeId == Guid.Empty)
            {
                return (false, "Jenis kepegawaian wajib dipilih.");
            }

            if (employmentStatusId == Guid.Empty)
            {
                return (false, "Status kepegawaian wajib dipilih.");
            }

            if (joinDate == default)
            {
                return (false, "Tanggal bergabung wajib diisi.");
            }

            return (true, null);
        }
    }
}

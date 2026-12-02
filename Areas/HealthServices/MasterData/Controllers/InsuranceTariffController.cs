using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.Security.Claims;

using ResponseInsuranceTariffPagedResult =
    QuilvianSystemBackend.Responses.PagedResult<
        QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs.InsuranceTariffResponse>;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/master-data/insurance-tariffs")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_MASTER_DATA",
        moduleName: "Health Service Master Data",
        displayName: "Insurance Tariff",
        AreaName = "HealthServices",
        ControllerName = "InsuranceTariff",
        Description = "Health service master data insurance tariff",
        SortOrder = 14
    )]
    [Tags("Health Services / Master Data / Insurance Tariff")]
    public class InsuranceTariffController : ControllerBase
    {
        private const string LogCategory = "HealthServices.MasterData";
        private const string CodeAllocationFailedMessage =
            "Kode insurance tariff gagal diterbitkan. Hubungi administrator sistem.";

        private readonly ApplicationDbContext _dbContext;
        private readonly LoggerService _loggerService;
        private readonly InsuranceTariffCodeService _insuranceTariffCodeService;

        public InsuranceTariffController(
            ApplicationDbContext dbContext,
            LoggerService loggerService,
            InsuranceTariffCodeService insuranceTariffCodeService)
        {
            _dbContext = dbContext;
            _loggerService = loggerService;
            _insuranceTariffCodeService = insuranceTariffCodeService;
        }

        [HttpGet("filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<InsuranceTariffFilterMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Insurance Tariff", Description = "Melihat data insurance tariff", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("InsuranceTariff", "Read")]
        public async Task<IActionResult> GetFilterMetadata()
        {
            var result = new InsuranceTariffFilterMetadataResponse
            {
                DefaultFilter = new InsuranceTariffDefaultFilterResponse(),
                CustomPeriods = new List<InsuranceTariffCustomPeriodOptionResponse>
                {
                    new() { Value = "today", Label = "Hari ini" },
                    new() { Value = "last7Days", Label = "7 hari terakhir" },
                    new() { Value = "thisMonth", Label = "Bulan ini" },
                    new() { Value = "lastMonth", Label = "Bulan lalu" }
                },
                SortOptions = new List<InsuranceTariffSortOptionResponse>
                {
                    new() { Value = "sortOrder", Label = "Urutan" },
                    new() { Value = "createDateTime", Label = "Tanggal dibuat" },
                    new() { Value = "insuranceTariffCode", Label = "Kode tariff asuransi" },
                    new() { Value = "insuranceTariffName", Label = "Nama tariff asuransi" },
                    new() { Value = "tariffCategoryName", Label = "Kategori tariff" },
                    new() { Value = "patientClassName", Label = "Kelas pasien" },
                    new() { Value = "benefitPlanCode", Label = "Kode benefit plan" },
                    new() { Value = "contractPrice", Label = "Harga kontrak" },
                    new() { Value = "effectiveStartDate", Label = "Tanggal mulai berlaku" },
                    new() { Value = "effectiveEndDate", Label = "Tanggal akhir berlaku" },
                    new() { Value = "isActive", Label = "Status aktif" }
                },
                SortDirections = new List<string> { "asc", "desc" },
                PageSizeOptions = new List<int> { 10, 25, 50, 100 }
            };

            var plans = await _dbContext.Set<MstInsuranceTariff>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.BenefitPlanCode != null && x.BenefitPlanCode != "")
                .Select(x => new { Code = x.BenefitPlanCode!, x.BenefitPlanName })
                .Distinct()
                .OrderBy(x => x.Code)
                .ToListAsync();

            result.BenefitPlans = plans
                .GroupBy(x => x.Code)
                .Select(g => new InsuranceTariffCustomPeriodOptionResponse
                {
                    Value = g.Key,
                    Label = string.IsNullOrWhiteSpace(g.First().BenefitPlanName)
                        ? g.Key
                        : $"{g.First().BenefitPlanName} ({g.Key})"
                })
                .ToList();

            await _loggerService.InfoAsync(
                LogCategory,
                "InsuranceTariff.GetFilterMetadata",
                "Mengambil metadata filter insurance tariff.",
                result
            );

            return Ok(ApiResponse<InsuranceTariffFilterMetadataResponse>.Ok(
                result,
                "Metadata filter insurance tariff berhasil diambil."
            ));
        }

        [HttpGet("summary")]
        [ProducesResponseType(typeof(ApiResponse<InsuranceTariffSummaryResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Insurance Tariff", Description = "Melihat data insurance tariff", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("InsuranceTariff", "Read")]
        public async Task<IActionResult> GetSummary()
        {
            var operationalDate = AppDateTimeHelper.OperationalDate().Date;
            var nextOperationalDate = operationalDate.AddDays(1);

            var query = _dbContext.Set<MstInsuranceTariff>()
                .AsNoTracking()
                .Where(x => !x.IsDelete);

            var result = new InsuranceTariffSummaryResponse
            {
                TotalInsuranceTariff = await query.CountAsync(),
                ActiveInsuranceTariff = await query.CountAsync(x => x.IsActive),
                InactiveInsuranceTariff = await query.CountAsync(x => !x.IsActive),
                NeedApprovalTariff = await query.CountAsync(x =>
                    x.IsActive && x.IsNeedApproval),
                UsingContractPriceTariff = await query.CountAsync(x =>
                    x.IsActive && x.IsUsingContractPrice),
                EffectiveTariff = await query.CountAsync(x =>
                    x.IsActive &&
                    (!x.EffectiveStartDate.HasValue ||
                     x.EffectiveStartDate.Value < nextOperationalDate) &&
                    (!x.EffectiveEndDate.HasValue ||
                     x.EffectiveEndDate.Value >= operationalDate)),
                ExpiredTariff = await query.CountAsync(x =>
                    x.IsActive &&
                    x.EffectiveEndDate.HasValue &&
                    x.EffectiveEndDate.Value < operationalDate),
                FutureTariff = await query.CountAsync(x =>
                    x.IsActive &&
                    x.EffectiveStartDate.HasValue &&
                    x.EffectiveStartDate.Value >= nextOperationalDate),
                ExpiringSoonTariff = await query.CountAsync(x =>
                    x.IsActive &&
                    (!x.EffectiveStartDate.HasValue ||
                     x.EffectiveStartDate.Value < nextOperationalDate) &&
                    x.EffectiveEndDate.HasValue &&
                    x.EffectiveEndDate.Value >= operationalDate &&
                    x.EffectiveEndDate.Value <= operationalDate.AddDays(InsuranceTariffVersioning.ExpiringSoonDays))
            };

            return Ok(ApiResponse<InsuranceTariffSummaryResponse>.Ok(
                result,
                "Ringkasan insurance tariff berhasil diambil."
            ));
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<ResponseInsuranceTariffPagedResult>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Insurance Tariff", Description = "Melihat data insurance tariff", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("InsuranceTariff", "Read")]
        public async Task<IActionResult> GetInsuranceTariffs(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] string? customPeriod,
            [FromQuery] Guid? insuranceProviderId,
            [FromQuery] Guid? tariffCategoryId,
            [FromQuery] bool? isActive,
            [FromQuery] string? search,
            [FromQuery] string? sortBy = "sortOrder",
            [FromQuery] string? sortDirection = "asc",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 25,
            [FromQuery] string? tariffCategoryCode = null,
            [FromQuery] string? benefitPlanCode = null,
            [FromQuery] Guid? patientClassId = null,
            [FromQuery] Guid? tariffId = null,
            [FromQuery] DateTime? effectiveOn = null,
            [FromQuery] string? effectiveStatus = null)
        {
            var paging = NormalizePaging(pageNumber, pageSize);
            pageNumber = paging.PageNumber;
            pageSize = paging.PageSize;

            var operationalDate = AppDateTimeHelper.OperationalDate().Date;
            var nextOperationalDate = operationalDate.AddDays(1);

            var query = BuildBaseQuery();

            query = ApplyDateFilter(query, startDate, endDate, customPeriod);

            if (insuranceProviderId.HasValue && insuranceProviderId.Value != Guid.Empty)
                query = query.Where(x => x.InsuranceProviderId == insuranceProviderId.Value);

            if (tariffCategoryId.HasValue && tariffCategoryId.Value != Guid.Empty)
                query = query.Where(x => x.Tariff != null && x.Tariff.TariffCategoryId == tariffCategoryId.Value);

            if (!string.IsNullOrWhiteSpace(tariffCategoryCode))
            {
                var categoryCode = tariffCategoryCode.Trim().ToUpper();
                query = query.Where(x => x.Tariff != null && x.Tariff.TariffCategory != null
                    && x.Tariff.TariffCategory.TariffCategoryCode.ToUpper() == categoryCode);
            }

            if (!string.IsNullOrWhiteSpace(benefitPlanCode))
            {
                var planCode = benefitPlanCode.Trim().ToUpper();
                query = query.Where(x => x.BenefitPlanCode != null && x.BenefitPlanCode == planCode);
            }

            if (patientClassId.HasValue && patientClassId.Value != Guid.Empty)
                query = query.Where(x => x.PatientClassId == patientClassId.Value);

            if (tariffId.HasValue && tariffId.Value != Guid.Empty)
                query = query.Where(x => x.TariffId == tariffId.Value);

            if (isActive.HasValue)
                query = query.Where(x => x.IsActive == isActive.Value);

            // Filter tanggal berlaku: kontrak aktif yang periodenya mencakup tanggal tersebut.
            if (effectiveOn.HasValue)
            {
                var on = effectiveOn.Value.Date;
                query = query.Where(x =>
                    x.IsActive &&
                    (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value <= on) &&
                    (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= on));
            }

            // Status berlaku (urutan prioritas sama dengan EffectiveStatus pada respons).
            switch ((effectiveStatus ?? string.Empty).Trim().ToUpperInvariant())
            {
                case InsuranceTariffVersioning.StatusInactive:
                    query = query.Where(x => !x.IsActive);
                    break;
                case InsuranceTariffVersioning.StatusFuture:
                    query = query.Where(x => x.IsActive && x.EffectiveStartDate.HasValue
                        && x.EffectiveStartDate.Value >= nextOperationalDate);
                    break;
                case InsuranceTariffVersioning.StatusExpired:
                    query = query.Where(x => x.IsActive && x.EffectiveEndDate.HasValue
                        && x.EffectiveEndDate.Value < operationalDate);
                    break;
                case InsuranceTariffVersioning.StatusEffective:
                    query = query.Where(x => x.IsActive
                        && (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value < nextOperationalDate)
                        && (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value >= operationalDate));
                    break;
                case InsuranceTariffVersioning.StatusExpiringSoon:
                    query = query.Where(x => x.IsActive
                        && (!x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value < nextOperationalDate)
                        && x.EffectiveEndDate.HasValue
                        && x.EffectiveEndDate.Value >= operationalDate
                        && x.EffectiveEndDate.Value <= operationalDate.AddDays(InsuranceTariffVersioning.ExpiringSoonDays));
                    break;
            }

            query = ApplySearch(query, search);

            var totalData = await query.CountAsync();

            var items = await ApplySorting(query, sortBy, sortDirection)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new InsuranceTariffResponse
                {
                    Id = x.Id,
                    InsuranceProviderId = x.InsuranceProviderId,
                    InsuranceProviderCode = x.InsuranceProvider != null
                        ? x.InsuranceProvider.InsuranceProviderCode
                        : string.Empty,
                    InsuranceProviderName = x.InsuranceProvider != null
                        ? x.InsuranceProvider.InsuranceProviderName
                        : string.Empty,

                    TariffId = x.TariffId,
                    TariffCode = x.Tariff != null
                        ? x.Tariff.TariffCode
                        : string.Empty,
                    TariffName = x.Tariff != null
                        ? x.Tariff.TariffName
                        : string.Empty,
                    TariffCategoryId = x.Tariff != null
                        ? x.Tariff.TariffCategoryId
                        : Guid.Empty,
                    TariffCategoryName = x.Tariff != null && x.Tariff.TariffCategory != null
                        ? x.Tariff.TariffCategory.TariffCategoryName
                        : string.Empty,
                    DrugId = x.Tariff != null ? x.Tariff.DrugId : null,
                    DrugName = x.Tariff != null && x.Tariff.Drug != null
                        ? x.Tariff.Drug.DrugName
                        : null,
                    ProcedureId = x.Tariff != null ? x.Tariff.ProcedureId : null,
                    ProcedureName = x.Tariff != null && x.Tariff.Procedure != null
                        ? x.Tariff.Procedure.ProcedureName
                        : null,

                    PatientClassId = x.PatientClassId,
                    PatientClassCode = x.PatientClass != null
                        ? x.PatientClass.PatientClassCode
                        : null,
                    PatientClassName = x.PatientClass != null
                        ? x.PatientClass.PatientClassName
                        : null,

                    InsuranceTariffCode = x.InsuranceTariffCode,
                    InsuranceTariffName = x.InsuranceTariffName,
                    ExternalServiceCode = x.ExternalServiceCode,
                    ExternalClassCode = x.ExternalClassCode,
                    BenefitPlanCode = x.BenefitPlanCode,
                    BenefitPlanName = x.BenefitPlanName,

                    HospitalPrice = x.Tariff != null ? x.Tariff.NormalPrice : 0,
                    ContractPrice = x.ContractPrice,
                    HospitalPriceSnapshot = x.HospitalPriceSnapshot,
                    DiscountAmount = x.DiscountAmount,
                    DiscountPercent = x.DiscountPercent,
                    IsUsingContractPrice = x.IsUsingContractPrice,
                    IsNeedApproval = x.IsNeedApproval,
                    Priority = x.Priority,

                    EffectiveStartDate = x.EffectiveStartDate,
                    EffectiveEndDate = x.EffectiveEndDate,
                    IsCurrentlyEffective =
                        x.IsActive &&
                        (!x.EffectiveStartDate.HasValue ||
                         x.EffectiveStartDate.Value < nextOperationalDate) &&
                        (!x.EffectiveEndDate.HasValue ||
                         x.EffectiveEndDate.Value >= operationalDate),

                    SortOrder = x.SortOrder,
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime
                })
                .ToListAsync();

            await ApplyDerivedFieldsAsync(items, operationalDate, HttpContext.RequestAborted);

            var result = new ResponseInsuranceTariffPagedResult
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };

            return Ok(ApiResponse<ResponseInsuranceTariffPagedResult>.Ok(
                result,
                "Data insurance tariff berhasil diambil."
            ));
        }

        [HttpGet("options")]
        [ProducesResponseType(typeof(ApiResponse<InsuranceTariffOptionPagedResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Insurance Tariff", Description = "Melihat data insurance tariff", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("InsuranceTariff", "Read")]
        public async Task<IActionResult> GetInsuranceTariffOptions(
            [FromQuery] Guid? insuranceProviderId,
            [FromQuery] Guid? tariffCategoryId,
            [FromQuery] bool onlyActive = true,
            [FromQuery] string? search = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 25)
        {
            var paging = NormalizePaging(pageNumber, pageSize);
            pageNumber = paging.PageNumber;
            pageSize = paging.PageSize;

            var query = BuildBaseQuery();

            if (onlyActive)
                query = query.Where(x => x.IsActive);

            if (insuranceProviderId.HasValue && insuranceProviderId.Value != Guid.Empty)
                query = query.Where(x => x.InsuranceProviderId == insuranceProviderId.Value);

            if (tariffCategoryId.HasValue && tariffCategoryId.Value != Guid.Empty)
                query = query.Where(x => x.Tariff != null && x.Tariff.TariffCategoryId == tariffCategoryId.Value);

            query = ApplySearch(query, search);

            var totalData = await query.CountAsync();

            var items = await query
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.InsuranceTariffName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new InsuranceTariffOptionResponse
                {
                    Id = x.Id,

                    InsuranceProviderId = x.InsuranceProviderId,
                    InsuranceProviderName = x.InsuranceProvider != null
                        ? x.InsuranceProvider.InsuranceProviderName
                        : string.Empty,

                    InsuranceTariffCode = x.InsuranceTariffCode,
                    InsuranceTariffName = x.InsuranceTariffName,

                    TariffId = x.TariffId,
                    TariffCode = x.Tariff != null
                        ? x.Tariff.TariffCode
                        : string.Empty,
                    TariffName = x.Tariff != null
                        ? x.Tariff.TariffName
                        : string.Empty,

                    DrugId = x.Tariff != null ? x.Tariff.DrugId : null,
                    DrugName = x.Tariff != null && x.Tariff.Drug != null
                        ? x.Tariff.Drug.DrugName
                        : null,

                    ProcedureId = x.Tariff != null ? x.Tariff.ProcedureId : null,
                    ProcedureName = x.Tariff != null && x.Tariff.Procedure != null
                        ? x.Tariff.Procedure.ProcedureName
                        : null,

                    PatientClassId = x.PatientClassId,
                    PatientClassName = x.PatientClass != null
                        ? x.PatientClass.PatientClassName
                        : null,

                    BenefitPlanCode = x.BenefitPlanCode,
                    BenefitPlanName = x.BenefitPlanName,

                    ContractPrice = x.ContractPrice,
                    IsNeedApproval = x.IsNeedApproval,
                    Priority = x.Priority
                })
                .ToListAsync();

            var result = new InsuranceTariffOptionPagedResponse
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };

            return Ok(ApiResponse<InsuranceTariffOptionPagedResponse>.Ok(
                result,
                "Data pilihan insurance tariff berhasil diambil."
            ));
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<InsuranceTariffDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Insurance Tariff", Description = "Melihat data insurance tariff", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("InsuranceTariff", "Read")]
        public async Task<IActionResult> GetInsuranceTariffById(Guid id)
        {
            var operationalDate = AppDateTimeHelper.OperationalDate().Date;
            var nextOperationalDate = operationalDate.AddDays(1);

            var data = await BuildBaseQuery()
                .Where(x => x.Id == id)
                .Select(x => new InsuranceTariffDetailResponse
                {
                    Id = x.Id,
                    InsuranceProviderId = x.InsuranceProviderId,
                    InsuranceProviderCode = x.InsuranceProvider != null
                        ? x.InsuranceProvider.InsuranceProviderCode
                        : string.Empty,
                    InsuranceProviderName = x.InsuranceProvider != null
                        ? x.InsuranceProvider.InsuranceProviderName
                        : string.Empty,

                    TariffId = x.TariffId,
                    TariffCode = x.Tariff != null
                        ? x.Tariff.TariffCode
                        : string.Empty,
                    TariffName = x.Tariff != null
                        ? x.Tariff.TariffName
                        : string.Empty,
                    TariffCategoryId = x.Tariff != null
                        ? x.Tariff.TariffCategoryId
                        : Guid.Empty,
                    TariffCategoryName = x.Tariff != null && x.Tariff.TariffCategory != null
                        ? x.Tariff.TariffCategory.TariffCategoryName
                        : string.Empty,
                    DrugId = x.Tariff != null ? x.Tariff.DrugId : null,
                    DrugName = x.Tariff != null && x.Tariff.Drug != null
                        ? x.Tariff.Drug.DrugName
                        : null,
                    ProcedureId = x.Tariff != null ? x.Tariff.ProcedureId : null,
                    ProcedureName = x.Tariff != null && x.Tariff.Procedure != null
                        ? x.Tariff.Procedure.ProcedureName
                        : null,

                    PatientClassId = x.PatientClassId,
                    PatientClassCode = x.PatientClass != null
                        ? x.PatientClass.PatientClassCode
                        : null,
                    PatientClassName = x.PatientClass != null
                        ? x.PatientClass.PatientClassName
                        : null,

                    InsuranceTariffCode = x.InsuranceTariffCode,
                    InsuranceTariffName = x.InsuranceTariffName,
                    ExternalServiceCode = x.ExternalServiceCode,
                    ExternalClassCode = x.ExternalClassCode,
                    BenefitPlanCode = x.BenefitPlanCode,
                    BenefitPlanName = x.BenefitPlanName,

                    HospitalPrice = x.Tariff != null ? x.Tariff.NormalPrice : 0,
                    ContractPrice = x.ContractPrice,
                    HospitalPriceSnapshot = x.HospitalPriceSnapshot,
                    DiscountAmount = x.DiscountAmount,
                    DiscountPercent = x.DiscountPercent,
                    IsUsingContractPrice = x.IsUsingContractPrice,
                    IsNeedApproval = x.IsNeedApproval,
                    Priority = x.Priority,

                    EffectiveStartDate = x.EffectiveStartDate,
                    EffectiveEndDate = x.EffectiveEndDate,
                    IsCurrentlyEffective =
                        x.IsActive &&
                        (!x.EffectiveStartDate.HasValue ||
                         x.EffectiveStartDate.Value < nextOperationalDate) &&
                        (!x.EffectiveEndDate.HasValue ||
                         x.EffectiveEndDate.Value >= operationalDate),

                    SortOrder = x.SortOrder,
                    BillingInstruction = x.BillingInstruction,
                    ClaimInstruction = x.ClaimInstruction,
                    Description = x.Description,
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime,
                    UpdateDateTime = x.UpdateDateTime
                })
                .FirstOrDefaultAsync();

            if (data == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Insurance tariff tidak ditemukan."
                ));
            }

            await ApplyDerivedFieldsAsync(new List<InsuranceTariffResponse> { data }, operationalDate, HttpContext.RequestAborted);

            return Ok(ApiResponse<InsuranceTariffDetailResponse>.Ok(
                data,
                "Detail insurance tariff berhasil diambil."
            ));
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<InsuranceTariffCreateResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [AccessAction("Create", "Create Insurance Tariff", Description = "Membuat data insurance tariff", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("InsuranceTariff", "Create")]
        public async Task<IActionResult> CreateInsuranceTariff([FromBody] CreateInsuranceTariffRequest request)
        {
            var validation = await ValidateRequestAsync(null, request);

            if (!validation.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    validation.ErrorMessage ?? "Data insurance tariff tidak valid."
                ));
            }

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();

            string insuranceTariffCode;
            try
            {
                insuranceTariffCode = await _insuranceTariffCodeService
                    .AllocateInsuranceTariffCodeAsync(actorUserId, HttpContext.RequestAborted);
            }
            catch (NumberSeriesAllocationException)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    CodeAllocationFailedMessage));
            }

            var entity = new MstInsuranceTariff
            {
                Id = Guid.NewGuid(),
                InsuranceProviderId = request.InsuranceProviderId,
                TariffId = request.TariffId,
                PatientClassId = NormalizeNullableGuid(request.PatientClassId),
                InsuranceTariffCode = insuranceTariffCode,
                InsuranceTariffName = request.InsuranceTariffName.Trim(),
                ExternalServiceCode = NormalizeNullableString(request.ExternalServiceCode),
                ExternalClassCode = NormalizeNullableString(request.ExternalClassCode),
                BenefitPlanCode = NormalizeNullableString(request.BenefitPlanCode)?.ToUpperInvariant(),
                BenefitPlanName = NormalizeNullableString(request.BenefitPlanName),
                ContractPrice = request.ContractPrice,
                HospitalPriceSnapshot = request.HospitalPriceSnapshot,
                DiscountAmount = request.DiscountAmount,
                DiscountPercent = request.DiscountPercent,
                IsUsingContractPrice = request.IsUsingContractPrice,
                IsNeedApproval = request.IsNeedApproval,
                Priority = request.Priority,
                EffectiveStartDate = request.EffectiveStartDate,
                EffectiveEndDate = request.EffectiveEndDate,
                SortOrder = request.SortOrder,
                BillingInstruction = NormalizeNullableString(request.BillingInstruction),
                ClaimInstruction = NormalizeNullableString(request.ClaimInstruction),
                Description = NormalizeNullableString(request.Description),
                IsActive = true,
                CreateDateTime = now,
                CreateBy = actorUserId,
                IsDelete = false,
                IsCancel = false
            };

            _dbContext.Set<MstInsuranceTariff>().Add(entity);
            await _dbContext.SaveChangesAsync();

            var response = new InsuranceTariffCreateResponse
            {
                Id = entity.Id,
                InsuranceProviderId = entity.InsuranceProviderId,
                TariffId = entity.TariffId,
                PatientClassId = entity.PatientClassId,
                InsuranceTariffCode = entity.InsuranceTariffCode,
                InsuranceTariffName = entity.InsuranceTariffName,
                ContractPrice = entity.ContractPrice,
                IsActive = entity.IsActive
            };

            await _loggerService.InfoAsync(
                LogCategory,
                "InsuranceTariff.CreateInsuranceTariff",
                "Membuat data insurance tariff.",
                response
            );

            return Ok(ApiResponse<InsuranceTariffCreateResponse>.Ok(
                response,
                "Insurance tariff berhasil dibuat."
            ));
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update Insurance Tariff", Description = "Mengubah data insurance tariff", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("InsuranceTariff", "Update")]
        public async Task<IActionResult> UpdateInsuranceTariff(Guid id, [FromBody] UpdateInsuranceTariffRequest request)
        {
            var entity = await _dbContext.Set<MstInsuranceTariff>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (entity == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Insurance tariff tidak ditemukan."
                ));
            }

            var validation = await ValidateRequestAsync(id, request);

            if (!validation.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    validation.ErrorMessage ?? "Data insurance tariff tidak valid."
                ));
            }

            // Versi kontrak yang sudah dirujuk transaksi (perjalanan ambulans, tindakan, resep) tidak boleh ditimpa:
            // perubahan material (penanggung, tarif, paket, kelas, prioritas, harga/dasar harga, tanggal mulai)
            // harus lewat versi baru supaya histori dan audit tetap utuh. Metadata dan penutupan masa berlaku
            // ke depan tetap boleh.
            var usage = (await GetUsageCountsAsync(new[] { entity.Id }, HttpContext.RequestAborted)).GetValueOrDefault(entity.Id);
            var before = new
            {
                entity.InsuranceProviderId, entity.TariffId, entity.PatientClassId, entity.BenefitPlanCode,
                entity.Priority, entity.ContractPrice, entity.IsUsingContractPrice, entity.DiscountAmount,
                entity.DiscountPercent, entity.EffectiveStartDate, entity.EffectiveEndDate, entity.IsActive
            };
            if (usage > 0)
            {
                var requestedPlan = NormalizeNullableString(request.BenefitPlanCode)?.ToUpperInvariant();
                var materialChanged =
                    entity.InsuranceProviderId != request.InsuranceProviderId ||
                    entity.TariffId != request.TariffId ||
                    entity.PatientClassId != NormalizeNullableGuid(request.PatientClassId) ||
                    !string.Equals(entity.BenefitPlanCode, requestedPlan, StringComparison.Ordinal) ||
                    entity.Priority != request.Priority ||
                    entity.ContractPrice != request.ContractPrice ||
                    entity.IsUsingContractPrice != request.IsUsingContractPrice ||
                    entity.DiscountAmount != request.DiscountAmount ||
                    entity.DiscountPercent != request.DiscountPercent ||
                    entity.EffectiveStartDate?.Date != request.EffectiveStartDate?.Date;

                if (materialChanged)
                {
                    return Conflict(ApiResponse<object>.Fail(
                        StatusCodes.Status409Conflict,
                        $"Insurance tariff {entity.InsuranceTariffCode} sudah dipakai {usage} transaksi sehingga harga, dasar harga, paket, kelas, prioritas, dan tanggal mulainya tidak dapat diubah. " +
                        "Gunakan \"Versi Baru\" untuk mengubah kebijakan harga tanpa mengubah transaksi historis."));
                }

                var operationalToday = AppDateTimeHelper.OperationalDate().Date;
                if (request.EffectiveEndDate.HasValue && request.EffectiveEndDate.Value.Date < operationalToday)
                {
                    return Conflict(ApiResponse<object>.Fail(
                        StatusCodes.Status409Conflict,
                        $"Insurance tariff {entity.InsuranceTariffCode} sudah dipakai transaksi sehingga masa berlakunya tidak boleh dimundurkan sebelum hari ini."));
                }
            }

            entity.InsuranceProviderId = request.InsuranceProviderId;
            entity.TariffId = request.TariffId;
            entity.PatientClassId = NormalizeNullableGuid(request.PatientClassId);
            entity.InsuranceTariffName = request.InsuranceTariffName.Trim();
            entity.ExternalServiceCode = NormalizeNullableString(request.ExternalServiceCode);
            entity.ExternalClassCode = NormalizeNullableString(request.ExternalClassCode);
            entity.BenefitPlanCode = NormalizeNullableString(request.BenefitPlanCode)?.ToUpperInvariant();
            entity.BenefitPlanName = NormalizeNullableString(request.BenefitPlanName);
            entity.ContractPrice = request.ContractPrice;
            entity.HospitalPriceSnapshot = request.HospitalPriceSnapshot;
            entity.DiscountAmount = request.DiscountAmount;
            entity.DiscountPercent = request.DiscountPercent;
            entity.IsUsingContractPrice = request.IsUsingContractPrice;
            entity.IsNeedApproval = request.IsNeedApproval;
            entity.Priority = request.Priority;
            entity.EffectiveStartDate = request.EffectiveStartDate;
            entity.EffectiveEndDate = request.EffectiveEndDate;
            entity.SortOrder = request.SortOrder;
            entity.BillingInstruction = NormalizeNullableString(request.BillingInstruction);
            entity.ClaimInstruction = NormalizeNullableString(request.ClaimInstruction);
            entity.Description = NormalizeNullableString(request.Description);
            entity.IsActive = request.IsActive;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = GetCurrentUserId();

            await _dbContext.SaveChangesAsync();

            // Jejak audit perubahan kebijakan: nilai sebelum dan sesudah untuk bidang material.
            await _loggerService.AuditAsync(
                LogCategory,
                "InsuranceTariff.UpdateInsuranceTariff",
                "Mengubah data insurance tariff.",
                new
                {
                    entity.Id,
                    entity.InsuranceTariffCode,
                    UsageCountAtChange = usage,
                    Before = before,
                    After = new
                    {
                        entity.InsuranceProviderId, entity.TariffId, entity.PatientClassId, entity.BenefitPlanCode,
                        entity.Priority, entity.ContractPrice, entity.IsUsingContractPrice, entity.DiscountAmount,
                        entity.DiscountPercent, entity.EffectiveStartDate, entity.EffectiveEndDate, entity.IsActive
                    },
                    ActorUserId = entity.UpdateBy
                });

            return Ok(ApiResponse<object>.Ok(
                null,
                "Insurance tariff berhasil diperbarui."
            ));
        }


        [HttpPatch("{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<InsuranceTariffStatusResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Update Insurance Tariff", Description = "Mengubah status insurance tariff", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("InsuranceTariff", "Update")]
        public async Task<IActionResult> UpdateInsuranceTariffStatus(Guid id, [FromBody] UpdateInsuranceTariffStatusRequest request)
        {
            var entity = await _dbContext.Set<MstInsuranceTariff>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (entity == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Insurance tariff tidak ditemukan."
                ));
            }

            // Mengaktifkan kembali tidak boleh menimbulkan dua kontrak aktif yang tumpang tindih pada garis yang sama
            // (penanggung + tarif + paket + kelas + prioritas): resolusi harga akan ambigu.
            if (request.IsActive && !entity.IsActive)
            {
                var clash = await _dbContext.Set<MstInsuranceTariff>().AsNoTracking()
                    .Where(x => !x.IsDelete && x.IsActive && x.Id != entity.Id &&
                        x.InsuranceProviderId == entity.InsuranceProviderId &&
                        x.TariffId == entity.TariffId &&
                        x.PatientClassId == entity.PatientClassId &&
                        x.BenefitPlanCode == entity.BenefitPlanCode &&
                        x.Priority == entity.Priority &&
                        (!entity.EffectiveEndDate.HasValue || !x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value <= entity.EffectiveEndDate.Value) &&
                        (!x.EffectiveEndDate.HasValue || !entity.EffectiveStartDate.HasValue || x.EffectiveEndDate.Value >= entity.EffectiveStartDate.Value))
                    .Select(x => x.InsuranceTariffCode)
                    .FirstOrDefaultAsync();

                if (clash != null)
                {
                    return Conflict(ApiResponse<object>.Fail(
                        StatusCodes.Status409Conflict,
                        $"Insurance tariff tidak dapat diaktifkan: periodenya tumpang tindih dengan {clash} yang masih aktif pada penanggung, tarif, paket, kelas, dan prioritas yang sama."));
                }
            }

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();

            entity.IsActive = request.IsActive;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;

            await _dbContext.SaveChangesAsync();

            var result = new InsuranceTariffStatusResponse
            {
                Id = entity.Id,
                InsuranceTariffCode = entity.InsuranceTariffCode,
                InsuranceTariffName = entity.InsuranceTariffName,
                IsActive = entity.IsActive,
                UpdateDateTime = entity.UpdateDateTime
            };

            await _loggerService.InfoAsync(
                LogCategory,
                "InsuranceTariff.UpdateInsuranceTariffStatus",
                request.IsActive ? "Mengaktifkan insurance tariff." : "Menonaktifkan insurance tariff.",
                result
            );

            return Ok(ApiResponse<InsuranceTariffStatusResponse>.Ok(
                result,
                request.IsActive ? "Insurance tariff berhasil diaktifkan." : "Insurance tariff berhasil dinonaktifkan."
            ));
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Delete", "Delete Insurance Tariff", Description = "Menghapus data insurance tariff", AccessType = AccessTypes.Delete, SortOrder = 4)]
        [AccessPermission("InsuranceTariff", "Delete")]
        public async Task<IActionResult> DeleteInsuranceTariff(Guid id, [FromBody] DeleteInsuranceTariffRequest? request = null)
        {
            var entity = await _dbContext.Set<MstInsuranceTariff>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (entity == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Insurance tariff tidak ditemukan."
                ));
            }

            // Versi kontrak yang sudah dirujuk transaksi dipertahankan sebagai bukti audit: nonaktifkan atau akhiri
            // masa berlakunya, jangan dihapus.
            var usageCount = (await GetUsageCountsAsync(new[] { entity.Id }, HttpContext.RequestAborted)).GetValueOrDefault(entity.Id);
            if (usageCount > 0)
            {
                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Insurance tariff {entity.InsuranceTariffCode} sudah dipakai {usageCount} transaksi sehingga tidak dapat dihapus. Nonaktifkan atau akhiri masa berlakunya."));
            }

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();

            entity.IsDelete = true;
            entity.IsActive = false;
            entity.DeleteDateTime = now;
            entity.DeleteBy = actorUserId;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;

            if (!string.IsNullOrWhiteSpace(request?.DeleteReason))
                entity.Description = NormalizeNullableString(request.DeleteReason);

            await _dbContext.SaveChangesAsync();

            var result = new InsuranceTariffDeleteResponse
            {
                Id = entity.Id,
                InsuranceTariffCode = entity.InsuranceTariffCode,
                InsuranceTariffName = entity.InsuranceTariffName,
                DeleteDateTime = entity.DeleteDateTime
            };

            return Ok(ApiResponse<InsuranceTariffDeleteResponse>.Ok(
                result,
                "Insurance tariff berhasil dihapus."
            ));
        }

        /// <summary>Riwayat versi satu garis kontrak (penanggung + tarif + paket + kelas + prioritas), dari yang tertua.</summary>
        [HttpGet("{id:guid}/versions")]
        [ProducesResponseType(typeof(ApiResponse<InsuranceTariffVersionHistoryResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Insurance Tariff", Description = "Melihat data insurance tariff", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("InsuranceTariff", "Read")]
        public async Task<IActionResult> GetInsuranceTariffVersions(Guid id)
        {
            var cancellationToken = HttpContext.RequestAborted;
            var source = await BuildBaseQuery().FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
            if (source == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Insurance tariff tidak ditemukan."));
            }

            var lineage = await LoadVersionLineageAsync(source, cancellationToken);

            var today = AppDateTimeHelper.OperationalDate().Date;
            var usage = await GetUsageCountsAsync(lineage.Select(x => x.Id).ToList(), cancellationToken);

            var versions = new List<InsuranceTariffVersionResponse>();
            decimal? previousPrice = null;
            for (var index = 0; index < lineage.Count; index++)
            {
                var row = lineage[index];
                var count = usage.GetValueOrDefault(row.Id);
                versions.Add(new InsuranceTariffVersionResponse
                {
                    Id = row.Id,
                    InsuranceTariffCode = row.InsuranceTariffCode,
                    VersionNumber = index + 1,
                    ContractPrice = row.ContractPrice,
                    IsUsingContractPrice = row.IsUsingContractPrice,
                    DiscountAmount = row.DiscountAmount,
                    DiscountPercent = row.DiscountPercent,
                    HospitalPriceSnapshot = row.HospitalPriceSnapshot,
                    EffectiveStartDate = row.EffectiveStartDate,
                    EffectiveEndDate = row.EffectiveEndDate,
                    EffectiveStatus = ResolveEffectiveStatus(row.IsActive, row.EffectiveStartDate, row.EffectiveEndDate, today),
                    IsActive = row.IsActive,
                    IsInUse = count > 0,
                    UsageCount = count,
                    IsRequested = row.Id == id,
                    PriceChangeFromPrevious = previousPrice.HasValue ? row.ContractPrice - previousPrice.Value : null,
                    CreateDateTime = row.CreateDateTime,
                    UpdateDateTime = row.UpdateDateTime
                });
                previousPrice = row.ContractPrice;
            }

            return Ok(ApiResponse<InsuranceTariffVersionHistoryResponse>.Ok(
                new InsuranceTariffVersionHistoryResponse
                {
                    RequestedId = id,
                    InsuranceProviderId = source.InsuranceProviderId,
                    InsuranceProviderName = source.InsuranceProvider?.InsuranceProviderName ?? string.Empty,
                    TariffId = source.TariffId,
                    TariffCode = source.Tariff?.TariffCode ?? string.Empty,
                    TariffName = source.Tariff?.TariffName ?? string.Empty,
                    HospitalPrice = source.Tariff?.NormalPrice ?? 0m,
                    BenefitPlanCode = source.BenefitPlanCode,
                    BenefitPlanName = source.BenefitPlanName,
                    PatientClassId = source.PatientClassId,
                    PatientClassName = source.PatientClass?.PatientClassName,
                    Priority = source.Priority,
                    Versions = versions
                },
                "Riwayat versi insurance tariff berhasil diambil."));
        }

        /// <summary>
        /// Membuat versi baru dari kontrak yang ada. Kebijakan tanggal: tanggal mulai tidak boleh mundur dari hari
        /// operasional RS (kontrak berlaku mundur memerlukan koreksi/adjustment resmi dengan otorisasi, bukan layar ini);
        /// tanggal mulai di masa depan diperbolehkan (disiapkan sebelum berlaku). Versi yang sedang berlaku ditutup sehari
        /// sebelum tanggal mulai versi baru; transaksi lama tidak berubah karena sudah menyimpan snapshot harganya.
        /// </summary>
        [HttpPost("{id:guid}/versions")]
        [ProducesResponseType(typeof(ApiResponse<InsuranceTariffVersionCreateResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Create", "Create Insurance Tariff", Description = "Membuat data insurance tariff", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("InsuranceTariff", "Create")]
        public async Task<IActionResult> CreateInsuranceTariffVersion(
            Guid id,
            [FromBody] CreateInsuranceTariffVersionRequest request)
        {
            var cancellationToken = HttpContext.RequestAborted;

            var today = AppDateTimeHelper.OperationalDate().Date;
            var startDate = request.EffectiveStartDate?.Date;
            var endDate = request.EffectiveEndDate?.Date;

            if (!startDate.HasValue)
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Tanggal mulai versi baru wajib diisi."));
            if (string.IsNullOrWhiteSpace(request.ChangeReason))
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Alasan perubahan kebijakan harga wajib diisi."));
            if (startDate.Value < today)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Tanggal mulai versi baru tidak boleh lebih awal dari hari ini. Kontrak yang berlaku mundur tidak mengubah invoice historis secara otomatis dan memerlukan koreksi/adjustment resmi dengan otorisasi."));
            }
            if (endDate.HasValue && endDate.Value < startDate.Value)
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Tanggal akhir berlaku tidak boleh lebih kecil dari tanggal mulai berlaku."));
            if (request.DiscountPercent.HasValue && (request.DiscountPercent.Value < 0 || request.DiscountPercent.Value > 100))
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Discount percent harus berada di antara 0 sampai 100."));
            if (request.ContractPrice < 0 || (request.DiscountAmount.HasValue && request.DiscountAmount.Value < 0))
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Harga kontrak dan discount amount tidak boleh kurang dari 0."));

            var hasPriceBasis = request.IsUsingContractPrice
                ? request.ContractPrice > 0
                : request.DiscountPercent.HasValue || request.DiscountAmount.HasValue || request.ContractPrice > 0;
            if (!hasPriceBasis)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    request.IsUsingContractPrice
                        ? "Harga kontrak harus lebih dari 0."
                        : "Isi discount percent, discount amount, atau harga kontrak sebagai dasar harga."));
            }

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable, cancellationToken);

            try
            {
                var source = await _dbContext.Set<MstInsuranceTariff>()
                    .Include(x => x.Tariff)
                    .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken);
                if (source == null)
                {
                    return NotFound(ApiResponse<object>.Fail(
                        StatusCodes.Status404NotFound,
                        "Insurance tariff tidak ditemukan."));
                }

                var lineage = await _dbContext.Set<MstInsuranceTariff>()
                    .Where(x => !x.IsDelete && x.IsActive &&
                        x.InsuranceProviderId == source.InsuranceProviderId &&
                        x.TariffId == source.TariffId &&
                        x.PatientClassId == source.PatientClassId &&
                        x.BenefitPlanCode == source.BenefitPlanCode &&
                        x.Priority == source.Priority)
                    .ToListAsync(cancellationToken);

                var overlapping = lineage.Where(x =>
                        (!endDate.HasValue || !x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= endDate.Value) &&
                        (!x.EffectiveEndDate.HasValue || x.EffectiveEndDate.Value.Date >= startDate.Value))
                    .ToList();

                // Hanya versi yang mulai SEBELUM tanggal mulai baru yang boleh ditutup; versi yang mulai pada/sesudahnya
                // tidak disentuh otomatis (harus dirapikan manual), supaya tidak ada pilihan harga ambigu.
                var truncatable = overlapping
                    .Where(x => x.EffectiveStartDate.HasValue && x.EffectiveStartDate.Value.Date < startDate.Value)
                    .ToList();
                var blocking = overlapping.Except(truncatable).ToList();

                if (blocking.Count > 0)
                {
                    return Conflict(ApiResponse<object>.Fail(
                        StatusCodes.Status409Conflict,
                        $"Periode versi baru tumpang tindih dengan {string.Join(", ", blocking.Select(x => x.InsuranceTariffCode))}, " +
                        "yang mulai pada atau sesudah tanggal mulai versi baru. Atur ulang periode versi tersebut terlebih dahulu."));
                }

                if (truncatable.Count > 1)
                {
                    return Conflict(ApiResponse<object>.Fail(
                        StatusCodes.Status409Conflict,
                        $"Terdapat lebih dari satu versi aktif yang berlaku bersamaan ({string.Join(", ", truncatable.Select(x => x.InsuranceTariffCode))}). Rapikan konfigurasinya sebelum membuat versi baru."));
                }

                var superseded = truncatable.SingleOrDefault();
                if (superseded != null && endDate.HasValue &&
                    (!superseded.EffectiveEndDate.HasValue || superseded.EffectiveEndDate.Value.Date > endDate.Value))
                {
                    return Conflict(ApiResponse<object>.Fail(
                        StatusCodes.Status409Conflict,
                        $"Versi baru yang berakhir lebih awal akan memotong sisa masa berlaku {superseded.InsuranceTariffCode}. " +
                        "Kosongkan tanggal akhir atau buat versi lanjutan untuk sisa periodenya."));
                }

                var actorUserId = GetCurrentUserId();
                var now = DateTime.UtcNow;

                // Kode diterbitkan setelah seluruh validasi lolos, lewat service yang sama dengan pembuatan kontrak baru.
                var insuranceTariffCode = await _insuranceTariffCodeService
                    .AllocateInsuranceTariffCodeAsync(actorUserId, cancellationToken);

                DateTime? supersededNewEnd = null;
                if (superseded != null)
                {
                    supersededNewEnd = startDate.Value.AddDays(-1);
                    superseded.EffectiveEndDate = supersededNewEnd;
                    superseded.UpdateDateTime = now;
                    superseded.UpdateBy = actorUserId;
                }

                var entity = new MstInsuranceTariff
                {
                    Id = Guid.NewGuid(),
                    InsuranceProviderId = source.InsuranceProviderId,
                    TariffId = source.TariffId,
                    PatientClassId = source.PatientClassId,
                    InsuranceTariffCode = insuranceTariffCode,
                    InsuranceTariffName = source.InsuranceTariffName,
                    ExternalServiceCode = source.ExternalServiceCode,
                    ExternalClassCode = source.ExternalClassCode,
                    BenefitPlanCode = source.BenefitPlanCode,
                    BenefitPlanName = source.BenefitPlanName,
                    ContractPrice = request.ContractPrice,
                    // Harga RS pada saat versi dibuat: bukti pembanding, bukan dasar tagihan.
                    HospitalPriceSnapshot = source.Tariff?.NormalPrice,
                    DiscountAmount = request.DiscountAmount,
                    DiscountPercent = request.DiscountPercent,
                    IsUsingContractPrice = request.IsUsingContractPrice,
                    IsNeedApproval = source.IsNeedApproval,
                    Priority = source.Priority,
                    EffectiveStartDate = startDate,
                    EffectiveEndDate = endDate,
                    SortOrder = source.SortOrder,
                    BillingInstruction = NormalizeNullableString(request.BillingInstruction) ?? source.BillingInstruction,
                    ClaimInstruction = NormalizeNullableString(request.ClaimInstruction) ?? source.ClaimInstruction,
                    Description = NormalizeNullableString(request.Description) ?? source.Description,
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = actorUserId,
                    IsDelete = false,
                    IsCancel = false
                };

                _dbContext.Set<MstInsuranceTariff>().Add(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                // Nomor versi = posisi versi baru pada riwayat yang sama dengan GET /{id}/versions, bukan hitungan baru.
                // Riwayat itu juga memuat versi tidak aktif, sedangkan `lineage` di atas hanya yang aktif; menghitungnya
                // sendiri bisa menghasilkan nomor yang berbeda dari yang kemudian tampil di daftar versi.
                var history = await LoadVersionLineageAsync(entity, cancellationToken);
                var position = history.FindIndex(x => x.Id == entity.Id);
                var versionNumber = position < 0 ? history.Count : position + 1;

                await _loggerService.AuditAsync(
                    LogCategory,
                    "InsuranceTariff.CreateVersion",
                    "Membuat versi baru insurance tariff.",
                    new
                    {
                        NewId = entity.Id,
                        entity.InsuranceTariffCode,
                        SourceId = source.Id,
                        SourceCode = source.InsuranceTariffCode,
                        SupersededId = superseded?.Id,
                        SupersededNewEndDate = supersededNewEnd,
                        PreviousContractPrice = source.ContractPrice,
                        entity.ContractPrice,
                        entity.IsUsingContractPrice,
                        entity.EffectiveStartDate,
                        entity.EffectiveEndDate,
                        Reason = request.ChangeReason.Trim(),
                        ActorUserId = actorUserId
                    });

                return Ok(ApiResponse<InsuranceTariffVersionCreateResponse>.Ok(
                    new InsuranceTariffVersionCreateResponse
                    {
                        Id = entity.Id,
                        InsuranceTariffCode = entity.InsuranceTariffCode,
                        VersionNumber = versionNumber,
                        SupersededId = superseded?.Id,
                        SupersededCode = superseded?.InsuranceTariffCode,
                        SupersededNewEndDate = supersededNewEnd,
                        ContractPrice = entity.ContractPrice,
                        EffectiveStartDate = entity.EffectiveStartDate,
                        EffectiveEndDate = entity.EffectiveEndDate
                    },
                    "Versi baru insurance tariff berhasil dibuat."));
            }
            catch (NumberSeriesAllocationException)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    CodeAllocationFailedMessage));
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync(CancellationToken.None);
                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    "Versi baru tidak dapat disimpan karena kontrak ini sedang diubah oleh proses lain. Muat ulang dan coba lagi."));
            }
        }

        /// <summary>
        /// Riwayat versi satu garis kontrak (penanggung + tarif + paket + kelas + prioritas), dari yang tertua.
        /// Satu-satunya sumber urutan dan nomor versi: daftar versi dan respons pembuatan versi memakainya bersama,
        /// sehingga nomor yang dikembalikan saat versi dibuat selalu sama dengan yang tampil di daftar.
        /// </summary>
        private async Task<List<MstInsuranceTariff>> LoadVersionLineageAsync(
            MstInsuranceTariff source,
            CancellationToken cancellationToken)
        {
            return (await BuildBaseQuery()
                    .Where(x =>
                        x.InsuranceProviderId == source.InsuranceProviderId &&
                        x.TariffId == source.TariffId &&
                        x.PatientClassId == source.PatientClassId &&
                        x.BenefitPlanCode == source.BenefitPlanCode &&
                        x.Priority == source.Priority)
                    .ToListAsync(cancellationToken))
                .OrderBy(x => x.EffectiveStartDate ?? DateTime.MinValue)
                .ThenBy(x => x.CreateDateTime)
                .ToList();
        }

        private static string ResolveEffectiveStatus(bool isActive, DateTime? start, DateTime? end, DateTime today)
        {
            if (!isActive) return InsuranceTariffVersioning.StatusInactive;
            if (start.HasValue && start.Value.Date > today) return InsuranceTariffVersioning.StatusFuture;
            if (end.HasValue && end.Value.Date < today) return InsuranceTariffVersioning.StatusExpired;
            return InsuranceTariffVersioning.StatusEffective;
        }

        /// <summary>
        /// Jumlah transaksi yang merujuk tiap versi kontrak: perjalanan ambulans Billing, tindakan pasien, dan resep
        /// (item biasa + racikan). Dasar penjaga "sudah dipakai" untuk perubahan material dan penghapusan.
        /// </summary>
        private async Task<Dictionary<Guid, int>> GetUsageCountsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        {
            var counts = new Dictionary<Guid, int>();
            if (ids.Count == 0)
                return counts;

            void Merge(IEnumerable<(Guid Id, int Count)> rows)
            {
                foreach (var (rowId, count) in rows)
                    counts[rowId] = counts.GetValueOrDefault(rowId) + count;
            }

            Merge((await _dbContext.BilAmbulanceTrips.AsNoTracking()
                    .Where(x => !x.IsDelete && x.InsuranceTariffId != null && ids.Contains(x.InsuranceTariffId.Value))
                    .GroupBy(x => x.InsuranceTariffId!.Value)
                    .Select(g => new { Id = g.Key, Count = g.Count() })
                    .ToListAsync(cancellationToken))
                .Select(x => (x.Id, x.Count)));

            Merge((await _dbContext.Set<TrxPatientProcedure>().AsNoTracking()
                    .Where(x => !x.IsDelete && x.InsuranceTariffId != null && ids.Contains(x.InsuranceTariffId.Value))
                    .GroupBy(x => x.InsuranceTariffId!.Value)
                    .Select(g => new { Id = g.Key, Count = g.Count() })
                    .ToListAsync(cancellationToken))
                .Select(x => (x.Id, x.Count)));

            Merge((await _dbContext.Set<PhmPrescriptionItem>().AsNoTracking()
                    .Where(x => !x.IsDelete && x.InsuranceTariffId != null && ids.Contains(x.InsuranceTariffId.Value))
                    .GroupBy(x => x.InsuranceTariffId!.Value)
                    .Select(g => new { Id = g.Key, Count = g.Count() })
                    .ToListAsync(cancellationToken))
                .Select(x => (x.Id, x.Count)));

            Merge((await _dbContext.Set<PhmPrescriptionCompoundItem>().AsNoTracking()
                    .Where(x => !x.IsDelete && x.InsuranceTariffId != null && ids.Contains(x.InsuranceTariffId.Value))
                    .GroupBy(x => x.InsuranceTariffId!.Value)
                    .Select(g => new { Id = g.Key, Count = g.Count() })
                    .ToListAsync(cancellationToken))
                .Select(x => (x.Id, x.Count)));

            return counts;
        }

        // Melengkapi respons dengan status berlaku, indikator hampir berakhir, pemakaian transaksi, dan nomor versi.
        private async Task ApplyDerivedFieldsAsync(
            IReadOnlyList<InsuranceTariffResponse> items,
            DateTime today,
            CancellationToken cancellationToken)
        {
            if (items.Count == 0)
                return;

            var usage = await GetUsageCountsAsync(items.Select(x => x.Id).ToList(), cancellationToken);

            var providerIds = items.Select(x => x.InsuranceProviderId).Distinct().ToList();
            var tariffIds = items.Select(x => x.TariffId).Distinct().ToList();
            var siblings = await _dbContext.Set<MstInsuranceTariff>().AsNoTracking()
                .Where(x => !x.IsDelete && providerIds.Contains(x.InsuranceProviderId) && tariffIds.Contains(x.TariffId))
                .Select(x => new { x.Id, x.InsuranceProviderId, x.TariffId, x.PatientClassId, x.BenefitPlanCode, x.Priority, x.EffectiveStartDate, x.CreateDateTime })
                .ToListAsync(cancellationToken);

            foreach (var item in items)
            {
                item.EffectiveStatus = ResolveEffectiveStatus(item.IsActive, item.EffectiveStartDate, item.EffectiveEndDate, today);

                if (item.EffectiveStatus == InsuranceTariffVersioning.StatusEffective && item.EffectiveEndDate.HasValue)
                {
                    var days = (int)(item.EffectiveEndDate.Value.Date - today).TotalDays;
                    item.DaysUntilExpiry = days;
                    item.IsExpiringSoon = days <= InsuranceTariffVersioning.ExpiringSoonDays;
                }

                var count = usage.GetValueOrDefault(item.Id);
                item.UsageCount = count;
                item.IsInUse = count > 0;

                var line = siblings
                    .Where(x =>
                        x.InsuranceProviderId == item.InsuranceProviderId &&
                        x.TariffId == item.TariffId &&
                        x.PatientClassId == item.PatientClassId &&
                        x.BenefitPlanCode == item.BenefitPlanCode &&
                        x.Priority == item.Priority)
                    .OrderBy(x => x.EffectiveStartDate ?? DateTime.MinValue)
                    .ThenBy(x => x.CreateDateTime)
                    .Select(x => x.Id)
                    .ToList();

                var position = line.IndexOf(item.Id);
                item.VersionCount = Math.Max(line.Count, 1);
                item.VersionNumber = position < 0 ? 1 : position + 1;
                item.IsLatestVersion = position < 0 || position == line.Count - 1;
            }
        }

        private IQueryable<MstInsuranceTariff> BuildBaseQuery()
        {
            return _dbContext.Set<MstInsuranceTariff>()
                .AsNoTracking()
                .Include(x => x.InsuranceProvider)
                .Include(x => x.Tariff)
                .Include(x => x.PatientClass)
                .Where(x => !x.IsDelete);
        }

        private static IQueryable<MstInsuranceTariff> ApplySearch(
            IQueryable<MstInsuranceTariff> query,
            string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return query;

            var keyword = search.Trim().ToLower();

            return query.Where(x =>
                x.InsuranceTariffCode.ToLower().Contains(keyword) ||
                x.InsuranceTariffName.ToLower().Contains(keyword) ||
                (x.ExternalServiceCode != null && x.ExternalServiceCode.ToLower().Contains(keyword)) ||
                (x.ExternalClassCode != null && x.ExternalClassCode.ToLower().Contains(keyword)) ||
                (x.BenefitPlanCode != null && x.BenefitPlanCode.ToLower().Contains(keyword)) ||
                (x.BenefitPlanName != null && x.BenefitPlanName.ToLower().Contains(keyword)) ||
                (x.BillingInstruction != null && x.BillingInstruction.ToLower().Contains(keyword)) ||
                (x.ClaimInstruction != null && x.ClaimInstruction.ToLower().Contains(keyword)) ||
                (x.Description != null && x.Description.ToLower().Contains(keyword)) ||
                (x.InsuranceProvider != null && x.InsuranceProvider.InsuranceProviderCode.ToLower().Contains(keyword)) ||
                (x.Tariff != null && x.Tariff.TariffCode.ToLower().Contains(keyword)) ||
                (x.Tariff != null && x.Tariff.TariffName.ToLower().Contains(keyword)) ||
                (x.PatientClass != null && x.PatientClass.PatientClassCode.ToLower().Contains(keyword)) ||
                (x.PatientClass != null && x.PatientClass.PatientClassName.ToLower().Contains(keyword)));
        }

        private async Task<(bool IsValid, string? ErrorMessage)> ValidateRequestAsync(
            Guid? excludeId,
            CreateInsuranceTariffRequest request)
        {
            if (request.InsuranceProviderId == Guid.Empty)
                return (false, "Insurance provider wajib dipilih.");

            if (request.TariffId == Guid.Empty)
                return (false, "Tariff rumah sakit wajib dipilih.");

            if (string.IsNullOrWhiteSpace(request.InsuranceTariffName))
                return (false, "Nama insurance tariff wajib diisi.");

            if (request.ContractPrice < 0)
                return (false, "Harga kontrak tidak boleh kurang dari 0.");

            if (request.HospitalPriceSnapshot.HasValue && request.HospitalPriceSnapshot.Value < 0)
                return (false, "Snapshot harga rumah sakit tidak boleh kurang dari 0.");

            if (request.DiscountAmount.HasValue && request.DiscountAmount.Value < 0)
                return (false, "Discount amount tidak boleh kurang dari 0.");

            if (request.DiscountPercent.HasValue &&
                (request.DiscountPercent.Value < 0 || request.DiscountPercent.Value > 100))
            {
                return (false, "Discount percent harus berada di antara 0 sampai 100.");
            }

            if (request.EffectiveStartDate.HasValue && request.EffectiveEndDate.HasValue &&
                request.EffectiveEndDate.Value.Date < request.EffectiveStartDate.Value.Date)
            {
                return (false, "Tanggal akhir berlaku tidak boleh lebih kecil dari tanggal mulai berlaku.");
            }

            var providerExists = await _dbContext.Set<MstInsuranceProvider>()
                .AsNoTracking()
                .AnyAsync(x => x.Id == request.InsuranceProviderId && x.IsActive && !x.IsDelete);

            if (!providerExists)
                return (false, "Insurance provider tidak valid atau tidak aktif.");

            var tariff = await _dbContext.Set<MstTariff>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.TariffId && x.IsActive && !x.IsDelete);

            if (tariff == null)
                return (false, "Tariff rumah sakit tidak valid atau tidak aktif.");

            var patientClassId = NormalizeNullableGuid(request.PatientClassId);
            if (patientClassId.HasValue)
            {
                var patientClassExists = await _dbContext.Set<MstPatientClass>()
                    .AsNoTracking()
                    .AnyAsync(x => x.Id == patientClassId.Value && x.IsActive && !x.IsDelete);

                if (!patientClassExists)
                    return (false, "Patient class tidak valid atau tidak aktif.");
            }

            var benefitPlanCode = NormalizeNullableString(request.BenefitPlanCode)?.ToUpperInvariant();
            var startDate = request.EffectiveStartDate?.Date;
            var endDate = request.EffectiveEndDate?.Date;

            var overlapQuery = _dbContext.Set<MstInsuranceTariff>()
                .AsNoTracking()
                .Where(x =>
                    !x.IsDelete &&
                    x.InsuranceProviderId == request.InsuranceProviderId &&
                    x.TariffId == request.TariffId &&
                    x.PatientClassId == patientClassId &&
                    x.BenefitPlanCode == benefitPlanCode &&
                    x.Priority == request.Priority);

            if (excludeId.HasValue)
                overlapQuery = overlapQuery.Where(x => x.Id != excludeId.Value);

            var hasOverlap = await overlapQuery.AnyAsync(x =>
                (!endDate.HasValue || !x.EffectiveStartDate.HasValue || x.EffectiveStartDate.Value.Date <= endDate.Value) &&
                (!x.EffectiveEndDate.HasValue || !startDate.HasValue || x.EffectiveEndDate.Value.Date >= startDate.Value));

            if (hasOverlap)
            {
                return (false,
                    "Periode insurance tariff overlap dengan data lain pada provider, tariff, benefit plan, kelas, dan priority yang sama.");
            }

            return (true, null);
        }

        private static IQueryable<MstInsuranceTariff> ApplyDateFilter(
            IQueryable<MstInsuranceTariff> query,
            DateTime? startDate,
            DateTime? endDate,
            string? customPeriod)
        {
            var now = AppDateTimeHelper.OperationalDate();

            if (!string.IsNullOrWhiteSpace(customPeriod))
            {
                switch (customPeriod.Trim().ToLowerInvariant())
                {
                    case "today":
                        startDate = now;
                        endDate = now;
                        break;

                    case "last7days":
                        startDate = now.AddDays(-6);
                        endDate = now;
                        break;

                    case "thismonth":
                        startDate = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                        endDate = startDate.Value.AddMonths(1).AddDays(-1);
                        break;

                    case "lastmonth":
                        var firstDayThisMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                        startDate = firstDayThisMonth.AddMonths(-1);
                        endDate = firstDayThisMonth.AddDays(-1);
                        break;
                }
            }

            if (startDate.HasValue)
            {
                var start = startDate.Value.Date;
                query = query.Where(x => x.CreateDateTime >= start);
            }

            if (endDate.HasValue)
            {
                var end = endDate.Value.Date.AddDays(1).AddTicks(-1);
                query = query.Where(x => x.CreateDateTime <= end);
            }

            return query;
        }

        private static IQueryable<MstInsuranceTariff> ApplySorting(
            IQueryable<MstInsuranceTariff> query,
            string? sortBy,
            string? sortDirection)
        {
            var isDesc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);
            var normalizedSortBy = (sortBy ?? "sortOrder").Trim().ToLowerInvariant();

            return normalizedSortBy switch
            {
                "createdatetime" => isDesc
                    ? query.OrderByDescending(x => x.CreateDateTime)
                    : query.OrderBy(x => x.CreateDateTime),

                "insuranceprovidername" => isDesc
                    ? query.OrderByDescending(x => x.InsuranceProvider != null
                        ? x.InsuranceProvider.InsuranceProviderName
                        : string.Empty)
                    : query.OrderBy(x => x.InsuranceProvider != null
                        ? x.InsuranceProvider.InsuranceProviderName
                        : string.Empty),

                "insurancetariffcode" => isDesc
                    ? query.OrderByDescending(x => x.InsuranceTariffCode)
                    : query.OrderBy(x => x.InsuranceTariffCode),

                "insurancetariffname" => isDesc
                    ? query.OrderByDescending(x => x.InsuranceTariffName)
                    : query.OrderBy(x => x.InsuranceTariffName),

                "tariffcategoryname" => isDesc
                    ? query.OrderByDescending(x => x.Tariff != null && x.Tariff.TariffCategory != null
                        ? x.Tariff.TariffCategory.TariffCategoryName
                        : string.Empty)
                    : query.OrderBy(x => x.Tariff != null && x.Tariff.TariffCategory != null
                        ? x.Tariff.TariffCategory.TariffCategoryName
                        : string.Empty),

                "patientclassname" => isDesc
                    ? query.OrderByDescending(x => x.PatientClass != null
                        ? x.PatientClass.PatientClassName
                        : string.Empty)
                    : query.OrderBy(x => x.PatientClass != null
                        ? x.PatientClass.PatientClassName
                        : string.Empty),

                "benefitplancode" => isDesc
                    ? query.OrderByDescending(x => x.BenefitPlanCode)
                    : query.OrderBy(x => x.BenefitPlanCode),

                "contractprice" => isDesc
                    ? query.OrderByDescending(x => x.ContractPrice)
                    : query.OrderBy(x => x.ContractPrice),

                "effectivestartdate" => isDesc
                    ? query.OrderByDescending(x => x.EffectiveStartDate)
                    : query.OrderBy(x => x.EffectiveStartDate),

                "effectiveenddate" => isDesc
                    ? query.OrderByDescending(x => x.EffectiveEndDate)
                    : query.OrderBy(x => x.EffectiveEndDate),

                "isactive" => isDesc
                    ? query.OrderByDescending(x => x.IsActive)
                    : query.OrderBy(x => x.IsActive),

                _ => isDesc
                    ? query.OrderByDescending(x => x.SortOrder).ThenByDescending(x => x.InsuranceTariffName)
                    : query.OrderBy(x => x.SortOrder).ThenBy(x => x.InsuranceTariffName)
            };
        }

        private static (int PageNumber, int PageSize) NormalizePaging(int pageNumber, int pageSize)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 25;
            if (pageSize > 100) pageSize = 100;

            return (pageNumber, pageSize);
        }

        private static Guid? NormalizeNullableGuid(Guid? value)
        {
            return value.HasValue && value.Value != Guid.Empty
                ? value.Value
                : null;
        }

        private static string? NormalizeNullableString(string? value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(userIdClaim, out var userId)
                ? userId
                : Guid.Empty;
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Npgsql;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.EmergencyInstallationManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Enums;
using QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Services;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Services;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Security.Claims;

using ResponsePatientEncounterPagedResult =
    QuilvianSystemBackend.Responses.PagedResult<
        QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.DTOs.PatientEncounterResponse>;

namespace QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/health-services/registration-management/patient-encounters")]
    [AccessController(
        moduleCode: "HEALTH_SERVICE_REGISTRATION_MANAGEMENT",
        moduleName: "Health Service Registration Management",
        displayName: "Patient Encounter",
        AreaName = "HealthServices",
        ControllerName = "PatientEncounter",
        Description = "Transaksi kunjungan pasien rawat jalan dan sumber pembayaran",
        SortOrder = 2
    )]
    [Tags("Health Services / Registration Management / Patient Encounter")]
    public class PatientEncounterController : ControllerBase
    {
        private const string LogCategory = "HealthServices.RegistrationManagement";
        private const string KioskReadPolicy = "KioskRead";
        // Nama kelas dijadikan business key karena kode dan GUID master dapat
        // berbeda antar-environment. Penulisan dibandingkan secara case-insensitive
        // dan mengabaikan spasi berlebih.
        private const string DefaultOutpatientPatientClassName = "RAWAT JALAN";
        private const string EmergencyEncounterStatusLockedMessage =
            "Status kunjungan gawat darurat tidak dapat diubah dari sini. " +
            "Tutup lewat layar IGD: tandai pasien pergi sebelum ditriage, atau selesaikan/batalkan kunjungan IGD-nya.";

        private readonly ApplicationDbContext _dbContext;
        private readonly LoggerService _loggerService;
        private readonly QueueRealtimeService _queueRealtimeService;
        private readonly ClinicalDocumentIntegrityService _integrityService;
        private readonly PatientEncounterNumberService _patientEncounterNumberService;
        private readonly EmergencyRealtimeService? _emergencyRealtimeService;
        private readonly OutpatientQueueClassificationService _queueClassificationService;
        private readonly OutpatientQueueNumberAllocator _queueNumberAllocator;
        private readonly EncounterReferralService _encounterReferralService;
        private readonly RegistrationEmployeeBenefitLookupService _employeeBenefitLookup;
        private readonly DoctorScheduleQuotaService _doctorScheduleQuotaService;

        /// <summary>Batas body unggah surat rujukan: 10 berkas x 5 MB + cadangan multipart.</summary>
        private const long ReferralUploadRequestLimitBytes = 55L * 1024 * 1024;

        // Diambil dari container per request supaya konstruktor lama (dipakai harness uji) tetap sah.
        private ReferralDocumentStorageService ReferralDocumentStorage =>
            HttpContext.RequestServices.GetRequiredService<ReferralDocumentStorageService>();

        // RJ-REG-REV-BE-007: diambil per request dengan alasan yang sama.
        private OutpatientGeneralConsentService GeneralConsentService =>
            HttpContext.RequestServices.GetRequiredService<OutpatientGeneralConsentService>();

        // rawat-jalan Amendment RP (BE-RJP-008): diambil per request dengan alasan yang sama.
        private OutpatientPriorityReservationService PriorityReservationService =>
            HttpContext.RequestServices.GetRequiredService<OutpatientPriorityReservationService>();

        // kiosk Amendment PO (BE-KSK-PO-008): diambil per request dengan alasan yang sama.
        private OnlineRegistrationService OnlineRegistrationService =>
            HttpContext.RequestServices.GetRequiredService<OnlineRegistrationService>();

        // kiosk Amendment PO (BE-KSK-PO-007): diambil per request dengan alasan yang sama.
        private OnlineRegistrationCheckInService OnlineRegistrationCheckIn =>
            HttpContext.RequestServices.GetRequiredService<OnlineRegistrationCheckInService>();

        // Kalimat penolakan kuota jalur kunjungan. Check-in pendaftaran online memetakannya ke
        // KSK-VAL-PO-054; penolakan jadwal lainnya ke KSK-VAL-PO-053.
        private const string DoctorScheduleTotalQuotaFullMessage = "Kuota pasien pada jadwal dokter sudah penuh.";
        private const string DoctorScheduleAppointmentQuotaFullMessage = "Kuota appointment pada jadwal dokter sudah penuh.";
        private const string DoctorScheduleWalkInQuotaFullMessage = "Kuota walk-in pada jadwal dokter sudah penuh.";

        private const string OnlineRegistrationSourceMessage =
            "Sumber registrasi Pendaftaran Online hanya untuk check-in pendaftaran online di kiosk.";

        private IActionResult MapOnlineCheckInFailure(OnlineRegistrationPublicOutcome outcome, string message) =>
            outcome switch
            {
                OnlineRegistrationPublicOutcome.NotFound => NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, message)),
                OnlineRegistrationPublicOutcome.Conflict => Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, message)),
                _ => BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, message))
            };

        private IActionResult OnlineCheckInScheduleConflict(string? scheduleError) =>
            Conflict(ApiResponse<object>.Fail(
                StatusCodes.Status409Conflict,
                scheduleError is DoctorScheduleTotalQuotaFullMessage
                    or DoctorScheduleAppointmentQuotaFullMessage
                    or DoctorScheduleWalkInQuotaFullMessage
                    ? OnlineRegistrationCheckInService.QuotaFullMessage
                    : OnlineRegistrationCheckInService.ScheduleChangedMessage));

        private IActionResult MapPriorityReservationFailure(PriorityReservationOutcome outcome, string message) =>
            outcome switch
            {
                PriorityReservationOutcome.NotFound => NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, message)),
                PriorityReservationOutcome.Conflict => Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, message)),
                PriorityReservationOutcome.Forbidden => StatusCode(
                    StatusCodes.Status403Forbidden,
                    ApiResponse<object>.Fail(StatusCodes.Status403Forbidden, message)),
                _ => BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, message))
            };

        // rawat-jalan Cetak Antrean Admisi v1.1: diambil per request dengan alasan yang sama.
        private AdmissionTicketService AdmissionTicketService =>
            HttpContext.RequestServices.GetRequiredService<AdmissionTicketService>();

        private NewbornEncounterPaymentInheritanceService NewbornPaymentInheritance =>
            HttpContext.RequestServices.GetRequiredService<NewbornEncounterPaymentInheritanceService>();
        private readonly IConfiguration? _configuration;

        public PatientEncounterController(
            ApplicationDbContext dbContext,
            LoggerService loggerService,
            QueueRealtimeService queueRealtimeService,
            ClinicalDocumentIntegrityService integrityService,
            EmergencyRealtimeService? emergencyRealtimeService = null,
            PatientEncounterNumberService? patientEncounterNumberService = null,
            IConfiguration? configuration = null,
            OutpatientQueueClassificationService? queueClassificationService = null,
            OutpatientQueueNumberAllocator? queueNumberAllocator = null,
            EncounterReferralService? encounterReferralService = null,
            RegistrationEmployeeBenefitLookupService? employeeBenefitLookupService = null,
            DoctorScheduleQuotaService? doctorScheduleQuotaService = null)
        {
            _dbContext = dbContext;
            _loggerService = loggerService;
            _queueRealtimeService = queueRealtimeService;
            _integrityService = integrityService;
            _patientEncounterNumberService = patientEncounterNumberService ?? new PatientEncounterNumberService(dbContext);
            _emergencyRealtimeService = emergencyRealtimeService;
            // RJ-PRI-DEC-006: klasifikasi memakai resolver member CRM. Cadangan ini hanya untuk
            // konstruktor lama (harness uji); saat runtime service disuntik DI.
            _queueClassificationService = queueClassificationService
                ?? new OutpatientQueueClassificationService(
                    dbContext,
                    new PatientMembershipStatusResolver(
                        dbContext, configuration ?? new ConfigurationBuilder().Build()));
            _queueNumberAllocator = queueNumberAllocator ?? new OutpatientQueueNumberAllocator(dbContext);
            _configuration = configuration;
            _encounterReferralService = encounterReferralService
                ?? new EncounterReferralService(dbContext, configuration ?? new ConfigurationBuilder().Build());
            // BE-FIN-106: parameter opsional supaya konstruktor lama (harness uji) tetap sah.
            _employeeBenefitLookup = employeeBenefitLookupService
                ?? new RegistrationEmployeeBenefitLookupService(
                    dbContext, new EmployeeBenefitEligibilityService(dbContext), loggerService);
            // RJ-REG-REV-BE-006: parameter opsional supaya konstruktor lama (harness uji) tetap sah.
            _doctorScheduleQuotaService = doctorScheduleQuotaService ?? new DoctorScheduleQuotaService(dbContext);
        }

        /// <summary>
        /// Saklar pemblokir "satu pasien satu kunjungan aktif" (RJ-DOC-REV-BE-007/008,
        /// RJ-DOC-DEC-026). Isi <c>true</c> untuk menghidupkan aturan tanpa perubahan kode. Saklar,
        /// aturan, dan kalimatnya tinggal di <see cref="OutpatientEncounterRules"/> karena ikut
        /// dibaca pemeriksaan kelayakan admisi rawat inap (<c>ISSUE-EPS-010</c>).
        /// </summary>
        private bool IsActiveEncounterBlockEnabled =>
            OutpatientEncounterRules.IsActiveEncounterBlockEnabled(_configuration);

        [HttpGet("admin/filters/metadata")]
        [ProducesResponseType(typeof(ApiResponse<PatientEncounterFilterMetadataResponse>), StatusCodes.Status200OK)]
        [AccessPermission("PatientEncounter", "Read")]
        public async Task<IActionResult> GetFilterMetadataForAdmin()
        {
            return await GetFilterMetadataForKiosk();
        }

        [HttpGet("filters/metadata")]
        [HttpGet("kiosk/filters/metadata")]
        [Authorize(Policy = KioskReadPolicy)]
        [ProducesResponseType(typeof(ApiResponse<PatientEncounterFilterMetadataResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Patient Encounter", Description = "Melihat metadata filter patient encounter", AccessType = AccessTypes.Read, SortOrder = 1)]
        public async Task<IActionResult> GetFilterMetadataForKiosk()
        {
            var result = new PatientEncounterFilterMetadataResponse
            {
                DefaultFilter = new PatientEncounterDefaultFilterResponse(),
                CustomPeriods = new List<PatientEncounterCustomPeriodOptionResponse>
                {
                    new() { Value = "today", Label = "Hari ini" },
                    new() { Value = "last7days", Label = "7 hari terakhir" },
                    new() { Value = "thismonth", Label = "Bulan ini" },
                    new() { Value = "lastmonth", Label = "Bulan lalu" }
                },
                RelationFilters = new List<PatientEncounterRelationFilterResponse>
                {
                    new() { Value = "patientId", Label = "Patient", Endpoint = "/api/v1/health-services/patient-management/master-data/patients/options" },
                    new() { Value = "serviceUnitId", Label = "Service Unit", Endpoint = "/api/v1/health-services/master-data/service-units/options" },
                    new() { Value = "roomId", Label = "Ruangan", Endpoint = "/api/v1/health-services/master-data/rooms/options" }
                },
                SortOptions = new List<PatientEncounterSortOptionResponse>
                {
                    new() { Value = "registeredAt", Label = "Waktu registrasi" },
                    new() { Value = "encounterDate", Label = "Tanggal encounter" },
                    new() { Value = "createDateTime", Label = "Tanggal dibuat" },
                    new() { Value = "updateDateTime", Label = "Tanggal diperbarui" },
                    new() { Value = "encounterNumber", Label = "Nomor encounter" },
                    new() { Value = "patientName", Label = "Nama pasien" },
                    new() { Value = "medicalRecordNumber", Label = "Nomor rekam medis" },
                    new() { Value = "serviceUnitName", Label = "Service unit" },
                    new() { Value = "clinicName", Label = "Clinic" },
                    new() { Value = "roomName", Label = "Ruangan" },
                    new() { Value = "doctorName", Label = "Dokter" },
                    new() { Value = "encounterStatus", Label = "Status encounter" },
                    new() { Value = "paymentType", Label = "Tipe pembayaran" }
                },
                SortDirections = new List<string> { "asc", "desc" },
                PageSizeOptions = new List<int> { 10, 25, 50, 100 },
                EncounterTypeOptions = BuildEnumOptions<EncounterType>(),
                VisitTypeOptions = BuildEnumOptions<VisitType>(),
                RegistrationSourceOptions = BuildEnumOptions<EncounterRegistrationSource>(),
                EncounterStatusOptions = BuildEnumOptions<EncounterStatus>(),
                PaymentTypeOptions = BuildEnumOptions<EncounterPaymentType>(),
                ResetButtonLabel = "Reset"
            };

            await _loggerService.InfoAsync(
                LogCategory,
                "PatientEncounter.GetFilterMetadataForKiosk",
                "Mengambil metadata filter patient encounter.",
                result);

            return Ok(ApiResponse<PatientEncounterFilterMetadataResponse>.Ok(
                result,
                "Metadata filter patient encounter berhasil diambil."));
        }

        [HttpGet("summary")]
        [HttpGet("admin/summary")]
        [ProducesResponseType(typeof(ApiResponse<PatientEncounterSummaryResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Patient Encounter", Description = "Melihat ringkasan patient encounter", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("PatientEncounter", "Read")]
        public async Task<IActionResult> GetSummary(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] string? customPeriod,
            [FromQuery] Guid? patientId,
            [FromQuery] Guid? serviceUnitId,
            [FromQuery] EncounterStatus? encounterStatus,
            [FromQuery] EncounterType? encounterType,
            [FromQuery] EncounterPaymentType? paymentType,
            [FromQuery] bool? isActive)
        {
            var query = BuildBaseQuery();
            query = ApplyDateFilter(query, startDate, endDate, customPeriod);
            query = ApplyRelationFilter(query, patientId, serviceUnitId);
            query = ApplyStandardFilter(
                query,
                encounterStatus,
                encounterType,
                paymentType,
                isReferral: null,
                isActive: isActive,
                search: null);

            var result = new PatientEncounterSummaryResponse
            {
                TotalEncounter = await query.CountAsync(),
                RegisteredEncounter = await query.CountAsync(x => x.EncounterStatus == EncounterStatus.Registered),
                WaitingForNurseEncounter = await query.CountAsync(x => x.EncounterStatus == EncounterStatus.WaitingForNurse),
                WaitingForDoctorEncounter = await query.CountAsync(x => x.EncounterStatus == EncounterStatus.WaitingForDoctor),
                CompletedEncounter = await query.CountAsync(x => x.CompletedAt.HasValue),
                CancelledEncounter = await query.CountAsync(x => x.CancelledAt.HasValue || x.IsCancel),
                NoShowEncounter = await query.CountAsync(x => x.NoShowAt.HasValue),
                CashEncounter = await query.CountAsync(x => x.PaymentType == EncounterPaymentType.Cash),
                InsuranceEncounter = await query.CountAsync(x => x.PaymentType == EncounterPaymentType.Insurance),
                CompanyGuarantorEncounter = await query.CountAsync(x => x.PaymentType == EncounterPaymentType.CompanyGuarantor),
                ReferralEncounter = await query.CountAsync(x => x.IsReferral),
                FromKioskEncounter = await query.CountAsync(x => x.IsFromKiosk)
            };

            return Ok(ApiResponse<PatientEncounterSummaryResponse>.Ok(
                result,
                "Ringkasan patient encounter berhasil diambil."));
        }

        [HttpGet]
        [HttpGet("admin")]
        [ProducesResponseType(typeof(ApiResponse<ResponsePatientEncounterPagedResult>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Patient Encounter", Description = "Melihat data kunjungan pasien", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("PatientEncounter", "Read")]
        public async Task<IActionResult> GetEncounters(
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate,
            [FromQuery] string? customPeriod,
            [FromQuery] Guid? patientId,
            [FromQuery] Guid? serviceUnitId,
            [FromQuery] Guid? clinicId,
            [FromQuery] Guid? roomId,
            [FromQuery] Guid? doctorId,
            [FromQuery] EncounterStatus? encounterStatus,
            [FromQuery] EncounterType? encounterType,
            [FromQuery] EncounterPaymentType? paymentType,
            [FromQuery] bool? isReferral,
            [FromQuery] bool? isActive,
            [FromQuery] string? search,
            [FromQuery] string? sortBy = "registeredAt",
            [FromQuery] string? sortDirection = "desc",
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 25)
        {
            var paging = NormalizePaging(pageNumber, pageSize);
            pageNumber = paging.PageNumber;
            pageSize = paging.PageSize;

            var query = BuildBaseQuery();
            query = ApplyDateFilter(query, startDate, endDate, customPeriod);
            query = ApplyRelationFilter(query, patientId, serviceUnitId);
            query = ApplyStandardFilter(
                query,
                encounterStatus,
                encounterType,
                paymentType,
                isReferral,
                isActive,
                search);

            if (clinicId.HasValue && clinicId.Value != Guid.Empty)
            {
                query = query.Where(x => x.ClinicId == clinicId.Value);
            }

            if (roomId.HasValue && roomId.Value != Guid.Empty)
            {
                query = query.Where(x => x.RoomId == roomId.Value);
            }

            if (doctorId.HasValue && doctorId.Value != Guid.Empty)
            {
                query = query.Where(x => x.DoctorId == doctorId.Value);
            }

            var totalData = await query.CountAsync();
            var entities = await ApplySorting(query, sortBy, sortDirection)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var actorNames = await GetActorNameMapAsync(
                entities.SelectMany(x => new[]
                {
                    x.CreateBy,
                    x.UpdateBy,
                    x.RegisteredByUserId,
                    x.CancelledByUserId ?? Guid.Empty,
                    x.NoShowByUserId ?? Guid.Empty
                }));

            var items = entities
                .Select(x => MapResponse(x, actorNames))
                .ToList();

            var result = new ResponsePatientEncounterPagedResult
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = items
            };

            return Ok(ApiResponse<ResponsePatientEncounterPagedResult>.Ok(
                result,
                "Data kunjungan pasien berhasil diambil."));
        }

        [HttpGet("admin/options")]
        [ProducesResponseType(typeof(ApiResponse<PatientEncounterOptionPagedResponse>), StatusCodes.Status200OK)]
        [AccessPermission("PatientEncounter", "Read")]
        public async Task<IActionResult> GetEncounterOptionsForAdmin(
            [FromQuery] Guid? patientId = null,
            [FromQuery] Guid? serviceUnitId = null,
            [FromQuery] EncounterStatus? encounterStatus = null,
            [FromQuery] EncounterType? encounterType = null,
            [FromQuery] bool onlyActive = true,
            [FromQuery] string? search = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 25)
        {
            return await GetEncounterOptionsForKiosk(
                patientId,
                serviceUnitId,
                encounterStatus,
                onlyActive,
                search,
                pageNumber,
                pageSize,
                encounterType);
        }

        [HttpGet("options")]
        [HttpGet("kiosk/options")]
        [Authorize(Policy = KioskReadPolicy)]
        [ProducesResponseType(typeof(ApiResponse<PatientEncounterOptionPagedResponse>), StatusCodes.Status200OK)]
        [AccessAction("Read", "Read Patient Encounter", Description = "Melihat data pilihan patient encounter", AccessType = AccessTypes.Read, SortOrder = 1)]
        public async Task<IActionResult> GetEncounterOptionsForKiosk(
            [FromQuery] Guid? patientId = null,
            [FromQuery] Guid? serviceUnitId = null,
            [FromQuery] EncounterStatus? encounterStatus = null,
            [FromQuery] bool onlyActive = true,
            [FromQuery] string? search = null,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 25,
            [FromQuery] EncounterType? encounterType = null)
        {
            var paging = NormalizePaging(pageNumber, pageSize);
            pageNumber = paging.PageNumber;
            pageSize = paging.PageSize;

            var query = BuildBaseQuery();
            query = ApplyRelationFilter(query, patientId, serviceUnitId);

            if (encounterType.HasValue) query = query.Where(x => x.EncounterType == encounterType.Value);
            if (encounterStatus.HasValue) query = query.Where(x => x.EncounterStatus == encounterStatus.Value);
            if (onlyActive) query = query.Where(x => x.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(x =>
                    x.EncounterNumber.ToLower().Contains(keyword) ||
                    (x.Patient != null && x.Patient.FullName.ToLower().Contains(keyword)) ||
                    (x.Patient != null && x.Patient.MedicalRecordNumber.ToLower().Contains(keyword)) ||
                    (x.ServiceUnit != null && x.ServiceUnit.ServiceUnitName.ToLower().Contains(keyword)) ||
                    (x.Clinic != null && x.Clinic.ClinicName.ToLower().Contains(keyword)) ||
                    (x.Room != null && x.Room.RoomCode.ToLower().Contains(keyword)) ||
                    (x.Room != null && x.Room.RoomName.ToLower().Contains(keyword)) ||
                    (x.Doctor != null && x.Doctor.FullName.ToLower().Contains(keyword)));
            }

            var totalData = await query.CountAsync();
            var entities = await query.OrderByDescending(x => x.RegisteredAt).ThenByDescending(x => x.EncounterNumber).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            var result = new PatientEncounterOptionPagedResponse
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = totalData,
                TotalPage = (int)Math.Ceiling(totalData / (double)pageSize),
                Items = entities.Select(MapOptionResponse).ToList()
            };

            return Ok(ApiResponse<PatientEncounterOptionPagedResponse>.Ok(result, "Data pilihan patient encounter berhasil diambil."));
        }

        /// <summary>
        /// Kuota terpakai jadwal dokter pada tanggal kunjungan, untuk menonaktifkan kartu jadwal
        /// yang penuh di layar pendaftaran (<c>RJ-REG-REV-BE-006</c>, <c>RJ-REG-DEC-010</c>).
        /// Validasi simpan kunjungan tetap menjadi penjaga akhir.
        /// </summary>
        [HttpGet("doctor-schedule-quotas")]
        [ProducesResponseType(typeof(ApiResponse<List<DoctorScheduleQuotaResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        [AccessAction("Read", "Read Patient Encounter", Description = "Melihat kuota terpakai jadwal dokter per tanggal kunjungan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("PatientEncounter", "Read")]
        public async Task<IActionResult> GetDoctorScheduleQuotas(
            [FromQuery] DoctorScheduleQuotaQuery query,
            CancellationToken cancellationToken = default)
        {
            if (!DateTime.TryParseExact(
                    query.VisitDate?.Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out var visitDate))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Tanggal kunjungan wajib berformat yyyy-MM-dd."));
            }

            var result = await _doctorScheduleQuotaService.GetQuotasAsync(
                visitDate,
                query.ClinicId,
                cancellationToken);

            return Ok(ApiResponse<List<DoctorScheduleQuotaResponse>>.Ok(
                result,
                "Kuota jadwal dokter berhasil diambil."));
        }

        [HttpGet("{id:guid}")]
        [HttpGet("admin/{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<PatientEncounterDetailResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Patient Encounter", Description = "Melihat detail kunjungan pasien", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("PatientEncounter", "Read")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var entity = await BuildBaseQuery()
                .Include(x => x.PaymentSource)
                    .ThenInclude(x => x!.PaymentMethod)
                .Include(x => x.PaymentSource)
                    .ThenInclude(x => x!.InsuranceProvider)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (entity == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Kunjungan pasien tidak ditemukan."));
            }

            var actorNames = await GetActorNameMapAsync(new[]
            {
                entity.CreateBy,
                entity.UpdateBy,
                entity.RegisteredByUserId,
                entity.CancelledByUserId ?? Guid.Empty,
                entity.NoShowByUserId ?? Guid.Empty
            });

            return Ok(ApiResponse<PatientEncounterDetailResponse>.Ok(
                MapDetailResponse(entity, actorNames),
                "Detail kunjungan pasien berhasil diambil."));
        }

        /// <summary>
        /// Surat Rujukan internal terbit milik pasien yang dapat menjadi dasar pendaftaran rujukan
        /// internal (<c>RJ-REF-REV-001</c>). Surat yang sudah dipakai kunjungan aktif tidak tampil.
        /// Tanpa diagnosa dan alasan; isi lengkap surat dibuka dari detail kunjungan.
        /// </summary>
        [HttpGet("internal-referral-letters")]
        [ProducesResponseType(typeof(ApiResponse<List<InternalReferralLetterOptionResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [AccessAction("Read", "Read Patient Encounter", Description = "Melihat Surat Rujukan internal pasien untuk pendaftaran rujukan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("PatientEncounter", "Read")]
        public async Task<IActionResult> GetInternalReferralLetters(
            [FromQuery] Guid? patientId,
            [FromQuery] Guid? clinicId)
        {
            if (!patientId.HasValue || patientId.Value == Guid.Empty)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Pasien wajib dipilih untuk melihat Surat Rujukan internal."));
            }

            var response = await _encounterReferralService.GetInternalLetterOptionsAsync(
                patientId.Value,
                clinicId,
                HttpContext.RequestAborted);

            return Ok(ApiResponse<List<InternalReferralLetterOptionResponse>>.Ok(
                response,
                "Surat Rujukan internal berhasil diambil."));
        }

        /// <summary>
        /// Rincian rujukan satu kunjungan beserta surat aktif, kelengkapan, dan status terkunci
        /// (<c>RJ-DOC-REV-BE-018</c>, <c>RJ-DOC-REFERRAL-001</c>).
        /// </summary>
        [HttpGet("{encounterId:guid}/referral")]
        [ProducesResponseType(typeof(ApiResponse<EncounterReferralResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Patient Encounter", Description = "Melihat rincian rujukan kunjungan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("PatientEncounter", "Read")]
        public async Task<IActionResult> GetReferral(Guid encounterId)
        {
            var response = await _encounterReferralService.GetAsync(encounterId, HttpContext.RequestAborted);

            if (response == null)
            {
                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    "Kunjungan tidak ditemukan."));
            }

            return Ok(ApiResponse<EncounterReferralResponse>.Ok(
                response,
                "Rincian rujukan berhasil diambil."));
        }

        /// <summary>
        /// Membuat rincian rujukan (jalur Laboratorium), melengkapi, atau mengoreksinya. Ditolak
        /// sesudah konsultasi dokter dimulai; unit tujuan tidak dapat diubah (<c>RJ-DOC-DEC-078</c>).
        /// </summary>
        [HttpPut("{encounterId:guid}/referral")]
        [ProducesResponseType(typeof(ApiResponse<EncounterReferralResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Patient Encounter Referral", Description = "Melengkapi atau mengoreksi rincian rujukan kunjungan", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("PatientEncounter", "Update")]
        public async Task<IActionResult> UpsertReferral(
            Guid encounterId,
            [FromBody] UpsertEncounterReferralRequest request)
        {
            var result = await _encounterReferralService.UpsertAsync(
                encounterId,
                request,
                GetCurrentUserId(),
                HttpContext.RequestAborted);

            if (result.Status != EncounterReferralResultStatus.Success)
                return MapReferralFailure(result);

            await _loggerService.InfoAsync(
                LogCategory,
                "PatientEncounter.UpsertReferral",
                "Menyimpan rincian rujukan kunjungan.",
                new { EncounterId = encounterId, Controller = "PatientEncounter", Action = "UpsertReferral" });

            var response = await _encounterReferralService.GetAsync(encounterId, HttpContext.RequestAborted);

            return Ok(ApiResponse<EncounterReferralResponse>.Ok(response!, result.Message));
        }

        /// <summary>
        /// General Consent Rawat Jalan yang tersimpan pada kunjungan (<c>RJ-REG-REV-BE-007</c>).
        /// </summary>
        [HttpGet("{encounterId:guid}/general-consent")]
        [ProducesResponseType(typeof(ApiResponse<OutpatientGeneralConsentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Patient Encounter", Description = "Melihat General Consent Rawat Jalan kunjungan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("PatientEncounter", "Read")]
        public async Task<IActionResult> GetGeneralConsent(Guid encounterId)
        {
            var response = await GeneralConsentService.GetAsync(encounterId, HttpContext.RequestAborted);

            if (response == null)
            {
                var encounterExists = await GeneralConsentService.EncounterExistsAsync(encounterId, HttpContext.RequestAborted);

                return NotFound(ApiResponse<object>.Fail(
                    StatusCodes.Status404NotFound,
                    encounterExists ? OutpatientGeneralConsentService.NotFoundMessage : "Kunjungan tidak ditemukan."));
            }

            return Ok(ApiResponse<OutpatientGeneralConsentResponse>.Ok(
                response,
                "General Consent berhasil diambil."));
        }

        /// <summary>
        /// Menyimpan General Consent pendaftaran Rawat Jalan pasien baru sesudah kunjungan terbentuk
        /// (<c>RJ-REG-REV-BE-007</c>, <c>RJ-REG-DEC-012</c>). Satu dokumen per kunjungan: penyimpanan
        /// ulang mengembalikan consent yang sudah ada tanpa menimpanya.
        /// </summary>
        [HttpPut("{encounterId:guid}/general-consent")]
        [ProducesResponseType(typeof(ApiResponse<OutpatientGeneralConsentResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Create", "Save Outpatient General Consent", Description = "Menyimpan General Consent pendaftaran Rawat Jalan", AccessType = AccessTypes.Create, SortOrder = 2)]
        [AccessPermission("PatientEncounter", "Create")]
        public async Task<IActionResult> SaveGeneralConsent(
            Guid encounterId,
            [FromBody] OutpatientGeneralConsentSaveRequest request)
        {
            var result = await GeneralConsentService.SaveAsync(
                encounterId,
                request,
                GetCurrentUserId(),
                HttpContext.RequestAborted);

            if (result.Status == OutpatientGeneralConsentResultStatus.NotFound)
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message));

            if (result.Status != OutpatientGeneralConsentResultStatus.Success)
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.Message));

            // Tanpa nama, NIK, maupun citra tanda tangan: hanya kunjungan dan jenis penanda tangan.
            await _loggerService.InfoAsync(
                LogCategory,
                "PatientEncounter.SaveGeneralConsent",
                "Menyimpan General Consent Rawat Jalan kunjungan.",
                new
                {
                    EncounterId = encounterId,
                    ConsentId = result.Consent!.ConsentId,
                    result.Consent.SignerType,
                    Controller = "PatientEncounter",
                    Action = "SaveGeneralConsent"
                });

            return Ok(ApiResponse<OutpatientGeneralConsentResponse>.Ok(result.Consent, result.Message));
        }

        /// <summary>
        /// Mengunggah 1-10 berkas surat rujukan (PDF/JPG/PNG, maks 5 MB per berkas) ke penyimpanan
        /// privat (<c>RJ-DOC-REV-BE-019</c>, <c>RJ-DOC-DEC-081</c>).
        /// </summary>
        [HttpPost("{encounterId:guid}/referral/documents")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(ReferralUploadRequestLimitBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = ReferralUploadRequestLimitBytes)]
        [ProducesResponseType(typeof(ApiResponse<EncounterReferralResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Upload Patient Encounter Referral Document", Description = "Mengunggah surat rujukan kunjungan", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("PatientEncounter", "Update")]
        public Task<IActionResult> UploadReferralDocuments(Guid encounterId, [FromForm] List<IFormFile> files)
            => UploadReferralDocumentsCoreAsync(encounterId, files, fromKiosk: false);

        /// <summary>
        /// Unggah hasil scan surat rujukan dari Kiosk. Hanya untuk kunjungan dari Kiosk yang
        /// dibuat paling lama 30 menit lalu dan belum masuk konsultasi (<c>RJ-VAL-PM-14</c>).
        /// Kiosk tidak dapat membaca atau menghapus surat.
        /// </summary>
        [HttpPost("kiosk/{encounterId:guid}/referral/documents")]
        [Authorize(Policy = KioskReadPolicy)]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(ReferralUploadRequestLimitBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = ReferralUploadRequestLimitBytes)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
        public Task<IActionResult> UploadReferralDocumentsFromKiosk(Guid encounterId, [FromForm] List<IFormFile> files)
            => UploadReferralDocumentsCoreAsync(encounterId, files, fromKiosk: true);

        /// <summary>Isi satu surat rujukan privat (<c>inline</c>, <c>no-store</c>).</summary>
        [HttpGet("{encounterId:guid}/referral/documents/{documentId:guid}/content")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Read", "Read Patient Encounter", Description = "Membuka surat rujukan kunjungan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("PatientEncounter", "Read")]
        public async Task<IActionResult> GetReferralDocumentContent(Guid encounterId, Guid documentId)
        {
            var (result, content) = await ReferralDocumentStorage.OpenAsync(
                encounterId, documentId, HttpContext.RequestAborted);

            if (result.Status != EncounterReferralResultStatus.Success || content == null)
                return MapReferralFailure(result);

            Response.Headers["Cache-Control"] = "no-store";
            Response.Headers["X-Content-Type-Options"] = "nosniff";
            Response.Headers["Content-Disposition"] =
                new System.Net.Mime.ContentDisposition { Inline = true, FileName = content.FileName }.ToString();

            return File(content.Stream, content.ContentType);
        }

        /// <summary>Menghapus (lunak) satu surat rujukan. Ditolak sesudah konsultasi dimulai.</summary>
        [HttpDelete("{encounterId:guid}/referral/documents/{documentId:guid}")]
        [ProducesResponseType(typeof(ApiResponse<EncounterReferralResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Delete Patient Encounter Referral Document", Description = "Menghapus surat rujukan kunjungan", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("PatientEncounter", "Update")]
        public async Task<IActionResult> DeleteReferralDocument(Guid encounterId, Guid documentId)
        {
            var result = await ReferralDocumentStorage.DeleteAsync(
                encounterId, documentId, GetCurrentUserId(), HttpContext.RequestAborted);

            if (result.Status != EncounterReferralResultStatus.Success)
                return MapReferralFailure(result);

            await _loggerService.InfoAsync(
                LogCategory,
                "PatientEncounter.DeleteReferralDocument",
                "Menghapus surat rujukan kunjungan.",
                new { EncounterId = encounterId, DocumentId = documentId, Controller = "PatientEncounter", Action = "DeleteReferralDocument" });

            var response = await _encounterReferralService.GetAsync(encounterId, HttpContext.RequestAborted);

            return Ok(ApiResponse<EncounterReferralResponse>.Ok(response!, result.Message));
        }

        private async Task<IActionResult> UploadReferralDocumentsCoreAsync(
            Guid encounterId,
            List<IFormFile>? files,
            bool fromKiosk)
        {
            var uploads = (files ?? new List<IFormFile>())
                .Select(f => new ReferralDocumentStorageService.UploadFile(f.FileName, f.Length, f.OpenReadStream))
                .ToList();

            var result = await ReferralDocumentStorage.UploadAsync(
                encounterId, uploads, fromKiosk, GetCurrentUserId(), HttpContext.RequestAborted);

            if (result.Status != EncounterReferralResultStatus.Success)
                return MapReferralFailure(result);

            await _loggerService.InfoAsync(
                LogCategory,
                fromKiosk ? "PatientEncounter.UploadReferralDocumentsFromKiosk" : "PatientEncounter.UploadReferralDocuments",
                "Mengunggah surat rujukan kunjungan.",
                new { EncounterId = encounterId, FileCount = uploads.Count, Controller = "PatientEncounter", Action = "UploadReferralDocuments" });

            // Kiosk tidak menerima rincian rujukan kembali (privasi; Kiosk hanya menulis).
            if (fromKiosk)
                return Ok(ApiResponse<object>.Ok(new { encounterId, fileCount = uploads.Count }, result.Message));

            var response = await _encounterReferralService.GetAsync(encounterId, HttpContext.RequestAborted);

            return Ok(ApiResponse<EncounterReferralResponse>.Ok(response!, result.Message));
        }

        private IActionResult MapReferralFailure(EncounterReferralResult result)
            => result.Status switch
            {
                EncounterReferralResultStatus.NotFound => NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, result.Message)),
                EncounterReferralResultStatus.Conflict => Conflict(ApiResponse<object>.Fail(StatusCodes.Status409Conflict, result.Message)),
                EncounterReferralResultStatus.Forbidden => StatusCode(StatusCodes.Status403Forbidden, ApiResponse<object>.Fail(StatusCodes.Status403Forbidden, result.Message)),
                _ => BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, result.Message))
            };

        [HttpPost("admin")]
        [ProducesResponseType(typeof(ApiResponse<PatientEncounterCreateResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessPermission("PatientEncounter", "Create")]
        public async Task<IActionResult> CreateEncounterForAdmin([FromBody] PatientEncounterCreateRequest request)
        {
            // Jalur petugas admisi. Menerima Penjamin Perusahaan sejak RWI-ENC-PAYER-001 1.0.0.
            return await CreateEncounterCoreAsync(
                request,
                allowCompanyGuarantor: true,
                logScope: "PatientEncounter.CreateEncounterForAdmin");
        }

        [HttpPost]
        [HttpPost("kiosk")]
        [Authorize(Policy = KioskReadPolicy)]
        [ProducesResponseType(typeof(ApiResponse<PatientEncounterCreateResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Create", "Create Patient Encounter", Description = "Membuat transaksi kunjungan pasien dengan satu sumber pembayaran", AccessType = AccessTypes.Create, SortOrder = 2)]
        public async Task<IActionResult> CreateEncounterForKiosk([FromBody] PatientEncounterCreateRequest request)
        {
            // Kiosk menerima Tunai, Asuransi, dan Penjamin Perusahaan sejak RWI-ENC-PAYER-001
            // 1.1.0 (KSK-DEC-013, BE-KSK-003), dengan validasi yang sama persis dengan /admin.
            // Parameter tetap dipertahankan agar kedua jalur dapat dibedakan lagi tanpa
            // mengubah proses inti, dan logScope tetap membedakan asal permintaan di audit.
            return await CreateEncounterCoreAsync(
                request,
                allowCompanyGuarantor: true,
                logScope: "PatientEncounter.CreateEncounterForKiosk");
        }

        /// <summary>
        /// Proses pembuatan encounter yang dipakai bersama route petugas dan kiosk.
        /// <paramref name="allowCompanyGuarantor"/> adalah satu-satunya pembeda kemampuan
        /// keduanya, dan <paramref name="logScope"/> menjaga jejak audit tetap
        /// membedakan asal permintaan.
        /// </summary>
        private async Task<IActionResult> CreateEncounterCoreAsync(
            PatientEncounterCreateRequest request,
            bool allowCompanyGuarantor,
            string logScope)
        {
            var traceId = HttpContext.TraceIdentifier;
            Response.Headers["X-Trace-Id"] = traceId;

            // rawat-jalan Amendment RP (VAL-RP-19): reservasi prioritas hanya dilengkapi petugas admisi.
            if (request.PriorityReservationId == Guid.Empty)
                request.PriorityReservationId = null;

            if (request.PriorityReservationId.HasValue && logScope.EndsWith("ForKiosk", StringComparison.Ordinal))
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Reservasi prioritas tidak dapat dilengkapi dari kiosk."));
            }

            // rawat-jalan Cetak Antrean Admisi v1.1 (bagian 8.3): registrasi dari tiket admisi hanya
            // oleh petugas loket, dari tiket yang sedang Dilayani dan belum tertaut kunjungan.
            if (request.AdmissionTicketId == Guid.Empty)
                request.AdmissionTicketId = null;

            if (request.AdmissionTicketId is { } admissionTicketId)
            {
                if (logScope.EndsWith("ForKiosk", StringComparison.Ordinal))
                {
                    return BadRequest(ApiResponse<object>.Fail(
                        StatusCodes.Status400BadRequest,
                        "Tiket antrean admisi tidak dapat dipakai dari kiosk."));
                }

                if (request.PriorityReservationId.HasValue)
                {
                    return BadRequest(ApiResponse<object>.Fail(
                        StatusCodes.Status400BadRequest,
                        "Tiket antrean admisi dan reservasi prioritas tidak dapat dipakai bersamaan."));
                }

                var admissionTicketError = await AdmissionTicketService.ValidateForRegistrationAsync(
                    admissionTicketId,
                    HttpContext.RequestAborted);

                if (admissionTicketError != null)
                {
                    return Conflict(ApiResponse<object>.Fail(
                        StatusCodes.Status409Conflict,
                        admissionTicketError));
                }
            }

            // kiosk Amendment PO (BE-KSK-PO-007, KSK-DEC-046): check-in pendaftaran online hanya di kiosk
            // (KSK-VAL-PO-047). Pemeriksaan token, status, hari H, pasien, dan isi kunjungan ada di service;
            // bila lolos, tanggal, IsAppointment, sumber registrasi, dan rujukan dinormalisasi dari
            // pendaftaran. Reservasi prioritas dan tiket admisi sudah ditolak kiosk di atas.
            if (request.OnlineRegistrationId == Guid.Empty)
                request.OnlineRegistrationId = null;

            OnlineRegistrationCheckInPreparation? onlineCheckIn = null;

            if (request.OnlineRegistrationId.HasValue || !string.IsNullOrWhiteSpace(request.OnlineRegistrationCheckInToken))
            {
                if (!logScope.EndsWith("ForKiosk", StringComparison.Ordinal))
                {
                    return BadRequest(ApiResponse<object>.Fail(
                        StatusCodes.Status400BadRequest,
                        OnlineRegistrationCheckInService.StaffChannelMessage));
                }

                var checkInPreparation = await OnlineRegistrationCheckIn.PrepareCheckInAsync(
                    request,
                    HttpContext.RequestAborted);

                if (checkInPreparation.Outcome != OnlineRegistrationPublicOutcome.Ok || checkInPreparation.Data == null)
                    return MapOnlineCheckInFailure(checkInPreparation.Outcome, checkInPreparation.Message);

                onlineCheckIn = checkInPreparation.Data;
            }
            else if (request.RegistrationSource == EncounterRegistrationSource.OnlineRegistration)
            {
                // Sumber 7 hanya lahir dari check-in (KSK-DSN-PO-014); sebelum Amendment PO nilai ini
                // memang ditolak validasi enum, jadi kunjungan biasa tidak berubah perilaku.
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    OnlineRegistrationSourceMessage));
            }

            var now = DateTime.UtcNow;
            var operationalDate = ToUtcDate(AppDateTimeHelper.OperationalDate());

            var targetDateResult = await ResolveTargetEncounterDateAsync(
                request,
                operationalDate);

            if (!targetDateResult.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    targetDateResult.ErrorMessage ?? "Tanggal kunjungan tidak valid."));
            }

            var targetEncounterDate = targetDateResult.TargetDate;

            // kiosk Amendment PO (BE-KSK-PO-007): jadwal yang batal, berubah, atau penuh pada hari H
            // dijawab 409 dengan arahan ke loket (KSK-VAL-PO-053/054), memakai validasi jalur kunjungan
            // yang sama. Validasi lengkap di bawah tetap berjalan.
            if (onlineCheckIn != null)
            {
                var checkInSchedule = await ValidateDoctorScheduleForEncounterAsync(request, targetEncounterDate);

                if (!checkInSchedule.IsValid)
                    return OnlineCheckInScheduleConflict(checkInSchedule.ErrorMessage);
            }

            // Rawat jalan selalu menggunakan kelas pasien RAWAT JALAN yang
            // diselesaikan oleh backend. Dengan demikian kiosk/front desk tidak
            // perlu mengirim GUID kelas dan tarif dapat dicocokkan secara konsisten.
            var patientClassResolution = await ResolvePatientClassAsync(
                request,
                cancellationToken: HttpContext.RequestAborted);

            if (!patientClassResolution.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    patientClassResolution.ErrorMessage
                        ?? "Kelas pasien tidak dapat ditentukan."));
            }

            request.PatientClassId = patientClassResolution.PatientClass?.Id;

            RegPatientEncounterGuarantor? inheritedPaymentPreview = null;
            if (request.InheritedPaymentSourceId.HasValue &&
                request.InheritedPaymentSourceId.Value != Guid.Empty)
            {
                var inheritance = await NewbornPaymentInheritance.ResolveAsync(
                    request.PatientId,
                    request.InheritedPaymentSourceId.Value,
                    request.InheritedPaymentSourceExpectedAt,
                    lockSource: false,
                    HttpContext.RequestAborted);

                if (!inheritance.IsSuccess)
                {
                    var statusCode = inheritance.Status switch
                    {
                        NewbornPaymentInheritanceStatus.NotFound => StatusCodes.Status404NotFound,
                        NewbornPaymentInheritanceStatus.Conflict => StatusCodes.Status409Conflict,
                        _ => StatusCodes.Status400BadRequest
                    };

                    return StatusCode(statusCode, ApiResponse<object>.Fail(
                        statusCode,
                        inheritance.ErrorMessage ?? "Penjamin ibu tidak dapat diwariskan."));
                }

                inheritedPaymentPreview = inheritance.Source;
                request.PaymentType = inheritance.Source!.PaymentType;
            }

            var validation = await ValidateCreateRequestAsync(
                request,
                targetEncounterDate,
                operationalDate,
                allowCompanyGuarantor);

            if (!validation.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    validation.ErrorMessage ?? "Data kunjungan pasien tidak valid."));
            }

            // rawat-jalan Amendment RP (BE-RJP-008, INT-RP-03): jadwal dan kuota sudah lolos di atas
            // (VAL-RP-20). Pemeriksaan reservasi dan izin Complete ada di service reservasi.
            PriorityReservationCompletion? reservationCompletion = null;

            if (request.PriorityReservationId is { } priorityReservationId)
            {
                var preparation = await PriorityReservationService.PrepareCompletionAsync(
                    User,
                    priorityReservationId,
                    request.PatientId,
                    targetEncounterDate,
                    request.EncounterType,
                    request.ClinicId,
                    HttpContext.RequestAborted);

                if (!preparation.IsSuccess)
                    return MapPriorityReservationFailure(preparation.Outcome, preparation.Message);

                reservationCompletion = preparation.Completion;
            }

            // RJ-DOC-REV-BE-018: identitas dan rincian rujukan divalidasi sebelum transaksi.
            var isKioskChannel = logScope.EndsWith("ForKiosk", StringComparison.Ordinal);
            var referralError = await _encounterReferralService.ValidateForCreateAsync(
                request,
                isKioskChannel,
                DateOnly.FromDateTime(targetEncounterDate),
                HttpContext.RequestAborted);

            if (referralError != null)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    referralError));
            }

            var roomResolution = await ResolveEncounterRoomAsync(request);
            if (!roomResolution.IsValid)
            {
                return BadRequest(ApiResponse<object>.Fail(
                    StatusCodes.Status400BadRequest,
                    roomResolution.ErrorMessage ?? "Ruangan pelayanan tidak valid."));
            }

            var room = roomResolution.Room;

            MstPatientInsurance? patientInsurance = null;
            MstPatientCompanyGuarantor? patientCompanyGuarantor = null;

            if (inheritedPaymentPreview == null && request.PaymentType == EncounterPaymentType.Insurance)
            {
                var insuranceResult = await LoadValidPatientInsuranceAsync(
                    request.PatientId,
                    request.PatientInsuranceId!.Value,
                    targetEncounterDate);

                if (insuranceResult.Insurance == null)
                {
                    return BadRequest(ApiResponse<object>.Fail(
                        StatusCodes.Status400BadRequest,
                        insuranceResult.ErrorMessage ?? "Asuransi pasien tidak valid."));
                }

                patientInsurance = insuranceResult.Insurance;
            }
            else if (inheritedPaymentPreview == null && request.PaymentType == EncounterPaymentType.CompanyGuarantor)
            {
                var companyGuarantorResult = await LoadValidPatientCompanyGuarantorAsync(
                    request.PatientId,
                    request.PatientCompanyGuarantorId!.Value,
                    targetEncounterDate);

                if (companyGuarantorResult.PatientCompanyGuarantor == null)
                {
                    return BadRequest(ApiResponse<object>.Fail(
                        StatusCodes.Status400BadRequest,
                        companyGuarantorResult.ErrorMessage
                            ?? "Penjamin perusahaan pasien tidak valid."));
                }

                patientCompanyGuarantor = companyGuarantorResult.PatientCompanyGuarantor;
            }

            var actorUserId = GetCurrentUserId();

            var serviceUnit = await _dbContext.Set<MstServiceUnit>()
                .AsNoTracking()
                .FirstAsync(x => x.Id == request.ServiceUnitId);

            MstClinic? clinic = null;

            if (request.ClinicId.HasValue && request.ClinicId.Value != Guid.Empty)
            {
                clinic = await _dbContext.Set<MstClinic>()
                    .AsNoTracking()
                    .FirstAsync(x => x.Id == request.ClinicId.Value);
            }

            var isEmergencyEncounter = request.EncounterType == EncounterType.Emergency;
            var isScreeningRequired = clinic?.IsScreeningRequired ?? serviceUnit.IsScreeningRequired;
            var isQueueRequired = !isEmergencyEncounter && (clinic?.IsQueueRequired ?? serviceUnit.IsQueueRequired);
            var isDoctorRequired = clinic?.IsDoctorRequired ?? serviceUnit.IsDoctorRequired;

            var patient = await _dbContext.Set<MstPatient>()
                .AsNoTracking()
                .FirstAsync(x =>
                    x.Id == request.PatientId &&
                    x.IsActive &&
                    !x.IsDelete);

            var ageSnapshot = await BuildAgeSnapshotAsync(
                patient.BirthDate,
                targetEncounterDate,
                now);

            await using var transaction = await _dbContext.Database.BeginTransactionAsync();
            var transactionCommitted = false;

            // RJ-DOC-REV-BE-007: pemeriksaan di validasi tidak cukup untuk dua permintaan yang
            // datang bersamaan (ketukan ganda kiosk, dua loket). Kunci per pasien dipegang
            // database dan lepas sendiri saat transaction berakhir; permintaan kedua menunggu,
            // lalu melihat kunjungan yang baru dibuat dan ditolak.
            //
            // RJ-DOC-DEC-026: selama saklar mati, kunci dan cek ulang ini dilewati sama sekali.
            if (IsActiveEncounterBlockEnabled)
            {
                if (_dbContext.Database.IsNpgsql())
                {
                    await _dbContext.Database.ExecuteSqlRawAsync(
                        "SELECT pg_advisory_xact_lock(hashtext({0}));",
                        [$"REG_ENCOUNTER_ACTIVE_{request.PatientId:N}"],
                        HttpContext.RequestAborted);
                }

                var kunjunganAktifTerkini = await FindActiveEncounterAsync(request.PatientId);

                if (kunjunganAktifTerkini is not null)
                {
                    return BadRequest(ApiResponse<object>.Fail(
                        StatusCodes.Status400BadRequest,
                        BuildActiveEncounterMessage(kunjunganAktifTerkini)));
                }
            }

            // kiosk Amendment PO (BE-KSK-PO-008, NFR-PO-002): kunjungan Rawat Jalan berpoli menutup
            // pendaftaran online pasien pada tanggal yang sama. Kunci pendaftaran online pasien diambil
            // sesudah kunci kunjungan aktif dan sebelum kunci kuota, urutan yang sama dengan pengiriman
            // dan ubah jadwal pendaftaran online, sehingga keduanya tidak saling menunggu.
            if (!isEmergencyEncounter && request.EncounterType == EncounterType.Outpatient && clinic != null)
            {
                await OnlineRegistrationService.LockPatientForEncounterAsync(request.PatientId, HttpContext.RequestAborted);
            }

            // kiosk Amendment PO (BE-KSK-PO-002, KSK-DSN-PO-009, GATE-PO-17): pemeriksaan kuota di
            // validasi tidak cukup bagi dua permintaan yang berebut slot terakhir. Kunci kuota per
            // jadwal dan tanggal diambil sesudah kunci pasien (urutan yang sama di semua jalur agar
            // tidak saling menunggu), lalu kuota dihitung ulang dengan aturan yang sama.
            if (request.DoctorScheduleId is { } quotaScheduleId && quotaScheduleId != Guid.Empty)
            {
                var quotaVisitDate = ToUtcDate(targetEncounterDate);

                await _doctorScheduleQuotaService.AcquireQuotaLockAsync(
                    quotaScheduleId,
                    quotaVisitDate,
                    HttpContext.RequestAborted);

                var quotaSchedule = await _dbContext.Set<MstDoctorSchedule>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == quotaScheduleId && !x.IsDelete, HttpContext.RequestAborted);

                if (quotaSchedule is not null)
                {
                    var quotaRecheck = await ValidateDoctorScheduleQuotaAsync(quotaSchedule, request, quotaVisitDate);

                    if (!quotaRecheck.IsValid)
                    {
                        if (onlineCheckIn != null)
                            return OnlineCheckInScheduleConflict(quotaRecheck.ErrorMessage);

                        return BadRequest(ApiResponse<object>.Fail(
                            StatusCodes.Status400BadRequest,
                            quotaRecheck.ErrorMessage ?? "Kuota pada jadwal dokter sudah penuh."));
                    }
                }
            }

            RegAdmissionTicket? linkedAdmissionTicket = null;

            try
            {
                var encounterId = Guid.NewGuid();
                RegPatientEncounterGuarantor? inheritedPaymentSource = null;

                // rawat-jalan Cetak Antrean Admisi v1.1 (bagian 10 butir 2, 6): tiket dikunci dan
                // ditautkan di transaksi ini. Tiket yang sudah tertaut (Simpan ganda, retry) melempar
                // AdmissionTicketConflictException sehingga kunjungan dan antrean poli tidak terbentuk.
                if (request.AdmissionTicketId is { } linkedTicketId)
                {
                    linkedAdmissionTicket = await AdmissionTicketService.LinkRegistrationInTransactionAsync(
                        linkedTicketId,
                        encounterId,
                        actorUserId,
                        now,
                        HttpContext.RequestAborted);
                }

                if (request.InheritedPaymentSourceId.HasValue &&
                    request.InheritedPaymentSourceId.Value != Guid.Empty)
                {
                    var inheritance = await NewbornPaymentInheritance.ResolveAsync(
                        request.PatientId,
                        request.InheritedPaymentSourceId.Value,
                        request.InheritedPaymentSourceExpectedAt,
                        lockSource: true,
                        HttpContext.RequestAborted);

                    if (!inheritance.IsSuccess)
                    {
                        await transaction.RollbackAsync();
                        var statusCode = inheritance.Status switch
                        {
                            NewbornPaymentInheritanceStatus.NotFound => StatusCodes.Status404NotFound,
                            NewbornPaymentInheritanceStatus.Conflict => StatusCodes.Status409Conflict,
                            _ => StatusCodes.Status400BadRequest
                        };

                        return StatusCode(statusCode, ApiResponse<object>.Fail(
                            statusCode,
                            inheritance.ErrorMessage ?? "Penjamin ibu tidak dapat diwariskan."));
                    }

                    inheritedPaymentSource = inheritance.Source;
                    request.PaymentType = inheritance.Source!.PaymentType;
                }

                if (isEmergencyEncounter)
                {
                    var penjagaEpisode = await EmergencyEpisodeRule.GuardEncounterRegistrationAsync(
                        _dbContext,
                        request.PatientId,
                        encounterId,
                        request.DuplicateEpisodeOverrideReason,
                        actorUserId,
                        now,
                        HttpContext.RequestAborted);

                    if (!penjagaEpisode.Lolos)
                    {
                        await transaction.RollbackAsync();

                        return StatusCode(
                            penjagaEpisode.StatusCode,
                            ApiResponse<object>.Fail(penjagaEpisode.StatusCode, penjagaEpisode.Penolakan!));
                    }
                }

                // rawat-jalan Amendment RP (INT-RP-03/04): perubahan reservasi ikut transaksi ini dan
                // mengambil kunci per pasien sebelum kunci nomor antrean. Kunjungan IGD dan kunjungan
                // tanpa poliklinik tidak menyentuh reservasi.
                var changedReservations = new List<(RegPriorityReservation Reservation, string EventCode)>();

                if (reservationCompletion != null)
                {
                    var completed = await PriorityReservationService.CompleteInTransactionAsync(
                        reservationCompletion,
                        encounterId,
                        actorUserId,
                        HttpContext.RequestAborted);
                    changedReservations.Add((completed, RegPriorityReservationHistory.EventConverted));
                }
                else if (!isEmergencyEncounter && request.EncounterType == EncounterType.Outpatient && clinic != null)
                {
                    var closed = await PriorityReservationService.CloseForEncounterAsync(
                        request.PatientId,
                        targetEncounterDate,
                        encounterId,
                        actorUserId,
                        HttpContext.RequestAborted);
                    changedReservations.AddRange(closed.Select(x => (x, RegPriorityReservationHistory.EventRegisteredElsewhere)));
                }

                // kiosk Amendment PO (BE-KSK-PO-008, KSK-DEC-045): pendaftaran online pasien ini untuk
                // tanggal yang sama ditutup sebagai Didaftarkan lewat Jalur Lain dan ditautkan ke kunjungan
                // ini, ikut transaksi yang sama. Kunjungan IGD dan tanpa poliklinik tidak menyentuhnya.
                // Check-in (BE-KSK-PO-007) justru menyelesaikan pendaftaran itu sendiri di bawah, sesudah
                // kunjungan dan rinciannya terbentuk; INV-PO-03 menjamin tidak ada pendaftaran lain.
                if (onlineCheckIn == null &&
                    !isEmergencyEncounter &&
                    request.EncounterType == EncounterType.Outpatient &&
                    clinic != null)
                {
                    await OnlineRegistrationService.CloseForEncounterAsync(
                        request.PatientId,
                        targetEncounterDate,
                        encounterId,
                        actorUserId,
                        HttpContext.RequestAborted);
                }

                var encounter = new RegPatientEncounter
                {
                    Id = encounterId,
                    EncounterNumber = await _patientEncounterNumberService.AllocateEncounterNumberAsync(HttpContext.RequestAborted),
                    PatientId = request.PatientId,
                    ServiceUnitId = request.ServiceUnitId,
                    ClinicId = NormalizeNullableGuid(request.ClinicId),
                    RoomId = room?.Id,
                    DoctorId = NormalizeNullableGuid(request.DoctorId),
                    DoctorScheduleId = NormalizeNullableGuid(request.DoctorScheduleId),
                    DoctorServiceRuleId = NormalizeNullableGuid(request.DoctorServiceRuleId),
                    PatientClassId = patientClassResolution.PatientClass?.Id,
                    PaymentMethodId = request.PaymentType == EncounterPaymentType.Cash
                        ? NormalizeNullableGuid(request.PaymentMethodId)
                        : null,
                    KioskScanSessionId = NormalizeNullableGuid(request.KioskScanSessionId),
                    AgeCategoryId = ageSnapshot.AgeCategoryId,
                    AgeYearAtEncounter = ageSnapshot.AgeYear,
                    AgeMonthAtEncounter = ageSnapshot.AgeMonth,
                    AgeDayAtEncounter = ageSnapshot.AgeDay,
                    TotalAgeDaysAtEncounter = ageSnapshot.TotalAgeDays,
                    AgeTextAtEncounter = ageSnapshot.AgeText,
                    AgeCategoryCodeSnapshot = ageSnapshot.AgeCategoryCode,
                    AgeCategoryNameSnapshot = ageSnapshot.AgeCategoryName,
                    AgeReferenceDate = ageSnapshot.AgeReferenceDate,
                    AgeCalculatedAt = ageSnapshot.AgeCalculatedAt,
                    EncounterDate = targetEncounterDate,
                    EncounterType = request.EncounterType,
                    VisitType = request.VisitType,
                    RegistrationSource = reservationCompletion != null
                        ? EncounterRegistrationSource.PriorityReservation
                        : request.RegistrationSource,
                    PaymentType = request.PaymentType,
                    EncounterStatus = isQueueRequired
                        ? EncounterStatus.Queued
                        : EncounterStatus.Registered,
                    ChiefComplaint = NormalizeNullableText(request.ChiefComplaint),
                    IsReferral = request.IsReferral,
                    ReferralNumber = NormalizeNullableText(request.ReferralNumber),
                    IsReferralRequired = request.IsReferralRequired,
                    IsReferralVerified = request.IsReferralVerified,
                    IsNewPatient = request.IsNewPatient,
                    IsFromKiosk = request.IsFromKiosk || request.KioskScanSessionId.HasValue,
                    IsWalkIn = request.IsWalkIn,
                    IsAppointment = request.IsAppointment,
                    IsScreeningRequired = isScreeningRequired,
                    IsQueueRequired = isQueueRequired,
                    IsDoctorRequired = isDoctorRequired,
                    RegisteredAt = now,
                    RegisteredByUserId = actorUserId,
                    Notes = NormalizeNullableText(request.Notes),
                    IsActive = true,
                    CreateDateTime = now,
                    CreateBy = actorUserId,
                    IsDelete = false,
                    IsCancel = false
                };

                var paymentSource = inheritedPaymentSource == null
                    ? await BuildPaymentSourceAsync(
                        encounter.Id,
                        request,
                        patientInsurance,
                        patientCompanyGuarantor,
                        now,
                        actorUserId,
                        HttpContext.RequestAborted)
                    : await NewbornPaymentInheritance.CreateSnapshotAsync(
                        encounter.Id,
                        request.PatientId,
                        inheritedPaymentSource,
                        now,
                        actorUserId,
                        HttpContext.RequestAborted);

                ApplyEncounterPaymentSummary(encounter, paymentSource);

                _dbContext.Set<RegPatientEncounter>().Add(encounter);

                // Rincian rujukan ikut transaksi kunjungan: gagal salah satu, tidak ada keduanya.
                var encounterReferral = await _encounterReferralService.AttachToNewEncounterAsync(
                    encounter,
                    request,
                    isKioskChannel,
                    actorUserId,
                    now,
                    HttpContext.RequestAborted);
                _dbContext.Set<RegPatientEncounterGuarantor>().Add(paymentSource);

                // kiosk Amendment PO (BE-KSK-PO-007, KSK-DSN-PO-008/010): pendaftaran online menjadi
                // kunjungan di transaksi ini, bersama consent dan berkas rujukannya. Pendaftaran yang berubah
                // sesudah diperiksa melempar OnlineRegistrationCheckInConflictException (KSK-VAL-PO-055).
                if (onlineCheckIn != null)
                {
                    await OnlineRegistrationCheckIn.CompleteCheckInInTransactionAsync(
                        onlineCheckIn,
                        encounter,
                        encounterReferral,
                        actorUserId,
                        now,
                        HttpContext.RequestAborted);
                }

                RegQueue? queue = null;
                OutpatientQueueClassification? queueClassification = null;
                OutpatientQueueNumberAllocation? queueAllocation = null;

                if (isQueueRequired)
                {
                    // RJ-DOC-DEC-055/056: klasifikasi dan nomor ditentukan backend, sama untuk
                    // kiosk dan petugas karena keduanya melewati proses ini.
                    // RJ-PRI-DEC-007: status member dinilai pada hari pendaftaran (WIB), bukan
                    // tanggal kunjungan, sehingga booking ke tanggal mendatang memakai tingkat saat
                    // didaftarkan (CRM-DEC-005).
                    // RJ-PRI-DEC-007/024: kunjungan dari reservasi memakai snapshot reservasi
                    // (Reguler bila membership snapshot sudah Dibatalkan).
                    queueClassification = reservationCompletion?.Classification
                        ?? await _queueClassificationService.ClassifyAsync(
                            request.PatientId,
                            classificationDateWib: null,
                            HttpContext.RequestAborted);

                    queueAllocation = await _queueNumberAllocator.AllocateAsync(
                        targetEncounterDate,
                        request.ServiceUnitId,
                        request.ClinicId,
                        queueClassification.IsPriorityQueue,
                        HttpContext.RequestAborted);

                    var queueNumber = queueAllocation.QueueNumber;

                    queue = new RegQueue
                    {
                        Id = Guid.NewGuid(),
                        EncounterId = encounter.Id,
                        PatientId = request.PatientId,
                        ServiceUnitId = request.ServiceUnitId,
                        ClinicId = NormalizeNullableGuid(request.ClinicId),
                        DoctorId = NormalizeNullableGuid(request.DoctorId),
                        DoctorScheduleId = NormalizeNullableGuid(request.DoctorScheduleId),
                        QueueDate = targetEncounterDate,
                        QueueNumber = queueNumber,
                        QueueCode = GenerateQueueCode(clinic, queueNumber),
                        QueueScopeKey = queueAllocation.QueueScopeKey,
                        QueueStatus = isScreeningRequired
                            ? QueueStatus.WaitingForNurse
                            : QueueStatus.WaitingForDoctor,
                        IsPriorityQueue = queueClassification.IsPriorityQueue,
                        QueuePriorityLevelSnapshot = queueClassification.PriorityLevel,
                        QueueAudienceSnapshot = queueClassification.QueueAudience,
                        PublicDisplayModeSnapshot = queueClassification.PublicDisplayMode,
                        PatientMembershipIdSnapshot = queueClassification.PatientMembershipId,
                        MembershipTierIdSnapshot = queueClassification.MembershipTierId,
                        MembershipTierCodeSnapshot = queueClassification.MembershipTierCode,
                        PriorityReasonCode = queueClassification.PriorityReasonCode,
                        IsFromKiosk = encounter.IsFromKiosk,
                        IsWalkIn = request.IsWalkIn,
                        IsAppointment = request.IsAppointment,
                        IsScreeningRequired = isScreeningRequired,
                        IsDoctorRequired = isDoctorRequired,
                        IsActive = true,
                        CreateDateTime = now,
                        CreateBy = actorUserId,
                        IsDelete = false,
                        IsCancel = false
                    };

                    _dbContext.Set<RegQueue>().Add(queue);
                    encounter.EncounterStatus = isScreeningRequired
                        ? EncounterStatus.WaitingForNurse
                        : EncounterStatus.WaitingForDoctor;
                }

                if (request.KioskScanSessionId.HasValue &&
                    request.KioskScanSessionId.Value != Guid.Empty)
                {
                    var scanSession = await _dbContext.Set<TrxKioskScanSession>()
                        .FirstOrDefaultAsync(x =>
                            x.Id == request.KioskScanSessionId.Value &&
                            !x.IsDelete);

                    if (scanSession != null)
                    {
                        scanSession.IsUsedForRegistration = true;
                        scanSession.UpdateDateTime = now;
                        scanSession.UpdateBy = actorUserId;
                    }
                }

                await _dbContext.SaveChangesAsync();
                await transaction.CommitAsync();
                transactionCommitted = true;

                // rawat-jalan INT-RP-07: kabar ke layar admisi sesudah commit; gagal kirim hanya dicatat.
                foreach (var (changedReservation, eventCode) in changedReservations)
                {
                    await _queueRealtimeService.NotifyPriorityReservationChangedAsync(changedReservation, eventCode, now);
                }

                if (linkedAdmissionTicket != null)
                {
                    await AdmissionTicketService.NotifyRegistrationLinkedAsync(linkedAdmissionTicket, now);
                }

                // Kegagalan notifikasi realtime tidak boleh mengubah transaksi database
                // yang sudah berhasil commit menjadi response 500.
                if (queue != null)
                {
                    try
                    {
                        await _queueRealtimeService.NotifyQueueCreatedAsync(
                            queue,
                            actorUserId,
                            "Antrean pasien baru dibuat.");
                    }
                    catch (Exception notificationException)
                    {
                        try
                        {
                            await _loggerService.ErrorAsync(
                                LogCategory,
                                $"{logScope}.QueueNotification",
                                $"Encounter dan antrean berhasil disimpan, tetapi notifikasi realtime gagal. TraceId={traceId}; EncounterId={encounter.Id}; QueueId={queue.Id}.",
                                notificationException);
                        }
                        catch
                        {
                            // Jangan menggagalkan response utama hanya karena pencatatan
                            // kegagalan notifikasi juga mengalami masalah.
                        }
                    }
                }

                if (isEmergencyEncounter && _emergencyRealtimeService != null)
                {
                    try
                    {
                        await _emergencyRealtimeService.NotifyEmergencyPatientRegisteredAsync(
                            encounter.Id,
                            encounter.PatientId,
                            encounter.ServiceUnitId,
                            actorUserId,
                            "Pasien IGD baru terdaftar.");
                    }
                    catch
                    {
                    }
                }

                var response = new PatientEncounterCreateResponse
                {
                    EncounterId = encounter.Id,
                    EncounterNumber = encounter.EncounterNumber,
                    PatientClassId = patientClassResolution.PatientClass?.Id,
                    PatientClassCode = patientClassResolution.PatientClass?.PatientClassCode,
                    PatientClassName = patientClassResolution.PatientClass?.PatientClassName,
                    IsPatientClassAssignedAutomatically =
                        patientClassResolution.IsAssignedAutomatically,
                    EncounterStatus = encounter.EncounterStatus,
                    EncounterStatusName = BuildEnumLabel(encounter.EncounterStatus),
                    QueueId = queue?.Id,
                    QueueCode = queue?.QueueCode,
                    QueueNumber = queue?.QueueNumber,
                    QueueStatus = queue?.QueueStatus,
                    QueueStatusName = queue?.QueueStatus != null
                        ? BuildEnumLabel(queue.QueueStatus)
                        : null,
                    EncounterDate = encounter.EncounterDate,
                    QueueDate = queue?.QueueDate,
                    Referral = encounterReferral == null
                        ? null
                        : new EncounterReferralCreatedResponse
                        {
                            Id = encounterReferral.Id,
                            IsComplete = encounterReferral.IsComplete,
                            RowVersion = encounterReferral.RowVersion
                        },
                    QueueClassification = queue != null && queueClassification != null
                        ? new PatientEncounterQueueClassificationResponse
                        {
                            IsMember = queueClassification.IsMember,
                            IsPriorityQueue = queue.IsPriorityQueue,
                            IsReservedPriorityNumber = queueAllocation?.IsReservedPriorityNumber ?? false,
                            QueueAudience = queue.QueueAudienceSnapshot,
                            QueueAudienceName = queue.QueueAudienceSnapshot.ToString(),
                            PublicDisplayMode = queue.PublicDisplayModeSnapshot,
                            PublicDisplayModeName = queue.PublicDisplayModeSnapshot.ToString(),
                            // rawat-jalan BE-RJP-011 (RJ-PRI-DEC-017): tiket dan layar admisi mengarahkan
                            // pasien prioritas ke ruang tunggu prioritas.
                            PriorityWaitingLocationName = HttpContext.RequestServices
                                .GetRequiredService<IOptions<PriorityReservationOptions>>().Value
                                .ResolveWaitingLocationFor(queue.IsPriorityQueue)
                        }
                        : null,
                    IsFutureVisit = encounter.EncounterDate > operationalDate,
                    AdmissionTicketId = linkedAdmissionTicket?.Id,
                    AdmissionTicketDisplayNumber = linkedAdmissionTicket?.DisplayNumber,
                    IsQueueCreated = queue != null,
                    IsScreeningRequired = isScreeningRequired,
                    IsDoctorRequired = isDoctorRequired,
                    IsQueueRequired = isQueueRequired,
                    RoomId = encounter.RoomId,
                    RoomCode = room?.RoomCode,
                    RoomName = room?.RoomName,
                    RoomNumber = room?.RoomNumber,
                    AgeCategoryId = encounter.AgeCategoryId,
                    AgeCategoryCode = encounter.AgeCategoryCodeSnapshot,
                    AgeCategoryName = encounter.AgeCategoryNameSnapshot,
                    AgeYearAtEncounter = encounter.AgeYearAtEncounter,
                    AgeMonthAtEncounter = encounter.AgeMonthAtEncounter,
                    AgeDayAtEncounter = encounter.AgeDayAtEncounter,
                    TotalAgeDaysAtEncounter = encounter.TotalAgeDaysAtEncounter,
                    AgeTextAtEncounter = encounter.AgeTextAtEncounter,
                    AgeReferenceDate = encounter.AgeReferenceDate,
                    AgeCalculatedAt = encounter.AgeCalculatedAt,
                    Payment = MapPaymentSourceResponse(paymentSource)
                };

                try
                {
                    await _loggerService.InfoAsync(
                        LogCategory,
                        logScope,
                        $"Membuat transaksi kunjungan pasien dengan satu sumber pembayaran. TraceId={traceId}.",
                        response);
                }
                catch
                {
                    // Data sudah commit. Kegagalan audit log tidak boleh mengubah
                    // response transaksi yang sebenarnya berhasil.
                }

                return Ok(ApiResponse<PatientEncounterCreateResponse>.Ok(
                    response,
                    "Transaksi kunjungan pasien berhasil dibuat."));
            }
            catch (EncounterReferralConflictException referralConflict)
            {
                // RJ-REF-REV-005: surat internal baru saja dipakai pendaftaran lain (atau klik
                // ulang) — tidak ada kunjungan maupun rujukan ganda yang tersimpan.
                if (!transactionCommitted)
                    await transaction.RollbackAsync();

                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    referralConflict.Message));
            }
            catch (AdmissionTicketConflictException admissionTicketConflict)
            {
                // Tiket admisi berubah (sudah tertaut, ditutup, atau dibatalkan) sesudah diperiksa:
                // tidak ada kunjungan maupun antrean poli internal yang tersimpan (UAT-07, UAT-12).
                if (!transactionCommitted)
                    await transaction.RollbackAsync();

                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    admissionTicketConflict.Message));
            }
            catch (PriorityReservationConflictException reservationConflict)
            {
                // Reservasi berubah (dilengkapi atau dibatalkan petugas lain) sesudah diperiksa:
                // tidak ada kunjungan maupun perubahan reservasi yang tersimpan.
                if (!transactionCommitted)
                    await transaction.RollbackAsync();

                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    reservationConflict.Message));
            }
            catch (DbUpdateConcurrencyException) when (reservationCompletion != null && !transactionCommitted)
            {
                await transaction.RollbackAsync();

                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    OutpatientPriorityReservationService.StaleMessage));
            }
            catch (OnlineRegistrationCheckInConflictException checkInConflict)
            {
                // Pendaftaran online berubah sesudah diperiksa: kunjungan batal, status tetap Menunggu Check-in.
                if (!transactionCommitted)
                    await transaction.RollbackAsync();

                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    checkInConflict.Message));
            }
            catch (DbUpdateConcurrencyException) when (onlineCheckIn != null && !transactionCommitted)
            {
                // Petugas mengubah atau membatalkan pendaftaran pada saat yang sama (RowVersion).
                await transaction.RollbackAsync();

                return Conflict(ApiResponse<object>.Fail(
                    StatusCodes.Status409Conflict,
                    OnlineRegistrationCheckInService.RegistrationChangedMessage));
            }
            catch (DbUpdateException dbException)
            {
                var rollbackError = string.Empty;

                if (!transactionCommitted)
                {
                    try
                    {
                        await transaction.RollbackAsync();
                    }
                    catch (Exception rollbackException)
                    {
                        rollbackError = rollbackException.GetBaseException().Message;
                    }
                }

                var rootException = dbException.GetBaseException();
                var postgresException = rootException as PostgresException;
                var registrationMode = request.IsNewPatient
                    ? "NEW_PATIENT"
                    : "OLD_PATIENT";

                var trackedEntities = string.Join(
                    ", ",
                    _dbContext.ChangeTracker
                        .Entries()
                        .Select(entry =>
                            $"{entry.Metadata.ClrType.Name}:{entry.State}"));

                var databaseErrorMessage =
                    $"TraceId={traceId}; " +
                    $"RegistrationMode={registrationMode}; " +
                    $"PatientId={request.PatientId}; " +
                    $"ServiceUnitId={request.ServiceUnitId}; " +
                    $"ClinicId={request.ClinicId}; " +
                    $"RoomId={request.RoomId}; " +
                    $"DoctorId={request.DoctorId}; " +
                    $"DoctorScheduleId={request.DoctorScheduleId}; " +
                    $"DoctorServiceRuleId={request.DoctorServiceRuleId}; " +
                    $"PaymentType={request.PaymentType}; " +
                    $"PaymentMethodId={request.PaymentMethodId}; " +
                    $"PatientInsuranceId={request.PatientInsuranceId}; " +
                    $"PatientCompanyGuarantorId={request.PatientCompanyGuarantorId}; " +
                    $"KioskScanSessionId={request.KioskScanSessionId}; " +
                    $"SqlState={postgresException?.SqlState ?? "-"}; " +
                    $"Schema={postgresException?.SchemaName ?? "-"}; " +
                    $"Table={postgresException?.TableName ?? "-"}; " +
                    $"Column={postgresException?.ColumnName ?? "-"}; " +
                    $"Constraint={postgresException?.ConstraintName ?? "-"}; " +
                    $"DatabaseMessage={postgresException?.MessageText ?? rootException.Message}; " +
                    $"Detail={postgresException?.Detail ?? "-"}; " +
                    $"Hint={postgresException?.Hint ?? "-"}; " +
                    $"TrackedEntities={trackedEntities}; " +
                    $"RollbackError={(string.IsNullOrWhiteSpace(rollbackError) ? "-" : rollbackError)}";

                try
                {
                    await _loggerService.ErrorAsync(
                        LogCategory,
                        $"{logScope}.Database",
                        databaseErrorMessage,
                        dbException);
                }
                catch
                {
                    // Response tetap harus dikembalikan meskipun logger bermasalah.
                }

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail(
                        StatusCodes.Status500InternalServerError,
                        $"Database gagal menyimpan transaksi kunjungan pasien. Trace ID: {traceId}"));
            }
            catch (Exception ex)
            {
                var rollbackError = string.Empty;

                if (!transactionCommitted)
                {
                    try
                    {
                        await transaction.RollbackAsync();
                    }
                    catch (Exception rollbackException)
                    {
                        rollbackError = rollbackException.GetBaseException().Message;
                    }
                }

                var rootException = ex.GetBaseException();
                var registrationMode = request.IsNewPatient
                    ? "NEW_PATIENT"
                    : "OLD_PATIENT";

                try
                {
                    await _loggerService.ErrorAsync(
                        LogCategory,
                        logScope,
                        $"TraceId={traceId}; " +
                        $"RegistrationMode={registrationMode}; " +
                        $"TransactionCommitted={transactionCommitted}; " +
                        $"ExceptionType={rootException.GetType().FullName}; " +
                        $"Message={rootException.Message}; " +
                        $"RollbackError={(string.IsNullOrWhiteSpace(rollbackError) ? "-" : rollbackError)}",
                        ex);
                }
                catch
                {
                    // Response tetap harus dikembalikan meskipun logger bermasalah.
                }

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    ApiResponse<object>.Fail(
                        StatusCodes.Status500InternalServerError,
                        $"Terjadi kesalahan saat membuat transaksi kunjungan pasien. Trace ID: {traceId}"));
            }
        }

        [HttpPatch("{id:guid}/status")]
        [HttpPatch("admin/{id:guid}/status")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Update Patient Encounter Status", Description = "Mengubah status patient encounter", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("PatientEncounter", "Update")]
        public async Task<IActionResult> UpdateEncounterStatus(Guid id, [FromBody] PatientEncounterStatusRequest request)
        {
            if (!Enum.IsDefined(typeof(EncounterStatus), request.EncounterStatus))
            {
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Status encounter tidak valid. Gunakan nilai dari endpoint filters/metadata."));
            }

            var entity = await _dbContext.Set<RegPatientEncounter>().FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (entity == null)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Kunjungan pasien tidak ditemukan."));
            }

            if (entity.EncounterType == EncounterType.Emergency)
            {
                return StatusCode(
                    StatusCodes.Status409Conflict,
                    ApiResponse<object>.Fail(StatusCodes.Status409Conflict, EmergencyEncounterStatusLockedMessage));
            }

            if (entity.IsCancel || entity.CancelledAt.HasValue || entity.CompletedAt.HasValue)
            {
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Kunjungan yang sudah batal atau selesai tidak dapat diubah statusnya."));
            }

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();

            entity.EncounterStatus = request.EncounterStatus;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;

            if (!string.IsNullOrWhiteSpace(request.Reason))
            {
                entity.Notes = request.Reason.Trim();
            }

            // RM-DEC-003 lapis kedua — catatan klinis yang belum ditandatangani terkunci
            // otomatis saat kunjungan selesai, supaya tidak ada catatan yang menggantung
            // terbuka selamanya.
            //
            // Dipicu oleh TUJUAN perpindahan, bukan urutannya, karena endpoint ini tidak
            // memvalidasi perpindahan status (RM-CAP-019) sehingga status dapat melompat dari
            // nilai mana pun ke Completed.
            //
            // Penguncian tidak menyimpan sendiri: ia ikut SaveChanges di bawah, sehingga bila
            // penguncian gagal, perubahan status kunjungan ikut dibatalkan.
            if (request.EncounterStatus == EncounterStatus.Completed)
            {
                // BE-28 / RM-DEC-068: sumber penutupan klinis jalur ini.
                await _integrityService.LockOpenDocumentsForEncounterAsync(
                    entity.Id, actorUserId, now, entity.CompletedAt ?? now,
                    closureSource: QuilvianSystemBackend.Areas.HealthServices.MedicalRecordManagement.Enums.ClinicalClosureSource.EncounterStatusPatch);
            }

            await _dbContext.SaveChangesAsync();

            return Ok(ApiResponse<object>.Ok(null, "Status patient encounter berhasil diperbarui."));
        }

        [HttpPatch("{id:guid}/check-in")]
        [HttpPatch("admin/{id:guid}/check-in")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Check In Patient Encounter", Description = "Check-in patient encounter", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("PatientEncounter", "Update")]
        public async Task<IActionResult> CheckInEncounter(Guid id)
        {
            var entity = await _dbContext.Set<RegPatientEncounter>().FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (entity == null)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Kunjungan pasien tidak ditemukan."));
            }

            if (entity.CancelledAt.HasValue || entity.NoShowAt.HasValue || entity.CompletedAt.HasValue)
            {
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Kunjungan yang sudah selesai, no-show, atau batal tidak dapat check-in."));
            }

            entity.CheckedInAt = DateTime.UtcNow;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = GetCurrentUserId();

            await _dbContext.SaveChangesAsync();

            return Ok(ApiResponse<object>.Ok(null, "Patient encounter berhasil check-in."));
        }

        /// <summary>
        /// Menetapkan atau mencabut dokter pemeriksa pada satu kunjungan pasien.
        /// </summary>
        [HttpPatch("{id:guid}/doctor")]
        [HttpPatch("admin/{id:guid}/doctor")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Update", "Assign Doctor Patient Encounter", Description = "Menetapkan dokter pemeriksa pada kunjungan pasien", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("PatientEncounter", "Update")]
        public async Task<IActionResult> AssignEncounterDoctor(
            Guid id,
            [FromBody] PatientEncounterAssignDoctorRequest request)
        {
            var entity = await _dbContext.Set<RegPatientEncounter>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (entity == null)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Kunjungan pasien tidak ditemukan."));
            }

            if (entity.CancelledAt.HasValue || entity.NoShowAt.HasValue || entity.CompletedAt.HasValue)
            {
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Kunjungan yang sudah selesai, no-show, atau batal tidak dapat diubah dokternya."));
            }

            // Guid kosong diperlakukan sebagai pencabutan, bukan sebagai dokter ber-id nol.
            var doctorId = request?.DoctorId.HasValue == true && request.DoctorId.Value != Guid.Empty
                ? request.DoctorId.Value
                : (Guid?)null;

            if (doctorId.HasValue &&
                !await _dbContext.Set<MstDoctor>()
                    .AsNoTracking()
                    .AnyAsync(x => x.Id == doctorId.Value && !x.IsDelete && x.IsActive))
            {
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Dokter tidak ditemukan atau tidak aktif."));
            }

            entity.DoctorId = doctorId;
            entity.UpdateDateTime = DateTime.UtcNow;
            entity.UpdateBy = GetCurrentUserId();

            await _dbContext.SaveChangesAsync();

            return Ok(ApiResponse<object>.Ok(
                null,
                doctorId.HasValue
                    ? "Dokter pemeriksa berhasil ditetapkan."
                    : "Penetapan dokter pemeriksa berhasil dicabut."));
        }

        [HttpPatch("{id:guid}/cancel")]
        [HttpPatch("admin/{id:guid}/cancel")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
        [AccessAction("Update", "Cancel Patient Encounter", Description = "Membatalkan patient encounter", AccessType = AccessTypes.Update, SortOrder = 3)]
        [AccessPermission("PatientEncounter", "Update")]
        public async Task<IActionResult> CancelEncounter(Guid id, [FromBody] PatientEncounterCancelRequest request)
        {
            var entity = await _dbContext.Set<RegPatientEncounter>().FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (entity == null)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Kunjungan pasien tidak ditemukan."));
            }

            var isEmergencyEncounter = entity.EncounterType == EncounterType.Emergency;

            await using var episodeTransaction = isEmergencyEncounter
                ? await _dbContext.Database.BeginTransactionAsync(HttpContext.RequestAborted)
                : null;

            if (isEmergencyEncounter)
            {
                await EmergencyEpisodeRule.LockPatientEpisodeAsync(_dbContext, entity.PatientId, HttpContext.RequestAborted);
                await _dbContext.Entry(entity).ReloadAsync(HttpContext.RequestAborted);
            }

            if (entity.CompletedAt.HasValue)
            {
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Kunjungan yang sudah selesai tidak dapat dibatalkan."));
            }

            if (isEmergencyEncounter)
            {
                var emergencyVisitNumber = await _dbContext.Set<EmgVisit>()
                    .AsNoTracking()
                    .Where(x => x.EncounterId == entity.Id && !x.IsDelete)
                    .Select(x => x.EmergencyVisitNumber)
                    .FirstOrDefaultAsync(HttpContext.RequestAborted);

                if (emergencyVisitNumber != null)
                {
                    return StatusCode(
                        StatusCodes.Status409Conflict,
                        ApiResponse<object>.Fail(
                            StatusCodes.Status409Conflict,
                            $"Encounter ini sudah memiliki kunjungan IGD {emergencyVisitNumber}. Batalkan lewat kunjungan IGD tersebut; encounter akan ikut dibatalkan."));
                }
            }

            var now = DateTime.UtcNow;
            var actorUserId = GetCurrentUserId();

            entity.CancelledAt = now;
            entity.CancelledByUserId = actorUserId;
            entity.CancelReason = request.CancelReason.Trim();
            entity.IsCancel = true;
            entity.CancelDateTime = now;
            entity.CancelBy = actorUserId;
            entity.IsActive = false;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;

            var cancelledQueues = await CancelQueuesByEncounterAsync(entity.Id, now, actorUserId, request.CancelReason.Trim());
            await _dbContext.SaveChangesAsync();

            if (episodeTransaction != null)
            {
                await episodeTransaction.CommitAsync();
            }

            foreach (var queue in cancelledQueues)
            {
                await _queueRealtimeService.NotifyQueueCancelledAsync(queue, actorUserId, "Patient encounter dibatalkan.");
            }

            if (isEmergencyEncounter && _emergencyRealtimeService != null)
            {
                try
                {
                    await _emergencyRealtimeService.NotifyEmergencyQueueChangedAsync(
                        "EmergencyEncounterCancelled",
                        entity.Id,
                        null,
                        entity.PatientId,
                        entity.ServiceUnitId,
                        null,
                        null,
                        actorUserId,
                        "Encounter IGD dibatalkan.");
                }
                catch
                {
                }
            }

            return Ok(ApiResponse<object>.Ok(null, "Patient encounter berhasil dibatalkan."));
        }

        [HttpDelete("{id:guid}")]
        [HttpDelete("admin/{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [AccessAction("Delete", "Delete Patient Encounter", Description = "Menghapus patient encounter", AccessType = AccessTypes.Delete, SortOrder = 4)]
        [AccessPermission("PatientEncounter", "Delete")]
        public async Task<IActionResult> DeleteEncounter(Guid id, [FromBody] DeletePatientEncounterRequest? request = null)
        {
            var entity = await _dbContext.Set<RegPatientEncounter>().FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete);

            if (entity == null)
            {
                return NotFound(ApiResponse<object>.Fail(StatusCodes.Status404NotFound, "Kunjungan pasien tidak ditemukan."));
            }

            if (entity.CompletedAt.HasValue)
            {
                return BadRequest(ApiResponse<object>.Fail(StatusCodes.Status400BadRequest, "Kunjungan yang sudah selesai tidak dapat dihapus. Gunakan pembatalan atau koreksi data."));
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
            {
                entity.Notes = request.DeleteReason.Trim();
            }

            var paymentSource = await _dbContext.Set<RegPatientEncounterGuarantor>()
                .FirstOrDefaultAsync(x => x.EncounterId == id && !x.IsDelete);

            if (paymentSource != null)
            {
                paymentSource.IsDelete = true;
                paymentSource.IsActive = false;
                paymentSource.DeleteDateTime = now;
                paymentSource.DeleteBy = actorUserId;
                paymentSource.UpdateDateTime = now;
                paymentSource.UpdateBy = actorUserId;
            }

            var cancelledQueues = await CancelQueuesByEncounterAsync(entity.Id, now, actorUserId, request?.DeleteReason ?? "Encounter deleted.");
            await _dbContext.SaveChangesAsync();

            foreach (var queue in cancelledQueues)
            {
                await _queueRealtimeService.NotifyQueueCancelledAsync(queue, actorUserId, "Patient encounter dihapus.");
            }

            return Ok(ApiResponse<object>.Ok(null, "Patient encounter berhasil dihapus."));
        }

        private IQueryable<RegPatientEncounter> BuildBaseQuery()
        {
            return _dbContext.Set<RegPatientEncounter>()
                .Include(x => x.Patient)
                .Include(x => x.ServiceUnit)
                .Include(x => x.Clinic)
                .Include(x => x.Room)
                .Include(x => x.Doctor)
                .Include(x => x.PatientClass)
                .Include(x => x.AgeCategory)
                .Include(x => x.PaymentMethod)
                .Include(x => x.PaymentSource)
                .Include(x => x.RegisteredByUser)
                .Include(x => x.CancelledByUser)
                .Include(x => x.NoShowByUser)
                .Where(x => !x.IsDelete);
        }

        private static IQueryable<RegPatientEncounter> ApplyDateFilter(IQueryable<RegPatientEncounter> query, DateTime? startDate, DateTime? endDate, string? customPeriod)
        {
            if (startDate.HasValue)
            {
                var start = ToUtcDate(startDate.Value);
                query = query.Where(x => x.EncounterDate >= start);
            }

            if (endDate.HasValue)
            {
                var endExclusive = ToUtcDate(endDate.Value).AddDays(1);
                query = query.Where(x => x.EncounterDate < endExclusive);
            }

            if (!startDate.HasValue && !endDate.HasValue && !string.IsNullOrWhiteSpace(customPeriod))
            {
                var today = ToUtcDate(AppDateTimeHelper.OperationalDate());

                switch (customPeriod.Trim().ToLowerInvariant())
                {
                    case "today":
                        query = query.Where(x => x.EncounterDate >= today && x.EncounterDate < today.AddDays(1));
                        break;
                    case "last7days":
                        query = query.Where(x => x.EncounterDate >= today.AddDays(-6) && x.EncounterDate < today.AddDays(1));
                        break;
                    case "thismonth":
                        var thisMonthStart = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                        query = query.Where(x => x.EncounterDate >= thisMonthStart && x.EncounterDate < thisMonthStart.AddMonths(1));
                        break;
                    case "lastmonth":
                        var currentMonthStart = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
                        var lastMonthStart = currentMonthStart.AddMonths(-1);
                        query = query.Where(x => x.EncounterDate >= lastMonthStart && x.EncounterDate < currentMonthStart);
                        break;
                }
            }

            return query;
        }

        private static IQueryable<RegPatientEncounter> ApplyRelationFilter(IQueryable<RegPatientEncounter> query, Guid? patientId, Guid? serviceUnitId)
        {
            var normalizedPatientId = NormalizeNullableGuid(patientId);
            if (normalizedPatientId.HasValue) query = query.Where(x => x.PatientId == normalizedPatientId.Value);

            var normalizedServiceUnitId = NormalizeNullableGuid(serviceUnitId);
            if (normalizedServiceUnitId.HasValue) query = query.Where(x => x.ServiceUnitId == normalizedServiceUnitId.Value);

            return query;
        }

        private static IQueryable<RegPatientEncounter> ApplyStandardFilter(
            IQueryable<RegPatientEncounter> query,
            EncounterStatus? encounterStatus,
            EncounterType? encounterType,
            EncounterPaymentType? paymentType,
            bool? isReferral,
            bool? isActive,
            string? search)
        {
            if (encounterStatus.HasValue)
            {
                query = query.Where(x => x.EncounterStatus == encounterStatus.Value);
            }

            if (encounterType.HasValue)
            {
                query = query.Where(x => x.EncounterType == encounterType.Value);
            }

            if (paymentType.HasValue)
            {
                query = query.Where(x => x.PaymentType == paymentType.Value);
            }

            if (isReferral.HasValue)
            {
                query = query.Where(x => x.IsReferral == isReferral.Value);
            }

            if (isActive.HasValue)
            {
                query = query.Where(x => x.IsActive == isActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();

                query = query.Where(x =>
                    x.EncounterNumber.ToLower().Contains(keyword) ||
                    (x.Patient != null && x.Patient.PatientCode.ToLower().Contains(keyword)) ||
                    (x.Patient != null && x.Patient.FullName.ToLower().Contains(keyword)) ||
                    (x.Patient != null && x.Patient.MedicalRecordNumber.ToLower().Contains(keyword)) ||
                    (x.ServiceUnit != null && x.ServiceUnit.ServiceUnitName.ToLower().Contains(keyword)) ||
                    (x.Clinic != null && x.Clinic.ClinicName.ToLower().Contains(keyword)) ||
                    (x.Room != null && x.Room.RoomName.ToLower().Contains(keyword)) ||
                    (x.Room != null && x.Room.RoomNumber != null && x.Room.RoomNumber.ToLower().Contains(keyword)) ||
                    (x.Doctor != null && x.Doctor.FullName.ToLower().Contains(keyword)) ||
                    (x.PaymentMethod != null && x.PaymentMethod.PaymentMethodName.ToLower().Contains(keyword)) ||
                    (x.AgeCategoryCodeSnapshot != null && x.AgeCategoryCodeSnapshot.ToLower().Contains(keyword)) ||
                    (x.AgeCategoryNameSnapshot != null && x.AgeCategoryNameSnapshot.ToLower().Contains(keyword)) ||
                    (x.AgeTextAtEncounter != null && x.AgeTextAtEncounter.ToLower().Contains(keyword)) ||
                    (x.PaymentSource != null &&
                     x.PaymentSource.PaymentSourceNameSnapshot != null &&
                     x.PaymentSource.PaymentSourceNameSnapshot.ToLower().Contains(keyword)) ||
                    (x.ReferralNumber != null && x.ReferralNumber.ToLower().Contains(keyword)));
            }

            return query;
        }

        /// <summary>
        /// Kunjungan Rawat Jalan berklinik yang masih menghalangi pendaftaran, tanggal berapa pun
        /// (RJ-DOC-REV-BE-007), memakai <see cref="OutpatientEncounterRules.FindBlockingEncounterAsync"/>.
        /// </summary>
        private Task<BlockingEncounterInfo?> FindActiveEncounterAsync(Guid patientId) =>
            OutpatientEncounterRules.FindBlockingEncounterAsync(_dbContext, patientId, HttpContext.RequestAborted);

        private static string BuildActiveEncounterMessage(BlockingEncounterInfo kunjungan) =>
            OutpatientEncounterRules.BuildActiveEncounterMessage(kunjungan);

        private async Task<(bool IsValid, string? ErrorMessage)> ValidateCreateRequestAsync(
            PatientEncounterCreateRequest request,
            DateTime targetEncounterDate,
            DateTime operationalDate,
            bool allowCompanyGuarantor)
        {
            if (request.PatientId == Guid.Empty)
            {
                return (false, "Pasien wajib dipilih.");
            }

            if (request.ServiceUnitId == Guid.Empty && request.EncounterType == EncounterType.Inpatient)
            {
                var defaultInpatientUnit = await _dbContext.Set<MstServiceUnit>()
                    .AsNoTracking()
                    .Where(ServiceUnitRegistrationRules.InpatientRegistrationEligible)
                    .OrderBy(x => x.SortOrder)
                    .ThenBy(x => x.ServiceUnitName)
                    .Select(x => (Guid?)x.Id)
                    .FirstOrDefaultAsync();

                if (defaultInpatientUnit.HasValue)
                {
                    request.ServiceUnitId = defaultInpatientUnit.Value;
                }
            }

            if (request.ServiceUnitId == Guid.Empty)
            {
                return (false, "Service unit wajib dipilih.");
            }

            if (!Enum.IsDefined(typeof(EncounterType), request.EncounterType))
            {
                return (false, "Tipe encounter tidak valid. Gunakan nilai dari endpoint filters/metadata.");
            }

            if (!Enum.IsDefined(typeof(VisitType), request.VisitType))
            {
                return (false, "Tipe visit tidak valid. Gunakan nilai dari endpoint filters/metadata.");
            }

            if (!Enum.IsDefined(typeof(EncounterRegistrationSource), request.RegistrationSource))
            {
                return (false, "Sumber registrasi tidak valid. Gunakan nilai dari endpoint filters/metadata.");
            }

            if (!Enum.IsDefined(typeof(EncounterPaymentType), request.PaymentType))
            {
                return (false, "Tipe pembayaran tidak valid. Gunakan nilai dari endpoint filters/metadata.");
            }

            // Penjaga jalur: kini kedua route (admin dan kiosk) mengirim allowCompanyGuarantor
            // = true (RWI-ENC-PAYER-001 1.1.0). Dipertahankan untuk pemanggil yang kelak
            // sengaja menutup Penjamin Perusahaan.
            if (request.PaymentType == EncounterPaymentType.CompanyGuarantor &&
                !allowCompanyGuarantor)
            {
                return (false, "Tipe pembayaran Penjamin Perusahaan hanya tersedia pada registrasi petugas.");
            }

            var patientExists = await _dbContext.Set<MstPatient>()
                .AsNoTracking()
                .AnyAsync(x =>
                    x.Id == request.PatientId &&
                    x.IsActive &&
                    !x.IsDelete);

            if (!patientExists)
            {
                return (false, "Pasien tidak valid atau tidak aktif.");
            }

            if (IsActiveEncounterBlockEnabled)
            {
                var kunjunganAktif = await FindActiveEncounterAsync(request.PatientId);

                if (kunjunganAktif is not null)
                {
                    return (false, BuildActiveEncounterMessage(kunjunganAktif));
                }
            }



            var serviceUnitExists = await _dbContext.Set<MstServiceUnit>()
                .AsNoTracking()
                .AnyAsync(x =>
                    x.Id == request.ServiceUnitId &&
                    x.IsActive &&
                    !x.IsDelete &&
                    x.IsAvailableForRegistration);

            if (!serviceUnitExists)
            {
                return (false, "Service unit tidak valid, tidak aktif, atau tidak tersedia untuk registrasi.");
            }

            if (request.EncounterType == EncounterType.Inpatient)
            {
                var isInpatientUnit = await _dbContext.Set<MstServiceUnit>()
                    .AsNoTracking()
                    .Where(ServiceUnitRegistrationRules.InpatientRegistrationEligible)
                    .AnyAsync(x => x.Id == request.ServiceUnitId);

                if (!isInpatientUnit)
                {
                    return (false, "Unit tujuan untuk kunjungan rawat inap wajib merupakan unit layanan bertipe rawat inap.");
                }
            }

            if (request.ClinicId.HasValue && request.ClinicId.Value != Guid.Empty)
            {
                var clinicExists = await _dbContext.Set<MstClinic>()
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.Id == request.ClinicId.Value &&
                        x.ServiceUnitId == request.ServiceUnitId &&
                        x.IsActive &&
                        !x.IsDelete &&
                        x.IsAvailableForRegistration);

                if (!clinicExists)
                {
                    return (false, "Clinic tidak valid, tidak aktif, atau tidak tersedia untuk registrasi.");
                }
            }

            if (request.DoctorId.HasValue && request.DoctorId.Value != Guid.Empty)
            {
                var doctorExists = await _dbContext.Set<MstDoctor>()
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.Id == request.DoctorId.Value &&
                        x.IsActive &&
                        !x.IsDelete);

                if (!doctorExists)
                {
                    return (false, "Dokter tidak valid atau tidak aktif.");
                }
            }

            if (targetEncounterDate < operationalDate)
            {
                return (false, "Tanggal kunjungan tidak boleh lebih kecil dari tanggal operasional.");
            }

            if (request.IsAppointment &&
                !request.VisitDate.HasValue &&
                request.DoctorScheduleId.HasValue)
            {
                var scheduleType = await _dbContext.Set<MstDoctorSchedule>()
                    .AsNoTracking()
                    .Where(x =>
                        x.Id == request.DoctorScheduleId.Value &&
                        !x.IsDelete)
                    .Select(x => x.ScheduleType)
                    .FirstOrDefaultAsync();

                if (scheduleType == DoctorScheduleType.WeeklyRecurring)
                {
                    return (false, "Tanggal kunjungan wajib diisi untuk booking jadwal dokter mingguan.");
                }
            }

            if (request.DoctorScheduleId.HasValue &&
                request.DoctorScheduleId.Value != Guid.Empty)
            {
                var scheduleValidation = await ValidateDoctorScheduleForEncounterAsync(
                    request,
                    targetEncounterDate);

                if (!scheduleValidation.IsValid)
                {
                    return scheduleValidation;
                }
            }

            if (request.DoctorServiceRuleId.HasValue &&
                request.DoctorServiceRuleId.Value != Guid.Empty)
            {
                var ruleExists = await _dbContext.Set<MstDoctorServiceRule>()
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.Id == request.DoctorServiceRuleId.Value &&
                        x.IsActive &&
                        !x.IsDelete &&
                        x.RuleType != DoctorServiceRuleType.Visit &&
                        (!request.DoctorId.HasValue || x.DoctorId == request.DoctorId.Value) &&
                        x.ServiceUnitId == request.ServiceUnitId);

                if (!ruleExists)
                {
                    return (false, "Doctor service rule tidak valid, tidak aktif, atau tidak sesuai dokter/service unit.");
                }
            }

            if (request.PatientClassId.HasValue &&
                request.PatientClassId.Value != Guid.Empty)
            {
                var patientClassExists = await _dbContext.Set<MstPatientClass>()
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.Id == request.PatientClassId.Value &&
                        x.IsActive &&
                        !x.IsDelete);

                if (!patientClassExists)
                {
                    return (false, "Patient class tidak valid atau tidak aktif.");
                }
            }

            var hasInheritedPayment = request.InheritedPaymentSourceId.HasValue &&
                request.InheritedPaymentSourceId.Value != Guid.Empty;

            if (hasInheritedPayment)
            {
                if (!request.InheritedPaymentSourceExpectedAt.HasValue)
                {
                    return (false, "Versi sumber penjamin ibu wajib diisi.");
                }

                if ((request.PaymentMethodId.HasValue && request.PaymentMethodId.Value != Guid.Empty) ||
                    (request.PatientInsuranceId.HasValue && request.PatientInsuranceId.Value != Guid.Empty) ||
                    (request.PatientCompanyGuarantorId.HasValue && request.PatientCompanyGuarantorId.Value != Guid.Empty))
                {
                    return (false, "Penjamin turunan dari ibu tidak boleh digabung dengan pilihan penjamin manual.");
                }
            }
            else if (request.PaymentType == EncounterPaymentType.Cash)
            {
                if (request.PatientInsuranceId.HasValue &&
                    request.PatientInsuranceId.Value != Guid.Empty)
                {
                    return (false, "PatientInsuranceId harus kosong untuk pembayaran Tunai.");
                }

                if (request.PatientCompanyGuarantorId.HasValue &&
                    request.PatientCompanyGuarantorId.Value != Guid.Empty)
                {
                    return (false, "PatientCompanyGuarantorId harus kosong untuk pembayaran Tunai.");
                }

                if (request.PaymentMethodId.HasValue &&
                    request.PaymentMethodId.Value != Guid.Empty)
                {
                    var paymentMethodExists = await _dbContext.Set<MstPaymentMethod>()
                        .AsNoTracking()
                        .AnyAsync(x =>
                            x.Id == request.PaymentMethodId.Value &&
                            x.IsActive &&
                            !x.IsDelete &&
                            x.IsAvailableForRegistration);

                    if (!paymentMethodExists)
                    {
                        return (false, "Metode pembayaran tidak valid atau tidak tersedia untuk registrasi.");
                    }
                }
            }
            else if (request.PaymentType == EncounterPaymentType.Insurance)
            {
                if (request.PaymentMethodId.HasValue &&
                    request.PaymentMethodId.Value != Guid.Empty)
                {
                    return (false, "PaymentMethodId harus kosong untuk pembayaran Asuransi.");
                }

                if (request.PatientCompanyGuarantorId.HasValue &&
                    request.PatientCompanyGuarantorId.Value != Guid.Empty)
                {
                    return (false, "PatientCompanyGuarantorId harus kosong untuk pembayaran Asuransi.");
                }

                if (!request.PatientInsuranceId.HasValue ||
                    request.PatientInsuranceId.Value == Guid.Empty)
                {
                    return (false, "PatientInsuranceId wajib diisi untuk pembayaran Asuransi.");
                }

                var insuranceResult = await LoadValidPatientInsuranceAsync(
                    request.PatientId,
                    request.PatientInsuranceId.Value,
                    targetEncounterDate);

                if (insuranceResult.Insurance == null)
                {
                    return (false, insuranceResult.ErrorMessage ?? "Asuransi pasien tidak valid.");
                }
            }
            else
            {
                if (request.PaymentMethodId.HasValue &&
                    request.PaymentMethodId.Value != Guid.Empty)
                {
                    return (false, "PaymentMethodId harus kosong untuk pembayaran Penjamin Perusahaan.");
                }

                if (request.PatientInsuranceId.HasValue &&
                    request.PatientInsuranceId.Value != Guid.Empty)
                {
                    return (false, "PatientInsuranceId harus kosong untuk pembayaran Penjamin Perusahaan.");
                }

                if (!request.PatientCompanyGuarantorId.HasValue ||
                    request.PatientCompanyGuarantorId.Value == Guid.Empty)
                {
                    return (false, "PatientCompanyGuarantorId wajib diisi untuk pembayaran Penjamin Perusahaan.");
                }

                var companyGuarantorResult = await LoadValidPatientCompanyGuarantorAsync(
                    request.PatientId,
                    request.PatientCompanyGuarantorId.Value,
                    targetEncounterDate);

                if (companyGuarantorResult.PatientCompanyGuarantor == null)
                {
                    return (false, companyGuarantorResult.ErrorMessage
                        ?? "Penjamin perusahaan pasien tidak valid.");
                }
            }

            if (request.KioskScanSessionId.HasValue &&
                request.KioskScanSessionId.Value != Guid.Empty)
            {
                var scanSession = await _dbContext.Set<TrxKioskScanSession>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.Id == request.KioskScanSessionId.Value &&
                        !x.IsDelete &&
                        !x.IsUsedForRegistration);

                if (scanSession == null)
                {
                    return (false, "Kiosk scan session tidak valid atau sudah digunakan.");
                }

                if (scanSession.PatientId.HasValue &&
                    scanSession.PatientId.Value != request.PatientId)
                {
                    return (false, "Kiosk scan session tidak sesuai dengan pasien yang dipilih.");
                }
            }

            if (request.IsReferralRequired && !request.IsReferral)
            {
                return (false, "Referral wajib ditandai aktif jika rujukan diperlukan.");
            }

            if (request.IsReferral &&
                request.IsReferralVerified &&
                string.IsNullOrWhiteSpace(request.ReferralNumber))
            {
                return (false, "Nomor referral wajib diisi jika referral sudah diverifikasi.");
            }

            return (true, null);
        }

        private async Task<PatientClassResolution> ResolvePatientClassAsync(
            PatientEncounterCreateRequest request,
            CancellationToken cancellationToken = default)
        {
            // Untuk rawat jalan, kelas ditentukan penuh oleh backend. Nilai yang
            // mungkin dikirim frontend sengaja tidak dipakai agar kiosk, front desk,
            // appointment, dan mobile menghasilkan konteks tarif yang sama.
            if (request.EncounterType == EncounterType.Outpatient)
            {
                var activeClasses = await _dbContext.Set<MstPatientClass>()
                    .AsNoTracking()
                    .Where(x => x.IsActive && !x.IsDelete)
                    .OrderBy(x => x.PatientClassName)
                    .ThenBy(x => x.Id)
                    .ToListAsync(cancellationToken);

                var expectedName = NormalizeLookupText(
                    DefaultOutpatientPatientClassName);

                var matches = activeClasses
                    .Where(x => NormalizeLookupText(x.PatientClassName) == expectedName)
                    .ToList();

                if (matches.Count == 0)
                {
                    return PatientClassResolution.Fail(
                        $"Master kelas pasien '{DefaultOutpatientPatientClassName}' " +
                        "tidak ditemukan atau tidak aktif.");
                }

                if (matches.Count > 1)
                {
                    return PatientClassResolution.Fail(
                        $"Ditemukan lebih dari satu master kelas aktif bernama " +
                        $"'{DefaultOutpatientPatientClassName}'. Nonaktifkan atau " +
                        "rapikan data duplikat agar pemilihan tarif tidak ambigu.");
                }

                return PatientClassResolution.Success(
                    matches[0],
                    isAssignedAutomatically: true);
            }

            var requestedPatientClassId =
                NormalizeNullableGuid(request.PatientClassId);

            if (!requestedPatientClassId.HasValue)
            {
                return PatientClassResolution.Success(
                    patientClass: null,
                    isAssignedAutomatically: false);
            }

            var requestedClass = await _dbContext.Set<MstPatientClass>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == requestedPatientClassId.Value &&
                    x.IsActive &&
                    !x.IsDelete,
                    cancellationToken);

            if (requestedClass == null)
            {
                return PatientClassResolution.Fail(
                    "Patient class tidak ditemukan, tidak aktif, atau sudah dihapus.");
            }

            return PatientClassResolution.Success(
                requestedClass,
                isAssignedAutomatically: false);
        }

        private async Task<(bool IsValid, string? ErrorMessage, MstRoom? Room)> ResolveEncounterRoomAsync(
            PatientEncounterCreateRequest request)
        {
            var requestedRoomId = NormalizeNullableGuid(request.RoomId);
            Guid? scheduleRoomId = null;

            if (request.DoctorScheduleId.HasValue &&
                request.DoctorScheduleId.Value != Guid.Empty)
            {
                scheduleRoomId = await _dbContext.Set<MstDoctorSchedule>()
                    .AsNoTracking()
                    .Where(x =>
                        x.Id == request.DoctorScheduleId.Value &&
                        !x.IsDelete)
                    .Select(x => x.RoomId)
                    .FirstOrDefaultAsync();
            }

            if (requestedRoomId.HasValue &&
                scheduleRoomId.HasValue &&
                requestedRoomId.Value != scheduleRoomId.Value)
            {
                return (
                    false,
                    "Ruangan yang dipilih tidak sesuai dengan ruangan pada jadwal dokter.",
                    null);
            }

            var resolvedRoomId = scheduleRoomId ?? requestedRoomId;
            if (!resolvedRoomId.HasValue)
            {
                return (true, null, null);
            }

            var room = await _dbContext.Set<MstRoom>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == resolvedRoomId.Value &&
                    x.IsActive &&
                    !x.IsDelete);

            if (room == null)
            {
                return (false, "Ruangan tidak ditemukan, tidak aktif, atau sudah dihapus.", null);
            }

            if (room.ServiceUnitId != request.ServiceUnitId)
            {
                return (false, "Ruangan tidak sesuai dengan service unit pada encounter.", null);
            }

            var patientClassId = NormalizeNullableGuid(request.PatientClassId);
            if (room.PatientClassId.HasValue &&
                patientClassId.HasValue &&
                room.PatientClassId.Value != patientClassId.Value)
            {
                return (false, "Ruangan tidak sesuai dengan patient class yang dipilih.", null);
            }

            return (true, null, room);
        }

        private async Task<(MstPatientInsurance? Insurance, string? ErrorMessage)> LoadValidPatientInsuranceAsync(
            Guid patientId,
            Guid patientInsuranceId,
            DateTime encounterDate)
        {
            if (patientInsuranceId == Guid.Empty)
            {
                return (null, "PatientInsuranceId wajib diisi.");
            }

            var insurance = await _dbContext.Set<MstPatientInsurance>()
                .AsNoTracking()
                .Include(x => x.InsuranceProvider)
                .FirstOrDefaultAsync(x =>
                    x.Id == patientInsuranceId &&
                    !x.IsDelete);

            if (insurance == null)
            {
                return (null, "Asuransi pasien tidak ditemukan.");
            }

            if (insurance.PatientId != patientId)
            {
                return (null, "Asuransi yang dipilih bukan milik pasien pada encounter.");
            }

            if (!insurance.IsActive)
            {
                return (null, "Asuransi pasien tidak aktif.");
            }

            if (!insurance.IsEligible)
            {
                return (null, "Asuransi pasien tidak eligible.");
            }

            if (insurance.InsuranceProvider == null ||
                !insurance.InsuranceProvider.IsActive ||
                insurance.InsuranceProvider.IsDelete)
            {
                return (null, "Provider asuransi tidak valid atau tidak aktif.");
            }

            var encounterDay = ToUtcDate(encounterDate);

            if (insurance.EffectiveStartDate.HasValue &&
                ToUtcDate(insurance.EffectiveStartDate.Value) > encounterDay)
            {
                return (null, "Polis asuransi belum berlaku pada tanggal kunjungan.");
            }

            if (insurance.EffectiveEndDate.HasValue &&
                ToUtcDate(insurance.EffectiveEndDate.Value) < encounterDay)
            {
                return (null, "Polis asuransi sudah kedaluwarsa pada tanggal kunjungan.");
            }

            return (insurance, null);
        }

        /// <summary>
        /// Memeriksa kartu hubungan pasien-perusahaan dengan urutan pemeriksaan yang sama
        /// seperti asuransi: keberadaan, kepemilikan, keaktifan, eligibility, keaktifan
        /// master perusahaan, lalu masa berlaku pada tanggal kunjungan.
        /// </summary>
        /// <remarks>
        /// Pesan kegagalan sengaja tidak menyebut pasien, perusahaan, atau nomor karyawan
        /// pemilik kartu, sehingga kartu milik pasien lain tidak dapat dipakai untuk
        /// menyimpulkan data pasien tersebut.
        /// </remarks>
        private async Task<(MstPatientCompanyGuarantor? PatientCompanyGuarantor, string? ErrorMessage)>
            LoadValidPatientCompanyGuarantorAsync(
                Guid patientId,
                Guid patientCompanyGuarantorId,
                DateTime encounterDate)
        {
            if (patientCompanyGuarantorId == Guid.Empty)
            {
                return (null, "PatientCompanyGuarantorId wajib diisi.");
            }

            var companyGuarantor = await _dbContext.Set<MstPatientCompanyGuarantor>()
                .AsNoTracking()
                .Include(x => x.CompanyGuarantor)
                .FirstOrDefaultAsync(x =>
                    x.Id == patientCompanyGuarantorId &&
                    !x.IsDelete);

            if (companyGuarantor == null)
            {
                return (null, "Penjamin perusahaan pasien tidak ditemukan.");
            }

            if (companyGuarantor.PatientId != patientId)
            {
                return (null, "Penjamin perusahaan yang dipilih bukan milik pasien pada encounter.");
            }

            if (!companyGuarantor.IsActive)
            {
                return (null, "Penjamin perusahaan pasien tidak aktif.");
            }

            if (!companyGuarantor.IsEligible)
            {
                return (null, "Penjamin perusahaan pasien tidak eligible.");
            }

            if (companyGuarantor.CompanyGuarantor == null ||
                !companyGuarantor.CompanyGuarantor.IsActive ||
                companyGuarantor.CompanyGuarantor.IsDelete)
            {
                return (null, "Perusahaan penjamin tidak valid atau tidak aktif.");
            }

            var encounterDay = ToUtcDate(encounterDate);

            if (companyGuarantor.EffectiveStartDate.HasValue &&
                ToUtcDate(companyGuarantor.EffectiveStartDate.Value) > encounterDay)
            {
                return (null, "Penjamin perusahaan belum berlaku pada tanggal kunjungan.");
            }

            if (companyGuarantor.EffectiveEndDate.HasValue &&
                ToUtcDate(companyGuarantor.EffectiveEndDate.Value) < encounterDay)
            {
                return (null, "Penjamin perusahaan sudah kedaluwarsa pada tanggal kunjungan.");
            }

            // BE-FIN-106, FIN-DEC-204, BE-FIN-140, FIN-DEC-256: kartu atas penjamin internal (RS Benefit) hanya sah bila pegawai atau
            // anggota keluarganya terdaftar dan terverifikasi di HR pada tanggal kunjungan. Gagal tertutup
            // bila HR tidak dapat dibaca; petugas diarahkan mendaftarkan sebagai Pasien Umum.
            // Untuk kartu hasil sinkronisasi otomatis, NIK, tanggal lahir, dan jenis ID dicocokkan ulang dengan data HR.
            var benefitCheck = await _employeeBenefitLookup.ValidateCardForServiceAsync(
                companyGuarantor.CompanyGuarantorId,
                companyGuarantor.BenefitOwnerWorkforceProfileId,
                companyGuarantor.EmployeeId,
                companyGuarantor.FamilyMemberId,
                encounterDate,
                patientId,
                patientCompanyGuarantorId,
                HttpContext?.RequestAborted ?? CancellationToken.None);

            if (!benefitCheck.IsValid)
            {
                return (null, benefitCheck.Message);
            }

            return (companyGuarantor, null);
        }

        private async Task<(bool IsValid, string? ErrorMessage, DateTime TargetDate)> ResolveTargetEncounterDateAsync(
            PatientEncounterCreateRequest request,
            DateTime operationalDate)
        {
            var requestedVisitDate = request.VisitDate;

            if (requestedVisitDate.HasValue)
            {
                return (true, null, ToUtcDate(requestedVisitDate.Value));
            }

            if (request.IsAppointment && request.DoctorScheduleId.HasValue && request.DoctorScheduleId.Value != Guid.Empty)
            {
                var schedule = await _dbContext.Set<MstDoctorSchedule>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.Id == request.DoctorScheduleId.Value &&
                        !x.IsDelete);

                if (schedule == null)
                {
                    return (false, "Jadwal dokter tidak ditemukan.", operationalDate);
                }

                if (schedule.ScheduleType != DoctorScheduleType.WeeklyRecurring && schedule.PracticeDate.HasValue)
                {
                    return (true, null, ToUtcDate(schedule.PracticeDate.Value));
                }

                return (false, "Tanggal kunjungan wajib diisi untuk booking jadwal dokter mingguan.", operationalDate);
            }

            return (true, null, operationalDate);
        }

        private async Task<(bool IsValid, string? ErrorMessage)> ValidateDoctorScheduleForEncounterAsync(
            PatientEncounterCreateRequest request,
            DateTime targetEncounterDate)
        {
            var schedule = await _dbContext.Set<MstDoctorSchedule>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.Id == request.DoctorScheduleId!.Value &&
                    x.IsActive &&
                    !x.IsDelete &&
                    x.ScheduleStatus == DoctorScheduleStatus.Active &&
                    (!request.DoctorId.HasValue || x.DoctorId == request.DoctorId.Value) &&
                    x.ServiceUnitId == request.ServiceUnitId &&
                    (!request.ClinicId.HasValue || x.ClinicId == request.ClinicId.Value));

            if (schedule == null)
            {
                return (false, "Jadwal dokter tidak valid, tidak aktif, tidak berstatus active, atau tidak sesuai dokter/service unit/clinic.");
            }

            if (request.IsFromKiosk && !schedule.IsAllowKioskRegistration)
            {
                return (false, "Jadwal dokter tidak tersedia untuk registrasi kiosk.");
            }

            if (request.IsWalkIn && !schedule.IsAllowWalkIn)
            {
                return (false, "Jadwal dokter tidak menerima pasien walk-in.");
            }

            if (request.IsAppointment && !schedule.IsAllowAppointment)
            {
                return (false, "Jadwal dokter tidak menerima appointment.");
            }

            var visitDate = ToUtcDate(targetEncounterDate);

            if (!IsDoctorScheduleValidForVisitDate(schedule, visitDate))
            {
                return (false, "Jadwal dokter tidak sesuai dengan tanggal kunjungan.");
            }

            var quotaValidation = await ValidateDoctorScheduleQuotaAsync(
                schedule,
                request,
                visitDate);

            if (!quotaValidation.IsValid)
            {
                return quotaValidation;
            }

            return (true, null);
        }

        // BE-KSK-PO-004: aturan dipindah ke DoctorScheduleQuotaService agar opsi jadwal halaman publik
        // memakai aturan yang sama persis dengan jalur kunjungan.
        private static bool IsDoctorScheduleValidForVisitDate(
            MstDoctorSchedule schedule,
            DateTime visitDate) =>
            DoctorScheduleQuotaService.IsScheduleValidForVisitDate(schedule, visitDate);

        private async Task<(bool IsValid, string? ErrorMessage)> ValidateDoctorScheduleQuotaAsync(
            MstDoctorSchedule schedule,
            PatientEncounterCreateRequest request,
            DateTime visitDate)
        {
            // RJ-REG-REV-BE-006: hitungan dipusatkan di DoctorScheduleQuotaService supaya sama
            // dengan endpoint kuota layar pendaftaran. Urutan dan kalimat penolakan tidak berubah.
            var usage = await _doctorScheduleQuotaService.GetUsageAsync(schedule.Id, visitDate);

            // kiosk Amendment PO (BE-KSK-PO-008, KSK-DEC-045): pendaftaran online pasien ini pada jadwal
            // dan tanggal yang sama akan ditutup Jalur Lain oleh kunjungan ini, jadi kuotanya tidak
            // dihitung dua kali. Aturan pencocokannya sama dengan penutupan.
            if (request.EncounterType == EncounterType.Outpatient &&
                request.ClinicId.HasValue &&
                request.ClinicId.Value != Guid.Empty)
            {
                var ownOnline = await OnlineRegistrationService.CountClosableOnScheduleAsync(
                    request.PatientId,
                    schedule.Id,
                    visitDate);

                if (ownOnline > 0)
                {
                    usage = usage with
                    {
                        Total = Math.Max(0, usage.Total - ownOnline),
                        Appointment = Math.Max(0, usage.Appointment - ownOnline)
                    };
                }
            }

            if (DoctorScheduleQuotaService.IsFull(schedule.MaxPatientQuota, usage.Total))
            {
                return (false, DoctorScheduleTotalQuotaFullMessage);
            }

            if (request.IsAppointment &&
                DoctorScheduleQuotaService.IsFull(schedule.MaxAppointmentQuota, usage.Appointment))
            {
                return (false, DoctorScheduleAppointmentQuotaFullMessage);
            }

            if (request.IsWalkIn &&
                DoctorScheduleQuotaService.IsFull(schedule.MaxWalkInQuota, usage.WalkIn))
            {
                return (false, DoctorScheduleWalkInQuotaFullMessage);
            }

            return (true, null);
        }

        private async Task<RegPatientEncounterGuarantor> BuildPaymentSourceAsync(
            Guid encounterId,
            PatientEncounterCreateRequest request,
            MstPatientInsurance? patientInsurance,
            MstPatientCompanyGuarantor? patientCompanyGuarantor,
            DateTime now,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var entity = new RegPatientEncounterGuarantor
            {
                Id = Guid.NewGuid(),
                PaymentSourceNumber = await _patientEncounterNumberService.AllocatePaymentSourceNumberAsync(cancellationToken),
                EncounterId = encounterId,
                PatientId = request.PatientId,
                PaymentType = request.PaymentType,
                Priority = request.Priority > 0 ? request.Priority : 1,
                IsPrimary = request.IsPrimary,
                IsActive = true,
                CreateDateTime = now,
                CreateBy = actorUserId,
                IsDelete = false,
                IsCancel = false
            };

            if (request.PaymentType == EncounterPaymentType.Cash)
            {
                entity.PaymentMethodId = NormalizeNullableGuid(request.PaymentMethodId);
                entity.PaymentSourceNameSnapshot = "Tunai";
                entity.IsEligible = true;
                entity.IsPolicyActive = false;
                return entity;
            }

            if (request.PaymentType == EncounterPaymentType.CompanyGuarantor)
            {
                if (patientCompanyGuarantor == null)
                {
                    throw new InvalidOperationException(
                        "Penjamin perusahaan pasien wajib tersedia untuk membentuk sumber pembayaran Penjamin Perusahaan.");
                }

                // Seluruh nilai di bawah adalah snapshot pada waktu registrasi, sehingga
                // audit encounter tidak ikut berubah ketika master perusahaan disunting.
                entity.PatientCompanyGuarantorId = patientCompanyGuarantor.Id;
                entity.CompanyGuarantorId = patientCompanyGuarantor.CompanyGuarantorId;
                entity.PaymentSourceNameSnapshot =
                    patientCompanyGuarantor.CompanyGuarantor?.CompanyGuarantorName;
                entity.CompanyGuarantorCodeSnapshot =
                    NormalizeNullableText(patientCompanyGuarantor.CompanyGuarantor?.CompanyGuarantorCode);
                entity.EmployeeNumberSnapshot =
                    NormalizeNullableText(patientCompanyGuarantor.EmployeeNumber);
                entity.EmployeeNameSnapshot =
                    NormalizeNullableText(patientCompanyGuarantor.EmployeeName);
                // BE-FIN-105, FIN-DEC-198: tautan HR disalin persis dari kartu; kartu tanpa
                // tautan menghasilkan snapshot kosong.
                entity.EmployeeIdSnapshot = patientCompanyGuarantor.EmployeeId;
                entity.WorkforceProfileIdSnapshot = patientCompanyGuarantor.BenefitOwnerWorkforceProfileId;
                entity.FamilyMemberIdSnapshot = patientCompanyGuarantor.FamilyMemberId;
                entity.BenefitRelationshipSnapshot = patientCompanyGuarantor.BenefitRelationship;
                entity.BenefitPlanCodeSnapshot =
                    NormalizeNullableText(patientCompanyGuarantor.BenefitPlanCode);
                entity.PlanNameSnapshot =
                    NormalizeNullableText(patientCompanyGuarantor.BenefitPlanName);
                entity.ClassNameSnapshot =
                    NormalizeNullableText(patientCompanyGuarantor.ClassName);
                // Kolom sumber bertipe date (Kind=Unspecified), sedangkan snapshot timestamptz
                // hanya menerima UTC; tanpa konversi ini SaveChanges gagal (500).
                entity.EffectiveStartDateSnapshot = ToUtcDate(patientCompanyGuarantor.EffectiveStartDate);
                entity.EffectiveEndDateSnapshot = ToUtcDate(patientCompanyGuarantor.EffectiveEndDate);
                entity.IsEligible = patientCompanyGuarantor.IsEligible;
                entity.IsPolicyActive = true;

                return entity;
            }

            if (patientInsurance == null)
            {
                throw new InvalidOperationException(
                    "Asuransi pasien wajib tersedia untuk membentuk sumber pembayaran Asuransi.");
            }

            entity.PatientInsuranceId = patientInsurance.Id;
            entity.InsuranceProviderId = patientInsurance.InsuranceProviderId;
            entity.PaymentSourceNameSnapshot =
                patientInsurance.InsuranceProvider?.InsuranceProviderName;
            entity.PolicyNumberSnapshot = NormalizeNullableText(patientInsurance.PolicyNumber);
            entity.CardNumberSnapshot = NormalizeNullableText(patientInsurance.CardNumber);
            entity.MemberNumberSnapshot = NormalizeNullableText(patientInsurance.MemberNumber);
            entity.PlanNameSnapshot = NormalizeNullableText(patientInsurance.PlanName);
            entity.ClassNameSnapshot = NormalizeNullableText(patientInsurance.ClassName);
            entity.BenefitPlanCodeSnapshot = NormalizeNullableText(patientInsurance.BenefitPlanCode);
            entity.EffectiveStartDateSnapshot = ToUtcDate(patientInsurance.EffectiveStartDate);
            entity.EffectiveEndDateSnapshot = ToUtcDate(patientInsurance.EffectiveEndDate);
            entity.IsEligible = patientInsurance.IsEligible;
            entity.IsPolicyActive = true;

            return entity;
        }





        private static void ApplyEncounterPaymentSummary(
            RegPatientEncounter encounter,
            RegPatientEncounterGuarantor paymentSource)
        {
            encounter.PaymentType = paymentSource.PaymentType;
            encounter.PaymentMethodId = paymentSource.PaymentType == EncounterPaymentType.Cash
                ? paymentSource.PaymentMethodId
                : null;
            encounter.PaymentSource = paymentSource;
        }

        private async Task<List<RegQueue>> CancelQueuesByEncounterAsync(Guid encounterId, DateTime now, Guid actorUserId, string reason)
        {
            var queues = await _dbContext.Set<RegQueue>().Where(x => x.EncounterId == encounterId && !x.IsDelete && !x.CompletedAt.HasValue && !x.CancelledAt.HasValue).ToListAsync();

            foreach (var queue in queues)
            {
                queue.CancelledAt = now;
                queue.CancelledByUserId = actorUserId;
                queue.CancelReason = reason;
                queue.IsCancel = true;
                queue.CancelDateTime = now;
                queue.CancelBy = actorUserId;
                queue.IsActive = false;
                queue.UpdateDateTime = now;
                queue.UpdateBy = actorUserId;
            }

            return queues;
        }


        private static string GenerateQueueCode(MstClinic? clinic, int queueNumber)
        {
            var prefix = BuildQueueCodePrefix(clinic);
            return $"{prefix}{queueNumber:D3}";
        }

        private static string BuildQueueCodePrefix(MstClinic? clinic)
        {
            var source = !string.IsNullOrWhiteSpace(clinic?.ShortName)
                ? clinic.ShortName.Trim()
                : BuildClinicNamePrefixSource(clinic?.ClinicName);

            if (string.IsNullOrWhiteSpace(source))
            {
                return "Q";
            }

            foreach (var character in source.Trim().ToUpperInvariant())
            {
                if (character >= 'A' && character <= 'Z')
                {
                    return character.ToString();
                }
            }

            return "Q";
        }

        private static string BuildClinicNamePrefixSource(string? clinicName)
        {
            if (string.IsNullOrWhiteSpace(clinicName))
            {
                return string.Empty;
            }

            var ignoredWords = new[] { "POLI", "POLIKLINIK", "KLINIK", "CLINIC" };

            var tokens = clinicName
                .Trim()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var token in tokens)
            {
                if (!ignoredWords.Contains(token.ToUpperInvariant()))
                {
                    return token;
                }
            }

            return clinicName.Trim();
        }

        private async Task<PatientEncounterAgeSnapshot> BuildAgeSnapshotAsync(
            DateTime? birthDate,
            DateTime encounterDate,
            DateTime calculatedAt)
        {
            if (!birthDate.HasValue)
            {
                return PatientEncounterAgeSnapshot.Empty;
            }

            var birth = birthDate.Value.Date;
            var referenceDate = encounterDate.Date;

            if (referenceDate < birth)
            {
                return PatientEncounterAgeSnapshot.Empty;
            }

            var ageParts = CalculateAgeParts(birth, referenceDate);
            var ageReferenceDate = DateTime.SpecifyKind(referenceDate, DateTimeKind.Utc);
            var ageCalculatedAt = DateTime.SpecifyKind(calculatedAt, DateTimeKind.Utc);

            var category = await _dbContext.Set<MstAgeCategory>()
                .AsNoTracking()
                .Where(x =>
                    !x.IsDelete &&
                    x.IsActive &&
                    x.MinAgeDays <= ageParts.TotalDays &&
                    (x.MaxAgeDays == null || x.MaxAgeDays >= ageParts.TotalDays) &&
                    (x.EffectiveStartDate == null || x.EffectiveStartDate <= ageReferenceDate) &&
                    (x.EffectiveEndDate == null || x.EffectiveEndDate >= ageReferenceDate))
                .OrderByDescending(x => x.IsDefault)
                .ThenBy(x => x.SortOrder)
                .ThenBy(x => x.MinAgeDays)
                .FirstOrDefaultAsync();

            return new PatientEncounterAgeSnapshot
            {
                AgeCategoryId = category?.Id,
                AgeCategoryCode = category?.AgeCategoryCode,
                AgeCategoryName = category?.AgeCategoryName,
                AgeYear = ageParts.Years,
                AgeMonth = ageParts.Months,
                AgeDay = ageParts.Days,
                TotalAgeDays = ageParts.TotalDays,
                AgeText = BuildAgeText(ageParts.Years, ageParts.Months, ageParts.Days),
                AgeReferenceDate = ageReferenceDate,
                AgeCalculatedAt = ageCalculatedAt
            };
        }

        private static PatientEncounterAgeParts CalculateAgeParts(DateTime birthDate, DateTime referenceDate)
        {
            var years = referenceDate.Year - birthDate.Year;
            var months = referenceDate.Month - birthDate.Month;
            var days = referenceDate.Day - birthDate.Day;

            if (days < 0)
            {
                var previousMonth = referenceDate.AddMonths(-1);
                days += DateTime.DaysInMonth(previousMonth.Year, previousMonth.Month);
                months--;
            }

            if (months < 0)
            {
                months += 12;
                years--;
            }

            var totalDays = (referenceDate - birthDate).Days;

            return new PatientEncounterAgeParts
            {
                Years = years,
                Months = months,
                Days = days,
                TotalDays = totalDays
            };
        }

        private static string BuildAgeText(int years, int months, int days)
        {
            var parts = new List<string>();

            if (years > 0)
            {
                parts.Add($"{years} tahun");
            }

            if (months > 0)
            {
                parts.Add($"{months} bulan");
            }

            if (days > 0 || parts.Count == 0)
            {
                parts.Add($"{days} hari");
            }

            return string.Join(" ", parts);
        }

        private async Task<Dictionary<Guid, string?>> GetActorNameMapAsync(IEnumerable<Guid> actorIds)
        {
            var ids = actorIds.Where(x => x != Guid.Empty).Distinct().ToList();
            if (!ids.Any()) return new Dictionary<Guid, string?>();

            return await _dbContext.Users.AsNoTracking().Where(x => ids.Contains(x.Id)).Select(x => new { x.Id, Name = (string?)(x.DisplayName ?? x.UserName ?? x.Email ?? x.UserCode) }).ToDictionaryAsync(x => x.Id, x => x.Name);
        }

        private static PatientEncounterResponse MapResponse(
            RegPatientEncounter entity,
            IReadOnlyDictionary<Guid, string?> actorNames)
        {
            return new PatientEncounterResponse
            {
                Id = entity.Id,
                EncounterNumber = entity.EncounterNumber,
                PatientId = entity.PatientId,
                PatientCode = entity.Patient?.PatientCode ?? string.Empty,
                PatientName = entity.Patient?.FullName ?? string.Empty,
                MedicalRecordNumber = entity.Patient?.MedicalRecordNumber ?? string.Empty,
                ServiceUnitId = entity.ServiceUnitId,
                ServiceUnitName = entity.ServiceUnit?.ServiceUnitName ?? string.Empty,
                ClinicId = entity.ClinicId,
                ClinicName = entity.Clinic?.ClinicName,
                RoomId = entity.RoomId,
                RoomCode = entity.Room?.RoomCode,
                RoomName = entity.Room?.RoomName,
                RoomNumber = entity.Room?.RoomNumber,
                RoomLocationName = entity.Room?.LocationName,
                RoomFloorName = entity.Room?.FloorName,
                DoctorId = entity.DoctorId,
                DoctorName = entity.Doctor?.FullName,
                DoctorScheduleId = entity.DoctorScheduleId,
                DoctorServiceRuleId = entity.DoctorServiceRuleId,
                PatientClassId = entity.PatientClassId,
                PatientClassName = entity.PatientClass?.PatientClassName,
                AgeCategoryId = entity.AgeCategoryId,
                AgeCategoryCode = entity.AgeCategoryCodeSnapshot
                    ?? entity.AgeCategory?.AgeCategoryCode,
                AgeCategoryName = entity.AgeCategoryNameSnapshot
                    ?? entity.AgeCategory?.AgeCategoryName,
                AgeYearAtEncounter = entity.AgeYearAtEncounter,
                AgeMonthAtEncounter = entity.AgeMonthAtEncounter,
                AgeDayAtEncounter = entity.AgeDayAtEncounter,
                TotalAgeDaysAtEncounter = entity.TotalAgeDaysAtEncounter,
                AgeTextAtEncounter = entity.AgeTextAtEncounter,
                AgeReferenceDate = entity.AgeReferenceDate,
                AgeCalculatedAt = entity.AgeCalculatedAt,
                PaymentMethodId = entity.PaymentMethodId,
                PaymentMethodName = entity.PaymentMethod?.PaymentMethodName,
                EncounterDate = entity.EncounterDate,
                EncounterType = entity.EncounterType,
                EncounterTypeName = BuildEnumLabel(entity.EncounterType),
                VisitType = entity.VisitType,
                VisitTypeName = BuildEnumLabel(entity.VisitType),
                RegistrationSource = entity.RegistrationSource,
                RegistrationSourceName = BuildEnumLabel(entity.RegistrationSource),
                EncounterStatus = entity.EncounterStatus,
                EncounterStatusName = BuildEnumLabel(entity.EncounterStatus),
                PaymentType = entity.PaymentType,
                PaymentTypeName = BuildEnumLabel(entity.PaymentType),
                PaymentSourceNameSnapshot =
                    entity.PaymentSource?.PaymentSourceNameSnapshot,
                IsReferral = entity.IsReferral,
                IsReferralRequired = entity.IsReferralRequired,
                IsReferralVerified = entity.IsReferralVerified,
                IsNewPatient = entity.IsNewPatient,
                IsFromKiosk = entity.IsFromKiosk,
                IsWalkIn = entity.IsWalkIn,
                IsAppointment = entity.IsAppointment,
                IsScreeningRequired = entity.IsScreeningRequired,
                IsQueueRequired = entity.IsQueueRequired,
                IsDoctorRequired = entity.IsDoctorRequired,
                RegisteredAt = entity.RegisteredAt,
                RegisteredByUserId = entity.RegisteredByUserId,
                RegisteredByUserName = GetActorName(actorNames, entity.RegisteredByUserId),
                CheckedInAt = entity.CheckedInAt,
                CompletedAt = entity.CompletedAt,
                CancelledAt = entity.CancelledAt,
                NoShowAt = entity.NoShowAt,
                IsActive = entity.IsActive,
                CreateDateTime = entity.CreateDateTime,
                CreateBy = entity.CreateBy == Guid.Empty ? null : (Guid?)entity.CreateBy,
                CreateByName = GetActorName(actorNames, entity.CreateBy),
                UpdateDateTime = entity.UpdateDateTime,
                UpdateBy = entity.UpdateBy == Guid.Empty ? null : (Guid?)entity.UpdateBy,
                UpdateByName = GetActorName(actorNames, entity.UpdateBy)
            };
        }

        private static PatientEncounterDetailResponse MapDetailResponse(
            RegPatientEncounter entity,
            IReadOnlyDictionary<Guid, string?> actorNames)
        {
            var response = new PatientEncounterDetailResponse
            {
                Id = entity.Id,
                EncounterNumber = entity.EncounterNumber,
                PatientId = entity.PatientId,
                PatientCode = entity.Patient?.PatientCode ?? string.Empty,
                PatientName = entity.Patient?.FullName ?? string.Empty,
                MedicalRecordNumber = entity.Patient?.MedicalRecordNumber ?? string.Empty,
                ServiceUnitId = entity.ServiceUnitId,
                ServiceUnitName = entity.ServiceUnit?.ServiceUnitName ?? string.Empty,
                ClinicId = entity.ClinicId,
                ClinicName = entity.Clinic?.ClinicName,
                RoomId = entity.RoomId,
                RoomCode = entity.Room?.RoomCode,
                RoomName = entity.Room?.RoomName,
                RoomNumber = entity.Room?.RoomNumber,
                RoomLocationName = entity.Room?.LocationName,
                RoomFloorName = entity.Room?.FloorName,
                DoctorId = entity.DoctorId,
                DoctorName = entity.Doctor?.FullName,
                DoctorScheduleId = entity.DoctorScheduleId,
                DoctorServiceRuleId = entity.DoctorServiceRuleId,
                PatientClassId = entity.PatientClassId,
                PatientClassName = entity.PatientClass?.PatientClassName,
                AgeCategoryId = entity.AgeCategoryId,
                AgeCategoryCode = entity.AgeCategoryCodeSnapshot
                    ?? entity.AgeCategory?.AgeCategoryCode,
                AgeCategoryName = entity.AgeCategoryNameSnapshot
                    ?? entity.AgeCategory?.AgeCategoryName,
                AgeYearAtEncounter = entity.AgeYearAtEncounter,
                AgeMonthAtEncounter = entity.AgeMonthAtEncounter,
                AgeDayAtEncounter = entity.AgeDayAtEncounter,
                TotalAgeDaysAtEncounter = entity.TotalAgeDaysAtEncounter,
                AgeTextAtEncounter = entity.AgeTextAtEncounter,
                AgeReferenceDate = entity.AgeReferenceDate,
                AgeCalculatedAt = entity.AgeCalculatedAt,
                PaymentMethodId = entity.PaymentMethodId,
                PaymentMethodName = entity.PaymentMethod?.PaymentMethodName,
                KioskScanSessionId = entity.KioskScanSessionId,
                EncounterDate = entity.EncounterDate,
                EncounterType = entity.EncounterType,
                EncounterTypeName = BuildEnumLabel(entity.EncounterType),
                VisitType = entity.VisitType,
                VisitTypeName = BuildEnumLabel(entity.VisitType),
                RegistrationSource = entity.RegistrationSource,
                RegistrationSourceName = BuildEnumLabel(entity.RegistrationSource),
                EncounterStatus = entity.EncounterStatus,
                EncounterStatusName = BuildEnumLabel(entity.EncounterStatus),
                PaymentType = entity.PaymentType,
                PaymentTypeName = BuildEnumLabel(entity.PaymentType),
                ChiefComplaint = entity.ChiefComplaint,
                PaymentSourceNameSnapshot =
                    entity.PaymentSource?.PaymentSourceNameSnapshot,
                IsReferral = entity.IsReferral,
                ReferralNumber = entity.ReferralNumber,
                IsReferralRequired = entity.IsReferralRequired,
                IsReferralVerified = entity.IsReferralVerified,
                IsNewPatient = entity.IsNewPatient,
                IsFromKiosk = entity.IsFromKiosk,
                IsWalkIn = entity.IsWalkIn,
                IsAppointment = entity.IsAppointment,
                IsScreeningRequired = entity.IsScreeningRequired,
                IsQueueRequired = entity.IsQueueRequired,
                IsDoctorRequired = entity.IsDoctorRequired,
                RegisteredAt = entity.RegisteredAt,
                RegisteredByUserId = entity.RegisteredByUserId,
                RegisteredByUserName = GetActorName(actorNames, entity.RegisteredByUserId),
                CheckedInAt = entity.CheckedInAt,
                CompletedAt = entity.CompletedAt,
                CancelledAt = entity.CancelledAt,
                CancelledByUserId = entity.CancelledByUserId,
                CancelledByUserName = entity.CancelledByUserId.HasValue
                    ? GetActorName(actorNames, entity.CancelledByUserId.Value)
                    : null,
                CancelReason = entity.CancelReason,
                NoShowAt = entity.NoShowAt,
                NoShowByUserId = entity.NoShowByUserId,
                NoShowByUserName = entity.NoShowByUserId.HasValue
                    ? GetActorName(actorNames, entity.NoShowByUserId.Value)
                    : null,
                NoShowReason = entity.NoShowReason,
                Notes = entity.Notes,
                IsActive = entity.IsActive,
                CreateDateTime = entity.CreateDateTime,
                CreateBy = entity.CreateBy == Guid.Empty ? null : (Guid?)entity.CreateBy,
                CreateByName = GetActorName(actorNames, entity.CreateBy),
                UpdateDateTime = entity.UpdateDateTime,
                UpdateBy = entity.UpdateBy == Guid.Empty ? null : (Guid?)entity.UpdateBy,
                UpdateByName = GetActorName(actorNames, entity.UpdateBy),
                Payment = entity.PaymentSource == null || entity.PaymentSource.IsDelete
                    ? null
                    : MapPaymentSourceResponse(entity.PaymentSource)
            };

            return response;
        }

        private static PatientEncounterOptionResponse MapOptionResponse(
            RegPatientEncounter entity)
        {
            return new PatientEncounterOptionResponse
            {
                Id = entity.Id,
                EncounterNumber = entity.EncounterNumber,
                PatientId = entity.PatientId,
                PatientName = entity.Patient?.FullName ?? string.Empty,
                MedicalRecordNumber = entity.Patient?.MedicalRecordNumber ?? string.Empty,
                EncounterType = entity.EncounterType,
                EncounterTypeName = BuildEnumLabel(entity.EncounterType),
                ServiceUnitId = entity.ServiceUnitId,
                ServiceUnitName = entity.ServiceUnit?.ServiceUnitName ?? string.Empty,
                ClinicId = entity.ClinicId,
                ClinicName = entity.Clinic?.ClinicName,
                RoomId = entity.RoomId,
                RoomName = entity.Room?.RoomName,
                RoomNumber = entity.Room?.RoomNumber,
                DoctorId = entity.DoctorId,
                DoctorName = entity.Doctor?.FullName,
                AgeCategoryId = entity.AgeCategoryId,
                AgeCategoryName = entity.AgeCategoryNameSnapshot
                    ?? entity.AgeCategory?.AgeCategoryName,
                AgeTextAtEncounter = entity.AgeTextAtEncounter,
                EncounterStatus = entity.EncounterStatus,
                EncounterStatusName = BuildEnumLabel(entity.EncounterStatus),
                PaymentType = entity.PaymentType,
                EncounterDate = entity.EncounterDate,
                RegisteredAt = entity.RegisteredAt
            };
        }

        private static PatientEncounterPaymentResponse MapPaymentSourceResponse(
            RegPatientEncounterGuarantor entity)
        {
            return new PatientEncounterPaymentResponse
            {
                Id = entity.Id,
                PaymentSourceNumber = entity.PaymentSourceNumber,
                EncounterId = entity.EncounterId,
                PatientId = entity.PatientId,
                PaymentType = entity.PaymentType,
                PaymentTypeName = BuildEnumLabel(entity.PaymentType),
                PaymentMethodId = entity.PaymentMethodId,
                PaymentMethodName = entity.PaymentMethod?.PaymentMethodName,
                PatientInsuranceId = entity.PatientInsuranceId,
                InsuranceProviderId = entity.InsuranceProviderId,
                InsuranceProviderName = entity.PaymentSourceNameSnapshot
                    ?? entity.InsuranceProvider?.InsuranceProviderName,
                PolicyNumberSnapshot = entity.PolicyNumberSnapshot,
                CardNumberSnapshot = entity.CardNumberSnapshot,
                MemberNumberSnapshot = entity.MemberNumberSnapshot,
                PlanNameSnapshot = entity.PlanNameSnapshot,
                ClassNameSnapshot = entity.ClassNameSnapshot,
                BenefitPlanCodeSnapshot = entity.BenefitPlanCodeSnapshot,
                EffectiveStartDateSnapshot = entity.EffectiveStartDateSnapshot,
                EffectiveEndDateSnapshot = entity.EffectiveEndDateSnapshot,
                PatientCompanyGuarantorId = entity.PatientCompanyGuarantorId,
                CompanyGuarantorId = entity.CompanyGuarantorId,
                InheritedFromPaymentSourceId = entity.InheritedFromPaymentSourceId,
                InheritedFromPaymentSourceAt = entity.InheritedFromPaymentSourceAt,
                CompanyGuarantorCodeSnapshot = entity.CompanyGuarantorCodeSnapshot,
                EmployeeNumberSnapshot = entity.EmployeeNumberSnapshot,
                EmployeeNameSnapshot = entity.EmployeeNameSnapshot,
                IsEligible = entity.IsEligible,
                IsPolicyActive = entity.IsPolicyActive,
                IsActive = entity.IsActive,
                Priority = entity.Priority,
                IsPrimary = entity.IsPrimary,
                CreateDateTime = entity.CreateDateTime
            };
        }



        private static IQueryable<RegPatientEncounter> ApplySorting(IQueryable<RegPatientEncounter> query, string? sortBy, string? sortDirection)
        {
            var isDescending = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);

            return (sortBy ?? "registeredAt").Trim().ToLowerInvariant() switch
            {
                "encounternumber" => isDescending ? query.OrderByDescending(x => x.EncounterNumber) : query.OrderBy(x => x.EncounterNumber),
                "encounterdate" => isDescending ? query.OrderByDescending(x => x.EncounterDate) : query.OrderBy(x => x.EncounterDate),
                "patientname" => isDescending ? query.OrderByDescending(x => x.Patient != null ? x.Patient.FullName : string.Empty) : query.OrderBy(x => x.Patient != null ? x.Patient.FullName : string.Empty),
                "medicalrecordnumber" => isDescending ? query.OrderByDescending(x => x.Patient != null ? x.Patient.MedicalRecordNumber : string.Empty) : query.OrderBy(x => x.Patient != null ? x.Patient.MedicalRecordNumber : string.Empty),
                "serviceunitname" => isDescending ? query.OrderByDescending(x => x.ServiceUnit != null ? x.ServiceUnit.ServiceUnitName : string.Empty) : query.OrderBy(x => x.ServiceUnit != null ? x.ServiceUnit.ServiceUnitName : string.Empty),
                "clinicname" => isDescending ? query.OrderByDescending(x => x.Clinic != null ? x.Clinic.ClinicName : string.Empty) : query.OrderBy(x => x.Clinic != null ? x.Clinic.ClinicName : string.Empty),
                "roomname" => isDescending ? query.OrderByDescending(x => x.Room != null ? x.Room.RoomName : string.Empty) : query.OrderBy(x => x.Room != null ? x.Room.RoomName : string.Empty),
                "doctorname" => isDescending ? query.OrderByDescending(x => x.Doctor != null ? x.Doctor.FullName : string.Empty) : query.OrderBy(x => x.Doctor != null ? x.Doctor.FullName : string.Empty),
                "encounterstatus" => isDescending ? query.OrderByDescending(x => x.EncounterStatus).ThenByDescending(x => x.RegisteredAt) : query.OrderBy(x => x.EncounterStatus).ThenBy(x => x.RegisteredAt),
                "paymenttype" => isDescending ? query.OrderByDescending(x => x.PaymentType).ThenByDescending(x => x.RegisteredAt) : query.OrderBy(x => x.PaymentType).ThenBy(x => x.RegisteredAt),
                "createdatetime" => isDescending ? query.OrderByDescending(x => x.CreateDateTime) : query.OrderBy(x => x.CreateDateTime),
                "updatedatetime" => isDescending ? query.OrderByDescending(x => x.UpdateDateTime).ThenByDescending(x => x.RegisteredAt) : query.OrderBy(x => x.UpdateDateTime).ThenBy(x => x.RegisteredAt),
                _ => isDescending ? query.OrderByDescending(x => x.RegisteredAt).ThenByDescending(x => x.EncounterNumber) : query.OrderBy(x => x.RegisteredAt).ThenBy(x => x.EncounterNumber)
            };
        }

        private static List<PatientEncounterEnumOptionResponse> BuildEnumOptions<TEnum>() where TEnum : Enum
        {
            return Enum.GetValues(typeof(TEnum)).Cast<TEnum>().Select(x => new PatientEncounterEnumOptionResponse { Value = Convert.ToInt32(x), Name = x.ToString(), Label = BuildEnumLabel(x) }).ToList();
        }

        private static string BuildEnumLabel<TEnum>(TEnum value) where TEnum : Enum
        {
            var memberInfo = typeof(TEnum).GetMember(value.ToString()).FirstOrDefault();
            var displayAttribute = memberInfo?
                .GetCustomAttributes(typeof(DisplayAttribute), false)
                .OfType<DisplayAttribute>()
                .FirstOrDefault();

            var displayName = displayAttribute?.GetName();

            if (!string.IsNullOrWhiteSpace(displayName))
            {
                return displayName;
            }

            return SplitPascalCase(value.ToString());
        }

        private static string SplitPascalCase(string value)
        {
            return string.Concat(value.Select((x, i) => i > 0 && char.IsUpper(x) ? " " + x : x.ToString()));
        }

        private static string? GetActorName(IReadOnlyDictionary<Guid, string?> actorNames, Guid actorId)
        {
            if (actorId == Guid.Empty) return null;
            return actorNames.TryGetValue(actorId, out var actorName) ? actorName : null;
        }

        private static DateTime ToUtcDate(DateTime value)
        {
            return DateTime.SpecifyKind(value.Date, DateTimeKind.Utc);
        }

        private static DateTime? ToUtcDate(DateTime? value)
        {
            return value.HasValue ? ToUtcDate(value.Value) : null;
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
            if (!value.HasValue || value.Value == Guid.Empty) return null;
            return value.Value;
        }

        private static string? NormalizeNullableText(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private static string NormalizeLookupText(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            return string.Join(
                    " ",
                    value.Split(
                        ' ',
                        StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries))
                .ToUpperInvariant();
        }

        private Guid GetCurrentUserId()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("user_id");
            return Guid.TryParse(userIdValue, out var userId) ? userId : Guid.Empty;
        }

        private sealed class PatientClassResolution
        {
            private PatientClassResolution()
            {
            }

            public bool IsValid { get; private init; }
            public string? ErrorMessage { get; private init; }
            public MstPatientClass? PatientClass { get; private init; }
            public bool IsAssignedAutomatically { get; private init; }

            public static PatientClassResolution Success(
                MstPatientClass? patientClass,
                bool isAssignedAutomatically)
            {
                return new PatientClassResolution
                {
                    IsValid = true,
                    PatientClass = patientClass,
                    IsAssignedAutomatically = isAssignedAutomatically
                };
            }

            public static PatientClassResolution Fail(string errorMessage)
            {
                return new PatientClassResolution
                {
                    IsValid = false,
                    ErrorMessage = errorMessage,
                    PatientClass = null,
                    IsAssignedAutomatically = false
                };
            }
        }

        private class PatientEncounterAgeSnapshot
        {
            public static PatientEncounterAgeSnapshot Empty => new();
            public Guid? AgeCategoryId { get; set; }
            public string? AgeCategoryCode { get; set; }
            public string? AgeCategoryName { get; set; }
            public int? AgeYear { get; set; }
            public int? AgeMonth { get; set; }
            public int? AgeDay { get; set; }
            public int? TotalAgeDays { get; set; }
            public string? AgeText { get; set; }
            public DateTime? AgeReferenceDate { get; set; }
            public DateTime? AgeCalculatedAt { get; set; }
        }

        private class PatientEncounterAgeParts
        {
            public int Years { get; set; }
            public int Months { get; set; }
            public int Days { get; set; }
            public int TotalDays { get; set; }
        }

    }
}

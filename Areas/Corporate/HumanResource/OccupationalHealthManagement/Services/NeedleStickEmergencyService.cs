using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Models;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services
{
    /// <summary>
    /// Implementasi Layanan Tanggap Darurat Tertusuk Jarum Cito & Tombol Panik ESS (BE-HRD-294, VR-OHS-08, INT-HR-91)
    /// </summary>
    public class NeedleStickEmergencyService : INeedleStickEmergencyService
    {
        public const string ConsoleRoute = "/hrd/occupational-health/needlestick";

        private readonly IOccupationalHealthUnitOfWork _uow;
        private readonly ISensitiveTextProtector _protector;
        private readonly IHrdNotificationService _notificationService;
        private readonly ILogger<NeedleStickEmergencyService> _logger;

        public NeedleStickEmergencyService(
            IOccupationalHealthUnitOfWork uow,
            ISensitiveTextProtector protector,
            IHrdNotificationService notificationService,
            ILogger<NeedleStickEmergencyService> logger)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _protector = protector ?? throw new ArgumentNullException(nameof(protector));
            _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<NeedleStickReceiptDto> ReportCitoAsync(Guid employeeId, ReportNeedleStickCitoRequestDto request, CancellationToken cancellationToken = default)
        {
            var employee = await _uow.Employees
                .FirstOrDefaultAsync(x => x.Id == employeeId, cancellationToken);
            if (employee == null)
                throw new KeyNotFoundException($"Pegawai dengan ID {employeeId} tidak ditemukan.");

            if (request.IncidentTimestamp > DateTime.UtcNow.AddMinutes(5))
                throw new InvalidOperationException("Waktu kejadian tidak boleh di masa depan.");

            var incidentNumber = $"NS-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";

            // Buat parent TrxOccupationalExposure terlebih dahulu
            var exposure = new TrxOccupationalExposure
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = employee.WorkforceProfileId,
                EmployeeId = employee.Id,
                ExposureNumber = $"EXP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}",
                ExposureDateTime = request.IncidentTimestamp,
                ExposureType = "NeedleStickSharpInjury",
                ExposureLocation = request.Location,
                SourceCategory = request.IsSourceKnown ? $"Pasien MRN: {request.SourcePatientMrn ?? "Teridentifikasi"}" : "Sumber Tidak Diketahui",
                ExposureRoute = "Percutaneous",
                BodySite = request.InjuryBodySite ?? "Jari Tangan",
                RiskLevel = "HighRisk",
                ExposureStatus = "PendingPEP",
                ClinicalNotesRestricted = _protector.ProtectClinical($"Tindakan: {request.ProcedurePerformed}. Device: {request.DeviceType}. Pertolongan Pertama: {request.ImmediateFirstAid}"),
                FollowUpRequired = true,
                FollowUpDate = DateTime.UtcNow.AddMonths(1),
                IsReportableIncident = true,
                IsActive = true,
                CreateBy = employee.Id,
                CreateDateTime = DateTime.UtcNow,
                UpdateBy = employee.Id,
                UpdateDateTime = DateTime.UtcNow
            };

            await _uow.AddAsync(exposure, cancellationToken);

            var incident = new TrxNeedleStickIncident
            {
                Id = Guid.NewGuid(),
                OccupationalExposureId = exposure.Id,
                WorkforceProfileId = employee.WorkforceProfileId,
                EmployeeId = employee.Id,
                IncidentNumber = incidentNumber,
                IncidentDateTime = request.IncidentTimestamp,
                DeviceType = request.DeviceType,
                ProcedurePerformed = request.ProcedurePerformed,
                IsHollowBoreNeedle = request.IsHollowBoreNeedle,
                WasVisibleBloodPresent = request.WasVisibleBloodPresent,
                IsSourceKnown = request.IsSourceKnown,
                SourceRiskCategory = request.IsSourceKnown ? "KnownSource" : "UnknownSource",
                InjuryBodySite = request.InjuryBodySite,
                ImmediateTreatment = request.ImmediateFirstAid ?? "Cuci luka dengan air mengalir dan sabun antiseptik.",
                PostExposureProphylaxisRecommended = true,
                PostExposureProphylaxisStarted = false,
                FollowUpDate = DateTime.UtcNow.AddMonths(1),
                IncidentStatus = "CitoReported",
                ConfidentialClinicalNotes = _protector.ProtectClinical(new NeedleStickClinicalNote { Report = $"Laporan tertusuk jarum dari Layanan Saya. Lokasi: {request.Location}" }.ToJson()),
                IsActive = true,
                CreateBy = employee.Id,
                CreateDateTime = DateTime.UtcNow,
                UpdateBy = employee.Id,
                UpdateDateTime = DateTime.UtcNow
            };

            await _uow.AddAsync(incident, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            var notifiedCount = await NotifyOccupationalHealthTeamAsync(incident, employee.FullName, request.Location, cancellationToken);

            // Hitung sisa countdown SLA 4 jam (14400 detik)
            var elapsed = DateTime.UtcNow - request.IncidentTimestamp;
            var remainingSeconds = Math.Max(0, (int)(14400 - elapsed.TotalSeconds));

            return new NeedleStickReceiptDto
            {
                IncidentId = incident.Id,
                IncidentNumber = incident.IncidentNumber,
                IncidentTimestamp = incident.IncidentDateTime,
                Status = "CitoReported",
                SlaPepCountdownSeconds = remainingSeconds,
                // PLAN-REPAIR-051 M3: kalimat mengikuti kenyataan. Sebelumnya selalu "telah dikirim" walau tidak ada yang dikirim.
                ActionDirective = notifiedCount > 0
                    ? $"Pemberitahuan darurat sudah dikirim ke {notifiedCount} petugas K3RS. Segera datang ke IGD untuk obat pencegahan sebelum 4 jam."
                    : "Laporan tersimpan, tetapi belum ada petugas K3RS yang bisa diberi tahu lewat aplikasi. Segera datang ke IGD untuk obat pencegahan sebelum 4 jam.",
                EmergencyContactPhone = "IGD rumah sakit",
                NotifiedStaffCount = notifiedCount
            };
        }

        /// <summary>
        /// Beri tahu pemegang hak memberi obat pencegahan. Kegagalan mengirim tidak membatalkan laporan yang sudah tersimpan.
        /// </summary>
        private async Task<int> NotifyOccupationalHealthTeamAsync(TrxNeedleStickIncident incident, string employeeName, string location, CancellationToken cancellationToken)
        {
            try
            {
                return await _notificationService.NotifyPermissionHoldersAsync(
                    "NeedleStickEmergency",
                    "PrescribePep",
                    new HrdNotificationRequest(
                        Title: $"DARURAT: {employeeName} tertusuk jarum",
                        Body: $"Laporan {incident.IncidentNumber}. Lokasi: {location}. Obat pencegahan paling efektif sebelum 4 jam sejak kejadian. Buka Konsol Tertusuk Jarum untuk mencatat tindakannya.",
                        Category: HrdNotificationCategories.OccupationalHealth,
                        Priority: HrdNotificationPriorities.Critical,
                        DeepLinkUrl: ConsoleRoute,
                        SourceModule: "Hrd.OccupationalHealth.NeedleStick",
                        ReferenceType: nameof(TrxNeedleStickIncident),
                        ReferenceId: incident.Id,
                        DedupKey: $"NS-CITO|{incident.Id:N}"),
                    cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Pemberitahuan darurat laporan tertusuk jarum {IncidentNumber} gagal dikirim.", incident.IncidentNumber);
                return 0;
            }
        }

        public async Task<PagedResult<NeedleStickIncidentDto>> GetNeedleStickQueueAsync(string? status, bool? isPepAdministered, int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var query = _uow.NeedleStickIncidents.AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(x => x.IncidentStatus == status);

            if (isPepAdministered.HasValue)
                query = query.Where(x => x.PostExposureProphylaxisStarted == isPepAdministered.Value);

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(x => x.IncidentDateTime)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            var empIds = items.Select(x => x.EmployeeId).Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToList();
            var employees = await _uow.Employees.Where(x => empIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, cancellationToken);

            var dtos = items.Select(x => new NeedleStickIncidentDto
            {
                Id = x.Id,
                EmployeeId = x.EmployeeId ?? Guid.Empty,
                EmployeeName = x.EmployeeId.HasValue && employees.TryGetValue(x.EmployeeId.Value, out var emp)
                    ? emp.FullName
                    : "Pegawai RS",
                IncidentNumber = x.IncidentNumber,
                IncidentDateTime = x.IncidentDateTime,
                DeviceType = x.DeviceType,
                InjuryBodySite = x.InjuryBodySite,
                PostExposureProphylaxisRecommended = x.PostExposureProphylaxisRecommended,
                PostExposureProphylaxisStarted = x.PostExposureProphylaxisStarted,
                PepStartedAt = x.PostExposureProphylaxisStarted ? ReadNote(x).PepStartedAt : null,
                IncidentStatus = x.IncidentStatus,
                FollowUpDate = x.FollowUpDate
            }).ToList();

            var totalPage = (int)Math.Ceiling((double)totalCount / pageSize);

            return new PagedResult<NeedleStickIncidentDto>
            {
                PageNumber = page,
                PageSize = pageSize,
                TotalData = totalCount,
                TotalPage = totalPage,
                Items = dtos
            };
        }

        public async Task<NeedleStickIncidentDto> AdministerPepAsync(Guid incidentId, AdministerPepRequestDto request, Guid doctorUserId, CancellationToken cancellationToken = default)
        {
            var incident = await _uow.NeedleStickIncidents
                .FirstOrDefaultAsync(x => x.Id == incidentId, cancellationToken);
            if (incident == null)
                throw new KeyNotFoundException($"Insiden tertusuk jarum dengan ID {incidentId} tidak ditemukan.");

            if (incident.PostExposureProphylaxisStarted)
                throw new InvalidOperationException($"Obat pencegahan untuk {incident.IncidentNumber} sudah dicatat.");

            // PLAN-REPAIR-051 M3: jam pemberian harus di antara waktu kejadian dan sekarang.
            if (request.PepAdministeredTime < incident.IncidentDateTime)
                throw new InvalidOperationException("Waktu pemberian obat tidak boleh sebelum waktu kejadian.");
            if (request.PepAdministeredTime > DateTime.UtcNow.AddMinutes(5))
                throw new InvalidOperationException("Waktu pemberian obat tidak boleh di masa depan.");

            // Validasi Golden Hour < 4 jam (VR-OHS-09)
            var elapsed = request.PepAdministeredTime - incident.IncidentDateTime;
            if (elapsed.TotalHours > 72)
            {
                throw new InvalidOperationException("Pemberian profilaksis pasca pajanan (PEP) telah melewati batas mutlak efektivitas 72 jam.");
            }

            incident.PostExposureProphylaxisStarted = true;
            incident.IncidentStatus = "PepAdministered";
            incident.UpdateDateTime = DateTime.UtcNow;
            incident.UpdateBy = doctorUserId;
            var note = ReadNote(incident);
            note.PepStartedAt = request.PepAdministeredTime;
            note.PepRegimen = request.PepRegimenDescription.Trim();
            note.DoctorNotes = request.DoctorNotes?.Trim();
            note.DoctorRegistrationNumber = request.DoctorHiperkesRegNumber?.Trim();
            note.BaselineBloodSampleTaken = request.BaselineBloodSampleTaken;
            incident.ConfidentialClinicalNotes = _protector.ProtectClinical(note.ToJson());
            _uow.Update(incident);

            // Update parent exposure juga
            var exposure = await _uow.OccupationalExposures
                .FirstOrDefaultAsync(x => x.Id == incident.OccupationalExposureId, cancellationToken);
            if (exposure != null)
            {
                exposure.ExposureStatus = "UnderSurveillance";
                exposure.UpdateDateTime = DateTime.UtcNow;
                exposure.UpdateBy = doctorUserId;
                _uow.Update(exposure);
            }

            await _uow.SaveChangesAsync(cancellationToken);

            var emp = incident.EmployeeId.HasValue 
                ? await _uow.Employees.FirstOrDefaultAsync(x => x.Id == incident.EmployeeId.Value, cancellationToken)
                : null;

            return new NeedleStickIncidentDto
            {
                Id = incident.Id,
                EmployeeId = incident.EmployeeId ?? Guid.Empty,
                EmployeeName = emp != null ? emp.FullName : "Pegawai RS",
                IncidentNumber = incident.IncidentNumber,
                IncidentDateTime = incident.IncidentDateTime,
                DeviceType = incident.DeviceType,
                InjuryBodySite = incident.InjuryBodySite,
                PostExposureProphylaxisRecommended = incident.PostExposureProphylaxisRecommended,
                PostExposureProphylaxisStarted = incident.PostExposureProphylaxisStarted,
                PepStartedAt = request.PepAdministeredTime,
                IncidentStatus = incident.IncidentStatus,
                FollowUpDate = incident.FollowUpDate
            };
        }

        private NeedleStickClinicalNote ReadNote(TrxNeedleStickIncident incident) =>
            NeedleStickClinicalNote.Parse(_protector.UnprotectClinical(incident.ConfidentialClinicalNotes));
    }
}

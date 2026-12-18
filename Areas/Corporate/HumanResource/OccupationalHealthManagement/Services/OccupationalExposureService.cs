using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Models;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;
using System.Globalization;
using System.Text.RegularExpressions;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services
{
    /// <summary>
    /// Implementasi Layanan Fast-Track Pajanan Okupasional & Surveilans Serologi Serial 1-3-6 Bulan (BE-HRD-295, VR-OHS-09..11, INT-HR-91)
    /// </summary>
    public class OccupationalExposureService : IOccupationalExposureService
    {
        public const string StatusPendingPep = "PendingPEP";
        public const string StatusUnderSurveillance = "UnderSurveillance";
        public const string StatusClosedSeronegative = "ClosedSeronegative";
        /// <summary>Hasil reaktif. Sengaja netral: daftar ini juga dibaca petugas SDM yang tidak boleh melihat hasil tes.</summary>
        public const string StatusDoctorFollowUp = "DoctorFollowUp";

        private static readonly int[] SerologyMonths = { 1, 3, 6 };
        private static readonly string[] SerologyOutcomes = { "NonReactive", "Reactive", "Inconclusive" };

        private readonly IOccupationalHealthUnitOfWork _uow;
        private readonly ISensitiveTextProtector _protector;
        private readonly NumberSeriesAllocator _numberAllocator;

        public OccupationalExposureService(IOccupationalHealthUnitOfWork uow, NumberSeriesAllocator numberAllocator, ISensitiveTextProtector protector)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _protector = protector ?? throw new ArgumentNullException(nameof(protector));
            _numberAllocator = numberAllocator ?? throw new ArgumentNullException(nameof(numberAllocator));
        }

        public async Task<OccupationalExposureDto> RecordSerologyFollowupAsync(Guid exposureId, RecordSerologyFollowupRequestDto request, Guid doctorUserId, CancellationToken cancellationToken = default)
        {
            var exposure = await _uow.OccupationalExposures
                .FirstOrDefaultAsync(x => x.Id == exposureId, cancellationToken);
            if (exposure == null)
                throw new KeyNotFoundException($"Pajanan kerja dengan ID {exposureId} tidak ditemukan.");

            // Validasi bulan serial: 1, 3, atau 6 (VR-OHS-11)
            if (request.FollowUpMonth != 1 && request.FollowUpMonth != 3 && request.FollowUpMonth != 6)
            {
                throw new ArgumentException("Bulan tindak lanjut surveilans serologi serial wajib pada Bulan 1, 3, atau 6 (VR-OHS-11).");
            }

            if (string.Equals(exposure.ExposureStatus, StatusClosedSeronegative, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Pemantauan {exposure.ExposureNumber} sudah selesai.");

            if (!SerologyOutcomes.Contains(request.OutcomeStatus))
                throw new ArgumentException("Hasil serologi tidak dikenal.");
            if (request.TestDate.Date < exposure.ExposureDateTime.Date)
                throw new InvalidOperationException("Tanggal tes tidak boleh sebelum tanggal pajanan.");
            if (request.TestDate > DateTime.UtcNow.AddMinutes(5))
                throw new InvalidOperationException("Tanggal tes tidak boleh di masa depan.");

            // PLAN-REPAIR-051 M4: satu bulan kontrol, satu hasil.
            var recordedMonths = await RecordedMonthsAsync(new[] { exposure.Id }, cancellationToken);
            if (recordedMonths.TryGetValue(exposure.Id, out var done) && done.ContainsKey(request.FollowUpMonth))
                throw new InvalidOperationException($"Hasil kontrol bulan ke-{request.FollowUpMonth} untuk {exposure.ExposureNumber} sudah dicatat.");

            // Catat ke Health Surveillance
            var surveillance = new TrxEmployeeHealthSurveillance
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = exposure.WorkforceProfileId,
                EmployeeId = exposure.EmployeeId,
                OccupationalExposureId = exposure.Id,
                SurveillanceNumber = await _numberAllocator.AllocateAsync(new NumberAllocationRequest(
                SequenceKey: OccupationalHealthNumberSeries.SerologyKey,
                Prefix: OccupationalHealthNumberSeries.SerologyPrefix,
                ResetPolicy: OccupationalHealthNumberSeries.SerologyResetPolicy,
                SequenceDigits: OccupationalHealthNumberSeries.SequenceDigits,
                ActorUserId: doctorUserId == Guid.Empty ? OccupationalHealthNumberSeries.SystemFallbackUserId : doctorUserId,
                Instant: DateTimeOffset.UtcNow), cancellationToken),
                SurveillanceProgram = $"Surveilans Serologi Pasca Pajanan Darah Bulan ke-{request.FollowUpMonth}",
                RiskFactor = "Biological Blood-Borne Pathogens (HIV/HBV/HCV)",
                ScheduledDate = request.TestDate,
                CompletedDate = DateTime.UtcNow,
                SurveillanceStatus = "Completed",
                // Hasil tes (HIV/HBV/HCV) rahasia medis: kolom administratif hanya mencatat bahwa kontrol sudah dilakukan.
                AdministrativeOutcome = $"Kontrol serologi bulan ke-{request.FollowUpMonth} sudah dilakukan.",
                ClinicalFindingsRestricted = _protector.ProtectClinical($"Hasil Lab Serologi Bulan {request.FollowUpMonth}: {request.OutcomeStatus}. Dokumen: {request.LabDocumentUrl}. Catatan: {request.ClinicalNotesEncrypted}"),
                IsCompliant = true,
                IsActive = true,
                CreateBy = doctorUserId,
                CreateDateTime = DateTime.UtcNow,
                UpdateBy = doctorUserId,
                UpdateDateTime = DateTime.UtcNow
            };

            await _uow.AddAsync(surveillance, cancellationToken);

            // Update status exposure
            if (request.FollowUpMonth == 6 && request.OutcomeStatus.Equals("NonReactive", StringComparison.OrdinalIgnoreCase))
            {
                // Kasus ditutup bebas infeksi (AT-HRD-OHS-11)
                exposure.ExposureStatus = "ClosedSeronegative";
                exposure.FollowUpRequired = false;
                exposure.FollowUpDate = null;
            }
            else if (request.OutcomeStatus.Equals("Reactive", StringComparison.OrdinalIgnoreCase))
            {
                exposure.ExposureStatus = StatusDoctorFollowUp;
                exposure.FollowUpRequired = true;
            }
            else
            {
                // Set jadwal surveilans berikutnya
                var nextMonth = request.FollowUpMonth == 1 ? 3 : 6;
                exposure.FollowUpDate = exposure.ExposureDateTime.AddMonths(nextMonth);
                exposure.ExposureStatus = "UnderSurveillance";
            }

            exposure.UpdateDateTime = DateTime.UtcNow;
            exposure.UpdateBy = doctorUserId;
            _uow.Update(exposure);

            await _uow.SaveChangesAsync(cancellationToken);

            var emp = exposure.EmployeeId.HasValue 
                ? await _uow.Employees.FirstOrDefaultAsync(x => x.Id == exposure.EmployeeId.Value, cancellationToken)
                : null;

            return new OccupationalExposureDto
            {
                Id = exposure.Id,
                EmployeeId = exposure.EmployeeId ?? Guid.Empty,
                EmployeeName = emp != null ? emp.FullName : "Pegawai RS",
                ExposureNumber = exposure.ExposureNumber,
                ExposureDateTime = exposure.ExposureDateTime,
                ExposureType = exposure.ExposureType,
                RiskLevel = exposure.RiskLevel,
                ExposureStatus = exposure.ExposureStatus,
                FollowUpRequired = exposure.FollowUpRequired,
                FollowUpDate = exposure.FollowUpDate
            };
        }

        /// <summary>Bulan kontrol yang sudah dicatat per pajanan, beserta teks hasil terenkripsinya.</summary>
        private async Task<Dictionary<Guid, Dictionary<int, TrxEmployeeHealthSurveillance>>> RecordedMonthsAsync(IReadOnlyCollection<Guid> exposureIds, CancellationToken cancellationToken)
        {
            var rows = await _uow.HealthSurveillances
                .Where(x => x.OccupationalExposureId != null && exposureIds.Contains(x.OccupationalExposureId.Value))
                .ToListAsync(cancellationToken);

            return rows
                .Select(x => new { Row = x, Month = MonthOf(x.SurveillanceProgram) })
                .Where(x => x.Month.HasValue)
                .GroupBy(x => x.Row.OccupationalExposureId!.Value)
                .ToDictionary(
                    g => g.Key,
                    g => g.GroupBy(x => x.Month!.Value).ToDictionary(m => m.Key, m => m.OrderByDescending(x => x.Row.CreateDateTime).First().Row));
        }

        internal static int? MonthOf(string? surveillanceProgram)
        {
            var match = Regex.Match(surveillanceProgram ?? string.Empty, @"Bulan ke-(\d+)");
            return match.Success ? int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) : null;
        }

        private string? LatestOutcome(Dictionary<int, TrxEmployeeHealthSurveillance>? recorded)
        {
            if (recorded == null || recorded.Count == 0) return null;
            var text = _protector.UnprotectClinical(recorded[recorded.Keys.Max()].ClinicalFindingsRestricted);
            var match = Regex.Match(text ?? string.Empty, @"Hasil Lab Serologi Bulan \d+: (\w+)");
            return match.Success ? match.Groups[1].Value : null;
        }

        public async Task<List<ActiveExposureRadarSummaryDto>> GetActiveExposureRadarAsync(bool includeClinicalOutcome = false, CancellationToken cancellationToken = default)
        {
            var activeExposures = await _uow.OccupationalExposures
                .Where(x => x.ExposureStatus == StatusUnderSurveillance || x.ExposureStatus == StatusPendingPep || x.ExposureStatus == StatusDoctorFollowUp)
                .OrderBy(x => x.ExposureDateTime)
                .ToListAsync(cancellationToken);

            var employeeIds = activeExposures.Select(x => x.EmployeeId).Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToList();
            var employees = await _uow.Employees.Include(x => x.PrimaryDepartment).Where(x => employeeIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, cancellationToken);

            var recordedByExposure = await RecordedMonthsAsync(activeExposures.Select(x => x.Id).ToList(), cancellationToken);
            var today = DateTime.UtcNow.Date;

            var results = new List<ActiveExposureRadarSummaryDto>();

            foreach (var exp in activeExposures)
            {
                var monthsElapsed = (int)Math.Floor((DateTime.UtcNow - exp.ExposureDateTime).TotalDays / 30.0);
                // PLAN-REPAIR-051 M4: status dibaca dari hasil yang dicatat, bukan dari lamanya waktu berjalan.
                recordedByExposure.TryGetValue(exp.Id, out var recorded);
                var pendingMonths = SerologyMonths.Where(m => recorded == null || !recorded.ContainsKey(m)).ToArray();
                var nextMilestone = pendingMonths.Length > 0 ? pendingMonths[0] : SerologyMonths[^1];
                string StatusOf(int month) => recorded != null && recorded.ContainsKey(month)
                    ? "Completed"
                    : exp.ExposureDateTime.AddMonths(month).Date < today ? "Overdue" : month == nextMilestone ? "NextDue" : "Scheduled";
                var scheduledTestDate = exp.ExposureDateTime.AddMonths(nextMilestone);

                employees.TryGetValue(exp.EmployeeId ?? Guid.Empty, out var emp);

                results.Add(new ActiveExposureRadarSummaryDto
                {
                    ExposureId = exp.Id,
                    EmployeeId = exp.EmployeeId ?? Guid.Empty,
                    EmployeeName = emp != null ? emp.FullName : "Pegawai RS",
                    DepartmentName = emp?.PrimaryDepartment?.DepartmentName ?? "-",
                    ExposureDate = exp.ExposureDateTime,
                    MonthsElapsed = monthsElapsed,
                    NextMilestoneMonth = nextMilestone,
                    NextScheduledTestDate = scheduledTestDate,
                    Month1Status = StatusOf(1),
                    Month3Status = StatusOf(3),
                    Month6Status = StatusOf(6),
                    OverallStatus = exp.ExposureStatus,
                    LatestOutcome = includeClinicalOutcome ? LatestOutcome(recorded) : null
                });
            }

            return results;
        }

        public async Task<OccupationalExposureDto> GetExposureDetailAsync(Guid exposureId, CancellationToken cancellationToken = default)
        {
            var exposure = await _uow.OccupationalExposures
                .FirstOrDefaultAsync(x => x.Id == exposureId, cancellationToken);
            if (exposure == null)
                throw new KeyNotFoundException($"Pajanan kerja dengan ID {exposureId} tidak ditemukan.");

            var emp = exposure.EmployeeId.HasValue 
                ? await _uow.Employees.FirstOrDefaultAsync(x => x.Id == exposure.EmployeeId.Value, cancellationToken)
                : null;

            return new OccupationalExposureDto
            {
                Id = exposure.Id,
                EmployeeId = exposure.EmployeeId ?? Guid.Empty,
                EmployeeName = emp != null ? emp.FullName : "Pegawai RS",
                ExposureNumber = exposure.ExposureNumber,
                ExposureDateTime = exposure.ExposureDateTime,
                ExposureType = exposure.ExposureType,
                RiskLevel = exposure.RiskLevel,
                ExposureStatus = exposure.ExposureStatus,
                FollowUpRequired = exposure.FollowUpRequired,
                FollowUpDate = exposure.FollowUpDate
            };
        }
    }
}

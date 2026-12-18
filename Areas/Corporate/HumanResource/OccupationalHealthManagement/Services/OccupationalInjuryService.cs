using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Models;
using QuilvianSystemBackend.Services.Features;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;
using System.Text.Json;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services
{
    /// <summary>
    /// Implementasi Layanan Investigasi Kecelakaan Kerja (KAK/PAK), Rekomendasi CAPA & Integrasi Klaim BPJS JKK (BE-HRD-300, VR-OHS-18..21, INT-HR-90)
    /// </summary>
    public class OccupationalInjuryService : IOccupationalInjuryService
    {
        private readonly IOccupationalHealthUnitOfWork _uow;
        private readonly ISensitiveTextProtector _protector;
        private readonly IBpjsFeatureGate _bpjsGate;

        public OccupationalInjuryService(IOccupationalHealthUnitOfWork uow, IBpjsFeatureGate bpjsGate, ISensitiveTextProtector protector)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _protector = protector ?? throw new ArgumentNullException(nameof(protector));
            _bpjsGate = bpjsGate ?? throw new ArgumentNullException(nameof(bpjsGate));
        }

        public async Task<EmployeeInjuryResponseDto> ReportInjuryAsync(ReportEmployeeInjuryRequestDto request, Guid reportedByUserId, CancellationToken cancellationToken = default)
        {
            var employee = await _uow.Employees
                .FirstOrDefaultAsync(x => x.Id == request.EmployeeId, cancellationToken);
            if (employee == null)
                throw new KeyNotFoundException($"Pegawai dengan ID {request.EmployeeId} tidak ditemukan.");

            // Validasi investigasi minimal 2 investigator K3RS (VR-OHS-19)
            if (request.InvestigatorNames == null || request.InvestigatorNames.Count < 2)
            {
                throw new InvalidOperationException("Pelaporan investigasi kecelakaan kerja (KAK/PAK) wajib menyertakan minimal 2 personel tim investigator K3RS (VR-OHS-19).");
            }

            // PLAN-REPAIR-051 M5
            if (request.Timestamp > DateTime.UtcNow.AddMinutes(5))
                throw new InvalidOperationException("Waktu kejadian tidak boleh di masa depan.");

            var injuryNumber = $"KAK-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";
            // Pencatatan KAK/PAK dan investigasi tetap berjalan. Nomor klaim, batas waktu pelaporan, dan status pelaporan BPJS JKK
            // (regulasi 2x24 jam, VR-OHS-18, INT-HR-90) hanya dibuat saat fitur BPJS aktif; saat nonaktif tidak ada nomor klaim atau
            // tenggat BPJS yang dibangkitkan.
            var bpjsEnabled = _bpjsGate.IsEnabled;
            var bpjsDeadline = request.Timestamp.AddHours(48);
            var reportedWithin48h = DateTime.UtcNow <= bpjsDeadline;

            var investigation = new InjuryInvestigationNote
            {
                Location = request.Location.Trim(),
                RootCauseAnalysis = request.RootCauseAnalysis?.Trim(),
                CapaRecommendation = request.CapaRecommendation?.Trim(),
                InvestigatorNames = request.InvestigatorNames.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList()
            };
            var encryptedDetails = _protector.ProtectClinical(JsonSerializer.Serialize(investigation));

            var injury = new TrxEmployeeInjury
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = employee.WorkforceProfileId,
                EmployeeId = employee.Id,
                InjuryNumber = injuryNumber,
                InjuryDateTime = request.Timestamp,
                InjuryType = request.InjuryType,
                BodyPart = request.BodyPart,
                SeverityLevel = request.SeverityLevel,
                InjuryDescription = request.Description,
                ImmediateAction = request.ImmediateAction ?? "Pertolongan pertama pada kecelakaan (P3K) di tempat kejadian.",
                IsLostTimeInjury = request.IsLostTimeInjury,
                LostWorkDays = request.IsLostTimeInjury ? Math.Max(0, request.EstimatedLostWorkDays) : 0,
                IsReportableIncident = true,
                // PLAN-REPAIR-051 M5: lokasi dan hasil investigasi sebelumnya dihitung lalu dibuang.
                ConfidentialClinicalNotes = encryptedDetails,
                InsuranceClaimNumber = bpjsEnabled
                    ? $"BPJS-JKK-T1-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}"
                    : null,
                WorkCompensationClaimNumber = bpjsEnabled ? $"JKK-{DateTime.UtcNow:yyyyMM}" : null,
                InjuryStatus = "Reported",
                IsActive = true,
                CreateBy = reportedByUserId,
                CreateDateTime = DateTime.UtcNow,
                UpdateBy = reportedByUserId,
                UpdateDateTime = DateTime.UtcNow
            };

            await _uow.AddAsync(injury, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return new EmployeeInjuryResponseDto
            {
                Id = injury.Id,
                EmployeeId = employee.Id,
                EmployeeName = employee.FullName,
                InjuryNumber = injury.InjuryNumber,
                InjuryDateTime = injury.InjuryDateTime,
                InjuryType = injury.InjuryType,
                SeverityLevel = injury.SeverityLevel,
                InjuryStatus = injury.InjuryStatus,
                IsLostTimeInjury = injury.IsLostTimeInjury,
                LostWorkDays = injury.LostWorkDays,
                BpjsStage1ClaimNumber = injury.InsuranceClaimNumber,
                BpjsStage1ReportDeadline = bpjsEnabled ? bpjsDeadline : null,
                BpjsReportedWithin48Hours = bpjsEnabled ? reportedWithin48h : null
            };
        }

        public async Task<EmployeeInjuryDetailDto> GetInjuryDetailAsync(Guid injuryId, CancellationToken cancellationToken = default)
        {
            var injury = await _uow.EmployeeInjuries.FirstOrDefaultAsync(x => x.Id == injuryId, cancellationToken)
                ?? throw new KeyNotFoundException("Laporan kecelakaan kerja tidak ditemukan. Muat ulang daftar lalu pilih kembali.");

            var employee = injury.EmployeeId.HasValue
                ? await _uow.Employees.FirstOrDefaultAsync(x => x.Id == injury.EmployeeId.Value, cancellationToken)
                : null;

            var note = InjuryInvestigationNote.Parse(_protector.UnprotectClinical(injury.ConfidentialClinicalNotes));
            return new EmployeeInjuryDetailDto
            {
                Id = injury.Id,
                EmployeeId = injury.EmployeeId ?? Guid.Empty,
                EmployeeName = employee?.FullName ?? "Pegawai tidak ditemukan",
                InjuryNumber = injury.InjuryNumber,
                InjuryDateTime = injury.InjuryDateTime,
                InjuryType = injury.InjuryType,
                BodyPart = injury.BodyPart,
                SeverityLevel = injury.SeverityLevel,
                InjuryStatus = injury.InjuryStatus,
                Description = injury.InjuryDescription,
                ImmediateAction = injury.ImmediateAction,
                IsLostTimeInjury = injury.IsLostTimeInjury,
                LostWorkDays = injury.LostWorkDays,
                Location = note.Location,
                RootCauseAnalysis = note.RootCauseAnalysis,
                CapaRecommendation = note.CapaRecommendation,
                InvestigatorNames = note.InvestigatorNames
            };
        }

        public async Task<BpjsJkkClaimFormDto> GenerateBpjsFormAsync(Guid injuryId, int stage, CancellationToken cancellationToken = default)
        {
            // Pertahanan berlapis (controller sudah menolak 409): tidak ada formulir BPJS JKK yang dibuat saat fitur BPJS nonaktif.
            _bpjsGate.EnsureEnabled();

            var injury = await _uow.EmployeeInjuries
                .FirstOrDefaultAsync(x => x.Id == injuryId, cancellationToken);
            if (injury == null)
                throw new KeyNotFoundException($"Laporan kecelakaan kerja dengan ID {injuryId} tidak ditemukan.");

            var employee = injury.EmployeeId.HasValue
                ? await _uow.Employees.FirstOrDefaultAsync(x => x.Id == injury.EmployeeId.Value, cancellationToken)
                : null;

            var deadline = injury.InjuryDateTime.AddHours(stage == 1 ? 48 : 720); // Tahap I < 48 jam, Tahap II < 30 hari
            var isOverdue = DateTime.UtcNow > deadline;
            var isWarning = !isOverdue && (deadline - DateTime.UtcNow).TotalHours < 12;

            var deadlineStatus = isOverdue ? "Overdue" : (isWarning ? "Warning" : "OnTime");

            return new BpjsJkkClaimFormDto
            {
                InjuryId = injury.Id,
                Stage = stage,
                FormTitle = stage == 1 
                    ? "Formulir 3a BPJS Ketenagakerjaan - Laporan Kecelakaan Kerja Tahap I" 
                    : "Formulir 3b BPJS Ketenagakerjaan - Surat Keterangan Dokter Kasus Kecelakaan Kerja Tahap II",
                FormCode = stage == 1 ? "FORM-BPJS-JKK-3A" : "FORM-BPJS-JKK-3B",
                EmployeeName = employee != null ? employee.FullName : "Pegawai Rumah Sakit",
                BpjsKetenagakerjaanNumber = "0001234567890", // Nomor kepesertaan BPJS TK
                IncidentDateTime = injury.InjuryDateTime,
                ReportDeadline = deadline,
                DeadlineStatus = deadlineStatus,
                FormPdfDownloadUrl = $"/api/v1/hrd/occupational-health/injuries/{injury.Id}/bpjs-jkk-form/pdf?stage={stage}",
                ReimbursementAmountClaimed = stage == 2 ? 15000000m : null,
                ReimbursementStatus = stage == 2 ? "SubmittedToBPJS" : "Draft"
            };
        }
    }
}

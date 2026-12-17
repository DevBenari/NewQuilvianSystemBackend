using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Models;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services
{
    /// <summary>
    /// Implementasi Layanan Asesmen Kembali Bekerja (Return to Work / RTW) & Pembuka Gembok Roster Sub-06 (BE-HRD-293, VR-OHS-07, INT-HR-89)
    /// </summary>
    public class ReturnToWorkService : IReturnToWorkService
    {
        private readonly IOccupationalHealthUnitOfWork _uow;

        private readonly ISensitiveTextProtector _protector;

        public ReturnToWorkService(IOccupationalHealthUnitOfWork uow, ISensitiveTextProtector protector)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _protector = protector ?? throw new ArgumentNullException(nameof(protector));
        }

        public async Task<ReturnToWorkAssessmentDto> AssessReturnToWorkAsync(Guid restrictionId, RecordReturnToWorkRequestDto request, Guid doctorUserId, CancellationToken cancellationToken = default)
        {
            var restriction = await _uow.WorkRestrictions
                .FirstOrDefaultAsync(x => x.Id == restrictionId, cancellationToken);
            if (restriction == null)
                throw new KeyNotFoundException($"Surat pembatasan tugas dengan ID {restrictionId} tidak ditemukan.");

            // PLAN-REPAIR-051 M6: surat yang sudah dicabut tidak dinilai dua kali, dan kesimpulan "tetap tidak laik" tidak boleh
            // sekaligus mencabut pembatasan (nilai bawaan IsRestrictionLifted adalah true).
            if (!string.Equals(restriction.RestrictionStatus, "Active", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Pembatasan tugas {restriction.RestrictionNumber} sudah tidak aktif.");
            if (string.Equals(request.ConclusionStatus, "RemainUnfit", StringComparison.OrdinalIgnoreCase) && request.IsRestrictionLifted)
                throw new InvalidOperationException("Pegawai yang masih tidak laik belum bisa dicabut pembatasannya. Matikan pilihan cabut pembatasan atau ubah kesimpulannya.");

            var employeeId = restriction.EmployeeId ?? restriction.WorkforceProfileId;

            var rtw = new TrxReturnToWorkAssessment
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = restriction.WorkforceProfileId,
                EmployeeId = restriction.EmployeeId,
                AssessmentNumber = $"RTW-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}",
                AssessmentDate = DateTime.UtcNow,
                ExpectedReturnDate = request.ActualReturnDate,
                ActualReturnDate = request.ActualReturnDate,
                FitnessStatus = request.ConclusionStatus,
                IsPhasedReturn = request.ConclusionStatus == "FitWithModifiedDuty",
                PhasedReturnStartDate = request.ConclusionStatus == "FitWithModifiedDuty" ? request.ActualReturnDate : null,
                PhasedReturnEndDate = request.ConclusionStatus == "FitWithModifiedDuty" ? request.ActualReturnDate.AddDays(30) : null,
                AdministrativeRestrictionSummary = request.DoctorNotes ?? (request.IsRestrictionLifted ? "Restriksi dicabut penuh. Staf layak dinas normal." : "Masih dalam evaluasi pemulihan."),
                IsSchedulingAllowed = request.ConclusionStatus != "RemainUnfit",
                IsClinicalDutyAllowed = request.ConclusionStatus == "FitForFullDuty",
                AssessedByProvider = !string.IsNullOrWhiteSpace(request.DoctorHiperkesRegNumber) 
                    ? $"Dokter Hiperkes RS (No. Reg: {request.DoctorHiperkesRegNumber})" 
                    : "Dokter Hiperkes RS",
                ApprovedByUserId = doctorUserId,
                ApprovedAt = DateTime.UtcNow,
                AssessmentStatus = "Completed",
                IsActive = true,
                CreateBy = doctorUserId,
                CreateDateTime = DateTime.UtcNow,
                UpdateBy = doctorUserId,
                UpdateDateTime = DateTime.UtcNow
            };

            await _uow.AddAsync(rtw, cancellationToken);

            // Aturan VR-OHS-07 & INT-HR-89: Jika dinyatakan FitForFullDuty / IsRestrictionLifted, cabut restriksi dan buka gembok Sub-06
            if (request.IsRestrictionLifted || request.ConclusionStatus == "FitForFullDuty")
            {
                restriction.RestrictionStatus = "Lifted";
                restriction.IsSchedulingBlocked = false;
                restriction.IsClinicalServiceBlocked = false;
                restriction.EffectiveEndDate = request.ActualReturnDate;
                restriction.UpdateDateTime = DateTime.UtcNow;
                restriction.UpdateBy = doctorUserId;
                _uow.Update(restriction);

            }

            // PLAN-REPAIR-051 M22: hasil pemeriksaan fisik wajib diisi di form tetapi dulu dibuang, dan penilaian laik kerja lama
            // ditimpa. Kini tiap penilaian kembali kerja menjadi penilaian laik kerja baru (VR-OHS-13: yang lama tidak diubah).
            var clinicalNotes = string.Join(" ", new[]
            {
                string.IsNullOrWhiteSpace(request.PhysicalFindings) ? null : $"Pemeriksaan kembali kerja: {request.PhysicalFindings.Trim()}",
                string.IsNullOrWhiteSpace(request.DoctorNotes) ? null : $"Catatan dokter: {request.DoctorNotes.Trim()}"
            }.Where(x => x != null));
            var isLifted = string.Equals(restriction.RestrictionStatus, "Lifted", StringComparison.OrdinalIgnoreCase);
            await _uow.AddAsync(new TrxEmployeeFitnessToWork
            {
                Id = Guid.NewGuid(),
                WorkforceProfileId = restriction.WorkforceProfileId,
                EmployeeId = restriction.EmployeeId,
                AssessmentNumber = rtw.AssessmentNumber.Replace("RTW-", "FTW-RTW-"),
                AssessmentDate = DateTime.UtcNow,
                FitnessStatus = request.ConclusionStatus switch
                {
                    "FitForFullDuty" => "Fit",
                    "FitWithModifiedDuty" => "FitWithRestriction",
                    _ => "TemporarilyUnfit"
                },
                EffectiveStartDate = request.ActualReturnDate,
                EffectiveEndDate = isLifted ? DateTime.UtcNow.AddYears(1) : restriction.EffectiveEndDate,
                WorkRestrictionRequired = !isLifted,
                AdministrativeRestrictionSummary = isLifted ? null : restriction.AdministrativeInstruction,
                ClinicalBasisRestricted = _protector.ProtectClinical(clinicalNotes),
                IsSchedulingAllowed = rtw.IsSchedulingAllowed,
                IsClinicalDutyAllowed = rtw.IsClinicalDutyAllowed,
                AssessedByProvider = rtw.AssessedByProvider,
                ApprovedByUserId = doctorUserId,
                ApprovedAt = DateTime.UtcNow,
                IsActive = true,
                CreateBy = doctorUserId,
                CreateDateTime = DateTime.UtcNow,
                UpdateBy = doctorUserId,
                UpdateDateTime = DateTime.UtcNow
            }, cancellationToken);

            await _uow.SaveChangesAsync(cancellationToken);

            return new ReturnToWorkAssessmentDto
            {
                Id = rtw.Id,
                EmployeeId = employeeId,
                AssessmentNumber = rtw.AssessmentNumber,
                AssessmentDate = rtw.AssessmentDate,
                ActualReturnDate = rtw.ActualReturnDate,
                FitnessStatus = rtw.FitnessStatus,
                IsSchedulingAllowed = rtw.IsSchedulingAllowed,
                IsClinicalDutyAllowed = rtw.IsClinicalDutyAllowed,
                AssessmentStatus = rtw.AssessmentStatus,
                IsRestrictionLifted = string.Equals(restriction.RestrictionStatus, "Lifted", StringComparison.OrdinalIgnoreCase)
            };
        }

        public async Task<List<ReturnToWorkAssessmentDto>> GetRtwHistoryByEmployeeAsync(Guid employeeId, CancellationToken cancellationToken = default)
        {
            var assessments = await _uow.ReturnToWorkAssessments
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.AssessmentDate)
                .ToListAsync(cancellationToken);

            return assessments.Select(x => new ReturnToWorkAssessmentDto
            {
                Id = x.Id,
                EmployeeId = employeeId,
                AssessmentNumber = x.AssessmentNumber,
                AssessmentDate = x.AssessmentDate,
                ActualReturnDate = x.ActualReturnDate,
                FitnessStatus = x.FitnessStatus,
                IsSchedulingAllowed = x.IsSchedulingAllowed,
                IsClinicalDutyAllowed = x.IsClinicalDutyAllowed,
                AssessmentStatus = x.AssessmentStatus
            }).ToList();
        }
    }
}

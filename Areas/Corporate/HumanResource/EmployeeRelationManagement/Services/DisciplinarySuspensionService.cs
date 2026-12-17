using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services
{
    public class DisciplinarySuspensionService : IDisciplinarySuspensionService
    {
        private readonly IEmployeeRelationUnitOfWork _uow;
        private readonly NumberSeriesAllocator _numberAllocator;

        public DisciplinarySuspensionService(IEmployeeRelationUnitOfWork uow, NumberSeriesAllocator numberAllocator)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _numberAllocator = numberAllocator ?? throw new ArgumentNullException(nameof(numberAllocator));
        }

        public async Task<SuspensionResponseDto> IssueSuspensionAsync(IssueSuspensionRequestDto request, string actorEmail, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            // VR-EMP-11: Durasi skorsing investigasi maksimal 180 hari kalender (6 bulan)
            var durationDays = (request.ExpectedEndDate.Date - request.StartDate.Date).TotalDays;
            if (durationDays <= 0 || durationDays > 180)
            {
                throw new InvalidOperationException("Masa skorsing investigasi tidak boleh melampaui batas maksimal 6 bulan kalender (180 hari) sesuai aturan VR-EMP-11.");
            }

            // PLAN-REPAIR-051 M12: skorsing mengunci akun, jadi pegawai, BAP, dan skorsing berjalan wajib diperiksa.
            var employee = await _uow.Employees
                .Where(x => x.Id == request.EmployeeId)
                .Select(x => new { x.WorkforceProfileId, x.FullName })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException("Pegawai yang dipilih tidak ditemukan. Muat ulang halaman lalu pilih kembali.");

            var investigation = await _uow.InvestigationRecords
                .Include(x => x.IncidentReport)
                .FirstOrDefaultAsync(x => x.InvestigationId == request.InvestigationId, cancellationToken)
                ?? throw new KeyNotFoundException("BAP yang dipilih tidak ditemukan. Muat ulang halaman lalu pilih insiden dan BAP kembali.");
            if (investigation.IncidentReport == null || investigation.IncidentReport.EmployeeId != request.EmployeeId)
            {
                throw new InvalidOperationException("BAP yang dipilih milik pegawai lain. Pilih BAP dari insiden pegawai yang akan diskors.");
            }

            // PLAN-REPAIR-051 M24: skorsing mengunci akun, jadi tidak berlaku untuk insiden yang sudah ditutup tanpa sanksi.
            if (investigation.IncidentReport.Status == "ResolvedNoSanction")
            {
                throw new InvalidOperationException($"Insiden {investigation.IncidentReport.IncidentNumber} sudah selesai tanpa sanksi, sehingga {employee.FullName} tidak dapat diskors berdasarkan BAP ini.");
            }

            var activeNumber = await _uow.Suspensions
                .Where(x => x.EmployeeId == request.EmployeeId && x.Status == "Active")
                .Select(x => x.SuspensionNumber)
                .FirstOrDefaultAsync(cancellationToken);
            if (activeNumber != null)
            {
                throw new InvalidOperationException($"{employee.FullName} masih menjalani skorsing {activeNumber}.");
            }

            var actorUserId = await ResolveActorUserIdAsync(actorEmail, cancellationToken);
            if (await _uow.FindWorkforceProfileIdByUserAsync(actorUserId, cancellationToken) == employee.WorkforceProfileId)
            {
                throw new InvalidOperationException("Anda tidak dapat menskors diri sendiri.");
            }

            // Bagian acak diganti nomor urut bulanan dari provider bersama (QBE-CODE-003). Bentuk surat tetap: SKORS/HRD/202611/0001
            var allocatedSuspension = await _numberAllocator.AllocateAsync(new NumberAllocationRequest(
                SequenceKey: EmployeeRelationNumberSeries.Keys.Suspension,
                Prefix: EmployeeRelationNumberSeries.Prefixes.Suspension,
                ResetPolicy: EmployeeRelationNumberSeries.ResetPolicies.Suspension,
                SequenceDigits: EmployeeRelationNumberSeries.SequenceDigits,
                ActorUserId: actorUserId,
                Instant: DateTimeOffset.UtcNow), cancellationToken);
            var suspensionNumber = $"SKORS/HRD/{DateTime.UtcNow:yyyyMM}/{EmployeeRelationNumberSeries.TrailingSequence(allocatedSuspension)}";

            var entity = new HrdDisciplinarySuspension
            {
                SuspensionId = Guid.NewGuid(),
                InvestigationId = request.InvestigationId,
                EmployeeId = request.EmployeeId,
                SuspensionNumber = suspensionNumber,
                StartDate = EmployeeRelationDates.Utc(request.StartDate),
                ExpectedEndDate = EmployeeRelationDates.Utc(request.ExpectedEndDate),
                // VR-EMP-12: Hak upah skorsing wajib PaidFull 100% Pasal 157A UU Ketenagakerjaan
                WagePaymentStatus = "PaidFull",
                // VR-EMP-13: Akses SIMRS dan fisik wajib dibekukan instan (INT-HR-88)
                IsSystemAccessRevoked = true,
                IsPhysicalAccessRevoked = true,
                Status = "Active",
                CreateBy = actorUserId,
                CreateDateTime = DateTime.UtcNow
            };

            await _uow.AddSuspensionAsync(entity, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return MapToDto(entity);
        }

        public async Task<SuspensionResponseDto> ReinstateEmployeeAsync(Guid suspensionId, ReinstateEmployeeRequestDto request, string actorEmail, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var suspension = await _uow.Suspensions.FirstOrDefaultAsync(x => x.SuspensionId == suspensionId, cancellationToken);
            if (suspension == null)
            {
                throw new KeyNotFoundException($"Berkas skorsing dengan ID {suspensionId} tidak ditemukan.");
            }

            if (!string.Equals(suspension.Status, "Active", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Skorsing {suspension.SuspensionNumber} sudah berakhir.");
            }

            var actualEndDate = EmployeeRelationDates.Utc(request.ActualEndDate);
            if (actualEndDate.Date < suspension.StartDate.Date)
            {
                throw new InvalidOperationException("Tanggal pemulihan tidak boleh sebelum skorsing dimulai.");
            }

            suspension.ActualEndDate = actualEndDate;
            suspension.UpdateBy = await ResolveActorUserIdAsync(actorEmail, cancellationToken);
            suspension.ReinstatementNotes = request.ReinstatementNotes.Trim();
            suspension.Status = "CompletedReinstated";
            suspension.IsSystemAccessRevoked = false;
            suspension.IsPhysicalAccessRevoked = false;
            suspension.UpdateDateTime = DateTime.UtcNow;

            await _uow.SaveChangesAsync(cancellationToken);
            return MapToDto(suspension);
        }

        public async Task<SuspensionResponseDto?> GetSuspensionByIdAsync(Guid suspensionId, CancellationToken cancellationToken = default)
        {
            var suspension = await _uow.Suspensions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.SuspensionId == suspensionId, cancellationToken);

            return suspension == null ? null : MapToDto(suspension);
        }

        private static SuspensionResponseDto MapToDto(HrdDisciplinarySuspension entity)
        {
            return new SuspensionResponseDto
            {
                SuspensionId = entity.SuspensionId,
                InvestigationId = entity.InvestigationId,
                EmployeeId = entity.EmployeeId,
                SuspensionNumber = entity.SuspensionNumber,
                StartDate = entity.StartDate,
                ExpectedEndDate = entity.ExpectedEndDate,
                ActualEndDate = entity.ActualEndDate,
                WagePaymentStatus = entity.WagePaymentStatus,
                IsSystemAccessRevoked = entity.IsSystemAccessRevoked,
                IsPhysicalAccessRevoked = entity.IsPhysicalAccessRevoked,
                Status = entity.Status,
                ReinstatementNotes = entity.ReinstatementNotes,
                CreatedAt = entity.CreateDateTime
            };
        }

        private async Task<Guid> ResolveActorUserIdAsync(string actorEmail, CancellationToken cancellationToken)
        {
            var userId = await _uow.FindUserIdByEmailAsync(actorEmail, cancellationToken);
            return userId ?? EmployeeRelationNumberSeries.SystemFallbackUserId;
        }
    }
}

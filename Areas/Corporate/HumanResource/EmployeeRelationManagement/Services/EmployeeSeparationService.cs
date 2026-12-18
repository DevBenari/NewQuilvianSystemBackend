using QuilvianSystemBackend.Responses;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services
{
    public class EmployeeSeparationService : IEmployeeSeparationService
    {
        private readonly IEmployeeRelationUnitOfWork _uow;
        private readonly NumberSeriesAllocator _numberAllocator;

        public EmployeeSeparationService(IEmployeeRelationUnitOfWork uow, NumberSeriesAllocator numberAllocator)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _numberAllocator = numberAllocator ?? throw new ArgumentNullException(nameof(numberAllocator));
        }

        public async Task<SeparationResponseDto> InitiateSeparationAsync(InitiateSeparationRequestDto request, string actorEmail, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            // PLAN-REPAIR-018 M12: pegawai wajib ada; sebelumnya ID yang tidak ada baru ditolak FK basis data (409 umum).
            // PLAN-REPAIR-032 M4: ambil juga profil tenaga kerja pegawai; sebelumnya WorkforceProfileId diisi MstEmployee.Id.
            // PLAN-REPAIR-037 FIX-HRD-037-16: ambil nama dan NIP pegawai untuk ditampilkan langsung pada respon.
            var employeeInfo = await _uow.Employees
                .AsNoTracking()
                .Where(x => x.Id == request.EmployeeId)
                .Select(x => new { x.Id, x.WorkforceProfileId, x.FullName, x.EmployeeNumber })
                .FirstOrDefaultAsync(cancellationToken);
            if (employeeInfo == null)
            {
                throw new KeyNotFoundException("Pegawai yang dipilih tidak ditemukan. Muat ulang halaman lalu pilih pegawai kembali.");
            }

            // Cegah inisiasi ganda untuk pegawai yang memiliki terminasi aktif
            var existingActive = await _uow.Separations
                .AsNoTracking()
                .FirstOrDefaultAsync(x => (x.EmployeeId == request.EmployeeId ||
                        // PLAN-REPAIR-044 M6: pemberhentian lama dari keputusan kontrak/masa percobaan hanya menyimpan profil.
                        x.WorkforceProfileId == employeeInfo.WorkforceProfileId) &&
                    x.SeparationStatus != "FinalizedCompleted" &&
                    x.SeparationStatus != "Cancelled" &&
                    !x.IsDelete, cancellationToken);

            if (existingActive != null)
            {
                throw new InvalidOperationException($"Pegawai ini sudah memiliki proses terminasi aktif dengan nomor '{existingActive.SeparationNumber}' (status: {existingActive.SeparationStatus}). Tidak dapat membuat terminasi ganda.");
            }

            // PLAN-REPAIR-032 M4: tanggal dari form (YYYY-MM-DD) ber-Kind Unspecified; kolom NoticeDate dan
            // target_completion_date bertipe timestamptz yang hanya menerima UTC (sebelumnya inisiasi PHK 500).
            var noticeDate = DateTime.SpecifyKind(request.NoticeDate.Date, DateTimeKind.Utc);
            var effectiveDate = DateTime.SpecifyKind(request.EffectiveDate.Date, DateTimeKind.Utc);

            // VR-EMP-19: Notice resign sukarela minimal 30 hari sebelum effective date
            if (string.Equals(request.SeparationReason, "VoluntaryResign", StringComparison.OrdinalIgnoreCase))
            {
                var noticeDays = (request.EffectiveDate.Date - request.NoticeDate.Date).TotalDays;
                if (noticeDays < 30)
                {
                    throw new InvalidOperationException("Pemberitahuan pengunduran diri sukarela wajib memenuhi ketentuan One Month Notice (minimal 30 hari kalender) sesuai aturan VR-EMP-19.");
                }
            }

            // PLAN-REPAIR-037 FIX-HRD-037-15 (K-037-04 Opsi 2): Soft-warning bila alasan PHK adalah SP 3 namun belum ada catatan SP 3 aktif di modul Disiplin.
            string? warningMessage = null;
            var reasonTrimmed = request.SeparationReason.Trim();
            if (reasonTrimmed.Contains("SP3", StringComparison.OrdinalIgnoreCase) ||
                reasonTrimmed.Contains("SP 3", StringComparison.OrdinalIgnoreCase))
            {
                var todayUtc = DateTime.UtcNow.Date;
                var hasActiveSp3 = await _uow.Sanctions
                    .AsNoTracking()
                    .AnyAsync(s =>
                        s.EmployeeId == request.EmployeeId &&
                        !s.IsDelete &&
                        s.SanctionLevel == "SP3" &&
                        s.Status == "Active" &&
                        s.ValidUntil >= todayUtc,
                        cancellationToken);

                if (!hasActiveSp3)
                {
                    warningMessage = "Peringatan: Pegawai ini belum memiliki catatan SP 3 aktif di modul Disiplin. Pastikan dokumen SP 3 fisik tersedia dan diarsipkan.";
                }
            }

            // PLAN-REPAIR-037 FIX-HRD-037-12: selesaikan seluruh validasi & lookup aktor SEBELUM alokasi nomor urut
            // agar deret nomor tidak terbuang oleh permintaan yang gagal validasi.
            var actorUserId = await ResolveActorUserIdAsync(actorEmail, cancellationToken);

            // Nomor urut dari provider bersama, bukan angka acak (QBE-CODE-003). Bentuk: SEP-202611-0001
            var separationNumber = await _numberAllocator.AllocateAsync(new NumberAllocationRequest(
                SequenceKey: EmployeeRelationNumberSeries.Keys.Separation,
                Prefix: EmployeeRelationNumberSeries.Prefixes.Separation,
                ResetPolicy: EmployeeRelationNumberSeries.ResetPolicies.Separation,
                SequenceDigits: EmployeeRelationNumberSeries.SequenceDigits,
                ActorUserId: actorUserId,
                Instant: DateTimeOffset.UtcNow), cancellationToken);

            var separation = new TrxEmployeeSeparation
            {
                Id = Guid.NewGuid(),
                SeparationNumber = separationNumber,
                EmployeeId = request.EmployeeId,
                WorkforceProfileId = employeeInfo.WorkforceProfileId,
                SeparationType = reasonTrimmed,
                RequestDate = noticeDate,
                NoticeDate = noticeDate,
                EffectiveSeparationDate = effectiveDate,
                ResignationLetterUrl = request.ResignationLetterUrl?.Trim(),
                ApprovalStatus = "Pending",
                SeparationStatus = "Initiated",
                IsExitClearanceCompleted = false,
                IsFinalPayrollCompleted = false,
                CreateDateTime = DateTime.UtcNow
            };

            await _uow.AddSeparationAsync(separation, cancellationToken);

            // Inisiasi Exit Clearance Process otomatis untuk 5 Departemen (VR-EMP-24)
            var clearance = new HrdExitClearanceProcess
            {
                ClearanceProcessId = Guid.NewGuid(),
                SeparationId = separation.Id,
                EmployeeId = request.EmployeeId,
                InitiatedDate = DateTime.UtcNow,
                TargetCompletionDate = effectiveDate,
                OverallClearanceStatus = "InProgress",
                IsFinalPayrollUnlocked = false,
                CreateDateTime = DateTime.UtcNow
            };

            var standardChecklists = new List<HrdExitClearanceChecklist>
            {
                new() { ChecklistId = Guid.NewGuid(), ClearanceProcessId = clearance.ClearanceProcessId, DepartmentType = "WorkUnitHandover", ItemName = "Serah Terima Tugas, Kunci Ruangan & Dokumen Kerja Unit", IsReturned = false, Status = "Pending", CreateDateTime = DateTime.UtcNow },
                new() { ChecklistId = Guid.NewGuid(), ClearanceProcessId = clearance.ClearanceProcessId, DepartmentType = "GeneralAffairsAsset", ItemName = "Pengembalian ID Card, Seragam Kerja & Kendaraan Operasional", IsReturned = false, Status = "Pending", CreateDateTime = DateTime.UtcNow },
                new() { ChecklistId = Guid.NewGuid(), ClearanceProcessId = clearance.ClearanceProcessId, DepartmentType = "PharmacyMedicalDevice", ItemName = "Kliring Resep/Obat Pribadi & Pengembalian Alkes Inventaris", IsReturned = false, Status = "Pending", CreateDateTime = DateTime.UtcNow },
                new() { ChecklistId = Guid.NewGuid(), ClearanceProcessId = clearance.ClearanceProcessId, DepartmentType = "FinanceCooperative", ItemName = "Penyelesaian Sisa Pinjaman Koperasi & Kasbon Karyawan", IsReturned = false, Status = "Pending", CreateDateTime = DateTime.UtcNow },
                new() { ChecklistId = Guid.NewGuid(), ClearanceProcessId = clearance.ClearanceProcessId, DepartmentType = "InformationTechnology", ItemName = "Penonaktifan Akun SSO SIMRS, Email Korporat & Pengembalian Laptop", IsReturned = false, Status = "Pending", CreateDateTime = DateTime.UtcNow }
            };

            await _uow.AddExitClearanceProcessAsync(clearance, cancellationToken);
            await _uow.AddExitClearanceChecklistsRangeAsync(standardChecklists, cancellationToken);

            await _uow.SaveChangesAsync(cancellationToken);

            var dto = MapToDto(separation, employeeInfo.FullName, employeeInfo.EmployeeNumber);
            dto.WarningMessage = warningMessage;
            return dto;
        }

        public async Task<PagedResult<SeparationResponseDto>> GetSeparationsAsync(string? status, string? separationReason, Guid? departmentId, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = _uow.Separations.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(x => x.SeparationStatus == status.Trim());
            }

            if (!string.IsNullOrWhiteSpace(separationReason))
            {
                query = query.Where(x => x.SeparationType == separationReason.Trim());
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var safePage = Math.Max(1, page);
            var safePageSize = Math.Clamp(pageSize, 1, 100);

            var entities = await query
                .OrderByDescending(x => x.EffectiveSeparationDate)
                .Skip((safePage - 1) * safePageSize)
                .Take(safePageSize)
                .ToListAsync(cancellationToken);

            // PLAN-REPAIR-037 FIX-HRD-037-16: perkaya daftar terminasi dengan nama & NIP pegawai (batch lookup, tanpa N+1).
            var employeeIds = entities.Where(x => x.EmployeeId.HasValue).Select(x => x.EmployeeId!.Value).Distinct().ToList();
            var profileIds = entities.Select(x => x.WorkforceProfileId).Where(id => id != Guid.Empty).Distinct().ToList();

            var employeeMap = employeeIds.Count > 0
                ? await _uow.Employees.AsNoTracking()
                    .Where(e => employeeIds.Contains(e.Id))
                    .ToDictionaryAsync(e => e.Id, e => (e.FullName, e.EmployeeNumber), cancellationToken)
                : new Dictionary<Guid, (string FullName, string EmployeeNumber)>();

            var profileMap = profileIds.Count > 0
                ? await _uow.WorkforceProfiles.AsNoTracking()
                    .Where(p => profileIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id, p => (p.DisplayName, p.ProfileCode), cancellationToken)
                : new Dictionary<Guid, (string DisplayName, string ProfileCode)>();

            var items = entities.Select(x =>
            {
                string? empName = null;
                string? empNumber = null;
                if (x.EmployeeId.HasValue && employeeMap.TryGetValue(x.EmployeeId.Value, out var emp))
                {
                    empName = emp.FullName;
                    empNumber = emp.EmployeeNumber;
                }
                if (string.IsNullOrWhiteSpace(empName) && profileMap.TryGetValue(x.WorkforceProfileId, out var prof))
                {
                    empName = prof.DisplayName;
                    empNumber ??= prof.ProfileCode;
                }
                return MapToDto(x, empName, empNumber);
            }).ToList();

            return new PagedResult<SeparationResponseDto>
            {
                Items = items,
                TotalData = totalCount,
                PageNumber = safePage,
                PageSize = safePageSize,
                TotalPage = (int)Math.Ceiling((double)totalCount / Math.Max(1, safePageSize))
            };
        }

        public async Task<SeparationResponseDto?> GetSeparationByIdAsync(Guid separationId, CancellationToken cancellationToken = default)
        {
            var separation = await _uow.Separations
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == separationId, cancellationToken);

            if (separation == null) return null;

            string? empName = null;
            string? empNumber = null;
            if (separation.EmployeeId.HasValue)
            {
                var emp = await _uow.Employees.AsNoTracking()
                    .Where(e => e.Id == separation.EmployeeId.Value)
                    .Select(e => new { e.FullName, e.EmployeeNumber })
                    .FirstOrDefaultAsync(cancellationToken);
                empName = emp?.FullName;
                empNumber = emp?.EmployeeNumber;
            }
            if (string.IsNullOrWhiteSpace(empName) && separation.WorkforceProfileId != Guid.Empty)
            {
                var prof = await _uow.WorkforceProfiles.AsNoTracking()
                    .Where(p => p.Id == separation.WorkforceProfileId)
                    .Select(p => new { p.DisplayName, p.ProfileCode })
                    .FirstOrDefaultAsync(cancellationToken);
                empName = prof?.DisplayName;
                empNumber ??= prof?.ProfileCode;
            }

            return MapToDto(separation, empName, empNumber);
        }

        private static SeparationResponseDto MapToDto(TrxEmployeeSeparation entity, string? employeeName = null, string? employeeNumber = null)
        {
            return new SeparationResponseDto
            {
                SeparationId = entity.Id,
                SeparationNumber = entity.SeparationNumber,
                EmployeeId = entity.EmployeeId ?? entity.WorkforceProfileId,
                EmployeeName = employeeName,
                EmployeeNumber = employeeNumber,
                SeparationReason = entity.SeparationType,
                NoticeDate = entity.NoticeDate ?? entity.RequestDate,
                EffectiveDate = entity.EffectiveSeparationDate,
                ResignationLetterUrl = entity.ResignationLetterUrl,
                TerminationDecisionNumber = entity.TerminationDecisionNumber,
                ApprovalStatus = entity.ApprovalStatus,
                Status = entity.SeparationStatus,
                AccessClosedAt = entity.CompletedAt,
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

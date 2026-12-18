using QuilvianSystemBackend.Responses;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services
{
    public class EmployeeGrievanceService : IEmployeeGrievanceService
    {
        private readonly IEmployeeRelationUnitOfWork _uow;
        /// <summary>Panjang kolom ringkasan; isi lengkap disimpan di kolom rincian.</summary>
        private const int SummaryLength = 1000;

        private readonly NumberSeriesAllocator _numberAllocator;
        private readonly IEmployeeRelationNotifier _notifier;

        public EmployeeGrievanceService(IEmployeeRelationUnitOfWork uow, NumberSeriesAllocator numberAllocator, IEmployeeRelationNotifier notifier)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _numberAllocator = numberAllocator ?? throw new ArgumentNullException(nameof(numberAllocator));
            _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
        }

        public async Task<GrievanceTicketResponseDto> SubmitGrievanceAsync(SubmitGrievanceRequestDto request, string actorEmail, GrievanceComplainantIdentity complainant, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (complainant == null || complainant.WorkforceProfileId == Guid.Empty) throw new UnauthorizedAccessException("Identitas pelapor pada token tidak valid.");

            // VR-EMP-14: SLA penyelesaian target resolusi maksimal 14 hari kerja
            var targetResolutionDate = DateTime.UtcNow.AddDays(14);
            // Nomor urut dari provider bersama, bukan angka acak (QBE-CODE-003). Bentuk: GRV-202611-0001
            var ticketNumber = await _numberAllocator.AllocateAsync(new NumberAllocationRequest(
                SequenceKey: EmployeeRelationNumberSeries.Keys.Grievance,
                Prefix: EmployeeRelationNumberSeries.Prefixes.Grievance,
                ResetPolicy: EmployeeRelationNumberSeries.ResetPolicies.Grievance,
                SequenceDigits: EmployeeRelationNumberSeries.SequenceDigits,
                ActorUserId: await ResolveActorUserIdAsync(actorEmail, cancellationToken),
                Instant: DateTimeOffset.UtcNow), cancellationToken);

            var entity = new TrxEmployeeGrievance
            {
                Id = Guid.NewGuid(),
                GrievanceNumber = ticketNumber,
                // Remediasi kelompok G nomor 2 (10 November 2026): pelapor dari token, bukan dari body.
                ComplainantEmployeeId = complainant.EmployeeId,
                ComplainantWorkforceProfileId = complainant.WorkforceProfileId,
                ComplainantUserId = complainant.UserId,
                GrievanceType = request.Category.Trim(),
                Category = request.Category.Trim(),
                Subject = $"Pengaduan Kategori {request.Category}",
                // PLAN-REPAIR-051 M7: kolom ringkasan 1.000 karakter, rincian 5.000. Sebelumnya keluhan panjang ditolak basis data.
                GrievanceSummary = Shorten(request.ReportDescription.Trim()),
                GrievanceDetailsRestricted = request.ReportDescription.Trim(),
                SubmittedAt = DateTime.UtcNow,
                TargetUnit = request.TargetUnit?.Trim(),
                SeverityLevel = string.IsNullOrWhiteSpace(request.SeverityLevel) ? "Medium" : request.SeverityLevel.Trim(),
                TargetResolutionDate = targetResolutionDate,
                GrievanceDate = DateTime.UtcNow,
                GrievanceStatus = "Submitted",
                IsWhistleblowerCase = false,
                IsAnonymous = false,
                CreateBy = complainant.UserId,
                CreateDateTime = DateTime.UtcNow
            };

            await _uow.AddGrievanceAsync(entity, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            await _notifier.NotifyPermissionHoldersAsync("EmployeeGrievance", "Mediate", new HrdNotificationRequest(
                Title: $"Keluhan pegawai baru {entity.GrievanceNumber}",
                Body: $"Target selesai {targetResolutionDate:dd-MM-yyyy}. Buka tab Keluhan Pegawai untuk membaca isinya.",
                Category: HrdNotificationCategories.Grievance,
                Priority: HrdNotificationPriorities.High,
                DeepLinkUrl: EmployeeRelationNotifier.GrievanceRoute,
                SourceModule: "Hrd.EmployeeRelation.Grievance",
                ReferenceType: nameof(TrxEmployeeGrievance),
                ReferenceId: entity.Id,
                DedupKey: $"GRV-NEW|{entity.Id:N}"), cancellationToken);

            return MapToDto(entity);
        }

        public async Task<PagedResult<GrievanceTicketSummaryDto>> GetMyTicketsAsync(GrievanceComplainantIdentity complainant, string? status, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            if (complainant == null) throw new ArgumentNullException(nameof(complainant));
            var workforceProfileId = complainant.WorkforceProfileId;
            var employeeId = complainant.EmployeeId;
            var userId = complainant.UserId;

            // Remediasi kelompok G nomor 1: hanya tiket milik pengguna login; data lama yang menyimpan ID akun tetap terbaca lewat ComplainantUserId.
            var query = _uow.Grievances
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && (x.ComplainantWorkforceProfileId == workforceProfileId
                                || (employeeId != null && x.ComplainantEmployeeId == employeeId)
                                || x.ComplainantUserId == userId
                                || x.ComplainantWorkforceProfileId == userId));

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(x => x.GrievanceStatus == status.Trim());
            }

            var totalCount = await query.CountAsync(cancellationToken);
            var safePage = Math.Max(1, page);
            var safePageSize = Math.Clamp(pageSize, 1, 100);

            var items = await query
                .OrderByDescending(x => x.GrievanceDate)
                .Skip((safePage - 1) * safePageSize)
                .Take(safePageSize)
                .Select(x => new GrievanceTicketSummaryDto
                {
                    GrievanceId = x.Id,
                    TicketNumber = x.GrievanceNumber,
                    Category = x.Category ?? x.GrievanceType,
                    SeverityLevel = x.SeverityLevel,
                    TargetResolutionDate = x.TargetResolutionDate ?? x.GrievanceDate.AddDays(14),
                    Status = x.GrievanceStatus,
                    CreatedAt = x.CreateDateTime,
                    TargetUnit = x.TargetUnit,
                    IsWhistleblowerCase = x.IsWhistleblowerCase,
                    // Laporan rahasia: pelapor cukup melihat statusnya, isinya tidak ditampilkan ulang di layar mana pun.
                    Description = x.IsWhistleblowerCase ? null : (x.GrievanceDetailsRestricted ?? x.GrievanceSummary),
                    ResolutionNotes = x.IsWhistleblowerCase ? null : x.ResolutionNotes,
                    ResolvedAt = x.ResolvedAt
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<GrievanceTicketSummaryDto>
            {
                Items = items,
                TotalData = totalCount,
                PageNumber = safePage,
                PageSize = safePageSize,
                TotalPage = (int)Math.Ceiling((double)totalCount / Math.Max(1, safePageSize))
            };
        }

        public async Task<GrievanceTicketResponseDto> RecordMediationResolutionAsync(Guid grievanceId, RecordMediationResolutionRequestDto request, string actorEmail, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var grievance = await _uow.Grievances.FirstOrDefaultAsync(x => x.Id == grievanceId, cancellationToken);
            if (grievance == null)
            {
                throw new KeyNotFoundException("Keluhan tidak ditemukan. Muat ulang daftar lalu pilih kembali.");
            }

            if (grievance.IsWhistleblowerCase)
            {
                throw new InvalidOperationException("Laporan rahasia ditindaklanjuti lewat Kotak Masuk Kepatuhan, bukan mediasi.");
            }

            if (string.Equals(grievance.GrievanceStatus, "Resolved", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Keluhan {grievance.GrievanceNumber} sudah selesai.");
            }

            var mediator = await _uow.Employees
                .Where(x => x.Id == request.MediatorEmployeeId)
                .Select(x => new { x.FullName, x.WorkforceProfileId })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException("Mediator yang dipilih tidak ditemukan di data pegawai.");
            if (mediator.WorkforceProfileId == grievance.ComplainantWorkforceProfileId)
            {
                throw new InvalidOperationException("Pelapor tidak dapat menjadi mediator keluhannya sendiri.");
            }

            var actorUserId = await ResolveActorUserIdAsync(actorEmail, cancellationToken);

            // PLAN-REPAIR-051 M7: catatan mediasi ditambahkan, bukan ditimpa, beserta nama mediatornya (sebelumnya nama dibuang).
            var entry = $"{DateTime.UtcNow.AddHours(7):dd-MM-yyyy} — Mediator {mediator.FullName}: {request.ResolutionNotes.Trim()}";
            grievance.ResolutionNotes = string.IsNullOrWhiteSpace(grievance.ResolutionNotes) ? entry : $"{grievance.ResolutionNotes}\n\n{entry}";
            grievance.GrievanceStatus = request.IsResolved ? "Resolved" : "MediationScheduled";
            grievance.ResolvedAt = request.IsResolved ? DateTime.UtcNow : null;
            grievance.AssignedHrUserId = actorUserId == EmployeeRelationNumberSeries.SystemFallbackUserId ? grievance.AssignedHrUserId : actorUserId;
            grievance.UpdateBy = actorUserId;
            grievance.UpdateDateTime = DateTime.UtcNow;

            await _uow.SaveChangesAsync(cancellationToken);

            if (grievance.ComplainantUserId is { } complainantUserId)
            {
                await _notifier.NotifyUserAsync(complainantUserId, new HrdNotificationRequest(
                    Title: request.IsResolved ? $"Keluhan {grievance.GrievanceNumber} selesai" : $"Keluhan {grievance.GrievanceNumber} sedang dimediasi",
                    Body: "Baca hasilnya di halaman Pengaduan, tab Keluhan Saya.",
                    Category: HrdNotificationCategories.Grievance,
                    Priority: HrdNotificationPriorities.Normal,
                    DeepLinkUrl: EmployeeRelationNotifier.SelfServiceRoute,
                    SourceModule: "Hrd.EmployeeRelation.Grievance",
                    ReferenceType: nameof(TrxEmployeeGrievance),
                    ReferenceId: grievance.Id,
                    DedupKey: $"GRV-MEDIATION|{grievance.Id:N}|{grievance.UpdateDateTime:yyyyMMddHHmmss}"), cancellationToken);
            }

            return MapToDto(grievance);
        }

        private static string Shorten(string text) => text.Length <= SummaryLength ? text : text[..(SummaryLength - 1)] + "…";

        private static GrievanceTicketResponseDto MapToDto(TrxEmployeeGrievance entity)
        {
            return new GrievanceTicketResponseDto
            {
                GrievanceId = entity.Id,
                TicketNumber = entity.GrievanceNumber,
                ComplainantEmployeeId = entity.ComplainantEmployeeId,
                IsWhistleblowerCase = entity.IsWhistleblowerCase,
                IsAnonymous = entity.IsAnonymous,
                Category = entity.Category ?? entity.GrievanceType,
                TargetUnit = entity.TargetUnit,
                SeverityLevel = entity.SeverityLevel,
                TargetResolutionDate = entity.TargetResolutionDate ?? entity.GrievanceDate.AddDays(14),
                Status = entity.GrievanceStatus,
                ResolutionNotes = entity.ResolutionNotes,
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

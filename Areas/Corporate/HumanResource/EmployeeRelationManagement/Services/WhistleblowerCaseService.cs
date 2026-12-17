using QuilvianSystemBackend.Responses;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using System.Text.Json;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services
{
    public class WhistleblowerCaseService : IWhistleblowerCaseService
    {
        private readonly IEmployeeRelationUnitOfWork _uow;
        private readonly NumberSeriesAllocator _numberAllocator;
        private readonly ISensitiveTextProtector _protector;
        private readonly IEmployeeRelationNotifier _notifier;

        public WhistleblowerCaseService(
            IEmployeeRelationUnitOfWork uow,
            NumberSeriesAllocator numberAllocator,
            ISensitiveTextProtector protector,
            IEmployeeRelationNotifier notifier)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _numberAllocator = numberAllocator ?? throw new ArgumentNullException(nameof(numberAllocator));
            _protector = protector ?? throw new ArgumentNullException(nameof(protector));
            _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
        }

        /// <remarks>
        /// PLAN-REPAIR-051 M8: isi laporan dienkripsi server sebelum disimpan (VR-EMP-15). Profil pelapor wajib diisi di basis
        /// data, jadi laporan ini berstatus "identitas dirahasiakan", bukan anonim: nama pelapor tidak pernah dikirim ke layar
        /// pemeriksa, tetapi tetap tersimpan. Layar pengirim menjelaskan hal ini.
        /// </remarks>
        public async Task<WhistleblowerTicketReceiptDto> SubmitWhistleblowerCaseAsync(SubmitWhistleblowerRequestDto request, GrievanceComplainantIdentity complainant, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (complainant == null || complainant.WorkforceProfileId == Guid.Empty) throw new UnauthorizedAccessException("Identitas pelapor pada token tidak valid.");

            var encryptedReport = _protector.Protect(SensitiveTextPurposes.Whistleblower, request.ReportDescription)
                ?? throw new InvalidOperationException("Uraian laporan wajib diisi.");

            // Nomor urut dari provider bersama, bukan angka acak (QBE-CODE-003). Bentuk: WB-202611-0001. Aktor deret sengaja
            // aktor sistem, supaya riwayat nomor tidak menunjuk pelapor.
            var ticketNumber = await _numberAllocator.AllocateAsync(new NumberAllocationRequest(
                SequenceKey: EmployeeRelationNumberSeries.Keys.Whistleblower,
                Prefix: EmployeeRelationNumberSeries.Prefixes.Whistleblower,
                ResetPolicy: EmployeeRelationNumberSeries.ResetPolicies.Whistleblower,
                SequenceDigits: EmployeeRelationNumberSeries.SequenceDigits,
                ActorUserId: EmployeeRelationNumberSeries.SystemFallbackUserId,
                Instant: DateTimeOffset.UtcNow), cancellationToken);

            var entity = new TrxEmployeeGrievance
            {
                Id = Guid.NewGuid(),
                GrievanceNumber = ticketNumber,
                ComplainantEmployeeId = complainant.EmployeeId,
                ComplainantWorkforceProfileId = complainant.WorkforceProfileId,
                ComplainantUserId = complainant.UserId,
                GrievanceType = "Whistleblowing",
                Category = request.Category.Trim(),
                Subject = "Laporan rahasia",
                GrievanceSummary = "Isi laporan terenkripsi dan hanya dapat dibuka dari Kotak Masuk Kepatuhan.",
                EncryptedReportPayload = encryptedReport,
                TargetUnit = request.TargetUnit?.Trim(),
                SeverityLevel = string.IsNullOrWhiteSpace(request.SeverityLevel) ? "Critical" : request.SeverityLevel.Trim(),
                TargetResolutionDate = DateTime.UtcNow.AddDays(14),
                GrievanceDate = DateTime.UtcNow,
                SubmittedAt = DateTime.UtcNow,
                GrievanceStatus = "Submitted",
                IsWhistleblowerCase = true,
                IsAnonymous = false,
                IsIdentityProtected = true,
                IsConfidential = true,
                AccessClassification = "TopSecretCompliance",
                CreateDateTime = DateTime.UtcNow
            };

            await _uow.AddGrievanceAsync(entity, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            await _notifier.NotifyPermissionHoldersAsync("EmployeeGrievance", "WhistleblowerReview", new HrdNotificationRequest(
                Title: $"Laporan rahasia baru {ticketNumber}",
                Body: "Buka Kotak Masuk Kepatuhan untuk membaca isinya. Setiap pembukaan tercatat.",
                Category: HrdNotificationCategories.Grievance,
                Priority: HrdNotificationPriorities.High,
                DeepLinkUrl: EmployeeRelationNotifier.GrievanceRoute,
                SourceModule: "Hrd.EmployeeRelation.Whistleblower",
                ReferenceType: nameof(TrxEmployeeGrievance),
                ReferenceId: entity.Id,
                DedupKey: $"WB-NEW|{entity.Id:N}"), cancellationToken);

            return new WhistleblowerTicketReceiptDto { TicketNumber = ticketNumber, SubmittedAt = entity.CreateDateTime };
        }

        private async Task<TrxEmployeeGrievance> LoadCaseAsync(Guid grievanceId, CancellationToken cancellationToken) =>
            await _uow.Grievances.FirstOrDefaultAsync(x => x.Id == grievanceId && x.IsWhistleblowerCase, cancellationToken)
            ?? throw new KeyNotFoundException("Laporan rahasia tidak ditemukan. Muat ulang daftar lalu pilih kembali.");

        public async Task<WhistleblowerCaseContentDto> OpenCaseAsync(Guid grievanceId, Guid reviewerUserId, CancellationToken cancellationToken = default)
        {
            var entity = await LoadCaseAsync(grievanceId, cancellationToken);
            var log = ReadAccessLog(entity.AttachmentMetadataJson);
            log.Add(new AccessEntry(reviewerUserId, DateTime.UtcNow));
            entity.AttachmentMetadataJson = JsonSerializer.Serialize(new AccessEnvelope(log));
            entity.UpdateBy = reviewerUserId;
            entity.UpdateDateTime = DateTime.UtcNow;
            await _uow.SaveChangesAsync(cancellationToken);
            return await ToContentAsync(entity, log, cancellationToken);
        }

        public async Task<WhistleblowerCaseContentDto> RecordFollowUpAsync(Guid grievanceId, RecordWhistleblowerFollowUpRequestDto request, Guid reviewerUserId, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            var entity = await LoadCaseAsync(grievanceId, cancellationToken);
            if (string.Equals(entity.GrievanceStatus, "Resolved", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"Laporan {entity.GrievanceNumber} sudah selesai.");
            }

            var names = await _uow.GetUserDisplayNamesAsync(new[] { reviewerUserId }, cancellationToken);
            var entry = $"{DateTime.UtcNow.AddHours(7):dd-MM-yyyy} — {names.GetValueOrDefault(reviewerUserId, "Pemeriksa")}: {request.Notes.Trim()}";
            var previous = _protector.Unprotect(SensitiveTextPurposes.Whistleblower, entity.ResolutionNotes);
            entity.ResolutionNotes = _protector.Protect(SensitiveTextPurposes.Whistleblower, string.IsNullOrWhiteSpace(previous) ? entry : $"{previous}\n\n{entry}");
            entity.GrievanceStatus = request.IsResolved ? "Resolved" : "MediationScheduled";
            entity.ResolvedAt = request.IsResolved ? DateTime.UtcNow : null;
            entity.UpdateBy = reviewerUserId;
            entity.UpdateDateTime = DateTime.UtcNow;
            await _uow.SaveChangesAsync(cancellationToken);
            return await ToContentAsync(entity, ReadAccessLog(entity.AttachmentMetadataJson), cancellationToken);
        }

        private async Task<WhistleblowerCaseContentDto> ToContentAsync(TrxEmployeeGrievance entity, List<AccessEntry> log, CancellationToken cancellationToken)
        {
            var names = await _uow.GetUserDisplayNamesAsync(log.Select(x => x.UserId), cancellationToken);
            return new WhistleblowerCaseContentDto
            {
                GrievanceId = entity.Id,
                TicketNumber = entity.GrievanceNumber,
                Description = _protector.Unprotect(SensitiveTextPurposes.Whistleblower, entity.EncryptedReportPayload) ?? string.Empty,
                FollowUpNotes = _protector.Unprotect(SensitiveTextPurposes.Whistleblower, entity.ResolutionNotes),
                Status = entity.GrievanceStatus,
                AccessLog = log.OrderByDescending(x => x.OpenedAt)
                    .Select(x => new WhistleblowerAccessLogDto { OpenedByName = names.GetValueOrDefault(x.UserId, "-"), OpenedAt = x.OpenedAt })
                    .ToList()
            };
        }

        private sealed record AccessEntry(Guid UserId, DateTime OpenedAt);

        private sealed record AccessEnvelope(List<AccessEntry> AccessLog);

        private static List<AccessEntry> ReadAccessLog(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<AccessEntry>();
            try
            {
                return JsonSerializer.Deserialize<AccessEnvelope>(json)?.AccessLog ?? new List<AccessEntry>();
            }
            catch (JsonException)
            {
                return new List<AccessEntry>();
            }
        }

        public async Task<PagedResult<WhistleblowerCaseDto>> GetComplianceInboxAsync(string? category, string? severityLevel, string? status, int page, int pageSize, CancellationToken cancellationToken = default)
        {
            var query = _uow.Grievances
                .AsNoTracking()
                .Where(x => x.IsWhistleblowerCase);

            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(x => x.Category == category.Trim());
            }

            if (!string.IsNullOrWhiteSpace(severityLevel))
            {
                query = query.Where(x => x.SeverityLevel == severityLevel.Trim());
            }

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
                .Select(x => new WhistleblowerCaseDto
                {
                    GrievanceId = x.Id,
                    TicketNumber = x.GrievanceNumber,
                    Category = x.Category ?? "Whistleblower",
                    TargetUnit = x.TargetUnit,
                    SeverityLevel = x.SeverityLevel,
                    Status = x.GrievanceStatus,
                    TargetResolutionDate = x.TargetResolutionDate ?? x.GrievanceDate.AddDays(14),
                    CreatedAt = x.CreateDateTime
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<WhistleblowerCaseDto>
            {
                Items = items,
                TotalData = totalCount,
                PageNumber = safePage,
                PageSize = safePageSize,
                TotalPage = (int)Math.Ceiling((double)totalCount / Math.Max(1, safePageSize))
            };
        }
    }
}

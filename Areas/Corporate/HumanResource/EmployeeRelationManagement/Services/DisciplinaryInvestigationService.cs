using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services
{
    public class DisciplinaryInvestigationService : IDisciplinaryInvestigationService
    {
        /// <summary>Rekomendasi yang dikenal. Sebelumnya teks bebas, sehingga "Skorsing 14 hari" tercatat tanpa sanksi.</summary>
        public static readonly IReadOnlyList<string> RecommendedActions = new[] { "Coaching", "VerbalWarning", "SP1", "SP2", "SP3", "Suspension", "Termination" };

        private readonly IEmployeeRelationUnitOfWork _uow;
        private readonly NumberSeriesAllocator _numberAllocator;

        public DisciplinaryInvestigationService(IEmployeeRelationUnitOfWork uow, NumberSeriesAllocator numberAllocator)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _numberAllocator = numberAllocator ?? throw new ArgumentNullException(nameof(numberAllocator));
        }

        public async Task<InvestigationRecordResponseDto> InitiateInvestigationAsync(InitiateInvestigationRequestDto request, string actorEmail, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var incident = await _uow.IncidentReports.FirstOrDefaultAsync(x => x.IncidentReportId == request.IncidentReportId, cancellationToken);
            if (incident == null)
            {
                throw new KeyNotFoundException($"Laporan insiden dengan ID {request.IncidentReportId} tidak ditemukan.");
            }

            if (await _uow.InvestigationRecords.AnyAsync(x => x.IncidentReportId == incident.IncidentReportId && x.Status == "Draft", cancellationToken))
            {
                throw new InvalidOperationException("Insiden ini masih punya pemeriksaan yang belum selesai. Catat temuannya lebih dulu.");
            }

            // VR-EMP-04: Tim pemeriksa BAP minimal 2 orang dan independen. PLAN-REPAIR-051 M12: dipilih dari data pegawai, karena
            // gelar bertanda koma ("S.Psi., M.M.") membuat satu nama terhitung tiga orang.
            var investigatorIds = request.InvestigatorEmployeeIds.Where(x => x != Guid.Empty).Distinct().ToList();
            if (investigatorIds.Contains(incident.EmployeeId))
            {
                throw new InvalidOperationException("Pegawai yang diperiksa tidak boleh menjadi pemeriksa.");
            }

            var investigatorNames = await _uow.Employees
                .Where(x => investigatorIds.Contains(x.Id))
                .OrderBy(x => x.FullName)
                .Select(x => x.FullName)
                .ToListAsync(cancellationToken);
            if (investigatorNames.Count != investigatorIds.Count)
            {
                throw new KeyNotFoundException("Sebagian pemeriksa tidak ditemukan di data pegawai. Pilih kembali dari daftar.");
            }

            investigatorNames.AddRange((request.InvestigatorNames ?? string.Empty)
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Where(x => !investigatorNames.Contains(x, StringComparer.OrdinalIgnoreCase)));
            if (investigatorNames.Count < 2)
            {
                throw new InvalidOperationException("Tim pemeriksa minimal 2 orang yang berbeda sesuai aturan VR-EMP-04.");
            }

            var actorUserId = await ResolveActorUserIdAsync(actorEmail, cancellationToken);

            // Nomor urut tahunan dari provider bersama, bukan angka acak (QBE-CODE-003). Bentuk: BAP-HRD-2026-0001
            var bapNumber = await _numberAllocator.AllocateAsync(new NumberAllocationRequest(
                SequenceKey: EmployeeRelationNumberSeries.Keys.InvestigationBap,
                Prefix: EmployeeRelationNumberSeries.Prefixes.InvestigationBap,
                ResetPolicy: EmployeeRelationNumberSeries.ResetPolicies.InvestigationBap,
                SequenceDigits: EmployeeRelationNumberSeries.SequenceDigits,
                ActorUserId: actorUserId,
                Instant: DateTimeOffset.UtcNow), cancellationToken);

            var entity = new HrdDisciplinaryInvestigationRecord
            {
                InvestigationId = Guid.NewGuid(),
                IncidentReportId = request.IncidentReportId,
                BapNumber = bapNumber,
                HearingDate = EmployeeRelationDates.Utc(request.HearingDate),
                InvestigatorNames = string.Join("; ", investigatorNames),
                WitnessStatements = request.WitnessStatements?.Trim(),
                EvidenceDocumentUrls = request.EvidenceDocumentUrls?.Trim(),
                InvestigationFindings = "Dalam proses pemeriksaan.",
                RecommendedAction = "PendingFindings",
                Status = "Draft",
                CreateBy = actorUserId,
                CreateDateTime = DateTime.UtcNow
            };

            incident.Status = "Investigating";
            incident.UpdateBy = actorUserId;
            incident.UpdateDateTime = DateTime.UtcNow;

            await _uow.AddInvestigationRecordAsync(entity, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            return MapToDto(entity);
        }

        public async Task<InvestigationRecordResponseDto> RecordFindingsAsync(Guid investigationId, RecordBapFindingsRequestDto request, string actorEmail, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var record = await _uow.InvestigationRecords
                .Include(x => x.IncidentReport)
                .FirstOrDefaultAsync(x => x.InvestigationId == investigationId, cancellationToken);

            if (record == null)
            {
                throw new KeyNotFoundException($"Berkas BAP dengan ID {investigationId} tidak ditemukan.");
            }

            // PLAN-REPAIR-051 M10: BAP yang sudah disahkan terkunci, dan rekomendasinya dari pilihan yang dikenal.
            if (!string.Equals(record.Status, "Draft", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException($"BAP {record.BapNumber} sudah disahkan dan tidak dapat diubah.");
            }

            var recommendedAction = RecommendedActions.FirstOrDefault(x => string.Equals(x, request.RecommendedAction?.Trim(), StringComparison.OrdinalIgnoreCase));
            if (recommendedAction == null)
            {
                throw new InvalidOperationException("Rekomendasi tindak lanjut tidak dikenal. Pilih salah satu dari daftar.");
            }

            var actorUserId = await ResolveActorUserIdAsync(actorEmail, cancellationToken);

            // VR-EMP-05: BAP tidak dapat disahkan jika employee_defense_statement kosong
            if (string.IsNullOrWhiteSpace(request.EmployeeDefense) || request.EmployeeDefense.Trim().Length < 10)
            {
                throw new InvalidOperationException("Berita Acara Pemeriksaan wajib memuat lembar pembelaan tertulis pegawai terperiksa sesuai aturan VR-EMP-05.");
            }

            record.EmployeeDefenseStatement = request.EmployeeDefense.Trim();
            record.InvestigationFindings = request.Findings.Trim();
            record.RecommendedAction = recommendedAction;
            record.Status = "ApprovedByHrDirector";
            record.UpdateBy = actorUserId;
            record.UpdateDateTime = DateTime.UtcNow;

            if (record.IncidentReport != null)
            {
                record.IncidentReport.Status = recommendedAction == "Coaching" ? "ResolvedNoSanction" : "SanctionRecommended";
                record.IncidentReport.UpdateBy = actorUserId;
                record.IncidentReport.UpdateDateTime = DateTime.UtcNow;
            }

            await _uow.SaveChangesAsync(cancellationToken);
            return MapToDto(record);
        }

        public async Task<InvestigationRecordResponseDto?> GetInvestigationByIdAsync(Guid investigationId, CancellationToken cancellationToken = default)
        {
            var record = await _uow.InvestigationRecords
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.InvestigationId == investigationId, cancellationToken);

            return record == null ? null : MapToDto(record);
        }

        private static InvestigationRecordResponseDto MapToDto(HrdDisciplinaryInvestigationRecord entity)
        {
            return new InvestigationRecordResponseDto
            {
                InvestigationId = entity.InvestigationId,
                IncidentReportId = entity.IncidentReportId,
                BapNumber = entity.BapNumber,
                HearingDate = entity.HearingDate,
                InvestigatorNames = entity.InvestigatorNames,
                WitnessStatements = entity.WitnessStatements,
                EvidenceDocumentUrls = entity.EvidenceDocumentUrls,
                EmployeeDefense = entity.EmployeeDefenseStatement,
                Findings = entity.InvestigationFindings,
                RecommendedAction = entity.RecommendedAction,
                Status = entity.Status,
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

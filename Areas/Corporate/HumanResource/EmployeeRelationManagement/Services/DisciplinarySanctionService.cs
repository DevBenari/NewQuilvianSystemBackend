using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services
{
    public class DisciplinarySanctionService : IDisciplinarySanctionService
    {
        private readonly IEmployeeRelationUnitOfWork _uow;
        /// <summary>7 hari kerja sejak terbit, diberi kelonggaran menjadi 10 hari kalender (VR-EMP-10).</summary>
        public const int AppealWindowDays = 10;
        private static readonly string[] SanctionLevels = { "VerbalWarning", "SP1", "SP2", "SP3" };

        private readonly NumberSeriesAllocator _numberAllocator;
        private readonly IEmployeeRelationNotifier _notifier;

        public DisciplinarySanctionService(IEmployeeRelationUnitOfWork uow, NumberSeriesAllocator numberAllocator, IEmployeeRelationNotifier notifier)
        {
            _uow = uow ?? throw new ArgumentNullException(nameof(uow));
            _numberAllocator = numberAllocator ?? throw new ArgumentNullException(nameof(numberAllocator));
            _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
        }

        public async Task<SanctionResponseDto> IssueSanctionAsync(IssueSanctionRequestDto request, string actorEmail, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            // PLAN-REPAIR-018 M3: pegawai wajib ada. Sebelumnya SP untuk ID pegawai yang tidak ada ikut tersimpan.
            var employee = await _uow.Employees
                .Where(x => x.Id == request.EmployeeId)
                .Select(x => new { x.WorkforceProfileId })
                .FirstOrDefaultAsync(cancellationToken);
            if (employee == null)
            {
                throw new KeyNotFoundException("Pegawai yang dipilih tidak ditemukan. Muat ulang halaman lalu pilih pegawai kembali.");
            }

            // PLAN-REPAIR-051 M12
            if (!SanctionLevels.Contains(request.SanctionLevel?.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Tingkat sanksi tidak dikenal.");
            }

            var actorUserId = await ResolveActorUserIdAsync(actorEmail, cancellationToken);
            if (await _uow.FindWorkforceProfileIdByUserAsync(actorUserId, cancellationToken) == employee.WorkforceProfileId)
            {
                throw new InvalidOperationException("Anda tidak dapat menerbitkan surat peringatan untuk diri sendiri.");
            }

            var issuedDate = EmployeeRelationDates.Utc(request.IssuedDate);

            var hasInvestigation = request.InvestigationId.HasValue && request.InvestigationId.Value != Guid.Empty;

            // PLAN-REPAIR-018 M3: SP tanpa BAP hanya sah dengan persetujuan Direktur (aturan yang sama dengan layar).
            if (!hasInvestigation && !request.IsDirectorApprovedBypass)
            {
                throw new InvalidOperationException("SP tanpa Berita Acara Pemeriksaan (BAP) hanya dapat diterbitkan dengan persetujuan Direktur. Pilih insiden dan BAP-nya, atau tandai persetujuan Direktur.");
            }

            // Jika ada investigationId, validasi Just Culture classification
            if (hasInvestigation)
            {
                var investigation = await _uow.InvestigationRecords
                    .Include(x => x.IncidentReport)
                    .FirstOrDefaultAsync(x => x.InvestigationId == request.InvestigationId!.Value, cancellationToken);

                // PLAN-REPAIR-018 M3: BAP wajib ada dan milik pegawai yang sama (sebelumnya BAP acak baru gagal di FK).
                if (investigation == null)
                {
                    throw new KeyNotFoundException("BAP yang dipilih tidak ditemukan. Muat ulang halaman lalu pilih insiden dan BAP kembali.");
                }

                if (investigation.IncidentReport != null && investigation.IncidentReport.EmployeeId != request.EmployeeId)
                {
                    throw new InvalidOperationException("BAP yang dipilih milik pegawai lain. Pilih BAP dari insiden pegawai yang akan diberi SP.");
                }

                if (string.Equals(investigation.Status, "Draft", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException($"Pemeriksaan {investigation.BapNumber} belum selesai. Catat temuan dan pembelaan pegawai lebih dulu.");
                }

                // VR-EMP-03: Dilarang menerbitkan sanksi SP jika just_culture_classification == "HumanError"
                if (investigation?.IncidentReport != null &&
                    string.Equals(investigation.IncidentReport.JustCultureClassification, "HumanError", StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Prinsip Just Culture: Insiden kategori Human Error murni dialihkan ke pembinaan/diklat Sub-16, dilarang diterbitkan sanksi SP sesuai aturan VR-EMP-03.");
                }
            }

            // Hitung masa berlaku
            DateTime validUntil;
            if (string.Equals(request.SanctionLevel, "VerbalWarning", StringComparison.OrdinalIgnoreCase))
            {
                // VR-EMP-07: Masa berlaku Teguran Lisan maksimal 90 hari kalender (3 bulan)
                validUntil = issuedDate.AddMonths(3);
            }
            else
            {
                // VR-EMP-06: Masa berlaku SP 1, 2, 3 wajib tepat 6 bulan kalender (PP 35/2021)
                validUntil = issuedDate.AddMonths(6);
            }

            // Ambil riwayat sanksi aktif
            var activeSanctions = await _uow.Sanctions
                .Where(x => x.EmployeeId == request.EmployeeId && x.Status == "Active" && x.ValidUntil > DateTime.UtcNow)
                .ToListAsync(cancellationToken);

            // VR-EMP-08: SP 2 mensyaratkan adanya SP 1 aktif, kecuali bypass pelanggaran berat
            if (string.Equals(request.SanctionLevel, "SP2", StringComparison.OrdinalIgnoreCase))
            {
                var hasActiveSp1 = activeSanctions.Any(x => string.Equals(x.SanctionLevel, "SP1", StringComparison.OrdinalIgnoreCase));
                if (!hasActiveSp1 && !request.IsDirectorApprovedBypass)
                {
                    throw new InvalidOperationException("Penerbitan SP 2 mensyaratkan adanya SP 1 yang masih aktif sesuai aturan VR-EMP-08, kecuali disetujui sebagai pelanggaran berat mendesak.");
                }
            }

            // VR-EMP-09: Direct SP 3 bypass wajib melalui persetujuan Direktur SDM
            if (string.Equals(request.SanctionLevel, "SP3", StringComparison.OrdinalIgnoreCase))
            {
                var hasActiveSp2 = activeSanctions.Any(x => string.Equals(x.SanctionLevel, "SP2", StringComparison.OrdinalIgnoreCase));
                if (!hasActiveSp2 && !request.IsDirectorApprovedBypass)
                {
                    throw new InvalidOperationException("Penerbitan langsung SP 3 tanpa SP 2 aktif wajib melalui persetujuan Direktur SDM dengan bukti pelanggaran berat sesuai aturan VR-EMP-09.");
                }
            }

            // Satu register SP per bulan untuk seluruh tingkat; bagian acak diganti nomor urut (QBE-CODE-003). Bentuk surat tetap: SP1/HRD/11/2026/0001
            var allocatedSanction = await _numberAllocator.AllocateAsync(new NumberAllocationRequest(
                SequenceKey: EmployeeRelationNumberSeries.Keys.Sanction,
                Prefix: EmployeeRelationNumberSeries.Prefixes.Sanction,
                ResetPolicy: EmployeeRelationNumberSeries.ResetPolicies.Sanction,
                SequenceDigits: EmployeeRelationNumberSeries.SequenceDigits,
                ActorUserId: actorUserId,
                Instant: DateTimeOffset.UtcNow), cancellationToken);
            // PLAN-REPAIR-018 A6: Teguran Lisan bernomor "TL/HRD/…" (sebelumnya "VerbalWarning/HRD/…"); SP 1–3 tetap "SP1/HRD/…".
            var numberPrefix = string.Equals(request.SanctionLevel, "VerbalWarning", StringComparison.OrdinalIgnoreCase) ? "TL" : request.SanctionLevel.Trim();
            var sanctionNumber = $"{numberPrefix}/HRD/{DateTime.UtcNow:MM/yyyy}/{EmployeeRelationNumberSeries.TrailingSequence(allocatedSanction)}";

            var entity = new HrdDisciplinarySanction
            {
                SanctionId = Guid.NewGuid(),
                InvestigationId = hasInvestigation ? request.InvestigationId : null,
                EmployeeId = request.EmployeeId,
                SanctionNumber = sanctionNumber,
                SanctionLevel = request.SanctionLevel.Trim(),
                IssuedDate = issuedDate,
                ValidUntil = validUntil,
                ViolationDescription = request.ViolationDescription.Trim(),
                Status = "Active",
                IsAppealed = false,
                CreateBy = actorUserId,
                CreateDateTime = DateTime.UtcNow
            };

            await _uow.AddSanctionAsync(entity, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            await _notifier.NotifyEmployeeAsync(entity.EmployeeId, new HrdNotificationRequest(
                Title: $"Surat {entity.SanctionNumber} diterbitkan untuk Anda",
                Body: $"Baca isinya di halaman Pengaduan, tab Surat Peringatan Saya. Bila keberatan, ajukan banding paling lambat {entity.IssuedDate.AddDays(AppealWindowDays):dd-MM-yyyy}.",
                Category: HrdNotificationCategories.Discipline,
                Priority: HrdNotificationPriorities.High,
                DeepLinkUrl: EmployeeRelationNotifier.SelfServiceRoute,
                SourceModule: "Hrd.EmployeeRelation.Sanction",
                ReferenceType: nameof(HrdDisciplinarySanction),
                ReferenceId: entity.SanctionId,
                DedupKey: $"SP-ISSUED|{entity.SanctionId:N}"), cancellationToken);

            return (await WithIssuerAsync(new[] { entity }, cancellationToken))[0];
        }

        public async Task<List<SanctionResponseDto>> GetSanctionsByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
        {
            var sanctions = await _uow.Sanctions
                .AsNoTracking()
                .Where(x => x.EmployeeId == employeeId)
                .OrderByDescending(x => x.IssuedDate)
                .ToListAsync(cancellationToken);

            return await WithIssuerAsync(sanctions, cancellationToken);
        }

        private async Task<List<SanctionResponseDto>> WithIssuerAsync(IReadOnlyCollection<HrdDisciplinarySanction> sanctions, CancellationToken cancellationToken)
        {
            var names = await _uow.GetUserDisplayNamesAsync(sanctions.Select(x => x.CreateBy), cancellationToken);
            return sanctions.Select(x =>
            {
                var dto = MapToDto(x);
                dto.IssuedByName = names.GetValueOrDefault(x.CreateBy);
                return dto;
            }).ToList();
        }

        // PLAN-REPAIR-051 M11: surat peringatan milik sendiri. Pegawai lain tidak pernah terbaca lewat jalur ini.
        private async Task<Guid> ResolveOwnEmployeeIdAsync(GrievanceComplainantIdentity identity, CancellationToken cancellationToken)
        {
            if (identity.EmployeeId is { } employeeId && employeeId != Guid.Empty) return employeeId;
            return await _uow.Employees.Where(x => x.WorkforceProfileId == identity.WorkforceProfileId).Select(x => x.Id).FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<List<SanctionResponseDto>> GetOwnSanctionsAsync(GrievanceComplainantIdentity identity, CancellationToken cancellationToken = default)
        {
            var employeeId = await ResolveOwnEmployeeIdAsync(identity, cancellationToken);
            return employeeId == Guid.Empty ? new List<SanctionResponseDto>() : await GetSanctionsByEmployeeIdAsync(employeeId, cancellationToken);
        }

        public async Task<SanctionAppealResponseDto> AppealOwnSanctionAsync(Guid sanctionId, AppealSanctionRequestDto request, GrievanceComplainantIdentity identity, string actorEmail, CancellationToken cancellationToken = default)
        {
            var employeeId = await ResolveOwnEmployeeIdAsync(identity, cancellationToken);
            if (employeeId == Guid.Empty || !await _uow.Sanctions.AnyAsync(x => x.SanctionId == sanctionId && x.EmployeeId == employeeId, cancellationToken))
            {
                throw new KeyNotFoundException("Surat peringatan tidak ditemukan.");
            }

            return await AppealSanctionAsync(sanctionId, request, actorEmail, cancellationToken);
        }

        public async Task<SanctionResponseDto> DecideAppealAsync(Guid sanctionId, DecideSanctionAppealRequestDto request, string actorEmail, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var sanction = await _uow.Sanctions.FirstOrDefaultAsync(x => x.SanctionId == sanctionId, cancellationToken)
                ?? throw new KeyNotFoundException("Surat peringatan tidak ditemukan.");
            if (!sanction.IsAppealed)
            {
                throw new InvalidOperationException("Surat ini tidak sedang dibanding.");
            }

            if (!string.IsNullOrWhiteSpace(sanction.AppealResolution))
            {
                throw new InvalidOperationException("Banding surat ini sudah diputus.");
            }

            var actorUserId = await ResolveActorUserIdAsync(actorEmail, cancellationToken);
            if (sanction.CreateBy != Guid.Empty && sanction.CreateBy == actorUserId)
            {
                throw new InvalidOperationException("Penerbit surat tidak dapat memutus bandingnya sendiri.");
            }

            var actorProfileId = await _uow.FindWorkforceProfileIdByUserAsync(actorUserId, cancellationToken);
            if (actorProfileId.HasValue && await _uow.Employees.AnyAsync(x => x.Id == sanction.EmployeeId && x.WorkforceProfileId == actorProfileId.Value, cancellationToken))
            {
                throw new InvalidOperationException("Anda tidak dapat memutus banding atas surat peringatan Anda sendiri.");
            }

            var deciderName = (await _uow.GetUserDisplayNamesAsync(new[] { actorUserId }, cancellationToken)).GetValueOrDefault(actorUserId);
            var decidedBy = string.IsNullOrWhiteSpace(deciderName) ? string.Empty : $" oleh {deciderName}";
            sanction.AppealResolution = $"{(request.IsAccepted ? "Banding diterima" : "Banding ditolak")}{decidedBy}: {request.Resolution.Trim()}";
            if (request.IsAccepted) sanction.Status = "RevokedOnAppeal";
            sanction.UpdateBy = actorUserId;
            sanction.UpdateDateTime = DateTime.UtcNow;
            await _uow.SaveChangesAsync(cancellationToken);

            await _notifier.NotifyEmployeeAsync(sanction.EmployeeId, new HrdNotificationRequest(
                Title: request.IsAccepted ? $"Banding {sanction.SanctionNumber} diterima" : $"Banding {sanction.SanctionNumber} ditolak",
                Body: request.IsAccepted ? "Surat peringatan dicabut. Baca alasannya di tab Surat Peringatan Saya." : "Surat peringatan tetap berlaku. Baca alasannya di tab Surat Peringatan Saya.",
                Category: HrdNotificationCategories.Discipline,
                Priority: HrdNotificationPriorities.High,
                DeepLinkUrl: EmployeeRelationNotifier.SelfServiceRoute,
                SourceModule: "Hrd.EmployeeRelation.Sanction",
                ReferenceType: nameof(HrdDisciplinarySanction),
                ReferenceId: sanction.SanctionId,
                DedupKey: $"SP-APPEAL-DECIDED|{sanction.SanctionId:N}"), cancellationToken);

            return (await WithIssuerAsync(new[] { sanction }, cancellationToken))[0];
        }

        public async Task<SanctionAppealResponseDto> AppealSanctionAsync(Guid sanctionId, AppealSanctionRequestDto request, string actorEmail, CancellationToken cancellationToken = default)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            var sanction = await _uow.Sanctions.FirstOrDefaultAsync(x => x.SanctionId == sanctionId, cancellationToken);
            if (sanction == null)
            {
                throw new KeyNotFoundException($"Surat sanksi dengan ID {sanctionId} tidak ditemukan.");
            }

            if (sanction.IsAppealed)
            {
                throw new InvalidOperationException("Surat ini sudah pernah dibanding.");
            }

            if (!string.Equals(sanction.Status, "Active", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Hanya surat yang masih berlaku yang dapat dibanding.");
            }

            // VR-EMP-10: Pengajuan banding atas sanksi SP dibatasi maksimal 7 hari kerja sejak IssuedDate
            var daysSinceIssued = (DateTime.UtcNow.Date - sanction.IssuedDate.Date).TotalDays;
            if (daysSinceIssued > AppealWindowDays) // Memberikan toleransi hari kerja (7 hari kerja ~ 9-10 hari kalender)
            {
                throw new InvalidOperationException("Batas waktu pengajuan sanggah banding sanksi disiplin telah kedaluwarsa (maksimal 7 hari kerja) sesuai aturan VR-EMP-10.");
            }

            sanction.IsAppealed = true;
            sanction.AppealStatement = request.AppealStatement.Trim();
            sanction.AppealEvidenceUrls = request.SupportingEvidenceUrls?.Trim();
            sanction.AppealedAt = DateTime.UtcNow;
            sanction.UpdateBy = await ResolveActorUserIdAsync(actorEmail, cancellationToken);
            sanction.UpdateDateTime = DateTime.UtcNow;

            await _uow.SaveChangesAsync(cancellationToken);

            await _notifier.NotifyPermissionHoldersAsync("EmployeeDisciplinary", "DecideAppeal", new HrdNotificationRequest(
                Title: $"Banding {sanction.SanctionNumber} menunggu putusan",
                Body: "Pegawai mengajukan banding atas surat peringatannya. Baca alasannya lalu putuskan di Tindak Disiplin.",
                Category: HrdNotificationCategories.Discipline,
                Priority: HrdNotificationPriorities.High,
                DeepLinkUrl: EmployeeRelationNotifier.SanctionRoute,
                SourceModule: "Hrd.EmployeeRelation.Sanction",
                ReferenceType: nameof(HrdDisciplinarySanction),
                ReferenceId: sanction.SanctionId,
                DedupKey: $"SP-APPEALED|{sanction.SanctionId:N}"), cancellationToken);

            return new SanctionAppealResponseDto
            {
                SanctionId = sanction.SanctionId,
                SanctionNumber = sanction.SanctionNumber,
                IsAppealed = true,
                AppealedAt = sanction.AppealedAt.Value,
                Status = sanction.Status,
                Message = "Banding tersimpan dan diteruskan untuk diputus."
            };
        }

        private static SanctionResponseDto MapToDto(HrdDisciplinarySanction entity)
        {
            return new SanctionResponseDto
            {
                SanctionId = entity.SanctionId,
                InvestigationId = entity.InvestigationId,
                EmployeeId = entity.EmployeeId,
                SanctionNumber = entity.SanctionNumber,
                SanctionLevel = entity.SanctionLevel,
                IssuedDate = entity.IssuedDate,
                ValidUntil = entity.ValidUntil,
                ViolationDescription = entity.ViolationDescription,
                Status = entity.Status,
                IsAppealed = entity.IsAppealed,
                AppealStatement = entity.AppealStatement,
                AppealEvidenceUrls = entity.AppealEvidenceUrls,
                AppealedAt = entity.AppealedAt,
                AppealResolution = entity.AppealResolution,
                AppealDeadline = entity.IssuedDate.Date.AddDays(AppealWindowDays),
                CanAppeal = !entity.IsAppealed && entity.Status == "Active" && (DateTime.UtcNow.Date - entity.IssuedDate.Date).TotalDays <= AppealWindowDays,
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

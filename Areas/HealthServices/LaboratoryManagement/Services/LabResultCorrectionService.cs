using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Pengajuan koreksi ganti nilai sesudah rilis (<c>BE-LAB-126</c>, <c>S6-1</c>; <c>LAB-API-v1</c> <c>r55</c> 50.2, 50.4,
    /// 50.6; <c>02-backend-architecture.md</c> 38.5): <b>ajukan</b>, <b>tarik</b>, daftar <i>Koreksi Menunggu</i>, rincian,
    /// riwayat per pesanan, dan ringkasan <c>correction</c> pada respons hasil. Setujui dan tolak menyusul di
    /// <c>BE-LAB-127</c>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Disiplin selalu diturunkan dari sasaran</b> (pesanan pemeriksaan atau laporan PA), tidak pernah dari body:
    /// aktivasi (<c>VAL-205</c>), kode klinis <c>LAB-VAL-*</c> (<c>VAL-211</c>), dan kolom <c>Discipline</c> pengajuan
    /// memakai disiplin itu.
    /// </para>
    /// <para>
    /// <b>Kolom sensitif</b> (<c>ProposedContentSnapshot</c>, <c>ReasonNote</c>, <c>DecisionNote</c>,
    /// <c>SelfApprovalExceptionNote</c>) hanya dibaca rincian dan riwayat per pesanan — tidak oleh daftar, tidak masuk log
    /// audit, dan tidak masuk pesan <c>403</c>/<c>409</c> (38.11).
    /// </para>
    /// <para>
    /// <b>Konkurensi ajukan</b>: token <c>Version</c> sasaran dibandingkan dengan <c>expectedResultVersion</c>; balapan dua
    /// pengajuan ditangkap index unik tersaring <i>satu pengajuan terbuka per hasil</i> (<c>INV-103</c>) → <c>409</c>
    /// <c>VAL-207</c>. Tarik dijaga token <c>Version</c> pengajuan.
    /// </para>
    /// </remarks>
    public class LabResultCorrectionService
    {
        public const int MaxNoteLength = 500;
        public const int MinPageSize = 1;
        public const int MaxPageSize = 100;
        public const int DefaultPageSize = 20;

        public const string ActionApprove = "Approve";
        public const string ActionReject = "Reject";
        public const string ActionWithdraw = "Withdraw";

        public const string CodeNotActivated = "CorrectionNotActivated";   // VAL-205
        public const string CodeNotReleased = "ResultNotReleased";         // VAL-206
        public const string CodeAlreadyOpen = "CorrectionAlreadyOpen";     // VAL-207
        public const string CodeAlreadyDecided = "CorrectionAlreadyDecided"; // VAL-214
        public const string CodeStale = "StaleVersion";                    // VAL-217

        // Bunyi pesan LAB-VAL-v1 r26 28.1.
        public const string NotReleasedMessage = "Hasil ini belum dirilis. Perbaiki lewat Kembalikan ke analis.";              // VAL-206
        public const string AlreadyOpenMessage = "Hasil ini sudah punya pengajuan koreksi yang belum diputuskan.";            // VAL-207
        public const string ReasonRequiredMessage = "Pilih alasan koreksi dari daftar.";                                       // VAL-208
        public const string ReasonNoteRequiredMessage = "Alasan ini wajib disertai keterangan.";                               // VAL-208
        public const string ReasonNoteTooLongMessage = "Keterangan alasan paling panjang 500 karakter.";                       // VAL-208
        public const string TargetNotExactlyOneMessage = "Pilih tepat satu hasil yang dikoreksi: pemeriksaan atau laporan Patologi Anatomi."; // VAL-209
        public const string SameContentMessage = "Isi usulan sama dengan hasil yang berlaku. Tidak ada yang dikoreksi.";      // VAL-210
        public const string AlreadyDecidedMessage = "Pengajuan koreksi ini sudah diputuskan.";                                  // VAL-214
        public const string OnlyProposerWithdrawsMessage = "Hanya pengaju yang dapat menarik pengajuan ini.";                  // VAL-216
        public const string StaleMessage = "Data ini baru saja berubah. Muat ulang lalu coba lagi.";                            // VAL-217
        public const string WithdrawNoteTooLongMessage = "Catatan penarikan paling panjang 500 karakter.";
        public const string ProposedRangeMessage = "Rentang tanggal pengajuan tidak sah.";                                      // VAL-222
        public const string UnknownStatusMessage = "Status pengajuan koreksi tidak dikenal.";                                   // VAL-222
        public const string UnknownDisciplineMessage = "Disiplin itu tidak dikenal.";                                           // VAL-222
        public const string PageSizeMessage = "Ukuran halaman harus 1 sampai 100.";                                             // VAL-222
        public const string NoSubmitPermissionMessage = "Anda tidak memiliki izin mengajukan koreksi hasil.";
        public const string PathologySelfApprovalMessage = "Pengaju tidak dapat menyetujui sendiri pada Patologi Anatomi.";

        public static string NotActivatedMessage(LabDiscipline discipline) =>
            $"Koreksi hasil {LabFilterMetadataFactory.LabelDisiplin(discipline)} belum diaktifkan. Ikuti prosedur koreksi manual Laboratorium."; // VAL-205

        private const string LogCategory = "HealthServices.LaboratoryManagement";

        private static readonly LabDiscipline[] CorrectableDisciplines =
        {
            LabDiscipline.ClinicalPathology,
            LabDiscipline.AnatomicalPathology,
            LabDiscipline.Microbiology
        };

        private readonly ApplicationDbContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LoggerService _loggerService;
        private readonly LabResultContentCodec _codec;
        private readonly LabResultCorrectionSettingService _settingService;
        private readonly LabClinicalPrivilegeResolver _privilegeResolver;

        public LabResultCorrectionService(
            ApplicationDbContext dbContext,
            IHttpContextAccessor httpContextAccessor,
            LoggerService loggerService,
            LabResultContentCodec codec,
            LabResultCorrectionSettingService settingService,
            LabClinicalPrivilegeResolver privilegeResolver)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
            _loggerService = loggerService;
            _codec = codec;
            _settingService = settingService;
            _privilegeResolver = privilegeResolver;
        }

        // =================================================================
        // Metadata
        // =================================================================

        /// <summary>Pilihan penyaring beserta alasan koreksi dan alasan pengecualian empat mata yang aktif.</summary>
        public async Task<LabResultCorrectionFilterMetadataResponse> GetFilterMetadataAsync(
            CancellationToken cancellationToken = default)
        {
            var reasons = await _dbContext.LabResultCorrectionReasons
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.ReasonName)
                .Select(x => new LabResultCorrectionReasonOption
                {
                    Id = x.Id,
                    Code = x.ReasonCode,
                    Name = x.ReasonName,
                    RequiresNote = x.RequiresNote
                })
                .ToListAsync(cancellationToken);

            var exceptionReasons = await _dbContext.LabFourEyesExceptionReasons
                .AsNoTracking()
                .Where(x => x.IsActive && !x.IsDelete)
                .OrderBy(x => x.SortOrder).ThenBy(x => x.ReasonName)
                .Select(x => new LabResultCorrectionReasonOption
                {
                    Id = x.Id,
                    Code = x.ReasonCode,
                    Name = x.ReasonName,
                    RequiresNote = x.RequiresNote
                })
                .ToListAsync(cancellationToken);

            return new LabResultCorrectionFilterMetadataResponse
            {
                Disciplines = CorrectableDisciplines
                    .OrderBy(x => (int)x)
                    .Select(x => new LabEnumOptionResponse
                    {
                        Value = (int)x,
                        Name = x.ToString(),
                        Label = LabFilterMetadataFactory.LabelDisiplin(x)
                    })
                    .ToList(),
                Statuses = new()
                {
                    new() { Value = "Submitted", Label = "Menunggu keputusan" },
                    new() { Value = "Approved", Label = "Disetujui" },
                    new() { Value = "Rejected", Label = "Ditolak" },
                    new() { Value = "Withdrawn", Label = "Ditarik" },
                    new() { Value = "All", Label = "Semua" }
                },
                DefaultStatus = "Submitted",
                SortOptions = new()
                {
                    new() { Value = "proposedAt", Label = "Saat diajukan" },
                    new() { Value = "orderNumber", Label = "Nomor order" }
                },
                SortDirections = new() { "asc", "desc" },
                PageSizeOptions = new() { 10, 20, 50, 100 },
                ReasonOptions = reasons,
                ExceptionReasonOptions = exceptionReasons,
                QueryParameters = new()
                {
                    new() { Name = "discipline", Type = "enum", Description = "1 Patologi Klinik, 2 Patologi Anatomi, 3 Mikrobiologi. Kosong = ketiganya.", Example = "1" },
                    new() { Name = "status", Type = "string", Description = "Submitted (bawaan), Approved, Rejected, Withdrawn, atau All.", Example = "Submitted" },
                    new() { Name = "search", Type = "string", Description = "Nomor order, nomor RM, atau nama pasien.", Example = "LAB-RSMMC-000041" },
                    new() { Name = "proposedFrom", Type = "datetime", Description = "Diajukan sejak saat ini (UTC).", Example = "2026-12-01T00:00:00Z" },
                    new() { Name = "proposedTo", Type = "datetime", Description = "Diajukan sampai saat ini (UTC); tidak boleh sebelum proposedFrom.", Example = "2026-12-31T23:59:59Z" },
                    new() { Name = "sortBy", Type = "string", Description = "proposedAt (bawaan) atau orderNumber.", Example = "proposedAt" },
                    new() { Name = "sortDirection", Type = "string", Description = "asc (bawaan — paling lama menunggu di atas) atau desc.", Example = "asc" },
                    new() { Name = "page", Type = "integer", Description = "Halaman, mulai 1. pageNumber diterima sebagai nama lain.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "1..100; bawaan 20.", Example = "20" }
                }
            };
        }

        // =================================================================
        // Daftar Koreksi Menunggu
        // =================================================================

        /// <summary>
        /// Daftar berhalaman; bawaan <c>Submitted</c>, paling lama diajukan di atas. <b>Tanpa</b> isi hasil maupun catatan —
        /// kolom sensitif tidak ikut dibaca dari database (38.11). Dibaca semua pemegang <c>LabResultCorrection : Read</c>
        /// (38.10 butir 10).
        /// </summary>
        /// <exception cref="LabResultCorrectionValidationException">Penyaring tidak sah — <c>422</c> (<c>VAL-222</c>).</exception>
        public async Task<PagedResult<LabResultCorrectionListItemResponse>> ReadQueueAsync(
            LabResultCorrectionPagedQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            if (query.Discipline.HasValue && !CorrectableDisciplines.Contains(query.Discipline.Value))
                throw new LabResultCorrectionValidationException(UnknownDisciplineMessage);

            var status = ParseStatus(query.Status);

            if (query.PageSize is int ukuran && (ukuran < MinPageSize || ukuran > MaxPageSize))
                throw new LabResultCorrectionValidationException(PageSizeMessage);

            DateTime? from = query.ProposedFrom.HasValue ? AppDateTimeHelper.ToUtc(query.ProposedFrom.Value) : null;
            DateTime? to = query.ProposedTo.HasValue ? AppDateTimeHelper.ToUtc(query.ProposedTo.Value) : null;

            if (from.HasValue && to.HasValue && from.Value > to.Value)
                throw new LabResultCorrectionValidationException(ProposedRangeMessage);

            var page = query.Page ?? query.PageNumber ?? 1;
            if (page < 1) page = 1;
            var pageSize = query.PageSize ?? DefaultPageSize;

            var source = _dbContext.LabResultCorrectionRequests.AsNoTracking().Where(x => !x.IsDelete);

            if (query.Discipline.HasValue)
                source = source.Where(x => x.Discipline == query.Discipline.Value);

            if (status.HasValue)
                source = source.Where(x => x.RequestStatus == status.Value);

            if (from.HasValue)
                source = source.Where(x => x.ProposedAt >= from.Value);

            if (to.HasValue)
                source = source.Where(x => x.ProposedAt <= to.Value);

            var kata = query.Search?.Trim().ToLower();
            if (!string.IsNullOrEmpty(kata))
            {
                source = source.Where(x =>
                    x.LabOrder!.OrderNumber.ToLower().Contains(kata) ||
                    (x.LabOrder.Encounter != null && x.LabOrder.Encounter.Patient != null &&
                     (x.LabOrder.Encounter.Patient.FullName.ToLower().Contains(kata) ||
                      x.LabOrder.Encounter.Patient.MedicalRecordNumber.ToLower().Contains(kata))));
            }

            var desc = string.Equals(query.SortDirection?.Trim(), "desc", StringComparison.OrdinalIgnoreCase);
            var byOrderNumber = string.Equals(query.SortBy?.Trim(), "orderNumber", StringComparison.OrdinalIgnoreCase);

            IOrderedQueryable<LabResultCorrectionRequest> ordered = byOrderNumber
                ? (desc ? source.OrderByDescending(x => x.LabOrder!.OrderNumber) : source.OrderBy(x => x.LabOrder!.OrderNumber))
                : (desc ? source.OrderByDescending(x => x.ProposedAt) : source.OrderBy(x => x.ProposedAt));
            ordered = ordered.ThenBy(x => x.Id);

            var total = await source.CountAsync(cancellationToken);

            var rows = await ProjectList(ordered.Skip((page - 1) * pageSize).Take(pageSize))
                .ToListAsync(cancellationToken);

            var now = DateTime.UtcNow;

            return new PagedResult<LabResultCorrectionListItemResponse>
            {
                PageNumber = page,
                PageSize = pageSize,
                TotalData = total,
                TotalPage = (int)Math.Ceiling(total / (double)pageSize),
                Items = rows.Select(r => FillListItem(new LabResultCorrectionListItemResponse(), r, now)).ToList()
            };
        }

        // =================================================================
        // Rincian
        // =================================================================

        /// <summary>Rincian satu pengajuan beserta isi berlaku, isi usulan, dan tombol yang boleh; <c>404</c> bila tidak ada.</summary>
        /// <param name="id">Id pengajuan.</param>
        /// <param name="access">Izin pengguna atas resource <c>LabResultCorrection</c> — dihitung controller.</param>
        /// <param name="cancellationToken">Pembatalan permintaan.</param>
        public async Task<LabResultCorrectionDetailResponse> ReadDetailAsync(
            Guid id,
            LabResultCorrectionAccess access,
            CancellationToken cancellationToken = default)
        {
            var row = await ProjectList(_dbContext.LabResultCorrectionRequests.AsNoTracking()
                    .Where(x => x.Id == id && !x.IsDelete))
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException("Pengajuan koreksi hasil tidak ditemukan.");

            var request = await _dbContext.LabResultCorrectionRequests
                .AsNoTracking()
                .FirstAsync(x => x.Id == id, cancellationToken);

            var now = DateTime.UtcNow;
            var detail = FillListItem(new LabResultCorrectionDetailResponse(), row, now);

            detail.LabExaminationId = request.LabExaminationId;
            detail.LabPathologyReportId = request.LabPathologyReportId;
            detail.ReasonCode = request.ReasonCodeSnapshot;
            detail.ReasonNote = request.ReasonNote;
            detail.ProposedByPositionName = request.ProposedByPositionNameSnapshot;
            detail.DecidedByName = await UserNameAsync(request.DecidedByUserId, cancellationToken);
            detail.DecidedByPositionName = request.DecidedByPositionNameSnapshot;
            detail.DecidedAt = request.DecidedAt is DateTime decided ? Utc(decided) : null;
            detail.DecisionNote = request.DecisionNote;
            detail.IsSelfApproval = request.IsSelfApproval;
            detail.SelfApprovalExceptionReasonName = request.SelfApprovalExceptionReasonNameSnapshot;
            detail.SelfApprovalExceptionNote = request.SelfApprovalExceptionNote;
            detail.Version = request.Version;

            var examination = request.LabExaminationId is Guid examinationId
                ? await _dbContext.LabExaminations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == examinationId, cancellationToken)
                : null;
            var report = request.LabPathologyReportId is Guid reportId
                ? await _dbContext.LabPathologyReports.AsNoTracking().FirstOrDefaultAsync(x => x.Id == reportId, cancellationToken)
                : null;

            if (examination is not null)
                detail.CurrentContent = await _codec.CaptureCurrentAsync(examination, cancellationToken);
            else if (report is not null)
                detail.CurrentContent = await _codec.CaptureCurrentAsync(report, cancellationToken);

            detail.ProposedContent = TryDeserialize(request.ProposedContentSnapshot);
            if (detail.ProposedContent is not null)
                await EnrichAsync(detail.ProposedContent, examination?.ResultUnitSnapshot, cancellationToken);

            await FillAllowedActionsAsync(detail, request, access, cancellationToken);

            return detail;
        }

        // =================================================================
        // Riwayat per pesanan
        // =================================================================

        /// <summary>
        /// Per hasil pesanan: versi berlaku, seluruh versi, seluruh pengajuan. Hasil yang dimuat: hasil terrilis serta hasil
        /// yang punya versi atau pengajuan. Pesanan PA diwakili laporannya.
        /// </summary>
        public async Task<LabOrderResultCorrectionsResponse> ReadByOrderAsync(
            Guid labOrderId,
            CancellationToken cancellationToken = default)
        {
            var orderExists = await _dbContext.LabOrders.AsNoTracking()
                .AnyAsync(x => x.Id == labOrderId && !x.IsDelete, cancellationToken);
            if (!orderExists)
                throw new KeyNotFoundException("Pesanan laboratorium tidak ditemukan.");

            var versions = await _dbContext.LabResultVersions.AsNoTracking()
                .Where(x => x.LabOrderId == labOrderId && !x.IsDelete)
                .OrderBy(x => x.VersionNumber)
                .ToListAsync(cancellationToken);

            var requests = await _dbContext.LabResultCorrectionRequests.AsNoTracking()
                .Where(x => x.LabOrderId == labOrderId && !x.IsDelete)
                .OrderBy(x => x.ProposedAt).ThenBy(x => x.Id)
                .Select(x => new
                {
                    x.Id,
                    x.LabExaminationId,
                    x.LabPathologyReportId,
                    x.RequestStatus,
                    x.ProposedAt,
                    x.DecidedAt,
                    x.ReasonNameSnapshot,
                    x.ProposedByUserId
                })
                .ToListAsync(cancellationToken);

            var touchedExaminationIds = versions.Where(x => x.LabExaminationId.HasValue).Select(x => x.LabExaminationId!.Value)
                .Concat(requests.Where(x => x.LabExaminationId.HasValue).Select(x => x.LabExaminationId!.Value))
                .Distinct().ToList();

            var examinations = await _dbContext.LabExaminations.AsNoTracking()
                .Where(x => x.LabOrderId == labOrderId && !x.IsDelete &&
                            (x.ReleasedAt != null || touchedExaminationIds.Contains(x.Id)))
                .Select(x => new
                {
                    x.Id,
                    x.ResultUnitSnapshot,
                    Discipline = x.LabOrder!.Discipline ?? x.Procedure!.LabDiscipline,
                    Name = x.ProcedureNameSnapshot ?? (x.Procedure != null ? x.Procedure.ProcedureName : null)
                })
                .OrderBy(x => x.Name).ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);

            var touchedReportIds = versions.Where(x => x.LabPathologyReportId.HasValue).Select(x => x.LabPathologyReportId!.Value)
                .Concat(requests.Where(x => x.LabPathologyReportId.HasValue).Select(x => x.LabPathologyReportId!.Value))
                .Distinct().ToList();

            var reports = await _dbContext.LabPathologyReports.AsNoTracking()
                .Where(x => x.LabOrderId == labOrderId && !x.IsDelete &&
                            (x.ReleasedAt != null || touchedReportIds.Contains(x.Id)))
                .Select(x => new { x.Id })
                .ToListAsync(cancellationToken);

            var userIds = versions.Select(x => x.ApprovedByUserId)
                .Concat(requests.Select(x => x.ProposedByUserId))
                .Distinct()
                .ToList();
            var names = await UserNamesAsync(userIds, cancellationToken);

            var requestById = requests.ToDictionary(x => x.Id);
            var response = new LabOrderResultCorrectionsResponse { LabOrderId = labOrderId };

            async Task<LabOrderResultCorrectionItem> BuildAsync(
                Guid? examinationId,
                Guid? reportId,
                string targetName,
                LabDiscipline? discipline,
                string? unit)
            {
                var milikVersi = versions
                    .Where(v => examinationId.HasValue ? v.LabExaminationId == examinationId : v.LabPathologyReportId == reportId)
                    .ToList();
                var milikPengajuan = requests
                    .Where(r => examinationId.HasValue ? r.LabExaminationId == examinationId : r.LabPathologyReportId == reportId)
                    .ToList();
                var berlaku = milikVersi.FirstOrDefault(v => v.Status == LabResultVersionStatus.Current);

                var item = new LabOrderResultCorrectionItem
                {
                    LabExaminationId = examinationId,
                    LabPathologyReportId = reportId,
                    TargetName = targetName,
                    Discipline = discipline?.ToString() ?? string.Empty,
                    CurrentVersionNumber = berlaku?.VersionNumber ?? 1,
                    IsCorrected = (berlaku?.VersionNumber ?? 1) >= 2,
                    LastRevisedAt = berlaku is { VersionNumber: >= 2 } ? Utc(berlaku.EffectiveAt) : null,
                    OpenCorrectionId = milikPengajuan.FirstOrDefault(r => r.RequestStatus == LabBoundChangeStatus.Submitted)?.Id,
                    Corrections = milikPengajuan
                        .Select(r => new LabResultCorrectionHistoryItem
                        {
                            Id = r.Id,
                            Status = r.RequestStatus.ToString(),
                            ProposedAt = Utc(r.ProposedAt),
                            DecidedAt = r.DecidedAt is DateTime d ? Utc(d) : null,
                            ReasonName = r.ReasonNameSnapshot
                        })
                        .ToList()
                };

                foreach (var v in milikVersi)
                {
                    var asal = v.LabResultCorrectionRequestId is Guid rid && requestById.TryGetValue(rid, out var r) ? r : null;
                    var content = TryDeserialize(v.ContentSnapshot);
                    if (content is not null)
                        await EnrichAsync(content, unit, cancellationToken);

                    item.Versions.Add(new LabResultVersionItem
                    {
                        VersionNumber = v.VersionNumber,
                        Status = v.Status.ToString(),
                        Origin = v.Origin.ToString(),
                        EffectiveAt = Utc(v.EffectiveAt),
                        ApprovedByName = names.GetValueOrDefault(v.ApprovedByUserId),
                        IsCritical = v.IsCritical,
                        ReasonName = asal?.ReasonNameSnapshot,
                        ProposedByName = asal is null ? null : names.GetValueOrDefault(asal.ProposedByUserId),
                        Content = content
                    });
                }

                return item;
            }

            foreach (var e in examinations.Where(x => x.Discipline != LabDiscipline.AnatomicalPathology))
            {
                response.Results.Add(await BuildAsync(e.Id, null, e.Name ?? string.Empty, e.Discipline, e.ResultUnitSnapshot));
            }

            foreach (var r in reports)
            {
                response.Results.Add(await BuildAsync(
                    null, r.Id, LabCriticalEventOpener.PathologyReportProcedureName, LabDiscipline.AnatomicalPathology, null));
            }

            return response;
        }

        // =================================================================
        // Ringkasan `correction` pada respons hasil — r55 50.6
        // =================================================================

        /// <summary>Ringkasan koreksi untuk sekumpulan pemeriksaan PK/MB, per id pemeriksaan.</summary>
        /// <param name="examinationIds">Pemeriksaan yang ditampilkan.</param>
        /// <param name="hasSubmitPermission">Pengguna memegang <c>LabResultCorrection : Submit</c> (dihitung controller).</param>
        /// <param name="cancellationToken">Pembatalan permintaan.</param>
        public async Task<Dictionary<Guid, LabResultCorrectionSummary>> ReadExaminationSummariesAsync(
            IReadOnlyCollection<Guid> examinationIds,
            bool hasSubmitPermission,
            CancellationToken cancellationToken = default)
        {
            var ids = examinationIds.Distinct().ToList();
            if (ids.Count == 0) return new();

            var targets = await _dbContext.LabExaminations.AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .Select(x => new SummaryTarget(
                    x.Id,
                    x.LabOrder!.Discipline ?? x.Procedure!.LabDiscipline,
                    x.ReleasedAt != null,
                    x.Version))
                .ToListAsync(cancellationToken);

            var current = await _dbContext.LabResultVersions.AsNoTracking()
                .Where(x => !x.IsDelete && x.Status == LabResultVersionStatus.Current &&
                            x.LabExaminationId != null && ids.Contains(x.LabExaminationId.Value))
                .Select(x => new { Id = x.LabExaminationId!.Value, x.VersionNumber, x.EffectiveAt })
                .ToListAsync(cancellationToken);

            var open = await _dbContext.LabResultCorrectionRequests.AsNoTracking()
                .Where(x => !x.IsDelete && x.RequestStatus == LabBoundChangeStatus.Submitted &&
                            x.LabExaminationId != null && ids.Contains(x.LabExaminationId.Value))
                .Select(x => new { Id = x.LabExaminationId!.Value, RequestId = x.Id, x.ProposedAt })
                .ToListAsync(cancellationToken);

            return await BuildSummariesAsync(
                targets,
                current.ToDictionary(x => x.Id, x => (x.VersionNumber, x.EffectiveAt)),
                open.ToDictionary(x => x.Id, x => (x.RequestId, x.ProposedAt)),
                hasSubmitPermission,
                cancellationToken);
        }

        /// <summary>Ringkasan koreksi laporan PA pesanan ini; <c>null</c> bila laporannya belum ada.</summary>
        public async Task<LabResultCorrectionSummary?> ReadReportSummaryAsync(
            Guid labOrderId,
            bool hasSubmitPermission,
            CancellationToken cancellationToken = default)
        {
            var target = await _dbContext.LabPathologyReports.AsNoTracking()
                .Where(x => x.LabOrderId == labOrderId && !x.IsDelete)
                .Select(x => new SummaryTarget(x.Id, LabDiscipline.AnatomicalPathology, x.ReleasedAt != null, x.Version))
                .FirstOrDefaultAsync(cancellationToken);

            if (target is null) return null;

            var current = await _dbContext.LabResultVersions.AsNoTracking()
                .Where(x => !x.IsDelete && x.Status == LabResultVersionStatus.Current && x.LabPathologyReportId == target.Id)
                .Select(x => new { x.VersionNumber, x.EffectiveAt })
                .FirstOrDefaultAsync(cancellationToken);

            var open = await _dbContext.LabResultCorrectionRequests.AsNoTracking()
                .Where(x => !x.IsDelete && x.RequestStatus == LabBoundChangeStatus.Submitted && x.LabPathologyReportId == target.Id)
                .Select(x => new { x.Id, x.ProposedAt })
                .FirstOrDefaultAsync(cancellationToken);

            var hasil = await BuildSummariesAsync(
                new[] { target },
                current is null ? new() : new() { [target.Id] = (current.VersionNumber, current.EffectiveAt) },
                open is null ? new() : new() { [target.Id] = (open.Id, open.ProposedAt) },
                hasSubmitPermission,
                cancellationToken);

            return hasil[target.Id];
        }

        // =================================================================
        // Ajukan — 38.5 langkah 1–11
        // =================================================================

        /// <summary>Mengajukan koreksi atas satu hasil terrilis. Pengaju = akun login.</summary>
        /// <exception cref="LabResultCorrectionValidationException"><c>422</c> — <c>VAL-208</c>, <c>VAL-209</c>, <c>VAL-210</c>.</exception>
        /// <exception cref="LabResultCorrectionConflictException"><c>409</c> — <c>VAL-205</c>, <c>VAL-206</c>, <c>VAL-207</c>, <c>VAL-217</c>.</exception>
        /// <exception cref="LabResultCorrectionForbiddenException"><c>403</c> — <c>VAL-211</c>.</exception>
        /// <exception cref="LabPrivilegeReadException"><c>503</c> — data kewenangan klinis tak terbaca; nol tersimpan.</exception>
        /// <exception cref="KeyNotFoundException"><c>404</c> — sasaran tidak ada.</exception>
        public async Task<LabResultCorrectionDetailResponse> SubmitAsync(
            SubmitLabResultCorrectionRequest request,
            LabResultCorrectionAccess access,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var actorUserId = RequireCurrentUserId();
            var now = DateTime.UtcNow;

            // 1. Tepat satu sasaran; isi ada dan memuat tepat satu bagian.
            var examinationId = request.LabExaminationId is Guid e && e != Guid.Empty ? e : (Guid?)null;
            var reportId = request.LabPathologyReportId is Guid r && r != Guid.Empty ? r : (Guid?)null;

            if (examinationId.HasValue == reportId.HasValue)
                throw new LabResultCorrectionValidationException(TargetNotExactlyOneMessage);

            var content = request.Content
                ?? throw new LabResultCorrectionValidationException(LabResultContentCodec.ShapeMissingMessage);

            var bagian = (content.ClinicalPathology is null ? 0 : 1)
                + (content.Microbiology is null ? 0 : 1)
                + (content.Pathology is null ? 0 : 1);
            if (bagian != 1)
                throw new LabResultCorrectionValidationException(LabResultContentCodec.ShapeNotExactlyOneMessage);

            // 2. Sasaran ada; disiplin diturunkan dari sasaran, bukan dari body.
            LabExamination? examination = null;
            LabPathologyReport? report = null;
            LabDiscipline discipline;

            if (examinationId.HasValue)
            {
                examination = await _dbContext.LabExaminations.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == examinationId.Value && !x.IsDelete, cancellationToken)
                    ?? throw new KeyNotFoundException("Pemeriksaan laboratorium tidak ditemukan.");

                var turunan = await _dbContext.LabExaminations.AsNoTracking()
                    .Where(x => x.Id == examination.Id)
                    .Select(x => x.LabOrder!.Discipline ?? x.Procedure!.LabDiscipline)
                    .FirstOrDefaultAsync(cancellationToken);

                if (turunan is null)
                    throw new LabResultCorrectionValidationException(LabResultContentCodec.UnknownDisciplineMessage);

                if (turunan == LabDiscipline.AnatomicalPathology)
                    throw new LabResultCorrectionValidationException(LabResultContentCodec.PathologyViaReportMessage);

                discipline = turunan.Value;
            }
            else
            {
                report = await _dbContext.LabPathologyReports.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == reportId!.Value && !x.IsDelete, cancellationToken)
                    ?? throw new KeyNotFoundException("Laporan Patologi Anatomi tidak ditemukan.");

                discipline = LabDiscipline.AnatomicalPathology;
            }

            if (!PartMatches(content, discipline))
                throw new LabResultCorrectionValidationException(LabResultContentCodec.ShapeWrongPartMessage);

            // 3. Disiplin aktif — nol baris tersimpan bila tidak (INV-105).
            if (!await _settingService.IsActiveAsync(discipline, cancellationToken))
                throw new LabResultCorrectionConflictException(CodeNotActivated, NotActivatedMessage(discipline));

            // 4. Sudah dirilis (INV-102).
            var releasedAt = examination?.ReleasedAt ?? report?.ReleasedAt;
            if (releasedAt is null)
                throw new LabResultCorrectionConflictException(CodeNotReleased, NotReleasedMessage);

            // 5. Kode LAB-VAL-{disiplin} berlaku hari ini (INV-104). Gagal baca → 503 (dilempar apa adanya).
            var privilege = await _privilegeResolver.ResolveAsync(
                actorUserId, discipline, LabPrivilegeKind.Validation, now, cancellationToken);
            if (!privilege.IsGranted)
                throw new LabResultCorrectionForbiddenException(privilege.Message!);

            // 6. Alasan (VAL-208).
            var reason = request.ReasonId is Guid reasonId && reasonId != Guid.Empty
                ? await _dbContext.LabResultCorrectionReasons.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == reasonId && x.IsActive && !x.IsDelete, cancellationToken)
                : null;
            if (reason is null)
                throw new LabResultCorrectionValidationException(ReasonRequiredMessage);

            var reasonNote = string.IsNullOrWhiteSpace(request.ReasonNote) ? null : request.ReasonNote.Trim();
            if (reason.RequiresNote && reasonNote is null)
                throw new LabResultCorrectionValidationException(ReasonNoteRequiredMessage);
            if (reasonNote is { Length: > MaxNoteLength })
                throw new LabResultCorrectionValidationException(ReasonNoteTooLongMessage);

            // 7. Token sasaran (VAL-217).
            var currentToken = examination?.Version ?? report!.Version;
            if (request.ExpectedResultVersion != currentToken)
                throw new LabResultCorrectionConflictException(CodeStale, StaleMessage);

            // 8. Isi sah menurut aturan simpan disiplinnya (VAL-209).
            var usulan = LabResultContentCodec.WithoutServerFields(content);

            if (examination is not null)
                await _codec.ValidateAsync(examination, usulan, cancellationToken);
            else
                await _codec.ValidateAsync(report!, usulan, cancellationToken);

            // 9. Berbeda dari isi berlaku (VAL-210).
            var berlaku = examination is not null
                ? await _codec.CaptureCurrentAsync(examination, cancellationToken)
                : await _codec.CaptureCurrentAsync(report!, cancellationToken);
            if (LabResultContentCodec.AreEqual(berlaku, usulan))
                throw new LabResultCorrectionValidationException(SameContentMessage);

            // 10. Satu pengajuan terbuka per hasil (VAL-207); balapan ditangkap index unik di bawah.
            if (await OpenRequestExistsAsync(examinationId, reportId, cancellationToken))
                throw new LabResultCorrectionConflictException(CodeAlreadyOpen, AlreadyOpenMessage);

            // 11. Tulis.
            var acting = await _privilegeResolver.ResolveActingPositionAsync(
                actorUserId, LabPrivilegeKind.Validation, cancellationToken);

            var baseVersion = await _dbContext.LabResultVersions.AsNoTracking()
                .Where(x => !x.IsDelete && x.Status == LabResultVersionStatus.Current &&
                            (examinationId.HasValue ? x.LabExaminationId == examinationId : x.LabPathologyReportId == reportId))
                .Select(x => (int?)x.VersionNumber)
                .FirstOrDefaultAsync(cancellationToken) ?? 1;

            var entity = new LabResultCorrectionRequest
            {
                LabOrderId = examination?.LabOrderId ?? report!.LabOrderId,
                LabExaminationId = examinationId,
                LabPathologyReportId = reportId,
                Discipline = discipline,
                RequestStatus = LabBoundChangeStatus.Submitted,
                BaseVersionNumber = baseVersion,
                ProposedContentSnapshot = LabResultContentCodec.Serialize(usulan),
                ContentSchemaVersion = LabResultContentCodec.SchemaVersion,
                ReasonId = reason.Id,
                ReasonCodeSnapshot = reason.ReasonCode,
                ReasonNameSnapshot = reason.ReasonName,
                ReasonNote = reasonNote,
                ProposedByUserId = actorUserId,
                ProposedByPositionId = acting?.PositionId,
                ProposedByPositionNameSnapshot = acting?.PositionName,
                ProposedByPrivilegeId = privilege.PrivilegeId!.Value,
                ProposedAt = now,
                CreateDateTime = now,
                CreateBy = actorUserId
            };

            _dbContext.LabResultCorrectionRequests.Add(entity);

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                _dbContext.Entry(entity).State = EntityState.Detached;

                // 23505 pada index satu pengajuan terbuka (INV-103). Penyedia lain dikenali dari keadaan sesudahnya.
                if (LabSafetyProposalRules.IsUniqueViolation(ex) ||
                    await OpenRequestExistsAsync(examinationId, reportId, cancellationToken))
                {
                    throw new LabResultCorrectionConflictException(CodeAlreadyOpen, AlreadyOpenMessage);
                }

                throw;
            }

            // 38.11 — tanpa nilai, nama pasien, nama pemeriksaan, maupun catatan.
            await _loggerService.AuditAsync(
                LogCategory,
                "LabResultCorrection.Submit",
                $"Koreksi hasil diajukan — pengajuan {entity.Id}, pemeriksaan {examinationId?.ToString() ?? "-"}, laporan {reportId?.ToString() ?? "-"}, pesanan {entity.LabOrderId}, disiplin {discipline}, versi {baseVersion}, alasan {reason.ReasonCode}, oleh {actorUserId}.");

            return await ReadDetailAsync(entity.Id, access, cancellationToken);
        }

        // =================================================================
        // Tarik
        // =================================================================

        /// <summary>Menarik pengajuan sendiri yang belum diputus. Nol perubahan pada hasil.</summary>
        /// <exception cref="LabResultCorrectionConflictException"><c>409</c> — <c>VAL-214</c>, <c>VAL-217</c>.</exception>
        /// <exception cref="LabResultCorrectionForbiddenException"><c>403</c> — <c>VAL-216</c>.</exception>
        /// <exception cref="LabResultCorrectionValidationException"><c>422</c> — catatan terlalu panjang.</exception>
        public async Task<LabResultCorrectionDetailResponse> WithdrawAsync(
            Guid id,
            WithdrawLabResultCorrectionRequest request,
            LabResultCorrectionAccess access,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            var actorUserId = RequireCurrentUserId();

            var entity = await _dbContext.LabResultCorrectionRequests
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Pengajuan koreksi hasil tidak ditemukan.");

            // Urutan 38.5: keadaan → token → pelaku, sehingga jawaban atas pengajuan yang sudah diputus tidak
            // bergantung pada siapa yang bertanya.
            if (entity.RequestStatus != LabBoundChangeStatus.Submitted)
                throw new LabResultCorrectionConflictException(CodeAlreadyDecided, AlreadyDecidedMessage);

            if (request.Version != entity.Version)
                throw new LabResultCorrectionConflictException(CodeStale, StaleMessage);

            if (entity.ProposedByUserId != actorUserId)
                throw new LabResultCorrectionForbiddenException(OnlyProposerWithdrawsMessage);

            var note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
            if (note is { Length: > MaxNoteLength })
                throw new LabResultCorrectionValidationException(WithdrawNoteTooLongMessage);

            var now = DateTime.UtcNow;

            entity.RequestStatus = LabBoundChangeStatus.Withdrawn;
            entity.DecidedByUserId = actorUserId;   // data dictionary 27.1: pada Withdrawn = pengaju.
            entity.DecidedAt = now;
            entity.DecisionNote = note;
            entity.UpdateDateTime = now;
            entity.UpdateBy = actorUserId;
            // Tanpa kenaikan, klausa WHERE token tetap cocok bagi penulis kedua (pola CAP-17).
            entity.Version += 1;

            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw new LabResultCorrectionConflictException(CodeStale, StaleMessage);
            }

            await _loggerService.AuditAsync(
                LogCategory,
                "LabResultCorrection.Withdraw",
                $"Pengajuan koreksi ditarik — pengajuan {entity.Id}, pemeriksaan {entity.LabExaminationId?.ToString() ?? "-"}, laporan {entity.LabPathologyReportId?.ToString() ?? "-"}, pesanan {entity.LabOrderId}, disiplin {entity.Discipline}, versi {entity.BaseVersionNumber}, alasan {entity.ReasonCodeSnapshot}, oleh {actorUserId}.");

            return await ReadDetailAsync(entity.Id, access, cancellationToken);
        }

        // =================================================================
        // Pembantu
        // =================================================================

        private static LabBoundChangeStatus? ParseStatus(string? value)
        {
            var teks = value?.Trim();
            if (string.IsNullOrEmpty(teks)) return LabBoundChangeStatus.Submitted;

            return teks.ToLowerInvariant() switch
            {
                "submitted" => LabBoundChangeStatus.Submitted,
                "approved" => LabBoundChangeStatus.Approved,
                "rejected" => LabBoundChangeStatus.Rejected,
                "withdrawn" => LabBoundChangeStatus.Withdrawn,
                "all" => null,
                _ => throw new LabResultCorrectionValidationException(UnknownStatusMessage)
            };
        }

        private static bool PartMatches(LabResultContent content, LabDiscipline discipline) => discipline switch
        {
            LabDiscipline.ClinicalPathology => content.ClinicalPathology is not null,
            LabDiscipline.Microbiology => content.Microbiology is not null,
            LabDiscipline.AnatomicalPathology => content.Pathology is not null,
            _ => false
        };

        private Task<bool> OpenRequestExistsAsync(Guid? examinationId, Guid? reportId, CancellationToken cancellationToken) =>
            _dbContext.LabResultCorrectionRequests.AsNoTracking()
                .AnyAsync(x => !x.IsDelete && x.RequestStatus == LabBoundChangeStatus.Submitted &&
                               (examinationId.HasValue
                                   ? x.LabExaminationId == examinationId
                                   : x.LabPathologyReportId == reportId),
                    cancellationToken);

        private async Task<Dictionary<Guid, LabResultCorrectionSummary>> BuildSummariesAsync(
            IReadOnlyCollection<SummaryTarget> targets,
            Dictionary<Guid, (int VersionNumber, DateTime EffectiveAt)> current,
            Dictionary<Guid, (Guid RequestId, DateTime ProposedAt)> open,
            bool hasSubmitPermission,
            CancellationToken cancellationToken)
        {
            var actor = CurrentUserId();
            var now = DateTime.UtcNow;
            var activeCache = new Dictionary<LabDiscipline, bool>();
            var privilegeCache = new Dictionary<LabDiscipline, string?>();   // null = ditunjuk

            var result = new Dictionary<Guid, LabResultCorrectionSummary>();

            foreach (var t in targets)
            {
                var summary = new LabResultCorrectionSummary { ResultVersion = t.Token };

                if (current.TryGetValue(t.Id, out var v))
                {
                    summary.CurrentVersionNumber = v.VersionNumber;
                    summary.IsCorrected = v.VersionNumber >= 2;
                    summary.LastRevisedAt = v.VersionNumber >= 2 ? Utc(v.EffectiveAt) : null;
                }

                if (open.TryGetValue(t.Id, out var o))
                {
                    summary.OpenCorrectionId = o.RequestId;
                    summary.OpenCorrectionProposedAt = Utc(o.ProposedAt);
                }

                // Urutan sebab untuk layar: izin → disiplin sasaran → dirilis → pengajuan terbuka → aktivasi → kode klinis.
                // "Belum dirilis" didahulukan dari "belum diaktifkan" karena itulah keadaan sebagian besar hasil di layar.
                string? blocked = null;

                if (!hasSubmitPermission || actor is null)
                    blocked = NoSubmitPermissionMessage;
                else if (t.Discipline is null || !CorrectableDisciplines.Contains(t.Discipline.Value))
                    blocked = LabResultContentCodec.UnknownDisciplineMessage;
                else if (!t.IsReleased)
                    blocked = NotReleasedMessage;
                else if (summary.OpenCorrectionId.HasValue)
                    blocked = AlreadyOpenMessage;
                else
                {
                    var d = t.Discipline.Value;

                    if (!activeCache.TryGetValue(d, out var active))
                    {
                        active = await _settingService.IsActiveAsync(d, cancellationToken);
                        activeCache[d] = active;
                    }

                    if (!active)
                        blocked = NotActivatedMessage(d);
                    else
                    {
                        if (!privilegeCache.TryGetValue(d, out var privilegeBlock))
                        {
                            try
                            {
                                var check = await _privilegeResolver.ResolveAsync(
                                    actor.Value, d, LabPrivilegeKind.Validation, now, cancellationToken);
                                privilegeBlock = check.IsGranted ? null : check.Message;
                            }
                            catch (LabPrivilegeReadException ex)
                            {
                                privilegeBlock = ex.Message;
                            }

                            privilegeCache[d] = privilegeBlock;
                        }

                        blocked = privilegeBlock;
                    }
                }

                summary.CanSubmit = blocked is null;
                summary.SubmitBlockedReason = blocked;
                result[t.Id] = summary;
            }

            return result;
        }

        private async Task FillAllowedActionsAsync(
            LabResultCorrectionDetailResponse detail,
            LabResultCorrectionRequest request,
            LabResultCorrectionAccess access,
            CancellationToken cancellationToken)
        {
            if (request.RequestStatus != LabBoundChangeStatus.Submitted)
                return;

            var actor = CurrentUserId();
            if (actor is null)
                return;

            var isProposer = actor.Value == request.ProposedByUserId;

            if (access.CanSubmit && isProposer)
                detail.AllowedActions.Add(ActionWithdraw);

            if (!access.CanApprove)
                return;

            LabPrivilegeCheck release;
            try
            {
                release = await _privilegeResolver.ResolveAsync(
                    actor.Value, request.Discipline, LabPrivilegeKind.Release, DateTime.UtcNow, cancellationToken);
            }
            catch (LabPrivilegeReadException ex)
            {
                detail.ApproveBlockedReason = ex.Message;
                return;
            }

            if (!release.IsGranted)
            {
                detail.ApproveBlockedReason = release.Message;
                return;
            }

            // Pengaju sendiri menarik, bukan menolak (VAL-216, 38.10 butir 8).
            if (!isProposer)
                detail.AllowedActions.Add(ActionReject);

            if (isProposer && request.Discipline == LabDiscipline.AnatomicalPathology)
            {
                detail.ApproveBlockedReason = PathologySelfApprovalMessage;
            }
            else if (!await _settingService.IsActiveAsync(request.Discipline, cancellationToken))
            {
                detail.ApproveBlockedReason = NotActivatedMessage(request.Discipline);
            }
            else
            {
                detail.AllowedActions.Add(ActionApprove);
                detail.SelfApprovalRequiresReason = isProposer;
            }

            detail.AllowedActions = detail.AllowedActions
                .OrderBy(x => x switch { ActionApprove => 0, ActionReject => 1, _ => 2 })
                .ToList();
        }

        /// <summary>Mengisi ruas hanya-respons (nama pilihan, satuan, nama organisme dan antibiotik) yang masih kosong.</summary>
        private async Task EnrichAsync(LabResultContent content, string? unit, CancellationToken cancellationToken)
        {
            if (content.ClinicalPathology is { } pk)
            {
                pk.ResultUnit ??= unit;

                if (pk.ResultOptionId is Guid optionId && pk.ResultOptionLabel is null)
                {
                    pk.ResultOptionLabel = await _dbContext.LabValueOptions.AsNoTracking()
                        .Where(x => x.Id == optionId)
                        .Select(x => x.OptionName)
                        .FirstOrDefaultAsync(cancellationToken);
                }
            }

            if (content.Microbiology is { } mb && mb.Isolates.Count > 0)
            {
                var organismIds = mb.Isolates.Select(x => x.LabOrganismId).Distinct().ToList();
                var antibioticIds = mb.Isolates.SelectMany(x => x.Susceptibilities).Select(x => x.LabAntibioticId).Distinct().ToList();

                var organisms = await _dbContext.LabOrganisms.AsNoTracking()
                    .Where(x => organismIds.Contains(x.Id))
                    .ToDictionaryAsync(x => x.Id, x => x.OrganismName, cancellationToken);
                var antibiotics = await _dbContext.LabAntibiotics.AsNoTracking()
                    .Where(x => antibioticIds.Contains(x.Id))
                    .ToDictionaryAsync(x => x.Id, x => x.AntibioticName, cancellationToken);

                foreach (var isolat in mb.Isolates)
                {
                    isolat.OrganismName ??= organisms.GetValueOrDefault(isolat.LabOrganismId);

                    foreach (var baris in isolat.Susceptibilities)
                        baris.AntibioticName ??= antibiotics.GetValueOrDefault(baris.LabAntibioticId);
                }
            }
        }

        private static LabResultContent? TryDeserialize(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return null;

            try
            {
                return LabResultContentCodec.Deserialize(json);
            }
            catch (Exception ex) when (ex is InvalidOperationException or System.Text.Json.JsonException)
            {
                return null;
            }
        }

        private IQueryable<ListRow> ProjectList(IQueryable<LabResultCorrectionRequest> source) =>
            // Hanya kolom tidak sensitif — ProposedContentSnapshot, ReasonNote, DecisionNote, dan
            // SelfApprovalExceptionNote sengaja tidak ada di proyeksi ini (38.11).
            source.Select(x => new ListRow
            {
                Id = x.Id,
                LabOrderId = x.LabOrderId,
                OrderNumber = x.LabOrder!.OrderNumber,
                PatientName = x.LabOrder.Encounter != null && x.LabOrder.Encounter.Patient != null
                    ? x.LabOrder.Encounter.Patient.FullName : null,
                MedicalRecordNumber = x.LabOrder.Encounter != null && x.LabOrder.Encounter.Patient != null
                    ? x.LabOrder.Encounter.Patient.MedicalRecordNumber : null,
                Discipline = x.Discipline,
                IsReport = x.LabPathologyReportId != null,
                ProcedureName = x.LabExamination != null
                    ? x.LabExamination.ProcedureNameSnapshot ??
                      (x.LabExamination.Procedure != null ? x.LabExamination.Procedure.ProcedureName : null)
                    : null,
                Status = x.RequestStatus,
                ReasonName = x.ReasonNameSnapshot,
                ProposedByName = _dbContext.Users
                    .Where(u => u.Id == x.ProposedByUserId)
                    .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                    .FirstOrDefault(),
                ProposedAt = x.ProposedAt,
                BaseVersionNumber = x.BaseVersionNumber,
                ResultingVersionNumber = x.ResultingVersionNumber
            });

        private static T FillListItem<T>(T item, ListRow r, DateTime now) where T : LabResultCorrectionListItemResponse
        {
            var proposedAt = Utc(r.ProposedAt);

            item.Id = r.Id;
            item.LabOrderId = r.LabOrderId;
            item.OrderNumber = r.OrderNumber ?? string.Empty;
            item.PatientName = r.PatientName ?? string.Empty;
            item.MedicalRecordNumber = r.MedicalRecordNumber ?? string.Empty;
            item.Discipline = r.Discipline.ToString();
            item.DisciplineName = LabFilterMetadataFactory.LabelDisiplin(r.Discipline);
            item.TargetName = r.IsReport
                ? LabCriticalEventOpener.PathologyReportProcedureName
                : r.ProcedureName ?? string.Empty;
            item.Status = r.Status.ToString();
            item.ReasonName = r.ReasonName ?? string.Empty;
            item.ProposedByName = r.ProposedByName;
            item.ProposedAt = proposedAt;
            item.WaitingMinutes = r.Status == LabBoundChangeStatus.Submitted
                ? Math.Max(0, (int)Math.Floor((now - proposedAt).TotalMinutes))
                : 0;
            item.BaseVersionNumber = r.BaseVersionNumber;
            item.ResultingVersionNumber = r.ResultingVersionNumber;

            return item;
        }

        private async Task<string?> UserNameAsync(Guid? userId, CancellationToken cancellationToken)
        {
            if (userId is null) return null;

            return await _dbContext.Users.AsNoTracking()
                .Where(u => u.Id == userId.Value)
                .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                .FirstOrDefaultAsync(cancellationToken);
        }

        private async Task<Dictionary<Guid, string?>> UserNamesAsync(List<Guid> userIds, CancellationToken cancellationToken)
        {
            if (userIds.Count == 0) return new();

            return await _dbContext.Users.AsNoTracking()
                .Where(u => userIds.Contains(u.Id))
                .Select(u => new { u.Id, Name = u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode })
                .ToDictionaryAsync(x => x.Id, x => (string?)x.Name, cancellationToken);
        }

        private static DateTime Utc(DateTime value) =>
            value.Kind == DateTimeKind.Utc ? value : DateTime.SpecifyKind(value, DateTimeKind.Utc);

        private Guid? CurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier) ??
                        user?.FindFirstValue("user_id");

            return Guid.TryParse(value, out var userId) && userId != Guid.Empty ? userId : null;
        }

        private Guid RequireCurrentUserId() =>
            CurrentUserId() ?? throw new UnauthorizedAccessException("Pengguna tidak dikenali.");

        private sealed record SummaryTarget(Guid Id, LabDiscipline? Discipline, bool IsReleased, int Token);

        private sealed class ListRow
        {
            public Guid Id { get; init; }
            public Guid LabOrderId { get; init; }
            public string? OrderNumber { get; init; }
            public string? PatientName { get; init; }
            public string? MedicalRecordNumber { get; init; }
            public LabDiscipline Discipline { get; init; }
            public bool IsReport { get; init; }
            public string? ProcedureName { get; init; }
            public LabBoundChangeStatus Status { get; init; }
            public string? ReasonName { get; init; }
            public string? ProposedByName { get; init; }
            public DateTime ProposedAt { get; init; }
            public int BaseVersionNumber { get; init; }
            public int? ResultingVersionNumber { get; init; }
        }
    }

    /// <summary>
    /// Izin pengguna atas resource <c>LabResultCorrection</c>, dihitung controller lewat <c>AccessPermissionService</c>.
    /// Dipakai menghitung <c>allowedActions</c>; penegakan tindakannya tetap oleh atribut izin pada endpoint.
    /// </summary>
    public sealed record LabResultCorrectionAccess(bool CanSubmit, bool CanApprove)
    {
        public static readonly LabResultCorrectionAccess None = new(false, false);
    }
}

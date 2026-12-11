using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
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
    /// Kejadian kritis sesudah rilis (<c>BE-LAB-119</c>; <c>LAB-API-v1</c> <c>r53</c> 48.2): daftar
    /// pantau, rincian, laporan baca ulang, catatan tambahan, dan WhatsApp manual
    /// (<c>LAB-DEC-177</c>, <c>137</c>, <c>328</c>, <c>332</c>, <c>333</c>).
    ///
    /// <b>Kejadian tuntas = laporan baca ulangnya ada</b> (index unik <c>LabCriticalEventId</c>,
    /// <c>INV-93</c>). Tidak ada kolom status: keadaan diturunkan saat dibaca
    /// (<see cref="LabCriticalEventReader.Derive"/>).
    ///
    /// <b>Satu <c>SaveChangesAsync</c> per tindakan.</b> Laporan baca ulang menaikkan
    /// <c>LabCriticalEvent.Version</c> tiap kejadian yang dituntaskan, sehingga laporan yang beradu
    /// dengan eskalasi pekerja pada detik yang sama kalah dengan <c>409</c> <c>VAL-204</c> (37.1).
    /// Catatan tambahan dan percobaan WhatsApp hanya ditambahkan — tanpa token.
    /// </summary>
    public class LabCriticalEventService
    {
        private const string LogCategory = "HealthServices.LaboratoryManagement";

        public const int RecipientNameMaxLength = 200;
        public const int RecipientRoleMaxLength = 100;
        public const int ChannelNoteMaxLength = 200;
        public const int ReadBackTextMaxLength = 500;
        public const int AddendumContentMaxLength = 1000;
        public const int AddendumReasonMaxLength = 500;
        public const int WhatsAppNoteMaxLength = 200;

        /// <summary>Toleransi jam perangkat pada <c>reportedAt</c> (<c>VAL-195</c>).</summary>
        public static readonly TimeSpan ReportedAtTolerance = TimeSpan.FromMinutes(1);

        // Bunyi pesan LAB-VAL-v1 r25 27.
        public const string AlreadyReportedMessage =
            "Kejadian kritis ini sudah dilaporkan. Perbaikan dicatat sebagai catatan tambahan.";                       // VAL-191
        public const string RecipientMessage =
            "Pilih penerima dari daftar atau ketik nama penerima, lalu isi perannya.";                              // VAL-192
        public const string ChannelNoteMessage = "Jelaskan sarana pelaporan yang dipakai.";                         // VAL-193
        public const string ReadBackMessage =
            "Laporan nilai kritis wajib disertai bukti baca ulang: centang dan tuliskan yang dibacakan penerima.";  // VAL-194
        public const string ReportedAtMessage =
            "Waktu pelaporan harus di antara saat hasil dirilis dan saat ini.";                                     // VAL-195
        public const string AdditionalEventsMessage =
            "Kejadian tambahan harus dari pesanan yang sama dan belum dilaporkan.";                                 // VAL-196
        public const string AddendumBeforeReportMessage =
            "Catatan tambahan hanya untuk laporan yang sudah tercatat.";                                            // VAL-197 (409)
        public const string AddendumContentMessage = "Isi dan alasan catatan tambahan wajib diisi.";                // VAL-197 (422)
        public const string WhatsAppNumberMissingMessage =
            "Nomor WhatsApp dokter ini belum tercatat. Laporkan lewat telepon.";                                    // VAL-203

        /// <summary>Teks WhatsApp/pemberitahuan 37.10 butir 9 — nomor order saja, tanpa data klinis (<c>INV-97</c>).</summary>
        public static string BuildMessageText(string orderNumber) =>
            $"Ada hasil laboratorium kritis untuk pasien Anda (No. order {orderNumber}). Mohon segera hubungi Laboratorium.";

        private readonly ApplicationDbContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LabConfirmingDoctorResolver _doctorResolver;
        private readonly LoggerService _loggerService;

        public LabCriticalEventService(
            ApplicationDbContext dbContext,
            IHttpContextAccessor httpContextAccessor,
            LabConfirmingDoctorResolver doctorResolver,
            LoggerService loggerService)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
            _doctorResolver = doctorResolver;
            _loggerService = loggerService;
        }

        // =================================================================
        // Baca
        // =================================================================

        public LabCriticalEventFilterMetadataResponse GetFilterMetadata() =>
            LabFilterMetadataFactory.LabCriticalEvent();

        /// <summary>
        /// Hitungan per disiplin atas kejadian <b>belum tuntas</b>. Keadaan saling lepas: satu
        /// kejadian dihitung pada satu dari <c>Open</c>/<c>Overdue</c>/<c>Escalated</c>.
        /// </summary>
        public async Task<LabCriticalEventSummaryResponse> GetSummaryAsync(
            LabDiscipline? discipline,
            CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            var source = Active().Where(Unresolved);
            if (discipline.HasValue) source = source.Where(x => x.Discipline == discipline.Value);

            var rows = await source
                .Select(x => new
                {
                    x.Discipline,
                    NoSla = x.SlaVersionId == null,
                    Escalated = x.Escalations.Any(e => !e.IsDelete),
                    FirstDueAt = x.Levels.Where(l => !l.IsDelete).OrderBy(l => l.LevelNumber)
                        .Select(l => (DateTime?)l.DueAt).FirstOrDefault(),
                    GaveUp = x.NotificationAttempts.Any(a => !a.IsDelete && a.Outcome == LabCriticalNotificationOutcome.GaveUp)
                })
                .ToListAsync(cancellationToken);

            var disciplines = discipline.HasValue
                ? new[] { discipline.Value }
                : Enum.GetValues<LabDiscipline>();

            var response = new LabCriticalEventSummaryResponse();
            foreach (var d in disciplines)
            {
                var milik = rows.Where(x => x.Discipline == d).ToList();
                var states = milik.Select(x => LabCriticalEventReader.Derive(false, x.Escalated, x.FirstDueAt, now)).ToList();
                response.Disciplines.Add(new LabCriticalEventDisciplineSummaryResponse
                {
                    Discipline = d.ToString(),
                    DisciplineLabel = LabFilterMetadataFactory.LabelDisiplin(d),
                    Unresolved = milik.Count,
                    Open = states.Count(s => s == LabCriticalEventState.Open),
                    Overdue = states.Count(s => s == LabCriticalEventState.Overdue),
                    Escalated = states.Count(s => s == LabCriticalEventState.Escalated),
                    WithoutSla = milik.Count(x => x.NoSla),
                    NotificationGaveUp = milik.Count(x => x.GaveUp)
                });
            }

            response.Total = new LabCriticalEventDisciplineSummaryResponse
            {
                Discipline = "All",
                DisciplineLabel = "Semua disiplin",
                Unresolved = response.Disciplines.Sum(x => x.Unresolved),
                Open = response.Disciplines.Sum(x => x.Open),
                Overdue = response.Disciplines.Sum(x => x.Overdue),
                Escalated = response.Disciplines.Sum(x => x.Escalated),
                WithoutSla = response.Disciplines.Sum(x => x.WithoutSla),
                NotificationGaveUp = response.Disciplines.Sum(x => x.NotificationGaveUp)
            };

            return response;
        }

        /// <summary>Daftar pantau berhalaman — <b>tanpa</b> nilai kritis (<c>AC-411</c>).</summary>
        public async Task<PagedResult<LabCriticalEventListItemResponse>> GetPagedAsync(
            LabCriticalEventPagedQuery query,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(query);

            var now = DateTime.UtcNow;
            var page = query.Page ?? query.PageNumber ?? 1;
            if (page < 1) page = 1;
            var pageSize = query.PageSize is int ps and >= 1 and <= 100 ? ps : 20;

            var source = Active();

            if (query.Discipline.HasValue)
                source = source.Where(x => x.Discipline == query.Discipline.Value);

            source = (query.State?.Trim().ToLowerInvariant()) switch
            {
                "all" => source,
                "resolved" => source.Where(Resolved),
                "escalated" => source.Where(Unresolved).Where(x => x.Escalations.Any(e => !e.IsDelete)),
                // Tingkat batas waktu kumulatif: ada tingkat jatuh tempo ⇔ tingkat 1 jatuh tempo.
                "overdue" => source.Where(Unresolved)
                    .Where(x => !x.Escalations.Any(e => !e.IsDelete) &&
                                x.Levels.Any(l => !l.IsDelete && l.DueAt <= now)),
                "open" => source.Where(Unresolved)
                    .Where(x => !x.Escalations.Any(e => !e.IsDelete) &&
                                !x.Levels.Any(l => !l.IsDelete && l.DueAt <= now)),
                _ => source.Where(Unresolved)
            };

            if (query.OpenedFrom.HasValue)
            {
                var from = AppDateTimeHelper.ToUtc(query.OpenedFrom.Value);
                source = source.Where(x => x.OpenedAt >= from);
            }

            if (query.OpenedTo.HasValue)
            {
                var to = AppDateTimeHelper.ToUtc(query.OpenedTo.Value);
                source = source.Where(x => x.OpenedAt <= to);
            }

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

            IOrderedQueryable<LabCriticalEvent> ordered = byOrderNumber
                ? (desc ? source.OrderByDescending(x => x.LabOrder!.OrderNumber) : source.OrderBy(x => x.LabOrder!.OrderNumber))
                : (desc ? source.OrderByDescending(x => x.OpenedAt) : source.OrderBy(x => x.OpenedAt));
            ordered = ordered.ThenBy(x => x.Id);

            var total = await source.CountAsync(cancellationToken);

            var rows = await Project(ordered.Skip((page - 1) * pageSize).Take(pageSize))
                .ToListAsync(cancellationToken);

            return new PagedResult<LabCriticalEventListItemResponse>
            {
                PageNumber = page,
                PageSize = pageSize,
                TotalData = total,
                TotalPage = (int)Math.Ceiling(total / (double)pageSize),
                Items = rows.Select(r => FillListItem(new LabCriticalEventListItemResponse(), r, now)).ToList()
            };
        }

        /// <summary>Rincian satu kejadian; <c>404</c> bila tidak ada.</summary>
        public async Task<LabCriticalEventDetailResponse> GetDetailAsync(
            Guid id,
            bool userCanReport,
            CancellationToken cancellationToken = default)
        {
            var list = await ReadDetailsAsync(new[] { id }, userCanReport, cancellationToken);
            return list.FirstOrDefault() ?? throw new KeyNotFoundException("Kejadian kritis tidak ditemukan.");
        }

        /// <summary>Seluruh kejadian satu pesanan, tuntas maupun belum, urut saat dibuka.</summary>
        public async Task<List<LabCriticalEventDetailResponse>> GetByOrderAsync(
            Guid labOrderId,
            bool userCanReport,
            CancellationToken cancellationToken = default)
        {
            var orderExists = await _dbContext.LabOrders.AsNoTracking()
                .AnyAsync(x => x.Id == labOrderId && !x.IsDelete, cancellationToken);
            if (!orderExists) throw new KeyNotFoundException("Pesanan laboratorium tidak ditemukan.");

            var ids = await Active()
                .Where(x => x.LabOrderId == labOrderId)
                .OrderBy(x => x.OpenedAt).ThenBy(x => x.Id)
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);

            return await ReadDetailsAsync(ids, userCanReport, cancellationToken);
        }

        /// <summary>
        /// Pilihan penerima: penerima utama kejadian (dokter pemesan, DPJP) dan penerima eskalasi,
        /// lalu dokter dari <see cref="LabConfirmingDoctorResolver"/> atas kunjungan pesanan.
        /// </summary>
        public async Task<LabCriticalRecipientOptionsResponse> GetRecipientOptionsAsync(
            Guid id,
            CancellationToken cancellationToken = default)
        {
            var ev = await Active()
                .Where(x => x.Id == id)
                .Select(x => new { x.Id, x.LabOrder!.EncounterId })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException("Kejadian kritis tidak ditemukan.");

            var attempts = await _dbContext.LabCriticalNotificationAttempts.AsNoTracking()
                .Where(a => a.LabCriticalEventId == id && !a.IsDelete &&
                            a.Channel == LabCriticalNotificationChannel.InApp)
                .OrderBy(a => a.RecipientRole).ThenBy(a => a.LevelNumber).ThenBy(a => a.CreateDateTime)
                .Select(a => new { a.RecipientRole, a.LevelNumber, a.RecipientDoctorId, a.RecipientUserId, a.RecipientNameSnapshot })
                .ToListAsync(cancellationToken);

            var doctorIds = attempts.Where(a => a.RecipientDoctorId.HasValue).Select(a => a.RecipientDoctorId!.Value).Distinct().ToList();
            var nomor = await _dbContext.MstDoctors.AsNoTracking()
                .Where(d => doctorIds.Contains(d.Id))
                .Select(d => new { d.Id, d.WhatsAppNumber })
                .ToDictionaryAsync(d => d.Id, d => d.WhatsAppNumber, cancellationToken);

            var response = new LabCriticalRecipientOptionsResponse();
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var a in attempts)
            {
                // Satu orang sekali, meski tercatat pada dua peran (mis. dokter pemesan = DPJP sudah
                // disatukan opener) atau beberapa tingkat eskalasi.
                var key = a.RecipientDoctorId.HasValue ? $"d:{a.RecipientDoctorId}"
                    : a.RecipientUserId.HasValue ? $"u:{a.RecipientUserId}"
                    : $"n:{a.RecipientNameSnapshot.Trim().ToLowerInvariant()}";
                if (!seen.Add(key)) continue;

                response.EventRecipients.Add(new LabCriticalRecipientOption
                {
                    Role = a.RecipientRole.ToString(),
                    RoleLabel = RoleLabel(a.RecipientRole, a.LevelNumber),
                    DoctorId = a.RecipientDoctorId,
                    UserId = a.RecipientDoctorId.HasValue ? null : a.RecipientUserId,
                    Name = a.RecipientNameSnapshot,
                    WhatsAppNumber = a.RecipientDoctorId.HasValue ? nomor.GetValueOrDefault(a.RecipientDoctorId.Value) : null
                });
            }

            var dokter = await _doctorResolver.ResolveForEncounterAsync(ev.EncounterId, null, cancellationToken);
            response.AttendingDoctor = dokter.AttendingDoctor;
            response.OnDutyDoctors = dokter.OnDutyDoctors;
            response.OnDutyScheduleAvailable = dokter.OnDutyScheduleAvailable;
            response.FallbackDoctors = dokter.FallbackDoctors;
            response.FallbackNote = dokter.FallbackNote;
            response.FallbackTruncated = dokter.FallbackTruncated;

            return response;
        }

        // =================================================================
        // Laporan baca ulang — 37.5
        // =================================================================

        /// <summary>
        /// Mencatat laporan baca ulang dan menuntaskan kejadian beserta <c>additionalEventIds</c>
        /// sepesanan — satu laporan per kejadian, isi sama, <c>RecordingBatchId</c> sama bila lebih
        /// dari satu (37.10 butir 5). Pelapor = akun login; ruas pelapor di body tidak ada dan tidak
        /// dibaca (<c>AC-408</c>).
        /// </summary>
        public async Task<List<LabCriticalEventDetailResponse>> RecordReadBackAsync(
            Guid id,
            RecordLabCriticalReadBackRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            var actorUserId = RequireActor();
            var now = DateTime.UtcNow;

            // (1) Kejadian ada.
            var main = await Tracked().FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
                       ?? throw new KeyNotFoundException("Kejadian kritis tidak ditemukan.");

            // (2) Belum tuntas.
            if (IsResolved(main)) throw new LabCriticalEventConflictException(AlreadyReportedMessage);

            // (3) Penerima: tepat satu cara, peran wajib (VAL-192).
            var recipientName = request.RecipientName?.Trim();
            var cara = (request.RecipientDoctorId.HasValue ? 1 : 0) +
                       (request.RecipientUserId.HasValue ? 1 : 0) +
                       (string.IsNullOrEmpty(recipientName) ? 0 : 1);
            var recipientRole = request.RecipientRole?.Trim();
            if (cara != 1 || string.IsNullOrEmpty(recipientRole) ||
                request.RecipientDoctorId == Guid.Empty || request.RecipientUserId == Guid.Empty)
            {
                throw new LabCriticalEventValidationException(RecipientMessage);
            }

            if (recipientRole.Length > RecipientRoleMaxLength)
                throw new LabCriticalEventValidationException($"Peran penerima paling banyak {RecipientRoleMaxLength} karakter.");
            if (recipientName is { Length: > RecipientNameMaxLength })
                throw new LabCriticalEventValidationException($"Nama penerima paling banyak {RecipientNameMaxLength} karakter.");

            // (4) Sarana; Lainnya wajib keterangan (VAL-193).
            var channel = ParseChannel(request.Channel)
                          ?? throw new LabCriticalEventValidationException("Pilih sarana pelaporan: Telepon, Langsung, atau Lainnya.");
            var channelNote = request.ChannelNote?.Trim();
            if (string.IsNullOrEmpty(channelNote)) channelNote = null;
            if (channel == LabCriticalReportChannel.Other && channelNote is null)
                throw new LabCriticalEventValidationException(ChannelNoteMessage);
            if (channelNote is { Length: > ChannelNoteMaxLength })
                throw new LabCriticalEventValidationException($"Keterangan sarana paling banyak {ChannelNoteMaxLength} karakter.");

            // (5) Bukti baca ulang (VAL-194).
            var readBackText = request.ReadBackText?.Trim();
            if (request.ReadBackConfirmed != true || string.IsNullOrEmpty(readBackText))
                throw new LabCriticalEventValidationException(ReadBackMessage);
            if (readBackText.Length > ReadBackTextMaxLength)
                throw new LabCriticalEventValidationException($"Teks baca ulang paling banyak {ReadBackTextMaxLength} karakter.");

            // (6) Waktu pelaporan (VAL-195).
            if (!request.ReportedAt.HasValue) throw new LabCriticalEventValidationException(ReportedAtMessage);
            var reportedAt = AppDateTimeHelper.ToUtc(request.ReportedAt.Value);

            // (7) Kejadian tambahan sepesanan, belum tuntas (VAL-196).
            var additionalIds = (request.AdditionalEventIds ?? new List<Guid>()).Distinct().ToList();
            var events = new List<LabCriticalEvent> { main };
            if (additionalIds.Count > 0)
            {
                if (additionalIds.Contains(id) || additionalIds.Contains(Guid.Empty))
                    throw new LabCriticalEventValidationException(AdditionalEventsMessage);

                var lain = await Tracked().Where(x => additionalIds.Contains(x.Id)).ToListAsync(cancellationToken);
                if (lain.Count != additionalIds.Count ||
                    lain.Any(x => x.LabOrderId != main.LabOrderId || IsResolved(x)))
                {
                    throw new LabCriticalEventValidationException(AdditionalEventsMessage);
                }

                events.AddRange(lain.OrderBy(x => x.OpenedAt).ThenBy(x => x.Id));
            }

            // reportedAt ≥ saat dibuka setiap kejadian yang dituntaskan, ≤ sekarang + 1 menit.
            if (reportedAt > now + ReportedAtTolerance || events.Any(x => reportedAt < Utc(x.OpenedAt)))
                throw new LabCriticalEventValidationException(ReportedAtMessage);

            // Penerima terpilih harus ada (404).
            Guid? recipientDoctorId = null;
            Guid? recipientUserId = null;
            string recipientNameSnapshot;
            if (request.RecipientDoctorId.HasValue)
            {
                var doctor = await _dbContext.MstDoctors.AsNoTracking()
                    .Where(d => d.Id == request.RecipientDoctorId.Value && !d.IsDelete)
                    .Select(d => new { d.Id, d.FullName })
                    .FirstOrDefaultAsync(cancellationToken)
                    ?? throw new KeyNotFoundException("Dokter penerima tidak ditemukan.");
                recipientDoctorId = doctor.Id;
                recipientNameSnapshot = doctor.FullName;
            }
            else if (request.RecipientUserId.HasValue)
            {
                var user = await _dbContext.Users.AsNoTracking()
                    .Where(u => u.Id == request.RecipientUserId.Value)
                    .Select(u => new { u.Id, u.DisplayName, u.UserName })
                    .FirstOrDefaultAsync(cancellationToken)
                    ?? throw new KeyNotFoundException("Pengguna penerima tidak ditemukan.");
                recipientUserId = user.Id;
                recipientNameSnapshot = NameOf(user.DisplayName, user.UserName);
            }
            else
            {
                recipientNameSnapshot = recipientName!;
            }

            // (8) Pelapor = akun login; nama dan jabatan disalin.
            var reporterName = await UserNameAsync(actorUserId, cancellationToken);
            var reporterPosition = await ReporterPositionAsync(actorUserId, now, cancellationToken);

            // (9) Satu laporan per kejadian, isi sama; Version+1 tiap kejadian.
            Guid? batchId = events.Count > 1 ? Guid.NewGuid() : null;
            foreach (var ev in events)
            {
                _dbContext.LabCriticalReadBackReports.Add(new LabCriticalReadBackReport
                {
                    LabCriticalEventId = ev.Id,
                    ReporterUserId = actorUserId,
                    ReporterNameSnapshot = Potong(reporterName, 200),
                    ReporterPositionNameSnapshot = reporterPosition is null ? null : Potong(reporterPosition, 200),
                    RecipientDoctorId = recipientDoctorId,
                    RecipientUserId = recipientUserId,
                    RecipientNameSnapshot = Potong(recipientNameSnapshot, RecipientNameMaxLength),
                    RecipientRoleText = recipientRole,
                    ReportedAt = reportedAt,
                    RecordedAt = now,
                    Channel = channel,
                    ChannelNote = channelNote,
                    ReadBackConfirmed = true,
                    ReadBackText = readBackText,
                    RecordingBatchId = batchId,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                });

                ev.Version += 1;
                ev.UpdateDateTime = now;
                ev.UpdateBy = actorUserId;
            }

            await SaveAsync(cancellationToken);

            foreach (var ev in events)
            {
                await _loggerService.AuditAsync(
                    LogCategory,
                    "LabCriticalEvent.ReadBackReport",
                    $"Kejadian kritis {ev.Id} (pesanan {ev.LabOrderId}) dilaporkan oleh {reporterName} lewat " +
                    $"{ChannelLabel(channel)}{(batchId.HasValue ? $", satu pencatatan bersama {events.Count} kejadian" : string.Empty)}.",
                    new { EventId = ev.Id, ev.LabOrderId });
            }

            _dbContext.ChangeTracker.Clear();
            return await ReadDetailsAsync(events.Select(x => x.Id).ToList(), userCanReport: true, cancellationToken);
        }

        /// <summary>
        /// Catatan tambahan atas laporan baca ulang (<c>LAB-DEC-333</c>, <c>AC-409</c>). Laporan asli
        /// tidak disentuh; kejadian tidak dibuka ulang.
        /// </summary>
        public async Task<LabCriticalEventDetailResponse> AddAddendumAsync(
            Guid id,
            AddLabCriticalReadBackAddendumRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            var actorUserId = RequireActor();
            var now = DateTime.UtcNow;

            var exists = await Active().AnyAsync(x => x.Id == id, cancellationToken);
            if (!exists) throw new KeyNotFoundException("Kejadian kritis tidak ditemukan.");

            var reportId = await _dbContext.LabCriticalReadBackReports.AsNoTracking()
                .Where(r => r.LabCriticalEventId == id && !r.IsDelete)
                .Select(r => (Guid?)r.Id)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new LabCriticalEventConflictException(AddendumBeforeReportMessage);

            var content = request.Content?.Trim();
            var reason = request.Reason?.Trim();
            if (string.IsNullOrEmpty(content) || string.IsNullOrEmpty(reason))
                throw new LabCriticalEventValidationException(AddendumContentMessage);
            if (content.Length > AddendumContentMaxLength)
                throw new LabCriticalEventValidationException($"Isi catatan tambahan paling banyak {AddendumContentMaxLength} karakter.");
            if (reason.Length > AddendumReasonMaxLength)
                throw new LabCriticalEventValidationException($"Alasan catatan tambahan paling banyak {AddendumReasonMaxLength} karakter.");

            var actorName = await UserNameAsync(actorUserId, cancellationToken);
            var addendum = new LabCriticalReadBackAddendum
            {
                ReadBackReportId = reportId,
                Content = content,
                Reason = reason,
                ActorUserId = actorUserId,
                ActorNameSnapshot = Potong(actorName, 200),
                RecordedAt = now,
                CreateDateTime = now,
                CreateBy = actorUserId
            };
            _dbContext.LabCriticalReadBackAddenda.Add(addendum);

            await SaveAsync(cancellationToken);

            await _loggerService.AuditAsync(
                LogCategory,
                "LabCriticalEvent.ReadBackAddendum",
                $"Catatan tambahan {addendum.Id} dicatat atas laporan baca ulang kejadian kritis {id}.",
                new { EventId = id, AddendumId = addendum.Id });

            _dbContext.ChangeTracker.Clear();
            return await GetDetailAsync(id, userCanReport: true, cancellationToken);
        }

        // =================================================================
        // WhatsApp manual — LAB-DEC-137, 328
        // =================================================================

        /// <summary>
        /// Nomor dan teks WhatsApp untuk satu dokter. Teks hanya menyebut nomor order — tanpa nama
        /// pasien, nama pemeriksaan, nilai, maupun diagnosis (37.10 butir 9, <c>INV-97</c>). Tidak
        /// menulis apa pun.
        /// </summary>
        public async Task<LabCriticalWhatsAppPreparationResponse> PrepareWhatsAppAsync(
            Guid id,
            Guid? doctorId,
            CancellationToken cancellationToken = default)
        {
            var orderNumber = await Active()
                .Where(x => x.Id == id)
                .Select(x => x.LabOrder!.OrderNumber)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException("Kejadian kritis tidak ditemukan.");

            if (!doctorId.HasValue || doctorId.Value == Guid.Empty)
                throw new LabCriticalEventValidationException("Pilih dokter yang akan dikirimi WhatsApp.");

            var doctor = await _dbContext.MstDoctors.AsNoTracking()
                .Where(d => d.Id == doctorId.Value && !d.IsDelete)
                .Select(d => new { d.FullName, d.WhatsAppNumber })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException("Dokter tidak ditemukan.");

            var number = LabWhatsAppNumberNormalizer.Normalize(doctor.WhatsAppNumber)
                         ?? throw new LabCriticalEventValidationException(WhatsAppNumberMissingMessage);

            var text = BuildMessageText(orderNumber);
            return new LabCriticalWhatsAppPreparationResponse
            {
                DoctorName = doctor.FullName,
                WhatsAppNumber = number,
                MessageText = text,
                WhatsAppUrl = $"https://wa.me/{number}?text={Uri.EscapeDataString(text)}"
            };
        }

        /// <summary>
        /// Mencatat hasil WhatsApp manual (<c>Sent</c>/<c>Failed</c>) sebagai percobaan saluran
        /// <c>WhatsAppManual</c>. <b>Tidak menuntaskan kejadian</b> (<c>INV-92</c>, <c>AC-407</c>).
        /// </summary>
        public async Task<LabCriticalEventDetailResponse> RecordWhatsAppAttemptAsync(
            Guid id,
            RecordLabCriticalWhatsAppAttemptRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            var actorUserId = RequireActor();
            var now = DateTime.UtcNow;

            var exists = await Active().AnyAsync(x => x.Id == id, cancellationToken);
            if (!exists) throw new KeyNotFoundException("Kejadian kritis tidak ditemukan.");

            if (!request.DoctorId.HasValue || request.DoctorId.Value == Guid.Empty)
                throw new LabCriticalEventValidationException("Pilih dokter yang dikirimi WhatsApp.");

            var outcome = (request.Outcome?.Trim().ToLowerInvariant()) switch
            {
                "sent" => LabCriticalNotificationOutcome.Sent,
                "failed" => LabCriticalNotificationOutcome.Failed,
                _ => throw new LabCriticalEventValidationException("Hasil WhatsApp harus Terkirim (Sent) atau Gagal (Failed).")
            };

            var note = request.Note?.Trim();
            if (string.IsNullOrEmpty(note)) note = null;
            if (note is { Length: > WhatsAppNoteMaxLength })
                throw new LabCriticalEventValidationException($"Catatan WhatsApp paling banyak {WhatsAppNoteMaxLength} karakter.");

            var doctor = await _dbContext.MstDoctors.AsNoTracking()
                .Where(d => d.Id == request.DoctorId.Value && !d.IsDelete)
                .Select(d => new { d.Id, d.FullName, d.WhatsAppNumber })
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException("Dokter tidak ditemukan.");

            var attempt = new LabCriticalNotificationAttempt
            {
                LabCriticalEventId = id,
                RecipientRole = LabCriticalRecipientRole.ManualWhatsApp,
                LevelNumber = null,
                RecipientDoctorId = doctor.Id,
                RecipientNameSnapshot = Potong(doctor.FullName, RecipientNameMaxLength),
                Channel = LabCriticalNotificationChannel.WhatsAppManual,
                Outcome = outcome,
                AttemptCount = 1,
                LastAttemptAt = now,
                NextAttemptAt = null,
                WhatsAppNumberSnapshot = LabWhatsAppNumberNormalizer.Normalize(doctor.WhatsAppNumber),
                RecordedByUserId = actorUserId,
                Note = note,
                CreateDateTime = now,
                CreateBy = actorUserId
            };
            _dbContext.LabCriticalNotificationAttempts.Add(attempt);

            await SaveAsync(cancellationToken);

            await _loggerService.AuditAsync(
                LogCategory,
                "LabCriticalEvent.WhatsAppAttempt",
                $"Percobaan WhatsApp manual {attempt.Id} kejadian kritis {id} dicatat: {outcome}.",
                new { EventId = id, AttemptId = attempt.Id });

            _dbContext.ChangeTracker.Clear();
            return await GetDetailAsync(id, userCanReport: true, cancellationToken);
        }

        // =================================================================
        // Bacaan rincian
        // =================================================================

        private async Task<List<LabCriticalEventDetailResponse>> ReadDetailsAsync(
            IReadOnlyList<Guid> ids,
            bool userCanReport,
            CancellationToken cancellationToken)
        {
            if (ids.Count == 0) return new List<LabCriticalEventDetailResponse>();

            var now = DateTime.UtcNow;
            var rows = await Project(Active().Where(x => ids.Contains(x.Id))).ToListAsync(cancellationToken);
            var byId = rows.ToDictionary(x => x.Id);

            var core = await Active().Where(x => ids.Contains(x.Id))
                .Select(x => new { x.Id, x.LabExaminationId, x.LabPathologyReportId, x.CriticalSummarySnapshot })
                .ToDictionaryAsync(x => x.Id, cancellationToken);

            var levels = await _dbContext.LabCriticalEventLevels.AsNoTracking()
                .Where(l => ids.Contains(l.LabCriticalEventId) && !l.IsDelete)
                .ToListAsync(cancellationToken);

            var attempts = await _dbContext.LabCriticalNotificationAttempts.AsNoTracking()
                .Where(a => ids.Contains(a.LabCriticalEventId) && !a.IsDelete)
                .ToListAsync(cancellationToken);

            var escalations = await _dbContext.LabCriticalEscalations.AsNoTracking()
                .Where(e => ids.Contains(e.LabCriticalEventId) && !e.IsDelete)
                .ToListAsync(cancellationToken);

            var reports = await _dbContext.LabCriticalReadBackReports.AsNoTracking()
                .Where(r => ids.Contains(r.LabCriticalEventId) && !r.IsDelete)
                .ToListAsync(cancellationToken);

            var reportIds = reports.Select(r => r.Id).ToList();
            var addenda = reportIds.Count == 0
                ? new List<LabCriticalReadBackAddendum>()
                : await _dbContext.LabCriticalReadBackAddenda.AsNoTracking()
                    .Where(a => reportIds.Contains(a.ReadBackReportId) && !a.IsDelete)
                    .ToListAsync(cancellationToken);

            // Status dibaca lonceng dari pusat pemberitahuan HR — dibaca, tidak pernah ditulis.
            var hrdIds = attempts.Where(a => a.HrdNotificationId.HasValue).Select(a => a.HrdNotificationId!.Value).Distinct().ToList();
            var bacaan = hrdIds.Count == 0
                ? new Dictionary<Guid, (bool IsRead, DateTime? ReadAt)>()
                : (await _dbContext.HrdNotifications.AsNoTracking()
                    .Where(n => hrdIds.Contains(n.Id))
                    .Select(n => new { n.Id, n.IsRead, n.ReadAt })
                    .ToListAsync(cancellationToken))
                    .ToDictionary(n => n.Id, n => (n.IsRead, n.ReadAt));

            var recorderIds = attempts.Where(a => a.RecordedByUserId.HasValue).Select(a => a.RecordedByUserId!.Value).Distinct().ToList();
            var recorderNames = await UserNamesAsync(recorderIds, cancellationToken);

            var result = new List<LabCriticalEventDetailResponse>();
            foreach (var id in ids)
            {
                if (!byId.TryGetValue(id, out var row) || !core.TryGetValue(id, out var c)) continue;

                var detail = FillListItem(new LabCriticalEventDetailResponse(), row, now);
                detail.LabExaminationId = c.LabExaminationId;
                detail.PathologyReportId = c.LabPathologyReportId;
                detail.CriticalSummary = c.CriticalSummarySnapshot;

                detail.Levels = levels.Where(l => l.LabCriticalEventId == id)
                    .OrderBy(l => l.LevelNumber)
                    .Select(l => new LabCriticalEventLevelResponse
                    {
                        LevelNumber = l.LevelNumber,
                        DelayMinutes = l.DelayMinutes,
                        DueAt = Utc(l.DueAt),
                        Recipients = ParseLevelRecipients(l.RecipientsSnapshot)
                    }).ToList();

                detail.Attempts = attempts.Where(a => a.LabCriticalEventId == id)
                    .OrderBy(a => a.CreateDateTime).ThenBy(a => a.RecipientRole).ThenBy(a => a.Id)
                    .Select(a =>
                    {
                        var baca = a.HrdNotificationId.HasValue && bacaan.TryGetValue(a.HrdNotificationId.Value, out var b)
                            ? b : ((bool IsRead, DateTime? ReadAt)?)null;
                        return new LabCriticalEventAttemptResponse
                        {
                            Id = a.Id,
                            RecipientRole = a.RecipientRole.ToString(),
                            LevelNumber = a.LevelNumber,
                            RecipientName = a.RecipientNameSnapshot,
                            Channel = a.Channel.ToString(),
                            Outcome = a.Outcome.ToString(),
                            AttemptCount = a.AttemptCount,
                            LastAttemptAt = a.LastAttemptAt.HasValue ? Utc(a.LastAttemptAt.Value) : null,
                            IsRead = baca?.IsRead,
                            ReadAt = baca?.ReadAt is DateTime r ? Utc(r) : null,
                            RecordedByName = a.RecordedByUserId.HasValue
                                ? recorderNames.GetValueOrDefault(a.RecordedByUserId.Value)
                                : null
                        };
                    }).ToList();

                detail.Escalations = escalations.Where(e => e.LabCriticalEventId == id)
                    .OrderBy(e => e.LevelNumber)
                    .Select(e => new LabCriticalEventEscalationResponse
                    {
                        LevelNumber = e.LevelNumber,
                        DueAt = Utc(e.DueAt),
                        RecordedAt = Utc(e.RecordedAt),
                        RecipientNames = ParseNames(e.RecipientsResolvedSnapshot)
                    }).ToList();

                var report = reports.FirstOrDefault(r => r.LabCriticalEventId == id);
                if (report is not null)
                {
                    detail.ReadBackReport = new LabCriticalReadBackReportResponse
                    {
                        ReporterName = report.ReporterNameSnapshot,
                        ReporterPositionName = report.ReporterPositionNameSnapshot,
                        RecipientName = report.RecipientNameSnapshot,
                        RecipientRole = report.RecipientRoleText,
                        RecipientDoctorId = report.RecipientDoctorId,
                        ReportedAt = Utc(report.ReportedAt),
                        RecordedAt = Utc(report.RecordedAt),
                        Channel = report.Channel.ToString(),
                        ChannelNote = report.ChannelNote,
                        ReadBackConfirmed = report.ReadBackConfirmed,
                        ReadBackText = report.ReadBackText,
                        RecordingBatchId = report.RecordingBatchId
                    };

                    detail.Addenda = addenda.Where(a => a.ReadBackReportId == report.Id)
                        .OrderBy(a => a.RecordedAt).ThenBy(a => a.CreateDateTime)
                        .Select(a => new LabCriticalReadBackAddendumResponse
                        {
                            Content = a.Content,
                            Reason = a.Reason,
                            ActorName = a.ActorNameSnapshot,
                            RecordedAt = Utc(a.RecordedAt)
                        }).ToList();
                }

                detail.CanReport = userCanReport && report is null;
                result.Add(detail);
            }

            return result;
        }

        // =================================================================
        // Proyeksi bersama daftar pantau dan rincian
        // =================================================================

        private sealed class Row
        {
            public Guid Id { get; init; }
            public Guid LabOrderId { get; init; }
            public string OrderNumber { get; init; } = string.Empty;
            public string? PatientName { get; init; }
            public string? MedicalRecordNumber { get; init; }
            public LabDiscipline Discipline { get; init; }
            public bool IsPathology { get; init; }
            public string? ProcedureName { get; init; }
            public DateTime OpenedAt { get; init; }
            public bool SlaConfigured { get; init; }
            public bool Resolved { get; init; }
            public DateTime? ResolvedAt { get; init; }
            public bool Escalated { get; init; }
            public int? LastEscalationLevel { get; init; }
            public DateTime? FirstDueAt { get; init; }
            public DateTime? NextDueAt { get; init; }
            public bool GaveUp { get; init; }
        }

        private static IQueryable<Row> Project(IQueryable<LabCriticalEvent> source) =>
            source.Select(x => new Row
            {
                Id = x.Id,
                LabOrderId = x.LabOrderId,
                OrderNumber = x.LabOrder!.OrderNumber,
                PatientName = x.LabOrder.Encounter != null && x.LabOrder.Encounter.Patient != null
                    ? x.LabOrder.Encounter.Patient.FullName : null,
                MedicalRecordNumber = x.LabOrder.Encounter != null && x.LabOrder.Encounter.Patient != null
                    ? x.LabOrder.Encounter.Patient.MedicalRecordNumber : null,
                Discipline = x.Discipline,
                IsPathology = x.LabPathologyReportId != null,
                ProcedureName = x.LabExamination != null
                    ? x.LabExamination.ProcedureNameSnapshot ??
                      (x.LabExamination.Procedure != null ? x.LabExamination.Procedure.ProcedureName : null)
                    : null,
                OpenedAt = x.OpenedAt,
                SlaConfigured = x.SlaVersionId != null,
                Resolved = x.ReadBackReport != null && !x.ReadBackReport.IsDelete,
                ResolvedAt = x.ReadBackReport != null && !x.ReadBackReport.IsDelete
                    ? (DateTime?)x.ReadBackReport.RecordedAt : null,
                Escalated = x.Escalations.Any(e => !e.IsDelete),
                LastEscalationLevel = x.Escalations.Where(e => !e.IsDelete).Max(e => (int?)e.LevelNumber),
                FirstDueAt = x.Levels.Where(l => !l.IsDelete).OrderBy(l => l.LevelNumber)
                    .Select(l => (DateTime?)l.DueAt).FirstOrDefault(),
                NextDueAt = x.Levels
                    .Where(l => !l.IsDelete && !x.Escalations.Any(e => !e.IsDelete && e.LevelNumber == l.LevelNumber))
                    .OrderBy(l => l.LevelNumber)
                    .Select(l => (DateTime?)l.DueAt).FirstOrDefault(),
                GaveUp = x.NotificationAttempts.Any(a => !a.IsDelete && a.Outcome == LabCriticalNotificationOutcome.GaveUp)
            });

        private static T FillListItem<T>(T item, Row r, DateTime now) where T : LabCriticalEventListItemResponse
        {
            var openedAt = Utc(r.OpenedAt);
            item.Id = r.Id;
            item.LabOrderId = r.LabOrderId;
            item.OrderNumber = r.OrderNumber;
            item.PatientName = r.PatientName ?? string.Empty;
            item.MedicalRecordNumber = r.MedicalRecordNumber ?? string.Empty;
            item.Discipline = r.Discipline.ToString();
            item.ProcedureName = r.IsPathology
                ? LabCriticalEventOpener.PathologyReportProcedureName
                : r.ProcedureName ?? string.Empty;
            item.OpenedAt = openedAt;
            item.MinutesSinceOpened = Math.Max(0, (int)Math.Floor((now - openedAt).TotalMinutes));
            item.State = LabCriticalEventReader.Derive(r.Resolved, r.Escalated, r.FirstDueAt, now).ToString();
            item.SlaConfigured = r.SlaConfigured;
            item.NextDueAt = r.Resolved || r.NextDueAt is null ? null : Utc(r.NextDueAt.Value);
            item.LastEscalationLevel = r.LastEscalationLevel;
            item.NotificationGaveUp = r.GaveUp;
            item.ResolvedAt = r.ResolvedAt is DateTime t ? Utc(t) : null;
            return item;
        }

        // =================================================================
        // Pembantu
        // =================================================================

        private IQueryable<LabCriticalEvent> Active() =>
            _dbContext.LabCriticalEvents.AsNoTracking().Where(x => !x.IsDelete);

        private IQueryable<LabCriticalEvent> Tracked() =>
            _dbContext.LabCriticalEvents.Include(x => x.ReadBackReport).Where(x => !x.IsDelete);

        private static readonly System.Linq.Expressions.Expression<Func<LabCriticalEvent, bool>> Unresolved =
            x => x.ReadBackReport == null || x.ReadBackReport.IsDelete;

        private static readonly System.Linq.Expressions.Expression<Func<LabCriticalEvent, bool>> Resolved =
            x => x.ReadBackReport != null && !x.ReadBackReport.IsDelete;

        private static bool IsResolved(LabCriticalEvent x) => x.ReadBackReport is { IsDelete: false };

        private async Task SaveAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                // Eskalasi pekerja atau laporan lain menaikkan Version lebih dulu (37.1).
                throw new LabCriticalEventConflictException(LabCriticalEventOpener.ConcurrencyMessage);
            }
            catch (DbUpdateException exception) when (IsReadBackUniqueViolation(exception))
            {
                // Dua petugas mencatat laporan kejadian yang sama pada saat bersamaan (INV-93).
                throw new LabCriticalEventConflictException(LabCriticalEventOpener.ConcurrencyMessage);
            }
        }

        /// <summary><c>23505</c> pada index unik laporan baca ulang (<c>INV-93</c>).</summary>
        public static bool IsReadBackUniqueViolation(DbUpdateException exception) =>
            exception.InnerException is Npgsql.PostgresException { SqlState: "23505" } pg &&
            (string.Equals(pg.TableName, "LabCriticalReadBackReport", StringComparison.Ordinal) ||
             (pg.ConstraintName?.StartsWith("IX_LabCriticalReadBackReport_", StringComparison.Ordinal) ?? false));

        private static LabCriticalReportChannel? ParseChannel(string? value)
        {
            var v = value?.Trim();
            if (string.IsNullOrEmpty(v)) return null;
            if (int.TryParse(v, out var n))
                return Enum.IsDefined(typeof(LabCriticalReportChannel), n) ? (LabCriticalReportChannel)n : null;
            return Enum.TryParse<LabCriticalReportChannel>(v, ignoreCase: true, out var c) &&
                   Enum.IsDefined(typeof(LabCriticalReportChannel), c)
                ? c
                : null;
        }

        private static string ChannelLabel(LabCriticalReportChannel channel) => channel switch
        {
            LabCriticalReportChannel.Telephone => "telepon",
            LabCriticalReportChannel.InPerson => "langsung",
            _ => "sarana lain"
        };

        private static string RoleLabel(LabCriticalRecipientRole role, int? level) => role switch
        {
            LabCriticalRecipientRole.OrderingDoctor => "Dokter pemesan",
            LabCriticalRecipientRole.Dpjp => "DPJP",
            LabCriticalRecipientRole.EscalationLevel => level.HasValue ? $"Penerima eskalasi tingkat {level}" : "Penerima eskalasi",
            _ => role.ToString()
        };

        private static List<LabCriticalEventLevelRecipientResponse> ParseLevelRecipients(string? json)
        {
            var hasil = new List<LabCriticalEventLevelRecipientResponse>();
            foreach (var el in ParseArray(json))
            {
                if (el.ValueKind != JsonValueKind.Object) continue;
                hasil.Add(new LabCriticalEventLevelRecipientResponse
                {
                    Kind = Prop(el, "kind") ?? string.Empty,
                    Name = Prop(el, "name") ?? string.Empty
                });
            }

            return hasil;
        }

        /// <summary>Nama penerima eskalasi: larik objek ber-<c>name</c> atau larik teks.</summary>
        private static List<string> ParseNames(string? json) =>
            ParseArray(json)
                .Select(el => el.ValueKind switch
                {
                    JsonValueKind.String => el.GetString(),
                    JsonValueKind.Object => Prop(el, "name"),
                    _ => null
                })
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => n!)
                .ToList();

        private static List<JsonElement> ParseArray(string? json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new List<JsonElement>();
            try
            {
                using var doc = JsonDocument.Parse(json);
                return doc.RootElement.ValueKind == JsonValueKind.Array
                    ? doc.RootElement.EnumerateArray().Select(e => e.Clone()).ToList()
                    : new List<JsonElement>();
            }
            catch (JsonException)
            {
                return new List<JsonElement>();
            }
        }

        private static string? Prop(JsonElement el, string name)
        {
            foreach (var p in el.EnumerateObject())
            {
                if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
                    return p.Value.ValueKind switch
                    {
                        JsonValueKind.String => p.Value.GetString(),
                        JsonValueKind.Number => p.Value.GetRawText(),
                        _ => null
                    };
            }

            return null;
        }

        private async Task<string> UserNameAsync(Guid userId, CancellationToken cancellationToken) =>
            (await UserNamesAsync(new[] { userId }, cancellationToken)).GetValueOrDefault(userId) ?? string.Empty;

        private async Task<Dictionary<Guid, string>> UserNamesAsync(
            IReadOnlyCollection<Guid> ids,
            CancellationToken cancellationToken)
        {
            if (ids.Count == 0) return new Dictionary<Guid, string>();

            var users = await _dbContext.Users.AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .Select(x => new { x.Id, x.DisplayName, x.UserName })
                .ToListAsync(cancellationToken);

            return users.ToDictionary(x => x.Id, x => NameOf(x.DisplayName, x.UserName));
        }

        private static string NameOf(string? displayName, string? userName) =>
            string.IsNullOrWhiteSpace(displayName) ? userName ?? string.Empty : displayName;

        /// <summary>
        /// Jabatan pelapor: penempatan aktif yang memegang <c>LabCriticalEvent : Report</c>, penempatan
        /// utama didahulukan lalu nama jabatan (syarat kelayakan sama dengan
        /// <c>LabClinicalPrivilegeResolver.ResolveActingPositionAsync</c>). <c>null</c> bila tidak ada —
        /// mis. superadmin yang melewati pemeriksaan hak akses.
        /// </summary>
        private async Task<string?> ReporterPositionAsync(Guid userId, DateTime now, CancellationToken cancellationToken)
        {
            var aksi = await _dbContext.SysActionAccesses.AsNoTracking()
                .Where(x => x.ActionName == "Report" && x.IsActive && !x.IsDelete && !x.IsSystemOnly &&
                            x.ControllerAccess != null &&
                            x.ControllerAccess.ControllerName == "LabCriticalEvent" &&
                            x.ControllerAccess.IsActive && !x.ControllerAccess.IsDelete && !x.ControllerAccess.IsSystemOnly)
                .Select(x => new { x.Id, x.ControllerAccessId })
                .FirstOrDefaultAsync(cancellationToken);

            if (aksi is null) return null;

            return await (
                from organization in _dbContext.ApplicationUserOrganizations.AsNoTracking()
                join policy in _dbContext.SysAccessPolicies.AsNoTracking()
                    on new { organization.DepartmentId, organization.PositionId }
                    equals new { policy.DepartmentId, policy.PositionId }
                where organization.UserId == userId
                      && organization.IsActive && !organization.IsDelete && !organization.IsCancel
                      && (!organization.EffectiveStartDate.HasValue || organization.EffectiveStartDate.Value <= now)
                      && (!organization.EffectiveEndDate.HasValue || organization.EffectiveEndDate.Value >= now)
                      && policy.ControllerAccessId == aksi.ControllerAccessId
                      && policy.ActionAccessId == aksi.Id
                      && policy.IsAllowed && policy.IsActive && !policy.IsDelete
                orderby organization.IsPrimary descending, organization.Position!.PositionName, organization.PositionId
                select organization.Position!.PositionName
            ).FirstOrDefaultAsync(cancellationToken);
        }

        private Guid RequireActor()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier) ?? user?.FindFirstValue("user_id");

            if (!Guid.TryParse(value, out var userId) || userId == Guid.Empty)
                throw new LabCriticalEventForbiddenException(
                    "Identitas pengguna tidak dikenali, sehingga laporan tidak dapat dipertanggungjawabkan.");

            return userId;
        }

        private static string Potong(string value, int max) => value.Length > max ? value[..max] : value;

        // SQLite (harness) membaca DateTime tanpa Kind; Npgsql timestamptz selalu UTC.
        private static DateTime Utc(DateTime t) =>
            t.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(t, DateTimeKind.Utc) : t.ToUniversalTime();
    }

    /// <summary><c>409</c> — <c>VAL-191</c>, <c>VAL-197</c> (sebelum tuntas), <c>VAL-204</c>.</summary>
    public class LabCriticalEventConflictException : Exception
    {
        public LabCriticalEventConflictException(string message) : base(message) { }
    }

    /// <summary><c>422</c> — <c>VAL-192</c>..<c>VAL-196</c>, <c>VAL-197</c> (isi), <c>VAL-203</c>.</summary>
    public class LabCriticalEventValidationException : Exception
    {
        public LabCriticalEventValidationException(string message) : base(message) { }
    }

    /// <summary><c>403</c> — identitas pelapor tidak dikenali.</summary>
    public class LabCriticalEventForbiddenException : Exception
    {
        public LabCriticalEventForbiddenException(string message) : base(message) { }
    }
}

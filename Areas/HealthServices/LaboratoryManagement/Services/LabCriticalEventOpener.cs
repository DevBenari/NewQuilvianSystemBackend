using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Pembuka kejadian kritis pada rilis (<c>BR-161</c> butir 2, <c>INV-89</c>..<c>INV-91</c>,
    /// <c>AC-404</c>, <c>AC-416</c>; rancangan 37.5 <i>Rilis</i>).
    ///
    /// <para>
    /// <b>Ikut transaksi rilis, tidak pernah menyimpan sendiri.</b> Kedua titik rilis —
    /// <see cref="LabResultValidationService"/> (PK/MB) dan
    /// <see cref="LabPathologyReportSignOffService"/> (PA) — memanggilnya sesudah kolom rilis diisi
    /// dan <b>sebelum</b> <c>SaveChangesAsync</c> miliknya. Rilis dan kejadian tersimpan bersama atau
    /// gagal bersama: hasil kritis tidak pernah terrilis tanpa kejadian (<c>INV-89</c>).
    /// </para>
    ///
    /// <para>
    /// <b>Idempoten.</b> Kejadian yang sudah ada untuk sumber yang sama — di database maupun yang
    /// baru ditambahkan pada unit kerja ini — dibiarkan, sehingga rilis ulang tidak membuka kejadian
    /// kedua. Dua perilis serentak ditolak index unik tersaring; pemanggil memetakan <c>23505</c> pada
    /// index itu menjadi <c>409</c> <see cref="ConcurrencyMessage"/> (<c>VAL-204</c>).
    /// </para>
    ///
    /// <para>
    /// <b>Pemberitahuan tidak dikirim di sini</b> (<c>INV-96</c>): yang ditulis hanya percobaan
    /// <i>Pending</i> (penerima berakun) atau <i>NoAccount</i> (tanpa akun); pekerja yang
    /// mengirimnya sesudah commit.
    /// </para>
    /// </summary>
    public class LabCriticalEventOpener
    {
        private const string LogCategory = "HealthServices.LaboratoryManagement";

        /// <summary><c>VAL-204</c>.</summary>
        public const string ConcurrencyMessage = "Kejadian kritis ini baru saja berubah. Muat ulang lalu coba lagi.";

        /// <summary>Nama sumber kejadian PA pada daftar dan penahan penyelesaian.</summary>
        public const string PathologyReportProcedureName = "Laporan Patologi Anatomi";

        private const int SummaryMaxLength = 500;
        private const int NameMaxLength = 200;

        private static readonly CultureInfo Indonesia = CultureInfo.GetCultureInfo("id-ID");

        private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        private readonly ApplicationDbContext _dbContext;
        private readonly LabCriticalSlaService _slaService;
        private readonly LabCriticalRecipientResolver _recipientResolver;
        private readonly LabCriticalFlagEvaluator _flagEvaluator;
        private readonly LoggerService _loggerService;

        public LabCriticalEventOpener(
            ApplicationDbContext dbContext,
            LabCriticalSlaService slaService,
            LabCriticalRecipientResolver recipientResolver,
            LabCriticalFlagEvaluator flagEvaluator,
            LoggerService loggerService)
        {
            _dbContext = dbContext;
            _slaService = slaService;
            _recipientResolver = recipientResolver;
            _flagEvaluator = flagEvaluator;
            _loggerService = loggerService;
        }

        /// <summary>
        /// Hasil PK/MB yang dirilis. Bukan kritis, atau sudah punya kejadian → <c>null</c>, nol yang
        /// ditambahkan. Tidak menyimpan.
        /// </summary>
        public async Task<LabCriticalEvent?> OpenForExaminationAsync(
            LabExamination examination,
            LabDiscipline discipline,
            LabOrder order,
            DateTime releasedAt,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            if (!examination.IsCritical) return null;

            var sudahAda =
                _dbContext.LabCriticalEvents.Local.Any(x => x.LabExaminationId == examination.Id && !x.IsDelete) ||
                await _dbContext.LabCriticalEvents.AnyAsync(
                    x => x.LabExaminationId == examination.Id && !x.IsDelete,
                    cancellationToken);

            if (sudahAda) return null;

            var ringkasan = await BuildExaminationSummaryAsync(examination, cancellationToken);

            return await OpenAsync(order, discipline, examination.Id, null, ringkasan, releasedAt, actorUserId, cancellationToken);
        }

        /// <summary>
        /// Laporan PA yang dirilis dengan tingkat temuan <i>Kritis</i>. Selain itu, atau sudah punya
        /// kejadian → <c>null</c>. Tidak menyimpan.
        /// </summary>
        public async Task<LabCriticalEvent?> OpenForPathologyReportAsync(
            LabPathologyReport report,
            LabOrder order,
            DateTime releasedAt,
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            if (report.FindingStatus != LabPathologyFindingStatus.Critical) return null;

            var sudahAda =
                _dbContext.LabCriticalEvents.Local.Any(x => x.LabPathologyReportId == report.Id && !x.IsDelete) ||
                await _dbContext.LabCriticalEvents.AnyAsync(
                    x => x.LabPathologyReportId == report.Id && !x.IsDelete,
                    cancellationToken);

            if (sudahAda) return null;

            var kondisi = await _dbContext.LabPathologyReportCriticalConditions
                .AsNoTracking()
                .Where(x => x.LabPathologyReportId == report.Id && !x.IsDelete)
                .Select(x => x.LabPathologyCriticalCondition != null ? x.LabPathologyCriticalCondition.Name : null)
                .ToListAsync(cancellationToken);

            var nama = kondisi.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x!.Trim()).OrderBy(x => x).ToList();
            var ringkasan = nama.Count == 0
                ? $"{PathologyReportProcedureName} — temuan Kritis"
                : $"{PathologyReportProcedureName} — temuan Kritis: {string.Join(", ", nama)}";

            return await OpenAsync(order, LabDiscipline.AnatomicalPathology, null, report.Id, ringkasan, releasedAt, actorUserId, cancellationToken);
        }

        /// <summary>
        /// Log audit sesudah commit (37.11): jenis tindakan, id kejadian, id pesanan, jumlah tingkat,
        /// jumlah penerima. Ringkasan kritis dan nama penerima <b>tidak</b> ditulis.
        /// </summary>
        public Task AuditOpenedAsync(LabCriticalEvent opened) =>
            _loggerService.AuditAsync(
                LogCategory,
                "LabCriticalEvent.Open",
                $"Kejadian kritis dibuka saat rilis — kejadian {opened.Id}, pesanan {opened.LabOrderId}, " +
                $"{opened.Levels.Count} tingkat batas waktu{(opened.SlaVersionId is null ? " (tanpa batas waktu)" : string.Empty)}, " +
                $"{opened.NotificationAttempts.Count} penerima utama " +
                $"({opened.NotificationAttempts.Count(x => x.Outcome == LabCriticalNotificationOutcome.NoAccount)} tanpa akun).",
                new { EventId = opened.Id, opened.LabOrderId });

        /// <summary>
        /// <c>23505</c> pada index unik kejadian (<c>INV-89</c>) — dua perilis serentak; dijawab
        /// <c>409</c> <see cref="ConcurrencyMessage"/>.
        /// </summary>
        public static bool IsEventUniqueViolation(DbUpdateException exception) =>
            exception.InnerException is Npgsql.PostgresException { SqlState: "23505" } pg &&
            (string.Equals(pg.TableName, "LabCriticalEvent", StringComparison.Ordinal) ||
             (pg.ConstraintName?.StartsWith("IX_LabCriticalEvent_", StringComparison.Ordinal) ?? false));

        // =================================================================
        // Pembuka bersama
        // =================================================================

        private async Task<LabCriticalEvent> OpenAsync(
            LabOrder order,
            LabDiscipline discipline,
            Guid? examinationId,
            Guid? pathologyReportId,
            string ringkasan,
            DateTime releasedAt,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            var kejadian = new LabCriticalEvent
            {
                LabOrderId = order.Id,
                LabExaminationId = examinationId,
                LabPathologyReportId = pathologyReportId,
                Discipline = discipline,
                OpenedAt = releasedAt,
                CriticalSummarySnapshot = Potong(ringkasan, SummaryMaxLength),
                CreateDateTime = releasedAt,
                CreateBy = actorUserId
            };

            // (2) Setelan berlaku pada saat rilis → salin tingkat; tanpa setelan → nol tingkat (INV-91).
            var setelan = await _slaService.GetInForceAsync(discipline, releasedAt, cancellationToken);
            if (setelan is not null)
            {
                kejadian.SlaVersionId = setelan.Id;

                var menit = 0;
                foreach (var tingkat in setelan.Levels.Where(x => !x.IsDelete).OrderBy(x => x.LevelNumber))
                {
                    menit += tingkat.DelayMinutes;

                    kejadian.Levels.Add(new LabCriticalEventLevel
                    {
                        LabCriticalEventId = kejadian.Id,
                        LevelNumber = tingkat.LevelNumber,
                        DelayMinutes = tingkat.DelayMinutes,
                        DueAt = releasedAt.AddMinutes(menit),
                        RecipientsSnapshot = JsonSerializer.Serialize(
                            tingkat.Recipients
                                .Where(r => !r.IsDelete)
                                .OrderBy(r => r.RecipientKind).ThenBy(r => r.NameSnapshot)
                                .Select(r => new
                                {
                                    Kind = r.RecipientKind.ToString(),
                                    r.DepartmentId,
                                    r.PositionId,
                                    r.UserId,
                                    Name = r.NameSnapshot
                                }),
                            JsonOptions),
                        CreateDateTime = releasedAt,
                        CreateBy = actorUserId
                    });
                }
            }

            // (3) Penerima utama — satu percobaan per penerima unik.
            var penerima = await _recipientResolver.ResolvePrimaryAsync(order, cancellationToken);
            foreach (var orang in penerima.Recipients)
            {
                var berakun = orang.UserId is Guid akun && akun != Guid.Empty;

                kejadian.NotificationAttempts.Add(new LabCriticalNotificationAttempt
                {
                    LabCriticalEventId = kejadian.Id,
                    RecipientRole = orang.Role,
                    LevelNumber = null,
                    RecipientUserId = berakun ? orang.UserId : null,
                    RecipientDoctorId = orang.DoctorId,
                    RecipientNameSnapshot = Potong(orang.Name, NameMaxLength),
                    Channel = LabCriticalNotificationChannel.InApp,
                    Outcome = berakun ? LabCriticalNotificationOutcome.Pending : LabCriticalNotificationOutcome.NoAccount,
                    AttemptCount = 0,
                    NextAttemptAt = berakun ? releasedAt : null,
                    CreateDateTime = releasedAt,
                    CreateBy = actorUserId
                });
            }

            // (4) Disimpan bersama rilis oleh pemanggil.
            _dbContext.LabCriticalEvents.Add(kejadian);

            return kejadian;
        }

        // =================================================================
        // Ringkasan beku — sensitif, tidak pernah masuk log
        // =================================================================

        private async Task<string> BuildExaminationSummaryAsync(
            LabExamination examination,
            CancellationToken cancellationToken)
        {
            var nama = examination.ProcedureNameSnapshot
                       ?? examination.Procedure?.ProcedureName
                       ?? "Pemeriksaan";

            switch (examination.CriticalSource)
            {
                case LabCriticalFlagSource.ClinicalPathologyNumeric when examination.ResultNumeric is decimal angka:
                {
                    var nilai = $"{nama} {Angka(angka)}{(string.IsNullOrWhiteSpace(examination.ResultUnitSnapshot) ? string.Empty : " " + examination.ResultUnitSnapshot.Trim())}";

                    if (examination.ResultValueBoundId is Guid boundId)
                    {
                        var saat = examination.CriticalEvaluatedAt is DateTime t
                            ? DateTime.SpecifyKind(t, DateTimeKind.Utc)
                            : DateTime.UtcNow;
                        var batas = await _flagEvaluator.LoadCriticalBoundsAtAsync(boundId, saat, cancellationToken);

                        if (batas.CriticalHigh is decimal atas && angka > atas)
                            return $"{nilai} — di atas batas kritis {Angka(atas)}";

                        if (batas.CriticalLow is decimal bawah && angka < bawah)
                            return $"{nilai} — di bawah batas kritis {Angka(bawah)}";
                    }

                    return $"{nilai} — di luar batas kritis";
                }

                case LabCriticalFlagSource.ClinicalPathologyOption:
                {
                    var pilihan = examination.ResultOptionId is Guid optionId
                        ? await _dbContext.LabValueOptions
                            .AsNoTracking()
                            .Where(x => x.Id == optionId)
                            .Select(x => x.OptionName)
                            .FirstOrDefaultAsync(cancellationToken)
                        : null;

                    return string.IsNullOrWhiteSpace(pilihan)
                        ? $"{nama} — pilihan hasil kritis"
                        : $"{nama} {pilihan.Trim()} — pilihan hasil kritis";
                }

                case LabCriticalFlagSource.MicrobiologyIsolate:
                    return $"{nama} — kuman kritis teridentifikasi";

                case LabCriticalFlagSource.MicrobiologySusceptibility:
                    return $"{nama} — hasil uji kepekaan kritis";

                default:
                    return $"{nama} — hasil kritis";
            }
        }

        private static string Angka(decimal nilai) => nilai.ToString("0.######", Indonesia);

        private static string Potong(string teks, int panjang) =>
            teks.Length <= panjang ? teks : teks[..panjang];
    }

    /// <summary>
    /// Keadaan turunan dan pembacaan ringkas kejadian kritis (<c>LAB-STATE-v1</c> <c>r15</c> 17.2;
    /// <c>r53</c> 48.7). <i>Tuntas</i> = laporan baca ulang tercatat; <i>Tereskalasi</i> = sedikitnya
    /// satu eskalasi; <i>Lewat batas waktu</i> = waktu melewati <c>DueAt</c> tingkat 1; selain itu
    /// <i>Terbuka</i> — termasuk kejadian tanpa batas waktu.
    /// </summary>
    public static class LabCriticalEventReader
    {
        public static LabCriticalEventState Derive(bool resolved, bool escalated, DateTime? firstDueAt, DateTime now)
        {
            if (resolved) return LabCriticalEventState.Resolved;
            if (escalated) return LabCriticalEventState.Escalated;
            if (firstDueAt is DateTime due && Utc(due) <= now) return LabCriticalEventState.Overdue;
            return LabCriticalEventState.Open;
        }

        /// <summary>Penunjuk kejadian per pemeriksaan untuk respons hasil.</summary>
        public static async Task<Dictionary<Guid, LabCriticalEventMarkerResponse>> ReadByExaminationsAsync(
            ApplicationDbContext dbContext,
            IReadOnlyCollection<Guid> examinationIds,
            CancellationToken cancellationToken = default)
        {
            if (examinationIds.Count == 0) return new Dictionary<Guid, LabCriticalEventMarkerResponse>();

            var rows = await Rows(dbContext.LabCriticalEvents
                    .Where(x => x.LabExaminationId != null && examinationIds.Contains(x.LabExaminationId.Value)))
                .ToListAsync(cancellationToken);

            var now = DateTime.UtcNow;
            return rows
                .Where(x => x.LabExaminationId.HasValue)
                .GroupBy(x => x.LabExaminationId!.Value)
                .ToDictionary(
                    g => g.Key,
                    g => Marker(g.OrderBy(x => x.OpenedAt).First(), now));
        }

        /// <summary>Penunjuk kejadian laporan PA; <c>null</c> bila belum ada.</summary>
        public static async Task<LabCriticalEventMarkerResponse?> ReadByPathologyReportAsync(
            ApplicationDbContext dbContext,
            Guid reportId,
            CancellationToken cancellationToken = default)
        {
            var row = await Rows(dbContext.LabCriticalEvents.Where(x => x.LabPathologyReportId == reportId))
                .OrderBy(x => x.OpenedAt)
                .FirstOrDefaultAsync(cancellationToken);

            return row is null ? null : Marker(row, DateTime.UtcNow);
        }

        /// <summary>Seluruh kejadian satu pesanan, urut saat dibuka; <paramref name="unresolvedOnly"/> untuk penjaga penyelesaian.</summary>
        public static async Task<List<LabOrderCriticalEventResponse>> ReadByOrderAsync(
            ApplicationDbContext dbContext,
            Guid labOrderId,
            bool unresolvedOnly,
            CancellationToken cancellationToken = default)
        {
            var query = dbContext.LabCriticalEvents.Where(x => x.LabOrderId == labOrderId);
            if (unresolvedOnly)
            {
                query = query.Where(x => x.ReadBackReport == null || x.ReadBackReport.IsDelete);
            }

            var rows = await Rows(query)
                .OrderBy(x => x.OpenedAt).ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);

            var now = DateTime.UtcNow;
            return rows.Select(x => new LabOrderCriticalEventResponse
            {
                Id = x.Id,
                ProcedureName = x.LabPathologyReportId.HasValue
                    ? LabCriticalEventOpener.PathologyReportProcedureName
                    : x.ProcedureName ?? string.Empty,
                State = Derive(x.Resolved, x.Escalated, x.FirstDueAt, now).ToString()
            }).ToList();
        }

        /// <summary>Penahan <c>VAL-202</c>: kejadian pesanan yang belum tuntas, beserta pemeriksaannya.</summary>
        public static async Task<List<(Guid EventId, Guid? ExaminationId, string ProcedureName)>> ReadUnresolvedForCompletionAsync(
            ApplicationDbContext dbContext,
            Guid labOrderId,
            CancellationToken cancellationToken = default)
        {
            var rows = await Rows(dbContext.LabCriticalEvents
                    .Where(x => x.LabOrderId == labOrderId &&
                                (x.ReadBackReport == null || x.ReadBackReport.IsDelete)))
                .OrderBy(x => x.OpenedAt).ThenBy(x => x.Id)
                .ToListAsync(cancellationToken);

            return rows.Select(x => (
                x.Id,
                x.LabExaminationId,
                x.LabPathologyReportId.HasValue
                    ? LabCriticalEventOpener.PathologyReportProcedureName
                    : x.ProcedureName ?? string.Empty)).ToList();
        }

        private sealed class Baris
        {
            public Guid Id { get; init; }
            public Guid? LabExaminationId { get; init; }
            public Guid? LabPathologyReportId { get; init; }
            public DateTime OpenedAt { get; init; }
            public string? ProcedureName { get; init; }
            public bool Resolved { get; init; }
            public bool Escalated { get; init; }
            public DateTime? FirstDueAt { get; init; }
        }

        private static IQueryable<Baris> Rows(IQueryable<LabCriticalEvent> source) =>
            source
                .AsNoTracking()
                .Where(x => !x.IsDelete)
                .Select(x => new Baris
                {
                    Id = x.Id,
                    LabExaminationId = x.LabExaminationId,
                    LabPathologyReportId = x.LabPathologyReportId,
                    OpenedAt = x.OpenedAt,
                    ProcedureName = x.LabExamination != null
                        ? x.LabExamination.ProcedureNameSnapshot ??
                          (x.LabExamination.Procedure != null ? x.LabExamination.Procedure.ProcedureName : null)
                        : null,
                    Resolved = x.ReadBackReport != null && !x.ReadBackReport.IsDelete,
                    Escalated = x.Escalations.Any(e => !e.IsDelete),
                    FirstDueAt = x.Levels
                        .Where(l => !l.IsDelete)
                        .OrderBy(l => l.LevelNumber)
                        .Select(l => (DateTime?)l.DueAt)
                        .FirstOrDefault()
                });

        private static LabCriticalEventMarkerResponse Marker(Baris x, DateTime now) => new()
        {
            Id = x.Id,
            State = Derive(x.Resolved, x.Escalated, x.FirstDueAt, now).ToString()
        };

        // SQLite (harness) membaca DateTime tanpa Kind; Npgsql timestamptz selalu UTC.
        private static DateTime Utc(DateTime t) =>
            t.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(t, DateTimeKind.Utc) : t.ToUniversalTime();
    }
}

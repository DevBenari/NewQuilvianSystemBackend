using System.Globalization;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>Hitungan satu putaran pekerja — hanya angka, tanpa isi (37.11).</summary>
    public sealed record LabCriticalDispatchRoundResult(
        int Sent,
        int Failed,
        int GaveUp,
        int EscalationsRecorded,
        int BoundsApplied);

    /// <summary>
    /// Tiga pekerjaan latar nilai kritis per putaran (<c>BE-LAB-120</c>; rancangan 37.5
    /// <i>Pekerja, setiap 1 menit</i>; <c>LAB-INT-v1</c> <c>r9</c> 13.1; <c>LAB-STATE-v1</c>
    /// <c>r15</c> 17.2–17.3):
    /// <list type="number">
    /// <item><b>Kirim</b> percobaan <i>Pending</i>/<i>Failed</i> yang jatuh tempo ke pusat
    /// pemberitahuan Human Resource (<c>INT-12</c>), berkelompok per (pesanan, penerima); kirim
    /// ulang 1/2/4/8 menit, percobaan ke-5 yang gagal → <i>GaveUp</i>.</item>
    /// <item><b>Eskalasi</b> satu baris per tingkat yang jatuh tempo, berurutan, dan berhenti begitu
    /// kejadian tuntas (<c>INV-94</c>, <c>AC-406</c>).</item>
    /// <item><b>Terapkan batas kritis terjadwal</b> ke kolom tampilan batas, lalu isi
    /// <c>AppliedAt</c> (<c>AC-413</c>).</item>
    /// </list>
    ///
    /// <para>
    /// <b><c>IHrdNotificationService</c> menyimpan sendiri</b> pada <c>ApplicationDbContext</c>
    /// yang sama (<c>INV-96</c>). Karena itu setiap pemanggilannya diapit
    /// <c>ChangeTracker.Clear()</c>: tidak ada perubahan Laboratorium yang ikut tersimpan oleh
    /// SDM, dan baris SDM yang gagal tersimpan tidak terbawa ke penyimpanan Laboratorium
    /// berikutnya.
    /// </para>
    ///
    /// <para>
    /// <b>Klaim, bukan kunci panjang.</b> Percobaan diambil di dalam transaksi pendek dengan
    /// <c>FOR UPDATE SKIP LOCKED</c> lalu diberi sewa (<see cref="ClaimLease"/>) lewat
    /// <c>NextAttemptAt</c> sebelum transaksi ditutup. Panggilan SDM terjadi <b>sesudah</b> klaim
    /// tersimpan, di luar transaksi apa pun. Dua pekerja tidak mengambil baris yang sama; pekerja
    /// yang mati di tengah jalan melepas barisnya saat sewa habis, dan pengiriman ulangnya tidak
    /// menggandakan pemberitahuan karena <c>DedupKey</c>-nya sama.
    /// </para>
    ///
    /// <para>
    /// Waktu (<c>now</c>) diberikan pemanggil supaya jalur ini dapat diuji dengan jam tiruan.
    /// </para>
    /// </summary>
    public class LabCriticalNotificationDispatcher
    {
        private const string LogCategory = "HealthServices.LaboratoryManagement";

        /// <summary>Kategori pusat pemberitahuan (37.10 butir 9).</summary>
        public const string NotificationCategory = "LAB_CRITICAL";

        public const string NotificationTitle = "Hasil laboratorium kritis";

        public const string NotificationSourceModule = "Laboratorium";

        public const string NotificationReferenceType = "LabCriticalEvent";

        /// <summary>Awalan kunci anti-duplikat pusat pemberitahuan: <c>LAB-CRIT:{id percobaan pertama}</c>.</summary>
        public const string DedupKeyPrefix = "LAB-CRIT:";

        /// <summary>
        /// Rute halaman berkas rekam medis pasien di frontend (37.10 butir 11; dibaca dari
        /// <c>medical-record-route-constants.js</c> — <c>MEDICAL_RECORD_LIST_ROUTE</c>). Dokter
        /// membukanya tanpa izin layar kerja Laboratorium. Penanda kunjungan sengaja tidak dibawa:
        /// tanpa penanda, halaman tetap meminta keperluan akses bila server mewajibkannya.
        /// </summary>
        public const string MedicalRecordFileRoute = "/health-services/medical-record-management/medical-records";

        /// <summary>Paling banyak lima percobaan kirim (37.10 butir 8).</summary>
        public const int MaxSendAttempts = 5;

        /// <summary>Jeda sesudah percobaan ke-1..4 yang gagal.</summary>
        private static readonly int[] RetryDelayMinutes = [1, 2, 4, 8];

        /// <summary>Paling banyak 50 percobaan per putaran (37.5).</summary>
        public const int SendBatchSize = 50;

        private const int EscalationBatchSize = 100;
        private const int ApplyBatchSize = 100;

        /// <summary>Sewa klaim percobaan; lewat dari ini, percobaan yang tertinggal diambil lagi.</summary>
        public static readonly TimeSpan ClaimLease = TimeSpan.FromMinutes(5);

        private const int NameMaxLength = 200;
        private const int FailureCodeMaxLength = 60;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };

        private readonly ApplicationDbContext _dbContext;
        private readonly IHrdNotificationService _notificationService;
        private readonly LoggerService _loggerService;
        private readonly ILogger<LabCriticalNotificationDispatcher> _logger;

        public LabCriticalNotificationDispatcher(
            ApplicationDbContext dbContext,
            IHrdNotificationService notificationService,
            LoggerService loggerService,
            ILogger<LabCriticalNotificationDispatcher> logger)
        {
            _dbContext = dbContext;
            _notificationService = notificationService;
            _loggerService = loggerService;
            _logger = logger;
        }

        /// <summary>
        /// Satu putaran: kirim, eskalasi, terapkan batas terjadwal. Kegagalan satu pekerjaan tidak
        /// menghentikan dua lainnya.
        /// </summary>
        public async Task<LabCriticalDispatchRoundResult> RunOnceAsync(DateTime now, CancellationToken cancellationToken = default)
        {
            now = Utc(now);

            (int Sent, int Failed, int GaveUp) kirim = (0, 0, 0);
            var eskalasi = 0;
            var diterapkan = 0;

            try
            {
                kirim = await SendDueAsync(now, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Pekerja nilai kritis: langkah kirim pemberitahuan gagal.");
            }

            try
            {
                eskalasi = await EscalateDueAsync(now, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Pekerja nilai kritis: langkah eskalasi gagal.");
            }

            try
            {
                diterapkan = await ApplyScheduledBoundsAsync(now, cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Pekerja nilai kritis: langkah terapkan batas terjadwal gagal.");
            }

            return new LabCriticalDispatchRoundResult(kirim.Sent, kirim.Failed, kirim.GaveUp, eskalasi, diterapkan);
        }

        // =================================================================
        // (1) Kirim — INT-12
        // =================================================================

        /// <summary>
        /// Mengirim percobaan aplikasi yang jatuh tempo. Kembali: jumlah percobaan yang menjadi
        /// <i>Sent</i>, <i>Failed</i>, dan <i>GaveUp</i> pada putaran ini.
        /// </summary>
        public async Task<(int Sent, int Failed, int GaveUp)> SendDueAsync(DateTime now, CancellationToken cancellationToken = default)
        {
            now = Utc(now);

            var klaim = await ClaimDueAttemptsAsync(now, cancellationToken);
            if (klaim.Count == 0) return (0, 0, 0);

            _dbContext.ChangeTracker.Clear();

            var baris = await _dbContext.LabCriticalNotificationAttempts
                .AsNoTracking()
                .Where(x => klaim.Contains(x.Id))
                .Select(x => new
                {
                    x.Id,
                    x.LabCriticalEventId,
                    x.RecipientUserId,
                    x.CreateDateTime,
                    OrderId = x.LabCriticalEvent!.LabOrderId,
                    OrderNumber = x.LabCriticalEvent.LabOrder!.OrderNumber,
                    EncounterId = x.LabCriticalEvent.LabOrder.EncounterId
                })
                .ToListAsync(cancellationToken);

            var kunjungan = baris.Select(x => x.EncounterId).Distinct().ToList();
            var pasien = await _dbContext.RegPatientEncounters
                .AsNoTracking()
                .Where(x => kunjungan.Contains(x.Id))
                .Select(x => new { x.Id, x.PatientId })
                .ToDictionaryAsync(x => x.Id, x => x.PatientId, cancellationToken);

            int terkirim = 0, gagal = 0, menyerah = 0;

            // Percobaan aplikasi tanpa akun tidak mungkin dikirim. Pembuka tidak pernah menulisnya
            // (penerima tanpa akun lahir NoAccount); ini hanya penjaga agar baris semacam itu
            // tidak berputar selamanya.
            var tanpaAkun = baris.Where(x => x.RecipientUserId is not Guid u || u == Guid.Empty).Select(x => x.Id).ToList();
            if (tanpaAkun.Count > 0)
            {
                await MarkNoAccountAsync(tanpaAkun, now, cancellationToken);
            }

            // 37.10 butir 5a — satu pemberitahuan per (pesanan, penerima) pada satu putaran.
            var kelompok = baris
                .Where(x => x.RecipientUserId is Guid u && u != Guid.Empty)
                .GroupBy(x => (x.OrderId, UserId: x.RecipientUserId!.Value))
                .Select(g => g.OrderBy(x => x.CreateDateTime).ThenBy(x => x.Id).ToList())
                .ToList();

            foreach (var anggota in kelompok)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var pertama = anggota[0];
                var penerima = pertama.RecipientUserId!.Value;
                var dedupKey = DedupKeyPrefix + pertama.Id.ToString("D");

                var tautan = pasien.TryGetValue(pertama.EncounterId, out var patientId) && patientId != Guid.Empty
                    ? $"{MedicalRecordFileRoute}/{patientId:D}"
                    : MedicalRecordFileRoute;

                var permintaan = new HrdNotificationRequest(
                    Title: NotificationTitle,
                    Body: LabCriticalEventService.BuildMessageText(pertama.OrderNumber),
                    Category: NotificationCategory,
                    Priority: HrdNotificationPriorities.Critical,
                    DeepLinkUrl: tautan,
                    SourceModule: NotificationSourceModule,
                    ReferenceType: NotificationReferenceType,
                    ReferenceId: pertama.LabCriticalEventId,
                    DedupKey: dedupKey,
                    RequestedChannel: HrdNotificationService.ChannelInApp,
                    ActorUserId: null);

                string? kodeGagal = null;

                try
                {
                    _dbContext.ChangeTracker.Clear();
                    await _notificationService.NotifyUserAsync(penerima, permintaan, cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
                {
                    // Hanya nama jenis galat yang dicatat — pesan galat dapat memuat isi.
                    kodeGagal = ex.GetType().Name;
                    _logger.LogWarning(ex, "Pemberitahuan nilai kritis gagal dikirim ({Kode}).", kodeGagal);
                }
                finally
                {
                    // Baris SDM yang gagal tersimpan tidak boleh ikut penyimpanan Laboratorium.
                    _dbContext.ChangeTracker.Clear();
                }

                Guid? notificationId = null;
                if (kodeGagal is null)
                {
                    // Pemberitahuan dibaca balik lewat kuncinya. Ini juga menutup panggilan ulang
                    // sesudah pekerja mati di tengah jalan: SDM menahan duplikatnya (nilai kembali
                    // 0), tetapi pemberitahuan pertama tetap ditemukan dan percobaan menjadi Sent.
                    var kunciTersimpan = StoredDedupKey(dedupKey, penerima);
                    notificationId = await _dbContext.HrdNotifications
                        .AsNoTracking()
                        .Where(n => n.DedupKey == kunciTersimpan && n.RecipientUserId == penerima)
                        .Select(n => (Guid?)n.Id)
                        .FirstOrDefaultAsync(cancellationToken);

                    // Akun nonaktif atau terhapus: SDM tidak membuat apa pun.
                    if (notificationId is null) kodeGagal = "NotificationNotCreated";
                }

                var hasil = await RecordSendOutcomeAsync(
                    anggota.Select(x => x.Id).ToList(), notificationId, kodeGagal, now, cancellationToken);

                terkirim += hasil.Sent;
                gagal += hasil.Failed;
                menyerah += hasil.GaveUp;
            }

            return (terkirim, gagal, menyerah);
        }

        /// <summary>
        /// Mengambil paling banyak <see cref="SendBatchSize"/> percobaan aplikasi yang jatuh tempo
        /// dan menyewakannya. PostgreSQL: <c>FOR UPDATE SKIP LOCKED</c> di dalam transaksi pendek.
        /// </summary>
        private async Task<List<Guid>> ClaimDueAttemptsAsync(DateTime now, CancellationToken cancellationToken)
        {
            _dbContext.ChangeTracker.Clear();

            var strategy = _dbContext.Database.CreateExecutionStrategy();
            return await strategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);

                List<LabCriticalNotificationAttempt> diambil;

                if (_dbContext.Database.IsNpgsql())
                {
                    diambil = await _dbContext.LabCriticalNotificationAttempts
                        .FromSqlRaw(
                            "SELECT * FROM public.\"LabCriticalNotificationAttempt\" " +
                            "WHERE \"IsDelete\" = false " +
                            "AND \"Channel\" = {0} " +
                            "AND (\"Outcome\" = {1} OR \"Outcome\" = {2}) " +
                            "AND \"NextAttemptAt\" IS NOT NULL AND \"NextAttemptAt\" <= {3} " +
                            "ORDER BY \"NextAttemptAt\", \"CreateDateTime\", \"Id\" " +
                            "LIMIT {4} FOR UPDATE SKIP LOCKED",
                            (int)LabCriticalNotificationChannel.InApp,
                            (int)LabCriticalNotificationOutcome.Pending,
                            (int)LabCriticalNotificationOutcome.Failed,
                            now,
                            SendBatchSize)
                        .ToListAsync(cancellationToken);
                }
                else
                {
                    // Penyedia lain (harness SQLite) tidak mengenal penguncian baris; urutannya sama.
                    diambil = await _dbContext.LabCriticalNotificationAttempts
                        .Where(x => !x.IsDelete &&
                                    x.Channel == LabCriticalNotificationChannel.InApp &&
                                    (x.Outcome == LabCriticalNotificationOutcome.Pending ||
                                     x.Outcome == LabCriticalNotificationOutcome.Failed) &&
                                    x.NextAttemptAt != null && x.NextAttemptAt <= now)
                        .OrderBy(x => x.NextAttemptAt).ThenBy(x => x.CreateDateTime).ThenBy(x => x.Id)
                        .Take(SendBatchSize)
                        .ToListAsync(cancellationToken);
                }

                foreach (var percobaan in diambil)
                {
                    percobaan.NextAttemptAt = now.Add(ClaimLease);
                }

                await _dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                var ids = diambil.Select(x => x.Id).ToList();
                _dbContext.ChangeTracker.Clear();
                return ids;
            });
        }

        private async Task<(int Sent, int Failed, int GaveUp)> RecordSendOutcomeAsync(
            List<Guid> attemptIds,
            Guid? notificationId,
            string? failureCode,
            DateTime now,
            CancellationToken cancellationToken)
        {
            _dbContext.ChangeTracker.Clear();

            var percobaan = await _dbContext.LabCriticalNotificationAttempts
                .Where(x => attemptIds.Contains(x.Id) && !x.IsDelete)
                .ToListAsync(cancellationToken);

            int terkirim = 0, gagal = 0, menyerah = 0;
            var menyerahBaru = new List<LabCriticalNotificationAttempt>();

            foreach (var x in percobaan)
            {
                // Hanya yang masih terbuka; keadaan akhir tidak pernah ditimpa (17.3).
                if (x.Outcome is not (LabCriticalNotificationOutcome.Pending or LabCriticalNotificationOutcome.Failed)) continue;

                x.AttemptCount++;
                x.LastAttemptAt = now;
                x.UpdateDateTime = now;
                x.UpdateBy = Guid.Empty;

                if (failureCode is null && notificationId is Guid id)
                {
                    x.Outcome = LabCriticalNotificationOutcome.Sent;
                    x.HrdNotificationId = id;
                    x.NextAttemptAt = null;
                    x.FailureCode = null;
                    terkirim++;
                    continue;
                }

                x.FailureCode = Potong(failureCode ?? "Unknown", FailureCodeMaxLength);

                if (x.AttemptCount >= MaxSendAttempts)
                {
                    x.Outcome = LabCriticalNotificationOutcome.GaveUp;
                    x.NextAttemptAt = null;
                    menyerah++;
                    menyerahBaru.Add(x);
                }
                else
                {
                    x.Outcome = LabCriticalNotificationOutcome.Failed;
                    x.NextAttemptAt = now.AddMinutes(RetryDelayMinutes[x.AttemptCount - 1]);
                    gagal++;
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);

            foreach (var x in menyerahBaru)
            {
                // Kegagalan pusat pemberitahuan tidak boleh senyap (37.10 butir 8): tercatat di log
                // audit dan tampil di daftar pantau. Nama penerima tidak ditulis (37.11).
                await _loggerService.AuditAsync(
                    LogCategory,
                    "LabCriticalEvent.NotificationGaveUp",
                    $"Pemberitahuan nilai kritis berhenti dicoba sesudah {x.AttemptCount} percobaan — kejadian {x.LabCriticalEventId}, " +
                    $"percobaan {x.Id}, tingkat {(x.LevelNumber?.ToString(CultureInfo.InvariantCulture) ?? "utama")}, kode {x.FailureCode}.",
                    new { EventId = x.LabCriticalEventId, AttemptId = x.Id });
            }

            _dbContext.ChangeTracker.Clear();
            return (terkirim, gagal, menyerah);
        }

        private async Task MarkNoAccountAsync(List<Guid> attemptIds, DateTime now, CancellationToken cancellationToken)
        {
            _dbContext.ChangeTracker.Clear();

            var percobaan = await _dbContext.LabCriticalNotificationAttempts
                .Where(x => attemptIds.Contains(x.Id) && !x.IsDelete)
                .ToListAsync(cancellationToken);

            foreach (var x in percobaan)
            {
                if (x.Outcome is not (LabCriticalNotificationOutcome.Pending or LabCriticalNotificationOutcome.Failed)) continue;

                x.Outcome = LabCriticalNotificationOutcome.NoAccount;
                x.NextAttemptAt = null;
                x.UpdateDateTime = now;
                x.UpdateBy = Guid.Empty;
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            _dbContext.ChangeTracker.Clear();
        }

        /// <summary>
        /// Bentuk kunci yang disimpan pusat pemberitahuan per penerima — sama dengan
        /// <c>HrdNotificationService.BuildDedupKey</c> (<c>{kunci}|{userId:N}</c>). Bila bentuk itu
        /// berubah di SDM, harness <c>BE-LAB-120</c> yang memakai layanan SDM asli akan gagal.
        /// </summary>
        public static string StoredDedupKey(string dedupKey, Guid userId)
        {
            var key = $"{dedupKey.Trim()}|{userId:N}";
            return key.Length <= 250 ? key : key[^250..];
        }

        // =================================================================
        // (2) Eskalasi — INV-94, AC-406
        // =================================================================

        /// <summary>Mencatat setiap tingkat yang jatuh tempo pada kejadian belum tuntas. Kembali: jumlah tingkat tercatat.</summary>
        public async Task<int> EscalateDueAsync(DateTime now, CancellationToken cancellationToken = default)
        {
            now = Utc(now);
            _dbContext.ChangeTracker.Clear();

            var calon = await _dbContext.LabCriticalEvents
                .AsNoTracking()
                .Where(e => !e.IsDelete &&
                            (e.ReadBackReport == null || e.ReadBackReport.IsDelete) &&
                            e.Levels.Any(l => !l.IsDelete &&
                                              l.DueAt <= now &&
                                              !e.Escalations.Any(s => !s.IsDelete && s.LevelNumber == l.LevelNumber)))
                .OrderBy(e => e.OpenedAt).ThenBy(e => e.Id)
                .Select(e => e.Id)
                .Take(EscalationBatchSize)
                .ToListAsync(cancellationToken);

            var tercatat = 0;

            foreach (var eventId in calon)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    tercatat += await EscalateEventAsync(eventId, now, cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _dbContext.ChangeTracker.Clear();
                    _logger.LogError(ex, "Eskalasi kejadian kritis {EventId} gagal; dicoba lagi pada putaran berikutnya.", eventId);
                }
            }

            return tercatat;
        }

        /// <summary>
        /// Satu kejadian, satu unit kerja. Bentrok (token <c>Version</c> karena laporan baca ulang
        /// tercatat bersamaan, atau index unik tingkat karena pekerja lain lebih dulu) → baca ulang
        /// sekali: kejadian yang sudah tuntas atau tingkat yang sudah tercatat tidak dicatat lagi.
        /// </summary>
        private async Task<int> EscalateEventAsync(Guid eventId, DateTime now, CancellationToken cancellationToken)
        {
            try
            {
                return await EscalateEventOnceAsync(eventId, now, cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                _dbContext.ChangeTracker.Clear();
                _logger.LogInformation(ex, "Eskalasi kejadian kritis {EventId} bentrok; kejadian dibaca ulang.", eventId);
                return await EscalateEventOnceAsync(eventId, now, cancellationToken);
            }
        }

        private async Task<int> EscalateEventOnceAsync(Guid eventId, DateTime now, CancellationToken cancellationToken)
        {
            _dbContext.ChangeTracker.Clear();

            var kejadian = await _dbContext.LabCriticalEvents
                .Include(x => x.Levels)
                .Include(x => x.Escalations)
                .Include(x => x.ReadBackReport)
                .FirstOrDefaultAsync(x => x.Id == eventId && !x.IsDelete, cancellationToken);

            if (kejadian is null) return 0;

            // INV-94 — tuntas menghentikan eskalasi, termasuk tuntas yang baru saja tercatat.
            if (kejadian.ReadBackReport is { IsDelete: false }) return 0;

            var sudah = kejadian.Escalations.Where(x => !x.IsDelete).Select(x => x.LevelNumber).ToHashSet();

            // Berurutan: tingkat n dicatat hanya bila tingkat sebelumnya sudah tercatat (atau ikut
            // dicatat pada putaran ini). Tingkat yang belum jatuh tempo memutus urutan.
            var dicatat = new List<LabCriticalEventLevel>();
            foreach (var tingkat in kejadian.Levels.Where(x => !x.IsDelete).OrderBy(x => x.LevelNumber))
            {
                if (sudah.Contains(tingkat.LevelNumber)) continue;
                if (Utc(tingkat.DueAt) > now) break;
                dicatat.Add(tingkat);
            }

            if (dicatat.Count == 0) return 0;

            var catatan = new List<(int Level, int Recipients, int NoAccount)>();

            foreach (var tingkat in dicatat)
            {
                var penerima = await ResolveLevelRecipientsAsync(tingkat.RecipientsSnapshot, now, cancellationToken);

                _dbContext.LabCriticalEscalations.Add(new LabCriticalEscalation
                {
                    LabCriticalEventId = kejadian.Id,
                    LevelNumber = tingkat.LevelNumber,
                    DueAt = Utc(tingkat.DueAt),
                    RecordedAt = now,
                    RecipientsResolvedSnapshot = JsonSerializer.Serialize(
                        penerima.Select(p => new { p.UserId, p.Name }), JsonOptions),
                    RecipientCount = penerima.Count(p => p.UserId.HasValue),
                    CreateDateTime = now,
                    CreateBy = Guid.Empty
                });

                foreach (var orang in penerima)
                {
                    var berakun = orang.UserId.HasValue;

                    _dbContext.LabCriticalNotificationAttempts.Add(new LabCriticalNotificationAttempt
                    {
                        LabCriticalEventId = kejadian.Id,
                        RecipientRole = LabCriticalRecipientRole.EscalationLevel,
                        LevelNumber = tingkat.LevelNumber,
                        RecipientUserId = orang.UserId,
                        RecipientDoctorId = null,
                        RecipientNameSnapshot = Potong(orang.Name, NameMaxLength),
                        Channel = LabCriticalNotificationChannel.InApp,
                        Outcome = berakun ? LabCriticalNotificationOutcome.Pending : LabCriticalNotificationOutcome.NoAccount,
                        AttemptCount = 0,
                        NextAttemptAt = berakun ? now : null,
                        // Satu (kejadian, peran, tingkat, akun) hanya sekali walau pekerja berjalan ganda.
                        DedupKey = berakun
                            ? $"{kejadian.Id:N}:{(int)LabCriticalRecipientRole.EscalationLevel}:{tingkat.LevelNumber}:{orang.UserId!.Value:N}"
                            : null,
                        CreateDateTime = now,
                        CreateBy = Guid.Empty
                    });
                }

                catatan.Add((tingkat.LevelNumber, penerima.Count(p => p.UserId.HasValue), penerima.Count(p => !p.UserId.HasValue)));
            }

            // Token konkurensi: laporan baca ulang yang tercatat bersamaan juga menaikkan Version,
            // sehingga salah satu kalah (37.1 — "laporan dan eskalasi pada detik yang sama").
            kejadian.Version++;
            kejadian.UpdateDateTime = now;
            kejadian.UpdateBy = Guid.Empty;

            await _dbContext.SaveChangesAsync(cancellationToken);

            var pesananId = kejadian.LabOrderId;
            _dbContext.ChangeTracker.Clear();

            foreach (var (level, recipients, noAccount) in catatan)
            {
                await _loggerService.AuditAsync(
                    LogCategory,
                    "LabCriticalEvent.Escalate",
                    $"Eskalasi kejadian kritis tingkat {level} tercatat — kejadian {eventId}, pesanan {pesananId}, " +
                    $"{recipients} penerima berakun, {noAccount} tanpa akun/pemegang.",
                    new { EventId = eventId, LabOrderId = pesananId, Level = level });
            }

            return catatan.Count;
        }

        /// <summary>Penerima satu tingkat; <c>UserId</c> kosong = tanpa akun atau jabatan tanpa pemegang.</summary>
        private sealed record LevelRecipient(Guid? UserId, string Name);

        private sealed class RecipientSnapshotItem
        {
            public string? Kind { get; set; }
            public Guid? DepartmentId { get; set; }
            public Guid? PositionId { get; set; }
            public Guid? UserId { get; set; }
            public string? Name { get; set; }
        }

        /// <summary>
        /// Mengurai penerima tingkat dari salinan setelan saat rilis. Pengguna → akun aktif.
        /// Jabatan → pemegang aktif pada saat eskalasi (penempatan aktif, belum batal, dalam masa
        /// berlaku, akun aktif); tanpa pemegang → satu penerima <i>NoAccount</i> bernama jabatan.
        /// Akun yang sama tidak diulang dalam satu tingkat.
        /// </summary>
        private async Task<List<LevelRecipient>> ResolveLevelRecipientsAsync(
            string recipientsSnapshot,
            DateTime now,
            CancellationToken cancellationToken)
        {
            List<RecipientSnapshotItem> salinan;
            try
            {
                salinan = JsonSerializer.Deserialize<List<RecipientSnapshotItem>>(
                    string.IsNullOrWhiteSpace(recipientsSnapshot) ? "[]" : recipientsSnapshot, JsonOptions) ?? new();
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Salinan penerima tingkat kejadian kritis tidak terbaca; tingkat dicatat tanpa penerima.");
                salinan = new();
            }

            var hasil = new List<LevelRecipient>();
            var akunTerpakai = new HashSet<Guid>();

            foreach (var item in salinan)
            {
                var nama = string.IsNullOrWhiteSpace(item.Name) ? "Penerima tingkat" : item.Name.Trim();

                if (string.Equals(item.Kind, nameof(LabCriticalSlaRecipientKind.User), StringComparison.OrdinalIgnoreCase))
                {
                    var akun = item.UserId is Guid u && u != Guid.Empty
                        ? await _dbContext.Users
                            .AsNoTracking()
                            .Where(x => x.Id == u && x.IsActive)
                            .Select(x => new { x.Id, x.DisplayName, x.UserName })
                            .FirstOrDefaultAsync(cancellationToken)
                        : null;

                    if (akun is null)
                    {
                        hasil.Add(new LevelRecipient(null, nama));
                    }
                    else if (akunTerpakai.Add(akun.Id))
                    {
                        hasil.Add(new LevelRecipient(akun.Id, NameOf(akun.DisplayName, akun.UserName, nama)));
                    }

                    continue;
                }

                if (item.DepartmentId is not Guid departemen || item.PositionId is not Guid jabatan)
                {
                    hasil.Add(new LevelRecipient(null, nama));
                    continue;
                }

                var pemegang = await (
                        from organisasi in _dbContext.ApplicationUserOrganizations.AsNoTracking()
                        join pengguna in _dbContext.Users.AsNoTracking() on organisasi.UserId equals pengguna.Id
                        where organisasi.DepartmentId == departemen
                              && organisasi.PositionId == jabatan
                              && organisasi.IsActive && !organisasi.IsDelete && !organisasi.IsCancel
                              && (!organisasi.EffectiveStartDate.HasValue || organisasi.EffectiveStartDate.Value <= now)
                              && (!organisasi.EffectiveEndDate.HasValue || organisasi.EffectiveEndDate.Value >= now)
                              && pengguna.IsActive
                        select new { pengguna.Id, pengguna.DisplayName, pengguna.UserName })
                    .Distinct()
                    .ToListAsync(cancellationToken);

                if (pemegang.Count == 0)
                {
                    hasil.Add(new LevelRecipient(null, nama));
                    continue;
                }

                foreach (var orang in pemegang
                             .OrderBy(x => NameOf(x.DisplayName, x.UserName, string.Empty), StringComparer.OrdinalIgnoreCase)
                             .ThenBy(x => x.Id))
                {
                    if (akunTerpakai.Add(orang.Id))
                    {
                        hasil.Add(new LevelRecipient(orang.Id, NameOf(orang.DisplayName, orang.UserName, nama)));
                    }
                }
            }

            return hasil;
        }

        // =================================================================
        // (3) Terapkan batas kritis terjadwal — AC-413
        // =================================================================

        /// <summary>
        /// Menyalin batas kritis terjadwal yang sudah tiba waktunya ke kolom batas dan mengisi
        /// <c>AppliedAt</c>. Kembali: jumlah pengajuan yang diterapkan.
        ///
        /// <para>
        /// Nilai yang disalin dibaca dari <b>riwayat disetujui yang berlaku sekarang</b>
        /// (<see cref="LabCriticalBoundApprovalReader.LoadInForceAsync"/>), bukan dari usulan
        /// mentah. Riwayat itu pula yang dipakai penilai hasil, sehingga kolom tampilan tidak dapat
        /// menyimpang darinya, misalnya bila dua perubahan terjadwal tiba pada putaran yang sama
        /// atau pekerja sempat mati beberapa putaran.
        /// </para>
        /// </summary>
        public async Task<int> ApplyScheduledBoundsAsync(DateTime now, CancellationToken cancellationToken = default)
        {
            now = Utc(now);
            _dbContext.ChangeTracker.Clear();

            // Hanya pengajuan S5 yang dijadwalkan (EffectiveFrom terisi). Persetujuan sebelum S5
            // tidak punya EffectiveFrom dan sudah diterapkan seketika.
            var calon = await _dbContext.LabValueBoundChangeRequests
                .AsNoTracking()
                .Where(x => !x.IsDelete &&
                            x.RequestStatus == LabBoundChangeStatus.Approved &&
                            x.AppliedAt == null &&
                            x.DecidedAt != null &&
                            x.EffectiveFrom != null &&
                            x.EffectiveFrom <= now)
                .OrderBy(x => x.EffectiveFrom).ThenBy(x => x.DecidedAt).ThenBy(x => x.Id)
                .Select(x => x.Id)
                .Take(ApplyBatchSize)
                .ToListAsync(cancellationToken);

            var diterapkan = 0;

            foreach (var requestId in calon)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    diterapkan += await ApplyScheduledBoundWithRetryAsync(requestId, now, cancellationToken);
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    _dbContext.ChangeTracker.Clear();
                    _logger.LogError(ex, "Penerapan batas kritis terjadwal {RequestId} gagal; dicoba lagi pada putaran berikutnya.", requestId);
                }
            }

            return diterapkan;
        }

        private async Task<int> ApplyScheduledBoundWithRetryAsync(Guid requestId, DateTime now, CancellationToken cancellationToken)
        {
            try
            {
                return await ApplyScheduledBoundOnceAsync(requestId, now, cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                // Pekerja lain lebih dulu: baca ulang — AppliedAt yang sudah terisi dilewati.
                _dbContext.ChangeTracker.Clear();
                return await ApplyScheduledBoundOnceAsync(requestId, now, cancellationToken);
            }
        }

        private async Task<int> ApplyScheduledBoundOnceAsync(Guid requestId, DateTime now, CancellationToken cancellationToken)
        {
            _dbContext.ChangeTracker.Clear();

            var pengajuan = await _dbContext.LabValueBoundChangeRequests
                .FirstOrDefaultAsync(x => x.Id == requestId && !x.IsDelete, cancellationToken);

            if (pengajuan is null ||
                pengajuan.RequestStatus != LabBoundChangeStatus.Approved ||
                pengajuan.AppliedAt is not null ||
                pengajuan.EffectiveFrom is not DateTime mulai ||
                Utc(mulai) > now)
            {
                return 0;
            }

            var batas = await _dbContext.LabValueBounds
                .Include(x => x.Options)
                .FirstOrDefaultAsync(x => x.Id == pengajuan.ValueBoundId, cancellationToken);

            if (batas is not null)
            {
                var berlaku = await LabCriticalBoundApprovalReader.LoadInForceAsync(
                    _dbContext, [batas.Id], now, cancellationToken);

                var berubah = false;

                if (pengajuan.ProposedCriticalLow.HasValue &&
                    berlaku.TryGetValue((batas.Id, LabCriticalBoundApprovalReader.FieldCriticalLow), out var bawah))
                {
                    var nilai = ParseDecimal(bawah.Value);
                    if (batas.CriticalLow != nilai)
                    {
                        batas.CriticalLow = nilai;
                        berubah = true;
                    }
                }

                if (pengajuan.ProposedCriticalHigh.HasValue &&
                    berlaku.TryGetValue((batas.Id, LabCriticalBoundApprovalReader.FieldCriticalHigh), out var atas))
                {
                    var nilai = ParseDecimal(atas.Value);
                    if (batas.CriticalHigh != nilai)
                    {
                        batas.CriticalHigh = nilai;
                        berubah = true;
                    }
                }

                if (pengajuan.ProposedCriticalOptionCodes != null &&
                    berlaku.TryGetValue((batas.Id, LabCriticalBoundApprovalReader.FieldCriticalOptions), out var pilihanBerlaku))
                {
                    var kritis = LabCriticalBoundApprovalReader.ParseOptionCodes(pilihanBerlaku.Value);

                    foreach (var pilihan in batas.Options.Where(x => !x.IsDelete))
                    {
                        var kritisBaru = kritis.Contains(pilihan.OptionCode);
                        if (pilihan.IsCritical == kritisBaru) continue;

                        pilihan.IsCritical = kritisBaru;
                        pilihan.UpdateDateTime = now;
                        pilihan.UpdateBy = Guid.Empty;
                        berubah = true;
                    }
                }

                if (berubah)
                {
                    batas.UpdateDateTime = now;
                    batas.UpdateBy = Guid.Empty;
                }
            }

            pengajuan.AppliedAt = now;
            pengajuan.UpdateDateTime = now;
            pengajuan.UpdateBy = Guid.Empty;
            pengajuan.Version++;

            await _dbContext.SaveChangesAsync(cancellationToken);
            _dbContext.ChangeTracker.Clear();

            await _loggerService.InfoAsync(
                LogCategory,
                "LabCriticalBound.ApplyScheduled",
                $"Batas kritis terjadwal diterapkan — pengajuan {requestId}, batas nilai {pengajuan.ValueBoundId}, berlaku {Utc(mulai):O}.",
                new { RequestId = requestId, pengajuan.ValueBoundId });

            return 1;
        }

        // =================================================================
        // Pembantu
        // =================================================================

        private static decimal? ParseDecimal(string? value) =>
            !string.IsNullOrWhiteSpace(value) &&
            decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var angka)
                ? angka
                : null;

        private static string NameOf(string? displayName, string? userName, string fallback) =>
            !string.IsNullOrWhiteSpace(displayName) ? displayName.Trim()
            : !string.IsNullOrWhiteSpace(userName) ? userName.Trim()
            : fallback;

        private static string Potong(string teks, int panjang) =>
            teks.Length <= panjang ? teks : teks[..panjang];

        // SQLite (harness) membaca DateTime tanpa Kind; Npgsql timestamptz selalu UTC.
        private static DateTime Utc(DateTime t) =>
            t.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(t, DateTimeKind.Utc) : t.ToUniversalTime();
    }
}

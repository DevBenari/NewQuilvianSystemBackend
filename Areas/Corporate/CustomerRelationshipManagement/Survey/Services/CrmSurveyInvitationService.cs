using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Options;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;

/// <summary>Angka satu putaran undangan survei; tanpa data pasien.</summary>
public sealed record CrmSurveyInvitationRunResult(
    int Created,
    int Ineligible,
    int NoActiveQuestionnaire,
    int UnknownDischarge,
    int ContinuedToInpatient,
    int Cancelled,
    int Expired,
    int Sent,
    int Failed,
    int EmailDisabled,
    int Conflicts,
    bool LinkNotConfigured)
{
    public string ToSummary()
    {
        var summary =
            $"dibentuk {Created}, tidak layak {Ineligible}, tanpa kuesioner aktif {NoActiveQuestionnaire}, " +
            $"cara pulang belum diisi {UnknownDischarge}, IGD lanjut rawat inap {ContinuedToInpatient}, " +
            $"dibatalkan {Cancelled}, kedaluwarsa {Expired}, terkirim {Sent}, gagal {Failed}, email dimatikan {EmailDisabled}";
        if (Conflicts > 0)
        {
            summary += $", bentrok {Conflicts}";
        }

        return LinkNotConfigured ? summary + ", alamat halaman survei belum diatur" : summary;
    }
}

/// <summary>
/// Undangan survei kedatangan (<c>BE-CRM-121</c>; <c>FR-CRM-170</c> s.d. <c>172</c>; <c>CRM-DEC-062</c>, <c>070</c>,
/// <c>071</c>, <c>072</c>; <c>G-05</c>; <c>INT-12</c>, <c>INT-15</c>). Dijalankan langkah scheduler, urutan per putaran:
///
/// <list type="number">
/// <item><b>Bentuk</b>: kedatangan dari <see cref="CrmArrivalReader"/> menjadi undangan Menunggu dengan versi kuesioner
/// Aktif jenis kedatangannya. Pasien meninggal, bertanda Jangan dihubungi, dianonimkan, atau tidak tersedia tidak
/// diundang. Pasien tanpa email tetap diundang (masih bisa diisi lewat tablet).</item>
/// <item><b>Batalkan</b>: undangan Menunggu/Terkirim yang subjeknya kini meninggal, bertanda Jangan dihubungi, atau
/// dianonimkan menjadi Dibatalkan beserta alasannya (26.6 butir 6).</item>
/// <item><b>Kedaluwarsa</b>: Menunggu/Terkirim yang lewat <c>ExpiresAt</c>.</item>
/// <item><b>Kirim</b>: hanya di dalam jendela kirim, untuk Menunggu yang <c>ScheduledSendAt</c>-nya lewat, belum gagal
/// tiga kali dan belum pernah ditolak karena email dimatikan. Kelayakan kontak dinilai ulang tepat sebelum kirim.
/// Token baru dibuat per percobaan; hanya hash SHA-256-nya yang disimpan (<c>DSN-CRM-19</c>), token utuh hanya ada di
/// tautan email.</item>
/// </list>
///
/// Setiap tahap menyimpan pekerjaannya sendiri. Satu kedatangan satu undangan walau putaran berjalan ulang: undangan
/// yang sudah ada dilewati, dan index unik <c>EncounterId</c>/<c>InpatientEpisodeId</c> menahan sisanya.
/// </summary>
public class CrmSurveyInvitationService
{
    public const int MaxFailedEmailAttempts = 3;
    public const int TokenByteLength = 32;
    public const string EmailSubject = "Survei kepuasan pasien";

    private const int EligibilityChunkSize = 500;
    private static readonly CultureInfo Indonesian = CultureInfo.GetCultureInfo("id-ID");

    private readonly ApplicationDbContext _context;
    private readonly CrmArrivalReader _arrivalReader;
    private readonly CrmContactEligibilityService _eligibility;
    private readonly CrmEmailDispatcher _emailDispatcher;
    private readonly IOptionsMonitor<CrmSurveyOptions> _options;
    private readonly ILogger<CrmSurveyInvitationService> _logger;

    public CrmSurveyInvitationService(
        ApplicationDbContext context,
        CrmArrivalReader arrivalReader,
        CrmContactEligibilityService eligibility,
        CrmEmailDispatcher emailDispatcher,
        IOptionsMonitor<CrmSurveyOptions> options,
        ILogger<CrmSurveyInvitationService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _arrivalReader = arrivalReader ?? throw new ArgumentNullException(nameof(arrivalReader));
        _eligibility = eligibility ?? throw new ArgumentNullException(nameof(eligibility));
        _emailDispatcher = emailDispatcher ?? throw new ArgumentNullException(nameof(emailDispatcher));
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>SHA-256 heksadesimal huruf kecil dari token survei (<c>DSN-CRM-19</c>); juga dipakai halaman survei publik.</summary>
    public static string HashToken(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token.Trim()))).ToLowerInvariant();
    }

    /// <summary>Token acak 256-bit, base64url tanpa padding (43 karakter), aman di path URL.</summary>
    public static string NewToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(TokenByteLength))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

    /// <summary>Satu putaran: bentuk, batalkan, kedaluwarsa, kirim.</summary>
    public async Task<CrmSurveyInvitationRunResult> RunAsync(
        DateTime readFromUtc,
        DateTime activatedAtUtc,
        DateTime nowUtc,
        CancellationToken cancellationToken = default)
    {
        var now = CrmTime.ToUtc(nowUtc);
        var setting = await _context.MstCrmSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SettingCode == MstCrmSetting.DefaultSettingCode && !x.IsDelete, cancellationToken);
        var schedule = CrmSurveySchedule.From(setting);

        var formed = await FormAsync(readFromUtc, activatedAtUtc, now, schedule, cancellationToken);
        var cancelled = await CancelUncontactableAsync(now, cancellationToken);
        var expired = await ExpireAsync(now, cancellationToken);
        var sent = await SendDueAsync(now, schedule, cancellationToken);

        return new CrmSurveyInvitationRunResult(
            formed.Created,
            formed.Ineligible,
            formed.NoActiveQuestionnaire,
            formed.UnknownDischarge,
            formed.ContinuedToInpatient,
            cancelled + sent.Cancelled,
            expired,
            sent.Sent,
            sent.Failed,
            sent.EmailDisabled,
            sent.Conflicts,
            sent.LinkNotConfigured);
    }

    // ------------------------------------------------------------------
    // Bentuk
    // ------------------------------------------------------------------

    private sealed record FormResult(int Created, int Ineligible, int NoActiveQuestionnaire, int UnknownDischarge, int ContinuedToInpatient);

    private async Task<FormResult> FormAsync(
        DateTime readFromUtc,
        DateTime activatedAtUtc,
        DateTime now,
        CrmSurveySchedule schedule,
        CancellationToken cancellationToken)
    {
        var read = await _arrivalReader.ReadAsync(readFromUtc, activatedAtUtc, now, schedule, cancellationToken);
        if (read.Arrivals.Count == 0)
        {
            return new FormResult(0, 0, 0, read.UnknownDischargeCount, read.ContinuedToInpatientCount);
        }

        // Undangan yang sudah ada, termasuk yang dihapus lunak: index unik mencakup semua baris.
        var encounterIds = read.Arrivals.Where(x => x.EncounterId.HasValue).Select(x => x.EncounterId!.Value).ToList();
        var episodeIds = read.Arrivals.Where(x => x.InpatientEpisodeId.HasValue).Select(x => x.InpatientEpisodeId!.Value).ToList();

        var invitedEncounters = encounterIds.Count == 0
            ? new HashSet<Guid>()
            : (await _context.CrmSurveyInvitations
                .AsNoTracking()
                .Where(x => x.EncounterId != null && encounterIds.Contains(x.EncounterId.Value))
                .Select(x => x.EncounterId!.Value)
                .ToListAsync(cancellationToken)).ToHashSet();

        var invitedEpisodes = episodeIds.Count == 0
            ? new HashSet<Guid>()
            : (await _context.CrmSurveyInvitations
                .AsNoTracking()
                .Where(x => x.InpatientEpisodeId != null && episodeIds.Contains(x.InpatientEpisodeId.Value))
                .Select(x => x.InpatientEpisodeId!.Value)
                .ToListAsync(cancellationToken)).ToHashSet();

        var fresh = read.Arrivals
            .Where(x => x.EncounterId is Guid encounterId
                ? !invitedEncounters.Contains(encounterId)
                : !invitedEpisodes.Contains(x.InpatientEpisodeId!.Value))
            .ToList();

        if (fresh.Count == 0)
        {
            return new FormResult(0, 0, 0, read.UnknownDischargeCount, read.ContinuedToInpatientCount);
        }

        var eligibility = await EvaluateAsync(fresh.Select(x => x.PatientId), cancellationToken);
        var questionnaires = await _context.CrmSurveyQuestionnaires
            .AsNoTracking()
            .Where(x => x.Status == CrmQuestionnaireStatus.Active && !x.IsDelete)
            .Select(x => new { x.ArrivalType, x.Id })
            .ToListAsync(cancellationToken);
        var activeByType = questionnaires
            .GroupBy(x => x.ArrivalType)
            .ToDictionary(g => g.Key, g => g.First().Id);

        var created = 0;
        var ineligible = 0;
        var missingQuestionnaire = new Dictionary<CrmArrivalType, int>();

        foreach (var arrival in fresh)
        {
            if (BlocksInvitation(eligibility[arrival.PatientId]))
            {
                ineligible++;
                continue;
            }

            if (!activeByType.TryGetValue(arrival.ArrivalType, out var questionnaireId))
            {
                missingQuestionnaire[arrival.ArrivalType] = missingQuestionnaire.GetValueOrDefault(arrival.ArrivalType) + 1;
                continue;
            }

            _context.CrmSurveyInvitations.Add(new CrmSurveyInvitation
            {
                ArrivalType = arrival.ArrivalType,
                EncounterId = arrival.EncounterId,
                InpatientEpisodeId = arrival.InpatientEpisodeId,
                PatientId = arrival.PatientId,
                ServiceUnitId = arrival.ServiceUnitId,
                DoctorId = arrival.DoctorId,
                ArrivalCompletedAt = arrival.CompletedAt,
                DischargeType = arrival.DischargeType,
                QuestionnaireId = questionnaireId,
                // Token pembentukan tidak pernah dikirim; tautan email memakai token baru saat dikirim.
                TokenHash = HashToken(NewToken()),
                Status = CrmSurveyInvitationStatus.Pending,
                ScheduledSendAt = schedule.ScheduledSendAt(arrival.CompletedAt),
                ExpiresAt = schedule.ExpiresAt(arrival.CompletedAt),
                CreateDateTime = now
            });
            created++;
        }

        if (created > 0)
        {
            await _context.SaveChangesAsync(cancellationToken);
            _context.ChangeTracker.Clear();
        }

        foreach (var (arrivalType, count) in missingQuestionnaire)
        {
            _logger.LogWarning(
                "Undangan survei {ArrivalType} tidak dibentuk untuk {Count} kedatangan: belum ada kuesioner Aktif.",
                arrivalType, count);
        }

        return new FormResult(
            created, ineligible, missingQuestionnaire.Values.Sum(), read.UnknownDischargeCount, read.ContinuedToInpatientCount);
    }

    /// <summary>
    /// Kedatangan tidak diundang bila subjek tidak boleh dihubungi sama sekali. Tanpa email (<c>NoContactAddress</c>)
    /// tetap diundang karena masih bisa diisi lewat tablet (26.1).
    /// </summary>
    private static bool BlocksInvitation(CrmContactEligibility eligibility) =>
        !eligibility.IsAllowed && eligibility.Reason != CrmContactBlockReason.NoContactAddress;

    /// <summary>Alasan yang membatalkan undangan terbuka (state undangan v3): Jangan dihubungi, meninggal, anonimisasi.</summary>
    private static bool CancelsInvitation(CrmContactEligibility eligibility) =>
        eligibility.Reason is CrmContactBlockReason.Deceased
            or CrmContactBlockReason.DoNotContact
            or CrmContactBlockReason.Anonymized;

    private async Task<Dictionary<Guid, CrmContactEligibility>> EvaluateAsync(
        IEnumerable<Guid> patientIds,
        CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, CrmContactEligibility>();
        foreach (var chunk in patientIds.Distinct().Chunk(EligibilityChunkSize))
        {
            var evaluated = await _eligibility.EvaluatePatientsAsync(
                chunk, CrmMessageKind.Service, CrmContactChannel.Email, cancellationToken);
            foreach (var (patientId, value) in evaluated)
            {
                result[patientId] = value;
            }
        }

        return result;
    }

    // ------------------------------------------------------------------
    // Batalkan dan kedaluwarsa
    // ------------------------------------------------------------------

    private IQueryable<CrmSurveyInvitation> OpenInvitations() =>
        _context.CrmSurveyInvitations.Where(x =>
            !x.IsDelete
            && (x.Status == CrmSurveyInvitationStatus.Pending || x.Status == CrmSurveyInvitationStatus.Sent));

    private async Task<int> CancelUncontactableAsync(DateTime now, CancellationToken cancellationToken)
    {
        var patientIds = await OpenInvitations()
            .AsNoTracking()
            .Where(x => x.PatientId != null)
            .Select(x => x.PatientId!.Value)
            .Distinct()
            .ToListAsync(cancellationToken);
        if (patientIds.Count == 0)
        {
            return 0;
        }

        var eligibility = await EvaluateAsync(patientIds, cancellationToken);
        var blocked = eligibility
            .Where(x => CancelsInvitation(x.Value))
            .ToDictionary(x => x.Key, x => x.Value.Reason!.Value);
        if (blocked.Count == 0)
        {
            return 0;
        }

        var cancelled = 0;
        foreach (var chunk in blocked.Keys.Chunk(EligibilityChunkSize))
        {
            var invitations = await OpenInvitations()
                .Where(x => x.PatientId != null && chunk.Contains(x.PatientId.Value))
                .ToListAsync(cancellationToken);
            foreach (var invitation in invitations)
            {
                Cancel(invitation, blocked[invitation.PatientId!.Value], now);
                cancelled++;
            }

            await _context.SaveChangesAsync(cancellationToken);
            _context.ChangeTracker.Clear();
        }

        return cancelled;
    }

    private static void Cancel(CrmSurveyInvitation invitation, CrmContactBlockReason reason, DateTime now)
    {
        invitation.Status = CrmSurveyInvitationStatus.Cancelled;
        invitation.CancelReason = reason;
        invitation.UpdateDateTime = now;
        invitation.RowVersion = Guid.NewGuid();
    }

    private async Task<int> ExpireAsync(DateTime now, CancellationToken cancellationToken)
    {
        var invitations = await OpenInvitations()
            .Where(x => x.ExpiresAt <= now)
            .ToListAsync(cancellationToken);
        if (invitations.Count == 0)
        {
            return 0;
        }

        foreach (var invitation in invitations)
        {
            invitation.Status = CrmSurveyInvitationStatus.Expired;
            invitation.UpdateDateTime = now;
            invitation.RowVersion = Guid.NewGuid();
        }

        await _context.SaveChangesAsync(cancellationToken);
        _context.ChangeTracker.Clear();
        return invitations.Count;
    }

    // ------------------------------------------------------------------
    // Kirim
    // ------------------------------------------------------------------

    private sealed record SendResult(int Sent, int Failed, int EmailDisabled, int Cancelled, int Conflicts, bool LinkNotConfigured)
    {
        public static readonly SendResult None = new(0, 0, 0, 0, 0, false);
    }

    private async Task<SendResult> SendDueAsync(DateTime now, CrmSurveySchedule schedule, CancellationToken cancellationToken)
    {
        if (!schedule.IsWithinSendWindow(now))
        {
            return SendResult.None;
        }

        var options = _options.CurrentValue;
        var baseUrl = options.ResolvePublicSurveyBaseUrl();

        var due = await _context.CrmSurveyInvitations
            .AsNoTracking()
            .Where(x => !x.IsDelete
                && x.Status == CrmSurveyInvitationStatus.Pending
                && x.PatientId != null
                && x.ScheduledSendAt <= now
                && x.ExpiresAt > now
                && !_context.CrmEmailAttempts.Any(a =>
                    a.SourceType == CrmEmailSourceType.SurveyInvitation && a.SourceId == x.Id && !a.IsDelete
                    && a.Outcome == CrmEmailAttemptOutcome.EmailDisabled)
                && _context.CrmEmailAttempts.Count(a =>
                    a.SourceType == CrmEmailSourceType.SurveyInvitation && a.SourceId == x.Id && !a.IsDelete
                    && a.Outcome == CrmEmailAttemptOutcome.Failed) < MaxFailedEmailAttempts)
            .OrderBy(x => x.ScheduledSendAt)
            .Select(x => new { x.Id, PatientId = x.PatientId!.Value, x.ServiceUnitId })
            .Take(options.ResolveMaxEmailsPerRound())
            .ToListAsync(cancellationToken);

        if (due.Count == 0)
        {
            return SendResult.None;
        }

        if (baseUrl is null)
        {
            // Tanpa halaman survei, tautan akan mati: jangan kirim dan jangan habiskan jatah percobaan.
            _logger.LogWarning(
                "{Count} undangan survei siap dikirim, tetapi {Setting} belum diatur; email tidak dikirim.",
                due.Count, CrmSurveyOptions.SectionName + ":PublicSurveyBaseUrl");
            return SendResult.None with { LinkNotConfigured = true };
        }

        // Dinilai ulang tepat sebelum kirim (26.6 butir 6): tanda bisa dipasang sesudah undangan dibentuk.
        var eligibility = await EvaluateAsync(due.Select(x => x.PatientId), cancellationToken);
        var unitIds = due.Select(x => x.ServiceUnitId).Distinct().ToList();
        var unitNames = await _context.MstServiceUnits
            .AsNoTracking()
            .Where(x => unitIds.Contains(x.Id))
            .Select(x => new { x.Id, x.ServiceUnitName })
            .ToDictionaryAsync(x => x.Id, x => x.ServiceUnitName, cancellationToken);

        int sent = 0, failed = 0, disabled = 0, cancelled = 0, conflicts = 0;
        foreach (var item in due)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var contact = eligibility[item.PatientId];
            try
            {
                var invitation = await _context.CrmSurveyInvitations
                    .FirstOrDefaultAsync(x => x.Id == item.Id && x.Status == CrmSurveyInvitationStatus.Pending && !x.IsDelete, cancellationToken);
                if (invitation is null)
                {
                    continue;
                }

                if (CancelsInvitation(contact))
                {
                    Cancel(invitation, contact.Reason!.Value, now);
                    await _context.SaveChangesAsync(cancellationToken);
                    cancelled++;
                    continue;
                }

                if (contact.Reason == CrmContactBlockReason.SubjectUnavailable)
                {
                    // Pasien nonaktif atau digabung: tidak dikirim, undangan menunggu sampai kedaluwarsa.
                    continue;
                }

                var unitName = unitNames.GetValueOrDefault(item.ServiceUnitId) ?? "rumah sakit kami";
                string body;
                if (contact.IsAllowed)
                {
                    var token = NewToken();
                    invitation.TokenHash = HashToken(token);
                    invitation.UpdateDateTime = now;
                    invitation.RowVersion = Guid.NewGuid();
                    body = BuildBody(unitName, invitation.ArrivalCompletedAt, invitation.ExpiresAt, $"{baseUrl}/{token}");
                }
                else
                {
                    // Tanpa email: dispatcher mencatat percobaan Gagal (NoAddress), undangan tetap Menunggu.
                    body = BuildBody(unitName, invitation.ArrivalCompletedAt, invitation.ExpiresAt, "-");
                }

                // Dispatcher menyimpan percobaan bersama hash token baru dalam satu SaveChanges.
                var outcome = await _emailDispatcher.SendAsync(
                    CrmEmailSourceType.SurveyInvitation, invitation.Id, contact.ContactAddress, EmailSubject, body, now, cancellationToken);

                switch (outcome)
                {
                    case CrmEmailAttemptOutcome.Sent:
                        invitation.Status = CrmSurveyInvitationStatus.Sent;
                        invitation.SentAt = now;
                        invitation.UpdateDateTime = now;
                        invitation.RowVersion = Guid.NewGuid();
                        await _context.SaveChangesAsync(cancellationToken);
                        sent++;
                        break;
                    case CrmEmailAttemptOutcome.EmailDisabled:
                        disabled++;
                        break;
                    default:
                        failed++;
                        break;
                }
            }
            catch (DbUpdateConcurrencyException)
            {
                // Undangan berubah di tempat lain (diisi lewat tablet, kirim ulang petugas): dinilai lagi putaran berikutnya.
                conflicts++;
            }
            finally
            {
                _context.ChangeTracker.Clear();
            }
        }

        return new SendResult(sent, failed, disabled, cancelled, conflicts, false);
    }

    /// <summary>Isi email tanpa nama pasien dan tanpa isi klinis (<c>NFR-017</c>).</summary>
    public static string BuildBody(string serviceUnitName, DateTime arrivalCompletedAtUtc, DateTime expiresAtUtc, string link)
    {
        var arrivalDate = CrmTime.ToUtc(arrivalCompletedAtUtc).Add(CrmTime.WibOffset).ToString("d MMMM yyyy", Indonesian);
        var expiresAt = CrmTime.ToUtc(expiresAtUtc).Add(CrmTime.WibOffset).ToString("d MMMM yyyy 'pukul' HH.mm", Indonesian);

        return
            $"Terima kasih telah berkunjung ke {serviceUnitName} pada {arrivalDate}.\n\n" +
            "Kami ingin mendengar pengalaman Anda. Mohon luangkan waktu sekitar 3 menit untuk mengisi survei kepuasan " +
            "melalui tautan berikut:\n" +
            $"{link}\n\n" +
            $"Tautan berlaku sampai {expiresAt} WIB dan hanya dapat dipakai sekali.\n" +
            "Email ini dikirim otomatis, mohon tidak dibalas.";
    }
}

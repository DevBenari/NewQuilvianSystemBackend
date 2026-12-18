using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;

/// <summary>
/// Jawaban survei dari tautan publik bertoken (<c>BE-CRM-122</c>; <c>FR-CRM-173</c>, <c>175</c>, <c>177</c>; <c>J14</c>;
/// <c>INT-17</c>; <c>VAL-45</c> s.d. <c>47</c>; <c>DSN-CRM-19</c>).
///
/// <list type="bullet">
/// <item><b>Token</b> dicocokkan lewat hash SHA-256 (<see cref="CrmSurveyInvitationService.HashToken"/>); token utuh tidak
/// pernah disimpan maupun ditulis ke log.</item>
/// <item><b>Tautan berlaku</b> bila undangan Menunggu atau Terkirim, belum lewat <c>ExpiresAt</c>, belum dianonimkan, dan
/// subjeknya tidak meninggal atau bertanda Jangan dihubungi. Selain itu, termasuk token yang tidak dikenal, jawabannya sama:
/// 404 <see cref="InvalidLinkMessage"/>, sehingga penebak tidak dapat membedakan keadaan token.</item>
/// <item><b>Satu kedatangan satu jawaban</b> (<c>INV-CRM-14</c>): jawaban dan perubahan undangan menjadi Diisi disimpan
/// dalam satu <c>SaveChanges</c>. Pengiriman ganda yang berpacu ditahan index unik <c>InvitationId</c> dan token konkurensi
/// undangan; yang kalah mendapat 404 yang sama.</item>
/// <item><b>Skor</b> dihitung <see cref="CrmSurveyScoring"/> dengan ambang <c>MstCrmSetting</c> <c>DEFAULT</c>.</item>
/// </list>
/// </summary>
public class CrmSurveyResponseService
{
    public const string InvalidLinkMessage = "Tautan survei tidak berlaku. Terima kasih atas waktu Anda.";
    public const string RequiredAnswerMessage = "Mohon jawab semua pertanyaan bertanda bintang.";
    public const string InvalidAnswerMessage = "Nilai jawaban tidak sah.";
    public const string SubmittedMessage = "Terima kasih. Jawaban survei Anda sudah kami terima.";

    public const int MaxTextLength = 2000;
    public const int LikertMin = 1;
    public const int LikertMax = 4;
    public const int NpsMin = 0;
    public const int NpsMax = 10;

    /// <summary>Token sah selalu 43 karakter; batas ini hanya menolak masukan yang jelas bukan token sebelum di-hash.</summary>
    private const int MaxTokenLength = 128;

    private const string LogCategory = "Corporate.CustomerRelationshipManagement.Survey";

    private readonly ApplicationDbContext _context;
    private readonly CrmContactEligibilityService _eligibility;
    private readonly HospitalSiteProfileQueryService _hospitalSites;
    private readonly LoggerService _loggerService;
    private readonly ILogger<CrmSurveyResponseService> _logger;
    private readonly TimeProvider _timeProvider;

    public CrmSurveyResponseService(
        ApplicationDbContext context,
        CrmContactEligibilityService eligibility,
        HospitalSiteProfileQueryService hospitalSites,
        LoggerService loggerService,
        ILogger<CrmSurveyResponseService> logger,
        TimeProvider? timeProvider = null)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _eligibility = eligibility ?? throw new ArgumentNullException(nameof(eligibility));
        _hospitalSites = hospitalSites ?? throw new ArgumentNullException(nameof(hospitalSites));
        _loggerService = loggerService ?? throw new ArgumentNullException(nameof(loggerService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    /// <summary>Formulir survei untuk token; 404 <see cref="InvalidLinkMessage"/> bila tautan tidak berlaku.</summary>
    public async Task<CrmSurveyFormResponse> GetPublicFormAsync(string? token, CancellationToken cancellationToken = default)
    {
        var invitation = await FindOpenInvitationAsync(token, Now(), tracking: false, cancellationToken)
            ?? throw new CrmNotFoundException(InvalidLinkMessage);

        var questions = await QuestionsAsync(invitation.QuestionnaireId, cancellationToken);
        var unitName = await _context.MstServiceUnits
            .AsNoTracking()
            .Where(x => x.Id == invitation.ServiceUnitId)
            .Select(x => x.ServiceUnitName)
            .FirstOrDefaultAsync(cancellationToken);
        var hospital = await _hospitalSites.GetMainSiteProfileAsync(cancellationToken);

        return new CrmSurveyFormResponse
        {
            HospitalName = hospital.IsAvailable ? hospital.SiteName : null,
            ServiceUnitName = unitName ?? string.Empty,
            ArrivalType = invitation.ArrivalType,
            ArrivalTypeLabel = CrmSurveyLabels.ArrivalType(invitation.ArrivalType),
            ArrivalDate = CrmTime.WibDate(invitation.ArrivalCompletedAt),
            ExpiresAt = CrmTime.ToUtc(invitation.ExpiresAt),
            Questions = questions.Select(ToFormQuestion).ToList()
        };
    }

    /// <summary>
    /// Terima jawaban lewat tautan email. <paramref name="auditPath"/> adalah path permintaan yang sudah disamarkan; dipakai
    /// sebagai path di log audit agar token tidak ikut tercatat.
    /// </summary>
    public async Task<CrmSurveySubmittedResponse> SubmitPublicAsync(
        string? token,
        SubmitCrmSurveyRequest? request,
        string auditPath,
        CancellationToken cancellationToken = default)
    {
        var now = Now();

        // Token dinilai lebih dulu: isian tidak divalidasi untuk tautan yang tidak berlaku.
        var invitation = await FindOpenInvitationAsync(token, now, tracking: true, cancellationToken)
            ?? throw new CrmNotFoundException(InvalidLinkMessage);

        var questions = await QuestionsAsync(invitation.QuestionnaireId, cancellationToken);
        var answers = ValidateAnswers(questions, request?.Answers);

        var setting = await _context.MstCrmSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.SettingCode == MstCrmSetting.DefaultSettingCode && !x.IsDelete, cancellationToken)
            ?? new MstCrmSetting();

        var elementValues = answers
            .Where(x => x.Question.AnswerType == CrmSurveyAnswerType.Likert && x.Question.IkmElementNumber != null)
            .Select(x => x.LikertValue!.Value)
            .ToList();
        var npsScore = answers.FirstOrDefault(x => x.Question.AnswerType == CrmSurveyAnswerType.Nps)?.NpsValue;

        var response = new CrmSurveyResponse
        {
            InvitationId = invitation.Id,
            QuestionnaireId = invitation.QuestionnaireId,
            FillChannel = CrmSurveyFillChannel.EmailLink,
            SubmittedAt = now,
            ArrivalType = invitation.ArrivalType,
            ServiceUnitId = invitation.ServiceUnitId,
            ArrivalDate = CrmTime.WibDate(invitation.ArrivalCompletedAt),
            NpsScore = npsScore,
            IkmScore = CrmSurveyScoring.ResponseIkm(elementValues),
            IsLowScore = CrmSurveyScoring.IsLowScore(npsScore, elementValues, setting.LowNpsMax, setting.LowIkmItemMax),
            CreateDateTime = now
        };
        foreach (var answer in answers)
        {
            response.Answers.Add(new CrmSurveyAnswer
            {
                QuestionId = answer.Question.Id,
                LikertValue = answer.LikertValue,
                NpsValue = answer.NpsValue,
                TextValue = answer.TextValue,
                CreateDateTime = now
            });
        }

        invitation.Status = CrmSurveyInvitationStatus.Completed;
        invitation.CompletedAt = now;
        invitation.UpdateDateTime = now;
        invitation.RowVersion = Guid.NewGuid();
        _context.CrmSurveyResponses.Add(response);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            // Pengiriman lain menang (jawaban kedua, isi lewat tablet, atau token diganti kirim ulang): tautan ini sudah
            // tidak berlaku, jawabannya sama dengan token tidak dikenal. Galat lain diteruskan.
            _context.ChangeTracker.Clear();
            if (await FindOpenInvitationAsync(token, now, tracking: false, cancellationToken) is null)
            {
                throw new CrmNotFoundException(InvalidLinkMessage);
            }

            throw new InvalidOperationException("Jawaban survei gagal disimpan.", exception);
        }

        await AuditSubmittedAsync(invitation.Id, response.Id, auditPath);

        return new CrmSurveySubmittedResponse { SubmittedAt = now, Message = SubmittedMessage };
    }

    // ------------------------------------------------------------------
    // Token dan undangan
    // ------------------------------------------------------------------

    private async Task<CrmSurveyInvitation?> FindOpenInvitationAsync(
        string? token,
        DateTime now,
        bool tracking,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token) || token.Length > MaxTokenLength)
        {
            return null;
        }

        var tokenHash = CrmSurveyInvitationService.HashToken(token);
        var query = _context.CrmSurveyInvitations.Where(x => x.TokenHash == tokenHash && !x.IsDelete);
        var invitation = await (tracking ? query : query.AsNoTracking()).FirstOrDefaultAsync(cancellationToken);

        if (invitation is null
            || invitation.Status is not (CrmSurveyInvitationStatus.Pending or CrmSurveyInvitationStatus.Sent)
            || CrmTime.ToUtc(invitation.ExpiresAt) <= now
            || invitation.PatientId is null)
        {
            return null;
        }

        if (await _context.CrmSurveyResponses.AnyAsync(x => x.InvitationId == invitation.Id, cancellationToken))
        {
            return null;
        }

        // Tanda bisa dipasang sesudah email terkirim dan sebelum scheduler membatalkan undangannya (26.6 butir 6).
        var contact = await _eligibility.EvaluatePatientAsync(
            invitation.PatientId.Value, CrmMessageKind.Service, CrmContactChannel.Email, cancellationToken);
        if (contact.Reason is CrmContactBlockReason.Deceased or CrmContactBlockReason.DoNotContact or CrmContactBlockReason.Anonymized)
        {
            return null;
        }

        return invitation;
    }

    private Task<List<CrmSurveyQuestion>> QuestionsAsync(Guid questionnaireId, CancellationToken cancellationToken) =>
        _context.CrmSurveyQuestions
            .AsNoTracking()
            .Where(x => x.QuestionnaireId == questionnaireId && !x.IsDelete)
            .OrderBy(x => x.QuestionNumber)
            .ToListAsync(cancellationToken);

    // ------------------------------------------------------------------
    // Validasi (VAL-46, VAL-47)
    // ------------------------------------------------------------------

    private sealed record ValidAnswer(CrmSurveyQuestion Question, int? LikertValue, int? NpsValue, string? TextValue);

    private static List<ValidAnswer> ValidateAnswers(List<CrmSurveyQuestion> questions, List<CrmSurveyAnswerRequest>? submitted)
    {
        var byId = questions.ToDictionary(x => x.Id);
        var invalid = new List<CrmFieldError>();
        var accepted = new Dictionary<Guid, ValidAnswer>();

        var items = submitted ?? [];
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            var field = $"answers[{i}]";
            if (item is null || !byId.TryGetValue(item.QuestionId, out var question) || accepted.ContainsKey(question.Id))
            {
                // Pertanyaan bukan milik versi kuesioner undangan ini, atau dijawab dua kali.
                invalid.Add(new CrmFieldError(field, InvalidAnswerMessage));
                continue;
            }

            var text = string.IsNullOrWhiteSpace(item.TextValue) ? null : item.TextValue.Trim();
            ValidAnswer? answer = question.AnswerType switch
            {
                CrmSurveyAnswerType.Likert when item.NpsValue is null && text is null
                    && (item.LikertValue is null || item.LikertValue is >= LikertMin and <= LikertMax)
                    => new ValidAnswer(question, item.LikertValue, null, null),
                CrmSurveyAnswerType.Nps when item.LikertValue is null && text is null
                    && (item.NpsValue is null || item.NpsValue is >= NpsMin and <= NpsMax)
                    => new ValidAnswer(question, null, item.NpsValue, null),
                CrmSurveyAnswerType.FreeText when item.LikertValue is null && item.NpsValue is null
                    && (text is null || text.Length <= MaxTextLength)
                    => new ValidAnswer(question, null, null, text),
                _ => null
            };

            if (answer is null)
            {
                invalid.Add(new CrmFieldError(field, InvalidAnswerMessage));
                continue;
            }

            if (answer.LikertValue is not null || answer.NpsValue is not null || answer.TextValue is not null)
            {
                accepted[question.Id] = answer;
            }
        }

        if (invalid.Count > 0)
        {
            throw new CrmValidationException("VAL-47", InvalidAnswerMessage, invalid);
        }

        var missing = questions
            .Where(x => x.IsRequired && !accepted.ContainsKey(x.Id))
            .Select(x => new CrmFieldError($"questions[{x.QuestionNumber}]", RequiredAnswerMessage))
            .ToList();
        if (missing.Count > 0)
        {
            throw new CrmValidationException("VAL-46", RequiredAnswerMessage, missing);
        }

        return questions.Where(x => accepted.ContainsKey(x.Id)).Select(x => accepted[x.Id]).ToList();
    }

    private static CrmSurveyFormQuestionResponse ToFormQuestion(CrmSurveyQuestion question) => new()
    {
        QuestionId = question.Id,
        QuestionNumber = question.QuestionNumber,
        QuestionText = question.QuestionText,
        AnswerType = question.AnswerType,
        AnswerTypeLabel = CrmSurveyLabels.AnswerType(question.AnswerType),
        IsRequired = question.IsRequired,
        MinValue = question.AnswerType switch
        {
            CrmSurveyAnswerType.Likert => LikertMin,
            CrmSurveyAnswerType.Nps => NpsMin,
            _ => null
        },
        MaxValue = question.AnswerType switch
        {
            CrmSurveyAnswerType.Likert => LikertMax,
            CrmSurveyAnswerType.Nps => NpsMax,
            _ => null
        },
        MaxLength = question.AnswerType == CrmSurveyAnswerType.FreeText ? MaxTextLength : null
    };

    // ------------------------------------------------------------------
    // Audit
    // ------------------------------------------------------------------

    /// <summary>
    /// Audit survei publik: <c>InvitationId</c> dan saluran saja; tanpa token, path asli, IP, maupun isi jawaban
    /// (matriks izin dan audit <c>v3</c>). Scope <c>RequestPath</c> menimpa scope hosting ASP.NET Core, yang mencatat path
    /// asli berisi token pada setiap log selama permintaan.
    /// </summary>
    private async Task AuditSubmittedAsync(Guid invitationId, Guid responseId, string auditPath)
    {
        using var scope = _logger.BeginScope(new Dictionary<string, object?>
        {
            ["RequestPath"] = auditPath,
            ["Path"] = auditPath
        });

        await _loggerService.AuditAsync(
            LogCategory,
            "SubmitPublicResponse",
            $"Jawaban survei diterima. InvitationId={invitationId}, ResponseId={responseId}, Saluran=Tautan email.",
            new { Path = auditPath, Ip = "-" });
    }

    private DateTime Now() => _timeProvider.GetUtcNow().UtcDateTime;
}

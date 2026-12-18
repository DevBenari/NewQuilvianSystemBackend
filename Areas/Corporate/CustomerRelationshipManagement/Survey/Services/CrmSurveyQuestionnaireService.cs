using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Services;

/// <summary>
/// Kuesioner survei berversi (<c>BE-CRM-120</c>, <c>02-backend-architecture.md</c> 24.3 dan 24.6): susun Draf, ubah Draf,
/// aktifkan, gantikan.
///
/// <para>
/// <b>Versi yang sudah dipakai tidak berubah</b> (<c>INV-CRM-26</c>, <c>VAL-48</c>): hanya Draf tanpa jawaban yang dapat
/// diubah. Perubahan pada versi Aktif atau Digantikan dibuat sebagai versi baru (salin), sehingga jawaban lama tetap menunjuk
/// versi yang dipakai saat diisi (<c>AC-P6-09</c>).
/// </para>
///
/// <para>
/// <b>Satu versi Aktif per jenis kedatangan</b> (<c>INV-CRM-27</c>): aktivasi mengubah versi Aktif lama menjadi Digantikan
/// dalam transaksi yang sama. Versi lama disimpan lebih dulu karena index unik tersaring PostgreSQL diperiksa per baris;
/// dua aktivasi serentak ditahan index itu atau <c>RowVersion</c> versi lama, dan dijawab 409.
/// </para>
/// </summary>
public sealed partial class CrmSurveyQuestionnaireService
{
    private const string LogCategory = "Corporate.CustomerRelationshipManagement.Survey";

    public const int QuestionnaireCodeMaxLength = 30;
    public const int QuestionnaireNameMaxLength = 150;
    public const int QuestionCodeMaxLength = 20;
    public const int QuestionTextMaxLength = 500;
    public const int MaxQuestions = 50;
    public const int MinIkmElement = 1;
    public const int MaxIkmElement = 9;

    public const string InputErrorCode = "VAL-INPUT";

    /// <summary><c>VAL-48</c>: versi yang sudah dipakai (Aktif, Digantikan, atau punya jawaban) tidak diubah.</summary>
    public const string QuestionnaireInUseMessage = "Kuesioner ini sudah dipakai. Buat versi baru untuk perubahan.";

    public const string StaleRowVersionMessage = "Data ini baru saja diubah petugas lain. Muat ulang lalu coba lagi.";
    public const string AlreadyActiveMessage = "Versi ini sudah Aktif.";
    public const string SupersededCannotActivateMessage = "Versi yang sudah digantikan tidak dapat diaktifkan lagi. Salin versi ini menjadi Draf baru bila isinya ingin dipakai.";
    public const string NoQuestionMessage = "Kuesioner belum punya pertanyaan. Tambahkan pertanyaan sebelum mengaktifkan.";
    public const string MultipleNpsMessage = "Kuesioner hanya boleh punya satu pertanyaan NPS.";

    private readonly ApplicationDbContext _context;
    private readonly LoggerService _loggerService;
    private readonly TimeProvider _timeProvider;

    public CrmSurveyQuestionnaireService(ApplicationDbContext context, LoggerService loggerService, TimeProvider? timeProvider = null)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _loggerService = loggerService ?? throw new ArgumentNullException(nameof(loggerService));
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    // =================================================================
    // Baca
    // =================================================================

    public async Task<List<CrmQuestionnaireListItemResponse>> ListAsync(CrmQuestionnaireListQuery? query, CancellationToken cancellationToken = default)
    {
        var source = _context.CrmSurveyQuestionnaires.AsNoTracking().Where(x => !x.IsDelete);
        if (query?.ArrivalType is CrmArrivalType arrivalType)
        {
            source = source.Where(x => x.ArrivalType == arrivalType);
        }

        if (query?.Status is CrmQuestionnaireStatus status)
        {
            source = source.Where(x => x.Status == status);
        }

        var rows = await source
            .OrderBy(x => x.ArrivalType)
            .ThenBy(x => x.QuestionnaireCode)
            .ThenByDescending(x => x.VersionNumber)
            .Select(x => new
            {
                Questionnaire = x,
                QuestionCount = x.Questions.Count(q => !q.IsDelete),
                ResponseCount = _context.CrmSurveyResponses.Count(r => r.QuestionnaireId == x.Id && !r.IsDelete)
            })
            .ToListAsync(cancellationToken);

        return rows.Select(x => Fill(new CrmQuestionnaireListItemResponse(), x.Questionnaire, x.QuestionCount, x.ResponseCount)).ToList();
    }

    public async Task<CrmQuestionnaireDetailResponse> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var questionnaire = await _context.CrmSurveyQuestionnaires.AsNoTracking()
            .Include(x => x.Questions.Where(q => !q.IsDelete))
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
            ?? throw NotFound();

        var responseCount = await CountResponsesAsync(id, cancellationToken);
        var questions = questionnaire.Questions.OrderBy(x => x.QuestionNumber).ToList();
        var detail = Fill(new CrmQuestionnaireDetailResponse(), questionnaire, questions.Count, responseCount);
        detail.ActivatedByUserId = questionnaire.ActivatedByUserId;
        detail.Questions = questions.Select(x => new CrmQuestionnaireQuestionResponse
        {
            Id = x.Id,
            QuestionNumber = x.QuestionNumber,
            QuestionCode = x.QuestionCode,
            QuestionText = x.QuestionText,
            AnswerType = x.AnswerType,
            AnswerTypeName = CrmSurveyLabels.AnswerType(x.AnswerType),
            IkmElementNumber = x.IkmElementNumber,
            IsRequired = x.IsRequired
        }).ToList();
        return detail;
    }

    // =================================================================
    // Perintah
    // =================================================================

    public async Task<CrmQuestionnaireDetailResponse> CreateAsync(
        CreateCrmQuestionnaireRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        CrmSurveyQuestionnaire? source = null;
        if (request.CopyFromQuestionnaireId is Guid sourceId)
        {
            source = await _context.CrmSurveyQuestionnaires.AsNoTracking()
                .Include(x => x.Questions.Where(q => !q.IsDelete))
                .FirstOrDefaultAsync(x => x.Id == sourceId && !x.IsDelete, cancellationToken)
                ?? throw new CrmNotFoundException("Kuesioner sumber tidak ditemukan.");
        }

        var errors = new List<CrmFieldError>();
        var code = string.IsNullOrWhiteSpace(request.QuestionnaireCode) && source is not null
            ? source.QuestionnaireCode
            : ValidateCode(request.QuestionnaireCode, errors);
        var name = string.IsNullOrWhiteSpace(request.QuestionnaireName) && source is not null
            ? source.QuestionnaireName
            : ValidateName(request.QuestionnaireName, errors);

        var arrivalType = request.ArrivalType ?? source?.ArrivalType;
        if (arrivalType is not CrmArrivalType arrival || !Enum.IsDefined(arrival))
        {
            errors.Add(new CrmFieldError(nameof(request.ArrivalType), "Jenis kedatangan wajib Rawat jalan, IGD, Rawat inap, atau MCU."));
            arrival = default;
        }

        var questions = request.Questions is null && source is not null
            ? source.Questions.OrderBy(x => x.QuestionNumber).Select(QuestionDraft.From).ToList()
            : ValidateQuestions(request.Questions, errors);
        ThrowIfInvalid(errors);

        var versions = await _context.CrmSurveyQuestionnaires.AsNoTracking()
            .Where(x => x.QuestionnaireCode == code)
            .Select(x => new { x.ArrivalType, x.VersionNumber })
            .ToListAsync(cancellationToken);
        if (versions.FirstOrDefault(x => x.ArrivalType != arrival) is { } other)
        {
            throw new CrmValidationException(InputErrorCode, $"Kode kuesioner {code} dipakai untuk {CrmSurveyLabels.ArrivalType(other.ArrivalType)}. Pakai kode lain untuk {CrmSurveyLabels.ArrivalType(arrival)}.",
                [new CrmFieldError(nameof(request.QuestionnaireCode), $"Kode kuesioner {code} dipakai untuk {CrmSurveyLabels.ArrivalType(other.ArrivalType)}.")]);
        }

        var now = Now();
        var questionnaire = new CrmSurveyQuestionnaire
        {
            QuestionnaireCode = code!,
            VersionNumber = versions.Count == 0 ? 1 : versions.Max(x => x.VersionNumber) + 1,
            QuestionnaireName = name!,
            ArrivalType = arrival,
            Status = CrmQuestionnaireStatus.Draft,
            CreateDateTime = now,
            CreateBy = actorUserId
        };
        AddQuestions(questionnaire, questions, actorUserId, now);
        _context.CrmSurveyQuestionnaires.Add(questionnaire);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            // Dua Draf serentak untuk kode yang sama berebut nomor versi; index unik kode + versi menahan yang kedua.
            _context.ChangeTracker.Clear();
            throw new CrmConflictException($"Versi baru kuesioner {code} baru saja dibuat petugas lain. Muat ulang lalu coba lagi.", exception);
        }

        await AuditAsync(
            "SurveyQuestionnaire.Create",
            $"Kuesioner {Describe(questionnaire)} ({questionnaire.Id}) dibuat sebagai Draf, {questions.Count} pertanyaan" +
            (source is null ? "." : $", menyalin {source.QuestionnaireCode} v{source.VersionNumber}."));

        return await GetAsync(questionnaire.Id, cancellationToken);
    }

    public async Task<CrmQuestionnaireDetailResponse> UpdateAsync(
        Guid id,
        UpdateCrmQuestionnaireRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var questionnaire = await _context.CrmSurveyQuestionnaires
            .Include(x => x.Questions.Where(q => !q.IsDelete))
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
            ?? throw NotFound();

        if (questionnaire.Status != CrmQuestionnaireStatus.Draft || await CountResponsesAsync(id, cancellationToken) > 0)
        {
            throw new CrmConflictException(QuestionnaireInUseMessage);
        }

        if (questionnaire.RowVersion != request.ExpectedRowVersion)
        {
            throw new CrmConflictException(StaleRowVersionMessage);
        }

        var errors = new List<CrmFieldError>();
        var name = ValidateName(request.QuestionnaireName, errors);
        var questions = request.Questions is null ? null : ValidateQuestions(request.Questions, errors);
        ThrowIfInvalid(errors);

        var beforeName = questionnaire.QuestionnaireName;
        var beforeCount = questionnaire.Questions.Count;
        var now = Now();

        questionnaire.QuestionnaireName = name!;
        questionnaire.RowVersion = Guid.NewGuid();
        questionnaire.UpdateDateTime = now;
        questionnaire.UpdateBy = actorUserId;

        // Pertanyaan Draf belum pernah dijawab (diperiksa di atas), sehingga diganti utuh. Hapus disimpan lebih dulu agar
        // kode yang dipakai lagi tidak bentrok dengan index unik (QuestionnaireId, QuestionCode). Questions kosong (null)
        // = pertanyaan tidak diubah.
        await using (var transaction = await _context.Database.BeginTransactionAsync(cancellationToken))
        {
            try
            {
                if (questions is not null)
                {
                    _context.CrmSurveyQuestions.RemoveRange(questionnaire.Questions);
                }

                await _context.SaveChangesAsync(cancellationToken);

                if (questions is not null)
                {
                    questionnaire.Questions.Clear();
                    AddQuestions(questionnaire, questions, actorUserId, now);
                    await _context.SaveChangesAsync(cancellationToken);
                }

                await transaction.CommitAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException exception)
            {
                _context.ChangeTracker.Clear();
                throw new CrmConflictException(StaleRowVersionMessage, exception);
            }
        }

        await AuditAsync(
            "SurveyQuestionnaire.Update",
            $"Draf kuesioner {Describe(questionnaire)} ({questionnaire.Id}) diubah: " +
            (beforeName == questionnaire.QuestionnaireName ? "nama tetap" : "nama diganti") +
            (questions is null ? ", pertanyaan tidak diubah." : $", pertanyaan {beforeCount} → {questions.Count}."));

        return await GetAsync(questionnaire.Id, cancellationToken);
    }

    public async Task<CrmQuestionnaireDetailResponse> ActivateAsync(
        Guid id,
        Guid expectedRowVersion,
        Guid actorUserId,
        CancellationToken cancellationToken = default)
    {
        var questionnaire = await _context.CrmSurveyQuestionnaires
            .Include(x => x.Questions.Where(q => !q.IsDelete))
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
            ?? throw NotFound();

        switch (questionnaire.Status)
        {
            case CrmQuestionnaireStatus.Active:
                throw new CrmConflictException(AlreadyActiveMessage);
            case CrmQuestionnaireStatus.Superseded:
                throw new CrmConflictException(SupersededCannotActivateMessage);
        }

        if (questionnaire.RowVersion != expectedRowVersion)
        {
            throw new CrmConflictException(StaleRowVersionMessage);
        }

        EnsureActivatable(questionnaire.Questions);

        var previous = await _context.CrmSurveyQuestionnaires
            .Where(x => x.ArrivalType == questionnaire.ArrivalType && x.Status == CrmQuestionnaireStatus.Active && x.Id != id && !x.IsDelete)
            .ToListAsync(cancellationToken);
        var now = Now();

        await using (var transaction = await _context.Database.BeginTransactionAsync(cancellationToken))
        {
            try
            {
                if (previous.Count > 0)
                {
                    foreach (var old in previous)
                    {
                        old.Status = CrmQuestionnaireStatus.Superseded;
                        old.RowVersion = Guid.NewGuid();
                        old.UpdateDateTime = now;
                        old.UpdateBy = actorUserId;
                    }

                    // Versi lama lepas dari status Aktif lebih dulu: index unik tersaring per jenis kedatangan diperiksa per baris.
                    await _context.SaveChangesAsync(cancellationToken);
                }

                questionnaire.Status = CrmQuestionnaireStatus.Active;
                questionnaire.ActivatedAt = now;
                questionnaire.ActivatedByUserId = actorUserId;
                questionnaire.RowVersion = Guid.NewGuid();
                questionnaire.UpdateDateTime = now;
                questionnaire.UpdateBy = actorUserId;
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException exception)
            {
                _context.ChangeTracker.Clear();
                throw new CrmConflictException(StaleRowVersionMessage, exception);
            }
            catch (DbUpdateException exception)
            {
                // Aktivasi lain untuk jenis kedatangan yang sama masuk lebih dulu (index unik tersaring, INV-CRM-27).
                _context.ChangeTracker.Clear();
                throw new CrmConflictException(
                    $"Kuesioner Aktif untuk {CrmSurveyLabels.ArrivalType(questionnaire.ArrivalType)} baru saja diganti petugas lain. Muat ulang lalu coba lagi.",
                    exception);
            }
        }

        await AuditAsync(
            "SurveyQuestionnaire.Activate",
            $"Kuesioner {Describe(questionnaire)} ({questionnaire.Id}) diaktifkan" +
            (previous.Count == 0
                ? "; sebelumnya belum ada versi Aktif."
                : $"; {string.Join(", ", previous.Select(x => $"{x.QuestionnaireCode} v{x.VersionNumber}"))} menjadi Digantikan."));

        return await GetAsync(questionnaire.Id, cancellationToken);
    }

    // =================================================================
    // Bantuan
    // =================================================================

    /// <summary><c>VAL-48</c>: Draf yang diaktifkan punya pertanyaan, nomor unsur IKM unik, dan paling banyak satu NPS.</summary>
    private static void EnsureActivatable(ICollection<CrmSurveyQuestion> questions)
    {
        if (questions.Count == 0)
        {
            throw new CrmConflictException(NoQuestionMessage);
        }

        var duplicate = questions
            .Where(x => x.IkmElementNumber is not null)
            .GroupBy(x => x.IkmElementNumber!.Value)
            .Where(x => x.Count() > 1)
            .OrderBy(x => x.Key)
            .FirstOrDefault();
        if (duplicate is not null)
        {
            var codes = string.Join(", ", duplicate.OrderBy(x => x.QuestionNumber).Select(x => x.QuestionCode));
            throw new CrmConflictException($"Nomor unsur IKM {duplicate.Key} dipakai lebih dari satu pertanyaan ({codes}). Setiap unsur hanya boleh satu pertanyaan.");
        }

        if (questions.Count(x => x.AnswerType == CrmSurveyAnswerType.Nps) > 1)
        {
            throw new CrmConflictException(MultipleNpsMessage);
        }
    }

    private static string? ValidateCode(string? value, List<CrmFieldError> errors)
    {
        var code = value?.Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(code) || !QuestionnaireCodePattern().IsMatch(code))
        {
            errors.Add(new CrmFieldError(
                nameof(CreateCrmQuestionnaireRequest.QuestionnaireCode),
                $"Kode kuesioner wajib 1–{QuestionnaireCodeMaxLength} huruf besar, angka, garis bawah, atau tanda hubung."));
            return null;
        }

        return code;
    }

    private static string? ValidateName(string? value, List<CrmFieldError> errors)
    {
        var name = value?.Trim();
        if (string.IsNullOrEmpty(name) || name.Length > QuestionnaireNameMaxLength)
        {
            errors.Add(new CrmFieldError(
                nameof(CreateCrmQuestionnaireRequest.QuestionnaireName),
                $"Nama kuesioner wajib diisi, paling panjang {QuestionnaireNameMaxLength} karakter."));
            return null;
        }

        return name;
    }

    private static List<QuestionDraft> ValidateQuestions(List<CrmQuestionnaireQuestionRequest>? requests, List<CrmFieldError> errors)
    {
        var result = new List<QuestionDraft>();
        if (requests is null)
        {
            return result;
        }

        const string field = nameof(UpdateCrmQuestionnaireRequest.Questions);
        if (requests.Count > MaxQuestions)
        {
            errors.Add(new CrmFieldError(field, $"Kuesioner paling banyak {MaxQuestions} pertanyaan."));
            return result;
        }

        var codes = new HashSet<string>(StringComparer.Ordinal);
        for (var index = 0; index < requests.Count; index++)
        {
            var request = requests[index];
            var prefix = $"{field}[{index}]";
            var number = index + 1;
            if (request is null)
            {
                errors.Add(new CrmFieldError(prefix, $"Pertanyaan {number} kosong."));
                continue;
            }

            var code = request.QuestionCode?.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(code) || !QuestionCodePattern().IsMatch(code))
            {
                errors.Add(new CrmFieldError($"{prefix}.{nameof(request.QuestionCode)}", $"Kode pertanyaan {number} wajib 1–{QuestionCodeMaxLength} huruf besar, angka, garis bawah, atau tanda hubung."));
            }
            else if (!codes.Add(code))
            {
                errors.Add(new CrmFieldError($"{prefix}.{nameof(request.QuestionCode)}", $"Kode pertanyaan {code} dipakai lebih dari sekali."));
            }

            var text = request.QuestionText?.Trim();
            if (string.IsNullOrEmpty(text) || text.Length > QuestionTextMaxLength)
            {
                errors.Add(new CrmFieldError($"{prefix}.{nameof(request.QuestionText)}", $"Teks pertanyaan {number} wajib diisi, paling panjang {QuestionTextMaxLength} karakter."));
            }

            if (!Enum.IsDefined(request.AnswerType))
            {
                errors.Add(new CrmFieldError($"{prefix}.{nameof(request.AnswerType)}", $"Jenis jawaban pertanyaan {number} wajib Skala 1–4, NPS 0–10, atau Isian bebas."));
            }
            else if (request.IkmElementNumber is int element)
            {
                if (request.AnswerType != CrmSurveyAnswerType.Likert)
                {
                    errors.Add(new CrmFieldError($"{prefix}.{nameof(request.IkmElementNumber)}", $"Nomor unsur IKM hanya untuk pertanyaan Skala 1–4 (pertanyaan {number})."));
                }
                else if (element is < MinIkmElement or > MaxIkmElement)
                {
                    errors.Add(new CrmFieldError($"{prefix}.{nameof(request.IkmElementNumber)}", $"Nomor unsur IKM pertanyaan {number} harus {MinIkmElement}–{MaxIkmElement}."));
                }
            }

            result.Add(new QuestionDraft(code ?? string.Empty, text ?? string.Empty, request.AnswerType, request.IkmElementNumber, request.IsRequired));
        }

        return result;
    }

    private static void ThrowIfInvalid(List<CrmFieldError> errors)
    {
        if (errors.Count > 0)
        {
            throw new CrmValidationException(InputErrorCode, errors[0].Message, errors);
        }
    }

    /// <summary>
    /// Pertanyaan baru didaftarkan langsung sebagai <c>Added</c>. Ditambahkan lewat koleksi kuesioner yang sudah dilacak saja,
    /// EF menganggap baris ber-<c>Id</c> terisi sebagai baris lama dan menulis UPDATE (0 baris, konflik palsu). Pertanyaan yang
    /// tercatat dua kali di koleksi membuat aktivasi melihat unsur IKM ganda palsu, sehingga koleksi dijaga bebas duplikat.
    /// </summary>
    private void AddQuestions(CrmSurveyQuestionnaire questionnaire, List<QuestionDraft> questions, Guid actorUserId, DateTime now)
    {
        for (var index = 0; index < questions.Count; index++)
        {
            var question = questions[index];
            var entity = new CrmSurveyQuestion
            {
                QuestionnaireId = questionnaire.Id,
                QuestionCode = question.Code,
                QuestionNumber = index + 1,
                QuestionText = question.Text,
                AnswerType = question.AnswerType,
                IkmElementNumber = question.IkmElementNumber,
                IsRequired = question.IsRequired,
                CreateDateTime = now,
                CreateBy = actorUserId
            };
            _context.CrmSurveyQuestions.Add(entity);

            // Bila kuesioner sudah dilacak, EF sudah memasukkan pertanyaan ke koleksinya (fixup); jangan dobel.
            if (!questionnaire.Questions.Contains(entity))
            {
                questionnaire.Questions.Add(entity);
            }
        }
    }

    private Task<int> CountResponsesAsync(Guid questionnaireId, CancellationToken cancellationToken) =>
        _context.CrmSurveyResponses.CountAsync(x => x.QuestionnaireId == questionnaireId && !x.IsDelete, cancellationToken);

    private static T Fill<T>(T target, CrmSurveyQuestionnaire x, int questionCount, int responseCount)
        where T : CrmQuestionnaireListItemResponse
    {
        target.Id = x.Id;
        target.QuestionnaireCode = x.QuestionnaireCode;
        target.VersionNumber = x.VersionNumber;
        target.QuestionnaireName = x.QuestionnaireName;
        target.ArrivalType = x.ArrivalType;
        target.ArrivalTypeName = CrmSurveyLabels.ArrivalType(x.ArrivalType);
        target.Status = x.Status;
        target.StatusName = CrmSurveyLabels.QuestionnaireStatus(x.Status);
        target.QuestionCount = questionCount;
        target.ResponseCount = responseCount;
        target.IsEditable = x.Status == CrmQuestionnaireStatus.Draft && responseCount == 0;
        target.ActivatedAt = x.ActivatedAt;
        target.CreateDateTime = x.CreateDateTime;
        target.UpdateDateTime = x.UpdateDateTime;
        target.RowVersion = x.RowVersion;
        return target;
    }

    private static string Describe(CrmSurveyQuestionnaire x) =>
        $"{x.QuestionnaireCode} v{x.VersionNumber} ({CrmSurveyLabels.ArrivalType(x.ArrivalType)})";

    private static CrmNotFoundException NotFound() => new("Kuesioner tidak ditemukan.");

    private DateTime Now() => _timeProvider.GetUtcNow().UtcDateTime;

    private Task AuditAsync(string action, string message) =>
        _loggerService.AuditAsync(LogCategory, action, message);

    [GeneratedRegex("^[A-Z0-9_-]{1,30}$", RegexOptions.CultureInvariant)]
    private static partial Regex QuestionnaireCodePattern();

    [GeneratedRegex("^[A-Z0-9_-]{1,20}$", RegexOptions.CultureInvariant)]
    private static partial Regex QuestionCodePattern();

    private sealed record QuestionDraft(string Code, string Text, CrmSurveyAnswerType AnswerType, int? IkmElementNumber, bool IsRequired)
    {
        public static QuestionDraft From(CrmSurveyQuestion x) => new(x.QuestionCode, x.QuestionText, x.AnswerType, x.IkmElementNumber, x.IsRequired);
    }
}

using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Seeders;

/// <summary>
/// Data master awal modul CRM (<c>02-backend-architecture.md</c> 28.3, BE-CRM-101).
/// </summary>
/// <remarks>
/// <para>
/// Isi: tujuh kategori pengaduan (<c>G-06</c>), tiga target tingkat (<c>CRM-DEC-059</c>), pengaturan
/// <c>DEFAULT</c>, dan satu kuesioner Aktif per jenis kedatangan berisi 9 unsur IKM Permenpan RB 14/2017,
/// NPS, dan komentar (<c>CRM-DEC-062</c>, <c>071</c>). Rumusan pertanyaan mengikuti contoh kuesioner
/// lampiran Permenpan RB 14/2017 (keputusan Yoga Aji Pratama 2026-12-16); admin CRM mengubahnya lewat
/// versi kuesioner baru.
/// </para>
/// <para>
/// <b>Idempoten.</b> Data dicari menurut kode atau tingkatnya, termasuk yang sudah dihapus. Hanya yang
/// belum ada yang ditambahkan; nilai yang sudah diubah admin tidak pernah ditimpa, dan data yang sengaja
/// dihapus admin tidak dihidupkan lagi. Kuesioner dilewati bila kodenya sudah ada dalam versi apa pun,
/// atau bila jenis kedatangannya sudah punya kuesioner Aktif.
/// </para>
/// <para>
/// Bila migration <c>AddCrmFoundationComplaintSurvey</c> belum diterapkan (PostgreSQL <c>42P01</c>),
/// seluruh isian dilewati dengan peringatan; startup tidak mati.
/// </para>
/// </remarks>
public static class CrmMasterDataSeeder
{
    private sealed record CategorySeed(Guid Id, string Code, string Name);
    private sealed record LevelSeed(Guid Id, CrmComplaintLevel Level, string Name, string Color, int Value, CrmTargetUnit Unit, bool Escalate);
    private sealed record QuestionnaireSeed(Guid Id, string Code, string Name, CrmArrivalType ArrivalType);
    private sealed record QuestionSeed(string Code, string Text, CrmSurveyAnswerType AnswerType, int? IkmElement, bool IsRequired);

    private static readonly Guid DefaultSettingId = Guid.Parse("7c2e4a10-0301-4b7d-8e51-3f0a9c6d2e31");

    private static readonly CategorySeed[] Categories =
    {
        new(Guid.Parse("7c2e4a10-0101-4b7d-8e51-3f0a9c6d2e11"), "PLY", "Pelayanan petugas"),
        new(Guid.Parse("7c2e4a10-0102-4b7d-8e51-3f0a9c6d2e12"), "WTG", "Waktu tunggu"),
        new(Guid.Parse("7c2e4a10-0103-4b7d-8e51-3f0a9c6d2e13"), "FAS", "Fasilitas dan kebersihan"),
        new(Guid.Parse("7c2e4a10-0104-4b7d-8e51-3f0a9c6d2e14"), "BYA", "Biaya dan tagihan"),
        new(Guid.Parse("7c2e4a10-0105-4b7d-8e51-3f0a9c6d2e15"), "INF", "Informasi"),
        new(Guid.Parse("7c2e4a10-0106-4b7d-8e51-3f0a9c6d2e16"), "KES", "Keselamatan"),
        new(Guid.Parse("7c2e4a10-0107-4b7d-8e51-3f0a9c6d2e17"), "LLN", "Lainnya")
    };

    private static readonly LevelSeed[] Levels =
    {
        new(Guid.Parse("7c2e4a10-0201-4b7d-8e51-3f0a9c6d2e21"), CrmComplaintLevel.Green, "Hijau (ringan)", "#2E7D32", 24, CrmTargetUnit.Hours, false),
        new(Guid.Parse("7c2e4a10-0202-4b7d-8e51-3f0a9c6d2e22"), CrmComplaintLevel.Yellow, "Kuning (sedang)", "#F9A825", 3, CrmTargetUnit.WorkingDays, false),
        new(Guid.Parse("7c2e4a10-0203-4b7d-8e51-3f0a9c6d2e23"), CrmComplaintLevel.Red, "Merah (berat)", "#C62828", 7, CrmTargetUnit.WorkingDays, true)
    };

    private static readonly QuestionnaireSeed[] Questionnaires =
    {
        new(Guid.Parse("7c2e4a10-0401-4b7d-8e51-3f0a9c6d2e41"), "IKM-RJ", "Survei Kepuasan Rawat Jalan", CrmArrivalType.Outpatient),
        new(Guid.Parse("7c2e4a10-0402-4b7d-8e51-3f0a9c6d2e42"), "IKM-IGD", "Survei Kepuasan IGD", CrmArrivalType.Emergency),
        new(Guid.Parse("7c2e4a10-0403-4b7d-8e51-3f0a9c6d2e43"), "IKM-RI", "Survei Kepuasan Rawat Inap", CrmArrivalType.Inpatient),
        new(Guid.Parse("7c2e4a10-0404-4b7d-8e51-3f0a9c6d2e44"), "IKM-MCU", "Survei Kepuasan Medical Check-Up", CrmArrivalType.MedicalCheckup)
    };

    private static readonly QuestionSeed[] Questions =
    {
        new("U1", "Bagaimana pendapat Saudara tentang kesesuaian persyaratan pelayanan dengan jenis pelayanannya?", CrmSurveyAnswerType.Likert, 1, true),
        new("U2", "Bagaimana pemahaman Saudara tentang kemudahan prosedur pelayanan di unit ini?", CrmSurveyAnswerType.Likert, 2, true),
        new("U3", "Bagaimana pendapat Saudara tentang kecepatan waktu dalam memberikan pelayanan?", CrmSurveyAnswerType.Likert, 3, true),
        new("U4", "Bagaimana pendapat Saudara tentang kewajaran biaya/tarif dalam pelayanan?", CrmSurveyAnswerType.Likert, 4, true),
        new("U5", "Bagaimana pendapat Saudara tentang kesesuaian produk pelayanan antara yang tercantum dalam standar pelayanan dengan hasil yang diberikan?", CrmSurveyAnswerType.Likert, 5, true),
        new("U6", "Bagaimana pendapat Saudara tentang kompetensi/kemampuan petugas dalam pelayanan?", CrmSurveyAnswerType.Likert, 6, true),
        new("U7", "Bagaimana pendapat Saudara tentang perilaku petugas dalam pelayanan terkait kesopanan dan keramahan?", CrmSurveyAnswerType.Likert, 7, true),
        new("U8", "Bagaimana pendapat Saudara tentang kualitas sarana dan prasarana?", CrmSurveyAnswerType.Likert, 8, true),
        new("U9", "Bagaimana pendapat Saudara tentang penanganan pengaduan pengguna layanan?", CrmSurveyAnswerType.Likert, 9, true),
        new("NPS", "Seberapa besar kemungkinan Anda merekomendasikan rumah sakit ini kepada keluarga atau teman?", CrmSurveyAnswerType.Nps, null, true),
        new("KOMENTAR", "Kritik dan saran untuk perbaikan layanan kami", CrmSurveyAnswerType.FreeText, null, false)
    };

    public sealed record SeedResult(int Category, int LevelTarget, int Setting, int Questionnaire, bool Skipped);

    public static async Task SeedAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger(nameof(CrmMasterDataSeeder));

        var seedEnabled = configuration.GetValue<bool?>("SeedDefaultData:Enabled") ?? true;
        if (!seedEnabled)
        {
            logger.LogInformation("Seeder master CRM dilewati karena SeedDefaultData dimatikan.");
            return;
        }

        await SeedAsync(dbContext, logger, cancellationToken);
    }

    public static async Task<SeedResult> SeedAsync(ApplicationDbContext dbContext, ILogger logger, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        SeedResult result;

        try
        {
            var category = await EnsureCategoriesAsync(dbContext, now, cancellationToken);
            var level = await EnsureLevelTargetsAsync(dbContext, now, cancellationToken);
            var setting = await EnsureSettingAsync(dbContext, now, cancellationToken);
            var questionnaire = await EnsureQuestionnairesAsync(dbContext, now, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
            result = new SeedResult(category, level, setting, questionnaire, false);
        }
        catch (Exception ex) when (IsMissingTable(ex))
        {
            // Membuang baris CRM yang tertahan agar konteks tetap bersih untuk pemanggil.
            foreach (var entry in dbContext.ChangeTracker.Entries()
                         .Where(x => x.Entity is MstCrmComplaintCategory or MstCrmComplaintLevelTarget or MstCrmSetting
                             or CrmSurveyQuestionnaire or CrmSurveyQuestion)
                         .ToList())
            {
                entry.State = EntityState.Detached;
            }

            logger.LogWarning(
                "Tabel CRM belum ada pada basis data ini; data master CRM dilewati. " +
                "Terapkan migration AddCrmFoundationComplaintSurvey, lalu nyalakan ulang agar data bawaan terisi.");
            return new SeedResult(0, 0, 0, 0, true);
        }

        logger.LogInformation(
            "Seeder master CRM: {Category} kategori, {Level} target tingkat, {Setting} pengaturan, {Questionnaire} kuesioner ditambahkan.",
            result.Category, result.LevelTarget, result.Setting, result.Questionnaire);

        return result;
    }

    private static async Task<int> EnsureCategoriesAsync(ApplicationDbContext dbContext, DateTime now, CancellationToken cancellationToken)
    {
        var codes = Categories.Select(x => x.Code).ToList();
        var existing = await dbContext.MstCrmComplaintCategories.AsNoTracking()
            .Where(x => codes.Contains(x.CategoryCode))
            .Select(x => x.CategoryCode)
            .ToListAsync(cancellationToken);

        var added = 0;
        foreach (var seed in Categories.Where(x => !existing.Contains(x.Code)))
        {
            dbContext.MstCrmComplaintCategories.Add(new MstCrmComplaintCategory
            {
                Id = seed.Id, CategoryCode = seed.Code, CategoryName = seed.Name, IsActive = true, CreateDateTime = now
            });
            added++;
        }

        return added;
    }

    private static async Task<int> EnsureLevelTargetsAsync(ApplicationDbContext dbContext, DateTime now, CancellationToken cancellationToken)
    {
        var existing = await dbContext.MstCrmComplaintLevelTargets.AsNoTracking()
            .Select(x => x.Level)
            .ToListAsync(cancellationToken);

        var added = 0;
        foreach (var seed in Levels.Where(x => !existing.Contains(x.Level)))
        {
            dbContext.MstCrmComplaintLevelTargets.Add(new MstCrmComplaintLevelTarget
            {
                Id = seed.Id,
                Level = seed.Level,
                DisplayName = seed.Name,
                ColorHex = seed.Color,
                ResolutionTargetValue = seed.Value,
                ResolutionTargetUnit = seed.Unit,
                EscalateToManagement = seed.Escalate,
                CreateDateTime = now
            });
            added++;
        }

        return added;
    }

    private static async Task<int> EnsureSettingAsync(ApplicationDbContext dbContext, DateTime now, CancellationToken cancellationToken)
    {
        var exists = await dbContext.MstCrmSettings.AsNoTracking()
            .AnyAsync(x => x.SettingCode == MstCrmSetting.DefaultSettingCode, cancellationToken);
        if (exists)
        {
            return 0;
        }

        // Nilai bawaan diambil dari inisialisasi model (02-backend-architecture.md 28.3).
        dbContext.MstCrmSettings.Add(new MstCrmSetting
        {
            Id = DefaultSettingId,
            SettingCode = MstCrmSetting.DefaultSettingCode,
            CreateDateTime = now
        });

        return 1;
    }

    private static async Task<int> EnsureQuestionnairesAsync(ApplicationDbContext dbContext, DateTime now, CancellationToken cancellationToken)
    {
        var codes = Questionnaires.Select(x => x.Code).ToList();
        var existingCodes = await dbContext.CrmSurveyQuestionnaires.AsNoTracking()
            .Where(x => codes.Contains(x.QuestionnaireCode))
            .Select(x => x.QuestionnaireCode)
            .Distinct()
            .ToListAsync(cancellationToken);
        var activeArrivalTypes = await dbContext.CrmSurveyQuestionnaires.AsNoTracking()
            .Where(x => x.Status == CrmQuestionnaireStatus.Active)
            .Select(x => x.ArrivalType)
            .ToListAsync(cancellationToken);

        var added = 0;
        foreach (var seed in Questionnaires.Where(x => !existingCodes.Contains(x.Code) && !activeArrivalTypes.Contains(x.ArrivalType)))
        {
            var questionnaire = new CrmSurveyQuestionnaire
            {
                Id = seed.Id,
                QuestionnaireCode = seed.Code,
                VersionNumber = 1,
                QuestionnaireName = seed.Name,
                ArrivalType = seed.ArrivalType,
                Status = CrmQuestionnaireStatus.Active,
                ActivatedAt = now,
                CreateDateTime = now
            };

            for (var index = 0; index < Questions.Length; index++)
            {
                var question = Questions[index];
                questionnaire.Questions.Add(new CrmSurveyQuestion
                {
                    QuestionnaireId = questionnaire.Id,
                    QuestionCode = question.Code,
                    QuestionNumber = index + 1,
                    QuestionText = question.Text,
                    AnswerType = question.AnswerType,
                    IkmElementNumber = question.IkmElement,
                    IsRequired = question.IsRequired,
                    CreateDateTime = now
                });
            }

            dbContext.CrmSurveyQuestionnaires.Add(questionnaire);
            added++;
        }

        return added;
    }

    private static bool IsMissingTable(Exception ex)
    {
        for (var e = ex; e is not null; e = e.InnerException)
        {
            if (e is PostgresException { SqlState: PostgresErrorCodes.UndefinedTable })
                return true;
        }

        return false;
    }
}

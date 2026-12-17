using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Tests.Crm.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ContactProfile.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Seeders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Survey.Models;

namespace QuilvianSystemBackend.Tests.Crm;

public class CrmSeederTests
{
    private static Task<CrmMasterDataSeeder.SeedResult> Seed(TestDatabase db)
    {
        using var ctx = db.CreateContext();
        return CrmMasterDataSeeder.SeedAsync(ctx, NullLogger.Instance);
    }

    [Fact]
    public async Task Seeder_pertama_mengisi_seluruh_data_bawaan()
    {
        using var db = TestDatabase.Create();
        var r = await Seed(db);
        Assert.Equal(new CrmMasterDataSeeder.SeedResult(7, 3, 1, 4, false), r);

        using var ctx = db.CreateContext();
        Assert.Equal(new[] { "BYA", "FAS", "INF", "KES", "LLN", "PLY", "WTG" },
            await ctx.MstCrmComplaintCategories.Select(x => x.CategoryCode).OrderBy(x => x).ToArrayAsync());

        var red = await ctx.MstCrmComplaintLevelTargets.SingleAsync(x => x.Level == CrmComplaintLevel.Red);
        Assert.Equal(("#C62828", 7, CrmTargetUnit.WorkingDays, true), (red.ColorHex, red.ResolutionTargetValue, red.ResolutionTargetUnit, red.EscalateToManagement));
        var green = await ctx.MstCrmComplaintLevelTargets.SingleAsync(x => x.Level == CrmComplaintLevel.Green);
        Assert.Equal(("#2E7D32", 24, CrmTargetUnit.Hours, false), (green.ColorHex, green.ResolutionTargetValue, green.ResolutionTargetUnit, green.EscalateToManagement));

        var s = await ctx.MstCrmSettings.SingleAsync();
        Assert.Equal("DEFAULT", s.SettingCode);
        Assert.Equal((24, 4, 7, 60, 6, 2, 30, 3, 3, 50), (s.InitialResponseHours, s.ComplaintDueSoonHours, s.SurveyLinkValidityDays,
            s.SurveySendDelayMinutes, s.LowNpsMax, s.LowIkmItemMax, s.MembershipExpiryReminderDays, s.LeadUncontactedDays,
            s.PostDischargeCallDay, s.CampaignEmailBatchSize));
        Assert.Equal((new TimeOnly(8, 0), new TimeOnly(20, 0)), (s.SurveySendWindowStart, s.SurveySendWindowEnd));
        Assert.Null(s.WorkCalendarId);

        var q = await ctx.CrmSurveyQuestionnaires.Include(x => x.Questions).ToListAsync();
        Assert.Equal(4, q.Count);
        Assert.All(q, x => Assert.Equal(CrmQuestionnaireStatus.Active, x.Status));
        Assert.Equal(new[] { CrmArrivalType.Outpatient, CrmArrivalType.Emergency, CrmArrivalType.Inpatient, CrmArrivalType.MedicalCheckup },
            q.Select(x => x.ArrivalType).OrderBy(x => x).ToArray());
        foreach (var k in q)
        {
            var qs = k.Questions.OrderBy(x => x.QuestionNumber).ToList();
            Assert.Equal(Enumerable.Range(1, 11), qs.Select(x => x.QuestionNumber));
            Assert.Equal(new[] { "U1", "U2", "U3", "U4", "U5", "U6", "U7", "U8", "U9", "NPS", "KOMENTAR" }, qs.Select(x => x.QuestionCode));
            Assert.Equal(Enumerable.Range(1, 9).Cast<int?>(), qs.Take(9).Select(x => x.IkmElementNumber));
            Assert.All(qs.Take(9), x => Assert.Equal(CrmSurveyAnswerType.Likert, x.AnswerType));
            Assert.Equal(CrmSurveyAnswerType.Nps, qs[9].AnswerType);
            Assert.Equal((CrmSurveyAnswerType.FreeText, false), (qs[10].AnswerType, qs[10].IsRequired));
        }
    }

    [Fact]
    public async Task Seeder_kedua_tidak_menggandakan_baris()
    {
        using var db = TestDatabase.Create();
        await Seed(db);
        var r2 = await Seed(db);
        Assert.Equal(new CrmMasterDataSeeder.SeedResult(0, 0, 0, 0, false), r2);

        using var ctx = db.CreateContext();
        Assert.Equal((7, 3, 1, 4, 44), (
            await ctx.MstCrmComplaintCategories.CountAsync(),
            await ctx.MstCrmComplaintLevelTargets.CountAsync(),
            await ctx.MstCrmSettings.CountAsync(),
            await ctx.CrmSurveyQuestionnaires.CountAsync(),
            await ctx.CrmSurveyQuestions.CountAsync()));
    }

    [Fact]
    public async Task Seeder_tidak_menimpa_nilai_yang_diubah_dan_tidak_menghidupkan_yang_dihapus()
    {
        using var db = TestDatabase.Create();
        await Seed(db);

        using (var ctx = db.CreateContext())
        {
            var ply = await ctx.MstCrmComplaintCategories.SingleAsync(x => x.CategoryCode == "PLY");
            ply.CategoryName = "Sikap petugas";
            ply.IsActive = false;
            var lln = await ctx.MstCrmComplaintCategories.SingleAsync(x => x.CategoryCode == "LLN");
            lln.IsDelete = true;
            var yellow = await ctx.MstCrmComplaintLevelTargets.SingleAsync(x => x.Level == CrmComplaintLevel.Yellow);
            yellow.ResolutionTargetValue = 5;
            yellow.ColorHex = "#FFAA00";
            var s = await ctx.MstCrmSettings.SingleAsync();
            s.SurveySendDelayMinutes = 0;
            s.LowNpsMax = 0;
            s.InitialResponseHours = 48;
            var rj = await ctx.CrmSurveyQuestionnaires.Include(x => x.Questions).SingleAsync(x => x.QuestionnaireCode == "IKM-RJ");
            rj.Status = CrmQuestionnaireStatus.Superseded;
            rj.Questions.Single(x => x.QuestionCode == "U1").QuestionText = "Teks ubahan admin";
            await ctx.SaveChangesAsync();
        }

        var r = await Seed(db);
        Assert.Equal(new CrmMasterDataSeeder.SeedResult(0, 0, 0, 0, false), r);

        using var check = db.CreateContext();
        var plyAfter = await check.MstCrmComplaintCategories.SingleAsync(x => x.CategoryCode == "PLY");
        Assert.Equal(("Sikap petugas", false), (plyAfter.CategoryName, plyAfter.IsActive));
        Assert.True((await check.MstCrmComplaintCategories.SingleAsync(x => x.CategoryCode == "LLN")).IsDelete);
        Assert.Equal(7, await check.MstCrmComplaintCategories.CountAsync());
        var yellowAfter = await check.MstCrmComplaintLevelTargets.SingleAsync(x => x.Level == CrmComplaintLevel.Yellow);
        Assert.Equal((5, "#FFAA00"), (yellowAfter.ResolutionTargetValue, yellowAfter.ColorHex));
        var sAfter = await check.MstCrmSettings.SingleAsync();
        Assert.Equal((0, 0, 48), (sAfter.SurveySendDelayMinutes, sAfter.LowNpsMax, sAfter.InitialResponseHours));
        // Kuesioner RJ yang diganti admin tidak dibuat ulang walau jenis kedatangannya tak lagi punya versi Aktif.
        Assert.Equal(1, await check.CrmSurveyQuestionnaires.CountAsync(x => x.QuestionnaireCode == "IKM-RJ"));
        Assert.Equal("Teks ubahan admin", (await check.CrmSurveyQuestions.SingleAsync(x => x.QuestionCode == "U1" && x.Questionnaire!.QuestionnaireCode == "IKM-RJ")).QuestionText);
    }

    [Fact]
    public async Task Seeder_melewati_jenis_kedatangan_yang_sudah_punya_kuesioner_aktif_lain()
    {
        using var db = TestDatabase.Create();
        using (var ctx = db.CreateContext())
        {
            ctx.CrmSurveyQuestionnaires.Add(new CrmSurveyQuestionnaire
            {
                QuestionnaireCode = "RS-IGD-KHUSUS", QuestionnaireName = "Kuesioner IGD rumah sakit",
                ArrivalType = CrmArrivalType.Emergency, Status = CrmQuestionnaireStatus.Active
            });
            await ctx.SaveChangesAsync();
        }

        var r = await Seed(db);
        Assert.Equal(3, r.Questionnaire);

        using var check = db.CreateContext();
        Assert.False(await check.CrmSurveyQuestionnaires.AnyAsync(x => x.QuestionnaireCode == "IKM-IGD"));
        Assert.Equal(1, await check.CrmSurveyQuestionnaires.CountAsync(x => x.ArrivalType == CrmArrivalType.Emergency && x.Status == CrmQuestionnaireStatus.Active));
    }

    [Fact]
    public async Task Check_diduga_IKP_wajib_merah()
    {
        using var db = TestDatabase.Create();
        await Seed(db);
        using var ctx = db.CreateContext();
        var cat = await ctx.MstCrmComplaintCategories.FirstAsync();
        ctx.CrmServiceComplaints.Add(new CrmServiceComplaint
        {
            ComplaintNumber = "PGD-000001", ReceivedAt = DateTime.UtcNow, IntakeChannel = CrmComplaintIntakeChannel.Direct,
            ReporterType = CrmComplaintReporterType.Anonymous, Description = "x", CategoryId = cat.Id,
            Level = CrmComplaintLevel.Yellow, IsSuspectedIncident = true, ResolutionDueAt = DateTime.UtcNow
        });
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => ctx.SaveChangesAsync());
        Assert.Contains("CK_CrmServiceComplaint_IncidentIsRed", ex.InnerException!.Message);
    }

    [Fact]
    public async Task Check_selesai_wajib_jenis_penutupan_dan_waktu()
    {
        using var db = TestDatabase.Create();
        await Seed(db);
        using var ctx = db.CreateContext();
        var cat = await ctx.MstCrmComplaintCategories.FirstAsync();
        ctx.CrmServiceComplaints.Add(new CrmServiceComplaint
        {
            ComplaintNumber = "PGD-000002", ReceivedAt = DateTime.UtcNow, IntakeChannel = CrmComplaintIntakeChannel.Direct,
            ReporterType = CrmComplaintReporterType.Anonymous, Description = "x", CategoryId = cat.Id,
            Level = CrmComplaintLevel.Green, Status = CrmComplaintStatus.Closed, ResolutionDueAt = DateTime.UtcNow
        });
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => ctx.SaveChangesAsync());
        Assert.Contains("CK_CrmServiceComplaint_Closed", ex.InnerException!.Message);
    }

    [Fact]
    public async Task Check_profil_tepat_satu_subjek()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        ctx.CrmContactProfiles.Add(new CrmContactProfile { SubjectType = CrmSubjectType.Patient, PatientId = null, LeadId = Guid.NewGuid() });
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => ctx.SaveChangesAsync());
        Assert.Contains("CK_CrmContactProfile_OneSubject", ex.InnerException!.Message);
    }

    [Fact]
    public async Task Check_tugas_selesai_wajib_hasil()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        ctx.CrmFollowUpTasks.Add(new QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.FollowUp.Models.CrmFollowUpTask
        {
            TaskType = QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.FollowUp.Enums.CrmFollowUpTaskType.Manual,
            Title = "Hubungi pasien", DueDate = new DateOnly(2026, 12, 20),
            Status = QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.FollowUp.Enums.CrmFollowUpTaskStatus.Done
        });
        var ex = await Assert.ThrowsAsync<DbUpdateException>(() => ctx.SaveChangesAsync());
        Assert.Contains("CK_CrmFollowUpTask_DoneHasOutcome", ex.InnerException!.Message);
    }
}

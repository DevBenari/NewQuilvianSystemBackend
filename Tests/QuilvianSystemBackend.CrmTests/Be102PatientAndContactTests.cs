using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ContactProfile.Models;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.FollowUp.Enums;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Notification;
using QuilvianSystemBackend.Tests.Crm.Infrastructure;

namespace QuilvianSystemBackend.Tests.Crm;

/// <summary>BE-CRM-102 kriteria (5) pencarian WA, kelayakan kontak, email, riwayat status, nomor.</summary>
public class Be102PatientAndContactTests
{
    private static readonly DateTime Now = new(2026, 12, 16, 3, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Kriteria5_pencarian_menemukan_nomor_yang_hanya_ada_di_WhatsAppNumber()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var target = await CrmTestData.AddPatientAsync(ctx, p =>
        {
            p.FullName = "Siti Rahma";
            p.PhoneNumber = "0211234567";
            p.WhatsAppNumber = "081298765432";
            p.IdentityNumber = "3174000011112222";
            p.Email = "siti@contoh.test";
            p.Notes = "CATATAN KLINIS RAHASIA";
        });
        await CrmTestData.AddPatientAsync(ctx, p => p.PhoneNumber = "081200000000");
        await CrmTestData.AddPatientAsync(ctx, p => { p.WhatsAppNumber = "081298765432"; p.IsDelete = true; });
        await CrmTestData.AddPatientAsync(ctx, p => { p.WhatsAppNumber = "081298765432"; p.IsActive = false; });
        var service = new CrmPatientReadService(ctx);

        var result = await service.SearchAsync(new CrmPatientSearchQuery { Keyword = "98765432" });

        Assert.NotNull(result);
        var item = Assert.Single(result!.Items);
        Assert.Equal(target.Id, item.PatientId);
        Assert.Equal(1, result.TotalData);
        Assert.Equal("0812*****432", item.WhatsAppNumberMasked);
        Assert.Equal("0211***567", item.PhoneNumberMasked);
        Assert.Equal("3174********2222", item.IdentityNumberMasked);
        Assert.True(item.HasEmail);
        Assert.False(item.IsDeceased);
    }

    [Fact]
    public async Task Pencarian_No_RM_NIK_telepon_nama_dan_kata_kunci_pendek()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var p = await CrmTestData.AddPatientAsync(ctx, x =>
        {
            x.MedicalRecordNumber = "RM-778899";
            x.FullName = "Bambang Wijaya";
            x.IdentityNumber = "3201555566667777";
            x.PhoneNumber = "085711112222";
        });
        var service = new CrmPatientReadService(ctx);

        foreach (var keyword in new[] { "778899", "bambang", "55556666", "57111122" })
        {
            var hit = await service.SearchAsync(new CrmPatientSearchQuery { Keyword = keyword });
            Assert.Equal(p.Id, Assert.Single(hit!.Items).PatientId);
        }

        Assert.Null(await service.SearchAsync(new CrmPatientSearchQuery { Keyword = "ab" }));
        Assert.Null(await service.SearchAsync(new CrmPatientSearchQuery { Keyword = "   " }));
    }

    private static CrmContactEligibilityService Eligibility(ApplicationDbContext ctx) =>
        new(ctx, new CrmPatientReadService(ctx));

    [Fact]
    public async Task Kelayakan_kontak_meninggal_jangan_dihubungi_anonim_alamat_kosong_promosi()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var ok = await CrmTestData.AddPatientAsync(ctx, p => { p.WhatsAppNumber = "0812111"; p.PhoneNumber = "0211"; p.Email = "a@contoh.test"; });
        var deceased = await CrmTestData.AddPatientAsync(ctx, p => { p.WhatsAppNumber = "0812222"; p.IsDeceased = true; });
        var dnc = await CrmTestData.AddPatientAsync(ctx, p => p.WhatsAppNumber = "0812333");
        var anon = await CrmTestData.AddPatientAsync(ctx, p => p.WhatsAppNumber = "0812444");
        var phoneOnly = await CrmTestData.AddPatientAsync(ctx, p => p.PhoneNumber = "0812555");
        var deleted = await CrmTestData.AddPatientAsync(ctx, p => { p.WhatsAppNumber = "0812666"; p.IsDelete = true; });
        var merged = await CrmTestData.AddPatientAsync(ctx, p => { p.WhatsAppNumber = "0812777"; p.MergedToPatientId = ok.Id; });
        ctx.CrmContactProfiles.AddRange(
            new CrmContactProfile { SubjectType = CrmSubjectType.Patient, PatientId = dnc.Id, IsDoNotContact = true },
            new CrmContactProfile { SubjectType = CrmSubjectType.Patient, PatientId = anon.Id, IsAnonymized = true, IsDoNotContact = true });
        await ctx.SaveChangesAsync();
        var service = Eligibility(ctx);
        var missing = Guid.NewGuid();

        var wa = await service.EvaluatePatientsAsync(
            [ok.Id, deceased.Id, dnc.Id, anon.Id, phoneOnly.Id, deleted.Id, merged.Id, missing],
            CrmMessageKind.Service,
            CrmContactChannel.WhatsApp);

        Assert.Equal(CrmContactEligibility.Allowed("0812111"), wa[ok.Id]);
        Assert.Equal(CrmContactBlockReason.Deceased, wa[deceased.Id].Reason);
        Assert.Equal(CrmContactBlockReason.DoNotContact, wa[dnc.Id].Reason);
        Assert.Equal(CrmContactBlockReason.Anonymized, wa[anon.Id].Reason);
        // WA hanya memakai WhatsAppNumber; nomor telepon tidak menggantikannya.
        Assert.Equal(CrmContactBlockReason.NoContactAddress, wa[phoneOnly.Id].Reason);
        Assert.Equal(CrmContactBlockReason.SubjectUnavailable, wa[deleted.Id].Reason);
        Assert.Equal(CrmContactBlockReason.SubjectUnavailable, wa[merged.Id].Reason);
        Assert.Equal(CrmContactBlockReason.SubjectUnavailable, wa[missing].Reason);
        Assert.All(wa.Values.Where(x => !x.IsAllowed), x => Assert.Null(x.ContactAddress));

        Assert.Equal("0812555", (await service.EvaluatePatientAsync(phoneOnly.Id, CrmMessageKind.Service, CrmContactChannel.Phone)).ContactAddress);
        Assert.Equal("a@contoh.test", (await service.EvaluatePatientAsync(ok.Id, CrmMessageKind.Service, CrmContactChannel.Email)).ContactAddress);
        Assert.Equal(CrmContactBlockReason.NoContactAddress,
            (await service.EvaluatePatientAsync(phoneOnly.Id, CrmMessageKind.Service, CrmContactChannel.Email)).Reason);

        // Persetujuan promosi belum ada (BE-CRM-14x): aman-tertutup.
        Assert.Equal(CrmContactBlockReason.NoPromotionConsent,
            (await service.EvaluatePatientAsync(ok.Id, CrmMessageKind.Promotion, CrmContactChannel.WhatsApp)).Reason);
        // Meninggal tetap alasan pertama untuk promosi.
        Assert.Equal(CrmContactBlockReason.Deceased,
            (await service.EvaluatePatientAsync(deceased.Id, CrmMessageKind.Promotion, CrmContactChannel.WhatsApp)).Reason);
    }

    [Fact]
    public async Task Tanda_jangan_dihubungi_terbaca_saat_dinilai_ulang()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var p = await CrmTestData.AddPatientAsync(ctx, x => x.Email = "b@contoh.test");
        var service = Eligibility(ctx);
        Assert.True((await service.EvaluatePatientAsync(p.Id, CrmMessageKind.Service, CrmContactChannel.Email)).IsAllowed);

        using (var other = db.CreateContext())
        {
            other.CrmContactProfiles.Add(new CrmContactProfile { SubjectType = CrmSubjectType.Patient, PatientId = p.Id, IsDoNotContact = true });
            await other.SaveChangesAsync();
        }

        Assert.Equal(CrmContactBlockReason.DoNotContact,
            (await service.EvaluatePatientAsync(p.Id, CrmMessageKind.Service, CrmContactChannel.Email)).Reason);
    }

    private static CrmEmailDispatcher Dispatcher(ApplicationDbContext ctx, SmtpEmailOptions options) =>
        new(ctx, new SmtpEmailSender(Options.Create(options), NullLogger<SmtpEmailSender>.Instance), NullLogger<CrmEmailDispatcher>.Instance);

    [Fact]
    public async Task Email_dimatikan_gagal_dan_tanpa_alamat_tercatat_tanpa_menyimpan_alamat()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var source = Guid.NewGuid();

        var disabled = Dispatcher(ctx, new SmtpEmailOptions { Enabled = false });
        Assert.Equal(CrmEmailAttemptOutcome.EmailDisabled,
            await disabled.SendAsync(CrmEmailSourceType.SurveyInvitation, source, "pasien@contoh.test", "Survei", "Isi", Now));
        Assert.Equal(CrmEmailAttemptOutcome.Failed,
            await disabled.SendAsync(CrmEmailSourceType.SurveyInvitation, source, "  ", "Survei", "Isi", Now));

        // Server SMTP tidak terjangkau (port tertutup di mesin sendiri) → gagal, tidak melempar.
        var unreachable = Dispatcher(ctx, new SmtpEmailOptions
        {
            Enabled = true, Host = "127.0.0.1", Port = 1, EnableSsl = false, FromAddress = "crm@contoh.test", TimeoutSeconds = 3
        });
        Assert.Equal(CrmEmailAttemptOutcome.Failed,
            await unreachable.SendAsync(CrmEmailSourceType.SurveyInvitation, source, "pasien@contoh.test", "Survei", "Isi", Now));

        using var check = db.CreateContext();
        var attempts = await check.CrmEmailAttempts.OrderBy(x => x.CreateDateTime).ThenBy(x => x.FailureCategory).ToListAsync();
        Assert.Equal(3, attempts.Count);
        Assert.Contains(attempts, x => x.Outcome == CrmEmailAttemptOutcome.EmailDisabled && x.FailureCategory == null);
        Assert.Contains(attempts, x => x.Outcome == CrmEmailAttemptOutcome.Failed && x.FailureCategory == CrmEmailDispatcher.FailureNoAddress);
        Assert.Contains(attempts, x => x.Outcome == CrmEmailAttemptOutcome.Failed && x.FailureCategory == CrmEmailDispatcher.FailureSend);
        Assert.All(attempts, x => Assert.Equal((CrmEmailSourceType.SurveyInvitation, source, Now), (x.SourceType, x.SourceId, x.AttemptedAt)));
        Assert.Equal(2, await disabled.CountFailedAttemptsAsync(CrmEmailSourceType.SurveyInvitation, source));

        // Tidak ada kolom yang menyimpan alamat atau isi pesan.
        var columns = check.Model.FindEntityType(typeof(QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Models.CrmEmailAttempt))!
            .GetProperties().Select(x => x.Name).ToList();
        Assert.DoesNotContain(columns, x => x.Contains("Address", StringComparison.OrdinalIgnoreCase)
            || x.Contains("Body", StringComparison.OrdinalIgnoreCase)
            || x.Contains("Subject", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Riwayat_status_ditambahkan_ke_transaksi_pemanggil()
    {
        using var db = TestDatabase.Create();
        using var ctx = db.CreateContext();
        var writer = new CrmStatusHistoryWriter(ctx);
        var taskId = Guid.NewGuid();
        var actor = Guid.NewGuid();

        writer.Append<CrmFollowUpTaskStatus>(CrmStatusHistoryAggregate.FollowUpTask, taskId, null, CrmFollowUpTaskStatus.Open, null, Now);
        writer.Append(CrmStatusHistoryAggregate.FollowUpTask, taskId, CrmFollowUpTaskStatus.Open, CrmFollowUpTaskStatus.Claimed, actor, Now.AddMinutes(5), "  Diambil petugas  ");

        using (var before = db.CreateContext())
        {
            Assert.Equal(0, await before.CrmStatusHistories.CountAsync());
        }

        await ctx.SaveChangesAsync();

        using var check = db.CreateContext();
        var rows = await check.CrmStatusHistories.OrderBy(x => x.OccurredAt).ToListAsync();
        Assert.Equal(2, rows.Count);
        Assert.Equal((null, (int)CrmFollowUpTaskStatus.Open, (Guid?)null, (string?)null), (rows[0].FromStatus, rows[0].ToStatus, rows[0].ActorUserId, rows[0].Reason));
        Assert.Equal(((int?)CrmFollowUpTaskStatus.Open, (int)CrmFollowUpTaskStatus.Claimed, (Guid?)actor, "Diambil petugas"),
            (rows[1].FromStatus, rows[1].ToStatus, rows[1].ActorUserId, rows[1].Reason));

        Assert.Throws<ArgumentException>(() =>
            writer.Append(CrmStatusHistoryAggregate.Lead, Guid.NewGuid(), null, 1, null, Now, new string('x', 1001)));
        Assert.Throws<ArgumentException>(() => writer.Append(CrmStatusHistoryAggregate.Lead, Guid.Empty, null, 1, null, Now));
    }

    [Fact]
    public async Task Nomor_dokumen_berurutan_per_deret_lewat_NumberSeriesAllocator()
    {
        using var db = TestDatabase.Create();
        var service = new CrmNumberingService(
            new QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services.NumberSeriesAllocator(new Factory(db)));
        var actor = Guid.NewGuid();

        Assert.Equal("PGD-000001", await service.AllocateAsync(CrmNumberSeries.ServiceComplaint, actor));
        Assert.Equal("PGD-000002", await service.AllocateAsync(CrmNumberSeries.ServiceComplaint, actor));
        Assert.Equal("CPS-000001", await service.AllocateAsync(CrmNumberSeries.Lead, actor));
        Assert.Equal("KMP-000001", await service.AllocateAsync(CrmNumberSeries.Campaign, actor));
        Assert.Equal("PHD-000001", await service.AllocateAsync(CrmNumberSeries.DataErasureRequest, actor));
        await Assert.ThrowsAsync<ArgumentException>(() => service.AllocateAsync(CrmNumberSeries.Lead, Guid.Empty));
    }

    private sealed class Factory(TestDatabase db) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => db.CreateContext();
    }
}

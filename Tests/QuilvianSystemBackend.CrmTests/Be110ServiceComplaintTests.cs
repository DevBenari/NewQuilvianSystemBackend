using System.Diagnostics;
using System.Reflection;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.MasterData.Seeders;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Controllers;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Enums;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Services;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.DTOs;
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.Shared.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;
using QuilvianSystemBackend.Tests.Crm.Infrastructure;

namespace QuilvianSystemBackend.Tests.Crm;

/// <summary>
/// BE-CRM-110: (1) AT-83 lewat endpoint, (2) VAL-33/34 pelapor, (3) anonim tanpa target tanggapan awal,
/// (4) tanda Terlambat dihitung backend, (5) detail tanpa isi klinis.
/// </summary>
public class Be110ServiceComplaintTests
{
    private static readonly Guid Actor = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000110");

    /// <summary>Senin 14 Des 2026 10.30 WIB.</summary>
    private static readonly DateTime Now = Wib(2026, 12, 14, 10, 30);

    private static DateTime Wib(int y, int m, int d, int h, int min) => CrmTime.WibToUtc(new DateOnly(y, m, d), new TimeOnly(h, min));

    // ------------------------------------------------------------------
    // Perangkat uji
    // ------------------------------------------------------------------

    private sealed class Clock(DateTime utcNow) : TimeProvider
    {
        public DateTime UtcNow { get; set; } = utcNow;
        public override DateTimeOffset GetUtcNow() => new(DateTime.SpecifyKind(UtcNow, DateTimeKind.Utc));
    }

    private sealed class Factory(TestDatabase db) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => db.CreateContext();
    }

    private sealed class Sut : IDisposable
    {
        public Sut(TestDatabase db)
        {
            Db = db;
            Context = db.CreateContext();
            var loggerFactory = LoggerFactory.Create(b => b.AddProvider(Logs));
            var patients = new CrmPatientReadService(Context);
            Query = new CrmServiceComplaintQueryService(Context, patients, Clock);
            Service = new CrmServiceComplaintService(
                Context,
                Query,
                new CrmWorkingDayCalculator(Context),
                new CrmNumberingService(new NumberSeriesAllocator(new Factory(db))),
                patients,
                CrmTestData.AlertService(Context),
                new LoggerService(loggerFactory.CreateLogger<LoggerService>(), new HttpContextAccessor()),
                Clock);
        }

        public TestDatabase Db { get; }
        public ApplicationDbContext Context { get; }
        public Clock Clock { get; } = new(Now);
        public Be104SchedulerTests.CapturingLoggerProvider Logs { get; } = new();
        public CrmServiceComplaintQueryService Query { get; }
        public CrmServiceComplaintService Service { get; }

        public CrmServiceComplaintsController Controller()
        {
            var controller = new CrmServiceComplaintsController(Service, Query);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity([new Claim("user_id", Actor.ToString())], "uji"))
                }
            };
            return controller;
        }

        public void Dispose() => Context.Dispose();
    }

    private static async Task<(TestDatabase Db, Sut Sut)> CreateAsync()
    {
        var db = TestDatabase.Create();
        using (var ctx = db.CreateContext())
        {
            await CrmMasterDataSeeder.SeedAsync(ctx, NullLogger.Instance);
        }

        return (db, new Sut(db));
    }

    private static async Task<Guid> CategoryAsync(ApplicationDbContext ctx, string code = "FAS") =>
        (await ctx.MstCrmComplaintCategories.AsNoTracking().SingleAsync(x => x.CategoryCode == code)).Id;

    private static CreateCrmComplaintRequest Family(Guid categoryId, CrmComplaintLevel level = CrmComplaintLevel.Yellow) => new()
    {
        ReceivedAt = Wib(2026, 12, 14, 10, 0),
        IntakeChannel = CrmComplaintIntakeChannel.Direct,
        ReporterType = CrmComplaintReporterType.FamilyOrVisitor,
        ReporterName = "Ani Lestari",
        ReporterRelationship = "Anak",
        ReporterContact = "081234567890",
        Description = "AC kamar 305 rusak sejak semalam dan belum diperbaiki.",
        CategoryId = categoryId,
        Level = level
    };

    private static CreateCrmComplaintRequest Anonymous(Guid categoryId) => new()
    {
        ReceivedAt = Wib(2026, 12, 14, 9, 0),
        IntakeChannel = CrmComplaintIntakeChannel.SuggestionBox,
        ReporterType = CrmComplaintReporterType.Anonymous,
        Description = "Toilet lantai 2 kotor sejak pagi.",
        CategoryId = categoryId,
        Level = CrmComplaintLevel.Green
    };

    // ------------------------------------------------------------------
    // (1) AT-83 lewat endpoint
    // ------------------------------------------------------------------

    [Fact]
    public async Task Kriteria1_AT83_Kuning_14_Des_10_00_selesai_Kamis_17_Des_23_59_WIB_lewat_endpoint()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;

        var result = Assert.IsType<ObjectResult>(await sut.Controller().Create(Family(await CategoryAsync(sut.Context)), default));

        Assert.Equal(201, result.StatusCode);
        var body = Assert.IsType<ApiResponse<CrmComplaintDetailResponse>>(result.Value);
        Assert.Equal(201, body.StatusCode);
        var detail = body.Data!;
        Assert.Equal("PGD-000001", detail.ComplaintNumber);
        Assert.Equal(CrmComplaintStatus.Received, detail.Status);
        Assert.Equal(CrmComplaintLevel.Yellow, detail.Level);
        Assert.Equal("#F9A825", detail.LevelColorHex);
        Assert.Equal(Wib(2026, 12, 14, 10, 0), detail.ReceivedAt);
        Assert.Equal(CrmTime.EndOfWibDayUtc(new DateOnly(2026, 12, 17)), detail.ResolutionDueAt);
        Assert.Equal(Wib(2026, 12, 15, 10, 0), detail.InitialResponseDueAt);
        Assert.Equal("Ani Lestari", detail.ReporterDisplay);
        var received = Assert.Single(detail.Events);
        Assert.Equal((CrmComplaintEventType.Received, "Diterima, Kuning"), (received.EventType, received.ToValue));
        Assert.Equal(Actor, (await sut.Context.CrmServiceComplaints.AsNoTracking().SingleAsync()).CreateBy);
    }

    [Fact]
    public async Task Target_Merah_7_hari_kerja_dan_Hijau_24_jam_dari_waktu_diterima()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;
        var category = await CategoryAsync(sut.Context);

        var red = await sut.Service.CreateAsync(Family(category, CrmComplaintLevel.Red), Actor);
        var green = await sut.Service.CreateAsync(Family(category, CrmComplaintLevel.Green), Actor);

        Assert.Equal(CrmTime.EndOfWibDayUtc(new DateOnly(2026, 12, 23)), red.ResolutionDueAt);
        Assert.Equal(Wib(2026, 12, 15, 10, 0), green.ResolutionDueAt);
        Assert.Equal("PGD-000002", green.ComplaintNumber);
    }

    // ------------------------------------------------------------------
    // (2) VAL-33, VAL-34
    // ------------------------------------------------------------------

    [Fact]
    public async Task Kriteria2_VAL33_pelapor_Pasien_wajib_pasien_yang_ada()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;
        var category = await CategoryAsync(sut.Context);
        var merged = await CrmTestData.AddPatientAsync(sut.Context, p => p.MergedToPatientId = Guid.NewGuid());
        var inactive = await CrmTestData.AddPatientAsync(sut.Context, p => p.IsActive = false);
        var patient = await CrmTestData.AddPatientAsync(sut.Context, p => p.FullName = "Budi Santoso");

        CreateCrmComplaintRequest AsPatient(Guid? patientId) => new()
        {
            IntakeChannel = CrmComplaintIntakeChannel.Phone,
            ReporterType = CrmComplaintReporterType.Patient,
            PatientId = patientId,
            ReporterName = "diabaikan",
            ReporterContact = "diabaikan",
            Description = "Petugas pendaftaran tidak ramah.",
            CategoryId = category,
            Level = CrmComplaintLevel.Green
        };

        foreach (var patientId in new Guid?[] { null, Guid.NewGuid(), merged.Id, inactive.Id })
        {
            var ex = await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.CreateAsync(AsPatient(patientId), Actor));
            Assert.Equal(("VAL-33", "Pilih pasien pelapor dari pencarian No. RM, NIK, atau telepon."), (ex.Code, ex.Message));
        }

        var ok = await sut.Service.CreateAsync(AsPatient(patient.Id), Actor);
        Assert.Equal(("Budi Santoso", patient.Id), (ok.ReporterDisplay, ok.PatientSummary!.PatientId));
        Assert.Null(ok.ReporterName);
        Assert.Null(ok.ReporterContact);
        Assert.Equal(Now, ok.ReceivedAt);
    }

    [Fact]
    public async Task Kriteria2_VAL34_keluarga_wajib_nama_hubungan_kontak_dan_anonim_tanpa_identitas()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;
        var category = await CategoryAsync(sut.Context);

        var noContact = Family(category);
        noContact.ReporterContact = "  ";
        var ex = await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.CreateAsync(noContact, Actor));
        Assert.Equal(("VAL-34", "Isi nama, hubungan dengan pasien, dan kontak pelapor."), (ex.Code, ex.Message));

        var familyBadPatient = Family(category);
        familyBadPatient.PatientId = Guid.NewGuid();
        Assert.Equal("VAL-33", (await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.CreateAsync(familyBadPatient, Actor))).Code);

        foreach (var adjust in new Action<CreateCrmComplaintRequest>[]
                 {
                     r => r.ReporterName = "Ani",
                     r => r.ReporterContact = "0812",
                     r => r.ReporterRelationship = "Anak",
                     r => r.PatientId = Guid.NewGuid()
                 })
        {
            var anonymous = Anonymous(category);
            adjust(anonymous);
            var anonEx = await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.CreateAsync(anonymous, Actor));
            Assert.Equal(("VAL-34", "Pengaduan anonim tidak boleh berisi nama atau kontak pelapor."), (anonEx.Code, anonEx.Message));
        }

        var patient = await CrmTestData.AddPatientAsync(sut.Context, p => p.FullName = "Siti Aminah");
        var family = Family(category);
        family.PatientId = patient.Id;
        var created = await sut.Service.CreateAsync(family, Actor);
        Assert.Equal(("Ani Lestari", "Anak", "081234567890"), (created.ReporterDisplay, created.ReporterRelationship, created.ReporterContact));
        Assert.Equal("Siti Aminah", created.PatientSummary!.FullName);
        Assert.Equal(0, await sut.Context.CrmServiceComplaints.CountAsync(x => x.ReporterType == CrmComplaintReporterType.Anonymous));
    }

    [Fact]
    public async Task VAL35_sampai_38_dan_VAL44_ditolak_400()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;
        var category = await CategoryAsync(sut.Context);
        var inactiveCategory = await CategoryAsync(sut.Context, "LLN");
        await sut.Context.MstCrmComplaintCategories.Where(x => x.Id == inactiveCategory).ExecuteUpdateAsync(s => s.SetProperty(x => x.IsActive, false));

        async Task<CrmValidationException> Reject(Action<CreateCrmComplaintRequest> adjust)
        {
            var request = Family(category);
            adjust(request);
            return await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.CreateAsync(request, Actor));
        }

        Assert.Equal(("VAL-35", "Tulis uraian pengaduan minimal 10 karakter."), ((await Reject(r => r.Description = "  rusak  ")).Code, (await Reject(r => r.Description = "rusak")).Message));
        Assert.Equal("VAL-35", (await Reject(r => r.Description = new string('x', 4001))).Code);
        Assert.Equal(("VAL-36", "Cantumkan tautan unggahan media sosial."),
            ((await Reject(r => r.IntakeChannel = CrmComplaintIntakeChannel.SocialMedia)).Code,
             (await Reject(r => { r.IntakeChannel = CrmComplaintIntakeChannel.SocialMedia; r.SocialMediaUrl = "bukan tautan"; })).Message));

        // 14 Des: paling awal 7 Des 00.00 WIB.
        var tooOld = await Reject(r => r.ReceivedAt = Wib(2026, 12, 6, 23, 59));
        Assert.Equal(("VAL-37", "Waktu diterima harus antara 7 Des 2026 dan sekarang."), (tooOld.Code, tooOld.Message));
        Assert.Equal("VAL-37", (await Reject(r => r.ReceivedAt = Now.AddHours(1))).Code);
        Assert.Equal("VAL-37", (await Reject(r => r.IncidentAt = Now.AddDays(1))).Code);
        Assert.Equal(("VAL-38", "Kategori ini sudah tidak dipakai. Pilih kategori lain."),
            ((await Reject(r => r.CategoryId = inactiveCategory)).Code, (await Reject(r => r.CategoryId = Guid.NewGuid())).Message));
        Assert.Equal("VAL-44", (await Reject(r => { r.IsSuspectedIncident = true; r.SuspectedIncidentReason = "pendek"; })).Code);
        Assert.Equal("VAL-ENUM", (await Reject(r => r.Level = (CrmComplaintLevel)9)).Code);

        Assert.Equal(0, await sut.Context.CrmServiceComplaints.CountAsync());

        // Batas yang sah: tepat 7 Des 00.00 WIB, kotak saran (VAL-37 contoh 11 Des).
        var oldest = Family(category);
        oldest.ReceivedAt = Wib(2026, 12, 7, 0, 0);
        Assert.Equal(Wib(2026, 12, 7, 0, 0), (await sut.Service.CreateAsync(oldest, Actor)).ReceivedAt);
    }

    [Fact]
    public async Task Diduga_IKP_saat_dicatat_memaksa_Merah_dan_mencatat_alasan()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;
        var request = Family(await CategoryAsync(sut.Context, "KES"), CrmComplaintLevel.Green);
        request.IsSuspectedIncident = true;
        request.SuspectedIncidentReason = "Pasien jatuh di kamar mandi tanpa pendamping.";

        var created = await sut.Service.CreateAsync(request, Actor);

        Assert.Equal((CrmComplaintLevel.Red, true), (created.Level, created.IsSuspectedIncident));
        Assert.Equal(CrmTime.EndOfWibDayUtc(new DateOnly(2026, 12, 23)), created.ResolutionDueAt);
        var flagged = Assert.Single(created.Events, x => x.EventType == CrmComplaintEventType.IncidentFlagged);
        Assert.Equal("Pasien jatuh di kamar mandi tanpa pendamping.", flagged.Reason);
    }

    // ------------------------------------------------------------------
    // (3) DSN-CRM-09
    // ------------------------------------------------------------------

    [Fact]
    public async Task Kriteria3_pengaduan_anonim_tanpa_target_tanggapan_awal_dan_tidak_pernah_terlambat_tanggapan_awal()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;

        var created = await sut.Service.CreateAsync(Anonymous(await CategoryAsync(sut.Context)), Actor);

        Assert.Null(created.InitialResponseDueAt);
        Assert.Equal(Wib(2026, 12, 15, 9, 0), created.ResolutionDueAt);
        Assert.Equal(CrmServiceComplaintLabels.AnonymousReporter, created.ReporterDisplay);
        Assert.Null(created.PatientSummary);

        sut.Clock.UtcNow = Now.AddDays(10);
        var item = Assert.Single((await sut.Query.ListAsync(new CrmComplaintListQuery())).Items);
        Assert.False(item.IsInitialResponseLate);
        Assert.True(item.IsResolutionLate);
        Assert.Equal(0, (await sut.Query.GetSummaryAsync(new CrmComplaintListQuery())).InitialResponseLateCount);
    }

    // ------------------------------------------------------------------
    // (4) Tanda Terlambat dihitung backend
    // ------------------------------------------------------------------

    [Fact]
    public async Task Kriteria4_daftar_menampilkan_tanda_Terlambat_yang_dihitung_backend()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;
        var category = await CategoryAsync(sut.Context);

        // A: Kuning bernama, belum ditanggapi. B: sama, ditanggapi tepat waktu. C: Hijau anonim.
        // D: Kuning Selesai sesudah target. E: Kuning Selesai sebelum target.
        var a = await sut.Service.CreateAsync(Family(category), Actor);
        var b = await sut.Service.CreateAsync(Family(category), Actor);
        var c = await sut.Service.CreateAsync(Anonymous(category), Actor);
        var d = await sut.Service.CreateAsync(Family(category), Actor);
        var e = await sut.Service.CreateAsync(Family(category), Actor);
        await SetAsync(sut, b.Id, x => x.InitialResponseAt = Wib(2026, 12, 14, 15, 0));
        await SetAsync(sut, d.Id, x => Close(x, Wib(2026, 12, 18, 9, 0)));
        await SetAsync(sut, e.Id, x => Close(x, Wib(2026, 12, 16, 9, 0)));

        // Selasa 15 Des 11.00: tanggapan awal A lewat (10.00); belum ada yang lewat target selesai.
        sut.Clock.UtcNow = Wib(2026, 12, 15, 11, 0);
        var items = (await sut.Query.ListAsync(new CrmComplaintListQuery())).Items.ToDictionary(x => x.Id);
        Assert.True(items[a.Id].IsInitialResponseLate);
        Assert.False(items[b.Id].IsInitialResponseLate);
        Assert.False(items[c.Id].IsInitialResponseLate);
        Assert.False(items[a.Id].IsResolutionLate);
        Assert.True(items[d.Id].IsResolutionLate); // Selesai sesudah target tetap tercatat terlambat
        Assert.False(items[e.Id].IsResolutionLate);

        // Jumat 18 Des: A, B lewat target selesai; C (Hijau 24 jam) juga.
        sut.Clock.UtcNow = Wib(2026, 12, 18, 8, 0);
        var late = await sut.Query.ListAsync(new CrmComplaintListQuery { IsLate = CrmComplaintLateFilter.Resolution });
        Assert.Equal(new[] { a.Id, b.Id, c.Id, d.Id }.OrderBy(x => x), late.Items.Select(x => x.Id).OrderBy(x => x));
        Assert.All(late.Items, x => Assert.True(x.IsResolutionLate));

        var initialLate = await sut.Query.ListAsync(new CrmComplaintListQuery { IsLate = CrmComplaintLateFilter.InitialResponse });
        Assert.Equal(new[] { a.Id, d.Id, e.Id }.OrderBy(x => x), initialLate.Items.Select(x => x.Id).OrderBy(x => x));

        var summary = await sut.Query.GetSummaryAsync(new CrmComplaintListQuery());
        Assert.Equal((5, 3, 4, 5, 0), (summary.Total, summary.InitialResponseLateCount, summary.ResolutionLateCount, summary.AnyLateCount, summary.SuspectedIncidentCount));
        Assert.Equal(3, summary.ByStatus.Single(x => x.Key == CrmComplaintStatus.Received).Count);
        Assert.Equal(2, summary.ByStatus.Single(x => x.Key == CrmComplaintStatus.Closed).Count);
        Assert.Equal(("Kuning (sedang)", 4), (summary.ByLevel.Single(x => x.Key == CrmComplaintLevel.Yellow).Label, summary.ByLevel.Single(x => x.Key == CrmComplaintLevel.Yellow).Count));

        var detail = await sut.Query.GetDetailAsync(a.Id);
        Assert.True(detail.IsInitialResponseLate && detail.IsResolutionLate);
    }

    private static void Close(Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models.CrmServiceComplaint x, DateTime closedAt)
    {
        x.Status = CrmComplaintStatus.Closed;
        x.ClosureType = CrmComplaintClosureType.Resolved;
        x.ClosedAt = closedAt;
    }

    private static async Task SetAsync(Sut sut, Guid id, Action<Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models.CrmServiceComplaint> change)
    {
        using var ctx = sut.Db.CreateContext();
        change(await ctx.CrmServiceComplaints.SingleAsync(x => x.Id == id));
        await ctx.SaveChangesAsync();
    }

    // ------------------------------------------------------------------
    // (5) Detail tanpa isi klinis
    // ------------------------------------------------------------------

    [Fact]
    public async Task Kriteria5_detail_tanpa_isi_klinis_dan_log_tanpa_data_sensitif()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;
        var patient = await CrmTestData.AddPatientAsync(sut.Context, p =>
        {
            p.FullName = "Rudi Hartono";
            p.Notes = "CATATAN-KLINIS-RAHASIA";
            p.IdentityNumber = "3201010101010001";
            p.PhoneNumber = "081298765432";
        });
        var request = Family(await CategoryAsync(sut.Context));
        request.PatientId = patient.Id;

        var detail = await sut.Service.CreateAsync(request, Actor);
        var json = JsonSerializer.Serialize(await sut.Query.GetDetailAsync(detail.Id));

        Assert.DoesNotContain("CATATAN-KLINIS-RAHASIA", json);
        Assert.DoesNotContain("3201010101010001", json);
        Assert.DoesNotContain("081298765432", json);
        Assert.Equal("Rudi Hartono", detail.PatientSummary!.FullName);
        Assert.NotNull(detail.PatientSummary.IdentityNumberMasked);

        // Matriks audit: log perintah tanpa uraian, nama, atau kontak pelapor.
        var audit = Assert.Single(sut.Logs.Entries, x => x.Message.Contains("PGD-000001"));
        Assert.DoesNotContain("AC kamar 305", audit.Message);
        Assert.DoesNotContain("Ani Lestari", audit.Message);
        Assert.DoesNotContain("081234567890", audit.Message);
        Assert.Contains("tingkat Kuning", audit.Message);
    }

    // ------------------------------------------------------------------
    // Lanjutan, pencarian, pilihan
    // ------------------------------------------------------------------

    [Fact]
    public async Task VAL39_lanjutan_hanya_dari_induk_Selesai_dan_induk_menampilkan_tanda_lanjutan()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;
        var category = await CategoryAsync(sut.Context);
        var parent = await sut.Service.CreateAsync(Family(category), Actor);

        var followUp = Family(category);
        followUp.ParentComplaintId = parent.Id;
        var conflict = await Assert.ThrowsAsync<CrmConflictException>(() => sut.Service.CreateAsync(followUp, Actor));
        Assert.Equal("Pengaduan PGD-000001 belum selesai. Lanjutkan penanganannya, jangan buat pengaduan lanjutan.", conflict.Message);

        followUp.ParentComplaintId = Guid.NewGuid();
        Assert.Equal("VAL-39", (await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.CreateAsync(followUp, Actor))).Code);

        await SetAsync(sut, parent.Id, x => Close(x, Wib(2026, 12, 14, 15, 0)));
        followUp.ParentComplaintId = parent.Id;
        sut.Clock.UtcNow = Wib(2026, 12, 16, 8, 30);
        followUp.ReceivedAt = Wib(2026, 12, 16, 8, 0);
        var child = await sut.Service.CreateAsync(followUp, Actor);

        Assert.Equal(("PGD-000002", "PGD-000001"), (child.ComplaintNumber, child.ParentComplaint!.ComplaintNumber));
        Assert.Equal(CrmTime.EndOfWibDayUtc(new DateOnly(2026, 12, 21)), child.ResolutionDueAt);
        var parentDetail = await sut.Query.GetDetailAsync(parent.Id);
        Assert.True(parentDetail.HasFollowUpComplaint);
        Assert.Equal(child.Id, Assert.Single(parentDetail.FollowUpComplaints).Id);
        Assert.False(parentDetail.IsResolutionLate); // angka ketepatan waktu induk tidak berubah

        var withFollowUp = await sut.Query.ListAsync(new CrmComplaintListQuery { HasFollowUpComplaint = true });
        Assert.Equal(parent.Id, Assert.Single(withFollowUp.Items).Id);
    }

    [Fact]
    public async Task Daftar_menyaring_pencarian_tanggal_status_dan_paging()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;
        var category = await CategoryAsync(sut.Context);
        var patient = await CrmTestData.AddPatientAsync(sut.Context, p => p.FullName = "Bambang Wijaya");
        var asPatient = new CreateCrmComplaintRequest
        {
            ReceivedAt = Wib(2026, 12, 10, 8, 0),
            IntakeChannel = CrmComplaintIntakeChannel.Phone,
            ReporterType = CrmComplaintReporterType.Patient,
            PatientId = patient.Id,
            Description = "Antrean apotek terlalu lama.",
            CategoryId = await CategoryAsync(sut.Context, "WTG"),
            Level = CrmComplaintLevel.Green
        };
        var p1 = await sut.Service.CreateAsync(asPatient, Actor);
        var f2 = await sut.Service.CreateAsync(Family(category), Actor);
        var a3 = await sut.Service.CreateAsync(Anonymous(category), Actor);

        async Task<List<Guid>> Ids(CrmComplaintListQuery q) => (await sut.Query.ListAsync(q)).Items.Select(x => x.Id).ToList();

        Assert.Equal(new[] { f2.Id, a3.Id, p1.Id }, await Ids(new CrmComplaintListQuery()));
        Assert.Equal(new[] { p1.Id }, await Ids(new CrmComplaintListQuery { Search = "bambang" }));
        Assert.Equal(new[] { f2.Id }, await Ids(new CrmComplaintListQuery { Search = "LESTARI" }));
        Assert.Equal(new[] { f2.Id }, await Ids(new CrmComplaintListQuery { Search = "pgd-000002" }));
        Assert.Equal(new[] { a3.Id }, await Ids(new CrmComplaintListQuery { ReporterType = CrmComplaintReporterType.Anonymous }));
        Assert.Equal(new[] { p1.Id }, await Ids(new CrmComplaintListQuery { ReceivedTo = new DateOnly(2026, 12, 13) }));
        Assert.Equal(new[] { f2.Id, a3.Id }, await Ids(new CrmComplaintListQuery { ReceivedFrom = new DateOnly(2026, 12, 14) }));
        Assert.Equal(new[] { p1.Id }, await Ids(new CrmComplaintListQuery { Level = [CrmComplaintLevel.Green], CategoryId = asPatient.CategoryId }));
        Assert.Empty(await Ids(new CrmComplaintListQuery { Status = [CrmComplaintStatus.Forwarded] }));

        var page = await sut.Query.ListAsync(new CrmComplaintListQuery { PageNumber = 2, PageSize = 2 });
        Assert.Equal((3, 2), (page.TotalData, page.TotalPage));
        Assert.Equal(p1.Id, page.Items.Single().Id);
        Assert.Equal("Bambang Wijaya", (await sut.Query.ListAsync(new CrmComplaintListQuery { Search = "bambang" })).Items[0].ReporterDisplay);

        Assert.Equal("VAL-63", (await Assert.ThrowsAsync<CrmValidationException>(() =>
            sut.Query.ListAsync(new CrmComplaintListQuery { ReceivedFrom = new DateOnly(2026, 12, 14), ReceivedTo = new DateOnly(2026, 12, 13) }))).Code);
    }

    [Fact]
    public async Task Pilihan_formulir_filter_dan_cari_pasien()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;
        await sut.Context.MstCrmComplaintCategories.Where(x => x.CategoryCode == "LLN").ExecuteUpdateAsync(s => s.SetProperty(x => x.IsActive, false));
        sut.Context.MstDepartments.AddRange(
            new MstDepartment { DepartmentCode = "TKN", DepartmentName = "Teknik" },
            new MstDepartment { DepartmentCode = "OLD", DepartmentName = "Lama", IsActive = false });
        await sut.Context.SaveChangesAsync();
        await CrmTestData.AddPatientAsync(sut.Context, p => { p.FullName = "Dewi"; p.WhatsAppNumber = "085700001111"; });

        var form = await sut.Query.GetFormOptionsAsync();
        Assert.Equal(6, form.Categories.Count);
        Assert.DoesNotContain(form.Categories, x => x.CategoryCode == "LLN");
        Assert.Contains(form.Departments, x => x.DepartmentName == "Teknik");
        Assert.DoesNotContain(form.Departments, x => x.DepartmentCode == "OLD");
        Assert.Equal(("Kuning (sedang)", "3 hari kerja"), (form.Levels[1].Label, form.Levels[1].ResolutionTargetLabel));
        Assert.Equal(24, form.InitialResponseHours);
        Assert.Equal(Wib(2026, 12, 7, 0, 0), form.EarliestReceivedAt);

        var filters = await sut.Query.GetFilterMetadataAsync();
        Assert.Equal(7, filters.Categories.Count);
        Assert.Contains(filters.Categories, x => x.CategoryCode == "LLN" && !x.IsActive);
        Assert.Equal(new[] { "Diterima", "Diteruskan", "Dijawab", "Selesai" }, filters.Statuses.Select(x => x.Label));
        Assert.Equal(3, filters.LateFilters.Count);

        var found = await sut.Query.LookupPatientsAsync(new CrmPatientSearchQuery { Keyword = "0857000" });
        Assert.Equal("Dewi", Assert.Single(found.Items).FullName);
        Assert.Equal("VAL-33", (await Assert.ThrowsAsync<CrmValidationException>(() =>
            sut.Query.LookupPatientsAsync(new CrmPatientSearchQuery { Keyword = "de" }))).Code);
    }

    [Fact]
    public async Task Detail_tidak_ditemukan_404_lewat_controller()
    {
        var (db, sut) = await CreateAsync();
        using var _ = db;
        using var __ = sut;

        var missing = Assert.IsType<ObjectResult>(await sut.Controller().GetDetail(Guid.NewGuid(), default));
        Assert.Equal(404, missing.StatusCode);

        var bad = Family(await CategoryAsync(sut.Context));
        bad.Description = "x";
        var badResult = Assert.IsType<ObjectResult>(await sut.Controller().Create(bad, default));
        Assert.Equal(400, badResult.StatusCode);
    }

    // ------------------------------------------------------------------
    // Izin
    // ------------------------------------------------------------------

    [Fact]
    public void Izin_baca_Read_dan_catat_serta_cari_pasien_Create()
    {
        var actions = typeof(CrmServiceComplaintsController)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttributes().Any(a => a is Microsoft.AspNetCore.Mvc.Routing.HttpMethodAttribute))
            .ToDictionary(m => m.Name, m => m.GetCustomAttribute<AccessPermissionAttribute>()!.Arguments!.Take(2).Cast<string>().ToArray())
            .Where(x => x.Value[1] is "Read" or "Create")
            .ToDictionary(x => x.Key, x => x.Value);

        // BE-CRM-110: 7 endpoint baca/catat. Perintah alur Update/Close diuji di Be111.
        Assert.Equal(7, actions.Count);
        foreach (var (name, permission) in actions)
        {
            var expected = name is nameof(CrmServiceComplaintsController.Create) or nameof(CrmServiceComplaintsController.LookupPatients) ? "Create" : "Read";
            Assert.Equal(new[] { "CrmServiceComplaint", expected }, permission);
        }

        var access = typeof(CrmServiceComplaintsController).GetCustomAttribute<AccessControllerAttribute>()!;
        Assert.Equal(("CORPORATE_CRM_SERVICE_COMPLAINT", "CrmServiceComplaint"), (access.ModuleCode, access.ControllerName));
    }

    [Fact]
    public void Endpoint_pengaduan_lolos_PermissionRegistryValidator()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(new DiagnosticListener("uji"));
        services.AddSingleton<DiagnosticSource>(sp => sp.GetRequiredService<DiagnosticListener>());
        services.AddControllers().AddApplicationPart(typeof(CrmServiceComplaintsController).Assembly);
        using var provider = services.BuildServiceProvider();
        var actions = provider.GetRequiredService<IActionDescriptorCollectionProvider>();

        var result = new PermissionRegistryValidator(actions, NullLogger<PermissionRegistryValidator>.Instance)
            .ValidateAndReport(throwOnFailure: false);
        var findings = result.UnregisterableEndpoints
            .Concat(result.DuplicateResourceIdentities)
            .Concat(result.InvalidAccessTypes)
            .Concat(result.UnenforcedEndpoints)
            .Concat(result.NakedBusinessEndpoints)
            .Where(x => x.Contains("CustomerRelationshipManagement", StringComparison.Ordinal) || x.Contains("CrmServiceComplaint", StringComparison.Ordinal))
            .ToList();

        Assert.True(findings.Count == 0, string.Join(Environment.NewLine, findings));
        // 7 endpoint BE-CRM-110 + 10 perintah alur BE-CRM-111 + 5 endpoint IKP/eskalasi/pengawasan BE-CRM-113.
        Assert.Equal(22, actions.ActionDescriptors.Items.Count(x =>
            x.DisplayName != null && x.DisplayName.Contains(".ServiceComplaint.Controllers.CrmServiceComplaintsController.", StringComparison.Ordinal)));
    }
}

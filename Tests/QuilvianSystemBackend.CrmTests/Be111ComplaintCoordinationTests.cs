using System.Diagnostics;
using System.Reflection;
using System.Security.Claims;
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
using QuilvianSystemBackend.Areas.Corporate.CustomerRelationshipManagement.ServiceComplaint.Models;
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
/// BE-CRM-111: AT-86, AT-87, AT-119, AT-120, AT-121, AT-131, kenaikan tingkat tanpa mereset waktu mulai,
/// serta alur teruskan/alihkan/terima/kembalikan, tanggapan awal, koreksi isi, duplikat, izin, dan audit.
/// Jawaban unit (BE-CRM-112) disimulasikan langsung di basis data uji.
/// </summary>
public class Be111ComplaintCoordinationTests
{
    private static readonly Guid Actor = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000111");
    private static readonly Guid UnitUser = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000111");

    /// <summary>Senin 14 Des 2026 10.30 WIB.</summary>
    private static readonly DateTime Now = Wib(2026, 12, 14, 10, 30);

    private const string Secret = "RAHASIA";
    private const string ValidReason = "Alasan RAHASIA: pelapor menambah keterangan.";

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
        public Sut(TestDatabase db, Clock? clock = null)
        {
            Db = db;
            Clock = clock ?? new Clock(Now);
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
        public Clock Clock { get; }
        public ApplicationDbContext Context { get; }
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

    private sealed record Departments(Guid Teknik, Guid Housekeeping, Guid Inactive);

    private static async Task<(Sut Sut, Departments Dept)> CreateAsync()
    {
        var db = TestDatabase.Create();
        var teknik = new MstDepartment { DepartmentCode = "TKN", DepartmentName = "Teknik" };
        var housekeeping = new MstDepartment { DepartmentCode = "HKP", DepartmentName = "Housekeeping" };
        var inactive = new MstDepartment { DepartmentCode = "OLD", DepartmentName = "Lama", IsActive = false };
        using (var ctx = db.CreateContext())
        {
            await CrmMasterDataSeeder.SeedAsync(ctx, NullLogger.Instance);
            ctx.MstDepartments.AddRange(teknik, housekeeping, inactive);
            await ctx.SaveChangesAsync();
        }

        return (new Sut(db), new Departments(teknik.Id, housekeeping.Id, inactive.Id));
    }

    private static async Task<Guid> CategoryAsync(ApplicationDbContext ctx, string code = "FAS") =>
        (await ctx.MstCrmComplaintCategories.AsNoTracking().SingleAsync(x => x.CategoryCode == code)).Id;

    private static async Task<CrmComplaintDetailResponse> FamilyAsync(
        Sut sut,
        CrmComplaintLevel level = CrmComplaintLevel.Yellow,
        bool suspectedIncident = false) =>
        await sut.Service.CreateAsync(new CreateCrmComplaintRequest
        {
            ReceivedAt = Wib(2026, 12, 14, 10, 0),
            IntakeChannel = CrmComplaintIntakeChannel.Direct,
            ReporterType = CrmComplaintReporterType.FamilyOrVisitor,
            ReporterName = "Ani Lestari",
            ReporterRelationship = "Anak",
            ReporterContact = "081234567890",
            Description = "AC kamar 305 rusak sejak semalam dan belum diperbaiki.",
            CategoryId = await CategoryAsync(sut.Context),
            Level = level,
            IsSuspectedIncident = suspectedIncident,
            SuspectedIncidentReason = suspectedIncident ? "Pasien terpeleset di lantai basah kamar mandi." : null
        }, Actor);

    private static async Task<CrmComplaintDetailResponse> AnonymousAsync(Sut sut) =>
        await sut.Service.CreateAsync(new CreateCrmComplaintRequest
        {
            ReceivedAt = Wib(2026, 12, 14, 9, 0),
            IntakeChannel = CrmComplaintIntakeChannel.SuggestionBox,
            ReporterType = CrmComplaintReporterType.Anonymous,
            Description = "Toilet lantai 2 kotor sejak pagi.",
            CategoryId = await CategoryAsync(sut.Context),
            Level = CrmComplaintLevel.Green
        }, Actor);

    /// <summary>Versi data terkini dibaca dari konteks baru, seperti klien yang memuat ulang detail.</summary>
    private static async Task<Guid> RvAsync(Sut sut, Guid id)
    {
        using var ctx = sut.Db.CreateContext();
        return await ctx.CrmServiceComplaints.AsNoTracking().Where(x => x.Id == id).Select(x => x.RowVersion).SingleAsync();
    }

    private static async Task<CrmServiceComplaint> ReadAsync(Sut sut, Guid id)
    {
        using var ctx = sut.Db.CreateContext();
        return await ctx.CrmServiceComplaints.AsNoTracking().SingleAsync(x => x.Id == id);
    }

    /// <summary>Simulasi jawaban unit (BE-CRM-112): jawaban Menunggu, status Dijawab, versi baru.</summary>
    private static async Task<Guid> UnitAnswersAsync(Sut sut, Guid complaintId)
    {
        using var ctx = sut.Db.CreateContext();
        var complaint = await ctx.CrmServiceComplaints.SingleAsync(x => x.Id == complaintId);
        var response = new CrmServiceComplaintResponse
        {
            ComplaintId = complaint.Id,
            DepartmentId = complaint.ResponsibleDepartmentId!.Value,
            Cause = "Kompresor AC aus karena usia pakai.",
            ActionTaken = "Kompresor diganti oleh teknisi jaga.",
            Resolution = "AC kamar 305 sudah dingin kembali.",
            RespondedByUserId = UnitUser,
            RespondedAt = sut.Clock.UtcNow
        };
        ctx.CrmServiceComplaintResponses.Add(response);
        complaint.Status = CrmComplaintStatus.Answered;
        complaint.RowVersion = Guid.NewGuid();
        await ctx.SaveChangesAsync();
        sut.Context.ChangeTracker.Clear();
        return response.Id;
    }

    private static async Task<Guid> ForwardAndAnswerAsync(Sut sut, Guid id, Guid departmentId)
    {
        await sut.Service.ForwardAsync(id, new ForwardCrmComplaintRequest
        {
            DepartmentId = departmentId,
            ExpectedRowVersion = await RvAsync(sut, id)
        }, Actor);
        return await UnitAnswersAsync(sut, id);
    }

    private static async Task AcceptAsync(Sut sut, Guid id, Guid responseId) =>
        await sut.Service.AcceptResponseAsync(id, responseId, await RvAsync(sut, id), Actor);

    private static async Task<CrmComplaintDetailResponse> ConveyAsync(Sut sut, Guid id) =>
        await sut.Service.RecordResultConveyedAsync(id, new RecordCrmResultConveyedRequest
        {
            Method = CrmResultConveyMethod.Phone,
            Note = "Disampaikan lewat telepon, pelapor RAHASIA menerima.",
            ExpectedRowVersion = await RvAsync(sut, id)
        }, Actor);

    private static int Status(IActionResult result) => Assert.IsAssignableFrom<ObjectResult>(result).StatusCode!.Value;

    // ------------------------------------------------------------------
    // FR-CRM-152: menaikkan tingkat tidak mereset waktu mulai
    // ------------------------------------------------------------------

    [Fact]
    public async Task Naik_ke_Merah_15_Des_jatuh_tempo_Rabu_23_Des_dari_waktu_diterima()
    {
        var (sut, _) = await CreateAsync();
        using var __ = sut;
        var created = await FamilyAsync(sut);
        Assert.Equal(CrmTime.EndOfWibDayUtc(new DateOnly(2026, 12, 17)), created.ResolutionDueAt);

        sut.Clock.UtcNow = Wib(2026, 12, 15, 9, 0);
        var detail = await sut.Service.ChangeLevelAsync(created.Id, new ChangeCrmComplaintLevelRequest
        {
            Level = CrmComplaintLevel.Red,
            Reason = ValidReason,
            ExpectedRowVersion = created.RowVersion
        }, Actor);

        Assert.Equal(CrmComplaintLevel.Red, detail.Level);
        Assert.Equal(CrmTime.EndOfWibDayUtc(new DateOnly(2026, 12, 23)), detail.ResolutionDueAt);
        Assert.Equal(created.ReceivedAt, detail.ReceivedAt);
        Assert.Equal(created.InitialResponseDueAt, detail.InitialResponseDueAt);
        Assert.NotEqual(created.RowVersion, detail.RowVersion);

        var change = Assert.Single(detail.Events, x => x.EventType == CrmComplaintEventType.LevelChanged);
        Assert.Equal(("Kuning", "Merah", ValidReason), (change.FromValue, change.ToValue, change.Reason));

        // Turun lagi ke Hijau: target dihitung ulang dari waktu diterima, bukan dari waktu perubahan.
        var green = await sut.Service.ChangeLevelAsync(created.Id, new ChangeCrmComplaintLevelRequest
        {
            Level = CrmComplaintLevel.Green,
            Reason = ValidReason,
            ExpectedRowVersion = detail.RowVersion
        }, Actor);
        Assert.Equal(created.ReceivedAt.AddHours(24), green.ResolutionDueAt);
    }

    [Fact]
    public async Task Ubah_tingkat_VAL40_IKP_tetap_Merah_VAL44_alasan_dan_tingkat_sama()
    {
        var (sut, _) = await CreateAsync();
        using var __ = sut;
        var incident = await FamilyAsync(sut, suspectedIncident: true);

        var lower = await Assert.ThrowsAsync<CrmConflictException>(() => sut.Service.ChangeLevelAsync(incident.Id, new ChangeCrmComplaintLevelRequest
        {
            Level = CrmComplaintLevel.Yellow,
            Reason = ValidReason,
            ExpectedRowVersion = incident.RowVersion
        }, Actor));
        Assert.Equal(CrmServiceComplaintService.IncidentMustStayRedMessage, lower.Message);

        var plain = await FamilyAsync(sut);
        var shortReason = await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.ChangeLevelAsync(plain.Id, new ChangeCrmComplaintLevelRequest
        {
            Level = CrmComplaintLevel.Red,
            Reason = "singkat",
            ExpectedRowVersion = plain.RowVersion
        }, Actor));
        Assert.Equal("VAL-44", shortReason.Code);
        Assert.Equal("Tulis alasan minimal 10 karakter.", shortReason.Message);

        var same = await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.ChangeLevelAsync(plain.Id, new ChangeCrmComplaintLevelRequest
        {
            Level = CrmComplaintLevel.Yellow,
            Reason = ValidReason,
            ExpectedRowVersion = plain.RowVersion
        }, Actor));
        Assert.Equal("VAL-NOCHANGE", same.Code);
        Assert.Equal(plain.RowVersion, await RvAsync(sut, plain.Id));
    }

    // ------------------------------------------------------------------
    // AT-131 / FR-CRM-166 / VAL-17
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT131_dua_petugas_ubah_tingkat_versi_sama_satu_berhasil_satu_409()
    {
        var (sut, _) = await CreateAsync();
        using var __ = sut;
        var created = await FamilyAsync(sut);
        var request = () => new ChangeCrmComplaintLevelRequest { Level = CrmComplaintLevel.Red, Reason = ValidReason, ExpectedRowVersion = created.RowVersion };

        // Petugas B sudah membaca baris (versi lama) sebelum petugas A menyimpan: pemeriksaan di memori lolos,
        // sehingga yang menolak adalah token konkurensi RowVersion pada UPDATE.
        using var officerB = new Sut(sut.Db, sut.Clock);
        await officerB.Context.CrmServiceComplaints.SingleAsync(x => x.Id == created.Id);

        Assert.Equal(200, Status(await sut.Controller().ChangeLevel(created.Id, request(), default)));
        var second = Assert.IsType<ObjectResult>(await officerB.Controller().ChangeLevel(created.Id, request(), default));
        Assert.Equal(409, second.StatusCode);
        Assert.Equal(CrmServiceComplaintService.StaleRowVersionMessage, Assert.IsType<ApiResponse<object>>(second.Value).Message);

        // Petugas ketiga yang membaca ulang sesudahnya juga ditolak bila mengirim versi lama.
        using var officerC = new Sut(sut.Db, sut.Clock);
        Assert.Equal(409, Status(await officerC.Controller().ChangeLevel(created.Id, request(), default)));

        using var ctx = sut.Db.CreateContext();
        Assert.Equal(1, await ctx.CrmServiceComplaintEvents.CountAsync(x => x.ComplaintId == created.Id && x.EventType == CrmComplaintEventType.LevelChanged));
    }

    // ------------------------------------------------------------------
    // AT-119 / VAL-42: Selesai bersifat akhir
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT119_perintah_apa_pun_atas_pengaduan_Selesai_ditolak_409()
    {
        var (sut, dept) = await CreateAsync();
        using var __ = sut;
        var original = await FamilyAsync(sut);
        var duplicate = await FamilyAsync(sut);
        var closed = await sut.Service.CloseAsDuplicateAsync(duplicate.Id, new CloseCrmComplaintAsDuplicateRequest
        {
            DuplicateOfComplaintId = original.Id,
            ExpectedRowVersion = duplicate.RowVersion
        }, Actor);
        var rv = closed.RowVersion;
        var controller = sut.Controller();

        var results = new[]
        {
            await controller.ChangeLevel(duplicate.Id, new ChangeCrmComplaintLevelRequest { Level = CrmComplaintLevel.Red, Reason = ValidReason, ExpectedRowVersion = rv }, default),
            await controller.Forward(duplicate.Id, new ForwardCrmComplaintRequest { DepartmentId = dept.Teknik, ExpectedRowVersion = rv }, default),
            await controller.CorrectContent(duplicate.Id, new CorrectCrmComplaintContentRequest
            {
                Description = "Uraian baru yang cukup panjang.", CategoryId = closed.CategoryId, Reason = ValidReason, ExpectedRowVersion = rv
            }, default),
            await controller.RecordInitialResponse(duplicate.Id, new RecordCrmInitialResponseRequest { Note = "Ditelepon.", ExpectedRowVersion = rv }, default),
            await controller.RecordResultConveyed(duplicate.Id, new RecordCrmResultConveyedRequest { Method = CrmResultConveyMethod.Phone, ExpectedRowVersion = rv }, default),
            await controller.Close(duplicate.Id, new CloseCrmComplaintRequest { ExpectedRowVersion = rv }, default),
            await controller.CloseAsDuplicate(duplicate.Id, new CloseCrmComplaintAsDuplicateRequest { DuplicateOfComplaintId = original.Id, ExpectedRowVersion = rv }, default)
        };

        foreach (var result in results)
        {
            var objectResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(409, objectResult.StatusCode);
            Assert.Equal(CrmServiceComplaintService.ClosedComplaintMessage, Assert.IsType<ApiResponse<object>>(objectResult.Value).Message);
        }

        var stored = await ReadAsync(sut, duplicate.Id);
        Assert.Equal((CrmComplaintStatus.Closed, CrmComplaintLevel.Yellow, rv), (stored.Status, stored.Level, stored.RowVersion));
    }

    // ------------------------------------------------------------------
    // AT-120 / AT-121: pengaduan lanjutan
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT120_lanjutan_dengan_induk_belum_Selesai_409()
    {
        var (sut, dept) = await CreateAsync();
        using var __ = sut;
        var parent = await FamilyAsync(sut);
        await ForwardAndAnswerAsync(sut, parent.Id, dept.Teknik);

        var request = new CreateCrmComplaintRequest
        {
            IntakeChannel = CrmComplaintIntakeChannel.Phone,
            ReporterType = CrmComplaintReporterType.Anonymous,
            Description = "AC kamar 305 rusak lagi.",
            CategoryId = await CategoryAsync(sut.Context),
            Level = CrmComplaintLevel.Yellow,
            ParentComplaintId = parent.Id
        };
        var result = Assert.IsType<ObjectResult>(await sut.Controller().Create(request, default));
        Assert.Equal(409, result.StatusCode);
        Assert.Equal(
            $"Pengaduan {parent.ComplaintNumber} belum selesai. Lanjutkan penanganannya, jangan buat pengaduan lanjutan.",
            Assert.IsType<ApiResponse<object>>(result.Value).Message);
    }

    [Fact]
    public async Task AT121_lanjutan_dari_induk_Selesai_tepat_waktu_induk_tetap_tepat_waktu()
    {
        var (sut, dept) = await CreateAsync();
        using var __ = sut;
        var parent = await FamilyAsync(sut);
        var responseId = await ForwardAndAnswerAsync(sut, parent.Id, dept.Teknik);
        await AcceptAsync(sut, parent.Id, responseId);
        await ConveyAsync(sut, parent.Id);
        var closed = await sut.Service.CloseAsync(parent.Id, new CloseCrmComplaintRequest { ExpectedRowVersion = await RvAsync(sut, parent.Id) }, Actor);
        Assert.Equal((CrmComplaintStatus.Closed, CrmComplaintClosureType.Resolved), (closed.Status, closed.ClosureType));
        Assert.False(closed.IsResolutionLate);

        // Keluhan kedua pada 18 Des, sesudah target selesai induk (17 Des 23.59) lewat.
        sut.Clock.UtcNow = Wib(2026, 12, 18, 8, 0);
        var child = await sut.Service.CreateAsync(new CreateCrmComplaintRequest
        {
            IntakeChannel = CrmComplaintIntakeChannel.Phone,
            ReporterType = CrmComplaintReporterType.FamilyOrVisitor,
            ReporterName = "Ani Lestari",
            ReporterRelationship = "Anak",
            ReporterContact = "081234567890",
            Description = "AC kamar 305 rusak lagi sejak pagi.",
            CategoryId = closed.CategoryId,
            Level = CrmComplaintLevel.Yellow,
            ParentComplaintId = parent.Id
        }, Actor);
        Assert.Equal(parent.Id, child.ParentComplaint!.Id);
        Assert.Equal(sut.Clock.UtcNow, child.ReceivedAt);

        sut.Context.ChangeTracker.Clear();
        var parentAfter = await sut.Query.GetDetailAsync(parent.Id);
        Assert.True(parentAfter.HasFollowUpComplaint);
        Assert.Equal(child.Id, Assert.Single(parentAfter.FollowUpComplaints).Id);
        Assert.False(parentAfter.IsResolutionLate);
        Assert.Equal((CrmComplaintStatus.Closed, closed.ClosedAt, closed.RowVersion), (parentAfter.Status, parentAfter.ClosedAt, parentAfter.RowVersion));
    }

    // ------------------------------------------------------------------
    // AT-86 / AT-87 / VAL-41: penutupan
    // ------------------------------------------------------------------

    [Fact]
    public async Task AT86_tutup_pengaduan_bernama_tanpa_penyampaian_hasil_409()
    {
        var (sut, dept) = await CreateAsync();
        using var __ = sut;
        var created = await FamilyAsync(sut);

        // Diteruskan tanpa jawaban unit: tunggu jawaban.
        await sut.Service.ForwardAsync(created.Id, new ForwardCrmComplaintRequest { DepartmentId = dept.Teknik, ExpectedRowVersion = created.RowVersion }, Actor);
        var waiting = await Assert.ThrowsAsync<CrmConflictException>(async () =>
            await sut.Service.CloseAsync(created.Id, new CloseCrmComplaintRequest { ExpectedRowVersion = await RvAsync(sut, created.Id) }, Actor));
        Assert.Equal(CrmServiceComplaintService.WaitForUnitAnswerMessage, waiting.Message);

        // Dijawab tetapi jawaban belum diterima.
        var responseId = await UnitAnswersAsync(sut, created.Id);
        await Assert.ThrowsAsync<CrmConflictException>(async () =>
            await sut.Service.CloseAsync(created.Id, new CloseCrmComplaintRequest { ExpectedRowVersion = await RvAsync(sut, created.Id) }, Actor));

        // AT-86: jawaban diterima, hasil belum disampaikan.
        await AcceptAsync(sut, created.Id, responseId);
        var result = Assert.IsType<ObjectResult>(await sut.Controller().Close(
            created.Id, new CloseCrmComplaintRequest { ExpectedRowVersion = await RvAsync(sut, created.Id) }, default));
        Assert.Equal(409, result.StatusCode);
        Assert.Equal(CrmServiceComplaintService.ResultNotConveyedMessage, Assert.IsType<ApiResponse<object>>(result.Value).Message);
        Assert.Equal(CrmComplaintStatus.Answered, (await ReadAsync(sut, created.Id)).Status);

        // Sesudah penyampaian hasil tercatat, penutupan berhasil.
        var conveyed = await ConveyAsync(sut, created.Id);
        Assert.Equal(CrmResultConveyMethod.Phone, conveyed.ResultConveyedMethod);
        Assert.Equal(200, Status(await sut.Controller().Close(
            created.Id, new CloseCrmComplaintRequest { ExpectedRowVersion = conveyed.RowVersion }, default)));
        var stored = await ReadAsync(sut, created.Id);
        Assert.Equal((CrmComplaintStatus.Closed, CrmComplaintClosureType.Resolved, Actor), (stored.Status, stored.ClosureType, stored.ClosedByUserId!.Value));
    }

    [Fact]
    public async Task AT87_tutup_pengaduan_anonim_dengan_keterangan_tanpa_penyampaian_hasil()
    {
        var (sut, dept) = await CreateAsync();
        using var __ = sut;
        var created = await AnonymousAsync(sut);
        var responseId = await ForwardAndAnswerAsync(sut, created.Id, dept.Teknik);
        await AcceptAsync(sut, created.Id, responseId);

        // Anonim: penyampaian hasil tidak dapat dicatat.
        await Assert.ThrowsAsync<CrmConflictException>(() => ConveyAsync(sut, created.Id));

        var noNote = await Assert.ThrowsAsync<CrmValidationException>(async () =>
            await sut.Service.CloseAsync(created.Id, new CloseCrmComplaintRequest { ExpectedRowVersion = await RvAsync(sut, created.Id) }, Actor));
        Assert.Equal(("VAL-41", CrmServiceComplaintService.AnonymousClosureNoteMessage), (noNote.Code, noNote.Message));

        var detail = await sut.Service.CloseAsync(created.Id, new CloseCrmComplaintRequest
        {
            AnonymousClosureNote = "Pelapor anonim, hasil tidak dapat disampaikan.",
            ExpectedRowVersion = await RvAsync(sut, created.Id)
        }, Actor);

        Assert.Equal((CrmComplaintStatus.Closed, CrmComplaintClosureType.Resolved), (detail.Status, detail.ClosureType));
        Assert.Null(detail.ResultConveyedAt);
        Assert.Equal("Pelapor anonim, hasil tidak dapat disampaikan.", detail.AnonymousClosureNote);
        Assert.Contains(detail.Events, x => x.EventType == CrmComplaintEventType.Closed && x.ToValue == "Selesai");
    }

    // ------------------------------------------------------------------
    // Teruskan, alihkan, terima, kembalikan (CRM-DEC-060, G-04, VAL-43)
    // ------------------------------------------------------------------

    [Fact]
    public async Task Teruskan_alihkan_kembalikan_terima_jawaban_unit()
    {
        var (sut, dept) = await CreateAsync();
        using var __ = sut;
        var created = await FamilyAsync(sut);

        var inactive = await Assert.ThrowsAsync<CrmValidationException>(() =>
            sut.Service.ForwardAsync(created.Id, new ForwardCrmComplaintRequest { DepartmentId = dept.Inactive, ExpectedRowVersion = created.RowVersion }, Actor));
        Assert.Equal("VAL-DEPARTMENT", inactive.Code);

        await Assert.ThrowsAsync<CrmConflictException>(() => sut.Service.ReassignAsync(created.Id, new ReassignCrmComplaintRequest
        {
            DepartmentId = dept.Housekeeping, Reason = ValidReason, ExpectedRowVersion = created.RowVersion
        }, Actor));

        var forwarded = await sut.Service.ForwardAsync(created.Id, new ForwardCrmComplaintRequest { DepartmentId = dept.Teknik, ExpectedRowVersion = created.RowVersion }, Actor);
        Assert.Equal((CrmComplaintStatus.Forwarded, dept.Teknik), (forwarded.Status, forwarded.DepartmentId!.Value));
        await Assert.ThrowsAsync<CrmConflictException>(() =>
            sut.Service.ForwardAsync(created.Id, new ForwardCrmComplaintRequest { DepartmentId = dept.Housekeeping, ExpectedRowVersion = forwarded.RowVersion }, Actor));

        var sameDept = await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.ReassignAsync(created.Id, new ReassignCrmComplaintRequest
        {
            DepartmentId = dept.Teknik, Reason = ValidReason, ExpectedRowVersion = forwarded.RowVersion
        }, Actor));
        Assert.Equal("VAL-NOCHANGE", sameDept.Code);
        var noReason = await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.ReassignAsync(created.Id, new ReassignCrmComplaintRequest
        {
            DepartmentId = dept.Housekeeping, ExpectedRowVersion = forwarded.RowVersion
        }, Actor));
        Assert.Equal("VAL-44", noReason.Code);

        var reassigned = await sut.Service.ReassignAsync(created.Id, new ReassignCrmComplaintRequest
        {
            DepartmentId = dept.Housekeeping, Reason = ValidReason, ExpectedRowVersion = forwarded.RowVersion
        }, Actor);
        Assert.Equal((CrmComplaintStatus.Forwarded, "Housekeeping"), (reassigned.Status, reassigned.DepartmentName));
        Assert.Equal(created.ResolutionDueAt, reassigned.ResolutionDueAt);
        var reassignEvent = Assert.Single(reassigned.Events, x => x.EventType == CrmComplaintEventType.DepartmentReassigned);
        Assert.Equal(("Teknik", "Housekeeping", ValidReason), (reassignEvent.FromValue, reassignEvent.ToValue, reassignEvent.Reason));

        // Unit menjawab: VAL-43 mencegah pengalihan.
        var firstAnswer = await UnitAnswersAsync(sut, created.Id);
        var blocked = await Assert.ThrowsAsync<CrmConflictException>(async () => await sut.Service.ReassignAsync(created.Id, new ReassignCrmComplaintRequest
        {
            DepartmentId = dept.Teknik, Reason = ValidReason, ExpectedRowVersion = await RvAsync(sut, created.Id)
        }, Actor));
        Assert.Equal(CrmServiceComplaintService.UnitAlreadyAnsweredMessage, blocked.Message);

        // Kembalikan dengan alasan: Diteruskan lagi ke unit yang sama, jawaban lama tetap tersimpan.
        var returned = await sut.Service.ReturnResponseAsync(created.Id, firstAnswer, new ReturnCrmComplaintResponseRequest
        {
            Reason = "Penyebab belum dijelaskan RAHASIA.", ExpectedRowVersion = await RvAsync(sut, created.Id)
        }, Actor);
        Assert.Equal((CrmComplaintStatus.Forwarded, dept.Housekeeping), (returned.Status, returned.DepartmentId!.Value));
        var oldAnswer = Assert.Single(returned.UnitAnswers);
        Assert.Equal((CrmComplaintResponseReview.Returned, "Penyebab belum dijelaskan RAHASIA."), (oldAnswer.ReviewOutcome, oldAnswer.ReturnReason));
        Assert.Contains(returned.Events, x => x.EventType == CrmComplaintEventType.Returned && x.FromValue == "Dijawab" && x.ToValue == "Diteruskan");

        // Jawaban yang sudah dikembalikan tidak dapat ditinjau lagi.
        await Assert.ThrowsAsync<CrmConflictException>(() => AcceptAsync(sut, created.Id, firstAnswer));

        // Jawaban kedua diterima; jawaban yang diterima tidak dapat dikembalikan.
        sut.Clock.UtcNow = Now.AddHours(2);
        var secondAnswer = await UnitAnswersAsync(sut, created.Id);
        await Assert.ThrowsAsync<CrmNotFoundException>(async () => await sut.Service.AcceptResponseAsync(created.Id, Guid.NewGuid(), await RvAsync(sut, created.Id), Actor));
        await AcceptAsync(sut, created.Id, secondAnswer);
        await Assert.ThrowsAsync<CrmConflictException>(async () => await sut.Service.ReturnResponseAsync(created.Id, secondAnswer, new ReturnCrmComplaintResponseRequest
        {
            Reason = ValidReason, ExpectedRowVersion = await RvAsync(sut, created.Id)
        }, Actor));

        sut.Context.ChangeTracker.Clear();
        var detail = await sut.Query.GetDetailAsync(created.Id);
        Assert.Equal(CrmComplaintStatus.Answered, detail.Status);
        Assert.Equal(2, detail.UnitAnswers.Count);
        Assert.Contains(detail.UnitAnswers, x => x.Id == secondAnswer && x.ReviewOutcome == CrmComplaintResponseReview.Accepted);
    }

    // ------------------------------------------------------------------
    // Tanggapan awal, koreksi isi, duplikat
    // ------------------------------------------------------------------

    [Fact]
    public async Task Tanggapan_awal_dicatat_sekali_dan_tidak_terlambat()
    {
        var (sut, _) = await CreateAsync();
        using var __ = sut;
        var created = await FamilyAsync(sut);

        var early = await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.RecordInitialResponseAsync(created.Id, new RecordCrmInitialResponseRequest
        {
            RespondedAt = Wib(2026, 12, 14, 9, 0), Note = "Ditelepon.", ExpectedRowVersion = created.RowVersion
        }, Actor));
        Assert.Equal("VAL-INPUT", early.Code);

        var detail = await sut.Service.RecordInitialResponseAsync(created.Id, new RecordCrmInitialResponseRequest
        {
            Note = "Ditelepon, pelapor diberi tahu teknisi menuju kamar.", ExpectedRowVersion = created.RowVersion
        }, Actor);
        Assert.Equal(Now, detail.InitialResponseAt);
        Assert.Contains(detail.Events, x => x.EventType == CrmComplaintEventType.InitialResponse && x.ToValue == "14 Des 2026 10.30");

        sut.Clock.UtcNow = Wib(2026, 12, 16, 8, 0);
        sut.Context.ChangeTracker.Clear();
        Assert.False((await sut.Query.GetDetailAsync(created.Id)).IsInitialResponseLate);

        var twice = await Assert.ThrowsAsync<CrmConflictException>(() => sut.Service.RecordInitialResponseAsync(created.Id, new RecordCrmInitialResponseRequest
        {
            Note = "Ditelepon lagi.", ExpectedRowVersion = detail.RowVersion
        }, Actor));
        Assert.Equal("Tanggapan awal sudah tercatat.", twice.Message);
    }

    [Fact]
    public async Task Koreksi_isi_menyimpan_versi_lama_beserta_alasan_tanpa_mengubah_target()
    {
        var (sut, _) = await CreateAsync();
        using var __ = sut;
        var created = await FamilyAsync(sut);
        var service = await CategoryAsync(sut.Context, "PLY");
        var inactiveCategory = await CategoryAsync(sut.Context, "LLN");
        await sut.Context.MstCrmComplaintCategories.Where(x => x.CategoryCode == "LLN").ExecuteUpdateAsync(s => s.SetProperty(x => x.IsActive, false));

        var inactive = await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.CorrectContentAsync(created.Id, new CorrectCrmComplaintContentRequest
        {
            Description = created.Description, CategoryId = inactiveCategory, Reason = ValidReason, ExpectedRowVersion = created.RowVersion
        }, Actor));
        Assert.Equal("VAL-38", inactive.Code);

        var unchanged = await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.CorrectContentAsync(created.Id, new CorrectCrmComplaintContentRequest
        {
            Description = created.Description, CategoryId = created.CategoryId, Reason = ValidReason, ExpectedRowVersion = created.RowVersion
        }, Actor));
        Assert.Equal("VAL-NOCHANGE", unchanged.Code);

        var shortText = await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.CorrectContentAsync(created.Id, new CorrectCrmComplaintContentRequest
        {
            Description = "rusak", CategoryId = created.CategoryId, Reason = ValidReason, ExpectedRowVersion = created.RowVersion
        }, Actor));
        Assert.Equal("VAL-35", shortText.Code);

        var corrected = await sut.Service.CorrectContentAsync(created.Id, new CorrectCrmComplaintContentRequest
        {
            Description = "AC kamar 305 RAHASIA bocor dan berisik sejak semalam.",
            CategoryId = service,
            IncidentLocation = "Kamar 305",
            Reason = ValidReason,
            ExpectedRowVersion = created.RowVersion
        }, Actor);

        Assert.Equal("AC kamar 305 RAHASIA bocor dan berisik sejak semalam.", corrected.Description);
        Assert.Equal((service, "Kamar 305"), (corrected.CategoryId, corrected.IncidentLocation));
        Assert.Equal((created.ResolutionDueAt, created.ReceivedAt), (corrected.ResolutionDueAt, corrected.ReceivedAt));
        var correction = Assert.Single(corrected.Events, x => x.EventType == CrmComplaintEventType.ContentCorrected);
        Assert.Equal(created.Description, correction.PreviousContent);
        Assert.Equal(ValidReason, correction.Reason);
        Assert.Contains("Kategori Fasilitas", correction.FromValue);
        Assert.Contains("Lokasi Kamar 305", correction.ToValue);
    }

    [Fact]
    public async Task Tutup_sebagai_duplikat_menunjuk_induk_lain()
    {
        var (sut, dept) = await CreateAsync();
        using var __ = sut;
        var original = await FamilyAsync(sut);
        var duplicate = await FamilyAsync(sut);
        await sut.Service.ForwardAsync(duplicate.Id, new ForwardCrmComplaintRequest { DepartmentId = dept.Teknik, ExpectedRowVersion = duplicate.RowVersion }, Actor);
        var rv = await RvAsync(sut, duplicate.Id);

        var self = Assert.IsType<ObjectResult>(await sut.Controller().CloseAsDuplicate(
            duplicate.Id, new CloseCrmComplaintAsDuplicateRequest { DuplicateOfComplaintId = duplicate.Id, ExpectedRowVersion = rv }, default));
        Assert.Equal(400, self.StatusCode);
        await Assert.ThrowsAsync<CrmValidationException>(() => sut.Service.CloseAsDuplicateAsync(
            duplicate.Id, new CloseCrmComplaintAsDuplicateRequest { DuplicateOfComplaintId = Guid.NewGuid(), ExpectedRowVersion = rv }, Actor));

        var closed = await sut.Service.CloseAsDuplicateAsync(
            duplicate.Id, new CloseCrmComplaintAsDuplicateRequest { DuplicateOfComplaintId = original.Id, ExpectedRowVersion = rv }, Actor);
        Assert.Equal((CrmComplaintStatus.Closed, CrmComplaintClosureType.Duplicate), (closed.Status, closed.ClosureType));
        Assert.Equal(original.Id, closed.DuplicateOfComplaint!.Id);
        var evt = Assert.Single(closed.Events, x => x.EventType == CrmComplaintEventType.ClosedAsDuplicate);
        Assert.Equal(("Diteruskan", $"Duplikat dari {original.ComplaintNumber}"), (evt.FromValue, evt.ToValue));
    }

    // ------------------------------------------------------------------
    // Audit tanpa data sensitif
    // ------------------------------------------------------------------

    [Fact]
    public async Task Audit_setiap_perintah_tanpa_uraian_alasan_catatan_maupun_identitas_pelapor()
    {
        var (sut, dept) = await CreateAsync();
        using var __ = sut;
        var created = await FamilyAsync(sut);
        await sut.Service.CorrectContentAsync(created.Id, new CorrectCrmComplaintContentRequest
        {
            Description = "Uraian RAHASIA hasil koreksi petugas.", CategoryId = created.CategoryId, Reason = ValidReason, ExpectedRowVersion = created.RowVersion
        }, Actor);
        await sut.Service.ChangeLevelAsync(created.Id, new ChangeCrmComplaintLevelRequest
        {
            Level = CrmComplaintLevel.Red, Reason = ValidReason, ExpectedRowVersion = await RvAsync(sut, created.Id)
        }, Actor);
        await sut.Service.RecordInitialResponseAsync(created.Id, new RecordCrmInitialResponseRequest
        {
            Note = "Catatan RAHASIA tanggapan awal.", ExpectedRowVersion = await RvAsync(sut, created.Id)
        }, Actor);
        await sut.Service.ForwardAsync(created.Id, new ForwardCrmComplaintRequest { DepartmentId = dept.Teknik, ExpectedRowVersion = await RvAsync(sut, created.Id) }, Actor);
        await sut.Service.ReassignAsync(created.Id, new ReassignCrmComplaintRequest
        {
            DepartmentId = dept.Housekeeping, Reason = ValidReason, ExpectedRowVersion = await RvAsync(sut, created.Id)
        }, Actor);
        var first = await UnitAnswersAsync(sut, created.Id);
        await sut.Service.ReturnResponseAsync(created.Id, first, new ReturnCrmComplaintResponseRequest
        {
            Reason = ValidReason, ExpectedRowVersion = await RvAsync(sut, created.Id)
        }, Actor);
        sut.Clock.UtcNow = Now.AddHours(1);
        var second = await UnitAnswersAsync(sut, created.Id);
        await AcceptAsync(sut, created.Id, second);
        await ConveyAsync(sut, created.Id);
        await sut.Service.CloseAsync(created.Id, new CloseCrmComplaintRequest { ExpectedRowVersion = await RvAsync(sut, created.Id) }, Actor);

        var other = await FamilyAsync(sut);
        await sut.Service.CloseAsDuplicateAsync(other.Id, new CloseCrmComplaintAsDuplicateRequest
        {
            DuplicateOfComplaintId = created.Id, Reason = ValidReason, ExpectedRowVersion = other.RowVersion
        }, Actor);

        var audits = sut.Logs.Entries
            .Where(x => x.Message.Contains("ServiceComplaint.", StringComparison.Ordinal) || x.Message.Contains("PGD-", StringComparison.Ordinal))
            .Select(x => x.Message)
            .ToList();
        foreach (var action in new[]
                 {
                     "dikoreksi", "diubah Kuning → Merah", "Tanggapan awal", "diteruskan ke departemen Teknik", "dialihkan dari departemen Teknik",
                     "dikembalikan", "diterima; status tetap Dijawab", "Penyampaian hasil", "ditutup: status Dijawab → Selesai", "ditutup sebagai duplikat"
                 })
        {
            Assert.Contains(audits, x => x.Contains(action, StringComparison.Ordinal));
        }

        Assert.DoesNotContain(audits, x => x.Contains(Secret, StringComparison.Ordinal));
        Assert.DoesNotContain(audits, x => x.Contains("Ani Lestari", StringComparison.Ordinal) || x.Contains("081234567890", StringComparison.Ordinal));
        Assert.DoesNotContain(audits, x => x.Contains("AC kamar 305", StringComparison.Ordinal));
    }

    // ------------------------------------------------------------------
    // Izin (permission-audit-matrix v3)
    // ------------------------------------------------------------------

    [Fact]
    public void Izin_perintah_alur_Update_dan_penutupan_Close()
    {
        var actions = typeof(CrmServiceComplaintsController)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(m => m.GetCustomAttributes().Any(a => a is Microsoft.AspNetCore.Mvc.Routing.HttpMethodAttribute))
            .ToDictionary(m => m.Name, m => m.GetCustomAttribute<AccessPermissionAttribute>()!.Arguments!.Take(2).Cast<string>().ToArray());

        var update = new[]
        {
            nameof(CrmServiceComplaintsController.CorrectContent), nameof(CrmServiceComplaintsController.ChangeLevel),
            nameof(CrmServiceComplaintsController.Forward), nameof(CrmServiceComplaintsController.Reassign),
            nameof(CrmServiceComplaintsController.AcceptResponse), nameof(CrmServiceComplaintsController.ReturnResponse),
            nameof(CrmServiceComplaintsController.RecordInitialResponse), nameof(CrmServiceComplaintsController.RecordResultConveyed),
            nameof(CrmServiceComplaintsController.RecordIncidentReference)
        };
        var close = new[] { nameof(CrmServiceComplaintsController.Close), nameof(CrmServiceComplaintsController.CloseAsDuplicate) };

        foreach (var name in update)
        {
            Assert.Equal(new[] { "CrmServiceComplaint", "Update" }, actions[name]);
        }

        foreach (var name in close)
        {
            Assert.Equal(new[] { "CrmServiceComplaint", "Close" }, actions[name]);
        }

        // BE-CRM-113 menambah suspected-incident, incident-reference, dan tiga daftar penerima.
        Assert.Equal(22, actions.Count);
    }

    [Fact]
    public void Endpoint_alur_lolos_PermissionRegistryValidator()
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
    }
}

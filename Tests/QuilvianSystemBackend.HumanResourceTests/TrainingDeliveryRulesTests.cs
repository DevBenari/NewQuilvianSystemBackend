using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LearningAndDevelopment.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.CompetencyAndCredential.Models;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLAN-REPAIR-050 (16 Des 2026): diklat dari rencana sampai nilai OSCE. Dulu sesi kedua, pendaftaran ulang, dan setiap nilai OSCE
/// ditolak basis data, sedangkan presensi menerima siapa saja. Novi = perawat (wajib hadir 100%), Yudha = staf SDM.
/// </summary>
public sealed class TrainingDeliveryRulesTests : PengelolaanTenagaKerjaUji
{
    private readonly Guid _rencana = Guid.NewGuid();
    private readonly Guid _dokter = Guid.NewGuid();
    private readonly Guid _dokterTanpaAkun = Guid.NewGuid();
    private readonly Guid _akunDokter = Guid.NewGuid();
    private static readonly DateTime Besok = DateTime.UtcNow.Date.AddDays(1);

    public TrainingDeliveryRulesTests()
    {
        using var ctx = Konteks();
        var perawat = Guid.NewGuid();
        ctx.MstDepartments.Add(new MstDepartment { Id = Departemen, DepartmentCode = "DPT-KEP", DepartmentName = "Keperawatan", IsActive = true });
        ctx.MstPositions.Add(new MstPosition { Id = perawat, DepartmentId = Departemen, PositionCode = "PRW", PositionName = "Perawat Rawat Inap", IsActive = true });
        ctx.SaveChanges();
        ctx.MstWorkforceProfiles.Single(x => x.Id == P["Novi"].Wf).PrimaryPositionId = perawat;
        ctx.TrxTrainingPlans.Add(Rencana(_rencana, "TNA-2026-0001", "Approved"));
        foreach (var (id, nama) in new[] { (_dokter, "dr. Bambang Sudiro"), (_dokterTanpaAkun, "dr. Tanpa Akun") })
        {
            var profil = Guid.NewGuid();
            ctx.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = profil, ProfileCode = "D-" + profil.ToString("N")[..6], DisplayName = nama, UserType = UserType.PermanentDoctor, IsActive = true });
            ctx.MstDoctors.Add(new MstDoctor { Id = id, WorkforceProfileId = profil, DoctorCode = "DR-" + id.ToString("N")[..6], FullName = nama, IsActive = true });
        }

        ctx.Users.Add(new ApplicationUser { Id = _akunDokter, UserName = "dokter", UserCode = "DOKTERXX", DisplayName = "dr. Bambang", UserType = UserType.PermanentDoctor, DoctorId = _dokter, IsActive = true });
        ctx.SaveChanges();
    }

    private static TrxTrainingPlan Rencana(Guid id, string nomor, string status) => new()
    {
        Id = id, TrainingPlanNumber = nomor, TrainingPlanName = "BHD", PlanYear = 2026, PlanType = "Annual", PlanStatus = status, PlannedStartDate = Besok, PlannedEndDate = Besok.AddDays(30),
        PlannedParticipantCount = 20, EstimatedCost = 5_000_000m, CurrencyCode = "IDR", Objectives = "Terampil BHD", IsActive = true,
    };

    private static TrainingSessionService Sesi(ApplicationDbContext ctx) => new(ctx, NullLogger<TrainingSessionService>.Instance);
    private static TrainingEnrollmentService Daftar(ApplicationDbContext ctx) => new(ctx, NullLogger<TrainingEnrollmentService>.Instance);
    private static TrainingAttendanceService Hadir(ApplicationDbContext ctx) => new(ctx);
    private static ClinicalOsceAssessmentService Osce(ApplicationDbContext ctx) => new(ctx, Hadir(ctx));

    private CreateTrainingSessionRequestDto Kelas(string nama, int jamMulai, double lamaJam, string ruang = "Aula", Guid? rencana = null) => new()
    {
        TrainingPlanId = rencana ?? _rencana, SessionName = nama, StartDateTime = Besok.AddHours(jamMulai), EndDateTime = Besok.AddHours(jamMulai + lamaJam), Venue = ruang, Capacity = 1, MinimumPassingScore = 75m,
    };

    private async Task<TrainingSessionDto> BuatKelas(string nama = "Gelombang 1", int jamMulai = 1, double lamaJam = 4, string ruang = "Aula")
    {
        using var ctx = Konteks();
        return await Sesi(ctx).CreateSessionAsync(Kelas(nama, jamMulai, lamaJam, ruang), "Yudha");
    }

    private async Task<TrainingEnrollmentDto> Ajukan(Guid sesi, string nama)
    {
        using var ctx = Konteks();
        return await Daftar(ctx).SubmitEssEnrollmentAsync(new SubmitEnrollmentRequestDto { TrainingPlanId = _rencana, TrainingSessionId = sesi, WorkforceProfileId = P[nama].Wf, DevelopmentNeed = "BHD", RequestReason = "Wajib" }, nama, default, P[nama].User);
    }

    private async Task<TrainingEnrollmentDto> Putuskan(Guid id, string tahap, string hasil, string oleh, string? catatan = null)
    {
        using var ctx = Konteks();
        return await Daftar(ctx).ProcessApprovalWorkflowAsync(id, new ProcessEnrollmentApprovalDto { Stage = tahap, Action = hasil, ActionNote = catatan }, oleh, default, P[oleh].Wf, P[oleh].User);
    }

    private async Task Setujui(Guid sesi)
    {
        var ajuan = await Ajukan(sesi, "Novi");
        await Putuskan(ajuan.Id, "Supervisor", "Approved", "Endang");
        await Putuskan(ajuan.Id, "Diklat", "Approved", "Yudha");
    }

    private async Task<TrainingAttendanceDto> Presensi(Guid sesi, string nama, int? hadir = null)
    {
        using var ctx = Konteks();
        await Hadir(ctx).RecordCheckInAsync(sesi, new RecordAttendanceCheckInRequestDto { WorkforceProfileId = P[nama].Wf, AttendanceSource = "Manual", CheckInTime = Besok.AddHours(1) }, P["Yudha"].User.ToString());
        return await Hadir(ctx).RecordCheckOutAsync(sesi, new RecordAttendanceCheckOutRequestDto { WorkforceProfileId = P[nama].Wf, AttendedMinutes = hadir }, P["Yudha"].User.ToString());
    }

    private async Task<ClinicalOsceResultDto> NilaiOsce(Guid sesi, decimal skor, Guid? dokter = null)
    {
        using var ctx = Konteks();
        return await Osce(ctx).SubmitClinicalOsceAsync(sesi, new SubmitClinicalOsceRequestDto
        {
            WorkforceProfileId = P["Novi"].Wf, StationName = "Stase RJP", TotalScore = skor, PassingScore = 75m, AssessorDoctorId = dokter ?? _dokter, AssessorDoctorName = "Nama dari layar", DigitalSignatureHash = new string('a', 64),
        }, P["Yudha"].User.ToString());
    }

    [Fact]
    public async Task Sesi_kedua_dan_ketiga_dari_rencana_yang_sama_mendapat_urutan_sendiri()
    {
        var urutan = new List<int>();
        foreach (var (nama, jam) in new[] { ("Gelombang 1", 1), ("Gelombang 2", 6), ("Gelombang 3", 11) }) urutan.Add((await BuatKelas(nama, jam)).Sequence);
        Assert.Equal(new[] { 1, 2, 3 }, urutan);
        await Assert.ThrowsAsync<InvalidOperationException>(() => BuatKelas("Bentrok", 2));

        var draf = Guid.NewGuid();
        using var ctx = Konteks();
        ctx.TrxTrainingPlans.Add(Rencana(draf, "TNA-2026-0002", "Draft"));
        ctx.SaveChanges();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sesi(ctx).CreateSessionAsync(Kelas("Dari draf", 20, 2, "Ruang B", draf), "Yudha"));
    }

    [Fact]
    public async Task Pendaftaran_yang_ditolak_dibuka_kembali_dan_penyetuju_tercatat()
    {
        var sesi = await BuatKelas();
        var pertama = await Ajukan(sesi.Id, "Novi");
        await Assert.ThrowsAsync<InvalidOperationException>(() => Ajukan(sesi.Id, "Novi"));
        await Putuskan(pertama.Id, "Supervisor", "Rejected", "Endang", "Jadwal dinas pagi");
        var ulang = await Ajukan(sesi.Id, "Novi");
        Assert.Equal((pertama.Id, "PendingSupervisor", "Penolakan sebelumnya: Jadwal dinas pagi"), (ulang.Id, ulang.RequestStatus, ulang.ManagerActionNote));
        await Putuskan(ulang.Id, "Supervisor", "Approved", "Endang", "Boleh");
        using (var ctx = Konteks()) Assert.Equal(P["Endang"].User, ctx.TrxTrainingEnrollmentRequests.Single().ManagerActionByUserId);

        await Assert.ThrowsAsync<InvalidOperationException>(() => Ajukan(sesi.Id, "Yudha"));   // kapasitas 1
        using (var ctx = Konteks())
        {
            await ctx.TrxTrainingSessions.ExecuteUpdateAsync(x => x.SetProperty(s => s.RegistrationCloseAt, DateTime.UtcNow.AddHours(-1)).SetProperty(s => s.Capacity, 5));
        }

        Assert.Contains("sudah ditutup", (await Assert.ThrowsAsync<InvalidOperationException>(() => Ajukan(sesi.Id, "Yudha"))).Message);
    }

    [Fact]
    public async Task Presensi_hanya_untuk_peserta_disetujui_dan_lamanya_dari_jadwal()
    {
        var sesi = await BuatKelas();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Presensi(sesi.Id, "Endang", 240));
        await Setujui(sesi.Id);
        await Assert.ThrowsAsync<ArgumentException>(() => Presensi(sesi.Id, "Novi", 300));
        Assert.Equal((240, 240), (await Presensi(sesi.Id, "Novi", 240)) is var h ? (h.ScheduledMinutes, h.AttendedMinutes) : default);
        using var ctx = Konteks();
        Assert.True((await Hadir(ctx).EvaluateEligibilityAsync(sesi.Id, P["Novi"].Wf)).IsEligibleForExam);
        Assert.Equal(100m, ctx.TrxTrainingParticipants.Single().AttendancePercentage);
    }

    [Fact]
    public async Task Presensi_dibuka_satu_jam_sebelum_kelas_dan_bertanggal_WIB()
    {
        var sesi = await BuatKelas("Pagi", 0, 28);   // 07.00 WIB hari pertama sampai 11.00 WIB hari kedua
        await Setujui(sesi.Id);
        async Task<TrainingAttendanceDto> Masuk(DateTime jam) { using var c = Konteks(); return await Hadir(c).RecordCheckInAsync(sesi.Id, new RecordAttendanceCheckInRequestDto { WorkforceProfileId = P["Novi"].Wf, AttendanceSource = "Manual", CheckInTime = jam }, P["Yudha"].User.ToString()); }
        Assert.Contains("satu jam sebelum", (await Assert.ThrowsAsync<InvalidOperationException>(() => Masuk(Besok.AddMinutes(-61)))).Message);
        // 06.30 WIB masih kemarin menurut UTC; hari kedua tidak boleh menimpa hari pertama.
        Assert.Equal(Besok, (await Masuk(Besok.AddMinutes(-30))).AttendanceDate);
        Assert.Equal(Besok.AddDays(1), (await Masuk(Besok.AddDays(1).AddMinutes(-30))).AttendanceDate);
        using var ctx = Konteks();
        Assert.Equal(2, ctx.TrxTrainingAttendances.Count());
    }

    [Fact]
    public async Task Kelas_dua_hari_dihitung_dua_hari()
    {
        var sesi = await BuatKelas("Dua hari", 1, 28);   // 08.00 hari pertama sampai 12.00 hari kedua = 240 menit per hari
        await Setujui(sesi.Id);
        await Presensi(sesi.Id, "Novi", 240);
        using var ctx = Konteks();
        var layak = await Hadir(ctx).EvaluateEligibilityAsync(sesi.Id, P["Novi"].Wf);
        Assert.Equal((50m, false), (layak.ActualAttendancePercentage, layak.IsEligibleForExam));
    }

    [Fact]
    public async Task OSCE_mencatat_akun_dokter_dan_nomor_percobaan()
    {
        var sesi = await BuatKelas();
        await Setujui(sesi.Id);
        await Presensi(sesi.Id, "Novi", 240);

        await Assert.ThrowsAsync<InvalidOperationException>(() => NilaiOsce(sesi.Id, 90m, _dokterTanpaAkun));
        await Assert.ThrowsAsync<ArgumentException>(() => NilaiOsce(sesi.Id, 90m, Guid.NewGuid()));
        Assert.Equal((1, false), (await NilaiOsce(sesi.Id, 60m)) is var a ? (a.AttemptNumber, a.IsPassed) : default);
        Assert.Equal((2, true), (await NilaiOsce(sesi.Id, 85m)) is var b ? (b.AttemptNumber, b.IsPassed) : default);
        await Assert.ThrowsAsync<InvalidOperationException>(() => NilaiOsce(sesi.Id, 95m));   // sudah lulus

        using var ctx = Konteks();
        Assert.All(ctx.TrxTrainingAssessments.ToList(), x => Assert.Equal(_akunDokter, x.AssessedByUserId));
        // Pilihan penilai hanya dokter yang punya akun, tanpa perlu hak membaca data master dokter.
        Assert.Equal(_dokter, (await Osce(ctx).GetAssessorOptionsAsync()).Single().DoctorId);
        var daftar = await Osce(ctx).GetSessionOscesAsync(sesi.Id);
        Assert.All(daftar, x => Assert.Equal(("Stase RJP", "dr. Bambang Sudiro", _dokter), (x.StationName, x.AssessorDoctorName, x.AssessorDoctorId)));
    }

    [Fact]
    public async Task Sertifikat_menunggu_semua_ujian_lulus_dan_menutup_penilaian()
    {
        var sesi = await BuatKelas();
        await Setujui(sesi.Id);
        await Presensi(sesi.Id, "Novi", 240);
        TrainingCertificationService Sertifikat(ApplicationDbContext c) => new(c, new Microsoft.Extensions.Configuration.ConfigurationBuilder().Build());
        async Task Teori(decimal nilai) { using var c = Konteks(); await new TheoryPostTestAssessmentService(c, Hadir(c)).SubmitPostTestAsync(sesi.Id, new SubmitTheoryPostTestRequestDto { WorkforceProfileId = P["Novi"].Wf, Score = nilai, PassingScore = 75m }, P["Yudha"].User.ToString()); }
        await Teori(85m);
        await NilaiOsce(sesi.Id, 60m);

        using (var ctx = Konteks())
        {
            var peserta = ctx.TrxTrainingParticipants.Single().Id;
            Assert.False((await Sertifikat(ctx).GetSessionCertificateCandidatesAsync(sesi.Id)).Single().IsPassed);
            var terbit = new IssueCertificateRequestDto { TrainingParticipantId = peserta, ValidityYears = 2 };
            Assert.Contains("belum lulus OSCE", (await Assert.ThrowsAsync<InvalidOperationException>(() => Sertifikat(ctx).IssueCertificateAsync(terbit, P["Hartini"].User.ToString()))).Message);
            await NilaiOsce(sesi.Id, 90m);
            Assert.True((await Sertifikat(ctx).GetSessionCertificateCandidatesAsync(sesi.Id)).Single().IsPassed);
        }

        using (var ctx = Konteks()) await Sertifikat(ctx).IssueCertificateAsync(new IssueCertificateRequestDto { TrainingParticipantId = ctx.TrxTrainingParticipants.Single().Id, ValidityYears = 2 }, P["Hartini"].User.ToString());
        Assert.Contains("sudah terbit", (await Assert.ThrowsAsync<InvalidOperationException>(() => Teori(95m))).Message);
    }

    [Fact]
    public async Task Rencana_mencatat_pengaju_dan_pengesah_dan_hanya_draf_yang_bisa_diubah()
    {
        Guid id;
        using (var ctx = Konteks())
        {
            var layanan = new AnnualTrainingPlanService(ctx, NullLogger<AnnualTrainingPlanService>.Instance);
            id = (await layanan.CreateAnnualPlanAsync(new CreateAnnualTrainingPlanRequestDto { TrainingPlanName = "PPI 2027", PlanYear = 2027, PlannedStartDate = Besok, PlannedEndDate = Besok.AddDays(5), EstimatedCost = 1m, PlannedParticipantCount = 10, Objectives = "PPI" }, "Yudha")).Id;
            await layanan.SubmitAnnualPlanAsync(id, null, "Yudha", default, P["Yudha"].User);
            await layanan.RejectAnnualPlanAsync(id, new RejectTrainingPlanRequestDto { RejectionReason = "Anggaran belum masuk akal" }, "Hartini");
            var ubah = new UpdateAnnualTrainingPlanRequestDto { TrainingPlanName = "PPI 2027", PlannedStartDate = Besok, PlannedEndDate = Besok.AddDays(5), EstimatedCost = 8_000_000m, PlannedParticipantCount = 10, Objectives = "PPI", DeliveryMode = "Classroom" };
            Assert.Equal(8_000_000m, (await layanan.UpdateAnnualPlanAsync(id, ubah, "Yudha")).EstimatedCost);
            await layanan.SubmitAnnualPlanAsync(id, null, "Yudha", default, P["Yudha"].User);
            await Assert.ThrowsAsync<InvalidOperationException>(() => layanan.UpdateAnnualPlanAsync(id, ubah, "Yudha"));
            await layanan.ApproveAnnualPlanAsync(id, new ApproveTrainingPlanRequestDto { ApprovedBudget = 7_500_000m }, "Hartini", default, P["Hartini"].User);
        }

        using var baca = Konteks();
        var rencana = await new AnnualTrainingPlanService(baca, NullLogger<AnnualTrainingPlanService>.Instance).GetAnnualPlanByIdAsync(id);
        Assert.Equal(("Approved", 7_500_000m, "Yudha", "Hartini"), (rencana!.PlanStatus, rencana.ApprovedBudget, rencana.SubmittedByName, rencana.ApprovedByName));
    }

    [Fact]
    public async Task Aturan_wajib_berkode_sama_tidak_menimpa_aturan_lama()
    {
        using var ctx = Konteks();
        ctx.MstTrainingCategories.Add(new MstTrainingCategory { Id = Guid.NewGuid(), TrainingCategoryCode = "WAJIB", TrainingCategoryName = "Wajib", IsMandatoryCategory = true, IsActive = true });
        ctx.SaveChanges();
        var layanan = new MandatoryTrainingRuleService(ctx);
        CreateMandatoryTrainingRuleRequestDto Aturan(string kode, string nama, int bulan, Guid? id = null) => new() { Id = id, RuleCode = kode, RuleName = nama, TrainingCategory = "WAJIB", RecurrenceMonths = bulan, MinimumPassingScore = 75m };
        var bhd = await layanan.CreateOrUpdateRuleAsync(Aturan("MTR-BHD", "Bantuan Hidup Dasar", 24));
        await Assert.ThrowsAsync<InvalidOperationException>(() => layanan.CreateOrUpdateRuleAsync(Aturan("mtr-bhd", "Triase", 12)));
        Assert.Equal(12, (await layanan.CreateOrUpdateRuleAsync(Aturan("MTR-BHD", "Bantuan Hidup Dasar", 12, bhd.Id))).RecurrenceMonths);
        Assert.Equal(("Bantuan Hidup Dasar", 12), (await layanan.GetMandatoryRulesAsync()).Select(x => (x.RuleName, x.RecurrenceMonths)).Single());
    }

    [Fact]
    public async Task SKP_terhitung_hanya_sesudah_diverifikasi()
    {
        using var ctx = Konteks();
        var layanan = new PlataranSehatSkpService(ctx);
        var user = P["Yudha"].User.ToString();
        RecordSkpActivityRequestDto Kegiatan(string nama, decimal skp) => new() { WorkforceProfileId = P["Novi"].Wf, ActivityName = nama, SkpCategory = "Pembelajaran", SkpPoints = skp, ActivityDate = DateTime.UtcNow, PlataranSehatCertificateId = "PS-1" };
        await Assert.ThrowsAsync<ArgumentException>(() => layanan.RecordSkpActivityAsync(Kegiatan(new string('a', 101), 4m), user));
        var pertama = await layanan.RecordSkpActivityAsync(Kegiatan("Webinar PPI", 4m), user);
        await layanan.RecordSkpActivityAsync(Kegiatan("Seminar luka", 6m), user);
        Assert.False(pertama.IsVerifiedByPlataranSehat);
        await Assert.ThrowsAsync<InvalidOperationException>(() => layanan.SyncStaffSkpToOppeAsync(P["Novi"].Wf, user));
        await layanan.VerifyPlataranSehatAsync(pertama.Id, P["Hartini"].User.ToString());
        Assert.Equal((4m, 6m), (await layanan.GetStaffSkpPortfolioAsync(P["Novi"].Wf)) is var p ? (p.TotalSkpEarned, p.PendingVerificationSkp) : default);
        Assert.Equal(1, (await layanan.SyncStaffSkpToOppeAsync(P["Novi"].Wf, user)).SyncedRecordsCount);
    }

    [Fact]
    public async Task Ikatan_dinas_menolak_biaya_RS_melebihi_total_dan_masa_di_luar_aturan()
    {
        using var ctx = Konteks();
        var layanan = new TrainingBondingService(ctx);
        GenerateBondContractRequestDto Kontrak(int bulan, decimal total, decimal rs) => new() { WorkforceProfileId = P["Novi"].Wf, TrainingProgramName = "ICU", TotalTrainingCost = total, HospitalFinancedAmount = rs, RetentionPeriodMonths = bulan };
        var user = P["Hartini"].User.ToString();
        await Assert.ThrowsAsync<InvalidOperationException>(() => layanan.GenerateBondContractAsync(Kontrak(6, 25m, 25m), user));
        await Assert.ThrowsAsync<InvalidOperationException>(() => layanan.GenerateBondContractAsync(Kontrak(24, 20m, 25m), user));
        Assert.Equal("ACTIVE", (await layanan.GenerateBondContractAsync(Kontrak(24, 25m, 25m), user)).BondStatus);
    }
}

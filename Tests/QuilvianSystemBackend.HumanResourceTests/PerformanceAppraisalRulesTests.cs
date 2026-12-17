using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLAN-REPAIR-050 (16 Des 2026): penilaian kinerja dari evaluasi mandiri sampai PIP, sanggahan, dan jenjang klinis. Dulu layarnya
/// terbuka tetapi nilai KPI tidak diubah ke skala 100, nama butir hilang, dan dokumen kedua ditolak karena nomornya kosong.
/// Novi = perawat (atasan Endang, atasan kedua Hendra); Bambang = Manajer Finance (atasan Hendra, tanpa atasan kedua); Yudha = staf SDM.
/// </summary>
public sealed class PerformanceAppraisalRulesTests : PengelolaanTenagaKerjaUji
{
    private readonly Guid _siklus = Guid.NewGuid();
    private readonly Dictionary<string, Guid> _butir = new();
    private static readonly DateTime Awal2026 = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public PerformanceAppraisalRulesTests()
    {
        using var ctx = Konteks();
        var (perawat, manajer) = (Guid.NewGuid(), Guid.NewGuid());
        ctx.MstDepartments.Add(new MstDepartment { Id = Departemen, DepartmentCode = "DPT-KEP", DepartmentName = "Keperawatan", IsActive = true });
        ctx.MstPositions.AddRange(
            new MstPosition { Id = perawat, DepartmentId = Departemen, PositionCode = "PRW", PositionName = "Perawat Rawat Inap", IsActive = true },
            new MstPosition { Id = manajer, DepartmentId = Departemen, PositionCode = "MFN", PositionName = "Manajer Finance", IsActive = true });
        ctx.SaveChanges();
        ctx.MstWorkforceProfiles.Single(x => x.Id == P["Novi"].Wf).PrimaryPositionId = perawat;
        ctx.MstWorkforceProfiles.Single(x => x.Id == P["Bambang"].Wf).PrimaryPositionId = manajer;
        ctx.WfpManagerAssignments.Add(new WfpManagerAssignment
        {
            WorkforceProfileId = P["Endang"].Wf, ManagerWorkforceProfileId = P["Hendra"].Wf, ManagerType = "Direct", EffectiveStartDate = Awal2026.AddYears(-1), IsPrimaryManager = true, IsActive = true,
        });
        ctx.HrdPerformanceCycles.Add(Siklus("PK-2026", Awal2026, "ACTIVE_ASSESSMENT", _siklus));
        foreach (var (kode, nama, jenis, kelompok) in new[]
        {
            ("BEH-1", "Akuntabel", "CORE_VALUES_BEHAVIOR", "ALL"), ("BEH-2", "Kolaboratif", "CORE_VALUES_BEHAVIOR", "ALL"),
            ("KPI-NSG", "Pasien Jatuh", "QUANTITATIVE_KPI", "KEPERAWATAN"), ("KPI-MED", "Jam Visite Dokter", "QUANTITATIVE_KPI", "MEDIS"),
            ("KPI-ADM1", "Ketepatan Laporan", "QUANTITATIVE_KPI", "ADMINISTRASI"), ("KPI-ADM2", "Selisih Kas", "QUANTITATIVE_KPI", "ADMINISTRASI"), ("KPI-ADM3", "Tagihan Terbayar", "QUANTITATIVE_KPI", "ADMINISTRASI"),
        })
        {
            _butir[kode] = Guid.NewGuid();
            ctx.MstKpiMetricCatalogs.Add(new MstKpiMetricCatalog { Id = _butir[kode], MetricCode = kode, MetricName = nama, ComponentType = jenis, TargetProfessionGroup = kelompok, Category = "UJI", UnitOfMeasure = "%", TargetPolarity = kode == "KPI-ADM2" ? "NEGATIVE" : "POSITIVE", DefaultTargetValue = 100m, IsActive = true });
        }

        ctx.SaveChanges();
    }

    private static HrdPerformanceCycle Siklus(string kode, DateTime mulai, string tahap, Guid? id = null) => new()
    {
        Id = id ?? Guid.NewGuid(), CycleCode = kode, CycleTitle = kode, CycleType = "ANNUAL", EvaluationYear = mulai.Year, StartDate = mulai, EndDate = mulai.AddYears(1).AddDays(-1),
        CalibrationDeadline = mulai.AddYears(1), Status = tahap, IsActive = true,
    };

    private NumberSeriesAllocator Nomor() => new(new PabrikKonteks(Db));
    private static PerformanceUnitOfWork Uow(ApplicationDbContext ctx) => new(ctx);

    private async Task<T> Nilai<T>(Func<PerformanceAppraisalService, Task<T>> aksi) { using var ctx = Konteks(); return await aksi(new PerformanceAppraisalService(Uow(ctx), ctx)); }
    private async Task<T> Kalibrasi<T>(Func<PerformanceCalibrationService, Task<T>> aksi) { using var ctx = Konteks(); return await aksi(new PerformanceCalibrationService(Uow(ctx), ctx, Nomor())); }
    private async Task<T> Pip<T>(Func<PerformanceImprovementPlanService, Task<T>> aksi) { using var ctx = Konteks(); return await aksi(new PerformanceImprovementPlanService(Uow(ctx), ctx, Nomor())); }
    private async Task<T> Sanggah<T>(Func<PerformanceDisputeService, Task<T>> aksi) { using var ctx = Konteks(); return await aksi(new PerformanceDisputeService(Uow(ctx), Nomor())); }
    private async Task<T> Jenjang<T>(Func<ClinicalCareerLadderService, Task<T>> aksi) { using var ctx = Konteks(); return await aksi(new ClinicalCareerLadderService(Uow(ctx), Nomor())); }
    private async Task<T> Sasaran<T>(Func<PerformanceGoalService, Task<T>> aksi) { using var ctx = Konteks(); return await aksi(new PerformanceGoalService(Uow(ctx))); }
    private async Task<T> SiklusDan<T>(Func<PerformanceCycleService, Task<T>> aksi) { using var ctx = Konteks(); return await aksi(new PerformanceCycleService(Uow(ctx))); }

    private async Task<PerformanceAppraisalDto> IsiMandiri(string nama, decimal nilai)
    {
        var lembar = await Nilai(x => x.GetMyAppraisalAsync(P[nama].Wf, null));
        return await Nilai(x => x.SubmitSelfAppraisalAsync(P[nama].Wf, new SubmitSelfAppraisalRequestDto
        {
            PerformanceCycleId = lembar.PerformanceCycleId,
            Details = lembar.Details.Select(d => new SubmitAppraisalDetailDto { MetricCatalogId = d.MetricCatalogId, RatingScore = nilai, ActualValue = d.HasTarget ? 90m : null }).ToList(),
        }));
    }

    private async Task<PerformanceAppraisalDto> NilaiAtasan(PerformanceAppraisalDto lembar, string atasan, Func<PerformanceAppraisalDetailDto, decimal> nilai) =>
        await Nilai(x => x.SubmitManagerAppraisalAsync(lembar.Id, P[atasan].Wf, new SubmitManagerAppraisalRequestDto
        {
            Details = lembar.Details.Select(d => new SubmitManagerAppraisalDetailDto { AppraisalDetailId = d.Id, ManagerRatingScore = nilai(d) }).ToList(), ManagerFeedbackNotes = "Pertahankan.",
        }));

    private Task<PerformanceAppraisalDto> Tinjau(Guid lembar, string keputusan, string? catatan = null) =>
        Nilai(x => x.ProcessSecondLineReviewAsync(lembar, P["Hendra"].Wf, new ProcessSecondLineReviewDto { Decision = keputusan, SecondLineNotes = catatan }));

    private async Task<int> Rilis()
    {
        var sesi = await Kalibrasi(x => x.CreateSessionAsync(new CreateCalibrationSessionRequestDto { PerformanceCycleId = _siklus, SessionCode = "KAL-" + Guid.NewGuid().ToString("N")[..6], SessionDate = DateTime.UtcNow }, P["Hartini"].Wf));
        return await Kalibrasi(x => x.FinalizeSessionAsync(sesi.Id, new FinalizeCalibrationSessionRequestDto { MinutesOfMeeting = "Selesai", ReleaseImmediatelyToEss = true }, P["Hartini"].Wf));
    }

    /// <summary>Novi 4 semua (80), Bambang 3 semua (60), keduanya dirilis.</summary>
    private async Task<(Guid Novi, Guid Bambang)> RilisKeduanya()
    {
        var novi = await NilaiAtasan(await IsiMandiri("Novi", 4m), "Endang", _ => 4m);
        await Tinjau(novi.Id, "APPROVE");
        var bambang = await NilaiAtasan(await IsiMandiri("Bambang", 4m), "Hendra", _ => 3m);
        Assert.Equal(2, await Rilis());
        return (novi.Id, bambang.Id);
    }

    // ---------------------------------------------------------------- M1 rumus

    [Fact]
    public void Nilai_empat_dari_lima_di_semua_butir_menjadi_80_bukan_36()
    {
        var hasil = PerformanceScoreCalculator.Calculate(new PerformanceScoreCalculator.RatedItem[] { new(false, 4m, 100m), new(true, 4m, 0m), new(true, 4m, 0m) });
        Assert.Equal((80m, 80m, 80m), (hasil.Kpi, hasil.Behavior, hasil.Overall));
        Assert.Equal("BAIK", PerformanceScoreCalculator.Grade(hasil.Overall));
        Assert.Equal(hasil.Overall, hasil.Contributions.Sum());
    }

    [Fact]
    public void Bobot_sasaran_dihitung_dan_komponen_kosong_tidak_memakai_angka_bawaan()
    {
        // KPI (2x40 + 3x30 + 2x30) / 500 = 46; perilaku 3 = 60; akhir 46x60% + 60x40% = 51,6.
        var wulan = PerformanceScoreCalculator.Calculate(new PerformanceScoreCalculator.RatedItem[] { new(false, 2m, 40m), new(false, 3m, 30m), new(false, 2m, 30m), new(true, 3m, 0m) });
        Assert.Equal((46m, 60m, 51.6m), (wulan.Kpi, wulan.Behavior, wulan.Overall));
        var tanpaKpi = PerformanceScoreCalculator.Calculate(new PerformanceScoreCalculator.RatedItem[] { new(true, 3m, 0m), new(true, 3m, 0m) });
        Assert.Null(tanpaKpi.Kpi);
        Assert.Equal(60m, tanpaKpi.Overall);
        Assert.Throws<ArgumentException>(() => PerformanceScoreCalculator.Calculate(Array.Empty<PerformanceScoreCalculator.RatedItem>()));
    }

    // ---------------------------------------------------------------- M2, M3 butir

    [Fact]
    public async Task Perawat_hanya_dinilai_dengan_KPI_keperawatan_dan_nama_butirnya_tersimpan()
    {
        var terkirim = await IsiMandiri("Novi", 4m);
        Assert.Equal(new[] { "Pasien Jatuh", "Akuntabel", "Kolaboratif" }, terkirim.Details.Select(x => x.MetricName));

        var dilihatAtasan = (await Nilai(x => x.GetSubordinateAppraisalsAsync(P["Endang"].Wf, null))).Single();
        Assert.True(dilihatAtasan.IsFirstLineManager);
        Assert.Equal("Keperawatan", dilihatAtasan.UnitName);
        Assert.Equal((80m, 80m), (dilihatAtasan.SelfOverallScore, dilihatAtasan.SelfScoreBehavioral));
        Assert.Equal(new[] { "QUANTITATIVE_KPI", "CORE_VALUES_BEHAVIOR", "CORE_VALUES_BEHAVIOR" }, dilihatAtasan.Details.Select(x => x.ComponentType));

        var dinilai = await NilaiAtasan(dilihatAtasan, "Endang", _ => 4m);
        Assert.Equal((80m, "BAIK"), (dinilai.FinalScore, dinilai.FinalGrade));
    }

    [Fact]
    public async Task Sasaran_terkunci_menentukan_butir_bobot_dan_capaian()
    {
        CascadePerformanceGoalsRequestDto Susunan(params (string Kode, decimal Bobot)[] butir) => new()
        {
            PerformanceCycleId = _siklus, WorkforceProfileId = P["Bambang"].Wf,
            Goals = butir.Select(x => new PerformanceGoalItemDto { MetricCatalogId = _butir[x.Kode], WeightPercentage = x.Bobot, TargetValue = 100m }).ToList(),
        };
        var benar = Susunan(("KPI-ADM1", 40m), ("KPI-ADM2", 30m), ("KPI-ADM3", 30m));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sasaran(x => x.CascadeGoalsAsync(Susunan(("KPI-ADM1", 30m), ("KPI-ADM2", 30m), ("KPI-ADM3", 30m)), P["Hartini"].Wf)));
        await Assert.ThrowsAsync<ArgumentException>(() => Sasaran(x => x.CascadeGoalsAsync(Susunan(("KPI-ADM1", 40m), ("KPI-ADM1", 30m), ("KPI-ADM3", 30m)), P["Hartini"].Wf)));
        await Assert.ThrowsAsync<ArgumentException>(() => Sasaran(x => x.CascadeGoalsAsync(Susunan(("KPI-ADM1", 40m), ("BEH-1", 30m), ("KPI-ADM3", 30m)), P["Hartini"].Wf)));

        var tersimpan = await Sasaran(x => x.CascadeGoalsAsync(benar, P["Hartini"].Wf));
        Assert.All(tersimpan, x => Assert.False(x.IsLocked));
        Assert.All(tersimpan, x => Assert.Null(x.ApprovedByManagerId));
        await Sasaran(x => x.ApproveGoalsAsync(_siklus, P["Bambang"].Wf, P["Hartini"].Wf));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sasaran(x => x.CascadeGoalsAsync(benar, P["Hartini"].Wf)));

        var lembar = await Nilai(x => x.GetMyAppraisalAsync(P["Bambang"].Wf, null));
        Assert.Equal(new[] { 40m, 30m, 30m, 0m, 0m }, lembar.Details.Select(x => x.WeightPercentage));
        Assert.Equal(3, lembar.Details.Count(x => x.HasTarget));

        await IsiMandiri("Bambang", 3m);
        var sasaran = await Sasaran(x => x.GetGoalsByStaffAsync(P["Bambang"].Wf, _siklus));
        Assert.All(sasaran, x => Assert.Equal((90m, P["Hartini"].Wf), (x.ActualValue, x.ApprovedByManagerId)));
        // Selisih Kas: makin rendah makin baik, jadi 90 dari target 100 berarti 111,11%.
        Assert.Equal(111.11m, sasaran.Single(x => x.MetricCode == "KPI-ADM2").AchievementPercentage);
    }

    [Fact]
    public async Task Evaluasi_mandiri_menolak_butir_kurang_nilai_di_luar_skala_dan_nilai_5_tanpa_bukti()
    {
        var lembar = await Nilai(x => x.GetMyAppraisalAsync(P["Novi"].Wf, null));
        Task<PerformanceAppraisalDto> Kirim(IEnumerable<SubmitAppraisalDetailDto> butir) => Nilai(x => x.SubmitSelfAppraisalAsync(P["Novi"].Wf, new SubmitSelfAppraisalRequestDto { PerformanceCycleId = _siklus, Details = butir.ToList() }));
        SubmitAppraisalDetailDto Butir(PerformanceAppraisalDetailDto d, decimal nilai, string? bukti = null) => new() { MetricCatalogId = d.MetricCatalogId, RatingScore = nilai, EvidenceUrl = bukti };

        await Assert.ThrowsAsync<ArgumentException>(() => Kirim(lembar.Details.Skip(1).Select(d => Butir(d, 4m))));
        await Assert.ThrowsAsync<ArgumentException>(() => Kirim(lembar.Details.Select(d => Butir(d, 0m))));
        await Assert.ThrowsAsync<ArgumentException>(() => Kirim(lembar.Details.Select(d => Butir(d, 5m))));
        Assert.Equal("SELF_SUBMITTED", (await Kirim(lembar.Details.Select(d => Butir(d, 5m, "bukti/1.pdf")))).Status);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Kirim(lembar.Details.Select(d => Butir(d, 4m))));
    }

    // ---------------------------------------------------------------- M9 catatan, pengembalian

    [Fact]
    public async Task Alasan_pengembalian_terbaca_pegawai_dan_nilai_lama_tidak_berlaku()
    {
        var lembar = await NilaiAtasan(await IsiMandiri("Novi", 4m), "Endang", _ => 4m);
        await Assert.ThrowsAsync<ArgumentException>(() => Tinjau(lembar.Id, "REQUEST_REVISION"));
        await Tinjau(lembar.Id, "REQUEST_REVISION", "Sertakan catatan kejadian jatuh.");

        var milikNovi = await Nilai(x => x.GetMyAppraisalAsync(P["Novi"].Wf, null));
        Assert.Equal(("REVISION_REQUESTED", "Sertakan catatan kejadian jatuh.", 0m), (milikNovi.Status, milikNovi.SecondLineReviewNotes, milikNovi.FinalScore));
        Assert.Equal(new[] { 4m, 4m, 4m }, milikNovi.Details.Select(x => x.SelfRatingScore));
        Assert.Equal(0, (await Kalibrasi(x => x.GetDistributionMatrixAsync(_siklus))).TotalStaff);

        var ulang = await NilaiAtasan(await IsiMandiri("Novi", 3m), "Endang", _ => 3m);
        Assert.Equal((60m, "Pertahankan.", "Sertakan catatan kejadian jatuh."), (ulang.FinalScore, ulang.ManagerFeedbackNotes, ulang.SecondLineReviewNotes));
    }

    [Fact]
    public async Task Nilai_atasan_tersembunyi_sampai_dirilis_dan_menerima_berarti_final()
    {
        var lembar = await NilaiAtasan(await IsiMandiri("Novi", 4m), "Endang", _ => 4m);
        var sebelum = await Nilai(x => x.GetMyAppraisalAsync(P["Novi"].Wf, null));
        Assert.Equal((0m, 0m, "", false), (sebelum.ManagerOverallScore, sebelum.FinalScore, sebelum.FinalGrade, sebelum.IsPublished));

        await Tinjau(lembar.Id, "APPROVE");
        await Rilis();
        var sesudah = await Nilai(x => x.GetMyAppraisalAsync(P["Novi"].Wf, null));
        Assert.Equal((80m, true), (sesudah.FinalScore, sesudah.IsPublished));
        Assert.Equal(DateTime.UtcNow.AddHours(7).Date.AddDays(7), sesudah.DisputeDeadline);

        await Assert.ThrowsAsync<InvalidOperationException>(() => Nilai(x => x.AcknowledgeAppraisalAsync(lembar.Id, P["Novi"].Wf, new AcknowledgeAppraisalRequestDto { IsAgreed = false })));
        await Nilai(x => x.AcknowledgeAppraisalAsync(lembar.Id, P["Novi"].Wf, new AcknowledgeAppraisalRequestDto { IsAgreed = true }));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sanggah(x => x.SubmitDisputeAsync(new SubmitAppraisalDisputeRequestDto { AppraisalId = lembar.Id, DisputeReason = "Kurang tinggi" }, P["Novi"].Wf)));
    }

    [Fact]
    public async Task Atasan_kedua_melihat_lembar_lama_yang_belum_mencatat_atasan_keduanya()
    {
        var lembar = await NilaiAtasan(await IsiMandiri("Novi", 4m), "Endang", _ => 4m);
        using (var ctx = Konteks())
        {
            ctx.HrdPerformanceAppraisals.Single(x => x.Id == lembar.Id).SecondLineManagerId = null;
            ctx.SaveChanges();
        }

        var daftar = await Nilai(x => x.GetSubordinateAppraisalsAsync(P["Hendra"].Wf, null));
        Assert.Equal((lembar.Id, false), (daftar.Single().Id, daftar.Single().IsFirstLineManager));
        Assert.Equal("SECOND_LINE_APPROVED", (await Tinjau(lembar.Id, "APPROVE")).Status);
    }

    [Fact]
    public void Catatan_gabungan_terurai_kembali_dan_teks_lama_tetap_terbaca()
    {
        Assert.Equal(("Bagus", (string?)null), PerformanceNotes.SplitFeedback("Bagus"));
        Assert.Equal("Bagus", PerformanceNotes.ComposeFeedback(" Bagus ", null));
        Assert.Equal((null, "Perbaiki"), PerformanceNotes.SplitFeedback(PerformanceNotes.ComposeFeedback(null, "Perbaiki")));
        Assert.Equal(("Baris 1\n\nBaris 2", "Perbaiki"), PerformanceNotes.SplitFeedback(PerformanceNotes.ComposeFeedback("Baris 1\n\nBaris 2", "Perbaiki")));
        Assert.Equal(("https://x", (string?)null, "Setuju"), PerformanceNotes.SplitLadder(PerformanceNotes.ComposeLadder("https://x", null, "Setuju")));
    }

    // ---------------------------------------------------------------- M5, M7 PIP

    [Fact]
    public async Task Dua_nilai_rendah_dirilis_bersama_mendapat_dua_nomor_PIP()
    {
        var novi = await NilaiAtasan(await IsiMandiri("Novi", 4m), "Endang", _ => 3m);
        await Tinjau(novi.Id, "APPROVE");
        await NilaiAtasan(await IsiMandiri("Bambang", 4m), "Hendra", _ => 2m);
        Assert.Equal(2, await Rilis());

        var daftar = await Pip(x => x.GetActivePipListAsync());
        Assert.Equal(new[] { $"PIP-{DateTime.UtcNow.AddHours(7).Year}-0001", $"PIP-{DateTime.UtcNow.AddHours(7).Year}-0002" }, daftar.Select(x => x.PipNumber).OrderBy(x => x));
        Assert.Equal((60m, "Endang"), daftar.Where(x => x.StaffName == "Novi").Select(x => (x.BaselineScore, x.MentorName)).Single());
    }

    [Fact]
    public async Task PIP_hanya_untuk_nilai_rendah_diperpanjang_sekali_dan_tidak_ganda()
    {
        var (novi, bambang) = await RilisKeduanya();
        var pip = (await Pip(x => x.GetActivePipListAsync())).Single();
        Assert.Empty(await Pip(x => x.GetCandidatesAsync()));

        IssuePipContractRequestDto Terbit(Guid lembar) => new() { AppraisalId = lembar, MentorStaffId = P["Hendra"].Wf, ImprovementObjectives = "Perbaiki", StartDate = DateTime.UtcNow.Date };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Pip(x => x.IssueContractAsync(Terbit(novi), P["Hartini"].Wf)));      // 80
        await Assert.ThrowsAsync<InvalidOperationException>(() => Pip(x => x.IssueContractAsync(Terbit(bambang), P["Hartini"].Wf)));   // masih berjalan

        await Assert.ThrowsAsync<ArgumentException>(() => Pip(x => x.RecordWeeklyLogAsync(pip.Id, new RecordPipWeeklyLogRequestDto { WeekNumber = 1, MentorObservationNotes = "pendek" }, P["Hartini"].Wf)));
        await Pip(x => x.RecordWeeklyLogAsync(pip.Id, new RecordPipWeeklyLogRequestDto { WeekNumber = 1, ActionItemCompleted = "Laporan", MentorObservationNotes = "Laporan kas sudah tepat waktu." }, P["Hartini"].Wf));
        Assert.Equal("Hartini", (await Pip(x => x.GetWeeklyLogsAsync(pip.Id))).Single().RecordedByName);

        VerdictPipRequestDto Putus(string hasil) => new() { Verdict = hasil, VerdictNotes = "Sidang" };
        await Pip(x => x.DeliverFinalVerdictAsync(pip.Id, Putus("EXTEND_30_DAYS"), P["Hartini"].Wf));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Pip(x => x.DeliverFinalVerdictAsync(pip.Id, Putus("EXTEND_30_DAYS"), P["Hartini"].Wf)));
        await Pip(x => x.DeliverFinalVerdictAsync(pip.Id, Putus("PASS"), P["Hartini"].Wf));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Pip(x => x.DeliverFinalVerdictAsync(pip.Id, Putus("FAIL_ESCALATE_LEGAL"), P["Hartini"].Wf)));

        Assert.Empty(await Pip(x => x.GetActivePipListAsync()));
        Assert.Equal(("PASSED", 1), (await Pip(x => x.GetActivePipListAsync(true))).Select(x => (x.Status, x.ExtensionCount)).Single());
        Assert.Equal(bambang, (await Pip(x => x.GetCandidatesAsync())).Single().AppraisalId);
    }

    // ---------------------------------------------------------------- M8 sanggahan

    [Fact]
    public async Task Sanggahan_hanya_sesudah_rilis_sekali_dan_paling_lambat_tujuh_hari()
    {
        SubmitAppraisalDisputeRequestDto Alasan(Guid lembar) => new() { AppraisalId = lembar, DisputeReason = "Capaian saya lebih tinggi." };
        var lembar = await NilaiAtasan(await IsiMandiri("Novi", 4m), "Endang", _ => 4m);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sanggah(x => x.SubmitDisputeAsync(Alasan(lembar.Id), P["Novi"].Wf)));
        await Tinjau(lembar.Id, "APPROVE");
        var bambang = await NilaiAtasan(await IsiMandiri("Bambang", 4m), "Hendra", _ => 3m);
        await Rilis();

        var pertama = await Sanggah(x => x.SubmitDisputeAsync(Alasan(lembar.Id), P["Novi"].Wf));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sanggah(x => x.SubmitDisputeAsync(Alasan(lembar.Id), P["Novi"].Wf)));
        var kedua = await Sanggah(x => x.SubmitDisputeAsync(Alasan(bambang.Id), P["Bambang"].Wf));
        Assert.EndsWith("-0001", pertama.DisputeNumber);
        Assert.EndsWith("-0002", kedua.DisputeNumber);

        AdjudicateDisputeRequestDto Putus(string hasil, decimal? nilai = null) => new() { ResolutionDecision = hasil, NewFinalScore = nilai, ResolutionNotes = "Bukti cukup" };
        await Assert.ThrowsAsync<ArgumentException>(() => Sanggah(x => x.AdjudicateDisputeAsync(pertama.Id, Putus("REVISED"), P["Hartini"].Wf)));
        var putusan = await Sanggah(x => x.AdjudicateDisputeAsync(pertama.Id, Putus("REVISED", 88m), P["Hartini"].Wf));
        Assert.Equal(("ADJUDICATED", 88m, (Guid?)P["Hartini"].Wf), (putusan.Status, putusan.FinalResolutionScore, putusan.AdjudicatedById));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sanggah(x => x.AdjudicateDisputeAsync(pertama.Id, Putus("UPHELD"), P["Hartini"].Wf)));
        await Sanggah(x => x.AdjudicateDisputeAsync(kedua.Id, Putus("UPHELD"), null));

        Assert.Equal((88m, "BAIK", true), (await Nilai(x => x.GetMyAppraisalAsync(P["Novi"].Wf, null))) is var n ? (n.FinalScore, n.FinalGrade, n.HasDispute) : default);
        Assert.Equal(60m, (await Nilai(x => x.GetMyAppraisalAsync(P["Bambang"].Wf, null))).FinalScore);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sanggah(x => x.SubmitDisputeAsync(Alasan(lembar.Id), P["Novi"].Wf)));   // sudah pernah
    }

    [Theory]
    [InlineData(64.5, "ACTIVE")]
    [InlineData(72, "CANCELLED")]
    public async Task Revisi_nilai_menjadi_65_ke_atas_membatalkan_PIP(double nilaiBaru, string statusPip)
    {
        var (_, bambang) = await RilisKeduanya();
        var sanggahan = await Sanggah(x => x.SubmitDisputeAsync(new SubmitAppraisalDisputeRequestDto { AppraisalId = bambang, DisputeReason = "Data kas keliru" }, P["Bambang"].Wf));
        await Sanggah(x => x.AdjudicateDisputeAsync(sanggahan.Id, new AdjudicateDisputeRequestDto { ResolutionDecision = "REVISED", NewFinalScore = (decimal)nilaiBaru, ResolutionNotes = "Data dibetulkan" }, P["Hartini"].Wf));
        var pip = (await Pip(x => x.GetActivePipListAsync(true))).Single();
        Assert.Equal((statusPip, statusPip == "CANCELLED"), (pip.Status, pip.VerdictNotes?.Contains(sanggahan.DisputeNumber) == true));
    }

    [Fact]
    public async Task Sanggahan_sesudah_tujuh_hari_ditolak()
    {
        var (novi, _) = await RilisKeduanya();
        using (var ctx = Konteks())
        {
            await ctx.HrdPerformanceAppraisals.Where(x => x.Id == novi).ExecuteUpdateAsync(x => x.SetProperty(a => a.UpdateDateTime, DateTime.UtcNow.AddDays(-9)));
        }

        var galat = await Assert.ThrowsAsync<InvalidOperationException>(() => Sanggah(x => x.SubmitDisputeAsync(new SubmitAppraisalDisputeRequestDto { AppraisalId = novi, DisputeReason = "Terlambat" }, P["Novi"].Wf)));
        Assert.Contains("sudah lewat", galat.Message);
    }

    // ---------------------------------------------------------------- M6 jenjang klinis

    [Fact]
    public async Task Jenjang_klinis_memakai_hasil_yang_dirilis_dan_menyimpan_portofolio()
    {
        ApplyClinicalLadderRequestDto Ajuan(string dari, string ke, string portofolio = "https://berkas.rs/novi") => new() { CurrentClinicalLevel = dari, RequestedClinicalLevel = ke, PortfolioDocUrl = portofolio, LogbookProceduresSummary = "120 tindakan" };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Jenjang(x => x.ApplyClinicalLadderAsync(P["Novi"].Wf, Ajuan("PK_I", "PK_II"))));   // belum ada hasil
        await RilisKeduanya();
        await Assert.ThrowsAsync<ArgumentException>(() => Jenjang(x => x.ApplyClinicalLadderAsync(P["Novi"].Wf, Ajuan("PK_I", "PK_III"))));
        await Assert.ThrowsAsync<ArgumentException>(() => Jenjang(x => x.ApplyClinicalLadderAsync(P["Novi"].Wf, Ajuan("PK_I", "PK_II", " "))));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Jenjang(x => x.ApplyClinicalLadderAsync(P["Bambang"].Wf, Ajuan("PK_I", "PK_II"))));   // 60

        var pertama = await Jenjang(x => x.ApplyClinicalLadderAsync(P["Novi"].Wf, Ajuan("PK_I", "PK_II")));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Jenjang(x => x.ApplyClinicalLadderAsync(P["Novi"].Wf, Ajuan("PK_I", "PK_II"))));   // masih ditinjau
        VerdictClinicalLadderRequestDto Putus(string hasil, string? sk = null) => new() { Verdict = hasil, AssessorNotes = new string('x', 500), DecreeNumber = sk };
        Assert.Equal("REVISION", (await Jenjang(x => x.DeliverVerdictAsync(pertama.Id, Putus("REVISION"), P["Hartini"].Wf))).Status);

        var kedua = await Jenjang(x => x.ApplyClinicalLadderAsync(P["Novi"].Wf, Ajuan("PK_I", "PK_II")));
        await Assert.ThrowsAsync<ArgumentException>(() => Jenjang(x => x.DeliverVerdictAsync(kedua.Id, Putus("RECOMMENDED", new string('9', 61)), P["Hartini"].Wf)));
        var putusan = await Jenjang(x => x.DeliverVerdictAsync(kedua.Id, Putus("RECOMMENDED", "SK-12/2026"), P["Hartini"].Wf));
        Assert.Equal(("APPROVED", "SK-12/2026", "https://berkas.rs/novi", "120 tindakan", 500), (putusan.Status, putusan.DecreeNumber, putusan.PortfolioDocUrl, putusan.LogbookProceduresSummary, putusan.KomiteRecommendation!.Length));

        await Assert.ThrowsAsync<ArgumentException>(() => Jenjang(x => x.ApplyClinicalLadderAsync(P["Novi"].Wf, Ajuan("PK_I", "PK_II"))));   // sudah PK II
        await Jenjang(x => x.ApplyClinicalLadderAsync(P["Novi"].Wf, Ajuan("PK_II", "PK_III")));
    }

    // ---------------------------------------------------------------- M10 siklus dan indikator

    [Fact]
    public async Task Siklus_dibatalkan_tidak_menghalangi_dan_siklus_lama_diselesaikan_dulu()
    {
        var mulai = new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        CreatePerformanceCycleRequestDto Baru(string kode) => new()
        {
            CycleCode = kode, CycleName = "Penilaian 2027", CycleType = "ANNUAL", StartDate = mulai, EndDate = mulai.AddMonths(12), GoalSettingDeadline = mulai.AddMonths(1),
            SelfAssessmentDeadline = mulai.AddMonths(12), ManagerAssessmentDeadline = mulai.AddMonths(13), CalibrationDeadline = mulai.AddMonths(14),
        };
        var pertama = await SiklusDan(x => x.CreateCycleAsync(Baru("PK-2027"), P["Hartini"].Wf));
        await Assert.ThrowsAsync<InvalidOperationException>(() => SiklusDan(x => x.CreateCycleAsync(Baru("PK-2027B"), P["Hartini"].Wf)));
        await SiklusDan(x => x.TransitionCycleStatusAsync(pertama.Id, "CANCELLED", P["Hartini"].Wf));
        await Assert.ThrowsAsync<InvalidOperationException>(() => SiklusDan(x => x.TransitionCycleStatusAsync(pertama.Id, "GOAL_SETTING", P["Hartini"].Wf)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => SiklusDan(x => x.CreateCycleAsync(Baru("pk-2027"), P["Hartini"].Wf)));   // kodenya masih tercatat
        var terbalik = Baru("PK-2027C");
        terbalik.CalibrationDeadline = mulai;
        await Assert.ThrowsAsync<ArgumentException>(() => SiklusDan(x => x.CreateCycleAsync(terbalik, P["Hartini"].Wf)));

        var baru = await SiklusDan(x => x.CreateCycleAsync(Baru("PK-2027B"), P["Hartini"].Wf));
        await SiklusDan(x => x.TransitionCycleStatusAsync(baru.Id, "GOAL_SETTING", P["Hartini"].Wf));
        await SiklusDan(x => x.TransitionCycleStatusAsync(baru.Id, "ACTIVE_ASSESSMENT", P["Hartini"].Wf));
        Assert.Equal(_siklus, (await Nilai(x => x.GetMyAppraisalAsync(P["Novi"].Wf, null))).PerformanceCycleId);
    }

    [Fact]
    public async Task Indikator_bisa_diubah_dan_dinonaktifkan_tetapi_kodenya_tidak_boleh_kembar()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => SiklusDan(x => x.CreateKpiCatalogAsync(new CreateKpiMetricCatalogRequestDto { MetricCode = "kpi-nsg", MetricName = "Kembar", Category = "UJI", UnitOfMeasure = "%" }, P["Hartini"].Wf)));
        UpdateKpiMetricCatalogRequestDto Ubah(string kelompok, bool aktif = true, string nama = "Jam Visite") => new() { MetricName = nama, Category = "UJI", UnitOfMeasure = "%", TargetProfessionGroup = kelompok, DefaultTargetValue = 95m, IsActive = aktif };
        await Assert.ThrowsAsync<ArgumentException>(() => SiklusDan(x => x.UpdateKpiCatalogAsync(_butir["KPI-MED"], Ubah("SATPAM"), P["Hartini"].Wf)));
        await Assert.ThrowsAsync<ArgumentException>(() => SiklusDan(x => x.UpdateKpiCatalogAsync(_butir["KPI-MED"], Ubah("MEDIS", nama: new string('n', 151)), P["Hartini"].Wf)));

        await SiklusDan(x => x.UpdateKpiCatalogAsync(_butir["KPI-MED"], Ubah("keperawatan"), P["Hartini"].Wf));
        Assert.Contains("Jam Visite", (await Nilai(x => x.GetMyAppraisalAsync(P["Novi"].Wf, null))).Details.Select(x => x.MetricName));
        await SiklusDan(x => x.UpdateKpiCatalogAsync(_butir["KPI-MED"], Ubah("KEPERAWATAN", aktif: false), P["Hartini"].Wf));
        Assert.DoesNotContain("Jam Visite", (await Nilai(x => x.GetMyAppraisalAsync(P["Novi"].Wf, null))).Details.Select(x => x.MetricName));
        Assert.Equal(6, (await SiklusDan(x => x.GetKpiCatalogsAsync())).Count);
        Assert.Equal(7, (await SiklusDan(x => x.GetKpiCatalogsAsync(includeInactive: true))).Count);
    }

    [Theory]
    [InlineData(UserType.PermanentDoctor, null, "MEDIS")]
    [InlineData(UserType.Employee, "Perawat Rawat Inap", "KEPERAWATAN")]
    [InlineData(UserType.Employee, "Kepala Ruangan", "KEPERAWATAN")]
    [InlineData(UserType.Employee, "Kepala Instalasi Farmasi", "FARMASI")]
    [InlineData(UserType.Employee, "Analis Laboratorium", "PENUNJANG")]
    [InlineData(UserType.Employee, "Kepala Unit Pendaftaran", "ADMINISTRASI")]
    public void Kelompok_profesi_dari_jenis_pegawai_dan_jabatan(UserType jenis, string? jabatan, string kelompok) =>
        Assert.Equal(kelompok, PerformanceProfessionGroup.Resolve(jenis, jabatan));
}

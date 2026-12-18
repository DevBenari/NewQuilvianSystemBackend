using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>PLAN-REPAIR-044 dan 045 — temuan uji create Siklus Kepegawaian lanjutan dan pesangon UU 27/2026 (15 Des 2026).</summary>
public sealed class SiklusKepegawaianPlanRepair044Tests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _dept = Guid.NewGuid();
    private readonly Guid _unit = Guid.NewGuid();
    private readonly Guid _posisi = Guid.NewGuid();
    private readonly Guid _rs = Guid.NewGuid();
    private readonly Guid _pkwt = Guid.NewGuid();
    private readonly Guid _pkwtt = Guid.NewGuid();
    private readonly Guid _tono = Guid.NewGuid();
    private readonly Guid _rani = Guid.NewGuid();
    private readonly Guid _siska = Guid.NewGuid();
    private readonly Guid _kontrakRani = Guid.NewGuid();
    private readonly Guid _pembuat = Guid.NewGuid();
    private readonly Guid _penyetuju = Guid.NewGuid();

    public SiklusKepegawaianPlanRepair044Tests()
    {
        using var ctx = _db.CreateContext();
        ctx.MstDepartments.Add(new MstDepartment { Id = _dept, DepartmentCode = "KEP", DepartmentName = "Keperawatan", IsActive = true });
        ctx.MstOrganizationUnits.Add(new MstOrganizationUnit { Id = _unit, DepartmentId = _dept, UnitCode = "IRNA", UnitName = "Instalasi Rawat Inap", UnitType = "Installation", IsActive = true });
        ctx.MstPositions.Add(new MstPosition { Id = _posisi, DepartmentId = _dept, PositionCode = "PRW", PositionName = "Perawat Rawat Inap", IsActive = true });
        ctx.MstHospitalSites.Add(new MstHospitalSite { Id = _rs, SiteCode = "MMC", SiteName = "RS Uji", IsActive = true });
        ctx.MstContractTypes.AddRange(
            new MstContractType { Id = _pkwt, ContractTypeCode = "PKWT", ContractTypeName = "Perjanjian Kerja Waktu Tertentu", RequiresEndDate = true, IsActive = true },
            new MstContractType { Id = _pkwtt, ContractTypeCode = "PKWTT", ContractTypeName = "Perjanjian Kerja Waktu Tidak Tertentu", RequiresEndDate = false, IsActive = true });
        foreach (var (id, nama) in new[] { (_tono, "Tono"), (_rani, "Rani"), (_siska, "Siska") })
            ctx.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = id, ProfileCode = "WFP-" + nama, DisplayName = nama, UserType = UserType.Employee, IsActive = true });
        ctx.WfpContractHistories.AddRange(
            new WfpContractHistory { Id = _kontrakRani, WorkforceProfileId = _rani, ContractTypeId = _pkwtt, ContractNumber = "CTR-1", HistoryType = "Initial", ContractStatus = "Active", StartDate = new DateTime(2026, 12, 11), IsCurrent = true, IsActive = true },
            new WfpContractHistory { WorkforceProfileId = _rani, ContractTypeId = _pkwt, ContractNumber = "CTR-LAMA", HistoryType = "InitialData", ContractStatus = "Ended", StartDate = new DateTime(2025, 1, 1), EndDate = new DateTime(2025, 12, 31), IsCurrent = false, IsActive = true },
            new WfpContractHistory { WorkforceProfileId = _siska, ContractTypeId = _pkwt, ContractNumber = "CTR-2", HistoryType = "InitialData", ContractStatus = "LapsedWithoutDecision", StartDate = new DateTime(2025, 11, 21), EndDate = new DateTime(2026, 11, 20), IsCurrent = false, IsActive = true });
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private static ClaimsPrincipal Sebagai(Guid id) => new(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, id.ToString()) }, "Uji"));

    private HrdInitialContractBatchService LayananBatchKontrak(ApplicationDbContext ctx) =>
        new(ctx, new HrdNumberSeriesService(ctx), Pengganti.Buat<IHrdEmploymentLifecycleWorkflowIntegrationService>());

    private Guid BuatBatchKontrak(InitialContractBatchStatus status = InitialContractBatchStatus.Draft)
    {
        using var ctx = _db.CreateContext();
        var batch = new HrdInitialContractBatch { Id = Guid.NewGuid(), BatchNumber = "ICB-" + Guid.NewGuid().ToString("N")[..6], HospitalSiteId = _rs, BatchStatus = status };
        ctx.HrdInitialContractBatches.Add(batch);
        ctx.SaveChanges();
        return batch.Id;
    }

    private AddInitialContractBatchRowRequest Baris(Guid profil, string nomor = "KTR/1") => new()
    {
        WorkforceProfileId = profil, ContractTypeId = _pkwt, ContractNumber = nomor,
        StartDate = new DateOnly(2026, 1, 15), EndDate = new DateOnly(2027, 1, 14), FixedTermSeriesStartDate = new DateOnly(2026, 1, 15),
    };

    [Fact]
    public async Task M1_BatchPenempatanDisetujui_DapatDieksekusi()
    {
        using var ctx = _db.CreateContext();
        var layanan = new HrdInitialPlacementBatchService(ctx);
        var draf = await layanan.CreateBatchDraftAsync(new CreateInitialBatchRequest
        {
            BatchName = "Uji",
            Rows = [new CreateInitialBatchRowDto { WorkforceProfileId = _tono, OrganizationUnitId = _unit, DepartmentId = _dept, PositionId = _posisi, EffectiveStartDate = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc) }],
        }, _pembuat);
        await layanan.SubmitBatchAsync(draf.Id, _pembuat);
        await layanan.ApproveBatchAsync(draf.Id, _penyetuju);

        var hasil = await layanan.ExecuteBatchAsync(draf.Id, _penyetuju);

        Assert.Equal("Executed", hasil.BatchStatus);
        Assert.Equal(1, await ctx.WfpPositionAssignments.CountAsync(x => x.WorkforceProfileId == _tono && x.IsPrimary && x.IsActive));
        // Pegawai yang sudah pernah diproses tetap ditolak di batch berikutnya.
        await Assert.ThrowsAsync<InvalidOperationException>(() => layanan.CreateBatchDraftAsync(new CreateInitialBatchRequest
        {
            BatchName = "Uji 2",
            Rows = [new CreateInitialBatchRowDto { WorkforceProfileId = _tono, OrganizationUnitId = _unit, DepartmentId = _dept, PositionId = _posisi, EffectiveStartDate = new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Utc) }],
        }, _pembuat));
    }

    [Fact]
    public async Task M2_JumlahBarisBatchKontrak_SesuaiBarisYangDisimpan()
    {
        var batch = BuatBatchKontrak();
        using (var ctx = _db.CreateContext())
            Assert.Equal(201, (await LayananBatchKontrak(ctx).AddOrUpdateRowAsync(batch, Baris(_tono), Sebagai(_pembuat))).StatusCode);

        using var cek = _db.CreateContext();
        var b = await cek.HrdInitialContractBatches.SingleAsync(x => x.Id == batch);
        Assert.Equal((1, 1, 0), (b.TotalRows, b.ValidRows, b.InvalidRows));
    }

    [Fact]
    public async Task M3_M4_BatchKontrak_SatuPegawaiSekaliSaja()
    {
        var batch = BuatBatchKontrak();
        var batchLain = BuatBatchKontrak();
        using var ctx = _db.CreateContext();
        var layanan = LayananBatchKontrak(ctx);

        var berkontrak = await layanan.AddOrUpdateRowAsync(batch, Baris(_rani), Sebagai(_pembuat));
        Assert.Equal(409, berkontrak.StatusCode);
        Assert.Contains("CTR-1", berkontrak.Message);

        Assert.Equal(201, (await layanan.AddOrUpdateRowAsync(batch, Baris(_tono), Sebagai(_pembuat))).StatusCode);
        var ganda = await layanan.AddOrUpdateRowAsync(batch, Baris(_tono, "KTR/2"), Sebagai(_pembuat));
        Assert.Equal(409, ganda.StatusCode);
        Assert.Contains("batch ini", ganda.Message);
        Assert.Equal(409, (await layanan.AddOrUpdateRowAsync(batchLain, Baris(_tono, "KTR/3"), Sebagai(_pembuat))).StatusCode);

        // Kontrak yang sudah berakhir tidak menghalangi (mis. ICB-2026-000002).
        Assert.Equal(201, (await layanan.AddOrUpdateRowAsync(batch, Baris(_siska, "KTR/4"), Sebagai(_pembuat))).StatusCode);
        Assert.Equal(2, await ctx.HrdInitialContractBatchRows.CountAsync(x => x.BatchId == batch));
    }

    [Fact]
    public async Task M3_PenerapanBatch_DitolakBilaPegawaiTerlanjurBerkontrak()
    {
        var batch = BuatBatchKontrak(InitialContractBatchStatus.Submitted);
        using (var ctx = _db.CreateContext())
        {
            ctx.HrdInitialContractBatchRows.Add(new HrdInitialContractBatchRow { BatchId = batch, WorkforceProfileId = _rani, ContractTypeId = _pkwtt, ContractNumber = "KTR/X", StartDate = new DateOnly(2026, 12, 11), IsValid = true });
            ctx.SaveChanges();
        }

        using (var ctx = _db.CreateContext())
            Assert.Equal(409, (await LayananBatchKontrak(ctx).ApplyInitialBatchAsync(batch, _penyetuju, true, null)).StatusCode);

        using var cek = _db.CreateContext();
        Assert.Equal(InitialContractBatchStatus.Submitted, (await cek.HrdInitialContractBatches.SingleAsync(x => x.Id == batch)).BatchStatus);
        Assert.Equal(2, await cek.WfpContractHistories.CountAsync(x => x.WorkforceProfileId == _rani));
    }

    public static TheoryData<string, bool, string, string?, string> KoreksiTidakSah() => new()
    {
        { "PKWT tanpa akhir", true, "2026-12-11", null, "wajib memiliki tanggal berakhir" },
        { "PKWTT dengan akhir", false, "2026-12-11", "2027-12-10", "tidak memakai tanggal berakhir" },
        { "Tanggal terbalik", true, "2026-12-11", "2026-01-01", "tidak boleh sesudah tanggal berakhir" },
        { "Lebih dari 5 tahun", true, "2020-01-01", "2026-12-31", "melebihi batas 5 tahun" },
    };

    [Theory]
    [MemberData(nameof(KoreksiTidakSah))]
    public async Task M5_KoreksiTidakSah_Ditolak422(string kasus, bool pkwt, string mulai, string? akhir, string pesan)
    {
        var hasil = await Koreksi("CTR-1", pkwt ? _pkwt : _pkwtt, DateOnly.Parse(mulai), akhir == null ? null : DateOnly.Parse(akhir));
        Assert.True(hasil.StatusCode == 422 && hasil.Message.Contains(pesan), $"{kasus}: {hasil.StatusCode} {hasil.Message}");
    }

    [Fact]
    public async Task M5_NomorDipakaiKontrakLain_Ditolak422()
        => Assert.Equal(422, (await Koreksi("CTR-LAMA", _pkwtt, new DateOnly(2026, 12, 11), null)).StatusCode);

    private async Task<RecruitmentResult<ContractCorrectionResponse>> Koreksi(string nomor, Guid jenis, DateOnly mulai, DateOnly? akhir)
    {
        using var ctx = _db.CreateContext();
        var izin = Pelaku.Izin(ctx);
        var layanan = new HrdEmploymentContractService(
            ctx,
            Pengganti.Buat<IWfpContractHistoryWriteService>(),
            Pengganti.Buat<IWfpNewHireAssignmentService>(),
            Pengganti.Buat<IHrdProbationService>(),
            Pengganti.Buat<IHrdLifecycleAttachmentService>(),
            new HrdNumberSeriesService(ctx),
            new ResignationLifecycleHandoffService(ctx, null!, null!),
            Pengganti.Buat<IHrdEmploymentLifecycleWorkflowIntegrationService>(),
            new HrdFixedTermPolicyService(),
            izin,
            new HrdUnitScopeService(ctx, izin, Pelaku.Sebagai(_pembuat)));
        return await layanan.SubmitCorrectionAsync(_kontrakRani, new SubmitContractCorrectionRequest
        {
            AfterContractNumber = nomor, AfterContractTypeId = jenis, AfterStartDate = mulai, AfterEndDate = akhir, ReasonText = "Uji",
            EvidenceFile = new FormFile(new MemoryStream([1, 2, 3]), 0, 3, "f", "f.pdf"),
        }, Sebagai(_pembuat));
    }

    // UU 27/2026 (PLAN-REPAIR-045), upah 7 jt, masa kerja 14 tahun 6 bulan (UP 9x, UPMK 5x), tanpa sisa cuti.
    [Theory]
    [InlineData("VoluntaryResign", 0, 0, 7_000_000)]
    [InlineData("Resignation", 0, 0, 7_000_000)]
    [InlineData("SevereMisconduct", 0, 0, 7_000_000)]
    [InlineData("Deceased", 126_000_000, 35_000_000, 0)]
    [InlineData("Retirement", 126_000_000, 35_000_000, 0)]
    [InlineData("DisciplinarySP3", 63_000_000, 35_000_000, 0)]
    [InlineData("ContractEnd", 0, 0, 101_500_000)]
    [InlineData("ContractNonRenewal", 0, 0, 101_500_000)]
    [InlineData("ProbationFailed", 0, 0, 0)]
    public async Task PengaliPesangon_MengikutiUu27Tahun2026_WalauHanyaMenyimpanProfil(string alasan, decimal up, decimal upmk, decimal uangPisah)
    {
        var pemisahan = BuatPemisahan(alasan);
        var hasil = await Hitung(pemisahan, "yudha@rs.test");

        Assert.Equal((14, 6), (hasil.ServiceYears, hasil.ServiceMonths));
        Assert.Equal((up, upmk, uangPisah), (hasil.SeverancePayAmount, hasil.ServiceAwardAmount, hasil.SeparationAllowanceAmount));
    }

    [Theory]
    [InlineData("Normal", 35_000_000)]
    [InlineData("Dini", 35_000_000)]
    [InlineData("Khusus", 35_000_000)]
    [InlineData("Sakit/Medis", 70_000_000)]
    public async Task PensiunMedis_MendapatDuaKaliPenghargaanMasaKerja(string jenis, decimal upmk)
    {
        var pemisahan = BuatPemisahan("Retirement");
        using (var ctx = _db.CreateContext())
        {
            ctx.TrxRetirements.Add(new TrxRetirement { Id = Guid.NewGuid(), RetirementNumber = "RET-1", WorkforceProfileId = _tono, EmployeeSeparationId = pemisahan, RetirementType = jenis, NormalRetirementDate = new DateTime(2041, 5, 25, 0, 0, 0, DateTimeKind.Utc), RetirementStatus = "HandoffCompleted", IsActive = true });
            ctx.SaveChanges();
        }

        var hasil = await Hitung(pemisahan, "yudha@rs.test");
        Assert.Equal((126_000_000m, upmk), (hasil.SeverancePayAmount, hasil.ServiceAwardAmount));
    }

    [Fact]
    public async Task Pesangon_PenghitungTidakBolehMengesahkan_DanHitungUlangMenggugurkanPengesahan()
    {
        var pemisahan = BuatPemisahan("Deceased");
        await Hitung(pemisahan, "hartini@rs.test");

        var sendiri = await Assert.ThrowsAsync<InvalidOperationException>(() => Sahkan(pemisahan, "hartini@rs.test"));
        Assert.Contains("Anda yang menghitung", sendiri.Message);
        Assert.Equal(("Pending", false), await Keadaan(pemisahan));

        await Sahkan(pemisahan, "bambang@rs.test");
        Assert.Equal(("Approved", true), await Keadaan(pemisahan));

        await Hitung(pemisahan, "yudha@rs.test");
        Assert.Equal(("Pending", false), await Keadaan(pemisahan));
        await Sahkan(pemisahan, "hartini@rs.test"); // penghitung terakhir kini yudha
        Assert.Equal(("Approved", true), await Keadaan(pemisahan));
    }

    [Fact]
    public async Task Pesangon_PenghitungTidakTercatat_HarusDihitungUlang()
    {
        var pemisahan = BuatPemisahan("Deceased");
        await Hitung(pemisahan, "tidak-dikenal@rs.test");
        var galat = await Assert.ThrowsAsync<InvalidOperationException>(() => Sahkan(pemisahan, "bambang@rs.test"));
        Assert.Contains("menghitung ulang", galat.Message);
    }

    private Guid BuatPemisahan(string alasan)
    {
        var pemisahan = Guid.NewGuid();
        using var ctx = _db.CreateContext();
        ctx.MstEmployees.Add(new MstEmployee
        {
            Id = Guid.NewGuid(), WorkforceProfileId = _tono, EmployeeCode = "EMP-1", EmployeeNumber = "1", FullName = "Tono", IdentityType = "KTP",
            IdentityNumber = "3171000000000001", Email = "tono@rs.test", BirthDate = new DateTime(1985, 5, 25, 0, 0, 0, DateTimeKind.Utc), JoinDate = new DateTime(2012, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            PrimaryDepartmentId = _dept, PrimaryPositionId = _posisi, WorkforceTypeId = Guid.NewGuid(), EmployeeCategoryId = Guid.NewGuid(), EmploymentTypeId = Guid.NewGuid(), EmploymentStatusId = Guid.NewGuid(), IsActive = true,
        });
        foreach (var nama in new[] { "yudha", "hartini", "bambang" })
        {
            var email = nama + "@rs.test";
            ctx.Users.Add(new QuilvianSystemBackend.Models.ApplicationUser { Id = Guid.NewGuid(), UserName = email, NormalizedUserName = email.ToUpperInvariant(), Email = email, NormalizedEmail = email.ToUpperInvariant(), UserCode = nama.ToUpperInvariant().PadRight(8, 'X')[..8], DisplayName = nama, UserType = UserType.Employee, IsActive = true });
        }
        ctx.TrxEmployeeSeparations.Add(new TrxEmployeeSeparation
        {
            Id = pemisahan, SeparationNumber = "SEP-1", WorkforceProfileId = _tono, EmployeeId = null, SeparationType = alasan,
            RequestDate = new DateTime(2026, 12, 15, 0, 0, 0, DateTimeKind.Utc), EffectiveSeparationDate = new DateTime(2026, 12, 16, 0, 0, 0, DateTimeKind.Utc), SeparationStatus = "Initiated", ApprovalStatus = "Pending",
        });
        ctx.SaveChanges();
        return pemisahan;
    }

    private async Task<SeveranceCalculationResponseDto> Hitung(Guid pemisahan, string email)
    {
        using var ctx = _db.CreateContext();
        return await new SeveranceCalculationEngine(new EmployeeRelationUnitOfWork(ctx)).CalculateSeveranceAsync(
            new CalculateSeveranceRequestDto { SeparationId = pemisahan, BaseMonthlyWage = 7_000_000m, UnusedLeaveDays = 0 }, email);
    }

    private async Task Sahkan(Guid pemisahan, string email)
    {
        using var ctx = _db.CreateContext();
        await new SeveranceCalculationEngine(new EmployeeRelationUnitOfWork(ctx)).ApproveSeveranceAsync(pemisahan, new ApproveSeveranceRequestDto { IsApproved = true }, email);
    }

    private async Task<(string?, bool)> Keadaan(Guid pemisahan)
    {
        using var ctx = _db.CreateContext();
        var sep = await ctx.TrxEmployeeSeparations.SingleAsync(x => x.Id == pemisahan);
        var calc = await ctx.HrdSeveranceCalculations.SingleAsync(x => x.SeparationId == pemisahan);
        return (sep.ApprovalStatus, calc.IsApprovedByFinanceDirector);
    }
}

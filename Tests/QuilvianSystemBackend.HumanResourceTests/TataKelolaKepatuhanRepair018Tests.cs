using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;

namespace QuilvianSystemBackend.Tests.HumanResource;

// PLAN-REPAIR-018 (2 Des 2026) — uji go-live menu Tata Kelola & Kepatuhan.
//   M1: relasi EF rapor OPPE & penugasan FPPE tanpa FK bayangan (sebelumnya GET selalu 500 "column … does not exist").
//   M2: filter galat domain HR memetakan "tidak ditemukan" ke 404 (sebelumnya K3RS menjawab 500).
//   M3: SP wajib pegawai yang ada; tanpa BAP wajib persetujuan direktur; BAP wajib milik pegawai yang sama.
//   M4: rapor komposit & putusan rekredensial untuk profil yang tidak ada → KeyNotFoundException (404), bukan data karangan.
//   M12 (putaran 2): pengajuan PHK untuk pegawai yang tidak ada ditolak sebelum simpan (sebelumnya baru gagal FK → 409).
public sealed class TataKelolaKepatuhanRepair018Tests : IDisposable
{
    private static DateTime Tgl(int tahun, int bulan, int hari) => new(tahun, bulan, hari, 0, 0, 0, DateTimeKind.Utc);

    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _pegawai;
    private readonly Guid _pegawaiLain;
    private readonly Guid _bapLain = Guid.NewGuid();

    private sealed class PabrikKonteks(TestDatabase db) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => db.CreateContext();
    }

    public TataKelolaKepatuhanRepair018Tests()
    {
        using var ctx = _db.CreateContext();
        _pegawai = Karyawan(ctx, 1, "Perawat Uji");
        _pegawaiLain = Karyawan(ctx, 2, "Perawat Lain");
        var insiden = new HrdDisciplinaryIncidentReport
        {
            IncidentNumber = "INC-UJI-0001", EmployeeId = _pegawaiLain, IncidentDate = Tgl(2026, 11, 20), IncidentLocation = "Rawat Inap Lt 3",
            Category = "Behavioral", JustCultureClassification = "AtRiskBehavior", Description = new string('x', 60), Status = "SanctionRecommended",
        };
        ctx.HrdDisciplinaryIncidentReports.Add(insiden);
        ctx.HrdDisciplinaryInvestigationRecords.Add(new HrdDisciplinaryInvestigationRecord
        {
            InvestigationId = _bapLain, IncidentReportId = insiden.IncidentReportId, BapNumber = "BAP-UJI-0001", HearingDate = Tgl(2026, 11, 21),
            InvestigatorNames = "A, B", InvestigationFindings = "Terbukti", Status = "ApprovedByHrDirector",
        });
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private static Guid Karyawan(ApplicationDbContext ctx, int n, string nama)
    {
        var e = new MstEmployee
        {
            WorkforceProfileId = Guid.NewGuid(), EmployeeCode = $"EMP-{n:000}", EmployeeNumber = $"NIP-{n:000}", FullName = nama, IdentityType = "KTP",
            IdentityNumber = $"3171{n:000000000000}", Email = $"k{n}@uji.local", BirthDate = Tgl(1990, 1, 1), JoinDate = Tgl(2020, 1, 1),
            PrimaryDepartmentId = Guid.NewGuid(), PrimaryPositionId = Guid.NewGuid(), WorkforceTypeId = Guid.NewGuid(), EmployeeCategoryId = Guid.NewGuid(),
            EmploymentTypeId = Guid.NewGuid(), EmploymentStatusId = Guid.NewGuid(), IsActive = true,
        };
        ctx.MstEmployees.Add(e);
        return e.Id;
    }

    private DisciplinarySanctionService LayananSp() =>
        new(new EmployeeRelationUnitOfWork(_db.CreateContext()), new NumberSeriesAllocator(new PabrikKonteks(_db)), new PemberitahuTiruan());

    private IssueSanctionRequestDto Sp(Guid pegawai, Guid? bap = null, bool bypass = false) => new()
    {
        EmployeeId = pegawai, InvestigationId = bap, SanctionLevel = "SP1", IssuedDate = Tgl(2026, 12, 2),
        ViolationDescription = "Meninggalkan ruangan sebelum serah terima", IsDirectorApprovedBypass = bypass,
    };

    [Fact]
    public void M1_RelasiOppeDanFppe_TanpaKolomBayangan()
    {
        using var ctx = _db.CreateContext();
        var detail = ctx.Model.FindEntityType(typeof(HrdOppeStaffEvaluationDetail))!;
        Assert.Null(detail.FindProperty("HrdOppeStaffEvaluationId"));
        var navDetail = ctx.Model.FindEntityType(typeof(HrdOppeStaffEvaluation))!.FindNavigation(nameof(HrdOppeStaffEvaluation.EvaluationDetails))!;
        Assert.Equal(nameof(HrdOppeStaffEvaluationDetail.StaffEvaluationId), navDetail.ForeignKey.Properties.Single().Name);

        var kasus = ctx.Model.FindEntityType(typeof(HrdFppeCaseLog))!;
        Assert.Null(kasus.FindProperty("HrdFppeEngagementId"));
        var navKasus = ctx.Model.FindEntityType(typeof(HrdFppeEngagement))!.FindNavigation(nameof(HrdFppeEngagement.CaseLogs))!;
        Assert.Equal(nameof(HrdFppeCaseLog.FppeEngagementId), navKasus.ForeignKey.Properties.Single().Name);

        var sqlOppe = ctx.HrdOppeStaffEvaluations.Include(x => x.EvaluationDetails).ToQueryString();
        var sqlFppe = ctx.HrdFppeEngagements.Include(x => x.CaseLogs).ToQueryString();
        Assert.DoesNotContain("HrdOppeStaffEvaluationId", sqlOppe);
        Assert.DoesNotContain("HrdFppeEngagementId", sqlFppe);
    }

    [Fact]
    public async Task M2_FilterGalatDomain_TidakDitemukanMenjadi404()
    {
        var layanan = new HealthRecordService(new OccupationalHealthUnitOfWork(_db.CreateContext()), PelindungUji.Buat());
        var galat = await Assert.ThrowsAsync<KeyNotFoundException>(() => layanan.GetFitnessSummaryAsync(Guid.NewGuid()));

        var konteks = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), new List<IFilterMetadata>()) { Exception = galat };
        new HrDomainExceptionFilterAttribute().OnException(konteks);

        Assert.True(konteks.ExceptionHandled);
        var hasil = Assert.IsType<ObjectResult>(konteks.Result);
        Assert.Equal(StatusCodes.Status404NotFound, hasil.StatusCode);
    }

    [Fact]
    public void M2_FilterGalatDomain_GalatTeknisTidakDisentuh()
    {
        var konteks = new ExceptionContext(new ActionContext(new DefaultHttpContext(), new RouteData(), new ActionDescriptor()), new List<IFilterMetadata>())
        {
            Exception = new DbUpdateException("gagal simpan"),
        };
        new HrDomainExceptionFilterAttribute().OnException(konteks);
        Assert.False(konteks.ExceptionHandled);
        Assert.Null(konteks.Result);
    }

    [Fact]
    public async Task M3_Sp_PegawaiTidakAda_Ditolak()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => LayananSp().IssueSanctionAsync(Sp(Guid.NewGuid(), bypass: true), "uji@rsmmc.local"));
        using var ctx = _db.CreateContext();
        Assert.Equal(0, ctx.HrdDisciplinarySanctions.Count());
    }

    [Fact]
    public async Task M3_Sp_TanpaBapTanpaPersetujuanDirektur_Ditolak()
    {
        var galat = await Assert.ThrowsAsync<InvalidOperationException>(() => LayananSp().IssueSanctionAsync(Sp(_pegawai), "uji@rsmmc.local"));
        Assert.Contains("persetujuan Direktur", galat.Message);
        using var ctx = _db.CreateContext();
        Assert.Equal(0, ctx.HrdDisciplinarySanctions.Count());
    }

    [Fact]
    public async Task M3_Sp_BapMilikPegawaiLainAtauTidakAda_Ditolak()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => LayananSp().IssueSanctionAsync(Sp(_pegawai, _bapLain), "uji@rsmmc.local"));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => LayananSp().IssueSanctionAsync(Sp(_pegawai, Guid.NewGuid()), "uji@rsmmc.local"));
    }

    [Fact]
    public async Task M3_Sp_DenganPersetujuanDirektur_Tersimpan()
    {
        var sp = await LayananSp().IssueSanctionAsync(Sp(_pegawai, bypass: true), "uji@rsmmc.local");
        Assert.StartsWith("SP1/HRD/", sp.SanctionNumber);
        var spDariBap = await LayananSp().IssueSanctionAsync(Sp(_pegawaiLain, _bapLain), "uji@rsmmc.local");
        Assert.Equal(_bapLain, spDariBap.InvestigationId);
    }

    [Fact]
    public async Task M12_Phk_PegawaiTidakAda_DitolakSebelumSimpan()
    {
        var layanan = new EmployeeSeparationService(new EmployeeRelationUnitOfWork(_db.CreateContext()), new NumberSeriesAllocator(new PabrikKonteks(_db)));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => layanan.InitiateSeparationAsync(new InitiateSeparationRequestDto
        {
            EmployeeId = Guid.NewGuid(), SeparationReason = "ContractEnd", NoticeDate = Tgl(2026, 12, 2), EffectiveDate = Tgl(2027, 1, 15),
        }, "uji@rsmmc.local"));
        using var ctx = _db.CreateContext();
        Assert.Equal(0, ctx.Set<TrxEmployeeSeparation>().Count());
    }

    [Fact]
    public async Task M4_ProfilTidakAda_RaporDanPutusanDitolak()
    {
        using var ctx = _db.CreateContext();
        var layanan = new RecredentialingQualityService(ctx);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => layanan.GetScorecardAsync(Guid.NewGuid()));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => layanan.IssueVerdictAsync(new CreateRecredVerdictRequestDto
        {
            WorkforceProfileId = Guid.NewGuid(), Verdict = "RenewAsIs", CommitteeNotes = "Berita acara sidang pleno Komite Medik uji.", ApprovedByCommitteeChairmanId = Guid.NewGuid(),
        }));
        Assert.Equal(0, ctx.Set<HrdRecredentialingVerdict>().Count());
    }
}

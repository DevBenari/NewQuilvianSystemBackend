using System.Security.Claims;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.RecruitmentManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforcePlanning.Models;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLAN-REPAIR-038 M8 (koreksi 037-07): sisa kursi Permintaan Rekrutmen. Kursi yang sudah terisi tidak boleh dihitung dua kali.
/// </summary>
public sealed class JobRequisitionRemainingSeatTests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _headcount = Guid.NewGuid();

    public void Dispose() => _db.Dispose();

    private async Task<RecruitmentResult<JobRequisitionResponse>> Minta(int diminta, int sudahDialokasikan, params HeadcountSeatStatus[] kursi)
    {
        using (var seed = _db.CreateContext())
        {
            seed.HrdHeadcountRequests.Add(new HrdHeadcountRequest
            {
                Id = _headcount, RequestNumber = "REQ-UJI-1", HospitalSiteId = Guid.NewGuid(), OrganizationUnitId = Guid.NewGuid(), PositionId = Guid.NewGuid(),
                SalaryGradeId = Guid.NewGuid(), RequestStatus = HeadcountRequestStatus.PartiallyFulfilled,
                Seats = kursi.Select((status, i) => new HrdHeadcountRequestSeat { SeatNumber = i + 1, SeatFte = 1m, FulfilmentSource = HeadcountFulfilmentSource.External, SeatStatus = status }).ToList(),
            });
            if (sudahDialokasikan > 0)
                seed.HrdJobRequisitions.Add(new HrdJobRequisition { Id = Guid.NewGuid(), RequisitionNumber = "JRQ-UJI-1", HeadcountRequestId = _headcount, RequestedSeats = sudahDialokasikan, ApprovedSeats = sudahDialokasikan, Status = JobRequisitionStatus.Approved });
            seed.SaveChanges();
        }

        using var ctx = _db.CreateContext();
        var pelaku = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim("user_id", Guid.NewGuid().ToString()) }, "Uji"));
        return await new JobRequisitionService(ctx).CreateAsync(new CreateJobRequisitionRequest
        {
            HeadcountRequestId = _headcount, HospitalSiteId = Guid.NewGuid(), OrganizationUnitId = Guid.NewGuid(), PositionId = Guid.NewGuid(), RequestedSeats = diminta,
        }, pelaku);
    }

    [Fact]
    public async Task Kursi_terisi_lewat_requisition_lama_tidak_mengurangi_sisa_dua_kali()
    {
        // 2 kursi: satu terisi lewat JRQ lama (1 kursi), satu masih terbuka → sisa 1, bukan 0.
        // (Yang diperiksa baris tersimpan; pembacaan ulang butuh master RS/unit/jabatan yang tidak disiapkan di sini.)
        var hasil = await Minta(1, 1, HeadcountSeatStatus.Fulfilled, HeadcountSeatStatus.Open);
        Assert.NotEqual(422, hasil.StatusCode);
        using var ctx = _db.CreateContext();
        Assert.Equal(2, ctx.HrdJobRequisitions.Count(r => r.HeadcountRequestId == _headcount));
    }

    [Fact]
    public async Task Kursi_terisi_tanpa_requisition_tidak_ditawarkan_lagi()
    {
        // Temuan awal 037-07: satu kursi terisi di luar rekrutmen; sisa hanya 1.
        var hasil = await Minta(2, 0, HeadcountSeatStatus.Fulfilled, HeadcountSeatStatus.Open);
        Assert.Equal(422, hasil.StatusCode);
        Assert.Contains("(1)", hasil.Message);
    }

    [Fact]
    public async Task Semua_kursi_terisi_ditolak()
    {
        var hasil = await Minta(1, 2, HeadcountSeatStatus.Fulfilled, HeadcountSeatStatus.Fulfilled);
        Assert.Equal(422, hasil.StatusCode);
    }

    [Fact]
    public async Task Kursi_terbuka_yang_sudah_dialokasikan_tidak_bisa_diminta_lagi()
    {
        var hasil = await Minta(1, 2, HeadcountSeatStatus.Open, HeadcountSeatStatus.Open);
        Assert.Equal(422, hasil.StatusCode);
    }
}

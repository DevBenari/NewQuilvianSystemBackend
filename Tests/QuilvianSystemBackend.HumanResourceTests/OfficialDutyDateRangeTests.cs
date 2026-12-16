using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Enums;

namespace QuilvianSystemBackend.Tests.HumanResource;

// BE-HRD-471 — temuan T1 FE-HRD-417 (kontrak v31 API 37.5, AT-HRD-PK-50/55):
// startDate/endDate daftar dinas luar adalah tanggal kalender WIB. Batas dibentuk sebagai tengah malam WIB dalam UTC
// (DateTimeKind.Utc); sebelumnya batas Unspecified ditolak Npgsql (500) dan berpatokan tengah malam UTC.
public sealed class OfficialDutyDateRangeTests : IDisposable
{
    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _sari = Guid.NewGuid();
    private readonly Guid _akhirPagiDesember, _tahunBaruSubuh, _tengahDesember, _akhirNovember;

    private static DateTime Utc(int tahun, int bulan, int tanggal, int jam) => new(tahun, bulan, tanggal, jam, 0, 0, DateTimeKind.Utc);

    public OfficialDutyDateRangeTests()
    {
        using var ctx = _db.CreateContext();
        ctx.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = _sari, ProfileCode = "WFP-Sari", DisplayName = "Sari", UserType = UserType.Employee, IsActive = true });

        HrdOfficialDutyRequest Surat(string nomor, DateTime mulaiUtc, DateTime selesaiUtc)
        {
            var s = new HrdOfficialDutyRequest
            {
                WorkforceProfileId = _sari,
                DutyCategory = AttendanceValueConstants.OfficialDutyCategory.AmbulanceReferral,
                AssignmentOrderNumber = nomor,
                StartAt = mulaiUtc,
                EndAt = selesaiUtc,
                Destination = "RSUP Dr. Sardjito",
                Purpose = "Kawal rujukan",
                Status = "Submitted",
            };
            ctx.Add(s);
            return s;
        }

        // 30 Nov 20.00 WIB – 1 Des 06.00 WIB (30 Nov 13.00 – 30 Nov 23.00 UTC): beririsan 1 Des WIB.
        _akhirPagiDesember = Surat("ST/01", Utc(2026, 11, 30, 13), Utc(2026, 11, 30, 23)).Id;
        // 1 Jan 2027 05.00–09.00 WIB (31 Des 22.00 – 1 Jan 02.00 UTC): tidak beririsan Desember WIB.
        _tahunBaruSubuh = Surat("ST/02", Utc(2026, 12, 31, 22), Utc(2027, 1, 1, 2)).Id;
        // 15 Des 08.00–16.00 WIB.
        _tengahDesember = Surat("ST/03", Utc(2026, 12, 15, 1), Utc(2026, 12, 15, 9)).Id;
        // 30 Nov 08.00–16.00 WIB (30 Nov 01.00–09.00 UTC): tidak beririsan Desember WIB.
        _akhirNovember = Surat("ST/04", Utc(2026, 11, 30, 1), Utc(2026, 11, 30, 9)).Id;
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private OfficialDutyRequestService Layanan() => new(_db.CreateContext(), NullLogger<OfficialDutyRequestService>.Instance);

    private async Task<HashSet<Guid>> DaftarHr(DateOnly? dari, DateOnly? sampai) =>
        (await Layanan().GetPagedAsync(new OfficialDutyQueryRequest { StartDate = dari, EndDate = sampai, PageSize = 100 }))
        .Items.Select(i => i.Id).ToHashSet();

    [Fact]
    public async Task Rentang_Desember_WIB_memuat_surat_yang_beririsan_dan_menolak_yang_di_luar()
    {
        var hasil = await DaftarHr(new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31));

        Assert.Contains(_akhirPagiDesember, hasil);   // berakhir 1 Des 06.00 WIB
        Assert.Contains(_tengahDesember, hasil);
        Assert.DoesNotContain(_tahunBaruSubuh, hasil); // mulai 1 Jan 05.00 WIB
        Assert.DoesNotContain(_akhirNovember, hasil);  // selesai 30 Nov 16.00 WIB
    }

    [Fact]
    public async Task Batas_akhir_eksklusif_pada_tengah_malam_WIB_hari_berikutnya()
    {
        // Hanya 1 Jan 2027 WIB: surat subuh tahun baru masuk, surat 30 Nov–1 Des tidak.
        var hasil = await DaftarHr(new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 1));

        Assert.Equal(new HashSet<Guid> { _tahunBaruSubuh }, hasil);
    }

    [Fact]
    public async Task Hanya_satu_batas_atau_tanpa_batas_tetap_berfungsi()
    {
        Assert.Equal(4, (await DaftarHr(null, null)).Count);
        Assert.Equal(new HashSet<Guid> { _akhirPagiDesember, _akhirNovember }, await DaftarHr(null, new DateOnly(2026, 11, 30)));
        Assert.Equal(new HashSet<Guid> { _tahunBaruSubuh }, await DaftarHr(new DateOnly(2027, 1, 1), null));
    }

    [Fact]
    public async Task Daftar_ESS_memakai_batas_tanggal_WIB_yang_sama()
    {
        var hasil = await Layanan().GetPagedForSelfAsync(_sari, new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31), null, 1, 50);

        Assert.True(hasil.Success);
        Assert.Equal(new HashSet<Guid> { _akhirPagiDesember, _tengahDesember }, hasil.Data!.Items.Select(i => i.Id).ToHashSet());
    }
}

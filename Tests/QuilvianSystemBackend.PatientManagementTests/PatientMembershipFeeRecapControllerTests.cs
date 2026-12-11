using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Enums;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Enums;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Tests.PatientManagement.Infrastructure;
using static QuilvianSystemBackend.Tests.PatientManagement.Infrastructure.MembershipHarness;

namespace QuilvianSystemBackend.Tests.PatientManagement;

/// <summary>
/// crm-membership <c>BE-CRM-031</c>: pemetaan hasil service rekap ke respons HTTP di
/// <c>PatientMembershipController</c> (400 dengan pesan VAL, 404 rincian pembayaran, 200 metadata).
/// Isi rekap diuji di <see cref="PatientMembershipFeeRecapServiceTests"/> terhadap Billing sungguhan.
/// </summary>
public sealed class PatientMembershipFeeRecapControllerTests : IDisposable
{
    private readonly MembershipHarness _h = new(Wib(2026, 12, 4));

    public void Dispose() => _h.Dispose();

    [Theory]
    [InlineData("LegacyImport", null, null, "Jenis pendaftaran tidak dikenal. Pilih Baru, Perpanjangan, Upgrade, atau Semua.")]
    [InlineData(null, "ab", null, "Ketik minimal 3 karakter nomor membership, nomor tagihan, No. RM, atau nama pasien.")]
    [InlineData(null, null, "2026-12-02", "Tanggal awal harus sebelum atau sama dengan tanggal akhir.")]
    public async Task Filter_tidak_sah_400_dengan_pesan_VAL(string? jenis, string? cari, string? mulai, string pesan)
    {
        using var k = _h.Konteks();
        var hasil = await _h.Controller(k).GetFeeRecap(new PatientMembershipFeeRecapQuery
        {
            RegistrationType = jenis,
            Search = cari,
            StartDate = mulai == null ? null : DateTime.Parse(mulai),
            EndDate = mulai == null ? null : new DateTime(2026, 12, 1)
        });

        var objek = Assert.IsType<ObjectResult>(hasil);
        Assert.Equal(StatusCodes.Status400BadRequest, objek.StatusCode);
        var respons = Assert.IsType<ApiResponse<object>>(objek.Value);
        Assert.False(respons.Success);
        Assert.Equal(pesan, respons.Message);
    }

    [Fact]
    public async Task Rincian_pembayaran_data_lama_atau_tidak_dikenal_404()
    {
        var gold = _h.TambahTier("Gold", MembershipTierType.Gold, 2);
        var lama = _h.TambahMembership(_h.TambahPasien(), gold, MembershipStatus.Active, Tgl(2026, 1, 1), Tgl(2026, 12, 31),
            MembershipRegistrationType.LegacyImport);

        using var k = _h.Konteks();
        var controller = _h.Controller(k);

        foreach (var id in new[] { lama.Id, Guid.NewGuid() })
        {
            var tidakAda = Assert.IsType<NotFoundObjectResult>(await controller.GetFeeRecapPayments(id));
            Assert.Equal(
                "Membership tidak ditemukan atau bukan pendaftaran beriuran.",
                Assert.IsType<ApiResponse<object>>(tidakAda.Value).Message);
        }
    }

    [Fact]
    public async Task Metadata_200()
    {
        _h.TambahTier("Gold", MembershipTierType.Gold, 2);
        using var k = _h.Konteks();

        var ok = Assert.IsType<OkObjectResult>(await _h.Controller(k).GetFeeRecapFilterMetadata());
        var data = Assert.IsType<ApiResponse<PatientMembershipFeeRecapMetadataResponse>>(ok.Value).Data!;

        Assert.Equal(new DateTime(2026, 12, 1), data.DefaultFilter.StartDate);
        Assert.Equal(new DateTime(2026, 12, 31), data.DefaultFilter.EndDate);
        Assert.Contains(data.MembershipTierOptions, x => x.Label == "Gold");
    }
}

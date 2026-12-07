using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Enums;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Enums;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Services;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Tests.PatientManagement.Infrastructure;
using static QuilvianSystemBackend.Tests.PatientManagement.Infrastructure.MembershipHarness;

namespace QuilvianSystemBackend.Tests.PatientManagement;

/// <summary>
/// crm-membership <c>BE-CRM-033</c> (batal berdana) dengan port tagihan tiruan: <c>AT-47</c>, <c>AT-48</c>,
/// <c>AT-50</c>, dan cabang 409 <c>VAL-27</c> / pembayaran berjalan pada <c>CancelAsync</c> dan pekerjaan harian.
/// Gabungan dengan Billing sungguhan dan rekap diuji di <see cref="MembershipFundedCancelBillingTests"/>.
/// Hari uji: 20 Okt 2026 00.05 WIB; batas bayar pendaftaran 20 Okt 2026 09.00 WIB.
/// </summary>
public sealed class MembershipFundedCancelTests : IDisposable
{
    private const string AlasanSah = "Pasien membatalkan pendaftaran di loket";
    private const string CatatanRefund = "Dana iuran yang sudah diterima perlu dikembalikan lewat Kasir (CRM-DEC-046).";
    private const string PesanLunas = "Iuran sudah lunas dan aktivasi sedang disinkronkan. Pembatalan tidak dapat diteruskan.";
    private const string PesanBerjalan = "Ada pembayaran iuran yang sedang diproses di Kasir. Tunggu hingga selesai sebelum membatalkan.";
    private const string PesanTakTerbaca = "Status pembayaran iuran di Kasir tidak dapat dibaca. Pembatalan tidak dapat diteruskan; coba lagi.";

    private static readonly DateTimeOffset BatasBayar = Wib(2026, 10, 20, 9, 0);

    // Sebelum batas bayar: pembatalan oleh petugas. Pekerjaan harian memajukan jam melewati batas.
    private readonly MembershipHarness _h = new(Wib(2026, 10, 16, 10, 0));
    private readonly Guid _gold;

    public MembershipFundedCancelTests()
    {
        _gold = _h.TambahTier("Gold", MembershipTierType.Gold, 2);
    }

    public void Dispose() => _h.Dispose();

    // ---------------------------------------------------------------- AT-47 (pekerjaan harian)

    [Fact]
    public async Task AT47_dibayar_sebagian_lewat_batas_dibatalkan_Unpaid_dengan_permintaan_refund_tanpa_nominal()
    {
        var (m, charge) = Menunggu(dibayar: 1_000_000m);
        LewatBatas();

        var hasil = await Jalankan();

        Assert.Equal(1, hasil.UnpaidCancelled);
        var baca = _h.Baca(m.Id);
        Assert.Equal(MembershipStatus.Cancelled, baca.MembershipStatus);
        Assert.Equal(MembershipCancellationCategory.Unpaid, baca.CancellationCategory);
        Assert.Null(baca.ActivatedAt);

        var riwayat = Riwayat(m.Id);
        Assert.Equal(["UNPAID_CANCELLED", "REFUND_REQUESTED"], riwayat.Select(x => x.ActionCode).OrderByDescending(x => x).ToArray());
        var refund = Assert.Single(riwayat, x => x.ActionCode == "REFUND_REQUESTED");
        Assert.Equal(charge, refund.ReferenceId);
        Assert.Equal(CatatanRefund, refund.Reason);
        Assert.Equal(MembershipChangeSource.System, refund.Source);
        Assert.Null(refund.ActorUserId);
        Assert.DoesNotContain("1.000.000", refund.Reason);
        Assert.DoesNotContain(riwayat, x => x.ActionCode == "FEE_CHARGE_CANCEL_REQUESTED");

        // Tagihan dibiarkan Dibayar Sebagian: dana tetap di Billing (INV-12).
        Assert.False(_h.PortTagihan.TagihanDibatalkan(m.Id));
        Assert.Equal(1_000_000m, _h.PortTagihan.DanaDiterima(m.Id));
    }

    [Fact]
    public async Task AT47_putaran_kedua_tidak_menambah_riwayat()
    {
        var (m, _) = Menunggu(dibayar: 1_000_000m);
        LewatBatas();

        await Jalankan();
        var kedua = await Jalankan();

        Assert.Equal(0, kedua.UnpaidCancelled);
        Assert.Equal(2, Riwayat(m.Id).Count);
    }

    // ---------------------------------------------------------------- AT-48 dan pembayaran berjalan (dilewati)

    [Fact]
    public async Task AT48_tagihan_lunas_lewat_batas_dilewati_tetap_menunggu_tanpa_riwayat()
    {
        var (m, _) = Menunggu(dibayar: 2_400_000m);
        LewatBatas();

        var hasil = await Jalankan();
        var kedua = await Jalankan();

        Assert.Equal(0, hasil.UnpaidCancelled + kedua.UnpaidCancelled);
        Assert.Equal(MembershipStatus.PendingPayment, _h.Baca(m.Id).MembershipStatus);
        Assert.Empty(Riwayat(m.Id));
    }

    [Fact]
    public async Task Pembayaran_berjalan_lewat_batas_dilewati()
    {
        var (m, _) = Menunggu(dibayar: 0m);
        _h.PortTagihan.TandaiPembayaranBerjalan(m.Id);
        LewatBatas();

        var hasil = await Jalankan();

        Assert.Equal(0, hasil.UnpaidCancelled);
        Assert.Equal(MembershipStatus.PendingPayment, _h.Baca(m.Id).MembershipStatus);
        Assert.Empty(Riwayat(m.Id));
    }

    [Fact]
    public async Task Tagihan_berdana_tanpa_rujukan_di_membership_dilewati_fail_closed()
    {
        var (m, _) = Menunggu(dibayar: 1_000_000m, tautkan: false);
        LewatBatas();

        var hasil = await Jalankan();

        Assert.Equal(0, hasil.UnpaidCancelled);
        Assert.Equal(MembershipStatus.PendingPayment, _h.Baca(m.Id).MembershipStatus);
        Assert.Empty(Riwayat(m.Id));
    }

    [Fact]
    public async Task Kontrol_belum_dibayar_lewat_batas_tetap_alur_lama_tagihan_dibatalkan()
    {
        var (m, _) = Menunggu(dibayar: 0m);
        LewatBatas();

        await Jalankan();

        Assert.Equal(MembershipStatus.Cancelled, _h.Baca(m.Id).MembershipStatus);
        Assert.True(_h.PortTagihan.TagihanDibatalkan(m.Id));
        var riwayat = Riwayat(m.Id);
        Assert.Contains(riwayat, x => x.ActionCode == "FEE_CHARGE_CANCEL_REQUESTED");
        Assert.DoesNotContain(riwayat, x => x.ActionCode == "REFUND_REQUESTED");
    }

    // ---------------------------------------------------------------- AT-49, VAL-28 (petugas)

    [Theory]
    [InlineData(500_000, MembershipCancellationCategory.PatientRequest, "Rp 500.000")]
    [InlineData(2_399_999, MembershipCancellationCategory.InputError, "Rp 2.399.999")]
    public async Task AT49_petugas_membatalkan_dibayar_sebagian_200_dengan_nominal_saat_itu(
        int dibayar, MembershipCancellationCategory kategori, string nominal)
    {
        var (m, charge) = Menunggu(dibayar);

        using var k = _h.Konteks();
        var hasil = await _h.Service(k).CancelAsync(m.Id, Batal(m, kategori), Aktor);

        Assert.Equal(StatusCodes.Status200OK, hasil.StatusCode);
        Assert.Equal($"Membership dibatalkan. Dana {nominal} yang sudah diterima tercatat Perlu Refund di Kasir.", hasil.Message);
        var baca = _h.Baca(m.Id);
        Assert.Equal(MembershipStatus.Cancelled, baca.MembershipStatus);
        Assert.Equal(kategori, baca.CancellationCategory);
        Assert.Equal(AlasanSah, baca.CancellationReason);

        var riwayat = Riwayat(m.Id);
        Assert.Equal(2, riwayat.Count);
        Assert.Contains(riwayat, x => x.ActionCode == "CANCELLED" && x.Reason == AlasanSah && x.ActorUserId == Aktor);
        var refund = Assert.Single(riwayat, x => x.ActionCode == "REFUND_REQUESTED");
        Assert.Equal(charge, refund.ReferenceId);
        Assert.Equal(CatatanRefund, refund.Reason);
        Assert.Equal(MembershipChangeSource.Staff, refund.Source);
        Assert.Equal(Aktor, refund.ActorUserId);

        Assert.False(_h.PortTagihan.TagihanDibatalkan(m.Id));
        Assert.Equal((decimal)dibayar, _h.PortTagihan.DanaDiterima(m.Id));
    }

    [Fact]
    public async Task AT49_controller_meneruskan_pesan_nominal_bersama_detail_dibatalkan()
    {
        var (m, _) = Menunggu(dibayar: 500_000m);

        using var k = _h.Konteks();
        var ok = Assert.IsType<OkObjectResult>(await _h.Controller(k).CancelPatientMembership(m.Id, Batal(m)));
        var respons = Assert.IsType<ApiResponse<PatientMembershipDetailResponse>>(ok.Value);

        Assert.Equal("Membership dibatalkan. Dana Rp 500.000 yang sudah diterima tercatat Perlu Refund di Kasir.", respons.Message);
        Assert.Equal(MembershipStatus.Cancelled, respons.Data!.MembershipStatus);
    }

    [Fact]
    public async Task Kontrol_petugas_membatalkan_belum_dibayar_pesan_lama_tanpa_refund()
    {
        var (m, _) = Menunggu(dibayar: 0m);

        using var k = _h.Konteks();
        var hasil = await _h.Service(k).CancelAsync(m.Id, Batal(m), Aktor);

        Assert.Equal(StatusCodes.Status200OK, hasil.StatusCode);
        Assert.Equal("Membership dibatalkan.", hasil.Message);
        Assert.True(_h.PortTagihan.TagihanDibatalkan(m.Id));
        Assert.DoesNotContain(Riwayat(m.Id), x => x.ActionCode == "REFUND_REQUESTED");
    }

    // ---------------------------------------------------------------- AT-50, VAL-10

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("terlalu")]
    public async Task AT50_tanpa_alasan_400_tidak_menyentuh_tagihan(string alasan)
    {
        var (m, _) = Menunggu(dibayar: 500_000m);

        using var k = _h.Konteks();
        var hasil = await _h.Service(k).CancelAsync(m.Id, Batal(m, alasan: alasan), Aktor);

        Assert.Equal(StatusCodes.Status400BadRequest, hasil.StatusCode);
        Assert.Equal("Tulis alasan minimal 10 karakter.", hasil.Message);
        Assert.Equal(MembershipStatus.PendingPayment, _h.Baca(m.Id).MembershipStatus);
        Assert.Empty(Riwayat(m.Id));
        Assert.Empty(_h.PortTagihan.PembatalanDiminta);
    }

    // ---------------------------------------------------------------- VAL-27 dan pembayaran berjalan (petugas)

    [Fact]
    public async Task VAL27_petugas_membatalkan_tagihan_lunas_409_tidak_berubah()
    {
        var (m, _) = Menunggu(dibayar: 2_400_000m);

        using var k = _h.Konteks();
        var hasil = await _h.Service(k).CancelAsync(m.Id, Batal(m), Aktor);

        Assert.Equal(StatusCodes.Status409Conflict, hasil.StatusCode);
        Assert.Equal(PesanLunas, hasil.Message);
        AssertTidakBerubah(m);
    }

    [Fact]
    public async Task Petugas_membatalkan_saat_pembayaran_berjalan_409_tidak_berubah()
    {
        var (m, _) = Menunggu(dibayar: 0m);
        _h.PortTagihan.TandaiPembayaranBerjalan(m.Id);

        using var k = _h.Konteks();
        var hasil = await _h.Service(k).CancelAsync(m.Id, Batal(m), Aktor);

        Assert.Equal(StatusCodes.Status409Conflict, hasil.StatusCode);
        Assert.Equal(PesanBerjalan, hasil.Message);
        AssertTidakBerubah(m);
    }

    [Fact]
    public async Task Petugas_membatalkan_tagihan_berdana_tanpa_rujukan_409_fail_closed()
    {
        var (m, _) = Menunggu(dibayar: 500_000m, tautkan: false);

        using var k = _h.Konteks();
        var hasil = await _h.Service(k).CancelAsync(m.Id, Batal(m), Aktor);

        Assert.Equal(StatusCodes.Status409Conflict, hasil.StatusCode);
        Assert.Equal(PesanTakTerbaca, hasil.Message);
        AssertTidakBerubah(m);
    }

    // ---------------------------------------------------------------- pembantu

    private (MstPatientMembership Membership, Guid ChargeId) Menunggu(decimal dibayar, bool tautkan = true)
    {
        var m = _h.TambahMembership(_h.TambahPasien(), _gold, MembershipStatus.PendingPayment);
        var rujukan = _h.PortTagihan.EnsureChargeAsync(
            new MembershipFeeChargeRequest(m.Id, m.PatientId, m.MemberNumber, 2_400_000m, BatasBayar, Aktor),
            CancellationToken.None).GetAwaiter().GetResult();
        if (dibayar > 0)
        {
            _h.PortTagihan.TerimaDana(m.Id, dibayar);
        }

        using var k = _h.Konteks();
        var simpan = k.Set<MstPatientMembership>().Single(x => x.Id == m.Id);
        simpan.PaymentDueAt = BatasBayar;
        simpan.FeeAmountSnapshot = 2_400_000m;
        simpan.FeeChargeReferenceId = tautkan ? rujukan.ChargeId : null;
        k.SaveChanges();
        m.RowVersion = simpan.RowVersion;
        return (m, rujukan.ChargeId);
    }

    private void LewatBatas() => _h.Sekarang = Wib(2026, 10, 21, 0, 5);

    private async Task<MembershipLifecycleRunResult> Jalankan()
    {
        using var k = _h.Konteks();
        return await _h.Service(k).RunDailyLifecycleAsync();
    }

    private static CancelPatientMembershipRequest Batal(
        MstPatientMembership m,
        MembershipCancellationCategory kategori = MembershipCancellationCategory.PatientRequest,
        string alasan = AlasanSah) =>
        new() { Category = kategori, Reason = alasan, ExpectedRowVersion = m.RowVersion };

    private List<PatMembershipStatusHistory> Riwayat(Guid membershipId)
    {
        using var k = _h.Konteks();
        return k.Set<PatMembershipStatusHistory>().AsNoTracking().Where(x => x.PatientMembershipId == membershipId).ToList();
    }

    private void AssertTidakBerubah(MstPatientMembership m)
    {
        var baca = _h.Baca(m.Id);
        Assert.Equal(MembershipStatus.PendingPayment, baca.MembershipStatus);
        Assert.Equal(m.RowVersion, baca.RowVersion);
        Assert.Null(baca.CancellationCategory);
        Assert.Empty(Riwayat(m.Id));
        Assert.False(_h.PortTagihan.TagihanDibatalkan(m.Id));
    }
}

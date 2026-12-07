using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Enums;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Enums;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Services;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Tests.PatientManagement.Infrastructure;
using static QuilvianSystemBackend.Tests.PatientManagement.Infrastructure.MembershipHarness;

namespace QuilvianSystemBackend.Tests.PatientManagement;

/// <summary>
/// crm-membership <c>BE-CRM-040</c> dan <c>BE-CRM-041</c> (pendaftaran turunan): penerima kabar pembalikan pembayaran iuran
/// (<c>PatientMembershipFeeLinkService.ApplyFeePaymentReversedAsync</c>, INT-09, `02-backend-architecture.md` §17)
/// dengan port tagihan tiruan dan jam tiruan. Pengirim di Billing belum ada (DEC-CRM-007); uji memanggil penerima
/// langsung. Pelunasan ulang memakai <c>ConfirmFeePaidAsync</c> sungguhan.
/// </summary>
public sealed class MembershipFeeReversalTests : IDisposable
{
    private const string Kwitansi = "KW-2612-000311";

    // Hari uji bawaan: 4 Des 2026 14.05 WIB, pembalikan tersimpan 14.00 WIB.
    private readonly MembershipHarness _h = new(Wib(2026, 12, 4, 14, 5));
    private readonly Guid _silver;
    private readonly Guid _gold;
    private readonly Guid _platinum;
    private readonly Guid _pasien;

    public MembershipFeeReversalTests()
    {
        _silver = _h.TambahTier("Silver", MembershipTierType.Silver, 1);
        _gold = _h.TambahTier("Gold", MembershipTierType.Gold, 2);
        _platinum = _h.TambahTier("Platinum", MembershipTierType.Platinum, 3);
        _pasien = _h.TambahPasien();
    }

    public void Dispose() => _h.Dispose();

    // ---------------------------------------------------------------- AT-57

    [Fact]
    public async Task AT57_Gold_Baru_Aktif_dibalik_kembali_menunggu_batas_tujuh_hari_periode_kosong_pasien_reguler()
    {
        var (gold, charge) = Dibayar(_gold, MembershipStatus.Active, Tgl(2026, 12, 2), Tgl(2027, 12, 1), MembershipRegistrationType.New);
        JadikanProyeksi(gold.Id, _gold);
        var tender = Guid.NewGuid();
        var perekam = new LoggerPerekam();

        MembershipFeeReversalResult hasil;
        using (var k = _h.Konteks())
            hasil = await _h.FeeLink(k, perekam).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, tender), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.Reverted, hasil.Outcome);
        Assert.Equal(Wib(2026, 12, 11, 14, 0), hasil.NewPaymentDueAt);
        Assert.Equal("Membership kembali menunggu pembayaran sampai 11/12/2026 14:00 WIB.", hasil.Message);

        var baca = _h.Baca(gold.Id);
        Assert.Equal(MembershipStatus.PendingPayment, baca.MembershipStatus);
        Assert.Equal(Wib(2026, 12, 11, 14, 0), baca.PaymentDueAt);
        Assert.Null(baca.PeriodStartDate);
        Assert.Null(baca.ExpiredDate);
        Assert.Null(baca.ActivatedAt);
        Assert.False(baca.IsActive);
        Assert.False(baca.IsPrimary);
        Assert.NotEqual(gold.RowVersion, baca.RowVersion);
        Assert.Equal(charge, baca.FeeChargeReferenceId);

        var riwayat = Assert.Single(Riwayat(gold.Id));
        Assert.Equal("FEE_PAYMENT_REVERSED", riwayat.ActionCode);
        Assert.Equal(MembershipStatus.Active, riwayat.FromStatus);
        Assert.Equal(MembershipStatus.PendingPayment, riwayat.ToStatus);
        Assert.Equal(MembershipChangeSource.Billing, riwayat.Source);
        Assert.Equal(tender, riwayat.ReferenceId);
        Assert.Equal(Aktor, riwayat.ActorUserId);
        Assert.Equal($"Pembayaran iuran dibalik pada 04/12/2026 14:00 WIB, kwitansi {Kwitansi}.", riwayat.Reason);

        var pasien = Pasien();
        Assert.False(pasien.IsMember);
        Assert.Null(pasien.ActivePatientMembershipId);

        // Log audit: memuat ID membership, tagihan, dan hasil; tidak memuat nama pasien.
        var log = Assert.Single(perekam.Baris, x => x.Contains("PatientMembership.FeePaymentReversed", StringComparison.Ordinal));
        Assert.Contains(gold.Id.ToString(), log);
        Assert.Contains(charge.ToString(), log);
        Assert.Contains("Reverted", log);
        Assert.DoesNotContain("Pasien Uji", log);
    }

    [Fact]
    public async Task AT57_batas_bayar_mengikuti_PaymentDueDays_dan_kwitansi_kosong()
    {
        _h.Konfigurasi["PatientMembership:PaymentDueDays"] = "3";
        var (gold, charge) = Dibayar(_gold, MembershipStatus.Active, Tgl(2026, 12, 2), Tgl(2027, 12, 1), MembershipRegistrationType.New);

        using var k = _h.Konteks();
        var hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, Guid.NewGuid(), kwitansi: null), Aktor);

        Assert.Equal(Wib(2026, 12, 7, 14, 0), hasil.NewPaymentDueAt);
        Assert.Equal("Pembayaran iuran dibalik pada 04/12/2026 14:00 WIB, kwitansi tanpa nomor.", Assert.Single(Riwayat(gold.Id)).Reason);
    }

    // ---------------------------------------------------------------- AT-58, AT-59 (VAL-29, VAL-30)

    [Fact]
    public async Task AT58_kabar_sama_dua_kali_AlreadyApplied_satu_riwayat()
    {
        var (gold, charge) = Dibayar(_gold, MembershipStatus.Active, Tgl(2026, 12, 2), Tgl(2027, 12, 1), MembershipRegistrationType.New);
        var tender = Guid.NewGuid();

        using (var k = _h.Konteks())
            await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, tender), Aktor);
        var sesudahPertama = _h.Baca(gold.Id);

        _h.Sekarang = Wib(2026, 12, 5, 8, 0);
        MembershipFeeReversalResult kedua;
        using (var k = _h.Konteks())
            kedua = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, tender), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.AlreadyApplied, kedua.Outcome);
        Assert.Null(kedua.NewPaymentDueAt);
        Assert.Single(Riwayat(gold.Id));
        Assert.Equal(sesudahPertama.RowVersion, _h.Baca(gold.Id).RowVersion);
        Assert.Equal(sesudahPertama.PaymentDueAt, _h.Baca(gold.Id).PaymentDueAt);
    }

    [Fact]
    public async Task AT59_tagihan_sudah_lunas_lagi_ChargeStillPaid_tanpa_perubahan()
    {
        var (gold, charge) = Dibayar(_gold, MembershipStatus.Active, Tgl(2026, 12, 2), Tgl(2027, 12, 1), MembershipRegistrationType.New,
            masihLunas: true);

        using var k = _h.Konteks();
        var hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.ChargeStillPaid, hasil.Outcome);
        AssertTidakBerubah(gold);
    }

    [Fact]
    public async Task Dibayar_sebagian_sesudah_pembalikan_tetap_diturunkan()
    {
        var (gold, charge) = Dibayar(_gold, MembershipStatus.Active, Tgl(2026, 12, 2), Tgl(2027, 12, 1), MembershipRegistrationType.New);
        _h.PortTagihan.TerimaDana(gold.Id, 1_000_000m);

        using var k = _h.Konteks();
        var hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.Reverted, hasil.Outcome);
        Assert.Equal(MembershipStatus.PendingPayment, _h.Baca(gold.Id).MembershipStatus);
    }

    // ---------------------------------------------------------------- NotFound, ChargeMismatch, NotApplicable

    [Fact]
    public async Task Membership_tidak_ada_atau_tagihan_lain_tanpa_perubahan()
    {
        var (gold, charge) = Dibayar(_gold, MembershipStatus.Active, Tgl(2026, 12, 2), Tgl(2027, 12, 1), MembershipRegistrationType.New);

        using var k = _h.Konteks();
        var link = _h.FeeLink(k);
        Assert.Equal(MembershipFeeReversalOutcome.NotFound,
            (await link.ApplyFeePaymentReversedAsync(Kabar(Guid.NewGuid(), charge, Guid.NewGuid()), Aktor)).Outcome);
        var salah = await link.ApplyFeePaymentReversedAsync(Kabar(gold.Id, Guid.NewGuid(), Guid.NewGuid()), Aktor);
        Assert.Equal(MembershipFeeReversalOutcome.ChargeMismatch, salah.Outcome);
        Assert.Null(salah.NewPaymentDueAt);
        AssertTidakBerubah(gold);
    }

    [Theory]
    [InlineData(MembershipStatus.PendingPayment, MembershipRegistrationType.New)]
    [InlineData(MembershipStatus.Cancelled, MembershipRegistrationType.New)]
    [InlineData(MembershipStatus.Expired, MembershipRegistrationType.New)]
    [InlineData(MembershipStatus.Upgraded, MembershipRegistrationType.New)]
    [InlineData(MembershipStatus.NeedsVerification, MembershipRegistrationType.LegacyImport)]
    [InlineData(MembershipStatus.Active, MembershipRegistrationType.LegacyImport)]
    [InlineData(MembershipStatus.Scheduled, MembershipRegistrationType.New)]
    public async Task Status_atau_jenis_lain_NotApplicable_tanpa_perubahan(MembershipStatus status, MembershipRegistrationType jenis)
    {
        var (m, charge) = Dibayar(_gold, status, Tgl(2026, 1, 1), Tgl(2026, 12, 31), jenis);

        using var k = _h.Konteks();
        var hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(m.Id, charge, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.NotApplicable, hasil.Outcome);
        AssertTidakBerubah(m);
    }

    [Fact]
    public async Task Ringkasan_tagihan_tidak_terbaca_NeedsReview_dengan_log_peringatan()
    {
        var gold = _h.TambahMembership(_pasien, _gold, MembershipStatus.Active, Tgl(2026, 12, 2), Tgl(2027, 12, 1));
        var tagihanAsing = Guid.NewGuid();
        Ubah(gold.Id, x => x.FeeChargeReferenceId = tagihanAsing);
        var perekam = new LoggerPerekam();

        using var k = _h.Konteks();
        var hasil = await _h.FeeLink(k, perekam).ApplyFeePaymentReversedAsync(Kabar(gold.Id, tagihanAsing, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.NeedsReview, hasil.Outcome);
        Assert.Contains(perekam.Baris, x => x.Contains("FeePaymentReversalNeedsReview", StringComparison.Ordinal)
            && x.Contains("tidak dapat dibaca", StringComparison.Ordinal));
        Assert.Equal(MembershipStatus.Active, _h.Baca(gold.Id).MembershipStatus);
        Assert.Empty(Riwayat(gold.Id));
    }

    // ---------------------------------------------------------------- AT-60, AT-61, INV-14 (upgrade)

    [Fact]
    public async Task AT60_upgrade_dibalik_Gold_menunggu_Silver_aktif_lagi_lalu_lunas_ulang_Gold_aktif_dari_tanggal_lunas()
    {
        var (silver, gold, charge) = Upgrade(akhirSilver: Tgl(2027, 4, 30));
        JadikanProyeksi(gold.Id, _gold);
        var tender = Guid.NewGuid();

        MembershipFeeReversalResult hasil;
        using (var k = _h.Konteks())
            hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, tender), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.RevertedAndRestored, hasil.Outcome);
        Assert.Equal(Wib(2026, 12, 11, 14, 0), hasil.NewPaymentDueAt);
        Assert.EndsWith($"Membership lama {silver.MemberNumber} aktif kembali.", hasil.Message);

        Assert.Equal(MembershipStatus.PendingPayment, _h.Baca(gold.Id).MembershipStatus);
        var silverBaca = _h.Baca(silver.Id);
        Assert.Equal(MembershipStatus.Active, silverBaca.MembershipStatus);
        Assert.True(silverBaca.IsActive);
        Assert.True(silverBaca.IsPrimary);
        Assert.Equal(Tgl(2027, 4, 30), silverBaca.ExpiredDate);

        // Dua riwayat saling merujuk.
        var balik = Assert.Single(Riwayat(gold.Id), x => x.ActionCode == "FEE_PAYMENT_REVERSED");
        Assert.Equal(tender, balik.ReferenceId);
        var pulih = Assert.Single(Riwayat(silver.Id), x => x.ActionCode == "UPGRADE_REVERTED");
        Assert.Equal(gold.Id, pulih.ReferenceId);
        Assert.Equal(MembershipStatus.Upgraded, pulih.FromStatus);
        Assert.Equal(MembershipStatus.Active, pulih.ToStatus);
        Assert.Equal(MembershipChangeSource.Billing, pulih.Source);
        Assert.Equal($"Dipulihkan karena pembayaran upgrade {gold.MemberNumber} dibalik.", pulih.Reason);

        var pasien = Pasien();
        Assert.True(pasien.IsMember);
        Assert.Equal(silver.Id, pasien.ActivePatientMembershipId);
        Assert.Equal(_silver, pasien.DefaultMembershipTierId);

        // Lunas ulang 6 Des: alur pelunasan biasa.
        _h.Sekarang = Wib(2026, 12, 6, 10, 0);
        using (var k = _h.Konteks())
        {
            var lunas = await _h.FeeLink(k).ConfirmFeePaidAsync(gold.Id, charge, Wib(2026, 12, 6, 10, 0), Aktor);
            Assert.Equal(MembershipFeeConfirmationOutcome.Activated, lunas.Outcome);
        }

        Assert.Equal(MembershipStatus.Upgraded, _h.Baca(silver.Id).MembershipStatus);
        var goldLunas = _h.Baca(gold.Id);
        Assert.Equal(MembershipStatus.Active, goldLunas.MembershipStatus);
        Assert.Equal(Tgl(2026, 12, 6), goldLunas.PeriodStartDate);
        Assert.Equal(Tgl(2027, 12, 5), goldLunas.ExpiredDate);
        Assert.Equal(gold.Id, Pasien().ActivePatientMembershipId);
    }

    [Fact]
    public async Task AT61_akhir_Silver_sudah_lewat_Silver_Kedaluwarsa()
    {
        var (silver, gold, charge) = Upgrade(akhirSilver: Tgl(2026, 12, 3));

        using var k = _h.Konteks();
        var hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.RevertedAndRestored, hasil.Outcome);
        Assert.EndsWith($"Membership lama {silver.MemberNumber} sudah berakhir dan dicatat kedaluwarsa.", hasil.Message);
        var silverBaca = _h.Baca(silver.Id);
        Assert.Equal(MembershipStatus.Expired, silverBaca.MembershipStatus);
        Assert.False(silverBaca.IsActive);
        Assert.Equal(MembershipStatus.Expired, Assert.Single(Riwayat(silver.Id), x => x.ActionCode == "UPGRADE_REVERTED").ToStatus);
        Assert.False(Pasien().IsMember);
    }

    [Fact]
    public async Task AT61_berakhir_hari_ini_masih_Aktif()
    {
        var (silver, gold, charge) = Upgrade(akhirSilver: Tgl(2026, 12, 4));

        using var k = _h.Konteks();
        await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipStatus.Active, _h.Baca(silver.Id).MembershipStatus);
    }

    [Fact]
    public async Task INV14_membership_lama_tidak_ditutup_upgrade_ini_tidak_dipulihkan()
    {
        var (silver, gold, charge) = Upgrade(akhirSilver: Tgl(2027, 4, 30));
        // Riwayat terbaru Silver bukan UPGRADED oleh Gold ini.
        TambahRiwayat(silver.Id, "NOTES_UPDATED", MembershipStatus.Upgraded, MembershipStatus.Upgraded, null, Wib(2026, 12, 3, 8, 0));

        MembershipFeeReversalResult hasil;
        using (var k = _h.Konteks())
            hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.Reverted, hasil.Outcome);
        Assert.Equal(MembershipStatus.PendingPayment, _h.Baca(gold.Id).MembershipStatus);
        Assert.Equal(MembershipStatus.Upgraded, _h.Baca(silver.Id).MembershipStatus);
        Assert.DoesNotContain(Riwayat(silver.Id), x => x.ActionCode == "UPGRADE_REVERTED");
    }

    [Fact]
    public async Task INV14_UPGRADED_merujuk_upgrade_lain_tidak_dipulihkan()
    {
        var (silver, gold, charge) = Upgrade(akhirSilver: Tgl(2027, 4, 30), rujukanUpgraded: Guid.NewGuid());

        using var k = _h.Konteks();
        var hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.Reverted, hasil.Outcome);
        Assert.Equal(MembershipStatus.Upgraded, _h.Baca(silver.Id).MembershipStatus);
    }

    // ---------------------------------------------------------------- AT-62, AT-67 (perpanjangan)

    [Fact]
    public async Task AT62_perpanjangan_Terjadwal_dibalik_sebelum_mulai_Gold_berjalan_tidak_berubah()
    {
        _h.Sekarang = Wib(2027, 10, 5, 10, 0);
        var aktif = _h.TambahMembership(_pasien, _gold, MembershipStatus.Active, Tgl(2026, 10, 13), Tgl(2027, 10, 12));
        JadikanProyeksi(aktif.Id, _gold);
        var (perpanjangan, charge) = Dibayar(_gold, MembershipStatus.Scheduled, Tgl(2027, 10, 13), Tgl(2028, 10, 12),
            MembershipRegistrationType.Renewal);

        MembershipFeeReversalResult hasil;
        using (var k = _h.Konteks())
            hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(perpanjangan.Id, charge, Guid.NewGuid(), Wib(2027, 10, 5, 9, 30)), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.Reverted, hasil.Outcome);
        Assert.Equal(Wib(2027, 10, 12, 9, 30), hasil.NewPaymentDueAt);
        var baca = _h.Baca(perpanjangan.Id);
        Assert.Equal(MembershipStatus.PendingPayment, baca.MembershipStatus);
        Assert.Null(baca.PeriodStartDate);
        Assert.Null(baca.ExpiredDate);
        Assert.Equal(MembershipStatus.Scheduled, Assert.Single(Riwayat(perpanjangan.Id)).FromStatus);

        var aktifBaca = _h.Baca(aktif.Id);
        Assert.Equal(MembershipStatus.Active, aktifBaca.MembershipStatus);
        Assert.Equal(aktif.RowVersion, aktifBaca.RowVersion);
        Assert.Empty(Riwayat(aktif.Id));
        Assert.Equal(aktif.Id, Pasien().ActivePatientMembershipId);
    }

    [Fact]
    public async Task AT67_perpanjangan_yang_dibatalkan_upgrade_tetap_batal_dan_Perlu_Refund()
    {
        var gold = _h.TambahMembership(_pasien, _gold, MembershipStatus.Upgraded, Tgl(2026, 10, 13), Tgl(2027, 10, 12));
        var perpanjangan = _h.TambahMembership(_pasien, _gold, MembershipStatus.Cancelled, Tgl(2027, 10, 13), Tgl(2028, 10, 12),
            MembershipRegistrationType.Renewal);
        Ubah(perpanjangan.Id, x => x.CancellationCategory = MembershipCancellationCategory.SupersededByUpgrade);
        var (platinum, charge) = Dibayar(_platinum, MembershipStatus.Active, Tgl(2026, 12, 2), Tgl(2027, 12, 1),
            MembershipRegistrationType.Upgrade, sebelumnya: gold.Id);
        TambahRiwayat(gold.Id, "UPGRADED", MembershipStatus.Active, MembershipStatus.Upgraded, platinum.Id, Wib(2026, 12, 2, 10, 0));
        TambahRiwayat(perpanjangan.Id, "CANCELLED", MembershipStatus.Scheduled, MembershipStatus.Cancelled, platinum.Id, Wib(2026, 12, 2, 10, 0));
        TambahRiwayat(perpanjangan.Id, "REFUND_REQUESTED", MembershipStatus.Cancelled, MembershipStatus.Cancelled, null, Wib(2026, 12, 2, 10, 0));
        var perpanjanganSebelum = _h.Baca(perpanjangan.Id);

        MembershipFeeReversalResult hasil;
        using (var k = _h.Konteks())
            hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(platinum.Id, charge, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.RevertedAndRestored, hasil.Outcome);
        Assert.Equal(MembershipStatus.PendingPayment, _h.Baca(platinum.Id).MembershipStatus);
        Assert.Equal(MembershipStatus.Active, _h.Baca(gold.Id).MembershipStatus);

        var perpanjanganSesudah = _h.Baca(perpanjangan.Id);
        Assert.Equal(MembershipStatus.Cancelled, perpanjanganSesudah.MembershipStatus);
        Assert.Equal(MembershipCancellationCategory.SupersededByUpgrade, perpanjanganSesudah.CancellationCategory);
        Assert.Equal(perpanjanganSebelum.RowVersion, perpanjanganSesudah.RowVersion);
        Assert.Equal(2, Riwayat(perpanjangan.Id).Count);
    }

    [Fact]
    public async Task AT68_perpanjangan_Aktif_dibalik_lalu_lunas_ulang_periode_dari_tanggal_lunas()
    {
        _h.Sekarang = Wib(2027, 10, 20, 10, 0);
        _h.TambahMembership(_pasien, _gold, MembershipStatus.Expired, Tgl(2026, 10, 13), Tgl(2027, 10, 12));
        var (perpanjangan, charge) = Dibayar(_gold, MembershipStatus.Active, Tgl(2027, 10, 13), Tgl(2028, 10, 12),
            MembershipRegistrationType.Renewal);
        JadikanProyeksi(perpanjangan.Id, _gold);

        MembershipFeeReversalResult hasil;
        using (var k = _h.Konteks())
            hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(perpanjangan.Id, charge, Guid.NewGuid(), Wib(2027, 10, 20, 9, 0)), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.Reverted, hasil.Outcome);
        Assert.Equal(Wib(2027, 10, 27, 9, 0), hasil.NewPaymentDueAt);
        var baca = _h.Baca(perpanjangan.Id);
        Assert.Equal(MembershipStatus.PendingPayment, baca.MembershipStatus);
        Assert.Null(baca.PeriodStartDate);
        Assert.Null(baca.ActivatedAt);
        Assert.False(Pasien().IsMember);

        _h.Sekarang = Wib(2027, 10, 22, 11, 0);
        using (var k = _h.Konteks())
            Assert.Equal(MembershipFeeConfirmationOutcome.Activated,
                (await _h.FeeLink(k).ConfirmFeePaidAsync(perpanjangan.Id, charge, Wib(2027, 10, 22, 11, 0), Aktor)).Outcome);

        var lunas = _h.Baca(perpanjangan.Id);
        Assert.Equal(Tgl(2027, 10, 22), lunas.PeriodStartDate);
        Assert.Equal(Tgl(2028, 10, 21), lunas.ExpiredDate);
    }

    [Fact]
    public async Task AT69_perpanjangan_Terjadwal_dibalik_pasien_reguler_saat_Gold_berakhir_lunas_ulang_mulai_tanggal_lunas()
    {
        _h.Sekarang = Wib(2027, 10, 10, 10, 0);
        var aktif = _h.TambahMembership(_pasien, _gold, MembershipStatus.Active, Tgl(2026, 10, 13), Tgl(2027, 10, 12));
        JadikanProyeksi(aktif.Id, _gold);
        var (perpanjangan, charge) = Dibayar(_gold, MembershipStatus.Scheduled, Tgl(2027, 10, 13), Tgl(2028, 10, 12),
            MembershipRegistrationType.Renewal);

        using (var k = _h.Konteks())
            Assert.Equal(MembershipFeeReversalOutcome.Reverted,
                (await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(perpanjangan.Id, charge, Guid.NewGuid(), Wib(2027, 10, 10, 9, 0)), Aktor)).Outcome);

        // 13 Okt 00.05: Gold berakhir, perpanjangan belum lunas → pasien Reguler.
        _h.Sekarang = Wib(2027, 10, 13, 0, 5);
        using (var k = _h.Konteks())
            await _h.Service(k).RunDailyLifecycleAsync();
        Assert.Equal(MembershipStatus.Expired, _h.Baca(aktif.Id).MembershipStatus);
        Assert.Equal(MembershipStatus.PendingPayment, _h.Baca(perpanjangan.Id).MembershipStatus);
        Assert.False(Pasien().IsMember);

        _h.Sekarang = Wib(2027, 10, 15, 9, 0);
        using (var k = _h.Konteks())
            Assert.Equal(MembershipFeeConfirmationOutcome.Activated,
                (await _h.FeeLink(k).ConfirmFeePaidAsync(perpanjangan.Id, charge, Wib(2027, 10, 15, 9, 0), Aktor)).Outcome);

        var lunas = _h.Baca(perpanjangan.Id);
        Assert.Equal(Tgl(2027, 10, 15), lunas.PeriodStartDate);
        Assert.Equal(Tgl(2028, 10, 14), lunas.ExpiredDate);
        Assert.True(Pasien().IsMember);
    }

    // ---------------------------------------------------------------- pendaftaran turunan (BE-CRM-041, CRM-DEC-051), VAL-31

    /// <summary>
    /// AT-70. Index unik per status dipasang, dan ID dibuat tetap dengan Gold lebih kecil dari perpanjangan: EF
    /// mengurutkan UPDATE satu tabel menurut kunci, jadi tanpa simpan antara Gold menjadi Menunggu Pembayaran lebih
    /// dulu saat perpanjangan masih Menunggu, dan index menolak.
    /// </summary>
    [Fact]
    public async Task AT70_Gold_upgrade_dibalik_perpanjangan_Menunggu_berdana_batal_Perlu_Refund_Gold_menunggu_Silver_dicatat()
    {
        _h.Sekarang = Wib(2027, 11, 12, 10, 5);
        PasangIndexUnikPerStatus();
        var (silver, gold, charge) = Upgrade(akhirSilver: Tgl(2027, 4, 30),
            idSilver: Guid.Parse("00000000-0000-0000-0000-000000000001"),
            idGold: Guid.Parse("00000000-0000-0000-0000-000000000002"));
        var (perpanjangan, _) = Dibayar(_gold, MembershipStatus.PendingPayment, null, null, MembershipRegistrationType.Renewal,
            id: Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"));
        _h.PortTagihan.TerimaDana(perpanjangan.Id, 500_000m);
        JadikanProyeksi(gold.Id, _gold);
        var perekam = new LoggerPerekam();

        MembershipFeeReversalResult hasil;
        using (var k = _h.Konteks())
            hasil = await _h.FeeLink(k, perekam).ApplyFeePaymentReversedAsync(
                Kabar(gold.Id, charge, Guid.NewGuid(), Wib(2027, 11, 12, 10, 0)), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.RevertedAndRestored, hasil.Outcome);
        Assert.Equal(Wib(2027, 11, 19, 10, 0), hasil.NewPaymentDueAt);
        Assert.Equal("Membership kembali menunggu pembayaran sampai 19/11/2027 10:00 WIB. " +
            $"Membership lama {silver.MemberNumber} sudah berakhir dan dicatat kedaluwarsa. " +
            "1 pendaftaran turunan dibatalkan; 1 di antaranya tercatat Perlu Refund di Kasir.", hasil.Message);

        // Perpanjangan turunan: batal "Induk dibalik", dana tidak disentuh, riwayat merujuk Gold.
        var batal = _h.Baca(perpanjangan.Id);
        Assert.Equal(MembershipStatus.Cancelled, batal.MembershipStatus);
        Assert.Equal(MembershipCancellationCategory.SupersededByReversal, batal.CancellationCategory);
        Assert.Equal($"Dibatalkan karena pembayaran {gold.MemberNumber} dibalik.", batal.CancellationReason);
        Assert.True(batal.IsCancel);
        Assert.Equal(Aktor, batal.CancelBy);
        Assert.False(batal.IsActive);
        Assert.Null(batal.ActivatedAt);
        Assert.Contains(perpanjangan.Id, _h.PortTagihan.PembatalanDiminta);
        Assert.False(_h.PortTagihan.TagihanDibatalkan(perpanjangan.Id));
        Assert.Equal(500_000m, _h.PortTagihan.DanaDiterima(perpanjangan.Id));

        var riwayat = Riwayat(perpanjangan.Id);
        Assert.Equal(2, riwayat.Count);
        var cancelled = Assert.Single(riwayat, x => x.ActionCode == "CANCELLED");
        Assert.Equal(MembershipStatus.PendingPayment, cancelled.FromStatus);
        Assert.Equal(MembershipStatus.Cancelled, cancelled.ToStatus);
        Assert.Equal(MembershipChangeSource.Billing, cancelled.Source);
        Assert.Equal(gold.Id, cancelled.ReferenceId);
        Assert.Equal(batal.CancellationReason, cancelled.Reason);
        var refund = Assert.Single(riwayat, x => x.ActionCode == "REFUND_REQUESTED");
        Assert.Equal(gold.Id, refund.ReferenceId);
        Assert.Equal(MembershipChangeSource.Billing, refund.Source);
        Assert.Contains("CRM-DEC-051", refund.Reason);

        // Induk dan membership lama.
        var goldBaca = _h.Baca(gold.Id);
        Assert.Equal(MembershipStatus.PendingPayment, goldBaca.MembershipStatus);
        Assert.Equal(Wib(2027, 11, 19, 10, 0), goldBaca.PaymentDueAt);
        Assert.Equal(MembershipStatus.Expired, _h.Baca(silver.Id).MembershipStatus);

        // Satu Menunggu Pembayaran per pasien; pasien Reguler.
        using (var k = _h.Konteks())
            Assert.Equal(1, k.Set<MstPatientMembership>().Count(x => x.PatientId == _pasien && x.MembershipStatus == MembershipStatus.PendingPayment));
        Assert.False(Pasien().IsMember);

        var log = Assert.Single(perekam.Baris, x => x.Contains("PatientMembership.FeePaymentReversed", StringComparison.Ordinal));
        Assert.Contains($"Pendaftaran turunan dibatalkan: {perpanjangan.Id}; Perlu Refund: {perpanjangan.Id}.", log);
    }

    [Fact]
    public async Task Aktif_dengan_perpanjangan_Terjadwal_belum_berdana_turunan_batal_tagihan_dibatalkan_tanpa_refund()
    {
        var (gold, charge) = Dibayar(_gold, MembershipStatus.Active, Tgl(2026, 12, 2), Tgl(2027, 12, 1), MembershipRegistrationType.New);
        var (terjadwal, _) = Dibayar(_gold, MembershipStatus.Scheduled, Tgl(2027, 12, 2), Tgl(2028, 12, 1), MembershipRegistrationType.Renewal);
        JadikanProyeksi(gold.Id, _gold);

        MembershipFeeReversalResult hasil;
        using (var k = _h.Konteks())
            hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.Reverted, hasil.Outcome);
        Assert.Equal("Membership kembali menunggu pembayaran sampai 11/12/2026 14:00 WIB. 1 pendaftaran turunan dibatalkan.", hasil.Message);
        Assert.Equal(MembershipStatus.PendingPayment, _h.Baca(gold.Id).MembershipStatus);

        var batal = _h.Baca(terjadwal.Id);
        Assert.Equal(MembershipStatus.Cancelled, batal.MembershipStatus);
        Assert.Equal(MembershipCancellationCategory.SupersededByReversal, batal.CancellationCategory);
        Assert.True(_h.PortTagihan.TagihanDibatalkan(terjadwal.Id));
        var riwayat = Assert.Single(Riwayat(terjadwal.Id));
        Assert.Equal("CANCELLED", riwayat.ActionCode);
        Assert.Equal(MembershipStatus.Scheduled, riwayat.FromStatus);
        Assert.Equal(gold.Id, riwayat.ReferenceId);
    }

    [Fact]
    public async Task Turunan_dibatalkan_apa_pun_hasil_port_pembayaran_berjalan_dan_tanpa_tagihan()
    {
        var (gold, charge) = Dibayar(_gold, MembershipStatus.Active, Tgl(2026, 12, 2), Tgl(2027, 12, 1), MembershipRegistrationType.New);
        var (upgrade, _) = Dibayar(_platinum, MembershipStatus.PendingPayment, null, null, MembershipRegistrationType.Upgrade, sebelumnya: gold.Id);
        _h.PortTagihan.TandaiPembayaranBerjalan(upgrade.Id);
        // Perpanjangan tanpa tagihan di Billing (data sebelum fitur tagihan): port menjawab NoCharge.
        var terjadwal = _h.TambahMembership(_pasien, _gold, MembershipStatus.Scheduled, Tgl(2027, 12, 2), Tgl(2028, 12, 1),
            MembershipRegistrationType.Renewal);

        MembershipFeeReversalResult hasil;
        using (var k = _h.Konteks())
            hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.Reverted, hasil.Outcome);
        Assert.EndsWith("2 pendaftaran turunan dibatalkan.", hasil.Message);
        foreach (var turunan in new[] { upgrade.Id, terjadwal.Id })
        {
            Assert.Equal(MembershipCancellationCategory.SupersededByReversal, _h.Baca(turunan).CancellationCategory);
            Assert.Equal("CANCELLED", Assert.Single(Riwayat(turunan)).ActionCode);
        }

        Assert.False(_h.PortTagihan.TagihanDibatalkan(upgrade.Id));
        Assert.Equal(MembershipStatus.PendingPayment, _h.Baca(gold.Id).MembershipStatus);
    }

    [Fact]
    public async Task AT63_VAL31_perpanjangan_Terjadwal_dibalik_saat_ada_upgrade_Menunggu_NeedsReview()
    {
        _h.Sekarang = Wib(2027, 10, 3, 10, 0);
        var aktif = _h.TambahMembership(_pasien, _gold, MembershipStatus.Active, Tgl(2026, 10, 13), Tgl(2027, 10, 12));
        var (perpanjangan, charge) = Dibayar(_gold, MembershipStatus.Scheduled, Tgl(2027, 10, 13), Tgl(2028, 10, 12),
            MembershipRegistrationType.Renewal);
        var upgrade = _h.TambahMembership(_pasien, _platinum, MembershipStatus.PendingPayment, jenis: MembershipRegistrationType.Upgrade);

        var perekam = new LoggerPerekam();

        MembershipFeeReversalResult hasil;
        using (var k = _h.Konteks())
            hasil = await _h.FeeLink(k, perekam).ApplyFeePaymentReversedAsync(Kabar(perpanjangan.Id, charge, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.NeedsReview, hasil.Outcome);
        Assert.Null(hasil.NewPaymentDueAt);
        AssertTidakBerubah(perpanjangan);
        Assert.Empty(Riwayat(perpanjangan.Id));
        Assert.Equal(MembershipStatus.Active, _h.Baca(aktif.Id).MembershipStatus);
        var upgradeBaca = _h.Baca(upgrade.Id);
        Assert.Equal(MembershipStatus.PendingPayment, upgradeBaca.MembershipStatus);
        Assert.Equal(upgrade.RowVersion, upgradeBaca.RowVersion);
        Assert.Empty(Riwayat(upgrade.Id));
        Assert.Empty(_h.PortTagihan.PembatalanDiminta);
        Assert.Contains(perekam.Baris, x => x.Contains("FeePaymentReversalNeedsReview", StringComparison.Ordinal)
            && x.Contains(perpanjangan.Id.ToString()) && x.Contains("DSN-CRM-05"));
    }

    // ---------------------------------------------------------------- index satu Aktif per pasien

    /// <summary>
    /// Harness SQLite melepas index unik tersaring; uji ini memasangnya kembali dengan SQL yang sama dengan
    /// PostgreSQL, sehingga urutan simpan (Gold turun dulu, Silver pulih sesudahnya) benar-benar diuji. ID dibuat
    /// tetap dengan Silver lebih kecil dari Gold: EF mengurutkan UPDATE satu tabel menurut kunci, jadi tanpa simpan
    /// antara, Silver menjadi Aktif lebih dulu dan index menolak.
    /// </summary>
    [Fact]
    public async Task Index_satu_Aktif_per_pasien_tidak_bentrok_saat_Gold_turun_dan_Silver_pulih()
    {
        PasangIndexUnikPerStatus();
        var (silver, gold, charge) = Upgrade(akhirSilver: Tgl(2027, 4, 30),
            idSilver: Guid.Parse("00000000-0000-0000-0000-000000000001"),
            idGold: Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"));

        // Kontrol: index benar-benar aktif.
        using (var k = _h.Konteks())
        {
            k.Set<MstPatientMembership>().Single(x => x.Id == silver.Id).MembershipStatus = MembershipStatus.Active;
            Assert.ThrowsAny<DbUpdateException>(() => k.SaveChanges());
        }

        MembershipFeeReversalResult hasil;
        using (var k = _h.Konteks())
            hasil = await _h.FeeLink(k).ApplyFeePaymentReversedAsync(Kabar(gold.Id, charge, Guid.NewGuid()), Aktor);

        Assert.Equal(MembershipFeeReversalOutcome.RevertedAndRestored, hasil.Outcome);
        Assert.Equal(MembershipStatus.Active, _h.Baca(silver.Id).MembershipStatus);
        Assert.Equal(MembershipStatus.PendingPayment, _h.Baca(gold.Id).MembershipStatus);
    }

    // ---------------------------------------------------------------- pembantu

    private (MstPatientMembership Membership, Guid ChargeId) Dibayar(
        Guid tier,
        MembershipStatus status,
        DateTime? mulai,
        DateTime? akhir,
        MembershipRegistrationType jenis,
        Guid? sebelumnya = null,
        bool masihLunas = false,
        Guid? id = null)
    {
        var m = _h.TambahMembership(_pasien, tier, status, mulai, akhir, jenis, id);
        var charge = _h.PortTagihan.EnsureChargeAsync(
            new MembershipFeeChargeRequest(m.Id, _pasien, m.MemberNumber, 2_400_000m, Wib(2026, 11, 30), Aktor),
            CancellationToken.None).GetAwaiter().GetResult().ChargeId;
        if (masihLunas)
        {
            _h.PortTagihan.TerimaDana(m.Id, 2_400_000m);
        }

        DateTimeOffset? aktif = mulai.HasValue ? new DateTimeOffset(mulai.Value, TimeSpan.FromHours(7)).AddHours(10) : null;
        Ubah(m.Id, x =>
        {
            x.FeeChargeReferenceId = charge;
            x.FeeAmountSnapshot = 2_400_000m;
            x.PaymentDueAt = Wib(2026, 11, 30);
            x.PreviousPatientMembershipId = sebelumnya;
            x.ActivatedAt = status == MembershipStatus.Active ? aktif : null;
        });
        return (_h.Baca(m.Id), charge);
    }

    // Silver Aktif s.d. akhirSilver ditutup (Upgraded) oleh upgrade Gold yang lunas 2 Des 2026.
    private (MstPatientMembership Silver, MstPatientMembership Gold, Guid ChargeId) Upgrade(
        DateTime akhirSilver, Guid? rujukanUpgraded = null, Guid? idSilver = null, Guid? idGold = null)
    {
        var silver = _h.TambahMembership(_pasien, _silver, MembershipStatus.Upgraded, Tgl(2026, 5, 1), akhirSilver, id: idSilver);
        var (gold, charge) = Dibayar(_gold, MembershipStatus.Active, Tgl(2026, 12, 2), Tgl(2027, 12, 1),
            MembershipRegistrationType.Upgrade, sebelumnya: silver.Id, id: idGold);
        TambahRiwayat(silver.Id, "ACTIVATED", MembershipStatus.PendingPayment, MembershipStatus.Active, null, Wib(2026, 5, 1, 9, 0));
        TambahRiwayat(silver.Id, "UPGRADED", MembershipStatus.Active, MembershipStatus.Upgraded, rujukanUpgraded ?? gold.Id, Wib(2026, 12, 2, 10, 0));
        return (silver, gold, charge);
    }

    private static MembershipFeeReversalNotice Kabar(
        Guid membershipId,
        Guid chargeId,
        Guid tender,
        DateTimeOffset? dibalikPada = null,
        string? kwitansi = Kwitansi) =>
        new(membershipId, chargeId, tender, Guid.NewGuid(), kwitansi, dibalikPada ?? Wib(2026, 12, 4, 14, 0));

    private void Ubah(Guid membershipId, Action<MstPatientMembership> ubah)
    {
        using var k = _h.Konteks();
        ubah(k.Set<MstPatientMembership>().Single(x => x.Id == membershipId));
        k.SaveChanges();
    }

    private void TambahRiwayat(Guid membershipId, string aksi, MembershipStatus dari, MembershipStatus ke, Guid? rujukan, DateTimeOffset pada)
    {
        using var k = _h.Konteks();
        k.Set<PatMembershipStatusHistory>().Add(new PatMembershipStatusHistory
        {
            Id = Guid.NewGuid(), PatientMembershipId = membershipId, FromStatus = dari, ToStatus = ke, ActionCode = aksi,
            Source = MembershipChangeSource.Billing, ReferenceId = rujukan, OccurredAt = pada, CreateDateTime = pada.UtcDateTime
        });
        k.SaveChanges();
    }

    private void JadikanProyeksi(Guid membershipId, Guid tier)
    {
        using var k = _h.Konteks();
        var p = k.Set<MstPatient>().Single(x => x.Id == _pasien);
        p.IsMember = true;
        p.DefaultMembershipTierId = tier;
        p.ActivePatientMembershipId = membershipId;
        k.SaveChanges();
    }

    private void PasangIndexUnikPerStatus()
    {
        using var k = _h.Konteks();
        foreach (var (nama, status) in new[] { ("Aktif", 1), ("Menunggu", 7), ("Terjadwal", 8) })
        {
            k.Database.ExecuteSqlRaw(
                $"CREATE UNIQUE INDEX \"UX_Uji_{nama}\" ON \"MstPatientMembership\" (\"PatientId\") WHERE \"MembershipStatus\" = {status} AND \"IsDelete\" = 0;");
        }
    }

    private List<PatMembershipStatusHistory> Riwayat(Guid membershipId)
    {
        using var k = _h.Konteks();
        return k.Set<PatMembershipStatusHistory>().AsNoTracking().Where(x => x.PatientMembershipId == membershipId).ToList();
    }

    private MstPatient Pasien()
    {
        using var k = _h.Konteks();
        return k.Set<MstPatient>().AsNoTracking().Single(x => x.Id == _pasien);
    }

    private void AssertTidakBerubah(MstPatientMembership sebelum)
    {
        var baca = _h.Baca(sebelum.Id);
        Assert.Equal(sebelum.MembershipStatus, baca.MembershipStatus);
        Assert.Equal(sebelum.RowVersion, baca.RowVersion);
        Assert.Equal(sebelum.PaymentDueAt, baca.PaymentDueAt);
        Assert.Equal(sebelum.PeriodStartDate, baca.PeriodStartDate);
        Assert.DoesNotContain(Riwayat(sebelum.Id), x => x.ActionCode is "FEE_PAYMENT_REVERSED" or "UPGRADE_REVERTED");
    }

    /// <summary>Menyimpan setiap baris log (teks yang sama dengan yang ditulis LoggerService ke sink).</summary>
    private sealed class LoggerPerekam : ILogger<LoggerService>
    {
        public List<string> Baris { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Baris.Add(formatter(state, exception));
    }
}

using System.Security.Claims;
using System.Text.Json;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Enums;
using QuilvianSystemBackend.Areas.Administrator.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Controllers;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Enums;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Tests.PatientManagement.Infrastructure;

namespace QuilvianSystemBackend.Tests.PatientManagement;

/// <summary>
/// crm-membership <c>BE-CRM-031</c>: Rekap Iuran Membership. Kueri rekap menggabungkan membership CRM dengan
/// baris tagihan dari implementasi Billing sungguhan (<see cref="BillingMembershipFeeService"/>) dalam satu
/// kueri SQLite di memori. Keadaan tagihan, settlement, tender, dan alokasi ditulis langsung sebagai data awal.
/// Jam dibekukan 4 Des 2026 09.00 WIB, jadi bulan bawaan = Desember 2026.
/// </summary>
public sealed class PatientMembershipFeeRecapServiceTests : IDisposable
{
    private static readonly DateTimeOffset Sekarang = new(2026, 12, 4, 9, 0, 0, TimeSpan.FromHours(7));
    private static readonly Guid Aktor = Guid.Parse("55555555-5555-5555-5555-555555555555");
    private const string Nik = "3171999988887777";
    private const string Telp = "081299998888";
    private const string Alamat = "Jl. Uji Rahasia No. 9";

    private readonly DbTagihanSqlite _db = new();
    private readonly LoggerPerekam _log = new();
    private readonly Dictionary<string, string?> _konfigurasi = new();
    private readonly Guid _tierGold;
    private readonly Guid _tierSilver;
    private readonly Guid _metodeTransfer;
    private readonly Guid _metodeTunai;

    public PatientMembershipFeeRecapServiceTests()
    {
        _tierGold = TambahTier("Gold", MembershipTierType.Gold);
        _tierSilver = TambahTier("Silver", MembershipTierType.Silver);
        _metodeTransfer = TambahMetode("Transfer Mandiri");
        _metodeTunai = TambahMetode("Tunai");
    }

    public void Dispose() => _db.Dispose();

    // ---------------------------------------------------------------- AT-38, AT-39 (VAL-23)

    [Fact]
    public async Task AT38_bawaan_hanya_jenis_Baru_dan_All_tiga_jenis_tanpa_data_lama()
    {
        var baru = Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(2));
        var perpanjangan = Tambah(MembershipRegistrationType.Renewal, MembershipStatus.PendingPayment, Des(2));
        var upgrade = Tambah(MembershipRegistrationType.Upgrade, MembershipStatus.PendingPayment, Des(2));
        var lama = Tambah(MembershipRegistrationType.LegacyImport, MembershipStatus.Active, Des(2));
        Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(2), dihapus: true);

        await using var k = _db.Konteks();

        var bawaan = await Rekap(k, new PatientMembershipFeeRecapQuery());
        Assert.Equal([baru], bawaan.Items.Select(x => x.MembershipId));

        var semua = await Rekap(k, new PatientMembershipFeeRecapQuery { RegistrationType = "All" });
        Assert.Equal(
            new[] { baru, perpanjangan, upgrade }.OrderBy(x => x),
            semua.Items.Select(x => x.MembershipId).OrderBy(x => x));
        Assert.DoesNotContain(lama, semua.Items.Select(x => x.MembershipId));
        Assert.Equal(3, semua.Totals.RowCount);

        var hanyaUpgrade = await Rekap(k, new PatientMembershipFeeRecapQuery { RegistrationType = "upgrade" });
        Assert.Equal([upgrade], hanyaUpgrade.Items.Select(x => x.MembershipId));
        Assert.Equal("Upgrade", hanyaUpgrade.Items[0].RegistrationTypeName);
    }

    [Theory]
    [InlineData("LegacyImport")]
    [InlineData("4")]
    [InlineData("1")]
    [InlineData("Baru")]
    public async Task AT39_VAL23_jenis_selain_Baru_Perpanjangan_Upgrade_All_ditolak_400(string jenis)
    {
        await using var k = _db.Konteks();
        var hasil = await Service(k).GetRecapAsync(new PatientMembershipFeeRecapQuery { RegistrationType = jenis });

        Assert.Equal(StatusCodes.Status400BadRequest, hasil.StatusCode);
        Assert.Equal("Jenis pendaftaran tidak dikenal. Pilih Baru, Perpanjangan, Upgrade, atau Semua.", hasil.Message);
        Assert.Null(hasil.Data);
    }

    // ---------------------------------------------------------------- VAL-24, VAL-26, filter tidak sah

    [Fact]
    public async Task VAL24_tanggal_awal_setelah_tanggal_akhir_ditolak_dan_tanggal_sama_diterima()
    {
        await using var k = _db.Konteks();
        var service = Service(k);

        var tolak = await service.GetRecapAsync(new PatientMembershipFeeRecapQuery
        {
            StartDate = new DateTime(2026, 12, 2), EndDate = new DateTime(2026, 12, 1)
        });
        Assert.Equal(StatusCodes.Status400BadRequest, tolak.StatusCode);
        Assert.Equal("Tanggal awal harus sebelum atau sama dengan tanggal akhir.", tolak.Message);

        var sama = await service.GetRecapAsync(new PatientMembershipFeeRecapQuery
        {
            StartDate = new DateTime(2026, 12, 1), EndDate = new DateTime(2026, 12, 1)
        });
        Assert.True(sama.IsSuccess);
    }

    [Theory]
    [InlineData("ab", false)]
    [InlineData("  ab  ", false)]
    [InlineData("abc", true)]
    [InlineData("", true)]
    public async Task VAL26_kata_kunci_kurang_dari_3_karakter_ditolak(string kataKunci, bool diterima)
    {
        await using var k = _db.Konteks();
        var hasil = await Service(k).GetRecapAsync(new PatientMembershipFeeRecapQuery { Search = kataKunci });

        Assert.Equal(diterima, hasil.IsSuccess);
        if (!diterima)
        {
            Assert.Equal("Ketik minimal 3 karakter nomor membership, nomor tagihan, No. RM, atau nama pasien.", hasil.Message);
        }
    }

    [Fact]
    public async Task VAL26_kata_kunci_lebih_dari_100_karakter_ditolak()
    {
        await using var k = _db.Konteks();
        var service = Service(k);

        Assert.True((await service.GetRecapAsync(new PatientMembershipFeeRecapQuery { Search = new string('a', 100) })).IsSuccess);
        Assert.Equal(
            StatusCodes.Status400BadRequest,
            (await service.GetRecapAsync(new PatientMembershipFeeRecapQuery { Search = new string('a', 101) })).StatusCode);
    }

    [Fact]
    public async Task Status_bayar_tanda_dan_dasar_tanggal_tidak_dikenal_ditolak_400()
    {
        await using var k = _db.Konteks();
        var service = Service(k);

        Assert.Equal(400, (await service.GetRecapAsync(new PatientMembershipFeeRecapQuery { PaymentStatus = "LUNAS" })).StatusCode);
        Assert.Equal(400, (await service.GetRecapAsync(new PatientMembershipFeeRecapQuery { Flag = "Semua" })).StatusCode);
        Assert.Equal(400, (await service.GetRecapAsync(new PatientMembershipFeeRecapQuery { Flag = "2" })).StatusCode);
        Assert.Equal(400, (await service.GetRecapAsync(new PatientMembershipFeeRecapQuery { DateBasis = "Settled" })).StatusCode);

        // Kontrol: nilai sah tidak peka huruf besar/kecil.
        Assert.True((await service.GetRecapAsync(new PatientMembershipFeeRecapQuery { PaymentStatus = "no_charge", Flag = "refundpending", DateBasis = "paid" })).IsSuccess);
    }

    // ---------------------------------------------------------------- AT-42, AT-43 (dasar tanggal)

    [Fact]
    public async Task AT42_daftar_November_lunas_Desember_masuk_bulan_sesuai_dasar_tanggal()
    {
        var m = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, new DateTime(2026, 11, 30), aktifPada: Wib(2, 10));
        Tagih(m, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(2, 10));
        var belumLunas = Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(3));
        Tagih(belumLunas, 2_400_000m, 1_000_000m, BillingMembershipFeeChargeStatuses.PartiallyPaid);

        await using var k = _db.Konteks();

        var daftarNov = await Rekap(k, Q(new DateTime(2026, 11, 1), new DateTime(2026, 11, 30)));
        Assert.Equal([m], daftarNov.Items.Select(x => x.MembershipId));

        var daftarDes = await Rekap(k, Q(Des(1), Des(31)));
        Assert.Equal([belumLunas], daftarDes.Items.Select(x => x.MembershipId));

        var lunasDes = await Rekap(k, Q(Des(1), Des(31), "Paid"));
        var baris = Assert.Single(lunasDes.Items);
        Assert.Equal(m, baris.MembershipId);
        Assert.Equal(Wib(2, 10), baris.PaidAt);
        Assert.Equal(new DateTime(2026, 11, 30), baris.RegistrationDate);

        var lunasNov = await Rekap(k, Q(new DateTime(2026, 11, 1), new DateTime(2026, 11, 30), "Paid"));
        Assert.Empty(lunasNov.Items);
    }

    [Fact]
    public async Task AT43_lunas_1_Des_23_30_WIB_masuk_filter_1_Des_bukan_2_Des()
    {
        var m = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, Des(1), aktifPada: Wib(1, 23, 30));
        Tagih(m, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(1, 23, 30));
        // Kontrol batas bawah: 30 Nov 23.59 WIB (= 30 Nov 16.59 UTC) tidak masuk 1 Des.
        var kemarin = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, new DateTime(2026, 11, 30), aktifPada: Wib(1, 0));
        Tagih(kemarin, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid,
            lunasPada: new DateTimeOffset(2026, 11, 30, 23, 59, 0, TimeSpan.FromHours(7)));
        // Kontrol batas atas: 2 Des 00.00 WIB tepat tidak masuk 1 Des.
        var tengahMalam = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, Des(1), aktifPada: Wib(2, 0));
        Tagih(tengahMalam, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(2, 0));

        await using var k = _db.Konteks();

        var satuDes = await Rekap(k, Q(Des(1), Des(1), "Paid"));
        Assert.Equal([m], satuDes.Items.Select(x => x.MembershipId));

        var duaDes = await Rekap(k, Q(Des(2), Des(2), "Paid"));
        Assert.Equal([tengahMalam], duaDes.Items.Select(x => x.MembershipId));
    }

    [Fact]
    public async Task Tanggal_kosong_memakai_bulan_berjalan_WIB()
    {
        var desember = Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(31));
        Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, new DateTime(2026, 11, 30));
        Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, new DateTime(2027, 1, 1));

        await using var k = _db.Konteks();
        var hasil = await Rekap(k, new PatientMembershipFeeRecapQuery());

        Assert.Equal([desember], hasil.Items.Select(x => x.MembershipId));

        var metadata = await Service(k).GetMetadataAsync();
        Assert.Equal(Des(1), metadata.DefaultFilter.StartDate);
        Assert.Equal(Des(31), metadata.DefaultFilter.EndDate);
    }

    // ---------------------------------------------------------------- AT-44 s.d. AT-46 (tanda DC-16)

    [Fact]
    public async Task AT44_lunas_tetapi_membership_menunggu_bertanda_tidak_sesuai_a()
    {
        var menunggu = Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(2));
        Tagih(menunggu, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(2, 10));
        var batalTakBayar = Tambah(MembershipRegistrationType.New, MembershipStatus.Cancelled, Des(2), kategori: MembershipCancellationCategory.Unpaid);
        Tagih(batalTakBayar, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(3, 10));

        await using var k = _db.Konteks();
        var hasil = (await Rekap(k, Q(Des(1), Des(31)))).Items.ToDictionary(x => x.MembershipId);

        foreach (var id in new[] { menunggu, batalTakBayar })
        {
            Assert.True(hasil[id].IsMismatch);
            Assert.Equal("Lunas tetapi membership belum aktif", hasil[id].MismatchReason);
        }
    }

    [Fact]
    public async Task AT45_membership_berjalan_dengan_iuran_tidak_lunas_bertanda_tidak_sesuai_b()
    {
        var aktifSebagian = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, Des(2), aktifPada: Wib(2, 10));
        Tagih(aktifSebagian, 2_400_000m, 1_000_000m, BillingMembershipFeeChargeStatuses.PartiallyPaid);
        var aktifTanpaTagihan = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, Des(2), aktifPada: Wib(2, 10));
        var terjadwalBelumBayar = Tambah(MembershipRegistrationType.Renewal, MembershipStatus.Scheduled, Des(2));
        Tagih(terjadwalBelumBayar, 2_400_000m, 0m, BillingMembershipFeeChargeStatuses.Unpaid);
        // Kontrol: Aktif dan lunas, Menunggu dan belum dibayar.
        var aktifLunas = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, Des(2), aktifPada: Wib(2, 10));
        Tagih(aktifLunas, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(2, 10));
        var menungguBelumBayar = Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(2));
        Tagih(menungguBelumBayar, 2_400_000m, 0m, BillingMembershipFeeChargeStatuses.Unpaid);

        await using var k = _db.Konteks();
        var hasil = (await Rekap(k, Q(Des(1), Des(31), registrationType: "All"))).Items.ToDictionary(x => x.MembershipId);

        foreach (var id in new[] { aktifSebagian, aktifTanpaTagihan, terjadwalBelumBayar })
        {
            Assert.True(hasil[id].IsMismatch);
            Assert.Equal("Membership berjalan tetapi iuran tidak lunas", hasil[id].MismatchReason);
        }

        foreach (var id in new[] { aktifLunas, menungguBelumBayar })
        {
            Assert.False(hasil[id].IsMismatch);
            Assert.Null(hasil[id].MismatchReason);
        }

        Assert.Equal("NO_CHARGE", hasil[aktifTanpaTagihan].PaymentStatus);
        Assert.Equal("Belum Ada Tagihan", hasil[aktifTanpaTagihan].PaymentStatusName);
        Assert.Null(hasil[aktifTanpaTagihan].ChargeId);
    }

    [Fact]
    public async Task AT46_lunas_lalu_kedaluwarsa_diupgrade_atau_batal_permintaan_pasien_saat_aktif_tidak_bertanda()
    {
        var kedaluwarsa = Tambah(MembershipRegistrationType.New, MembershipStatus.Expired, Des(1), aktifPada: Wib(1, 10));
        Tagih(kedaluwarsa, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(1, 10));
        var diupgrade = Tambah(MembershipRegistrationType.New, MembershipStatus.Upgraded, Des(1), aktifPada: Wib(1, 10));
        Tagih(diupgrade, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(1, 10));
        var batalPasien = Tambah(MembershipRegistrationType.New, MembershipStatus.Cancelled, Des(1),
            kategori: MembershipCancellationCategory.PatientRequest, aktifPada: Wib(2, 10));
        Tagih(batalPasien, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(2, 10));

        await using var k = _db.Konteks();
        var hasil = (await Rekap(k, Q(Des(1), Des(31)))).Items.ToDictionary(x => x.MembershipId);

        foreach (var id in new[] { kedaluwarsa, diupgrade, batalPasien })
        {
            Assert.False(hasil[id].IsMismatch);
            Assert.False(hasil[id].IsRefundPending);
            Assert.Equal(0m, hasil[id].RefundPendingAmount);
        }

        Assert.Equal("Permintaan pasien", hasil[batalPasien].CancellationCategoryName);
        Assert.Null(hasil[kedaluwarsa].CancellationCategoryName);
    }

    [Fact]
    public async Task Perlu_refund_hanya_batal_belum_pernah_aktif_atau_salah_input_dengan_dana_bersih()
    {
        // Contoh desain: Gold dibayar Rp 1.000.000, batal sebelum aktif.
        var batalSebelumAktif = Tambah(MembershipRegistrationType.New, MembershipStatus.Cancelled, Des(1),
            kategori: MembershipCancellationCategory.PatientRequest);
        Tagih(batalSebelumAktif, 2_400_000m, 1_000_000m, BillingMembershipFeeChargeStatuses.Cancelled, batalPada: Wib(3, 9));
        // Terjadwal yang dibatalkan upgrade: belum pernah aktif.
        var digantikanUpgrade = Tambah(MembershipRegistrationType.Renewal, MembershipStatus.Cancelled, Des(1),
            kategori: MembershipCancellationCategory.SupersededByUpgrade);
        Tagih(digantikanUpgrade, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(1, 10));
        // Salah input walau sempat aktif.
        var salahInput = Tambah(MembershipRegistrationType.New, MembershipStatus.Cancelled, Des(1),
            kategori: MembershipCancellationCategory.InputError, aktifPada: Wib(1, 11));
        Tagih(salahInput, 1_200_000m, 1_200_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(1, 11));
        // Kontrol: batal belum aktif tanpa dana, dan batal tanpa tagihan.
        var batalTanpaDana = Tambah(MembershipRegistrationType.New, MembershipStatus.Cancelled, Des(1),
            kategori: MembershipCancellationCategory.Unpaid);
        Tagih(batalTanpaDana, 2_400_000m, 0m, BillingMembershipFeeChargeStatuses.Cancelled, batalPada: Wib(3, 9));
        var batalTanpaTagihan = Tambah(MembershipRegistrationType.New, MembershipStatus.Cancelled, Des(1),
            kategori: MembershipCancellationCategory.InputError);

        await using var k = _db.Konteks();
        var halaman = await Rekap(k, Q(Des(1), Des(31), registrationType: "All"));
        var hasil = halaman.Items.ToDictionary(x => x.MembershipId);

        Assert.True(hasil[batalSebelumAktif].IsRefundPending);
        Assert.Equal(1_000_000m, hasil[batalSebelumAktif].RefundPendingAmount);
        Assert.Equal(0m, hasil[batalSebelumAktif].OutstandingAmount);
        Assert.Equal("Dibatalkan", hasil[batalSebelumAktif].PaymentStatusName);
        Assert.True(hasil[digantikanUpgrade].IsRefundPending);
        Assert.Equal(2_400_000m, hasil[digantikanUpgrade].RefundPendingAmount);
        Assert.True(hasil[salahInput].IsRefundPending);
        Assert.Equal(1_200_000m, hasil[salahInput].RefundPendingAmount);
        Assert.False(hasil[batalTanpaDana].IsRefundPending);
        Assert.False(hasil[batalTanpaTagihan].IsRefundPending);

        Assert.Equal(3, halaman.Totals.RefundPendingCount);
        Assert.Equal(4_600_000m, halaman.Totals.TotalRefundPendingAmount);
    }

    // ---------------------------------------------------------------- saringan tanda, status, total, paging

    [Fact]
    public async Task Saringan_tanda_dan_total_atas_seluruh_baris_yang_cocok_bukan_satu_halaman()
    {
        var perluRefund = Tambah(MembershipRegistrationType.New, MembershipStatus.Cancelled, Des(1), kategori: MembershipCancellationCategory.PatientRequest);
        Tagih(perluRefund, 2_400_000m, 1_000_000m, BillingMembershipFeeChargeStatuses.Cancelled, batalPada: Wib(3, 9));
        var tidakSesuai = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, Des(2), aktifPada: Wib(2, 10));
        var dibalik = TagihDibalik(tidakSesuai);
        var lunas = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, Des(3), aktifPada: Wib(3, 10));
        Tagih(lunas, 1_200_000m, 1_200_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(3, 10));
        var tanpaTagihan = Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(4), iuran: 600_000m);

        await using var k = _db.Konteks();

        var satuHalaman = await Rekap(k, Q(Des(1), Des(31), pageSize: 1));
        Assert.Single(satuHalaman.Items);
        Assert.Equal(4, satuHalaman.TotalData);
        Assert.Equal(4, satuHalaman.TotalPage);
        Assert.Equal(4, satuHalaman.Totals.RowCount);
        Assert.Equal(2_400_000m + 2_400_000m + 1_200_000m + 600_000m, satuHalaman.Totals.TotalFeeAmount);
        Assert.Equal(1_000_000m + 0m + 1_200_000m + 0m, satuHalaman.Totals.TotalPaidAmount);
        Assert.Equal(0m + 2_400_000m + 0m + 600_000m, satuHalaman.Totals.TotalOutstandingAmount);
        Assert.Equal(1, satuHalaman.Totals.RefundPendingCount);

        Assert.Equal([perluRefund], (await Rekap(k, Q(Des(1), Des(31), flag: "RefundPending"))).Items.Select(x => x.MembershipId));
        Assert.Equal([tidakSesuai], (await Rekap(k, Q(Des(1), Des(31), flag: "Mismatch"))).Items.Select(x => x.MembershipId));

        var reversed = await Rekap(k, Q(Des(1), Des(31), flag: "Reversed"));
        var barisDibalik = Assert.Single(reversed.Items);
        Assert.Equal(tidakSesuai, barisDibalik.MembershipId);
        Assert.True(barisDibalik.HasReversal);
        Assert.Equal(dibalik, barisDibalik.ChargeId);
        Assert.Equal(1, reversed.Totals.RowCount);

        Assert.Equal([tanpaTagihan], (await Rekap(k, Q(Des(1), Des(31), paymentStatus: "NO_CHARGE"))).Items.Select(x => x.MembershipId));
        Assert.Equal([lunas], (await Rekap(k, Q(Des(1), Des(31), paymentStatus: "PAID"))).Items.Select(x => x.MembershipId));
        var aktif = await Rekap(k, U(Q(Des(1), Des(31)), q => { q.MembershipStatus = MembershipStatus.Active; }));
        Assert.Equal(new[] { tidakSesuai, lunas }.OrderBy(x => x), aktif.Items.Select(x => x.MembershipId).OrderBy(x => x));
    }

    [Fact]
    public async Task Saringan_tingkat_pencarian_dan_urutan()
    {
        var gold = Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(1), nama: "Sari Wulandari", iuran: 2_400_000m);
        var silver = Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(2), nama: "Budi Santoso", tier: _tierSilver, iuran: 1_200_000m);
        var chargeSilver = Tagih(silver, 1_200_000m, 0m, BillingMembershipFeeChargeStatuses.Unpaid);

        await using var k = _db.Konteks();

        var hanyaSilver = await Rekap(k, U(Q(Des(1), Des(31)), q => { q.MembershipTierId = _tierSilver; }));
        Assert.Equal([silver], hanyaSilver.Items.Select(x => x.MembershipId));
        Assert.Equal("Silver", hanyaSilver.Items[0].TierName);

        Assert.Equal([gold], (await Rekap(k, U(Q(Des(1), Des(31)), q => { q.Search = "wulan"; }))).Items.Select(x => x.MembershipId));
        string nomorTagihan;
        string rm;
        string nomorMember;
        await using (var baca = _db.Konteks())
        {
            nomorTagihan = baca.BilMembershipFeeCharges.Single(x => x.Id == chargeSilver).ChargeNumber;
            var m = baca.Set<MstPatientMembership>().Include(x => x.Patient).Single(x => x.Id == silver);
            rm = m.Patient!.MedicalRecordNumber;
            nomorMember = m.MemberNumber;
        }

        foreach (var kunci in new[] { nomorTagihan, rm, nomorMember.ToLowerInvariant() })
        {
            Assert.Equal([silver], (await Rekap(k, U(Q(Des(1), Des(31)), q => { q.Search = kunci; }))).Items.Select(x => x.MembershipId));
        }

        // Kontrol: NIK dan No. Telp bukan kunci pencarian rekap.
        Assert.Empty((await Rekap(k, U(Q(Des(1), Des(31)), q => { q.Search = Nik; }))).Items);

        var nominalNaik = await Rekap(k, U(Q(Des(1), Des(31)), q => { q.SortBy = "feeAmount"; q.SortDirection = "asc"; }));
        Assert.Equal([silver, gold], nominalNaik.Items.Select(x => x.MembershipId));
        var bawaan = await Rekap(k, Q(Des(1), Des(31)));
        Assert.Equal([silver, gold], bawaan.Items.Select(x => x.MembershipId));
        var daftarNaik = await Rekap(k, U(Q(Des(1), Des(31)), q => { q.SortDirection = "asc"; }));
        Assert.Equal([gold, silver], daftarNaik.Items.Select(x => x.MembershipId));
    }

    [Fact]
    public async Task Nominal_baris_tanpa_tagihan_memakai_iuran_dan_batas_bayar_membership()
    {
        var batasBayar = Wib(8, 9);
        var m = Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(1), iuran: 600_000m, batasBayar: batasBayar);

        await using var k = _db.Konteks();
        var baris = Assert.Single((await Rekap(k, Q(Des(1), Des(31)))).Items);

        Assert.Equal(m, baris.MembershipId);
        Assert.Equal(600_000m, baris.FeeAmount);
        Assert.Equal(0m, baris.PaidAmount);
        Assert.Equal(600_000m, baris.OutstandingAmount);
        Assert.Equal(batasBayar, baris.PaymentDueAt);
        Assert.Null(baris.ChargeNumber);
        Assert.Equal("Menunggu Pembayaran", baris.MembershipStatusName);
    }

    // ---------------------------------------------------------------- AT-40, AT-41, AT-64 (rincian, pembalikan)

    [Fact]
    public async Task AT40_AT41_satu_baris_rekap_dua_pembayaran_satu_dibalik_dan_sudah_dibayar_sama_dengan_kasir()
    {
        var m = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, Des(1), aktifPada: Wib(2, 10));
        var charge = Tagih(m, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(2, 10));
        var transfer = TambahSettlementDanTender(charge, _metodeTransfer, 2_400_000m, BillingTenderStatuses.Reversed, Wib(1, 10), "KW-0101");
        var asal = TambahAlokasi(charge, transfer.SettlementId, 2_400_000m, Wib(1, 10), null);
        TambahAlokasi(charge, transfer.SettlementId, 2_400_000m, Wib(1, 15), asal);
        var tunai = TambahSettlementDanTender(charge, _metodeTunai, 2_400_000m, BillingTenderStatuses.Succeeded, Wib(2, 10), "KW-0102");
        TambahAlokasi(charge, tunai.SettlementId, 2_400_000m, Wib(2, 10), null);

        await using var k = _db.Konteks();
        var service = Service(k);

        var rekap = await Rekap(k, Q(Des(1), Des(31)));
        var baris = Assert.Single(rekap.Items);
        Assert.True(baris.HasReversal);
        Assert.False(baris.IsMismatch);

        var ringkasanKasir = (await Billing(k).GetSummariesAsync([charge], CancellationToken.None))[charge];
        Assert.Equal(ringkasanKasir.PaidAmount, baris.PaidAmount);
        Assert.Equal(2_400_000m, baris.PaidAmount);

        var rincian = await service.GetPaymentsAsync(m);
        Assert.NotNull(rincian);
        Assert.Equal(2, rincian.Count);
        var b = Assert.Single(rincian, x => x.Status == "REVERSED");
        Assert.Equal("Dibalik", b.StatusName);
        Assert.Equal(Wib(1, 15), b.ReversedAt);
        Assert.Equal("Transfer Mandiri", b.PaymentMethodName);
        var berhasil = Assert.Single(rincian, x => x.Status == "SUCCEEDED");
        Assert.Equal("Berhasil", berhasil.StatusName);
        Assert.Equal("KW-0102", berhasil.KwitansiNumber);
        Assert.Null(berhasil.ReversedAt);
    }

    [Fact]
    public async Task AT64_tender_dibalik_tanpa_kabar_ke_CRM_bertanda_tidak_sesuai_b_dan_dibalik_tanpa_mengubah_data()
    {
        var m = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, Des(2), aktifPada: Wib(2, 10));
        TagihDibalik(m);

        var sebelum = await JejakData();
        await using (var k = _db.Konteks())
        {
            var service = Service(k);
            var baris = Assert.Single((await Rekap(k, Q(Des(1), Des(31)))).Items);
            Assert.True(baris.IsMismatch);
            Assert.Equal("Membership berjalan tetapi iuran tidak lunas", baris.MismatchReason);
            Assert.True(baris.HasReversal);

            await service.GetMetadataAsync();
            await service.GetPaymentsAsync(m);
            // INV-15: rekap tidak melacak maupun menulis entitas.
            Assert.Empty(k.ChangeTracker.Entries());
        }

        Assert.Equal(sebelum, await JejakData());
    }

    // ---------------------------------------------------------------- rincian pembayaran: 404 dan daftar kosong

    [Fact]
    public async Task Rincian_pembayaran_data_lama_terhapus_atau_tidak_dikenal_null_dan_tanpa_tagihan_kosong()
    {
        var lama = Tambah(MembershipRegistrationType.LegacyImport, MembershipStatus.Active, Des(1));
        Tagih(lama, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(1, 10));
        var terhapus = Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(1), dihapus: true);
        var tanpaTagihan = Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(1));
        var belumDibayar = Tambah(MembershipRegistrationType.Renewal, MembershipStatus.PendingPayment, Des(1));
        Tagih(belumDibayar, 2_400_000m, 0m, BillingMembershipFeeChargeStatuses.Unpaid);

        await using var k = _db.Konteks();
        var service = Service(k);

        Assert.Null(await service.GetPaymentsAsync(lama));
        Assert.Null(await service.GetPaymentsAsync(terhapus));
        Assert.Null(await service.GetPaymentsAsync(Guid.NewGuid()));
        Assert.Empty((await service.GetPaymentsAsync(tanpaTagihan))!);
        Assert.Empty((await service.GetPaymentsAsync(belumDibayar))!);
    }

    // ---------------------------------------------------------------- AT-56, AT-66 (data yang tidak boleh keluar)

    [Fact]
    public async Task AT56_AT66_respons_tanpa_NIK_telepon_alamat_dan_tanpa_data_kasir()
    {
        var m = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, Des(1), aktifPada: Wib(1, 10));
        var charge = Tagih(m, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(1, 10));
        TambahSettlementDanTender(charge, _metodeTransfer, 2_400_000m, BillingTenderStatuses.Succeeded, Wib(1, 10), "KW-0201",
            catatanKasir: "CATATAN-KASIR-RAHASIA", referensiPenyedia: "REF-PENYEDIA-9876543210");

        await using var k = _db.Konteks();
        var service = Service(k);

        var jsonRekap = JsonSerializer.Serialize(await Rekap(k, Q(Des(1), Des(31))));
        var jsonRincian = JsonSerializer.Serialize(await service.GetPaymentsAsync(m));

        foreach (var rahasia in new[] { Nik, Telp, Alamat })
        {
            Assert.DoesNotContain(rahasia, jsonRekap);
        }

        foreach (var rahasia in new[] { "CATATAN-KASIR-RAHASIA", "9876543210", Aktor.ToString() })
        {
            Assert.DoesNotContain(rahasia, jsonRincian);
        }

        Assert.Contains("KW-0201", jsonRincian);
        Assert.Equal(
            ["OccurredAt", "PaymentMethodName", "Amount", "KwitansiNumber", "Status", "StatusName", "ReversedAt"],
            typeof(PatientMembershipFeePaymentResponse).GetProperties().Select(x => x.Name));

        // Kontrol: data rahasia itu memang ada di basis data.
        await using var baca = _db.Konteks();
        var pasien = baca.Set<MstPatientMembership>().Include(x => x.Patient).Single(x => x.Id == m).Patient!;
        Assert.Equal(Nik, pasien.IdentityNumber);
        Assert.Equal(Alamat, pasien.Address);
    }

    // ---------------------------------------------------------------- penerjemahan ke PostgreSQL

    [Theory]
    [InlineData("Registration", null, null)]
    [InlineData("Paid", "Mismatch", "NO_CHARGE")]
    [InlineData("Paid", "RefundPending", "PAID")]
    [InlineData("Registration", "Reversed", null)]
    public void Kueri_rekap_dan_total_diterjemahkan_Npgsql_menjadi_satu_SQL(string dasar, string? tanda, string? statusBayar)
    {
        // Tanpa koneksi: ToQueryString hanya menerjemahkan. Membuktikan left join ke kueri port Billing,
        // ekspresi tanda, dan agregat total dapat dijalankan PostgreSQL, bukan dievaluasi di aplikasi.
        using var k = new ApplicationDbContext(
            new DbContextOptionsBuilder<ApplicationDbContext>().UseNpgsql("Host=localhost;Database=tidak_dipakai").Options);
        var service = Service(k);
        Assert.True(service.TryBuildFilter(
            new PatientMembershipFeeRecapQuery
            {
                RegistrationType = "All", DateBasis = dasar, Flag = tanda, PaymentStatus = statusBayar,
                Search = "mbr", MembershipStatus = MembershipStatus.Cancelled, MembershipTierId = _tierGold
            },
            out var filter,
            out var galat), galat);

        var rows = service.BuildQuery(filter);
        var sqlHalaman = PatientMembershipFeeRecapService.ApplySorting(rows, filter).Skip(25).Take(25).ToQueryString();
        var sqlTotal = PatientMembershipFeeRecapService.QueryTotals(rows).ToQueryString();

        foreach (var sql in new[] { sqlHalaman, sqlTotal })
        {
            Assert.Contains("LEFT JOIN", sql);
            Assert.Contains("\"BilMembershipFeeCharge\"", sql);
            Assert.Contains("\"MstPatientMembership\"", sql);
            if (dasar == "Paid")
            {
                // Batas hari WIB dikirim sebagai parameter UTC (instan), bukan dibandingkan di aplikasi.
                Assert.Contains("\"SettledAt\" < @", sql);
            }
        }

        // Tanda "Pembayaran Dibalik" dihitung di SQL (EXISTS atas alokasi pembalik), bukan di aplikasi.
        Assert.Contains("\"ReversesAllocationId\" IS NOT NULL", sqlHalaman);
        Assert.Contains("LIMIT", sqlHalaman);
        // Total menjumlah seluruh baris yang cocok filter: agregat di server dan tanpa LIMIT.
        Assert.Contains("sum(", sqlTotal, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("count(", sqlTotal, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("LIMIT", sqlTotal);
    }

    // ---------------------------------------------------------------- BE-CRM-032: unduh Excel

    [Fact]
    public async Task AT54_isi_berkas_sama_dengan_rekap_dan_satu_audit_tanpa_nama_pasien()
    {
        var lunas = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, new DateTime(2026, 11, 28), nama: "Sari Wulandari", aktifPada: Wib(2, 10));
        Tagih(lunas, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(2, 10));
        var perpanjangan = Tambah(MembershipRegistrationType.Renewal, MembershipStatus.Scheduled, Des(3), nama: "Budi Santoso", tier: _tierSilver);
        Tagih(perpanjangan, 1_200_000m, 1_200_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(5, 23, 30));
        var batal = Tambah(MembershipRegistrationType.Upgrade, MembershipStatus.Cancelled, Des(4), nama: "Rina Kartika",
            kategori: MembershipCancellationCategory.Unpaid);
        Tagih(batal, 2_400_000m, 2_400_000m, BillingMembershipFeeChargeStatuses.Paid, lunasPada: Wib(6, 9));
        // Kontrol: belum lunas tidak ikut dasar Tanggal Lunas.
        var belumLunas = Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(2), nama: "Dodi Pratama");
        Tagih(belumLunas, 2_400_000m, 0m, BillingMembershipFeeChargeStatuses.Unpaid);

        var query = Q(Des(1), Des(31), "Paid", registrationType: "All");
        await using var k = _db.Konteks();
        var rekap = await Rekap(k, query);
        var hasil = await Service(k).ExportAsync(query, Aktor, "Dewi");

        Assert.True(hasil.IsSuccess, hasil.Message);
        var berkas = hasil.Data!;
        Assert.Equal("rekap-iuran-membership_lunas_20261201-20261231.xlsx", berkas.FileName);
        Assert.Equal(3, berkas.RowCount);

        using var wb = new XLWorkbook(new MemoryStream(berkas.Content));
        var ws = wb.Worksheet(1);
        Assert.Equal("Rekap Iuran Membership", ws.Cell(1, 1).GetString());
        Assert.Equal("Rekap operasional CRM, bukan laporan keuangan resmi", ws.Cell(2, 1).GetString());
        Assert.StartsWith("Filter: Tanggal Lunas 01/12/2026–31/12/2026; Jenis: Semua; Status Bayar: Semua;", ws.Cell(3, 1).GetString());
        Assert.EndsWith("Diunduh 04/12/2026 09:00 WIB.", ws.Cell(3, 1).GetString());
        Assert.Equal(PatientMembershipFeeRecapWorkbook.Headers, Enumerable.Range(1, 18).Select(c => ws.Cell(5, c).GetString()));

        // Baris dan urutan sama dengan rekap untuk filter yang sama.
        for (var i = 0; i < rekap.Items.Count; i++)
        {
            var item = rekap.Items[i];
            var baris = 6 + i;
            Assert.Equal(i + 1, ws.Cell(baris, 1).GetValue<int>());
            Assert.Equal(item.MemberNumber, ws.Cell(baris, 2).GetString());
            Assert.Equal(item.ChargeNumber, ws.Cell(baris, 3).GetString());
            Assert.Equal(item.PatientName, ws.Cell(baris, 4).GetString());
            Assert.Equal(item.TierName, ws.Cell(baris, 6).GetString());
            Assert.Equal(item.RegistrationTypeName, ws.Cell(baris, 7).GetString());
            Assert.Equal(item.RegistrationDate, ws.Cell(baris, 8).GetDateTime());
            Assert.Equal(XLDataType.Number, ws.Cell(baris, 9).DataType);
            Assert.Equal(item.FeeAmount, ws.Cell(baris, 9).GetValue<decimal>());
            Assert.Equal(item.PaidAmount, ws.Cell(baris, 10).GetValue<decimal>());
            Assert.Equal(item.OutstandingAmount, ws.Cell(baris, 11).GetValue<decimal>());
            Assert.Equal(item.PaymentStatusName, ws.Cell(baris, 14).GetString());
            Assert.Equal(item.MembershipStatusName, ws.Cell(baris, 15).GetString());
        }

        // Bawaan dasar Tanggal Lunas: terbaru lunas lebih dulu.
        Assert.Equal([batal, perpanjangan, lunas], rekap.Items.Select(x => x.MembershipId));
        // Tanggal lunas ditulis jam WIB: 5 Des 23.30 tetap 5 Des.
        Assert.Equal(new DateTime(2026, 12, 5, 23, 30, 0), ws.Cell(7, 13).GetDateTime());
        Assert.Equal("Tidak Sesuai: Lunas tetapi membership belum aktif; Batal – Perlu Refund", ws.Cell(6, 17).GetString());
        Assert.Equal("Tidak dibayar", ws.Cell(6, 16).GetString());
        Assert.Equal(2_400_000m, ws.Cell(6, 18).GetValue<decimal>());
        Assert.True(ws.Cell(7, 17).IsEmpty());

        var total = 6 + rekap.Items.Count;
        Assert.Equal("Total", ws.Cell(total, 1).GetString());
        Assert.Equal(rekap.Totals.TotalFeeAmount, ws.Cell(total, 9).GetValue<decimal>());
        Assert.Equal(rekap.Totals.TotalPaidAmount, ws.Cell(total, 10).GetValue<decimal>());
        Assert.Equal(rekap.Totals.TotalOutstandingAmount, ws.Cell(total, 11).GetValue<decimal>());
        Assert.Equal(XLDataType.Number, ws.Cell(total, 9).DataType);
        Assert.True(ws.Cell(total + 1, 1).IsEmpty());

        var audit = Assert.Single(_log.Baris, x => x.Contains("PatientMembership.FeeRecapExported"));
        Assert.Contains("[AUD]", audit);
        Assert.Contains(
            "Unduh rekap iuran membership: lunas 2026-12-01..2026-12-31, jenis Semua, status bayar Semua, status membership Semua, " +
            "tingkat Semua, tanda Semua, pencarian -, 3 baris, pukul 2026-12-04 09:00 WIB, oleh Dewi (user " + Aktor + ").",
            audit);
        foreach (var item in rekap.Items)
        {
            Assert.DoesNotContain(item.PatientName, audit);
            Assert.DoesNotContain(item.MedicalRecordNumber, audit);
            Assert.DoesNotContain(item.MemberNumber, audit);
        }

        Assert.DoesNotContain("2400000", audit.Replace(".", "").Replace(",", ""));
    }

    [Fact]
    public async Task Audit_unduhan_menyamarkan_kata_kunci_sedangkan_berkas_memuat_filter_utuh()
    {
        Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(2), nama: "Sari Wulandari");

        await using var k = _db.Konteks();
        var query = U(Q(Des(1), Des(31), flag: "Mismatch", paymentStatus: "NO_CHARGE"), q =>
        {
            q.Search = "Wulandari";
            q.MembershipTierId = _tierSilver;
            q.MembershipStatus = MembershipStatus.PendingPayment;
        });
        var hasil = await Service(k).ExportAsync(query, Aktor, "Dewi");

        Assert.True(hasil.IsSuccess, hasil.Message);
        Assert.Equal("rekap-iuran-membership_daftar_20261201-20261231.xlsx", hasil.Data!.FileName);
        Assert.Equal(0, hasil.Data.RowCount);

        var audit = Assert.Single(_log.Baris, x => x.Contains("PatientMembership.FeeRecapExported"));
        Assert.Contains(
            "daftar 2026-12-01..2026-12-31, jenis Baru, status bayar Belum Ada Tagihan, status membership Menunggu Pembayaran, " +
            "tingkat Silver, tanda Tidak Sesuai, pencarian Wul***, 0 baris",
            audit);
        Assert.DoesNotContain("Wulandari", audit);

        using var wb = new XLWorkbook(new MemoryStream(hasil.Data.Content));
        var ws = wb.Worksheet(1);
        Assert.Contains("Tingkat: Silver; Tanda: Tidak Sesuai; Pencarian: Wulandari", ws.Cell(3, 1).GetString());
        // Berkas kosong tetap punya baris total.
        Assert.Equal("Total", ws.Cell(6, 1).GetString());
        Assert.Equal("0 pendaftaran", ws.Cell(6, 2).GetString());
        Assert.Equal(0m, ws.Cell(6, 9).GetValue<decimal>());
    }

    [Theory]
    [InlineData("2026-01-01", "2026-12-31", true)]   // 365 hari
    [InlineData("2028-01-01", "2028-12-31", true)]   // 366 hari (kabisat)
    [InlineData("2026-01-01", "2027-01-02", false)]  // 367 hari
    [InlineData("2025-12-01", "2026-12-31", false)]  // 396 hari (AT-55)
    public async Task AT55_VAL25_rentang_unduhan_paling_lama_366_hari(string mulai, string sampai, bool diterima)
    {
        await using var k = _db.Konteks();
        var hasil = await Service(k).ExportAsync(Q(DateTime.Parse(mulai), DateTime.Parse(sampai)), Aktor, "Dewi");

        Assert.Equal(diterima, hasil.IsSuccess);
        if (!diterima)
        {
            Assert.Equal(StatusCodes.Status400BadRequest, hasil.StatusCode);
            Assert.Equal("Rentang unduhan paling lama 12 bulan. Persempit tanggal lalu unduh lagi.", hasil.Message);
            Assert.DoesNotContain(_log.Baris, x => x.Contains("PatientMembership.FeeRecapExported"));
        }

        // Kontrol: rekap di layar tidak dibatasi rentang unduhan.
        Assert.True((await Service(k).GetRecapAsync(Q(DateTime.Parse(mulai), DateTime.Parse(sampai)))).IsSuccess);
    }

    [Fact]
    public async Task Batas_rentang_unduhan_dibaca_dari_pengaturan()
    {
        _konfigurasi[PatientMembershipFeeRecapService.ExportMaxDaysConfigKey] = "31";
        await using var k = _db.Konteks();
        var service = Service(k);

        Assert.Equal(31, service.ExportMaxDays);
        Assert.True((await service.ExportAsync(Q(Des(1), Des(31)), Aktor, "Dewi")).IsSuccess);
        Assert.Equal(400, (await service.ExportAsync(Q(new DateTime(2026, 11, 30), Des(31)), Aktor, "Dewi")).StatusCode);
        Assert.Equal(31, (await service.GetMetadataAsync()).ExportMaxDays);
    }

    [Fact]
    public async Task Unduhan_dengan_filter_tidak_sah_ditolak_seperti_rekap()
    {
        await using var k = _db.Konteks();
        var hasil = await Service(k).ExportAsync(new PatientMembershipFeeRecapQuery { RegistrationType = "LegacyImport" }, Aktor, "Dewi");

        Assert.Equal(StatusCodes.Status400BadRequest, hasil.StatusCode);
        Assert.Equal("Jenis pendaftaran tidak dikenal. Pilih Baru, Perpanjangan, Upgrade, atau Semua.", hasil.Message);
        Assert.Empty(_log.Baris);
    }

    [Fact]
    public async Task AT65_AT66_unduhan_tidak_mengubah_data_dan_berkas_tanpa_NIK_telepon_alamat()
    {
        var m = Tambah(MembershipRegistrationType.New, MembershipStatus.Active, Des(2), aktifPada: Wib(2, 10));
        TagihDibalik(m);
        var sebelum = await JejakData();

        await using (var k = _db.Konteks())
        {
            var hasil = await Service(k).ExportAsync(Q(Des(1), Des(31)), Aktor, "Dewi");
            Assert.True(hasil.IsSuccess);
            Assert.Empty(k.ChangeTracker.Entries());

            using var wb = new XLWorkbook(new MemoryStream(hasil.Data!.Content));
            var semuaSel = wb.Worksheet(1).CellsUsed().Select(x => x.GetFormattedString()).ToList();
            foreach (var rahasia in new[] { Nik, Telp, Alamat })
            {
                Assert.DoesNotContain(semuaSel, x => x.Contains(rahasia));
            }

            Assert.Contains(semuaSel, x => x == "Tidak Sesuai: Membership berjalan tetapi iuran tidak lunas; Pembayaran Dibalik");
        }

        Assert.Equal(sebelum, await JejakData());
    }

    [Fact]
    public async Task Endpoint_unduh_mengembalikan_berkas_xlsx_dan_400_berbentuk_ApiResponse()
    {
        Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(2));
        await using var k = _db.Konteks();
        var controller = new PatientMembershipController(
            k,
            new LoggerService(_log, new HttpContextAccessor()),
            new PatientMembershipStatusResolver(k, new ConfigurationBuilder().Build(), new JamTetap(Sekarang)),
            null!,
            Billing(k),
            Service(k))
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        [new Claim(ClaimTypes.NameIdentifier, Aktor.ToString()), new Claim("username", "dewi.finance")], "uji"))
                }
            }
        };

        var berkas = Assert.IsType<FileContentResult>(await controller.ExportFeeRecap(Q(Des(1), Des(31))));
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", berkas.ContentType);
        Assert.Equal("rekap-iuran-membership_daftar_20261201-20261231.xlsx", berkas.FileDownloadName);
        Assert.Contains(_log.Baris, x => x.Contains("oleh dewi.finance (user " + Aktor + ")"));

        var tolak = Assert.IsType<ObjectResult>(await controller.ExportFeeRecap(Q(new DateTime(2025, 12, 1), Des(31))));
        Assert.Equal(StatusCodes.Status400BadRequest, tolak.StatusCode);
        Assert.Equal(
            "Rentang unduhan paling lama 12 bulan. Persempit tanggal lalu unduh lagi.",
            Assert.IsType<ApiResponse<object>>(tolak.Value).Message);
    }

    // ---------------------------------------------------------------- metadata

    [Fact]
    public async Task Metadata_berisi_pilihan_kontrak_dan_tingkat_dari_master()
    {
        Tambah(MembershipRegistrationType.New, MembershipStatus.PendingPayment, Des(1));
        await using var k = _db.Konteks();
        var metadata = await Service(k).GetMetadataAsync();

        Assert.Equal(["New", "Renewal", "Upgrade", "All"], metadata.RegistrationTypeOptions.Select(x => x.Value));
        Assert.DoesNotContain(metadata.RegistrationTypeOptions, x => x.Value == "LegacyImport");
        Assert.Equal(["Registration", "Paid"], metadata.DateBasisOptions.Select(x => x.Value));
        Assert.Equal(["UNPAID", "PARTIALLY_PAID", "PAID", "CANCELLED", "NO_CHARGE"], metadata.PaymentStatusOptions.Select(x => x.Value));
        Assert.Equal(["Mismatch", "RefundPending", "Reversed"], metadata.FlagOptions.Select(x => x.Value));
        Assert.Equal(["Gold", "Silver"], metadata.MembershipTierOptions.Select(x => x.Label));
        Assert.Contains(metadata.MembershipTierOptions, x => x.Value == _tierSilver);
        Assert.Equal("Menunggu Pembayaran", metadata.MembershipStatusOptions.Single(x => x.Value == 7).Label);
        Assert.Equal("New", metadata.DefaultFilter.RegistrationType);
        Assert.Equal("Registration", metadata.DefaultFilter.DateBasis);
        Assert.Equal(366, metadata.ExportMaxDays);
    }

    // --------------------------------------------------------------------------------------------

    private static PatientMembershipFeeRecapQuery Q(
        DateTime mulai,
        DateTime sampai,
        string? dateBasis = null,
        string? registrationType = null,
        string? flag = null,
        string? paymentStatus = null,
        int pageSize = 100) => new()
    {
        StartDate = mulai,
        EndDate = sampai,
        DateBasis = dateBasis,
        RegistrationType = registrationType,
        Flag = flag,
        PaymentStatus = paymentStatus,
        PageSize = pageSize
    };

    private async Task<PatientMembershipFeeRecapPageResponse> Rekap(ApplicationDbContext k, PatientMembershipFeeRecapQuery query)
    {
        var hasil = await Service(k).GetRecapAsync(query);
        Assert.True(hasil.IsSuccess, hasil.Message);
        return hasil.Data!;
    }

    private PatientMembershipFeeRecapService Service(ApplicationDbContext k)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(_konfigurasi).Build();
        var jam = new JamTetap(Sekarang);
        return new PatientMembershipFeeRecapService(
            k,
            Billing(k),
            new PatientMembershipStatusResolver(k, config, jam),
            new LoggerService(_log, new HttpContextAccessor()),
            config,
            jam);
    }

    private static BillingMembershipFeeService Billing(ApplicationDbContext k)
    {
        var jam = new JamTetap(Sekarang);
        var logger = new LoggerService(NullLogger<LoggerService>.Instance, new HttpContextAccessor());
        var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        return new BillingMembershipFeeService(
            k,
            new BillingNumberSeriesService(k, Options.Create(new BillingInvoiceNumberOptions())),
            new PatientMembershipFeeLinkService(k, new PatientMembershipStatusResolver(k, config, jam), logger, jam),
            logger,
            jam);
    }

    private async Task<string> JejakData()
    {
        await using var k = _db.Konteks();
        var membership = (await k.Set<MstPatientMembership>().AsNoTracking()
                .Select(x => new { x.Id, x.RowVersion, x.MembershipStatus, x.UpdateBy, x.UpdateDateTime })
                .ToListAsync())
            .OrderBy(x => x.Id)
            .Select(x => $"{x.Id}|{x.RowVersion}|{x.MembershipStatus}|{x.UpdateBy}|{x.UpdateDateTime:O}");
        var tagihan = (await k.BilMembershipFeeCharges.AsNoTracking()
                .Select(x => new { x.Id, x.RowVersion, x.Status, x.PaidAmount, x.UpdateDateTime })
                .ToListAsync())
            .OrderBy(x => x.Id)
            .Select(x => $"{x.Id}|{x.RowVersion}|{x.Status}|{x.PaidAmount}|{x.UpdateDateTime:O}");
        var riwayat = await k.Set<QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Models.PatMembershipStatusHistory>().CountAsync();
        return string.Join(";", membership) + "#" + string.Join(";", tagihan) + "#" + riwayat;
    }

    private static PatientMembershipFeeRecapQuery U(PatientMembershipFeeRecapQuery query, Action<PatientMembershipFeeRecapQuery> ubah)
    {
        ubah(query);
        return query;
    }

    private static DateTime Des(int hari) => new(2026, 12, hari);

    private static DateTimeOffset Wib(int hariDesember, int jam, int menit = 0) =>
        new(2026, 12, hariDesember, jam, menit, 0, TimeSpan.FromHours(7));

    private Guid TambahTier(string nama, MembershipTierType jenis)
    {
        using var k = _db.Konteks();
        var tier = new MstMembershipTier
        {
            Id = Guid.NewGuid(), TierCode = nama.ToUpperInvariant() + "-UJI", TierName = nama,
            TierType = jenis, PriorityLevel = 2, AnnualFeeAmount = 2_400_000m, IsActive = true
        };
        k.Set<MstMembershipTier>().Add(tier);
        k.SaveChanges();
        return tier.Id;
    }

    private Guid TambahMetode(string nama)
    {
        var id = Guid.NewGuid();
        using var k = _db.Konteks();
        k.Set<MstPaymentMethod>().Add(new MstPaymentMethod { Id = id, PaymentMethodCode = nama.ToUpperInvariant(), PaymentMethodName = nama });
        k.SaveChanges();
        return id;
    }

    private Guid Tambah(
        MembershipRegistrationType jenis,
        MembershipStatus status,
        DateTime tanggalDaftar,
        MembershipCancellationCategory? kategori = null,
        DateTimeOffset? aktifPada = null,
        decimal iuran = 2_400_000m,
        string nama = "Pasien Uji",
        Guid? tier = null,
        DateTimeOffset? batasBayar = null,
        bool dihapus = false)
    {
        using var k = _db.Konteks();
        var pasien = new MstPatient
        {
            Id = Guid.NewGuid(), PatientCode = "P-" + Guid.NewGuid().ToString("N")[..6],
            MedicalRecordNumber = "RM-" + Guid.NewGuid().ToString("N")[..6], FullName = nama, IsActive = true,
            IdentityNumber = Nik, PhoneNumber = Telp, Address = Alamat
        };
        var membership = new MstPatientMembership
        {
            Id = Guid.NewGuid(), PatientId = pasien.Id, MembershipTierId = tier ?? _tierGold,
            MemberNumber = "MBR-UJI-" + Guid.NewGuid().ToString("N")[..8],
            MembershipStatus = status, RegistrationType = jenis, JoinDate = tanggalDaftar,
            CancellationCategory = kategori, ActivatedAt = aktifPada, FeeAmountSnapshot = iuran,
            PaymentDueAt = batasBayar, RowVersion = Guid.NewGuid(), IsDelete = dihapus
        };
        k.Set<MstPatient>().Add(pasien);
        k.Set<MstPatientMembership>().Add(membership);
        k.SaveChanges();
        return membership.Id;
    }

    private Guid Tagih(
        Guid membershipId,
        decimal iuran,
        decimal dibayar,
        string status,
        DateTimeOffset? lunasPada = null,
        DateTimeOffset? batalPada = null)
    {
        using var k = _db.Konteks();
        var charge = new BilMembershipFeeCharge
        {
            Id = Guid.NewGuid(),
            ChargeNumber = "MFC-UJI-" + Guid.NewGuid().ToString("N")[..6],
            MembershipId = membershipId,
            PatientId = Guid.NewGuid(),
            FeeAmount = iuran,
            PaidAmount = dibayar,
            Status = status,
            PaymentDueAt = Wib(8, 9),
            SettledAt = lunasPada,
            CancelledAt = batalPada
        };
        k.BilMembershipFeeCharges.Add(charge);
        k.SaveChanges();
        return charge.Id;
    }

    /// <summary>Tagihan yang pernah lunas lewat transfer lalu dibalik di Kasir: kini Belum Dibayar.</summary>
    private Guid TagihDibalik(Guid membershipId)
    {
        var charge = Tagih(membershipId, 2_400_000m, 0m, BillingMembershipFeeChargeStatuses.Unpaid);
        var transfer = TambahSettlementDanTender(charge, _metodeTransfer, 2_400_000m, BillingTenderStatuses.Reversed, Wib(2, 10), "KW-0301");
        var asal = TambahAlokasi(charge, transfer.SettlementId, 2_400_000m, Wib(2, 10), null);
        TambahAlokasi(charge, transfer.SettlementId, 2_400_000m, Wib(4, 8), asal);
        return charge;
    }

    private (Guid SettlementId, Guid TenderId) TambahSettlementDanTender(
        Guid chargeId,
        Guid metode,
        decimal nominal,
        string statusTender,
        DateTimeOffset waktu,
        string? kwitansi,
        string? catatanKasir = null,
        string? referensiPenyedia = null)
    {
        using var k = _db.Konteks();
        var settlement = new BilSettlement
        {
            Id = Guid.NewGuid(),
            MembershipFeeChargeId = chargeId,
            Purpose = BillingSettlementPurposes.MembershipFee,
            RequestedAmount = nominal,
            Status = BillingSettlementStatuses.Settled,
            IdempotencyKey = Guid.NewGuid(),
            PayloadHash = "uji",
            CorrelationId = Guid.NewGuid(),
            CausationId = Guid.NewGuid(),
            StartedAt = waktu
        };
        var tender = new BilTender
        {
            Id = Guid.NewGuid(),
            SettlementId = settlement.Id,
            PaymentMethodId = metode,
            Amount = nominal,
            Status = statusTender,
            KwitansiNumber = kwitansi,
            CashierReferenceNote = catatanKasir,
            ProviderReference = referensiPenyedia,
            IdempotencyKey = Guid.NewGuid(),
            PayloadHash = "uji",
            CorrelationId = Guid.NewGuid(),
            CausationId = Guid.NewGuid(),
            AttemptedAt = waktu,
            SettledAt = waktu,
            CreateBy = Aktor
        };
        k.BilSettlements.Add(settlement);
        k.BilTenders.Add(tender);
        k.SaveChanges();
        return (settlement.Id, tender.Id);
    }

    private Guid TambahAlokasi(Guid chargeId, Guid settlementId, decimal nominal, DateTimeOffset waktu, Guid? membalik)
    {
        using var k = _db.Konteks();
        var alokasi = new BilMembershipFeeAllocation
        {
            Id = Guid.NewGuid(),
            MembershipFeeChargeId = chargeId,
            SettlementId = settlementId,
            Amount = nominal,
            AllocatedAt = waktu,
            ReversesAllocationId = membalik
        };
        k.BilMembershipFeeAllocations.Add(alokasi);
        k.SaveChanges();
        return alokasi.Id;
    }

    private sealed class JamTetap(DateTimeOffset sekarang) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => sekarang.ToUniversalTime();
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

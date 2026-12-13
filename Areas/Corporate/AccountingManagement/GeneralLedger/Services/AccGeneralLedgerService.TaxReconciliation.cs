using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingEvent.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingEvent.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services
{
    public partial class AccGeneralLedgerService
    {
        public sealed record CatatanSumberPajak(bool Galat, string Pesan);

        private const string ModulSetoranPajak = "Finance";

        private const int PanjangAlasanSumberPajak = 300;

        private const int PanjangNamaModulAsing = 100;

        private const int UkuranHalamanPajakBawaan = 25;

        private const int UkuranHalamanPajakTerbesar = 100;

        private const int JendelaMasaPajak = 2;

        private static readonly string[] UrutanModulPajak = { "Finance", "Payroll", "Billing" };

        private static readonly TimeSpan BatasWaktuSumberPajak = TimeSpan.FromSeconds(30);

        private static readonly CultureInfo BudayaIndonesia = CultureInfo.GetCultureInfo("id-ID");

        private static readonly Regex KataNamaPihak =
            new(@"\S+", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private static readonly AccountTaxType[] JenisSetorPerMasa =
        {
            AccountTaxType.Pph21,
            AccountTaxType.Pph23,
            AccountTaxType.Pph4Ayat2,
            AccountTaxType.Pph26
        };

        private sealed record PembandingPajak(
            AccountTaxType Jenis,
            TaxReconciliationSide Sisi,
            string[] SumberDiharapkan,
            string LabelSisi,
            string? CatatanTetap);

        private static readonly PembandingPajak[] DaftarPembandingPajak =
        {
            new(AccountTaxType.Pph21, TaxReconciliationSide.LiabilityCredit, new[] { "Payroll", "Finance" },
                "Kredit akun utang PPh 21", null),
            new(AccountTaxType.Pph23, TaxReconciliationSide.LiabilityCredit, new[] { "Finance" },
                "Kredit akun utang PPh 23", null),
            new(AccountTaxType.Pph23, TaxReconciliationSide.AssetDebit, new[] { "Finance" },
                "Debit akun PPh 23 dibayar di muka", null),
            new(AccountTaxType.Pph4Ayat2, TaxReconciliationSide.LiabilityCredit, new[] { "Finance" },
                "Kredit akun utang PPh 4(2)", null),
            new(AccountTaxType.Pph4Ayat2, TaxReconciliationSide.AssetDebit, new[] { "Finance" },
                "Debit akun PPh 4(2) dibayar di muka", null),
            new(AccountTaxType.Pph26, TaxReconciliationSide.LiabilityCredit, new[] { "Payroll", "Finance" },
                "Kredit akun utang PPh 26", null),
            new(AccountTaxType.PpnMasukan, TaxReconciliationSide.AssetDebit, new[] { "Finance" },
                "Debit akun PPN Masukan", null),
            new(AccountTaxType.PpnKeluaran, TaxReconciliationSide.LiabilityCredit, new[] { "Billing", "Finance" },
                "Kredit akun utang PPN Keluaran", null),
            new(AccountTaxType.Pph25Dan29, TaxReconciliationSide.NotReconciled, new[] { "Finance" },
                "Tidak direkonsiliasi", "Disetor langsung, tidak direkonsiliasi"),
            new(AccountTaxType.Lainnya, TaxReconciliationSide.NotReconciled, new[] { "Finance" },
                "Tidak direkonsiliasi", "Disetor langsung, tidak direkonsiliasi"),
            new(AccountTaxType.Pph22, TaxReconciliationSide.NotReconciled, Array.Empty<string>(),
                "Tidak direkonsiliasi", "Tidak berlaku, tidak direkonsiliasi")
        };

        private static readonly Dictionary<(AccountTaxType Jenis, AccTaxDirection Arah), TaxReconciliationSide> KombinasiPajak = new()
        {
            [(AccountTaxType.Pph21, AccTaxDirection.WithheldByHospital)] = TaxReconciliationSide.LiabilityCredit,
            [(AccountTaxType.Pph23, AccTaxDirection.WithheldByHospital)] = TaxReconciliationSide.LiabilityCredit,
            [(AccountTaxType.Pph23, AccTaxDirection.WithheldFromHospital)] = TaxReconciliationSide.AssetDebit,
            [(AccountTaxType.Pph4Ayat2, AccTaxDirection.WithheldByHospital)] = TaxReconciliationSide.LiabilityCredit,
            [(AccountTaxType.Pph4Ayat2, AccTaxDirection.SelfPaid)] = TaxReconciliationSide.LiabilityCredit,
            [(AccountTaxType.Pph4Ayat2, AccTaxDirection.WithheldFromHospital)] = TaxReconciliationSide.AssetDebit,
            [(AccountTaxType.Pph26, AccTaxDirection.WithheldByHospital)] = TaxReconciliationSide.LiabilityCredit,
            [(AccountTaxType.PpnMasukan, AccTaxDirection.WithheldFromHospital)] = TaxReconciliationSide.AssetDebit,
            [(AccountTaxType.PpnKeluaran, AccTaxDirection.WithheldByHospital)] = TaxReconciliationSide.LiabilityCredit,
            [(AccountTaxType.Pph25Dan29, AccTaxDirection.SelfPaid)] = TaxReconciliationSide.NotReconciled,
            [(AccountTaxType.Lainnya, AccTaxDirection.SelfPaid)] = TaxReconciliationSide.NotReconciled
        };

        private sealed class BacaanSumberPajak
        {
            public string Modul { get; init; } = string.Empty;

            public string Nama { get; set; } = string.Empty;

            public TaxSourceAvailability Ketersediaan { get; set; }

            public string? Pesan { get; set; }

            public List<BarisPajak> Baris { get; } = new();

            public bool PenyamaranDiperbaiki { get; set; }
        }

        private sealed class BacaanSetoranPajak
        {
            public TaxSourceAvailability Ketersediaan { get; init; }

            public string? Pesan { get; init; }

            public List<AccTaxDepositRow> Setoran { get; init; } = new();
        }

        private sealed class BarisPajak
        {
            public string Modul { get; init; } = string.Empty;

            public string NamaSumber { get; init; } = string.Empty;

            public int Urutan { get; init; }

            public AccTaxTransactionRow Asal { get; init; } = null!;

            public string NamaPihak { get; set; } = string.Empty;

            public string? NpwpTersamar { get; set; }

            public TaxReconciliationSide Sisi { get; set; } = TaxReconciliationSide.NotReconciled;

            public string? AlasanGagal { get; set; }

            public bool Sah => AlasanGagal is null;

            public bool Dihitung { get; set; }

            public string? AlasanTidakDihitung { get; set; }

            public TaxJournalLinkStatus Tautan { get; set; } = TaxJournalLinkStatus.NoEventReference;

            public Guid? JurnalId { get; set; }

            public string? NomorJurnal { get; set; }

            public string? CatatanTautan { get; set; }

            public TaxDepositStatus StatusSetor { get; set; } = TaxDepositStatus.Unavailable;

            public DateTime? TanggalSetor { get; set; }

            public string? Ntpn { get; set; }

            public string? CatatanSetor { get; set; }
        }

        private sealed record HasilSetorPajak(TaxDepositStatus Status, DateTime? Tanggal, string? Ntpn, string? Catatan);

        private sealed record KunciKejadianPajak(string Modul, string Transaksi, string Jenis, string Versi);

        private sealed record KejadianPajak(
            string Nomor,
            AccountingEventStatus Status,
            Guid? JurnalId,
            string? NomorJurnal,
            JournalStatus? StatusJurnal,
            DateTime? TanggalJurnal);

        private sealed record AkunPajak(Guid Id, string Kode, string Nama, AccountType Jenis, AccountTaxType JenisPajak);

        private sealed class BarisJurnalPajak
        {
            public AkunPajak Akun { get; init; } = null!;

            public TaxReconciliationSide Sisi { get; init; }

            public decimal Nilai { get; init; }

            public BarisMutasi Mutasi { get; init; } = null!;
        }

        private sealed class KonteksPajak
        {
            public AccAccountingPeriod Periode { get; init; } = null!;

            public Guid LegalEntityId { get; init; }

            public int Bulan { get; init; }

            public int BulanBerjalan { get; init; }

            public Dictionary<string, IAccTaxTransactionSource> Terdaftar { get; init; } = new();

            public IAccTaxDepositSource? SumberSetoran { get; init; }

            public List<CatatanSumberPajak>? Catatan { get; init; }

            public List<BacaanSumberPajak> Sumber { get; } = new();

            public List<BarisPajak> Baris { get; } = new();

            public Dictionary<(string Modul, int Bulan), BacaanSumberPajak> BacaanPerBulan { get; } = new();

            public Dictionary<int, BacaanSetoranPajak> SetoranPerMasa { get; } = new();

            public Dictionary<(AccountTaxType Jenis, int Masa), HasilSetorPajak> HasilPerMasa { get; } = new();
        }

        public async Task<AccountingServiceResult<TaxReconciliationResponse>> GetTaxReconciliationAsync(
            TaxReconciliationQuery query,
            List<CatatanSumberPajak>? catatanSumber = null,
            CancellationToken ct = default)
        {
            var siap = await SiapkanPeriodePajakAsync<TaxReconciliationResponse>(
                query.LegalEntityId, query.PeriodCode, ct);
            if (siap.Gagal is not null) return siap.Gagal;

            var periode = siap.Periode!;
            var konteks = await BacaRekonsiliasiPajakAsync(query.LegalEntityId, periode, catatanSumber, ct);
            var setoran = await AmbilSetoranMasaAsync(konteks, konteks.Bulan, ct);
            var (akunPajak, bukuBesar) = await MuatBukuBesarPajakAsync(query.LegalEntityId, periode, null, ct);
            var jurnalBertaut = JurnalBertautPerJenis(konteks);

            var baris = DaftarPembandingPajak
                .Select(p => SusunBarisPembanding(p, konteks, bukuBesar, jurnalBertaut))
                .ToList();

            var daftarSetoran = await SusunDaftarSetoranAsync(query.LegalEntityId, setoran, ct);

            var catatan = new List<string>();

            catatan.AddRange(konteks.Sumber
                .Where(x => x.Ketersediaan != TaxSourceAvailability.Available)
                .Select(x => x.Pesan ?? string.Empty));

            if (setoran.Ketersediaan != TaxSourceAvailability.Available)
                catatan.Add(setoran.Pesan ?? string.Empty);

            catatan.AddRange(konteks.Sumber
                .Where(x => x.PenyamaranDiperbaiki)
                .Select(x => $"Penyamaran data dari modul {x.Modul} diperbaiki Accounting."));

            foreach (var s in konteks.Sumber)
            {
                var tidakDihitung = s.Baris.Count(x => !x.Sah);
                if (tidakDihitung > 0)
                    catatan.Add($"{tidakDihitung} baris dari modul {s.Modul} tidak dihitung.");
            }

            if (akunPajak.Count == 0)
                catatan.Add("Belum ada akun bertanda Jenis Pajak. Tandai akun pajak di Bagan Akun.");

            var namaPeriode = NamaPeriode(periode);

            var hasil = new TaxReconciliationResponse
            {
                LegalEntityId = query.LegalEntityId,
                LegalEntityName = await NamaBadanHukumAsync(query.LegalEntityId, ct),
                PeriodCode = periode.PeriodCode,
                PeriodName = namaPeriode,
                PeriodStartDate = periode.StartDate,
                PeriodEndDate = periode.EndDate,
                TaggedAccountCount = akunPajak.Count,
                Sources = konteks.Sumber.Select(ResponsSumberPajak).ToList(),
                DepositSource = new TaxReconciliationSourceResponse
                {
                    SourceModule = ModulSetoranPajak,
                    SourceName = ModulSetoranPajak,
                    Availability = setoran.Ketersediaan,
                    AvailabilityName = NamaTampilPajak(setoran.Ketersediaan),
                    Message = setoran.Pesan,
                    RowCount = setoran.Setoran.Count
                },
                Rows = baris,
                Deposits = daftarSetoran,
                Notices = catatan
            };

            return AccountingServiceResult<TaxReconciliationResponse>.Ok(
                hasil, $"Rekonsiliasi pajak {namaPeriode} berhasil diambil.");
        }

        public async Task<AccountingServiceResult<TaxTransactionPagedResponse>> GetTaxReconciliationTransactionsAsync(
            TaxTransactionQuery query,
            List<CatatanSumberPajak>? catatanSumber = null,
            CancellationToken ct = default)
        {
            var siap = await SiapkanPeriodePajakAsync<TaxTransactionPagedResponse>(
                query.LegalEntityId, query.PeriodCode, ct);
            if (siap.Gagal is not null) return siap.Gagal;

            var tolak = PeriksaSaringanTransaksiPajak<TaxTransactionPagedResponse>(query, true, out var modul);
            if (tolak is not null) return tolak;

            var nomor = query.PageNumber ?? 1;
            var ukuran = query.PageSize ?? UkuranHalamanPajakBawaan;

            var periode = siap.Periode!;
            var konteks = await BacaRekonsiliasiPajakAsync(query.LegalEntityId, periode, catatanSumber, ct);
            var tersaring = SaringBarisPajak(konteks, query.TaxType, modul, query.OnlyUnlinked == true);

            var lewati = (int)Math.Min((long)(nomor - 1) * ukuran, int.MaxValue);
            var halaman = tersaring.Skip(lewati).Take(ukuran).ToList();

            await TurunkanStatusSetorAsync(konteks, halaman, ct);

            var hasil = new TaxTransactionPagedResponse
            {
                Items = halaman.Select(ResponsBarisPajak).ToList(),
                PageNumber = nomor,
                PageSize = ukuran,
                TotalData = tersaring.Count,
                TotalPage = (int)Math.Ceiling(tersaring.Count / (double)ukuran),
                Sources = konteks.Sumber.Select(ResponsSumberPajak).ToList()
            };

            return AccountingServiceResult<TaxTransactionPagedResponse>.Ok(
                hasil, $"Transaksi pajak {NamaPeriode(periode)} berhasil diambil: {tersaring.Count} baris.");
        }

        public async Task<AccountingServiceResult<TaxJournalLineListResponse>> GetTaxReconciliationJournalLinesAsync(
            TaxJournalLineQuery query,
            List<CatatanSumberPajak>? catatanSumber = null,
            CancellationToken ct = default)
        {
            var siap = await SiapkanPeriodePajakAsync<TaxJournalLineListResponse>(
                query.LegalEntityId, query.PeriodCode, ct);
            if (siap.Gagal is not null) return siap.Gagal;

            var tolak = PeriksaJenisPajak<TaxJournalLineListResponse>(query.TaxType, true);
            if (tolak is not null) return tolak;

            var jenis = (AccountTaxType)query.TaxType!.Value;
            var periode = siap.Periode!;
            var konteks = await BacaRekonsiliasiPajakAsync(query.LegalEntityId, periode, catatanSumber, ct);
            var (_, bukuBesar) = await MuatBukuBesarPajakAsync(query.LegalEntityId, periode, jenis, ct);

            var bertaut = JurnalBertautPerJenis(konteks).GetValueOrDefault(jenis) ?? new HashSet<Guid>();
            var sisi = SisiDaftarJurnal(jenis);

            var tanpaSumber = bukuBesar
                .Where(x => sisi.Contains(x.Sisi) && !bertaut.Contains(x.Mutasi.JournalId))
                .ToList();

            var mutasi = await PetakanMutasiAsync(tanpaSumber.Select(x => x.Mutasi).ToList(), 0m, ct);

            var namaJenis = AccChartOfAccountService.NamaJenisPajak(jenis);

            var hasil = new TaxJournalLineListResponse
            {
                TaxType = jenis,
                TaxTypeName = namaJenis,
                Items = tanpaSumber
                    .Select((x, i) => new TaxJournalLineResponse
                    {
                        JournalId = x.Mutasi.JournalId,
                        JournalNumber = x.Mutasi.JournalNumber,
                        AccountingDate = x.Mutasi.AccountingDate,
                        JournalTypeCode = mutasi[i].JournalTypeCode,
                        AccountId = x.Akun.Id,
                        AccountCode = x.Akun.Kode,
                        AccountName = x.Akun.Nama,
                        Side = x.Sisi,
                        Amount = x.Nilai,
                        LineDescription = mutasi[i].Description,
                        SourceKind = mutasi[i].SourceKind,
                        SourceLabel = mutasi[i].SourceLabel
                    })
                    .ToList()
            };

            var tidakTersedia = konteks.Sumber
                .Where(x => x.Ketersediaan != TaxSourceAvailability.Available)
                .Select(x => x.Modul)
                .ToList();

            var pesan = $"Baris jurnal {namaJenis} tanpa sumber {NamaPeriode(periode)} berhasil diambil: {hasil.Items.Count} baris.";

            if (tidakTersedia.Count > 0)
                pesan += $" Sumber tidak tersedia: {string.Join(", ", tidakTersedia)}.";

            return AccountingServiceResult<TaxJournalLineListResponse>.Ok(hasil, pesan);
        }

        private async Task<(AccountingServiceResult<T>? Gagal, AccAccountingPeriod? Periode)> SiapkanPeriodePajakAsync<T>(
            Guid legalEntityId,
            string? periodCode,
            CancellationToken ct)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<T>(_db, ct);
            if (penjaga is not null) return (penjaga, null);

            return await SiapkanPeriodeLaporanUnitAsync<T>(legalEntityId, periodCode, ct);
        }

        private static AccountingServiceResult<T>? PeriksaJenisPajak<T>(int? taxType, bool wajib)
        {
            if (taxType is null)
            {
                return wajib
                    ? AccountingServiceResult<T>.Fail(StatusCodes.Status400BadRequest, "Jenis pajak wajib dipilih.")
                    : null;
            }

            return taxType is >= 1 and <= 9
                ? null
                : AccountingServiceResult<T>.Fail(StatusCodes.Status400BadRequest, "Jenis pajak tidak dikenali.");
        }

        private static AccountingServiceResult<T>? PeriksaSaringanTransaksiPajak<T>(
            TaxTransactionQuery query,
            bool denganHalaman,
            out string? modul)
        {
            modul = null;

            var jenis = PeriksaJenisPajak<T>(query.TaxType, false);
            if (jenis is not null) return jenis;

            if (!string.IsNullOrWhiteSpace(query.SourceModule))
            {
                modul = UrutanModulPajak.FirstOrDefault(x =>
                    string.Equals(x, query.SourceModule.Trim(), StringComparison.OrdinalIgnoreCase));

                if (modul is null)
                {
                    return AccountingServiceResult<T>.Fail(
                        StatusCodes.Status400BadRequest,
                        "Modul sumber tidak dikenali. Pilih Finance, Payroll, atau Billing.");
                }
            }

            if (!denganHalaman) return null;

            if (query.PageNumber is < 1)
            {
                return AccountingServiceResult<T>.Fail(
                    StatusCodes.Status400BadRequest, "Nomor halaman harus 1 atau lebih.");
            }

            if (query.PageSize is < 1 or > UkuranHalamanPajakTerbesar)
            {
                return AccountingServiceResult<T>.Fail(
                    StatusCodes.Status400BadRequest, "Ukuran halaman harus 1 sampai 100.");
            }

            return null;
        }

        private async Task<KonteksPajak> BacaRekonsiliasiPajakAsync(
            Guid legalEntityId,
            AccAccountingPeriod periode,
            List<CatatanSumberPajak>? catatan,
            CancellationToken ct)
        {
            CobaIndeksBulan(periode.PeriodCode, out var bulan);

            var kini = DateTime.UtcNow.AddHours(7);

            var konteks = new KonteksPajak
            {
                Periode = periode,
                LegalEntityId = legalEntityId,
                Bulan = bulan,
                BulanBerjalan = IndeksBulan(kini.Year, kini.Month),
                Terdaftar = PetakanSumberPajak(catatan),
                SumberSetoran = PilihSumberSetoran(catatan),
                Catatan = catatan
            };

            foreach (var modul in UrutanModulPajak)
            {
                var bacaan = await BacaSumberPajakAsync(konteks, modul, bulan, true, ct);

                konteks.Sumber.Add(bacaan);
                konteks.BacaanPerBulan[(modul, bulan)] = bacaan;
                konteks.Baris.AddRange(bacaan.Baris);
            }

            var urut = konteks.Baris
                .OrderBy(x => x.Urutan)
                .ThenBy(x => x.Asal.BookingDate)
                .ThenBy(x => x.Asal.DocumentNumber ?? string.Empty, StringComparer.Ordinal)
                .ThenBy(x => x.Asal.RowId ?? string.Empty, StringComparer.Ordinal)
                .ToList();

            konteks.Baris.Clear();
            konteks.Baris.AddRange(urut);

            await TautkanJurnalPajakAsync(konteks, ct);

            return konteks;
        }

        private Dictionary<string, IAccTaxTransactionSource> PetakanSumberPajak(List<CatatanSumberPajak>? catatan)
        {
            var peta = new Dictionary<string, IAccTaxTransactionSource>(StringComparer.OrdinalIgnoreCase);
            var ganda = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var sumber in _taxSources)
            {
                string? nama;

                try
                {
                    nama = sumber.SourceModule?.Trim();
                }
                catch (Exception ex)
                {
                    catatan?.Add(new CatatanSumberPajak(
                        true,
                        $"Sumber transaksi pajak {sumber.GetType().Name} diabaikan: menyebut modulnya melempar galat {ex.GetType().Name}."));
                    continue;
                }

                var modul = UrutanModulPajak.FirstOrDefault(x =>
                    string.Equals(x, nama, StringComparison.OrdinalIgnoreCase));

                if (modul is null)
                {
                    catatan?.Add(new CatatanSumberPajak(
                        false,
                        $"Sumber transaksi pajak modul {Potong(nama, PanjangNamaModulAsing) ?? "(kosong)"} diabaikan: modul yang dikenali hanya Finance, Payroll, dan Billing."));
                    continue;
                }

                if (!peta.TryAdd(modul, sumber))
                    ganda[modul] = ganda.GetValueOrDefault(modul) + 1;
            }

            foreach (var g in ganda)
            {
                catatan?.Add(new CatatanSumberPajak(
                    false,
                    $"Sumber transaksi pajak modul {g.Key} terdaftar ganda: implementasi pertama dipakai, {g.Value} lainnya diabaikan."));
            }

            return peta;
        }

        private IAccTaxDepositSource? PilihSumberSetoran(List<CatatanSumberPajak>? catatan)
        {
            if (_depositSources.Count > 1)
            {
                catatan?.Add(new CatatanSumberPajak(
                    false,
                    $"Antarmuka setoran pajak terdaftar ganda: implementasi pertama dipakai, {_depositSources.Count - 1} lainnya diabaikan."));
            }

            return _depositSources.Count > 0 ? _depositSources[0] : null;
        }

        private async Task<BacaanSumberPajak> BacaSumberPajakAsync(
            KonteksPajak konteks,
            string modul,
            int bulan,
            bool bulanLaporan,
            CancellationToken ct)
        {
            var kode = KodeBulanPajak(bulan);
            var bacaan = new BacaanSumberPajak { Modul = modul, Nama = modul };

            if (!konteks.Terdaftar.TryGetValue(modul, out var sumber))
            {
                bacaan.Ketersediaan = TaxSourceAvailability.NotRegistered;
                bacaan.Pesan = $"Modul {modul} belum menyediakan antarmuka transaksi pajak.";
                return bacaan;
            }

            bacaan.Nama = NamaSumberPajak(sumber, modul);

            var awal = AwalBulanPajak(bulan);
            var akhir = awal.AddMonths(1).AddDays(-1);

            var kueri = new AccTaxSourceQuery
            {
                LegalEntityId = konteks.LegalEntityId,
                PeriodCode = kode,
                StartDate = awal,
                EndDate = akhir
            };

            var (jawaban, keadaan, jenisGalat) = await PanggilSumberPajakAsync(
                token => sumber.GetTaxTransactionsAsync(kueri, token), ct);

            if (keadaan == TaxSourceAvailability.TimedOut)
            {
                bacaan.Ketersediaan = keadaan;
                bacaan.Pesan = $"Modul {modul} tidak menjawab dalam 30 detik.";
                konteks.Catatan?.Add(new CatatanSumberPajak(
                    false,
                    $"Sumber transaksi pajak modul {modul} tidak menjawab dalam 30 detik saat membaca bulan {kode}."));
                return bacaan;
            }

            if (keadaan == TaxSourceAvailability.Failed || jawaban is null)
            {
                bacaan.Ketersediaan = TaxSourceAvailability.Failed;
                bacaan.Pesan = $"Data dari modul {modul} gagal dibaca.";
                konteks.Catatan?.Add(new CatatanSumberPajak(
                    true,
                    $"Sumber transaksi pajak modul {modul} gagal dibaca untuk bulan {kode}: {jenisGalat}."));
                return bacaan;
            }

            if (!jawaban.Available)
            {
                bacaan.Ketersediaan = TaxSourceAvailability.Unavailable;
                bacaan.Pesan = Potong(jawaban.UnavailableReason?.Trim(), PanjangAlasanSumberPajak) is { Length: > 0 } alasan
                    ? alasan
                    : $"Modul {modul} menyatakan data transaksi pajak tidak tersedia.";
                return bacaan;
            }

            bacaan.Ketersediaan = TaxSourceAvailability.Available;

            var urutan = Array.IndexOf(UrutanModulPajak, modul);
            var pengenal = new HashSet<string>(StringComparer.Ordinal);
            var diperbaiki = 0;

            foreach (var r in jawaban.Rows ?? new List<AccTaxTransactionRow>())
            {
                if (r is null) continue;

                var b = new BarisPajak
                {
                    Modul = modul,
                    NamaSumber = bacaan.Nama,
                    Urutan = urutan,
                    Asal = r,
                    NamaPihak = r.PartyName ?? string.Empty,
                    NpwpTersamar = r.PartyTaxIdMasked
                };

                PeriksaBarisPajak(b, awal, akhir, pengenal);

                if (bulanLaporan && SamarkanUlang(b)) diperbaiki++;

                bacaan.Baris.Add(b);
            }

            if (diperbaiki > 0)
            {
                bacaan.PenyamaranDiperbaiki = true;
                konteks.Catatan?.Add(new CatatanSumberPajak(
                    false,
                    $"Penyamaran data dari modul {modul} diperbaiki Accounting untuk bulan {kode}: {diperbaiki} baris."));
            }

            return bacaan;
        }

        private static async Task<(TJawaban? Jawaban, TaxSourceAvailability Keadaan, string? JenisGalat)> PanggilSumberPajakAsync<TJawaban>(
            Func<CancellationToken, Task<TJawaban>> panggil,
            CancellationToken ct)
            where TJawaban : class
        {
            using var batas = CancellationTokenSource.CreateLinkedTokenSource(ct);
            batas.CancelAfter(BatasWaktuSumberPajak);

            try
            {
                var jawaban = await panggil(batas.Token);

                ct.ThrowIfCancellationRequested();

                if (batas.IsCancellationRequested)
                    return (null, TaxSourceAvailability.TimedOut, null);

                if (jawaban is null)
                    return (null, TaxSourceAvailability.Failed, "jawaban kosong");

                return (jawaban, TaxSourceAvailability.Available, null);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException) when (batas.IsCancellationRequested)
            {
                return (null, TaxSourceAvailability.TimedOut, null);
            }
            catch (Exception ex)
            {
                return (null, TaxSourceAvailability.Failed, ex.GetType().Name);
            }
        }

        private static string NamaSumberPajak(IAccTaxTransactionSource sumber, string modul)
        {
            try
            {
                return Potong(sumber.SourceName?.Trim(), PanjangNamaModulAsing) is { Length: > 0 } nama ? nama : modul;
            }
            catch (Exception)
            {
                return modul;
            }
        }

        private static void PeriksaBarisPajak(BarisPajak b, DateTime awal, DateTime akhir, HashSet<string> pengenal)
        {
            var r = b.Asal;

            var dikenal = Enum.IsDefined(r.TaxType)
                          && Enum.IsDefined(r.Direction)
                          && KombinasiPajak.ContainsKey((r.TaxType, r.Direction));

            b.Sisi = dikenal ? KombinasiPajak[(r.TaxType, r.Direction)] : TaxReconciliationSide.NotReconciled;

            var pengenalKosong = string.IsNullOrWhiteSpace(r.RowId);
            var pengenalGanda = !pengenalKosong && !pengenal.Add(r.RowId);
            var tanggal = r.BookingDate.Date;

            b.AlasanGagal =
                !dikenal ? "Kombinasi jenis dan arah tidak dikenal."
                : !Enum.IsDefined(r.RowStatus) ? AlasanIsianTakDikenal((int)r.RowStatus, "status baris")
                : r.TaxAmount < 0m ? "Nilai pajak negatif."
                : pengenalKosong ? IsianKosong("pengenal baris")
                : pengenalGanda ? "Pengenal baris ganda."
                : (r.RowStatus is AccTaxRowStatus.Reversal or AccTaxRowStatus.Replacement)
                  && string.IsNullOrWhiteSpace(r.CorrectsRowId) ? "Baris koreksi tanpa rujukan baris asal."
                : tanggal < awal || tanggal > akhir ? "Di luar bulan yang diminta."
                : IsianWajibKosong(r);

            if (!b.Sah)
            {
                b.Dihitung = false;
                b.AlasanTidakDihitung = b.AlasanGagal;
                return;
            }

            (b.Dihitung, b.AlasanTidakDihitung) = r.RowStatus switch
            {
                AccTaxRowStatus.Cancelled => (false, "Dibatalkan."),
                AccTaxRowStatus.Reversal => (false, "Baris pembalik — tampil, tidak dijumlah ke pembanding."),
                _ when b.Sisi == TaxReconciliationSide.NotReconciled => (false, "Jenis pajak ini tidak direkonsiliasi."),
                _ => (true, (string?)null)
            };
        }

        private static string? IsianWajibKosong(AccTaxTransactionRow r)
        {
            if (string.IsNullOrWhiteSpace(r.TaxPeriodCode)) return IsianKosong("masa pajak");
            if (string.IsNullOrWhiteSpace(r.DocumentType)) return IsianKosong("jenis dokumen");
            if (string.IsNullOrWhiteSpace(r.DocumentNumber)) return IsianKosong("nomor dokumen");
            if (r.TaxBase is null && string.IsNullOrWhiteSpace(r.TaxBaseEmptyReason)) return IsianKosong("DPP");
            if (r.TaxRatePercent is null && string.IsNullOrWhiteSpace(r.TaxRateEmptyReason)) return IsianKosong("tarif");
            if (r.DepositStatus is null && string.IsNullOrWhiteSpace(r.DepositEmptyReason)) return IsianKosong("status setor");

            if (string.IsNullOrWhiteSpace(r.WithholdingSlipNumber) && string.IsNullOrWhiteSpace(r.WithholdingSlipEmptyReason))
                return IsianKosong("nomor bukti potong");

            if (KunciKejadian(r) is null && string.IsNullOrWhiteSpace(r.EventEmptyReason))
                return IsianKosong("kunci kejadian akuntansi");

            if (!Enum.IsDefined(r.PartyKind)) return AlasanIsianTakDikenal((int)r.PartyKind, "jenis pihak");
            if (string.IsNullOrWhiteSpace(r.PartyName)) return IsianKosong("nama pihak");

            if (string.IsNullOrWhiteSpace(r.PartyTaxIdMasked) && string.IsNullOrWhiteSpace(r.PartyTaxIdEmptyReason))
                return IsianKosong("NPWP/NIK");

            return null;
        }

        private static string IsianKosong(string butir) => $"Isian {butir} kosong tanpa alasan.";

        private static string AlasanIsianTakDikenal(int nilai, string butir)
            => nilai == 0 ? IsianKosong(butir) : $"Isian {butir} tidak dikenali.";

        private static bool SamarkanUlang(BarisPajak b)
        {
            var diubah = false;
            var asal = b.Asal;

            var npwp = SamarkanNomorPajak(asal.PartyTaxIdMasked);
            if (!string.Equals(npwp, asal.PartyTaxIdMasked, StringComparison.Ordinal))
            {
                b.NpwpTersamar = npwp;
                diubah = true;
            }

            if (asal.PartyKind != AccTaxPartyKind.Business && !string.IsNullOrEmpty(asal.PartyName))
            {
                var nama = KataNamaPihak.Replace(
                    asal.PartyName,
                    m => m.Value.Length <= 1 ? m.Value : m.Value[0] + new string('*', m.Value.Length - 1));

                if (!string.Equals(nama, asal.PartyName, StringComparison.Ordinal))
                {
                    b.NamaPihak = nama;
                    diubah = true;
                }
            }

            return diubah;
        }

        private static string? SamarkanNomorPajak(string? nilai)
        {
            if (string.IsNullOrEmpty(nilai)) return nilai;

            var tersamar = nilai.Count(char.IsDigit) - 4;
            if (tersamar <= 0) return nilai;

            var hasil = new StringBuilder(nilai.Length);

            foreach (var c in nilai)
            {
                if (char.IsDigit(c) && tersamar > 0)
                {
                    hasil.Append('•');
                    tersamar--;
                }
                else
                {
                    hasil.Append(c);
                }
            }

            return hasil.ToString();
        }

        private static KunciKejadianPajak? KunciKejadian(AccTaxTransactionRow r)
            => KunciKejadian(r.EventSourceModule, r.EventSourceTransactionId, r.EventTypeCode, r.EventSourceVersion);

        private static KunciKejadianPajak? KunciKejadian(string? modul, string? transaksi, string? jenis, string? versi)
        {
            if (string.IsNullOrWhiteSpace(modul)
                || string.IsNullOrWhiteSpace(transaksi)
                || string.IsNullOrWhiteSpace(jenis)
                || string.IsNullOrWhiteSpace(versi))
            {
                return null;
            }

            return new KunciKejadianPajak(modul.Trim(), transaksi.Trim(), jenis.Trim(), versi.Trim());
        }

        private async Task<Dictionary<KunciKejadianPajak, KejadianPajak>> CariKejadianPajakAsync(
            Guid legalEntityId,
            IEnumerable<KunciKejadianPajak> kunci,
            CancellationToken ct)
        {
            var dicari = kunci.ToHashSet();
            var hasil = new Dictionary<KunciKejadianPajak, KejadianPajak>();

            if (dicari.Count == 0) return hasil;

            var modul = dicari.Select(x => x.Modul).Distinct().ToList();
            var transaksi = dicari.Select(x => x.Transaksi).Distinct().ToList();

            var kejadian = await _db.Set<AccAccountingEvent>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.LegalEntityId == legalEntityId
                            && modul.Contains(x.SourceModule)
                            && transaksi.Contains(x.SourceTransactionId))
                .Select(x => new
                {
                    x.SourceModule,
                    x.SourceTransactionId,
                    x.EventTypeCode,
                    x.SourceVersion,
                    x.EventNumber,
                    x.EventStatus,
                    x.JournalId
                })
                .ToListAsync(ct);

            if (kejadian.Count == 0) return hasil;

            var idJurnal = kejadian
                .Where(x => x.JournalId.HasValue)
                .Select(x => x.JournalId!.Value)
                .Distinct()
                .ToList();

            var jurnal = (await _db.Set<AccJournal>()
                    .AsNoTracking()
                    .Where(x => idJurnal.Contains(x.Id) && !x.IsDelete)
                    .Select(x => new { x.Id, x.JournalNumber, x.JournalStatus, x.AccountingDate })
                    .ToListAsync(ct))
                .ToDictionary(x => x.Id);

            foreach (var k in kejadian)
            {
                var kunciIni = new KunciKejadianPajak(k.SourceModule, k.SourceTransactionId, k.EventTypeCode, k.SourceVersion);
                if (!dicari.Contains(kunciIni) || hasil.ContainsKey(kunciIni)) continue;

                var j = k.JournalId.HasValue && jurnal.TryGetValue(k.JournalId.Value, out var ada) ? ada : null;

                hasil[kunciIni] = new KejadianPajak(
                    k.EventNumber,
                    k.EventStatus,
                    j?.Id,
                    j?.JournalNumber,
                    j?.JournalStatus,
                    j?.AccountingDate);
            }

            return hasil;
        }

        private async Task TautkanJurnalPajakAsync(KonteksPajak konteks, CancellationToken ct)
        {
            var kunciBaris = konteks.Baris
                .Select(x => (Baris: x, Kunci: KunciKejadian(x.Asal)))
                .ToList();

            var peta = await CariKejadianPajakAsync(
                konteks.LegalEntityId,
                kunciBaris.Where(x => x.Kunci is not null).Select(x => x.Kunci!),
                ct);

            var awal = konteks.Periode.StartDate;
            var akhir = konteks.Periode.EndDate;

            foreach (var (b, kunci) in kunciBaris)
            {
                if (kunci is null)
                {
                    b.Tautan = TaxJournalLinkStatus.NoEventReference;
                    b.CatatanTautan = string.IsNullOrWhiteSpace(b.Asal.EventEmptyReason)
                        ? "Kunci kejadian akuntansi tidak lengkap."
                        : b.Asal.EventEmptyReason.Trim();
                    continue;
                }

                if (!peta.TryGetValue(kunci, out var k))
                {
                    b.Tautan = TaxJournalLinkStatus.EventNotFound;
                    b.CatatanTautan = "Kejadian akuntansi tidak ditemukan di Accounting.";
                    continue;
                }

                if (k.JurnalId is null)
                {
                    b.Tautan = TaxJournalLinkStatus.EventNotJournaled;
                    b.CatatanTautan = $"Kejadian {k.Nomor} belum dijurnal ({NamaTampilPajak(k.Status)}).";
                    continue;
                }

                b.JurnalId = k.JurnalId;
                b.NomorJurnal = k.NomorJurnal;

                if (k.StatusJurnal != JournalStatus.Posted)
                {
                    b.Tautan = TaxJournalLinkStatus.JournalNotPosted;
                    b.CatatanTautan = $"Jurnal {k.NomorJurnal} masih {NamaTampilPajak(k.StatusJurnal!.Value)}.";
                    continue;
                }

                if (k.TanggalJurnal < awal || k.TanggalJurnal > akhir)
                {
                    b.Tautan = TaxJournalLinkStatus.JournalInOtherMonth;
                    b.CatatanTautan = $"Jurnal {k.NomorJurnal} bertanggal {TanggalPanjangPajak(k.TanggalJurnal!.Value)}, di luar bulan ini.";
                    continue;
                }

                b.Tautan = TaxJournalLinkStatus.Linked;
                b.CatatanTautan = null;
            }
        }

        private static Dictionary<AccountTaxType, HashSet<Guid>> JurnalBertautPerJenis(KonteksPajak konteks)
        {
            return konteks.Baris
                .Where(x => x.Tautan == TaxJournalLinkStatus.Linked
                            && x.JurnalId.HasValue
                            && Enum.IsDefined(x.Asal.TaxType))
                .GroupBy(x => x.Asal.TaxType)
                .ToDictionary(g => g.Key, g => g.Select(x => x.JurnalId!.Value).ToHashSet());
        }

        private static bool MasukDaftarTanpaJurnal(BarisPajak b)
            => b.Sah
               && b.Asal.RowStatus != AccTaxRowStatus.Cancelled
               && b.Tautan != TaxJournalLinkStatus.Linked;

        private static HashSet<TaxReconciliationSide> SisiDaftarJurnal(AccountTaxType jenis)
        {
            var sisi = DaftarPembandingPajak
                .Where(x => x.Jenis == jenis && x.Sisi != TaxReconciliationSide.NotReconciled)
                .Select(x => x.Sisi)
                .ToHashSet();

            return sisi.Count > 0
                ? sisi
                : new HashSet<TaxReconciliationSide> { TaxReconciliationSide.LiabilityCredit, TaxReconciliationSide.AssetDebit };
        }

        private async Task<(List<AkunPajak> Akun, List<BarisJurnalPajak> Baris)> MuatBukuBesarPajakAsync(
            Guid legalEntityId,
            AccAccountingPeriod periode,
            AccountTaxType? jenis,
            CancellationToken ct)
        {
            var akun = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId && x.TaxType != null)
                .Select(x => new AkunPajak(x.Id, x.AccountCode, x.AccountName, x.AccountType, x.TaxType!.Value))
                .ToListAsync(ct);

            var dipakai = jenis.HasValue ? akun.Where(x => x.JenisPajak == jenis.Value).ToList() : akun;
            var baris = new List<BarisJurnalPajak>();

            if (dipakai.Count == 0) return (akun, baris);

            var petaAkun = dipakai.ToDictionary(x => x.Id);
            var idAkun = petaAkun.Keys.ToList();
            var awal = periode.StartDate;
            var akhir = periode.EndDate;

            var mentah = await BarisDisahkan(legalEntityId)
                .Where(x => idAkun.Contains(x.AccountId))
                .Join(
                    _db.Set<AccJournal>(),
                    x => x.JournalId,
                    j => j.Id,
                    (x, j) => new
                    {
                        x.AccountId,
                        JournalId = j.Id,
                        j.AccountingDate,
                        j.JournalNumber,
                        JournalDescription = j.Description,
                        j.DocumentNumber,
                        j.JournalTypeId,
                        j.ReversalOfJournalId,
                        x.LineNumber,
                        LineDescription = x.Description,
                        x.DebitAmount,
                        x.CreditAmount,
                        x.CostCenterId
                    })
                .Where(x => x.AccountingDate >= awal && x.AccountingDate <= akhir)
                .OrderBy(x => x.AccountingDate)
                .ThenBy(x => x.JournalNumber)
                .ThenBy(x => x.LineNumber)
                .ToListAsync(ct);

            foreach (var m in mentah)
            {
                var a = petaAkun[m.AccountId];

                var (sisi, nilai) = a.Jenis switch
                {
                    AccountType.Liability => (TaxReconciliationSide.LiabilityCredit, m.CreditAmount),
                    AccountType.Asset => (TaxReconciliationSide.AssetDebit, m.DebitAmount),
                    _ => (TaxReconciliationSide.NotReconciled, 0m)
                };

                if (sisi == TaxReconciliationSide.NotReconciled || nilai == 0m) continue;

                baris.Add(new BarisJurnalPajak
                {
                    Akun = a,
                    Sisi = sisi,
                    Nilai = nilai,
                    Mutasi = new BarisMutasi
                    {
                        JournalId = m.JournalId,
                        AccountingDate = m.AccountingDate,
                        JournalNumber = m.JournalNumber,
                        JournalDescription = m.JournalDescription,
                        DocumentNumber = m.DocumentNumber,
                        JournalTypeId = m.JournalTypeId,
                        ReversalOfJournalId = m.ReversalOfJournalId,
                        LineNumber = m.LineNumber,
                        LineDescription = m.LineDescription,
                        DebitAmount = m.DebitAmount,
                        CreditAmount = m.CreditAmount,
                        CostCenterId = m.CostCenterId
                    }
                });
            }

            return (akun, baris);
        }

        private static TaxReconciliationRowResponse SusunBarisPembanding(
            PembandingPajak p,
            KonteksPajak konteks,
            List<BarisJurnalPajak> bukuBesar,
            Dictionary<AccountTaxType, HashSet<Guid>> jurnalBertaut)
        {
            var barisSumber = konteks.Baris
                .Where(x => x.Asal.TaxType == p.Jenis && x.Sisi == p.Sisi)
                .ToList();

            var bertaut = jurnalBertaut.GetValueOrDefault(p.Jenis) ?? new HashSet<Guid>();

            var barisJurnal = bukuBesar
                .Where(x => x.Akun.JenisPajak == p.Jenis
                            && (p.Sisi == TaxReconciliationSide.NotReconciled || x.Sisi == p.Sisi))
                .ToList();

            var respons = new TaxReconciliationRowResponse
            {
                TaxType = p.Jenis,
                TaxTypeName = AccChartOfAccountService.NamaJenisPajak(p.Jenis),
                Side = p.Sisi,
                SideName = NamaTampilPajak(p.Sisi),
                LedgerSideLabel = p.LabelSisi,
                ExpectedSources = p.SumberDiharapkan.ToList(),
                UnlinkedTransactionCount = barisSumber.Count(MasukDaftarTanpaJurnal),
                UnreferencedJournalLineCount = barisJurnal.Count(x => !bertaut.Contains(x.Mutasi.JournalId))
            };

            if (p.Sisi == TaxReconciliationSide.NotReconciled)
            {
                respons.Status = TaxReconciliationStatus.NotReconciled;
                respons.StatusName = NamaTampilPajak(respons.Status);
                respons.StatusNote = p.CatatanTetap;
                return respons;
            }

            var nilaiSumber = barisSumber.Where(x => x.Dihitung).Sum(x => x.Asal.TaxAmount);
            var nilaiBukuBesar = barisJurnal.Sum(x => x.Nilai);
            var selisih = nilaiSumber - nilaiBukuBesar;

            var hilang = p.SumberDiharapkan
                .Where(m => konteks.Sumber.Any(s => s.Modul == m && s.Ketersediaan != TaxSourceAvailability.Available))
                .ToList();

            respons.SourceAmount = nilaiSumber;
            respons.LedgerAmount = nilaiBukuBesar;
            respons.Difference = selisih;
            respons.Status = hilang.Count > 0
                ? TaxReconciliationStatus.SourceIncomplete
                : selisih == 0m ? TaxReconciliationStatus.Matched : TaxReconciliationStatus.Mismatched;
            respons.StatusName = NamaTampilPajak(respons.Status);
            respons.StatusNote = hilang.Count > 0 ? $"{string.Join(", ", hilang)} tidak tersedia" : null;

            return respons;
        }

        private async Task<List<TaxReconciliationDepositResponse>> SusunDaftarSetoranAsync(
            Guid legalEntityId,
            BacaanSetoranPajak setoran,
            CancellationToken ct)
        {
            var daftar = setoran.Setoran
                .Select(x => (Setoran: x, Kunci: KunciKejadian(
                    x.EventSourceModule, x.EventSourceTransactionId, x.EventTypeCode, x.EventSourceVersion)))
                .ToList();

            var kejadian = await CariKejadianPajakAsync(
                legalEntityId,
                daftar.Where(x => x.Kunci is not null).Select(x => x.Kunci!),
                ct);

            return daftar
                .OrderBy(x => (int)x.Setoran.TaxType)
                .ThenBy(x => x.Setoran.DepositDate)
                .ThenBy(x => x.Setoran.DepositId ?? string.Empty, StringComparer.Ordinal)
                .Select(x => new TaxReconciliationDepositResponse
                {
                    TaxType = x.Setoran.TaxType,
                    TaxTypeName = AccChartOfAccountService.NamaJenisPajak(x.Setoran.TaxType),
                    DepositDate = x.Setoran.DepositDate,
                    Ntpn = x.Setoran.Ntpn ?? string.Empty,
                    Amount = x.Setoran.Amount,
                    IsCancelled = x.Setoran.IsCancelled,
                    CancelReason = x.Setoran.CancelReason,
                    JournalNumber = NomorJurnalKejadian(x.Kunci, kejadian)
                })
                .ToList();
        }

        private static string? NomorJurnalKejadian(
            KunciKejadianPajak? kunci,
            Dictionary<KunciKejadianPajak, KejadianPajak> kejadian)
        {
            if (kunci is null) return null;

            return kejadian.TryGetValue(kunci, out var k) ? k.NomorJurnal : null;
        }

        private static List<BarisPajak> SaringBarisPajak(
            KonteksPajak konteks,
            int? taxType,
            string? modul,
            bool hanyaTanpaJurnal)
        {
            return konteks.Baris
                .Where(x => taxType is null || (int)x.Asal.TaxType == taxType.Value)
                .Where(x => modul is null || x.Modul == modul)
                .Where(x => !hanyaTanpaJurnal || MasukDaftarTanpaJurnal(x))
                .ToList();
        }

        private async Task TurunkanStatusSetorAsync(
            KonteksPajak konteks,
            IEnumerable<BarisPajak> baris,
            CancellationToken ct)
        {
            foreach (var b in baris)
            {
                var hasil = await StatusSetorBarisAsync(konteks, b, ct);

                b.StatusSetor = hasil.Status;
                b.TanggalSetor = hasil.Tanggal;
                b.Ntpn = hasil.Ntpn;
                b.CatatanSetor = hasil.Catatan;
            }
        }

        private async Task<HasilSetorPajak> StatusSetorBarisAsync(KonteksPajak konteks, BarisPajak b, CancellationToken ct)
        {
            var r = b.Asal;

            if (r.DepositStatus is >= 1 and <= 3)
                return new HasilSetorPajak((TaxDepositStatus)r.DepositStatus.Value, r.DepositDate, r.Ntpn, null);

            if (r.TaxType is AccountTaxType.PpnMasukan or AccountTaxType.PpnKeluaran)
                return new HasilSetorPajak(TaxDepositStatus.SeeMonthlyDeposit, null, null, null);

            if (r.Direction == AccTaxDirection.WithheldFromHospital)
                return new HasilSetorPajak(TaxDepositStatus.DepositedByWithholder, null, null, null);

            if (!JenisSetorPerMasa.Contains(r.TaxType))
                return new HasilSetorPajak(TaxDepositStatus.Unavailable, null, null, null);

            if (!CobaIndeksBulan(r.TaxPeriodCode, out var masa))
                return new HasilSetorPajak(TaxDepositStatus.Unavailable, null, null, "Masa pajak baris tidak dikenali.");

            if (konteks.Bulan > masa + JendelaMasaPajak)
            {
                return new HasilSetorPajak(
                    TaxDepositStatus.FollowsOriginalPeriod, null, null, $"Mengikuti masa {KodeBulanPajak(masa)}");
            }

            if (masa > konteks.BulanBerjalan)
            {
                return new HasilSetorPajak(
                    TaxDepositStatus.Unavailable, null, null, $"Masa pajak {KodeBulanPajak(masa)} belum berjalan.");
            }

            if (!konteks.HasilPerMasa.TryGetValue((r.TaxType, masa), out var hasil))
            {
                hasil = await HitungSetorMasaAsync(konteks, r.TaxType, masa, ct);
                konteks.HasilPerMasa[(r.TaxType, masa)] = hasil;
            }

            return hasil;
        }

        private async Task<HasilSetorPajak> HitungSetorMasaAsync(
            KonteksPajak konteks,
            AccountTaxType jenis,
            int masa,
            CancellationToken ct)
        {
            var kodeMasa = KodeBulanPajak(masa);

            var setoran = await AmbilSetoranMasaAsync(konteks, masa, ct);

            if (setoran.Ketersediaan != TaxSourceAvailability.Available)
                return new HasilSetorPajak(TaxDepositStatus.Unavailable, null, null, setoran.Pesan);

            var akhir = Math.Min(masa + JendelaMasaPajak, konteks.BulanBerjalan);
            var total = 0m;

            for (var bulan = masa; bulan <= akhir; bulan++)
            {
                foreach (var modul in UrutanModulPajak)
                {
                    if (!konteks.Terdaftar.ContainsKey(modul)) continue;

                    var bacaan = await AmbilBacaanBulanAsync(konteks, modul, bulan, ct);

                    if (bacaan.Ketersediaan != TaxSourceAvailability.Available)
                    {
                        return new HasilSetorPajak(
                            TaxDepositStatus.Unavailable,
                            null,
                            null,
                            $"Data modul {modul} bulan {KodeBulanPajak(bulan)} tidak tersedia untuk menghitung setoran masa {kodeMasa}.");
                    }

                    total += bacaan.Baris
                        .Where(x => x.Sah
                                    && x.Asal.TaxType == jenis
                                    && (x.Asal.Direction is AccTaxDirection.WithheldByHospital or AccTaxDirection.SelfPaid)
                                    && string.Equals(x.Asal.TaxPeriodCode?.Trim(), kodeMasa, StringComparison.Ordinal))
                        .Sum(x => x.Asal.RowStatus switch
                        {
                            AccTaxRowStatus.Active or AccTaxRowStatus.Replacement => x.Asal.TaxAmount,
                            AccTaxRowStatus.Reversal => -x.Asal.TaxAmount,
                            _ => 0m
                        });
                }
            }

            var sah = setoran.Setoran
                .Where(x => !x.IsCancelled
                            && x.TaxType == jenis
                            && string.Equals(x.TaxPeriodCode?.Trim(), kodeMasa, StringComparison.Ordinal)
                            && x.Amount > 0m
                            && !string.IsNullOrWhiteSpace(x.Ntpn))
                .ToList();

            var catatan = $"Diturunkan dari setoran Finance masa {kodeMasa}.";

            if (sah.Count == 0)
                return new HasilSetorPajak(TaxDepositStatus.NotDeposited, null, null, catatan);

            var terbaru = sah
                .OrderByDescending(x => x.DepositDate)
                .ThenByDescending(x => x.DepositId ?? string.Empty, StringComparer.Ordinal)
                .First();

            var status = sah.Sum(x => x.Amount) >= total
                ? TaxDepositStatus.Deposited
                : TaxDepositStatus.PartiallyDeposited;

            return new HasilSetorPajak(status, terbaru.DepositDate, terbaru.Ntpn, catatan);
        }

        private async Task<BacaanSumberPajak> AmbilBacaanBulanAsync(
            KonteksPajak konteks,
            string modul,
            int bulan,
            CancellationToken ct)
        {
            if (konteks.BacaanPerBulan.TryGetValue((modul, bulan), out var ada)) return ada;

            var baru = await BacaSumberPajakAsync(konteks, modul, bulan, false, ct);
            konteks.BacaanPerBulan[(modul, bulan)] = baru;

            return baru;
        }

        private async Task<BacaanSetoranPajak> AmbilSetoranMasaAsync(KonteksPajak konteks, int masa, CancellationToken ct)
        {
            if (konteks.SetoranPerMasa.TryGetValue(masa, out var ada)) return ada;

            var baru = await BacaSetoranPajakAsync(konteks, masa, ct);
            konteks.SetoranPerMasa[masa] = baru;

            return baru;
        }

        private async Task<BacaanSetoranPajak> BacaSetoranPajakAsync(KonteksPajak konteks, int masa, CancellationToken ct)
        {
            var kode = KodeBulanPajak(masa);
            var sumber = konteks.SumberSetoran;

            if (sumber is null)
            {
                return new BacaanSetoranPajak
                {
                    Ketersediaan = TaxSourceAvailability.NotRegistered,
                    Pesan = $"Modul {ModulSetoranPajak} belum menyediakan antarmuka setoran pajak."
                };
            }

            var awal = AwalBulanPajak(masa);

            var kueri = new AccTaxSourceQuery
            {
                LegalEntityId = konteks.LegalEntityId,
                PeriodCode = kode,
                StartDate = awal,
                EndDate = awal.AddMonths(1).AddDays(-1)
            };

            var (jawaban, keadaan, jenisGalat) = await PanggilSumberPajakAsync(
                token => sumber.GetTaxDepositsAsync(kueri, token), ct);

            if (keadaan == TaxSourceAvailability.TimedOut)
            {
                konteks.Catatan?.Add(new CatatanSumberPajak(
                    false,
                    $"Antarmuka setoran pajak tidak menjawab dalam 30 detik saat membaca masa {kode}."));

                return new BacaanSetoranPajak
                {
                    Ketersediaan = keadaan,
                    Pesan = $"Antarmuka setoran modul {ModulSetoranPajak} tidak menjawab dalam 30 detik."
                };
            }

            if (keadaan == TaxSourceAvailability.Failed || jawaban is null)
            {
                konteks.Catatan?.Add(new CatatanSumberPajak(
                    true,
                    $"Antarmuka setoran pajak gagal dibaca untuk masa {kode}: {jenisGalat}."));

                return new BacaanSetoranPajak
                {
                    Ketersediaan = TaxSourceAvailability.Failed,
                    Pesan = $"Data setoran dari modul {ModulSetoranPajak} gagal dibaca."
                };
            }

            if (!jawaban.Available)
            {
                return new BacaanSetoranPajak
                {
                    Ketersediaan = TaxSourceAvailability.Unavailable,
                    Pesan = Potong(jawaban.UnavailableReason?.Trim(), PanjangAlasanSumberPajak) is { Length: > 0 } alasan
                        ? alasan
                        : $"Modul {ModulSetoranPajak} menyatakan data setoran pajak tidak tersedia."
                };
            }

            return new BacaanSetoranPajak
            {
                Ketersediaan = TaxSourceAvailability.Available,
                Setoran = (jawaban.Deposits ?? new List<AccTaxDepositRow>()).Where(x => x is not null).ToList()
            };
        }

        private static TaxReconciliationSourceResponse ResponsSumberPajak(BacaanSumberPajak s)
        {
            return new TaxReconciliationSourceResponse
            {
                SourceModule = s.Modul,
                SourceName = s.Nama,
                Availability = s.Ketersediaan,
                AvailabilityName = NamaTampilPajak(s.Ketersediaan),
                Message = s.Pesan,
                RowCount = s.Baris.Count,
                UncountedRowCount = s.Baris.Count(x => !x.Sah),
                MaskingCorrected = s.PenyamaranDiperbaiki
            };
        }

        private static TaxTransactionRowResponse ResponsBarisPajak(BarisPajak b)
        {
            var r = b.Asal;

            return new TaxTransactionRowResponse
            {
                SourceModule = b.Modul,
                SourceName = b.NamaSumber,
                RowId = r.RowId ?? string.Empty,
                BookingDate = r.BookingDate,
                TaxPeriodCode = r.TaxPeriodCode ?? string.Empty,
                DocumentType = r.DocumentType ?? string.Empty,
                DocumentNumber = r.DocumentNumber ?? string.Empty,
                TaxType = r.TaxType,
                TaxTypeName = AccChartOfAccountService.NamaJenisPajak(r.TaxType),
                Direction = r.Direction,
                DirectionName = NamaTampilPajak(r.Direction),
                Side = b.Sisi,
                SideName = NamaTampilPajak(b.Sisi),
                TaxBase = r.TaxBase,
                TaxBaseEmptyReason = r.TaxBaseEmptyReason,
                TaxRatePercent = r.TaxRatePercent,
                TaxRateEmptyReason = r.TaxRateEmptyReason,
                TaxAmount = r.RowStatus == AccTaxRowStatus.Reversal ? -r.TaxAmount : r.TaxAmount,
                RowStatus = r.RowStatus,
                RowStatusName = NamaTampilPajak(r.RowStatus),
                CorrectsRowId = r.CorrectsRowId,
                IsCorrected = r.IsCorrected,
                Counted = b.Dihitung,
                NotCountedReason = b.AlasanTidakDihitung,
                DepositStatus = b.StatusSetor,
                DepositStatusName = NamaTampilPajak(b.StatusSetor),
                DepositDate = b.TanggalSetor,
                Ntpn = b.Ntpn,
                DepositNote = b.CatatanSetor,
                WithholdingSlipNumber = r.WithholdingSlipNumber,
                WithholdingSlipEmptyReason = r.WithholdingSlipEmptyReason,
                JournalLinkStatus = b.Tautan,
                JournalLinkStatusName = NamaTampilPajak(b.Tautan),
                JournalId = b.JurnalId,
                JournalNumber = b.NomorJurnal,
                JournalNote = b.CatatanTautan,
                PartyKind = r.PartyKind,
                PartyKindName = NamaTampilPajak(r.PartyKind),
                PartyName = b.NamaPihak,
                PartyTaxIdMasked = b.NpwpTersamar,
                PartyTaxIdEmptyReason = r.PartyTaxIdEmptyReason,
                Description = r.Description
            };
        }

        private static string NamaTampilPajak<TEnum>(TEnum nilai)
            where TEnum : struct, Enum
        {
            var nama = typeof(TEnum)
                .GetField(nilai.ToString())?
                .GetCustomAttribute<DisplayAttribute>()?
                .GetName();

            return nama ?? Convert.ToInt32(nilai, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
        }

        private static string TanggalPanjangPajak(DateTime tanggal)
            => $"{tanggal.Day.ToString(CultureInfo.InvariantCulture)} {NamaBulan[tanggal.Month - 1]} "
             + tanggal.Year.ToString(CultureInfo.InvariantCulture);

        private static int IndeksBulan(int tahun, int bulan) => tahun * 12 + bulan - 1;

        private static string KodeBulanPajak(int indeks)
            => (indeks / 12).ToString("D4", CultureInfo.InvariantCulture)
             + "-"
             + (indeks % 12 + 1).ToString("D2", CultureInfo.InvariantCulture);

        private static DateTime AwalBulanPajak(int indeks) => new(indeks / 12, indeks % 12 + 1, 1);

        private static bool CobaIndeksBulan(string? kode, out int indeks)
        {
            indeks = 0;

            var bersih = kode?.Trim() ?? string.Empty;
            if (!BentukKodePeriode.IsMatch(bersih)) return false;

            var tahun = int.Parse(bersih[..4], CultureInfo.InvariantCulture);
            if (tahun < 1 || tahun > 9998) return false;

            indeks = IndeksBulan(tahun, int.Parse(bersih[5..], CultureInfo.InvariantCulture));
            return true;
        }

        private static string? Potong(string? nilai, int panjang)
            => nilai is null || nilai.Length <= panjang ? nilai : nilai[..panjang];
    }
}

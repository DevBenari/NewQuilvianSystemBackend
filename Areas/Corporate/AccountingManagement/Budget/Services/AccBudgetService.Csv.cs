using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Services
{
    public partial class AccBudgetService
    {
        public const long BatasUkuranBerkas = 2 * 1024 * 1024;

        public static readonly IReadOnlyList<string> KolomCsv = new[]
        {
            "Kode Akun", "Nama Akun", "Kode Unit Biaya",
            "Jan", "Feb", "Mar", "Apr", "Mei", "Jun", "Jul", "Agu", "Sep", "Okt", "Nov", "Des"
        };

        private const int IndeksBulanPertama = 3;

        private static readonly char[] AwalanRumusCsv = { '=', '+', '-', '@', '\t', '\r' };

        private static readonly Regex PolaRibuan = new(@"^-?\d{1,3}(\.\d{3})+$", RegexOptions.Compiled);

        public async Task<AccountingServiceResult<BudgetCsvFile>> BuildLinesCsvAsync(Guid id, CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<BudgetCsvFile>(_db, ct);
            if (penjaga is not null) return penjaga;

            var anggaran = await AmbilKepalaAsync(id, ct);
            if (anggaran is null) return TidakDitemukan<BudgetCsvFile>();

            var baris = await _db.Set<AccBudgetLine>()
                .AsNoTracking()
                .Where(x => x.BudgetId == anggaran.Id && !x.IsDelete)
                .Select(x => new
                {
                    AccountCode = x.Account != null ? x.Account.AccountCode : string.Empty,
                    AccountName = x.Account != null ? x.Account.AccountName : string.Empty,
                    CostCenterCode = x.CostCenter != null ? x.CostCenter.CostCenterCode : string.Empty,
                    Line = x
                })
                .ToListAsync(ct);

            var isi = new List<IReadOnlyList<string>>();
            var templat = baris.Count == 0;

            if (templat)
            {
                var akun = await _db.Set<AccChartOfAccount>()
                    .AsNoTracking()
                    .Where(x => x.LegalEntityId == anggaran.LegalEntityId && !x.IsDelete && x.IsActive && x.IsPostable
                                && (x.AccountType == AccountType.Revenue || x.AccountType == AccountType.Expense))
                    .OrderBy(x => x.AccountCode)
                    .Select(x => new { x.AccountCode, x.AccountName })
                    .ToListAsync(ct);

                foreach (var a in akun)
                {
                    var sel = new List<string> { AccLedgerCsv.Teks(a.AccountCode), AccLedgerCsv.Teks(a.AccountName), AccLedgerCsv.Teks(string.Empty) };
                    sel.AddRange(Enumerable.Repeat(AccLedgerCsv.Angka(0m), JumlahBulan));
                    isi.Add(sel);
                }
            }
            else
            {
                foreach (var b in baris.OrderBy(x => x.AccountCode, StringComparer.Ordinal).ThenBy(x => x.CostCenterCode, StringComparer.Ordinal))
                {
                    var sel = new List<string> { AccLedgerCsv.Teks(b.AccountCode), AccLedgerCsv.Teks(b.AccountName), AccLedgerCsv.Teks(b.CostCenterCode) };
                    sel.AddRange(NilaiBulan(b.Line).Select(AccLedgerCsv.Angka));
                    isi.Add(sel);
                }
            }

            var kepala = new List<IReadOnlyList<string>>
            {
                AccLedgerCsv.BarisKepala("Anggaran", $"{anggaran.FiscalYear} versi {anggaran.VersionNo}"),
                AccLedgerCsv.BarisKepala("Badan hukum", anggaran.LegalEntity?.LegalEntityName),
                AccLedgerCsv.BarisKepala("Status", LabelStatus(anggaran.BudgetStatus)),
                AccLedgerCsv.BarisKepala(
                    "Isi",
                    templat
                        ? "Templat: isi nilai bulan; akun Beban wajib Kode Unit Biaya, gandakan barisnya untuk setiap unit"
                        : "Baris tersimpan"),
                AccLedgerCsv.BarisKepala("Diunduh", AccLedgerCsv.WaktuUnduh())
            };

            var konten = AccLedgerCsv.Tulis(kepala, KolomCsv.Select(AccLedgerCsv.Teks).ToList(), isi);

            return AccountingServiceResult<BudgetCsvFile>.Ok(
                new BudgetCsvFile
                {
                    Content = konten,
                    FileName = $"anggaran_{anggaran.FiscalYear}_v{anggaran.VersionNo}.csv",
                    RowCount = isi.Count
                },
                templat
                    ? $"Templat anggaran {anggaran.FiscalYear} versi {anggaran.VersionNo} diunduh: {isi.Count} akun."
                    : $"Baris anggaran {anggaran.FiscalYear} versi {anggaran.VersionNo} diunduh: {isi.Count} baris.");
        }

        public async Task<(AccountingServiceResult<BudgetImportResultResponse> Hasil, List<BudgetImportErrorResponse> Galat)> ImportLinesAsync(
            Guid id,
            IFormFile? file,
            Guid actorUserId,
            BudgetActorPermissions izin,
            CancellationToken ct = default)
        {
            var kosong = new List<BudgetImportErrorResponse>();

            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<BudgetImportResultResponse>(_db, ct);
            if (penjaga is not null) return (penjaga, kosong);

            var anggaran = await AmbilKepalaAsync(id, ct);
            if (anggaran is null) return (TidakDitemukan<BudgetImportResultResponse>(), kosong);

            var tidakDapatDiubah = PeriksaDapatDiubah<BudgetImportResultResponse>(anggaran, "diubah");
            if (tidakDapatDiubah is not null) return (tidakDapatDiubah, kosong);

            if (file is null || file.Length == 0)
                return (Tolak("Berkas CSV wajib diunggah."), kosong);

            if (file.Length > BatasUkuranBerkas)
                return (Tolak("Berkas melebihi batas 2 MB. Pecah isinya atau hapus baris yang tidak dipakai."), kosong);

            string teks;
            await using (var aliran = file.OpenReadStream())
            using (var pembaca = new StreamReader(aliran, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
            {
                teks = await pembaca.ReadToEndAsync(ct);
            }

            var barisTeks = teks.Split('\n').Select(x => x.TrimEnd('\r')).ToList();

            var indeksKepala = barisTeks.FindIndex(x =>
            {
                var sel = PecahSel(x);
                return sel.Count > 0 && string.Equals(BersihkanTeks(sel[0]), KolomCsv[0], StringComparison.OrdinalIgnoreCase);
            });

            if (indeksKepala < 0)
            {
                var g = new BudgetImportErrorResponse
                {
                    RowNumber = 1,
                    Column = KolomCsv[0],
                    Message = "Kepala kolom \"Kode Akun\" tidak ditemukan. Unduh templat lalu isi ulang."
                };
                return (Tolak(g.Message), new List<BudgetImportErrorResponse> { g });
            }

            var kepala = PecahSel(barisTeks[indeksKepala]).Select(BersihkanTeks).ToList();
            var kepalaSah = kepala.Count >= KolomCsv.Count
                            && KolomCsv.Select((k, i) => string.Equals(kepala[i], k, StringComparison.OrdinalIgnoreCase)).All(x => x)
                            && kepala.Skip(KolomCsv.Count).All(string.IsNullOrWhiteSpace);

            if (!kepalaSah)
            {
                var g = new BudgetImportErrorResponse
                {
                    RowNumber = indeksKepala + 1,
                    Column = "Kepala kolom",
                    Message = $"Baris {indeksKepala + 1}: kepala kolom tidak sesuai templat ({string.Join("; ", KolomCsv)})."
                };
                return (Tolak(g.Message), new List<BudgetImportErrorResponse> { g });
            }

            var dataMentah = new List<(int Nomor, List<string> Sel)>();

            for (var i = indeksKepala + 1; i < barisTeks.Count; i++)
            {
                var sel = PecahSel(barisTeks[i]);
                if (sel.All(x => string.IsNullOrWhiteSpace(BersihkanTeks(x)))) continue;
                dataMentah.Add((i + 1, sel));
            }

            if (dataMentah.Count > BatasBaris)
                return (Tolak($"Berkas berisi {dataMentah.Count} baris data; paling banyak {BatasBaris} baris."), kosong);

            var akun = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => x.LegalEntityId == anggaran.LegalEntityId && !x.IsDelete)
                .Select(x => new { x.Id, x.AccountCode })
                .ToListAsync(ct);
            var akunMenurutKode = akun
                .GroupBy(x => x.AccountCode.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

            var unit = await _db.Set<MstCostCenter>()
                .AsNoTracking()
                .Where(x => x.LegalEntityId == anggaran.LegalEntityId && !x.IsDelete)
                .Select(x => new { x.Id, x.CostCenterCode })
                .ToListAsync(ct);
            var unitMenurutKode = unit
                .GroupBy(x => x.CostCenterCode.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

            var galat = new List<BudgetImportErrorResponse>();
            var siap = new List<BarisSiap>();

            foreach (var (nomor, selMentah) in dataMentah)
            {
                var sel = selMentah.Select(BersihkanTeks).ToList();
                while (sel.Count < KolomCsv.Count) sel.Add(string.Empty);

                var adaGalat = false;
                Guid idAkun = Guid.Empty;
                Guid? idUnit = null;

                if (string.IsNullOrWhiteSpace(sel[0]))
                {
                    galat.Add(Galat(nomor, KolomCsv[0], true, "kode akun wajib diisi."));
                    adaGalat = true;
                }
                else if (!akunMenurutKode.TryGetValue(sel[0].Trim(), out idAkun))
                {
                    galat.Add(Galat(nomor, KolomCsv[0], true, $"kode akun {sel[0].Trim()} tidak ditemukan pada badan hukum ini."));
                    adaGalat = true;
                }

                if (!string.IsNullOrWhiteSpace(sel[2]))
                {
                    if (unitMenurutKode.TryGetValue(sel[2].Trim(), out var u))
                    {
                        idUnit = u;
                    }
                    else
                    {
                        galat.Add(Galat(nomor, KolomCsv[2], true, $"kode unit biaya {sel[2].Trim()} tidak ditemukan pada badan hukum ini."));
                        adaGalat = true;
                    }
                }

                var nilai = new decimal[JumlahBulan];

                for (var b = 0; b < JumlahBulan; b++)
                {
                    if (!CobaAngka(sel[IndeksBulanPertama + b], out nilai[b]))
                    {
                        galat.Add(Galat(nomor, KolomCsv[IndeksBulanPertama + b], true, $"nilai {NamaBulan[b]} bukan angka yang sah."));
                        adaGalat = true;
                    }
                }

                if (!adaGalat) siap.Add(new BarisSiap(nomor, idAkun, idUnit, nilai));
            }

            galat.AddRange(await ValidasiBarisAsync(anggaran.LegalEntityId, siap, true, ct));
            galat.AddRange(await PeriksaAkunAlokasiAsync(anggaran, siap, true, ct));

            if (galat.Count > 0)
            {
                var urut = galat.OrderBy(x => x.RowNumber).ToList();
                return (Tolak(RingkasGalat(
                        $"Impor dibatalkan: {urut.Count} galat ditemukan, tidak ada baris yang disimpan", urut)),
                    urut.Take(BatasGalat).ToList());
            }

            var hasil = await SimpanBarisAsync(anggaran, siap, actorUserId, izin, " (impor CSV)", ct);

            if (!hasil.Success)
                return (AccountingServiceResult<BudgetImportResultResponse>.Fail(hasil.StatusCode, hasil.Message), kosong);

            return (AccountingServiceResult<BudgetImportResultResponse>.Ok(
                new BudgetImportResultResponse { LineCount = siap.Count, Detail = hasil.Data },
                hasil.Message), kosong);
        }

        private static AccountingServiceResult<BudgetImportResultResponse> Tolak(string pesan)
            => AccountingServiceResult<BudgetImportResultResponse>.Fail(StatusCodes.Status400BadRequest, pesan);

        private static List<string> PecahSel(string baris)
        {
            var hasil = new List<string>();
            var sel = new StringBuilder();
            var dalamKutip = false;

            for (var i = 0; i < baris.Length; i++)
            {
                var c = baris[i];

                if (dalamKutip)
                {
                    if (c == '"' && i + 1 < baris.Length && baris[i + 1] == '"')
                    {
                        sel.Append('"');
                        i++;
                    }
                    else if (c == '"')
                    {
                        dalamKutip = false;
                    }
                    else
                    {
                        sel.Append(c);
                    }
                }
                else if (c == '"')
                {
                    dalamKutip = true;
                }
                else if (c == ';')
                {
                    hasil.Add(sel.ToString());
                    sel.Clear();
                }
                else
                {
                    sel.Append(c);
                }
            }

            hasil.Add(sel.ToString());
            return hasil;
        }

        private static string BersihkanTeks(string nilai)
        {
            var bersih = (nilai ?? string.Empty).Trim();

            if (bersih.Length > 1 && bersih[0] == '\'' && Array.IndexOf(AwalanRumusCsv, bersih[1]) >= 0)
                bersih = bersih[1..];

            return bersih;
        }

        private static bool CobaAngka(string teks, out decimal nilai)
        {
            var s = (teks ?? string.Empty)
                .Replace("Rp", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace(" ", string.Empty)
                .Replace(" ", string.Empty)
                .Trim();

            if (s.Length == 0)
            {
                nilai = 0m;
                return true;
            }

            if (s.Contains(','))
                s = s.Replace(".", string.Empty).Replace(',', '.');
            else if (s.Count(c => c == '.') > 1 || PolaRibuan.IsMatch(s))
                s = s.Replace(".", string.Empty);

            return decimal.TryParse(
                s,
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out nilai);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services
{
    public partial class AccGeneralLedgerService
    {
        private const int JumlahBulanTarget = 12;

        private sealed class NilaiTarget
        {
            public decimal? TargetBulan { get; set; }

            public decimal RealisasiBulan { get; set; }

            public decimal? TargetYtd { get; set; }

            public decimal RealisasiYtd { get; set; }

            public decimal? TargetSetahun { get; set; }

            public bool SemuaNol => (TargetBulan ?? 0m) == 0m
                                    && RealisasiBulan == 0m
                                    && (TargetYtd ?? 0m) == 0m
                                    && RealisasiYtd == 0m
                                    && (TargetSetahun ?? 0m) == 0m;

            public static NilaiTarget Kosong(bool adaTarget) => new()
            {
                TargetBulan = adaTarget ? 0m : null,
                TargetYtd = adaTarget ? 0m : null,
                TargetSetahun = adaTarget ? 0m : null
            };

            public void Tambah(NilaiTarget lain)
            {
                RealisasiBulan += lain.RealisasiBulan;
                RealisasiYtd += lain.RealisasiYtd;
                if (TargetBulan.HasValue) TargetBulan += lain.TargetBulan ?? 0m;
                if (TargetYtd.HasValue) TargetYtd += lain.TargetYtd ?? 0m;
                if (TargetSetahun.HasValue) TargetSetahun += lain.TargetSetahun ?? 0m;
            }

            public RevenueTargetAmountsResponse KeRespons() => new()
            {
                MonthTarget = TargetBulan,
                MonthActual = RealisasiBulan,
                MonthVariance = TargetBulan.HasValue ? RealisasiBulan - TargetBulan.Value : null,
                MonthAchievement = Capaian(RealisasiBulan, TargetBulan),
                YearToDateTarget = TargetYtd,
                YearToDateActual = RealisasiYtd,
                YearToDateVariance = TargetYtd.HasValue ? RealisasiYtd - TargetYtd.Value : null,
                YearToDateAchievement = Capaian(RealisasiYtd, TargetYtd),
                AnnualTarget = TargetSetahun,
                RemainingTarget = TargetSetahun.HasValue ? TargetSetahun.Value - RealisasiYtd : null
            };

            private static decimal? Capaian(decimal realisasi, decimal? target)
                => target is > 0m
                    ? Math.Round(realisasi / target.Value * 100m, 2, MidpointRounding.AwayFromZero)
                    : null;
        }

        private sealed record TargetBerlaku(AccBudget? Versi, Dictionary<Guid, decimal[]> PerAkun);

        public async Task<AccountingServiceResult<RevenueTargetResponse>> GetRevenueTargetAsync(
            RevenueTargetQuery query,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<RevenueTargetResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var siap = await SiapkanPeriodeLaporanAsync<RevenueTargetResponse>(
                query.LegalEntityId, query.PeriodCode, ct);
            if (siap.Gagal is not null) return siap.Gagal;

            var periode = siap.Periode!;

            var awalTahun = await _db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.LegalEntityId == query.LegalEntityId
                            && x.FiscalYear == periode.FiscalYear)
                .MinAsync(x => x.StartDate, ct);

            var akun = await MuatAkunLaporanAsync(query.LegalEntityId, ct);

            var idPendapatan = akun
                .Where(x => x.AccountType == AccountType.Revenue)
                .Select(x => x.Id)
                .ToList();

            var dasar = (await BarisTanpaTutupTahunAsync(query.LegalEntityId, ct))
                .Where(x => idPendapatan.Contains(x.AccountId));

            var kini = await JumlahPerAkunAsync(dasar, periode.StartDate, periode.EndDate, ct);
            var kiniYtd = await JumlahPerAkunAsync(dasar, awalTahun, periode.EndDate, ct);

            var target = await AmbilTargetBerlakuAsync(query.LegalEntityId, periode.FiscalYear, ct);
            var adaTarget = target.Versi is not null;
            var indeksBulan = periode.PeriodMonth - 1;

            var nilaiAkun = new Dictionary<Guid, NilaiTarget>();

            foreach (var id in idPendapatan)
            {
                var n = NilaiTarget.Kosong(adaTarget);
                n.RealisasiBulan = NilaiMenurutJenis(AccountType.Revenue, kini, id);
                n.RealisasiYtd = NilaiMenurutJenis(AccountType.Revenue, kiniYtd, id);

                if (adaTarget && target.PerAkun.TryGetValue(id, out var bulan))
                {
                    n.TargetBulan = bulan[indeksBulan];
                    n.TargetYtd = bulan.Take(indeksBulan + 1).Sum();
                    n.TargetSetahun = bulan.Sum();
                }

                nilaiAkun[id] = n;
            }

            var (baris, total) = SusunBarisTarget(akun, nilaiAkun, adaTarget);

            var namaPeriode = NamaPeriode(periode);
            var namaBadanHukum = await NamaBadanHukumAsync(query.LegalEntityId, ct);

            var hasil = new RevenueTargetResponse
            {
                LegalEntityId = query.LegalEntityId,
                PeriodCode = periode.PeriodCode,
                PeriodName = namaPeriode,
                FiscalYear = periode.FiscalYear,
                PeriodMonth = periode.PeriodMonth,
                PeriodStartDate = periode.StartDate,
                PeriodEndDate = periode.EndDate,
                YearToDateStartDate = awalTahun,
                TargetAvailable = adaTarget,
                TargetBudgetId = target.Versi?.Id,
                TargetVersionNo = target.Versi?.VersionNo,
                TargetApprovedAt = target.Versi?.ApprovedAt,
                TargetUnavailableReason = adaTarget ? null : AlasanTanpaTarget(periode.FiscalYear),
                Rows = baris,
                Total = total.KeRespons()
            };

            return AccountingServiceResult<RevenueTargetResponse>.Ok(
                hasil,
                $"Target pendapatan {namaPeriode} badan hukum {namaBadanHukum} berhasil diambil; {KeteranganTarget(hasil)}.");
        }

        private static string AlasanTanpaTarget(int tahun)
            => $"Belum ada anggaran disetujui untuk {tahun}.";

        private static string KeteranganTarget(RevenueTargetResponse laporan)
            => laporan.TargetAvailable
                ? $"target: Anggaran {laporan.FiscalYear} versi {laporan.TargetVersionNo}"
                : $"belum ada anggaran disetujui untuk {laporan.FiscalYear}";

        private async Task<TargetBerlaku> AmbilTargetBerlakuAsync(Guid legalEntityId, int tahun, CancellationToken ct)
        {
            var perAkun = new Dictionary<Guid, decimal[]>();

            var versi = await _db.Set<AccBudget>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.LegalEntityId == legalEntityId
                            && x.FiscalYear == tahun
                            && x.BudgetStatus == BudgetStatus.Approved)
                .OrderByDescending(x => x.VersionNo)
                .FirstOrDefaultAsync(ct);

            if (versi is null) return new TargetBerlaku(null, perAkun);

            var baris = await _db.Set<AccBudgetLine>()
                .AsNoTracking()
                .Include(x => x.Account)
                .Where(x => x.BudgetId == versi.Id
                            && !x.IsDelete
                            && x.Account != null
                            && x.Account.AccountType == AccountType.Revenue)
                .ToListAsync(ct);

            foreach (var b in baris)
            {
                if (!perAkun.TryGetValue(b.AccountId, out var bulan))
                {
                    bulan = new decimal[JumlahBulanTarget];
                    perAkun[b.AccountId] = bulan;
                }

                var nilai = AccBudgetService.NilaiBulan(b);

                for (var i = 0; i < JumlahBulanTarget; i++)
                {
                    bulan[i] += AccBudgetService.NilaiBertanda(b.Account!.AccountType, b.Account.NormalBalance, nilai[i]);
                }
            }

            return new TargetBerlaku(versi, perAkun);
        }

        private static (List<RevenueTargetRowResponse> Baris, NilaiTarget Total) SusunBarisTarget(
            IReadOnlyList<AkunLaporan> semuaAkun,
            IReadOnlyDictionary<Guid, NilaiTarget> nilaiAkun,
            bool adaTarget)
        {
            var peta = semuaAkun.ToDictionary(x => x.Id);
            var anggota = semuaAkun.Where(x => x.AccountType == AccountType.Revenue).ToList();
            var induk = anggota.ToDictionary(x => x.Id, x => IndukTampilan(x, peta));

            Dictionary<Guid, List<AkunLaporan>> SusunAnak() => anggota
                .GroupBy(x => induk[x.Id] ?? Guid.Empty)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(x => x.AccountCode, StringComparer.Ordinal).ToList());

            var anak = SusunAnak();

            var terjangkau = new HashSet<Guid>();
            var antrean = new Queue<Guid>(new[] { Guid.Empty });

            while (antrean.Count > 0)
            {
                if (!anak.TryGetValue(antrean.Dequeue(), out var daftar)) continue;

                foreach (var a in daftar.Where(x => terjangkau.Add(x.Id)))
                    antrean.Enqueue(a.Id);
            }

            if (terjangkau.Count < anggota.Count)
            {
                foreach (var a in anggota.Where(x => !terjangkau.Contains(x.Id)))
                    induk[a.Id] = null;

                anak = SusunAnak();
            }

            var total = new Dictionary<Guid, NilaiTarget>();

            NilaiTarget Hitung(AkunLaporan a)
            {
                var n = NilaiTarget.Kosong(adaTarget);

                if (nilaiAkun.TryGetValue(a.Id, out var sendiri)) n.Tambah(sendiri);

                if (anak.TryGetValue(a.Id, out var daftar))
                {
                    foreach (var c in daftar) n.Tambah(Hitung(c));
                }

                total[a.Id] = n;
                return n;
            }

            var akar = anak.TryGetValue(Guid.Empty, out var daftarAkar) ? daftarAkar : new List<AkunLaporan>();
            var totalPendapatan = NilaiTarget.Kosong(adaTarget);

            foreach (var a in akar) totalPendapatan.Tambah(Hitung(a));

            var tampil = new Dictionary<Guid, bool>();

            bool Tampil(AkunLaporan a)
            {
                if (tampil.TryGetValue(a.Id, out var sudah)) return sudah;

                var hasilTampil = !total[a.Id].SemuaNol;

                if (anak.TryGetValue(a.Id, out var daftar))
                {
                    foreach (var c in daftar)
                    {
                        if (Tampil(c)) hasilTampil = true;
                    }
                }

                tampil[a.Id] = hasilTampil;
                return hasilTampil;
            }

            var baris = new List<RevenueTargetRowResponse>();

            void Tulis(AkunLaporan a, int kedalaman)
            {
                if (!Tampil(a)) return;

                var punyaAnak = anak.TryGetValue(a.Id, out var daftar);

                baris.Add(new RevenueTargetRowResponse
                {
                    RowKind = punyaAnak ? FinancialStatementRowKind.Group : FinancialStatementRowKind.Account,
                    AccountId = a.Id,
                    ParentAccountId = induk[a.Id],
                    AccountCode = a.AccountCode,
                    AccountName = a.AccountName,
                    Depth = kedalaman,
                    IsActive = a.IsActive,
                    Amounts = total[a.Id].KeRespons()
                });

                if (!punyaAnak) return;

                foreach (var c in daftar!) Tulis(c, kedalaman + 1);
            }

            foreach (var a in akar) Tulis(a, 0);

            return (baris, totalPendapatan);
        }
    }
}

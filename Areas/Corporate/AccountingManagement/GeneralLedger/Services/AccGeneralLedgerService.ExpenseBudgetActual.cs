using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services
{
    public partial class AccGeneralLedgerService
    {
        private const int JumlahBulanAnggaranBeban = 12;

        private const string PemberitahuanUnitBiayaAnggaranBeban =
            "Hanya baris jurnal dan baris anggaran yang mencatat unit biaya ini yang dihitung.";

        private sealed class NilaiAnggaranBeban
        {
            public decimal? AnggaranBulan { get; set; }

            public decimal RealisasiBulan { get; set; }

            public decimal? AnggaranYtd { get; set; }

            public decimal RealisasiYtd { get; set; }

            public decimal? AnggaranSetahun { get; set; }

            public bool SemuaNol => (AnggaranBulan ?? 0m) == 0m
                                    && RealisasiBulan == 0m
                                    && (AnggaranYtd ?? 0m) == 0m
                                    && RealisasiYtd == 0m
                                    && (AnggaranSetahun ?? 0m) == 0m;

            public static NilaiAnggaranBeban Kosong(bool adaAnggaran) => new()
            {
                AnggaranBulan = adaAnggaran ? 0m : null,
                AnggaranYtd = adaAnggaran ? 0m : null,
                AnggaranSetahun = adaAnggaran ? 0m : null
            };

            public void Tambah(NilaiAnggaranBeban lain)
            {
                RealisasiBulan += lain.RealisasiBulan;
                RealisasiYtd += lain.RealisasiYtd;
                if (AnggaranBulan.HasValue) AnggaranBulan += lain.AnggaranBulan ?? 0m;
                if (AnggaranYtd.HasValue) AnggaranYtd += lain.AnggaranYtd ?? 0m;
                if (AnggaranSetahun.HasValue) AnggaranSetahun += lain.AnggaranSetahun ?? 0m;
            }

            public ExpenseBudgetActualAmountsResponse KeRespons() => new()
            {
                MonthBudget = AnggaranBulan,
                MonthActual = RealisasiBulan,
                MonthVariance = AnggaranBulan.HasValue ? RealisasiBulan - AnggaranBulan.Value : null,
                MonthUsage = Terpakai(RealisasiBulan, AnggaranBulan),
                MonthFlag = Tanda(RealisasiBulan, AnggaranBulan),
                YearToDateBudget = AnggaranYtd,
                YearToDateActual = RealisasiYtd,
                YearToDateVariance = AnggaranYtd.HasValue ? RealisasiYtd - AnggaranYtd.Value : null,
                YearToDateUsage = Terpakai(RealisasiYtd, AnggaranYtd),
                YearToDateFlag = Tanda(RealisasiYtd, AnggaranYtd),
                AnnualBudget = AnggaranSetahun,
                RemainingBudget = AnggaranSetahun.HasValue ? AnggaranSetahun.Value - RealisasiYtd : null
            };

            private static decimal? Terpakai(decimal realisasi, decimal? anggaran)
                => anggaran is > 0m
                    ? Math.Round(realisasi / anggaran.Value * 100m, 2, MidpointRounding.AwayFromZero)
                    : null;

            private static BudgetUsageFlag? Tanda(decimal realisasi, decimal? anggaran)
            {
                if (!anggaran.HasValue) return null;

                if (anggaran.Value > 0m && realisasi > anggaran.Value) return BudgetUsageFlag.OverBudget;

                if (anggaran.Value == 0m && realisasi > 0m) return BudgetUsageFlag.NoBudget;

                return null;
            }
        }

        private sealed record AnggaranBebanBerlaku(AccBudget? Versi, Dictionary<Guid, decimal[]> PerAkun);

        public async Task<AccountingServiceResult<ExpenseBudgetActualResponse>> GetExpenseBudgetActualAsync(
            ExpenseBudgetActualQuery query,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<ExpenseBudgetActualResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var siap = await SiapkanPeriodeLaporanAsync<ExpenseBudgetActualResponse>(
                query.LegalEntityId, query.PeriodCode, ct);
            if (siap.Gagal is not null) return siap.Gagal;

            var periode = siap.Periode!;

            MstCostCenter? unitBiaya = null;

            if (query.CostCenterId.HasValue)
            {
                unitBiaya = await CariUnitBiayaAsync(query.LegalEntityId, query.CostCenterId.Value, ct);

                if (unitBiaya is null)
                {
                    return AccountingServiceResult<ExpenseBudgetActualResponse>.Fail(
                        StatusCodes.Status400BadRequest,
                        "Unit biaya tidak ditemukan pada badan hukum ini.");
                }
            }

            var awalTahun = await _db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.LegalEntityId == query.LegalEntityId
                            && x.FiscalYear == periode.FiscalYear)
                .MinAsync(x => x.StartDate, ct);

            var akun = await MuatAkunLaporanAsync(query.LegalEntityId, ct);

            var akunAlokasi = await AccCostAllocationService.IdAkunAlokasiAsync(_db, query.LegalEntityId, ct);

            var idAlokasi = akunAlokasi is { } pasangan
                ? new HashSet<Guid> { pasangan.Keluar, pasangan.Masuk }
                : new HashSet<Guid>();

            var anggota = akun
                .Where(x => x.AccountType == AccountType.Expense && !idAlokasi.Contains(x.Id))
                .ToList();

            var idBeban = anggota.Select(x => x.Id).ToList();

            var dasar = (await BarisTanpaTutupTahunAsync(query.LegalEntityId, ct))
                .Where(x => idBeban.Contains(x.AccountId));

            if (unitBiaya is not null)
            {
                var idUnit = unitBiaya.Id;
                dasar = dasar.Where(x => x.CostCenterId == idUnit);
            }

            var kini = await JumlahPerAkunAsync(dasar, periode.StartDate, periode.EndDate, ct);
            var kiniYtd = await JumlahPerAkunAsync(dasar, awalTahun, periode.EndDate, ct);

            var anggaran = await AmbilAnggaranBebanBerlakuAsync(
                query.LegalEntityId, periode.FiscalYear, unitBiaya?.Id, idAlokasi, ct);
            var adaAnggaran = anggaran.Versi is not null;
            var indeksBulan = periode.PeriodMonth - 1;

            var nilaiAkun = new Dictionary<Guid, NilaiAnggaranBeban>();

            foreach (var id in idBeban)
            {
                var n = NilaiAnggaranBeban.Kosong(adaAnggaran);
                n.RealisasiBulan = NilaiMenurutJenis(AccountType.Expense, kini, id);
                n.RealisasiYtd = NilaiMenurutJenis(AccountType.Expense, kiniYtd, id);

                if (adaAnggaran && anggaran.PerAkun.TryGetValue(id, out var bulan))
                {
                    n.AnggaranBulan = bulan[indeksBulan];
                    n.AnggaranYtd = bulan.Take(indeksBulan + 1).Sum();
                    n.AnggaranSetahun = bulan.Sum();
                }

                nilaiAkun[id] = n;
            }

            var (baris, total) = SusunBarisAnggaranBeban(akun, anggota, nilaiAkun, adaAnggaran);

            var namaPeriode = NamaPeriode(periode);
            var namaBadanHukum = await NamaBadanHukumAsync(query.LegalEntityId, ct);

            var hasil = new ExpenseBudgetActualResponse
            {
                LegalEntityId = query.LegalEntityId,
                PeriodCode = periode.PeriodCode,
                PeriodName = namaPeriode,
                FiscalYear = periode.FiscalYear,
                PeriodMonth = periode.PeriodMonth,
                PeriodStartDate = periode.StartDate,
                PeriodEndDate = periode.EndDate,
                YearToDateStartDate = awalTahun,
                BudgetAvailable = adaAnggaran,
                BudgetId = anggaran.Versi?.Id,
                BudgetVersionNo = anggaran.Versi?.VersionNo,
                BudgetApprovedAt = anggaran.Versi?.ApprovedAt,
                BudgetUnavailableReason = adaAnggaran ? null : AlasanTanpaAnggaranBeban(periode.FiscalYear),
                CostCenterId = unitBiaya?.Id,
                CostCenterCode = unitBiaya?.CostCenterCode,
                CostCenterName = unitBiaya?.CostCenterName,
                CostCenterNotice = unitBiaya is null ? null : PemberitahuanUnitBiayaAnggaranBeban,
                AllocationNotice = akunAlokasi is { } alokasi
                    ? $"Realisasi adalah beban langsung. Akun alokasi biaya {KodeAkunLaporan(akun, alokasi.Keluar)} dan {KodeAkunLaporan(akun, alokasi.Masuk)} tidak dihitung."
                    : null,
                Rows = baris,
                Total = total.KeRespons()
            };

            return AccountingServiceResult<ExpenseBudgetActualResponse>.Ok(
                hasil,
                $"Realisasi anggaran beban {namaPeriode} badan hukum {namaBadanHukum} unit {SebutUnitAnggaranBeban(hasil)} berhasil diambil; {KeteranganAnggaranBeban(hasil)}.");
        }

        private static string AlasanTanpaAnggaranBeban(int tahun)
            => $"Belum ada anggaran disetujui untuk {tahun}.";

        private static string SebutUnitAnggaranBeban(ExpenseBudgetActualResponse laporan)
            => laporan.CostCenterCode ?? "semua unit";

        private static string KeteranganAnggaranBeban(ExpenseBudgetActualResponse laporan)
            => laporan.BudgetAvailable
                ? $"anggaran: Anggaran {laporan.FiscalYear} versi {laporan.BudgetVersionNo}"
                : $"belum ada anggaran disetujui untuk {laporan.FiscalYear}";

        private static string KodeAkunLaporan(IReadOnlyList<AkunLaporan> akun, Guid idAkun)
            => akun.FirstOrDefault(x => x.Id == idAkun)?.AccountCode ?? idAkun.ToString();

        private async Task<AnggaranBebanBerlaku> AmbilAnggaranBebanBerlakuAsync(
            Guid legalEntityId,
            int tahun,
            Guid? idUnit,
            IReadOnlySet<Guid> idAlokasi,
            CancellationToken ct)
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

            if (versi is null) return new AnggaranBebanBerlaku(null, perAkun);

            var kueri = _db.Set<AccBudgetLine>()
                .AsNoTracking()
                .Include(x => x.Account)
                .Where(x => x.BudgetId == versi.Id
                            && !x.IsDelete
                            && x.Account != null
                            && x.Account.AccountType == AccountType.Expense);

            if (idUnit.HasValue)
            {
                var unit = idUnit.Value;
                kueri = kueri.Where(x => x.CostCenterId == unit);
            }

            var baris = await kueri.ToListAsync(ct);

            foreach (var b in baris.Where(x => !idAlokasi.Contains(x.AccountId)))
            {
                if (!perAkun.TryGetValue(b.AccountId, out var bulan))
                {
                    bulan = new decimal[JumlahBulanAnggaranBeban];
                    perAkun[b.AccountId] = bulan;
                }

                var nilai = AccBudgetService.NilaiBulan(b);

                for (var i = 0; i < JumlahBulanAnggaranBeban; i++)
                {
                    bulan[i] += AccBudgetService.NilaiBertanda(b.Account!.AccountType, b.Account.NormalBalance, nilai[i]);
                }
            }

            return new AnggaranBebanBerlaku(versi, perAkun);
        }

        private static (List<ExpenseBudgetActualRowResponse> Baris, NilaiAnggaranBeban Total) SusunBarisAnggaranBeban(
            IReadOnlyList<AkunLaporan> semuaAkun,
            IReadOnlyList<AkunLaporan> anggota,
            IReadOnlyDictionary<Guid, NilaiAnggaranBeban> nilaiAkun,
            bool adaAnggaran)
        {
            var peta = semuaAkun.ToDictionary(x => x.Id);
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

            var total = new Dictionary<Guid, NilaiAnggaranBeban>();

            NilaiAnggaranBeban Hitung(AkunLaporan a)
            {
                var n = NilaiAnggaranBeban.Kosong(adaAnggaran);

                if (nilaiAkun.TryGetValue(a.Id, out var sendiri)) n.Tambah(sendiri);

                if (anak.TryGetValue(a.Id, out var daftar))
                {
                    foreach (var c in daftar) n.Tambah(Hitung(c));
                }

                total[a.Id] = n;
                return n;
            }

            var akar = anak.TryGetValue(Guid.Empty, out var daftarAkar) ? daftarAkar : new List<AkunLaporan>();
            var totalBeban = NilaiAnggaranBeban.Kosong(adaAnggaran);

            foreach (var a in akar) totalBeban.Tambah(Hitung(a));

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

            var baris = new List<ExpenseBudgetActualRowResponse>();

            void Tulis(AkunLaporan a, int kedalaman)
            {
                if (!Tampil(a)) return;

                var punyaAnak = anak.TryGetValue(a.Id, out var daftar);

                baris.Add(new ExpenseBudgetActualRowResponse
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

            return (baris, totalBeban);
        }
    }
}

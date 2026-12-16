using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using System.Globalization;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services
{
    public partial class AccGeneralLedgerService
    {
        private const int BatasBarisUnduhan = 50000;

        public async Task<AccountingServiceResult<LedgerExportFile>> BuildMovementCsvAsync(
            LedgerMovementQuery query,
            CancellationToken ct = default)
        {
            var siap = await SiapkanMutasiAsync<LedgerExportFile>(query, ct);
            if (siap.Gagal is not null) return siap.Gagal;

            var konteks = siap.Konteks!;

            var jumlah = await konteks.DalamRentang.CountAsync(ct);

            if (jumlah > BatasBarisUnduhan)
                return TolakMutasiTerlaluBanyak($"{jumlah:N0} baris");

            var semua = await UrutkanMutasi(konteks.DalamRentang)
                .Take(BatasBarisUnduhan + 1)
                .ToListAsync(ct);

            if (semua.Count > BatasBarisUnduhan)
                return TolakMutasiTerlaluBanyak($"lebih dari {BatasBarisUnduhan:N0} baris");
            var mutasi = await PetakanMutasiAsync(semua, konteks.SaldoPembuka, ct);

            var namaBadanHukum = await NamaBadanHukumAsync(query.LegalEntityId, ct);
            var dari = query.DateFrom.HasValue ? AccLedgerCsv.Tanggal(query.DateFrom.Value.Date) : "awal data";
            var sampai = query.DateTo.HasValue ? AccLedgerCsv.Tanggal(query.DateTo.Value.Date) : "akhir data";

            var kepala = new List<IReadOnlyList<string>>
            {
                AccLedgerCsv.BarisKepala("Laporan", "Buku Besar"),
                AccLedgerCsv.BarisKepala("Badan Hukum", namaBadanHukum),
                AccLedgerCsv.BarisKepala("Akun", $"{konteks.Akun.AccountCode} - {konteks.Akun.AccountName}"),
                AccLedgerCsv.BarisKepala("Rentang", $"{dari} s.d. {sampai}"),
                AccLedgerCsv.BarisKepala(
                    "Unit Biaya",
                    konteks.UnitBiaya is null
                        ? "Semua unit biaya"
                        : $"{konteks.UnitBiaya.CostCenterCode} - {konteks.UnitBiaya.CostCenterName}"),
                AccLedgerCsv.BarisKepala("Diunduh", AccLedgerCsv.WaktuUnduh())
            };

            if (konteks.UnitBiaya is not null)
            {
                kepala.Add(AccLedgerCsv.BarisKepala(
                    "Catatan",
                    "Saldo pada berkas ini hanya bagian akun yang mencatat unit biaya tersebut."));
            }

            var kolom = new[]
            {
                AccLedgerCsv.Teks("Tanggal"),
                AccLedgerCsv.Teks("No. Jurnal"),
                AccLedgerCsv.Teks("Jenis Jurnal"),
                AccLedgerCsv.Teks("Asal"),
                AccLedgerCsv.Teks("No. Dokumen"),
                AccLedgerCsv.Teks("Unit Biaya"),
                AccLedgerCsv.Teks("Keterangan"),
                AccLedgerCsv.Teks("Debit"),
                AccLedgerCsv.Teks("Kredit"),
                AccLedgerCsv.Teks("Saldo")
            };

            var isi = new List<IReadOnlyList<string>>
            {
                BarisRingkasMutasi("Saldo awal", null, null, konteks.SaldoPembuka)
            };

            foreach (var m in mutasi)
            {
                isi.Add(new[]
                {
                    AccLedgerCsv.Tanggal(m.AccountingDate),
                    AccLedgerCsv.Teks(m.JournalNumber),
                    AccLedgerCsv.Teks(m.JournalTypeCode),
                    AccLedgerCsv.Teks(m.SourceLabel),
                    AccLedgerCsv.Teks(m.DocumentNumber),
                    AccLedgerCsv.Teks(m.CostCenterCode is null ? null : $"{m.CostCenterCode} - {m.CostCenterName}"),
                    AccLedgerCsv.Teks(m.Description),
                    AccLedgerCsv.Angka(m.DebitAmount),
                    AccLedgerCsv.Angka(m.CreditAmount),
                    AccLedgerCsv.Angka(m.RunningBalance)
                });
            }

            var totalDebit = mutasi.Sum(x => x.DebitAmount);
            var totalKredit = mutasi.Sum(x => x.CreditAmount);

            isi.Add(BarisRingkasMutasi(
                "Saldo akhir",
                totalDebit,
                totalKredit,
                konteks.SaldoPembuka + totalDebit - totalKredit));

            var segmenDari = query.DateFrom.HasValue
                ? query.DateFrom.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture)
                : "awal";
            var segmenSampai = query.DateTo.HasValue
                ? query.DateTo.Value.ToString("yyyyMMdd", CultureInfo.InvariantCulture)
                : "akhir";

            var berkas = new LedgerExportFile
            {
                Content = AccLedgerCsv.Tulis(kepala, kolom, isi),
                FileName = $"buku-besar_{SegmenNamaBerkas(konteks.Akun.AccountCode)}_{segmenDari}-{segmenSampai}.csv",
                RowCount = mutasi.Count
            };

            return AccountingServiceResult<LedgerExportFile>.Ok(
                berkas, $"Buku besar akun {konteks.Akun.AccountCode} berhasil diunduh.");
        }

        public async Task<AccountingServiceResult<LedgerExportFile>> BuildTrialBalanceCsvAsync(
            TrialBalanceQuery query,
            CancellationToken ct = default)
        {
            var neraca = await GetTrialBalanceAsync(query, ct);

            if (!neraca.Success || neraca.Data is null)
                return AccountingServiceResult<LedgerExportFile>.Fail(neraca.StatusCode, neraca.Message);

            var data = neraca.Data;

            if (data.Rows.Count > BatasBarisUnduhan)
            {
                return AccountingServiceResult<LedgerExportFile>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Neraca saldo terlalu banyak untuk diunduh sekaligus ({data.Rows.Count:N0} baris akun).");
            }

            var namaBadanHukum = await NamaBadanHukumAsync(query.LegalEntityId, ct);

            var kepala = new List<IReadOnlyList<string>>
            {
                AccLedgerCsv.BarisKepala("Laporan", "Neraca Saldo"),
                AccLedgerCsv.BarisKepala("Badan Hukum", namaBadanHukum),
                AccLedgerCsv.BarisKepala("Periode", $"{data.PeriodName} ({data.PeriodCode})"),
                AccLedgerCsv.BarisKepala("Diunduh", AccLedgerCsv.WaktuUnduh())
            };

            var kolom = new[]
            {
                AccLedgerCsv.Teks("Kode Akun"),
                AccLedgerCsv.Teks("Nama Akun"),
                AccLedgerCsv.Teks("Saldo Awal"),
                AccLedgerCsv.Teks("Debit"),
                AccLedgerCsv.Teks("Kredit"),
                AccLedgerCsv.Teks("Saldo Akhir")
            };

            var isi = new List<IReadOnlyList<string>>();

            foreach (var baris in data.Rows)
            {
                isi.Add(new[]
                {
                    AccLedgerCsv.Teks(baris.AccountCode),
                    AccLedgerCsv.Teks(baris.AccountName),
                    AccLedgerCsv.Angka(baris.OpeningBalance),
                    AccLedgerCsv.Angka(baris.TotalDebit),
                    AccLedgerCsv.Angka(baris.TotalCredit),
                    AccLedgerCsv.Angka(baris.ClosingBalance)
                });
            }

            isi.Add(new[]
            {
                string.Empty,
                AccLedgerCsv.Teks("Total"),
                string.Empty,
                AccLedgerCsv.Angka(data.TotalDebit),
                AccLedgerCsv.Angka(data.TotalCredit),
                string.Empty
            });

            isi.Add(new[]
            {
                string.Empty,
                AccLedgerCsv.Teks("Status"),
                AccLedgerCsv.Teks(data.IsBalanced
                    ? "Seimbang"
                    : $"Tidak seimbang, selisih {AccLedgerCsv.Angka(data.TotalDebit - data.TotalCredit)}"),
                string.Empty,
                string.Empty,
                string.Empty
            });

            var berkas = new LedgerExportFile
            {
                Content = AccLedgerCsv.Tulis(kepala, kolom, isi),
                FileName = $"neraca-saldo_{SegmenNamaBerkas(data.PeriodCode)}.csv",
                RowCount = data.Rows.Count
            };

            return AccountingServiceResult<LedgerExportFile>.Ok(
                berkas, $"Neraca saldo {data.PeriodName} berhasil diunduh.");
        }

        public async Task<AccountingServiceResult<LedgerExportFile>> BuildIncomeStatementCsvAsync(
            IncomeStatementQuery query,
            CancellationToken ct = default)
        {
            var laporan = await GetIncomeStatementAsync(query, ct);

            if (!laporan.Success || laporan.Data is null)
                return AccountingServiceResult<LedgerExportFile>.Fail(laporan.StatusCode, laporan.Message);

            var data = laporan.Data;
            var namaBadanHukum = await NamaBadanHukumAsync(query.LegalEntityId, ct);

            var kepala = new List<IReadOnlyList<string>>
            {
                AccLedgerCsv.BarisKepala("Laporan", "Laba Rugi"),
                AccLedgerCsv.BarisKepala("Badan Hukum", namaBadanHukum),
                AccLedgerCsv.BarisKepala("Periode", $"{data.PeriodName} ({data.PeriodCode})"),
                AccLedgerCsv.BarisKepala(
                    "YTD",
                    $"{AccLedgerCsv.Tanggal(data.YearToDateStartDate)} s.d. {AccLedgerCsv.Tanggal(data.PeriodEndDate)}"),
                AccLedgerCsv.BarisKepala(
                    "Pembanding",
                    data.ComparisonAvailable
                        ? $"{data.ComparisonPeriodName} ({data.ComparisonPeriodCode})"
                        : data.ComparisonUnavailableReason),
                AccLedgerCsv.BarisKepala(
                    "Unit Biaya",
                    data.CostCenterId is null
                        ? "Semua unit biaya"
                        : $"{data.CostCenterCode} - {data.CostCenterName}"),
                AccLedgerCsv.BarisKepala(
                    "Akun Bersaldo Nol",
                    query.IncludeZeroAccounts ? "Ditampilkan" : "Disembunyikan"),
                AccLedgerCsv.BarisKepala("Diunduh", AccLedgerCsv.WaktuUnduh())
            };

            if (!string.IsNullOrWhiteSpace(data.CostCenterNotice))
                kepala.Add(AccLedgerCsv.BarisKepala("Catatan", data.CostCenterNotice));

            var kolom = new[]
            {
                AccLedgerCsv.Teks("Kode Akun"),
                AccLedgerCsv.Teks("Nama Akun"),
                AccLedgerCsv.Teks("Periode"),
                AccLedgerCsv.Teks("Pembanding"),
                AccLedgerCsv.Teks("Selisih"),
                AccLedgerCsv.Teks("YTD"),
                AccLedgerCsv.Teks("YTD Pembanding"),
                AccLedgerCsv.Teks("Selisih YTD")
            };

            var isi = new List<IReadOnlyList<string>>();
            var jumlahBaris = 0;

            foreach (var bagian in data.Sections)
            {
                isi.Add(BarisLaporanKeuangan(string.Empty, bagian.Title.ToUpperInvariant(), null));

                foreach (var b in bagian.Rows)
                {
                    isi.Add(BarisLaporanKeuangan(
                        b.AccountCode,
                        new string(' ', b.Depth * 2) + b.AccountName,
                        b.Amounts));
                    jumlahBaris++;
                }

                isi.Add(BarisLaporanKeuangan(string.Empty, $"Total {bagian.Title}", bagian.Total));
            }

            isi.Add(BarisLaporanKeuangan(string.Empty, "Laba (Rugi) Bersih", data.NetIncome));

            var segmenUnit = data.CostCenterCode is null ? string.Empty : $"_{SegmenNamaBerkas(data.CostCenterCode)}";

            var berkas = new LedgerExportFile
            {
                Content = AccLedgerCsv.Tulis(kepala, kolom, isi),
                FileName = $"laba-rugi_{SegmenNamaBerkas(data.PeriodCode)}{segmenUnit}.csv",
                RowCount = jumlahBaris
            };

            return AccountingServiceResult<LedgerExportFile>.Ok(
                berkas, $"Laba rugi {data.PeriodName} berhasil diunduh.");
        }

        private static IReadOnlyList<string> BarisLaporanKeuangan(
            string kode,
            string nama,
            FinancialStatementAmountsResponse? nilai,
            bool denganYtd = true)
        {
            static string Sel(decimal? angka) => angka.HasValue ? AccLedgerCsv.Angka(angka.Value) : string.Empty;

            var sel = new List<string>
            {
                string.IsNullOrEmpty(kode) ? string.Empty : AccLedgerCsv.Teks(kode),
                AccLedgerCsv.Teks(nama),
                nilai is null ? string.Empty : AccLedgerCsv.Angka(nilai.Current),
                Sel(nilai?.Comparison),
                Sel(nilai?.Variance)
            };

            if (denganYtd)
            {
                sel.Add(Sel(nilai?.CurrentYearToDate));
                sel.Add(Sel(nilai?.ComparisonYearToDate));
                sel.Add(Sel(nilai?.VarianceYearToDate));
            }

            return sel;
        }

        public async Task<AccountingServiceResult<LedgerExportFile>> BuildRevenueTargetCsvAsync(
            RevenueTargetQuery query,
            CancellationToken ct = default)
        {
            var laporan = await GetRevenueTargetAsync(query, ct);

            if (!laporan.Success || laporan.Data is null)
                return AccountingServiceResult<LedgerExportFile>.Fail(laporan.StatusCode, laporan.Message);

            var data = laporan.Data;
            var namaBadanHukum = await NamaBadanHukumAsync(query.LegalEntityId, ct);

            var kepala = new List<IReadOnlyList<string>>
            {
                AccLedgerCsv.BarisKepala("Laporan", "Target Pendapatan"),
                AccLedgerCsv.BarisKepala("Badan Hukum", namaBadanHukum),
                AccLedgerCsv.BarisKepala("Periode", $"{data.PeriodName} ({data.PeriodCode})"),
                AccLedgerCsv.BarisKepala(
                    "Kumulatif",
                    $"{AccLedgerCsv.Tanggal(data.YearToDateStartDate)} s.d. {AccLedgerCsv.Tanggal(data.PeriodEndDate)}"),
                AccLedgerCsv.BarisKepala(
                    "Target",
                    data.TargetAvailable
                        ? $"Anggaran {data.FiscalYear} versi {data.TargetVersionNo}"
                        : data.TargetUnavailableReason),
                AccLedgerCsv.BarisKepala("Diunduh", AccLedgerCsv.WaktuUnduh())
            };

            var kolom = new[]
            {
                AccLedgerCsv.Teks("Kode Akun"),
                AccLedgerCsv.Teks("Nama Akun"),
                AccLedgerCsv.Teks("Target Bulan"),
                AccLedgerCsv.Teks("Realisasi Bulan"),
                AccLedgerCsv.Teks("Selisih Bulan"),
                AccLedgerCsv.Teks("Capaian Bulan (%)"),
                AccLedgerCsv.Teks("Target Kumulatif"),
                AccLedgerCsv.Teks("Realisasi Kumulatif"),
                AccLedgerCsv.Teks("Selisih Kumulatif"),
                AccLedgerCsv.Teks("Capaian Kumulatif (%)"),
                AccLedgerCsv.Teks("Target Setahun"),
                AccLedgerCsv.Teks("Sisa Target")
            };

            var isi = new List<IReadOnlyList<string>>();

            foreach (var b in data.Rows)
            {
                isi.Add(BarisTargetPendapatan(
                    b.AccountCode,
                    new string(' ', b.Depth * 2) + b.AccountName,
                    b.Amounts));
            }

            isi.Add(BarisTargetPendapatan(string.Empty, "Total Pendapatan", data.Total));

            var berkas = new LedgerExportFile
            {
                Content = AccLedgerCsv.Tulis(kepala, kolom, isi),
                FileName = $"target-pendapatan_{SegmenNamaBerkas(data.PeriodCode)}.csv",
                RowCount = data.Rows.Count
            };

            return AccountingServiceResult<LedgerExportFile>.Ok(
                berkas,
                $"Target pendapatan {data.PeriodName} badan hukum {namaBadanHukum} diunduh: {data.Rows.Count} baris; {KeteranganTarget(data)}.");
        }

        private static IReadOnlyList<string> BarisTargetPendapatan(
            string kode,
            string nama,
            RevenueTargetAmountsResponse nilai)
        {
            static string Sel(decimal? angka) => angka.HasValue ? AccLedgerCsv.Angka(angka.Value) : string.Empty;

            return new List<string>
            {
                string.IsNullOrEmpty(kode) ? string.Empty : AccLedgerCsv.Teks(kode),
                AccLedgerCsv.Teks(nama),
                Sel(nilai.MonthTarget),
                Sel(nilai.MonthActual),
                Sel(nilai.MonthVariance),
                Sel(nilai.MonthAchievement),
                Sel(nilai.YearToDateTarget),
                Sel(nilai.YearToDateActual),
                Sel(nilai.YearToDateVariance),
                Sel(nilai.YearToDateAchievement),
                Sel(nilai.AnnualTarget),
                Sel(nilai.RemainingTarget)
            };
        }

        public async Task<AccountingServiceResult<LedgerExportFile>> BuildExpenseBudgetActualCsvAsync(
            ExpenseBudgetActualQuery query,
            CancellationToken ct = default)
        {
            var laporan = await GetExpenseBudgetActualAsync(query, ct);

            if (!laporan.Success || laporan.Data is null)
                return AccountingServiceResult<LedgerExportFile>.Fail(laporan.StatusCode, laporan.Message);

            var data = laporan.Data;
            var namaBadanHukum = await NamaBadanHukumAsync(query.LegalEntityId, ct);

            var kepala = new List<IReadOnlyList<string>>
            {
                AccLedgerCsv.BarisKepala("Laporan", "Realisasi Anggaran Beban"),
                AccLedgerCsv.BarisKepala("Badan Hukum", namaBadanHukum),
                AccLedgerCsv.BarisKepala("Periode", $"{data.PeriodName} ({data.PeriodCode})"),
                AccLedgerCsv.BarisKepala(
                    "Kumulatif",
                    $"{AccLedgerCsv.Tanggal(data.YearToDateStartDate)} s.d. {AccLedgerCsv.Tanggal(data.PeriodEndDate)}"),
                AccLedgerCsv.BarisKepala(
                    "Unit",
                    data.CostCenterId is null
                        ? "Semua unit"
                        : $"{data.CostCenterCode} - {data.CostCenterName}"),
                AccLedgerCsv.BarisKepala(
                    "Anggaran",
                    data.BudgetAvailable
                        ? $"Anggaran {data.FiscalYear} versi {data.BudgetVersionNo}"
                        : data.BudgetUnavailableReason)
            };

            if (!string.IsNullOrWhiteSpace(data.AllocationNotice))
                kepala.Add(AccLedgerCsv.BarisKepala("Catatan Alokasi", data.AllocationNotice));

            kepala.Add(AccLedgerCsv.BarisKepala("Diunduh", AccLedgerCsv.WaktuUnduh()));

            var kolom = new[]
            {
                AccLedgerCsv.Teks("Kode Akun"),
                AccLedgerCsv.Teks("Nama Akun"),
                AccLedgerCsv.Teks("Anggaran Bulan"),
                AccLedgerCsv.Teks("Realisasi Bulan"),
                AccLedgerCsv.Teks("Selisih Bulan"),
                AccLedgerCsv.Teks("Terpakai Bulan (%)"),
                AccLedgerCsv.Teks("Tanda Bulan"),
                AccLedgerCsv.Teks("Anggaran Kumulatif"),
                AccLedgerCsv.Teks("Realisasi Kumulatif"),
                AccLedgerCsv.Teks("Selisih Kumulatif"),
                AccLedgerCsv.Teks("Terpakai Kumulatif (%)"),
                AccLedgerCsv.Teks("Tanda Kumulatif"),
                AccLedgerCsv.Teks("Anggaran Setahun"),
                AccLedgerCsv.Teks("Sisa Anggaran")
            };

            var isi = new List<IReadOnlyList<string>>();

            foreach (var b in data.Rows)
            {
                isi.Add(BarisAnggaranBeban(
                    b.AccountCode,
                    new string(' ', b.Depth * 2) + b.AccountName,
                    b.Amounts));
            }

            isi.Add(BarisAnggaranBeban(string.Empty, "Total Beban", data.Total));

            var segmenUnit = data.CostCenterCode is null ? string.Empty : $"_{SegmenNamaBerkas(data.CostCenterCode)}";

            var berkas = new LedgerExportFile
            {
                Content = AccLedgerCsv.Tulis(kepala, kolom, isi),
                FileName = $"realisasi-anggaran-beban_{SegmenNamaBerkas(data.PeriodCode)}{segmenUnit}.csv",
                RowCount = data.Rows.Count
            };

            return AccountingServiceResult<LedgerExportFile>.Ok(
                berkas,
                $"Realisasi anggaran beban {data.PeriodName} badan hukum {namaBadanHukum} unit {SebutUnitAnggaranBeban(data)} diunduh: {data.Rows.Count} baris; {KeteranganAnggaranBeban(data)}.");
        }

        private static IReadOnlyList<string> BarisAnggaranBeban(
            string kode,
            string nama,
            ExpenseBudgetActualAmountsResponse nilai)
        {
            static string Sel(decimal? angka) => angka.HasValue ? AccLedgerCsv.Angka(angka.Value) : string.Empty;

            static string Tanda(BudgetUsageFlag? tanda) => tanda.HasValue
                ? AccLedgerCsv.Teks(NamaTampilPajak(tanda.Value))
                : string.Empty;

            return new List<string>
            {
                string.IsNullOrEmpty(kode) ? string.Empty : AccLedgerCsv.Teks(kode),
                AccLedgerCsv.Teks(nama),
                Sel(nilai.MonthBudget),
                AccLedgerCsv.Angka(nilai.MonthActual),
                Sel(nilai.MonthVariance),
                Sel(nilai.MonthUsage),
                Tanda(nilai.MonthFlag),
                Sel(nilai.YearToDateBudget),
                AccLedgerCsv.Angka(nilai.YearToDateActual),
                Sel(nilai.YearToDateVariance),
                Sel(nilai.YearToDateUsage),
                Tanda(nilai.YearToDateFlag),
                Sel(nilai.AnnualBudget),
                Sel(nilai.RemainingBudget)
            };
        }

        public async Task<AccountingServiceResult<LedgerExportFile>> BuildTaxAccountSummaryCsvAsync(
            TaxAccountSummaryQuery query,
            CancellationToken ct = default)
        {
            var laporan = await GetTaxAccountSummaryAsync(query, ct);

            if (!laporan.Success || laporan.Data is null)
                return AccountingServiceResult<LedgerExportFile>.Fail(laporan.StatusCode, laporan.Message);

            var data = laporan.Data;
            var namaBadanHukum = await NamaBadanHukumAsync(query.LegalEntityId, ct);

            var kepala = new List<IReadOnlyList<string>>
            {
                AccLedgerCsv.BarisKepala("Laporan", "Rekap Akun Pajak"),
                AccLedgerCsv.BarisKepala("Badan Hukum", namaBadanHukum),
                AccLedgerCsv.BarisKepala("Periode", $"{data.PeriodName} ({data.PeriodCode})"),
                AccLedgerCsv.BarisKepala(
                    "Rentang",
                    $"{AccLedgerCsv.Tanggal(data.PeriodStartDate)} s.d. {AccLedgerCsv.Tanggal(data.PeriodEndDate)}"),
                AccLedgerCsv.BarisKepala("Keterangan", "Saldo menurut buku besar. Bukan SPT."),
                AccLedgerCsv.BarisKepala("Diunduh", AccLedgerCsv.WaktuUnduh())
            };

            var kolom = new[]
            {
                AccLedgerCsv.Teks("Jenis Pajak"),
                AccLedgerCsv.Teks("Jenis Akun"),
                AccLedgerCsv.Teks("Kode Akun"),
                AccLedgerCsv.Teks("Nama Akun"),
                AccLedgerCsv.Teks("Status"),
                AccLedgerCsv.Teks("Saldo Awal"),
                AccLedgerCsv.Teks("Debit"),
                AccLedgerCsv.Teks("Kredit"),
                AccLedgerCsv.Teks("Saldo Akhir")
            };

            var isi = new List<IReadOnlyList<string>>();

            foreach (var grup in data.Groups)
            {
                foreach (var b in grup.Rows)
                {
                    isi.Add(BarisRekapAkunPajak(
                        grup,
                        AccLedgerCsv.Teks(b.AccountCode),
                        b.AccountName,
                        b.IsActive ? "Aktif" : "Nonaktif",
                        b.Amounts));
                }

                isi.Add(BarisRekapAkunPajak(
                    grup,
                    string.Empty,
                    $"Subtotal {grup.TaxTypeName} — {grup.AccountTypeName}",
                    string.Empty,
                    grup.Subtotal));
            }

            if (data.TaggedAccountCount == 0)
            {
                isi.Add(new List<string> { AccLedgerCsv.Teks("Belum ada akun bertanda jenis pajak.") });
            }

            var jumlahBaris = data.Groups.Sum(x => x.Rows.Count);

            var berkas = new LedgerExportFile
            {
                Content = AccLedgerCsv.Tulis(kepala, kolom, isi),
                FileName = $"rekap-akun-pajak_{SegmenNamaBerkas(data.PeriodCode)}.csv",
                RowCount = jumlahBaris
            };

            return AccountingServiceResult<LedgerExportFile>.Ok(
                berkas,
                $"Rekap akun pajak {data.PeriodName} badan hukum {namaBadanHukum} diunduh: {jumlahBaris} baris.");
        }

        private static IReadOnlyList<string> BarisRekapAkunPajak(
            TaxAccountSummaryGroupResponse grup,
            string kode,
            string nama,
            string status,
            TaxAccountSummaryAmountsResponse nilai)
        {
            return new List<string>
            {
                AccLedgerCsv.Teks(grup.TaxTypeName),
                AccLedgerCsv.Teks(grup.AccountTypeName),
                kode,
                AccLedgerCsv.Teks(nama),
                string.IsNullOrEmpty(status) ? string.Empty : AccLedgerCsv.Teks(status),
                AccLedgerCsv.Angka(nilai.OpeningBalance),
                AccLedgerCsv.Angka(nilai.Debit),
                AccLedgerCsv.Angka(nilai.Credit),
                AccLedgerCsv.Angka(nilai.ClosingBalance)
            };
        }

        public async Task<AccountingServiceResult<LedgerExportFile>> BuildUnitIncomeStatementCsvAsync(
            UnitIncomeStatementQuery query,
            CancellationToken ct = default)
        {
            var laporan = await GetUnitIncomeStatementAsync(query, ct);

            if (!laporan.Success || laporan.Data is null)
                return AccountingServiceResult<LedgerExportFile>.Fail(laporan.StatusCode, laporan.Message);

            var data = laporan.Data;

            var kepala = new List<IReadOnlyList<string>>
            {
                AccLedgerCsv.BarisKepala("Laporan", "Laba Rugi per Unit"),
                AccLedgerCsv.BarisKepala("Badan Hukum", data.LegalEntityName),
                AccLedgerCsv.BarisKepala("Periode", $"{data.PeriodName} ({data.PeriodCode})"),
                AccLedgerCsv.BarisKepala(
                    "Rentang",
                    $"{AccLedgerCsv.Tanggal(data.PeriodStartDate)} s.d. {AccLedgerCsv.Tanggal(data.PeriodEndDate)}"),
                AccLedgerCsv.BarisKepala("Keadaan Alokasi", data.AllocationStateName),
                AccLedgerCsv.BarisKepala(
                    "Keterangan",
                    "Pendapatan per unit memakai peta akun pendapatan; beban memakai unit di baris jurnal. "
                    + "Kolom Alokasi berasal dari jurnal alokasi yang disahkan.")
            };

            foreach (var catatan in data.Notices)
                kepala.Add(AccLedgerCsv.BarisKepala("Catatan", catatan));

            kepala.Add(AccLedgerCsv.BarisKepala("Diunduh", AccLedgerCsv.WaktuUnduh()));

            var kolom = new[]
            {
                AccLedgerCsv.Teks("Kelompok"),
                AccLedgerCsv.Teks("Kode Unit"),
                AccLedgerCsv.Teks("Nama Unit"),
                AccLedgerCsv.Teks("Pendapatan"),
                AccLedgerCsv.Teks("Beban Langsung"),
                AccLedgerCsv.Teks("Laba Sebelum Alokasi"),
                AccLedgerCsv.Teks("Alokasi"),
                AccLedgerCsv.Teks("Laba Sesudah Alokasi")
            };

            var isi = new List<IReadOnlyList<string>>();

            foreach (var grup in data.Groups)
            {
                foreach (var b in grup.Rows)
                    isi.Add(BarisLabaRugiUnit(grup.GroupName, b.CostCenterCode, b.CostCenterName, b));

                isi.Add(BarisLabaRugiUnit(grup.GroupName, null, $"Subtotal {grup.GroupName}", grup.Subtotal));
            }

            if (data.Groups.Count == 0)
            {
                isi.Add(new List<string> { AccLedgerCsv.Teks("Tidak ada pendapatan maupun beban pada periode ini.") });
            }

            isi.Add(BarisLabaRugiUnit(string.Empty, null, "Total", data.Total));

            var jumlahBaris = data.Groups.Sum(x => x.Rows.Count);
            var namaBerkas = $"laba-rugi-per-unit-{SegmenNamaBerkas(data.PeriodCode)}.csv";

            var berkas = new LedgerExportFile
            {
                Content = AccLedgerCsv.Tulis(kepala, kolom, isi),
                FileName = namaBerkas,
                RowCount = jumlahBaris
            };

            return AccountingServiceResult<LedgerExportFile>.Ok(
                berkas,
                $"Laba rugi per unit {data.PeriodName} badan hukum {data.LegalEntityName} diunduh: {jumlahBaris} baris unit, berkas {namaBerkas}.");
        }

        private static IReadOnlyList<string> BarisLabaRugiUnit(
            string kelompok,
            string? kode,
            string nama,
            UnitIncomeStatementAmountsResponse nilai)
        {
            return new List<string>
            {
                string.IsNullOrEmpty(kelompok) ? string.Empty : AccLedgerCsv.Teks(kelompok),
                string.IsNullOrEmpty(kode) ? string.Empty : AccLedgerCsv.Teks(kode),
                AccLedgerCsv.Teks(nama),
                AccLedgerCsv.Angka(nilai.Revenue),
                AccLedgerCsv.Angka(nilai.DirectExpense),
                AccLedgerCsv.Angka(nilai.ProfitBeforeAllocation),
                AccLedgerCsv.Angka(nilai.Allocation),
                AccLedgerCsv.Angka(nilai.ProfitAfterAllocation)
            };
        }

        public async Task<AccountingServiceResult<LedgerExportFile>> BuildBalanceSheetCsvAsync(
            BalanceSheetQuery query,
            CancellationToken ct = default)
        {
            var laporan = await GetBalanceSheetAsync(query, ct);

            if (!laporan.Success || laporan.Data is null)
                return AccountingServiceResult<LedgerExportFile>.Fail(laporan.StatusCode, laporan.Message);

            var data = laporan.Data;
            var namaBadanHukum = await NamaBadanHukumAsync(query.LegalEntityId, ct);

            var kepala = new List<IReadOnlyList<string>>
            {
                AccLedgerCsv.BarisKepala("Laporan", "Neraca"),
                AccLedgerCsv.BarisKepala("Badan Hukum", namaBadanHukum),
                AccLedgerCsv.BarisKepala("Periode", $"{data.PeriodName} ({data.PeriodCode})"),
                AccLedgerCsv.BarisKepala("Per Tanggal", AccLedgerCsv.Tanggal(data.AsOfDate)),
                AccLedgerCsv.BarisKepala(
                    "Pembanding",
                    data.ComparisonAvailable && data.ComparisonAsOfDate.HasValue
                        ? $"Per {AccLedgerCsv.Tanggal(data.ComparisonAsOfDate.Value)}"
                        : data.ComparisonUnavailableReason),
                AccLedgerCsv.BarisKepala(
                    "Akun Bersaldo Nol",
                    query.IncludeZeroAccounts ? "Ditampilkan" : "Disembunyikan"),
                AccLedgerCsv.BarisKepala("Diunduh", AccLedgerCsv.WaktuUnduh())
            };

            if (data.UnclosedFiscalYears.Count > 0)
            {
                kepala.Add(AccLedgerCsv.BarisKepala(
                    "Catatan",
                    $"Tahun buku {string.Join(", ", data.UnclosedFiscalYears)} belum ditutup."));
            }

            var kolom = new[]
            {
                AccLedgerCsv.Teks("Kode Akun"),
                AccLedgerCsv.Teks("Nama Akun"),
                AccLedgerCsv.Teks("Saldo"),
                AccLedgerCsv.Teks("Pembanding"),
                AccLedgerCsv.Teks("Selisih")
            };

            var isi = new List<IReadOnlyList<string>>();
            var jumlahBaris = 0;

            foreach (var bagian in data.Sections)
            {
                isi.Add(BarisLaporanKeuangan(string.Empty, bagian.Title.ToUpperInvariant(), null, denganYtd: false));

                foreach (var b in bagian.Rows)
                {
                    isi.Add(BarisLaporanKeuangan(
                        b.AccountCode,
                        new string(' ', b.Depth * 2) + b.AccountName,
                        b.Amounts,
                        denganYtd: false));
                    jumlahBaris++;
                }

                isi.Add(BarisLaporanKeuangan(string.Empty, $"Total {bagian.Title}", bagian.Total, denganYtd: false));
            }

            isi.Add(BarisLaporanKeuangan(
                string.Empty, "Total Liabilitas dan Ekuitas", data.TotalLiabilitiesAndEquity, denganYtd: false));

            isi.Add(new[]
            {
                string.Empty,
                AccLedgerCsv.Teks("Status"),
                AccLedgerCsv.Teks(StatusSeimbang(data.IsBalanced, data.Difference)),
                data.ComparisonIsBalanced.HasValue
                    ? AccLedgerCsv.Teks(StatusSeimbang(data.ComparisonIsBalanced.Value, data.ComparisonDifference ?? 0m))
                    : string.Empty,
                string.Empty
            });

            var berkas = new LedgerExportFile
            {
                Content = AccLedgerCsv.Tulis(kepala, kolom, isi),
                FileName = $"neraca_{SegmenNamaBerkas(data.PeriodCode)}.csv",
                RowCount = jumlahBaris
            };

            return AccountingServiceResult<LedgerExportFile>.Ok(
                berkas, $"Neraca {data.PeriodName} berhasil diunduh.");
        }

        public async Task<AccountingServiceResult<LedgerExportFile>> BuildFinancialRatioCsvAsync(
            FinancialRatioQuery query,
            CancellationToken ct = default)
        {
            var laporan = await GetFinancialRatiosAsync(query, ct);

            if (!laporan.Success || laporan.Data is null)
                return AccountingServiceResult<LedgerExportFile>.Fail(laporan.StatusCode, laporan.Message);

            var data = laporan.Data;
            var namaBadanHukum = await NamaBadanHukumAsync(query.LegalEntityId, ct);

            var kepala = new List<IReadOnlyList<string>>
            {
                AccLedgerCsv.BarisKepala("Laporan", "Rasio Keuangan"),
                AccLedgerCsv.BarisKepala("Badan Hukum", namaBadanHukum),
                AccLedgerCsv.BarisKepala("Periode", $"{data.PeriodName} ({data.PeriodCode})"),
                AccLedgerCsv.BarisKepala("Per Tanggal", AccLedgerCsv.Tanggal(data.AsOfDate)),
                AccLedgerCsv.BarisKepala(
                    "Pembanding",
                    data.ComparisonAvailable && data.ComparisonAsOfDate.HasValue
                        ? $"Per {AccLedgerCsv.Tanggal(data.ComparisonAsOfDate.Value)}"
                        : data.ComparisonUnavailableReason),
                AccLedgerCsv.BarisKepala("Diunduh", AccLedgerCsv.WaktuUnduh())
            };

            var kolom = new[]
            {
                "Rasio", "Rumus",
                "Pembilang Kini", "Penyebut Kini", "Hasil Kini", "Status Kini", "Keterangan Kini",
                "Pembilang Pembanding", "Penyebut Pembanding", "Hasil Pembanding", "Status Pembanding", "Keterangan Pembanding"
            }.Select(AccLedgerCsv.Teks).ToArray();

            var isi = new List<IReadOnlyList<string>>();

            foreach (var r in data.Ratios)
            {
                var sel = new List<string> { AccLedgerCsv.Teks(r.Name), AccLedgerCsv.Teks(r.Formula) };
                sel.AddRange(SelRasio(r.Current, r.Unit));
                sel.AddRange(SelRasio(r.Comparison, r.Unit));
                isi.Add(sel);
            }

            foreach (var celah in data.ClassificationGaps)
            {
                isi.Add(new[]
                {
                    AccLedgerCsv.Teks("Catatan"),
                    AccLedgerCsv.Teks(
                        $"{celah.AccountCode} {celah.AccountName}: " +
                        (celah.GapKind == ClassificationGapKind.MissingReportClassification
                            ? "klasifikasi laporan belum diisi"
                            : "sub-klasifikasi aset lancar belum diisi"))
                });
            }

            var berkas = new LedgerExportFile
            {
                Content = AccLedgerCsv.Tulis(kepala, kolom, isi),
                FileName = $"rasio-keuangan_{SegmenNamaBerkas(data.PeriodCode)}.csv",
                RowCount = data.Ratios.Count
            };

            return AccountingServiceResult<LedgerExportFile>.Ok(
                berkas, $"Rasio keuangan {data.PeriodName} berhasil diunduh.");
        }

        private static IEnumerable<string> SelRasio(FinancialRatioValueResponse nilai, FinancialRatioUnit satuan)
        {
            static string Sel(decimal? angka) => angka.HasValue ? AccLedgerCsv.Angka(angka.Value) : string.Empty;

            var hasil = nilai.Status == FinancialRatioStatus.Calculated && nilai.Value.HasValue
                ? AccLedgerCsv.Teks(AccLedgerCsv.Angka(nilai.Value.Value) + (satuan == FinancialRatioUnit.Percent ? "%" : "x"))
                : AccLedgerCsv.Teks(LabelStatusRasio(nilai.Status));

            var keterangan = string.Join(" ", new[] { nilai.Reason, nilai.Note }.Where(x => !string.IsNullOrWhiteSpace(x)));

            return new[]
            {
                Sel(nilai.Numerator),
                Sel(nilai.Denominator),
                hasil,
                AccLedgerCsv.Teks(LabelStatusRasio(nilai.Status)),
                AccLedgerCsv.Teks(keterangan)
            };
        }

        private static string LabelStatusRasio(FinancialRatioStatus status) => status switch
        {
            FinancialRatioStatus.Calculated => "Dihitung",
            FinancialRatioStatus.NotApplicable => "N/A",
            FinancialRatioStatus.Unavailable => "Tidak dapat dihitung",
            FinancialRatioStatus.Invalid => "Tidak sah",
            _ => status.ToString()
        };

        private static string StatusSeimbang(bool seimbang, decimal selisih)
            => seimbang ? "Seimbang" : $"Tidak seimbang, selisih {AccLedgerCsv.Angka(selisih)}";

        private static AccountingServiceResult<LedgerExportFile> TolakMutasiTerlaluBanyak(string jumlah)
            => AccountingServiceResult<LedgerExportFile>.Fail(
                StatusCodes.Status422UnprocessableEntity,
                $"Mutasi terlalu banyak untuk diunduh sekaligus ({jumlah}). Persempit rentang tanggal.");

        private static IReadOnlyList<string> BarisRingkasMutasi(
            string label,
            decimal? debit,
            decimal? kredit,
            decimal saldo)
        {
            return new[]
            {
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                string.Empty,
                AccLedgerCsv.Teks(label),
                debit.HasValue ? AccLedgerCsv.Angka(debit.Value) : string.Empty,
                kredit.HasValue ? AccLedgerCsv.Angka(kredit.Value) : string.Empty,
                AccLedgerCsv.Angka(saldo)
            };
        }

        public async Task<AccountingServiceResult<LedgerExportFile>> BuildTaxReconciliationCsvAsync(
            TaxReconciliationQuery query,
            List<CatatanSumberPajak>? catatanSumber = null,
            CancellationToken ct = default)
        {
            var laporan = await GetTaxReconciliationAsync(query, catatanSumber, ct);

            if (!laporan.Success || laporan.Data is null)
                return AccountingServiceResult<LedgerExportFile>.Fail(laporan.StatusCode, laporan.Message);

            var data = laporan.Data;

            var kepala = new List<IReadOnlyList<string>>
            {
                AccLedgerCsv.BarisKepala("Laporan", "Rekonsiliasi Pajak"),
                AccLedgerCsv.BarisKepala("Badan Hukum", data.LegalEntityName),
                AccLedgerCsv.BarisKepala("Periode", $"{data.PeriodName} ({data.PeriodCode})"),
                AccLedgerCsv.BarisKepala(
                    "Rentang",
                    $"{AccLedgerCsv.Tanggal(data.PeriodStartDate)} s.d. {AccLedgerCsv.Tanggal(data.PeriodEndDate)}")
            };

            kepala.AddRange(KepalaSumberPajakCsv(data.Sources));
            kepala.Add(AccLedgerCsv.BarisKepala(
                $"Antarmuka Setoran {data.DepositSource.SourceName}",
                KeteranganSumberPajakCsv(data.DepositSource)));
            kepala.AddRange(data.Notices.Select(x => AccLedgerCsv.BarisKepala("Catatan", x)));
            kepala.Add(AccLedgerCsv.BarisKepala("Diunduh", AccLedgerCsv.WaktuUnduh()));

            var kolom = new[]
            {
                AccLedgerCsv.Teks("Jenis Pajak"),
                AccLedgerCsv.Teks("Sisi"),
                AccLedgerCsv.Teks("Sumber Diharapkan"),
                AccLedgerCsv.Teks("Nilai Sumber"),
                AccLedgerCsv.Teks("Nilai Buku Besar"),
                AccLedgerCsv.Teks("Selisih"),
                AccLedgerCsv.Teks("Status")
            };

            var isi = data.Rows
                .Select(b => (IReadOnlyList<string>)new List<string>
                {
                    AccLedgerCsv.Teks(b.TaxTypeName),
                    AccLedgerCsv.Teks(b.LedgerSideLabel),
                    AccLedgerCsv.Teks(b.ExpectedSources.Count == 0 ? "—" : string.Join(", ", b.ExpectedSources)),
                    b.SourceAmount.HasValue ? AccLedgerCsv.Angka(b.SourceAmount.Value) : string.Empty,
                    b.LedgerAmount.HasValue ? AccLedgerCsv.Angka(b.LedgerAmount.Value) : string.Empty,
                    b.Difference.HasValue ? AccLedgerCsv.Angka(b.Difference.Value) : string.Empty,
                    AccLedgerCsv.Teks(GabungKeteranganCsv(b.StatusName, b.StatusNote))
                })
                .ToList();

            var namaBerkas = $"rekonsiliasi-pajak-{SegmenNamaBerkas(data.PeriodCode)}.csv";

            var berkas = new LedgerExportFile
            {
                Content = AccLedgerCsv.Tulis(kepala, kolom, isi),
                FileName = namaBerkas,
                RowCount = isi.Count
            };

            return AccountingServiceResult<LedgerExportFile>.Ok(
                berkas,
                $"Rekonsiliasi pajak {data.PeriodName} badan hukum {data.LegalEntityName} diunduh: {isi.Count} baris.");
        }

        public async Task<AccountingServiceResult<LedgerExportFile>> BuildTaxReconciliationTransactionsCsvAsync(
            TaxTransactionQuery query,
            List<CatatanSumberPajak>? catatanSumber = null,
            CancellationToken ct = default)
        {
            var siap = await SiapkanPeriodePajakAsync<LedgerExportFile>(query.LegalEntityId, query.PeriodCode, ct);
            if (siap.Gagal is not null) return siap.Gagal;

            var tolak = PeriksaSaringanTransaksiPajak<LedgerExportFile>(query, false, out var modul);
            if (tolak is not null) return tolak;

            var periode = siap.Periode!;
            var konteks = await BacaRekonsiliasiPajakAsync(query.LegalEntityId, periode, catatanSumber, ct);
            var tersaring = SaringBarisPajak(konteks, query.TaxType, modul, false);

            if (tersaring.Count > BatasBarisUnduhan)
            {
                return AccountingServiceResult<LedgerExportFile>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Transaksi pajak terlalu banyak untuk diunduh sekaligus ({tersaring.Count.ToString("N0", BudayaIndonesia)} baris). Persempit saringan.");
            }

            await TurunkanStatusSetorAsync(konteks, tersaring, ct);

            var namaPeriode = NamaPeriode(periode);
            var namaBadanHukum = await NamaBadanHukumAsync(query.LegalEntityId, ct);
            var sumber = konteks.Sumber.Select(ResponsSumberPajak).ToList();

            var kepala = new List<IReadOnlyList<string>>
            {
                AccLedgerCsv.BarisKepala("Laporan", "Transaksi Pajak"),
                AccLedgerCsv.BarisKepala("Badan Hukum", namaBadanHukum),
                AccLedgerCsv.BarisKepala("Periode", $"{namaPeriode} ({periode.PeriodCode})"),
                AccLedgerCsv.BarisKepala(
                    "Rentang",
                    $"{AccLedgerCsv.Tanggal(periode.StartDate)} s.d. {AccLedgerCsv.Tanggal(periode.EndDate)}"),
                AccLedgerCsv.BarisKepala(
                    "Jenis Pajak",
                    query.TaxType.HasValue
                        ? AccChartOfAccountService.NamaJenisPajak((AccountTaxType)query.TaxType.Value)
                        : "Semua jenis pajak"),
                AccLedgerCsv.BarisKepala("Modul Sumber", modul ?? "Semua modul")
            };

            kepala.AddRange(KepalaSumberPajakCsv(sumber));
            kepala.Add(AccLedgerCsv.BarisKepala("Diunduh", AccLedgerCsv.WaktuUnduh()));

            var kolom = new[]
            {
                AccLedgerCsv.Teks("Modul"),
                AccLedgerCsv.Teks("Tanggal Pembukuan"),
                AccLedgerCsv.Teks("Masa Pajak"),
                AccLedgerCsv.Teks("Jenis Dokumen"),
                AccLedgerCsv.Teks("Nomor Dokumen"),
                AccLedgerCsv.Teks("Jenis Pajak"),
                AccLedgerCsv.Teks("Arah"),
                AccLedgerCsv.Teks("DPP"),
                AccLedgerCsv.Teks("Tarif"),
                AccLedgerCsv.Teks("Nilai (bertanda)"),
                AccLedgerCsv.Teks("Status Baris"),
                AccLedgerCsv.Teks("Merujuk Baris"),
                AccLedgerCsv.Teks("Status Setor"),
                AccLedgerCsv.Teks("Tanggal Setor"),
                AccLedgerCsv.Teks("NTPN"),
                AccLedgerCsv.Teks("Nomor Bukti Potong"),
                AccLedgerCsv.Teks("Pihak"),
                AccLedgerCsv.Teks("NPWP/NIK (tersamar)"),
                AccLedgerCsv.Teks("Jurnal"),
                AccLedgerCsv.Teks("Keadaan Tautan"),
                AccLedgerCsv.Teks("Keterangan Kosong")
            };

            var isi = tersaring
                .Select(ResponsBarisPajak)
                .Select(BarisTransaksiPajakCsv)
                .ToList();

            var namaBerkas = $"transaksi-pajak-{SegmenNamaBerkas(periode.PeriodCode)}.csv";

            var berkas = new LedgerExportFile
            {
                Content = AccLedgerCsv.Tulis(kepala, kolom, isi),
                FileName = namaBerkas,
                RowCount = isi.Count
            };

            return AccountingServiceResult<LedgerExportFile>.Ok(
                berkas,
                $"Transaksi pajak {namaPeriode} badan hukum {namaBadanHukum} diunduh: {isi.Count} baris.");
        }

        private static IEnumerable<IReadOnlyList<string>> KepalaSumberPajakCsv(
            IEnumerable<TaxReconciliationSourceResponse> sumber)
            => sumber.Select(x => AccLedgerCsv.BarisKepala($"Sumber {x.SourceName}", KeteranganSumberPajakCsv(x)));

        private static string KeteranganSumberPajakCsv(TaxReconciliationSourceResponse sumber)
            => GabungKeteranganCsv(sumber.AvailabilityName, sumber.Message);

        private static string GabungKeteranganCsv(string utama, string? tambahan)
            => string.IsNullOrWhiteSpace(tambahan) ? utama : $"{utama} — {tambahan}";

        private static IReadOnlyList<string> BarisTransaksiPajakCsv(TaxTransactionRowResponse b)
        {
            var kosong = new List<string>();

            if (!string.IsNullOrWhiteSpace(b.TaxBaseEmptyReason)) kosong.Add($"DPP: {b.TaxBaseEmptyReason}");
            if (!string.IsNullOrWhiteSpace(b.TaxRateEmptyReason)) kosong.Add($"Tarif: {b.TaxRateEmptyReason}");
            if (!string.IsNullOrWhiteSpace(b.WithholdingSlipEmptyReason)) kosong.Add($"Bukti potong: {b.WithholdingSlipEmptyReason}");
            if (!string.IsNullOrWhiteSpace(b.PartyTaxIdEmptyReason)) kosong.Add($"NPWP/NIK: {b.PartyTaxIdEmptyReason}");

            return new List<string>
            {
                AccLedgerCsv.Teks(b.SourceModule),
                AccLedgerCsv.Tanggal(b.BookingDate),
                AccLedgerCsv.Teks(b.TaxPeriodCode),
                AccLedgerCsv.Teks(b.DocumentType),
                AccLedgerCsv.Teks(b.DocumentNumber),
                AccLedgerCsv.Teks(b.TaxTypeName),
                AccLedgerCsv.Teks(b.DirectionName),
                b.TaxBase.HasValue ? AccLedgerCsv.Angka(b.TaxBase.Value) : string.Empty,
                b.TaxRatePercent.HasValue
                    ? b.TaxRatePercent.Value.ToString("0.####", CultureInfo.InvariantCulture).Replace(".", ",")
                    : string.Empty,
                AccLedgerCsv.Angka(b.TaxAmount),
                AccLedgerCsv.Teks(b.Counted
                    ? b.RowStatusName
                    : GabungKeteranganCsv(b.RowStatusName, $"tidak dihitung: {b.NotCountedReason}")),
                AccLedgerCsv.Teks(b.CorrectsRowId),
                AccLedgerCsv.Teks(GabungKeteranganCsv(b.DepositStatusName, b.DepositNote)),
                b.DepositDate.HasValue ? AccLedgerCsv.Tanggal(b.DepositDate.Value) : string.Empty,
                AccLedgerCsv.Teks(b.Ntpn),
                AccLedgerCsv.Teks(b.WithholdingSlipNumber),
                AccLedgerCsv.Teks(b.PartyName),
                AccLedgerCsv.Teks(b.PartyTaxIdMasked),
                AccLedgerCsv.Teks(b.JournalNumber),
                AccLedgerCsv.Teks(GabungKeteranganCsv(b.JournalLinkStatusName, b.JournalNote)),
                AccLedgerCsv.Teks(string.Join("; ", kosong))
            };
        }

        private async Task<string> NamaBadanHukumAsync(Guid legalEntityId, CancellationToken ct)
        {
            var nama = await _db.Set<MstLegalEntity>()
                .AsNoTracking()
                .Where(x => x.Id == legalEntityId)
                .Select(x => x.LegalEntityName)
                .FirstOrDefaultAsync(ct);

            return nama ?? string.Empty;
        }

        private static string SegmenNamaBerkas(string nilai)
        {
            var aman = new string(nilai
                .Select(c => char.IsLetterOrDigit(c) || c == '-' || c == '_' ? c : '-')
                .ToArray());

            return string.IsNullOrWhiteSpace(aman) ? "akun" : aman;
        }
    }
}

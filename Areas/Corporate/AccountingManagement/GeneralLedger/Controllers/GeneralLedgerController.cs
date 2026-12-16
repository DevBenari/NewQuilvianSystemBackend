using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Attributes;
using QuilvianSystemBackend.Constants;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using QuilvianSystemBackend.Services.Security;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Controllers
{
    /// <summary>
    /// Buku besar, neraca saldo, dan saldo per akun. Seluruhnya baca saja.
    /// </summary>
    /// <remarks>
    /// Ketiga endpoint hanya menghitung jurnal berstatus disahkan. Laporan tidak pernah mencampur
    /// yang sudah dan belum disahkan.
    /// </remarks>
    [ApiController]
    [Authorize]
    [Route("api/v1/corporate/accounting/general-ledger")]
    [AccessController(
        moduleCode: "ACCOUNTING_GENERAL_LEDGER",
        moduleName: "Accounting General Ledger",
        displayName: "General Ledger",
        AreaName = "Corporate",
        ControllerName = "GeneralLedger",
        Description = "Corporate accounting general ledger and trial balance",
        SortOrder = 1)]
    [Tags("Corporate / Accounting / General Ledger")]
    public class GeneralLedgerController : ControllerBase
    {
        private const string LogCategory = "Corporate.Accounting.GeneralLedger";

        private readonly AccGeneralLedgerService _service;
        private readonly LoggerService _loggerService;
        private readonly AccessPermissionService _accessPermissionService;

        private const string PesanTanpaHak = "Anda tidak memiliki akses ke menu atau fitur ini.";

        private const string PesanTolakTargetPendapatan = "Akses target pendapatan ditolak: tanpa hak Budget : Read.";

        private const string PesanTolakAnggaranBeban = "Akses realisasi anggaran beban ditolak: tanpa hak Budget : Read.";

        public GeneralLedgerController(
            AccGeneralLedgerService service,
            LoggerService loggerService,
            AccessPermissionService accessPermissionService)
        {
            _service = service;
            _loggerService = loggerService;
            _accessPermissionService = accessPermissionService;
        }

        [HttpGet("movements")]
        [AccessAction("Read", "Read General Ledger", Description = "Melihat mutasi buku besar", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> GetMovements([FromQuery] LedgerMovementQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetMovementsAsync(query, ct));

        [HttpGet("movements/summary")]
        [AccessAction("Read", "Read General Ledger", Description = "Melihat ringkasan saldo buku besar", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> GetMovementSummary([FromQuery] LedgerMovementQuery query, CancellationToken ct)
            => ToActionResult(await _service.GetMovementSummaryAsync(query, ct));

        [HttpGet("movements/export")]
        [AccessAction("Read", "Read General Ledger", Description = "Mengunduh buku besar sebagai CSV", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> ExportMovements([FromQuery] LedgerMovementQuery query, CancellationToken ct)
        {
            var hasil = await _service.BuildMovementCsvAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "BukuBesar",
                query.LegalEntityId,
                query.AccountId,
                query.CostCenterId,
                query.DateFrom,
                query.DateTo,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.RowCount
            };

            if (!hasil.Success)
            {
                await _loggerService.WarningAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);
                return ToActionResult(hasil);
            }

            await _loggerService.InfoAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);

            return File(hasil.Data!.Content, AccLedgerCsv.ContentType, hasil.Data.FileName);
        }

        /// <remarks>
        /// <b>Satu-satunya endpoint grup ini yang dicatat logger</b>, sesuai `ACC-PERMISSION-0.3`
        /// bagian 3. Neraca saldo adalah laporan yang dipakai menutup buku, sehingga siapa
        /// membacanya dan kapan menjadi pertanyaan audit. Dua endpoint lain adalah penelusuran
        /// sehari-hari; mencatat semuanya menghasilkan ratusan baris yang justru menyulitkan
        /// penelusuran saat benar-benar dibutuhkan.
        ///
        /// Muatan log sengaja tidak memuat satu pun angka — `ACC-PERMISSION-0.3` bagian 4
        /// melarang nilai uang masuk payload log.
        /// </remarks>
        [HttpGet("trial-balance")]
        [AccessAction("Read", "Read General Ledger", Description = "Melihat neraca saldo", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> GetTrialBalance([FromQuery] TrialBalanceQuery query, CancellationToken ct)
        {
            var hasil = await _service.GetTrialBalanceAsync(query, ct);

            var muatan = new
            {
                query.LegalEntityId,
                query.PeriodCode,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.Rows.Count
            };

            if (hasil.Success)
            {
                await _loggerService.InfoAsync(
                    LogCategory, "GeneralLedger.TrialBalance", hasil.Message, muatan);
            }
            else
            {
                await _loggerService.WarningAsync(
                    LogCategory, "GeneralLedger.TrialBalance", hasil.Message, muatan);
            }

            return ToActionResult(hasil);
        }

        [HttpGet("trial-balance/export")]
        [AccessAction("Read", "Read General Ledger", Description = "Mengunduh neraca saldo sebagai CSV", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> ExportTrialBalance([FromQuery] TrialBalanceQuery query, CancellationToken ct)
        {
            var hasil = await _service.BuildTrialBalanceCsvAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "NeracaSaldo",
                query.LegalEntityId,
                query.PeriodCode,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.RowCount
            };

            if (!hasil.Success)
            {
                await _loggerService.WarningAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);
                return ToActionResult(hasil);
            }

            await _loggerService.InfoAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);

            return File(hasil.Data!.Content, AccLedgerCsv.ContentType, hasil.Data.FileName);
        }

        [HttpGet("income-statement")]
        [AccessAction("Read", "Read General Ledger", Description = "Melihat laba rugi", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> GetIncomeStatement([FromQuery] IncomeStatementQuery query, CancellationToken ct)
        {
            var hasil = await _service.GetIncomeStatementAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "LabaRugi",
                query.LegalEntityId,
                query.PeriodCode,
                query.CostCenterId,
                query.IncludeZeroAccounts,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.Sections.Sum(x => x.Rows.Count)
            };

            if (hasil.Success)
            {
                await _loggerService.InfoAsync(
                    LogCategory, "FinancialStatement.IncomeStatement", hasil.Message, muatan);
            }
            else
            {
                await _loggerService.WarningAsync(
                    LogCategory, "FinancialStatement.IncomeStatement", hasil.Message, muatan);
            }

            return ToActionResult(hasil);
        }

        [HttpGet("income-statement/export")]
        [AccessAction("Read", "Read General Ledger", Description = "Mengunduh laba rugi sebagai CSV", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> ExportIncomeStatement([FromQuery] IncomeStatementQuery query, CancellationToken ct)
        {
            var hasil = await _service.BuildIncomeStatementCsvAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "LabaRugi",
                query.LegalEntityId,
                query.PeriodCode,
                query.CostCenterId,
                query.IncludeZeroAccounts,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.RowCount
            };

            if (!hasil.Success)
            {
                await _loggerService.WarningAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);
                return ToActionResult(hasil);
            }

            await _loggerService.InfoAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);

            return File(hasil.Data!.Content, AccLedgerCsv.ContentType, hasil.Data.FileName);
        }

        [HttpGet("balance-sheet")]
        [AccessAction("Read", "Read General Ledger", Description = "Melihat neraca", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> GetBalanceSheet([FromQuery] BalanceSheetQuery query, CancellationToken ct)
        {
            var hasil = await _service.GetBalanceSheetAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "Neraca",
                query.LegalEntityId,
                query.PeriodCode,
                query.IncludeZeroAccounts,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.Sections.Sum(x => x.Rows.Count),
                UnclassifiedAccountCount = hasil.Data?.UnclassifiedAccountCount
            };

            if (hasil.Success)
            {
                await _loggerService.InfoAsync(
                    LogCategory,
                    "FinancialStatement.BalanceSheet",
                    $"{hasil.Message} Akun bersaldo dengan klasifikasi belum lengkap: {hasil.Data?.UnclassifiedAccountCount ?? 0}.",
                    muatan);
            }
            else
            {
                await _loggerService.WarningAsync(
                    LogCategory, "FinancialStatement.BalanceSheet", hasil.Message, muatan);
            }

            return ToActionResult(hasil);
        }

        [HttpGet("balance-sheet/export")]
        [AccessAction("Read", "Read General Ledger", Description = "Mengunduh neraca sebagai CSV", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> ExportBalanceSheet([FromQuery] BalanceSheetQuery query, CancellationToken ct)
        {
            var hasil = await _service.BuildBalanceSheetCsvAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "Neraca",
                query.LegalEntityId,
                query.PeriodCode,
                query.IncludeZeroAccounts,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.RowCount
            };

            if (!hasil.Success)
            {
                await _loggerService.WarningAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);
                return ToActionResult(hasil);
            }

            await _loggerService.InfoAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);

            return File(hasil.Data!.Content, AccLedgerCsv.ContentType, hasil.Data.FileName);
        }

        [HttpGet("financial-ratios")]
        [AccessAction("Read", "Read General Ledger", Description = "Melihat rasio keuangan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> GetFinancialRatios([FromQuery] FinancialRatioQuery query, CancellationToken ct)
        {
            var hasil = await _service.GetFinancialRatiosAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "RasioKeuangan",
                query.LegalEntityId,
                query.PeriodCode,
                hasil.StatusCode
            };

            if (hasil.Success)
            {
                var kini = hasil.Data!.Ratios.Select(x => x.Current.Status).ToList();

                await _loggerService.InfoAsync(
                    LogCategory,
                    "FinancialStatement.Ratio",
                    $"{hasil.Message} Kolom kini: dihitung {kini.Count(x => x == FinancialRatioStatus.Calculated)}, " +
                    $"N/A {kini.Count(x => x == FinancialRatioStatus.NotApplicable)}, " +
                    $"tidak dapat dihitung {kini.Count(x => x == FinancialRatioStatus.Unavailable)}, " +
                    $"tidak sah {kini.Count(x => x == FinancialRatioStatus.Invalid)}.",
                    muatan);
            }
            else
            {
                await _loggerService.WarningAsync(
                    LogCategory, "FinancialStatement.Ratio", hasil.Message, muatan);
            }

            return ToActionResult(hasil);
        }

        [HttpGet("financial-ratios/export")]
        [AccessAction("Read", "Read General Ledger", Description = "Mengunduh rasio keuangan sebagai CSV", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> ExportFinancialRatios([FromQuery] FinancialRatioQuery query, CancellationToken ct)
        {
            var hasil = await _service.BuildFinancialRatioCsvAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "RasioKeuangan",
                query.LegalEntityId,
                query.PeriodCode,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.RowCount
            };

            if (!hasil.Success)
            {
                await _loggerService.WarningAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);
                return ToActionResult(hasil);
            }

            await _loggerService.InfoAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);

            return File(hasil.Data!.Content, AccLedgerCsv.ContentType, hasil.Data.FileName);
        }

        [HttpGet("revenue-targets")]
        [AccessAction("Read", "Read General Ledger", Description = "Melihat target lawan realisasi pendapatan", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> GetRevenueTargets([FromQuery] RevenueTargetQuery query, CancellationToken ct)
        {
            var tanpaHak = await TolakTanpaHakAnggaranAsync(
                "TargetPendapatan", PesanTolakTargetPendapatan, query.LegalEntityId, query.PeriodCode, "FinancialStatement.RevenueTarget");
            if (tanpaHak is not null) return tanpaHak;

            var hasil = await _service.GetRevenueTargetAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "TargetPendapatan",
                query.LegalEntityId,
                query.PeriodCode,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.Rows.Count
            };

            if (hasil.Success)
            {
                await _loggerService.InfoAsync(
                    LogCategory, "FinancialStatement.RevenueTarget", hasil.Message, muatan);
            }
            else
            {
                await _loggerService.WarningAsync(
                    LogCategory, "FinancialStatement.RevenueTarget", hasil.Message, muatan);
            }

            return ToActionResult(hasil);
        }

        [HttpGet("revenue-targets/export")]
        [AccessAction("Read", "Read General Ledger", Description = "Mengunduh target lawan realisasi pendapatan sebagai CSV", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> ExportRevenueTargets([FromQuery] RevenueTargetQuery query, CancellationToken ct)
        {
            var tanpaHak = await TolakTanpaHakAnggaranAsync(
                "TargetPendapatan", PesanTolakTargetPendapatan, query.LegalEntityId, query.PeriodCode, "GeneralLedger.Export");
            if (tanpaHak is not null) return tanpaHak;

            var hasil = await _service.BuildRevenueTargetCsvAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "TargetPendapatan",
                query.LegalEntityId,
                query.PeriodCode,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.RowCount
            };

            if (!hasil.Success)
            {
                await _loggerService.WarningAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);
                return ToActionResult(hasil);
            }

            await _loggerService.InfoAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);

            return File(hasil.Data!.Content, AccLedgerCsv.ContentType, hasil.Data.FileName);
        }

        [HttpGet("expense-budget-actuals")]
        [AccessAction("Read", "Read General Ledger", Description = "Melihat anggaran lawan realisasi beban", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> GetExpenseBudgetActuals([FromQuery] ExpenseBudgetActualQuery query, CancellationToken ct)
        {
            var tanpaHak = await TolakTanpaHakAnggaranAsync(
                "RealisasiAnggaranBeban",
                $"{PesanTolakAnggaranBeban} {KonteksAnggaranBeban(query)}",
                query.LegalEntityId,
                query.PeriodCode,
                "FinancialStatement.ExpenseBudgetActual");
            if (tanpaHak is not null) return tanpaHak;

            var hasil = await _service.GetExpenseBudgetActualAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "RealisasiAnggaranBeban",
                query.LegalEntityId,
                query.PeriodCode,
                query.CostCenterId,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.Rows.Count
            };

            if (hasil.Success)
            {
                await _loggerService.InfoAsync(
                    LogCategory, "FinancialStatement.ExpenseBudgetActual", hasil.Message, muatan);
            }
            else
            {
                await _loggerService.WarningAsync(
                    LogCategory,
                    "FinancialStatement.ExpenseBudgetActual",
                    $"{hasil.Message} {KonteksAnggaranBeban(query)}",
                    muatan);
            }

            return ToActionResult(hasil);
        }

        [HttpGet("expense-budget-actuals/export")]
        [AccessAction("Read", "Read General Ledger", Description = "Mengunduh anggaran lawan realisasi beban sebagai CSV", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> ExportExpenseBudgetActuals([FromQuery] ExpenseBudgetActualQuery query, CancellationToken ct)
        {
            var tanpaHak = await TolakTanpaHakAnggaranAsync(
                "RealisasiAnggaranBeban",
                $"{PesanTolakAnggaranBeban} {KonteksAnggaranBeban(query)}",
                query.LegalEntityId,
                query.PeriodCode,
                "GeneralLedger.Export");
            if (tanpaHak is not null) return tanpaHak;

            var hasil = await _service.BuildExpenseBudgetActualCsvAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "RealisasiAnggaranBeban",
                query.LegalEntityId,
                query.PeriodCode,
                query.CostCenterId,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.RowCount
            };

            if (!hasil.Success)
            {
                await _loggerService.WarningAsync(
                    LogCategory, "GeneralLedger.Export", $"{hasil.Message} {KonteksAnggaranBeban(query)}", muatan);
                return ToActionResult(hasil);
            }

            await _loggerService.InfoAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);

            return File(hasil.Data!.Content, AccLedgerCsv.ContentType, hasil.Data.FileName);
        }

        private static string KonteksAnggaranBeban(ExpenseBudgetActualQuery query)
            => $"Badan hukum {query.LegalEntityId}, periode {(string.IsNullOrWhiteSpace(query.PeriodCode) ? "-" : query.PeriodCode.Trim())}, unit {(query.CostCenterId.HasValue ? query.CostCenterId.Value.ToString() : "semua unit")}.";

        private async Task<IActionResult?> TolakTanpaHakAnggaranAsync(
            string jenisLaporan,
            string pesanTolak,
            Guid legalEntityId,
            string? periodCode,
            string aksiLog)
        {
            if (await _accessPermissionService.HasAccessAsync(User, "Budget", "Read")) return null;

            await _loggerService.WarningAsync(
                LogCategory,
                aksiLog,
                pesanTolak,
                new { JenisLaporan = jenisLaporan, LegalEntityId = legalEntityId, PeriodCode = periodCode });

            return StatusCode(
                StatusCodes.Status403Forbidden,
                ApiResponse<object>.Fail(StatusCodes.Status403Forbidden, PesanTanpaHak));
        }

        [HttpGet("tax-account-summary")]
        [AccessAction("Read", "Read General Ledger", Description = "Melihat rekap akun pajak", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> GetTaxAccountSummary([FromQuery] TaxAccountSummaryQuery query, CancellationToken ct)
        {
            var hasil = await _service.GetTaxAccountSummaryAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "RekapAkunPajak",
                query.LegalEntityId,
                query.PeriodCode,
                hasil.StatusCode,
                JumlahKelompok = hasil.Data?.Groups.Count
            };

            if (hasil.Success)
            {
                await _loggerService.InfoAsync(
                    LogCategory, "FinancialStatement.TaxAccountSummary", hasil.Message, muatan);
            }
            else
            {
                await _loggerService.WarningAsync(
                    LogCategory, "FinancialStatement.TaxAccountSummary", hasil.Message, muatan);
            }

            return ToActionResult(hasil);
        }

        [HttpGet("tax-account-summary/export")]
        [AccessAction("Read", "Read General Ledger", Description = "Mengunduh rekap akun pajak sebagai CSV", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> ExportTaxAccountSummary([FromQuery] TaxAccountSummaryQuery query, CancellationToken ct)
        {
            var hasil = await _service.BuildTaxAccountSummaryCsvAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "RekapAkunPajak",
                query.LegalEntityId,
                query.PeriodCode,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.RowCount
            };

            if (!hasil.Success)
            {
                await _loggerService.WarningAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);
                return ToActionResult(hasil);
            }

            await _loggerService.InfoAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);

            return File(hasil.Data!.Content, AccLedgerCsv.ContentType, hasil.Data.FileName);
        }

        [HttpGet("tax-reconciliation")]
        [AccessAction("ReadTaxTransaction", "Read Tax Transaction", Description = "Melihat rekonsiliasi transaksi pajak dengan buku besar", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("GeneralLedger", "ReadTaxTransaction")]
        public async Task<IActionResult> GetTaxReconciliation([FromQuery] TaxReconciliationQuery query, CancellationToken ct)
        {
            var catatan = new List<AccGeneralLedgerService.CatatanSumberPajak>();
            var hasil = await _service.GetTaxReconciliationAsync(query, catatan, ct);

            var muatan = new
            {
                JenisLaporan = "RekonsiliasiPajak",
                query.LegalEntityId,
                query.PeriodCode,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.Rows.Count
            };

            await CatatSumberPajakAsync(catatan, muatan);

            if (hasil.Success)
            {
                var data = hasil.Data!;

                await _loggerService.InfoAsync(
                    LogCategory,
                    "FinancialStatement.TaxReconciliation",
                    $"{hasil.Message} Badan hukum {data.LegalEntityName}, bulan {data.PeriodCode}: {data.Rows.Count} baris pembanding, {data.Sources.Sum(x => x.RowCount)} baris transaksi sumber, {data.Deposits.Count} setoran; sumber tidak tersedia: {SebutSumberTidakTersedia(data.Sources, data.DepositSource)}.",
                    muatan);
            }
            else
            {
                await _loggerService.WarningAsync(
                    LogCategory,
                    "FinancialStatement.TaxReconciliation",
                    $"{hasil.Message} Rekonsiliasi pajak badan hukum {query.LegalEntityId}, bulan {query.PeriodCode}.",
                    muatan);
            }

            return ToActionResult(hasil);
        }

        [HttpGet("tax-reconciliation/transactions")]
        [AccessAction("ReadTaxTransaction", "Read Tax Transaction", Description = "Melihat daftar transaksi pajak dari modul sumber", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("GeneralLedger", "ReadTaxTransaction")]
        public async Task<IActionResult> GetTaxReconciliationTransactions([FromQuery] TaxTransactionQuery query, CancellationToken ct)
        {
            var catatan = new List<AccGeneralLedgerService.CatatanSumberPajak>();
            var hasil = await _service.GetTaxReconciliationTransactionsAsync(query, catatan, ct);

            var muatan = new
            {
                JenisLaporan = "TransaksiPajak",
                query.LegalEntityId,
                query.PeriodCode,
                query.TaxType,
                query.SourceModule,
                query.OnlyUnlinked,
                query.PageNumber,
                query.PageSize,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.TotalData
            };

            await CatatSumberPajakAsync(catatan, muatan);

            var saringan = SebutSaringanPajak(query.TaxType, query.SourceModule);

            if (hasil.Success)
            {
                var data = hasil.Data!;

                await _loggerService.InfoAsync(
                    LogCategory,
                    "FinancialStatement.TaxReconciliation",
                    $"{hasil.Message} Badan hukum {query.LegalEntityId}, bulan {query.PeriodCode}; saringan {saringan}, hanya tanpa jurnal {(query.OnlyUnlinked == true ? "ya" : "tidak")}, halaman {data.PageNumber} ukuran {data.PageSize}: {data.Items.Count} baris di halaman dari {data.TotalData}; sumber tidak tersedia: {SebutSumberTidakTersedia(data.Sources, null)}.",
                    muatan);
            }
            else
            {
                await _loggerService.WarningAsync(
                    LogCategory,
                    "FinancialStatement.TaxReconciliation",
                    $"{hasil.Message} Daftar transaksi pajak badan hukum {query.LegalEntityId}, bulan {query.PeriodCode}; saringan {saringan}, halaman {query.PageNumber?.ToString() ?? "bawaan"} ukuran {query.PageSize?.ToString() ?? "bawaan"}.",
                    muatan);
            }

            return ToActionResult(hasil);
        }

        [HttpGet("tax-reconciliation/journal-lines")]
        [AccessAction("ReadTaxTransaction", "Read Tax Transaction", Description = "Melihat baris jurnal akun pajak tanpa transaksi sumber", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("GeneralLedger", "ReadTaxTransaction")]
        public async Task<IActionResult> GetTaxReconciliationJournalLines([FromQuery] TaxJournalLineQuery query, CancellationToken ct)
        {
            var catatan = new List<AccGeneralLedgerService.CatatanSumberPajak>();
            var hasil = await _service.GetTaxReconciliationJournalLinesAsync(query, catatan, ct);

            var muatan = new
            {
                JenisLaporan = "BarisJurnalPajakTanpaSumber",
                query.LegalEntityId,
                query.PeriodCode,
                query.TaxType,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.Items.Count
            };

            await CatatSumberPajakAsync(catatan, muatan);

            if (hasil.Success)
            {
                await _loggerService.InfoAsync(
                    LogCategory,
                    "FinancialStatement.TaxReconciliation",
                    $"{hasil.Message} Badan hukum {query.LegalEntityId}, bulan {query.PeriodCode}, jenis pajak {query.TaxType}.",
                    muatan);
            }
            else
            {
                await _loggerService.WarningAsync(
                    LogCategory,
                    "FinancialStatement.TaxReconciliation",
                    $"{hasil.Message} Baris jurnal pajak tanpa sumber badan hukum {query.LegalEntityId}, bulan {query.PeriodCode}, jenis pajak {query.TaxType?.ToString() ?? "kosong"}.",
                    muatan);
            }

            return ToActionResult(hasil);
        }

        [HttpGet("tax-reconciliation/export")]
        [AccessAction("ReadTaxTransaction", "Read Tax Transaction", Description = "Mengunduh rekonsiliasi pajak sebagai CSV", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("GeneralLedger", "ReadTaxTransaction")]
        public async Task<IActionResult> ExportTaxReconciliation([FromQuery] TaxReconciliationQuery query, CancellationToken ct)
        {
            var catatan = new List<AccGeneralLedgerService.CatatanSumberPajak>();
            var hasil = await _service.BuildTaxReconciliationCsvAsync(query, catatan, ct);

            var muatan = new
            {
                JenisLaporan = "RekonsiliasiPajak",
                query.LegalEntityId,
                query.PeriodCode,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.RowCount
            };

            await CatatSumberPajakAsync(catatan, muatan);

            if (!hasil.Success)
            {
                await _loggerService.WarningAsync(
                    LogCategory,
                    "GeneralLedger.Export",
                    $"{hasil.Message} Unduhan rekonsiliasi pajak badan hukum {query.LegalEntityId}, bulan {query.PeriodCode}.",
                    muatan);
                return ToActionResult(hasil);
            }

            await _loggerService.InfoAsync(
                LogCategory,
                "GeneralLedger.Export",
                $"{hasil.Message} Badan hukum {query.LegalEntityId}, bulan {query.PeriodCode}, berkas {hasil.Data!.FileName}.",
                muatan);

            return File(hasil.Data.Content, AccLedgerCsv.ContentType, hasil.Data.FileName);
        }

        [HttpGet("tax-reconciliation/transactions/export")]
        [AccessAction("ReadTaxTransaction", "Read Tax Transaction", Description = "Mengunduh daftar transaksi pajak sebagai CSV", AccessType = AccessTypes.Read, SortOrder = 2)]
        [AccessPermission("GeneralLedger", "ReadTaxTransaction")]
        public async Task<IActionResult> ExportTaxReconciliationTransactions([FromQuery] TaxTransactionQuery query, CancellationToken ct)
        {
            var catatan = new List<AccGeneralLedgerService.CatatanSumberPajak>();
            var hasil = await _service.BuildTaxReconciliationTransactionsCsvAsync(query, catatan, ct);

            var muatan = new
            {
                JenisLaporan = "TransaksiPajak",
                query.LegalEntityId,
                query.PeriodCode,
                query.TaxType,
                query.SourceModule,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.RowCount
            };

            await CatatSumberPajakAsync(catatan, muatan);

            var saringan = SebutSaringanPajak(query.TaxType, query.SourceModule);

            if (!hasil.Success)
            {
                await _loggerService.WarningAsync(
                    LogCategory,
                    "GeneralLedger.Export",
                    $"{hasil.Message} Unduhan transaksi pajak badan hukum {query.LegalEntityId}, bulan {query.PeriodCode}; saringan {saringan}.",
                    muatan);
                return ToActionResult(hasil);
            }

            await _loggerService.InfoAsync(
                LogCategory,
                "GeneralLedger.Export",
                $"{hasil.Message} Badan hukum {query.LegalEntityId}, bulan {query.PeriodCode}; saringan {saringan}; berkas {hasil.Data!.FileName}.",
                muatan);

            return File(hasil.Data.Content, AccLedgerCsv.ContentType, hasil.Data.FileName);
        }

        private async Task CatatSumberPajakAsync(
            IEnumerable<AccGeneralLedgerService.CatatanSumberPajak> catatan,
            object muatan)
        {
            foreach (var c in catatan)
            {
                if (c.Galat)
                    await _loggerService.ErrorAsync(LogCategory, "FinancialStatement.TaxSource", c.Pesan, null, muatan);
                else
                    await _loggerService.WarningAsync(LogCategory, "FinancialStatement.TaxSource", c.Pesan, muatan);
            }
        }

        private static string SebutSaringanPajak(int? taxType, string? sourceModule)
        {
            var modul = string.IsNullOrWhiteSpace(sourceModule) ? "semua" : sourceModule.Trim();

            if (modul.Length > 50) modul = modul[..50];

            return $"jenis {taxType?.ToString() ?? "semua"}, modul {modul}";
        }

        private static string SebutSumberTidakTersedia(
            IEnumerable<TaxReconciliationSourceResponse> sumber,
            TaxReconciliationSourceResponse? setoran)
        {
            var daftar = sumber
                .Where(x => x.Availability != TaxSourceAvailability.Available)
                .Select(x => $"{x.SourceModule} ({x.AvailabilityName})")
                .ToList();

            if (setoran is not null && setoran.Availability != TaxSourceAvailability.Available)
                daftar.Add($"setoran {setoran.SourceModule} ({setoran.AvailabilityName})");

            return daftar.Count == 0 ? "tidak ada" : string.Join(", ", daftar);
        }

        [HttpGet("unit-income-statement")]
        [AccessAction("Read", "Read General Ledger", Description = "Melihat laba rugi per unit", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> GetUnitIncomeStatement([FromQuery] UnitIncomeStatementQuery query, CancellationToken ct)
        {
            var hasil = await _service.GetUnitIncomeStatementAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "LabaRugiPerUnit",
                query.LegalEntityId,
                query.PeriodCode,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.Groups.Sum(x => x.Rows.Count)
            };

            if (hasil.Success)
            {
                var data = hasil.Data!;

                await _loggerService.InfoAsync(
                    LogCategory,
                    "FinancialStatement.UnitIncomeStatement",
                    $"{hasil.Message} Badan hukum {data.LegalEntityName}: {data.Groups.Sum(x => x.Rows.Count)} baris unit dalam {data.Groups.Count} kelompok; keadaan alokasi {data.AllocationStateName}.",
                    muatan);
            }
            else
            {
                await _loggerService.WarningAsync(
                    LogCategory,
                    "FinancialStatement.UnitIncomeStatement",
                    $"{hasil.Message} Laba rugi per unit badan hukum {query.LegalEntityId}, periode {query.PeriodCode}.",
                    muatan);
            }

            return ToActionResult(hasil);
        }

        [HttpGet("unit-income-statement/detail")]
        [AccessAction("Read", "Read General Ledger", Description = "Melihat rincian laba rugi satu unit", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> GetUnitIncomeStatementDetail([FromQuery] UnitIncomeStatementDetailQuery query, CancellationToken ct)
        {
            var hasil = await _service.GetUnitIncomeStatementDetailAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "LabaRugiPerUnit",
                query.LegalEntityId,
                query.PeriodCode,
                query.RowKey,
                hasil.StatusCode
            };

            if (hasil.Success)
            {
                var data = hasil.Data!;

                await _loggerService.InfoAsync(
                    LogCategory,
                    "FinancialStatement.UnitIncomeStatement",
                    $"{hasil.Message} Badan hukum {data.LegalEntityName}; baris yang dibuka: {AccGeneralLedgerService.SebutBarisUnit(data.Row)} ({data.Row.GroupName}).",
                    muatan);
            }
            else
            {
                await _loggerService.WarningAsync(
                    LogCategory,
                    "FinancialStatement.UnitIncomeStatement",
                    $"{hasil.Message} Rincian laba rugi per unit badan hukum {query.LegalEntityId}, periode {query.PeriodCode}, baris {query.RowKey}.",
                    muatan);
            }

            return ToActionResult(hasil);
        }

        [HttpGet("unit-income-statement/export")]
        [AccessAction("Read", "Read General Ledger", Description = "Mengunduh laba rugi per unit sebagai CSV", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> ExportUnitIncomeStatement([FromQuery] UnitIncomeStatementQuery query, CancellationToken ct)
        {
            var hasil = await _service.BuildUnitIncomeStatementCsvAsync(query, ct);

            var muatan = new
            {
                JenisLaporan = "LabaRugiPerUnit",
                query.LegalEntityId,
                query.PeriodCode,
                hasil.StatusCode,
                JumlahBaris = hasil.Data?.RowCount
            };

            if (!hasil.Success)
            {
                await _loggerService.WarningAsync(
                    LogCategory,
                    "GeneralLedger.Export",
                    $"{hasil.Message} Unduhan laba rugi per unit badan hukum {query.LegalEntityId}, periode {query.PeriodCode}.",
                    muatan);
                return ToActionResult(hasil);
            }

            await _loggerService.InfoAsync(LogCategory, "GeneralLedger.Export", hasil.Message, muatan);

            return File(hasil.Data!.Content, AccLedgerCsv.ContentType, hasil.Data.FileName);
        }

        [HttpGet("account-balance/{accountId:guid}")]
        [AccessAction("Read", "Read General Ledger", Description = "Melihat saldo satu akun", AccessType = AccessTypes.Read, SortOrder = 1)]
        [AccessPermission("GeneralLedger", "Read")]
        public async Task<IActionResult> GetAccountBalance(
            Guid accountId,
            [FromQuery] string? periodCode,
            CancellationToken ct)
            => ToActionResult(await _service.GetAccountBalanceAsync(accountId, periodCode, ct));

        // ------------------------------------------------------------------
        // Pembantu
        // ------------------------------------------------------------------

        private IActionResult ToActionResult<T>(AccountingServiceResult<T> result)
        {
            return result.Success
                ? StatusCode(result.StatusCode, ApiResponse<T>.Ok(result.Data, result.Message))
                : StatusCode(result.StatusCode, ApiResponse<object>.Fail(result.StatusCode, result.Message));
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Services;

/// <summary>
/// Ringkasan masa pajak (BE-FIN-160, FIN-DES-156): total pajak per jenis dari seluruh modul, status setor turunan,
/// tanggal dan NTPN setoran terakhir, jendela baca, dan pembanding PPN. Baca saja; tidak menulis dan tidak menerbitkan
/// kejadian akuntansi.
/// </summary>
/// <remarks>
/// <para>
/// <b>Total tidak pernah ditebak.</b> Bila modul yang menyumbang jenis itu belum menyediakan antarmuka, menyatakan tidak
/// tersedia, galat, atau lewat batas waktu, total dan status dikirim <c>null</c> beserta alasannya.
/// </para>
/// <para>
/// <b>Tanpa siklus DI.</b> Sumber modul lain diambil dari <see cref="IServiceProvider"/> saat dipakai, bukan lewat
/// konstruktor, karena <see cref="FinanceTaxTransactionSource"/> (salah satu sumber itu) memakai layanan ini.
/// </para>
/// </remarks>
public sealed class FinanceTaxPeriodSummaryService
{
    /// <summary>Alasan baku bila total pajak masa tidak dapat dihitung (FIN-DES-156 butir 5).</summary>
    public const string ReasonOtherModulesUnavailable = "total pajak masa dari modul lain belum tersedia";

    /// <summary>Alasan baku PPh 25, PPh 29, dan Pajak Lainnya (FIN-DES-156 butir 6).</summary>
    public const string ReasonSelfPaid = "pajak dibayar sendiri; jumlahnya mengikuti setoran";

    public const string FinanceModule = "Finance";

    private const string PayrollModule = "Payroll";
    private const string BillingModule = "Billing";
    private const int ReadWindowMonths = 2;

    private const int NotDeposited = 1;
    private const int PartiallyDeposited = 2;
    private const int Deposited = 3;

    // Accounting memberi 30 detik per sumber; sisanya disediakan untuk pembacaan Finance sendiri.
    private static readonly TimeSpan OtherModulesTimeLimit = TimeSpan.FromSeconds(20);

    // Jenis yang punya status setor per masa (FIN-DES-156 butir 4); arah yang wajib disetor RS (butir 1).
    private static readonly AccountTaxType[] PeriodStatusTaxTypes =
        [AccountTaxType.Pph21, AccountTaxType.Pph23, AccountTaxType.Pph4Ayat2, AccountTaxType.Pph26];

    private static readonly AccTaxDirection[] WithheldDirections =
        [AccTaxDirection.WithheldByHospital, AccTaxDirection.SelfPaid];

    private readonly ApplicationDbContext _dbContext;
    private readonly FinanceTaxRowReader _reader;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<FinanceTaxPeriodSummaryService> _logger;

    public FinanceTaxPeriodSummaryService(
        ApplicationDbContext dbContext,
        FinanceTaxRowReader reader,
        IServiceProvider serviceProvider,
        ILogger<FinanceTaxPeriodSummaryService> logger)
    {
        _dbContext = dbContext;
        _reader = reader;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task<TaxPeriodSummaryResponse> GetAsync(string? periodCode, CancellationToken cancellationToken)
    {
        // FIN-VAL-345: masa wajib dan sah (pesan sama dengan FIN-VAL-332).
        var (year, month) = FinanceTaxPeriod.Parse(periodCode);

        // FIN-VAL-338: badan hukum utama harus tepat satu; pesan guard apa adanya.
        var legalEntityId = await AccountingLegalEntityGuard.AmbilBadanHukumUtamaAsync(_dbContext, cancellationToken);
        if (legalEntityId is null)
        {
            var failure = await AccountingLegalEntityGuard.PeriksaAsync<object>(_dbContext, cancellationToken);
            throw new TaxDepositConflictException(failure?.Message ?? AccountingLegalEntityGuard.PesanTanpaDefault);
        }

        var legalEntityName = await _dbContext.Set<MstLegalEntity>().AsNoTracking()
            .Where(x => x.Id == legalEntityId.Value)
            .Select(x => x.LegalEntityName)
            .SingleOrDefaultAsync(cancellationToken) ?? string.Empty;

        var activeDeposits = await LoadActiveDepositsAsync(legalEntityId.Value, year, month, cancellationToken);
        var byType = activeDeposits.ToLookup(x => x.DepositTaxType, StringComparer.Ordinal);

        var reading = await ReadPeriodAsync(legalEntityId.Value, year, month, cancellationToken);

        var taxTypes = new List<TaxTypeSummary>();
        foreach (var code in FinTaxDepositTypes.Ordered.Where(c => c != FinTaxDepositTypes.Ppn))
        {
            var deposits = byType[code].ToList();
            var latest = Latest(deposits);
            var deposited = deposits.Sum(x => x.Amount);
            var taxType = FinTaxDepositTypes.ToInterfaceTaxType(code);

            // PPh 25, PPh 29, dan Pajak Lainnya tidak punya pembanding transaksi (butir 6).
            var isSelfPaid = code is FinTaxDepositTypes.Pph25 or FinTaxDepositTypes.Pph29 or FinTaxDepositTypes.Other;
            var total = isSelfPaid ? null : reading.TotalWithheld(taxType);
            var emptyReason = isSelfPaid ? ReasonSelfPaid : total is null ? ReasonOtherModulesUnavailable : null;

            taxTypes.Add(new TaxTypeSummary
            {
                DepositTaxType = code,
                Label = FinTaxDepositTypes.GetLabel(code),
                InterfaceTaxType = (int)taxType,
                TotalTaxAmount = total,
                TotalEmptyReason = emptyReason,
                Sources = isSelfPaid ? [] : reading.Sources(taxType, WithheldDirections),
                ActiveDepositAmount = deposited,
                ActiveDepositCount = deposits.Count,
                DepositStatus = total is { } value ? ToStatusCode(DeriveStatus(value, deposits.Count, deposited)) : null,
                DepositStatusEmptyReason = emptyReason,
                LatestDepositDate = latest?.DepositDate,
                LatestNtpn = latest?.Ntpn,
            });
        }

        // PPN: pembanding tanpa status setor (FIN-DEC-306).
        var output = reading.VatTotal(AccountTaxType.PpnKeluaran, AccTaxDirection.WithheldByHospital);
        var input = reading.VatTotal(AccountTaxType.PpnMasukan, AccTaxDirection.WithheldFromHospital);

        return new TaxPeriodSummaryResponse
        {
            PeriodCode = FinanceTaxPeriod.Format(year, month),
            LegalEntityName = legalEntityName,
            GeneratedAt = DateTime.UtcNow,
            ReadWindow = BuildReadWindow(year, month),
            TaxTypes = taxTypes,
            Vat = new TaxVatSummary
            {
                OutputVatAmount = output,
                InputVatAmount = input,
                NetVatAmount = output is { } outputAmount && input is { } inputAmount ? outputAmount - inputAmount : null,
                ActiveDepositAmount = byType[FinTaxDepositTypes.Ppn].Sum(x => x.Amount),
                Sources = reading.Sources(AccountTaxType.PpnKeluaran, [AccTaxDirection.WithheldByHospital]),
                EmptyReason = output is null || input is null ? ReasonOtherModulesUnavailable : null,
            },
        };
    }

    /// <summary>
    /// Mengisi status setor baris Finance PPh 21, 23, 4(2), 26 yang wajib disetor RS (FIN-DES-158 butir 2). Bila total masa
    /// tidak dapat dihitung, baris dibiarkan dengan alasan baku yang sudah diisi pembaca.
    /// </summary>
    internal async Task ApplyRowDepositStatusAsync(
        Guid legalEntityId, IReadOnlyList<AccTaxTransactionRow> rows, CancellationToken cancellationToken)
    {
        var targets = rows
            .Where(x => PeriodStatusTaxTypes.Contains(x.TaxType) && WithheldDirections.Contains(x.Direction))
            .ToList();

        foreach (var group in targets.GroupBy(x => x.TaxPeriodCode))
        {
            var (year, month) = FinanceTaxPeriod.Parse(group.Key);

            // Dibukukan lebih dari dua bulan sesudah masanya: tidak ikut total masa itu (Lampiran A 14.9).
            var windowEnd = FinanceTaxPeriod.AddMonths(year, month, ReadWindowMonths);
            var withinWindow = new List<AccTaxTransactionRow>();
            foreach (var row in group)
            {
                if (FinanceTaxPeriod.Compare((row.BookingDate.Year, row.BookingDate.Month), windowEnd) > 0)
                    row.DepositEmptyReason = $"Mengikuti masa {group.Key}";
                else
                    withinWindow.Add(row);
            }

            if (withinWindow.Count == 0) continue;

            var reading = await ReadPeriodAsync(legalEntityId, year, month, cancellationToken);
            var activeDeposits = await LoadActiveDepositsAsync(legalEntityId, year, month, cancellationToken);

            foreach (var row in withinWindow)
            {
                if (reading.TotalWithheld(row.TaxType) is not { } total) continue;

                var deposits = activeDeposits
                    .Where(x => FinTaxDepositTypes.ToInterfaceTaxType(x.DepositTaxType) == row.TaxType)
                    .ToList();
                var latest = Latest(deposits);

                row.DepositStatus = DeriveStatus(total, deposits.Count, deposits.Sum(x => x.Amount));
                row.DepositDate = latest?.DepositDate.ToDateTime(TimeOnly.MinValue);
                row.Ntpn = latest?.Ntpn;
                row.DepositEmptyReason = null;
            }
        }
    }

    /// <summary>
    /// Baris pajak bermasa <paramref name="year"/>/<paramref name="month"/> dari seluruh modul pada jendela baca. Finance
    /// dibaca dari pembaca internal; modul lain lewat antarmuka Accounting, satu kueri per bulan.
    /// </summary>
    private async Task<PeriodReading> ReadPeriodAsync(
        Guid legalEntityId, int year, int month, CancellationToken cancellationToken)
    {
        var periodCode = FinanceTaxPeriod.Format(year, month);
        var months = WindowMonths(year, month);
        var last = months[^1];

        var financeRows = await _reader.ReadAsync(
            legalEntityId,
            new DateOnly(year, month, 1),
            new DateOnly(last.Year, last.Month, 1).AddMonths(1).AddDays(-1),
            cancellationToken);

        var modules = new List<ModuleRows>
        {
            new(FinanceModule, FinanceModule, null, financeRows.Where(x => x.TaxPeriodCode == periodCode).ToList())
        };

        using var timeLimit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeLimit.CancelAfter(OtherModulesTimeLimit);

        // Berurutan: semua sumber memakai DbContext scoped yang sama.
        foreach (var (module, source) in OtherSources())
        {
            modules.Add(await ReadModuleAsync(
                module, source, legalEntityId, periodCode, months, timeLimit.Token, cancellationToken));
        }

        return new PeriodReading(modules);
    }

    /// <summary>Implementasi modul lain yang terdaftar; Finance sengaja tidak diikutkan supaya tidak memanggil diri sendiri.</summary>
    private List<(string Module, IAccTaxTransactionSource Source)> OtherSources()
    {
        var registered = _serviceProvider.GetServices<IAccTaxTransactionSource>().ToList();
        var result = new List<(string Module, IAccTaxTransactionSource Source)>();

        foreach (var module in new[] { PayrollModule, BillingModule })
        {
            var source = registered.FirstOrDefault(x =>
                string.Equals(x.SourceModule?.Trim(), module, StringComparison.OrdinalIgnoreCase));
            if (source is not null) result.Add((module, source));
        }

        return result;
    }

    private async Task<ModuleRows> ReadModuleAsync(
        string module,
        IAccTaxTransactionSource source,
        Guid legalEntityId,
        string periodCode,
        IReadOnlyList<(int Year, int Month)> months,
        CancellationToken limitedToken,
        CancellationToken cancellationToken)
    {
        var name = module;
        try
        {
            if (!string.IsNullOrWhiteSpace(source.SourceName)) name = source.SourceName.Trim();

            var rows = new List<AccTaxTransactionRow>();
            foreach (var (year, month) in months)
            {
                var start = new DateTime(year, month, 1);
                var end = start.AddMonths(1).AddDays(-1);

                var result = await source.GetTaxTransactionsAsync(
                    new AccTaxSourceQuery
                    {
                        LegalEntityId = legalEntityId,
                        PeriodCode = FinanceTaxPeriod.Format(year, month),
                        StartDate = start,
                        EndDate = end
                    },
                    limitedToken);

                if (!result.Available)
                {
                    return new ModuleRows(module, name,
                        result.UnavailableReason ?? $"Modul {module} menyatakan data transaksi pajak tidak tersedia.", []);
                }

                rows.AddRange(result.Rows.Where(x =>
                    x.BookingDate.Date >= start && x.BookingDate.Date <= end
                    && string.Equals(x.TaxPeriodCode?.Trim(), periodCode, StringComparison.Ordinal)));
            }

            return new ModuleRows(module, name, null, rows);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            var timedOut = limitedToken.IsCancellationRequested;
            _logger.LogWarning(
                "Sumber transaksi pajak {Module} tidak terbaca untuk masa {PeriodCode}: {ErrorType}",
                module, periodCode, exception.GetType().Name);

            return new ModuleRows(module, name,
                timedOut ? $"Modul {module} tidak menjawab dalam batas waktu." : $"Data dari modul {module} gagal dibaca.", []);
        }
    }

    private Task<List<ActiveDeposit>> LoadActiveDepositsAsync(
        Guid legalEntityId, int year, int month, CancellationToken cancellationToken) =>
        // Setoran aktif saja: yang dibatalkan tetap ada di riwayat tetapi tidak dihitung.
        _dbContext.FinTaxDeposits.AsNoTracking()
            .Where(x => !x.IsDelete && !x.IsCancel
                        && x.LegalEntityId == legalEntityId
                        && x.TaxPeriodYear == year && x.TaxPeriodMonth == month)
            .Select(x => new ActiveDeposit(x.DepositTaxType, x.Amount, x.DepositDate, x.CreateDateTime, x.Ntpn))
            .ToListAsync(cancellationToken);

    private static ActiveDeposit? Latest(IEnumerable<ActiveDeposit> deposits) =>
        deposits.OrderByDescending(x => x.DepositDate).ThenByDescending(x => x.CreateDateTime).FirstOrDefault();

    /// <summary>FIN-DES-156 butir 4: tanpa setoran aktif = belum; jumlah ≥ total = disetor (termasuk total nol).</summary>
    private static int DeriveStatus(decimal total, int depositCount, decimal deposited) =>
        depositCount == 0 ? NotDeposited : deposited >= total ? Deposited : PartiallyDeposited;

    private static string ToStatusCode(int status) => status switch
    {
        Deposited => "DEPOSITED",
        PartiallyDeposited => "PARTIALLY_DEPOSITED",
        _ => "NOT_DEPOSITED"
    };

    /// <summary>
    /// Bulan <c>M</c> sampai dua bulan sesudahnya, atau sampai bulan berjalan (WIB) bila lebih awal
    /// (FIN-DES-156 butir 3, A-FIN-PJK-10). Masa di masa depan membaca bulannya sendiri.
    /// </summary>
    private static (int Year, int Month) WindowEnd(int year, int month)
    {
        var from = (Year: year, Month: month);
        var end = FinanceTaxPeriod.AddMonths(year, month, ReadWindowMonths);
        var today = FinanceBusinessDate.Today();
        var current = (Year: today.Year, Month: today.Month);

        var to = FinanceTaxPeriod.Compare(end, current) <= 0 ? end : current;
        return FinanceTaxPeriod.Compare(to, from) < 0 ? from : to;
    }

    private static List<(int Year, int Month)> WindowMonths(int year, int month)
    {
        var end = WindowEnd(year, month);
        var months = new List<(int Year, int Month)>();
        for (var cursor = (Year: year, Month: month);
             FinanceTaxPeriod.Compare(cursor, end) <= 0;
             cursor = FinanceTaxPeriod.AddMonths(cursor.Year, cursor.Month, 1))
        {
            months.Add(cursor);
        }

        return months;
    }

    private static TaxReadWindow BuildReadWindow(int year, int month)
    {
        var to = WindowEnd(year, month);

        return new TaxReadWindow
        {
            FromPeriodCode = FinanceTaxPeriod.Format(year, month),
            ToPeriodCode = FinanceTaxPeriod.Format(to.Year, to.Month),
        };
    }

    private sealed record ActiveDeposit(
        string DepositTaxType, decimal Amount, DateOnly DepositDate, DateTime CreateDateTime, string Ntpn);

    private sealed record ModuleRows(
        string Module, string Name, string? UnavailableReason, IReadOnlyList<AccTaxTransactionRow> Rows)
    {
        public bool Available => UnavailableReason is null;

        /// <summary>Aktif dan Pengganti ditambah, Pembalik dikurangi, Dibatalkan diabaikan.</summary>
        public decimal Total(AccountTaxType taxType, IReadOnlyCollection<AccTaxDirection> directions) =>
            Rows.Where(x => x.TaxType == taxType && directions.Contains(x.Direction))
                .Sum(x => x.RowStatus switch
                {
                    AccTaxRowStatus.Active or AccTaxRowStatus.Replacement => x.TaxAmount,
                    AccTaxRowStatus.Reversal => -x.TaxAmount,
                    _ => 0m
                });
    }

    private sealed class PeriodReading(IReadOnlyList<ModuleRows> modules)
    {
        /// <summary>Modul di luar Finance yang menyumbang jenis ini (Lampiran A 14.7).</summary>
        private static string? Contributor(AccountTaxType taxType) => taxType switch
        {
            AccountTaxType.Pph21 or AccountTaxType.Pph26 => PayrollModule,
            AccountTaxType.PpnKeluaran => BillingModule,
            _ => null
        };

        /// <summary>
        /// Total pajak yang wajib disetor RS. <c>null</c> bila ada modul terdaftar yang tidak terbaca (butir 5) atau modul
        /// penyumbang jenis ini belum menyediakan antarmuka.
        /// </summary>
        public decimal? TotalWithheld(AccountTaxType taxType)
        {
            var contributor = Contributor(taxType);
            var complete = modules.All(x => x.Available)
                           && (contributor is null || modules.Any(x => x.Module == contributor));

            return complete ? modules.Sum(x => x.Total(taxType, WithheldDirections)) : null;
        }

        /// <summary>Total PPN; hanya bergantung pada modul penyumbangnya.</summary>
        public decimal? VatTotal(AccountTaxType taxType, AccTaxDirection direction)
        {
            var contributor = Contributor(taxType);
            if (contributor is not null && !modules.Any(x => x.Module == contributor && x.Available)) return null;

            return modules.Where(x => x.Available).Sum(x => x.Total(taxType, [direction]));
        }

        public List<TaxSourceSummary> Sources(AccountTaxType taxType, IReadOnlyCollection<AccTaxDirection> directions)
        {
            var contributor = Contributor(taxType);
            var result = new List<TaxSourceSummary>();

            foreach (var module in modules)
            {
                decimal? amount = module.Available ? module.Total(taxType, directions) : null;

                // Modul yang tidak menyumbang jenis ini dan terbaca tanpa nilai tidak perlu ditampilkan.
                if (module.Module != FinanceModule && module.Module != contributor && amount == 0m) continue;

                result.Add(new TaxSourceSummary
                {
                    SourceModule = module.Module,
                    SourceName = module.Name,
                    Available = module.Available,
                    UnavailableReason = module.UnavailableReason,
                    TaxAmount = amount
                });
            }

            if (contributor is not null && modules.All(x => x.Module != contributor))
            {
                result.Add(new TaxSourceSummary
                {
                    SourceModule = contributor,
                    SourceName = contributor,
                    Available = false,
                    UnavailableReason = $"Modul {contributor} belum menyediakan antarmuka transaksi pajak."
                });
            }

            return result;
        }
    }
}

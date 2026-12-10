using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Tax.Services;

/// <summary>
/// Ringkasan masa pajak (BE-FIN-160, FIN-DES-156): setoran aktif per jenis, tanggal dan NTPN setoran terakhir,
/// jendela baca, dan pembanding PPN. Baca saja; tidak menulis dan tidak menerbitkan kejadian akuntansi.
/// </summary>
/// <remarks>
/// <para>
/// <b>Bagian yang belum ada (tahap 1).</b> Total pajak per jenis, rincian <c>sources[]</c>, status setor turunan,
/// serta PPN Keluaran/Masukan membutuhkan pembaca transaksi pajak Finance (<c>BE-FIN-156</c>) dan antarmuka
/// Lampiran A (<c>IAccTaxTransactionSource</c>) yang belum ada di source. Selama itu nilainya dikirim <c>null</c>
/// dengan alasan baku "total pajak masa dari modul lain belum tersedia" (FIN-DES-156 butir 5) — tidak menebak dan
/// tidak pernah berupa nol. Status setor <b>tidak</b> diturunkan dari total yang tidak ada.
/// </para>
/// </remarks>
public sealed class FinanceTaxPeriodSummaryService
{
    /// <summary>Alasan baku bila total pajak masa tidak dapat dihitung (FIN-DES-156 butir 5).</summary>
    public const string ReasonOtherModulesUnavailable = "total pajak masa dari modul lain belum tersedia";

    /// <summary>Alasan baku PPh 25, PPh 29, dan Pajak Lainnya (FIN-DES-156 butir 6).</summary>
    public const string ReasonSelfPaid = "pajak dibayar sendiri; jumlahnya mengikuti setoran";

    private const int ReadWindowMonths = 2;

    private readonly ApplicationDbContext _dbContext;

    public FinanceTaxPeriodSummaryService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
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

        // Setoran aktif saja: yang dibatalkan tetap ada di riwayat tetapi tidak dihitung.
        var activeDeposits = await _dbContext.FinTaxDeposits.AsNoTracking()
            .Where(x => !x.IsDelete && !x.IsCancel
                        && x.LegalEntityId == legalEntityId.Value
                        && x.TaxPeriodYear == year && x.TaxPeriodMonth == month)
            .Select(x => new { x.DepositTaxType, x.Amount, x.DepositDate, x.CreateDateTime, x.Ntpn })
            .ToListAsync(cancellationToken);

        var byType = activeDeposits.ToLookup(x => x.DepositTaxType, StringComparer.Ordinal);

        var taxTypes = new List<TaxTypeSummary>();
        foreach (var code in FinTaxDepositTypes.Ordered.Where(c => c != FinTaxDepositTypes.Ppn))
        {
            var rows = byType[code].ToList();
            var latest = rows
                .OrderByDescending(x => x.DepositDate)
                .ThenByDescending(x => x.CreateDateTime)
                .FirstOrDefault();

            // PPh 25, PPh 29, dan Pajak Lainnya tidak punya pembanding transaksi (butir 6); jenis lain menunggu
            // total dari modul sumber (butir 1–5), yang belum dapat dibaca.
            var reason = code is FinTaxDepositTypes.Pph25 or FinTaxDepositTypes.Pph29 or FinTaxDepositTypes.Other
                ? ReasonSelfPaid
                : ReasonOtherModulesUnavailable;

            taxTypes.Add(new TaxTypeSummary
            {
                DepositTaxType = code,
                Label = FinTaxDepositTypes.GetLabel(code),
                InterfaceTaxType = (int)FinTaxDepositTypes.ToInterfaceTaxType(code),
                TotalTaxAmount = null,
                TotalEmptyReason = reason,
                ActiveDepositAmount = rows.Sum(x => x.Amount),
                ActiveDepositCount = rows.Count,
                DepositStatus = null,
                DepositStatusEmptyReason = reason,
                LatestDepositDate = latest?.DepositDate,
                LatestNtpn = latest?.Ntpn,
            });
        }

        return new TaxPeriodSummaryResponse
        {
            PeriodCode = FinanceTaxPeriod.Format(year, month),
            LegalEntityName = legalEntityName,
            GeneratedAt = DateTime.UtcNow,
            ReadWindow = BuildReadWindow(year, month),
            TaxTypes = taxTypes,
            Vat = new TaxVatSummary
            {
                ActiveDepositAmount = byType[FinTaxDepositTypes.Ppn].Sum(x => x.Amount),
                EmptyReason = ReasonOtherModulesUnavailable,
            },
        };
    }

    /// <summary>
    /// Bulan <c>M</c> sampai dua bulan sesudahnya, atau sampai bulan berjalan (WIB) bila lebih awal
    /// (FIN-DES-156 butir 3, A-FIN-PJK-10). Masa di masa depan membaca bulannya sendiri.
    /// </summary>
    private static TaxReadWindow BuildReadWindow(int year, int month)
    {
        var from = (Year: year, Month: month);
        var end = FinanceTaxPeriod.AddMonths(year, month, ReadWindowMonths);
        var today = FinanceBusinessDate.Today();
        var current = (Year: today.Year, Month: today.Month);

        var to = FinanceTaxPeriod.Compare(end, current) <= 0 ? end : current;
        if (FinanceTaxPeriod.Compare(to, from) < 0) to = from;

        return new TaxReadWindow
        {
            FromPeriodCode = FinanceTaxPeriod.Format(from.Year, from.Month),
            ToPeriodCode = FinanceTaxPeriod.Format(to.Year, to.Month),
        };
    }
}

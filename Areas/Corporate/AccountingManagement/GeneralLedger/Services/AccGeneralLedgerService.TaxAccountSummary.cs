using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services
{
    public partial class AccGeneralLedgerService
    {
        public async Task<AccountingServiceResult<TaxAccountSummaryResponse>> GetTaxAccountSummaryAsync(
            TaxAccountSummaryQuery query,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<TaxAccountSummaryResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var siap = await SiapkanPeriodeLaporanAsync<TaxAccountSummaryResponse>(
                query.LegalEntityId, query.PeriodCode, ct);
            if (siap.Gagal is not null) return siap.Gagal;

            var periode = siap.Periode!;
            var awal = periode.StartDate;
            var akhir = periode.EndDate;

            var akunBertanda = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.LegalEntityId == query.LegalEntityId
                            && x.TaxType != null)
                .Select(x => new
                {
                    x.Id,
                    x.AccountCode,
                    x.AccountName,
                    x.AccountType,
                    x.IsActive,
                    x.TaxType
                })
                .ToListAsync(ct);

            var petaPembuka = new Dictionary<Guid, decimal>();
            var petaMutasi = new Dictionary<Guid, (decimal Debit, decimal Kredit)>();

            if (akunBertanda.Count > 0)
            {
                var idAkun = akunBertanda.Select(x => x.Id).ToList();
                var dasar = BarisDisahkan(query.LegalEntityId).Where(x => idAkun.Contains(x.AccountId));

                var mutasi = await dasar
                    .Where(x => _db.Set<AccJournal>().Any(j => j.Id == x.JournalId
                                                              && j.AccountingDate >= awal
                                                              && j.AccountingDate <= akhir))
                    .GroupBy(x => x.AccountId)
                    .Select(g => new
                    {
                        AccountId = g.Key,
                        Debit = g.Sum(x => x.DebitAmount),
                        Kredit = g.Sum(x => x.CreditAmount)
                    })
                    .ToListAsync(ct);

                var pembuka = await dasar
                    .Where(x => _db.Set<AccJournal>().Any(j => j.Id == x.JournalId
                                                              && j.AccountingDate < awal))
                    .GroupBy(x => x.AccountId)
                    .Select(g => new
                    {
                        AccountId = g.Key,
                        Saldo = g.Sum(x => x.DebitAmount - x.CreditAmount)
                    })
                    .ToListAsync(ct);

                petaPembuka = pembuka.ToDictionary(x => x.AccountId, x => x.Saldo);
                petaMutasi = mutasi.ToDictionary(x => x.AccountId, x => (x.Debit, x.Kredit));
            }

            var kelompok = new List<TaxAccountSummaryGroupResponse>();

            foreach (var grup in akunBertanda
                         .GroupBy(x => new { TaxType = x.TaxType!.Value, x.AccountType })
                         .OrderBy(g => (int)g.Key.TaxType)
                         .ThenBy(g => (int)g.Key.AccountType))
            {
                var tandaKredit = grup.Key.AccountType != AccountType.Asset;
                var baris = new List<TaxAccountSummaryRowResponse>();

                foreach (var a in grup.OrderBy(x => x.AccountCode, StringComparer.Ordinal))
                {
                    var saldoMentah = petaPembuka.GetValueOrDefault(a.Id);
                    var (debit, kredit) = petaMutasi.GetValueOrDefault(a.Id);

                    var saldoAwal = tandaKredit ? -saldoMentah : saldoMentah;
                    var saldoAkhir = tandaKredit ? saldoAwal + kredit - debit : saldoAwal + debit - kredit;

                    var nilai = new TaxAccountSummaryAmountsResponse
                    {
                        OpeningBalance = saldoAwal,
                        Debit = debit,
                        Credit = kredit,
                        ClosingBalance = saldoAkhir
                    };

                    var semuaNol = saldoAwal == 0m && debit == 0m && kredit == 0m && saldoAkhir == 0m;
                    if (!a.IsActive && semuaNol) continue;

                    baris.Add(new TaxAccountSummaryRowResponse
                    {
                        AccountId = a.Id,
                        AccountCode = a.AccountCode,
                        AccountName = a.AccountName,
                        IsActive = a.IsActive,
                        Amounts = nilai
                    });
                }

                if (baris.Count == 0) continue;

                kelompok.Add(new TaxAccountSummaryGroupResponse
                {
                    TaxType = grup.Key.TaxType,
                    TaxTypeName = AccChartOfAccountService.NamaJenisPajak(grup.Key.TaxType),
                    AccountType = grup.Key.AccountType,
                    AccountTypeName = JudulBagian(grup.Key.AccountType),
                    Rows = baris,
                    Subtotal = new TaxAccountSummaryAmountsResponse
                    {
                        OpeningBalance = baris.Sum(x => x.Amounts.OpeningBalance),
                        Debit = baris.Sum(x => x.Amounts.Debit),
                        Credit = baris.Sum(x => x.Amounts.Credit),
                        ClosingBalance = baris.Sum(x => x.Amounts.ClosingBalance)
                    }
                });
            }

            var namaPeriode = NamaPeriode(periode);
            var namaBadanHukum = await NamaBadanHukumAsync(query.LegalEntityId, ct);
            var jumlahBaris = kelompok.Sum(x => x.Rows.Count);

            var hasil = new TaxAccountSummaryResponse
            {
                LegalEntityId = query.LegalEntityId,
                PeriodCode = periode.PeriodCode,
                PeriodName = namaPeriode,
                PeriodStartDate = periode.StartDate,
                PeriodEndDate = periode.EndDate,
                TaggedAccountCount = akunBertanda.Count,
                Groups = kelompok
            };

            return AccountingServiceResult<TaxAccountSummaryResponse>.Ok(
                hasil,
                $"Rekap akun pajak {namaPeriode} badan hukum {namaBadanHukum} berhasil diambil: {jumlahBaris} akun dalam {kelompok.Count} kelompok.");
        }
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Services
{
    public partial class AccBudgetService
    {
        public const int BatasBaris = 10000;

        public const int BatasGalat = 50;

        private const decimal NilaiMaksimum = 999_999_999_999_999.99m;

        private const string KolomAkun = "Kode Akun";

        private const string KolomUnit = "Kode Unit Biaya";

        private const string KolomNilai = "Nilai bulan";

        private static readonly string[] NamaBulan =
        {
            "Januari", "Februari", "Maret", "April", "Mei", "Juni",
            "Juli", "Agustus", "September", "Oktober", "November", "Desember"
        };

        private static readonly string[] SingkatanBulan =
        {
            "Jan", "Feb", "Mar", "Apr", "Mei", "Jun", "Jul", "Agu", "Sep", "Okt", "Nov", "Des"
        };

        private sealed record BarisSiap(int Nomor, Guid AccountId, Guid? CostCenterId, decimal[] Nilai);

        private sealed record AkunBaris(Guid Id, string AccountCode, AccountType AccountType, bool IsActive, bool IsPostable);

        private sealed record UnitBaris(Guid Id, Guid LegalEntityId, string CostCenterCode, bool IsActive);

        public async Task<(AccountingServiceResult<BudgetDetailResponse> Hasil, List<BudgetImportErrorResponse> Galat)> ReplaceLinesAsync(
            Guid id,
            ReplaceBudgetLinesRequest request,
            Guid actorUserId,
            BudgetActorPermissions izin,
            CancellationToken ct = default)
        {
            var kosong = new List<BudgetImportErrorResponse>();

            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<BudgetDetailResponse>(_db, ct);
            if (penjaga is not null) return (penjaga, kosong);

            var anggaran = await AmbilKepalaAsync(id, ct);
            if (anggaran is null) return (TidakDitemukan<BudgetDetailResponse>(), kosong);

            var tidakDapatDiubah = PeriksaDapatDiubah<BudgetDetailResponse>(anggaran, "diubah");
            if (tidakDapatDiubah is not null) return (tidakDapatDiubah, kosong);

            var masukan = request.Lines ?? new List<BudgetLineRequest>();

            if (masukan.Count > BatasBaris)
            {
                return (AccountingServiceResult<BudgetDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"Baris anggaran paling banyak {BatasBaris} baris."), kosong);
            }

            var galat = new List<BudgetImportErrorResponse>();
            var siap = new List<BarisSiap>();

            for (var i = 0; i < masukan.Count; i++)
            {
                var nomor = i + 1;
                var nilai = masukan[i].Amounts?.ToArray() ?? Array.Empty<decimal>();

                if (nilai.Length != JumlahBulan)
                {
                    galat.Add(Galat(nomor, KolomNilai, false,
                        "harus berisi tepat dua belas nilai bulan, Januari sampai Desember."));
                    continue;
                }

                siap.Add(new BarisSiap(nomor, masukan[i].AccountId, masukan[i].CostCenterId, nilai));
            }

            galat.AddRange(await ValidasiBarisAsync(anggaran.LegalEntityId, siap, false, ct));

            if (galat.Count > 0)
            {
                var urut = galat.OrderBy(x => x.RowNumber).ToList();
                return (AccountingServiceResult<BudgetDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    RingkasGalat("Baris anggaran tidak disimpan", urut)), urut.Take(BatasGalat).ToList());
            }

            var hasil = await SimpanBarisAsync(anggaran, siap, actorUserId, izin, string.Empty, ct);
            return (hasil, kosong);
        }

        private async Task<AccBudget?> AmbilKepalaAsync(Guid id, CancellationToken ct)
        {
            var utama = await AccountingLegalEntityGuard.AmbilBadanHukumUtamaAsync(_db, ct);

            return await _db.Set<AccBudget>()
                .AsNoTracking()
                .Include(x => x.LegalEntity)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && x.LegalEntityId == utama, ct);
        }

        private async Task<List<BudgetImportErrorResponse>> ValidasiBarisAsync(
            Guid legalEntityId,
            IReadOnlyList<BarisSiap> baris,
            bool dariCsv,
            CancellationToken ct)
        {
            var galat = new List<BudgetImportErrorResponse>();
            if (baris.Count == 0) return galat;

            var idAkun = baris.Select(x => x.AccountId).Distinct().ToList();
            var akun = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => idAkun.Contains(x.Id) && x.LegalEntityId == legalEntityId && !x.IsDelete)
                .Select(x => new AkunBaris(x.Id, x.AccountCode, x.AccountType, x.IsActive, x.IsPostable))
                .ToDictionaryAsync(x => x.Id, ct);

            var idUnit = baris.Where(x => x.CostCenterId.HasValue).Select(x => x.CostCenterId!.Value).Distinct().ToList();
            var unit = await _db.Set<MstCostCenter>()
                .AsNoTracking()
                .Where(x => idUnit.Contains(x.Id) && !x.IsDelete)
                .Select(x => new UnitBaris(x.Id, x.LegalEntityId, x.CostCenterCode, x.IsActive))
                .ToDictionaryAsync(x => x.Id, ct);

            var sudahAda = new Dictionary<(Guid, Guid), int>();

            foreach (var b in baris)
            {
                if (!akun.TryGetValue(b.AccountId, out var a))
                {
                    galat.Add(Galat(b.Nomor, KolomAkun, dariCsv, "akun tidak ditemukan pada badan hukum ini."));
                    continue;
                }

                var akunSah = a.IsActive && a.IsPostable
                              && (a.AccountType == AccountType.Revenue || a.AccountType == AccountType.Expense);

                if (!akunSah)
                {
                    galat.Add(Galat(b.Nomor, KolomAkun, dariCsv,
                        $"akun {a.AccountCode} bukan akun Pendapatan atau Beban penerima transaksi yang aktif."));
                }

                var kodeUnit = string.Empty;

                if (b.CostCenterId.HasValue)
                {
                    if (!unit.TryGetValue(b.CostCenterId.Value, out var u) || u.LegalEntityId != legalEntityId || !u.IsActive)
                    {
                        galat.Add(Galat(b.Nomor, KolomUnit, dariCsv,
                            "unit biaya tidak ditemukan atau tidak aktif pada badan hukum ini."));
                    }
                    else
                    {
                        kodeUnit = u.CostCenterCode;
                    }
                }
                else if (a.AccountType == AccountType.Expense)
                {
                    galat.Add(Galat(b.Nomor, KolomUnit, dariCsv,
                        $"akun beban {a.AccountCode} wajib memiliki unit biaya."));
                }

                for (var i = 0; i < JumlahBulan; i++)
                {
                    var kolom = dariCsv ? SingkatanBulan[i] : KolomNilai;
                    var nilai = b.Nilai[i];

                    if (nilai < 0)
                        galat.Add(Galat(b.Nomor, kolom, dariCsv, $"nilai {NamaBulan[i]} tidak boleh negatif."));
                    else if (decimal.Round(nilai, 2) != nilai)
                        galat.Add(Galat(b.Nomor, kolom, dariCsv, $"nilai {NamaBulan[i]} paling banyak dua desimal."));
                    else if (nilai > NilaiMaksimum)
                        galat.Add(Galat(b.Nomor, kolom, dariCsv, $"nilai {NamaBulan[i]} melebihi batas yang diizinkan."));
                }

                var kunci = (b.AccountId, b.CostCenterId ?? Guid.Empty);

                if (sudahAda.TryGetValue(kunci, out var nomorAwal))
                {
                    var labelUnit = string.IsNullOrEmpty(kodeUnit) ? "tanpa unit" : $"unit {kodeUnit}";
                    galat.Add(Galat(b.Nomor, KolomAkun, dariCsv,
                        $"akun {a.AccountCode} dengan {labelUnit} sudah ada di baris {nomorAwal}."));
                }
                else
                {
                    sudahAda[kunci] = b.Nomor;
                }
            }

            return galat;
        }

        private async Task<AccountingServiceResult<BudgetDetailResponse>> SimpanBarisAsync(
            AccBudget kepala,
            IReadOnlyList<BarisSiap> baris,
            Guid actorUserId,
            BudgetActorPermissions izin,
            string akhiranPesan,
            CancellationToken ct)
        {
            return await JalankanBerkunciAsync(
                kepala.LegalEntityId,
                kepala.FiscalYear,
                "Baris anggaran berubah bersamaan. Muat ulang rincian lalu simpan lagi.",
                async () =>
                {
                    var anggaran = await _db.Set<AccBudget>()
                        .FirstOrDefaultAsync(x => x.Id == kepala.Id && !x.IsDelete, ct);

                    if (anggaran is null) return TidakDitemukan<BudgetDetailResponse>();

                    var tidakDapatDiubah = PeriksaDapatDiubah<BudgetDetailResponse>(anggaran, "diubah");
                    if (tidakDapatDiubah is not null) return tidakDapatDiubah;

                    var bulanTerkunci = await PeriksaBulanTerkunciAsync(
                        anggaran,
                        baris.Select(b => new NilaiBaris(b.AccountId, b.CostCenterId, b.Nilai)),
                        ct);
                    if (bulanTerkunci is not null) return bulanTerkunci;

                    await _db.Set<AccBudgetLine>()
                        .Where(x => x.BudgetId == anggaran.Id)
                        .ExecuteDeleteAsync(ct);

                    var sekarang = DateTime.UtcNow;

                    foreach (var b in baris)
                    {
                        _db.Set<AccBudgetLine>().Add(new AccBudgetLine
                        {
                            Id = Guid.NewGuid(),
                            BudgetId = anggaran.Id,
                            AccountId = b.AccountId,
                            CostCenterId = b.CostCenterId,
                            Amount01 = b.Nilai[0],
                            Amount02 = b.Nilai[1],
                            Amount03 = b.Nilai[2],
                            Amount04 = b.Nilai[3],
                            Amount05 = b.Nilai[4],
                            Amount06 = b.Nilai[5],
                            Amount07 = b.Nilai[6],
                            Amount08 = b.Nilai[7],
                            Amount09 = b.Nilai[8],
                            Amount10 = b.Nilai[9],
                            Amount11 = b.Nilai[10],
                            Amount12 = b.Nilai[11],
                            CreateBy = actorUserId,
                            CreateDateTime = sekarang
                        });
                    }

                    anggaran.UpdateBy = actorUserId;
                    anggaran.UpdateDateTime = sekarang;

                    await _db.SaveChangesAsync(ct);

                    var rincian = await SusunRincianAsync(anggaran.Id, anggaran.LegalEntityId, izin, ct);

                    return AccountingServiceResult<BudgetDetailResponse>.Ok(
                        rincian,
                        $"Baris anggaran {anggaran.FiscalYear} versi {anggaran.VersionNo} disimpan: {baris.Count} baris{akhiranPesan}.");
                },
                ct);
        }

        private static BudgetImportErrorResponse Galat(int nomor, string kolom, bool dariCsv, string pesan)
            => new()
            {
                RowNumber = nomor,
                Column = kolom,
                Message = dariCsv ? $"Baris {nomor} kolom {kolom}: {pesan}" : $"Baris {nomor}: {pesan}"
            };

        private static string RingkasGalat(string awalan, IReadOnlyList<BudgetImportErrorResponse> galat)
        {
            var sisa = galat.Count - 1;
            var tambahan = sisa > 0 ? $" Ada {sisa} galat lain{(galat.Count > BatasGalat ? $"; {BatasGalat} pertama disebut" : string.Empty)}." : string.Empty;
            return $"{awalan}: {galat[0].Message}{tambahan}";
        }
    }
}

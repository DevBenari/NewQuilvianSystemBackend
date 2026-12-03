using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Services
{
    public partial class AccBudgetService
    {
        private const int BatasBarisTerkunciDisebut = 5;

        private sealed record NilaiBaris(Guid AccountId, Guid? CostCenterId, decimal[] Nilai);

        public async Task<AccountingServiceResult<BudgetDetailResponse>> ReviseAsync(
            Guid id,
            Guid actorUserId,
            BudgetActorPermissions izin,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<BudgetDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var kepala = await AmbilKepalaAsync(id, ct);
            if (kepala is null) return TidakDitemukan<BudgetDetailResponse>();

            return await JalankanBerkunciAsync(
                kepala.LegalEntityId,
                kepala.FiscalYear,
                $"Anggaran {kepala.FiscalYear} baru saja berubah oleh pengguna lain. Muat ulang.",
                async () =>
                {
                    var asal = await _db.Set<AccBudget>()
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.Id == kepala.Id && !x.IsDelete, ct);

                    if (asal is null) return TidakDitemukan<BudgetDetailResponse>();

                    if (asal.BudgetStatus != BudgetStatus.Approved)
                    {
                        return AccountingServiceResult<BudgetDetailResponse>.Fail(
                            StatusCodes.Status409Conflict,
                            "Revisi hanya dapat dibuat dari versi yang disetujui.");
                    }

                    var versiTahun = await _db.Set<AccBudget>()
                        .AsNoTracking()
                        .Where(x => !x.IsDelete && x.LegalEntityId == asal.LegalEntityId && x.FiscalYear == asal.FiscalYear)
                        .Select(x => new { x.VersionNo, x.BudgetStatus })
                        .ToListAsync(ct);

                    var dalamProses = versiTahun
                        .Where(x => DalamProses(x.BudgetStatus))
                        .OrderBy(x => x.VersionNo)
                        .FirstOrDefault();

                    if (dalamProses is not null)
                    {
                        return AccountingServiceResult<BudgetDetailResponse>.Fail(
                            StatusCodes.Status409Conflict,
                            $"Anggaran {asal.FiscalYear} versi {dalamProses.VersionNo} masih dalam proses. Selesaikan atau hapus dulu.");
                    }

                    var nomorBaru = versiTahun.Max(x => x.VersionNo) + 1;

                    var barisAsal = await _db.Set<AccBudgetLine>()
                        .AsNoTracking()
                        .Where(x => x.BudgetId == asal.Id && !x.IsDelete)
                        .ToListAsync(ct);

                    var sekarang = DateTime.UtcNow;

                    var baru = new AccBudget
                    {
                        Id = Guid.NewGuid(),
                        LegalEntityId = asal.LegalEntityId,
                        FiscalYear = asal.FiscalYear,
                        VersionNo = nomorBaru,
                        BudgetStatus = BudgetStatus.Draft,
                        Description = asal.Description,
                        SourceBudgetId = asal.Id,
                        CreateBy = actorUserId,
                        CreateDateTime = sekarang
                    };

                    _db.Set<AccBudget>().Add(baru);

                    foreach (var b in barisAsal)
                    {
                        _db.Set<AccBudgetLine>().Add(new AccBudgetLine
                        {
                            Id = Guid.NewGuid(),
                            BudgetId = baru.Id,
                            AccountId = b.AccountId,
                            CostCenterId = b.CostCenterId,
                            Amount01 = b.Amount01,
                            Amount02 = b.Amount02,
                            Amount03 = b.Amount03,
                            Amount04 = b.Amount04,
                            Amount05 = b.Amount05,
                            Amount06 = b.Amount06,
                            Amount07 = b.Amount07,
                            Amount08 = b.Amount08,
                            Amount09 = b.Amount09,
                            Amount10 = b.Amount10,
                            Amount11 = b.Amount11,
                            Amount12 = b.Amount12,
                            CreateBy = actorUserId,
                            CreateDateTime = sekarang
                        });
                    }

                    await _db.SaveChangesAsync(ct);

                    var rincian = await SusunRincianAsync(baru.Id, baru.LegalEntityId, izin, ct);

                    return AccountingServiceResult<BudgetDetailResponse>.Ok(
                        rincian,
                        $"Anggaran {baru.FiscalYear} versi {nomorBaru} dibuat dari versi {asal.VersionNo} ({barisAsal.Count} baris disalin).",
                        StatusCodes.Status201Created);
                },
                ct);
        }

        private static bool DalamProses(BudgetStatus status)
            => status is BudgetStatus.Draft or BudgetStatus.Submitted or BudgetStatus.Rejected;

        private async Task<bool> AdaVersiDalamProsesAsync(Guid legalEntityId, int tahun, CancellationToken ct)
            => await _db.Set<AccBudget>()
                .AsNoTracking()
                .AnyAsync(x => !x.IsDelete
                               && x.LegalEntityId == legalEntityId
                               && x.FiscalYear == tahun
                               && (x.BudgetStatus == BudgetStatus.Draft
                                   || x.BudgetStatus == BudgetStatus.Submitted
                                   || x.BudgetStatus == BudgetStatus.Rejected), ct);

        private async Task<List<int>> AmbilBulanTerkunciAsync(Guid legalEntityId, int tahun, CancellationToken ct)
            => await _db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.LegalEntityId == legalEntityId
                            && x.FiscalYear == tahun
                            && x.PeriodMonth >= 1
                            && x.PeriodMonth <= JumlahBulan
                            && x.PeriodStatus != AccountingPeriodStatus.Open)
                .Select(x => x.PeriodMonth)
                .Distinct()
                .OrderBy(x => x)
                .ToListAsync(ct);

        private async Task<AccountingServiceResult<BudgetDetailResponse>?> PeriksaBulanTerkunciAsync(
            AccBudget anggaran,
            IEnumerable<NilaiBaris> baris,
            CancellationToken ct)
        {
            if (anggaran.SourceBudgetId is null) return null;

            var terkunci = await AmbilBulanTerkunciAsync(anggaran.LegalEntityId, anggaran.FiscalYear, ct);
            if (terkunci.Count == 0) return null;

            var acuanId = await _db.Set<AccBudget>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.LegalEntityId == anggaran.LegalEntityId
                            && x.FiscalYear == anggaran.FiscalYear
                            && x.BudgetStatus == BudgetStatus.Approved
                            && x.Id != anggaran.Id)
                .Select(x => x.Id)
                .FirstOrDefaultAsync(ct);

            if (acuanId == Guid.Empty) acuanId = anggaran.SourceBudgetId.Value;

            var acuan = (await _db.Set<AccBudgetLine>()
                    .AsNoTracking()
                    .Where(x => x.BudgetId == acuanId && !x.IsDelete)
                    .ToListAsync(ct))
                .ToDictionary(x => (x.AccountId, x.CostCenterId ?? Guid.Empty), NilaiBulan);

            var usulan = new Dictionary<(Guid, Guid), decimal[]>();
            foreach (var b in baris)
                usulan[(b.AccountId, b.CostCenterId ?? Guid.Empty)] = b.Nilai;

            var kunciSemua = acuan.Keys.Union(usulan.Keys).ToList();

            static decimal Ambil(Dictionary<(Guid, Guid), decimal[]> peta, (Guid, Guid) kunci, int indeks)
                => peta.TryGetValue(kunci, out var nilai) ? nilai[indeks] : 0m;

            foreach (var bulan in terkunci)
            {
                var indeks = bulan - 1;
                var berubah = kunciSemua
                    .Where(k => Ambil(acuan, k, indeks) != Ambil(usulan, k, indeks))
                    .ToList();

                if (berubah.Count == 0) continue;

                var label = await LabelBarisAsync(berubah, ct);
                var disebut = string.Join(", ", label.Take(BatasBarisTerkunciDisebut));
                var sisa = label.Count > BatasBarisTerkunciDisebut
                    ? $", dan {label.Count - BatasBarisTerkunciDisebut} baris lain"
                    : string.Empty;

                return AccountingServiceResult<BudgetDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Nilai bulan {NamaBulan[indeks]} {anggaran.FiscalYear} tidak boleh berubah karena periodenya sudah tidak Terbuka: {disebut}{sisa}.");
            }

            return null;
        }

        private async Task<List<string>> LabelBarisAsync(IReadOnlyList<(Guid AccountId, Guid CostCenterId)> kunci, CancellationToken ct)
        {
            var idAkun = kunci.Select(x => x.AccountId).Distinct().ToList();
            var idUnit = kunci.Where(x => x.CostCenterId != Guid.Empty).Select(x => x.CostCenterId).Distinct().ToList();

            var akun = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => idAkun.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.AccountCode, ct);

            var unit = await _db.Set<MstCostCenter>()
                .AsNoTracking()
                .Where(x => idUnit.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => string.IsNullOrWhiteSpace(x.CostCenterName) ? x.CostCenterCode : x.CostCenterName, ct);

            return kunci
                .Select(k => new
                {
                    Kode = akun.TryGetValue(k.AccountId, out var kode) ? kode : "akun tidak dikenal",
                    Unit = k.CostCenterId == Guid.Empty
                        ? "tanpa unit"
                        : unit.TryGetValue(k.CostCenterId, out var nama) ? nama : "unit tidak dikenal"
                })
                .OrderBy(x => x.Kode, StringComparer.Ordinal)
                .ThenBy(x => x.Unit, StringComparer.Ordinal)
                .Select(x => $"{x.Kode} · {x.Unit}")
                .ToList();
        }
    }
}

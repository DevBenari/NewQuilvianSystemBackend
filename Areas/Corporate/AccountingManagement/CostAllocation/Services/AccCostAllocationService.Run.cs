using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.JournalType.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.JournalType.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Repositories;
using System.Globalization;
using System.Text.RegularExpressions;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Services
{
    public partial class AccCostAllocationService
    {
        private const string KodeJenisAlokasi = "JA";

        private const string KodeJenisTutupTahun = "JT";

        private const int PanjangAlasanMaksimum = 500;

        private const string PesanRunTidakDitemukan = "Alokasi biaya tidak ditemukan.";

        private static readonly Regex BentukKodePeriode = new(@"^\d{4}-(0[1-9]|1[0-2])$", RegexOptions.Compiled);

        private static readonly string[] NamaBulan =
        {
            "Januari", "Februari", "Maret", "April", "Mei", "Juni",
            "Juli", "Agustus", "September", "Oktober", "November", "Desember"
        };

        private static readonly TimeSpan ZonaWib = TimeSpan.FromHours(7);

        public sealed record UnitUsang(Guid CostCenterId, string Kode, string Nama, decimal? Tersimpan, decimal Terkini);

        public sealed record KeadaanAlokasiPeriode(
            CostAllocationPeriodState Keadaan,
            Guid? RunId,
            Guid? JournalId,
            string? JournalNumber,
            CostAllocationRunStatus? Status,
            List<UnitUsang> Usang,
            int JumlahAturanAktif);

        private sealed record InfoRun(
            AccCostAllocationRun Run,
            AccJournal? Ja,
            AccJournal? Pembalik,
            CostAllocationRunStatus Status);

        private sealed class SusunanAlokasi
        {
            public List<CostAllocationSimulationRuleResponse> Aturan { get; } = new();

            public List<CostAllocationUnclassifiedUnitResponse> BelumDiklasifikasi { get; } = new();

            public List<CostAllocationSimulationRuleResponse> Dihitung
                => Aturan.Where(x => x.IsValid && !x.IsSkipped).ToList();

            public List<CostAllocationSimulationRuleResponse> TidakSah
                => Aturan.Where(x => !x.IsValid).ToList();
        }

        public async Task<AccountingServiceResult<CostAllocationSimulationResponse>> GetSimulationAsync(
            Guid legalEntityId,
            string? periodCode,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<CostAllocationSimulationResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (legalEntityId == Guid.Empty)
                return Gagal<CostAllocationSimulationResponse>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            var (gagalPeriode, periode) = await CariPeriodeAsync<CostAllocationSimulationResponse>(legalEntityId, periodCode, ct);
            if (gagalPeriode is not null) return gagalPeriode;

            var keadaan = await KeadaanAlokasiPeriodeAsync(_db, legalEntityId, periode!, ct);
            var susunan = await SusunAlokasiAsync(legalEntityId, periode!, ct);
            var alasan = await AlasanTidakDapatDibuatAsync(legalEntityId, periode!, keadaan, susunan, ct);

            var hasil = new CostAllocationSimulationResponse
            {
                LegalEntityId = legalEntityId,
                PeriodCode = periode!.PeriodCode,
                PeriodName = NamaPeriode(periode),
                PeriodStatus = periode.PeriodStatus,
                PeriodStatusName = NamaStatusPeriode(periode.PeriodStatus),
                PeriodStartDate = periode.StartDate,
                PeriodEndDate = periode.EndDate,
                PeriodState = keadaan.Keadaan,
                PeriodStateName = NamaKeadaan(keadaan.Keadaan),
                CurrentRunId = keadaan.RunId,
                CurrentJournalId = keadaan.JournalId,
                CurrentJournalNumber = keadaan.JournalNumber,
                CurrentRunStatus = keadaan.Status,
                CurrentRunStatusName = keadaan.Status is { } s ? NamaStatusRun(s) : null,
                StaleUnits = keadaan.Usang
                    .Select(x => new CostAllocationStaleUnitResponse
                    {
                        CostCenterId = x.CostCenterId,
                        CostCenterCode = x.Kode,
                        CostCenterName = x.Nama,
                        StoredPoolAmount = x.Tersimpan,
                        CurrentPoolAmount = x.Terkini
                    })
                    .ToList(),
                CanGenerate = alasan.Count == 0,
                CannotGenerateReasons = alasan.Select(x => x.Pesan).ToList(),
                Rules = susunan.Aturan,
                UnclassifiedUnits = susunan.BelumDiklasifikasi,
                RuleCount = susunan.Dihitung.Count,
                SkippedRuleCount = susunan.Aturan.Count(x => x.IsValid && x.IsSkipped),
                InvalidRuleCount = susunan.TidakSah.Count,
                TotalAllocatedAmount = susunan.Dihitung.Sum(x => x.PoolAmount)
            };

            return AccountingServiceResult<CostAllocationSimulationResponse>.Ok(
                hasil, $"Simulasi alokasi biaya {NamaPeriode(periode)} berhasil dihitung.");
        }

        public async Task<(AccountingServiceResult<CostAllocationRunDetailResponse> Hasil, string? PesanLog)> GenerateAsync(
            GenerateCostAllocationRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<CostAllocationRunDetailResponse>(_db, ct);
            if (penjaga is not null) return (penjaga, null);

            if (request.LegalEntityId == Guid.Empty)
                return (Gagal<CostAllocationRunDetailResponse>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib), null);

            var (gagalPeriode, periode) = await CariPeriodeAsync<CostAllocationRunDetailResponse>(
                request.LegalEntityId, request.PeriodCode, ct);
            if (gagalPeriode is not null) return (gagalPeriode, null);

            await using var transaksi = await _db.Database.BeginTransactionAsync(ct);

            if (_db.Database.IsNpgsql())
            {
                await _db.Database.ExecuteSqlRawAsync(
                    "SELECT pg_advisory_xact_lock(hashtext({0}));",
                    [$"ACC_ALOKASI_{request.LegalEntityId:N}_{periode!.Id:N}"],
                    ct);
            }

            var keadaan = await KeadaanAlokasiPeriodeAsync(_db, request.LegalEntityId, periode!, ct);
            var susunan = await SusunAlokasiAsync(request.LegalEntityId, periode!, ct);
            var alasan = await AlasanTidakDapatDibuatAsync(request.LegalEntityId, periode!, keadaan, susunan, ct);

            if (alasan.Count > 0)
            {
                await transaksi.RollbackAsync(ct);
                return (Gagal<CostAllocationRunDetailResponse>(alasan[0].Kode, alasan[0].Pesan), null);
            }

            var akunAlokasi = (await IdAkunAlokasiAsync(_db, request.LegalEntityId, ct))!.Value;
            var jenis = (await AccJournalTypeService.CariMenurutKodeAsync(_db, KodeJenisAlokasi, ct))!;
            var dihitung = susunan.Dihitung;

            var baris = new List<CreateJournalLineRequest>();
            var jejak = new List<AccCostAllocationRunLine>();
            var nomorBaris = 1;
            var urutan = 1;

            foreach (var aturan in dihitung)
            {
                baris.Add(new CreateJournalLineRequest
                {
                    LineNumber = nomorBaris++,
                    AccountId = akunAlokasi.Keluar,
                    CostCenterId = aturan.SourceCostCenterId,
                    Description = Potong(
                        $"Alokasi biaya {aturan.SourceCostCenterCode} {aturan.SourceCostCenterName} ke {aturan.Targets.Count} pusat laba"),
                    DebitAmount = 0m,
                    CreditAmount = aturan.PoolAmount
                });

                foreach (var tujuan in aturan.Targets)
                {
                    baris.Add(new CreateJournalLineRequest
                    {
                        LineNumber = nomorBaris++,
                        AccountId = akunAlokasi.Masuk,
                        CostCenterId = tujuan.TargetCostCenterId,
                        Description = Potong(
                            $"Alokasi dari {aturan.SourceCostCenterCode} {aturan.SourceCostCenterName} — "
                            + $"{Angka(tujuan.BasisValue)}/{Angka(aturan.TotalBasisValue)} {aturan.BasisUnitName}"),
                        DebitAmount = tujuan.Amount,
                        CreditAmount = 0m
                    });

                    jejak.Add(new AccCostAllocationRunLine
                    {
                        Id = Guid.NewGuid(),
                        RuleId = aturan.RuleId,
                        SourceCostCenterId = aturan.SourceCostCenterId,
                        BasisUnitName = aturan.BasisUnitName,
                        PoolAmount = aturan.PoolAmount,
                        TotalBasisValue = aturan.TotalBasisValue,
                        TargetCostCenterId = tujuan.TargetCostCenterId,
                        BasisValue = tujuan.BasisValue,
                        Proportion = tujuan.Proportion,
                        Amount = tujuan.Amount,
                        LineOrder = urutan++,
                        CreateBy = actorUserId,
                        CreateDateTime = DateTime.UtcNow
                    });
                }
            }

            var namaPeriode = NamaPeriode(periode!);

            var permintaan = new CreateJournalRequest
            {
                LegalEntityId = request.LegalEntityId,
                JournalTypeId = jenis.Id,
                DocumentDate = DateTime.UtcNow.Add(ZonaWib).Date,
                AccountingDate = periode!.EndDate.Date,
                Description = Potong($"Alokasi biaya {namaPeriode} — {dihitung.Count} unit penunjang"),
                Lines = baris
            };

            try
            {
                var dibuat = await _journal.CreateAsync(permintaan, actorUserId, null, ct);

                if (!dibuat.Success || dibuat.Data is null)
                {
                    await transaksi.RollbackAsync(ct);
                    _db.ChangeTracker.Clear();
                    return (Gagal<CostAllocationRunDetailResponse>(dibuat.StatusCode, dibuat.Message), null);
                }

                var diajukan = await _journal.SubmitAsync(dibuat.Data.Id, actorUserId, null, ct);

                if (!diajukan.Success)
                {
                    await transaksi.RollbackAsync(ct);
                    _db.ChangeTracker.Clear();
                    return (Gagal<CostAllocationRunDetailResponse>(diajukan.StatusCode, diajukan.Message), null);
                }

                var run = new AccCostAllocationRun
                {
                    Id = Guid.NewGuid(),
                    LegalEntityId = request.LegalEntityId,
                    AccountingPeriodId = periode.Id,
                    JournalId = dibuat.Data.Id,
                    RuleCount = dihitung.Count,
                    TotalAmount = dihitung.Sum(x => x.PoolAmount),
                    CreateBy = actorUserId,
                    CreateDateTime = DateTime.UtcNow
                };

                foreach (var j in jejak)
                {
                    j.RunId = run.Id;
                    run.Lines.Add(j);
                }

                _db.Set<AccCostAllocationRun>().Add(run);
                await _db.SaveChangesAsync(ct);
                await transaksi.CommitAsync(ct);

                var rincian = await SusunRincianRunAsync(run.Id, ct);
                var nomor = dibuat.Data.JournalNumber;

                return (
                    AccountingServiceResult<CostAllocationRunDetailResponse>.Ok(
                        rincian!,
                        $"Jurnal alokasi {nomor} dibuat untuk periode {namaPeriode} dan menunggu persetujuan.",
                        StatusCodes.Status201Created),
                    $"Jurnal alokasi {nomor} dibuat untuk periode {namaPeriode}: {dihitung.Count} aturan, {baris.Count} baris.");
            }
            catch
            {
                await transaksi.RollbackAsync(ct);
                _db.ChangeTracker.Clear();
                throw;
            }
        }

        public async Task<AccountingServiceResult<List<CostAllocationRunListItemResponse>>> GetRunsAsync(
            Guid legalEntityId,
            int? fiscalYear,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<List<CostAllocationRunListItemResponse>>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (legalEntityId == Guid.Empty)
                return Gagal<List<CostAllocationRunListItemResponse>>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            var idRun = await _db.Set<AccCostAllocationRun>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.LegalEntityId == legalEntityId
                            && (fiscalYear == null || _db.Set<AccAccountingPeriod>()
                                .Any(p => p.Id == x.AccountingPeriodId && p.FiscalYear == fiscalYear)))
                .Select(x => x.Id)
                .ToListAsync(ct);

            var info = await MuatInfoRunAsync(_db, idRun, ct);
            var daftar = await SusunDaftarRunAsync(info, ct);

            var urut = daftar
                .OrderByDescending(x => x.PeriodCode, StringComparer.Ordinal)
                .ThenByDescending(x => x.CreatedAt)
                .ToList();

            return AccountingServiceResult<List<CostAllocationRunListItemResponse>>.Ok(
                urut, "Riwayat alokasi biaya berhasil diambil.");
        }

        public async Task<AccountingServiceResult<CostAllocationRunDetailResponse>> GetRunAsync(
            Guid id,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<CostAllocationRunDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var rincian = await SusunRincianRunAsync(id, ct);

            return rincian is null
                ? Gagal<CostAllocationRunDetailResponse>(StatusCodes.Status404NotFound, PesanRunTidakDitemukan)
                : AccountingServiceResult<CostAllocationRunDetailResponse>.Ok(rincian, "Rincian alokasi biaya berhasil diambil.");
        }

        public async Task<(AccountingServiceResult<CostAllocationRunDetailResponse> Hasil, string? PesanLog)> ReallocateAsync(
            Guid id,
            ReallocateCostAllocationRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<CostAllocationRunDetailResponse>(_db, ct);
            if (penjaga is not null) return (penjaga, null);

            var alasan = request.Reason?.Trim() ?? string.Empty;

            if (alasan.Length == 0 || alasan.Length > PanjangAlasanMaksimum)
                return (Gagal<CostAllocationRunDetailResponse>(StatusCodes.Status400BadRequest, "Alasan alokasi ulang wajib diisi."), null);

            var info = (await MuatInfoRunAsync(_db, new[] { id }, ct)).FirstOrDefault();

            if (info is null)
                return (Gagal<CostAllocationRunDetailResponse>(StatusCodes.Status404NotFound, PesanRunTidakDitemukan), null);

            var nomorJa = info.Ja?.JournalNumber ?? string.Empty;

            var tolak = info.Status switch
            {
                CostAllocationRunStatus.Effective => null,
                CostAllocationRunStatus.PendingApproval or CostAllocationRunStatus.Approved =>
                    $"Jurnal alokasi {nomorJa} belum disahkan. Tolak jurnal itu di layar Jurnal bila perlu dikoreksi, "
                    + "lalu buat jurnal alokasi baru.",
                CostAllocationRunStatus.ReversalInProgress =>
                    $"Jurnal alokasi {nomorJa} sedang dibalik dengan {info.Pembalik?.JournalNumber} "
                    + $"({NamaStatusJurnal(info.Pembalik?.JournalStatus)}).",
                _ => "Alokasi ini sudah tidak berlaku."
            };

            if (tolak is not null)
                return (Gagal<CostAllocationRunDetailResponse>(StatusCodes.Status409Conflict, tolak), null);

            var dibalik = await _journal.ReverseAsync(
                info.Run.JournalId,
                new ReverseJournalRequest
                {
                    CorrectionType = JournalCorrectionType.FullReversal,
                    Reason = Potong($"Alokasi ulang: {alasan}"),
                    AccountingDate = null
                },
                actorUserId,
                null,
                ct);

            if (!dibalik.Success)
                return (Gagal<CostAllocationRunDetailResponse>(dibalik.StatusCode, dibalik.Message), null);

            var rincian = await SusunRincianRunAsync(id, ct);
            var nomorJb = dibalik.Data?.JournalNumber ?? string.Empty;
            var namaPeriode = rincian?.PeriodName ?? string.Empty;

            return (
                AccountingServiceResult<CostAllocationRunDetailResponse>.Ok(
                    rincian!,
                    $"Jurnal alokasi {nomorJa} dibalik dengan {nomorJb} dan menunggu persetujuan. "
                    + "Sesudah pembalik disahkan, buat jurnal alokasi baru."),
                $"Alokasi ulang {namaPeriode}: jurnal alokasi {nomorJa} dibalik dengan {nomorJb}. Alasan: {alasan}.");
        }

        public static async Task<Dictionary<Guid, decimal>> HitungKolamAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            AccAccountingPeriod periode,
            IReadOnlyCollection<Guid>? idUnit,
            CancellationToken ct = default)
        {
            var akunAlokasi = await IdAkunAlokasiAsync(db, legalEntityId, ct);

            var idTutupTahun = await db.Set<AccJournalType>()
                .AsNoTracking()
                .Where(x => x.JournalTypeCode == KodeJenisTutupTahun)
                .Select(x => x.Id)
                .ToListAsync(ct);

            var awal = periode.StartDate.Date;
            var akhir = periode.EndDate.Date;

            var q = from l in db.Set<AccJournalLine>()
                    join j in db.Set<AccJournal>() on l.JournalId equals j.Id
                    join a in db.Set<AccChartOfAccount>() on l.AccountId equals a.Id
                    where !l.IsDelete
                          && !j.IsDelete
                          && j.LegalEntityId == legalEntityId
                          && j.JournalStatus == JournalStatus.Posted
                          && j.AccountingDate >= awal
                          && j.AccountingDate <= akhir
                          && a.AccountType == AccountType.Expense
                          && l.CostCenterId != null
                          && !idTutupTahun.Contains(j.JournalTypeId)
                          && !(j.ReversalOfJournalId != null
                               && db.Set<AccJournal>().Any(r => r.Id == j.ReversalOfJournalId
                                                                && idTutupTahun.Contains(r.JournalTypeId)))
                    select l;

            if (akunAlokasi is { } alokasi)
                q = q.Where(l => l.AccountId != alokasi.Keluar && l.AccountId != alokasi.Masuk);

            if (idUnit is not null)
            {
                var daftar = idUnit.Distinct().ToList();
                q = q.Where(l => daftar.Contains(l.CostCenterId!.Value));
            }

            var jumlah = await q
                .GroupBy(l => l.CostCenterId!.Value)
                .Select(g => new { g.Key, Nilai = g.Sum(x => x.DebitAmount - x.CreditAmount) })
                .ToListAsync(ct);

            return jumlah.ToDictionary(x => x.Key, x => decimal.Round(x.Nilai, 2, MidpointRounding.AwayFromZero));
        }

        public static async Task<KeadaanAlokasiPeriode> KeadaanAlokasiPeriodeAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            AccAccountingPeriod periode,
            CancellationToken ct = default)
        {
            var aturanAktif = await db.Set<AccCostAllocationRule>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.IsActive && x.LegalEntityId == legalEntityId)
                .Select(x => x.SourceCostCenterId)
                .ToListAsync(ct);

            var idRun = await db.Set<AccCostAllocationRun>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId && x.AccountingPeriodId == periode.Id)
                .Select(x => x.Id)
                .ToListAsync(ct);

            var hidup = (await MuatInfoRunAsync(db, idRun, ct))
                .Where(x => Hidup(x.Status))
                .OrderByDescending(x => x.Run.CreateDateTime)
                .FirstOrDefault();

            if (hidup is null)
            {
                return new KeadaanAlokasiPeriode(
                    CostAllocationPeriodState.NotRun, null, null, null, null, new List<UnitUsang>(), aturanAktif.Count);
            }

            var usang = new List<UnitUsang>();
            var keadaan = hidup.Status switch
            {
                CostAllocationRunStatus.PendingApproval or CostAllocationRunStatus.Approved => CostAllocationPeriodState.InProgress,
                CostAllocationRunStatus.ReversalInProgress => CostAllocationPeriodState.ReversalInProgress,
                _ => CostAllocationPeriodState.Effective
            };

            if (keadaan == CostAllocationPeriodState.Effective)
            {
                var tersimpan = await db.Set<AccCostAllocationRunLine>()
                    .AsNoTracking()
                    .Where(x => !x.IsDelete && x.RunId == hidup.Run.Id)
                    .GroupBy(x => x.SourceCostCenterId)
                    .Select(g => new { g.Key, Kolam = g.Max(x => x.PoolAmount) })
                    .ToDictionaryAsync(x => x.Key, x => x.Kolam, ct);

                var semuaSumber = tersimpan.Keys.Concat(aturanAktif).Distinct().ToList();
                var terkini = await HitungKolamAsync(db, legalEntityId, periode, semuaSumber, ct);

                var berubah = new List<(Guid Id, decimal? Simpan, decimal Kini)>();

                foreach (var (sumber, kolam) in tersimpan)
                {
                    var kini = terkini.GetValueOrDefault(sumber);
                    if (kini != kolam) berubah.Add((sumber, kolam, kini));
                }

                foreach (var sumber in aturanAktif.Distinct().Where(x => !tersimpan.ContainsKey(x)))
                {
                    var kini = terkini.GetValueOrDefault(sumber);
                    if (kini > 0m) berubah.Add((sumber, null, kini));
                }

                if (berubah.Count > 0)
                {
                    var idBerubah = berubah.Select(x => x.Id).ToList();
                    var nama = await db.Set<MstCostCenter>()
                        .AsNoTracking()
                        .Where(x => idBerubah.Contains(x.Id))
                        .ToDictionaryAsync(x => x.Id, x => (x.CostCenterCode, x.CostCenterName), ct);

                    usang = berubah
                        .Select(x => new UnitUsang(
                            x.Id,
                            nama.TryGetValue(x.Id, out var n) ? n.CostCenterCode : x.Id.ToString(),
                            nama.TryGetValue(x.Id, out var m) ? m.CostCenterName : string.Empty,
                            x.Simpan,
                            x.Kini))
                        .OrderBy(x => x.Kode, StringComparer.Ordinal)
                        .ToList();

                    keadaan = CostAllocationPeriodState.Stale;
                }
            }

            return new KeadaanAlokasiPeriode(
                keadaan,
                hidup.Run.Id,
                hidup.Run.JournalId,
                hidup.Ja?.JournalNumber,
                hidup.Status,
                usang,
                aturanAktif.Count);
        }

        public static string NamaKeadaan(CostAllocationPeriodState keadaan) => keadaan switch
        {
            CostAllocationPeriodState.NotRun => "Belum dijalankan",
            CostAllocationPeriodState.InProgress => "Menunggu pengesahan",
            CostAllocationPeriodState.Effective => "Berlaku",
            CostAllocationPeriodState.Stale => "Usang",
            CostAllocationPeriodState.ReversalInProgress => "Pembalikan diproses",
            _ => keadaan.ToString()
        };

        public static string NamaStatusRun(CostAllocationRunStatus status) => status switch
        {
            CostAllocationRunStatus.PendingApproval => "Diajukan",
            CostAllocationRunStatus.Approved => "Disetujui",
            CostAllocationRunStatus.Effective => "Berlaku",
            CostAllocationRunStatus.ReversalInProgress => "Pembalikan Diproses",
            CostAllocationRunStatus.Superseded => "Digantikan",
            CostAllocationRunStatus.Rejected => "Ditolak",
            CostAllocationRunStatus.Deleted => "Dihapus",
            _ => status.ToString()
        };

        public static string FormatRupiah(decimal nilai)
            => $"Rp {nilai.ToString("#,##0.##", BudayaIndonesia)}";

        private static bool Hidup(CostAllocationRunStatus status)
            => status is CostAllocationRunStatus.PendingApproval
                or CostAllocationRunStatus.Approved
                or CostAllocationRunStatus.Effective
                or CostAllocationRunStatus.ReversalInProgress;

        private static CostAllocationRunStatus TurunkanStatus(AccJournal? ja, AccJournal? pembalik)
        {
            if (ja is null || ja.IsDelete) return CostAllocationRunStatus.Deleted;

            if (ja.JournalStatus == JournalStatus.Rejected) return CostAllocationRunStatus.Rejected;
            if (ja.JournalStatus == JournalStatus.Approved) return CostAllocationRunStatus.Approved;
            if (ja.JournalStatus != JournalStatus.Posted) return CostAllocationRunStatus.PendingApproval;
            if (pembalik is null) return CostAllocationRunStatus.Effective;

            return pembalik.JournalStatus == JournalStatus.Posted
                ? CostAllocationRunStatus.Superseded
                : CostAllocationRunStatus.ReversalInProgress;
        }

        private static async Task<List<InfoRun>> MuatInfoRunAsync(
            ApplicationDbContext db,
            IEnumerable<Guid> idRun,
            CancellationToken ct)
        {
            var daftar = idRun.Distinct().ToList();
            if (daftar.Count == 0) return new List<InfoRun>();

            var run = await db.Set<AccCostAllocationRun>()
                .AsNoTracking()
                .Where(x => daftar.Contains(x.Id) && !x.IsDelete)
                .ToListAsync(ct);

            var idJurnal = run.Select(x => x.JournalId).Distinct().ToList();

            var jurnal = await db.Set<AccJournal>()
                .AsNoTracking()
                .Where(x => idJurnal.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, ct);

            var pembalik = (await db.Set<AccJournal>()
                    .AsNoTracking()
                    .Where(x => !x.IsDelete
                                && x.ReversalOfJournalId != null
                                && idJurnal.Contains(x.ReversalOfJournalId.Value))
                    .ToListAsync(ct))
                .GroupBy(x => x.ReversalOfJournalId!.Value)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.CreateDateTime).First());

            return run
                .Select(x =>
                {
                    var ja = jurnal.GetValueOrDefault(x.JournalId);
                    var balik = pembalik.GetValueOrDefault(x.JournalId);
                    return new InfoRun(x, ja, balik, TurunkanStatus(ja, balik));
                })
                .ToList();
        }

        private async Task<List<CostAllocationRunListItemResponse>> SusunDaftarRunAsync(
            List<InfoRun> info,
            CancellationToken ct)
        {
            if (info.Count == 0) return new List<CostAllocationRunListItemResponse>();

            var idPeriode = info.Select(x => x.Run.AccountingPeriodId).Distinct().ToList();

            var periode = await _db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .Where(x => idPeriode.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, ct);

            var namaAktor = await AmbilNamaAktorAsync(info.Select(x => (Guid?)x.Run.CreateBy), ct);

            return info
                .Select(x =>
                {
                    var item = new CostAllocationRunListItemResponse();
                    IsiKepalaRun(item, x, periode.GetValueOrDefault(x.Run.AccountingPeriodId), namaAktor);
                    return item;
                })
                .ToList();
        }

        private static void IsiKepalaRun(
            CostAllocationRunListItemResponse item,
            InfoRun info,
            AccAccountingPeriod? periode,
            IReadOnlyDictionary<Guid, string?> namaAktor)
        {
            item.Id = info.Run.Id;
            item.LegalEntityId = info.Run.LegalEntityId;
            item.AccountingPeriodId = info.Run.AccountingPeriodId;
            item.PeriodCode = periode?.PeriodCode ?? string.Empty;
            item.PeriodName = periode is null ? string.Empty : NamaPeriode(periode);
            item.JournalId = info.Run.JournalId;
            item.JournalNumber = info.Ja?.JournalNumber ?? string.Empty;
            item.JournalStatus = info.Ja?.JournalStatus ?? JournalStatus.Draft;
            item.JournalStatusName = NamaStatusJurnal(info.Ja?.JournalStatus);
            item.RunStatus = info.Status;
            item.RunStatusName = NamaStatusRun(info.Status);
            item.IsLiving = Hidup(info.Status);
            item.RuleCount = info.Run.RuleCount;
            item.TotalAmount = info.Run.TotalAmount;
            item.ReversalJournalId = info.Pembalik?.Id;
            item.ReversalJournalNumber = info.Pembalik?.JournalNumber;
            item.ReversalJournalStatusName = info.Pembalik is null ? null : NamaStatusJurnal(info.Pembalik.JournalStatus);
            item.CreatedAt = info.Run.CreateDateTime;
            item.CreatedByName = namaAktor.GetValueOrDefault(info.Run.CreateBy);
            item.CanReallocate = info.Status == CostAllocationRunStatus.Effective;
        }

        private async Task<CostAllocationRunDetailResponse?> SusunRincianRunAsync(Guid id, CancellationToken ct)
        {
            var info = (await MuatInfoRunAsync(_db, new[] { id }, ct)).FirstOrDefault();
            if (info is null) return null;

            var periode = await _db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == info.Run.AccountingPeriodId, ct);

            var namaAktor = await AmbilNamaAktorAsync(new Guid?[] { info.Run.CreateBy }, ct);

            var baris = await _db.Set<AccCostAllocationRunLine>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.RunId == id)
                .OrderBy(x => x.LineOrder)
                .ToListAsync(ct);

            var unit = await MuatUnitAsync(
                baris.Select(x => x.SourceCostCenterId).Concat(baris.Select(x => x.TargetCostCenterId)), ct);

            var rincian = new CostAllocationRunDetailResponse();
            IsiKepalaRun(rincian, info, periode, namaAktor);

            rincian.Lines = baris
                .Select(x => new CostAllocationRunLineResponse
                {
                    RuleId = x.RuleId,
                    SourceCostCenterCode = unit.GetValueOrDefault(x.SourceCostCenterId)?.Kode ?? string.Empty,
                    SourceCostCenterName = unit.GetValueOrDefault(x.SourceCostCenterId)?.Nama ?? string.Empty,
                    BasisUnitName = x.BasisUnitName,
                    PoolAmount = x.PoolAmount,
                    TotalBasisValue = x.TotalBasisValue,
                    TargetCostCenterCode = unit.GetValueOrDefault(x.TargetCostCenterId)?.Kode ?? string.Empty,
                    TargetCostCenterName = unit.GetValueOrDefault(x.TargetCostCenterId)?.Nama ?? string.Empty,
                    BasisValue = x.BasisValue,
                    Proportion = x.Proportion,
                    Amount = x.Amount,
                    LineOrder = x.LineOrder
                })
                .ToList();

            return rincian;
        }

        private async Task<SusunanAlokasi> SusunAlokasiAsync(
            Guid legalEntityId,
            AccAccountingPeriod periode,
            CancellationToken ct)
        {
            var susunan = new SusunanAlokasi();

            var aturan = await _db.Set<AccCostAllocationRule>()
                .AsNoTracking()
                .Include(x => x.Targets.Where(t => !t.IsDelete))
                .Where(x => !x.IsDelete && x.IsActive && x.LegalEntityId == legalEntityId)
                .ToListAsync(ct);

            var unit = await MuatUnitAsync(
                aturan.Select(x => x.SourceCostCenterId).Concat(aturan.SelectMany(x => x.Targets.Select(t => t.TargetCostCenterId))),
                ct);
            var klasifikasi = await KlasifikasiAsync(_db, legalEntityId, ct);
            var kolam = await HitungKolamAsync(_db, legalEntityId, periode, null, ct);
            var namaPeriode = NamaPeriode(periode);

            foreach (var a in aturan.OrderBy(x => KodeUnit(x.SourceCostCenterId, unit), StringComparer.Ordinal))
            {
                var sumber = unit.GetValueOrDefault(a.SourceCostCenterId);
                var total = a.Targets.Sum(x => x.BasisValue);
                var alasan = new List<string>();

                var alasanSumber = AlasanSumberTidakSah(a.SourceCostCenterId, unit, klasifikasi);
                if (alasanSumber is not null) alasan.Add(alasanSumber);

                alasan.AddRange(a.Targets
                    .OrderBy(t => KodeUnit(t.TargetCostCenterId, unit), StringComparer.Ordinal)
                    .Select(t => AlasanTujuanTidakSah(t.TargetCostCenterId, unit, klasifikasi))
                    .Where(x => x is not null)
                    .Select(x => x!));

                var nilaiKolam = kolam.GetValueOrDefault(a.SourceCostCenterId);

                var baris = new CostAllocationSimulationRuleResponse
                {
                    RuleId = a.Id,
                    SourceCostCenterId = a.SourceCostCenterId,
                    SourceCostCenterCode = sumber?.Kode ?? string.Empty,
                    SourceCostCenterName = sumber?.Nama ?? string.Empty,
                    BasisUnitName = a.BasisUnitName,
                    PoolAmount = nilaiKolam,
                    TotalBasisValue = total,
                    IsValid = alasan.Count == 0,
                    InvalidReason = alasan.Count == 0 ? null : string.Join(" ", alasan)
                };

                if (baris.IsValid && nilaiKolam <= 0m)
                {
                    baris.IsSkipped = true;
                    baris.SkipReason =
                        $"Kolam biaya {Sebut(sumber!)} {namaPeriode} {FormatRupiah(nilaiKolam)} — tidak ada yang dialokasikan.";
                }

                var hitung = baris.IsValid && !baris.IsSkipped && total > 0m;

                baris.Targets = a.Targets
                    .Select(t =>
                    {
                        var info = unit.GetValueOrDefault(t.TargetCostCenterId);
                        var porsi = total > 0m ? t.BasisValue / total : 0m;
                        return new CostAllocationSimulationTargetResponse
                        {
                            TargetCostCenterId = t.TargetCostCenterId,
                            TargetCostCenterCode = info?.Kode ?? string.Empty,
                            TargetCostCenterName = info?.Nama ?? string.Empty,
                            BasisValue = t.BasisValue,
                            Proportion = porsi,
                            Amount = hitung ? decimal.Round(nilaiKolam * porsi, 2, MidpointRounding.AwayFromZero) : 0m
                        };
                    })
                    .OrderBy(x => x.TargetCostCenterCode, StringComparer.Ordinal)
                    .ToList();

                if (hitung && baris.Targets.Count > 0)
                {
                    var selisih = nilaiKolam - baris.Targets.Sum(x => x.Amount);

                    if (selisih != 0m)
                    {
                        var terbesar = baris.Targets
                            .OrderByDescending(x => x.Proportion)
                            .ThenBy(x => x.TargetCostCenterCode, StringComparer.Ordinal)
                            .First();
                        terbesar.Amount += selisih;
                    }
                }

                foreach (var t in baris.Targets)
                    t.Proportion = decimal.Round(t.Proportion, 10, MidpointRounding.AwayFromZero);

                susunan.Aturan.Add(baris);
            }

            var unitBadanHukum = await _db.Set<MstCostCenter>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId)
                .Select(x => new { x.Id, x.CostCenterCode, x.CostCenterName })
                .ToListAsync(ct);

            susunan.BelumDiklasifikasi.AddRange(unitBadanHukum
                .Where(x => !klasifikasi.ContainsKey(x.Id) && kolam.GetValueOrDefault(x.Id) != 0m)
                .OrderBy(x => x.CostCenterCode, StringComparer.Ordinal)
                .Select(x => new CostAllocationUnclassifiedUnitResponse
                {
                    CostCenterId = x.Id,
                    CostCenterCode = x.CostCenterCode,
                    CostCenterName = x.CostCenterName,
                    ExpenseAmount = kolam.GetValueOrDefault(x.Id)
                }));

            return susunan;
        }

        private async Task<List<(int Kode, string Pesan)>> AlasanTidakDapatDibuatAsync(
            Guid legalEntityId,
            AccAccountingPeriod periode,
            KeadaanAlokasiPeriode keadaan,
            SusunanAlokasi susunan,
            CancellationToken ct)
        {
            var alasan = new List<(int Kode, string Pesan)>();
            var namaPeriode = NamaPeriode(periode);

            if (periode.PeriodStatus is not (AccountingPeriodStatus.Open or AccountingPeriodStatus.SoftClosed))
            {
                var keadaanPeriode = periode.PeriodStatus == AccountingPeriodStatus.PendingClosingApproval
                    ? "sedang menunggu persetujuan penutupan"
                    : "sudah ditutup permanen";

                alasan.Add((StatusCodes.Status409Conflict,
                    $"Periode {namaPeriode} {keadaanPeriode}. Jurnal alokasi tidak dapat dibuat."));
            }

            var akunAlokasi = await IdAkunAlokasiAsync(_db, legalEntityId, ct);

            if (akunAlokasi is not { } alokasi)
            {
                alasan.Add((StatusCodes.Status409Conflict,
                    "Akun alokasi badan hukum ini belum diatur. Tetapkan di Alokasi Biaya → Akun Alokasi."));
            }
            else
            {
                var sah = await _db.Set<AccChartOfAccount>()
                    .AsNoTracking()
                    .CountAsync(x => (x.Id == alokasi.Keluar || x.Id == alokasi.Masuk)
                                     && !x.IsDelete
                                     && x.LegalEntityId == legalEntityId
                                     && x.AccountType == AccountType.Expense
                                     && x.IsPostable
                                     && x.IsActive
                                     && !x.IsControlAccount, ct);

                if (sah != 2)
                {
                    alasan.Add((StatusCodes.Status409Conflict,
                        "Akun alokasi harus akun Beban yang aktif dan menerima transaksi."));
                }
            }

            if (await AccJournalTypeService.CariMenurutKodeAsync(_db, KodeJenisAlokasi, ct) is null)
            {
                alasan.Add((StatusCodes.Status422UnprocessableEntity,
                    "Jenis jurnal JA belum ada pada master jenis jurnal. Jalankan pengisian data master jenis jurnal lebih dahulu."));
            }

            if (keadaan.RunId.HasValue && keadaan.Status is { } status)
            {
                alasan.Add((StatusCodes.Status409Conflict,
                    $"Periode {namaPeriode} sudah punya jurnal alokasi {keadaan.JournalNumber} ({NamaStatusRun(status)}). "
                    + "Gunakan Alokasi Ulang untuk mengoreksinya."));
            }

            var tidakSah = susunan.TidakSah;

            if (tidakSah.Count > 0)
            {
                var daftar = string.Join("; ", tidakSah.Select(x => $"{x.SourceCostCenterCode}: {x.InvalidReason}"));
                alasan.Add((StatusCodes.Status422UnprocessableEntity,
                    $"Aturan alokasi tidak sah: {daftar}. Perbaiki aturannya lebih dahulu."));
            }
            else if (susunan.Dihitung.Count == 0)
            {
                alasan.Add((StatusCodes.Status422UnprocessableEntity,
                    $"Tidak ada biaya unit penunjang yang dapat dialokasikan pada periode {namaPeriode}."));
            }

            return alasan;
        }

        private async Task<(AccountingServiceResult<T>? Gagal, AccAccountingPeriod? Periode)> CariPeriodeAsync<T>(
            Guid legalEntityId,
            string? periodCode,
            CancellationToken ct)
        {
            var kode = periodCode?.Trim() ?? string.Empty;

            if (!BentukKodePeriode.IsMatch(kode))
                return (Gagal<T>(StatusCodes.Status400BadRequest, "Kode periode harus berbentuk YYYY-MM."), null);

            var periode = await _db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => !x.IsDelete && x.LegalEntityId == legalEntityId && x.PeriodCode == kode, ct);

            return periode is null
                ? (Gagal<T>(StatusCodes.Status404NotFound, $"Periode akuntansi {kode} tidak ditemukan."), null)
                : (null, periode);
        }

        private static string NamaPeriode(AccAccountingPeriod periode)
            => $"{NamaBulan[periode.PeriodMonth - 1]} {periode.FiscalYear.ToString(CultureInfo.InvariantCulture)}";

        private static string NamaStatusPeriode(AccountingPeriodStatus status) => status switch
        {
            AccountingPeriodStatus.Open => "Terbuka",
            AccountingPeriodStatus.SoftClosed => "Tutup Sementara",
            AccountingPeriodStatus.Closed => "Tutup Permanen",
            AccountingPeriodStatus.PendingClosingApproval => "Menunggu Persetujuan Penutupan",
            _ => status.ToString()
        };

        private static string NamaStatusJurnal(JournalStatus? status) => status switch
        {
            JournalStatus.Draft => "Draft",
            JournalStatus.PendingApproval => "Menunggu Persetujuan",
            JournalStatus.Approved => "Disetujui",
            JournalStatus.Posted => "Disahkan",
            JournalStatus.Rejected => "Ditolak",
            _ => "-"
        };

        private static string Potong(string teks)
            => teks.Length <= PanjangAlasanMaksimum ? teks : teks[..PanjangAlasanMaksimum];
    }
}

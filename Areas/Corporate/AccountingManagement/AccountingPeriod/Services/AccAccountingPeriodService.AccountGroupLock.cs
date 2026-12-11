using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Services
{
    public partial class AccAccountingPeriodService
    {
        private const int BatasTeksKunciGrup = 500;

        private const int BatasContohJurnalKunciGrup = 5;

        private const int PagarTelusurLeluhurKunciGrup = 32;

        private sealed class AkunPohonKunciGrup
        {
            public Guid Id { get; init; }

            public Guid? ParentAccountId { get; init; }

            public Guid LegalEntityId { get; init; }

            public string AccountCode { get; init; } = string.Empty;

            public string AccountName { get; init; } = string.Empty;

            public AccountType AccountType { get; init; }

            public int AccountLevel { get; init; }

            public bool IsActive { get; init; }
        }

        public async Task<AccountingServiceResult<AccountGroupLockOverviewResponse>> GetAccountGroupLocksAsync(
            Guid periodId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<AccountGroupLockOverviewResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var periode = await MuatPeriodeKunciGrupAsync(periodId, ct);
            if (periode is null) return PeriodeKunciGrupTidakDitemukan<AccountGroupLockOverviewResponse>();

            var gambaran = await SusunGambaranKunciGrupAsync(periode, ct);

            return AccountingServiceResult<AccountGroupLockOverviewResponse>.Ok(
                gambaran,
                $"Kunci grup akun periode {NamaPeriode(periode)} berhasil diambil.");
        }

        public async Task<AccountingServiceResult<List<AccountGroupLockHistoryResponse>>> GetAccountGroupLockHistoryAsync(
            Guid periodId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<List<AccountGroupLockHistoryResponse>>(_db, ct);
            if (penjaga is not null) return penjaga;

            var periode = await MuatPeriodeKunciGrupAsync(periodId, ct);
            if (periode is null) return PeriodeKunciGrupTidakDitemukan<List<AccountGroupLockHistoryResponse>>();

            var riwayat = await _db.Set<AccAccountGroupLockHistory>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.AccountingPeriodId == periode.Id)
                .OrderByDescending(x => x.ActionAt)
                .ThenByDescending(x => x.Action)
                .ToListAsync(ct);

            var idAkun = riwayat.Select(x => x.AccountId).Distinct().ToList();

            var akun = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => idAkun.Contains(x.Id))
                .Select(x => new { x.Id, x.AccountCode, x.AccountName })
                .ToDictionaryAsync(x => x.Id, ct);

            var namaPelaku = await AmbilNamaPelakuKunciGrupAsync(riwayat.Select(x => x.ActionBy), ct);

            var hasil = riwayat
                .Select(x => new AccountGroupLockHistoryResponse
                {
                    Id = x.Id,
                    AccountId = x.AccountId,
                    AccountCode = akun.TryGetValue(x.AccountId, out var a) ? a.AccountCode : string.Empty,
                    AccountName = akun.TryGetValue(x.AccountId, out var b) ? b.AccountName : string.Empty,
                    Action = x.Action,
                    ActionName = NamaTindakanKunciGrup(x.Action),
                    ActionBy = x.ActionBy,
                    ActionByName = namaPelaku.TryGetValue(x.ActionBy, out var nama) ? nama : null,
                    ActionAt = x.ActionAt,
                    Note = x.Note
                })
                .ToList();

            return AccountingServiceResult<List<AccountGroupLockHistoryResponse>>.Ok(
                hasil,
                $"Riwayat kunci grup akun periode {NamaPeriode(periode)} berhasil diambil.");
        }

        public async Task<AccountingServiceResult<AccountGroupLockPendingJournalResponse>> GetPendingJournalsAsync(
            Guid periodId,
            Guid accountId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<AccountGroupLockPendingJournalResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var periode = await MuatPeriodeKunciGrupAsync(periodId, ct);
            if (periode is null) return PeriodeKunciGrupTidakDitemukan<AccountGroupLockPendingJournalResponse>();

            var peta = await MuatPetaAkunKunciGrupAsync(_db, periode.LegalEntityId, ct);

            var akun = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == accountId && !x.IsDelete, ct);

            if (akun is null)
            {
                return AccountingServiceResult<AccountGroupLockPendingJournalResponse>.Fail(
                    StatusCodes.Status404NotFound, "Akun tidak ditemukan.");
            }

            if (akun.LegalEntityId != periode.LegalEntityId)
            {
                return AccountingServiceResult<AccountGroupLockPendingJournalResponse>.Fail(
                    StatusCodes.Status409Conflict, PesanBukanBadanHukumPeriode(akun.AccountCode));
            }

            var anak = KelompokkanAnakKunciGrup(peta);

            if (!anak.ContainsKey(akun.Id))
            {
                return AccountingServiceResult<AccountGroupLockPendingJournalResponse>.Fail(
                    StatusCodes.Status400BadRequest, PesanBukanGrup(akun.AccountCode));
            }

            var turunan = KumpulkanTurunanKunciGrup(akun.Id, anak);

            var statusDalamProses = new List<JournalStatus>
            {
                JournalStatus.Draft,
                JournalStatus.PendingApproval,
                JournalStatus.Approved,
                JournalStatus.Rejected
            };

            var jurnal = await _db.Set<AccJournal>()
                .AsNoTracking()
                .Where(j => !j.IsDelete
                         && j.AccountingPeriodId == periode.Id
                         && statusDalamProses.Contains(j.JournalStatus)
                         && j.Lines.Any(l => !l.IsDelete && turunan.Contains(l.AccountId)))
                .Select(j => new { j.JournalNumber, j.JournalStatus, j.AccountingDate })
                .ToListAsync(ct);

            var hasil = new AccountGroupLockPendingJournalResponse
            {
                AccountId = akun.Id,
                AccountCode = akun.AccountCode,
                AccountName = akun.AccountName,
                DraftCount = jurnal.Count(x => x.JournalStatus == JournalStatus.Draft),
                PendingApprovalCount = jurnal.Count(x => x.JournalStatus == JournalStatus.PendingApproval),
                ApprovedCount = jurnal.Count(x => x.JournalStatus == JournalStatus.Approved),
                RejectedCount = jurnal.Count(x => x.JournalStatus == JournalStatus.Rejected),
                TotalCount = jurnal.Count,
                SampleJournalNumbers = jurnal
                    .OrderBy(x => x.AccountingDate)
                    .ThenBy(x => x.JournalNumber, StringComparer.Ordinal)
                    .Take(BatasContohJurnalKunciGrup)
                    .Select(x => x.JournalNumber)
                    .ToList()
            };

            var namaPeriode = NamaPeriode(periode);

            var pesan = hasil.TotalCount == 0
                ? $"Tidak ada jurnal dalam proses yang menyentuh grup {akun.AccountCode} {akun.AccountName} pada periode {namaPeriode}."
                : $"{hasil.TotalCount} jurnal dalam proses menyentuh grup {akun.AccountCode} {akun.AccountName} pada periode {namaPeriode}.";

            return AccountingServiceResult<AccountGroupLockPendingJournalResponse>.Ok(hasil, pesan);
        }

        public async Task<AccountingServiceResult<AccountGroupLockRowResponse>> LockAccountGroupAsync(
            Guid periodId,
            LockAccountGroupRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<AccountGroupLockRowResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var periode = await MuatPeriodeKunciGrupAsync(periodId, ct);
            if (periode is null) return PeriodeKunciGrupTidakDitemukan<AccountGroupLockRowResponse>();

            var namaPeriode = NamaPeriode(periode);

            if (periode.PeriodStatus == AccountingPeriodStatus.Closed)
            {
                return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                    StatusCodes.Status409Conflict, PesanPeriodeTutupPermanenKunciGrup(namaPeriode));
            }

            var akun = request.AccountId is { } idAkun && idAkun != Guid.Empty
                ? await _db.Set<AccChartOfAccount>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == idAkun && !x.IsDelete, ct)
                : null;

            if (akun is null)
            {
                return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Akun tidak ditemukan.");
            }

            if (akun.LegalEntityId != periode.LegalEntityId)
            {
                return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                    StatusCodes.Status409Conflict, PesanBukanBadanHukumPeriode(akun.AccountCode));
            }

            var punyaTurunan = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .AnyAsync(x => !x.IsDelete && x.ParentAccountId == akun.Id, ct);

            if (!punyaTurunan)
            {
                return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                    StatusCodes.Status400BadRequest, PesanBukanGrup(akun.AccountCode));
            }

            var catatan = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

            if (catatan is { Length: > BatasTeksKunciGrup })
            {
                return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Catatan paling banyak 500 karakter.");
            }

            var pesanSudahTerkunci =
                $"Grup {akun.AccountCode} {akun.AccountName} sudah terkunci untuk periode {namaPeriode}.";

            await using (var transaksi = await _db.Database.BeginTransactionAsync(ct))
            {
                if (_db.Database.IsNpgsql())
                {
                    await _db.Database.ExecuteSqlRawAsync(
                        "SELECT pg_advisory_xact_lock(hashtext({0}));",
                        [KunciAdvisoryKunciGrup(periode.LegalEntityId)],
                        ct);
                }

                var sudahTerkunci = await _db.Set<AccAccountGroupLock>()
                    .AsNoTracking()
                    .AnyAsync(x => !x.IsDelete
                                && x.AccountingPeriodId == periode.Id
                                && x.AccountId == akun.Id, ct);

                if (sudahTerkunci)
                {
                    await transaksi.RollbackAsync(ct);
                    return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                        StatusCodes.Status409Conflict, pesanSudahTerkunci);
                }

                var sekarang = DateTime.UtcNow;

                var kunci = new AccAccountGroupLock
                {
                    LegalEntityId = periode.LegalEntityId,
                    AccountingPeriodId = periode.Id,
                    AccountId = akun.Id,
                    LockedBy = actorUserId,
                    LockedAt = sekarang,
                    Note = catatan,
                    CreateBy = actorUserId,
                    CreateDateTime = sekarang
                };

                _db.Set<AccAccountGroupLock>().Add(kunci);

                _db.Set<AccAccountGroupLockHistory>().Add(new AccAccountGroupLockHistory
                {
                    AccountGroupLockId = kunci.Id,
                    LegalEntityId = periode.LegalEntityId,
                    AccountingPeriodId = periode.Id,
                    AccountId = akun.Id,
                    Action = AccountGroupLockAction.Locked,
                    ActionBy = actorUserId,
                    ActionAt = sekarang,
                    Note = catatan,
                    CreateBy = actorUserId,
                    CreateDateTime = sekarang
                });

                try
                {
                    await _db.SaveChangesAsync(ct);
                }
                catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
                {
                    await transaksi.RollbackAsync(ct);
                    _db.ChangeTracker.Clear();
                    return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                        StatusCodes.Status409Conflict, pesanSudahTerkunci);
                }

                await transaksi.CommitAsync(ct);
            }

            _db.ChangeTracker.Clear();

            var baris = await SusunBarisKunciGrupAsync(periode, akun.Id, ct);

            var pesan = $"Grup {akun.AccountCode} {akun.AccountName} dikunci untuk periode {namaPeriode}."
                        + KalimatTambahanKunciGrup("Catatan", catatan);

            return AccountingServiceResult<AccountGroupLockRowResponse>.Ok(baris, pesan);
        }

        public async Task<AccountingServiceResult<AccountGroupLockRowResponse>> UnlockAccountGroupAsync(
            Guid periodId,
            Guid accountId,
            UnlockAccountGroupRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<AccountGroupLockRowResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var alasan = request.Reason?.Trim();

            if (string.IsNullOrEmpty(alasan))
            {
                return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Alasan membuka kunci wajib diisi.");
            }

            if (alasan.Length > BatasTeksKunciGrup)
            {
                return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Alasan paling banyak 500 karakter.");
            }

            var periode = await MuatPeriodeKunciGrupAsync(periodId, ct);
            if (periode is null) return PeriodeKunciGrupTidakDitemukan<AccountGroupLockRowResponse>();

            var namaPeriode = NamaPeriode(periode);

            if (periode.PeriodStatus == AccountingPeriodStatus.Closed)
            {
                return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                    StatusCodes.Status409Conflict, PesanPeriodeTutupPermanenKunciGrup(namaPeriode));
            }

            var akun = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == accountId && !x.IsDelete, ct);

            if (akun is null)
            {
                return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                    StatusCodes.Status404NotFound, "Akun tidak ditemukan.");
            }

            if (akun.LegalEntityId != periode.LegalEntityId)
            {
                return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                    StatusCodes.Status409Conflict, PesanBukanBadanHukumPeriode(akun.AccountCode));
            }

            var pesanTidakTerkunci =
                $"Grup {akun.AccountCode} {akun.AccountName} tidak sedang terkunci untuk periode {namaPeriode}.";

            await using (var transaksi = await _db.Database.BeginTransactionAsync(ct))
            {
                var idKunci = await _db.Set<AccAccountGroupLock>()
                    .AsNoTracking()
                    .Where(x => !x.IsDelete
                             && x.AccountingPeriodId == periode.Id
                             && x.AccountId == akun.Id)
                    .Select(x => x.Id)
                    .FirstOrDefaultAsync(ct);

                if (idKunci == Guid.Empty)
                {
                    await transaksi.RollbackAsync(ct);
                    return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                        StatusCodes.Status409Conflict, pesanTidakTerkunci);
                }

                var sekarang = DateTime.UtcNow;

                var berubah = await _db.Set<AccAccountGroupLock>()
                    .Where(x => x.Id == idKunci && !x.IsDelete)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(x => x.IsDelete, true)
                        .SetProperty(x => x.DeleteBy, actorUserId)
                        .SetProperty(x => x.DeleteDateTime, (DateTime?)sekarang)
                        .SetProperty(x => x.UpdateBy, actorUserId)
                        .SetProperty(x => x.UpdateDateTime, (DateTime?)sekarang), ct);

                if (berubah == 0)
                {
                    await transaksi.RollbackAsync(ct);
                    return AccountingServiceResult<AccountGroupLockRowResponse>.Fail(
                        StatusCodes.Status409Conflict, pesanTidakTerkunci);
                }

                _db.Set<AccAccountGroupLockHistory>().Add(new AccAccountGroupLockHistory
                {
                    AccountGroupLockId = idKunci,
                    LegalEntityId = periode.LegalEntityId,
                    AccountingPeriodId = periode.Id,
                    AccountId = akun.Id,
                    Action = AccountGroupLockAction.Unlocked,
                    ActionBy = actorUserId,
                    ActionAt = sekarang,
                    Note = alasan,
                    CreateBy = actorUserId,
                    CreateDateTime = sekarang
                });

                await _db.SaveChangesAsync(ct);
                await transaksi.CommitAsync(ct);
            }

            _db.ChangeTracker.Clear();

            var baris = await SusunBarisKunciGrupAsync(periode, akun.Id, ct);

            var pesan = $"Kunci grup {akun.AccountCode} {akun.AccountName} periode {namaPeriode} dibuka."
                        + KalimatTambahanKunciGrup("Alasan", alasan);

            if (baris.LockedByAncestor is { } leluhur)
            {
                pesan += $" Akun turunannya masih terkunci oleh grup {leluhur.AccountCode} {leluhur.AccountName}.";
            }

            return AccountingServiceResult<AccountGroupLockRowResponse>.Ok(baris, pesan);
        }

        public static async Task<string?> AlasanKunciGrupAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            Guid accountingPeriodId,
            string kodeJenisJurnal,
            IReadOnlyList<(int NomorBaris, Guid AccountId)> baris,
            CancellationToken ct = default)
        {
            if (string.Equals(kodeJenisJurnal?.Trim(), "JT", StringComparison.OrdinalIgnoreCase)) return null;

            var idTerkunci = await db.Set<AccAccountGroupLock>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.AccountingPeriodId == accountingPeriodId)
                .Select(x => x.AccountId)
                .ToListAsync(ct);

            if (idTerkunci.Count == 0) return null;

            var setTerkunci = new HashSet<Guid>(idTerkunci);
            var peta = await MuatPetaAkunKunciGrupAsync(db, legalEntityId, ct);

            foreach (var (nomorBaris, accountId) in baris.OrderBy(x => x.NomorBaris))
            {
                if (!peta.TryGetValue(accountId, out var akun)) continue;

                var leluhur = CariLeluhurTerkunciKunciGrup(akun.ParentAccountId, peta, setTerkunci);
                if (leluhur is null) continue;

                var periode = await db.Set<AccAccountingPeriod>()
                    .AsNoTracking()
                    .FirstAsync(x => x.Id == accountingPeriodId, ct);

                return $"Baris ke-{nomorBaris}: akun {akun.AccountCode} berada di grup {leluhur.AccountCode} "
                       + $"{leluhur.AccountName} yang terkunci untuk periode {NamaPeriode(periode)}. "
                       + "Minta pemegang hak membuka kuncinya lebih dahulu.";
            }

            return null;
        }

        public static async Task<string?> AlasanPindahIndukTerkunciAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            Guid accountId,
            CancellationToken ct = default)
        {
            var peta = await MuatPetaAkunKunciGrupAsync(db, legalEntityId, ct);
            if (!peta.TryGetValue(accountId, out var akun)) return null;

            var leluhur = new List<AkunPohonKunciGrup>();
            var id = akun.ParentAccountId;
            var pagar = 0;

            while (id.HasValue && pagar++ < PagarTelusurLeluhurKunciGrup && peta.TryGetValue(id.Value, out var induk))
            {
                leluhur.Add(induk);
                id = induk.ParentAccountId;
            }

            if (leluhur.Count == 0) return null;

            var idLeluhur = leluhur.Select(x => x.Id).ToList();

            var kunci = await db.Set<AccAccountGroupLock>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                         && idLeluhur.Contains(x.AccountId)
                         && x.AccountingPeriod != null
                         && x.AccountingPeriod.PeriodStatus != AccountingPeriodStatus.Closed)
                .Select(x => new { x.AccountId, Periode = x.AccountingPeriod! })
                .ToListAsync(ct);

            if (kunci.Count == 0) return null;

            foreach (var grup in leluhur)
            {
                var paling = kunci
                    .Where(x => x.AccountId == grup.Id)
                    .OrderBy(x => x.Periode.StartDate)
                    .FirstOrDefault();

                if (paling is null) continue;

                return $"Akun {akun.AccountCode} masih terkunci oleh grup {grup.AccountCode} {grup.AccountName} "
                       + $"untuk periode {NamaPeriode(paling.Periode)}. Buka kuncinya lebih dahulu.";
            }

            return null;
        }

        public static async Task KunciGrupBersamaAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            CancellationToken ct = default)
        {
            if (!db.Database.IsNpgsql()) return;

            await db.Database.ExecuteSqlRawAsync(
                "SELECT pg_advisory_xact_lock_shared(hashtext({0}));",
                [KunciAdvisoryKunciGrup(legalEntityId)],
                ct);
        }

        private static string KunciAdvisoryKunciGrup(Guid legalEntityId)
            => $"ACC_KUNCI_GRUP_{legalEntityId:N}";

        private async Task<AccAccountingPeriod?> MuatPeriodeKunciGrupAsync(Guid periodId, CancellationToken ct)
            => await _db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == periodId && !x.IsDelete, ct);

        private static AccountingServiceResult<T> PeriodeKunciGrupTidakDitemukan<T>()
            => AccountingServiceResult<T>.Fail(
                StatusCodes.Status404NotFound, "Periode akuntansi tidak ditemukan.");

        private static string PesanPeriodeTutupPermanenKunciGrup(string namaPeriode)
            => $"Periode {namaPeriode} sudah ditutup permanen. Kunci grup tidak dapat diubah.";

        private static string PesanBukanBadanHukumPeriode(string kodeAkun)
            => $"Akun {kodeAkun} bukan milik badan hukum periode ini.";

        private static string PesanBukanGrup(string kodeAkun)
            => $"Hanya akun grup yang dapat dikunci. Akun {kodeAkun} tidak memiliki akun turunan.";

        private static string KalimatTambahanKunciGrup(string label, string? isi)
        {
            if (string.IsNullOrWhiteSpace(isi)) return string.Empty;

            return isi.EndsWith('.') ? $" {label}: {isi}" : $" {label}: {isi}.";
        }

        private static string NamaTindakanKunciGrup(AccountGroupLockAction tindakan)
            => tindakan == AccountGroupLockAction.Locked ? "Dikunci" : "Dibuka";

        private static async Task<Dictionary<Guid, AkunPohonKunciGrup>> MuatPetaAkunKunciGrupAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            CancellationToken ct)
            => await db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId)
                .Select(x => new AkunPohonKunciGrup
                {
                    Id = x.Id,
                    ParentAccountId = x.ParentAccountId,
                    LegalEntityId = x.LegalEntityId,
                    AccountCode = x.AccountCode,
                    AccountName = x.AccountName,
                    AccountType = x.AccountType,
                    AccountLevel = x.AccountLevel,
                    IsActive = x.IsActive
                })
                .ToDictionaryAsync(x => x.Id, ct);

        private static Dictionary<Guid, List<AkunPohonKunciGrup>> KelompokkanAnakKunciGrup(
            Dictionary<Guid, AkunPohonKunciGrup> peta)
            => peta.Values
                .Where(x => x.ParentAccountId.HasValue && peta.ContainsKey(x.ParentAccountId.Value))
                .GroupBy(x => x.ParentAccountId!.Value)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(x => x.AccountCode, StringComparer.Ordinal).ToList());

        private static List<Guid> KumpulkanTurunanKunciGrup(
            Guid idGrup,
            Dictionary<Guid, List<AkunPohonKunciGrup>> anak)
        {
            var hasil = new List<Guid>();
            var dikunjungi = new HashSet<Guid> { idGrup };
            var antrean = new Queue<Guid>();
            antrean.Enqueue(idGrup);

            while (antrean.Count > 0)
            {
                var id = antrean.Dequeue();
                if (!anak.TryGetValue(id, out var daftar)) continue;

                foreach (var a in daftar)
                {
                    if (!dikunjungi.Add(a.Id)) continue;
                    hasil.Add(a.Id);
                    antrean.Enqueue(a.Id);
                }
            }

            return hasil;
        }

        private static AkunPohonKunciGrup? CariLeluhurTerkunciKunciGrup(
            Guid? idInduk,
            Dictionary<Guid, AkunPohonKunciGrup> peta,
            ISet<Guid> idTerkunci)
        {
            var id = idInduk;
            var pagar = 0;

            while (id.HasValue && pagar++ < PagarTelusurLeluhurKunciGrup)
            {
                if (!peta.TryGetValue(id.Value, out var akun)) return null;
                if (idTerkunci.Contains(akun.Id)) return akun;
                id = akun.ParentAccountId;
            }

            return null;
        }

        private async Task<AccountGroupLockOverviewResponse> SusunGambaranKunciGrupAsync(
            AccAccountingPeriod periode,
            CancellationToken ct)
        {
            var peta = await MuatPetaAkunKunciGrupAsync(_db, periode.LegalEntityId, ct);
            var anak = KelompokkanAnakKunciGrup(peta);

            var kunci = await _db.Set<AccAccountGroupLock>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.AccountingPeriodId == periode.Id)
                .ToListAsync(ct);

            var kunciPerAkun = kunci
                .GroupBy(x => x.AccountId)
                .ToDictionary(g => g.Key, g => g.First());

            var idTerkunci = new HashSet<Guid>(kunciPerAkun.Keys);

            var namaPelaku = await AmbilNamaPelakuKunciGrupAsync(kunci.Select(x => x.LockedBy), ct);

            var baris = new List<AccountGroupLockRowResponse>();
            var dikunjungi = new HashSet<Guid>();

            var akar = peta.Values
                .Where(x => anak.ContainsKey(x.Id)
                         && (!x.ParentAccountId.HasValue || !peta.ContainsKey(x.ParentAccountId.Value)))
                .OrderBy(x => x.AccountCode, StringComparer.Ordinal);

            var tumpukan = new Stack<AkunPohonKunciGrup>(akar.Reverse());

            while (tumpukan.Count > 0)
            {
                var grup = tumpukan.Pop();
                if (!dikunjungi.Add(grup.Id)) continue;

                kunciPerAkun.TryGetValue(grup.Id, out var milikSendiri);
                var leluhur = CariLeluhurTerkunciKunciGrup(grup.ParentAccountId, peta, idTerkunci);

                baris.Add(new AccountGroupLockRowResponse
                {
                    AccountId = grup.Id,
                    AccountCode = grup.AccountCode,
                    AccountName = grup.AccountName,
                    AccountType = grup.AccountType,
                    AccountLevel = grup.AccountLevel,
                    ParentAccountId = grup.ParentAccountId,
                    IsActive = grup.IsActive,
                    IsLocked = milikSendiri is not null,
                    LockedBy = milikSendiri?.LockedBy,
                    LockedByName = milikSendiri is not null
                                   && namaPelaku.TryGetValue(milikSendiri.LockedBy, out var nama)
                        ? nama
                        : null,
                    LockedAt = milikSendiri?.LockedAt,
                    LockNote = milikSendiri?.Note,
                    LockedByAncestor = leluhur is null
                        ? null
                        : new AccountGroupLockAncestorResponse
                        {
                            AccountId = leluhur.Id,
                            AccountCode = leluhur.AccountCode,
                            AccountName = leluhur.AccountName
                        }
                });

                if (!anak.TryGetValue(grup.Id, out var daftarAnak)) continue;

                foreach (var sub in daftarAnak.Where(x => anak.ContainsKey(x.Id)).Reverse())
                {
                    tumpukan.Push(sub);
                }
            }

            return new AccountGroupLockOverviewResponse
            {
                AccountingPeriodId = periode.Id,
                LegalEntityId = periode.LegalEntityId,
                PeriodCode = periode.PeriodCode,
                PeriodName = NamaPeriode(periode),
                PeriodStatus = periode.PeriodStatus,
                PeriodStartDate = periode.StartDate,
                PeriodEndDate = periode.EndDate,
                CanChangeLocks = periode.PeriodStatus != AccountingPeriodStatus.Closed,
                LockedGroupCount = kunciPerAkun.Count,
                Groups = baris
            };
        }

        private async Task<AccountGroupLockRowResponse> SusunBarisKunciGrupAsync(
            AccAccountingPeriod periode,
            Guid accountId,
            CancellationToken ct)
        {
            var gambaran = await SusunGambaranKunciGrupAsync(periode, ct);

            return gambaran.Groups.FirstOrDefault(x => x.AccountId == accountId)
                   ?? new AccountGroupLockRowResponse { AccountId = accountId };
        }

        private async Task<IReadOnlyDictionary<Guid, string?>> AmbilNamaPelakuKunciGrupAsync(
            IEnumerable<Guid> idPelaku,
            CancellationToken ct)
        {
            var unik = idPelaku
                .Where(x => x != Guid.Empty)
                .Distinct()
                .ToList();

            if (unik.Count == 0)
            {
                return new Dictionary<Guid, string?>();
            }

            var pengguna = await _db.Users
                .AsNoTracking()
                .Where(x => unik.Contains(x.Id))
                .Select(x => new { x.Id, x.DisplayName, x.UserName, x.Email, x.UserCode })
                .ToListAsync(ct);

            return pengguna.ToDictionary(
                x => x.Id,
                x => new[] { x.DisplayName, x.UserName, x.Email, x.UserCode }
                    .FirstOrDefault(n => !string.IsNullOrWhiteSpace(n)));
        }
    }
}

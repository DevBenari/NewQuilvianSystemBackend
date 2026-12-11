using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Services
{
    public partial class AccBudgetService
    {
        private readonly ApplicationDbContext _db;

        public AccBudgetService(ApplicationDbContext db)
        {
            _db = db;
        }

        public const int JumlahBulan = 12;

        private const string PesanTidakDitemukan = "Anggaran tidak ditemukan.";

        public async Task<AccountingServiceResult<PagedResult<BudgetListResponse>>> GetPagedAsync(
            BudgetPagedQuery query,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard
                .PeriksaAsync<PagedResult<BudgetListResponse>>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (query.LegalEntityId == Guid.Empty)
            {
                return AccountingServiceResult<PagedResult<BudgetListResponse>>.Fail(
                    StatusCodes.Status400BadRequest, "Badan hukum wajib dipilih.");
            }

            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize is < 1 or > 100 ? 25 : query.PageSize;

            IQueryable<AccBudget> q = _db.Set<AccBudget>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == query.LegalEntityId);

            if (query.FiscalYear.HasValue)
                q = q.Where(x => x.FiscalYear == query.FiscalYear.Value);

            if (query.Status.HasValue)
                q = q.Where(x => x.BudgetStatus == query.Status.Value);

            var total = await q.CountAsync(ct);

            var anggaran = await q
                .OrderByDescending(x => x.FiscalYear)
                .ThenByDescending(x => x.VersionNo)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            var ringkasan = await HitungRingkasanAsync(anggaran.Select(x => x.Id).ToList(), ct);

            var jumlahTingkatBerjalan = await AmbilJumlahTingkatBerjalanAsync(anggaran, ct);

            var namaAktor = await AmbilNamaAktorAsync(
                anggaran.SelectMany(x => new[] { x.SubmittedBy, x.ApprovedBy }), ct);

            var items = anggaran
                .Select(x =>
                {
                    var item = new BudgetListResponse();
                    IsiKepala(item, x, namaAktor);
                    IsiTingkat(item, x, jumlahTingkatBerjalan.TryGetValue(x.Id, out var n) ? n : null);
                    if (ringkasan.TryGetValue(x.Id, out var r))
                    {
                        item.TotalRevenue = r.Pendapatan;
                        item.TotalExpense = r.Beban;
                        item.LineCount = r.JumlahBaris;
                    }
                    return item;
                })
                .ToList();

            var hasil = new PagedResult<BudgetListResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = total,
                TotalPage = (int)Math.Ceiling(total / (double)pageSize),
                Items = items
            };

            return AccountingServiceResult<PagedResult<BudgetListResponse>>.Ok(
                hasil, "Daftar anggaran berhasil diambil.");
        }

        public async Task<AccountingServiceResult<BudgetDetailResponse>> GetByIdAsync(
            Guid id,
            BudgetActorPermissions izin,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<BudgetDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var utama = await AccountingLegalEntityGuard.AmbilBadanHukumUtamaAsync(_db, ct);

            var rincian = await SusunRincianAsync(id, utama, izin, ct);

            return rincian is null
                ? TidakDitemukan<BudgetDetailResponse>()
                : AccountingServiceResult<BudgetDetailResponse>.Ok(rincian, "Rincian anggaran berhasil diambil.");
        }

        public async Task<AccountingServiceResult<BudgetDetailResponse>> CreateAsync(
            CreateBudgetRequest request,
            Guid actorUserId,
            BudgetActorPermissions izin,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<BudgetDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (request.LegalEntityId == Guid.Empty)
            {
                return AccountingServiceResult<BudgetDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Badan hukum wajib dipilih.");
            }

            if (request.FiscalYear is null)
            {
                return AccountingServiceResult<BudgetDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Tahun buku wajib dipilih.");
            }

            var utama = await AccountingLegalEntityGuard.AmbilBadanHukumUtamaAsync(_db, ct);
            if (utama != request.LegalEntityId)
            {
                return AccountingServiceResult<BudgetDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Badan hukum tidak sesuai dengan badan hukum utama yang sedang dipakai modul Accounting.");
            }

            var legalEntityId = request.LegalEntityId;
            var tahun = request.FiscalYear.Value;

            if (!await TahunBukuLengkapAsync(legalEntityId, tahun, ct))
            {
                return AccountingServiceResult<BudgetDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Tahun buku {tahun} belum dibangkitkan. Bangkitkan periodenya di layar Periode Akuntansi lebih dahulu.");
            }

            var pesanSudahAda =
                $"Anggaran {tahun} sudah punya versi. Buka versi yang ada atau buat revisi dari versi yang disetujui.";

            return await JalankanBerkunciAsync(legalEntityId, tahun, pesanSudahAda, async () =>
            {
                var sudahAda = await _db.Set<AccBudget>()
                    .AnyAsync(x => !x.IsDelete && x.LegalEntityId == legalEntityId && x.FiscalYear == tahun, ct);

                if (sudahAda)
                {
                    return AccountingServiceResult<BudgetDetailResponse>.Fail(
                        StatusCodes.Status409Conflict, pesanSudahAda);
                }

                var sekarang = DateTime.UtcNow;

                var anggaran = new AccBudget
                {
                    Id = Guid.NewGuid(),
                    LegalEntityId = legalEntityId,
                    FiscalYear = tahun,
                    VersionNo = 1,
                    BudgetStatus = BudgetStatus.Draft,
                    Description = Rapikan(request.Description),
                    CreateBy = actorUserId,
                    CreateDateTime = sekarang
                };

                _db.Set<AccBudget>().Add(anggaran);
                await _db.SaveChangesAsync(ct);

                var rincian = await SusunRincianAsync(anggaran.Id, legalEntityId, izin, ct);

                return AccountingServiceResult<BudgetDetailResponse>.Ok(
                    rincian,
                    $"Anggaran {tahun} versi 1 dibuat.",
                    StatusCodes.Status201Created);
            }, ct);
        }

        public async Task<AccountingServiceResult<BudgetDetailResponse>> UpdateHeaderAsync(
            Guid id,
            UpdateBudgetHeaderRequest request,
            Guid actorUserId,
            BudgetActorPermissions izin,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<BudgetDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var utama = await AccountingLegalEntityGuard.AmbilBadanHukumUtamaAsync(_db, ct);

            var anggaran = await _db.Set<AccBudget>()
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && x.LegalEntityId == utama, ct);

            if (anggaran is null) return TidakDitemukan<BudgetDetailResponse>();

            var tidakDapatDiubah = PeriksaDapatDiubah<BudgetDetailResponse>(anggaran, "diubah");
            if (tidakDapatDiubah is not null) return tidakDapatDiubah;

            anggaran.Description = Rapikan(request.Description);
            anggaran.UpdateBy = actorUserId;
            anggaran.UpdateDateTime = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            var rincian = await SusunRincianAsync(anggaran.Id, anggaran.LegalEntityId, izin, ct);

            return AccountingServiceResult<BudgetDetailResponse>.Ok(
                rincian,
                $"Keterangan anggaran {anggaran.FiscalYear} versi {anggaran.VersionNo} diubah.");
        }

        public async Task<AccountingServiceResult<bool>> DeleteAsync(
            Guid id,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<bool>(_db, ct);
            if (penjaga is not null) return penjaga;

            var utama = await AccountingLegalEntityGuard.AmbilBadanHukumUtamaAsync(_db, ct);

            var kepala = await _db.Set<AccBudget>()
                .AsNoTracking()
                .Where(x => x.Id == id && !x.IsDelete && x.LegalEntityId == utama)
                .Select(x => new { x.LegalEntityId, x.FiscalYear })
                .FirstOrDefaultAsync(ct);

            if (kepala is null) return TidakDitemukan<bool>();

            return await JalankanBerkunciAsync(kepala.LegalEntityId, kepala.FiscalYear, PesanTidakDitemukan, async () =>
            {
                var anggaran = await _db.Set<AccBudget>()
                    .Include(x => x.Lines.Where(l => !l.IsDelete))
                    .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

                if (anggaran is null) return TidakDitemukan<bool>();

                var tidakDapatDihapus = PeriksaDapatDiubah<bool>(anggaran, "dihapus");
                if (tidakDapatDihapus is not null) return tidakDapatDihapus;

                var sekarang = DateTime.UtcNow;

                anggaran.IsDelete = true;
                anggaran.DeleteBy = actorUserId;
                anggaran.DeleteDateTime = sekarang;

                foreach (var baris in anggaran.Lines)
                {
                    baris.IsDelete = true;
                    baris.DeleteBy = actorUserId;
                    baris.DeleteDateTime = sekarang;
                }

                await _db.SaveChangesAsync(ct);

                return AccountingServiceResult<bool>.Ok(
                    true, $"Anggaran {anggaran.FiscalYear} versi {anggaran.VersionNo} dihapus.");
            }, ct);
        }

        public static string LabelStatus(BudgetStatus status) => status switch
        {
            BudgetStatus.Draft => "Draft",
            BudgetStatus.Submitted => "Diajukan",
            BudgetStatus.Approved => "Disetujui",
            BudgetStatus.Rejected => "Ditolak",
            BudgetStatus.Superseded => "Digantikan",
            _ => status.ToString()
        };

        public static decimal NilaiBertanda(AccountType jenis, NormalBalance saldoNormal, decimal nilai)
        {
            var arahWajar = jenis == AccountType.Revenue ? NormalBalance.Credit : NormalBalance.Debit;
            return saldoNormal == arahWajar ? nilai : -nilai;
        }

        public static decimal[] NilaiBulan(AccBudgetLine baris) => new[]
        {
            baris.Amount01, baris.Amount02, baris.Amount03, baris.Amount04,
            baris.Amount05, baris.Amount06, baris.Amount07, baris.Amount08,
            baris.Amount09, baris.Amount10, baris.Amount11, baris.Amount12
        };

        private async Task<AccountingServiceResult<T>> JalankanBerkunciAsync<T>(
            Guid legalEntityId,
            int fiscalYear,
            string pesanBentrok,
            Func<Task<AccountingServiceResult<T>>> kerja,
            CancellationToken ct)
        {
            await using var transaksi = await _db.Database.BeginTransactionAsync(ct);

            if (_db.Database.IsNpgsql())
            {
                await _db.Database.ExecuteSqlRawAsync(
                    "SELECT pg_advisory_xact_lock(hashtext({0}));",
                    [$"ACC_ANGGARAN_{legalEntityId:N}_{fiscalYear}"],
                    ct);
            }

            AccountingServiceResult<T> hasil;

            try
            {
                hasil = await kerja();
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                await transaksi.RollbackAsync(ct);
                _db.ChangeTracker.Clear();
                return AccountingServiceResult<T>.Fail(StatusCodes.Status409Conflict, pesanBentrok);
            }

            if (hasil.Success)
                await transaksi.CommitAsync(ct);
            else
                await transaksi.RollbackAsync(ct);

            return hasil;
        }

        private async Task<bool> TahunBukuLengkapAsync(Guid legalEntityId, int tahun, CancellationToken ct)
        {
            var bulan = await _db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                         && x.LegalEntityId == legalEntityId
                         && x.FiscalYear == tahun
                         && x.PeriodMonth >= 1
                         && x.PeriodMonth <= JumlahBulan)
                .Select(x => x.PeriodMonth)
                .Distinct()
                .CountAsync(ct);

            return bulan == JumlahBulan;
        }

        private async Task<BudgetDetailResponse?> SusunRincianAsync(
            Guid id,
            Guid? legalEntityId,
            BudgetActorPermissions izin,
            CancellationToken ct)
        {
            var anggaran = await _db.Set<AccBudget>()
                .AsNoTracking()
                .Include(x => x.SourceBudget)
                .Include(x => x.Lines.Where(l => !l.IsDelete))
                    .ThenInclude(l => l.Account)
                .Include(x => x.Lines.Where(l => !l.IsDelete))
                    .ThenInclude(l => l.CostCenter)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete && x.LegalEntityId == legalEntityId, ct);

            if (anggaran is null) return null;

            var riwayat = await _db.Set<AccBudgetApproval>()
                .AsNoTracking()
                .Where(x => x.BudgetId == anggaran.Id && !x.IsDelete)
                .OrderBy(x => x.ActionAt)
                .ToListAsync(ct);

            var putaran = await _db.Set<AccBudgetApprovalRound>()
                .AsNoTracking()
                .Where(x => x.BudgetId == anggaran.Id && !x.IsDelete)
                .OrderByDescending(x => x.RoundNumber)
                .ToListAsync(ct);

            var namaAktor = await AmbilNamaAktorAsync(
                riwayat.Select(x => (Guid?)x.ActionBy)
                    .Append(anggaran.SubmittedBy)
                    .Append(anggaran.ApprovedBy)
                    .Append(anggaran.RejectedBy)
                    .Concat(putaran.Select(x => (Guid?)x.SubmittedBy)),
                ct);

            var kemajuan = SusunKemajuanPersetujuan(anggaran, putaran, riwayat, namaAktor);

            var sudahMenyetujuiPutaranIni = anggaran.ApprovalRound > 0
                && izin.ActorUserId != Guid.Empty
                && riwayat.Any(x => x.ApprovalAction == BudgetApprovalAction.Approved
                                    && x.ApprovalRound == anggaran.ApprovalRound
                                    && x.ActionBy == izin.ActorUserId);

            var baris = anggaran.Lines
                .OrderBy(x => x.Account?.AccountCode)
                .ThenBy(x => x.CostCenter?.CostCenterCode)
                .Select(x =>
                {
                    var nilai = NilaiBulan(x);
                    return new BudgetLineResponse
                    {
                        Id = x.Id,
                        AccountId = x.AccountId,
                        AccountCode = x.Account?.AccountCode ?? string.Empty,
                        AccountName = x.Account?.AccountName ?? string.Empty,
                        AccountType = x.Account?.AccountType ?? default,
                        CostCenterId = x.CostCenterId,
                        CostCenterCode = x.CostCenter?.CostCenterCode,
                        CostCenterName = x.CostCenter?.CostCenterName,
                        Amounts = nilai.ToList(),
                        Total = nilai.Sum()
                    };
                })
                .ToList();

            var totalBulan = Enumerable.Range(1, JumlahBulan)
                .Select(b => new BudgetMonthTotalResponse { Month = b })
                .ToList();

            foreach (var x in anggaran.Lines.Where(l => l.Account is not null))
            {
                var nilai = NilaiBulan(x);
                for (var i = 0; i < JumlahBulan; i++)
                {
                    var bertanda = NilaiBertanda(x.Account!.AccountType, x.Account.NormalBalance, nilai[i]);
                    if (x.Account.AccountType == AccountType.Revenue)
                        totalBulan[i].Revenue += bertanda;
                    else if (x.Account.AccountType == AccountType.Expense)
                        totalBulan[i].Expense += bertanda;
                }
            }

            foreach (var t in totalBulan)
            {
                t.Difference = t.Revenue - t.Expense;
            }

            var bulanTerkunci = anggaran.SourceBudgetId.HasValue
                ? await AmbilBulanTerkunciAsync(anggaran.LegalEntityId, anggaran.FiscalYear, ct)
                : new List<int>();

            var dapatDirevisi = anggaran.BudgetStatus == BudgetStatus.Approved
                                && izin.CanCreate
                                && !await AdaVersiDalamProsesAsync(anggaran.LegalEntityId, anggaran.FiscalYear, ct);

            var rincian = new BudgetDetailResponse
            {
                SourceBudgetId = anggaran.SourceBudgetId,
                SourceVersionNo = anggaran.SourceBudget?.VersionNo,
                RejectedByName = NamaAktor(namaAktor, anggaran.RejectedBy),
                RejectedAt = anggaran.RejectedAt,
                RejectionReason = anggaran.RejectionReason,
                SupersededAt = anggaran.SupersededAt,
                LockedMonths = bulanTerkunci,
                MonthTotals = totalBulan,
                Lines = baris,
                Approvals = riwayat
                    .Select(x => new BudgetApprovalResponse
                    {
                        ApprovalAction = x.ApprovalAction,
                        ActionByName = NamaAktor(namaAktor, x.ActionBy),
                        ActionAt = x.ActionAt,
                        Reason = x.Reason,
                        ApprovalRound = x.ApprovalRound,
                        ApprovalLevel = x.ApprovalLevel
                    })
                    .ToList(),
                ApprovalProgress = kemajuan,
                AvailableActions = TindakanTersedia(anggaran, izin, dapatDirevisi, sudahMenyetujuiPutaranIni)
            };

            IsiKepala(rincian, anggaran, namaAktor);
            IsiTingkat(rincian, anggaran, kemajuan.RequiredLevels);
            rincian.TotalRevenue = totalBulan.Sum(x => x.Revenue);
            rincian.TotalExpense = totalBulan.Sum(x => x.Expense);
            rincian.LineCount = baris.Count;

            return rincian;
        }

        private static void IsiKepala(
            BudgetListResponse tujuan,
            AccBudget anggaran,
            IReadOnlyDictionary<Guid, string?> namaAktor)
        {
            tujuan.Id = anggaran.Id;
            tujuan.LegalEntityId = anggaran.LegalEntityId;
            tujuan.FiscalYear = anggaran.FiscalYear;
            tujuan.VersionNo = anggaran.VersionNo;
            tujuan.BudgetStatus = anggaran.BudgetStatus;
            tujuan.Description = anggaran.Description;
            tujuan.SubmittedByName = NamaAktor(namaAktor, anggaran.SubmittedBy);
            tujuan.SubmittedAt = anggaran.SubmittedAt;
            tujuan.ApprovedByName = NamaAktor(namaAktor, anggaran.ApprovedBy);
            tujuan.ApprovedAt = anggaran.ApprovedAt;
        }

        private static void IsiTingkat(BudgetListResponse tujuan, AccBudget anggaran, int? jumlahTingkatPutaran)
        {
            if (anggaran.BudgetStatus != BudgetStatus.Submitted) return;

            tujuan.CurrentApprovalLevel = anggaran.CurrentApprovalLevel ?? 1;
            tujuan.RequiredApprovalLevels = jumlahTingkatPutaran ?? 1;
        }

        private async Task<Dictionary<Guid, int>> AmbilJumlahTingkatBerjalanAsync(
            IReadOnlyCollection<AccBudget> anggaran,
            CancellationToken ct)
        {
            var putaranBerjalan = anggaran
                .Where(x => x.BudgetStatus == BudgetStatus.Submitted && x.ApprovalRound > 0)
                .ToDictionary(x => x.Id, x => x.ApprovalRound);

            if (putaranBerjalan.Count == 0) return new Dictionary<Guid, int>();

            var idAnggaran = putaranBerjalan.Keys.ToList();

            var putaran = await _db.Set<AccBudgetApprovalRound>()
                .AsNoTracking()
                .Where(x => idAnggaran.Contains(x.BudgetId) && !x.IsDelete)
                .Select(x => new { x.BudgetId, x.RoundNumber, x.RequiredApprovalLevels })
                .ToListAsync(ct);

            return putaran
                .Where(x => putaranBerjalan[x.BudgetId] == x.RoundNumber)
                .GroupBy(x => x.BudgetId)
                .ToDictionary(g => g.Key, g => g.First().RequiredApprovalLevels);
        }

        private static BudgetApprovalProgressResponse SusunKemajuanPersetujuan(
            AccBudget anggaran,
            List<AccBudgetApprovalRound> putaran,
            List<AccBudgetApproval> riwayat,
            IReadOnlyDictionary<Guid, string?> namaAktor)
        {
            var menunggu = anggaran.BudgetStatus == BudgetStatus.Submitted;
            int? tingkatBerjalan = menunggu ? anggaran.CurrentApprovalLevel ?? 1 : null;

            var putaranBerjalan = anggaran.ApprovalRound > 0
                ? putaran.FirstOrDefault(x => x.RoundNumber == anggaran.ApprovalRound)
                : null;

            var daftarPutaran = putaran
                .Select(p =>
                {
                    var riwayatPutaran = riwayat.Where(x => x.ApprovalRound == p.RoundNumber).ToList();
                    var penolakan = riwayatPutaran.LastOrDefault(x => x.ApprovalAction == BudgetApprovalAction.Rejected);
                    var penarikan = riwayatPutaran.LastOrDefault(x => x.ApprovalAction == BudgetApprovalAction.Withdrawn);
                    var masihMenunggu = menunggu && p.RoundNumber == anggaran.ApprovalRound;

                    var tingkat = Enumerable.Range(1, Math.Max(p.RequiredApprovalLevels, 1))
                        .Select(t =>
                        {
                            var setuju = riwayatPutaran.FirstOrDefault(x =>
                                x.ApprovalAction == BudgetApprovalAction.Approved && x.ApprovalLevel == t);

                            if (setuju is not null)
                                return KeadaanTingkat(t, JournalApprovalLevelState.Approved, setuju, namaAktor);

                            if (penolakan is not null && penolakan.ApprovalLevel == t)
                                return KeadaanTingkat(t, JournalApprovalLevelState.Rejected, penolakan, namaAktor);

                            return KeadaanTingkat(
                                t,
                                masihMenunggu && t == tingkatBerjalan
                                    ? JournalApprovalLevelState.Waiting
                                    : JournalApprovalLevelState.NotReached,
                                null,
                                namaAktor);
                        })
                        .ToList();

                    var hasil = penolakan is not null
                        ? JournalApprovalRoundOutcome.Rejected
                        : penarikan is not null
                            ? JournalApprovalRoundOutcome.Withdrawn
                            : tingkat.All(x => x.State == JournalApprovalLevelState.Approved)
                                ? JournalApprovalRoundOutcome.Approved
                                : JournalApprovalRoundOutcome.InProgress;

                    return new BudgetApprovalRoundResponse
                    {
                        RoundNumber = p.RoundNumber,
                        RequiredLevels = p.RequiredApprovalLevels,
                        SubmittedBy = p.SubmittedBy,
                        SubmittedByName = NamaAktor(namaAktor, p.SubmittedBy),
                        SubmittedAt = p.SubmittedAt,
                        Outcome = hasil,
                        OutcomeName = NamaHasilPutaran(hasil),
                        RejectedLevel = penolakan?.ApprovalLevel,
                        RejectedBy = penolakan?.ActionBy,
                        RejectedByName = NamaAktor(namaAktor, penolakan?.ActionBy),
                        RejectedAt = penolakan?.ActionAt,
                        RejectionReason = penolakan?.Reason,
                        WithdrawnAt = penarikan?.ActionAt,
                        Levels = tingkat
                    };
                })
                .ToList();

            int? jumlahTingkat = putaranBerjalan is not null
                ? putaranBerjalan.RequiredApprovalLevels
                : anggaran.BudgetStatus is BudgetStatus.Submitted or BudgetStatus.Approved or BudgetStatus.Superseded
                    ? 1
                    : null;

            return new BudgetApprovalProgressResponse
            {
                CurrentRound = anggaran.ApprovalRound,
                CurrentLevel = tingkatBerjalan,
                RequiredLevels = jumlahTingkat,
                HasSnapshot = putaranBerjalan is not null,
                Rounds = daftarPutaran
            };
        }

        private static BudgetApprovalLevelResponse KeadaanTingkat(
            int tingkat,
            JournalApprovalLevelState keadaan,
            AccBudgetApproval? tindakan,
            IReadOnlyDictionary<Guid, string?> namaAktor)
            => new()
            {
                Level = tingkat,
                State = keadaan,
                StateName = NamaKeadaanTingkat(keadaan),
                ActionBy = tindakan?.ActionBy,
                ActionByName = NamaAktor(namaAktor, tindakan?.ActionBy),
                ActionAt = tindakan?.ActionAt,
                Reason = tindakan?.Reason
            };

        private static string NamaKeadaanTingkat(JournalApprovalLevelState keadaan) => keadaan switch
        {
            JournalApprovalLevelState.Approved => "Disetujui",
            JournalApprovalLevelState.Waiting => "Menunggu",
            JournalApprovalLevelState.Rejected => "Ditolak",
            _ => "Belum sampai"
        };

        private static string NamaHasilPutaran(JournalApprovalRoundOutcome hasil) => hasil switch
        {
            JournalApprovalRoundOutcome.Approved => "Disetujui",
            JournalApprovalRoundOutcome.Rejected => "Ditolak",
            JournalApprovalRoundOutcome.Withdrawn => "Ditarik",
            _ => "Berjalan"
        };

        private static List<string> TindakanTersedia(
            AccBudget anggaran,
            BudgetActorPermissions izin,
            bool dapatDirevisi,
            bool sudahMenyetujuiPutaranIni)
        {
            var tindakan = new List<string>();
            var dapatDiubah = DapatDiubah(anggaran.BudgetStatus);

            var diajukan = anggaran.BudgetStatus == BudgetStatus.Submitted;
            var pengaju = izin.ActorUserId != Guid.Empty && anggaran.SubmittedBy == izin.ActorUserId;
            var bolehTingkatBerjalan = izin.BolehTingkat(anggaran.CurrentApprovalLevel ?? 1);

            if (dapatDiubah && izin.CanUpdate) tindakan.Add("update");
            if (dapatDiubah && izin.CanUpdate) tindakan.Add("lines");
            if (dapatDiubah && izin.CanUpdate) tindakan.Add("submit");
            if (diajukan && izin.CanUpdate && pengaju) tindakan.Add("withdraw");
            if (diajukan && bolehTingkatBerjalan && !pengaju && !sudahMenyetujuiPutaranIni) tindakan.Add("approve");
            if (diajukan && bolehTingkatBerjalan && !pengaju) tindakan.Add("reject");
            if (dapatDirevisi) tindakan.Add("revise");
            if (dapatDiubah && izin.CanDelete) tindakan.Add("delete");
            tindakan.Add("export");

            return tindakan;
        }

        private static bool DapatDiubah(BudgetStatus status)
            => status is BudgetStatus.Draft or BudgetStatus.Rejected;

        private static AccountingServiceResult<T>? PeriksaDapatDiubah<T>(AccBudget anggaran, string kataKerja)
            => DapatDiubah(anggaran.BudgetStatus)
                ? null
                : AccountingServiceResult<T>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Anggaran berstatus {LabelStatus(anggaran.BudgetStatus)} tidak dapat {kataKerja}.");

        private async Task<Dictionary<Guid, RingkasanAnggaran>> HitungRingkasanAsync(
            List<Guid> idAnggaran,
            CancellationToken ct)
        {
            if (idAnggaran.Count == 0) return new Dictionary<Guid, RingkasanAnggaran>();

            var baris = await _db.Set<AccBudgetLine>()
                .AsNoTracking()
                .Where(x => idAnggaran.Contains(x.BudgetId) && !x.IsDelete && x.Account != null)
                .Select(x => new
                {
                    x.BudgetId,
                    x.Account!.AccountType,
                    x.Account.NormalBalance,
                    Total = x.Amount01 + x.Amount02 + x.Amount03 + x.Amount04
                          + x.Amount05 + x.Amount06 + x.Amount07 + x.Amount08
                          + x.Amount09 + x.Amount10 + x.Amount11 + x.Amount12
                })
                .ToListAsync(ct);

            return baris
                .GroupBy(x => x.BudgetId)
                .ToDictionary(
                    g => g.Key,
                    g => new RingkasanAnggaran(
                        g.Where(x => x.AccountType == AccountType.Revenue)
                            .Sum(x => NilaiBertanda(x.AccountType, x.NormalBalance, x.Total)),
                        g.Where(x => x.AccountType == AccountType.Expense)
                            .Sum(x => NilaiBertanda(x.AccountType, x.NormalBalance, x.Total)),
                        g.Count()));
        }

        private sealed record RingkasanAnggaran(decimal Pendapatan, decimal Beban, int JumlahBaris);

        private async Task<IReadOnlyDictionary<Guid, string?>> AmbilNamaAktorAsync(
            IEnumerable<Guid?> idAktor,
            CancellationToken ct)
        {
            var unik = idAktor
                .Where(x => x.HasValue && x.Value != Guid.Empty)
                .Select(x => x!.Value)
                .Distinct()
                .ToList();

            if (unik.Count == 0) return new Dictionary<Guid, string?>();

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

        private static string? NamaAktor(IReadOnlyDictionary<Guid, string?> namaAktor, Guid? idAktor)
            => idAktor is null || idAktor.Value == Guid.Empty
                ? null
                : namaAktor.TryGetValue(idAktor.Value, out var nama) ? nama : null;

        private static string? Rapikan(string? teks)
            => string.IsNullOrWhiteSpace(teks) ? null : teks.Trim();

        private static AccountingServiceResult<T> TidakDitemukan<T>()
            => AccountingServiceResult<T>.Fail(StatusCodes.Status404NotFound, PesanTidakDitemukan);
    }
}

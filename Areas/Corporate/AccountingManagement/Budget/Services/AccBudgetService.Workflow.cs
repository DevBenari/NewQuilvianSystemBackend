using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Services
{
    public partial class AccBudgetService
    {
        private const int PanjangAlasanMaksimum = 500;

        public Task<AccountingServiceResult<BudgetDetailResponse>> SubmitAsync(
            Guid id,
            Guid actorUserId,
            BudgetActorPermissions izin,
            CancellationToken ct = default)
            => JalankanAksiAsync(id, izin, async anggaran =>
            {
                if (!DapatDiubah(anggaran.BudgetStatus))
                    return Bentrok($"Anggaran berstatus {LabelStatus(anggaran.BudgetStatus)} tidak dapat diajukan.");

                var barisTersimpan = await _db.Set<AccBudgetLine>()
                    .AsNoTracking()
                    .Where(x => x.BudgetId == anggaran.Id && !x.IsDelete)
                    .ToListAsync(ct);

                if (barisTersimpan.Count == 0)
                {
                    return AccountingServiceResult<BudgetDetailResponse>.Fail(
                        StatusCodes.Status422UnprocessableEntity,
                        "Anggaran tanpa baris tidak dapat diajukan.");
                }

                var akunAlokasi = await PeriksaAjukanAkunAlokasiAsync(anggaran, barisTersimpan, ct);
                if (akunAlokasi is not null) return akunAlokasi;

                var bulanTerkunci = await PeriksaBulanTerkunciAsync(
                    anggaran,
                    barisTersimpan.Select(x => new NilaiBaris(x.AccountId, x.CostCenterId, NilaiBulan(x))),
                    ct);
                if (bulanTerkunci is not null) return bulanTerkunci;

                var sekarang = DateTime.UtcNow;
                var jumlahTingkat = await MulaiPutaranAsync(anggaran, actorUserId, sekarang, ct);

                anggaran.BudgetStatus = BudgetStatus.Submitted;
                anggaran.SubmittedBy = actorUserId;
                anggaran.SubmittedAt = sekarang;
                Catat(anggaran, BudgetApprovalAction.Submitted, actorUserId, null, sekarang, null);

                return Berhasil(
                    anggaran,
                    jumlahTingkat > 1
                        ? $"diajukan dan membutuhkan {jumlahTingkat} tingkat persetujuan."
                        : "diajukan.");
            }, ct);

        public Task<AccountingServiceResult<BudgetDetailResponse>> WithdrawAsync(
            Guid id,
            Guid actorUserId,
            BudgetActorPermissions izin,
            CancellationToken ct = default)
            => JalankanAksiAsync(id, izin, anggaran =>
            {
                if (anggaran.BudgetStatus != BudgetStatus.Submitted)
                    return Task.FromResult(Bentrok($"Anggaran berstatus {LabelStatus(anggaran.BudgetStatus)} tidak dapat ditarik."));

                if (anggaran.SubmittedBy != actorUserId)
                {
                    return Task.FromResult(AccountingServiceResult<BudgetDetailResponse>.Fail(
                        StatusCodes.Status403Forbidden,
                        "Hanya pengaju yang dapat menarik pengajuan ini."));
                }

                var sekarang = DateTime.UtcNow;
                anggaran.BudgetStatus = BudgetStatus.Draft;
                anggaran.CurrentApprovalLevel = null;
                Catat(anggaran, BudgetApprovalAction.Withdrawn, actorUserId, null, sekarang, null);

                return Task.FromResult(Berhasil(anggaran, "ditarik kembali ke Draft."));
            }, ct);

        public Task<AccountingServiceResult<BudgetDetailResponse>> ApproveAsync(
            Guid id,
            int tingkat,
            Guid actorUserId,
            BudgetActorPermissions izin,
            CancellationToken ct = default)
            => JalankanAksiAsync(id, izin, async anggaran =>
            {
                if (anggaran.BudgetStatus == BudgetStatus.Approved)
                {
                    return Bentrok(tingkat == 1
                        ? $"Anggaran {anggaran.FiscalYear} baru saja disetujui oleh pengguna lain. Muat ulang."
                        : SudahDisetujuiSemuaTingkat(anggaran));
                }

                if (anggaran.BudgetStatus != BudgetStatus.Submitted)
                    return Bentrok($"Anggaran berstatus {LabelStatus(anggaran.BudgetStatus)} tidak dapat disetujui.");

                var jumlahTingkat = await JumlahTingkatPutaranAsync(anggaran, ct);

                var tingkatTidakSesuai = PeriksaTingkat(anggaran, tingkat, jumlahTingkat);
                if (tingkatTidakSesuai is not null) return tingkatTidakSesuai;

                if (anggaran.SubmittedBy == actorUserId)
                {
                    return AccountingServiceResult<BudgetDetailResponse>.Fail(
                        StatusCodes.Status403Forbidden,
                        "Anggaran tidak dapat disetujui oleh pengajunya sendiri.");
                }

                if (anggaran.ApprovalRound > 0)
                {
                    var persetujuanSendiri = await _db.Set<AccBudgetApproval>()
                        .AsNoTracking()
                        .Where(x => x.BudgetId == anggaran.Id
                                    && !x.IsDelete
                                    && x.ApprovalAction == BudgetApprovalAction.Approved
                                    && x.ApprovalRound == anggaran.ApprovalRound
                                    && x.ActionBy == actorUserId)
                        .Select(x => new { x.ApprovalLevel })
                        .FirstOrDefaultAsync(ct);

                    if (persetujuanSendiri is not null)
                    {
                        return AccountingServiceResult<BudgetDetailResponse>.Fail(
                            StatusCodes.Status403Forbidden,
                            $"Anda sudah menyetujui anggaran ini di tingkat {persetujuanSendiri.ApprovalLevel ?? 1}. Setiap tingkat harus disetujui orang yang berbeda.");
                    }
                }

                var sekarang = DateTime.UtcNow;

                if (tingkat < jumlahTingkat)
                {
                    anggaran.CurrentApprovalLevel = tingkat + 1;
                    Catat(anggaran, BudgetApprovalAction.Approved, actorUserId, null, sekarang, tingkat);

                    return Berhasil(
                        anggaran,
                        $"disetujui di tingkat {tingkat} dari {jumlahTingkat}. Menunggu persetujuan tingkat {tingkat + 1}.");
                }

                var versiLama = await _db.Set<AccBudget>()
                    .FirstOrDefaultAsync(x => !x.IsDelete
                                              && x.LegalEntityId == anggaran.LegalEntityId
                                              && x.FiscalYear == anggaran.FiscalYear
                                              && x.BudgetStatus == BudgetStatus.Approved
                                              && x.Id != anggaran.Id, ct);

                if (versiLama is not null)
                {
                    versiLama.BudgetStatus = BudgetStatus.Superseded;
                    versiLama.SupersededAt = sekarang;
                    versiLama.UpdateBy = actorUserId;
                    versiLama.UpdateDateTime = sekarang;
                    await _db.SaveChangesAsync(ct);
                }

                anggaran.BudgetStatus = BudgetStatus.Approved;
                anggaran.ApprovedBy = actorUserId;
                anggaran.ApprovedAt = sekarang;
                anggaran.CurrentApprovalLevel = null;
                Catat(anggaran, BudgetApprovalAction.Approved, actorUserId, null, sekarang, tingkat);

                var disetujui = jumlahTingkat > 1
                    ? $"disetujui di tingkat {jumlahTingkat} dari {jumlahTingkat}"
                    : "disetujui";

                return Berhasil(
                    anggaran,
                    versiLama is null ? $"{disetujui}." : $"{disetujui}; versi {versiLama.VersionNo} digantikan.");
            }, ct);

        public Task<AccountingServiceResult<BudgetDetailResponse>> RejectAsync(
            Guid id,
            int tingkat,
            RejectBudgetRequest request,
            Guid actorUserId,
            BudgetActorPermissions izin,
            CancellationToken ct = default)
            => JalankanAksiAsync(id, izin, async anggaran =>
            {
                if (anggaran.BudgetStatus == BudgetStatus.Approved && tingkat > 1)
                    return Bentrok(SudahDisetujuiSemuaTingkat(anggaran));

                if (anggaran.BudgetStatus != BudgetStatus.Submitted)
                    return Bentrok($"Anggaran berstatus {LabelStatus(anggaran.BudgetStatus)} tidak dapat ditolak.");

                var jumlahTingkat = await JumlahTingkatPutaranAsync(anggaran, ct);

                var tingkatTidakSesuai = PeriksaTingkat(anggaran, tingkat, jumlahTingkat);
                if (tingkatTidakSesuai is not null) return tingkatTidakSesuai;

                if (anggaran.SubmittedBy == actorUserId)
                {
                    return AccountingServiceResult<BudgetDetailResponse>.Fail(
                        StatusCodes.Status403Forbidden,
                        "Anggaran tidak dapat ditolak oleh pengajunya sendiri.");
                }

                var alasan = request?.Reason?.Trim() ?? string.Empty;

                if (alasan.Length == 0 || alasan.Length > PanjangAlasanMaksimum)
                {
                    return AccountingServiceResult<BudgetDetailResponse>.Fail(
                        StatusCodes.Status400BadRequest,
                        "Alasan penolakan wajib diisi, paling banyak 500 karakter.");
                }

                var sekarang = DateTime.UtcNow;
                anggaran.BudgetStatus = BudgetStatus.Rejected;
                anggaran.RejectedBy = actorUserId;
                anggaran.RejectedAt = sekarang;
                anggaran.RejectionReason = alasan;
                anggaran.CurrentApprovalLevel = null;
                Catat(anggaran, BudgetApprovalAction.Rejected, actorUserId, alasan, sekarang, tingkat);

                return Berhasil(
                    anggaran,
                    jumlahTingkat > 1
                        ? $"ditolak di tingkat {tingkat} dari {jumlahTingkat}: {alasan}"
                        : $"ditolak: {alasan}");
            }, ct);

        private async Task<AccountingServiceResult<BudgetDetailResponse>> JalankanAksiAsync(
            Guid id,
            BudgetActorPermissions izin,
            Func<AccBudget, Task<AccountingServiceResult<BudgetDetailResponse>>> aksi,
            CancellationToken ct)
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
                    var anggaran = await _db.Set<AccBudget>()
                        .FirstOrDefaultAsync(x => x.Id == kepala.Id && !x.IsDelete, ct);

                    if (anggaran is null) return TidakDitemukan<BudgetDetailResponse>();

                    var hasil = await aksi(anggaran);
                    if (!hasil.Success) return hasil;

                    anggaran.UpdateBy = izin.ActorUserId;
                    anggaran.UpdateDateTime = DateTime.UtcNow;

                    await _db.SaveChangesAsync(ct);

                    var rincian = await SusunRincianAsync(anggaran.Id, anggaran.LegalEntityId, izin, ct);
                    return AccountingServiceResult<BudgetDetailResponse>.Ok(rincian, hasil.Message);
                },
                ct);
        }

        private async Task<int> MulaiPutaranAsync(
            AccBudget anggaran,
            Guid pelaku,
            DateTime sekarang,
            CancellationToken ct)
        {
            var jumlahTingkat = await AccJournalApprovalRuleService.TentukanJumlahTingkatProsesAsync(
                _db,
                anggaran.LegalEntityId,
                ApprovalLevelProcess.Budget,
                ct);

            anggaran.ApprovalRound += 1;
            anggaran.CurrentApprovalLevel = 1;

            _db.Set<AccBudgetApprovalRound>().Add(new AccBudgetApprovalRound
            {
                Id = Guid.NewGuid(),
                BudgetId = anggaran.Id,
                RoundNumber = anggaran.ApprovalRound,
                RequiredApprovalLevels = jumlahTingkat,
                SubmittedBy = pelaku,
                SubmittedAt = sekarang,
                CreateBy = pelaku,
                CreateDateTime = sekarang
            });

            return jumlahTingkat;
        }

        private async Task<int> JumlahTingkatPutaranAsync(AccBudget anggaran, CancellationToken ct)
        {
            if (anggaran.ApprovalRound <= 0) return 1;

            var jumlahTingkat = await _db.Set<AccBudgetApprovalRound>()
                .AsNoTracking()
                .Where(x => x.BudgetId == anggaran.Id
                            && !x.IsDelete
                            && x.RoundNumber == anggaran.ApprovalRound)
                .Select(x => (int?)x.RequiredApprovalLevels)
                .FirstOrDefaultAsync(ct);

            return jumlahTingkat ?? 1;
        }

        private static AccountingServiceResult<BudgetDetailResponse>? PeriksaTingkat(
            AccBudget anggaran,
            int tingkat,
            int jumlahTingkat)
        {
            var tingkatBerjalan = anggaran.CurrentApprovalLevel ?? 1;

            if (tingkat > jumlahTingkat)
                return Bentrok($"Anggaran ini hanya membutuhkan {jumlahTingkat} tingkat persetujuan.");

            if (tingkat < tingkatBerjalan)
                return Bentrok($"Anggaran sudah berpindah ke tingkat {tingkatBerjalan} dari {jumlahTingkat}. Muat ulang halaman.");

            if (tingkat > tingkatBerjalan)
            {
                return Bentrok(
                    $"Anggaran belum sampai di tingkat {tingkat}; saat ini menunggu tingkat {tingkatBerjalan} dari {jumlahTingkat}. Muat ulang halaman.");
            }

            return null;
        }

        private static string SudahDisetujuiSemuaTingkat(AccBudget anggaran)
            => $"Anggaran {anggaran.FiscalYear} versi {anggaran.VersionNo} sudah disetujui di semua tingkat. Muat ulang halaman.";

        private void Catat(
            AccBudget anggaran,
            BudgetApprovalAction aksi,
            Guid pelaku,
            string? alasan,
            DateTime waktu,
            int? tingkat)
        {
            _db.Set<AccBudgetApproval>().Add(new AccBudgetApproval
            {
                Id = Guid.NewGuid(),
                BudgetId = anggaran.Id,
                ApprovalAction = aksi,
                ActionBy = pelaku,
                ActionAt = waktu,
                Reason = alasan,
                ApprovalRound = anggaran.ApprovalRound,
                ApprovalLevel = tingkat,
                CreateBy = pelaku,
                CreateDateTime = waktu
            });
        }

        private static AccountingServiceResult<BudgetDetailResponse> Berhasil(AccBudget anggaran, string akhiran)
            => AccountingServiceResult<BudgetDetailResponse>.Ok(
                null,
                $"Anggaran {anggaran.FiscalYear} versi {anggaran.VersionNo} {akhiran}");

        private static AccountingServiceResult<BudgetDetailResponse> Bentrok(string pesan)
            => AccountingServiceResult<BudgetDetailResponse>.Fail(StatusCodes.Status409Conflict, pesan);
    }
}

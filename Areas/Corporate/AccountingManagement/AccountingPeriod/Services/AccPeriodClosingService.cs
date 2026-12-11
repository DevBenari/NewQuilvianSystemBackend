using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingEvent.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingEvent.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.PostingRule.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Reconciliation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Reconciliation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Reconciliation.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Repositories;
using System.Globalization;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Services
{
    /// <summary>
    /// Penutupan periode: daftar periksanya, dan — mulai <c>BE-ACC-P2-006</c> — pengajuan,
    /// persetujuan, serta penolakannya.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Dipisahkan dari <see cref="AccAccountingPeriodService"/> karena keduanya menjawab
    /// pertanyaan yang berbeda. Service periode mengurus daur hidup periode itu sendiri —
    /// membangkitkan, menutup, membuka kembali. Service ini mengurus <b>proses persetujuan
    /// penutupan</b> yang melibatkan dua orang, dan ia membaca jurnal serta kejadian keuangan,
    /// yaitu data milik submodule lain.
    /// </para>
    /// <para>
    /// <b>Nol hasil hitungan disimpan.</b> Seluruh angka pada daftar periksa dihitung ulang
    /// setiap kali diminta. Menyimpannya akan membuat penutupan ditolak berdasarkan keadaan yang
    /// sudah berubah — dan yang lebih buruk, membuatnya <i>diterima</i> berdasarkan keadaan yang
    /// sudah berubah.
    /// </para>
    /// </remarks>
    public class AccPeriodClosingService
    {
        private readonly ApplicationDbContext _db;

        public AccPeriodClosingService(ApplicationDbContext db)
        {
            _db = db;
        }

        private static readonly string[] NamaBulan =
        {
            "Januari", "Februari", "Maret", "April", "Mei", "Juni",
            "Juli", "Agustus", "September", "Oktober", "November", "Desember"
        };

        /// <summary>
        /// Status jurnal yang dihitung sebagai <b>belum disahkan</b>, dan karena itu menahan
        /// penutupan (<c>ACC-DEC-051</c>).
        /// </summary>
        /// <remarks>
        /// Sengaja ditulis sebagai daftar tegas, <b>bukan</b> sebagai <c>!= Posted</c>. Jurnal
        /// <c>Rejected</c> juga bukan <c>Posted</c>, tetapi ia sudah selesai urusannya dan tidak
        /// menahan apa pun. Menuliskannya sebagai negasi akan diam-diam menahan penutupan setiap
        /// kali ada satu jurnal yang pernah ditolak di bulan itu.
        /// </remarks>
        private static readonly JournalStatus[] StatusBelumDisahkan =
        {
            JournalStatus.Draft,
            JournalStatus.PendingApproval,
            JournalStatus.Approved
        };

        // ------------------------------------------------------------------
        // Kode butir daftar periksa
        // ------------------------------------------------------------------

        public const string KodeJurnalBelumDisahkan = "UNPOSTED_JOURNALS";
        public const string KodeKejadianGagal = "FAILED_EVENTS";
        public const string KodeShiftKasirBelumTutup = "OPEN_CASH_SHIFTS";
        public const string KodeRekonsiliasiSubledger = "SUBLEDGER_RECONCILIATION";

        public const string KodeJurnalBelumSeimbang = "UNBALANCED_JOURNALS";
        public const string KodeKejadianTertahan = "HELD_EVENTS";
        public const string KodeAlokasiBelumDijalankan = "ALLOCATION_NOT_RUN";
        public const string KodeAlokasiUsang = "ALLOCATION_STALE";
        public const string KodeIntegrasiBelumCocok = "INTEGRATION_MISMATCH";
        public const string KodePenyusutanBelumJalan = "DEPRECIATION_NOT_RUN";
        public const string KodeSaldoAkunSementara = "SUSPENSE_ACCOUNT_BALANCE";
        public const string KodeSelisihSaldoAwalAkhir = "OPENING_CLOSING_MISMATCH";

        private const string MenungguKotakMasukKejadian =
            "Kotak masuk kejadian keuangan belum berdiri; pemeriksaan ini menyusul pada gelombang P2-1.";

        // ------------------------------------------------------------------
        // Daftar periksa
        // ------------------------------------------------------------------

        /// <summary>
        /// Menghitung daftar periksa penutupan sebuah periode.
        /// </summary>
        public async Task<AccountingServiceResult<PeriodClosingChecklistResponse>> GetChecklistAsync(
            Guid accountingPeriodId,
            PeriodClosingActorPermissions izin,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard
                .PeriksaAsync<PeriodClosingChecklistResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var periode = await _db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == accountingPeriodId && !x.IsDelete, ct);

            if (periode is null)
            {
                return AccountingServiceResult<PeriodClosingChecklistResponse>.Fail(
                    StatusCodes.Status404NotFound, "Periode akuntansi tidak ditemukan.");
            }

            var jurnalBelumDisahkan = await HitungJurnalBelumDisahkanAsync(accountingPeriodId, ct);
            var jurnalBelumSeimbang = await HitungJurnalBelumSeimbangAsync(accountingPeriodId, ct);
            var kejadianGagal = await HitungKejadianAsync(_db, periode, AccountingEventStatus.Gagal, ct);
            var kejadianTertahan = await HitungKejadianAsync(_db, periode, AccountingEventStatus.Tertahan, ct);
            var rekonsiliasi = await AccControlAccountReconciliationService
                .HitungRekonsiliasiSubledgerAsync(_db, periode, ct);
            var alokasi = await AccCostAllocationService.KeadaanAlokasiPeriodeAsync(_db, periode.LegalEntityId, periode, ct);

            var penghalang = new List<PeriodClosingBlockerResponse>
            {
                Butir(
                    KodeJurnalBelumDisahkan,
                    "Jurnal belum disahkan",
                    jurnalBelumDisahkan > 0
                        ? $"Masih ada {jurnalBelumDisahkan} jurnal yang belum disahkan."
                        : "Seluruh jurnal periode ini sudah disahkan.",
                    jurnalBelumDisahkan,
                    menahan: true),

                // Penghalang 2 — ACC-DEC-051.
                Butir(
                    KodeKejadianGagal,
                    "Kejadian keuangan gagal",
                    kejadianGagal > 0
                        ? PesanKejadianGagal(kejadianGagal)
                        : "Tidak ada kejadian keuangan yang gagal diproses pada periode ini.",
                    kejadianGagal,
                    menahan: true),

                // Penghalang 3 — ACC-DEC-065. Tempatnya disediakan sekarang supaya bentuk
                // respons tidak berubah saat penghalang ini diaktifkan.
                ButirBelumTersedia(
                    KodeShiftKasirBelumTutup,
                    "Shift kasir belum ditutup",
                    "Belum dapat diperiksa: kejadian CASH_SHIFT_CLOSED belum mengalir.",
                    menahan: true,
                    alasan: "Finance belum mengirim kejadian CASH_SHIFT_CLOSED; pemeriksaan ini menyusul saat pengirimannya aktif."),

                ButirRekonsiliasiSubledger(rekonsiliasi)
            };

            var peringatan = new List<PeriodClosingBlockerResponse>
            {
                Butir(
                    KodeJurnalBelumSeimbang,
                    "Jurnal belum seimbang",
                    jurnalBelumSeimbang > 0
                        ? $"Ada {jurnalBelumSeimbang} jurnal draft yang total debit dan kreditnya belum sama."
                        : "Tidak ada jurnal yang belum seimbang.",
                    jurnalBelumSeimbang,
                    menahan: false),

                Butir(
                    KodeKejadianTertahan,
                    "Kejadian keuangan tertahan",
                    kejadianTertahan > 0
                        ? $"Ada {kejadianTertahan} kejadian keuangan tertahan yang belum menjadi jurnal. "
                          + "Angka laporan periode ini dapat kurang sampai aturan posting-nya dilengkapi."
                        : "Tidak ada kejadian keuangan yang tertahan pada periode ini.",
                    kejadianTertahan,
                    menahan: false),

                ButirAlokasiBelumDijalankan(alokasi),

                ButirAlokasiUsang(alokasi),

                ButirBelumTersedia(
                    KodeIntegrasiBelumCocok,
                    "Integrasi belum cocok",
                    "Belum dapat diperiksa: penyambungan ke modul lain belum berdiri.",
                    menahan: false,
                    alasan: "Pembandingan catatan Accounting dengan modul pengirim belum dirancang."),

                ButirBelumTersedia(
                    KodePenyusutanBelumJalan,
                    "Penyusutan belum dijalankan",
                    "Belum dapat diperiksa: penjadwal jurnal berulang belum berdiri (BE-ACC-P2-008).",
                    menahan: false,
                    alasan: "Penjadwal jurnal berulang belum berdiri; pemeriksaan ini menyusul pada BE-ACC-P2-008."),

                ButirBelumTersedia(
                    KodeSaldoAkunSementara,
                    "Saldo tertinggal di akun sementara",
                    "Belum dapat diperiksa: penandaan akun sementara belum diputuskan.",
                    menahan: false,
                    alasan: "Belum ada penanda akun sementara pada daftar akun; menunggu keputusan owner."),

                ButirBelumTersedia(
                    KodeSelisihSaldoAwalAkhir,
                    "Selisih saldo awal dan saldo akhir",
                    "Belum dapat diperiksa: pembandingan saldo antarperiode belum berdiri.",
                    menahan: false,
                    alasan: "Pembandingan saldo penutup periode sebelumnya dengan saldo awal periode ini belum dirancang.")
            };

            var penghalangAktif = penghalang
                .Count(x => x.State == PeriodChecklistItemState.Evaluated && x.Count > 0);

            var peringatanAktif = peringatan
                .Count(x => x.State == PeriodChecklistItemState.Evaluated && x.Count > 0);

            var belumTersedia = penghalang.Concat(peringatan)
                .Count(x => x.State == PeriodChecklistItemState.NotYetAvailable);

            var riwayat = await _db.Set<AccPeriodClosingApproval>()
                .AsNoTracking()
                .Where(x => x.AccountingPeriodId == periode.Id && !x.IsDelete)
                .OrderBy(x => x.ActionSequence)
                .ToListAsync(ct);

            var putaran = await _db.Set<AccPeriodClosingApprovalRound>()
                .AsNoTracking()
                .Where(x => x.AccountingPeriodId == periode.Id && !x.IsDelete)
                .OrderByDescending(x => x.RoundNumber)
                .ToListAsync(ct);

            var namaAktor = await AmbilNamaAktorAsync(
                riwayat.Select(x => (Guid?)x.ActionBy).Concat(putaran.Select(x => (Guid?)x.SubmittedBy)),
                ct);

            var sudahMenyetujuiPutaranIni = periode.ClosingApprovalRound > 0
                && izin.ActorUserId != Guid.Empty
                && riwayat.Any(x => x.Action == PeriodClosingAction.Approved
                                    && x.ApprovalRound == periode.ClosingApprovalRound
                                    && x.ActionBy == izin.ActorUserId);

            var isi = new PeriodClosingChecklistResponse
            {
                AccountingPeriodId = periode.Id,
                PeriodName = NamaPeriode(periode),
                PeriodStatus = periode.PeriodStatus,

                // Bukti bahwa angka ini baru saja dihitung, bukan diambil dari simpanan.
                EvaluatedAt = DateTime.UtcNow,

                CanSubmitClosing = penghalangAktif == 0
                                   && periode.PeriodStatus == AccountingPeriodStatus.Open,
                IsComplete = belumTersedia == 0,
                BlockingCount = penghalangAktif,
                WarningCount = peringatanAktif,
                NotYetAvailableCount = belumTersedia,
                Blockers = penghalang,
                Warnings = peringatan,
                ApprovalProgress = SusunKemajuanPersetujuan(periode, putaran, riwayat, namaAktor)
            };

            isi.AvailableActions = TindakanTersedia(periode, izin, isi.CanSubmitClosing, sudahMenyetujuiPutaranIni);

            var pesan = penghalangAktif > 0
                ? $"Periode {isi.PeriodName} belum dapat diajukan: {penghalangAktif} penghalang masih terbuka."
                : isi.IsComplete
                    ? $"Periode {isi.PeriodName} siap diajukan untuk penutupan."
                    : $"Periode {isi.PeriodName} tidak memiliki penghalang yang dapat diperiksa saat ini, "
                      + $"tetapi {belumTersedia} pemeriksaan belum dapat dijalankan.";

            return AccountingServiceResult<PeriodClosingChecklistResponse>.Ok(isi, pesan);
        }

        // ------------------------------------------------------------------
        // Ajukan, setujui, tolak — BE-ACC-P2-006
        // ------------------------------------------------------------------

        public Task<AccountingServiceResult<PeriodClosingApprovalResponse>> SubmitClosingAsync(
            Guid accountingPeriodId,
            SubmitPeriodClosingRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
            => JalankanBerkunciAsync(
                accountingPeriodId,
                () => AjukanPenutupanAsync(accountingPeriodId, request, actorUserId, ct),
                ct);

        public Task<AccountingServiceResult<PeriodClosingApprovalResponse>> ApproveClosingAsync(
            Guid accountingPeriodId,
            int tingkat,
            ApprovePeriodClosingRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
            => JalankanBerkunciAsync(
                accountingPeriodId,
                () => SetujuiPenutupanAsync(accountingPeriodId, tingkat, request, actorUserId, ct),
                ct);

        public Task<AccountingServiceResult<PeriodClosingApprovalResponse>> RejectClosingAsync(
            Guid accountingPeriodId,
            int tingkat,
            RejectPeriodClosingRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
            => JalankanBerkunciAsync(
                accountingPeriodId,
                () => TolakPenutupanAsync(accountingPeriodId, tingkat, request, actorUserId, ct),
                ct);

        /// <summary>
        /// Mengajukan penutupan periode. Periode berpindah <c>Open</c> ke
        /// <c>PendingClosingApproval</c>.
        /// </summary>
        /// <remarks>
        /// Penghalang dihitung ulang <b>di sini</b>, bukan dipercaya dari daftar periksa yang
        /// dilihat pengguna beberapa menit lalu. Perhitungannya memakai
        /// <see cref="HitungJurnalBelumDisahkanAsync(ApplicationDbContext, Guid, CancellationToken)"/>
        /// yang sama persis dengan yang dipakai daftar periksa, supaya keduanya tidak mungkin
        /// berselisih.
        /// </remarks>
        private async Task<AccountingServiceResult<PeriodClosingApprovalResponse>> AjukanPenutupanAsync(
            Guid accountingPeriodId,
            SubmitPeriodClosingRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard
                .PeriksaAsync<PeriodClosingApprovalResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var periode = await _db.Set<AccAccountingPeriod>()
                .FirstOrDefaultAsync(x => x.Id == accountingPeriodId && !x.IsDelete, ct);

            if (periode is null) return TidakDitemukan();

            if (periode.PeriodStatus != AccountingPeriodStatus.Open)
            {
                return Gagal(
                    StatusCodes.Status409Conflict,
                    $"Periode {NamaPeriode(periode)} tidak dalam keadaan terbuka.");
            }

            // Acceptance (1) — penghalang menahan pengajuan.
            var jurnalBelumDisahkan = await HitungJurnalBelumDisahkanAsync(_db, accountingPeriodId, ct);
            if (jurnalBelumDisahkan > 0)
            {
                return Gagal(
                    StatusCodes.Status409Conflict,
                    $"Masih ada {jurnalBelumDisahkan} jurnal yang belum disahkan.");
            }

            var kejadianGagal = await HitungKejadianAsync(_db, periode, AccountingEventStatus.Gagal, ct);
            if (kejadianGagal > 0)
            {
                return Gagal(StatusCodes.Status409Conflict, PesanKejadianGagal(kejadianGagal));
            }

            var rekonsiliasi = await AccControlAccountReconciliationService
                .HitungRekonsiliasiSubledgerAsync(_db, periode, ct);
            if (rekonsiliasi.ReconciliationState == SubledgerReconciliationState.BelumBersih)
            {
                return Gagal(
                    StatusCodes.Status409Conflict,
                    $"Rekonsiliasi saldo subledger periode {NamaPeriode(periode)} belum bersih: {rekonsiliasi.StateMessage}");
            }

            var sekarang = DateTime.UtcNow;
            var jumlahTingkat = await MulaiPutaranAsync(periode, actorUserId, sekarang, ct);

            var riwayat = await CatatTindakanAsync(
                periode, PeriodClosingAction.Submitted, actorUserId, request.Note, null, sekarang, ct);

            periode.PeriodStatus = AccountingPeriodStatus.PendingClosingApproval;
            periode.ClosingSubmittedBy = actorUserId;
            periode.ClosingSubmittedAt = riwayat.ActionAt;
            periode.UpdateDateTime = DateTime.UtcNow;
            periode.UpdateBy = actorUserId;

            await _db.SaveChangesAsync(ct);

            return AccountingServiceResult<PeriodClosingApprovalResponse>.Ok(
                await PetakanBernamaAsync(riwayat, ct),
                jumlahTingkat > 1
                    ? $"Penutupan periode {NamaPeriode(periode)} berhasil diajukan dan membutuhkan {jumlahTingkat} tingkat persetujuan."
                    : $"Penutupan periode {NamaPeriode(periode)} berhasil diajukan dan menunggu persetujuan.");
        }

        /// <summary>
        /// Menyetujui penutupan. Periode berpindah <c>PendingClosingApproval</c> ke
        /// <c>SoftClosed</c>.
        /// </summary>
        /// <remarks>
        /// <b>Prinsip empat mata ditegakkan di sini</b> (<c>ACC-DEC-052</c>, meneruskan
        /// <c>ACC-DEC-016</c>): penyetuju tidak boleh orang yang mengajukan. Diperiksa terhadap
        /// <c>ClosingSubmittedBy</c> yang tersimpan, bukan terhadap isian permintaan — kalau
        /// dibaca dari permintaan, siapa pun dapat mengaku bukan pengaju.
        /// </remarks>
        private async Task<AccountingServiceResult<PeriodClosingApprovalResponse>> SetujuiPenutupanAsync(
            Guid accountingPeriodId,
            int tingkat,
            ApprovePeriodClosingRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard
                .PeriksaAsync<PeriodClosingApprovalResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var periode = await _db.Set<AccAccountingPeriod>()
                .FirstOrDefaultAsync(x => x.Id == accountingPeriodId && !x.IsDelete, ct);

            if (periode is null) return TidakDitemukan();

            if (periode.PeriodStatus != AccountingPeriodStatus.PendingClosingApproval)
            {
                return Gagal(
                    StatusCodes.Status409Conflict,
                    $"Periode {NamaPeriode(periode)} tidak sedang menunggu persetujuan penutupan.");
            }

            var jumlahTingkat = await JumlahTingkatPutaranAsync(periode, ct);

            var tingkatTidakSesuai = PeriksaTingkat(periode, tingkat, jumlahTingkat);
            if (tingkatTidakSesuai is not null) return tingkatTidakSesuai;

            // Acceptance (2) — penyetuju bukan pengaju.
            if (periode.ClosingSubmittedBy == actorUserId)
            {
                return Gagal(
                    StatusCodes.Status403Forbidden,
                    "Penutupan tidak dapat disetujui oleh orang yang mengajukannya.");
            }

            if (periode.ClosingApprovalRound > 0)
            {
                var persetujuanSendiri = await _db.Set<AccPeriodClosingApproval>()
                    .AsNoTracking()
                    .Where(x => x.AccountingPeriodId == periode.Id
                                && !x.IsDelete
                                && x.Action == PeriodClosingAction.Approved
                                && x.ApprovalRound == periode.ClosingApprovalRound
                                && x.ActionBy == actorUserId)
                    .Select(x => new { x.ApprovalLevel })
                    .FirstOrDefaultAsync(ct);

                if (persetujuanSendiri is not null)
                {
                    return Gagal(
                        StatusCodes.Status403Forbidden,
                        $"Anda sudah menyetujui penutupan periode ini di tingkat {persetujuanSendiri.ApprovalLevel ?? 1}. Setiap tingkat harus disetujui orang yang berbeda.");
                }
            }

            var sekarang = DateTime.UtcNow;

            var riwayat = await CatatTindakanAsync(
                periode, PeriodClosingAction.Approved, actorUserId, request.Note, tingkat, sekarang, ct);

            string pesan;

            if (tingkat < jumlahTingkat)
            {
                periode.CurrentClosingApprovalLevel = tingkat + 1;
                pesan = $"Penutupan periode {NamaPeriode(periode)} disetujui di tingkat {tingkat} dari {jumlahTingkat}. Menunggu persetujuan tingkat {tingkat + 1}.";
            }
            else
            {
                periode.PeriodStatus = AccountingPeriodStatus.SoftClosed;
                periode.ClosedBy = actorUserId;
                periode.ClosedAt = riwayat.ActionAt;
                periode.CurrentClosingApprovalLevel = null;
                pesan = jumlahTingkat > 1
                    ? $"Penutupan periode {NamaPeriode(periode)} disetujui di tingkat {jumlahTingkat} dari {jumlahTingkat}; periode menjadi tutup sementara."
                    : $"Penutupan periode {NamaPeriode(periode)} disetujui; periode menjadi tutup sementara.";
            }

            periode.UpdateDateTime = DateTime.UtcNow;
            periode.UpdateBy = actorUserId;

            await _db.SaveChangesAsync(ct);

            return AccountingServiceResult<PeriodClosingApprovalResponse>.Ok(
                await PetakanBernamaAsync(riwayat, ct),
                pesan);
        }

        /// <summary>
        /// Menolak penutupan. Periode <b>kembali</b> ke <c>Open</c>, dan alasan tertulis wajib.
        /// </summary>
        /// <remarks>
        /// Pengembalian ke <c>Open</c>, bukan ke keadaan menggantung, disengaja: periode yang
        /// ditolak harus dapat diperbaiki lalu diajukan ulang. <c>ClosingSubmittedBy</c>
        /// dikosongkan supaya putaran pengajuan berikutnya dinilai dari nol — kalau tidak,
        /// pengaju lama akan terus terhitung sebagai pengaju walau yang mengajukan ulang orang
        /// lain.
        /// </remarks>
        private async Task<AccountingServiceResult<PeriodClosingApprovalResponse>> TolakPenutupanAsync(
            Guid accountingPeriodId,
            int tingkat,
            RejectPeriodClosingRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard
                .PeriksaAsync<PeriodClosingApprovalResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            // Acceptance (3) — alasan wajib. Diperiksa lebih dahulu supaya permintaan tanpa
            // alasan ditolak 400 tanpa menyentuh apa pun.
            var alasan = request.Reason?.Trim();
            if (string.IsNullOrWhiteSpace(alasan))
            {
                return Gagal(StatusCodes.Status400BadRequest, "Alasan penolakan wajib diisi.");
            }

            var periode = await _db.Set<AccAccountingPeriod>()
                .FirstOrDefaultAsync(x => x.Id == accountingPeriodId && !x.IsDelete, ct);

            if (periode is null) return TidakDitemukan();

            if (periode.PeriodStatus != AccountingPeriodStatus.PendingClosingApproval)
            {
                return Gagal(
                    StatusCodes.Status409Conflict,
                    $"Periode {NamaPeriode(periode)} tidak sedang menunggu persetujuan penutupan.");
            }

            var jumlahTingkat = await JumlahTingkatPutaranAsync(periode, ct);

            var tingkatTidakSesuai = PeriksaTingkat(periode, tingkat, jumlahTingkat);
            if (tingkatTidakSesuai is not null) return tingkatTidakSesuai;

            var riwayat = await CatatTindakanAsync(
                periode, PeriodClosingAction.Rejected, actorUserId, alasan, tingkat, DateTime.UtcNow, ct);

            periode.PeriodStatus = AccountingPeriodStatus.Open;
            periode.ClosingSubmittedBy = null;
            periode.ClosingSubmittedAt = null;
            periode.CurrentClosingApprovalLevel = null;
            periode.LastReasonNote = alasan;
            periode.UpdateDateTime = DateTime.UtcNow;
            periode.UpdateBy = actorUserId;

            await _db.SaveChangesAsync(ct);

            return AccountingServiceResult<PeriodClosingApprovalResponse>.Ok(
                await PetakanBernamaAsync(riwayat, ct),
                jumlahTingkat > 1
                    ? $"Penutupan periode {NamaPeriode(periode)} ditolak di tingkat {tingkat} dari {jumlahTingkat}; periode kembali terbuka."
                    : $"Penutupan periode {NamaPeriode(periode)} ditolak; periode kembali terbuka.");
        }

        /// <summary>
        /// Riwayat penutupan sebuah periode, urut menurut nomor tindakan.
        /// </summary>
        /// <remarks>
        /// Periode yang ditutup sebelum Phase 2 berdiri mengembalikan daftar kosong, dan itu
        /// <b>benar</b> — mereka ditutup ketika aturan persetujuannya memang belum ada
        /// (ACC-STATE-0.2 catatan kompatibilitas). Daftar kosong bukan tanda data janggal.
        /// </remarks>
        public async Task<AccountingServiceResult<List<PeriodClosingApprovalResponse>>> GetClosingHistoryAsync(
            Guid accountingPeriodId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard
                .PeriksaAsync<List<PeriodClosingApprovalResponse>>(_db, ct);
            if (penjaga is not null) return penjaga;

            var ada = await _db.Set<AccAccountingPeriod>()
                .AnyAsync(x => x.Id == accountingPeriodId && !x.IsDelete, ct);

            if (!ada)
            {
                return AccountingServiceResult<List<PeriodClosingApprovalResponse>>.Fail(
                    StatusCodes.Status404NotFound, "Periode akuntansi tidak ditemukan.");
            }

            var isi = await _db.Set<AccPeriodClosingApproval>()
                .AsNoTracking()
                .Where(x => x.AccountingPeriodId == accountingPeriodId && !x.IsDelete)
                .OrderBy(x => x.ActionSequence)
                .Select(x => new PeriodClosingApprovalResponse
                {
                    Id = x.Id,
                    AccountingPeriodId = x.AccountingPeriodId,
                    ActionSequence = x.ActionSequence,
                    Action = x.Action,
                    ActionBy = x.ActionBy,
                    ActionAt = x.ActionAt,
                    ActionNote = x.ActionNote,
                    ApprovalRound = x.ApprovalRound,
                    ApprovalLevel = x.ApprovalLevel
                })
                .ToListAsync(ct);

            var namaPelaku = await AmbilNamaAktorAsync(isi.Select(x => (Guid?)x.ActionBy), ct);

            foreach (var baris in isi)
            {
                baris.ActionByName = NamaAktor(namaPelaku, baris.ActionBy);
            }

            return AccountingServiceResult<List<PeriodClosingApprovalResponse>>.Ok(
                isi,
                isi.Count == 0
                    ? "Periode ini belum memiliki riwayat penutupan."
                    : $"{isi.Count} riwayat penutupan ditemukan.");
        }

        /// <summary>
        /// Menulis satu baris riwayat penutupan dengan nomor urut berikutnya.
        /// </summary>
        /// <remarks>
        /// Nomor urut dihitung dari baris yang sudah ada, lalu dijaga unique index
        /// <c>(AccountingPeriodId, ActionSequence)</c> di database. Dua pengajuan bersamaan
        /// menghasilkan nomor yang sama, dan yang kedua ditolak database — bukan saling menimpa.
        /// </remarks>
        private async Task<AccPeriodClosingApproval> CatatTindakanAsync(
            AccAccountingPeriod periode,
            PeriodClosingAction tindakan,
            Guid actorUserId,
            string? catatan,
            int? tingkat,
            DateTime sekarang,
            CancellationToken ct)
        {
            var nomorTerakhir = await _db.Set<AccPeriodClosingApproval>()
                .Where(x => x.AccountingPeriodId == periode.Id && !x.IsDelete)
                .Select(x => (int?)x.ActionSequence)
                .MaxAsync(ct) ?? 0;

            var baris = new AccPeriodClosingApproval
            {
                Id = Guid.NewGuid(),
                AccountingPeriodId = periode.Id,
                ActionSequence = nomorTerakhir + 1,
                Action = tindakan,
                ActionBy = actorUserId,
                ActionAt = sekarang,
                ActionNote = string.IsNullOrWhiteSpace(catatan) ? null : catatan.Trim(),
                ApprovalRound = periode.ClosingApprovalRound,
                ApprovalLevel = tingkat,
                CreateDateTime = sekarang,
                CreateBy = actorUserId
            };

            _db.Set<AccPeriodClosingApproval>().Add(baris);

            return baris;
        }

        private static AccountingServiceResult<PeriodClosingApprovalResponse> TidakDitemukan()
            => AccountingServiceResult<PeriodClosingApprovalResponse>.Fail(
                StatusCodes.Status404NotFound, "Periode akuntansi tidak ditemukan.");

        private static AccountingServiceResult<PeriodClosingApprovalResponse> Gagal(
            int kode, string pesan)
            => AccountingServiceResult<PeriodClosingApprovalResponse>.Fail(kode, pesan);

        private static PeriodClosingApprovalResponse Petakan(AccPeriodClosingApproval x, string? namaPelaku) => new()
        {
            Id = x.Id,
            AccountingPeriodId = x.AccountingPeriodId,
            ActionSequence = x.ActionSequence,
            Action = x.Action,
            ActionBy = x.ActionBy,
            ActionAt = x.ActionAt,
            ActionNote = x.ActionNote,
            ApprovalRound = x.ApprovalRound,
            ApprovalLevel = x.ApprovalLevel,
            ActionByName = namaPelaku
        };

        private async Task<PeriodClosingApprovalResponse> PetakanBernamaAsync(
            AccPeriodClosingApproval riwayat,
            CancellationToken ct)
        {
            var namaPelaku = await AmbilNamaAktorAsync(new Guid?[] { riwayat.ActionBy }, ct);
            return Petakan(riwayat, NamaAktor(namaPelaku, riwayat.ActionBy));
        }

        private async Task<AccountingServiceResult<PeriodClosingApprovalResponse>> JalankanBerkunciAsync(
            Guid accountingPeriodId,
            Func<Task<AccountingServiceResult<PeriodClosingApprovalResponse>>> kerja,
            CancellationToken ct)
        {
            var kepala = await _db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == accountingPeriodId && !x.IsDelete, ct);

            await using var transaksi = await _db.Database.BeginTransactionAsync(ct);

            if (_db.Database.IsNpgsql())
            {
                await _db.Database.ExecuteSqlRawAsync(
                    "SELECT pg_advisory_xact_lock(hashtext({0}));",
                    [$"ACC_PERIODE_{accountingPeriodId:N}"],
                    ct);
            }

            AccountingServiceResult<PeriodClosingApprovalResponse> hasil;

            try
            {
                hasil = await kerja();
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                await transaksi.RollbackAsync(ct);
                _db.ChangeTracker.Clear();
                return Gagal(
                    StatusCodes.Status409Conflict,
                    $"Penutupan periode {(kepala is null ? "ini" : NamaPeriode(kepala))} baru saja diubah pengguna lain. Muat ulang halaman.");
            }

            if (hasil.Success)
                await transaksi.CommitAsync(ct);
            else
                await transaksi.RollbackAsync(ct);

            return hasil;
        }

        private async Task<int> MulaiPutaranAsync(
            AccAccountingPeriod periode,
            Guid pelaku,
            DateTime sekarang,
            CancellationToken ct)
        {
            var jumlahTingkat = await AccJournalApprovalRuleService.TentukanJumlahTingkatProsesAsync(
                _db,
                periode.LegalEntityId,
                ApprovalLevelProcess.PeriodClosing,
                ct);

            periode.ClosingApprovalRound += 1;
            periode.CurrentClosingApprovalLevel = 1;

            _db.Set<AccPeriodClosingApprovalRound>().Add(new AccPeriodClosingApprovalRound
            {
                Id = Guid.NewGuid(),
                AccountingPeriodId = periode.Id,
                RoundNumber = periode.ClosingApprovalRound,
                RequiredApprovalLevels = jumlahTingkat,
                SubmittedBy = pelaku,
                SubmittedAt = sekarang,
                CreateBy = pelaku,
                CreateDateTime = sekarang
            });

            return jumlahTingkat;
        }

        private async Task<int> JumlahTingkatPutaranAsync(AccAccountingPeriod periode, CancellationToken ct)
        {
            if (periode.ClosingApprovalRound <= 0) return 1;

            var jumlahTingkat = await _db.Set<AccPeriodClosingApprovalRound>()
                .AsNoTracking()
                .Where(x => x.AccountingPeriodId == periode.Id
                            && !x.IsDelete
                            && x.RoundNumber == periode.ClosingApprovalRound)
                .Select(x => (int?)x.RequiredApprovalLevels)
                .FirstOrDefaultAsync(ct);

            return jumlahTingkat ?? 1;
        }

        private static AccountingServiceResult<PeriodClosingApprovalResponse>? PeriksaTingkat(
            AccAccountingPeriod periode,
            int tingkat,
            int jumlahTingkat)
        {
            var tingkatBerjalan = periode.CurrentClosingApprovalLevel ?? 1;
            var nama = NamaPeriode(periode);

            if (tingkat > jumlahTingkat)
            {
                return Gagal(
                    StatusCodes.Status409Conflict,
                    $"Penutupan periode {nama} hanya membutuhkan {jumlahTingkat} tingkat persetujuan.");
            }

            if (tingkat < tingkatBerjalan)
            {
                return Gagal(
                    StatusCodes.Status409Conflict,
                    $"Penutupan periode {nama} sudah berpindah ke tingkat {tingkatBerjalan} dari {jumlahTingkat}. Muat ulang halaman.");
            }

            if (tingkat > tingkatBerjalan)
            {
                return Gagal(
                    StatusCodes.Status409Conflict,
                    $"Penutupan periode {nama} belum sampai di tingkat {tingkat}; saat ini menunggu tingkat {tingkatBerjalan} dari {jumlahTingkat}. Muat ulang halaman.");
            }

            return null;
        }

        private static PeriodClosingApprovalProgressResponse SusunKemajuanPersetujuan(
            AccAccountingPeriod periode,
            List<AccPeriodClosingApprovalRound> putaran,
            List<AccPeriodClosingApproval> riwayat,
            IReadOnlyDictionary<Guid, string?> namaAktor)
        {
            var menunggu = periode.PeriodStatus == AccountingPeriodStatus.PendingClosingApproval;
            int? tingkatBerjalan = menunggu ? periode.CurrentClosingApprovalLevel ?? 1 : null;

            var putaranBerjalan = periode.ClosingApprovalRound > 0
                ? putaran.FirstOrDefault(x => x.RoundNumber == periode.ClosingApprovalRound)
                : null;

            var daftarPutaran = putaran
                .Select(p =>
                {
                    var riwayatPutaran = riwayat.Where(x => x.ApprovalRound == p.RoundNumber).ToList();
                    var penolakan = riwayatPutaran.LastOrDefault(x => x.Action == PeriodClosingAction.Rejected);
                    var masihMenunggu = menunggu && p.RoundNumber == periode.ClosingApprovalRound;

                    var tingkat = Enumerable.Range(1, Math.Max(p.RequiredApprovalLevels, 1))
                        .Select(t =>
                        {
                            var setuju = riwayatPutaran.FirstOrDefault(x =>
                                x.Action == PeriodClosingAction.Approved && x.ApprovalLevel == t);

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
                        : tingkat.All(x => x.State == JournalApprovalLevelState.Approved)
                            ? JournalApprovalRoundOutcome.Approved
                            : JournalApprovalRoundOutcome.InProgress;

                    return new PeriodClosingApprovalRoundResponse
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
                        RejectionReason = penolakan?.ActionNote,
                        Levels = tingkat
                    };
                })
                .ToList();

            int? jumlahTingkat = putaranBerjalan is not null
                ? putaranBerjalan.RequiredApprovalLevels
                : periode.PeriodStatus is AccountingPeriodStatus.PendingClosingApproval
                    or AccountingPeriodStatus.SoftClosed
                    or AccountingPeriodStatus.Closed
                    ? 1
                    : null;

            return new PeriodClosingApprovalProgressResponse
            {
                CurrentRound = periode.ClosingApprovalRound,
                CurrentLevel = tingkatBerjalan,
                RequiredLevels = jumlahTingkat,
                HasSnapshot = putaranBerjalan is not null,
                Rounds = daftarPutaran
            };
        }

        private static PeriodClosingApprovalLevelResponse KeadaanTingkat(
            int tingkat,
            JournalApprovalLevelState keadaan,
            AccPeriodClosingApproval? tindakan,
            IReadOnlyDictionary<Guid, string?> namaAktor)
            => new()
            {
                Level = tingkat,
                State = keadaan,
                StateName = NamaKeadaanTingkat(keadaan),
                ActionBy = tindakan?.ActionBy,
                ActionByName = NamaAktor(namaAktor, tindakan?.ActionBy),
                ActionAt = tindakan?.ActionAt,
                Note = tindakan?.ActionNote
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
            _ => "Berjalan"
        };

        private static List<string> TindakanTersedia(
            AccAccountingPeriod periode,
            PeriodClosingActorPermissions izin,
            bool dapatDiajukan,
            bool sudahMenyetujuiPutaranIni)
        {
            var tindakan = new List<string>();

            var menunggu = periode.PeriodStatus == AccountingPeriodStatus.PendingClosingApproval;
            var pengaju = izin.ActorUserId != Guid.Empty && periode.ClosingSubmittedBy == izin.ActorUserId;
            var bolehTingkatBerjalan = izin.BolehTingkat(periode.CurrentClosingApprovalLevel ?? 1);

            if (dapatDiajukan && izin.CanClose) tindakan.Add("submit");
            if (menunggu && bolehTingkatBerjalan && !pengaju && !sudahMenyetujuiPutaranIni) tindakan.Add("approve");
            if (menunggu && bolehTingkatBerjalan) tindakan.Add("reject");

            return tindakan;
        }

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

        // ------------------------------------------------------------------
        // Dipakai bersama BE-ACC-P2-006
        // ------------------------------------------------------------------

        /// <summary>
        /// Menghitung jurnal periode ini yang belum disahkan. Dibuat <c>public static</c> supaya
        /// jalur pengajuan penutupan <c>BE-ACC-P2-006</c> memakai perhitungan yang sama persis
        /// dengan yang ditampilkan daftar periksa, tanpa registrasi DI baru.
        /// </summary>
        /// <remarks>
        /// Kalau kedua jalur menghitung sendiri-sendiri, cepat atau lambat keduanya berselisih —
        /// dan pengguna akan melihat daftar periksa bersih tetapi pengajuannya ditolak `409`.
        /// </remarks>
        public static Task<int> HitungJurnalBelumDisahkanAsync(
            ApplicationDbContext db,
            Guid accountingPeriodId,
            CancellationToken ct = default)
            => db.Set<AccJournal>()
                .AsNoTracking()
                .CountAsync(x => !x.IsDelete
                                 && x.AccountingPeriodId == accountingPeriodId
                                 && (StatusBelumDisahkan.Contains(x.JournalStatus)
                                     || (x.JournalStatus == JournalStatus.Rejected
                                         && db.Set<AccAccountingEvent>().Any(
                                             e => e.JournalId == x.Id && !e.IsDelete))), ct);

        public static async Task<int> HitungKejadianAsync(
            ApplicationDbContext db,
            AccAccountingPeriod periode,
            AccountingEventStatus status,
            CancellationToken ct = default)
        {
            var awal = periode.StartDate.Date;
            var akhir = periode.EndDate.Date;
            var badanHukum = periode.LegalEntityId;

            var jumlah = await db.Set<AccAccountingEvent>()
                .AsNoTracking()
                .CountAsync(x => !x.IsDelete
                                 && x.LegalEntityId == badanHukum
                                 && x.EventStatus == status
                                 && x.AccountingDate >= awal
                                 && x.AccountingDate <= akhir, ct);

            if (status != AccountingEventStatus.Gagal) return jumlah;

            return jumlah + await HitungKejadianGagalLimpahanAsync(db, periode, ct);
        }

        private static async Task<int> HitungKejadianGagalLimpahanAsync(
            ApplicationDbContext db,
            AccAccountingPeriod periode,
            CancellationToken ct)
        {
            var awal = periode.StartDate.Date;
            var badanHukum = periode.LegalEntityId;

            var kejadian = await db.Set<AccAccountingEvent>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.LegalEntityId == badanHukum
                            && x.EventStatus == AccountingEventStatus.Gagal
                            && x.AccountingDate < awal)
                .Select(x => new { x.AccountingDate, x.EventTypeId })
                .ToListAsync(ct);

            if (kejadian.Count == 0) return 0;

            var daftarPeriode = await db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == badanHukum && x.StartDate <= periode.EndDate)
                .OrderBy(x => x.StartDate)
                .ToListAsync(ct);

            var idJenis = kejadian
                .Where(x => x.EventTypeId.HasValue)
                .Select(x => x.EventTypeId!.Value)
                .Distinct()
                .ToList();

            var aturanAktif = await db.Set<AccPostingRule>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && x.IsActive
                            && x.LegalEntityId == badanHukum
                            && idJenis.Contains(x.EventTypeId))
                .Select(x => new
                {
                    x.EventTypeId,
                    Kode = x.JournalType != null ? x.JournalType.JournalTypeCode : string.Empty
                })
                .ToListAsync(ct);

            var kodeJenisJurnal = aturanAktif
                .GroupBy(x => x.EventTypeId)
                .ToDictionary(g => g.Key, g => g.First().Kode);

            var limpahan = 0;

            foreach (var item in kejadian)
            {
                var tanggal = item.AccountingDate.Date;

                var periodeTanggal = daftarPeriode.FirstOrDefault(
                    x => x.StartDate.Date <= tanggal && x.EndDate.Date >= tanggal);

                if (periodeTanggal is null) continue;

                var kode = item.EventTypeId.HasValue
                           && kodeJenisJurnal.TryGetValue(item.EventTypeId.Value, out var kodeAturan)
                    ? kodeAturan
                    : string.Empty;

                if (MenerimaJenisJurnal(periodeTanggal, kode)) continue;

                var tujuan = daftarPeriode.FirstOrDefault(
                    x => x.StartDate > periodeTanggal.EndDate && MenerimaJenisJurnal(x, kode));

                if (tujuan?.Id == periode.Id) limpahan++;
            }

            return limpahan;
        }

        private static bool MenerimaJenisJurnal(AccAccountingPeriod periode, string kodeJenisJurnal)
            => AccAccountingPeriodService.AlasanPenolakanJenisJurnal(
                periode.PeriodStatus, periode.PeriodCode, kodeJenisJurnal) is null;

        private static string PesanKejadianGagal(int jumlah)
            => $"Masih ada {jumlah} kejadian keuangan yang gagal diproses. "
               + "Coba ulang atau abaikan dengan alasan dari Kotak Masuk Kejadian.";

        // ------------------------------------------------------------------
        // Pembantu
        // ------------------------------------------------------------------

        private Task<int> HitungJurnalBelumDisahkanAsync(Guid periodeId, CancellationToken ct)
            => HitungJurnalBelumDisahkanAsync(_db, periodeId, ct);

        /// <remarks>
        /// Hanya jurnal <c>Draft</c> yang mungkin belum seimbang — <c>ACC-DEC-025</c> sudah
        /// melarang jurnal tidak seimbang diajukan maupun disahkan. Karena itu butir ini menjadi
        /// peringatan, bukan penghalang: yang belum seimbang pasti masih draft, dan draft sudah
        /// ditahan penghalang pertama.
        /// </remarks>
        private Task<int> HitungJurnalBelumSeimbangAsync(Guid periodeId, CancellationToken ct)
            => _db.Set<AccJournal>()
                .AsNoTracking()
                .CountAsync(x => !x.IsDelete
                                 && x.AccountingPeriodId == periodeId
                                 && x.JournalStatus == JournalStatus.Draft
                                 && x.TotalDebit != x.TotalCredit, ct);

        private static PeriodClosingBlockerResponse Butir(
            string kode,
            string judul,
            string pesan,
            int jumlah,
            bool menahan) => new()
            {
                Code = kode,
                Title = judul,
                Message = pesan,
                Count = jumlah,
                IsBlocking = menahan && jumlah > 0,
                State = PeriodChecklistItemState.Evaluated
            };

        private static PeriodClosingBlockerResponse ButirAlokasiBelumDijalankan(
            AccCostAllocationService.KeadaanAlokasiPeriode alokasi)
        {
            var jumlah = alokasi.JumlahAturanAktif > 0
                         && alokasi.Keadaan is not (CostAllocationPeriodState.Effective
                             or CostAllocationPeriodState.Stale
                             or CostAllocationPeriodState.ReversalInProgress)
                ? alokasi.JumlahAturanAktif
                : 0;

            return Butir(
                KodeAlokasiBelumDijalankan,
                "Alokasi biaya belum dijalankan",
                jumlah > 0
                    ? $"Ada {jumlah} aturan alokasi aktif, tetapi periode ini belum punya jurnal alokasi yang disahkan."
                    : "Alokasi biaya periode ini sudah disahkan atau tidak ada aturan alokasi aktif.",
                jumlah,
                menahan: false);
        }

        private static PeriodClosingBlockerResponse ButirAlokasiUsang(
            AccCostAllocationService.KeadaanAlokasiPeriode alokasi)
        {
            var usang = alokasi.Keadaan == CostAllocationPeriodState.Stale
                ? alokasi.Usang
                : new List<AccCostAllocationService.UnitUsang>();

            var rincian = string.Join("; ", usang.Take(3).Select(x =>
                $"{x.Kode} {x.Nama}: tersimpan "
                + (x.Tersimpan is { } simpan ? AccCostAllocationService.FormatRupiah(simpan) : "belum ada")
                + $", terkini {AccCostAllocationService.FormatRupiah(x.Terkini)}"));

            var sisa = usang.Count > 3 ? $"; dan {usang.Count - 3} unit lain" : string.Empty;

            return Butir(
                KodeAlokasiUsang,
                "Alokasi biaya usang",
                usang.Count > 0
                    ? $"Alokasi usang — {rincian}{sisa}."
                    : "Alokasi biaya periode ini sesuai dengan beban terkini.",
                usang.Count,
                menahan: false);
        }

        private static PeriodClosingBlockerResponse ButirRekonsiliasiSubledger(
            SubledgerComparisonReportResponse rekonsiliasi)
            => rekonsiliasi.ReconciliationState == SubledgerReconciliationState.BelumBerlaku
                ? ButirBelumTersedia(
                    KodeRekonsiliasiSubledger,
                    "Rekonsiliasi saldo subledger",
                    rekonsiliasi.StateMessage,
                    menahan: true,
                    alasan: AccControlAccountReconciliationService.AlasanRekonsiliasiBelumBerlaku(rekonsiliasi))
                : Butir(
                    KodeRekonsiliasiSubledger,
                    "Rekonsiliasi saldo subledger",
                    rekonsiliasi.StateMessage,
                    rekonsiliasi.BlockingCount,
                    menahan: true);

        private static PeriodClosingBlockerResponse ButirBelumTersedia(
            string kode,
            string judul,
            string pesan,
            bool menahan,
            string? alasan = null) => new()
            {
                Code = kode,
                Title = judul,
                Message = pesan,

                // Nol, dan sengaja TIDAK menahan apa pun. Butir yang tidak dapat diperiksa tidak
                // boleh menahan penutupan atas dasar tebakan; yang wajib dilakukan adalah
                // menyatakannya terang-terangan lewat State dan IsComplete.
                Count = 0,
                IsBlocking = false,
                State = PeriodChecklistItemState.NotYetAvailable,
                UnavailableReason = alasan ?? MenungguKotakMasukKejadian
            };

        private static string NamaPeriode(AccAccountingPeriod periode)
            => $"{NamaBulan[periode.PeriodMonth - 1]} "
               + periode.FiscalYear.ToString(CultureInfo.InvariantCulture);
    }
}

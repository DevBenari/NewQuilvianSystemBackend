using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingEvent.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingEvent.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.JournalType.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.JournalType.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.RecurringJournal.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using System.Globalization;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Services
{
    /// <summary>
    /// Jurnal: penyimpanan draft, penomoran, dan daur hidup persetujuan.
    ///
    /// Cakupan `BE-ACC-010` (simpan, ubah, hapus, nomor) dan `BE-ACC-011` (`submit`, `approve`,
    /// `reject`, `post`). Pembalikan dan penyesuaian adalah `BE-ACC-013`.
    /// </summary>
    /// <remarks>
    /// Seluruh aturan `ACC-VALIDATION-0.2` bagian 3 ditegakkan di service ini, bukan di
    /// controller, supaya jalur tulis mana pun melewatinya. Keseimbangan debit-kredit
    /// <b>tidak</b> termasuk: `ACC-DEC-025` mengizinkan draft timpang disimpan, dan
    /// keseimbangan baru menggigit saat pengajuan pada `BE-ACC-011`.
    /// </remarks>
    public class AccJournalService
    {
        private readonly ApplicationDbContext _db;

        public AccJournalService(ApplicationDbContext db)
        {
            _db = db;
        }

        /// <summary>Awalan kunci deret nomor jurnal pada <see cref="AccNumberSeries"/>.</summary>
        private const string AwalanKunciDeret = "ACC_JOURNAL_";

        /// <summary>
        /// Nomor jurnal direset tiap bulan akuntansi, sesuai bentuk
        /// <c>{prefix}/{yyyy}/{MM}/{00001}</c> yang memuat bulan di dalam nomornya.
        /// </summary>
        private const string KebijakanReset = "MONTHLY";

        /// <summary>Lebar urutan pada nomor jurnal — lima angka, contoh <c>00001</c>.</summary>
        private const int LebarUrutan = 5;

        /// <summary>
        /// Kode jenis jurnal penutup tahun. Sama dengan <c>AccYearEndClosingService</c>; di sini
        /// hanya dipakai bersama bentuk barisnya, tidak pernah sendirian (lihat
        /// <see cref="BerasalDariJalurOtomatisAsync"/>).
        /// </summary>
        private const string KodeJenisTutupTahun = "JT";

        private const string KodeJenisAlokasi = "JA";

        public const string PesanJenisAlokasiManual = "Jenis jurnal JA hanya dibentuk dari layar Alokasi Biaya.";

        public static bool JenisJurnalAlokasi(string? kodeJenis)
            => string.Equals(kodeJenis?.Trim(), KodeJenisAlokasi, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// Sebutan jalur Form Jurnal pada kalimat penolakan control account:
        /// "... hanya dapat dicatat lewat kejadian akuntansi, bukan jurnal manual."
        /// (<c>ACC-VALIDATION-0.7</c> bagian 3b).
        /// </summary>
        public const string JalurJurnalManual = "jurnal manual";

        /// <summary>Sebutan jalur penyesuaian <c>JP</c> pada kalimat penolakan control account.</summary>
        public const string JalurJurnalPenyesuaian = "jurnal penyesuaian";

        /// <summary>
        /// Nama unique index parsial <c>AccJournal (ReversalOfJournalId)</c> — penjaga database
        /// pembalikan ganda (`BE-ACC-P2-031`). Wajib sama persis dengan
        /// <c>HasDatabaseName</c> pada <c>AccJournalConfiguration</c>, karena
        /// <see cref="ReverseAsync"/> mengenali pelanggarannya lewat nama ini.
        /// </summary>
        public const string NamaIndexPembalikTunggal = "IX_AccJournal_ReversalOfJournalId";

        /// <summary>Sebutan jalur template berulang pada kalimat penolakan control account.</summary>
        public const string JalurTemplateBerulang = "template jurnal berulang";

        private static readonly string[] NamaBulan =
        {
            "Januari", "Februari", "Maret", "April", "Mei", "Juni",
            "Juli", "Agustus", "September", "Oktober", "November", "Desember"
        };

        // ------------------------------------------------------------------
        // Baca
        // ------------------------------------------------------------------

        public async Task<AccountingServiceResult<PagedResult<JournalListResponse>>> GetPagedAsync(
            JournalPagedQuery query,
            Guid actorUserId,
            JournalActorPermissions? izin = null,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard
                .PeriksaAsync<PagedResult<JournalListResponse>>(_db, ct);
            if (penjaga is not null) return penjaga;

            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize is < 1 or > 200 ? 25 : query.PageSize;

            IQueryable<AccJournal> q = _db.Set<AccJournal>()
                .AsNoTracking()
                .Where(x => !x.IsDelete);

            if (query.LegalEntityId.HasValue)
                q = q.Where(x => x.LegalEntityId == query.LegalEntityId.Value);

            if (query.JournalTypeId.HasValue)
                q = q.Where(x => x.JournalTypeId == query.JournalTypeId.Value);

            if (query.JournalStatus.HasValue)
                q = q.Where(x => x.JournalStatus == query.JournalStatus.Value);

            if (query.DateFrom.HasValue)
            {
                var dari = query.DateFrom.Value.Date;
                q = q.Where(x => x.AccountingDate >= dari);
            }

            if (query.DateTo.HasValue)
            {
                var sampai = query.DateTo.Value.Date;
                q = q.Where(x => x.AccountingDate <= sampai);
            }

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var cari = query.Search.Trim().ToLower();
                q = q.Where(x => x.JournalNumber.ToLower().Contains(cari)
                              || x.Description.ToLower().Contains(cari));
            }

            if (query.AwaitingMyAction == true)
            {
                var hak = izin ?? JournalActorPermissions.Kosong;
                var tingkatDipegang = new[] { 1, 2, 3 }.Where(hak.BolehTingkat).ToList();

                if (actorUserId == Guid.Empty || tingkatDipegang.Count == 0)
                {
                    q = q.Where(x => false);
                }
                else
                {
                    q = q.Where(x => x.JournalStatus == JournalStatus.PendingApproval
                                     && x.CreateBy != actorUserId
                                     && tingkatDipegang.Contains(x.CurrentApprovalLevel ?? 1)
                                     && !(x.ApprovalRound > 0
                                          && x.Approvals.Any(a => !a.IsDelete
                                                                  && a.ApprovalAction == JournalApprovalAction.Approved
                                                                  && a.ApprovalRound == x.ApprovalRound
                                                                  && a.ActionBy == actorUserId)));
                }
            }

            var menurun = !string.Equals(query.SortDirection, "asc", StringComparison.OrdinalIgnoreCase);

            q = (query.SortBy?.ToLowerInvariant()) switch
            {
                "journalnumber" => menurun ? q.OrderByDescending(x => x.JournalNumber) : q.OrderBy(x => x.JournalNumber),
                "createdatetime" => menurun ? q.OrderByDescending(x => x.CreateDateTime) : q.OrderBy(x => x.CreateDateTime),
                _ => menurun
                    ? q.OrderByDescending(x => x.AccountingDate).ThenByDescending(x => x.JournalNumber)
                    : q.OrderBy(x => x.AccountingDate).ThenBy(x => x.JournalNumber)
            };

            var total = await q.CountAsync(ct);

            var items = await q
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new JournalListResponse
                {
                    Id = x.Id,
                    JournalNumber = x.JournalNumber,
                    AccountingDate = x.AccountingDate,
                    JournalTypeId = x.JournalTypeId,
                    JournalTypeName = x.JournalType != null ? x.JournalType.JournalTypeName : string.Empty,
                    Description = x.Description,
                    JournalStatus = x.JournalStatus,
                    TotalDebit = x.TotalDebit,
                    TotalCredit = x.TotalCredit,
                    CurrentApprovalLevel = x.JournalStatus == JournalStatus.PendingApproval
                        ? (int?)(x.CurrentApprovalLevel ?? 1)
                        : (int?)null,
                    RequiredApprovalLevels = x.JournalStatus == JournalStatus.PendingApproval
                        ? (int?)(_db.Set<AccJournalApprovalRound>()
                               .Where(r => r.JournalId == x.Id && !r.IsDelete && r.RoundNumber == x.ApprovalRound)
                               .Select(r => (int?)r.RequiredApprovalLevels)
                               .FirstOrDefault() ?? 1)
                        : (int?)null
                })
                .ToListAsync(ct);

            var hasil = new PagedResult<JournalListResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = total,
                TotalPage = pageSize == 0 ? 0 : (int)Math.Ceiling(total / (double)pageSize),
                Items = items
            };

            return AccountingServiceResult<PagedResult<JournalListResponse>>.Ok(
                hasil, "Daftar jurnal berhasil diambil.");
        }

        public async Task<AccountingServiceResult<JournalDetailResponse>> GetByIdAsync(
            Guid id,
            Guid actorUserId,
            JournalActorPermissions? izin = null,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var jurnal = await MuatLengkapAsync(id, lacak: false, ct);

            return jurnal is null
                ? TidakDitemukan<JournalDetailResponse>()
                : AccountingServiceResult<JournalDetailResponse>.Ok(
                    await PetakanRincianAsync(jurnal, actorUserId, izin, ct),
                    "Rincian jurnal berhasil diambil.");
        }

        // ------------------------------------------------------------------
        // Tulis
        // ------------------------------------------------------------------

        /// <remarks>
        /// Acceptance (1), (2), (5), (6), (7), dan (8) `BE-ACC-010` bertemu di method ini.
        /// Urutannya disengaja: seluruh pemeriksaan selesai <b>sebelum</b> transaction dibuka,
        /// supaya isian yang salah tidak pernah memegang advisory lock nomor jurnal.
        ///
        /// <b>Method ini tidak memeriksa control account</b> — ia juga jalur penerbitan template
        /// dan tutup tahun. Jalur yang disusun manusia memanggil <see cref="CreateManualAsync"/>.
        /// </remarks>
        public async Task<AccountingServiceResult<JournalDetailResponse>> CreateAsync(
            CreateJournalRequest request,
            Guid actorUserId,
            JournalActorPermissions? izin = null,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (request.LegalEntityId == Guid.Empty)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Badan hukum wajib dipilih.");
            }

            var siap = await SiapkanAsync<JournalDetailResponse>(
                request.LegalEntityId,
                request.JournalTypeId,
                request.AccountingDate,
                request.Description,
                request.Lines,
                ct);

            if (siap.Gagal is not null) return siap.Gagal;

            var jenis = siap.JenisJurnal!;
            var tanggal = request.AccountingDate.Date;

            // Satu transaction memuat alokasi nomor sekaligus penyimpanan jurnal dan barisnya —
            // acceptance (8). Bila pemanggil sudah membuka transaction sendiri, transaction itu
            // yang dipakai dan tidak ada yang bersarang.
            var transaksiSendiri = _db.Database.CurrentTransaction is null;
            var transaksi = transaksiSendiri
                ? await _db.Database.BeginTransactionAsync(ct)
                : null;

            try
            {
                var nomor = await AlokasikanNomorJurnalAsync(
                    _db, jenis.NumberPrefix, request.LegalEntityId, tanggal, actorUserId, ct);

                var jurnal = new AccJournal
                {
                    Id = Guid.NewGuid(),
                    LegalEntityId = request.LegalEntityId,
                    JournalNumber = nomor,
                    JournalTypeId = jenis.Id,
                    AccountingPeriodId = siap.Periode!.Id,
                    DocumentNumber = request.DocumentNumber?.Trim(),
                    DocumentDate = request.DocumentDate?.Date,
                    AccountingDate = tanggal,
                    Description = request.Description.Trim(),
                    JournalStatus = JournalStatus.Draft,
                    TotalDebit = siap.Baris.Sum(x => x.DebitAmount),
                    TotalCredit = siap.Baris.Sum(x => x.CreditAmount),
                    CreateDateTime = DateTime.UtcNow,
                    CreateBy = actorUserId
                };

                foreach (var baris in siap.Baris)
                {
                    baris.JournalId = jurnal.Id;
                    baris.CreateDateTime = jurnal.CreateDateTime;
                    baris.CreateBy = actorUserId;
                    jurnal.Lines.Add(baris);
                }

                _db.Set<AccJournal>().Add(jurnal);

                await _db.SaveChangesAsync(ct);

                if (transaksi is not null) await transaksi.CommitAsync(ct);

                var tersimpan = await MuatLengkapAsync(jurnal.Id, lacak: false, ct);

                return AccountingServiceResult<JournalDetailResponse>.Ok(
                    await PetakanRincianAsync(tersimpan!, actorUserId, izin, ct),
                    "Jurnal berhasil disimpan sebagai draft.",
                    StatusCodes.Status201Created);
            }
            catch
            {
                if (transaksi is not null) await transaksi.RollbackAsync(ct);
                throw;
            }
            finally
            {
                if (transaksi is not null) await transaksi.DisposeAsync();
            }
        }

        /// <summary>
        /// Jalur Form Jurnal: <see cref="CreateAsync"/> didahului larangan control account
        /// (<c>ACC-DEC-064</c>). Hanya <c>JournalController</c> yang memanggilnya.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Larangannya sengaja <b>tidak</b> dipasang di dalam <see cref="CreateAsync"/>. Method
        /// itu juga dipanggil penerbitan template (<c>AccRecurringJournalService</c>) dan tutup
        /// tahun (<c>AccYearEndClosingService</c>) — dua jalur yang justru sah menuju control
        /// account menurut acceptance (2) <c>BE-ACC-P2-012</c>. Memasangnya di sana mematikan
        /// keduanya dengan <c>422</c>.
        /// </para>
        /// <para>
        /// <see cref="AccJournal"/> tidak menyimpan asal-usulnya, dan menambahkannya menuntut
        /// migration. Pembedanya karena itu <b>pintu masuknya</b>: jalur baru yang disusun
        /// manusia wajib memanggil method ini, bukan <see cref="CreateAsync"/>.
        /// </para>
        /// </remarks>
        public async Task<AccountingServiceResult<JournalDetailResponse>> CreateManualAsync(
            CreateJournalRequest request,
            Guid actorUserId,
            JournalActorPermissions? izin = null,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (await JenisJurnalAlokasiMenurutIdAsync(request.JournalTypeId, ct))
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity, PesanJenisAlokasiManual);
            }

            var alasanControl = await AlasanControlAccountAsync(
                _db,
                (request.Lines ?? new List<CreateJournalLineRequest>()).Select(x => x.AccountId),
                JalurJurnalManual,
                ct);

            if (alasanControl is not null) return TolakControlAccount<JournalDetailResponse>(alasanControl);

            return await CreateAsync(request, actorUserId, izin, ct);
        }

        /// <remarks>
        /// Baris dikirim <b>utuh</b> dan menggantikan seluruh baris sebelumnya. Nomor jurnal
        /// tidak pernah dialokasikan ulang, walaupun bulan akuntansinya berubah: nomor adalah
        /// identitas yang mungkin sudah dicetak dan dirujuk dokumen lain, dan nomor terlewat
        /// memang diizinkan (`ACC-DEC-014`) sedangkan nomor berpindah tidak diizinkan siapa pun.
        /// </remarks>
        public async Task<AccountingServiceResult<JournalDetailResponse>> UpdateAsync(
            Guid id,
            UpdateJournalRequest request,
            Guid actorUserId,
            JournalActorPermissions? izin = null,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var jurnal = await MuatLengkapAsync(id, lacak: true, ct);
            if (jurnal is null) return TidakDitemukan<JournalDetailResponse>();

            var status = PeriksaDapatDisunting<JournalDetailResponse>(jurnal, untukPenghapusan: false);
            if (status is not null) return status;

            if (JenisJurnalAlokasi(jurnal.JournalType?.JournalTypeCode))
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Jurnal alokasi {jurnal.JournalNumber} dibentuk dari layar Alokasi Biaya dan tidak dapat diubah.");
            }

            var sumber = await CariKejadianSumberAsync(jurnal.Id, ct);
            if (sumber is not null)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Jurnal {jurnal.JournalNumber} dibentuk dari kejadian {sumber.EventNumber} dan tidak dapat diubah. "
                    + "Hapus jurnal ini untuk menjurnal ulang kejadiannya, atau minta Finance mengirim kejadian pembalik.");
            }

            if (await JenisJurnalAlokasiMenurutIdAsync(request.JournalTypeId, ct))
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity, PesanJenisAlokasiManual);
            }

            // BE-ACC-P2-012. Setiap penggantian baris lewat method ini adalah susunan manusia —
            // termasuk atas draft hasil template dan jurnal pembalik yang ditolak (`ACC-DEC-072`
            // butir 3, `ACC-DEC-073` butir 4). Hanya JournalController yang memanggilnya.
            var alasanControl = await AlasanControlAccountAsync(
                _db,
                (request.Lines ?? new List<CreateJournalLineRequest>()).Select(x => x.AccountId),
                JalurJurnalManual,
                ct);

            if (alasanControl is not null) return TolakControlAccount<JournalDetailResponse>(alasanControl);

            // Rejected -> Draft. Perpindahan ini bagian dari penyuntingan itu sendiri
            // (`ACC-STATE-0.1` bagian 1.1), bukan endpoint tersendiri: memperbaiki jurnal yang
            // ditolak berarti ia kembali menjadi draft yang siap diajukan ulang.
            var kembaliKeDraft = jurnal.JournalStatus == JournalStatus.Rejected;

            var siap = await SiapkanAsync<JournalDetailResponse>(
                jurnal.LegalEntityId,
                request.JournalTypeId,
                request.AccountingDate,
                request.Description,
                request.Lines,
                ct);

            if (siap.Gagal is not null) return siap.Gagal;

            var sekarang = DateTime.UtcNow;

            var transaksiSendiri = _db.Database.CurrentTransaction is null;
            var transaksi = transaksiSendiri
                ? await _db.Database.BeginTransactionAsync(ct)
                : null;

            try
            {
                // Baris lama dibuang seluruhnya, bukan dicocokkan satu per satu. Kontrak menyebut
                // baris dikirim utuh, sehingga tidak ada baris "yang tidak disebut" untuk
                // dipertahankan. Draft belum pernah masuk buku besar, jadi penghapusan kerasnya
                // tidak menghilangkan jejak transaksi apa pun.
                //
                // DUA KALI SaveChanges, DI DALAM SATU TRANSACTION, dan itu disengaja:
                //
                // 1. Unique index (JournalId, LineNumber) menyaring "IsDelete" = false. Bila
                //    penghapusan baris lama dan penyisipan baris baru dikirim dalam satu batch,
                //    EF bebas menyusun urutannya, dan penyisipan baris nomor 1 yang mendahului
                //    penghapusan baris nomor 1 yang lama akan menabrak index itu.
                // 2. Baris pengganti sengaja TIDAK ditambahkan lewat navigasi `jurnal.Lines`.
                //    Menyunting koleksi yang sedang dilacak sambil menghapus isinya membuat EF
                //    memperlakukan entity baru sebagai `Modified`, sehingga ia mengirim UPDATE
                //    atas baris yang belum pernah ada dan gagal dengan
                //    DbUpdateConcurrencyException.
                //
                // Transaction-lah yang menjaga keduanya tetap satu satuan: bila penyisipan gagal,
                // penghapusan ikut dibatalkan dan jurnal tidak pernah kehilangan barisnya.
                var barisLama = await _db.Set<AccJournalLine>()
                    .Where(x => x.JournalId == jurnal.Id)
                    .ToListAsync(ct);

                _db.Set<AccJournalLine>().RemoveRange(barisLama);
                await _db.SaveChangesAsync(ct);

                foreach (var baris in siap.Baris)
                {
                    baris.JournalId = jurnal.Id;
                    baris.CreateDateTime = sekarang;
                    baris.CreateBy = actorUserId;
                }

                _db.Set<AccJournalLine>().AddRange(siap.Baris);

                jurnal.JournalTypeId = siap.JenisJurnal!.Id;
                jurnal.AccountingPeriodId = siap.Periode!.Id;
                jurnal.DocumentNumber = request.DocumentNumber?.Trim();
                jurnal.DocumentDate = request.DocumentDate?.Date;
                jurnal.AccountingDate = request.AccountingDate.Date;
                jurnal.Description = request.Description.Trim();
                jurnal.TotalDebit = siap.Baris.Sum(x => x.DebitAmount);
                jurnal.TotalCredit = siap.Baris.Sum(x => x.CreditAmount);
                jurnal.UpdateDateTime = sekarang;
                jurnal.UpdateBy = actorUserId;

                if (kembaliKeDraft)
                {
                    jurnal.JournalStatus = JournalStatus.Draft;
                    jurnal.RejectionReason = null;
                    jurnal.SubmittedBy = null;
                    jurnal.SubmittedAt = null;
                }

                await _db.SaveChangesAsync(ct);

                if (transaksi is not null) await transaksi.CommitAsync(ct);
            }
            catch
            {
                if (transaksi is not null) await transaksi.RollbackAsync(ct);
                throw;
            }
            finally
            {
                if (transaksi is not null) await transaksi.DisposeAsync();
            }

            var tersimpan = await MuatLengkapAsync(jurnal.Id, lacak: false, ct);

            return AccountingServiceResult<JournalDetailResponse>.Ok(
                await PetakanRincianAsync(tersimpan!, actorUserId, izin, ct),
                kembaliKeDraft
                    ? "Jurnal berhasil diperbarui dan kembali menjadi draft."
                    : "Jurnal berhasil diperbarui.");
        }

        /// <remarks>
        /// Penghapusan lunak. Hanya draft yang dapat dihapus; jurnal yang sudah disahkan
        /// permanen (`ACC-DEC-006`, `ACC-DEC-015`) dan penolakannya diperkuat lagi pada
        /// `BE-ACC-011` acceptance (4).
        /// </remarks>
        public async Task<AccountingServiceResult<bool>> DeleteAsync(
            Guid id,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<bool>(_db, ct);
            if (penjaga is not null) return penjaga;

            var jurnal = await MuatLengkapAsync(id, lacak: true, ct);
            if (jurnal is null) return TidakDitemukan<bool>();

            var sumber = await CariKejadianSumberAsync(jurnal.Id, ct);

            var jurnalAlokasi = JenisJurnalAlokasi(jurnal.JournalType?.JournalTypeCode);

            var status = (sumber is not null || jurnalAlokasi) && jurnal.JournalStatus == JournalStatus.Rejected
                ? null
                : PeriksaDapatDisunting<bool>(jurnal, untukPenghapusan: true);
            if (status is not null) return status;

            var sekarang = DateTime.UtcNow;

            if (sumber is null)
            {
                TandaiJurnalTerhapus(jurnal, actorUserId, sekarang);
                await _db.SaveChangesAsync(ct);

                return AccountingServiceResult<bool>.Ok(
                    true,
                    jurnalAlokasi ? $"Jurnal alokasi {jurnal.JournalNumber} dihapus." : "Jurnal draft berhasil dihapus.");
            }

            var namaAktor = await AmbilNamaAktorAsync(new Guid?[] { actorUserId }, ct);
            var namaPenghapus = NamaAktor(namaAktor, actorUserId) ?? actorUserId.ToString();
            var catatan = $"Jurnal draft {jurnal.JournalNumber} dihapus oleh {namaPenghapus}.";

            var transaksiSendiri = _db.Database.CurrentTransaction is null;
            var transaksi = transaksiSendiri
                ? await _db.Database.BeginTransactionAsync(ct)
                : null;

            try
            {
                var dikembalikan = await AccAccountingEventService.KembalikanKeGagalKarenaJurnalDihapusAsync(
                    _db, sumber.Id, jurnal.Id, catatan, actorUserId, sekarang, ct);

                if (!dikembalikan)
                {
                    if (transaksi is not null) await transaksi.RollbackAsync(ct);

                    return AccountingServiceResult<bool>.Fail(
                        StatusCodes.Status409Conflict,
                        $"Kejadian {sumber.EventNumber} berubah bersamaan. Muat ulang rincian jurnal lalu coba lagi.");
                }

                TandaiJurnalTerhapus(jurnal, actorUserId, sekarang);
                await _db.SaveChangesAsync(ct);

                if (transaksi is not null) await transaksi.CommitAsync(ct);
            }
            catch
            {
                if (transaksi is not null) await transaksi.RollbackAsync(ct);
                throw;
            }
            finally
            {
                if (transaksi is not null) await transaksi.DisposeAsync();
            }

            return AccountingServiceResult<bool>.Ok(
                true,
                $"Jurnal draft {jurnal.JournalNumber} berhasil dihapus. Kejadian {sumber.EventNumber} kembali berstatus Gagal.");
        }

        private static void TandaiJurnalTerhapus(AccJournal jurnal, Guid actorUserId, DateTime sekarang)
        {
            jurnal.IsDelete = true;
            jurnal.DeleteDateTime = sekarang;
            jurnal.DeleteBy = actorUserId;

            // Baris ikut ditandai supaya penghitungan saldo dan pemeriksaan "akun sudah
            // bertransaksi" tidak perlu ikut menelusuri status jurnal induknya di setiap query.
            foreach (var baris in jurnal.Lines)
            {
                baris.IsDelete = true;
                baris.DeleteDateTime = sekarang;
                baris.DeleteBy = actorUserId;
            }
        }

        private Task<KejadianSumber?> CariKejadianSumberAsync(Guid idJurnal, CancellationToken ct)
            => _db.Set<AccAccountingEvent>()
                .AsNoTracking()
                .Where(x => x.JournalId == idJurnal && !x.IsDelete)
                .Select(x => new KejadianSumber(x.Id, x.EventNumber))
                .FirstOrDefaultAsync(ct);

        private sealed record KejadianSumber(Guid Id, string EventNumber);

        // ------------------------------------------------------------------
        // Daur hidup — BE-ACC-011
        // ------------------------------------------------------------------

        /// <summary>
        /// <c>Draft</c> atau <c>Rejected</c> → <c>PendingApproval</c>.
        /// </summary>
        /// <remarks>
        /// Kesembilan syarat `ACC-STATE-0.1` bagian 1.3 diperiksa di sini, dan **diperiksa ulang**
        /// pada <see cref="PostAsync"/>. Pemeriksaan kedua bukan duplikasi yang dapat dihemat:
        /// periode dapat ditutup, akun dapat dinonaktifkan, dan Cost Center dapat dipindahkan
        /// di antara pengajuan dan pengesahan.
        /// </remarks>
        public async Task<AccountingServiceResult<JournalDetailResponse>> SubmitAsync(
            Guid id,
            Guid actorUserId,
            JournalActorPermissions? izin = null,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            await using var transaksi = _db.Database.CurrentTransaction is null
                ? await _db.Database.BeginTransactionAsync(ct)
                : null;

            await KunciJurnalAsync(id, ct);

            var jurnal = await MuatLengkapAsync(id, lacak: true, ct);
            if (jurnal is null) return TidakDitemukan<JournalDetailResponse>();

            if (jurnal.JournalStatus is not (JournalStatus.Draft or JournalStatus.Rejected))
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Jurnal {jurnal.JournalNumber} sudah diajukan dan tidak dapat diajukan lagi.");
            }

            if (jurnal.JournalStatus == JournalStatus.Rejected && JenisJurnalAlokasi(jurnal.JournalType?.JournalTypeCode))
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Jurnal alokasi yang ditolak tidak dapat diajukan ulang. Buat jurnal alokasi baru dari layar Alokasi Biaya.");
            }

            var syarat = await PeriksaSembilanSyaratAsync<JournalDetailResponse>(jurnal, ct);
            if (syarat is not null) return syarat;

            // BE-ACC-P2-012 — larangan control account, dengan pengecualian menurut asal-usul.
            var control = await PeriksaControlAccountSaatDiajukanAsync<JournalDetailResponse>(jurnal, ct);
            if (control is not null) return control;

            var sekarang = DateTime.UtcNow;

            jurnal.JournalStatus = JournalStatus.PendingApproval;
            jurnal.SubmittedBy = actorUserId;
            jurnal.SubmittedAt = sekarang;
            jurnal.RejectionReason = null;
            jurnal.UpdateDateTime = sekarang;
            jurnal.UpdateBy = actorUserId;

            var jumlahTingkat = await MulaiPutaranAsync(jurnal, actorUserId, sekarang, ct);

            CatatRiwayat(jurnal, JournalApprovalAction.Submitted, actorUserId, null, sekarang);

            await _db.SaveChangesAsync(ct);

            if (transaksi is not null) await transaksi.CommitAsync(ct);

            return await MuatDanPetakanAsync(
                jurnal.Id,
                jumlahTingkat > 1
                    ? $"Jurnal berhasil diajukan dan membutuhkan {jumlahTingkat} tingkat persetujuan."
                    : "Jurnal berhasil diajukan.",
                actorUserId, izin, ct);
        }

        /// <summary>
        /// <c>PendingApproval</c> → <c>Approved</c>.
        /// </summary>
        /// <remarks>
        /// Aturan pembuat-bukan-penyetuju (<c>ACC-DEC-016</c>) ditegakkan di sini, **tanpa
        /// pengecualian** — termasuk bagi pengguna yang berhak penuh, dan termasuk bila pembuatnya
        /// kebetulan satu-satunya penyetuju yang tersedia. Itu sebabnya ia `403` dan bukan `409`:
        /// yang ditolak adalah orangnya, bukan keadaan jurnalnya.
        /// </remarks>
        public async Task<AccountingServiceResult<JournalDetailResponse>> ApproveAsync(
            Guid id,
            int tingkat,
            Guid actorUserId,
            JournalActorPermissions? izin = null,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            await using var transaksi = _db.Database.CurrentTransaction is null
                ? await _db.Database.BeginTransactionAsync(ct)
                : null;

            await KunciJurnalAsync(id, ct);

            var jurnal = await MuatLengkapAsync(id, lacak: true, ct);
            if (jurnal is null) return TidakDitemukan<JournalDetailResponse>();

            if (jurnal.JournalStatus == JournalStatus.Rejected)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Jurnal yang ditolak harus diperbaiki dan diajukan kembali.");
            }

            if (jurnal.JournalStatus == JournalStatus.Approved && tingkat >= 2)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict, PesanSudahDisetujuiSemuaTingkat);
            }

            if (jurnal.JournalStatus != JournalStatus.PendingApproval)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Jurnal {jurnal.JournalNumber} tidak sedang menunggu persetujuan.");
            }

            var jumlahTingkat = await JumlahTingkatPutaranBerjalanAsync(jurnal, ct);

            var salahTingkat = PeriksaTingkat<JournalDetailResponse>(jurnal, tingkat, jumlahTingkat);
            if (salahTingkat is not null) return salahTingkat;

            var sendiri = PeriksaBukanJurnalSendiri<JournalDetailResponse>(jurnal, actorUserId);
            if (sendiri is not null) return sendiri;

            if (jurnal.ApprovalRound > 0)
            {
                var disetujuiSebelumnya = await _db.Set<AccJournalApproval>()
                    .AsNoTracking()
                    .Where(x => x.JournalId == jurnal.Id
                                && !x.IsDelete
                                && x.ApprovalAction == JournalApprovalAction.Approved
                                && x.ApprovalRound == jurnal.ApprovalRound
                                && x.ActionBy == actorUserId)
                    .Select(x => new { x.ApprovalLevel })
                    .FirstOrDefaultAsync(ct);

                if (disetujuiSebelumnya is not null)
                {
                    return AccountingServiceResult<JournalDetailResponse>.Fail(
                        StatusCodes.Status403Forbidden,
                        $"Anda sudah menyetujui jurnal ini di tingkat {disetujuiSebelumnya.ApprovalLevel ?? 1}. "
                        + "Setiap tingkat harus disetujui orang yang berbeda.");
                }
            }

            var sekarang = DateTime.UtcNow;

            CatatRiwayat(jurnal, JournalApprovalAction.Approved, actorUserId, null, sekarang, tingkat);

            if (tingkat == jumlahTingkat)
            {
                jurnal.JournalStatus = JournalStatus.Approved;
                jurnal.ApprovedBy = actorUserId;
                jurnal.ApprovedAt = sekarang;
                jurnal.CurrentApprovalLevel = null;
            }
            else
            {
                jurnal.CurrentApprovalLevel = tingkat + 1;
            }

            jurnal.UpdateDateTime = sekarang;
            jurnal.UpdateBy = actorUserId;

            var tabrakan = await SimpanPersetujuanAsync<JournalDetailResponse>(transaksi, ct);
            if (tabrakan is not null) return tabrakan;

            var pesan = jumlahTingkat == 1
                ? "Jurnal berhasil disetujui."
                : tingkat < jumlahTingkat
                    ? $"Jurnal disetujui di tingkat {tingkat} dari {jumlahTingkat}. Menunggu persetujuan tingkat {tingkat + 1}."
                    : $"Jurnal disetujui di tingkat {jumlahTingkat} dari {jumlahTingkat} dan siap disahkan.";

            return await MuatDanPetakanAsync(jurnal.Id, pesan, actorUserId, izin, ct);
        }

        /// <summary>
        /// <c>PendingApproval</c> atau <c>Approved</c> → <c>Rejected</c>. Alasan wajib.
        /// </summary>
        /// <remarks>
        /// `ACC-STATE-0.1` bagian 1.1 mengizinkan penolakan dari dua status: penyetuju menolak
        /// jurnal yang menunggu, dan Manajer menolak jurnal yang sudah disetujui tetapi ternyata
        /// keliru saat hendak disahkan.
        /// </remarks>
        public async Task<AccountingServiceResult<JournalDetailResponse>> RejectAsync(
            Guid id,
            int tingkat,
            RejectJournalRequest request,
            Guid actorUserId,
            JournalActorPermissions? izin = null,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            await using var transaksi = _db.Database.CurrentTransaction is null
                ? await _db.Database.BeginTransactionAsync(ct)
                : null;

            await KunciJurnalAsync(id, ct);

            var jurnal = await MuatLengkapAsync(id, lacak: true, ct);
            if (jurnal is null) return TidakDitemukan<JournalDetailResponse>();

            if (jurnal.JournalStatus is not (JournalStatus.PendingApproval or JournalStatus.Approved))
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Jurnal {jurnal.JournalNumber} tidak dalam keadaan yang dapat ditolak.");
            }

            int? tingkatDitolak = null;
            var jumlahTingkat = 1;

            if (jurnal.JournalStatus == JournalStatus.Approved)
            {
                if (tingkat >= 2)
                {
                    return AccountingServiceResult<JournalDetailResponse>.Fail(
                        StatusCodes.Status409Conflict, PesanSudahDisetujuiSemuaTingkat);
                }
            }
            else
            {
                jumlahTingkat = await JumlahTingkatPutaranBerjalanAsync(jurnal, ct);

                var salahTingkat = PeriksaTingkat<JournalDetailResponse>(jurnal, tingkat, jumlahTingkat);
                if (salahTingkat is not null) return salahTingkat;

                tingkatDitolak = tingkat;
            }

            var alasan = request.Reason?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(alasan) || alasan.Length > 500)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Alasan penolakan wajib diisi.");
            }

            var sekarang = DateTime.UtcNow;

            CatatRiwayat(jurnal, JournalApprovalAction.Rejected, actorUserId, alasan, sekarang, tingkatDitolak);

            jurnal.JournalStatus = JournalStatus.Rejected;
            jurnal.RejectionReason = alasan;
            jurnal.CurrentApprovalLevel = null;
            jurnal.UpdateDateTime = sekarang;
            jurnal.UpdateBy = actorUserId;

            await _db.SaveChangesAsync(ct);

            if (transaksi is not null) await transaksi.CommitAsync(ct);

            return await MuatDanPetakanAsync(
                jurnal.Id,
                tingkatDitolak is not null && jumlahTingkat > 1
                    ? $"Jurnal ditolak di tingkat {tingkatDitolak} dari {jumlahTingkat}."
                    : "Jurnal ditolak.",
                actorUserId, izin, ct);
        }

        /// <summary>
        /// <c>Approved</c> → <c>Posted</c>. Titik tidak dapat kembali.
        /// </summary>
        /// <remarks>
        /// Sesudah ini jurnal menjadi riwayat permanen: tidak dapat diubah, tidak dapat dihapus,
        /// dan koreksinya hanya lewat pembalikan (<c>ACC-DEC-006</c>, <c>ACC-DEC-015</c>). Karena
        /// itu kesembilan syarat diperiksa **ulang** di sini, bukan dipercayakan pada pemeriksaan
        /// saat pengajuan.
        /// </remarks>
        public async Task<AccountingServiceResult<JournalDetailResponse>> PostAsync(
            Guid id,
            Guid actorUserId,
            JournalActorPermissions? izin = null,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            await using var transaksi = _db.Database.CurrentTransaction is null
                ? await _db.Database.BeginTransactionAsync(ct)
                : null;

            await KunciJurnalAsync(id, ct);

            var jurnal = await MuatLengkapAsync(id, lacak: true, ct);
            if (jurnal is null) return TidakDitemukan<JournalDetailResponse>();

            var status = jurnal.JournalStatus switch
            {
                JournalStatus.Draft => "Jurnal harus diajukan dan disetujui lebih dahulu.",
                JournalStatus.PendingApproval => "Jurnal belum disetujui.",
                JournalStatus.Rejected => "Jurnal yang ditolak harus diperbaiki dan diajukan kembali.",
                JournalStatus.Posted => $"Jurnal {jurnal.JournalNumber} sudah disahkan.",
                _ => null
            };

            if (status is not null)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict, status);
            }

            await AccAccountingPeriodService.KunciGrupBersamaAsync(_db, jurnal.LegalEntityId, ct);

            // Diperiksa ulang — syarat 9 khususnya. Periode dapat ditutup sesudah persetujuan.
            var syarat = await PeriksaSembilanSyaratAsync<JournalDetailResponse>(jurnal, ct);
            if (syarat is not null) return syarat;

            var sekarang = DateTime.UtcNow;

            jurnal.JournalStatus = JournalStatus.Posted;
            jurnal.PostedBy = actorUserId;
            jurnal.PostedAt = sekarang;
            jurnal.UpdateDateTime = sekarang;
            jurnal.UpdateBy = actorUserId;

            CatatRiwayat(jurnal, JournalApprovalAction.Posted, actorUserId, null, sekarang);

            await _db.SaveChangesAsync(ct);

            if (transaksi is not null) await transaksi.CommitAsync(ct);

            return await MuatDanPetakanAsync(jurnal.Id, "Jurnal berhasil disahkan.", actorUserId, izin, ct);
        }

        public async Task<AccountingServiceResult<JournalDetailResponse>> SahkanDariKejadianAsync(
            Guid id,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var jurnal = await MuatLengkapAsync(id, lacak: true, ct);
            if (jurnal is null) return TidakDitemukan<JournalDetailResponse>();

            if (jurnal.JournalStatus != JournalStatus.Draft)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Jurnal {jurnal.JournalNumber} bukan draft dan tidak dapat disahkan otomatis.");
            }

            await using var transaksi = _db.Database.CurrentTransaction is null
                ? await _db.Database.BeginTransactionAsync(ct)
                : null;

            await AccAccountingPeriodService.KunciGrupBersamaAsync(_db, jurnal.LegalEntityId, ct);

            var syarat = await PeriksaSembilanSyaratAsync<JournalDetailResponse>(jurnal, ct);
            if (syarat is not null) return syarat;

            var sekarang = DateTime.UtcNow;

            jurnal.JournalStatus = JournalStatus.Posted;
            jurnal.PostedBy = actorUserId;
            jurnal.PostedAt = sekarang;
            jurnal.UpdateDateTime = sekarang;
            jurnal.UpdateBy = actorUserId;

            CatatRiwayat(jurnal, JournalApprovalAction.Posted, actorUserId, null, sekarang);

            await _db.SaveChangesAsync(ct);

            if (transaksi is not null) await transaksi.CommitAsync(ct);

            return await MuatDanPetakanAsync(jurnal.Id, "Jurnal kejadian berhasil disahkan.", actorUserId, null, ct);
        }

        // ------------------------------------------------------------------
        // Pembalikan dan penyesuaian — BE-ACC-013
        // ------------------------------------------------------------------

        /// <summary>
        /// Membuat jurnal koreksi atas jurnal yang sudah disahkan. Jurnal asal <b>tidak pernah
        /// disentuh</b>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Inti <c>ACC-DEC-006</c>: riwayat yang sudah disahkan permanen. Koreksi berarti
        /// <b>menambah</b> jurnal baru, bukan mengubah yang lama. Method ini karena itu tidak
        /// memiliki satu pun baris yang menulis ke jurnal asal selain <c>ReversalOfJournalId</c>
        /// pada jurnal <b>baru</b> yang menunjuk kepadanya.
        /// </para>
        /// <para>
        /// Dua cara koreksi, keduanya sah dan pilihannya bergantung pada jenis kesalahannya:
        /// <c>FullReversal</c> menghasilkan jurnal <c>JB</c> berisi kebalikan seluruh baris —
        /// debit menjadi kredit dan sebaliknya. <c>Adjustment</c> menghasilkan jurnal <c>JP</c>
        /// berisi baris selisih yang dikirim pengguna.
        /// </para>
        /// <para>
        /// Jurnal koreksi lahir berstatus <c>PendingApproval</c>, bukan langsung <c>Posted</c>.
        /// Koreksi adalah tindakan yang paling perlu diperiksa orang kedua, bukan yang paling
        /// boleh melewatinya.
        /// </para>
        /// </remarks>
        public async Task<AccountingServiceResult<JournalDetailResponse>> ReverseAsync(
            Guid id,
            ReverseJournalRequest request,
            Guid actorUserId,
            JournalActorPermissions? izin = null,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var asal = await MuatLengkapAsync(id, lacak: false, ct);
            if (asal is null) return TidakDitemukan<JournalDetailResponse>();

            if (asal.JournalStatus != JournalStatus.Posted)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    "Hanya jurnal yang sudah disahkan yang dapat dibalik.");
            }

            // Satu jurnal hanya boleh dibalik sekali. Nomor jurnal pembaliknya disebutkan supaya
            // petugas dapat langsung membukanya, bukan mencarinya sendiri.
            var pembalikSebelumnya = await _db.Set<AccJournal>()
                .AsNoTracking()
                .Where(x => x.ReversalOfJournalId == asal.Id && !x.IsDelete)
                .Select(x => x.JournalNumber)
                .FirstOrDefaultAsync(ct);

            if (pembalikSebelumnya is not null)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    $"Jurnal ini sudah pernah dibalik dengan jurnal {pembalikSebelumnya}.");
            }

            if (request.CorrectionType is null)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Pilih cara koreksi: pembalikan penuh atau jurnal penyesuaian.");
            }

            var alasan = request.Reason?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(alasan) || alasan.Length > 500)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest, "Alasan pembalikan wajib diisi.");
            }

            var koreksi = request.CorrectionType.Value;
            var tanggal = (request.AccountingDate ?? asal.AccountingDate).Date;

            // Jenis jurnal koreksi diambil dari master menurut kodenya — JB untuk pembalikan
            // penuh, JP untuk penyesuaian (`ACC-DEC-029`, `ACC-DEC-017`). Kodenya tidak
            // dituliskan sebagai Guid di kode, dan pencariannya memakai ulang
            // AccJournalTypeService.CariMenurutKodeAsync.
            var kodeJenis = koreksi == JournalCorrectionType.FullReversal ? "JB" : "JP";

            var jenis = await AccJournalTypeService.CariMenurutKodeAsync(_db, kodeJenis, ct);

            if (jenis is null)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Jenis jurnal {kodeJenis} belum ada pada master jenis jurnal. Jalankan "
                    + "pengisian data master jenis jurnal lebih dahulu.");
            }

            var periode = await _db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => !x.IsDelete
                                          && x.LegalEntityId == asal.LegalEntityId
                                          && x.StartDate <= tanggal
                                          && x.EndDate >= tanggal, ct);

            if (periode is null)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Belum ada periode akuntansi untuk {NamaBulan[tanggal.Month - 1]} "
                    + $"{tanggal.Year.ToString(CultureInfo.InvariantCulture)}. "
                    + "Minta administrator membangkitkan periode tahun buku ini.");
            }

            var alasanPeriode = await AccAccountingPeriodService.AlasanPenolakanJenisJurnalAsync(
                _db, periode.Id, jenis.JournalTypeCode, ct);

            if (alasanPeriode is not null)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Periode {NamaPeriode(periode)} tidak menerima jurnal pembalik. {alasanPeriode}");
            }

            // Baris jurnal koreksi.
            List<AccJournalLine> baris;

            if (koreksi == JournalCorrectionType.FullReversal)
            {
                // Kebalikan seluruh baris jurnal asal. Nomor baris, akun, dan unit biayanya
                // dipertahankan supaya pembalikan dapat dibandingkan baris demi baris dengan
                // jurnal asalnya.
                baris = asal.Lines
                    .Where(x => !x.IsDelete)
                    .OrderBy(x => x.LineNumber)
                    .Select(x => new AccJournalLine
                    {
                        Id = Guid.NewGuid(),
                        LineNumber = x.LineNumber,
                        AccountId = x.AccountId,
                        CostCenterId = x.CostCenterId,
                        Description = x.Description,
                        DebitAmount = x.CreditAmount,
                        CreditAmount = x.DebitAmount
                    })
                    .ToList();

                if (baris.Count == 0)
                {
                    return AccountingServiceResult<JournalDetailResponse>.Fail(
                        StatusCodes.Status409Conflict,
                        "Jurnal asal tidak memiliki baris sehingga tidak dapat dibalik.");
                }
            }
            else
            {
                if (request.AdjustmentLines is null || request.AdjustmentLines.Count == 0)
                {
                    return AccountingServiceResult<JournalDetailResponse>.Fail(
                        StatusCodes.Status400BadRequest,
                        "Jurnal penyesuaian harus memiliki baris selisih.");
                }

                var disusun = await SusunBarisAsync<JournalDetailResponse>(
                    asal.LegalEntityId, request.AdjustmentLines, ct);

                if (disusun.Gagal is not null) return disusun.Gagal;

                // ACC-DEC-072 butir (2). Baris penyesuaian diketik bebas dan boleh dibuat atas
                // jurnal Disahkan mana pun; tanpa pemeriksaan ini "penyesuaian" menjadi pintu
                // belakang ke Kas Kasir. Diperiksa terlepas dari isi jurnal asalnya. Pembalikan
                // penuh di cabang atas sengaja tidak diperiksa: ia hanya membalik baris asal.
                var alasanControl = await AlasanControlAccountAsync(
                    _db, disusun.Baris.Select(x => x.AccountId), JalurJurnalPenyesuaian, ct);

                if (alasanControl is not null)
                    return TolakControlAccount<JournalDetailResponse>(alasanControl);

                var alasanAlokasiPenyesuaian = await AlasanAkunAlokasiAsync(
                    asal.LegalEntityId, jenis.JournalTypeCode, JournalCorrectionType.Adjustment, asal.Id, disusun.Baris, ct);

                if (alasanAlokasiPenyesuaian is not null)
                {
                    return AccountingServiceResult<JournalDetailResponse>.Fail(
                        StatusCodes.Status422UnprocessableEntity, alasanAlokasiPenyesuaian);
                }

                // Penyesuaian wajib seimbang sejak dibuat — berbeda dari jurnal manual biasa yang
                // boleh disimpan timpang (`ACC-DEC-025`). Koreksi yang timpang berarti
                // penyusunnya belum tahu apa yang hendak dikoreksi.
                var debit = disusun.Baris.Sum(x => x.DebitAmount);
                var kredit = disusun.Baris.Sum(x => x.CreditAmount);

                if (debit != kredit)
                {
                    return AccountingServiceResult<JournalDetailResponse>.Fail(
                        StatusCodes.Status400BadRequest,
                        $"Baris penyesuaian belum seimbang. Selisih Rp {Math.Abs(debit - kredit):N0}.");
                }

                baris = disusun.Baris;
            }

            var alasanKunciGrup = await AccAccountingPeriodService.AlasanKunciGrupAsync(
                _db,
                asal.LegalEntityId,
                periode.Id,
                jenis.JournalTypeCode,
                baris.Select(x => (x.LineNumber, x.AccountId)).ToList(),
                ct);

            if (alasanKunciGrup is not null)
            {
                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status422UnprocessableEntity, alasanKunciGrup);
            }

            var sekarang = DateTime.UtcNow;

            var transaksiSendiri = _db.Database.CurrentTransaction is null;
            var transaksi = transaksiSendiri
                ? await _db.Database.BeginTransactionAsync(ct)
                : null;

            try
            {
                // ------------------------------------------------------------------
                // Penjaga pembalikan ganda — diperiksa ULANG di dalam transaction.
                //
                // Pemeriksaan `pembalikSebelumnya` di atas berada di LUAR transaction dan tidak
                // mengunci apa pun, sehingga dua permintaan `reverse` yang datang berbarengan
                // sama-sama dapat melihat "belum pernah dibalik" lalu sama-sama menyisipkan
                // jurnal pembalik. Akibatnya jurnal asal terbalik DUA KALI, dan begitu kedua
                // pembaliknya disahkan, buku besar menghitung pembalikan itu dua kali —
                // saldo akun meleset sebesar nilai jurnalnya.
                //
                // Sejak `BE-ACC-P2-031` database ikut menahannya lewat unique index parsial
                // `NamaIndexPembalikTunggal` — lihat tangkapan `DbUpdateException` di bawah.
                // Advisory lock tetap dipertahankan: ia memberi pesan yang enak dibaca dan tetap
                // menjaga selama migration index itu belum diterapkan.
                //
                // Lock ber-scope pada id jurnal asal, dipegang database, dan lepas sendiri saat
                // transaction berakhir. Permintaan kedua menunggu yang pertama selesai, lalu
                // melihat pembalik yang baru saja dibuat dan ditolak `409` — bukan diam-diam
                // membuat pembalik kedua.
                if (_db.Database.IsNpgsql())
                {
                    await _db.Database.ExecuteSqlRawAsync(
                        "SELECT pg_advisory_xact_lock(hashtext({0}));",
                        [$"ACC_REVERSE_{asal.Id:N}"],
                        ct);
                }

                var pembalikTerkini = await _db.Set<AccJournal>()
                    .AsNoTracking()
                    .Where(x => x.ReversalOfJournalId == asal.Id && !x.IsDelete)
                    .Select(x => x.JournalNumber)
                    .FirstOrDefaultAsync(ct);

                if (pembalikTerkini is not null)
                {
                    if (transaksi is not null) await transaksi.RollbackAsync(ct);

                    return AccountingServiceResult<JournalDetailResponse>.Fail(
                        StatusCodes.Status409Conflict,
                        $"Jurnal ini sudah pernah dibalik dengan jurnal {pembalikTerkini}.");
                }

                var nomor = await AlokasikanNomorJurnalAsync(
                    _db, jenis.NumberPrefix, asal.LegalEntityId, tanggal, actorUserId, ct);

                var keterangan = koreksi == JournalCorrectionType.FullReversal
                    ? $"Pembalikan jurnal {asal.JournalNumber}. {alasan}"
                    : $"Penyesuaian jurnal {asal.JournalNumber}. {alasan}";

                var koreksiJurnal = new AccJournal
                {
                    Id = Guid.NewGuid(),
                    LegalEntityId = asal.LegalEntityId,
                    JournalNumber = nomor,
                    JournalTypeId = jenis.Id,
                    AccountingPeriodId = periode.Id,
                    DocumentNumber = asal.DocumentNumber,
                    DocumentDate = asal.DocumentDate,
                    AccountingDate = tanggal,
                    Description = keterangan.Length > 500 ? keterangan[..500] : keterangan,

                    // Acceptance (5) — lahir menunggu persetujuan, bukan langsung disahkan.
                    JournalStatus = JournalStatus.PendingApproval,
                    SubmittedBy = actorUserId,
                    SubmittedAt = sekarang,

                    ReversalOfJournalId = asal.Id,
                    CorrectionType = koreksi,
                    TotalDebit = baris.Sum(x => x.DebitAmount),
                    TotalCredit = baris.Sum(x => x.CreditAmount),
                    CreateDateTime = sekarang,
                    CreateBy = actorUserId
                };

                foreach (var b in baris)
                {
                    b.JournalId = koreksiJurnal.Id;
                    b.CreateDateTime = sekarang;
                    b.CreateBy = actorUserId;
                    koreksiJurnal.Lines.Add(b);
                }

                _db.Set<AccJournal>().Add(koreksiJurnal);

                var jumlahTingkat = await MulaiPutaranAsync(koreksiJurnal, actorUserId, sekarang, ct);

                // Riwayat ditulis pada jurnal ASAL — di situlah pertanyaan audit "kapan jurnal ini
                // dibalik dan oleh siapa" akan dicari — sekaligus pada jurnal koreksi sebagai
                // pengajuannya.
                CatatRiwayat(asal, JournalApprovalAction.Reversed, actorUserId, alasan, sekarang);
                CatatRiwayat(koreksiJurnal, JournalApprovalAction.Submitted, actorUserId, alasan, sekarang);

                await _db.SaveChangesAsync(ct);

                if (transaksi is not null) await transaksi.CommitAsync(ct);

                var sebutanKoreksi = koreksi == JournalCorrectionType.FullReversal
                    ? "Jurnal pembalik"
                    : "Jurnal penyesuaian";

                return await MuatDanPetakanAsync(
                    koreksiJurnal.Id,
                    jumlahTingkat > 1
                        ? $"{sebutanKoreksi} {nomor} berhasil dibuat dan menunggu {jumlahTingkat} tingkat persetujuan."
                        : $"{sebutanKoreksi} {nomor} berhasil dibuat dan menunggu persetujuan.",
                    actorUserId, izin, ct);
            }
            catch (DbUpdateException ex) when (MelanggarIndexPembalikTunggal(ex))
            {
                // Database menolak pembalik kedua (`BE-ACC-P2-031`). Ini BUKAN kegagalan sistem —
                // ini penjaga yang bekerja, jadi diterjemahkan menjadi 409 dengan kalimat yang sama
                // seperti penjaga kode, bukan 500. Nomor jurnal yang sempat dialokasikan ikut
                // batal bersama transaction.
                if (transaksi is null)
                {
                    // Transaction milik pemanggil sudah dibatalkan PostgreSQL; membaca ulang di
                    // dalamnya akan gagal, jadi nomor pembalik yang sudah ada tidak disebut.
                    return AccountingServiceResult<JournalDetailResponse>.Fail(
                        StatusCodes.Status409Conflict,
                        "Jurnal ini sudah pernah dibalik.");
                }

                await transaksi.RollbackAsync(ct);

                var pembalikTersimpan = await _db.Set<AccJournal>()
                    .AsNoTracking()
                    .Where(x => x.ReversalOfJournalId == asal.Id && !x.IsDelete)
                    .Select(x => x.JournalNumber)
                    .FirstOrDefaultAsync(ct);

                return AccountingServiceResult<JournalDetailResponse>.Fail(
                    StatusCodes.Status409Conflict,
                    pembalikTersimpan is null
                        ? "Jurnal ini sudah pernah dibalik."
                        : $"Jurnal ini sudah pernah dibalik dengan jurnal {pembalikTersimpan}.");
            }
            catch
            {
                if (transaksi is not null) await transaksi.RollbackAsync(ct);
                throw;
            }
            finally
            {
                if (transaksi is not null) await transaksi.DisposeAsync();
            }
        }

        /// <summary>
        /// Kesembilan syarat pengajuan `ACC-STATE-0.1` bagian 1.3, dinilai dari keadaan
        /// <b>tersimpan</b>, bukan dari isian permintaan.
        /// </summary>
        /// <remarks>
        /// Sengaja membaca ulang dari database dan tidak memercayai <c>TotalDebit</c> maupun
        /// <c>TotalCredit</c> pada kepala jurnal: keduanya salinan untuk mempercepat tampilan
        /// daftar, dan `AccJournal` sendiri menyebutnya bukan sumber kebenaran.
        /// </remarks>
        private async Task<AccountingServiceResult<T>?> PeriksaSembilanSyaratAsync<T>(
            AccJournal jurnal,
            CancellationToken ct)
        {
            var baris = jurnal.Lines.Where(x => !x.IsDelete).OrderBy(x => x.LineNumber).ToList();

            // Syarat 2 — sekurang-kurangnya dua baris.
            if (baris.Count < 2)
            {
                return AccountingServiceResult<T>.Fail(
                    StatusCodes.Status400BadRequest,
                    "Jurnal harus memiliki sekurang-kurangnya dua baris.");
            }

            var idAkun = baris.Select(x => x.AccountId).Distinct().ToList();

            var akunTersedia = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => idAkun.Contains(x.Id) && !x.IsDelete)
                .ToDictionaryAsync(x => x.Id, ct);

            var idUnitBiaya = baris
                .Where(x => x.CostCenterId.HasValue)
                .Select(x => x.CostCenterId!.Value)
                .Distinct()
                .ToList();

            var unitBiayaTersedia = await _db.Set<MstCostCenter>()
                .AsNoTracking()
                .Where(x => idUnitBiaya.Contains(x.Id) && !x.IsDelete)
                .ToDictionaryAsync(x => x.Id, ct);

            foreach (var b in baris)
            {
                var n = b.LineNumber;

                // Syarat 3 — tepat satu sisi terisi dan lebih besar dari nol.
                if ((b.DebitAmount > 0m) == (b.CreditAmount > 0m)
                    || b.DebitAmount < 0m
                    || b.CreditAmount < 0m)
                {
                    return AccountingServiceResult<T>.Fail(
                        StatusCodes.Status400BadRequest,
                        $"Baris ke-{n}: isi salah satu saja, debit atau kredit, dan nilainya "
                        + "harus lebih dari nol.");
                }

                if (!akunTersedia.TryGetValue(b.AccountId, out var akun))
                {
                    return AccountingServiceResult<T>.Fail(
                        StatusCodes.Status400BadRequest,
                        $"Baris ke-{n}: akun tidak ditemukan atau sudah tidak aktif.");
                }

                // Syarat 4 — akun aktif. Dapat berubah sesudah draft tersimpan.
                if (!akun.IsActive)
                {
                    return AccountingServiceResult<T>.Fail(
                        StatusCodes.Status400BadRequest,
                        $"Baris ke-{n}: akun {akun.AccountCode} sudah tidak aktif.");
                }

                // Syarat 5 — akun menerima transaksi.
                if (!akun.IsPostable)
                {
                    return AccountingServiceResult<T>.Fail(
                        StatusCodes.Status409Conflict,
                        $"Baris ke-{n}: akun {akun.AccountCode} adalah akun induk dan tidak "
                        + "dapat menerima transaksi.");
                }

                // Syarat 6 — akun milik badan hukum jurnalnya.
                if (akun.LegalEntityId != jurnal.LegalEntityId)
                {
                    return AccountingServiceResult<T>.Fail(
                        StatusCodes.Status409Conflict,
                        $"Baris ke-{n}: akun {akun.AccountCode} bukan milik badan hukum jurnal ini.");
                }

                // Syarat 7 — akun beban wajib menyebutkan Cost Center.
                if (akun.AccountType == AccountType.Expense && !b.CostCenterId.HasValue)
                {
                    return AccountingServiceResult<T>.Fail(
                        StatusCodes.Status400BadRequest,
                        $"Baris ke-{n}: akun beban {akun.AccountCode} wajib menyebutkan unit biaya.");
                }

                // Syarat 8 — Cost Center aktif dan milik badan hukum yang sama.
                if (b.CostCenterId.HasValue)
                {
                    if (!unitBiayaTersedia.TryGetValue(b.CostCenterId.Value, out var unitBiaya)
                        || !unitBiaya.IsActive
                        || unitBiaya.LegalEntityId != jurnal.LegalEntityId)
                    {
                        return AccountingServiceResult<T>.Fail(
                            StatusCodes.Status409Conflict,
                            $"Baris ke-{n}: unit biaya tidak aktif atau bukan milik badan hukum "
                            + "jurnal ini.");
                    }
                }
            }

            // Syarat 1 — keseimbangan, dihitung ulang dari baris.
            var debit = baris.Sum(x => x.DebitAmount);
            var kredit = baris.Sum(x => x.CreditAmount);

            if (debit != kredit)
            {
                return AccountingServiceResult<T>.Fail(
                    StatusCodes.Status400BadRequest,
                    $"Jurnal belum seimbang. Total debit Rp {debit:N0}, total kredit "
                    + $"Rp {kredit:N0}, selisih Rp {Math.Abs(debit - kredit):N0}.");
            }

            // Syarat 9 — periode menerima jenis jurnal ini. Diperiksa dua kali secara sengaja.
            var kodeJenis = jurnal.JournalType?.JournalTypeCode
                ?? await _db.Set<AccJournalType>()
                    .AsNoTracking()
                    .Where(x => x.Id == jurnal.JournalTypeId)
                    .Select(x => x.JournalTypeCode)
                    .FirstOrDefaultAsync(ct)
                ?? string.Empty;

            var alasanPeriode = await AccAccountingPeriodService.AlasanPenolakanJenisJurnalAsync(
                _db, jurnal.AccountingPeriodId, kodeJenis, ct);

            if (alasanPeriode is not null)
            {
                return AccountingServiceResult<T>.Fail(
                    StatusCodes.Status422UnprocessableEntity, alasanPeriode);
            }

            var alasanKunciGrup = await AccAccountingPeriodService.AlasanKunciGrupAsync(
                _db,
                jurnal.LegalEntityId,
                jurnal.AccountingPeriodId,
                kodeJenis,
                baris.Select(x => (x.LineNumber, x.AccountId)).ToList(),
                ct);

            if (alasanKunciGrup is not null)
            {
                return AccountingServiceResult<T>.Fail(
                    StatusCodes.Status422UnprocessableEntity, alasanKunciGrup);
            }

            var alasanAlokasi = await AlasanAkunAlokasiAsync(
                jurnal.LegalEntityId, kodeJenis, jurnal.CorrectionType, jurnal.ReversalOfJournalId, baris, ct);

            if (alasanAlokasi is not null)
            {
                return AccountingServiceResult<T>.Fail(
                    StatusCodes.Status422UnprocessableEntity, alasanAlokasi);
            }

            return null;
        }

        private async Task<string?> AlasanAkunAlokasiAsync(
            Guid legalEntityId,
            string kodeJenis,
            JournalCorrectionType? koreksi,
            Guid? idJurnalAsal,
            List<AccJournalLine> baris,
            CancellationToken ct)
        {
            if (await AccCostAllocationService.IdAkunAlokasiAsync(_db, legalEntityId, ct) is not { } alokasi) return null;

            var barisHidup = baris.Where(x => !x.IsDelete).ToList();

            var kena = barisHidup
                .Where(x => x.AccountId == alokasi.Keluar || x.AccountId == alokasi.Masuk)
                .OrderBy(x => x.LineNumber)
                .FirstOrDefault();

            if (kena is null) return null;

            if (JenisJurnalAlokasi(kodeJenis)
                || string.Equals(kodeJenis?.Trim(), KodeJenisTutupTahun, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            if (koreksi == JournalCorrectionType.FullReversal && idJurnalAsal.HasValue)
            {
                var kodeAsal = await _db.Set<AccJournal>()
                    .AsNoTracking()
                    .Where(x => x.Id == idJurnalAsal.Value)
                    .Select(x => x.JournalType!.JournalTypeCode)
                    .FirstOrDefaultAsync(ct);

                if ((JenisJurnalAlokasi(kodeAsal)
                     || string.Equals(kodeAsal, KodeJenisTutupTahun, StringComparison.OrdinalIgnoreCase))
                    && await MencerminkanJurnalAsalAsync(idJurnalAsal.Value, barisHidup, ct))
                {
                    return null;
                }
            }

            var akun = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => x.Id == kena.AccountId)
                .Select(x => new { x.AccountCode, x.AccountName })
                .FirstOrDefaultAsync(ct);

            return $"Baris ke-{kena.LineNumber}: akun {akun?.AccountCode} {akun?.AccountName} hanya untuk Jurnal Alokasi (JA).";
        }

        private async Task<bool> JenisJurnalAlokasiMenurutIdAsync(Guid idJenis, CancellationToken ct)
            => JenisJurnalAlokasi(await _db.Set<AccJournalType>()
                .AsNoTracking()
                .Where(x => x.Id == idJenis)
                .Select(x => x.JournalTypeCode)
                .FirstOrDefaultAsync(ct));

        /// <remarks>
        /// <c>ACC-DEC-016</c> tanpa pengecualian. Dipisah menjadi method tersendiri supaya
        /// `BE-ACC-013` memakai aturan yang sama persis, bukan menyalinnya.
        /// </remarks>
        private static AccountingServiceResult<T>? PeriksaBukanJurnalSendiri<T>(
            AccJournal jurnal,
            Guid actorUserId)
        {
            return jurnal.CreateBy == actorUserId
                ? AccountingServiceResult<T>.Fail(
                    StatusCodes.Status403Forbidden,
                    "Anda tidak dapat menyetujui jurnal yang Anda buat sendiri.")
                : null;
        }

        /// <summary>
        /// Menambahkan satu baris riwayat. Baris ini <b>tidak pernah</b> diubah maupun dihapus.
        /// </summary>
        private void CatatRiwayat(
            AccJournal jurnal,
            JournalApprovalAction aksi,
            Guid actorUserId,
            string? alasan,
            DateTime sekarang,
            int? tingkat = null)
        {
            _db.Set<AccJournalApproval>().Add(new AccJournalApproval
            {
                Id = Guid.NewGuid(),
                JournalId = jurnal.Id,
                ApprovalAction = aksi,
                ActionBy = actorUserId,
                ActionAt = sekarang,
                Reason = alasan,
                ApprovalRound = jurnal.ApprovalRound,
                ApprovalLevel = tingkat,
                CreateDateTime = sekarang,
                CreateBy = actorUserId
            });
        }

        private const string PesanSudahDisetujuiSemuaTingkat =
            "Jurnal sudah disetujui di semua tingkat. Muat ulang halaman.";

        private const string PesanJurnalBaruSajaDiubah =
            "Jurnal baru saja diubah pengguna lain. Muat ulang halaman.";

        private static readonly string[] NamaIndexRiwayatPersetujuan =
        {
            "IX_AccJournalApproval_JournalId_ApprovalRound_ApprovalLevel",
            "IX_AccJournalApproval_JournalId_ApprovalRound_ActionBy"
        };

        private async Task KunciJurnalAsync(Guid id, CancellationToken ct)
        {
            if (!_db.Database.IsNpgsql()) return;

            await _db.Database.ExecuteSqlRawAsync(
                "SELECT pg_advisory_xact_lock(hashtext({0}));",
                [$"ACC_JURNAL_{id:N}"],
                ct);
        }

        private async Task<int> MulaiPutaranAsync(
            AccJournal jurnal,
            Guid actorUserId,
            DateTime sekarang,
            CancellationToken ct)
        {
            var (jumlahTingkat, nominalMulai) = await AccJournalApprovalRuleService.TentukanJenjangAsync(
                _db, jurnal.LegalEntityId, jurnal.JournalTypeId, jurnal.TotalDebit, ct);

            jurnal.ApprovalRound += 1;
            jurnal.CurrentApprovalLevel = 1;

            _db.Set<AccJournalApprovalRound>().Add(new AccJournalApprovalRound
            {
                Id = Guid.NewGuid(),
                JournalId = jurnal.Id,
                RoundNumber = jurnal.ApprovalRound,
                JournalTypeId = jurnal.JournalTypeId,
                BasisAmount = jurnal.TotalDebit,
                RuleStartAmount = nominalMulai,
                RequiredApprovalLevels = jumlahTingkat,
                SubmittedBy = actorUserId,
                SubmittedAt = sekarang,
                CreateDateTime = sekarang,
                CreateBy = actorUserId
            });

            return jumlahTingkat;
        }

        private async Task<int> JumlahTingkatPutaranBerjalanAsync(AccJournal jurnal, CancellationToken ct)
        {
            if (jurnal.ApprovalRound <= 0) return 1;

            var jumlah = await _db.Set<AccJournalApprovalRound>()
                .AsNoTracking()
                .Where(x => x.JournalId == jurnal.Id && !x.IsDelete && x.RoundNumber == jurnal.ApprovalRound)
                .Select(x => (int?)x.RequiredApprovalLevels)
                .FirstOrDefaultAsync(ct);

            return jumlah ?? 1;
        }

        private static AccountingServiceResult<T>? PeriksaTingkat<T>(
            AccJournal jurnal,
            int tingkat,
            int jumlahTingkat)
        {
            var berjalan = jurnal.CurrentApprovalLevel ?? 1;

            string? pesan = null;

            if (tingkat > jumlahTingkat)
                pesan = $"Jurnal ini hanya membutuhkan {jumlahTingkat} tingkat persetujuan.";
            else if (tingkat < berjalan)
                pesan = $"Jurnal sudah berpindah ke tingkat {berjalan} dari {jumlahTingkat}. Muat ulang halaman.";
            else if (tingkat > berjalan)
                pesan = $"Jurnal belum sampai di tingkat {tingkat}; saat ini menunggu tingkat {berjalan} dari {jumlahTingkat}. Muat ulang halaman.";

            return pesan is null
                ? null
                : AccountingServiceResult<T>.Fail(StatusCodes.Status409Conflict, pesan);
        }

        private async Task<AccountingServiceResult<T>?> SimpanPersetujuanAsync<T>(
            Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction? transaksi,
            CancellationToken ct)
        {
            try
            {
                await _db.SaveChangesAsync(ct);

                if (transaksi is not null) await transaksi.CommitAsync(ct);

                return null;
            }
            catch (DbUpdateException ex) when (MelanggarIndexRiwayatPersetujuan(ex))
            {
                if (transaksi is not null) await transaksi.RollbackAsync(ct);

                return AccountingServiceResult<T>.Fail(StatusCodes.Status409Conflict, PesanJurnalBaruSajaDiubah);
            }
        }

        private static bool MelanggarIndexRiwayatPersetujuan(DbUpdateException exception)
        {
            var postgresException = exception.InnerException as PostgresException;

            return postgresException?.SqlState == PostgresErrorCodes.UniqueViolation
                   && postgresException.ConstraintName is { } nama
                   && NamaIndexRiwayatPersetujuan.Contains(nama, StringComparer.Ordinal);
        }

        private async Task<AccountingServiceResult<JournalDetailResponse>> MuatDanPetakanAsync(
            Guid id,
            string pesan,
            Guid actorUserId,
            JournalActorPermissions? izin,
            CancellationToken ct)
        {
            var tersimpan = await MuatLengkapAsync(id, lacak: false, ct);

            return AccountingServiceResult<JournalDetailResponse>.Ok(
                await PetakanRincianAsync(tersimpan!, actorUserId, izin, ct), pesan);
        }

        // ------------------------------------------------------------------
        // Penomoran
        // ------------------------------------------------------------------

        /// <summary>
        /// Mengalokasikan satu nomor jurnal berbentuk <c>{prefix}/{yyyy}/{MM}/{00001}</c>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b>Mekanisme yang terkunci roadmap.</b> Alokasi memakai
        /// <c>pg_advisory_xact_lock(hashtext(kunci))</c> yang diambil di dalam transaction, lalu
        /// menambah <see cref="AccNumberSeries.CurrentValue"/> pada baris ber-
        /// <c>(SequenceKey, ScopeKey)</c>. Ini pola repository yang sudah terbukti — lihat
        /// <c>BillingNumberSeriesService</c> — dan bukan <c>Count+1</c>, <c>Max+1</c>, counter
        /// statis, maupun lock tingkat aplikasi, yang ketiganya dilarang <c>QBE-CODE-003</c>.
        /// </para>
        /// <para>
        /// Lock ini dipegang <b>database</b> dan ber-scope pada kunci nomor, sehingga ia tetap
        /// benar walau aplikasi berjalan lebih dari satu instance. Ia lepas sendiri saat
        /// transaction berakhir, jadi tidak ada lock yang tertinggal bila permintaan gagal.
        /// </para>
        /// <para>
        /// <b>Pembagian kunci.</b> <c>SequenceKey</c> memuat awalan jenis jurnal dan
        /// <c>ScopeKey</c> memuat badan hukum beserta bulan akuntansinya. Dengan begitu
        /// <c>JU/2026/09/00001</c> dan <c>JP/2026/09/00001</c> dapat hidup berdampingan — keduanya
        /// nomor yang berbeda — sementara dua jurnal <c>JU</c> pada badan hukum dan bulan yang
        /// sama tidak akan pernah memperoleh urutan yang sama.
        /// </para>
        /// <para>
        /// <b>Bulannya diambil dari <see cref="AccJournal.AccountingDate"/></b>, bukan dari waktu
        /// permintaan. Nomor jurnal memuat bulan di dalam dirinya, sehingga jurnal bertanggal
        /// akuntansi September yang disusun pada Oktober tetap bernomor September.
        /// </para>
        /// <para>
        /// Nomor terlewat diizinkan (<c>ACC-DEC-014</c>): bila transaction gagal setelah nomor
        /// dialokasikan, penambahan <c>CurrentValue</c> ikut dibatalkan pada rollback, tetapi
        /// urutan tetap boleh berlubang tanpa dianggap cacat. Nomor kembar tidak pernah
        /// diizinkan, dan unique index <c>(LegalEntityId, JournalNumber)</c> menjadi jaring
        /// terakhirnya.
        /// </para>
        /// <para>
        /// Dibuat <c>public static</c> menerima <see cref="ApplicationDbContext"/> supaya
        /// pembalikan jurnal pada `BE-ACC-013` memakai alokator yang sama tanpa registrasi DI
        /// baru, sesuai <c>02-backend-architecture.md</c> bagian 6.
        /// </para>
        /// </remarks>
        /// <exception cref="InvalidOperationException">
        /// Bila dipanggil di luar transaction pada penyedia relasional. Alokasi tanpa transaction
        /// tidak dapat dijamin atomik, dan gagal keras lebih baik daripada diam-diam menghasilkan
        /// nomor kembar.
        /// </exception>
        public static async Task<string> AlokasikanNomorJurnalAsync(
            ApplicationDbContext db,
            string numberPrefix,
            Guid legalEntityId,
            DateTime accountingDate,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var awalan = numberPrefix.Trim().ToUpperInvariant();
            var tanggal = accountingDate.Date;

            var sequenceKey = AwalanKunciDeret + awalan;
            var scopeKey = $"{legalEntityId:N}_{tanggal.ToString("yyyyMM", CultureInfo.InvariantCulture)}";

            if (db.Database.CurrentTransaction is null)
            {
                throw new InvalidOperationException(
                    "Alokasi nomor jurnal wajib berada di dalam transaction.");
            }

            // pg_advisory_xact_lock hanya ada di PostgreSQL. Pada penyedia lain — SQLite yang
            // dipakai sebagian test — alokasi tetap berjalan di dalam transaction, tetapi
            // kebenarannya saat berbarengan hanya dapat dibuktikan pada PostgreSQL sungguhan.
            // Itulah sebabnya acceptance (3) menuntut test integrasi terhadap database nyata.
            if (db.Database.IsNpgsql())
            {
                var kunci = $"ACC_NUMBER_{sequenceKey}_{scopeKey}";
                await db.Database.ExecuteSqlRawAsync(
                    "SELECT pg_advisory_xact_lock(hashtext({0}));", [kunci], ct);
            }

            var deret = await db.Set<AccNumberSeries>()
                .FirstOrDefaultAsync(x => x.SequenceKey == sequenceKey && x.ScopeKey == scopeKey, ct);

            if (deret is null)
            {
                deret = new AccNumberSeries
                {
                    Id = Guid.NewGuid(),
                    SequenceKey = sequenceKey,
                    ScopeKey = scopeKey,
                    ResetPolicy = KebijakanReset,
                    CurrentValue = 1,
                    LastAllocatedAt = DateTimeOffset.UtcNow,
                    CreateDateTime = DateTime.UtcNow,
                    CreateBy = actorUserId
                };

                db.Set<AccNumberSeries>().Add(deret);
            }
            else
            {
                checked { deret.CurrentValue++; }
                deret.LastAllocatedAt = DateTimeOffset.UtcNow;
                deret.UpdateDateTime = DateTime.UtcNow;
                deret.UpdateBy = actorUserId;
            }

            var urutan = deret.CurrentValue.ToString($"D{LebarUrutan}", CultureInfo.InvariantCulture);

            return $"{awalan}/{tanggal.ToString("yyyy", CultureInfo.InvariantCulture)}"
                 + $"/{tanggal.ToString("MM", CultureInfo.InvariantCulture)}/{urutan}";
        }

        // ------------------------------------------------------------------
        // Pemeriksaan isian — ACC-VALIDATION-0.2 bagian 3
        // ------------------------------------------------------------------

        private sealed class HasilPersiapan<T>
        {
            public AccountingServiceResult<T>? Gagal { get; init; }

            public AccJournalType? JenisJurnal { get; init; }

            public AccAccountingPeriod? Periode { get; init; }

            public List<AccJournalLine> Baris { get; init; } = new();
        }

        /// <summary>
        /// Memeriksa seluruh isian dan menyusun baris jurnal yang siap disimpan. Dipakai bersama
        /// oleh <see cref="CreateAsync"/> dan <see cref="UpdateAsync"/> supaya aturan yang sama
        /// tidak ditulis dua kali dengan pesan yang berbeda-beda.
        /// </summary>
        private async Task<HasilPersiapan<T>> SiapkanAsync<T>(
            Guid legalEntityId,
            Guid journalTypeId,
            DateTime accountingDate,
            string? description,
            List<CreateJournalLineRequest> lines,
            CancellationToken ct)
        {
            var jenis = journalTypeId == Guid.Empty
                ? null
                : await _db.Set<AccJournalType>()
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == journalTypeId && !x.IsDelete && x.IsActive, ct);

            if (jenis is null) return Tolak<T>(StatusCodes.Status400BadRequest, "Jenis jurnal wajib dipilih.");

            if (accountingDate == default)
                return Tolak<T>(StatusCodes.Status400BadRequest, "Tanggal akuntansi wajib diisi.");

            var keterangan = description?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(keterangan) || keterangan.Length > 500)
            {
                return Tolak<T>(
                    StatusCodes.Status400BadRequest,
                    "Keterangan jurnal wajib diisi dan maksimal 500 karakter.");
            }

            var tanggal = accountingDate.Date;

            var periode = await _db.Set<AccAccountingPeriod>()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => !x.IsDelete
                         && x.LegalEntityId == legalEntityId
                         && x.StartDate <= tanggal
                         && x.EndDate >= tanggal, ct);

            if (periode is null)
            {
                return Tolak<T>(
                    StatusCodes.Status422UnprocessableEntity,
                    $"Belum ada periode akuntansi untuk {NamaBulan[tanggal.Month - 1]} "
                    + $"{tanggal.Year.ToString(CultureInfo.InvariantCulture)}. "
                    + "Minta administrator membangkitkan periode tahun buku ini.");
            }

            // Aturan status periode dipakai ulang dari `BE-ACC-009` — bentuk tunggalnya ada di
            // AccAccountingPeriodService, sehingga Accounting tidak punya dua tafsir yang
            // berbeda atas status periode. Lihat catatan ACC-TD-014: menolak sejak penyimpanan
            // draft adalah pemeriksaan yang LEBIH AWAL daripada yang didaftar
            // `ACC-VALIDATION-0.2` bagian 3, dan menunggu ratifikasi owner. `BE-ACC-011` tetap
            // wajib memeriksanya ulang saat pengajuan dan pengesahan, karena periode dapat
            // berubah status setelah draft tersimpan.
            var alasanPeriode = await AccAccountingPeriodService.AlasanPenolakanJenisJurnalAsync(
                _db, periode.Id, jenis.JournalTypeCode, ct);

            if (alasanPeriode is not null)
                return Tolak<T>(StatusCodes.Status422UnprocessableEntity, alasanPeriode);

            var barisGagal = await SusunBarisAsync<T>(legalEntityId, lines, ct);
            if (barisGagal.Gagal is not null) return barisGagal;

            return new HasilPersiapan<T>
            {
                JenisJurnal = jenis,
                Periode = periode,
                Baris = barisGagal.Baris
            };
        }

        /// <remarks>
        /// Pesan penolakan selalu menyebut <b>nomor baris</b>, sesuai ketentuan kontrak, supaya
        /// petugas tidak perlu menebak baris mana yang salah.
        /// </remarks>
        private async Task<HasilPersiapan<T>> SusunBarisAsync<T>(
            Guid legalEntityId,
            List<CreateJournalLineRequest> lines,
            CancellationToken ct)
        {
            var permintaan = lines ?? new List<CreateJournalLineRequest>();

            if (permintaan.Select(x => x.LineNumber).Distinct().Count() != permintaan.Count)
                return Tolak<T>(StatusCodes.Status400BadRequest, "Nomor baris tidak boleh kembar.");

            var idAkun = permintaan.Select(x => x.AccountId).Distinct().ToList();

            var akunTersedia = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => idAkun.Contains(x.Id) && !x.IsDelete)
                .ToDictionaryAsync(x => x.Id, ct);

            var idUnitBiaya = permintaan
                .Where(x => x.CostCenterId.HasValue)
                .Select(x => x.CostCenterId!.Value)
                .Distinct()
                .ToList();

            var unitBiayaTersedia = await _db.Set<MstCostCenter>()
                .AsNoTracking()
                .Where(x => idUnitBiaya.Contains(x.Id) && !x.IsDelete)
                .ToDictionaryAsync(x => x.Id, ct);

            var hasil = new List<AccJournalLine>();

            foreach (var baris in permintaan.OrderBy(x => x.LineNumber))
            {
                var n = baris.LineNumber;

                // Nilai negatif diperiksa lebih dahulu daripada aturan satu sisi. Keduanya akan
                // sama-sama menolak baris bernilai negatif, tetapi hanya pesan inilah yang
                // memberi tahu petugas cara memperbaikinya.
                if (baris.DebitAmount < 0m || baris.CreditAmount < 0m)
                {
                    return Tolak<T>(
                        StatusCodes.Status400BadRequest,
                        $"Baris ke-{n}: nilai tidak boleh negatif. Untuk membalik arah, "
                        + "pindahkan ke sisi sebaliknya.");
                }

                var debitTerisi = baris.DebitAmount > 0m;
                var kreditTerisi = baris.CreditAmount > 0m;

                if (debitTerisi == kreditTerisi)
                {
                    return Tolak<T>(
                        StatusCodes.Status400BadRequest,
                        $"Baris ke-{n}: isi salah satu saja, debit atau kredit, dan nilainya "
                        + "harus lebih dari nol.");
                }

                if (!akunTersedia.TryGetValue(baris.AccountId, out var akun) || !akun.IsActive)
                {
                    return Tolak<T>(
                        StatusCodes.Status400BadRequest,
                        $"Baris ke-{n}: akun tidak ditemukan atau sudah tidak aktif.");
                }

                if (!akun.IsPostable)
                {
                    return Tolak<T>(
                        StatusCodes.Status409Conflict,
                        $"Baris ke-{n}: akun {akun.AccountCode} adalah akun induk dan tidak "
                        + "dapat menerima transaksi.");
                }

                if (akun.LegalEntityId != legalEntityId)
                {
                    return Tolak<T>(
                        StatusCodes.Status409Conflict,
                        $"Baris ke-{n}: akun {akun.AccountCode} bukan milik badan hukum jurnal ini.");
                }

                if (akun.AccountType == AccountType.Expense && !baris.CostCenterId.HasValue)
                {
                    return Tolak<T>(
                        StatusCodes.Status400BadRequest,
                        $"Baris ke-{n}: akun beban {akun.AccountCode} wajib menyebutkan unit biaya.");
                }

                if (baris.CostCenterId.HasValue)
                {
                    if (!unitBiayaTersedia.TryGetValue(baris.CostCenterId.Value, out var unitBiaya)
                        || !unitBiaya.IsActive
                        || unitBiaya.LegalEntityId != legalEntityId)
                    {
                        return Tolak<T>(
                            StatusCodes.Status409Conflict,
                            $"Baris ke-{n}: unit biaya tidak aktif atau bukan milik badan hukum "
                            + "jurnal ini.");
                    }
                }

                hasil.Add(new AccJournalLine
                {
                    Id = Guid.NewGuid(),
                    LineNumber = n,
                    AccountId = baris.AccountId,
                    CostCenterId = baris.CostCenterId,
                    Description = baris.Description?.Trim(),
                    DebitAmount = baris.DebitAmount,
                    CreditAmount = baris.CreditAmount
                });
            }

            return new HasilPersiapan<T> { Baris = hasil };
        }

        // ------------------------------------------------------------------
        // Control account — BE-ACC-P2-012
        // ------------------------------------------------------------------

        /// <summary>
        /// Kalimat penolakan bila ada control account di antara <paramref name="idAkun"/>, atau
        /// <c>null</c> bila tidak ada (<c>ACC-DEC-064</c>, <c>ACC-VALIDATION-0.7</c> bagian 3b).
        /// </summary>
        /// <remarks>
        /// <para>
        /// Seluruh akun control yang ditemukan disebut sekaligus, bukan hanya yang pertama:
        /// penolakan satu per satu memaksa petugas menyimpan berulang kali hanya untuk menemukan
        /// semuanya.
        /// </para>
        /// <para>
        /// Dibuat <c>public static</c> menerima <see cref="ApplicationDbContext"/> supaya
        /// <c>AccRecurringJournalService</c> memakai pemeriksaan dan kalimat yang sama persis
        /// tanpa registrasi DI baru — <c>02-backend-architecture.md</c> bagian 6.
        /// </para>
        /// </remarks>
        public static async Task<string?> AlasanControlAccountAsync(
            ApplicationDbContext db,
            IEnumerable<Guid> idAkun,
            string jalur,
            CancellationToken ct = default)
        {
            var daftar = idAkun.Where(x => x != Guid.Empty).Distinct().ToList();

            if (daftar.Count == 0) return null;

            var akunControl = await db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => daftar.Contains(x.Id) && !x.IsDelete && x.IsControlAccount)
                .OrderBy(x => x.AccountCode)
                .Select(x => new { x.AccountCode, x.AccountName })
                .ToListAsync(ct);

            if (akunControl.Count == 0) return null;

            var sebutan = string.Join(", ", akunControl.Select(x => $"{x.AccountCode} {x.AccountName}"));

            return $"Akun {sebutan} hanya dapat dicatat lewat kejadian akuntansi, bukan {jalur}.";
        }

        private static AccountingServiceResult<T> TolakControlAccount<T>(string alasan)
            => AccountingServiceResult<T>.Fail(StatusCodes.Status422UnprocessableEntity, alasan);

        /// <summary>
        /// Larangan control account saat pengajuan.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Pengajuan memakai endpoint yang sama bagi jurnal manual, draft hasil template, jurnal
        /// pembalik yang ditolak lalu diajukan ulang, dan jurnal penutup tahun. Karena
        /// <see cref="AccJournal"/> tidak menyimpan asal-usulnya, pengecualiannya diturunkan dari
        /// <b>data</b> jurnal — lihat <see cref="BerasalDariJalurOtomatisAsync"/>.
        /// </para>
        /// <para>
        /// Yang terutama ditangkap di sini adalah draft yang tersimpan <b>sebelum</b> akunnya
        /// ditandai control, termasuk draft yang sudah ada sebelum aturan ini berlaku. Draft yang
        /// barisnya diubah lewat Form Jurnal sudah diperiksa di <see cref="UpdateAsync"/>.
        /// </para>
        /// </remarks>
        private async Task<AccountingServiceResult<T>?> PeriksaControlAccountSaatDiajukanAsync<T>(
            AccJournal jurnal,
            CancellationToken ct)
        {
            var baris = jurnal.Lines.Where(x => !x.IsDelete).ToList();

            var alasan = await AlasanControlAccountAsync(
                _db, baris.Select(x => x.AccountId), JalurJurnalManual, ct);

            // Tidak menyentuh control account sama sekali: asal-usulnya tidak perlu dinilai.
            if (alasan is null) return null;

            return await BerasalDariJalurOtomatisAsync(jurnal, baris, ct)
                ? null
                : TolakControlAccount<T>(alasan);
        }

        /// <summary>
        /// Apakah jurnal ini lahir dari jalur yang sah menuju control account menurut
        /// acceptance (2) <c>BE-ACC-P2-012</c>.
        /// </summary>
        /// <remarks>
        /// <para>
        /// <b>Kode jenis jurnal saja tidak pernah cukup.</b> Form Jurnal menerima jenis apa pun,
        /// termasuk <c>JB</c> dan <c>JT</c>: pada 11 September 2026 satu-satunya jurnal di basis
        /// data dev, <c>JB/2026/09/00001</c>, berjenis Jurnal Pembalik tetapi dibuat lewat Form
        /// Jurnal. Tiga jalur dikenali dari jejak datanya masing-masing:
        /// </para>
        /// <list type="number">
        /// <item><b>Draft hasil template</b> — ada <see cref="AccRecurringJournalRun"/> yang
        /// menunjuk jurnal ini. Templatenya sudah diperiksa saat disimpan dan diaktifkan
        /// (<c>ACC-DEC-073</c>).</item>
        /// <item><b>Pembalikan penuh</b> — <c>ReversalOfJournalId</c> terisi, cara koreksinya
        /// <c>FullReversal</c>, dan barisnya masih persis kebalikan jurnal asal
        /// (<c>ACC-DEC-072</c>). Begitu barisnya berbeda dari cermin jurnal asal, ia bukan lagi
        /// pembalikan.</item>
        /// <item><b>Jurnal penutup tahun</b> — berjenis <c>JT</c> <b>dan</b> setiap barisnya
        /// berakun Pendapatan, Beban, atau Ekuitas. Itulah bentuk yang disusun
        /// <c>AccYearEndClosingService.SusunRencanaAsync</c>: saldo akun <c>Revenue</c> dan
        /// <c>Expense</c>, ditambah satu akun laba ditahan yang wajib <c>Equity</c>. Jalur itu
        /// tidak menyimpan penanda apa pun; jurnalnya dibuat lewat <see cref="CreateAsync"/> yang
        /// sama. Jurnal <c>JT</c> yang menyentuh Kas, Piutang, atau Utang karena itu
        /// <b>bukan</b> hasil tutup tahun.</item>
        /// </list>
        /// <para>
        /// Jalur kejadian akuntansi (<c>P2-1</c>) belum ada di kode. Kelak cukup tidak melewati
        /// jalur manual.
        /// </para>
        /// </remarks>
        private async Task<bool> BerasalDariJalurOtomatisAsync(
            AccJournal jurnal,
            List<AccJournalLine> baris,
            CancellationToken ct)
        {
            var hasilTemplate = await _db.Set<AccRecurringJournalRun>()
                .AsNoTracking()
                .AnyAsync(x => x.JournalId == jurnal.Id && !x.IsDelete, ct);

            if (hasilTemplate) return true;

            var hasilKejadian = await _db.Set<AccAccountingEvent>()
                .AsNoTracking()
                .AnyAsync(x => x.JournalId == jurnal.Id && !x.IsDelete, ct);

            if (hasilKejadian) return true;

            if (jurnal.ReversalOfJournalId.HasValue
                && jurnal.CorrectionType == JournalCorrectionType.FullReversal)
            {
                return await MencerminkanJurnalAsalAsync(jurnal.ReversalOfJournalId.Value, baris, ct);
            }

            return jurnal.JournalType?.JournalTypeCode == KodeJenisTutupTahun
                   && baris.All(x => x.Account is not null
                                     && (x.Account.AccountType is AccountType.Revenue
                                                                 or AccountType.Expense
                                                                 or AccountType.Equity));
        }

        /// <summary>
        /// Apakah <paramref name="baris"/> persis kebalikan baris jurnal asalnya: akun dan unit
        /// biaya yang sama, nilai yang bertukar sisi.
        /// </summary>
        private async Task<bool> MencerminkanJurnalAsalAsync(
            Guid idJurnalAsal,
            List<AccJournalLine> baris,
            CancellationToken ct)
        {
            var cermin = await _db.Set<AccJournalLine>()
                .AsNoTracking()
                .Where(x => x.JournalId == idJurnalAsal && !x.IsDelete)
                .Select(x => new
                {
                    x.AccountId,
                    x.CostCenterId,
                    Debit = x.CreditAmount,
                    Kredit = x.DebitAmount
                })
                .ToListAsync(ct);

            if (cermin.Count != baris.Count) return false;

            var harapan = cermin
                .Select(x => (x.AccountId, x.CostCenterId, x.Debit, x.Kredit))
                .OrderBy(x => x.AccountId)
                .ThenBy(x => x.CostCenterId)
                .ThenBy(x => x.Debit)
                .ThenBy(x => x.Kredit)
                .ToList();

            var nyata = baris
                .Select(x => (x.AccountId, x.CostCenterId, Debit: x.DebitAmount, Kredit: x.CreditAmount))
                .OrderBy(x => x.AccountId)
                .ThenBy(x => x.CostCenterId)
                .ThenBy(x => x.Debit)
                .ThenBy(x => x.Kredit)
                .ToList();

            return harapan.SequenceEqual(nyata);
        }

        // ------------------------------------------------------------------
        // Pembantu
        // ------------------------------------------------------------------

        /// <summary>
        /// Apakah penyimpanan gagal karena unique index pembalik tunggal — bukan karena sebab
        /// lain seperti check constraint baris jurnal atau deret nomor.
        /// </summary>
        /// <remarks>
        /// Sengaja dipersempit pada <b>nama index</b>, tidak menangkap seluruh
        /// <see cref="DbUpdateException"/>: kegagalan lain di jalur pembalikan adalah kegagalan
        /// sungguhan dan tidak boleh terbaca sebagai "sudah pernah dibalik". Pola pengenalan
        /// <c>PostgresException</c> mengikuti <c>BillingFolioService</c>.
        /// </remarks>
        private static bool MelanggarIndexPembalikTunggal(DbUpdateException exception)
        {
            var postgresException = exception.InnerException as PostgresException;

            return postgresException?.SqlState == PostgresErrorCodes.UniqueViolation
                   && string.Equals(
                       postgresException.ConstraintName,
                       NamaIndexPembalikTunggal,
                       StringComparison.Ordinal);
        }

        private static HasilPersiapan<T> Tolak<T>(int statusCode, string pesan)
            => new() { Gagal = AccountingServiceResult<T>.Fail(statusCode, pesan) };

        private static AccountingServiceResult<T> TidakDitemukan<T>()
            => AccountingServiceResult<T>.Fail(StatusCodes.Status404NotFound, "Jurnal tidak ditemukan.");

        private static string NamaPeriode(AccAccountingPeriod periode)
            => $"{NamaBulan[periode.PeriodMonth - 1]} "
             + periode.FiscalYear.ToString(CultureInfo.InvariantCulture);

        /// <summary>
        /// Menolak penyuntingan menurut status, dengan pesan yang tepat per status.
        /// </summary>
        /// <remarks>
        /// Pesannya diambil kata demi kata dari `ACC-STATE-0.1` bagian 1.2. Pesan yang berbeda
        /// per status bukan kemewahan: "tidak dapat diubah" saja membuat petugas menebak apakah
        /// jurnalnya perlu ditolak dulu, sudah disahkan, atau sedang dinilai orang lain.
        ///
        /// <c>Rejected</c> sengaja **boleh** disunting: `ACC-STATE-0.1` bagian 1.1 menyediakan
        /// perpindahan <c>Rejected</c> → <c>Draft</c> lewat penyuntingan oleh pembuatnya.
        /// </remarks>
        private static AccountingServiceResult<T>? PeriksaDapatDisunting<T>(
            AccJournal jurnal,
            bool untukPenghapusan)
        {
            if (jurnal.JournalStatus is JournalStatus.Draft or JournalStatus.Rejected)
            {
                // Jurnal yang ditolak boleh disunting, tetapi tidak boleh dihapus — riwayat
                // penolakannya adalah jejak audit yang sudah terbentuk.
                if (!untukPenghapusan || jurnal.JournalStatus == JournalStatus.Draft) return null;

                return AccountingServiceResult<T>.Fail(
                    StatusCodes.Status409Conflict,
                    "Jurnal yang sudah pernah ditolak tidak dapat dihapus. Perbaiki lalu ajukan kembali.");
            }

            var pesan = (jurnal.JournalStatus, untukPenghapusan) switch
            {
                (JournalStatus.Posted, false) =>
                    "Jurnal yang sudah disahkan tidak dapat diubah. Gunakan pembalikan atau "
                    + "jurnal penyesuaian.",
                (JournalStatus.Posted, true) =>
                    "Jurnal yang sudah disahkan tidak dapat dihapus.",
                (JournalStatus.PendingApproval, _) =>
                    "Jurnal sedang menunggu persetujuan dan tidak dapat diubah.",
                (JournalStatus.Approved, _) =>
                    "Jurnal sudah disetujui dan tidak dapat diubah. Minta penolakan lebih dahulu "
                    + "bila perlu diperbaiki.",
                _ => $"Jurnal {jurnal.JournalNumber} tidak dapat diubah pada status ini."
            };

            return AccountingServiceResult<T>.Fail(StatusCodes.Status409Conflict, pesan);
        }

        private Task<AccJournal?> MuatLengkapAsync(Guid id, bool lacak, CancellationToken ct)
        {
            IQueryable<AccJournal> q = _db.Set<AccJournal>()
                .Include(x => x.JournalType)
                .Include(x => x.AccountingPeriod)
                .Include(x => x.ReversalOfJournal)
                .Include(x => x.Lines.Where(l => !l.IsDelete))
                    .ThenInclude(l => l.Account)
                .Include(x => x.Lines.Where(l => !l.IsDelete))
                    .ThenInclude(l => l.CostCenter);

            if (!lacak) q = q.AsNoTracking();

            return q.FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);
        }

        /// <summary>
        /// Menerjemahkan Guid aktor menjadi nama yang dapat dibaca manusia, dalam SATU kueri.
        /// </summary>
        /// <remarks>
        /// Meniru pola yang sudah dipakai <c>NurseStationClusterController</c>: kumpulkan idnya,
        /// satu kueri batch, lalu petakan. Pemilihan nama sengaja dikerjakan di memori — jumlah
        /// aktor per jurnal paling banyak empat, dan <c>string.IsNullOrWhiteSpace</c> tidak
        /// dijamin dapat diterjemahkan provider. Nama kosong karena itu ikut tersaring, bukan
        /// hanya nama yang null.
        /// </remarks>
        private async Task<IReadOnlyDictionary<Guid, string?>> AmbilNamaAktorAsync(
            IEnumerable<Guid?> idAktor,
            CancellationToken ct)
        {
            var unik = idAktor
                .Where(x => x.HasValue && x.Value != Guid.Empty)
                .Select(x => x!.Value)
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
                x => PilihNamaPertama(x.DisplayName, x.UserName, x.Email, x.UserCode));
        }

        private static string? PilihNamaPertama(params string?[] kandidat) =>
            kandidat.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x));

        private static string? NamaAktor(
            IReadOnlyDictionary<Guid, string?> namaAktor,
            Guid? idAktor) =>
            idAktor is null || idAktor.Value == Guid.Empty
                ? null
                : namaAktor.TryGetValue(idAktor.Value, out var nama) ? nama : null;

        private async Task<JournalDetailResponse> PetakanRincianAsync(
            AccJournal jurnal,
            Guid actorUserId,
            JournalActorPermissions? izin,
            CancellationToken ct)
        {
            // Jurnal yang sudah pernah dibalik tidak boleh dibalik lagi (`ACC-DEC-006`), jadi
            // `reverse` pun tidak boleh muncul sebagai tindakan yang tersedia.
            var sudahDibalik = await _db.Set<AccJournal>()
                .AsNoTracking()
                .AnyAsync(x => x.ReversalOfJournalId == jurnal.Id && !x.IsDelete, ct);

            var sumber = await CariKejadianSumberAsync(jurnal.Id, ct);

            var riwayat = await _db.Set<AccJournalApproval>()
                .AsNoTracking()
                .Where(x => x.JournalId == jurnal.Id && !x.IsDelete)
                .OrderBy(x => x.ActionAt)
                .Select(x => new JournalApprovalResponse
                {
                    ApprovalAction = x.ApprovalAction,
                    ActionBy = x.ActionBy,
                    ActionAt = x.ActionAt,
                    Reason = x.Reason,
                    ApprovalRound = x.ApprovalRound,
                    ApprovalLevel = x.ApprovalLevel
                })
                .ToListAsync(ct);

            var putaran = await _db.Set<AccJournalApprovalRound>()
                .AsNoTracking()
                .Where(x => x.JournalId == jurnal.Id && !x.IsDelete)
                .OrderByDescending(x => x.RoundNumber)
                .Select(x => new JournalApprovalRoundResponse
                {
                    RoundNumber = x.RoundNumber,
                    JournalTypeId = x.JournalTypeId,
                    JournalTypeCode = x.JournalType != null ? x.JournalType.JournalTypeCode : string.Empty,
                    JournalTypeName = x.JournalType != null ? x.JournalType.JournalTypeName : string.Empty,
                    BasisAmount = x.BasisAmount,
                    RuleStartAmount = x.RuleStartAmount,
                    RequiredLevels = x.RequiredApprovalLevels,
                    SubmittedBy = x.SubmittedBy,
                    SubmittedAt = x.SubmittedAt
                })
                .ToListAsync(ct);

            // ACC-GAP-011 — riwayat persetujuan menjawab pertanyaan audit "siapa menyetujui apa
            // dan kapan". Tanpa nama, ia hanya menjawab dua dari tiga. Nama diambil SEKALI untuk
            // seluruh aktor pada jurnal ini, bukan per baris, supaya tidak menjadi N+1.
            var namaAktor = await AmbilNamaAktorAsync(
                riwayat.Select(x => (Guid?)x.ActionBy)
                    .Append(jurnal.SubmittedBy)
                    .Append(jurnal.ApprovedBy)
                    .Append(jurnal.PostedBy)
                    .Concat(putaran.Select(x => (Guid?)x.SubmittedBy)),
                ct);

            foreach (var baris in riwayat)
            {
                baris.ActionByName = NamaAktor(namaAktor, baris.ActionBy);
            }

            var kemajuan = SusunKemajuanPersetujuan(jurnal, putaran, riwayat, namaAktor);

            var sudahMenyetujuiPutaranIni = jurnal.ApprovalRound > 0
                && riwayat.Any(x => x.ApprovalAction == JournalApprovalAction.Approved
                                    && x.ApprovalRound == jurnal.ApprovalRound
                                    && x.ActionBy == actorUserId);

            return new JournalDetailResponse
            {
                Id = jurnal.Id,
                LegalEntityId = jurnal.LegalEntityId,
                JournalNumber = jurnal.JournalNumber,
                JournalTypeId = jurnal.JournalTypeId,
                JournalTypeCode = jurnal.JournalType?.JournalTypeCode ?? string.Empty,
                JournalTypeName = jurnal.JournalType?.JournalTypeName ?? string.Empty,
                AccountingPeriodId = jurnal.AccountingPeriodId,
                PeriodCode = jurnal.AccountingPeriod?.PeriodCode ?? string.Empty,
                DocumentNumber = jurnal.DocumentNumber,
                DocumentDate = jurnal.DocumentDate,
                AccountingDate = jurnal.AccountingDate,
                Description = jurnal.Description,
                JournalStatus = jurnal.JournalStatus,
                TotalDebit = jurnal.TotalDebit,
                TotalCredit = jurnal.TotalCredit,
                IsBalanced = jurnal.TotalDebit == jurnal.TotalCredit && jurnal.Lines.Count > 0,
                SubmittedBy = jurnal.SubmittedBy,
                SubmittedByName = NamaAktor(namaAktor, jurnal.SubmittedBy),
                SubmittedAt = jurnal.SubmittedAt,
                ApprovedBy = jurnal.ApprovedBy,
                ApprovedByName = NamaAktor(namaAktor, jurnal.ApprovedBy),
                ApprovedAt = jurnal.ApprovedAt,
                PostedBy = jurnal.PostedBy,
                PostedByName = NamaAktor(namaAktor, jurnal.PostedBy),
                PostedAt = jurnal.PostedAt,
                RejectionReason = jurnal.RejectionReason,
                ReversalOfJournalId = jurnal.ReversalOfJournalId,
                ReversalOfJournalNumber = jurnal.ReversalOfJournal?.JournalNumber,
                CorrectionType = jurnal.CorrectionType,
                SourceAccountingEventId = sumber?.Id,
                SourceAccountingEventNumber = sumber?.EventNumber,
                CreateDateTime = jurnal.CreateDateTime,
                CreateBy = jurnal.CreateBy,
                Lines = jurnal.Lines
                    .OrderBy(x => x.LineNumber)
                    .Select(x => new JournalLineResponse
                    {
                        Id = x.Id,
                        LineNumber = x.LineNumber,
                        AccountId = x.AccountId,
                        AccountCode = x.Account?.AccountCode ?? string.Empty,
                        AccountName = x.Account?.AccountName ?? string.Empty,
                        CostCenterId = x.CostCenterId,
                        CostCenterName = x.CostCenter?.CostCenterName,
                        Description = x.Description,
                        DebitAmount = x.DebitAmount,
                        CreditAmount = x.CreditAmount
                    })
                    .ToList(),
                Approvals = riwayat,
                ApprovalProgress = kemajuan,
                AvailableActions = TindakanTersedia(
                    jurnal,
                    actorUserId,
                    izin ?? JournalActorPermissions.Kosong,
                    sudahDibalik,
                    sumber is not null,
                    JenisJurnalAlokasi(jurnal.JournalType?.JournalTypeCode),
                    sudahMenyetujuiPutaranIni)
            };
        }

        private static JournalApprovalProgressResponse SusunKemajuanPersetujuan(
            AccJournal jurnal,
            List<JournalApprovalRoundResponse> putaran,
            List<JournalApprovalResponse> riwayat,
            IReadOnlyDictionary<Guid, string?> namaAktor)
        {
            var menunggu = jurnal.JournalStatus == JournalStatus.PendingApproval;
            int? tingkatBerjalan = menunggu ? jurnal.CurrentApprovalLevel ?? 1 : null;

            var putaranBerjalan = jurnal.ApprovalRound > 0
                ? putaran.FirstOrDefault(x => x.RoundNumber == jurnal.ApprovalRound)
                : null;

            foreach (var p in putaran)
            {
                var riwayatPutaran = riwayat.Where(x => x.ApprovalRound == p.RoundNumber).ToList();
                var penolakan = riwayatPutaran.LastOrDefault(x => x.ApprovalAction == JournalApprovalAction.Rejected);
                var masihMenunggu = menunggu && p.RoundNumber == jurnal.ApprovalRound;

                p.SubmittedByName = NamaAktor(namaAktor, p.SubmittedBy);

                p.Levels = Enumerable.Range(1, Math.Max(p.RequiredLevels, 1))
                    .Select(tingkat =>
                    {
                        var setuju = riwayatPutaran.FirstOrDefault(x =>
                            x.ApprovalAction == JournalApprovalAction.Approved && x.ApprovalLevel == tingkat);

                        if (setuju is not null)
                        {
                            return KeadaanTingkat(tingkat, JournalApprovalLevelState.Approved, setuju);
                        }

                        if (penolakan is not null && penolakan.ApprovalLevel == tingkat)
                        {
                            return KeadaanTingkat(tingkat, JournalApprovalLevelState.Rejected, penolakan);
                        }

                        return KeadaanTingkat(
                            tingkat,
                            masihMenunggu && tingkat == tingkatBerjalan
                                ? JournalApprovalLevelState.Waiting
                                : JournalApprovalLevelState.NotReached,
                            null);
                    })
                    .ToList();

                p.Outcome = penolakan is not null
                    ? JournalApprovalRoundOutcome.Rejected
                    : p.Levels.All(x => x.State == JournalApprovalLevelState.Approved)
                        ? JournalApprovalRoundOutcome.Approved
                        : JournalApprovalRoundOutcome.InProgress;
                p.OutcomeName = NamaHasilPutaran(p.Outcome);

                if (penolakan is not null)
                {
                    p.RejectedLevel = penolakan.ApprovalLevel;
                    p.RejectedBy = penolakan.ActionBy;
                    p.RejectedByName = penolakan.ActionByName;
                    p.RejectedAt = penolakan.ActionAt;
                    p.RejectionReason = penolakan.Reason;
                }
            }

            int? jumlahTingkat = putaranBerjalan is not null
                ? putaranBerjalan.RequiredLevels
                : jurnal.JournalStatus is JournalStatus.PendingApproval or JournalStatus.Approved
                    ? (int?)1
                    : null;

            return new JournalApprovalProgressResponse
            {
                CurrentRound = jurnal.ApprovalRound,
                CurrentLevel = tingkatBerjalan,
                RequiredLevels = jumlahTingkat,
                HasSnapshot = putaranBerjalan is not null,
                Rounds = putaran
            };
        }

        private static JournalApprovalLevelResponse KeadaanTingkat(
            int tingkat,
            JournalApprovalLevelState keadaan,
            JournalApprovalResponse? tindakan)
            => new()
            {
                Level = tingkat,
                State = keadaan,
                StateName = NamaKeadaanTingkat(keadaan),
                ActionBy = tindakan?.ActionBy,
                ActionByName = tindakan?.ActionByName,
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
            _ => "Berjalan"
        };

        /// <summary>
        /// Acceptance (6) `BE-ACC-011` — status, hak akses, dan aturan pembuat-bukan-penyetuju
        /// digabung menjadi satu daftar.
        /// </summary>
        /// <remarks>
        /// Ketiganya harus terpenuhi sekaligus. Sebuah tindakan hanya muncul bila status jurnal
        /// mengizinkannya (`ACC-STATE-0.1` bagian 1.1), pengguna memegang hak aksesnya, dan —
        /// khusus <c>approve</c> — pengguna bukan pembuat jurnalnya (<c>ACC-DEC-016</c>).
        ///
        /// <c>reject</c> sengaja **tidak** ikut dibatasi aturan pembuat: menolak jurnal sendiri
        /// tidak berbahaya, dan itu jalan keluar yang wajar ketika pembuatnya sendiri menyadari
        /// jurnalnya keliru sesudah diajukan.
        /// </remarks>
        private static List<string> TindakanTersedia(
            AccJournal jurnal,
            Guid actorUserId,
            JournalActorPermissions izin,
            bool sudahDibalik,
            bool hasilKejadian,
            bool jurnalAlokasi,
            bool sudahMenyetujuiPutaranIni)
        {
            var tindakan = new List<string>();
            var pembuatnyaSendiri = jurnal.CreateBy == actorUserId;
            var bolehTingkatBerjalan = izin.BolehTingkat(jurnal.CurrentApprovalLevel ?? 1);

            switch (jurnal.JournalStatus)
            {
                case JournalStatus.Draft:
                    if (izin.CanUpdate && !hasilKejadian && !jurnalAlokasi) tindakan.Add("update");
                    if (izin.CanDelete) tindakan.Add("delete");
                    if (izin.CanSubmit) tindakan.Add("submit");
                    break;

                case JournalStatus.Rejected:
                    if (izin.CanUpdate && !hasilKejadian && !jurnalAlokasi) tindakan.Add("update");
                    if (izin.CanDelete && (hasilKejadian || jurnalAlokasi)) tindakan.Add("delete");
                    if (izin.CanSubmit && !jurnalAlokasi) tindakan.Add("submit");
                    break;

                case JournalStatus.PendingApproval:
                    if (bolehTingkatBerjalan && !pembuatnyaSendiri && !sudahMenyetujuiPutaranIni) tindakan.Add("approve");
                    if (bolehTingkatBerjalan) tindakan.Add("reject");
                    break;

                case JournalStatus.Approved:
                    if (izin.CanPost) tindakan.Add("post");
                    if (izin.CanApprove) tindakan.Add("reject");
                    break;

                case JournalStatus.Posted:
                    if (izin.CanReverse && !sudahDibalik) tindakan.Add("reverse");
                    break;
            }

            return tindakan;
        }
    }
}

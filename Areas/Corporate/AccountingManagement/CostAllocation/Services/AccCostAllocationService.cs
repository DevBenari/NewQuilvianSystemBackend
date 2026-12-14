using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Budget.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.PostingRule.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.RecurringJournal.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Repositories;
using System.Globalization;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Services
{
    public partial class AccCostAllocationService
    {
        private readonly ApplicationDbContext _db;

        private readonly AccJournalService _journal;

        public AccCostAllocationService(ApplicationDbContext db, AccJournalService journal)
        {
            _db = db;
            _journal = journal;
        }

        public const int BatasTujuan = 200;

        public const int PanjangSatuanMaksimum = 50;

        public const int PanjangKeteranganMaksimum = 500;

        public const decimal BatasAngkaDasar = 99_999_999_999_999.9999m;

        private const int PagarTingkatAkun = 10;

        private const string PesanBadanHukumWajib = "Badan hukum wajib dipilih.";

        private const string PesanUnitTidakDitemukan = "Unit biaya tidak ditemukan.";

        private const string PesanAkunTidakDitemukan = "Akun tidak ditemukan.";

        private const string PesanAturanTidakDitemukan = "Aturan alokasi tidak ditemukan.";

        private static readonly CultureInfo BudayaIndonesia = CultureInfo.GetCultureInfo("id-ID");

        public async Task<AccountingServiceResult<CostCenterClassificationListResponse>> GetCostCentersAsync(
            Guid legalEntityId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<CostCenterClassificationListResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (legalEntityId == Guid.Empty)
                return Gagal<CostCenterClassificationListResponse>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            var unit = await _db.Set<MstCostCenter>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId)
                .OrderBy(x => x.CostCenterCode)
                .Select(x => new InfoUnit(x.Id, x.LegalEntityId, x.CostCenterCode, x.CostCenterName, x.IsActive))
                .ToListAsync(ct);

            var klasifikasi = await _db.Set<AccCostCenterClassification>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId)
                .ToListAsync(ct);

            var barisKlasifikasi = klasifikasi.ToDictionary(x => x.CostCenterId);
            var pemakaian = await HitungPemakaianUnitAsync(legalEntityId, ct);
            var namaAktor = await AmbilNamaAktorAsync(klasifikasi.Select(x => (Guid?)PengubahTerakhir(x)), ct);

            var items = unit
                .Select(x => SusunBarisUnit(x, barisKlasifikasi.GetValueOrDefault(x.Id), pemakaian, namaAktor))
                .ToList();

            var hasil = new CostCenterClassificationListResponse
            {
                LegalEntityId = legalEntityId,
                ProfitCenterCount = items.Count(x => x.Classification == CostCenterClassification.ProfitCenter),
                SupportUnitCount = items.Count(x => x.Classification == CostCenterClassification.SupportUnit),
                UnclassifiedCount = items.Count(x => x.Classification is null),
                Items = items
            };

            return AccountingServiceResult<CostCenterClassificationListResponse>.Ok(
                hasil, "Daftar unit biaya dan klasifikasinya berhasil diambil.");
        }

        public async Task<(AccountingServiceResult<CostCenterClassificationRowResponse> Hasil, bool Berubah)> SetClassificationAsync(
            Guid costCenterId,
            SetCostCenterClassificationRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<CostCenterClassificationRowResponse>(_db, ct);
            if (penjaga is not null) return (penjaga, false);

            if (request.LegalEntityId == Guid.Empty)
                return (Gagal<CostCenterClassificationRowResponse>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib), false);

            if (request.Classification.HasValue && !Enum.IsDefined(request.Classification.Value))
            {
                return (Gagal<CostCenterClassificationRowResponse>(
                    StatusCodes.Status400BadRequest,
                    "Klasifikasi tidak dikenali. Pilih Pusat Laba atau Unit Penunjang."), false);
            }

            var unit = await MuatUnitAsync(new[] { costCenterId }, ct);

            if (!unit.TryGetValue(costCenterId, out var infoUnit))
                return (Gagal<CostCenterClassificationRowResponse>(StatusCodes.Status404NotFound, PesanUnitTidakDitemukan), false);

            if (infoUnit.LegalEntityId != request.LegalEntityId)
            {
                return (Gagal<CostCenterClassificationRowResponse>(
                    StatusCodes.Status409Conflict,
                    $"Unit {infoUnit.Kode} bukan milik badan hukum ini."), false);
            }

            var baris = await _db.Set<AccCostCenterClassification>()
                .FirstOrDefaultAsync(x => x.CostCenterId == costCenterId && !x.IsDelete, ct);

            var lama = baris?.Classification;
            var baru = request.Classification;
            var pemakaian = await HitungPemakaianUnitAsync(infoUnit.LegalEntityId, ct);

            if (lama == baru)
            {
                var tetap = await SusunBarisUnitAsync(infoUnit, baris, pemakaian, ct);

                return (AccountingServiceResult<CostCenterClassificationRowResponse>.Ok(
                    tetap,
                    $"Klasifikasi {Sebut(infoUnit)} tidak berubah: {LabelKlasifikasi(lama)}."), false);
            }

            if (pemakaian.SumberAktif.Contains(costCenterId) && baru != CostCenterClassification.SupportUnit)
            {
                return (Gagal<CostCenterClassificationRowResponse>(
                    StatusCodes.Status409Conflict,
                    $"Unit {Sebut(infoUnit)} masih menjadi sumber aturan aktif dan harus tetap Unit Penunjang. "
                    + "Nonaktifkan aturannya lebih dahulu."), false);
            }

            var jumlahTujuan = pemakaian.TujuanAktif.GetValueOrDefault(costCenterId);
            var jumlahPeta = pemakaian.Peta.GetValueOrDefault(costCenterId);

            if ((jumlahTujuan > 0 || jumlahPeta > 0) && baru != CostCenterClassification.ProfitCenter)
            {
                return (Gagal<CostCenterClassificationRowResponse>(
                    StatusCodes.Status409Conflict,
                    $"Unit {Sebut(infoUnit)} masih menjadi tujuan {jumlahTujuan} aturan aktif atau {jumlahPeta} peta akun "
                    + "dan harus tetap Pusat Laba."), false);
            }

            var sekarang = DateTime.UtcNow;

            if (baris is null)
            {
                _db.Set<AccCostCenterClassification>().Add(new AccCostCenterClassification
                {
                    Id = Guid.NewGuid(),
                    LegalEntityId = infoUnit.LegalEntityId,
                    CostCenterId = costCenterId,
                    Classification = baru!.Value,
                    CreateBy = actorUserId,
                    CreateDateTime = sekarang
                });
            }
            else if (baru is null)
            {
                baris.IsDelete = true;
                baris.DeleteBy = actorUserId;
                baris.DeleteDateTime = sekarang;
            }
            else
            {
                baris.Classification = baru.Value;
                baris.UpdateBy = actorUserId;
                baris.UpdateDateTime = sekarang;
            }

            try
            {
                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (PelanggaranUnik(ex))
            {
                _db.ChangeTracker.Clear();

                return (Gagal<CostCenterClassificationRowResponse>(
                    StatusCodes.Status409Conflict,
                    $"Klasifikasi unit {infoUnit.Kode} baru saja diubah pengguna lain. Muat ulang lalu coba lagi."), false);
            }

            var tersimpan = await _db.Set<AccCostCenterClassification>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.CostCenterId == costCenterId && !x.IsDelete, ct);

            var hasil = await SusunBarisUnitAsync(infoUnit, tersimpan, pemakaian, ct);

            return (AccountingServiceResult<CostCenterClassificationRowResponse>.Ok(
                hasil,
                $"Klasifikasi {Sebut(infoUnit)}: {LabelKlasifikasi(lama)} → {LabelKlasifikasi(baru)}."), true);
        }

        public async Task<AccountingServiceResult<RevenueAccountMappingListResponse>> GetRevenueAccountMappingsAsync(
            Guid legalEntityId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<RevenueAccountMappingListResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (legalEntityId == Guid.Empty)
                return Gagal<RevenueAccountMappingListResponse>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            var susunan = await SusunPetaAkunAsync(legalEntityId, ct);

            var hasil = new RevenueAccountMappingListResponse
            {
                LegalEntityId = legalEntityId,
                MappedAccountCount = susunan.Count(x => x.CostCenterId.HasValue),
                Items = susunan
            };

            return AccountingServiceResult<RevenueAccountMappingListResponse>.Ok(
                hasil, "Peta akun pendapatan berhasil diambil.");
        }

        public async Task<(AccountingServiceResult<RevenueAccountMappingRowResponse> Hasil, bool Berubah)> SetRevenueAccountMappingAsync(
            Guid accountId,
            SetRevenueAccountMappingRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<RevenueAccountMappingRowResponse>(_db, ct);
            if (penjaga is not null) return (penjaga, false);

            if (request.LegalEntityId == Guid.Empty)
                return (Gagal<RevenueAccountMappingRowResponse>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib), false);

            var akun = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => x.Id == accountId && !x.IsDelete)
                .Select(x => new { x.Id, x.LegalEntityId, x.AccountCode, x.AccountName, x.AccountType })
                .FirstOrDefaultAsync(ct);

            if (akun is null)
                return (Gagal<RevenueAccountMappingRowResponse>(StatusCodes.Status404NotFound, PesanAkunTidakDitemukan), false);

            if (akun.LegalEntityId != request.LegalEntityId)
            {
                return (Gagal<RevenueAccountMappingRowResponse>(
                    StatusCodes.Status409Conflict, $"Akun {akun.AccountCode} bukan milik badan hukum ini."), false);
            }

            if (akun.AccountType != AccountType.Revenue)
            {
                return (Gagal<RevenueAccountMappingRowResponse>(
                    StatusCodes.Status409Conflict, "Hanya akun Pendapatan yang dapat dipetakan ke pusat laba."), false);
            }

            var baris = await _db.Set<AccRevenueAccountMapping>()
                .FirstOrDefaultAsync(x => x.AccountId == accountId && !x.IsDelete, ct);

            var lama = baris?.CostCenterId;
            var baru = request.CostCenterId is { } idBaru && idBaru != Guid.Empty ? idBaru : (Guid?)null;

            var unit = await MuatUnitAsync(new[] { lama, baru }.Where(x => x.HasValue).Select(x => x!.Value), ct);

            if (baru.HasValue)
            {
                if (!unit.TryGetValue(baru.Value, out var tujuan))
                    return (Gagal<RevenueAccountMappingRowResponse>(StatusCodes.Status404NotFound, PesanUnitTidakDitemukan), false);

                if (tujuan.LegalEntityId != request.LegalEntityId)
                {
                    return (Gagal<RevenueAccountMappingRowResponse>(
                        StatusCodes.Status409Conflict, $"Unit {tujuan.Kode} bukan milik badan hukum ini."), false);
                }

                var klasifikasi = await KlasifikasiAsync(_db, request.LegalEntityId, ct);

                if (!tujuan.Aktif || klasifikasi.GetValueOrDefault(tujuan.Id) != CostCenterClassification.ProfitCenter)
                {
                    return (Gagal<RevenueAccountMappingRowResponse>(
                        StatusCodes.Status409Conflict, $"Unit {Sebut(tujuan)} bukan Pusat Laba aktif."), false);
                }
            }

            if (lama == baru)
            {
                var tetap = (await SusunPetaAkunAsync(request.LegalEntityId, ct)).First(x => x.AccountId == accountId);

                return (AccountingServiceResult<RevenueAccountMappingRowResponse>.Ok(
                    tetap, $"Peta akun {akun.AccountCode} {akun.AccountName} tidak berubah."), false);
            }

            var sekarang = DateTime.UtcNow;

            if (baris is null)
            {
                _db.Set<AccRevenueAccountMapping>().Add(new AccRevenueAccountMapping
                {
                    Id = Guid.NewGuid(),
                    LegalEntityId = request.LegalEntityId,
                    AccountId = accountId,
                    CostCenterId = baru!.Value,
                    CreateBy = actorUserId,
                    CreateDateTime = sekarang
                });
            }
            else if (baru is null)
            {
                baris.IsDelete = true;
                baris.DeleteBy = actorUserId;
                baris.DeleteDateTime = sekarang;
            }
            else
            {
                baris.CostCenterId = baru.Value;
                baris.UpdateBy = actorUserId;
                baris.UpdateDateTime = sekarang;
            }

            try
            {
                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (PelanggaranUnik(ex))
            {
                _db.ChangeTracker.Clear();

                return (Gagal<RevenueAccountMappingRowResponse>(
                    StatusCodes.Status409Conflict,
                    $"Peta akun {akun.AccountCode} baru saja diubah pengguna lain. Muat ulang lalu coba lagi."), false);
            }

            var hasil = (await SusunPetaAkunAsync(request.LegalEntityId, ct)).First(x => x.AccountId == accountId);

            return (AccountingServiceResult<RevenueAccountMappingRowResponse>.Ok(
                hasil,
                $"Peta akun {akun.AccountCode} {akun.AccountName}: {SebutPeta(lama, unit)} → {SebutPeta(baru, unit)}."), true);
        }

        public async Task<AccountingServiceResult<List<CostAllocationRuleListItemResponse>>> GetRulesAsync(
            Guid legalEntityId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<List<CostAllocationRuleListItemResponse>>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (legalEntityId == Guid.Empty)
                return Gagal<List<CostAllocationRuleListItemResponse>>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            var aturan = await _db.Set<AccCostAllocationRule>()
                .AsNoTracking()
                .Include(x => x.Targets.Where(t => !t.IsDelete))
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId)
                .ToListAsync(ct);

            var unit = await MuatUnitAsync(
                aturan.Select(x => x.SourceCostCenterId).Concat(aturan.SelectMany(x => x.Targets.Select(t => t.TargetCostCenterId))),
                ct);
            var klasifikasi = await KlasifikasiAsync(_db, legalEntityId, ct);
            var namaAktor = await AmbilNamaAktorAsync(aturan.Select(x => (Guid?)PengubahTerakhir(x)), ct);

            var items = aturan
                .Select(x =>
                {
                    var item = new CostAllocationRuleListItemResponse();
                    IsiKepalaAturan(item, x, unit, klasifikasi, namaAktor);
                    return item;
                })
                .OrderBy(x => x.SourceCostCenterCode, StringComparer.Ordinal)
                .ToList();

            return AccountingServiceResult<List<CostAllocationRuleListItemResponse>>.Ok(
                items, "Daftar aturan alokasi berhasil diambil.");
        }

        public async Task<AccountingServiceResult<CostAllocationRuleDetailResponse>> GetRuleAsync(
            Guid id,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<CostAllocationRuleDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var rincian = await SusunRincianAturanAsync(id, ct);

            return rincian is null
                ? Gagal<CostAllocationRuleDetailResponse>(StatusCodes.Status404NotFound, PesanAturanTidakDitemukan)
                : AccountingServiceResult<CostAllocationRuleDetailResponse>.Ok(rincian, "Rincian aturan alokasi berhasil diambil.");
        }

        public async Task<AccountingServiceResult<CostAllocationRuleDetailResponse>> CreateRuleAsync(
            CreateCostAllocationRuleRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<CostAllocationRuleDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (request.LegalEntityId == Guid.Empty)
                return Gagal<CostAllocationRuleDetailResponse>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            var isian = PeriksaIsianAturan(request.BasisUnitName, request.Description);
            if (isian.Galat is not null) return Gagal<CostAllocationRuleDetailResponse>(StatusCodes.Status400BadRequest, isian.Galat);

            if (request.SourceCostCenterId == Guid.Empty)
                return Gagal<CostAllocationRuleDetailResponse>(StatusCodes.Status400BadRequest, "Unit sumber wajib dipilih.");

            var unitSumber = await MuatUnitAsync(new[] { request.SourceCostCenterId }, ct);

            if (!unitSumber.TryGetValue(request.SourceCostCenterId, out var sumber))
                return Gagal<CostAllocationRuleDetailResponse>(StatusCodes.Status404NotFound, PesanUnitTidakDitemukan);

            if (sumber.LegalEntityId != request.LegalEntityId)
            {
                return Gagal<CostAllocationRuleDetailResponse>(
                    StatusCodes.Status409Conflict, $"Unit {sumber.Kode} bukan milik badan hukum ini.");
            }

            var klasifikasi = await KlasifikasiAsync(_db, request.LegalEntityId, ct);

            var keadaanSumber = KeadaanBukanPenunjang(sumber, klasifikasi);
            if (keadaanSumber is not null)
            {
                return Gagal<CostAllocationRuleDetailResponse>(
                    StatusCodes.Status409Conflict,
                    $"Sumber aturan harus Unit Penunjang yang aktif. Unit {Sebut(sumber)} {keadaanSumber}.");
            }

            var sudahAda = await _db.Set<AccCostAllocationRule>()
                .AsNoTracking()
                .AnyAsync(x => !x.IsDelete && x.SourceCostCenterId == sumber.Id, ct);

            if (sudahAda) return Gagal<CostAllocationRuleDetailResponse>(StatusCodes.Status409Conflict, PesanAturanGanda(sumber));

            var tujuan = await PeriksaTujuanAsync(request.LegalEntityId, request.Targets, klasifikasi, ct);
            if (tujuan.Gagal is not null) return Gagal<CostAllocationRuleDetailResponse>(tujuan.KodeStatus, tujuan.Gagal);

            var sekarang = DateTime.UtcNow;

            var aturan = new AccCostAllocationRule
            {
                Id = Guid.NewGuid(),
                LegalEntityId = request.LegalEntityId,
                SourceCostCenterId = sumber.Id,
                BasisUnitName = isian.Satuan!,
                Description = isian.Keterangan,
                IsActive = request.IsActive,
                CreateBy = actorUserId,
                CreateDateTime = sekarang
            };

            foreach (var (idTujuan, nilai) in tujuan.Baris)
            {
                aturan.Targets.Add(new AccCostAllocationRuleTarget
                {
                    Id = Guid.NewGuid(),
                    RuleId = aturan.Id,
                    TargetCostCenterId = idTujuan,
                    BasisValue = nilai,
                    CreateBy = actorUserId,
                    CreateDateTime = sekarang
                });
            }

            _db.Set<AccCostAllocationRule>().Add(aturan);

            try
            {
                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (PelanggaranUnik(ex))
            {
                _db.ChangeTracker.Clear();
                return Gagal<CostAllocationRuleDetailResponse>(StatusCodes.Status409Conflict, PesanAturanGanda(sumber));
            }

            var rincian = await SusunRincianAturanAsync(aturan.Id, ct);

            var daftar = string.Join("; ", tujuan.Baris.Select(x => $"{KodeUnit(x.Id, tujuan.Unit)} {Angka(x.Nilai)}"));
            var keadaan = request.IsActive ? string.Empty : " dalam keadaan nonaktif";

            return AccountingServiceResult<CostAllocationRuleDetailResponse>.Ok(
                rincian,
                $"Aturan alokasi {Sebut(sumber)} ({isian.Satuan}) dibuat{keadaan}. Tujuan: {daftar}.",
                StatusCodes.Status201Created);
        }

        public async Task<AccountingServiceResult<CostAllocationRuleDetailResponse>> UpdateRuleAsync(
            Guid id,
            UpdateCostAllocationRuleRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<CostAllocationRuleDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var aturan = await _db.Set<AccCostAllocationRule>()
                .Include(x => x.Targets.Where(t => !t.IsDelete))
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

            if (aturan is null) return Gagal<CostAllocationRuleDetailResponse>(StatusCodes.Status404NotFound, PesanAturanTidakDitemukan);

            var isian = PeriksaIsianAturan(request.BasisUnitName, request.Description);
            if (isian.Galat is not null) return Gagal<CostAllocationRuleDetailResponse>(StatusCodes.Status400BadRequest, isian.Galat);

            var klasifikasi = await KlasifikasiAsync(_db, aturan.LegalEntityId, ct);

            var tujuan = await PeriksaTujuanAsync(aturan.LegalEntityId, request.Targets, klasifikasi, ct);
            if (tujuan.Gagal is not null) return Gagal<CostAllocationRuleDetailResponse>(tujuan.KodeStatus, tujuan.Gagal);

            var tujuanLama = aturan.Targets.ToDictionary(x => x.TargetCostCenterId, x => x.BasisValue);
            var unit = await MuatUnitAsync(tujuanLama.Keys.Concat(tujuan.Unit.Keys).Append(aturan.SourceCostCenterId), ct);

            var bagian = new List<string>();

            if (!string.Equals(aturan.BasisUnitName, isian.Satuan, StringComparison.Ordinal))
                bagian.Add($"Satuan: {aturan.BasisUnitName} → {isian.Satuan}");

            if (!string.Equals(aturan.Description ?? string.Empty, isian.Keterangan ?? string.Empty, StringComparison.Ordinal))
                bagian.Add("Keterangan diubah");

            bagian.Add($"Tujuan: {SusunPerubahanTujuan(tujuanLama, tujuan.Baris, unit)}");

            var sekarang = DateTime.UtcNow;

            await using var transaksi = await _db.Database.BeginTransactionAsync(ct);

            try
            {
                foreach (var lama in aturan.Targets)
                {
                    lama.IsDelete = true;
                    lama.DeleteBy = actorUserId;
                    lama.DeleteDateTime = sekarang;
                }

                aturan.BasisUnitName = isian.Satuan!;
                aturan.Description = isian.Keterangan;
                aturan.UpdateBy = actorUserId;
                aturan.UpdateDateTime = sekarang;

                await _db.SaveChangesAsync(ct);

                foreach (var (idTujuan, nilai) in tujuan.Baris)
                {
                    _db.Set<AccCostAllocationRuleTarget>().Add(new AccCostAllocationRuleTarget
                    {
                        Id = Guid.NewGuid(),
                        RuleId = aturan.Id,
                        TargetCostCenterId = idTujuan,
                        BasisValue = nilai,
                        CreateBy = actorUserId,
                        CreateDateTime = sekarang
                    });
                }

                await _db.SaveChangesAsync(ct);
                await transaksi.CommitAsync(ct);
            }
            catch (DbUpdateException ex) when (PelanggaranUnik(ex))
            {
                await transaksi.RollbackAsync(ct);
                _db.ChangeTracker.Clear();

                return Gagal<CostAllocationRuleDetailResponse>(
                    StatusCodes.Status409Conflict, "Aturan alokasi baru saja diubah pengguna lain. Muat ulang lalu coba lagi.");
            }

            var rincian = await SusunRincianAturanAsync(aturan.Id, ct);
            var sumber = unit.GetValueOrDefault(aturan.SourceCostCenterId);

            return AccountingServiceResult<CostAllocationRuleDetailResponse>.Ok(
                rincian,
                $"Aturan alokasi {SebutAtauId(sumber, aturan.SourceCostCenterId)} disimpan. {string.Join(". ", bagian)}.");
        }

        public async Task<(AccountingServiceResult<CostAllocationRuleDetailResponse> Hasil, bool Berubah)> SetRuleStatusAsync(
            Guid id,
            SetCostAllocationRuleStatusRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<CostAllocationRuleDetailResponse>(_db, ct);
            if (penjaga is not null) return (penjaga, false);

            if (request.IsActive is null)
                return (Gagal<CostAllocationRuleDetailResponse>(StatusCodes.Status400BadRequest, "Status aktif wajib diisi."), false);

            var aturan = await _db.Set<AccCostAllocationRule>()
                .Include(x => x.Targets.Where(t => !t.IsDelete))
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

            if (aturan is null)
                return (Gagal<CostAllocationRuleDetailResponse>(StatusCodes.Status404NotFound, PesanAturanTidakDitemukan), false);

            var unit = await MuatUnitAsync(
                aturan.Targets.Select(x => x.TargetCostCenterId).Append(aturan.SourceCostCenterId), ct);
            var sebutan = SebutAtauId(unit.GetValueOrDefault(aturan.SourceCostCenterId), aturan.SourceCostCenterId);

            if (aturan.IsActive == request.IsActive.Value)
            {
                var tetap = await SusunRincianAturanAsync(aturan.Id, ct);

                return (AccountingServiceResult<CostAllocationRuleDetailResponse>.Ok(
                    tetap,
                    $"Aturan alokasi {sebutan} sudah {(aturan.IsActive ? "aktif" : "nonaktif")}."), false);
            }

            if (request.IsActive.Value)
            {
                var klasifikasi = await KlasifikasiAsync(_db, aturan.LegalEntityId, ct);

                if (!unit.TryGetValue(aturan.SourceCostCenterId, out var sumber))
                    return (Gagal<CostAllocationRuleDetailResponse>(StatusCodes.Status409Conflict, "Unit sumber aturan ini tidak ditemukan."), false);

                var keadaanSumber = KeadaanBukanPenunjang(sumber, klasifikasi);
                if (keadaanSumber is not null)
                {
                    return (Gagal<CostAllocationRuleDetailResponse>(
                        StatusCodes.Status409Conflict,
                        $"Sumber aturan harus Unit Penunjang yang aktif. Unit {Sebut(sumber)} {keadaanSumber}."), false);
                }

                foreach (var t in aturan.Targets.OrderBy(x => KodeUnit(x.TargetCostCenterId, unit), StringComparer.Ordinal))
                {
                    if (!unit.TryGetValue(t.TargetCostCenterId, out var infoTujuan)
                        || !infoTujuan.Aktif
                        || klasifikasi.GetValueOrDefault(t.TargetCostCenterId) != CostCenterClassification.ProfitCenter)
                    {
                        return (Gagal<CostAllocationRuleDetailResponse>(
                            StatusCodes.Status409Conflict,
                            $"Tujuan {SebutAtauId(infoTujuan, t.TargetCostCenterId)} bukan Pusat Laba aktif."), false);
                    }
                }
            }

            aturan.IsActive = request.IsActive.Value;
            aturan.UpdateBy = actorUserId;
            aturan.UpdateDateTime = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            var rincian = await SusunRincianAturanAsync(aturan.Id, ct);

            return (AccountingServiceResult<CostAllocationRuleDetailResponse>.Ok(
                rincian,
                $"Aturan alokasi {sebutan} {(aturan.IsActive ? "diaktifkan" : "dinonaktifkan")}."), true);
        }

        public async Task<AccountingServiceResult<bool>> DeleteRuleAsync(
            Guid id,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<bool>(_db, ct);
            if (penjaga is not null) return penjaga;

            var aturan = await _db.Set<AccCostAllocationRule>()
                .Include(x => x.Targets.Where(t => !t.IsDelete))
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

            if (aturan is null) return Gagal<bool>(StatusCodes.Status404NotFound, PesanAturanTidakDitemukan);

            var unit = await MuatUnitAsync(new[] { aturan.SourceCostCenterId }, ct);
            var sekarang = DateTime.UtcNow;

            aturan.IsDelete = true;
            aturan.DeleteBy = actorUserId;
            aturan.DeleteDateTime = sekarang;

            foreach (var t in aturan.Targets)
            {
                t.IsDelete = true;
                t.DeleteBy = actorUserId;
                t.DeleteDateTime = sekarang;
            }

            await _db.SaveChangesAsync(ct);

            return AccountingServiceResult<bool>.Ok(
                true,
                $"Aturan alokasi {SebutAtauId(unit.GetValueOrDefault(aturan.SourceCostCenterId), aturan.SourceCostCenterId)} dihapus. "
                + "Jurnal alokasi yang sudah dibuat tidak berubah.");
        }

        public async Task<AccountingServiceResult<CostAllocationSettingResponse>> GetSettingAsync(
            Guid legalEntityId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<CostAllocationSettingResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (legalEntityId == Guid.Empty)
                return Gagal<CostAllocationSettingResponse>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            var hasil = await SusunPengaturanAsync(legalEntityId, ct);

            return AccountingServiceResult<CostAllocationSettingResponse>.Ok(
                hasil, "Pengaturan akun alokasi berhasil diambil.");
        }

        public async Task<(AccountingServiceResult<CostAllocationSettingResponse> Hasil, bool Berubah)> SaveSettingAsync(
            SaveCostAllocationSettingRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<CostAllocationSettingResponse>(_db, ct);
            if (penjaga is not null) return (penjaga, false);

            if (request.LegalEntityId == Guid.Empty)
                return (Gagal<CostAllocationSettingResponse>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib), false);

            if (request.AllocationOutAccountId == Guid.Empty || request.AllocationInAccountId == Guid.Empty)
            {
                return (Gagal<CostAllocationSettingResponse>(
                    StatusCodes.Status400BadRequest, "Akun alokasi keluar dan masuk wajib dipilih."), false);
            }

            if (request.AllocationOutAccountId == request.AllocationInAccountId)
            {
                return (Gagal<CostAllocationSettingResponse>(
                    StatusCodes.Status400BadRequest, "Akun alokasi keluar dan masuk harus berbeda."), false);
            }

            var idDiminta = new[] { request.AllocationOutAccountId, request.AllocationInAccountId };

            var akun = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => idDiminta.Contains(x.Id) && !x.IsDelete)
                .Select(x => new
                {
                    x.Id,
                    x.LegalEntityId,
                    x.AccountCode,
                    x.AccountName,
                    x.AccountType,
                    x.IsPostable,
                    x.IsActive,
                    x.IsControlAccount
                })
                .ToListAsync(ct);

            foreach (var idAkun in idDiminta)
            {
                var a = akun.FirstOrDefault(x => x.Id == idAkun);

                if (a is null)
                    return (Gagal<CostAllocationSettingResponse>(StatusCodes.Status404NotFound, PesanAkunTidakDitemukan), false);

                if (a.LegalEntityId != request.LegalEntityId)
                {
                    return (Gagal<CostAllocationSettingResponse>(
                        StatusCodes.Status409Conflict, $"Akun {a.AccountCode} bukan milik badan hukum ini."), false);
                }

                if (a.AccountType != AccountType.Expense || !a.IsPostable || !a.IsActive || a.IsControlAccount)
                {
                    return (Gagal<CostAllocationSettingResponse>(
                        StatusCodes.Status409Conflict,
                        "Akun alokasi harus akun Beban yang aktif dan menerima transaksi."), false);
                }
            }

            var pengaturan = await _db.Set<AccCostAllocationSetting>()
                .FirstOrDefaultAsync(x => x.LegalEntityId == request.LegalEntityId && !x.IsDelete, ct);

            if (pengaturan is not null
                && pengaturan.AllocationOutAccountId == request.AllocationOutAccountId
                && pengaturan.AllocationInAccountId == request.AllocationInAccountId)
            {
                var tetap = await SusunPengaturanAsync(request.LegalEntityId, ct);

                return (AccountingServiceResult<CostAllocationSettingResponse>.Ok(tetap, "Akun alokasi tidak berubah."), false);
            }

            if (pengaturan is not null && await AkunAlokasiTerkunciAsync(_db, request.LegalEntityId, ct))
            {
                return (Gagal<CostAllocationSettingResponse>(
                    StatusCodes.Status409Conflict, "Akun alokasi sudah dipakai jurnal alokasi dan tidak dapat diganti."), false);
            }

            var sudahTerpasang = pengaturan is null
                ? new HashSet<Guid>()
                : new HashSet<Guid> { pengaturan.AllocationOutAccountId, pengaturan.AllocationInAccountId };

            foreach (var idAkun in idDiminta.Where(x => !sudahTerpasang.Contains(x)))
            {
                if (await AkunSudahDipakaiAsync(idAkun, ct))
                {
                    var a = akun.First(x => x.Id == idAkun);

                    return (Gagal<CostAllocationSettingResponse>(
                        StatusCodes.Status409Conflict,
                        $"Akun {a.AccountCode} {a.AccountName} sudah dipakai jurnal atau aturan lain. "
                        + "Buat akun khusus alokasi yang belum pernah dipakai."), false);
                }
            }

            var akunLama = pengaturan is null
                ? new Dictionary<Guid, (string Kode, string Nama)>()
                : await _db.Set<AccChartOfAccount>()
                    .AsNoTracking()
                    .Where(x => x.Id == pengaturan.AllocationOutAccountId || x.Id == pengaturan.AllocationInAccountId)
                    .ToDictionaryAsync(x => x.Id, x => (Kode: x.AccountCode, Nama: x.AccountName), ct);

            var keluarLama = pengaturan is null ? "belum diatur" : SebutAkun(pengaturan.AllocationOutAccountId, akunLama);
            var masukLama = pengaturan is null ? "belum diatur" : SebutAkun(pengaturan.AllocationInAccountId, akunLama);
            var keluarBaru = akun.First(x => x.Id == request.AllocationOutAccountId);
            var masukBaru = akun.First(x => x.Id == request.AllocationInAccountId);

            var sekarang = DateTime.UtcNow;

            if (pengaturan is null)
            {
                _db.Set<AccCostAllocationSetting>().Add(new AccCostAllocationSetting
                {
                    Id = Guid.NewGuid(),
                    LegalEntityId = request.LegalEntityId,
                    AllocationOutAccountId = request.AllocationOutAccountId,
                    AllocationInAccountId = request.AllocationInAccountId,
                    CreateBy = actorUserId,
                    CreateDateTime = sekarang
                });
            }
            else
            {
                pengaturan.AllocationOutAccountId = request.AllocationOutAccountId;
                pengaturan.AllocationInAccountId = request.AllocationInAccountId;
                pengaturan.UpdateBy = actorUserId;
                pengaturan.UpdateDateTime = sekarang;
            }

            try
            {
                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) when (PelanggaranUnik(ex))
            {
                _db.ChangeTracker.Clear();

                return (Gagal<CostAllocationSettingResponse>(
                    StatusCodes.Status409Conflict,
                    "Pengaturan akun alokasi baru saja diubah pengguna lain. Muat ulang lalu coba lagi."), false);
            }

            var namaBadanHukum = await _db.Set<MstLegalEntity>()
                .AsNoTracking()
                .Where(x => x.Id == request.LegalEntityId)
                .Select(x => x.LegalEntityName)
                .FirstOrDefaultAsync(ct);

            var hasil = await SusunPengaturanAsync(request.LegalEntityId, ct);

            return (AccountingServiceResult<CostAllocationSettingResponse>.Ok(
                hasil,
                $"Akun alokasi {namaBadanHukum ?? "badan hukum"}: Keluar {keluarLama} → {keluarBaru.AccountCode} {keluarBaru.AccountName}; "
                + $"Masuk {masukLama} → {masukBaru.AccountCode} {masukBaru.AccountName}."), true);
        }

        public static async Task<(Guid Keluar, Guid Masuk)?> IdAkunAlokasiAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            CancellationToken ct = default)
        {
            var pengaturan = await db.Set<AccCostAllocationSetting>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId)
                .Select(x => new { x.AllocationOutAccountId, x.AllocationInAccountId })
                .FirstOrDefaultAsync(ct);

            return pengaturan is null
                ? null
                : (pengaturan.AllocationOutAccountId, pengaturan.AllocationInAccountId);
        }

        public static Task<Dictionary<Guid, CostCenterClassification>> KlasifikasiAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            CancellationToken ct = default)
            => db.Set<AccCostCenterClassification>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId)
                .ToDictionaryAsync(x => x.CostCenterId, x => x.Classification, ct);

        public static async Task<Dictionary<Guid, Guid>> PetaEfektifAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            CancellationToken ct = default)
        {
            var akun = await MuatAkunPendapatanAsync(db, legalEntityId, ct);
            var langsung = await MuatPetaLangsungAsync(db, legalEntityId, ct);

            return HitungPetaEfektif(akun, langsung).ToDictionary(x => x.Key, x => x.Value.UnitId);
        }

        public static Task<bool> AkunAlokasiTerkunciAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            CancellationToken ct = default)
            => db.Set<AccCostAllocationRun>()
                .AsNoTracking()
                .AnyAsync(x => !x.IsDelete && x.LegalEntityId == legalEntityId, ct);

        private async Task<bool> AkunSudahDipakaiAsync(Guid accountId, CancellationToken ct)
        {
            var diJurnal = await _db.Set<AccJournalLine>()
                .AsNoTracking()
                .AnyAsync(x => x.AccountId == accountId
                               && !x.IsDelete
                               && _db.Set<AccJournal>().Any(j => j.Id == x.JournalId && !j.IsDelete), ct);

            if (diJurnal) return true;

            var diAturanPosting = await _db.Set<AccPostingRuleLine>()
                .AsNoTracking()
                .AnyAsync(x => x.AccountId == accountId && !x.IsDelete, ct);

            if (diAturanPosting) return true;

            var diTemplateBerulang = await _db.Set<AccRecurringJournalTemplateLine>()
                .AsNoTracking()
                .AnyAsync(x => x.AccountId == accountId && !x.IsDelete, ct);

            if (diTemplateBerulang) return true;

            return await _db.Set<AccBudgetLine>()
                .AsNoTracking()
                .AnyAsync(x => x.AccountId == accountId
                               && !x.IsDelete
                               && _db.Set<AccBudget>().Any(b => b.Id == x.BudgetId && !b.IsDelete), ct);
        }

        private async Task<CostAllocationSettingResponse> SusunPengaturanAsync(Guid legalEntityId, CancellationToken ct)
        {
            var hasil = new CostAllocationSettingResponse { LegalEntityId = legalEntityId };

            var pengaturan = await _db.Set<AccCostAllocationSetting>()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.LegalEntityId == legalEntityId && !x.IsDelete, ct);

            if (pengaturan is null) return hasil;

            var akun = await _db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => x.Id == pengaturan.AllocationOutAccountId || x.Id == pengaturan.AllocationInAccountId)
                .ToDictionaryAsync(x => x.Id, x => (x.AccountCode, x.AccountName), ct);

            hasil.IsConfigured = true;
            hasil.AllocationOutAccountId = pengaturan.AllocationOutAccountId;
            hasil.AllocationInAccountId = pengaturan.AllocationInAccountId;

            if (akun.TryGetValue(pengaturan.AllocationOutAccountId, out var keluar))
            {
                hasil.AllocationOutAccountCode = keluar.AccountCode;
                hasil.AllocationOutAccountName = keluar.AccountName;
            }

            if (akun.TryGetValue(pengaturan.AllocationInAccountId, out var masuk))
            {
                hasil.AllocationInAccountCode = masuk.AccountCode;
                hasil.AllocationInAccountName = masuk.AccountName;
            }

            hasil.IsLocked = await AkunAlokasiTerkunciAsync(_db, legalEntityId, ct);

            return hasil;
        }

        private async Task<List<RevenueAccountMappingRowResponse>> SusunPetaAkunAsync(Guid legalEntityId, CancellationToken ct)
        {
            var akun = await MuatAkunPendapatanAsync(_db, legalEntityId, ct);
            var langsung = await MuatPetaLangsungAsync(_db, legalEntityId, ct);
            var efektif = HitungPetaEfektif(akun, langsung);
            var petaKode = akun.ToDictionary(x => x.Id, x => x.Kode);
            var unit = await MuatUnitAsync(langsung.Values, ct);

            return akun
                .Select(a =>
                {
                    var baris = new RevenueAccountMappingRowResponse
                    {
                        AccountId = a.Id,
                        AccountCode = a.Kode,
                        AccountName = a.Nama,
                        AccountLevel = a.Tingkat,
                        ParentAccountId = a.IndukId,
                        IsPostable = a.MenerimaTransaksi,
                        IsActive = a.Aktif
                    };

                    if (langsung.TryGetValue(a.Id, out var idLangsung))
                    {
                        baris.CostCenterId = idLangsung;
                        baris.CostCenterCode = unit.GetValueOrDefault(idLangsung)?.Kode;
                        baris.CostCenterName = unit.GetValueOrDefault(idLangsung)?.Nama;
                    }

                    if (efektif.TryGetValue(a.Id, out var e))
                    {
                        baris.EffectiveCostCenterId = e.UnitId;
                        baris.EffectiveCostCenterCode = unit.GetValueOrDefault(e.UnitId)?.Kode;
                        baris.EffectiveCostCenterName = unit.GetValueOrDefault(e.UnitId)?.Nama;
                        baris.InheritedFromAccountCode = e.AkunSumberId == a.Id ? null : petaKode.GetValueOrDefault(e.AkunSumberId);
                    }

                    return baris;
                })
                .ToList();
        }

        private static Task<List<AkunPendapatan>> MuatAkunPendapatanAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            CancellationToken ct)
            => db.Set<AccChartOfAccount>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId && x.AccountType == AccountType.Revenue)
                .OrderBy(x => x.AccountCode)
                .Select(x => new AkunPendapatan(
                    x.Id, x.AccountCode, x.AccountName, x.AccountLevel, x.ParentAccountId, x.IsPostable, x.IsActive))
                .ToListAsync(ct);

        private static Task<Dictionary<Guid, Guid>> MuatPetaLangsungAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            CancellationToken ct)
            => db.Set<AccRevenueAccountMapping>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId)
                .ToDictionaryAsync(x => x.AccountId, x => x.CostCenterId, ct);

        private static Dictionary<Guid, (Guid UnitId, Guid AkunSumberId)> HitungPetaEfektif(
            IReadOnlyCollection<AkunPendapatan> akun,
            IReadOnlyDictionary<Guid, Guid> langsung)
        {
            var peta = akun.ToDictionary(x => x.Id);
            var hasil = new Dictionary<Guid, (Guid UnitId, Guid AkunSumberId)>();

            foreach (var a in akun)
            {
                Guid? cari = a.Id;

                for (var tingkat = 0; cari.HasValue && tingkat < PagarTingkatAkun; tingkat++)
                {
                    if (langsung.TryGetValue(cari.Value, out var idUnit))
                    {
                        hasil[a.Id] = (idUnit, cari.Value);
                        break;
                    }

                    cari = peta.TryGetValue(cari.Value, out var induk) ? induk.IndukId : null;
                }
            }

            return hasil;
        }

        private async Task<CostAllocationRuleDetailResponse?> SusunRincianAturanAsync(Guid id, CancellationToken ct)
        {
            var aturan = await _db.Set<AccCostAllocationRule>()
                .AsNoTracking()
                .Include(x => x.Targets.Where(t => !t.IsDelete))
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

            if (aturan is null) return null;

            var unit = await MuatUnitAsync(
                aturan.Targets.Select(x => x.TargetCostCenterId).Append(aturan.SourceCostCenterId), ct);
            var klasifikasi = await KlasifikasiAsync(_db, aturan.LegalEntityId, ct);
            var namaAktor = await AmbilNamaAktorAsync(new Guid?[] { PengubahTerakhir(aturan) }, ct);

            var rincian = new CostAllocationRuleDetailResponse
            {
                LegalEntityId = aturan.LegalEntityId,
                Description = aturan.Description,
                TotalBasisValue = aturan.Targets.Sum(x => x.BasisValue)
            };

            IsiKepalaAturan(rincian, aturan, unit, klasifikasi, namaAktor);

            var alasanSumber = AlasanSumberTidakSah(aturan.SourceCostCenterId, unit, klasifikasi);
            if (alasanSumber is not null) rincian.InvalidReasons.Add(alasanSumber);

            rincian.Targets = aturan.Targets
                .Select(t =>
                {
                    var info = unit.GetValueOrDefault(t.TargetCostCenterId);
                    var alasan = AlasanTujuanTidakSah(t.TargetCostCenterId, unit, klasifikasi);

                    return new CostAllocationRuleTargetResponse
                    {
                        TargetCostCenterId = t.TargetCostCenterId,
                        TargetCostCenterCode = info?.Kode ?? string.Empty,
                        TargetCostCenterName = info?.Nama ?? string.Empty,
                        BasisValue = t.BasisValue,
                        Proportion = rincian.TotalBasisValue > 0m
                            ? Math.Round(t.BasisValue / rincian.TotalBasisValue, 10, MidpointRounding.AwayFromZero)
                            : 0m,
                        IsValid = alasan is null,
                        InvalidReason = alasan
                    };
                })
                .OrderBy(x => x.TargetCostCenterCode, StringComparer.Ordinal)
                .ToList();

            rincian.InvalidReasons.AddRange(rincian.Targets.Where(x => x.InvalidReason is not null).Select(x => x.InvalidReason!));

            return rincian;
        }

        private static void IsiKepalaAturan(
            CostAllocationRuleListItemResponse item,
            AccCostAllocationRule aturan,
            IReadOnlyDictionary<Guid, InfoUnit> unit,
            IReadOnlyDictionary<Guid, CostCenterClassification> klasifikasi,
            IReadOnlyDictionary<Guid, string?> namaAktor)
        {
            var sumber = unit.GetValueOrDefault(aturan.SourceCostCenterId);

            item.Id = aturan.Id;
            item.SourceCostCenterId = aturan.SourceCostCenterId;
            item.SourceCostCenterCode = sumber?.Kode ?? string.Empty;
            item.SourceCostCenterName = sumber?.Nama ?? string.Empty;
            item.BasisUnitName = aturan.BasisUnitName;
            item.TargetCount = aturan.Targets.Count;
            item.IsActive = aturan.IsActive;
            item.IsValid = AlasanSumberTidakSah(aturan.SourceCostCenterId, unit, klasifikasi) is null
                           && aturan.Targets.All(t => AlasanTujuanTidakSah(t.TargetCostCenterId, unit, klasifikasi) is null);
            item.UpdatedAt = aturan.UpdateDateTime ?? aturan.CreateDateTime;
            item.UpdatedByName = namaAktor.GetValueOrDefault(PengubahTerakhir(aturan));
        }

        private static string? AlasanSumberTidakSah(
            Guid idSumber,
            IReadOnlyDictionary<Guid, InfoUnit> unit,
            IReadOnlyDictionary<Guid, CostCenterClassification> klasifikasi)
        {
            if (!unit.TryGetValue(idSumber, out var sumber)) return "Unit sumber tidak ditemukan.";

            var keadaan = KeadaanBukanPenunjang(sumber, klasifikasi);

            return keadaan is null ? null : $"Unit sumber {Sebut(sumber)} {keadaan}.";
        }

        private static string? AlasanTujuanTidakSah(
            Guid idTujuan,
            IReadOnlyDictionary<Guid, InfoUnit> unit,
            IReadOnlyDictionary<Guid, CostCenterClassification> klasifikasi)
        {
            if (!unit.TryGetValue(idTujuan, out var tujuan)) return "Unit tujuan tidak ditemukan.";

            return tujuan.Aktif && klasifikasi.GetValueOrDefault(tujuan.Id) == CostCenterClassification.ProfitCenter
                ? null
                : $"Tujuan {Sebut(tujuan)} bukan Pusat Laba aktif.";
        }

        private static string? KeadaanBukanPenunjang(
            InfoUnit unit,
            IReadOnlyDictionary<Guid, CostCenterClassification> klasifikasi)
        {
            if (!unit.Aktif) return "nonaktif";

            return klasifikasi.TryGetValue(unit.Id, out var k)
                ? k == CostCenterClassification.SupportUnit ? null : $"berklasifikasi {LabelKlasifikasi(k)}"
                : "belum diklasifikasi";
        }

        private async Task<HasilTujuan> PeriksaTujuanAsync(
            Guid legalEntityId,
            List<CostAllocationRuleTargetRequest>? permintaan,
            IReadOnlyDictionary<Guid, CostCenterClassification> klasifikasi,
            CancellationToken ct)
        {
            if (permintaan is null || permintaan.Count == 0)
                return HasilTujuan.Tolak(StatusCodes.Status400BadRequest, "Aturan wajib memiliki sekurang-kurangnya satu tujuan.");

            if (permintaan.Count > BatasTujuan)
                return HasilTujuan.Tolak(StatusCodes.Status400BadRequest, $"Tujuan paling banyak {BatasTujuan} unit.");

            if (permintaan.Any(x => x is null || x.TargetCostCenterId == Guid.Empty))
                return HasilTujuan.Tolak(StatusCodes.Status400BadRequest, "Unit tujuan wajib dipilih.");

            if (permintaan.Any(x => x.BasisValue is null))
                return HasilTujuan.Tolak(StatusCodes.Status400BadRequest, "Angka dasar wajib diisi.");

            var unit = await MuatUnitAsync(permintaan.Select(x => x.TargetCostCenterId), ct);

            var ganda = permintaan
                .GroupBy(x => x.TargetCostCenterId)
                .FirstOrDefault(g => g.Count() > 1);

            if (ganda is not null)
            {
                return HasilTujuan.Tolak(
                    StatusCodes.Status400BadRequest, $"Unit {KodeUnit(ganda.Key, unit)} tercantum lebih dari sekali.");
            }

            foreach (var t in permintaan)
            {
                if (!unit.TryGetValue(t.TargetCostCenterId, out var tujuan))
                    return HasilTujuan.Tolak(StatusCodes.Status404NotFound, PesanUnitTidakDitemukan);

                if (tujuan.LegalEntityId != legalEntityId)
                    return HasilTujuan.Tolak(StatusCodes.Status409Conflict, $"Unit {tujuan.Kode} bukan milik badan hukum ini.");

                if (!tujuan.Aktif || klasifikasi.GetValueOrDefault(tujuan.Id) != CostCenterClassification.ProfitCenter)
                    return HasilTujuan.Tolak(StatusCodes.Status409Conflict, $"Tujuan {Sebut(tujuan)} bukan Pusat Laba aktif.");
            }

            foreach (var t in permintaan)
            {
                var nilai = t.BasisValue!.Value;

                if (nilai < 0m)
                    return HasilTujuan.Tolak(StatusCodes.Status400BadRequest, "Angka dasar tidak boleh negatif.");

                if (decimal.Round(nilai, 4) != nilai)
                    return HasilTujuan.Tolak(StatusCodes.Status400BadRequest, "Angka dasar paling banyak empat angka di belakang koma.");

                if (nilai > BatasAngkaDasar)
                    return HasilTujuan.Tolak(StatusCodes.Status400BadRequest, "Angka dasar terlalu besar.");
            }

            if (permintaan.Sum(x => x.BasisValue!.Value) <= 0m)
                return HasilTujuan.Tolak(StatusCodes.Status400BadRequest, "Jumlah angka dasar seluruh tujuan harus lebih dari nol.");

            var baris = permintaan
                .Select(x => (Id: x.TargetCostCenterId, Nilai: x.BasisValue!.Value))
                .OrderBy(x => KodeUnit(x.Id, unit), StringComparer.Ordinal)
                .ToList();

            return new HasilTujuan(null, StatusCodes.Status200OK, baris, unit);
        }

        private static (string? Galat, string? Satuan, string? Keterangan) PeriksaIsianAturan(string? satuan, string? keterangan)
        {
            var satuanRapi = Rapikan(satuan);

            if (satuanRapi is null || satuanRapi.Length > PanjangSatuanMaksimum)
                return ($"Satuan dasar wajib diisi, paling banyak {PanjangSatuanMaksimum} karakter.", null, null);

            var keteranganRapi = Rapikan(keterangan);

            if (keteranganRapi is not null && keteranganRapi.Length > PanjangKeteranganMaksimum)
                return ($"Keterangan paling banyak {PanjangKeteranganMaksimum} karakter.", null, null);

            return (null, satuanRapi, keteranganRapi);
        }

        private static string SusunPerubahanTujuan(
            IReadOnlyDictionary<Guid, decimal> lama,
            IReadOnlyList<(Guid Id, decimal Nilai)> baru,
            IReadOnlyDictionary<Guid, InfoUnit> unit)
        {
            var bagian = new List<string>();

            foreach (var (id, nilai) in baru)
            {
                var kode = KodeUnit(id, unit);

                if (lama.TryGetValue(id, out var nilaiLama))
                {
                    bagian.Add(nilaiLama == nilai
                        ? $"{kode} {Angka(nilai)} tetap"
                        : $"{kode} {Angka(nilaiLama)} → {Angka(nilai)}");
                }
                else
                {
                    bagian.Add($"{kode} baru {Angka(nilai)}");
                }
            }

            foreach (var hilang in lama.Where(x => baru.All(b => b.Id != x.Key)).OrderBy(x => KodeUnit(x.Key, unit), StringComparer.Ordinal))
                bagian.Add($"{KodeUnit(hilang.Key, unit)} {Angka(hilang.Value)} → dihapus");

            return string.Join("; ", bagian);
        }

        private async Task<PemakaianUnit> HitungPemakaianUnitAsync(Guid legalEntityId, CancellationToken ct)
        {
            var sumber = await _db.Set<AccCostAllocationRule>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.IsActive && x.LegalEntityId == legalEntityId)
                .Select(x => x.SourceCostCenterId)
                .ToListAsync(ct);

            var tujuan = await _db.Set<AccCostAllocationRuleTarget>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                            && _db.Set<AccCostAllocationRule>().Any(r => r.Id == x.RuleId
                                                                        && !r.IsDelete
                                                                        && r.IsActive
                                                                        && r.LegalEntityId == legalEntityId))
                .GroupBy(x => x.TargetCostCenterId)
                .Select(g => new { g.Key, Jumlah = g.Count() })
                .ToListAsync(ct);

            var peta = await _db.Set<AccRevenueAccountMapping>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId)
                .GroupBy(x => x.CostCenterId)
                .Select(g => new { g.Key, Jumlah = g.Count() })
                .ToListAsync(ct);

            return new PemakaianUnit(
                sumber.ToHashSet(),
                tujuan.ToDictionary(x => x.Key, x => x.Jumlah),
                peta.ToDictionary(x => x.Key, x => x.Jumlah));
        }

        private async Task<CostCenterClassificationRowResponse> SusunBarisUnitAsync(
            InfoUnit unit,
            AccCostCenterClassification? baris,
            PemakaianUnit pemakaian,
            CancellationToken ct)
        {
            var namaAktor = baris is null
                ? new Dictionary<Guid, string?>()
                : await AmbilNamaAktorAsync(new Guid?[] { PengubahTerakhir(baris) }, ct);

            return SusunBarisUnit(unit, baris, pemakaian, namaAktor);
        }

        private static CostCenterClassificationRowResponse SusunBarisUnit(
            InfoUnit unit,
            AccCostCenterClassification? baris,
            PemakaianUnit pemakaian,
            IReadOnlyDictionary<Guid, string?> namaAktor)
            => new()
            {
                CostCenterId = unit.Id,
                CostCenterCode = unit.Kode,
                CostCenterName = unit.Nama,
                IsActive = unit.Aktif,
                Classification = baris?.Classification,
                ClassificationName = LabelKlasifikasi(baris?.Classification),
                ActiveRuleAsSource = pemakaian.SumberAktif.Contains(unit.Id),
                ActiveRuleTargetCount = pemakaian.TujuanAktif.GetValueOrDefault(unit.Id),
                RevenueMappingCount = pemakaian.Peta.GetValueOrDefault(unit.Id),
                UpdatedAt = baris is null ? null : baris.UpdateDateTime ?? baris.CreateDateTime,
                UpdatedByName = baris is null ? null : namaAktor.GetValueOrDefault(PengubahTerakhir(baris))
            };

        private async Task<Dictionary<Guid, InfoUnit>> MuatUnitAsync(IEnumerable<Guid> idUnit, CancellationToken ct)
        {
            var daftar = idUnit.Where(x => x != Guid.Empty).Distinct().ToList();

            if (daftar.Count == 0) return new Dictionary<Guid, InfoUnit>();

            return await _db.Set<MstCostCenter>()
                .AsNoTracking()
                .Where(x => daftar.Contains(x.Id) && !x.IsDelete)
                .Select(x => new InfoUnit(x.Id, x.LegalEntityId, x.CostCenterCode, x.CostCenterName, x.IsActive))
                .ToDictionaryAsync(x => x.Id, ct);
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

        private static Guid PengubahTerakhir(AccCostCenterClassification baris)
            => baris.UpdateDateTime.HasValue && baris.UpdateBy != Guid.Empty ? baris.UpdateBy : baris.CreateBy;

        private static Guid PengubahTerakhir(AccCostAllocationRule aturan)
            => aturan.UpdateDateTime.HasValue && aturan.UpdateBy != Guid.Empty ? aturan.UpdateBy : aturan.CreateBy;

        public static string LabelKlasifikasi(CostCenterClassification? klasifikasi) => klasifikasi switch
        {
            CostCenterClassification.ProfitCenter => "Pusat Laba",
            CostCenterClassification.SupportUnit => "Unit Penunjang",
            _ => "Belum diklasifikasi"
        };

        private static string Sebut(InfoUnit unit) => $"{unit.Kode} {unit.Nama}";

        private static string SebutAtauId(InfoUnit? unit, Guid id) => unit is null ? id.ToString() : Sebut(unit);

        private static string KodeUnit(Guid id, IReadOnlyDictionary<Guid, InfoUnit> unit)
            => unit.TryGetValue(id, out var info) ? info.Kode : id.ToString();

        private static string SebutPeta(Guid? idUnit, IReadOnlyDictionary<Guid, InfoUnit> unit)
            => idUnit is null ? "tanpa peta" : SebutAtauId(unit.GetValueOrDefault(idUnit.Value), idUnit.Value);

        private static string SebutAkun(Guid id, IReadOnlyDictionary<Guid, (string Kode, string Nama)> akun)
            => akun.TryGetValue(id, out var a) ? $"{a.Kode} {a.Nama}" : id.ToString();

        private static string PesanAturanGanda(InfoUnit sumber)
            => $"Unit {Sebut(sumber)} sudah punya aturan alokasi. Ubah aturan itu.";

        private static string Angka(decimal nilai) => nilai.ToString("#,##0.####", BudayaIndonesia);

        private static string? Rapikan(string? teks) => string.IsNullOrWhiteSpace(teks) ? null : teks.Trim();

        private static bool PelanggaranUnik(DbUpdateException ex)
            => ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };

        private static AccountingServiceResult<T> Gagal<T>(int kodeStatus, string pesan)
            => AccountingServiceResult<T>.Fail(kodeStatus, pesan);

        private sealed record InfoUnit(Guid Id, Guid LegalEntityId, string Kode, string Nama, bool Aktif);

        private sealed record AkunPendapatan(
            Guid Id, string Kode, string Nama, int Tingkat, Guid? IndukId, bool MenerimaTransaksi, bool Aktif);

        private sealed record PemakaianUnit(
            HashSet<Guid> SumberAktif, Dictionary<Guid, int> TujuanAktif, Dictionary<Guid, int> Peta);

        private sealed record HasilTujuan(
            string? Gagal,
            int KodeStatus,
            List<(Guid Id, decimal Nilai)> Baris,
            Dictionary<Guid, InfoUnit> Unit)
        {
            public static HasilTujuan Tolak(int kodeStatus, string pesan)
                => new(pesan, kodeStatus, new List<(Guid Id, decimal Nilai)>(), new Dictionary<Guid, InfoUnit>());
        }
    }
}

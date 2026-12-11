using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.JournalType.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using System.Globalization;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Services
{
    public class AccJournalApprovalRuleService
    {
        public const int TingkatMaksimum = 3;

        public const int PanjangKeteranganMaksimum = 500;

        public const decimal NominalMaksimum = 9_999_999_999_999_999.99m;

        private const int UkuranHalamanBawaan = 25;

        private const int UkuranHalamanMaksimum = 100;

        private const string PesanBadanHukumWajib = "Badan hukum wajib dipilih.";

        private const string PesanBadanHukumTidakDitemukan = "Badan hukum tidak ditemukan.";

        private const string PesanJenisTidakDitemukan = "Jenis jurnal tidak ditemukan.";

        private const string PesanNominal = "Nominal mulai harus 0 atau lebih, paling banyak dua angka desimal.";

        private const string PesanTingkat = "Jumlah tingkat persetujuan harus 1, 2, atau 3.";

        private const string PesanKeterangan = "Keterangan paling banyak 500 karakter.";

        private const string PesanTidakDitemukan = "Aturan persetujuan jurnal tidak ditemukan.";

        private const string PesanStatusWajib = "Status aktif wajib diisi.";

        private const string PesanProsesTidakDikenal = "Proses persetujuan tidak dikenal.";

        private const string PesanPengaturanBentrok = "Pengaturan baru saja diubah pengguna lain. Muat ulang halaman.";

        private static readonly CultureInfo BudayaIndonesia = CultureInfo.GetCultureInfo("id-ID");

        private readonly ApplicationDbContext _db;

        public AccJournalApprovalRuleService(ApplicationDbContext db)
        {
            _db = db;
        }

        public AccountingServiceResult<JournalApprovalRuleFilterMetadataResponse> GetFilterMetadata()
        {
            var urutan = new List<JournalApprovalRuleSortOptionResponse>
            {
                new() { Value = "journalTypeCode", Label = "Jenis jurnal" },
                new() { Value = "startAmount", Label = "Nominal mulai" },
                new() { Value = "requiredApprovalLevels", Label = "Jumlah tingkat" },
                new() { Value = "updateDateTime", Label = "Terakhir diubah" },
                new() { Value = "createDateTime", Label = "Tanggal dibuat" }
            };

            var tingkat = Enumerable.Range(1, TingkatMaksimum).ToList();

            var data = new JournalApprovalRuleFilterMetadataResponse
            {
                DefaultFilter = new JournalApprovalRuleDefaultFilterResponse(),
                CustomPeriods = new List<JournalApprovalRuleCustomPeriodResponse>
                {
                    new() { Value = "custom", Label = "Custom", Description = "Gunakan startDate dan endDate.", UsesStartDate = true, UsesEndDate = true },
                    new() { Value = "today", Label = "Hari ini", Description = "Ambang yang dibuat hari ini." },
                    new() { Value = "last7days", Label = "7 hari terakhir", Description = "Ambang yang dibuat dalam 7 hari terakhir." },
                    new() { Value = "last30days", Label = "30 hari terakhir", Description = "Ambang yang dibuat dalam 30 hari terakhir." },
                    new() { Value = "thismonth", Label = "Bulan ini", Description = "Ambang yang dibuat pada bulan berjalan." },
                    new() { Value = "lastmonth", Label = "Bulan lalu", Description = "Ambang yang dibuat pada bulan sebelumnya." }
                },
                SortOptions = urutan,
                SortableFields = urutan.Select(x => x.Value).ToList(),
                SortDirections = new List<string> { "asc", "desc" },
                PageSizeOptions = new List<int> { 10, 25, 50, 100 },
                LevelOptions = tingkat,
                RequiredApprovalLevelOptions = tingkat
                    .Select(x => new JournalApprovalRuleLevelOptionResponse { Value = x, Label = $"{x} tingkat" })
                    .ToList(),
                MaxApprovalLevels = TingkatMaksimum,
                QueryParameters = new List<JournalApprovalRuleQueryParameterResponse>
                {
                    new() { Name = "legalEntityId", Type = "guid", Required = "Yes", Description = "Badan hukum pemilik ambang." },
                    new() { Name = "journalTypeId", Type = "guid", Description = "Saring satu jenis jurnal." },
                    new() { Name = "isActive", Type = "boolean", Description = "true = aktif, false = nonaktif.", Example = "true" },
                    new() { Name = "requiredApprovalLevels", Type = "integer", Description = "Saring jumlah tingkat 1, 2, atau 3.", Example = "3" },
                    new() { Name = "search", Type = "string", Description = "Dicocokkan ke kode dan nama jenis jurnal.", Example = "JU" },
                    new() { Name = "startDate", Type = "date", Description = "Awal rentang tanggal dibuat (yyyy-MM-dd).", Example = "2026-12-01" },
                    new() { Name = "endDate", Type = "date", Description = "Akhir rentang tanggal dibuat (yyyy-MM-dd).", Example = "2026-12-31" },
                    new() { Name = "customPeriod", Type = "string", Description = "Filter periode cepat: custom, today, last7days, last30days, thismonth, lastmonth.", Example = "thismonth" },
                    new() { Name = "sortBy", Type = "string", Description = "journalTypeCode, startAmount, requiredApprovalLevels, updateDateTime, createDateTime.", Example = "journalTypeCode" },
                    new() { Name = "sortDirection", Type = "string", Description = "asc atau desc.", Example = "asc" },
                    new() { Name = "pageNumber", Type = "integer", Description = "Nomor halaman, mulai 1.", Example = "1" },
                    new() { Name = "pageSize", Type = "integer", Description = "Ukuran halaman 1 sampai 100.", Example = "25" }
                },
                CreateFields = new List<JournalApprovalRuleFormFieldResponse>
                {
                    Isian("legalEntityId", "Badan Hukum", "select", true, false, 1, description: "Badan hukum aktif yang dipilih di kepala layar Accounting"),
                    Isian("journalTypeId", "Jenis Jurnal", "select", true, false, 2, optionsSource: "api/v1/corporate/accounting/master-data/journal-types/options", description: "Hanya jenis jurnal aktif; tidak dapat diubah sesudah disimpan"),
                    Isian("startAmount", "Nominal Mulai", "currency", true, true, 3, description: "Total debit sama dengan atau di atas nominal ini memakai ambang ini", example: "100000000"),
                    Isian("requiredApprovalLevels", "Jumlah Tingkat", "select", true, true, 4, optionsSource: "requiredApprovalLevelOptions", example: "3"),
                    Isian("description", "Keterangan", "textarea", false, false, 5, PanjangKeteranganMaksimum, example: "Kebijakan Direksi No. 12/2026"),
                    Isian("isActive", "Aktif", "switch", false, false, 6, description: "Ambang nonaktif diabaikan saat menilai pengajuan jurnal")
                },
                UpdateFields = new List<JournalApprovalRuleFormFieldResponse>
                {
                    Isian("startAmount", "Nominal Mulai", "currency", true, true, 1, example: "100000000"),
                    Isian("requiredApprovalLevels", "Jumlah Tingkat", "select", true, true, 2, optionsSource: "requiredApprovalLevelOptions", example: "3"),
                    Isian("description", "Keterangan", "textarea", false, false, 3, PanjangKeteranganMaksimum),
                    Isian("isActive", "Aktif", "switch", false, false, 4)
                }
            };

            return AccountingServiceResult<JournalApprovalRuleFilterMetadataResponse>.Ok(
                data, "Metadata aturan persetujuan jurnal berhasil diambil.");
        }

        public async Task<AccountingServiceResult<JournalApprovalRuleSummaryResponse>> GetSummaryAsync(
            Guid? legalEntityId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalApprovalRuleSummaryResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (legalEntityId is null || legalEntityId == Guid.Empty)
                return Gagal<JournalApprovalRuleSummaryResponse>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            var ambang = await _db.Set<AccJournalApprovalRule>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId.Value)
                .Select(x => new { x.JournalTypeId, x.IsActive })
                .ToListAsync(ct);

            var jenisBerambang = ambang.Where(x => x.IsActive).Select(x => x.JournalTypeId).ToHashSet();

            var jenisAktif = await _db.Set<AccJournalType>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.IsActive)
                .Select(x => x.Id)
                .ToListAsync(ct);

            var data = new JournalApprovalRuleSummaryResponse
            {
                TotalRule = ambang.Count,
                ActiveRule = ambang.Count(x => x.IsActive),
                InactiveRule = ambang.Count(x => !x.IsActive),
                JournalTypeWithActiveRule = jenisBerambang.Count,
                ActiveJournalTypeWithoutRule = jenisAktif.Count(x => !jenisBerambang.Contains(x))
            };

            return AccountingServiceResult<JournalApprovalRuleSummaryResponse>.Ok(
                data, "Ringkasan aturan persetujuan jurnal berhasil diambil.");
        }

        public async Task<AccountingServiceResult<PagedResult<JournalApprovalRuleResponse>>> GetPagedAsync(
            JournalApprovalRuleQuery query,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<PagedResult<JournalApprovalRuleResponse>>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (query.LegalEntityId is null || query.LegalEntityId == Guid.Empty)
                return Gagal<PagedResult<JournalApprovalRuleResponse>>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            if (query.RequiredApprovalLevels is not null && !TingkatSah(query.RequiredApprovalLevels.Value))
                return Gagal<PagedResult<JournalApprovalRuleResponse>>(StatusCodes.Status400BadRequest, PesanTingkat);

            var rentang = TentukanRentang(query.StartDate, query.EndDate, query.CustomPeriod);
            if (rentang.Galat is not null)
                return Gagal<PagedResult<JournalApprovalRuleResponse>>(StatusCodes.Status400BadRequest, rentang.Galat);

            var halaman = Math.Max(1, query.PageNumber ?? 1);
            var ukuran = Math.Clamp(query.PageSize ?? UkuranHalamanBawaan, 1, UkuranHalamanMaksimum);
            var turun = string.Equals(query.SortDirection?.Trim(), "desc", StringComparison.OrdinalIgnoreCase);

            var sumber = _db.Set<AccJournalApprovalRule>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == query.LegalEntityId.Value);

            if (query.JournalTypeId is not null && query.JournalTypeId != Guid.Empty)
                sumber = sumber.Where(x => x.JournalTypeId == query.JournalTypeId.Value);

            if (query.IsActive is not null)
                sumber = sumber.Where(x => x.IsActive == query.IsActive.Value);

            if (query.RequiredApprovalLevels is not null)
                sumber = sumber.Where(x => x.RequiredApprovalLevels == query.RequiredApprovalLevels.Value);

            if (rentang.Mulai is not null)
                sumber = sumber.Where(x => x.CreateDateTime >= rentang.Mulai.Value);

            if (rentang.SebelumAkhir is not null)
                sumber = sumber.Where(x => x.CreateDateTime < rentang.SebelumAkhir.Value);

            var cari = query.Search?.Trim().ToLower();
            if (!string.IsNullOrEmpty(cari))
            {
                sumber = sumber.Where(x => x.JournalType != null
                    && (x.JournalType.JournalTypeCode.ToLower().Contains(cari)
                        || x.JournalType.JournalTypeName.ToLower().Contains(cari)));
            }

            var kolom = query.SortBy?.Trim().ToLowerInvariant();

            IOrderedQueryable<AccJournalApprovalRule> terurut = kolom switch
            {
                "startamount" => turun
                    ? sumber.OrderByDescending(x => x.StartAmount).ThenBy(x => x.JournalType!.JournalTypeCode)
                    : sumber.OrderBy(x => x.StartAmount).ThenBy(x => x.JournalType!.JournalTypeCode),
                "requiredapprovallevels" => turun
                    ? sumber.OrderByDescending(x => x.RequiredApprovalLevels).ThenBy(x => x.StartAmount)
                    : sumber.OrderBy(x => x.RequiredApprovalLevels).ThenBy(x => x.StartAmount),
                "updatedatetime" => turun
                    ? sumber.OrderByDescending(x => x.UpdateDateTime ?? x.CreateDateTime).ThenBy(x => x.StartAmount)
                    : sumber.OrderBy(x => x.UpdateDateTime ?? x.CreateDateTime).ThenBy(x => x.StartAmount),
                "createdatetime" => turun
                    ? sumber.OrderByDescending(x => x.CreateDateTime).ThenBy(x => x.StartAmount)
                    : sumber.OrderBy(x => x.CreateDateTime).ThenBy(x => x.StartAmount),
                _ => turun
                    ? sumber.OrderByDescending(x => x.JournalType!.JournalTypeCode).ThenBy(x => x.StartAmount)
                    : sumber.OrderBy(x => x.JournalType!.JournalTypeCode).ThenBy(x => x.StartAmount)
            };

            var total = await sumber.CountAsync(ct);

            var baris = await terurut
                .Skip((halaman - 1) * ukuran)
                .Take(ukuran)
                .Select(x => x.Id)
                .ToListAsync(ct);

            var isi = await SusunResponsAsync(baris, ct);

            var data = new PagedResult<JournalApprovalRuleResponse>
            {
                PageNumber = halaman,
                PageSize = ukuran,
                TotalData = total,
                TotalPage = total == 0 ? 0 : (int)Math.Ceiling(total / (double)ukuran),
                Items = baris.Where(isi.ContainsKey).Select(x => isi[x]).ToList()
            };

            return AccountingServiceResult<PagedResult<JournalApprovalRuleResponse>>.Ok(
                data, "Aturan persetujuan jurnal berhasil diambil.");
        }

        public async Task<AccountingServiceResult<List<JournalApprovalRuleOptionResponse>>> GetOptionsAsync(
            JournalApprovalRuleOptionQuery query,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<List<JournalApprovalRuleOptionResponse>>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (query.LegalEntityId is null || query.LegalEntityId == Guid.Empty)
                return Gagal<List<JournalApprovalRuleOptionResponse>>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            var sumber = _db.Set<AccJournalApprovalRule>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == query.LegalEntityId.Value);

            if (query.OnlyActive ?? true)
                sumber = sumber.Where(x => x.IsActive);

            if (query.JournalTypeId is not null && query.JournalTypeId != Guid.Empty)
                sumber = sumber.Where(x => x.JournalTypeId == query.JournalTypeId.Value);

            var cari = query.Search?.Trim().ToLower();
            if (!string.IsNullOrEmpty(cari))
            {
                sumber = sumber.Where(x => x.JournalType != null
                    && (x.JournalType.JournalTypeCode.ToLower().Contains(cari)
                        || x.JournalType.JournalTypeName.ToLower().Contains(cari)));
            }

            var baris = await sumber
                .OrderBy(x => x.JournalType!.JournalTypeCode)
                .ThenBy(x => x.StartAmount)
                .Select(x => new
                {
                    x.Id,
                    x.JournalTypeId,
                    Kode = x.JournalType != null ? x.JournalType.JournalTypeCode : string.Empty,
                    x.StartAmount,
                    x.RequiredApprovalLevels,
                    x.IsActive
                })
                .ToListAsync(ct);

            var data = baris
                .Select(x => new JournalApprovalRuleOptionResponse
                {
                    Id = x.Id,
                    JournalTypeId = x.JournalTypeId,
                    JournalTypeCode = x.Kode,
                    StartAmount = x.StartAmount,
                    RequiredApprovalLevels = x.RequiredApprovalLevels,
                    IsActive = x.IsActive,
                    Label = $"{x.Kode} mulai {Rupiah(x.StartAmount)} → {x.RequiredApprovalLevels} tingkat"
                })
                .ToList();

            return AccountingServiceResult<List<JournalApprovalRuleOptionResponse>>.Ok(
                data, "Pilihan aturan persetujuan jurnal berhasil diambil.");
        }

        public async Task<AccountingServiceResult<JournalApprovalRuleResponse>> GetByIdAsync(
            Guid id,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalApprovalRuleResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var isi = await SusunResponsAsync(new[] { id }, ct);

            return isi.TryGetValue(id, out var data)
                ? AccountingServiceResult<JournalApprovalRuleResponse>.Ok(data, "Rincian aturan persetujuan jurnal berhasil diambil.")
                : Gagal<JournalApprovalRuleResponse>(StatusCodes.Status404NotFound, PesanTidakDitemukan);
        }

        public async Task<AccountingServiceResult<JournalApprovalRuleResponse>> CreateAsync(
            CreateJournalApprovalRuleRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalApprovalRuleResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (request.LegalEntityId is null || request.LegalEntityId == Guid.Empty)
                return Gagal<JournalApprovalRuleResponse>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            var badanHukum = await _db.Set<MstLegalEntity>()
                .AsNoTracking()
                .Where(x => x.Id == request.LegalEntityId.Value && !x.IsDelete && x.IsActive)
                .Select(x => new { x.Id, x.LegalEntityName })
                .FirstOrDefaultAsync(ct);

            if (badanHukum is null)
                return Gagal<JournalApprovalRuleResponse>(StatusCodes.Status400BadRequest, PesanBadanHukumTidakDitemukan);

            if (request.JournalTypeId is null || request.JournalTypeId == Guid.Empty)
                return Gagal<JournalApprovalRuleResponse>(StatusCodes.Status400BadRequest, PesanJenisTidakDitemukan);

            var jenis = await _db.Set<AccJournalType>()
                .AsNoTracking()
                .Where(x => x.Id == request.JournalTypeId.Value && !x.IsDelete)
                .Select(x => new { x.Id, x.JournalTypeCode, x.IsActive })
                .FirstOrDefaultAsync(ct);

            if (jenis is null)
                return Gagal<JournalApprovalRuleResponse>(StatusCodes.Status400BadRequest, PesanJenisTidakDitemukan);

            var isian = PeriksaIsian(request.StartAmount, request.RequiredApprovalLevels, request.Description);
            if (isian.Galat is not null) return Gagal<JournalApprovalRuleResponse>(StatusCodes.Status400BadRequest, isian.Galat);

            if (!jenis.IsActive)
            {
                return Gagal<JournalApprovalRuleResponse>(
                    StatusCodes.Status409Conflict,
                    $"Jenis jurnal {jenis.JournalTypeCode} nonaktif dan tidak dapat diberi ambang baru.");
            }

            var aktif = request.IsActive ?? true;
            var sekarang = DateTime.UtcNow;

            var ambang = new AccJournalApprovalRule
            {
                Id = Guid.NewGuid(),
                LegalEntityId = badanHukum.Id,
                JournalTypeId = jenis.Id,
                StartAmount = isian.Nominal,
                RequiredApprovalLevels = isian.Tingkat,
                Description = isian.Keterangan,
                IsActive = aktif,
                CreateBy = actorUserId,
                CreateDateTime = sekarang
            };

            await using var transaksi = await _db.Database.BeginTransactionAsync(ct);

            await KunciAmbangAsync(ambang.LegalEntityId, ambang.JournalTypeId, ct);

            var kembar = await AdaKembarAsync(ambang.LegalEntityId, ambang.JournalTypeId, ambang.StartAmount, null, ct);
            if (kembar) return Gagal<JournalApprovalRuleResponse>(StatusCodes.Status409Conflict, PesanKembar(jenis.JournalTypeCode, ambang.StartAmount));

            if (aktif)
            {
                var urutan = await PeriksaUrutanAsync(
                    ambang.LegalEntityId, ambang.JournalTypeId, null, ambang.StartAmount, ambang.RequiredApprovalLevels, ct);
                if (urutan is not null) return Gagal<JournalApprovalRuleResponse>(StatusCodes.Status409Conflict, urutan);
            }

            _db.Set<AccJournalApprovalRule>().Add(ambang);

            try
            {
                await _db.SaveChangesAsync(ct);
                await transaksi.CommitAsync(ct);
            }
            catch (DbUpdateException ex) when (PelanggaranUnik(ex))
            {
                await transaksi.RollbackAsync(ct);
                _db.ChangeTracker.Clear();
                return Gagal<JournalApprovalRuleResponse>(StatusCodes.Status409Conflict, PesanKembar(jenis.JournalTypeCode, ambang.StartAmount));
            }

            var isi = await SusunResponsAsync(new[] { ambang.Id }, ct);

            return AccountingServiceResult<JournalApprovalRuleResponse>.Ok(
                isi.GetValueOrDefault(ambang.Id),
                $"Ambang persetujuan {jenis.JournalTypeCode} {badanHukum.LegalEntityName} mulai {Rupiah(ambang.StartAmount)} → "
                + $"{ambang.RequiredApprovalLevels} tingkat ditambahkan ({LabelAktif(aktif)}).",
                StatusCodes.Status201Created);
        }

        public async Task<(AccountingServiceResult<JournalApprovalRuleResponse> Hasil, bool Berubah)> UpdateAsync(
            Guid id,
            UpdateJournalApprovalRuleRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalApprovalRuleResponse>(_db, ct);
            if (penjaga is not null) return (penjaga, false);

            var isian = PeriksaIsian(request.StartAmount, request.RequiredApprovalLevels, request.Description);
            if (isian.Galat is not null) return (Gagal<JournalApprovalRuleResponse>(StatusCodes.Status400BadRequest, isian.Galat), false);

            await using var transaksi = await _db.Database.BeginTransactionAsync(ct);

            var ambang = await _db.Set<AccJournalApprovalRule>()
                .Include(x => x.JournalType)
                .Include(x => x.LegalEntity)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

            if (ambang is null) return (Gagal<JournalApprovalRuleResponse>(StatusCodes.Status404NotFound, PesanTidakDitemukan), false);

            await KunciAmbangAsync(ambang.LegalEntityId, ambang.JournalTypeId, ct);

            var kode = ambang.JournalType?.JournalTypeCode ?? string.Empty;
            var aktifBaru = request.IsActive ?? ambang.IsActive;

            var bagian = new List<string>();

            if (ambang.StartAmount != isian.Nominal)
                bagian.Add($"mulai {Rupiah(ambang.StartAmount)} → {Rupiah(isian.Nominal)}");

            if (ambang.RequiredApprovalLevels != isian.Tingkat)
                bagian.Add($"{ambang.RequiredApprovalLevels} → {isian.Tingkat} tingkat");

            if (ambang.IsActive != aktifBaru)
                bagian.Add($"{LabelAktif(ambang.IsActive)} → {LabelAktif(aktifBaru)}");

            if (!string.Equals(ambang.Description ?? string.Empty, isian.Keterangan ?? string.Empty, StringComparison.Ordinal))
                bagian.Add("keterangan diubah");

            if (bagian.Count == 0)
            {
                await transaksi.RollbackAsync(ct);
                var tetap = await SusunResponsAsync(new[] { id }, ct);

                return (AccountingServiceResult<JournalApprovalRuleResponse>.Ok(
                    tetap.GetValueOrDefault(id),
                    $"Ambang persetujuan {kode} mulai {Rupiah(ambang.StartAmount)} tidak berubah."), false);
            }

            if (ambang.StartAmount != isian.Nominal)
            {
                var kembar = await AdaKembarAsync(ambang.LegalEntityId, ambang.JournalTypeId, isian.Nominal, ambang.Id, ct);
                if (kembar) return (Gagal<JournalApprovalRuleResponse>(StatusCodes.Status409Conflict, PesanKembar(kode, isian.Nominal)), false);
            }

            if (aktifBaru)
            {
                var urutan = await PeriksaUrutanAsync(
                    ambang.LegalEntityId, ambang.JournalTypeId, ambang.Id, isian.Nominal, isian.Tingkat, ct);
                if (urutan is not null) return (Gagal<JournalApprovalRuleResponse>(StatusCodes.Status409Conflict, urutan), false);
            }

            ambang.StartAmount = isian.Nominal;
            ambang.RequiredApprovalLevels = isian.Tingkat;
            ambang.Description = isian.Keterangan;
            ambang.IsActive = aktifBaru;
            ambang.UpdateBy = actorUserId;
            ambang.UpdateDateTime = DateTime.UtcNow;

            try
            {
                await _db.SaveChangesAsync(ct);
                await transaksi.CommitAsync(ct);
            }
            catch (DbUpdateException ex) when (PelanggaranUnik(ex))
            {
                await transaksi.RollbackAsync(ct);
                _db.ChangeTracker.Clear();
                return (Gagal<JournalApprovalRuleResponse>(StatusCodes.Status409Conflict, PesanKembar(kode, isian.Nominal)), false);
            }

            var isi = await SusunResponsAsync(new[] { id }, ct);

            return (AccountingServiceResult<JournalApprovalRuleResponse>.Ok(
                isi.GetValueOrDefault(id),
                $"Ambang persetujuan {kode} {ambang.LegalEntity?.LegalEntityName}: {string.Join("; ", bagian)}."), true);
        }

        public async Task<(AccountingServiceResult<JournalApprovalRuleResponse> Hasil, bool Berubah)> UpdateStatusAsync(
            Guid id,
            UpdateJournalApprovalRuleStatusRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalApprovalRuleResponse>(_db, ct);
            if (penjaga is not null) return (penjaga, false);

            if (request.IsActive is null)
                return (Gagal<JournalApprovalRuleResponse>(StatusCodes.Status400BadRequest, PesanStatusWajib), false);

            await using var transaksi = await _db.Database.BeginTransactionAsync(ct);

            var ambang = await _db.Set<AccJournalApprovalRule>()
                .Include(x => x.JournalType)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

            if (ambang is null) return (Gagal<JournalApprovalRuleResponse>(StatusCodes.Status404NotFound, PesanTidakDitemukan), false);

            var kode = ambang.JournalType?.JournalTypeCode ?? string.Empty;

            if (ambang.IsActive == request.IsActive.Value)
            {
                await transaksi.RollbackAsync(ct);
                var tetap = await SusunResponsAsync(new[] { id }, ct);

                return (AccountingServiceResult<JournalApprovalRuleResponse>.Ok(
                    tetap.GetValueOrDefault(id),
                    $"Ambang persetujuan {kode} mulai {Rupiah(ambang.StartAmount)} sudah {LabelAktif(ambang.IsActive)}."), false);
            }

            if (request.IsActive.Value)
            {
                await KunciAmbangAsync(ambang.LegalEntityId, ambang.JournalTypeId, ct);

                var urutan = await PeriksaUrutanAsync(
                    ambang.LegalEntityId, ambang.JournalTypeId, ambang.Id, ambang.StartAmount, ambang.RequiredApprovalLevels, ct);
                if (urutan is not null) return (Gagal<JournalApprovalRuleResponse>(StatusCodes.Status409Conflict, urutan), false);
            }

            ambang.IsActive = request.IsActive.Value;
            ambang.UpdateBy = actorUserId;
            ambang.UpdateDateTime = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            await transaksi.CommitAsync(ct);

            var isi = await SusunResponsAsync(new[] { id }, ct);

            return (AccountingServiceResult<JournalApprovalRuleResponse>.Ok(
                isi.GetValueOrDefault(id),
                $"Ambang persetujuan {kode} mulai {Rupiah(ambang.StartAmount)} {(ambang.IsActive ? "diaktifkan" : "dinonaktifkan")}."), true);
        }

        public async Task<AccountingServiceResult<JournalApprovalRuleDeleteResponse>> DeleteAsync(
            Guid id,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<JournalApprovalRuleDeleteResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var ambang = await _db.Set<AccJournalApprovalRule>()
                .Include(x => x.JournalType)
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, ct);

            if (ambang is null) return Gagal<JournalApprovalRuleDeleteResponse>(StatusCodes.Status404NotFound, PesanTidakDitemukan);

            var kode = ambang.JournalType?.JournalTypeCode ?? string.Empty;
            var sekarang = DateTime.UtcNow;

            ambang.IsActive = false;
            ambang.IsDelete = true;
            ambang.DeleteBy = actorUserId;
            ambang.DeleteDateTime = sekarang;

            await _db.SaveChangesAsync(ct);

            var data = new JournalApprovalRuleDeleteResponse
            {
                Id = ambang.Id,
                JournalTypeCode = kode,
                StartAmount = ambang.StartAmount,
                IsDelete = true
            };

            return AccountingServiceResult<JournalApprovalRuleDeleteResponse>.Ok(
                data,
                $"Ambang persetujuan {kode} mulai {Rupiah(ambang.StartAmount)} → {ambang.RequiredApprovalLevels} tingkat dihapus. "
                + "Jurnal yang sedang menunggu persetujuan tidak terpengaruh.");
        }

        public static async Task<(int JumlahTingkat, decimal? NominalMulai)> TentukanJenjangAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            Guid journalTypeId,
            decimal totalDebit,
            CancellationToken ct = default)
        {
            var ambang = await db.Set<AccJournalApprovalRule>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                    && x.IsActive
                    && x.LegalEntityId == legalEntityId
                    && x.JournalTypeId == journalTypeId
                    && x.StartAmount <= totalDebit)
                .OrderByDescending(x => x.StartAmount)
                .Select(x => new { x.RequiredApprovalLevels, x.StartAmount })
                .FirstOrDefaultAsync(ct);

            return ambang is null ? (1, null) : (ambang.RequiredApprovalLevels, ambang.StartAmount);
        }

        public async Task<AccountingServiceResult<List<ApprovalProcessLevelResponse>>> GetProcessLevelsAsync(
            Guid? legalEntityId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<List<ApprovalProcessLevelResponse>>(_db, ct);
            if (penjaga is not null) return penjaga;

            if (legalEntityId is null || legalEntityId == Guid.Empty)
                return Gagal<List<ApprovalProcessLevelResponse>>(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            var adaBadanHukum = await _db.Set<MstLegalEntity>()
                .AsNoTracking()
                .AnyAsync(x => x.Id == legalEntityId.Value && !x.IsDelete && x.IsActive, ct);

            if (!adaBadanHukum)
                return Gagal<List<ApprovalProcessLevelResponse>>(StatusCodes.Status400BadRequest, PesanBadanHukumTidakDitemukan);

            var data = await SusunTingkatProsesAsync(legalEntityId.Value, ct);

            return AccountingServiceResult<List<ApprovalProcessLevelResponse>>.Ok(
                data, "Jumlah tingkat persetujuan anggaran dan penutupan periode berhasil diambil.");
        }

        public async Task<(AccountingServiceResult<ApprovalProcessLevelResponse> Hasil, string PesanLog)> UpdateProcessLevelAsync(
            UpdateApprovalProcessLevelRequest request,
            Guid actorUserId,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<ApprovalProcessLevelResponse>(_db, ct);
            if (penjaga is not null) return (penjaga, penjaga.Message);

            if (request.LegalEntityId is null || request.LegalEntityId == Guid.Empty)
                return TolakTingkatProses(StatusCodes.Status400BadRequest, PesanBadanHukumWajib);

            var badanHukum = await _db.Set<MstLegalEntity>()
                .AsNoTracking()
                .Where(x => x.Id == request.LegalEntityId.Value && !x.IsDelete && x.IsActive)
                .Select(x => new { x.Id, x.LegalEntityName })
                .FirstOrDefaultAsync(ct);

            if (badanHukum is null)
                return TolakTingkatProses(StatusCodes.Status400BadRequest, PesanBadanHukumTidakDitemukan);

            if (request.Process is null || !Enum.IsDefined(request.Process.Value))
                return TolakTingkatProses(StatusCodes.Status400BadRequest, PesanProsesTidakDikenal);

            if (request.RequiredApprovalLevels is null || !TingkatSah(request.RequiredApprovalLevels.Value))
                return TolakTingkatProses(StatusCodes.Status400BadRequest, PesanTingkat);

            var proses = request.Process.Value;
            var tingkatBaru = request.RequiredApprovalLevels.Value;
            var namaProses = NamaProses(proses);

            await using var transaksi = await _db.Database.BeginTransactionAsync(ct);

            await KunciPengaturanAsync(badanHukum.Id, proses, ct);

            var pengaturan = await _db.Set<AccApprovalLevelSetting>()
                .FirstOrDefaultAsync(x => !x.IsDelete
                    && x.LegalEntityId == badanHukum.Id
                    && x.ApprovalProcess == proses, ct);

            if (pengaturan is not null && pengaturan.RequiredApprovalLevels == tingkatBaru)
            {
                await transaksi.RollbackAsync(ct);
                var tetap = await SusunTingkatProsesAsync(badanHukum.Id, ct);

                return (AccountingServiceResult<ApprovalProcessLevelResponse>.Ok(
                        tetap.First(x => x.Process == proses),
                        $"Jumlah tingkat persetujuan {namaProses} tetap {tingkatBaru} tingkat."),
                    $"Jumlah tingkat persetujuan {namaProses} {badanHukum.LegalEntityName} tetap {tingkatBaru} tingkat.");
            }

            var tingkatLama = pengaturan?.RequiredApprovalLevels ?? 1;
            var sekarang = DateTime.UtcNow;

            if (pengaturan is null)
            {
                _db.Set<AccApprovalLevelSetting>().Add(new AccApprovalLevelSetting
                {
                    Id = Guid.NewGuid(),
                    LegalEntityId = badanHukum.Id,
                    ApprovalProcess = proses,
                    RequiredApprovalLevels = tingkatBaru,
                    CreateBy = actorUserId,
                    CreateDateTime = sekarang
                });
            }
            else
            {
                pengaturan.RequiredApprovalLevels = tingkatBaru;
                pengaturan.UpdateBy = actorUserId;
                pengaturan.UpdateDateTime = sekarang;
            }

            try
            {
                await _db.SaveChangesAsync(ct);
                await transaksi.CommitAsync(ct);
            }
            catch (DbUpdateException ex) when (PelanggaranUnik(ex))
            {
                await transaksi.RollbackAsync(ct);
                _db.ChangeTracker.Clear();
                return TolakTingkatProses(StatusCodes.Status409Conflict, PesanPengaturanBentrok);
            }

            var isi = await SusunTingkatProsesAsync(badanHukum.Id, ct);

            var bagian = tingkatLama == tingkatBaru
                ? $"tetap {tingkatBaru} tingkat."
                : $"diubah dari {tingkatLama} menjadi {tingkatBaru} tingkat.";

            return (AccountingServiceResult<ApprovalProcessLevelResponse>.Ok(
                    isi.First(x => x.Process == proses),
                    $"Jumlah tingkat persetujuan {namaProses} {bagian}"),
                $"Jumlah tingkat persetujuan {namaProses} {badanHukum.LegalEntityName} {bagian}");
        }

        public static async Task<int> TentukanJumlahTingkatProsesAsync(
            ApplicationDbContext db,
            Guid legalEntityId,
            ApprovalLevelProcess proses,
            CancellationToken ct = default)
        {
            var tingkat = await db.Set<AccApprovalLevelSetting>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                    && x.LegalEntityId == legalEntityId
                    && x.ApprovalProcess == proses)
                .Select(x => (int?)x.RequiredApprovalLevels)
                .FirstOrDefaultAsync(ct);

            return tingkat ?? 1;
        }

        private async Task<List<ApprovalProcessLevelResponse>> SusunTingkatProsesAsync(
            Guid legalEntityId,
            CancellationToken ct)
        {
            var baris = await _db.Set<AccApprovalLevelSetting>()
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.LegalEntityId == legalEntityId)
                .Select(x => new
                {
                    x.ApprovalProcess,
                    x.RequiredApprovalLevels,
                    x.CreateBy,
                    x.CreateDateTime,
                    x.UpdateBy,
                    x.UpdateDateTime
                })
                .ToListAsync(ct);

            var nama = await AmbilNamaAktorAsync(
                baris.SelectMany(x => new Guid?[] { x.CreateBy, x.UpdateBy }), ct);

            return Enum.GetValues<ApprovalLevelProcess>()
                .OrderBy(x => (int)x)
                .Select(proses =>
                {
                    var pengaturan = baris.FirstOrDefault(x => x.ApprovalProcess == proses);

                    if (pengaturan is null)
                    {
                        return new ApprovalProcessLevelResponse
                        {
                            LegalEntityId = legalEntityId,
                            Process = proses,
                            ProcessName = NamaProses(proses),
                            RequiredApprovalLevels = 1,
                            IsConfigured = false
                        };
                    }

                    var pernahDiubah = pengaturan.UpdateDateTime.HasValue && pengaturan.UpdateBy != Guid.Empty;
                    var pengubah = pernahDiubah ? pengaturan.UpdateBy : pengaturan.CreateBy;

                    return new ApprovalProcessLevelResponse
                    {
                        LegalEntityId = legalEntityId,
                        Process = proses,
                        ProcessName = NamaProses(proses),
                        RequiredApprovalLevels = pengaturan.RequiredApprovalLevels,
                        IsConfigured = true,
                        UpdatedByName = nama.GetValueOrDefault(pengubah),
                        UpdatedAt = pernahDiubah ? pengaturan.UpdateDateTime : pengaturan.CreateDateTime
                    };
                })
                .ToList();
        }

        private async Task KunciPengaturanAsync(Guid legalEntityId, ApprovalLevelProcess proses, CancellationToken ct)
        {
            if (!_db.Database.IsNpgsql()) return;

            await _db.Database.ExecuteSqlRawAsync(
                "SELECT pg_advisory_xact_lock(hashtext({0}));",
                [$"ACC_TINGKAT_PROSES_{legalEntityId:N}_{(int)proses}"],
                ct);
        }

        private static (AccountingServiceResult<ApprovalProcessLevelResponse> Hasil, string PesanLog) TolakTingkatProses(
            int kodeStatus,
            string pesan)
            => (Gagal<ApprovalProcessLevelResponse>(kodeStatus, pesan), pesan);

        private static string NamaProses(ApprovalLevelProcess proses) => proses switch
        {
            ApprovalLevelProcess.Budget => "Anggaran",
            ApprovalLevelProcess.PeriodClosing => "Penutupan Periode",
            _ => proses.ToString()
        };

        private async Task<string?> PeriksaUrutanAsync(
            Guid legalEntityId,
            Guid journalTypeId,
            Guid? kecuali,
            decimal nominal,
            int tingkat,
            CancellationToken ct)
        {
            var bentrok = await _db.Set<AccJournalApprovalRule>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                    && x.IsActive
                    && x.LegalEntityId == legalEntityId
                    && x.JournalTypeId == journalTypeId
                    && (kecuali == null || x.Id != kecuali.Value)
                    && ((x.StartAmount < nominal && x.RequiredApprovalLevels > tingkat)
                        || (x.StartAmount > nominal && x.RequiredApprovalLevels < tingkat)))
                .OrderBy(x => x.StartAmount)
                .Select(x => new { x.StartAmount, x.RequiredApprovalLevels })
                .FirstOrDefaultAsync(ct);

            if (bentrok is null) return null;

            var (tinggiNominal, tinggiTingkat, rendahNominal, rendahTingkat) = bentrok.StartAmount > nominal
                ? (bentrok.StartAmount, bentrok.RequiredApprovalLevels, nominal, tingkat)
                : (nominal, tingkat, bentrok.StartAmount, bentrok.RequiredApprovalLevels);

            return $"Ambang mulai {Rupiah(tinggiNominal)} meminta {tinggiTingkat} tingkat, lebih sedikit dari ambang mulai "
                + $"{Rupiah(rendahNominal)} ({rendahTingkat} tingkat). Ambang yang lebih tinggi tidak boleh meminta tingkat lebih sedikit.";
        }

        private Task<bool> AdaKembarAsync(
            Guid legalEntityId,
            Guid journalTypeId,
            decimal nominal,
            Guid? kecuali,
            CancellationToken ct)
        {
            return _db.Set<AccJournalApprovalRule>()
                .AsNoTracking()
                .AnyAsync(x => !x.IsDelete
                    && x.LegalEntityId == legalEntityId
                    && x.JournalTypeId == journalTypeId
                    && x.StartAmount == nominal
                    && (kecuali == null || x.Id != kecuali.Value), ct);
        }

        private async Task KunciAmbangAsync(Guid legalEntityId, Guid journalTypeId, CancellationToken ct)
        {
            if (!_db.Database.IsNpgsql()) return;

            await _db.Database.ExecuteSqlRawAsync(
                "SELECT pg_advisory_xact_lock(hashtext({0}));",
                [$"ACC_AMBANG_{legalEntityId:N}_{journalTypeId:N}"],
                ct);
        }

        private async Task<Dictionary<Guid, JournalApprovalRuleResponse>> SusunResponsAsync(
            IReadOnlyCollection<Guid> idAmbang,
            CancellationToken ct)
        {
            if (idAmbang.Count == 0) return new Dictionary<Guid, JournalApprovalRuleResponse>();

            var baris = await _db.Set<AccJournalApprovalRule>()
                .AsNoTracking()
                .Where(x => idAmbang.Contains(x.Id) && !x.IsDelete)
                .Select(x => new
                {
                    x.Id,
                    x.LegalEntityId,
                    NamaBadanHukum = x.LegalEntity != null ? x.LegalEntity.LegalEntityName : string.Empty,
                    x.JournalTypeId,
                    KodeJenis = x.JournalType != null ? x.JournalType.JournalTypeCode : string.Empty,
                    NamaJenis = x.JournalType != null ? x.JournalType.JournalTypeName : string.Empty,
                    JenisAktif = x.JournalType != null && x.JournalType.IsActive && !x.JournalType.IsDelete,
                    x.StartAmount,
                    x.RequiredApprovalLevels,
                    x.Description,
                    x.IsActive,
                    x.CreateDateTime,
                    x.CreateBy,
                    x.UpdateDateTime,
                    x.UpdateBy
                })
                .ToListAsync(ct);

            if (baris.Count == 0) return new Dictionary<Guid, JournalApprovalRuleResponse>();

            var kelompok = baris.Select(x => new { x.LegalEntityId, x.JournalTypeId }).Distinct().ToList();
            var idBadanHukum = kelompok.Select(x => x.LegalEntityId).Distinct().ToList();
            var idJenis = kelompok.Select(x => x.JournalTypeId).Distinct().ToList();

            var ambangAktif = await _db.Set<AccJournalApprovalRule>()
                .AsNoTracking()
                .Where(x => !x.IsDelete
                    && x.IsActive
                    && idBadanHukum.Contains(x.LegalEntityId)
                    && idJenis.Contains(x.JournalTypeId))
                .Select(x => new { x.LegalEntityId, x.JournalTypeId, x.StartAmount })
                .ToListAsync(ct);

            var nama = await AmbilNamaAktorAsync(
                baris.SelectMany(x => new Guid?[] { x.CreateBy, x.UpdateBy }), ct);

            return baris.ToDictionary(
                x => x.Id,
                x => new JournalApprovalRuleResponse
                {
                    Id = x.Id,
                    LegalEntityId = x.LegalEntityId,
                    LegalEntityName = x.NamaBadanHukum,
                    JournalTypeId = x.JournalTypeId,
                    JournalTypeCode = x.KodeJenis,
                    JournalTypeName = x.NamaJenis,
                    JournalTypeIsActive = x.JenisAktif,
                    StartAmount = x.StartAmount,
                    NextStartAmount = x.IsActive
                        ? ambangAktif
                            .Where(a => a.LegalEntityId == x.LegalEntityId
                                && a.JournalTypeId == x.JournalTypeId
                                && a.StartAmount > x.StartAmount)
                            .Select(a => (decimal?)a.StartAmount)
                            .Min()
                        : null,
                    RequiredApprovalLevels = x.RequiredApprovalLevels,
                    Description = x.Description,
                    IsActive = x.IsActive,
                    CreateDateTime = x.CreateDateTime,
                    CreateBy = x.CreateBy,
                    CreateByName = nama.GetValueOrDefault(x.CreateBy),
                    UpdateDateTime = x.UpdateDateTime,
                    UpdateBy = x.UpdateDateTime.HasValue && x.UpdateBy != Guid.Empty ? x.UpdateBy : null,
                    UpdateByName = x.UpdateDateTime.HasValue && x.UpdateBy != Guid.Empty ? nama.GetValueOrDefault(x.UpdateBy) : null
                });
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

        private static (string? Galat, decimal Nominal, int Tingkat, string? Keterangan) PeriksaIsian(
            decimal? nominal,
            int? tingkat,
            string? keterangan)
        {
            if (nominal is null || nominal.Value < 0m || nominal.Value > NominalMaksimum
                || decimal.Round(nominal.Value, 2) != nominal.Value)
            {
                return (PesanNominal, 0m, 0, null);
            }

            if (tingkat is null || !TingkatSah(tingkat.Value))
                return (PesanTingkat, 0m, 0, null);

            var rapi = string.IsNullOrWhiteSpace(keterangan) ? null : keterangan.Trim();

            if (rapi is not null && rapi.Length > PanjangKeteranganMaksimum)
                return (PesanKeterangan, 0m, 0, null);

            return (null, nominal.Value, tingkat.Value, rapi);
        }

        private static (string? Galat, DateTime? Mulai, DateTime? SebelumAkhir) TentukanRentang(
            DateTime? startDate,
            DateTime? endDate,
            string? customPeriod)
        {
            var periode = customPeriod?.Trim().ToLowerInvariant();
            var hariIni = AppDateTimeHelper.OperationalDate();

            DateTime? mulai = null;
            DateTime? sebelumAkhir = null;

            switch (periode)
            {
                case null:
                case "":
                case "custom":
                    if (startDate.HasValue) mulai = startDate.Value.Date;
                    if (endDate.HasValue) sebelumAkhir = endDate.Value.Date.AddDays(1);
                    break;

                case "today":
                    mulai = hariIni;
                    sebelumAkhir = hariIni.AddDays(1);
                    break;

                case "last7days":
                    mulai = hariIni.AddDays(-6);
                    sebelumAkhir = hariIni.AddDays(1);
                    break;

                case "last30days":
                    mulai = hariIni.AddDays(-29);
                    sebelumAkhir = hariIni.AddDays(1);
                    break;

                case "thismonth":
                    mulai = new DateTime(hariIni.Year, hariIni.Month, 1);
                    sebelumAkhir = mulai.Value.AddMonths(1);
                    break;

                case "lastmonth":
                    var awalBulanIni = new DateTime(hariIni.Year, hariIni.Month, 1);
                    mulai = awalBulanIni.AddMonths(-1);
                    sebelumAkhir = awalBulanIni;
                    break;

                default:
                    return ($"customPeriod '{customPeriod}' tidak valid.", null, null);
            }

            if (mulai.HasValue && sebelumAkhir.HasValue && mulai.Value >= sebelumAkhir.Value)
                return ("startDate tidak boleh lebih besar dari endDate.", null, null);

            DateTime? mulaiUtc = mulai.HasValue ? AppDateTimeHelper.OperationalDateToUtc(mulai.Value) : null;
            DateTime? sebelumAkhirUtc = sebelumAkhir.HasValue ? AppDateTimeHelper.OperationalDateToUtc(sebelumAkhir.Value) : null;

            return (null, mulaiUtc, sebelumAkhirUtc);
        }

        private static JournalApprovalRuleFormFieldResponse Isian(
            string nama,
            string label,
            string jenisIsian,
            bool wajibTambah,
            bool wajibUbah,
            int urutan,
            int? panjang = null,
            string? optionsSource = null,
            string? description = null,
            string? example = null)
        {
            return new JournalApprovalRuleFormFieldResponse
            {
                Name = nama,
                Label = label,
                Section = "Ambang",
                InputType = jenisIsian,
                IsRequiredOnCreate = wajibTambah,
                IsRequiredOnUpdate = wajibUbah,
                RequiredType = wajibTambah || wajibUbah ? "Required" : "Optional",
                MaxLength = panjang,
                OptionsSource = optionsSource,
                Description = description,
                Example = example,
                SortOrder = urutan
            };
        }

        private static bool TingkatSah(int tingkat) => tingkat >= 1 && tingkat <= TingkatMaksimum;

        private static string PesanKembar(string kode, decimal nominal)
            => $"Ambang mulai {Rupiah(nominal)} untuk jenis {kode} sudah ada. Ubah atau aktifkan ambang itu.";

        private static string LabelAktif(bool aktif) => aktif ? "aktif" : "nonaktif";

        private static string Rupiah(decimal nilai) => $"Rp {nilai.ToString("#,##0.##", BudayaIndonesia)}";

        private static bool PelanggaranUnik(DbUpdateException ex)
            => ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };

        private static AccountingServiceResult<T> Gagal<T>(int kodeStatus, string pesan)
            => AccountingServiceResult<T>.Fail(kodeStatus, pesan);
    }
}

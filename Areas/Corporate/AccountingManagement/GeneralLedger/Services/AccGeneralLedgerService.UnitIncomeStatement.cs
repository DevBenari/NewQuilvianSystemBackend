using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Services;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.DTOs;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.GeneralLedger.Services
{
    public partial class AccGeneralLedgerService
    {
        public const string KunciBarisBelumTeratribusi = "UNATTRIBUTED";

        private const string NamaBarisBelumTeratribusi = "Belum teratribusi";

        private const string PesanBarisTidakDikenali = "Baris laporan tidak dikenali.";

        private const string PesanUnitLaporanTidakDitemukan = "Unit biaya tidak ditemukan.";

        private sealed record UnitLaporan(Guid Id, string Kode, string Nama, bool Aktif);

        private sealed record JumlahAkunUnit(Guid AkunId, Guid? UnitId, decimal Debit, decimal Kredit);

        private sealed record UraianBaris(Guid Baris, AkunLaporan Akun, bool Alokasi, decimal Debit, decimal Kredit);

        private sealed class DasarLaporanUnit
        {
            public AccAccountingPeriod Periode { get; init; } = null!;

            public string NamaBadanHukum { get; init; } = string.Empty;

            public List<AkunLaporan> Akun { get; init; } = new();

            public Dictionary<Guid, AkunLaporan> PetaAkun { get; init; } = new();

            public List<JumlahAkunUnit> Jumlah { get; init; } = new();

            public Dictionary<Guid, CostCenterClassification> Klasifikasi { get; init; } = new();

            public Dictionary<Guid, Guid> PetaPendapatan { get; init; } = new();

            public HashSet<Guid> AkunAlokasi { get; init; } = new();

            public Dictionary<Guid, UnitLaporan> Unit { get; init; } = new();

            public AccCostAllocationService.KeadaanAlokasiPeriode Keadaan { get; init; } = null!;
        }

        public async Task<AccountingServiceResult<UnitIncomeStatementResponse>> GetUnitIncomeStatementAsync(
            UnitIncomeStatementQuery query,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<UnitIncomeStatementResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var siap = await SiapkanPeriodeLaporanUnitAsync<UnitIncomeStatementResponse>(
                query.LegalEntityId, query.PeriodCode, ct);
            if (siap.Gagal is not null) return siap.Gagal;

            var dasar = await MuatDasarLaporanUnitAsync(query.LegalEntityId, siap.Periode!, ct);
            var ringkasan = HitungRingkasanUnit(dasar);

            var kelompok = ringkasan
                .Where(x => !SemuaNol(x.Value))
                .Select(x => SusunBarisUnit(x.Key, x.Value, dasar))
                .GroupBy(x => x.GroupKind)
                .OrderBy(g => (int)g.Key)
                .Select(g =>
                {
                    var baris = g.OrderBy(x => x.CostCenterCode ?? string.Empty, StringComparer.Ordinal).ToList();

                    return new UnitIncomeStatementGroupResponse
                    {
                        GroupKind = g.Key,
                        GroupName = NamaKelompokUnit(g.Key),
                        Rows = baris,
                        Subtotal = Jumlahkan(baris)
                    };
                })
                .ToList();

            var total = Jumlahkan(kelompok.Select(x => x.Subtotal));

            var hasil = new UnitIncomeStatementResponse
            {
                LegalEntityId = query.LegalEntityId,
                LegalEntityName = dasar.NamaBadanHukum,
                PeriodCode = dasar.Periode.PeriodCode,
                PeriodName = NamaPeriode(dasar.Periode),
                PeriodStartDate = dasar.Periode.StartDate,
                PeriodEndDate = dasar.Periode.EndDate,
                AllocationState = dasar.Keadaan.Keadaan,
                AllocationStateName = AccCostAllocationService.NamaKeadaan(dasar.Keadaan.Keadaan),
                Groups = kelompok,
                Total = total,
                Notices = SusunCatatanLaporanUnit(kelompok, dasar.Keadaan)
            };

            return AccountingServiceResult<UnitIncomeStatementResponse>.Ok(
                hasil, $"Laba rugi per unit {hasil.PeriodName} berhasil diambil.");
        }

        public async Task<AccountingServiceResult<UnitIncomeStatementDetailResponse>> GetUnitIncomeStatementDetailAsync(
            UnitIncomeStatementDetailQuery query,
            CancellationToken ct = default)
        {
            var penjaga = await AccountingLegalEntityGuard.PeriksaAsync<UnitIncomeStatementDetailResponse>(_db, ct);
            if (penjaga is not null) return penjaga;

            var siap = await SiapkanPeriodeLaporanUnitAsync<UnitIncomeStatementDetailResponse>(
                query.LegalEntityId, query.PeriodCode, ct);
            if (siap.Gagal is not null) return siap.Gagal;

            var kunci = query.RowKey?.Trim() ?? string.Empty;
            Guid sasaran;

            if (string.Equals(kunci, KunciBarisBelumTeratribusi, StringComparison.Ordinal))
            {
                sasaran = Guid.Empty;
            }
            else if (!Guid.TryParse(kunci, out sasaran) || sasaran == Guid.Empty)
            {
                return AccountingServiceResult<UnitIncomeStatementDetailResponse>.Fail(
                    StatusCodes.Status400BadRequest, PesanBarisTidakDikenali);
            }

            var dasar = await MuatDasarLaporanUnitAsync(query.LegalEntityId, siap.Periode!, ct);

            if (sasaran != Guid.Empty && !dasar.Unit.ContainsKey(sasaran))
            {
                return AccountingServiceResult<UnitIncomeStatementDetailResponse>.Fail(
                    StatusCodes.Status404NotFound, PesanUnitLaporanTidakDitemukan);
            }

            var ringkasan = HitungRingkasanUnit(dasar);
            var baris = SusunBarisUnit(
                sasaran,
                ringkasan.TryGetValue(sasaran, out var nilaiBaris) ? nilaiBaris : new UnitIncomeStatementAmountsResponse(),
                dasar);

            var sebelum = new Dictionary<Guid, decimal>();
            var sesudah = new Dictionary<Guid, decimal>();

            foreach (var u in UraikanBaris(dasar).Where(x => x.Baris == sasaran))
            {
                var nilai = u.Akun.AccountType == AccountType.Revenue ? u.Kredit - u.Debit : u.Debit - u.Kredit;

                sesudah[u.Akun.Id] = sesudah.GetValueOrDefault(u.Akun.Id) + nilai;
                if (!u.Alokasi) sebelum[u.Akun.Id] = sebelum.GetValueOrDefault(u.Akun.Id) + nilai;
            }

            var nilaiAkun = sesudah.Keys.ToDictionary(
                x => x,
                x => new NilaiLaporan { Kini = sebelum.GetValueOrDefault(x), KiniYtd = sesudah[x] });

            var pendapatan = SusunBagian(
                AccountType.Revenue, dasar.Akun, nilaiAkun, sertakanNol: false, adaBanding: false, adaYtd: true);
            var beban = SusunBagian(
                AccountType.Expense, dasar.Akun, nilaiAkun, sertakanNol: false, adaBanding: false, adaYtd: true);

            var hasil = new UnitIncomeStatementDetailResponse
            {
                LegalEntityId = query.LegalEntityId,
                LegalEntityName = dasar.NamaBadanHukum,
                PeriodCode = dasar.Periode.PeriodCode,
                PeriodName = NamaPeriode(dasar.Periode),
                PeriodStartDate = dasar.Periode.StartDate,
                PeriodEndDate = dasar.Periode.EndDate,
                AllocationState = dasar.Keadaan.Keadaan,
                AllocationStateName = AccCostAllocationService.NamaKeadaan(dasar.Keadaan.Keadaan),
                Row = baris,
                Sections = new List<UnitIncomeStatementDetailSectionResponse>
                {
                    SusunBagianRincianUnit(pendapatan, dasar.AkunAlokasi),
                    SusunBagianRincianUnit(beban, dasar.AkunAlokasi)
                },
                ProfitBeforeAllocation = pendapatan.Total.Kini - beban.Total.Kini,
                ProfitAfterAllocation = (pendapatan.Total.KiniYtd ?? 0m) - (beban.Total.KiniYtd ?? 0m)
            };

            return AccountingServiceResult<UnitIncomeStatementDetailResponse>.Ok(
                hasil, $"Rincian laba rugi {SebutBarisUnit(baris)} {hasil.PeriodName} berhasil diambil.");
        }

        public static string SebutBarisUnit(UnitIncomeStatementRowResponse baris)
            => baris.CostCenterId.HasValue ? $"{baris.CostCenterCode} {baris.CostCenterName}" : baris.CostCenterName;

        private async Task<(AccountingServiceResult<T>? Gagal, AccAccountingPeriod? Periode)> SiapkanPeriodeLaporanUnitAsync<T>(
            Guid legalEntityId,
            string? periodCode,
            CancellationToken ct)
        {
            var siap = await SiapkanPeriodeLaporanAsync<T>(legalEntityId, periodCode, ct);
            if (siap.Gagal is null) return siap;

            var pesan = siap.Gagal.StatusCode == StatusCodes.Status400BadRequest
                ? "Kode periode harus berbentuk YYYY-MM."
                : $"Periode akuntansi {periodCode?.Trim()} tidak ditemukan.";

            return (AccountingServiceResult<T>.Fail(siap.Gagal.StatusCode, pesan), null);
        }

        private async Task<DasarLaporanUnit> MuatDasarLaporanUnitAsync(
            Guid legalEntityId,
            AccAccountingPeriod periode,
            CancellationToken ct)
        {
            var akun = await MuatAkunLaporanAsync(legalEntityId, ct);

            var idAkunLabaRugi = akun
                .Where(x => x.AccountType is AccountType.Revenue or AccountType.Expense)
                .Select(x => x.Id)
                .ToList();

            var awal = periode.StartDate;
            var akhir = periode.EndDate;

            var jumlah = await (await BarisTanpaTutupTahunAsync(legalEntityId, ct))
                .Where(x => idAkunLabaRugi.Contains(x.AccountId)
                            && _db.Set<AccJournal>().Any(j => j.Id == x.JournalId
                                                              && j.AccountingDate >= awal
                                                              && j.AccountingDate <= akhir))
                .GroupBy(x => new { x.AccountId, x.CostCenterId })
                .Select(g => new
                {
                    g.Key.AccountId,
                    g.Key.CostCenterId,
                    Debit = g.Sum(x => x.DebitAmount),
                    Kredit = g.Sum(x => x.CreditAmount)
                })
                .ToListAsync(ct);

            var unit = await _db.Set<MstCostCenter>()
                .AsNoTracking()
                .Where(x => x.LegalEntityId == legalEntityId)
                .Select(x => new UnitLaporan(x.Id, x.CostCenterCode, x.CostCenterName, x.IsActive && !x.IsDelete))
                .ToListAsync(ct);

            var akunAlokasi = await AccCostAllocationService.IdAkunAlokasiAsync(_db, legalEntityId, ct);

            return new DasarLaporanUnit
            {
                Periode = periode,
                NamaBadanHukum = await NamaBadanHukumAsync(legalEntityId, ct),
                Akun = akun,
                PetaAkun = akun.ToDictionary(x => x.Id),
                Jumlah = jumlah.Select(x => new JumlahAkunUnit(x.AccountId, x.CostCenterId, x.Debit, x.Kredit)).ToList(),
                Klasifikasi = await AccCostAllocationService.KlasifikasiAsync(_db, legalEntityId, ct),
                PetaPendapatan = await AccCostAllocationService.PetaEfektifAsync(_db, legalEntityId, ct),
                AkunAlokasi = akunAlokasi is { } a ? new HashSet<Guid> { a.Keluar, a.Masuk } : new HashSet<Guid>(),
                Unit = unit.ToDictionary(x => x.Id),
                Keadaan = await AccCostAllocationService.KeadaanAlokasiPeriodeAsync(_db, legalEntityId, periode, ct)
            };
        }

        private static IEnumerable<UraianBaris> UraikanBaris(DasarLaporanUnit dasar)
        {
            foreach (var j in dasar.Jumlah)
            {
                if (!dasar.PetaAkun.TryGetValue(j.AkunId, out var akun)) continue;

                var alokasi = dasar.AkunAlokasi.Contains(akun.Id);

                yield return new UraianBaris(TujuanBaris(dasar, akun, alokasi, j.UnitId), akun, alokasi, j.Debit, j.Kredit);
            }
        }

        private static Guid TujuanBaris(DasarLaporanUnit dasar, AkunLaporan akun, bool alokasi, Guid? idUnit)
        {
            if (alokasi || akun.AccountType != AccountType.Revenue) return idUnit ?? Guid.Empty;

            if (dasar.PetaPendapatan.TryGetValue(akun.Id, out var tujuanPeta)) return tujuanPeta;

            return idUnit.HasValue
                   && dasar.Klasifikasi.TryGetValue(idUnit.Value, out var klasifikasi)
                   && klasifikasi == CostCenterClassification.ProfitCenter
                ? idUnit.Value
                : Guid.Empty;
        }

        private static Dictionary<Guid, UnitIncomeStatementAmountsResponse> HitungRingkasanUnit(DasarLaporanUnit dasar)
        {
            var hasil = new Dictionary<Guid, UnitIncomeStatementAmountsResponse>();

            foreach (var u in UraikanBaris(dasar))
            {
                if (!hasil.TryGetValue(u.Baris, out var nilai))
                {
                    nilai = new UnitIncomeStatementAmountsResponse();
                    hasil[u.Baris] = nilai;
                }

                if (u.Alokasi) nilai.Allocation += u.Kredit - u.Debit;
                else if (u.Akun.AccountType == AccountType.Revenue) nilai.Revenue += u.Kredit - u.Debit;
                else nilai.DirectExpense += u.Debit - u.Kredit;
            }

            foreach (var nilai in hasil.Values)
            {
                nilai.ProfitBeforeAllocation = nilai.Revenue - nilai.DirectExpense;
                nilai.ProfitAfterAllocation = nilai.ProfitBeforeAllocation + nilai.Allocation;
            }

            return hasil;
        }

        private static UnitIncomeStatementRowResponse SusunBarisUnit(
            Guid idBaris,
            UnitIncomeStatementAmountsResponse nilai,
            DasarLaporanUnit dasar)
        {
            var baris = new UnitIncomeStatementRowResponse
            {
                Revenue = nilai.Revenue,
                DirectExpense = nilai.DirectExpense,
                ProfitBeforeAllocation = nilai.ProfitBeforeAllocation,
                Allocation = nilai.Allocation,
                ProfitAfterAllocation = nilai.ProfitAfterAllocation
            };

            if (idBaris == Guid.Empty)
            {
                baris.RowKey = KunciBarisBelumTeratribusi;
                baris.CostCenterName = NamaBarisBelumTeratribusi;
                baris.IsActive = true;
                baris.GroupKind = UnitIncomeStatementGroupKind.Unattributed;
            }
            else
            {
                var unit = dasar.Unit.GetValueOrDefault(idBaris);

                baris.RowKey = idBaris.ToString();
                baris.CostCenterId = idBaris;
                baris.CostCenterCode = unit?.Kode ?? idBaris.ToString();
                baris.CostCenterName = unit?.Nama ?? string.Empty;
                baris.IsActive = unit?.Aktif ?? false;
                baris.GroupKind = dasar.Klasifikasi.TryGetValue(idBaris, out var klasifikasi)
                    ? klasifikasi == CostCenterClassification.ProfitCenter
                        ? UnitIncomeStatementGroupKind.ProfitCenter
                        : UnitIncomeStatementGroupKind.SupportUnit
                    : UnitIncomeStatementGroupKind.Unclassified;
            }

            baris.GroupName = NamaKelompokUnit(baris.GroupKind);

            return baris;
        }

        private static UnitIncomeStatementDetailSectionResponse SusunBagianRincianUnit(
            (FinancialStatementSectionResponse Bagian, NilaiLaporan Total) bagian,
            IReadOnlySet<Guid> akunAlokasi)
        {
            return new UnitIncomeStatementDetailSectionResponse
            {
                AccountType = bagian.Bagian.AccountType,
                SectionName = bagian.Bagian.Title,
                Lines = bagian.Bagian.Rows
                    .Select(x => new UnitIncomeStatementDetailLineResponse
                    {
                        RowKind = x.RowKind,
                        AccountId = x.AccountId,
                        ParentAccountId = x.ParentAccountId,
                        AccountCode = x.AccountCode,
                        AccountName = x.AccountName,
                        AccountLevel = x.Depth,
                        IsActive = x.IsActive,
                        IsAllocationAccount = x.AccountId.HasValue && akunAlokasi.Contains(x.AccountId.Value),
                        BeforeAllocation = x.Amounts.Current,
                        AfterAllocation = x.Amounts.CurrentYearToDate ?? 0m
                    })
                    .ToList(),
                TotalBeforeAllocation = bagian.Total.Kini,
                TotalAfterAllocation = bagian.Total.KiniYtd ?? 0m
            };
        }

        private static List<string> SusunCatatanLaporanUnit(
            IReadOnlyList<UnitIncomeStatementGroupResponse> kelompok,
            AccCostAllocationService.KeadaanAlokasiPeriode keadaan)
        {
            var catatan = new List<string>();

            var belumTeratribusi = kelompok
                .Where(x => x.GroupKind == UnitIncomeStatementGroupKind.Unattributed)
                .Sum(x => x.Subtotal.Revenue);

            if (belumTeratribusi != 0m)
            {
                catatan.Add(
                    $"Pendapatan {AccCostAllocationService.FormatRupiah(belumTeratribusi)} belum teratribusi ke pusat laba. "
                    + "Petakan akun pendapatannya di Alokasi Biaya.");
            }

            var belumDiklasifikasi = kelompok
                .Where(x => x.GroupKind == UnitIncomeStatementGroupKind.Unclassified)
                .Sum(x => x.Rows.Count);

            if (belumDiklasifikasi > 0) catatan.Add($"{belumDiklasifikasi} unit belum diklasifikasi.");

            switch (keadaan.Keadaan)
            {
                case CostAllocationPeriodState.NotRun:
                case CostAllocationPeriodState.InProgress:
                    catatan.Add("Alokasi biaya periode ini belum disahkan — kolom Alokasi belum terisi.");
                    break;
                case CostAllocationPeriodState.Stale:
                    catatan.Add(
                        $"Alokasi biaya periode ini usang — beban unit penunjang berubah sesudah jurnal alokasi {keadaan.JournalNumber} disahkan. "
                        + "Lakukan Alokasi Ulang di Alokasi Biaya.");
                    break;
                case CostAllocationPeriodState.ReversalInProgress:
                    catatan.Add(
                        $"Jurnal alokasi {keadaan.JournalNumber} sedang dibalik — kolom Alokasi masih memuat jurnal itu sampai pembaliknya disahkan.");
                    break;
            }

            return catatan;
        }

        private static UnitIncomeStatementAmountsResponse Jumlahkan(IEnumerable<UnitIncomeStatementAmountsResponse> daftar)
        {
            var hasil = new UnitIncomeStatementAmountsResponse();

            foreach (var n in daftar)
            {
                hasil.Revenue += n.Revenue;
                hasil.DirectExpense += n.DirectExpense;
                hasil.ProfitBeforeAllocation += n.ProfitBeforeAllocation;
                hasil.Allocation += n.Allocation;
                hasil.ProfitAfterAllocation += n.ProfitAfterAllocation;
            }

            return hasil;
        }

        private static bool SemuaNol(UnitIncomeStatementAmountsResponse n)
            => n.Revenue == 0m
               && n.DirectExpense == 0m
               && n.ProfitBeforeAllocation == 0m
               && n.Allocation == 0m
               && n.ProfitAfterAllocation == 0m;

        private static string NamaKelompokUnit(UnitIncomeStatementGroupKind jenis) => jenis switch
        {
            UnitIncomeStatementGroupKind.ProfitCenter => "Pusat Laba",
            UnitIncomeStatementGroupKind.SupportUnit => "Unit Penunjang",
            UnitIncomeStatementGroupKind.Unclassified => "Belum Diklasifikasi",
            UnitIncomeStatementGroupKind.Unattributed => "Belum Teratribusi",
            _ => jenis.ToString()
        };
    }
}

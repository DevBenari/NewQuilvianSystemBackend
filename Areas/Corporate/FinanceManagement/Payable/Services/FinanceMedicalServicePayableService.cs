using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;

/// <summary>
/// Pembacaan utang jasa tenaga medis (BE-FIN-150, FIN-API-1.14, FR-FIN-286/287): daftar, detail beserta item, buku
/// mutasi dan pembayaran, serta ringkasan penyerahan Medical Fee yang menunggu diterima. Hanya membaca; tidak membuka
/// transaksi.
///
/// Privasi (keputusan pemilik 4 Desember 2026): nama penerima tersamar secara bawaan (contoh "B**** S*****"); nama utuh
/// hanya dikembalikan bila pemanggil berhak <c>FinanceMedicalServicePayable : ReadPayeeIdentity</c> — hak itu diperiksa
/// controller lewat layar Akses Role, bukan di sini. Nama penerima sengaja tidak dapat dicari.
///
/// Efisiensi untuk data besar:
/// <list type="bullet">
/// <item>Semua query <c>AsNoTracking</c> dan hanya memproyeksikan kolom yang dipakai respons (tanpa memuat entity utuh).</item>
/// <item>Urutan bawaan (RecognizedAt turun, Id turun) dan filter periode/penerima didukung index partial
/// <c>IX_FinMedicalServicePayable_RecognizedAt_Id</c>, <c>_PeriodCode_RecognizedAt</c>, <c>_PayeeReferenceId_RecognizedAt</c>
/// (dibuat migration BE-FIN-149).</item>
/// <item>Pencarian memakai <c>ILIKE</c> PostgreSQL dengan karakter wildcard di-escape, bukan <c>ToLower().Contains</c>.</item>
/// <item>Query halaman dilewati bila jumlah data nol atau halaman di luar jangkauan.</item>
/// <item>Nama penerima dimuat sekali per halaman (maks. 100 Id) lewat kunci ber-index, bukan per baris.</item>
/// </list>
/// </summary>
public sealed class FinanceMedicalServicePayableService
{
    private const int DefaultPageSize = 25;
    private const int MaxPageSize = 100;
    private const int MaxSearchLength = 100;
    private const string LikeEscape = "\\";
    private const string UnknownPayeeName = "-";

    private readonly ApplicationDbContext _dbContext;
    private readonly FinanceMedicalServicePayableIntakeOptions _intakeOptions;

    public FinanceMedicalServicePayableService(
        ApplicationDbContext dbContext,
        IOptions<FinanceMedicalServicePayableIntakeOptions> intakeOptions)
    {
        _dbContext = dbContext;
        _intakeOptions = intakeOptions.Value;
    }

    /// <summary>Kolom yang benar-benar dipakai respons; diproyeksikan langsung di SQL.</summary>
    private sealed record PayableRow(
        Guid Id,
        string PayableNumber,
        string PeriodCode,
        string PayeeType,
        Guid PayeeReferenceId,
        decimal OriginalAmount,
        decimal PaidAmount,
        decimal AdjustedAmount,
        decimal OutstandingAmount,
        string Status,
        DateTimeOffset RecognizedAt,
        Guid RowVersion,
        Guid SourceMedicalServiceFeeId);

    private static readonly Expression<Func<FinMedicalServicePayable, PayableRow>> ToRow = x => new PayableRow(
        x.Id, x.PayableNumber, x.PeriodCode, x.PayeeType, x.PayeeReferenceId,
        x.OriginalAmount, x.PaidAmount, x.AdjustedAmount, x.OutstandingAmount,
        x.Status, x.RecognizedAt, x.RowVersion, x.SourceMedicalServiceFeeId);

    /// <param name="includePayeeIdentity">True bila pemanggil berhak ReadPayeeIdentity; false → nama tersamar.</param>
    public async Task<PagedResult<MedicalServicePayableListItem>> GetPagedAsync(
        MedicalServicePayableQuery query, bool includePayeeIdentity, CancellationToken cancellationToken)
    {
        var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
        var pageSize = query.PageSize < 1 ? DefaultPageSize : Math.Min(query.PageSize, MaxPageSize);

        var q = _dbContext.FinMedicalServicePayables.AsNoTracking().Where(x => !x.IsDelete);

        if (!string.IsNullOrWhiteSpace(query.PeriodCode))
        {
            var periodCode = query.PeriodCode.Trim();
            q = q.Where(x => x.PeriodCode == periodCode);
        }

        if (query.PayeeReferenceId.HasValue && query.PayeeReferenceId.Value != Guid.Empty)
        {
            var payeeReferenceId = query.PayeeReferenceId.Value;
            q = q.Where(x => x.PayeeReferenceId == payeeReferenceId);
        }

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            var status = query.Status.Trim().ToUpperInvariant();
            q = q.Where(x => x.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = BuildContainsPattern(query.Search);
            q = q.Where(x => EF.Functions.ILike(x.PayableNumber, pattern, LikeEscape)
                || EF.Functions.ILike(x.PeriodCode, pattern, LikeEscape));
        }

        // BE-MDF-ADJ-001 (R-1): predikat yang sama dengan penilai selisih, diterjemahkan ke SQL.
        if (query.UnresolvedDifferenceOnly)
            q = MedicalServicePayableDifferenceReader.WhereUnresolved(_dbContext, q);

        var total = await q.CountAsync(cancellationToken);
        var result = new PagedResult<MedicalServicePayableListItem>
        {
            Items = [],
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize)
        };

        // Tanpa data atau halaman di luar jangkauan: query halaman tidak perlu dijalankan.
        if (total == 0 || (long)(pageNumber - 1) * pageSize >= total) return result;

        var rows = await q
            .OrderByDescending(x => x.RecognizedAt).ThenByDescending(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(ToRow)
            .ToListAsync(cancellationToken);

        var names = await LoadPayeeNamesAsync(rows, includePayeeIdentity, cancellationToken);
        var differences = await MedicalServicePayableDifferenceReader.ReadAsync(
            _dbContext, rows.Select(x => x.Id).ToList(), cancellationToken);
        result.Items = rows.Select(x =>
        {
            var item = FillListItem(new MedicalServicePayableListItem(), x, names, includePayeeIdentity);
            ApplyDifference(item, differences);
            return item;
        }).ToList();
        return result;
    }

    /// <param name="includePayeeIdentity">True bila pemanggil berhak ReadPayeeIdentity; false → nama tersamar.</param>
    public async Task<MedicalServicePayableDetail> GetByIdAsync(Guid id, bool includePayeeIdentity, CancellationToken cancellationToken)
    {
        var row = await _dbContext.FinMedicalServicePayables.AsNoTracking()
            .Where(x => x.Id == id && !x.IsDelete)
            .Select(ToRow)
            .SingleOrDefaultAsync(cancellationToken)
            ?? throw new KeyNotFoundException("Utang jasa medis tidak ditemukan.");

        var names = await LoadPayeeNamesAsync([row], includePayeeIdentity, cancellationToken);
        var detail = FillListItem(new MedicalServicePayableDetail(), row, names, includePayeeIdentity);
        detail.SourceMedicalServiceFeeId = row.SourceMedicalServiceFeeId;
        detail.SourceFee = await LoadSourceFeeAsync(row.SourceMedicalServiceFeeId, cancellationToken);
        ApplyDifference(detail, await MedicalServicePayableDifferenceReader.ReadAsync(_dbContext, [id], cancellationToken));

        // Ketiga bagian di bawah dibatasi satu utang dan memakai index FK masing-masing
        // (IX_FinMedicalServicePayableItem_PayableId, IX_FinMedicalServicePayableMovement_MedicalServicePayableId_OccurredAt,
        // IX_FinPaymentAllocation_MedicalServicePayableId); jumlah barisnya kecil per utang.
        detail.Items = await _dbContext.FinMedicalServicePayableItems.AsNoTracking()
            .Where(i => i.PayableId == id && !i.IsDelete)
            .OrderBy(i => i.CreateDateTime)
            .Select(i => new MedicalServicePayableItemResponse
            {
                Id = i.Id,
                SourceServiceFeeDetailId = i.SourceServiceFeeDetailId,
                Description = i.Description,
                Amount = i.Amount
            })
            .ToListAsync(cancellationToken);

        detail.Movements = await _dbContext.FinMedicalServicePayableMovements.AsNoTracking()
            .Where(m => m.MedicalServicePayableId == id && !m.IsDelete)
            .OrderBy(m => m.OccurredAt).ThenBy(m => m.CreateDateTime)
            .Select(m => new MedicalServicePayableMovementResponse
            {
                Id = m.Id,
                MovementType = m.MovementType,
                Amount = m.Amount,
                BalanceBefore = m.BalanceBefore,
                BalanceAfter = m.BalanceAfter,
                BusinessDate = m.BusinessDate,
                OccurredAt = m.OccurredAt,
                PaymentId = m.PaymentId,
                PaymentAllocationId = m.PaymentAllocationId,
                ReferenceNumber = m.ReferenceNumber,
                Notes = m.Notes
            })
            .ToListAsync(cancellationToken);

        detail.Payments = await _dbContext.FinPaymentAllocations.AsNoTracking()
            .Where(a => a.MedicalServicePayableId == id && !a.IsDelete && !a.Payment!.IsDelete)
            .OrderBy(a => a.CreateDateTime)
            .Select(a => new MedicalServicePayablePaymentResponse
            {
                PaymentId = a.PaymentId,
                PaymentAllocationId = a.Id,
                PaymentNumber = a.Payment!.PaymentNumber,
                PaymentStatus = a.Payment.Status,
                PaidAt = a.Payment.PaidAt,
                AllocatedAmount = a.Amount,
                IsReversal = a.IsReversal
            })
            .ToListAsync(cancellationToken);

        return detail;
    }

    /// <summary>
    /// AP-BE-03: jejak baca-saja ke hasil jasa asal utang. Tiga query kecil berbasis kunci (hasil jasa, penyerahan, klaim Payroll);
    /// tidak memuat identitas penerima. Null bila hasil jasa tidak ditemukan.
    /// </summary>
    private async Task<MedicalServicePayableSourceFeeResponse?> LoadSourceFeeAsync(Guid feeId, CancellationToken cancellationToken)
    {
        var fee = await _dbContext.MdfServiceFees.AsNoTracking()
            .Where(f => f.Id == feeId && !f.IsDelete)
            .Select(f => new { f.Id, f.FeeNumber, f.PeriodId, f.Status, f.FinalAmount, f.PaymentRoute })
            .SingleOrDefaultAsync(cancellationToken);
        if (fee is null) return null;

        var handoffStatus = await _dbContext.MdfFinanceHandoffs.AsNoTracking()
            .Where(h => h.ServiceFeeId == feeId && !h.IsDelete)
            .OrderByDescending(h => h.CreateDateTime)
            .Select(h => h.Status)
            .FirstOrDefaultAsync(cancellationToken);

        var hasPayrollClaim = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .AnyAsync(c => !c.IsDelete
                && c.SourceType == PayrollVariableInputSources.MedicalServiceFee
                && c.SourceId == feeId
                && c.InputStatus != "Cancelled" && c.InputStatus != "Rejected", cancellationToken);

        var routeConflict = fee.PaymentRoute is not null && fee.PaymentRoute != MdfPaymentRoutes.FinanceAp;
        return new MedicalServicePayableSourceFeeResponse
        {
            Id = fee.Id,
            FeeNumber = fee.FeeNumber,
            PeriodId = fee.PeriodId,
            Status = fee.Status,
            FinalAmount = fee.FinalAmount,
            PaymentRoute = fee.PaymentRoute,
            PaymentRouteLabel = fee.PaymentRoute is not null && MdfPaymentRoutes.Labels.TryGetValue(fee.PaymentRoute, out var label) ? label : null,
            HandoffStatus = handoffStatus,
            HasActivePayrollClaim = hasPayrollClaim,
            HasPathConflict = routeConflict || hasPayrollClaim
        };
    }

    /// <summary>Jumlah dan nilai penyerahan Medical Fee berstatus Created yang menunggu diterima Finance.</summary>
    public async Task<MedicalServicePayableIntakeStatusResponse> GetIntakeStatusAsync(CancellationToken cancellationToken)
    {
        // Memakai index (Status, CreateDateTime) milik Medical Fee; himpunan Created adalah antrean kerja yang kecil.
        var pending = _dbContext.MdfFinanceHandoffs.AsNoTracking()
            .Where(h => !h.IsDelete && h.Status == MdfFinanceHandoffStatuses.Created);

        var pendingCount = await pending.CountAsync(cancellationToken);
        var pendingAmount = pendingCount == 0 ? 0m : await pending.SumAsync(h => h.GrossAmount, cancellationToken);

        // MAX pada kolom ber-index (IX_FinMedicalServicePayable_RecognizedAt_Id, partial IsDelete = false).
        var lastRecognizedAt = await _dbContext.FinMedicalServicePayables.AsNoTracking()
            .Where(x => !x.IsDelete)
            .MaxAsync(x => (DateTimeOffset?)x.RecognizedAt, cancellationToken);

        // AP-BE-07: pemantauan antrean — umur tertua, penyerahan ditolak, bentrok jalur, selisih nilai belum selesai.
        var oldestPendingAt = pendingCount == 0
            ? (DateTime?)null
            : await pending.MinAsync(h => (DateTime?)h.CreateDateTime, cancellationToken);
        var failedCount = await _dbContext.MdfFinanceHandoffs.AsNoTracking()
            .CountAsync(h => !h.IsDelete && h.Status == MdfFinanceHandoffStatuses.Failed, cancellationToken);
        var routeConflictCount = pendingCount == 0
            ? 0
            : await pending.CountAsync(h => h.ServiceFee != null
                && h.ServiceFee.PaymentRoute != null
                && h.ServiceFee.PaymentRoute != MdfPaymentRoutes.FinanceAp, cancellationToken);
        var unresolvedDifferenceCount = await MedicalServicePayableDifferenceReader
            .WhereUnresolved(_dbContext, _dbContext.FinMedicalServicePayables.AsNoTracking().Where(x => !x.IsDelete))
            .CountAsync(cancellationToken);

        return new MedicalServicePayableIntakeStatusResponse
        {
            PendingCount = pendingCount,
            PendingAmount = pendingAmount,
            WorkerEnabled = _intakeOptions.Enabled,
            LastRunAt = lastRecognizedAt,
            FailedCount = failedCount,
            OldestPendingAt = oldestPendingAt,
            PendingRouteConflictCount = routeConflictCount,
            UnresolvedDifferenceCount = unresolvedDifferenceCount,
            ReadyToEnableWorker = routeConflictCount == 0
        };
    }

    /// <summary>
    /// Pola "mengandung" untuk ILIKE. Wildcard dari pengguna (<c>%</c>, <c>_</c>) dan karakter escape diperlakukan sebagai
    /// huruf biasa supaya pencarian "50%" tidak berubah menjadi pola yang memindai semua baris.
    /// </summary>
    private static string BuildContainsPattern(string search)
    {
        var trimmed = search.Trim();
        if (trimmed.Length > MaxSearchLength) trimmed = trimmed[..MaxSearchLength];
        var escaped = trimmed
            .Replace(LikeEscape, LikeEscape + LikeEscape)
            .Replace("%", LikeEscape + "%")
            .Replace("_", LikeEscape + "_");
        return $"%{escaped}%";
    }

    /// <summary>Menyalin hasil <see cref="MedicalServicePayableDifferenceReader"/> ke baris respons; tanpa entri = tidak berselisih.</summary>
    private static void ApplyDifference(
        MedicalServicePayableListItem target, IReadOnlyDictionary<Guid, MedicalServicePayableDifference> differences)
    {
        if (!differences.TryGetValue(target.Id, out var difference)) return;
        target.HasUnresolvedDifference = difference.HasUnresolvedDifference;
        target.DifferenceAmount = difference.DifferenceAmount;
        target.PendingAdjustmentCount = difference.PendingAdjustmentCount;
        target.UnresolvedReason = difference.Reason;
    }

    private static T FillListItem<T>(
        T target, PayableRow source, IReadOnlyDictionary<Guid, string> names, bool includePayeeIdentity)
        where T : MedicalServicePayableListItem
    {
        target.Id = source.Id;
        target.PayableNumber = source.PayableNumber;
        target.PeriodCode = source.PeriodCode;
        target.PayeeType = source.PayeeType;
        target.PayeeReferenceId = source.PayeeReferenceId;
        target.PayeeDisplayName = names.TryGetValue(source.Id, out var name) ? name : UnknownPayeeName;
        target.IsPayeeNameMasked = !includePayeeIdentity;
        target.OriginalAmount = source.OriginalAmount;
        target.PaidAmount = source.PaidAmount;
        target.AdjustedAmount = source.AdjustedAmount;
        target.OutstandingAmount = source.OutstandingAmount;
        target.Status = source.Status;
        target.RecognizedAt = source.RecognizedAt;
        target.RowVersion = source.RowVersion;
        return target;
    }

    /// <summary>
    /// Nama penerima per Id utang — utuh bila <paramref name="includePayeeIdentity"/>, selain itu tersamar. DOCTOR →
    /// MstDoctor.Id; jenis lain → MstWorkforceProfile.Id, dibaca dari MstEmployee lalu MstDoctor yang menunjuk profil yang
    /// sama (pola MedicalFeeHandoffService). Paling banyak tiga query per halaman, masing-masing berupa IN-list pada kunci
    /// ber-index; query dilewati bila daftar Id-nya kosong.
    /// </summary>
    private async Task<Dictionary<Guid, string>> LoadPayeeNamesAsync(
        IReadOnlyCollection<PayableRow> rows, bool includePayeeIdentity, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, string>(rows.Count);
        if (rows.Count == 0) return result;

        var doctorIds = rows.Where(r => r.PayeeType == FinMedicalServicePayeeTypes.Doctor)
            .Select(r => r.PayeeReferenceId).Distinct().ToList();
        var workforceIds = rows.Where(r => r.PayeeType != FinMedicalServicePayeeTypes.Doctor)
            .Select(r => r.PayeeReferenceId).Distinct().ToList();

        var doctorsById = doctorIds.Count == 0
            ? new Dictionary<Guid, string>()
            : (await _dbContext.MstDoctors.AsNoTracking()
                .Where(d => !d.IsDelete && doctorIds.Contains(d.Id))
                .Select(d => new { d.Id, d.FullName })
                .ToListAsync(cancellationToken))
                .ToDictionary(d => d.Id, d => d.FullName);

        var namesByWorkforce = new Dictionary<Guid, string>();
        if (workforceIds.Count > 0)
        {
            foreach (var employee in await _dbContext.MstEmployees.AsNoTracking()
                         .Where(e => !e.IsDelete && workforceIds.Contains(e.WorkforceProfileId))
                         .Select(e => new { e.WorkforceProfileId, e.FullName })
                         .ToListAsync(cancellationToken))
            {
                namesByWorkforce.TryAdd(employee.WorkforceProfileId, employee.FullName);
            }

            // Hanya profil yang tidak punya data pegawai yang dicari di data dokter.
            var missing = workforceIds.Where(id => !namesByWorkforce.ContainsKey(id)).ToList();
            if (missing.Count > 0)
            {
                foreach (var doctor in await _dbContext.MstDoctors.AsNoTracking()
                             .Where(d => !d.IsDelete && missing.Contains(d.WorkforceProfileId))
                             .Select(d => new { d.WorkforceProfileId, d.FullName })
                             .ToListAsync(cancellationToken))
                {
                    namesByWorkforce.TryAdd(doctor.WorkforceProfileId, doctor.FullName);
                }
            }
        }

        foreach (var row in rows)
        {
            string? name;
            if (row.PayeeType == FinMedicalServicePayeeTypes.Doctor)
                doctorsById.TryGetValue(row.PayeeReferenceId, out name);
            else
                namesByWorkforce.TryGetValue(row.PayeeReferenceId, out name);

            var display = includePayeeIdentity ? name?.Trim() : PatientNameMasker.Mask(name);
            result[row.Id] = string.IsNullOrEmpty(display) ? UnknownPayeeName : display;
        }

        return result;
    }
}

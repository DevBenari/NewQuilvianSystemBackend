using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Menerjemahkan Tarif Tunjangan Jabatan/Profesi menjadi tunjangan per pegawai untuk satu rentang tanggal. Hasilnya objek
/// <see cref="PrlWorkforceAllowance"/> di memori (tidak pernah disimpan) dengan Id = Id tarif, sehingga mesin hitung memprosesnya
/// persis seperti tunjangan pegawai: prorata, pagar ganda terhadap Struktur Gaji, pajak, dan dasar upah BPJS sama.
///
/// Sumber jabatan: <see cref="PayrollPositionResolver"/> (penugasan yang sah per tanggal; konflik data HRD tidak dibayar dan
/// dilaporkan sebagai penahan). Sumber profesi: Master Pegawai, lalu Master Dokter.
/// </summary>
internal static class PayrollAllowanceRateProjector
{
    private sealed record Window(Guid TargetId, DateTime Start, DateTime End);

    /// <summary>
    /// False selama tabel tarif belum ada di database (migration belum diterapkan), supaya Payroll Run tetap berjalan seperti
    /// sebelumnya. Diperiksa lewat katalog agar tidak ada perintah yang gagal di dalam transaksi hitung.
    /// </summary>
    private static async Task<bool> IsTableAvailableAsync(ApplicationDbContext dbContext, CancellationToken cancellationToken)
    {
        if (!dbContext.Database.IsRelational()) return true;
        return await dbContext.Database
            .SqlQueryRaw<bool>("SELECT to_regclass('public.\"PrlAllowanceTargetRate\"') IS NOT NULL AS \"Value\"")
            .SingleAsync(cancellationToken);
    }

    public static async Task<Dictionary<Guid, List<PrlWorkforceAllowance>>> ProjectAsync(
        ApplicationDbContext dbContext, IReadOnlyCollection<Guid> workforceIds, DateTime from, DateTime to,
        CancellationToken cancellationToken, IDictionary<Guid, string>? positionConflicts = null)
    {
        var result = new Dictionary<Guid, List<PrlWorkforceAllowance>>();
        if (workforceIds.Count == 0 || !await IsTableAvailableAsync(dbContext, cancellationToken)) return result;

        var rates = await dbContext.PrlAllowanceTargetRates.AsNoTracking()
            .Include(x => x.AllowanceType)
            .Where(x => !x.IsDelete && x.IsActive && x.EffectiveStartDate <= to)
            .ToListAsync(cancellationToken);
        if (rates.Count == 0) return result;

        // Tarif dengan tanggal mulai lebih baru menggantikan yang lama untuk jenis tunjangan dan sasaran yang sama.
        var spans = new List<(PrlAllowanceTargetRate Rate, DateTime Start, DateTime End)>();
        foreach (var group in rates.GroupBy(x => (x.AllowanceTypeId, x.TargetType, TargetId: x.PositionId ?? x.ProfessionId)))
        {
            var ordered = group.OrderBy(x => x.EffectiveStartDate).ThenBy(x => x.Id).ToList();
            for (var i = 0; i < ordered.Count; i++)
            {
                var end = ordered[i].EffectiveEndDate ?? DateTime.MaxValue.Date;
                if (i + 1 < ordered.Count)
                {
                    var replacedFrom = ordered[i + 1].EffectiveStartDate.Date;
                    if (replacedFrom.AddDays(-1) < end) end = replacedFrom.AddDays(-1);
                }
                if (end >= from.Date) spans.Add((ordered[i], ordered[i].EffectiveStartDate.Date, end.Date));
            }
        }
        if (spans.Count == 0) return result;

        var positions = spans.Any(x => x.Rate.TargetType == AllowanceRateTargetTypes.Position)
            ? await PayrollPositionResolver.LoadAsync(dbContext, workforceIds, from, to, cancellationToken)
            : new Dictionary<Guid, PayrollPositionResolver.Timeline>();
        var professions = spans.Any(x => x.Rate.TargetType == AllowanceRateTargetTypes.Profession)
            ? await LoadProfessionsAsync(dbContext, workforceIds, cancellationToken)
            : new Dictionary<Guid, Guid>();

        foreach (var workforceId in workforceIds)
        {
            var targets = new List<(string TargetType, Window Window)>();
            if (positions.TryGetValue(workforceId, out var timeline))
            {
                targets.AddRange(timeline.Windows.Select(x =>
                    (AllowanceRateTargetTypes.Position, new Window(x.PositionId, x.Start, x.End))));

                // Konflik hanya menahan bila salah satu jabatan yang bertabrakan punya tarif pada tanggal itu.
                var conflict = timeline.Conflicts.FirstOrDefault(c => spans.Any(s =>
                    s.Rate.TargetType == AllowanceRateTargetTypes.Position && s.Rate.PositionId.HasValue
                    && c.PositionIds.Contains(s.Rate.PositionId.Value) && s.Start <= c.End && s.End >= c.Start));
                if (conflict is not null && positionConflicts is not null)
                    positionConflicts[workforceId] =
                        $"Ada lebih dari satu penugasan jabatan utama yang berlaku pada {conflict.Start:dd/MM/yyyy}-{conflict.End:dd/MM/yyyy}; "
                        + "tunjangan jabatan tidak dihitung untuk tanggal itu. Perbaiki data penugasan di HRD, lalu hitung ulang.";
            }
            if (professions.TryGetValue(workforceId, out var professionId))
                targets.Add((AllowanceRateTargetTypes.Profession, new Window(professionId, from.Date, to.Date)));
            if (targets.Count == 0) continue;

            var pieces = new List<(PrlAllowanceTargetRate Rate, DateTime Start, DateTime End)>();
            foreach (var (targetType, window) in targets)
            {
                foreach (var span in spans)
                {
                    if (span.Rate.TargetType != targetType || (span.Rate.PositionId ?? span.Rate.ProfessionId) != window.TargetId) continue;
                    var start = Max(window.Start, span.Start, from.Date);
                    var end = Min(window.End, span.End, to.Date);
                    if (end >= start) pieces.Add((span.Rate, start, end));
                }
            }
            if (pieces.Count == 0) continue;

            var allowances = new List<PrlWorkforceAllowance>();
            foreach (var group in pieces.GroupBy(x => x.Rate.Id))
            {
                // Rentang yang menyambung digabung; rentang terpisah dari tarif yang sama diberi Id turunan agar barisnya tidak tertimpa.
                var merged = new List<(PrlAllowanceTargetRate Rate, DateTime Start, DateTime End)>();
                foreach (var piece in group.OrderBy(x => x.Start))
                {
                    if (merged.Count > 0 && piece.Start <= merged[^1].End.AddDays(1))
                        merged[^1] = (piece.Rate, merged[^1].Start, piece.End > merged[^1].End ? piece.End : merged[^1].End);
                    else
                        merged.Add(piece);
                }

                for (var i = 0; i < merged.Count; i++)
                    allowances.Add(ToAllowance(workforceId, merged[i].Rate, merged[i].Start, merged[i].End, i));
            }
            result[workforceId] = allowances;
        }

        return result;
    }

    /// <summary>
    /// Menambahkan tunjangan hasil tarif ke daftar tunjangan pegawai. Penetapan khusus pegawai untuk jenis yang sama pada rentang yang
    /// beririsan didahulukan: tarifnya tidak ikut dibayar.
    /// </summary>
    public static void Merge(
        Dictionary<Guid, List<PrlWorkforceAllowance>> target, Dictionary<Guid, List<PrlWorkforceAllowance>> projected)
    {
        foreach (var (workforceId, items) in projected)
        {
            if (!target.TryGetValue(workforceId, out var current)) target[workforceId] = current = new List<PrlWorkforceAllowance>();
            var explicitItems = current.ToList();
            current.AddRange(items.Where(item => !explicitItems.Any(x => Overlaps(x, item))));
        }
    }

    public static bool Overlaps(PrlWorkforceAllowance explicitItem, PrlWorkforceAllowance projected) =>
        explicitItem.AllowanceTypeId == projected.AllowanceTypeId
        && explicitItem.EffectiveStartDate.Date <= (projected.EffectiveEndDate?.Date ?? DateTime.MaxValue.Date)
        && (explicitItem.EffectiveEndDate == null || explicitItem.EffectiveEndDate.Value.Date >= projected.EffectiveStartDate.Date);

    private static PrlWorkforceAllowance ToAllowance(
        Guid workforceId, PrlAllowanceTargetRate rate, DateTime start, DateTime end, int occurrence)
    {
        var type = rate.AllowanceType;
        return new PrlWorkforceAllowance
        {
            Id = occurrence == 0 ? rate.Id : Derive(rate.Id, occurrence),
            WorkforceProfileId = workforceId,
            AllowanceTypeId = rate.AllowanceTypeId,
            AllowanceType = type,
            PayrollComponentId = type?.PayrollComponentId,
            AssignmentSource = WorkforceAllowanceAssignmentSources.Direct,
            CalculationMethod = SalaryStructureAllowanceCalculationMethods.FixedAmount,
            Amount = rate.Amount,
            CurrencyCode = rate.CurrencyCode,
            IsTaxable = type?.IsTaxable ?? true,
            IsProrated = type?.IsProrated ?? true,
            MaximumAmount = type?.MaximumAmount,
            EffectiveStartDate = PayrollDateNormalizer.ToUtcDate(start),
            EffectiveEndDate = PayrollDateNormalizer.ToUtcDate(end),
            AllowanceStatus = WorkforceAllowanceStatuses.Approved,
            IsActive = true
        };
    }

    private static Guid Derive(Guid id, int occurrence)
    {
        var bytes = id.ToByteArray();
        bytes[15] ^= (byte)occurrence;
        return new Guid(bytes);
    }

    private static DateTime Max(DateTime a, DateTime b, DateTime c)
    {
        var x = a > b ? a : b;
        return x > c ? x : c;
    }

    private static DateTime Min(DateTime a, DateTime b, DateTime c)
    {
        var x = a < b ? a : b;
        return x < c ? x : c;
    }

    private static async Task<Dictionary<Guid, Guid>> LoadProfessionsAsync(
        ApplicationDbContext dbContext, IReadOnlyCollection<Guid> workforceIds, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, Guid>();
        var employees = await dbContext.MstEmployees.AsNoTracking()
            .Where(x => !x.IsDelete && x.ProfessionId != null && workforceIds.Contains(x.WorkforceProfileId))
            .Select(x => new { x.WorkforceProfileId, ProfessionId = x.ProfessionId!.Value })
            .ToListAsync(cancellationToken);
        foreach (var item in employees) result[item.WorkforceProfileId] = item.ProfessionId;

        var doctors = await dbContext.MstDoctors.AsNoTracking()
            .Where(x => !x.IsDelete && workforceIds.Contains(x.WorkforceProfileId))
            .Select(x => new { x.WorkforceProfileId, x.ProfessionId })
            .ToListAsync(cancellationToken);
        foreach (var item in doctors)
            if (item.ProfessionId != Guid.Empty) result.TryAdd(item.WorkforceProfileId, item.ProfessionId);

        return result;
    }
}

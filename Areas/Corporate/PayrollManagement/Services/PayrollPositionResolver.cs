using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Jabatan pegawai yang sah per tanggal (keputusan pemilik 16 Desember 2026). Urutan: penugasan jabatan utama
/// (WfpPositionAssignment), lalu penugasan organisasi utama (WfpOrganizationAssignment) untuk hari yang tidak punya penugasan
/// jabatan. Penugasan Pelaksana Tugas (Acting) dan Sementara (Temporary) bukan jabatan definitif. Bila pada satu hari ada dua
/// jabatan utama berbeda yang sama-sama berlaku, hari itu adalah konflik data HRD: tidak ada yang dipilih.
///
/// Approval tidak disyaratkan: penempatan dari SK Kepegawaian baru terbentuk setelah SK disetujui, sedangkan input manual HRD tidak
/// memiliki langkah persetujuan.
/// </summary>
internal static class PayrollPositionResolver
{
    private const string Acting = "Acting";
    private const string Temporary = "Temporary";

    public sealed record Row(Guid WorkforceProfileId, Guid PositionId, DateTime Start, DateTime? End);

    public sealed record Window(Guid PositionId, DateTime Start, DateTime End);

    public sealed record Conflict(DateTime Start, DateTime End, IReadOnlyList<Guid> PositionIds);

    public sealed record Timeline(IReadOnlyList<Window> Windows, IReadOnlyList<Conflict> Conflicts);

    public static async Task<Dictionary<Guid, Timeline>> LoadAsync(
        ApplicationDbContext dbContext, IReadOnlyCollection<Guid> workforceIds, DateTime from, DateTime to,
        CancellationToken cancellationToken)
    {
        if (workforceIds.Count == 0) return new();

        // Baris lama yang ditutup SK Kepegawaian ditandai tidak aktif tetapi punya tanggal akhir: tetap sah untuk hari-hari sebelumnya.
        var positionRows = await dbContext.WfpPositionAssignments.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsPrimary && !x.IsActing
                && x.AssignmentType != Acting && x.AssignmentType != Temporary
                && (x.IsActive || x.EffectiveEndDate != null)
                && workforceIds.Contains(x.WorkforceProfileId)
                && x.EffectiveStartDate <= to && (x.EffectiveEndDate == null || x.EffectiveEndDate >= from))
            .Select(x => new Row(x.WorkforceProfileId, x.PositionId, x.EffectiveStartDate, x.EffectiveEndDate))
            .ToListAsync(cancellationToken);
        var organizationRows = await dbContext.WfpOrganizationAssignments.AsNoTracking()
            .Where(x => !x.IsDelete && x.IsPrimary
                && x.AssignmentType != Acting && x.AssignmentType != Temporary
                && (x.IsActive || x.EffectiveEndDate != null)
                && workforceIds.Contains(x.WorkforceProfileId)
                && x.EffectiveStartDate <= to && (x.EffectiveEndDate == null || x.EffectiveEndDate >= from))
            .Select(x => new Row(x.WorkforceProfileId, x.PositionId, x.EffectiveStartDate, x.EffectiveEndDate))
            .ToListAsync(cancellationToken);

        var byPosition = positionRows.ToLookup(x => x.WorkforceProfileId);
        var byOrganization = organizationRows.ToLookup(x => x.WorkforceProfileId);

        var result = new Dictionary<Guid, Timeline>();
        foreach (var workforceId in workforceIds)
        {
            var timeline = Build(byPosition[workforceId].ToList(), byOrganization[workforceId].ToList(), from, to);
            if (timeline.Windows.Count > 0 || timeline.Conflicts.Count > 0) result[workforceId] = timeline;
        }
        return result;
    }

    /// <summary>Memotong rentang pada setiap awal dan akhir penugasan, lalu menilai jabatan tiap potongan.</summary>
    private static Timeline Build(List<Row> position, List<Row> organization, DateTime from, DateTime to)
    {
        var first = from.Date;
        var afterLast = to.Date.AddDays(1);
        var cuts = new SortedSet<DateTime> { first, afterLast };
        foreach (var row in position.Concat(organization))
        {
            if (row.Start.Date > first && row.Start.Date < afterLast) cuts.Add(row.Start.Date);
            if (row.End.HasValue && row.End.Value.Date >= first && row.End.Value.Date < to.Date) cuts.Add(row.End.Value.Date.AddDays(1));
        }

        var windows = new List<Window>();
        var conflicts = new List<Conflict>();
        var points = cuts.ToList();
        for (var i = 0; i + 1 < points.Count; i++)
        {
            var start = points[i];
            var end = points[i + 1].AddDays(-1);
            var positions = Covering(position, start);
            if (positions.Count == 0) positions = Covering(organization, start);

            if (positions.Count == 1)
            {
                if (windows.Count > 0 && windows[^1].PositionId == positions[0] && windows[^1].End.AddDays(1) == start)
                    windows[^1] = windows[^1] with { End = end };
                else
                    windows.Add(new Window(positions[0], start, end));
            }
            else if (positions.Count > 1)
            {
                if (conflicts.Count > 0 && conflicts[^1].End.AddDays(1) == start && conflicts[^1].PositionIds.SequenceEqual(positions))
                    conflicts[^1] = conflicts[^1] with { End = end };
                else
                    conflicts.Add(new Conflict(start, end, positions));
            }
        }

        return new Timeline(windows, conflicts);
    }

    private static List<Guid> Covering(List<Row> rows, DateTime day) =>
        rows.Where(x => x.PositionId != Guid.Empty && x.Start.Date <= day && (x.End == null || x.End.Value.Date >= day))
            .Select(x => x.PositionId)
            .Distinct()
            .OrderBy(x => x)
            .ToList();
}

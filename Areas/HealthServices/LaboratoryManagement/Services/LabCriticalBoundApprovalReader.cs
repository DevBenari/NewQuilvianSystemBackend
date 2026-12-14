using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Membaca keadaan persetujuan batas kritis PK dari riwayat bertanggal berlaku
    /// (<c>LAB-DEC-334</c>, <c>LAB-DEC-335</c>; <c>BE-LAB-114</c>).
    ///
    /// <b>Sumber kebenarannya riwayat, bukan kolom batas.</b> Kolom <c>CriticalLow</c>,
    /// <c>CriticalHigh</c>, dan penanda <c>IsCritical</c> pilihan hanya nilai tampilan: nilai
    /// yang diisi saat batas dibuat sebelum <c>S5</c> ada di kolom tanpa pernah disetujui, dan
    /// nilai yang disetujui untuk tanggal mendatang ada di riwayat sebelum kolomnya disalin.
    /// Satu ruas dianggap <i>disetujui</i> hanya bila ada baris riwayat ruas itu yang
    /// <c>ApprovedByUserId</c>-nya terisi dan waktu berlakunya sudah lewat.
    ///
    /// Waktu berlaku = <c>EffectiveAt</c>; baris lama yang kolom itu kosong memakai
    /// <c>OccurredAt</c> (persetujuan sebelum <c>S5</c> berlaku seketika — 37.6). Migration
    /// <c>AddLabCriticalEventReporting</c> sudah mengisi <c>EffectiveAt</c> baris lama; cadangan
    /// <c>OccurredAt</c> hanya penjaga bila ada baris yang terlewat.
    ///
    /// Dipakai bersama oleh rincian batas nilai, daftar <i>belum disetujui</i>, dan persetujuan
    /// pengajuan, supaya ketiganya tidak pernah berbeda pendapat tentang apa arti "disetujui".
    /// </summary>
    public static class LabCriticalBoundApprovalReader
    {
        /// <summary>Nama ruas riwayat batas kritis bawah.</summary>
        public const string FieldCriticalLow = nameof(LabValueBound.CriticalLow);

        /// <summary>Nama ruas riwayat batas kritis atas.</summary>
        public const string FieldCriticalHigh = nameof(LabValueBound.CriticalHigh);

        /// <summary>
        /// Nama ruas riwayat daftar pilihan kritis. Isinya kode pilihan dipisah koma; kosong
        /// berarti tidak ada pilihan yang kritis.
        /// </summary>
        public const string FieldCriticalOptions = "CriticalOptions";

        private static readonly string[] CriticalFields = [FieldCriticalLow, FieldCriticalHigh, FieldCriticalOptions];

        /// <summary>Baris riwayat disetujui terakhir yang berlaku untuk satu ruas.</summary>
        public sealed record ApprovedField(Guid ValueBoundId, string Field, string? Value, DateTime EffectiveAt);

        /// <summary>Hasil penilaian keadaan persetujuan satu batas nilai.</summary>
        public sealed class Snapshot
        {
            public LabCriticalApprovalState State { get; init; }

            /// <summary>Waktu berlaku persetujuan terbaru yang sedang dipakai; kosong bila belum ada.</summary>
            public DateTime? EffectiveAt { get; init; }

            /// <summary>Ruas yang punya nilai tersimpan tetapi belum pernah disetujui.</summary>
            public List<string> UnapprovedFields { get; init; } = new();

            /// <summary>Perubahan disetujui yang baru berlaku kelak; yang paling dekat.</summary>
            public LabValueBoundChangeRequest? ScheduledRequest { get; init; }
        }

        /// <summary>
        /// Persetujuan terakhir yang berlaku pada <paramref name="at"/> per (batas nilai, ruas).
        /// Bila dua baris berlaku pada saat yang sama, yang dicatat belakangan menang.
        /// </summary>
        public static async Task<Dictionary<(Guid ValueBoundId, string Field), ApprovedField>> LoadInForceAsync(
            ApplicationDbContext dbContext,
            IReadOnlyCollection<Guid> valueBoundIds,
            DateTime at,
            CancellationToken cancellationToken)
        {
            if (valueBoundIds.Count == 0) return new();

            var ids = valueBoundIds.ToList();

            var baris = await dbContext.LabValueBoundHistories
                .AsNoTracking()
                .Where(x =>
                    !x.IsDelete &&
                    ids.Contains(x.ValueBoundId) &&
                    x.ApprovedByUserId != null &&
                    CriticalFields.Contains(x.ChangedField) &&
                    (x.EffectiveAt ?? x.OccurredAt) <= at)
                .Select(x => new
                {
                    x.ValueBoundId,
                    x.ChangedField,
                    x.NewValue,
                    Berlaku = x.EffectiveAt ?? x.OccurredAt,
                    x.OccurredAt
                })
                .ToListAsync(cancellationToken);

            return baris
                .GroupBy(x => (x.ValueBoundId, x.ChangedField))
                .ToDictionary(
                    g => g.Key,
                    g =>
                    {
                        var terakhir = g
                            .OrderByDescending(x => x.Berlaku)
                            .ThenByDescending(x => x.OccurredAt)
                            .First();

                        return new ApprovedField(terakhir.ValueBoundId, terakhir.ChangedField, terakhir.NewValue, terakhir.Berlaku);
                    });
        }

        /// <summary>
        /// Pengajuan yang sudah disetujui tetapi baru berlaku sesudah <paramref name="at"/>, satu
        /// per batas nilai — yang paling dekat. Pengajuan yang disetujui sebelum <c>S5</c> tidak
        /// punya <c>EffectiveFrom</c> dan karena itu tidak pernah terhitung terjadwal.
        /// </summary>
        public static async Task<Dictionary<Guid, LabValueBoundChangeRequest>> LoadScheduledAsync(
            ApplicationDbContext dbContext,
            IReadOnlyCollection<Guid> valueBoundIds,
            DateTime at,
            CancellationToken cancellationToken)
        {
            if (valueBoundIds.Count == 0) return new();

            var ids = valueBoundIds.ToList();

            var baris = await dbContext.LabValueBoundChangeRequests
                .AsNoTracking()
                .Where(x =>
                    !x.IsDelete &&
                    ids.Contains(x.ValueBoundId) &&
                    x.RequestStatus == LabBoundChangeStatus.Approved &&
                    x.AppliedAt == null &&
                    x.EffectiveFrom != null &&
                    x.EffectiveFrom > at)
                .ToListAsync(cancellationToken);

            return baris
                .GroupBy(x => x.ValueBoundId)
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.EffectiveFrom).First());
        }

        /// <summary>
        /// Menilai satu batas nilai. Urutan keadaan: <c>Scheduled</c> bila ada perubahan disetujui
        /// yang menunggu tanggal berlakunya; lalu <c>Unapproved</c> bila ada nilai tersimpan tanpa
        /// persetujuan; lalu <c>Approved</c> bila ada nilai kritis disetujui yang berlaku; selain
        /// itu <c>None</c>.
        ///
        /// <c>Scheduled</c> didahulukan karena rincian membawa isi perubahan terjadwalnya
        /// (<c>scheduledChange</c>); ruas yang masih belum disetujui tetap terbaca lewat
        /// <see cref="Snapshot.UnapprovedFields"/> dan daftar <i>belum disetujui</i>.
        /// </summary>
        public static Snapshot Evaluate(
            LabValueBound bound,
            IReadOnlyDictionary<(Guid ValueBoundId, string Field), ApprovedField> inForce,
            LabValueBoundChangeRequest? scheduled)
        {
            var ada = new Dictionary<string, bool>
            {
                [FieldCriticalLow] = bound.CriticalLow.HasValue,
                [FieldCriticalHigh] = bound.CriticalHigh.HasValue,
                [FieldCriticalOptions] = bound.Options.Any(x => !x.IsDelete && x.IsCritical)
            };

            var belumDisetujui = new List<string>();
            var adaDisetujui = false;
            DateTime? berlaku = null;

            foreach (var ruas in CriticalFields)
            {
                inForce.TryGetValue((bound.Id, ruas), out var disetujui);

                if (disetujui == null)
                {
                    if (ada[ruas]) belumDisetujui.Add(ruas);
                    continue;
                }

                if (string.IsNullOrWhiteSpace(disetujui.Value)) continue;

                adaDisetujui = true;

                if (berlaku == null || disetujui.EffectiveAt > berlaku) berlaku = disetujui.EffectiveAt;
            }

            var keadaan = scheduled != null
                ? LabCriticalApprovalState.Scheduled
                : belumDisetujui.Count > 0
                    ? LabCriticalApprovalState.Unapproved
                    : adaDisetujui
                        ? LabCriticalApprovalState.Approved
                        : LabCriticalApprovalState.None;

            return new Snapshot
            {
                State = keadaan,
                EffectiveAt = berlaku,
                UnapprovedFields = belumDisetujui,
                ScheduledRequest = scheduled
            };
        }

        /// <summary>Kode pilihan kritis dari isi ruas riwayat <c>CriticalOptions</c>.</summary>
        public static HashSet<string> ParseOptionCodes(string? value) =>
            string.IsNullOrWhiteSpace(value)
                ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                : value
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }
}

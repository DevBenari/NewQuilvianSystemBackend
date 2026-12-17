using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers;
using QuilvianSystemBackend.Repositories;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Aturan bersama keempat sasaran pengajuan nilai keselamatan — batas kritis PK, setelan batas
    /// waktu pelaporan kritis, aturan kritis Mikrobiologi, dan kondisi kritis PA
    /// (<c>LAB-DEC-327</c>, <c>LAB-DEC-335</c>, <c>INV-99</c>; arsitektur 37.4).
    ///
    /// Ketiga aturan di sini sengaja satu tempat. Bila satu sasaran menghitung waktu berlaku
    /// berbeda dari sasaran lain, "berlaku mulai Senin" akan berarti dua hal di satu laboratorium.
    /// </summary>
    public static class LabSafetyProposalRules
    {
        /// <summary>Kelonggaran <c>VAL-190</c> untuk jam peramban yang sedikit tertinggal.</summary>
        public static readonly TimeSpan EffectiveFromTolerance = TimeSpan.FromMinutes(1);

        /// <summary>
        /// <c>VAL-190</c>: menormalkan <i>berlaku mulai</i> ke UTC (tanpa zona waktu = WIB) dan
        /// menolak yang lebih awal dari <paramref name="now"/> − 1 menit. Kosong tetap kosong —
        /// artinya berlaku saat disetujui.
        /// </summary>
        public static DateTime? NormalizeEffectiveFrom(DateTime? requested, DateTime now)
        {
            if (!requested.HasValue) return null;

            var effectiveFrom = AppDateTimeHelper.ToUtc(requested.Value);

            // Berlaku mulai boleh ke depan, tidak boleh mundur: nilai keselamatan yang "berlaku
            // sejak kemarin" akan membuat kejadian dan hasil kemarin seolah dinilai dengan nilai
            // yang belum pernah disetujui saat itu.
            if (effectiveFrom < now - EffectiveFromTolerance)
                throw new LabCriticalBoundValidationException(
                    "Tanggal mulai berlaku tidak boleh sebelum saat ini.");

            return effectiveFrom;
        }

        /// <summary>
        /// <c>VAL-33</c>: pengusul tidak boleh memutuskan pengajuannya sendiri. Ditegakkan di kode
        /// karena sistem izin tidak pernah membandingkan pelaku sebelumnya (<c>CAP-16</c>).
        /// </summary>
        public static void EnsureNotProposer(Guid proposedByUserId, Guid actorUserId)
        {
            if (proposedByUserId == actorUserId)
                throw new LabCriticalBoundForbiddenException(
                    "Pengaju tidak boleh menyetujui pengajuannya sendiri.");
        }

        /// <summary>
        /// Waktu berlaku = yang lebih akhir antara <i>berlaku mulai</i> dan saat keputusan.
        /// Berlaku mulai yang sudah lewat ketika akhirnya disetujui tidak berlaku surut.
        /// </summary>
        public static DateTime EffectiveAt(DateTime? effectiveFrom, DateTime decidedAt) =>
            effectiveFrom.HasValue && effectiveFrom.Value > decidedAt
                ? effectiveFrom.Value
                : decidedAt;

        /// <summary>
        /// Baris berversi <b>berlaku pada <paramref name="t"/></b> (37.6): disetujui, bukan
        /// pensiun, waktu berlakunya ≤ <paramref name="t"/>, dan belum berakhir.
        /// </summary>
        public static bool IsInForce(
            LabBoundChangeStatus status,
            LabSafetyChangeKind kind,
            DateTime? effectiveFrom,
            DateTime? decidedAt,
            DateTime? effectiveUntil,
            DateTime t)
        {
            if (status != LabBoundChangeStatus.Approved || kind == LabSafetyChangeKind.Retire || !decidedAt.HasValue)
                return false;

            return EffectiveAt(effectiveFrom, decidedAt.Value) <= t &&
                   (!effectiveUntil.HasValue || effectiveUntil.Value > t);
        }

        /// <summary>
        /// Disetujui, saat berlakunya belum tiba, dan belum dibatalkan keputusan yang lebih baru
        /// (berakhir sebelum sempat mulai).
        /// </summary>
        public static bool IsScheduled(
            LabBoundChangeStatus status,
            DateTime? effectiveFrom,
            DateTime? decidedAt,
            DateTime? effectiveUntil,
            DateTime t)
        {
            if (status != LabBoundChangeStatus.Approved || !decidedAt.HasValue)
                return false;

            var effectiveAt = EffectiveAt(effectiveFrom, decidedAt.Value);

            return effectiveAt > t && (!effectiveUntil.HasValue || effectiveUntil.Value > effectiveAt);
        }

        /// <summary><c>VAL-31</c>: alasan pengajuan wajib, maks 500 karakter.</summary>
        public static string RequireReason(string? reason, string targetName)
        {
            var trimmed = reason?.Trim();

            if (string.IsNullOrEmpty(trimmed))
                throw new LabCriticalBoundValidationException($"Jelaskan alasan perubahan {targetName} ini.");

            if (trimmed.Length > MaxTextLength)
                throw new LabCriticalBoundValidationException("Alasan pengajuan paling banyak 500 karakter.");

            return trimmed;
        }

        /// <summary>Catatan keputusan opsional, maks 500 karakter.</summary>
        public static string? NormalizeDecisionNote(string? note)
        {
            if (string.IsNullOrWhiteSpace(note)) return null;

            var trimmed = note.Trim();

            if (trimmed.Length > MaxTextLength)
                throw new LabCriticalBoundValidationException("Catatan keputusan paling banyak 500 karakter.");

            return trimmed;
        }

        /// <summary>
        /// Pelaku yang dikenali, atau <c>403</c>. Tanpa identitas, pembanding "pengusul versus
        /// pemutus" kehilangan artinya.
        /// </summary>
        public static Guid RequireActor(IHttpContextAccessor httpContextAccessor)
        {
            var user = httpContextAccessor.HttpContext?.User;
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier) ??
                        user?.FindFirstValue("user_id");

            if (!Guid.TryParse(value, out var userId) || userId == Guid.Empty)
                throw new LabCriticalBoundForbiddenException(
                    "Identitas pengguna tidak dikenali, sehingga tindakan ini tidak dapat dipertanggungjawabkan.");

            return userId;
        }

        /// <summary>Nama tampil pengusul dan pemutus, satu kueri untuk seluruh baris.</summary>
        public static async Task<Dictionary<Guid, string>> LoadUserNamesAsync(
            ApplicationDbContext dbContext,
            IEnumerable<Guid?> userIds,
            CancellationToken cancellationToken)
        {
            var ids = userIds.Where(x => x.HasValue && x.Value != Guid.Empty).Select(x => x!.Value).Distinct().ToList();

            if (ids.Count == 0) return new();

            var users = await dbContext.Users
                .AsNoTracking()
                .Where(x => ids.Contains(x.Id))
                .Select(x => new { x.Id, x.DisplayName, x.UserName })
                .ToListAsync(cancellationToken);

            return users.ToDictionary(
                x => x.Id,
                x => string.IsNullOrWhiteSpace(x.DisplayName) ? x.UserName ?? string.Empty : x.DisplayName);
        }

        /// <summary>
        /// Pelanggaran index unik PostgreSQL, dikenali dari kode <c>23505</c>. Teks pesannya ikut
        /// <c>lc_messages</c> server, sehingga tidak dipakai sebagai penanda.
        /// </summary>
        public static bool IsUniqueViolation(DbUpdateException exception) =>
            exception.InnerException is Npgsql.PostgresException { SqlState: Npgsql.PostgresErrorCodes.UniqueViolation };

        /// <summary>Kedalaman maksimum rantai penggantian yang ditelusuri saat mengakhiri baris lama.</summary>
        public const int MaxLineageDepth = 50;

        private const int MaxTextLength = 500;
    }
}

using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Logging;
using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Aktivasi koreksi ganti nilai per disiplin (<c>BE-LAB-124</c>; <c>LAB-API-v1</c> <c>r55</c> 50.5;
    /// <c>LAB-STATE-v1</c> <c>r16</c> 18.7; <c>LAB-DEC-350</c>).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <b>Tabel peristiwa</b>, pola <see cref="LabPatientDeliverySettingService"/>: setiap perubahan satu
    /// baris <see cref="LabResultCorrectionActivation"/> baru, keadaan kini = baris terbaru per
    /// disiplin, <b>tanpa baris = nonaktif</b> (<c>INV-105</c>, <c>AC-427</c>). Ketiga disiplin
    /// mulai nonaktif sampai Kepala Instalasi mengaktifkannya.
    /// </para>
    /// <para>
    /// <b>Patologi Klinik dan Mikrobiologi</b> hanya dapat diaktifkan dengan konfirmasi teken klinis
    /// <c>LAB-SIGN-002</c> beserta rujukannya (<c>VAL-219</c>). Basis data menegakkan hal yang sama
    /// lewat <c>CK_LabResultCorrectionActivation_SignOff</c>. Patologi Anatomi tidak memerlukannya.
    /// </para>
    /// <para>
    /// <b>Menonaktifkan tidak menyentuh pengajuan terbuka</b> (38.10 butir 12, <c>INV-111</c>):
    /// pengajuan tetap <i>Diajukan</i>, persetujuannya tertahan (<c>VAL-205</c>), dan tetap dapat ditolak
    /// atau ditarik.
    /// </para>
    /// <para>
    /// <b>Konkurensi.</b> Baris terbaru dibaca dan baris baru ditulis di dalam satu transaksi yang
    /// memegang kunci <c>pg_advisory_xact_lock</c> per disiplin, sehingga dua perubahan bersamaan
    /// tidak dapat sama-sama lolos penjaga <i>keadaan sama</i>: yang kedua membaca hasil yang pertama
    /// lalu dijawab <c>409</c>.
    /// </para>
    /// </remarks>
    public class LabResultCorrectionSettingService
    {
        public const int MaxReasonLength = 500;
        public const int MaxClinicalSignOffReferenceLength = 200;

        private const string LogCategory = "HealthServices.LaboratoryManagement";

        private static readonly LabDiscipline[] CorrectableDisciplines =
        {
            LabDiscipline.ClinicalPathology,
            LabDiscipline.AnatomicalPathology,
            LabDiscipline.Microbiology
        };

        private readonly ApplicationDbContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly LoggerService _loggerService;

        public LabResultCorrectionSettingService(
            ApplicationDbContext dbContext,
            IHttpContextAccessor httpContextAccessor,
            LoggerService loggerService)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
            _loggerService = loggerService;
        }

        /// <summary>Patologi Klinik dan Mikrobiologi wajib teken klinis saat diaktifkan.</summary>
        public static bool RequiresClinicalSignOff(LabDiscipline discipline) =>
            discipline is LabDiscipline.ClinicalPathology or LabDiscipline.Microbiology;

        /// <summary>
        /// Koreksi aktif untuk disiplin ini? Dibaca pengajuan dan persetujuan koreksi (<c>VAL-205</c>).
        /// Tanpa baris = nonaktif; disiplin tak dikenal = nonaktif (fail-closed).
        /// </summary>
        public async Task<bool> IsActiveAsync(LabDiscipline discipline, CancellationToken cancellationToken = default)
        {
            if (!CorrectableDisciplines.Contains(discipline))
            {
                return false;
            }

            var latest = await ReadLatestAsync(discipline, cancellationToken);
            return latest?.Enabled ?? false;
        }

        /// <summary>Keadaan aktivasi ketiga disiplin beserta jumlah pengajuan terbuka.</summary>
        public async Task<LabResultCorrectionSettingResponse> GetAsync(CancellationToken cancellationToken = default)
        {
            var rows = await _dbContext.LabResultCorrectionActivations
                .AsNoTracking()
                .Where(x => !x.IsDelete && CorrectableDisciplines.Contains(x.Discipline))
                .OrderByDescending(x => x.ChangedAt)
                .Select(x => new ActivationRow(
                    x.Discipline,
                    x.Enabled,
                    x.ChangedAt,
                    _dbContext.Users
                        .Where(u => u.Id == x.ChangedByUserId)
                        .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                        .FirstOrDefault()))
                .ToListAsync(cancellationToken);

            var latest = rows
                .GroupBy(x => x.Discipline)
                .ToDictionary(g => g.Key, g => g.First());

            var openCounts = await _dbContext.LabResultCorrectionRequests
                .AsNoTracking()
                .Where(x => !x.IsDelete && x.RequestStatus == LabBoundChangeStatus.Submitted)
                .GroupBy(x => x.Discipline)
                .Select(g => new { Discipline = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Discipline, x => x.Count, cancellationToken);

            return new LabResultCorrectionSettingResponse
            {
                Disciplines = CorrectableDisciplines
                    .Select(discipline =>
                    {
                        latest.TryGetValue(discipline, out var row);
                        return new LabResultCorrectionDisciplineResponse
                        {
                            Discipline = discipline.ToString(),
                            DisciplineName = LabFilterMetadataFactory.LabelDisiplin(discipline),
                            Enabled = row?.Enabled ?? false,
                            ChangedAt = row?.ChangedAt,
                            ChangedByName = row?.ChangedByName,
                            RequiresClinicalSignOff = RequiresClinicalSignOff(discipline),
                            OpenCorrectionCount = openCounts.GetValueOrDefault(discipline)
                        };
                    })
                    .ToList()
            };
        }

        /// <summary>
        /// Mengaktifkan atau menonaktifkan koreksi untuk satu disiplin (<c>VAL-219</c>). Urutan
        /// penilaian: disiplin → alasan → teken klinis → rujukan → keadaan sama (<c>409</c>).
        /// </summary>
        /// <exception cref="LabResultCorrectionValidationException">Isian tidak sah — <c>422</c>.</exception>
        /// <exception cref="LabResultCorrectionConflictException">Keadaan tidak berubah — <c>409</c> <c>NoChange</c>.</exception>
        /// <exception cref="UnauthorizedAccessException">Pengguna tidak dikenali — <c>401</c>.</exception>
        public async Task<LabResultCorrectionSettingResponse> ChangeAsync(
            LabDiscipline discipline,
            ChangeLabResultCorrectionActivationRequest request,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);

            EnsureCorrectableDiscipline(discipline);

            var reason = request.Reason?.Trim();
            if (string.IsNullOrEmpty(reason))
            {
                throw new LabResultCorrectionValidationException("Tuliskan alasan perubahan.");
            }

            if (reason.Length > MaxReasonLength)
            {
                throw new LabResultCorrectionValidationException("Alasan paling panjang 500 karakter.");
            }

            var label = LabFilterMetadataFactory.LabelDisiplin(discipline);
            var reference = string.IsNullOrWhiteSpace(request.ClinicalSignOffReference)
                ? null
                : request.ClinicalSignOffReference.Trim();

            // Konfirmasi teken hanya berarti saat mengaktifkan; saat menonaktifkan diabaikan.
            var signOffConfirmed = request.Enabled && request.ClinicalSignOffConfirmed;

            if (request.Enabled && RequiresClinicalSignOff(discipline) && (!signOffConfirmed || reference is null))
            {
                throw new LabResultCorrectionValidationException(
                    $"Aktivasi koreksi {label} membutuhkan konfirmasi teken klinis LAB-SIGN-002.");
            }

            if (signOffConfirmed && reference is null)
            {
                throw new LabResultCorrectionValidationException("Tuliskan rujukan teken klinis.");
            }

            if (signOffConfirmed && reference!.Length > MaxClinicalSignOffReferenceLength)
            {
                throw new LabResultCorrectionValidationException(
                    "Rujukan teken klinis paling panjang 200 karakter.");
            }

            var actorUserId = RequireCurrentUserId();

            await using (var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken))
            {
                if (_dbContext.Database.IsNpgsql())
                {
                    // Kunci per disiplin; dilepas sendiri saat transaksi berakhir.
                    var kunci = $"LAB_RESULT_CORRECTION_ACTIVATION_{(int)discipline}";

                    await _dbContext.Database.ExecuteSqlInterpolatedAsync(
                        $"SELECT pg_advisory_xact_lock(hashtext({kunci})::bigint)",
                        cancellationToken);
                }

                var current = await ReadLatestAsync(discipline, cancellationToken);
                var currentlyEnabled = current?.Enabled ?? false;

                if (currentlyEnabled == request.Enabled)
                {
                    throw new LabResultCorrectionConflictException("NoChange", "Keadaan aktivasi tidak berubah.");
                }

                var now = DateTime.UtcNow;

                _dbContext.LabResultCorrectionActivations.Add(new LabResultCorrectionActivation
                {
                    Discipline = discipline,
                    Enabled = request.Enabled,
                    Reason = reason,
                    ClinicalSignOffConfirmed = signOffConfirmed,
                    ClinicalSignOffReference = signOffConfirmed ? reference : null,
                    ChangedByUserId = actorUserId,
                    ChangedAt = now,
                    CreateDateTime = now,
                    CreateBy = actorUserId
                });

                await _dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }

            // LoggerService tidak menulis payload — isi di teks pesan (25.5). Alasan tidak dicatat.
            await _loggerService.AuditAsync(
                LogCategory,
                "LabResultCorrection.ChangeActivation",
                $"Koreksi {label} {(request.Enabled ? "diaktifkan" : "dinonaktifkan")} oleh pengguna {actorUserId}, teken {(signOffConfirmed ? reference : "-")}.");

            return await GetAsync(cancellationToken);
        }

        /// <summary>Riwayat perubahan aktivasi satu disiplin, terbaru di atas.</summary>
        public async Task<List<LabResultCorrectionActivationHistoryItem>> GetActivationHistoryAsync(
            LabDiscipline discipline,
            CancellationToken cancellationToken = default)
        {
            EnsureCorrectableDiscipline(discipline);

            return await _dbContext.LabResultCorrectionActivations
                .AsNoTracking()
                .Where(x => x.Discipline == discipline && !x.IsDelete)
                .OrderByDescending(x => x.ChangedAt)
                .Select(x => new LabResultCorrectionActivationHistoryItem
                {
                    Id = x.Id,
                    Discipline = x.Discipline.ToString(),
                    Enabled = x.Enabled,
                    Reason = x.Reason,
                    ClinicalSignOffConfirmed = x.ClinicalSignOffConfirmed,
                    ClinicalSignOffReference = x.ClinicalSignOffReference,
                    ChangedByName = _dbContext.Users
                        .Where(u => u.Id == x.ChangedByUserId)
                        .Select(u => u.DisplayName ?? u.UserName ?? u.Email ?? u.UserCode)
                        .FirstOrDefault(),
                    ChangedAt = x.ChangedAt
                })
                .ToListAsync(cancellationToken);
        }

        private static void EnsureCorrectableDiscipline(LabDiscipline discipline)
        {
            if (!CorrectableDisciplines.Contains(discipline))
            {
                throw new LabResultCorrectionValidationException("Disiplin itu tidak dikenal.");
            }
        }

        private Task<LabResultCorrectionActivation?> ReadLatestAsync(
            LabDiscipline discipline,
            CancellationToken cancellationToken) =>
            _dbContext.LabResultCorrectionActivations
                .AsNoTracking()
                .Where(x => x.Discipline == discipline && !x.IsDelete)
                .OrderByDescending(x => x.ChangedAt)
                .FirstOrDefaultAsync(cancellationToken);

        private Guid RequireCurrentUserId()
        {
            var user = _httpContextAccessor.HttpContext?.User;
            var value = user?.FindFirstValue(ClaimTypes.NameIdentifier) ??
                        user?.FindFirstValue("user_id");

            return Guid.TryParse(value, out var userId) && userId != Guid.Empty
                ? userId
                : throw new UnauthorizedAccessException("Pengguna tidak dikenali.");
        }

        private sealed record ActivationRow(
            LabDiscipline Discipline,
            bool Enabled,
            DateTime ChangedAt,
            string? ChangedByName);
    }
}

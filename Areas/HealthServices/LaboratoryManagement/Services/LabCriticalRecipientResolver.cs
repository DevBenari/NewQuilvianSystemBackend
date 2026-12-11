using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>
    /// Satu penerima utama kejadian kritis. <see cref="UserId"/> kosong = penerima tanpa akun
    /// (<i>NoAccount</i>, <c>AC-416</c>); <see cref="DoctorId"/> kosong = bukan dokter master
    /// (dokter perujuk luar).
    /// </summary>
    public sealed record LabCriticalRecipient(
        LabCriticalRecipientRole Role,
        Guid? DoctorId,
        Guid? UserId,
        string Name);

    /// <summary>Hasil penguraian penerima utama; <see cref="DpjpReadFailed"/> hanya untuk log.</summary>
    public sealed record LabCriticalPrimaryRecipients(
        IReadOnlyList<LabCriticalRecipient> Recipients,
        bool DpjpReadFailed);

    /// <summary>
    /// Penerima utama kejadian kritis (<c>LAB-DEC-338</c>, <c>INT-13</c>, 37.10 butir 7). Baca saja.
    ///
    /// <para>
    /// <b>Dokter pemesan</b> — urutan <c>LAB-DEC-338</c>, berhenti pada yang pertama terisi:
    /// dokter pemberi instruksi (<c>InstructingDoctorId</c>) → penginput bila akunnya dokter
    /// (<c>RequestedByUserId</c> → <c>WorkforceProfileId</c> → <c>MstDoctor</c>) → dokter kunjungan →
    /// dokter perujuk luar. Perujuk luar tidak punya akun: tercatat <i>NoAccount</i> bernama, dan
    /// dilaporkan lisan.
    /// </para>
    ///
    /// <para>
    /// <b>DPJP</b> — pesanan berepisode: episode <c>Admitted</c>/<c>DischargePending</c>, penugasan
    /// <c>Dpjp</c> tanpa <c>EndDateTime</c>, tidak terhapus, <c>SequenceNumber</c> terbaru (pola
    /// <c>InpAdmissionSourceReader</c>). Tanpa episode: kunjungan bukan
    /// <c>Completed</c>/<c>Cancelled</c>/<c>NoShow</c> → dokter kunjungan. <b>Gagal baca dilewati</b>:
    /// dokter pemesan tetap dikabari dan rilis tidak gagal (<c>INT-13</c>).
    /// </para>
    ///
    /// <para>
    /// Dokter → akun lewat <c>WorkforceProfileId</c>; hanya akun aktif, yang tertua bila lebih dari
    /// satu. Penerima yang akunnya — atau dokternya, bila tanpa akun — sama dengan penerima
    /// sebelumnya tidak diulang.
    /// </para>
    /// </summary>
    public class LabCriticalRecipientResolver
    {
        private readonly ApplicationDbContext _dbContext;

        public LabCriticalRecipientResolver(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<LabCriticalPrimaryRecipients> ResolvePrimaryAsync(
            LabOrder order,
            CancellationToken cancellationToken = default)
        {
            var kunjungan = await _dbContext.RegPatientEncounters
                .AsNoTracking()
                .Where(x => x.Id == order.EncounterId)
                .Select(x => new
                {
                    x.DoctorId,
                    x.ReferralDoctorId,
                    x.EncounterStatus,
                    ReferralDoctorName = x.ReferralDoctor != null ? x.ReferralDoctor.DoctorName : null
                })
                .FirstOrDefaultAsync(cancellationToken);

            var penerima = new List<LabCriticalRecipient>();

            var pemesan = await ResolveOrderingDoctorAsync(
                order,
                kunjungan?.DoctorId,
                kunjungan?.ReferralDoctorId,
                kunjungan?.ReferralDoctorName,
                cancellationToken);

            if (pemesan is not null)
            {
                penerima.Add(pemesan);
            }

            var gagalBaca = false;
            try
            {
                var dpjp = await ResolveDpjpAsync(order, kunjungan?.DoctorId, kunjungan?.EncounterStatus, cancellationToken);
                if (dpjp is not null && !SudahAda(penerima, dpjp))
                {
                    penerima.Add(dpjp);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // INT-13 — DPJP dilewati; dokter pemesan tetap dikabari, rilis tidak gagal.
                gagalBaca = true;
            }

            return new LabCriticalPrimaryRecipients(penerima, gagalBaca);
        }

        // =================================================================
        // Dokter pemesan — LAB-DEC-338
        // =================================================================

        private async Task<LabCriticalRecipient?> ResolveOrderingDoctorAsync(
            LabOrder order,
            Guid? encounterDoctorId,
            Guid? referralDoctorId,
            string? referralDoctorName,
            CancellationToken cancellationToken)
        {
            // (1) Dokter pemberi instruksi.
            if (order.InstructingDoctorId is Guid instruksi && instruksi != Guid.Empty)
            {
                var dokter = await DoctorRecipientAsync(LabCriticalRecipientRole.OrderingDoctor, instruksi, cancellationToken);
                if (dokter is not null) return dokter;
            }

            // (2) Penginput bila akunnya dokter — akunnya sendiri yang dikabari.
            if (order.RequestedByUserId is Guid penginput && penginput != Guid.Empty)
            {
                var profil = await _dbContext.Users
                    .AsNoTracking()
                    .Where(x => x.Id == penginput)
                    .Select(x => new { x.WorkforceProfileId, x.IsActive })
                    .FirstOrDefaultAsync(cancellationToken);

                if (profil?.WorkforceProfileId is Guid profileId && profileId != Guid.Empty)
                {
                    var dokter = await _dbContext.MstDoctors
                        .AsNoTracking()
                        .Where(x => x.WorkforceProfileId == profileId && !x.IsDelete)
                        .OrderBy(x => x.CreateDateTime).ThenBy(x => x.Id)
                        .Select(x => new { x.Id, x.FullName })
                        .FirstOrDefaultAsync(cancellationToken);

                    if (dokter is not null)
                    {
                        return new LabCriticalRecipient(
                            LabCriticalRecipientRole.OrderingDoctor,
                            dokter.Id,
                            profil.IsActive ? penginput : await AccountOfProfileAsync(profileId, cancellationToken),
                            dokter.FullName);
                    }
                }
            }

            // (3) Dokter kunjungan.
            if (encounterDoctorId is Guid kunjungan && kunjungan != Guid.Empty)
            {
                var dokter = await DoctorRecipientAsync(LabCriticalRecipientRole.OrderingDoctor, kunjungan, cancellationToken);
                if (dokter is not null) return dokter;
            }

            // (4) Dokter perujuk luar — tanpa akun; dilaporkan lisan (AC-416).
            if (referralDoctorId is Guid perujuk && perujuk != Guid.Empty && !string.IsNullOrWhiteSpace(referralDoctorName))
            {
                return new LabCriticalRecipient(
                    LabCriticalRecipientRole.OrderingDoctor,
                    DoctorId: null,
                    UserId: null,
                    referralDoctorName.Trim());
            }

            return null;
        }

        // =================================================================
        // DPJP — INT-13, 37.10 butir 7
        // =================================================================

        private async Task<LabCriticalRecipient?> ResolveDpjpAsync(
            LabOrder order,
            Guid? encounterDoctorId,
            EncounterStatus? encounterStatus,
            CancellationToken cancellationToken)
        {
            if (order.InpEpisodeId is Guid episodeId && episodeId != Guid.Empty)
            {
                var dpjpId = await _dbContext.InpEpisodes
                    .AsNoTracking()
                    .Where(x => x.Id == episodeId &&
                                !x.IsDelete &&
                                (x.EpisodeStatus == InpEpisodeStatus.Admitted ||
                                 x.EpisodeStatus == InpEpisodeStatus.DischargePending))
                    .SelectMany(x => x.DoctorAssignments)
                    .Where(d => d.AssignmentRole == InpDoctorAssignmentRole.Dpjp &&
                                d.EndDateTime == null &&
                                !d.IsDelete)
                    .OrderByDescending(d => d.SequenceNumber)
                    .Select(d => (Guid?)d.DoctorId)
                    .FirstOrDefaultAsync(cancellationToken);

                return dpjpId is Guid id
                    ? await DoctorRecipientAsync(LabCriticalRecipientRole.Dpjp, id, cancellationToken)
                    : null;
            }

            if (encounterDoctorId is Guid kunjungan &&
                kunjungan != Guid.Empty &&
                encounterStatus is not (EncounterStatus.Completed or EncounterStatus.Cancelled or EncounterStatus.NoShow) &&
                encounterStatus is not null)
            {
                return await DoctorRecipientAsync(LabCriticalRecipientRole.Dpjp, kunjungan, cancellationToken);
            }

            return null;
        }

        // =================================================================
        // Pembantu
        // =================================================================

        private async Task<LabCriticalRecipient?> DoctorRecipientAsync(
            LabCriticalRecipientRole role,
            Guid doctorId,
            CancellationToken cancellationToken)
        {
            var dokter = await _dbContext.MstDoctors
                .AsNoTracking()
                .Where(x => x.Id == doctorId && !x.IsDelete)
                .Select(x => new { x.Id, x.FullName, x.WorkforceProfileId })
                .FirstOrDefaultAsync(cancellationToken);

            if (dokter is null) return null;

            return new LabCriticalRecipient(
                role,
                dokter.Id,
                await AccountOfProfileAsync(dokter.WorkforceProfileId, cancellationToken),
                dokter.FullName);
        }

        private async Task<Guid?> AccountOfProfileAsync(Guid workforceProfileId, CancellationToken cancellationToken)
        {
            if (workforceProfileId == Guid.Empty) return null;

            return await _dbContext.Users
                .AsNoTracking()
                .Where(x => x.WorkforceProfileId == workforceProfileId && x.IsActive)
                .OrderBy(x => x.CreateDateTime).ThenBy(x => x.Id)
                .Select(x => (Guid?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        /// <summary>Akun sama, atau dokter sama bila keduanya tanpa akun — tidak dikirimi dua kali.</summary>
        internal static bool SudahAda(IEnumerable<LabCriticalRecipient> daftar, LabCriticalRecipient calon) =>
            daftar.Any(x =>
                (calon.UserId is Guid akun && x.UserId == akun) ||
                (calon.DoctorId is Guid dokter && x.DoctorId == dokter));
    }
}

using System;
using System.Threading;
using System.Threading.Tasks;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.Services
{
    /// <summary>
    /// Menutup status kepegawaian dan akun login pegawai yang tanggal keluarnya sudah lewat (PLAN-REPAIR-040).
    /// </summary>
    public interface ISeparationClosureService
    {
        /// <param name="hospitalNow">Waktu rumah sakit (WIB) saat pemeriksaan dijalankan.</param>
        /// <param name="cancellationToken">Token pembatalan.</param>
        Task<SeparationClosureResult> CloseDueSeparationsAsync(DateTime hospitalNow, CancellationToken cancellationToken = default);
    }

    /// <param name="Closed">Pegawai yang dinonaktifkan pada pemeriksaan ini.</param>
    /// <param name="SkippedRehired">Pemisahan lama milik pegawai yang sudah diterima kembali; pegawainya tidak disentuh.</param>
    /// <param name="AwaitingApproval">Pemisahan lewat tanggal yang belum disetujui; tidak ditutup, hanya diingatkan.</param>
    /// <param name="Failed">Pemisahan yang gagal ditutup dan dicoba lagi pada pemeriksaan berikutnya.</param>
    public sealed record SeparationClosureResult(int Closed, int SkippedRehired, int AwaitingApproval, int Failed);
}

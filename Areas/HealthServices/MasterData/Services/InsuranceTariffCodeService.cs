using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Pemilik format dan alokasi kode kontrak tarif asuransi (<c>ITR-RSMMC-00001</c>). Controller tidak lagi
    /// membentuk kode sendiri (<c>QBE-CODE-002</c>); nomor diterbitkan provider number-series bersama yang
    /// atomik dan durabel (<c>QBE-CODE-006</c>), bukan dari pemindaian kode yang sudah ada (<c>QBE-CODE-003</c>).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Format tetap sama dengan alokator lama di controller: awalan <c>ITR-RSMMC</c> dan 5 digit.
    /// </para>
    /// <para>
    /// <b>Satu alokator untuk semua jalur pembuatan.</b> <c>InsuranceTariffCode</c> memiliki indeks unik, jadi
    /// pembuatan kontrak baru dan pembuatan versi baru wajib memakai service ini. Dua alokator berbeda pada kolom
    /// yang sama akan menerbitkan nomor kembar.
    /// </para>
    /// <para>
    /// Kode yang sudah terbit dipakai sebagai batas bawah (<c>MinimumValue</c>) supaya deret melanjutkan dari
    /// nomor tertinggi yang ada, bukan mulai lagi dari 00001. Batas bawah <b>mencakup baris yang sudah
    /// dihapus-lunak</b>: indeks unik tidak memfilter <c>IsDelete</c>, sehingga kode milik baris terhapus tetap
    /// terpakai. (Alokator lama hanya memindai baris tidak terhapus, dan karena itu dapat menerbitkan ulang kode
    /// milik baris terhapus lalu gagal pada indeks unik.) Nomor yang terbit tetapi pekerjaan bisnisnya batal
    /// hangus dan tidak dipakai ulang; deret berlubang itu disengaja (<c>INV-PLT-002</c>).
    /// </para>
    /// </remarks>
    public class InsuranceTariffCodeService
    {
        private const string SequenceKey = "MST_INSURANCE_TARIFF";
        private const string NumberPrefix = "ITR-RSMMC";
        private const string LegacyCodePrefix = NumberPrefix + "-";
        private const int SequenceDigits = 5;

        private readonly ApplicationDbContext _dbContext;
        private readonly NumberSeriesAllocator _numberSeriesAllocator;

        public InsuranceTariffCodeService(
            ApplicationDbContext dbContext,
            NumberSeriesAllocator numberSeriesAllocator)
        {
            _dbContext = dbContext;
            _numberSeriesAllocator = numberSeriesAllocator;
        }

        /// <exception cref="NumberSeriesAllocationException">Nomor gagal diterbitkan.</exception>
        public async Task<string> AllocateInsuranceTariffCodeAsync(
            Guid actorUserId,
            CancellationToken cancellationToken = default)
        {
            var legacyHighWatermark = await GetLegacyHighWatermarkAsync(cancellationToken);

            return await _numberSeriesAllocator.AllocateAsync(
                new NumberAllocationRequest(
                    SequenceKey: SequenceKey,
                    Prefix: NumberPrefix,
                    ResetPolicy: NumberSeriesResetPolicies.Never,
                    SequenceDigits: SequenceDigits,
                    ActorUserId: actorUserId,
                    Instant: DateTimeOffset.UtcNow,
                    MinimumValue: legacyHighWatermark),
                cancellationToken);
        }

        private async Task<long> GetLegacyHighWatermarkAsync(CancellationToken cancellationToken)
        {
            var existingCodes = await _dbContext.Set<MstInsuranceTariff>()
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(x => x.InsuranceTariffCode.StartsWith(LegacyCodePrefix))
                .Select(x => x.InsuranceTariffCode)
                .ToListAsync(cancellationToken);

            return existingCodes
                .Select(ExtractSequenceNumber)
                .Where(x => x.HasValue)
                .Select(x => x!.Value)
                .DefaultIfEmpty(0)
                .Max();
        }

        private static long? ExtractSequenceNumber(string insuranceTariffCode)
        {
            if (string.IsNullOrWhiteSpace(insuranceTariffCode)
                || !insuranceTariffCode.StartsWith(LegacyCodePrefix, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            return long.TryParse(insuranceTariffCode[LegacyCodePrefix.Length..], out var number)
                ? number
                : null;
        }
    }
}

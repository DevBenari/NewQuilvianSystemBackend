using System.Globalization;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Models;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Services
{
    /// <summary>Batas kritis PK yang <b>disetujui dan berlaku</b> pada satu waktu.</summary>
    public sealed record LabCriticalBoundsAt(decimal? CriticalLow, decimal? CriticalHigh, IReadOnlySet<string> CriticalOptionCodes)
    {
        public static readonly LabCriticalBoundsAt Empty =
            new(null, null, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
    }

    /// <summary>Satu isolat beserta baris kepekaannya, dalam bentuk yang dinilai penanda.</summary>
    public sealed record LabMicrobiologyIsolateFact(
        Guid LabOrganismId,
        IReadOnlyList<(Guid LabAntibioticId, LabSusceptibilityResult Result)> Susceptibilities);

    /// <summary>
    /// Penilai penanda kritis hasil (<c>LAB-DEC-331</c>, <c>LAB-DEC-334</c>, <c>LAB-DEC-336</c>;
    /// <c>r53</c> 48.7; <c>INV-98</c>, <c>INV-100</c>, <c>INV-101</c>).
    ///
    /// <b>Dinilai saat hasil disimpan, disimpan pada pemeriksaan.</b> Tiga kolom
    /// <c>IsCritical</c>, <c>CriticalSource</c>, <c>CriticalEvaluatedAt</c> diisi di dalam unit kerja
    /// penyimpanan hasil — penilai tidak menyimpan sendiri. Antrean dapat mengurutkan tanpa menilai
    /// ulang, dan penanda tidak berubah ketika batas atau aturan berubah sesudahnya.
    ///
    /// <b>Hanya nilai yang disetujui dan sudah berlaku saat disimpan</b> yang dipakai:
    /// <list type="bullet">
    /// <item>PK — riwayat batas kritis ber-<c>ApprovedByUserId</c> dengan waktu berlaku ≤ saat simpan
    /// (<see cref="LabCriticalBoundApprovalReader.LoadInForceAsync"/>). Nilai di kolom batas yang belum
    /// pernah disetujui tidak menandai (<c>LAB-DEC-334</c>).</item>
    /// <item>MB — aturan yang disetujui dan berlaku saat simpan
    /// (<see cref="LabMicrobiologyCriticalRuleService.LoadRuleSetAtAsync"/>): aturan <i>hanya kuman</i>
    /// menandai isolat, aturan lain menandai baris kepekaan.</item>
    /// </list>
    ///
    /// <b>Pemeriksaan yang sudah dirilis tidak dinilai ulang</b> (<c>INV-101</c>). Jalur simpan hasil
    /// sudah menolak hasil Final; penjaga di sini memastikan pemanggil baru pun tidak dapat mengubah
    /// penanda yang sudah dibekukan.
    /// </summary>
    public class LabCriticalFlagEvaluator
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly LabMicrobiologyCriticalRuleService _criticalRuleService;

        public LabCriticalFlagEvaluator(
            ApplicationDbContext dbContext,
            LabMicrobiologyCriticalRuleService criticalRuleService)
        {
            _dbContext = dbContext;
            _criticalRuleService = criticalRuleService;
        }

        // =================================================================
        // Patologi Klinik
        // =================================================================

        /// <summary>
        /// Batas kritis yang disetujui dan berlaku pada <paramref name="at"/> — saudara
        /// <c>LoadNormalRangesAtResultAsync</c> untuk ruas kritis (37.4).
        ///
        /// Ruas yang tidak pernah disetujui kosong. Nilai riwayat yang tidak terbaca sebagai angka
        /// dianggap kosong: penanda lebih baik tidak menyala daripada dihitung dari batas yang ditebak.
        /// </summary>
        public async Task<LabCriticalBoundsAt> LoadCriticalBoundsAtAsync(
            Guid valueBoundId,
            DateTime at,
            CancellationToken cancellationToken = default)
        {
            var berlaku = await LabCriticalBoundApprovalReader.LoadInForceAsync(
                _dbContext, [valueBoundId], at, cancellationToken);

            berlaku.TryGetValue((valueBoundId, LabCriticalBoundApprovalReader.FieldCriticalLow), out var low);
            berlaku.TryGetValue((valueBoundId, LabCriticalBoundApprovalReader.FieldCriticalHigh), out var high);
            berlaku.TryGetValue((valueBoundId, LabCriticalBoundApprovalReader.FieldCriticalOptions), out var options);

            return new LabCriticalBoundsAt(
                ParseDecimal(low?.Value),
                ParseDecimal(high?.Value),
                LabCriticalBoundApprovalReader.ParseOptionCodes(options?.Value));
        }

        /// <summary>
        /// Menilai satu hasil PK yang <b>baru diisi</b> dan mengisi tiga kolom penanda pada
        /// <paramref name="examination"/>. Tidak menyimpan.
        /// </summary>
        /// <returns><c>false</c> bila pemeriksaan sudah dirilis sehingga penandanya dibiarkan.</returns>
        public async Task<bool> EvaluateClinicalPathologyAsync(
            LabExamination examination,
            Guid valueBoundId,
            decimal? resultNumeric,
            LabValueOption? option,
            DateTime savedAt,
            CancellationToken cancellationToken = default)
        {
            if (examination.ReleasedAt.HasValue) return false;

            var batas = await LoadCriticalBoundsAtAsync(valueBoundId, savedAt, cancellationToken);

            Apply(examination, DecideClinicalPathology(batas, resultNumeric, option?.OptionCode), savedAt);

            return true;
        }

        /// <summary>
        /// Keputusan murni PK. Angka di bawah batas bawah atau di atas batas atas → angka kritis;
        /// kode pilihan di daftar pilihan kritis → pilihan kritis. Batas sama dengan hasil bukan kritis.
        /// </summary>
        public static LabCriticalFlagSource DecideClinicalPathology(
            LabCriticalBoundsAt batas,
            decimal? resultNumeric,
            string? optionCode)
        {
            if (resultNumeric.HasValue)
            {
                if (batas.CriticalLow.HasValue && resultNumeric.Value < batas.CriticalLow.Value)
                    return LabCriticalFlagSource.ClinicalPathologyNumeric;

                if (batas.CriticalHigh.HasValue && resultNumeric.Value > batas.CriticalHigh.Value)
                    return LabCriticalFlagSource.ClinicalPathologyNumeric;

                return LabCriticalFlagSource.None;
            }

            if (!string.IsNullOrWhiteSpace(optionCode) && batas.CriticalOptionCodes.Contains(optionCode.Trim()))
                return LabCriticalFlagSource.ClinicalPathologyOption;

            return LabCriticalFlagSource.None;
        }

        // =================================================================
        // Mikrobiologi
        // =================================================================

        /// <summary>
        /// Menilai hasil MB yang <b>baru diisi</b> terhadap aturan yang berlaku pada
        /// <paramref name="savedAt"/> dan mengisi tiga kolom penanda. Tidak menyimpan.
        /// </summary>
        /// <returns><c>false</c> bila pemeriksaan sudah dirilis sehingga penandanya dibiarkan.</returns>
        public async Task<bool> EvaluateMicrobiologyAsync(
            LabExamination examination,
            IReadOnlyList<LabMicrobiologyIsolateFact> isolates,
            DateTime savedAt,
            CancellationToken cancellationToken = default)
        {
            if (examination.ReleasedAt.HasValue) return false;

            var aturan = await _criticalRuleService.LoadRuleSetAtAsync(savedAt, cancellationToken);

            Apply(examination, DecideMicrobiology(aturan, isolates), savedAt);

            return true;
        }

        /// <summary>
        /// Keputusan murni MB (<c>INV-100</c>, <c>AC-414</c>). Isolat yang kumannya cocok aturan
        /// <i>hanya kuman</i> didahulukan — isolat itu kritis begitu teridentifikasi; selain itu
        /// baris kepekaan yang cocok aturan berantibiotik/berinterpretasi.
        /// </summary>
        public static LabCriticalFlagSource DecideMicrobiology(
            LabCriticalRuleSet aturan,
            IReadOnlyList<LabMicrobiologyIsolateFact> isolates)
        {
            if (!aturan.Available || isolates.Count == 0) return LabCriticalFlagSource.None;

            if (isolates.Any(x => aturan.IsIsolateCritical(x.LabOrganismId)))
                return LabCriticalFlagSource.MicrobiologyIsolate;

            if (isolates.Any(x => x.Susceptibilities.Any(s => aturan.IsCritical(x.LabOrganismId, s.LabAntibioticId, s.Result))))
                return LabCriticalFlagSource.MicrobiologySusceptibility;

            return LabCriticalFlagSource.None;
        }

        // =================================================================
        // Pembantu
        // =================================================================

        private static void Apply(LabExamination examination, LabCriticalFlagSource sumber, DateTime savedAt)
        {
            examination.IsCritical = sumber != LabCriticalFlagSource.None;
            examination.CriticalSource = sumber;
            examination.CriticalEvaluatedAt = savedAt;
        }

        // Riwayat batas ditulis dengan InvariantCulture (LabCriticalBoundApprovalService.Format).
        private static decimal? ParseDecimal(string? value) =>
            !string.IsNullOrWhiteSpace(value) &&
            decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var hasil)
                ? hasil
                : null;
    }
}

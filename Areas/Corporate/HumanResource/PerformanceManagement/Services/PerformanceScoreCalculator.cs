namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services
{
    /// <summary>
    /// Rumus nilai kinerja skala 100 dan predikatnya (PRF-B4, formula 60:40). Satu tempat untuk penilaian mandiri, atasan,
    /// kalibrasi, dan sanggahan (PLAN-REPAIR-050 M1).
    /// </summary>
    /// <remarks>
    /// Contoh: semua butir bernilai 4 dari 5 menghasilkan KPI 80, perilaku 80, dan nilai akhir 80 (Baik). Sebelumnya KPI
    /// dihitung 4 (tidak diubah ke skala 100), sehingga nilai akhirnya 36,4 (Sangat Kurang) dan pegawai otomatis masuk PIP.
    /// </remarks>
    public static class PerformanceScoreCalculator
    {
        public const string KpiComponent = "QUANTITATIVE_KPI";
        public const string BehaviorComponent = "CORE_VALUES_BEHAVIOR";
        public const decimal MinimumRating = 1m;
        public const decimal MaximumRating = 5m;

        /// <summary>Nilai akhir di bawah angka ini membuka program pembinaan (VR-PRF-08, PRF-B7).</summary>
        public const decimal PipThreshold = 65m;

        private const decimal KpiShare = 0.60m;
        private const decimal BehaviorShare = 0.40m;

        public readonly record struct RatedItem(bool IsBehavior, decimal Rating, decimal Weight);

        /// <param name="Kpi">Nilai KPI skala 100; <c>null</c> bila tidak ada butir KPI.</param>
        /// <param name="Behavior">Nilai perilaku skala 100; <c>null</c> bila tidak ada butir perilaku.</param>
        /// <param name="Contributions">Sumbangan setiap butir ke nilai akhir, urutannya sama dengan masukan.</param>
        public sealed record ScoreResult(decimal? Kpi, decimal? Behavior, decimal Overall, IReadOnlyList<decimal> Contributions);

        public static bool IsBehavior(string? componentType) =>
            string.Equals(componentType, BehaviorComponent, StringComparison.OrdinalIgnoreCase);

        /// <summary>
        /// KPI = jumlah (nilai x bobot) / (5 x total bobot) x 100; perilaku = rata-rata nilai / 5 x 100; akhir = 60% KPI + 40% perilaku.
        /// Bila salah satu komponen tidak ada butirnya, nilai akhir diambil dari komponen yang ada (bukan dari angka bawaan).
        /// </summary>
        public static ScoreResult Calculate(IReadOnlyList<RatedItem> items)
        {
            if (items.Count == 0)
            {
                throw new ArgumentException("Belum ada butir penilaian yang dinilai.");
            }

            var kpiItems = items.Where(x => !x.IsBehavior).ToList();
            var behaviorCount = items.Count(x => x.IsBehavior);
            // Butir KPI tanpa bobot dianggap berbobot sama.
            var useWeight = kpiItems.Sum(x => x.Weight) > 0m;
            var totalWeight = useWeight ? kpiItems.Sum(x => x.Weight) : kpiItems.Count;

            var kpiShare = behaviorCount == 0 ? 1m : KpiShare;
            var behaviorShare = kpiItems.Count == 0 ? 1m : BehaviorShare;

            decimal kpi = 0m, behavior = 0m;
            var contributions = new List<decimal>(items.Count);
            foreach (var item in items)
            {
                if (item.IsBehavior)
                {
                    var part = item.Rating / (MaximumRating * behaviorCount) * 100m;
                    behavior += part;
                    contributions.Add(Math.Round(part * behaviorShare, 2));
                }
                else
                {
                    var part = item.Rating * (useWeight ? item.Weight : 1m) / (MaximumRating * totalWeight) * 100m;
                    kpi += part;
                    contributions.Add(Math.Round(part * kpiShare, 2));
                }
            }

            decimal? kpiScore = kpiItems.Count == 0 ? null : Math.Round(kpi, 2);
            decimal? behaviorScore = behaviorCount == 0 ? null : Math.Round(behavior, 2);
            var overall = kpiScore is null ? behaviorScore!.Value
                : behaviorScore is null ? kpiScore.Value
                : Math.Round(KpiShare * kpiScore.Value + BehaviorShare * behaviorScore.Value, 2);
            return new ScoreResult(kpiScore, behaviorScore, overall, contributions);
        }

        public static string Grade(decimal score)
        {
            if (score >= 90.0m) return "SANGAT_BAIK";
            if (score >= 75.0m) return "BAIK";
            if (score >= 65.0m) return "CUKUP";
            if (score >= 50.0m) return "KURANG";
            return "SANGAT_KURANG";
        }
    }
}

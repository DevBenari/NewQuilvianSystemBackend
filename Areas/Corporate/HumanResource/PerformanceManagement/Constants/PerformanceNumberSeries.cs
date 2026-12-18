using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Constants;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Constants
{
    /// <summary>
    /// Definisi deret nomor penugasan FPPE yang dialokasikan provider bersama
    /// <c>NumberSeriesAllocator</c> (<c>QBE-CODE-003</c>, <c>QBE-CODE-006</c>).
    /// Sebelumnya nomor dibentuk dari bulan ditambah angka acak 4 digit. Bentuk tetap
    /// <c>FPPE-202611-0001</c>, hanya bagian akhirnya yang kini berurutan.
    /// </summary>
    public static class PerformanceNumberSeries
    {
        public static readonly Guid SystemFallbackUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        public const string FppeEngagementKey = "HRD_FPPE_ENGAGEMENT";
        public const string FppeEngagementPrefix = "FPPE";
        public const string FppeEngagementResetPolicy = NumberSeriesResetPolicies.Monthly;
        public const int FppeEngagementDigits = 4;

        // PLAN-REPAIR-050 M5: ketiga nomor ini dulu tidak pernah diisi padahal kolomnya unik, sehingga dokumen kedua ditolak.

        /// <summary>Program pembinaan kinerja. Bentuk: <c>PIP-2026-0001</c>.</summary>
        public const string PipKey = "HRD_PERFORMANCE_PIP";
        public const string PipPrefix = "PIP";

        /// <summary>Sanggahan nilai kinerja. Bentuk: <c>SGH-2026-0001</c>.</summary>
        public const string DisputeKey = "HRD_PERFORMANCE_DISPUTE";
        public const string DisputePrefix = "SGH";

        /// <summary>Pengajuan jenjang karier klinis. Bentuk: <c>JKK-2026-0001</c>.</summary>
        public const string ClinicalLadderKey = "HRD_CLINICAL_LADDER_REVIEW";
        public const string ClinicalLadderPrefix = "JKK";

        private const int YearlyDigits = 4;

        /// <summary>Permintaan nomor tahunan; <paramref name="actorId"/> kosong dicatat sebagai aktor sistem.</summary>
        public static NumberAllocationRequest Yearly(string sequenceKey, string prefix, Guid actorId) =>
            new(sequenceKey, prefix, NumberSeriesResetPolicies.Yearly, YearlyDigits, actorId == Guid.Empty ? SystemFallbackUserId : actorId, DateTimeOffset.UtcNow);
    }
}

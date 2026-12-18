namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services
{
    /// <summary>
    /// Rumpun profesi yang dinilai setiap komite (PLAN-REPAIR-051 M27). Tanpa batas ini, perawat bisa mengajukan dan
    /// disahkan memegang kewenangan dokter.
    /// </summary>
    public static class CredentialingCommitteeScope
    {
        public const string Medical = "Medical";
        public const string Nursing = "Nursing";

        /// <summary>True bila rumpun profesi <paramref name="professionGroup"/> dinilai oleh komite tersebut.</summary>
        public static bool Covers(string? committeeCode, string? professionGroup) => Resolve(committeeCode) switch
        {
            Medical => professionGroup == Medical,
            Nursing => professionGroup == Nursing,
            _ => professionGroup != Medical && professionGroup != Nursing
        };

        /// <summary>Rumpun tunggal milik komite; null untuk Komite Tenaga Kesehatan Lain yang menilai sisanya.</summary>
        public static string? Resolve(string? committeeCode) => committeeCode?.Trim().ToUpperInvariant() switch
        {
            "MEDIK" => Medical,
            "KEPERAWATAN" or "NURSING" => Nursing,
            _ => null
        };
    }
}

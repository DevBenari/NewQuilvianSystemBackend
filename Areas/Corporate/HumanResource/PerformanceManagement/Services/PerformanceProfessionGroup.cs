using QuilvianSystemBackend.Enums;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services
{
    /// <summary>
    /// Kelompok profesi pegawai untuk memilih KPI bila sasarannya belum ditetapkan (PLAN-REPAIR-050 M3). Ditentukan dari jenis
    /// pegawai dan nama jabatan, sama dengan cara presensi diklat menentukan tenaga klinis.
    /// </summary>
    public static class PerformanceProfessionGroup
    {
        public const string All = "ALL";
        public const string Medical = "MEDIS";
        public const string Nursing = "KEPERAWATAN";
        public const string Support = "PENUNJANG";
        public const string Administration = "ADMINISTRASI";

        public static readonly string[] Values = { All, Medical, Nursing, Support, Administration };

        private static readonly string[] NursingWords = { "perawat", "bidan", "kepala ruangan" };
        private static readonly string[] SupportWords = { "farmasi", "apoteker", "laborat", "radiog", "radiolog", "fisioterap", "gizi", "nutrision", "penunjang medis", "elektromedis" };

        public static string Resolve(UserType userType, string? positionName)
        {
            var name = positionName ?? string.Empty;
            if (userType is UserType.PermanentDoctor or UserType.GuestDoctor || Contains(name, "dokter")) return Medical;
            if (NursingWords.Any(x => Contains(name, x)) || Contains(name, "keperawatan")) return Nursing;
            if (SupportWords.Any(x => Contains(name, x))) return Support;
            return Administration;
        }

        /// <summary>True bila indikator berlaku untuk semua profesi atau untuk kelompok pegawai ini.</summary>
        public static bool Applies(string? targetProfessionGroup, string employeeGroup)
        {
            var target = string.IsNullOrWhiteSpace(targetProfessionGroup) ? All : targetProfessionGroup.Trim();
            return string.Equals(target, All, StringComparison.OrdinalIgnoreCase) || string.Equals(target, employeeGroup, StringComparison.OrdinalIgnoreCase);
        }

        private static bool Contains(string text, string word) => text.Contains(word, StringComparison.OrdinalIgnoreCase);
    }
}

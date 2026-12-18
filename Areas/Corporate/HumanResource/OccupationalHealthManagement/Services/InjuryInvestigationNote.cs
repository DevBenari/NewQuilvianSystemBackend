using System.Text.Json;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services
{
    /// <summary>Lokasi dan hasil investigasi kecelakaan kerja, disimpan terenkripsi sebagai JSON (PLAN-REPAIR-051 M5).</summary>
    public sealed class InjuryInvestigationNote
    {
        public string? Location { get; set; }
        public string? RootCauseAnalysis { get; set; }
        public string? CapaRecommendation { get; set; }
        public List<string> InvestigatorNames { get; set; } = new();

        public static InjuryInvestigationNote Parse(string? text)
        {
            if (string.IsNullOrWhiteSpace(text) || !text.TrimStart().StartsWith('{')) return new InjuryInvestigationNote();
            try
            {
                return JsonSerializer.Deserialize<InjuryInvestigationNote>(text) ?? new InjuryInvestigationNote();
            }
            catch (JsonException)
            {
                return new InjuryInvestigationNote();
            }
        }
    }
}

using System.Text.Json;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services
{
    /// <summary>
    /// Isi catatan rahasia laporan tertusuk jarum (PLAN-REPAIR-051 M3). Disimpan terenkripsi sebagai JSON, sehingga catatan
    /// laporan awal tidak tertimpa saat dokter mencatat obat pencegahan, dan jam pemberian obat tersimpan apa adanya.
    /// </summary>
    public sealed class NeedleStickClinicalNote
    {
        public string? Report { get; set; }
        public DateTime? PepStartedAt { get; set; }
        public string? PepRegimen { get; set; }
        public string? DoctorNotes { get; set; }
        public string? DoctorRegistrationNumber { get; set; }
        public bool? BaselineBloodSampleTaken { get; set; }

        public string ToJson() => JsonSerializer.Serialize(this);

        /// <summary>Catatan lama berupa kalimat biasa dibaca sebagai <see cref="Report"/>.</summary>
        public static NeedleStickClinicalNote Parse(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new NeedleStickClinicalNote();
            if (text.TrimStart().StartsWith('{'))
            {
                try
                {
                    return JsonSerializer.Deserialize<NeedleStickClinicalNote>(text) ?? new NeedleStickClinicalNote { Report = text };
                }
                catch (JsonException)
                {
                    return new NeedleStickClinicalNote { Report = text };
                }
            }

            return new NeedleStickClinicalNote { Report = text };
        }
    }
}

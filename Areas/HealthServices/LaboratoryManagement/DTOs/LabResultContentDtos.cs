using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs
{
    /// <summary>
    /// Isi hasil skema 1 (<c>LAB-API-v1</c> <c>r55</c> 50.3). <b>Tepat satu</b> dari tiga bagian terisi,
    /// sesuai disiplin sasaran. Disimpan sebagai JSON <c>{"schema": 1, …}</c> pada usulan dan versi koreksi.
    /// </summary>
    public class LabResultContent
    {
        /// <summary>Bagian Patologi Klinik.</summary>
        public LabClinicalPathologyResultContent? ClinicalPathology { get; set; }

        /// <summary>Bagian Mikrobiologi.</summary>
        public LabMicrobiologyResultContent? Microbiology { get; set; }

        /// <summary>Bagian Patologi Anatomi.</summary>
        public LabPathologyResultContent? Pathology { get; set; }
    }

    /// <summary>Isi hasil Patologi Klinik — angka <b>atau</b> pilihan, pada batas nilai asli hasil itu.</summary>
    public class LabClinicalPathologyResultContent
    {
        /// <summary>Nilai angka, bila bentuk hasilnya angka.</summary>
        public decimal? ResultNumeric { get; set; }

        /// <summary>Pilihan hasil milik batas nilai asli, bila bentuk hasilnya pilihan.</summary>
        public Guid? ResultOptionId { get; set; }

        /// <summary>Kualifikasi hasil. Simpan hasil Patologi Klinik tidak menerimanya, sehingga wajib kosong.</summary>
        public LabResultQualifier? ResultQualifier { get; set; }

        /// <summary>Hanya respons — nama pilihan, diisi server.</summary>
        public string? ResultOptionLabel { get; set; }

        /// <summary>Hanya respons — satuan saat hasil diisi, diisi server.</summary>
        public string? ResultUnit { get; set; }
    }

    /// <summary>Isi hasil Mikrobiologi — status temuan beserta himpunan isolat pengganti utuh.</summary>
    public class LabMicrobiologyResultContent
    {
        /// <summary>Wajib. Status temuan.</summary>
        public LabMicrobiologyFinding? MicrobiologyFinding { get; set; }

        /// <summary>Jenis biakan.</summary>
        public LabCultureType? CultureType { get; set; }

        /// <summary>Metode uji kepekaan.</summary>
        public LabSusceptibilityMethod? SusceptibilityMethod { get; set; }

        /// <summary>Pengganti utuh himpunan isolat; boleh kosong.</summary>
        public List<LabResultContentIsolate> Isolates { get; set; } = [];
    }

    /// <summary>Satu isolat pada isi hasil Mikrobiologi.</summary>
    public class LabResultContentIsolate
    {
        /// <summary>Organisme aktif.</summary>
        public Guid LabOrganismId { get; set; }

        /// <summary>Salah bila kuman ditemukan tetapi tidak diuji kepekaannya.</summary>
        public bool IsSusceptibilityTested { get; set; } = true;

        /// <summary>Catatan analis.</summary>
        public string? Note { get; set; }

        /// <summary>Baris kepekaan antibiotik.</summary>
        public List<LabResultContentSusceptibility> Susceptibilities { get; set; } = [];

        /// <summary>Hanya respons — nama organisme, diisi server.</summary>
        public string? OrganismName { get; set; }

        /// <summary>Hanya respons — penanda kritis isolat, diisi server.</summary>
        public bool? IsCritical { get; set; }
    }

    /// <summary>Satu baris kepekaan antibiotik pada isolat.</summary>
    public class LabResultContentSusceptibility
    {
        /// <summary>Antibiotik aktif; sekali per isolat.</summary>
        public Guid LabAntibioticId { get; set; }

        /// <summary>Nilai MIC pada metode dilusi.</summary>
        public decimal? Concentration { get; set; }

        /// <summary>Wajib bila kadar terisi.</summary>
        public Guid? ConcentrationUnitId { get; set; }

        /// <summary>Lebar zona hambat (mm); nol sah.</summary>
        public int? ZoneDiameterMm { get; set; }

        /// <summary>Interpretasi. Bila kosong, server menghitungnya dari zona terhadap breakpoint.</summary>
        public LabSusceptibilityResult? Result { get; set; }

        /// <summary>Ditentukan server: apakah interpretasi berbeda dari hitungan breakpoint.</summary>
        public bool IsResultOverridden { get; set; }

        /// <summary>Wajib bila interpretasi berbeda dari hitungan sistem.</summary>
        public string? ResultOverrideReason { get; set; }

        /// <summary>Catatan analis.</summary>
        public string? Note { get; set; }

        /// <summary>Hanya respons — nama antibiotik, diisi server.</summary>
        public string? AntibioticName { get; set; }
    }

    /// <summary>Isi laporan Patologi Anatomi — tingkat temuan, nilai parameter, kondisi kritis.</summary>
    public class LabPathologyResultContent
    {
        /// <summary>Wajib. Tingkat temuan.</summary>
        public LabPathologyFindingStatus? FindingStatus { get; set; }

        /// <summary>Nilai parameter; parameter wajib harus terisi.</summary>
        public List<LabResultContentPathologyValue> Values { get; set; } = [];

        /// <summary>Kondisi kritis berlaku; wajib bila temuan Kritis dan daftar kondisi berlaku tidak kosong.</summary>
        public List<Guid> CriticalConditionIds { get; set; } = [];
    }

    /// <summary>Satu nilai parameter laporan Patologi Anatomi.</summary>
    public class LabResultContentPathologyValue
    {
        /// <summary>Parameter yang berlaku bagi kategori pesanan.</summary>
        public Guid LabPathologyParameterId { get; set; }

        /// <summary>Isi; kosong atau hanya spasi berarti belum diisi.</summary>
        public string? Value { get; set; }
    }
}

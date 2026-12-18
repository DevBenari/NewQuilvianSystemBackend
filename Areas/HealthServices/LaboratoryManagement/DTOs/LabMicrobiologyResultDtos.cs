using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs
{
    /// <summary>
    /// Mengisi hasil Mikrobiologi berstruktur — status temuan beserta <b>seluruh</b> isolat
    /// dan kepekaannya sekaligus (<c>LAB-API-v1</c> <c>r24</c> bagian 19.2, diperluas
    /// <c>r27</c> bagian 22.2).
    ///
    /// <b>Satu PUT utuh, bukan endpoint terpisah per isolat.</b> Isolat dan kepekaannya adalah
    /// <i>isi</i> sebuah hasil, bukan benda yang berdiri sendiri. Endpoint terpisah akan
    /// membuat separuh hasil dapat tersimpan tanpa separuh lainnya — dan itu persis batas
    /// konsistensi yang dilindungi aggregate.
    ///
    /// <b>Empat hal sengaja TIDAK diterima:</b> nama organisme, nama antibiotik, kandungan
    /// cakram, dan rentang breakpoint. Keempatnya <b>diturunkan server</b> dari data induk
    /// lalu disimpan sebagai snapshot. Menerimanya berarti mengizinkan hasil menyebut kuman
    /// yang tidak ada di daftar mana pun, atau breakpoint yang tidak pernah disahkan siapa pun.
    /// </summary>
    public class LabMicrobiologyResultRequest
    {
        /// <summary><b>Wajib</b> (<c>VAL-103</c>). Normal, Positif, atau Negatif.</summary>
        public LabMicrobiologyFinding? MicrobiologyFinding { get; set; }

        /// <summary>Kapan pemeriksaannya dikerjakan. Tidak boleh masa depan (<c>VAL-89</c>).</summary>
        public DateTime? ExaminedAt { get; set; }

        /// <summary>Kualifikasi yang dicetak — <c>Definitif</c> atau <c>Sementara</c>.</summary>
        public LabResultQualifier? ResultQualifier { get; set; }

        /// <summary>Jenis biakan — menentukan kata pada label cetak.</summary>
        public LabCultureType? CultureType { get; set; }

        /// <summary>Metode uji — menentukan kolom mana yang berlaku.</summary>
        public LabSusceptibilityMethod? SusceptibilityMethod { get; set; }

        /// <summary>
        /// Boleh <b>kosong</b> — nol pertumbuhan adalah hasil yang sah (<c>AC-111</c>).
        /// </summary>
        public List<LabMicrobiologyIsolateRequest> Isolates { get; set; } = [];
    }

    /// <summary>Satu organisme yang ditemukan pada biakan.</summary>
    public class LabMicrobiologyIsolateRequest
    {
        /// <summary><b>Wajib</b>, menunjuk organisme yang aktif (<c>VAL-85</c>).</summary>
        public Guid LabOrganismId { get; set; }

        /// <summary>
        /// Bernilai salah untuk kuman yang ditemukan tetapi <b>tidak diuji</b> kepekaannya
        /// (<c>LAB-DEC-126</c>). Isolat seperti itu tidak boleh punya baris kepekaan
        /// (<c>VAL-117</c>).
        /// </summary>
        public bool IsSusceptibilityTested { get; set; } = true;

        /// <summary>Catatan analis, maksimal 500.</summary>
        public string? Note { get; set; }

        public List<LabIsolateSusceptibilityRequest> Susceptibilities { get; set; } = [];
    }

    /// <summary>Satu antibiotik yang diujikan terhadap satu isolat.</summary>
    public class LabIsolateSusceptibilityRequest
    {
        /// <summary><b>Wajib</b>, menunjuk antibiotik yang aktif (<c>VAL-86</c>).</summary>
        public Guid LabAntibioticId { get; set; }

        /// <summary>Nilai MIC pada metode dilusi.</summary>
        public decimal? Concentration { get; set; }

        /// <summary><b>Wajib bila <c>Concentration</c> terisi</b> (<c>VAL-112</c>).</summary>
        public Guid? ConcentrationUnitId { get; set; }

        /// <summary>
        /// Lebar zona hambat pada metode difusi. <b><c>0</c> adalah nilai sah</b>; kosong
        /// berarti belum diukur (<c>VAL-116</c>, <c>LAB-DEC-128</c>).
        /// </summary>
        public int? ZoneDiameterMm { get; set; }

        /// <summary>
        /// <b>Opsional sejak <c>r27</c>.</b> Bila kosong, server menghitungnya dari zona
        /// terhadap breakpoint. Menjadi <b>wajib</b> ketika breakpoint belum disetel
        /// (<c>VAL-114</c>).
        /// </summary>
        public LabSusceptibilityResult? Result { get; set; }

        /// <summary>
        /// <b>Wajib bila nilai yang dikirim berbeda dari hitungan sistem</b>
        /// (<c>VAL-113</c>). Penimpaan dibuka sebab resistensi intrinsik menuntut penilaian
        /// di luar rumus.
        /// </summary>
        public string? ResultOverrideReason { get; set; }

        /// <summary>Catatan analis, maksimal 500.</summary>
        public string? Note { get; set; }
    }

    /// <summary>Hasil Mikrobiologi yang tersimpan, dibaca utuh.</summary>
    public class LabMicrobiologyResultResponse
    {
        public Guid LabExaminationId { get; set; }

        public Guid LabOrderId { get; set; }

        public string? ProcedureName { get; set; }

        public LabMicrobiologyFinding? MicrobiologyFinding { get; set; }

        public LabResultQualifier? ResultQualifier { get; set; }

        public LabCultureType? CultureType { get; set; }

        public LabSusceptibilityMethod? SusceptibilityMethod { get; set; }

        public DateTime? ExaminedAt { get; set; }

        public DateTime? ResultEnteredAt { get; set; }

        /// <summary>Nama analis, diturunkan dari pencatat (<c>LAB-DEC-105</c>).</summary>
        public Guid? ResultEnteredByUserId { get; set; }

        /// <summary>
        /// Nama analis yang tercetak, diturunkan dari <see cref="ResultEnteredByUserId"/>
        /// (<c>LAB-DEC-105</c>).
        ///
        /// <b>Ia nol dapat dikirim pemanggil.</b> Ruas yang dapat dikirim adalah ruas yang
        /// dapat dipalsukan, sedangkan nama analis adalah pertanyaan audit — bukan pertanyaan
        /// tampilan (<c>AC-168</c>).
        /// </summary>
        public string? AnalystName { get; set; }

        /// <summary>
        /// Kapan bahan meninggalkan tubuh pasien — dari <c>LabSpecimen.CollectedAt</c>
        /// (<c>LAB-DEC-096</c>).
        ///
        /// <b>Berbeda dari <see cref="PrintReceivedAt"/>, dan perbedaannya bermakna klinis.</b>
        /// Bahan yang diambil Senin dan baru diterima Rabu tetap efektif hari Senin
        /// (<c>LAB-DEC-118</c>).
        /// </summary>
        public DateTime? EffectiveAt { get; set; }

        /// <summary>Dari <c>FinalizedAt</c> (<c>LAB-DEC-096</c>). Kosong selama belum final.</summary>
        public DateTime? IssuedAt { get; set; }

        /// <summary><c>FinalizedAt != null</c>.</summary>
        public bool IsFinalized { get; set; }

        /// <summary>Berapa kali penulisan hasil dibuka kembali (<c>LAB-DEC-097</c>).</summary>
        public int ReopenCount { get; set; }

        /// <summary><c>ConsultedAt != null</c> (<c>LAB-DEC-106</c>).</summary>
        public bool IsConsulted { get; set; }

        /// <summary>Nama pihak yang dikonsultasi. Kosong selama belum ada konsultasi.</summary>
        public string? ConsultedToName { get; set; }

        public DateTime? ConsultedAt { get; set; }

        // =============================================================
        // Ruas cetak — r27 bagian 22.3
        // =============================================================

        /// <summary>Nomor yang tercetak pada kolom <c>No. Lab</c> (<c>LAB-DEC-117</c>).</summary>
        public string? LabReportNumber { get; set; }

        /// <summary>
        /// <c>Tanggal Terima</c> pada cetakan — waktu penerimaan <b>fisik</b> specimen
        /// (<c>LAB-DEC-118</c>).
        /// </summary>
        public DateTime? PrintReceivedAt { get; set; }

        /// <summary><c>Tanggal Selesai</c> pada cetakan — dari <c>FinalizedAt</c>.</summary>
        public DateTime? PrintCompletedAt { get; set; }

        /// <summary>Label konsultan disiplin ini, dari pengaturan (<c>LAB-DEC-119</c>).</summary>
        public string? ConsultantLabel { get; set; }

        /// <summary>
        /// Nama konsultan yang tercetak. <b>Bukan pemegang wewenang klinis</b> — dua peran
        /// berbeda (<c>LAB-DEC-119</c>).
        /// </summary>
        public string? ConsultantName { get; set; }

        /// <summary>Kalimat penjelas baku disiplin ini (<c>LAB-DEC-127</c>).</summary>
        public string? StandingNote { get; set; }

        /// <summary>
        /// <c>Petugas Otorisasi</c> — nama <b>perilis</b> (<c>LAB-DEC-120</c>, <c>r35</c> 30.3).
        /// Kosong sampai hasil dirilis. Tidak pernah diisi dari pencetak atau penulis hasil:
        /// dokumen akan menyebut pihak yang salah sebagai pengesah.
        /// </summary>
        public string? AuthorizingOfficerName { get; set; }

        /// <summary>
        /// <c>Validasi oleh</c> — nama <b>pemvalidasi</b> (<c>r35</c> 30.3). Kosong sampai hasil
        /// divalidasi. Tidak boleh orang yang sama dengan perilis kecuali pengecualian
        /// <c>LAB-DEC-003</c> tercatat — lihat <see cref="ReleaseExceptionMarker"/>.
        /// </summary>
        public string? ValidatedByName { get; set; }

        /// <summary>
        /// Keadaan turunan — <c>NotEntered</c>, <c>Draft</c>, <c>Final</c>, <c>Validated</c>,
        /// <c>Released</c> — rumus yang sama dengan halaman hasil Patologi Klinik (<c>r34</c> 29.3).
        /// Hasil <i>Sementara</i> yang Final tetap <c>Final</c>: kualifikasi bukan keadaan.
        /// </summary>
        public string ResultStatus { get; set; } = string.Empty;

        public DateTime? ValidatedAt { get; set; }

        public Guid? ValidatedByUserId { get; set; }

        /// <summary>Jabatan pemvalidasi saat memvalidasi — snapshot, tidak berubah bila ia pindah jabatan.</summary>
        public string? ValidatedByPositionName { get; set; }

        /// <summary><i>"Divalidasi oleh pengisi sendiri — {nama} — {alasan}"</i>; kosong bila bukan pengecualian.</summary>
        public string? ValidationExceptionMarker { get; set; }

        public DateTime? ReleasedAt { get; set; }

        public Guid? ReleasedByUserId { get; set; }

        /// <summary>Jabatan perilis saat merilis — snapshot.</summary>
        public string? ReleasedByPositionName { get; set; }

        /// <summary><i>"Dirilis oleh pemvalidasi sendiri — {nama} — {alasan}"</i>; kosong bila bukan pengecualian.</summary>
        public string? ReleaseExceptionMarker { get; set; }

        /// <summary>
        /// Apakah pemeriksaan ini memakai set bakteri (<c>LAB-DEC-125</c>). Layar memakainya
        /// untuk memutuskan apakah bagian isolat ditampilkan sama sekali.
        /// </summary>
        public bool UsesSusceptibilitySet { get; set; }

        /// <summary>
        /// Benar bila <see cref="ReleasedAt"/> terisi (<c>r35</c> 30.3). Ruas ini ada supaya pemanggil
        /// tidak perlu menyimpulkan bahwa Final sama dengan rilis.
        /// </summary>
        public bool IsReleased { get; set; }

        /// <summary>
        /// Penanda kritis pemeriksaan yang tersimpan saat hasil terakhir disimpan (<c>r53</c> 48.7,
        /// <c>INV-100</c>): menyala bila satu isolat atau satu baris kepekaan kritis menurut aturan yang
        /// disetujui dan berlaku saat itu.
        /// </summary>
        public bool IsCritical { get; set; }

        /// <summary><c>None</c>, <c>MicrobiologyIsolate</c>, atau <c>MicrobiologySusceptibility</c>.</summary>
        public string CriticalSource { get; set; } = "None";

        /// <summary>
        /// Saat penanda dinilai. Penanda isolat dan baris di bawah dinilai pada waktu ini, bukan saat
        /// dibaca. Kosong bila hasilnya belum pernah disimpan sejak <c>S5</c> — seluruh penanda isolat
        /// dan baris lalu bernilai salah.
        /// </summary>
        public DateTime? CriticalEvaluatedAt { get; set; }

        /// <summary>Kejadian kritis hasil ini (<c>r53</c> 48.7); kosong bila belum dirilis atau tidak kritis.</summary>
        public LabCriticalEventMarkerResponse? CriticalEvent { get; set; }

        /// <summary>
        /// Ada tidaknya aturan nilai kritis yang berlaku sama sekali (<c>LAB-DEC-103</c>
        /// butir 5) — pada <see cref="CriticalEvaluatedAt"/>, atau saat ini bila hasil belum dinilai.
        ///
        /// <b>Bukan ruas hiasan.</b> Tanpa ia, layar tidak dapat membedakan <i>"tidak ada
        /// yang kritis"</i> dari <i>"belum ada aturannya"</i> — keduanya terlihat persis
        /// sama: nol penanda menyala. Layar <b>wajib</b> menyatakan keadaan kedua secara
        /// terbaca, bukan diam.
        /// </summary>
        public bool CriticalRuleAvailable { get; set; }

        public List<LabMicrobiologyIsolateResponse> Isolates { get; set; } = [];

        /// <summary>
        /// Ringkasan koreksi sesudah rilis (<c>r55</c> 50.6): versi berlaku, pengajuan terbuka, dan boleh tidaknya
        /// pengguna ini mengajukan koreksi beserta sebabnya.
        /// </summary>
        public LabResultCorrectionSummary? Correction { get; set; }
    }

    /// <summary>Satu isolat beserta antibiogramnya.</summary>
    public class LabMicrobiologyIsolateResponse
    {
        public Guid Id { get; set; }

        public Guid LabOrganismId { get; set; }

        /// <summary>Snapshot — nama sebagaimana berlaku saat isolat dicatat.</summary>
        public string? OrganismName { get; set; }

        public bool IsSusceptibilityTested { get; set; }

        /// <summary>
        /// Isolat kritis begitu teridentifikasi: kumannya cocok aturan <i>hanya kuman</i> yang
        /// berlaku pada <c>criticalEvaluatedAt</c> (<c>LAB-DEC-336</c>, <c>AC-414</c>), ada atau tanpa
        /// uji kepekaan.
        /// </summary>
        public bool IsCritical { get; set; }

        /// <summary>
        /// Apakah organisme ini punya sedikitnya satu rentang breakpoint yang berlaku.
        ///
        /// <b>Bernilai salah berarti interpretasinya memang perlu diketik</b> — bukan berarti
        /// sistem gagal. Tanpa ruas ini keduanya terlihat persis sama pada layar.
        /// </summary>
        public bool BreakpointAvailable { get; set; }

        public string? Note { get; set; }

        public List<LabIsolateSusceptibilityResponse> Susceptibilities { get; set; } = [];
    }

    /// <summary>Satu baris antibiogram.</summary>
    public class LabIsolateSusceptibilityResponse
    {
        public Guid Id { get; set; }

        public Guid LabAntibioticId { get; set; }

        /// <summary>Snapshot nama antibiotik.</summary>
        public string? AntibioticName { get; set; }

        /// <summary>Snapshot kandungan cakram — kolom <c>UG</c> pada cetakan.</summary>
        public int? DiscContentUg { get; set; }

        /// <summary>Snapshot batas bawah — bagian kolom <c>R-S</c> pada cetakan.</summary>
        public int? BreakpointLowerMm { get; set; }

        /// <summary>Snapshot batas atas.</summary>
        public int? BreakpointUpperMm { get; set; }

        public decimal? Concentration { get; set; }

        public Guid? ConcentrationUnitId { get; set; }

        public string? ConcentrationUnitSymbol { get; set; }

        public int? ZoneDiameterMm { get; set; }

        /// <summary>Hitungan sistem saat baris disimpan. Kosong bila breakpoint tidak ada.</summary>
        public LabSusceptibilityResult? ComputedResult { get; set; }

        /// <summary>Nilai yang berlaku dan yang dicetak.</summary>
        public LabSusceptibilityResult Result { get; set; }

        public bool IsResultOverridden { get; set; }

        /// <summary>
        /// Apakah baris ini tergolong kritis menurut aturan berantibiotik/berinterpretasi
        /// (<c>LAB-DEC-103</c>, <c>LAB-DEC-336</c>).
        ///
        /// <b>Dinilai pada <c>criticalEvaluatedAt</c> pemeriksaan, bukan saat dibaca</b> (<c>r53</c>
        /// 48.8, <c>INV-101</c>): aturan yang disetujui atau dipensiunkan sesudah hasil disimpan tidak
        /// mengubah penanda baris ini. Aturan <i>hanya kuman</i> menandai isolatnya, bukan baris ini.
        ///
        /// <b>Bernilai salah TIDAK berarti aman</b> bila
        /// <c>LabMicrobiologyResultResponse.CriticalRuleAvailable</c> juga salah — itu berarti
        /// aturannya belum disetel sama sekali.
        /// </summary>
        public bool IsCritical { get; set; }

        public string? ResultOverrideReason { get; set; }

        public string? Note { get; set; }
    }
}

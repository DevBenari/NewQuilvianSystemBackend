namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs
{
    /// <summary>
    /// Penyaring daftar kerja dan daftar pantau keterlambatan cito.
    ///
    /// Keduanya memakai bentuk penyaring yang sama supaya layar tidak perlu mempelajari dua
    /// aturan berbeda untuk dua daftar yang bersebelahan.
    /// </summary>
    public class LabWorklistPagedQuery
    {
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 20;

        /// <summary>Menyaring per disiplin pesanan. Kosong berarti seluruhnya.</summary>
        public string? Discipline { get; set; }

        /// <summary>
        /// Menampilkan hanya pekerjaan cito. Tidak berlaku pada daftar pantau keterlambatan,
        /// yang memang seluruhnya cito.
        /// </summary>
        public bool? OnlyCito { get; set; }

        /// <summary>Pencarian bebas pada kode dan nama pemeriksaan serta barcode wadah.</summary>
        public string? Search { get; set; }
    }

    /// <summary>
    /// Satu baris daftar kerja — satu <b>pemeriksaan</b> yang belum selesai, bukan satu pesanan.
    ///
    /// Satuannya pemeriksaan karena sejak <c>LAB-DEC-026</c> kesegeraan melekat di situ: satu
    /// pesanan dapat memuat Kalium cito dan Kolesterol biasa, dan hanya Kalium yang naik ke
    /// urutan atas (<c>AC-39</c>).
    /// </summary>
    public class LabWorklistItemResponse
    {
        public Guid ExaminationId { get; set; }

        public Guid LabOrderId { get; set; }

        public Guid SpecimenId { get; set; }

        public string? SpecimenBarcode { get; set; }

        public Guid EncounterId { get; set; }

        public Guid ProcedureId { get; set; }

        public string? ProcedureCode { get; set; }

        public string? ProcedureName { get; set; }

        public string? Discipline { get; set; }

        /// <summary><c>Routine</c> atau <c>Cito</c>.</summary>
        public string Urgency { get; set; } = string.Empty;

        public DateTime? UrgencyMarkedAt { get; set; }

        public bool IsDuplo { get; set; }

        public string ExaminationStatus { get; set; } = string.Empty;

        /// <summary>
        /// Kapan pemeriksaannya dikerjakan, dan kapan hasilnya diketik (<c>r22</c>).
        ///
        /// <b>Tanpa keduanya, daftar kerja tidak dapat membedakan pemeriksaan yang sudah diisi
        /// dari yang belum</b> — dan analis akan mengetik ulang hasil yang sudah ada tanpa satu
        /// pun tanda.
        ///
        /// Keduanya <b>waktu, bukan status</b>. Disiplin <c>r21</c> tetap berlaku: yang dikirim
        /// adalah apa yang tercatat, bukan apa yang terjadi berikutnya.
        /// </summary>
        public DateTime? ExaminedAt { get; set; }

        public DateTime? ResultEnteredAt { get; set; }

        public string SpecimenStatus { get; set; } = string.Empty;

        /// <summary>Waktu pesanan masuk. Inilah dasar urutan di antara sesama tingkat kesegeraan.</summary>
        public DateTime? RequestedAt { get; set; }

        /// <summary>Waktu wadah dinyatakan layak. Kosong selama belum diputuskan.</summary>
        public DateTime? ChargeEligibleAt { get; set; }
    }

    /// <summary>
    /// Satu baris daftar pantau keterlambatan cito.
    ///
    /// Keterlambatan dihitung <b>sejak wadah dinyatakan layak</b> (<c>FR-04.3</c>), bukan sejak
    /// pesanan dibuat: sebelum bahannya dinyatakan layak, laboratorium belum punya apa-apa untuk
    /// dikerjakan dan tidak adil dihitung terlambat.
    /// </summary>
    public class LabCitoOverdueResponse
    {
        public Guid ExaminationId { get; set; }

        public Guid LabOrderId { get; set; }

        public Guid SpecimenId { get; set; }

        public string? SpecimenBarcode { get; set; }

        public Guid EncounterId { get; set; }

        public Guid ProcedureId { get; set; }

        public string? ProcedureCode { get; set; }

        public string? ProcedureName { get; set; }

        public string? Discipline { get; set; }

        public DateTime? RequestedAt { get; set; }

        /// <summary>Titik mulai perhitungan keterlambatan.</summary>
        public DateTime ChargeEligibleAt { get; set; }

        /// <summary>Batas waktu penyelesaian cito yang berlaku, dalam menit. Kosong bila belum diatur.</summary>
        public int? CitoTurnaroundMinutes { get; set; }

        /// <summary>Saat pekerjaan ini seharusnya sudah selesai. Kosong bila batas waktunya belum diatur.</summary>
        public DateTime? DeadlineAt { get; set; }

        /// <summary>Kelebihan waktu dalam menit. Kosong bila batas waktunya belum diatur.</summary>
        public int? OverdueMinutes { get; set; }

        /// <summary>
        /// Salah bila jenis pemeriksaan ini belum punya batas waktu cito (<c>VAL-39</c>). Baris
        /// seperti itu <b>tidak</b> dianggap terlambat, tetapi tetap ditampilkan agar kepala
        /// instalasi tahu ada data induk yang belum lengkap.
        /// </summary>
        public bool HasCitoTurnaround { get; set; }

        /// <summary>Keterangan bagi pengguna. Terisi pada baris <c>VAL-39</c>.</summary>
        public string? Note { get; set; }
    }

    /// <summary>
    /// Penyaring antrean validasi dan rilis (<c>LAB-API-v1</c> <c>r34</c> 29.4, <c>r35</c> 30.4).
    /// Mewarisi penyaring daftar kerja. Ruas <see cref="LabWorklistPagedQuery.Discipline"/> <b>dibaca</b>
    /// sejak <c>r35</c>: <c>ClinicalPathology</c>, <c>Microbiology</c>, atau kosong = keduanya;
    /// <c>AnatomicalPathology</c>, angka, atau nilai lain → <c>422</c> <c>VAL-145</c>.
    /// </summary>
    public class LabValidationQueueQuery : LabWorklistPagedQuery
    {
        /// <summary>
        /// <b>Wajib</b> (<c>VAL-139</c>): <c>AwaitingValidation</c> — Final, belum divalidasi;
        /// <c>AwaitingRelease</c> — tervalidasi, belum dirilis.
        /// </summary>
        public string? Stage { get; set; }
    }

    /// <summary>
    /// Satu hasil yang menunggu pemvalidasi atau perilis. Satuannya pemeriksaan, sama dengan daftar
    /// kerja — kecuali Patologi Anatomi: satu butir per <b>laporan</b> (<c>r52</c> 47.4).
    /// </summary>
    public class LabValidationQueueItemResponse
    {
        /// <summary>Kosong pada butir Patologi Anatomi — satuannya laporan, bukan pemeriksaan.</summary>
        public Guid? ExaminationId { get; set; }

        /// <summary>Terisi hanya pada butir Patologi Anatomi (<c>r52</c> 47.4).</summary>
        public Guid? PathologyReportId { get; set; }

        public Guid LabOrderId { get; set; }

        /// <summary>
        /// <c>ClinicalPathology</c>, <c>Microbiology</c>, atau <c>AnatomicalPathology</c> — dibaca sama
        /// dengan tindakan validasi: disiplin order, lalu katalog pemeriksaan bagi order lama.
        /// </summary>
        public string? Discipline { get; set; }

        /// <summary>
        /// Kualifikasi hasil Mikrobiologi — <c>Definitive</c> atau kosong. Hasil <c>Preliminary</c> tidak
        /// pernah masuk antrean (21.10 butir 4). Selalu kosong bagi Patologi Klinik.
        /// </summary>
        public string? ResultQualifier { get; set; }

        public string? OrderNumber { get; set; }

        public Guid EncounterId { get; set; }

        public string? PatientName { get; set; }

        public string? MedicalRecordNumber { get; set; }

        /// <summary>Butir Patologi Anatomi: nama pemeriksaan terhitung pesanan, dipisah koma, urut pemesanan.</summary>
        public string? ProcedureName { get; set; }

        /// <summary>
        /// Penanda kritis (S5, 37.10 butir 4) — butir kritis diurutkan paling atas. Butir PK/Mikro: penanda
        /// tersimpan pemeriksaan (dinilai saat simpan hasil dari batas kritis/aturan yang disetujui dan
        /// berlaku saat itu). Butir Patologi Anatomi: tingkat temuan laporan <c>Critical</c>.
        /// </summary>
        public bool IsCritical { get; set; }

        /// <summary><c>Routine</c> atau <c>Cito</c>. Butir Patologi Anatomi cito bila salah satu pemeriksaannya cito.</summary>
        public string Urgency { get; set; } = string.Empty;

        /// <summary><c>Final</c> pada tahap validasi, <c>Validated</c> pada tahap rilis — turunan yang sama dengan halaman hasil.</summary>
        public string ResultStatus { get; set; } = string.Empty;

        /// <summary><c>Normal</c>, <c>Low</c>, <c>High</c>, atau <c>OutOfReference</c> — penghitung yang sama dengan halaman hasil.</summary>
        public string? ReferenceFlag { get; set; }

        public DateTime? FinalizedAt { get; set; }

        public DateTime? ValidatedAt { get; set; }

        /// <summary>Nama pemvalidasi — terisi pada tahap rilis.</summary>
        public string? ValidatedByName { get; set; }

        /// <summary>Sejak kapan menunggu: <c>finalizedAt</c> pada tahap validasi, <c>validatedAt</c> pada tahap rilis.</summary>
        public DateTime? WaitingSince { get; set; }
    }
}

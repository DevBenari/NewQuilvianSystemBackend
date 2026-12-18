using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums
{
    /// <summary>
    /// Disiplin laboratorium yang menaungi sebuah pesanan, sesuai <c>LAB-DEC-025</c>.
    ///
    /// Ketiganya berjalan sejajar dengan daftar pasien dan alur hasilnya masing-masing:
    /// Patologi Klinik, Patologi Anatomi, dan Mikrobiologi. Bank Darah sengaja tidak ada di
    /// sini karena tetap berada di luar scope modul.
    ///
    /// Nilai ini melekat pada pesanan sejak dibuat dan tidak berpindah sesudahnya
    /// (<c>INV-21</c>); penegakannya ada pada <c>LabOrderConfiguration</c>.
    /// </summary>
    public enum LabDiscipline
    {
        /// <summary>Patologi Klinik — darah, urin, feses, kimia klinik, hematologi, imunologi.</summary>
        [Display(Name = "Clinical Pathology")]
        ClinicalPathology = 1,

        /// <summary>Patologi Anatomi — makroskopik, mikroskopik, dan kesimpulan.</summary>
        [Display(Name = "Anatomical Pathology")]
        AnatomicalPathology = 2,

        /// <summary>Mikrobiologi — organisme, sensitivitas antibiotik, laporan R/I/S.</summary>
        [Display(Name = "Microbiology")]
        Microbiology = 3
    }

    /// <summary>
    /// Siklus hidup pesanan laboratorium sesuai <c>RJ-BIL-GATE-DEC-003</c>.
    ///
    /// Seluruh nilai berasal dari requirement yang sudah dikunci pemilik; tidak ada status yang
    /// ditambahkan atas inisiatif implementasi.
    /// </summary>
    public enum LabOrderStatus
    {
        [Display(Name = "Draft")]
        Draft = 1,

        [Display(Name = "Requested")]
        Requested = 2,

        [Display(Name = "Accepted")]
        Accepted = 3,

        [Display(Name = "In Process")]
        InProcess = 4,

        [Display(Name = "Completed")]
        Completed = 5,

        [Display(Name = "On Hold")]
        OnHold = 6,

        [Display(Name = "Cancel Requested")]
        CancelRequested = 7,

        [Display(Name = "Cancelled")]
        Cancelled = 8,

        /// <summary>
        /// Pesanan sudah dikonfirmasi petugas laboratorium, beserta dokter pemeriksanya
        /// (<c>LAB-DEC-061</c>, <c>LAB-STATE-v1</c> <c>r3</c> bagian 1a).
        ///
        /// Pada alur kerja status ini berdiri <b>antara</b> <see cref="Requested"/> dan
        /// <see cref="Accepted"/>. Angkanya sengaja <b>9</b>, bukan 3: nilai enum ini
        /// dipersistensi sebagai <c>integer</c> pada kolom <c>OrderStatus</c>, sehingga
        /// menyisipkannya di tengah akan mengubah arti setiap pesanan yang sudah tersimpan.
        /// Urutan alur kerja ditentukan matriks transisi, bukan oleh urutan angkanya.
        ///
        /// Jalur <see cref="Requested"/> ke <see cref="Accepted"/> <b>tidak dicabut</b>:
        /// pesanan yang tidak pernah dikonfirmasi tetap dapat berjalan.
        /// </summary>
        [Display(Name = "Confirmed")]
        Confirmed = 9
    }

    /// <summary>
    /// Siklus hidup sampel laboratorium sesuai <c>RJ-BIL-GATE-DEC-003</c>.
    ///
    /// <see cref="Received"/> dan <see cref="Accepted"/> sengaja dibedakan: sampel yang sudah
    /// sampai di laboratorium belum tentu dinyatakan layak periksa, dan hanya penetapan layak
    /// yang menjadi milestone kelayakan tagih.
    /// </summary>
    public enum LabSpecimenStatus
    {
        [Display(Name = "Planned")]
        Planned = 1,

        [Display(Name = "Collected")]
        Collected = 2,

        [Display(Name = "Received")]
        Received = 3,

        [Display(Name = "Accepted")]
        Accepted = 4,

        [Display(Name = "Rejected")]
        Rejected = 5,

        [Display(Name = "Recollection Required")]
        RecollectionRequired = 6,

        [Display(Name = "Cancelled")]
        Cancelled = 7,

        [Display(Name = "On Hold")]
        OnHold = 8
    }

    /// <summary>
    /// Siklus hidup satu pemeriksaan terpesan sesuai <c>LAB-STATE-v1</c> r2 bagian 3
    /// (<c>LAB-DEC-024</c>).
    ///
    /// Status ini <b>sebagian besar mengikuti wadah penopangnya</b> dan bukan sesuatu yang
    /// dipindahkan petugas satu per satu. Wadah yang dinyatakan layak membuat seluruh
    /// pemeriksaan di atasnya menjadi <see cref="ChargeEligible"/>; wadah yang ditolak membuat
    /// seluruhnya <see cref="Voided"/>. Satu-satunya perpindahan yang dilakukan langsung oleh
    /// petugas adalah pembatalan.
    ///
    /// <see cref="Voided"/> dan <see cref="Cancelled"/> adalah status terminal.
    ///
    /// Status hasil — <c>Pending</c>, <c>InProcess</c>, <c>Completed</c>, <c>Validated</c>,
    /// <c>Released</c> — sengaja <b>tidak</b> ada di sini. Slice hasil masih tertahan
    /// <c>LAB-SIGN-001</c>, dan menambahkan statusnya lebih dulu berarti menjanjikan perilaku
    /// yang belum diputuskan pihak klinis.
    /// </summary>
    public enum LabExaminationStatus
    {
        /// <summary>Sudah dipesan dan menunggu wadah penopangnya diputuskan.</summary>
        [Display(Name = "Ordered")]
        Ordered = 1,

        /// <summary>Wadah penopangnya dinyatakan layak, sehingga pemeriksaan ini sah ditagihkan.</summary>
        [Display(Name = "Charge Eligible")]
        ChargeEligible = 2,

        /// <summary>Gugur bersama wadah penopangnya yang ditolak.</summary>
        [Display(Name = "Voided")]
        Voided = 3,

        /// <summary>Dibatalkan petugas berwenang.</summary>
        [Display(Name = "Cancelled")]
        Cancelled = 4
    }

    /// <summary>
    /// Tingkat kesegeraan satu pemeriksaan terpesan sesuai <c>LAB-DEC-026</c>.
    ///
    /// Kesegeraan melekat pada <b>pemeriksaan</b>, bukan pada pesanan. Satu pesanan boleh
    /// memuat pemeriksaan cito dan pemeriksaan biasa sekaligus — dan itu memang keadaan yang
    /// lazim: dokter meminta elektrolit segera sementara profil lipid pasien yang sama dapat
    /// menunggu. Menyimpannya di tingkat pesanan akan memaksa seluruh isi pesanan ikut
    /// diperlakukan cito, lalu menenggelamkan pemeriksaan yang benar-benar mendesak.
    ///
    /// Setiap penandaan menyimpan waktu dan pelakunya pada baris pemeriksaan
    /// (<c>LAB-STATE-v1</c> r2 bagian 2).
    /// </summary>
    public enum LabExaminationUrgency
    {
        /// <summary>Biasa — mengikuti antrean normal laboratorium.</summary>
        [Display(Name = "Routine")]
        Routine = 1,

        /// <summary>Cito — didahulukan, dan tunduk pada batas waktu penyelesaiannya.</summary>
        [Display(Name = "Cito")]
        Cito = 2
    }

    /// <summary>
    /// Sebab pengambilan ulang sampel.
    ///
    /// Nilai ini menentukan siapa yang menanggung akibatnya: kesalahan internal rumah sakit
    /// tidak boleh otomatis menambah tanggungan pasien, sedangkan sebab kondisi pasien atau
    /// sebab eksternal memerlukan alasan dan otorisasi sebelum tagihan baru dipertimbangkan.
    /// Keputusan finansialnya tetap milik Billing, bukan Laboratorium.
    /// </summary>
    public enum LabRecollectionCause
    {
        [Display(Name = "Internal Hospital Error")]
        InternalHospitalError = 1,

        [Display(Name = "Patient or Specimen Condition")]
        PatientOrSpecimenCondition = 2,

        [Display(Name = "External Cause")]
        ExternalCause = 3
    }

    /// <summary>
    /// Jenis peristiwa pada Laporan Pembatalan (<c>LAB-DEC-238</c>, <c>INV-58</c>, <c>BE-LAB-99</c>): satu baris
    /// per peristiwa <c>Order.Cancel</c> atau <c>Examination.Cancel</c>. Pembatalan wadah bukan baris laporan.
    /// Tanpa nilai bawaan — kosong pada penyaring berarti keduanya.
    /// </summary>
    public enum LabCancellationKind
    {
        /// <summary>Seluruh pesanan dibatalkan — riwayat <c>Order.Cancel</c>.</summary>
        [Display(Name = "Order")]
        Order = 1,

        /// <summary>Satu pemeriksaan dibatalkan sendiri — riwayat <c>Examination.Cancel</c>.</summary>
        [Display(Name = "Examination")]
        Examination = 2
    }

    /// <summary>
    /// Objek yang berpindah status pada satu baris riwayat.
    /// </summary>
    public enum LabTransitionScope
    {
        [Display(Name = "Lab Order")]
        LabOrder = 1,

        [Display(Name = "Lab Specimen")]
        LabSpecimen = 2,

        /// <summary>
        /// Yang berpindah adalah satu pemeriksaan terpesan, bukan wadah yang menopangnya.
        ///
        /// Dibutuhkan sejak <c>LAB-DEC-026</c> memindahkan penanda cito dan duplo ke tingkat
        /// pemeriksaan: satu pesanan dapat memuat Kalium cito dan Kolesterol biasa sekaligus,
        /// sehingga riwayatnya pun harus dapat menunjuk pemeriksaan yang mana.
        /// </summary>
        [Display(Name = "Lab Examination")]
        LabExamination = 3
    }

    /// <summary>
    /// Bentuk hasil sebuah pemeriksaan laboratorium sesuai <c>LAB-DEC-027</c> (BR-23),
    /// menggantikan <c>LAB-DEC-021</c> yang hanya mengenal dua bentuk.
    ///
    /// Tepat satu dari empat, ditetapkan sejak batas nilainya dibuat (<c>INV-24</c>):
    /// <see cref="Numeric"/> memakai batas normal dan batas kritis berupa angka beserta
    /// satuannya; <see cref="Choice"/> memakai daftar pilihan yang sah pada
    /// <c>LabValueOption</c> dan tidak menerima pengetikan bebas (AC-28);
    /// <see cref="MicrobiologyStructured"/> dan <see cref="PathologyNarrative"/> menyimpan
    /// hasilnya di luar entity ini dan <b>nol</b> dapat dinilai kritis lewat batas nilai.
    ///
    /// <b>Nilai 1 dan 2 TIDAK BOLEH bergeser</b> (<c>AC-101</c>). Baris
    /// <c>LabValueBound</c> yang sudah ada menyimpannya sebagai angka, dan menggesernya akan
    /// mengubah arti data yang sudah tersimpan tanpa satu pun galat terlihat.
    /// </summary>
    public enum LabResultForm
    {
        /// <summary>Hasil angka — misalnya Kalium 3,5–5,1 mmol/L.</summary>
        [Display(Name = "Numeric")]
        Numeric = 1,

        /// <summary>Hasil pilihan terbatas — misalnya Protein urin: Negatif, +1, +2, +3, +4.</summary>
        [Display(Name = "Choice")]
        Choice = 2,

        /// <summary>
        /// Mikrobiologi berstruktur — status temuan pada pemeriksaan ini, lalu isolat beserta
        /// baris kepekaan antibiotiknya pada tabel tersendiri.
        /// </summary>
        [Display(Name = "Microbiology Structured")]
        MicrobiologyStructured = 3,

        /// <summary>
        /// Narasi Patologi Anatomi — laporannya melekat pada <b>pesanan</b>, bukan pada
        /// pemeriksaan (<c>LAB-DEC-085</c>), sehingga entity ini hanya menandai bentuknya.
        /// </summary>
        [Display(Name = "Pathology Narrative")]
        PathologyNarrative = 4
    }

    /// <summary>
    /// Penanda rujukan sebuah hasil Patologi Klinik (<c>LAB-FE-015</c>, <c>LAB-API-v1</c>
    /// <c>r33</c> 28.3). <b>Tidak disimpan</b> — dihitung dari batas nilai yang berlaku saat
    /// hasil disimpan, bukan batas hari ini.
    ///
    /// <see cref="Low"/> dan <see cref="High"/> hanya bagi hasil angka. Hasil pilihan tidak
    /// punya arah, sehingga pilihan yang ditandai di luar rujukan menjadi
    /// <see cref="OutOfReference"/>.
    ///
    /// <b>Nilai kritis sengaja tidak ada.</b> Itu <c>S5</c>; menambahkannya lebih dulu membuat
    /// layar menampilkan penanda yang nol dihitung.
    /// </summary>
    public enum LabReferenceFlag
    {
        [Display(Name = "Normal")]
        Normal = 1,

        [Display(Name = "Low")]
        Low = 2,

        [Display(Name = "High")]
        High = 3,

        [Display(Name = "Out Of Reference")]
        OutOfReference = 4
    }

    // =====================================================================
    // Validasi dan rilis — S4 (02-backend-architecture.md 20.4, BE-LAB-70)
    //
    // Kelima enum di bawah TIDAK disimpan. BE-LAB-70 hanya mendeklarasikannya; pemakainya lahir
    // pada BE-LAB-72 (resolver kewenangan) dan BE-LAB-73..77 (tindakan, respons, antrean).
    // =====================================================================

    /// <summary>Jenis kewenangan klinis yang diminta dari pembaca kredensial Human Resource.</summary>
    public enum LabPrivilegeKind
    {
        [Display(Name = "Validation")]
        Validation = 1,

        [Display(Name = "Release")]
        Release = 2
    }

    /// <summary>
    /// Satu sebab penolakan kewenangan yang terbaca oleh pengguna (<c>AC-233</c>). Resolver
    /// menolak bila data kewenangan kosong — fail-closed, bukan jalur pintas.
    /// </summary>
    public enum LabPrivilegeDenial
    {
        [Display(Name = "No Workforce Profile")]
        NoWorkforceProfile = 1,

        [Display(Name = "Not Appointed")]
        NotAppointed = 2,

        [Display(Name = "Pending Approval")]
        PendingApproval = 3,

        [Display(Name = "Not Yet Effective")]
        NotYetEffective = 4,

        [Display(Name = "Expired")]
        Expired = 5,

        [Display(Name = "Suspended")]
        Suspended = 6,

        [Display(Name = "Revoked")]
        Revoked = 7,

        [Display(Name = "Clinical Service Blocked")]
        ClinicalServiceBlocked = 8
    }

    /// <summary>
    /// Keadaan hasil satu pemeriksaan untuk ruas respons <c>resultStatus</c>. <b>Diturunkan</b>
    /// dari <c>ResultEnteredAt</c>, <c>FinalizedAt</c>, <c>ValidatedAt</c>, dan
    /// <c>ReleasedAt</c> setiap kali dibaca — <b>tidak pernah disimpan</b> (<c>LAB-DEC-080</c>).
    /// </summary>
    public enum LabResultStatus
    {
        [Display(Name = "Not Entered")]
        NotEntered = 1,

        [Display(Name = "Draft")]
        Draft = 2,

        [Display(Name = "Final")]
        Final = 3,

        [Display(Name = "Validated")]
        Validated = 4,

        [Display(Name = "Released")]
        Released = 5
    }

    /// <summary>
    /// Kemajuan hasil satu order untuk ruas respons <c>resultProgress</c>. Diturunkan, tidak
    /// disimpan — label <i>Selesai</i> hanya bila seluruh pemeriksaan tidak batal sudah dirilis
    /// (<c>LAB-DEC-135</c>, <c>AC-199</c>).
    /// </summary>
    public enum LabOrderResultProgress
    {
        [Display(Name = "In Progress")]
        InProgress = 1,

        [Display(Name = "All Released")]
        AllReleased = 2
    }

    /// <summary>Tahap antrean validasi — penyaring, tidak disimpan.</summary>
    public enum LabValidationQueueStage
    {
        [Display(Name = "Awaiting Validation")]
        AwaitingValidation = 1,

        [Display(Name = "Awaiting Release")]
        AwaitingRelease = 2
    }

    /// <summary>
    /// Status temuan sebuah pemeriksaan Mikrobiologi berstruktur (<c>LAB-DEC-113</c>).
    ///
    /// <b>Daftar ini sengaja TERPISAH dari <see cref="LabPathologyFindingStatus"/>.</b>
    /// Keduanya menjawab pertanyaan yang berbeda: <see cref="Positive"/> berarti <i>ada
    /// pertumbuhan kuman</i> — itu temuan; sedangkan <c>NeedsAttention</c> pada Patologi
    /// Anatomi adalah <i>penilaian kegawatan</i>. Disatukan, Patologi Anatomi mendapat nilai
    /// <see cref="Positive"/> yang nol artinya bagi laporan jaringan, dan Mikrobiologi
    /// mendapat <c>NeedsAttention</c> yang <b>bertabrakan</b> dengan penanda kritis
    /// <c>LAB-DEC-103</c> — dua tempat menyatakan hal yang sama, dan nol aturan menentukan
    /// mana yang menang.
    ///
    /// <b>Ia status TEMUAN, bukan status lifecycle.</b> Nol status hasil disimpan oleh bentuk
    /// ini (<c>LAB-DEC-080</c>, <c>INV-29</c>).
    /// </summary>
    public enum LabMicrobiologyFinding
    {
        /// <summary>Normal — nol temuan yang menuntut perhatian khusus.</summary>
        [Display(Name = "Normal")]
        Normal = 1,

        /// <summary>Positif — ada pertumbuhan kuman pada biakan.</summary>
        [Display(Name = "Positive")]
        Positive = 2,

        /// <summary>Negatif — nol pertumbuhan. Ini hasil yang <b>sah</b>, bukan hasil kosong.</summary>
        [Display(Name = "Negative")]
        Negative = 3
    }

    /// <summary>
    /// Hasil uji kepekaan satu antibiotik terhadap satu isolat, sesuai BR-23.
    ///
    /// Sejak <c>LAB-DEC-123</c>, nilai ini <b>dihitung</b> dari lebar zona hambat terhadap
    /// rentang breakpoint — di bawah batas bawah menjadi <see cref="Resistant"/>, di dalam
    /// rentang menjadi <see cref="Intermediate"/>, di atas batas atas menjadi
    /// <see cref="Sensitive"/>. Analis tetap boleh menimpanya dengan alasan tercatat, sebab
    /// <b>resistensi intrinsik</b> menuntut penilaian di luar rumus.
    /// </summary>
    public enum LabSusceptibilityResult
    {
        /// <summary>Resistant — kuman kebal terhadap antibiotik itu.</summary>
        [Display(Name = "Resistant")]
        Resistant = 1,

        /// <summary>Intermediate — kepekaan berada di antara, perlu pertimbangan dosis.</summary>
        [Display(Name = "Intermediate")]
        Intermediate = 2,

        /// <summary>Sensitive — kuman peka, antibiotik itu diperkirakan bekerja.</summary>
        [Display(Name = "Sensitive")]
        Sensitive = 3
    }

    /// <summary>
    /// Kualifikasi hasil yang <b>dicetak</b> pada baris <c>HASIL YANG DIPEROLEH</c>
    /// (<c>LAB-DEC-114</c>, bukti <c>LAB-EVD-005</c> dan <c>LAB-EVD-006</c>).
    ///
    /// <b>Ia nilai tersimpan, bukan kesimpulan.</b> Menurunkannya dari ada tidaknya catatan
    /// konsultasi ditolak: itu menyimpulkan bahwa <i>dikonsultasikan</i> sama dengan
    /// <i>definitif</i>, dan bukti nol menyatakan itu. Pada biakan yang dibaca bertahap selama
    /// berhari-hari, hasil <see cref="Preliminary"/> yang sudah dikonsultasikan sangat mungkin
    /// ada.
    /// </summary>
    public enum LabResultQualifier
    {
        /// <summary>Definitif — hasil akhir. Tercetak sebagai <c>DEFINITIF</c>.</summary>
        [Display(Name = "Definitive")]
        Definitive = 1,

        /// <summary>Sementara — hasil belum akhir, biakan masih dibaca.</summary>
        [Display(Name = "Preliminary")]
        Preliminary = 2
    }

    /// <summary>
    /// Jenis biakan sebuah pemeriksaan Mikrobiologi (<c>LAB-DEC-116</c>, <c>LAB-DEC-124</c>).
    ///
    /// <b>Ia menentukan KATA pada label cetak, bukan bentuk tabelnya.</b> Bakteri tercetak
    /// sebagai <c>IDENTITAS</c>; jamur tercetak sebagai <c>HASIL BIAKAN JAMUR</c> beserta
    /// <c>HASIL RESISTENSI ANTIJAMUR</c>. Bentuk tabelnya ditentukan
    /// <see cref="LabSusceptibilityMethod"/>, dan <b>keduanya bebas satu sama lain</b> —
    /// kultur jamur pun dapat diuji dengan difusi cakram.
    ///
    /// <b>Nullable pada entity</b>, dan itu disengaja: <c>LAB-OPEN-039</c> masih menyisakan
    /// bentuk cetak yang belum pernah dilihat, dan menambah nilai enum jauh lebih murah
    /// daripada membongkar kolom wajib.
    /// </summary>
    public enum LabCultureType
    {
        /// <summary>Biakan bakteri.</summary>
        [Display(Name = "Bacterial")]
        Bacterial = 1,

        /// <summary>Biakan jamur.</summary>
        [Display(Name = "Fungal")]
        Fungal = 2
    }

    /// <summary>
    /// Metode uji kepekaan (<c>LAB-DEC-124</c>).
    ///
    /// <b>Ia menentukan BENTUK tabel dan kolom mana yang berlaku</b>, bukan katanya:
    /// <see cref="DiscDiffusion"/> memakai kandungan cakram, rentang breakpoint, dan lebar
    /// zona; <see cref="Dilution"/> memakai nilai MIC beserta satuannya.
    /// </summary>
    public enum LabSusceptibilityMethod
    {
        /// <summary>Difusi cakram — hasilnya lebar zona hambat dalam milimeter.</summary>
        [Display(Name = "Disc Diffusion")]
        DiscDiffusion = 1,

        /// <summary>Dilusi — hasilnya nilai MIC beserta satuannya.</summary>
        [Display(Name = "Dilution")]
        Dilution = 2
    }

    /// <summary>
    /// Pembatas jenis kelamin sebuah baris batas nilai sesuai <c>LAB-DEC-018</c> (BR-14).
    ///
    /// Satu jenis pemeriksaan boleh punya beberapa baris batas yang dibedakan menurut jenis
    /// kelamin dan kelompok umur — Hemoglobin pria dewasa, wanita dewasa, dan anak berdiri
    /// sebagai tiga baris terpisah (AC-24).
    /// </summary>
    public enum LabGenderScope
    {
        /// <summary>Berlaku untuk semua jenis kelamin.</summary>
        [Display(Name = "All")]
        All = 1,

        /// <summary>Berlaku untuk pasien laki-laki saja.</summary>
        [Display(Name = "Male")]
        Male = 2,

        /// <summary>Berlaku untuk pasien perempuan saja.</summary>
        [Display(Name = "Female")]
        Female = 3
    }

    /// <summary>
    /// Daur hidup pengajuan perubahan batas kritis sesuai <c>LAB-DEC-023</c> (BR-19) dan
    /// <c>LAB-STATE-v1</c> r2 bagian 4.
    ///
    /// Batas normal boleh diubah kepala instalasi dan langsung berlaku. Batas kritis tidak:
    /// ia menentukan pada angka berapa seorang pasien dianggap terancam, dan itu penilaian
    /// klinis. Karena itu perubahannya berhenti sebagai pengajuan sampai pihak berwenang
    /// memutuskan, dan selama itu batas yang berlaku <b>tidak berubah sama sekali</b>.
    ///
    /// <see cref="Approved"/>, <see cref="Rejected"/>, dan <see cref="Withdrawn"/> adalah
    /// status terminal; memutuskan ulang pengajuan yang sudah terminal ditolak <c>409</c>.
    /// Penegakan transisi beserta larangan menyetujui pengajuan sendiri adalah pekerjaan
    /// service pada <c>BE-LAB-05</c>.
    /// </summary>
    public enum LabBoundChangeStatus
    {
        /// <summary>Diajukan kepala instalasi dan menunggu keputusan pihak klinis.</summary>
        [Display(Name = "Submitted")]
        Submitted = 1,

        /// <summary>Disetujui; batas kritis yang baru mulai berlaku.</summary>
        [Display(Name = "Approved")]
        Approved = 2,

        /// <summary>Ditolak pihak klinis; batas lama tetap berlaku.</summary>
        [Display(Name = "Rejected")]
        Rejected = 3,

        /// <summary>Ditarik oleh pengajunya sendiri sebelum diputuskan.</summary>
        [Display(Name = "Withdrawn")]
        Withdrawn = 4
    }

    /// <summary>
    /// Keadaan satu baris pemeriksaan terpesan (<c>LAB-DEC-057</c>).
    ///
    /// Menjawab pertanyaan yang selama ini tidak dapat dijawab: dari seluruh pemeriksaan yang
    /// diminta untuk pasien ini, mana yang <b>sudah masuk wadah</b> dan mana yang masih
    /// menunggu. Sebelum ada entity terpesan, pemeriksaan baru muncul bersamaan dengan wadahnya,
    /// sehingga yang belum berwadah tidak tercatat di mana pun.
    /// </summary>
    public enum LabOrderedProcedureStatus
    {
        /// <summary>Sudah dipesan, belum masuk wadah mana pun.</summary>
        [Display(Name = "Ordered")]
        Ordered = 1,

        /// <summary>Sudah dikerjakan dari sebuah wadah; baris pemeriksaannya sudah terbentuk.</summary>
        [Display(Name = "Fulfilled")]
        Fulfilled = 2,

        /// <summary>Dibatalkan sebelum sempat masuk wadah.</summary>
        [Display(Name = "Cancelled")]
        Cancelled = 3
    }

    /// <summary>
    /// Tingkat temuan sebuah laporan Patologi Anatomi sesuai <c>LAB-DEC-094</c>.
    ///
    /// <b>Ini NILAI, bukan status lifecycle, dan perbedaannya menentukan.</b> Ia menyatakan
    /// seberapa berbahaya temuannya bagi pasien — bukan sudah sampai mana laporannya diproses.
    /// <c>INV-36</c> menegakkan bahwa laporan Patologi Anatomi <b>nol</b> punya status lifecycle;
    /// selesai-tidaknya dibaca dari <c>FinalizedAt</c>, sebuah fakta yang tercatat, bukan sebuah
    /// janji tentang apa berikutnya.
    ///
    /// <b>Penggolongannya manual, bukan hasil evaluasi angka.</b> Berbeda dari Patologi Klinik
    /// yang menilai kritis dengan membandingkan hasil terhadap <c>LabValueBound</c>, di sini
    /// patolog yang memutuskannya sendiri — narasi diagnostik nol punya batas atas dan bawah
    /// (<c>LAB-EVD-003</c> Klarifikasi Q14).
    ///
    /// <b>Nilainya sensitif.</b> Ia menyatakan tingkat bahaya pasien, sehingga dilarang masuk
    /// logger dan dilarang muncul pada layar non-klinis (<c>LAB-PERM-v1</c> rev 7 bagian 9.5).
    ///
    /// <b>Yang TIDAK diurus enum ini:</b> pelaporan nilai kritis beserta alurnya tetap milik
    /// <c>S5</c>. Nilai <see cref="Critical"/> di sini mencatat penilaian patolog, dan <b>nol</b>
    /// memicu alur pelaporan apa pun.
    /// </summary>
    public enum LabPathologyFindingStatus
    {
        /// <summary>Normal — nol temuan yang menuntut perhatian khusus.</summary>
        [Display(Name = "Normal")]
        Normal = 1,

        /// <summary>Perlu Perhatian — temuan bermakna yang belum tergolong kritis.</summary>
        [Display(Name = "Needs Attention")]
        NeedsAttention = 2,

        /// <summary>Kritis — temuan yang menuntut tindakan segera, dinilai patolog secara manual.</summary>
        [Display(Name = "Critical")]
        Critical = 3
    }

    /// <summary>
    /// Dasar penanda kritis pada satu baris pemeriksaan (<c>LAB-DC-088</c>, <c>S5</c>).
    /// <see cref="None"/> berarti baris itu tidak kritis — termasuk seluruh hasil yang dirilis
    /// sebelum <c>S5</c> berlaku (peralihan BR-161 butir 10).
    /// </summary>
    public enum LabCriticalFlagSource
    {
        /// <summary>Tidak kritis, atau belum pernah dinilai.</summary>
        [Display(Name = "None")]
        None = 0,

        /// <summary>Angka PK di luar batas kritis bawah/atas yang berlaku.</summary>
        [Display(Name = "Clinical Pathology Numeric")]
        ClinicalPathologyNumeric = 1,

        /// <summary>Pilihan PK yang ditandai kritis.</summary>
        [Display(Name = "Clinical Pathology Option")]
        ClinicalPathologyOption = 2,

        /// <summary>Kuman pada isolat cocok dengan aturan kritis MB yang berlaku.</summary>
        [Display(Name = "Microbiology Isolate")]
        MicrobiologyIsolate = 3,

        /// <summary>Hasil uji kepekaan cocok dengan aturan kritis MB yang berlaku.</summary>
        [Display(Name = "Microbiology Susceptibility")]
        MicrobiologySusceptibility = 4
    }

    /// <summary>
    /// Keadaan kejadian kritis (<c>LAB-STATE-v1</c> <c>r15</c> 17.2). <b>Hanya di respons</b> —
    /// diturunkan saat dibaca dari laporan baca ulang, eskalasi, dan <c>DueAt</c> tingkat 1; tidak
    /// pernah disimpan.
    /// </summary>
    public enum LabCriticalEventState
    {
        /// <summary>Dibuka, belum lewat batas waktu tingkat 1 (atau tanpa batas waktu).</summary>
        [Display(Name = "Open")]
        Open = 1,

        /// <summary>Waktu melewati <c>DueAt</c> tingkat 1 dan belum ada eskalasi tercatat.</summary>
        [Display(Name = "Overdue")]
        Overdue = 2,

        /// <summary>Sedikitnya satu eskalasi tercatat, belum ada laporan baca ulang.</summary>
        [Display(Name = "Escalated")]
        Escalated = 3,

        /// <summary>Laporan baca ulang tercatat (<c>INV-92</c>).</summary>
        [Display(Name = "Resolved")]
        Resolved = 4
    }

    /// <summary>
    /// Keadaan persetujuan batas kritis PK satu batas nilai (<c>LAB-DEC-334</c>,
    /// <c>LAB-DEC-335</c>; <c>LAB-API-v1</c> <c>r53</c> 48.6). Dihitung saat dibaca dari riwayat
    /// bertanggal berlaku, tidak disimpan.
    /// </summary>
    public enum LabCriticalApprovalState
    {
        /// <summary>Batas nilai ini tidak punya batas kritis maupun pilihan bertanda kritis.</summary>
        [Display(Name = "None")]
        None = 0,

        /// <summary>
        /// Ada batas kritis tersimpan yang belum pernah disetujui, misalnya nilai yang diisi saat
        /// batas dibuat sebelum <c>S5</c>. Nilai itu tidak menandai hasil sampai disahkan.
        /// </summary>
        [Display(Name = "Unapproved")]
        Unapproved = 1,

        /// <summary>Seluruh batas kritis yang tersimpan sudah disetujui dan sedang berlaku.</summary>
        [Display(Name = "Approved")]
        Approved = 2,

        /// <summary>Ada perubahan yang sudah disetujui dan baru berlaku pada tanggal mendatang.</summary>
        [Display(Name = "Scheduled")]
        Scheduled = 3
    }

    /// <summary>
    /// Jenis perubahan sebuah nilai keselamatan yang diajukan (<c>LAB-DEC-335</c>): setelan batas
    /// waktu, kondisi kritis PA, dan aturan kritis MB memakai pola pengajuan yang sama.
    /// </summary>
    public enum LabSafetyChangeKind
    {
        /// <summary>Menambah baris baru.</summary>
        [Display(Name = "Add")]
        Add = 1,

        /// <summary>Menggantikan baris yang berlaku; yang lama berakhir saat pengganti berlaku.</summary>
        [Display(Name = "Replace")]
        Replace = 2,

        /// <summary>Memensiunkan baris yang berlaku tanpa pengganti.</summary>
        [Display(Name = "Retire")]
        Retire = 3
    }

    /// <summary>Peran penerima satu percobaan pemberitahuan kejadian kritis.</summary>
    public enum LabCriticalRecipientRole
    {
        /// <summary>Dokter pemesan pemeriksaan.</summary>
        [Display(Name = "Ordering Doctor")]
        OrderingDoctor = 1,

        /// <summary>DPJP pasien rawat inap.</summary>
        [Display(Name = "DPJP")]
        Dpjp = 2,

        /// <summary>Penerima tingkat eskalasi dari setelan batas waktu.</summary>
        [Display(Name = "Escalation Level")]
        EscalationLevel = 3,

        /// <summary>Kontak WhatsApp yang dicatat petugas secara manual.</summary>
        [Display(Name = "Manual WhatsApp")]
        ManualWhatsApp = 4
    }

    /// <summary>Saluran percobaan pemberitahuan kejadian kritis.</summary>
    public enum LabCriticalNotificationChannel
    {
        /// <summary>Notifikasi di dalam aplikasi lewat layanan notifikasi SDM.</summary>
        [Display(Name = "In App")]
        InApp = 1,

        /// <summary>WhatsApp yang dikirim petugas sendiri; sistem hanya mencatat.</summary>
        [Display(Name = "WhatsApp Manual")]
        WhatsAppManual = 2
    }

    /// <summary>Hasil satu percobaan pemberitahuan kejadian kritis.</summary>
    public enum LabCriticalNotificationOutcome
    {
        /// <summary>Belum dicoba atau menunggu kirim ulang.</summary>
        [Display(Name = "Pending")]
        Pending = 0,

        /// <summary>Terkirim.</summary>
        [Display(Name = "Sent")]
        Sent = 1,

        /// <summary>Penerima tidak punya akun aplikasi; tidak dicoba ulang.</summary>
        [Display(Name = "No Account")]
        NoAccount = 2,

        /// <summary>Gagal; akan dicoba ulang sesuai jadwal.</summary>
        [Display(Name = "Failed")]
        Failed = 3,

        /// <summary>Gagal sampai batas percobaan; berhenti dicoba.</summary>
        [Display(Name = "Gave Up")]
        GaveUp = 4,

        /// <summary>
        /// Dihentikan karena kejadiannya digantikan koreksi hasil (<c>S6-1</c>, <c>INV-110</c>);
        /// tidak dicoba ulang.
        /// </summary>
        [Display(Name = "Superseded")]
        Superseded = 5
    }

    /// <summary>Cara nilai kritis dilaporkan langsung kepada penerima (laporan baca ulang).</summary>
    public enum LabCriticalReportChannel
    {
        /// <summary>Telepon.</summary>
        [Display(Name = "Telephone")]
        Telephone = 1,

        /// <summary>Tatap muka.</summary>
        [Display(Name = "In Person")]
        InPerson = 2,

        /// <summary>Cara lain; keterangannya wajib diisi.</summary>
        [Display(Name = "Other")]
        Other = 3
    }

    /// <summary>Jenis penerima pada satu tingkat setelan batas waktu kejadian kritis.</summary>
    public enum LabCriticalSlaRecipientKind
    {
        /// <summary>Pemegang jabatan pada departemen tertentu.</summary>
        [Display(Name = "Position")]
        Position = 1,

        /// <summary>Satu pengguna tertentu.</summary>
        [Display(Name = "User")]
        User = 2
    }

    /// <summary>
    /// Keadaan satu versi hasil beku (<c>S6-1</c>, <c>LAB-DC-101</c>). Tepat satu versi
    /// <see cref="Current"/> per pemeriksaan atau laporan; perubahan hanya satu arah.
    /// </summary>
    public enum LabResultVersionStatus
    {
        /// <summary>Versi yang berlaku — isinya sama dengan kolom hasil saat ini.</summary>
        [Display(Name = "Current")]
        Current = 1,

        /// <summary>Digantikan versi koreksi berikutnya.</summary>
        [Display(Name = "Superseded")]
        Superseded = 2
    }

    /// <summary>Asal satu versi hasil beku (<c>S6-1</c>).</summary>
    public enum LabResultVersionOrigin
    {
        /// <summary>Isi rilis pertama — hanya versi 1, disalin saat koreksi pertama disetujui.</summary>
        [Display(Name = "First Release")]
        FirstRelease = 1,

        /// <summary>Lahir dari pengajuan koreksi yang disetujui — versi 2 dan seterusnya.</summary>
        [Display(Name = "Correction")]
        Correction = 2
    }
}

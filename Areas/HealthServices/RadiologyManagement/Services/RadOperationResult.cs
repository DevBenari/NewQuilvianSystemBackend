namespace QuilvianSystemBackend.Areas.HealthServices.RadiologyManagement.Services
{
    /// <summary>
    /// Jenis hasil satu tindakan radiologi.
    ///
    /// <see cref="SafetyBlocked"/> dan <see cref="PolicyNotConfigured"/> sengaja dipisah dari
    /// <see cref="Validation"/>. Ketiganya sama-sama menolak permintaan, tetapi menuntut
    /// tindakan yang sama sekali berbeda: yang pertama menuntut petugas menyelesaikan gerbang
    /// keselamatannya, yang kedua menuntut admin menetapkan aturannya lebih dulu, dan yang
    /// ketiga menuntut permintaannya diperbaiki. Meleburnya menjadi satu <c>400</c> akan
    /// membuat petugas mencari kesalahan pada tempat yang salah — dan pada radiologi, mencari
    /// di tempat yang salah biasanya berakhir dengan mencari jalan pintas.
    /// </summary>
    public enum RadOperationResultKind
    {
        Success = 1,
        Validation = 2,
        NotFound = 3,
        Conflict = 4,
        SafetyBlocked = 5,
        PolicyNotConfigured = 6,

        /// <summary>
        /// Pelakunya memang tidak boleh melakukan tindakan itu — bukan karena isian yang salah
        /// dan bukan karena keadaan data.
        ///
        /// Dipisahkan dari <see cref="Validation"/> karena tidak ada satu pun perbaikan isian
        /// yang dapat menolong: yang salah adalah siapa yang menekan tombolnya. Contoh yang
        /// menjadi alasan keberadaannya, dari <c>RAD-DEC-005</c>: admin yang menyusun sebuah
        /// aturan keselamatan tidak boleh mengesahkan aturannya sendiri.
        /// </summary>
        Forbidden = 7,

        /// <summary>
        /// Bentuk permintaannya benar, tetapi aturan bisnis menolaknya — <c>422</c> pada
        /// <c>RAD-API-001</c> bagian 4.
        ///
        /// Contohnya menyusun aturan keselamatan yang menunjuk alat yang sudah dipensiunkan.
        /// Tidak ada yang salah pada isiannya; yang salah adalah keadaan data yang dirujuknya.
        /// </summary>
        BusinessRule = 8
    }

    /// <summary>
    /// Hasil satu tindakan radiologi beserta kode dan pesannya.
    ///
    /// Kode galat dipakai frontend untuk membedakan keadaan; pesannya untuk dibaca manusia.
    /// Keduanya wajib ada — kode tanpa pesan tidak dapat ditampilkan, pesan tanpa kode tidak
    /// dapat diperiksa oleh test.
    /// </summary>
    public sealed class RadOperationResult<T>
    {
        private RadOperationResult(RadOperationResultKind kind)
        {
            Kind = kind;
        }

        public RadOperationResultKind Kind { get; private init; }

        public T? Value { get; private init; }

        public string? ErrorCode { get; private init; }

        public string? ErrorMessage { get; private init; }

        public bool IsSuccess => Kind == RadOperationResultKind.Success;

        public static RadOperationResult<T> Success(T value) =>
            new(RadOperationResultKind.Success) { Value = value };

        public static RadOperationResult<T> Validation(string code, string message) =>
            new(RadOperationResultKind.Validation) { ErrorCode = code, ErrorMessage = message };

        public static RadOperationResult<T> NotFound(string code, string message) =>
            new(RadOperationResultKind.NotFound) { ErrorCode = code, ErrorMessage = message };

        public static RadOperationResult<T> Conflict(string code, string message) =>
            new(RadOperationResultKind.Conflict) { ErrorCode = code, ErrorMessage = message };

        public static RadOperationResult<T> Forbidden(string code, string message) =>
            new(RadOperationResultKind.Forbidden) { ErrorCode = code, ErrorMessage = message };

        public static RadOperationResult<T> BusinessRule(string code, string message) =>
            new(RadOperationResultKind.BusinessRule) { ErrorCode = code, ErrorMessage = message };

        public static RadOperationResult<T> SafetyBlocked(string code, string message) =>
            new(RadOperationResultKind.SafetyBlocked) { ErrorCode = code, ErrorMessage = message };

        public static RadOperationResult<T> PolicyNotConfigured(string code, string message) =>
            new(RadOperationResultKind.PolicyNotConfigured)
            {
                ErrorCode = code,
                ErrorMessage = message
            };

        /// <summary>Meneruskan kegagalan dari langkah lain apa adanya (jenis, kode, pesan).</summary>
        public static RadOperationResult<T> From<TOther>(RadOperationResult<TOther> failure) =>
            new(failure.Kind) { ErrorCode = failure.ErrorCode, ErrorMessage = failure.ErrorMessage };
    }

    /// <summary>Kode galat radiologi yang dipakai lintas lapisan.</summary>
    public static class RadErrorCodes
    {
        public const string OrderNotFound = "RAD_ORDER_NOT_FOUND";
        public const string StudyNotFound = "RAD_STUDY_NOT_FOUND";
        public const string ModalityNotFound = "RAD_MODALITY_NOT_FOUND";
        public const string InvalidTransition = "RAD_INVALID_TRANSITION";
        public const string ConcurrencyConflict = "RAD_CONCURRENCY_CONFLICT";

        /* ---------------------------------------------------------------- *
         * Pemberi instruksi pesanan rawat inap — BE-RWI-104, RWI-DEC-153
         * ---------------------------------------------------------------- */

        /// <summary>Perawat membuat pesanan rawat inap tanpa memilih dokter pemberi instruksi (VAL-DOK-46).</summary>
        public const string InstructingDoctorRequired = "RAD_INSTRUCTING_DOCTOR_REQUIRED";

        /// <summary>Dokter pemberi instruksi tidak bertugas atas pasien (VAL-DOK-47).</summary>
        public const string InstructingDoctorNotAssigned = "RAD_INSTRUCTING_DOCTOR_NOT_ASSIGNED";

        /// <summary>Pengguna bukan dokter pemberi instruksi pesanan (VAL-DOK-50).</summary>
        public const string NotInstructingDoctor = "RAD_NOT_INSTRUCTING_DOCTOR";

        /// <summary>Status verifikasi instruksi bukan Pending (VAL-DOK-50a).</summary>
        public const string InstructionNotPending = "RAD_INSTRUCTION_NOT_PENDING";

        /// <summary>Akun tanpa tautan dokter meminta daftar tunggu verifikasi.</summary>
        public const string DoctorNotIdentified = "RAD_DOCTOR_NOT_IDENTIFIED";

        /// <summary>Identitas pasien, kunjungan, pemeriksaan, atau modalitas belum diverifikasi.</summary>
        public const string IdentityNotVerified = "RAD_IDENTITY_NOT_VERIFIED";

        /// <summary>Ada butir keselamatan wajib yang belum dijawab atau dijawab gagal.</summary>
        public const string SafetyGateNotCleared = "RAD_SAFETY_GATE_NOT_CLEARED";

        /// <summary>
        /// Belum ada satu pun aturan keselamatan aktif untuk modalitas ini.
        ///
        /// Ini **bukan** kesalahan petugas dan bukan kesalahan data pasien. Ia berarti kebijakan
        /// keselamatannya memang belum ditetapkan, dan sistem menolak melanjutkan karena
        /// meloloskan acquisition tanpa kebijakan adalah risiko yang tidak boleh diambil diam-diam.
        /// </summary>
        public const string SafetyPolicyNotConfigured = "RAD_SAFETY_POLICY_NOT_CONFIGURED";

        public const string StudyNotUsable = "RAD_STUDY_NOT_USABLE";
        public const string RepeatSourceInvalid = "RAD_REPEAT_SOURCE_INVALID";
        public const string RepeatAuthorizationRequired = "RAD_REPEAT_AUTHORIZATION_REQUIRED";
        public const string ReasonRequired = "RAD_REASON_REQUIRED";

        /* ---------------------------------------------------------------- *
         * Siklus pengesahan aturan keselamatan — RAD-DEC-005
         * ---------------------------------------------------------------- */

        public const string SafetyRuleNotFound = "RAD_SAFETY_RULE_NOT_FOUND";
        public const string SafetyRequirementNotFound = "RAD_SAFETY_REQUIREMENT_NOT_FOUND";
        public const string ProcedureNotFound = "RAD_PROCEDURE_NOT_FOUND";

        /// <summary>Pemeriksaan tidak punya tarif sah untuk kelas kunjungan — tidak dapat dibooking.</summary>
        public const string TariffNotAvailable = "RAD_TARIFF_NOT_AVAILABLE";

        /// <summary>Beberapa tarif sama spesifik dengan harga berbeda — konflik master tarif, tidak dapat dibooking.</summary>
        public const string TariffAmbiguous = "RAD_TARIFF_AMBIGUOUS";

        /// <summary>Isian permintaan belum lengkap atau bentuknya salah.</summary>
        public const string ValidationFailed = "RAD_VALIDATION_FAILED";

        /// <summary>Alat atau butir keselamatan yang dirujuk sudah tidak aktif.</summary>
        public const string MasterDataInactive = "RAD_MASTER_DATA_INACTIVE";

        /// <summary>Aturan berada pada keadaan yang tidak lagi boleh diubah.</summary>
        public const string SafetyRuleNotEditable = "RAD_SAFETY_RULE_NOT_EDITABLE";

        /// <summary>
        /// Penyusun aturan mencoba mengesahkan aturannya sendiri.
        ///
        /// Inilah pengaman yang tidak dapat ditegakkan sistem izin: memegang
        /// <c>RadSafetyRule : Approve</c> menjawab "boleh mengesahkan", bukan "boleh mengesahkan
        /// yang ini". Yang membedakan hanya siapa yang menyusun baris itu sebelumnya.
        /// </summary>
        public const string SelfApprovalNotAllowed = "RAD_SELF_APPROVAL_NOT_ALLOWED";

        /// <summary>Sudah ada aturan berlaku untuk kombinasi alat, pemeriksaan, dan butir yang sama.</summary>
        public const string ActiveSafetyRuleExists = "RAD_ACTIVE_SAFETY_RULE_EXISTS";

        /* ---------------------------------------------------------------- *
         * Data induk alat pencitraan
         * ---------------------------------------------------------------- */

        public const string ModalityCodeAlreadyUsed = "RAD_MODALITY_CODE_ALREADY_USED";

        /// <summary>
        /// Alat masih dipakai aturan keselamatan yang berlaku, sehingga belum boleh
        /// dinonaktifkan atau dihapus.
        ///
        /// Aturan yang menggantung pada alat yang sudah dipensiunkan tidak menjaga siapa pun,
        /// dan menghapusnya diam-diam berarti mencabut kebijakan klinis tanpa sepengetahuan
        /// penanggung jawabnya.
        /// </summary>
        public const string ModalityStillInUse = "RAD_MODALITY_STILL_IN_USE";

        /* ---------------------------------------------------------------- *
         * Data induk butir keselamatan
         * ---------------------------------------------------------------- */

        public const string SafetyRequirementCodeAlreadyUsed =
            "RAD_SAFETY_REQUIREMENT_CODE_ALREADY_USED";

        /// <summary>
        /// Butir masih dipakai aturan keselamatan yang berlaku.
        ///
        /// Butir yang hilang sementara aturannya masih berjalan meninggalkan pertanyaan tanpa
        /// rumusan — dan pertanyaan keselamatan yang kehilangan rumusannya lebih buruk daripada
        /// pertanyaan yang tidak pernah ada, karena ia tetap terlihat dijawab.
        /// </summary>
        public const string SafetyRequirementStillInUse = "RAD_SAFETY_REQUIREMENT_STILL_IN_USE";

        /* ---------------------------------------------------------------- *
         * Hasil bacaan — RAD-DEC-003, RAD-DEC-015
         * ---------------------------------------------------------------- */

        public const string ReportNotFound = "RAD_REPORT_NOT_FOUND";

        /// <summary>Study sudah punya bacaan; yang kedua tidak pernah dibuat.</summary>
        public const string ReportAlreadyExists = "RAD_REPORT_ALREADY_EXISTS";

        /// <summary>Mutu citra belum dinilai, sehingga belum ada yang sah untuk dibaca.</summary>
        public const string StudyQualityNotDecided = "RAD_STUDY_QUALITY_NOT_DECIDED";

        /// <summary>
        /// Penulis bukan-radiolog mencoba mengesahkan drafnya sendiri — inti
        /// <c>RAD-DEC-003</c>.
        ///
        /// Dipisahkan dari <see cref="ValidatorNotRadiologist"/> karena keduanya menuntut
        /// tindakan yang berbeda. Yang ini berarti "carilah dokter radiolog lain"; yang satunya
        /// berarti "Anda memang belum berwenang mengesahkan bacaan mana pun".
        /// </summary>
        public const string SelfValidationNotAllowed = "RAD_SELF_VALIDATION_NOT_ALLOWED";

        /// <summary>Pengesah tidak memegang hak akses penanda <c>RadReport : ActAsRadiologist</c>.</summary>
        public const string ValidatorNotRadiologist = "RAD_VALIDATOR_NOT_RADIOLOGIST";

        /// <summary>
        /// Penulis menyatakan dirinya dokter radiolog tanpa memegang penanda
        /// <c>RadReport : ActAsRadiologist</c>.
        ///
        /// Ditolak, bukan diturunkan diam-diam. Penurunan diam-diam membuat penulis mengira
        /// drafnya dapat ia sahkan sendiri, lalu bacaannya tertahan tanpa sebab yang terbaca.
        /// </summary>
        public const string AuthorRoleNotPermitted = "RAD_AUTHOR_ROLE_NOT_PERMITTED";

        /// <summary>Peran penulis wajib disebut karena sistem tidak dapat menyimpulkannya.</summary>
        public const string AuthorRoleRequired = "RAD_AUTHOR_ROLE_REQUIRED";

        /// <summary>Hanya penulis draf yang boleh mengubahnya sebelum disahkan.</summary>
        public const string NotDraftAuthor = "RAD_NOT_DRAFT_AUTHOR";

        /// <summary>
        /// Versi yang sudah dirilis atau digantikan tidak dapat diubah dengan cara apa pun.
        ///
        /// Bukan sekadar kerapian data: bacaan yang sudah dirilis mungkin sudah dipakai dokter
        /// lain untuk mengambil keputusan, dan menimpanya menghapus jawaban atas pertanyaan
        /// "apa yang dibaca dokter itu waktu itu".
        /// </summary>
        public const string ReportVersionFrozen = "RAD_REPORT_VERSION_FROZEN";

        /// <summary>Alasan koreksi belum diisi — <c>FR-RAD-021</c>.</summary>
        public const string AmendmentReasonRequired = "RAD_AMENDMENT_REASON_REQUIRED";

        /// <summary>
        /// Bacaan belum pernah dirilis, sehingga belum ada yang perlu dikoreksi.
        ///
        /// Dipisahkan dari <see cref="AmendmentAlreadyInProgress"/> karena tindakan yang
        /// dituntutnya berlawanan: yang ini menuntut bacaannya disahkan dan dirilis lebih dulu,
        /// yang satunya menuntut koreksi yang sudah berjalan diselesaikan.
        /// </summary>
        public const string ReportNeverReleased = "RAD_REPORT_NEVER_RELEASED";

        /// <summary>Sudah ada koreksi yang sedang disusun atas bacaan yang sama.</summary>
        public const string AmendmentAlreadyInProgress = "RAD_AMENDMENT_ALREADY_IN_PROGRESS";

        /* ---------------------------------------------------------------- *
         * Daftar kerja dan penanda cito — RAD-DEC-012, RAD-DEC-013
         * ---------------------------------------------------------------- */

        /// <summary>
        /// Daftar kerja diminta tanpa menyebut alat pencitraan.
        ///
        /// Di radiologi, penempatan petugas mengikuti ruang alat. Daftar kerja tanpa alat bukan
        /// daftar kerja siapa pun.
        /// </summary>
        public const string WorklistModalityRequired = "RAD_WORKLIST_MODALITY_REQUIRED";

        /// <summary>
        /// Penanda cito diubah pada pesanan yang sudah selesai, dibatalkan, atau ditolak.
        ///
        /// Pesanan semacam itu tidak lagi mengantre di daftar kerja mana pun, sehingga
        /// mendahulukannya tidak mendahulukan apa pun.
        /// </summary>
        public const string UrgencyNotChangeable = "RAD_URGENCY_NOT_CHANGEABLE";

        /// <summary>Petugas Radiologi atau Dokter Pemeriksa tidak ditemukan atau nonaktif (<c>BE-RAD-20</c>).</summary>
        public const string AssigneeNotFound = "RAD_ASSIGNEE_NOT_FOUND";

        /// <summary>Penunjukan tidak dapat diubah pada pesanan batal atau ditolak (<c>BE-RAD-20</c>).</summary>
        public const string AssignmentNotChangeable = "RAD_ASSIGNMENT_NOT_CHANGEABLE";

        /// <summary>Gambar bukan JPG/PNG, terlalu besar, terlalu banyak, atau penyimpanan belum dikonfigurasi (<c>BE-RAD-22</c>).</summary>
        public const string ImageInvalid = "RAD_IMAGE_INVALID";

        /// <summary>Gambar tidak ditemukan atau berkasnya hilang dari penyimpanan (<c>BE-RAD-22</c>).</summary>
        public const string ImageNotFound = "RAD_IMAGE_NOT_FOUND";

        /// <summary>Gambar pesanan batal/ditolak tidak dapat diubah (<c>BE-RAD-22</c>).</summary>
        public const string ImageNotChangeable = "RAD_IMAGE_NOT_CHANGEABLE";

        /// <summary>Pemeriksaan tidak dapat diubah: status lanjut atau sudah punya study aktif (<c>BE-RAD-25</c>).</summary>
        public const string ProcedureNotChangeable = "RAD_PROCEDURE_NOT_CHANGEABLE";

        /// <summary>Template hasil tidak ditemukan (<c>BE-RAD-26</c>).</summary>
        public const string TemplateNotFound = "RAD_TEMPLATE_NOT_FOUND";

        /* ---------------------------------------------------------------- *
         * Analisis AI Form Hasil (RAD-OPEN-014 — penyedia OpenAI, 2026-12-09)
         * ---------------------------------------------------------------- */

        /// <summary><c>AiSettings</c> belum lengkap — dijawab <c>503</c>.</summary>
        public const string AiNotConfigured = "RAD_AI_NOT_CONFIGURED";

        /// <summary>Penyedia AI tidak terjangkau, menolak, atau jawabannya tak terbaca — <c>503</c>.</summary>
        public const string AiUnavailable = "RAD_AI_UNAVAILABLE";

        /// <summary>Informasi klinis memuat identitas pasien; tidak dikirim keluar.</summary>
        public const string AiIdentityDetected = "RAD_AI_IDENTITY_DETECTED";

        /// <summary>Tidak ada gambar yang dapat dianalisis, atau pilihannya melebihi batas.</summary>
        public const string AiImageSelectionInvalid = "RAD_AI_IMAGE_SELECTION_INVALID";
    }
}

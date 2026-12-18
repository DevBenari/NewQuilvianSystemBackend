using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs
{
    // LAB-API-v1 r55 bagian 50.2, 50.4, 50.6 — pengajuan koreksi ganti nilai sesudah rilis (BE-LAB-126, S6-1).
    // Panjang isian sengaja tidak dijaga atribut: VAL-208/VAL-216 menjawab 422, sedangkan atribut
    // DataAnnotations dijawab 400 otomatis oleh [ApiController] (pola BE-LAB-124).

    /// <summary>Pengajuan koreksi atas satu hasil terrilis (jenis <i>Create</i>).</summary>
    public class SubmitLabResultCorrectionRequest
    {
        /// <summary>Sasaran Patologi Klinik/Mikrobiologi. Tepat satu dari ini dan <see cref="LabPathologyReportId"/> terisi.</summary>
        public Guid? LabExaminationId { get; set; }

        /// <summary>Sasaran Patologi Anatomi (laporan pesanan PA).</summary>
        public Guid? LabPathologyReportId { get; set; }

        /// <summary>
        /// Token <c>version</c> pemeriksaan/laporan yang sedang dilihat — <c>correction.resultVersion</c> pada respons
        /// hasil. Berbeda dari token saat ini → <c>409</c> (<c>VAL-217</c>).
        /// </summary>
        public int ExpectedResultVersion { get; set; }

        /// <summary>Alasan koreksi aktif dari <c>reasonOptions</c> metadata (<c>VAL-208</c>).</summary>
        public Guid? ReasonId { get; set; }

        /// <summary>Keterangan alasan; wajib bila alasan <c>requiresNote</c>, maksimal 500 karakter.</summary>
        public string? ReasonNote { get; set; }

        /// <summary>
        /// Isi hasil pengganti <b>lengkap</b> (skema 1, <c>r55</c> 50.3): tepat satu bagian sesuai disiplin sasaran, sah
        /// menurut aturan simpan hasil disiplinnya (<c>VAL-209</c>), dan berbeda dari isi berlaku (<c>VAL-210</c>).
        /// </summary>
        public LabResultContent? Content { get; set; }
    }

    /// <summary>Penarikan pengajuan oleh pengajunya (jenis <i>Status</i>).</summary>
    public class WithdrawLabResultCorrectionRequest
    {
        /// <summary>Token <c>version</c> pengajuan pada rincian yang sedang dilihat (<c>VAL-217</c>).</summary>
        public int Version { get; set; }

        /// <summary>Catatan penarikan, opsional, maksimal 500 karakter.</summary>
        public string? Note { get; set; }
    }

    /// <summary>Penyaring daftar <i>Koreksi Menunggu</i>.</summary>
    public class LabResultCorrectionPagedQuery
    {
        /// <summary>Kosong = ketiga disiplin. Angka di luar 1..3 → <c>422</c> (<c>VAL-222</c>).</summary>
        public LabDiscipline? Discipline { get; set; }

        /// <summary><c>Submitted</c> (bawaan), <c>Approved</c>, <c>Rejected</c>, <c>Withdrawn</c>, atau <c>All</c>; nilai lain → <c>422</c>.</summary>
        public string? Status { get; set; }

        /// <summary>Nomor order, nomor RM, atau nama pasien (sebagian, tanpa beda huruf besar).</summary>
        public string? Search { get; set; }

        /// <summary>Diajukan sejak saat ini (UTC).</summary>
        public DateTime? ProposedFrom { get; set; }

        /// <summary>Diajukan sampai saat ini (UTC); tidak boleh sebelum <see cref="ProposedFrom"/> (<c>VAL-222</c>).</summary>
        public DateTime? ProposedTo { get; set; }

        /// <summary>Halaman, mulai 1 (bawaan 1). <c>pageNumber</c> diterima sebagai nama lain.</summary>
        public int? Page { get; set; }

        /// <summary>Nama lain <see cref="Page"/>, mengikuti daftar Lab lain.</summary>
        public int? PageNumber { get; set; }

        /// <summary>1..100 (bawaan 20); di luar rentang → <c>422</c>.</summary>
        public int? PageSize { get; set; }

        /// <summary><c>proposedAt</c> (bawaan) atau <c>orderNumber</c>.</summary>
        public string? SortBy { get; set; }

        /// <summary><c>asc</c> (bawaan — paling lama menunggu di atas) atau <c>desc</c>.</summary>
        public string? SortDirection { get; set; }
    }

    /// <summary>
    /// Satu baris daftar <i>Koreksi Menunggu</i>. <b>Tanpa nilai hasil dan tanpa catatan</b> — daftar dapat tampil di
    /// layar bersama (38.11).
    /// </summary>
    public class LabResultCorrectionListItemResponse
    {
        public Guid Id { get; set; }

        public Guid LabOrderId { get; set; }

        public string OrderNumber { get; set; } = string.Empty;

        public string PatientName { get; set; } = string.Empty;

        public string MedicalRecordNumber { get; set; } = string.Empty;

        /// <summary><c>ClinicalPathology</c>, <c>Microbiology</c>, <c>AnatomicalPathology</c>.</summary>
        public string Discipline { get; set; } = string.Empty;

        /// <summary>Label disiplin, mis. <i>Patologi Klinik</i>.</summary>
        public string DisciplineName { get; set; } = string.Empty;

        /// <summary>Nama pemeriksaan; PA: <i>Laporan Patologi Anatomi</i>.</summary>
        public string TargetName { get; set; } = string.Empty;

        /// <summary><c>Submitted</c>, <c>Approved</c>, <c>Rejected</c>, <c>Withdrawn</c>.</summary>
        public string Status { get; set; } = string.Empty;

        public string ReasonName { get; set; } = string.Empty;

        public string? ProposedByName { get; set; }

        public DateTime ProposedAt { get; set; }

        /// <summary>Lama menunggu dalam menit, dihitung saat dibaca; <c>0</c> bila pengajuan sudah diputus.</summary>
        public int WaitingMinutes { get; set; }

        /// <summary>Nomor versi berlaku saat diajukan (<i>versi lama</i>).</summary>
        public int BaseVersionNumber { get; set; }

        /// <summary>Nomor versi yang lahir saat disetujui (<i>versi baru</i>); kosong bila belum/tidak disetujui.</summary>
        public int? ResultingVersionNumber { get; set; }
    }

    /// <summary>Rincian satu pengajuan koreksi — memuat isi hasil dan catatan (<b>sensitif</b>).</summary>
    public class LabResultCorrectionDetailResponse : LabResultCorrectionListItemResponse
    {
        /// <summary>Sasaran PK/MB; tepat satu dari ini dan <see cref="LabPathologyReportId"/> terisi.</summary>
        public Guid? LabExaminationId { get; set; }

        public Guid? LabPathologyReportId { get; set; }

        /// <summary>Isi hasil berlaku saat rincian dibaca.</summary>
        public LabResultContent? CurrentContent { get; set; }

        /// <summary>Isi usulan pengaju.</summary>
        public LabResultContent? ProposedContent { get; set; }

        public string ReasonCode { get; set; } = string.Empty;

        public string? ReasonNote { get; set; }

        public string? ProposedByPositionName { get; set; }

        /// <summary>Penyetuju atau penolak; pada penarikan = pengaju.</summary>
        public string? DecidedByName { get; set; }

        public string? DecidedByPositionName { get; set; }

        public DateTime? DecidedAt { get; set; }

        /// <summary>Alasan penolakan atau catatan penarikan.</summary>
        public string? DecisionNote { get; set; }

        public bool IsSelfApproval { get; set; }

        public string? SelfApprovalExceptionReasonName { get; set; }

        public string? SelfApprovalExceptionNote { get; set; }

        /// <summary>Token konkurensi pengajuan — dikirim kembali pada setujui, tolak, dan tarik.</summary>
        public int Version { get; set; }

        /// <summary>
        /// Tombol yang boleh tampil bagi pengguna ini: <c>Approve</c>, <c>Reject</c>, <c>Withdraw</c> — dihitung dari izin,
        /// kode klinis <c>LAB-REL-*</c>, aktivasi disiplin, dan apakah pengguna adalah pengaju.
        /// </summary>
        public List<string> AllowedActions { get; set; } = new();

        /// <summary>Sebab tombol Setujui tidak tersedia bagi pengguna yang memegang izin menyetujui.</summary>
        public string? ApproveBlockedReason { get; set; }

        /// <summary><c>true</c> bila pengguna = pengaju pada Patologi Klinik/Mikrobiologi aktif: menyetujui butuh alasan pengecualian.</summary>
        public bool SelfApprovalRequiresReason { get; set; }
    }

    /// <summary>Metadata penyaring dan pilihan isian pengajuan koreksi.</summary>
    public class LabResultCorrectionFilterMetadataResponse
    {
        public List<LabEnumOptionResponse> Disciplines { get; set; } = new();

        /// <summary>Nilai ruas <c>status</c>.</summary>
        public List<LabSortOptionResponse> Statuses { get; set; } = new();

        public string DefaultStatus { get; set; } = "Submitted";

        public List<LabSortOptionResponse> SortOptions { get; set; } = new();

        public List<string> SortDirections { get; set; } = new();

        public List<int> PageSizeOptions { get; set; } = new();

        /// <summary>Alasan koreksi aktif — tanpa membutuhkan izin data induk alasan.</summary>
        public List<LabResultCorrectionReasonOption> ReasonOptions { get; set; } = new();

        /// <summary>Alasan pengecualian empat mata aktif — dipakai penyetuju yang merangkap pengaju (PK/MB).</summary>
        public List<LabResultCorrectionReasonOption> ExceptionReasonOptions { get; set; } = new();

        public List<LabQueryParameterInfoResponse> QueryParameters { get; set; } = new();
    }

    /// <summary>Satu pilihan alasan.</summary>
    public class LabResultCorrectionReasonOption
    {
        public Guid Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        /// <summary><c>true</c> = keterangan wajib diisi.</summary>
        public bool RequiresNote { get; set; }
    }

    /// <summary>Versi dan pengajuan koreksi seluruh hasil satu pesanan.</summary>
    public class LabOrderResultCorrectionsResponse
    {
        public Guid LabOrderId { get; set; }

        public List<LabOrderResultCorrectionItem> Results { get; set; } = new();
    }

    /// <summary>
    /// Satu hasil pada pesanan. Hasil yang tidak pernah dikoreksi: <c>currentVersionNumber = 1</c>,
    /// <c>isCorrected = false</c>, <c>versions = []</c>.
    /// </summary>
    public class LabOrderResultCorrectionItem
    {
        public Guid? LabExaminationId { get; set; }

        public Guid? LabPathologyReportId { get; set; }

        public string TargetName { get; set; } = string.Empty;

        public string Discipline { get; set; } = string.Empty;

        public int CurrentVersionNumber { get; set; } = 1;

        public bool IsCorrected { get; set; }

        /// <summary>Saat versi berlaku mulai berlaku, bila nomornya ≥ 2.</summary>
        public DateTime? LastRevisedAt { get; set; }

        public Guid? OpenCorrectionId { get; set; }

        /// <summary>Seluruh versi beku, terlama di atas; kosong bila belum pernah dikoreksi.</summary>
        public List<LabResultVersionItem> Versions { get; set; } = new();

        /// <summary>Seluruh pengajuan atas hasil ini, terlama di atas.</summary>
        public List<LabResultCorrectionHistoryItem> Corrections { get; set; } = new();
    }

    /// <summary>Satu versi hasil beku.</summary>
    public class LabResultVersionItem
    {
        public int VersionNumber { get; set; }

        /// <summary><c>Current</c> atau <c>Superseded</c>.</summary>
        public string Status { get; set; } = string.Empty;

        /// <summary><c>FirstRelease</c> atau <c>Correction</c>.</summary>
        public string Origin { get; set; } = string.Empty;

        public DateTime EffectiveAt { get; set; }

        /// <summary>Versi 1 = perilis; versi berikutnya = penyetuju koreksi.</summary>
        public string? ApprovedByName { get; set; }

        public bool IsCritical { get; set; }

        /// <summary>Alasan koreksi yang melahirkan versi ini; kosong pada versi 1.</summary>
        public string? ReasonName { get; set; }

        public string? ProposedByName { get; set; }

        public LabResultContent? Content { get; set; }
    }

    /// <summary>Satu pengajuan pada riwayat per hasil.</summary>
    public class LabResultCorrectionHistoryItem
    {
        public Guid Id { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime ProposedAt { get; set; }

        public DateTime? DecidedAt { get; set; }

        public string ReasonName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Ringkasan koreksi pada respons hasil PK/MB/PA (<c>r55</c> 50.6) — dipakai layar untuk tombol <i>Ajukan koreksi</i>
    /// dan lencana <i>Hasil revisi</i>.
    /// </summary>
    public class LabResultCorrectionSummary
    {
        /// <summary>Nomor versi berlaku; <c>1</c> bila belum pernah dikoreksi.</summary>
        public int CurrentVersionNumber { get; set; } = 1;

        /// <summary><c>true</c> bila versi berlaku ≥ 2.</summary>
        public bool IsCorrected { get; set; }

        public DateTime? LastRevisedAt { get; set; }

        /// <summary>Pengajuan yang masih menunggu keputusan atas hasil ini.</summary>
        public Guid? OpenCorrectionId { get; set; }

        public DateTime? OpenCorrectionProposedAt { get; set; }

        /// <summary>Token <c>version</c> pemeriksaan/laporan saat ini — dikirim sebagai <c>expectedResultVersion</c> saat mengajukan.</summary>
        public int ResultVersion { get; set; }

        /// <summary>Izin <c>Submit</c> + kode <c>LAB-VAL-*</c> + disiplin aktif + hasil dirilis + nol pengajuan terbuka.</summary>
        public bool CanSubmit { get; set; }

        /// <summary>Sebab <see cref="CanSubmit"/> salah, dalam kalimat siap tampil.</summary>
        public string? SubmitBlockedReason { get; set; }
    }
}

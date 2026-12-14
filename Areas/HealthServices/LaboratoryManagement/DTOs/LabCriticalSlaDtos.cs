using System.Text.Json.Serialization;
using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs
{
    /// <summary>Penyaring daftar versi setelan batas waktu pelaporan kritis (<c>r53</c> 48.3).</summary>
    public class LabCriticalSlaPagedQuery
    {
        public int PageNumber { get; set; } = 1;

        /// <summary>Bawaan 25; di luar 1..100 kembali ke 25.</summary>
        public int PageSize { get; set; } = 25;

        /// <summary>Kosong = ketiga disiplin.</summary>
        public LabDiscipline? Discipline { get; set; }

        /// <summary>Kosong = seluruh status pengajuan.</summary>
        public LabBoundChangeStatus? RequestStatus { get; set; }
    }

    /// <summary>
    /// Penyaring pilihan penerima eskalasi (<c>r54</c> bagian 49, <c>LAB-DEC-339</c>). Pilihannya
    /// tunduk pada aturan keberadaan yang sama dengan pemeriksaan saat pengajuan (<c>VAL-198</c>).
    /// </summary>
    public class LabCriticalSlaRecipientOptionQuery
    {
        /// <summary>Wajib: <c>Position</c> (jabatan pada departemen) atau <c>User</c> (satu pengguna).</summary>
        public LabCriticalSlaRecipientKind? Kind { get; set; }

        /// <summary>
        /// Jabatan: nama departemen atau jabatan. Pengguna: nama tampilan, nama pengguna, atau email.
        /// Tanpa beda huruf besar-kecil.
        /// </summary>
        public string? Search { get; set; }

        public int PageNumber { get; set; } = 1;

        /// <summary>Bawaan 25; di luar 1..100 kembali ke 25.</summary>
        public int PageSize { get; set; } = 25;
    }

    public class LabCriticalSlaRecipientOptionResponse
    {
        /// <summary><c>Position</c> atau <c>User</c>.</summary>
        public string Kind { get; set; } = string.Empty;

        public Guid? DepartmentId { get; set; }

        public Guid? PositionId { get; set; }

        public Guid? UserId { get; set; }

        /// <summary>
        /// Sama persis dengan nama yang disalin saat pengajuan: <c>Departemen — Jabatan</c>, atau nama
        /// tampilan pengguna dengan cadangan nama pengguna.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        public string? DepartmentName { get; set; }

        public string? PositionName { get; set; }

        public string? UserName { get; set; }
    }

    /// <summary>
    /// Mengajukan versi baru setelan batas waktu satu disiplin. Versi baru <b>menggantikan seluruh
    /// tingkat</b> versi sebelumnya; nilainya belum dipakai sampai disetujui pemegang
    /// <c>LabCriticalBound : Approve</c> yang bukan pengusulnya dan saat berlakunya tiba
    /// (<c>LAB-DEC-327</c>, <c>AC-410</c>).
    /// </summary>
    public class ProposeLabCriticalSlaVersionRequest
    {
        /// <summary><c>ClinicalPathology</c>, <c>AnatomicalPathology</c>, atau <c>Microbiology</c> (nama atau angka).</summary>
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public LabDiscipline Discipline { get; set; }

        /// <summary>
        /// Berlaku mulai. Kosong = berlaku saat disetujui. Lebih awal dari saat ini − 1 menit ditolak
        /// <c>422</c> (<c>VAL-190</c>). Tanpa zona waktu dibaca sebagai WIB.
        /// </summary>
        public DateTime? EffectiveFrom { get; set; }

        /// <summary>Wajib, maks 500 karakter (<c>VAL-31</c>).</summary>
        public string ProposalReason { get; set; } = string.Empty;

        /// <summary>
        /// <c>true</c> = mengajukan <b>penghapusan</b> setelan disiplin ini; <c>levels</c> wajib kosong.
        /// Sesudah disetujui dan berlaku, kejadian kritis disiplin ini dibuka <i>tanpa batas waktu</i>.
        /// </summary>
        public bool Retire { get; set; }

        /// <summary>
        /// 1..5 tingkat, bernomor berurutan mulai 1; menit 1..1440 dihitung dari tingkat sebelumnya
        /// (tingkat 1 dari saat rilis); setiap tingkat ≥ 1 penerima, tanpa penerima ganda
        /// (<c>VAL-198</c>).
        /// </summary>
        public List<LabCriticalSlaLevelRequest> Levels { get; set; } = new();
    }

    public class LabCriticalSlaLevelRequest
    {
        public int LevelNumber { get; set; }

        public int DelayMinutes { get; set; }

        public List<LabCriticalSlaRecipientRequest> Recipients { get; set; } = new();
    }

    /// <summary>
    /// Satu penerima eskalasi. <c>Position</c> = semua pemegang aktif jabatan pada departemen itu
    /// (isi <c>departmentId</c> dan <c>positionId</c>, <c>userId</c> kosong); <c>User</c> = satu
    /// pengguna (isi <c>userId</c> saja). Pilihannya dari endpoint pilihan admin yang berizin,
    /// bukan <c>/options</c> kiosk.
    /// </summary>
    public class LabCriticalSlaRecipientRequest
    {
        /// <summary><c>Position</c> atau <c>User</c> (nama atau angka).</summary>
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public LabCriticalSlaRecipientKind Kind { get; set; }

        public Guid? DepartmentId { get; set; }

        public Guid? PositionId { get; set; }

        public Guid? UserId { get; set; }
    }

    /// <summary>
    /// Keputusan atas pengajuan nilai keselamatan — setelan batas waktu, aturan kritis Mikrobiologi,
    /// dan kondisi kritis PA (pola <c>DecideCriticalBoundChangeRequest</c>).
    /// </summary>
    public class DecideLabSafetyProposalRequest
    {
        /// <summary>Opsional, maks 500 karakter.</summary>
        public string? DecisionNote { get; set; }
    }

    /// <summary>
    /// Body <c>DELETE</c> pada aturan kritis Mikrobiologi dan kondisi kritis PA. <c>DELETE</c> tidak
    /// menghapus apa pun: ia <b>mengajukan pensiun</b> baris yang berlaku, yang baru berakhir sesudah
    /// disetujui dan saat berlakunya tiba.
    /// </summary>
    public class RetireLabSafetyProposalRequest
    {
        /// <summary>Wajib, maks 500 karakter (<c>VAL-31</c>).</summary>
        public string ProposalReason { get; set; } = string.Empty;

        /// <summary>
        /// Berlaku mulai pensiun. Kosong = saat disetujui. Lebih awal dari saat ini − 1 menit ditolak
        /// <c>422</c> (<c>VAL-190</c>). Tanpa zona waktu dibaca sebagai WIB.
        /// </summary>
        public DateTime? EffectiveFrom { get; set; }
    }

    public class LabCriticalSlaVersionResponse
    {
        public Guid Id { get; set; }

        /// <summary>Nama enum <c>LabDiscipline</c>.</summary>
        public string Discipline { get; set; } = string.Empty;

        public string DisciplineLabel { get; set; } = string.Empty;

        public int VersionNumber { get; set; }

        /// <summary><c>Add</c> (disiplin belum punya setelan), <c>Replace</c>, atau <c>Retire</c>.</summary>
        public string ChangeKind { get; set; } = string.Empty;

        /// <summary><c>Submitted</c>, <c>Approved</c>, <c>Rejected</c>, atau <c>Withdrawn</c>.</summary>
        public string RequestStatus { get; set; } = string.Empty;

        /// <summary>Versi disetujui yang diganti atau dipensiunkan pengajuan ini.</summary>
        public Guid? SupersedesVersionId { get; set; }

        public DateTime? EffectiveFrom { get; set; }

        /// <summary>Hanya bila disetujui: <c>max(effectiveFrom, decidedAt)</c>.</summary>
        public DateTime? EffectiveAt { get; set; }

        /// <summary>Terisi saat pengganti atau pensiunnya disetujui.</summary>
        public DateTime? EffectiveUntil { get; set; }

        /// <summary>Versi inilah yang dipakai kejadian kritis yang dibuka saat ini.</summary>
        public bool IsInForce { get; set; }

        /// <summary>Disetujui, tetapi saat berlakunya belum tiba.</summary>
        public bool IsScheduled { get; set; }

        public string ProposalReason { get; set; } = string.Empty;

        /// <summary>Dipakai layar untuk menyembunyikan tombol setujui/tolak bagi pengusul (<c>VAL-33</c>).</summary>
        public Guid ProposedByUserId { get; set; }

        public string ProposedByName { get; set; } = string.Empty;

        public DateTime ProposedAt { get; set; }

        public string? DecidedByName { get; set; }

        public DateTime? DecidedAt { get; set; }

        public string? DecisionNote { get; set; }

        public List<LabCriticalSlaLevelResponse> Levels { get; set; } = new();
    }

    public class LabCriticalSlaLevelResponse
    {
        public int LevelNumber { get; set; }

        public int DelayMinutes { get; set; }

        /// <summary>Menit sejak rilis sampai batas tingkat ini (jumlah tingkat 1..n).</summary>
        public int CumulativeMinutes { get; set; }

        public List<LabCriticalSlaRecipientResponse> Recipients { get; set; } = new();
    }

    public class LabCriticalSlaRecipientResponse
    {
        /// <summary><c>Position</c> atau <c>User</c>.</summary>
        public string Kind { get; set; } = string.Empty;

        public Guid? DepartmentId { get; set; }

        public Guid? PositionId { get; set; }

        public Guid? UserId { get; set; }

        /// <summary>Nama tersalin saat diajukan: <c>Departemen — Jabatan</c> atau nama pengguna.</summary>
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>Bentuk layar setelan batas waktu pelaporan kritis. Tidak menyentuh database.</summary>
    public class LabCriticalSlaFilterMetadataResponse
    {
        public List<LabEnumOptionResponse> Disciplines { get; set; } = new();

        public List<LabEnumOptionResponse> RequestStatuses { get; set; } = new();

        public List<LabEnumOptionResponse> RecipientKinds { get; set; } = new();

        public List<LabEnumOptionResponse> ChangeKinds { get; set; } = new();

        public int MinLevelNumber { get; set; } = 1;

        public int MaxLevelNumber { get; set; } = 5;

        public int MinDelayMinutes { get; set; } = 1;

        public int MaxDelayMinutes { get; set; } = 1440;

        public List<int> PageSizeOptions { get; set; } = new();

        public List<LabQueryParameterInfoResponse> QueryParameters { get; set; } = new();

        public bool SupportsServerSideFiltering { get; set; } = true;

        public bool SupportsServerSidePaging { get; set; } = true;

        /// <summary>Pengusul tidak boleh menyetujui atau menolak pengajuannya sendiri (<c>VAL-33</c>).</summary>
        public bool SelfApprovalForbidden { get; set; } = true;

        /// <summary>Hanya satu pengajuan belum diputuskan per disiplin (<c>VAL-199</c>).</summary>
        public bool SinglePendingRequestPerDiscipline { get; set; } = true;
    }

    /// <summary>Rekap setelan per disiplin — selalu tiga baris, satu per disiplin.</summary>
    public class LabCriticalSlaSummaryResponse
    {
        public List<LabCriticalSlaDisciplineSummaryResponse> Disciplines { get; set; } = new();
    }

    public class LabCriticalSlaDisciplineSummaryResponse
    {
        public string Discipline { get; set; } = string.Empty;

        public string DisciplineLabel { get; set; } = string.Empty;

        /// <summary>Kosong = disiplin ini <i>tanpa batas waktu</i>: kejadian kritisnya dibuka tanpa tingkat.</summary>
        public LabCriticalSlaVersionResponse? InForce { get; set; }

        /// <summary>Versi disetujui yang saat berlakunya belum tiba.</summary>
        public LabCriticalSlaVersionResponse? Scheduled { get; set; }

        /// <summary>Pengajuan yang belum diputuskan.</summary>
        public LabCriticalSlaVersionResponse? OpenProposal { get; set; }
    }
}

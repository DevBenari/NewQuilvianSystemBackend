using QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs
{
    /// <summary>
    /// Penunjuk kejadian kritis pada hasil PK/MB dan laporan PA (<c>LAB-API-v1</c> <c>r53</c> 48.7).
    /// Hanya penunjuk dan keadaan — ringkasan kritis yang sensitif ada pada rincian kejadian.
    /// </summary>
    public class LabCriticalEventMarkerResponse
    {
        public Guid Id { get; set; }

        /// <summary><c>Open</c>, <c>Overdue</c>, <c>Escalated</c>, <c>Resolved</c> — diturunkan saat dibaca.</summary>
        public string State { get; set; } = string.Empty;
    }

    /// <summary>
    /// Satu kejadian kritis pesanan pada <c>GET /lab-orders/{id}</c> (<c>r53</c> 48.7), tuntas
    /// maupun belum, urut saat dibuka.
    /// </summary>
    public class LabOrderCriticalEventResponse
    {
        public Guid Id { get; set; }

        /// <summary>Nama pemeriksaan; PA: <i>Laporan Patologi Anatomi</i>.</summary>
        public string ProcedureName { get; set; } = string.Empty;

        /// <summary><c>Open</c>, <c>Overdue</c>, <c>Escalated</c>, <c>Resolved</c>.</summary>
        public string State { get; set; } = string.Empty;
    }

    // =========================================================================
    // lab-critical-events — BE-LAB-119 (r53 48.2)
    // =========================================================================

    /// <summary>
    /// Penyaring daftar pantau kejadian kritis (<c>r53</c> 48.2). Seluruh ruas opsional; tanpa ruas
    /// = kejadian belum tuntas, paling lama dibuka di atas, 20 baris.
    /// </summary>
    public class LabCriticalEventPagedQuery
    {
        /// <summary>Kosong = ketiga disiplin.</summary>
        public LabDiscipline? Discipline { get; set; }

        /// <summary>
        /// <c>Unresolved</c> (bawaan; = <c>Open</c> ∪ <c>Overdue</c> ∪ <c>Escalated</c>), <c>Open</c>,
        /// <c>Overdue</c>, <c>Escalated</c>, <c>Resolved</c>, atau <c>All</c>. Nilai tak dikenal = bawaan.
        /// </summary>
        public string? State { get; set; }

        /// <summary>Nomor order, nomor RM, atau nama pasien (sebagian, tanpa beda huruf besar).</summary>
        public string? Search { get; set; }

        /// <summary>Kejadian yang dibuka sejak saat ini (UTC).</summary>
        public DateTime? OpenedFrom { get; set; }

        /// <summary>Kejadian yang dibuka sampai saat ini (UTC).</summary>
        public DateTime? OpenedTo { get; set; }

        /// <summary>Halaman, mulai 1 (bawaan 1). <c>pageNumber</c> diterima sebagai nama lain.</summary>
        public int? Page { get; set; }

        /// <summary>Nama lain <see cref="Page"/>, mengikuti daftar Lab lain.</summary>
        public int? PageNumber { get; set; }

        /// <summary>1..100; bawaan 20.</summary>
        public int? PageSize { get; set; }

        /// <summary><c>openedAt</c> (bawaan) atau <c>orderNumber</c>.</summary>
        public string? SortBy { get; set; }

        /// <summary><c>asc</c> (bawaan — paling lama dibuka di atas) atau <c>desc</c>.</summary>
        public string? SortDirection { get; set; }
    }

    /// <summary>
    /// Satu baris daftar pantau. <b>Tanpa nilai kritis</b> — daftar pantau dapat tampil di layar
    /// bersama (<c>r53</c> 48.2, 37.11).
    /// </summary>
    public class LabCriticalEventListItemResponse
    {
        public Guid Id { get; set; }

        public Guid LabOrderId { get; set; }

        public string OrderNumber { get; set; } = string.Empty;

        public string PatientName { get; set; } = string.Empty;

        public string MedicalRecordNumber { get; set; } = string.Empty;

        /// <summary><c>ClinicalPathology</c>, <c>Microbiology</c>, <c>AnatomicalPathology</c>.</summary>
        public string Discipline { get; set; } = string.Empty;

        /// <summary>Nama pemeriksaan; PA: <i>Laporan Patologi Anatomi</i>.</summary>
        public string ProcedureName { get; set; } = string.Empty;

        /// <summary>Saat dibuka = saat rilis.</summary>
        public DateTime OpenedAt { get; set; }

        /// <summary>Menit sejak dibuka, dihitung saat dibaca.</summary>
        public int MinutesSinceOpened { get; set; }

        /// <summary><c>Open</c>, <c>Overdue</c>, <c>Escalated</c>, <c>Resolved</c> — diturunkan.</summary>
        public string State { get; set; } = string.Empty;

        /// <summary><c>false</c> → layar menulis <i>Batas waktu belum disetel</i>.</summary>
        public bool SlaConfigured { get; set; }

        /// <summary>Batas waktu tingkat berikutnya yang belum tercatat eskalasinya; kosong bila tuntas atau tanpa tingkat tersisa.</summary>
        public DateTime? NextDueAt { get; set; }

        public int? LastEscalationLevel { get; set; }

        /// <summary>Ada percobaan pemberitahuan berhasil <c>GaveUp</c>.</summary>
        public bool NotificationGaveUp { get; set; }

        /// <summary>Saat laporan baca ulang dicatat (<c>recordedAt</c>).</summary>
        public DateTime? ResolvedAt { get; set; }
    }

    /// <summary>Penerima satu tingkat batas waktu, disalin saat rilis.</summary>
    public class LabCriticalEventLevelRecipientResponse
    {
        /// <summary><c>Position</c> atau <c>User</c>.</summary>
        public string Kind { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;
    }

    public class LabCriticalEventLevelResponse
    {
        public int LevelNumber { get; set; }

        public int DelayMinutes { get; set; }

        public DateTime DueAt { get; set; }

        public List<LabCriticalEventLevelRecipientResponse> Recipients { get; set; } = new();
    }

    public class LabCriticalEventAttemptResponse
    {
        public Guid Id { get; set; }

        /// <summary><c>OrderingDoctor</c>, <c>Dpjp</c>, <c>EscalationLevel</c>, <c>ManualWhatsApp</c>.</summary>
        public string RecipientRole { get; set; } = string.Empty;

        public int? LevelNumber { get; set; }

        public string RecipientName { get; set; } = string.Empty;

        /// <summary><c>InApp</c> atau <c>WhatsAppManual</c>.</summary>
        public string Channel { get; set; } = string.Empty;

        /// <summary><c>Pending</c>, <c>Sent</c>, <c>NoAccount</c>, <c>Failed</c>, <c>GaveUp</c>.</summary>
        public string Outcome { get; set; } = string.Empty;

        public int AttemptCount { get; set; }

        public DateTime? LastAttemptAt { get; set; }

        /// <summary>Dari pusat pemberitahuan HR; kosong bila belum terkirim lewat lonceng.</summary>
        public bool? IsRead { get; set; }

        public DateTime? ReadAt { get; set; }

        /// <summary>Petugas yang mencatat percobaan WhatsApp manual.</summary>
        public string? RecordedByName { get; set; }
    }

    public class LabCriticalEventEscalationResponse
    {
        public int LevelNumber { get; set; }

        public DateTime DueAt { get; set; }

        public DateTime RecordedAt { get; set; }

        public List<string> RecipientNames { get; set; } = new();
    }

    /// <summary>Laporan baca ulang — tidak pernah diubah (<c>INV-93</c>).</summary>
    public class LabCriticalReadBackReportResponse
    {
        public string ReporterName { get; set; } = string.Empty;

        public string? ReporterPositionName { get; set; }

        public string RecipientName { get; set; } = string.Empty;

        public string RecipientRole { get; set; } = string.Empty;

        public Guid? RecipientDoctorId { get; set; }

        public DateTime ReportedAt { get; set; }

        public DateTime RecordedAt { get; set; }

        /// <summary><c>Telephone</c>, <c>InPerson</c>, <c>Other</c>.</summary>
        public string Channel { get; set; } = string.Empty;

        public string? ChannelNote { get; set; }

        public bool ReadBackConfirmed { get; set; }

        /// <summary><b>Sensitif</b> — yang dibacakan penerima.</summary>
        public string ReadBackText { get; set; } = string.Empty;

        /// <summary>Sama pada laporan-laporan yang dicatat sekaligus (37.10 butir 5).</summary>
        public Guid? RecordingBatchId { get; set; }
    }

    public class LabCriticalReadBackAddendumResponse
    {
        /// <summary><b>Sensitif</b>.</summary>
        public string Content { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;

        public string ActorName { get; set; } = string.Empty;

        public DateTime RecordedAt { get; set; }
    }

    /// <summary>Rincian kejadian = ruas daftar pantau + isi di bawah (<c>r53</c> 48.2).</summary>
    public class LabCriticalEventDetailResponse : LabCriticalEventListItemResponse
    {
        /// <summary>Tepat satu dari ini dan <see cref="PathologyReportId"/> terisi.</summary>
        public Guid? LabExaminationId { get; set; }

        public Guid? PathologyReportId { get; set; }

        /// <summary>Ringkasan beku saat rilis — <b>sensitif</b>.</summary>
        public string CriticalSummary { get; set; } = string.Empty;

        public List<LabCriticalEventLevelResponse> Levels { get; set; } = new();

        public List<LabCriticalEventAttemptResponse> Attempts { get; set; } = new();

        public List<LabCriticalEventEscalationResponse> Escalations { get; set; } = new();

        public LabCriticalReadBackReportResponse? ReadBackReport { get; set; }

        /// <summary>Urut waktu.</summary>
        public List<LabCriticalReadBackAddendumResponse> Addenda { get; set; } = new();

        /// <summary>Pengguna memegang <c>LabCriticalEvent : Report</c> dan kejadian belum tuntas.</summary>
        public bool CanReport { get; set; }
    }

    /// <summary>Hitungan satu disiplin; keadaan saling lepas (satu kejadian dihitung pada satu keadaan saja).</summary>
    public class LabCriticalEventDisciplineSummaryResponse
    {
        public string Discipline { get; set; } = string.Empty;

        public string DisciplineLabel { get; set; } = string.Empty;

        /// <summary>Belum tuntas = <see cref="Open"/> + <see cref="Overdue"/> + <see cref="Escalated"/>.</summary>
        public int Unresolved { get; set; }

        public int Open { get; set; }

        /// <summary>Lewat batas waktu tingkat 1, belum tereskalasi.</summary>
        public int Overdue { get; set; }

        public int Escalated { get; set; }

        /// <summary>Belum tuntas dan dibuka tanpa setelan batas waktu.</summary>
        public int WithoutSla { get; set; }

        /// <summary>Belum tuntas dan punya percobaan pemberitahuan <c>GaveUp</c>.</summary>
        public int NotificationGaveUp { get; set; }
    }

    public class LabCriticalEventSummaryResponse
    {
        public List<LabCriticalEventDisciplineSummaryResponse> Disciplines { get; set; } = new();

        /// <summary>Jumlah seluruh disiplin yang tampil.</summary>
        public LabCriticalEventDisciplineSummaryResponse Total { get; set; } = new();
    }

    public class LabCriticalEventFilterMetadataResponse
    {
        public List<LabEnumOptionResponse> Disciplines { get; set; } = new();

        /// <summary>Nilai ruas <c>state</c>: <c>Unresolved</c>, <c>Open</c>, <c>Overdue</c>, <c>Escalated</c>, <c>Resolved</c>, <c>All</c>.</summary>
        public List<LabSortOptionResponse> States { get; set; } = new();

        public string DefaultState { get; set; } = "Unresolved";

        public List<LabSortOptionResponse> SortOptions { get; set; } = new();

        public List<string> SortDirections { get; set; } = new();

        public List<int> PageSizeOptions { get; set; } = new();

        /// <summary>Sarana laporan baca ulang (<c>channel</c>).</summary>
        public List<LabEnumOptionResponse> ReportChannels { get; set; } = new();

        /// <summary>Hasil WhatsApp manual (<c>outcome</c>): <c>Sent</c>, <c>Failed</c>.</summary>
        public List<LabSortOptionResponse> WhatsAppOutcomes { get; set; } = new();

        public List<LabQueryParameterInfoResponse> QueryParameters { get; set; } = new();
    }

    /// <summary>Satu pilihan penerima laporan baca ulang.</summary>
    public class LabCriticalRecipientOption
    {
        /// <summary><c>OrderingDoctor</c>, <c>Dpjp</c>, <c>EscalationLevel</c> — penerima kejadian; kosong untuk dokter dari daftar jaga/aktif.</summary>
        public string? Role { get; set; }

        /// <summary><i>Dokter pemesan</i>, <i>DPJP</i>, <i>Penerima eskalasi tingkat n</i>.</summary>
        public string? RoleLabel { get; set; }

        /// <summary>Kirim sebagai <c>recipientDoctorId</c>.</summary>
        public Guid? DoctorId { get; set; }

        /// <summary>Kirim sebagai <c>recipientUserId</c> bila <see cref="DoctorId"/> kosong.</summary>
        public Guid? UserId { get; set; }

        /// <summary>
        /// Nama. Bila <see cref="DoctorId"/> dan <see cref="UserId"/> sama-sama kosong (mis. dokter
        /// perujuk luar), kirim sebagai <c>recipientName</c> ketikan.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>Nomor WhatsApp data induk dokter, bila ada.</summary>
        public string? WhatsAppNumber { get; set; }
    }

    /// <summary>
    /// Pilihan penerima: penerima utama kejadian lebih dulu, lalu dokter dari
    /// <c>LabConfirmingDoctorResolver</c> (dokter kunjungan, dokter jaga, atau jalur jatuh dokter aktif).
    /// </summary>
    public class LabCriticalRecipientOptionsResponse
    {
        public List<LabCriticalRecipientOption> EventRecipients { get; set; } = new();

        public LabDoctorOption? AttendingDoctor { get; set; }

        public List<LabDoctorOption> OnDutyDoctors { get; set; } = new();

        public bool OnDutyScheduleAvailable { get; set; }

        public List<LabDoctorOption> FallbackDoctors { get; set; } = new();

        public string? FallbackNote { get; set; }

        public bool FallbackTruncated { get; set; }
    }

    /// <summary>
    /// Mencatat laporan baca ulang (<c>r53</c> 48.2). <b>Tidak ada ruas pelapor</b> — pelapor selalu
    /// akun yang login (<c>AC-408</c>); ruas pelapor yang dikirim diabaikan.
    /// </summary>
    public class RecordLabCriticalReadBackRequest
    {
        /// <summary>Salah satu dari tiga cara penerima: dokter dari <c>recipient-options</c>.</summary>
        public Guid? RecipientDoctorId { get; set; }

        /// <summary>Salah satu: pengguna non-dokter (mis. penerima eskalasi).</summary>
        public Guid? RecipientUserId { get; set; }

        /// <summary>Salah satu: nama penerima ketikan di luar sistem, maks 200.</summary>
        public string? RecipientName { get; set; }

        /// <summary>Wajib, maks 100 — <i>DPJP</i>, <i>Dokter jaga IGD</i>, <i>Perawat ruangan</i>.</summary>
        public string? RecipientRole { get; set; }

        /// <summary>Wajib; ≥ saat kejadian dibuka dan ≤ sekarang + 1 menit.</summary>
        public DateTime? ReportedAt { get; set; }

        /// <summary>Wajib: <c>Telephone</c>, <c>InPerson</c>, atau <c>Other</c>.</summary>
        public string? Channel { get; set; }

        /// <summary>Wajib bila <c>Other</c>, maks 200.</summary>
        public string? ChannelNote { get; set; }

        /// <summary>Wajib <c>true</c>.</summary>
        public bool? ReadBackConfirmed { get; set; }

        /// <summary>Wajib, maks 500 — yang dibacakan penerima.</summary>
        public string? ReadBackText { get; set; }

        /// <summary>Kejadian lain <b>sepesanan</b> yang belum tuntas, dituntaskan dengan isi yang sama.</summary>
        public List<Guid>? AdditionalEventIds { get; set; }
    }

    public class AddLabCriticalReadBackAddendumRequest
    {
        /// <summary>Wajib, maks 1000 — <b>sensitif</b>.</summary>
        public string? Content { get; set; }

        /// <summary>Wajib, maks 500.</summary>
        public string? Reason { get; set; }
    }

    public class LabCriticalWhatsAppPreparationResponse
    {
        public string DoctorName { get; set; } = string.Empty;

        /// <summary>Nomor ternormalkan <c>62…</c>.</summary>
        public string WhatsAppNumber { get; set; } = string.Empty;

        /// <summary>Tanpa nama pasien, nama pemeriksaan, nilai, maupun diagnosis (37.10 butir 9).</summary>
        public string MessageText { get; set; } = string.Empty;

        /// <summary><c>https://wa.me/{nomor}?text=…</c>.</summary>
        public string WhatsAppUrl { get; set; } = string.Empty;
    }

    public class RecordLabCriticalWhatsAppAttemptRequest
    {
        /// <summary>Wajib.</summary>
        public Guid? DoctorId { get; set; }

        /// <summary><c>Sent</c> atau <c>Failed</c>.</summary>
        public string? Outcome { get; set; }

        /// <summary>Maks 200, tanpa data klinis.</summary>
        public string? Note { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.LaboratoryManagement.DTOs
{
    // LAB-API-v1 r51 bagian 46.3 — setelan penyerahan hasil kepada pasien (BE-LAB-104). DTO dokumen,
    // ringkasan, dan catatan kirim (46.2) menyusul di berkas yang sama pada BE-LAB-105..107 dan BE-LAB-41.

    /// <summary>Perubahan aktivasi penyerahan hasil untuk satu disiplin (jenis <i>Status</i>).</summary>
    public class ChangeLabPatientDeliveryActivationRequest
    {
        /// <summary>Keadaan yang diminta; harus berbeda dari keadaan kini (<c>VAL-178</c>).</summary>
        public bool Enabled { get; set; }

        /// <summary>Alasan perubahan, wajib (penjaga layanan, pola <c>CancelLabOrderRequest</c>).</summary>
        [MaxLength(500)]
        public string? Reason { get; set; }

        /// <summary>Wajib <c>true</c> saat mengaktifkan: daftar pemeriksaan sensitif sudah ditetapkan, termasuk bila kosong.</summary>
        public bool SensitiveListConfirmed { get; set; }
    }

    /// <summary>Menandai satu jenis pemeriksaan sebagai sensitif (jenis <i>Create</i>).</summary>
    public class AddLabSensitiveProcedureRequest
    {
        [Required]
        public Guid ProcedureId { get; set; }

        [MaxLength(500)]
        public string? Note { get; set; }
    }

    /// <summary>Mencabut penanda sensitif (jenis <i>Status</i>).</summary>
    public class RemoveLabSensitiveProcedureRequest
    {
        /// <summary>Alasan pencabutan, wajib (penjaga layanan).</summary>
        [MaxLength(500)]
        public string? Reason { get; set; }
    }

    /// <summary>Keadaan setelan penyerahan hasil: aktivasi PK dan Mikrobiologi beserta daftar sensitif.</summary>
    public class LabPatientDeliverySettingResponse
    {
        public List<LabPatientDeliveryDisciplineResponse> Disciplines { get; set; } = new();

        public List<LabSensitiveProcedureResponse> SensitiveProcedures { get; set; } = new();

        /// <summary>
        /// <c>LabPatientResult:VerificationBaseUrl</c> sudah diisi. Selama <c>false</c>, aktivasi ditolak
        /// (<c>VAL-178</c>, 34.10 no. 12).
        /// </summary>
        public bool VerificationBaseUrlConfigured { get; set; }
    }

    /// <summary>Keadaan aktivasi satu disiplin; perubahan terakhir kosong bila belum pernah diubah.</summary>
    public class LabPatientDeliveryDisciplineResponse
    {
        /// <summary>Nama enum, mis. <c>ClinicalPathology</c>.</summary>
        public string Discipline { get; set; } = string.Empty;

        public string DisciplineName { get; set; } = string.Empty;

        public bool Enabled { get; set; }

        public DateTime? ChangedAt { get; set; }

        public string? ChangedByName { get; set; }

        public string? Reason { get; set; }
    }

    /// <summary>Satu baris jejak aktivasi.</summary>
    public class LabPatientDeliveryActivationResponse
    {
        public Guid Id { get; set; }

        public string Discipline { get; set; } = string.Empty;

        public bool Enabled { get; set; }

        public string Reason { get; set; } = string.Empty;

        public bool SensitiveListConfirmed { get; set; }

        public Guid ChangedByUserId { get; set; }

        public string? ChangedByName { get; set; }

        public DateTime ChangedAt { get; set; }
    }

    /// <summary>Satu jenis pemeriksaan yang ditandai sensitif.</summary>
    public class LabSensitiveProcedureResponse
    {
        public Guid Id { get; set; }

        public Guid ProcedureId { get; set; }

        public string ProcedureCode { get; set; } = string.Empty;

        public string ProcedureName { get; set; } = string.Empty;

        public string? Note { get; set; }

        public string? MarkedByName { get; set; }

        public DateTime MarkedAt { get; set; }
    }

    // LAB-API-v1 r51 bagian 46.2 — ringkasan dokumen hasil pasien (BE-LAB-106).

    /// <summary>Ringkasan dokumen hasil untuk pasien satu order (jenis <i>Response</i>).</summary>
    public class LabPatientResultSummaryResponse
    {
        public Guid LabOrderId { get; set; }

        /// <summary>Nama enum disiplin order: <c>ClinicalPathology</c>, <c>Microbiology</c>, <c>AnatomicalPathology</c>; kosong bila order lama tanpa disiplin.</summary>
        public string? Discipline { get; set; }

        /// <summary>Versi berlaku; kosong bila belum terbit.</summary>
        public LabPatientResultVersionResponse? CurrentVersion { get; set; }

        /// <summary>Seluruh versi, terbaru di atas.</summary>
        public List<LabPatientResultVersionResponse> Versions { get; set; } = new();

        /// <summary>Putusan gerbang penyerahan — sama dengan penolakan 409 setiap tindakan penyerahan.</summary>
        public LabPatientDeliveryGateResponse Gate { get; set; } = new();

        /// <summary>Order memuat pemeriksaan tak-batal yang ada di daftar sensitif.</summary>
        public bool RequiresSensitiveApproval { get; set; }

        /// <summary>Jumlah catatan Terkirim seluruh versi (INV-76).</summary>
        public int SentCount { get; set; }

        /// <summary>Ada Terkirim atas versi yang digantikan dan belum ada Terkirim atas versi berlaku.</summary>
        public bool NeedsResend { get; set; }

        /// <summary>Nomor WhatsApp pasien ternormalkan dan tersamar (mis. 6281****7890); kosong bila tidak ada atau tidak valid.</summary>
        public string? DestinationMasked { get; set; }

        /// <summary>Catatan pengiriman, terbaru di atas.</summary>
        public List<LabPatientResultDeliveryResponse> Deliveries { get; set; } = new();

        /// <summary>Keputusan persetujuan penyerahan hasil sensitif, terbaru di atas.</summary>
        public List<LabPatientResultApprovalResponse> Approvals { get; set; } = new();
    }

    /// <summary>Satu versi dokumen. Token verifikasi tidak pernah dikirim.</summary>
    public class LabPatientResultVersionResponse
    {
        public int VersionNumber { get; set; }

        /// <summary>Nomor dokumen tercetak, mis. PK-26-000123-V1.</summary>
        public string DocumentNumber { get; set; } = string.Empty;

        /// <summary><c>Current</c> atau <c>Superseded</c>.</summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>Waktu terbit, UTC.</summary>
        public DateTime IssuedAt { get; set; }

        public DateTime? SupersededAt { get; set; }
    }

    /// <summary>Putusan gerbang penyerahan (34.4).</summary>
    public class LabPatientDeliveryGateResponse
    {
        public bool CanDeliver { get; set; }

        /// <summary>DisciplineNotSupported, OrderNotCompleted, DocumentNotReady, DeliveryNotActivated, SensitiveApprovalPending, SensitiveApprovalRejected.</summary>
        public string? BlockReasonCode { get; set; }

        /// <summary>Alasan berbahasa Indonesia untuk ditampilkan apa adanya.</summary>
        public string? BlockReason { get; set; }
    }

    /// <summary>Satu catatan upaya kirim. Nomor tujuan selalu tersamar.</summary>
    public class LabPatientResultDeliveryResponse
    {
        public Guid Id { get; set; }

        public int VersionNumber { get; set; }

        /// <summary><c>WhatsAppManual</c>.</summary>
        public string Channel { get; set; } = string.Empty;

        /// <summary><c>Sent</c> atau <c>Failed</c>.</summary>
        public string Outcome { get; set; } = string.Empty;

        /// <summary><c>NotRegisteredOnWhatsApp</c>, <c>PatientRefused</c>, atau <c>Other</c> bila gagal.</summary>
        public string? FailureReason { get; set; }

        public string? FailureNote { get; set; }

        /// <summary>Snapshot nomor tujuan, tersamar bagi setiap pembaca.</summary>
        public string? DestinationMasked { get; set; }

        public string? RecordedByName { get; set; }

        public DateTime RecordedAt { get; set; }
    }

    /// <summary>Satu keputusan persetujuan penyerahan hasil sensitif.</summary>
    public class LabPatientResultApprovalResponse
    {
        public Guid Id { get; set; }

        public int VersionNumber { get; set; }

        /// <summary><c>Approved</c> atau <c>Rejected</c>.</summary>
        public string Decision { get; set; } = string.Empty;

        public string? Reason { get; set; }

        public string? DecidedByName { get; set; }

        public DateTime DecidedAt { get; set; }
    }

    // ---------------------------------------------------------------- BE-LAB-41 (r51 46.2)

    /// <summary>
    /// Bahan membuka WhatsApp untuk satu order: nomor tujuan ternormalkan dari data induk, teks pesan
    /// (34.10 no. 9 — tanpa nama pasien dan tanpa hasil), versi, dan nama berkas. Sandi tidak dikirim.
    /// </summary>
    public class LabPatientResultWhatsAppPreparationResponse
    {
        public int VersionNumber { get; set; }

        /// <summary>Nomor utuh ternormalkan <c>628…</c> — hanya bagi pemegang <c>LabPatientResult : Send</c>.</summary>
        public string Destination { get; set; } = string.Empty;

        public string MessageText { get; set; } = string.Empty;

        /// <summary>Nama berkas salinan, mis. <c>PK-26-000123-V1.pdf</c>.</summary>
        public string FileName { get; set; } = string.Empty;
    }

    /// <summary>Mencatat hasil satu upaya kirim manual (jenis <i>Create</i>; <c>VAL-171</c>, <c>VAL-172</c>).</summary>
    public class RecordLabPatientResultDeliveryRequest
    {
        /// <summary>Versi yang dikirim; wajib versi berlaku (<c>VAL-170</c>).</summary>
        public int VersionNumber { get; set; }

        /// <summary><c>Sent</c> atau <c>Failed</c>.</summary>
        public string? Outcome { get; set; }

        /// <summary>Wajib bila <c>Failed</c>: <c>NotRegisteredOnWhatsApp</c>, <c>PatientRefused</c>, atau <c>Other</c>; dilarang bila <c>Sent</c>.</summary>
        public string? FailureReason { get; set; }

        /// <summary>Wajib (tidak kosong sesudah <i>trim</i>) bila alasan <c>Other</c>; dilarang bila <c>Sent</c>.</summary>
        [MaxLength(500)]
        public string? FailureNote { get; set; }

        /// <summary>GUID dari layar, satu per upaya; kiriman ulang dengan id sama tidak menambah catatan.</summary>
        public Guid ClientRequestId { get; set; }
    }

    // ---------------------------------------------------------------- BE-LAB-107 (r51 46.2)

    /// <summary>Keputusan penyetuju kedua atas satu versi bersensitif (jenis <i>Status</i>; <c>VAL-175</c>).</summary>
    public class DecideLabPatientResultApprovalRequest
    {
        /// <summary><c>Approved</c> atau <c>Rejected</c>.</summary>
        public string? Decision { get; set; }

        /// <summary>Wajib (tidak kosong sesudah <i>trim</i>) bila <c>Rejected</c>; maks. 1000 karakter.</summary>
        [MaxLength(1000)]
        public string? Reason { get; set; }
    }
}

using System.Security.Claims;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Services
{
    /// <summary>Hak seorang pengguna atas satu dokumen Pengadaan, dilihat dari sisi lampiran.</summary>
    public enum ProcurementDocumentAccessLevel
    {
        /// <summary>Dokumen tidak ada atau di luar cakupan pengguna → 404.</summary>
        None = 0,

        /// <summary>Boleh melihat dan mengunduh lampiran, tetapi dokumen sudah final atau bukan haknya untuk diubah.</summary>
        Read = 1,

        /// <summary>Boleh menambah dan menarik lampiran (dokumen masih dapat diubah pengguna ini).</summary>
        Edit = 2
    }

    /// <summary>
    /// Sebab pengguna yang dapat membaca dokumen tidak boleh mengubah lampirannya (BE-PBJ-018; PBJ-DEC-152,
    /// PBJ-PP-VAL 1.4 bagian 3.1). Penyedia memeriksa keadaan dokumen lebih dulu, baru hak pengguna (PBJ-ASM-010).
    /// </summary>
    public enum ProcurementAttachmentEditDenialReason
    {
        /// <summary>Isi dokumen sudah dikunci keputusan (disetujui, ditolak, dibatalkan, selesai, digantikan) → 409 PBJ-VAL-083.</summary>
        DocumentFinal = 1,

        /// <summary>Dokumen belum diputuskan tetapi di luar jendela unggah, atau jenisnya tidak menerima lampiran → 409 PBJ-VAL-083.</summary>
        OutsideUploadWindow = 2,

        /// <summary>Dokumen di dalam jendela unggah, tetapi pengguna bukan pemegang hak ubahnya → 403 PBJ-VAL-084.</summary>
        NotPermitted = 3
    }

    /// <summary>
    /// Jawaban penyedia atas pertanyaan "mengapa pengguna ini tidak boleh mengubah lampiran?" (BE-PBJ-018).
    /// <see cref="Message"/> dipakai untuk sebab 409; sebab 403 selalu memakai <see cref="NotPermittedMessage"/>.
    /// </summary>
    /// <example>
    /// PR yang sedang diproses: <c>OutsideWindow("Pengajuan sedang diproses; …")</c>. PR draf milik rekan: <c>NotPermitted</c>.
    /// </example>
    public sealed record ProcurementAttachmentEditDenial(ProcurementAttachmentEditDenialReason Reason, string Message)
    {
        public const string FinalMessage = "Dokumen sudah final; lampiran tidak dapat diubah.";
        public const string NotPermittedMessage = "Anda tidak berhak mengubah lampiran dokumen ini.";

        /// <summary>Dokumen sudah diputuskan; pesan sama untuk semua jenis dokumen.</summary>
        public static ProcurementAttachmentEditDenial Final { get; } =
            new(ProcurementAttachmentEditDenialReason.DocumentFinal, FinalMessage);

        /// <summary>Pengguna tidak berhak mengubah dokumen yang masih di dalam jendela unggah.</summary>
        public static ProcurementAttachmentEditDenial NotPermitted { get; } =
            new(ProcurementAttachmentEditDenialReason.NotPermitted, NotPermittedMessage);

        /// <summary>Dokumen sedang diproses; <paramref name="message"/> adalah pesan per jenis dokumen (PBJ-PP-VAL 1.4 bagian 3.1).</summary>
        public static ProcurementAttachmentEditDenial OutsideWindow(string message) =>
            new(ProcurementAttachmentEditDenialReason.OutsideUploadWindow, message);
    }

    /// <summary>
    /// Penentu hak atas dokumen induk lampiran (BE-PBJ-004). Setiap jenis dokumen
    /// (<c>ProcurementDocumentTypes</c>) mendaftarkan satu penyedia lewat DI pada task yang membuat
    /// dokumennya (BE-PBJ-006 untuk PR, BE-PBJ-009 untuk rencana, dst.).
    /// </summary>
    /// <remarks>
    /// Interface ini titik perluasan, bukan abstraksi service biasa: lampiran tidak boleh mengenal
    /// aturan tiap dokumen. <b>Fail-closed:</b> jenis dokumen tanpa penyedia dijawab
    /// <see cref="ProcurementDocumentAccessLevel.None"/>, sehingga lampirannya tidak dapat dibaca
    /// maupun ditambah sampai dokumen pemiliknya ada.
    /// </remarks>
    public interface IProcurementDocumentAccessProvider
    {
        /// <summary>Jenis dokumen yang dilayani, contoh <c>PBJ_PR</c>.</summary>
        string DocumentType { get; }

        Task<ProcurementDocumentAccessLevel> GetAccessAsync(
            ClaimsPrincipal user,
            Guid documentId,
            CancellationToken cancellationToken);

        /// <summary>
        /// Apakah pengguna yang boleh membaca dokumen juga boleh membaca isi lampirannya (BE-PBJ-015; PBJ-DEC-104).
        /// Bawaan <c>true</c>, sehingga jenis dokumen lain tidak berubah. Bila <c>false</c>, daftar lampiran kosong dan
        /// unduhan dijawab 404, sedangkan tab Persetujuan dokumen tetap terbuka. Contoh: lampiran RKB unit lain yang
        /// angkanya masih tertutup bagi petugas Pengadaan tanpa <c>ReadAmount</c>.
        /// </summary>
        Task<bool> CanReadAttachmentsAsync(
            ClaimsPrincipal user,
            Guid documentId,
            CancellationToken cancellationToken) => Task.FromResult(true);

        /// <summary>
        /// Sebab penolakan ubah lampiran (BE-PBJ-018; PBJ-DEC-152). Hanya dipanggil layanan lampiran sesudah
        /// <see cref="GetAccessAsync"/> menjawab <see cref="ProcurementDocumentAccessLevel.Read"/> untuk unggah, ganti versi,
        /// atau tarik. Bawaan <see cref="ProcurementAttachmentEditDenial.Final"/>, sehingga jenis dokumen yang belum
        /// menimpanya tetap menjawab 409 "Dokumen sudah final; …" seperti sebelumnya. Penimpa tidak boleh mengubah siapa
        /// yang mendapat <see cref="ProcurementDocumentAccessLevel.Edit"/>.
        /// </summary>
        Task<ProcurementAttachmentEditDenial> GetEditDenialAsync(
            ClaimsPrincipal user,
            Guid documentId,
            CancellationToken cancellationToken) => Task.FromResult(ProcurementAttachmentEditDenial.Final);
    }
}

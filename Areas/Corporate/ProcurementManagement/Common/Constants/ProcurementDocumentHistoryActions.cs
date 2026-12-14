namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.Constants
{
    /// <summary>
    /// Kode aksi pada riwayat dokumen Pengadaan — <c>permission-audit-matrix.md</c> bagian 5
    /// ("kejadian yang wajib meninggalkan jejak").
    /// </summary>
    public static class ProcurementDocumentHistoryActions
    {
        public const string Create = "CREATE";
        public const string Update = "UPDATE";
        public const string Submit = "SUBMIT";
        public const string StockCheck = "STOCK_CHECK";
        public const string VerifyComplete = "VERIFY_COMPLETE";
        public const string Return = "RETURN";
        public const string Reject = "REJECT";
        public const string Cancel = "CANCEL";
        public const string Withdraw = "WITHDRAW";
        public const string Revise = "REVISE";
        public const string Supersede = "SUPERSEDE";
        public const string WorkflowApproved = "WF_APPROVED";
        public const string WorkflowRejected = "WF_REJECTED";
        public const string WorkflowReturned = "WF_RETURNED";
        public const string Attach = "ATTACH";
        public const string Detach = "DETACH";
        public const string Activate = "ACTIVATE";
        public const string Deactivate = "DEACTIVATE";
        public const string ConvertToPackage = "CONVERT_TO_PACKAGE";
        /// <summary>PR kembali <c>APPROVED</c> karena barisnya dilepas dari paket (BE-PBJ-PS-005; PBJ-DEC-077).</summary>
        public const string ReleaseFromPackage = "RELEASE_FROM_PACKAGE";

        // Manajemen vendor (BE-PBJ-VD-003; PBJ-VD-PERM 1.0 bagian 5): kategori vendor ditambah atau dilepas.
        public const string CategoryAdd = "CATEGORY_ADD";
        public const string CategoryRemove = "CATEGORY_REMOVE";

        // Dokumen legalitas vendor (BE-PBJ-VD-004): diverifikasi petugas selain pengunggah (PBJ-DEC-046).
        public const string Verify = "VERIFY";

        // Jejak dokumen legalitas pada riwayat vendor (PBJ_VENDOR), di samping riwayat dokumennya sendiri.
        public const string DocumentAdd = "DOCUMENT_ADD";
        public const string DocumentVerify = "DOCUMENT_VERIFY";
        public const string DocumentReject = "DOCUMENT_REJECT";
        public const string DocumentCancel = "DOCUMENT_CANCEL";

        // Status Dibatasi vendor (BE-PBJ-VD-006; PBJ-DEC-047).
        public const string Restrict = "RESTRICT";
        public const string RestrictionLift = "RESTRICTION_LIFT";

        // Penilaian vendor (BE-PBJ-VD-008; PBJ-DEC-049): finalisasi oleh orang lain, dan jejaknya di riwayat vendor.
        public const string Finalize = "FINALIZE";
        public const string EvaluationFinal = "EVALUATION_FINAL";
        public const string EvaluationSupersede = "EVALUATION_SUPERSEDE";

        // Usulan blokir/buka blokir vendor pada riwayat vendor (BE-PBJ-VD-007; PBJ-VD-PERM 1.0 bagian 5).
        public const string StatusRequestSubmit = "STATUS_REQUEST_SUBMIT";
        public const string StatusRequestReject = "STATUS_REQUEST_REJECT";
        public const string VendorBlock = "VENDOR_BLOCK";
        public const string VendorUnblock = "VENDOR_UNBLOCK";

        // Pemilihan penyedia (BE-PBJ-PS-001; PBJ-PS-PERM 1.0 bagian 5). Paket (PBJ_PACKAGE): baris PR masuk/keluar,
        // buka ulang persiapan, pecah, catat nomor PO. RFQ (PBJ_RFQ): kirim, perpanjang batas waktu, tutup, gagal, catatan
        // penawaran, negosiasi. Penetapan (PBJ_PACKAGE_AWARD): tidak dapat diterapkan dan cabut.
        public const string LineAdd = "LINE_ADD";
        public const string LineRemove = "LINE_REMOVE";
        public const string Reopen = "REOPEN";
        public const string Split = "SPLIT";
        public const string RecordOrder = "RECORD_ORDER";
        public const string Send = "SEND";
        public const string DeadlineExtend = "DEADLINE_EXTEND";
        public const string Close = "CLOSE";
        public const string Fail = "FAIL";
        public const string QuotationRecord = "QUOTATION_RECORD";
        public const string QuotationUpdate = "QUOTATION_UPDATE";
        public const string QuotationVoid = "QUOTATION_VOID";
        public const string Negotiate = "NEGOTIATE";
        public const string NotApplied = "NOT_APPLIED";
        public const string Revoke = "REVOKE";

        /// <summary>
        /// Penetapan disetujui <c>Wfl</c> tetapi belum dapat diterapkan, mis. garis pagu belum ada (BE-PBJ-PS-013; PBJ-DEC-094).
        /// Alasan riwayat memuat sebabnya; diterapkan ulang lewat sinkron ulang.
        /// </summary>
        public const string ApplyFailed = "APPLY_FAILED";

        /// <summary>
        /// Koreksi Keuangan atas jumlah/harga satuan rencana kebutuhan pada tahap Review Keuangan (BE-PBJ-014;
        /// PBJ-DEC-099). Cuplikan menyimpan nilai sebelum–sesudah dan alasan per baris; riwayat hanya ditambah.
        /// </summary>
        public const string FinanceCorrect = "FINANCE_CORRECT";

        /// <summary>
        /// Tanggal janji tahap kontrak digeser manual di dalam masa kontrak (BE-PBJ-KP-007; PBJ-DEC-119). Alasan riwayat =
        /// alasan geser; cuplikan memuat nomor tahap, tanggal lama, dan tanggal baru.
        /// </summary>
        public const string Reschedule = "RESCHEDULE";

        /// <summary>Persen progres tahap jasa dicatat (BE-PBJ-KP-007; PBJ-DEC-136). Alasan riwayat = catatan progres.</summary>
        public const string Progress = "PROGRESS";

        /// <summary>Kendala pelaksanaan dicatat, diubah, atau diselesaikan; status kontrak tidak berubah (PBJ-DEC-136).</summary>
        public const string Issue = "ISSUE";

        /// <summary>
        /// Pemeriksaan kiriman/tahap jasa dicatat beserta BAST dan NCR awalnya (BE-PBJ-KP-008; PBJ-DEC-134). Cuplikan memuat nomor
        /// GR, kuantitas, nomor BAST, dan nomor NCR; dibatalkan memakai <see cref="Cancel"/> dengan alasan.
        /// </summary>
        public const string Inspect = "INSPECT";

        /// <summary>NCR dicatat (awal bersama pemeriksaan atau susulan); cuplikan memuat tingkat dan tindak lanjut (PBJ-DEC-120).</summary>
        public const string NonConformanceOpen = "NCR_OPEN";

        /// <summary>
        /// NCR ditutup setelah tindak lanjut terverifikasi (BE-PBJ-KP-009; PBJ-DEC-120). Catatan tindak lanjut disimpan sebagai
        /// catatan riwayat; cuplikan memuat tingkat, tindak lanjut, dan nomor pemeriksaan.
        /// </summary>
        public const string NonConformanceClose = "NCR_CLOSE";

        /// <summary>
        /// Kontrak diselesaikan (BE-PBJ-KP-011; PBJ-DEC-120, 121): langsung <c>COMPLETED</c>, atau <c>COMPLETION_PENDING_APPROVAL</c> bila
        /// masih ada NCR kritis terbuka. Alasan riwayat = alasan penyelesaian.
        /// </summary>
        public const string Complete = "COMPLETE";

        /// <summary>
        /// Pemutusan kontrak diajukan ke <c>PBJ-KTR-PUTUS</c> (BE-PBJ-KP-011; PBJ-DEC-126). Alasan riwayat = alasan pemutusan; nilai
        /// ber-BAST hanya tersimpan sebagai komitmen, tidak di cuplikan.
        /// </summary>
        public const string Terminate = "TERMINATE";
    }
}

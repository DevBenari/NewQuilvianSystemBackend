namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs
{
    /// <summary>
    /// Kode pengecualian rekonsiliasi jejak pembayaran satu hasil jasa (REC-05, REC-07, REC-08, REC-09, REC-10 master plan).
    /// Kode hanya melaporkan ketidakcocokan; tidak ada yang memperbaiki nilai sumber.
    /// </summary>
    public static class MdfPaymentTraceExceptionCodes
    {
        public const string MedicalFeeTotalMismatch = "MEDICAL_FEE_TOTAL_MISMATCH";
        public const string PaymentRouteConflict = "PAYMENT_ROUTE_CONFLICT";
        public const string PaymentRouteMismatch = "PAYMENT_ROUTE_MISMATCH";
        public const string HandoffAmountMismatch = "HANDOFF_AMOUNT_MISMATCH";
        public const string PayrollClaimMismatch = "PAYROLL_CLAIM_MISMATCH";
        public const string ApPayableMismatch = "AP_PAYABLE_MISMATCH";
        public const string ApBalanceMismatch = "AP_BALANCE_MISMATCH";
        public const string DownstreamCorrectionPending = "DOWNSTREAM_CORRECTION_PENDING";

        /// <summary>
        /// Kode lama (sebelum BE-FIN-ADJ-002). TIDAK LAGI DIKELUARKAN; dipecah menjadi <see cref="PayableAlreadyPaid"/> dan
        /// <see cref="ReductionExceedsOutstanding"/>. Dipertahankan agar rujukan lama tetap terbaca.
        /// </summary>
        public const string OverpaymentReview = "OVERPAYMENT_REVIEW";

        /// <summary>R-2: penyesuaian utang AP (DEBIT) menunggu keputusan padahal utang sudah lunas dibayar (sisa 0, sudah ada pembayaran).</summary>
        public const string PayableAlreadyPaid = "PAYABLE_ALREADY_PAID";

        /// <summary>R-2: penyesuaian utang AP (DEBIT) menunggu keputusan dan nilainya melebihi sisa utang.</summary>
        public const string ReductionExceedsOutstanding = "REDUCTION_EXCEEDS_OUTSTANDING";

        /// <summary>R-2: penyesuaian utang AP (DEBIT) menunggu keputusan dan nilainya sama dengan sisa utang yang belum pernah dibayar (butuh pembatalan penuh terkendali).</summary>
        public const string FullCancellationRequired = "FULL_CANCELLATION_REQUIRED";
    }

    /// <summary>Posisi pembayaran yang diturunkan dari sumbernya (bukan dari jalur bayar).</summary>
    public static class MdfPaymentTraceStatuses
    {
        public const string NotStarted = "NOT_STARTED";
        public const string HandoffCreated = "HANDOFF_CREATED";
        public const string PayrollClaimed = "PAYROLL_CLAIMED";
        public const string PayrollPaid = "PAYROLL_PAID";
        public const string PayableRecognized = "PAYABLE_RECOGNIZED";
        public const string PayablePartial = "PAYABLE_PARTIAL";
        public const string PayablePaid = "PAYABLE_PAID";
        public const string Conflict = "CONFLICT";
    }

    /// <summary>
    /// Jejak lintas modul satu hasil jasa: nilai Medical Fee, penyerahan Finance, klaim Payroll, utang AP, dan koreksi.
    /// Baca-saja; tidak menghitung ulang jasa dan tidak memuat identitas penerima (nama, NIP, pajak).
    /// </summary>
    public class MedicalFeePaymentTraceResponse
    {
        public Guid ServiceFeeId { get; set; }
        public string FeeNumber { get; set; } = string.Empty;
        public string PeriodCode { get; set; } = string.Empty;
        public string FeeStatus { get; set; } = string.Empty;
        public string? PaymentRoute { get; set; }
        public string? PaymentRouteReason { get; set; }

        /// <summary>Penyebab terstruktur jalur (MdfRouteCauses, Fase 6); null pada data sebelum Fase 6.</summary>
        public string? PaymentRouteCause { get; set; }

        public DateTime? ApprovedAt { get; set; }
        public decimal GrossAmount { get; set; }
        public decimal AdjustmentAmount { get; set; }
        public decimal FinalAmount { get; set; }

        /// <summary>Jumlah <c>CalculatedAmount</c> seluruh rincian aktif; pembanding GrossAmount.</summary>
        public decimal DetailTotalAmount { get; set; }

        /// <summary>Posisi pembayaran (<see cref="MdfPaymentTraceStatuses"/>).</summary>
        public string PaymentStatus { get; set; } = MdfPaymentTraceStatuses.NotStarted;

        /// <summary>True bila fee sudah di hilir (penyerahan, utang, atau klaim Payroll): koreksi tidak mengubah hilir langsung, melainkan lewat tindak lanjut hilir atau ditolak 409.</summary>
        public bool IsDownstreamLocked { get; set; }

        public MedicalFeeTraceHandoff? Handoff { get; set; }
        public MedicalFeeTracePayrollClaim? PayrollClaim { get; set; }
        public MedicalFeeTracePayable? Payable { get; set; }
        public MedicalFeeTraceAdjustments Adjustments { get; set; } = new();

        /// <summary>Kode pengecualian (<see cref="MdfPaymentTraceExceptionCodes"/>); kosong = cocok.</summary>
        public List<string> ExceptionCodes { get; set; } = new();
    }

    public class MedicalFeeTraceHandoff
    {
        public string Status { get; set; } = string.Empty;

        /// <summary>Nilai kotor yang disalin saat persetujuan periode (snapshot, tidak ikut berubah).</summary>
        public decimal GrossAmountSnapshot { get; set; }

        public DateTime? AcknowledgedAt { get; set; }
        public string? FailureReason { get; set; }
    }

    public class MedicalFeeTracePayrollClaim
    {
        public string InputNumber { get; set; } = string.Empty;
        public string InputStatus { get; set; } = string.Empty;
        /// <summary>Nominal klaim asal (dibekukan saat klaim; tidak pernah diubah oleh koreksi).</summary>
        public decimal Amount { get; set; }
        public string? RunNumber { get; set; }
        public string? RunStatus { get; set; }

        /// <summary>
        /// Jumlah bertanda input koreksi Payroll aktif (penambah positif, pengurang negatif) atas hasil jasa ini, di run mana pun yang
        /// tidak dibatalkan. Nilai efektif di Payroll = <see cref="Amount"/> + ini; pembanding PAYROLL_CLAIM_MISMATCH.
        /// </summary>
        public decimal CorrectionAmount { get; set; }
        public int CorrectionCount { get; set; }
    }

    public class MedicalFeeTracePayable
    {
        public string PayableNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal OriginalAmount { get; set; }
        public decimal AdjustedAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal OutstandingAmount { get; set; }
        public DateTimeOffset RecognizedAt { get; set; }
    }

    public class MedicalFeeTraceAdjustments
    {
        public int PendingCount { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }

        /// <summary>Jumlah koreksi disetujui bertanda (Addition positif, Deduction negatif); pembanding AdjustmentAmount.</summary>
        public decimal ApprovedNetAmount { get; set; }

        /// <summary>
        /// Tindak lanjut Finance (penyesuaian utang AP) yang lahir dari koreksi hasil jasa ini. Koreksi yang disetujui sesudah
        /// utang diakui menjadi permohonan REQUESTED; nilai utang berubah hanya setelah Finance menyetujuinya.
        /// </summary>
        public int ApRequestedCount { get; set; }
        public int ApApprovedCount { get; set; }
        public int ApRejectedCount { get; set; }

        /// <summary>Koreksi yang sudah diterapkan sebagai input koreksi Payroll aktif (H3). Koreksi disetujui yang tidak muncul di sini
        /// maupun di jalur AP, padahal ada klaim Payroll, berarti inputnya hilang (mis. run penampungnya dibatalkan).</summary>
        public int PayrollAppliedCount { get; set; }
    }
}

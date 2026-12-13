namespace QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Services
{
    /// <summary>Permintaan membuat tagihan iuran untuk satu pendaftaran membership (INT-06).</summary>
    public sealed record MembershipFeeChargeRequest(
        Guid MembershipId,
        Guid PatientId,
        string MemberNumber,
        decimal FeeAmount,
        DateTimeOffset PaymentDueAt,
        Guid ActorUserId);

    public sealed record MembershipFeeChargeRef(Guid ChargeId, string ChargeNumber, bool IsNew);

    /// <summary>Hasil usaha membatalkan tagihan iuran saat membership dibatalkan (CRM-DEC-014, CRM-DEC-029).</summary>
    public enum MembershipFeeCancelOutcome
    {
        /// <summary>Tagihan dibatalkan (atau sudah dibatalkan sebelumnya).</summary>
        Cancelled = 1,

        /// <summary>Membership belum punya tagihan (data sebelum fitur ini); tidak ada yang dibatalkan.</summary>
        NoCharge = 2,

        /// <summary>Uang sudah diterima untuk tagihan ini; pembatalan ditolak dan perlu ditinjau (refund bukan otomatis).</summary>
        PaymentReceived = 3,

        /// <summary>Ada pembayaran yang sedang berjalan; coba lagi pada putaran berikutnya.</summary>
        PaymentInProgress = 4
    }

    /// <summary>Ringkasan tagihan untuk layar CRM; tidak memuat data sensitif penyedia pembayaran.</summary>
    public sealed record MembershipFeeChargeSummary(
        Guid ChargeId,
        string ChargeNumber,
        decimal FeeAmount,
        decimal PaidAmount,
        decimal OutstandingAmount,
        string Status,
        string StatusName,
        DateTimeOffset PaymentDueAt,
        DateTimeOffset? SettledAt,
        DateTimeOffset? MembershipConfirmedAt,
        string? LastPaymentMethodName,
        string? LastPaymentReference,
        string? LastKwitansiNumber,
        bool IsOverdue,
        bool NeedsSync,
        bool RequiresReview,
        string? ReviewReason,
        bool HasReversal = false);

    /// <summary>
    /// Kode status tagihan iuran yang dibaca CRM (BE-CRM-030, `02-backend-architecture.md` 15.1). Nilainya
    /// wajib sama persis dengan konstanta status tagihan milik Billing; Billing boleh merujuk konstanta ini,
    /// tetapi CRM tidak merujuk tipe Billing.
    /// </summary>
    public static class MembershipFeeChargeStatusCodes
    {
        public const string Unpaid = "UNPAID";
        public const string PartiallyPaid = "PARTIALLY_PAID";
        public const string Paid = "PAID";
        public const string Cancelled = "CANCELLED";
    }

    /// <summary>
    /// Satu baris tagihan iuran untuk Rekap Iuran Membership (BE-CRM-030, AG-05 kandidat 3). Kelas dengan
    /// properti <c>init</c> agar dapat diproyeksikan EF Core dan digabung CRM dengan kueri membership.
    /// </summary>
    public sealed class MembershipFeeChargeRecapRow
    {
        public Guid ChargeId { get; init; }

        /// <summary>Kunci gabung ke membership.</summary>
        public Guid MembershipId { get; init; }

        public string ChargeNumber { get; init; } = string.Empty;

        public decimal FeeAmount { get; init; }

        /// <summary>Dana bersih setelah pembalikan; tetap terisi walau tagihan Dibatalkan.</summary>
        public decimal PaidAmount { get; init; }

        /// <summary>Salah satu <see cref="MembershipFeeChargeStatusCodes"/>.</summary>
        public string Status { get; init; } = string.Empty;

        public DateTimeOffset PaymentDueAt { get; init; }

        /// <summary>Waktu lunas; kosong bila tidak Lunas, termasuk sesudah pembalikan.</summary>
        public DateTimeOffset? SettledAt { get; init; }

        public DateTimeOffset? CancelledAt { get; init; }

        /// <summary>Ada minimal satu alokasi pembalik pada tagihan ini.</summary>
        public bool HasReversal { get; init; }
    }

    /// <summary>
    /// Satu baris rincian pembayaran iuran (BE-CRM-030, CRM-DEC-048). Sengaja tanpa nama/ID kasir, catatan
    /// kasir, dan referensi penyedia pembayaran. <c>Status</c>: <c>SUCCEEDED</c>, <c>PENDING</c>, atau
    /// <c>REVERSED</c>; tender lain bukan pembayaran dan tidak dikembalikan.
    /// </summary>
    public sealed record MembershipFeePaymentLine(
        Guid TenderId,
        DateTimeOffset OccurredAt,
        string PaymentMethodName,
        decimal Amount,
        string? KwitansiNumber,
        string Status,
        DateTimeOffset? ReversedAt);

    /// <summary>
    /// Pintu CRM ke Billing untuk tagihan iuran (`integration-contract.md` INT-06). Diimplementasikan oleh
    /// Billing; didefinisikan di sisi CRM supaya CRM tidak bergantung pada tipe internal Billing dan
    /// supaya tidak ada siklus dependensi (Billing memanggil balik CRM lewat
    /// <see cref="PatientMembershipFeeLinkService"/>, INT-05).
    /// </summary>
    public interface IMembershipFeeChargePort
    {
        /// <summary>
        /// Membuat tagihan iuran untuk membership, idempotent menurut <c>MembershipId</c>. Berjalan di
        /// transaksi pemanggil bila ada, sehingga pendaftaran dan tagihannya berhasil atau gagal bersama.
        /// </summary>
        Task<MembershipFeeChargeRef> EnsureChargeAsync(MembershipFeeChargeRequest request, CancellationToken cancellationToken);

        /// <summary>Membatalkan tagihan milik membership yang dibatalkan; menolak bila uang sudah masuk atau sedang berjalan.</summary>
        Task<MembershipFeeCancelOutcome> CancelChargeAsync(
            Guid membershipId, string reason, Guid actorUserId, CancellationToken cancellationToken);

        Task<IReadOnlyDictionary<Guid, MembershipFeeChargeSummary>> GetSummariesAsync(
            IReadOnlyCollection<Guid> chargeIds, CancellationToken cancellationToken);

        /// <summary>
        /// Mengulang konfirmasi pelunasan yang belum sampai ke membership (tagihan PAID, konfirmasi kosong).
        /// Aman diulang: konfirmasi bersifat idempotent. Mengembalikan jumlah tagihan yang berhasil disinkronkan.
        /// </summary>
        Task<int> RetryUnconfirmedAsync(CancellationToken cancellationToken);

        /// <summary>
        /// Kueri baca tagihan iuran untuk rekap, <b>belum dieksekusi</b>: satu baris per tagihan yang tidak
        /// dihapus. Hanya memakai tabel Billing; CRM yang menggabungkannya dengan membership (AG-05).
        /// </summary>
        IQueryable<MembershipFeeChargeRecapRow> QueryChargeRecapRows();

        /// <summary>Rincian pembayaran satu tagihan, terbaru lebih dulu. Melempar <see cref="KeyNotFoundException"/> bila tagihan tidak ada.</summary>
        Task<IReadOnlyList<MembershipFeePaymentLine>> GetPaymentLinesAsync(Guid chargeId, CancellationToken cancellationToken);
    }
}

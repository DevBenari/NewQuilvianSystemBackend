using System.Security.Cryptography;
using System.Text;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Services;

namespace QuilvianSystemBackend.Tests.PatientManagement.Infrastructure
{
    /// <summary>
    /// Tiruan port tagihan iuran CRM ke Billing (<see cref="IMembershipFeeChargePort"/>, INT-06) untuk uji
    /// crm-membership. Tagihan hanya hidup di memori: tidak memanggil service Billing, jaringan, maupun
    /// basis data.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Yang ditiru adalah janji port, bukan isi Billing. <see cref="EnsureChargeAsync"/> idempotent menurut
    /// <c>MembershipId</c>, dan <c>ChargeId</c>-nya diturunkan dari <c>MembershipId</c> sehingga
    /// deterministik dan berbeda antar-membership. Ini perlu karena
    /// <c>MstPatientMembership.FeeChargeReferenceId</c> berindeks unik: satu ID tetap untuk semua
    /// membership akan menggagalkan pendaftaran kedua pada basis data yang sama.
    /// </para>
    /// <para>
    /// Tagihan tiruan hanya menerima uang lewat <see cref="TerimaDana"/> dan hanya punya pembayaran berjalan
    /// lewat <see cref="TandaiPembayaranBerjalan"/> (BE-CRM-033). Pembatalan meniru urutan pemeriksaan
    /// Billing: sudah batal → <c>Cancelled</c>; dana &gt; 0 → <c>PaymentReceived</c> (diperiksa sebelum pembayaran
    /// berjalan); pembayaran berjalan → <c>PaymentInProgress</c>; selain itu tagihan dibatalkan. Membership
    /// tanpa tagihan dari tiruan ini → <c>NoCharge</c>, sama dengan data sebelum fitur tagihan.
    /// <see cref="RetryUnconfirmedAsync"/> selalu 0. Tagihan tetap tercatat walau transaksi pemanggil
    /// di-rollback; tidak berpengaruh karena setiap pendaftaran memakai <c>MembershipId</c> baru.
    /// </para>
    /// </remarks>
    public sealed class TiruanPortTagihanIuran(Func<DateTimeOffset> sekarang) : IMembershipFeeChargePort
    {
        private readonly Dictionary<Guid, TagihanTiruan> _perMembership = [];
        private readonly List<MembershipFeeChargeRequest> _permintaanTagihan = [];
        private readonly List<Guid> _pembatalanDiminta = [];

        /// <summary>Seluruh permintaan pembuatan tagihan, termasuk panggilan ulang, sesuai urutan.</summary>
        public IReadOnlyList<MembershipFeeChargeRequest> PermintaanTagihan => _permintaanTagihan;

        /// <summary><c>MembershipId</c> yang tagihannya diminta dibatalkan, sesuai urutan.</summary>
        public IReadOnlyList<Guid> PembatalanDiminta => _pembatalanDiminta;

        /// <summary><c>ChargeId</c> tagihan yang dibuat tiruan ini untuk sebuah membership, atau <c>null</c> bila belum ada.</summary>
        public Guid? ChargeIdMilik(Guid membershipId) =>
            _perMembership.TryGetValue(membershipId, out var tagihan) ? tagihan.ChargeId : null;

        /// <summary>Mencatat dana bersih yang diterima Kasir untuk tagihan sebuah membership (menambah).</summary>
        public void TerimaDana(Guid membershipId, decimal nominal) => _perMembership[membershipId].Dibayar += nominal;

        /// <summary>Menandai ada tender yang masih Dibuat/Menunggu untuk tagihan sebuah membership.</summary>
        public void TandaiPembayaranBerjalan(Guid membershipId) => _perMembership[membershipId].PembayaranBerjalan = true;

        /// <summary>Dana bersih tagihan sebuah membership saat ini.</summary>
        public decimal DanaDiterima(Guid membershipId) => _perMembership[membershipId].Dibayar;

        /// <summary>Apakah tagihan sebuah membership sudah dibatalkan lewat port.</summary>
        public bool TagihanDibatalkan(Guid membershipId) => _perMembership[membershipId].Dibatalkan;

        public Task<MembershipFeeChargeRef> EnsureChargeAsync(
            MembershipFeeChargeRequest request,
            CancellationToken cancellationToken)
        {
            _permintaanTagihan.Add(request);

            if (_perMembership.TryGetValue(request.MembershipId, out var ada))
            {
                return Task.FromResult(new MembershipFeeChargeRef(ada.ChargeId, ada.ChargeNumber, IsNew: false));
            }

            var tagihan = new TagihanTiruan(
                TurunkanChargeId(request.MembershipId),
                $"IUR-UJI-{_perMembership.Count + 1:D6}",
                request.FeeAmount,
                request.PaymentDueAt);
            _perMembership.Add(request.MembershipId, tagihan);

            return Task.FromResult(new MembershipFeeChargeRef(tagihan.ChargeId, tagihan.ChargeNumber, IsNew: true));
        }

        public Task<MembershipFeeCancelOutcome> CancelChargeAsync(
            Guid membershipId,
            string reason,
            Guid actorUserId,
            CancellationToken cancellationToken)
        {
            _pembatalanDiminta.Add(membershipId);

            if (!_perMembership.TryGetValue(membershipId, out var tagihan))
            {
                return Task.FromResult(MembershipFeeCancelOutcome.NoCharge);
            }

            if (tagihan.Dibatalkan)
            {
                return Task.FromResult(MembershipFeeCancelOutcome.Cancelled);
            }

            if (tagihan.Dibayar > 0)
            {
                return Task.FromResult(MembershipFeeCancelOutcome.PaymentReceived);
            }

            if (tagihan.PembayaranBerjalan)
            {
                return Task.FromResult(MembershipFeeCancelOutcome.PaymentInProgress);
            }

            tagihan.Dibatalkan = true;
            return Task.FromResult(MembershipFeeCancelOutcome.Cancelled);
        }

        public Task<IReadOnlyDictionary<Guid, MembershipFeeChargeSummary>> GetSummariesAsync(
            IReadOnlyCollection<Guid> chargeIds,
            CancellationToken cancellationToken)
        {
            IReadOnlyDictionary<Guid, MembershipFeeChargeSummary> hasil = _perMembership.Values
                .Where(x => chargeIds.Contains(x.ChargeId))
                .ToDictionary(x => x.ChargeId, Ringkas);

            return Task.FromResult(hasil);
        }

        public Task<int> RetryUnconfirmedAsync(CancellationToken cancellationToken) => Task.FromResult(0);

        /// <summary>
        /// Baris rekap dari tagihan di memori (BE-CRM-030). Kueri ini hanya LINQ-to-Objects: tidak dapat
        /// digabung dengan kueri EF Core; uji yang butuh penggabungan memakai implementasi Billing sungguhan.
        /// </summary>
        public IQueryable<MembershipFeeChargeRecapRow> QueryChargeRecapRows() =>
            _perMembership
                .Select(x => new MembershipFeeChargeRecapRow
                {
                    ChargeId = x.Value.ChargeId,
                    MembershipId = x.Key,
                    ChargeNumber = x.Value.ChargeNumber,
                    FeeAmount = x.Value.FeeAmount,
                    PaidAmount = x.Value.Dibayar,
                    Status = StatusDari(x.Value),
                    PaymentDueAt = x.Value.PaymentDueAt,
                    SettledAt = null,
                    CancelledAt = null,
                    HasReversal = false
                })
                .ToList()
                .AsQueryable();

        /// <summary>Tagihan tiruan tidak pernah menerima uang, jadi rinciannya kosong.</summary>
        public Task<IReadOnlyList<MembershipFeePaymentLine>> GetPaymentLinesAsync(Guid chargeId, CancellationToken cancellationToken)
        {
            if (!_perMembership.Values.Any(x => x.ChargeId == chargeId))
            {
                throw new KeyNotFoundException("Tagihan iuran tidak ditemukan.");
            }

            return Task.FromResult<IReadOnlyList<MembershipFeePaymentLine>>([]);
        }

        // Aturan nominal dan status sama dengan pemetaan BillingMembershipFeeService: tagihan batal tidak
        // punya sisa, tagihan terbuka lewat batas bayar terhitung terlambat.
        private MembershipFeeChargeSummary Ringkas(TagihanTiruan tagihan)
        {
            var status = StatusDari(tagihan);

            return new MembershipFeeChargeSummary(
                tagihan.ChargeId,
                tagihan.ChargeNumber,
                tagihan.FeeAmount,
                PaidAmount: tagihan.Dibayar,
                OutstandingAmount: tagihan.Dibatalkan ? 0m : tagihan.FeeAmount - tagihan.Dibayar,
                status,
                status switch
                {
                    BillingMembershipFeeChargeStatuses.Cancelled => "Dibatalkan",
                    BillingMembershipFeeChargeStatuses.Paid => "Lunas",
                    BillingMembershipFeeChargeStatuses.PartiallyPaid => "Dibayar Sebagian",
                    _ => "Belum Dibayar"
                },
                tagihan.PaymentDueAt,
                SettledAt: null,
                MembershipConfirmedAt: null,
                LastPaymentMethodName: null,
                LastPaymentReference: null,
                LastKwitansiNumber: null,
                IsOverdue: !tagihan.Dibatalkan && sekarang() >= tagihan.PaymentDueAt,
                NeedsSync: false,
                RequiresReview: false,
                ReviewReason: null);
        }

        private static string StatusDari(TagihanTiruan tagihan) =>
            tagihan.Dibatalkan ? BillingMembershipFeeChargeStatuses.Cancelled
            : tagihan.Dibayar >= tagihan.FeeAmount ? BillingMembershipFeeChargeStatuses.Paid
            : tagihan.Dibayar > 0 ? BillingMembershipFeeChargeStatuses.PartiallyPaid
            : BillingMembershipFeeChargeStatuses.Unpaid;

        private static Guid TurunkanChargeId(Guid membershipId)
        {
            var digest = SHA256.HashData(Encoding.UTF8.GetBytes("tagihan-iuran-uji:" + membershipId.ToString("N")));
            return new Guid(digest.AsSpan(0, 16));
        }

        private sealed class TagihanTiruan(Guid chargeId, string chargeNumber, decimal feeAmount, DateTimeOffset paymentDueAt)
        {
            public Guid ChargeId { get; } = chargeId;

            public string ChargeNumber { get; } = chargeNumber;

            public decimal FeeAmount { get; } = feeAmount;

            public DateTimeOffset PaymentDueAt { get; } = paymentDueAt;

            public bool Dibatalkan { get; set; }

            public decimal Dibayar { get; set; }

            public bool PembayaranBerjalan { get; set; }
        }
    }
}

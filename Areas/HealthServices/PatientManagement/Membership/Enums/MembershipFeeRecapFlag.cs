namespace QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Enums
{
    /// <summary>Tanda baris rekap iuran (DC-16). Tanpa bawaan: tanpa saringan berarti semua baris.</summary>
    public enum MembershipFeeRecapFlag
    {
        /// <summary>"Tidak Sesuai": status bayar dan status membership tidak cocok.</summary>
        Mismatch = 1,

        /// <summary>"Batal – Perlu Refund": batal sebelum pernah aktif (atau salah input) dengan dana bersih &gt; 0.</summary>
        RefundPending = 2,

        /// <summary>"Pembayaran Dibalik": tagihan memuat alokasi pembalik.</summary>
        Reversed = 3
    }
}

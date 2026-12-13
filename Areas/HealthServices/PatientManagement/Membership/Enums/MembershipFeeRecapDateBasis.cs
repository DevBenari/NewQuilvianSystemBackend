namespace QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Enums
{
    /// <summary>Dasar rentang tanggal rekap iuran (CRM-DEC-038, CRM-ASM-002).</summary>
    public enum MembershipFeeRecapDateBasis
    {
        /// <summary>Tanggal daftar WIB (<c>JoinDate</c>). Bawaan.</summary>
        Registration = 1,

        /// <summary>Waktu lunas tagihan (<c>SettledAt</c>) menurut hari WIB. Yang belum lunas tidak ikut.</summary>
        Paid = 2
    }
}

using QuilvianSystemBackend.Areas.Administrator.MasterData.Enums;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.Membership.Enums;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.DTOs
{
    // crm-membership BE-CRM-031 — Rekap Iuran Membership (API v3, CRM-DEC-036 s.d. 042, 046, 048).

    public class PatientMembershipFeeRecapQuery
    {
        /// <summary>`New` (bawaan), `Renewal`, `Upgrade`, atau `All`. Nilai lain, termasuk `LegacyImport`, ditolak 400 (VAL-23).</summary>
        public string? RegistrationType { get; set; }

        /// <summary>`Registration` (bawaan, tanggal daftar WIB) atau `Paid` (hari WIB waktu lunas; yang belum lunas tidak ikut).</summary>
        public string? DateBasis { get; set; }

        /// <summary>Tanggal kalender WIB `yyyy-MM-dd`. Bawaan tanggal 1 bulan berjalan WIB.</summary>
        public DateTime? StartDate { get; set; }

        /// <summary>Tanggal kalender WIB `yyyy-MM-dd`, ikut dihitung. Bawaan hari terakhir bulan berjalan WIB. Tidak boleh sebelum `startDate` (VAL-24).</summary>
        public DateTime? EndDate { get; set; }

        /// <summary>`UNPAID`, `PARTIALLY_PAID`, `PAID`, `CANCELLED`, atau `NO_CHARGE` (belum ada tagihan). Kosong = semua.</summary>
        public string? PaymentStatus { get; set; }

        public MembershipStatus? MembershipStatus { get; set; }

        public Guid? MembershipTierId { get; set; }

        /// <summary>`Mismatch`, `RefundPending`, atau `Reversed`. Kosong = semua baris.</summary>
        public string? Flag { get; set; }

        /// <summary>3–100 karakter (VAL-26). Mencocokkan nomor membership, nomor tagihan, No. RM, atau nama pasien.</summary>
        public string? Search { get; set; }

        /// <summary>`registrationDate`, `paidAt`, `memberNumber`, atau `feeAmount`. Bawaan `registrationDate` (`paidAt` bila `dateBasis = Paid`).</summary>
        public string? SortBy { get; set; }

        /// <summary>`asc` atau `desc` (bawaan).</summary>
        public string? SortDirection { get; set; }

        public int PageNumber { get; set; } = 1;

        /// <summary>Paling banyak 100.</summary>
        public int PageSize { get; set; } = 25;
    }

    public class PatientMembershipFeeRecapItem
    {
        public Guid MembershipId { get; set; }

        public string MemberNumber { get; set; } = string.Empty;

        /// <summary>Kosong bila pendaftaran belum punya tagihan.</summary>
        public Guid? ChargeId { get; set; }

        public string? ChargeNumber { get; set; }

        public Guid PatientId { get; set; }

        /// <summary>Nama dan No. RM saja; NIK, No. Telp, dan alamat tidak dikirim (S6-G-04).</summary>
        public string PatientName { get; set; } = string.Empty;

        public string MedicalRecordNumber { get; set; } = string.Empty;

        public string TierName { get; set; } = string.Empty;

        public MembershipRegistrationType RegistrationType { get; set; }

        public string RegistrationTypeName { get; set; } = string.Empty;

        /// <summary>Tanggal daftar WIB (`JoinDate`).</summary>
        public DateTime RegistrationDate { get; set; }

        /// <summary>Nominal tagihan; bila belum ada tagihan, iuran yang tercatat saat daftar.</summary>
        public decimal FeeAmount { get; set; }

        /// <summary>Dana bersih setelah pembalikan. `0` bila belum ada tagihan.</summary>
        public decimal PaidAmount { get; set; }

        /// <summary>`0` bila tagihan Dibatalkan.</summary>
        public decimal OutstandingAmount { get; set; }

        /// <summary>Batas bayar tagihan (atau membership bila belum ada tagihan).</summary>
        public DateTimeOffset? PaymentDueAt { get; set; }

        public DateTimeOffset? PaidAt { get; set; }

        /// <summary>Kode status Billing, atau `NO_CHARGE` bila belum ada tagihan.</summary>
        public string PaymentStatus { get; set; } = string.Empty;

        public string PaymentStatusName { get; set; } = string.Empty;

        public MembershipStatus MembershipStatus { get; set; }

        public string MembershipStatusName { get; set; } = string.Empty;

        public string? CancellationCategoryName { get; set; }

        public bool IsMismatch { get; set; }

        public string? MismatchReason { get; set; }

        /// <summary>"Batal – Perlu Refund": dibatalkan sebelum pernah aktif (atau karena salah input) dengan dana bersih &gt; 0.</summary>
        public bool IsRefundPending { get; set; }

        public decimal RefundPendingAmount { get; set; }

        public bool HasReversal { get; set; }
    }

    /// <summary>Jumlah atas seluruh baris yang cocok filter, bukan hanya halaman yang tampil.</summary>
    public class PatientMembershipFeeRecapTotals
    {
        public int RowCount { get; set; }

        public decimal TotalFeeAmount { get; set; }

        public decimal TotalPaidAmount { get; set; }

        public decimal TotalOutstandingAmount { get; set; }

        public int RefundPendingCount { get; set; }

        public decimal TotalRefundPendingAmount { get; set; }
    }

    public class PatientMembershipFeeRecapPageResponse : PagedResult<PatientMembershipFeeRecapItem>
    {
        public PatientMembershipFeeRecapTotals Totals { get; set; } = new();
    }

    public class PatientMembershipFeePaymentResponse
    {
        /// <summary>Waktu pembayaran berhasil, atau waktu dicoba bila masih diproses.</summary>
        public DateTimeOffset OccurredAt { get; set; }

        public string PaymentMethodName { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public string? KwitansiNumber { get; set; }

        /// <summary>`SUCCEEDED`, `PENDING`, atau `REVERSED`. Nama kasir, catatan kasir, dan referensi penyedia tidak dikirim (CRM-DEC-048).</summary>
        public string Status { get; set; } = string.Empty;

        public string StatusName { get; set; } = string.Empty;

        public DateTimeOffset? ReversedAt { get; set; }
    }

    public class PatientMembershipFeeRecapOptionResponse
    {
        public string Value { get; set; } = string.Empty;

        public string Label { get; set; } = string.Empty;
    }

    public class PatientMembershipFeeRecapTierOptionResponse
    {
        public Guid Value { get; set; }

        public string Label { get; set; } = string.Empty;
    }

    public class PatientMembershipFeeRecapDefaultFilterResponse
    {
        public string RegistrationType { get; set; } = string.Empty;

        public string DateBasis { get; set; } = string.Empty;

        /// <summary>Tanggal 1 bulan berjalan WIB.</summary>
        public DateTime StartDate { get; set; }

        /// <summary>Hari terakhir bulan berjalan WIB.</summary>
        public DateTime EndDate { get; set; }

        public string SortBy { get; set; } = string.Empty;

        public string SortDirection { get; set; } = string.Empty;

        public int PageSize { get; set; }
    }

    public class PatientMembershipFeeRecapMetadataResponse
    {
        public PatientMembershipFeeRecapDefaultFilterResponse DefaultFilter { get; set; } = new();

        public List<PatientMembershipFeeRecapOptionResponse> RegistrationTypeOptions { get; set; } = new();

        public List<PatientMembershipFeeRecapOptionResponse> DateBasisOptions { get; set; } = new();

        public List<PatientMembershipFeeRecapOptionResponse> PaymentStatusOptions { get; set; } = new();

        public List<PatientMembershipEnumOptionResponse> MembershipStatusOptions { get; set; } = new();

        public List<PatientMembershipFeeRecapOptionResponse> FlagOptions { get; set; } = new();

        /// <summary>Pilihan Tingkat untuk filter; halaman rekap tidak memanggil endpoint master tingkat.</summary>
        public List<PatientMembershipFeeRecapTierOptionResponse> MembershipTierOptions { get; set; } = new();

        public List<PatientMembershipFeeRecapOptionResponse> SortOptions { get; set; } = new();

        public List<string> SortDirections { get; set; } = new();

        public List<int> PageSizeOptions { get; set; } = new();

        /// <summary>Rentang unduhan Excel terpanjang, dalam hari (VAL-25).</summary>
        public int ExportMaxDays { get; set; }
    }
}

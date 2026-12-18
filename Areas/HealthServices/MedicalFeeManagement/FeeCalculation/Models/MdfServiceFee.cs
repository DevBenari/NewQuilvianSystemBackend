using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models
{
    /// <summary>Status hasil jasa medis satu penerima — data-dictionary.md bagian 5.</summary>
    public static class MdfServiceFeeStatuses
    {
        public const string Calculated = "Calculated";
        public const string Verified = "Verified";
        public const string Approved = "Approved";
        public const string HandedOff = "HandedOff";
    }

    /// <summary>
    /// Jalur bayar hasil jasa yang ditetapkan saat periode disetujui — MDF-DES-022, MDF-DES-023, MF-DEC-019, MF-DEC-021.
    /// FINANCE_AP: penerima bukan pegawai, diserahkan ke Finance AP. PAYROLL: pegawai dengan profil payroll aktif, dibayar
    /// bersama gaji. HELD: pegawai tanpa profil payroll aktif atau penerima tidak ditemukan di HR, ditahan dan tidak diserahkan.
    /// </summary>
    public static class MdfPaymentRoutes
    {
        public const string FinanceAp = "FINANCE_AP";
        public const string Payroll = "PAYROLL";
        public const string Held = "HELD";

        /// <summary>Label untuk petugas dan penerima (MDF-API-1.2: paymentRouteLabel).</summary>
        public static readonly IReadOnlyDictionary<string, string> Labels = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [FinanceAp] = "Dibayar Finance",
            [Payroll] = "Dibayar bersama gaji",
            [Held] = "Ditahan"
        };

        public static bool IsKnown(string? value) => value is not null && Labels.ContainsKey(value);
    }

    /// <summary>
    /// Hasil perhitungan jasa medis per penerima per periode (aggregate root) — MDF-DES-010, MDF-DES-012, MF-DEC-005.
    /// Menyimpan akumulasi jasa satu dokter atau staf untuk satu periode kalkulasi.
    /// Pasangan (PeriodId, PayeeType, PayeeReferenceId) wajib unik di antara baris aktif.
    /// FinalAmount = GrossAmount + AdjustmentAmount ditegakkan oleh check constraint basis data.
    /// </summary>
    /// <summary>
    /// Penyebab terstruktur jalur bayar (HR-BE-01, Fase 6). Dipisah dari teks alasan supaya layar tidak menebak dari kalimat.
    /// Nilai Held menandai ada tindakan pemilik data (HR/Payroll/Finance); nilai lain menandai jalur yang sudah pasti.
    /// </summary>
    public static class MdfRouteCauses
    {
        // Jalur pasti
        public const string PayrollActive = "PAYROLL_ACTIVE";
        public const string NotEmployee = "NOT_EMPLOYEE";
        public const string ExternalDoctorValidated = "EXTERNAL_DOCTOR_VALIDATED";
        public const string OwnerDecision = "OWNER_DECISION";

        // Ditahan (fail-closed)
        public const string PersonNotFound = "PERSON_NOT_FOUND";
        public const string IdentityConflict = "IDENTITY_CONFLICT";
        public const string IdentityIncomplete = "IDENTITY_INCOMPLETE";
        public const string StatusMissing = "STATUS_MISSING";
        public const string TypeMissing = "TYPE_MISSING";
        public const string PayrollProfileInactive = "PAYROLL_PROFILE_INACTIVE";
        public const string CategoryUnclassified = "CATEGORY_UNCLASSIFIED";
        public const string HospitalNonPayrollType = "HOSPITAL_NON_PAYROLL_TYPE";
        public const string ExternalContractInvalid = "EXTERNAL_CONTRACT_INVALID";
        public const string NonPayrollUnvalidated = "NON_PAYROLL_UNVALIDATED";

        /// <summary>Pemilik tindakan menurut penyebab Ditahan: HR (data kepegawaian), Payroll (profil), atau Finance/HR (keputusan jalur).</summary>
        public static string OwnerOf(string? cause) => cause switch
        {
            PayrollProfileInactive => "Payroll",
            PersonNotFound or IdentityConflict or IdentityIncomplete or StatusMissing or TypeMissing or CategoryUnclassified => "HR",
            HospitalNonPayrollType or ExternalContractInvalid or NonPayrollUnvalidated => "HR + Finance",
            _ => string.Empty
        };
    }

    /// <summary>Kategori administratif dokter (DEC-11), terpisah dari jalur bayar. Diturunkan dari sumber tenaga kerja di HR.</summary>
    public static class MdfDoctorCategories
    {
        public const string Hospital = "HOSPITAL";
        public const string External = "EXTERNAL";
        public const string Unclassified = "UNCLASSIFIED";
        public const string NotApplicable = "NOT_APPLICABLE";

        public static string Label(string? category) => category switch
        {
            Hospital => "Dokter RS",
            External => "Dokter Luar RS",
            Unclassified => "Belum terklasifikasi",
            NotApplicable => "Bukan dokter",
            _ => "-"
        };
    }

    [Table("MdfServiceFee", Schema = "public")]
    public class MdfServiceFee : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>Nomor unik hasil jasa, contoh: 'SF-202610-DOC-0001'.</summary>
        [Required]
        [MaxLength(50)]
        public string FeeNumber { get; set; } = string.Empty;

        /// <summary>FK ke periode kalkulasi (MdfFeePeriod.Id), DeleteBehavior.Restrict.</summary>
        [Required]
        public Guid PeriodId { get; set; }

        /// <summary>Jenis penerima: Doctor atau Workforce (MdfPayeeTypes).</summary>
        [Required]
        [MaxLength(30)]
        public string PayeeType { get; set; } = MdfPayeeTypes.Doctor;

        /// <summary>Rujukan polimorfik ke MstDoctor atau MstWorkforceProfile. Tanpa FK database.</summary>
        [Required]
        public Guid PayeeReferenceId { get; set; }

        /// <summary>Total nilai kotor jasa medis dari penjumlahan CalculatedAmount seluruh rincian.</summary>
        [Required]
        public decimal GrossAmount { get; set; }

        /// <summary>Total penyesuaian/koreksi berstatus disetujui (dapat bertanda positif atau negatif).</summary>
        [Required]
        public decimal AdjustmentAmount { get; set; }

        /// <summary>Nilai akhir jasa kotor (GrossAmount + AdjustmentAmount), sebelum potongan pajak PPh 21.</summary>
        [Required]
        public decimal FinalAmount { get; set; }

        /// <summary>Status hasil jasa: Calculated, Verified, Approved, HandedOff (MdfServiceFeeStatuses).</summary>
        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = MdfServiceFeeStatuses.Calculated;

        /// <summary>Waktu kalkulasi hasil jasa ini dibuat atau terakhir diperbarui.</summary>
        [Required]
        public DateTime CalculatedAt { get; set; }

        /// <summary>User ID pemverifikasi hasil jasa (wajib berbeda dari ApprovedBy).</summary>
        public Guid? VerifiedBy { get; set; }

        /// <summary>Waktu verifikasi hasil jasa dicatat.</summary>
        public DateTime? VerifiedAt { get; set; }

        /// <summary>User ID penyetujui hasil jasa (wajib berbeda dari VerifiedBy).</summary>
        public Guid? ApprovedBy { get; set; }

        /// <summary>Waktu persetujuan hasil jasa dicatat.</summary>
        public DateTime? ApprovedAt { get; set; }

        /// <summary>
        /// Jalur bayar (MdfPaymentRoutes): FINANCE_AP, PAYROLL, atau HELD. Null sebelum periode disetujui. Wajib terisi untuk
        /// hasil jasa Approved/HandedOff — ditegakkan service karena baris lama diisi backfill migration (MDF-DES-022).
        /// </summary>
        [MaxLength(20)]
        public string? PaymentRoute { get; set; }

        /// <summary>Alasan jalur untuk petugas, tanpa nama orang. Contoh: "Pegawai per 31 Okt 2027; profil payroll belum aktif".</summary>
        [MaxLength(300)]
        public string? PaymentRouteReason { get; set; }

        /// <summary>Waktu (UTC) jalur bayar ditetapkan.</summary>
        public DateTime? PaymentRouteDeterminedAt { get; set; }

        /// <summary>Penyebab terstruktur jalur (<see cref="MdfRouteCauses"/>); null pada data sebelum Fase 6.</summary>
        [MaxLength(40)]
        public string? PaymentRouteCause { get; set; }

        /// <summary>Kategori administratif dokter saat jalur ditentukan (<see cref="MdfDoctorCategories"/>); null pada data sebelum Fase 6.</summary>
        [MaxLength(20)]
        public string? AdministrativeDoctorCategory { get; set; }

        /// <summary>Pengguna yang memutuskan jalur secara manual (cause OWNER_DECISION); null bila jalur ditentukan sistem.</summary>
        public Guid? PaymentRouteDecidedBy { get; set; }

        /// <summary>Salinan MstEmploymentStatus.Id penerima per tanggal akhir periode (MDF-DES-024). Tanpa FK; sensitif.</summary>
        public Guid? EmploymentStatusIdAtPeriodEnd { get; set; }

        /// <summary>Salinan MstEmploymentType.Id penerima per tanggal akhir periode (MDF-DES-024). Tanpa FK; sensitif.</summary>
        public Guid? EmploymentTypeIdAtPeriodEnd { get; set; }

        /// <summary>Token konkurensi optimistik (MDF-DES-005).</summary>
        public Guid RowVersion { get; set; } = Guid.NewGuid();

        public MdfFeePeriod? Period { get; set; }
        public ICollection<MdfServiceFeeDetail> Details { get; set; } = new List<MdfServiceFeeDetail>();
        public ICollection<MdfServiceFeeAdjustment> Adjustments { get; set; } = new List<MdfServiceFeeAdjustment>();
        public MdfFinanceHandoff? FinanceHandoff { get; set; }
    }
}


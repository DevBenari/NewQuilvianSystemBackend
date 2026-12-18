using QuilvianSystemBackend.Areas.Administrator.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models
{
    /// <summary>
    /// Jenis penjamin yang dapat membatasi sebuah baris aturan tarif sharing. Nilainya sama dengan penanda penanggung per baris
    /// tagihan di Billing (<c>BilInvoiceItemPayerAssignment.PayerKind</c>).
    /// </summary>
    public static class MdfSharingPayerKinds
    {
        public const string Cash = "CASH";
        public const string Insurance = "INSURANCE";
        public const string CompanyGuarantor = "COMPANY_GUARANTOR";

        public static readonly string[] All = { Cash, Insurance, CompanyGuarantor };

        public static string? Normalize(string? value) =>
            string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();

        public static string Label(string? kind) => kind switch
        {
            Cash => "Pasien Umum (Tunai)",
            Insurance => "Asuransi",
            CompanyGuarantor => "Perusahaan Penjamin",
            _ => "Semua Penjamin"
        };
    }

    /// <summary>
    /// Baris aturan tarif sharing jasa medis — MDF-DES-009, MF-DEC-004.
    /// Menyatakan persentase hak jasa untuk satu peran (<see cref="RoleId"/>) pada satu lingkup
    /// layanan (<see cref="TariffId"/> atau <see cref="TariffCategoryId"/>).
    /// Perubahan tarif melahirkan baris baru dan mengisi <see cref="SupersededByRuleId"/> pada baris lama;
    /// baris lama tidak pernah diubah agar riwayat perhitungan masa lalu tidak bergeser.
    /// </summary>
    /// <summary>
    /// Basis nilai yang dikalikan persentase aturan (MDF-BE-01, DEC-07). Dinyatakan eksplisit, tidak diturunkan dari nama komponen.
    /// Saat ini hanya <see cref="BillingGross"/> yang dihitung mesin (bruto baris tagihan Billing, sebelum diskon); basis lain
    /// disediakan sebagai nilai tertutup supaya aturan yang memintanya tertahan sebagai belum terhitung, bukan dihitung diam-diam
    /// dengan basis keliru.
    /// </summary>
    public static class MdfSharingBaseTypes
    {
        public const string BillingGross = "BILLING_GROSS";
        public const string ComponentValue = "COMPONENT_VALUE";
        public const string ContractBasis = "CONTRACT_BASIS";

        public static readonly string[] All = { BillingGross, ComponentValue, ContractBasis };

        public static bool IsSupported(string? value) => string.Equals(value, BillingGross, StringComparison.Ordinal);

        public static string Label(string? value) => value switch
        {
            BillingGross => "Bruto tagihan Billing",
            ComponentValue => "Nilai komponen tertentu",
            ContractBasis => "Basis kontrak",
            _ => value ?? "-"
        };
    }

    [Table("MdfSharingRule", Schema = "public")]
    public class MdfSharingRule : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>FK ke kesepakatan induk (MdfSharingAgreement.Id), DeleteBehavior.Cascade.</summary>
        [Required]
        public Guid AgreementId { get; set; }

        /// <summary>FK ke tarif layanan tertentu (MstTariff.Id), DeleteBehavior.Restrict. Null = seluruh layanan.</summary>
        public Guid? TariffId { get; set; }

        /// <summary>FK ke kategori tarif tertentu (MstTariffCategory.Id), DeleteBehavior.Restrict. Null = seluruh kategori.</summary>
        public Guid? TariffCategoryId { get; set; }

        /// <summary>FK ke peran pelaksana jasa medis (MstMedicalFeeRole.Id), DeleteBehavior.Restrict.</summary>
        [Required]
        public Guid RoleId { get; set; }

        /// <summary>
        /// Jenis penjamin yang dicakup baris ini (<see cref="MdfSharingPayerKinds"/>). Null = berlaku untuk semua penjamin
        /// (perilaku semua baris sebelum dimensi penjamin ada).
        /// </summary>
        [MaxLength(30)]
        public string? PayerKind { get; set; }

        /// <summary>
        /// FK ke perusahaan asuransi tertentu (MstInsuranceProvider.Id), DeleteBehavior.Restrict. Hanya boleh terisi bila
        /// <see cref="PayerKind"/> = INSURANCE. Null = seluruh perusahaan asuransi pada jenis penjamin itu.
        /// </summary>
        public Guid? InsuranceProviderId { get; set; }

        /// <summary>Persentase pembagian hak jasa (0.00 .. 100.00).</summary>
        [Required]
        public decimal SharingPercentage { get; set; }

        /// <summary>Basis nilai persentase (<see cref="MdfSharingBaseTypes"/>). Bawaan bruto tagihan Billing (DEC-07).</summary>
        [Required]
        [MaxLength(30)]
        public string SharingBaseType { get; set; } = MdfSharingBaseTypes.BillingGross;

        /// <summary>Tanggal awal berlakunya baris tarif ini.</summary>
        [Required]
        public DateOnly EffectiveStart { get; set; }

        /// <summary>Tanggal akhir berlakunya baris tarif ini. Diisi saat digantikan baris baru.</summary>
        public DateOnly? EffectiveEnd { get; set; }

        /// <summary>FK ke baris aturan baru yang menggantikan baris ini (self-referencing), DeleteBehavior.Restrict.</summary>
        public Guid? SupersededByRuleId { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        public MdfSharingAgreement? Agreement { get; set; }
        public MstTariff? Tariff { get; set; }
        public MstTariffCategory? TariffCategory { get; set; }
        public MstMedicalFeeRole? Role { get; set; }
        public MstInsuranceProvider? InsuranceProvider { get; set; }
        public MdfSharingRule? SupersededByRule { get; set; }
    }
}


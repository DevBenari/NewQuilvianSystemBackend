using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;

// Biaya Ambulans pada Menu Pembayaran. Berbeda dari AddCatalogChargeRequest: selain TariffId, klien mengirim
// data perjalanan (jenis layanan, kategori jarak, lokasi asal/tujuan, jarak). Harga, nama tarif, kuantitas
// (selalu 1 per perjalanan), kategori billing, dan sumber charge TIDAK dikirim klien - semuanya ditetapkan server.
public sealed class AddAmbulanceChargeRequest
{
    public Guid EncounterId { get; set; }
    public Guid TariffId { get; set; }

    /// <summary>ANTAR | JEMPUT.</summary>
    [Required, MaxLength(10)] public string ServiceDirection { get; set; } = string.Empty;

    /// <summary>NEAR | FAR | OUTSIDE_JABODETABEK.</summary>
    [Required, MaxLength(30)] public string DistanceCategory { get; set; } = string.Empty;

    [Required, MaxLength(250)] public string OriginLocation { get; set; } = string.Empty;
    [Required, MaxLength(250)] public string DestinationLocation { get; set; } = string.Empty;

    /// <summary>Jarak perjalanan dalam km, maksimal dua angka desimal. Input petugas, tidak diverifikasi sistem.</summary>
    [Range(
        typeof(decimal),
        "0.01",
        "99999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true)]
    public decimal DistanceKm { get; set; }

    /// <summary>Keterangan tambahan; tidak memengaruhi nominal tarif.</summary>
    [MaxLength(500)] public string? Notes { get; set; }

    public Guid CorrelationId { get; set; }
    public Guid CausationId { get; set; }
}

public sealed class AmbulanceOptionResponse
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

public sealed class AmbulanceDistanceCategoryOptionResponse
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;

    /// <summary>Batas bawah eksklusif (km). Null bila kategori tidak dibatasi jarak.</summary>
    public decimal? MinKmExclusive { get; set; }

    /// <summary>Batas atas inklusif (km). Null bila kategori tidak dibatasi jarak (Luar Jabodetabek: berdasarkan wilayah tujuan).</summary>
    public decimal? MaxKmInclusive { get; set; }
}

public sealed class AmbulanceTariffOptionResponse
{
    public Guid TariffId { get; set; }
    public string TariffCode { get; set; } = string.Empty;
    public string TariffName { get; set; } = string.Empty;
    public string ServiceDirection { get; set; } = string.Empty;
    public string DistanceCategory { get; set; } = string.Empty;

    /// <summary>MstTariff.NormalPrice (tarif RS reguler). Read-only bagi kasir; angka resmi tetap dari backend saat charge dibuat.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Hasil resolusi harga untuk penanggung kunjungan (harga kontrak bila berlaku). Null bila endpoint dipanggil tanpa
    /// konteks kunjungan; tanpa kunjungan sah pun terisi berstatus ESTIMATE agar UI tidak menebak penanggung.
    /// </summary>
    public AmbulancePricingResponse? Pricing { get; set; }

    /// <summary>
    /// Petunjuk apakah biaya ini kemungkinan ditanggung penanggung asuransi kunjungan (aturan tanggungan + kontrak + pengaturan
    /// kategori). Hanya terisi bila endpoint dipanggil dengan kunjungan berpenanggung Asuransi; null untuk Tunai/Penjamin
    /// Perusahaan atau tanpa kunjungan. Informasi saja: nilai tanggungan tetap dihitung Billing pada invoice.
    /// </summary>
    public AmbulanceCoverageHintResponse? CoverageHint { get; set; }
}

/// <summary>Kode status/alasan resolusi harga ambulans. Kode program, tidak diterjemahkan.</summary>
public static class BillingAmbulancePricingCodes
{
    public const string StatusResolved = "RESOLVED";
    public const string StatusEstimate = "ESTIMATE";
    public const string StatusNeedsVerification = "NEEDS_VERIFICATION";
    public const string StatusConfigurationError = "CONFIGURATION_ERROR";

    public const string ReasonNoEncounter = "NO_ENCOUNTER";
    public const string ReasonCashPayer = "CASH_PAYER";
    public const string ReasonCategoryNotCoverable = "CATEGORY_NOT_COVERABLE";
    public const string ReasonCompanyGuarantor = "COMPANY_GUARANTOR_HOSPITAL_PRICE";
    public const string ReasonContractApplied = "CONTRACT_APPLIED";
    public const string ReasonPayerNotVerified = "PAYER_NOT_VERIFIED";
    public const string ReasonContractNotFound = "CONTRACT_NOT_FOUND";
    public const string ReasonContractAmbiguous = "CONTRACT_AMBIGUOUS";
    public const string ReasonContractPriceMissing = "CONTRACT_PRICE_MISSING";

    public const string SourceHospitalTariff = "HOSPITAL_TARIFF";
    public const string SourceInsuranceContract = "INSURANCE_CONTRACT";

    public const string BasisHospitalPrice = "HOSPITAL_PRICE";
    public const string BasisContractPrice = "CONTRACT_PRICE";
    public const string BasisHospitalDiscountPercent = "HOSPITAL_DISCOUNT_PERCENT";
    public const string BasisHospitalDiscountAmount = "HOSPITAL_DISCOUNT_AMOUNT";

    public const string PayerCash = "CASH";
    public const string PayerInsurance = "INSURANCE";
    public const string PayerCompanyGuarantor = "COMPANY_GUARANTOR";
    public const string PayerUnverified = "UNVERIFIED";

    public const string ContractMissingMessage = "Tarif Kontrak Ambulans Belum Tersedia — Perlu Verifikasi";
}

/// <summary>
/// Keputusan harga ambulans dari backend. Memisahkan: tarif RS (<see cref="RegularUnitPrice"/>), harga yang ditagihkan
/// (<see cref="UnitPrice"/>), dan referensi kontrak. TIDAK memuat nilai tanggungan penjamin: tanggungan, co-payment,
/// dan sisa non-billable dihitung mesin coverage Billing atas harga ini, bukan di sini.
/// </summary>
public sealed class AmbulancePricingResponse
{
    /// <summary>RESOLVED | ESTIMATE | NEEDS_VERIFICATION | CONFIGURATION_ERROR.</summary>
    public string Status { get; set; } = BillingAmbulancePricingCodes.StatusEstimate;

    public string ReasonCode { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    /// <summary>True bila status ESTIMATE (belum ada kunjungan sah) atau harga belum final; bukan bukti penanggung menanggung.</summary>
    public bool IsEstimate { get; set; }

    /// <summary>True bila posting harus ditahan sampai kontrak/penanggung diverifikasi.</summary>
    public bool RequiresVerification { get; set; }

    /// <summary>CASH | INSURANCE | COMPANY_GUARANTOR | UNVERIFIED (penanggung item yang dipakai untuk menentukan harga).</summary>
    public string PayerKind { get; set; } = BillingAmbulancePricingCodes.PayerUnverified;

    public string? PayerName { get; set; }
    public Guid? InsuranceProviderId { get; set; }
    public string? BenefitPlanCode { get; set; }
    public string? BenefitPlanName { get; set; }

    /// <summary>HOSPITAL_TARIFF | INSURANCE_CONTRACT.</summary>
    public string PricingSource { get; set; } = BillingAmbulancePricingCodes.SourceHospitalTariff;

    /// <summary>HOSPITAL_PRICE | CONTRACT_PRICE | HOSPITAL_DISCOUNT_PERCENT | HOSPITAL_DISCOUNT_AMOUNT.</summary>
    public string PriceBasis { get; set; } = BillingAmbulancePricingCodes.BasisHospitalPrice;

    /// <summary>Tarif RS reguler (MstTariff.NormalPrice).</summary>
    public decimal RegularUnitPrice { get; set; }

    /// <summary>Harga satuan yang akan/sudah ditagihkan. Null bila belum dapat ditetapkan (perlu verifikasi/konfigurasi salah).</summary>
    public decimal? UnitPrice { get; set; }

    public Guid? InsuranceTariffId { get; set; }
    public string? InsuranceTariffCode { get; set; }
    public string? InsuranceTariffName { get; set; }
    public DateTime? ContractEffectiveStartDate { get; set; }
    public DateTime? ContractEffectiveEndDate { get; set; }
    public bool IsNeedApproval { get; set; }
    public string? BillingInstruction { get; set; }
    public string? ClaimInstruction { get; set; }

    /// <summary>Tanggal pelayanan operasional (zona waktu RS) yang menentukan versi kontrak.</summary>
    public DateTime ServiceDate { get; set; }

    /// <summary>Catatan bahwa tanggungan penjamin/pasien dihitung mesin coverage Billing, bukan oleh harga kontrak.</summary>
    public string CoverageNote { get; set; } =
        "Nilai tanggungan penjamin dan pasien dihitung oleh Billing saat invoice dihitung; harga kontrak bukan nilai pertanggungan.";
}

public sealed class AmbulanceChargeOptionsResponse
{
    public string TariffCategoryCode { get; set; } = string.Empty;
    public string TariffCategoryName { get; set; } = string.Empty;
    public bool IsCategoryConfigured { get; set; }
    public IReadOnlyList<AmbulanceOptionResponse> ServiceDirections { get; set; } = [];
    public IReadOnlyList<AmbulanceDistanceCategoryOptionResponse> DistanceCategories { get; set; } = [];

    /// <summary>Hanya tarif aktif, berlaku hari ini, dan berharga lebih dari nol.</summary>
    public IReadOnlyList<AmbulanceTariffOptionResponse> Tariffs { get; set; } = [];

    /// <summary>Kode tarif usulan yang belum bisa dipakai (belum dibuat, nonaktif, kedaluwarsa, atau harga belum diisi).</summary>
    public IReadOnlyList<string> UnavailableTariffCodes { get; set; } = [];

    /// <summary>Selalu menyatakan bahwa wilayah/jarak belum diverifikasi sistem.</summary>
    public string RegionVerificationNote { get; set; } = string.Empty;
}

public sealed class AmbulanceTripResponse
{
    public Guid Id { get; set; }
    public Guid EncounterId { get; set; }
    public Guid InvoiceId { get; set; }
    public Guid InvoiceItemId { get; set; }
    public Guid TariffId { get; set; }
    public string TariffCode { get; set; } = string.Empty;
    public string TariffName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public string ServiceDirection { get; set; } = string.Empty;
    public string ServiceDirectionLabel { get; set; } = string.Empty;
    public string DistanceCategory { get; set; } = string.Empty;
    public string DistanceCategoryLabel { get; set; } = string.Empty;
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public string? Notes { get; set; }

    /// <summary>DECLARED_NOT_VERIFIED: kategori dan jarak adalah pernyataan petugas, belum diverifikasi sistem.</summary>
    public string RegionVerificationStatus { get; set; } = string.Empty;

    /// <summary>Status item invoice: ACTIVE atau VOIDED (dibatalkan lewat jalur void invoice).</summary>
    public string ItemStatus { get; set; } = string.Empty;
    public string? VoidReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CreatedByUserId { get; set; }

    /// <summary>Terisi bila perjalanan ini berasal dari rencana biaya Reservasi Pra-Kedatangan IGD (tautan terverifikasi lewat rencana yang menunjuk perjalanan ini).</summary>
    public Guid? PreArrivalReservationId { get; set; }
    public string? PreArrivalReservationNumber { get; set; }

    // Snapshot harga saat perjalanan dicatat. Tidak berubah walau master kontrak berubah. Perjalanan lama (sebelum
    // kolom snapshot ada) bernilai null: dibaca sebagai HOSPITAL_TARIFF dengan harga reguler = UnitPrice.
    public string PricingSource { get; set; } = BillingAmbulancePricingCodes.SourceHospitalTariff;
    public string PriceBasis { get; set; } = BillingAmbulancePricingCodes.BasisHospitalPrice;
    public decimal RegularUnitPrice { get; set; }
    public string PayerKind { get; set; } = BillingAmbulancePricingCodes.PayerCash;
    public string? InsuranceProviderName { get; set; }
    public string? BenefitPlanCode { get; set; }
    public Guid? InsuranceTariffId { get; set; }
    public string? InsuranceTariffCode { get; set; }
    public DateTime? ServiceDate { get; set; }
}

/// <summary>Hasil validasi rencana perjalanan (tanpa encounter): nilai yang sudah dinormalisasi dan tarif resmi dari Master Tarif.</summary>
public sealed class AmbulancePlanValidationResult
{
    public Guid TariffId { get; set; }
    public string TariffCode { get; set; } = string.Empty;
    public string TariffName { get; set; } = string.Empty;

    /// <summary>MstTariff.NormalPrice saat validasi; informasi saja, harga final ditetapkan saat charge dibuat.</summary>
    public decimal UnitPrice { get; set; }

    public string ServiceDirection { get; set; } = string.Empty;
    public string DistanceCategory { get; set; } = string.Empty;
    public string OriginLocation { get; set; } = string.Empty;
    public string DestinationLocation { get; set; } = string.Empty;
    public decimal DistanceKm { get; set; }
    public string? Notes { get; set; }
}

public sealed class AddAmbulanceChargeResponse
{
    public InvoiceDetailResponse Invoice { get; set; } = null!;
    public AmbulanceTripResponse Trip { get; set; } = null!;
}

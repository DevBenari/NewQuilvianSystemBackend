using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;

/// <summary>
/// Metadata satu perjalanan ambulans yang ditagihkan lewat Billing. Satu baris per perjalanan dan
/// satu baris <see cref="BilInvoiceItem"/> per perjalanan (relasi 1:1 lewat <see cref="InvoiceItemId"/>).
///
/// Perjalanan TIDAK digabung menjadi quantity seperti item katalog umum: setiap perjalanan punya item
/// invoice sendiri, sehingga lokasi asal, lokasi tujuan, jarak, dan identitas transaksinya tetap terpisah
/// walau tarif yang sama dipakai berulang. Harga satuan ditetapkan backend oleh BillingAmbulancePriceResolver
/// (tarif RS <c>MstTariff.NormalPrice</c> atau harga kontrak asuransi <c>MstInsuranceTariff</c> bagi
/// penanggung kunjungan) dan disalin ke <see cref="UnitPriceSnapshot"/> sebagai bukti harga saat perjalanan
/// dicatat (item invoice juga menyimpan harga satuannya sendiri). Sumber dan versi kontrak ada di kolom snapshot. Status aktif/dibatalkan TIDAK diduplikasi di sini: dibaca
/// dari <see cref="BilInvoiceItem.Status"/>, sehingga pembatalan mengikuti jalur void invoice yang ada
/// (tanpa menghapus histori).
/// </summary>
[Table("BilAmbulanceTrip", Schema = "public")]
public sealed class BilAmbulanceTrip : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EncounterId { get; set; }
    public Guid InvoiceId { get; set; }
    public Guid InvoiceItemId { get; set; }
    public Guid TariffId { get; set; }

    [Required, MaxLength(50)] public string TariffCodeSnapshot { get; set; } = string.Empty;
    [Required, MaxLength(250)] public string TariffNameSnapshot { get; set; } = string.Empty;
    public decimal UnitPriceSnapshot { get; set; }

    /// <summary>ANTAR | JEMPUT (<see cref="BillingAmbulanceCatalog"/>).</summary>
    [Required, MaxLength(10)] public string ServiceDirection { get; set; } = string.Empty;

    /// <summary>NEAR | FAR | OUTSIDE_JABODETABEK (<see cref="BillingAmbulanceCatalog"/>).</summary>
    [Required, MaxLength(30)] public string DistanceCategory { get; set; } = string.Empty;

    [Required, MaxLength(250)] public string OriginLocation { get; set; } = string.Empty;
    [Required, MaxLength(250)] public string DestinationLocation { get; set; } = string.Empty;

    /// <summary>Jarak yang diinput kasir (km). Bukan hasil kalkulasi rute dan tidak diverifikasi sistem.</summary>
    public decimal DistanceKm { get; set; }

    [MaxLength(500)] public string? Notes { get; set; }

    /// <summary>
    /// Selalu <see cref="BillingAmbulanceCatalog.RegionDeclaredNotVerified"/> selama belum ada referensi
    /// wilayah/jarak resmi: kategori dan jarak adalah pernyataan petugas, bukan hasil verifikasi sistem.
    /// </summary>
    [Required, MaxLength(30)] public string RegionVerificationStatus { get; set; } = BillingAmbulanceCatalog.RegionDeclaredNotVerified;

    // Snapshot keputusan harga (BillingAmbulancePriceResolver) saat perjalanan dicatat. SEMUA nullable: perjalanan lama
    // tidak punya snapshot ini dan dibaca sebagai HOSPITAL_TARIFF dengan harga reguler = UnitPriceSnapshot.
    // Harga akhir yang ditagihkan tetap UnitPriceSnapshot (dan BilInvoiceItem.UnitPrice); kolom di bawah hanya
    // menjelaskan DARI MANA harga itu berasal, sehingga perubahan master kontrak tidak mengubah transaksi historis.

    /// <summary>Tarif RS reguler (MstTariff.NormalPrice) saat perjalanan dicatat.</summary>
    public decimal? RegularUnitPriceSnapshot { get; set; }

    /// <summary>HOSPITAL_TARIFF | INSURANCE_CONTRACT (<see cref="Dtos.BillingAmbulancePricingCodes"/>).</summary>
    [MaxLength(30)] public string? PricingSource { get; set; }

    /// <summary>HOSPITAL_PRICE | CONTRACT_PRICE | HOSPITAL_DISCOUNT_PERCENT | HOSPITAL_DISCOUNT_AMOUNT.</summary>
    [MaxLength(40)] public string? PriceBasis { get; set; }

    /// <summary>Versi kontrak (baris MstInsuranceTariff) yang dipakai. Baris yang sudah dirujuk tidak boleh diubah materialnya.</summary>
    public Guid? InsuranceTariffId { get; set; }
    [MaxLength(50)] public string? InsuranceTariffCodeSnapshot { get; set; }

    /// <summary>Penanggung item hasil verifikasi dari kunjungan: CASH | INSURANCE | COMPANY_GUARANTOR (bukan dari payload klien).</summary>
    [MaxLength(30)] public string? PayerKind { get; set; }
    public Guid? InsuranceProviderId { get; set; }
    [MaxLength(250)] public string? InsuranceProviderNameSnapshot { get; set; }
    [MaxLength(100)] public string? BenefitPlanCodeSnapshot { get; set; }

    /// <summary>Tanggal pelayanan operasional (zona waktu RS) yang dipakai memilih versi kontrak.</summary>
    public DateTime? ServiceDate { get; set; }

    public Guid IdempotencyKey { get; set; }
    [Required, MaxLength(64)] public string PayloadHash { get; set; } = string.Empty;
    public Guid CorrelationId { get; set; }

    public BilInvoice Invoice { get; set; } = null!;
    public BilInvoiceItem InvoiceItem { get; set; } = null!;
}

/// <summary>
/// Kosakata layanan ambulans pada Billing. Hanya klasifikasi (kode tarif ↔ jenis layanan ↔ kategori
/// jarak) dan ambang kategori; TIDAK ada nominal harga di sini: harga selalu dari Master Tarif.
/// Ambang jarak adalah ketentuan awal pemilik proses (belum aturan lengkap) dan belum diverifikasi
/// terhadap referensi wilayah resmi.
/// </summary>
public static class BillingAmbulanceCatalog
{
    public const string TariffCategoryCode = "AMBULANCE";
    public const string TariffCategoryName = "Layanan Ambulans";

    public const string ServiceDirectionAntar = "ANTAR";
    public const string ServiceDirectionJemput = "JEMPUT";

    public const string DistanceNear = "NEAR";
    public const string DistanceFar = "FAR";
    public const string DistanceOutsideJabodetabek = "OUTSIDE_JABODETABEK";

    /// <summary>Kategori Dekat: lebih dari 0 sampai 20 km (inklusif).</summary>
    public const decimal NearMaxKm = 20m;

    /// <summary>Kategori Jauh: lebih dari 20 sampai 30 km (inklusif).</summary>
    public const decimal FarMaxKm = 30m;

    public const decimal MaxDistanceKm = 99999.99m;

    public const string RegionDeclaredNotVerified = "DECLARED_NOT_VERIFIED";

    public static readonly IReadOnlyDictionary<string, string> ServiceDirectionLabels =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [ServiceDirectionAntar] = "Antar",
            [ServiceDirectionJemput] = "Jemput"
        };

    public static readonly IReadOnlyDictionary<string, string> DistanceCategoryLabels =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [DistanceNear] = "Dekat (0–20 km)",
            [DistanceFar] = "Jauh (>20–30 km)",
            [DistanceOutsideJabodetabek] = "Luar Jabodetabek"
        };

    /// <summary>
    /// Nama tarif bawaan per kode (dipakai saat slot dibuat dari halaman Tarif Ambulans) dan urutan tampilnya.
    /// Kode tarif dibuat otomatis oleh layar Master Tarif umum (prefix TF-RSMMC-), sehingga kode AMB-* hanya dapat
    /// dibuat lewat slot ambulans ini.
    /// </summary>
    public static readonly IReadOnlyList<(string Code, string Name, int SortOrder)> TariffSlots =
    [
        ("AMB-ANT-01", "Ambulans Antar - Dekat (0-20 km)", 1),
        ("AMB-JMP-01", "Ambulans Jemput - Dekat (0-20 km)", 2),
        ("AMB-ANT-02", "Ambulans Antar - Jauh (>20-30 km)", 3),
        ("AMB-JMP-02", "Ambulans Jemput - Jauh (>20-30 km)", 4),
        ("AMB-ANT-03", "Ambulans Antar - Luar Jabodetabek", 5),
        ("AMB-JMP-03", "Ambulans Jemput - Luar Jabodetabek", 6)
    ];

    /// <summary>Kode tarif usulan → (jenis layanan, kategori jarak). Satu-satunya pemetaan klasifikasi; harga tidak ikut.</summary>
    public static readonly IReadOnlyDictionary<string, (string ServiceDirection, string DistanceCategory)> TariffClassification =
        new Dictionary<string, (string, string)>(StringComparer.OrdinalIgnoreCase)
        {
            ["AMB-ANT-01"] = (ServiceDirectionAntar, DistanceNear),
            ["AMB-JMP-01"] = (ServiceDirectionJemput, DistanceNear),
            ["AMB-ANT-02"] = (ServiceDirectionAntar, DistanceFar),
            ["AMB-JMP-02"] = (ServiceDirectionJemput, DistanceFar),
            ["AMB-ANT-03"] = (ServiceDirectionAntar, DistanceOutsideJabodetabek),
            ["AMB-JMP-03"] = (ServiceDirectionJemput, DistanceOutsideJabodetabek)
        };
}

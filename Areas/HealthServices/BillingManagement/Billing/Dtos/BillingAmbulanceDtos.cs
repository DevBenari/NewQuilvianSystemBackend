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

    /// <summary>MstTariff.NormalPrice. Read-only bagi kasir; angka resmi tetap dari backend saat charge dibuat.</summary>
    public decimal UnitPrice { get; set; }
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

using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>
    /// Tarif Ambulans: enam slot tarif tetap (kode AMB-ANT/JMP-01..03) pada Master Tarif kategori AMBULANCE. Harga yang
    /// disimpan di sini adalah <c>MstTariff.NormalPrice</c> yang dibaca layar Biaya Ambulans pada Menu Pembayaran.
    /// </summary>
    public sealed class SaveAmbulanceTariffRequest
    {
        /// <summary>Harga per perjalanan (Rp). Wajib lebih dari 0 bila tarif diaktifkan.</summary>
        [Range(
            typeof(decimal),
            "0",
            "9999999999999999.99",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true)]
        public decimal NormalPrice { get; set; }

        public bool IsActive { get; set; }

        /// <summary>Perlakuan pajak tarif; keputusan pemilik, bawaan tidak kena pajak.</summary>
        public bool IsTaxable { get; set; }

        public DateTime? EffectiveStartDate { get; set; }

        public DateTime? EffectiveEndDate { get; set; }
    }

    public sealed class AmbulanceTariffSlotResponse
    {
        public string TariffCode { get; set; } = string.Empty;
        public string DefaultName { get; set; } = string.Empty;
        public string ServiceDirection { get; set; } = string.Empty;
        public string ServiceDirectionLabel { get; set; } = string.Empty;
        public string DistanceCategory { get; set; } = string.Empty;
        public string DistanceCategoryLabel { get; set; } = string.Empty;
        public int SortOrder { get; set; }

        /// <summary>Baris tarifnya sudah ada di Master Tarif.</summary>
        public bool IsConfigured { get; set; }

        public Guid? TariffId { get; set; }
        public string? TariffName { get; set; }
        public decimal NormalPrice { get; set; }
        public bool IsActive { get; set; }
        public bool IsTaxable { get; set; }
        public DateTime? EffectiveStartDate { get; set; }
        public DateTime? EffectiveEndDate { get; set; }
        public DateTime? UpdatedAt { get; set; }

        /// <summary>Aktif, berharga lebih dari 0, dan berlaku hari ini: tarif ini muncul di layar Biaya Ambulans.</summary>
        public bool IsUsable { get; set; }

        /// <summary>Penjelasan singkat mengapa slot belum dapat dipakai; kosong bila sudah dapat dipakai.</summary>
        public string? StatusNote { get; set; }
    }

    public sealed class AmbulanceTariffOverviewResponse
    {
        public string TariffCategoryCode { get; set; } = string.Empty;
        public string TariffCategoryName { get; set; } = string.Empty;
        public bool CategoryExists { get; set; }
        public bool CategoryIsActive { get; set; }
        public IReadOnlyList<AmbulanceTariffSlotResponse> Items { get; set; } = [];
    }
}

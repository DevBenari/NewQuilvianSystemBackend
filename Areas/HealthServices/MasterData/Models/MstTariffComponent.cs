using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    public static class MstTariffPricingModes
    {
        public const string LegacyPrice = "LEGACY_PRICE";
        public const string ComponentBased = "COMPONENT_BASED";

        public static bool IsKnown(string? value) => value is LegacyPrice or ComponentBased;
    }

    public static class MstTariffComponentValueTypes
    {
        public const string Nominal = "NOMINAL";
        public const string Percentage = "PERCENTAGE";

        public static bool IsKnown(string? value) => value is Nominal or Percentage;
    }

    public static class MstTariffComponentBases
    {
        /// <summary>Satu-satunya dasar persentase yang dikenal (DEC-02); basis lain ditolak sampai diputuskan.</summary>
        public const string UnitCost = "UNIT_COST";

        public static bool IsKnown(string? value) => value is UnitCost;
    }

    /// <summary>
    /// Komponen HARGA JUAL satu tarif (FIN-01; DEC-01) — terpisah dari komponen Unit Cost (<see cref="MstUnitCostComponent"/>,
    /// biaya modal). Hanya dipakai tarif berpricing mode <see cref="MstTariffPricingModes.ComponentBased"/>.
    /// <see cref="CalculatedAmount"/> adalah hasil hitung backend pada penyimpanan terakhir (bukan masukan klien).
    /// </summary>
    [Table("MstTariffComponent", Schema = "public")]
    public class MstTariffComponent : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid TariffId { get; set; }

        /// <summary>Kode komponen, unik di dalam satu tarif (baris belum dihapus).</summary>
        [Required, MaxLength(50)]
        public string ComponentCode { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string ComponentName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        public int SortOrder { get; set; }

        /// <summary><c>NOMINAL</c> atau <c>PERCENTAGE</c> (<see cref="MstTariffComponentValueTypes"/>).</summary>
        [Required, MaxLength(20)]
        public string ValueType { get; set; } = MstTariffComponentValueTypes.Nominal;

        /// <summary>Dasar persentase; saat ini hanya <c>UNIT_COST</c> (<see cref="MstTariffComponentBases"/>).</summary>
        [Required, MaxLength(30)]
        public string CalculationBasis { get; set; } = MstTariffComponentBases.UnitCost;

        /// <summary>Rupiah (NOMINAL) atau persen (PERCENTAGE).</summary>
        public decimal InputValue { get; set; }

        /// <summary>Hasil hitung backend dalam rupiah (potret saat disimpan).</summary>
        public decimal CalculatedAmount { get; set; }

        public bool IsActive { get; set; } = true;

        public MstTariff? Tariff { get; set; }
    }
}

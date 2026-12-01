using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Enums;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models
{
    [Table("PhmPrescriptionCompound", Schema = "public")]
    public class PhmPrescriptionCompound : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid PrescriptionId { get; set; }

        [Required]
        [MaxLength(200)]
        public string CompoundName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? CompoundForm { get; set; }

        public CompoundCalculationMode CalculationMode { get; set; }
            = CompoundCalculationMode.LegacySourceUnit;

        public decimal TotalPackage { get; set; } = 1;

        public Guid? PackageUnitMeasurementId { get; set; }

        [MaxLength(100)]
        public string? PackageUnitNameSnapshot { get; set; }

        [MaxLength(30)]
        public string? PackageUnitSymbolSnapshot { get; set; }

        /// <summary>
        /// Jumlah akhir total untuk racikan non-terbagi, contoh 30 gram krim
        /// atau 60 mL suspensi. Untuk racikan terbagi, TotalPackage tetap menjadi
        /// jumlah unit akhir (bungkus/kapsul/sachet).
        /// </summary>
        public decimal? FinalQuantity { get; set; }

        public Guid? FinalQuantityMeasurementId { get; set; }

        [MaxLength(100)]
        public string? FinalQuantityUnitNameSnapshot { get; set; }

        [MaxLength(30)]
        public string? FinalQuantityUnitSymbolSnapshot { get; set; }

        public decimal DosePerUse { get; set; } = 1;

        public Guid? DoseUnitMeasurementId { get; set; }

        [MaxLength(100)]
        public string? DoseUnitNameSnapshot { get; set; }

        [MaxLength(30)]
        public string? DoseUnitSymbolSnapshot { get; set; }

        [MaxLength(50)]
        public string? FrequencyCode { get; set; }

        [MaxLength(150)]
        public string? FrequencyText { get; set; }

        public decimal? FrequencyPerDay { get; set; }

        public decimal? DurationValue { get; set; }

        [MaxLength(30)]
        public string? DurationUnit { get; set; }

        public bool IsAsNeeded { get; set; }

        [MaxLength(250)]
        public string? AdministrationTime { get; set; }

        [MaxLength(500)]
        public string? Signa { get; set; }

        [MaxLength(1000)]
        public string? CompoundingInstruction { get; set; }

        [MaxLength(500)]
        public string? AdministrationInstruction { get; set; }

        [MaxLength(500)]
        public string? DoctorNote { get; set; }

        public int IngredientCount { get; set; }

        public decimal TotalPrice { get; set; }

        public decimal CoveredAmount { get; set; }

        public decimal PatientPayAmount { get; set; }

        public bool IsNeedApproval { get; set; }

        public bool IsApproved { get; set; }

        public bool IsNeedGuaranteeLetter { get; set; }

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public PhmPrescription? Prescription { get; set; }

        public MstMeasurement? PackageUnitMeasurement { get; set; }

        public MstMeasurement? FinalQuantityMeasurement { get; set; }

        public MstMeasurement? DoseUnitMeasurement { get; set; }

        public ICollection<PhmPrescriptionCompoundItem> Items { get; set; }
            = new List<PhmPrescriptionCompoundItem>();

        /// <summary>
        /// Instruksi peracikan terstruktur (keputusan 06). Tidak di-Include oleh query existing;
        /// dibaca terpisah lewat PrescriptionCompoundInstructionService.
        /// </summary>
        public ICollection<PhmPrescriptionCompoundInstruction> Instructions { get; set; }
            = new List<PhmPrescriptionCompoundInstruction>();
    }
}

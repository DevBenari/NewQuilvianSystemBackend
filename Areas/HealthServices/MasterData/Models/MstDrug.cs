using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    [Table("MstDrug", Schema = "public")]
    public class MstDrug : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid DrugCategoryId { get; set; }

        [Required]
        [MaxLength(50)]
        public string DrugCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string DrugName { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? GenericName { get; set; }

        [MaxLength(200)]
        public string? BrandName { get; set; }

        [MaxLength(100)]
        public string? ManufacturerName { get; set; }

        [MaxLength(100)]
        public string? DrugForm { get; set; }
        // Tablet, Capsule, Syrup, Injection, Cream, Drop, Inhaler, Other

        public string? Strength { get; set; }
        // Display text dapat berisi komposisi panjang, misalnya obat kombinasi multivitamin.
        // Dipetakan sebagai PostgreSQL text melalui MstDrugConfiguration.

        public decimal? StrengthValue { get; set; }
        // Numeric strength, contoh: 500

        public Guid? StrengthMeasurementId { get; set; }
        // contoh: mg, g, ml, mg/ml jika tersedia di MstMeasurement

        public Guid? BaseUnitMeasurementId { get; set; }
        // Satuan terkecil untuk perhitungan stok/racikan.
        // Contoh: tablet, ml, vial, ampul.

        public Guid? DispenseUnitMeasurementId { get; set; }
        // Satuan default saat diberikan ke pasien.
        // Contoh: tablet, kapsul, botol, vial.

        public Guid? PurchaseUnitMeasurementId { get; set; }
        // Satuan pembelian.
        // Contoh: box, strip, bottle.

        public Guid? StockUnitMeasurementId { get; set; }
        // Satuan tampilan stok default.
        // Bisa sama dengan BaseUnitMeasurementId.

        public Guid? DefaultDoseUnitMeasurementId { get; set; }
        // Satuan default dosis resep.
        // Contoh: mg, tablet, ml.

        [MaxLength(50)]
        public string? Route { get; set; }
        // Oral, IV, IM, SC, Topical, Inhalation

        public bool IsFormulary { get; set; } = true;

        public bool IsGeneric { get; set; } = false;

        public bool IsAntibiotic { get; set; } = false;

        public bool IsNarcotic { get; set; } = false;

        public bool IsPsychotropic { get; set; } = false;

        public bool IsHighAlert { get; set; } = false;

        public bool IsChronicDiseaseDrug { get; set; } = false;

        public bool IsVaccine { get; set; } = false;

        public bool IsConsumable { get; set; } = false;

        public bool IsCompoundIngredientAllowed { get; set; } = true;
        // Boleh dipakai sebagai bahan racikan.

        public bool IsStockManaged { get; set; } = true;
        // Jika false, item tidak dihitung stoknya, misalnya jasa/obat tertentu.

        public bool IsBatchTracked { get; set; } = true;
        // Untuk lot/batch obat.

        public bool IsExpiryDateTracked { get; set; } = true;
        // Untuk expired date obat.

        public bool IsAllowFractionalDispense { get; set; } = false;
        // Contoh true untuk syrup ml, false untuk tablet utuh.

        public bool IsNeedPrescription { get; set; } = true;

        public bool IsPrescribable { get; set; } = true;
        // Menentukan apakah obat dapat dipilih pada transaksi resep dokter.

        public bool IsNeedApproval { get; set; } = false;

        // Narasi klinis dipetakan sebagai PostgreSQL text agar label resmi tidak terpotong.
        public string? Indication { get; set; }

        public string? Contraindication { get; set; }

        public string? SideEffect { get; set; }

        public string? WarningPrecaution { get; set; }

        public string? DosageInformation { get; set; }

        public string? DrugInteraction { get; set; }

        public string? AdministrationInstruction { get; set; }

        public string? StorageInstruction { get; set; }

        // Nama property dipertahankan agar tidak breaking terhadap API/frontend lama.
        // Isinya dapat berupa narasi risiko kehamilan (PLLR), bukan hanya kategori A/B/C/D/X.
        public string? PregnancyCategory { get; set; }

        public string? LactationNote { get; set; }

        public string? PediatricNote { get; set; }

        public string? GeriatricNote { get; set; }

        [MaxLength(50)]
        public string? ExternalDrugCode { get; set; }

        [MaxLength(50)]
        public string? IntegrationCode { get; set; }

        [MaxLength(50)]
        public string? BpomRegistrationNumber { get; set; }

        [MaxLength(50)]
        public string? NationalDrugCode { get; set; }

        public int SortOrder { get; set; } = 0;

        [MaxLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Produsen (Many-to-One, keputusan pemilik 04). Berbeda dengan supplier. Kolom teks lama
        /// <see cref="ManufacturerName"/> tetap ada selama masa transisi pemetaan.
        /// </summary>
        public Guid? ManufacturerId { get; set; }

        /// <summary>
        /// Bentuk sediaan (Many-to-One, keputusan pemilik 04). Bukan satuan. Kolom teks lama
        /// <see cref="DrugForm"/> tetap ada selama masa transisi pemetaan.
        /// </summary>
        public Guid? DosageFormId { get; set; }

        // ----- Profil barang (task ClickUp Katalog Barang, 2026-12-03). Semua nullable.

        /// <summary>Kelayakan Peracikan: ALLOWED, NOT_ALLOWED, CONDITIONAL, UNVERIFIED.</summary>
        [MaxLength(20)]
        public string? CompoundingEligibility { get; set; }

        /// <summary>Penggunaan Obat: SINGLE_DOSE atau MULTIPLE_DOSE.</summary>
        [MaxLength(20)]
        public string? UsageType { get; set; }

        /// <summary>Ketentuan Pemakaian Berulang (hanya untuk MULTIPLE_DOSE).</summary>
        [MaxLength(500)]
        public string? RepeatedUseProvision { get; set; }

        [MaxLength(500)]
        public string? ItemSpecification { get; set; }

        [MaxLength(100)]
        public string? ItemSize { get; set; }

        /// <summary>Status Sterilisasi barang medis: STERILE atau NON_STERILE.</summary>
        [MaxLength(20)]
        public string? SterilityStatus { get; set; }

        /// <summary>Jenis Penggunaan: SINGLE_USE atau REUSABLE.</summary>
        [MaxLength(20)]
        public string? ReuseType { get; set; }

        /// <summary>Maksimal penggunaan untuk barang REUSABLE.</summary>
        public int? MaxUsageCount { get; set; }

        // Nomor batch, tanggal kadaluarsa, dan serial number TIDAK disimpan di master: satu barang punya
        // banyak batch/unit, dicatat per penerimaan/stok (PhmDrugBatch) sesuai praktik kartu stok & FEFO.
        // Master hanya menyimpan sifatnya lewat IsBatchTracked dan IsExpiryDateTracked.

        public MstDrugCategory? DrugCategory { get; set; }
        public MstManufacturer? Manufacturer { get; set; }
        public MstDosageForm? DosageForm { get; set; }

        /// <summary>Zat aktif (Many-to-Many lewat MstDrugGeneric). Kolom lama GenericName tetap selama transisi.</summary>
        public ICollection<MstDrugGeneric> DrugGenerics { get; set; } = new List<MstDrugGeneric>();

        /// <summary>Rute pemberian yang diizinkan (Many-to-Many lewat MstDrugMedicationRoute). Kolom lama Route tetap.</summary>
        public ICollection<MstDrugMedicationRoute> DrugMedicationRoutes { get; set; } = new List<MstDrugMedicationRoute>();

        public MstMeasurement? StrengthMeasurement { get; set; }

        public MstMeasurement? BaseUnitMeasurement { get; set; }

        public MstMeasurement? DispenseUnitMeasurement { get; set; }

        public MstMeasurement? PurchaseUnitMeasurement { get; set; }

        public MstMeasurement? StockUnitMeasurement { get; set; }

        public MstMeasurement? DefaultDoseUnitMeasurement { get; set; }
    }
}
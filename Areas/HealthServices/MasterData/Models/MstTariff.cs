using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    [Table("MstTariff", Schema = "public")]
    public class MstTariff : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(50)]
        public string TariffCode { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string TariffName { get; set; } = string.Empty;

        [Required]
        public Guid TariffCategoryId { get; set; }

        public Guid? ServiceUnitId { get; set; }
        public Guid? ClinicId { get; set; }
        public Guid? PatientClassId { get; set; }
        public Guid? ProcedureId { get; set; }
        public Guid? DrugId { get; set; }

        /// <summary>
        /// Komponen biaya operasi yang ditagih Kamar Operasi — <c>episode-rawat-inap</c> kontrak
        /// <c>0.10.0</c> (<c>BE-RWI-172</c>, migration <c>E4</c>). Bawaan <c>None</c> untuk seluruh
        /// tarif lama, sehingga nilai tarif tindakan dan obat tidak berubah (<c>RWI-DEC-193</c>).
        /// </summary>
        public MstSurgeryComponentType SurgeryComponentType { get; set; } = MstSurgeryComponentType.None;

        /// <summary>Dasar perhitungan tarif; bawaan <c>PerService</c>.</summary>
        public MstTariffChargeBasis ChargeBasis { get; set; } = MstTariffChargeBasis.PerService;

        /// <summary>Pembulatan unit; hanya berarti bila <see cref="ChargeBasis"/> = <c>PerHour</c>.</summary>
        public MstEquipmentRoundingRule ChargeRounding { get; set; } = MstEquipmentRoundingRule.CeilingWholeUnit;

        [MaxLength(50)]
        public string? ExternalServiceCode { get; set; }

        [MaxLength(50)]
        public string? ExternalClassCode { get; set; }

        public bool IsSurgeryRelated { get; set; }
        public bool IsRoomCharge { get; set; }
        public bool IsAdministrationFee { get; set; }
        public bool IsRegistrationFee { get; set; }
        public bool IsConsultationFee { get; set; }
        public bool IsPackageTariff { get; set; }
        public bool IsNeedDoctor { get; set; }
        public bool IsNeedApproval { get; set; }

        public decimal NormalPrice { get; set; }

        /// <summary>
        /// Persentase keuntungan (markup di atas Unit Cost, bukan margin), mis. <c>25</c> berarti 25%. Dipakai hanya untuk
        /// tarif yang <see cref="ProcedureId"/>-nya memiliki Tarif UC aktif (<see cref="MstUnitCostTariff"/>): harga normal
        /// harus <c>&gt;= Unit Cost + Unit Cost x persentase / 100</c> (lihat <c>TariffPricingService</c>). <c>null</c> = tarif lama
        /// yang belum pernah diberi persentase; nilainya tidak pernah diisi otomatis dan tidak mengubah <see cref="NormalPrice"/>.
        /// </summary>
        public decimal? ProfitPercentage { get; set; }

        /// <summary>
        /// Komponen jasa dokter per satu satuan tarif (bagian dari <see cref="NormalPrice"/>), dasar bruto PPh 21 dokter
        /// bukan pegawai sebelum bagi hasil (K-18). <c>null</c> = belum diisi: bruto pajak tidak dihitung dan tidak
        /// pernah dianggap sama dengan seluruh tarif. Nilai disalin ke baris tagihan saat tagihan dibuat.
        /// </summary>
        public decimal? DoctorServiceAmount { get; set; }

        /// <summary>
        /// Mode harga (TAR-BE-01; keputusan pemilik 18 Des 2026): <c>LEGACY_PRICE</c> (bawaan seluruh tarif lama, tanpa konversi
        /// massal — di mode ini tarif tindakan tetap dinilai markup Unit Cost bila mapping-nya aktif) atau <c>COMPONENT_BASED</c>
        /// (harga = Unit Cost + komponen harga jual di <see cref="MstTariffComponent"/>, dihitung backend). Tidak saling campur:
        /// pada <c>COMPONENT_BASED</c>, <see cref="ProfitPercentage"/> kosong dan tidak dijumlahkan.
        /// </summary>
        [MaxLength(30)]
        public string PricingMode { get; set; } = MstTariffPricingModes.LegacyPrice;

        /// <summary>Unit Cost saat harga komponen terakhir dihitung (potret). Bandingkan dengan Unit Cost terkini untuk tanda "perlu review". <c>null</c> pada tarif non-komponen.</summary>
        public decimal? UnitCostSnapshotAmount { get; set; }

        /// <summary>Waktu harga komponen terakhir dihitung backend.</summary>
        public DateTime? PricingCalculatedAt { get; set; }

        public ICollection<MstTariffComponent> Components { get; set; } = new List<MstTariffComponent>();

        public DateTime? EffectiveStartDate { get; set; }
        public DateTime? EffectiveEndDate { get; set; }

        public bool IsTaxable { get; set; }
        public int SortOrder { get; set; }

        [MaxLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public MstTariffCategory? TariffCategory { get; set; }
        public MstServiceUnit? ServiceUnit { get; set; }
        public MstClinic? Clinic { get; set; }
        public MstPatientClass? PatientClass { get; set; }
        public MstProcedure? Procedure { get; set; }
        public MstDrug? Drug { get; set; }
    }
}

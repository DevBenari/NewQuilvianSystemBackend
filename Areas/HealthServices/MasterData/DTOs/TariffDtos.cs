using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Enums;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    public class TariffSummaryResponse
    {
        public int TotalTariff { get; set; }
        public int ActiveTariff { get; set; }
        public int InactiveTariff { get; set; }
        public int SurgeryRelatedTariff { get; set; }
        public int RoomChargeTariff { get; set; }
        public int AdministrationFeeTariff { get; set; }
        public int RegistrationFeeTariff { get; set; }
        public int ConsultationFeeTariff { get; set; }
        public int PackageTariff { get; set; }
        public int NeedDoctorTariff { get; set; }
        public int NeedApprovalTariff { get; set; }
        public int TaxableTariff { get; set; }
        public int EffectiveTariff { get; set; }
        public int ExpiredTariff { get; set; }
    }

    public class TariffResponse
    {
        public Guid Id { get; set; }
        public string TariffCode { get; set; } = string.Empty;
        public string TariffName { get; set; } = string.Empty;
        public Guid TariffCategoryId { get; set; }
        public string TariffCategoryCode { get; set; } = string.Empty;
        public string TariffCategoryName { get; set; } = string.Empty;
        public string? TariffGroupName { get; set; }
        public Guid? ServiceUnitId { get; set; }
        public string? ServiceUnitCode { get; set; }
        public string? ServiceUnitName { get; set; }
        public Guid? ClinicId { get; set; }
        public string? ClinicCode { get; set; }
        public string? ClinicName { get; set; }
        public Guid? PatientClassId { get; set; }
        public string? PatientClassCode { get; set; }
        public string? PatientClassName { get; set; }
        public Guid? ProcedureId { get; set; }
        public string? ProcedureCode { get; set; }
        public string? ProcedureName { get; set; }
        public Guid? DrugId { get; set; }
        public string? DrugCode { get; set; }
        public string? DrugName { get; set; }

        /// <summary>Komponen biaya operasi (<c>episode-rawat-inap</c> kontrak <c>0.10.0</c>).</summary>
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public MstSurgeryComponentType SurgeryComponentType { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public MstTariffChargeBasis ChargeBasis { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public MstEquipmentRoundingRule ChargeRounding { get; set; }

        public string? ExternalServiceCode { get; set; }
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

        /// <summary>Persentase keuntungan di atas Unit Cost yang tersimpan; <c>null</c> pada tarif lama.</summary>
        public decimal? ProfitPercentage { get; set; }

        /// <summary>Komponen jasa dokter per satuan tarif; <c>null</c> = belum diisi (bukan berarti seluruh tarif).</summary>
        public decimal? DoctorServiceAmount { get; set; }

        /// <summary>
        /// <c>LEGACY_PRICE</c> (bawaan tarif lama) atau <c>COMPONENT_BASED</c> (harga dari Unit Cost + komponen harga jual; ubah lewat
        /// <c>tariffs/{id}/components</c>, bukan lewat harga normal).
        /// </summary>
        public string PricingMode { get; set; } = "LEGACY_PRICE";

        /// <summary>Unit Cost saat harga komponen terakhir dihitung; <c>null</c> pada tarif non-komponen.</summary>
        public decimal? UnitCostSnapshotAmount { get; set; }

        /// <summary>
        /// Penanda ringan untuk daftar (hanya tarif yang punya tindakan): status mapping Unit Cost saat ini
        /// (<c>MAPPED_ACTIVE</c>, <c>NOT_MAPPED</c>, <c>MAPPED_INACTIVE</c>, <c>MAPPING_INVALID</c>). <c>null</c> bila bukan tarif tindakan.
        /// </summary>
        public string? UnitCostMappingStatus { get; set; }

        /// <summary>Tarif Unit Cost aktif saat ini; <c>null</c> bila mapping tidak dapat dipakai atau bukan tarif tindakan.</summary>
        public decimal? UnitCostAmount { get; set; }

        /// <summary>Tarif minimum saat ini (Unit Cost + keuntungan, naik ke rupiah penuh); <c>null</c> bila tidak dapat dihitung.</summary>
        public decimal? MinimumTariff { get; set; }

        /// <summary>
        /// <c>NOT_APPLICABLE</c> (bukan tarif tindakan), <c>LEGACY_FALLBACK</c> (mapping tidak dapat dipakai), <c>COMPLIANT</c>,
        /// <c>BELOW_MINIMUM</c> atau <c>PERCENTAGE_MISSING</c> (keduanya "perlu evaluasi").
        /// </summary>
        public string? PricingReviewStatus { get; set; }

        public DateTime? EffectiveStartDate { get; set; }
        public DateTime? EffectiveEndDate { get; set; }
        public bool IsTaxable { get; set; }
        public bool IsCurrentlyEffective { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDateTime { get; set; }
        public Guid? CreateBy { get; set; }
        public string? CreateByName { get; set; }
    }

    public class TariffDetailResponse : TariffResponse
    {
        public string? Description { get; set; }
        public DateTime? UpdateDateTime { get; set; }
        public Guid? UpdateBy { get; set; }
        public string? UpdateByName { get; set; }

        /// <summary>Perhitungan harga terhadap Unit Cost saat ini; <c>null</c> bila tarif tidak terhubung ke tindakan.</summary>
        public TariffPricingResponse? Pricing { get; set; }
    }

    public class TariffOptionResponse
    {
        public Guid Id { get; set; }
        public string TariffCode { get; set; } = string.Empty;
        public string TariffName { get; set; } = string.Empty;
        public Guid TariffCategoryId { get; set; }
        public string TariffCategoryName { get; set; } = string.Empty;
        public Guid? ServiceUnitId { get; set; }
        public string? ServiceUnitName { get; set; }
        public Guid? ClinicId { get; set; }
        public string? ClinicName { get; set; }
        public Guid? PatientClassId { get; set; }
        public string? PatientClassName { get; set; }
        public Guid? ProcedureId { get; set; }
        public string? ProcedureName { get; set; }
        public Guid? DrugId { get; set; }
        public string? DrugName { get; set; }
        public decimal NormalPrice { get; set; }
        public bool IsNeedDoctor { get; set; }
        public bool IsNeedApproval { get; set; }
        public bool IsTaxable { get; set; }
        public bool IsCurrentlyEffective { get; set; }
    }

    public class TariffOptionPagedResponse
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalData { get; set; }
        public int TotalPage { get; set; }
        public List<TariffOptionResponse> Items { get; set; } = new();
    }

    public class TariffFilterMetadataResponse
    {
        public string DateFormat { get; set; } = "yyyy-MM-dd";
        public string CustomPeriodPriorityInfo { get; set; } =
            "Jika customPeriod diisi selain custom, maka startDate dan endDate akan diabaikan.";
        public TariffDefaultFilterResponse DefaultFilter { get; set; } = new();
        public List<TariffCustomPeriodOptionResponse> CustomPeriods { get; set; } = new();
        public List<TariffSortOptionResponse> SortOptions { get; set; } = new();
        public List<string> SortDirections { get; set; } = new();
        public List<int> PageSizeOptions { get; set; } = new();
        public List<string> EffectiveStatusOptions { get; set; } = new();
        public List<TariffQueryParameterInfoResponse> QueryParameters { get; set; } = new();
        public List<TariffFormFieldMetadataResponse> CreateFields { get; set; } = new();
        public List<TariffFormFieldMetadataResponse> UpdateFields { get; set; } = new();
        public string ResetButtonLabel { get; set; } = "Reset";
    }

    public class TariffDefaultFilterResponse
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? CustomPeriod { get; set; }
        public Guid? TariffCategoryId { get; set; }
        public Guid? ServiceUnitId { get; set; }
        public Guid? ClinicId { get; set; }
        public Guid? PatientClassId { get; set; }
        public Guid? ProcedureId { get; set; }
        public Guid? DrugId { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsSurgeryRelated { get; set; }
        public bool? IsRoomCharge { get; set; }
        public bool? IsAdministrationFee { get; set; }
        public bool? IsRegistrationFee { get; set; }
        public bool? IsConsultationFee { get; set; }
        public bool? IsPackageTariff { get; set; }
        public bool? IsNeedDoctor { get; set; }
        public bool? IsNeedApproval { get; set; }
        public bool? IsTaxable { get; set; }
        public string? EffectiveStatus { get; set; }
        public string? Search { get; set; }
        public string SortBy { get; set; } = "sortOrder";
        public string SortDirection { get; set; } = "asc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    public class TariffCustomPeriodOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool UsesStartDate { get; set; }
        public bool UsesEndDate { get; set; }
    }

    public class TariffSortOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class TariffQueryParameterInfoResponse
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Required { get; set; } = "No";
        public string Description { get; set; } = string.Empty;
        public string? Example { get; set; }
    }

    public class TariffFormFieldMetadataResponse
    {
        public string Name { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public string InputType { get; set; } = string.Empty;
        public bool IsRequiredOnCreate { get; set; }
        public bool IsRequiredOnUpdate { get; set; }
        public string RequiredType { get; set; } = "Optional";
        public int? MaxLength { get; set; }
        public string? OptionsSource { get; set; }
        public string? Description { get; set; }
        public string? Example { get; set; }
        public int SortOrder { get; set; }
    }

    public class CreateTariffRequest
    {
        [Required]
        [MaxLength(250)]
        public string TariffName { get; set; } = string.Empty;

        [Required]
        public Guid TariffCategoryId { get; set; }

        public Guid? ServiceUnitId { get; set; }
        public Guid? ClinicId { get; set; }
        public Guid? PatientClassId { get; set; }
        public Guid? ProcedureId { get; set; }
        public Guid? DrugId { get; set; }

        /// <summary>
        /// Opsional. Komponen biaya operasi — <c>None</c>, <c>AnesthesiaService</c>, atau
        /// <c>OperatingRoomRent</c> (<c>episode-rawat-inap</c> kontrak <c>0.10.0</c> API 11.9).
        /// </summary>
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public MstSurgeryComponentType? SurgeryComponentType { get; set; }

        /// <summary>Opsional. <c>PerService</c> atau <c>PerHour</c>.</summary>
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public MstTariffChargeBasis? ChargeBasis { get; set; }

        /// <summary>Opsional. Pembulatan unit untuk tarif <c>PerHour</c>.</summary>
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public MstEquipmentRoundingRule? ChargeRounding { get; set; }

        [MaxLength(50)]
        public string? ExternalServiceCode { get; set; }

        [MaxLength(50)]
        public string? ExternalClassCode { get; set; }

        public bool IsSurgeryRelated { get; set; } = false;
        public bool IsRoomCharge { get; set; } = false;
        public bool IsAdministrationFee { get; set; } = false;
        public bool IsRegistrationFee { get; set; } = false;
        public bool IsConsultationFee { get; set; } = false;
        public bool IsPackageTariff { get; set; } = false;
        public bool IsNeedDoctor { get; set; } = false;
        public bool IsNeedApproval { get; set; } = false;

        [Range(typeof(decimal), "0", "999999999999")]
        public decimal NormalPrice { get; set; } = 0;

        /// <summary>
        /// Opsional. Persentase keuntungan (markup di atas Unit Cost, bukan margin). Wajib bila tindakan yang dipilih memiliki
        /// Tarif UC aktif; boleh kosong untuk tarif tanpa mapping Unit Cost dan untuk tarif non-tindakan (harus kosong).
        /// Pada perubahan, isian kosong berarti nilai tersimpan dipertahankan (klien lama aman). Batas atas bisnis belum
        /// diputuskan; backend hanya menolak nilai negatif, lebih dari dua desimal, atau di luar kapasitas kolom.
        /// </summary>
        public decimal? ProfitPercentage { get; set; }

        /// <summary>
        /// Opsional. Komponen jasa dokter per satu satuan tarif, tidak boleh melebihi harga normal. Dipakai sebagai bruto
        /// PPh 21 dokter bukan pegawai sebelum bagi hasil. Pada perubahan, kosong berarti nilai tersimpan dipertahankan;
        /// <c>0</c> berarti kosongkan kembali (belum diisi).
        /// </summary>
        [Range(typeof(decimal), "0", "999999999999")]
        public decimal? DoctorServiceAmount { get; set; }

        public DateTime? EffectiveStartDate { get; set; }
        public DateTime? EffectiveEndDate { get; set; }
        public bool IsTaxable { get; set; } = false;
        public int SortOrder { get; set; } = 0;

        [MaxLength(250)]
        public string? Description { get; set; }
    }

    public class UpdateTariffRequest : CreateTariffRequest
    {
        public bool IsActive { get; set; } = true;
    }

    public class UpdateTariffStatusRequest
    {
        public bool IsActive { get; set; }
    }

    public class DeleteTariffRequest
    {
        [MaxLength(250)]
        public string? DeleteReason { get; set; }
    }

    public class TariffCreateResponse
    {
        public Guid Id { get; set; }
        public string TariffCode { get; set; } = string.Empty;
        public string TariffName { get; set; } = string.Empty;
        public Guid TariffCategoryId { get; set; }
        public Guid? ProcedureId { get; set; }
        public Guid? DrugId { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public MstSurgeryComponentType SurgeryComponentType { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public MstTariffChargeBasis ChargeBasis { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public MstEquipmentRoundingRule ChargeRounding { get; set; }
        public Guid? ServiceUnitId { get; set; }
        public Guid? ClinicId { get; set; }
        public Guid? PatientClassId { get; set; }
        public decimal NormalPrice { get; set; }
        public decimal? ProfitPercentage { get; set; }
        public decimal? DoctorServiceAmount { get; set; }
        public bool IsActive { get; set; }
    }

    public class TariffUpdateResponse : TariffCreateResponse
    {
    }

    public class TariffDeleteResponse
    {
        public Guid Id { get; set; }
        public string TariffCode { get; set; } = string.Empty;
        public string TariffName { get; set; } = string.Empty;
        public bool IsDelete { get; set; }
        public DateTime? DeleteDateTime { get; set; }
    }
}

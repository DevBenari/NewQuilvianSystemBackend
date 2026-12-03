using QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Services
{
    /// <summary>
    /// Field profil barang persediaan (task ClickUp Katalog Barang): Kelayakan Peracikan dan
    /// Penggunaan Obat untuk obat, serta spesifikasi untuk barang medis/umum. Semua kolom nullable;
    /// nilai <c>null</c> pada permintaan berarti kosong.
    /// </summary>
    public static class DrugItemProfile
    {
        public static readonly string[] CompoundingEligibilities = ["ALLOWED", "NOT_ALLOWED", "CONDITIONAL", "UNVERIFIED"];
        public static readonly string[] UsageTypes = ["SINGLE_DOSE", "MULTIPLE_DOSE"];
        public static readonly string[] SterilityStatuses = ["STERILE", "NON_STERILE"];
        public static readonly string[] ReuseTypes = ["SINGLE_USE", "REUSABLE"];
        public static readonly string[] PregnancyCategories = ["A", "B", "C", "D", "X", "N"];

        /// <summary>
        /// Form baru hanya memakai Satuan Dasar (task Form Input Obat). Satuan dispense dan dosis
        /// default yang kosong diisi Satuan Dasar supaya resep yang membacanya tetap berjalan.
        /// </summary>
        public static void DefaultUnitsFromBase(CreateDrugRequest request)
        {
            if (!request.BaseUnitMeasurementId.HasValue || request.BaseUnitMeasurementId.Value == Guid.Empty)
                return;

            if (!request.DispenseUnitMeasurementId.HasValue || request.DispenseUnitMeasurementId.Value == Guid.Empty)
                request.DispenseUnitMeasurementId = request.BaseUnitMeasurementId;

            if (!request.DefaultDoseUnitMeasurementId.HasValue || request.DefaultDoseUnitMeasurementId.Value == Guid.Empty)
                request.DefaultDoseUnitMeasurementId = request.BaseUnitMeasurementId;
        }

        public static string? Validate(CreateDrugRequest request)
        {
            if (!IsAllowed(request.CompoundingEligibility, CompoundingEligibilities))
                return "Kelayakan Peracikan tidak valid. Gunakan ALLOWED, NOT_ALLOWED, CONDITIONAL, atau UNVERIFIED.";
            if (!IsAllowed(request.UsageType, UsageTypes))
                return "Penggunaan Obat tidak valid. Gunakan SINGLE_DOSE atau MULTIPLE_DOSE.";
            if (!IsAllowed(request.SterilityStatus, SterilityStatuses))
                return "Status Sterilisasi tidak valid. Gunakan STERILE atau NON_STERILE.";
            if (!IsAllowed(request.ReuseType, ReuseTypes))
                return "Jenis Penggunaan tidak valid. Gunakan SINGLE_USE atau REUSABLE.";
            if (Normalize(request.ReuseType) == "REUSABLE" && (request.MaxUsageCount is null or < 1))
                return "Maksimal penggunaan wajib diisi (minimal 1) untuk barang yang dapat digunakan kembali.";
            if (request.HasExpiryDate == true && request.ExpiryDate is null)
                return "Tanggal kadaluarsa wajib diisi bila barang memiliki kadaluarsa.";
            return null;
        }

        public static void Apply(MstDrug entity, CreateDrugRequest request)
        {
            entity.CompoundingEligibility = Normalize(request.CompoundingEligibility);
            if (entity.CompoundingEligibility != null)
            {
                // Kolom lama tetap sinkron untuk resep/racikan yang masih membacanya.
                entity.IsCompoundIngredientAllowed = entity.CompoundingEligibility is "ALLOWED" or "CONDITIONAL";
            }

            entity.UsageType = Normalize(request.UsageType);
            entity.RepeatedUseProvision = entity.UsageType == "MULTIPLE_DOSE" ? Text(request.RepeatedUseProvision) : null;

            entity.ItemSpecification = Text(request.ItemSpecification);
            entity.ItemSize = Text(request.ItemSize);
            entity.SterilityStatus = Normalize(request.SterilityStatus);
            entity.ReuseType = Normalize(request.ReuseType);
            entity.MaxUsageCount = entity.ReuseType == "REUSABLE" ? request.MaxUsageCount : null;
            entity.BatchNumber = Text(request.BatchNumber);
            entity.SerialNumber = Text(request.SerialNumber);
            entity.HasExpiryDate = request.HasExpiryDate;
            entity.ExpiryDate = request.HasExpiryDate == true ? request.ExpiryDate : null;
        }

        public static void Fill(DrugDetailResponse response, MstDrug entity)
        {
            response.CompoundingEligibility = entity.CompoundingEligibility;
            response.UsageType = entity.UsageType;
            response.RepeatedUseProvision = entity.RepeatedUseProvision;
            response.ItemSpecification = entity.ItemSpecification;
            response.ItemSize = entity.ItemSize;
            response.SterilityStatus = entity.SterilityStatus;
            response.ReuseType = entity.ReuseType;
            response.MaxUsageCount = entity.MaxUsageCount;
            response.BatchNumber = entity.BatchNumber;
            response.SerialNumber = entity.SerialNumber;
            response.HasExpiryDate = entity.HasExpiryDate;
            response.ExpiryDate = entity.ExpiryDate;
        }

        private static bool IsAllowed(string? value, string[] allowed)
        {
            var normalized = Normalize(value);
            return normalized == null || allowed.Contains(normalized);
        }

        private static string? Normalize(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim().ToUpperInvariant();

        private static string? Text(string? value)
            => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}

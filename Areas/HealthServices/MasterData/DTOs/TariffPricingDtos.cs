namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>
    /// Hasil perhitungan harga tarif tindakan terhadap Unit Cost (menu "Master Unit Cost"). Dipakai oleh pratinjau harga
    /// (<c>GET tariffs/pricing-preview</c>), blok <c>pricing</c> pada detail tarif, dan galat validasi harga.
    /// Seluruh angka dihitung backend; nilai Unit Cost, nominal keuntungan, dan tarif minimum dari klien tidak pernah dipercaya.
    /// </summary>
    public class TariffPricingResponse
    {
        public Guid ProcedureId { get; set; }

        /// <summary><c>MAPPED_ACTIVE</c>, <c>NOT_MAPPED</c>, <c>MAPPED_INACTIVE</c>, atau <c>MAPPING_INVALID</c>.</summary>
        public string MappingStatus { get; set; } = string.Empty;

        /// <summary>Penjelasan status mapping dalam bahasa Indonesia, siap ditampilkan.</summary>
        public string MappingStatusMessage { get; set; } = string.Empty;

        /// <summary><c>true</c> hanya bila <see cref="MappingStatus"/> = <c>MAPPED_ACTIVE</c> (aturan harga minimum berlaku).</summary>
        public bool IsUnitCostMapped { get; set; }

        public string? UnitCostTariffCode { get; set; }

        /// <summary>Tarif Unit Cost aktif; <c>null</c> bila mapping tidak dapat dipakai. Tidak pernah diganti 0.</summary>
        public decimal? UnitCostAmount { get; set; }

        public decimal? ProfitPercentage { get; set; }

        /// <summary>Unit Cost x persentase / 100, dibulatkan ke atas pada dua desimal.</summary>
        public decimal? ProfitAmount { get; set; }

        /// <summary>
        /// Unit Cost + nominal keuntungan, dibulatkan KE ATAS ke rupiah penuh (tidak pernah di bawah nilai matematisnya).
        /// <c>null</c> bila mapping tidak aktif atau persentase belum diisi.
        /// </summary>
        public decimal? MinimumTariff { get; set; }

        /// <summary>Harga normal yang dievaluasi (usulan pengguna pada pratinjau, nilai tersimpan pada detail).</summary>
        public decimal? ProposedPrice { get; set; }

        /// <summary><c>UNIT_COST_MARKUP</c> (mapping aktif) atau <c>LEGACY_PRICE</c> (harga tarif lama dipakai apa adanya).</summary>
        public string PricingSource { get; set; } = string.Empty;

        public bool IsBelowMinimum { get; set; }

        /// <summary><c>COMPLIANT</c>, <c>BELOW_MINIMUM</c>, <c>PERCENTAGE_MISSING</c>, <c>LEGACY_FALLBACK</c>, atau <c>NOT_EVALUATED</c>.</summary>
        public string ReviewStatus { get; set; } = string.Empty;

        public string RoundingRule { get; set; } = "CEILING_WHOLE_RUPIAH";

        /// <summary>Kode galat bila usulan tidak boleh disimpan (lihat <c>TariffPricingErrorCodes</c>); <c>null</c> bila lolos.</summary>
        public string? ViolationCode { get; set; }

        public string? ViolationMessage { get; set; }
    }

    /// <summary>
    /// Isi <c>errors</c> pada respons 400 saat harga tarif ditolak. Terstruktur agar klien dapat menandai isian yang salah
    /// dan menampilkan angka pembanding tanpa menghitung ulang.
    /// </summary>
    public class TariffPricingErrorResponse
    {
        public string ErrorCode { get; set; } = string.Empty;

        /// <summary>Isian yang salah: <c>normalPrice</c>, <c>profitPercentage</c>, atau <c>procedureId</c>.</summary>
        public string Field { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
        public Guid? ProcedureId { get; set; }
        public string? MappingStatus { get; set; }
        public string? UnitCostTariffCode { get; set; }
        public decimal? UnitCostAmount { get; set; }
        public decimal? ProfitPercentage { get; set; }
        public decimal? MinimumTariff { get; set; }
        public decimal? ProposedPrice { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>
    /// Tambah komponen Unit Cost. Kode TIDAK diterima dari klien: sistem menerbitkannya
    /// (format <c>UC-RSMMC-00001</c>) lewat NumberSeriesAllocator.
    /// </summary>
    public class CreateUnitCostComponentRequest
    {
        [Required(ErrorMessage = "Nama komponen Unit Cost wajib diisi.")]
        [MaxLength(150, ErrorMessage = "Nama komponen Unit Cost terlalu panjang. Batasnya 150 karakter.")]
        public string UnitCostComponentName { get; set; } = string.Empty;

        [MaxLength(250, ErrorMessage = "Deskripsi terlalu panjang. Batasnya 250 karakter.")]
        public string? Description { get; set; }

        /// <summary>Bawaan aktif.</summary>
        public bool IsActive { get; set; } = true;
    }

    /// <summary>
    /// Ubah komponen Unit Cost. Kode, ID, dan kolom Create* tidak dapat diubah.
    /// <see cref="IsActive"/> kosong (<c>null</c>) berarti status dipertahankan.
    /// </summary>
    public class UpdateUnitCostComponentRequest
    {
        [Required(ErrorMessage = "Nama komponen Unit Cost wajib diisi.")]
        [MaxLength(150, ErrorMessage = "Nama komponen Unit Cost terlalu panjang. Batasnya 150 karakter.")]
        public string UnitCostComponentName { get; set; } = string.Empty;

        [MaxLength(250, ErrorMessage = "Deskripsi terlalu panjang. Batasnya 250 karakter.")]
        public string? Description { get; set; }

        public bool? IsActive { get; set; }
    }

    /// <summary>Aktif/nonaktif saja. Tidak ada hapus: komponen yang tidak berlaku dinonaktifkan.</summary>
    public class UpdateUnitCostComponentStatusRequest
    {
        [Required(ErrorMessage = "Status aktif wajib diisi.")]
        public bool? IsActive { get; set; }
    }

    /// <summary>Parameter daftar (query string). Nilai sortBy dibatasi whitelist di service.</summary>
    public class UnitCostComponentListQuery
    {
        /// <summary>Tanggal awal (yyyy-MM-dd, tanggal operasional) terhadap tanggal pembuatan.</summary>
        public DateTime? StartDate { get; set; }

        /// <summary>Tanggal akhir (inklusif) terhadap tanggal pembuatan.</summary>
        public DateTime? EndDate { get; set; }

        /// <summary>today, yesterday, last7days, last30days, thisMonth, lastMonth, thisYear, atau custom.</summary>
        public string? CustomPeriod { get; set; }

        /// <summary>Cari pada kode atau nama komponen.</summary>
        [MaxLength(100, ErrorMessage = "Kata kunci pencarian terlalu panjang. Batasnya 100 karakter.")]
        public string? Search { get; set; }

        public bool? IsActive { get; set; }

        /// <summary>unitCostComponentCode, unitCostComponentName, createDateTime, updateDateTime, isActive.</summary>
        public string? SortBy { get; set; } = "createDateTime";

        /// <summary>asc atau desc.</summary>
        public string? SortDirection { get; set; } = "desc";

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    /// <summary>Satu baris daftar komponen Unit Cost.</summary>
    public class UnitCostComponentResponse
    {
        public Guid Id { get; set; }
        public string UnitCostComponentCode { get; set; } = string.Empty;
        public string UnitCostComponentName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public string? CreateByName { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string? UpdateByName { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

    /// <summary>
    /// Detail komponen Unit Cost: informasi komponen dan informasi audit (sembilan parameter yang tampil
    /// di layar detail). Dipisah dari <see cref="UnitCostComponentResponse"/> supaya detail dapat bertambah
    /// tanpa memberatkan daftar.
    /// </summary>
    public class UnitCostComponentDetailResponse : UnitCostComponentResponse
    {
    }

    /// <summary>Ringkasan untuk kartu statistik. Tidak terpengaruh filter daftar.</summary>
    public class UnitCostComponentSummaryResponse
    {
        public int TotalUnitCostComponent { get; set; }
        public int ActiveUnitCostComponent { get; set; }
        public int InactiveUnitCostComponent { get; set; }
    }

    /// <summary>Pilihan komponen untuk kotak pilihan; bawaan hanya yang aktif.</summary>
    public class UnitCostComponentOptionResponse
    {
        public Guid Id { get; set; }
        public string UnitCostComponentCode { get; set; } = string.Empty;
        public string UnitCostComponentName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    public class UnitCostComponentFilterMetadataResponse
    {
        public string DateFormat { get; set; } = "yyyy-MM-dd";
        public string CustomPeriodPriorityInfo { get; set; } =
            "Jika customPeriod diisi selain 'custom', startDate dan endDate diabaikan.";
        public UnitCostComponentDefaultFilterResponse DefaultFilter { get; set; } = new();
        public List<UnitCostComponentStatusOptionResponse> StatusOptions { get; set; } = new();
        public List<UnitCostComponentCustomPeriodOptionResponse> CustomPeriods { get; set; } = new();
        public List<UnitCostComponentSortOptionResponse> SortOptions { get; set; } = new();
        public List<string> SortDirections { get; set; } = new();
        public List<int> PageSizeOptions { get; set; } = new();
        public List<UnitCostComponentQueryParameterInfoResponse> QueryParameters { get; set; } = new();
        public List<UnitCostComponentFormFieldMetadataResponse> CreateFields { get; set; } = new();
        public List<UnitCostComponentFormFieldMetadataResponse> UpdateFields { get; set; } = new();
        public string ResetButtonLabel { get; set; } = "Reset";
    }

    public class UnitCostComponentDefaultFilterResponse
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? CustomPeriod { get; set; }
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
        public string SortBy { get; set; } = "createDateTime";
        public string SortDirection { get; set; } = "desc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    public class UnitCostComponentStatusOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class UnitCostComponentCustomPeriodOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool UsesStartDate { get; set; }
        public bool UsesEndDate { get; set; }
    }

    public class UnitCostComponentSortOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class UnitCostComponentQueryParameterInfoResponse
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Required { get; set; } = "No";
        public string Description { get; set; } = string.Empty;
        public string? Example { get; set; }
    }

    public class UnitCostComponentFormFieldMetadataResponse
    {
        public string Name { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public string InputType { get; set; } = string.Empty;
        public bool IsRequiredOnCreate { get; set; }
        public bool IsRequiredOnUpdate { get; set; }
        public string RequiredType { get; set; } = "Optional";
        public int? MaxLength { get; set; }
        public string? Description { get; set; }
        public string? Example { get; set; }
        public int SortOrder { get; set; }
    }
}

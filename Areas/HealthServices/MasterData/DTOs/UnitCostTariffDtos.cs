using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>
    /// Satu komponen Unit Cost pada permintaan tambah/ubah Tarif UC. Pada ubah, <see cref="Id"/> terisi untuk komponen
    /// yang sudah ada dan kosong untuk komponen baru. Komponen yang tidak dikirim pada ubah tidak diubah. Menghapus
    /// komponen dilakukan eksplisit dengan <see cref="IsDeleted"/> = <c>true</c> pada komponen ber-<c>Id</c>: komponen itu
    /// dihapus-lunak dan Tarif Unit Cost dihitung ulang tanpa komponen itu.
    /// </summary>
    /// <remarks>
    /// Nama dan tarif tidak lagi ditandai <c>[Required]</c> di sini karena komponen yang dihapus tidak perlu membawanya;
    /// kewajiban nama dan tarif untuk komponen yang ditambah/diubah diperiksa service dengan pesan yang sama.
    /// Kode Komponen UC TIDAK diterima dari klien: sistem menerbitkannya untuk komponen baru dan tidak pernah mengubahnya.
    /// </remarks>
    public class UnitCostTariffComponentRequest
    {
        public Guid? Id { get; set; }

        [MaxLength(150, ErrorMessage = "Komponen Unit Cost terlalu panjang. Batasnya 150 karakter.")]
        public string UnitCostComponentName { get; set; } = string.Empty;

        /// <summary>Deskripsi opsional. Pada ubah, isi yang dikirim menggantikan deskripsi lama (kosong = dikosongkan).</summary>
        [MaxLength(500, ErrorMessage = "Deskripsi komponen terlalu panjang. Batasnya 500 karakter.")]
        public string? Description { get; set; }

        public decimal? UnitCostComponentRate { get; set; }

        /// <summary>Bawaan aktif. Nonaktif membuat tarif komponen tidak ikut dijumlahkan ke Tarif Unit Cost.</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Hanya untuk ubah dan hanya bersama <see cref="Id"/>: hapus-lunak komponen ini.</summary>
        public bool IsDeleted { get; set; }
    }

    /// <summary>
    /// Tambah Tarif UC beserta komponennya. Kode TIDAK diterima dari klien: sistem menerbitkannya
    /// (format <c>UC-RSMMC-00001</c>). Tarif Unit Cost juga tidak diterima: dihitung backend dari komponen aktif.
    /// </summary>
    public class CreateUnitCostTariffRequest
    {
        [Required(ErrorMessage = "Tindakan/Pelayanan wajib dipilih.")]
        public Guid? ProcedureId { get; set; }

        /// <summary>Bawaan aktif.</summary>
        public bool IsActive { get; set; } = true;

        public List<UnitCostTariffComponentRequest> Components { get; set; } = new();
    }

    /// <summary>
    /// Ubah Tarif UC dan komponennya. Kode, ID, dan kolom Create* tidak dapat diubah.
    /// <see cref="IsActive"/> kosong (<c>null</c>) berarti status dipertahankan.
    /// </summary>
    public class UpdateUnitCostTariffRequest
    {
        [Required(ErrorMessage = "Tindakan/Pelayanan wajib dipilih.")]
        public Guid? ProcedureId { get; set; }

        public bool? IsActive { get; set; }

        /// <summary>
        /// Opsional. Nilai <c>rowVersion</c> yang dibaca klien saat membuka Tarif UC. Bila diisi dan tidak sama dengan versi terkini,
        /// perubahan ditolak 409 (ada pengguna lain yang lebih dulu mengubah). Kosong = tidak diperiksa (klien lama).
        /// </summary>
        [MaxLength(40)]
        public string? ExpectedRowVersion { get; set; }

        public List<UnitCostTariffComponentRequest> Components { get; set; } = new();
    }

    /// <summary>Aktif/nonaktif Tarif UC saja. Tidak ada hapus.</summary>
    public class UpdateUnitCostTariffStatusRequest
    {
        [Required(ErrorMessage = "Status aktif wajib diisi.")]
        public bool? IsActive { get; set; }

        /// <summary>Opsional; sama dengan <see cref="UpdateUnitCostTariffRequest.ExpectedRowVersion"/>.</summary>
        [MaxLength(40)]
        public string? ExpectedRowVersion { get; set; }
    }

    /// <summary>Parameter daftar (query string). Nilai sortBy dibatasi whitelist di service.</summary>
    public class UnitCostTariffListQuery
    {
        /// <summary>Tanggal awal (yyyy-MM-dd, tanggal operasional) terhadap tanggal pembuatan.</summary>
        public DateTime? StartDate { get; set; }

        /// <summary>Tanggal akhir (inklusif) terhadap tanggal pembuatan.</summary>
        public DateTime? EndDate { get; set; }

        /// <summary>today, yesterday, last7days, last30days, thisMonth, lastMonth, thisYear, atau custom.</summary>
        public string? CustomPeriod { get; set; }

        /// <summary>Cari pada kode Tarif UC, kode tindakan, atau nama tindakan/pelayanan.</summary>
        [MaxLength(100, ErrorMessage = "Kata kunci pencarian terlalu panjang. Batasnya 100 karakter.")]
        public string? Search { get; set; }

        public bool? IsActive { get; set; }

        /// <summary>unitCostTariffCode, procedureName, unitCostAmount, createDateTime, updateDateTime, isActive.</summary>
        public string? SortBy { get; set; } = "createDateTime";

        /// <summary>asc atau desc.</summary>
        public string? SortDirection { get; set; } = "desc";

        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    /// <summary>Satu komponen Unit Cost (child) pada detail Tarif UC.</summary>
    public class UnitCostTariffComponentResponse
    {
        public Guid Id { get; set; }
        public Guid UnitCostTariffId { get; set; }

        /// <summary>Kode Komponen UC (format UCC-RSMMC-00001), diterbitkan sistem.</summary>
        public string UnitCostComponentCode { get; set; } = string.Empty;

        public string UnitCostComponentName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal UnitCostComponentRate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

    /// <summary>Satu baris daftar Tarif UC.</summary>
    public class UnitCostTariffResponse
    {
        public Guid Id { get; set; }
        public string UnitCostTariffCode { get; set; } = string.Empty;
        public Guid ProcedureId { get; set; }
        public string ProcedureCode { get; set; } = string.Empty;
        public string ProcedureName { get; set; } = string.Empty;

        /// <summary>Tarif Unit Cost = jumlah tarif komponen yang masih aktif.</summary>
        public decimal UnitCostAmount { get; set; }

        public int ComponentCount { get; set; }
        public int ActiveComponentCount { get; set; }
        public bool IsActive { get; set; }
        public string? CreateByName { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string? UpdateByName { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        /// <summary>
        /// Token versi untuk deteksi pembaruan basi (UC-BE-06). Kirim kembali sebagai <c>expectedRowVersion</c> saat mengubah;
        /// bila Tarif UC sudah diubah pihak lain, perubahan ditolak 409.
        /// </summary>
        public string RowVersion { get; set; } = string.Empty;
    }

    /// <summary>
    /// Detail Tarif UC: informasi parent, audit, dan seluruh komponen (child) aktif maupun nonaktif.
    /// </summary>
    public class UnitCostTariffDetailResponse : UnitCostTariffResponse
    {
        public List<UnitCostTariffComponentResponse> Components { get; set; } = new();

        /// <summary>
        /// UC-BE-03: jumlah tarif tindakan (MstTariff, belum dihapus) yang memakai tindakan ini. Hanya informasi; perubahan Unit Cost
        /// tidak pernah mengubah harga tarif atau tagihan lama secara otomatis.
        /// </summary>
        public int UsedByTariffCount { get; set; }

        /// <summary>
        /// UC-BE-03: dari tarif aktif yang memakai tindakan ini, berapa yang perlu ditinjau karena persentase keuntungan belum diisi
        /// atau harga normal di bawah Unit Cost + keuntungan menurut Unit Cost saat ini. 0 bila Tarif UC ini nonaktif (aturan harga
        /// minimum tidak berlaku).
        /// </summary>
        public int NeedsReviewTariffCount { get; set; }
    }

    /// <summary>
    /// UC-BE-01/02: satu Tarif UC yang total tersimpannya tidak sama dengan jumlah komponen aktifnya. Hanya dilaporkan;
    /// tidak pernah diperbaiki otomatis.
    /// </summary>
    public class UnitCostTariffInconsistencyResponse
    {
        public Guid Id { get; set; }
        public string UnitCostTariffCode { get; set; } = string.Empty;
        public Guid ProcedureId { get; set; }
        public bool IsActive { get; set; }

        /// <summary>Nilai yang tersimpan di Tarif UC.</summary>
        public decimal StoredUnitCostAmount { get; set; }

        /// <summary>Jumlah tarif komponen aktif yang belum dihapus (rumus yang sama dengan penyimpanan).</summary>
        public decimal ComputedUnitCostAmount { get; set; }

        public int ActiveComponentCount { get; set; }

        /// <summary><c>AMOUNT_MISMATCH</c>, <c>NO_ACTIVE_COMPONENT</c>, atau <c>NON_POSITIVE_AMOUNT</c>.</summary>
        public string Reason { get; set; } = string.Empty;
    }

    /// <summary>Hasil hapus-lunak Tarif UC (detail tidak lagi dapat dibaca): identitas, jumlah komponen ikut terhapus, dan waktu hapus.</summary>
    public class UnitCostTariffDeleteResponse
    {
        public Guid Id { get; set; }
        public string UnitCostTariffCode { get; set; } = string.Empty;
        public int DeletedComponentCount { get; set; }
        public DateTime DeleteDateTime { get; set; }
    }

    /// <summary>Ringkasan untuk kartu statistik. Tidak terpengaruh filter daftar.</summary>
    public class UnitCostTariffSummaryResponse
    {
        public int TotalUnitCostTariff { get; set; }
        public int ActiveUnitCostTariff { get; set; }
        public int InactiveUnitCostTariff { get; set; }
    }

    /// <summary>Pilihan Tarif UC untuk kotak pilihan; bawaan hanya yang aktif.</summary>
    public class UnitCostTariffOptionResponse
    {
        public Guid Id { get; set; }
        public string UnitCostTariffCode { get; set; } = string.Empty;
        public Guid ProcedureId { get; set; }
        public string ProcedureName { get; set; } = string.Empty;
        public decimal UnitCostAmount { get; set; }
        public bool IsActive { get; set; }
    }

    public class UnitCostTariffFilterMetadataResponse
    {
        public string DateFormat { get; set; } = "yyyy-MM-dd";
        public string CustomPeriodPriorityInfo { get; set; } =
            "Jika customPeriod diisi selain 'custom', startDate dan endDate diabaikan.";
        public UnitCostTariffDefaultFilterResponse DefaultFilter { get; set; } = new();
        public List<UnitCostTariffStatusOptionResponse> StatusOptions { get; set; } = new();
        public List<UnitCostTariffCustomPeriodOptionResponse> CustomPeriods { get; set; } = new();
        public List<UnitCostTariffSortOptionResponse> SortOptions { get; set; } = new();
        public List<string> SortDirections { get; set; } = new();
        public List<int> PageSizeOptions { get; set; } = new();
        public List<UnitCostTariffQueryParameterInfoResponse> QueryParameters { get; set; } = new();
        public List<UnitCostTariffFormFieldMetadataResponse> CreateFields { get; set; } = new();
        public List<UnitCostTariffFormFieldMetadataResponse> UpdateFields { get; set; } = new();
        public string ResetButtonLabel { get; set; } = "Reset";
    }

    public class UnitCostTariffDefaultFilterResponse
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

    public class UnitCostTariffStatusOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class UnitCostTariffCustomPeriodOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool UsesStartDate { get; set; }
        public bool UsesEndDate { get; set; }
    }

    public class UnitCostTariffSortOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    public class UnitCostTariffQueryParameterInfoResponse
    {
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Required { get; set; } = "No";
        public string Description { get; set; } = string.Empty;
        public string? Example { get; set; }
    }

    public class UnitCostTariffFormFieldMetadataResponse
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

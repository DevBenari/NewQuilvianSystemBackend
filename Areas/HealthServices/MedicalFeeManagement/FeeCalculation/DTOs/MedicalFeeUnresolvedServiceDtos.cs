using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs
{
    // =========================================================================
    // Request DTOs
    // =========================================================================

    /// <summary>
    /// Parameter pencarian, penyaringan, dan pengurutan daftar layanan belum dapat dihitung (MdfUnresolvedService).
    /// </summary>
    public class UnresolvedServicePagedQuery
    {
        public Guid? PeriodId { get; set; }
        public string? Reason { get; set; }
        public string? Status { get; set; }
        public string? SourceDomain { get; set; }
        public string? Search { get; set; }

        /// <summary>CASH, INSURANCE, atau COMPANY_GUARANTOR menurut sumber pembayaran aktif kunjungan baris tagihannya.</summary>
        public string? PayerType { get; set; }

        /// <summary>Perusahaan asuransi pada kunjungan. Filter penjamin diabaikan bagi pemanggil yang dibatasi ke datanya sendiri.</summary>
        public Guid? InsuranceProviderId { get; set; }
        public string? SortBy { get; set; } = "DetectedAt";
        public string? SortDirection { get; set; } = "desc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    /// <summary>
    /// Permintaan pengesampingan layanan belum dapat dihitung (MDF-DES-014, MDF-VAL-1.0 §7.1).
    /// Menuntut catatan resmi pengesampingan minimal 10 karakter.
    /// </summary>
    public class WaiveUnresolvedServiceRequest
    {
        [Required(ErrorMessage = "Catatan pengesampingan (ResolutionNote) wajib diisi.")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Catatan pengesampingan harus 10-500 karakter.")]
        public string ResolutionNote { get; set; } = string.Empty;
    }

    // =========================================================================
    // Response DTOs
    // =========================================================================

    /// <summary>
    /// Data item layanan belum dapat dihitung beserta alasan dan referensi sumbernya.
    /// </summary>
    public class UnresolvedServiceItemResponse
    {
        public Guid Id { get; set; }
        public Guid PeriodId { get; set; }
        public string PeriodCode { get; set; } = string.Empty;
        public string SourceDomain { get; set; } = string.Empty;
        public string SourceDetailId { get; set; } = string.Empty;
        public Guid? InvoiceItemId { get; set; }
        public Guid? TariffId { get; set; }
        public string? TariffName { get; set; }
        public DateOnly ServiceDate { get; set; }
        public decimal? BaseAmount { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string? ReasonDetail { get; set; }
        public DateTime DetectedAt { get; set; }
        public string Status { get; set; } = MdfUnresolvedStatuses.Open;
        public Guid? ResolvedBy { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string? ResolutionNote { get; set; }

        // ---------------------------------------------------------------------
        // Identitas pelaksana — diturunkan saat dibaca dari catatan sumber layanan (baca-saja, tanpa kolom baru).
        // Nilainya BUKAN data tersimpan pada MdfUnresolvedService; bila transaksi sumber berubah sesudah deteksi,
        // hasilnya ikut berubah dan petugas diminta menghitung ulang periode.
        // ---------------------------------------------------------------------

        /// <summary>Doctor atau Workforce (MdfPayeeTypes). Null bila pelaksana tidak dapat diidentifikasi.</summary>
        public string? PayeeType { get; set; }

        /// <summary>MstDoctor.Id atau MstWorkforceProfile.Id menurut PayeeType. Null bila tidak teridentifikasi.</summary>
        public Guid? PayeeReferenceId { get; set; }

        /// <summary>Nama pelaksana untuk tampilan. Null bila tidak teridentifikasi atau tidak ditemukan pada master.</summary>
        public string? PayeeName { get; set; }

        /// <summary>Hasil penelusuran pelaksana (MdfUnresolvedPayeeResolutions).</summary>
        public string? PayeeResolution { get; set; }

        /// <summary>Penjelasan bagi petugas bila pelaksana belum dapat diidentifikasi ("Perlu Identifikasi Pelaksana").</summary>
        public string? PayeeResolutionNote { get; set; }

        /// <summary>
        /// Kesepakatan tarif Aktif milik pelaksana yang berlaku pada tanggal layanan (sama dengan yang dipakai mesin kalkulasi).
        /// Null bila pelaksana belum punya kesepakatan Aktif pada tanggal itu.
        /// </summary>
        public Guid? RelevantAgreementId { get; set; }

        public string? RelevantAgreementNumber { get; set; }

        /// <summary>Jejak penjamin/cakupan baris tagihan. Null bagi pemanggil yang dibatasi ke datanya sendiri.</summary>
        public MedicalFeeInsuranceTraceResponse? Insurance { get; set; }
    }

    /// <summary>
    /// Kode hasil penelusuran identitas pelaksana pada layanan belum terhitung. Tidak disimpan ke database.
    /// </summary>
    public static class MdfUnresolvedPayeeResolutions
    {
        /// <summary>Pelaksana teridentifikasi dari catatan sumber layanan.</summary>
        public const string Resolved = "RESOLVED";

        /// <summary>Catatan sumber ada, tetapi pelaksana memang belum diisi pada transaksi sumber.</summary>
        public const string PerformerMissing = "PERFORMER_MISSING";

        /// <summary>Catatan sumber tidak ditemukan atau sudah berubah sejak deteksi (mis. anggota tim operasi diganti).</summary>
        public const string SourceNotFound = "SOURCE_NOT_FOUND";

        /// <summary>Domain sumber tidak didukung untuk penelusuran pelaksana.</summary>
        public const string UnsupportedSource = "UNSUPPORTED_SOURCE";

        /// <summary>Pemanggil dibatasi hanya melihat datanya sendiri, sehingga identitas pelaksana tidak dikembalikan.</summary>
        public const string NotAuthorized = "NOT_AUTHORIZED";
    }

    /// <summary>
    /// Ringkasan statistik dan rekapitulasi layanan belum dapat dihitung per alasan dan per modul sumber.
    /// </summary>
    public class UnresolvedSummaryResponse
    {
        public int Total { get; set; }
        public int OpenCount { get; set; }
        public int ResolvedCount { get; set; }
        public int WaivedCount { get; set; }
        public Dictionary<string, int> ByReason { get; set; } = new();
        public Dictionary<string, int> BySourceDomain { get; set; } = new();
    }

    /// <summary>
    /// Metadata konfigurasi filter, sort, dan pagination untuk tabel frontend layanan unresolved.
    /// </summary>
    public class UnresolvedFilterMetadataResponse
    {
        public UnresolvedDefaultFilterResponse DefaultFilter { get; set; } = new();
        public List<UnresolvedSortOptionResponse> SortOptions { get; set; } = new();
        public List<string> SortDirections { get; set; } = new() { "asc", "desc" };
        public List<int> PageSizeOptions { get; set; } = new() { 10, 25, 50, 100 };
        public List<string> StatusOptions { get; set; } = new()
        {
            MdfUnresolvedStatuses.Open,
            MdfUnresolvedStatuses.Resolved,
            MdfUnresolvedStatuses.Waived
        };
        public List<string> ReasonOptions { get; set; } = new()
        {
            MdfUnresolvedReasons.PerformerMissing,
            MdfUnresolvedReasons.AgreementMissing,
            MdfUnresolvedReasons.RuleMissing,
            MdfUnresolvedReasons.ContractExpired,
            MdfUnresolvedReasons.RoleUnmapped,
            MdfUnresolvedReasons.SourceUnsupported
        };
        public List<string> SourceDomainOptions { get; set; } = new()
        {
            MdfServiceSourceDomains.OperatingRoom,
            MdfServiceSourceDomains.Procedure,
            MdfServiceSourceDomains.Laboratory,
            MdfServiceSourceDomains.Adhoc,
            MdfServiceSourceDomains.AdhocCatalog,
            MdfServiceSourceDomains.Optical,
            MdfServiceSourceDomains.Consultation,
            MdfServiceSourceDomains.PhysicianVisit
        };
        public string ResetButtonLabel { get; set; } = "Reset";
    }

    public class UnresolvedDefaultFilterResponse
    {
        public string SortBy { get; set; } = "DetectedAt";
        public string SortDirection { get; set; } = "desc";
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    public class UnresolvedSortOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }
}

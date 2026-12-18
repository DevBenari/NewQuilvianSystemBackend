using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>
    /// Satu baris komponen HARGA JUAL yang dikirim klien (FIN-01). Hanya masukan: <c>calculatedAmount</c> tidak pernah diterima dari
    /// klien, selalu dihitung backend.
    /// </summary>
    public class TariffComponentInput
    {
        /// <summary>Kode komponen (A-Z, 0-9, _ dan -; unik dalam satu tarif). Menjadi kunci pencocokan saat simpan.</summary>
        [MaxLength(50)]
        public string ComponentCode { get; set; } = string.Empty;

        [MaxLength(150)]
        public string ComponentName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        /// <summary><c>NOMINAL</c> (rupiah) atau <c>PERCENTAGE</c> (persen dari dasar).</summary>
        [MaxLength(20)]
        public string ValueType { get; set; } = string.Empty;

        /// <summary>Dasar persentase. Kosong = <c>UNIT_COST</c>, satu-satunya yang dikenal.</summary>
        [MaxLength(30)]
        public string? CalculationBasis { get; set; }

        public decimal? InputValue { get; set; }

        public bool IsActive { get; set; } = true;
    }

    /// <summary>Pratinjau baca-saja: Unit Cost tindakan + komponen usulan → rincian dan harga hasil hitung backend.</summary>
    public class TariffComponentPreviewRequest
    {
        [Required(ErrorMessage = "Tindakan wajib dipilih.")]
        public Guid? ProcedureId { get; set; }

        public List<TariffComponentInput> Components { get; set; } = new();
    }

    /// <summary>Simpan seluruh komponen satu tarif (menggantikan set komponen sebelumnya) dan jadikan tarif <c>COMPONENT_BASED</c>.</summary>
    public class SaveTariffComponentsRequest
    {
        /// <summary>Opsional; <c>rowVersion</c> yang dibaca klien. Tidak sama dengan versi terkini = 409. Kosong = tidak diperiksa.</summary>
        [MaxLength(40)]
        public string? ExpectedRowVersion { get; set; }

        public List<TariffComponentInput> Components { get; set; } = new();
    }

    /// <summary>Buat tarif pengganti: tarif lama ditutup di tanggal mulai tarif baru, komponennya disalin dan harga dihitung ulang backend.</summary>
    public class CreateTariffSuccessorRequest
    {
        /// <summary>Tanggal mulai tarif pengganti. Harus setelah tanggal mulai tarif lama dan (bila tarif lama berakhir) sebelum tanggal berakhirnya. Tarif lama berakhir di tanggal ini (akhir eksklusif).</summary>
        [Required(ErrorMessage = "Tanggal mulai tarif pengganti wajib diisi.")]
        public DateTime? EffectiveStartDate { get; set; }

        [MaxLength(40)]
        public string? ExpectedRowVersion { get; set; }
    }

    public class TariffSuccessorResponse
    {
        public Guid PreviousTariffId { get; set; }
        public string PreviousTariffCode { get; set; } = string.Empty;
        public DateTime? PreviousEffectiveEndDate { get; set; }
        public Guid NewTariffId { get; set; }
        public string NewTariffCode { get; set; } = string.Empty;
        public TariffComponentDetailResponse NewTariff { get; set; } = new();
    }

    public class TariffComponentLineResponse
    {
        public Guid? Id { get; set; }
        public string ComponentCode { get; set; } = string.Empty;
        public string ComponentName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int SortOrder { get; set; }
        public string ValueType { get; set; } = string.Empty;
        public string CalculationBasis { get; set; } = string.Empty;
        public decimal InputValue { get; set; }

        /// <summary>Hasil hitung backend dalam rupiah. Tidak pernah dari klien.</summary>
        public decimal CalculatedAmount { get; set; }

        public bool IsActive { get; set; }
    }

    /// <summary>Rincian harga: Unit Cost, komponen, total komponen, dan harga hasil hitung.</summary>
    public class TariffComponentBreakdownResponse
    {
        public Guid? ProcedureId { get; set; }

        /// <summary><c>MAPPED_ACTIVE</c>, <c>NOT_MAPPED</c>, <c>MAPPED_INACTIVE</c>, atau <c>MAPPING_INVALID</c>.</summary>
        public string MappingStatus { get; set; } = string.Empty;

        public string MappingStatusMessage { get; set; } = string.Empty;
        public string? UnitCostTariffCode { get; set; }

        /// <summary>Unit Cost aktif; <c>null</c> bila mapping tidak dapat dipakai (tidak pernah diganti 0).</summary>
        public decimal? UnitCostAmount { get; set; }

        public List<TariffComponentLineResponse> Components { get; set; } = new();

        /// <summary>Jumlah <c>calculatedAmount</c> komponen aktif; <c>null</c> bila Unit Cost tidak tersedia atau masukan tidak sah.</summary>
        public decimal? ComponentTotal { get; set; }

        /// <summary>Harga hasil hitung = Unit Cost + total komponen, dibulatkan KE ATAS ke rupiah penuh. Inilah <c>NormalPrice</c> tarif.</summary>
        public decimal? ComputedPrice { get; set; }

        public string RoundingRule { get; set; } = "COMPONENT_CEILING_2DP__PRICE_CEILING_WHOLE_RUPIAH";

        /// <summary>Saklar pilot <c>Tariff:ComponentPricing:Enabled</c>. <c>false</c> = menyimpan komponen ditolak 409; layar menyembunyikan tombol ubah.</summary>
        public bool ComponentPricingEnabled { get; set; }

        /// <summary>Kode galat bila usulan tidak boleh disimpan (lihat <c>TariffComponentErrorCodes</c>); <c>null</c> bila lolos.</summary>
        public string? ViolationCode { get; set; }

        public string? ViolationMessage { get; set; }
    }

    /// <summary>Komponen tersimpan satu tarif beserta rincian, status review terhadap Unit Cost terkini, dan token versi.</summary>
    public class TariffComponentDetailResponse : TariffComponentBreakdownResponse
    {
        public Guid TariffId { get; set; }
        public string TariffCode { get; set; } = string.Empty;

        /// <summary><c>LEGACY_PRICE</c> atau <c>COMPONENT_BASED</c>.</summary>
        public string PricingMode { get; set; } = string.Empty;

        /// <summary>Harga normal tersimpan. Pada <c>COMPONENT_BASED</c> selalu sama dengan <see cref="TariffComponentBreakdownResponse.ComputedPrice"/> saat disimpan.</summary>
        public decimal NormalPrice { get; set; }

        /// <summary>Komponen jasa dokter (dasar bruto pajak dokter) — metrik TERPISAH, tidak termasuk penjumlahan komponen mana pun.</summary>
        public decimal? DoctorServiceAmount { get; set; }

        /// <summary>Unit Cost saat harga terakhir dihitung.</summary>
        public decimal? UnitCostSnapshotAmount { get; set; }

        public DateTime? PricingCalculatedAt { get; set; }

        /// <summary>Lihat <c>TariffPricingReviewStatuses</c>: <c>COMPONENT_CURRENT</c>, <c>UNIT_COST_CHANGED</c>, <c>UNIT_COST_UNAVAILABLE</c>; <c>NOT_APPLICABLE</c> bila bukan COMPONENT_BASED.</summary>
        public string ReviewStatus { get; set; } = string.Empty;

        /// <summary>Tarif sudah dirujuk transaksi (tagihan/tindakan/laboratorium): komponennya tidak boleh diubah; tutup tanggal efektif dan buat tarif baru.</summary>
        public bool IsReferencedByTransactions { get; set; }

        public string RowVersion { get; set; } = string.Empty;
    }
}

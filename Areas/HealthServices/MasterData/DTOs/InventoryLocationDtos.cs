using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>Nilai Tipe Lokasi Persediaan yang disimpan di MstDrugStorageLocation.InventoryLocationType.</summary>
    public static class InventoryLocationTypes
    {
        public const string Warehouse = "WAREHOUSE";
        public const string Depot = "DEPOT";
        public const string Unit = "UNIT";

        public static readonly IReadOnlyList<InventoryLocationOptionResponse> Options =
        [
            new() { Value = Warehouse, Label = "Gudang" },
            new() { Value = Depot, Label = "Depo" },
            new() { Value = Unit, Label = "Unit" },
        ];

        public static bool IsValid(string? value) => Options.Any(x => x.Value == value);
    }

    /// <summary>Nilai Grup Lokasi Persediaan yang disimpan di kolom existing LocationGroupName.</summary>
    public static class InventoryLocationGroups
    {
        public const string Pharmacy = "Farmasi";
        public const string General = "Umum";

        public static readonly IReadOnlyList<InventoryLocationOptionResponse> Options =
        [
            new() { Value = Pharmacy, Label = "Farmasi" },
            new() { Value = General, Label = "Umum" },
        ];

        public static bool IsValid(string? value) => Options.Any(x => x.Value == value);
    }

    public class InventoryLocationOptionResponse
    {
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }

    /// <summary>Pilihan form dan kesiapan penyimpanan tipe.</summary>
    public class InventoryLocationMetadataResponse
    {
        public List<InventoryLocationOptionResponse> Types { get; set; } = [];
        public List<InventoryLocationOptionResponse> Groups { get; set; } = [];

        /// <summary>
        /// False sampai kolom MstDrugStorageLocation.InventoryLocationType dimigrasi. Kolom itu dipetakan
        /// pada entity lokasi, sehingga sebelum migrasi SEMUA query lokasi (termasuk transaksi stok) gagal;
        /// karena itu skema dan aplikasi wajib dirilis bersamaan (coordinated release).
        /// </summary>
        public bool IsTypeAvailable { get; set; }

        /// <summary>Jumlah lokasi yang belum diberi Tipe ("Belum diklasifikasikan"); null bila kolom belum ada.</summary>
        public int? UnclassifiedCount { get; set; }
    }

    public class InventoryLocationResponse
    {
        public Guid Id { get; set; }
        public string InventoryLocationCode { get; set; } = string.Empty;
        public string InventoryLocationName { get; set; } = string.Empty;

        /// <summary>Kosong untuk lokasi lama yang belum diklasifikasikan.</summary>
        public string? InventoryLocationType { get; set; }

        /// <summary>
        /// Isi LocationGroupName. Data lama dapat berisi teks lain selain Farmasi/Umum; ditampilkan apa
        /// adanya dan baru dibakukan saat lokasinya disimpan lewat form baru.
        /// </summary>
        public string? InventoryLocationGroup { get; set; }

        /// <summary>
        /// Konfigurasi routing existing (StorageLocationType), hanya untuk dibaca. Tidak diubah form
        /// Lokasi Persediaan; diatur lewat Konfigurasi Operasional.
        /// </summary>
        public string? RoutingType { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

    /// <summary>Form Lokasi Persediaan: hanya empat parameter dari analis.</summary>
    public class SaveInventoryLocationRequest
    {
        [Required(ErrorMessage = "Kode Lokasi Persediaan wajib diisi.")]
        [MaxLength(50, ErrorMessage = "Kode Lokasi Persediaan terlalu panjang. Batasnya 50 karakter.")]
        public string InventoryLocationCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama Lokasi Persediaan wajib diisi.")]
        [MaxLength(150, ErrorMessage = "Nama Lokasi Persediaan terlalu panjang. Batasnya 150 karakter.")]
        public string InventoryLocationName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tipe Lokasi Persediaan wajib dipilih.")]
        public string InventoryLocationType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Grup Lokasi Persediaan wajib dipilih.")]
        public string InventoryLocationGroup { get; set; } = string.Empty;
    }

    public class UpdateInventoryLocationStatusRequest
    {
        public bool IsActive { get; set; }
    }
}

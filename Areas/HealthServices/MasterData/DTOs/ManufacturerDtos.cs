using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>Satu data master produsen.</summary>
    public class ManufacturerResponse
    {
        public Guid Id { get; set; }
        public string ManufacturerCode { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

    /// <summary>Pilihan produsen yang aktif, untuk kotak pilihan.</summary>
    public class ManufacturerOptionResponse
    {
        public Guid Id { get; set; }
        public string ManufacturerCode { get; set; } = string.Empty;
        public string ManufacturerName { get; set; } = string.Empty;
    }

    public class CreateManufacturerRequest
    {
        [Required(ErrorMessage = "Kode produsen wajib diisi.")]
        [MaxLength(50, ErrorMessage = "Kode produsen terlalu panjang. Batasnya 50 karakter.")]
        public string ManufacturerCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama produsen wajib diisi.")]
        [MaxLength(200, ErrorMessage = "Nama produsen terlalu panjang. Batasnya 200 karakter.")]
        public string ManufacturerName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

    /// <summary>Ubah produsen. Kode boleh dibetulkan selama belum dipakai data lain.</summary>
    public class UpdateManufacturerRequest : CreateManufacturerRequest
    {
    }

    /// <summary>
    /// Aktif/nonaktif. Tidak ada hapus: data yang tidak berlaku dinonaktifkan supaya data lain
    /// yang kelak merujuknya tetap terbaca.
    /// </summary>
    public class UpdateManufacturerStatusRequest
    {
        public bool IsActive { get; set; }
    }
}

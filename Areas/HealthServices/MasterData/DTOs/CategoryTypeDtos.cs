using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>Satu data master tipe kategori.</summary>
    public class CategoryTypeResponse
    {
        public Guid Id { get; set; }
        public string CategoryTypeCode { get; set; } = string.Empty;
        public string CategoryTypeName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

    /// <summary>Pilihan tipe kategori yang aktif, untuk kotak pilihan.</summary>
    public class CategoryTypeOptionResponse
    {
        public Guid Id { get; set; }
        public string CategoryTypeCode { get; set; } = string.Empty;
        public string CategoryTypeName { get; set; } = string.Empty;
    }

    public class CreateCategoryTypeRequest
    {
        [Required(ErrorMessage = "Kode tipe kategori wajib diisi.")]
        [MaxLength(50, ErrorMessage = "Kode tipe kategori terlalu panjang. Batasnya 50 karakter.")]
        public string CategoryTypeCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama tipe kategori wajib diisi.")]
        [MaxLength(100, ErrorMessage = "Nama tipe kategori terlalu panjang. Batasnya 100 karakter.")]
        public string CategoryTypeName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

    /// <summary>Ubah tipe kategori. Kode boleh dibetulkan selama belum dipakai data lain.</summary>
    public class UpdateCategoryTypeRequest : CreateCategoryTypeRequest
    {
    }

    /// <summary>
    /// Aktif/nonaktif. Tidak ada hapus: data yang tidak berlaku dinonaktifkan supaya data lain
    /// yang kelak merujuknya tetap terbaca.
    /// </summary>
    public class UpdateCategoryTypeStatusRequest
    {
        public bool IsActive { get; set; }
    }
}

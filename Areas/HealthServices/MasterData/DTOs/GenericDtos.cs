using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>Satu data master generik.</summary>
    public class GenericResponse
    {
        public Guid Id { get; set; }
        public string GenericCode { get; set; } = string.Empty;
        public string GenericName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

    /// <summary>Pilihan generik yang aktif, untuk kotak pilihan.</summary>
    public class GenericOptionResponse
    {
        public Guid Id { get; set; }
        public string GenericCode { get; set; } = string.Empty;
        public string GenericName { get; set; } = string.Empty;
    }

    public class CreateGenericRequest
    {
        [Required(ErrorMessage = "Kode generik wajib diisi.")]
        [MaxLength(50, ErrorMessage = "Kode generik terlalu panjang. Batasnya 50 karakter.")]
        public string GenericCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama generik wajib diisi.")]
        [MaxLength(200, ErrorMessage = "Nama generik terlalu panjang. Batasnya 200 karakter.")]
        public string GenericName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

    /// <summary>Ubah generik. Kode boleh dibetulkan selama belum dipakai data lain.</summary>
    public class UpdateGenericRequest : CreateGenericRequest
    {
    }

    /// <summary>
    /// Aktif/nonaktif. Tidak ada hapus: data yang tidak berlaku dinonaktifkan supaya data lain
    /// yang kelak merujuknya tetap terbaca.
    /// </summary>
    public class UpdateGenericStatusRequest
    {
        public bool IsActive { get; set; }
    }
}

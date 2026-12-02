using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>Satu data master bentuk sediaan.</summary>
    public class DosageFormResponse
    {
        public Guid Id { get; set; }
        public string DosageFormCode { get; set; } = string.Empty;
        public string DosageFormName { get; set; } = string.Empty;
        public string LatinCode { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

    /// <summary>Pilihan bentuk sediaan yang aktif, untuk kotak pilihan.</summary>
    public class DosageFormOptionResponse
    {
        public Guid Id { get; set; }
        public string DosageFormCode { get; set; } = string.Empty;
        public string DosageFormName { get; set; } = string.Empty;
        public string LatinCode { get; set; } = string.Empty;
    }

    public class CreateDosageFormRequest
    {
        [Required(ErrorMessage = "Kode bentuk sediaan wajib diisi.")]
        [MaxLength(50, ErrorMessage = "Kode bentuk sediaan terlalu panjang. Batasnya 50 karakter.")]
        public string DosageFormCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama bentuk sediaan wajib diisi.")]
        [MaxLength(100, ErrorMessage = "Nama bentuk sediaan terlalu panjang. Batasnya 100 karakter.")]
        public string DosageFormName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kode Latin wajib diisi.")]
        [MaxLength(30, ErrorMessage = "Kode Latin terlalu panjang. Batasnya 30 karakter.")]
        public string LatinCode { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }

    /// <summary>Ubah bentuk sediaan. Kode boleh dibetulkan selama belum dipakai data lain.</summary>
    public class UpdateDosageFormRequest : CreateDosageFormRequest
    {
    }

    /// <summary>
    /// Aktif/nonaktif. Tidak ada hapus: data yang tidak berlaku dinonaktifkan supaya data lain
    /// yang kelak merujuknya tetap terbaca.
    /// </summary>
    public class UpdateDosageFormStatusRequest
    {
        public bool IsActive { get; set; }
    }
}

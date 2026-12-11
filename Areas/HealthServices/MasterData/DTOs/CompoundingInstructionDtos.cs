using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>Satu data master instruksi peracikan.</summary>
    public class CompoundingInstructionResponse
    {
        public Guid Id { get; set; }
        public string InstructionCode { get; set; } = string.Empty;
        public string? LatinCode { get; set; }
        public string InstructionName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

    /// <summary>Pilihan instruksi peracikan yang aktif, untuk kotak pilihan.</summary>
    public class CompoundingInstructionOptionResponse
    {
        public Guid Id { get; set; }
        public string InstructionCode { get; set; } = string.Empty;
        public string InstructionName { get; set; } = string.Empty;
        public string? LatinCode { get; set; }
    }

    public class CreateCompoundingInstructionRequest
    {
        [Required(ErrorMessage = "Kode instruksi wajib diisi.")]
        [MaxLength(50, ErrorMessage = "Kode instruksi terlalu panjang. Batasnya 50 karakter.")]
        public string InstructionCode { get; set; } = string.Empty;

        [MaxLength(30, ErrorMessage = "Kode Latin terlalu panjang. Batasnya 30 karakter.")]
        public string? LatinCode { get; set; }

        [Required(ErrorMessage = "Nama instruksi wajib diisi.")]
        [MaxLength(150, ErrorMessage = "Nama instruksi terlalu panjang. Batasnya 150 karakter.")]
        public string InstructionName { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Deskripsi terlalu panjang. Batasnya 500 karakter.")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }

    /// <summary>Ubah instruksi peracikan. Kode boleh dibetulkan selama belum dipakai data lain.</summary>
    public class UpdateCompoundingInstructionRequest : CreateCompoundingInstructionRequest
    {
    }

    /// <summary>
    /// Aktif/nonaktif. Tidak ada hapus: data yang tidak berlaku dinonaktifkan supaya data lain
    /// yang kelak merujuknya tetap terbaca.
    /// </summary>
    public class UpdateCompoundingInstructionStatusRequest
    {
        public bool IsActive { get; set; }
    }
}

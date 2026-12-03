using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.DTOs
{
    /// <summary>Satu data master rute pemberian.</summary>
    public class MedicationRouteResponse
    {
        public Guid Id { get; set; }
        public string RouteCode { get; set; } = string.Empty;
        public string RouteName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? UpdateDateTime { get; set; }
    }

    /// <summary>Pilihan rute pemberian yang aktif, untuk kotak pilihan.</summary>
    public class MedicationRouteOptionResponse
    {
        public Guid Id { get; set; }
        public string RouteCode { get; set; } = string.Empty;
        public string RouteName { get; set; } = string.Empty;
    }

    public class CreateMedicationRouteRequest
    {
        [Required(ErrorMessage = "Kode rute wajib diisi.")]
        [MaxLength(50, ErrorMessage = "Kode rute terlalu panjang. Batasnya 50 karakter.")]
        public string RouteCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Nama rute pemberian wajib diisi.")]
        [MaxLength(100, ErrorMessage = "Nama rute pemberian terlalu panjang. Batasnya 100 karakter.")]
        public string RouteName { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "Deskripsi terlalu panjang. Batasnya 500 karakter.")]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }

    /// <summary>Ubah rute pemberian. Kode boleh dibetulkan selama belum dipakai data lain.</summary>
    public class UpdateMedicationRouteRequest : CreateMedicationRouteRequest
    {
    }

    /// <summary>
    /// Aktif/nonaktif. Tidak ada hapus: data yang tidak berlaku dinonaktifkan supaya data lain
    /// yang kelak merujuknya tetap terbaca.
    /// </summary>
    public class UpdateMedicationRouteStatusRequest
    {
        public bool IsActive { get; set; }
    }
}

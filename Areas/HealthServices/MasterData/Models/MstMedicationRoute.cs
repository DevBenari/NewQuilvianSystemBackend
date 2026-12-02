using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Rute pemberian obat kepada pasien, misalnya Oral, Intravena (IV), atau Topikal.
    ///
    /// Berbeda dengan bentuk sediaan: Tablet adalah bentuk sediaan, Oral adalah rute. Satu obat
    /// dapat punya lebih dari satu rute yang diizinkan, dan tidak semua bentuk sediaan cocok untuk
    /// semua rute; kaitannya ke obat menunggu keputusan analis.
    /// </summary>
    [Table("MstMedicationRoute", Schema = "public")]
    public class MstMedicationRoute : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string RouteCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string RouteName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

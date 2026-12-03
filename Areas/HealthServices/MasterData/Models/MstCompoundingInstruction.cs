using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Instruksi peracikan obat beserta singkatan Latinnya, misalnya m.f. (misce fiat) dan d.t.d.
    /// (da tales doses).
    ///
    /// Hanya rujukan istilah. Master ini TIDAK menghitung dosis dan TIDAK menggantikan signa resep;
    /// kaitannya ke resep racikan menunggu keputusan analis. Singkatan dan tafsirannya wajib
    /// diverifikasi apoteker sebelum dipakai secara klinis.
    /// </summary>
    [Table("MstCompoundingInstruction", Schema = "public")]
    public class MstCompoundingInstruction : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [MaxLength(50)]
        public string InstructionCode { get; set; } = string.Empty;

        [MaxLength(30)]
        public string? LatinCode { get; set; }

        [Required]
        [MaxLength(150)]
        public string InstructionName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

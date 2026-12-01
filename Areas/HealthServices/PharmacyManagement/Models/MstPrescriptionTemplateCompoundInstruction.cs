using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.PharmacyManagement.Models
{
    /// <summary>
    /// Instruksi peracikan terstruktur pada racikan TEMPLATE resep (FIN-22). Template bukan dokumen klinis
    /// historis, sehingga tidak menyimpan snapshot: tampilan memakai nilai master terkini, dan saat template
    /// diterapkan ke resep hanya master AKTIF yang dipasang (snapshot dibuat pada racikan resep).
    /// Template diperbarui dengan pola soft delete + buat ulang racikan, jadi baris ini ikut dibuat ulang.
    /// </summary>
    [Table("MstPrescriptionTemplateCompoundInstruction", Schema = "public")]
    public class MstPrescriptionTemplateCompoundInstruction : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid PrescriptionTemplateCompoundId { get; set; }

        public Guid CompoundingInstructionId { get; set; }

        public int Sequence { get; set; }

        public MstPrescriptionTemplateCompound? PrescriptionTemplateCompound { get; set; }

        public MstCompoundingInstruction? CompoundingInstruction { get; set; }
    }
}

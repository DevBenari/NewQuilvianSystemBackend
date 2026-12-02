using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Penghubung Master Persediaan (MstDrug) dengan MstMedicationRoute: satu obat dapat memiliki lebih dari satu
    /// rute pemberian, dan satu rute pemberian dipakai banyak obat (Many-to-Many, keputusan pemilik 04, 2026-12-01).
    ///
    /// Satu pasangan obat–rute pemberian hanya boleh satu baris yang belum dihapus. Melepas pasangan dilakukan
    /// dengan soft delete supaya riwayat tetap terbaca; memasangnya kembali membuat baris baru.
    /// </summary>
    [Table("MstDrugMedicationRoute", Schema = "public")]
    public class MstDrugMedicationRoute : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid DrugId { get; set; }

        public Guid MedicationRouteId { get; set; }

        public MstDrug? Drug { get; set; }

        public MstMedicationRoute? MedicationRoute { get; set; }
    }
}

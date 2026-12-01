using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Penghubung Master Persediaan (MstDrug) dengan MstGeneric: satu obat dapat memiliki lebih dari satu
    /// zat aktif, dan satu zat aktif dipakai banyak obat (Many-to-Many, keputusan pemilik 04, 2026-12-01).
    ///
    /// Satu pasangan obat–zat aktif hanya boleh satu baris yang belum dihapus. Melepas pasangan dilakukan
    /// dengan soft delete supaya riwayat tetap terbaca; memasangnya kembali membuat baris baru.
    /// </summary>
    [Table("MstDrugGeneric", Schema = "public")]
    public class MstDrugGeneric : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid DrugId { get; set; }

        public Guid GenericId { get; set; }

        public MstDrug? Drug { get; set; }

        public MstGeneric? Generic { get; set; }
    }
}

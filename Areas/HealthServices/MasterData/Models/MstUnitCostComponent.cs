using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Master komponen pembentuk Unit Cost tindakan dan layanan rumah sakit (menu "Master Unit Cost").
    /// </summary>
    /// <remarks>
    /// <para>
    /// Hanya identitas komponen: kode, nama, deskripsi, dan status aktif. Nominal, formula, alokasi,
    /// pemetaan ke tarif, billing, maupun jurnal <b>bukan</b> bagian entity ini.
    /// </para>
    /// <para>
    /// Berbeda dari <c>AstUnitCostCenter</c> (pusat biaya unit di modul Aset): komponen di sini adalah
    /// unsur pembentuk biaya, bukan unit organisasi penanggung biaya.
    /// </para>
    /// <para>
    /// <see cref="UnitCostComponentCode"/> diterbitkan sistem lewat <c>NumberSeriesAllocator</c>
    /// (format <c>UC-RSMMC-00001</c>), tidak pernah dari klien, tidak pernah berubah, dan tidak pernah
    /// dipakai ulang. Kolom audit Create*/Update* diwarisi dari <see cref="IdentityModel"/>.
    /// </para>
    /// </remarks>
    [Table("MstUnitCostComponent", Schema = "public")]
    public class MstUnitCostComponent : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(50)]
        public string UnitCostComponentCode { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string UnitCostComponentName { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

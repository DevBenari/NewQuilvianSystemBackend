using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.HealthServices.MasterData.Models
{
    /// <summary>
    /// Parent mapping Tindakan/Pelayanan ke Unit Cost (menu "Master Unit Cost"). Satu tindakan/pelayanan memiliki
    /// satu Tarif UC; Tarif UC memiliki satu atau lebih komponen (<see cref="MstUnitCostComponent"/>, tabel child).
    /// </summary>
    /// <remarks>
    /// <para>
    /// <see cref="UnitCostTariffCode"/> ("Kode Tarif UC", format <c>UC-RSMMC-00001</c>) diterbitkan sistem lewat
    /// <c>NumberSeriesAllocator</c>, tidak pernah dari klien, tidak pernah berubah, dan tidak pernah dipakai ulang.
    /// </para>
    /// <para>
    /// <see cref="UnitCostAmount"/> ("Tarif Unit Cost") bukan isian: nilainya SELALU hasil kalkulasi backend, yaitu
    /// jumlah <see cref="MstUnitCostComponent.UnitCostComponentRate"/> seluruh komponen yang masih aktif. Komponen
    /// yang dinonaktifkan otomatis tidak ikut dijumlahkan, sehingga tarif berkurang sebesar tarif komponen itu.
    /// Kolom ini disimpan (bukan dihitung saat baca) supaya daftar dan pemakai lain membacanya murah, dan diperbarui
    /// dalam transaksi yang sama dengan setiap perubahan komponen.
    /// </para>
    /// <para>Kolom audit Create*/Update* ("Dibuat Oleh", "Tanggal Pembuatan", "Diubah Oleh", "Tanggal Update Terakhir") diwarisi dari <see cref="IdentityModel"/>.</para>
    /// </remarks>
    [Table("MstUnitCostTariff", Schema = "public")]
    public class MstUnitCostTariff : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, MaxLength(50)]
        public string UnitCostTariffCode { get; set; } = string.Empty;

        /// <summary>Tindakan/Pelayanan (<see cref="MstProcedure"/>) yang dipetakan. Satu Tarif UC per tindakan.</summary>
        public Guid ProcedureId { get; set; }

        /// <summary>Tarif Unit Cost = jumlah tarif komponen aktif. Dihitung backend; tidak diterima dari klien.</summary>
        [Column(TypeName = "numeric(18,2)")]
        public decimal UnitCostAmount { get; set; }

        public bool IsActive { get; set; } = true;

        public MstProcedure? Procedure { get; set; }

        public ICollection<MstUnitCostComponent> Components { get; set; } = new List<MstUnitCostComponent>();
    }
}

using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.CompetencyAndCredential.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models
{
    /// <summary>
    /// Tunjangan Jabatan dan Tunjangan Profesi (keputusan pemilik 16 Desember 2026): nominal tetap per jabatan atau per profesi dengan
    /// tanggal mulai berlaku. Mesin hitung membayarnya otomatis kepada pegawai yang pada periode itu memegang jabatan/profesi tersebut
    /// (lihat <c>PayrollAllowanceRateProjector</c>); tidak ada penetapan per pegawai yang disimpan.
    ///
    /// Tarif dengan tanggal mulai yang lebih baru menggantikan tarif lama untuk jabatan/profesi dan jenis tunjangan yang sama, sehingga
    /// tarif lama tidak perlu diakhiri dengan tangan.
    /// </summary>
    [Table("PrlAllowanceTargetRate", Schema = "public")]
    public class PrlAllowanceTargetRate : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid AllowanceTypeId { get; set; }

        /// <summary>Position atau Profession (<see cref="Constants.AllowanceRateTargetTypes"/>).</summary>
        [Required, MaxLength(20)]
        public string TargetType { get; set; } = string.Empty;

        public Guid? PositionId { get; set; }
        public Guid? ProfessionId { get; set; }

        /// <summary>Nominal sebulan penuh.</summary>
        public decimal Amount { get; set; }

        [Required, MaxLength(3)]
        public string CurrencyCode { get; set; } = "IDR";

        public DateTime EffectiveStartDate { get; set; }
        public DateTime? EffectiveEndDate { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        public bool IsActive { get; set; } = true;

        public MstAllowanceType? AllowanceType { get; set; }
        public MstPosition? Position { get; set; }
        public MstProfession? Profession { get; set; }
    }
}

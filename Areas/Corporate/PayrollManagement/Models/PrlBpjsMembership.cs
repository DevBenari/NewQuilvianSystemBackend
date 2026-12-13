using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models
{
    /// <summary>
    /// Kepesertaan BPJS satu orang pada satu program untuk satu masa (PAY-BE-FIX-044). Tidak ada baris = belum dicatat (bukan "tidak
    /// ikut"). Nominal khusus <c>null</c> = tidak ada nilai khusus; <c>0</c> = nol yang sah. Nomor kepesertaan dan nominal adalah data
    /// pribadi: tidak ditulis ke log.
    /// </summary>
    [Table("PrlBpjsMembership", Schema = "public")]
    public class PrlBpjsMembership : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid WorkforceProfileId { get; set; }

        /// <summary>KES, JKK, JKM, JHT, atau JP (PayrollBpjsPrograms).</summary>
        [Required, MaxLength(10)]
        public string ProgramCode { get; set; } = string.Empty;

        /// <summary>ENROLLED, NOT_PARTICIPATING, atau EXEMPT (PayrollBpjsParticipationStatuses).</summary>
        [Required, MaxLength(20)]
        public string ParticipationStatus { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? MembershipNumber { get; set; }

        public DateOnly EffectiveStartDate { get; set; }
        public DateOnly? EffectiveEndDate { get; set; }

        /// <summary>Upah terdaftar di BPJS; null = dasar upah dibentuk dari gaji pokok dan tunjangan tetap.</summary>
        public decimal? RegisteredWageAmount { get; set; }

        public decimal? EmployerAmountOverride { get; set; }
        public decimal? EmployeeAmountOverride { get; set; }

        [MaxLength(500)]
        public string? OverrideReason { get; set; }

        /// <summary>Wajib untuk tidak ikut, dikecualikan, dan pengakhiran kepesertaan.</summary>
        [MaxLength(500)]
        public string? StatusReason { get; set; }

        public MstWorkforceProfile? WorkforceProfile { get; set; }
    }
}

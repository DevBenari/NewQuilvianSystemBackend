using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models
{
    /// <summary>
    /// Sumber Dana untuk satu komponen penghasilan. Tepat satu dari <see cref="PayrollComponentId"/> (komponen master) atau
    /// <see cref="SystemComponentCode"/> (baris hasil mesin hitung yang tidak punya komponen master, misalnya gaji pokok dan lembur)
    /// yang diisi. Satu komponen paling banyak satu sumber dana.
    /// </summary>
    [Table("PrlComponentFundingSource", Schema = "public")]
    public class PrlComponentFundingSource : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid FundingSourceId { get; set; }

        public Guid? PayrollComponentId { get; set; }

        [MaxLength(50)]
        public string? SystemComponentCode { get; set; }

        public PrlFundingSource? FundingSource { get; set; }
        public MstPayrollComponent? PayrollComponent { get; set; }
    }
}

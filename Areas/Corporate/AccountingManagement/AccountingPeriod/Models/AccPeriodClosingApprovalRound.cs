using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models
{
    [Table("AccPeriodClosingApprovalRound", Schema = "public")]
    public class AccPeriodClosingApprovalRound : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid AccountingPeriodId { get; set; }

        public int RoundNumber { get; set; }

        public int RequiredApprovalLevels { get; set; }

        [Required]
        public Guid SubmittedBy { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public AccAccountingPeriod? AccountingPeriod { get; set; }
    }
}

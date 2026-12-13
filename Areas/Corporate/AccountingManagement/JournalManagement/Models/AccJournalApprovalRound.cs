using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.JournalType.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models
{
    [Table("AccJournalApprovalRound", Schema = "public")]
    public class AccJournalApprovalRound : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid JournalId { get; set; }

        public int RoundNumber { get; set; }

        [Required]
        public Guid JournalTypeId { get; set; }

        public decimal BasisAmount { get; set; }

        public decimal? RuleStartAmount { get; set; }

        public int RequiredApprovalLevels { get; set; }

        [Required]
        public Guid SubmittedBy { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

        public AccJournal? Journal { get; set; }

        public AccJournalType? JournalType { get; set; }
    }
}

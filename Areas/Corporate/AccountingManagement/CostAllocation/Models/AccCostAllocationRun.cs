using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models
{
    [Table("AccCostAllocationRun", Schema = "public")]
    public class AccCostAllocationRun : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LegalEntityId { get; set; }

        [Required]
        public Guid AccountingPeriodId { get; set; }

        [Required]
        public Guid JournalId { get; set; }

        public int RuleCount { get; set; }

        public decimal TotalAmount { get; set; }

        public MstLegalEntity? LegalEntity { get; set; }

        public AccAccountingPeriod? AccountingPeriod { get; set; }

        public AccJournal? Journal { get; set; }

        public ICollection<AccCostAllocationRunLine> Lines { get; set; } = new List<AccCostAllocationRunLine>();
    }
}

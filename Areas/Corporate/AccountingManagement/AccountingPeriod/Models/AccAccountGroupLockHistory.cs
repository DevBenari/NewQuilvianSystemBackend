using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Enums;
using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.MasterData.ChartOfAccount.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.AccountingPeriod.Models
{
    [Table("AccAccountGroupLockHistory", Schema = "public")]
    public class AccAccountGroupLockHistory : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid AccountGroupLockId { get; set; }

        [Required]
        public Guid LegalEntityId { get; set; }

        [Required]
        public Guid AccountingPeriodId { get; set; }

        [Required]
        public Guid AccountId { get; set; }

        public AccountGroupLockAction Action { get; set; }

        [Required]
        public Guid ActionBy { get; set; }

        public DateTime ActionAt { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string? Note { get; set; }

        public AccAccountGroupLock? AccountGroupLock { get; set; }

        public MstLegalEntity? LegalEntity { get; set; }

        public AccAccountingPeriod? AccountingPeriod { get; set; }

        public AccChartOfAccount? Account { get; set; }
    }
}

using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.JournalManagement.Models
{
    [Table("AccApprovalLevelSetting", Schema = "public")]
    public class AccApprovalLevelSetting : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LegalEntityId { get; set; }

        public ApprovalLevelProcess ApprovalProcess { get; set; }

        public int RequiredApprovalLevels { get; set; }

        public MstLegalEntity? LegalEntity { get; set; }
    }
}

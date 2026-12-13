using QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Enums;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuilvianSystemBackend.Areas.Corporate.AccountingManagement.CostAllocation.Models
{
    [Table("AccCostCenterClassification", Schema = "public")]
    public class AccCostCenterClassification : IdentityModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public Guid LegalEntityId { get; set; }

        [Required]
        public Guid CostCenterId { get; set; }

        public CostCenterClassification Classification { get; set; }

        public MstLegalEntity? LegalEntity { get; set; }

        public MstCostCenter? CostCenter { get; set; }
    }
}

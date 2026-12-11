using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.HumanResource.LifecycleManagement.DTOs
{
    public class OffboardingTemplateListResponse
    {
        public Guid Id { get; set; }
        public string TemplateCode { get; set; } = string.Empty;
        public string TemplateName { get; set; } = string.Empty;
        public string SeparationType { get; set; } = "General";
        public int Version { get; set; }
        public Guid? OrganizationUnitId { get; set; }
        public string? OrganizationUnitName { get; set; }
        public Guid? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public int TargetCompletionDays { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
        public int TaskCount { get; set; }
        public string? Description { get; set; }
        public DateTime CreateDateTime { get; set; }
    }

    public class OffboardingTemplateTaskResponse
    {
        public Guid Id { get; set; }
        public Guid OffboardingTemplateId { get; set; }
        public string TaskCode { get; set; } = string.Empty;
        public string TaskName { get; set; } = string.Empty;
        public string TaskCategory { get; set; } = "WorkUnitHandover";
        public string ResponsiblePartyType { get; set; } = "UnitHead";
        public int DueDayOffset { get; set; }
        public bool IsRequired { get; set; }
        public bool RequiresDocument { get; set; }
        public bool RequiresVerification { get; set; }
        public int SortOrder { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }

    public class OffboardingTemplateDetailResponse : OffboardingTemplateListResponse
    {
        public bool AutoCreateChecklist { get; set; }
        public bool RequiresExitInterview { get; set; }
        public bool RequiresAssetClearance { get; set; }
        public bool RequiresAccessRevocation { get; set; }
        public bool RequiresFinalPayrollClearance { get; set; }
        public DateTime? EffectiveStartDate { get; set; }
        public DateTime? EffectiveEndDate { get; set; }
        public List<OffboardingTemplateTaskResponse> Tasks { get; set; } = new();
    }

    public class CreateOffboardingTemplateRequest
    {
        [Required, MaxLength(50)]
        public string TemplateCode { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string TemplateName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string SeparationType { get; set; } = "General";

        public Guid? OrganizationUnitId { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? PositionId { get; set; }

        [Range(1, 365)]
        public int TargetCompletionDays { get; set; } = 14;

        public bool IsDefault { get; set; }

        [MaxLength(1500)]
        public string? Description { get; set; }

        public List<OffboardingTemplateTaskRequest>? Tasks { get; set; }
    }

    public class UpdateOffboardingTemplateRequest
    {
        [Required, MaxLength(200)]
        public string TemplateName { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string SeparationType { get; set; } = "General";

        public Guid? OrganizationUnitId { get; set; }
        public Guid? DepartmentId { get; set; }
        public Guid? PositionId { get; set; }

        [Range(1, 365)]
        public int TargetCompletionDays { get; set; } = 14;

        public bool IsDefault { get; set; }

        [MaxLength(1500)]
        public string? Description { get; set; }
    }

    public class ToggleOffboardingTemplateStatusRequest
    {
        public bool IsActive { get; set; }
    }

    public class OffboardingTemplateTaskRequest
    {
        [Required, MaxLength(50)]
        public string TaskCode { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string TaskName { get; set; } = string.Empty;

        [MaxLength(50)]
        public string TaskCategory { get; set; } = "WorkUnitHandover";

        [MaxLength(50)]
        public string ResponsiblePartyType { get; set; } = "UnitHead";

        [Range(-90, 30)]
        public int DueDayOffset { get; set; } = -2;

        public bool IsRequired { get; set; } = true;
        public bool RequiresDocument { get; set; }
        public bool RequiresVerification { get; set; } = true;
        public int SortOrder { get; set; } = 1;

        [MaxLength(1000)]
        public string? Description { get; set; }
    }
}

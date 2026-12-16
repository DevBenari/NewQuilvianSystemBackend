using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;

public sealed class PayrollFundingSourceQuery
{
    public string? Search { get; set; }
    public bool? IsActive { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

public sealed class SavePayrollFundingSourceRequest
{
    [Required, MaxLength(50)]
    public string FundingSourceCode { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string FundingSourceName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed class PayrollFundingSourceResponse
{
    public Guid Id { get; set; }
    public string FundingSourceCode { get; set; } = string.Empty;
    public string FundingSourceName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }

    /// <summary>Jumlah komponen penghasilan yang memakai sumber dana ini.</summary>
    public int ComponentCount { get; set; }
}

public sealed class PayrollFundingComponentQuery
{
    public string? Search { get; set; }

    /// <summary>True: hanya komponen yang belum punya sumber dana.</summary>
    public bool UnassignedOnly { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

/// <summary>Satu komponen penghasilan beserta sumber dananya. Tepat satu dari PayrollComponentId atau SystemComponentCode terisi.</summary>
public sealed class PayrollFundingComponentResponse
{
    public Guid? PayrollComponentId { get; set; }
    public string? SystemComponentCode { get; set; }
    public string ComponentCode { get; set; } = string.Empty;
    public string ComponentName { get; set; } = string.Empty;
    public Guid? FundingSourceId { get; set; }
    public string? FundingSourceName { get; set; }
}

/// <summary>Memasang (FundingSourceId terisi) atau melepas (kosong) sumber dana satu komponen.</summary>
public sealed class AssignPayrollFundingSourceRequest
{
    public Guid? PayrollComponentId { get; set; }

    [MaxLength(50)]
    public string? SystemComponentCode { get; set; }

    public Guid? FundingSourceId { get; set; }
}

public sealed class PayrollFundingSummaryResponse
{
    public Guid? PayrollPeriodId { get; set; }
    public string? PeriodCode { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal UnassignedAmount { get; set; }
    public List<PayrollFundingSummaryItemResponse> Items { get; set; } = new();
}

public sealed class PayrollFundingSummaryItemResponse
{
    public Guid? FundingSourceId { get; set; }
    public string FundingSourceName { get; set; } = string.Empty;
    public string ComponentName { get; set; } = string.Empty;
    public int EmployeeCount { get; set; }
    public decimal Amount { get; set; }
}

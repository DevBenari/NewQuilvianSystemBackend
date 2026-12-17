using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;

public sealed class PayrollAllowanceRateQuery
{
    /// <summary>Position atau Profession.</summary>
    [Required]
    public string TargetType { get; set; } = string.Empty;

    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

public sealed class SavePayrollAllowanceRateRequest
{
    [Required]
    public Guid AllowanceTypeId { get; set; }

    [Required, MaxLength(20)]
    public string TargetType { get; set; } = string.Empty;

    /// <summary>Id jabatan (TargetType Position) atau profesi (TargetType Profession).</summary>
    [Required]
    public Guid TargetId { get; set; }

    /// <summary>Nominal sebulan penuh.</summary>
    public decimal Amount { get; set; }

    [Required]
    public DateTime EffectiveStartDate { get; set; }

    public DateTime? EffectiveEndDate { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed class PayrollAllowanceRateResponse
{
    public Guid Id { get; set; }
    public Guid AllowanceTypeId { get; set; }
    public string AllowanceTypeName { get; set; } = string.Empty;
    public string TargetType { get; set; } = string.Empty;
    public Guid TargetId { get; set; }
    public string TargetName { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
    public string CurrencyCode { get; set; } = "IDR";
    public DateTime EffectiveStartDate { get; set; }
    public DateTime? EffectiveEndDate { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; }

    /// <summary>Active, Scheduled, Replaced, Ended, atau Inactive; diturunkan dari tanggal dan tarif penggantinya.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Sudah menjadi komponen payroll run: hanya tanggal akhir, catatan, dan status aktif yang boleh diubah.</summary>
    public bool UsedInPayroll { get; set; }
}

public sealed class PayrollAllowanceRateOptionResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    /// <summary>Hanya dipakai pilihan Jenis Tunjangan: false berarti tampil di daftar tetapi tidak dapat dipilih.</summary>
    public bool IsSelectable { get; set; } = true;

    public string? UnselectableReason { get; set; }

    /// <summary>Kategori jenis tunjangan; hanya terisi pada pilihan Jenis Tunjangan.</summary>
    public string? Category { get; set; }

    /// <summary>Batas maksimum jenis tunjangan; hanya terisi bagi pemanggil ber-ViewAmount.</summary>
    public decimal? MaximumAmount { get; set; }
}

public sealed class PayrollAllowanceRateRecipientQuery
{
    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

/// <summary>Pegawai yang memegang jabatan/profesi tarif pada tanggal acuan, beserta apakah tarifnya benar-benar akan dibayar.</summary>
public sealed class PayrollAllowanceRateRecipientResponse
{
    public Guid WorkforceProfileId { get; set; }
    public string? EmployeeNumber { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public bool WillBePaid { get; set; }
    public string? ExclusionReason { get; set; }
}

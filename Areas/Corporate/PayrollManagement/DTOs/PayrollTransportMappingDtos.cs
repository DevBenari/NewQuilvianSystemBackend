using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;

/// <summary>Daftar Mapping Tunjangan Transportasi (Kebijakan Tunjangan umum berjenis Transportasi beserta tarif per Grade Gaji).</summary>
public sealed class PayrollTransportMappingQuery
{
    public string? Search { get; set; }

    /// <summary>Grade Gaji yang memiliki tarif pada mapping.</summary>
    public Guid? SalaryGradeId { get; set; }

    public bool? IsActive { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

public sealed class SavePayrollTransportMappingRequest
{
    /// <summary>Jenis tunjangan berkategori Transportasi.</summary>
    [Required]
    public Guid AllowanceTypeId { get; set; }

    [Required, MaxLength(150)]
    public string PolicyName { get; set; } = string.Empty;

    /// <summary>Cakupan opsional; kosong = semua.</summary>
    public Guid? LegalEntityId { get; set; }

    public Guid? HospitalSiteId { get; set; }

    [Required]
    public DateTime EffectiveStartDate { get; set; }

    public DateTime? EffectiveEndDate { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Seluruh tarif per Grade Gaji pada mapping ini. Tarif yang sudah dipakai penetapan pegawai harus disertakan dengan Id yang sama
    /// dan hanya boleh berubah tanggal akhir dan status aktifnya; tarif baru dikirim tanpa Id.
    /// </summary>
    public List<SavePayrollTransportMappingRateRequest> Rates { get; set; } = new();
}

public sealed class SavePayrollTransportMappingRateRequest
{
    public Guid? Id { get; set; }

    [Required]
    public Guid SalaryGradeId { get; set; }

    /// <summary>Nominal tetap sebulan penuh.</summary>
    public decimal Amount { get; set; }

    public decimal? MaximumAmount { get; set; }

    [Required]
    public DateTime EffectiveStartDate { get; set; }

    public DateTime? EffectiveEndDate { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed class UpdatePayrollTransportMappingStatusRequest
{
    public bool IsActive { get; set; }
}

public sealed class PayrollTransportMappingRateResponse
{
    public Guid Id { get; set; }
    public Guid SalaryGradeId { get; set; }
    public string SalaryGradeName { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
    public decimal? MaximumAmount { get; set; }
    public DateTime EffectiveStartDate { get; set; }
    public DateTime? EffectiveEndDate { get; set; }
    public bool IsActive { get; set; }

    /// <summary>Sudah dirujuk penetapan pegawai: nominal dan tanggal mulainya terkunci; perubahan nominal dibuat sebagai tarif baru.</summary>
    public bool UsedByAssignments { get; set; }
}

public sealed class PayrollTransportMappingResponse
{
    public Guid Id { get; set; }
    public string PolicyCode { get; set; } = string.Empty;
    public string PolicyName { get; set; } = string.Empty;
    public Guid AllowanceTypeId { get; set; }
    public string AllowanceTypeName { get; set; } = string.Empty;

    /// <summary>Selalu FixedAmount: hanya nominal tetap bulanan yang dibayar mesin hitung lewat jalur kebijakan umum.</summary>
    public string CalculationMethod { get; set; } = string.Empty;

    public string CurrencyCode { get; set; } = "IDR";
    public Guid? LegalEntityId { get; set; }
    public string? LegalEntityName { get; set; }
    public Guid? HospitalSiteId { get; set; }
    public string? HospitalSiteName { get; set; }
    public string? PayrollComponentName { get; set; }
    public DateTime EffectiveStartDate { get; set; }
    public DateTime? EffectiveEndDate { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }

    /// <summary>Active, Scheduled, Ended, atau Inactive; diturunkan dari status dan tanggal.</summary>
    public string Status { get; set; } = string.Empty;

    public decimal? MaximumAmount { get; set; }
    public int RateCount { get; set; }

    /// <summary>Nominal terendah dan tertinggi dari tarif aktif; null bagi pemanggil tanpa ViewAmount.</summary>
    public decimal? MinAmount { get; set; }

    public decimal? MaxAmount { get; set; }
    public int AssignmentCount { get; set; }
    public List<PayrollTransportMappingRateResponse> Rates { get; set; } = new();
}

public sealed class PayrollTransportMappingTypeOptionResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsSelectable { get; set; } = true;
    public string? UnselectableReason { get; set; }
    public decimal? MaximumAmount { get; set; }
}

public sealed class PayrollTransportMappingOptionResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}

public sealed class PayrollTransportMappingOptionsResponse
{
    public List<PayrollTransportMappingTypeOptionResponse> Types { get; set; } = new();
    public List<PayrollTransportMappingOptionResponse> SalaryGrades { get; set; } = new();
    public List<PayrollTransportMappingOptionResponse> LegalEntities { get; set; } = new();
    public List<PayrollTransportMappingOptionResponse> HospitalSites { get; set; } = new();
}

public sealed class PayrollTransportMappingAssignmentQuery
{
    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

/// <summary>Penetapan pegawai yang memakai mapping (hak tunjangan), terpisah dari tarif.</summary>
public sealed class PayrollTransportMappingAssignmentResponse
{
    public Guid Id { get; set; }
    public Guid WorkforceProfileId { get; set; }
    public string? EmployeeNumber { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string? SalaryGradeName { get; set; }
    public string AllowanceStatus { get; set; } = string.Empty;
    public decimal? Amount { get; set; }
    public DateTime EffectiveStartDate { get; set; }
    public DateTime? EffectiveEndDate { get; set; }
}

/// <summary>
/// Kebijakan Transportasi lama (PrlTransportAllowancePolicy), hanya untuk dibaca. Menjelaskan apakah dibayar mesin hitung dan apakah
/// masih dapat dipakai penetapan baru; tidak pernah menjadi mapping aktif baru.
/// </summary>
public sealed class PayrollTransportLegacyPolicyResponse
{
    public Guid Id { get; set; }
    public string PolicyCode { get; set; } = string.Empty;
    public string PolicyName { get; set; } = string.Empty;
    public string CalculationMethod { get; set; } = string.Empty;
    public string? SalaryGradeName { get; set; }
    public string? SalaryStructureName { get; set; }
    public decimal? FixedMonthlyAmount { get; set; }
    public decimal? PerAttendanceAmount { get; set; }
    public decimal? DailyLimitAmount { get; set; }
    public decimal? MonthlyLimitAmount { get; set; }
    public DateTime? EffectiveStartDate { get; set; }
    public DateTime? EffectiveEndDate { get; set; }
    public bool IsActive { get; set; }
    public int AssignmentCount { get; set; }

    /// <summary>PaidByEngine (FixedMonthly ikut payroll) atau NotPaidByEngine (metode lain: tidak dihitung mesin hitung).</summary>
    public string PayrollSupport { get; set; } = string.Empty;

    /// <summary>Sudah ada Kebijakan umum hasil pemindahan (kode MIG-) untuk kebijakan ini.</summary>
    public bool MigratedToMapping { get; set; }

    /// <summary>Penjelasan satu kalimat bagi petugas tentang status dan langkah yang masih diperlukan.</summary>
    public string Guidance { get; set; } = string.Empty;
}

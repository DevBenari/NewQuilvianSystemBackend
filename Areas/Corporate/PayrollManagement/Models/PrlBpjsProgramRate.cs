using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuilvianSystemBackend.Models;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;

/// <summary>
/// Tarif iuran satu program BPJS pada satu masa berlaku (PAY-BE-FIX-043). Satu baris per program per versi karena tiap program berubah
/// sendiri (batas upah JP berubah tiap tahun, tarif lain tidak). Nilai 0 adalah nol yang sah; "belum diisi" berarti tidak ada baris yang
/// berlaku. Versi yang sudah dipakai payroll run terkunci: perubahan dibuat sebagai versi baru.
/// </summary>
/// <remarks>Nama sengaja berbeda dari tabel lama PrlBpjsPolicy yang masih ada di database tanpa entity.</remarks>
[Table("PrlBpjsProgramRate", Schema = "public")]
public class PrlBpjsProgramRate : IdentityModel
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>KES | JKK | JKM | JHT | JP.</summary>
    [Required, MaxLength(10)]
    public string ProgramCode { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string PolicyVersion { get; set; } = string.Empty;

    public decimal EmployerRatePercent { get; set; }
    public decimal EmployeeRatePercent { get; set; }

    /// <summary>Batas bawah dasar upah; null = tidak ada.</summary>
    public decimal? WageFloorAmount { get; set; }

    /// <summary>Batas atas dasar upah; null = tidak ada.</summary>
    public decimal? WageCapAmount { get; set; }

    /// <summary>Tingkat risiko 1..5; hanya untuk JKK.</summary>
    public short? JkkRiskLevel { get; set; }

    [Required, MaxLength(1000)]
    public string LegalBasis { get; set; } = string.Empty;

    public DateOnly EffectiveStartDate { get; set; }
    public DateOnly? EffectiveEndDate { get; set; }

    public DateTime? RetiredAt { get; set; }
    public Guid? RetiredByUserId { get; set; }

    [MaxLength(500)]
    public string? StatusReason { get; set; }
}

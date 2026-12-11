using System.ComponentModel.DataAnnotations;
using QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.Common.DTOs;

namespace QuilvianSystemBackend.Areas.Corporate.ProcurementManagement.MasterData.DTOs;

// =====================================================================================
// BE-PBJ-KP-002 — DTO master aturan SPK/Kontrak (PBJ-KP-API 1.0 §Procurement Contract Type Rule; kamus data
// kontrak-pelaksanaan bagian 2). Permintaan ubah status memakai UpdateProcurementMasterStatusRequest; respons hapus memakai
// ProcurementMasterDeleteResponse (keduanya di ProcurementMasterDataDtos.cs).
// =====================================================================================

public sealed class ProcurementContractTypeRuleQuery
{
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    [MaxLength(20)] public string? CustomPeriod { get; set; }
    public string? Search { get; set; }
    public bool? IsActive { get; set; }

    /// <summary>Saring aturan contoh dari seeder. Contoh: <c>true</c> → aturan yang wajib diganti aturan SOP (PBJ-OQ-042).</summary>
    public bool? IsSample { get; set; }

    /// <summary><c>SPK</c> atau <c>CONTRACT</c>.</summary>
    [MaxLength(20)] public string? ContractType { get; set; }

    /// <summary>Saring aturan satu metode. Aturan umum (tanpa metode) tidak ikut kecuali <see cref="IncludeGeneral"/>.</summary>
    public Guid? MethodId { get; set; }

    /// <summary>Dengan <see cref="MethodId"/>: ikut tampilkan aturan umum yang berlaku untuk semua metode.</summary>
    public bool IncludeGeneral { get; set; }

    /// <summary><c>value</c> (bawaan: batas bawah nilai, tanpa batas bawah lebih dulu), <c>code</c>, <c>name</c>, <c>contractType</c>, <c>isActive</c>.</summary>
    public string SortBy { get; set; } = "value";

    public string SortDirection { get; set; } = "asc";
    [Range(1, int.MaxValue)] public int PageNumber { get; set; } = 1;
    [Range(1, 100)] public int PageSize { get; set; } = 25;
}

/// <summary>
/// Isi form aturan SPK/Kontrak. Aturan berlaku bila <c>MinContractValue &lt; nilai ≤ MaxContractValue</c>; batas kosong = tanpa
/// batas di sisi itu. Contoh aturan SOP: semua metode, nilai sampai Rp 100.000.000 → SPK.
/// </summary>
public sealed class UpsertProcurementContractTypeRuleRequest
{
    /// <summary>Huruf besar, angka, garis bawah; unik di antara data yang belum dihapus. Contoh: <c>SPK_SAMPAI_100JT</c>.</summary>
    [Required, MaxLength(30)] public string Code { get; set; } = string.Empty;

    [Required, MaxLength(150)] public string Name { get; set; } = string.Empty;

    /// <summary><c>SPK</c> atau <c>CONTRACT</c>.</summary>
    [Required, MaxLength(20)] public string ContractType { get; set; } = string.Empty;

    /// <summary>Metode pengadaan yang dicakup; kosong = semua metode.</summary>
    public Guid? MethodId { get; set; }

    /// <summary>Batas bawah nilai kontrak (eksklusif), termasuk PPN; ≥ 0. Kosong = tanpa batas bawah.</summary>
    public decimal? MinContractValue { get; set; }

    /// <summary>Batas atas nilai kontrak (inklusif), termasuk PPN; &gt; 0. Kosong = tanpa batas atas.</summary>
    public decimal? MaxContractValue { get; set; }

    [MaxLength(500)] public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class ProcurementContractTypeRuleResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ContractType { get; set; } = string.Empty;
    public string ContractTypeLabel { get; set; } = string.Empty;

    /// <summary>Kosong = aturan umum untuk semua metode.</summary>
    public Guid? MethodId { get; set; }
    public string? MethodCode { get; set; }
    public string? MethodName { get; set; }

    public decimal? MinContractValue { get; set; }
    public decimal? MaxContractValue { get; set; }

    /// <summary><c>true</c> = nilai contoh dari seeder, bukan SOP. Tidak dapat diubah lewat API.</summary>
    public bool IsSample { get; set; }

    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateDateTime { get; set; }
    public Guid CreateBy { get; set; }
    public DateTime? UpdateDateTime { get; set; }
    public Guid UpdateBy { get; set; }
}

public sealed class ProcurementContractTypeRuleOptionResponse
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ContractType { get; set; } = string.Empty;
    public Guid? MethodId { get; set; }
    public string? MethodName { get; set; }
    public decimal? MinContractValue { get; set; }
    public decimal? MaxContractValue { get; set; }
    public bool IsSample { get; set; }
    public bool IsActive { get; set; }
}

public sealed class ProcurementContractTypeRuleSummaryResponse
{
    public int Total { get; set; }
    public int Active { get; set; }
    public int Inactive { get; set; }

    /// <summary>Aturan contoh yang masih aktif; seharusnya 0 sebelum produksi (PBJ-OQ-042).</summary>
    public int ActiveSample { get; set; }

    public int ActiveSpk { get; set; }
    public int ActiveContract { get; set; }
}

public sealed class ProcurementContractTypeRuleDefaultFilterResponse
{
    public bool? IsActive { get; set; }
    public bool? IsSample { get; set; }
    public string? ContractType { get; set; }
    public Guid? MethodId { get; set; }
    public string? Search { get; set; }
    public string SortBy { get; set; } = "value";
    public string SortDirection { get; set; } = "asc";
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

/// <summary>Satu metode pengadaan pada metadata saringan dan form aturan (cukup id, kode, nama).</summary>
public sealed class ProcurementContractTypeRuleMethodOption
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public sealed class ProcurementContractTypeRuleFilterMetadataResponse
{
    public List<ProcurementPeriodOptionResponse> CustomPeriods { get; set; } = ProcurementPeriodOptionResponse.Defaults();
    public ProcurementContractTypeRuleDefaultFilterResponse DefaultFilter { get; set; } = new();

    /// <summary><c>SPK</c> "SPK" dan <c>CONTRACT</c> "Kontrak".</summary>
    public List<ProcurementSourcingValueOptionResponse> ContractTypeOptions { get; set; } = new();

    /// <summary>
    /// Metode yang belum dihapus, untuk saringan dan isian form, supaya admin aturan tidak perlu izin baca master metode.
    /// </summary>
    public List<ProcurementContractTypeRuleMethodOption> MethodOptions { get; set; } = new();

    public List<ProcurementSortOptionResponse> SortOptions { get; set; } = new();
    public List<string> SortDirections { get; set; } = ["asc", "desc"];
    public List<int> PageSizeOptions { get; set; } = [10, 25, 50, 100];
    public string ResetButtonLabel { get; set; } = "Atur ulang";
}

/// <summary>
/// Hasil resolusi aturan untuk satu paket (dipakai service kontrak, bukan endpoint). Contoh: metode Penunjukan Langsung, nilai
/// Rp 41.250.000, tanpa aturan khusus metode → <c>SPK_CONTOH</c>, jenis <c>SPK</c>.
/// </summary>
public sealed class ProcurementContractTypeRuleMatch
{
    public Guid RuleId { get; set; }
    public string RuleCode { get; set; } = string.Empty;
    public string RuleName { get; set; } = string.Empty;
    public string ContractType { get; set; } = string.Empty;

    /// <summary><c>true</c> bila aturan khusus metode paket; <c>false</c> bila aturan umum.</summary>
    public bool IsMethodSpecific { get; set; }
}

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;

// Petunjuk dan pengaturan cakupan penjamin untuk biaya ambulans.
//
// Petunjuk (AmbulanceCoverageHintResponse) bersifat INFORMASI, bukan penjaminan dan bukan hasil perhitungan Billing. Ia
// hanya membaca data yang sudah ada (kartu asuransi pasien, kontrak harga MstInsuranceTariff, aturan tanggungan
// MstInsuranceCoverageRule, dan pengaturan kategori AMBULANCE) dengan predikat yang sama dengan mesin yang menagih. Nilai
// tanggungan final tetap dihitung Billing pada invoice; penanggung final ditetapkan saat pendaftaran.

/// <summary>Kode status petunjuk cakupan ambulans. Kode program, tidak diterjemahkan.</summary>
public static class BillingAmbulanceCoverageCodes
{
    // Status petunjuk keseluruhan.
    public const string HintLikelyCovered = "LIKELY_COVERED";
    public const string HintNeedsReview = "NEEDS_REVIEW";
    public const string HintNotLikelyCovered = "NOT_LIKELY_COVERED";
    public const string HintNoInsurance = "NO_INSURANCE";
    public const string HintCoverageNotEnabled = "COVERAGE_NOT_ENABLED";
    public const string HintNotEvaluated = "NOT_EVALUATED";

    // Status per kartu asuransi.
    public const string PolicyLikelyCovered = "LIKELY_COVERED";
    public const string PolicyRuleNotFound = "RULE_NOT_FOUND";
    public const string PolicyRuleNotCovered = "RULE_NOT_COVERED";
    public const string PolicyContractMissing = "CONTRACT_MISSING";
    public const string PolicyContractAmbiguous = "CONTRACT_AMBIGUOUS";
    public const string PolicyNotUsable = "POLICY_NOT_USABLE";
    public const string PolicyLimitExhausted = "LIMIT_EXHAUSTED";

    // Kesiapan penjamin pada pengaturan.
    public const string ReadinessReady = "READY";
    public const string ReadinessPartial = "PARTIAL";
    public const string ReadinessNotReady = "NOT_READY";

    public const string Disclaimer =
        "Petunjuk ini dibaca dari kartu asuransi pasien, kontrak harga, dan aturan tanggungan yang tercatat saat ini. " +
        "Bukan jaminan: penanggung final ditetapkan saat pendaftaran dan nilai tanggungan dihitung Billing pada invoice.";
}

/// <summary>Satu kartu asuransi pasien (atau penanggung kunjungan) beserta kemungkinan tanggungan biaya ambulans.</summary>
public sealed class AmbulanceCoveragePolicyHint
{
    public Guid? PatientInsuranceId { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public string? PlanName { get; set; }

    /// <summary>LIKELY_COVERED | RULE_NOT_FOUND | RULE_NOT_COVERED | CONTRACT_MISSING | CONTRACT_AMBIGUOUS | POLICY_NOT_USABLE | LIMIT_EXHAUSTED.</summary>
    public string Status { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    /// <summary>Persentase tanggungan menurut aturan yang cocok; terisi hanya bila LIKELY_COVERED.</summary>
    public decimal? CoveragePercent { get; set; }

    /// <summary>Estimasi harga satuan menurut kontrak; terisi hanya bila kontrak yang sah ditemukan.</summary>
    public decimal? EstimatedUnitPrice { get; set; }

    public string? ContractCode { get; set; }
    public bool IsNeedApproval { get; set; }
    public bool IsNeedGuaranteeLetter { get; set; }

    /// <summary>True bila hanya aturan/kontrak khusus kelas pelayanan yang ada dan kelas belum diketahui (belum ada kunjungan).</summary>
    public bool IsClassDependent { get; set; }
}

public sealed class AmbulanceCoverageHintResponse
{
    /// <summary>LIKELY_COVERED | NEEDS_REVIEW | NOT_LIKELY_COVERED | NO_INSURANCE | COVERAGE_NOT_ENABLED | NOT_EVALUATED.</summary>
    public string Status { get; set; } = BillingAmbulanceCoverageCodes.HintNotEvaluated;

    public string Message { get; set; } = string.Empty;

    /// <summary>Pengaturan kategori AMBULANCE: apakah biaya ambulans boleh dinilai penjamin (IsCoveredByInsuranceDefault).</summary>
    public bool CategoryCoverageEnabled { get; set; }

    /// <summary>Tanggal pelayanan operasional yang dipakai menilai kontrak dan aturan.</summary>
    public DateTime ServiceDate { get; set; }

    /// <summary>"PATIENT" (kartu asuransi pasien, sebelum ada kunjungan) atau "ENCOUNTER" (penanggung kunjungan).</summary>
    public string Basis { get; set; } = "PATIENT";

    public IReadOnlyList<AmbulanceCoveragePolicyHint> Policies { get; set; } = [];

    public string Disclaimer { get; set; } = BillingAmbulanceCoverageCodes.Disclaimer;
}

public sealed class UpdateAmbulanceCoverageSettingRequest
{
    /// <summary>True = biaya ambulans boleh dinilai penjamin (kategori AMBULANCE dapat ditanggung).</summary>
    public bool IsCoverableByInsurance { get; set; }
}

public sealed class AmbulanceCoverageReadinessItem
{
    public Guid InsuranceProviderId { get; set; }
    public string InsuranceProviderName { get; set; } = string.Empty;

    /// <summary>Jumlah tarif ambulans yang punya kontrak harga aktif hari ini pada penjamin ini.</summary>
    public int ContractedTariffCount { get; set; }

    /// <summary>Jumlah tarif ambulans yang tercakup aturan tanggungan aktif (bukan NotCovered) pada penjamin ini.</summary>
    public int CoveredTariffCount { get; set; }

    /// <summary>READY | PARTIAL | NOT_READY. Ringkasan lintas paket manfaat; paket tertentu dapat berbeda.</summary>
    public string Readiness { get; set; } = BillingAmbulanceCoverageCodes.ReadinessNotReady;
}

public sealed class AmbulanceCoverageSettingResponse
{
    public string TariffCategoryCode { get; set; } = string.Empty;
    public string TariffCategoryName { get; set; } = string.Empty;
    public bool CategoryExists { get; set; }
    public bool CategoryIsActive { get; set; }

    /// <summary>Nilai saat ini dari MstTariffCategory.IsCoveredByInsuranceDefault kategori AMBULANCE.</summary>
    public bool IsCoverableByInsurance { get; set; }

    public DateTime? UpdatedAt { get; set; }

    /// <summary>Jumlah tarif ambulans yang dapat dipakai hari ini (aktif, berharga, berlaku).</summary>
    public int UsableTariffCount { get; set; }

    public int ReadyProviderCount { get; set; }
    public int PartialProviderCount { get; set; }
    public int NotReadyProviderCount { get; set; }

    public IReadOnlyList<AmbulanceCoverageReadinessItem> Providers { get; set; } = [];
}

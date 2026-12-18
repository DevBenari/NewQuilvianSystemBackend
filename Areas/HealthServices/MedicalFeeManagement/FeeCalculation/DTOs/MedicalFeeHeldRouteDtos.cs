using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs
{
    /// <summary>
    /// Kesiapan penerima jasa berstatus Ditahan (HR-FE-01, DEC-17): penyebab, pemilik tindakan, hasil penilaian ulang dari data HR
    /// terkini, dan aksi yang diizinkan. Tanpa NIP, nomor identitas, atau identitas pajak (HR-FE-02).
    /// </summary>
    public class HeldRouteListQuery
    {
        public Guid? PeriodId { get; set; }

        /// <summary>Salah satu <see cref="MdfRouteCauses"/>; kosong = semua.</summary>
        public string? Cause { get; set; }

        public string? Search { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 25;
    }

    public static class HeldRouteActions
    {
        /// <summary>Penilaian ulang menghasilkan PAYROLL: aman dipindahkan lewat "Nilai Ulang".</summary>
        public const string ReassessToPayroll = "REASSESS_TO_PAYROLL";

        /// <summary>Penilaian ulang menghasilkan FINANCE_AP: tidak otomatis; perlu keputusan manual.</summary>
        public const string DecideFinanceAp = "DECIDE_FINANCE_AP";

        public const string FixHrData = "FIX_HR_DATA";
        public const string FixPayrollProfile = "FIX_PAYROLL_PROFILE";
        public const string OwnerDecision = "OWNER_DECISION";

        /// <summary>Sudah ada penyerahan Finance atau klaim Payroll: jalur tidak boleh diubah dari sini.</summary>
        public const string Blocked = "BLOCKED";
    }

    public class HeldRouteItemResponse
    {
        public Guid ServiceFeeId { get; set; }
        public string FeeNumber { get; set; } = string.Empty;
        public Guid PeriodId { get; set; }
        public string PeriodCode { get; set; } = string.Empty;
        public DateOnly PeriodEnd { get; set; }
        public string FeeStatus { get; set; } = string.Empty;
        public string PayeeType { get; set; } = string.Empty;
        public Guid PayeeReferenceId { get; set; }
        public string PayeeName { get; set; } = string.Empty;
        public decimal FinalAmount { get; set; }
        public Guid RowVersion { get; set; }

        // Yang tersimpan saat jalur ditentukan
        public string? StoredCause { get; set; }
        public string? StoredReason { get; set; }
        public string? StoredCategory { get; set; }
        public string StoredCategoryLabel { get; set; } = string.Empty;
        public DateTime? DeterminedAt { get; set; }
        public string Owner { get; set; } = string.Empty;

        // Penilaian ulang dari data HR/Payroll terkini (tidak disimpan)
        public string CurrentRoute { get; set; } = string.Empty;
        public string CurrentCause { get; set; } = string.Empty;
        public string CurrentReason { get; set; } = string.Empty;
        public string? CurrentCategory { get; set; }
        public string CurrentCategoryLabel { get; set; } = string.Empty;
        public string CurrentOwner { get; set; } = string.Empty;

        /// <summary>Data HR/Payroll sudah berubah sejak jalur ditentukan.</summary>
        public bool HasChangedSinceDetermined { get; set; }

        // Referensi HR (nama master, bukan identitas pribadi)
        public Guid? WorkforceProfileId { get; set; }
        public string? EmploymentStatusName { get; set; }
        public string? EmploymentTypeName { get; set; }

        public string SuggestedAction { get; set; } = HeldRouteActions.OwnerDecision;
        public bool IsBlocked { get; set; }
        public string? BlockedReason { get; set; }
        public bool CanReassess { get; set; }
        public bool CanDecideFinanceAp { get; set; }
    }

    public class HeldRouteReassessRequest
    {
        /// <summary>Kosong = semua hasil jasa Ditahan (dibatasi 500 per permintaan).</summary>
        public List<Guid>? ServiceFeeIds { get; set; }

        [Required(ErrorMessage = "dryRun wajib diisi.")]
        public bool? DryRun { get; set; }
    }

    public static class HeldRouteReassessOutcomes
    {
        public const string MovedToPayroll = "MOVED_TO_PAYROLL";
        public const string Refreshed = "REFRESHED";
        public const string Unchanged = "UNCHANGED";
        public const string SuggestFinanceAp = "SUGGEST_FINANCE_AP";
        public const string Skipped = "SKIPPED";
    }

    public class HeldRouteReassessItemResponse
    {
        public Guid ServiceFeeId { get; set; }
        public string FeeNumber { get; set; } = string.Empty;
        public string Outcome { get; set; } = HeldRouteReassessOutcomes.Unchanged;
        public string Cause { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

    public class HeldRouteReassessResponse
    {
        public bool DryRun { get; set; }
        public int EvaluatedCount { get; set; }
        public int MovedToPayrollCount { get; set; }
        public int RefreshedCount { get; set; }
        public int UnchangedCount { get; set; }
        public int SuggestFinanceApCount { get; set; }
        public int SkippedCount { get; set; }
        public List<HeldRouteReassessItemResponse> Items { get; set; } = new();
    }

    public class HeldRouteDecisionRequest
    {
        /// <summary>Saat ini hanya FINANCE_AP: HELD menuju Payroll ditangani penilaian ulang, bukan keputusan manual.</summary>
        [Required(ErrorMessage = "Jalur wajib diisi.")]
        public string Route { get; set; } = string.Empty;

        [Required(ErrorMessage = "Alasan keputusan wajib diisi.")]
        [StringLength(250, MinimumLength = 10, ErrorMessage = "Alasan keputusan harus 10-250 karakter.")]
        public string Reason { get; set; } = string.Empty;

        public Guid? ExpectedRowVersion { get; set; }
    }

    public class HeldRouteDecisionResponse
    {
        public Guid ServiceFeeId { get; set; }
        public string FeeNumber { get; set; } = string.Empty;
        public string Route { get; set; } = string.Empty;
        public string Cause { get; set; } = string.Empty;
        public string FeeStatus { get; set; } = string.Empty;
        public Guid HandoffId { get; set; }
    }
}

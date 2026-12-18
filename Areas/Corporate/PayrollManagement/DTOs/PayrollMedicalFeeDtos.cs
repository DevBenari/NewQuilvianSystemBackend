using QuilvianSystemBackend.Responses;
using System.ComponentModel.DataAnnotations;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;

public sealed class PayrollMedicalFeeQuery
{
    /// <summary>Kode periode Medical Fee, mis. 2026-10.</summary>
    public string? PeriodCode { get; set; }

    /// <summary>Salah satu <see cref="PayrollMedicalFeePathStates"/>.</summary>
    public string? PathState { get; set; }
    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 25;
}

/// <summary>Posisi satu hak jasa medis terhadap dua jalur bayar. Tepat satu jalur aktif per sumber; tidak pernah dua.</summary>
public static class PayrollMedicalFeePathStates
{
    /// <summary>Sudah diklaim jalur PAYROLL (masuk penghasilan variabel slip).</summary>
    public const string PayrollClaimed = "PAYROLL_PATH_CLAIMED";

    /// <summary>Sudah diserahkan ke Finance AP (Created/Acknowledged): jalur FINANCE_AP, atau penyerahan lama yang belum ditarik.</summary>
    public const string ApActive = "AP_PATH_ACTIVE";

    /// <summary>Penyerahan ke Finance AP ditolak (Failed). Pemindahan jalur butuh keputusan pemilik Medical Fee/Finance.</summary>
    public const string ApFailed = "AP_PATH_FAILED";

    /// <summary>Belum punya catatan AP maupun klaim, dan penerimanya penerima payroll: dapat diklaim bila kebijakan jalur PAYROLL aktif.</summary>
    public const string NoPathYet = "NO_PATH_YET";

    /// <summary>
    /// Hasil jasa belum memiliki jalur bayar dari Medical Fee dan tidak punya penyerahan aktif (data sebelum pemilahan jalur):
    /// tidak diambil Payroll.
    /// </summary>
    public const string NotPayrollPayee = "NO_PATH_NOT_PAYROLL_PAYEE";

    /// <summary>
    /// Jalur PAYROLL atau Ditahan (HELD), tetapi penerima belum punya profil payroll aktif. Jasa menunggu dan terambil otomatis begitu
    /// profil payroll aktif dan run dihitung (PAY-DES-002).
    /// </summary>
    public const string HeldNoPayrollProfile = "HELD_NO_PAYROLL_PROFILE";

    /// <summary>Medical Fee menetapkan jalur FINANCE_AP (penerima bukan pegawai) dan belum ada penyerahan aktif: Payroll tidak mengambilnya.</summary>
    public const string FinanceApRoute = "FINANCE_AP_ROUTE";

    /// <summary>
    /// Fase 7 (PAY-BE-03): jalur HELD dengan penyebab di luar Payroll (identitas, kategori, kontrak, keputusan pemilik). Payroll tidak
    /// mengambilnya otomatis sekalipun penerimanya ada di run; HeldCause/HeldOwner menunjuk siapa yang menyelesaikan.
    /// </summary>
    public const string HeldOwnerAction = "HELD_OWNER_ACTION";
}

/// <summary>
/// Tahap pelacakan satu hasil jasa di sisi Payroll (PAY-BE-08), diturunkan dari data BE: klaim, status run, instruksi bayar. Bukan
/// status yang dikarang FE. Null untuk hasil jasa yang bukan urusan Payroll (jalur Finance AP).
/// </summary>
public static class PayrollMedicalFeeTrackingStages
{
    /// <summary>Belum layak diklaim: ditahan, penerima belum punya profil payroll aktif, atau jalur belum ditetapkan.</summary>
    public const string NotEligible = "NOT_ELIGIBLE";

    /// <summary>Siap diklaim: jalur PAYROLL, penerima punya profil payroll aktif, belum ada klaim.</summary>
    public const string ReadyToClaim = "READY_TO_CLAIM";

    /// <summary>Sudah diklaim ke run yang belum dihitung/masih dikumpulkan.</summary>
    public const string Claimed = "CLAIMED";

    /// <summary>Run sudah dihitung atau diajukan: penghasilan dan PPh 21 sudah terhitung.</summary>
    public const string Calculated = "CALCULATED";

    /// <summary>Run disahkan, instruksi bayar belum dikirim.</summary>
    public const string Approved = "APPROVED";

    /// <summary>Instruksi bayar sudah dikirim/diproses atau gagal/dibalik; belum lunas.</summary>
    public const string Sent = "SENT";

    /// <summary>Instruksi bayar lunas.</summary>
    public const string Paid = "PAID";
}

public sealed class PayrollMedicalFeeCandidateResponse
{
    public Guid ServiceFeeId { get; set; }
    public string FeeNumber { get; set; } = string.Empty;
    public string MedicalFeePeriodCode { get; set; } = string.Empty;

    /// <summary>Doctor | Workforce.</summary>
    public string PayeeType { get; set; } = string.Empty;
    public string PayeeNumber { get; set; } = string.Empty;
    public string PayeeName { get; set; } = string.Empty;
    public bool IsPayrollPayee { get; set; }
    public string FeeStatus { get; set; } = string.Empty;

    /// <summary>Nilai akhir jasa kotor (sebelum PPh 21/kasbon); perhitungan sharing tetap milik Medical Fee.</summary>
    public decimal FinalAmount { get; set; }

    public string PathState { get; set; } = string.Empty;
    public string? ApHandoffStatus { get; set; }
    public string? ClaimInputNumber { get; set; }
    public string? ClaimRunNumber { get; set; }
    public string? ClaimInputStatus { get; set; }

    // --- Fase 7: pelacakan ujung ke ujung (PAY-BE-04, PAY-BE-08). Semua baca-saja dan diturunkan dari data BE. ---

    /// <summary>Salah satu <see cref="PayrollMedicalFeeTrackingStages"/>; null untuk jasa yang bukan urusan Payroll.</summary>
    public string? TrackingStage { get; set; }

    /// <summary>Penyebab HELD dari Medical Fee (MdfRouteCauses) dan pemilik tindak lanjutnya; kosong bila tidak ditahan.</summary>
    public string? HeldCause { get; set; }
    public string? HeldOwner { get; set; }

    /// <summary>Kode periode Payroll tujuan (periode run yang mengklaim); null bila belum diklaim.</summary>
    public string? PayrollPeriodCode { get; set; }
    public DateTime? ClaimedAt { get; set; }

    /// <summary>Catatan klaim (alasan: diambil otomatis/manual, mis. "diambil otomatis saat run … dihitung").</summary>
    public string? ClaimReason { get; set; }
    public string? ClaimRunStatus { get; set; }

    /// <summary>
    /// True bila periode layanan Medical Fee sudah berakhir sebelum periode Payroll tujuan dimulai (carry-forward: jasa periode lama
    /// yang baru layak diklaim). Tanggal layanan (serviceDate) tidak pernah diubah.
    /// </summary>
    public bool IsCarryForward { get; set; }

    /// <summary>Status bayar gaji penerima (resolver bersama): LUNAS, MENUNGGU_BAYAR, DIBALIK, GAGAL, BELUM_DIKIRIM, TIDAK_ADA_PEMBAYARAN.</summary>
    public string? SalaryPaymentStatus { get; set; }
    public string? PaymentNumber { get; set; }
    public string? PayslipNumber { get; set; }
    public string? PayslipStatus { get; set; }

    /// <summary>
    /// Dasar perhitungan penerima di run (seluruh penghasilan, bukan hanya jasa ini). Net/pembayaran TIDAK sama dengan hak jasa: sudah
    /// dipotong pajak, iuran, dan potongan lain. Null bila belum diklaim.
    /// </summary>
    public decimal? RunGrossPay { get; set; }
    public decimal? RunTotalTax { get; set; }
    public decimal? RunTotalDeduction { get; set; }
    public decimal? RunNetPay { get; set; }
    public decimal? RunPaymentAmount { get; set; }

    /// <summary>Nilai efektif di Payroll = klaim + koreksi aktif; berbeda dari FinalAmount berarti selisih (blokir run).</summary>
    public decimal? ClaimEffectiveAmount { get; set; }

    /// <summary>True bila klaim + koreksi aktif tidak sama dengan nilai akhir jasa; run penerima diblokir sampai diselesaikan (PAY-BE-05).</summary>
    public bool HasClaimMismatch { get; set; }

    /// <summary>True hanya bila saklar jalur PAYROLL menyala, state = NO_PATH_YET, dan hasil jasa memenuhi aturan kandidat (PAY-DES-002).</summary>
    public bool CanClaim { get; set; }
    public string? Explanation { get; set; }
}

public sealed class PayrollMedicalFeeCandidateListResponse
{
    /// <summary>
    /// Saklar pemutus darurat jalur PAYROLL (PayrollPolicy:MedicalFeePayrollPathEnabled, PAY-DES-004). Bila false, klaim ditolak dan
    /// penarikan otomatis saat run dihitung dilewati; jasa pegawai menunggu sampai saklar dinyalakan.
    /// </summary>
    public bool PayrollPathEnabled { get; set; }
    public string PolicyNote { get; set; } = string.Empty;
    public PagedResult<PayrollMedicalFeeCandidateResponse> Candidates { get; set; } = new();
}

public sealed class PayrollMedicalFeeIntakeRequest
{
    /// <summary>Payroll run terbuka (Draft/CollectingInput/Calculated) tempat jasa medis akan dibayar lewat slip.</summary>
    [Required] public Guid PayrollRunId { get; set; }
    [Required, MinLength(1), MaxLength(200)] public List<Guid> ServiceFeeIds { get; set; } = new();
    [MaxLength(1000)] public string? Notes { get; set; }
}

public sealed class PayrollMedicalFeeIntakeItemResult
{
    public Guid ServiceFeeId { get; set; }
    public string FeeNumber { get; set; } = string.Empty;

    /// <summary>Diklaim | Idempoten | Ditolak.</summary>
    public string Outcome { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? InputNumber { get; set; }
}

public sealed class PayrollMedicalFeeIntakeResponse
{
    public Guid PayrollRunId { get; set; }
    public string RunNumber { get; set; } = string.Empty;
    public int ClaimedCount { get; set; }
    public int IdempotentCount { get; set; }
    public int RejectedCount { get; set; }
    public decimal ClaimedAmount { get; set; }
    public List<PayrollMedicalFeeIntakeItemResult> Items { get; set; } = new();
}

/// <summary>
/// Hasil penarikan otomatis jasa tenaga medis pegawai saat run dihitung (PAY-DES-001). Dipasang pada respons detail run oleh PAY-BE-26
/// sebagai <c>medicalFeeAutoClaim</c>. Nominal sensitif.
/// </summary>
public sealed class PayrollMedicalFeeAutoClaimResponse
{
    public int ClaimedCount { get; set; }
    public decimal ClaimedAmount { get; set; }

    /// <summary>Kandidat yang tidak diambil karena saklar jalur PAYROLL mati (dasar peringatan "N jasa menunggu jalur Payroll").</summary>
    public int PendingWhilePathDisabledCount { get; set; }
}

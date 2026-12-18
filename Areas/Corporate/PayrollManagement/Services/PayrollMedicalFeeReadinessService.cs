using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Services;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Options;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Repositories;
using static QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs.PayrollMedicalFeeReadinessStatuses;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Pemeriksaan kesiapan lingkungan sebelum saklar jalur Payroll jasa medis dinyalakan (PAY-BE-01). Hanya membaca; tidak mengubah
/// data, tidak menyalakan saklar, dan tidak menjalankan migration. Pemeriksaan yang tidak dapat dilakukan dari aplikasi ditandai
/// UNKNOWN dengan petunjuk pemeriksaan manual, bukan dianggap lulus.
/// </summary>
public sealed class PayrollMedicalFeeReadinessService
{
    public const string ClaimIndexName = "UX_PrlPayrollVariableInput_MedicalFeeClaim";
    public const string CorrectionIndexName = "UX_PrlPayrollVariableInput_MedicalFeeCorrection";

    // Rentang tahun fiskal yang wajar untuk periode berjalan; di bawahnya dianggap sisa nilai bawaan (akar FY 2000, 17 Des 2026).
    private const int MinPlausibleFiscalYear = 2020;

    private readonly ApplicationDbContext _dbContext;
    private readonly PayrollPolicyOptions _policy;
    private readonly PayrollMedicalFeeIntakeService _intakeService;

    public PayrollMedicalFeeReadinessService(
        ApplicationDbContext dbContext,
        IOptions<PayrollPolicyOptions> policyOptions,
        PayrollMedicalFeeIntakeService intakeService)
    {
        _dbContext = dbContext;
        _policy = policyOptions.Value;
        _intakeService = intakeService;
    }

    public async Task<PayrollMedicalFeeReadinessResponse> GetAsync(CancellationToken cancellationToken)
    {
        var checks = new List<PayrollMedicalFeeReadinessCheck>
        {
            PolicySwitch(),
            await CheckComponentAsync("MEDICAL_FEE_COMPONENT", "Komponen jasa tenaga medis aktif, penghasilan, kena pajak",
                _policy.MedicalFeeComponentCode, requiredType: "Earning", requireTaxable: true, cancellationToken),
            await CheckComponentAsync("MEDICAL_FEE_CORRECTION_COMPONENT", "Komponen koreksi jasa (potongan) aktif",
                _policy.MedicalFeeCorrectionDeductionComponentCode, requiredType: "Deduction", requireTaxable: false, cancellationToken),
            await CheckRouteBackfillAsync(cancellationToken),
            await CheckDuplicateClaimsAsync(cancellationToken),
            await CheckIndexAsync("MEDICAL_FEE_CLAIM_INDEX", "Indeks unik klaim aktif per hasil jasa", ClaimIndexName, cancellationToken),
            await CheckIndexAsync("MEDICAL_FEE_CORRECTION_INDEX", "Indeks unik koreksi aktif per penyesuaian", CorrectionIndexName, cancellationToken),
            await CheckPeriodsAsync(cancellationToken),
            await CheckHeldAsync(cancellationToken),
            await CheckStrandedAsync(cancellationToken),
            PermissionNote()
        };

        var blockingFailures = checks.Count(c => c.Blocking && c.Status == Fail);
        return new PayrollMedicalFeeReadinessResponse
        {
            PayrollPathEnabled = _policy.MedicalFeePayrollPathEnabled,
            BlockingFailureCount = blockingFailures,
            WarningCount = checks.Count(c => c.Status is Warn or Unknown),
            Verdict = blockingFailures == 0
                ? PayrollMedicalFeeReadinessVerdicts.Ready
                : _policy.MedicalFeePayrollPathEnabled
                    ? PayrollMedicalFeeReadinessVerdicts.EnabledWithGaps
                    : PayrollMedicalFeeReadinessVerdicts.NotReady,
            GeneratedAt = DateTime.UtcNow,
            Checks = checks
        };
    }

    private PayrollMedicalFeeReadinessCheck PolicySwitch() => new()
    {
        Code = "POLICY_SWITCH",
        Title = "Saklar jalur Payroll jasa tenaga medis",
        Status = Info,
        Detail = _policy.MedicalFeePayrollPathEnabled
            ? "Saklar MENYALA: jasa pegawai diambil otomatis saat run dihitung."
            : "Saklar MATI (bawaan, PAY-BE-09): jasa pegawai tidak diambil ke run. Nyalakan hanya setelah kebijakan disetujui dan semua pemeriksaan penghalang lulus.",
        Owner = "Pemilik"
    };

    private async Task<PayrollMedicalFeeReadinessCheck> CheckComponentAsync(
        string code, string title, string componentCode, string requiredType, bool requireTaxable, CancellationToken ct)
    {
        var component = await _dbContext.MstPayrollComponents.AsNoTracking()
            .Where(c => !c.IsDelete && c.PayrollComponentCode == componentCode)
            .Select(c => new { c.IsActive, c.ComponentType, c.IsTaxable })
            .FirstOrDefaultAsync(ct);

        var problems = new List<string>();
        if (component is null) problems.Add("belum ada");
        else
        {
            if (!component.IsActive) problems.Add("tidak aktif");
            if (component.ComponentType != requiredType) problems.Add($"bertipe {component.ComponentType}, seharusnya {requiredType}");
            if (requireTaxable && !component.IsTaxable) problems.Add("tidak kena pajak (jasa tidak boleh dibayar tanpa PPh 21)");
        }

        return new PayrollMedicalFeeReadinessCheck
        {
            Code = code,
            Title = title,
            Blocking = true,
            Status = problems.Count == 0 ? Pass : Fail,
            Detail = problems.Count == 0
                ? $"Komponen {componentCode} memenuhi syarat."
                : $"Komponen {componentCode}: {string.Join("; ", problems)}. Perbaiki di Payroll > Master > Komponen Penggajian.",
            Owner = problems.Count == 0 ? null : "Payroll"
        };
    }

    private async Task<PayrollMedicalFeeReadinessCheck> CheckRouteBackfillAsync(CancellationToken ct)
    {
        var count = await _dbContext.MdfServiceFees.AsNoTracking()
            .CountAsync(x => !x.IsDelete && x.Status == MdfServiceFeeStatuses.Approved && x.PaymentRoute == null, ct);
        return new PayrollMedicalFeeReadinessCheck
        {
            Code = "ROUTE_BACKFILL",
            Title = "Hasil jasa lama sudah punya jalur bayar",
            Blocking = true,
            Status = count == 0 ? Pass : Fail,
            Count = count,
            Detail = count == 0
                ? "Semua hasil jasa Approved sudah punya jalur bayar."
                : $"{count} hasil jasa Approved belum punya jalur bayar (data sebelum pemilahan jalur); Payroll tidak mengambilnya. Jalankan Alihkan Jasa Pegawai ke Payroll / Jasa Ditahan di Medical Fee.",
            Owner = count == 0 ? null : "Medical Fee"
        };
    }

    private async Task<PayrollMedicalFeeReadinessCheck> CheckDuplicateClaimsAsync(CancellationToken ct)
    {
        var count = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .Where(x => !x.IsDelete && x.SourceType == PayrollVariableInputSources.MedicalServiceFee && x.SourceId != null
                && x.InputStatus != "Cancelled" && x.InputStatus != "Rejected")
            .GroupBy(x => x.SourceId)
            .CountAsync(g => g.Count() > 1, ct);
        return new PayrollMedicalFeeReadinessCheck
        {
            Code = "DUPLICATE_ACTIVE_CLAIMS",
            Title = "Tidak ada hasil jasa dengan klaim aktif ganda",
            Blocking = true,
            Status = count == 0 ? Pass : Fail,
            Count = count,
            Detail = count == 0
                ? "Tidak ada hasil jasa yang diklaim aktif lebih dari satu kali."
                : $"{count} hasil jasa punya lebih dari satu klaim aktif (risiko dibayar dua kali). Batalkan klaim berlebih sebelum saklar dinyalakan.",
            Owner = count == 0 ? null : "Payroll"
        };
    }

    private async Task<PayrollMedicalFeeReadinessCheck> CheckIndexAsync(string code, string title, string indexName, CancellationToken ct)
    {
        var isPostgres = _dbContext.Database.ProviderName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) == true;
        if (!isPostgres)
        {
            return new PayrollMedicalFeeReadinessCheck
            {
                Code = code, Title = title, Blocking = true, Status = Unknown,
                Detail = $"Bukan PostgreSQL; periksa manual: SELECT 1 FROM pg_indexes WHERE indexname = '{indexName}';",
                Owner = "Pemilik"
            };
        }

        var found = await _dbContext.Database
            .SqlQueryRaw<int>("SELECT COUNT(*)::int AS \"Value\" FROM pg_indexes WHERE schemaname = 'public' AND indexname = {0}", indexName)
            .SingleAsync(ct);
        return new PayrollMedicalFeeReadinessCheck
        {
            Code = code, Title = title, Blocking = true,
            Status = found > 0 ? Pass : Fail,
            Detail = found > 0
                ? $"Indeks {indexName} ada."
                : $"Indeks {indexName} belum ada di database: pengaman pembayaran ganda tidak aktif. Terapkan migration/DDL sebelum saklar dinyalakan.",
            Owner = found > 0 ? null : "Pemilik"
        };
    }

    /// <summary>
    /// PAY-BE-10: periode Payroll berjalan memakai tahun fiskal yang wajar (bukan sisa FY 2000) dan ada periode terbuka/diproses yang
    /// dapat menerima run. Status periode dibaca lewat peta tiga status bisnis (Dibuka/Diproses/Selesai).
    /// </summary>
    private async Task<PayrollMedicalFeeReadinessCheck> CheckPeriodsAsync(CancellationToken ct)
    {
        var periods = await _dbContext.MstPayrollPeriods.AsNoTracking()
            .Where(p => !p.IsDelete && p.IsActive)
            .Select(p => new { p.FiscalYear, p.PayrollPeriodStatus, p.IsLocked, p.StartDate, p.EndDate })
            .ToListAsync(ct);

        var implausible = periods.Count(p => p.FiscalYear < MinPlausibleFiscalYear);
        var workable = periods.Count(p =>
            PayrollPeriodStatusMap.Resolve(p.PayrollPeriodStatus, p.IsLocked).Code
                is PayrollPeriodBusinessStatuses.Open or PayrollPeriodBusinessStatuses.Processing);
        // Aturan kalender yang sama dengan PayrollPeriodCalendarRules: tahun fiskal boleh bergeser paling jauh satu tahun dari tanggal.
        var fiscalYearMismatch = periods.Count(p => p.FiscalYear >= MinPlausibleFiscalYear
            && (p.FiscalYear < p.StartDate.Year - 1 || p.FiscalYear > p.EndDate.Year + 1));

        var problems = new List<string>();
        if (workable == 0) problems.Add("tidak ada periode berstatus Dibuka/Diproses");
        if (implausible > 0) problems.Add($"{implausible} periode bertahun fiskal di bawah {MinPlausibleFiscalYear} (kemungkinan sisa nilai bawaan)");
        if (fiscalYearMismatch > 0) problems.Add($"{fiscalYearMismatch} periode tahun fiskalnya tidak cocok dengan tanggal periode");

        return new PayrollMedicalFeeReadinessCheck
        {
            Code = "PAYROLL_PERIOD",
            Title = "Periode Payroll valid dan dapat menerima run",
            Blocking = workable == 0,
            Status = problems.Count == 0 ? Pass : workable == 0 ? Fail : Warn,
            Count = workable,
            Detail = problems.Count == 0
                ? $"{workable} periode Dibuka/Diproses; tahun fiskal wajar."
                : $"{string.Join("; ", problems)}. Perbaiki di Payroll > Master > Periode Payroll.",
            Owner = problems.Count == 0 ? null : "Payroll"
        };
    }

    private async Task<PayrollMedicalFeeReadinessCheck> CheckHeldAsync(CancellationToken ct)
    {
        var held = await _dbContext.MdfServiceFees.AsNoTracking()
            .Where(x => !x.IsDelete && x.Status == MdfServiceFeeStatuses.Approved && x.PaymentRoute == MdfPaymentRoutes.Held)
            .GroupBy(x => x.PaymentRouteCause)
            .Select(g => new { Cause = g.Key, Count = g.Count() })
            .ToListAsync(ct);
        var total = held.Sum(h => h.Count);
        var payrollOwned = held.Where(h => string.IsNullOrEmpty(h.Cause) || h.Cause == MdfRouteCauses.PayrollProfileInactive).Sum(h => h.Count);
        var other = total - payrollOwned;

        return new PayrollMedicalFeeReadinessCheck
        {
            Code = "HELD_FEES",
            Title = "Jasa berstatus Ditahan",
            Blocking = false,
            Status = total == 0 ? Pass : Warn,
            Count = total,
            Detail = total == 0
                ? "Tidak ada jasa Approved yang ditahan."
                : $"{total} jasa ditahan: {payrollOwned} menunggu profil payroll aktif (Payroll), {other} menunggu HR/Finance/pemilik (tidak diambil Payroll otomatis).",
            Owner = total == 0 ? null : "Medical Fee"
        };
    }

    /// <summary>PAY-BE-11: jasa yang penerimanya tidak punya profil payroll aktif; tetap ditahan dan diputuskan manual.</summary>
    private async Task<PayrollMedicalFeeReadinessCheck> CheckStrandedAsync(CancellationToken ct)
    {
        var stranded = await _intakeService.GetCandidatesAsync(
            new PayrollMedicalFeeQuery { PathState = PayrollMedicalFeePathStates.HeldNoPayrollProfile, PageNumber = 1, PageSize = 1 },
            canViewRunAmounts: false, ct);
        var count = stranded.Candidates.TotalData;
        return new PayrollMedicalFeeReadinessCheck
        {
            Code = "STRANDED_FEES",
            Title = "Jasa penerima tanpa profil payroll aktif (mis. sudah berhenti)",
            Blocking = false,
            Status = count == 0 ? Pass : Warn,
            Count = count,
            Detail = count == 0
                ? "Tidak ada jasa yang tertahan karena penerima tanpa profil payroll aktif."
                : $"{count} jasa menunggu penerima punya profil payroll aktif. Tidak ada run final khusus: bila penerima sudah berhenti, putuskan manual lewat Medical Fee > Jasa Ditahan > Putuskan Jalur agar dibayar Finance.",
            Owner = count == 0 ? null : "Payroll"
        };
    }

    private static PayrollMedicalFeeReadinessCheck PermissionNote() => new()
    {
        Code = "PERMISSIONS",
        Title = "Izin akses peran",
        Status = Unknown,
        Blocking = false,
        Detail = "Aplikasi tidak memeriksa izin per peran. Pastikan peran Payroll memegang PayrollMedicalFeeIntake (Read, Claim) dan peran Medical Fee memegang MedicalFeeHandoff (DecideHeldRoute) di Manajemen Hak Akses.",
        Owner = "Pemilik"
    };
}

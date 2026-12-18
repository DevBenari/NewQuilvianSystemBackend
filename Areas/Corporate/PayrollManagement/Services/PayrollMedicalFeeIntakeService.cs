using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Options;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Penerimaan jasa tenaga medis pegawai ke jalur PAYROLL (PAY-BE-07, PAY-BE-25; PRL-DEC-51, PRL-DEC-53). Perhitungan dan jalur bayar
/// tetap milik Medical Fee: saat periode disetujui, Medical Fee menetapkan PaymentRoute setiap hasil jasa (FINANCE_AP, PAYROLL, HELD).
/// Payroll hanya mengambil hasil jasa berjalur PAYROLL atau HELD dan tidak pernah menulis tabel Medical Fee.
///
/// Satu aturan kandidat (PAY-DES-002) dipakai bersama oleh penarikan otomatis saat run dihitung, klaim manual, dan daftar kandidat:
/// hasil jasa Approved, jalur PAYROLL/HELD, disetujui sebelum batas waktu, tanpa klaim aktif (bukan Cancelled/Rejected), tanpa
/// penyerahan Finance kecuali yang sudah ditarik (Withdrawn), FinalAmount &gt; 0, dan penerimanya penerima run itu.
///
/// Pengamanan pembayaran ganda: aturan kandidat di atas, indeks unik klaim aktif per hasil jasa (PrlPayrollVariableInput.SourceId),
/// dan penolakan jalur FINANCE_AP. Komponen jasa medis wajib aktif, Earning, dan kena pajak (PAY-DES-003): jasa tidak pernah dibayar
/// tanpa PPh 21.
/// </summary>
public sealed class PayrollMedicalFeeIntakeService
{
    public const string PolicyNote =
        "Saklar jalur Payroll untuk jasa tenaga medis (PayrollPolicy:MedicalFeePayrollPathEnabled) sedang dimatikan sebagai pemutus " +
        "darurat. Jasa pegawai tidak diambil ke run dan menunggu sampai saklar dinyalakan; jasa bukan pegawai tetap dibayar Finance.";

    public const string ActivePathNote =
        "Jasa tenaga medis pegawai (jalur Payroll atau Ditahan dengan profil payroll aktif) diambil otomatis saat run dihitung, dan " +
        "PPh 21-nya dihitung bersama gaji. Jasa bukan pegawai dibayar Finance dan tidak pernah masuk run.";

    private const string LogCategory = "Corporate.PayrollManagement.MedicalFeeIntake";
    private const string PayeeDoctor = "Doctor";
    private const string ClaimNumberPrefix = "MFI-";
    private const string ClaimInputType = "MedicalServiceFee";
    private const string ClaimInputStatusApproved = "Approved";

    // Status klaim yang tidak lagi aktif; sama dengan filter indeks unik klaim PrlPayrollVariableInput.SourceId.
    private const string ClaimCancelledStatus = "Cancelled";
    private const string ClaimRejectedStatus = "Rejected";

    private readonly ApplicationDbContext _dbContext;
    private readonly LoggerService _loggerService;
    private readonly PayrollPolicyOptions _policy;

    public PayrollMedicalFeeIntakeService(ApplicationDbContext dbContext, LoggerService loggerService, IOptions<PayrollPolicyOptions> policyOptions)
    {
        _dbContext = dbContext;
        _loggerService = loggerService;
        _policy = policyOptions.Value;
    }

    private sealed record Payee(Guid WorkforceProfileId, string Number, string Name);

    private sealed record RunEmployeeRef(Guid Id, Guid WorkforceProfileId, string CurrencyCode);

    // ------------------------------------------------------------------------------------
    // Aturan kandidat bersama (PAY-DES-002)
    // ------------------------------------------------------------------------------------

    /// <summary>
    /// Jalur yang boleh diambil Payroll: PAYROLL, atau HELD yang penyebabnya memang di sisi Payroll (profil payroll belum aktif;
    /// PAYROLL_PROFILE_INACTIVE) atau data lama tanpa penyebab. HELD karena identitas/kategori/kontrak (HR, Finance, keputusan
    /// pemilik; Fase 6) tidak diambil Payroll walau penerimanya muncul di run.
    /// </summary>
    private static bool IsPayrollRoute(string? route, string? cause)
    {
        if (string.Equals(route, MdfPaymentRoutes.Payroll, StringComparison.Ordinal)) return true;
        return string.Equals(route, MdfPaymentRoutes.Held, StringComparison.Ordinal)
            && (string.IsNullOrEmpty(cause)
                || string.Equals(cause, MdfRouteCauses.PayrollProfileInactive, StringComparison.Ordinal));
    }

    private static bool IsHeldOwnerAction(string? route, string? cause) =>
        string.Equals(route, MdfPaymentRoutes.Held, StringComparison.Ordinal) && !IsPayrollRoute(route, cause);

    private static string HeldOwnerLabel(string? cause)
    {
        var owner = MdfRouteCauses.OwnerOf(cause);
        return string.IsNullOrEmpty(owner) ? "pemilik Medical Fee" : owner;
    }

    /// <summary>Penyerahan Finance yang masih berlaku: ada, tidak dihapus, dan belum ditarik (Withdrawn).</summary>
    private static bool HasActiveFinanceHandoff(MdfServiceFee fee) =>
        fee.FinanceHandoff is { IsDelete: false } handoff
        && !string.Equals(handoff.Status, MdfFinanceHandoffStatuses.Withdrawn, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Alasan hasil jasa tidak boleh diambil Payroll menurut PAY-DES-002, atau null bila memenuhi. Klaim yang sudah ada dan penerima run
    /// diperiksa terpisah oleh pemanggil. Pesan jalur Finance sesuai validation-matrix J.2.
    /// </summary>
    private static string? GetCandidateRejection(MdfServiceFee fee, DateTime cutoffUtc)
    {
        if (string.Equals(fee.PaymentRoute, MdfPaymentRoutes.FinanceAp, StringComparison.Ordinal))
            return "Jasa ini dibayar lewat Finance.";
        if (IsHeldOwnerAction(fee.PaymentRoute, fee.PaymentRouteCause))
            return $"Jasa ditahan karena {fee.PaymentRouteCause} dan menunggu tindak lanjut {HeldOwnerLabel(fee.PaymentRouteCause)}; " +
                "Payroll tidak mengambilnya sampai penyebab selesai dan jalur ditetapkan ulang di Medical Fee.";
        if (!IsPayrollRoute(fee.PaymentRoute, fee.PaymentRouteCause))
            return "Hasil jasa belum memiliki jalur bayar Payroll dari Medical Fee; hanya jalur dibayar bersama gaji atau ditahan yang dapat diambil Payroll.";
        if (HasActiveFinanceHandoff(fee))
            return $"Sudah memiliki penyerahan Finance AP aktif (status {fee.FinanceHandoff!.Status}); jalur bayar tidak boleh ganda. Tarik dulu lewat Alihkan Jasa Pegawai ke Payroll di Medical Fee.";
        if (!string.Equals(fee.Status, MdfServiceFeeStatuses.Approved, StringComparison.OrdinalIgnoreCase))
            return $"Hasil jasa berstatus {fee.Status}; hanya yang berstatus Approved yang dapat diambil Payroll.";
        if (fee.ApprovedAt is null || fee.ApprovedAt > cutoffUtc)
            return "Hasil jasa belum disetujui Medical Fee sebelum batas waktu perhitungan.";
        if (fee.FinalAmount <= 0m)
            return "Nilai akhir jasa tidak positif.";
        return null;
    }

    /// <summary>Kueri kandidat PAY-DES-002 di sisi database (tanpa syarat penerima run, yang diperiksa sesudah penerima diketahui).</summary>
    private IQueryable<MdfServiceFee> CandidateFeesQuery(DateTime cutoffUtc) =>
        _dbContext.MdfServiceFees.AsNoTracking()
            .Include(x => x.Period)
            .Include(x => x.FinanceHandoff)
            .Where(x => !x.IsDelete
                && x.Status == MdfServiceFeeStatuses.Approved
                && (x.PaymentRoute == MdfPaymentRoutes.Payroll
                    || (x.PaymentRoute == MdfPaymentRoutes.Held
                        && (x.PaymentRouteCause == null || x.PaymentRouteCause == MdfRouteCauses.PayrollProfileInactive)))
                && x.FinalAmount > 0m
                && x.ApprovedAt != null && x.ApprovedAt <= cutoffUtc
                && (x.FinanceHandoff == null || x.FinanceHandoff.IsDelete || x.FinanceHandoff.Status == MdfFinanceHandoffStatuses.Withdrawn)
                && !_dbContext.PrlPayrollVariableInputs.Any(c => !c.IsDelete
                    && c.SourceType == PayrollVariableInputSources.MedicalServiceFee
                    && c.SourceId == x.Id
                    && c.InputStatus != ClaimCancelledStatus
                    && c.InputStatus != ClaimRejectedStatus));

    /// <summary>
    /// Komponen jasa medis wajib aktif, bertipe Earning, dan kena pajak (PAY-DES-003, validation-matrix J.1). Hanya dipanggil bila ada
    /// yang akan diklaim; dilempar sebagai 422 tanpa perubahan data.
    /// </summary>
    private async Task<Guid> LoadTaxableMedicalFeeComponentIdAsync(string whenText, CancellationToken cancellationToken)
    {
        var code = _policy.MedicalFeeComponentCode;
        var component = await _dbContext.MstPayrollComponents.AsNoTracking()
            .Where(c => !c.IsDelete && c.PayrollComponentCode == code)
            .Select(c => new { c.Id, c.IsActive, c.ComponentType, c.IsTaxable })
            .FirstOrDefaultAsync(cancellationToken);

        if (component is null || !component.IsActive || component.ComponentType != "Earning" || !component.IsTaxable)
            throw new PayrollRunValidationException(
                $"Komponen jasa tenaga medis ({code}) harus aktif, bertipe penghasilan, dan kena pajak {whenText}.");

        return component.Id;
    }

    /// <summary>Nomor klaim per hasil jasa yang sudah terpakai, termasuk klaim yang dibatalkan (indeks unik InputNumber mencakupnya).</summary>
    private async Task<HashSet<string>> LoadUsedClaimNumbersAsync(IReadOnlyCollection<Guid> feeIds, CancellationToken cancellationToken)
    {
        if (feeIds.Count == 0) return new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var numbers = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .Where(x => !x.IsDelete && x.SourceType == PayrollVariableInputSources.MedicalServiceFee
                && x.SourceId != null && feeIds.Contains(x.SourceId.Value))
            .Select(x => x.InputNumber)
            .ToListAsync(cancellationToken);
        return numbers.ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// MFI-&lt;nomor jasa&gt; untuk klaim pertama; bila nomor itu sudah dipakai klaim yang dibatalkan, ditambah akhiran -2, -3, dan
    /// seterusnya. Indeks unik InputNumber tetap menjadi penjaga terakhir bila dua run berebut hasil jasa yang sama.
    /// </summary>
    private static string NextClaimNumber(string feeNumber, HashSet<string> used)
    {
        var baseNumber = $"{ClaimNumberPrefix}{feeNumber}";
        var number = baseNumber;
        for (var suffix = 2; used.Contains(number); suffix++)
            number = $"{baseNumber}-{suffix}";
        used.Add(number);
        return number;
    }

    private static PrlPayrollVariableInput BuildClaimInput(
        MdfServiceFee fee, Guid runEmployeeId, string currencyCode, Guid componentId, string inputNumber,
        Guid actorUserId, DateTime now, string? note)
        => new()
        {
            PayrollRunEmployeeId = runEmployeeId,
            PayrollComponentId = componentId,
            InputNumber = inputNumber,
            InputDate = DateOnly.FromDateTime(now),
            InputType = ClaimInputType,
            InputStatus = ClaimInputStatusApproved,
            CurrencyCode = currencyCode,
            Quantity = 1m,
            Rate = fee.FinalAmount,
            Amount = fee.FinalAmount,
            SourceType = PayrollVariableInputSources.MedicalServiceFee,
            SourceId = fee.Id,
            Notes = $"Jasa medis {fee.FeeNumber} periode {fee.Period?.PeriodCode}"
                + (string.IsNullOrWhiteSpace(note) ? string.Empty : $" — {note.Trim()}"),
            SubmittedAt = now,
            SubmittedByUserId = actorUserId,
            VerifiedAt = fee.ApprovedAt,
            VerifiedByUserId = fee.ApprovedBy,
            CreateDateTime = now,
            CreateBy = actorUserId
        };

    // ------------------------------------------------------------------------------------
    // Kandidat dan posisi jalur (hanya baca)
    // ------------------------------------------------------------------------------------

    /// <summary>
    /// Posisi jalur dan pelacakan per hasil jasa. Dasar bruto/pajak/net penerima di run (RunGrossPay dst.) mengandung gaji pokok dan hanya
    /// diisi bila pemanggil boleh melihat rincian penerima run (PayrollRun:ReadEmployeeDetail); selain itu null.
    /// </summary>
    public async Task<PayrollMedicalFeeCandidateListResponse> GetCandidatesAsync(
        PayrollMedicalFeeQuery query, bool canViewRunAmounts, CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);
        var now = DateTime.UtcNow;

        var fees = _dbContext.MdfServiceFees.AsNoTracking()
            .Where(x => !x.IsDelete && (x.Status == MdfServiceFeeStatuses.Approved || x.Status == MdfServiceFeeStatuses.HandedOff));
        if (!string.IsNullOrWhiteSpace(query.PeriodCode))
            fees = fees.Where(x => x.Period!.PeriodCode == query.PeriodCode);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            fees = fees.Where(x => EF.Functions.ILike(x.FeeNumber, term));
        }

        // Posisi jalur ditentukan dari data lintas tabel; saring negara jalur pada sisi aplikasi untuk halaman yang diminta.
        var rows = await fees.Include(x => x.Period).Include(x => x.FinanceHandoff)
            .OrderByDescending(x => x.CalculatedAt).ThenBy(x => x.FeeNumber)
            .ToListAsync(cancellationToken);

        var feeIds = rows.Select(x => x.Id).ToList();
        var claims = (await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
                .Include(x => x.PayrollRunEmployee).ThenInclude(e => e!.PayrollRun).ThenInclude(r => r!.PayrollPeriod)
                .Where(x => !x.IsDelete && x.SourceType == PayrollVariableInputSources.MedicalServiceFee
                    && x.SourceId != null && feeIds.Contains(x.SourceId.Value)
                    && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus)
                .ToListAsync(cancellationToken))
            .GroupBy(x => x.SourceId!.Value).ToDictionary(g => g.Key, g => g.First());

        // PAY-BE-08: instruksi bayar dan slip per penerima run, hanya untuk klaim yang run-nya sudah melewati perhitungan.
        var claimedEmployees = claims.Values
            .Where(c => c.PayrollRunEmployee is not null)
            .Select(c => c.PayrollRunEmployee!).GroupBy(e => e.Id).ToDictionary(g => g.Key, g => g.First());
        var claimedEmployeeIds = claimedEmployees.Keys.ToList();
        var paymentStates = await PayrollSalaryPaymentStatusResolver.LoadAsync(
            _dbContext, claimedEmployeeIds,
            claimedEmployees.ToDictionary(kv => kv.Key, kv => kv.Value.PaymentAmount), cancellationToken);
        var payslips = (await _dbContext.PrlPayrollPayslips.AsNoTracking()
                .Where(p => !p.IsDelete && claimedEmployeeIds.Contains(p.PayrollRunEmployeeId)
                    && p.PayslipStatus != "Superseded" && p.PayslipStatus != "Cancelled")
                .OrderByDescending(p => p.CreateDateTime)
                .Select(p => new { p.PayrollRunEmployeeId, p.PayslipNumber, p.PayslipStatus })
                .ToListAsync(cancellationToken))
            .GroupBy(p => p.PayrollRunEmployeeId).ToDictionary(g => g.Key, g => g.First());
        var correctionNet = await LoadCorrectionNetByFeeAsync(claims.Keys.ToList(), cancellationToken);

        var payees = await ResolvePayeesAsync(rows, cancellationToken);
        var payeeWorkforceIds = payees.Values.Select(v => v.WorkforceProfileId).Distinct().ToList();
        var payrollWorkforceIds = (await _dbContext.PrlPayrolls.AsNoTracking()
                .Where(p => !p.IsDelete && p.IsActive && p.IsPayrollEligible && p.PayrollStatus == "Active"
                    && payeeWorkforceIds.Contains(p.WorkforceProfileId))
                .Select(p => p.WorkforceProfileId).Distinct().ToListAsync(cancellationToken)).ToHashSet();

        var items = rows.Select(fee =>
        {
            payees.TryGetValue(fee.Id, out var payee);
            claims.TryGetValue(fee.Id, out var claim);
            var isPayrollPayee = payee is not null && payrollWorkforceIds.Contains(payee.WorkforceProfileId);
            var handoff = fee.FinanceHandoff;
            var (state, explanation) = ResolvePathState(fee, claim, isPayrollPayee);

            var runEmployee = claim?.PayrollRunEmployee;
            var run = runEmployee?.PayrollRun;
            PayrollSalaryPaymentState? payment = null;
            if (runEmployee is not null) paymentStates.TryGetValue(runEmployee.Id, out payment);
            var payslip = runEmployee is not null && payslips.TryGetValue(runEmployee.Id, out var ps) ? ps : null;
            decimal? effective = claim is null ? null : claim.Amount + (correctionNet.TryGetValue(fee.Id, out var net) ? net : 0m);
            var held = string.Equals(fee.PaymentRoute, MdfPaymentRoutes.Held, StringComparison.Ordinal);

            return new PayrollMedicalFeeCandidateResponse
            {
                ServiceFeeId = fee.Id,
                FeeNumber = fee.FeeNumber,
                MedicalFeePeriodCode = fee.Period?.PeriodCode ?? string.Empty,
                PayeeType = fee.PayeeType,
                PayeeNumber = payee?.Number ?? string.Empty,
                PayeeName = payee?.Name ?? "Penerima belum teridentifikasi",
                IsPayrollPayee = isPayrollPayee,
                FeeStatus = fee.Status,
                FinalAmount = fee.FinalAmount,
                PathState = state,
                ApHandoffStatus = handoff is { IsDelete: false } ? handoff.Status : null,
                ClaimInputNumber = claim?.InputNumber,
                ClaimRunNumber = claim?.PayrollRunEmployee?.PayrollRun?.RunNumber,
                ClaimInputStatus = claim?.InputStatus,
                TrackingStage = ResolveTrackingStage(state, run?.RunStatus, payment?.Status),
                HeldCause = held ? fee.PaymentRouteCause : null,
                HeldOwner = state == PayrollMedicalFeePathStates.HeldNoPayrollProfile ? "Payroll"
                    : held && !string.IsNullOrEmpty(fee.PaymentRouteCause) ? HeldOwnerLabel(fee.PaymentRouteCause) : null,
                PayrollPeriodCode = run?.PayrollPeriod?.PayrollPeriodCode,
                ClaimedAt = claim?.CreateDateTime,
                ClaimReason = claim?.Notes,
                ClaimRunStatus = run?.RunStatus,
                IsCarryForward = run?.PayrollPeriod is { } pp && fee.Period is { } fp
                    && fp.PeriodEnd.ToDateTime(TimeOnly.MinValue) < pp.StartDate.Date,
                SalaryPaymentStatus = payment?.Status,
                PaymentNumber = payment?.PaymentNumber,
                PayslipNumber = payslip?.PayslipNumber,
                PayslipStatus = payslip?.PayslipStatus,
                RunGrossPay = canViewRunAmounts && HasCalculation(run?.RunStatus) ? runEmployee?.GrossPay : null,
                RunTotalTax = canViewRunAmounts && HasCalculation(run?.RunStatus) ? runEmployee?.TotalTax : null,
                RunTotalDeduction = canViewRunAmounts && HasCalculation(run?.RunStatus) ? runEmployee?.TotalDeduction : null,
                RunNetPay = canViewRunAmounts && HasCalculation(run?.RunStatus) ? runEmployee?.NetPay : null,
                RunPaymentAmount = canViewRunAmounts && HasCalculation(run?.RunStatus) ? runEmployee?.PaymentAmount : null,
                ClaimEffectiveAmount = effective,
                HasClaimMismatch = effective is not null && effective != fee.FinalAmount,
                CanClaim = _policy.MedicalFeePayrollPathEnabled
                    && state == PayrollMedicalFeePathStates.NoPathYet
                    && GetCandidateRejection(fee, now) is null,
                Explanation = explanation
            };
        }).ToList();

        if (!string.IsNullOrWhiteSpace(query.PathState))
            items = items.Where(i => string.Equals(i.PathState, query.PathState, StringComparison.OrdinalIgnoreCase)).ToList();

        return new PayrollMedicalFeeCandidateListResponse
        {
            PayrollPathEnabled = _policy.MedicalFeePayrollPathEnabled,
            PolicyNote = _policy.MedicalFeePayrollPathEnabled ? ActivePathNote : PolicyNote,
            Candidates = new PagedResult<PayrollMedicalFeeCandidateResponse>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalData = items.Count,
                TotalPage = (int)Math.Ceiling(items.Count / (double)pageSize),
                Items = items.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList()
            }
        };
    }

    /// <summary>
    /// Posisi jalur satu hasil jasa untuk daftar kandidat, berurutan: klaim aktif, penyerahan Finance aktif, jalur FINANCE_AP, jalur
    /// PAYROLL/HELD (dengan atau tanpa profil payroll aktif), lalu data tanpa jalur.
    /// </summary>
    private static (string State, string Explanation) ResolvePathState(MdfServiceFee fee, PrlPayrollVariableInput? claim, bool isPayrollPayee)
    {
        if (claim is not null)
            return (PayrollMedicalFeePathStates.PayrollClaimed,
                "Dibayar bersama gaji (jalur PAYROLL). Tidak boleh diserahkan ke Finance AP.");

        if (HasActiveFinanceHandoff(fee))
        {
            return string.Equals(fee.FinanceHandoff!.Status, MdfFinanceHandoffStatuses.Failed, StringComparison.OrdinalIgnoreCase)
                ? (PayrollMedicalFeePathStates.ApFailed,
                    "Penyerahan ke Finance AP ditolak. Bila penerimanya pegawai, tarik lewat Alihkan Jasa Pegawai ke Payroll di Medical Fee.")
                : (PayrollMedicalFeePathStates.ApActive,
                    "Sudah diserahkan ke Finance AP. Payroll tidak boleh membayarnya lagi.");
        }

        if (string.Equals(fee.PaymentRoute, MdfPaymentRoutes.FinanceAp, StringComparison.Ordinal))
            return (PayrollMedicalFeePathStates.FinanceApRoute,
                "Medical Fee menetapkan jasa ini dibayar Finance (penerima bukan pegawai). Payroll tidak mengambilnya.");

        if (IsHeldOwnerAction(fee.PaymentRoute, fee.PaymentRouteCause))
            return (PayrollMedicalFeePathStates.HeldOwnerAction,
                $"Ditahan ({fee.PaymentRouteCause}); menunggu tindak lanjut {HeldOwnerLabel(fee.PaymentRouteCause)}. " +
                "Payroll tidak mengambilnya otomatis; selesaikan penyebabnya lalu nilai ulang atau putuskan jalur di Medical Fee (Jasa Ditahan).");

        if (IsPayrollRoute(fee.PaymentRoute, fee.PaymentRouteCause))
        {
            return isPayrollPayee
                ? (PayrollMedicalFeePathStates.NoPathYet,
                    "Jalur Payroll: diambil otomatis saat run gaji penerima dihitung.")
                : (PayrollMedicalFeePathStates.HeldNoPayrollProfile,
                    "Ditahan: penerima belum punya profil payroll aktif. Jasa terambil otomatis begitu profil payroll aktif dan run dihitung. " +
                    "Bila penerima sudah berhenti dan tidak akan punya run lagi, jasa tetap ditahan (tanpa run final khusus); putuskan manual lewat " +
                    "Medical Fee > Jasa Ditahan > Putuskan Jalur agar dibayar Finance.");
        }

        return (PayrollMedicalFeePathStates.NotPayrollPayee,
            "Hasil jasa belum memiliki jalur bayar dari Medical Fee; tidak diambil Payroll.");
    }

    private static bool HasCalculation(string? runStatus) =>
        !string.IsNullOrEmpty(runStatus)
        && !string.Equals(runStatus, PayrollRunStatuses.Draft, StringComparison.OrdinalIgnoreCase)
        && !string.Equals(runStatus, PayrollRunStatuses.CollectingInput, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Tahap pelacakan (PAY-BE-08) diturunkan dari posisi jalur, status run, dan status bayar gaji penerima; tidak ada status karangan.
    /// Null untuk jasa yang bukan urusan Payroll (jalur Finance AP).
    /// </summary>
    public static string? ResolveTrackingStage(string pathState, string? runStatus, string? salaryPaymentStatus)
    {
        switch (pathState)
        {
            case PayrollMedicalFeePathStates.NoPathYet:
                return PayrollMedicalFeeTrackingStages.ReadyToClaim;
            case PayrollMedicalFeePathStates.HeldNoPayrollProfile:
            case PayrollMedicalFeePathStates.HeldOwnerAction:
            case PayrollMedicalFeePathStates.NotPayrollPayee:
                return PayrollMedicalFeeTrackingStages.NotEligible;
            case PayrollMedicalFeePathStates.PayrollClaimed:
                break;
            default:
                return null;
        }

        bool Run(params string[] statuses) => statuses.Any(s => string.Equals(runStatus, s, StringComparison.OrdinalIgnoreCase));
        bool Pay(params string[] statuses) => statuses.Any(s => string.Equals(salaryPaymentStatus, s, StringComparison.OrdinalIgnoreCase));

        if (Pay(PayrollSalaryPaymentStatuses.Paid) || Run(PayrollRunStatuses.Paid, PayrollRunStatuses.Posted, PayrollRunStatuses.Closed))
            return PayrollMedicalFeeTrackingStages.Paid;
        if (Pay(PayrollSalaryPaymentStatuses.Pending, PayrollSalaryPaymentStatuses.Failed, PayrollSalaryPaymentStatuses.Reversed)
            || Run(PayrollRunStatuses.SentToFinance, PayrollRunStatuses.PartiallyPaid, PayrollRunStatuses.Reversed))
            return PayrollMedicalFeeTrackingStages.Sent;
        if (Run(PayrollRunStatuses.Approved)) return PayrollMedicalFeeTrackingStages.Approved;
        if (Run(PayrollRunStatuses.Calculated, PayrollRunStatuses.Submitted)) return PayrollMedicalFeeTrackingStages.Calculated;
        return PayrollMedicalFeeTrackingStages.Claimed;
    }

    /// <summary>
    /// Selisih bersih input koreksi Payroll (delta H3) per hasil jasa: Earning positif, Deduction negatif; input yang dibatalkan/ditolak
    /// dan yang berada di run Cancelled tidak dihitung. Rumus yang sama dengan MedicalFeePaymentTraceReader (PAYROLL_CLAIM_MISMATCH).
    /// </summary>
    private async Task<Dictionary<Guid, decimal>> LoadCorrectionNetByFeeAsync(IReadOnlyCollection<Guid> feeIds, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, decimal>();
        if (feeIds.Count == 0) return result;

        var adjustmentFee = await _dbContext.MdfServiceFeeAdjustments.AsNoTracking()
            .Where(a => !a.IsDelete && feeIds.Contains(a.ServiceFeeId))
            .Select(a => new { a.Id, a.ServiceFeeId })
            .ToDictionaryAsync(a => a.Id, a => a.ServiceFeeId, cancellationToken);
        if (adjustmentFee.Count == 0) return result;

        var adjustmentIds = adjustmentFee.Keys.ToList();
        var corrections = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .Where(x => !x.IsDelete
                && x.SourceType == PayrollVariableInputSources.MedicalFeeCorrection
                && x.SourceId != null && adjustmentIds.Contains(x.SourceId.Value)
                && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus
                && (x.PayrollRunEmployee == null || x.PayrollRunEmployee.PayrollRun == null
                    || x.PayrollRunEmployee.PayrollRun.RunStatus != PayrollRunStatuses.Cancelled))
            .Select(x => new
            {
                SourceId = x.SourceId!.Value,
                ComponentType = x.PayrollComponent != null ? x.PayrollComponent.ComponentType : "Earning",
                x.Amount
            })
            .ToListAsync(cancellationToken);

        foreach (var c in corrections)
        {
            if (!adjustmentFee.TryGetValue(c.SourceId, out var feeId)) continue;
            result[feeId] = (result.TryGetValue(feeId, out var current) ? current : 0m)
                + (c.ComponentType == "Deduction" ? -c.Amount : c.Amount);
        }
        return result;
    }

    /// <summary>
    /// PAY-BE-05 (keputusan pemilik 18 Des 2026: blokir, bukan segarkan otomatis). Untuk klaim aktif pada run ini, nilai efektif di
    /// Payroll (klaim + koreksi aktif) harus sama dengan nilai akhir jasa di Medical Fee. Selisih menjadi blocker per hasil jasa:
    /// run tidak dapat diajukan sampai diselesaikan, dan tidak ada nominal yang diubah otomatis. Hanya membaca; run yang sudah
    /// disahkan/dibayar tidak pernah disentuh karena pemanggil hanya memakainya saat run dihitung.
    /// </summary>
    public async Task<List<string>> FindClaimMismatchBlockersAsync(Guid runId, CancellationToken cancellationToken)
    {
        var blockers = new List<string>();
        var claims = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .Where(x => !x.IsDelete
                && x.SourceType == PayrollVariableInputSources.MedicalServiceFee
                && x.SourceId != null
                && x.PayrollRunEmployee != null && x.PayrollRunEmployee.PayrollRunId == runId
                && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus)
            .Select(x => new { FeeId = x.SourceId!.Value, x.InputNumber, x.Amount, Employee = x.PayrollRunEmployee!.EmployeeNameSnapshot })
            .ToListAsync(cancellationToken);
        if (claims.Count == 0) return blockers;

        var feeIds = claims.Select(c => c.FeeId).Distinct().ToList();
        var fees = await _dbContext.MdfServiceFees.AsNoTracking()
            .Where(f => feeIds.Contains(f.Id))
            .Select(f => new { f.Id, f.FeeNumber, f.FinalAmount, f.IsDelete })
            .ToDictionaryAsync(f => f.Id, cancellationToken);
        var correctionNet = await LoadCorrectionNetByFeeAsync(feeIds, cancellationToken);

        foreach (var claim in claims.OrderBy(c => c.InputNumber, StringComparer.Ordinal))
        {
            if (!fees.TryGetValue(claim.FeeId, out var fee) || fee.IsDelete) continue;
            var correction = correctionNet.TryGetValue(claim.FeeId, out var net) ? net : 0m;
            var effective = claim.Amount + correction;
            if (effective == fee.FinalAmount) continue;
            blockers.Add(
                $"Jasa medis {fee.FeeNumber} ({claim.Employee}): nilai di Payroll Rp {effective:N2} (klaim Rp {claim.Amount:N2}, koreksi Rp {correction:N2}) " +
                $"berbeda dari nilai akhir Medical Fee Rp {fee.FinalAmount:N2}. Selesaikan selisihnya (koreksi Medical Fee atau lepas klaim) sebelum run diajukan; nominal tidak diubah otomatis.");
        }
        return blockers;
    }

    /// <summary>Penerima per hasil jasa: Doctor = MstDoctor.Id, Workforce = MstWorkforceProfile.Id (rujukan polimorfik tanpa FK).</summary>
    private async Task<Dictionary<Guid, Payee>> ResolvePayeesAsync(List<MdfServiceFee> fees, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, Payee>();
        if (fees.Count == 0) return result;

        var doctorIds = fees.Where(f => f.PayeeType == PayeeDoctor).Select(f => f.PayeeReferenceId).Distinct().ToList();
        var workforceIds = fees.Where(f => f.PayeeType != PayeeDoctor).Select(f => f.PayeeReferenceId).Distinct().ToList();

        var doctors = await _dbContext.MstDoctors.AsNoTracking()
            .Where(d => !d.IsDelete && doctorIds.Contains(d.Id))
            .Select(d => new { d.Id, d.WorkforceProfileId, d.DoctorNumber, d.FullName })
            .ToDictionaryAsync(d => d.Id, cancellationToken);
        var employees = (await _dbContext.MstEmployees.AsNoTracking()
                .Where(e => !e.IsDelete && workforceIds.Contains(e.WorkforceProfileId))
                .Select(e => new { e.WorkforceProfileId, e.EmployeeNumber, e.FullName })
                .ToListAsync(cancellationToken))
            .GroupBy(e => e.WorkforceProfileId).ToDictionary(g => g.Key, g => g.First());
        var workforceDoctors = (await _dbContext.MstDoctors.AsNoTracking()
                .Where(d => !d.IsDelete && workforceIds.Contains(d.WorkforceProfileId))
                .Select(d => new { d.WorkforceProfileId, d.DoctorNumber, d.FullName })
                .ToListAsync(cancellationToken))
            .GroupBy(d => d.WorkforceProfileId).ToDictionary(g => g.Key, g => g.First());

        foreach (var fee in fees)
        {
            if (fee.PayeeType == PayeeDoctor)
            {
                if (doctors.TryGetValue(fee.PayeeReferenceId, out var d))
                    result[fee.Id] = new Payee(d.WorkforceProfileId, d.DoctorNumber, d.FullName);
            }
            else if (employees.TryGetValue(fee.PayeeReferenceId, out var e))
                result[fee.Id] = new Payee(fee.PayeeReferenceId, e.EmployeeNumber, e.FullName);
            else if (workforceDoctors.TryGetValue(fee.PayeeReferenceId, out var wd))
                result[fee.Id] = new Payee(fee.PayeeReferenceId, wd.DoctorNumber, wd.FullName);
        }
        return result;
    }

    // ------------------------------------------------------------------------------------
    // Penarikan otomatis saat run dihitung (PAY-DES-001)
    // ------------------------------------------------------------------------------------

    /// <summary>
    /// Mengambil seluruh kandidat PAY-DES-002 milik penerima run ini menjadi input jasa medis (satu input MFI-… per hasil jasa).
    /// WAJIB dipanggil di dalam transaksi perhitungan run (PayrollRunService.CalculateAsync, PAY-BE-26), sesudah baris karyawan run
    /// tersimpan dan sebelum penghasilan dihitung. Tidak membuka transaksi sendiri; perubahan disimpan di transaksi pemanggil supaya
    /// input baru terbaca oleh perhitungan berikutnya, dan ikut batal bila perhitungan gagal. Status run diperiksa pemanggil.
    /// Aman diulang: hasil jasa yang sudah punya klaim aktif bukan kandidat lagi.
    /// Saklar jalur PAYROLL mati → tidak ada yang diambil; jumlah kandidat dikembalikan sebagai dasar peringatan (PAY-DES-004).
    /// Ada kandidat tetapi komponen jasa medis tidak memenuhi syarat → PayrollRunValidationException (422), tanpa perubahan (PAY-DES-003).
    /// </summary>
    public async Task<PayrollMedicalFeeAutoClaimResponse> AutoClaimForRunAsync(PrlPayrollRun run, Guid actorUserId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        if (_dbContext.Database.IsRelational() && _dbContext.Database.CurrentTransaction is null)
            throw new InvalidOperationException("AutoClaimForRunAsync harus dipanggil di dalam transaksi perhitungan payroll run.");

        var result = new PayrollMedicalFeeAutoClaimResponse();
        var cutoffUtc = run.CalculationStartedAt ?? DateTime.UtcNow;

        var runEmployees = (await _dbContext.PrlPayrollRunEmployees.AsNoTracking()
                .Where(x => x.PayrollRunId == run.Id && !x.IsDelete)
                .Select(x => new RunEmployeeRef(x.Id, x.WorkforceProfileId, x.CurrencyCode))
                .ToListAsync(cancellationToken))
            .GroupBy(x => x.WorkforceProfileId).ToDictionary(g => g.Key, g => g.First());
        if (runEmployees.Count == 0) return result;

        var fees = await CandidateFeesQuery(cutoffUtc).ToListAsync(cancellationToken);
        if (fees.Count == 0) return result;

        var payees = await ResolvePayeesAsync(fees, cancellationToken);
        var candidates = new List<(MdfServiceFee Fee, RunEmployeeRef Employee)>();
        foreach (var fee in fees.OrderBy(f => f.FeeNumber, StringComparer.Ordinal))
        {
            if (payees.TryGetValue(fee.Id, out var payee) && runEmployees.TryGetValue(payee.WorkforceProfileId, out var employee))
                candidates.Add((fee, employee));
        }
        if (candidates.Count == 0) return result;

        if (!_policy.MedicalFeePayrollPathEnabled)
        {
            result.PendingWhilePathDisabledCount = candidates.Count;
            return result;
        }

        var componentId = await LoadTaxableMedicalFeeComponentIdAsync("sebelum run dihitung", cancellationToken);
        var usedNumbers = await LoadUsedClaimNumbersAsync(candidates.Select(c => c.Fee.Id).ToList(), cancellationToken);
        var now = DateTime.UtcNow;

        foreach (var (fee, employee) in candidates)
        {
            _dbContext.PrlPayrollVariableInputs.Add(BuildClaimInput(
                fee, employee.Id, employee.CurrencyCode, componentId, NextClaimNumber(fee.FeeNumber, usedNumbers),
                actorUserId, now, $"diambil otomatis saat run {run.RunNumber} dihitung"));
            result.ClaimedCount++;
            result.ClaimedAmount += fee.FinalAmount;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return result;
    }

    /// <summary>
    /// Melepas klaim jasa medis milik run yang dibatalkan (invariant 5, UAT-27): status klaim menjadi Cancelled sehingga hasil jasanya
    /// kembali menjadi kandidat run berikutnya. Dipanggil di dalam transaksi pembatalan run (PayrollRunService.CancelAsync), yang juga
    /// menyimpan perubahannya. Hanya untuk run yang belum disahkan; pembalikan run yang sudah disahkan tidak melepas klaim, karena
    /// perlakuan jasa yang sudah dibayar belum diputuskan.
    /// </summary>
    public async Task<int> ReleaseClaimsOfCancelledRunAsync(Guid runId, string reason, Guid actorUserId, DateTime now, CancellationToken cancellationToken)
    {
        var claims = await _dbContext.PrlPayrollVariableInputs
            .Where(x => !x.IsDelete
                && x.SourceType == PayrollVariableInputSources.MedicalServiceFee
                && x.PayrollRunEmployee != null
                && x.PayrollRunEmployee.PayrollRunId == runId
                && x.InputStatus != ClaimCancelledStatus
                && x.InputStatus != ClaimRejectedStatus)
            .ToListAsync(cancellationToken);

        foreach (var claim in claims)
        {
            claim.InputStatus = ClaimCancelledStatus;
            claim.IsCancel = true;
            claim.CancelDateTime = now;
            claim.CancelBy = actorUserId;
            claim.DecisionReason = reason;
            claim.UpdateDateTime = now;
            claim.UpdateBy = actorUserId;
        }

        return claims.Count;
    }

    // ------------------------------------------------------------------------------------
    // Klaim manual ke jalur PAYROLL (koreksi; PAY-DES-004)
    // ------------------------------------------------------------------------------------

    public Task<PayrollMedicalFeeIntakeResponse> ClaimAsync(PayrollMedicalFeeIntakeRequest request, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!_policy.MedicalFeePayrollPathEnabled)
            throw new PayrollPolicyNotConfirmedException(PolicyNote);

        return PayrollTransactionRunner.RunAsync(_dbContext, PayrollTransactionRunner.RunLockKey(request.PayrollRunId), async () =>
        {
            var run = await _dbContext.PrlPayrollRuns.SingleOrDefaultAsync(x => x.Id == request.PayrollRunId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Payroll run tidak ditemukan.");
            if (run.IsLocked || !PayrollRunStatuses.AcceptsInputs(run.RunStatus))
                throw new PayrollInvalidTransitionException($"Payroll run {run.RunNumber} berstatus {run.RunStatus} dan tidak lagi menerima input.");

            var ids = request.ServiceFeeIds.Distinct().ToList();
            var fees = await _dbContext.MdfServiceFees.AsNoTracking()
                .Include(x => x.Period).Include(x => x.FinanceHandoff)
                .Where(x => ids.Contains(x.Id) && !x.IsDelete)
                .ToDictionaryAsync(x => x.Id, cancellationToken);
            var existingClaims = (await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
                    .Include(x => x.PayrollRunEmployee)
                    .Where(x => !x.IsDelete && x.SourceType == PayrollVariableInputSources.MedicalServiceFee
                        && x.SourceId != null && ids.Contains(x.SourceId.Value)
                        && x.InputStatus != ClaimCancelledStatus && x.InputStatus != ClaimRejectedStatus)
                    .ToListAsync(cancellationToken))
                .GroupBy(x => x.SourceId!.Value).ToDictionary(g => g.Key, g => g.First());
            var payees = await ResolvePayeesAsync(fees.Values.ToList(), cancellationToken);
            var runEmployees = await _dbContext.PrlPayrollRunEmployees
                .Where(x => x.PayrollRunId == run.Id && !x.IsDelete).ToListAsync(cancellationToken);

            var response = new PayrollMedicalFeeIntakeResponse { PayrollRunId = run.Id, RunNumber = run.RunNumber };
            var now = DateTime.UtcNow;
            var accepted = new List<(MdfServiceFee Fee, PrlPayrollRunEmployee Employee, PayrollMedicalFeeIntakeItemResult Result)>();
            foreach (var id in ids)
            {
                var result = new PayrollMedicalFeeIntakeItemResult { ServiceFeeId = id };
                response.Items.Add(result);

                if (!fees.TryGetValue(id, out var fee))
                { Reject(response, result, "Hasil jasa medis tidak ditemukan."); continue; }
                result.FeeNumber = fee.FeeNumber;

                if (existingClaims.TryGetValue(id, out var claim))
                {
                    if (claim.PayrollRunEmployee?.PayrollRunId == run.Id)
                    { result.Outcome = "Idempoten"; result.InputNumber = claim.InputNumber; result.Message = "Sudah diklaim pada run ini."; response.IdempotentCount++; }
                    else Reject(response, result, "Hasil jasa ini sudah diklaim pada payroll run lain (satu sumber hanya satu jalur aktif).");
                    continue;
                }

                var rejection = GetCandidateRejection(fee, now);
                if (rejection is not null)
                { Reject(response, result, rejection); continue; }
                if (!payees.TryGetValue(id, out var payee))
                { Reject(response, result, "Penerima jasa medis tidak ditemukan di HRD."); continue; }
                var runEmployee = runEmployees.FirstOrDefault(e => e.WorkforceProfileId == payee.WorkforceProfileId);
                if (runEmployee is null)
                { Reject(response, result, $"{payee.Name} bukan penerima pada payroll run ini (belum punya profil payroll eligible)."); continue; }

                accepted.Add((fee, runEmployee, result));
            }

            if (accepted.Count > 0)
            {
                // Komponen diperiksa hanya bila ada yang akan diklaim: jasa tidak pernah dibayar tanpa PPh 21 (PAY-DES-003).
                var componentId = await LoadTaxableMedicalFeeComponentIdAsync("sebelum jasa diklaim", cancellationToken);
                var usedNumbers = await LoadUsedClaimNumbersAsync(accepted.Select(a => a.Fee.Id).ToList(), cancellationToken);

                foreach (var (fee, runEmployee, result) in accepted)
                {
                    var input = BuildClaimInput(fee, runEmployee.Id, runEmployee.CurrencyCode, componentId,
                        NextClaimNumber(fee.FeeNumber, usedNumbers), actorUserId, now, request.Notes);
                    _dbContext.PrlPayrollVariableInputs.Add(input);
                    result.Outcome = "Diklaim";
                    result.InputNumber = input.InputNumber;
                    result.Message = "Diklaim ke jalur PAYROLL; masuk penghasilan dan PPh 21 saat run dihitung.";
                    response.ClaimedCount++;
                    response.ClaimedAmount += fee.FinalAmount;
                }

                // Run yang sudah dihitung dimundurkan agar wajib dihitung ulang sebelum diajukan (penjaga hitung ulang).
                if (string.Equals(run.RunStatus, PayrollRunStatuses.Calculated, StringComparison.OrdinalIgnoreCase))
                    run.RunStatus = PayrollRunStatuses.CollectingInput;
                run.UpdateDateTime = now;
                run.UpdateBy = actorUserId;
                await _dbContext.SaveChangesAsync(cancellationToken);
                await _loggerService.AuditAsync(LogCategory, "MedicalFee.Claimed",
                    $"{response.ClaimedCount} hasil jasa medis (Rp {response.ClaimedAmount:N2}) diklaim jalur PAYROLL pada run {run.RunNumber}.",
                    new { run.Id, response.ClaimedCount, response.ClaimedAmount, ActorUserId = actorUserId });
            }
            return response;
        }, cancellationToken);
    }

    private static void Reject(PayrollMedicalFeeIntakeResponse response, PayrollMedicalFeeIntakeItemResult result, string message)
    {
        result.Outcome = "Ditolak";
        result.Message = message;
        response.RejectedCount++;
    }
}

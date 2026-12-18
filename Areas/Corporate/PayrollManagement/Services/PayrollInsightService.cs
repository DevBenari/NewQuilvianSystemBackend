using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Dashboard dan laporan lintas run Payroll. Seluruhnya baca-saja: angka diambil dari hasil run, instruksi pembayaran, input variabel,
/// dan hasil jasa Medical Fee yang sudah tersimpan; tidak ada yang dihitung ulang, ditulis, disahkan, atau dijurnal di sini.
/// </summary>
public sealed class PayrollInsightService
{
    private const int MaxPageSize = 200;
    private const int MaxPendingRuns = 50;
    private const string NoUnit = "Tanpa unit";

    public const string JournalIntegrationNote =
        "Integrasi posting jurnal Payroll ke Accounting belum tersedia (pemetaan akun belum disahkan). Daftar ini hanya rujukan nilai run " +
        "yang sudah disahkan; jurnal final tetap milik Accounting.";

    private const string SourceMedicalFee = "Jasa tenaga medis";
    private const string SourceManualInput = "Insentif, bonus, dan honor";
    private const string SourceSalary = "Gaji dan tunjangan";

    private static readonly string[] ApprovedRunStatuses =
    {
        PayrollRunStatuses.Approved, PayrollRunStatuses.SentToFinance, PayrollRunStatuses.PartiallyPaid,
        PayrollRunStatuses.Paid, PayrollRunStatuses.Posted, PayrollRunStatuses.Closed
    };

    private static readonly string[] EarningComponentTypes = { "Earning", "Benefit" };
    private static readonly string[] RemunerationLineTypes = { "Earning", "Benefit", "Deduction" };

    private readonly ApplicationDbContext _dbContext;

    public PayrollInsightService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // ------------------------------------------------------------------------------------
    // Dashboard
    // ------------------------------------------------------------------------------------

    private sealed record RunRow(
        Guid Id, string RunNumber, string RunStatus, int TotalEmployeeCount, int ErrorEmployeeCount,
        string PeriodCode, int FiscalYear, int PeriodNumber, Guid PayrollPeriodId);

    private sealed record EmployeeRow(
        Guid Id, Guid PayrollRunId, Guid WorkforceProfileId, string? Unit, decimal GrossPay, decimal TotalDeduction, decimal NetPay,
        decimal EmployerContribution);

    public async Task<PayrollDashboardResponse> GetDashboardAsync(
        PayrollDashboardQuery query, bool includeAmounts, bool includeMedicalFee, CancellationToken cancellationToken)
    {
        var fiscalYear = query.FiscalYear ?? DateTime.UtcNow.Year;
        if (query.PayrollPeriodId.HasValue)
        {
            var periodYear = await _dbContext.MstPayrollPeriods.AsNoTracking()
                .Where(p => p.Id == query.PayrollPeriodId.Value)
                .Select(p => (int?)p.FiscalYear)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new KeyNotFoundException("Periode payroll tidak ditemukan.");
            fiscalYear = query.FiscalYear ?? periodYear;
        }

        // Periode terpilih bisa berada di luar tahun tren; keduanya dimuat. Nilai disalin ke lokal agar EF tidak mengevaluasi
        // ".Value" pada periode yang kosong.
        var selectedPeriodId = query.PayrollPeriodId ?? Guid.Empty;
        var runs = await _dbContext.PrlPayrollRuns.AsNoTracking()
            .Where(r => !r.IsDelete
                && r.RunStatus != PayrollRunStatuses.Cancelled
                && r.RunStatus != PayrollRunStatuses.Reversed
                && (r.PayrollPeriod!.FiscalYear == fiscalYear || r.PayrollPeriodId == selectedPeriodId))
            .Select(r => new RunRow(
                r.Id, r.RunNumber, r.RunStatus, r.TotalEmployeeCount, r.ErrorEmployeeCount,
                r.PayrollPeriod!.PayrollPeriodCode, r.PayrollPeriod!.FiscalYear, r.PayrollPeriod!.PeriodNumber, r.PayrollPeriodId))
            .ToListAsync(cancellationToken);

        var runIds = runs.Select(r => r.Id).ToList();
        var employees = await _dbContext.PrlPayrollRunEmployees.AsNoTracking()
            .Where(e => !e.IsDelete && e.IsActive && runIds.Contains(e.PayrollRunId))
            .Select(e => new EmployeeRow(
                e.Id, e.PayrollRunId, e.WorkforceProfileId, e.DepartmentNameSnapshot, e.GrossPay, e.TotalDeduction, e.NetPay,
                e.TotalEmployerInsuranceContribution))
            .ToListAsync(cancellationToken);

        var response = new PayrollDashboardResponse
        {
            AmountsVisible = includeAmounts,
            FiscalYear = fiscalYear,
            UnitOptions = employees.Select(e => UnitName(e.Unit)).Distinct().OrderBy(u => u).ToList()
        };

        var unit = string.IsNullOrWhiteSpace(query.Unit) ? null : query.Unit.Trim();
        if (unit != null)
        {
            employees = employees.Where(e => string.Equals(UnitName(e.Unit), unit, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        var scopedRuns = query.PayrollPeriodId.HasValue
            ? runs.Where(r => r.PayrollPeriodId == query.PayrollPeriodId.Value).ToList()
            : runs.Where(r => r.FiscalYear == fiscalYear).ToList();
        if (unit != null)
        {
            var runsWithUnit = employees.Select(e => e.PayrollRunId).ToHashSet();
            scopedRuns = scopedRuns.Where(r => runsWithUnit.Contains(r.Id)).ToList();
        }

        var scopedRunIds = scopedRuns.Select(r => r.Id).ToHashSet();
        var scopedEmployees = employees.Where(e => scopedRunIds.Contains(e.PayrollRunId)).ToList();

        decimal? Amount(decimal value) => includeAmounts ? value : null;

        response.RunCount = scopedRuns.Count;
        response.EmployeeCount = scopedEmployees.Select(e => e.WorkforceProfileId).Distinct().Count();
        response.GrossPay = Amount(scopedEmployees.Sum(e => e.GrossPay));
        response.TotalDeduction = Amount(scopedEmployees.Sum(e => e.TotalDeduction));
        response.NetPay = Amount(scopedEmployees.Sum(e => e.NetPay));
        response.EmployerContribution = Amount(scopedEmployees.Sum(e => e.EmployerContribution));
        response.ByStatus = scopedRuns
            .GroupBy(r => r.RunStatus)
            .Select(g => new PayrollDashboardStatusResponse { RunStatus = g.Key, RunCount = g.Count() })
            .OrderBy(s => s.RunStatus)
            .ToList();
        response.ByUnit = scopedEmployees
            .GroupBy(e => UnitName(e.Unit))
            .Select(g => new PayrollDashboardUnitResponse
            {
                Unit = g.Key,
                EmployeeCount = g.Select(x => x.WorkforceProfileId).Distinct().Count(),
                GrossPay = Amount(g.Sum(x => x.GrossPay)),
                TotalDeduction = Amount(g.Sum(x => x.TotalDeduction)),
                NetPay = Amount(g.Sum(x => x.NetPay))
            })
            .OrderBy(u => u.Unit)
            .ToList();

        await FillPendingAsync(response, scopedRuns, cancellationToken);

        var approvedIds = scopedRuns.Where(r => ApprovedRunStatuses.Contains(r.RunStatus)).Select(r => r.Id).ToHashSet();
        var approvedEmployeeIds = scopedEmployees.Where(e => approvedIds.Contains(e.PayrollRunId)).Select(e => e.Id).ToList();
        await FillRemunerationAsync(response, approvedEmployeeIds, includeAmounts, includeMedicalFee, cancellationToken);

        var approvedForTrend = runs.Where(r => r.FiscalYear == fiscalYear && ApprovedRunStatuses.Contains(r.RunStatus)).ToList();
        response.Trend = approvedForTrend
            .GroupBy(r => new { r.PeriodCode, r.FiscalYear, r.PeriodNumber })
            .OrderBy(g => g.Key.PeriodNumber).ThenBy(g => g.Key.PeriodCode)
            .Select(g =>
            {
                var ids = g.Select(r => r.Id).ToHashSet();
                var list = employees.Where(e => ids.Contains(e.PayrollRunId)).ToList();
                return new PayrollDashboardTrendResponse
                {
                    PeriodCode = g.Key.PeriodCode,
                    Year = g.Key.FiscalYear,
                    PeriodNumber = g.Key.PeriodNumber,
                    RunCount = g.Count(),
                    EmployeeCount = list.Select(x => x.WorkforceProfileId).Distinct().Count(),
                    GrossPay = Amount(list.Sum(x => x.GrossPay)),
                    NetPay = Amount(list.Sum(x => x.NetPay)),
                    EmployerContribution = Amount(list.Sum(x => x.EmployerContribution))
                };
            })
            .ToList();

        return response;
    }

    private async Task FillPendingAsync(PayrollDashboardResponse response, List<RunRow> scopedRuns, CancellationToken cancellationToken)
    {
        var runIds = scopedRuns.Select(r => r.Id).ToList();
        var waitingVariableInputs = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .CountAsync(v => !v.IsDelete
                && v.InputStatus == PayrollManualInputStatuses.Submitted
                && runIds.Contains(v.PayrollRunEmployee!.PayrollRunId), cancellationToken);
        var waitingReversals = await _dbContext.PrlPayrollReversals.AsNoTracking()
            .CountAsync(v => !v.IsDelete
                && v.ReversalStatus == PayrollReversalStatuses.Requested
                && runIds.Contains(v.PayrollRunId), cancellationToken);
        var failedPayments = await _dbContext.PrlPayrollPayments.AsNoTracking()
            .CountAsync(p => !p.IsDelete
                && p.PaymentStatus == PayrollPaymentStatuses.Failed
                && runIds.Contains(p.PayrollRunId), cancellationToken);

        var notSubmitted = new[] { PayrollRunStatuses.Draft, PayrollRunStatuses.CollectingInput, PayrollRunStatuses.Calculated };
        response.Pending = new List<PayrollDashboardPendingResponse>
        {
            Pending("NOT_SUBMITTED", "Run belum diajukan", scopedRuns.Count(r => notSubmitted.Contains(r.RunStatus))),
            Pending("WAITING_APPROVAL", "Run menunggu persetujuan", scopedRuns.Count(r => r.RunStatus == PayrollRunStatuses.Submitted)),
            Pending("RUN_WITH_ERROR", "Run dengan pegawai gagal dihitung", scopedRuns.Count(r => r.ErrorEmployeeCount > 0)),
            Pending("VARIABLE_INPUT", "Input variabel menunggu persetujuan", waitingVariableInputs),
            Pending("REVERSAL", "Pembalikan menunggu persetujuan", waitingReversals),
            Pending("PAYMENT_FAILED", "Instruksi pembayaran gagal", failedPayments)
        };

        response.PendingRuns = scopedRuns
            .Where(r => notSubmitted.Contains(r.RunStatus) || r.RunStatus == PayrollRunStatuses.Submitted || r.ErrorEmployeeCount > 0)
            .OrderByDescending(r => r.FiscalYear).ThenByDescending(r => r.PeriodNumber).ThenBy(r => r.RunNumber)
            .Take(MaxPendingRuns)
            .Select(r => new PayrollDashboardRunResponse
            {
                PayrollRunId = r.Id,
                RunNumber = r.RunNumber,
                PeriodCode = r.PeriodCode,
                RunStatus = r.RunStatus,
                TotalEmployeeCount = r.TotalEmployeeCount,
                ErrorEmployeeCount = r.ErrorEmployeeCount
            })
            .ToList();
    }

    private static PayrollDashboardPendingResponse Pending(string code, string label, int count) =>
        new() { Code = code, Label = label, Count = count };

    private async Task FillRemunerationAsync(
        PayrollDashboardResponse response, List<Guid> runEmployeeIds, bool includeAmounts, bool includeMedicalFee,
        CancellationToken cancellationToken)
    {
        if (runEmployeeIds.Count == 0)
        {
            response.RemunerationTotal = includeAmounts ? 0m : null;
            return;
        }

        var lines = await LoadEarningLinesAsync(runEmployeeIds, cancellationToken);
        var rows = lines
            .GroupBy(c => new { c.SourceType, c.ComponentName })
            .Select(g => new
            {
                g.Key.SourceType,
                ComponentNameSnapshot = g.Key.ComponentName,
                EmployeeCount = g.Select(x => x.PayrollRunEmployeeId).Distinct().Count(),
                Amount = g.Sum(x => x.Amount)
            })
            .ToList();

        response.Remuneration = rows
            .GroupBy(r => new { Source = SourceName(r.SourceType), r.ComponentNameSnapshot })
            .Select(g => new PayrollDashboardRemunerationResponse
            {
                Source = g.Key.Source,
                ComponentName = g.Key.ComponentNameSnapshot,
                EmployeeCount = g.Sum(x => x.EmployeeCount),
                // Baris sumber "Jasa tenaga medis" disembunyikan tanpa ViewMedicalFeeAmount (null, bukan nol).
                Amount = includeAmounts && (includeMedicalFee || g.Key.Source != SourceMedicalFee) ? g.Sum(x => x.Amount) : null
            })
            .OrderBy(r => r.Source).ThenBy(r => r.ComponentName)
            .ToList();
        response.RemunerationTotal = includeAmounts ? rows.Sum(r => r.Amount) : null;
    }

    // ------------------------------------------------------------------------------------
    // Lembur dan input manual
    // ------------------------------------------------------------------------------------

    public async Task<PagedResult<PayrollOvertimeRecapItemResponse>> GetOvertimeRecapAsync(
        PayrollInsightPagedQuery query, bool includeAmounts, CancellationToken cancellationToken)
    {
        var (pageNumber, pageSize) = Page(query.PageNumber, query.PageSize);
        var inputs = _dbContext.PrlPayrollOvertimeInputs.AsNoTracking()
            .Where(o => !o.IsDelete && o.IsActive
                && !o.PayrollRunEmployee!.IsDelete
                && !o.PayrollRunEmployee!.PayrollRun!.IsDelete
                && o.PayrollRunEmployee!.PayrollRun!.RunStatus != PayrollRunStatuses.Cancelled
                && o.PayrollRunEmployee!.PayrollRun!.RunStatus != PayrollRunStatuses.Reversed);
        if (query.PayrollPeriodId.HasValue)
            inputs = inputs.Where(o => o.PayrollRunEmployee!.PayrollRun!.PayrollPeriodId == query.PayrollPeriodId.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            inputs = inputs.Where(o => EF.Functions.ILike(o.PayrollRunEmployee!.EmployeeNameSnapshot, term));
        }

        var rows = await inputs
            .Select(o => new
            {
                o.PayrollRunEmployeeId,
                o.PayrollRunEmployee!.PayrollRunId,
                o.PayrollRunEmployee!.PayrollRun!.RunNumber,
                o.PayrollRunEmployee!.PayrollRun!.RunStatus,
                o.PayrollRunEmployee!.EmployeeNumberSnapshot,
                o.PayrollRunEmployee!.EmployeeNameSnapshot,
                o.PayrollRunEmployee!.DepartmentNameSnapshot,
                o.OvertimeDate,
                o.ApprovedMinutes,
                o.VerifiedMinutes,
                o.OvertimeAmount
            })
            .ToListAsync(cancellationToken);

        var grouped = rows
            .GroupBy(r => r.PayrollRunEmployeeId)
            .Select(g =>
            {
                var first = g.First();
                return new PayrollOvertimeRecapItemResponse
                {
                    PayrollRunEmployeeId = g.Key,
                    PayrollRunId = first.PayrollRunId,
                    RunNumber = first.RunNumber,
                    RunStatus = first.RunStatus,
                    EmployeeNumber = first.EmployeeNumberSnapshot,
                    EmployeeName = first.EmployeeNameSnapshot,
                    Unit = first.DepartmentNameSnapshot,
                    OvertimeDays = g.Select(x => x.OvertimeDate).Distinct().Count(),
                    ApprovedMinutes = g.Sum(x => x.ApprovedMinutes),
                    VerifiedMinutes = g.Sum(x => x.VerifiedMinutes),
                    Amount = includeAmounts ? g.Sum(x => x.OvertimeAmount) : null
                };
            })
            .OrderByDescending(r => r.RunNumber).ThenBy(r => r.EmployeeName)
            .ToList();

        return ToPaged(grouped.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList(), grouped.Count, pageNumber, pageSize);
    }

    public async Task<PagedResult<PayrollManualInputReportItemResponse>> GetManualInputsAsync(
        PayrollManualInputReportQuery query, bool includeAmounts, CancellationToken cancellationToken)
    {
        var (pageNumber, pageSize) = Page(query.PageNumber, query.PageSize);
        var inputs = _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .Where(v => !v.IsDelete
                && v.SourceType == PayrollVariableInputSources.ManualInput
                && !v.PayrollRunEmployee!.IsDelete
                && !v.PayrollRunEmployee!.PayrollRun!.IsDelete);
        if (!string.IsNullOrWhiteSpace(query.InputType))
        {
            var inputType = query.InputType.Trim();
            inputs = inputs.Where(v => v.InputType == inputType);
        }
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            var status = query.Status.Trim();
            inputs = inputs.Where(v => v.InputStatus == status);
        }
        if (query.PayrollPeriodId.HasValue)
            inputs = inputs.Where(v => v.PayrollRunEmployee!.PayrollRun!.PayrollPeriodId == query.PayrollPeriodId.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            inputs = inputs.Where(v => EF.Functions.ILike(v.PayrollRunEmployee!.EmployeeNameSnapshot, term)
                || EF.Functions.ILike(v.InputNumber, term));
        }

        var total = await inputs.CountAsync(cancellationToken);
        var items = await inputs
            .OrderByDescending(v => v.InputDate).ThenBy(v => v.InputNumber)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(v => new PayrollManualInputReportItemResponse
            {
                Id = v.Id,
                PayrollRunId = v.PayrollRunEmployee!.PayrollRunId,
                RunNumber = v.PayrollRunEmployee!.PayrollRun!.RunNumber,
                InputNumber = v.InputNumber,
                InputDate = v.InputDate,
                InputType = v.InputType,
                InputStatus = v.InputStatus,
                EmployeeNumber = v.PayrollRunEmployee!.EmployeeNumberSnapshot,
                EmployeeName = v.PayrollRunEmployee!.EmployeeNameSnapshot,
                ComponentName = v.PayrollComponent!.PayrollComponentName,
                ComponentType = v.PayrollComponent!.ComponentType,
                Amount = v.Amount,
                Notes = v.Notes
            })
            .ToListAsync(cancellationToken);

        if (!includeAmounts)
        {
            items.ForEach(i => i.Amount = null);
        }

        return ToPaged(items, total, pageNumber, pageSize);
    }

    // ------------------------------------------------------------------------------------
    // Jasa tenaga medis (hasil Medical Fee, baca-saja)
    // ------------------------------------------------------------------------------------

    /// <summary>Hanya hasil jasa yang sudah disetujui Medical Fee; perhitungan, review, dan approval tetap milik Medical Fee.</summary>
    private async Task<IQueryable<MdfServiceFee>> ServiceFeesAsync(
        PayrollServiceFeeReportQuery query, CancellationToken cancellationToken)
    {
        var fees = _dbContext.MdfServiceFees.AsNoTracking()
            .Where(f => !f.IsDelete
                && (f.Status == MdfServiceFeeStatuses.Approved || f.Status == MdfServiceFeeStatuses.HandedOff));

        if (!string.IsNullOrWhiteSpace(query.PeriodCode))
        {
            var code = query.PeriodCode.Trim();
            fees = fees.Where(f => f.Period!.PeriodCode == code);
        }
        if (!string.IsNullOrWhiteSpace(query.PayeeType))
        {
            var payeeType = query.PayeeType.Trim();
            fees = fees.Where(f => f.PayeeType == payeeType);
        }

        var route = string.IsNullOrWhiteSpace(query.Route) ? MdfPaymentRoutes.Payroll : query.Route.Trim().ToUpperInvariant();
        if (route == MdfPaymentRoutes.Payroll)
            fees = fees.Where(f => f.PaymentRoute == MdfPaymentRoutes.Payroll || f.PaymentRoute == MdfPaymentRoutes.Held);
        else if (route == MdfPaymentRoutes.FinanceAp)
            fees = fees.Where(f => f.PaymentRoute == MdfPaymentRoutes.FinanceAp);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            var doctorIds = await _dbContext.MstDoctors.AsNoTracking()
                .Where(d => EF.Functions.ILike(d.FullName, term))
                .Select(d => d.Id)
                .ToListAsync(cancellationToken);
            var workforceIds = await _dbContext.MstWorkforceProfiles.AsNoTracking()
                .Where(w => EF.Functions.ILike(w.DisplayName, term))
                .Select(w => w.Id)
                .ToListAsync(cancellationToken);
            fees = fees.Where(f => EF.Functions.ILike(f.FeeNumber, term)
                || (f.PayeeType == MdfPayeeTypes.Doctor && doctorIds.Contains(f.PayeeReferenceId))
                || (f.PayeeType == MdfPayeeTypes.Workforce && workforceIds.Contains(f.PayeeReferenceId)));
        }

        return fees;
    }

    private Task<List<string>> ServiceFeePeriodOptionsAsync(CancellationToken cancellationToken) =>
        _dbContext.MdfFeePeriods.AsNoTracking()
            .Where(p => !p.IsDelete)
            .OrderByDescending(p => p.PeriodStart)
            .Select(p => p.PeriodCode)
            .ToListAsync(cancellationToken);

    private async Task<Dictionary<Guid, string>> PayeeNamesAsync(
        IReadOnlyCollection<(string PayeeType, Guid Id)> payees, CancellationToken cancellationToken)
    {
        var doctorIds = payees.Where(p => p.PayeeType == MdfPayeeTypes.Doctor).Select(p => p.Id).Distinct().ToList();
        var workforceIds = payees.Where(p => p.PayeeType == MdfPayeeTypes.Workforce).Select(p => p.Id).Distinct().ToList();
        var names = new Dictionary<Guid, string>();

        var doctors = await _dbContext.MstDoctors.AsNoTracking()
            .Where(d => doctorIds.Contains(d.Id))
            .Select(d => new { d.Id, d.FullName })
            .ToListAsync(cancellationToken);
        foreach (var d in doctors) names[d.Id] = d.FullName;

        var workforce = await _dbContext.MstWorkforceProfiles.AsNoTracking()
            .Where(w => workforceIds.Contains(w.Id))
            .Select(w => new { w.Id, w.DisplayName })
            .ToListAsync(cancellationToken);
        foreach (var w in workforce) names[w.Id] = w.DisplayName;

        return names;
    }

    public async Task<PayrollServiceFeeReportResponse> GetServiceFeesAsync(
        PayrollServiceFeeReportQuery query, CancellationToken cancellationToken)
    {
        var (pageNumber, pageSize) = Page(query.PageNumber, query.PageSize);
        var fees = await ServiceFeesAsync(query, cancellationToken);

        var summaryRows = await fees
            .GroupBy(f => new { f.PaymentRoute, f.PayeeType })
            .Select(g => new { g.Key.PaymentRoute, g.Key.PayeeType, Count = g.Count(), Amount = g.Sum(x => x.FinalAmount) })
            .ToListAsync(cancellationToken);
        var total = summaryRows.Sum(s => s.Count);

        var page = await fees
            .OrderByDescending(f => f.Period!.PeriodStart).ThenBy(f => f.FeeNumber)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(f => new
            {
                f.Id,
                f.FeeNumber,
                f.Period!.PeriodCode,
                f.PayeeType,
                f.PayeeReferenceId,
                f.Status,
                f.PaymentRoute,
                ServiceCount = f.Details.Count(d => !d.IsDelete),
                f.GrossAmount,
                f.AdjustmentAmount,
                f.FinalAmount
            })
            .ToListAsync(cancellationToken);

        var names = await PayeeNamesAsync(page.Select(f => (f.PayeeType, f.PayeeReferenceId)).ToList(), cancellationToken);
        var feeIds = page.Select(f => f.Id).ToList();
        var claims = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .Where(v => !v.IsDelete
                && v.SourceType == PayrollVariableInputSources.MedicalServiceFee
                && v.SourceId != null && feeIds.Contains(v.SourceId.Value)
                && v.InputStatus != PayrollManualInputStatuses.Cancelled
                && v.InputStatus != PayrollManualInputStatuses.Rejected)
            .Select(v => new { FeeId = v.SourceId!.Value, v.PayrollRunEmployee!.PayrollRun!.RunNumber })
            .ToListAsync(cancellationToken);
        var claimByFee = claims.GroupBy(c => c.FeeId).ToDictionary(g => g.Key, g => g.First().RunNumber);

        return new PayrollServiceFeeReportResponse
        {
            PeriodOptions = await ServiceFeePeriodOptionsAsync(cancellationToken),
            Summary = summaryRows
                .Select(s => new PayrollServiceFeeSummaryResponse
                {
                    Route = s.PaymentRoute ?? string.Empty,
                    PayeeType = s.PayeeType,
                    FeeCount = s.Count,
                    FinalAmount = s.Amount
                })
                .OrderBy(s => s.Route).ThenBy(s => s.PayeeType)
                .ToList(),
            Result = ToPaged(
                page.Select(f => new PayrollServiceFeeItemResponse
                {
                    ServiceFeeId = f.Id,
                    FeeNumber = f.FeeNumber,
                    PeriodCode = f.PeriodCode,
                    PayeeType = f.PayeeType,
                    PayeeName = names.GetValueOrDefault(f.PayeeReferenceId, string.Empty),
                    FeeStatus = f.Status,
                    PaymentRoute = f.PaymentRoute,
                    ServiceCount = f.ServiceCount,
                    GrossAmount = f.GrossAmount,
                    AdjustmentAmount = f.AdjustmentAmount,
                    FinalAmount = f.FinalAmount,
                    ClaimRunNumber = claimByFee.GetValueOrDefault(f.Id)
                }).ToList(),
                total, pageNumber, pageSize)
        };
    }

    public async Task<PayrollServiceFeeLineReportResponse> GetServiceFeeLinesAsync(
        PayrollServiceFeeReportQuery query, CancellationToken cancellationToken)
    {
        var (pageNumber, pageSize) = Page(query.PageNumber, query.PageSize);
        var feeIds = (await ServiceFeesAsync(query, cancellationToken)).Select(f => f.Id);
        var details = _dbContext.MdfServiceFeeDetails.AsNoTracking()
            .Where(d => !d.IsDelete && feeIds.Contains(d.ServiceFeeId));
        if (!string.IsNullOrWhiteSpace(query.SourceDomain))
        {
            var domain = query.SourceDomain.Trim().ToUpperInvariant();
            details = details.Where(d => d.SourceDomain == domain);
        }

        var total = await details.CountAsync(cancellationToken);
        var page = await details
            .OrderByDescending(d => d.ServiceDate).ThenBy(d => d.ServiceFee!.FeeNumber).ThenBy(d => d.Id)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(d => new
            {
                d.Id,
                d.ServiceFee!.FeeNumber,
                d.ServiceFee!.Period!.PeriodCode,
                d.ServiceFee!.Status,
                d.ServiceFee!.PayeeType,
                d.ServiceFee!.PayeeReferenceId,
                d.Role!.RoleName,
                d.SourceDomain,
                d.SourceDetailId,
                d.ServiceDate,
                d.BaseAmount,
                d.SharingPercentage,
                d.CalculatedAmount
            })
            .ToListAsync(cancellationToken);
        var names = await PayeeNamesAsync(page.Select(d => (d.PayeeType, d.PayeeReferenceId)).ToList(), cancellationToken);

        return new PayrollServiceFeeLineReportResponse
        {
            PeriodOptions = await ServiceFeePeriodOptionsAsync(cancellationToken),
            Result = ToPaged(
                page.Select(d => new PayrollServiceFeeLineResponse
                {
                    Id = d.Id,
                    FeeNumber = d.FeeNumber,
                    PeriodCode = d.PeriodCode,
                    FeeStatus = d.Status,
                    PayeeType = d.PayeeType,
                    PayeeName = names.GetValueOrDefault(d.PayeeReferenceId, string.Empty),
                    RoleName = d.RoleName,
                    SourceDomain = d.SourceDomain,
                    SourceDetailId = d.SourceDetailId,
                    ServiceDate = d.ServiceDate,
                    BaseAmount = d.BaseAmount,
                    SharingPercentage = d.SharingPercentage,
                    CalculatedAmount = d.CalculatedAmount
                }).ToList(),
                total, pageNumber, pageSize)
        };
    }

    // ------------------------------------------------------------------------------------
    // Rincian remunerasi, pembayaran, rujukan jurnal
    // ------------------------------------------------------------------------------------

    public async Task<PagedResult<PayrollRemunerationDetailItemResponse>> GetRemunerationDetailsAsync(
        PayrollInsightPagedQuery query, bool includeMedicalFee, CancellationToken cancellationToken)
    {
        var (pageNumber, pageSize) = Page(query.PageNumber, query.PageSize);
        var employees = _dbContext.PrlPayrollRunEmployees.AsNoTracking()
            .Where(e => !e.IsDelete && e.IsActive
                && !e.PayrollRun!.IsDelete
                && ApprovedRunStatuses.Contains(e.PayrollRun!.RunStatus));
        if (query.PayrollPeriodId.HasValue)
            employees = employees.Where(e => e.PayrollRun!.PayrollPeriodId == query.PayrollPeriodId.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            employees = employees.Where(e => EF.Functions.ILike(e.EmployeeNameSnapshot, term));
        }

        var total = await employees.CountAsync(cancellationToken);
        var page = await employees
            .OrderByDescending(e => e.PayrollRun!.RunNumber).ThenBy(e => e.EmployeeNameSnapshot)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(e => new PayrollRemunerationDetailItemResponse
            {
                PayrollRunEmployeeId = e.Id,
                RunNumber = e.PayrollRun!.RunNumber,
                PeriodCode = e.PayrollRun!.PayrollPeriod!.PayrollPeriodCode,
                EmployeeNumber = e.EmployeeNumberSnapshot,
                EmployeeName = e.EmployeeNameSnapshot,
                Unit = e.DepartmentNameSnapshot,
                GrossPay = e.GrossPay,
                TotalDeduction = e.TotalDeduction,
                NetPay = e.NetPay
            })
            .ToListAsync(cancellationToken);

        var ids = page.Select(e => e.PayrollRunEmployeeId).ToList();
        var components = await LoadEarningLinesAsync(ids, cancellationToken);

        foreach (var item in page)
        {
            var mine = components.Where(c => c.PayrollRunEmployeeId == item.PayrollRunEmployeeId).ToList();
            var medicalFee = mine.Where(c => c.SourceType == PayrollVariableInputSources.MedicalServiceFee
                || c.SourceType == PayrollVariableInputSources.MedicalFeeCorrection).Sum(c => c.Amount);
            // Kolom jasa medis butuh izin tersendiri. Bruto dan bersih tetap memuatnya (bagian penghasilan individual).
            item.MedicalServiceFee = includeMedicalFee ? medicalFee : null;
            item.IncentiveAndBonus = mine.Where(c => c.SourceType == PayrollVariableInputSources.ManualInput).Sum(c => c.Amount);
            item.SalaryAndAllowance = mine.Sum(c => c.Amount) - medicalFee - item.IncentiveAndBonus;
        }

        return ToPaged(page, total, pageNumber, pageSize);
    }

    public async Task<PayrollPaymentReportResponse> GetPaymentsAsync(
        PayrollInsightPagedQuery query, CancellationToken cancellationToken)
    {
        var (pageNumber, pageSize) = Page(query.PageNumber, query.PageSize);
        var payments = _dbContext.PrlPayrollPayments.AsNoTracking()
            .Where(p => !p.IsDelete && !p.PayrollRun!.IsDelete);
        if (query.PayrollPeriodId.HasValue)
            payments = payments.Where(p => p.PayrollRun!.PayrollPeriodId == query.PayrollPeriodId.Value);
        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            var status = query.Status.Trim();
            payments = payments.Where(p => p.PaymentStatus == status);
        }
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            payments = payments.Where(p => EF.Functions.ILike(p.PaymentNumber, term)
                || (p.PayeeNameSnapshot != null && EF.Functions.ILike(p.PayeeNameSnapshot, term)));
        }

        var summary = await payments
            .GroupBy(p => p.PaymentStatus)
            .Select(g => new PayrollPaymentStatusSummaryResponse
            {
                PaymentStatus = g.Key,
                Count = g.Count(),
                Amount = g.Sum(x => x.PaymentAmount)
            })
            .ToListAsync(cancellationToken);
        var total = summary.Sum(s => s.Count);

        var rows = await payments
            .OrderByDescending(p => p.CreateDateTime).ThenBy(p => p.PaymentNumber)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(p => new
            {
                p.Id,
                p.PayrollRunId,
                p.PayrollRun!.RunNumber,
                p.PayrollRun!.PayrollPeriod!.PayrollPeriodCode,
                p.PaymentNumber,
                p.PaymentStatus,
                p.PayeeNameSnapshot,
                p.BankNameSnapshot,
                p.BankAccountNumberSnapshot,
                p.PaymentAmount,
                p.ReversedAmount,
                p.NetPaidAmount,
                p.PaymentReferenceNumber,
                p.ScheduledPaymentAt,
                p.PaidAt
            })
            .ToListAsync(cancellationToken);

        return new PayrollPaymentReportResponse
        {
            Summary = summary.OrderBy(s => s.PaymentStatus).ToList(),
            Result = ToPaged(
                rows.Select(p => new PayrollPaymentReportItemResponse
                {
                    PaymentId = p.Id,
                    PayrollRunId = p.PayrollRunId,
                    RunNumber = p.RunNumber,
                    PeriodCode = p.PayrollPeriodCode,
                    PaymentNumber = p.PaymentNumber,
                    PaymentStatus = p.PaymentStatus,
                    PayeeName = p.PayeeNameSnapshot,
                    BankName = p.BankNameSnapshot,
                    BankAccountMasked = MaskAccount(p.BankAccountNumberSnapshot),
                    PaymentAmount = p.PaymentAmount,
                    ReversedAmount = p.ReversedAmount,
                    NetPaidAmount = p.NetPaidAmount,
                    PaymentReferenceNumber = p.PaymentReferenceNumber,
                    ScheduledPaymentAt = p.ScheduledPaymentAt,
                    PaidAt = p.PaidAt
                }).ToList(),
                total, pageNumber, pageSize)
        };
    }

    public async Task<PayrollJournalReferenceResponse> GetJournalReferencesAsync(
        PayrollInsightPagedQuery query, CancellationToken cancellationToken)
    {
        var (pageNumber, pageSize) = Page(query.PageNumber, query.PageSize);
        var runs = _dbContext.PrlPayrollRuns.AsNoTracking()
            .Where(r => !r.IsDelete && ApprovedRunStatuses.Contains(r.RunStatus));
        if (query.PayrollPeriodId.HasValue) runs = runs.Where(r => r.PayrollPeriodId == query.PayrollPeriodId.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            runs = runs.Where(r => EF.Functions.ILike(r.RunNumber, term));
        }

        var total = await runs.CountAsync(cancellationToken);
        var items = await runs
            .OrderByDescending(r => r.ApprovedAt).ThenBy(r => r.RunNumber)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(r => new PayrollJournalReferenceItemResponse
            {
                PayrollRunId = r.Id,
                RunNumber = r.RunNumber,
                PeriodCode = r.PayrollPeriod!.PayrollPeriodCode,
                RunStatus = r.RunStatus,
                GrossPay = r.TotalGrossPay,
                NetPay = r.TotalNetPay,
                EmployerContribution = r.TotalEmployerContribution,
                GlHeaderId = r.GlHeaderId,
                PostedAt = r.PostedAt
            })
            .ToListAsync(cancellationToken);

        return new PayrollJournalReferenceResponse
        {
            IntegrationNote = JournalIntegrationNote,
            Result = ToPaged(items, total, pageNumber, pageSize)
        };
    }

    // ------------------------------------------------------------------------------------
    // Pembantu
    // ------------------------------------------------------------------------------------

    private static (int PageNumber, int PageSize) Page(int pageNumber, int pageSize) =>
        (pageNumber > 0 ? pageNumber : 1, pageSize > 0 && pageSize <= MaxPageSize ? pageSize : 25);

    private static PagedResult<T> ToPaged<T>(List<T> items, int total, int pageNumber, int pageSize) => new()
    {
        PageNumber = pageNumber,
        PageSize = pageSize,
        TotalData = total,
        TotalPage = (int)Math.Ceiling(total / (double)pageSize),
        Items = items
    };

    private sealed record EarningLine(
        Guid PayrollRunEmployeeId, string SourceType, string? InputType, string ComponentType, string ComponentName, decimal Amount);

    private Task<List<EarningLine>> LoadEarningLinesAsync(
        IReadOnlyCollection<Guid> runEmployeeIds, CancellationToken cancellationToken) =>
        LoadRunLinesAsync(runEmployeeIds, EarningComponentTypes, cancellationToken);

    /// <summary>
    /// Baris hasil run beserta sumber aslinya. Mesin hitung menyimpan baris input variabel dengan SourceType
    /// "VariableInput"; sumber sebenarnya (jasa medis, input manual) dibaca dari input variabel yang ditunjuk SourceId.
    /// </summary>
    private async Task<List<EarningLine>> LoadRunLinesAsync(
        IReadOnlyCollection<Guid> runEmployeeIds, string[] componentTypes, CancellationToken cancellationToken)
    {
        var rows = await (
            from c in _dbContext.PrlPayrollEmployeeComponents.AsNoTracking()
            where !c.IsDelete && c.IsActive
                && runEmployeeIds.Contains(c.PayrollRunEmployeeId)
                && componentTypes.Contains(c.ComponentTypeSnapshot)
            join v in _dbContext.PrlPayrollVariableInputs.AsNoTracking() on c.SourceId equals (Guid?)v.Id into inputs
            from input in inputs.DefaultIfEmpty()
            select new
            {
                c.PayrollRunEmployeeId,
                c.SourceType,
                InputSourceType = input == null ? null : input.SourceType,
                InputType = input == null ? null : input.InputType,
                c.ComponentTypeSnapshot,
                c.ComponentNameSnapshot,
                c.Amount
            }).ToListAsync(cancellationToken);

        return rows
            .Select(x => new EarningLine(
                x.PayrollRunEmployeeId,
                x.SourceType == PayrollEngineComponentSources.VariableInput ? x.InputSourceType ?? x.SourceType : x.SourceType,
                x.InputType,
                x.ComponentTypeSnapshot,
                x.ComponentNameSnapshot,
                x.Amount))
            .ToList();
    }

    // ------------------------------------------------------------------------------------
    // Persetujuan Remunerasi (baca-saja; keputusannya tetap di Persetujuan Payroll)
    // ------------------------------------------------------------------------------------

    public async Task<PagedResult<PayrollRemunerationApprovalItemResponse>> GetRemunerationApprovalsAsync(
        PayrollInsightPagedQuery query, bool includeMedicalFee, CancellationToken cancellationToken)
    {
        var (pageNumber, pageSize) = Page(query.PageNumber, query.PageSize);
        var runs = _dbContext.PrlPayrollRuns.AsNoTracking()
            .Where(r => !r.IsDelete && r.RunStatus == PayrollRunStatuses.Submitted);
        if (query.PayrollPeriodId.HasValue)
            runs = runs.Where(r => r.PayrollPeriodId == query.PayrollPeriodId.Value);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = $"%{query.Search.Trim()}%";
            runs = runs.Where(r => EF.Functions.ILike(r.RunNumber, term));
        }

        var total = await runs.CountAsync(cancellationToken);
        var page = await runs
            .OrderBy(r => r.SubmittedAt).ThenBy(r => r.RunNumber)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(r => new PayrollRemunerationApprovalItemResponse
            {
                PayrollRunId = r.Id,
                RunNumber = r.RunNumber,
                PeriodCode = r.PayrollPeriod!.PayrollPeriodCode,
                SubmittedAt = r.SubmittedAt
            })
            .ToListAsync(cancellationToken);

        foreach (var item in page)
        {
            var employees = await _dbContext.PrlPayrollRunEmployees.AsNoTracking()
                .Where(e => e.PayrollRunId == item.PayrollRunId && !e.IsDelete && e.IsActive)
                .Select(e => new { e.Id, e.GrossPay, e.TotalDeduction, e.NetPay })
                .ToListAsync(cancellationToken);
            var ids = employees.Select(e => e.Id).ToList();
            var lines = await LoadRunLinesAsync(ids, RemunerationLineTypes, cancellationToken);
            var earnings = lines.Where(c => c.ComponentType != "Deduction").ToList();
            var adjustments = lines.Where(c => c.InputType == PayrollManualInputTypes.RemunerationAdjustment).ToList();

            item.EmployeeCount = employees.Count;
            item.GrossPay = employees.Sum(e => e.GrossPay);
            item.TotalDeduction = employees.Sum(e => e.TotalDeduction);
            item.NetPay = employees.Sum(e => e.NetPay);
            item.AdjustmentAddition = adjustments.Where(a => a.ComponentType != "Deduction").Sum(a => a.Amount);
            item.AdjustmentDeduction = adjustments.Where(a => a.ComponentType == "Deduction").Sum(a => a.Amount);
            // Rumus memakai nilai sebenarnya; yang dikirim ke pemanggil hanya bila ia memegang ViewMedicalFeeAmount (INT-SAFE F-1).
            var medicalFeeAmount = earnings.Where(c => c.SourceType == PayrollVariableInputSources.MedicalServiceFee
                || c.SourceType == PayrollVariableInputSources.MedicalFeeCorrection).Sum(c => c.Amount);
            item.MedicalServiceFee = includeMedicalFee ? medicalFeeAmount : null;
            // Penyesuaian penambah ikut tersimpan sebagai input manual; dipisah supaya tidak dihitung dua kali pada kolom insentif.
            item.IncentiveAndBonus = earnings.Where(c => c.SourceType == PayrollVariableInputSources.ManualInput).Sum(c => c.Amount)
                - item.AdjustmentAddition;
            item.SalaryAndAllowance = earnings.Sum(c => c.Amount)
                - medicalFeeAmount - item.IncentiveAndBonus - item.AdjustmentAddition;
        }

        return ToPaged(page, total, pageNumber, pageSize);
    }

    private static string UnitName(string? unit) => string.IsNullOrWhiteSpace(unit) ? NoUnit : unit;

    private static string SourceName(string sourceType) => sourceType switch
    {
        PayrollVariableInputSources.MedicalServiceFee or PayrollVariableInputSources.MedicalFeeCorrection => SourceMedicalFee,
        PayrollVariableInputSources.ManualInput => SourceManualInput,
        _ => SourceSalary
    };

    private static string? MaskAccount(string? accountNumber)
    {
        if (string.IsNullOrWhiteSpace(accountNumber)) return null;
        var trimmed = accountNumber.Trim();
        return trimmed.Length <= 4 ? "****" : $"****{trimmed[^4..]}";
    }
}

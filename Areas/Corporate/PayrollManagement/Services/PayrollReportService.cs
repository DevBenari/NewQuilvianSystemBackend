using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Repositories;
using System.Text.Json;

namespace QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;

/// <summary>
/// Rekap dan rekonsiliasi penggajian (PAY-BE-10). MURNI BACA.
///
/// Rekap: agregat per periode/kategori penerima/pusat biaya/komponen. Tidak ada gaji per orang; nominal agregat hanya dikirim bila
/// pemanggil berwenang ViewAmount, sehingga rekap tidak membocorkan data gaji.
/// Rekonsiliasi: memeriksa bahwa total run = rincian penerima = rincian komponen = instruksi pembayaran = hasil bank = potongan piutang
/// di Finance, dan melaporkan apa adanya bahwa event Accounting untuk Payroll BELUM tersedia (mapping COA belum disahkan,
/// NEEDS CONFIRMATION). Tidak ada jurnal yang dibuat atau diposting dari sini.
/// </summary>
public sealed class PayrollReportService
{
    private const decimal Tolerance = 0.01m;
    private const int MaxDetails = 20;
    private const string InstallmentComponentCode = "FINANCE_INSTALLMENT_DEDUCTION";
    private const string PersonEmployee = "Karyawan";
    private const string PersonDoctor = "Dokter";

    private readonly ApplicationDbContext _dbContext;

    public PayrollReportService(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // ------------------------------------------------------------------------------------
    // Rekap
    // ------------------------------------------------------------------------------------

    public async Task<PayrollRecapResponse> GetRecapAsync(PayrollRecapQuery query, bool includeAmounts, CancellationToken cancellationToken)
    {
        var runQuery = _dbContext.PrlPayrollRuns.AsNoTracking().Include(x => x.PayrollPeriod)
            .Where(x => !x.IsDelete && x.RunStatus != PayrollRunStatuses.Cancelled && x.RunStatus != PayrollRunStatuses.Reversed);
        if (query.PayrollRunId.HasValue) runQuery = runQuery.Where(x => x.Id == query.PayrollRunId.Value);
        if (query.PayrollPeriodId.HasValue) runQuery = runQuery.Where(x => x.PayrollPeriodId == query.PayrollPeriodId.Value);
        var runs = await runQuery.OrderByDescending(x => x.CreateDateTime).ToListAsync(cancellationToken);
        var runIds = runs.Select(r => r.Id).ToList();

        var employeeQuery = _dbContext.PrlPayrollRunEmployees.AsNoTracking()
            .Where(e => !e.IsDelete && runIds.Contains(e.PayrollRunId));
        if (query.CostCenterId.HasValue) employeeQuery = employeeQuery.Where(e => e.CostCenterId == query.CostCenterId.Value);
        var employees = await employeeQuery
            .Select(e => new { e.Id, e.PayrollRunId, e.EmployeeId, e.CostCenterId, e.GrossPay, e.TotalDeduction, e.NetPay })
            .ToListAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(query.PersonType))
        {
            var wantEmployee = string.Equals(query.PersonType, PersonEmployee, StringComparison.OrdinalIgnoreCase);
            employees = employees.Where(e => e.EmployeeId.HasValue == wantEmployee).ToList();
        }

        decimal? Amount(decimal value) => includeAmounts ? (decimal?)value : null;

        var response = new PayrollRecapResponse
        {
            AmountsVisible = includeAmounts,
            RunCount = runs.Count,
            EmployeeCount = employees.Count,
            GrossPay = Amount(employees.Sum(e => e.GrossPay)),
            TotalDeduction = Amount(employees.Sum(e => e.TotalDeduction)),
            NetPay = Amount(employees.Sum(e => e.NetPay))
        };

        foreach (var run in runs)
        {
            var list = employees.Where(e => e.PayrollRunId == run.Id).ToList();
            response.Runs.Add(new PayrollRecapRunResponse
            {
                PayrollRunId = run.Id,
                RunNumber = run.RunNumber,
                RunStatus = run.RunStatus,
                PeriodCode = run.PayrollPeriod?.PayrollPeriodCode ?? string.Empty,
                EmployeeCount = list.Count,
                GrossPay = Amount(list.Sum(e => e.GrossPay)),
                TotalDeduction = Amount(list.Sum(e => e.TotalDeduction)),
                NetPay = Amount(list.Sum(e => e.NetPay)),
                PaidAmount = Amount(run.TotalPaidAmount)
            });
        }
        response.PaidAmount = Amount(runs.Sum(r => r.TotalPaidAmount));

        response.ByCategory = employees
            .GroupBy(e => e.EmployeeId.HasValue ? PersonEmployee : PersonDoctor)
            .OrderBy(g => g.Key)
            .Select(g => new PayrollRecapGroupResponse
            {
                Key = g.Key,
                Label = g.Key,
                EmployeeCount = g.Count(),
                GrossPay = Amount(g.Sum(e => e.GrossPay)),
                TotalDeduction = Amount(g.Sum(e => e.TotalDeduction)),
                NetPay = Amount(g.Sum(e => e.NetPay))
            }).ToList();

        var costCenterIds = employees.Where(e => e.CostCenterId.HasValue).Select(e => e.CostCenterId!.Value).Distinct().ToList();
        var costCenterNames = await _dbContext.MstCostCenters.AsNoTracking()
            .Where(c => costCenterIds.Contains(c.Id))
            .Select(c => new { c.Id, c.CostCenterCode, c.CostCenterName })
            .ToDictionaryAsync(c => c.Id, c => $"{c.CostCenterCode} - {c.CostCenterName}", cancellationToken);
        response.ByCostCenter = employees
            .GroupBy(e => e.CostCenterId)
            .Select(g => new PayrollRecapGroupResponse
            {
                Key = g.Key?.ToString() ?? "NONE",
                Label = g.Key.HasValue && costCenterNames.TryGetValue(g.Key.Value, out var name) ? name : "Tanpa pusat biaya",
                EmployeeCount = g.Count(),
                GrossPay = Amount(g.Sum(e => e.GrossPay)),
                TotalDeduction = Amount(g.Sum(e => e.TotalDeduction)),
                NetPay = Amount(g.Sum(e => e.NetPay))
            }).OrderBy(g => g.Label).ToList();

        var employeeIds = employees.Select(e => e.Id).ToList();
        if (employeeIds.Count > 0)
        {
            var components = await _dbContext.PrlPayrollEmployeeComponents.AsNoTracking()
                .Where(c => !c.IsDelete && employeeIds.Contains(c.PayrollRunEmployeeId))
                .GroupBy(c => new { c.ComponentCodeSnapshot, c.ComponentNameSnapshot, c.ComponentTypeSnapshot })
                .Select(g => new
                {
                    g.Key.ComponentCodeSnapshot,
                    g.Key.ComponentNameSnapshot,
                    g.Key.ComponentTypeSnapshot,
                    EmployeeCount = g.Select(x => x.PayrollRunEmployeeId).Distinct().Count(),
                    Amount = g.Sum(x => x.Amount)
                })
                .ToListAsync(cancellationToken);
            response.ByComponent = components
                .OrderBy(c => c.ComponentTypeSnapshot).ThenBy(c => c.ComponentNameSnapshot)
                .Select(c => new PayrollRecapComponentResponse
                {
                    ComponentCode = c.ComponentCodeSnapshot,
                    ComponentName = c.ComponentNameSnapshot,
                    ComponentType = c.ComponentTypeSnapshot,
                    EmployeeCount = c.EmployeeCount,
                    Amount = Amount(c.Amount)
                }).ToList();
        }
        return response;
    }

    // ------------------------------------------------------------------------------------
    // PAY-BE-22: laporan beban gaji per Cost Center dan laporan PPh/BPJS (PGJ-C1, PRL-DEC-27/33/41)
    // ------------------------------------------------------------------------------------

    private const string NoApprovedRunNote = "Belum ada run yang disahkan pada periode ini.";
    private const int MaxReportPageSize = 200;

    /// <summary>Run yang sudah disahkan dan belum dibalik: hasilnya final dan menjadi dasar pembukuan Finance.</summary>
    private static readonly string[] ApprovedRunStatuses =
    {
        PayrollRunStatuses.Approved, PayrollRunStatuses.SentToFinance, PayrollRunStatuses.PartiallyPaid,
        PayrollRunStatuses.Paid, PayrollRunStatuses.Posted, PayrollRunStatuses.Closed
    };

    /// <summary>Jenis komponen yang membentuk GrossPay (sama dengan mesin hitung: Earning dan Benefit).</summary>
    private static readonly HashSet<string> EarningComponentTypes = new(StringComparer.OrdinalIgnoreCase) { "Earning", "Benefit" };

    /// <summary>Jenis komponen yang membentuk TotalDeduction (pajak, iuran, potongan termasuk cicilan).</summary>
    private static readonly HashSet<string> DeductionComponentTypes = new(StringComparer.OrdinalIgnoreCase) { "Deduction", "Tax", "Insurance" };

    private sealed record ApprovedRunInfo(Guid Id, string RunNumber, string? PolicySnapshotJson);

    /// <summary>Beban gaji per Cost Center per komponen dari run yang sudah disahkan. Pengganti menu Jurnal; bukan jurnal akuntansi.</summary>
    public async Task<PayrollExpenseSummaryResponse> GetExpenseSummaryAsync(PayrollExpenseSummaryQuery query, CancellationToken cancellationToken)
    {
        var (periodCode, runs) = await LoadApprovedRunsAsync(query.PayrollPeriodId, query.PayrollRunId, cancellationToken);
        var response = new PayrollExpenseSummaryResponse
        {
            PeriodCode = periodCode,
            RunNumbers = runs.Select(r => r.RunNumber).ToList()
        };

        // RPT-01: bukan galat, hasil kosong dengan keterangan.
        if (runs.Count == 0)
        {
            response.Note = NoApprovedRunNote;
            return response;
        }

        var runIds = runs.Select(r => r.Id).ToList();
        var employeeQuery = _dbContext.PrlPayrollRunEmployees.AsNoTracking()
            .Where(e => !e.IsDelete && runIds.Contains(e.PayrollRunId));
        if (query.CostCenterId.HasValue) employeeQuery = employeeQuery.Where(e => e.CostCenterId == query.CostCenterId.Value);

        var employees = await employeeQuery
            .Select(e => new { e.Id, e.CostCenterId, e.CostCenterCodeSnapshot, e.CostCenterNameSnapshot, e.GrossPay, e.TotalDeduction })
            .ToListAsync(cancellationToken);
        var employeeIds = employees.Select(e => e.Id).ToList();

        var components = employeeIds.Count == 0
            ? new List<(Guid EmployeeId, string Code, string Name, string Type, decimal Amount)>()
            : (await _dbContext.PrlPayrollEmployeeComponents.AsNoTracking()
                    .Where(c => !c.IsDelete && employeeIds.Contains(c.PayrollRunEmployeeId))
                    .Select(c => new { c.PayrollRunEmployeeId, c.ComponentCodeSnapshot, c.ComponentNameSnapshot, c.ComponentTypeSnapshot, c.Amount })
                    .ToListAsync(cancellationToken))
                .Select(c => (EmployeeId: c.PayrollRunEmployeeId, Code: c.ComponentCodeSnapshot, Name: c.ComponentNameSnapshot,
                    Type: c.ComponentTypeSnapshot, Amount: c.Amount))
                .ToList();

        // Label Cost Center dari snapshot run (dibekukan saat disahkan); master hanya cadangan bila snapshot kosong.
        var missingIds = employees.Where(e => e.CostCenterId.HasValue && string.IsNullOrWhiteSpace(e.CostCenterNameSnapshot))
            .Select(e => e.CostCenterId!.Value).Distinct().ToList();
        var masterCostCenters = missingIds.Count == 0
            ? new Dictionary<Guid, (string Code, string Name)>()
            : await _dbContext.MstCostCenters.AsNoTracking()
                .Where(c => missingIds.Contains(c.Id))
                .ToDictionaryAsync(c => c.Id, c => (Code: c.CostCenterCode, Name: c.CostCenterName), cancellationToken);

        var costCenterOf = employees.ToDictionary(e => e.Id, e =>
        {
            if (!string.IsNullOrWhiteSpace(e.CostCenterNameSnapshot))
                return (Code: e.CostCenterCodeSnapshot ?? string.Empty, Name: e.CostCenterNameSnapshot!);
            if (e.CostCenterId.HasValue && masterCostCenters.TryGetValue(e.CostCenterId.Value, out var master))
                return (Code: master.Code, Name: master.Name);
            return (Code: string.Empty, Name: "Tanpa Cost Center");
        });

        response.Rows = components
            .GroupBy(c => (CostCenter: costCenterOf[c.EmployeeId], c.Code, c.Name, c.Type))
            .Select(g => new PayrollExpenseSummaryRowResponse
            {
                CostCenterCode = g.Key.CostCenter.Code,
                CostCenterName = g.Key.CostCenter.Name,
                ComponentCode = g.Key.Code,
                ComponentName = g.Key.Name,
                ComponentType = g.Key.Type,
                EmployeeCount = g.Select(x => x.EmployeeId).Distinct().Count(),
                Amount = g.Sum(x => x.Amount)
            })
            .OrderBy(r => r.CostCenterName).ThenBy(r => r.CostCenterCode)
            .ThenBy(r => EarningComponentTypes.Contains(r.ComponentType) ? 0 : DeductionComponentTypes.Contains(r.ComponentType) ? 1 : 2)
            .ThenBy(r => r.ComponentName).ThenBy(r => r.ComponentCode)
            .ToList();

        response.TotalEarning = response.Rows.Where(r => EarningComponentTypes.Contains(r.ComponentType)).Sum(r => r.Amount);
        response.TotalDeduction = response.Rows.Where(r => DeductionComponentTypes.Contains(r.ComponentType)).Sum(r => r.Amount);

        var notes = new List<string>
        {
            $"Dari {runs.Count} run yang sudah disahkan. Laporan ini dasar pembukuan Finance, bukan jurnal akuntansi."
        };
        var otherTypes = response.Rows.Select(r => r.ComponentType)
            .Where(t => !EarningComponentTypes.Contains(t) && !DeductionComponentTypes.Contains(t))
            .Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (otherTypes.Count > 0)
            notes.Add($"Baris berjenis {string.Join(", ", otherTypes)} ditampilkan, tetapi tidak masuk total penghasilan maupun potongan.");

        // Kriteria 1: jumlah baris = total penghasilan dan potongan pegawai run. Selisih tidak dihitung ulang, hanya dilaporkan.
        if (Math.Abs(response.TotalEarning - employees.Sum(e => e.GrossPay)) > Tolerance
            || Math.Abs(response.TotalDeduction - employees.Sum(e => e.TotalDeduction)) > Tolerance)
            notes.Add("Jumlah baris berbeda dengan total pegawai run. Periksa layar Rekonsiliasi run yang bersangkutan.");

        response.Note = string.Join(" ", notes);
        return response;
    }

    /// <summary>
    /// PPh 21 dan iuran/asuransi pegawai yang dipakai run yang sudah disahkan, beserta sumbernya. Potongan BPJS (PAY_INS_BPJS_*)
    /// dijumlahkan baik dari run lama maupun run sejak iuran berlaku lagi (PAY-BE-FIX-045).
    /// </summary>
    public async Task<PayrollTaxContributionPagedResult> GetTaxContributionAsync(PayrollTaxContributionQuery query, CancellationToken cancellationToken)
    {
        var (periodCode, runs) = await LoadApprovedRunsAsync(query.PayrollPeriodId, query.PayrollRunId, cancellationToken);
        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxReportPageSize);
        var result = new PayrollTaxContributionPagedResult { PageNumber = pageNumber, PageSize = pageSize, PeriodCode = periodCode };

        // RPT-01
        if (runs.Count == 0)
        {
            result.Note = NoApprovedRunNote;
            return result;
        }

        var runIds = runs.Select(r => r.Id).ToList();
        var employeeQuery = _dbContext.PrlPayrollRunEmployees.AsNoTracking()
            .Where(e => !e.IsDelete && runIds.Contains(e.PayrollRunId));
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            employeeQuery = employeeQuery.Where(e =>
                e.EmployeeNameSnapshot.ToLower().Contains(term)
                || (e.EmployeeNumberSnapshot != null && e.EmployeeNumberSnapshot.ToLower().Contains(term)));
        }

        var insuranceEmployeeCodes = new[]
        {
            PayrollEngineComponentCodes.InsuranceEmployee,
            PayrollInsuranceComponentCodes.BpjsHealthEmployee,
            PayrollInsuranceComponentCodes.BpjsJhtEmployee,
            PayrollInsuranceComponentCodes.BpjsJpEmployee,
            PayrollInsuranceComponentCodes.PrivateEmployee
        };
        // PAY-BE-FIX-042: PPh dilaporkan bersih, yaitu dipotong dikurangi pengembalian lebih potong (baris bernilai negatif).
        var taxCodes = new[] { PayrollEngineComponentCodes.Tax, PayrollEngineComponentCodes.TaxRefund };
        var taxAndInsuranceCodes = insuranceEmployeeCodes.Concat(taxCodes).ToArray();
        var componentQuery = _dbContext.PrlPayrollEmployeeComponents.AsNoTracking()
            .Where(c => !c.IsDelete && taxAndInsuranceCodes.Contains(c.ComponentCodeSnapshot)
                && employeeQuery.Select(e => e.Id).Contains(c.PayrollRunEmployeeId));

        result.TotalData = await employeeQuery.CountAsync(cancellationToken);
        result.TotalPage = (int)Math.Ceiling(result.TotalData / (double)pageSize);
        var totals = await componentQuery
            .GroupBy(c => c.ComponentCodeSnapshot)
            .Select(g => new { Code = g.Key, Amount = g.Sum(x => x.Amount) })
            .ToListAsync(cancellationToken);
        result.TotalTaxAmount = totals.Where(t => taxCodes.Contains(t.Code)).Sum(t => t.Amount);
        result.TotalInsuranceEmployeeAmount = totals.Where(t => insuranceEmployeeCodes.Contains(t.Code)).Sum(t => t.Amount);
        // PAY-BE-FIX-051: PPh ditanggung perusahaan tidak punya komponen run, jadi dibaca dari snapshot pajak seluruh penerima.
        var taxSnapshots = await employeeQuery.Select(e => e.TaxSnapshotJson).ToListAsync(cancellationToken);
        result.TotalEmployerBorneTaxAmount = taxSnapshots.Sum(ReadEmployerBorneTax);

        var page = await employeeQuery
            .OrderBy(e => e.EmployeeNameSnapshot).ThenBy(e => e.EmployeeNumberSnapshot).ThenBy(e => e.Id)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(e => new
            {
                e.Id,
                e.PayrollRunId,
                e.EmployeeNumberSnapshot,
                e.EmployeeNameSnapshot,
                e.CostCenterNameSnapshot,
                e.TaxSnapshotJson
            })
            .ToListAsync(cancellationToken);
        var pageIds = page.Select(e => e.Id).ToList();
        var pageAmounts = await componentQuery
            .Where(c => pageIds.Contains(c.PayrollRunEmployeeId))
            .GroupBy(c => new { c.PayrollRunEmployeeId, c.ComponentCodeSnapshot })
            .Select(g => new { g.Key.PayrollRunEmployeeId, g.Key.ComponentCodeSnapshot, Amount = g.Sum(x => x.Amount) })
            .ToListAsync(cancellationToken);

        var runById = runs.ToDictionary(r => r.Id);
        var policyVersionByRun = runs.ToDictionary(r => r.Id, r => ReadPolicyVersion(r.PolicySnapshotJson));

        decimal TaxAmountOf(Guid employeeId) =>
            pageAmounts.Where(a => a.PayrollRunEmployeeId == employeeId && taxCodes.Contains(a.ComponentCodeSnapshot)).Sum(a => a.Amount);
        decimal InsuranceAmountOf(Guid employeeId) =>
            pageAmounts.Where(a => a.PayrollRunEmployeeId == employeeId && insuranceEmployeeCodes.Contains(a.ComponentCodeSnapshot)).Sum(a => a.Amount);

        result.Items = page.Select(e =>
        {
            var taxSnap = ReadTaxSnapshotSummary(e.TaxSnapshotJson);
            var source = taxSnap.Source switch
            {
                TaxCalculationModes.AutoRegulatory => PayrollTaxContributionSources.AutoRegulatory,
                TaxCalculationModes.ApprovedManualAmount => PayrollTaxContributionSources.ApprovedManualAmount,
                TaxCalculationModes.ExemptOrNotApplicable => PayrollTaxContributionSources.Exempt,
                _ => PayrollTaxContributionSources.ProfileFixed
            };
            var taxPolicyVersion = string.IsNullOrWhiteSpace(taxSnap.PolicyVersion) ? null : taxSnap.PolicyVersion;
            return new PayrollTaxContributionRowResponse
            {
                RunNumber = runById[e.PayrollRunId].RunNumber,
                EmployeeNumber = e.EmployeeNumberSnapshot ?? string.Empty,
                EmployeeName = e.EmployeeNameSnapshot,
                CostCenterName = string.IsNullOrWhiteSpace(e.CostCenterNameSnapshot) ? "Tanpa Cost Center" : e.CostCenterNameSnapshot!,
                TaxAmount = TaxAmountOf(e.Id),
                EmployerBorneTaxAmount = ReadEmployerBorneTax(e.TaxSnapshotJson),
                InsuranceEmployeeAmount = InsuranceAmountOf(e.Id),
                Source = source,
                PolicyVersion = taxPolicyVersion ?? policyVersionByRun[e.PayrollRunId],
                TaxPolicyVersion = taxPolicyVersion,
                BasisComplete = taxSnap.BasisComplete
            };
        }).ToList();

        result.Note = "Nilai PPh 21 dan iuran pegawai bersumber dari snapshot kebijakan yang disahkan pada masing-masing payroll run. "
            + "PPh sudah dikurangi pengembalian lebih potong.";
        if (result.TotalEmployerBorneTaxAmount > 0m)
            result.Note += $" PPh yang ditanggung perusahaan (metode Net) sebesar Rp {result.TotalEmployerBorneTaxAmount:N0} tidak termasuk "
                + "total potongan di atas, tetapi tetap harus disetor.";
        return result;
    }

    private static decimal ReadEmployerBorneTax(string? taxSnapshotJson)
    {
        if (string.IsNullOrWhiteSpace(taxSnapshotJson)) return 0m;
        try
        {
            using var doc = JsonDocument.Parse(taxSnapshotJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return 0m;
            return (doc.RootElement.TryGetProperty("EmployerBorneAmount", out var borne)
                    || doc.RootElement.TryGetProperty("employerBorneAmount", out borne))
                && borne.ValueKind == JsonValueKind.Number
                    ? borne.GetDecimal()
                    : 0m;
        }
        catch (JsonException)
        {
            return 0m;
        }
    }

    private static (string? Source, string? PolicyVersion, bool? BasisComplete) ReadTaxSnapshotSummary(string? taxSnapshotJson)
    {
        if (string.IsNullOrWhiteSpace(taxSnapshotJson)) return (null, null, null);
        try
        {
            using var doc = JsonDocument.Parse(taxSnapshotJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return (null, null, null);
            string? ReadStr(string prop) =>
                doc.RootElement.TryGetProperty(prop, out var val) && val.ValueKind == JsonValueKind.String ? val.GetString() : null;
            var source = ReadStr("Source") ?? ReadStr("source");
            var calcMode = ReadStr("CalculationMode") ?? ReadStr("calculationMode");
            var policyVersion = ReadStr("PolicyVersion") ?? ReadStr("policyVersion");
            bool? basisComplete =
                (doc.RootElement.TryGetProperty("ContributionBasisComplete", out var basis)
                    || doc.RootElement.TryGetProperty("contributionBasisComplete", out basis))
                && basis.ValueKind is JsonValueKind.True or JsonValueKind.False
                    ? basis.GetBoolean()
                    : null;
            if (string.Equals(source, PayrollTaxInsuranceSources.LegacyProfileAmount, StringComparison.OrdinalIgnoreCase))
                return (PayrollTaxContributionSources.ProfileFixed, policyVersion, basisComplete);
            return (calcMode, policyVersion, basisComplete);
        }
        catch (JsonException)
        {
            return (null, null, null);
        }
    }

    // ------------------------------------------------------------------------------------
    // PAY-BE-FIX-046: rekap iuran BPJS per bulan (K-17: rekap saja; status setoran belum dilacak)
    // ------------------------------------------------------------------------------------

    private const string BpjsHealthBody = "BPJS_KESEHATAN";
    private const string BpjsEmploymentBody = "BPJS_KETENAGAKERJAAN";

    /// <summary>Komponen run per program: potongan pegawai (Amount) dan beban pemberi kerja (EmployerAmount). Sama dengan run lama.</summary>
    private static readonly (string Program, string? EmployeeCode, string EmployerCode)[] BpjsComponentMap =
    {
        (PayrollBpjsPrograms.Health, PayrollInsuranceComponentCodes.BpjsHealthEmployee, PayrollInsuranceComponentCodes.BpjsHealthEmployer),
        (PayrollBpjsPrograms.WorkAccident, null, PayrollInsuranceComponentCodes.BpjsJkkEmployer),
        (PayrollBpjsPrograms.Death, null, PayrollInsuranceComponentCodes.BpjsJkmEmployer),
        (PayrollBpjsPrograms.OldAge, PayrollInsuranceComponentCodes.BpjsJhtEmployee, PayrollInsuranceComponentCodes.BpjsJhtEmployer),
        (PayrollBpjsPrograms.Pension, PayrollInsuranceComponentCodes.BpjsJpEmployee, PayrollInsuranceComponentCodes.BpjsJpEmployer)
    };

    private sealed record BpjsLine(Guid RunEmployeeId, string Code, decimal Amount, decimal EmployerAmount);

    public async Task<PayrollBpjsContributionPagedResult> GetBpjsContributionAsync(
        PayrollBpjsContributionQuery query, CancellationToken cancellationToken)
    {
        if (query.Year is not (>= 2000 and <= 2100) || query.Month is not (>= 1 and <= 12))
            throw new ArgumentException("Pilih tahun dan bulan rekap iuran BPJS.");

        var pageNumber = Math.Max(1, query.PageNumber);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxReportPageSize);
        var result = new PayrollBpjsContributionPagedResult
        {
            PageNumber = pageNumber, PageSize = pageSize, Year = query.Year.Value, Month = query.Month.Value
        };

        // Bulan rekap = bulan akhir periode run, sama dengan penentu tarif dan saklar aktivasi iuran.
        var monthStart = new DateTime(query.Year.Value, query.Month.Value, 1, 0, 0, 0, DateTimeKind.Utc);
        var monthEnd = monthStart.AddMonths(1);
        var runs = await _dbContext.PrlPayrollRuns.AsNoTracking()
            .Where(x => !x.IsDelete && ApprovedRunStatuses.Contains(x.RunStatus)
                && x.PeriodEndDateSnapshot >= monthStart && x.PeriodEndDateSnapshot < monthEnd)
            .OrderBy(x => x.ApprovedAt).ThenBy(x => x.RunNumber)
            .Select(x => new { x.Id, x.RunNumber })
            .ToListAsync(cancellationToken);
        if (runs.Count == 0)
        {
            result.Note = NoApprovedRunNote;
            return result;
        }

        result.RunNumbers = runs.Select(r => r.RunNumber).ToList();
        var runIds = runs.Select(r => r.Id).ToList();
        var employeeCodes = BpjsComponentMap.Where(m => m.EmployeeCode is not null).Select(m => m.EmployeeCode!).ToArray();
        var allCodes = employeeCodes.Concat(BpjsComponentMap.Select(m => m.EmployerCode)).ToArray();

        var employeeQuery = _dbContext.PrlPayrollRunEmployees.AsNoTracking()
            .Where(e => !e.IsDelete && runIds.Contains(e.PayrollRunId));
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            employeeQuery = employeeQuery.Where(e =>
                e.EmployeeNameSnapshot.ToLower().Contains(term)
                || (e.EmployeeNumberSnapshot != null && e.EmployeeNumberSnapshot.ToLower().Contains(term)));
        }

        var lines = await _dbContext.PrlPayrollEmployeeComponents.AsNoTracking()
            .Where(c => !c.IsDelete && allCodes.Contains(c.ComponentCodeSnapshot)
                && (c.Amount != 0m || c.EmployerAmount != 0m)
                && employeeQuery.Select(e => e.Id).Contains(c.PayrollRunEmployeeId))
            .Select(c => new BpjsLine(c.PayrollRunEmployeeId, c.ComponentCodeSnapshot, c.Amount, c.EmployerAmount))
            .ToListAsync(cancellationToken);

        result.ProgramTotals = SumByProgram(lines);
        result.BodyTotals = result.ProgramTotals
            .GroupBy(p => p.Program == PayrollBpjsPrograms.Health ? BpjsHealthBody : BpjsEmploymentBody)
            .Select(g => new PayrollBpjsContributionBodyResponse
            {
                Body = g.Key,
                BodyName = g.Key == BpjsHealthBody ? "BPJS Kesehatan" : "BPJS Ketenagakerjaan",
                EmployeeAmount = g.Sum(p => p.EmployeeAmount),
                EmployerAmount = g.Sum(p => p.EmployerAmount),
                TotalAmount = g.Sum(p => p.TotalAmount)
            })
            .OrderBy(b => b.Body)
            .ToList();
        result.TotalEmployeeAmount = result.ProgramTotals.Sum(p => p.EmployeeAmount);
        result.TotalEmployerAmount = result.ProgramTotals.Sum(p => p.EmployerAmount);
        result.TotalAmount = result.TotalEmployeeAmount + result.TotalEmployerAmount;

        // Penerima tanpa satu pun baris iuran bernilai tidak dimuat (tidak ada yang disetor untuknya).
        var withContribution = lines.Select(l => l.RunEmployeeId).Distinct().ToList();
        var contributorQuery = employeeQuery.Where(e => withContribution.Contains(e.Id));
        result.TotalData = withContribution.Count;
        result.TotalPage = (int)Math.Ceiling(result.TotalData / (double)pageSize);
        var page = await contributorQuery
            .OrderBy(e => e.EmployeeNameSnapshot).ThenBy(e => e.EmployeeNumberSnapshot).ThenBy(e => e.Id)
            .Skip((pageNumber - 1) * pageSize).Take(pageSize)
            .Select(e => new { e.Id, e.PayrollRunId, e.EmployeeNumberSnapshot, e.EmployeeNameSnapshot, e.CostCenterNameSnapshot })
            .ToListAsync(cancellationToken);

        var runNumberById = runs.ToDictionary(r => r.Id, r => r.RunNumber);
        var linesByEmployee = lines.ToLookup(l => l.RunEmployeeId);
        result.Items = page.Select(e =>
        {
            var programs = SumByProgram(linesByEmployee[e.Id].ToList());
            return new PayrollBpjsContributionRowResponse
            {
                RunNumber = runNumberById[e.PayrollRunId],
                EmployeeNumber = e.EmployeeNumberSnapshot ?? string.Empty,
                EmployeeName = e.EmployeeNameSnapshot,
                CostCenterName = string.IsNullOrWhiteSpace(e.CostCenterNameSnapshot) ? "Tanpa Cost Center" : e.CostCenterNameSnapshot!,
                Programs = programs,
                EmployeeAmount = programs.Sum(p => p.EmployeeAmount),
                EmployerAmount = programs.Sum(p => p.EmployerAmount),
                TotalAmount = programs.Sum(p => p.TotalAmount)
            };
        }).ToList();

        result.Note = $"Dari {runs.Count} run yang sudah disahkan. Rekap untuk penyetoran; status setoran belum dilacak di sistem.";
        return result;
    }

    private static List<PayrollBpjsContributionAmountResponse> SumByProgram(IReadOnlyCollection<BpjsLine> lines)
    {
        var rows = new List<PayrollBpjsContributionAmountResponse>();
        foreach (var (program, employeeCode, employerCode) in BpjsComponentMap)
        {
            var employee = employeeCode is null ? 0m : lines.Where(l => l.Code == employeeCode).Sum(l => l.Amount);
            var employer = lines.Where(l => l.Code == employerCode).Sum(l => l.EmployerAmount);
            if (employee == 0m && employer == 0m) continue;
            rows.Add(new PayrollBpjsContributionAmountResponse
            {
                Program = program, EmployeeAmount = employee, EmployerAmount = employer, TotalAmount = employee + employer
            });
        }
        return rows;
    }

    /// <summary>Periode dan run yang sudah disahkan untuk filter laporan. Salah satu filter wajib (400 bila keduanya kosong).</summary>
    private async Task<(string PeriodCode, List<ApprovedRunInfo> Runs)> LoadApprovedRunsAsync(
        Guid? periodId, Guid? runId, CancellationToken cancellationToken)
    {
        if (!periodId.HasValue && !runId.HasValue)
            throw new ArgumentException("Pilih periode penggajian atau payroll run.");

        var runQuery = _dbContext.PrlPayrollRuns.AsNoTracking()
            .Where(x => !x.IsDelete && ApprovedRunStatuses.Contains(x.RunStatus));
        if (runId.HasValue) runQuery = runQuery.Where(x => x.Id == runId.Value);
        if (periodId.HasValue) runQuery = runQuery.Where(x => x.PayrollPeriodId == periodId.Value);
        var runs = await runQuery
            .OrderBy(x => x.ApprovedAt).ThenBy(x => x.RunNumber)
            .Select(x => new ApprovedRunInfo(x.Id, x.RunNumber, x.PolicySnapshotJson))
            .ToListAsync(cancellationToken);

        var effectivePeriodId = periodId;
        if (!effectivePeriodId.HasValue)
        {
            effectivePeriodId = await _dbContext.PrlPayrollRuns.AsNoTracking()
                .Where(x => x.Id == runId!.Value && !x.IsDelete)
                .Select(x => (Guid?)x.PayrollPeriodId)
                .FirstOrDefaultAsync(cancellationToken);
        }

        var periodCode = effectivePeriodId.HasValue
            ? await _dbContext.MstPayrollPeriods.AsNoTracking()
                .Where(p => p.Id == effectivePeriodId.Value)
                .Select(p => p.PayrollPeriodCode)
                .FirstOrDefaultAsync(cancellationToken) ?? string.Empty
            : string.Empty;

        return (periodCode, runs);
    }

    private static string ReadPolicyVersion(string? policySnapshotJson)
    {
        if (string.IsNullOrWhiteSpace(policySnapshotJson)) return string.Empty;
        try
        {
            using var document = System.Text.Json.JsonDocument.Parse(policySnapshotJson);
            return document.RootElement.TryGetProperty("policyVersion", out var value) && value.ValueKind == System.Text.Json.JsonValueKind.String
                ? value.GetString() ?? string.Empty
                : string.Empty;
        }
        catch (System.Text.Json.JsonException)
        {
            return string.Empty;
        }
    }

    // ------------------------------------------------------------------------------------
    // Rekonsiliasi satu run
    // ------------------------------------------------------------------------------------

    public async Task<PayrollReconciliationResponse> GetReconciliationAsync(Guid runId, CancellationToken cancellationToken)
    {
        var run = await _dbContext.PrlPayrollRuns.AsNoTracking().Include(x => x.PayrollPeriod)
            .SingleOrDefaultAsync(x => x.Id == runId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Payroll run tidak ditemukan.");

        var employees = await _dbContext.PrlPayrollRunEmployees.AsNoTracking()
            .Include(x => x.Components)
            .Where(x => x.PayrollRunId == runId && !x.IsDelete)
            .ToListAsync(cancellationToken);

        var response = new PayrollReconciliationResponse
        {
            PayrollRunId = run.Id,
            RunNumber = run.RunNumber,
            RunStatus = run.RunStatus,
            PeriodCode = run.PayrollPeriod?.PayrollPeriodCode ?? string.Empty,
            GeneratedAt = DateTime.UtcNow
        };

        // 1. Total run = jumlah rincian penerima.
        response.Checks.Add(Compare("RUN_GROSS", "Total bruto run = jumlah bruto penerima", run.TotalGrossPay, employees.Sum(e => e.GrossPay)));
        response.Checks.Add(Compare("RUN_DEDUCTION", "Total potongan run = jumlah potongan penerima", run.TotalDeduction, employees.Sum(e => e.TotalDeduction)));
        response.Checks.Add(Compare("RUN_NET", "Total bersih run = jumlah bersih penerima", run.TotalNetPay, employees.Sum(e => e.NetPay)));

        // 2. Rincian penerima = jumlah komponen (gross-to-net dapat ditelusuri).
        var componentCheck = new PayrollReconciliationCheckResponse
        {
            Code = "EMPLOYEE_VS_COMPONENTS",
            Title = "Bruto dan potongan setiap penerima = jumlah komponennya"
        };
        var hasComponents = employees.Any(e => e.Components.Any(c => !c.IsDelete));
        if (!hasComponents)
        {
            componentCheck.Status = PayrollReconciliationStatuses.Info;
            componentCheck.Message = "Run ini belum memiliki rincian komponen (dihitung sebelum mesin kalkulasi baru). Hitung ulang run yang masih terbuka untuk mendapatkan rincian.";
        }
        else
        {
            foreach (var employee in employees.OrderBy(e => e.EmployeeNameSnapshot))
            {
                var live = employee.Components.Where(c => !c.IsDelete).ToList();
                var earning = live.Where(c => IsType(c.ComponentTypeSnapshot, "Earning") || IsType(c.ComponentTypeSnapshot, "Benefit")).Sum(c => c.Amount);
                var deduction = live.Where(c => IsType(c.ComponentTypeSnapshot, "Deduction") || IsType(c.ComponentTypeSnapshot, "Tax") || IsType(c.ComponentTypeSnapshot, "Insurance")).Sum(c => c.Amount);
                if (Math.Abs(employee.GrossPay - earning) >= Tolerance || Math.Abs(employee.TotalDeduction - deduction) >= Tolerance)
                {
                    componentCheck.Difference = (componentCheck.Difference ?? 0m) + Math.Abs(employee.GrossPay - earning) + Math.Abs(employee.TotalDeduction - deduction);
                    if (componentCheck.Details.Count < MaxDetails)
                        componentCheck.Details.Add($"{employee.EmployeeNameSnapshot}: bruto Rp {employee.GrossPay:N0} vs komponen Rp {earning:N0}; potongan Rp {employee.TotalDeduction:N0} vs komponen Rp {deduction:N0}.");
                }
            }
            componentCheck.Status = componentCheck.Details.Count == 0 ? PayrollReconciliationStatuses.Ok : PayrollReconciliationStatuses.Mismatch;
            componentCheck.Message = componentCheck.Details.Count == 0
                ? "Seluruh penerima sama dengan jumlah komponennya."
                : $"Ada penerima yang angkanya tidak sama dengan jumlah komponennya (ditampilkan maksimal {MaxDetails}).";
        }
        response.Checks.Add(componentCheck);

        // 3 dan 4. Gaji bersih = instruksi pembayaran = hasil bank.
        var payments = await _dbContext.PrlPayrollPayments.AsNoTracking()
            .Where(p => p.PayrollRunId == runId && !p.IsDelete)
            .Select(p => new { p.PaymentStatus, p.PaymentAmount, p.NetPaidAmount })
            .ToListAsync(cancellationToken);
        var live2 = payments.Where(p => PayrollPaymentStatuses.IsLive(p.PaymentStatus)).ToList();
        var payable = employees.Sum(e => e.PaymentAmount);
        if (live2.Count == 0)
        {
            response.Checks.Add(new PayrollReconciliationCheckResponse
            {
                Code = "NET_VS_INSTRUCTION",
                Title = "Gaji bersih dibayarkan = instruksi pembayaran",
                Expected = payable,
                Status = PayrollReconciliationStatuses.Info,
                Message = "Belum ada instruksi pembayaran yang dikirim ke Finance untuk run ini."
            });
        }
        else
        {
            var instructed = live2.Sum(p => p.PaymentAmount);
            var instructionCheck = Compare("NET_VS_INSTRUCTION", "Gaji bersih dibayarkan = instruksi pembayaran", payable, instructed);
            if (instructionCheck.Status == PayrollReconciliationStatuses.Mismatch && PayrollRunStatuses.IsPaymentStage(run.RunStatus))
                instructionCheck.Message += " Mungkin ada penerima yang ditahan (rekening belum terverifikasi) atau instruksi belum dikirim.";
            response.Checks.Add(instructionCheck);

            var paid = live2.Sum(p => p.NetPaidAmount);
            var paidCheck = Compare("INSTRUCTION_VS_PAID", "Instruksi pembayaran = hasil bank terkonfirmasi", instructed, paid);
            if (paidCheck.Status == PayrollReconciliationStatuses.Mismatch && !string.Equals(run.RunStatus, PayrollRunStatuses.Paid, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(run.RunStatus, PayrollRunStatuses.Closed, StringComparison.OrdinalIgnoreCase))
            {
                paidCheck.Status = PayrollReconciliationStatuses.Info;
                paidCheck.Message = $"Pembayaran belum lunas (status run {run.RunStatus}); sisa menunggu hasil bank dari Finance.";
            }
            response.Checks.Add(paidCheck);
            response.Checks.Add(Compare("RUN_PAID_HEADER", "Total terbayar pada run = hasil bank", run.TotalPaidAmount, paid));
        }

        // 5. Potongan cicilan piutang: yang dikonfirmasi payroll = yang tercatat terpotong di Finance (setelah pembalikan).
        response.Checks.Add(await BuildDeductionCheckAsync(employees.Select(e => e.Id).ToList(), cancellationToken));

        // 5b. PAY-BE-11: potongan yang sudah dikonfirmasi saat run disahkan, tetapi gaji penerimanya belum lunas atau gagal.
        response.Checks.Add(await BuildDeductionPaymentCheckAsync(
            employees.ToDictionary(e => e.Id, e => (Name: e.EmployeeNameSnapshot, PaymentAmount: e.PaymentAmount)), cancellationToken));

        // 6. Event Accounting untuk Payroll: belum ada (mapping COA belum disahkan). Dilaporkan jujur, tidak diposting dari sini.
        var accountingEvents = await _dbContext.FinAccountingEventOutboxes.AsNoTracking()
            .CountAsync(e => !e.IsDelete && e.SourceModule == "Payroll" && e.SourceTransactionId == run.RunNumber, cancellationToken);
        response.Checks.Add(new PayrollReconciliationCheckResponse
        {
            Code = "ACCOUNTING_EVENT",
            Title = "Event jurnal Accounting untuk Payroll",
            Actual = accountingEvents,
            Status = accountingEvents > 0 ? PayrollReconciliationStatuses.Info : PayrollReconciliationStatuses.NotAvailable,
            Message = accountingEvents > 0
                ? $"{accountingEvents} event Accounting tercatat untuk run ini."
                : "Belum ada event jurnal untuk Payroll. NEEDS CONFIRMATION: mapping COA (beban gaji, utang gaji, iuran, pajak, offset piutang) dan jenis event Finance/Accounting belum disahkan, sehingga tidak ada jurnal yang dibuat otomatis."
        });

        response.MismatchCount = response.Checks.Count(c => c.Status == PayrollReconciliationStatuses.Mismatch);
        response.OverallStatus = response.MismatchCount == 0 ? "OK" : "ADA_SELISIH";
        return response;
    }

    private async Task<PayrollReconciliationCheckResponse> BuildDeductionCheckAsync(
        List<Guid> runEmployeeIds, CancellationToken cancellationToken)
    {
        var check = new PayrollReconciliationCheckResponse
        {
            Code = "AR_DEDUCTION",
            Title = "Potongan cicilan terkonfirmasi = nominal terpotong di Finance"
        };

        var inputs = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .Include(x => x.PayrollRunEmployee)
            .Where(x => !x.IsDelete && runEmployeeIds.Contains(x.PayrollRunEmployeeId)
                && x.SourceType == PayrollVariableInputSources.FinanceReceivableInstallment && x.SourceId != null)
            .ToListAsync(cancellationToken);
        if (inputs.Count == 0)
        {
            check.Status = PayrollReconciliationStatuses.Info;
            check.Message = "Tidak ada angsuran piutang pada run ini.";
            return check;
        }

        var inputIds = inputs.Select(i => i.Id).ToList();
        var components = (await _dbContext.PrlPayrollEmployeeComponents.AsNoTracking()
                .Where(c => !c.IsDelete && c.ComponentCodeSnapshot == InstallmentComponentCode
                    && c.SourceId != null && inputIds.Contains(c.SourceId.Value))
                .ToListAsync(cancellationToken))
            .GroupBy(c => c.SourceId!.Value).ToDictionary(g => g.Key, g => g.First());
        var installmentIds = inputs.Select(i => i.SourceId!.Value).Distinct().ToList();
        var paidByInstallment = await _dbContext.FinReceivableInstallments.AsNoTracking()
            .Where(x => installmentIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id, x => x.PaidAmount, cancellationToken);
        var reversals = (await _dbContext.PrlPayrollReversals.AsNoTracking()
                .Where(r => !r.IsDelete && r.ReversalStatus == PayrollReversalStatuses.Approved && r.FinanceReversalId == null
                    && r.PayrollRunEmployeeId != null && runEmployeeIds.Contains(r.PayrollRunEmployeeId.Value))
                .Select(r => new { r.PayrollRunEmployeeId, r.ReversalAmount })
                .ToListAsync(cancellationToken))
            .GroupBy(r => r.PayrollRunEmployeeId!.Value).ToDictionary(g => g.Key, g => g.Sum(r => r.ReversalAmount));

        decimal expected = 0m, actual = 0m;
        var confirmed = 0;
        foreach (var input in inputs.Where(i => string.Equals(i.InputStatus, "Applied", StringComparison.OrdinalIgnoreCase)))
        {
            confirmed++;
            components.TryGetValue(input.Id, out var component);
            reversals.TryGetValue(input.PayrollRunEmployeeId, out var reversed);
            var expectedPaid = Math.Max(0m, (component?.Amount ?? 0m) - reversed);
            var financePaid = paidByInstallment.GetValueOrDefault(input.SourceId!.Value);
            expected += expectedPaid;
            actual += financePaid;
            if (Math.Abs(expectedPaid - financePaid) >= Tolerance && check.Details.Count < MaxDetails)
                check.Details.Add($"{input.PayrollRunEmployee?.EmployeeNameSnapshot}: terkonfirmasi Rp {expectedPaid:N0} vs Finance Rp {financePaid:N0}.");
        }

        if (confirmed == 0)
        {
            check.Status = PayrollReconciliationStatuses.Info;
            check.Message = $"{inputs.Count} angsuran sudah masuk run tetapi belum ada yang dikonfirmasi ke Finance (run belum disahkan).";
            return check;
        }

        check.Expected = expected;
        check.Actual = actual;
        check.Difference = actual - expected;
        check.Status = check.Details.Count == 0 && Math.Abs(expected - actual) < Tolerance
            ? PayrollReconciliationStatuses.Ok : PayrollReconciliationStatuses.Mismatch;
        check.Message = check.Status == PayrollReconciliationStatuses.Ok
            ? $"{confirmed} angsuran terkonfirmasi sama dengan nominal terpotong di Finance."
            : "Ada angsuran yang nominal terkonfirmasinya tidak sama dengan nominal terpotong di Finance.";
        return check;
    }

    /// <summary>
    /// PAY-BE-11. Potongan cicilan dikonfirmasi ke Finance saat run DISAHKAN (titik pengakuan tidak berubah). Pemeriksaan ini hanya
    /// menandai potongan terkonfirmasi yang gaji penerimanya belum lunas: gagal atau dibalik → SELISIH; belum dikirim atau menunggu
    /// hasil bank → INFO (menunggu, pola yang sama dengan INSTRUCTION_VS_PAID); semua lunas → OK. Nominal diambil dari komponen slip,
    /// tidak dihitung ulang. Endpoint rekonsiliasi ini sudah menuntut izin ViewAmount, jadi nominal pada Details tidak bocor.
    /// </summary>
    private async Task<PayrollReconciliationCheckResponse> BuildDeductionPaymentCheckAsync(
        IReadOnlyDictionary<Guid, (string Name, decimal PaymentAmount)> employees, CancellationToken cancellationToken)
    {
        var check = new PayrollReconciliationCheckResponse
        {
            Code = "AR_DEDUCTION_PAYMENT",
            Title = "Potongan cicilan terkonfirmasi hanya untuk penerima yang gajinya sudah dibayar"
        };

        var runEmployeeIds = employees.Keys.ToList();
        var inputs = await _dbContext.PrlPayrollVariableInputs.AsNoTracking()
            .Where(x => !x.IsDelete && runEmployeeIds.Contains(x.PayrollRunEmployeeId)
                && x.SourceType == PayrollVariableInputSources.FinanceReceivableInstallment && x.SourceId != null
                && x.InputStatus == "Applied")
            .Select(x => new { x.Id, x.PayrollRunEmployeeId })
            .ToListAsync(cancellationToken);
        if (inputs.Count == 0)
        {
            check.Status = PayrollReconciliationStatuses.Info;
            check.Message = "Belum ada potongan cicilan yang dikonfirmasi ke Finance pada run ini, sehingga belum ada yang perlu dicocokkan dengan pembayaran gaji.";
            return check;
        }

        var inputIds = inputs.Select(i => i.Id).ToList();
        var amountByInput = (await _dbContext.PrlPayrollEmployeeComponents.AsNoTracking()
                .Where(c => !c.IsDelete && c.ComponentCodeSnapshot == InstallmentComponentCode
                    && c.SourceId != null && inputIds.Contains(c.SourceId.Value))
                .Select(c => new { SourceId = c.SourceId!.Value, c.Amount })
                .ToListAsync(cancellationToken))
            .GroupBy(c => c.SourceId).ToDictionary(g => g.Key, g => g.First().Amount);
        var paymentAmounts = employees.ToDictionary(e => e.Key, e => e.Value.PaymentAmount);
        var states = await PayrollSalaryPaymentStatusResolver.LoadAsync(_dbContext, runEmployeeIds, paymentAmounts, cancellationToken);

        decimal expected = 0m, settled = 0m;
        int failedCount = 0, pendingCount = 0;
        var failedDetails = new List<string>();
        var pendingDetails = new List<string>();
        foreach (var input in inputs)
        {
            amountByInput.TryGetValue(input.Id, out var deduction);
            employees.TryGetValue(input.PayrollRunEmployeeId, out var employee);
            var status = states.TryGetValue(input.PayrollRunEmployeeId, out var state)
                ? state.Status
                : PayrollSalaryPaymentStatuses.NotSent;

            expected += deduction;
            if (PayrollSalaryPaymentStatuses.IsSettled(status))
            {
                settled += deduction;
            }
            else if (PayrollSalaryPaymentStatuses.IsFailedAttention(status))
            {
                failedCount++;
                failedDetails.Add($"{employee.Name}: potongan Rp {deduction:N0} sudah dikonfirmasi, tetapi pembayaran gaji {(status == PayrollSalaryPaymentStatuses.Reversed ? "dibalik" : "gagal")}.");
            }
            else
            {
                pendingCount++;
                pendingDetails.Add($"{employee.Name}: potongan Rp {deduction:N0} sudah dikonfirmasi, gaji {(status == PayrollSalaryPaymentStatuses.NotSent ? "belum dikirim ke Finance" : "menunggu hasil bank")}.");
            }
        }

        check.Expected = expected;
        check.Actual = settled;
        check.Difference = settled - expected;
        check.Details.AddRange(failedDetails.Concat(pendingDetails).Take(MaxDetails));

        if (failedCount > 0)
        {
            check.Status = PayrollReconciliationStatuses.Mismatch;
            check.Message = $"{failedCount} potongan sudah dikonfirmasi ke Finance untuk penerima yang pembayaran gajinya gagal atau dibalik; potongan tercatat tetapi gaji tidak sampai ke penerima"
                + (pendingCount > 0 ? $". {pendingCount} potongan lain masih menunggu pembayaran gaji." : ".");
        }
        else if (pendingCount > 0)
        {
            check.Status = PayrollReconciliationStatuses.Info;
            check.Message = $"{pendingCount} potongan sudah dikonfirmasi ke Finance tetapi gaji penerimanya belum lunas (belum dikirim atau menunggu hasil bank). Bukan selisih; tindak lanjuti sebelum periode ditutup.";
        }
        else
        {
            check.Status = PayrollReconciliationStatuses.Ok;
            check.Message = $"{inputs.Count} potongan terkonfirmasi seluruhnya untuk penerima yang gajinya sudah dibayar atau tidak ada gaji yang harus dibayar.";
        }

        return check;
    }

    private static PayrollReconciliationCheckResponse Compare(string code, string title, decimal expected, decimal actual)
    {
        var difference = actual - expected;
        var ok = Math.Abs(difference) < Tolerance;
        return new PayrollReconciliationCheckResponse
        {
            Code = code,
            Title = title,
            Expected = expected,
            Actual = actual,
            Difference = difference,
            Status = ok ? PayrollReconciliationStatuses.Ok : PayrollReconciliationStatuses.Mismatch,
            Message = ok ? "Sama." : $"Selisih Rp {difference:N2} (harapan Rp {expected:N2}, aktual Rp {actual:N2})."
        };
    }

    private static bool IsType(string? type, string expected) => string.Equals(type, expected, StringComparison.OrdinalIgnoreCase);
}

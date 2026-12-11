using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Services;

/// <summary>
/// PPh 21 penerima jasa medis bukan pegawai dihitung lewat mesin pajak Payroll, tidak diketik (BE-FIN-152, FIN-DES-147,
/// FR-FIN-290/291, MF-DEC-020).
///
/// <list type="bullet">
/// <item>Kebijakan: Kebijakan PPh berstatus disahkan yang berlaku pada tanggal hitung, dibaca lewat
/// <see cref="PayrollStatutoryPolicyResolver"/> milik Payroll. Finance TIDAK menyalin tarif ("tidak ada mesin pajak kedua").</item>
/// <item>Hitung: <see cref="PayrollTaxPolicyEngine.Compute"/> kategori <c>NON_EMPLOYEE_EXPERT</c>. DPP = bruto × dasar pengenaan
/// bukan pegawai kebijakan (contoh 50%); tarif dari tabel lapisan kebijakan; cara per pembayaran atau kumulatif dipilih kebijakan
/// (FIN-OQ-152 — kode mendukung keduanya).</item>
/// <item>Kumulatif: penghasilan dan PPh 21 tahun berjalan diambil dari potongan PPh 21 hasil sistem Finance pada pembayaran
/// <c>PAID</c> atas orang yang sama (pembalik koreksi mengurangi), pada tahun pajak yang sama sampai bulan pajak hitung.</item>
/// <item>Status NPWP dari <c>PrlTax</c> penerima; tidak ada → 422 <c>FIN_PAYEE_TAX_PROFILE_MISSING</c> (FIN-VAL-319). Kebijakan tidak
/// ada atau tanpa formula bukan pegawai → 422 <c>FIN_TAX_POLICY_INCOMPLETE</c> (FIN-VAL-320, pesan mesin apa adanya).</item>
/// <item>Tidak menyimpan apa pun. Dipakai layar (pratinjau) dan nantinya <c>FinancePaymentService</c> (BE-FIN-154) yang menyimpan
/// hasilnya sebagai satu baris potongan PPh 21 <c>IsSystemCalculated</c>.</item>
/// </list>
/// Privasi: nominal, NPWP, dan rincian hitung tidak ditulis ke log.
/// </summary>
public sealed class FinanceMedicalServiceTaxService
{
    public const string PayeeTaxProfileMissingCode = "FIN_PAYEE_TAX_PROFILE_MISSING";
    public const string TaxPolicyIncompleteCode = "FIN_TAX_POLICY_INCOMPLETE";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static readonly string[] PayablePayeeTypes =
    [
        FinMedicalServicePayeeTypes.Doctor,
        FinMedicalServicePayeeTypes.Nurse,
        FinMedicalServicePayeeTypes.OtherPractitioner
    ];

    private readonly ApplicationDbContext _dbContext;
    private readonly PayrollStatutoryPolicyResolver _policyResolver;

    public FinanceMedicalServiceTaxService(ApplicationDbContext dbContext, PayrollStatutoryPolicyResolver policyResolver)
    {
        _dbContext = dbContext;
        _policyResolver = policyResolver;
    }

    /// <summary>
    /// Pratinjau PPh 21 untuk layar pembayaran (POST /payments/medical-service-tax-preview). Memeriksa alokasi lebih dulu —
    /// utang milik penerima itu (FIN-VAL-317), nominal ≤ sisa dan utang masih dapat dibayar (FIN-VAL-318) — lalu menghitung
    /// dari jumlah alokasi. Tidak menyimpan apa pun.
    /// </summary>
    public async Task<MedicalServiceTaxPreviewResponse> PreviewAsync(
        MedicalServiceTaxPreviewRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var payeeType = NormalizePayeeType(request.PayeeType);
        if (request.PayeeReferenceId == Guid.Empty)
            throw new PaymentBadRequestException("Penerima pembayaran wajib diisi.");

        var allocations = request.Allocations ?? [];
        if (allocations.Count == 0)
            throw new PaymentBadRequestException("Alokasi utang jasa medis wajib diisi minimal satu baris.");
        if (allocations.Any(a => a.PayableId == Guid.Empty))
            throw new PaymentBadRequestException("Setiap alokasi wajib menunjuk utang jasa medis.");
        if (allocations.Any(a => a.Amount <= 0m))
            throw new PaymentBadRequestException("Nominal alokasi harus lebih dari nol.");
        if (allocations.Select(a => a.PayableId).Distinct().Count() != allocations.Count)
            throw new PaymentBadRequestException("Satu utang jasa medis hanya boleh dialokasikan sekali per pembayaran.");

        var payableIds = allocations.Select(a => a.PayableId).ToList();
        var payables = await _dbContext.FinMedicalServicePayables.AsNoTracking()
            .Where(p => payableIds.Contains(p.Id) && !p.IsDelete)
            .Select(p => new { p.Id, p.PayeeType, p.PayeeReferenceId, p.OutstandingAmount, p.Status })
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        foreach (var allocation in allocations)
        {
            if (!payables.TryGetValue(allocation.PayableId, out var payable))
                throw new KeyNotFoundException("Utang jasa medis tidak ditemukan.");

            // FIN-VAL-317
            if (payable.PayeeType != payeeType || payable.PayeeReferenceId != request.PayeeReferenceId)
                throw new PaymentValidationException("Utang jasa medis ini bukan milik penerima pembayaran.");

            // FIN-VAL-318
            if (payable.Status is not (FinMedicalServicePayableStatuses.Outstanding or FinMedicalServicePayableStatuses.Partial))
                throw new PaymentValidationException("Utang jasa medis ini sudah lunas atau dibatalkan dan tidak dapat dibayar.");
            if (allocation.Amount > payable.OutstandingAmount)
                throw new PaymentValidationException("Nominal alokasi melebihi sisa utang jasa medis.");
        }

        var calculationDate = request.CalculationDate ?? FinanceBusinessDate.Today();
        var result = await CalculateAsync(
            payeeType, request.PayeeReferenceId, allocations.Sum(a => a.Amount), calculationDate, null, cancellationToken);

        return new MedicalServiceTaxPreviewResponse
        {
            GrossAmount = result.GrossAmount,
            TaxBaseAmount = result.TaxBaseAmount,
            TaxAmount = result.TaxAmount,
            EffectiveRatePercent = result.EffectiveRatePercent,
            PolicyVersion = result.PolicyVersion,
            Method = result.Method,
            CalculationDate = calculationDate,
            TaxYear = result.TaxYear,
            TaxMonth = result.TaxMonth,
            Issues = result.Issues.ToList()
        };
    }

    /// <summary>
    /// Inti perhitungan PPh 21 bukan pegawai atas <paramref name="grossAmount"/> (jumlah alokasi) pada <paramref name="calculationDate"/>.
    /// <paramref name="excludePaymentId"/> mengecualikan satu pembayaran dari data tahun berjalan (dipakai saat pembayaran yang sama
    /// dihitung ulang). Melempar <see cref="MedicalServiceTaxException"/> untuk data pajak penerima atau kebijakan yang tidak ada;
    /// penahan lain dari mesin dikembalikan di <see cref="MedicalServiceTaxResult.Issues"/> dengan <c>TaxAmount</c> null.
    /// </summary>
    public async Task<MedicalServiceTaxResult> CalculateAsync(
        string payeeType,
        Guid payeeReferenceId,
        decimal grossAmount,
        DateOnly calculationDate,
        Guid? excludePaymentId,
        CancellationToken cancellationToken)
    {
        payeeType = NormalizePayeeType(payeeType);
        if (payeeReferenceId == Guid.Empty)
            throw new PaymentBadRequestException("Penerima pembayaran wajib diisi.");
        if (grossAmount <= 0m)
            throw new PaymentBadRequestException("Bruto dasar pajak harus lebih dari nol.");

        // DOCTOR menunjuk MstDoctor.Id; jenis lain menunjuk MstWorkforceProfile.Id (FIN-DES-143). Data pajak melekat pada profil.
        var workforceProfileId = payeeType == FinMedicalServicePayeeTypes.Doctor
            ? await _dbContext.MstDoctors.AsNoTracking()
                .Where(d => d.Id == payeeReferenceId && !d.IsDelete)
                .Select(d => (Guid?)d.WorkforceProfileId)
                .FirstOrDefaultAsync(cancellationToken)
              ?? throw new KeyNotFoundException("Penerima jasa tidak ditemukan di data master dokter.")
            : payeeReferenceId;

        // FIN-VAL-319: pola pemilihan PrlTax yang sama dengan mesin payroll (aktif, terbaru menurut tanggal mulai).
        var taxProfile = await _dbContext.PrlTaxes.AsNoTracking()
            .Where(t => !t.IsDelete && t.IsActive && t.WorkforceProfileId == workforceProfileId)
            .OrderByDescending(t => t.EffectiveStartDate)
            .Select(t => new { t.IsNpwpRegistered })
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new MedicalServiceTaxException(PayeeTaxProfileMissingCode,
                "Data NPWP penerima belum dicatat di Data Penggajian (tab Pajak).");

        var policy = await _policyResolver.GetTaxPolicyAsync(calculationDate.ToDateTime(TimeOnly.MinValue), cancellationToken)
            ?? throw new MedicalServiceTaxException(TaxPolicyIncompleteCode,
                $"Belum ada Kebijakan PPh yang disahkan dan berlaku pada {calculationDate:dd-MM-yyyy}.");

        var taxYear = calculationDate.Year;
        var taxMonth = calculationDate.Month;

        // Data tahun berjalan hanya diperlukan cara kumulatif; cara per pembayaran tidak membacanya.
        var ytd = policy.NonEmployeeMethod == TaxNonEmployeeMethods.Cumulative
            ? await LoadYearToDateAsync(workforceProfileId, taxYear, taxMonth, excludePaymentId, cancellationToken)
            : PayrollTaxYtd.Empty;

        var input = new PayrollTaxInput(
            Article: TaxArticles.Pph21,
            Category: TaxRecipientCategories.NonEmployeeExpert,
            PtkpStatus: null,
            HasNpwp: taxProfile.IsNpwpRegistered,
            TaxYear: taxYear,
            TaxMonth: taxMonth,
            IsLastTaxPeriod: false,
            TaxableGross: grossAmount,
            EmployerPremium: 0m,
            EmployeePension: 0m,
            Ytd: ytd,
            HasPreviousEmployer: false,
            TreatyRatePercent: null,
            TreatyBasis: null);

        var computation = PayrollTaxPolicyEngine.Compute(policy, input);

        // FIN-VAL-320: kebijakan tanpa formula bukan pegawai → 422 dengan pesan mesin apa adanya.
        if (!computation.IsValid && (!policy.NonEmployeeBasisPercent.HasValue || string.IsNullOrWhiteSpace(policy.NonEmployeeMethod)))
            throw new MedicalServiceTaxException(TaxPolicyIncompleteCode, string.Join(" ", computation.Issues));

        var basisPercent = policy.NonEmployeeBasisPercent!.Value;
        var taxBase = Math.Round(grossAmount * basisPercent / 100m, 2, MidpointRounding.AwayFromZero);
        decimal? taxAmount = computation.IsValid ? computation.Amount : null;
        decimal? effectiveRate = taxAmount.HasValue && taxBase > 0m
            ? Math.Round(taxAmount.Value / taxBase * 100m, 4, MidpointRounding.AwayFromZero)
            : null;

        // Rincian hitung untuk kolom TaxCalculationJson (disimpan BE-FIN-154). Sensitif: tidak boleh masuk log.
        var calculationDetail = new Dictionary<string, object?>(computation.Detail)
        {
            ["policyId"] = policy.Id,
            ["policyVersion"] = policy.Version,
            ["legalBasis"] = policy.LegalBasis,
            ["calculationDate"] = calculationDate,
            ["taxBaseAmount"] = taxBase,
            ["ytdPriorTaxableGross"] = ytd.PriorTaxableGross,
            ["ytdPriorTaxWithheld"] = ytd.PriorTaxWithheld
        };

        return new MedicalServiceTaxResult(
            GrossAmount: grossAmount,
            TaxBaseAmount: taxBase,
            TaxAmount: taxAmount,
            EffectiveRatePercent: effectiveRate,
            PolicyId: policy.Id,
            PolicyVersion: policy.Version,
            Method: policy.NonEmployeeMethod!,
            HasNpwp: taxProfile.IsNpwpRegistered,
            TaxYear: taxYear,
            TaxMonth: taxMonth,
            Issues: computation.Issues,
            CalculationJson: JsonSerializer.Serialize(calculationDetail, JsonOptions));
    }

    /// <summary>
    /// Penghasilan dan PPh 21 tahun berjalan dari potongan PPh 21 hasil sistem Finance pada pembayaran jasa medis <c>PAID</c> atas
    /// orang yang sama — profil tenaga kerjanya sendiri dan setiap data dokter yang menunjuk profil itu — pada tahun pajak yang sama
    /// sampai bulan pajak hitung. Baris pembalik koreksi (BE-FIN-155) mengurangi jumlahnya. Diagregasi di SQL.
    /// </summary>
    private async Task<PayrollTaxYtd> LoadYearToDateAsync(
        Guid workforceProfileId, int taxYear, int taxMonth, Guid? excludePaymentId, CancellationToken cancellationToken)
    {
        var personReferenceIds = await _dbContext.MstDoctors.AsNoTracking()
            .Where(d => d.WorkforceProfileId == workforceProfileId && !d.IsDelete)
            .Select(d => d.Id)
            .ToListAsync(cancellationToken);
        personReferenceIds.Add(workforceProfileId);

        var month = (short)taxMonth;
        var rows = await _dbContext.FinPaymentDeductions.AsNoTracking()
            .Where(d => !d.IsDelete
                && d.IsSystemCalculated
                && d.DeductionType == FinPaymentDeductionTypes.Pph21
                && d.TaxPeriodYear == taxYear
                && d.TaxPeriodMonth != null && d.TaxPeriodMonth <= month
                && !d.Payment!.IsDelete
                && d.Payment.PaymentType == FinPaymentTypes.MedicalService
                && d.Payment.Status == FinPaymentStatuses.Paid
                && personReferenceIds.Contains(d.Payment.PayeeReferenceId)
                && (excludePaymentId == null || d.PaymentId != excludePaymentId))
            .GroupBy(d => d.TaxPeriodMonth)
            .Select(g => new
            {
                Month = g.Key,
                TaxableGross = g.Sum(d => d.IsReversal ? -(d.TaxableGrossAmount ?? 0m) : (d.TaxableGrossAmount ?? 0m)),
                TaxWithheld = g.Sum(d => d.IsReversal ? -d.Amount : d.Amount)
            })
            .ToListAsync(cancellationToken);

        if (rows.Count == 0) return PayrollTaxYtd.Empty;

        return new PayrollTaxYtd(
            PriorPeriodCount: rows.Count,
            PriorTaxableGross: rows.Sum(r => r.TaxableGross),
            PriorEmployerPremium: 0m,
            PriorPension: 0m,
            PriorTaxWithheld: rows.Sum(r => r.TaxWithheld),
            IsComplete: true,
            Issues: Array.Empty<string>())
        {
            CoveredMonths = rows.Where(r => r.Month.HasValue).Select(r => (int)r.Month!.Value).OrderBy(m => m).ToList()
        };
    }

    private static string NormalizePayeeType(string? payeeType)
    {
        var normalized = (payeeType ?? string.Empty).Trim().ToUpperInvariant();
        if (!PayablePayeeTypes.Contains(normalized))
            throw new PaymentBadRequestException("Jenis penerima harus DOCTOR, NURSE, atau OTHER_PRACTITIONER.");
        return normalized;
    }
}

/// <summary>Hasil hitung PPh 21 bukan pegawai. <see cref="TaxAmount"/> null berarti mesin menahan perhitungan (lihat <see cref="Issues"/>).</summary>
public sealed record MedicalServiceTaxResult(
    decimal GrossAmount,
    decimal TaxBaseAmount,
    decimal? TaxAmount,
    decimal? EffectiveRatePercent,
    Guid PolicyId,
    string PolicyVersion,
    string Method,
    bool HasNpwp,
    int TaxYear,
    int TaxMonth,
    IReadOnlyList<string> Issues,
    string CalculationJson)
{
    public bool IsValid => Issues.Count == 0 && TaxAmount.HasValue;
}

/// <summary>Penolakan 422 berkode (FIN-VAL-319/320). <see cref="Code"/> dikirim di <c>errors.code</c>.</summary>
public sealed class MedicalServiceTaxException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}

using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Services;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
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
/// bukan pegawai kebijakan (contoh 50%); tarif dari tabel lapisan kebijakan; cara per masa pajak (kode <c>PER_PAYMENT</c>) atau
/// kumulatif dipilih kebijakan.</item>
/// <item>Gabungan sebulan (K-04, PAY-BE-FIX-050, menjawab FIN-OQ-152): pada cara <c>PER_PAYMENT</c> tarif diterapkan atas bruto
/// seluruh pembayaran orang itu pada masa pajak yang sama, lalu dikurangi PPh yang sudah dipotong pada masa itu. Contoh: dua kali
/// Rp100.000.000 → pembayaran pertama Rp2.500.000, kedua Rp6.500.000 (total Rp9.000.000, bukan Rp5.000.000).</item>
/// <item>Bruto (K-18, PAY-BE-FIX-049): untuk dokter = komponen jasa dokter hasil jasa dikurangi diskon yang ditanggung
/// dokter, sebanding dengan bagian utang yang dibayar — bukan nominal alokasi. Belum lengkap → 422 <c>FIN_TAX_GROSS_MISSING</c>.
/// Perawat dan tenaga lain tetap memakai nominal alokasi.</item>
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
    public const string TaxGrossMissingCode = "FIN_TAX_GROSS_MISSING";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static readonly string[] PayablePayeeTypes =
    [
        FinMedicalServicePayeeTypes.Doctor,
        FinMedicalServicePayeeTypes.Nurse,
        FinMedicalServicePayeeTypes.OtherPractitioner
    ];

    private readonly ApplicationDbContext _dbContext;
    private readonly PayrollStatutoryPolicyResolver _policyResolver;
    private readonly MedicalFeeTaxGrossReader _taxGrossReader;

    public FinanceMedicalServiceTaxService(
        ApplicationDbContext dbContext,
        PayrollStatutoryPolicyResolver policyResolver,
        MedicalFeeTaxGrossReader taxGrossReader)
    {
        _dbContext = dbContext;
        _policyResolver = policyResolver;
        _taxGrossReader = taxGrossReader;
    }

    /// <summary>
    /// Pratinjau PPh 21 untuk layar pembayaran (POST /payments/medical-service-tax-preview). Memeriksa alokasi lebih dulu —
    /// utang milik penerima itu (FIN-VAL-317), nominal ≤ sisa dan utang masih dapat dibayar (FIN-VAL-318) — lalu menghitung
    /// dari bruto pajak alokasi (lihat <see cref="ResolveTaxableGrossAsync"/>). Tidak menyimpan apa pun.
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
        var taxableGross = await ResolveTaxableGrossAsync(
            payeeType, allocations.Select(a => (a.PayableId, a.Amount)).ToList(), cancellationToken);
        var result = await CalculateAsync(
            payeeType, request.PayeeReferenceId, taxableGross, calculationDate, null,
            includeUnpaidApproved: true, cancellationToken);

        return new MedicalServiceTaxPreviewResponse
        {
            GrossAmount = result.GrossAmount,
            AllocatedAmount = allocations.Sum(a => a.Amount),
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
    /// Bruto dasar pajak untuk alokasi utang jasa medis (K-18). Dokter: komponen jasa dokter hasil jasa (sesudah diskon yang
    /// ditanggung dokter, sebelum bagi hasil) dikalikan bagian utang yang dibayar (alokasi / nilai utang). Perawat dan tenaga
    /// lain: nominal alokasi. Bruto yang belum lengkap menahan pembayaran — tidak pernah diganti nilai tagihan atau alokasi.
    /// </summary>
    public async Task<decimal> ResolveTaxableGrossAsync(
        string payeeType,
        IReadOnlyList<(Guid PayableId, decimal Amount)> allocations,
        CancellationToken cancellationToken)
    {
        if (NormalizePayeeType(payeeType) != FinMedicalServicePayeeTypes.Doctor)
            return allocations.Sum(a => a.Amount);

        var payableIds = allocations.Select(a => a.PayableId).ToList();
        var payables = await _dbContext.FinMedicalServicePayables.AsNoTracking()
            .Where(p => payableIds.Contains(p.Id) && !p.IsDelete)
            // Nilai utang efektif = Original − Adjusted (= Sisa + Terbayar). Bruto pajak sudah memuat koreksi yang disetujui, jadi
            // pembaginya juga harus nilai setelah koreksi; memakai OriginalAmount akan mengurangi pajak dua kali.
            .Select(p => new { p.Id, p.PayableNumber, p.SourceMedicalServiceFeeId, EffectiveAmount = p.OriginalAmount - p.AdjustedAmount })
            .ToDictionaryAsync(p => p.Id, cancellationToken);
        var feeGross = await _taxGrossReader.ReadAsync(
            payables.Values.Select(p => p.SourceMedicalServiceFeeId).Distinct().ToList(), cancellationToken);

        var incomplete = new List<string>();
        var total = 0m;
        foreach (var allocation in allocations)
        {
            if (!payables.TryGetValue(allocation.PayableId, out var payable))
                throw new KeyNotFoundException("Utang jasa medis tidak ditemukan.");

            var gross = feeGross[payable.SourceMedicalServiceFeeId];
            if (gross.Amount is not decimal feeAmount || payable.EffectiveAmount <= 0m)
            {
                incomplete.Add($"{payable.PayableNumber}: {string.Join(", ", gross.Missing.Take(3))}"
                    + (gross.Missing.Count > 3 ? $", dan {gross.Missing.Count - 3} lainnya" : string.Empty));
                continue;
            }

            total += Math.Round(feeAmount * allocation.Amount / payable.EffectiveAmount, 2, MidpointRounding.AwayFromZero);
        }

        if (incomplete.Count > 0)
            throw new MedicalServiceTaxException(TaxGrossMissingCode,
                "Bruto pajak jasa dokter belum lengkap; isi di Jasa Medis (bruto pajak) sebelum dibayar. "
                + string.Join("; ", incomplete.Take(5))
                + (incomplete.Count > 5 ? $"; dan {incomplete.Count - 5} utang lainnya." : "."));

        return total;
    }

    /// <summary>
    /// Inti perhitungan PPh 21 bukan pegawai atas <paramref name="grossAmount"/> (bruto pajak) pada <paramref name="calculationDate"/>.
    /// <paramref name="excludePaymentId"/> mengecualikan satu pembayaran dari data masa/tahun berjalan (dipakai saat pembayaran yang
    /// sama dihitung ulang). <paramref name="includeUnpaidApproved"/> ikut menghitung pembayaran lain yang sudah disetujui tetapi
    /// belum dibayar: true saat menyusun, mengajukan, dan menyetujui; false saat mengoreksi pembayaran yang sudah dibayar. Hasil
    /// <c>GrossAmount</c> dan DPP selalu milik pembayaran ini saja; hanya tarifnya yang melihat gabungan sebulan.
    /// Melempar <see cref="MedicalServiceTaxException"/> untuk data pajak penerima atau kebijakan yang tidak ada;
    /// penahan lain dari mesin dikembalikan di <see cref="MedicalServiceTaxResult.Issues"/> dengan <c>TaxAmount</c> null.
    /// </summary>
    public async Task<MedicalServiceTaxResult> CalculateAsync(
        string payeeType,
        Guid payeeReferenceId,
        decimal grossAmount,
        DateOnly calculationDate,
        Guid? excludePaymentId,
        bool includeUnpaidApproved,
        CancellationToken cancellationToken)
    {
        payeeType = NormalizePayeeType(payeeType);
        if (payeeReferenceId == Guid.Empty)
            throw new PaymentBadRequestException("Penerima pembayaran wajib diisi.");
        // Nol sah: komponen jasa dokter habis oleh diskon yang ditanggung dokter; hasilnya tanpa potongan.
        if (grossAmount < 0m)
            throw new PaymentBadRequestException("Bruto dasar pajak tidak boleh negatif.");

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

        // PAY-BE-FIX-040: hanya kebijakan kategori tenaga ahli; kebijakan pegawai tetap atau PPh 23 tidak pernah dipinjam.
        var policies = await _policyResolver.GetTaxPolicyAsync(calculationDate.ToDateTime(TimeOnly.MinValue), cancellationToken);
        var policy = policies.For(TaxArticles.Pph21, TaxRecipientCategories.NonEmployeeExpert)
            ?? throw new MedicalServiceTaxException(TaxPolicyIncompleteCode,
                $"Belum ada kebijakan PPh 21 tenaga ahli yang berlaku pada {calculationDate:dd-MM-yyyy}.");

        var taxYear = calculationDate.Year;
        var taxMonth = calculationDate.Month;

        // Data tahun berjalan hanya diperlukan cara kumulatif.
        var ytd = policy.NonEmployeeMethod == TaxNonEmployeeMethods.Cumulative
            ? await LoadYearToDateAsync(workforceProfileId, taxYear, taxMonth, excludePaymentId, cancellationToken)
            : PayrollTaxYtd.Empty;

        // K-04 (keputusan pemilik 11 Desember 2026): tarif diterapkan atas gabungan bruto satu masa pajak, bukan per pembayaran.
        var period = policy.NonEmployeeMethod == TaxNonEmployeeMethods.PerPayment
            ? await LoadSameTaxPeriodAsync(
                workforceProfileId, taxYear, taxMonth, excludePaymentId, includeUnpaidApproved, cancellationToken)
            : SameTaxPeriodTotals.Empty;

        var input = new PayrollTaxInput(
            Article: TaxArticles.Pph21,
            Category: TaxRecipientCategories.NonEmployeeExpert,
            PtkpStatus: null,
            HasNpwp: taxProfile.IsNpwpRegistered,
            TaxYear: taxYear,
            TaxMonth: taxMonth,
            IsLastTaxPeriod: false,
            TaxableGross: grossAmount + period.TaxableGross,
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
        // PPh pembayaran ini = PPh atas gabungan sebulan − yang sudah dipotong pada masa itu. Bila sudah lebih potong (mis. NPWP
        // baru tercatat atau kebijakan diganti), potongan pembayaran ini nol; tidak ada pengembalian otomatis.
        decimal? taxAmount = computation.IsValid ? Math.Max(0m, computation.Amount - period.TaxWithheld) : null;
        var periodExcessWithheld = computation.IsValid ? Math.Max(0m, period.TaxWithheld - computation.Amount) : 0m;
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
            ["ytdPriorTaxWithheld"] = ytd.PriorTaxWithheld,
            // Gabungan sebulan: "taxableGross" dan "currentBasis" dari mesin adalah angka gabungan; di bawah ini rinciannya.
            ["paymentTaxableGross"] = grossAmount,
            ["periodPriorTaxableGross"] = period.TaxableGross,
            ["periodPriorTaxWithheld"] = period.TaxWithheld,
            ["periodTaxAmount"] = computation.IsValid ? computation.Amount : (decimal?)null,
            ["periodExcessWithheld"] = periodExcessWithheld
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

    /// <summary>Id penerima yang dipakai Finance untuk satu orang: profil tenaga kerjanya dan setiap data dokternya.</summary>
    private async Task<List<Guid>> LoadPersonReferenceIdsAsync(Guid workforceProfileId, CancellationToken cancellationToken)
    {
        var personReferenceIds = await _dbContext.MstDoctors.AsNoTracking()
            .Where(d => d.WorkforceProfileId == workforceProfileId && !d.IsDelete)
            .Select(d => d.Id)
            .ToListAsync(cancellationToken);
        personReferenceIds.Add(workforceProfileId);
        return personReferenceIds;
    }

    /// <summary>
    /// Bruto pajak dan PPh 21 LAIN atas orang yang sama pada satu masa pajak (K-04): pembayaran jasa medis Finance yang <c>PAID</c>
    /// pada bulan itu (tanggal bayar WIB), pembayaran <c>APPROVED</c> yang belum dibayar bila diminta (pajaknya sudah dibekukan),
    /// dan payroll run final bulan itu yang menghitung orang ini sebagai tenaga ahli. Pembalik koreksi mengurangi PPh.
    /// </summary>
    private async Task<SameTaxPeriodTotals> LoadSameTaxPeriodAsync(
        Guid workforceProfileId, int taxYear, int taxMonth, Guid? excludePaymentId, bool includeUnpaidApproved,
        CancellationToken cancellationToken)
    {
        var personReferenceIds = await LoadPersonReferenceIdsAsync(workforceProfileId, cancellationToken);
        var firstDay = new DateOnly(taxYear, taxMonth, 1);
        var paidFrom = FinanceBusinessDate.GetStartOfDayUtc(firstDay);
        var paidBefore = FinanceBusinessDate.GetStartOfDayUtc(firstDay.AddMonths(1));

        var payments = await _dbContext.FinPayments.AsNoTracking()
            .Where(p => !p.IsDelete
                && p.PaymentType == FinPaymentTypes.MedicalService
                && personReferenceIds.Contains(p.PayeeReferenceId)
                && (excludePaymentId == null || p.Id != excludePaymentId)
                && ((p.Status == FinPaymentStatuses.Paid && p.PaidAt >= paidFrom && p.PaidAt < paidBefore)
                    || (includeUnpaidApproved && p.Status == FinPaymentStatuses.Approved)))
            .Select(p => new
            {
                p.PayeeReferenceId,
                TaxLines = p.Deductions
                    .Where(d => !d.IsDelete && d.DeductionType == FinPaymentDeductionTypes.Pph21)
                    .Select(d => new { d.Amount, d.IsReversal, d.TaxableGrossAmount })
                    .ToList(),
                Allocations = p.Allocations
                    .Where(a => !a.IsDelete && !a.IsReversal && a.MedicalServicePayableId != null)
                    .Select(a => new { PayableId = a.MedicalServicePayableId!.Value, a.Amount })
                    .ToList()
            })
            .ToListAsync(cancellationToken);

        var taxableGross = 0m;
        var taxWithheld = 0m;
        foreach (var payment in payments)
        {
            taxWithheld += payment.TaxLines.Sum(l => l.IsReversal ? -l.Amount : l.Amount);

            // Baris asli, pembalik, dan pengganti satu pembayaran menyimpan bruto yang sama, jadi diambil sekali.
            var recordedGross = payment.TaxLines.Max(l => l.TaxableGrossAmount);
            if (recordedGross.HasValue)
            {
                taxableGross += recordedGross.Value;
            }
            else if (payment.Allocations.Count > 0)
            {
                // PPh nol tidak menyimpan baris potongan: bruto dibaca dari alokasinya supaya tidak hilang dari gabungan.
                taxableGross += await ResolveTaxableGrossAsync(
                    payment.PayeeReferenceId == workforceProfileId
                        ? FinMedicalServicePayeeTypes.OtherPractitioner
                        : FinMedicalServicePayeeTypes.Doctor,
                    payment.Allocations.Select(a => (a.PayableId, a.Amount)).ToList(),
                    cancellationToken);
            }
        }

        var periodFrom = new DateTime(taxYear, taxMonth, 1, 0, 0, 0, DateTimeKind.Utc);
        var periodBefore = periodFrom.AddMonths(1);
        var payrollSnapshots = await _dbContext.PrlPayrollRunEmployees.AsNoTracking()
            .Where(x => !x.IsDelete && x.WorkforceProfileId == workforceProfileId
                && x.PayrollRun != null && !x.PayrollRun.IsDelete
                && x.PayrollRun.PeriodEndDateSnapshot >= periodFrom && x.PayrollRun.PeriodEndDateSnapshot < periodBefore
                && PayrollCalculationService.AccumulatedRunStatuses.Contains(x.PayrollRun.RunStatus))
            .Select(x => x.TaxSnapshotJson)
            .ToListAsync(cancellationToken);

        foreach (var json in payrollSnapshots)
        {
            if (string.IsNullOrWhiteSpace(json)) continue;
            var tax = JsonSerializer.Deserialize<PayrollTaxSnapshot>(json, JsonOptions);
            if (tax?.TaxableGross is not decimal runGross
                || !string.Equals(tax.Article, TaxArticles.Pph21, StringComparison.OrdinalIgnoreCase)
                || !string.Equals(tax.RecipientCategory, TaxRecipientCategories.NonEmployeeExpert, StringComparison.OrdinalIgnoreCase))
                continue;

            taxableGross += runGross;
            taxWithheld += tax.EmployeeAmount + tax.EmployerBorneAmount - tax.RefundAmount;
        }

        return new SameTaxPeriodTotals(taxableGross, taxWithheld);
    }

    private sealed record SameTaxPeriodTotals(decimal TaxableGross, decimal TaxWithheld)
    {
        public static SameTaxPeriodTotals Empty { get; } = new(0m, 0m);
    }

    /// <summary>
    /// Penghasilan dan PPh 21 tahun berjalan dari potongan PPh 21 hasil sistem Finance pada pembayaran jasa medis <c>PAID</c> atas
    /// orang yang sama — profil tenaga kerjanya sendiri dan setiap data dokter yang menunjuk profil itu — pada tahun pajak yang sama
    /// sampai bulan pajak hitung. Baris pembalik koreksi (BE-FIN-155) mengurangi jumlahnya. Diagregasi di SQL.
    /// </summary>
    private async Task<PayrollTaxYtd> LoadYearToDateAsync(
        Guid workforceProfileId, int taxYear, int taxMonth, Guid? excludePaymentId, CancellationToken cancellationToken)
    {
        var personReferenceIds = await LoadPersonReferenceIdsAsync(workforceProfileId, cancellationToken);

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

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Dtos;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Logging;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using QuilvianSystemBackend.Areas.HealthServices.ClinicalManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.InPatientManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.MasterData.Models;

namespace QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Services;

public sealed class BillingInvoiceService
{
    private const string LogCategory = "HealthServices.BillingManagement.Billing";
    private readonly ApplicationDbContext _dbContext;
    private readonly IBillingChargeSourceAdapter _sourceAdapter;
    private readonly BillingNumberSeriesService _numberSeries;
    private readonly BillingCalculationService _calculationService;
    private readonly LoggerService _loggerService;
    private readonly InsuranceCoverageService _insuranceCoverageService;
    private readonly BilConsumerHandoffService _consumerHandoffService;
    private readonly BillingInvoiceClosureService? _closureService;

    // BE-BKC-092 / BKC-DES-093..096: port ke Medical Fee dan batas waktunya. Keduanya opsional di konstruktor agar
    // pemanggil lama (DI dan konstruksi manual) tetap jalan; tanpa port, perilakunya sama dengan implementasi bawaan.
    private const string DoctorShareTimeoutConfigKey = "BillingDoctorShare:TimeoutMilliseconds";
    private const int DefaultDoctorShareTimeoutMilliseconds = 2000;
    private readonly IBillingDoctorShareResolver _doctorShareResolver;
    private readonly TimeSpan _doctorShareTimeout;

    public BillingInvoiceService(
        ApplicationDbContext dbContext,
        IBillingChargeSourceAdapter sourceAdapter,
        BillingNumberSeriesService numberSeries,
        BillingCalculationService calculationService,
        LoggerService loggerService,
        InsuranceCoverageService insuranceCoverageService,
        BilConsumerHandoffService consumerHandoffService,
        BillingInvoiceClosureService? closureService = null,
        IBillingDoctorShareResolver? doctorShareResolver = null,
        IConfiguration? configuration = null)
    {
        _dbContext = dbContext;
        _sourceAdapter = sourceAdapter;
        _numberSeries = numberSeries;
        _calculationService = calculationService;
        _loggerService = loggerService;
        _insuranceCoverageService = insuranceCoverageService;
        _consumerHandoffService = consumerHandoffService;
        _closureService = closureService;
        _doctorShareResolver = doctorShareResolver ?? new NullBillingDoctorShareResolver();
        var timeoutMilliseconds = configuration?.GetValue<int?>(DoctorShareTimeoutConfigKey);
        _doctorShareTimeout = TimeSpan.FromMilliseconds(
            timeoutMilliseconds is > 0 ? timeoutMilliseconds.Value : DefaultDoctorShareTimeoutMilliseconds);
    }

    // BKC-DEC-060: preview read-only, tanpa efek samping - dipakai layar entri sebelum item
    // benar-benar ditambahkan. Menyeluruhnya dipakai InsuranceCoverageService.ResolveTariffAsync
    // yang sudah ada (Clinical Management, satu-satunya tempat kalkulasi coverage) - logika
    // matching rule/tarif asuransi TIDAK ditulis ulang di sini. Hasil boleh berbeda dari
    // kalkulasi final invoice sungguhan (RegistrationBillingCoverageAdapter, BE-BKC-021) karena
    // preview ini tidak memperhitungkan diskon/coverage waterfall di tingkat invoice.
    public async Task<CatalogChargeCoveragePreviewResponse> GetCatalogChargeCoveragePreviewAsync(
        Guid encounterId,
        Guid tariffId,
        decimal quantity,
        CancellationToken cancellationToken)
    {
        var result = await _insuranceCoverageService.ResolveTariffAsync(
            encounterId, tariffId, quantity, cancellationToken: cancellationToken);
        if (!result.IsValid)
            throw new BillingInvoiceValidationException(
                result.ErrorMessage ?? "Tarif atau kunjungan tidak valid untuk preview coverage.");

        return new CatalogChargeCoveragePreviewResponse
        {
            CoverageStatus = result.CoverageStatus,
            CoveragePercent = result.CoveragePercent,
            UnitPrice = result.UnitPrice,
            TotalPrice = result.TotalPrice,
            CoveredAmount = result.CoveredAmount,
            PatientPayAmount = result.PatientPayAmount,
            IsNeedApproval = result.IsNeedApproval,
            CoverageNote = result.CoverageNote
        };
    }

    public async Task<PagedResult<InvoiceSummaryResponse>> GetPagedAsync(BillingInvoiceQuery request, CancellationToken cancellationToken)
    {
        var query = _dbContext.BilInvoices.AsNoTracking().Where(x => !x.IsDelete);
        if (request.EncounterId.HasValue) query = query.Where(x => x.EncounterId == request.EncounterId.Value);
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim().ToUpperInvariant();
            query = query.Where(x => x.Status == status);
        }
        if (!string.IsNullOrWhiteSpace(request.ServiceType))
        {
            var serviceType = request.ServiceType.Trim().ToUpperInvariant();
            query = query.Where(x => x.ServiceType == serviceType);
        }

        var period = !string.IsNullOrWhiteSpace(request.PeriodPreset)
            ? request.PeriodPreset
            : request.Period;

        var (utcFrom, utcTo) = ResolveDateRangeUtc(request.StartDate, request.EndDate, request.VisitDateFrom, request.VisitDateTo, period);

        // Saringan tanggal memakai kolom VisitDate milik BilInvoice sendiri (salinan EncounterDate saat invoice
        // dibuat, atau InvoiceDate/CreateDateTime bila kunjungannya tidak terbaca - lihat migration
        // OptimizeRunningInvoiceQueries). Kolom ini ber-indeks, dan saringannya jalan sebelum join ke
        // kunjungan/pasien sehingga tidak ada lagi CASE lintas tabel yang memaksa semua invoice digabung dulu.
        if (utcFrom.HasValue) query = query.Where(x => x.VisitDate >= utcFrom.Value);
        if (utcTo.HasValue) query = query.Where(x => x.VisitDate <= utcTo.Value);

        // Identitas pasien di-join dari encounter. Left join dipertahankan lewat DefaultIfEmpty
        // supaya invoice dengan encounter yang tidak terbaca tetap muncul di daftar - hilang dari
        // daftar tagihan jauh lebih berbahaya daripada tampil tanpa nama.
        var joined =
            from invoice in query
            join encounter in _dbContext.RegPatientEncounters.AsNoTracking()
                on invoice.EncounterId equals encounter.Id into encounterGroup
            from encounter in encounterGroup.DefaultIfEmpty()
            join patient in _dbContext.MstPatients.AsNoTracking()
                on encounter.PatientId equals patient.Id into patientGroup
            from patient in patientGroup.DefaultIfEmpty()
            select new { invoice, encounter, patient };

        // ILIKE (bukan UPPER(kolom) LIKE) supaya indeks trigram pg_trgm bisa dipasang kelak tanpa mengubah query.
        // Saat ini indeks trigram BELUM ada (butuh ekstensi pg_trgm), jadi pencarian teks belum dipercepat.
        // Karakter khusus pola (%, _, \) pada ketikan pengguna di-escape lebih dulu; Contains() sebelumnya
        // melakukannya otomatis.
        var hasSearch = !string.IsNullOrWhiteSpace(request.Search);
        if (hasSearch)
        {
            var pattern = BuildContainsPattern(request.Search!);
            joined = joined.Where(x =>
                EF.Functions.ILike(x.invoice.InvoiceNumber, pattern, "\\") ||
                (x.patient != null && EF.Functions.ILike(x.patient.FullName, pattern, "\\")) ||
                (x.patient != null && EF.Functions.ILike(x.patient.MedicalRecordNumber, pattern, "\\")));
        }

        // Join ke kunjungan dan pasien bersifat left join pada kunci unik, jadi tidak pernah menambah atau
        // mengurangi baris. Tanpa pencarian, jumlah total cukup dihitung dari tabel invoice saja.
        var total = hasSearch
            ? await joined.CountAsync(cancellationToken)
            : await query.CountAsync(cancellationToken);
        // Pass 1: halaman yang dipaginasi, murni dari invoice/encounter/patient yang sudah di-join.
        var page = await joined.OrderByDescending(x => x.invoice.CreateDateTime)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(x => new
            {
                x.invoice.Id,
                x.invoice.EncounterId,
                x.invoice.InvoiceNumber,
                PatientName = x.patient != null ? x.patient.FullName : string.Empty,
                MedicalRecordNumber = x.patient != null ? x.patient.MedicalRecordNumber : string.Empty,
                x.invoice.ServiceType,
                x.invoice.Status,
                x.invoice.CurrentCalculationVersion,
                x.invoice.CreateDateTime,
                x.invoice.RowVersion,
                VisitDate = x.encounter != null ? (DateTime?)x.encounter.EncounterDate : null,
                ClinicId = x.encounter != null ? x.encounter.ClinicId : null
            }).ToListAsync(cancellationToken);

        var encounterIds = page.Select(x => x.EncounterId).Distinct().ToList();
        var clinicIds = page.Where(x => x.ClinicId.HasValue).Select(x => x.ClinicId!.Value).Distinct().ToList();

        // Pass 2 (total item): jumlah dan nilai kotor item aktif per invoice pada halaman ini, dihitung satu
        // kali lewat GROUP BY. Sebelumnya dua subquery korelasi (Sum dan Count) dijalankan per baris halaman,
        // masing-masing memindai item invoice yang sama.
        var pageInvoiceIds = page.Select(x => x.Id).ToList();
        var itemTotalsByInvoice = new Dictionary<Guid, (decimal GrossAmount, int ActiveCount)>();
        if (pageInvoiceIds.Count > 0)
        {
            var itemTotalRows = await _dbContext.BilInvoiceItems.AsNoTracking()
                .Where(i => pageInvoiceIds.Contains(i.InvoiceId) && !i.IsDelete && i.Status != BillingInvoiceItemStatuses.Voided)
                .GroupBy(i => i.InvoiceId)
                .Select(g => new
                {
                    InvoiceId = g.Key,
                    GrossAmount = g.Sum(i => i.Quantity * i.UnitPrice),
                    ActiveCount = g.Count()
                })
                .ToListAsync(cancellationToken);
            foreach (var itemTotalRow in itemTotalRows)
                itemTotalsByInvoice[itemTotalRow.InvoiceId] = (itemTotalRow.GrossAmount, itemTotalRow.ActiveCount);
        }

        // Pass 2a: nama poliklinik untuk kunjungan RAJAL - hanya diambil bila memang dibutuhkan.
        var clinicNameById = clinicIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await _dbContext.MstClinics.AsNoTracking()
                .Where(x => clinicIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.ClinicName, cancellationToken);

        // Pass 2b: penjamin aktif per encounter. Skema saat ini membatasi satu baris per
        // EncounterId (unique index tidak difilter), tetapi seleksi tetap ditulis deterministic
        // (IsPrimary lebih dulu, lalu Priority) supaya kode sudah siap bila kelak lebih dari satu
        // baris hidup bersamaan - bukan .GroupBy(...).First() tanpa aturan.
        var guarantorRows = encounterIds.Count == 0
            ? []
            : await _dbContext.RegPatientEncounterGuarantors.AsNoTracking()
                .Where(x => encounterIds.Contains(x.EncounterId) && x.IsActive && !x.IsDelete)
                .Select(x => new
                {
                    x.EncounterId,
                    x.PaymentType,
                    x.IsPrimary,
                    x.Priority,
                    x.PaymentSourceNameSnapshot,
                    x.InsuranceProviderId,
                    x.CompanyGuarantorId
                })
                .ToListAsync(cancellationToken);
        var primaryGuarantorByEncounter = guarantorRows.GroupBy(x => x.EncounterId)
            .ToDictionary(
                g => g.Key,
                g => g.Where(r => r.IsPrimary).OrderBy(r => r.Priority).FirstOrDefault()
                    ?? g.OrderBy(r => r.Priority).First());

        var providerIds = primaryGuarantorByEncounter.Values
            .Where(x => x.InsuranceProviderId.HasValue).Select(x => x.InsuranceProviderId!.Value).Distinct().ToList();
        var providerById = providerIds.Count == 0
            ? new Dictionary<Guid, (string Name, string? ClaimMethod)>()
            : await _dbContext.MstInsuranceProviders.AsNoTracking()
                .Where(x => providerIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => (Name: x.InsuranceProviderName, ClaimMethod: (string?)x.ClaimMethod), cancellationToken);

        var companyGuarantorIds = primaryGuarantorByEncounter.Values
            .Where(x => x.CompanyGuarantorId.HasValue).Select(x => x.CompanyGuarantorId!.Value).Distinct().ToList();
        var companyGuarantorNameById = companyGuarantorIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await _dbContext.MstCompanyGuarantors.AsNoTracking()
                .Where(x => companyGuarantorIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.CompanyGuarantorName, cancellationToken);

        // Status penyelesaian (terpisah dari status siklus hidup) dan posisi dana, dari sumber kanonik yang sama dengan
        // penutupan invoice. Sebelumnya daftar ini tidak mengisi IsFullyPaid/PaymentStatus sehingga selalu terbaca BELUM_LUNAS.
        var settlementByInvoice = await LoadSettlementSummariesAsync(pageInvoiceIds, cancellationToken);

        var items = page.Select(x =>
        {
            primaryGuarantorByEncounter.TryGetValue(x.EncounterId, out var guarantor);
            var paymentType = guarantor?.PaymentType ?? EncounterPaymentType.Cash;

            // Invoice tanpa item aktif tidak muncul di hasil GROUP BY; nilai bawaan tuple (0, 0) sama
            // dengan hasil Sum/Count atas himpunan kosong pada query sebelumnya.
            itemTotalsByInvoice.TryGetValue(x.Id, out var itemTotals);

            string? guarantorName = paymentType == EncounterPaymentType.Cash
                ? null
                : !string.IsNullOrWhiteSpace(guarantor!.PaymentSourceNameSnapshot)
                    ? guarantor.PaymentSourceNameSnapshot
                    : paymentType == EncounterPaymentType.Insurance
                        ? (guarantor.InsuranceProviderId.HasValue
                            && providerById.TryGetValue(guarantor.InsuranceProviderId.Value, out var providerInfo)
                                ? providerInfo.Name
                                : null)
                        : (guarantor.CompanyGuarantorId.HasValue
                            && companyGuarantorNameById.TryGetValue(guarantor.CompanyGuarantorId.Value, out var companyName)
                                ? companyName
                                : null);

            string? claimMethod = paymentType == EncounterPaymentType.Insurance
                && guarantor!.InsuranceProviderId.HasValue
                && providerById.TryGetValue(guarantor.InsuranceProviderId.Value, out var claimInfo)
                ? claimInfo.ClaimMethod
                : null;

            settlementByInvoice.TryGetValue(x.Id, out var settlementSummary);

            var summaryResponse = new InvoiceSummaryResponse
            {
                Id = x.Id,
                EncounterId = x.EncounterId,
                InvoiceNumber = x.InvoiceNumber,
                PatientName = x.PatientName,
                MedicalRecordNumber = x.MedicalRecordNumber,
                ServiceType = x.ServiceType,
                Status = x.Status,
                CurrentCalculationVersion = x.CurrentCalculationVersion,
                RunningGrossAmount = itemTotals.GrossAmount,
                ActiveItemCount = itemTotals.ActiveCount,
                CreateDateTime = x.CreateDateTime,
                RowVersion = x.RowVersion,
                VisitDate = x.VisitDate,
                PolyclinicName = x.ServiceType == "RAJAL" && x.ClinicId.HasValue
                    && clinicNameById.TryGetValue(x.ClinicId.Value, out var clinicName)
                        ? clinicName
                        : null,
                PatientType = MapPatientTypeLabel(paymentType),
                GuarantorName = guarantorName,
                ClaimMethod = claimMethod,
                PrimaryPayerType = MapPrimaryPayerTypeCode(paymentType)
            };

            if (settlementSummary is not null)
            {
                ApplySettlementSummary(summaryResponse, settlementSummary);
                summaryResponse.TotalPaidAmount = settlementSummary.Paid;
                summaryResponse.OutstandingAmount = settlementSummary.Outstanding;
                // "Lunas" pada daftar = invoice sudah dilepas dari OPEN dan tidak ada sisa pasien. Invoice OPEN TIDAK pernah
                // IsFullyPaid di sini: ia masih bisa diproses kasir (finalisasi), walau kewajiban pasiennya nol.
                summaryResponse.IsFullyPaid = settlementSummary.HasCalculation
                    && settlementSummary.InvoiceStatus != BillingInvoiceStatuses.Open
                    && settlementSummary.Outstanding <= 0m;
                summaryResponse.PaymentStatus = summaryResponse.IsFullyPaid
                    ? "LUNAS"
                    : (settlementSummary.Paid > 0m ? "SEBAGIAN" : "BELUM_LUNAS");
            }

            return summaryResponse;
        }).ToList();

        return new PagedResult<InvoiceSummaryResponse>
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)request.PageSize),
            Items = items
        };
    }

    /// <summary>
    /// Ringkasan penyelesaian satu invoice: fakta finansial kanonik yang dipakai <see cref="BillingSettlementStatusResolver"/>.
    /// Coverage non-tunai (penjamin, Benefit RS, AR karyawan, piutang pasien) dibaca dari handoff piutang dan TIDAK
    /// pernah dihitung sebagai uang masuk.
    /// </summary>
    private sealed record InvoiceSettlementSummary(
        string InvoiceStatus,
        bool HasCalculation,
        decimal PatientPayable,
        decimal Paid,
        decimal Outstanding,
        decimal PayerCoverage,
        decimal InternalBenefit,
        decimal EmployeeReceivable,
        decimal PatientReceivable)
    {
        public string SettlementStatus => BillingSettlementStatusResolver.Resolve(new BillingSettlementFacts(
            InvoiceStatus, HasCalculation, Paid, Outstanding, PayerCoverage, InternalBenefit, EmployeeReceivable, PatientReceivable));

        public string ClosureDrift =>
            BillingSettlementStatusResolver.ResolveClosureDrift(InvoiceStatus, HasCalculation, Outstanding);
    }

    /// <summary>
    /// Memuat ringkasan penyelesaian untuk banyak invoice sekaligus (satu query per sumber, tanpa N+1). Hanya membaca.
    /// Sisa tagihan memakai rumus kanonik BillingInvoiceClosureService; handoff yang sudah digantikan koreksi pemilik
    /// manfaat (EMPLOYEE_BENEFIT) dikecualikan, sama dengan intake Finance, agar coverage tidak terhitung dua kali.
    /// </summary>
    private async Task<Dictionary<Guid, InvoiceSettlementSummary>> LoadSettlementSummariesAsync(
        IReadOnlyCollection<Guid> invoiceIds, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, InvoiceSettlementSummary>();
        if (invoiceIds.Count == 0) return result;
        var ids = invoiceIds.Distinct().ToList();

        var invoices = await _dbContext.BilInvoices.AsNoTracking()
            .Where(i => ids.Contains(i.Id))
            .Select(i => new { i.Id, i.Status, i.CurrentCalculationVersion })
            .ToListAsync(cancellationToken);

        var calcByInvoice = (await _dbContext.BilCalculationVersions.AsNoTracking()
                .Where(x => ids.Contains(x.InvoiceId) && !x.IsDelete)
                .Select(x => new { x.InvoiceId, x.VersionNo, x.PatientAmount })
                .ToListAsync(cancellationToken))
            .ToLookup(x => x.InvoiceId);

        var patientAmounts = new Dictionary<Guid, decimal>();
        foreach (var invoice in invoices)
        {
            var versions = calcByInvoice[invoice.Id].ToList();
            var chosen = versions.FirstOrDefault(v => v.VersionNo == invoice.CurrentCalculationVersion)
                ?? versions.OrderByDescending(v => v.VersionNo).FirstOrDefault();
            if (chosen != null) patientAmounts[invoice.Id] = chosen.PatientAmount;
        }

        Dictionary<Guid, InvoiceBatchFundsPosition> funds;
        if (_closureService != null)
        {
            funds = await _closureService.CalculateOutstandingBatchAsync(patientAmounts, cancellationToken);
        }
        else
        {
            var paidByInvoice = (await _dbContext.BilPaymentAllocations.AsNoTracking()
                    .Where(a => a.TargetType == BillingAllocationTargetTypes.Invoice && ids.Contains(a.TargetId) && !a.IsDelete)
                    .Select(a => new { a.TargetId, a.Amount, a.ReversesAllocationId })
                    .ToListAsync(cancellationToken))
                .GroupBy(a => a.TargetId)
                .ToDictionary(g => g.Key, g => g.Sum(a => a.ReversesAllocationId.HasValue ? -a.Amount : a.Amount));
            funds = patientAmounts.ToDictionary(
                kv => kv.Key,
                kv =>
                {
                    var paid = paidByInvoice.GetValueOrDefault(kv.Key);
                    return new InvoiceBatchFundsPosition(paid, Math.Max(kv.Value - paid, 0m));
                });
        }

        var handoffsByInvoice = (await _dbContext.BilArHandoffs.AsNoTracking()
                .Where(h => !h.IsDelete && ids.Contains(h.InvoiceId)
                    && !(h.DebtorType == BillingArDebtorTypes.EmployeeBenefit
                        && _dbContext.BilHandoffAdjustments.Any(a => !a.IsDelete && a.ArHandoffId == h.Id
                            && _dbContext.BilArHandoffs.Any(r => !r.IsDelete
                                && r.CorrelationId == a.CorrelationId && r.Id != h.Id))))
                .Select(h => new { h.InvoiceId, h.DebtorType, h.IsInternalBenefit, h.Amount })
                .ToListAsync(cancellationToken))
            .ToLookup(h => h.InvoiceId);

        foreach (var invoice in invoices)
        {
            var hasCalculation = patientAmounts.TryGetValue(invoice.Id, out var patientPayable);
            var position = funds.TryGetValue(invoice.Id, out var found) ? found : new InvoiceBatchFundsPosition(0m, 0m);
            var handoffs = handoffsByInvoice[invoice.Id].ToList();

            result[invoice.Id] = new InvoiceSettlementSummary(
                invoice.Status,
                hasCalculation,
                hasCalculation ? patientPayable : 0m,
                position.PaidAmount,
                position.OutstandingAmount,
                handoffs.Where(h => h.DebtorType == BillingArDebtorTypes.Payer && !h.IsInternalBenefit).Sum(h => h.Amount),
                handoffs.Where(h => h.DebtorType == BillingArDebtorTypes.Payer && h.IsInternalBenefit).Sum(h => h.Amount),
                handoffs.Where(h => h.DebtorType == BillingArDebtorTypes.EmployeeBenefit).Sum(h => h.Amount),
                handoffs.Where(h => h.DebtorType == BillingArDebtorTypes.PatientGuarantor).Sum(h => h.Amount));
        }

        return result;
    }

    private static void ApplySettlementSummary(InvoiceSummaryResponse target, InvoiceSettlementSummary? summary)
    {
        if (summary is null) return;

        target.SettlementStatus = summary.SettlementStatus;
        target.PatientPayableAmount = summary.PatientPayable;
        target.PayerCoverageAmount = summary.PayerCoverage;
        target.InternalBenefitAmount = summary.InternalBenefit;
        target.EmployeeReceivableAmount = summary.EmployeeReceivable;
        target.PatientReceivableAmount = summary.PatientReceivable;
        target.ClosureDrift = summary.ClosureDrift;
    }

    // Pola ILIKE "mengandung teks": karakter khusus pola di-escape dengan backslash, lalu dibungkus %.
    // Dipanggil bersama EF.Functions.ILike(kolom, pola, "\\").
    private static string BuildContainsPattern(string search)
    {
        var escaped = search.Trim()
            .Replace("\\", "\\\\")
            .Replace("%", "\\%")
            .Replace("_", "\\_");
        return $"%{escaped}%";
    }

    // Label "Tipe Pasien" khusus daftar Running Invoice - berbeda dari MapPaymentTypeLabel yang
    // sudah dipakai layar lain ("Tunai"/"Penjamin Perusahaan"), karena requirement layar ini
    // secara eksplisit meminta "Umum"/"Penjamin".
    private static string MapPatientTypeLabel(EncounterPaymentType paymentType) => paymentType switch
    {
        EncounterPaymentType.Cash => "Umum",
        EncounterPaymentType.Insurance => "Asuransi",
        EncounterPaymentType.CompanyGuarantor => "Penjamin",
        _ => paymentType.ToString()
    };

    private static string MapPrimaryPayerTypeCode(EncounterPaymentType paymentType) => paymentType switch
    {
        EncounterPaymentType.Cash => "CASH",
        EncounterPaymentType.Insurance => "INSURANCE",
        EncounterPaymentType.CompanyGuarantor => "COMPANY_GUARANTOR",
        _ => paymentType.ToString().ToUpperInvariant()
    };

    // Ad-hoc, di luar roadmap, permintaan langsung pengguna: halaman "Riwayat Pembayaran" -
    // BillingPaymentHistoryDtos.cs § komentar header untuk keputusan scope lengkap. Dua-pass
    // (pola sama dengan GetActiveEncounterOptionsAsync di file ini): pass pertama menentukan
    // halaman invoice yang dipaginasi, pass kedua mengambil data pendukung per batch ID (bukan
    // correlated subquery per baris) supaya query tetap sederhana dan mudah diverifikasi.
    public async Task<PagedResult<PaymentHistoryItemResponse>> GetPaymentHistoryAsync(
        PaymentHistoryQuery request, CancellationToken cancellationToken)
    {
        // Invoice yang punya minimal satu tender SUCCEEDED pada settlement bertujuan
        // InvoicePayment (bukan DepositTopUp - top-up deposit bukan "pembayaran tagihan").
        var invoiceIdsWithPayment = _dbContext.BilSettlements.AsNoTracking()
            .Where(s => s.InvoiceId != null && s.Purpose == BillingSettlementPurposes.InvoicePayment
                && s.Tenders.Any(t => t.Status == BillingTenderStatuses.Succeeded))
            .Select(s => s.InvoiceId!.Value)
            .Distinct();

        var query = _dbContext.BilInvoices.AsNoTracking().Where(x => !x.IsDelete)
            .Where(x => invoiceIdsWithPayment.Contains(x.Id));

        if (!string.IsNullOrWhiteSpace(request.ServiceType))
        {
            var serviceType = request.ServiceType.Trim().ToUpperInvariant();
            query = query.Where(x => x.ServiceType == serviceType);
        }

        var joined =
            from invoice in query
            join encounter in _dbContext.RegPatientEncounters.AsNoTracking()
                on invoice.EncounterId equals encounter.Id into encounterGroup
            from encounter in encounterGroup.DefaultIfEmpty()
            join patient in _dbContext.MstPatients.AsNoTracking()
                on encounter.PatientId equals patient.Id into patientGroup
            from patient in patientGroup.DefaultIfEmpty()
            select new { invoice, encounter, patient };

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            joined = joined.Where(x =>
                x.invoice.InvoiceNumber.ToUpper().Contains(search) ||
                (x.patient != null && x.patient.FullName.ToUpper().Contains(search)) ||
                (x.patient != null && x.patient.MedicalRecordNumber.ToUpper().Contains(search)));
        }

        var (historyFrom, historyTo) = ResolveDateRangeUtc(request.StartDate, request.EndDate, request.VisitDateFrom, request.VisitDateTo, null);
        if (historyFrom.HasValue)
            joined = joined.Where(x => (x.encounter != null ? x.encounter.EncounterDate : (x.invoice.InvoiceDate ?? x.invoice.CreateDateTime)) >= historyFrom.Value);
        if (historyTo.HasValue)
            joined = joined.Where(x => (x.encounter != null ? x.encounter.EncounterDate : (x.invoice.InvoiceDate ?? x.invoice.CreateDateTime)) <= historyTo.Value);

        var total = await joined.CountAsync(cancellationToken);
        var page = await joined
            .OrderByDescending(x => x.encounter != null ? x.encounter.EncounterDate : x.invoice.CreateDateTime)
            .Skip((request.PageNumber - 1) * request.PageSize).Take(request.PageSize)
            .Select(x => new
            {
                x.invoice.Id,
                x.invoice.InvoiceNumber,
                x.invoice.ServiceType,
                EncounterId = x.invoice.EncounterId,
                VisitDate = x.encounter != null ? x.encounter.EncounterDate : (DateTime?)null,
                PatientName = x.patient != null ? x.patient.FullName : string.Empty,
                MedicalRecordNumber = x.patient != null ? x.patient.MedicalRecordNumber : string.Empty
            })
            .ToListAsync(cancellationToken);

        var invoiceIds = page.Select(x => x.Id).ToList();
        var encounterIds = page.Select(x => x.EncounterId).Distinct().ToList();

        // Nama/tipe penjamin dari snapshot pendaftaran (sama seperti GetActiveEncounterOptionsAsync
        // di file ini) - relevan bagi kasir adalah penjamin yang tercatat SAAT kunjungan itu.
        var guarantorRows = encounterIds.Count == 0
            ? []
            : await _dbContext.RegPatientEncounterGuarantors.AsNoTracking()
                .Where(x => encounterIds.Contains(x.EncounterId) && x.IsActive && !x.IsDelete)
                .Select(x => new
                {
                    x.EncounterId,
                    x.PaymentType,
                    x.PaymentSourceNameSnapshot,
                    x.InsuranceProviderId
                })
                .ToListAsync(cancellationToken);
        var guarantorByEncounter = guarantorRows.GroupBy(x => x.EncounterId).ToDictionary(g => g.Key, g => g.First());

        var providerIds = guarantorByEncounter.Values
            .Where(x => x.InsuranceProviderId.HasValue).Select(x => x.InsuranceProviderId!.Value).Distinct().ToList();
        var claimMethodByProvider = providerIds.Count == 0
            ? new Dictionary<Guid, string?>()
            : await _dbContext.MstInsuranceProviders.AsNoTracking()
                .Where(x => providerIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => (string?)x.ClaimMethod, cancellationToken);

        // PatientAmount kalkulasi TERAKHIR per invoice - diambil dari seluruh baris lalu
        // dikelompokkan di memori (bukan GroupBy+OrderBy+FirstOrDefault dalam query) supaya tidak
        // bergantung pada dukungan translasi SQL provider untuk pola itu; volumenya terbatas
        // (jumlah versi kalkulasi per invoice pada satu halaman, bukan seluruh tabel).
        var calcRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilCalculationVersions.AsNoTracking()
                .Where(x => invoiceIds.Contains(x.InvoiceId))
                .Select(x => new { x.InvoiceId, x.VersionNo, x.PatientAmount })
                .ToListAsync(cancellationToken);
        var patientAmountByInvoice = calcRows.GroupBy(x => x.InvoiceId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.VersionNo).First().PatientAmount);

        // Seluruh tender SUCCEEDED lintas SEMUA settlement InvoicePayment milik invoice-invoice
        // pada halaman ini - satu invoice bisa punya lebih dari satu settlement (mis. cicilan
        // kedua dibuka di wadah baru setelah wadah pertama SETTLED, lihat use-billing-settlement.js
        // komentar baris ~279).
        var settlementRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilSettlements.AsNoTracking()
                .Where(s => s.InvoiceId != null && invoiceIds.Contains(s.InvoiceId!.Value)
                    && s.Purpose == BillingSettlementPurposes.InvoicePayment)
                .Select(s => new { s.Id, InvoiceId = s.InvoiceId!.Value })
                .ToListAsync(cancellationToken);
        var settlementToInvoice = settlementRows.ToDictionary(s => s.Id, s => s.InvoiceId);
        var settlementIds = settlementRows.Select(s => s.Id).ToList();

        var tenderRows = settlementIds.Count == 0
            ? []
            : await _dbContext.BilTenders.AsNoTracking()
                .Where(t => settlementIds.Contains(t.SettlementId) && t.Status == BillingTenderStatuses.Succeeded)
                .Select(t => new
                {
                    t.Id,
                    t.SettlementId,
                    t.KwitansiNumber,
                    t.Amount,
                    t.CashTenderedAmount,
                    t.CashChangeAmount,
                    t.AttemptedAt
                })
                .ToListAsync(cancellationToken);
        var tendersByInvoice = tenderRows
            .GroupBy(t => settlementToInvoice[t.SettlementId])
            .ToDictionary(g => g.Key, g => g.OrderBy(t => t.AttemptedAt).ToList());

        var adjustmentRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilAdjustments.AsNoTracking()
                .Where(a => invoiceIds.Contains(a.InvoiceId) && a.Status == BillingAdjustmentStatuses.Posted && !a.IsDelete)
                .Select(a => new { a.InvoiceId, a.Direction, a.Amount })
                .ToListAsync(cancellationToken);
        var netAdjustmentByInvoice = adjustmentRows
            .GroupBy(a => a.InvoiceId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(a => a.Direction == BillingAdjustmentDirections.Credit ? a.Amount : -a.Amount));

        var invoiceStatusById = invoiceIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await _dbContext.BilInvoices.AsNoTracking()
                .Where(i => invoiceIds.Contains(i.Id))
                .ToDictionaryAsync(i => i.Id, i => i.Status, cancellationToken);

        // Pembayaran bersih yang sudah DIALOKASIKAN ke tiap invoice (tender + pemakaian deposit). Basis yang
        // sama dengan Cashier Overview dan GetPaymentPreviewAsync. Sebelumnya total dibayar hanya menjumlah
        // tender, sehingga invoice yang sebagian dibayar deposit tampak masih berutang sebesar deposit itu dan
        // tidak pernah berstatus LUNAS walau seluruh tagihan sudah tertutup. Pemakaian deposit tidak punya
        // tender, jadi tidak menjadi baris kwitansi di bawah.
        var allocationRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilPaymentAllocations.AsNoTracking()
                .Where(a => a.TargetType == BillingAllocationTargetTypes.Invoice
                    && invoiceIds.Contains(a.TargetId) && !a.IsDelete)
                .Select(a => new { a.TargetId, a.Amount, a.ReversesAllocationId })
                .ToListAsync(cancellationToken);
        var allocatedPaidByInvoice = allocationRows
            .GroupBy(a => a.TargetId)
            .ToDictionary(g => g.Key, g => g.Sum(a => a.ReversesAllocationId.HasValue ? -a.Amount : a.Amount));

        // Status penyelesaian per invoice (kas vs coverage non-tunai), dari sumber kanonik yang sama dengan Running Invoice.
        var settlementByInvoice = await LoadSettlementSummariesAsync(invoiceIds, cancellationToken);

        var items = page.Select(x =>
        {
            guarantorByEncounter.TryGetValue(x.EncounterId, out var guarantor);
            var tenders = tendersByInvoice.TryGetValue(x.Id, out var invoiceTenders)
                ? invoiceTenders
                : [];
            var tenderTotal = tenders.Sum(t => t.Amount);
            var totalPaid = allocatedPaidByInvoice.TryGetValue(x.Id, out var allocatedPaid) ? allocatedPaid : 0m;
            // Bagian yang sudah dibayar TANPA tender (pemakaian deposit). Dianggap masuk lebih dulu: deposit
            // biasanya dipakai sebelum sisanya dibayar tunai/QRIS/transfer, jadi tender pertama setelahnya
            // bukan "Pelunasan" kecuali memang sudah menutup seluruh kewajiban.
            var paidWithoutTender = Math.Max(0m, totalPaid - tenderTotal);
            var patientAmount = patientAmountByInvoice.TryGetValue(x.Id, out var pa) ? pa : 0m;
            string? claimMethod = guarantor?.InsuranceProviderId.HasValue == true
                && claimMethodByProvider.TryGetValue(guarantor.InsuranceProviderId.Value, out var cm)
                ? cm
                : null;

            netAdjustmentByInvoice.TryGetValue(x.Id, out var netAdj);
            var effectivePatientObligation = Math.Max(0m, patientAmount - netAdj);
            var outstanding = Math.Max(0m, effectivePatientObligation - totalPaid);
            var invoiceStatus = invoiceStatusById.TryGetValue(x.Id, out var st) ? st : string.Empty;

            var isFullyPaid = (outstanding <= 0m && (totalPaid > 0 || netAdj > 0 || patientAmount == 0))
                || invoiceStatus == BillingInvoiceStatuses.Closed;
            var paymentStatus = isFullyPaid
                ? "LUNAS"
                : (totalPaid > 0 ? "SEBAGIAN" : "BELUM_LUNAS");

            decimal running = paidWithoutTender;
            var historyTenders = tenders.Select(t =>
            {
                running += t.Amount;
                var isSettled = (isFullyPaid && running >= totalPaid)
                    || running >= effectivePatientObligation
                    || (effectivePatientObligation > 0 && Math.Abs(running - BillingPaymentRounding.RoundUp(effectivePatientObligation)) == 0);
                return new PaymentHistoryTenderResponse
                {
                    Id = t.Id,
                    SettlementId = t.SettlementId,
                    KwitansiNumber = t.KwitansiNumber ?? string.Empty,
                    Amount = t.Amount,
                    CashTenderedAmount = t.CashTenderedAmount,
                    CashChangeAmount = t.CashChangeAmount,
                    AttemptedAt = t.AttemptedAt,
                    TransactionClassification = isSettled ? "PELUNASAN" : "CICILAN",
                    PostTransactionStatus = isSettled ? "LUNAS" : "SEBAGIAN",
                    RemainingOutstanding = isSettled ? 0m : Math.Max(effectivePatientObligation - running, 0m)
                };
            }).ToList();

            settlementByInvoice.TryGetValue(x.Id, out var settlementSummary);

            return new PaymentHistoryItemResponse
            {
                Id = x.Id,
                InvoiceNumber = x.InvoiceNumber,
                VisitDate = x.VisitDate,
                MedicalRecordNumber = x.MedicalRecordNumber,
                PatientName = x.PatientName,
                ServiceType = x.ServiceType,
                PatientType = guarantor != null ? MapPaymentTypeLabel(guarantor.PaymentType) : "Tunai",
                GuarantorName = guarantor?.PaymentSourceNameSnapshot ?? "Tunai",
                ClaimMethod = claimMethod,
                TotalBillAmount = patientAmount,
                TotalPaidAmount = totalPaid,
                OutstandingAmount = outstanding,
                IsFullyPaid = isFullyPaid,
                PaymentStatus = paymentStatus,
                SettlementStatus = settlementSummary?.SettlementStatus ?? string.Empty,
                PatientPayableAmount = settlementSummary?.PatientPayable ?? 0m,
                PayerCoverageAmount = settlementSummary?.PayerCoverage ?? 0m,
                InternalBenefitAmount = settlementSummary?.InternalBenefit ?? 0m,
                EmployeeReceivableAmount = settlementSummary?.EmployeeReceivable ?? 0m,
                PatientReceivableAmount = settlementSummary?.PatientReceivable ?? 0m,
                ClosureDrift = settlementSummary?.ClosureDrift ?? "OK",
                Tenders = historyTenders
            };
        }).ToList();

        return new PagedResult<PaymentHistoryItemResponse>
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)request.PageSize),
            Items = items
        };
    }

    // Dedicated read model/query untuk halaman "Invoice & Billing Kasir" (Cashier Overview).
    // Dua-pass batch query (efisien, zero N+1) mengumpulkan data Pasien, Penjamin, Kalkulasi,
    // Riwayat Tender Succeeded, Deposit Rawat Inap, dan Reminder.
    public async Task<PagedResult<CashierBillingInvoiceListItemResponse>> GetCashierOverviewAsync(
        CashierBillingInvoiceQuery request, CancellationToken cancellationToken)
    {
        // 1. Evaluasi Status Default: Jika kosong, default ke OPEN (hanya invoice aktif, belum final/closed)
        var query = _dbContext.BilInvoices.AsNoTracking().Where(x => !x.IsDelete);

        string? statusFilter = request.Status;
        if (string.IsNullOrWhiteSpace(statusFilter))
        {
            statusFilter = BillingInvoiceStatuses.Open;
        }
        else if (statusFilter.Equals("ALL", StringComparison.OrdinalIgnoreCase) || statusFilter.Equals("SEMUA", StringComparison.OrdinalIgnoreCase))
        {
            statusFilter = null;
        }
        else
        {
            statusFilter = statusFilter.Trim().ToUpperInvariant();
        }

        if (!string.IsNullOrWhiteSpace(statusFilter))
        {
            query = query.Where(x => x.Status == statusFilter);
        }

        // 2. Evaluasi Tanggal & Timezone Aplikasi (WIB UTC+7): Default Hari Ini jika filter tanggal kosong
        var hasExplicitDates = request.StartDate.HasValue || request.EndDate.HasValue
            || request.VisitDateFrom.HasValue || request.VisitDateTo.HasValue
            || !string.IsNullOrWhiteSpace(request.PeriodPreset);

        var (cashierFrom, cashierTo) = ResolveDateRangeUtc(
            request.StartDate, request.EndDate, request.VisitDateFrom, request.VisitDateTo,
            hasExplicitDates ? request.PeriodPreset : "today");

        if (request.VisitDateFrom.HasValue && request.VisitDateTo.HasValue
            && request.VisitDateFrom.Value > request.VisitDateTo.Value)
        {
            throw new BillingInvoiceValidationException("Tanggal Mulai tidak boleh lebih besar dari Tanggal Akhir.");
        }

        if (!string.IsNullOrWhiteSpace(request.ServiceType))
        {
            var serviceType = request.ServiceType.Trim().ToUpperInvariant();
            query = query.Where(x => x.ServiceType == serviceType);
        }

        var joined =
            from invoice in query
            join encounter in _dbContext.RegPatientEncounters.AsNoTracking()
                on invoice.EncounterId equals encounter.Id into encounterGroup
            from encounter in encounterGroup.DefaultIfEmpty()
            join patient in _dbContext.MstPatients.AsNoTracking()
                on encounter.PatientId equals patient.Id into patientGroup
            from patient in patientGroup.DefaultIfEmpty()
            select new { invoice, encounter, patient };

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim().ToUpper();
            joined = joined.Where(x =>
                x.invoice.InvoiceNumber.ToUpper().Contains(search) ||
                (x.patient != null && x.patient.FullName.ToUpper().Contains(search)) ||
                (x.patient != null && x.patient.MedicalRecordNumber.ToUpper().Contains(search)) ||
                _dbContext.RegPatientEncounterGuarantors.Any(g =>
                    g.EncounterId == x.invoice.EncounterId &&
                    g.IsActive && !g.IsDelete &&
                    EF.Functions.Like(g.PaymentSourceNameSnapshot, $"%{search}%")));
        }

        if (cashierFrom.HasValue)
            joined = joined.Where(x => (x.encounter != null ? x.encounter.EncounterDate : (x.invoice.InvoiceDate ?? x.invoice.CreateDateTime)) >= cashierFrom.Value);
        if (cashierTo.HasValue)
            joined = joined.Where(x => (x.encounter != null ? x.encounter.EncounterDate : (x.invoice.InvoiceDate ?? x.invoice.CreateDateTime)) <= cashierTo.Value);

        var total = await joined.CountAsync(cancellationToken);
        var page = await joined
            .OrderByDescending(x => x.encounter != null ? x.encounter.EncounterDate : x.invoice.CreateDateTime)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(x => new
            {
                x.invoice.Id,
                x.invoice.EncounterId,
                x.invoice.InvoiceNumber,
                x.invoice.ServiceType,
                x.invoice.Status,
                x.invoice.InvoiceDate,
                x.invoice.CreateDateTime,
                PatientId = x.patient != null ? x.patient.Id : Guid.Empty,
                PatientName = x.patient != null ? x.patient.FullName : string.Empty,
                MedicalRecordNumber = x.patient != null ? x.patient.MedicalRecordNumber : string.Empty,
                EncounterType = x.encounter != null ? x.encounter.EncounterType.ToString() : string.Empty,
                VisitDate = x.encounter != null ? (DateTime?)x.encounter.EncounterDate : null,
                // Fallback jumlah item aktif (Quantity × UnitPrice) tanpa kalkulasi: dipakai bila
                // BilCalculationVersion belum ada (invoice baru, belum di-recalculate eksplisit).
                // Untuk pasien Tunai/Cash ini adalah nilai terbaik yang tersedia dari data invoice;
                // untuk penjamin asuransi/perusahaan tidak relevan karena coverage-nya belum diketahui.
                RunningGrossAmount = x.invoice.Items
                    .Where(i => !i.IsDelete && i.Status != BillingInvoiceItemStatuses.Voided)
                    .Sum(i => i.Quantity * i.UnitPrice)
            })
            .ToListAsync(cancellationToken);

        var invoiceIds = page.Select(x => x.Id).ToList();
        var encounterIds = page.Select(x => x.EncounterId).Distinct().ToList();

        // 4. Batch query Penjamin & Payer
        var guarantorRows = encounterIds.Count == 0
            ? []
            : await _dbContext.RegPatientEncounterGuarantors.AsNoTracking()
                .Where(x => encounterIds.Contains(x.EncounterId) && x.IsActive && !x.IsDelete)
                .OrderByDescending(x => x.IsPrimary)
                .ThenBy(x => x.Priority)
                .Select(x => new
                {
                    x.EncounterId,
                    x.PaymentType,
                    x.PaymentSourceNameSnapshot,
                    x.InsuranceProviderId,
                    x.CompanyGuarantorId
                })
                .ToListAsync(cancellationToken);
        var guarantorByEncounter = guarantorRows.GroupBy(x => x.EncounterId).ToDictionary(g => g.Key, g => g.First());

        var providerIds = guarantorByEncounter.Values
            .Where(x => x.InsuranceProviderId.HasValue).Select(x => x.InsuranceProviderId!.Value).Distinct().ToList();
        var claimMethodByProvider = providerIds.Count == 0
            ? new Dictionary<Guid, string?>()
            : await _dbContext.MstInsuranceProviders.AsNoTracking()
                .Where(x => providerIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => (string?)x.ClaimMethod, cancellationToken);

        // 5. Batch query Kalkulasi Terakhir (TotalBillAmount / TotalInvoiceAmount)
        var calcRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilCalculationVersions.AsNoTracking()
                .Where(x => invoiceIds.Contains(x.InvoiceId))
                .Select(x => new
                {
                    x.InvoiceId,
                    x.VersionNo,
                    x.PatientAmount,
                    x.GrossAmount,
                    x.AdministrationFeeAmount,
                    x.RoomChargeAmount,
                    x.ItemDiscount,
                    x.TaxAmount,
                    x.RoundingAmount,
                    x.CalculatedAt
                })
                .ToListAsync(cancellationToken);
        var latestCalcByInvoice = calcRows.GroupBy(x => x.InvoiceId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.VersionNo).First());

        // 5b. BE-BKC-FIX-020 / K-07: kekinian hitungan. Aturannya sama dengan penjaga finalisasi
        // (BillingFinalizationService.IsCalculationCurrentAsync): item atau diskon yang berubah
        // sesudah waktu hitungan membuat angka hitungan tertinggal. Dibaca dalam batch, tanpa
        // menulis hitungan baru hanya karena daftar dibuka.
        var latestItemChangeRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilInvoiceItems.AsNoTracking()
                .Where(x => invoiceIds.Contains(x.InvoiceId))
                .GroupBy(x => x.InvoiceId)
                .Select(g => new { InvoiceId = g.Key, Latest = g.Max(x => x.UpdateDateTime ?? x.CreateDateTime) })
                .ToListAsync(cancellationToken);
        var latestDiscountChangeRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilDiscountApplications.AsNoTracking()
                .Where(x => invoiceIds.Contains(x.InvoiceId))
                .GroupBy(x => x.InvoiceId)
                .Select(g => new { InvoiceId = g.Key, Latest = g.Max(x => x.UpdateDateTime ?? x.CreateDateTime) })
                .ToListAsync(cancellationToken);
        var latestChangeByInvoice = latestItemChangeRows.Concat(latestDiscountChangeRows)
            .GroupBy(x => x.InvoiceId)
            .ToDictionary(g => g.Key, g => g.Max(x => x.Latest));

        // 5c. Pelayanan eligible yang belum menjadi item invoice (sama dengan penjaga finalisasi).
        var pendingChargeByEncounter = await BillingPendingChargeQuery.CountByEncounterAsync(
            _dbContext, encounterIds, cancellationToken);

        // 6. Batch query Settlement & Tender SUCCEEDED
        var settlementRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilSettlements.AsNoTracking()
                .Where(s => s.InvoiceId != null && invoiceIds.Contains(s.InvoiceId!.Value)
                    && s.Purpose == BillingSettlementPurposes.InvoicePayment)
                .Select(s => new { s.Id, InvoiceId = s.InvoiceId!.Value })
                .ToListAsync(cancellationToken);
        var settlementToInvoice = settlementRows.ToDictionary(s => s.Id, s => s.InvoiceId);
        var settlementIds = settlementRows.Select(s => s.Id).ToList();

        var tenderRows = settlementIds.Count == 0
            ? []
            : await _dbContext.BilTenders.AsNoTracking()
                .Where(t => settlementIds.Contains(t.SettlementId) && t.Status == BillingTenderStatuses.Succeeded)
                .Select(t => new { t.Id, t.SettlementId, t.Amount, t.AttemptedAt })
                .ToListAsync(cancellationToken);
        var tendersByInvoice = tenderRows
            .GroupBy(t => settlementToInvoice[t.SettlementId])
            .ToDictionary(g => g.Key, g => g.ToList());

        // 6b. Batch query komponen "sisa tagihan pasien" kanonik - formula yang sama dengan
        // BillingFinancialExceptionService/BillingSettlementService/BillingFinalizationService
        // .CalculateOutstandingAsync, supaya OutstandingAmount di Cashier Overview konsisten
        // dengan Menu Pembayaran (bukan sekadar PatientAmount - raw tender succeeded).
        var allocationRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilPaymentAllocations.AsNoTracking()
                .Where(a => a.TargetType == BillingAllocationTargetTypes.Invoice
                    && invoiceIds.Contains(a.TargetId) && !a.IsDelete)
                .Select(a => new { a.TargetId, a.Amount, a.ReversesAllocationId })
                .ToListAsync(cancellationToken);
        var paidAmountByInvoice = allocationRows
            .GroupBy(a => a.TargetId)
            .ToDictionary(g => g.Key, g => g.Sum(a => a.ReversesAllocationId.HasValue ? -a.Amount : a.Amount));

        var allocationExcessRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilRefundableCredits.AsNoTracking()
                .Where(c => invoiceIds.Contains(c.InvoiceId)
                    && c.SourceType == BillingRefundableCreditSourceTypes.AllocationExcess && !c.IsDelete)
                .Select(c => new { c.InvoiceId, c.AvailableAmount })
                .ToListAsync(cancellationToken);
        var allocationExcessByInvoice = allocationExcessRows
            .GroupBy(c => c.InvoiceId)
            .ToDictionary(g => g.Key, g => g.Sum(c => c.AvailableAmount));

        // writeOffTotal HANYA menyaring kategori PATIENT_AR (selaras dengan BE-BKC-029/BKC-DES-024):
        // write-off residual non-billable tidak pernah jadi tanggungan pasien, jadi tidak boleh
        // ikut mengurangi outstanding di sini.
        var writeOffRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilWriteOffCases.AsNoTracking()
                .Where(w => invoiceIds.Contains(w.InvoiceId)
                    && w.Status == BillingWriteOffCaseStatuses.Posted
                    && w.Category == BillingWriteOffCategories.PatientAr && !w.IsDelete)
                .Select(w => new { w.InvoiceId, w.Amount })
                .ToListAsync(cancellationToken);
        var writeOffTotalByInvoice = writeOffRows
            .GroupBy(w => w.InvoiceId)
            .ToDictionary(g => g.Key, g => g.Sum(w => w.Amount));

        var residualCaseIdRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilWriteOffCases.AsNoTracking()
                .Where(w => invoiceIds.Contains(w.InvoiceId) && w.Category == BillingWriteOffCategories.NonBillableResidual)
                .Select(w => w.Id)
                .ToListAsync(cancellationToken);
        var residualCaseIdSet = residualCaseIdRows.ToHashSet();

        var adjustmentRows = invoiceIds.Count == 0
            ? []
            : await _dbContext.BilAdjustments.AsNoTracking()
                .Where(j => invoiceIds.Contains(j.InvoiceId)
                    && j.Status == BillingAdjustmentStatuses.Posted && !j.IsDelete)
                .Select(j => new { j.InvoiceId, j.Amount, j.Direction, j.ReversesWriteOffCaseId })
                .ToListAsync(cancellationToken);
        var adjustmentNetByInvoice = adjustmentRows
            .Where(j => j.ReversesWriteOffCaseId == null || !residualCaseIdSet.Contains(j.ReversesWriteOffCaseId.Value))
            .GroupBy(j => j.InvoiceId)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(j => j.Direction == BillingAdjustmentDirections.Credit ? j.Amount : -j.Amount));

        // 7. Batch query Deposit untuk RANAP
        var ranapEncounterIds = page
            .Where(x => IsRanap(x.ServiceType, x.EncounterType))
            .Select(x => x.EncounterId)
            .Distinct()
            .ToList();

        var depositAccounts = ranapEncounterIds.Count == 0
            ? []
            : await _dbContext.BilDepositAccounts.AsNoTracking()
                .Include(x => x.Movements)
                .Where(x => ranapEncounterIds.Contains(x.EncounterId) && !x.IsDelete)
                .ToListAsync(cancellationToken);
        var depositByEncounter = depositAccounts.ToDictionary(x => x.EncounterId, x => x);

        var episodes = ranapEncounterIds.Count == 0
            ? []
            : await _dbContext.Set<InpEpisode>().AsNoTracking()
                .Where(x => ranapEncounterIds.Contains(x.EncounterId) && !x.IsDelete)
                .ToListAsync(cancellationToken);
        var episodeByEncounter = episodes.ToDictionary(x => x.EncounterId, x => x);

        var nowOffset = DateTimeOffset.UtcNow;
        var activePolicies = await _dbContext.MstDepositPolicies.AsNoTracking()
            .Where(x => x.IsActive && !x.IsDelete && !x.IsCancel
                && x.EffectiveFrom <= nowOffset && (x.EffectiveTo == null || x.EffectiveTo > nowOffset))
            .ToListAsync(cancellationToken);

        // 8. Batch query Reminders (dengan safe fallback jika tabel belum dimigrasikan)
        var remindersByInvoice = new Dictionary<Guid, List<BilPaymentReminder>>();
        try
        {
            var reminderRows = await _dbContext.BilPaymentReminders.AsNoTracking()
                .Where(x => invoiceIds.Contains(x.InvoiceId) && !x.IsDelete)
                .ToListAsync(cancellationToken);
            remindersByInvoice = reminderRows.GroupBy(x => x.InvoiceId).ToDictionary(g => g.Key, g => g.ToList());
        }
        catch (Exception)
        {
            // Table BilPaymentReminder might not exist yet on remote DB
        }

        // 9. Susun Items Response
        var items = page.Select(x =>
        {
            guarantorByEncounter.TryGetValue(x.EncounterId, out var guarantor);
            var isRanap = IsRanap(x.ServiceType, x.EncounterType);

            string? claimMethod = guarantor?.InsuranceProviderId.HasValue == true
                && claimMethodByProvider.TryGetValue(guarantor.InsuranceProviderId.Value, out var cm)
                ? cm
                : null;

            var tenders = tendersByInvoice.TryGetValue(x.Id, out var invTenders)
                ? invTenders
                : [];
            DateTimeOffset? lastPaymentAt = tenders.Count > 0 ? tenders.Max(t => (DateTimeOffset?)t.AttemptedAt) : null;

            latestCalcByInvoice.TryGetValue(x.Id, out var calc);

            // BUG FIX (BE-BKC-FIX-OUTSTANDING): bila BilCalculationVersion belum ada (invoice baru
            // yang belum di-recalculate eksplisit), patientAmount ?? 0m menghasilkan outstanding = 0
            // meski item aktif sudah ada, menyebabkan List menampilkan Sisa Pembayaran = Rp 0 sementara
            // Detail (calculation-preview, live-calc) menampilkan angka yang benar.
            //
            // Fallback: untuk pasien Tunai/Cash (atau encounter tanpa penjamin), gunakan
            // RunningGrossAmount (sum(Qty × UnitPrice) item aktif non-void) karena:
            //   • Tidak ada penjamin → tidak ada coverage → patientAmount ≡ grossAmount pre-tax
            //   • Lebih baik daripada Rp 0 yang menyesatkan kasir
            // Untuk asuransi/penjamin perusahaan tetap 0 karena coverage-nya belum diketahui;
            // mereka HARUS recalculate lebih dulu sebelum data akurat tersedia.
            //
            // CATATAN: fallback ini HANYA aktif bila calc null. Begitu recalculate dijalankan
            // (BilCalculationVersion terbentuk), calc.PatientAmount yang authoritative dipakai.
            var isCashPayer = guarantor == null || guarantor.PaymentType == EncounterPaymentType.Cash;
            var patientAmount = calc?.PatientAmount
                ?? (isCashPayer ? x.RunningGrossAmount : 0m);

            // BE-BKC-FIX-020: tanpa hitungan, atau dengan hitungan yang tertinggal, angka di atas
            // hanya perkiraan. Ditandai supaya layar tidak menyajikannya sebagai kewajiban pasti —
            // terutama Rp0 penjamin yang tanggungannya belum diketahui.
            var calculationState = calc is null
                ? CashierCalculationStates.NotCalculated
                : latestChangeByInvoice.TryGetValue(x.Id, out var latestChange)
                    && latestChange > calc.CalculatedAt.UtcDateTime
                    ? CashierCalculationStates.Stale
                    : CashierCalculationStates.Current;

            // Gross sebelum coverage penjamin (subtotal + admin/room + tax - diskon item, sebelum
            // waterfall insurance/company-guarantor) - direkonstruksi dari kolom yang sudah dipersist
            // BillingCalculationService.CalculateAsync, TANPA menghitung ulang pajak/diskon di sini.
            // Fallback ke RunningGrossAmount (tanpa tax/admin/room) bila calc belum ada.
            var totalInvoiceAmount = calc is null
                ? x.RunningGrossAmount
                : calc.GrossAmount + calc.AdministrationFeeAmount + calc.RoomChargeAmount
                    - calc.ItemDiscount + calc.TaxAmount + calc.RoundingAmount;

            // paidAmount berbasis payment allocation (bukan raw tender sukses), supaya konsisten
            // dengan basis formula outstanding di bawah.
            var paidAmount = paidAmountByInvoice.TryGetValue(x.Id, out var paid) ? paid : 0m;
            var allocationExcess = allocationExcessByInvoice.TryGetValue(x.Id, out var excess) ? excess : 0m;
            var writeOffTotal = writeOffTotalByInvoice.TryGetValue(x.Id, out var wo) ? wo : 0m;
            var adjustmentNet = adjustmentNetByInvoice.TryGetValue(x.Id, out var adj) ? adj : 0m;
            var outstanding = Math.Max(
                0m, patientAmount - paidAmount + allocationExcess - writeOffTotal - adjustmentNet);

            string paymentStatus;
            if (outstanding <= 0 && (patientAmount > 0 || paidAmount > 0))
                paymentStatus = CashierPaymentStatuses.Paid;
            else if (paidAmount > 0 && outstanding > 0)
                paymentStatus = CashierPaymentStatuses.Partial;
            else
                paymentStatus = CashierPaymentStatuses.Unpaid;

            // Deposit calculation
            bool hasDepositAccount = false;
            decimal depositAvailable = 0m;
            decimal depositReceived = 0m;
            decimal depositAllocated = 0m;
            decimal policyShortfall = 0m;
            decimal finalBillShortfall = 0m;
            decimal outstandingTopUp = 0m;
            string depositStatus = CashierDepositStatuses.NotApplicable;

            if (isRanap)
            {
                depositByEncounter.TryGetValue(x.EncounterId, out var account);
                episodeByEncounter.TryGetValue(x.EncounterId, out var ep);
                hasDepositAccount = account != null;

                if (account != null)
                {
                    var activeMovements = account.Movements.Where(m => !m.IsDelete).ToList();
                    var topUp = activeMovements.Where(m => m.MovementType == BillingDepositMovementTypes.TopUp).Sum(m => m.Amount);
                    var reversal = activeMovements.Where(m => m.MovementType == BillingDepositMovementTypes.Reversal).Sum(m => m.Amount);
                    depositReceived = Math.Max(0m, topUp - reversal);
                    depositAllocated = activeMovements.Where(m => m.MovementType == BillingDepositMovementTypes.Allocation).Sum(m => m.Amount);
                    depositAvailable = account.AvailableBalance;
                }

                var gId = guarantor?.InsuranceProviderId ?? guarantor?.CompanyGuarantorId;
                var classId = ep != null && ep.PatientClassId != Guid.Empty ? (Guid?)ep.PatientClassId : null;
                var policy = ResolveDepositPolicy(activePolicies, gId, classId);

                if (policy != null && policy.IsRequired && policy.MinimumAmount > 0)
                {
                    policyShortfall = Math.Max(0m, policy.MinimumAmount - depositReceived);
                }
                finalBillShortfall = Math.Max(0m, patientAmount - depositAllocated - depositAvailable);
                outstandingTopUp = policyShortfall;

                if (!hasDepositAccount || depositReceived == 0)
                    depositStatus = CashierDepositStatuses.NoDeposit;
                else if (depositAllocated > 0 && depositAvailable == 0)
                    depositStatus = CashierDepositStatuses.Exhausted;
                else if (depositAllocated > 0)
                    depositStatus = CashierDepositStatuses.Used;
                else if (depositReceived > 0 && depositAllocated == 0)
                    depositStatus = CashierDepositStatuses.AvailableNotUsed;
                else
                    depositStatus = CashierDepositStatuses.NoDeposit;
            }

            // Billing Age Days
            var startBillingDate = x.InvoiceDate?.Date ?? x.CreateDateTime.Date;
            var billingAgeDays = Math.Max(0, (DateTime.UtcNow.Date - startBillingDate).Days);

            // Reminders
            var reminders = remindersByInvoice.TryGetValue(x.Id, out var remList) ? remList : [];
            var reminderCount = reminders.Count;
            DateTime? lastReminderAt = reminderCount > 0 ? reminders.Max(r => r.SentAt) : null;
            string reminderStatus;
            if (paymentStatus == CashierPaymentStatuses.Paid)
                reminderStatus = CashierReminderStatuses.NotApplicable;
            else if (reminderCount > 0)
                reminderStatus = CashierReminderStatuses.Sent;
            else
                reminderStatus = CashierReminderStatuses.NeverSent;

            bool canSendReminder = outstanding > 0;
            bool hasInsurance = guarantor != null && (guarantor.PaymentType == EncounterPaymentType.Insurance || guarantor.InsuranceProviderId.HasValue);

            return new CashierBillingInvoiceListItemResponse
            {
                InvoiceId = x.Id,
                EncounterId = x.EncounterId,
                InvoiceNumber = x.InvoiceNumber,
                PatientId = x.PatientId,
                MedicalRecordNumber = x.MedicalRecordNumber,
                PatientName = x.PatientName,
                EncounterType = x.EncounterType,
                ServiceType = x.ServiceType,
                PatientType = guarantor != null ? MapPaymentTypeLabel(guarantor.PaymentType) : "Tunai",
                GuarantorName = guarantor?.PaymentSourceNameSnapshot ?? "Tunai",
                ClaimMethod = claimMethod,
                HasInsurancePayer = hasInsurance,
                VisitDate = x.VisitDate,
                CreateDateTime = x.CreateDateTime,
                TotalInvoiceAmount = totalInvoiceAmount,
                TotalBillAmount = patientAmount,
                LastSuccessfulPaymentAt = lastPaymentAt,
                TotalPaidAmount = paidAmount,
                OutstandingAmount = outstanding,
                PaymentStatus = paymentStatus,
                CalculationState = calculationState,
                CalculatedAt = calc?.CalculatedAt,
                RunningGrossAmount = x.RunningGrossAmount,
                IsPatientAmountProvisional = calculationState != CashierCalculationStates.Current,
                IsCashPayer = isCashPayer,
                PendingChargeCount = pendingChargeByEncounter.GetValueOrDefault(x.EncounterId),
                HasDepositAccount = hasDepositAccount,
                DepositAvailableBalance = depositAvailable,
                DepositTotalReceived = depositReceived,
                DepositTotalAllocated = depositAllocated,
                DepositPolicyShortfallAmount = policyShortfall,
                DepositFinalBillShortfallAmount = finalBillShortfall,
                DepositOutstandingTopUp = outstandingTopUp,
                DepositStatus = depositStatus,
                BillingAgeDays = billingAgeDays,
                ReminderCount = reminderCount,
                LastReminderAt = lastReminderAt,
                ReminderStatus = reminderStatus,
                CanSendReminder = canSendReminder
            };
        }).ToList();

        return new PagedResult<CashierBillingInvoiceListItemResponse>
        {
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)request.PageSize),
            Items = items
        };
    }

    private static bool IsRanap(string serviceType, string encounterType)
    {
        return string.Equals(serviceType, "RANAP", StringComparison.OrdinalIgnoreCase)
            || string.Equals(encounterType, "Inpatient", StringComparison.OrdinalIgnoreCase)
            || string.Equals(encounterType, "RANAP", StringComparison.OrdinalIgnoreCase);
    }

    private static MstDepositPolicy? ResolveDepositPolicy(
        List<MstDepositPolicy> activePolicies, Guid? guarantorId, Guid? patientClassId)
    {
        return (guarantorId.HasValue && patientClassId.HasValue
                ? activePolicies.FirstOrDefault(x => x.GuarantorId == guarantorId.Value && x.PatientClassId == patientClassId.Value)
                : null)
            ?? (guarantorId.HasValue
                ? activePolicies.FirstOrDefault(x => x.GuarantorId == guarantorId.Value && x.PatientClassId == null)
                : null)
            ?? (patientClassId.HasValue
                ? activePolicies.FirstOrDefault(x => x.GuarantorId == null && x.PatientClassId == patientClassId.Value)
                : null)
            ?? activePolicies.FirstOrDefault(x => x.GuarantorId == null && x.PatientClassId == null);
    }

    /// <summary>FIN Fase 4 / BIL-BE-06: basis jumlah dan invarian versi kalkulasi berlaku. Baca-saja.</summary>
    public async Task<InvoiceFinancialBasisResponse> GetFinancialBasisAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await _dbContext.BilInvoices.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Invoice Billing tidak ditemukan.");
        var items = await _dbContext.BilInvoiceItems.AsNoTracking()
            .Where(x => x.InvoiceId == id && !x.IsDelete)
            .ToListAsync(cancellationToken);
        var version = await _dbContext.BilCalculationVersions.AsNoTracking()
            .Where(x => x.InvoiceId == id && !x.IsDelete && x.VersionNo == invoice.CurrentCalculationVersion)
            .FirstOrDefaultAsync(cancellationToken);

        return BillingInvoiceInvariants.Evaluate(invoice, version, items);
    }

    public async Task<InvoiceDetailResponse> GetDetailAsync(Guid id, CancellationToken cancellationToken)
    {
        // AsSplitQuery: Items dan DiscountApplications adalah dua collection bersaudara. Dalam satu query,
        // keduanya saling dikalikan (item x diskon) sehingga jumlah baris yang dikirim database membengkak.
        // Dipecah menjadi query terpisah per collection, jumlah barisnya hanya dijumlahkan.
        var invoice = await _dbContext.BilInvoices.AsNoTracking().AsSplitQuery()
            .Include(x => x.Items).ThenInclude(x => x.Category)
            .Include(x => x.Items).ThenInclude(x => x.Tariff).ThenInclude(x => x!.Drug).ThenInclude(x => x!.DispenseUnitMeasurement)
            .Include(x => x.DiscountApplications).ThenInclude(x => x.DiscountPolicy)
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Invoice Billing tidak ditemukan.");

        // Hanya versi kalkulasi yang sedang berlaku yang dikirim (kontrak BIL-API-1.0: field calculationVersions
        // tetap ada, isinya satu elemen). Setiap versi membawa BreakdownSnapshot (jsonb) yang besar dan
        // bertambah setiap kalkulasi ulang, sedangkan layar kasir hanya membaca versi yang berlaku
        // (use-menu-pembayaran.js dan billing-invoice-calculation-breakdown.js). Bila versi yang berlaku
        // tidak ada barisnya, versi tertinggi dipakai - sama dengan cadangan yang dipakai frontend.
        var currentVersion = await _dbContext.BilCalculationVersions.AsNoTracking()
            .FirstOrDefaultAsync(x => x.InvoiceId == id && !x.IsDelete && x.VersionNo == invoice.CurrentCalculationVersion, cancellationToken)
            ?? await _dbContext.BilCalculationVersions.AsNoTracking()
                .Where(x => x.InvoiceId == id && !x.IsDelete)
                .OrderByDescending(x => x.VersionNo)
                .FirstOrDefaultAsync(cancellationToken);
        if (currentVersion is not null) invoice.CalculationVersions.Add(currentVersion);

        var response = await MapDetailAsync(invoice, false, cancellationToken);
        response.Patient = await LoadPatientSummaryAsync(invoice.EncounterId, cancellationToken);

        decimal patientAmount = currentVersion?.PatientAmount ?? 0m;

        // Total dibayar = pembayaran bersih yang sudah DIALOKASIKAN ke invoice: tender sukses dan pemakaian
        // deposit RANAP. Basis yang sama dengan Cashier Overview dan GetPaymentPreviewAsync, serta dengan
        // sisa tagihan (outstanding) di bawah. Sebelumnya hanya menjumlah tender SUCCEEDED; pemakaian deposit
        // tidak punya tender, sehingga invoice yang baru dibayar sebagian oleh deposit berstatus BELUM_LUNAS
        // (bukan SEBAGIAN) dan "Total Dibayar" mengabaikan deposit itu.
        var totalPaid = await _dbContext.BilPaymentAllocations.AsNoTracking()
            .Where(x => x.TargetType == BillingAllocationTargetTypes.Invoice && x.TargetId == id && !x.IsDelete)
            .SumAsync(x => (decimal?)(x.ReversesAllocationId.HasValue ? -x.Amount : x.Amount), cancellationToken) ?? 0m;

        // CalculateOutstandingAsync menuntut versi kalkulasi yang sudah ada (pemanggil yang menjamin).
        // Invoice yang belum punya BilCalculationVersion (currentVersion null) memakai hitungan
        // cadangan, sama seperti ketika layanan penutupan tidak tersedia - bukan melempar 500.
        decimal outstanding;
        if (_closureService != null && currentVersion is not null)
        {
            outstanding = await _closureService.CalculateOutstandingAsync(invoice, currentVersion, cancellationToken);
        }
        else
        {
            outstanding = Math.Max(patientAmount - totalPaid, 0m);
        }

        var isFullyPaid = invoice.Status == BillingInvoiceStatuses.Closed
            || (outstanding <= 0 && (patientAmount > 0 || totalPaid > 0))
            || (patientAmount == 0 && invoice.Status != BillingInvoiceStatuses.Open);

        response.TotalPaidAmount = totalPaid;
        response.OutstandingAmount = outstanding;
        response.IsFullyPaid = isFullyPaid;
        response.PaymentStatus = isFullyPaid
            ? "LUNAS"
            : (totalPaid > 0 ? "SEBAGIAN" : "BELUM_LUNAS");

        // Status penyelesaian + coverage non-tunai (additive): rumus dan sumber sama dengan Running Invoice, sehingga daftar
        // dan Halaman Pembayaran selalu sepakat. IsFullyPaid/PaymentStatus lama di atas tidak diubah (kompatibilitas).
        var settlementByInvoice = await LoadSettlementSummariesAsync(new[] { id }, cancellationToken);
        settlementByInvoice.TryGetValue(id, out var settlementSummary);
        ApplySettlementSummary(response, settlementSummary);

        return response;
    }

    /// <summary>
    /// Preview pembayaran dan pembulatan kasir sebelum pembayaran diproses (BE-07).
    /// Mengembalikan nominal awal, selisih pembulatan (mis. tunai ke Rupiah penuh), dan nominal efektif.
    /// </summary>
    public async Task<PaymentPreviewResponse> GetPaymentPreviewAsync(
        Guid invoiceId,
        string? paymentMethodCode,
        CancellationToken cancellationToken)
    {
        var invoice = await _dbContext.BilInvoices.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == invoiceId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Invoice tidak ditemukan.");

        var calculation = await _dbContext.BilCalculationVersions.AsNoTracking()
            .FirstOrDefaultAsync(x => x.InvoiceId == invoice.Id && !x.IsDelete && x.VersionNo == invoice.CurrentCalculationVersion, cancellationToken)
            ?? await _dbContext.BilCalculationVersions.AsNoTracking()
                .Where(x => x.InvoiceId == invoice.Id && !x.IsDelete)
                .OrderByDescending(x => x.VersionNo)
                .FirstOrDefaultAsync(cancellationToken)
            ?? throw new BillingInvoiceValidationException("Invoice belum memiliki hasil perhitungan terkini.");

        var closureService = _closureService ?? new BillingInvoiceClosureService(_dbContext);
        var outstanding = await closureService.CalculateOutstandingAsync(invoice, calculation, cancellationToken);

        var paidAmount = await _dbContext.BilPaymentAllocations.AsNoTracking()
            .Where(x => x.TargetType == BillingAllocationTargetTypes.Invoice && x.TargetId == invoice.Id && !x.IsDelete)
            .SumAsync(x => (decimal?)(x.ReversesAllocationId.HasValue ? -x.Amount : x.Amount), cancellationToken) ?? 0m;

        var method = (paymentMethodCode ?? "CASH").Trim().ToUpperInvariant();
        var isCash = method is "CASH" or "TUNAI";

        var roundingAdjustment = 0m;
        var effectivePayable = outstanding;

        // BE-BKC-FIX-027: pembulatan ke atas berlaku untuk semua metode pembayaran, bukan hanya tunai.
        if (outstanding > 0m)
        {
            var rounded = BillingPaymentRounding.RoundUp(outstanding);
            roundingAdjustment = rounded - outstanding;
            effectivePayable = rounded;
        }

        var isFullyPaid = outstanding <= 0m || invoice.Status == BillingInvoiceStatuses.Closed;
        var paymentStatus = isFullyPaid ? "LUNAS" : (paidAmount > 0m ? "SEBAGIAN" : "BELUM_LUNAS");

        return new PaymentPreviewResponse
        {
            InvoiceId = invoice.Id,
            OriginalPayableAmount = outstanding,
            PaymentMethodType = isCash ? "CASH" : method,
            RoundingAdjustmentAmount = roundingAdjustment,
            EffectivePayableAmount = effectivePayable,
            ActualPaidAmount = paidAmount,
            NetAllocatedAmount = paidAmount,
            OutstandingAmount = outstanding,
            PaymentStatus = paymentStatus,
            InvoiceLifecycleStatus = invoice.Status,
            // Nama properti dipertahankan demi kompatibilitas kontrak; maknanya kini "pembulatan diterapkan" (semua metode).
            IsCashRoundingApplied = roundingAdjustment != 0m,
            Description = roundingAdjustment != 0m
                ? $"Pembulatan ke atas ke Rupiah penuh: {(roundingAdjustment > 0 ? "+" : "")}{roundingAdjustment:N2}"
                : "Nominal pembayaran eksak."
        };
    }

    public async Task<EncounterChargeSummaryResponse> GetChargeSummaryByEncounterAsync(
        Guid encounterId,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        if (encounterId == Guid.Empty)
            throw new BillingInvoiceValidationException("EncounterId wajib diisi.");

        var invoices = await _dbContext.BilInvoices.AsNoTracking()
            .Where(x => x.EncounterId == encounterId && !x.IsDelete)
            .OrderByDescending(x => x.CreateDateTime)
            .Select(x => new
            {
                x.Id,
                x.InvoiceNumber,
                x.ServiceType,
                x.Status,
                x.CurrentCalculationVersion
            })
            .ToListAsync(cancellationToken);

        if (invoices.Count == 0)
            throw new KeyNotFoundException("Belum ada invoice untuk kunjungan ini.");

        var invoice = invoices[0];

        // Sumber angkanya sama dengan yang dipakai Menu Pembayaran, sehingga rekap per kategori
        // dan total di layar tidak mungkin berbeda.
        var calculation = await _calculationService.PreviewCalculationAsync(
            invoice.Id, actorUserId, cancellationToken);
        var breakdown = calculation.Breakdown;

        var grouped = breakdown.Items
            .GroupBy(x => new { x.CategoryId, x.CategoryCode })
            .Select(group => new ChargeCategorySummaryResponse
            {
                CategoryId = group.Key.CategoryId,
                CategoryCode = group.Key.CategoryCode,
                Kind = ChargeSummaryKinds.Item,
                ItemCount = group.Count(),
                GrossAmount = group.Sum(x => x.GrossAmount),
                DiscountAmount = group.Sum(x => x.ItemDiscount),
                TaxAmount = group.Sum(x => x.TaxAmount),
                NetAmount = group.Sum(x => x.NetAmount)
            })
            .ToList();

        // Nama kategori tidak dibawa CalculationItemResponse (hanya kode), sedangkan layar
        // membutuhkannya - jadi diambil sekali untuk seluruh kategori yang muncul.
        var categoryIds = grouped.Where(x => x.CategoryId.HasValue)
            .Select(x => x.CategoryId!.Value).Distinct().ToList();
        var categoryNames = categoryIds.Count == 0
            ? new Dictionary<Guid, string>()
            : await _dbContext.Set<MstTariffCategory>().AsNoTracking()
                .Where(x => categoryIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id, x => x.TariffCategoryName, cancellationToken);

        foreach (var row in grouped)
        {
            row.CategoryName = row.CategoryId.HasValue
                && categoryNames.TryGetValue(row.CategoryId.Value, out var name)
                    ? name
                    : row.CategoryCode;
        }

        var categories = grouped
            .OrderBy(x => x.CategoryName)
            .ToList();

        var administrationFee = breakdown.AdministrationFee.AppliedAmount;
        if (administrationFee != 0)
        {
            categories.Add(new ChargeCategorySummaryResponse
            {
                CategoryCode = "ADMINISTRATION_FEE",
                CategoryName = "Biaya Administrasi",
                Kind = ChargeSummaryKinds.AdministrationFee,
                ItemCount = 1,
                GrossAmount = administrationFee,
                NetAmount = administrationFee
            });
        }

        var roomCharge = breakdown.RoomCharge.AppliedAmount;
        if (roomCharge != 0)
        {
            categories.Add(new ChargeCategorySummaryResponse
            {
                CategoryCode = "ROOM_CHARGE",
                CategoryName = "Biaya Kamar",
                Kind = ChargeSummaryKinds.RoomCharge,
                ItemCount = breakdown.RoomCharge.Segments.Count,
                GrossAmount = roomCharge,
                NetAmount = roomCharge
            });
        }

        return new EncounterChargeSummaryResponse
        {
            EncounterId = encounterId,
            InvoiceId = invoice.Id,
            InvoiceNumber = invoice.InvoiceNumber,
            ServiceType = invoice.ServiceType,
            Status = invoice.Status,
            CurrentCalculationVersion = invoice.CurrentCalculationVersion,
            InvoiceCount = invoices.Count,
            Categories = categories,
            Totals = new ChargeSummaryTotalResponse
            {
                GrossAmount = calculation.GrossAmount,
                AdministrationFeeAmount = calculation.AdministrationFeeAmount,
                RoomChargeAmount = calculation.RoomChargeAmount,
                ItemDiscount = calculation.ItemDiscount,
                PromoDiscount = calculation.TotalDiscount - calculation.ItemDiscount,
                TotalDiscount = calculation.TotalDiscount,
                TaxAmount = calculation.TaxAmount,
                PatientAmount = calculation.PatientAmount,
                PrimaryAmount = calculation.PrimaryAmount,
                ExcessAmount = calculation.ExcessAmount,
                UnresolvedCoverageAmount = calculation.UnresolvedCoverageAmount
            }
        };
    }

    // BKC-DEC-059: entri charge dari katalog tarif. Harga (NormalPrice), kategori
    // (TariffCategoryId), dan deskripsi (TariffName) seluruhnya diambil dari MstTariff milik
    // server - client cuma mengirim TariffId dan kuantitas, tidak bisa mendikte harga seperti pada
    // AddOtherChargeAsync (yang memang untuk biaya bebas kasir). SourceDomain "ADHOC_CATALOG"
    // (lihat BillingChargeSourceAdapter) supaya asal-usulnya bisa dibedakan dari entri bebas ADHOC
    // pada audit dan laporan, walau siklus hidupnya identik (completeOnEntry).
    public async Task<InvoiceDetailResponse> AddCatalogChargeAsync(
        AddCatalogChargeRequest request,
        Guid idempotencyKey,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (idempotencyKey == Guid.Empty)
            throw new BillingInvoiceValidationException("Idempotency-Key wajib diisi.");

        // BE-BKC-091: bentuk ternormalisasi isian pelaksana, dipakai untuk pemeriksaan replay dan aturan gabung.
        // Validasinya (BIL-VAL-161..166) tetap di UpsertChargeAsync, satu tempat untuk ketiga jalur.
        var performer = NormalizePerformer(
            request.IsFeeBearing, request.PerformerType, request.PerformerReferenceId, request.PerformerRoleCode);

        // Cek Idempotency Replay terlebih dahulu agar replay tidak menambah QTY berulang
        var priorReceipt = await _dbContext.BilChargeReceipts.AsNoTracking()
            .FirstOrDefaultAsync(x => x.IdempotencyKey == idempotencyKey, cancellationToken);
        if (priorReceipt is not null)
        {
            var replayInvoice = await LoadInvoiceByItemAsync(priorReceipt.InvoiceItemId, cancellationToken);
            if (replayInvoice.EncounterId != request.EncounterId)
                throw new BillingInvoiceConflictException("Permintaan yang sama memiliki isi berbeda; gunakan permintaan baru.");
            // BIL-VAL-167: kunci yang sama harus membawa pelaksana yang sama dengan baris yang tercatat. Tanpa ini,
            // kiriman ulang dengan dokter lain dijawab "berhasil" padahal jasanya tercatat atas dokter pertama.
            var receiptItem = replayInvoice.Items.FirstOrDefault(x => x.Id == priorReceipt.InvoiceItemId);
            if (receiptItem is null || !performer.Matches(receiptItem))
                throw new BillingInvoiceConflictException("Permintaan yang sama memiliki isi berbeda; gunakan permintaan baru.");
            return await MapDetailAsync(replayInvoice, true, cancellationToken);
        }

        var now = DateTime.UtcNow;
        var tariff = await _dbContext.MstTariffs.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == request.TariffId && !x.IsDelete && !x.IsCancel && x.IsActive
                && (x.EffectiveStartDate == null || x.EffectiveStartDate <= now)
                && (x.EffectiveEndDate == null || now < x.EffectiveEndDate), cancellationToken)
            ?? throw new BillingInvoiceValidationException(
                "Tarif tidak ditemukan, tidak aktif, atau sudah kedaluwarsa.");

        // Cek apakah sudah ada item aktif dengan nama yang sama (atau TariffId sama) pada invoice encounter ini
        var existingInvoice = await _dbContext.BilInvoices.AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.EncounterId == request.EncounterId && !x.IsDelete, cancellationToken);

        // Layanan ambulans: setiap perjalanan harus tetap satu item sendiri (lokasi asal/tujuan, jarak, dan identitas
        // transaksinya tidak boleh hilang karena digabung menjadi quantity). Item berkategori AMBULANCE karena itu
        // tidak pernah menjadi target penggabungan di sini; perjalanan dicatat lewat BillingAmbulanceChargeService.
        var ambulanceCategoryId = await _dbContext.MstTariffCategories.AsNoTracking()
            .Where(x => x.TariffCategoryCode == BillingAmbulanceCatalog.TariffCategoryCode && !x.IsDelete)
            .Select(x => (Guid?)x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        var tariffName = tariff.TariffName.Trim();
        // BKC-DES-098: baris hanya digabung bila penanda berjasa, jenis pelaksana, pelaksana, dan peran seluruhnya
        // sama. Tanpa syarat ini entri dr. Rina dan dr. Budi untuk tarif yang sama menjadi satu baris atas nama
        // dr. Rina, dan jasa dr. Budi hilang tanpa jejak. Entri tidak berjasa tetap digabung seperti sebelumnya.
        var existingItem = existingInvoice?.Items.FirstOrDefault(x =>
            !x.IsDelete
            && x.Status == BillingInvoiceItemStatuses.Active
            && (ambulanceCategoryId == null || x.CategoryId != ambulanceCategoryId)
            && (string.Equals(x.DescriptionSnapshot.Trim(), tariffName, StringComparison.OrdinalIgnoreCase)
                || (x.TariffId.HasValue && x.TariffId == tariff.Id))
            && performer.Matches(x));

        if (existingItem is not null)
        {
            var newQuantity = existingItem.Quantity + request.Quantity;

            return await UpsertChargeAsync(
                new UpsertChargeRequest
                {
                    EncounterId = request.EncounterId,
                    SourceDomain = existingItem.SourceDomain,
                    SourceDetailId = existingItem.SourceDetailId,
                    SourceVersion = existingItem.SourceVersion + 1,
                    SourceStatus = existingItem.SourceStatus,
                    OccurredAt = DateTimeOffset.UtcNow,
                    CategoryId = existingItem.CategoryId,
                    TariffId = existingItem.TariffId ?? tariff.Id,
                    DescriptionSnapshot = existingItem.DescriptionSnapshot,
                    Quantity = newQuantity,
                    UnitPrice = existingItem.UnitPrice,
                    // BKC-DES-100: jalur kasir selalu mengirim DoctorShare = 0. Baris tidak berjasa yang dapat menjadi
                    // target gabung (kasir dan jembatan klinis) memang tercatat 0. Baris berjasa bertarif dihitung ulang
                    // oleh ResolveDoctorShareAsync atas kuantitas gabungan, karena versi sumbernya naik (BKC-DES-101).
                    DoctorShare = 0,
                    IsFeeBearing = performer.IsFeeBearing,
                    PerformerType = performer.Type,
                    PerformerReferenceId = performer.ReferenceId,
                    PerformerRoleCode = performer.RoleCode,
                    ContractVersion = ContractBillingChargeSourceAdapter.ContractVersion,
                    CorrelationId = request.CorrelationId,
                    CausationId = request.CausationId
                },
                idempotencyKey,
                actorUserId,
                cancellationToken);
        }

        return await UpsertChargeAsync(
            new UpsertChargeRequest
            {
                EncounterId = request.EncounterId,
                SourceDomain = "ADHOC_CATALOG",
                // SourceDetailId diturunkan dari idempotencyKey (bukan Guid acak baru per panggilan)
                // supaya retry dengan Idempotency-Key yang sama benar-benar ter-replay lewat
                // BilChargeReceipt (UpsertChargeAsync mencocokkan SourceDetailId dengan receipt
                // tersimpan) - acak baru tiap panggilan akan selalu mismatch dan retry genuine akan
                // salah dianggap konflik.
                SourceDetailId = idempotencyKey.ToString("N"),
                SourceVersion = 1,
                SourceStatus = "ADDED",
                OccurredAt = DateTimeOffset.UtcNow,
                CategoryId = tariff.TariffCategoryId,
                TariffId = tariff.Id,
                DescriptionSnapshot = tariff.TariffName,
                Quantity = request.Quantity,
                UnitPrice = tariff.NormalPrice,
                DoctorShare = 0,
                IsFeeBearing = performer.IsFeeBearing,
                PerformerType = performer.Type,
                PerformerReferenceId = performer.ReferenceId,
                PerformerRoleCode = performer.RoleCode,
                ContractVersion = ContractBillingChargeSourceAdapter.ContractVersion,
                CorrelationId = request.CorrelationId,
                CausationId = request.CausationId
            },
            idempotencyKey,
            actorUserId,
            cancellationToken);
    }

    public static List<OtherChargeTypeOptionResponse> GetOtherChargeTypeOptions() =>
        BillingOtherChargeTypes.Labels
            .Select(x => new OtherChargeTypeOptionResponse { Value = x.Key, Label = x.Value })
            .ToList();

    // Menambah biaya lain-lain tanpa client perlu tahu Id kategori billing. Kategorinya ditetapkan
    // di sini - "Biaya Lain-Lain" - sehingga seluruh entri manual kasir konsisten mendarat di satu
    // kategori, dan yang dipilih kasir cukup jenis biayanya.
    public async Task<InvoiceDetailResponse> AddOtherChargeAsync(
        AddOtherChargeRequest request,
        Guid idempotencyKey,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var chargeType = (request.ChargeType ?? string.Empty).Trim().ToUpperInvariant();
        if (!BillingOtherChargeTypes.Labels.TryGetValue(chargeType, out var chargeTypeLabel))
            throw new BillingInvoiceValidationException(
                "Jenis biaya lain-lain tidak dikenal.");

        var category = await _dbContext.Set<MstTariffCategory>().AsNoTracking()
            .Where(x => !x.IsDelete && x.IsActive)
            .FirstOrDefaultAsync(
                x => x.TariffCategoryCode == BillingOtherChargeTypes.CategoryCode
                    || x.TariffCategoryName == BillingOtherChargeTypes.CategoryName,
                cancellationToken)
            ?? throw new BillingInvoiceValidationException(
                $"Kategori tarif \"{BillingOtherChargeTypes.CategoryName}\" belum ada di master data. " +
                $"Buat kategori tarif dengan kode {BillingOtherChargeTypes.CategoryCode} lebih dulu.");

        // Jenis biaya ikut ditulis di deskripsi: kategori billing-nya sama untuk semua entri, jadi
        // tanpa ini jenisnya hilang dari tagihan dan audit.
        var description = $"{chargeTypeLabel} - {request.Description.Trim()}";
        if (description.Length > 250) description = description[..250];

        return await UpsertChargeAsync(
            new UpsertChargeRequest
            {
                EncounterId = request.EncounterId,
                SourceDomain = "ADHOC",
                SourceDetailId = Guid.NewGuid().ToString("N"),
                SourceVersion = 1,
                SourceStatus = "ADDED",
                OccurredAt = DateTimeOffset.UtcNow,
                CategoryId = category.Id,
                DescriptionSnapshot = description,
                Quantity = request.Quantity,
                UnitPrice = request.UnitPrice,
                DoctorShare = 0,
                // BE-BKC-091: diteruskan apa adanya; dinormalisasi dan divalidasi di UpsertChargeAsync.
                IsFeeBearing = request.IsFeeBearing,
                PerformerType = request.PerformerType,
                PerformerReferenceId = request.PerformerReferenceId,
                PerformerRoleCode = request.PerformerRoleCode,
                ContractVersion = "BIL-INTEGRATION-0.4",
                CorrelationId = request.CorrelationId,
                CausationId = request.CausationId
            },
            idempotencyKey,
            actorUserId,
            cancellationToken);
    }

    // Kunjungan yang masih bisa ditagih. Draft dikecualikan karena pendaftarannya belum rampung,
    // Cancelled dan NoShow karena pelayanannya tidak pernah terjadi.
    //
    // Status inilah penentunya, bukan kolom IsActive. IsActive hanya dimatikan oleh pembatalan
    // lewat endpoint registrasi dan soft delete; penyelesaian kunjungan, Draft, dan NoShow tidak
    // menyentuhnya, dan pembatalan dari rawat inap (InpEpisodeService) melewatkannya sama sekali.
    // IsActive tetap ikut disyaratkan pada query sebagai penjaga tambahan.
    //
    // Status kunjungan yang eligible menerima penambahan tagihan manual (manual billing / ad-hoc charge).
    // Halaman manual billing hanya menerima kunjungan yang belum selesai.
    // Status Billing adalah status terakhir yang masih dapat menerima manual charge.
    // EncounterStatus.Completed merupakan terminal state untuk flow manual billing ini.
    // Koreksi setelah Completed harus melalui flow correction/adjustment yang sesuai, bukan menambah charge manual baru.
    private static readonly EncounterStatus[] ManualChargeEligibleEncounterStatuses =
    [
        EncounterStatus.Registered,
        EncounterStatus.Queued,
        EncounterStatus.WaitingForNurse,
        EncounterStatus.InNurseScreening,
        EncounterStatus.WaitingForDoctor,
        EncounterStatus.InConsultation,
        EncounterStatus.ConsultationCompleted,
        EncounterStatus.Billing
    ];

    private static bool IsManualEntrySource(string sourceDomain) =>
        string.Equals(sourceDomain, "ADHOC_CATALOG", StringComparison.OrdinalIgnoreCase)
        || string.Equals(sourceDomain, "ADHOC", StringComparison.OrdinalIgnoreCase);

    public async Task<List<ActiveEncounterOptionResponse>> GetActiveEncounterOptionsAsync(
        string? search,
        int limit,
        CancellationToken cancellationToken)
    {
        var safeLimit = Math.Clamp(limit, 1, 100);

        var query =
            from encounter in _dbContext.RegPatientEncounters.AsNoTracking()
            join patient in _dbContext.MstPatients.AsNoTracking()
                on encounter.PatientId equals patient.Id
            where !encounter.IsDelete
                && !encounter.IsCancel
                && encounter.IsActive
                && ManualChargeEligibleEncounterStatuses.Contains(encounter.EncounterStatus)
                && !encounter.CompletedAt.HasValue
                && !_dbContext.BilInvoices.Any(inv =>
                    inv.EncounterId == encounter.Id
                    && !inv.IsDelete
                    && !inv.IsCancel
                    && (inv.Status == BillingInvoiceStatuses.Closed
                        || inv.Status == BillingInvoiceStatuses.SettledByWriteOff
                        || inv.Status == BillingInvoiceStatuses.Final
                        || inv.ClosedAt.HasValue))
            select new { encounter, patient };

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToUpper();
            query = query.Where(x =>
                x.patient.FullName.ToUpper().Contains(keyword) ||
                x.patient.MedicalRecordNumber.ToUpper().Contains(keyword) ||
                x.encounter.EncounterNumber.ToUpper().Contains(keyword));
        }

        var rows = await query
            .OrderByDescending(x => x.encounter.EncounterDate)
            .Take(safeLimit)
            .Select(x => new
            {
                x.encounter.Id,
                x.encounter.EncounterNumber,
                x.encounter.EncounterType,
                x.encounter.EncounterStatus,
                x.encounter.EncounterDate,
                x.encounter.PaymentType,
                x.encounter.ServiceUnitId,
                x.encounter.ClinicId,
                x.encounter.PatientClassId,
                PatientName = x.patient.FullName,
                x.patient.MedicalRecordNumber
            })
            .ToListAsync(cancellationToken);

        var encounterIds = rows.Select(x => x.Id).ToList();
        var invoicedEncounterIds = encounterIds.Count == 0
            ? []
            : await _dbContext.BilInvoices.AsNoTracking()
                .Where(x => encounterIds.Contains(x.EncounterId)
                    && !x.IsDelete
                    && !x.IsCancel
                    && x.Status == BillingInvoiceStatuses.Open
                    && !x.ClosedAt.HasValue)
                .Select(x => x.EncounterId)
                .Distinct()
                .ToListAsync(cancellationToken);

        // Nama penjamin diambil dari snapshot pada encounter, bukan master penjamin: yang relevan
        // bagi kasir adalah penjamin yang tercatat saat kunjungan itu didaftarkan.
        var guarantorNames = encounterIds.Count == 0
            ? new Dictionary<Guid, string?>()
            : await _dbContext.RegPatientEncounterGuarantors.AsNoTracking()
                .Where(x => encounterIds.Contains(x.EncounterId) && x.IsActive && !x.IsDelete)
                .GroupBy(x => x.EncounterId)
                .Select(group => new
                {
                    EncounterId = group.Key,
                    Name = group.Select(x => x.PaymentSourceNameSnapshot).FirstOrDefault()
                })
                .ToDictionaryAsync(x => x.EncounterId, x => x.Name, cancellationToken);

        return rows.Select(x => new ActiveEncounterOptionResponse
        {
            Id = x.Id,
            EncounterNumber = x.EncounterNumber,
            PatientName = x.PatientName,
            MedicalRecordNumber = x.MedicalRecordNumber,
            EncounterType = x.EncounterType.ToString(),
            EncounterStatus = x.EncounterStatus.ToString(),
            EncounterDate = x.EncounterDate,
            HasInvoice = invoicedEncounterIds.Contains(x.Id),
            ServiceType = MapServiceType(x.EncounterType),
            PaymentType = x.PaymentType.ToString(),
            PaymentTypeLabel = MapPaymentTypeLabel(x.PaymentType),
            GuarantorName = guarantorNames.TryGetValue(x.Id, out var guarantorName)
                ? guarantorName
                : null,
            ServiceUnitId = x.ServiceUnitId,
            ClinicId = x.ClinicId,
            PatientClassId = x.PatientClassId
        }).ToList();
    }

    // Ringkasan konteks pasien/kunjungan untuk layar Menu Pembayaran (kasir). InvoiceDetailResponse
    // sendiri tidak menyimpan data ini (BilInvoice hanya punya EncounterId) - lihat catatan pada
    // InvoiceDetailResponse.Patient. Dokter DPJP sengaja tidak disertakan di sini karena butuh join
    // ke MstDoctor pada area Corporate/HumanResource; bisa ditambahkan pada task terpisah.
    private async Task<InvoicePatientSummaryResponse?> LoadPatientSummaryAsync(
        Guid encounterId, CancellationToken cancellationToken)
    {
        // Satu query untuk kunjungan, pasien, serta nama kamar, unit layanan, kelas, penjamin, dan dokter
        // (subquery skalar per nama). Sebelumnya enam query berurutan, masing-masing satu round trip.
        var row = await (
            from encounter in _dbContext.RegPatientEncounters.AsNoTracking()
            join patient in _dbContext.MstPatients.AsNoTracking()
                on encounter.PatientId equals patient.Id
            where encounter.Id == encounterId && !encounter.IsDelete
            select new
            {
                encounter,
                patient,
                RoomName = _dbContext.MstRooms
                    .Where(x => x.Id == encounter.RoomId)
                    .Select(x => (string?)x.RoomName)
                    .FirstOrDefault(),
                ServiceUnitName = _dbContext.MstServiceUnits
                    .Where(x => x.Id == encounter.ServiceUnitId)
                    .Select(x => (string?)x.ServiceUnitName)
                    .FirstOrDefault(),
                PatientClassName = _dbContext.MstPatientClasses
                    .Where(x => x.Id == encounter.PatientClassId)
                    .Select(x => (string?)x.PatientClassName)
                    .FirstOrDefault(),
                GuarantorName = _dbContext.RegPatientEncounterGuarantors
                    .Where(x => x.EncounterId == encounterId && x.IsActive)
                    .Select(x => x.PaymentSourceNameSnapshot)
                    .FirstOrDefault(),
                DoctorName = _dbContext.MstDoctors
                    .Where(d => d.Id == encounter.DoctorId && !d.IsDelete)
                    .Select(d => (string?)d.FullName)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (row is null) return null;

        var roomName = row.RoomName;
        var serviceUnitName = row.ServiceUnitName;
        var patientClassName = row.PatientClassName;
        var guarantorName = row.GuarantorName;
        var doctorName = row.DoctorName;

        string? bedName = null;
        string? bedNumber = null;
        DateTime? admissionDateTime = null;

        // Episode terbaru beserta tempat tidur aktif terakhirnya dalam satu query (dua subquery skalar),
        // menggantikan query episode lalu query penempatan + Include(Bed).
        var episode = await _dbContext.Set<InpEpisode>().AsNoTracking()
            .Where(e => e.EncounterId == encounterId && !e.IsDelete)
            .OrderByDescending(e => e.CreateDateTime)
            .Select(e => new
            {
                e.AdmittedAt,
                BedName = _dbContext.InpBedPlacements
                    .Where(p => p.EpisodeId == e.Id && !p.IsDelete && p.IsActive)
                    .OrderByDescending(p => p.StartDateTime)
                    .Select(p => (string?)p.Bed!.BedName)
                    .FirstOrDefault(),
                BedNumber = _dbContext.InpBedPlacements
                    .Where(p => p.EpisodeId == e.Id && !p.IsDelete && p.IsActive)
                    .OrderByDescending(p => p.StartDateTime)
                    .Select(p => (string?)p.Bed!.BedNumber)
                    .FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (episode != null)
        {
            admissionDateTime = episode.AdmittedAt;
            bedName = episode.BedName;
            bedNumber = episode.BedNumber;
        }

        return new InvoicePatientSummaryResponse
        {
            PatientId = row.patient.Id,
            MedicalRecordNumber = row.patient.MedicalRecordNumber,
            FullName = row.patient.FullName,
            Gender = row.patient.Gender?.ToString(),
            AgeText = row.encounter.AgeTextAtEncounter,
            EncounterNumber = row.encounter.EncounterNumber,
            EncounterDate = row.encounter.EncounterDate,
            EncounterType = row.encounter.EncounterType.ToString(),
            PaymentType = row.encounter.PaymentType.ToString(),
            PaymentTypeLabel = MapPaymentTypeLabel(row.encounter.PaymentType),
            RoomName = roomName,
            ServiceUnitName = serviceUnitName,
            PatientClassName = patientClassName,
            GuarantorName = guarantorName,
            DoctorInChargeName = doctorName,
            BedName = bedName,
            BedNumber = bedNumber,
            AdmissionDateTime = admissionDateTime ?? row.encounter.CheckedInAt ?? row.encounter.EncounterDate,
            EncounterStatus = (int)row.encounter.EncounterStatus,
            EncounterStatusName = row.encounter.EncounterStatus.ToString()
        };
    }

    // RJ-E2E-DEC-006 / RJE-VAL-010: domain klinis Rawat Jalan ditagihkan oleh jembatan folio
    // (BillingClinicalChargeBridgeService) dengan harga dari MstTariff. Jalur HTTP from-source
    // menerima harga dari pemanggil, sehingga domain itu ditutup di sini untuk kunjungan Rawat Jalan.
    private static readonly HashSet<string> BridgeOwnedOutpatientDomains =
        new(StringComparer.OrdinalIgnoreCase) { "PROCEDURE", "LABORATORY", "RADIOLOGY", "PHARMACY", "CONSULTATION", "OPERATING_ROOM", "EQUIPMENT_USAGE", "PHYSICIAN_VISIT" };

    /// <summary>
    /// Pintu HTTP <c>POST from-source</c>. Menolak domain klinis Rawat Jalan sebelum meneruskan ke
    /// <see cref="UpsertChargeAsync"/>. Jembatan folio memanggil <see cref="UpsertChargeAsync"/>
    /// langsung sehingga tidak terhalang pengaman ini.
    /// </summary>
    /// <summary>
    /// Membuka invoice <c>RANAP</c> untuk satu kunjungan rawat inap bila belum ada — dipanggil
    /// <see cref="BillingInpatientEventReceiver"/> saat menerima ketukan pintu Rawat Inap
    /// (<c>BE-RWI-150</c>, <c>INT-RWF-01</c>, <c>RWI-DEC-192</c>).
    /// </summary>
    /// <remarks>
    /// <para>
    /// Method ini <b>tidak</b> membuka transaksi sendiri; pemanggil wajib sudah berada di dalam
    /// transaksi Billing, karena kunci <c>BIL_ENCOUNTER_*</c> adalah advisory lock tingkat transaksi.
    /// </para>
    /// <para>
    /// Satu kunjungan hanya punya satu invoice (<c>INV-RWF-06</c>): kunci encounter mencegah dua
    /// pemanggil membuka bersamaan, dan index unik <c>BilInvoice.EncounterId</c> menjadi jaring
    /// pengaman terakhir. Label <c>ServiceType</c> mengikuti pemetaan tunggal
    /// <see cref="MapServiceType"/>, sehingga kunjungan rawat inap selalu <c>RANAP</c>.
    /// </para>
    /// </remarks>
    public async Task<(BilInvoice Invoice, bool Created)> OpenInpatientInvoiceAsync(
        Guid encounterId,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        var encounter = await _dbContext.RegPatientEncounters.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == encounterId && !x.IsDelete && !x.IsCancel, cancellationToken)
            ?? throw new KeyNotFoundException("Encounter tidak ditemukan.");
        if (encounter.EncounterType != EncounterType.Inpatient)
            throw new BillingInvoiceValidationException(
                "Invoice RANAP hanya dibuka untuk kunjungan rawat inap.");

        if (_dbContext.Database.IsRelational())
            await AcquireLockAsync($"BIL_ENCOUNTER_{encounterId:N}", cancellationToken);

        var existing = await _dbContext.BilInvoices
            .FirstOrDefaultAsync(x => x.EncounterId == encounterId && !x.IsDelete, cancellationToken);
        if (existing is not null)
            return (existing, false);

        var now = DateTime.UtcNow;
        var invoice = new BilInvoice
        {
            EncounterId = encounterId,
            InvoiceNumber = await _numberSeries.AllocateInvoiceNumberAsync(actorUserId, DateTimeOffset.UtcNow, cancellationToken),
            ServiceType = MapServiceType(encounter.EncounterType),
            Status = BillingInvoiceStatuses.Open,
            CurrentCalculationVersion = 0,
            RowVersion = Guid.NewGuid(),
            CreateDateTime = now,
            CreateBy = actorUserId
        };
        _dbContext.BilInvoices.Add(invoice);
        await _dbContext.SaveChangesAsync(cancellationToken);

        await _loggerService.AuditAsync(LogCategory, "BillingInvoice.OpenInpatient",
            "Invoice rawat inap dibuka otomatis dari ketukan pintu Rawat Inap.", new
            {
                InvoiceId = invoice.Id,
                invoice.EncounterId,
                invoice.ServiceType,
                ActorUserId = actorUserId
            });

        return (invoice, true);
    }

    /// <summary>
    /// Antrean invoice "perlu diperiksa" — <c>BE-RWI-155</c>, kontrak <c>integrasi-billing</c>
    /// <c>1.1.0</c> API 3.9. Tanpa nominal; kasir membuka detail invoice untuk memeriksanya.
    /// </summary>
    public async Task<PagedResult<InvoiceReviewItemResponse>> GetReviewQueueAsync(
        InvoiceReviewQueueQuery request,
        CancellationToken cancellationToken)
    {
        var pageNumber = Math.Max(1, request.PageNumber);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var query =
            from invoice in _dbContext.BilInvoices.AsNoTracking()
            join encounter in _dbContext.RegPatientEncounters.AsNoTracking() on invoice.EncounterId equals encounter.Id
            join patient in _dbContext.MstPatients.AsNoTracking() on encounter.PatientId equals patient.Id
            where !invoice.IsDelete && invoice.RequiresReview
            select new { invoice, patient.FullName, patient.MedicalRecordNumber };

        if (!string.IsNullOrWhiteSpace(request.ServiceType))
        {
            var serviceType = request.ServiceType.Trim().ToUpperInvariant();
            query = query.Where(x => x.invoice.ServiceType == serviceType);
        }

        if (!string.IsNullOrWhiteSpace(request.ReasonCode))
        {
            var reasonCode = request.ReasonCode.Trim().ToUpperInvariant();
            query = query.Where(x => x.invoice.ReviewReasonCode == reasonCode);
        }

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(x => x.invoice.ReviewFlaggedAt)
            .ThenBy(x => x.invoice.InvoiceNumber)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new InvoiceReviewItemResponse
            {
                InvoiceId = x.invoice.Id,
                InvoiceNumber = x.invoice.InvoiceNumber,
                EncounterId = x.invoice.EncounterId,
                ServiceType = x.invoice.ServiceType,
                Status = x.invoice.Status,
                PatientName = x.FullName,
                MedicalRecordNumber = x.MedicalRecordNumber,
                ReviewReasonCode = x.invoice.ReviewReasonCode,
                ReviewFlaggedAt = x.invoice.ReviewFlaggedAt,
                RowVersion = x.invoice.RowVersion
            })
            .ToListAsync(cancellationToken);

        return new PagedResult<InvoiceReviewItemResponse>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalData = total,
            TotalPage = (int)Math.Ceiling(total / (double)pageSize),
            Items = items
        };
    }

    /// <summary>
    /// Kasir menyatakan pemeriksaan invoice selesai — <c>BE-RWI-155</c>, kontrak state 5.5.
    /// </summary>
    /// <remarks>
    /// Ditolak <c>422 BIL-REV-001</c> selama biaya kamar manual dan tarif kamar otomatis masih
    /// sama-sama aktif (<c>VAL-RWF-15</c>). Kasir lebih dulu membatalkan baris yang dobel lewat
    /// void item, lalu menyelesaikan pemeriksaan dengan catatan.
    /// </remarks>
    public async Task<InvoiceDetailResponse> ResolveReviewAsync(
        Guid invoiceId,
        ResolveInvoiceReviewRequest request,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.IsNullOrWhiteSpace(request.Note))
            throw new BillingInvoiceValidationException("Catatan penyelesaian pemeriksaan wajib diisi.");
        if (request.RowVersion == Guid.Empty)
            throw new BillingInvoiceValidationException("RowVersion invoice wajib diisi.");

        var invoice = await _dbContext.BilInvoices
            .Include(x => x.Items).ThenInclude(x => x.Category)
            .Include(x => x.Items).ThenInclude(x => x.Tariff)
            .FirstOrDefaultAsync(x => x.Id == invoiceId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Invoice tidak ditemukan.");

        if (!invoice.RequiresReview)
            throw new BillingInvoiceValidationException("Invoice ini tidak sedang ditandai perlu diperiksa.");
        if (invoice.RowVersion != request.RowVersion)
            throw new BillingInvoiceConflictException("Data telah berubah. Muat ulang sebelum melanjutkan.");

        var hasManualRoomCharge = invoice.Items.Any(BillingCalculationService.IsManualRoomChargeItem);
        var automaticRoomCharge = await _dbContext.BilCalculationVersions.AsNoTracking()
            .Where(x => x.InvoiceId == invoice.Id && x.VersionNo == invoice.CurrentCalculationVersion && !x.IsDelete)
            .Select(x => (decimal?)x.RoomChargeAmount)
            .FirstOrDefaultAsync(cancellationToken) ?? 0m;
        if (hasManualRoomCharge && automaticRoomCharge > 0)
            throw new BillingInvoiceReviewException(
                BillingInvoiceReviewException.ManualAndAutomaticStillActive,
                "Masih ada biaya kamar yang dicatat manual bersamaan dengan hitungan otomatis. Batalkan salah satunya lebih dulu.");

        var now = DateTimeOffset.UtcNow;
        invoice.RequiresReview = false;
        invoice.ReviewResolvedAt = now;
        invoice.ReviewResolvedByUserId = actorUserId;
        invoice.ReviewResolutionNote = request.Note.Trim();
        invoice.RowVersion = Guid.NewGuid();
        invoice.UpdateDateTime = DateTime.UtcNow;
        invoice.UpdateBy = actorUserId;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new BillingInvoiceConflictException("Data telah berubah. Muat ulang sebelum melanjutkan.", exception);
        }

        // Catatan penyelesaian adalah kolom sensitif; tidak ikut ke log.
        await _loggerService.AuditAsync(LogCategory, "BillingInvoice.ResolveReview",
            "Pemeriksaan invoice perlu diperiksa diselesaikan kasir.", new
            {
                InvoiceId = invoice.Id,
                invoice.ReviewReasonCode,
                ActorUserId = actorUserId
            });

        return await GetDetailAsync(invoice.Id, cancellationToken);
    }

    public async Task<InvoiceDetailResponse> UpsertManualChargeAsync(
        UpsertChargeRequest request,
        Guid idempotencyKey,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var domain = request.SourceDomain?.Trim();
        if (!string.IsNullOrEmpty(domain) && BridgeOwnedOutpatientDomains.Contains(domain) && request.EncounterId != Guid.Empty)
        {
            // BE-RWI-155 / RWI-DEC-192: sejak jembatan folio juga menagih kunjungan rawat inap,
            // domain klinis rawat inap pun dimiliki jembatan. Mencatatnya manual lewat from-source
            // membuka jalan baris dobel (satu baris tagihan, satu pengirim).
            var isBridgeOwnedEncounter = await _dbContext.RegPatientEncounters.AsNoTracking()
                .AnyAsync(x => x.Id == request.EncounterId && !x.IsDelete
                    && (x.EncounterType == EncounterType.Outpatient || x.EncounterType == EncounterType.Inpatient),
                    cancellationToken);
            if (isBridgeOwnedEncounter)
                throw new BillingManualClinicalSourceException();
        }

        return await UpsertChargeAsync(request, idempotencyKey, actorUserId, cancellationToken);
    }

    public async Task<InvoiceDetailResponse> UpsertChargeAsync(
        UpsertChargeRequest request,
        Guid idempotencyKey,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        ValidateRequest(request, idempotencyKey);
        var source = _sourceAdapter.ValidateAndNormalize(request);
        // BE-BKC-091: pelaksana divalidasi sebelum transaksi dibuka (BIL-VAL-161..166). Pencarian master hanya
        // terjadi untuk baris berjasa, jadi jalur lama (termasuk check-in MCU di dalam transaksi pemanggil) tidak
        // mendapat query tambahan.
        var performer = ValidatePerformer(request, source);
        if (performer.IsFeeBearing)
            await EnsurePerformerActiveAsync(performer, cancellationToken);
        // BE-BKC-092 / BKC-DES-095: Medical Fee ditanya SEBELUM transaksi Billing dibuka. Di PostgreSQL satu perintah
        // gagal di dalam transaksi membatalkan seluruh transaksi, sehingga kegagalan Medical Fee di dalamnya akan ikut
        // menggagalkan baris tagihan (INV-MF-1). Hasilnya tidak ikut hash (BKC-DES-100) dan diabaikan bila ternyata replay.
        var doctorShare = await ResolveDoctorShareAsync(request, performer, cancellationToken);
        var payloadHash = ComputePayloadHash(request, source, performer);
        // true hanya bila baris benar-benar ditulis dari permintaan ini (bukan replay), dipakai audit DoctorShareUnavailable.
        var doctorShareWritten = false;
        IDbContextTransaction? transaction = null;
        try
        {
            if (_dbContext.Database.IsRelational())
            {
                // BE-MCU-013 (INT-MCU-03, disetujui pemilik modul MCU 2026-10-22): check-in MCU
                // menambah baris paket di dalam transaksinya sendiri, bersama kunjungan dan order.
                // Bila pemanggil sudah membuka transaksi, charge ini ikut di dalamnya — commit dan
                // rollback milik pemanggil; kunci penasihat di bawah tetap berlaku sampai commit itu.
                // Tanpa transaksi pemanggil, perilaku lama (Serializable + commit sendiri) tidak berubah.
                if (_dbContext.Database.CurrentTransaction == null)
                    transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
                await AcquireLockAsync($"BIL_SOURCE_{source.SourceDomain}_{source.SourceDetailId}", cancellationToken);
                await AcquireLockAsync($"BIL_ENCOUNTER_{request.EncounterId:N}", cancellationToken);
                await AcquireLockAsync($"BIL_INPATIENT_CLEARANCE_{request.EncounterId:N}", cancellationToken);
            }

            var priorReceipt = await _dbContext.BilChargeReceipts.AsNoTracking()
                .FirstOrDefaultAsync(x => x.IdempotencyKey == idempotencyKey, cancellationToken);
            if (priorReceipt is not null)
            {
                if (priorReceipt.PayloadHash != payloadHash
                    || priorReceipt.SourceDomain != source.SourceDomain
                    || priorReceipt.SourceDetailId != source.SourceDetailId)
                    throw new BillingInvoiceConflictException("Permintaan yang sama memiliki isi berbeda; gunakan permintaan baru.");
                var replayInvoice = await LoadInvoiceByItemAsync(priorReceipt.InvoiceItemId, cancellationToken);
                if (transaction is not null) await transaction.CommitAsync(cancellationToken);
                return await MapDetailAsync(replayInvoice, true, cancellationToken);
            }

            var encounter = await _dbContext.RegPatientEncounters.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == request.EncounterId && !x.IsDelete && !x.IsCancel, cancellationToken)
                ?? throw new KeyNotFoundException("Encounter tidak ditemukan.");

            if (IsManualEntrySource(source.SourceDomain))
            {
                if (encounter.EncounterStatus == EncounterStatus.Completed || encounter.CompletedAt.HasValue)
                {
                    throw new BillingInvoiceValidationException(
                        "Kunjungan sudah selesai dan tidak dapat ditambahkan tagihan manual.");
                }

                if (!ManualChargeEligibleEncounterStatuses.Contains(encounter.EncounterStatus))
                {
                    throw new BillingInvoiceValidationException(
                        $"Kunjungan dengan status {encounter.EncounterStatus} tidak dapat menerima tagihan manual.");
                }
            }

            var categoryExists = await _dbContext.MstTariffCategories.AsNoTracking()
                .AnyAsync(x => x.Id == request.CategoryId && !x.IsDelete && !x.IsCancel && x.IsActive, cancellationToken);
            if (!categoryExists) throw new BillingInvoiceValidationException("Kategori tarif tidak ditemukan atau tidak aktif.");

            // Category ikut dimuat karena MapDetail memakai namanya untuk pengelompokan tagihan.
            var invoice = await _dbContext.BilInvoices.Include(x => x.Items).ThenInclude(x => x.Category)
                .Include(x => x.Items).ThenInclude(x => x.Tariff).ThenInclude(x => x!.Drug).ThenInclude(x => x!.DispenseUnitMeasurement)
                .Include(x => x.DiscountApplications).ThenInclude(x => x.DiscountPolicy)
                .FirstOrDefaultAsync(x => x.EncounterId == request.EncounterId && !x.IsDelete, cancellationToken);
            var createdInvoice = invoice is null;
            if (invoice is null)
            {
                invoice = new BilInvoice
                {
                    EncounterId = request.EncounterId,
                    InvoiceNumber = await _numberSeries.AllocateInvoiceNumberAsync(actorUserId, DateTimeOffset.UtcNow, cancellationToken),
                    ServiceType = MapServiceType(encounter.EncounterType),
                    Status = BillingInvoiceStatuses.Open,
                    CurrentCalculationVersion = 0,
                    RowVersion = Guid.NewGuid(),
                    // Salinan tanggal kunjungan untuk filter dan indeks daftar Running Invoice (lihat BilInvoice.VisitDate).
                    VisitDate = encounter.EncounterDate,
                    CreateDateTime = DateTime.UtcNow,
                    CreateBy = actorUserId
                };
                _dbContext.BilInvoices.Add(invoice);
            }
            // BKC-DEC-120, BIL-VAL-127: Penolakan mutlak tagihan susulan saat invoice CLOSED
            if (invoice.Status == BillingInvoiceStatuses.Closed || invoice.ClosedAt.HasValue)
            {
                throw new BillingInvoiceValidationException(
                    "Tagihan susulan ditolak karena invoice telah ditutup. Pembukaan kembali memerlukan persetujuan Supervisor Kasir.");
            }
            if (invoice.Status != BillingInvoiceStatuses.Open)
            {
                throw new BillingInvoiceValidationException("Invoice final tidak dapat diedit; ajukan adjustment.");
            }

            var existingItem = await _dbContext.BilInvoiceItems.FirstOrDefaultAsync(
                x => x.SourceDomain == source.SourceDomain && x.SourceDetailId == source.SourceDetailId
                    && x.Status != BillingInvoiceItemStatuses.Voided && !x.IsDelete,
                cancellationToken);
            var isReplay = false;
            // true hanya bila perubahan ini benar-benar mengubah kewajiban finansial invoice (item baru aktif,
            // atau item ada yang diperbarui/di-VOID oleh versi sumber yang lebih baru).
            var needsCalculation = false;
            BilInvoiceItem item;
            if (existingItem is not null)
            {
                if (existingItem.InvoiceId != invoice.Id)
                    throw new BillingInvoiceConflictException("Item pelayanan ini sudah tercatat pada invoice lain.");
                if (request.SourceVersion < existingItem.SourceVersion)
                    throw new BillingInvoiceConflictException("Versi source lebih lama dari data Billing saat ini.");
                if (request.SourceVersion == existingItem.SourceVersion)
                {
                    if (existingItem.SourcePayloadHash != payloadHash)
                        throw new BillingInvoiceConflictException("Source version yang sama memiliki isi berbeda.");
                    isReplay = true;
                }
                else
                {
                    var oldCharge = existingItem.Quantity * existingItem.UnitPrice;
                    var newCharge = request.Quantity * request.UnitPrice;
                    var isPharmacyChargeIncrease = existingItem.SourceDomain == "PHARMACY" && newCharge > oldCharge;

                    // BKC-DEC-118, BKC-DES-042, BIL-VAL-125: Koreksi penempatan kamar idempoten (ROOM_CORRECTION)
                    // Jika event adalah koreksi kamar, batalkan baris tagihan lama secara idempoten
                    if (_sourceAdapter.IsRoomCorrection(source.SourceDomain, source.SourceStatus))
                    {
                        existingItem.Status = BillingInvoiceItemStatuses.Voided;
                        existingItem.VoidReason = string.IsNullOrWhiteSpace(request.DescriptionSnapshot)
                            ? "Koreksi penempatan kamar (ROOM_CORRECTION)"
                            : request.DescriptionSnapshot.Trim();
                    }

                    var previousTariffId = existingItem.TariffId;
                    var previousUnitPrice = existingItem.UnitPrice;
                    // BKC-DES-101: versi sumber yang lebih baru menulis ulang DoctorShare dan kedua kolom jejaknya.
                    ApplySource(existingItem, request, source, performer, doctorShare, payloadHash, idempotencyKey, actorUserId);
                    doctorShareWritten = true;
                    // Komponen jasa dokter mengikuti pasangan tarif + harga satuan; selama keduanya sama, salinan lama dipakai.
                    if (existingItem.TariffId != previousTariffId || existingItem.UnitPrice != previousUnitPrice)
                        await ApplyDoctorServiceAmountAsync(existingItem, cancellationToken);
                    invoice.RowVersion = Guid.NewGuid();
                    invoice.UpdateDateTime = DateTime.UtcNow;
                    invoice.UpdateBy = actorUserId;
                    needsCalculation = true;

                    // BE-BKC-067 / PHA-DEC-068 / BIL-AT-138: Jika harga atau kuantitas obat pada resep
                    // yang sudah pernah CLEARED dikoreksi naik, terbitkan surat pencabutan clearance (REVOKED / PRESCRIPTION_CHARGE_INCREASED).
                    if (isPharmacyChargeIncrease && Guid.TryParse(existingItem.SourceDetailId, out var presId))
                    {
                        var latestHandoff = await _dbContext.BilPrescriptionClearanceHandoffs
                            .Where(x => x.PrescriptionId == presId && !x.IsDelete)
                            .OrderByDescending(x => x.FinancialVersion)
                            .FirstOrDefaultAsync(cancellationToken);

                        if (latestHandoff != null && latestHandoff.ClearanceStatus == PrescriptionClearanceStatuses.Cleared)
                        {
                            await _consumerHandoffService.PublishForClearanceChangeAsync(
                                invoice.Id,
                                PrescriptionClearanceReasonCodes.PrescriptionChargeIncreased,
                                actorUserId,
                                DateTimeOffset.UtcNow,
                                request.CorrelationId,
                                request.CausationId,
                                cancellationToken,
                                presId);
                        }
                    }

                    // BE-BKC-075 / BKC-DEC-116 / BKC-DES-046 / BIL-VAL-123: Auto-Reblock jika invoice rawat inap sudah berstatus CLEARED
                    // BE-RWI-147 / FIN-CON-01: label rawat inap seragam "RANAP".
                    if (newCharge > oldCharge && string.Equals(invoice.ServiceType, "RANAP", StringComparison.OrdinalIgnoreCase))
                    {
                        await _consumerHandoffService.TriggerInpatientAutoReblockIfApplicableAsync(
                            invoice.Id,
                            InpatientClearanceReasonCodes.LateChargePosted,
                            actorUserId,
                            DateTimeOffset.UtcNow,
                            request.CorrelationId,
                            request.CausationId,
                            cancellationToken);
                    }
                }
                item = existingItem;
            }
            else
            {
                // BKC-DEC-118, BIL-VAL-125: Jika item kamar sudah dibatalkan sebelumnya, pastikan replay idempoten
                var priorVoidedItem = _sourceAdapter.IsRoomStayDomain(source.SourceDomain)
                    ? await _dbContext.BilInvoiceItems.FirstOrDefaultAsync(
                        x => x.SourceDomain == source.SourceDomain && x.SourceDetailId == source.SourceDetailId
                            && x.Status == BillingInvoiceItemStatuses.Voided && !x.IsDelete,
                        cancellationToken)
                    : null;

                if (priorVoidedItem is not null && (_sourceAdapter.IsRoomCorrection(source.SourceDomain, source.SourceStatus)
                    || request.SourceVersion <= priorVoidedItem.SourceVersion))
                {
                    isReplay = true;
                    item = priorVoidedItem;
                }
                else
                {
                    item = new BilInvoiceItem
                    {
                        InvoiceId = invoice.Id,
                        Invoice = invoice,
                        Status = _sourceAdapter.IsRoomCorrection(source.SourceDomain, source.SourceStatus)
                            ? BillingInvoiceItemStatuses.Voided
                            : BillingInvoiceItemStatuses.Active,
                        VoidReason = _sourceAdapter.IsRoomCorrection(source.SourceDomain, source.SourceStatus)
                            ? (string.IsNullOrWhiteSpace(request.DescriptionSnapshot)
                                ? "Koreksi penempatan kamar (ROOM_CORRECTION)"
                                : request.DescriptionSnapshot.Trim())
                            : null,
                        CreateDateTime = DateTime.UtcNow,
                        CreateBy = actorUserId
                    };
                    ApplySource(item, request, source, performer, doctorShare, payloadHash, idempotencyKey, actorUserId, false);
                    doctorShareWritten = true;
                    await ApplyDoctorServiceAmountAsync(item, cancellationToken);
                    _dbContext.BilInvoiceItems.Add(item);
                    invoice.RowVersion = Guid.NewGuid();
                    needsCalculation = item.Status == BillingInvoiceItemStatuses.Active;

                    // BE-BKC-075 / BKC-DEC-116 / BKC-DES-046 / BIL-VAL-123: Auto-Reblock jika invoice rawat inap sudah berstatus CLEARED
                    // BE-RWI-147 / FIN-CON-01: label rawat inap seragam "RANAP".
                    if (string.Equals(invoice.ServiceType, "RANAP", StringComparison.OrdinalIgnoreCase))
                    {
                        await _consumerHandoffService.TriggerInpatientAutoReblockIfApplicableAsync(
                            invoice.Id,
                            InpatientClearanceReasonCodes.LateChargePosted,
                            actorUserId,
                            DateTimeOffset.UtcNow,
                            request.CorrelationId,
                            request.CausationId,
                            cancellationToken);
                    }
                }
            }

            _dbContext.BilChargeReceipts.Add(new BilChargeReceipt
            {
                IdempotencyKey = idempotencyKey,
                InvoiceItemId = item.Id,
                SourceDomain = source.SourceDomain,
                SourceDetailId = source.SourceDetailId,
                PayloadHash = payloadHash,
                CorrelationId = request.CorrelationId,
                ReceivedAt = DateTimeOffset.UtcNow,
                CreateDateTime = DateTime.UtcNow,
                CreateBy = actorUserId
            });

            await _dbContext.SaveChangesAsync(cancellationToken);

            // Perhitungan cakupan dan kewajiban mengikuti perubahan tagihan DI TRANSAKSI YANG SAMA (pola yang sama
            // dengan VoidItemAsync dan jalur diskon): item/receipt sudah tersimpan di atas, lalu satu versi kalkulasi
            // authoritative dibuat dari data itu. Kasir tidak perlu "Hitung Ulang Cakupan" sesudahnya, dan
            // BillingFinalizationService.IsCalculationCurrentAsync melihat versi ini lebih baru dari perubahan item.
            // Replay (SourceVersion sama, isi sama) tidak mengubah angka apa pun sehingga tidak melahirkan versi baru;
            // item koreksi kamar yang lahir sudah VOIDED juga tidak mengubah angka.
            if (needsCalculation)
                await RecalculateAfterChargeChangeAsync(invoice, createdInvoice, actorUserId, cancellationToken);

            if (transaction is not null) await transaction.CommitAsync(cancellationToken);
            await AuditAsync(createdInvoice ? "BillingInvoice.CreateCharge" : "BillingInvoice.UpsertCharge",
                invoice, item, request.CorrelationId, actorUserId, isReplay);
            // BIL-PERMISSION-1.7: satu peristiwa per baris yang tersimpan dengan DoctorShare 0 karena Medical Fee tidak
            // terjangkau. NoRule dan NOT_APPLICABLE sengaja tanpa peristiwa (tersimpan permanen di kolom jejak).
            if (doctorShareWritten && doctorShare.Resolution == BillingDoctorShareResolutions.Unavailable)
                await AuditDoctorShareUnavailableAsync(invoice, item, doctorShare, request.CorrelationId, actorUserId);
            return await MapDetailAsync(invoice, isReplay, cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            if (transaction is not null) await transaction.RollbackAsync(CancellationToken.None);
            throw new BillingInvoiceConflictException("Charge tidak dapat disimpan karena invoice, source, atau idempotency key sudah diproses.", exception);
        }
        catch
        {
            if (transaction is not null) await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    public async Task<InvoiceDetailResponse> VoidItemAsync(
        Guid invoiceId,
        Guid itemId,
        VoidInvoiceItemRequest request,
        Guid idempotencyKey,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        ValidateVoidRequest(invoiceId, itemId, request, idempotencyKey);
        IDbContextTransaction? transaction = null;
        try
        {
            if (_dbContext.Database.IsRelational())
            {
                // BE-MCU-025: batal penuh MCU memanggil void di dalam transaksinya sendiri; di sana
                // Billing ikut transaksi itu (tanpa commit/rollback sendiri), kunci tetap dipegang.
                if (_dbContext.Database.CurrentTransaction == null)
                {
                    transaction = await _dbContext.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable, cancellationToken);
                }
                await AcquireLockAsync($"BIL_ITEM_{itemId:N}", cancellationToken);
            }

            var invoice = await _dbContext.BilInvoices
                .Include(x => x.Items).ThenInclude(x => x.Category)
                .Include(x => x.Items).ThenInclude(x => x.Tariff).ThenInclude(x => x!.Drug).ThenInclude(x => x!.DispenseUnitMeasurement)
                .Include(x => x.DiscountApplications).ThenInclude(x => x.DiscountPolicy)
                .Include(x => x.CalculationVersions)
                .FirstOrDefaultAsync(x => x.Id == invoiceId && !x.IsDelete, cancellationToken)
                ?? throw new KeyNotFoundException("Invoice Billing tidak ditemukan.");
            var item = invoice.Items.FirstOrDefault(x => x.Id == itemId && !x.IsDelete)
                ?? throw new KeyNotFoundException("Item invoice Billing tidak ditemukan.");

            if (_dbContext.Database.IsRelational())
            {
                await AcquireLockAsync($"BIL_INPATIENT_CLEARANCE_{invoice.EncounterId:N}", cancellationToken);
                await AcquireLockAsync($"BIL_SOURCE_{item.SourceDomain}_{item.SourceDetailId}", cancellationToken);
            }

            var voidPayloadHash = ComputeVoidPayloadHash(invoiceId, item, request);
            if (item.Status == BillingInvoiceItemStatuses.Voided)
            {
                if (item.SourcePayloadHash != voidPayloadHash)
                    throw new BillingInvoiceConflictException(
                        "Item sudah dibatalkan oleh permintaan yang berbeda.");
                if (transaction is not null) await transaction.CommitAsync(cancellationToken);
                return await MapDetailAsync(invoice, true, cancellationToken);
            }

            if (invoice.Status != BillingInvoiceStatuses.Open)
                throw new BillingInvoiceValidationException(
                    "Invoice final tidak dapat diedit; ajukan adjustment.");
            if (invoice.RowVersion != request.ExpectedRowVersion)
                throw new BillingInvoiceConflictException(
                    "Data telah berubah. Muat ulang sebelum melanjutkan.");
            if (invoice.CalculationVersions.Any(x => !x.IsDelete && x.IsLocked))
                throw new BillingInvoiceValidationException(
                    "Item tidak dapat dibatalkan karena pelayanan atau pembayaran sudah diproses.");

            var voidSource = _sourceAdapter.ValidateVoid(item, request);
            var previousSourceVersion = item.SourceVersion;
            var previousSourceStatus = item.SourceStatus;
            var previousCalculationVersion = invoice.CurrentCalculationVersion;
            var beforeGross = invoice.Items
                .Where(x => !x.IsDelete && x.Status != BillingInvoiceItemStatuses.Voided)
                .Sum(x => x.Quantity * x.UnitPrice);

            item.Status = BillingInvoiceItemStatuses.Voided;
            item.VoidReason = request.Reason.Trim();
            item.SourceVersion = voidSource.SourceVersion;
            item.SourceStatus = voidSource.SourceStatus;
            item.SourceContractVersion = voidSource.ContractVersion;
            item.LastIdempotencyKey = idempotencyKey;
            item.LastCorrelationId = request.CorrelationId;
            item.LastCausationId = request.CausationId;
            item.SourcePayloadHash = voidPayloadHash;
            item.UpdateDateTime = DateTime.UtcNow;
            item.UpdateBy = actorUserId;

            // Token sementara ini memastikan calculation memakai mutation yang sama. SaveChanges
            // dilakukan sekali oleh calculation service di dalam transaction yang sama.
            invoice.RowVersion = Guid.NewGuid();
            invoice.UpdateDateTime = DateTime.UtcNow;
            invoice.UpdateBy = actorUserId;
            try
            {
                await _calculationService.RecalculateAsync(
                    invoice.Id,
                    new RecalculateInvoiceRequest
                    {
                        ExpectedRowVersion = invoice.RowVersion,
                        Reason = $"Void item: {request.Reason.Trim()}"
                    },
                    actorUserId,
                    cancellationToken);
            }
            catch (BillingCalculationConflictException exception)
            {
                throw new BillingInvoiceConflictException(exception.Message, exception);
            }
            catch (BillingCalculationValidationException exception)
            {
                throw new BillingInvoiceValidationException(exception.Message);
            }

            if (string.Equals(invoice.ServiceType, "RANAP", StringComparison.OrdinalIgnoreCase))
            {
                await _consumerHandoffService.TriggerInpatientAutoReblockIfApplicableAsync(
                    invoice.Id,
                    "CorrectionApplied",
                    actorUserId,
                    DateTimeOffset.UtcNow,
                    request.CorrelationId,
                    request.CausationId,
                    cancellationToken);
            }

            if (transaction is not null) await transaction.CommitAsync(cancellationToken);

            var afterGross = invoice.Items
                .Where(x => !x.IsDelete && x.Status != BillingInvoiceItemStatuses.Voided)
                .Sum(x => x.Quantity * x.UnitPrice);
            await AuditVoidAsync(
                invoice,
                item,
                previousSourceVersion,
                previousSourceStatus,
                previousCalculationVersion,
                beforeGross,
                afterGross,
                request.CorrelationId,
                actorUserId);
            return await MapDetailAsync(invoice, false, cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            if (transaction is not null) await transaction.RollbackAsync(CancellationToken.None);
            throw new BillingInvoiceConflictException(
                "Item tidak dapat dibatalkan karena invoice telah berubah.", exception);
        }
        catch
        {
            if (transaction is not null) await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
        finally
        {
            if (transaction is not null) await transaction.DisposeAsync();
        }
    }

    /// <summary>
    /// Membuat versi kalkulasi authoritative sesudah item invoice dibuat atau diubah. Dipanggil SESUDAH item dan
    /// receipt tersimpan dan SEBELUM transaksi di-commit, jadi item dan versi kalkulasinya commit atau rollback
    /// bersama (<see cref="BillingCalculationService.RecalculateAsync"/> ikut transaksi berjalan, tidak membuka
    /// sendiri). <c>invoice</c> adalah instance yang sedang dilacak; <c>RowVersion</c>-nya adalah token sementara yang
    /// baru saja disimpan, sehingga ExpectedRowVersion pasti cocok.
    ///
    /// Kegagalan kalkulasi TIDAK dianggap sukses dan TIDAK ditelan: perubahan tagihan dibatalkan seluruhnya (rollback),
    /// dengan pesan spesifik dari mesin kalkulasi. Untuk pemanggil jembatan klinis, kegagalan ini muncul sebagai
    /// penerusan yang perlu ditinjau (antrean rekonsiliasi), bukan hilang diam-diam.
    /// </summary>
    private async Task RecalculateAfterChargeChangeAsync(
        BilInvoice invoice,
        bool createdInvoice,
        Guid actorUserId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _calculationService.RecalculateAsync(
                invoice.Id,
                new RecalculateInvoiceRequest
                {
                    ExpectedRowVersion = invoice.RowVersion,
                    Reason = createdInvoice
                        ? "Perhitungan otomatis: invoice dibuat dengan item tagihan pertama."
                        : "Perhitungan otomatis: item tagihan ditambahkan atau diubah."
                },
                actorUserId,
                cancellationToken);
        }
        catch (BillingCalculationConflictException exception)
        {
            throw new BillingInvoiceConflictException(
                $"Perubahan tagihan dibatalkan karena perhitungan tagihan gagal diperbarui: {exception.Message} "
                + "Muat ulang tagihan lalu ulangi, atau hubungi petugas yang berwenang.",
                exception);
        }
        catch (BillingCalculationValidationException exception)
        {
            throw new BillingInvoiceValidationException(
                $"Perubahan tagihan dibatalkan karena perhitungan tagihan gagal diperbarui: {exception.Message} "
                + "Periksa kembali data tagihan atau hubungi petugas yang berwenang.");
        }
    }

    private async Task<BilInvoice> LoadInvoiceByItemAsync(Guid itemId, CancellationToken cancellationToken)
    {
        var invoiceId = await _dbContext.BilInvoiceItems.AsNoTracking()
            .Where(x => x.Id == itemId).Select(x => x.InvoiceId).SingleOrDefaultAsync(cancellationToken);
        if (invoiceId == Guid.Empty) throw new BillingInvoiceConflictException("Receipt idempotency tidak memiliki item Billing yang valid.");
        return await _dbContext.BilInvoices.AsNoTracking()
            .Include(x => x.Items).ThenInclude(x => x.Category)
            .Include(x => x.Items).ThenInclude(x => x.Tariff).ThenInclude(x => x!.Drug).ThenInclude(x => x!.DispenseUnitMeasurement)
            .Include(x => x.DiscountApplications).ThenInclude(x => x.DiscountPolicy)
            .Include(x => x.CalculationVersions)
            .SingleAsync(x => x.Id == invoiceId && !x.IsDelete, cancellationToken);
    }

    private async Task AcquireLockAsync(string key, CancellationToken cancellationToken) =>
        await _dbContext.Database.ExecuteSqlRawAsync("SELECT pg_advisory_xact_lock(hashtext({0}));", [key], cancellationToken);

    private Task AuditAsync(string action, BilInvoice invoice, BilInvoiceItem item, Guid correlationId, Guid actorUserId, bool replay) =>
        _loggerService.AuditAsync(LogCategory, action, "Perubahan running invoice dari source pelayanan.", new
        {
            InvoiceId = invoice.Id,
            InvoiceItemId = item.Id,
            item.SourceDomain,
            item.SourceVersion,
            item.SourceStatus,
            item.Quantity,
            item.UnitPrice,
            item.DoctorShare,
            // BE-BKC-092 / BIL-PERMISSION-1.7: tanpa PerformerReferenceId.
            item.IsFeeBearing,
            item.DoctorShareResolution,
            CorrelationId = correlationId,
            ActorUserId = actorUserId,
            IsReplay = replay
        });

    private Task AuditVoidAsync(
        BilInvoice invoice,
        BilInvoiceItem item,
        long previousSourceVersion,
        string previousSourceStatus,
        int previousCalculationVersion,
        decimal beforeGross,
        decimal afterGross,
        Guid correlationId,
        Guid actorUserId) =>
        _loggerService.AuditAsync(LogCategory, "BillingInvoice.VoidItem", "Item invoice dibatalkan tanpa menghapus histori.", new
        {
            InvoiceId = invoice.Id,
            InvoiceItemId = item.Id,
            item.SourceDomain,
            PreviousSourceVersion = previousSourceVersion,
            CurrentSourceVersion = item.SourceVersion,
            PreviousSourceStatus = previousSourceStatus,
            CurrentSourceStatus = item.SourceStatus,
            PreviousCalculationVersion = previousCalculationVersion,
            CurrentCalculationVersion = invoice.CurrentCalculationVersion,
            BeforeGrossAmount = beforeGross,
            AfterGrossAmount = afterGross,
            Reason = item.VoidReason,
            CorrelationId = correlationId,
            UserId = actorUserId,
            ActorUserId = actorUserId
        });

    private static void ApplySource(BilInvoiceItem item, UpsertChargeRequest request, BillingChargeSourceSnapshot source,
        ChargePerformer performer, DoctorShareOutcome doctorShare, string payloadHash, Guid idempotencyKey,
        Guid actorUserId, bool markUpdate = true)
    {
        // BE-BKC-091: pelaksana dari isian yang sudah tervalidasi.
        // BE-BKC-092: DoctorShare beserta asal dan id aturannya berasal dari ResolveDoctorShareAsync, bukan dari
        // request.DoctorShare untuk baris berjasa (BKC-DES-100). Pada pembaruan versi sumber ketiganya ditulis ulang
        // bersama-sama (BKC-DES-101), sehingga pasangan MEDICAL_FEE <-> id aturan selalu konsisten.
        item.IsFeeBearing = performer.IsFeeBearing;
        item.PerformerType = performer.Type;
        item.PerformerReferenceId = performer.ReferenceId;
        item.PerformerRoleCode = performer.RoleCode;
        item.DoctorShare = doctorShare.DoctorShare;
        item.DoctorShareResolution = doctorShare.Resolution;
        item.DoctorShareSharingRuleId = doctorShare.SharingRuleId;

        item.SourceDomain = source.SourceDomain;
        item.SourceDetailId = source.SourceDetailId;
        item.SourceVersion = request.SourceVersion;
        item.SourceContractVersion = request.ContractVersion.Trim();
        item.SourceStatus = source.SourceStatus;
        item.SourceOccurredAt = request.OccurredAt;
        item.CategoryId = request.CategoryId;
        item.TariffId = request.TariffId;
        item.DescriptionSnapshot = request.DescriptionSnapshot.Trim();
        item.Quantity = request.Quantity;
        item.UnitPrice = request.UnitPrice;
        item.LastIdempotencyKey = idempotencyKey;
        item.LastCorrelationId = request.CorrelationId;
        item.LastCausationId = request.CausationId;
        item.SourcePayloadHash = payloadHash;
        if (markUpdate)
        {
            item.UpdateDateTime = DateTime.UtcNow;
            item.UpdateBy = actorUserId;
        }
    }

    /// <summary>
    /// BE-BKC-092: hasil penentuan DoctorShare untuk satu baris yang ditulis UpsertChargeAsync.
    /// <see cref="UnavailableCause"/> hanya terisi bila <see cref="Resolution"/> = UNAVAILABLE dan dipakai payload
    /// audit BillingInvoice.DoctorShareUnavailable (NOT_INSTALLED, TIMEOUT, ERROR, UNAVAILABLE).
    /// </summary>
    private sealed record DoctorShareOutcome(decimal DoctorShare, string Resolution, Guid? SharingRuleId, string? UnavailableCause)
    {
        public static DoctorShareOutcome NotApplicable(decimal doctorShare) =>
            new(doctorShare, BillingDoctorShareResolutions.NotApplicable, null, null);

        public static DoctorShareOutcome NoRule() =>
            new(0m, BillingDoctorShareResolutions.NoRule, null, null);

        public static DoctorShareOutcome Unavailable(string cause) =>
            new(0m, BillingDoctorShareResolutions.Unavailable, null, cause);
    }

    private static class DoctorShareUnavailableCauses
    {
        public const string NotInstalled = "NOT_INSTALLED";
        public const string Timeout = "TIMEOUT";
        public const string Error = "ERROR";
        public const string Unavailable = "UNAVAILABLE";
    }

    /// <summary>
    /// BE-BKC-092 / BKC-DES-093..096, 02-backend-architecture.md §25.5: tentukan DoctorShare sebuah baris.
    /// <list type="bullet">
    /// <item>Tidak berjasa, berjasa tanpa TariffId, atau pemanggil sudah memegang transaksi (jalur MCU) →
    /// NOT_APPLICABLE; port tidak dipanggil dan nilai pemanggil dipakai apa adanya (perilaku lama).</item>
    /// <item>Resolved → MEDICAL_FEE, DoctorShare dihitung dengan rumus BKC-DES-096.</item>
    /// <item>NoRule → NO_RULE, DoctorShare 0.</item>
    /// <item>Unavailable, batas waktu habis, exception, atau jawaban tidak sah → UNAVAILABLE, DoctorShare 0.
    /// Baris tagihan tetap tersimpan (INV-MF-1).</item>
    /// </list>
    /// Untuk baris berjasa yang bertarif, request.DoctorShare tidak dipakai sama sekali (BKC-DES-100).
    /// </summary>
    private async Task<DoctorShareOutcome> ResolveDoctorShareAsync(
        UpsertChargeRequest request, ChargePerformer performer, CancellationToken cancellationToken)
    {
        if (!performer.IsFeeBearing
            || request.TariffId is not { } tariffId
            || performer.Type is null
            || performer.ReferenceId is not { } performerReferenceId)
            return DoctorShareOutcome.NotApplicable(request.DoctorShare);

        // BKC-DES-095: pemanggil yang memegang transaksi sendiri (MCU) tidak boleh menunggu Medical Fee di dalam
        // transaksinya; baris itu tetap NOT_APPLICABLE.
        if (_dbContext.Database.CurrentTransaction != null)
            return DoctorShareOutcome.NotApplicable(request.DoctorShare);

        var query = new BillingDoctorShareQuery(
            performer.Type,
            performerReferenceId,
            tariffId,
            DateOnly.FromDateTime(request.OccurredAt.ToOffset(AppTimezoneOffset).DateTime),
            performer.RoleCode);

        BillingDoctorShareResolution? resolution;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_doctorShareTimeout);
        try
        {
            // Ditunggu sampai selesai, tidak ditinggal: implementasi Medical Fee (MedicalFeeDoctorShareResolver) memakai
            // ApplicationDbContext scoped yang sama, jadi kueri yang masih berjalan tidak boleh bertabrakan dengan
            // transaksi Billing sesudahnya. Batas waktu efektif karena port meneruskan token ke setiap kuerinya.
            resolution = await _doctorShareResolver.ResolveAsync(query, timeout.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            await LogDoctorShareTimeoutAsync(request, performer);
            return DoctorShareOutcome.Unavailable(DoctorShareUnavailableCauses.Timeout);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Kontrak port melarang exception; bila tetap terjadi, baris tagihan tidak boleh ikut gagal (INV-MF-1).
            await _loggerService.ErrorAsync(LogCategory, "BillingInvoice.DoctorShareResolveFailed",
                "Pemanggilan Medical Fee gagal; DoctorShare dicatat 0.", ex, new
                {
                    request.SourceDomain,
                    PerformerType = performer.Type,
                    request.CorrelationId
                });
            return DoctorShareOutcome.Unavailable(DoctorShareUnavailableCauses.Error);
        }

        // Permintaan dibatalkan pemanggilnya (bukan batas waktu): port mengubahnya menjadi Unavailable, tetapi
        // pencatatan tidak boleh berlanjut seolah Medical Fee tidak terjangkau.
        cancellationToken.ThrowIfCancellationRequested();

        if (resolution is not null)
        {
            if (resolution.Outcome == BillingDoctorShareOutcomes.Resolved
                && resolution.SharingPercentage is { } percentage
                && percentage >= 0m && percentage <= 100m
                && resolution.SharingRuleId is { } sharingRuleId
                && sharingRuleId != Guid.Empty)
                return new DoctorShareOutcome(
                    ComputeDoctorShare(request.Quantity, request.UnitPrice, percentage),
                    BillingDoctorShareResolutions.MedicalFee,
                    sharingRuleId,
                    null);

            if (resolution.Outcome == BillingDoctorShareOutcomes.NoRule)
                return DoctorShareOutcome.NoRule();

            if (resolution.Outcome == BillingDoctorShareOutcomes.Unavailable)
            {
                if (_doctorShareResolver is NullBillingDoctorShareResolver)
                    return DoctorShareOutcome.Unavailable(DoctorShareUnavailableCauses.NotInstalled);

                // Port mematuhi kontrak "tidak melempar": pembatalan karena batas waktu ia ubah sendiri menjadi
                // Unavailable. Sebabnya tetap dicatat TIMEOUT bila batas waktu Billing yang memicunya.
                if (timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
                {
                    await LogDoctorShareTimeoutAsync(request, performer);
                    return DoctorShareOutcome.Unavailable(DoctorShareUnavailableCauses.Timeout);
                }

                return DoctorShareOutcome.Unavailable(DoctorShareUnavailableCauses.Unavailable);
            }
        }

        // Resolved tanpa persentase/id aturan yang sah, persentase di luar 0..100, outcome tak dikenal, atau jawaban
        // null. Disimpan sebagai UNAVAILABLE agar check constraint MEDICAL_FEE <-> id aturan tetap terjaga.
        await _loggerService.ErrorAsync(LogCategory, "BillingInvoice.DoctorShareResolveFailed",
            "Jawaban Medical Fee tidak sesuai kontrak; DoctorShare dicatat 0.", null, new
            {
                request.SourceDomain,
                PerformerType = performer.Type,
                Outcome = resolution?.Outcome,
                request.CorrelationId
            });
        return DoctorShareOutcome.Unavailable(DoctorShareUnavailableCauses.Error);
    }

    private Task LogDoctorShareTimeoutAsync(UpsertChargeRequest request, ChargePerformer performer) =>
        _loggerService.WarningAsync(LogCategory, "BillingInvoice.DoctorShareTimeout",
            "Medical Fee tidak menjawab dalam batas waktu; DoctorShare dicatat 0.", new
            {
                request.SourceDomain,
                PerformerType = performer.Type,
                TimeoutMilliseconds = (int)_doctorShareTimeout.TotalMilliseconds,
                request.CorrelationId
            });

    /// <summary>
    /// BKC-DES-096: DoctorShare = Round(gross × persentase / 100, 2, AwayFromZero), lalu dibatasi tidak melebihi
    /// gross yang dibulatkan ke bawah 2 desimal agar CK_BilInvoiceItem_Amounts (DoctorShare ≤ gross) tidak pernah
    /// dilanggar. Contoh: 0,5 × 20.010,01 pada 100% → gross 10.005,005 → 10.005,01 → dibatasi 10.005,00.
    /// </summary>
    private static decimal ComputeDoctorShare(decimal quantity, decimal unitPrice, decimal percentage)
    {
        var gross = quantity * unitPrice;
        var share = decimal.Round(gross * percentage / 100m, 2, MidpointRounding.AwayFromZero);
        return Math.Min(share, decimal.Round(gross, 2, MidpointRounding.ToZero));
    }

    private Task AuditDoctorShareUnavailableAsync(BilInvoice invoice, BilInvoiceItem item, DoctorShareOutcome doctorShare,
        Guid correlationId, Guid actorUserId) =>
        // BIL-PERMISSION-1.7: tanpa nama pelaksana dan tanpa persentase.
        _loggerService.AuditAsync(LogCategory, "BillingInvoice.DoctorShareUnavailable",
            "Item berjasa tersimpan dengan DoctorShare 0 karena Medical Fee tidak terjangkau.", new
            {
                InvoiceId = invoice.Id,
                InvoiceItemId = item.Id,
                item.SourceDomain,
                item.PerformerType,
                Cause = doctorShare.UnavailableCause ?? DoctorShareUnavailableCauses.Unavailable,
                CorrelationId = correlationId,
                ActorUserId = actorUserId
            });

    /// <summary>
    /// BE-BKC-091: isian pelaksana yang sudah dinormalisasi. Jenis dibuat huruf besar dan dipangkas; teks kosong dan
    /// Guid.Empty dianggap tidak diisi. Bentuk inilah yang disimpan ke baris, dipakai hash, dan dibandingkan pada
    /// aturan gabung (BKC-DES-098) serta pemeriksaan replay (BIL-VAL-167).
    /// </summary>
    private readonly record struct ChargePerformer(bool IsFeeBearing, string? Type, Guid? ReferenceId, string? RoleCode)
    {
        public bool HasAnyPerformerField => Type is not null || ReferenceId is not null || RoleCode is not null;

        public bool Matches(BilInvoiceItem item) =>
            item.IsFeeBearing == IsFeeBearing
            && string.Equals(item.PerformerType, Type, StringComparison.Ordinal)
            && item.PerformerReferenceId == ReferenceId
            && string.Equals(item.PerformerRoleCode, RoleCode, StringComparison.Ordinal);
    }

    // BIL-VAL-165 / BKC-DES-103: bentuk saja (huruf besar, angka, garis bawah, maksimal 30); tidak dicocokkan ke
    // master peran Medical Fee.
    private static readonly Regex PerformerRoleCodePattern =
        new("^[A-Z0-9_]{1,30}$", RegexOptions.CultureInvariant);

    private static ChargePerformer NormalizePerformer(
        bool isFeeBearing, string? performerType, Guid? performerReferenceId, string? performerRoleCode) =>
        new(
            isFeeBearing,
            string.IsNullOrWhiteSpace(performerType) ? null : performerType.Trim().ToUpperInvariant(),
            performerReferenceId is { } id && id != Guid.Empty ? id : null,
            string.IsNullOrWhiteSpace(performerRoleCode) ? null : performerRoleCode.Trim());

    /// <summary>
    /// BIL-VAL-161..166 tanpa akses basis data. Permintaan tanpa penanda berjasa dan tanpa isian pelaksana (seluruh
    /// pemanggil lama) langsung lolos tanpa perubahan perilaku.
    /// </summary>
    private static ChargePerformer ValidatePerformer(UpsertChargeRequest request, BillingChargeSourceSnapshot source)
    {
        var performer = NormalizePerformer(
            request.IsFeeBearing, request.PerformerType, request.PerformerReferenceId, request.PerformerRoleCode);
        if (!performer.IsFeeBearing && !performer.HasAnyPerformerField) return performer;

        // BIL-VAL-166 / BKC-DES-102: sumber klinis belum boleh mengirim pelaksana sampai BKC-OQ-148 ditutup.
        if (!IsManualEntrySource(source.SourceDomain))
            throw new BillingInvoiceValidationException("Pelaksana untuk sumber layanan ini belum didukung.");
        if (!performer.IsFeeBearing)
            throw new BillingInvoiceValidationException("Pelaksana hanya diisi bila layanan ditandai berjasa."); // BIL-VAL-164
        if (performer.Type is null || performer.ReferenceId is null)
            throw new BillingInvoiceValidationException("Pilih tenaga medis pelaksana untuk layanan berjasa."); // BIL-VAL-161
        if (performer.Type is not (BillingPerformerTypes.Doctor or BillingPerformerTypes.Workforce))
            throw new BillingInvoiceValidationException("Jenis pelaksana tidak dikenal."); // BIL-VAL-162
        if (performer.RoleCode is not null && !PerformerRoleCodePattern.IsMatch(performer.RoleCode))
            throw new BillingInvoiceValidationException("Kode peran pelaksana tidak valid."); // BIL-VAL-165
        return performer;
    }

    // BIL-VAL-163: pelaksana ada, tidak dihapus, dan aktif pada master sesuai jenisnya. Rujukan polimorfik tanpa FK
    // (BKC-DEC-178), jadi pemeriksaan ini satu-satunya penjaga keberadaan pelaksana.
    private async Task EnsurePerformerActiveAsync(ChargePerformer performer, CancellationToken cancellationToken)
    {
        var referenceId = performer.ReferenceId!.Value;
        var exists = performer.Type == BillingPerformerTypes.Doctor
            ? await _dbContext.MstDoctors.AsNoTracking()
                .AnyAsync(x => x.Id == referenceId && !x.IsDelete && x.IsActive, cancellationToken)
            : await _dbContext.MstWorkforceProfiles.AsNoTracking()
                .AnyAsync(x => x.Id == referenceId && !x.IsDelete && x.IsActive, cancellationToken);
        if (!exists)
            throw new BillingInvoiceValidationException("Tenaga medis pelaksana tidak ditemukan atau sudah tidak aktif.");
    }

    /// <summary>
    /// Menyalin komponen jasa dokter dari master tarif ke baris tagihan, dasar bruto PPh 21 dokter (K-18). Hanya bila
    /// harga satuan baris sama dengan harga normal tarif: harga kontrak penjamin atau harga lain belum punya rincian
    /// komponen sendiri, jadi dibiarkan kosong (diisi manual di Jasa Medis), tidak ditebak.
    /// </summary>
    private async Task ApplyDoctorServiceAmountAsync(BilInvoiceItem item, CancellationToken cancellationToken)
    {
        item.DoctorServiceAmount = null;
        if (item.TariffId is not Guid tariffId)
        {
            // Tanpa tarif tidak ada dasar harga yang dapat dibekukan (BIL-BE-02): dikosongkan, bukan ditebak.
            BillingPriceSnapshot.Apply(item, null);
            return;
        }

        var tariff = await _dbContext.MstTariffs.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == tariffId && !x.IsDelete, cancellationToken);

        // FIN Fase 4 / BIL-BE-02: dasar harga dibekukan pada saat yang sama dengan komponen jasa dokter, yaitu saat baris
        // dibuat atau pasangan tarif + harga satuannya berubah. Komponen tarif ikut dimuat hanya untuk tarif berbasis komponen.
        var components = tariff?.PricingMode == MstTariffPricingModes.ComponentBased
            ? await _dbContext.Set<MstTariffComponent>().AsNoTracking()
                .Where(x => x.TariffId == tariffId && !x.IsDelete && x.IsActive)
                .ToListAsync(cancellationToken)
            : new List<MstTariffComponent>();
        BillingPriceSnapshot.Apply(item, BillingPriceSnapshot.Build(tariff, components, item.UnitPrice, DateTimeOffset.UtcNow));

        if (tariff?.DoctorServiceAmount is decimal component
            && item.UnitPrice == tariff.NormalPrice && component <= item.UnitPrice)
        {
            item.DoctorServiceAmount = component;
        }
    }

    private static void ValidateRequest(UpsertChargeRequest request, Guid idempotencyKey)
    {
        if (idempotencyKey == Guid.Empty) throw new BillingInvoiceValidationException("Idempotency-Key wajib diisi.");
        if (request.EncounterId == Guid.Empty) throw new BillingInvoiceValidationException("EncounterId wajib diisi.");
        if (request.CategoryId == Guid.Empty) throw new BillingInvoiceValidationException("CategoryId wajib diisi.");
        if (request.SourceVersion <= 0) throw new BillingInvoiceValidationException("SourceVersion harus lebih besar dari nol.");
        if (request.OccurredAt == default) throw new BillingInvoiceValidationException("OccurredAt wajib diisi.");
        if (request.CorrelationId == Guid.Empty || request.CausationId == Guid.Empty)
            throw new BillingInvoiceValidationException("CorrelationId dan CausationId wajib diisi.");
        if (string.IsNullOrWhiteSpace(request.DescriptionSnapshot))
            throw new BillingInvoiceValidationException("DescriptionSnapshot wajib diisi.");
        if (request.Quantity <= 0 || request.UnitPrice < 0 || request.DoctorShare < 0)
            throw new BillingInvoiceValidationException("Quantity harus positif dan nominal tidak boleh negatif.");
        if (request.DoctorShare > request.Quantity * request.UnitPrice)
            throw new BillingInvoiceValidationException("DoctorShare tidak boleh melebihi gross item.");
    }

    private static void ValidateVoidRequest(
        Guid invoiceId,
        Guid itemId,
        VoidInvoiceItemRequest request,
        Guid idempotencyKey)
    {
        if (invoiceId == Guid.Empty || itemId == Guid.Empty)
            throw new BillingInvoiceValidationException("InvoiceId dan ItemId wajib diisi.");
        if (idempotencyKey == Guid.Empty)
            throw new BillingInvoiceValidationException("Idempotency-Key wajib diisi.");
        if (request.ExpectedRowVersion == Guid.Empty)
            throw new BillingInvoiceValidationException("ExpectedRowVersion wajib diisi.");
        if (request.SourceVersion <= 0)
            throw new BillingInvoiceValidationException("SourceVersion harus lebih besar dari nol.");
        if (string.IsNullOrWhiteSpace(request.SourceStatus))
            throw new BillingInvoiceValidationException("SourceStatus wajib diisi.");
        if (string.IsNullOrWhiteSpace(request.ContractVersion))
            throw new BillingInvoiceValidationException("ContractVersion wajib diisi.");
        if (string.IsNullOrWhiteSpace(request.Reason))
            throw new BillingInvoiceValidationException("Alasan pembatalan wajib diisi.");
        if (request.Reason.Trim().Length > 500)
            throw new BillingInvoiceValidationException("Alasan pembatalan maksimal 500 karakter.");
        if (request.CorrelationId == Guid.Empty || request.CausationId == Guid.Empty)
            throw new BillingInvoiceValidationException("CorrelationId dan CausationId wajib diisi.");
    }

    private static string ComputePayloadHash(
        UpsertChargeRequest request,
        BillingChargeSourceSnapshot source,
        ChargePerformer performer)
    {
        string canonical;

        if (string.Equals(
            source.SourceDomain,
            "ADHOC_CATALOG",
            StringComparison.OrdinalIgnoreCase))
        {
            canonical = string.Join('|',
                request.EncounterId.ToString("N"),
                source.SourceDomain,
                source.SourceDetailId,
                request.SourceVersion.ToString(CultureInfo.InvariantCulture),
                source.SourceStatus,
                request.CategoryId.ToString("N"),
                request.TariffId?.ToString("N") ?? string.Empty,
                request.DescriptionSnapshot.Trim(),
                request.Quantity.ToString(CultureInfo.InvariantCulture),
                request.UnitPrice.ToString(CultureInfo.InvariantCulture),
                request.DoctorShare.ToString(CultureInfo.InvariantCulture),
                request.ContractVersion.Trim(),
                request.CorrelationId.ToString("N"),
                request.CausationId.ToString("N"));
        }
        else
        {
            canonical = string.Join('|',
                request.EncounterId.ToString("N"),
                source.SourceDomain,
                source.SourceDetailId,
                request.SourceVersion.ToString(CultureInfo.InvariantCulture),
                source.SourceStatus,
                request.OccurredAt.ToUniversalTime()
                    .ToString("O", CultureInfo.InvariantCulture),
                request.CategoryId.ToString("N"),
                request.DescriptionSnapshot.Trim(),
                request.Quantity.ToString(CultureInfo.InvariantCulture),
                request.UnitPrice.ToString(CultureInfo.InvariantCulture),
                request.DoctorShare.ToString(CultureInfo.InvariantCulture),
                request.ContractVersion.Trim(),
                request.CorrelationId.ToString("N"),
                request.CausationId.ToString("N"));
        }

        // BKC-DES-099: ruas pelaksana ditambahkan HANYA untuk baris berjasa. Permintaan lama dan permintaan tidak
        // berjasa menghasilkan hash yang persis sama dengan rumus sebelum revisi 2.4, sehingga tanda terima lama
        // tetap cocok saat dikirim ulang dan tidak muncul 409 palsu.
        if (performer.IsFeeBearing)
        {
            canonical = string.Join('|',
                canonical,
                "FEE_BEARING",
                performer.Type ?? string.Empty,
                performer.ReferenceId?.ToString("N") ?? string.Empty,
                performer.RoleCode ?? string.Empty);
        }

        return Convert.ToHexString(
            SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
    }

    private static string ComputeVoidPayloadHash(
        Guid invoiceId,
        BilInvoiceItem item,
        VoidInvoiceItemRequest request)
    {
        var canonical = string.Join('|',
            invoiceId.ToString("N"),
            item.Id.ToString("N"),
            item.SourceDomain,
            item.SourceDetailId,
            request.ExpectedRowVersion.ToString("N"),
            request.SourceVersion.ToString(CultureInfo.InvariantCulture),
            request.SourceStatus.Trim().ToUpperInvariant(),
            request.ContractVersion.Trim(),
            request.Reason.Trim(),
            request.CorrelationId.ToString("N"),
            request.CausationId.ToString("N"));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
    }

    private static string MapPaymentTypeLabel(EncounterPaymentType paymentType) => paymentType switch
    {
        EncounterPaymentType.Cash => "Tunai",
        EncounterPaymentType.Insurance => "Asuransi",
        EncounterPaymentType.CompanyGuarantor => "Penjamin Perusahaan",
        _ => paymentType.ToString()
    };

    private static string MapServiceType(EncounterType encounterType) => encounterType switch
    {
        EncounterType.Outpatient => "RAJAL",
        EncounterType.Emergency => "IGD",
        EncounterType.Inpatient => "RANAP",
        EncounterType.MedicalCheckup => "MCU",
        EncounterType.Telemedicine => "TELEMEDICINE",
        _ => throw new BillingInvoiceValidationException("Jenis encounter belum didukung untuk Billing.")
    };

    /// <summary>
    /// Resolver satuan tunggal item invoice: BilInvoiceItem -> Tariff -> Drug -> DispenseUnitMeasurement ->
    /// MeasurementName, hanya untuk kategori Pharmacy (obat/alkes). Dipakai bersama oleh <see cref="MapItems"/>
    /// (Running Invoice) dan estimasi biaya rawat inap supaya kedua layar tidak punya dua rumus satuan.
    /// Mengembalikan null bila bukan kategori Pharmacy atau master satuan tidak tersedia; pemanggil yang
    /// butuh teks tampilan menentukan fallback-nya sendiri. Pemanggil MUST memuat Category dan
    /// Tariff.Drug.DispenseUnitMeasurement (lihat <see cref="MapItems"/>).
    /// </summary>
    internal static string? ResolveItemUnit(BilInvoiceItem item) =>
        (item.Category?.IsPharmacy == true || item.Tariff?.Drug != null)
            ? item.Tariff?.Drug?.DispenseUnitMeasurement?.MeasurementName
            : null;

    /// <summary>
    /// Pemetaan tunggal <see cref="BilInvoiceItem"/> -> <see cref="InvoiceItemResponse"/>, dipakai
    /// <see cref="MapDetail"/> (GET /{id}) maupun <see cref="BillingPayerEditService.GetEditContextAsync"/>
    /// (GET /{id}/edit-context, BE-BKC-FIX-009) supaya kedua layar membaca deskripsi/satuan/harga
    /// satuan/qty/kategori item yang identik dari satu rumus, bukan dua salinan yang bisa menyimpang.
    /// Pemanggil MUST memuat invoice dengan Include(Items).ThenInclude(Category) DAN
    /// Include(Items).ThenInclude(Tariff).ThenInclude(Drug).ThenInclude(DispenseUnitMeasurement) -
    /// tanpa include kedua, Unit selalu null untuk item farmasi.
    /// </summary>
    internal static List<InvoiceItemResponse> MapItems(
        IEnumerable<BilInvoiceItem> items,
        IReadOnlyDictionary<(string Type, Guid Id), string>? performerNames = null) =>
        items.Where(x => !x.IsDelete)
            .OrderBy(x => x.CreateDateTime).Select(x => new InvoiceItemResponse
            {
                Id = x.Id,
                SourceDomain = x.SourceDomain,
                SourceDetailId = x.SourceDetailId,
                SourceVersion = x.SourceVersion,
                SourceContractVersion = x.SourceContractVersion,
                SourceStatus = x.SourceStatus,
                SourceOccurredAt = x.SourceOccurredAt,
                CategoryId = x.CategoryId,
                CategoryCode = x.Category != null ? x.Category.TariffCategoryCode : string.Empty,
                CategoryName = x.Category != null ? x.Category.TariffCategoryName : string.Empty,
                DescriptionSnapshot = x.DescriptionSnapshot,
                // Enhancement (di luar roadmap, permintaan langsung pengguna): satuan dispensing
                // obat/alkes untuk kolom "Satuan" Menu Pembayaran - hanya kategori Pharmacy/Drug/
                // Consumable-Alkes yang punya konsep satuan dispensing, kategori lain tetap null.
                Unit = ResolveItemUnit(x),
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                DoctorShare = x.DoctorShare,
                GrossAmount = x.Quantity * x.UnitPrice,
                IsFeeBearing = x.IsFeeBearing,
                PerformerType = x.PerformerType,
                PerformerReferenceId = x.PerformerReferenceId,
                PerformerRoleCode = x.PerformerRoleCode,
                PerformerDisplayName = ResolvePerformerDisplayName(x, performerNames),
                DoctorShareResolution = x.DoctorShareResolution,
                Pricing = BillingPriceSnapshot.ToResponse(x),
                Status = x.Status,
                VoidReason = x.VoidReason
            }).ToList();

    private static string? ResolvePerformerDisplayName(
        BilInvoiceItem item,
        IReadOnlyDictionary<(string Type, Guid Id), string>? performerNames) =>
        item.IsFeeBearing
        && item.PerformerType is { } type
        && item.PerformerReferenceId is { } id
        && performerNames is not null
        && performerNames.TryGetValue((type, id), out var name)
            ? name
            : null;

    /// <summary>
    /// BE-BKC-091: nama tampilan pelaksana untuk seluruh baris berjasa pada satu invoice, dimuat sekali per detail
    /// (paling banyak satu query MstDoctor dan satu query MstWorkforceProfile), bukan per baris. Rujukan yang sudah
    /// dihapus tidak ikut, sehingga namanya tampil null; pelaksana yang kemudian dinonaktifkan tetap bernama.
    /// Mengembalikan null tanpa query bila invoice tidak punya baris berjasa.
    /// </summary>
    private async Task<IReadOnlyDictionary<(string Type, Guid Id), string>?> LoadPerformerNamesAsync(
        IEnumerable<BilInvoiceItem> items,
        CancellationToken cancellationToken)
    {
        var references = items
            .Where(x => !x.IsDelete && x.IsFeeBearing && x.PerformerType != null && x.PerformerReferenceId != null)
            .Select(x => (Type: x.PerformerType!, Id: x.PerformerReferenceId!.Value))
            .Distinct()
            .ToList();
        if (references.Count == 0) return null;

        var names = new Dictionary<(string Type, Guid Id), string>();

        var doctorIds = references.Where(x => x.Type == BillingPerformerTypes.Doctor).Select(x => x.Id).ToList();
        if (doctorIds.Count > 0)
        {
            var doctors = await _dbContext.MstDoctors.AsNoTracking()
                .Where(x => doctorIds.Contains(x.Id) && !x.IsDelete)
                .Select(x => new { x.Id, x.FullName })
                .ToListAsync(cancellationToken);
            foreach (var doctor in doctors)
                names[(BillingPerformerTypes.Doctor, doctor.Id)] = doctor.FullName;
        }

        var workforceIds = references.Where(x => x.Type == BillingPerformerTypes.Workforce).Select(x => x.Id).ToList();
        if (workforceIds.Count > 0)
        {
            var workforces = await _dbContext.MstWorkforceProfiles.AsNoTracking()
                .Where(x => workforceIds.Contains(x.Id) && !x.IsDelete)
                .Select(x => new { x.Id, x.DisplayName })
                .ToListAsync(cancellationToken);
            foreach (var workforce in workforces)
                names[(BillingPerformerTypes.Workforce, workforce.Id)] = workforce.DisplayName;
        }

        return names;
    }

    // Seluruh respons InvoiceDetailResponse lewat jalur ini agar nama pelaksana selalu terisi (BIL-API-2.1).
    private async Task<InvoiceDetailResponse> MapDetailAsync(
        BilInvoice invoice,
        bool isReplay,
        CancellationToken cancellationToken) =>
        MapDetail(invoice, isReplay, await LoadPerformerNamesAsync(invoice.Items, cancellationToken));

    private static InvoiceDetailResponse MapDetail(
        BilInvoice invoice,
        bool isReplay,
        IReadOnlyDictionary<(string Type, Guid Id), string>? performerNames)
    {
        var items = MapItems(invoice.Items, performerNames);
        var activeItems = items.Where(x => x.Status != BillingInvoiceItemStatuses.Voided).ToList();
        return new InvoiceDetailResponse
        {
            Id = invoice.Id,
            EncounterId = invoice.EncounterId,
            InvoiceNumber = invoice.InvoiceNumber,
            ServiceType = invoice.ServiceType,
            Status = invoice.Status,
            CurrentCalculationVersion = invoice.CurrentCalculationVersion,
            RunningGrossAmount = activeItems.Sum(x => x.GrossAmount),
            ActiveItemCount = activeItems.Count,
            CreateDateTime = invoice.CreateDateTime,
            RowVersion = invoice.RowVersion,
            InvoiceDate = invoice.InvoiceDate,
            InvoiceBusinessDate = invoice.InvoiceBusinessDate
                ?? (invoice.InvoiceDate.HasValue ? (DateTime?)BillingBusinessDate.FromInstant(invoice.InvoiceDate.Value) : null),
            InvoiceBusinessDateIsDerived = invoice.InvoiceBusinessDate is null && invoice.InvoiceDate.HasValue,
            ClosedAt = invoice.ClosedAt,
            IsReplay = isReplay,
            Items = items,
            Discounts = invoice.DiscountApplications
                .Where(x => !x.IsDelete)
                .OrderByDescending(x => x.CreateDateTime)
                .Select(x => BillingDiscountService.Map(x, invoice.RowVersion))
                .ToList(),
            CalculationVersions = invoice.CalculationVersions
                .Where(x => !x.IsDelete)
                .OrderByDescending(x => x.VersionNo)
                .Select(x => BillingCalculationService.MapResponse(x, invoice.RowVersion))
                .ToList()
        };
    }

    public static readonly TimeSpan AppTimezoneOffset = TimeSpan.FromHours(7); // WIB (UTC+7)

    public static (DateTime? UtcFrom, DateTime? UtcTo) ResolveDateRangeUtc(
        DateTime? startDate, DateTime? endDate, DateTime? visitDateFrom, DateTime? visitDateTo, string? period)
    {
        var fromDate = startDate ?? visitDateFrom;
        var toDate = endDate ?? visitDateTo;

        if (!string.IsNullOrWhiteSpace(period))
        {
            var p = period.Trim().ToLowerInvariant();
            var nowWib = DateTimeOffset.UtcNow.ToOffset(AppTimezoneOffset);
            var todayWib = new DateTime(nowWib.Year, nowWib.Month, nowWib.Day, 0, 0, 0, DateTimeKind.Unspecified);

            if (p is "all" or "semua" or "semua_periode" or "semuaperiode")
            {
                return (null, null);
            }
            if (p is "today" or "hari_ini" or "hariini")
            {
                var fromWib = todayWib;
                var toWib = todayWib.AddDays(1).AddTicks(-1);
                return (new DateTimeOffset(fromWib, AppTimezoneOffset).UtcDateTime, new DateTimeOffset(toWib, AppTimezoneOffset).UtcDateTime);
            }
            if (p is "yesterday" or "kemaren" or "kemarin")
            {
                var yWib = todayWib.AddDays(-1);
                var toWib = todayWib.AddTicks(-1);
                return (new DateTimeOffset(yWib, AppTimezoneOffset).UtcDateTime, new DateTimeOffset(toWib, AppTimezoneOffset).UtcDateTime);
            }
            if (p is "last7days" or "7_days" or "7hari" or "thisweek" or "this_week" or "minggu_ini" or "mingguini")
            {
                var fromWib = todayWib.AddDays(-7);
                var toWib = todayWib.AddDays(1).AddTicks(-1);
                return (new DateTimeOffset(fromWib, AppTimezoneOffset).UtcDateTime, new DateTimeOffset(toWib, AppTimezoneOffset).UtcDateTime);
            }
            if (p is "last30days" or "30_days" or "30hari" or "thismonth" or "this_month" or "bulan_ini" or "bulanini")
            {
                var fromWib = todayWib.AddDays(-30);
                var toWib = todayWib.AddDays(1).AddTicks(-1);
                return (new DateTimeOffset(fromWib, AppTimezoneOffset).UtcDateTime, new DateTimeOffset(toWib, AppTimezoneOffset).UtcDateTime);
            }
        }

        DateTime? resolvedUtcFrom = null;
        DateTime? resolvedUtcTo = null;

        if (fromDate.HasValue)
        {
            var dt = fromDate.Value;
            var wibDate = dt.Kind == DateTimeKind.Utc
                ? DateTimeOffset.UtcNow.ToOffset(AppTimezoneOffset).Date
                : new DateTime(dt.Year, dt.Month, dt.Day, 0, 0, 0, DateTimeKind.Unspecified);
            resolvedUtcFrom = new DateTimeOffset(wibDate, AppTimezoneOffset).UtcDateTime;
        }

        if (toDate.HasValue)
        {
            var dt = toDate.Value;
            var wibDate = dt.Kind == DateTimeKind.Utc
                ? DateTimeOffset.UtcNow.ToOffset(AppTimezoneOffset).Date.AddDays(1).AddTicks(-1)
                : new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59, 999, DateTimeKind.Unspecified);
            resolvedUtcTo = new DateTimeOffset(wibDate, AppTimezoneOffset).UtcDateTime;
        }

        return (resolvedUtcFrom, resolvedUtcTo);
    }

    public async Task<List<PatientJourneyNoteResponse>> GetPatientJourneyNotesAsync(
        Guid invoiceId, CancellationToken cancellationToken)
    {
        var invoice = await _dbContext.BilInvoices.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == invoiceId && !x.IsDelete, cancellationToken)
            ?? throw new KeyNotFoundException("Invoice Billing tidak ditemukan.");

        var encounter = await _dbContext.RegPatientEncounters.AsNoTracking()
            .Include(x => x.ServiceUnit)
            .Include(x => x.Clinic)
            .FirstOrDefaultAsync(x => x.Id == invoice.EncounterId && !x.IsDelete, cancellationToken);

        var timeline = new List<PatientJourneyNoteResponse>();

        if (encounter == null)
        {
            timeline.Add(new PatientJourneyNoteResponse
            {
                Source = "Billing",
                Note = "Tagihan dibuat tanpa data kunjungan terhubung.",
                Timestamp = invoice.CreateDateTime
            });
            return timeline;
        }

        // 1. Kiosk
        if (encounter.IsFromKiosk || encounter.KioskScanSessionId.HasValue || encounter.RegistrationSource == EncounterRegistrationSource.Kiosk)
        {
            timeline.Add(new PatientJourneyNoteResponse
            {
                Source = "Kiosk",
                Note = !string.IsNullOrWhiteSpace(encounter.Notes) && encounter.Notes.Contains("Kiosk", StringComparison.OrdinalIgnoreCase)
                    ? encounter.Notes
                    : "Pasien melakukan check-in mandiri di Anjungan Kiosk.",
                Timestamp = encounter.RegisteredAt.AddMinutes(-5)
            });
        }

        // 2. Admisi
        timeline.Add(new PatientJourneyNoteResponse
        {
            Source = "Admisi",
            Note = !string.IsNullOrWhiteSpace(encounter.Notes) && !encounter.Notes.Contains("Kiosk", StringComparison.OrdinalIgnoreCase)
                ? encounter.Notes
                : (!string.IsNullOrWhiteSpace(encounter.ChiefComplaint)
                    ? $"Pendaftaran kunjungan terkonfirmasi. Keluhan utama: {encounter.ChiefComplaint}"
                    : "Pasien menyelesaikan proses pendaftaran dan verifikasi berkas di Admisi."),
            Timestamp = encounter.RegisteredAt
        });

        // 3. Unit Layanan (IGD / Poliklinik / Service Unit)
        var serviceUnitName = encounter.ServiceUnit?.ServiceUnitName
            ?? (encounter.Clinic?.ClinicName
                ?? (encounter.EncounterType == EncounterType.Emergency ? "IGD" : (encounter.EncounterType == EncounterType.Inpatient ? "Rawat Inap" : "Poliklinik")));

        timeline.Add(new PatientJourneyNoteResponse
        {
            Source = serviceUnitName,
            Note = !string.IsNullOrWhiteSpace(encounter.ChiefComplaint)
                ? $"Pemeriksaan dan tindakan medis di unit {serviceUnitName}. Keluhan: {encounter.ChiefComplaint}"
                : $"Pelayanan medis dan konsultasi di unit {serviceUnitName}.",
            Timestamp = encounter.CheckedInAt ?? encounter.RegisteredAt.AddMinutes(15)
        });

        // 4. Unit Terakhir / Pelepasan / Pemulangan
        var clearance = await _dbContext.BilInpatientClearanceHandoffs.AsNoTracking()
            .Where(x => x.InvoiceId == invoice.Id && !x.IsDelete)
            .OrderByDescending(x => x.FinancialVersion)
            .FirstOrDefaultAsync(cancellationToken);

        if (clearance != null)
        {
            timeline.Add(new PatientJourneyNoteResponse
            {
                Source = "Unit Terakhir",
                Note = $"Evaluasi kelayakan pemulangan rawat inap: Status {clearance.ClearanceStatus}, Alasan: {clearance.ReasonCode}.",
                Timestamp = clearance.EffectiveAt.UtcDateTime
            });
        }
        else if (encounter.CompletedAt.HasValue)
        {
            timeline.Add(new PatientJourneyNoteResponse
            {
                Source = "Unit Terakhir",
                Note = $"Pelayanan selesai di unit {serviceUnitName}. Pasien diarahkan ke kasir untuk penyelesaian administrasi.",
                Timestamp = encounter.CompletedAt.Value
            });
        }
        else
        {
            timeline.Add(new PatientJourneyNoteResponse
            {
                Source = "Unit Terakhir",
                Note = "Pelayanan selesai. Tagihan diteruskan ke Kasir untuk validasi dan pembayaran.",
                Timestamp = invoice.CreateDateTime
            });
        }

        return timeline.OrderBy(x => x.Timestamp).ToList();
    }
}

public sealed class BillingInvoiceValidationException(string message) : Exception(message);

/// <summary>
/// RJE-VAL-010 — pelayanan klinis Rawat Jalan, dan sejak <c>BE-RWI-155</c> juga Rawat Inap, tidak
/// boleh dicatat lewat from-source karena ditagihkan otomatis oleh jembatan folio.
/// </summary>
public sealed class BillingManualClinicalSourceException()
    : Exception("Pelayanan Rawat Jalan dan Rawat Inap ditagihkan otomatis dari pelayanan klinis dan tidak dapat dicatat lewat jalur ini.")
{
    public const string Code = "RJE-VAL-010";
}

/// <summary>
/// Penolakan penyelesaian pemeriksaan invoice — kontrak <c>integrasi-billing</c> <c>1.1.0</c> API 3.9.
/// </summary>
public sealed class BillingInvoiceReviewException(string code, string message) : Exception(message)
{
    /// <summary><c>BIL-REV-001</c> — biaya kamar manual dan otomatis masih sama-sama aktif.</summary>
    public const string ManualAndAutomaticStillActive = "BIL-REV-001";

    public string Code { get; } = code;
}

public sealed class BillingInvoiceConflictException : Exception
{
    public BillingInvoiceConflictException(string message) : base(message) { }
    public BillingInvoiceConflictException(string message, Exception innerException) : base(message, innerException) { }
}

using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.AccountingIntegration.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Services;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;
using Xunit;
using C = QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Dtos.ServiceFeeReconciliationCodes;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// Fase 10 master plan (18 Des 2026), rekonsiliasi lintas modul (ACC-BE-01..05, REC-BE-04..11, 13, 14): konsol baca-saja jasa medis +
/// akuntansi. Tiap kode pengecualian dibuktikan dengan satu data cacat; data sehat dibuktikan tanpa pengecualian dan semua tie-out
/// cocok; laporan tidak menulis data.
/// </summary>
/// <remarks>
/// Build dan tes NOT RUN saat ditulis; SQLite dalam memori, FK mati. Yang TIDAK dibuktikan: performa pada ≥5.000 hasil jasa dan
/// terjemahan query pada PostgreSQL (butuh uji PostgreSQL), paritas satu-per-satu dengan <see cref="MedicalFeePaymentTraceReader"/>
/// (jalur/utang memakai fungsi yang sama dengan laporan FIN-02, bukan salinan), dan isi jurnal di sisi Accounting (tidak dibuka).
/// </remarks>
public class ServiceFeeReconciliationPhase10Tests : IDisposable
{
    private readonly TestDatabase _database;
    private readonly ApplicationDbContext _db;
    private readonly ServiceFeeReconciliationService _service;
    private readonly Guid _actor = Guid.NewGuid();
    private readonly Guid _roleId = Guid.NewGuid();
    private MstBankAccount? _bank;
    private int _seq;

    private static readonly DateOnly PeriodStart = new(2027, 1, 1);
    private static readonly DateOnly PeriodEnd = new(2027, 1, 31);
    private static readonly DateOnly ServiceDay = new(2027, 1, 15);

    public ServiceFeeReconciliationPhase10Tests()
    {
        _database = TestDatabase.Create();
        _db = _database.CreateContext();
        _service = new ServiceFeeReconciliationService(_db, new ServiceFeeReportService(_db), new MedicalFeeTaxGrossReader(_db));
    }

    public void Dispose()
    {
        _db.Dispose();
        _database.Dispose();
    }

    // ── Seed ──────────────────────────────────────────────────────────────────────────────

    private async Task<MdfFeePeriod> PeriodAsync(string code = "2027-01", DateOnly? end = null)
    {
        var existing = await _db.MdfFeePeriods.FirstOrDefaultAsync(p => p.PeriodCode == code);
        if (existing is not null) return existing;
        var period = new MdfFeePeriod { PeriodCode = code, PeriodStart = PeriodStart, PeriodEnd = end ?? PeriodEnd };
        _db.MdfFeePeriods.Add(period);
        await _db.SaveChangesAsync();
        return period;
    }

    private async Task<MdfSharingRule> AddRuleAsync(Guid? roleId = null, DateOnly? start = null, DateOnly? end = null)
    {
        var rule = new MdfSharingRule
        {
            AgreementId = Guid.NewGuid(),
            RoleId = roleId ?? _roleId,
            SharingPercentage = 50m,
            EffectiveStart = start ?? PeriodStart,
            EffectiveEnd = end
        };
        _db.MdfSharingRules.Add(rule);
        await _db.SaveChangesAsync();
        return rule;
    }

    private async Task<MdfServiceFee> AddFeeAsync(
        decimal final = 1_000_000m, string status = MdfServiceFeeStatuses.Approved, string? route = MdfPaymentRoutes.FinanceAp,
        string period = "2027-01", string payeeType = MdfPayeeTypes.Doctor, decimal? gross = null, decimal adjustment = 0m)
    {
        var p = await PeriodAsync(period);
        var fee = new MdfServiceFee
        {
            FeeNumber = $"SF-{++_seq:D6}-{Guid.NewGuid():N}"[..20],
            PeriodId = p.Id,
            PayeeType = payeeType,
            PayeeReferenceId = Guid.NewGuid(),
            Status = status,
            PaymentRoute = route,
            GrossAmount = gross ?? final - adjustment,
            AdjustmentAmount = adjustment,
            FinalAmount = final,
            CalculatedAt = DateTime.UtcNow
        };
        _db.MdfServiceFees.Add(fee);
        await _db.SaveChangesAsync();
        return fee;
    }

    private async Task<MdfServiceFeeDetail> AddDetailAsync(
        MdfServiceFee fee, decimal amount, MdfSharingRule? rule = null, Guid? ruleId = null, Guid? roleId = null,
        DateOnly? serviceDate = null, string? sourceDetailId = null, decimal? doctorGross = -1m, Guid? invoiceItemId = null)
    {
        var detail = new MdfServiceFeeDetail
        {
            ServiceFeeId = fee.Id,
            SourceDomain = MdfServiceSourceDomains.Procedure,
            SourceDetailId = sourceDetailId ?? Guid.NewGuid().ToString("N"),
            InvoiceItemId = invoiceItemId,
            RoleId = roleId ?? _roleId,
            BaseAmount = amount * 2,
            SharingPercentage = 50m,
            CalculatedAmount = amount,
            SharingRuleId = ruleId ?? (rule ?? await AddRuleAsync()).Id,
            ServiceDate = serviceDate ?? ServiceDay,
            DoctorServiceGrossAmount = doctorGross == -1m ? amount * 2 : doctorGross
        };
        _db.MdfServiceFeeDetails.Add(detail);
        await _db.SaveChangesAsync();
        return detail;
    }

    /// <summary>Hasil jasa dengan satu rincian sehat (jumlah rincian = nilai akhir).</summary>
    private async Task<MdfServiceFee> AddHealthyFeeAsync(decimal final = 1_000_000m, string? route = MdfPaymentRoutes.FinanceAp)
    {
        var fee = await AddFeeAsync(final, route: route);
        await AddDetailAsync(fee, final);
        return fee;
    }

    private async Task<FinMedicalServicePayable> AddPayableAsync(
        MdfServiceFee fee, decimal? original = null, decimal paid = 0m, decimal adjusted = 0m, decimal? outstanding = null,
        string? status = null, bool withRecognitionEvent = true, string eventStatus = FinAccountingEventDeliveryStatuses.Acknowledged)
    {
        var orig = original ?? fee.FinalAmount + adjusted;
        var outstandingAmount = outstanding ?? orig - paid - adjusted;
        var payable = new FinMedicalServicePayable
        {
            PayableNumber = $"UJM-{++_seq:D6}-{Guid.NewGuid():N}"[..20],
            PayeeType = FinMedicalServicePayeeTypes.Doctor,
            PayeeReferenceId = fee.PayeeReferenceId,
            SourceMedicalServiceFeeId = fee.Id,
            PeriodCode = "2027-01",
            OriginalAmount = orig,
            PaidAmount = paid,
            AdjustedAmount = adjusted,
            OutstandingAmount = outstandingAmount,
            Status = status ?? (outstandingAmount == 0m
                ? FinMedicalServicePayableStatuses.Paid
                : paid > 0m ? FinMedicalServicePayableStatuses.Partial : FinMedicalServicePayableStatuses.Outstanding),
            RecognizedAt = DateTimeOffset.UtcNow
        };
        _db.FinMedicalServicePayables.Add(payable);
        await _db.SaveChangesAsync();
        if (withRecognitionEvent)
            await AddEventAsync(FinAccountingEventTypeCodes.PengakuanHutangDokter, payable.PayableNumber, orig, PeriodEnd, eventStatus);
        return payable;
    }

    private async Task<FinPayment> AddPaymentAsync(
        FinMedicalServicePayable payable, decimal amount, bool withEvent = true, decimal deposit = 0m,
        string status = FinPaymentStatuses.Paid, string eventStatus = FinAccountingEventDeliveryStatuses.Acknowledged)
    {
        _bank ??= FinanceApSeed.AddBankAccount(_db);
        var payment = new FinPayment
        {
            PaymentNumber = $"PAY-{++_seq:D6}-{Guid.NewGuid():N}"[..20],
            PaymentType = FinPaymentTypes.MedicalService,
            PayeeReferenceId = payable.PayeeReferenceId,
            BankAccountId = _bank.Id,
            PaymentMethod = FinPaymentMethods.Transfer,
            TotalAmount = amount,
            AllocatedAmount = amount,
            DepositAppliedAmount = deposit,
            NetTransferAmount = amount - deposit,
            Status = status,
            RequestedBy = _actor,
            RequestedAt = DateTimeOffset.UtcNow,
            PaidAt = status == FinPaymentStatuses.Paid ? DateTimeOffset.UtcNow : null
        };
        payment.Allocations.Add(new FinPaymentAllocation
        {
            PayableType = FinPaymentAllocationPayableTypes.MedicalService,
            MedicalServicePayableId = payable.Id,
            Amount = amount,
            IsReversal = false
        });
        _db.FinPayments.Add(payment);
        await _db.SaveChangesAsync();
        if (withEvent && amount - deposit > 0m)
            await AddEventAsync(FinAccountingEventTypeCodes.PembayaranHutangDokter, payment.PaymentNumber, amount - deposit,
                DateOnly.FromDateTime(DateTime.UtcNow), eventStatus);
        return payment;
    }

    private async Task<FinAccountingEventOutbox> AddEventAsync(
        string typeCode, string sourceId, decimal amount, DateOnly date, string status, string version = "1", string? journal = null)
    {
        var ev = new FinAccountingEventOutbox
        {
            EventNumber = $"EVT-{++_seq:D6}-{Guid.NewGuid():N}"[..24],
            EventTypeCode = typeCode,
            SourceModule = FinAccountingEventSourceModules.Finance,
            SourceTransactionId = sourceId,
            SourceVersion = version,
            EventOccurredAt = DateTimeOffset.UtcNow,
            AccountingDate = date,
            Amount = amount,
            LegalEntityId = Guid.NewGuid(),
            CorrelationId = Guid.NewGuid(),
            CausationId = Guid.NewGuid(),
            PayloadJson = "{}",
            DeliveryStatus = status,
            AccountingJournalNumber = journal
        };
        _db.FinAccountingEventOutboxes.Add(ev);
        await _db.SaveChangesAsync();
        return ev;
    }

    private Task<ServiceFeeReconciliationResponse> RunAsync(Action<ServiceFeeReconciliationQuery>? change = null)
    {
        var query = new ServiceFeeReconciliationQuery();
        change?.Invoke(query);
        return _service.ReconcileAsync(query, CancellationToken.None);
    }

    private static IEnumerable<ServiceFeeReconciliationRow> Of(ServiceFeeReconciliationResponse r, string code) =>
        r.Rows.Where(x => x.Code == code);

    private static ServiceFeeReconciliationCheck Check(ServiceFeeReconciliationResponse r, string recId) =>
        r.Checks.Single(c => c.RecId == recId);

    // ── Data sehat ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Data_sehat_tanpa_pengecualian_dan_semua_tie_out_cocok()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        var payable = await AddPayableAsync(fee, paid: 400_000m);
        await AddPaymentAsync(payable, 400_000m);

        var r = await RunAsync();

        Assert.Empty(r.Rows);
        Assert.Equal(0, r.ExceptionCount);
        Assert.Equal(1, r.FeeCount);
        Assert.Equal(1, r.PayableCount);
        Assert.Equal(1, r.PaymentCount);
        Assert.All(r.TieOuts, t => Assert.True(t.Matches, $"{t.Key}: {t.Left} vs {t.Right}"));
        Assert.Equal(5, r.TieOuts.Count);
        Assert.All(r.Checks.Where(c => c.Status != ServiceFeeReconciliationStatuses.NotCovered),
            c => Assert.Equal(ServiceFeeReconciliationStatuses.Ok, c.Status));
        Assert.All(r.EventStatuses, e => Assert.Equal(FinAccountingEventDeliveryStatuses.Acknowledged, e.DeliveryStatus));
    }

    [Fact]
    public async Task Empat_belas_butir_REC_tampil_dan_REC_01_02_03_12_ditandai_tidak_dicakup()
    {
        var r = await RunAsync();

        Assert.Equal(14, r.Checks.Count);
        Assert.Equal(Enumerable.Range(1, 14).Select(i => $"REC-{i:D2}"), r.Checks.Select(c => c.RecId));
        foreach (var id in new[] { "REC-01", "REC-02", "REC-03", "REC-12" })
        {
            var c = Check(r, id);
            Assert.Equal(ServiceFeeReconciliationStatuses.NotCovered, c.Status);
            Assert.Empty(c.Codes);
            Assert.False(string.IsNullOrWhiteSpace(c.Note));
        }
        Assert.Empty(r.Rows);
    }

    [Fact]
    public async Task Tanpa_data_hasilnya_kosong_dan_tidak_menyatakan_pengecualian()
    {
        var r = await RunAsync();

        Assert.Equal(0, r.FeeCount);
        Assert.Equal(0, r.ExceptionCount);
        Assert.False(r.Truncated);
        Assert.NotEmpty(r.Notes);
    }

    // ── REC-04 .. REC-08 ──────────────────────────────────────────────────────────────────

    [Fact]
    public async Task REC04_rincian_jasa_dengan_kunci_sumber_dan_peran_sama_dilaporkan_ganda()
    {
        var fee = await AddFeeAsync(2_000_000m);
        var rule = await AddRuleAsync();
        await AddDetailAsync(fee, 1_000_000m, rule, sourceDetailId: "PROC-1");
        await AddDetailAsync(fee, 1_000_000m, rule, sourceDetailId: "PROC-1");

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.UnitDuplication));
        Assert.Equal("REC-04", row.RecId);
        Assert.Equal(fee.FeeNumber, row.FeeNumber);
        Assert.Equal(ServiceFeeReconciliationStatuses.Exception, Check(r, "REC-04").Status);
    }

    [Fact]
    public async Task REC04_rincian_berbeda_sumber_atau_peran_bukan_duplikasi()
    {
        var fee = await AddFeeAsync(3_000_000m);
        var rule = await AddRuleAsync();
        var otherRole = Guid.NewGuid();
        var otherRule = await AddRuleAsync(otherRole);
        await AddDetailAsync(fee, 1_000_000m, rule, sourceDetailId: "PROC-1");
        await AddDetailAsync(fee, 1_000_000m, rule, sourceDetailId: "PROC-2");
        await AddDetailAsync(fee, 1_000_000m, otherRule, roleId: otherRole, sourceDetailId: "PROC-1");

        var r = await RunAsync();

        Assert.Empty(Of(r, C.UnitDuplication));
    }

    [Fact]
    public async Task REC05_nilai_akhir_berbeda_dari_rincian_ditambah_koreksi_disetujui()
    {
        var fee = await AddFeeAsync(900_000m, gross: 1_000_000m);
        await AddDetailAsync(fee, 1_000_000m);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.MedicalFeeTotalMismatch));
        Assert.Equal(1_000_000m, row.Expected);
        Assert.Equal(900_000m, row.Actual);
        Assert.Equal(ServiceFeeReconciliationOwners.MedicalFee, row.OwnerModule);
    }

    [Fact]
    public async Task REC05_koreksi_disetujui_dihitung_dan_koreksi_pending_diabaikan()
    {
        var fee = await AddFeeAsync(800_000m, gross: 1_000_000m, adjustment: -200_000m);
        await AddDetailAsync(fee, 1_000_000m);
        _db.MdfServiceFeeAdjustments.AddRange(
            new MdfServiceFeeAdjustment
            {
                AdjustmentNumber = "ADJ-1", ServiceFeeId = fee.Id, Direction = MdfAdjustmentDirections.Deduction, Amount = 200_000m,
                Reason = "uji", Status = MdfAdjustmentStatuses.Approved
            },
            new MdfServiceFeeAdjustment
            {
                AdjustmentNumber = "ADJ-2", ServiceFeeId = fee.Id, Direction = MdfAdjustmentDirections.Addition, Amount = 999_000m,
                Reason = "uji", Status = MdfAdjustmentStatuses.Pending
            });
        await _db.SaveChangesAsync();

        var r = await RunAsync();

        Assert.Empty(Of(r, C.MedicalFeeTotalMismatch));
    }

    [Fact]
    public async Task REC06_aturan_tidak_ditemukan_peran_beda_atau_tanggal_di_luar_masa_berlaku()
    {
        var feeMissing = await AddFeeAsync(100_000m);
        await AddDetailAsync(feeMissing, 100_000m, ruleId: Guid.NewGuid());

        var feeRole = await AddFeeAsync(100_000m);
        await AddDetailAsync(feeRole, 100_000m, await AddRuleAsync(Guid.NewGuid()));

        var feeDate = await AddFeeAsync(100_000m);
        await AddDetailAsync(feeDate, 100_000m, await AddRuleAsync(end: new DateOnly(2027, 1, 10)));

        var feeOk = await AddFeeAsync(100_000m);
        await AddDetailAsync(feeOk, 100_000m, await AddRuleAsync(end: new DateOnly(2027, 1, 15)));

        var r = await RunAsync();

        var numbers = Of(r, C.SharingRuleUnresolved).Select(x => x.FeeNumber).ToHashSet();
        Assert.Equal(3, numbers.Count);
        Assert.Contains(feeMissing.FeeNumber, numbers);
        Assert.Contains(feeRole.FeeNumber, numbers);
        Assert.Contains(feeDate.FeeNumber, numbers);
        Assert.DoesNotContain(feeOk.FeeNumber, numbers);
    }

    [Fact]
    public async Task REC06_satu_baris_per_hasil_jasa_walau_banyak_rincian_cacat()
    {
        var fee = await AddFeeAsync(200_000m);
        await AddDetailAsync(fee, 100_000m, ruleId: Guid.NewGuid());
        await AddDetailAsync(fee, 100_000m, ruleId: Guid.NewGuid());

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.SharingRuleUnresolved));
        Assert.Equal(2m, row.Actual);
    }

    [Fact]
    public async Task REC07_jalur_Payroll_dengan_utang_AP_dilaporkan_tidak_sesuai()
    {
        var fee = await AddHealthyFeeAsync(500_000m, MdfPaymentRoutes.Payroll);
        await AddPayableAsync(fee);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.PaymentRouteMismatch));
        Assert.Equal("REC-07", row.RecId);
        Assert.Equal(ServiceFeeReconciliationOwners.MedicalFee, row.OwnerModule);
    }

    [Fact]
    public async Task REC07_klaim_Payroll_dan_utang_AP_sekaligus_dilaporkan_konflik()
    {
        var fee = await AddHealthyFeeAsync(500_000m);
        await AddPayableAsync(fee);
        await AddClaimAsync(fee.Id, 500_000m);

        var r = await RunAsync();

        Assert.Single(Of(r, C.PaymentRouteConflict));
    }

    [Fact]
    public async Task REC07_hasil_jasa_disetujui_tanpa_jalur_dilaporkan_WARNING()
    {
        var fee = await AddFeeAsync(500_000m, route: null);
        await AddDetailAsync(fee, 500_000m);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.FeeNotRouted));
        Assert.Equal(ServiceFeeExceptionSeverities.Warning, row.Severity);
    }

    private async Task AddClaimAsync(Guid feeId, decimal amount, string status = "Approved")
    {
        _db.PrlPayrollVariableInputs.Add(new PrlPayrollVariableInput
        {
            PayrollRunEmployeeId = Guid.NewGuid(),
            PayrollComponentId = Guid.NewGuid(),
            InputNumber = $"IN-{++_seq:D6}",
            InputStatus = status,
            Amount = amount,
            SourceType = PayrollVariableInputSources.MedicalServiceFee,
            SourceId = feeId
        });
        await _db.SaveChangesAsync();
    }

    [Fact]
    public async Task REC08_klaim_Payroll_berbeda_dari_nilai_akhir_dilaporkan_dengan_nilai_harapan()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m, MdfPaymentRoutes.Payroll);
        await AddClaimAsync(fee.Id, 900_000m);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.PayrollClaimMismatch));
        Assert.Equal(1_000_000m, row.Expected);
        Assert.Equal(900_000m, row.Actual);
        Assert.Equal(ServiceFeeReconciliationOwners.Payroll, row.OwnerModule);
    }

    [Fact]
    public async Task REC08_klaim_sama_dengan_nilai_akhir_dan_klaim_dibatalkan_tidak_dilaporkan()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m, MdfPaymentRoutes.Payroll);
        await AddClaimAsync(fee.Id, 1_000_000m);
        var cancelled = await AddHealthyFeeAsync(700_000m, MdfPaymentRoutes.Payroll);
        await AddClaimAsync(cancelled.Id, 1m, status: "Cancelled");

        var r = await RunAsync();

        Assert.Empty(Of(r, C.PayrollClaimMismatch));
    }

    // ── REC-09 .. REC-11 ──────────────────────────────────────────────────────────────────

    [Fact]
    public async Task REC09_utang_AP_berbeda_dari_nilai_akhir_hasil_jasa()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        await AddPayableAsync(fee, original: 1_200_000m);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.ApPayableMismatch));
        Assert.Equal("REC-09", row.RecId);
        Assert.Equal(1_000_000m, row.Expected);
        Assert.Equal(1_200_000m, row.Actual);
    }

    [Fact]
    public async Task REC10_nilai_awal_utang_tidak_sama_dengan_sisa_ditambah_dibayar_ditambah_disesuaikan()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        await AddPayableAsync(fee, outstanding: 900_000m, status: FinMedicalServicePayableStatuses.Outstanding);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.ApBalanceMismatch));
        Assert.Equal(1_000_000m, row.Expected);
        Assert.Equal(900_000m, row.Actual);
        Assert.Equal(ServiceFeeReconciliationOwners.FinanceAp, row.OwnerModule);
    }

    [Fact]
    public async Task REC11_status_utang_tidak_sesuai_jumlahnya()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        await AddPayableAsync(fee, status: FinMedicalServicePayableStatuses.Paid);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.PaymentStatusMismatch));
        Assert.Contains("Outstanding", row.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task REC11_jumlah_terbayar_utang_berbeda_dari_alokasi_pembayaran_Paid()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        // Utang mencatat terbayar 300rb, tetapi alokasi pembayaran berstatus Paid hanya 200rb.
        var payable = await AddPayableAsync(fee, paid: 300_000m);
        await AddPaymentAsync(payable, 200_000m);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.PaymentStatusMismatch));
        Assert.Equal(200_000m, row.Expected);
        Assert.Equal(300_000m, row.Actual);
        Assert.False(Assert.Single(r.TieOuts, t => t.Key == "PAYABLE_PAID_VS_ALLOCATIONS").Matches);
    }

    [Fact]
    public async Task REC11_pembayaran_belum_Paid_tidak_dihitung_sebagai_alokasi()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        var payable = await AddPayableAsync(fee);
        await AddPaymentAsync(payable, 300_000m, status: FinPaymentStatuses.Submitted);

        var r = await RunAsync();

        Assert.Empty(Of(r, C.PaymentStatusMismatch));
        Assert.Equal(0, r.PaymentCount);
    }

    // ── REC-13: kejadian akuntansi ────────────────────────────────────────────────────────

    [Fact]
    public async Task REC13_kejadian_pengakuan_tidak_ditemukan_dilaporkan_MISSING()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        await AddPayableAsync(fee, withRecognitionEvent: false);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.AccountingEventMissing));
        Assert.Equal("REC-13", row.RecId);
        Assert.Equal(ServiceFeeReconciliationOwners.AccountingIntegration, row.OwnerModule);
        Assert.Equal(1_000_000m, row.Expected);
        Assert.Contains(r.EventStatuses, e => e.EventTypeCode == FinAccountingEventTypeCodes.PengakuanHutangDokter
            && e.DeliveryStatus == "MISSING" && e.Count == 1);
        Assert.False(Assert.Single(r.TieOuts, t => t.Key == "PAYABLE_VS_RECOGNITION_EVENTS").Matches);
    }

    [Theory]
    [InlineData(FinAccountingEventDeliveryStatuses.Pending)]
    [InlineData(FinAccountingEventDeliveryStatuses.HeldForFinalization)]
    [InlineData(FinAccountingEventDeliveryStatuses.Sent)]
    public async Task REC13_kejadian_belum_dikonfirmasi_dilaporkan_PENDING_WARNING(string status)
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        await AddPayableAsync(fee, eventStatus: status);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.AccountingEventPending));
        Assert.Equal(ServiceFeeExceptionSeverities.Warning, row.Severity);
        Assert.Equal(status, row.EventDeliveryStatus);
        Assert.NotNull(row.EventNumber);
        Assert.NotNull(row.PayableNumber);
    }

    [Theory]
    [InlineData(FinAccountingEventDeliveryStatuses.Held)]
    [InlineData(FinAccountingEventDeliveryStatuses.Failed)]
    public async Task REC13_kejadian_tertahan_atau_gagal_dilaporkan_ERROR(string status)
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        await AddPayableAsync(fee, eventStatus: status);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.AccountingEventFailed));
        Assert.Equal(ServiceFeeExceptionSeverities.Error, row.Severity);
    }

    [Fact]
    public async Task REC13_nilai_kejadian_berbeda_dari_nilai_utang()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        var payable = await AddPayableAsync(fee, withRecognitionEvent: false);
        await AddEventAsync(FinAccountingEventTypeCodes.PengakuanHutangDokter, payable.PayableNumber, 900_000m, PeriodEnd,
            FinAccountingEventDeliveryStatuses.Acknowledged);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.AccountingEventAmountMismatch));
        Assert.Equal(1_000_000m, row.Expected);
        Assert.Equal(900_000m, row.Actual);
    }

    [Fact]
    public async Task REC13_tanggal_akuntansi_pengakuan_harus_akhir_periode_jasa()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        var payable = await AddPayableAsync(fee, withRecognitionEvent: false);
        await AddEventAsync(FinAccountingEventTypeCodes.PengakuanHutangDokter, payable.PayableNumber, 1_000_000m,
            new DateOnly(2027, 2, 5), FinAccountingEventDeliveryStatuses.Acknowledged);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.AccountingEventDateMismatch));
        Assert.Equal(ServiceFeeExceptionSeverities.Warning, row.Severity);
    }

    [Fact]
    public async Task REC13_dua_kejadian_untuk_fakta_yang_sama_dilaporkan_ganda()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        var payable = await AddPayableAsync(fee);
        await AddEventAsync(FinAccountingEventTypeCodes.PengakuanHutangDokter, payable.PayableNumber, 1_000_000m, PeriodEnd,
            FinAccountingEventDeliveryStatuses.Acknowledged, version: "2");

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.AccountingEventDuplicate));
        Assert.Equal(2m, row.Actual);
    }

    [Fact]
    public async Task REC13_nomor_jurnal_yang_sama_pada_dua_kejadian_dilaporkan_jurnal_ganda()
    {
        var feeA = await AddHealthyFeeAsync(1_000_000m);
        var feeB = await AddHealthyFeeAsync(500_000m);
        var a = await AddPayableAsync(feeA, withRecognitionEvent: false);
        var b = await AddPayableAsync(feeB, withRecognitionEvent: false);
        await AddEventAsync(FinAccountingEventTypeCodes.PengakuanHutangDokter, a.PayableNumber, 1_000_000m, PeriodEnd,
            FinAccountingEventDeliveryStatuses.Acknowledged, journal: "JRN-1");
        await AddEventAsync(FinAccountingEventTypeCodes.PengakuanHutangDokter, b.PayableNumber, 500_000m, PeriodEnd,
            FinAccountingEventDeliveryStatuses.Acknowledged, journal: "JRN-1");

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.AccountingEventDuplicate));
        Assert.Equal(2m, row.Actual);
        Assert.Null(row.ServiceFeeId);
    }

    [Fact]
    public async Task REC13_kejadian_pembayaran_hilang_atau_nilainya_beda_dilaporkan()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        var payable = await AddPayableAsync(fee, paid: 600_000m);
        await AddPaymentAsync(payable, 400_000m, withEvent: false);
        var second = await AddPaymentAsync(payable, 200_000m, withEvent: false);
        await AddEventAsync(FinAccountingEventTypeCodes.PembayaranHutangDokter, second.PaymentNumber, 150_000m, ServiceDay,
            FinAccountingEventDeliveryStatuses.Acknowledged);

        var r = await RunAsync();

        Assert.Single(Of(r, C.AccountingEventMissing));
        var mismatch = Assert.Single(Of(r, C.AccountingEventAmountMismatch));
        Assert.Equal(200_000m, mismatch.Expected);
        Assert.Equal(150_000m, mismatch.Actual);
        Assert.Equal(second.PaymentNumber, mismatch.PaymentNumber);
    }

    [Fact]
    public async Task REC13_pembayaran_dengan_deposit_menuntut_nilai_total_dikurangi_deposit_dan_nol_tidak_menuntut_kejadian()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        var payable = await AddPayableAsync(fee, paid: 1_000_000m);
        await AddPaymentAsync(payable, 700_000m, deposit: 700_000m);
        await AddPaymentAsync(payable, 300_000m, deposit: 100_000m);

        var r = await RunAsync();

        Assert.Empty(Of(r, C.AccountingEventMissing));
        Assert.Empty(Of(r, C.AccountingEventAmountMismatch));
        Assert.All(r.TieOuts, t => Assert.True(t.Matches, t.Key));
    }

    [Fact]
    public async Task REC13_penyesuaian_utang_disetujui_tanpa_kejadian_hanya_dilaporkan_NOT_EMITTED()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        var payable = await AddPayableAsync(fee);
        _db.FinPayableAdjustments.Add(new FinPayableAdjustment
        {
            AdjustmentNumber = "ADJ-AP-1",
            PayableType = FinPayableAdjustmentPayableTypes.MedicalService,
            MedicalServicePayableId = payable.Id,
            Direction = FinPayableAdjustmentDirections.Debit,
            Amount = 50_000m,
            Reason = "uji",
            Status = FinPayableAdjustmentStatuses.Approved,
            RequestedBy = _actor,
            RequestedAt = DateTimeOffset.UtcNow
        });
        await _db.SaveChangesAsync();
        var eventsBefore = await _db.FinAccountingEventOutboxes.CountAsync();

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.AccountingEventNotEmitted));
        Assert.Equal(ServiceFeeExceptionSeverities.Warning, row.Severity);
        Assert.Equal(50_000m, row.Actual);
        Assert.Equal(eventsBefore, await _db.FinAccountingEventOutboxes.CountAsync()); // hanya dilaporkan, tidak ada kejadian baru
    }

    [Fact]
    public async Task REC13_penyesuaian_utang_yang_belum_disetujui_tidak_dilaporkan()
    {
        var fee = await AddHealthyFeeAsync(1_000_000m);
        var payable = await AddPayableAsync(fee);
        _db.FinPayableAdjustments.Add(new FinPayableAdjustment
        {
            AdjustmentNumber = "ADJ-AP-2",
            PayableType = FinPayableAdjustmentPayableTypes.MedicalService,
            MedicalServicePayableId = payable.Id,
            Direction = FinPayableAdjustmentDirections.Debit,
            Amount = 50_000m,
            Reason = "uji",
            Status = FinPayableAdjustmentStatuses.Requested,
            RequestedBy = _actor,
            RequestedAt = DateTimeOffset.UtcNow
        });
        await _db.SaveChangesAsync();

        var r = await RunAsync();

        Assert.Empty(Of(r, C.AccountingEventNotEmitted));
    }

    // ── REC-14 ────────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task REC14_bruto_pajak_dokter_belum_diisi_dilaporkan_untuk_hasil_jasa_disetujui()
    {
        var fee = await AddFeeAsync(1_000_000m);
        await AddDetailAsync(fee, 1_000_000m, doctorGross: null);
        var draft = await AddFeeAsync(500_000m, status: MdfServiceFeeStatuses.Calculated);
        await AddDetailAsync(draft, 500_000m, doctorGross: null);
        var employee = await AddFeeAsync(300_000m, payeeType: MdfPayeeTypes.Workforce);
        await AddDetailAsync(employee, 300_000m, doctorGross: null);

        var r = await RunAsync();

        var row = Assert.Single(Of(r, C.TaxGrossMissing));
        Assert.Equal(fee.FeeNumber, row.FeeNumber);
        Assert.Equal(ServiceFeeReconciliationOwners.TaxPayroll, row.OwnerModule);
        Assert.Equal(1m, row.Actual);
    }

    // ── Penyaringan, batas, dan validasi ──────────────────────────────────────────────────

    private async Task SeedMixedAsync()
    {
        var a = await AddHealthyFeeAsync(1_000_000m);
        await AddPayableAsync(a, withRecognitionEvent: false); // REC-13 MISSING (AP)
        var b = await AddFeeAsync(900_000m, gross: 1_000_000m); // REC-05 (Medical Fee)
        await AddDetailAsync(b, 1_000_000m);
        var c = await AddHealthyFeeAsync(100_000m);
        await AddPayableAsync(c, original: 150_000m); // REC-09 (AP)
    }

    [Fact]
    public async Task Filter_kode_membatasi_baris_tetapi_hitungan_butir_tetap_dari_seluruh_pengecualian()
    {
        await SeedMixedAsync();

        var all = await RunAsync();
        var filtered = await RunAsync(q => q.Code = C.MedicalFeeTotalMismatch.ToLowerInvariant());

        Assert.All(filtered.Rows, x => Assert.Equal(C.MedicalFeeTotalMismatch, x.Code));
        Assert.Single(filtered.Rows);
        Assert.Equal(all.ExceptionCount, filtered.ExceptionCount);
        Assert.Equal(Check(all, "REC-13").ExceptionCount, Check(filtered, "REC-13").ExceptionCount);
    }

    [Fact]
    public async Task Filter_pemilik_hanya_memuat_baris_pemilik_itu()
    {
        await SeedMixedAsync();

        var r = await RunAsync(q => q.Owner = "finance_ap");

        Assert.NotEmpty(r.Rows);
        Assert.All(r.Rows, x => Assert.Equal(ServiceFeeReconciliationOwners.FinanceAp, x.OwnerModule));
    }

    [Fact]
    public async Task Filter_periode_hanya_memeriksa_hasil_jasa_periode_itu()
    {
        var jan = await AddFeeAsync(900_000m, gross: 1_000_000m);
        await AddDetailAsync(jan, 1_000_000m);
        var feb = await AddFeeAsync(900_000m, gross: 1_000_000m, period: "2027-02");
        await AddDetailAsync(feb, 1_000_000m);

        var r = await RunAsync(q => q.PeriodCode = "2027-02");

        Assert.Equal(1, r.FeeCount);
        Assert.Equal("2027-02", r.PeriodCode);
        Assert.Equal(feb.FeeNumber, Assert.Single(r.Rows).FeeNumber);
    }

    [Fact]
    public async Task Baris_dibatasi_MaxRows_sedangkan_jumlah_pengecualian_tetap_penuh_dan_ERROR_didahulukan()
    {
        var warn = await AddFeeAsync(100_000m, route: null); // FEE_NOT_ROUTED WARNING
        await AddDetailAsync(warn, 100_000m);
        for (var i = 0; i < 3; i++)
        {
            var bad = await AddFeeAsync(90_000m, gross: 100_000m); // REC-05 ERROR
            await AddDetailAsync(bad, 100_000m);
        }

        var r = await RunAsync(q => q.MaxRows = 2);

        Assert.Equal(2, r.Rows.Count);
        Assert.Equal(4, r.ExceptionCount);
        Assert.All(r.Rows, x => Assert.Equal(ServiceFeeExceptionSeverities.Error, x.Severity));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(ServiceFeeReconciliationLimits.MaxAllowedRows + 1)]
    public async Task MaxRows_di_luar_batas_ditolak_400(int maxRows)
    {
        await Assert.ThrowsAsync<ServiceFeeReportBadRequestException>(() => RunAsync(q => q.MaxRows = maxRows));
    }

    [Fact]
    public async Task Kode_tidak_dikenal_ditolak_400()
    {
        await Assert.ThrowsAsync<ServiceFeeReportBadRequestException>(() => RunAsync(q => q.Code = "TIDAK_ADA"));
    }

    [Fact]
    public void Setiap_kode_pengecualian_yang_dideklarasikan_terdaftar_di_katalog()
    {
        var declared = typeof(ServiceFeeReconciliationCodes).GetFields()
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!)
            .ToHashSet();

        Assert.Equal(declared.OrderBy(x => x), ServiceFeeReconciliationService.KnownCodes.OrderBy(x => x));
    }

    // ── Baca-saja ─────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Rekonsiliasi_tidak_menulis_atau_mengubah_data_apa_pun()
    {
        await SeedMixedAsync();
        var snapshotBefore = await Snapshot();

        await RunAsync();
        await RunAsync(q => q.Owner = ServiceFeeReconciliationOwners.AccountingIntegration);

        Assert.False(_db.ChangeTracker.HasChanges());
        Assert.Equal(snapshotBefore, await Snapshot());
    }

    private async Task<string> Snapshot()
    {
        var counts = new[]
        {
            await _db.MdfServiceFees.CountAsync(),
            await _db.MdfServiceFeeDetails.CountAsync(),
            await _db.FinMedicalServicePayables.CountAsync(),
            await _db.FinPayments.CountAsync(),
            await _db.FinAccountingEventOutboxes.CountAsync(),
            await _db.PrlPayrollVariableInputs.CountAsync()
        };
        var events = (await _db.FinAccountingEventOutboxes.AsNoTracking().OrderBy(e => e.EventNumber).ToListAsync())
            .Select(e => e.EventNumber + e.DeliveryStatus + e.AttemptCount + e.RowVersion).ToList();
        var payables = (await _db.FinMedicalServicePayables.AsNoTracking().OrderBy(p => p.PayableNumber).ToListAsync())
            .Select(p => p.PayableNumber + p.Status + p.OutstandingAmount + p.RowVersion).ToList();
        return string.Join(",", counts) + "|" + string.Join(";", events) + "|" + string.Join(";", payables);
    }

    [Fact]
    public async Task Respons_tidak_memuat_identitas_penerima_atau_pasien()
    {
        await SeedMixedAsync();

        var r = await RunAsync();

        var props = typeof(ServiceFeeReconciliationRow).GetProperties().Select(p => p.Name).ToList();
        Assert.DoesNotContain(props, n => n.Contains("PayeeReferenceId") || n.Contains("PayeeName")
            || n.Contains("Patient") || n.Contains("Doctor"));
        Assert.NotEmpty(r.Rows);
    }
}

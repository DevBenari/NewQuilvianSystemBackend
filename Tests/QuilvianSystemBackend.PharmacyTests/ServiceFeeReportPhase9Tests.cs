using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Dtos;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.ServiceFeeReports.Services;
using QuilvianSystemBackend.Areas.HealthServices.BillingManagement.Billing.Models;
using QuilvianSystemBackend.Areas.HealthServices.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.PatientManagement.MasterData.Models;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Enums;
using QuilvianSystemBackend.Areas.HealthServices.RegistrationManagement.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;
using Xunit;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// Fase 9 master plan (18 Des 2026), laporan FIN-02 (F02-BE-01..08): cakupan basis tanggal, grain tanpa penggandaan, tiga kategori
/// (Pendapatan, Jasa Dokter, Belum Dialokasikan; DEC-08), penerimaan bersih, masking, dan pengecualian.
/// </summary>
/// <remarks>
/// Build dan tes NOT RUN saat ditulis; SQLite dalam memori, FK mati. Yang TIDAK dibuktikan di sini: pencarian nomor invoice (ILIKE
/// khusus PostgreSQL), perbandingan DateTimeOffset pada SQLite (dapat tidak didukung provider ini — bila gagal, gejalanya error
/// terjemahan query, bukan hasil salah), dan performa pada data besar (butuh PostgreSQL).
/// </remarks>
public class ServiceFeeReportPhase9Tests : IDisposable
{
    private readonly TestDatabase _database;
    private readonly ApplicationDbContext _db;
    private readonly ServiceFeeReportService _service;

    private readonly Guid _unitA = Guid.NewGuid();
    private readonly Guid _unitB = Guid.NewGuid();
    private readonly Guid _patientId = Guid.NewGuid();
    private MdfFeePeriod? _period;

    private static readonly DateOnly Day = new(2027, 1, 15);
    private static readonly ServiceFeeReportQuery January = new()
    {
        StartDate = new DateOnly(2027, 1, 1),
        EndDate = new DateOnly(2027, 1, 31),
        PageSize = 100
    };

    public ServiceFeeReportPhase9Tests()
    {
        _database = TestDatabase.Create();
        _db = _database.CreateContext();
        _service = new ServiceFeeReportService(_db);
        _db.MstServiceUnits.AddRange(
            new MstServiceUnit { Id = _unitA, ServiceUnitCode = "LAB", ServiceUnitName = "Laboratorium" },
            new MstServiceUnit { Id = _unitB, ServiceUnitCode = "RAD", ServiceUnitName = "Radiologi" });
        _db.MstPatients.Add(new MstPatient { Id = _patientId, MedicalRecordNumber = "RM-0001", FullName = "Budi Santoso" });
        _db.SaveChanges();
    }

    public void Dispose()
    {
        _db.Dispose();
        _database.Dispose();
    }

    private static ServiceFeeReportQuery Query(Action<ServiceFeeReportQuery>? change = null)
    {
        var q = new ServiceFeeReportQuery
        {
            StartDate = January.StartDate, EndDate = January.EndDate, PageSize = 100
        };
        change?.Invoke(q);
        return q;
    }

    // ── Seed ──────────────────────────────────────────────────────────────────────────────

    private async Task<(BilInvoice Invoice, RegPatientEncounter Encounter)> AddInvoiceAsync(
        Guid? unitId, DateOnly? businessDate = null, string status = BillingInvoiceStatuses.Final, decimal patientAmount = 0m)
    {
        var date = businessDate ?? Day;
        var encounter = new RegPatientEncounter
        {
            EncounterNumber = "ENC-" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
            PatientId = _patientId,
            ServiceUnitId = unitId ?? Guid.NewGuid(),
            EncounterStatus = EncounterStatus.Billing,
            EncounterDate = date.ToDateTime(TimeOnly.MinValue)
        };
        if (unitId != null) _db.RegPatientEncounters.Add(encounter);

        var invoice = new BilInvoice
        {
            InvoiceNumber = "INV-" + Guid.NewGuid().ToString("N")[..8].ToUpper(),
            EncounterId = unitId != null ? encounter.Id : Guid.NewGuid(),
            ServiceType = "OUTPATIENT",
            Status = status,
            CurrentCalculationVersion = 1,
            InvoiceDate = new DateTimeOffset(date.ToDateTime(new TimeOnly(5, 0)), TimeSpan.Zero),
            InvoiceBusinessDate = date.ToDateTime(TimeOnly.MinValue),
            VisitDate = date.ToDateTime(TimeOnly.MinValue)
        };
        _db.BilInvoices.Add(invoice);
        _db.BilCalculationVersions.Add(new BilCalculationVersion
        {
            InvoiceId = invoice.Id, VersionNo = 1, PatientAmount = patientAmount, CalculatedAt = DateTimeOffset.UtcNow,
            Reason = "uji", BreakdownSnapshot = "{}"
        });
        await _db.SaveChangesAsync();
        return (invoice, encounter);
    }

    private async Task<BilInvoiceItem> AddItemAsync(
        BilInvoice invoice, decimal unitPrice, decimal quantity = 1m, bool feeBearing = false, decimal? doctorService = null,
        DateOnly? occurred = null)
    {
        var item = new BilInvoiceItem
        {
            InvoiceId = invoice.Id,
            SourceDomain = "PROCEDURE",
            SourceDetailId = Guid.NewGuid().ToString("N"),
            SourceContractVersion = "1.0.0",
            SourceStatus = "COMPLETED",
            SourceOccurredAt = new DateTimeOffset((occurred ?? Day).ToDateTime(new TimeOnly(4, 0)), TimeSpan.Zero),
            CategoryId = Guid.NewGuid(),
            DescriptionSnapshot = "Tindakan uji",
            Quantity = quantity,
            UnitPrice = unitPrice,
            IsFeeBearing = feeBearing,
            DoctorServiceAmount = doctorService,
            SourcePayloadHash = Guid.NewGuid().ToString("N"),
            Status = BillingInvoiceItemStatuses.Active
        };
        _db.BilInvoiceItems.Add(item);
        await _db.SaveChangesAsync();
        return item;
    }

    private async Task<MdfFeePeriod> PeriodAsync()
    {
        if (_period != null) return _period;
        _period = new MdfFeePeriod { PeriodCode = "2027-01", PeriodStart = new DateOnly(2027, 1, 1), PeriodEnd = new DateOnly(2027, 1, 31) };
        _db.MdfFeePeriods.Add(_period);
        await _db.SaveChangesAsync();
        return _period;
    }

    private async Task<MdfServiceFee> AddFeeAsync(
        string status = MdfServiceFeeStatuses.Approved, string? route = MdfPaymentRoutes.FinanceAp, decimal finalAmount = 0m)
    {
        var period = await PeriodAsync();
        var fee = new MdfServiceFee
        {
            FeeNumber = $"SF-{Guid.NewGuid():N}"[..20],
            PeriodId = period.Id,
            PayeeType = MdfPayeeTypes.Doctor,
            PayeeReferenceId = Guid.NewGuid(),
            Status = status,
            PaymentRoute = route,
            GrossAmount = finalAmount,
            FinalAmount = finalAmount,
            CalculatedAt = DateTime.UtcNow
        };
        _db.MdfServiceFees.Add(fee);
        await _db.SaveChangesAsync();
        return fee;
    }

    private async Task<MdfServiceFeeDetail> AddDetailAsync(MdfServiceFee fee, Guid? invoiceItemId, decimal amount)
    {
        var detail = new MdfServiceFeeDetail
        {
            ServiceFeeId = fee.Id,
            SourceDomain = MdfServiceSourceDomains.Procedure,
            SourceDetailId = Guid.NewGuid().ToString("N"),
            InvoiceItemId = invoiceItemId,
            RoleId = Guid.NewGuid(),
            BaseAmount = amount * 2,
            SharingPercentage = 50m,
            CalculatedAmount = amount,
            SharingRuleId = Guid.NewGuid(),
            ServiceDate = Day
        };
        _db.MdfServiceFeeDetails.Add(detail);
        await _db.SaveChangesAsync();
        return detail;
    }

    // ── Rekap Unit ────────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Rekap_menghitung_tiga_kategori_per_unit_dan_invoice_distinct_tidak_berlipat()
    {
        var (invA, _) = await AddInvoiceAsync(_unitA);
        var a1 = await AddItemAsync(invA, 1_000_000m, feeBearing: true, doctorService: 400_000m);
        await AddItemAsync(invA, 500_000m);
        var (invB, _) = await AddInvoiceAsync(_unitB);
        await AddItemAsync(invB, 200_000m);

        var feeApproved = await AddFeeAsync(MdfServiceFeeStatuses.Approved, finalAmount: 300_000m);
        await AddDetailAsync(feeApproved, a1.Id, 300_000m);
        var feePending = await AddFeeAsync(MdfServiceFeeStatuses.Calculated, finalAmount: 50_000m);
        await AddDetailAsync(feePending, a1.Id, 50_000m);

        var result = await _service.GetUnitSummaryAsync(Query(), CancellationToken.None);

        var lab = Assert.Single(result.Rows, r => r.ServiceUnitId == _unitA);
        Assert.Equal("Laboratorium", lab.ServiceUnitName);
        Assert.Equal(2, lab.ItemCount);
        Assert.Equal(1, lab.InvoiceCount);
        Assert.Equal(1_500_000m, lab.GrossAmount);
        Assert.Equal(1_500_000m, lab.RevenueAmount);
        Assert.Equal(300_000m, lab.FeeApprovedAmount);
        Assert.Equal(50_000m, lab.FeePendingAmount);
        Assert.Equal(1_150_000m, lab.UnallocatedAmount);
        Assert.Equal(ServiceFeeDataStatuses.Complete, lab.DataStatus);

        Assert.Equal(2, result.Totals.InvoiceCount);
        Assert.Equal(3, result.Totals.ItemCount);
        Assert.Equal(1_700_000m, result.Totals.GrossAmount);
        Assert.Equal(1_700_000m - 350_000m, result.Totals.UnallocatedAmount);
    }

    [Fact]
    public async Task Rekap_satu_baris_dengan_dua_penerima_jasa_tidak_menggandakan_pendapatan()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA);
        var item = await AddItemAsync(inv, 1_000_000m, feeBearing: true, doctorService: 600_000m);
        await AddDetailAsync(await AddFeeAsync(finalAmount: 200_000m), item.Id, 200_000m);
        await AddDetailAsync(await AddFeeAsync(finalAmount: 100_000m), item.Id, 100_000m);

        var result = await _service.GetUnitSummaryAsync(Query(), CancellationToken.None);

        var row = Assert.Single(result.Rows);
        Assert.Equal(1_000_000m, row.GrossAmount);
        Assert.Equal(300_000m, row.FeeApprovedAmount);
        Assert.Equal(700_000m, row.UnallocatedAmount);
        Assert.Equal(1, row.ItemCount);
        Assert.Equal(1, result.Totals.InvoiceCount);
    }

    [Fact]
    public async Task Rekap_diskon_baris_mengurangi_net_dan_diskon_invoice_dilaporkan_terpisah()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA);
        var item = await AddItemAsync(inv, 1_000_000m);
        _db.BilDiscountApplications.Add(new BilDiscountApplication
        {
            InvoiceId = inv.Id, InvoiceItemId = item.Id, DiscountPolicyId = Guid.NewGuid(), DiscountType = "AMOUNT",
            Amount = 100_000m, Reason = "uji", RequestedBy = Guid.NewGuid()
        });
        _db.BilDiscountApplications.Add(new BilDiscountApplication
        {
            InvoiceId = inv.Id, InvoiceItemId = null, DiscountPolicyId = Guid.NewGuid(), DiscountType = "AMOUNT",
            Amount = 40_000m, Reason = "uji", RequestedBy = Guid.NewGuid()
        });
        await _db.SaveChangesAsync();

        var result = await _service.GetUnitSummaryAsync(Query(), CancellationToken.None);

        var row = Assert.Single(result.Rows);
        Assert.Equal(900_000m, row.NetAmount);
        Assert.Equal(40_000m, result.Totals.InvoiceLevelDiscountAmount);
        Assert.Equal(900_000m, result.Totals.NetAmount);
    }

    [Fact]
    public async Task Rekap_penerimaan_bersih_adalah_alokasi_dikurangi_pembalikan_pada_tingkat_invoice()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA);
        await AddItemAsync(inv, 1_000_000m);
        var paid = new BilPaymentAllocation
        {
            SettlementId = Guid.NewGuid(), TargetType = BillingAllocationTargetTypes.Invoice, TargetId = inv.Id,
            Amount = 800_000m, AllocatedAt = DateTimeOffset.UtcNow
        };
        _db.BilPaymentAllocations.Add(paid);
        _db.BilPaymentAllocations.Add(new BilPaymentAllocation
        {
            SettlementId = Guid.NewGuid(), TargetType = BillingAllocationTargetTypes.Invoice, TargetId = inv.Id,
            Amount = 300_000m, AllocatedAt = DateTimeOffset.UtcNow, ReversesAllocationId = paid.Id
        });
        await _db.SaveChangesAsync();

        var result = await _service.GetUnitSummaryAsync(Query(), CancellationToken.None);

        Assert.Equal(500_000m, result.Totals.CollectedAmount);
    }

    [Fact]
    public async Task Rekap_menandai_unit_tidak_diketahui_dan_jasa_melebihi_pendapatan_sebagai_pengecualian_bukan_nol()
    {
        var (orphan, _) = await AddInvoiceAsync(null);
        await AddItemAsync(orphan, 100_000m);
        var (inv, _) = await AddInvoiceAsync(_unitA);
        var item = await AddItemAsync(inv, 100_000m, feeBearing: true, doctorService: 50_000m);
        await AddDetailAsync(await AddFeeAsync(finalAmount: 150_000m), item.Id, 150_000m);

        var result = await _service.GetUnitSummaryAsync(Query(), CancellationToken.None);

        var unknown = Assert.Single(result.Rows, r => r.ServiceUnitId == null);
        Assert.Equal(ServiceFeeDataStatuses.Exception, unknown.DataStatus);
        Assert.Equal("Unit tidak diketahui", unknown.ServiceUnitName);
        var lab = Assert.Single(result.Rows, r => r.ServiceUnitId == _unitA);
        Assert.Equal(-50_000m, lab.UnallocatedAmount);
        Assert.Equal(ServiceFeeDataStatuses.Exception, lab.DataStatus);
    }

    [Fact]
    public async Task Rekap_baris_pembawa_jasa_tanpa_rincian_membuat_status_PARTIAL()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA);
        await AddItemAsync(inv, 100_000m, feeBearing: true, doctorService: 40_000m);

        var result = await _service.GetUnitSummaryAsync(Query(), CancellationToken.None);

        var row = Assert.Single(result.Rows);
        Assert.Equal(1, row.FeeMissingItemCount);
        Assert.Equal(ServiceFeeDataStatuses.Partial, row.DataStatus);
    }

    [Fact]
    public async Task Rekap_filter_unit_mengecilkan_cakupan()
    {
        var (a, _) = await AddInvoiceAsync(_unitA);
        await AddItemAsync(a, 100_000m);
        var (b, _) = await AddInvoiceAsync(_unitB);
        await AddItemAsync(b, 200_000m);

        var result = await _service.GetUnitSummaryAsync(Query(q => q.ServiceUnitId = _unitB), CancellationToken.None);

        var row = Assert.Single(result.Rows);
        Assert.Equal(_unitB, row.ServiceUnitId);
        Assert.Equal(200_000m, result.Totals.GrossAmount);
    }

    // ── Basis tanggal ─────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Basis_INVOICE_bawaan_memakai_tanggal_bisnis_dan_hanya_invoice_final()
    {
        var (inJan, _) = await AddInvoiceAsync(_unitA, new DateOnly(2027, 1, 10));
        await AddItemAsync(inJan, 100_000m);
        var (inFeb, _) = await AddInvoiceAsync(_unitA, new DateOnly(2027, 2, 2));
        await AddItemAsync(inFeb, 900_000m);
        var (open, _) = await AddInvoiceAsync(_unitA, new DateOnly(2027, 1, 12), BillingInvoiceStatuses.Open);
        await AddItemAsync(open, 700_000m);

        var result = await _service.GetUnitSummaryAsync(Query(), CancellationToken.None);

        Assert.Equal(ServiceFeePeriodBases.Invoice, result.Scope.PeriodBasis);
        Assert.Equal(100_000m, result.Totals.GrossAmount);
    }

    [Fact]
    public async Task Basis_SERVICE_memakai_tanggal_layanan_baris_bukan_tanggal_invoice()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA, new DateOnly(2027, 2, 2));
        await AddItemAsync(inv, 100_000m, occurred: new DateOnly(2027, 1, 29));
        await AddItemAsync(inv, 300_000m, occurred: new DateOnly(2027, 2, 1));

        var byInvoice = await _service.GetUnitSummaryAsync(Query(), CancellationToken.None);
        var byService = await _service.GetUnitSummaryAsync(Query(q => q.PeriodBasis = ServiceFeePeriodBases.Service), CancellationToken.None);

        Assert.Equal(0m, byInvoice.Totals.GrossAmount);
        Assert.Equal(100_000m, byService.Totals.GrossAmount);
    }

    [Fact]
    public async Task Basis_MEDICAL_FEE_memakai_akhir_periode_jasa_dan_hanya_baris_yang_punya_hak_jasa()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA, new DateOnly(2027, 3, 1)); // invoice di luar rentang
        var withFee = await AddItemAsync(inv, 100_000m, feeBearing: true, doctorService: 30_000m);
        await AddItemAsync(inv, 500_000m);
        await AddDetailAsync(await AddFeeAsync(finalAmount: 30_000m), withFee.Id, 30_000m);

        var result = await _service.GetUnitSummaryAsync(Query(q => q.PeriodBasis = ServiceFeePeriodBases.MedicalFee), CancellationToken.None);

        Assert.Equal(100_000m, result.Totals.GrossAmount);
        Assert.Equal(30_000m, result.Totals.FeeApprovedAmount);
    }

    [Fact]
    public async Task Basis_PAYMENT_memakai_tanggal_alokasi_dan_penerimaan_hanya_yang_jatuh_di_rentang()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA, new DateOnly(2026, 12, 20));
        await AddItemAsync(inv, 1_000_000m);
        _db.BilPaymentAllocations.AddRange(
            new BilPaymentAllocation
            {
                SettlementId = Guid.NewGuid(), TargetType = BillingAllocationTargetTypes.Invoice, TargetId = inv.Id,
                Amount = 400_000m, AllocatedAt = new DateTimeOffset(2026, 12, 21, 3, 0, 0, TimeSpan.Zero)
            },
            new BilPaymentAllocation
            {
                SettlementId = Guid.NewGuid(), TargetType = BillingAllocationTargetTypes.Invoice, TargetId = inv.Id,
                Amount = 600_000m, AllocatedAt = new DateTimeOffset(2027, 1, 5, 3, 0, 0, TimeSpan.Zero)
            });
        await _db.SaveChangesAsync();

        var result = await _service.GetUnitSummaryAsync(Query(q => q.PeriodBasis = ServiceFeePeriodBases.Payment), CancellationToken.None);

        Assert.Equal(1_000_000m, result.Totals.GrossAmount);
        Assert.Equal(600_000m, result.Totals.CollectedAmount);
    }

    [Theory]
    [InlineData("BULANAN", null, null)]
    [InlineData(null, "2027-02-01", "2027-01-01")]
    [InlineData(null, "2025-01-01", "2027-01-01")]
    public async Task Masukan_tidak_sah_ditolak_400(string? basis, string? start, string? end)
    {
        var q = new ServiceFeeReportQuery
        {
            PeriodBasis = basis,
            StartDate = start == null ? null : DateOnly.Parse(start),
            EndDate = end == null ? null : DateOnly.Parse(end)
        };
        if (start == null) { q.StartDate = new DateOnly(2027, 1, 1); q.EndDate = new DateOnly(2027, 1, 31); }

        await Assert.ThrowsAsync<ServiceFeeReportBadRequestException>(() => _service.GetUnitSummaryAsync(q, CancellationToken.None));
    }

    [Fact]
    public async Task Tanggal_kosong_diisi_server_dan_ditandai_agar_layar_menjelaskannya()
    {
        var result = await _service.GetUnitSummaryAsync(new ServiceFeeReportQuery(), CancellationToken.None);

        Assert.True(result.Scope.DatesDefaulted);
        Assert.Equal(1, result.Scope.StartDate.Day);
        Assert.False(string.IsNullOrWhiteSpace(result.Scope.PeriodBasisDescription));
        Assert.NotEmpty(result.Scope.Notes);
    }

    // ── Detail Transaksi ──────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Transaksi_menyamarkan_pasien_tanpa_hak_dan_menyembunyikan_jasa_tanpa_ReadFees()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA, patientAmount: 1_000_000m);
        var item = await AddItemAsync(inv, 1_000_000m, feeBearing: true, doctorService: 300_000m);
        await AddDetailAsync(await AddFeeAsync(finalAmount: 300_000m), item.Id, 300_000m);

        var restricted = await _service.GetTransactionsAsync(Query(), includeFees: false, includePatientIdentity: false, CancellationToken.None);
        var full = await _service.GetTransactionsAsync(Query(), includeFees: true, includePatientIdentity: true, CancellationToken.None);

        var r = Assert.Single(restricted.Rows);
        Assert.NotEqual("Budi Santoso", r.PatientName);
        Assert.True(r.IsPatientIdentityMasked);
        Assert.Null(r.MedicalRecordNumber);
        Assert.Null(r.FeeAmount);
        Assert.Null(r.UnallocatedAmount);
        Assert.Equal(ServiceFeeRowFeeStatuses.Approved, r.FeeStatus);

        var f = Assert.Single(full.Rows);
        Assert.Equal("Budi Santoso", f.PatientName);
        Assert.Equal("RM-0001", f.MedicalRecordNumber);
        Assert.Equal(300_000m, f.FeeAmount);
        Assert.Equal(700_000m, f.UnallocatedAmount);
        Assert.Equal("Laboratorium", f.ServiceUnitName);
    }

    [Theory]
    [InlineData(0, ServiceFeeSettlementStatuses.NotPaid)]
    [InlineData(400_000, ServiceFeeSettlementStatuses.Partial)]
    [InlineData(1_000_000, ServiceFeeSettlementStatuses.Paid)]
    public async Task Transaksi_status_penyelesaian_bagian_pasien_mengikuti_penerimaan(int collected, string expected)
    {
        var (inv, _) = await AddInvoiceAsync(_unitA, patientAmount: 1_000_000m);
        await AddItemAsync(inv, 1_000_000m);
        if (collected > 0)
        {
            _db.BilPaymentAllocations.Add(new BilPaymentAllocation
            {
                SettlementId = Guid.NewGuid(), TargetType = BillingAllocationTargetTypes.Invoice, TargetId = inv.Id,
                Amount = collected, AllocatedAt = DateTimeOffset.UtcNow
            });
            await _db.SaveChangesAsync();
        }

        var result = await _service.GetTransactionsAsync(Query(), true, false, CancellationToken.None);

        Assert.Equal(expected, Assert.Single(result.Rows).SettlementStatus);
    }

    [Fact]
    public async Task Transaksi_baris_tanpa_tagihan_pasien_dan_baris_pembawa_jasa_tanpa_rincian_diberi_status_jelas()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA, patientAmount: 0m);
        await AddItemAsync(inv, 100_000m, feeBearing: true, doctorService: 20_000m);
        await AddItemAsync(inv, 50_000m);

        var result = await _service.GetTransactionsAsync(Query(), true, false, CancellationToken.None);

        Assert.All(result.Rows, r => Assert.Equal(ServiceFeeSettlementStatuses.NoPatientAmount, r.SettlementStatus));
        Assert.Contains(result.Rows, r => r.FeeStatus == ServiceFeeRowFeeStatuses.NotCalculated);
        Assert.Contains(result.Rows, r => r.FeeStatus == ServiceFeeRowFeeStatuses.NotApplicable);
    }

    [Fact]
    public async Task Transaksi_dipaginasi_di_server_dan_total_tidak_bergantung_halaman()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA);
        for (var i = 0; i < 5; i++) await AddItemAsync(inv, 10_000m);

        var page = await _service.GetTransactionsAsync(Query(q => q.PageSize = 2), true, false, CancellationToken.None);
        var beyond = await _service.GetTransactionsAsync(Query(q => { q.PageSize = 2; q.PageNumber = 9; }), true, false, CancellationToken.None);

        Assert.Equal(5, page.TotalData);
        Assert.Equal(3, page.TotalPage);
        Assert.Equal(2, page.Rows.Count);
        Assert.Empty(beyond.Rows);
    }

    // ── Jasa Dokter ───────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Jasa_dokter_ringkasan_memakai_hasil_jasa_distinct_dan_tidak_menjumlah_nilai_akhir_per_rincian()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA);
        var item1 = await AddItemAsync(inv, 1_000_000m);
        var item2 = await AddItemAsync(inv, 1_000_000m);
        var fee = await AddFeeAsync(finalAmount: 500_000m, route: MdfPaymentRoutes.Payroll);
        await AddDetailAsync(fee, item1.Id, 300_000m);
        await AddDetailAsync(fee, item2.Id, 200_000m);

        var result = await _service.GetMedicalFeesAsync(Query(), includePayeeIdentity: false, includePatientIdentity: false, CancellationToken.None);

        Assert.Equal(2, result.Summary.DetailCount);
        Assert.Equal(1, result.Summary.FeeCount);
        Assert.Equal(500_000m, result.Summary.DetailTotalAmount);
        Assert.Equal(500_000m, result.Summary.FeeFinalTotalAmount);
        Assert.Equal(1, result.Summary.PayrollFeeCount);
        Assert.Equal(2, result.Rows.Count);
    }

    [Fact]
    public async Task Jasa_dokter_status_pembayaran_dari_sumber_bukan_dari_jalur()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA);
        var item = await AddItemAsync(inv, 1_000_000m);
        var feeAp = await AddFeeAsync(finalAmount: 100_000m, route: MdfPaymentRoutes.FinanceAp);
        var feePayroll = await AddFeeAsync(finalAmount: 100_000m, route: MdfPaymentRoutes.Payroll);
        await AddDetailAsync(feeAp, item.Id, 100_000m);
        await AddDetailAsync(feePayroll, item.Id, 100_000m);
        _db.FinMedicalServicePayables.Add(new FinMedicalServicePayable
        {
            PayableNumber = $"UJM-{Guid.NewGuid():N}"[..20], PayeeType = FinMedicalServicePayeeTypes.Doctor,
            PayeeReferenceId = feeAp.PayeeReferenceId, SourceMedicalServiceFeeId = feeAp.Id, PeriodCode = "2027-01",
            OriginalAmount = 100_000m, PaidAmount = 100_000m, OutstandingAmount = 0m, Status = FinMedicalServicePayableStatuses.Paid
        });
        await _db.SaveChangesAsync();

        var result = await _service.GetMedicalFeesAsync(Query(), false, false, CancellationToken.None);

        Assert.Equal(MdfPaymentTraceStatuses.PayablePaid, result.Rows.Single(r => r.ServiceFeeId == feeAp.Id).PaymentStatus);
        Assert.Equal(MdfPaymentTraceStatuses.NotStarted, result.Rows.Single(r => r.ServiceFeeId == feePayroll.Id).PaymentStatus);
    }

    [Fact]
    public async Task Jasa_dokter_menandai_bentrok_jalur_dan_menyamarkan_nama_tanpa_hak_identitas()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA);
        var item = await AddItemAsync(inv, 1_000_000m);
        var fee = await AddFeeAsync(finalAmount: 100_000m, route: MdfPaymentRoutes.Payroll);
        await AddDetailAsync(fee, item.Id, 100_000m);
        _db.MdfFinanceHandoffs.Add(new MdfFinanceHandoff
        {
            ServiceFeeId = fee.Id, PayeeType = fee.PayeeType, PayeeReferenceId = fee.PayeeReferenceId, PeriodCode = "2027-01",
            GrossAmount = 100_000m, Status = MdfFinanceHandoffStatuses.Created
        });
        await _db.SaveChangesAsync();

        var masked = await _service.GetMedicalFeesAsync(Query(), false, false, CancellationToken.None);
        var row = Assert.Single(masked.Rows);

        Assert.Contains(ServiceFeeReportExceptionCodes.PaymentRouteMismatch, row.ExceptionCodes);
        Assert.True(row.IsPayeeNameMasked);
        Assert.True(row.IsPatientIdentityMasked);
        Assert.Equal(item.Id, row.InvoiceItemId);
        Assert.Equal("Laboratorium", row.ServiceUnitName);
    }

    [Fact]
    public async Task Jasa_dokter_filter_penerima_jalur_dan_status_mempersempit_cakupan()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA);
        var item = await AddItemAsync(inv, 1_000_000m);
        var keep = await AddFeeAsync(MdfServiceFeeStatuses.Approved, MdfPaymentRoutes.FinanceAp, 100_000m);
        var other = await AddFeeAsync(MdfServiceFeeStatuses.Calculated, MdfPaymentRoutes.Payroll, 100_000m);
        await AddDetailAsync(keep, item.Id, 100_000m);
        await AddDetailAsync(other, item.Id, 100_000m);

        var byPayee = await _service.GetMedicalFeesAsync(Query(q => q.PayeeReferenceId = keep.PayeeReferenceId), false, false, CancellationToken.None);
        var byRoute = await _service.GetMedicalFeesAsync(Query(q => q.PaymentRoute = MdfPaymentRoutes.Payroll), false, false, CancellationToken.None);
        var byStatus = await _service.GetMedicalFeesAsync(Query(q => q.Status = MdfServiceFeeStatuses.Approved), false, false, CancellationToken.None);

        Assert.Equal(keep.Id, Assert.Single(byPayee.Rows).ServiceFeeId);
        Assert.Equal(other.Id, Assert.Single(byRoute.Rows).ServiceFeeId);
        Assert.Equal(keep.Id, Assert.Single(byStatus.Rows).ServiceFeeId);
    }

    [Fact]
    public async Task Telusur_invoice_membatasi_transaksi_dan_jasa_ke_satu_invoice()
    {
        var (invA, _) = await AddInvoiceAsync(_unitA);
        var (invB, _) = await AddInvoiceAsync(_unitA);
        var itemA = await AddItemAsync(invA, 100_000m);
        var itemB = await AddItemAsync(invB, 200_000m);
        var feeA = await AddFeeAsync(finalAmount: 10_000m);
        var feeB = await AddFeeAsync(finalAmount: 20_000m);
        await AddDetailAsync(feeA, itemA.Id, 10_000m);
        await AddDetailAsync(feeB, itemB.Id, 20_000m);

        var tx = await _service.GetTransactionsAsync(Query(q => q.InvoiceId = invB.Id), true, false, CancellationToken.None);
        var fees = await _service.GetMedicalFeesAsync(Query(q => q.InvoiceId = invB.Id), false, false, CancellationToken.None);

        Assert.Equal(itemB.Id, Assert.Single(tx.Rows).InvoiceItemId);
        Assert.Equal(feeB.Id, Assert.Single(fees.Rows).ServiceFeeId);
    }

    [Fact]
    public async Task Jalur_bayar_tidak_dikenal_ditolak()
    {
        await Assert.ThrowsAsync<ServiceFeeReportBadRequestException>(() => _service.GetMedicalFeesAsync(
            Query(q => q.PaymentRoute = "KAS"), false, false, CancellationToken.None));
    }

    // ── Pengecualian ──────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Pengecualian_melaporkan_kode_menurut_sumbernya_dan_tidak_mengubah_data()
    {
        var (orphan, _) = await AddInvoiceAsync(null);
        await AddItemAsync(orphan, 100_000m);
        var (inv, _) = await AddInvoiceAsync(_unitA);
        await AddItemAsync(inv, 100_000m, feeBearing: true, doctorService: 40_000m);
        var heavy = await AddItemAsync(inv, 100_000m, feeBearing: true, doctorService: 40_000m);
        await AddDetailAsync(await AddFeeAsync(finalAmount: 150_000m, route: null), heavy.Id, 150_000m);
        await AddDetailAsync(await AddFeeAsync(finalAmount: 10_000m), null, 10_000m);
        var feesBefore = await _db.MdfServiceFees.AsNoTracking().Select(f => new { f.Id, f.FinalAmount, f.RowVersion }).ToListAsync();

        var result = await _service.GetExceptionsAsync(Query(), CancellationToken.None);

        var codes = result.CountsByCode.Select(c => c.Code).ToHashSet();
        Assert.Contains(ServiceFeeReportExceptionCodes.UnitUnknown, codes);
        Assert.Contains(ServiceFeeReportExceptionCodes.FeeNotCalculated, codes);
        Assert.Contains(ServiceFeeReportExceptionCodes.FeeExceedsRevenue, codes);
        Assert.Contains(ServiceFeeReportExceptionCodes.FeeNotRouted, codes);
        Assert.Contains(ServiceFeeReportExceptionCodes.FeeDetailWithoutInvoiceItem, codes);
        Assert.Equal(ServiceFeeExceptionSeverities.Error,
            result.CountsByCode.Single(c => c.Code == ServiceFeeReportExceptionCodes.FeeExceedsRevenue).Severity);
        Assert.Equal(ServiceFeeExceptionSeverities.Error, result.Rows.First().Severity); // ERROR lebih dulu dari WARNING
        Assert.All(result.Rows, r => Assert.False(string.IsNullOrWhiteSpace(r.Message)));

        var feesAfter = await _db.MdfServiceFees.AsNoTracking().Select(f => new { f.Id, f.FinalAmount, f.RowVersion }).ToListAsync();
        Assert.Equal(feesBefore, feesAfter);
    }

    [Fact]
    public async Task Pengecualian_data_sehat_kosong_dan_batas_baris_dijaga()
    {
        var (inv, _) = await AddInvoiceAsync(_unitA);
        var item = await AddItemAsync(inv, 1_000_000m, feeBearing: true, doctorService: 100_000m);
        await AddDetailAsync(await AddFeeAsync(finalAmount: 100_000m), item.Id, 100_000m);

        var clean = await _service.GetExceptionsAsync(Query(), CancellationToken.None);

        Assert.Equal(0, clean.ExceptionCount);
        Assert.False(clean.Truncated);
        await Assert.ThrowsAsync<ServiceFeeReportBadRequestException>(
            () => _service.GetExceptionsAsync(Query(q => q.MaxRows = 501), CancellationToken.None));
    }
}

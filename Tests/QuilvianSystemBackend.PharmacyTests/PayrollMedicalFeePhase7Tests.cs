using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Options;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// Fase 7 master plan (18 Des 2026): Payroll Medical Fee end-to-end (PAY-BE-01..11). Yang diuji: kelayakan HELD menurut penyebab
/// (Fase 6), pelacakan klaim → run → bayar, carry-forward, blokir selisih klaim (keputusan pemilik), kesiapan lingkungan, regresi
/// tiga status periode Payroll. Build dan tes NOT RUN saat ditulis; SQLite dalam memori, FK mati.
/// </summary>
/// <remarks>
/// Tidak dibuktikan di sini: indeks unik klaim (dilepas pada SQLite; hanya PostgreSQL), pemeriksaan pg_indexes (UNKNOWN pada SQLite),
/// dan dua run yang berebut hasil jasa yang sama secara serentak.
/// </remarks>
public class PayrollMedicalFeePhase7Tests : IDisposable
{
    private readonly TestDatabase _database;
    private readonly ApplicationDbContext _db;
    private static readonly Guid Pelaku = Guid.NewGuid();

    public PayrollMedicalFeePhase7Tests()
    {
        _database = TestDatabase.Create();
        _db = _database.CreateContext();
    }

    public void Dispose()
    {
        _db.Dispose();
        _database.Dispose();
    }

    // ── Pembantu data ─────────────────────────────────────────────────────────────────────

    private PayrollMedicalFeeIntakeService Intake(bool pathEnabled = true) =>
        new(_db, null!, Options.Create(new PayrollPolicyOptions { MedicalFeePayrollPathEnabled = pathEnabled }));

    private PayrollMedicalFeeReadinessService Readiness(bool pathEnabled = false) =>
        new(_db, Options.Create(new PayrollPolicyOptions { MedicalFeePayrollPathEnabled = pathEnabled }), Intake(pathEnabled));

    private MstDoctor Dokter(bool profilPayrollAktif = true)
    {
        var n = Guid.NewGuid().ToString("N")[..6];
        var dokter = new MstDoctor
        {
            WorkforceProfileId = Guid.NewGuid(),
            DoctorCode = $"DOK-{n}",
            DoctorNumber = $"DR-{n}",
            FullName = $"dr. Uji {n}",
            WorkforceTypeId = Guid.NewGuid(),
            EmployeeCategoryId = Guid.NewGuid(),
            EmploymentTypeId = Guid.NewGuid(),
            EmploymentStatusId = Guid.NewGuid(),
            ProfessionId = Guid.NewGuid(),
            IsActive = true
        };
        _db.MstDoctors.Add(dokter);
        if (profilPayrollAktif)
            _db.PrlPayrolls.Add(new PrlPayroll
            {
                WorkforceProfileId = dokter.WorkforceProfileId, PayrollStatus = "Active", IsPayrollEligible = true, IsActive = true
            });
        _db.SaveChanges();
        return dokter;
    }

    private MdfFeePeriod Periode(string kode, DateOnly mulai, DateOnly akhir)
    {
        var periode = _db.MdfFeePeriods.FirstOrDefault(p => p.PeriodCode == kode);
        if (periode is null)
        {
            periode = new MdfFeePeriod { PeriodCode = kode, PeriodStart = mulai, PeriodEnd = akhir };
            _db.MdfFeePeriods.Add(periode);
            _db.SaveChanges();
        }
        return periode;
    }

    private MdfServiceFee Jasa(MstDoctor dokter, string route, string? cause, decimal nilai = 1_000_000m, string periodeKode = "2026-12")
    {
        var periode = periodeKode == "2026-10"
            ? Periode("2026-10", new DateOnly(2026, 10, 1), new DateOnly(2026, 10, 31))
            : Periode("2026-12", new DateOnly(2026, 12, 1), new DateOnly(2026, 12, 31));
        var fee = new MdfServiceFee
        {
            FeeNumber = $"SF-{Guid.NewGuid():N}"[..20],
            PeriodId = periode.Id,
            PayeeType = MdfPayeeTypes.Doctor,
            PayeeReferenceId = dokter.Id,
            GrossAmount = nilai,
            FinalAmount = nilai,
            Status = MdfServiceFeeStatuses.Approved,
            PaymentRoute = route,
            PaymentRouteCause = cause,
            ApprovedAt = DateTime.UtcNow.AddDays(-1),
            CalculatedAt = DateTime.UtcNow.AddDays(-2)
        };
        _db.MdfServiceFees.Add(fee);
        _db.SaveChanges();
        return fee;
    }

    private Guid Komponen(string kode, string tipe, bool kenaPajak = true, bool aktif = true)
    {
        var existing = _db.MstPayrollComponents.FirstOrDefault(c => c.PayrollComponentCode == kode);
        if (existing is not null) return existing.Id;
        var komponen = new MstPayrollComponent
        {
            PayrollComponentCategoryId = Guid.NewGuid(),
            PayrollComponentCode = kode,
            PayrollComponentName = kode,
            ComponentType = tipe,
            CalculationMethod = "ManualInput",
            IsTaxable = kenaPajak,
            IsActive = aktif
        };
        _db.MstPayrollComponents.Add(komponen);
        _db.SaveChanges();
        return komponen.Id;
    }

    private (MstPayrollPeriod Period, PrlPayrollRun Run, PrlPayrollRunEmployee Employee) RunUntuk(
        Guid workforceProfileId, string runStatus, DateTime periodeMulai, DateTime periodeAkhir, string kodePeriode)
    {
        var period = new MstPayrollPeriod
        {
            PayrollPeriodCode = kodePeriode,
            PayrollPeriodName = kodePeriode,
            FiscalYear = periodeAkhir.Year,
            PeriodNumber = 1,
            StartDate = periodeMulai,
            EndDate = periodeAkhir,
            PayrollPeriodStatus = PayrollPeriodStatuses.Open
        };
        var run = new PrlPayrollRun
        {
            PayrollPeriodId = period.Id,
            RunNumber = $"PR-{Guid.NewGuid():N}"[..14],
            RunStatus = runStatus,
            PeriodEndDateSnapshot = periodeAkhir
        };
        var employee = new PrlPayrollRunEmployee
        {
            PayrollRunId = run.Id,
            WorkforceProfileId = workforceProfileId,
            EmployeePayrollStatus = "Calculated",
            EmployeeNameSnapshot = "Penerima Uji",
            GrossPay = 10_000_000m,
            TotalTax = 500_000m,
            TotalDeduction = 100_000m,
            NetPay = 9_400_000m,
            PaymentAmount = 9_400_000m
        };
        _db.MstPayrollPeriods.Add(period);
        _db.PrlPayrollRuns.Add(run);
        _db.PrlPayrollRunEmployees.Add(employee);
        _db.SaveChanges();
        return (period, run, employee);
    }

    private PrlPayrollVariableInput Klaim(
        MdfServiceFee fee, PrlPayrollRunEmployee employee, Guid componentId, decimal? nilai = null, string? nomor = null)
    {
        var klaim = new PrlPayrollVariableInput
        {
            PayrollRunEmployeeId = employee.Id,
            PayrollComponentId = componentId,
            InputNumber = nomor ?? $"MFI-{fee.FeeNumber}",
            InputDate = new DateOnly(2026, 12, 25),
            InputType = "MedicalServiceFee",
            InputStatus = "Approved",
            SourceType = PayrollVariableInputSources.MedicalServiceFee,
            SourceId = fee.Id,
            Amount = nilai ?? fee.FinalAmount,
            Notes = "diambil otomatis saat run dihitung"
        };
        _db.PrlPayrollVariableInputs.Add(klaim);
        _db.SaveChanges();
        return klaim;
    }

    private async Task<PayrollMedicalFeeCandidateResponse> KandidatAsync(MdfServiceFee fee, bool pathEnabled = true, bool canViewRunAmounts = true)
    {
        var hasil = await Intake(pathEnabled).GetCandidatesAsync(
            new PayrollMedicalFeeQuery { PageSize = 100 }, canViewRunAmounts, CancellationToken.None);
        return hasil.Candidates.Items.Single(i => i.ServiceFeeId == fee.Id);
    }

    // ── PAY-BE-03: kelayakan HELD menurut penyebab ────────────────────────────────────────

    [Fact]
    public async Task HELD_karena_HR_tidak_diambil_otomatis_tetapi_HELD_profil_payroll_diambil()
    {
        var komponen = Komponen("MEDICAL_SERVICE_FEE", "Earning");
        var dokter = Dokter();
        var ditahanHr = Jasa(dokter, MdfPaymentRoutes.Held, MdfRouteCauses.IdentityConflict);
        var ditahanPayroll = Jasa(dokter, MdfPaymentRoutes.Held, MdfRouteCauses.PayrollProfileInactive);
        var lama = Jasa(dokter, MdfPaymentRoutes.Held, null);
        var (_, run, _) = RunUntuk(dokter.WorkforceProfileId, PayrollRunStatuses.CollectingInput,
            new DateTime(2026, 12, 21), new DateTime(2027, 1, 20), "2027-01");
        run.CalculationStartedAt = DateTime.UtcNow;
        _db.SaveChanges();

        await using var tx = await _db.Database.BeginTransactionAsync();
        var hasil = await Intake().AutoClaimForRunAsync(run, Pelaku, CancellationToken.None);
        await tx.CommitAsync();

        Assert.Equal(2, hasil.ClaimedCount);
        var diklaim = await _db.PrlPayrollVariableInputs.AsNoTracking()
            .Where(x => x.SourceType == PayrollVariableInputSources.MedicalServiceFee).Select(x => x.SourceId).ToListAsync();
        Assert.Contains(ditahanPayroll.Id, diklaim.Select(x => x!.Value));
        Assert.Contains(lama.Id, diklaim.Select(x => x!.Value));
        Assert.DoesNotContain(ditahanHr.Id, diklaim.Select(x => x!.Value));
        Assert.Equal(komponen, (await _db.PrlPayrollVariableInputs.AsNoTracking().FirstAsync()).PayrollComponentId);
    }

    [Fact]
    public async Task Daftar_kandidat_menandai_HELD_pihak_lain_belum_layak_dengan_pemilik_tindak_lanjut()
    {
        var dokter = Dokter();
        var fee = Jasa(dokter, MdfPaymentRoutes.Held, MdfRouteCauses.IdentityConflict);

        var item = await KandidatAsync(fee, pathEnabled: true);

        Assert.Equal(PayrollMedicalFeePathStates.HeldOwnerAction, item.PathState);
        Assert.Equal(PayrollMedicalFeeTrackingStages.NotEligible, item.TrackingStage);
        Assert.Equal(MdfRouteCauses.IdentityConflict, item.HeldCause);
        Assert.Equal("HR", item.HeldOwner);
        Assert.False(item.CanClaim);
    }

    [Fact]
    public async Task Penerima_tanpa_profil_payroll_aktif_tetap_ditahan_dengan_pemilik_Payroll()
    {
        var dokter = Dokter(profilPayrollAktif: false);
        var fee = Jasa(dokter, MdfPaymentRoutes.Held, MdfRouteCauses.PayrollProfileInactive);

        var item = await KandidatAsync(fee);

        Assert.Equal(PayrollMedicalFeePathStates.HeldNoPayrollProfile, item.PathState);
        Assert.Equal(PayrollMedicalFeeTrackingStages.NotEligible, item.TrackingStage);
        Assert.Equal("Payroll", item.HeldOwner);
        Assert.Contains("Putuskan Jalur", item.Explanation);
        Assert.False(item.CanClaim);
    }

    [Fact]
    public async Task Jalur_PAYROLL_dengan_profil_aktif_siap_diklaim_hanya_bila_saklar_menyala()
    {
        var dokter = Dokter();
        var fee = Jasa(dokter, MdfPaymentRoutes.Payroll, MdfRouteCauses.PayrollActive);

        var hidup = await KandidatAsync(fee, pathEnabled: true);
        var mati = await KandidatAsync(fee, pathEnabled: false);

        Assert.Equal(PayrollMedicalFeeTrackingStages.ReadyToClaim, hidup.TrackingStage);
        Assert.True(hidup.CanClaim);
        Assert.False(mati.CanClaim);
    }

    // ── PAY-BE-04 / PAY-BE-08: carry-forward dan pelacakan ────────────────────────────────

    [Fact]
    public async Task Jasa_periode_lama_yang_diklaim_run_berikutnya_ditandai_carry_forward_tanpa_mengubah_data_jasa()
    {
        var komponen = Komponen("MEDICAL_SERVICE_FEE", "Earning");
        var dokter = Dokter();
        var lama = Jasa(dokter, MdfPaymentRoutes.Payroll, null, periodeKode: "2026-10");
        var baru = Jasa(dokter, MdfPaymentRoutes.Payroll, null, periodeKode: "2026-12");
        var (_, _, pegawai) = RunUntuk(dokter.WorkforceProfileId, PayrollRunStatuses.Calculated,
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), "2026-12");
        Klaim(lama, pegawai, komponen);
        Klaim(baru, pegawai, komponen);

        var itemLama = await KandidatAsync(lama);
        var itemBaru = await KandidatAsync(baru);

        Assert.True(itemLama.IsCarryForward);
        Assert.False(itemBaru.IsCarryForward);
        Assert.Equal("2026-10", itemLama.MedicalFeePeriodCode);
        Assert.Equal("2026-12", itemLama.PayrollPeriodCode);
        Assert.Equal("diambil otomatis saat run dihitung", itemLama.ClaimReason);
        Assert.NotNull(itemLama.ClaimedAt);
        Assert.Equal(PayrollMedicalFeeTrackingStages.Calculated, itemLama.TrackingStage);
        // Dasar bruto dan pajak berasal dari Payroll, dan net tidak disamakan dengan hak jasa.
        Assert.Equal(10_000_000m, itemLama.RunGrossPay);
        Assert.Equal(500_000m, itemLama.RunTotalTax);
        Assert.Equal(9_400_000m, itemLama.RunNetPay);
        Assert.NotEqual(lama.FinalAmount, itemLama.RunNetPay);
        // Tanggal/periode jasa tidak disentuh.
        Assert.Equal(lama.PeriodId, (await _db.MdfServiceFees.AsNoTracking().SingleAsync(f => f.Id == lama.Id)).PeriodId);
    }

    [Fact]
    public async Task Dasar_bruto_pajak_dan_net_run_disembunyikan_dari_pemanggil_tanpa_izin_rincian_penerima()
    {
        var komponen = Komponen("MEDICAL_SERVICE_FEE", "Earning");
        var dokter = Dokter();
        var fee = Jasa(dokter, MdfPaymentRoutes.Payroll, null);
        var (_, _, pegawai) = RunUntuk(dokter.WorkforceProfileId, PayrollRunStatuses.Calculated,
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), "2026-12");
        Klaim(fee, pegawai, komponen);

        var tersembunyi = await KandidatAsync(fee, canViewRunAmounts: false);
        var terlihat = await KandidatAsync(fee, canViewRunAmounts: true);

        Assert.Null(tersembunyi.RunGrossPay);
        Assert.Null(tersembunyi.RunTotalTax);
        Assert.Null(tersembunyi.RunNetPay);
        Assert.Null(tersembunyi.RunPaymentAmount);
        // Rujukan klaim dan tahap tetap terlihat; hanya nominal gaji penerima yang ditahan.
        Assert.Equal(PayrollMedicalFeeTrackingStages.Calculated, tersembunyi.TrackingStage);
        Assert.Equal(10_000_000m, terlihat.RunGrossPay);
    }

    [Theory]
    [InlineData(PayrollMedicalFeePathStates.NoPathYet, null, null, PayrollMedicalFeeTrackingStages.ReadyToClaim)]
    [InlineData(PayrollMedicalFeePathStates.HeldOwnerAction, null, null, PayrollMedicalFeeTrackingStages.NotEligible)]
    [InlineData(PayrollMedicalFeePathStates.HeldNoPayrollProfile, null, null, PayrollMedicalFeeTrackingStages.NotEligible)]
    [InlineData(PayrollMedicalFeePathStates.FinanceApRoute, null, null, null)]
    [InlineData(PayrollMedicalFeePathStates.ApActive, null, null, null)]
    [InlineData(PayrollMedicalFeePathStates.PayrollClaimed, PayrollRunStatuses.CollectingInput, null, PayrollMedicalFeeTrackingStages.Claimed)]
    [InlineData(PayrollMedicalFeePathStates.PayrollClaimed, PayrollRunStatuses.Calculated, null, PayrollMedicalFeeTrackingStages.Calculated)]
    [InlineData(PayrollMedicalFeePathStates.PayrollClaimed, PayrollRunStatuses.Submitted, null, PayrollMedicalFeeTrackingStages.Calculated)]
    [InlineData(PayrollMedicalFeePathStates.PayrollClaimed, PayrollRunStatuses.Approved, PayrollSalaryPaymentStatuses.NotSent, PayrollMedicalFeeTrackingStages.Approved)]
    [InlineData(PayrollMedicalFeePathStates.PayrollClaimed, PayrollRunStatuses.SentToFinance, PayrollSalaryPaymentStatuses.Pending, PayrollMedicalFeeTrackingStages.Sent)]
    [InlineData(PayrollMedicalFeePathStates.PayrollClaimed, PayrollRunStatuses.PartiallyPaid, PayrollSalaryPaymentStatuses.Failed, PayrollMedicalFeeTrackingStages.Sent)]
    [InlineData(PayrollMedicalFeePathStates.PayrollClaimed, PayrollRunStatuses.Approved, PayrollSalaryPaymentStatuses.Paid, PayrollMedicalFeeTrackingStages.Paid)]
    [InlineData(PayrollMedicalFeePathStates.PayrollClaimed, PayrollRunStatuses.Closed, null, PayrollMedicalFeeTrackingStages.Paid)]
    public void Tahap_pelacakan_diturunkan_dari_jalur_run_dan_status_bayar(string state, string? runStatus, string? bayar, string? diharapkan)
    {
        Assert.Equal(diharapkan, PayrollMedicalFeeIntakeService.ResolveTrackingStage(state, runStatus, bayar));
    }

    [Fact]
    public async Task Klaim_pada_run_dengan_instruksi_lunas_tampil_Terbayar_lengkap_dengan_nomor_bayar_dan_slip()
    {
        var komponen = Komponen("MEDICAL_SERVICE_FEE", "Earning");
        var dokter = Dokter();
        var fee = Jasa(dokter, MdfPaymentRoutes.Payroll, null);
        var (_, _, pegawai) = RunUntuk(dokter.WorkforceProfileId, PayrollRunStatuses.Paid,
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), "2026-12");
        Klaim(fee, pegawai, komponen);
        _db.PrlPayrollPayments.Add(new PrlPayrollPayment
        {
            PayrollRunId = pegawai.PayrollRunId,
            PayrollRunEmployeeId = pegawai.Id,
            PaymentNumber = "PAYR-0001",
            PaymentStatus = PayrollPaymentStatuses.Paid
        });
        _db.PrlPayrollPayslips.Add(new PrlPayrollPayslip
        {
            PayrollRunId = pegawai.PayrollRunId,
            PayrollRunEmployeeId = pegawai.Id,
            PayslipNumber = "SLIP-0001",
            PayslipStatus = "Published"
        });
        await _db.SaveChangesAsync();

        var item = await KandidatAsync(fee);

        Assert.Equal(PayrollMedicalFeeTrackingStages.Paid, item.TrackingStage);
        Assert.Equal(PayrollSalaryPaymentStatuses.Paid, item.SalaryPaymentStatus);
        Assert.Equal("PAYR-0001", item.PaymentNumber);
        Assert.Equal("SLIP-0001", item.PayslipNumber);
        Assert.Equal("Published", item.PayslipStatus);
    }

    // ── PAY-BE-05: selisih klaim memblokir run (keputusan pemilik 18 Des 2026) ────────────

    [Fact]
    public async Task Klaim_yang_sama_dengan_nilai_akhir_jasa_tidak_menghasilkan_blocker()
    {
        var komponen = Komponen("MEDICAL_SERVICE_FEE", "Earning");
        var dokter = Dokter();
        var fee = Jasa(dokter, MdfPaymentRoutes.Payroll, null);
        var (_, run, pegawai) = RunUntuk(dokter.WorkforceProfileId, PayrollRunStatuses.CollectingInput,
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), "2026-12");
        Klaim(fee, pegawai, komponen);

        Assert.Empty(await Intake().FindClaimMismatchBlockersAsync(run.Id, CancellationToken.None));
    }

    [Fact]
    public async Task Nilai_jasa_berubah_sesudah_klaim_menjadi_blocker_per_jasa_tanpa_mengubah_nominal()
    {
        var komponen = Komponen("MEDICAL_SERVICE_FEE", "Earning");
        var dokter = Dokter();
        var fee = Jasa(dokter, MdfPaymentRoutes.Payroll, null, nilai: 1_000_000m);
        var (_, run, pegawai) = RunUntuk(dokter.WorkforceProfileId, PayrollRunStatuses.CollectingInput,
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), "2026-12");
        var klaim = Klaim(fee, pegawai, komponen);
        fee.FinalAmount = 1_250_000m;
        await _db.SaveChangesAsync();

        var blockers = await Intake().FindClaimMismatchBlockersAsync(run.Id, CancellationToken.None);

        var satu = Assert.Single(blockers);
        Assert.Contains(fee.FeeNumber, satu);
        Assert.Contains("tidak diubah otomatis", satu);
        Assert.Equal(1_000_000m, (await _db.PrlPayrollVariableInputs.AsNoTracking().SingleAsync(i => i.Id == klaim.Id)).Amount);
    }

    [Fact]
    public async Task Koreksi_aktif_yang_menutup_selisih_tidak_menjadi_blocker_dan_koreksi_di_run_batal_tidak_dihitung()
    {
        var komponen = Komponen("MEDICAL_SERVICE_FEE", "Earning");
        var dokter = Dokter();
        var fee = Jasa(dokter, MdfPaymentRoutes.Payroll, null, nilai: 1_000_000m);
        var (_, run, pegawai) = RunUntuk(dokter.WorkforceProfileId, PayrollRunStatuses.CollectingInput,
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), "2026-12");
        Klaim(fee, pegawai, komponen);

        var penyesuaian = new MdfServiceFeeAdjustment
        {
            AdjustmentNumber = "ADJ-1", ServiceFeeId = fee.Id, Direction = MdfAdjustmentDirections.Addition, Amount = 100_000m,
            Reason = "Koreksi uji", Status = MdfAdjustmentStatuses.Approved, RequestedBy = Pelaku, RequestedAt = DateTime.UtcNow
        };
        _db.MdfServiceFeeAdjustments.Add(penyesuaian);
        fee.FinalAmount = 1_100_000m;
        _db.PrlPayrollVariableInputs.Add(new PrlPayrollVariableInput
        {
            PayrollRunEmployeeId = pegawai.Id,
            PayrollComponentId = komponen,
            InputNumber = "MFC-1",
            InputDate = new DateOnly(2026, 12, 26),
            InputType = "MedicalFeeCorrection",
            InputStatus = "Approved",
            SourceType = PayrollVariableInputSources.MedicalFeeCorrection,
            SourceId = penyesuaian.Id,
            Amount = 100_000m
        });
        await _db.SaveChangesAsync();

        Assert.Empty(await Intake().FindClaimMismatchBlockersAsync(run.Id, CancellationToken.None));

        // Run tempat koreksi berada dibatalkan → koreksi tidak dihitung lagi → selisih kembali terlihat.
        run.RunStatus = PayrollRunStatuses.Cancelled;
        await _db.SaveChangesAsync();
        var (_, runBaru, pegawaiBaru) = RunUntuk(dokter.WorkforceProfileId, PayrollRunStatuses.CollectingInput,
            new DateTime(2027, 1, 1), new DateTime(2027, 1, 31), "2027-01");
        var klaimLama = await _db.PrlPayrollVariableInputs.SingleAsync(i => i.SourceType == PayrollVariableInputSources.MedicalServiceFee);
        klaimLama.PayrollRunEmployeeId = pegawaiBaru.Id;
        await _db.SaveChangesAsync();

        Assert.Single(await Intake().FindClaimMismatchBlockersAsync(runBaru.Id, CancellationToken.None));
    }

    [Fact]
    public async Task Klaim_yang_dibatalkan_tidak_diperiksa()
    {
        var komponen = Komponen("MEDICAL_SERVICE_FEE", "Earning");
        var dokter = Dokter();
        var fee = Jasa(dokter, MdfPaymentRoutes.Payroll, null);
        var (_, run, pegawai) = RunUntuk(dokter.WorkforceProfileId, PayrollRunStatuses.CollectingInput,
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), "2026-12");
        var klaim = Klaim(fee, pegawai, komponen, nilai: 1m);
        klaim.InputStatus = "Cancelled";
        await _db.SaveChangesAsync();

        Assert.Empty(await Intake().FindClaimMismatchBlockersAsync(run.Id, CancellationToken.None));
    }

    // ── PAY-BE-01: kesiapan lingkungan ────────────────────────────────────────────────────

    [Fact]
    public async Task Kesiapan_gagal_penghalang_bila_komponen_jasa_tidak_ada_atau_tidak_kena_pajak()
    {
        var tanpaKomponen = await Readiness().GetAsync(CancellationToken.None);
        Assert.Equal(PayrollMedicalFeeReadinessStatuses.Fail, tanpaKomponen.Checks.Single(c => c.Code == "MEDICAL_FEE_COMPONENT").Status);
        Assert.Equal(PayrollMedicalFeeReadinessVerdicts.NotReady, tanpaKomponen.Verdict);

        Komponen("MEDICAL_SERVICE_FEE", "Earning", kenaPajak: false);
        var tidakKenaPajak = await Readiness().GetAsync(CancellationToken.None);
        var cek = tidakKenaPajak.Checks.Single(c => c.Code == "MEDICAL_FEE_COMPONENT");
        Assert.Equal(PayrollMedicalFeeReadinessStatuses.Fail, cek.Status);
        Assert.Contains("PPh 21", cek.Detail);
    }

    [Fact]
    public async Task Kesiapan_saklar_menyala_dengan_celah_ditandai_EnabledWithGaps()
    {
        var hasil = await Readiness(pathEnabled: true).GetAsync(CancellationToken.None);

        Assert.True(hasil.PayrollPathEnabled);
        Assert.Equal(PayrollMedicalFeeReadinessVerdicts.EnabledWithGaps, hasil.Verdict);
        Assert.True(hasil.BlockingFailureCount > 0);
    }

    [Fact]
    public async Task Kesiapan_lulus_bila_komponen_periode_dan_jalur_beres_dan_saklar_bawaan_mati()
    {
        Komponen("MEDICAL_SERVICE_FEE", "Earning");
        Komponen("MEDICAL_SERVICE_FEE_CORRECTION", "Deduction", kenaPajak: false);
        RunUntuk(Guid.NewGuid(), PayrollRunStatuses.Draft, new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), "2026-12");

        var hasil = await Readiness().GetAsync(CancellationToken.None);

        Assert.False(new PayrollPolicyOptions().MedicalFeePayrollPathEnabled);
        Assert.False(hasil.PayrollPathEnabled);
        Assert.Equal(PayrollMedicalFeeReadinessStatuses.Pass, hasil.Checks.Single(c => c.Code == "PAYROLL_PERIOD").Status);
        Assert.Equal(PayrollMedicalFeeReadinessStatuses.Pass, hasil.Checks.Single(c => c.Code == "ROUTE_BACKFILL").Status);
        Assert.Equal(PayrollMedicalFeeReadinessStatuses.Pass, hasil.Checks.Single(c => c.Code == "DUPLICATE_ACTIVE_CLAIMS").Status);
        // SQLite: indeks tidak dapat diperiksa dari aplikasi → UNKNOWN, bukan dianggap lulus.
        Assert.Equal(PayrollMedicalFeeReadinessStatuses.Unknown, hasil.Checks.Single(c => c.Code == "MEDICAL_FEE_CLAIM_INDEX").Status);
    }

    [Fact]
    public async Task Kesiapan_menandai_jasa_Approved_tanpa_jalur_klaim_ganda_dan_jasa_tertahan()
    {
        Komponen("MEDICAL_SERVICE_FEE", "Earning");
        var dokter = Dokter();
        var tanpaJalur = Jasa(dokter, MdfPaymentRoutes.Payroll, null);
        tanpaJalur.PaymentRoute = null;
        var ganda = Jasa(dokter, MdfPaymentRoutes.Payroll, null);
        var ditahanHr = Jasa(dokter, MdfPaymentRoutes.Held, MdfRouteCauses.IdentityConflict);
        var (_, _, pegawai) = RunUntuk(dokter.WorkforceProfileId, PayrollRunStatuses.Draft,
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), "2026-12");
        var komponen = Komponen("MEDICAL_SERVICE_FEE", "Earning");
        Klaim(ganda, pegawai, komponen);
        Klaim(ganda, pegawai, komponen, nomor: $"MFI-{ganda.FeeNumber}-2");

        var hasil = await Readiness().GetAsync(CancellationToken.None);

        Assert.Equal(1, hasil.Checks.Single(c => c.Code == "ROUTE_BACKFILL").Count);
        Assert.Equal(1, hasil.Checks.Single(c => c.Code == "DUPLICATE_ACTIVE_CLAIMS").Count);
        var ditahan = hasil.Checks.Single(c => c.Code == "HELD_FEES");
        Assert.Equal(1, ditahan.Count);
        Assert.Contains("HR/Finance/pemilik", ditahan.Detail);
        Assert.NotEqual(ditahanHr.Id, Guid.Empty);
        Assert.NotEqual(tanpaJalur.Id, Guid.Empty);
    }

    [Fact]
    public async Task Kesiapan_menghitung_jasa_tertahan_tanpa_profil_payroll_untuk_ditindaklanjuti_manual()
    {
        Komponen("MEDICAL_SERVICE_FEE", "Earning");
        var berhenti = Dokter(profilPayrollAktif: false);
        Jasa(berhenti, MdfPaymentRoutes.Held, MdfRouteCauses.PayrollProfileInactive);

        var hasil = await Readiness().GetAsync(CancellationToken.None);

        var cek = hasil.Checks.Single(c => c.Code == "STRANDED_FEES");
        Assert.Equal(1, cek.Count);
        Assert.Equal("Payroll", cek.Owner);
        Assert.Contains("Putuskan Jalur", cek.Detail);
        Assert.False(cek.Blocking);
    }

    // ── PAY-BE-10: regresi periode Payroll (tiga status bisnis, tahun fiskal 2026/2027) ───

    [Theory]
    [InlineData("Open", false, PayrollPeriodBusinessStatuses.Open)]
    [InlineData("Processing", false, PayrollPeriodBusinessStatuses.Processing)]
    [InlineData("Review", false, PayrollPeriodBusinessStatuses.Processing)]
    [InlineData("Approved", false, PayrollPeriodBusinessStatuses.Processing)]
    [InlineData("Closed", true, PayrollPeriodBusinessStatuses.Completed)]
    [InlineData("Posted", true, PayrollPeriodBusinessStatuses.Completed)]
    [InlineData("Posted", false, PayrollPeriodBusinessStatuses.Legacy)]
    [InlineData("Draft", false, PayrollPeriodBusinessStatuses.Legacy)]
    public void Delapan_status_internal_tetap_terpetakan_ke_tiga_status_bisnis(string internalStatus, bool terkunci, string diharapkan)
    {
        Assert.Equal(diharapkan, PayrollPeriodStatusMap.Resolve(internalStatus, terkunci).Code);
    }

    [Theory]
    [InlineData(2026, "Desember 2026", 12, 2026, 12, 1, 2026, 12, 31)]
    [InlineData(2027, "Januari 2027", 1, 2026, 12, 21, 2027, 1, 20)]
    [InlineData(2027, "Januari 2027", 1, 2027, 1, 1, 2027, 1, 31)]
    public void Periode_2026_dan_2027_lolos_aturan_kalender_termasuk_periode_lintas_tahun(
        int tahunFiskal, string nama, int nomor, int y1, int m1, int d1, int y2, int m2, int d2)
    {
        var galat = PayrollPeriodCalendarRules.Validate(nama, "Monthly", tahunFiskal, nomor, new DateTime(y1, m1, d1), new DateTime(y2, m2, d2));
        Assert.Empty(galat);
    }

    [Fact]
    public void Tahun_fiskal_2000_untuk_tanggal_2026_ditolak_dan_tidak_menjadi_nilai_bawaan()
    {
        var galat = PayrollPeriodCalendarRules.Validate("Desember 2026", "Monthly", 2000, 12, new DateTime(2026, 12, 1), new DateTime(2026, 12, 31));
        Assert.NotEmpty(galat);
    }

    // ── PAY-BE-09: audit/klaim mati secara bawaan ─────────────────────────────────────────

    [Fact]
    public async Task Saklar_bawaan_mati_menahan_klaim_manual_dan_tidak_menarik_jasa_ke_run()
    {
        Komponen("MEDICAL_SERVICE_FEE", "Earning");
        var dokter = Dokter();
        var fee = Jasa(dokter, MdfPaymentRoutes.Payroll, null);
        var (_, run, _) = RunUntuk(dokter.WorkforceProfileId, PayrollRunStatuses.CollectingInput,
            new DateTime(2026, 12, 1), new DateTime(2026, 12, 31), "2026-12");
        run.CalculationStartedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await using var tx = await _db.Database.BeginTransactionAsync();
        var hasil = await Intake(pathEnabled: false).AutoClaimForRunAsync(run, Pelaku, CancellationToken.None);
        await tx.CommitAsync();

        Assert.Equal(0, hasil.ClaimedCount);
        Assert.Equal(1, hasil.PendingWhilePathDisabledCount);
        Assert.False(await _db.PrlPayrollVariableInputs.AnyAsync(x => x.SourceId == fee.Id));
        await Assert.ThrowsAsync<PayrollPolicyNotConfirmedException>(() => Intake(pathEnabled: false).ClaimAsync(
            new PayrollMedicalFeeIntakeRequest { PayrollRunId = run.Id, ServiceFeeIds = new List<Guid> { fee.Id } }, Pelaku, CancellationToken.None));
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using QuilvianSystemBackend.Areas.Corporate.FinanceManagement.Payable.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Options;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// INT-SAFE / MDF-SAFE-001 dan MDF-SAFE-002 (Fase 1, 18 Des 2026): idempotency persisten pengajuan koreksi, maker-checker, dan
/// gerbang posisi hilir saat koreksi disetujui (E-14, DEC-14/15, K1–K4).
/// </summary>
/// <remarks>
/// <para>
/// Ditulis untuk dijalankan pihak berwenang — build dan tes NOT RUN saat ditulis. Basis data uji SQLite dalam memori
/// (<see cref="TestDatabase"/>), foreign key dimatikan, indeks unik tersaring dilepas keunikannya.
/// </para>
/// <para>
/// <b>Yang TIDAK dibuktikan di sini:</b> dua permintaan yang benar-benar serentak (tabrakan indeks unik
/// <c>(RequestedBy, IdempotencyKey)</c> dan <c>MdfServiceFeeAdjustmentId</c>) serta isolasi transaksi Serializable hanya dapat
/// dibuktikan pada PostgreSQL. Yang diuji di sini jalur berurutan: pengulangan permintaan dengan key yang sama.
/// </para>
/// </remarks>
public class MedicalFeeAdjustmentGuardTests : IDisposable
{
    private readonly TestDatabase _database;
    private readonly ApplicationDbContext _db;
    private readonly MedicalFeeAdjustmentService _service;

    private readonly Guid _maker = Guid.NewGuid();
    private readonly Guid _checker = Guid.NewGuid();

    public MedicalFeeAdjustmentGuardTests()
    {
        _database = TestDatabase.Create();
        _db = _database.CreateContext();
        _service = NewService(_db);
    }

    /// <summary>
    /// Penyelesai run berikutnya (<c>PayrollRestitutionService</c>) hanya dipakai jalur "run asal sudah final → run berikutnya",
    /// yang tidak diuji di sini (butuh periode dan profil payroll); karena itu diberi null dan tes yang menyentuhnya
    /// tidak ada di berkas ini.
    /// </summary>
    private static MedicalFeeAdjustmentService NewService(ApplicationDbContext ctx) =>
        new(ctx,
            NullLogger<MedicalFeeAdjustmentService>.Instance,
            new PayrollMedicalFeeCorrectionService(ctx, null!, Options.Create(new PayrollPolicyOptions())));

    public void Dispose()
    {
        _db.Dispose();
        _database.Dispose();
    }

    // ── Penyiapan data ────────────────────────────────────────────────────────────────────

    private async Task<MdfServiceFee> SeedFeeAsync(decimal gross = 1_000_000m, string status = MdfServiceFeeStatuses.Approved)
    {
        var fee = new MdfServiceFee
        {
            FeeNumber = $"FEE-{Guid.NewGuid():N}"[..20],
            PeriodId = Guid.NewGuid(),
            PayeeReferenceId = Guid.NewGuid(),
            GrossAmount = gross,
            AdjustmentAmount = 0m,
            FinalAmount = gross,
            Status = status,
            CalculatedAt = DateTime.UtcNow
        };
        _db.MdfServiceFees.Add(fee);
        await _db.SaveChangesAsync();
        return fee;
    }

    private static CreateAdjustmentRequest Request(decimal amount = 100_000m, string direction = MdfAdjustmentDirections.Addition,
        string reason = "Koreksi tindakan tambahan yang terlewat") =>
        new() { Amount = amount, Direction = direction, Reason = reason };

    private async Task<Guid> RequestAsync(MdfServiceFee fee, string key = "key-1", CreateAdjustmentRequest? request = null)
    {
        var response = await _service.RequestAdjustmentAsync(fee.Id, request ?? Request(), key, _maker);
        return response.Id;
    }

    private async Task AddPayrollClaimAsync(Guid feeId, string inputStatus)
    {
        _db.PrlPayrollVariableInputs.Add(new PrlPayrollVariableInput
        {
            PayrollRunEmployeeId = Guid.NewGuid(),
            PayrollComponentId = Guid.NewGuid(),
            InputNumber = $"INP-{Guid.NewGuid():N}"[..20],
            InputDate = new DateOnly(2027, 1, 31),
            InputType = "MedicalFee",
            InputStatus = inputStatus,
            SourceType = PayrollVariableInputSources.MedicalServiceFee,
            SourceId = feeId,
            Amount = 1_000_000m
        });
        await _db.SaveChangesAsync();
    }

    private async Task<MdfFinanceHandoff> AddHandoffAsync(MdfServiceFee fee, string status)
    {
        var handoff = new MdfFinanceHandoff
        {
            ServiceFeeId = fee.Id,
            PayeeType = fee.PayeeType,
            PayeeReferenceId = fee.PayeeReferenceId,
            PeriodCode = "2027-01",
            GrossAmount = fee.FinalAmount,
            Status = status
        };
        _db.MdfFinanceHandoffs.Add(handoff);
        await _db.SaveChangesAsync();
        return handoff;
    }

    private async Task<FinMedicalServicePayable> AddPayableAsync(MdfServiceFee fee, decimal amount, string status = FinMedicalServicePayableStatuses.Outstanding)
    {
        var payable = new FinMedicalServicePayable
        {
            PayableNumber = $"PAY-{Guid.NewGuid():N}"[..20],
            PayeeReferenceId = fee.PayeeReferenceId,
            SourceMedicalServiceFeeId = fee.Id,
            PeriodCode = "2027-01",
            OriginalAmount = amount,
            OutstandingAmount = amount,
            Status = status
        };
        _db.FinMedicalServicePayables.Add(payable);
        await _db.SaveChangesAsync();
        return payable;
    }

    private async Task<MdfServiceFee> ReloadFeeAsync(Guid id)
    {
        await using var ctx = _database.CreateContext();
        return await ctx.MdfServiceFees.AsNoTracking().SingleAsync(f => f.Id == id);
    }

    // ── Idempotency persisten (MDF-SAFE-001) ──────────────────────────────────────────────

    [Fact]
    public async Task Pengajuan_tanpa_idempotency_key_ditolak()
    {
        var fee = await SeedFeeAsync();

        await Assert.ThrowsAsync<ArgumentException>(() => _service.RequestAdjustmentAsync(fee.Id, Request(), null, _maker));
        await Assert.ThrowsAsync<ArgumentException>(() => _service.RequestAdjustmentAsync(fee.Id, Request(), "   ", _maker));
    }

    [Fact]
    public async Task Key_lebih_dari_100_karakter_ditolak()
    {
        var fee = await SeedFeeAsync();

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.RequestAdjustmentAsync(fee.Id, Request(), new string('k', 101), _maker));
    }

    [Fact]
    public async Task Pengulangan_dengan_key_dan_muatan_sama_mengembalikan_koreksi_yang_sama_tanpa_baris_baru()
    {
        var fee = await SeedFeeAsync();

        var pertama = await RequestAsync(fee, "key-ulang");
        var kedua = await RequestAsync(fee, "key-ulang");

        Assert.Equal(pertama, kedua);
        Assert.Equal(1, await _db.MdfServiceFeeAdjustments.CountAsync(a => a.ServiceFeeId == fee.Id));
    }

    [Fact]
    public async Task Pengulangan_dibuktikan_dari_database_bukan_dari_memori_konteks()
    {
        var fee = await SeedFeeAsync();
        var pertama = await RequestAsync(fee, "key-restart");

        // Layanan dan konteks baru = proses yang sudah restart: tidak ada cache memori yang tersisa.
        await using var ctxBaru = _database.CreateContext();
        var layananBaru = NewService(ctxBaru);

        var ulang = await layananBaru.RequestAdjustmentAsync(fee.Id, Request(), "key-restart", _maker);

        Assert.Equal(pertama, ulang.Id);
        Assert.Equal(1, await ctxBaru.MdfServiceFeeAdjustments.CountAsync(a => a.ServiceFeeId == fee.Id));
    }

    [Fact]
    public async Task Key_sama_dengan_muatan_berbeda_ditolak_sebagai_konflik()
    {
        var fee = await SeedFeeAsync();
        await RequestAsync(fee, "key-sama");

        await Assert.ThrowsAsync<MedicalFeeConflictException>(
            () => _service.RequestAdjustmentAsync(fee.Id, Request(amount: 250_000m), "key-sama", _maker));
        Assert.Equal(1, await _db.MdfServiceFeeAdjustments.CountAsync(a => a.ServiceFeeId == fee.Id));
    }

    [Fact]
    public async Task Key_yang_sama_oleh_pengaju_berbeda_adalah_pengajuan_terpisah()
    {
        var fee = await SeedFeeAsync();

        var olehMaker = await _service.RequestAdjustmentAsync(fee.Id, Request(), "key-bersama", _maker);
        var olehLain = await _service.RequestAdjustmentAsync(fee.Id, Request(), "key-bersama", Guid.NewGuid());

        Assert.NotEqual(olehMaker.Id, olehLain.Id);
    }

    [Fact]
    public async Task Pengajuan_tidak_mengubah_nilai_jasa_sebelum_disetujui()
    {
        var fee = await SeedFeeAsync();
        await RequestAsync(fee);

        var setelah = await ReloadFeeAsync(fee.Id);
        Assert.Equal(0m, setelah.AdjustmentAmount);
        Assert.Equal(1_000_000m, setelah.FinalAmount);
    }

    // ── Maker-checker ─────────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Pengaju_tidak_boleh_menyetujui_koreksinya_sendiri()
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _maker));

        Assert.IsNotType<MedicalFeeConflictException>(ex);
        Assert.Equal(1_000_000m, (await ReloadFeeAsync(fee.Id)).FinalAmount);
    }

    [Fact]
    public async Task Pengaju_tidak_boleh_menolak_koreksinya_sendiri()
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.RejectAdjustmentAsync(
            fee.Id, adjId, new RejectAdjustmentRequest { RejectionReason = "Alasan penolakan yang cukup panjang" }, _maker));
    }

    [Fact]
    public async Task Koreksi_yang_sudah_disetujui_tidak_dapat_disetujui_dua_kali()
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);
        await _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), Guid.NewGuid()));

        // Nilai tidak berlipat ganda.
        var setelah = await ReloadFeeAsync(fee.Id);
        Assert.Equal(100_000m, setelah.AdjustmentAmount);
        Assert.Equal(1_100_000m, setelah.FinalAmount);
    }

    // ── Gerbang posisi hilir saat persetujuan (MDF-SAFE-002, E-14) ────────────────────────

    [Fact]
    public async Task Tanpa_jalur_hilir_persetujuan_mengubah_nilai_jasa_dan_tidak_membuat_penyesuaian_utang()
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);

        var response = await _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker);

        Assert.Equal(MdfAdjustmentStatuses.Approved, response.Status);
        var setelah = await ReloadFeeAsync(fee.Id);
        Assert.Equal(100_000m, setelah.AdjustmentAmount);
        Assert.Equal(1_100_000m, setelah.FinalAmount);
        Assert.Equal(0, await _db.FinPayableAdjustments.CountAsync());
    }

    [Fact]
    public async Task Koreksi_pengurangan_yang_membuat_nilai_negatif_ditolak_saat_diajukan()
    {
        var fee = await SeedFeeAsync(gross: 50_000m);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.RequestAdjustmentAsync(
            fee.Id, Request(amount: 60_000m, direction: MdfAdjustmentDirections.Deduction), "key-negatif", _maker));
    }

    // ── H3: koreksi atas hasil jasa yang sudah diklaim Payroll (K5–K7) ─────────────────────

    private async Task<Guid> SeedComponentAsync(string code, string type, bool taxable = true, bool active = true)
    {
        var component = new MstPayrollComponent
        {
            PayrollComponentCategoryId = Guid.NewGuid(),
            PayrollComponentCode = code,
            PayrollComponentName = code,
            ComponentType = type,
            CalculationMethod = "ManualInput",
            IsTaxable = taxable,
            IsActive = active
        };
        _db.MstPayrollComponents.Add(component);
        await _db.SaveChangesAsync();
        return component.Id;
    }

    private async Task<(PrlPayrollRun Run, PrlPayrollVariableInput Claim)> SeedRealClaimAsync(
        Guid feeId, string runStatus, bool isLocked = false, Guid? componentId = null)
    {
        var run = new PrlPayrollRun
        {
            PayrollPeriodId = Guid.NewGuid(),
            RunNumber = $"PR-{Guid.NewGuid():N}"[..14],
            RunStatus = runStatus,
            IsLocked = isLocked,
            PeriodEndDateSnapshot = new DateTime(2027, 1, 31, 0, 0, 0, DateTimeKind.Utc)
        };
        var employee = new PrlPayrollRunEmployee
        {
            PayrollRunId = run.Id,
            WorkforceProfileId = Guid.NewGuid(),
            EmployeePayrollStatus = "Pending",
            EmployeeNameSnapshot = "Penerima Uji"
        };
        var claim = new PrlPayrollVariableInput
        {
            PayrollRunEmployeeId = employee.Id,
            PayrollComponentId = componentId ?? Guid.NewGuid(),
            InputNumber = $"INP-{Guid.NewGuid():N}"[..20],
            InputDate = new DateOnly(2027, 1, 31),
            InputType = "MedicalServiceFee",
            InputStatus = "Approved",
            SourceType = PayrollVariableInputSources.MedicalServiceFee,
            SourceId = feeId,
            Amount = 1_000_000m
        };
        _db.PrlPayrollRuns.Add(run);
        _db.PrlPayrollRunEmployees.Add(employee);
        _db.PrlPayrollVariableInputs.Add(claim);
        await _db.SaveChangesAsync();
        return (run, claim);
    }

    [Theory]
    [InlineData(MdfAdjustmentDirections.Addition, "MEDICAL_SERVICE_FEE", "Earning")]
    [InlineData(MdfAdjustmentDirections.Deduction, "MEDICAL_SERVICE_FEE_CORRECTION", "Deduction")]
    public async Task Klaim_di_run_Calculated_menerima_input_delta_dan_run_mundur_ke_CollectingInput(
        string arah, string kodeKomponen, string tipeKomponen)
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee, request: Request(direction: arah));
        var componentId = await SeedComponentAsync(kodeKomponen, tipeKomponen);
        var (run, claim) = await SeedRealClaimAsync(fee.Id, PayrollRunStatuses.Calculated);

        await _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker);

        var delta = await _db.PrlPayrollVariableInputs.AsNoTracking().SingleAsync(i =>
            i.SourceType == PayrollVariableInputSources.MedicalFeeCorrection && i.SourceId == adjId);
        Assert.Equal(claim.PayrollRunEmployeeId, delta.PayrollRunEmployeeId);
        Assert.Equal(100_000m, delta.Amount);
        Assert.Equal(componentId, delta.PayrollComponentId);
        // Nominal klaim asal tidak pernah diubah (tidak ada penggandaan).
        Assert.Equal(1_000_000m, (await _db.PrlPayrollVariableInputs.AsNoTracking().SingleAsync(i => i.Id == claim.Id)).Amount);
        Assert.Equal(PayrollRunStatuses.CollectingInput, (await _db.PrlPayrollRuns.AsNoTracking().SingleAsync(r => r.Id == run.Id)).RunStatus);
    }

    [Theory]
    [InlineData(PayrollRunStatuses.Submitted, false)]
    [InlineData(PayrollRunStatuses.Cancelled, false)]
    [InlineData(PayrollRunStatuses.Draft, true)]
    public async Task Klaim_di_run_yang_tidak_dapat_diubah_otomatis_ditolak_409_dan_nilai_jasa_tidak_berubah(string statusRun, bool terkunci)
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);
        await SeedComponentAsync("MEDICAL_SERVICE_FEE", "Earning");
        await SeedRealClaimAsync(fee.Id, statusRun, terkunci);

        await Assert.ThrowsAsync<MedicalFeeConflictException>(
            () => _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker));

        Assert.Equal(1_000_000m, (await ReloadFeeAsync(fee.Id)).FinalAmount);
        Assert.Equal(MdfAdjustmentStatuses.Pending, (await _db.MdfServiceFeeAdjustments.AsNoTracking().SingleAsync(a => a.Id == adjId)).Status);
        Assert.Equal(0, await _db.PrlPayrollVariableInputs.CountAsync(i => i.SourceType == PayrollVariableInputSources.MedicalFeeCorrection));
    }

    [Fact]
    public async Task Koreksi_pengurang_tanpa_komponen_potongan_koreksi_ditolak_409()
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee, request: Request(direction: MdfAdjustmentDirections.Deduction));
        await SeedComponentAsync("MEDICAL_SERVICE_FEE", "Earning");
        await SeedRealClaimAsync(fee.Id, PayrollRunStatuses.CollectingInput);

        var ex = await Assert.ThrowsAsync<MedicalFeeConflictException>(
            () => _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker));

        Assert.Contains("MEDICAL_SERVICE_FEE_CORRECTION", ex.Message);
        Assert.Equal(1_000_000m, (await ReloadFeeAsync(fee.Id)).FinalAmount);
    }

    [Fact]
    public async Task Klaim_Payroll_bersamaan_dengan_penyerahan_Finance_adalah_dua_jalur_dan_ditolak_409()
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);
        await SeedComponentAsync("MEDICAL_SERVICE_FEE", "Earning");
        await SeedRealClaimAsync(fee.Id, PayrollRunStatuses.CollectingInput);
        await AddHandoffAsync(fee, MdfFinanceHandoffStatuses.Acknowledged);

        var ex = await Assert.ThrowsAsync<MedicalFeeConflictException>(
            () => _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker));

        Assert.Contains("dua jalur", ex.Message);
    }

    [Fact]
    public async Task Penerapan_koreksi_yang_sama_dua_kali_tidak_membuat_input_kedua()
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);
        await SeedComponentAsync("MEDICAL_SERVICE_FEE", "Earning");
        await SeedRealClaimAsync(fee.Id, PayrollRunStatuses.CollectingInput);
        await _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker);

        var adj = await _db.MdfServiceFeeAdjustments.AsNoTracking().SingleAsync(a => a.Id == adjId);
        var feeTerbaru = await _db.MdfServiceFees.SingleAsync(f => f.Id == fee.Id);
        var penerap = new PayrollMedicalFeeCorrectionService(_db, null!, Options.Create(new PayrollPolicyOptions()));
        await using var tx = await _db.Database.BeginTransactionAsync();
        var ulang = await penerap.ApplyAsync(adj, feeTerbaru, _checker, CancellationToken.None);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        Assert.Equal(PayrollMedicalFeeCorrectionResult.AlreadyApplied, ulang.Outcome);
        Assert.Equal(1, await _db.PrlPayrollVariableInputs.CountAsync(i =>
            i.SourceType == PayrollVariableInputSources.MedicalFeeCorrection && i.SourceId == adjId));
    }

    [Fact]
    public async Task Pembatalan_run_membatalkan_delta_yang_berpasangan_dengan_klaim_run_itu_agar_tidak_terhitung_dua_kali()
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);
        await SeedComponentAsync("MEDICAL_SERVICE_FEE", "Earning");
        var (run, _) = await SeedRealClaimAsync(fee.Id, PayrollRunStatuses.CollectingInput);
        await _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker);

        var penerap = new PayrollMedicalFeeCorrectionService(_db, null!, Options.Create(new PayrollPolicyOptions()));
        var diRunLain = await penerap.CancelPairedCorrectionsOfRunAsync(
            Guid.NewGuid(), "uji", _checker, DateTime.UtcNow, CancellationToken.None);
        var dibatalkan = await penerap.CancelPairedCorrectionsOfRunAsync(run.Id, "uji", _checker, DateTime.UtcNow, CancellationToken.None);
        await _db.SaveChangesAsync();

        Assert.Equal(0, diRunLain);
        Assert.Equal(1, dibatalkan);
        var delta = await _db.PrlPayrollVariableInputs.AsNoTracking().SingleAsync(i =>
            i.SourceType == PayrollVariableInputSources.MedicalFeeCorrection && i.SourceId == adjId);
        Assert.Equal("Cancelled", delta.InputStatus);
        Assert.True(delta.IsCancel);
    }

    [Theory]
    [InlineData("Draft")]
    [InlineData("Submitted")]
    [InlineData("Approved")]
    [InlineData("Applied")]
    // Klaim sengaja menunjuk baris penerima yang tidak ada: jalur Payroll tidak dapat menerapkan koreksi → 409, tanpa perubahan apa pun.
    public async Task Klaim_payroll_aktif_memblokir_persetujuan_dengan_409_dan_nilai_tidak_berubah(string statusKlaim)
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);
        await AddPayrollClaimAsync(fee.Id, statusKlaim);

        await Assert.ThrowsAsync<MedicalFeeConflictException>(
            () => _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker));

        var setelah = await ReloadFeeAsync(fee.Id);
        Assert.Equal(0m, setelah.AdjustmentAmount);
        Assert.Equal(1_000_000m, setelah.FinalAmount);
        var adj = await _db.MdfServiceFeeAdjustments.AsNoTracking().SingleAsync(a => a.Id == adjId);
        Assert.Equal(MdfAdjustmentStatuses.Pending, adj.Status);
    }

    [Theory]
    [InlineData("Cancelled")]
    [InlineData("Rejected")]
    public async Task Klaim_payroll_yang_dibatalkan_atau_ditolak_tidak_memblokir(string statusKlaim)
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);
        await AddPayrollClaimAsync(fee.Id, statusKlaim);

        var response = await _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker);

        Assert.Equal(MdfAdjustmentStatuses.Approved, response.Status);
        Assert.Equal(1_100_000m, (await ReloadFeeAsync(fee.Id)).FinalAmount);
    }

    [Theory]
    [InlineData(MdfFinanceHandoffStatuses.Created)]
    [InlineData(MdfFinanceHandoffStatuses.Failed)]
    public async Task Penyerahan_yang_belum_menjadi_utang_memblokir_persetujuan(string statusPenyerahan)
    {
        var fee = await SeedFeeAsync(status: MdfServiceFeeStatuses.HandedOff);
        var adjId = await RequestAsync(fee);
        await AddHandoffAsync(fee, statusPenyerahan);

        await Assert.ThrowsAsync<MedicalFeeConflictException>(
            () => _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker));

        Assert.Equal(1_000_000m, (await ReloadFeeAsync(fee.Id)).FinalAmount);
    }

    [Fact]
    public async Task Penyerahan_yang_ditarik_tidak_memblokir_selama_fee_belum_berstatus_handedoff()
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);
        await AddHandoffAsync(fee, MdfFinanceHandoffStatuses.Withdrawn);

        var response = await _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker);

        Assert.Equal(MdfAdjustmentStatuses.Approved, response.Status);
    }

    [Fact]
    public async Task Fee_berstatus_handedoff_tanpa_jejak_hilir_memblokir_persetujuan()
    {
        var fee = await SeedFeeAsync(status: MdfServiceFeeStatuses.HandedOff);
        var adjId = await RequestAsync(fee);

        await Assert.ThrowsAsync<MedicalFeeConflictException>(
            () => _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker));
    }

    [Fact]
    public async Task Utang_aktif_tanpa_penyerahan_acknowledged_memblokir_karena_data_tidak_konsisten()
    {
        var fee = await SeedFeeAsync(status: MdfServiceFeeStatuses.HandedOff);
        var adjId = await RequestAsync(fee);
        await AddHandoffAsync(fee, MdfFinanceHandoffStatuses.Created);
        await AddPayableAsync(fee, 1_000_000m);

        await Assert.ThrowsAsync<MedicalFeeConflictException>(
            () => _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker));
    }

    [Fact]
    public async Task Utang_aktif_dengan_penyerahan_acknowledged_membuat_permohonan_penyesuaian_requested_dan_saldo_utang_tidak_berubah()
    {
        var fee = await SeedFeeAsync(status: MdfServiceFeeStatuses.HandedOff);
        var adjId = await RequestAsync(fee);
        await AddHandoffAsync(fee, MdfFinanceHandoffStatuses.Acknowledged);
        var payable = await AddPayableAsync(fee, 1_000_000m);

        await _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker);

        // Nilai fee berubah, dan permohonan penyesuaian utang lahir di transaksi yang sama.
        Assert.Equal(1_100_000m, (await ReloadFeeAsync(fee.Id)).FinalAmount);
        var permohonan = await _db.FinPayableAdjustments.AsNoTracking().SingleAsync();
        Assert.Equal(FinPayableAdjustmentStatuses.Requested, permohonan.Status);
        Assert.Equal(payable.Id, permohonan.MedicalServicePayableId);
        Assert.Equal(adjId, permohonan.MdfServiceFeeAdjustmentId);
        Assert.Equal(100_000m, permohonan.Amount);
        Assert.Equal(_checker, permohonan.RequestedBy);

        // Saldo utang TIDAK berubah sampai Finance menyetujui (maker-checker AP terpisah).
        var utang = await _db.FinMedicalServicePayables.AsNoTracking().SingleAsync(p => p.Id == payable.Id);
        Assert.Equal(1_000_000m, utang.OriginalAmount);
        Assert.Equal(1_000_000m, utang.OutstandingAmount);
        Assert.Equal(0m, utang.AdjustedAmount);
    }

    [Fact]
    public async Task Utang_yang_dibatalkan_tidak_dihitung_sebagai_jalur_hilir()
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);
        await AddPayableAsync(fee, 1_000_000m, FinMedicalServicePayableStatuses.Cancelled);

        var response = await _service.ApproveAdjustmentAsync(fee.Id, adjId, new ApproveAdjustmentRequest(), _checker);

        Assert.Equal(MdfAdjustmentStatuses.Approved, response.Status);
        Assert.Equal(0, await _db.FinPayableAdjustments.CountAsync());
    }

    [Fact]
    public async Task Penolakan_koreksi_tidak_pernah_mengubah_nilai_jasa_atau_membuat_penyesuaian_utang()
    {
        var fee = await SeedFeeAsync();
        var adjId = await RequestAsync(fee);

        var response = await _service.RejectAdjustmentAsync(
            fee.Id, adjId, new RejectAdjustmentRequest { RejectionReason = "Tindakan tidak terbukti pada rekam medis" }, _checker);

        Assert.Equal(MdfAdjustmentStatuses.Rejected, response.Status);
        Assert.Equal(1_000_000m, (await ReloadFeeAsync(fee.Id)).FinalAmount);
        Assert.Equal(0, await _db.FinPayableAdjustments.CountAsync());
    }
}

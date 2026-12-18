using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.DTOs;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Models;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.FeeCalculation.Services;
using QuilvianSystemBackend.Areas.HealthServices.MedicalFeeManagement.MasterData.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Tests.Pharmacy.Infrastructure;

namespace QuilvianSystemBackend.Tests.Pharmacy;

/// <summary>
/// Fase 6 master plan (18 Des 2026): rute pembayaran dan kelayakan HR (HR-BE-01..04). Resolver gagal-tertutup dengan penyebab
/// terstruktur, kategori RS/Luar RS terpisah dari jalur, penilaian ulang idempoten HELD → PAYROLL, dan keputusan manual ke Finance AP.
/// Build dan tes NOT RUN saat ditulis; SQLite dalam memori, FK mati.
/// </summary>
public class MedicalFeePhase6Tests : IDisposable
{
    private readonly TestDatabase _database;
    private readonly ApplicationDbContext _db;
    private readonly MedicalFeePaymentRouteResolver _resolver;
    private readonly MedicalFeeHeldRouteService _service;

    private readonly Guid _aktif = Guid.NewGuid();
    private readonly Guid _berhenti = Guid.NewGuid();
    private readonly Guid _tipeGaji = Guid.NewGuid();
    private readonly Guid _tipeNonGaji = Guid.NewGuid();
    private readonly Guid _sumberRs = Guid.NewGuid();
    private readonly Guid _sumberLuar = Guid.NewGuid();

    private static readonly DateOnly AkhirPeriode = new(2027, 1, 31);
    private static readonly Guid Pelaku = Guid.NewGuid();

    public MedicalFeePhase6Tests()
    {
        _database = TestDatabase.Create();
        _db = _database.CreateContext();
        _resolver = new MedicalFeePaymentRouteResolver(_db);
        _service = new MedicalFeeHeldRouteService(_db, _resolver, NullLogger<MedicalFeeHeldRouteService>.Instance);

        _db.MstEmploymentStatuses.AddRange(
            new MstEmploymentStatus { Id = _aktif, EmploymentStatusCode = "ACTIVE", EmploymentStatusName = "Aktif", IsActiveEmployment = true },
            new MstEmploymentStatus { Id = _berhenti, EmploymentStatusCode = "RESIGNED", EmploymentStatusName = "Berhenti", IsActiveEmployment = false });
        _db.MstEmploymentTypes.AddRange(
            new MstEmploymentType { Id = _tipeGaji, EmploymentTypeCode = "TETAP", EmploymentTypeName = "Tetap", IsPayrollEligible = true },
            new MstEmploymentType { Id = _tipeNonGaji, EmploymentTypeCode = "MITRA", EmploymentTypeName = "Mitra", IsPayrollEligible = false });
        _db.MstWorkerSources.AddRange(
            new MstWorkerSource { Id = _sumberRs, WorkerSourceCode = "RS", WorkerSourceName = "Internal RS", IsExternal = false },
            new MstWorkerSource { Id = _sumberLuar, WorkerSourceCode = "LUAR", WorkerSourceName = "Luar RS", IsExternal = true });
        _db.SaveChanges();
    }

    public void Dispose()
    {
        _db.Dispose();
        _database.Dispose();
    }

    // ── Pembantu data ─────────────────────────────────────────────────────────────────────

    private MstDoctor Dokter(Guid statusId, Guid tipeId, Guid? sumberId, Guid? profil = null, string nama = "dr. Uji")
    {
        var n = Guid.NewGuid().ToString("N")[..6];
        var dokter = new MstDoctor
        {
            WorkforceProfileId = profil ?? Guid.NewGuid(),
            DoctorCode = $"DOK-{n}",
            DoctorNumber = $"DR-{n}",
            FullName = nama,
            WorkforceTypeId = Guid.NewGuid(),
            EmployeeCategoryId = Guid.NewGuid(),
            EmploymentTypeId = tipeId,
            EmploymentStatusId = statusId,
            ProfessionId = Guid.NewGuid(),
            WorkerSourceId = sumberId,
            IsActive = true
        };
        _db.MstDoctors.Add(dokter);
        _db.SaveChanges();
        return dokter;
    }

    private void Kesepakatan(MstDoctor dokter, DateTime? akhirKontrak, string status = MdfSharingAgreementStatuses.Active)
    {
        var kontrak = new WfpContractHistory
        {
            WorkforceProfileId = dokter.WorkforceProfileId,
            ContractTypeId = Guid.NewGuid(),
            ContractNumber = $"CTR-{Guid.NewGuid():N}"[..14],
            HistoryType = "Initial",
            ContractStatus = "Active",
            StartDate = new DateTime(2026, 1, 1),
            EndDate = akhirKontrak,
            IsActive = true
        };
        _db.WfpContractHistories.Add(kontrak);
        _db.MdfSharingAgreements.Add(new MdfSharingAgreement
        {
            AgreementNumber = $"AGR-{Guid.NewGuid():N}"[..14],
            SourceContractHistoryId = kontrak.Id,
            PayeeType = MdfPayeeTypes.Doctor,
            PayeeReferenceId = dokter.Id,
            EffectiveStart = new DateOnly(2026, 1, 1),
            Status = status
        });
        _db.SaveChanges();
    }

    private void ProfilPayrollAktif(Guid profil, bool aktif = true)
    {
        _db.PrlPayrolls.Add(new PrlPayroll
        {
            WorkforceProfileId = profil,
            PayrollStatus = aktif ? "Active" : "Suspended",
            IsPayrollEligible = true,
            IsActive = true
        });
        _db.SaveChanges();
    }

    private async Task<MdfServiceFee> HasilJasaDitahanAsync(MstDoctor dokter, string? sebab = MdfRouteCauses.HospitalNonPayrollType)
    {
        var periode = await _db.MdfFeePeriods.FirstOrDefaultAsync(p => p.PeriodCode == "2027-01");
        if (periode is null)
        {
            periode = new MdfFeePeriod { PeriodCode = "2027-01", PeriodStart = new DateOnly(2027, 1, 1), PeriodEnd = AkhirPeriode };
            _db.MdfFeePeriods.Add(periode);
        }

        var fee = new MdfServiceFee
        {
            FeeNumber = $"SF-{Guid.NewGuid():N}"[..20],
            PeriodId = periode.Id,
            PayeeType = MdfPayeeTypes.Doctor,
            PayeeReferenceId = dokter.Id,
            GrossAmount = 300_000m,
            FinalAmount = 300_000m,
            Status = MdfServiceFeeStatuses.Approved,
            PaymentRoute = MdfPaymentRoutes.Held,
            PaymentRouteCause = sebab,
            PaymentRouteReason = "Ditahan untuk uji",
            CalculatedAt = DateTime.UtcNow
        };
        _db.MdfServiceFees.Add(fee);
        await _db.SaveChangesAsync();
        return fee;
    }

    private async Task<MedicalFeePaymentRouteResult> JalurAsync(MstDoctor dokter)
    {
        var hasil = await _resolver.ResolveAsync(
            new[] { new MedicalFeePaymentRouteRequest(Guid.NewGuid(), MdfPayeeTypes.Doctor, dokter.Id, AkhirPeriode) });
        return hasil.Values.Single();
    }

    // ── HR-BE-01/03: resolver fail-closed + kategori terpisah ─────────────────────────────

    [Fact]
    public async Task Dokter_rs_dengan_tipe_tanpa_payroll_ditahan_bukan_dibayar_finance()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberRs);

        var hasil = await JalurAsync(dokter);

        Assert.Equal(MdfPaymentRoutes.Held, hasil.PaymentRoute);
        Assert.Equal(MdfRouteCauses.HospitalNonPayrollType, hasil.Cause);
        Assert.Equal(MdfDoctorCategories.Hospital, hasil.AdministrativeDoctorCategory);
    }

    [Fact]
    public async Task Dokter_luar_rs_dengan_kesepakatan_dan_kontrak_berlaku_dibayar_finance()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberLuar);
        Kesepakatan(dokter, new DateTime(2027, 12, 31));

        var hasil = await JalurAsync(dokter);

        Assert.Equal(MdfPaymentRoutes.FinanceAp, hasil.PaymentRoute);
        Assert.Equal(MdfRouteCauses.ExternalDoctorValidated, hasil.Cause);
        Assert.Equal(MdfDoctorCategories.External, hasil.AdministrativeDoctorCategory);
        Assert.Equal(false, hasil.PayrollEligibleAtPeriodEnd);
    }

    [Fact]
    public async Task Dokter_luar_rs_tanpa_kesepakatan_ditahan()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberLuar);

        var hasil = await JalurAsync(dokter);

        Assert.Equal(MdfPaymentRoutes.Held, hasil.PaymentRoute);
        Assert.Equal(MdfRouteCauses.ExternalContractInvalid, hasil.Cause);
    }

    [Fact]
    public async Task Dokter_luar_rs_dengan_kontrak_berakhir_sebelum_akhir_periode_ditahan()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberLuar);
        Kesepakatan(dokter, new DateTime(2027, 1, 15));

        var hasil = await JalurAsync(dokter);

        Assert.Equal(MdfPaymentRoutes.Held, hasil.PaymentRoute);
        Assert.Equal(MdfRouteCauses.ExternalContractInvalid, hasil.Cause);
    }

    [Fact]
    public async Task Kesepakatan_yang_tidak_aktif_tidak_dihitung_sah()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberLuar);
        Kesepakatan(dokter, new DateTime(2027, 12, 31), MdfSharingAgreementStatuses.Draft);

        var hasil = await JalurAsync(dokter);

        Assert.Equal(MdfPaymentRoutes.Held, hasil.PaymentRoute);
    }

    [Fact]
    public async Task Dokter_tanpa_sumber_tenaga_kerja_tidak_dianggap_dokter_luar()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, null);
        Kesepakatan(dokter, new DateTime(2027, 12, 31));

        var hasil = await JalurAsync(dokter);

        Assert.Equal(MdfPaymentRoutes.Held, hasil.PaymentRoute);
        Assert.Equal(MdfRouteCauses.CategoryUnclassified, hasil.Cause);
        Assert.Equal(MdfDoctorCategories.Unclassified, hasil.AdministrativeDoctorCategory);
    }

    [Fact]
    public async Task Status_tidak_aktif_tetap_dibayar_finance()
    {
        var dokter = Dokter(_berhenti, _tipeNonGaji, _sumberLuar);

        var hasil = await JalurAsync(dokter);

        Assert.Equal(MdfPaymentRoutes.FinanceAp, hasil.PaymentRoute);
        Assert.Equal(MdfRouteCauses.NotEmployee, hasil.Cause);
    }

    [Fact]
    public async Task Tipe_berhak_payroll_dengan_profil_aktif_menuju_payroll()
    {
        var dokter = Dokter(_aktif, _tipeGaji, _sumberRs);
        ProfilPayrollAktif(dokter.WorkforceProfileId);

        var hasil = await JalurAsync(dokter);

        Assert.Equal(MdfPaymentRoutes.Payroll, hasil.PaymentRoute);
        Assert.Equal(MdfRouteCauses.PayrollActive, hasil.Cause);
    }

    [Fact]
    public async Task Tipe_berhak_payroll_tanpa_profil_aktif_ditahan_dengan_penyebab_payroll()
    {
        var dokter = Dokter(_aktif, _tipeGaji, _sumberRs);
        ProfilPayrollAktif(dokter.WorkforceProfileId, aktif: false);

        var hasil = await JalurAsync(dokter);

        Assert.Equal(MdfPaymentRoutes.Held, hasil.PaymentRoute);
        Assert.Equal(MdfRouteCauses.PayrollProfileInactive, hasil.Cause);
        Assert.Equal("Payroll", MdfRouteCauses.OwnerOf(hasil.Cause));
    }

    [Fact]
    public async Task Penerima_tidak_ditemukan_ditahan()
    {
        var hasil = await _resolver.ResolveAsync(
            new[] { new MedicalFeePaymentRouteRequest(Guid.NewGuid(), MdfPayeeTypes.Doctor, Guid.NewGuid(), AkhirPeriode) });

        var jalur = hasil.Values.Single();
        Assert.Equal(MdfPaymentRoutes.Held, jalur.PaymentRoute);
        Assert.Equal(MdfRouteCauses.PersonNotFound, jalur.Cause);
    }

    // ── HR-BE-02: konflik identitas ───────────────────────────────────────────────────────
    // Catatan: MstDoctor.WorkforceProfileId dijaga indeks unik (MstDoctorConfiguration), sehingga dua baris dokter untuk satu
    // profil tidak dapat disemai di basis uji. Pemeriksaan di resolver adalah pertahanan berlapis bila indeks itu hilang/dilonggarkan.

    [Fact]
    public void Pemilik_tindakan_dan_label_kategori_terdefinisi()
    {
        Assert.Equal("HR", MdfRouteCauses.OwnerOf(MdfRouteCauses.IdentityIncomplete));
        Assert.Equal("Payroll", MdfRouteCauses.OwnerOf(MdfRouteCauses.PayrollProfileInactive));
        Assert.Equal("HR + Finance", MdfRouteCauses.OwnerOf(MdfRouteCauses.HospitalNonPayrollType));
        Assert.Equal(string.Empty, MdfRouteCauses.OwnerOf(null));
        Assert.NotEqual(MdfDoctorCategories.Label(MdfDoctorCategories.Hospital), MdfDoctorCategories.Label(MdfDoctorCategories.External));
    }

    // ── HR-BE-04: penilaian ulang idempoten ───────────────────────────────────────────────

    [Fact]
    public async Task Penilaian_ulang_memindahkan_ke_payroll_setelah_profil_aktif_dan_aman_diulang()
    {
        var dokter = Dokter(_aktif, _tipeGaji, _sumberRs);
        var fee = await HasilJasaDitahanAsync(dokter, MdfRouteCauses.PayrollProfileInactive);
        ProfilPayrollAktif(dokter.WorkforceProfileId);

        var coba = await _service.ReassessAsync(new HeldRouteReassessRequest { DryRun = true }, Pelaku);
        Assert.Equal(1, coba.MovedToPayrollCount);
        _db.ChangeTracker.Clear();
        Assert.Equal(MdfPaymentRoutes.Held, (await _db.MdfServiceFees.AsNoTracking().SingleAsync(f => f.Id == fee.Id)).PaymentRoute);

        var nyata = await _service.ReassessAsync(new HeldRouteReassessRequest { DryRun = false }, Pelaku);
        Assert.Equal(1, nyata.MovedToPayrollCount);
        _db.ChangeTracker.Clear();
        var tersimpan = await _db.MdfServiceFees.AsNoTracking().SingleAsync(f => f.Id == fee.Id);
        Assert.Equal(MdfPaymentRoutes.Payroll, tersimpan.PaymentRoute);
        Assert.Equal(MdfRouteCauses.PayrollActive, tersimpan.PaymentRouteCause);
        Assert.Equal(MdfServiceFeeStatuses.Approved, tersimpan.Status);

        // Putaran kedua: tidak ada lagi hasil jasa Ditahan; tidak ada perubahan.
        var ulang = await _service.ReassessAsync(new HeldRouteReassessRequest { DryRun = false }, Pelaku);
        Assert.Equal(0, ulang.EvaluatedCount);
        Assert.Equal(0, ulang.MovedToPayrollCount);
    }

    [Fact]
    public async Task Penilaian_ulang_tidak_pernah_memindahkan_ke_finance_hanya_mengusulkan()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberLuar);
        var fee = await HasilJasaDitahanAsync(dokter, MdfRouteCauses.ExternalContractInvalid);
        Kesepakatan(dokter, new DateTime(2027, 12, 31));

        var hasil = await _service.ReassessAsync(new HeldRouteReassessRequest { DryRun = false }, Pelaku);

        Assert.Equal(1, hasil.SuggestFinanceApCount);
        _db.ChangeTracker.Clear();
        var tersimpan = await _db.MdfServiceFees.AsNoTracking().SingleAsync(f => f.Id == fee.Id);
        Assert.Equal(MdfPaymentRoutes.Held, tersimpan.PaymentRoute);
        Assert.False(await _db.MdfFinanceHandoffs.AnyAsync());
    }

    [Fact]
    public async Task Penilaian_ulang_tanpa_perubahan_data_tidak_mengubah_apa_pun()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberRs);
        var fee = await HasilJasaDitahanAsync(dokter);
        var rute = (await _resolver.ResolveAsync(
            new[] { new MedicalFeePaymentRouteRequest(fee.Id, MdfPayeeTypes.Doctor, dokter.Id, AkhirPeriode) })).Values.Single();
        // Selaraskan data tersimpan dengan penilaian saat ini supaya hasilnya benar-benar "tidak berubah".
        rute.ApplyTo(fee, DateTime.UtcNow);
        await _db.SaveChangesAsync();
        var versiAwal = fee.RowVersion;

        var hasil = await _service.ReassessAsync(new HeldRouteReassessRequest { DryRun = false }, Pelaku);

        Assert.Equal(1, hasil.UnchangedCount);
        _db.ChangeTracker.Clear();
        Assert.Equal(versiAwal, (await _db.MdfServiceFees.AsNoTracking().SingleAsync(f => f.Id == fee.Id)).RowVersion);
    }

    [Fact]
    public async Task Hasil_jasa_dengan_klaim_payroll_aktif_dilewati()
    {
        var dokter = Dokter(_aktif, _tipeGaji, _sumberRs);
        var fee = await HasilJasaDitahanAsync(dokter, MdfRouteCauses.PayrollProfileInactive);
        ProfilPayrollAktif(dokter.WorkforceProfileId);
        _db.PrlPayrollVariableInputs.Add(new PrlPayrollVariableInput
        {
            PayrollRunEmployeeId = Guid.NewGuid(),
            PayrollComponentId = Guid.NewGuid(),
            InputNumber = "INP-UJI-1",
            InputStatus = "Approved",
            SourceType = PayrollVariableInputSources.MedicalServiceFee,
            SourceId = fee.Id
        });
        await _db.SaveChangesAsync();

        var hasil = await _service.ReassessAsync(new HeldRouteReassessRequest { DryRun = false }, Pelaku);

        Assert.Equal(1, hasil.SkippedCount);
        Assert.Equal(0, hasil.MovedToPayrollCount);
        _db.ChangeTracker.Clear();
        Assert.Equal(MdfPaymentRoutes.Held, (await _db.MdfServiceFees.AsNoTracking().SingleAsync(f => f.Id == fee.Id)).PaymentRoute);
    }

    [Fact]
    public async Task Hasil_jasa_dengan_penyerahan_finance_aktif_dilewati()
    {
        var dokter = Dokter(_aktif, _tipeGaji, _sumberRs);
        var fee = await HasilJasaDitahanAsync(dokter, MdfRouteCauses.PayrollProfileInactive);
        ProfilPayrollAktif(dokter.WorkforceProfileId);
        _db.MdfFinanceHandoffs.Add(PenyerahanBaru(fee, MdfFinanceHandoffStatuses.Created));
        await _db.SaveChangesAsync();

        var hasil = await _service.ReassessAsync(new HeldRouteReassessRequest { DryRun = false }, Pelaku);

        Assert.Equal(1, hasil.SkippedCount);
        Assert.Equal(0, hasil.MovedToPayrollCount);
    }

    private static MdfFinanceHandoff PenyerahanBaru(MdfServiceFee fee, string status) => new()
    {
        ServiceFeeId = fee.Id,
        PayeeType = fee.PayeeType,
        PayeeReferenceId = fee.PayeeReferenceId,
        PeriodCode = "2027-01",
        GrossAmount = fee.FinalAmount,
        Status = status,
        WithdrawnAt = status == MdfFinanceHandoffStatuses.Withdrawn ? DateTime.UtcNow : null,
        WithdrawnBy = status == MdfFinanceHandoffStatuses.Withdrawn ? Pelaku : null,
        WithdrawReason = status == MdfFinanceHandoffStatuses.Withdrawn ? "Ditarik untuk uji pengalihan" : null
    };

    // ── Keputusan manual ke Finance AP ────────────────────────────────────────────────────

    [Fact]
    public async Task Keputusan_manual_membuat_penyerahan_dan_menandai_pemutus()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberRs);
        var fee = await HasilJasaDitahanAsync(dokter);

        var hasil = await _service.DecideFinanceApAsync(fee.Id,
            new HeldRouteDecisionRequest { Route = MdfPaymentRoutes.FinanceAp, Reason = "Disetujui direksi untuk dokter mitra", ExpectedRowVersion = fee.RowVersion },
            Pelaku);

        Assert.Equal(MdfServiceFeeStatuses.HandedOff, hasil.FeeStatus);
        _db.ChangeTracker.Clear();
        var tersimpan = await _db.MdfServiceFees.AsNoTracking().SingleAsync(f => f.Id == fee.Id);
        Assert.Equal(MdfPaymentRoutes.FinanceAp, tersimpan.PaymentRoute);
        Assert.Equal(MdfRouteCauses.OwnerDecision, tersimpan.PaymentRouteCause);
        Assert.Equal(Pelaku, tersimpan.PaymentRouteDecidedBy);
        var penyerahan = await _db.MdfFinanceHandoffs.AsNoTracking().SingleAsync(h => h.ServiceFeeId == fee.Id);
        Assert.Equal(MdfFinanceHandoffStatuses.Created, penyerahan.Status);
        Assert.Equal(300_000m, penyerahan.GrossAmount);
        Assert.Equal(hasil.HandoffId, penyerahan.Id);
    }

    [Fact]
    public async Task Keputusan_manual_menghidupkan_lagi_penyerahan_withdrawn_dengan_kunci_yang_sama()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberRs);
        var fee = await HasilJasaDitahanAsync(dokter);
        var lama = PenyerahanBaru(fee, MdfFinanceHandoffStatuses.Withdrawn);
        _db.MdfFinanceHandoffs.Add(lama);
        await _db.SaveChangesAsync();
        var kunci = lama.HandoffKey;

        var hasil = await _service.DecideFinanceApAsync(fee.Id,
            new HeldRouteDecisionRequest { Route = MdfPaymentRoutes.FinanceAp, Reason = "Keputusan pemilik setelah pengalihan" },
            Pelaku);

        _db.ChangeTracker.Clear();
        var semua = await _db.MdfFinanceHandoffs.AsNoTracking().Where(h => h.ServiceFeeId == fee.Id).ToListAsync();
        var satu = Assert.Single(semua);
        Assert.Equal(lama.Id, hasil.HandoffId);
        Assert.Equal(kunci, satu.HandoffKey);
        Assert.Equal(MdfFinanceHandoffStatuses.Created, satu.Status);
        Assert.Null(satu.WithdrawnAt);
        Assert.Null(satu.WithdrawReason);
    }

    [Fact]
    public async Task Keputusan_manual_ditolak_bila_sudah_diklaim_payroll()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberRs);
        var fee = await HasilJasaDitahanAsync(dokter);
        _db.PrlPayrollVariableInputs.Add(new PrlPayrollVariableInput
        {
            PayrollRunEmployeeId = Guid.NewGuid(),
            PayrollComponentId = Guid.NewGuid(),
            InputNumber = "INP-UJI-2",
            InputStatus = "Draft",
            SourceType = PayrollVariableInputSources.MedicalServiceFee,
            SourceId = fee.Id
        });
        await _db.SaveChangesAsync();

        await Assert.ThrowsAsync<MedicalFeeHeldRouteConflictException>(() => _service.DecideFinanceApAsync(fee.Id,
            new HeldRouteDecisionRequest { Route = MdfPaymentRoutes.FinanceAp, Reason = "Alasan yang cukup panjang" }, Pelaku));

        _db.ChangeTracker.Clear();
        Assert.Equal(MdfPaymentRoutes.Held, (await _db.MdfServiceFees.AsNoTracking().SingleAsync(f => f.Id == fee.Id)).PaymentRoute);
        Assert.False(await _db.MdfFinanceHandoffs.AnyAsync());
    }

    [Fact]
    public async Task Klaim_payroll_yang_dibatalkan_tidak_menghalangi_keputusan()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberRs);
        var fee = await HasilJasaDitahanAsync(dokter);
        _db.PrlPayrollVariableInputs.Add(new PrlPayrollVariableInput
        {
            PayrollRunEmployeeId = Guid.NewGuid(),
            PayrollComponentId = Guid.NewGuid(),
            InputNumber = "INP-UJI-3",
            InputStatus = "Cancelled",
            SourceType = PayrollVariableInputSources.MedicalServiceFee,
            SourceId = fee.Id
        });
        await _db.SaveChangesAsync();

        var hasil = await _service.DecideFinanceApAsync(fee.Id,
            new HeldRouteDecisionRequest { Route = MdfPaymentRoutes.FinanceAp, Reason = "Klaim lama sudah dibatalkan" }, Pelaku);

        Assert.Equal(MdfServiceFeeStatuses.HandedOff, hasil.FeeStatus);
    }

    [Fact]
    public async Task Keputusan_manual_ditolak_untuk_alasan_pendek_jalur_selain_finance_dan_versi_usang()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberRs);
        var fee = await HasilJasaDitahanAsync(dokter);

        await Assert.ThrowsAsync<ArgumentException>(() => _service.DecideFinanceApAsync(fee.Id,
            new HeldRouteDecisionRequest { Route = MdfPaymentRoutes.FinanceAp, Reason = "singkat" }, Pelaku));
        await Assert.ThrowsAsync<ArgumentException>(() => _service.DecideFinanceApAsync(fee.Id,
            new HeldRouteDecisionRequest { Route = MdfPaymentRoutes.Payroll, Reason = "Alasan yang cukup panjang" }, Pelaku));
        await Assert.ThrowsAsync<MedicalFeeHeldRouteConflictException>(() => _service.DecideFinanceApAsync(fee.Id,
            new HeldRouteDecisionRequest { Route = MdfPaymentRoutes.FinanceAp, Reason = "Alasan yang cukup panjang", ExpectedRowVersion = Guid.NewGuid() }, Pelaku));

        _db.ChangeTracker.Clear();
        Assert.Equal(MdfPaymentRoutes.Held, (await _db.MdfServiceFees.AsNoTracking().SingleAsync(f => f.Id == fee.Id)).PaymentRoute);
    }

    [Fact]
    public async Task Keputusan_manual_kedua_pada_hasil_jasa_yang_sama_ditolak()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberRs);
        var fee = await HasilJasaDitahanAsync(dokter);
        var permintaan = new HeldRouteDecisionRequest { Route = MdfPaymentRoutes.FinanceAp, Reason = "Alasan yang cukup panjang" };

        await _service.DecideFinanceApAsync(fee.Id, permintaan, Pelaku);

        await Assert.ThrowsAsync<MedicalFeeHeldRouteConflictException>(() => _service.DecideFinanceApAsync(fee.Id, permintaan, Pelaku));
        _db.ChangeTracker.Clear();
        Assert.Single(await _db.MdfFinanceHandoffs.AsNoTracking().ToListAsync());
    }

    [Fact]
    public async Task Keputusan_manual_pada_hasil_jasa_tak_dikenal_menghasilkan_not_found()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DecideFinanceApAsync(Guid.NewGuid(),
            new HeldRouteDecisionRequest { Route = MdfPaymentRoutes.FinanceAp, Reason = "Alasan yang cukup panjang" }, Pelaku));
    }

    // ── Daftar kesiapan ───────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Daftar_kesiapan_memuat_penyebab_pemilik_dan_aksi_tanpa_identitas_pribadi()
    {
        var dokter = Dokter(_aktif, _tipeGaji, _sumberRs, nama: "dr. Rani");
        var fee = await HasilJasaDitahanAsync(dokter, MdfRouteCauses.PayrollProfileInactive);
        ProfilPayrollAktif(dokter.WorkforceProfileId);

        var halaman = await _service.GetPagedAsync(new HeldRouteListQuery());

        var baris = Assert.Single(halaman.Items);
        Assert.Equal(fee.Id, baris.ServiceFeeId);
        Assert.Equal("dr. Rani", baris.PayeeName);
        Assert.Equal(MdfRouteCauses.PayrollProfileInactive, baris.StoredCause);
        Assert.Equal("Payroll", baris.Owner);
        Assert.Equal(MdfPaymentRoutes.Payroll, baris.CurrentRoute);
        Assert.True(baris.HasChangedSinceDetermined);
        Assert.Equal(HeldRouteActions.ReassessToPayroll, baris.SuggestedAction);
        Assert.Equal("Aktif", baris.EmploymentStatusName);
        Assert.Equal("Tetap", baris.EmploymentTypeName);
        Assert.True(baris.CanReassess);
        Assert.True(baris.CanDecideFinanceAp);

        // HR-FE-02: bentuk respons tidak punya kolom identitas pribadi atau pajak.
        var nama = typeof(HeldRouteItemResponse).GetProperties().Select(p => p.Name).ToList();
        Assert.DoesNotContain(nama, n => n.Contains("Nip", StringComparison.OrdinalIgnoreCase)
            || n.Contains("Npwp", StringComparison.OrdinalIgnoreCase)
            || n.Contains("Identity", StringComparison.OrdinalIgnoreCase)
            || n.Contains("Tax", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Daftar_kesiapan_hanya_memuat_hasil_jasa_ditahan_dan_menyaring_per_penyebab()
    {
        var a = Dokter(_aktif, _tipeNonGaji, _sumberRs);
        var b = Dokter(_aktif, _tipeNonGaji, null);
        await HasilJasaDitahanAsync(a, MdfRouteCauses.HospitalNonPayrollType);
        await HasilJasaDitahanAsync(b, MdfRouteCauses.CategoryUnclassified);
        var c = Dokter(_aktif, _tipeGaji, _sumberRs);
        var payroll = await HasilJasaDitahanAsync(c);
        payroll.PaymentRoute = MdfPaymentRoutes.Payroll;
        await _db.SaveChangesAsync();

        var semua = await _service.GetPagedAsync(new HeldRouteListQuery());
        var tersaring = await _service.GetPagedAsync(new HeldRouteListQuery { Cause = MdfRouteCauses.CategoryUnclassified });

        Assert.Equal(2, semua.TotalData);
        Assert.Single(tersaring.Items);
        Assert.Equal(MdfRouteCauses.CategoryUnclassified, tersaring.Items[0].StoredCause);
    }

    [Fact]
    public async Task Daftar_kesiapan_menandai_hasil_jasa_yang_terkunci_penyerahan()
    {
        var dokter = Dokter(_aktif, _tipeNonGaji, _sumberRs);
        var fee = await HasilJasaDitahanAsync(dokter);
        _db.MdfFinanceHandoffs.Add(PenyerahanBaru(fee, MdfFinanceHandoffStatuses.Failed));
        await _db.SaveChangesAsync();

        var baris = Assert.Single((await _service.GetPagedAsync(new HeldRouteListQuery())).Items);

        Assert.True(baris.IsBlocked);
        Assert.False(baris.CanReassess);
        Assert.False(baris.CanDecideFinanceAp);
        Assert.Equal(HeldRouteActions.Blocked, baris.SuggestedAction);
    }
}

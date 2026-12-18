using System.Text.Json;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Enums.HumanResource;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.EmployeeRelationManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.HrServiceManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.OccupationalHealthManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.PerformanceManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Responses;
using QuilvianSystemBackend.Services.Security;
using QuilvianSystemBackend.Shared.HumanResource.Helpers;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.CompetencyAndCredential.Models;namespace QuilvianSystemBackend.Tests.HumanResource;

internal static class PelindungUji
{
    public static ISensitiveTextProtector Buat() => new SensitiveTextProtector(new EphemeralDataProtectionProvider());
}

internal sealed class PemberitahuTiruan : IEmployeeRelationNotifier
{
    public List<(string Tujuan, HrdNotificationRequest Isi)> Terkirim { get; } = new();
    public Task NotifyEmployeeAsync(Guid employeeId, HrdNotificationRequest request, CancellationToken ct = default) { Terkirim.Add(($"pegawai:{employeeId}", request)); return Task.CompletedTask; }
    public Task NotifyUserAsync(Guid userId, HrdNotificationRequest request, CancellationToken ct = default) { Terkirim.Add(($"akun:{userId}", request)); return Task.CompletedTask; }
    public Task NotifyPermissionHoldersAsync(string c, string a, HrdNotificationRequest request, CancellationToken ct = default) { Terkirim.Add(($"{c}:{a}", request)); return Task.CompletedTask; }
}

internal sealed class PusatPemberitahuanTiruan(int penerima, bool gagal = false) : IHrdNotificationService
{
    public List<(string Hak, HrdNotificationRequest Isi)> Terkirim { get; } = new();
    private Task<int> Kirim(string hak, HrdNotificationRequest r)
    {
        if (gagal) throw new InvalidOperationException("hub mati");
        Terkirim.Add((hak, r));
        return Task.FromResult(penerima);
    }
    public Task<int> NotifyUserAsync(Guid u, HrdNotificationRequest r, CancellationToken ct = default) => Kirim("akun", r);
    public Task<int> NotifyUsersAsync(IEnumerable<Guid> u, HrdNotificationRequest r, CancellationToken ct = default) => Kirim("akun", r);
    public Task<int> NotifyWorkforceProfileAsync(Guid w, HrdNotificationRequest r, CancellationToken ct = default) => Kirim("profil", r);
    public Task<int> NotifyEmployeeAsync(Guid e, HrdNotificationRequest r, CancellationToken ct = default) => Kirim("pegawai", r);
    public Task<int> NotifyPermissionHoldersAsync(string c, string a, HrdNotificationRequest r, CancellationToken ct = default) => Kirim($"{c}:{a}", r);
    public Task<PagedResult<HrdNotificationDto>> GetMyNotificationsAsync(Guid u, bool? n, string? c, int p, int s, CancellationToken ct = default) => throw new NotSupportedException();
    public Task<HrdNotificationUnreadCountDto> GetUnreadCountAsync(Guid u, CancellationToken ct = default) => throw new NotSupportedException();
    public Task<HrdNotificationMarkReadResultDto> MarkReadAsync(Guid u, Guid n, CancellationToken ct = default) => throw new NotSupportedException();
    public Task<HrdNotificationMarkReadResultDto> MarkAllReadAsync(Guid u, CancellationToken ct = default) => throw new NotSupportedException();
}

// PLAN-REPAIR-051 (16 Des 2026) — uji create Tata Kelola & Kepatuhan. Nomor M mengikuti register plan-repair.
public sealed class GovernanceComplianceRulesTests : IDisposable
{
    private static DateTime Tgl(int tahun, int bulan, int hari) => new(tahun, bulan, hari, 0, 0, 0, DateTimeKind.Utc);
    private const string Petugas = "uji@rsmmc.local";

    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly ISensitiveTextProtector _pelindung = PelindungUji.Buat();
    private readonly PemberitahuTiruan _pemberitahu = new();
    private int _urut;
    private readonly Guid _unit = Guid.NewGuid();
    private readonly (Guid Pegawai, Guid Profil) _novi;
    private readonly (Guid Pegawai, Guid Profil) _bima;
    private readonly (Guid Pegawai, Guid Profil) _hartini;
    private readonly (Guid Pegawai, Guid Profil) _endang;

    private sealed class PabrikKonteks(TestDatabase db) : IDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext() => db.CreateContext();
    }

    public GovernanceComplianceRulesTests()
    {
        using var ctx = _db.CreateContext();
        _novi = Karyawan(ctx, "Novi Ariyanti, A.Md.Kep.");
        _bima = Karyawan(ctx, "Bima Uji");
        _hartini = Karyawan(ctx, "Hartini Sulistyowati, S.Psi., M.M.");
        _endang = Karyawan(ctx, "Ns. Endang Purwanti, S.Kep.");
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    private (Guid, Guid) Karyawan(ApplicationDbContext ctx, string nama)
    {
        var n = ++_urut;
        if (n == 1) ctx.MstDepartments.Add(new MstDepartment { Id = _unit, DepartmentCode = "DEP-001", DepartmentName = "Rawat Inap", IsActive = true });
        var profil = new MstWorkforceProfile { ProfileCode = $"WFP-{n:000}", DisplayName = nama, PrimaryDepartmentId = _unit, IsActive = true };
        ctx.Set<MstWorkforceProfile>().Add(profil);
        var e = new MstEmployee
        {
            WorkforceProfileId = profil.Id, EmployeeCode = $"EMP-{n:000}", EmployeeNumber = $"NIP-{n:000}", FullName = nama, IdentityType = "KTP",
            IdentityNumber = $"3171{n:000000000000}", Email = $"k{n}@uji.local", BirthDate = Tgl(1990, 1, 1), JoinDate = Tgl(2020, 1, 1),
            PrimaryDepartmentId = _unit, PrimaryPositionId = Guid.NewGuid(), WorkforceTypeId = Guid.NewGuid(), EmployeeCategoryId = Guid.NewGuid(),
            EmploymentTypeId = Guid.NewGuid(), EmploymentStatusId = Guid.NewGuid(), IsActive = true,
        };
        ctx.MstEmployees.Add(e);
        return (e.Id, e.WorkforceProfileId);
    }

    private NumberSeriesAllocator Nomor() => new(new PabrikKonteks(_db));
    private EmployeeRelationUnitOfWork Uow() => new(_db.CreateContext());
    private OccupationalHealthUnitOfWork UowK3() => new(_db.CreateContext());
    private DisciplinaryIncidentService Insiden() => new(Uow(), Nomor());
    private DisciplinaryInvestigationService Bap() => new(Uow(), Nomor());
    private DisciplinarySanctionService Sp() => new(Uow(), Nomor(), _pemberitahu);
    private DisciplinarySuspensionService Skors() => new(Uow(), Nomor());
    private EmployeeGrievanceService Keluhan() => new(Uow(), Nomor(), _pemberitahu);
    private WhistleblowerCaseService Rahasia() => new(Uow(), Nomor(), _pelindung, _pemberitahu);
    private NeedleStickEmergencyService Jarum(IHrdNotificationService? pusat = null) => new(UowK3(), _pelindung, pusat ?? new PusatPemberitahuanTiruan(1), NullLogger<NeedleStickEmergencyService>.Instance);
    private OccupationalExposureService Serologi() => new(UowK3(), Nomor(), _pelindung);

    // ---------- M1: enkripsi ----------
    [Fact]
    public void M1_CatatanKlinis_TidakTersimpanSebagaiTeksBiasa_DanTeksLamaTetapTerbaca()
    {
        var simpan = _pelindung.ProtectClinical("HIV reaktif");
        Assert.StartsWith(SensitiveTextProtector.StoredPrefix, simpan);
        Assert.DoesNotContain("HIV", simpan);
        Assert.Equal("HIV reaktif", _pelindung.UnprotectClinical(simpan));
        Assert.Equal("catatan lama", _pelindung.UnprotectClinical("catatan lama"));
        Assert.Null(_pelindung.ProtectClinical("   "));
        // Kunci berbeda → tidak terbaca, bukan galat dan bukan teks asli.
        Assert.Equal(SensitiveTextProtector.UnreadableText, PelindungUji.Buat().UnprotectClinical(simpan));
        Assert.Throws<InvalidOperationException>(() => _pelindung.ProtectClinical(new string('x', 4000)));
    }

    // ---------- M2: MCU ----------
    private async Task<Guid> JadwalMcu(string risiko = "Radiation") => (await new MedicalExaminationService(UowK3(), _pelindung).ScheduleMcuAsync(
        new ScheduleMcuRequestDto { EmployeeId = _novi.Pegawai, ExaminationDate = DateTime.UtcNow, RiskProfile = risiko }, Guid.NewGuid())).Id;

    [Fact]
    public async Task M2_HasilMcuPanjang_TersimpanTerenkripsi_DanTidakBisaDiisiDuaKali()
    {
        var id = await JadwalMcu();
        var hasil = new RecordMcuResultsRequestDto { PhysicalFindingsEncrypted = new string('a', 700), LabResultsEncrypted = "Hb 13", ThoraxXrayFindingsEncrypted = "Normal", FitnessConclusion = "FitWithRestriction", AdministrativeNotes = "Kontrol 6 bulan" };
        await new MedicalExaminationService(UowK3(), _pelindung).RecordMcuResultsAsync(id, hasil, Guid.NewGuid());

        using var ctx = _db.CreateContext();
        var mcu = ctx.TrxEmployeeMedicalExaminations.Single();
        var laik = ctx.TrxEmployeeFitnessToWorks.Single();
        Assert.Equal(laik.AssessmentNumber, mcu.ClinicalRecordReference);
        Assert.True(mcu.ClinicalRecordReference!.Length <= 200);
        Assert.StartsWith(SensitiveTextProtector.StoredPrefix, laik.ClinicalBasisRestricted);
        Assert.Contains("Hb 13", _pelindung.UnprotectClinical(laik.ClinicalBasisRestricted));
        Assert.Contains("[Radiation]", mcu.AdministrativeNotes);
        Assert.Contains("Kontrol 6 bulan", mcu.AdministrativeNotes);
        await Assert.ThrowsAsync<InvalidOperationException>(() => new MedicalExaminationService(UowK3(), _pelindung).RecordMcuResultsAsync(id, hasil, Guid.NewGuid()));
    }

    [Fact]
    public async Task M2_SaringanProfilRisikoMcu_Berfungsi()
    {
        await JadwalMcu("Radiation");
        await JadwalMcu("Standard");
        var layanan = new MedicalExaminationService(UowK3(), _pelindung);
        Assert.Equal(1, (await layanan.GetMcuListAsync(null, "Radiation", null)).TotalData);
        Assert.Equal(2, (await layanan.GetMcuListAsync(null, null, null)).TotalData);
    }

    // ---------- M3: tertusuk jarum ----------
    private ReportNeedleStickCitoRequestDto Lapor(int menitLalu = 30) => new() { IncidentTimestamp = DateTime.UtcNow.AddMinutes(-menitLalu), Location = "ICU bed 3", DeviceType = "Jarum suntik" };

    [Fact]
    public async Task M3_LaporTertusukJarum_MemberiTahuPemegangHak_DanKalimatnyaJujur()
    {
        var pusat = new PusatPemberitahuanTiruan(2);
        var terima = await Jarum(pusat).ReportCitoAsync(_novi.Pegawai, Lapor());
        Assert.Equal("NeedleStickEmergency:PrescribePep", pusat.Terkirim.Single().Hak);
        Assert.Equal(2, terima.NotifiedStaffCount);
        Assert.Contains("2 petugas", terima.ActionDirective);

        var tanpaPenerima = await Jarum(new PusatPemberitahuanTiruan(0)).ReportCitoAsync(_bima.Pegawai, Lapor());
        Assert.Contains("belum ada petugas", tanpaPenerima.ActionDirective);
        // Pusat pemberitahuan mati: laporan tetap tersimpan.
        var gagal = await Jarum(new PusatPemberitahuanTiruan(1, gagal: true)).ReportCitoAsync(_bima.Pegawai, Lapor());
        Assert.Equal(0, gagal.NotifiedStaffCount);
        using var ctx = _db.CreateContext();
        Assert.Equal(3, ctx.TrxNeedleStickIncidents.Count());
        await Assert.ThrowsAsync<InvalidOperationException>(() => Jarum().ReportCitoAsync(_novi.Pegawai, Lapor(-60)));
    }

    [Fact]
    public async Task M3_ObatPencegahan_JamSesuaiIsian_DanCatatanLaporanTidakHilang()
    {
        var id = (await Jarum().ReportCitoAsync(_novi.Pegawai, Lapor(90))).IncidentId;
        var jam = DateTime.UtcNow.AddMinutes(-45);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Jarum().AdministerPepAsync(id, new AdministerPepRequestDto { PepRegimenDescription = "TDF/3TC/DTG", PepAdministeredTime = DateTime.UtcNow.AddHours(-3) }, Guid.NewGuid()));
        await Jarum().AdministerPepAsync(id, new AdministerPepRequestDto { PepRegimenDescription = "TDF/3TC/DTG", PepAdministeredTime = jam, DoctorNotes = "Toleransi baik" }, Guid.NewGuid());
        var baris = (await Jarum().GetNeedleStickQueueAsync(null, true)).Items.Single();
        Assert.Equal(jam, baris.PepStartedAt!.Value, TimeSpan.FromSeconds(1));

        using var ctx = _db.CreateContext();
        var catatan = NeedleStickClinicalNote.Parse(_pelindung.UnprotectClinical(ctx.TrxNeedleStickIncidents.Single().ConfidentialClinicalNotes));
        Assert.Contains("ICU bed 3", catatan.Report);
        Assert.Equal("TDF/3TC/DTG", catatan.PepRegimen);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Jarum().AdministerPepAsync(id, new AdministerPepRequestDto { PepRegimenDescription = "x", PepAdministeredTime = jam }, Guid.NewGuid()));
    }

    [Fact]
    public void M3_CatatanLamaBerupaKalimat_DibacaSebagaiLaporan() => Assert.Equal("Laporan lama", NeedleStickClinicalNote.Parse("Laporan lama").Report);

    // ---------- M4: radar serologi ----------
    [Fact]
    public async Task M4_RadarSerologi_MengikutiHasilTes_DanKasusReaktifTidakHilang()
    {
        await Jarum().ReportCitoAsync(_novi.Pegawai, Lapor(60 * 24 * 40)); // 40 hari lalu, belum pernah kontrol
        var baris = (await Serologi().GetActiveExposureRadarAsync()).Single();
        Assert.Equal("Overdue", baris.Month1Status); // sebelumnya "Completed"
        Assert.Equal("Scheduled", baris.Month3Status);

        var tes = new RecordSerologyFollowupRequestDto { FollowUpMonth = 1, TestDate = DateTime.UtcNow, OutcomeStatus = "Reactive" };
        await Serologi().RecordSerologyFollowupAsync(baris.ExposureId, tes, Guid.NewGuid());
        await Assert.ThrowsAsync<InvalidOperationException>(() => Serologi().RecordSerologyFollowupAsync(baris.ExposureId, tes, Guid.NewGuid()));

        var sdm = (await Serologi().GetActiveExposureRadarAsync()).Single();
        Assert.Equal("Completed", sdm.Month1Status);
        Assert.Equal("NextDue", sdm.Month3Status);
        Assert.Equal(OccupationalExposureService.StatusDoctorFollowUp, sdm.OverallStatus);
        Assert.Null(sdm.LatestOutcome);
        Assert.Equal("Reactive", (await Serologi().GetActiveExposureRadarAsync(includeClinicalOutcome: true)).Single().LatestOutcome);
        using var ctx = _db.CreateContext();
        Assert.DoesNotContain("Reactive", ctx.TrxEmployeeHealthSurveillances.Single().AdministrativeOutcome);
    }

    // ---------- M21: angka tetap ----------
    [Fact]
    public async Task M21_KesehatanSaya_TiterDariHasilTes()
    {
        var layanan = new HealthRecordService(UowK3(), _pelindung);
        var kosong = await layanan.GetMyHealthProfileAsync(_novi.Pegawai);
        Assert.Null(kosong.LastAntiHbsTiter);
        Assert.Null(kosong.IsHepatitisBProtected);
        Assert.Null(kosong.McuResultSummary);
        await new StaffVaccinationService(UowK3(), Nomor(), _pelindung).RecordAntibodyTiterAsync(new RecordAntibodyTiterRequestDto { EmployeeId = _novi.Pegawai, AntibodyTiterValue = 6, TestDate = DateTime.UtcNow }, Guid.NewGuid());
        var isi = await new HealthRecordService(UowK3(), _pelindung).GetMyHealthProfileAsync(_novi.Pegawai);
        Assert.Equal(6m, isi.LastAntiHbsTiter);
        Assert.False(isi.IsHepatitisBProtected);
        Assert.Equal(1, (await new HealthRecordService(UowK3(), _pelindung).GetExecutiveDashboardAsync(null, null)).StaffRequiringVaccineBooster);
    }

    // ---------- M6: pembatasan tugas ----------
    [Fact]
    public async Task M6_PembatasanTugas_DuaSurat_DanCabutPembatasan()
    {
        IssueWorkRestrictionRequestDto Surat(bool malam, bool siaga, int hari) => new()
        {
            EmployeeId = _novi.Pegawai, StartDate = DateTime.UtcNow.Date, EndDate = DateTime.UtcNow.Date.AddDays(hari), Directives = "Uji",
            DisallowNightShift = malam, DisallowOnCall = siaga, DisallowHeavyLifting = false,
        };
        var larangMalam = await new WorkRestrictionService(UowK3()).IssueRestrictionAsync(Surat(true, false, 7), Guid.NewGuid());
        await new WorkRestrictionService(UowK3()).IssueRestrictionAsync(Surat(false, true, 30), Guid.NewGuid());
        // Surat larangan siaga berakhir lebih lama; larangan malam tetap harus ditemukan.
        Assert.False((await new WorkRestrictionService(UowK3()).ValidateScheduleAsync(_novi.Pegawai, DateTime.UtcNow.AddDays(1), "Malam", null)).IsAllowed);

        var rtw = new RecordReturnToWorkRequestDto { ConclusionStatus = "RemainUnfit", IsRestrictionLifted = true, ActualReturnDate = DateTime.UtcNow, PhysicalFindings = "Nyeri punggung hilang" };
        await Assert.ThrowsAsync<InvalidOperationException>(() => new ReturnToWorkService(UowK3(), _pelindung).AssessReturnToWorkAsync(larangMalam.Id, rtw, Guid.NewGuid()));
        rtw.ConclusionStatus = "FitForFullDuty";
        Assert.True((await new ReturnToWorkService(UowK3(), _pelindung).AssessReturnToWorkAsync(larangMalam.Id, rtw, Guid.NewGuid())).IsRestrictionLifted);
        Assert.True((await new WorkRestrictionService(UowK3()).ValidateScheduleAsync(_novi.Pegawai, DateTime.UtcNow.AddDays(1), "Malam", null)).IsAllowed);
        // M22: hasil pemeriksaan fisik tersimpan terenkripsi pada penilaian laik kerja baru.
        Assert.Contains("Nyeri punggung hilang", (await new HealthRecordService(UowK3(), _pelindung).GetClinicalDetailAsync(_novi.Pegawai, true)).DecryptedClinicalHistory);
        await Assert.ThrowsAsync<InvalidOperationException>(() => new ReturnToWorkService(UowK3(), _pelindung).AssessReturnToWorkAsync(larangMalam.Id, rtw, Guid.NewGuid()));
    }

    // ---------- M7: keluhan ----------
    private GrievanceComplainantIdentity Sebagai((Guid Pegawai, Guid Profil) p, Guid? akun = null) => new(p.Profil, p.Pegawai, akun ?? Guid.NewGuid());

    [Fact]
    public async Task M7_KeluhanPanjang_Tersimpan_TerbacaSdm_DanMediasiBertambah()
    {
        var isi = string.Concat(Enumerable.Repeat("Beban kerja shift malam terlalu berat. ", 40)).Trim(); // > 1.000 huruf
        var tiket = await Keluhan().SubmitGrievanceAsync(new SubmitGrievanceRequestDto { Category = "Workload", ReportDescription = isi }, Petugas, Sebagai(_novi));
        Assert.Equal("EmployeeGrievance:Mediate", _pemberitahu.Terkirim.Single().Tujuan);

        using (var ctx = _db.CreateContext())
        {
            Assert.True(ctx.TrxEmployeeGrievances.Single().GrievanceSummary.Length <= 1000);
            Assert.Equal(isi, (await new GrievanceDeskService(ctx).GetGrievanceAsync(tiket.GrievanceId))!.Description);
        }

        RecordMediationResolutionRequestDto Catat(string teks, bool selesai, Guid mediator) => new() { MediatorEmployeeId = mediator, ResolutionNotes = teks, IsResolved = selesai };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Keluhan().RecordMediationResolutionAsync(tiket.GrievanceId, Catat("x", false, _novi.Pegawai), Petugas));
        await Keluhan().RecordMediationResolutionAsync(tiket.GrievanceId, Catat("Pertemuan pertama", false, _hartini.Pegawai), Petugas);
        var akhir = await Keluhan().RecordMediationResolutionAsync(tiket.GrievanceId, Catat("Jadwal diatur ulang", true, _endang.Pegawai), Petugas);
        Assert.Contains("Pertemuan pertama", akhir.ResolutionNotes);
        Assert.Contains("Mediator Ns. Endang", akhir.ResolutionNotes);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Keluhan().RecordMediationResolutionAsync(tiket.GrievanceId, Catat("lagi", true, _hartini.Pegawai), Petugas));
    }

    // ---------- M8: laporan rahasia ----------
    [Fact]
    public async Task M8_LaporanRahasia_TerenkripsiTanpaNamaPelapor_DanPembukaanTercatat()
    {
        const string isi = "Dugaan permintaan komisi dari pemasok alat kesehatan di gudang farmasi.";
        await Rahasia().SubmitWhistleblowerCaseAsync(new SubmitWhistleblowerRequestDto { Category = "Fraud", ReportDescription = isi }, Sebagai(_novi));
        using var ctx = _db.CreateContext();
        var baris = ctx.TrxEmployeeGrievances.Single();
        Assert.DoesNotContain("komisi", baris.EncryptedReportPayload);
        Assert.Equal(Guid.Empty, baris.CreateBy);
        Assert.Empty((await new GrievanceDeskService(ctx).GetGrievancesAsync(new GrievanceDeskListQuery())).Items);
        Assert.Null(await new GrievanceDeskService(ctx).GetGrievanceAsync(baris.Id));

        var pemeriksa = Guid.NewGuid();
        await Rahasia().OpenCaseAsync(baris.Id, pemeriksa);
        var buka = await Rahasia().OpenCaseAsync(baris.Id, pemeriksa);
        Assert.Equal(isi, buka.Description);
        Assert.Equal(2, buka.AccessLog.Count);
        var lanjut = await Rahasia().RecordFollowUpAsync(baris.Id, new RecordWhistleblowerFollowUpRequestDto { Notes = "Audit gudang dijadwalkan", IsResolved = true }, pemeriksa);
        Assert.Contains("Audit gudang", lanjut.FollowUpNotes);
        using var cek = _db.CreateContext();
        Assert.DoesNotContain("Audit gudang", cek.TrxEmployeeGrievances.Single().ResolutionNotes);
        // Pelapor melihat statusnya, bukan isinya.
        var milik = (await Keluhan().GetMyTicketsAsync(Sebagai(_novi), null, 1, 10)).Items.Single();
        Assert.True(milik.IsWhistleblowerCase);
        Assert.Null(milik.Description);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Keluhan().RecordMediationResolutionAsync(baris.Id, new RecordMediationResolutionRequestDto { MediatorEmployeeId = _hartini.Pegawai, ResolutionNotes = "x" }, Petugas));
    }

    // ---------- M9: bipartit ----------
    [Fact]
    public async Task M9_Bipartit_NotulenDuluBaruPerjanjianBersama()
    {
        BipartiteForumService Forum() => new(Uow(), Nomor());
        async Task<Guid> Jadwal() => (await Forum().ScheduleMeetingAsync(new ScheduleBipartiteMeetingRequestDto { MeetingDate = DateTime.UtcNow, ManagementReps = "Hartini", UnionReps = "Budi", Agenda = "Uang lembur" }, Petugas)).ForumId;
        var pb = new UploadJointAgreementRequestDto { JointAgreementDocUrl = "https://berkas.rs/pb-001.pdf" };
        var id = await Jadwal();
        await Assert.ThrowsAsync<InvalidOperationException>(() => Forum().UploadJointAgreementAsync(id, pb, Petugas));
        var notulen = await Forum().RecordMinutesAsync(id, new RecordMinutesRequestDto { MinutesOfMeeting = "Sepakat dibayar Januari", AttendeesList = "Hartini; Budi" }, Petugas);
        Assert.Equal("MinutesRecorded", notulen.Status);
        Assert.Contains("Daftar hadir: Hartini; Budi", notulen.MinutesOfMeeting);
        Assert.Equal("CompletedAgreementReached", (await Forum().UploadJointAgreementAsync(id, pb, Petugas)).Status);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Forum().UploadJointAgreementAsync(id, pb, Petugas));
        var buntu = await Jadwal();
        Assert.Equal("Deadlocked", (await Forum().RecordMinutesAsync(buntu, new RecordMinutesRequestDto { MinutesOfMeeting = "Belum", AttendeesList = "A; B", DeadlockPoints = "Besaran" }, Petugas)).Status);
    }

    // ---------- M10–M12: disiplin ----------
    private async Task<(Guid Insiden, Guid Bap)> Periksa((Guid Pegawai, Guid Profil) p, string budaya = "AtRiskBehavior", string? rekomendasi = "SP1")
    {
        var insiden = await Insiden().ReportIncidentAsync(new CreateIncidentReportRequestDto { EmployeeId = p.Pegawai, IncidentDate = DateTime.UtcNow.AddHours(-2), Location = "IGD", Category = "Behavioral", JustCultureClassification = budaya, Description = new string('k', 60) }, Petugas);
        var bap = await Bap().InitiateInvestigationAsync(new InitiateInvestigationRequestDto { IncidentReportId = insiden.IncidentReportId, HearingDate = DateTime.UtcNow, InvestigatorEmployeeIds = { _hartini.Pegawai, _endang.Pegawai } }, Petugas);
        if (rekomendasi != null) await Bap().RecordFindingsAsync(bap.InvestigationId, new RecordBapFindingsRequestDto { EmployeeDefense = "Pembelaan pegawai terperiksa", Findings = "Terbukti", RecommendedAction = rekomendasi }, Petugas);
        return (insiden.IncidentReportId, bap.InvestigationId);
    }

    private string StatusInsiden(Guid id) { using var ctx = _db.CreateContext(); return ctx.HrdDisciplinaryIncidentReports.Single(x => x.IncidentReportId == id).Status; }

    [Fact]
    public async Task M10_RekomendasiBap_DariPilihan_DanBapTerkunci()
    {
        var skors = await Periksa(_bima, rekomendasi: "Suspension");
        Assert.Equal("SanctionRecommended", StatusInsiden(skors.Insiden));
        Assert.Equal("ResolvedNoSanction", StatusInsiden((await Periksa(_novi, "HumanError", "Coaching")).Insiden));
        var ubahLagi = new RecordBapFindingsRequestDto { EmployeeDefense = "Pembelaan pegawai terperiksa", Findings = "Ubah", RecommendedAction = "Coaching" };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Bap().RecordFindingsAsync(skors.Bap, ubahLagi, Petugas));
        var berjalan = await Periksa(_bima, rekomendasi: null);
        ubahLagi.RecommendedAction = "Skorsing 14 hari";
        await Assert.ThrowsAsync<InvalidOperationException>(() => Bap().RecordFindingsAsync(berjalan.Bap, ubahLagi, Petugas));
    }

    [Fact]
    public async Task M12_Pemeriksa_DuaOrangBerbeda_DanBukanTerperiksa()
    {
        var insiden = await Insiden().ReportIncidentAsync(new CreateIncidentReportRequestDto { EmployeeId = _bima.Pegawai, IncidentDate = DateTime.UtcNow, Location = "IGD", Category = "Behavioral", Description = new string('k', 60) }, Petugas);
        InitiateInvestigationRequestDto Tim(params Guid[] ids) => new() { IncidentReportId = insiden.IncidentReportId, HearingDate = DateTime.UtcNow, InvestigatorEmployeeIds = ids.ToList() };
        // Satu orang bergelar "S.Psi., M.M." dulu terhitung tiga pemeriksa.
        await Assert.ThrowsAsync<InvalidOperationException>(() => Bap().InitiateInvestigationAsync(Tim(_hartini.Pegawai), Petugas));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Bap().InitiateInvestigationAsync(Tim(_hartini.Pegawai, _bima.Pegawai), Petugas));
        var ok = await Bap().InitiateInvestigationAsync(Tim(_hartini.Pegawai, _endang.Pegawai), Petugas);
        Assert.Contains("; ", ok.InvestigatorNames);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Insiden().ReportIncidentAsync(new CreateIncidentReportRequestDto { EmployeeId = Guid.NewGuid(), IncidentDate = DateTime.UtcNow, Location = "x", Category = "Behavioral", Description = new string('k', 60) }, Petugas));
    }

    private IssueSanctionRequestDto Surat(Guid pegawai, Guid bap) => new() { EmployeeId = pegawai, InvestigationId = bap, SanctionLevel = "SP1", IssuedDate = DateTime.UtcNow.Date, ViolationDescription = "Meninggalkan ruangan" };

    [Fact]
    public async Task M11_SpSendiri_Banding_DanPutusan()
    {
        var (_, bap) = await Periksa(_bima);
        var sp = await Sp().IssueSanctionAsync(Surat(_bima.Pegawai, bap), Petugas);
        Assert.True(sp.CanAppeal);
        Assert.Contains(_pemberitahu.Terkirim, x => x.Tujuan == $"pegawai:{_bima.Pegawai}");
        Assert.Single(await Sp().GetOwnSanctionsAsync(Sebagai(_bima)));
        Assert.Empty(await Sp().GetOwnSanctionsAsync(Sebagai(_novi)));

        var alasan = new AppealSanctionRequestDto { AppealStatement = "Saya sudah serah terima" };
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Sp().AppealOwnSanctionAsync(sp.SanctionId, alasan, Sebagai(_novi), Petugas));
        var putus = new DecideSanctionAppealRequestDto { IsAccepted = true, Resolution = "Serah terima terbukti" };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sp().DecideAppealAsync(sp.SanctionId, putus, Petugas));
        await Sp().AppealOwnSanctionAsync(sp.SanctionId, alasan, Sebagai(_bima), Petugas);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sp().AppealOwnSanctionAsync(sp.SanctionId, alasan, Sebagai(_bima), Petugas));
        Assert.Contains(_pemberitahu.Terkirim, x => x.Tujuan == "EmployeeDisciplinary:DecideAppeal");
        using (var ctx = _db.CreateContext()) // penerbit lain, supaya bukan memutus suratnya sendiri
        {
            ctx.HrdDisciplinarySanctions.Single().CreateBy = Guid.NewGuid(); ctx.SaveChanges();
        }
        var akhir = await Sp().DecideAppealAsync(sp.SanctionId, putus, Petugas);
        Assert.Equal("RevokedOnAppeal", akhir.Status);
        Assert.StartsWith("Banding diterima", akhir.AppealResolution);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sp().DecideAppealAsync(sp.SanctionId, putus, Petugas));
    }

    [Fact]
    public async Task M11_PenerbitSurat_TidakBolehMemutusBanding()
    {
        var (_, bap) = await Periksa(_bima);
        var sp = await Sp().IssueSanctionAsync(Surat(_bima.Pegawai, bap), Petugas);
        await Sp().AppealOwnSanctionAsync(sp.SanctionId, new AppealSanctionRequestDto { AppealStatement = "Keberatan" }, Sebagai(_bima), Petugas);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Sp().DecideAppealAsync(sp.SanctionId, new DecideSanctionAppealRequestDto { Resolution = "Tetap berlaku" }, Petugas));
    }

    [Fact]
    public async Task M12_Skorsing_PegawaiDanBapCocok_SatuYangAktif()
    {
        var (_, bap) = await Periksa(_bima, rekomendasi: "Suspension");
        IssueSuspensionRequestDto S(Guid pegawai, Guid b, int hari = 7) => new() { EmployeeId = pegawai, InvestigationId = b, StartDate = DateTime.UtcNow.Date, ExpectedEndDate = DateTime.UtcNow.Date.AddDays(hari) };
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Skors().IssueSuspensionAsync(S(Guid.NewGuid(), bap), Petugas));
        await Assert.ThrowsAsync<KeyNotFoundException>(() => Skors().IssueSuspensionAsync(S(_bima.Pegawai, Guid.NewGuid()), Petugas));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Skors().IssueSuspensionAsync(S(_novi.Pegawai, bap), Petugas));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Skors().IssueSuspensionAsync(S(_bima.Pegawai, bap, 181), Petugas));
        var skors = await Skors().IssueSuspensionAsync(S(_bima.Pegawai, bap), Petugas);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Skors().IssueSuspensionAsync(S(_bima.Pegawai, bap), Petugas));
        var pulih = new ReinstateEmployeeRequestDto { ActualEndDate = DateTime.UtcNow.Date, ReinstatementNotes = "Selesai" };
        Assert.Equal("CompletedReinstated", (await Skors().ReinstateEmployeeAsync(skors.SuspensionId, pulih, Petugas)).Status);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Skors().ReinstateEmployeeAsync(skors.SuspensionId, pulih, Petugas));

        // M24: insiden yang ditutup tanpa sanksi tidak bisa dipakai untuk menskors.
        var (_, bapNovi) = await Periksa(_novi, "HumanError", "Coaching");
        var tolak = await Assert.ThrowsAsync<InvalidOperationException>(() => Skors().IssueSuspensionAsync(S(_novi.Pegawai, bapNovi), Petugas));
        Assert.Contains("selesai tanpa sanksi", tolak.Message);
    }

    // ---------- M16: OPPE ----------
    [Theory]
    [InlineData("SIMRS_VOLUME", 50, 100, 0.5)]
    [InlineData("SIMRS_VOLUME", 300, 100, 1.2)]
    [InlineData("SIMRS_IDO", 0, 2, 1.2)] // tanpa infeksi = terbaik, dulu 0
    [InlineData("SIMRS_SSI", 4, 2, 0.5)] // dua kali target, dulu 1,2
    [InlineData("KMKP_INCIDENT", 1, 0, 0)]
    public void M16_ArahIndikator(string sumber, double capaian, double target, double harapan) =>
        Assert.Equal((decimal)harapan, OppeDataAggregationService.AchievementRatio(sumber, (decimal)capaian, (decimal)target));

    private Guid Dokter(string nama, DateTime? bergabung = null, bool aktif = true)
    {
        using var ctx = _db.CreateContext();
        var n = ++_urut;
        var profil = new MstWorkforceProfile { ProfileCode = $"WFP-{n:000}", DisplayName = nama, IsActive = true };
        ctx.Set<MstWorkforceProfile>().Add(profil);
        ctx.MstDoctors.Add(new MstDoctor
        {
            WorkforceProfileId = profil.Id, DoctorCode = $"DOK-{n:000}", DoctorNumber = $"DR-{n:000}", FullName = nama, WorkforceTypeId = Guid.NewGuid(), EmployeeCategoryId = Guid.NewGuid(),
            EmploymentTypeId = Guid.NewGuid(), EmploymentStatusId = Guid.NewGuid(), IsActive = aktif, JoinDate = bergabung ?? DateTime.UtcNow.AddMonths(-10), SpecialistName = "Penyakit Dalam",
        });
        ctx.SaveChanges();
        return profil.Id;
    }

    [Fact]
    public async Task M16_Oppe_HanyaDokterAktif_DinilaiDuluBaruDisahkan_LaluTerkunci()
    {
        var bagus = Dokter("dr. Bagus"); var bambang = Dokter("dr. Bambang"); Dokter("dr. Nonaktif", aktif: false);
        using (var ctx = _db.CreateContext()) { ctx.Set<MstWorkforceProfile>().Add(new MstWorkforceProfile { ProfileCode = "WFP-KEU", DisplayName = "Staf Keuangan", IsActive = true }); ctx.SaveChanges(); }
        OppeDataAggregationService Oppe() => new(_db.CreateContext());
        var periode = await Oppe().CreateEvaluationPeriodAsync(new CreateOppeEvaluationPeriodRequestDto { PeriodCode = "OPPE-T", PeriodName = "Uji", EvaluationYear = 2026, Semester = 2, StartDate = Tgl(2026, 7, 1), EndDate = Tgl(2026, 12, 31), QuantitativeWeightPercentage = 50, QualitativeWeightPercentage = 50 }, Guid.NewGuid());
        Assert.Equal(2, await Oppe().InitiateStaffEvaluationsForPeriodAsync(periode.Id, Guid.NewGuid()));
        var indikator = await Oppe().CreateMetricCatalogAsync(new CreateOppeMetricCatalogRequestDto { MetricCode = "KOM", MetricName = "Komunikasi", CompetencyDomain = "COMM", DataSourceType = "PEER_REVIEW_SMF", TargetStandardValue = 5, MetricWeightPercentage = 100 }, Guid.NewGuid());
        Guid rapor; using (var ctx = _db.CreateContext()) rapor = ctx.HrdOppeStaffEvaluations.Single(x => x.WorkforceProfileId == bagus).Id;

        var sah = new FinalizeOppeStaffEvaluationDto { EvaluatorKsmHeadId = bambang, EvaluatorRecommendationNotes = "Baik" };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Oppe().FinalizeStaffEvaluationAsync(rapor, sah));
        var nilai = new SubmitPeerReviewEvaluationRequestDto { EvaluatorWorkforceProfileId = bambang, Scores = { new() { MetricCatalogId = indikator.Id, Score = 4 } } };
        await Oppe().SubmitPeerReviewScoresAsync(rapor, nilai);
        var isi = await Oppe().GetStaffEvaluationByIdAsync(rapor);
        Assert.Equal(40m, isi.QualitativeScore);      // 4/5 × bobot periode 50
        Assert.Equal(80m, isi.FinalCompositeScore);   // tanpa data pelayanan: skala 100 dari penilaian sejawat
        Assert.Equal("B", isi.PerformanceGrade);
        Assert.Equal("Penyakit Dalam", isi.SpecialtyName);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Oppe().FinalizeStaffEvaluationAsync(rapor, new FinalizeOppeStaffEvaluationDto { EvaluatorKsmHeadId = bagus, EvaluatorRecommendationNotes = "x" }));
        await Oppe().FinalizeStaffEvaluationAsync(rapor, sah);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Oppe().SubmitPeerReviewScoresAsync(rapor, nilai));
        Assert.Equal("ACKNOWLEDGED", (await Oppe().AcknowledgeStaffEvaluationAsync(rapor, new AcknowledgeOppeStaffEvaluationDto { WorkforceProfileId = bagus })).Status);
    }

    // ---------- M17: FPPE ----------
    [Fact]
    public async Task M17_Fppe_PendampingDokterBerpengalaman_DanTargetKasus()
    {
        var bagus = Dokter("dr. Bagus"); var senior = Dokter("dr. Senior Pindahan"); var junior = Dokter("dr. Junior");
        using (var ctx = _db.CreateContext())
        {
            ctx.WfpCredentialLicenses.Add(new WfpCredentialLicense { WorkforceProfileId = senior, LicenseType = "STR", LicenseNumber = "STR-2015", Issuer = "KKI", IssueDate = Tgl(2015, 1, 1), ExpiredDate = Tgl(2099, 12, 31), IsActive = true });
            ctx.SaveChanges();
        }
        ProctoringWorkflowService Fppe() => new(_db.CreateContext(), Nomor());
        CreateFppeEngagementRequestDto Tugas(Guid pendamping) => new() { WorkforceProfileId = bagus, AssignedProctorWorkforceId = pendamping, TriggerSource = "ABNORMAL_COMPLICATION", InitialReasonJustification = "Komplikasi di atas rata-rata", StartDate = DateTime.UtcNow, TargetCaseCount = 1 };
        foreach (var salah in new[] { bagus, junior, _hartini.Profil }) await Assert.ThrowsAsync<InvalidOperationException>(() => Fppe().CreateEngagementAsync(Tugas(salah)));
        var fppe = await Fppe().CreateEngagementAsync(Tugas(senior));

        var ketua = Guid.NewGuid();
        ConcludeFppeEngagementRequestDto Putus(Guid oleh) => new() { RecommendedAction = "GRANT_INDEPENDENT", PlenaryReviewSummary = "Sidang pleno menyatakan kompeten", ApprovedByCommitteeChairmanId = oleh };
        await Assert.ThrowsAsync<InvalidOperationException>(() => Fppe().ConcludeEngagementAsync(fppe.Id, Putus(ketua)));
        var kasus = await Fppe().AddCaseLogAsync(fppe.Id, new CreateFppeCaseLogRequestDto { SimrsPatientEpisodeId = "RM-001", ProcedurePerformed = "Endoskopi", ProcedureDate = DateTime.UtcNow, ProctorFeedbackNotes = "Baik" });
        Assert.DoesNotContain("RM-001", kasus.SimrsPatientEpisodeId);
        await Fppe().VerifyCaseLogAsync(kasus.Id, new VerifyFppeCaseLogRequestDto { ProctorFeedbackNotes = "Kompeten" }, senior);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Fppe().ConcludeEngagementAsync(fppe.Id, Putus(bagus)));
        await Fppe().ConcludeEngagementAsync(fppe.Id, Putus(ketua));
        await Assert.ThrowsAsync<InvalidOperationException>(() => Fppe().ConcludeEngagementAsync(fppe.Id, Putus(ketua)));
    }

    // ---------- M18: rekredensial ----------
    [Fact]
    public async Task M18_PutusanRekredensial_ButuhRaporAtauDiskresi()
    {
        var bagus = Dokter("dr. Bagus"); var ketua = Guid.NewGuid();
        RecredentialingQualityService R() => new(_db.CreateContext());
        CreateRecredVerdictRequestDto V(Guid oleh) => new() { WorkforceProfileId = bagus, Verdict = "RenewAsIs", CommitteeNotes = "Berita acara sidang pleno.", ApprovedByCommitteeChairmanId = oleh };
        Assert.Contains("0 dari 3", (await Assert.ThrowsAsync<InvalidOperationException>(() => R().IssueVerdictAsync(V(ketua)))).Message);
        await R().OverrideTierAsync(bagus, new OverrideRecredTierRequestDto { NewTier = "YellowClarificationReview", JustificationReason = "Dinilai dari portofolio tiga tahun terakhir.", ApprovedByCommitteeChairmanId = ketua });
        await Assert.ThrowsAsync<InvalidOperationException>(() => R().IssueVerdictAsync(V(bagus)));
        Assert.Equal("RenewAsIs", (await R().IssueVerdictAsync(V(ketua))).Verdict);
    }

    // ---------- M13, M11, M19 ----------
    [Fact]
    public async Task M13_KomiteBawaan_TerisiSekali()
    {
        for (var i = 0; i < 2; i++) await new CredentialingCommitteeService(_db.CreateContext(), NullLogger<CredentialingCommitteeService>.Instance).EnsureDefaultCommitteesExistAsync(Guid.Empty);
        using var ctx = _db.CreateContext();
        Assert.Equal(new[] { "KEPERAWATAN", "MEDIK", "NAKES_LAIN" }, ctx.MstCredentialingCommittees.Select(x => x.CommitteeCode).OrderBy(x => x).ToArray());
    }

    // ---------- M27: kewenangan hanya untuk profesinya sendiri ----------
    [Fact]
    public async Task M27_PerawatTidakBisaMengajukanKewenanganDokter()
    {
        Guid perawat = Guid.NewGuid(), dokter = Guid.NewGuid(), apoteker = Guid.NewGuid(), butirPerawat = Guid.NewGuid(), butirDokter = Guid.NewGuid(), butirUmum = Guid.NewGuid();
        await new CredentialingCommitteeService(_db.CreateContext(), NullLogger<CredentialingCommitteeService>.Instance).EnsureDefaultCommitteesExistAsync(Guid.Empty);
        using (var ctx = _db.CreateContext())
        {
            ctx.MstProfessions.AddRange(
                new MstProfession { Id = perawat, ProfessionCode = "PRW", ProfessionName = "Perawat", ProfessionGroup = "Nursing" },
                new MstProfession { Id = dokter, ProfessionCode = "DR", ProfessionName = "Dokter Spesialis", ProfessionGroup = "Medical" },
                new MstProfession { Id = apoteker, ProfessionCode = "APT", ProfessionName = "Apoteker", ProfessionGroup = "Pharmacy" });
            ctx.MstClinicalPrivilegeCatalogs.AddRange(
                new MstClinicalPrivilegeCatalog { Id = butirPerawat, ProfessionId = perawat, PrivilegeCode = "B-PRW", PrivilegeName = "Pemantauan pasien kritis" },
                new MstClinicalPrivilegeCatalog { Id = butirDokter, ProfessionId = dokter, PrivilegeCode = "A-DR", PrivilegeName = "Tata laksana penyakit dalam" },
                new MstClinicalPrivilegeCatalog { ProfessionId = apoteker, PrivilegeCode = "C-APT", PrivilegeName = "Verifikasi resep" },
                new MstClinicalPrivilegeCatalog { Id = butirUmum, PrivilegeCode = "D-UMUM", PrivilegeName = "Bantuan hidup dasar" });
            ctx.MstEmployees.Single(x => x.Id == _novi.Pegawai).ProfessionId = perawat;
            ctx.WfpCredentialLicenses.Add(new WfpCredentialLicense
            {
                WorkforceProfileId = _novi.Profil, RequirementCode = "SIP", LicenseType = "SIP", LicenseNumber = "SIP-1", Issuer = "Dinkes", SipFaskesName = "RS", IsPsvVerified = true,
                IssueDate = DateTime.UtcNow.AddYears(-1), ExpiredDate = DateTime.UtcNow.AddYears(2), IsActive = true,
            });
            ctx.SaveChanges();
        }

        var komite = new CredentialingCommitteeService(_db.CreateContext(), NullLogger<CredentialingCommitteeService>.Instance);
        async Task<string> Butir(string kode, Guid? profesi = null) => string.Join(",", (await komite.GetWhitebookCatalogAsync(kode, profesi)).Select(x => x.PrivilegeCode));
        Assert.Equal("B-PRW,D-UMUM", await Butir("KEPERAWATAN"));
        Assert.Equal("A-DR,D-UMUM", await Butir("MEDIK"));
        Assert.Equal("C-APT,D-UMUM", await Butir("NAKES_LAIN"));
        Assert.Equal("D-UMUM", await Butir("MEDIK", perawat));

        Guid Komite(string kode) { using var ctx = _db.CreateContext(); return ctx.MstCredentialingCommittees.Single(x => x.CommitteeCode == kode).Id; }
        Task<CredentialingApplicationDto> Ajukan(string kode, params Guid[] butir) => new CredentialingWorkflowService(_db.CreateContext(), NullLogger<CredentialingWorkflowService>.Instance, Nomor())
            .CreateApplicationAsync(new CreateCredentialingApplicationDto { WorkforceProfileId = _novi.Profil, CommitteeId = Komite(kode), RequestedPrivilegeCatalogIds = butir.ToList() }, Guid.NewGuid());
        Assert.Contains("Tata laksana penyakit dalam", (await Assert.ThrowsAsync<InvalidOperationException>(() => Ajukan("KEPERAWATAN", butirPerawat, butirDokter))).Message);
        Assert.Contains("tidak dinilai oleh Komite Medik", (await Assert.ThrowsAsync<InvalidOperationException>(() => Ajukan("MEDIK", butirUmum))).Message);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Ajukan("KEPERAWATAN", Guid.NewGuid()));
        // Jalur berhasil diuji langsung di PostgreSQL: pemberi nomor memakai transaksi sendiri, yang tidak didukung SQLite.
    }

    [Fact]
    public void M11_HakDasarPegawai_SpSendiri()
    {
        Assert.True(EmployeeSelfServiceBaseline.Contains("EmployeeDisciplinary", "ViewOwnSanction"));
        Assert.True(EmployeeSelfServiceBaseline.Contains("EmployeeDisciplinary", "AppealOwnSanction"));
        Assert.False(EmployeeSelfServiceBaseline.Contains("EmployeeDisciplinary", "ViewSanctions"));
        Assert.False(EmployeeSelfServiceBaseline.Contains("EmployeeDisciplinary", "DecideAppeal"));
    }

    [Fact]
    public void M19_KodePenolakan()
    {
        Assert.Equal(404, HrSafeError.StatusFor(new KeyNotFoundException()));
        Assert.Equal(403, HrSafeError.StatusFor(new UnauthorizedAccessException()));
        Assert.Equal(400, HrSafeError.StatusFor(new ArgumentException()));
        Assert.Equal(422, HrSafeError.StatusFor(new InvalidOperationException()));
    }

    // ---------- PLAN-REPAIR-052 M1: rekredensial SPK-RKK & fast-track upsert WfpClinicalPrivilege ----------
    private sealed class LingkunganWebSpkUji : IWebHostEnvironment
    {
        public string WebRootPath { get; set; } = string.Empty;
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
        public string ApplicationName { get; set; } = "Uji";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public string ContentRootPath { get; set; } = string.Empty;
        public string EnvironmentName { get; set; } = "Development";
    }

    [Fact]
    public async Task PlanRepair052_M1_RekredensialSpkRkkDanFastTrack_MemperbaruiKewenanganTanpaDuplikat()
    {
        var root = Path.Combine(Path.GetTempPath(), "qv-spk-rkk-m1-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var catalogId = Guid.NewGuid();
            var draft1Id = Guid.NewGuid();
            var draft2Id = Guid.NewGuid();
            var dirutId = Guid.NewGuid();

            using (var ctx = _db.CreateContext())
            {
                ctx.MstClinicalPrivilegeCatalogs.Add(new MstClinicalPrivilegeCatalog
                {
                    Id = catalogId,
                    PrivilegeCode = "CPC-UJI-052",
                    PrivilegeName = "Pemantauan pasien kritis",
                    Description = "Kewenangan keperawatan klinis ICU",
                    IsActive = true,
                });

                ctx.TrxSpkRkkIssuances.AddRange(
                    new TrxSpkRkkIssuance
                    {
                        Id = draft1Id,
                        WorkforceProfileId = _novi.Profil,
                        SpkNumber = "SPK/RSQ-DIRUT/XII/2026/0101",
                        RkkNumber = "RKK/RSQ-DIRUT/XII/2026/0101",
                        ValidFrom = Tgl(2026, 12, 16),
                        ValidUntil = Tgl(2029, 12, 16),
                        IssuanceStatus = "Draft",
                        ApprovedPrivilegesSnapshotJson = JsonSerializer.Serialize(new[]
                        {
                            new PrivilegeAssessmentItemDto { CatalogId = catalogId, RecommendedSupervisionLevel = SupervisionLevel.Level1_Independent },
                        }),
                        IsActive = true,
                    },
                    new TrxSpkRkkIssuance
                    {
                        Id = draft2Id,
                        WorkforceProfileId = _novi.Profil,
                        SpkNumber = "SPK/RSQ-DIRUT/XII/2026/0102",
                        RkkNumber = "RKK/RSQ-DIRUT/XII/2026/0102",
                        ValidFrom = Tgl(2029, 12, 18),
                        ValidUntil = Tgl(2032, 12, 18),
                        IssuanceStatus = "Draft",
                        ApprovedPrivilegesSnapshotJson = JsonSerializer.Serialize(new[]
                        {
                            new PrivilegeAssessmentItemDto { CatalogId = catalogId, RecommendedSupervisionLevel = SupervisionLevel.Level2_UnderSupervision },
                        }),
                        IsActive = true,
                    });
                ctx.SaveChanges();
            }

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["FileStorage:UploadRootPath"] = root })
                .Build();
            var env = new LingkunganWebSpkUji { ContentRootPath = root, WebRootPath = root };
            SpkRkkIssuanceService LayananSpk() => new(_db.CreateContext(), NullLogger<SpkRkkIssuanceService>.Instance, config, env, Nomor());

            // Tanda tangan pertama (kredensial awal)
            var hasil1 = await LayananSpk().SignSpkRkkByDirectorGeneralAsync(new SignSpkRkkDto { SpkRkkIssuanceId = draft1Id }, dirutId);
            Assert.True(hasil1.IsSignedByDirectorGeneral);
            Assert.Equal("Active", hasil1.IssuanceStatus);

            // Tanda tangan kedua (rekredensial 3-tahunan pada PrivilegeCode yang sama — dulu gagal 23505 / HTTP 409)
            var hasil2 = await LayananSpk().SignSpkRkkByDirectorGeneralAsync(new SignSpkRkkDto { SpkRkkIssuanceId = draft2Id }, dirutId);
            Assert.True(hasil2.IsSignedByDirectorGeneral);
            Assert.Equal("Active", hasil2.IssuanceStatus);

            using (var ctx = _db.CreateContext())
            {
                var baris = ctx.WfpClinicalPrivileges
                    .Where(p => p.WorkforceProfileId == _novi.Profil && p.PrivilegeCode == "CPC-UJI-052" && !p.IsDelete)
                    .ToList();
                var tunggal = Assert.Single(baris);
                Assert.Equal(Tgl(2032, 12, 18), tunggal.EffectiveEndDate);
                Assert.Equal(ClinicalPrivilegeStatus.Active, tunggal.PrivilegeStatus);
                Assert.True(tunggal.IsSupervisionRequired);
                Assert.False(tunggal.IsTemporary);
                Assert.Contains("SPK/RSQ-DIRUT/XII/2026/0102", tunggal.ApprovalNotes ?? string.Empty);
            }

            // Fast-track sementara atas PrivilegeCode yang sudah ada juga harus memperbarui baris lama tanpa duplikat.
            var gate = new ClinicalPrivilegeGateService(_db.CreateContext(), NullLogger<ClinicalPrivilegeGateService>.Instance);
            var sementara = await gate.GrantTemporaryPrivilegeAsync(new GrantTemporaryPrivilegeDto
            {
                WorkforceProfileId = _novi.Profil,
                PrivilegeCatalogIds = new List<Guid> { catalogId },
                PrivilegeNature = "Provisional",
                ValidityDays = 30,
                Reason = "Penugasan sementara antar unit (uji PLAN-REPAIR-052 M1)",
            }, dirutId);
            Assert.True(sementara.IsSuccess);

            using (var ctx = _db.CreateContext())
            {
                var tunggal = Assert.Single(ctx.WfpClinicalPrivileges
                    .Where(p => p.WorkforceProfileId == _novi.Profil && p.PrivilegeCode == "CPC-UJI-052" && !p.IsDelete));
                Assert.True(tunggal.IsTemporary);
                Assert.Equal(ClinicalPrivilegeType.TemporaryPrivilege, tunggal.PrivilegeType);
            }
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }
}

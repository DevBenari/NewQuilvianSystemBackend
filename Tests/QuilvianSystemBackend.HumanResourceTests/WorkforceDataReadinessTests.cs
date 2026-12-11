using QuilvianSystemBackend.Areas.Corporate.HumanResource.CredentialingManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.LeaveManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.AttendanceAndSchedule.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.CompetencyAndCredential.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.LeaveAndOvertime.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workflow.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.SchedulingManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Services;
using QuilvianSystemBackend.Areas.Corporate.PayrollManagement.Services;
using QuilvianSystemBackend.Enums;
using QuilvianSystemBackend.Models;
using I = QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs.WorkforceDataReadinessItemCodes;
using S = QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs.WorkforceDataReadinessStatuses;
using U = QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.DTOs.WorkforceDataReadinessSetupCodes;

namespace QuilvianSystemBackend.Tests.HumanResource;

// PLANNING_KESIAPAN_DATA_PEGAWAI.md bagian 5.2. "Sekarang" = Kamis 10 Des 2026 10.00 WIB.
public sealed class WorkforceDataReadinessTests : IDisposable
{
    private static readonly DateTime Sekarang = new(2026, 12, 10, 3, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly Hari = new(2026, 12, 10);

    private readonly TestDatabase _db = TestDatabase.Create();
    private readonly Guid _departemen = Guid.NewGuid();
    private readonly Guid _jabatanPerawat = Guid.NewGuid();
    private readonly Guid _jabatanStaf = Guid.NewGuid();
    private readonly Guid _unit = Guid.NewGuid();
    private readonly Guid _rs = Guid.NewGuid();
    private readonly Guid _jadwalKantor = Guid.NewGuid();
    private readonly Guid _cutiTahunan = Guid.NewGuid();
    private readonly Guid _str = Guid.NewGuid();

    public WorkforceDataReadinessTests()
    {
        using var ctx = _db.CreateContext();
        ctx.MstDepartments.Add(new MstDepartment { Id = _departemen, DepartmentCode = "KEP", DepartmentName = "Keperawatan" });
        ctx.MstPositions.Add(new MstPosition { Id = _jabatanPerawat, PositionCode = "PRW", PositionName = "Perawat Pelaksana" });
        ctx.MstPositions.Add(new MstPosition { Id = _jabatanStaf, PositionCode = "STF", PositionName = "Staf Administrasi" });
        ctx.MstOrganizationUnits.Add(new MstOrganizationUnit { Id = _unit, LegalEntityId = Guid.NewGuid(), UnitCode = "RI", UnitName = "Rawat Inap Lt 3" });
        ctx.MstWorkSchedules.Add(new MstWorkSchedule { Id = _jadwalKantor, ScheduleCode = "KTR", ScheduleName = "Jam Kantor Senin–Jumat", IsActive = true });

        var kebijakan = Guid.NewGuid();
        ctx.MstLeaveTypes.Add(new MstLeaveType { Id = _cutiTahunan, LeaveTypeCode = "CT", LeaveTypeName = "Cuti Tahunan", IsBalanceDeducted = true, IsActive = true });
        ctx.MstLeavePolicies.Add(new MstLeavePolicy
        {
            Id = kebijakan, LeaveTypeId = _cutiTahunan, LeavePolicyCode = "LVP-CT", LeavePolicyName = "Cuti Tahunan", MinimumServiceMonths = 12,
            DayCalculationMethod = "WorkingDays", ReservationTiming = "OnSubmit", DeductionTiming = "OnApproval", IsActive = true,
        });
        ctx.MstLeaveEntitlementPolicies.Add(new MstLeaveEntitlementPolicy
        {
            LeavePolicyId = kebijakan, EntitlementPolicyCode = "LEP-CT", EntitlementPolicyName = "Hak Cuti Tahunan", EntitlementMethod = "AnnualGrant",
            PeriodBasis = "CalendarYear", GrantTiming = "PeriodStart", AccrualTiming = "None", FirstAccrualRule = "None", FinalAccrualRule = "None",
            RoundingMethod = "None", MinimumServiceMonths = 12, IsActive = true,
        });
        ctx.MstLicenseTypes.Add(new MstLicenseType { Id = _str, LicenseTypeCode = "STR", LicenseTypeName = "STR Perawat", IsActive = true });
        ctx.SaveChanges();
    }

    public void Dispose() => _db.Dispose();

    // ------------------------------------------------------------------ penyiapan data

    private (Guid Employee, Guid Profile) Pegawai(string nama, DateTime tmt, bool aktif = true)
    {
        using var ctx = _db.CreateContext();
        var profile = Guid.NewGuid();
        var employee = Guid.NewGuid();
        ctx.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = profile, ProfileCode = "WFP-" + nama, DisplayName = nama, UserType = UserType.Employee, IsActive = true });
        ctx.MstEmployees.Add(new MstEmployee
        {
            Id = employee, WorkforceProfileId = profile, EmployeeCode = "EMP-" + nama, EmployeeNumber = "NIP-" + nama, FullName = nama,
            BirthDate = new DateTime(1995, 4, 4, 0, 0, 0, DateTimeKind.Utc), IdentityType = "KTP", IdentityNumber = Guid.NewGuid().ToString("N")[..16],
            Email = nama.ToLowerInvariant() + "@rs.local", PrimaryDepartmentId = _departemen, PrimaryPositionId = _jabatanPerawat,
            WorkforceTypeId = Guid.NewGuid(), EmployeeCategoryId = Guid.NewGuid(), EmploymentTypeId = Guid.NewGuid(), EmploymentStatusId = Guid.NewGuid(),
            JoinDate = tmt, IsActive = aktif,
        });
        ctx.SaveChanges();
        return (employee, profile);
    }

    private void Akun(Guid profile, Guid? employee = null, bool aktif = true)
    {
        using var ctx = _db.CreateContext();
        var id = Guid.NewGuid();
        ctx.Users.Add(new ApplicationUser
        {
            Id = id, UserName = "u" + id.ToString("N")[..8], UserCode = id.ToString("N")[..8].ToUpperInvariant(), DisplayName = "Akun",
            UserType = UserType.Employee, WorkforceProfileId = profile, EmployeeId = employee, IsActive = aktif,
        });
        ctx.SaveChanges();
    }

    private void Penempatan(Guid profile, Guid? unit, Guid? rs, Guid? jabatan = null)
    {
        using var ctx = _db.CreateContext();
        ctx.WfpOrganizationAssignments.Add(new WfpOrganizationAssignment
        {
            WorkforceProfileId = profile, DepartmentId = _departemen, PositionId = jabatan ?? _jabatanPerawat, OrganizationUnitId = unit, HospitalSiteId = rs,
            AssignmentType = "Primary", IsPrimary = true, EffectiveStartDate = new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc), IsActive = true,
        });
        ctx.SaveChanges();
    }

    private void Atasan(Guid profile, Guid atasanProfile, bool berwenang = true)
    {
        using var ctx = _db.CreateContext();
        ctx.WfpManagerAssignments.Add(new WfpManagerAssignment
        {
            WorkforceProfileId = profile, ManagerWorkforceProfileId = atasanProfile, ManagerType = "Direct", IsPrimaryManager = true,
            CanApproveRequests = berwenang, EffectiveStartDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), IsActive = true,
        });
        ctx.SaveChanges();
    }

    private Guid ProfilAtasan(string nama, bool punyaAkun)
    {
        using var ctx = _db.CreateContext();
        var id = Guid.NewGuid();
        ctx.MstWorkforceProfiles.Add(new MstWorkforceProfile { Id = id, ProfileCode = "WFP-" + nama, DisplayName = nama, UserType = UserType.Employee, IsActive = true });
        ctx.SaveChanges();
        if (punyaAkun) Akun(id);
        return id;
    }

    private void Kontrak(Guid profile, DateTime mulai, DateTime? akhir)
    {
        using var ctx = _db.CreateContext();
        ctx.WfpContractHistories.Add(new WfpContractHistory
        {
            WorkforceProfileId = profile, ContractNumber = "PKWT-" + Guid.NewGuid().ToString("N")[..4], HistoryType = "Initial", ContractStatus = "Active",
            StartDate = mulai, EndDate = akhir, IsCurrent = true, RowVersion = Guid.NewGuid(), IsActive = true,
        });
        ctx.SaveChanges();
    }

    private void JadwalTetap(Guid profile)
    {
        using var ctx = _db.CreateContext();
        ctx.WfpWorkScheduleAssignments.Add(new WfpWorkScheduleAssignment
        {
            WorkforceProfileId = profile, WorkScheduleId = _jadwalKantor, AssignmentType = "Primary", EffectiveStartDate = new DateOnly(2026, 1, 1),
            IsPrimary = true, IsActive = true,
        });
        ctx.SaveChanges();
    }

    private void Roster(Guid profile, DateOnly sampai, string status = "Published")
    {
        using var ctx = _db.CreateContext();
        var periode = Guid.NewGuid();
        ctx.TrxRosterPeriods.Add(new TrxRosterPeriod
        {
            Id = periode, DepartmentId = _departemen, RosterPeriodCode = "R-" + periode.ToString()[..4], RosterPeriodName = "R", RosterStatus = status,
            IsPublished = status == "Published", VersionNumber = 1, PeriodStartDate = Hari.AddDays(-5), PeriodEndDate = sampai, IsActive = true,
        });
        var ra = new TrxRosterAssignment { Id = Guid.NewGuid(), RosterPeriodId = periode, WorkforceProfileId = profile, AssignmentStatus = status, IsActive = true };
        ctx.TrxRosterAssignments.Add(ra);
        for (var d = Hari.AddDays(-5); d <= sampai; d = d.AddDays(1))
        {
            var mulai = new DateTime(d.Year, d.Month, d.Day, 1, 0, 0, DateTimeKind.Utc);
            ctx.TrxShiftAssignments.Add(new TrxShiftAssignment
            {
                Id = Guid.NewGuid(), RosterAssignmentId = ra.Id, WorkforceProfileId = profile, ShiftDate = d, ScheduledStartAt = mulai,
                ScheduledEndAt = mulai.AddHours(9), AssignmentStatus = status, IsActive = true,
            });
        }
        ctx.SaveChanges();
    }

    private void SaldoCuti(Guid profile, decimal sisa)
    {
        using var ctx = _db.CreateContext();
        ctx.WfpLeaveBalances.Add(new WfpLeaveBalance
        {
            WorkforceProfileId = profile, LeaveTypeId = _cutiTahunan, Year = 2026, PeriodStartDate = new DateOnly(2026, 1, 1), PeriodEndDate = new DateOnly(2026, 12, 31),
            EntitlementDays = 12, AvailableDays = sisa, RemainingDays = sisa, BalanceStatus = "Active", IsActive = true,
        });
        ctx.SaveChanges();
    }

    private void SyaratStr(Guid jabatan)
    {
        using var ctx = _db.CreateContext();
        ctx.MstCredentialingRequirements.Add(new MstCredentialingRequirement
        {
            RequirementCode = "REQ-STR", RequirementName = "STR Perawat", RequirementType = "License", PositionId = jabatan, LicenseTypeId = _str,
            IsMandatory = true, IsActive = true,
        });
        ctx.SaveChanges();
    }

    private void Str(Guid profile, DateTime berlakuSampai)
    {
        using var ctx = _db.CreateContext();
        ctx.WfpCredentialLicenses.Add(new WfpCredentialLicense
        {
            WorkforceProfileId = profile, LicenseType = "STR", LicenseTypeId = _str, LicenseNumber = "STR-1", IssueDate = new DateTime(2022, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            ExpiredDate = berlakuSampai, IsActive = true,
        });
        ctx.SaveChanges();
    }

    /// <summary>Pegawai dengan seluruh butir wajib terisi; atasan memakai akun aktif.</summary>
    private (Guid Employee, Guid Profile) PegawaiLengkap(string nama)
    {
        var p = Pegawai(nama, new DateTime(2020, 3, 1, 0, 0, 0, DateTimeKind.Utc));
        Akun(p.Profile, p.Employee);
        Penempatan(p.Profile, _unit, _rs);
        Atasan(p.Profile, ProfilAtasan("Kepala " + nama, punyaAkun: true));
        Kontrak(p.Profile, new DateTime(2020, 3, 1, 0, 0, 0, DateTimeKind.Utc), null);
        JadwalTetap(p.Profile);
        SaldoCuti(p.Profile, 9);
        return p;
    }

    private HrdWorkforceDataReadinessService Svc()
    {
        var ctx = _db.CreateContext();
        return new HrdWorkforceDataReadinessService(ctx, new PayrollHrdSourceReader(ctx), new PayrollStatutoryPolicyResolver(ctx));
    }

    private async Task<WorkforceDataReadinessRowResponse> Baris(Guid employee, bool gaji = false)
    {
        var result = await Svc().GetDetailAsync(employee, gaji, Sekarang);
        Assert.True(result.Success, result.Message);
        return result.Data!;
    }

    private static WorkforceDataReadinessItemStatusResponse Butir(WorkforceDataReadinessRowResponse row, string code) =>
        row.Items.Single(x => x.Code == code);

    // ------------------------------------------------------------------ uji per butir

    [Fact]
    public async Task Pegawai_lengkap_seluruh_butir_hijau_dan_STR_tidak_wajib()
    {
        var p = PegawaiLengkap("Rina");

        var row = await Baris(p.Employee);

        Assert.True(row.IsComplete);
        Assert.Equal(7, row.ApplicableCount);
        Assert.Equal(7, row.CompletedCount);
        foreach (var code in new[] { I.Account, I.Placement, I.Manager, I.JoinDate, I.Contract, I.Schedule, I.LeaveBalance })
        {
            Assert.Equal(S.Complete, Butir(row, code).Status);
        }

        Assert.Equal(S.NotApplicable, Butir(row, I.License).Status);
        Assert.Equal("Jadwal tetap", Butir(row, I.Schedule).StatusLabel);
        Assert.Equal("Sisa 9 hari", Butir(row, I.LeaveBalance).Note);
        Assert.Equal("01-03-2020", Butir(row, I.JoinDate).StatusLabel);
        Assert.Equal("Rawat Inap Lt 3", row.OrganizationUnitName);
        Assert.DoesNotContain(row.Items, x => x.Code == I.Payroll);
    }

    [Fact]
    public async Task Pegawai_baru_tanpa_data_merah_dan_saldo_cuti_belum_berhak()
    {
        var p = Pegawai("Mira", new DateTime(2026, 4, 4, 0, 0, 0, DateTimeKind.Utc));

        var row = await Baris(p.Employee);

        Assert.False(row.IsComplete);
        Assert.Equal(S.Missing, Butir(row, I.Account).Status);
        Assert.Equal(S.Missing, Butir(row, I.Placement).Status);
        Assert.Equal(S.Missing, Butir(row, I.Manager).Status);
        Assert.Equal("Atasan", Butir(row, I.Manager).ShortLabel);
        Assert.Equal(S.Missing, Butir(row, I.Contract).Status);
        Assert.Equal(S.Missing, Butir(row, I.Schedule).Status);
        Assert.Equal(S.Complete, Butir(row, I.JoinDate).Status);

        var cuti = Butir(row, I.LeaveBalance);
        Assert.Equal(S.NotApplicable, cuti.Status);
        Assert.Equal("Belum berhak", cuti.StatusLabel);
        Assert.Contains("04-04-2027", cuti.Note);
        Assert.Null(cuti.ShortLabel);
        Assert.Equal(6, row.ApplicableCount);
        Assert.Equal(1, row.CompletedCount);

        var ringkasan = await Svc().GetSummaryAsync(false, Sekarang);
        Assert.Equal(1, ringkasan.UnderMinimumServiceCount);
        Assert.Equal(12, ringkasan.MinimumServiceMonths);
    }

    [Fact]
    public async Task Penempatan_tanpa_unit_kuning_dan_masalah_atasan_merah()
    {
        var tanpaUnit = Pegawai("Budi", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Penempatan(tanpaUnit.Profile, null, _rs);
        Atasan(tanpaUnit.Profile, ProfilAtasan("Kepala Tanpa Akun", punyaAkun: false));

        var tanpaRsUnit = Pegawai("Sari", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Penempatan(tanpaRsUnit.Profile, null, null);
        Atasan(tanpaRsUnit.Profile, ProfilAtasan("Kepala Tanpa Wewenang", punyaAkun: true), berwenang: false);

        var budi = await Baris(tanpaUnit.Employee);
        Assert.Equal(S.Partial, Butir(budi, I.Placement).Status);
        Assert.Equal("Unit belum diisi", Butir(budi, I.Placement).ShortLabel);
        Assert.Equal(S.Missing, Butir(budi, I.Manager).Status);
        Assert.Equal("Atasan tanpa akun", Butir(budi, I.Manager).ShortLabel);

        var sari = await Baris(tanpaRsUnit.Employee);
        Assert.Equal("RS & unit belum diisi", Butir(sari, I.Placement).ShortLabel);
        Assert.Equal("Atasan tanpa wewenang", Butir(sari, I.Manager).ShortLabel);
        Assert.NotNull(Butir(sari, I.Manager).ReferenceId);
    }

    [Fact]
    public async Task Jadwal_roster_terbit_hijau_segera_habis_kuning_dan_draf_tidak_dihitung()
    {
        var panjang = Pegawai("Ani", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Roster(panjang.Profile, Hari.AddDays(40));
        var pendek = Pegawai("Edo", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Roster(pendek.Profile, Hari.AddDays(5));
        var draf = Pegawai("Fia", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Roster(draf.Profile, Hari.AddDays(40), "Draft");

        Assert.Equal(S.Complete, Butir(await Baris(panjang.Employee), I.Schedule).Status);

        var kuning = Butir(await Baris(pendek.Employee), I.Schedule);
        Assert.Equal(S.Partial, kuning.Status);
        Assert.Equal("Jadwal habis 15-12-2026", kuning.ShortLabel);

        Assert.Equal(S.Missing, Butir(await Baris(draf.Employee), I.Schedule).Status);
    }

    [Fact]
    public async Task Kontrak_segera_berakhir_kuning_dan_kontrak_lewat_merah()
    {
        var segera = Pegawai("Gita", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Kontrak(segera.Profile, new DateTime(2025, 1, 9, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 9, 0, 0, 0, DateTimeKind.Utc));
        var lewat = Pegawai("Hadi", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Kontrak(lewat.Profile, new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc));

        var kuning = Butir(await Baris(segera.Employee), I.Contract);
        Assert.Equal(S.Partial, kuning.Status);
        Assert.Equal("Kontrak berakhir 09-01-2027", kuning.ShortLabel);

        var merah = Butir(await Baris(lewat.Employee), I.Contract);
        Assert.Equal(S.Missing, merah.Status);
        Assert.Equal("Berakhir", merah.StatusLabel);
    }

    [Fact]
    public async Task Saldo_cuti_belum_dibuka_merah_bila_masa_kerja_sudah_memenuhi()
    {
        var p = Pegawai("Indra", new DateTime(2019, 6, 1, 0, 0, 0, DateTimeKind.Utc));

        var cuti = Butir(await Baris(p.Employee), I.LeaveBalance);

        Assert.Equal(S.Missing, cuti.Status);
        Assert.Equal("Belum dibuka", cuti.StatusLabel);
        Assert.Equal("Saldo cuti 2026", cuti.ShortLabel);
    }

    [Fact]
    public async Task STR_SIP_wajib_hanya_untuk_jabatan_yang_diatur()
    {
        SyaratStr(_jabatanPerawat);
        var tanpaStr = Pegawai("Joko", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Penempatan(tanpaStr.Profile, _unit, _rs);
        var hampirHabis = Pegawai("Kiki", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Penempatan(hampirHabis.Profile, _unit, _rs);
        Str(hampirHabis.Profile, new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc));
        var staf = Pegawai("Lia", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Penempatan(staf.Profile, _unit, _rs, _jabatanStaf);

        var merah = Butir(await Baris(tanpaStr.Employee), I.License);
        Assert.Equal(S.Missing, merah.Status);
        Assert.Contains("STR Perawat", merah.Note);

        var kuning = Butir(await Baris(hampirHabis.Employee), I.License);
        Assert.Equal(S.Partial, kuning.Status);
        Assert.Equal("STR/SIP habis 20-12-2026", kuning.ShortLabel);

        var abu = Butir(await Baris(staf.Employee), I.License);
        Assert.Equal(S.NotApplicable, abu.Status);
        Assert.Equal("Jabatan/profesi ini tidak mewajibkan STR/SIP.", abu.Note);
    }

    [Fact]
    public async Task Data_gaji_hanya_dinilai_bila_diminta_dan_tidak_menentukan_lengkap()
    {
        var p = PegawaiLengkap("Maya");

        var row = await Baris(p.Employee, gaji: true);

        Assert.True(row.IsComplete);
        var gaji = Butir(row, I.Payroll);
        Assert.Equal(S.Missing, gaji.Status);
        Assert.Contains("penetapan gaji utama", gaji.Note);
        Assert.Contains("Profil pajak", gaji.Note);
    }

    // ------------------------------------------------------------------ daftar, ringkasan, pengaturan

    [Fact]
    public async Task Daftar_menyaring_status_butir_pencarian_dan_halaman()
    {
        PegawaiLengkap("Nina");
        var a = Pegawai("Oki", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Akun(a.Profile, a.Employee);
        var b = Pegawai("Putu", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc));
        Atasan(b.Profile, ProfilAtasan("Kepala Putu", punyaAkun: true));

        var bawaan = await Svc().GetListAsync(new WorkforceDataReadinessQuery(), Sekarang);
        Assert.True(bawaan.Success);
        Assert.Equal(2, bawaan.Data!.TotalData);
        Assert.DoesNotContain(bawaan.Data.Items, x => x.FullName == "Nina");

        var semua = await Svc().GetListAsync(new WorkforceDataReadinessQuery { Status = "All", PageSize = 2 }, Sekarang);
        Assert.Equal(3, semua.Data!.TotalData);
        Assert.Equal(2, semua.Data.TotalPage);
        Assert.Equal(2, semua.Data.Items.Count);

        var tanpaAtasan = await Svc().GetListAsync(new WorkforceDataReadinessQuery { Item = "MANAGER" }, Sekarang);
        Assert.Equal(new[] { "Oki" }, tanpaAtasan.Data!.Items.Select(x => x.FullName));

        var cari = await Svc().GetListAsync(new WorkforceDataReadinessQuery { Status = "All", Search = "nip-put" }, Sekarang);
        Assert.Equal(new[] { "Putu" }, cari.Data!.Items.Select(x => x.FullName));

        Assert.Equal(400, (await Svc().GetListAsync(new WorkforceDataReadinessQuery { Status = "Aneh" }, Sekarang)).StatusCode);
        Assert.Equal(400, (await Svc().GetListAsync(new WorkforceDataReadinessQuery { PageSize = 101 }, Sekarang)).StatusCode);
        Assert.Equal(400, (await Svc().GetListAsync(new WorkforceDataReadinessQuery { Item = "GAJI" }, Sekarang)).StatusCode);
    }

    [Fact]
    public async Task Detail_pegawai_nonaktif_404()
    {
        var p = Pegawai("Qori", new DateTime(2020, 1, 1, 0, 0, 0, DateTimeKind.Utc), aktif: false);

        var result = await Svc().GetDetailAsync(p.Employee, false, Sekarang);

        Assert.False(result.Success);
        Assert.Equal(404, result.StatusCode);
    }

    [Fact]
    public async Task Ringkasan_menghitung_butir_dan_pengaturan_sekali_isi()
    {
        PegawaiLengkap("Rudi");
        Pegawai("Sinta", new DateTime(2026, 9, 1, 0, 0, 0, DateTimeKind.Utc));
        using (var ctx = _db.CreateContext())
        {
            var kalender = Guid.NewGuid();
            ctx.MstWorkCalendars.Add(new MstWorkCalendar
            {
                Id = kalender, WorkCalendarCode = "WCL-2026", WorkCalendarName = "Kalender 2026", CalendarYear = 2026,
                StartDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc),
                TimeZoneId = "Asia/Jakarta", IsDefault = true, IsActive = true,
            });
            ctx.MstHolidays.Add(new MstHoliday
            {
                WorkCalendarId = kalender, HolidayCode = "LN-20261225", HolidayName = "Natal", HolidayType = "National",
                StartDate = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc), EndDate = new DateTime(2026, 12, 25, 0, 0, 0, DateTimeKind.Utc), IsActive = true,
            });
            ctx.TrxLeaveEntitlementPeriods.Add(new TrxLeaveEntitlementPeriod
            {
                PeriodCode = "LEP-2026", PeriodName = "Periode 2026", PeriodBasis = "CalendarYear", PeriodYear = 2026, PeriodStatus = "Open",
                StartDate = new DateOnly(2026, 1, 1), EndDate = new DateOnly(2026, 12, 31), IsActive = true,
            });
            foreach (var (jenis, _) in HrdWorkforceDataReadinessService.EmployeeRequestWorkflows.Where(x => x.RequestType != "ShiftSwap"))
            {
                var definisi = Guid.NewGuid();
                ctx.MstWorkflowDefinitions.Add(new MstWorkflowDefinition
                {
                    Id = definisi, WorkflowCode = "WF-" + jenis, WorkflowName = jenis, RequestType = jenis, WorkflowStatus = "Active", IsActive = true,
                });
                ctx.MstWorkflowSteps.Add(new MstWorkflowStep
                {
                    WorkflowDefinitionId = definisi, StepCode = "S1", StepName = "Atasan", StepOrder = 1, StepType = "Approval",
                    ApproverSourceType = "RequesterManager", IsActive = true,
                });
            }
            ctx.SaveChanges();
        }

        var ringkasan = await Svc().GetSummaryAsync(false, Sekarang);

        Assert.Equal(new DateOnly(2026, 12, 10), ringkasan.OperationalDate);
        Assert.Equal(2, ringkasan.ActiveEmployeeCount);
        Assert.Equal(1, ringkasan.CompleteCount);
        Assert.Equal(1, ringkasan.IncompleteCount);
        Assert.Equal(1, ringkasan.ItemCounts.Single(x => x.Code == I.Manager).MissingCount);
        Assert.Equal(1, ringkasan.ItemCounts.Single(x => x.Code == I.LeaveBalance).NotApplicableCount);
        Assert.DoesNotContain(ringkasan.ItemCounts, x => x.Code == I.Payroll);
        Assert.Single(ringkasan.Departments);
        Assert.Equal(1, ringkasan.OrganizationUnits.Single().EmployeeCount);

        var setup = ringkasan.SetupItems.ToDictionary(x => x.Code);
        Assert.False(setup[U.Calendar].IsReady);
        Assert.Contains("2026: 1 hari libur", setup[U.Calendar].Summary);
        Assert.Contains("Kalender 2027 belum dibuat", setup[U.Calendar].Summary);
        Assert.True(setup[U.LeavePolicy].IsReady);
        Assert.True(setup[U.LeavePeriodCurrent].IsReady);
        Assert.False(setup[U.LeavePeriodNext].IsReady);
        Assert.Equal(2027, setup[U.LeavePeriodNext].PeriodYear);
        Assert.Equal(WorkforceDataReadinessSetupActions.OpenLeavePeriod, setup[U.LeavePeriodNext].ActionType);
        Assert.False(setup[U.OvertimePolicy].IsReady);
        Assert.False(setup[U.Workflows].IsReady);
        Assert.Contains("Tukar shift", setup[U.Workflows].Summary);
        Assert.False(setup[U.LicenseRules].IsReady);
        Assert.False(setup[U.AttendanceLocation].IsReady);
        Assert.False(setup.ContainsKey(U.TaxPolicy));

        var denganGaji = await Svc().GetSummaryAsync(true, Sekarang);
        Assert.Contains(denganGaji.SetupItems, x => x.Code == U.TaxPolicy && x.IsPayroll && !x.IsReady);
        Assert.Contains(denganGaji.SetupItems, x => x.Code == U.PayrollPeriod && x.Label == "Periode payroll Desember 2026");
    }
}

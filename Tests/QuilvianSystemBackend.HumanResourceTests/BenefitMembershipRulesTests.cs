using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Organization.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.Workforce.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkforceCore.Models;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;
using QuilvianSystemBackend.Services.Features;
using QuilvianSystemBackend.Services.Logging;
using KatalogPaket = QuilvianSystemBackend.Areas.Corporate.HumanResource.BenefitManagement.Controllers.BenefitPlanController;
using MasterDto = QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.DTOs;
using MasterPaket = QuilvianSystemBackend.Areas.Corporate.HumanResource.MasterData.PayrollAndBenefit.Controllers.BenefitPlanController;

namespace QuilvianSystemBackend.Tests.HumanResource;

/// <summary>
/// PLAN-REPAIR-049 (16 Des 2026): aturan kepesertaan benefit yang dulu tersimpan tetapi tidak berjalan: batas tanggungan paket (M2),
/// kaitan tanggungan ke data keluarga yang dibaca registrasi (M3), plafon golongan (M5), masa kerja minimal (M6), dan verifikasi
/// sekali jalan (M7). Novi = kontrak golongan Profesional; Endang = tetap golongan Supervisory; Yudha = tanpa golongan.
/// </summary>
public sealed class BenefitMembershipRulesTests : PengelolaanTenagaKerjaUji
{
    private const string NikAqila = "3174015505200001";
    private readonly Guid _jenisRawat = Guid.NewGuid();
    private readonly Guid _jenisKlaim = Guid.NewGuid();
    private readonly Guid _paket = Guid.NewGuid();
    private static readonly DateTime HariIni = DateTime.UtcNow.AddHours(7).Date;

    public BenefitMembershipRulesTests()
    {
        using var ctx = Konteks();
        var (kontrak, tetap) = (Guid.NewGuid(), Guid.NewGuid());
        var (profesional, supervisor) = (Guid.NewGuid(), Guid.NewGuid());
        ctx.MstDepartments.Add(new MstDepartment { Id = Departemen, DepartmentCode = "DPT-KEP", DepartmentName = "Keperawatan", IsActive = true });
        ctx.Set<MstEmploymentType>().AddRange(
            new MstEmploymentType { Id = kontrak, EmploymentTypeCode = "KONTRAK", EmploymentTypeName = "Kontrak", IsActive = true },
            new MstEmploymentType { Id = tetap, EmploymentTypeCode = "TETAP", EmploymentTypeName = "Tetap", IsActive = true });
        ctx.Set<MstEmployeeGrade>().AddRange(
            new MstEmployeeGrade { Id = profesional, GradeCode = "GRD-PRO", GradeName = "Profesional", IsActive = true },
            new MstEmployeeGrade { Id = supervisor, GradeCode = "GRD-SPV", GradeName = "Supervisory", IsActive = true });
        Pegawai(ctx, "Novi", kontrak, HariIni.AddMonths(-14), profesional);
        Pegawai(ctx, "Endang", tetap, HariIni.AddYears(-4), supervisor);
        Pegawai(ctx, "Yudha", tetap, HariIni.AddMonths(-2), null);

        ctx.Set<MstBenefitType>().AddRange(
            new MstBenefitType { Id = _jenisRawat, BenefitTypeCode = "BFT-RAWAT", BenefitTypeName = "Fasilitas Berobat", BenefitCategory = "Medical", IsClaimBased = false, AllowsDependents = true, IsActive = true },
            new MstBenefitType { Id = _jenisKlaim, BenefitTypeCode = "BFT-KACA", BenefitTypeName = "Kacamata", BenefitCategory = "Optical", IsClaimBased = true, AllowsDependents = false, IsActive = true });
        ctx.MstBenefitPlans.Add(new MstBenefitPlan
        {
            Id = _paket, BenefitTypeId = _jenisRawat, BenefitPlanCode = "PKT-RS-STAF", BenefitPlanName = "Fasilitas Berobat Staf RS", BenefitCategory = "InHouse_HospitalCare",
            CoverageType = "Family", CurrencyCode = "IDR", CoverageLimitAmount = 15_000_000m, HospitalDiscountPercentage = 30m, MaximumDependents = 1, MinimumServiceMonths = 3, IsActive = true,
        });
        ctx.HrdBenefitGradeEligibilities.AddRange(
            new HrdBenefitGradeEligibility { BenefitPlanId = _paket, GradeLevelCode = "GRD-SPV", EmploymentTypeCode = "Permanent", SpecificAnnualLimit = 20_000_000m, InpatientRoomClass = "Kelas 1", IsActive = true },
            new HrdBenefitGradeEligibility { BenefitPlanId = _paket, GradeLevelCode = "GRD-PRO", EmploymentTypeCode = "Permanent", SpecificAnnualLimit = 15_000_000m, InpatientRoomClass = "Kelas 2", IsActive = true });
        ctx.SaveChanges();
    }

    private void Pegawai(ApplicationDbContext ctx, string nama, Guid jenis, DateTime bergabung, Guid? golongan)
    {
        ctx.MstEmployees.Add(new MstEmployee
        {
            Id = Guid.NewGuid(), WorkforceProfileId = P[nama].Wf, EmployeeCode = "EMP-" + nama, EmployeeNumber = "NIP-" + nama, FullName = nama,
            IdentityType = "KTP", IdentityNumber = "K-" + nama, Email = nama.ToLowerInvariant() + "@contoh.test", PrimaryDepartmentId = Departemen, EmploymentTypeId = jenis, JoinDate = bergabung, IsActive = true,
        });
        if (golongan is null) return;
        ctx.WfpSalaryAssignments.Add(new WfpSalaryAssignment
        {
            WorkforceProfileId = P[nama].Wf, SalaryStructureId = Guid.NewGuid(), SalaryGradeId = Guid.NewGuid(), EmployeeGradeId = golongan, BaseSalary = 8_500_000m,
            EffectiveStartDate = HariIni.AddMonths(-1), IsPrimary = true, IsActive = true,
        });
    }

    private static LoggerService Log(Guid pelaku) => new(NullLogger<LoggerService>.Instance, Pelaku.Sebagai(pelaku));
    private NumberSeriesAllocator Nomor() => new(new PabrikKonteks(Db));
    private EmployeeBenefitEnrollmentService Kepesertaan(ApplicationDbContext ctx) => new(ctx, Log(P["Hartini"].User), Nomor());
    private EmployeeBenefitDependentService Tanggungan(ApplicationDbContext ctx) => new(ctx, Log(P["Hartini"].User));
    private BenefitEnrollmentService LayananSaya(ApplicationDbContext ctx) => new(ctx, NullLogger<BenefitEnrollmentService>.Instance, Nomor(), new BpjsMati());
    private static BenefitPlanService Katalog(ApplicationDbContext ctx) => new(ctx, NullLogger<BenefitPlanService>.Instance, new BpjsMati());

    private CreateEmployeeBenefitEnrollmentRequest Ajuan(string nama, DateTime? mulai = null) =>
        new() { WorkforceProfileId = P[nama].Wf, BenefitPlanId = _paket, EnrollmentDate = HariIni, EffectiveStartDate = mulai ?? HariIni };

    private async Task<EmployeeBenefitEnrollmentResponse> Aktif(string nama)
    {
        EmployeeBenefitEnrollmentResponse ajuan;
        using (var ctx = Konteks()) ajuan = await Kepesertaan(ctx).CreateAndSubmitAsync(Ajuan(nama), P["Yudha"].User, default);
        using var setuju = Konteks();
        return await Kepesertaan(setuju).ApproveAsync(ajuan.Id, new EnrollmentTransitionRequest { RowVersion = ajuan.RowVersion }, P["Hartini"].User, default);
    }

    private static CreateEssDependentRequestDto Keluarga(string hubungan, string nik, string nama, int umur) => new()
    {
        NationalIdNumber = nik, FamilyCardNumber = "3174010101010001", DependentName = nama, RelationshipType = hubungan,
        BirthDate = HariIni.AddYears(-umur).AddDays(-10), Gender = hubungan == "Spouse" ? "Male" : "Female",
    };

    private async Task<Guid> AjukanKeluarga(string hubungan, string nik, string nama, int umur)
    {
        using var ctx = Konteks();
        return (await LayananSaya(ctx).CreateEssDependentAsync(P["Novi"].Wf, Keluarga(hubungan, nik, nama, umur), P["Novi"].User, default)).Id;
    }

    private async Task<BenefitDependentDetailDto> Putuskan(Guid id, string keputusan, decimal? plafon = null, string? alasan = null)
    {
        using var ctx = Konteks();
        return await LayananSaya(ctx).VerifyDependentAsync(id, new VerifyDependentRequestDto { VerificationStatus = keputusan, CoverageLimitAmount = plafon, RejectionReason = alasan }, P["Hartini"].User, default);
    }

    // M5: aturan golongan.
    [Fact]
    public async Task Plafon_golongan_dipakai_saat_kepesertaan_disetujui()
    {
        var hasil = await Aktif("Endang");
        Assert.Equal("Active", hasil.EnrollmentStatus);
        Assert.Equal(20_000_000m, hasil.CoverageLimitAmount);
        Assert.Equal(20_000_000m, hasil.RemainingAmount);
        Assert.Equal("Supervisory", hasil.ApplicableGradeName);
        Assert.Equal("Kelas 1", hasil.ApplicableRoomClass);
        Assert.True(hasil.IsGradeRuleApplied);

        using var ctx = Konteks();
        var hak = await new BenefitInHouseService(ctx, NullLogger<BenefitInHouseService>.Instance, Nomor()).InquireCoverageAsync(new InHouseCoverageInquiryQuery { WorkforceProfileId = P["Endang"].Wf }, default);
        Assert.Equal("Kelas 1", hak.InpatientRoomClass);
    }

    [Fact]
    public async Task Pegawai_kontrak_memakai_plafon_paket_bila_aturan_golongannya_hanya_untuk_pegawai_tetap()
    {
        var hasil = await Aktif("Novi");
        Assert.Equal(15_000_000m, hasil.CoverageLimitAmount);
        Assert.False(hasil.IsGradeRuleApplied);
        Assert.Null(hasil.ApplicableRoomClass);

        using (var ctx = Konteks())
        {
            ctx.HrdBenefitGradeEligibilities.Add(new HrdBenefitGradeEligibility { BenefitPlanId = _paket, GradeLevelCode = "GRD-PRO", EmploymentTypeCode = "Contract", SpecificAnnualLimit = 9_000_000m, InpatientRoomClass = "Kelas 3", IsActive = true });
            ctx.SaveChanges();
        }
        using var baca = Konteks();
        var paket = baca.MstBenefitPlans.AsNoTracking().Single();
        var berlaku = await BenefitPlanCoverageResolver.ResolveAsync(baca, paket, P["Novi"].Wf, false, default);
        Assert.Equal(9_000_000m, berlaku.CoverageLimitAmount);
        Assert.Equal("Kelas 3", berlaku.InpatientRoomClass);
        // Kepesertaan yang sudah aktif tidak ikut berubah.
        Assert.Equal(15_000_000m, baca.TrxEmployeeBenefitEnrollments.AsNoTracking().Single().CoverageLimitAmount);
    }

    // M5: persetujuan gaji hanya disyaratkan bila kebijakan Penggajian menyala (PAY-BE-FIX-008, bawaan mati).
    [Fact]
    public async Task Golongan_dari_gaji_yang_belum_disetujui_hanya_diabaikan_bila_kebijakan_mensyaratkannya()
    {
        using var ctx = Konteks();
        var paket = ctx.MstBenefitPlans.AsNoTracking().Single();
        Assert.Equal(20_000_000m, (await BenefitPlanCoverageResolver.ResolveAsync(ctx, paket, P["Endang"].Wf, false, default)).CoverageLimitAmount);
        Assert.Equal(15_000_000m, (await BenefitPlanCoverageResolver.ResolveAsync(ctx, paket, P["Endang"].Wf, true, default)).CoverageLimitAmount);
        var gaji = ctx.WfpSalaryAssignments.Single(x => x.WorkforceProfileId == P["Endang"].Wf);
        (gaji.ApprovedAt, gaji.ApprovedByUserId) = (DateTime.UtcNow, P["Hartini"].User);
        ctx.SaveChanges();
        Assert.Equal(20_000_000m, (await BenefitPlanCoverageResolver.ResolveAsync(ctx, paket, P["Endang"].Wf, true, default)).CoverageLimitAmount);
    }

    // M6: masa kerja minimal.
    [Fact]
    public async Task Masa_kerja_kurang_ditolak_dan_diterima_bila_mulai_berlaku_sesudah_cukup()
    {
        using (var ctx = Konteks())
        {
            var galat = await Assert.ThrowsAsync<EmployeeBenefitValidationException>(() => Kepesertaan(ctx).CreateAndSubmitAsync(Ajuan("Yudha"), P["Hartini"].User, default));
            Assert.Contains("baru 2 bulan", galat.Message);
            Assert.Contains("3 bulan bekerja", galat.Message);
        }
        using (var cek = Konteks()) Assert.Empty(cek.TrxEmployeeBenefitEnrollments);

        using var nanti = Konteks();
        var ajuan = await Kepesertaan(nanti).CreateAndSubmitAsync(Ajuan("Yudha", HariIni.AddMonths(1)), P["Hartini"].User, default);
        Assert.Equal("Submitted", ajuan.EnrollmentStatus);

        // M17: pesan menyebut tanggal setempat, bukan tanggal UTC yang mundur sehari.
        using var setuju = Konteks();
        var disetujui = await Kepesertaan(setuju).ApproveAsync(ajuan.Id, new EnrollmentTransitionRequest { RowVersion = ajuan.RowVersion }, P["Hartini"].User, default);
        Assert.Equal("Approved", disetujui.EnrollmentStatus);
        using var aktifkan = Konteks();
        var belum = await Assert.ThrowsAsync<EmployeeBenefitValidationException>(() => Kepesertaan(aktifkan).ActivateAsync(ajuan.Id, new EnrollmentTransitionRequest { RowVersion = disetujui.RowVersion }, P["Hartini"].User, default));
        Assert.Contains(HariIni.AddMonths(1).ToString("d MMMM yyyy", new System.Globalization.CultureInfo("id-ID")), belum.Message);
    }

    // M3: tanggungan dari Layanan Saya dikenali registrasi.
    [Fact]
    public async Task Tanggungan_layanan_saya_dikenali_registrasi_sesudah_diverifikasi()
    {
        await Aktif("Novi");
        var aqila = await AjukanKeluarga("Child", NikAqila, "Aqila", 6);
        using (var ctx = Konteks()) Assert.Empty(ctx.WfpFamilyMembers);

        await Putuskan(aqila, "Verified", 5_000_000m);

        using var baca = Konteks();
        var anggota = Assert.Single(baca.WfpFamilyMembers.AsNoTracking());
        Assert.Equal("Aqila", anggota.FullName);
        Assert.Equal(NikAqila, anggota.IdentityNumber);
        Assert.Equal(anggota.Id, baca.TrxEmployeeBenefitDependents.AsNoTracking().Single().FamilyMemberId);
        var dikenali = Assert.Single(await new EmployeeBenefitEligibilityService(baca).ListFamilyMembersByWorkforceAsync(P["Novi"].Wf, default));
        Assert.Equal(BenefitDependentVerificationCodes.Verified, dikenali.DependentVerification);
        Assert.True(dikenali.CoveredByPlan);
    }

    [Fact]
    public async Task Verifikasi_memakai_data_keluarga_yang_sudah_ada_bila_nik_sama()
    {
        await Aktif("Novi");
        var sudahAda = Guid.NewGuid();
        using (var ctx = Konteks())
        {
            ctx.WfpFamilyMembers.Add(new WfpFamilyMember { Id = sudahAda, WorkforceProfileId = P["Novi"].Wf, Relationship = "Child", FullName = "Aqila Putri", IdentityType = "KTP", IdentityNumber = NikAqila, IsActive = true });
            ctx.SaveChanges();
        }
        await Putuskan(await AjukanKeluarga("Child", NikAqila, "Aqila", 6), "Verified", 5_000_000m);

        using var baca = Konteks();
        Assert.Single(baca.WfpFamilyMembers.AsNoTracking());
        Assert.Equal(sudahAda, baca.TrxEmployeeBenefitDependents.AsNoTracking().Single().FamilyMemberId);
    }

    [Fact]
    public async Task Tanggungan_lama_tanpa_kaitan_dihubungkan_saat_kepesertaan_disetujui()
    {
        EmployeeBenefitEnrollmentResponse ajuan;
        using (var ctx = Konteks()) ajuan = await Kepesertaan(ctx).CreateAndSubmitAsync(Ajuan("Novi"), P["Yudha"].User, default);
        using (var ctx = Konteks())
        {
            ctx.TrxEmployeeBenefitDependents.Add(new TrxEmployeeBenefitDependent
            {
                EmployeeBenefitEnrollmentId = ajuan.Id, WorkforceProfileId = P["Novi"].Wf, DependentName = "Aqila", RelationshipType = "Child", NationalIdNumber = NikAqila,
                VerificationStatus = "Verified", DependentStatus = "Verified", BirthDate = DateTime.SpecifyKind(HariIni.AddYears(-6), DateTimeKind.Utc), CoverageLimitAmount = 10_000_000m, IsActive = true,
            });
            ctx.SaveChanges();
        }
        using (var ctx = Konteks())
            await Kepesertaan(ctx).ApproveAsync(ajuan.Id, new EnrollmentTransitionRequest { RowVersion = ajuan.RowVersion }, P["Hartini"].User, default);

        using var baca = Konteks();
        var dikenali = Assert.Single(await new EmployeeBenefitEligibilityService(baca).ListFamilyMembersByWorkforceAsync(P["Novi"].Wf, default));
        Assert.Equal(BenefitDependentVerificationCodes.Verified, dikenali.DependentVerification);
    }

    // M7: verifikasi hanya sekali; kuota tidak menghitung yang ditolak atau berakhir.
    [Fact]
    public async Task Tanggungan_yang_sudah_diputuskan_tidak_dapat_diverifikasi_ulang_dan_plafon_terpakai_tetap()
    {
        await Aktif("Novi");
        var aqila = await AjukanKeluarga("Child", NikAqila, "Aqila", 6);
        await Putuskan(aqila, "Verified", 5_000_000m);
        using (var pakai = Konteks())
        {
            var d = pakai.TrxEmployeeBenefitDependents.Single();
            (d.UsedAmount, d.RemainingAmount) = (2_000_000m, 3_000_000m);
            pakai.SaveChanges();
        }

        var galat = await Assert.ThrowsAsync<InvalidOperationException>(() => Putuskan(aqila, "Verified", 10_000_000m));
        Assert.Contains("sudah diputuskan", galat.Message);
        using var baca = Konteks();
        Assert.Equal(3_000_000m, baca.TrxEmployeeBenefitDependents.AsNoTracking().Single().RemainingAmount);
    }

    [Fact]
    public async Task Pasangan_yang_ditolak_dapat_diajukan_lagi_dan_pasangan_kedua_ditolak()
    {
        await Aktif("Novi");
        var pertama = await AjukanKeluarga("Spouse", "3174010101900001", "Dimas", 33);
        await Putuskan(pertama, "Rejected", alasan: "Buku nikah belum dilampirkan, mohon ajukan lagi.");
        var kedua = await AjukanKeluarga("Spouse", "3174010101900001", "Dimas", 33);
        var galat = await Assert.ThrowsAsync<InvalidOperationException>(() => AjukanKeluarga("Spouse", "3174010101900002", "Lain", 34));
        Assert.Contains("maksimal 1 pasangan", galat.Message);
        Assert.Equal("Verified", (await Putuskan(kedua, "Verified", 5_000_000m)).VerificationStatus);
    }

    [Fact]
    public async Task Pengajuan_baru_menempel_ke_kepesertaan_aktif_bukan_yang_dibatalkan()
    {
        using (var ctx = Konteks())
        {
            ctx.TrxEmployeeBenefitEnrollments.Add(new TrxEmployeeBenefitEnrollment
            {
                WorkforceProfileId = P["Novi"].Wf, BenefitPlanId = _paket, EnrollmentNumber = "BEN-LAMA", EnrollmentStatus = "Cancelled", CoverageLevel = "Family", CurrencyCode = "IDR",
                EffectiveStartDate = HariIni, CreateDateTime = DateTime.UtcNow.AddDays(1),
            });
            ctx.SaveChanges();
        }
        var aktif = await Aktif("Novi");
        await AjukanKeluarga("Child", NikAqila, "Aqila", 6);
        using var baca = Konteks();
        Assert.Equal(aktif.Id, baca.TrxEmployeeBenefitDependents.AsNoTracking().Single().EmployeeBenefitEnrollmentId);
    }

    // M2: batas tanggungan.
    [Fact]
    public async Task Batas_tanggungan_dibaca_dari_paket_saat_ini_dan_ditegakkan_di_dua_jalur()
    {
        using (var ctx = Konteks()) { ctx.MstBenefitPlans.Single().MaximumDependents = 0; ctx.SaveChanges(); }
        var aktif = await Aktif("Novi");
        Assert.Equal(0, aktif.MaximumDependents);
        var (anak, pasangan) = (Guid.NewGuid(), Guid.NewGuid());
        using (var ctx = Konteks())
        {
            ctx.WfpFamilyMembers.AddRange(
                new WfpFamilyMember { Id = anak, WorkforceProfileId = P["Novi"].Wf, Relationship = "Child", FullName = "Aqila", BirthDate = HariIni.AddYears(-6), IdentityNumber = NikAqila, IsActive = true },
                new WfpFamilyMember { Id = pasangan, WorkforceProfileId = P["Novi"].Wf, Relationship = "Spouse", FullName = "Dimas", BirthDate = HariIni.AddYears(-33), IdentityNumber = "3174010101900001", IsActive = true });
            ctx.SaveChanges();
        }
        using (var ctx = Konteks())
        {
            var galat = await Assert.ThrowsAsync<EmployeeBenefitValidationException>(() => Tanggungan(ctx).CreateAsync(aktif.Id, new CreateEmployeeBenefitDependentRequest { FamilyMemberId = anak }, P["Yudha"].User, default));
            Assert.Contains("Maksimal Tanggungan", galat.Message);
        }

        // Paket dilengkapi: kepesertaan lama ikut tanpa dibuat ulang.
        using (var ctx = Konteks())
        {
            var paket = ctx.MstBenefitPlans.AsNoTracking().Single();
            await Katalog(ctx).UpdateBenefitPlanAsync(_paket, new UpdateBenefitPlanRequestDto
            {
                BenefitPlanName = paket.BenefitPlanName, BenefitCategory = paket.BenefitCategory, CoverageTier = paket.CoverageTier, CoverageLimitAmount = paket.CoverageLimitAmount,
                HospitalDiscountPercentage = 30m, MinimumServiceMonths = 3, MaximumDependents = 1, IsActive = true,
            }, P["Hartini"].User, default);
        }
        using (var ctx = Konteks()) Assert.Equal(1, (await Kepesertaan(ctx).GetByIdAsync(aktif.Id, P["Hartini"].User, default)).MaximumDependents);
        EmployeeBenefitDependentResponse dibuat;
        using (var ctx = Konteks()) dibuat = await Tanggungan(ctx).CreateAsync(aktif.Id, new CreateEmployeeBenefitDependentRequest { FamilyMemberId = anak }, P["Yudha"].User, default);
        using (var ctx = Konteks())
        {
            var galat = await Assert.ThrowsAsync<EmployeeBenefitValidationException>(() => Tanggungan(ctx).CreateAsync(aktif.Id, new CreateEmployeeBenefitDependentRequest { FamilyMemberId = pasangan }, P["Yudha"].User, default));
            Assert.Contains("batas 1", galat.Message);
        }

        // M18: tanggal lahir (kolom date) disimpan sebagai UTC; tanpa itu PostgreSQL menolak dan layar menyebutnya "sudah terdaftar".
        using (var ctx = Konteks())
            Assert.Equal(QuilvianSystemBackend.Helpers.QuilvianSystemBackend.Helpers.AppDateTimeHelper.OperationalDateToUtc(HariIni.AddYears(-6)), ctx.TrxEmployeeBenefitDependents.AsNoTracking().Single().BirthDate);

        // M4: status verifikasi jalur Kepesertaan ikut tercatat, sehingga layar Verifikasi Tanggungan dan Layanan Saya sejalan.
        using (var ctx = Konteks()) dibuat = await Tanggungan(ctx).RequestVerificationAsync(aktif.Id, dibuat.Id, new DependentTransitionRequest { RowVersion = dibuat.RowVersion }, P["Yudha"].User, default);
        using (var ctx = Konteks())
        {
            var antrean = Assert.Single((await LayananSaya(ctx).GetPendingDependentVerificationsAsync(new PendingDependentVerificationQuery { Page = 1, PageSize = 10 }, default)).Items);
            Assert.Equal("Child", antrean.RelationshipType);
            Assert.Equal(6, antrean.AgeYears);
        }
        await Putuskan(dibuat.Id, "Verified", 5_000_000m);

        // Jalur Layanan Saya: pasangan masih boleh diajukan, tetapi tidak dapat melebihi batas paket saat diverifikasi.
        var ajuan = await AjukanKeluarga("Spouse", "3174010101900001", "Dimas", 33);
        var penuh = await Assert.ThrowsAsync<InvalidOperationException>(() => Putuskan(ajuan, "Verified", 5_000_000m));
        Assert.Contains("batas paketnya", penuh.Message);
    }

    [Fact]
    public async Task Paket_pegawai_saja_atau_jenis_tanpa_tanggungan_menolak_batas_tanggungan()
    {
        using var ctx = Konteks();
        CreateBenefitPlanRequestDto Paket(Guid jenis, string cakupan, int batas) => new()
        {
            BenefitTypeId = jenis, BenefitPlanCode = "PKT-BARU", BenefitPlanName = "Paket Baru", BenefitCategory = "InHouse_HospitalCare", CoverageTier = "Basic", CoverageType = cakupan,
            CoverageLimitAmount = 10_000_000m, MaximumDependents = batas,
        };
        Assert.Contains("Pegawai Saja", (await Assert.ThrowsAsync<InvalidOperationException>(() => Katalog(ctx).CreateBenefitPlanAsync(Paket(_jenisRawat, "Individual", 2), P["Hartini"].User, default))).Message);
        Assert.Contains("Kacamata", (await Assert.ThrowsAsync<InvalidOperationException>(() => Katalog(ctx).CreateBenefitPlanAsync(Paket(_jenisKlaim, "Family", 2), P["Hartini"].User, default))).Message);
        Assert.Equal(2, (await Katalog(ctx).CreateBenefitPlanAsync(Paket(_jenisRawat, "Family", 2), P["Hartini"].User, default)).MaximumDependents);
    }

    // M10: kode kembar dengan huruf kecil.
    [Fact]
    public async Task Kode_paket_dan_golongan_kembar_dengan_huruf_kecil_ditolak()
    {
        using var ctx = Konteks();
        var paket = await Assert.ThrowsAsync<InvalidOperationException>(() => Katalog(ctx).CreateBenefitPlanAsync(
            new CreateBenefitPlanRequestDto { BenefitTypeId = _jenisRawat, BenefitPlanCode = "pkt-rs-staf", BenefitPlanName = "Kembar", BenefitCategory = "InHouse_HospitalCare", CoverageType = "Family" }, P["Hartini"].User, default));
        Assert.Contains("sudah terdaftar", paket.Message);
        await Assert.ThrowsAsync<InvalidOperationException>(() => Katalog(ctx).AddGradeEligibilityAsync(
            new CreateBenefitGradeEligibilityRequestDto { BenefitPlanId = _paket, GradeLevelCode = "grd-spv", EmploymentTypeCode = "Permanent", InpatientRoomClass = "VIP" }, P["Hartini"].User, default));
    }

    // M13: aturan golongan yang dinonaktifkan tetap terlihat dan dapat dipakai lagi.
    [Fact]
    public async Task Aturan_golongan_nonaktif_tetap_terlihat_dan_dapat_diaktifkan_lagi()
    {
        Guid id;
        using (var ctx = Konteks()) id = ctx.HrdBenefitGradeEligibilities.Single(x => x.GradeLevelCode == "GRD-SPV").Id;
        using (var ctx = Konteks()) await Katalog(ctx).DeleteGradeEligibilityAsync(id, P["Hartini"].User, default);
        using (var ctx = Konteks())
        {
            Assert.False((await Katalog(ctx).GetGradeEligibilitiesAsync(_paket, null, default)).Single(x => x.Id == id).IsActive);
            var baru = new CreateBenefitGradeEligibilityRequestDto { BenefitPlanId = _paket, GradeLevelCode = "GRD-SPV", EmploymentTypeCode = "Permanent", InpatientRoomClass = "VIP", SpecificAnnualLimit = 25_000_000m };
            Assert.Contains("aktifkan kembali", (await Assert.ThrowsAsync<InvalidOperationException>(() => Katalog(ctx).AddGradeEligibilityAsync(baru, P["Hartini"].User, default))).Message);
            // Baris warisan yang terlanjur dihapus tidak menghalangi pembuatan ulang.
            ctx.HrdBenefitGradeEligibilities.Single(x => x.Id == id).IsDelete = true;
            ctx.SaveChanges();
            var hasil = await Katalog(ctx).AddGradeEligibilityAsync(baru, P["Hartini"].User, default);
            Assert.Equal((id, true, 25_000_000m), (hasil.Id, hasil.IsActive, hasil.SpecificAnnualLimit));
        }
    }

    // M12: pesan aturan bisnis sampai ke layar sebagai 400, bukan 500.
    [Fact]
    public void Controller_paket_menerjemahkan_galat_aturan_bisnis() =>
        Assert.NotNull(Attribute.GetCustomAttribute(typeof(KatalogPaket), typeof(QuilvianSystemBackend.Shared.HumanResource.Helpers.HrDomainExceptionFilterAttribute)));

    // M8: paket dari Data Master masuk lapisan yang benar.
    [Theory]
    [InlineData(true, "InHouse_HospitalCare")]
    [InlineData(false, "Private_Insurance")]
    public async Task Paket_dari_data_master_tampil_di_katalog_dengan_lapisan_sesuai_jenisnya(bool rawat, string lapisan)
    {
        using (var ctx = Konteks())
        {
            var hasil = await new MasterPaket(ctx, Log(P["Hartini"].User)) { ControllerContext = new ControllerContext { HttpContext = Pelaku.Sebagai(P["Hartini"].User).HttpContext! } }
                .CreateBenefitPlan(new MasterDto.CreateBenefitPlanRequest { BenefitTypeId = rawat ? _jenisRawat : _jenisKlaim, BenefitPlanName = "Paket Data Master", CoverageType = "Individual", CurrencyCode = "IDR", CoverageLimitAmount = 5_000_000m });
            Assert.True(hasil is ObjectResult { StatusCode: 200 or 201 }, (hasil as ObjectResult)?.Value is { } v ? System.Text.Json.JsonSerializer.Serialize(v) : hasil.ToString());
        }
        using var baca = Konteks();
        Assert.Equal(lapisan, baca.MstBenefitPlans.AsNoTracking().Single(x => x.BenefitPlanName == "Paket Data Master").BenefitCategory);
        Assert.Contains(await Katalog(baca).GetBenefitPlansAsync(new BenefitPlanFilterDto(), default), x => x.BenefitPlanName == "Paket Data Master");
    }

    private sealed class BpjsMati : IBpjsFeatureGate
    {
        public bool IsEnabled => false;
        public string DisabledMessage => "BPJS nonaktif";
    }
}

using Microsoft.EntityFrameworkCore;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Constants;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.AttendanceManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.DTOs;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Seeders;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.BusinessTravelManagement.Services;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.ExpenseManagement.Models;
using QuilvianSystemBackend.Areas.Corporate.HumanResource.WorkflowManagement.DTOs;
using QuilvianSystemBackend.Areas.Platform.NumberSeriesManagement.Services;
using QuilvianSystemBackend.Repositories;

namespace QuilvianSystemBackend.Tests.HumanResource;

// PLAN-REPAIR-048 M1–M6 (HRD-DEC-189, 190, 191, 192) — master terisi, SPPD atas nama pegawai, nota tersimpan, uang muka satu kali
// dengan dua pintu, hari dinas tercatat di presensi, dan pembekuan yang tidak terbalik.
public sealed class TravelMoneyRulesTests : PengelolaanTenagaKerjaUji
{
    private static readonly DateOnly Berangkat = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7)).AddDays(5);

    public TravelMoneyRulesTests()
    {
        using var ctx = Db.CreateContext();
        BusinessTravelWorkflowDefinitionSeeder.SeedAsync(ctx).GetAwaiter().GetResult();
        TravelMasterDataSeeder.SeedAsync(ctx).GetAwaiter().GetResult();
    }

    private static BusinessTravelRequestService Sppd(ApplicationDbContext ctx, Guid pelaku) =>
        new(ctx, new TravelBudgetAndConflictValidationService(ctx), new MstTravelAllowanceRateService(ctx), Alur(ctx, pelaku), new TravelAttendanceAndRosterLockService(ctx));

    private MissingReceiptDeclarationService Nota(ApplicationDbContext ctx) => new(ctx, new NumberSeriesAllocator(new PabrikKonteks(Db)));

    private Guid Zona(string kode) { using var ctx = Db.CreateContext(); return ctx.MstTravelDestinationZones.Single(z => z.DestinationZoneCode == kode).Id; }

    private async Task<BusinessTravelDetailResponseDto> BuatAsync(string pelaku, string? bertugas = null, DateOnly? mulai = null)
    {
        await using var ctx = Konteks();
        return await Sppd(ctx, P[pelaku].User).CreateRequestAsync(new CreateBusinessTravelRequestDto
        {
            WorkforceProfileId = bertugas == null ? null : P[bertugas].Wf, TravelTitle = "Pendampingan pasien rujukan", TravelPurpose = "Rujukan ke RS Bandung",
            Origin = "Jakarta", Destination = "Bandung", StartDate = mulai ?? Berangkat, EndDate = (mulai ?? Berangkat).AddDays(1), DestinationZoneId = Zona("ZONA2"),
            EstimatedTransportationAmount = 1_200_000m, EstimatedAccommodationAmount = 900_000m, EstimatedOtherAmount = 100_000m,
        }, P[pelaku].User, P[pelaku].Wf);
    }

    private async Task<BusinessTravelDetailResponseDto> AjukanAsync(Guid id, string pelaku)
    {
        await using var ctx = Konteks();
        return await Sppd(ctx, P[pelaku].User).SubmitRequestAsync(id, P[pelaku].User, P[pelaku].Wf);
    }

    private async Task SetujuiAsync(string pelaku)
    {
        await using var ctx = Konteks();
        var tugas = Assert.Single((await new Areas.Corporate.HumanResource.WorkflowManagement.Services.ApprovalInboxQueryService(ctx).GetInboxAsync(P[pelaku].User, null, null, null, null, 1, 25)).Items!);
        var r = await Kotak(ctx, pelaku).ApproveAsync(tugas.StepInstanceId, new ApproveActionRequestDto(), P[pelaku].User);
        Assert.True(r.Success, r.Message);
    }

    private async Task<Guid> SppdDisetujuiAsync(DateOnly? mulai = null)
    {
        var id = (await BuatAsync("Yudha", mulai: mulai)).Id;
        await AjukanAsync(id, "Yudha");
        await SetujuiAsync("Hartini");
        return id;
    }

    private async Task<TravelAdvanceResponseDto> UangMukaAsync(Guid id, decimal nominal)
    {
        await using var ctx = Konteks();
        return await new TravelAdvanceRequestService(ctx).CreateAdvanceRequestAsync(new CreateTravelAdvanceRequestDto { BusinessTravelRequestId = id, RequestedAmount = nominal }, P["Yudha"].User, P["Yudha"].Wf);
    }

    private async Task<TravelAdvanceResponseDto> PintuAsync(Guid id, string pelaku, bool keuangan, decimal nominal)
    {
        await using var ctx = Konteks();
        return await new AdvanceApprovalAndVoucherService(ctx).ApproveAdvanceAsync(id, new ApproveAdvanceRequestDto { ApprovedAmount = nominal }, P[pelaku].User, keuangan);
    }

    // M1
    [Fact]
    public async Task Master_terisi_sekali_dan_tidak_menimpa_isian_admin()
    {
        using (var ctx = Db.CreateContext())
        {
            ctx.MstTravelDestinationZones.Single(z => z.DestinationZoneCode == "ZONA1").DestinationZoneName = "Jabodetabek";
            ctx.SaveChanges();
        }

        await using var lagi = Db.CreateContext();
        Assert.Equal(0, await TravelMasterDataSeeder.SeedAsync(lagi));
        Assert.Equal("Jabodetabek", lagi.MstTravelDestinationZones.AsNoTracking().Single(z => z.DestinationZoneCode == "ZONA1").DestinationZoneName);
        Assert.Equal(3, await lagi.MstTravelDestinationZones.CountAsync());
        Assert.Equal(4, await lagi.MstExpenseCategories.CountAsync());
    }

    // M1 — semua kolom rujukan menunjuk master yang benar-benar ada.
    [Fact]
    public async Task Sppd_dan_tarif_menunjuk_master_yang_ada()
    {
        var sppd = await BuatAsync("Yudha");
        Assert.Equal(1_000_000m, sppd.EstimatedAllowanceAmount);
        Assert.Equal(3_200_000m, sppd.EstimatedTotalAmount);

        await using var ctx = Konteks();
        var tarif = new MstTravelAllowanceRateService(ctx);
        var dto = new ConfigureTravelRateDto { DestinationZoneId = Zona("ZONA2"), AllowanceRateCode = "UH-Z2", AllowanceRateName = "Uang Harian Zona 2", RateAmount = 600_000m };
        await tarif.ConfigureRateAsync(dto, P["Hartini"].User);
        var kembar = await Assert.ThrowsAsync<InvalidOperationException>(() => tarif.ConfigureRateAsync(dto, P["Hartini"].User));
        Assert.Contains("sudah dipakai", kembar.Message);

        var simpan = await ctx.TrxBusinessTravelRequests.AsNoTracking().SingleAsync(x => x.Id == sppd.Id);
        Assert.True(await ctx.MstTravelTypes.AnyAsync(x => x.Id == simpan.TravelTypeId));
        Assert.Equal(Departemen, simpan.DepartmentId);
        var rate = await ctx.MstTravelAllowanceRates.AsNoTracking().SingleAsync();
        Assert.True(await ctx.MstTravelPolicies.AnyAsync(x => x.Id == rate.TravelPolicyId));
        Assert.True(await ctx.MstTravelExpenseCategories.AnyAsync(x => x.Id == rate.TravelExpenseCategoryId));
    }

    // M15 — tarif yang salah isi dapat dihapus; kodenya dapat dipakai lagi dan tarif bernominal 0 ditolak kontrak.
    [Fact]
    public async Task Tarif_salah_isi_dapat_dihapus_dan_kodenya_dipakai_lagi()
    {
        await using var ctx = Konteks();
        var tarif = new MstTravelAllowanceRateService(ctx);
        var dto = new ConfigureTravelRateDto { DestinationZoneId = Zona("ZONA2"), AllowanceRateCode = "UH-Z2", AllowanceRateName = "Uang Harian Zona 2", RateAmount = 5_000_000m };
        var salah = await tarif.ConfigureRateAsync(dto, P["Hartini"].User);
        await tarif.RemoveRateAsync(salah.Id, P["Hartini"].User);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => tarif.RemoveRateAsync(salah.Id, P["Hartini"].User));

        dto.RateAmount = 600_000m;
        await tarif.ConfigureRateAsync(dto, P["Hartini"].User);
        Assert.Equal(600_000m, await tarif.CalculatePerDiemRateAsync(Zona("ZONA2"), null));

        dto.RateAmount = 0m;
        var galat = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        Assert.False(System.ComponentModel.DataAnnotations.Validator.TryValidateObject(dto, new System.ComponentModel.DataAnnotations.ValidationContext(dto), galat, true));
    }

    // M16 — surat tugas berupa PDF sungguhan dan hanya terbit sesudah SPPD disetujui.
    [Fact]
    public async Task Surat_tugas_berupa_pdf_dan_terbit_sesudah_disetujui()
    {
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        var draf = await BuatAsync("Yudha");
        using (var ctx = Konteks())
        {
            var galat = await Assert.ThrowsAsync<InvalidOperationException>(() => new TravelDocumentGenerationService(ctx).GenerateTravelOrderPdfAsync(draf.Id));
            Assert.Contains("sesudah SPPD disetujui", galat.Message);
        }

        await AjukanAsync(draf.Id, "Yudha");
        await SetujuiAsync("Hartini");
        using (var ctx = Konteks())
        {
            var (isi, nama, jenis) = await new TravelDocumentGenerationService(ctx).GenerateTravelOrderPdfAsync(draf.Id);
            Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(isi, 0, 4));
            Assert.Equal("application/pdf", jenis);
            Assert.EndsWith(".pdf", nama);
        }
    }

    // M1 — tanpa master, server menjelaskan sebabnya.
    [Fact]
    public async Task Tanpa_master_server_memberi_pesan_jelas()
    {
        using (var ctx = Db.CreateContext()) { ctx.MstTravelTypes.RemoveRange(ctx.MstTravelTypes); ctx.SaveChanges(); }
        var galat = await Assert.ThrowsAsync<InvalidOperationException>(() => BuatAsync("Yudha"));
        Assert.Contains("master data", galat.Message);
    }

    // M2
    [Fact]
    public async Task Sppd_atas_nama_pegawai_masuk_ke_kotak_atasan_pegawai_itu()
    {
        var sppd = await BuatAsync("Yudha", "Novi");
        Assert.Equal(P["Novi"].Wf, sppd.WorkforceProfileId);

        var ditolak = await Assert.ThrowsAsync<BusinessTravelRequestException>(() => AjukanAsync(sppd.Id, "Bambang"));
        Assert.Equal(403, ditolak.StatusCode);

        Assert.Equal("Submitted", (await AjukanAsync(sppd.Id, "Yudha")).TravelStatus);
        using (var ctx = Db.CreateContext())
        {
            Assert.Equal(P["Endang"].User, Assert.Single(ctx.TrxWorkflowApproverAssignments.AsNoTracking()).AssignedApproverUserId);
            Assert.Equal(P["Novi"].User, Assert.Single(ctx.TrxWorkflowInstances.AsNoTracking()).RequestedByUserId);
        }

        // Petugas yang membuatkan boleh menarik kembali selama menunggu.
        await using var batal = Konteks();
        var hasil = await Sppd(batal, P["Yudha"].User).CancelRequestAsync(sppd.Id, new CancelTravelRequestDto { CancellationReason = "Pasien batal dirujuk ke Bandung." }, P["Yudha"].User);
        Assert.Equal("Cancelled", hasil.TravelStatus);
    }

    // M4
    [Fact]
    public async Task Uang_muka_satu_kali_dan_dua_pintu_oleh_orang_berbeda()
    {
        var id = await SppdDisetujuiAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(() => UangMukaAsync(id, 2_560_001m));
        var uangMuka = await UangMukaAsync(id, 2_560_000m);
        var kedua = await Assert.ThrowsAsync<BusinessTravelRequestException>(() => UangMukaAsync(id, 1_000_000m));
        Assert.Equal(409, kedua.StatusCode);

        Assert.Contains("sendiri", (await Assert.ThrowsAsync<InvalidOperationException>(() => PintuAsync(uangMuka.Id, "Yudha", false, 2_560_000m))).Message);
        Assert.Contains("belum disetujui atasan", (await Assert.ThrowsAsync<InvalidOperationException>(() => PintuAsync(uangMuka.Id, "Bambang", true, 2_560_000m))).Message);
        Assert.Contains("melebihi", (await Assert.ThrowsAsync<InvalidOperationException>(() => PintuAsync(uangMuka.Id, "Hartini", false, 2_600_000m))).Message);

        Assert.Equal("ManagerApproved", (await PintuAsync(uangMuka.Id, "Hartini", false, 2_560_000m)).AdvanceStatus);
        Assert.Contains("berbeda", (await Assert.ThrowsAsync<InvalidOperationException>(() => PintuAsync(uangMuka.Id, "Hartini", true, 2_560_000m))).Message);
        Assert.Equal("Approved", (await PintuAsync(uangMuka.Id, "Bambang", true, 2_560_000m)).AdvanceStatus);
        await Assert.ThrowsAsync<InvalidOperationException>(() => PintuAsync(uangMuka.Id, "Bambang", true, 2_560_000m));
        using var ctx = Db.CreateContext();
        Assert.Single(ctx.TrxTravelAdvancePayments.AsNoTracking());
    }

    // M3, M4
    [Fact]
    public async Task Settlement_menyimpan_nota_dan_fotonya_serta_hanya_sekali()
    {
        var id = await SppdDisetujuiAsync();
        var dto = new SubmitTravelSettlementDto
        {
            BusinessTravelRequestId = id,
            ActualExpenses = { new ActualExpenseItemDto { ExpenseDate = Berangkat, ExpenseDescription = "Tiket kereta", MerchantName = "KAI", ReceiptNumber = "KAI-01", ClaimedAmount = 2_300_000m, ReceiptFilePath = "travel-receipt/nota.pdf" } },
            MissingReceipts = { new MissingReceiptItemDto { ExpenseDate = Berangkat, ExpenseDescription = "Ojek ke RS", ClaimedAmount = 150_000m, EmergencyReason = "Pengemudi tidak memberi nota" } },
        };
        Guid settlement;
        await using (var ctx = Konteks()) settlement = (await new TravelSettlementService(ctx, Nota(ctx)).SubmitSettlementAsync(dto, P["Yudha"].User)).Id;

        await using var baca = Konteks();
        var layanan = new TravelSettlementService(baca, Nota(baca));
        var rincian = await layanan.GetSettlementByIdAsync(settlement);
        Assert.Equal(2_450_000m, rincian.ApprovedExpenseAmount);
        var nota = Assert.Single(rincian.Items);
        Assert.Equal(("Tiket kereta", "KAI", "KAI-01", 2_300_000m, "travel-receipt/nota.pdf"), (nota.ExpenseDescription, nota.MerchantName, nota.ReceiptNumber, nota.ClaimedAmount, nota.ReceiptFilePath));
        Assert.Single(await Nota(baca).GetDeclarationsAsync(settlement));
        Assert.All(baca.TrxTravelExpenseItems.AsNoTracking().ToList(), i => Assert.True(baca.MstTravelExpenseCategories.Any(c => c.Id == i.TravelExpenseCategoryId)));

        Assert.Equal(409, (await Assert.ThrowsAsync<BusinessTravelRequestException>(() => layanan.SubmitSettlementAsync(dto, P["Yudha"].User))).StatusCode);
        await Assert.ThrowsAsync<InvalidOperationException>(() => layanan.VerifySettlementAsync(settlement, new VerifySettlementDto { ApprovedActualAmount = 1m }, P["Yudha"].User));
        Assert.Equal("Verified", (await layanan.VerifySettlementAsync(settlement, new VerifySettlementDto { ApprovedActualAmount = 2_450_000m }, P["Bambang"].User)).SettlementStatus);
    }

    // M4 — klaim non-trip
    [Fact]
    public async Task Klaim_tidak_dapat_diverifikasi_sebelum_atasan()
    {
        await using var ctx = Konteks();
        var layanan = new DirectExpenseClaimService(ctx);
        var klaim = await layanan.CreateExpenseClaimAsync(new CreateExpenseClaimDto
        {
            ClaimTitle = "Kurir sampel darah", ClaimType = "Transportation",
            Items = { new CreateExpenseClaimItemDto { ExpenseDate = DateOnly.FromDateTime(DateTime.UtcNow), ExpenseDescription = "Kurir ke lab rujukan", ClaimedAmount = 175_000m } },
        }, P["Yudha"].User, P["Yudha"].Wf);
        var butir = await ctx.Set<TrxExpenseClaimItem>().AsNoTracking().SingleAsync();
        Assert.True(await ctx.MstExpenseCategories.AnyAsync(c => c.Id == butir.ExpenseCategoryId));

        var keuangan = new ExpenseVerificationAndPaymentService(ctx);
        var dini = await Assert.ThrowsAsync<InvalidOperationException>(() => keuangan.VerifyExpenseClaimAsync(klaim.Id, new VerifyExpenseClaimDto { VerifiedAmount = 175_000m }, P["Bambang"].User));
        Assert.Contains("belum disetujui atasan", dini.Message);
        await layanan.ApproveExpenseClaimAsync(klaim.Id, new ApproveExpenseClaimDto(), P["Hartini"].User, P["Hartini"].Wf);
        await Assert.ThrowsAsync<InvalidOperationException>(() => keuangan.VerifyExpenseClaimAsync(klaim.Id, new VerifyExpenseClaimDto { VerifiedAmount = 200_000m }, P["Bambang"].User));
        Assert.Equal("Approved", (await keuangan.VerifyExpenseClaimAsync(klaim.Id, new VerifyExpenseClaimDto { VerifiedAmount = 170_000m }, P["Bambang"].User)).ClaimStatus);
    }

    // M5
    [Fact]
    public async Task Hari_dinas_tercatat_di_rekap_dan_lepas_saat_dibatalkan()
    {
        var id = (await BuatAsync("Yudha")).Id;
        using (var ctx = Db.CreateContext())
        {
            ctx.Set<HrdAttendanceDaily>().AddRange(
                new HrdAttendanceDaily { UserId = P["Yudha"].User, WorkforceProfileId = P["Yudha"].Wf, AttendanceDate = Berangkat, AttendanceStatus = AttendanceValueConstants.AttendanceStatus.NoScan, HasMissingPunch = true, IsActive = true },
                new HrdAttendanceDaily { UserId = P["Yudha"].User, WorkforceProfileId = P["Yudha"].Wf, AttendanceDate = Berangkat.AddDays(1), AttendanceStatus = AttendanceValueConstants.AttendanceStatus.Leave, IsActive = true });
            ctx.SaveChanges();
        }

        await AjukanAsync(id, "Yudha");
        await SetujuiAsync("Hartini");
        List<HrdAttendanceDaily> Rekap() { using var ctx = Db.CreateContext(); return ctx.Set<HrdAttendanceDaily>().AsNoTracking().OrderBy(d => d.AttendanceDate).ToList(); }
        Assert.Equal(new[] { "BusinessTrip", "Leave" }, Rekap().Select(d => d.AttendanceStatus));
        Assert.All(Rekap(), d => Assert.True(d.IsBusinessTrip));
        Assert.False(Rekap()[0].HasMissingPunch);

        // Gembok roster berakhir sesudah dinas, tetapi tanda dinasnya tetap.
        await using (var ctx = Konteks()) await new TravelAttendanceAndRosterLockService(ctx).ExpireRosterLockAsync(id, P["Hartini"].User);
        using (var ctx = Db.CreateContext()) Assert.All(ctx.TrxTravelAttendanceLinks.AsNoTracking().ToList(), l => Assert.Equal("Synced", l.AttendanceLinkStatus));

        await using (var ctx = Konteks())
            await Sppd(ctx, P["Yudha"].User).CancelRequestAsync(id, new CancelTravelRequestDto { CancellationReason = "Kegiatan dibatalkan penyelenggara." }, P["Yudha"].User);
        Assert.Equal(new[] { "NotYetPresent", "Leave" }, Rekap().Select(d => d.AttendanceStatus));
        Assert.All(Rekap(), d => Assert.False(d.IsBusinessTrip));
    }

    // M6
    [Fact]
    public async Task Yang_belum_melapor_dibekukan_dan_yang_sudah_melapor_tidak()
    {
        var hariIni = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(7));
        var id = await SppdDisetujuiAsync(hariIni.AddDays(-16));   // berakhir 15 hari lalu
        var beku = await Assert.ThrowsAsync<InvalidOperationException>(() => BuatAsync("Yudha"));
        Assert.Contains("dibekukan", beku.Message);

        await using (var ctx = Konteks())
        {
            var layanan = new TravelSettlementService(ctx, Nota(ctx));
            Assert.True(Assert.Single(await layanan.GetOverdueReportAsync(null, hariIni)).IsBlockedFromNewTravel);
            var s = await layanan.SubmitSettlementAsync(new SubmitTravelSettlementDto
            {
                BusinessTravelRequestId = id,
                ActualExpenses = { new ActualExpenseItemDto { ExpenseDate = hariIni, ExpenseDescription = "Tiket", ClaimedAmount = 100_000m } },
            }, P["Yudha"].User);
            (await ctx.TrxTravelSettlements.SingleAsync(x => x.Id == s.Id)).IsOverdue = true;   // ditandai pekerja harian karena Keuangan belum memverifikasi
            await ctx.SaveChangesAsync();
        }

        Assert.Equal("Draft", (await BuatAsync("Yudha")).TravelStatus);
    }
}
